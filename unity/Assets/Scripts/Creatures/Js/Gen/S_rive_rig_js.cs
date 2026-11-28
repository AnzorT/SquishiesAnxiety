// rive-rig.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_rive_rig_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("[a-zA-Z]", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("R$", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("L$", "");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("dance", "");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("url\\([\"']?#([^\"')]+)[\"']?\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX6 = JsRegExp.Compile("^#f{6}$", "i");
        static readonly System.Text.RegularExpressions.Regex RX7 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX8 = JsRegExp.Compile("Q", "g");
        static readonly System.Text.RegularExpressions.Regex RX9 = JsRegExp.Compile("[MQZ]", "g");
        static readonly System.Text.RegularExpressions.Regex RX10 = JsRegExp.Compile("[CLAHVS]", "i");
        static readonly System.Text.RegularExpressions.Regex RX11 = JsRegExp.Compile("-?\\d+\\.?\\d*", "g");
        static readonly System.Text.RegularExpressions.Regex RX12 = JsRegExp.Compile("rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", "");
        static readonly System.Text.RegularExpressions.Regex RX13 = JsRegExp.Compile("^#([\\da-f]{3}|[\\da-f]{6})$", "i");
        static readonly System.Text.RegularExpressions.Regex RX14 = JsRegExp.Compile(".", "g");
        // sm (rive-rig.js:11), called directly
        static double H165(double t_145) { return ((t_145 * t_145) * (3D - (2D * t_145))); }
        // clamp (rive-rig.js:20), called directly
        static double H374(double v_377, double a_375, double b_376) { return Max(a_375, Min(b_376, v_377)); }
        // SM (rive-rig.js:21), called directly
        static double H372(double x_373) { x_373 = H374(x_373, 0D, 1D); return ((x_373 * x_373) * (3D - (2D * x_373))); }
        // r2 (rive-rig.js:20), called directly
        static double H378(double n_379) { return (Round((n_379 * 100D)) / 100D); }
        // vis (rive-rig.js:583), called directly
        static double H1135(double z_1123) { return H372(((z_1123 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2187(double a_2188, double b_2189, double t_2190) { return (a_2188 + ((b_2189 - a_2188) * t_2190)); }
        // hs (rive-rig.js:928), called directly
        static double H3536(double i_3509) { return ((((FdLibm.Sin(((i_3509 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:60), called directly
        static double H6097(double a_6078) { return FdLibm.Atan2(FdLibm.Sin(a_6078), FdLibm.Cos(a_6078)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H374(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H372(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H378(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2187(p0, p1, p2);
        static readonly IC[] _ic = new IC[3642];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V FAB_8 = default;
V fabricFx_9 = default;
V NS_10 = default;
double D2R_11 = 0;
double TAU_12 = 0;
V clamp_13 = default;
V r2_14 = default;
V lerp_15 = default;
V SM_16 = default;
V bez_17 = default;
V EZ_18 = default;
V kv_19 = default;
V Fol_20 = default;
V parsePath_21 = default;
V ellS_22 = default;
V furRing_23 = default;
V furPts_24 = default;
V toD_25 = default;
V smoothD_26 = default;
V flat_27 = default;
V hull_28 = default;
V closedD_29 = default;
V ellAx_30 = default;
V earSec_31 = default;
V mk_32 = default;
V star4_33 = default;
V DEFS_34 = default;
V REST_35 = default;
V AR_36 = default;
V ER_37 = default;
V STATES_38 = default;
V RELEASE_39 = default;
V POKE_40 = default;
V HYAW_41 = default;
V SOFT_42 = default;
V poseAt_43 = default;
V DENT_44 = default;
V setState_45 = default;
V fire_46 = default;
V poke_47 = default;
V region_48 = default;
V PRE_49 = default;
V where_50 = default;
V emit_51 = default;
V drawParts_52 = default;
V wPrep_53 = default;
V DUCK_54 = default;
V bub_55 = default;
V dustBath_56 = default;
V water_57 = default;
V blinkC_58 = default;
V tick_59 = default;
V whipFx_60 = default;
V FX_61 = default;
V render_62 = default;
V coatBuild_63 = default;
V hogBuild_64 = default;
V ALL_65 = default;
V raf_66 = default;
V last_67 = default;
double UID_68 = 0;
V loop_69 = default;
V kick_70 = default;
V LPARTS_71 = default;
V LOCC_72 = default;
V LRECT_73 = default;
V LOOK0_74 = default;
V MODES_75 = default;
double LOOK_76 = 0;
V rgbP_77 = default;
V rgbOf_78 = default;
V hsl_79 = default;
V hex_80 = default;
V lineOf_81 = default;
V shadeOf_82 = default;
V mixHex_83 = default;
V lightSrc_84 = default;
V FACE_85 = default;
V applyLook_86 = default;
V faceLines_87 = default;
V sqSvgPt_88 = default;
V outlineEls_89 = default;
V SVGNS_90 = default;
V outline_91 = default;
V outlineTick_92 = default;
V setLight_93 = default;
V litTick_94 = default;
V mount_95 = default;
V FIDGETS_96 = default;
V FIDK_97 = default;
V PRESS_98 = default;
V REL_99 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fabricFx_9 = Fn((V _self100, int _argc101, V _a103, V _a104, V _a105, V _a106, V[] _rest102) => {
if (_self100.IsNullish) _self100 = GlobalV;
if (SEq(FAB_8, V.Null)) {
FAB_8 = ((V)(""));
try {
double S_107 = 0;
V cv_108 = default;
V x_109 = default;
V im_110 = default;
double sd_111 = 0;
V rnd_112 = default;
V oct_113 = default;
V o1_114 = default;
V o2_115 = default;
double B_116 = 0;
V cb_117 = default;
V xb_118 = default;
S_107 = 128D;
cv_108 = InvokeC(G("document"), "createElement", ref _ic[0], ((V)("canvas")));
Set(cv_108, "width", Set(cv_108, "height", ((V)(S_107))));
x_109 = InvokeC(cv_108, "getContext", ref _ic[1], ((V)("2d")));
im_110 = InvokeC(x_109, "createImageData", ref _ic[2], ((V)(S_107)), ((V)(S_107)));
sd_111 = 7D;
rnd_112 = Fn((V _arrowThis125, int _argc119, V _a121, V _a122, V _a123, V _a124, V[] _rest120) => {
return ((V)(((sd_111 = ((sd_111 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_113 = Fn((V _arrowThis133, int _argc126, V n_132, V _a129, V _a130, V _a131, V[] _rest127) => {
V g_134 = default;
double c_135 = 0;
V sm_136 = default;
g_134 = Arr();
{
double i_137 = 0;
i_137 = 0D;
while (true) {
if (!((i_137 < (ToNum(n_132) * ToNum(n_132))))) break;
InvokeC(g_134, "push", ref _ic[3], Call(rnd_112, V.Undef));
i_137++;
}
}
c_135 = (S_107 / ToNum(n_132));
sm_136 = Fn((V _arrowThis146, int _argc139, V t_145, V _a142, V _a143, V _a144, V[] _rest140) => {
return ((V)(((ToNum(t_145) * ToNum(t_145)) * (3D - (2D * ToNum(t_145))))));
}, 1, "", true);
return Fn((V _arrowThis155, int _argc147, V px_153, V py_154, V _a151, V _a152, V[] _rest148) => {
double gx_156 = 0;
double gy_157 = 0;
double x0_158 = 0;
double y0_159 = 0;
double fx_160 = 0;
double fy_161 = 0;
V a_162 = default;
V t_163 = default;
V b_164 = default;
gx_156 = (ToNum(px_153) / c_135);
gy_157 = (ToNum(py_154) / c_135);
x0_158 = System.Math.Floor(gx_156);
y0_159 = System.Math.Floor(gy_157);
fx_160 = H165((gx_156 - x0_158));
fy_161 = H165((gy_157 - y0_159));
a_162 = Fn((V _arrowThis174, int _argc166, V i_172, V j_173, V _a170, V _a171, V[] _rest167) => {
return GetIdx(g_134, (((ToNum(Add(((V)((ToNum(j_173) % ToNum(n_132)))), n_132)) % ToNum(n_132)) * ToNum(n_132)) + (ToNum(Add(((V)((ToNum(i_172) % ToNum(n_132)))), n_132)) % ToNum(n_132))));
}, 2, "", true);
t_163 = Add(Call(a_162, V.Undef, ((V)(x0_158)), ((V)(y0_159))), ((V)(((ToNum(Call(a_162, V.Undef, ((V)((x0_158 + 1D))), ((V)(y0_159)))) - ToNum(Call(a_162, V.Undef, ((V)(x0_158)), ((V)(y0_159))))) * fx_160))));
b_164 = Add(Call(a_162, V.Undef, ((V)(x0_158)), ((V)((y0_159 + 1D)))), ((V)(((ToNum(Call(a_162, V.Undef, ((V)((x0_158 + 1D))), ((V)((y0_159 + 1D))))) - ToNum(Call(a_162, V.Undef, ((V)(x0_158)), ((V)((y0_159 + 1D)))))) * fx_160))));
return Add(t_163, ((V)(((ToNum(b_164) - ToNum(t_163)) * fy_161))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_114 = Call(oct_113, V.Undef, ((V)(32D)));
o2_115 = Call(oct_113, V.Undef, ((V)(64D)));
{
double y_175 = 0;
y_175 = 0D;
while (true) {
if (!((y_175 < S_107))) break;
{
double X_177 = 0;
X_177 = 0D;
while (true) {
if (!((X_177 < S_107))) break;
double v_179 = 0;
double k_180 = 0;
v_179 = (ToNum(Add(Call(o1_114, V.Undef, ((V)(X_177)), ((V)(y_175))), Call(o2_115, V.Undef, ((V)(X_177)), ((V)(y_175))))) / 2D);
k_180 = (((y_175 * S_107) + X_177) * 4D);
SetIdx(GetC(im_110, "data", ref _ic[4]), (k_180 + 3D), ((V)(Round(((0.2 * 255D) * v_179)))));
X_177++;
}
}
y_175++;
}
}
InvokeC(x_109, "putImageData", ref _ic[5], im_110, ((V)(0D)), ((V)(0D)));
B_116 = 1024D;
cb_117 = InvokeC(G("document"), "createElement", ref _ic[6], ((V)("canvas")));
Set(cb_117, "width", Set(cb_117, "height", ((V)(B_116))));
xb_118 = InvokeC(cb_117, "getContext", ref _ic[7], ((V)("2d")));
Set(xb_118, "fillStyle", InvokeC(xb_118, "createPattern", ref _ic[8], cv_108, ((V)("repeat"))));
InvokeC(xb_118, "fillRect", ref _ic[9], ((V)(0D)), ((V)(0D)), ((V)(B_116)), ((V)(B_116)));
FAB_8 = InvokeC(cb_117, "toDataURL", ref _ic[10], ((V)("image/png")));
} catch (System.Exception _ex181) {
V e_182 = default;
e_182 = Caught(_ex181);
FAB_8 = ((V)(""));
}
}
return ((V)((Truthy(FAB_8) ? JsStrBuf.Begin().S("<feImage href=\"").V(FAB_8).S("\" x=\"-30\" y=\"-30\" width=\"160\" height=\"160\" preserveAspectRatio=\"none\"/>").End() : "<feFlood flood-opacity=\"0\"/>")));
return default;
}, 0, "fabricFx", false);
parsePath_21 = Fn((V _self183, int _argc184, V d_190, V _a187, V _a188, V _a189, V[] _rest185) => {
V tk_191 = default;
double i_192 = 0;
V cmd_193 = default;
V x_194 = default;
V y_195 = default;
V sx_196 = default;
V sy_197 = default;
V @out_198 = default;
V n_199 = default;
if (_self183.IsNullish) _self183 = GlobalV;
tk_191 = (InvokeC(d_190, "match", ref _ic[11], NewRegExp(RX0, "[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g")) is var _t200 && Truthy(_t200) ? _t200 : Arr());
i_192 = 0D;
cmd_193 = ((V)(""));
x_194 = ((V)(0D));
y_195 = ((V)(0D));
sx_196 = ((V)(0D));
sy_197 = ((V)(0D));
@out_198 = Arr();
n_199 = Fn((V _arrowThis207, int _argc201, V _a203, V _a204, V _a205, V _a206, V[] _rest202) => {
return ((V)(ToNum(GetIdx(tk_191, i_192++))));
}, 0, "", true);
while (Lt(((V)(i_192)), GetC(tk_191, "length", ref _ic[12]))) {
V C_208 = default;
V rel_209 = default;
V ox_210 = default;
V oy_211 = default;
if (Truthy(InvokeC(NewRegExp(RX1, "[a-zA-Z]", ""), "test", ref _ic[13], GetIdx(tk_191, i_192)))) {
cmd_193 = GetIdx(tk_191, i_192++);
}
C_208 = InvokeC(cmd_193, "toUpperCase", ref _ic[14]);
rel_209 = (!SEq(cmd_193, C_208) ? V.True : V.False);
ox_210 = (Truthy(rel_209) ? x_194 : ((V)(0D)));
oy_211 = (Truthy(rel_209) ? y_195 : ((V)(0D)));
if (SEqS(C_208, "Z")) {
InvokeC(@out_198, "push", ref _ic[15], NewObj(1).Put("c", ((V)("Z"))).V);
x_194 = sx_196;
y_195 = sy_197;
continue;
}
if ((SEqS(C_208, "M") || SEqS(C_208, "L"))) {
V p_212 = default;
p_212 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
InvokeC(@out_198, "push", ref _ic[16], NewObj(2).Put("c", C_208).Put("p", Arr(p_212)).V);
{ V _t213 = p_212;
{ V _t214 = ListOf(_t213);
{ V _t215 = GetIdx(_t214, 0D);
x_194 = _t215; }
{ V _t216 = GetIdx(_t214, 1D);
y_195 = _t216; }
} }
if (SEqS(C_208, "M")) {
sx_196 = x_194;
sy_197 = y_195;
cmd_193 = ((V)((Truthy(rel_209) ? "l" : "L")));
}
} else {
if (SEqS(C_208, "Q")) {
V a_217 = default;
V b_218 = default;
a_217 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
b_218 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
InvokeC(@out_198, "push", ref _ic[17], NewObj(2).Put("c", ((V)("Q"))).Put("p", Arr(a_217, b_218)).V);
{ V _t219 = b_218;
{ V _t220 = ListOf(_t219);
{ V _t221 = GetIdx(_t220, 0D);
x_194 = _t221; }
{ V _t222 = GetIdx(_t220, 1D);
y_195 = _t222; }
} }
} else {
if (SEqS(C_208, "C")) {
V a_223 = default;
V b_224 = default;
V c_225 = default;
a_223 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
b_224 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
c_225 = Arr(Add(ox_210, Call(n_199, V.Undef)), Add(oy_211, Call(n_199, V.Undef)));
InvokeC(@out_198, "push", ref _ic[18], NewObj(2).Put("c", ((V)("C"))).Put("p", Arr(a_223, b_224, c_225)).V);
{ V _t226 = c_225;
{ V _t227 = ListOf(_t226);
{ V _t228 = GetIdx(_t227, 0D);
x_194 = _t228; }
{ V _t229 = GetIdx(_t227, 1D);
y_195 = _t229; }
} }
} else {
i_192++;
}
}
}
}
return @out_198;
return default;
}, 1, "parsePath", false);
poseAt_43 = Fn((V _self230, int _argc231, V name_237, V t_238, V key_239, V _a236, V[] _rest232) => {
V st_240 = default;
V P_241 = default;
V id_242 = default;
double tl_243 = 0;
if (_self230.IsNullish) _self230 = GlobalV;
if (Truthy((key_239 is var _t244 && !Truthy(_t244) ? _t244 : GetC(G("window"), "SquishLazy", ref _ic[19])))) {
InvokeC(GetC(G("window"), "SquishLazy", ref _ic[20]), "need", ref _ic[21], key_239);
}
st_240 = ((key_239 is var _t245 && !Truthy(_t245) ? _t245 : GetK(STATES_38, ((V)(JsStrBuf.Begin().V(name_237).S("@").V(key_239).End())))) is var _t246 && Truthy(_t246) ? _t246 : GetK(STATES_38, name_237));
P_241 = Object_assign(NewObj(0).V, REST_35);
id_242 = GetC(STATES_38, "idle", ref _ic[22]);
if (!SEqS(name_237, "idle")) {
double ti_247 = 0;
ti_247 = (ToNum(t_238) % ToNum(GetC(id_242, "loop", ref _ic[23])));
{
foreach (V _k248 in ForInKeys(GetC(id_242, "k", ref _ic[24]))) {
V k_249 = default;
k_249 = _k248;
SetK(P_241, k_249, Call(kv_19, V.Undef, GetK(GetC(id_242, "k", ref _ic[25]), k_249), ((V)(ti_247))));
}
}
}
tl_243 = (Truthy(GetC(st_240, "loop", ref _ic[28])) ? (ToNum(t_238) % ToNum(GetC(st_240, "loop", ref _ic[26]))) : Min(ToNum(t_238), ToNum((GetC(st_240, "dur", ref _ic[27]) is var _t250 && Truthy(_t250) ? _t250 : t_238))));
{
foreach (V _k251 in ForInKeys(GetC(st_240, "k", ref _ic[29]))) {
V k_252 = default;
k_252 = _k251;
SetK(P_241, k_252, Call(kv_19, V.Undef, GetK(GetC(st_240, "k", ref _ic[30]), k_252), ((V)(tl_243))));
}
}
if (Truthy(GetC(st_240, "breathe", ref _ic[31]))) {
V bk_253 = default;
bk_253 = GetC(st_240, "breathe", ref _ic[32]);
OpSet(P_241, "sq", 0, ((V)(((FdLibm.Sin((ToNum(t_238) / 640D)) * 0.013) * ToNum(bk_253)))));
OpSet(P_241, "lean", 0, ((V)(((FdLibm.Sin((ToNum(t_238) / 1350D)) * 0.4) * ToNum(bk_253)))));
OpSet(P_241, "htilt", 0, ((V)(((FdLibm.Sin(((ToNum(t_238) / 1900D) + 1D)) * 0.8) * ToNum(bk_253)))));
}
return P_241;
return default;
}, 3, "poseAt", false);
setState_45 = Fn((V _self254, int _argc255, V I_261, V name_262, V now_263, V keepQ_264, V[] _rest256) => {
V st_265 = default;
if (_self254.IsNullish) _self254 = GlobalV;
if (!(Truthy(GetK(STATES_38, name_262)))) {
name_262 = ((V)("idle"));
}
if (Truthy(GetC(G("window"), "SquishConfig", ref _ic[33]))) {
name_262 = InvokeC(GetC(G("window"), "SquishConfig", ref _ic[35]), "gateState", ref _ic[36], GetC(I_261, "ak", ref _ic[34]), name_262, STATES_38);
}
if (!(Truthy(keepQ_264))) {
Set(I_261, "queue", Arr());
}
if (Truthy(GetC(GetK(STATES_38, name_262), "seq", ref _ic[37]))) {
Set(I_261, "queue", InvokeC(GetC(GetK(STATES_38, name_262), "seq", ref _ic[38]), "slice", ref _ic[39], ((V)(1D))));
name_262 = GetIdx(GetC(GetK(STATES_38, name_262), "seq", ref _ic[40]), 0D);
if (!(Truthy(GetK(STATES_38, name_262)))) {
name_262 = ((V)("idle"));
}
if (Truthy(GetC(G("window"), "SquishConfig", ref _ic[41]))) {
name_262 = InvokeC(GetC(G("window"), "SquishConfig", ref _ic[43]), "gateState", ref _ic[44], GetC(I_261, "ak", ref _ic[42]), name_262, STATES_38);
}
}
Set(I_261, "prev", (Truthy(GetC(I_261, "prev", ref _ic[50])) ? NewObj(1).Put("frozen", GetC(I_261, "lastP", ref _ic[45])).V : NewObj(2).Put("name", GetC(GetC(I_261, "cur", ref _ic[46]), "name", ref _ic[47])).Put("t0", GetC(GetC(I_261, "cur", ref _ic[48]), "t0", ref _ic[49])).V));
Set(I_261, "cur", NewObj(2).Put("name", name_262).Put("t0", now_263).V);
Set(I_261, "bt0", now_263);
Set(I_261, "bd", (GetC(GetK(STATES_38, name_262), "blend", ref _ic[51]) is var _t266 && Truthy(_t266) ? _t266 : ((V)(280D))));
Set(I_261, "evC", ((V)((-1D))));
Set(I_261, "evF", NewObj(0).V);
Set(I_261, "ctr", NewObj(0).V);
Set(I_261, "ctT", NewObj(0).V);
Set(I_261, "emL", NewObj(0).V);
st_265 = GetK(STATES_38, name_262);
if (Truthy(GetC(st_265, "tap", ref _ic[52]))) {
V tp_267 = default;
tp_267 = (Truthy(GetC(I_261, "fromM", ref _ic[57])) ? InvokeC(I_261, "fromM", ref _ic[55], GetIdx(GetC(st_265, "tap", ref _ic[53]), 0D), GetIdx(GetC(st_265, "tap", ref _ic[54]), 1D)) : GetC(st_265, "tap", ref _ic[56]));
InvokeC(GetC(I_261, "shots", ref _ic[58]), "push", ref _ic[59], NewObj(4).Put("S", DENT_44).Put("t0", now_263).Put("x", GetIdx(tp_267, 0D)).Put("y", GetIdx(tp_267, 1D)).V);
}
if (Truthy(GetC(I_261, "onState", ref _ic[60]))) {
InvokeC(I_261, "onState", ref _ic[61], name_262);
}
return default;
}, 4, "setState", false);
fire_46 = Fn((V _self268, int _argc269, V I_275, V e_276, V now_277, V _a274, V[] _rest270) => {
V n_278 = default;
V st_279 = default;
if (_self268.IsNullish) _self268 = GlobalV;
n_278 = GetIdx(e_276, 1D);
SetK(GetC(I_275, "ctr", ref _ic[63]), n_278, Add((GetK(GetC(I_275, "ctr", ref _ic[62]), n_278) is var _t280 && Truthy(_t280) ? _t280 : ((V)(0D))), ((V)(1D))));
SetK(GetC(I_275, "ctT", ref _ic[64]), n_278, now_277);
if ((SEqS(n_278, "blink") || SEqS(n_278, "blink2"))) {
Set(I_275, "blinkT", now_277);
Set(I_275, "dbl", (SEqS(n_278, "blink2") ? V.True : V.False));
Set(I_275, "blinkAt", Add(now_277, ((V)(2600D))));
} else {
if (SEqS(n_278, "poke")) {
Call(poke_47, V.Undef, I_275, GetIdx(e_276, 2D), GetIdx(e_276, 3D), now_277);
} else {
if (SEqS(n_278, "emit")) {
Call(emit_51, V.Undef, I_275, GetIdx(e_276, 2D), GetIdx(e_276, 3D), GetIdx(e_276, 4D));
}
}
}
st_279 = GetK(STATES_38, GetC(GetC(I_275, "cur", ref _ic[65]), "name", ref _ic[66]));
if (Truthy((GetC(st_279, "on", ref _ic[67]) is var _t281 && !Truthy(_t281) ? _t281 : GetK(GetC(st_279, "on", ref _ic[68]), n_278)))) {
InvokeK(GetC(st_279, "on", ref _ic[69]), n_278, I_275, e_276, now_277);
}
return default;
}, 3, "fire", false);
poke_47 = Fn((V _self282, int _argc283, V I_289, V x_290, V y_291, V now_292, V[] _rest284) => {
if (_self282.IsNullish) _self282 = GlobalV;
InvokeC(GetC(I_289, "shots", ref _ic[70]), "push", ref _ic[71], NewObj(4).Put("S", Call(POKE_40, V.Undef, ((V)((LtN(x_290, 50D) ? 1D : (-1D)))))).Put("t0", now_292).Put("x", x_290).Put("y", y_291).V);
return default;
}, 4, "poke", false);
region_48 = Fn((V _self293, int _argc294, V I_300, V x_301, V y_302, V _a299, V[] _rest295) => {
V P_303 = default;
double dx_304 = 0;
double dh_305 = 0;
V L_306 = default;
if (_self293.IsNullish) _self293 = GlobalV;
P_303 = (GetC(I_300, "lastP", ref _ic[72]) is var _t307 && Truthy(_t307) ? _t307 : REST_35);
x_301 = ((V)((ToNum(x_301) - ToNum(GetC(P_303, "x", ref _ic[73])))));
y_302 = Add(y_302, GetC(P_303, "lift", ref _ic[74]));
if (Truthy(GetC(I_300, "toM", ref _ic[75]))) {
{ V _t308 = InvokeC(I_300, "toM", ref _ic[76], x_301, y_302);
{ V _t309 = ListOf(_t308);
{ V _t310 = GetIdx(_t309, 0D);
x_301 = _t310; }
{ V _t311 = GetIdx(_t309, 1D);
y_302 = _t311; }
} }
}
dx_304 = (ToNum(x_301) - 50D);
dh_305 = Hypot(dx_304, (ToNum(y_302) - 46D));
L_306 = ((dx_304 < 0D) ? V.True : V.False);
if (((GtN(x_301, 74D) && GtN(y_302, 56D)) && LtN(y_302, 92D))) {
return ((V)("tail"));
}
if (GtN(y_302, 87D)) {
return ((V)((Truthy(L_306) ? "footL" : "footR")));
}
if ((LtN(y_302, 30D) && (System.Math.Abs(dx_304) > 9D))) {
return ((V)((Truthy(L_306) ? "earL" : "earR")));
}
if ((GeN(y_302, 70D) && (System.Math.Abs(dx_304) < 13D))) {
return ((V)("belly"));
}
if ((GeN(y_302, 64D) && (System.Math.Abs(dx_304) >= 13D))) {
return ((V)((Truthy(L_306) ? "sideL" : "sideR")));
}
if ((dh_305 < 31D)) {
if (LtN(y_302, 38D)) {
return ((V)("head"));
}
if ((((System.Math.Abs(dx_304) < 6D) && GeN(y_302, 50D)) && LtN(y_302, 62D))) {
return ((V)("nose"));
}
if (((GeN(y_302, 40D) && LtN(y_302, 52D)) && (System.Math.Abs((System.Math.Abs(dx_304) - 12D)) < 6D))) {
return ((V)((Truthy(L_306) ? "eyeL" : "eyeR")));
}
if (LtN(y_302, 50D)) {
return ((V)("head"));
}
return ((V)((Truthy(L_306) ? "cheekL" : "cheekR")));
}
return ((V)((Truthy(L_306) ? "sideL" : "sideR")));
return default;
}, 3, "region", false);
where_50 = FnTup((V _self312, int _argc313, V I_319, V w_320, V _a317, V _a318, V[] _rest314) => {
V p_321 = default;
double sd_322 = 0;
if (_self312.IsNullish) _self312 = GlobalV;
if ((w_320.O is JsArray)) {
return new Tup(GetIdx(w_320, 0D), GetIdx(w_320, 1D), ((V)((LtN(GetIdx(w_320, 0D), 50D) ? (-1D) : 1D))));
}
p_321 = ((GetC(I_319, "W", ref _ic[77]) is var _t323 && !Truthy(_t323) ? _t323 : GetK(GetC(I_319, "W", ref _ic[78]), w_320)) is var _t324 && Truthy(_t324) ? _t324 : Arr(((V)(50D)), ((V)(50D))));
sd_322 = (Truthy(InvokeC(NewRegExp(RX3, "L$", ""), "test", ref _ic[80], w_320)) ? (-1D) : (Truthy((InvokeC(NewRegExp(RX2, "R$", ""), "test", ref _ic[79], w_320) is var _t325 && Truthy(_t325) ? _t325 : (SEqS(w_320, "tail") ? V.True : V.False))) ? 1D : 0D));
return new Tup(GetIdx(p_321, 0D), GetIdx(p_321, 1D), ((V)(sd_322)));
return default;
}, 2, "where", false);
emit_51 = Fn((V _self326, int _argc327, V I_333, V name_334, V w_335, V n_336, V[] _rest328) => {
V q_337 = default;
V x_338 = default;
V y_339 = default;
V sd_340 = default;
if (_self326.IsNullish) _self326 = GlobalV;
q_337 = GetK(PRE_49, name_334);
if (!(Truthy(q_337))) {
return default;
}
{ Tup _t341 = CallT(where_50, V.Undef, I_333, w_335).Listed();
x_338 = _t341.Get(0);
y_339 = _t341.Get(1);
sd_340 = _t341.Get(2);
}
n_336 = (n_336 is var _t342 && Truthy(_t342) ? _t342 : GetC(q_337, "n", ref _ic[81]));
{
double i_343 = 0;
i_343 = 0D;
while (true) {
if (!((Lt(((V)(i_343)), n_336) && LtN(GetC(GetC(I_333, "parts", ref _ic[82]), "length", ref _ic[83]), 140D)))) break;
double a_345 = 0;
double m_346 = 0;
V side_347 = default;
a_345 = (ToNum(InvokeC(G("Math"), "random", ref _ic[84])) * TAU_12);
m_346 = (ToNum(InvokeC(G("Math"), "random", ref _ic[85])) * ToNum(GetC(q_337, "sp", ref _ic[86])));
side_347 = (Truthy(GetC(q_337, "out", ref _ic[88])) ? (sd_340 is var _t348 && Truthy(_t348) ? _t348 : ((V)((LtN(InvokeC(G("Math"), "random", ref _ic[87]), 0.5) ? (-1D) : 1D)))) : ((V)(1D)));
InvokeC(GetC(I_333, "parts", ref _ic[106]), "push", ref _ic[107], NewObj(12).Put("x", Add(x_338, ((V)((FdLibm.Cos(a_345) * 0.6))))).Put("y", Add(y_339, ((V)((FdLibm.Sin(a_345) * 0.6))))).Put("vx", ((V)(((ToNum((GetC(q_337, "vx", ref _ic[89]) is var _t349 && Truthy(_t349) ? _t349 : ((V)(0D)))) * ToNum(side_347)) + (FdLibm.Cos(a_345) * m_346))))).Put("vy", Add((GetC(q_337, "vy", ref _ic[90]) is var _t350 && Truthy(_t350) ? _t350 : ((V)(0D))), ((V)(((FdLibm.Sin(a_345) * m_346) * 0.7))))).Put("g", GetC(q_337, "g", ref _ic[91])).Put("life", ((V)((ToNum(GetC(q_337, "life", ref _ic[92])) * (0.8 + (ToNum(InvokeC(G("Math"), "random", ref _ic[93])) * 0.4)))))).Put("age", ((V)(0D))).Put("r", Add(GetIdx(GetC(q_337, "r", ref _ic[94]), 0D), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[95])) * (ToNum(GetIdx(GetC(q_337, "r", ref _ic[96]), 1D)) - ToNum(GetIdx(GetC(q_337, "r", ref _ic[97]), 0D)))))))).Put("col", (Truthy(GetC(q_337, "col", ref _ic[102])) ? GetIdx(GetC(q_337, "col", ref _ic[98]), System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[99])) * ToNum(GetC(GetC(q_337, "col", ref _ic[100]), "length", ref _ic[101]))))) : ((V)("#fff")))).Put("kind", GetC(q_337, "kind", ref _ic[103])).Put("ph", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[104])) * TAU_12)))).Put("gy", (Truthy(GetC(q_337, "hop", ref _ic[105])) ? y_339 : V.Null)).V);
i_343++;
}
}
return default;
}, 4, "emit", false);
drawParts_52 = Fn((V _self351, int _argc352, V I_358, V dt_359, V _a356, V _a357, V[] _rest353) => {
JsStrBuf h_360 = null;
if (_self351.IsNullish) _self351 = GlobalV;
h_360 = new JsStrBuf("");
Set(I_358, "parts", InvokeC(GetC(I_358, "parts", ref _ic[196]), "filter", ref _ic[197], Fn((V _arrowThis368, int _argc361, V p_367, V _a364, V _a365, V _a366, V[] _rest362) => {
double u_369 = 0;
double op_370 = 0;
V tr_371 = default;
OpSet(p_367, "age", 0, ((V)((ToNum(dt_359) * 1000D))));
if (Gt(GetC(p_367, "age", ref _ic[108]), GetC(p_367, "life", ref _ic[109]))) {
return (false ? V.True : V.False);
}
OpSet(p_367, "vy", 0, ((V)((ToNum(GetC(p_367, "g", ref _ic[110])) * ToNum(dt_359)))));
OpSet(p_367, "x", 0, ((V)((ToNum(GetC(p_367, "vx", ref _ic[111])) * ToNum(dt_359)))));
OpSet(p_367, "y", 0, ((V)((ToNum(GetC(p_367, "vy", ref _ic[112])) * ToNum(dt_359)))));
if (((!GetC(p_367, "gy", ref _ic[113]).IsNullish && Gt(GetC(p_367, "y", ref _ic[114]), GetC(p_367, "gy", ref _ic[115]))) && GtN(GetC(p_367, "vy", ref _ic[116]), 0D))) {
Set(p_367, "y", GetC(p_367, "gy", ref _ic[117]));
Set(p_367, "vy", ((V)(((-24D) * (0.85 + (ToNum(InvokeC(G("Math"), "random", ref _ic[118])) * 0.3))))));
Set(p_367, "land", GetC(p_367, "age", ref _ic[119]));
}
u_369 = (ToNum(GetC(p_367, "age", ref _ic[120])) / ToNum(GetC(p_367, "life", ref _ic[121])));
op_370 = H378((Min(1D, (u_369 * 8D)) * (1D - H372(((u_369 - 0.7) / 0.3)))));
tr_371 = ((V)(JsStrBuf.Begin().S("translate(").N(H378(ToNum(GetC(p_367, "x", ref _ic[122])))).S(" ").N(H378(ToNum(GetC(p_367, "y", ref _ic[123])))).S(")").End()));
if (SEqS(GetC(p_367, "kind", ref _ic[124]), "dot")) {
h_360.S("<circle cx=\"").N(H378(ToNum(GetC(p_367, "x", ref _ic[125])))).S("\" cy=\"").N(H378(ToNum(GetC(p_367, "y", ref _ic[126])))).S("\" r=\"").N(H378(ToNum(GetC(p_367, "r", ref _ic[127])))).S("\" fill=\"").V(GetC(p_367, "col", ref _ic[128])).S("\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[129]), "drop")) {
h_360.S("<path transform=\"").V(tr_371).S(" rotate(").N(H378((FdLibm.Atan2((-ToNum(GetC(p_367, "vx", ref _ic[130]))), ToNum(GetC(p_367, "vy", ref _ic[131]))) / D2R_11))).S(") scale(").N(H378(ToNum(GetC(p_367, "r", ref _ic[132])))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"").V(GetC(p_367, "col", ref _ic[133])).S("\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[134]), "bubble")) {
double pop_380 = 0;
double rr_381 = 0;
pop_380 = H372(((u_369 - 0.88) / 0.12));
rr_381 = (ToNum(GetC(p_367, "r", ref _ic[135])) * (1D + (pop_380 * 0.4)));
h_360.S("<g opacity=\"").N(H378((op_370 * (1D - pop_380)))).S("\"><circle cx=\"").N(H378(ToNum(Add(GetC(p_367, "x", ref _ic[136]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_367, "age", ref _ic[137])) / 300D))), GetC(p_367, "ph", ref _ic[138])))) * 1.2))))))).S("\" cy=\"").N(H378(ToNum(GetC(p_367, "y", ref _ic[139])))).S("\" r=\"").N(H378(rr_381)).S("\" fill=\"rgba(215,240,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"0.45\"/><circle cx=\"").N(H378((ToNum(GetC(p_367, "x", ref _ic[140])) - (rr_381 * 0.35)))).S("\" cy=\"").N(H378((ToNum(GetC(p_367, "y", ref _ic[141])) - (rr_381 * 0.35)))).S("\" r=\"").N(H378((rr_381 * 0.22))).S("\" fill=\"#ffffff\"/></g>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[142]), "star")) {
h_360.S("<path d=\"").V(Call(star4_33, V.Undef, GetC(p_367, "x", ref _ic[143]), GetC(p_367, "y", ref _ic[144]), ((V)((ToNum(GetC(p_367, "r", ref _ic[145])) * (0.6 + (0.6 * FdLibm.Sin((System.Math.PI * u_369))))))))).S("\" fill=\"").V(GetC(p_367, "col", ref _ic[146])).S("\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[147]), "heart")) {
h_360.S("<path transform=\"").V(tr_371).S(" scale(").N(H378((ToNum(GetC(p_367, "r", ref _ic[148])) * (0.8 + (u_369 * 0.5))))).S(")\" d=\"M0 2.6 C-4.6 -0.6 -3.4 -5.6 0 -3 C3.4 -5.6 4.6 -0.6 0 2.6Z\" fill=\"#ff5c9e\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[149]), "wave")) {
double w_382 = 0;
w_382 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_367, "age", ref _ic[150])) / 260D))), GetC(p_367, "ph", ref _ic[151])))) * 1.2);
h_360.S("<path transform=\"").V(tr_371).S(" scale(").N(H378(ToNum(GetC(p_367, "r", ref _ic[152])))).S(")\" d=\"M0 0 q").N(H378(((-1.6) + w_382))).S(" -2 0 -4 q").N(H378((1.6 + w_382))).S(" -2 0 -4\" stroke=\"").V(GetC(p_367, "col", ref _ic[153])).S("\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H378((op_370 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[154]), "wisp")) {
double s_383 = 0;
double dr_384 = 0;
s_383 = (ToNum(GetC(p_367, "r", ref _ic[155])) * (0.8 + (u_369 * 0.6)));
dr_384 = (LtN(GetC(p_367, "vx", ref _ic[156]), 0D) ? (-1D) : 1D);
h_360.S("<path transform=\"").V(tr_371).S(" scale(").N(H378((dr_384 * s_383))).S(" ").N(H378(s_383)).S(")\" d=\"M-5 0 Q-2 -1.6 1 0 T5 -0.6 Q7 -1.6 6 -3 Q4.6 -3.6 4.6 -2.2\" stroke=\"").V(GetC(p_367, "col", ref _ic[157])).S("\" stroke-width=\"").N(H378((0.9 / s_383))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H378((op_370 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[158]), "leaf")) {
double sw_385 = 0;
sw_385 = FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_367, "age", ref _ic[159])) / 260D))), GetC(p_367, "ph", ref _ic[160]))));
h_360.S("<path transform=\"translate(").N(H378(ToNum(Add(GetC(p_367, "x", ref _ic[161]), ((V)((sw_385 * 2.2))))))).S(" ").N(H378(ToNum(GetC(p_367, "y", ref _ic[162])))).S(") rotate(").N(H378(((ToNum(GetC(p_367, "ph", ref _ic[163])) * 57D) + (sw_385 * 55D)))).S(") scale(").N(H378(ToNum(GetC(p_367, "r", ref _ic[164])))).S(")\" d=\"M0 -2.6 Q1.8 -0.8 0.3 2.3 L0 2.9 L-0.3 2.3 Q-1.8 -0.8 0 -2.6Z\" fill=\"").V(GetC(p_367, "col", ref _ic[165])).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[166]), "duck")) {
double sq_386 = 0;
double wd_387 = 0;
double dr_388 = 0;
double s_389 = 0;
sq_386 = ((!GetC(p_367, "land", ref _ic[169]).IsNullish && ((ToNum(GetC(p_367, "age", ref _ic[170])) - ToNum(GetC(p_367, "land", ref _ic[171]))) < 140D)) ? (1D - H372(((ToNum(GetC(p_367, "age", ref _ic[167])) - ToNum(GetC(p_367, "land", ref _ic[168]))) / 140D))) : 0D);
wd_387 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_367, "age", ref _ic[172])) / 110D))), GetC(p_367, "ph", ref _ic[173])))) * 14D);
dr_388 = (LtN(GetC(p_367, "vx", ref _ic[174]), 0D) ? (-1D) : 1D);
s_389 = (ToNum(GetC(p_367, "r", ref _ic[175])) * 1.5);
h_360.S("<g transform=\"").V(tr_371).S(" scale(").N(H378(((dr_388 * s_389) * (1D + (sq_386 * 0.18))))).S(" ").N(H378((s_389 * (1D - (sq_386 * 0.22))))).S(") rotate(").N(H378(wd_387)).S(")\" opacity=\"").N(op_370).S("\"><ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/></g>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[176]), "haze")) {
h_360.S("<circle cx=\"").N(H378(ToNum(GetC(p_367, "x", ref _ic[177])))).S("\" cy=\"").N(H378(ToNum(GetC(p_367, "y", ref _ic[178])))).S("\" r=\"").N(H378((ToNum(GetC(p_367, "r", ref _ic[179])) * (0.8 + (u_369 * 1.1))))).S("\" fill=\"url(#phz").V(GetC(I_358, "u", ref _ic[180])).S(")\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[181]), "puff")) {
h_360.S("<circle cx=\"").N(H378(ToNum(GetC(p_367, "x", ref _ic[182])))).S("\" cy=\"").N(H378(ToNum(GetC(p_367, "y", ref _ic[183])))).S("\" r=\"").N(H378((ToNum(GetC(p_367, "r", ref _ic[184])) * (0.7 + (u_369 * 0.8))))).S("\" fill=\"").V(GetC(p_367, "col", ref _ic[185])).S("\" opacity=\"").N(H378((op_370 * 0.85))).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[186]), "seed")) {
h_360.S("<ellipse cx=\"").N(H378(ToNum(GetC(p_367, "x", ref _ic[187])))).S("\" cy=\"").N(H378(ToNum(GetC(p_367, "y", ref _ic[188])))).S("\" rx=\"").N(H378((ToNum(GetC(p_367, "r", ref _ic[189])) * 0.7))).S("\" ry=\"").N(H378(ToNum(GetC(p_367, "r", ref _ic[190])))).S("\" fill=\"").V(GetC(p_367, "col", ref _ic[191])).S("\" opacity=\"").N(op_370).S("\"/>");
} else {
if (SEqS(GetC(p_367, "kind", ref _ic[192]), "note")) {
h_360.S("<g transform=\"").V(tr_371).S(" rotate(").N(H378((FdLibm.Sin((ToNum(GetC(p_367, "age", ref _ic[193])) / 200D)) * 12D))).S(")\" opacity=\"").N(op_370).S("\"><ellipse cx=\"0\" cy=\"0\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(GetC(p_367, "col", ref _ic[194])).S("\" transform=\"rotate(-20)\"/><path d=\"M1.3 -0.3 L1.3 -5 Q3 -4.2 3.3 -2.6\" stroke=\"").V(GetC(p_367, "col", ref _ic[195])).S("\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>");
}
}
}
}
}
}
}
}
}
}
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)));
return ((V)(h_360.Str));
return default;
}, 2, "drawParts", false);
wPrep_53 = Fn((V _self390, int _argc391, V I_397, V _a394, V _a395, V _a396, V[] _rest392) => {
V fx_398 = default;
V par_399 = default;
V NS_400 = default;
V mkE_401 = default;
V df_402 = default;
V cp_403 = default;
V rc_404 = default;
V b_405 = default;
V g_406 = default;
if (_self390.IsNullish) _self390 = GlobalV;
fx_398 = GetC(I_397, "fxG", ref _ic[198]);
par_399 = (fx_398 is var _t407 && !Truthy(_t407) ? _t407 : GetC(fx_398, "parentNode", ref _ic[199]));
if (!(Truthy(par_399))) {
return V.Null;
}
NS_400 = ((V)("http://www.w3.org/2000/svg"));
mkE_401 = Fn((V _arrowThis415, int _argc408, V n_414, V _a411, V _a412, V _a413, V[] _rest409) => {
return InvokeC(G("document"), "createElementNS", ref _ic[200], NS_400, n_414);
}, 1, "", true);
df_402 = Call(mkE_401, V.Undef, ((V)("defs")));
cp_403 = Call(mkE_401, V.Undef, ((V)("clipPath")));
rc_404 = Call(mkE_401, V.Undef, ((V)("rect")));
InvokeC(cp_403, "setAttribute", ref _ic[202], ((V)("id")), ((V)(JsStrBuf.Begin().S("wcl").V(GetC(I_397, "u", ref _ic[201])).End())));
InvokeC(cp_403, "setAttribute", ref _ic[203], ((V)("clipPathUnits")), ((V)("userSpaceOnUse")));
InvokeC(rc_404, "setAttribute", ref _ic[204], ((V)("x")), ((V)((-300D))));
InvokeC(rc_404, "setAttribute", ref _ic[205], ((V)("y")), ((V)((-400D))));
InvokeC(rc_404, "setAttribute", ref _ic[206], ((V)("width")), ((V)(700D)));
InvokeC(rc_404, "setAttribute", ref _ic[207], ((V)("height")), ((V)(500D)));
InvokeC(cp_403, "appendChild", ref _ic[208], rc_404);
InvokeC(df_402, "appendChild", ref _ic[209], cp_403);
InvokeC(par_399, "insertBefore", ref _ic[211], df_402, GetC(par_399, "firstChild", ref _ic[210]));
b_405 = Call(mkE_401, V.Undef, ((V)("g")));
g_406 = Call(mkE_401, V.Undef, ((V)("g")));
InvokeC(new ArrBuilder().Spread(GetC(par_399, "childNodes", ref _ic[214])).V, "forEach", ref _ic[215], Fn((V _arrowThis423, int _argc416, V n_422, V _a419, V _a420, V _a421, V[] _rest417) => {
if (((SEq(n_422, fx_398) || SEq(n_422, df_402)) || SEqS(GetC(n_422, "nodeName", ref _ic[212]), "defs"))) {
return default;
}
InvokeC(g_406, "appendChild", ref _ic[213], n_422);
return default;
}, 1, "", true));
InvokeC(par_399, "insertBefore", ref _ic[216], g_406, fx_398);
InvokeC(par_399, "insertBefore", ref _ic[217], b_405, g_406);
return NewObj(7).Put("g", g_406).Put("b", b_405).Put("rc", rc_404).Put("on", (false ? V.True : V.False)).Put("m0", V.Null).Put("cx", V.Null).Put("hw", V.Null).V;
return default;
}, 1, "wPrep", false);
dustBath_56 = Fn((V _self424, int _argc425, V I_431, V P_432, V now_433, V _a430, V[] _rest426) => {
double s_434 = 0;
double hz_435 = 0;
V u_436 = default;
double cx_437 = 0;
double rx_438 = 0;
double ry_439 = 0;
double rim_440 = 0;
double wh_441 = 0;
double brx_442 = 0;
double bry_443 = 0;
double by_444 = 0;
double al_445 = 0;
double T_446 = 0;
V arc_447 = default;
V lvl_448 = default;
V blob_449 = default;
double sy_450 = 0;
double srx_451 = 0;
double sry_452 = 0;
JsStrBuf sp_453 = null;
JsStrBuf gr_454 = null;
JsStrBuf hzB_455 = null;
JsStrBuf hzF_456 = null;
JsStrBuf st_457 = null;
V hy_458 = default;
V ha_459 = default;
V hb_460 = default;
V hy2_461 = default;
V ha2_462 = default;
V hb2_463 = default;
JsStrBuf heap_464 = null;
double dk_465 = 0;
if (_self424.IsNullish) _self424 = GlobalV;
s_434 = H374(ToNum((GetC(P_432, "dbb", ref _ic[218]) is var _t466 && Truthy(_t466) ? _t466 : ((V)(0D)))), 0D, 1.3);
hz_435 = (H374(ToNum((GetC(P_432, "dbh", ref _ic[219]) is var _t467 && Truthy(_t467) ? _t467 : ((V)(0D)))), 0D, 1D) * H374(s_434, 0D, 1D));
if ((s_434 < 0.02)) {
if (Truthy((GetC(I_431, "dbG", ref _ic[220]) is var _t468 && !Truthy(_t468) ? _t468 : GetC(I_431, "dbOn", ref _ic[221])))) {
Set(GetC(I_431, "dbG", ref _ic[222]), "innerHTML", ((V)("")));
Set(I_431, "dbOn", (false ? V.True : V.False));
InvokeC(GetC(I_431, "root", ref _ic[223]), "removeAttribute", ref _ic[224], ((V)("clip-path")));
}
return ((V)(""));
}
if (!(Truthy(GetC(I_431, "dbG", ref _ic[225])))) {
Set(I_431, "dbG", InvokeC(G("document"), "createElementNS", ref _ic[226], ((V)("http://www.w3.org/2000/svg")), ((V)("g"))));
InvokeC(GetC(GetC(I_431, "root", ref _ic[229]), "parentNode", ref _ic[230]), "insertBefore", ref _ic[231], GetC(I_431, "dbG", ref _ic[227]), GetC(I_431, "root", ref _ic[228]));
}
u_436 = GetC(I_431, "u", ref _ic[232]);
cx_437 = 50D;
rx_438 = (46D * s_434);
ry_439 = (11.5 * s_434);
rim_440 = (79D + (9D * (1D - Min(1D, s_434))));
wh_441 = (11D * s_434);
brx_442 = (rx_438 * 0.94);
bry_443 = (ry_439 * 0.94);
by_444 = (rim_440 + wh_441);
al_445 = H378(H374((s_434 * 3D), 0D, 1D));
T_446 = (ToNum((now_433 is var _t469 && Truthy(_t469) ? _t469 : ((V)(0D)))) / 1000D);
arc_447 = Fn((V _arrowThis480, int _argc470, V y_476, V a_477, V b_478, V up_479, V[] _rest471) => {
return ((V)(JsStrBuf.Begin().S("M").N(H378((cx_437 - ToNum(a_477)))).S(" ").N(H378(ToNum(y_476))).S("A").N(H378(ToNum(a_477))).S(" ").N(H378(ToNum(b_478))).S(" 0 0 ").N((Truthy(up_479) ? 1D : 0D)).S(" ").N(H378(ToNum(Add(((V)(cx_437)), a_477)))).S(" ").N(H378(ToNum(y_476))).End()));
}, 4, "", true);
lvl_448 = FnTup((V _arrowThis488, int _argc481, V f_487, V _a484, V _a485, V _a486, V[] _rest482) => {
return new Tup(((V)((rim_440 + (wh_441 * ToNum(f_487))))), ((V)((rx_438 + ((brx_442 - rx_438) * ToNum(f_487))))), ((V)((ry_439 + ((bry_443 - ry_439) * ToNum(f_487))))));
}, 1, "", true);
blob_449 = Fn((V _arrowThis499, int _argc489, V x_495, V y_496, V r_497, V o_498, V[] _rest490) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H378(ToNum(x_495))).S("\" cy=\"").N(H378(ToNum(y_496))).S("\" r=\"").N(H378(ToNum(r_497))).S("\" fill=\"url(#dbh").V(u_436).S(")\" opacity=\"").N(H378(ToNum(o_498))).S("\"/>").End()));
}, 4, "", true);
sy_450 = (rim_440 + (3D * s_434));
srx_451 = (rx_438 - (2.6 * s_434));
sry_452 = (ry_439 - (0.6 * s_434));
sp_453 = JsStrBuf.Local("");
{
double i_500 = 0;
i_500 = 0D;
while (true) {
if (!((i_500 < 26D))) break;
double a_502 = 0;
double rr_503 = 0;
a_502 = (i_500 * 2.4);
rr_503 = (((0.15 + (((i_500 * 7D) % 10D) / 11.5)) * srx_451) * 0.92);
sp_453.S("<circle cx=\"").N(H378((cx_437 + (FdLibm.Cos(a_502) * rr_503)))).S("\" cy=\"").N(H378((sy_450 + ((((FdLibm.Sin(a_502) * rr_503) * sry_452) / srx_451) * 0.85)))).S("\" r=\"").N(H378(((0.3 + ((i_500 % 3D) * 0.12)) * s_434))).S("\" fill=\"").S((NumTruthy((i_500 % 2D)) ? "#bdb2a2" : "#fbf8f3")).S("\" opacity=\"0.6\"/>");
i_500++;
}
}
gr_454 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-2.5))), ((V)(9D)), ((V)(0.9))), Arr(((V)((-6D))), ((V)(1.2)), ((V)(12D)), ((V)(1.1))), Arr(((V)(17D)), ((V)((-1.4))), ((V)(10D)), ((V)(0.8))), Arr(((V)(29D)), ((V)(2.6)), ((V)(7D)), ((V)(0.7))), Arr(((V)((-31D))), ((V)(3.2)), ((V)(6D)), ((V)(0.6)))), "forEach", ref _ic[233], Fn((V _arrowThis519, int _argc504, V _a506, V _a507, V _a508, V _a509, V[] _rest505) => {
double x_520 = 0;
double y_521 = 0;
double ww_522 = 0;
V dx_512 = default;
V dy_514 = default;
V w_516 = default;
V b_518 = default;
{ V _t510 = ListOf(_a506);
{ V _t511 = GetIdx(_t510, 0D);
dx_512 = _t511; }
{ V _t513 = GetIdx(_t510, 1D);
dy_514 = _t513; }
{ V _t515 = GetIdx(_t510, 2D);
w_516 = _t515; }
{ V _t517 = GetIdx(_t510, 3D);
b_518 = _t517; }
}
x_520 = (cx_437 + (ToNum(dx_512) * s_434));
y_521 = (sy_450 + (ToNum(dy_514) * s_434));
ww_522 = (ToNum(w_516) * s_434);
gr_454.S("<path d=\"M").N(H378((x_520 - ww_522))).S(" ").N(H378(y_521)).S("Q").N(H378(x_520)).S(" ").N(H378((y_521 + ((ToNum(b_518) * 1.6) * s_434)))).S(" ").N(H378((x_520 + ww_522))).S(" ").N(H378(y_521)).S("\" stroke=\"#c3b8a8\" stroke-width=\"").N(H378((0.7 * s_434))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.55\"/><path d=\"M").N(H378((x_520 - (ww_522 * 0.9)))).S(" ").N(H378((y_521 - (0.6 * s_434)))).S("Q").N(H378(x_520)).S(" ").N(H378(((y_521 + ((ToNum(b_518) * 1.6) * s_434)) - (0.6 * s_434)))).S(" ").N(H378((x_520 + (ww_522 * 0.9)))).S(" ").N(H378((y_521 - (0.6 * s_434)))).S("\" stroke=\"#fdfbf8\" stroke-width=\"").N(H378((0.5 * s_434))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
hzB_455 = JsStrBuf.Local("");
hzF_456 = JsStrBuf.Local("");
if ((hz_435 > 0.01)) {
{
double i_523 = 0;
i_523 = 0D;
while (true) {
if (!((i_523 < 6D))) break;
double x_525 = 0;
double y_526 = 0;
double r_527 = 0;
x_525 = ((cx_437 + (((-34D) + (i_523 * 13.6)) * s_434)) + (FdLibm.Sin(((T_446 * 0.8) + (i_523 * 1.7))) * 3.5));
y_526 = (((rim_440 - 7D) - ((i_523 % 2D) * 6D)) + (FdLibm.Sin(((T_446 * 1.1) + (i_523 * 2.3))) * 2.2));
r_527 = ((12D + (((i_523 * 5D) % 3D) * 3.5)) * (0.9 + (0.1 * FdLibm.Sin(((T_446 * 1.6) + i_523)))));
hzB_455.V(Call(blob_449, V.Undef, ((V)(x_525)), ((V)(y_526)), ((V)(r_527)), ((V)((hz_435 * 0.85)))));
if (((i_523 % 2D) == 0D)) {
hzF_456.V(Call(blob_449, V.Undef, ((V)((x_525 + 3D))), ((V)((y_526 + 6D))), ((V)((r_527 * 0.85))), ((V)((hz_435 * 0.18)))));
}
i_523++;
}
}
}
if ((hz_435 > 0.01)) {
{
double i_528 = 0;
i_528 = 0D;
while (true) {
if (!((i_528 < 4D))) break;
hzF_456.V(Call(blob_449, V.Undef, ((V)(((cx_437 + (((-30D) + (i_528 * 20D)) * s_434)) + (FdLibm.Sin(((T_446 * 1.3) + (i_528 * 2.1))) * 3D)))), ((V)(((rim_440 + 2D) + (FdLibm.Sin(((T_446 * 1.7) + i_528)) * 1.5)))), ((V)((8D + ((i_528 % 2D) * 3D)))), ((V)((hz_435 * 0.2)))));
i_528++;
}
}
}
Set(GetC(I_431, "dbG", ref _ic[234]), "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"dbw").V(u_436).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a5763e\"/><stop offset=\"0.16\" stop-color=\"#d6a967\"/><stop offset=\"0.4\" stop-color=\"#f0cf98\"/><stop offset=\"0.62\" stop-color=\"#e5bc7e\"/><stop offset=\"0.86\" stop-color=\"#c49352\"/><stop offset=\"1\" stop-color=\"#9a6c37\"/></linearGradient>").S("<linearGradient id=\"dbi").V(u_436).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e4bd84\"/><stop offset=\"1\" stop-color=\"#b08048\"/></linearGradient>").S("<radialGradient id=\"dbs").V(u_436).S("\" cx=\"42%\" cy=\"35%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#f6f3ee\"/><stop offset=\"0.7\" stop-color=\"#e3dbcf\"/><stop offset=\"1\" stop-color=\"#cdc2b2\"/></radialGradient>").S("<radialGradient id=\"dbh").V(u_436).S("\"><stop offset=\"0\" stop-color=\"#c9c8c6\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#d2d1cf\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#d8d7d5\" stop-opacity=\"0\"/></radialGradient>").S("<clipPath id=\"dbk").V(u_436).S("\" clipPathUnits=\"userSpaceOnUse\"><path d=\"M-200 -300L300 -300L300 300L").N(H378((cx_437 + brx_442))).S(" 300L").N(H378((cx_437 + brx_442))).S(" ").N(H378(by_444)).S("A").N(H378(brx_442)).S(" ").N(H378(bry_443)).S(" 0 0 1 ").N(H378((cx_437 - brx_442))).S(" ").N(H378(by_444)).S("L").N(H378((cx_437 - brx_442))).S(" 300L-200 300Z\"/></clipPath>").S("<clipPath id=\"dbc").V(u_436).S("\"><ellipse cx=\"").N(cx_437).S("\" cy=\"").N(H378(rim_440)).S("\" rx=\"").N(H378((rx_438 - 0.4))).S("\" ry=\"").N(H378((ry_439 - 0.3))).S("\"/></clipPath></defs>").S("<g opacity=\"").N(al_445).S("\"><ellipse cx=\"").N(cx_437).S("\" cy=\"").N(H378((by_444 + 0.8))).S("\" rx=\"").N(H378((brx_442 * 1.04))).S("\" ry=\"").N(H378((bry_443 * 0.95))).S("\" fill=\"#6d4f9a\" opacity=\"0.17\"/>").S("<ellipse cx=\"").N(cx_437).S("\" cy=\"").N(H378(rim_440)).S("\" rx=\"").N(H378(rx_438)).S("\" ry=\"").N(H378(ry_439)).S("\" fill=\"url(#dbi").V(u_436).S(")\"/>").S("<g clip-path=\"url(#dbc").V(u_436).S(")\"><ellipse cx=\"").N(cx_437).S("\" cy=\"").N(H378((sy_450 + (0.5 * s_434)))).S("\" rx=\"").N(H378((srx_451 + 0.8))).S("\" ry=\"").N(H378((sry_452 + 0.6))).S("\" fill=\"#8d6232\" opacity=\"0.35\"/>").S("<ellipse cx=\"").N(cx_437).S("\" cy=\"").N(H378(sy_450)).S("\" rx=\"").N(H378(srx_451)).S("\" ry=\"").N(H378(sry_452)).S("\" fill=\"url(#dbs").V(u_436).S(")\"/>").S(gr_454.Str).S(sp_453.Str).S("</g>").S("<path d=\"").V(Call(arc_447, V.Undef, ((V)(rim_440)), ((V)(rx_438)), ((V)(ry_439)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#f6dfb4\" stroke-width=\"").N(H378((1.9 * s_434))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(Call(arc_447, V.Undef, ((V)((rim_440 + (0.35 * s_434)))), ((V)((rx_438 - (1.1 * s_434)))), ((V)((ry_439 - (0.7 * s_434)))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#a87a42\" stroke-width=\"").N(H378((0.45 * s_434))).S("\" opacity=\"0.55\"/>").S(hzB_455.Str).S("</g>").End())));
if (!(Truthy(GetC(I_431, "dbOn", ref _ic[235])))) {
InvokeC(GetC(I_431, "root", ref _ic[236]), "setAttribute", ref _ic[237], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#dbk").V(u_436).S(")").End())));
}
Set(I_431, "dbOn", (true ? V.True : V.False));
st_457 = JsStrBuf.Local("");
{
double a_530 = 0;
a_530 = (-72D);
while (true) {
if (!((a_530 <= 72D))) break;
double q_532 = 0;
double x0_533 = 0;
double y0_534 = 0;
double x1_535 = 0;
double y1_536 = 0;
q_532 = (a_530 * D2R_11);
x0_533 = (cx_437 + (rx_438 * FdLibm.Sin(q_532)));
y0_534 = (rim_440 + (ry_439 * FdLibm.Cos(q_532)));
x1_535 = (cx_437 + (brx_442 * FdLibm.Sin(q_532)));
y1_536 = (by_444 + (bry_443 * FdLibm.Cos(q_532)));
st_457.S("<path d=\"M").N(H378(x0_533)).S(" ").N(H378((y0_534 + 1D))).S("L").N(H378(x1_535)).S(" ").N(H378(y1_536)).S("\" stroke=\"#9c6d38\" stroke-width=\"").N(H378((0.35 * s_434))).S("\" opacity=\"0.38\"/>");
a_530 = (a_530 + 12D);
}
}
{ Tup _t537 = CallT(lvl_448, V.Undef, ((V)(0.66))).Listed();
hy_458 = _t537.Get(0);
ha_459 = _t537.Get(1);
hb_460 = _t537.Get(2);
}
{ Tup _t538 = CallT(lvl_448, V.Undef, ((V)((0.66 + (1.5 / Max(1D, wh_441)))))).Listed();
hy2_461 = _t538.Get(0);
ha2_462 = _t538.Get(1);
hb2_463 = _t538.Get(2);
}
heap_464 = JsStrBuf.Local("");
dk_465 = (H374(ToNum((GetC(P_432, "dbs", ref _ic[238]) is var _t539 && Truthy(_t539) ? _t539 : ((V)(0D)))), 0D, 1D) * Min(1D, s_434));
if ((dk_465 > 0.01)) {
double N_540 = 0;
double x0_541 = 0;
double x1_542 = 0;
V rf_543 = default;
double mv_544 = 0;
JsStrBuf top_545 = null;
V pts_546 = default;
JsStrBuf gn_547 = null;
N_540 = 22D;
x0_541 = (cx_437 - (41D * s_434));
x1_542 = (cx_437 + (41D * s_434));
rf_543 = Fn((V _arrowThis555, int _argc548, V x_554, V _a551, V _a552, V _a553, V[] _rest549) => {
return ((V)((rim_440 + (ry_439 * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_554) - cx_437) / rx_438) * ((ToNum(x_554) - cx_437) / rx_438)))))))));
}, 1, "", true);
mv_544 = hz_435;
top_545 = new JsStrBuf("");
pts_546 = Arr();
{
double i_556 = 0;
i_556 = 0D;
while (true) {
if (!((i_556 <= N_540))) break;
double q_558 = 0;
double x_559 = 0;
double e_560 = 0;
double lump_561 = 0;
q_558 = (i_556 / N_540);
x_559 = (x0_541 + ((x1_542 - x0_541) * q_558));
e_560 = Pow(FdLibm.Sin((System.Math.PI * q_558)), 0.55);
lump_561 = ((1D + (0.22 * FdLibm.Sin((((q_558 * 19D) + 1.3) + ((T_446 * 5D) * mv_544))))) + (0.12 * FdLibm.Sin(((q_558 * 41D) + ((T_446 * 8D) * mv_544)))));
InvokeC(pts_546, "push", ref _ic[239], Arr(((V)(x_559)), ((V)((ToNum(Call(rf_543, V.Undef, ((V)(x_559)))) - ((((dk_465 * 5.5) * s_434) * e_560) * lump_561))))));
i_556++;
}
}
InvokeC(pts_546, "forEach", ref _ic[240], Fn((V _arrowThis570, int _argc562, V p_568, V i_569, V _a566, V _a567, V[] _rest563) => {
top_545.S((Truthy(i_569) ? "L" : "M")).N(H378(ToNum(GetIdx(p_568, 0D)))).S(" ").N(H378(ToNum(GetIdx(p_568, 1D))));
return default;
}, 2, "", true));
gn_547 = JsStrBuf.Local("");
{
double i_571 = 0;
i_571 = 2D;
while (true) {
if (!((i_571 < (N_540 - 1D)))) break;
V p_573 = default;
p_573 = GetIdx(pts_546, i_571);
gn_547.S("<circle cx=\"").N(H378(ToNum(Add(GetIdx(p_573, 0D), ((V)((FdLibm.Sin((i_571 * 3.7)) * 1.2))))))).S("\" cy=\"").N(H378(ToNum(Add(Add(GetIdx(p_573, 1D), ((V)(1.4))), ((V)(((i_571 % 3D) * 0.7))))))).S("\" r=\"").N(H378((0.32 * s_434))).S("\" fill=\"").S((NumTruthy((i_571 % 4D)) ? "#b9b0a3" : "#fbf9f5")).S("\" opacity=\"0.7\"/>");
i_571 = (i_571 + 2D);
}
}
heap_464.Set(JsStrBuf.Begin().S("<g opacity=\"").N(H378((al_445 * Min(1D, (dk_465 * 2.5))))).S("\"><path d=\"").S(top_545.Str).S("L").N(H378(x1_542)).S(" ").N(H378((by_444 + 4D))).S("L").N(H378(x0_541)).S(" ").N(H378((by_444 + 4D))).S("Z\" fill=\"url(#dbs").V(u_436).S(")\"/>").S("<path d=\"").S(top_545.Str).S("\" fill=\"none\" stroke=\"#a99f91\" stroke-width=\"").N(H378((1.2 * s_434))).S("\" stroke-linejoin=\"round\" opacity=\"0.35\" transform=\"translate(0 -0.5)\"/>").S("<path d=\"").S(top_545.Str).S("\" fill=\"none\" stroke=\"#fcfaf6\" stroke-width=\"").N(H378((0.6 * s_434))).S("\" stroke-linejoin=\"round\" opacity=\"0.9\" transform=\"translate(0 0.45)\"/>").S(gn_547.Str).S("</g>").End());
}
return ((V)(JsStrBuf.Begin().S(heap_464.Str).S("<g opacity=\"").N(al_445).S("\"><path d=\"").V(Call(arc_447, V.Undef, ((V)(rim_440)), ((V)(rx_438)), ((V)(ry_439)), ((V)(0D)))).S("L").N(H378((cx_437 + brx_442))).S(" ").N(H378(by_444)).S("A").N(H378(brx_442)).S(" ").N(H378(bry_443)).S(" 0 0 1 ").N(H378((cx_437 - brx_442))).S(" ").N(H378(by_444)).S("Z\" fill=\"url(#dbw").V(u_436).S(")\"/>").S(st_457.Str).S("<path d=\"").V(Call(arc_447, V.Undef, hy_458, ha_459, hb_460, ((V)(0D)))).S("L").N(H378(ToNum(Add(((V)(cx_437)), ha2_462)))).S(" ").N(H378(ToNum(hy2_461))).S("A").N(H378(ToNum(ha2_462))).S(" ").N(H378(ToNum(hb2_463))).S(" 0 0 1 ").N(H378((cx_437 - ToNum(ha2_462)))).S(" ").N(H378(ToNum(hy2_461))).S("Z\" fill=\"#9b6c3a\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_447, V.Undef, hy_458, ha_459, hb_460, ((V)(0D)))).S("\" fill=\"none\" stroke=\"#e8c58e\" stroke-width=\"").N(H378((0.4 * s_434))).S("\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_447, V.Undef, ((V)((rim_440 + (0.9 * s_434)))), ((V)((rx_438 - 0.1))), ((V)(ry_439)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#a97b43\" stroke-width=\"").N(H378((0.6 * s_434))).S("\" opacity=\"0.6\"/>").S("<path d=\"").V(Call(arc_447, V.Undef, ((V)(rim_440)), ((V)(rx_438)), ((V)(ry_439)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#f8e4bf\" stroke-width=\"").N(H378((1.9 * s_434))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").N(H378((cx_437 - (rx_438 * 0.5)))).S(" ").N(H378(((rim_440 + (ry_439 * 0.86)) - 0.25))).S("Q").N(H378((cx_437 - (rx_438 * 0.2)))).S(" ").N(H378(((rim_440 + ry_439) + 0.05))).S(" ").N(H378((cx_437 + (rx_438 * 0.05)))).S(" ").N(H378(((rim_440 + (ry_439 * 0.99)) - 0.25))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H378((0.6 * s_434))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.65\"/>").S("<path d=\"M").N(H378((cx_437 - (brx_442 * 0.62)))).S(" ").N(H378((by_444 + (bry_443 * 0.6)))).S("Q").N(H378((cx_437 - (brx_442 * 0.3)))).S(" ").N(H378((by_444 + (bry_443 * 0.86)))).S(" ").N(H378((cx_437 - (brx_442 * 0.05)))).S(" ").N(H378((by_444 + (bry_443 * 0.86)))).S("\" stroke=\"#fff3da\" stroke-width=\"").N(H378((0.9 * s_434))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.35\"/>").S(hzF_456.Str).S("</g>").End()));
return default;
}, 3, "dustBath", false);
water_57 = Fn((V _self574, int _argc575, V I_581, V P_582, V now_583, V _a580, V[] _rest576) => {
double wd_584 = 0;
V on_585 = default;
V sh_586 = default;
V stm_587 = default;
V wet_588 = default;
V fh_589 = default;
V spg_590 = default;
V C_591 = default;
V W_592 = default;
V ok_593 = default;
double T_594 = 0;
V M_595 = default;
V m0_596 = default;
V sl_597 = default;
V sr_598 = default;
double hw0_599 = 0;
V cx0_600 = default;
JsStrBuf back_601 = null;
JsStrBuf h_602 = null;
double Y_603 = 0;
V cx_604 = default;
V hw_605 = default;
Tup HD_606 = default;
if (_self574.IsNullish) _self574 = GlobalV;
wd_584 = H374(ToNum((GetC(P_582, "wd", ref _ic[241]) is var _t607 && Truthy(_t607) ? _t607 : ((V)(0D)))), 0D, 1.2);
on_585 = ((wd_584 > 0.02) ? V.True : V.False);
sh_586 = (GetC(P_582, "shw", ref _ic[242]) is var _t608 && Truthy(_t608) ? _t608 : ((V)(0D)));
stm_587 = (GetC(P_582, "stm", ref _ic[243]) is var _t609 && Truthy(_t609) ? _t609 : ((V)(0D)));
wet_588 = (GetC(P_582, "wet", ref _ic[244]) is var _t610 && Truthy(_t610) ? _t610 : ((V)(0D)));
fh_589 = (GetC(P_582, "fh", ref _ic[245]) is var _t611 && Truthy(_t611) ? _t611 : ((V)(0D)));
spg_590 = (GetC(P_582, "spg", ref _ic[246]) is var _t612 && Truthy(_t612) ? _t612 : ((V)(0D)));
if (((((((!(Truthy(on_585)) && LtN(sh_586, 0.02)) && LtN(stm_587, 0.02)) && LtN(wet_588, 0.02)) && LtN(fh_589, 0.02)) && LtN(spg_590, 0.02)) && !(Truthy((GetC(I_581, "wc", ref _ic[247]) is var _t613 && !Truthy(_t613) ? _t613 : GetC(GetC(I_581, "wc", ref _ic[248]), "on", ref _ic[249])))))) {
return ((V)(""));
}
if (Truthy((on_585 is var _t614 && !Truthy(_t614) ? _t614 : (!(Truthy(GetC(I_581, "wc", ref _ic[250]))) ? V.True : V.False)))) {
Set(I_581, "wc", Call(wPrep_53, V.Undef, I_581));
}
C_591 = GetC(I_581, "wc", ref _ic[251]);
W_592 = (GetC(I_581, "W", ref _ic[252]) is var _t615 && Truthy(_t615) ? _t615 : NewObj(0).V);
ok_593 = Fn((V _arrowThis623, int _argc616, V p_622, V _a619, V _a620, V _a621, V[] _rest617) => {
return ((p_622 is var _t624 && !Truthy(_t624) ? _t624 : (IsFiniteV(GetIdx(p_622, 0D)) ? V.True : V.False)) is var _t625 && !Truthy(_t625) ? _t625 : (IsFiniteV(GetIdx(p_622, 1D)) ? V.True : V.False));
}, 1, "", true);
T_594 = (ToNum(now_583) / 1000D);
M_595 = (Truthy(Call(ok_593, V.Undef, GetC(W_592, "mouth", ref _ic[256]))) ? GetC(W_592, "mouth", ref _ic[253]) : (Truthy(Call(ok_593, V.Undef, GetC(W_592, "nose", ref _ic[255]))) ? GetC(W_592, "nose", ref _ic[254]) : V.Null));
m0_596 = Add((Truthy(M_595) ? GetIdx(M_595, 1D) : ((V)(58D))), GetC(P_582, "lift", ref _ic[257]));
sl_597 = GetC(W_592, "sideL", ref _ic[258]);
sr_598 = GetC(W_592, "sideR", ref _ic[259]);
hw0_599 = (Truthy((Call(ok_593, V.Undef, sl_597) is var _t626 && !Truthy(_t626) ? _t626 : Call(ok_593, V.Undef, sr_598))) ? ((System.Math.Abs((ToNum(GetIdx(sr_598, 0D)) - ToNum(GetIdx(sl_597, 0D)))) * 0.56) + 4D) : 22D);
cx0_600 = (Truthy(Call(ok_593, V.Undef, GetC(W_592, "body", ref _ic[262]))) ? GetIdx(GetC(W_592, "body", ref _ic[260]), 0D) : Add(((V)(50D)), GetC(P_582, "x", ref _ic[261])));
back_601 = JsStrBuf.Local("");
h_602 = new JsStrBuf("");
Y_603 = 0D;
cx_604 = cx0_600;
hw_605 = ((V)(H374(hw0_599, 14D, 38D)));
if (Truthy(C_591)) {
Set(C_591, "m0", (GetC(C_591, "m0", ref _ic[265]).IsNullish ? m0_596 : Add(GetC(C_591, "m0", ref _ic[263]), ((V)(((ToNum(m0_596) - ToNum(GetC(C_591, "m0", ref _ic[264]))) * 0.05))))));
Set(C_591, "cx", (GetC(C_591, "cx", ref _ic[268]).IsNullish ? cx0_600 : Add(GetC(C_591, "cx", ref _ic[266]), ((V)(((ToNum(cx0_600) - ToNum(GetC(C_591, "cx", ref _ic[267]))) * 0.2))))));
Set(C_591, "hw", (GetC(C_591, "hw", ref _ic[271]).IsNullish ? hw_605 : Add(GetC(C_591, "hw", ref _ic[269]), ((V)(((ToNum(hw_605) - ToNum(GetC(C_591, "hw", ref _ic[270]))) * 0.1))))));
cx_604 = GetC(C_591, "cx", ref _ic[272]);
hw_605 = GetC(C_591, "hw", ref _ic[273]);
}
if (Truthy((C_591 is var _t627 && !Truthy(_t627) ? _t627 : (!SEq(on_585, GetC(C_591, "on", ref _ic[274])) ? V.True : V.False)))) {
Set(C_591, "on", on_585);
if (Truthy(on_585)) {
InvokeC(GetC(C_591, "g", ref _ic[276]), "setAttribute", ref _ic[277], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#wcl").V(GetC(I_581, "u", ref _ic[275])).S(")").End())));
} else {
InvokeC(GetC(C_591, "g", ref _ic[278]), "removeAttribute", ref _ic[279], ((V)("clip-path")));
Set(GetC(C_591, "b", ref _ic[280]), "innerHTML", ((V)("")));
}
}
if (Truthy((on_585 is var _t628 && !Truthy(_t628) ? _t628 : C_591))) {
double G0_629 = 0;
V top_630 = default;
V rx_631 = default;
double ry_632 = 0;
V half_633 = default;
double fm_634 = 0;
double dk_635 = 0;
G0_629 = 96D;
top_630 = Add(Add(GetC(C_591, "m0", ref _ic[281]), (GetC(P_582, "sk", ref _ic[282]) is var _t636 && Truthy(_t636) ? _t636 : ((V)(0D)))), ((V)(5D)));
Y_603 = (G0_629 - (Min(wd_584, 1D) * (G0_629 - ToNum(top_630))));
InvokeC(GetC(C_591, "rc", ref _ic[283]), "setAttribute", ref _ic[284], ((V)("height")), ((V)(H378(((400D + Y_603) + 1.2)))));
rx_631 = Add(hw_605, ((V)(6D)));
ry_632 = Max(2.6, (ToNum(rx_631) * 0.19));
half_633 = Fn((V _arrowThis647, int _argc637, V y_643, V rxx_644, V ryy_645, V up_646, V[] _rest638) => {
return ((V)(JsStrBuf.Begin().S("M").N(H378((ToNum(cx_604) - ToNum(rxx_644)))).S(" ").N(H378(ToNum(y_643))).S("A").N(H378(ToNum(rxx_644))).S(" ").N(H378(ToNum(ryy_645))).S(" 0 0 ").N((Truthy(up_646) ? 1D : 0D)).S(" ").N(H378(ToNum(Add(cx_604, rxx_644)))).S(" ").N(H378(ToNum(y_643))).End()));
}, 4, "", true);
back_601.S("<path d=\"").V(Call(half_633, V.Undef, ((V)(Y_603)), rx_631, ((V)(ry_632)), ((V)(1D)))).S("Z\" fill=\"#8fd0ee\" opacity=\"0.55\"/><path d=\"").V(Call(half_633, V.Undef, ((V)(Y_603)), rx_631, ((V)(ry_632)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
h_602.S("<path d=\"").V(Call(half_633, V.Undef, ((V)(Y_603)), rx_631, ((V)(ry_632)), ((V)(0D)))).S("Z\" fill=\"#7cc6ea\" opacity=\"0.62\"/><path d=\"").V(Call(half_633, V.Undef, ((V)((Y_603 + 0.2))), ((V)((ToNum(rx_631) - 0.6))), ((V)((ry_632 * 0.86))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
h_602.S("<path d=\"M").N(H378(((ToNum(cx_604) - ToNum(hw_605)) + 1.5))).S(" ").N(H378((Y_603 + 0.3))).S("Q").N(H378(ToNum(cx_604))).S(" ").N(H378((Y_603 + 2.2))).S(" ").N(H378((ToNum(Add(cx_604, hw_605)) - 1.5))).S(" ").N(H378((Y_603 + 0.3))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
{
double i_648 = 0;
i_648 = 0D;
while (true) {
if (!((i_648 < 2D))) break;
double u_650 = 0;
double k_651 = 0;
double op_652 = 0;
u_650 = (((T_594 / 1.8) + (i_648 / 2D)) % 1D);
k_651 = (1D + (u_650 * 0.55));
op_652 = H378(((1D - u_650) * 0.6));
back_601.S("<path d=\"").V(Call(half_633, V.Undef, ((V)(Y_603)), ((V)((ToNum(rx_631) * k_651))), ((V)((ry_632 * k_651))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_652).S("\"/>");
h_602.S("<path d=\"").V(Call(half_633, V.Undef, ((V)(Y_603)), ((V)((ToNum(rx_631) * k_651))), ((V)((ry_632 * k_651))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_652).S("\"/>");
i_648++;
}
}
fm_634 = H374(ToNum((GetC(P_582, "fm", ref _ic[285]) is var _t653 && Truthy(_t653) ? _t653 : ((V)(0D)))), 0D, 1.4);
if ((fm_634 > 0.02)) {
double N_654 = 0;
N_654 = 24D;
{
double i_655 = 0;
i_655 = 0D;
while (true) {
if (!((i_655 < N_654))) break;
double a_657 = 0;
V rr_658 = default;
V x_659 = default;
double y_660 = 0;
double r_661 = 0;
V s_662 = default;
a_657 = (((i_655 / N_654) * TAU_12) + (FdLibm.Sin(((T_594 * 0.6) + i_655)) * 0.05));
rr_658 = Add(Add(hw_605, ((V)(0.5))), ((V)((((i_655 * 7D) % 5D) * 1.1))));
x_659 = Add(cx_604, ((V)((FdLibm.Cos(a_657) * ToNum(rr_658)))));
y_660 = (Y_603 + ((FdLibm.Sin(a_657) * ry_632) * 0.95));
r_661 = (((2.1 + (((i_655 * 5D) % 4D) * 0.6)) * fm_634) * (0.9 + (0.1 * FdLibm.Sin(((T_594 * 2.2) + (i_655 * 1.7))))));
s_662 = Call(bub_55, V.Undef, x_659, ((V)((y_660 - (r_661 * 0.4)))), ((V)(r_661)), ((V)(Min(1D, fm_634))));
if ((FdLibm.Sin(a_657) < 0D)) {
back_601.V(s_662);
} else {
h_602.V(s_662);
}
i_655++;
}
}
InvokeC(Arr(Arr(((V)((-1.06))), ((V)(0.4)), ((V)(3.6))), Arr(((V)((-0.9))), ((V)(0.8)), ((V)(2.6))), Arr(((V)(1.1)), ((V)(0.3)), ((V)(3.2))), Arr(((V)(0.85)), ((V)(0.85)), ((V)(2.8))), Arr(((V)((-0.45))), ((V)(1.05)), ((V)(2.4))), Arr(((V)(0.2)), ((V)(1.15)), ((V)(2.2))), Arr(((V)(1.28)), ((V)((-0.3))), ((V)(2.4))), Arr(((V)((-1.25))), ((V)((-0.25))), ((V)(2.6)))), "forEach", ref _ic[286], Fn((V _arrowThis677, int _argc663, V _a665, V i_669, V _a667, V _a668, V[] _rest664) => {
V fx_672 = default;
V fy_674 = default;
V r_676 = default;
{ V _t670 = ListOf(_a665);
{ V _t671 = GetIdx(_t670, 0D);
fx_672 = _t671; }
{ V _t673 = GetIdx(_t670, 1D);
fy_674 = _t673; }
{ V _t675 = GetIdx(_t670, 2D);
r_676 = _t675; }
}
h_602.V(Call(bub_55, V.Undef, Add(cx_604, ((V)((ToNum(fx_672) * ToNum(rx_631))))), ((V)(((Y_603 + (ToNum(fy_674) * ry_632)) - 1D))), ((V)(((ToNum(r_676) * fm_634) * (0.92 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((T_594 * 1.9))), i_669)))))))), ((V)(Min(1D, fm_634)))));
return default;
}, 2, "", true));
}
dk_635 = H374(ToNum((GetC(P_582, "dk", ref _ic[287]) is var _t678 && Truthy(_t678) ? _t678 : ((V)(0D)))), 0D, 1D);
if ((dk_635 > 0.02)) {
V dx_679 = default;
double dy_680 = 0;
double s_681 = 0;
dx_679 = Add(cx_604, ((V)((ToNum(rx_631) * ToNum(Add(((V)(0.62)), (GetC(P_582, "dkx", ref _ic[288]) is var _t682 && Truthy(_t682) ? _t682 : ((V)(0D)))))))));
dy_680 = (((Y_603 + (ry_632 * 0.75)) + (FdLibm.Sin((T_594 * 2.4)) * 0.6)) + ((1D - dk_635) * 5D));
s_681 = (1.8 * dk_635);
h_602.S("<g transform=\"translate(").N(H378(ToNum(dx_679))).S(" ").N(H378(dy_680)).S(") rotate(").N(H378((FdLibm.Sin((T_594 * 1.7)) * 6D))).S(") scale(").N(H378((-s_681))).S(" ").N(H378(s_681)).S(")\" opacity=\"").N(H378(dk_635)).S("\">").V(DUCK_54).S("</g>");
}
if (GtN((GetC(P_582, "dv", ref _ic[289]) is var _t683 && Truthy(_t683) ? _t683 : ((V)(0D))), 0.3)) {
{
double i_684 = 0;
i_684 = 0D;
while (true) {
if (!((i_684 < 3D))) break;
double u_686 = 0;
u_686 = (((T_594 * 1.4) + (i_684 / 3D)) % 1D);
h_602.V(Call(bub_55, V.Undef, Add(cx_604, ((V)((FdLibm.Sin(((i_684 * 2.1) + T_594)) * 4D)))), ((V)(((Y_603 - 1D) - (u_686 * 3D)))), ((V)((0.9 + (u_686 * 0.8)))), ((V)(((1D - u_686) * 0.9)))));
i_684++;
}
}
}
}
if (Truthy(C_591)) {
Set(GetC(C_591, "b", ref _ic[290]), "innerHTML", ((V)(back_601.Str)));
}
HD_606 = (Truthy(Call(ok_593, V.Undef, GetC(W_592, "head", ref _ic[291]))) ? Tup.Of(GetC(W_592, "head", ref _ic[292])) : (Truthy(Call(ok_593, V.Undef, GetC(I_581, "topW", ref _ic[293]))) ? Tup.Of(GetC(I_581, "topW", ref _ic[294])) : new Tup(Add(((V)(50D)), GetC(P_582, "x", ref _ic[295])), ((V)(20D)))));
if (GtN(fh_589, 0.02)) {
double k_687 = 0;
k_687 = Min(ToNum(fh_589), 1.8);
InvokeC(Arr(Arr(((V)(0D)), ((V)((-2D))), ((V)(4D))), Arr(((V)((-4.2))), ((V)(0.3)), ((V)(3D))), Arr(((V)(4D)), ((V)((-0.1))), ((V)(3.2))), Arr(((V)((-1.9))), ((V)((-5.4))), ((V)(2.8))), Arr(((V)(2.2)), ((V)((-5D))), ((V)(2.5))), Arr(((V)(0.2)), ((V)((-8.4))), ((V)((2.3 * Max(0D, (k_687 - 0.6)))))), Arr(((V)((-0.6))), ((V)((-11D))), ((V)((1.6 * Max(0D, (k_687 - 1.1))))))), "forEach", ref _ic[296], Fn((V _arrowThis702, int _argc688, V _a690, V i_694, V _a692, V _a693, V[] _rest689) => {
V x_697 = default;
V y_699 = default;
V r_701 = default;
{ V _t695 = ListOf(_a690);
{ V _t696 = GetIdx(_t695, 0D);
x_697 = _t696; }
{ V _t698 = GetIdx(_t695, 1D);
y_699 = _t698; }
{ V _t700 = GetIdx(_t695, 2D);
r_701 = _t700; }
}
if (GtN(r_701, 0.1)) {
h_602.V(Call(bub_55, V.Undef, Add(HD_606.Get(0), ((V)((ToNum(x_697) * Min(1D, k_687))))), Add(Add(Add(HD_606.Get(1), ((V)(1.4))), ((V)((ToNum(y_699) * k_687)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((T_594 * 2D))), i_694))) * 0.3)))), ((V)(((ToNum(r_701) * Min(1D, k_687)) * (0.94 + (0.06 * FdLibm.Sin(ToNum(Add(((V)((T_594 * 3D))), i_694)))))))), ((V)(Min(1D, (ToNum(fh_589) * 1.4))))));
}
return default;
}, 2, "", true));
}
if (Truthy((((GtN(spg_590, 0.02) ? V.True : V.False) is var _t703 && !Truthy(_t703) ? _t703 : Call(ok_593, V.Undef, GetC(W_592, "pawR", ref _ic[297]))) is var _t704 && !Truthy(_t704) ? _t704 : ((!(Truthy(on_585)) || LtN(GetIdx(GetC(W_592, "pawR", ref _ic[298]), 1D), (Y_603 + 1.5))) ? V.True : V.False)))) {
V x_705 = default;
V y_706 = default;
double s_707 = 0;
{ V _t708 = GetC(W_592, "pawR", ref _ic[299]);
{ V _t709 = ListOf(_t708);
{ V _t710 = GetIdx(_t709, 0D);
x_705 = _t710; }
{ V _t711 = GetIdx(_t709, 1D);
y_706 = _t711; }
} }
s_707 = Min(1D, ToNum(spg_590));
h_602.S("<g transform=\"translate(").N(H378(ToNum(x_705))).S(" ").N(H378((ToNum(y_706) - 1.4))).S(") rotate(").N(H378(((-14D) + (FdLibm.Sin((T_594 * 9D)) * 6D)))).S(") scale(").N(H378(s_707)).S(")\"><rect x=\"-3.6\" y=\"-2.5\" width=\"7.2\" height=\"5\" rx=\"1.6\" fill=\"#ffd04a\" stroke=\"#e0a21e\" stroke-width=\"0.4\"/><rect x=\"-3.6\" y=\"1\" width=\"7.2\" height=\"1.5\" rx=\"0.7\" fill=\"#7cc35a\"/><circle cx=\"-1.6\" cy=\"-0.6\" r=\"0.5\" fill=\"#e0a21e\"/><circle cx=\"1.2\" cy=\"-1.3\" r=\"0.45\" fill=\"#e0a21e\"/><circle cx=\"0.4\" cy=\"0.2\" r=\"0.35\" fill=\"#e0a21e\"/>").V(Call(bub_55, V.Undef, ((V)(2.6)), ((V)((-2.8))), ((V)((1.2 * s_707))), ((V)(s_707)))).S("</g>");
}
if (GtN(sh_586, 0.02)) {
double n_712 = 0;
double Yb_713 = 0;
double hr_714 = 0;
n_712 = 13D;
Yb_713 = (Truthy(on_585) ? Y_603 : 95D);
hr_714 = Max(9D, (ToNum(hw_605) * 0.62));
{
double i_715 = 0;
i_715 = 0D;
while (true) {
if (!((i_715 < n_712))) break;
double x_717 = 0;
V inside_718 = default;
V yb_719 = default;
double L_720 = 0;
x_717 = ((((ToNum(cx_604) - ToNum(hw_605)) - 4D) + (((i_715 + 0.5) * ((2D * ToNum(hw_605)) + 8D)) / n_712)) + (FdLibm.Sin((i_715 * 3.1)) * 0.8));
inside_718 = ((System.Math.Abs((x_717 - ToNum(cx_604))) < hr_714) ? V.True : V.False);
yb_719 = (Truthy(inside_718) ? Add(Add(HD_606.Get(1), ((V)(2D))), ((V)((Pow(((x_717 - ToNum(cx_604)) / hr_714), 2D) * 8D)))) : ((V)(Yb_713)));
L_720 = (7D + ((i_715 % 3D) * 2D));
{
double j_721 = 0;
j_721 = 0D;
while (true) {
if (!((j_721 < 3D))) break;
double yy_723 = 0;
double y2_724 = 0;
yy_723 = ((-26D) + ((((T_594 * 95D) + (i_715 * 23D)) + (j_721 * 31D)) % ToNum(Add(yb_719, ((V)(26D))))));
y2_724 = Min(ToNum(yb_719), (yy_723 + L_720));
if ((y2_724 > yy_723)) {
h_602.S("<path d=\"M").N(H378(x_717)).S(" ").N(H378(yy_723)).S("L").N(H378((x_717 - 0.5))).S(" ").N(H378(y2_724)).S("\" stroke=\"#5fb8ea\" stroke-width=\"1.25\" stroke-linecap=\"round\" opacity=\"").N(H378((0.8 * ToNum(sh_586)))).S("\"/><path d=\"M").N(H378((x_717 - 0.2))).S(" ").N(H378(yy_723)).S("L").N(H378((x_717 - 0.6))).S(" ").N(H378(y2_724)).S("\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" opacity=\"").N(H378((0.9 * ToNum(sh_586)))).S("\"/>");
}
j_721++;
}
}
if (Truthy((inside_718 is var _t725 && !Truthy(_t725) ? _t725 : ((V)((i_715 % 2D)))))) {
double u_726 = 0;
u_726 = (((T_594 * 3D) + (i_715 * 0.37)) % 1D);
h_602.S("<circle cx=\"").N(H378((x_717 + (((Lt(((V)(x_717)), cx_604) ? (-1D) : 1D) * u_726) * 4D)))).S("\" cy=\"").N(H378((ToNum(yb_719) - (FdLibm.Sin((u_726 * System.Math.PI)) * 3D)))).S("\" r=\"0.55\" fill=\"#bfe8ff\" opacity=\"").N(H378(((1D - u_726) * ToNum(sh_586)))).S("\"/>");
}
i_715++;
}
}
}
if (GtN(stm_587, 0.02)) {
{
double i_727 = 0;
i_727 = 0D;
while (true) {
if (!((i_727 < 5D))) break;
double u_729 = 0;
V x_730 = default;
double y_731 = 0;
u_729 = (((T_594 / 3.2) + (i_727 / 5D)) % 1D);
x_730 = Add(Add(cx_604, ((V)((((i_727 - 2D) * ToNum(hw_605)) * 0.42)))), ((V)((FdLibm.Sin((T_594 + i_727)) * 3D))));
y_731 = ((Truthy(on_585) ? Y_603 : 70D) - (u_729 * 46D));
h_602.S("<circle cx=\"").N(H378(ToNum(x_730))).S("\" cy=\"").N(H378(y_731)).S("\" r=\"").N(H378((3D + (u_729 * 6D)))).S("\" fill=\"#ffffff\" opacity=\"").N(H378(((FdLibm.Sin((System.Math.PI * u_729)) * 0.32) * Min(1D, ToNum(stm_587))))).S("\"/>");
i_727++;
}
}
}
if (GtN(wet_588, 0.02)) {
V src_732 = default;
src_732 = InvokeC(Arr(GetC(W_592, "sideL", ref _ic[300]), GetC(W_592, "sideR", ref _ic[301]), M_595, GetC(W_592, "belly", ref _ic[302]), (Truthy(Call(ok_593, V.Undef, GetC(W_592, "earL", ref _ic[304]))) ? GetC(W_592, "earL", ref _ic[303]) : V.Null)), "filter", ref _ic[305], ok_593);
InvokeC(src_732, "forEach", ref _ic[306], Fn((V _arrowThis741, int _argc733, V p_739, V i_740, V _a737, V _a738, V[] _rest734) => {
double u_742 = 0;
V y_743 = default;
u_742 = (((T_594 / 0.95) + (ToNum(i_740) * 0.29)) % 1D);
y_743 = Add(Add(GetIdx(p_739, 1D), ((V)(2D))), ((V)((u_742 * 13D))));
if (Truthy((on_585 is var _t744 && !Truthy(_t744) ? _t744 : (GtN(y_743, Y_603) ? V.True : V.False)))) {
return default;
}
h_602.S("<path transform=\"translate(").N(H378(ToNum(Add(GetIdx(p_739, 0D), ((V)(((NumTruthy((ToNum(i_740) % 2D)) ? 1D : (-1D)) * 1.2))))))).S(" ").N(H378(ToNum(y_743))).S(") scale(").N(H378((0.9 * Min(1D, ToNum(wet_588))))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"#8fd3ff\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(H378(((1D - u_742) * Min(1D, ToNum(wet_588))))).S("\"/>");
return default;
}, 2, "", true));
}
return ((V)(h_602.Str));
return default;
}, 3, "water", false);
tick_59 = Fn((V _self745, int _argc746, V I_752, V now_753, V dt_754, V _a751, V[] _rest747) => {
V SO_755 = default;
V st_756 = default;
double t_757 = 0;
V FL_758 = default;
V P_759 = default;
double lw_760 = 0;
V tx_761 = default;
V ty_762 = default;
double pv_763 = 0;
double ht_764 = 0;
V hx_765 = default;
double ed_766 = 0;
double ld_767 = 0;
double sd_768 = 0;
double tt_769 = 0;
V fx_770 = default;
V pr_771 = default;
if (_self745.IsNullish) _self745 = GlobalV;
SO_755 = Fn((V _arrowThis779, int _argc772, V n_778, V _a775, V _a776, V _a777, V[] _rest773) => {
return ((GetC(I_752, "key", ref _ic[307]) is var _t780 && !Truthy(_t780) ? _t780 : GetK(STATES_38, ((V)(JsStrBuf.Begin().V(n_778).S("@").V(GetC(I_752, "key", ref _ic[308])).End())))) is var _t781 && Truthy(_t781) ? _t781 : GetK(STATES_38, n_778));
}, 1, "", true);
st_756 = Call(SO_755, V.Undef, GetC(GetC(I_752, "cur", ref _ic[309]), "name", ref _ic[310]));
t_757 = (ToNum(now_753) - ToNum(GetC(GetC(I_752, "cur", ref _ic[311]), "t0", ref _ic[312])));
if (Truthy((GetC(st_756, "dur", ref _ic[313]) is var _t782 && !Truthy(_t782) ? _t782 : (Ge(((V)(t_757)), GetC(st_756, "dur", ref _ic[314])) ? V.True : V.False)))) {
Call(setState_45, V.Undef, I_752, (Truthy(GetC(GetC(I_752, "queue", ref _ic[318]), "length", ref _ic[319])) ? InvokeC(GetC(I_752, "queue", ref _ic[315]), "shift", ref _ic[316]) : (GetC(st_756, "next", ref _ic[317]) is var _t783 && Truthy(_t783) ? _t783 : ((V)("idle")))), now_753, (true ? V.True : V.False));
st_756 = Call(SO_755, V.Undef, GetC(GetC(I_752, "cur", ref _ic[320]), "name", ref _ic[321]));
t_757 = 0D;
}
FL_758 = (Truthy(GetC(G("window"), "SquishConfig", ref _ic[331])) ? InvokeC(GetC(G("window"), "SquishConfig", ref _ic[326]), "filter", ref _ic[327], GetC(I_752, "ak", ref _ic[322]), (((GetC(I_752, "hfid", ref _ic[323]) is var _t784 && !Truthy(_t784) ? _t784 : GetC(I_752, "key", ref _ic[324])) is var _t785 && !Truthy(_t785) ? _t785 : GetK(FIDK_97, GetC(I_752, "key", ref _ic[325]))) is var _t786 && Truthy(_t786) ? _t786 : FIDGETS_96)) : (((GetC(I_752, "hfid", ref _ic[328]) is var _t787 && !Truthy(_t787) ? _t787 : GetC(I_752, "key", ref _ic[329])) is var _t788 && !Truthy(_t788) ? _t788 : GetK(FIDK_97, GetC(I_752, "key", ref _ic[330]))) is var _t789 && Truthy(_t789) ? _t789 : FIDGETS_96));
if (Truthy((((((SEqS(GetC(GetC(I_752, "cur", ref _ic[332]), "name", ref _ic[333]), "idle") ? V.True : V.False) is var _t790 && !Truthy(_t790) ? _t790 : GetC(I_752, "fidgets", ref _ic[334])) is var _t791 && !Truthy(_t791) ? _t791 : (!(Truthy(GetC(I_752, "press", ref _ic[335]))) ? V.True : V.False)) is var _t792 && !Truthy(_t792) ? _t792 : (!(Truthy(GetC(I_752, "down", ref _ic[336]))) ? V.True : V.False)) is var _t793 && !Truthy(_t793) ? _t793 : GetC(FL_758, "length", ref _ic[337])))) {
if (!(Truthy(GetC(I_752, "fidAt", ref _ic[338])))) {
Set(I_752, "fidAt", Add(now_753, ((V)((Truthy(GetC(I_752, "hfid", ref _ic[341])) ? (3200D + (ToNum(InvokeC(G("Math"), "random", ref _ic[339])) * 3600D)) : (4200D + (ToNum(InvokeC(G("Math"), "random", ref _ic[340])) * 4200D)))))));
} else {
if (Gt(now_753, GetC(I_752, "fidAt", ref _ic[342]))) {
V f_794 = default;
Set(I_752, "fidAt", ((V)(0D)));
f_794 = V.Undef;
do {
f_794 = GetIdx(FL_758, System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[343])) * ToNum(GetC(FL_758, "length", ref _ic[344])))));
} while ((GtN(GetC(FL_758, "length", ref _ic[345]), 1D) && SEq(f_794, GetC(I_752, "lastFid", ref _ic[346]))));
Set(I_752, "lastFid", f_794);
Call(setState_45, V.Undef, I_752, f_794, now_753, (true ? V.True : V.False));
st_756 = Call(SO_755, V.Undef, f_794);
t_757 = 0D;
}
}
} else {
if (!SEqS(GetC(GetC(I_752, "cur", ref _ic[347]), "name", ref _ic[348]), "idle")) {
Set(I_752, "fidAt", ((V)(0D)));
}
}
if (Truthy(GetC(st_756, "emit", ref _ic[349]))) {
double tl_795 = 0;
tl_795 = (Truthy(GetC(st_756, "loop", ref _ic[351])) ? (t_757 % ToNum(GetC(st_756, "loop", ref _ic[350]))) : t_757);
InvokeC(GetC(st_756, "emit", ref _ic[354]), "forEach", ref _ic[355], Fn((V _arrowThis804, int _argc796, V m_802, V i_803, V _a800, V _a801, V[] _rest797) => {
if (((Ge(((V)(tl_795)), GetIdx(m_802, 0D)) && Le(((V)(tl_795)), GetIdx(m_802, 1D))) && Ge(((V)((ToNum(now_753) - ToNum((GetK(GetC(I_752, "emL", ref _ic[352]), i_803) is var _t805 && Truthy(_t805) ? _t805 : ((V)(0D))))))), GetIdx(m_802, 2D)))) {
SetK(GetC(I_752, "emL", ref _ic[353]), i_803, now_753);
Call(emit_51, V.Undef, I_752, GetIdx(m_802, 3D), GetIdx(m_802, 4D), GetIdx(m_802, 5D));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_756, "ev", ref _ic[356]))) {
double c_806 = 0;
double tl_807 = 0;
c_806 = (Truthy(GetC(st_756, "loop", ref _ic[358])) ? System.Math.Floor((t_757 / ToNum(GetC(st_756, "loop", ref _ic[357])))) : 0D);
tl_807 = (Truthy(GetC(st_756, "loop", ref _ic[360])) ? (t_757 % ToNum(GetC(st_756, "loop", ref _ic[359]))) : t_757);
if (!SEqN(GetC(I_752, "evC", ref _ic[361]), c_806)) {
Set(I_752, "evC", ((V)(c_806)));
Set(I_752, "evF", NewObj(0).V);
}
InvokeC(GetC(st_756, "ev", ref _ic[364]), "forEach", ref _ic[365], Fn((V _arrowThis816, int _argc808, V e_814, V i_815, V _a812, V _a813, V[] _rest809) => {
if ((Ge(((V)(tl_807)), GetIdx(e_814, 0D)) && !(Truthy(GetK(GetC(I_752, "evF", ref _ic[362]), i_815))))) {
SetK(GetC(I_752, "evF", ref _ic[363]), i_815, ((V)(1D)));
Call(fire_46, V.Undef, I_752, e_814, now_753);
}
return default;
}, 2, "", true));
}
P_759 = Call(poseAt_43, V.Undef, GetC(GetC(I_752, "cur", ref _ic[366]), "name", ref _ic[367]), ((V)(t_757)), GetC(I_752, "key", ref _ic[368]));
if (Truthy(GetC(I_752, "prev", ref _ic[369]))) {
V w_817 = default;
w_817 = InvokeC(EZ_18, "io", ref _ic[372], ((V)(H374(((ToNum(now_753) - ToNum(GetC(I_752, "bt0", ref _ic[370]))) / ToNum(GetC(I_752, "bd", ref _ic[371]))), 0D, 1D))));
if (GeN(w_817, 1D)) {
Set(I_752, "prev", V.Null);
} else {
V Q_818 = default;
Q_818 = (GetC(GetC(I_752, "prev", ref _ic[373]), "frozen", ref _ic[374]) is var _t819 && Truthy(_t819) ? _t819 : Call(poseAt_43, V.Undef, GetC(GetC(I_752, "prev", ref _ic[375]), "name", ref _ic[376]), ((V)((ToNum(now_753) - ToNum(GetC(GetC(I_752, "prev", ref _ic[377]), "t0", ref _ic[378]))))), GetC(I_752, "key", ref _ic[379])));
{
foreach (V _k820 in ForInKeys(P_759)) {
V k_821 = default;
k_821 = _k820;
if (SEqS(k_821, "spin")) {
double d_822 = 0;
d_822 = (ToNum(GetC(P_759, "spin", ref _ic[380])) - ToNum(GetC(Q_818, "spin", ref _ic[381])));
d_822 = ((((d_822 % 360D) + 540D) % 360D) - 180D);
Set(P_759, "spin", Add(GetC(Q_818, "spin", ref _ic[382]), ((V)((d_822 * ToNum(w_817))))));
} else {
SetK(P_759, k_821, Call(lerp_15, V.Undef, (GetK(Q_818, k_821).IsNullish ? GetK(P_759, k_821) : GetK(Q_818, k_821)), GetK(P_759, k_821), w_817));
}
}
}
}
}
if (Truthy(GetC(I_752, "ext", ref _ic[383]))) {
{
foreach (V _k823 in ForInKeys(GetC(I_752, "ext", ref _ic[384]))) {
V k_824 = default;
k_824 = _k823;
SetK(P_759, k_824, Add((GetK(P_759, k_824) is var _t825 && Truthy(_t825) ? _t825 : ((V)(0D))), GetK(GetC(I_752, "ext", ref _ic[385]), k_824)));
}
}
}
Set(I_752, "lastP", Object_assign(NewObj(0).V, P_759));
InvokeC(GetC(I_752, "flw", ref _ic[387]), "step", ref _ic[388], ((V)((Truthy(GetC(st_756, "look", ref _ic[386])) ? 1D : 0D))), dt_754);
lw_760 = H374(ToNum(GetC(GetC(I_752, "flw", ref _ic[389]), "v", ref _ic[390])), 0D, 1D);
tx_761 = ((V)(0D));
ty_762 = ((V)(0D));
if (Truthy(GetC(I_752, "ptr", ref _ic[391]))) {
tx_761 = GetC(GetC(I_752, "ptr", ref _ic[392]), "x", ref _ic[393]);
ty_762 = GetC(GetC(I_752, "ptr", ref _ic[394]), "y", ref _ic[395]);
} else {
if (Gt(now_753, GetC(I_752, "glAt", ref _ic[396]))) {
V g_826 = default;
g_826 = (LtN(InvokeC(G("Math"), "random", ref _ic[399]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(G("Math"), "random", ref _ic[397])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[398])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetIdx(g_826, 0D)) - ToNum(GetIdx(GetC(I_752, "gl", ref _ic[400]), 0D)))) > 0.9) && ((ToNum(now_753) - ToNum(GetC(I_752, "blinkT", ref _ic[401]))) > 800D))) {
Set(I_752, "blinkT", Add(now_753, ((V)(60D))));
Set(I_752, "dbl", (false ? V.True : V.False));
}
Set(I_752, "gl", g_826);
Set(I_752, "glAt", Add(Add(now_753, ((V)(1400D))), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[402])) * 2600D)))));
}
tx_761 = GetIdx(GetC(I_752, "gl", ref _ic[403]), 0D);
ty_762 = GetIdx(GetC(I_752, "gl", ref _ic[404]), 1D);
}
InvokeC(GetC(I_752, "fex", ref _ic[405]), "step", ref _ic[406], tx_761, dt_754);
InvokeC(GetC(I_752, "fey", ref _ic[407]), "step", ref _ic[408], ty_762, dt_754);
InvokeC(GetC(I_752, "fhx", ref _ic[409]), "step", ref _ic[410], tx_761, dt_754);
InvokeC(GetC(I_752, "fhy", ref _ic[411]), "step", ref _ic[412], ty_762, dt_754);
if (Truthy(InvokeC(HYAW_41, "has", ref _ic[414], GetC(I_752, "key", ref _ic[413])))) {
OpSet(P_759, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_752, "fhx", ref _ic[415]), "v", ref _ic[416])) * 0.62) * lw_760))));
OpSet(P_759, "turn", 0, ((V)(((ToNum(GetC(GetC(I_752, "fhx", ref _ic[417]), "v", ref _ic[418])) * 0.06) * lw_760))));
} else {
OpSet(P_759, "turn", 0, ((V)(((ToNum(GetC(GetC(I_752, "fhx", ref _ic[419]), "v", ref _ic[420])) * 0.6) * lw_760))));
}
OpSet(P_759, "lx", 0, ((V)((ToNum(GetC(GetC(I_752, "fex", ref _ic[421]), "v", ref _ic[422])) * lw_760))));
OpSet(P_759, "ly", 0, ((V)((ToNum(GetC(GetC(I_752, "fey", ref _ic[423]), "v", ref _ic[424])) * lw_760))));
OpSet(P_759, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_752, "fhy", ref _ic[425]), "v", ref _ic[426])) * 0.35) * lw_760))));
OpSet(P_759, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_752, "fhx", ref _ic[427]), "v", ref _ic[428])) * 2.5) * lw_760))));
if (Gt(now_753, GetC(I_752, "blinkAt", ref _ic[429]))) {
Set(I_752, "blinkT", now_753);
Set(I_752, "dbl", (LtN(InvokeC(G("Math"), "random", ref _ic[430]), 0.2) ? V.True : V.False));
Set(I_752, "blinkAt", Add(Add(now_753, ((V)(2200D))), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[431])) * 3200D)))));
}
if (!(Truthy(GetC(st_756, "noBlink", ref _ic[432])))) {
V b_827 = default;
b_827 = Call(blinkC_58, V.Undef, ((V)((ToNum(now_753) - ToNum(GetC(I_752, "blinkT", ref _ic[433]))))));
if (Truthy(GetC(I_752, "dbl", ref _ic[434]))) {
b_827 = ((V)(Max(ToNum(b_827), ToNum(Call(blinkC_58, V.Undef, ((V)(((ToNum(now_753) - ToNum(GetC(I_752, "blinkT", ref _ic[435]))) - 260D))))))));
}
Set(P_759, "close", ((V)(Max(ToNum(GetC(P_759, "close", ref _ic[436])), ToNum(b_827)))));
}
Set(GetC(I_752, "fp", ref _ic[438]), "w", ((V)((Truthy(GetC(I_752, "press", ref _ic[437])) ? 14D : 28D))));
InvokeC(GetC(I_752, "fp", ref _ic[440]), "step", ref _ic[441], ((V)((Truthy(GetC(I_752, "press", ref _ic[439])) ? 1D : 0D))), dt_754);
pv_763 = H374(ToNum(GetC(GetC(I_752, "fp", ref _ic[442]), "v", ref _ic[443])), 0D, 1.05);
ht_764 = (Truthy(GetC(I_752, "press", ref _ic[445])) ? (ToNum(now_753) - ToNum(GetC(I_752, "pressT", ref _ic[444]))) : 0D);
if ((pv_763 > 0.001)) {
V PR_828 = default;
OpSet(P_759, "sq", 0, ((V)((pv_763 * (0.34 + (0.06 * H374((ht_764 / 2000D), 0D, 1D)))))));
Set(P_759, "hap", ((V)(Max(ToNum(GetC(P_759, "hap", ref _ic[446])), (pv_763 * 0.85)))));
OpSet(P_759, "armL", 0, ((V)((pv_763 * 22D))));
OpSet(P_759, "armR", 0, ((V)((pv_763 * 22D))));
OpSet(P_759, "earL", 0, ((V)((pv_763 * 14D))));
OpSet(P_759, "earR", 0, ((V)((pv_763 * 14D))));
Set(P_759, "blush", ((V)(Max(ToNum(GetC(P_759, "blush", ref _ic[447])), (pv_763 * H374(((ht_764 - 400D) / 900D), 0D, 1D))))));
if ((ht_764 > 1300D)) {
OpSet(P_759, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_753) / 24D)) * 0.22) * pv_763))));
}
PR_828 = (GetC(I_752, "key", ref _ic[448]) is var _t829 && !Truthy(_t829) ? _t829 : GetK(PRESS_98, GetC(I_752, "key", ref _ic[449])));
if (Truthy(PR_828)) {
{
foreach (V _k830 in ForInKeys(PR_828)) {
V k_831 = default;
k_831 = _k830;
OpSetK(P_759, k_831, 0, ((V)((pv_763 * ToNum(GetK(PR_828, k_831))))));
}
}
}
}
Set(I_752, "dent", V.Null);
Set(I_752, "shots", InvokeC(GetC(I_752, "shots", ref _ic[459]), "filter", ref _ic[460], Fn((V _arrowThis839, int _argc832, V s_838, V _a835, V _a836, V _a837, V[] _rest833) => {
double u_840 = 0;
u_840 = (ToNum(now_753) - ToNum(GetC(s_838, "t0", ref _ic[450])));
if (Gt(((V)(u_840)), GetC(GetC(s_838, "S", ref _ic[451]), "dur", ref _ic[452]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k841 in ForInKeys(GetC(GetC(s_838, "S", ref _ic[453]), "k", ref _ic[454]))) {
V k_842 = default;
k_842 = _k841;
V v_843 = default;
v_843 = Call(kv_19, V.Undef, GetK(GetC(GetC(s_838, "S", ref _ic[455]), "k", ref _ic[456]), k_842), ((V)(u_840)));
if (SEqS(k_842, "dent")) {
Set(I_752, "dent", NewObj(3).Put("x", GetC(s_838, "x", ref _ic[457])).Put("y", GetC(s_838, "y", ref _ic[458])).Put("a", v_843).V);
} else {
OpSetK(P_759, k_842, 0, v_843);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)));
if (Truthy(GetC(I_752, "spinTw", ref _ic[461]))) {
double u_844 = 0;
u_844 = H374(((ToNum(now_753) - ToNum(GetC(GetC(I_752, "spinTw", ref _ic[462]), "t0", ref _ic[463]))) / ToNum(GetC(GetC(I_752, "spinTw", ref _ic[464]), "d", ref _ic[465]))), 0D, 1D);
Set(I_752, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_752, "spinTw", ref _ic[471]), "from", ref _ic[472]), GetC(GetC(I_752, "spinTw", ref _ic[473]), "to", ref _ic[474]), InvokeC(EZ_18, "bk", ref _ic[475], ((V)(u_844)))));
if ((u_844 >= 1D)) {
Set(I_752, "spinOff", ((V)((ToNum(GetC(GetC(I_752, "spinTw", ref _ic[476]), "to", ref _ic[477])) % 360D))));
Set(I_752, "spinTw", V.Null);
}
}
OpSet(P_759, "spin", 0, GetC(I_752, "spinOff", ref _ic[478]));
InvokeC(GetC(I_752, "fs", ref _ic[480]), "step", ref _ic[481], GetC(P_759, "sq", ref _ic[479]), dt_754);
Set(I_752, "hs", ((V)(H374(((ToNum(GetC(GetC(I_752, "fs", ref _ic[482]), "v", ref _ic[483])) - ToNum(GetC(P_759, "sq", ref _ic[484]))) * 0.55), (-0.12), 0.12))));
hx_765 = Add(Add(Add(GetC(P_759, "x", ref _ic[485]), GetC(P_759, "lean", ref _ic[486])), ((V)((ToNum(GetC(P_759, "tilt", ref _ic[487])) * 0.9)))), ((V)((ToNum(GetC(P_759, "htilt", ref _ic[488])) * 0.4))));
InvokeC(GetC(I_752, "fx", ref _ic[489]), "step", ref _ic[490], hx_765, dt_754);
ed_766 = H374((ToNum(GetC(GetC(I_752, "fx", ref _ic[491]), "v", ref _ic[492])) - ToNum(hx_765)), (-8D), 8D);
InvokeC(GetC(I_752, "fl", ref _ic[494]), "step", ref _ic[495], GetC(P_759, "lift", ref _ic[493]), dt_754);
ld_767 = H374((ToNum(GetC(GetC(I_752, "fl", ref _ic[496]), "v", ref _ic[497])) - ToNum(GetC(P_759, "lift", ref _ic[498]))), (-10D), 10D);
Set(I_752, "ld", ((V)(ld_767)));
if (!GetC(I_752, "lastSpin", ref _ic[499]).IsNullish) {
double dd_845 = 0;
dd_845 = (ToNum(GetC(P_759, "spin", ref _ic[500])) - ToNum(GetC(I_752, "lastSpin", ref _ic[501])));
if ((System.Math.Abs(dd_845) > 180D)) {
OpSet(GetC(I_752, "fsp", ref _ic[502]), "v", 0, ((V)((Round((dd_845 / 360D)) * 360D))));
}
}
Set(I_752, "lastSpin", GetC(P_759, "spin", ref _ic[503]));
InvokeC(GetC(I_752, "fsp", ref _ic[505]), "step", ref _ic[506], GetC(P_759, "spin", ref _ic[504]), dt_754);
sd_768 = H374((ToNum(GetC(GetC(I_752, "fsp", ref _ic[507]), "v", ref _ic[508])) - ToNum(GetC(P_759, "spin", ref _ic[509]))), (-40D), 40D);
if (Truthy(GetC(st_756, "whip", ref _ic[510]))) {
V SB_846 = default;
SB_846 = GetC(I_752, "spb", ref _ic[511]);
if (Truthy(SB_846)) {
Set(GetC(SB_846, "f", ref _ic[513]), "v", GetC(P_759, "spin", ref _ic[512]));
Set(GetC(SB_846, "f", ref _ic[514]), "d", ((V)(0D)));
Set(SB_846, "last", GetC(P_759, "spin", ref _ic[515]));
Set(GetC(SB_846, "w", ref _ic[516]), "v", ((V)(0D)));
Set(GetC(SB_846, "w", ref _ic[517]), "d", ((V)(0D)));
Set(GetC(SB_846, "wl", ref _ic[518]), "v", ((V)(0D)));
Set(GetC(SB_846, "wl", ref _ic[519]), "d", ((V)(0D)));
}
Set(I_752, "spTw", ((V)(0D)));
Set(I_752, "spF", ((V)(0D)));
} else {
V SB_847 = default;
double dd_848 = 0;
double tw_849 = 0;
double om_850 = 0;
double f_851 = 0;
SB_847 = (GetC(I_752, "spb", ref _ic[520]) is var _t852 && Truthy(_t852) ? _t852 : Set(I_752, "spb", NewObj(4).Put("f", New(Fol_20, GetC(P_759, "spin", ref _ic[521]), ((V)(7.5)), ((V)(0.42)))).Put("w", New(Fol_20, ((V)(0D)), ((V)(10D)), ((V)(0.75)))).Put("wl", New(Fol_20, ((V)(0D)), ((V)(6D)), ((V)(0.55)))).Put("last", GetC(P_759, "spin", ref _ic[522])).V));
dd_848 = (ToNum(GetC(P_759, "spin", ref _ic[523])) - ToNum(GetC(SB_847, "last", ref _ic[524])));
if ((System.Math.Abs(dd_848) > 180D)) {
double k_853 = 0;
k_853 = (Round((dd_848 / 360D)) * 360D);
OpSet(GetC(SB_847, "f", ref _ic[525]), "v", 0, ((V)(k_853)));
dd_848 = (dd_848 - k_853);
}
Set(SB_847, "last", GetC(P_759, "spin", ref _ic[526]));
InvokeC(GetC(SB_847, "f", ref _ic[528]), "step", ref _ic[529], GetC(P_759, "spin", ref _ic[527]), dt_754);
tw_849 = H374((ToNum(GetC(GetC(SB_847, "f", ref _ic[530]), "v", ref _ic[531])) - ToNum(GetC(P_759, "spin", ref _ic[532]))), (-40D), 40D);
om_850 = (GtN(dt_754, 0.002) ? (System.Math.Abs(dd_848) / ToNum(dt_754)) : 0D);
InvokeC(GetC(SB_847, "w", ref _ic[533]), "step", ref _ic[534], ((V)(H374((om_850 / 540D), 0D, 1D))), dt_754);
f_851 = H374(ToNum(GetC(GetC(SB_847, "w", ref _ic[535]), "v", ref _ic[536])), 0D, 1D);
InvokeC(GetC(SB_847, "wl", ref _ic[537]), "step", ref _ic[538], ((V)(f_851)), dt_754);
Set(I_752, "spTw", ((V)(((tw_849 * 0.9) * D2R_11))));
Set(I_752, "spF", ((V)(f_851)));
if (!(Truthy(GetC(I_752, "generic", ref _ic[539])))) {
Set(P_759, "twist", Add((GetC(P_759, "twist", ref _ic[540]) is var _t854 && Truthy(_t854) ? _t854 : ((V)(0D))), ((V)(((tw_849 * 0.9) / 40D)))));
}
OpSet(P_759, "sq", 0, ((V)((((-0.045) * f_851) + H374(((ToNum(GetC(GetC(SB_847, "wl", ref _ic[541]), "v", ref _ic[542])) - f_851) * 0.14), (-0.03), 0.05)))));
OpSet(P_759, "lift", 0, ((V)((1.5 * f_851))));
OpSet(P_759, "armL", 0, ((V)((18D * f_851))));
OpSet(P_759, "armR", 0, ((V)((18D * f_851))));
}
Set(I_752, "ed", ((V)(ed_766)));
OpSet(P_759, "earL", 0, ((V)(H374((((-ed_766) * 2D) - (ld_767 * 1.3)), (-22D), 22D))));
OpSet(P_759, "earR", 0, ((V)(H374(((ed_766 * 2D) - (ld_767 * 1.3)), (-22D), 22D))));
OpSet(P_759, "wag", 0, ((V)(H374(((sd_768 * 0.5) - (ed_766 * 3D)), (-30D), 30D))));
if (Truthy(InvokeC(SOFT_42, "has", ref _ic[544], GetC(I_752, "key", ref _ic[543])))) {
V J_855 = default;
V g_856 = default;
V tx_857 = default;
V ty_858 = default;
V M_859 = default;
V lx_860 = default;
double yw_861 = 0;
double spd_862 = 0;
V sg_863 = default;
J_855 = (GetC(I_752, "jel", ref _ic[545]) is var _t864 && Truthy(_t864) ? _t864 : Set(I_752, "jel", NewObj(2).Put("x", New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.3)))).Put("y", New(Fol_20, ((V)(0D)), ((V)(8D)), ((V)(0.36)))).V));
g_856 = (GetC(st_756, "soft", ref _ic[546]) is var _t865 && Truthy(_t865) ? _t865 : ((V)(1D)));
tx_857 = Add(Add(Add(Add(GetC(P_759, "x", ref _ic[547]), ((V)((ToNum(GetC(P_759, "tilt", ref _ic[548])) * 0.9)))), ((V)((ToNum(GetC(P_759, "turn", ref _ic[549])) * 5D)))), ((V)((ToNum(GetC(P_759, "bend", ref _ic[550])) * 0.3)))), GetC(P_759, "lean", ref _ic[551]));
ty_858 = GetC(P_759, "lift", ref _ic[552]);
OpSet(P_759, "bend", 0, ((V)(H374((((ToNum(GetC(GetC(J_855, "x", ref _ic[553]), "v", ref _ic[554])) - ToNum(tx_857)) * 2.6) * ToNum(g_856)), (-16D), 16D))));
OpSet(P_759, "sq", 0, ((V)(H374((((ToNum(GetC(GetC(J_855, "y", ref _ic[555]), "v", ref _ic[556])) - ToNum(ty_858)) * 0.008) * ToNum(g_856)), (-0.06), 0.06))));
M_859 = (GetC(I_752, "mot", ref _ic[557]) is var _t866 && Truthy(_t866) ? _t866 : Set(I_752, "mot", NewObj(5).Put("lx", V.Null).Put("ly", ((V)(0D))).Put("yw", ((V)(0D))).Put("vx", New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D)))).Put("vy", New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D)))).V));
lx_860 = Add(Add(Add(GetC(P_759, "x", ref _ic[558]), ((V)((ToNum(GetC(P_759, "tilt", ref _ic[559])) * 0.9)))), GetC(P_759, "lean", ref _ic[560])), ((V)((ToNum(GetC(P_759, "bend", ref _ic[561])) * 0.35))));
yw_861 = (ToNum(Add(Add(GetC(P_759, "turn", ref _ic[562]), GetC(P_759, "hyaw", ref _ic[563])), GetC(P_759, "twist", ref _ic[564]))) * 40D);
if ((!GetC(M_859, "lx", ref _ic[565]).IsNullish && GtN(dt_754, 0.002))) {
InvokeC(GetC(M_859, "vx", ref _ic[568]), "step", ref _ic[569], ((V)((((ToNum(lx_860) - ToNum(GetC(M_859, "lx", ref _ic[566]))) / ToNum(dt_754)) + ((((yw_861 - ToNum(GetC(M_859, "yw", ref _ic[567]))) * D2R_11) / ToNum(dt_754)) * 4D)))), dt_754);
InvokeC(GetC(M_859, "vy", ref _ic[572]), "step", ref _ic[573], ((V)((((-(ToNum(GetC(P_759, "lift", ref _ic[570])) - ToNum(GetC(M_859, "ly", ref _ic[571])))) / ToNum(dt_754)) * 0.45))), dt_754);
}
Set(M_859, "lx", lx_860);
Set(M_859, "ly", GetC(P_759, "lift", ref _ic[574]));
Set(M_859, "yw", ((V)(yw_861)));
spd_862 = Hypot(ToNum(GetC(GetC(M_859, "vx", ref _ic[575]), "v", ref _ic[576])), ToNum(GetC(GetC(M_859, "vy", ref _ic[577]), "v", ref _ic[578])));
sg_863 = (!GetC(st_756, "stretch", ref _ic[580]).IsNullish ? GetC(st_756, "stretch", ref _ic[579]) : ((V)(1D)));
Set(I_752, "ms", ((spd_862 > 2D) ? NewObj(3).Put("s", ((V)(H374(((spd_862 * 0.0034) * ToNum(sg_863)), 0D, (0.26 * Max(1D, (ToNum(sg_863) * 0.8))))))).Put("c", ((V)((ToNum(GetC(GetC(M_859, "vx", ref _ic[581]), "v", ref _ic[582])) / spd_862)))).Put("n", ((V)((ToNum(GetC(GetC(M_859, "vy", ref _ic[583]), "v", ref _ic[584])) / spd_862)))).V : V.Null));
} else {
Set(I_752, "ms", V.Null);
}
if (Truthy((GetC(P_759, "sk", ref _ic[585]) is var _t867 && Truthy(_t867) ? _t867 : GetC(P_759, "dv", ref _ic[586])))) {
OpSet(P_759, "lift", 1, Add((GetC(P_759, "sk", ref _ic[587]) is var _t868 && Truthy(_t868) ? _t868 : ((V)(0D))), ((V)((ToNum((GetC(P_759, "dv", ref _ic[588]) is var _t869 && Truthy(_t869) ? _t869 : ((V)(0D)))) * 30D)))));
}
Set(I_752, "propZ", GetC(st_756, "propZ", ref _ic[589]));
if (Truthy(GetC(I_752, "generic", ref _ic[590]))) {
if (!(Truthy(GetC(I_752, "ready", ref _ic[591])))) {
return default;
}
InvokeC(I_752, "render", ref _ic[592], I_752, P_759, now_753);
} else {
Call(render_62, V.Undef, I_752, P_759, now_753);
}
if (Truthy(GetC(I_752, "olDirty", ref _ic[593]))) {
Call(outline_91, V.Undef, I_752);
}
if (Truthy(GetC(I_752, "olEls", ref _ic[594]))) {
Call(outlineTick_92, V.Undef, I_752);
}
tt_769 = (ToNum(now_753) - ToNum(GetC(GetC(I_752, "cur", ref _ic[595]), "t0", ref _ic[596])));
fx_770 = (GetC(st_756, "fx", ref _ic[597]) is var _t870 && Truthy(_t870) ? _t870 : GetK(FX_61, GetC(GetC(I_752, "cur", ref _ic[598]), "name", ref _ic[599])));
pr_771 = (Truthy(GetC(st_756, "prop", ref _ic[603])) ? InvokeC(st_756, "prop", ref _ic[600], I_752, ((V)(tt_769))) : (Truthy(GetC(I_752, "propFn", ref _ic[602])) ? InvokeC(I_752, "propFn", ref _ic[601], I_752, now_753) : ((V)(""))));
if (Truthy((pr_771 is var _t871 && Truthy(_t871) ? _t871 : GetC(I_752, "propOn", ref _ic[604])))) {
Set(GetC(GetC(I_752, "pg", ref _ic[605]), "prop", ref _ic[606]), "innerHTML", pr_771);
Set(I_752, "propOn", (!(!(Truthy(pr_771))) ? V.True : V.False));
}
Set(GetC(I_752, "fxG", ref _ic[607]), "innerHTML", Add(Add(Add(Add(Call(drawParts_52, V.Undef, I_752, dt_754), (Truthy(fx_770) ? Call(fx_770, V.Undef, I_752, ((V)(tt_769))) : ((V)("")))), Call(water_57, V.Undef, I_752, P_759, now_753)), Call(dustBath_56, V.Undef, I_752, P_759, now_753)), Call(whipFx_60, V.Undef, I_752, P_759)));
return default;
}, 3, "tick", false);
whipFx_60 = Fn((V _self872, int _argc873, V I_879, V P_880, V _a877, V _a878, V[] _rest874) => {
double s_881 = 0;
V R_882 = default;
if (_self872.IsNullish) _self872 = GlobalV;
s_881 = H374(ToNum((((V)(ToNum(GetC(P_880, "sblur", ref _ic[608])))) is var _t883 && Truthy(_t883) ? _t883 : ((V)(0D)))), 0D, 1.5);
R_882 = (GetC(I_879, "root", ref _ic[609]) is var _t884 && Truthy(_t884) ? _t884 : GetC(I_879, "art", ref _ic[610]));
if (!(Truthy(R_882))) {
return ((V)(""));
}
if (((s_881 > 0.02) && !(Truthy(GetC(I_879, "mbW", ref _ic[611]))))) {
V svg_885 = default;
V NS_886 = default;
V df_887 = default;
V f_888 = default;
V b_889 = default;
V W_890 = default;
svg_885 = GetC(R_882, "ownerSVGElement", ref _ic[612]);
NS_886 = ((V)("http://www.w3.org/2000/svg"));
df_887 = (InvokeC(svg_885, "querySelector", ref _ic[613], ((V)("defs"))) is var _t891 && Truthy(_t891) ? _t891 : InvokeC(svg_885, "insertBefore", ref _ic[616], InvokeC(G("document"), "createElementNS", ref _ic[614], NS_886, ((V)("defs"))), GetC(svg_885, "firstChild", ref _ic[615])));
f_888 = InvokeC(G("document"), "createElementNS", ref _ic[617], NS_886, ((V)("filter")));
b_889 = InvokeC(G("document"), "createElementNS", ref _ic[618], NS_886, ((V)("feGaussianBlur")));
W_890 = InvokeC(G("document"), "createElementNS", ref _ic[619], NS_886, ((V)("g")));
InvokeC(f_888, "setAttribute", ref _ic[621], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_879, "u", ref _ic[620])).End())));
InvokeC(f_888, "setAttribute", ref _ic[622], ((V)("x")), ((V)("-40%")));
InvokeC(f_888, "setAttribute", ref _ic[623], ((V)("y")), ((V)("-10%")));
InvokeC(f_888, "setAttribute", ref _ic[624], ((V)("width")), ((V)("180%")));
InvokeC(f_888, "setAttribute", ref _ic[625], ((V)("height")), ((V)("120%")));
InvokeC(b_889, "setAttribute", ref _ic[626], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_889, "setAttribute", ref _ic[627], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_888, "appendChild", ref _ic[628], b_889);
InvokeC(df_887, "appendChild", ref _ic[629], f_888);
InvokeC(GetC(R_882, "parentNode", ref _ic[630]), "insertBefore", ref _ic[631], W_890, R_882);
InvokeC(W_890, "appendChild", ref _ic[632], R_882);
Set(I_879, "mbW", W_890);
Set(I_879, "mbF", b_889);
}
if (!(Truthy(GetC(I_879, "mbW", ref _ic[633])))) {
return ((V)(""));
}
if ((s_881 <= 0.02)) {
if (Truthy(GetC(I_879, "mbOn", ref _ic[634]))) {
InvokeC(GetC(I_879, "mbW", ref _ic[635]), "removeAttribute", ref _ic[636], ((V)("filter")));
Set(I_879, "mbOn", (false ? V.True : V.False));
}
return ((V)(""));
}
InvokeC(GetC(I_879, "mbF", ref _ic[637]), "setAttribute", ref _ic[638], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H378((s_881 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_879, "mbOn", ref _ic[639])))) {
InvokeC(GetC(I_879, "mbW", ref _ic[641]), "setAttribute", ref _ic[642], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_879, "u", ref _ic[640])).S(")").End())));
Set(I_879, "mbOn", (true ? V.True : V.False));
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_62 = Fn((V _self892, int _argc893, V I_899, V P_900, V now_901, V _a898, V[] _rest894) => {
V D_902 = default;
V R_903 = default;
V E_904 = default;
V G_905 = default;
double Hh_906 = 0;
V HX_907 = default;
V HY_908 = default;
V HR_909 = default;
V SR_910 = default;
V HRY_911 = default;
V SRY_912 = default;
double KY_913 = 0;
V NX_914 = default;
V NY_915 = default;
double yb_916 = 0;
double yh_917 = 0;
double ya_918 = 0;
double cya_919 = 0;
double sya_920 = 0;
double ph_921 = 0;
double cyb_922 = 0;
double syb_923 = 0;
double cyh_924 = 0;
double syh_925 = 0;
double cp_926 = 0;
double sp_927 = 0;
double bnd_928 = 0;
double HN_929 = 0;
V MS_930 = default;
V MAx_931 = default;
double MAy_932 = 0;
double sq_933 = 0;
double sy_934 = 0;
double tr_935 = 0;
double ct_936 = 0;
double stt_937 = 0;
V dn_938 = default;
V glob_939 = default;
V hs_940 = default;
double hr_941 = 0;
double chr_942 = 0;
double shr_943 = 0;
double hyo_944 = 0;
V headT_945 = default;
V sz_946 = default;
V sph_947 = default;
V sphZ_948 = default;
V face_949 = default;
V face0_950 = default;
V wrapF_951 = default;
V vis_952 = default;
V zc_953 = default;
double yw_954 = 0;
double hY_955 = 0;
double hw_956 = 0;
double HP_957 = 0;
V hugF_958 = default;
V byw_959 = default;
V bywZ_960 = default;
V set_961 = default;
double pf_962 = 0;
V hF_963 = default;
V skD_964 = default;
double rd_965 = 0;
double gr_966 = 0;
V keys_967 = default;
V MZ_968 = default;
V NS0_969 = default;
double sm_970 = 0;
V decal_971 = default;
V CK_972 = default;
double ox_973 = 0;
double oy_974 = 0;
double ws_975 = 0;
double h_976 = 0;
double qz_977 = 0;
double cr_978 = 0;
double ty_979 = 0;
double wk_980 = 0;
V wFold_981 = default;
double gl_982 = 0;
V order_983 = default;
V os_984 = default;
if (_self892.IsNullish) _self892 = GlobalV;
D_902 = GetC(I_899, "D", ref _ic[643]);
R_903 = GetC(I_899, "RG", ref _ic[644]);
E_904 = GetC(I_899, "E", ref _ic[645]);
G_905 = GetC(D_902, "G", ref _ic[646]);
Hh_906 = (ToNum(G_905) - ToNum(GetC(D_902, "top", ref _ic[647])));
{ V _t985 = GetC(D_902, "head", ref _ic[648]);
{ V _t986 = ListOf(_t985);
{ V _t987 = GetIdx(_t986, 0D);
HX_907 = _t987; }
{ V _t988 = GetIdx(_t986, 1D);
HY_908 = _t988; }
{ V _t989 = GetIdx(_t986, 2D);
HR_909 = _t989; }
} }
SR_910 = Add(HR_909, ((V)(0.5)));
HRY_911 = (GetIdx(GetC(D_902, "head", ref _ic[649]), 3D) is var _t990 && Truthy(_t990) ? _t990 : HR_909);
SRY_912 = Add(HRY_911, ((V)(0.5)));
KY_913 = (ToNum(SRY_912) / ToNum(SR_910));
{ V _t991 = GetC(D_902, "neck", ref _ic[650]);
{ V _t992 = ListOf(_t991);
{ V _t993 = GetIdx(_t992, 0D);
NX_914 = _t993; }
{ V _t994 = GetIdx(_t992, 1D);
NY_915 = _t994; }
} }
yb_916 = (ToNum(Add(GetC(P_900, "spin", ref _ic[651]), ((V)((ToNum(GetC(P_900, "turn", ref _ic[652])) * 40D))))) * D2R_11);
yh_917 = (yb_916 + ((ToNum(Add((GetC(P_900, "hyaw", ref _ic[653]) is var _t995 && Truthy(_t995) ? _t995 : ((V)(0D))), (GetC(P_900, "twist", ref _ic[654]) is var _t996 && Truthy(_t996) ? _t996 : ((V)(0D))))) * 40D) * D2R_11));
ya_918 = (yb_916 + ((ToNum((GetC(P_900, "twist", ref _ic[655]) is var _t997 && Truthy(_t997) ? _t997 : ((V)(0D)))) * 24D) * D2R_11));
cya_919 = FdLibm.Cos(ya_918);
sya_920 = FdLibm.Sin(ya_918);
ph_921 = ((ToNum(GetC(P_900, "pitch", ref _ic[656])) * 22D) * D2R_11);
cyb_922 = FdLibm.Cos(yb_916);
syb_923 = FdLibm.Sin(yb_916);
cyh_924 = FdLibm.Cos(yh_917);
syh_925 = FdLibm.Sin(yh_917);
cp_926 = FdLibm.Cos(ph_921);
sp_927 = FdLibm.Sin(ph_921);
bnd_928 = (H374(ToNum((GetC(P_900, "bend", ref _ic[657]) is var _t998 && Truthy(_t998) ? _t998 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_929 = Max(8D, ((ToNum(G_905) - ToNum(GetIdx(GetC(D_902, "neck", ref _ic[658]), 1D))) + 2D));
MS_930 = (Truthy((GetC(I_899, "ms", ref _ic[660]) is var _t999 && !Truthy(_t999) ? _t999 : (GtN(GetC(GetC(I_899, "ms", ref _ic[661]), "s", ref _ic[662]), 0.004) ? V.True : V.False))) ? GetC(I_899, "ms", ref _ic[659]) : V.Null);
MAx_931 = Add(((V)(50D)), GetC(P_900, "x", ref _ic[663]));
MAy_932 = ((ToNum(G_905) - ToNum(GetC(P_900, "lift", ref _ic[664]))) - ((ToNum(G_905) - ToNum(GetIdx(GetC(D_902, "head", ref _ic[665]), 1D))) * (1D - H374(ToNum(GetC(P_900, "sq", ref _ic[666])), (-0.25), 0.45))));
sq_933 = H374(ToNum(GetC(P_900, "sq", ref _ic[667])), (-0.25), 0.45);
sy_934 = (1D - sq_933);
tr_935 = (ToNum(GetC(P_900, "tilt", ref _ic[668])) * D2R_11);
ct_936 = FdLibm.Cos(tr_935);
stt_937 = FdLibm.Sin(tr_935);
dn_938 = (Truthy((GetC(I_899, "dent", ref _ic[670]) is var _t1000 && !Truthy(_t1000) ? _t1000 : (GtN(GetC(GetC(I_899, "dent", ref _ic[671]), "a", ref _ic[672]), 0.01) ? V.True : V.False))) ? GetC(I_899, "dent", ref _ic[669]) : V.Null);
glob_939 = FnTup((V _arrowThis1009, int _argc1001, V x_1007, V y_1008, V _a1005, V _a1006, V[] _rest1002) => {
double u_1010 = 0;
double kx_1011 = 0;
double X0_1012 = 0;
double h_1013 = 0;
double X_1014 = 0;
double Y_1015 = 0;
V gx_1016 = default;
double gy_1017 = 0;
if (Truthy(dn_938)) {
double ddx_1018 = 0;
double ddy_1019 = 0;
double g_1020 = 0;
ddx_1018 = (ToNum(x_1007) - ToNum(GetC(dn_938, "x", ref _ic[673])));
ddy_1019 = (ToNum(y_1008) - ToNum(GetC(dn_938, "y", ref _ic[674])));
g_1020 = FdLibm.Exp(((-((ddx_1018 * ddx_1018) + (ddy_1019 * ddy_1019))) / 90D));
if ((g_1020 > 0.01)) {
double vx_1021 = 0;
double vy_1022 = 0;
V L_1023 = default;
vx_1021 = (50D - ToNum(GetC(dn_938, "x", ref _ic[675])));
vy_1022 = (60D - ToNum(GetC(dn_938, "y", ref _ic[676])));
L_1023 = (((V)(Hypot(vx_1021, vy_1022))) is var _t1024 && Truthy(_t1024) ? _t1024 : ((V)(1D)));
x_1007 = Add(x_1007, ((V)(((((vx_1021 / ToNum(L_1023)) * ToNum(GetC(dn_938, "a", ref _ic[677]))) * 4.5) * g_1020))));
y_1008 = Add(y_1008, ((V)(((((vy_1022 / ToNum(L_1023)) * ToNum(GetC(dn_938, "a", ref _ic[678]))) * 4.5) * g_1020))));
}
}
u_1010 = H374(((ToNum(G_905) - ToNum(y_1008)) / Hh_906), 0D, 1D);
kx_1011 = (1D + (sq_933 * (0.45 + (((0.6 * 4D) * u_1010) * (1D - u_1010)))));
X0_1012 = (((ToNum(x_1007) - 50D) * kx_1011) + (ToNum(GetC(P_900, "lean", ref _ic[679])) * Pow(u_1010, 1.5)));
h_1013 = ((ToNum(G_905) - ToNum(y_1008)) * sy_934);
X_1014 = X0_1012;
Y_1015 = (-h_1013);
if (NumTruthy(bnd_928)) {
double hn_1025 = 0;
double c_1026 = 0;
hn_1025 = (HN_929 * sy_934);
c_1026 = (bnd_928 / hn_1025);
if ((h_1013 <= hn_1025)) {
double a_1027 = 0;
a_1027 = (c_1026 * h_1013);
X_1014 = (((1D - FdLibm.Cos(a_1027)) / c_1026) + (X0_1012 * FdLibm.Cos(a_1027)));
Y_1015 = (-((FdLibm.Sin(a_1027) / c_1026) - (X0_1012 * FdLibm.Sin(a_1027))));
} else {
double dh_1028 = 0;
double cb_1029 = 0;
double sb_1030 = 0;
dh_1028 = (h_1013 - hn_1025);
cb_1029 = FdLibm.Cos(bnd_928);
sb_1030 = FdLibm.Sin(bnd_928);
X_1014 = ((((1D - cb_1029) / c_1026) + (X0_1012 * cb_1029)) + (dh_1028 * sb_1030));
Y_1015 = (-(((sb_1030 / c_1026) - (X0_1012 * sb_1030)) + (dh_1028 * cb_1029)));
}
}
gx_1016 = Add(((V)(((50D + (X_1014 * ct_936)) - (Y_1015 * stt_937)))), GetC(P_900, "x", ref _ic[680]));
gy_1017 = (ToNum(Add(Add(G_905, ((V)((X_1014 * stt_937)))), ((V)((Y_1015 * ct_936))))) - ToNum(GetC(P_900, "lift", ref _ic[681])));
if (Truthy(MS_930)) {
double w_1031 = 0;
double k_1032 = 0;
double dx_1033 = 0;
double dy_1034 = 0;
double al_1035 = 0;
double pe_1036 = 0;
w_1031 = H372((u_1010 * 1.5));
k_1032 = (1D + (ToNum(GetC(MS_930, "s", ref _ic[682])) * w_1031));
dx_1033 = (ToNum(gx_1016) - ToNum(MAx_931));
dy_1034 = (gy_1017 - MAy_932);
al_1035 = (((dx_1033 * ToNum(GetC(MS_930, "c", ref _ic[683]))) + (dy_1034 * ToNum(GetC(MS_930, "n", ref _ic[684])))) * k_1032);
pe_1036 = ((((-dx_1033) * ToNum(GetC(MS_930, "n", ref _ic[685]))) + (dy_1034 * ToNum(GetC(MS_930, "c", ref _ic[686])))) / k_1032);
gx_1016 = ((V)((ToNum(Add(MAx_931, ((V)((al_1035 * ToNum(GetC(MS_930, "c", ref _ic[687]))))))) - (pe_1036 * ToNum(GetC(MS_930, "n", ref _ic[688]))))));
gy_1017 = ((MAy_932 + (al_1035 * ToNum(GetC(MS_930, "n", ref _ic[689])))) + (pe_1036 * ToNum(GetC(MS_930, "c", ref _ic[690]))));
}
return new Tup(gx_1016, ((V)(gy_1017)));
return default;
}, 2, "", true);
hs_940 = GetC(I_899, "hs", ref _ic[691]);
hr_941 = (ToNum(GetC(P_900, "htilt", ref _ic[692])) * D2R_11);
chr_942 = FdLibm.Cos(hr_941);
shr_943 = FdLibm.Sin(hr_941);
hyo_944 = ((-ToNum(GetC(P_900, "pitch", ref _ic[693]))) * 1.1);
headT_945 = FnTup((V _arrowThis1045, int _argc1037, V x_1043, V y_1044, V _a1041, V _a1042, V[] _rest1038) => {
double dx_1046 = 0;
double dy_1047 = 0;
x_1043 = ((V)((50D + ((ToNum(x_1043) - 50D) * (1D + (ToNum(hs_940) * 0.6))))));
y_1044 = ((V)(((ToNum(NY_915) - ((ToNum(NY_915) - ToNum(y_1044)) * (1D - ToNum(hs_940)))) + hyo_944)));
dx_1046 = (ToNum(x_1043) - ToNum(NX_914));
dy_1047 = (ToNum(y_1044) - ToNum(NY_915));
return CallT(glob_939, V.Undef, ((V)((ToNum(Add(NX_914, ((V)((dx_1046 * chr_942))))) - (dy_1047 * shr_943)))), Add(Add(NY_915, ((V)((dx_1046 * shr_943)))), ((V)((dy_1047 * chr_942)))));
return default;
}, 2, "", true);
sz_946 = Fn((V _arrowThis1057, int _argc1048, V dx_1054, V dy_1055, V zm_1056, V _a1053, V[] _rest1049) => {
double q_1058 = 0;
double z_1059 = 0;
if (string.Equals(Typeof(zm_1056), "number")) {
return zm_1056;
}
q_1058 = ((1D - ((ToNum(dx_1054) / ToNum(SR_910)) * (ToNum(dx_1054) / ToNum(SR_910)))) - ((ToNum(dy_1055) / ToNum(SRY_912)) * (ToNum(dy_1055) / ToNum(SRY_912))));
z_1059 = ((q_1058 > 0D) ? (ToNum(SR_910) * System.Math.Sqrt(q_1058)) : 0D);
return ((V)((SEqS(zm_1056, "b") ? (-z_1059) : z_1059)));
return default;
}, 3, "", true);
sph_947 = FnTup((V _arrowThis1069, int _argc1060, V x_1066, V y_1067, V zm_1068, V _a1065, V[] _rest1061) => {
double dx_1070 = 0;
double dy_1071 = 0;
V z_1072 = default;
double x1_1073 = 0;
double z1_1074 = 0;
double X_1075 = 0;
double Y_1076 = 0;
dx_1070 = (ToNum(x_1066) - ToNum(HX_907));
dy_1071 = (ToNum(y_1067) - ToNum(HY_908));
z_1072 = Call(sz_946, V.Undef, ((V)(dx_1070)), ((V)(dy_1071)), zm_1068);
x1_1073 = ((dx_1070 * cyh_924) + (ToNum(z_1072) * syh_925));
z1_1074 = (((-dx_1070) * syh_925) + (ToNum(z_1072) * cyh_924));
X_1075 = x1_1073;
Y_1076 = ((dy_1071 * cp_926) - ((z1_1074 * sp_927) * KY_913));
if ((SEq(zm_1068, V.Undef) && ((((dy_1071 * sp_927) / KY_913) + (z1_1074 * cp_926)) < 0D))) {
V nr_1077 = default;
nr_1077 = (((V)(Hypot((X_1075 / ToNum(SR_910)), (Y_1076 / ToNum(SRY_912))))) is var _t1078 && Truthy(_t1078) ? _t1078 : ((V)(1D)));
X_1075 = (X_1075 / ToNum(nr_1077));
Y_1076 = (Y_1076 / ToNum(nr_1077));
}
return CallT(headT_945, V.Undef, Add(HX_907, ((V)(X_1075))), Add(HY_908, ((V)(Y_1076))));
return default;
}, 3, "", true);
sphZ_948 = Fn((V _arrowThis1088, int _argc1079, V x_1085, V y_1086, V zm_1087, V _a1084, V[] _rest1080) => {
double dx_1089 = 0;
double dy_1090 = 0;
V z_1091 = default;
double z1_1092 = 0;
dx_1089 = (ToNum(x_1085) - ToNum(HX_907));
dy_1090 = (ToNum(y_1086) - ToNum(HY_908));
z_1091 = Call(sz_946, V.Undef, ((V)(dx_1089)), ((V)(dy_1090)), zm_1087);
z1_1092 = (((-dx_1089) * syh_925) + (ToNum(z_1091) * cyh_924));
return ((V)((((dy_1090 * sp_927) / KY_913) + (z1_1092 * cp_926))));
return default;
}, 3, "", true);
face_949 = FnTup((V _arrowThis1101, int _argc1093, V x_1099, V y_1100, V _a1097, V _a1098, V[] _rest1094) => {
return CallT(sph_947, V.Undef, x_1099, y_1100);
}, 2, "", true);
face0_950 = face_949;
wrapF_951 = FnTup((V _arrowThis1110, int _argc1102, V x_1108, V y_1109, V _a1106, V _a1107, V[] _rest1103) => {
double dx_1111 = 0;
double dy_1112 = 0;
double q_1113 = 0;
double w_1114 = 0;
Tup a_1115 = default;
Tup b_1116 = default;
dx_1111 = (ToNum(x_1108) - ToNum(HX_907));
dy_1112 = (ToNum(y_1109) - ToNum(HY_908));
q_1113 = ((1D - ((dx_1111 / ToNum(SR_910)) * (dx_1111 / ToNum(SR_910)))) - ((dy_1112 / ToNum(SRY_912)) * (dy_1112 / ToNum(SRY_912))));
w_1114 = H372(((q_1113 - 0.04) / 0.32));
if ((w_1114 >= 1D)) {
return CallT(sph_947, V.Undef, x_1108, y_1109);
}
a_1115 = CallT(sph_947, V.Undef, x_1108, y_1109);
b_1116 = CallT(headT_945, V.Undef, x_1108, y_1109);
return new Tup(Add(b_1116.Get(0), ((V)(((ToNum(a_1115.Get(0)) - ToNum(b_1116.Get(0))) * w_1114)))), Add(b_1116.Get(1), ((V)(((ToNum(a_1115.Get(1)) - ToNum(b_1116.Get(1))) * w_1114)))));
return default;
}, 2, "", true);
vis_952 = Fn((V _arrowThis1124, int _argc1117, V z_1123, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
return ((V)(H372(((ToNum(z_1123) - 1.5) / 6D))));
}, 1, "", true);
zc_953 = Fn((V _arrowThis1134, int _argc1125, V x_1131, V y_1132, V zm_1133, V _a1130, V[] _rest1126) => {
return ((V)(H1135(ToNum(Call(sphZ_948, V.Undef, x_1131, y_1132, zm_1133)))));
}, 3, "", true);
yw_954 = (((((yh_917 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_955 = (H374(yw_954, (-85D), 85D) * D2R_11);
hw_956 = (1D - H372(((System.Math.Abs(yw_954) - 45D) / 40D)));
HP_957 = (System.Math.PI / 2D);
hugF_958 = FnTup((V _arrowThis1144, int _argc1136, V x_1142, V y_1143, V _a1140, V _a1141, V[] _rest1137) => {
double dx_1145 = 0;
double dy_1146 = 0;
V z_1147 = default;
double r_1148 = 0;
double th_1149 = 0;
double t2_1150 = 0;
double z1_1151 = 0;
V b_1152 = default;
Tup a_1153 = default;
dx_1145 = (ToNum(x_1142) - ToNum(HX_907));
dy_1146 = (ToNum(y_1143) - ToNum(HY_908));
z_1147 = Call(sz_946, V.Undef, ((V)(dx_1145)), ((V)(dy_1146)));
r_1148 = Hypot(dx_1145, ToNum(z_1147));
th_1149 = FdLibm.Atan2(dx_1145, ToNum(z_1147));
t2_1150 = ((th_1149 < 0D) ? ((-HP_957) + (((th_1149 + HP_957) * (HP_957 + hY_955)) / HP_957)) : (hY_955 + ((th_1149 * (HP_957 - hY_955)) / HP_957)));
z1_1151 = (r_1148 * FdLibm.Cos(t2_1150));
b_1152 = Call(headT_945, V.Undef, Add(HX_907, ((V)((r_1148 * FdLibm.Sin(t2_1150))))), ((V)((ToNum(Add(HY_908, ((V)((dy_1146 * cp_926))))) - ((z1_1151 * sp_927) * KY_913)))));
if ((hw_956 >= 1D)) {
return Tup.Of(b_1152);
}
a_1153 = CallT(wrapF_951, V.Undef, x_1142, y_1143);
return new Tup(Add(a_1153.Get(0), ((V)(((ToNum(GetIdx(b_1152, 0D)) - ToNum(a_1153.Get(0))) * hw_956)))), Add(a_1153.Get(1), ((V)(((ToNum(GetIdx(b_1152, 1D)) - ToNum(a_1153.Get(1))) * hw_956)))));
return default;
}, 2, "", true);
byw_959 = FnTup((V _arrowThis1163, int _argc1154, V x_1160, V y_1161, V z_1162, V _a1159, V[] _rest1155) => {
return CallT(glob_939, V.Undef, ((V)(((50D + ((ToNum(x_1160) - 50D) * cyb_922)) + (ToNum(z_1162) * syb_923)))), y_1161);
}, 3, "", true);
bywZ_960 = Fn((V _arrowThis1172, int _argc1164, V x_1170, V z_1171, V _a1168, V _a1169, V[] _rest1165) => {
return ((V)((((-(ToNum(x_1170) - 50D)) * syb_923) + (ToNum(z_1171) * cyb_922))));
}, 2, "", true);
set_961 = Fn((V _arrowThis1182, int _argc1173, V e_1179, V a_1180, V v_1181, V _a1178, V[] _rest1174) => {
return InvokeC(e_1179, "setAttribute", ref _ic[694], a_1180, v_1181);
}, 3, "", true);
if (Truthy(GetC(D_902, "body3", ref _ic[695]))) {
V B3_1183 = default;
V bx_1184 = default;
V by_1185 = default;
V bz_1186 = default;
V brx_1187 = default;
V bry_1188 = default;
V brz_1189 = default;
double t3_1190 = 0;
double c3_1191 = 0;
double s3_1192 = 0;
B3_1183 = GetC(D_902, "body3", ref _ic[696]);
{ V _t1193 = GetC(B3_1183, "c", ref _ic[697]);
{ V _t1194 = ListOf(_t1193);
{ V _t1195 = GetIdx(_t1194, 0D);
bx_1184 = _t1195; }
{ V _t1196 = GetIdx(_t1194, 1D);
by_1185 = _t1196; }
{ V _t1197 = GetIdx(_t1194, 2D);
bz_1186 = _t1197; }
} }
{ V _t1198 = GetC(B3_1183, "r", ref _ic[698]);
{ V _t1199 = ListOf(_t1198);
{ V _t1200 = GetIdx(_t1199, 0D);
brx_1187 = _t1200; }
{ V _t1201 = GetIdx(_t1199, 1D);
bry_1188 = _t1201; }
{ V _t1202 = GetIdx(_t1199, 2D);
brz_1189 = _t1202; }
} }
t3_1190 = (ToNum((GetC(B3_1183, "tilt", ref _ic[699]) is var _t1203 && Truthy(_t1203) ? _t1203 : ((V)(0D)))) * D2R_11);
c3_1191 = FdLibm.Cos(t3_1190);
s3_1192 = FdLibm.Sin(t3_1190);
Call(set_961, V.Undef, GetC(E_904, "body", ref _ic[700]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(bx_1184) - 50D) * cyb_922)) + (ToNum(bz_1186) * syb_923)))), by_1185, Arr(Arr(((V)((ToNum(brx_1187) * cyb_922))), ((V)(0D))), Arr(((V)(((ToNum(bry_1188) * s3_1192) * syb_923))), ((V)((ToNum(bry_1188) * c3_1191)))), Arr(((V)(((ToNum(brz_1189) * c3_1191) * syb_923))), ((V)(((-ToNum(brz_1189)) * s3_1192)))))), glob_939));
} else {
if (Truthy(GetC(I_899, "furB", ref _ic[701]))) {
Call(set_961, V.Undef, GetC(E_904, "body", ref _ic[702]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_24, V.Undef, GetC(I_899, "furB", ref _ic[703]), ((V)(yb_916))), "map", ref _ic[704], Fn((V _arrowThis1211, int _argc1204, V p_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
Tup q_1212 = default;
q_1212 = CallT(glob_939, V.Undef, GetIdx(p_1210, 0D), GetIdx(p_1210, 1D));
return ((V)(JsStrBuf.Begin().N(H378(ToNum(q_1212.Get(0)))).S(" ").N(H378(ToNum(q_1212.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _ic[705], ((V)("L")))).S("Z").End())));
} else {
Call(set_961, V.Undef, GetC(E_904, "body", ref _ic[706]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "body", ref _ic[707]), glob_939));
}
}
if (Truthy(GetC(E_904, "lumps", ref _ic[708]))) {
double dB_1213 = 0;
dB_1213 = (ToNum((Truthy(GetC(D_902, "body3", ref _ic[711])) ? GetIdx(GetC(GetC(D_902, "body3", ref _ic[709]), "c", ref _ic[710]), 2D) : ((V)(0D)))) * cyb_922);
InvokeC(GetC(D_902, "lumps", ref _ic[721]), "forEach", ref _ic[722], Fn((V _arrowThis1222, int _argc1214, V L_1220, V i_1221, V _a1218, V _a1219, V[] _rest1215) => {
V lx_1223 = default;
V ly_1224 = default;
V lz_1225 = default;
V lrx_1226 = default;
V lry_1227 = default;
V lrz_1228 = default;
V el_1229 = default;
V fr_1230 = default;
{ V _t1231 = GetC(L_1220, "c", ref _ic[712]);
{ V _t1232 = ListOf(_t1231);
{ V _t1233 = GetIdx(_t1232, 0D);
lx_1223 = _t1233; }
{ V _t1234 = GetIdx(_t1232, 1D);
ly_1224 = _t1234; }
{ V _t1235 = GetIdx(_t1232, 2D);
lz_1225 = _t1235; }
} }
{ V _t1236 = GetC(L_1220, "r", ref _ic[713]);
{ V _t1237 = ListOf(_t1236);
{ V _t1238 = GetIdx(_t1237, 0D);
lrx_1226 = _t1238; }
{ V _t1239 = GetIdx(_t1237, 1D);
lry_1227 = _t1239; }
{ V _t1240 = GetIdx(_t1237, 2D);
lrz_1228 = _t1240; }
} }
el_1229 = GetK(GetC(E_904, "lumps", ref _ic[714]), i_1221);
fr_1230 = (((((-(ToNum(lx_1223) - 50D)) * syb_923) + (ToNum(lz_1225) * cyb_922)) > dB_1213) ? V.True : V.False);
Call(set_961, V.Undef, el_1229, ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(lx_1223) - 50D) * cyb_922)) + (ToNum(lz_1225) * syb_923)))), ly_1224, Arr(Arr(((V)((ToNum(lrx_1226) * cyb_922))), ((V)(0D))), Arr(((V)(0D)), lry_1227), Arr(((V)((ToNum(lrz_1228) * syb_923))), ((V)(0D))))), glob_939));
if (!SEq(fr_1230, GetC(el_1229, "__fr", ref _ic[715]))) {
Set(el_1229, "__fr", fr_1230);
InvokeC(GetC(el_1229, "parentNode", ref _ic[719]), "insertBefore", ref _ic[720], el_1229, (Truthy(fr_1230) ? GetC(GetC(E_904, "body", ref _ic[716]), "nextSibling", ref _ic[717]) : GetC(E_904, "body", ref _ic[718])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_904, "neck3", ref _ic[723]))) {
V N3_1241 = default;
V nx_1242 = default;
V ny_1243 = default;
V nz_1244 = default;
V nrx_1245 = default;
V nry_1246 = default;
V nrz_1247 = default;
N3_1241 = GetC(D_902, "neck3", ref _ic[724]);
{ V _t1248 = GetC(N3_1241, "c", ref _ic[725]);
{ V _t1249 = ListOf(_t1248);
{ V _t1250 = GetIdx(_t1249, 0D);
nx_1242 = _t1250; }
{ V _t1251 = GetIdx(_t1249, 1D);
ny_1243 = _t1251; }
{ V _t1252 = GetIdx(_t1249, 2D);
nz_1244 = _t1252; }
} }
{ V _t1253 = GetC(N3_1241, "r", ref _ic[726]);
{ V _t1254 = ListOf(_t1253);
{ V _t1255 = GetIdx(_t1254, 0D);
nrx_1245 = _t1255; }
{ V _t1256 = GetIdx(_t1254, 1D);
nry_1246 = _t1256; }
{ V _t1257 = GetIdx(_t1254, 2D);
nrz_1247 = _t1257; }
} }
Call(set_961, V.Undef, GetC(E_904, "neck3", ref _ic[727]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(nx_1242) - 50D) * cyb_922)) + (ToNum(nz_1244) * syb_923)))), ny_1243, Arr(Arr(((V)((ToNum(nrx_1245) * cyb_922))), ((V)(0D))), Arr(((V)(0D)), nry_1246), Arr(((V)((ToNum(nrz_1247) * syb_923))), ((V)(0D))))), glob_939));
}
pf_962 = H374(ToNum(GetC(P_900, "puff", ref _ic[728])), (-0.5), 1.2);
hF_963 = (NumTruthy(pf_962) ? FnTup((V _arrowThis1266, int _argc1258, V x_1264, V y_1265, V _a1262, V _a1263, V[] _rest1259) => {
double dy_1267 = 0;
double g_1268 = 0;
dy_1267 = (ToNum(y_1265) - 58D);
g_1268 = FdLibm.Exp((((-dy_1267) * dy_1267) / 80D));
return CallT(headT_945, V.Undef, Add(x_1264, ((V)((((((LtN(x_1264, 50D) ? (-1D) : 1D) * pf_962) * 3.2) * g_1268) * H374((System.Math.Abs((ToNum(x_1264) - 50D)) / 20D), 0D, 1D))))), y_1265);
return default;
}, 2, "", true) : headT_945);
skD_964 = (Truthy(GetC(I_899, "furH", ref _ic[733])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_24, V.Undef, GetC(I_899, "furH", ref _ic[729]), ((V)(yh_917))), "map", ref _ic[730], Fn((V _arrowThis1276, int _argc1269, V p_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
Tup q_1277 = default;
q_1277 = CallT(hF_963, V.Undef, GetIdx(p_1275, 0D), GetIdx(p_1275, 1D));
return ((V)(JsStrBuf.Begin().N(H378(ToNum(q_1277.Get(0)))).S(" ").N(H378(ToNum(q_1277.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _ic[731], ((V)("L")))).S("Z").End())) : Call(toD_25, V.Undef, GetC(R_903, "skull", ref _ic[732]), hF_963));
Call(set_961, V.Undef, GetC(E_904, "skull", ref _ic[734]), ((V)("d")), skD_964);
Call(set_961, V.Undef, GetC(E_904, "clip", ref _ic[735]), ((V)("d")), skD_964);
rd_965 = H374(ToNum(GetC(P_900, "red", ref _ic[736])), 0D, 1D);
gr_966 = H374(ToNum(GetC(P_900, "green", ref _ic[737])), 0D, 1D);
Call(set_961, V.Undef, GetC(E_904, "tintR", ref _ic[738]), ((V)("d")), skD_964);
Call(set_961, V.Undef, GetC(E_904, "tintR", ref _ic[739]), ((V)("opacity")), ((V)(H378((rd_965 * 0.34)))));
Call(set_961, V.Undef, GetC(E_904, "tintG", ref _ic[740]), ((V)("d")), skD_964);
Call(set_961, V.Undef, GetC(E_904, "tintG", ref _ic[741]), ((V)("opacity")), ((V)(H378((gr_966 * 0.26)))));
if ((gr_966 > 0.01)) {
Call(set_961, V.Undef, GetC(E_904, "bodyG", ref _ic[742]), ((V)("d")), InvokeC(GetC(E_904, "body", ref _ic[743]), "getAttribute", ref _ic[744], ((V)("d"))));
}
Call(set_961, V.Undef, GetC(E_904, "bodyG", ref _ic[745]), ((V)("opacity")), ((V)(H378((gr_966 * 0.26)))));
keys_967 = NewObj(4).Put("body", ((V)(0D))).Put("head", ((V)(1D))).Put("collar", ((V)(1.5))).Put("prop", (!GetC(I_899, "propZ", ref _ic[747]).IsNullish ? GetC(I_899, "propZ", ref _ic[746]) : ((V)(5D)))).V;
Set(I_899, "W", NewObj(0).V);
InvokeC(GetC(R_903, "feet", ref _ic[801]), "forEach", ref _ic[802], Fn((V _arrowThis1286, int _argc1278, V f_1284, V i_1285, V _a1282, V _a1283, V[] _rest1279) => {
double st_1287 = 0;
double cy_1288 = 0;
V z_1289 = default;
double X_1290 = 0;
double fsd_1291 = 0;
V FS0_1292 = default;
Tup FS_1293 = default;
V fd_1294 = default;
V zp_1295 = default;
st_1287 = H374(ToNum((((V)(ToNum(GetC(P_900, "sit", ref _ic[748])))) is var _t1296 && Truthy(_t1296) ? _t1296 : ((V)(0D)))), 0D, 1D);
cy_1288 = ((ToNum(GetC(f_1284, "y", ref _ic[749])) - ToNum((Truthy(i_1285) ? GetC(P_900, "footR", ref _ic[750]) : GetC(P_900, "footL", ref _ic[751])))) + (st_1287 * 4.6));
z_1289 = Add((!GetC(D_902, "footZ", ref _ic[753]).IsNullish ? GetC(D_902, "footZ", ref _ic[752]) : ((V)(8D))), ((V)((st_1287 * 7D))));
X_1290 = ((50D + (((ToNum(GetC(f_1284, "x", ref _ic[754])) - 50D) * (1D + (st_1287 * 0.3))) * cyb_922)) + (ToNum(z_1289) * syb_923));
fsd_1291 = (LtN(GetC(f_1284, "x", ref _ic[755]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_902, "web", ref _ic[756]))) {
V W_1297 = default;
V kk_1298 = default;
double ao_1299 = 0;
double co_1300 = 0;
double so_1301 = 0;
double bx0_1302 = 0;
double d0_1303 = 0;
V mp_1304 = default;
V fd_1305 = default;
W_1297 = GetC(D_902, "web", ref _ic[757]);
kk_1298 = (GetC(W_1297, "k", ref _ic[758]) is var _t1306 && Truthy(_t1306) ? _t1306 : ((V)(0.32)));
ao_1299 = ((ToNum((GetC(W_1297, "out", ref _ic[759]) is var _t1307 && Truthy(_t1307) ? _t1307 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1284, "x", ref _ic[760]), 50D) ? (-1D) : 1D));
co_1300 = FdLibm.Cos(ao_1299);
so_1301 = FdLibm.Sin(ao_1299);
bx0_1302 = (50D + ((ToNum(GetC(f_1284, "x", ref _ic[761])) - 50D) * (1D + (st_1287 * 0.3))));
d0_1303 = (((-(bx0_1302 - 50D)) * syb_923) + (ToNum(z_1289) * cyb_922));
mp_1304 = FnTup((V _arrowThis1316, int _argc1308, V u_1314, V v_1315, V _a1312, V _a1313, V[] _rest1309) => {
double wx_1317 = 0;
double wz_1318 = 0;
wx_1317 = ((bx0_1302 + (ToNum(u_1314) * co_1300)) + (ToNum(v_1315) * so_1301));
wz_1318 = ((ToNum(z_1289) - (ToNum(u_1314) * so_1301)) + (ToNum(v_1315) * co_1300));
return CallT(glob_939, V.Undef, ((V)(((50D + ((wx_1317 - 50D) * cyb_922)) + (wz_1318 * syb_923)))), ((V)((cy_1288 + (ToNum(kk_1298) * ((((-(wx_1317 - 50D)) * syb_923) + (wz_1318 * cyb_922)) - d0_1303))))));
return default;
}, 2, "", true);
fd_1305 = Call(toD_25, V.Undef, GetC(R_903, "web", ref _ic[762]), mp_1304);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[763]), i_1285), "f", ref _ic[764]), ((V)("d")), fd_1305);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[765]), i_1285), "clip", ref _ic[766]), ((V)("d")), fd_1305);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[767]), i_1285), "p", ref _ic[768]), ((V)("d")), (Truthy(GetC(R_903, "webT", ref _ic[770])) ? Call(toD_25, V.Undef, GetC(R_903, "webT", ref _ic[769]), mp_1304) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_904, "feet", ref _ic[771]), i_1285), "leg", ref _ic[772]))) {
V L_1319 = default;
Tup h0_1320 = default;
Tup top_1321 = default;
L_1319 = GetC(W_1297, "leg", ref _ic[773]);
h0_1320 = CallT(mp_1304, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1321 = CallT(glob_939, V.Undef, ((V)(X_1290)), ((V)(Min((cy_1288 - 1D), ToNum(Add(GetC(L_1319, "top", ref _ic[774]), ((V)(((cy_1288 - ToNum(GetC(f_1284, "y", ref _ic[775]))) * 0.4)))))))));
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[776]), i_1285), "leg", ref _ic[777]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H378(ToNum(h0_1320.Get(0)))).S(" ").N(H378(ToNum(h0_1320.Get(1)))).S(" L").N(H378(ToNum(top_1321.Get(0)))).S(" ").N(H378(ToNum(top_1321.Get(1)))).End())));
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[778]), i_1285), "leg", ref _ic[779]), ((V)("stroke-width")), ((V)(H378((ToNum((GetC(L_1319, "w", ref _ic[780]) is var _t1322 && Truthy(_t1322) ? _t1322 : ((V)(3D)))) * System.Math.Sqrt(sy_934))))));
}
SetK(keys_967, ((V)((Truthy(i_1285) ? "footR" : "footL"))), Add(((V)(d0_1303)), (!GetC(D_902, "footK", ref _ic[782]).IsNullish ? GetC(D_902, "footK", ref _ic[781]) : ((V)((-10D))))));
SetK(GetC(I_899, "W", ref _ic[783]), ((V)((Truthy(i_1285) ? "footR" : "footL"))), Call(glob_939, V.Undef, ((V)(X_1290)), ((V)(cy_1288))));
return default;
}
FS0_1292 = (GetC(D_902, "footS", ref _ic[784]) is var _t1323 && Truthy(_t1323) ? _t1323 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1293 = new Tup(((V)((ToNum(GetIdx(FS0_1292, 0D)) * (1D + (st_1287 * 0.06))))), ((V)((ToNum(GetIdx(FS0_1292, 1D)) * (1D + (st_1287 * 0.75))))), GetIdx(FS0_1292, 2D));
fd_1294 = Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(X_1290)), ((V)(cy_1288)), Arr(Arr(((V)((ToNum(FS_1293.Get(0)) * cyb_922))), ((V)(0D))), Arr(((V)(((((fsd_1291 * st_1287) * ToNum(FS_1293.Get(1))) * 0.28) * cyb_922))), FS_1293.Get(1)), Arr(((V)((ToNum(FS_1293.Get(2)) * syb_923))), ((V)(0D))))), glob_939);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[785]), i_1285), "f", ref _ic[786]), ((V)("d")), fd_1294);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[787]), i_1285), "clip", ref _ic[788]), ((V)("d")), fd_1294);
zp_1295 = Add(z_1289, ((V)(7.5)));
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[789]), i_1285), "p", ref _ic[790]), ((V)("d")), InvokeC(InvokeC((GetC(D_902, "pads", ref _ic[792]) is var _t1340 && Truthy(_t1340) ? _t1340 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _ic[793], Fn((V _arrowThis1339, int _argc1324, V _a1326, V _a1327, V _a1328, V _a1329, V[] _rest1325) => {
V dx_1332 = default;
V dy_1334 = default;
V rx_1336 = default;
V ry_1338 = default;
{ V _t1330 = ListOf(_a1326);
{ V _t1331 = GetIdx(_t1330, 0D);
dx_1332 = _t1331; }
{ V _t1333 = GetIdx(_t1330, 1D);
dy_1334 = _t1333; }
{ V _t1335 = GetIdx(_t1330, 2D);
rx_1336 = _t1335; }
{ V _t1337 = GetIdx(_t1330, 3D);
ry_1338 = _t1337; }
}
return Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1284, "x", ref _ic[791])) * (1D + (st_1287 * 0.3))) - (st_1287 * 15D)))), dx_1332)) - (((fsd_1291 * st_1287) * ToNum(dy_1334)) * 0.28)) - 50D) * cyb_922)) + (ToNum(zp_1295) * syb_923)))), ((V)(((cy_1288 + (ToNum(dy_1334) * (1D + (st_1287 * 0.75)))) - (st_1287 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1336) * cyb_922))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1338) * (1D + (st_1287 * 0.6)))))))), glob_939);
}, 1, "", true)), "join", ref _ic[794], ((V)(" "))));
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "feet", ref _ic[795]), i_1285), "p", ref _ic[796]), ((V)("opacity")), ((V)(H378((0.9 * H372((cyb_922 * 3D)))))));
SetK(keys_967, ((V)((Truthy(i_1285) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1284, "x", ref _ic[797])) - 50D)) * syb_923) + (ToNum(z_1289) * cyb_922)))), (!GetC(D_902, "footK", ref _ic[799]).IsNullish ? GetC(D_902, "footK", ref _ic[798]) : ((V)((-10D))))));
SetK(GetC(I_899, "W", ref _ic[800]), ((V)((Truthy(i_1285) ? "footR" : "footL"))), Call(glob_939, V.Undef, ((V)(X_1290)), ((V)(cy_1288))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_904, "crest", ref _ic[803]))) {
InvokeC(GetC(D_902, "crest", ref _ic[812]), "forEach", ref _ic[813], Fn((V _arrowThis1349, int _argc1341, V C_1347, V i_1348, V _a1345, V _a1346, V[] _rest1342) => {
double a_1350 = 0;
double ca_1351 = 0;
double sa_1352 = 0;
V u0_1353 = default;
V v0_1354 = default;
double tu_1355 = 0;
double st_1356 = 0;
double ct_1357 = 0;
a_1350 = (((ToNum(Add((GetC(P_900, "earL", ref _ic[804]) is var _t1358 && Truthy(_t1358) ? _t1358 : ((V)(0D))), (GetC(P_900, "earR", ref _ic[805]) is var _t1359 && Truthy(_t1359) ? _t1359 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1347, "k", ref _ic[807]).IsNullish ? GetC(C_1347, "k", ref _ic[806]) : ((V)(1D))))) * D2R_11);
ca_1351 = FdLibm.Cos(a_1350);
sa_1352 = FdLibm.Sin(a_1350);
{ V _t1360 = GetC(C_1347, "root", ref _ic[808]);
{ V _t1361 = ListOf(_t1360);
{ V _t1362 = GetIdx(_t1361, 0D);
u0_1353 = _t1362; }
{ V _t1363 = GetIdx(_t1361, 1D);
v0_1354 = _t1363; }
} }
tu_1355 = (ToNum((GetC(C_1347, "turn", ref _ic[809]) is var _t1364 && Truthy(_t1364) ? _t1364 : ((V)(0D)))) * D2R_11);
st_1356 = FdLibm.Sin(tu_1355);
ct_1357 = FdLibm.Cos(tu_1355);
Call(set_961, V.Undef, GetK(GetC(E_904, "crest", ref _ic[810]), i_1348), ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_903, "crest", ref _ic[811]), i_1348), FnTup((V _arrowThis1373, int _argc1365, V u_1371, V v_1372, V _a1369, V _a1370, V[] _rest1366) => {
double du_1374 = 0;
double dv_1375 = 0;
double U_1376 = 0;
V V_1377 = default;
du_1374 = (ToNum(u_1371) - ToNum(u0_1353));
dv_1375 = (ToNum(v_1372) - ToNum(v0_1354));
U_1376 = (ToNum(Add(u0_1353, ((V)((du_1374 * ca_1351))))) - (dv_1375 * sa_1352));
V_1377 = Add(Add(v0_1354, ((V)((du_1374 * sa_1352)))), ((V)((dv_1375 * ca_1351))));
return CallT(sph_947, V.Undef, Add(HX_907, ((V)((U_1376 * st_1356)))), V_1377, ((V)(((-U_1376) * ct_1357))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_903, "ears", ref _ic[897]), "forEach", ref _ic[898], Fn((V _arrowThis1386, int _argc1378, V e_1384, V i_1385, V _a1382, V _a1383, V[] _rest1379) => {
double a_1387 = 0;
V px_1388 = default;
V py_1389 = default;
V S_1390 = default;
V pts_1391 = default;
double lim_1392 = 0;
V zm_1393 = default;
V bend_1394 = default;
V ed_1395 = default;
V hdAt_1396 = default;
V tq_1397 = default;
Tup tb_1398 = default;
a_1387 = (ToNum((Truthy(GetC(e_1384, "flop", ref _ic[820])) ? ((V)((ToNum((LtN(GetC(e_1384, "side", ref _ic[816]), 0D) ? GetC(P_900, "earL", ref _ic[814]) : ((V)((-ToNum(GetC(P_900, "earR", ref _ic[815]))))))) * 0.9))) : (LtN(GetC(e_1384, "side", ref _ic[819]), 0D) ? ((V)((-ToNum(GetC(P_900, "earL", ref _ic[817]))))) : GetC(P_900, "earR", ref _ic[818])))) * D2R_11);
{ V _t1399 = GetC(e_1384, "pivot", ref _ic[821]);
{ V _t1400 = ListOf(_t1399);
{ V _t1401 = GetIdx(_t1400, 0D);
px_1388 = _t1401; }
{ V _t1402 = GetIdx(_t1400, 1D);
py_1389 = _t1402; }
} }
S_1390 = GetC(e_1384, "S", ref _ic[822]);
pts_1391 = Arr();
lim_1392 = ((ToNum(SR_910) * ToNum(SR_910)) * 0.81);
if (Truthy(GetC(e_1384, "lobe", ref _ic[823]))) {
V lx_1403 = default;
V ly_1404 = default;
V la_1405 = default;
V lb_1406 = default;
V lc_1407 = default;
V lz_1408 = default;
V lr_1409 = default;
double ca_1410 = 0;
double sa_1411 = 0;
double vx_1412 = 0;
double vy_1413 = 0;
double cx_1414 = 0;
V cy_1415 = default;
double rr_1416 = 0;
double cr_1417 = 0;
double sr_1418 = 0;
V pv_1419 = default;
Tup C_1420 = default;
V ld_1421 = default;
double bk_1422 = 0;
V msh_1423 = default;
{ V _t1424 = GetC(e_1384, "lobe", ref _ic[824]);
{ V _t1425 = ListOf(_t1424);
{ V _t1426 = GetIdx(_t1425, 0D);
lx_1403 = _t1426; }
{ V _t1427 = GetIdx(_t1425, 1D);
ly_1404 = _t1427; }
{ V _t1428 = GetIdx(_t1425, 2D);
la_1405 = _t1428; }
{ V _t1429 = GetIdx(_t1425, 3D);
lb_1406 = _t1429; }
{ V _t1430 = GetIdx(_t1425, 4D);
lc_1407 = _t1430; }
{ V _t1431 = GetIdx(_t1425, 5D);
lz_1408 = _t1431; }
{ V _t1432 = GetIdx(_t1425, 6D);
lr_1409 = _t1432; }
} }
ca_1410 = FdLibm.Cos(a_1387);
sa_1411 = FdLibm.Sin(a_1387);
vx_1412 = (ToNum(lx_1403) - ToNum(px_1388));
vy_1413 = (ToNum(ly_1404) - ToNum(py_1389));
cx_1414 = (ToNum(Add(px_1388, ((V)((vx_1412 * ca_1410))))) - (vy_1413 * sa_1411));
cy_1415 = Add(Add(py_1389, ((V)((vx_1412 * sa_1411)))), ((V)((vy_1413 * ca_1410))));
rr_1416 = ((ToNum((lr_1409 is var _t1433 && Truthy(_t1433) ? _t1433 : ((V)(0D)))) * D2R_11) + a_1387);
cr_1417 = FdLibm.Cos(rr_1416);
sr_1418 = FdLibm.Sin(rr_1416);
pv_1419 = FnTup((V _arrowThis1443, int _argc1434, V x_1440, V y_1441, V z_1442, V _a1439, V[] _rest1435) => {
double z1_1444 = 0;
z1_1444 = (((-ToNum(x_1440)) * syh_925) + (ToNum(z_1442) * cyh_924));
return new Tup(((V)(((ToNum(x_1440) * cyh_924) + (ToNum(z_1442) * syh_925)))), ((V)(((ToNum(y_1441) * cp_926) - ((z1_1444 * sp_927) * KY_913)))));
return default;
}, 3, "", true);
C_1420 = CallT(pv_1419, V.Undef, ((V)((cx_1414 - ToNum(HX_907)))), ((V)((ToNum(cy_1415) - ToNum(HY_908)))), (lz_1408 is var _t1445 && Truthy(_t1445) ? _t1445 : ((V)(0D))));
ld_1421 = Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_907, C_1420.Get(0)), Add(HY_908, C_1420.Get(1)), Arr(Call(pv_1419, V.Undef, ((V)((ToNum(la_1405) * cr_1417))), ((V)((ToNum(la_1405) * sr_1418))), ((V)(0D))), Call(pv_1419, V.Undef, ((V)(((-ToNum(lb_1406)) * sr_1418))), ((V)((ToNum(lb_1406) * cr_1417))), ((V)(0D))), Call(pv_1419, V.Undef, ((V)(0D)), ((V)(0D)), lc_1407))), headT_945);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[825]), i_1385), "o", ref _ic[826]), ((V)("d")), ld_1421);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[827]), i_1385), "clip", ref _ic[828]), ((V)("d")), ld_1421);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[829]), i_1385), "n", ref _ic[830]), ((V)("opacity")), ((V)(0D)));
bk_1422 = (1D - H372(((((-ToNum(GetC(e_1384, "side", ref _ic[831]))) * syh_925) - 0.2) / 0.35)));
msh_1423 = ((V)(JsStrBuf.Begin().S("translate(").N(H378(((((-ToNum(GetC(e_1384, "side", ref _ic[832]))) * (1D - bk_1422)) * 2D) * ToNum(Add(la_1405, lb_1406))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_904, "ears", ref _ic[835]), i_1385), "mk", ref _ic[836]) is var _t1455 && Truthy(_t1455) ? _t1455 : Arr()), "forEach", ref _ic[837], Fn((V _arrowThis1454, int _argc1446, V m_1452, V j_1453, V _a1450, V _a1451, V[] _rest1447) => {
Call(set_961, V.Undef, m_1452, ((V)("d")), (Truthy(j_1453) ? InvokeC(GetC(E_904, "body", ref _ic[833]), "getAttribute", ref _ic[834], ((V)("d"))) : skD_964));
Call(set_961, V.Undef, m_1452, ((V)("transform")), msh_1423);
return default;
}, 2, "", true));
SetK(keys_967, ((V)((Truthy(i_1385) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_899, "W", ref _ic[838]), ((V)((Truthy(i_1385) ? "earR" : "earL"))), Call(headT_945, V.Undef, Add(HX_907, C_1420.Get(0)), Add(Add(HY_908, C_1420.Get(1)), ((V)((ToNum(lb_1406) * 0.8))))));
return default;
}
zm_1393 = Fn((V _arrowThis1464, int _argc1456, V x_1462, V y_1463, V _a1460, V _a1461, V[] _rest1457) => {
double dx_1465 = 0;
double dy_1466 = 0;
double q_1467 = 0;
dx_1465 = (ToNum(x_1462) - ToNum(HX_907));
dy_1466 = (ToNum(y_1463) - ToNum(HY_908));
q_1467 = ((1D - ((dx_1465 / ToNum(SR_910)) * (dx_1465 / ToNum(SR_910)))) - ((dy_1466 / ToNum(SRY_912)) * (dy_1466 / ToNum(SRY_912))));
return ((V)((Truthy(GetC(e_1384, "flop", ref _ic[839])) ? ((q_1467 > 0D) ? ((0.12 * ToNum(SR_910)) * System.Math.Sqrt(q_1467)) : 1D) : ((q_1467 > 0D) ? (((-0.35) * ToNum(SR_910)) * System.Math.Sqrt(q_1467)) : 0D))));
return default;
}, 2, "", true);
bend_1394 = FnTup((V _arrowThis1477, int _argc1468, V x_1474, V y_1475, V w_1476, V _a1473, V[] _rest1469) => {
double vx_1478 = 0;
double vy_1479 = 0;
double c_1480 = 0;
double s_1481 = 0;
vx_1478 = (ToNum(x_1474) - ToNum(px_1388));
vy_1479 = (ToNum(y_1475) - ToNum(py_1389));
c_1480 = FdLibm.Cos((a_1387 * ToNum(w_1476)));
s_1481 = FdLibm.Sin((a_1387 * ToNum(w_1476)));
return new Tup(((V)((ToNum(Add(px_1388, ((V)((vx_1478 * c_1480))))) - (vy_1479 * s_1481)))), Add(Add(py_1389, ((V)((vx_1478 * s_1481)))), ((V)((vy_1479 * c_1480)))));
return default;
}, 3, "", true);
{
foreach (V _k1482 in new JsIter(GetC(S_1390, "secs", ref _ic[840]))) {
V q_1483 = default;
q_1483 = _k1482;
double w_1484 = 0;
double c_1485 = 0;
double s_1486 = 0;
double nx_1487 = 0;
double ny_1488 = 0;
V cx_1489 = default;
V cy_1490 = default;
w_1484 = Pow(ToNum(GetC(q_1483, "s", ref _ic[841])), 1.3);
c_1485 = FdLibm.Cos((a_1387 * w_1484));
s_1486 = FdLibm.Sin((a_1387 * w_1484));
nx_1487 = ((ToNum(GetC(S_1390, "nx", ref _ic[842])) * c_1485) - (ToNum(GetC(S_1390, "ny", ref _ic[843])) * s_1486));
ny_1488 = ((ToNum(GetC(S_1390, "nx", ref _ic[844])) * s_1486) + (ToNum(GetC(S_1390, "ny", ref _ic[845])) * c_1485));
{ Tup _t1491 = CallT(bend_1394, V.Undef, GetC(q_1483, "cx", ref _ic[846]), GetC(q_1483, "cy", ref _ic[847]), ((V)(w_1484))).Listed();
cx_1489 = _t1491.Get(0);
cy_1490 = _t1491.Get(1);
}
{
double k_1492 = 0;
k_1492 = 0D;
while (true) {
if (!((k_1492 < 14D))) break;
double f_1494 = 0;
double cf_1495 = 0;
V X_1496 = default;
V Y_1497 = default;
double Z_1498 = 0;
double dx_1499 = 0;
double dy_1500 = 0;
f_1494 = ((k_1492 / 14D) * TAU_12);
cf_1495 = FdLibm.Cos(f_1494);
X_1496 = Add(cx_1489, ((V)(((nx_1487 * ToNum(GetC(q_1483, "hw", ref _ic[848]))) * cf_1495))));
Y_1497 = Add(cy_1490, ((V)(((ny_1488 * ToNum(GetC(q_1483, "hw", ref _ic[849]))) * cf_1495))));
if (!(Truthy(GetC(e_1384, "flop", ref _ic[850])))) {
double wr_1501 = 0;
wr_1501 = (1D - H372(((ToNum(GetC(q_1483, "s", ref _ic[851])) - 0.08) / 0.3)));
if ((wr_1501 > 0D)) {
double dx0_1502 = 0;
double dy0_1503 = 0;
double rr_1504 = 0;
dx0_1502 = (ToNum(X_1496) - ToNum(HX_907));
dy0_1503 = (ToNum(Y_1497) - ToNum(HY_908));
rr_1504 = Hypot((dx0_1502 / ToNum(SR_910)), (dy0_1503 / ToNum(SRY_912)));
if ((rr_1504 > 0.94)) {
double r1_1505 = 0;
r1_1505 = (0.94 + ((rr_1504 - 0.94) * (1D - wr_1501)));
X_1496 = Add(HX_907, ((V)(((dx0_1502 * r1_1505) / rr_1504))));
Y_1497 = Add(HY_908, ((V)(((dy0_1503 * r1_1505) / rr_1504))));
}
}
}
Z_1498 = ((ToNum(Call(zm_1393, V.Undef, X_1496, Y_1497)) - (ToNum(GetC(q_1483, "hd", ref _ic[852])) * 0.15)) + (ToNum(GetC(q_1483, "hd", ref _ic[853])) * FdLibm.Sin(f_1494)));
dx_1499 = (ToNum(X_1496) - ToNum(HX_907));
dy_1500 = (ToNum(Y_1497) - ToNum(HY_908));
if (Truthy((GetC(e_1384, "flop", ref _ic[854]) is var _t1506 && Truthy(_t1506) ? _t1506 : ((((((dx_1499 / ToNum(SR_910)) * (dx_1499 / ToNum(SR_910))) + ((dy_1500 / ToNum(SRY_912)) * (dy_1500 / ToNum(SRY_912)))) + ((Z_1498 / ToNum(SR_910)) * (Z_1498 / ToNum(SR_910)))) >= 0.81) ? V.True : V.False)))) {
InvokeC(pts_1391, "push", ref _ic[855], Call(sph_947, V.Undef, X_1496, Y_1497, ((V)(Z_1498))));
}
k_1492++;
}
}
}
}
ed_1395 = Call(closedD_29, V.Undef, Call(hull_28, V.Undef, pts_1391));
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[856]), i_1385), "o", ref _ic[857]), ((V)("d")), ed_1395);
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[858]), i_1385), "clip", ref _ic[859]), ((V)("d")), ed_1395);
hdAt_1396 = Fn((V _arrowThis1514, int _argc1507, V s_1513, V _a1510, V _a1511, V _a1512, V[] _rest1508) => {
V L_1515 = default;
double j_1516 = 0;
V A_1517 = default;
V B_1518 = default;
double u_1519 = 0;
L_1515 = GetC(S_1390, "secs", ref _ic[860]);
j_1516 = 0D;
while (((j_1516 < (ToNum(GetC(L_1515, "length", ref _ic[861])) - 2D)) && Lt(GetC(GetIdx(L_1515, (j_1516 + 1D)), "s", ref _ic[862]), s_1513))) {
j_1516++;
}
A_1517 = GetIdx(L_1515, j_1516);
B_1518 = (GetIdx(L_1515, (j_1516 + 1D)) is var _t1520 && Truthy(_t1520) ? _t1520 : A_1517);
u_1519 = (Gt(GetC(B_1518, "s", ref _ic[866]), GetC(A_1517, "s", ref _ic[867])) ? H374(((ToNum(s_1513) - ToNum(GetC(A_1517, "s", ref _ic[863]))) / (ToNum(GetC(B_1518, "s", ref _ic[864])) - ToNum(GetC(A_1517, "s", ref _ic[865])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1517, "hd", ref _ic[870]), GetC(B_1518, "hd", ref _ic[871]), ((V)(u_1519)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1384, "n", ref _ic[872]))) {
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[873]), i_1385), "n", ref _ic[874]), ((V)("d")), Call(toD_25, V.Undef, GetC(e_1384, "n", ref _ic[875]), FnTup((V _arrowThis1529, int _argc1521, V x_1527, V y_1528, V _a1525, V _a1526, V[] _rest1522) => {
double s_1530 = 0;
V hd_1531 = default;
V bx_1532 = default;
V by_1533 = default;
s_1530 = H374(((((ToNum(x_1527) - ToNum(px_1388)) * ToNum(GetC(e_1384, "ux", ref _ic[876]))) + ((ToNum(y_1528) - ToNum(py_1389)) * ToNum(GetC(e_1384, "uy", ref _ic[877])))) / ToNum(GetC(S_1390, "amax", ref _ic[878]))), 0D, 1D);
hd_1531 = Call(hdAt_1396, V.Undef, ((V)(s_1530)));
{ Tup _t1534 = CallT(bend_1394, V.Undef, x_1527, y_1528, ((V)(Pow(s_1530, 1.3)))).Listed();
bx_1532 = _t1534.Get(0);
by_1533 = _t1534.Get(1);
}
return CallT(sph_947, V.Undef, bx_1532, by_1533, ((V)(((ToNum(Call(zm_1393, V.Undef, bx_1532, by_1533)) - (ToNum(hd_1531) * 0.15)) + (ToNum(hd_1531) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_961, V.Undef, GetC(GetK(GetC(E_904, "ears", ref _ic[879]), i_1385), "n", ref _ic[880]), ((V)("opacity")), ((V)(H378((0.8 * H372(((cyh_924 * cp_926) * 3D)))))));
SetK(keys_967, ((V)((Truthy(i_1385) ? "earR" : "earL"))), (Truthy(GetC(e_1384, "behind", ref _ic[882])) ? ((V)((-99D))) : Add(Call(sphZ_948, V.Undef, px_1388, py_1389, Call(zm_1393, V.Undef, px_1388, py_1389)), ((V)((Truthy(GetC(e_1384, "flop", ref _ic[881])) ? 2.5 : 1D))))));
if (Truthy((GetC(D_902, "earK", ref _ic[883]) is var _t1535 && !Truthy(_t1535) ? _t1535 : (!(Truthy(GetC(e_1384, "behind", ref _ic[884]))) ? V.True : V.False)))) {
V k_1536 = default;
double hf_1537 = 0;
k_1536 = Add(GetK(keys_967, ((V)((Truthy(i_1385) ? "earR" : "earL")))), GetC(D_902, "earK", ref _ic[885]));
hf_1537 = (cyh_924 * cp_926);
if (!GetC(D_902, "earF", ref _ic[886]).IsNullish) {
if (Truthy(GetC(I_899, "eBk", ref _ic[887]))) {
if (Gt(((V)(hf_1537)), Add(GetC(D_902, "earF", ref _ic[888]), ((V)(0.05))))) {
Set(I_899, "eBk", ((V)(0D)));
}
} else {
if ((hf_1537 < (ToNum(GetC(D_902, "earF", ref _ic[889])) - 0.05))) {
Set(I_899, "eBk", ((V)(1D)));
}
}
}
SetK(keys_967, ((V)((Truthy(i_1385) ? "earR" : "earL"))), ((GtN(k_1536, 1.35) && !(Truthy(GetC(I_899, "eBk", ref _ic[890])))) ? k_1536 : ((V)((-40D)))));
}
tq_1397 = GetIdx(GetC(S_1390, "secs", ref _ic[891]), (ToNum(GetC(GetC(S_1390, "secs", ref _ic[892]), "length", ref _ic[893])) - 1D));
tb_1398 = CallT(bend_1394, V.Undef, GetC(tq_1397, "cx", ref _ic[894]), GetC(tq_1397, "cy", ref _ic[895]), ((V)(1D)));
SetK(GetC(I_899, "W", ref _ic[896]), ((V)((Truthy(i_1385) ? "earR" : "earL"))), Call(sph_947, V.Undef, tb_1398.Get(0), tb_1398.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
if (Truthy(GetC(D_902, "wing", ref _ic[899]))) {
InvokeC(GetC(R_903, "arms", ref _ic[924]), "forEach", ref _ic[925], Fn((V _arrowThis1546, int _argc1538, V a_1544, V i_1545, V _a1542, V _a1543, V[] _rest1539) => {
V WG_1547 = default;
V sd_1548 = default;
V Lf_1549 = default;
double av_1550 = 0;
double o_1551 = 0;
double co_1552 = 0;
double so_1553 = 0;
double om_1554 = 0;
double lm_1555 = 0;
double cw_1556 = 0;
double sw_1557 = 0;
double cl_1558 = 0;
double sl_1559 = 0;
V ro_1560 = default;
V ry0_1561 = default;
V rz0_1562 = default;
double xr_1563 = 0;
V rot_1564 = default;
V W3_1565 = default;
V P3_1566 = default;
Tup Nv_1567 = default;
double nd_1568 = 0;
Tup C_1569 = default;
double dC_1570 = 0;
V bz0_1571 = default;
WG_1547 = GetC(D_902, "wing", ref _ic[900]);
sd_1548 = GetC(a_1544, "side", ref _ic[901]);
Lf_1549 = (LtN(sd_1548, 0D) ? V.True : V.False);
av_1550 = H374((ToNum((Truthy(Lf_1549) ? GetC(P_900, "armL", ref _ic[902]) : GetC(P_900, "armR", ref _ic[903]))) - (ToNum((Truthy(Lf_1549) ? GetC(P_900, "hLy", ref _ic[904]) : GetC(P_900, "hRy", ref _ic[905]))) * 2D)), (-40D), 170D);
o_1551 = (ToNum((GetC(WG_1547, "out", ref _ic[906]) is var _t1572 && Truthy(_t1572) ? _t1572 : ((V)(0D)))) * D2R_11);
co_1552 = FdLibm.Cos(o_1551);
so_1553 = FdLibm.Sin(o_1551);
om_1554 = (ToNum(Add((GetC(WG_1547, "rest", ref _ic[907]) is var _t1573 && Truthy(_t1573) ? _t1573 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1547, "rest", ref _ic[908]) is var _t1574 && Truthy(_t1574) ? _t1574 : ((V)(0D))))) * H372((av_1550 / 60D))))))) * D2R_11);
lm_1555 = (((av_1550 > 30D) ? ((av_1550 - 30D) * 0.9) : ((av_1550 < 0D) ? (av_1550 * 0.4) : 0D)) * D2R_11);
cw_1556 = FdLibm.Cos(om_1554);
sw_1557 = FdLibm.Sin(om_1554);
cl_1558 = FdLibm.Cos(lm_1555);
sl_1559 = FdLibm.Sin(lm_1555);
{ V _t1575 = GetC(WG_1547, "root", ref _ic[909]);
{ V _t1576 = ListOf(_t1575);
{ V _t1577 = GetIdx(_t1576, 0D);
ro_1560 = _t1577; }
{ V _t1578 = GetIdx(_t1576, 1D);
ry0_1561 = _t1578; }
{ V _t1579 = GetIdx(_t1576, 2D);
rz0_1562 = _t1579; }
} }
xr_1563 = ((50D + (ToNum(sd_1548) * ToNum(ro_1560))) + (ToNum((Truthy(Lf_1549) ? GetC(P_900, "hLx", ref _ic[910]) : ((V)((-ToNum(GetC(P_900, "hRx", ref _ic[911]))))))) * 0.3));
rot_1564 = FnTup((V _arrowThis1589, int _argc1580, V x0_1586, V y0_1587, V z0_1588, V _a1585, V[] _rest1581) => {
double x1_1590 = 0;
double z1_1591 = 0;
x1_1590 = ((ToNum(x0_1586) * cw_1556) - ((ToNum(sd_1548) * ToNum(z0_1588)) * sw_1557));
z1_1591 = (((ToNum(sd_1548) * ToNum(x0_1586)) * sw_1557) + (ToNum(z0_1588) * cw_1556));
return new Tup(((V)(((x1_1590 * cl_1558) + ((ToNum(sd_1548) * ToNum(y0_1587)) * sl_1559)))), ((V)(((((-ToNum(sd_1548)) * x1_1590) * sl_1559) + (ToNum(y0_1587) * cl_1558)))), ((V)(z1_1591)));
return default;
}, 3, "", true);
W3_1565 = FnTup((V _arrowThis1601, int _argc1592, V A_1598, V B_1599, V bu_1600, V _a1597, V[] _rest1593) => {
V x_1602 = default;
V y_1603 = default;
V z_1604 = default;
{ Tup _t1605 = CallT(rot_1564, V.Undef, ((V)((ToNum(sd_1548) * ((ToNum(B_1599) * so_1553) + (ToNum(bu_1600) * co_1552))))), ((V)(((ToNum(B_1599) * co_1552) - (ToNum(bu_1600) * so_1553)))), ((V)((-ToNum(A_1598))))).Listed();
x_1602 = _t1605.Get(0);
y_1603 = _t1605.Get(1);
z_1604 = _t1605.Get(2);
}
return new Tup(Add(((V)(xr_1563)), x_1602), Add(ry0_1561, y_1603), Add(rz0_1562, z_1604));
return default;
}, 3, "", true);
P3_1566 = FnTup((V _arrowThis1614, int _argc1606, V A_1612, V B_1613, V _a1610, V _a1611, V[] _rest1607) => {
V x_1615 = default;
V y_1616 = default;
V z_1617 = default;
{ Tup _t1618 = CallT(W3_1565, V.Undef, A_1612, B_1613, ((V)((ToNum((GetC(WG_1547, "bulge", ref _ic[912]) is var _t1619 && Truthy(_t1619) ? _t1619 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1612) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1613) - 3D) / 7D), 2D))))))).Listed();
x_1615 = _t1618.Get(0);
y_1616 = _t1618.Get(1);
z_1617 = _t1618.Get(2);
}
return CallT(glob_939, V.Undef, ((V)(((50D + ((ToNum(x_1615) - 50D) * cya_919)) + (ToNum(z_1617) * sya_920)))), y_1616);
return default;
}, 2, "", true);
Nv_1567 = CallT(rot_1564, V.Undef, ((V)((ToNum(sd_1548) * co_1552))), ((V)((-so_1553))), ((V)(0D)));
nd_1568 = (((-ToNum(Nv_1567.Get(0))) * sya_920) + (ToNum(Nv_1567.Get(2)) * cya_919));
C_1569 = CallT(W3_1565, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1570 = (((-(ToNum(C_1569.Get(0)) - 50D)) * sya_920) + (ToNum(C_1569.Get(2)) * cya_919));
bz0_1571 = (Truthy(GetC(D_902, "body3", ref _ic[915])) ? GetIdx(GetC(GetC(D_902, "body3", ref _ic[913]), "c", ref _ic[914]), 2D) : ((V)(0D)));
Call(set_961, V.Undef, GetK(GetC(E_904, "arms", ref _ic[916]), i_1545), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "wing", ref _ic[917]), P3_1566));
if (Truthy(GetC(E_904, "wingF", ref _ic[918]))) {
Call(set_961, V.Undef, GetK(GetC(E_904, "wingF", ref _ic[919]), i_1545), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "wingF", ref _ic[920]), P3_1566));
Call(set_961, V.Undef, GetK(GetC(E_904, "wingF", ref _ic[921]), i_1545), ((V)("opacity")), ((V)(H378((0.8 * H372(((System.Math.Abs(nd_1568) * 3D) - 0.3)))))));
}
Call(set_961, V.Undef, GetK(GetC(E_904, "armT", ref _ic[922]), i_1545), ((V)("opacity")), ((V)(0D)));
SetK(keys_967, ((V)((Truthy(i_1545) ? "armR" : "armL"))), ((V)((dC_1570 - (ToNum(bz0_1571) * cya_919)))));
SetK(GetC(I_899, "W", ref _ic[923]), ((V)((Truthy(Lf_1549) ? "pawL" : "pawR"))), Call(P3_1566, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_903, "arms", ref _ic[974]), "forEach", ref _ic[975], Fn((V _arrowThis1628, int _argc1620, V a_1626, V i_1627, V _a1624, V _a1625, V[] _rest1621) => {
V Lf_1629 = default;
V av_1630 = default;
double @base_1631 = 0;
double wr_1632 = 0;
double ang_1633 = 0;
double c_1634 = 0;
double s_1635 = 0;
V px_1636 = default;
V py_1637 = default;
double vx_1638 = 0;
double vy_1639 = 0;
V mhx_1640 = default;
V mhy_1641 = default;
V hy_1642 = default;
V hz_1643 = default;
V cx_1644 = default;
V cy_1645 = default;
V z_1646 = default;
double sx_1647 = 0;
V sy0_1648 = default;
double ddx_1649 = 0;
double ddy_1650 = 0;
double len_1651 = 0;
double r0_1652 = 0;
double c0_1653 = 0;
double s0_1654 = 0;
V ax_1655 = default;
double PX_1656 = 0;
Tup Sw_1657 = default;
V Pw_1658 = default;
double mx_1659 = 0;
double my_1660 = 0;
double tx_1661 = 0;
double ty_1662 = 0;
V tl_1663 = default;
double nx_1664 = 0;
double ny_1665 = 0;
double bu_1666 = 0;
Lf_1629 = (LtN(GetC(a_1626, "side", ref _ic[926]), 0D) ? V.True : V.False);
av_1630 = (Truthy(Lf_1629) ? GetC(P_900, "armL", ref _ic[927]) : GetC(P_900, "armR", ref _ic[928]));
@base_1631 = (Truthy(Lf_1629) ? 20D : (-20D));
wr_1632 = H372((System.Math.Abs(ToNum(av_1630)) / 45D));
ang_1633 = (ToNum(Add((Truthy(Lf_1629) ? GetC(P_900, "armL", ref _ic[929]) : ((V)((-ToNum(GetC(P_900, "armR", ref _ic[930])))))), ((V)(((@base_1631 - ToNum(GetIdx(GetC(a_1626, "e", ref _ic[931]), 4D))) * wr_1632))))) * D2R_11);
c_1634 = FdLibm.Cos(ang_1633);
s_1635 = FdLibm.Sin(ang_1633);
{ V _t1667 = GetC(a_1626, "pivot", ref _ic[932]);
{ V _t1668 = ListOf(_t1667);
{ V _t1669 = GetIdx(_t1668, 0D);
px_1636 = _t1669; }
{ V _t1670 = GetIdx(_t1668, 1D);
py_1637 = _t1670; }
} }
vx_1638 = (ToNum(GetIdx(GetC(a_1626, "e", ref _ic[933]), 0D)) - ToNum(px_1636));
vy_1639 = (ToNum(GetIdx(GetC(a_1626, "e", ref _ic[934]), 1D)) - ToNum(py_1637));
{ Tup _t1671 = (Truthy(GetC(I_899, "mapHand", ref _ic[935])) ? Tup.Of(InvokeC(I_899, "mapHand", ref _ic[940], (Truthy(Lf_1629) ? GetC(P_900, "hLx", ref _ic[936]) : ((V)((-ToNum(GetC(P_900, "hRx", ref _ic[937])))))), (Truthy(Lf_1629) ? GetC(P_900, "hLy", ref _ic[938]) : GetC(P_900, "hRy", ref _ic[939])))) : new Tup(((V)((ToNum((Truthy(Lf_1629) ? GetC(P_900, "hLx", ref _ic[941]) : ((V)((-ToNum(GetC(P_900, "hRx", ref _ic[942]))))))) * ToNum((GetC(I_899, "hkx", ref _ic[943]) is var _t1672 && Truthy(_t1672) ? _t1672 : ((V)(1D))))))), (Truthy(Lf_1629) ? GetC(P_900, "hLy", ref _ic[944]) : GetC(P_900, "hRy", ref _ic[945])))).Listed();
mhx_1640 = _t1671.Get(0);
mhy_1641 = _t1671.Get(1);
}
hy_1642 = mhy_1641;
hz_1643 = (Truthy(Lf_1629) ? GetC(P_900, "hLz", ref _ic[946]) : GetC(P_900, "hRz", ref _ic[947]));
cx_1644 = Add(Add(Add(((V)((ToNum(Add(px_1636, ((V)((vx_1638 * c_1634))))) - (vy_1639 * s_1635)))), (Truthy(Lf_1629) ? mhx_1640 : ((V)((-ToNum(mhx_1640)))))), ((V)((ToNum((GetC(I_899, "ed", ref _ic[948]) is var _t1673 && Truthy(_t1673) ? _t1673 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_899, "mapHand", ref _ic[950])) ? ((ToNum(GetC(a_1626, "side", ref _ic[949])) * 7D) * wr_1632) : 0D))));
cy_1645 = Add(Add(Add(py_1637, ((V)((vx_1638 * s_1635)))), ((V)((vy_1639 * c_1634)))), hy_1642);
z_1646 = Add(Add((!GetC(D_902, "armZ", ref _ic[952]).IsNullish ? GetC(D_902, "armZ", ref _ic[951]) : ((V)(9D))), hz_1643), ((V)((Max(0D, (-ToNum(hy_1642))) * 0.25))));
sx_1647 = (ToNum(px_1636) - (ToNum(GetC(a_1626, "side", ref _ic[953])) * 1.2));
sy0_1648 = Add(py_1637, ((V)(1.5)));
ddx_1649 = (ToNum(cx_1644) - sx_1647);
ddy_1650 = (ToNum(cy_1645) - ToNum(sy0_1648));
len_1651 = Hypot(ddx_1649, ddy_1650);
r0_1652 = ((ToNum(GetIdx(GetC(a_1626, "e", ref _ic[954]), 4D)) * D2R_11) + ang_1633);
if ((len_1651 > 9D)) {
double want_1674 = 0;
double df_1675 = 0;
want_1674 = (FdLibm.Atan2(ddy_1650, ddx_1649) - (System.Math.PI / 2D));
df_1675 = (want_1674 - r0_1652);
df_1675 = ((((df_1675 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1652 = (r0_1652 + (df_1675 * H372(((len_1651 - 9D) / 8D))));
}
c0_1653 = FdLibm.Cos(r0_1652);
s0_1654 = FdLibm.Sin(r0_1652);
ax_1655 = InvokeC(Arr(Arr(((V)((ToNum(GetIdx(GetC(a_1626, "e", ref _ic[955]), 2D)) * c0_1653))), ((V)((ToNum(GetIdx(GetC(a_1626, "e", ref _ic[956]), 2D)) * s0_1654))), ((V)(0D))), Arr(((V)(((-ToNum(GetIdx(GetC(a_1626, "e", ref _ic[957]), 3D))) * s0_1654))), ((V)((ToNum(GetIdx(GetC(a_1626, "e", ref _ic[958]), 3D)) * c0_1653))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_902, "armD", ref _ic[959]) is var _t1690 && Truthy(_t1690) ? _t1690 : ((V)(6.5))))), "map", ref _ic[960], FnTup((V _arrowThis1689, int _argc1676, V _a1678, V _a1679, V _a1680, V _a1681, V[] _rest1677) => {
V x_1684 = default;
V y_1686 = default;
V zz_1688 = default;
{ V _t1682 = ListOf(_a1678);
{ V _t1683 = GetIdx(_t1682, 0D);
x_1684 = _t1683; }
{ V _t1685 = GetIdx(_t1682, 1D);
y_1686 = _t1685; }
{ V _t1687 = GetIdx(_t1682, 2D);
zz_1688 = _t1687; }
}
return new Tup(((V)(((ToNum(x_1684) * cya_919) + (ToNum(zz_1688) * sya_920)))), y_1686);
}, 1, "", true));
PX_1656 = ((50D + ((ToNum(cx_1644) - 50D) * cya_919)) + (ToNum(z_1646) * sya_920));
Call(set_961, V.Undef, GetK(GetC(E_904, "arms", ref _ic[961]), i_1627), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(PX_1656)), cy_1645, ax_1655), glob_939));
SetK(keys_967, ((V)((Truthy(i_1627) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1644) - 50D)) * sya_920) + (ToNum(z_1646) * cya_919)))));
if (!GetC(D_902, "armCut", ref _ic[962]).IsNullish) {
double rf_1691 = 0;
V ab_1692 = default;
rf_1691 = (((-(ToNum(GetIdx(GetC(a_1626, "e", ref _ic[963]), 0D)) - 50D)) * sya_920) + (ToNum((!GetC(D_902, "armZ", ref _ic[965]).IsNullish ? GetC(D_902, "armZ", ref _ic[964]) : ((V)(9D)))) * cya_919));
ab_1692 = (GetC(I_899, "aBk", ref _ic[966]) is var _t1693 && Truthy(_t1693) ? _t1693 : Set(I_899, "aBk", Arr(((V)(0D)), ((V)(0D)))));
if (Truthy(GetK(ab_1692, i_1627))) {
if (Gt(((V)(rf_1691)), Add(GetC(D_902, "armCut", ref _ic[967]), ((V)(0.6))))) {
SetK(ab_1692, i_1627, ((V)(0D)));
}
} else {
if ((rf_1691 < (ToNum(GetC(D_902, "armCut", ref _ic[968])) - 0.6))) {
SetK(ab_1692, i_1627, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1692, i_1627))) {
SetK(keys_967, ((V)((Truthy(i_1627) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_967, ((V)((Truthy(i_1627) ? "armR" : "armL"))))), 0.3))));
}
}
Sw_1657 = CallT(glob_939, V.Undef, ((V)(((50D + ((sx_1647 - 50D) * cya_919)) + (4D * sya_920)))), sy0_1648);
Pw_1658 = Call(glob_939, V.Undef, ((V)(PX_1656)), cy_1645);
mx_1659 = (ToNum(Add(Sw_1657.Get(0), GetIdx(Pw_1658, 0D))) / 2D);
my_1660 = (ToNum(Add(Sw_1657.Get(1), GetIdx(Pw_1658, 1D))) / 2D);
tx_1661 = (ToNum(GetIdx(Pw_1658, 0D)) - ToNum(Sw_1657.Get(0)));
ty_1662 = (ToNum(GetIdx(Pw_1658, 1D)) - ToNum(Sw_1657.Get(1)));
tl_1663 = (((V)(Hypot(tx_1661, ty_1662))) is var _t1694 && Truthy(_t1694) ? _t1694 : ((V)(1D)));
nx_1664 = ((-ty_1662) / ToNum(tl_1663));
ny_1665 = (tx_1661 / ToNum(tl_1663));
if (((nx_1664 * ToNum(GetC(a_1626, "side", ref _ic[969]))) < 0D)) {
nx_1664 = (-nx_1664);
ny_1665 = (-ny_1665);
}
bu_1666 = (Max(0D, (ToNum(tl_1663) - 10D)) * 0.18);
Call(set_961, V.Undef, GetK(GetC(E_904, "armT", ref _ic[970]), i_1627), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H378(ToNum(Sw_1657.Get(0)))).S(" ").N(H378(ToNum(Sw_1657.Get(1)))).S(" Q").N(H378((mx_1659 + (nx_1664 * bu_1666)))).S(" ").N(H378((my_1660 + (ny_1665 * bu_1666)))).S(" ").N(H378(ToNum(GetIdx(Pw_1658, 0D)))).S(" ").N(H378(ToNum(GetIdx(Pw_1658, 1D)))).End())));
Call(set_961, V.Undef, GetK(GetC(E_904, "armT", ref _ic[971]), i_1627), ((V)("stroke-width")), ((V)(H378((9.5 * System.Math.Sqrt(((1D + (sq_933 * 0.4)) * sy_934)))))));
Call(set_961, V.Undef, GetK(GetC(E_904, "armT", ref _ic[972]), i_1627), ((V)("opacity")), ((V)(H378(H372(((len_1651 - 7.5) / 5D))))));
SetK(GetC(I_899, "W", ref _ic[973]), ((V)((Truthy(Lf_1629) ? "pawL" : "pawR"))), Pw_1658);
return default;
}, 2, "", true));
}
{
V b_1695 = default;
double wa_1696 = 0;
double cu_1697 = 0;
double dnk_1698 = 0;
V T3_1699 = default;
V sp3_1700 = default;
double tw_1701 = 0;
b_1695 = GetIdx(GetC(R_903, "tail", ref _ic[976]), 0D);
wa_1696 = (ToNum(GetC(P_900, "wag", ref _ic[977])) * D2R_11);
cu_1697 = ((ToNum(GetC(P_900, "curl", ref _ic[978])) * 40D) * D2R_11);
dnk_1698 = ((SEqS(GetC(I_899, "key", ref _ic[980]), "mittens") || SEqS(GetC(I_899, "key", ref _ic[981]), "duchess")) ? (H374((ToNum((GetC(P_900, "wd", ref _ic[979]) is var _t1702 && Truthy(_t1702) ? _t1702 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1699 = (!(!(Truthy(GetC(D_902, "tail3", ref _ic[982])))) ? V.True : V.False);
sp3_1700 = InvokeC(GetC(R_903, "tail", ref _ic[984]), "map", ref _ic[985], FnTup((V _arrowThis1718, int _argc1703, V _a1705, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
double th_1719 = 0;
double c_1720 = 0;
double sn_1721 = 0;
double vx_1722 = 0;
double vy_1723 = 0;
double X_1724 = 0;
V Y_1725 = default;
V Z_1726 = default;
V x_1711 = default;
V y_1713 = default;
V s_1715 = default;
V z_1717 = default;
{ V _t1709 = ListOf(_a1705);
{ V _t1710 = GetIdx(_t1709, 0D);
x_1711 = _t1710; }
{ V _t1712 = GetIdx(_t1709, 1D);
y_1713 = _t1712; }
{ V _t1714 = GetIdx(_t1709, 2D);
s_1715 = _t1714; }
{ V _t1716 = GetIdx(_t1709, 3D);
z_1717 = _t1716; }
}
th_1719 = ((((Truthy(T3_1699) ? (wa_1696 * 0.3) : wa_1696) * Pow(ToNum(s_1715), 1.2)) - (cu_1697 * Pow(ToNum(s_1715), 1.6))) + (dnk_1698 * Pow(ToNum(s_1715), 1.1)));
c_1720 = FdLibm.Cos(th_1719);
sn_1721 = FdLibm.Sin(th_1719);
vx_1722 = (ToNum(x_1711) - ToNum(GetIdx(b_1695, 0D)));
vy_1723 = (ToNum(y_1713) - ToNum(GetIdx(b_1695, 1D)));
X_1724 = (ToNum(Add(GetIdx(b_1695, 0D), ((V)((vx_1722 * c_1720))))) - (vy_1723 * sn_1721));
Y_1725 = Add(Add(GetIdx(b_1695, 1D), ((V)((vx_1722 * sn_1721)))), ((V)((vy_1723 * c_1720))));
Z_1726 = z_1717;
if (Truthy(T3_1699)) {
double ty_1727 = 0;
double cw_1728 = 0;
double sw_1729 = 0;
double ux_1730 = 0;
double uz_1731 = 0;
ty_1727 = ((wa_1696 * ToNum((GetC(D_902, "tailWag", ref _ic[983]) is var _t1732 && Truthy(_t1732) ? _t1732 : ((V)(1.3))))) * Pow(ToNum(s_1715), 1.1));
cw_1728 = FdLibm.Cos(ty_1727);
sw_1729 = FdLibm.Sin(ty_1727);
ux_1730 = (X_1724 - ToNum(GetIdx(b_1695, 0D)));
uz_1731 = (ToNum(Z_1726) - ToNum(GetIdx(b_1695, 3D)));
X_1724 = (ToNum(Add(GetIdx(b_1695, 0D), ((V)((ux_1730 * cw_1728))))) - (uz_1731 * sw_1729));
Z_1726 = Add(Add(GetIdx(b_1695, 3D), ((V)((ux_1730 * sw_1729)))), ((V)((uz_1731 * cw_1728))));
}
return CallT(byw_959, V.Undef, ((V)(X_1724)), Y_1725, Z_1726);
return default;
}, 1, "", true));
tw_1701 = (ToNum((GetC(D_902, "tailK", ref _ic[986]) is var _t1733 && Truthy(_t1733) ? _t1733 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_933 * 0.5)) * sy_934)));
Call(set_961, V.Undef, GetC(E_904, "tail", ref _ic[987]), ((V)("d")), Call(smoothD_26, V.Undef, sp3_1700));
Call(set_961, V.Undef, GetC(E_904, "tail", ref _ic[988]), ((V)("stroke-width")), ((V)(H378(((tw_1701 * ToNum((GetC(D_902, "tailW", ref _ic[989]) is var _t1734 && Truthy(_t1734) ? _t1734 : ((V)(7D))))) / 7D)))));
Call(set_961, V.Undef, GetC(E_904, "tailH", ref _ic[990]), ((V)("d")), Call(smoothD_26, V.Undef, InvokeC(InvokeC(sp3_1700, "slice", ref _ic[991], ((V)(0D)), ((V)((-1D)))), "map", ref _ic[992], FnTup((V _arrowThis1742, int _argc1735, V p_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
return new Tup(((V)((ToNum(GetIdx(p_1741, 0D)) - (tw_1701 * 0.16)))), ((V)((ToNum(GetIdx(p_1741, 1D)) - (tw_1701 * 0.18)))));
}, 1, "", true))));
Call(set_961, V.Undef, GetC(E_904, "tailH", ref _ic[993]), ((V)("stroke-width")), ((V)(H378((((tw_1701 * ToNum((GetC(D_902, "tailW", ref _ic[994]) is var _t1743 && Truthy(_t1743) ? _t1743 : ((V)(7D))))) / 7D) * ToNum((GetC(D_902, "tailHLW", ref _ic[995]) is var _t1744 && Truthy(_t1744) ? _t1744 : ((V)(0.3)))))))));
if (Truthy(GetC(E_904, "tailF", ref _ic[996]))) {
V wb_1745 = default;
V wt_1746 = default;
V n_1747 = default;
V hwAt_1748 = default;
V NR_1749 = default;
double dn_1750 = 0;
V L_1751 = default;
V Rr_1752 = default;
V tp_1753 = default;
V tq_1754 = default;
double ux_1755 = 0;
double uy_1756 = 0;
V ul_1757 = default;
V hT_1758 = default;
V cap_1759 = default;
V s0_1760 = default;
V s1_1761 = default;
double vx0_1762 = 0;
double vy0_1763 = 0;
V vl0_1764 = default;
V h0_1765 = default;
double nx0_1766 = 0;
double ny0_1767 = 0;
V @base_1768 = default;
V fd_1769 = default;
V mid_1770 = default;
V Rx_1771 = default;
{ V _t1772 = GetC(D_902, "tailTaper", ref _ic[997]);
{ V _t1773 = ListOf(_t1772);
{ V _t1774 = GetIdx(_t1773, 0D);
wb_1745 = _t1774; }
{ V _t1775 = GetIdx(_t1773, 1D);
wt_1746 = _t1775; }
} }
n_1747 = GetC(sp3_1700, "length", ref _ic[998]);
hwAt_1748 = Fn((V _arrowThis1783, int _argc1776, V i_1782, V _a1779, V _a1780, V _a1781, V[] _rest1777) => {
return ((V)(((tw_1701 * ToNum(Add(wb_1745, ((V)(((ToNum(wt_1746) - ToNum(wb_1745)) * Pow((ToNum(i_1782) / (ToNum(n_1747) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H372(((ToNum(i_1782) / (ToNum(n_1747) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1749 = InvokeC(sp3_1700, "map", ref _ic[999], FnTup((V _arrowThis1792, int _argc1784, V p_1790, V i_1791, V _a1788, V _a1789, V[] _rest1785) => {
V a_1793 = default;
V b_1794 = default;
double dx_1795 = 0;
double dy_1796 = 0;
V l_1797 = default;
a_1793 = GetIdx(sp3_1700, Max(0D, (ToNum(i_1791) - 1D)));
b_1794 = GetIdx(sp3_1700, Min((ToNum(n_1747) - 1D), ToNum(Add(i_1791, ((V)(1D))))));
dx_1795 = (ToNum(GetIdx(b_1794, 0D)) - ToNum(GetIdx(a_1793, 0D)));
dy_1796 = (ToNum(GetIdx(b_1794, 1D)) - ToNum(GetIdx(a_1793, 1D)));
l_1797 = (((V)(Hypot(dx_1795, dy_1796))) is var _t1798 && Truthy(_t1798) ? _t1798 : ((V)(1D)));
return new Tup(((V)(((-dy_1796) / ToNum(l_1797)))), ((V)((dx_1795 / ToNum(l_1797)))));
return default;
}, 2, "", true));
dn_1750 = (GeN(InvokeC(NR_1749, "reduce", ref _ic[1000], Fn((V _arrowThis1807, int _argc1799, V q_1805, V v_1806, V _a1803, V _a1804, V[] _rest1800) => {
return Add(q_1805, GetIdx(v_1806, 1D));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1751 = InvokeC(sp3_1700, "map", ref _ic[1001], FnTup((V _arrowThis1816, int _argc1808, V p_1814, V i_1815, V _a1812, V _a1813, V[] _rest1809) => {
return new Tup(((V)((ToNum(GetIdx(p_1814, 0D)) - ((ToNum(GetIdx(GetK(NR_1749, i_1815), 0D)) * ToNum(Call(hwAt_1748, V.Undef, i_1815))) * dn_1750)))), ((V)((ToNum(GetIdx(p_1814, 1D)) - ((ToNum(GetIdx(GetK(NR_1749, i_1815), 1D)) * ToNum(Call(hwAt_1748, V.Undef, i_1815))) * dn_1750)))));
}, 2, "", true));
Rr_1752 = InvokeC(sp3_1700, "map", ref _ic[1002], FnTup((V _arrowThis1825, int _argc1817, V p_1823, V i_1824, V _a1821, V _a1822, V[] _rest1818) => {
return new Tup(Add(GetIdx(p_1823, 0D), ((V)(((ToNum(GetIdx(GetK(NR_1749, i_1824), 0D)) * ToNum(Call(hwAt_1748, V.Undef, i_1824))) * dn_1750)))), Add(GetIdx(p_1823, 1D), ((V)(((ToNum(GetIdx(GetK(NR_1749, i_1824), 1D)) * ToNum(Call(hwAt_1748, V.Undef, i_1824))) * dn_1750)))));
}, 2, "", true));
tp_1753 = GetIdx(sp3_1700, (ToNum(n_1747) - 1D));
tq_1754 = GetIdx(sp3_1700, (ToNum(n_1747) - 2D));
ux_1755 = (ToNum(GetIdx(tp_1753, 0D)) - ToNum(GetIdx(tq_1754, 0D)));
uy_1756 = (ToNum(GetIdx(tp_1753, 1D)) - ToNum(GetIdx(tq_1754, 1D)));
ul_1757 = (((V)(Hypot(ux_1755, uy_1756))) is var _t1826 && Truthy(_t1826) ? _t1826 : ((V)(1D)));
hT_1758 = Call(hwAt_1748, V.Undef, ((V)((ToNum(n_1747) - 1D))));
cap_1759 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _ic[1003], FnTup((V _arrowThis1834, int _argc1827, V f_1833, V _a1830, V _a1831, V _a1832, V[] _rest1828) => {
double t_1835 = 0;
double nx_1836 = 0;
double ny_1837 = 0;
t_1835 = (ToNum(f_1833) * System.Math.PI);
nx_1836 = (ToNum(GetIdx(GetIdx(NR_1749, (ToNum(n_1747) - 1D)), 0D)) * dn_1750);
ny_1837 = (ToNum(GetIdx(GetIdx(NR_1749, (ToNum(n_1747) - 1D)), 1D)) * dn_1750);
return new Tup(Add(GetIdx(tp_1753, 0D), ((V)(((((ux_1755 / ToNum(ul_1757)) * FdLibm.Sin(t_1835)) - (nx_1836 * FdLibm.Cos(t_1835))) * ToNum(hT_1758))))), Add(GetIdx(tp_1753, 1D), ((V)(((((uy_1756 / ToNum(ul_1757)) * FdLibm.Sin(t_1835)) - (ny_1837 * FdLibm.Cos(t_1835))) * ToNum(hT_1758))))));
return default;
}, 1, "", true));
s0_1760 = GetIdx(sp3_1700, 0D);
s1_1761 = GetIdx(sp3_1700, 2D);
vx0_1762 = (ToNum(GetIdx(s1_1761, 0D)) - ToNum(GetIdx(s0_1760, 0D)));
vy0_1763 = (ToNum(GetIdx(s1_1761, 1D)) - ToNum(GetIdx(s0_1760, 1D)));
vl0_1764 = (((V)(Hypot(vx0_1762, vy0_1763))) is var _t1838 && Truthy(_t1838) ? _t1838 : ((V)(1D)));
h0_1765 = Call(hwAt_1748, V.Undef, ((V)(0D)));
nx0_1766 = (ToNum(GetIdx(GetIdx(NR_1749, 0D), 0D)) * dn_1750);
ny0_1767 = (ToNum(GetIdx(GetIdx(NR_1749, 0D), 1D)) * dn_1750);
@base_1768 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _ic[1004], FnTup((V _arrowThis1846, int _argc1839, V f_1845, V _a1842, V _a1843, V _a1844, V[] _rest1840) => {
double t_1847 = 0;
t_1847 = (ToNum(f_1845) * System.Math.PI);
return new Tup(Add(GetIdx(s0_1760, 0D), ((V)((((nx0_1766 * FdLibm.Cos(t_1847)) - (((vx0_1762 / ToNum(vl0_1764)) * FdLibm.Sin(t_1847)) * 0.55)) * ToNum(h0_1765))))), Add(GetIdx(s0_1760, 1D), ((V)((((ny0_1767 * FdLibm.Cos(t_1847)) - (((vy0_1763 / ToNum(vl0_1764)) * FdLibm.Sin(t_1847)) * 0.55)) * ToNum(h0_1765))))));
return default;
}, 1, "", true));
fd_1769 = Call(closedD_29, V.Undef, InvokeC(L_1751, "concat", ref _ic[1007], cap_1759, InvokeC(InvokeC(Rr_1752, "slice", ref _ic[1005]), "reverse", ref _ic[1006]), @base_1768));
Call(set_961, V.Undef, GetC(E_904, "tailF", ref _ic[1008]), ((V)("d")), fd_1769);
Call(set_961, V.Undef, GetC(E_904, "tailSC", ref _ic[1009]), ((V)("d")), fd_1769);
mid_1770 = InvokeC(sp3_1700, "map", ref _ic[1010], FnTup((V _arrowThis1856, int _argc1848, V p_1854, V i_1855, V _a1852, V _a1853, V[] _rest1849) => {
return new Tup(Add(GetIdx(p_1854, 0D), ((V)((((ToNum(GetIdx(GetK(NR_1749, i_1855), 0D)) * ToNum(Call(hwAt_1748, V.Undef, i_1855))) * dn_1750) * 0.25)))), Add(GetIdx(p_1854, 1D), ((V)((((ToNum(GetIdx(GetK(NR_1749, i_1855), 1D)) * ToNum(Call(hwAt_1748, V.Undef, i_1855))) * dn_1750) * 0.25)))));
}, 2, "", true));
Rx_1771 = InvokeC(sp3_1700, "map", ref _ic[1011], FnTup((V _arrowThis1865, int _argc1857, V p_1863, V i_1864, V _a1861, V _a1862, V[] _rest1858) => {
return new Tup(Add(GetIdx(p_1863, 0D), ((V)((((ToNum(GetIdx(GetK(NR_1749, i_1864), 0D)) * ToNum(Call(hwAt_1748, V.Undef, i_1864))) * dn_1750) * 1.5)))), Add(GetIdx(p_1863, 1D), ((V)((((ToNum(GetIdx(GetK(NR_1749, i_1864), 1D)) * ToNum(Call(hwAt_1748, V.Undef, i_1864))) * dn_1750) * 1.5)))));
}, 2, "", true));
Call(set_961, V.Undef, GetC(E_904, "tailS", ref _ic[1012]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC(InvokeC(mid_1770, "slice", ref _ic[1015], ((V)(1D)), ((V)((ToNum(n_1747) - 1D)))), "concat", ref _ic[1016], InvokeC(InvokeC(Rx_1771, "slice", ref _ic[1013], ((V)(1D)), ((V)((ToNum(n_1747) - 1D)))), "reverse", ref _ic[1014]))));
InvokeC(InvokeC(Arr(GetC(E_904, "tail", ref _ic[1019]), GetC(E_904, "tailH", ref _ic[1020])), "concat", ref _ic[1021], GetC(E_904, "tailT", ref _ic[1018])), "forEach", ref _ic[1022], Fn((V _arrowThis1873, int _argc1866, V e_1872, V _a1869, V _a1870, V _a1871, V[] _rest1867) => {
return Set(GetC(e_1872, "style", ref _ic[1017]), "display", ((V)("none")));
}, 1, "", true));
}
if (Truthy(GetC(E_904, "tailT", ref _ic[1023]))) {
V r0_1874 = default;
V r1_1875 = default;
double dx_1876 = 0;
double dy_1877 = 0;
V dl_1878 = default;
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _ic[1027], Fn((V _arrowThis1891, int _argc1879, V _a1881, V i_1885, V _a1883, V _a1884, V[] _rest1880) => {
V k_1888 = default;
V n_1890 = default;
{ V _t1886 = ListOf(_a1881);
{ V _t1887 = GetIdx(_t1886, 0D);
k_1888 = _t1887; }
{ V _t1889 = GetIdx(_t1886, 1D);
n_1890 = _t1889; }
}
Call(set_961, V.Undef, GetK(GetC(E_904, "tailT", ref _ic[1024]), i_1885), ((V)("d")), Call(smoothD_26, V.Undef, InvokeC(sp3_1700, "slice", ref _ic[1025], ((V)(0D)), n_1890)));
Call(set_961, V.Undef, GetK(GetC(E_904, "tailT", ref _ic[1026]), i_1885), ((V)("stroke-width")), ((V)(H378((tw_1701 * ToNum(k_1888))))));
return default;
}, 2, "", true));
r0_1874 = GetIdx(sp3_1700, 0D);
r1_1875 = GetIdx(sp3_1700, 2D);
dx_1876 = (ToNum(GetIdx(r1_1875, 0D)) - ToNum(GetIdx(r0_1874, 0D)));
dy_1877 = (ToNum(GetIdx(r1_1875, 1D)) - ToNum(GetIdx(r0_1874, 1D)));
dl_1878 = (((V)(Hypot(dx_1876, dy_1877))) is var _t1892 && Truthy(_t1892) ? _t1892 : ((V)(1D)));
Call(set_961, V.Undef, GetC(E_904, "tailB", ref _ic[1028]), ((V)("cx")), ((V)(H378(ToNum(Add(GetIdx(r0_1874, 0D), ((V)((((dx_1876 / ToNum(dl_1878)) * tw_1701) * 0.3)))))))));
Call(set_961, V.Undef, GetC(E_904, "tailB", ref _ic[1029]), ((V)("cy")), ((V)(H378(ToNum(Add(GetIdx(r0_1874, 1D), ((V)((((dy_1877 / ToNum(dl_1878)) * tw_1701) * 0.3)))))))));
Call(set_961, V.Undef, GetC(E_904, "tailB", ref _ic[1030]), ((V)("rx")), ((V)(H378((tw_1701 * 1.12)))));
Call(set_961, V.Undef, GetC(E_904, "tailB", ref _ic[1031]), ((V)("ry")), ((V)(H378((tw_1701 * 0.95)))));
Call(set_961, V.Undef, GetC(E_904, "tailB", ref _ic[1032]), ((V)("opacity")), ((V)(H378(H372((((-0.15) - cyb_922) / 0.5))))));
}
if (Truthy(GetC(D_902, "tail", ref _ic[1033]))) {
Set(keys_967, "tail", (Truthy(T3_1699) ? Call(bywZ_960, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_960, V.Undef, ((V)(66D)), ((V)((-12D))))));
}
Set(keys_967, "collar", ((V)(1.5)));
if (Truthy(GetC(D_902, "mane", ref _ic[1034]))) {
Set(keys_967, "mane", ((V)((-30D))));
Set(keys_967, "maneF", ((V)(1.3)));
if (Truthy(GetC(E_904, "coat", ref _ic[1035]))) {
Set(keys_967, "coatB", ((V)(0.6)));
}
}
if (Truthy(GetC(D_902, "pup", ref _ic[1036]))) {
Set(keys_967, "pup", ((V)(12D)));
}
Set(GetC(I_899, "W", ref _ic[1038]), "tail", GetIdx(sp3_1700, (ToNum(GetC(sp3_1700, "length", ref _ic[1037])) - 1D)));
}
MZ_968 = (GetC(D_902, "muzzle", ref _ic[1039]) is var _t1893 && Truthy(_t1893) ? _t1893 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_961, V.Undef, GetC(E_904, "muzzle", ref _ic[1040]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "muzzle", ref _ic[1041]), face_949));
Call(set_961, V.Undef, GetC(E_904, "muzzle", ref _ic[1042]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, GetIdx(MZ_968, 0D), GetIdx(MZ_968, 1D)))))));
if (Truthy(GetC(E_904, "tufts", ref _ic[1043]))) {
InvokeC(GetC(D_902, "tufts", ref _ic[1066]), "forEach", ref _ic[1067], Fn((V _arrowThis1902, int _argc1894, V T_1900, V i_1901, V _a1898, V _a1899, V[] _rest1895) => {
V cx_1903 = default;
V cy_1904 = default;
double dx_1905 = 0;
double dy_1906 = 0;
double q_1907 = 0;
double z0_1908 = 0;
double th0_1909 = 0;
double thN_1910 = 0;
double th_1911 = 0;
double fxs_1912 = 0;
double lf_1913 = 0;
Tup C0_1914 = default;
double hr2_1915 = 0;
double c2_1916 = 0;
double s2_1917 = 0;
double ct_1918 = 0;
V el_1919 = default;
V eb_1920 = default;
V TM_1921 = default;
V td_1922 = default;
Tup Hc_1923 = default;
double dC_1924 = 0;
V tr_1925 = default;
double f_1926 = 0;
double rho_1927 = 0;
double Rg_1928 = 0;
double ky_1929 = 0;
double o1_1930 = 0;
{ V _t1931 = GetC(T_1900, "c", ref _ic[1044]);
{ V _t1932 = ListOf(_t1931);
{ V _t1933 = GetIdx(_t1932, 0D);
cx_1903 = _t1933; }
{ V _t1934 = GetIdx(_t1932, 1D);
cy_1904 = _t1934; }
} }
dx_1905 = (ToNum(cx_1903) - ToNum(HX_907));
dy_1906 = (ToNum(cy_1904) - ToNum(HY_908));
q_1907 = ((1D - ((dx_1905 / ToNum(SR_910)) * (dx_1905 / ToNum(SR_910)))) - ((dy_1906 / ToNum(SRY_912)) * (dy_1906 / ToNum(SRY_912))));
z0_1908 = (ToNum(SR_910) * System.Math.Sqrt(Max(0.02, q_1907)));
th0_1909 = FdLibm.Atan2(dx_1905, z0_1908);
thN_1910 = (th0_1909 * 0.55);
th_1911 = (th0_1909 + yh_917);
fxs_1912 = ((0.64 + (0.36 * H374(FdLibm.Cos((thN_1910 + yh_917)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_1910))));
lf_1913 = (1D + (ToNum((GetC(T_1900, "lift", ref _ic[1045]) is var _t1935 && Truthy(_t1935) ? _t1935 : ((V)(0D)))) / ToNum(SR_910)));
C0_1914 = ((lf_1913 > 1D) ? CallT(sph_947, V.Undef, Add(HX_907, ((V)((dx_1905 * lf_1913)))), Add(HY_908, ((V)((dy_1906 * lf_1913)))), ((V)((z0_1908 * lf_1913)))) : CallT(sph_947, V.Undef, cx_1903, cy_1904));
hr2_1915 = ((ToNum(GetC(P_900, "htilt", ref _ic[1046])) * D2R_11) * 0.6);
c2_1916 = FdLibm.Cos(hr2_1915);
s2_1917 = FdLibm.Sin(hr2_1915);
ct_1918 = FdLibm.Cos(th_1911);
el_1919 = GetK(GetC(E_904, "tufts", ref _ic[1047]), i_1901);
eb_1920 = GetK(GetC(E_904, "tuftsB", ref _ic[1048]), i_1901);
TM_1921 = FnTup((V _arrowThis1944, int _argc1936, V x_1942, V y_1943, V _a1940, V _a1941, V[] _rest1937) => {
double lx_1945 = 0;
double ly_1946 = 0;
lx_1945 = ((ToNum(x_1942) - ToNum(cx_1903)) * fxs_1912);
ly_1946 = (ToNum(y_1943) - ToNum(cy_1904));
return new Tup(((V)((ToNum(Add(C0_1914.Get(0), ((V)((lx_1945 * c2_1916))))) - (ly_1946 * s2_1917)))), Add(Add(C0_1914.Get(1), ((V)((lx_1945 * s2_1917)))), ((V)((ly_1946 * c2_1916)))));
return default;
}, 2, "", true);
td_1922 = Call(toD_25, V.Undef, GetK(GetC(R_903, "tufts", ref _ic[1049]), i_1901), TM_1921);
Call(set_961, V.Undef, el_1919, ((V)("d")), td_1922);
Call(set_961, V.Undef, eb_1920, ((V)("d")), td_1922);
SetK((GetC(I_899, "tuftMap", ref _ic[1050]) is var _t1947 && Truthy(_t1947) ? _t1947 : Set(I_899, "tuftMap", Arr())), i_1901, TM_1921);
if (Truthy((GetC(E_904, "tuftsW", ref _ic[1051]) is var _t1948 && !Truthy(_t1948) ? _t1948 : GetK(GetC(E_904, "tuftsW", ref _ic[1052]), i_1901)))) {
V Wt_1949 = default;
Wt_1949 = GetC(T_1900, "white", ref _ic[1053]);
Call(set_961, V.Undef, GetK(GetC(E_904, "tuftsW", ref _ic[1054]), i_1901), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_1903, GetIdx(Wt_1949, 0D)), Add(cy_1904, GetIdx(Wt_1949, 1D)), GetIdx(Wt_1949, 2D), GetIdx(Wt_1949, 2D), ((V)(0D)), ((V)(10D))), TM_1921));
}
Hc_1923 = CallT(headT_945, V.Undef, HX_907, HY_908);
dC_1924 = Hypot((ToNum(C0_1914.Get(0)) - ToNum(Hc_1923.Get(0))), (ToNum(C0_1914.Get(1)) - ToNum(Hc_1923.Get(1))));
tr_1925 = (GetC(T_1900, "r", ref _ic[1055]) is var _t1950 && Truthy(_t1950) ? _t1950 : ((V)(9.5)));
f_1926 = H372(((0.26 - ct_1918) / 0.52));
rho_1927 = ((dC_1924 - ToNum(tr_1925)) + ((f_1926 * 2D) * ToNum(tr_1925)));
Rg_1928 = 60D;
ky_1929 = (ToNum(SRY_912) / ToNum(SR_910));
Call(set_961, V.Undef, GetC(el_1919, "_g", ref _ic[1056]), ((V)("cx")), ((V)(H378(ToNum(Hc_1923.Get(0))))));
Call(set_961, V.Undef, GetC(el_1919, "_g", ref _ic[1057]), ((V)("cy")), ((V)(H378(ToNum(Hc_1923.Get(1))))));
Call(set_961, V.Undef, GetC(el_1919, "_g", ref _ic[1058]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H378(ToNum(Hc_1923.Get(0)))).S(" ").N(H378(ToNum(Hc_1923.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_1929)), "toFixed", ref _ic[1059], ((V)(4D)))).S(") translate(").N(H378((-ToNum(Hc_1923.Get(0))))).S(" ").N(H378((-ToNum(Hc_1923.Get(1))))).S(")").End())));
o1_1930 = ((f_1926 > 0.001) ? H374((rho_1927 / Rg_1928), 0D, 1D) : 0D);
InvokeC(GetIdx(GetC(el_1919, "_s", ref _ic[1061]), 0D), "setAttribute", ref _ic[1062], ((V)("offset")), InvokeC(((V)(o1_1930)), "toFixed", ref _ic[1060], ((V)(4D))));
InvokeC(GetIdx(GetC(el_1919, "_s", ref _ic[1064]), 1D), "setAttribute", ref _ic[1065], ((V)("offset")), InvokeC(((V)(((f_1926 > 0.001) ? H374(((rho_1927 + 1.8) / Rg_1928), 0D, 1D) : 0D))), "toFixed", ref _ic[1063], ((V)(4D))));
Call(set_961, V.Undef, el_1919, ((V)("opacity")), ((V)(1D)));
Call(set_961, V.Undef, eb_1920, ((V)("opacity")), ((V)(H378(H372(((ct_1918 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_904, "fx", ref _ic[1082]) is var _t1966 && Truthy(_t1966) ? _t1966 : Arr()), "forEach", ref _ic[1083], Fn((V _arrowThis1959, int _argc1951, V el_1957, V i_1958, V _a1955, V _a1956, V[] _rest1952) => {
V fe_1960 = default;
V big_1961 = default;
fe_1960 = GetK(GetC(D_902, "faceExtra", ref _ic[1068]), i_1958);
big_1961 = (GetC(R_903, "fxBig", ref _ic[1069]) is var _t1962 && !Truthy(_t1962) ? _t1962 : GetK(GetC(R_903, "fxBig", ref _ic[1070]), i_1958));
Call(set_961, V.Undef, el_1957, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_903, "fx", ref _ic[1071]), i_1958), (Truthy(GetC(fe_1960, "gloss", ref _ic[1074])) ? headT_945 : (Truthy(GetC(fe_1960, "hug", ref _ic[1073])) ? hugF_958 : (Truthy((big_1961 is var _t1963 && !Truthy(_t1963) ? _t1963 : (!(Truthy(GetC(fe_1960, "sph", ref _ic[1072]))) ? V.True : V.False))) ? wrapF_951 : face_949)))));
Call(set_961, V.Undef, el_1957, ((V)("opacity")), ((V)(H378((ToNum((GetC(fe_1960, "op", ref _ic[1075]) is var _t1964 && Truthy(_t1964) ? _t1964 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_1960, "gloss", ref _ic[1081])) ? ((V)(1D)) : (Truthy(GetC(fe_1960, "hug", ref _ic[1080])) ? Call(zc_953, V.Undef, HX_907, GetIdx(GetK(GetC(R_903, "fxC", ref _ic[1076]), i_1958), 1D)) : (Truthy((big_1961 is var _t1965 && !Truthy(_t1965) ? _t1965 : (!(Truthy(GetC(fe_1960, "sph", ref _ic[1079]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_953, V.Undef, GetIdx(GetK(GetC(R_903, "fxC", ref _ic[1077]), i_1958), 0D), GetIdx(GetK(GetC(R_903, "fxC", ref _ic[1078]), i_1958), 1D)))))))))));
return default;
}, 2, "", true));
Call(set_961, V.Undef, GetC(E_904, "stripes", ref _ic[1084]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "stripes", ref _ic[1085]), face_949));
Call(set_961, V.Undef, GetC(E_904, "stripes", ref _ic[1086]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_961, V.Undef, GetC(E_904, "back", ref _ic[1087]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "back", ref _ic[1088]), FnTup((V _arrowThis1975, int _argc1967, V x_1973, V y_1974, V _a1971, V _a1972, V[] _rest1968) => {
return CallT(sph_947, V.Undef, x_1973, y_1974, ((V)("b")));
}, 2, "", true)));
Call(set_961, V.Undef, GetC(E_904, "back", ref _ic[1089]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, (Truthy(GetC(D_902, "backAt", ref _ic[1091])) ? GetIdx(GetC(D_902, "backAt", ref _ic[1090]), 0D) : ((V)(50D))), (Truthy(GetC(D_902, "backAt", ref _ic[1093])) ? GetIdx(GetC(D_902, "backAt", ref _ic[1092]), 1D) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_904, "snout", ref _ic[1094]))) {
V S0_1976 = default;
V la_1977 = default;
V lb_1978 = default;
V lc_1979 = default;
double dx_1980 = 0;
double dy_1981 = 0;
double q_1982 = 0;
V z0_1983 = default;
V pv_1984 = default;
V dep_1985 = default;
Tup C_1986 = default;
V ux_1987 = default;
V A_1988 = default;
double sv_1989 = 0;
double svv_1990 = 0;
V N0_1991 = default;
V nz_1992 = default;
double ny_1993 = 0;
Tup NC_1994 = default;
V na_1995 = default;
V nb_1996 = default;
V nc_1997 = default;
Tup HC_1998 = default;
S0_1976 = GetC(D_902, "snout", ref _ic[1095]);
{ V _t1999 = GetC(S0_1976, "r", ref _ic[1096]);
{ V _t2000 = ListOf(_t1999);
{ V _t2001 = GetIdx(_t2000, 0D);
la_1977 = _t2001; }
{ V _t2002 = GetIdx(_t2000, 1D);
lb_1978 = _t2002; }
{ V _t2003 = GetIdx(_t2000, 2D);
lc_1979 = _t2003; }
} }
dx_1980 = (ToNum(GetIdx(GetC(S0_1976, "c", ref _ic[1097]), 0D)) - ToNum(HX_907));
dy_1981 = (ToNum(GetIdx(GetC(S0_1976, "c", ref _ic[1098]), 1D)) - ToNum(HY_908));
q_1982 = ((1D - Pow((dx_1980 / ToNum(SR_910)), 2D)) - Pow((dy_1981 / ToNum(SRY_912)), 2D));
z0_1983 = Add(((V)(((q_1982 > 0D) ? (ToNum(SR_910) * System.Math.Sqrt(q_1982)) : 0D))), (GetC(S0_1976, "out", ref _ic[1099]) is var _t2004 && Truthy(_t2004) ? _t2004 : ((V)(0D))));
pv_1984 = FnTup((V _arrowThis2014, int _argc2005, V x_2011, V y_2012, V z_2013, V _a2010, V[] _rest2006) => {
double z1_2015 = 0;
z1_2015 = (((-ToNum(x_2011)) * syh_925) + (ToNum(z_2013) * cyh_924));
return new Tup(((V)(((ToNum(x_2011) * cyh_924) + (ToNum(z_2013) * syh_925)))), ((V)(((ToNum(y_2012) * cp_926) - ((z1_2015 * sp_927) * KY_913)))));
return default;
}, 3, "", true);
dep_1985 = Fn((V _arrowThis2025, int _argc2016, V x_2022, V y_2023, V z_2024, V _a2021, V[] _rest2017) => {
double z1_2026 = 0;
z1_2026 = (((-ToNum(x_2022)) * syh_925) + (ToNum(z_2024) * cyh_924));
return ((V)((((ToNum(y_2023) * sp_927) / KY_913) + (z1_2026 * cp_926))));
return default;
}, 3, "", true);
C_1986 = CallT(pv_1984, V.Undef, ((V)(dx_1980)), ((V)(dy_1981)), z0_1983);
ux_1987 = (GetC(S0_1976, "tilt", ref _ic[1100]) is var _t2027 && Truthy(_t2027) ? _t2027 : ((V)(0D)));
A_1988 = Arr(Call(pv_1984, V.Undef, la_1977, ((V)(0D)), ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), lb_1978, ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), ((V)((ToNum(lb_1978) * ToNum(ux_1987)))), lc_1979));
sv_1989 = H372((ToNum(Add(Call(dep_1985, V.Undef, ((V)(dx_1980)), ((V)(dy_1981)), z0_1983), ((V)(5D)))) / 4.5));
svv_1990 = sv_1989;
if (Truthy(GetC(S0_1976, "occlude", ref _ic[1101]))) {
V bk_2028 = default;
bk_2028 = (LtN(Call(dep_1985, V.Undef, ((V)(dx_1980)), ((V)(dy_1981)), z0_1983), 0D) ? V.True : V.False);
svv_1990 = 1D;
if (!SEq(bk_2028, GetC(I_899, "snBk", ref _ic[1102]))) {
V els_2029 = default;
V hg_2030 = default;
Set(I_899, "snBk", bk_2028);
els_2029 = InvokeC(Arr(GetC(E_904, "snoutJ", ref _ic[1103]), GetC(E_904, "snout", ref _ic[1104]), GetC(E_904, "snoutN", ref _ic[1105]), GetC(E_904, "snoutH", ref _ic[1106])), "filter", ref _ic[1107], G("Boolean"));
hg_2030 = GetC(GetC(E_904, "skull", ref _ic[1108]), "parentNode", ref _ic[1109]);
if (Truthy((bk_2028 is var _t2031 && !Truthy(_t2031) ? _t2031 : (SEq(GetC(I_899, "snAnchor", ref _ic[1110]), V.Undef) ? V.True : V.False)))) {
Set(I_899, "snAnchor", GetC(GetIdx(els_2029, (ToNum(GetC(els_2029, "length", ref _ic[1111])) - 1D)), "nextSibling", ref _ic[1112]));
}
InvokeC(els_2029, "forEach", ref _ic[1116], Fn((V _arrowThis2039, int _argc2032, V el_2038, V _a2035, V _a2036, V _a2037, V[] _rest2033) => {
return InvokeC(hg_2030, "insertBefore", ref _ic[1115], el_2038, (Truthy(bk_2028) ? GetC(E_904, "skull", ref _ic[1113]) : (GetC(I_899, "snAnchor", ref _ic[1114]) is var _t2040 && Truthy(_t2040) ? _t2040 : V.Null)));
}, 1, "", true));
}
}
Call(set_961, V.Undef, GetC(E_904, "snout", ref _ic[1117]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_907, C_1986.Get(0)), Add(HY_908, C_1986.Get(1)), A_1988), headT_945));
Call(set_961, V.Undef, GetC(E_904, "snout", ref _ic[1118]), ((V)("opacity")), ((V)(H378(svv_1990))));
if (Truthy(GetC(E_904, "snoutJ", ref _ic[1119]))) {
V J_2041 = default;
V ja_2042 = default;
V jb_2043 = default;
V jc_2044 = default;
double op_2045 = 0;
Tup JC_2046 = default;
V jt_2047 = default;
J_2041 = GetC(S0_1976, "jaw", ref _ic[1120]);
{ V _t2048 = GetC(J_2041, "r", ref _ic[1121]);
{ V _t2049 = ListOf(_t2048);
{ V _t2050 = GetIdx(_t2049, 0D);
ja_2042 = _t2050; }
{ V _t2051 = GetIdx(_t2049, 1D);
jb_2043 = _t2051; }
{ V _t2052 = GetIdx(_t2049, 2D);
jc_2044 = _t2052; }
} }
op_2045 = H374(ToNum(GetC(P_900, "open", ref _ic[1122])), 0D, 1D);
JC_2046 = CallT(pv_1984, V.Undef, ((V)(dx_1980)), ((V)(((dy_1981 + (ToNum(lb_1978) * 0.62)) + (op_2045 * ToNum((GetC(J_2041, "drop", ref _ic[1123]) is var _t2053 && Truthy(_t2053) ? _t2053 : ((V)(2.2)))))))), ((V)(((ToNum(z0_1983) - (ToNum(lc_1979) * 0.08)) - (op_2045 * 0.6)))));
jt_2047 = Add((GetC(J_2041, "tilt", ref _ic[1124]) is var _t2054 && Truthy(_t2054) ? _t2054 : ((V)(0D))), ((V)((op_2045 * ToNum((GetC(J_2041, "tiltOpen", ref _ic[1125]) is var _t2055 && Truthy(_t2055) ? _t2055 : ((V)(0.5))))))));
Call(set_961, V.Undef, GetC(E_904, "snoutJ", ref _ic[1126]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_907, JC_2046.Get(0)), Add(HY_908, JC_2046.Get(1)), Arr(Call(pv_1984, V.Undef, ja_2042, ((V)(0D)), ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), jb_2043, ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2044) * ToNum(jt_2047)))), jc_2044))), headT_945));
Call(set_961, V.Undef, GetC(E_904, "snoutJ", ref _ic[1127]), ((V)("opacity")), ((V)(H378(svv_1990))));
}
N0_1991 = (GetC(S0_1976, "nose", ref _ic[1128]) is var _t2056 && Truthy(_t2056) ? _t2056 : NewObj(1).Put("r", Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))).V);
nz_1992 = Add(z0_1983, ((V)((ToNum(lc_1979) * 0.9))));
ny_1993 = ((dy_1981 + ((ToNum(lb_1978) * ToNum(ux_1987)) * 0.9)) - (ToNum(lb_1978) * 0.12));
NC_1994 = CallT(pv_1984, V.Undef, ((V)(dx_1980)), ((V)(ny_1993)), nz_1992);
{ V _t2057 = GetC(N0_1991, "r", ref _ic[1129]);
{ V _t2058 = ListOf(_t2057);
{ V _t2059 = GetIdx(_t2058, 0D);
na_1995 = _t2059; }
{ V _t2060 = GetIdx(_t2058, 1D);
nb_1996 = _t2060; }
{ V _t2061 = GetIdx(_t2058, 2D);
nc_1997 = _t2061; }
} }
Call(set_961, V.Undef, GetC(E_904, "snoutN", ref _ic[1130]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_907, NC_1994.Get(0)), Add(HY_908, NC_1994.Get(1)), Arr(Call(pv_1984, V.Undef, na_1995, ((V)(0D)), ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), nb_1996, ((V)(0D))), Call(pv_1984, V.Undef, ((V)(0D)), ((V)(0D)), nc_1997))), headT_945));
Call(set_961, V.Undef, GetC(E_904, "snoutN", ref _ic[1131]), ((V)("opacity")), ((V)(H378(svv_1990))));
HC_1998 = CallT(pv_1984, V.Undef, ((V)((dx_1980 - (ToNum(na_1995) * 0.35)))), ((V)((ny_1993 - (ToNum(nb_1996) * 0.4)))), Add(nz_1992, ((V)((ToNum(nc_1997) * 0.6)))));
Call(set_961, V.Undef, GetC(E_904, "snoutH", ref _ic[1132]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(HX_907, HC_1998.Get(0)), Add(HY_908, HC_1998.Get(1)), ((V)((ToNum(na_1995) * 0.32))), ((V)((ToNum(nb_1996) * 0.26))), ((V)(0D)), ((V)(6D))), headT_945));
Call(set_961, V.Undef, GetC(E_904, "snoutH", ref _ic[1133]), ((V)("opacity")), ((V)(H378((Truthy(GetC(S0_1976, "occlude", ref _ic[1135])) ? (Truthy(GetC(I_899, "snBk", ref _ic[1134])) ? 0D : (0.75 * H372((ToNum(Add(Call(dep_1985, V.Undef, ((V)(dx_1980)), ((V)(dy_1981)), z0_1983), ((V)(2D)))) / 4D)))) : (sv_1989 * 0.75))))));
Set(GetC(I_899, "W", ref _ic[1136]), "nose", Call(headT_945, V.Undef, Add(HX_907, NC_1994.Get(0)), Add(HY_908, NC_1994.Get(1))));
}
NS0_969 = (GetC(D_902, "nose", ref _ic[1137]) is var _t2062 && Truthy(_t2062) ? _t2062 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_961, V.Undef, GetC(E_904, "nose", ref _ic[1138]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "nose", ref _ic[1139]), face_949));
Call(set_961, V.Undef, GetC(E_904, "nose", ref _ic[1140]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, GetIdx(NS0_969, 0D), GetIdx(NS0_969, 1D)))))));
if (Truthy(GetC(E_904, "noseHL", ref _ic[1141]))) {
Call(set_961, V.Undef, GetC(E_904, "noseHL", ref _ic[1142]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "noseHL", ref _ic[1143]), face_949));
Call(set_961, V.Undef, GetC(E_904, "noseHL", ref _ic[1144]), ((V)("opacity")), ((V)(H378((0.7 * ToNum(Call(zc_953, V.Undef, GetIdx(NS0_969, 0D), GetIdx(NS0_969, 1D))))))));
}
sm_970 = H374(ToNum(GetC(P_900, "smile", ref _ic[1145])), 0D, 1D);
decal_971 = Fn((V _arrowThis2072, int _argc2063, V F_2069, V cx_2070, V cy_2071, V _a2068, V[] _rest2064) => {
double e_2073 = 0;
double k_2074 = 0;
Tup C_2075 = default;
Tup a_2076 = default;
Tup b_2077 = default;
Tup c_2078 = default;
Tup d_2079 = default;
Tup h1_2080 = default;
Tup h2_2081 = default;
Tup h3_2082 = default;
Tup h4_2083 = default;
V mul_2084 = default;
V J_2085 = default;
V Hm_2086 = default;
V dt_2087 = default;
Tup m_2088 = default;
double e1_2089 = 0;
double f1_2090 = 0;
double g1_2091 = 0;
double k1_2092 = 0;
double q1_2093 = 0;
double q2_2094 = 0;
double a1_2095 = 0;
double a2_2096 = 0;
double th_2097 = 0;
double ph2_2098 = 0;
double s1_2099 = 0;
double s2_2100 = 0;
double cf_2101 = 0;
double sf_2102 = 0;
double ct_2103 = 0;
double st_2104 = 0;
Tup M_2105 = default;
e_2073 = 0.5;
k_2074 = (1D / (2D * e_2073));
C_2075 = CallT(F_2069, V.Undef, cx_2070, cy_2071);
a_2076 = CallT(F_2069, V.Undef, Add(cx_2070, ((V)(e_2073))), cy_2071);
b_2077 = CallT(F_2069, V.Undef, ((V)((ToNum(cx_2070) - e_2073))), cy_2071);
c_2078 = CallT(F_2069, V.Undef, cx_2070, Add(cy_2071, ((V)(e_2073))));
d_2079 = CallT(F_2069, V.Undef, cx_2070, ((V)((ToNum(cy_2071) - e_2073))));
h1_2080 = CallT(headT_945, V.Undef, Add(cx_2070, ((V)(e_2073))), cy_2071);
h2_2081 = CallT(headT_945, V.Undef, ((V)((ToNum(cx_2070) - e_2073))), cy_2071);
h3_2082 = CallT(headT_945, V.Undef, cx_2070, Add(cy_2071, ((V)(e_2073))));
h4_2083 = CallT(headT_945, V.Undef, cx_2070, ((V)((ToNum(cy_2071) - e_2073))));
mul_2084 = Fn((V _arrowThis2114, int _argc2106, V A_2112, V B_2113, V _a2110, V _a2111, V[] _rest2107) => {
return Arr(((V)(((ToNum(GetIdx(A_2112, 0D)) * ToNum(GetIdx(B_2113, 0D))) + (ToNum(GetIdx(A_2112, 1D)) * ToNum(GetIdx(B_2113, 2D)))))), ((V)(((ToNum(GetIdx(A_2112, 0D)) * ToNum(GetIdx(B_2113, 1D))) + (ToNum(GetIdx(A_2112, 1D)) * ToNum(GetIdx(B_2113, 3D)))))), ((V)(((ToNum(GetIdx(A_2112, 2D)) * ToNum(GetIdx(B_2113, 0D))) + (ToNum(GetIdx(A_2112, 3D)) * ToNum(GetIdx(B_2113, 2D)))))), ((V)(((ToNum(GetIdx(A_2112, 2D)) * ToNum(GetIdx(B_2113, 1D))) + (ToNum(GetIdx(A_2112, 3D)) * ToNum(GetIdx(B_2113, 3D)))))));
}, 2, "", true);
J_2085 = Arr(((V)(((ToNum(a_2076.Get(0)) - ToNum(b_2077.Get(0))) * k_2074))), ((V)(((ToNum(c_2078.Get(0)) - ToNum(d_2079.Get(0))) * k_2074))), ((V)(((ToNum(a_2076.Get(1)) - ToNum(b_2077.Get(1))) * k_2074))), ((V)(((ToNum(c_2078.Get(1)) - ToNum(d_2079.Get(1))) * k_2074))));
Hm_2086 = Arr(((V)(((ToNum(h1_2080.Get(0)) - ToNum(h2_2081.Get(0))) * k_2074))), ((V)(((ToNum(h3_2082.Get(0)) - ToNum(h4_2083.Get(0))) * k_2074))), ((V)(((ToNum(h1_2080.Get(1)) - ToNum(h2_2081.Get(1))) * k_2074))), ((V)(((ToNum(h3_2082.Get(1)) - ToNum(h4_2083.Get(1))) * k_2074))));
dt_2087 = (((V)(((ToNum(GetIdx(Hm_2086, 0D)) * ToNum(GetIdx(Hm_2086, 3D))) - (ToNum(GetIdx(Hm_2086, 1D)) * ToNum(GetIdx(Hm_2086, 2D)))))) is var _t2115 && Truthy(_t2115) ? _t2115 : ((V)(1D)));
m_2088 = CallT(mul_2084, V.Undef, Arr(((V)((ToNum(GetIdx(Hm_2086, 3D)) / ToNum(dt_2087)))), ((V)(((-ToNum(GetIdx(Hm_2086, 1D))) / ToNum(dt_2087)))), ((V)(((-ToNum(GetIdx(Hm_2086, 2D))) / ToNum(dt_2087)))), ((V)((ToNum(GetIdx(Hm_2086, 0D)) / ToNum(dt_2087))))), J_2085);
e1_2089 = (ToNum(Add(m_2088.Get(0), m_2088.Get(3))) / 2D);
f1_2090 = ((ToNum(m_2088.Get(0)) - ToNum(m_2088.Get(3))) / 2D);
g1_2091 = (ToNum(Add(m_2088.Get(2), m_2088.Get(1))) / 2D);
k1_2092 = ((ToNum(m_2088.Get(2)) - ToNum(m_2088.Get(1))) / 2D);
q1_2093 = Hypot(e1_2089, k1_2092);
q2_2094 = Hypot(f1_2090, g1_2091);
a1_2095 = FdLibm.Atan2(g1_2091, f1_2090);
a2_2096 = FdLibm.Atan2(k1_2092, e1_2089);
th_2097 = ((a2_2096 - a1_2095) / 2D);
ph2_2098 = ((a2_2096 + a1_2095) / 2D);
s1_2099 = Min((q1_2093 + q2_2094), 1D);
s2_2100 = (Sign((q1_2093 - q2_2094)) * Min(System.Math.Abs((q1_2093 - q2_2094)), 1D));
cf_2101 = FdLibm.Cos(ph2_2098);
sf_2102 = FdLibm.Sin(ph2_2098);
ct_2103 = FdLibm.Cos(th_2097);
st_2104 = FdLibm.Sin(th_2097);
M_2105 = CallT(mul_2084, V.Undef, Hm_2086, Call(mul_2084, V.Undef, Arr(((V)((cf_2101 * s1_2099))), ((V)(((-sf_2102) * s2_2100))), ((V)((sf_2102 * s1_2099))), ((V)((cf_2101 * s2_2100)))), Arr(((V)(ct_2103)), ((V)((-st_2104))), ((V)(st_2104)), ((V)(ct_2103)))));
return FnTup((V _arrowThis2124, int _argc2116, V x_2122, V y_2123, V _a2120, V _a2121, V[] _rest2117) => {
double u_2125 = 0;
double v_2126 = 0;
u_2125 = (ToNum(x_2122) - ToNum(cx_2070));
v_2126 = (ToNum(y_2123) - ToNum(cy_2071));
return new Tup(Add(Add(C_2075.Get(0), ((V)((ToNum(M_2105.Get(0)) * u_2125)))), ((V)((ToNum(M_2105.Get(1)) * v_2126)))), Add(Add(C_2075.Get(1), ((V)((ToNum(M_2105.Get(2)) * u_2125)))), ((V)((ToNum(M_2105.Get(3)) * v_2126)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_972 = (GetC(D_902, "cheekR", ref _ic[1146]) is var _t2127 && Truthy(_t2127) ? _t2127 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_902, "cheeks", ref _ic[1152]) is var _t2143 && Truthy(_t2143) ? _t2143 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _ic[1153], Fn((V _arrowThis2140, int _argc2128, V _a2130, V i_2134, V _a2132, V _a2133, V[] _rest2129) => {
double cy_2141 = 0;
double pk_2142 = 0;
V cx_2137 = default;
V cy0_2139 = default;
{ V _t2135 = ListOf(_a2130);
{ V _t2136 = GetIdx(_t2135, 0D);
cx_2137 = _t2136; }
{ V _t2138 = GetIdx(_t2135, 1D);
cy0_2139 = _t2138; }
}
cy_2141 = (ToNum(cy0_2139) - (sm_970 * 0.6));
pk_2142 = (1D + (Max(0D, pf_962) * 0.35));
Call(set_961, V.Undef, GetK(GetC(E_904, "cheeks", ref _ic[1147]), i_2134), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_2137, ((V)((((Truthy(i_2134) ? 1D : (-1D)) * Max(0D, pf_962)) * 1.2)))), ((V)(cy_2141)), ((V)(((ToNum(GetIdx(CK_972, 0D)) * (1D + (sm_970 * 0.08))) * pk_2142))), ((V)((ToNum(GetIdx(CK_972, 1D)) * pk_2142))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_902, "hugCheeks", ref _ic[1148])) ? Call(decal_971, V.Undef, hugF_958, cx_2137, ((V)(cy_2141))) : face_949)));
Call(set_961, V.Undef, GetK(GetC(E_904, "cheeks", ref _ic[1149]), i_2134), ((V)("opacity")), ((V)(H378((H374((((0.5 + (H374(ToNum(GetC(P_900, "blush", ref _ic[1150])), 0D, 1D) * 0.45)) + (Max(0D, pf_962) * 0.25)) + (rd_965 * 0.3)), 0D, 1D) * ToNum(Call(zc_953, V.Undef, (Truthy(GetC(D_902, "hugCheeks", ref _ic[1151])) ? HX_907 : cx_2137), ((V)(cy_2141)))))))));
return default;
}, 2, "", true));
ox_973 = (ToNum(GetC(P_900, "lx", ref _ic[1154])) * 2.6);
oy_974 = (ToNum(GetC(P_900, "ly", ref _ic[1155])) * 2.2);
ws_975 = (1D + (H374(ToNum(GetC(P_900, "wide", ref _ic[1156])), 0D, 1D) * 0.22));
h_976 = H374(ToNum(GetC(P_900, "hap", ref _ic[1157])), 0D, 1D);
qz_977 = H374(ToNum(GetC(P_900, "sqz", ref _ic[1158])), 0D, 1D);
cr_978 = (H374(ToNum(GetC(P_900, "cross", ref _ic[1159])), 0D, 1D) * 1.8);
ty_979 = H374(ToNum(GetC(P_900, "teary", ref _ic[1160])), 0D, 1D);
Set(I_899, "eyeW", Arr());
InvokeC(GetC(D_902, "eyes", ref _ic[1184]), "forEach", ref _ic[1185], Fn((V _arrowThis2156, int _argc2144, V _a2146, V i_2150, V _a2148, V _a2149, V[] _rest2145) => {
double c_2157 = 0;
double dir_2158 = 0;
V cx_2159 = default;
double cy_2160 = 0;
double r_2161 = 0;
V o_2162 = default;
V face_2163 = default;
double sl_2164 = 0;
double @out_2165 = 0;
V eD_2166 = default;
double ha_2167 = 0;
double hk_2168 = 0;
double hd_2169 = 0;
V ex_2153 = default;
V ey_2155 = default;
{ V _t2151 = ListOf(_a2146);
{ V _t2152 = GetIdx(_t2151, 0D);
ex_2153 = _t2152; }
{ V _t2154 = GetIdx(_t2151, 1D);
ey_2155 = _t2154; }
}
c_2157 = (H374(Max(ToNum(GetC(P_900, "close", ref _ic[1161])), ToNum((Truthy(i_2150) ? GetC(P_900, "winkR", ref _ic[1162]) : GetC(P_900, "winkL", ref _ic[1163])))), 0D, 1D) * (1D - H372((h_976 * 1.6))));
dir_2158 = (Truthy(i_2150) ? (-1D) : 1D);
cx_2159 = Add(Add(ex_2153, ((V)(ox_973))), ((V)((dir_2158 * cr_978))));
cy_2160 = (ToNum(Add(ey_2155, ((V)(oy_974)))) - (h_976 * 0.8));
r_2161 = (ToNum(GetC(D_902, "eyeR", ref _ic[1164])) * ws_975);
o_2162 = GetK(GetC(E_904, "eyes", ref _ic[1165]), i_2150);
face_2163 = (Truthy(((GetC(D_902, "eyeDome", ref _ic[1167]) is var _t2170 && !Truthy(_t2170) ? _t2170 : GetC(I_899, "tuftMap", ref _ic[1168])) is var _t2171 && !Truthy(_t2171) ? _t2171 : GetK(GetC(I_899, "tuftMap", ref _ic[1169]), i_2150))) ? GetK(GetC(I_899, "tuftMap", ref _ic[1166]), i_2150) : face0_950);
sl_2164 = (H374(ToNum(GetC(P_900, "sl", ref _ic[1170])), 0D, 1D) * 0.32);
@out_2165 = (Truthy(i_2150) ? 1D : (-1D));
eD_2166 = Call(toD_25, V.Undef, Call(ellS_22, V.Undef, cx_2159, ((V)(cy_2160)), ((V)(r_2161)), ((V)(r_2161)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2180, int _argc2172, V x_2178, V y_2179, V _a2176, V _a2177, V[] _rest2173) => {
double dy_2181 = 0;
double ce_2182 = 0;
V X_2183 = default;
double Y_2184 = 0;
dy_2181 = (ToNum(y_2179) - cy_2160);
ce_2182 = H374((c_2157 + (sl_2164 * (0.5 + (((0.5 * @out_2165) * (ToNum(x_2178) - ToNum(cx_2159))) / r_2161)))), 0D, 1D);
X_2183 = x_2178;
Y_2184 = (cy_2160 + (dy_2181 * ((dy_2181 < 0D) ? (1D - (2D * ce_2182)) : (1D - (2D * h_976)))));
if ((qz_977 > 0D)) {
double cu_2185 = 0;
double u_2186 = 0;
cu_2185 = H374(((ToNum(x_2178) - ToNum(cx_2159)) / r_2161), (-1D), 1D);
u_2186 = ((dir_2158 > 0D) ? ((cu_2185 + 1D) / 2D) : ((1D - cu_2185) / 2D));
X_2183 = Call(lerp_15, V.Undef, X_2183, Add(cx_2159, ((V)(((dir_2158 * ((-0.8) + (u_2186 * 1.4))) * r_2161)))), ((V)(qz_977)));
Y_2184 = H2187(Y_2184, (cy_2160 + (((Sign(dy_2181) * (1D - u_2186)) * 0.6) * r_2161)), qz_977);
}
return CallT(face_2163, V.Undef, X_2183, ((V)(Y_2184)));
return default;
}, 2, "", true));
Call(set_961, V.Undef, GetC(o_2162, "e", ref _ic[1171]), ((V)("d")), eD_2166);
Call(set_961, V.Undef, GetC(o_2162, "clip", ref _ic[1172]), ((V)("d")), eD_2166);
Call(set_961, V.Undef, GetC(o_2162, "e", ref _ic[1173]), ((V)("stroke-width")), ((V)(H378((1.3 * Max(H372(((c_2157 - 0.5) / 0.45)), H372(((h_976 - 0.5) / 0.45)), H372((qz_977 * 1.6))))))));
ha_2167 = (((1D - H372(((c_2157 - 0.4) / 0.25))) * (1D - H372(((h_976 - 0.12) / 0.3)))) * (1D - H372((qz_977 * 2.5))));
hk_2168 = (ws_975 * (1D + (ty_979 * 0.4)));
hd_2169 = ((c_2157 * r_2161) * 0.7);
Call(set_961, V.Undef, GetC(o_2162, "h1", ref _ic[1174]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, ((V)((ToNum(cx_2159) - (1.7 * ws_975)))), ((V)(((cy_2160 - (1.9 * ws_975)) + hd_2169))), ((V)((1.8 * hk_2168))), ((V)((1.8 * hk_2168))), ((V)(0D)), ((V)(6D))), face_2163));
Call(set_961, V.Undef, GetC(o_2162, "h2", ref _ic[1175]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_2159, ((V)((1.8 * ws_975)))), ((V)((cy_2160 + (1.6 * ws_975)))), ((V)((0.7 * hk_2168))), ((V)((0.7 * hk_2168))), ((V)(0D)), ((V)(6D))), face_2163));
Call(set_961, V.Undef, GetC(o_2162, "tp", ref _ic[1176]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, cx_2159, ((V)((cy_2160 + (r_2161 * 0.8)))), ((V)(r_2161)), ((V)((r_2161 * 0.42))), ((V)(0D)), ((V)(8D))), face_2163));
Call(set_961, V.Undef, GetC(o_2162, "tp", ref _ic[1177]), ((V)("opacity")), ((V)(H378((((ty_979 * 0.85) * (1D - qz_977)) * (1D - H372((c_2157 * 1.5))))))));
Call(set_961, V.Undef, GetC(o_2162, "h1", ref _ic[1178]), ((V)("opacity")), ((V)(H378(ha_2167))));
Call(set_961, V.Undef, GetC(o_2162, "h2", ref _ic[1179]), ((V)("opacity")), ((V)(H378((ha_2167 * 0.9)))));
Call(set_961, V.Undef, GetC(o_2162, "g", ref _ic[1180]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, cx_2159, ((V)(cy_2160))))))));
InvokeC(GetC(I_899, "eyeW", ref _ic[1181]), "push", ref _ic[1182], Call(face_2163, V.Undef, cx_2159, ((V)(cy_2160))));
SetK(GetC(I_899, "W", ref _ic[1183]), ((V)((Truthy(i_2150) ? "eyeR" : "eyeL"))), Call(face_2163, V.Undef, cx_2159, ((V)(cy_2160))));
return default;
}, 2, "", true));
{
V MX0_2191 = default;
V MY0_2192 = default;
V MH0_2193 = default;
V mk0_2194 = default;
double op_2195 = 0;
double fr_2196 = 0;
double mw_2197 = 0;
double hw_2198 = 0;
V y0_2199 = default;
double d_2200 = 0;
double ym_2201 = 0;
V lip_2202 = default;
V mv_2203 = default;
double tg_2204 = 0;
{ V _t2205 = (GetC(D_902, "mouth", ref _ic[1186]) is var _t2206 && Truthy(_t2206) ? _t2206 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2207 = ListOf(_t2205);
{ V _t2208 = GetIdx(_t2207, 0D);
MX0_2191 = _t2208; }
{ V _t2209 = GetIdx(_t2207, 1D);
MY0_2192 = _t2209; }
{ V _t2210 = GetIdx(_t2207, 2D);
MH0_2193 = _t2210; }
} }
mk0_2194 = (!GetC(D_902, "mouthD", ref _ic[1188]).IsNullish ? GetC(D_902, "mouthD", ref _ic[1187]) : ((V)((ToNum(MH0_2193) / 3.5))));
op_2195 = H374(ToNum(GetC(P_900, "open", ref _ic[1189])), 0D, 1D);
fr_2196 = H374(ToNum(GetC(P_900, "frown", ref _ic[1190])), 0D, 1D);
mw_2197 = (ToNum(GetC(P_900, "mw", ref _ic[1191])) * (1D + (sm_970 * 0.12)));
hw_2198 = ((ToNum(MH0_2193) * mw_2197) * (1D + (op_2195 * 0.3)));
y0_2199 = Add(MY0_2192, ((V)(((((-sm_970) * 0.5) + (fr_2196 * 1.3)) * ToNum(mk0_2194)))));
d_2200 = ((((2.3 * (1D + (sm_970 * 0.45))) - (fr_2196 * 4D)) * (1D - (op_2195 * 0.55))) * ToNum(mk0_2194));
ym_2201 = (ToNum(MY0_2192) - ((fr_2196 * 0.2) * ToNum(mk0_2194)));
lip_2202 = ((V)((Truthy(GetC(D_902, "mouthOne", ref _ic[1192])) ? JsStrBuf.Begin().S("M").N(H378((ToNum(MX0_2191) - hw_2198))).S(" ").N(H378(ToNum(y0_2199))).S(" Q").N(H378(ToNum(MX0_2191))).S(" ").N(H378(ToNum(Add(y0_2199, ((V)((d_2200 * 2.2))))))).S(" ").N(H378(ToNum(Add(MX0_2191, ((V)(hw_2198)))))).S(" ").N(H378(ToNum(y0_2199))).End() : JsStrBuf.Begin().S("M").N(H378((ToNum(MX0_2191) - hw_2198))).S(" ").N(H378(ToNum(y0_2199))).S(" Q").N(H378((ToNum(MX0_2191) - (hw_2198 / 2D)))).S(" ").N(H378(ToNum(Add(y0_2199, ((V)(d_2200)))))).S(" ").N(H378(ToNum(MX0_2191))).S(" ").N(H378(ym_2201)).S(" Q").N(H378(ToNum(Add(MX0_2191, ((V)((hw_2198 / 2D))))))).S(" ").N(H378((ym_2201 + d_2200))).S(" ").N(H378(ToNum(Add(MX0_2191, ((V)(hw_2198)))))).S(" ").N(H378(ToNum(y0_2199))).End())));
mv_2203 = Call(zc_953, V.Undef, MX0_2191, MY0_2192);
Call(set_961, V.Undef, GetC(E_904, "mouth", ref _ic[1193]), ((V)("d")), Call(toD_25, V.Undef, Call(parsePath_21, V.Undef, lip_2202), face_949));
Call(set_961, V.Undef, GetC(E_904, "mouth", ref _ic[1194]), ((V)("opacity")), ((V)(H378(ToNum(mv_2203)))));
if ((op_2195 > 0.03)) {
Call(set_961, V.Undef, GetC(E_904, "mopen", ref _ic[1195]), ((V)("d")), Call(toD_25, V.Undef, Call(parsePath_21, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2202).S(" C").N(H378(ToNum(Add(MX0_2191, ((V)(hw_2198)))))).S(" ").N(H378(ToNum(Add(y0_2199, ((V)(((op_2195 * 8D) * ToNum(mk0_2194)))))))).S(" ").N(H378((ToNum(MX0_2191) - hw_2198))).S(" ").N(H378(ToNum(Add(y0_2199, ((V)(((op_2195 * 8D) * ToNum(mk0_2194)))))))).S(" ").N(H378((ToNum(MX0_2191) - hw_2198))).S(" ").N(H378(ToNum(y0_2199))).S("Z").End()))), face_949));
Call(set_961, V.Undef, GetC(E_904, "tongue", ref _ic[1196]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, MX0_2191, Add(y0_2199, ((V)(((op_2195 * 4.2) * ToNum(mk0_2194))))), ((V)((((2.3 * op_2195) * mw_2197) * ToNum(mk0_2194)))), ((V)(((1.4 * op_2195) * ToNum(mk0_2194)))), ((V)(0D)), ((V)(8D))), face_949));
Call(set_961, V.Undef, GetC(E_904, "mopen", ref _ic[1197]), ((V)("opacity")), ((V)(H378(ToNum(mv_2203)))));
Call(set_961, V.Undef, GetC(E_904, "tongue", ref _ic[1198]), ((V)("opacity")), ((V)(H378(ToNum(mv_2203)))));
} else {
Call(set_961, V.Undef, GetC(E_904, "mopen", ref _ic[1199]), ((V)("opacity")), ((V)(0D)));
Call(set_961, V.Undef, GetC(E_904, "tongue", ref _ic[1200]), ((V)("opacity")), ((V)(0D)));
}
tg_2204 = H374(ToNum(GetC(P_900, "tongue", ref _ic[1201])), 0D, 1D);
Call(set_961, V.Undef, GetC(E_904, "tout", ref _ic[1202]), ((V)("opacity")), ((V)(H378((ToNum(mv_2203) * H372((tg_2204 * 3D)))))));
if ((tg_2204 > 0.02)) {
Call(set_961, V.Undef, GetC(E_904, "tout", ref _ic[1203]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, MX0_2191, Add(y0_2199, ((V)(((1.3 + (tg_2204 * 1.9)) * ToNum(mk0_2194))))), ((V)(((2.2 * (1D + (tg_2204 * 0.15))) * ToNum(mk0_2194)))), ((V)(((1D + (tg_2204 * 1.7)) * ToNum(mk0_2194)))), ((V)(0D)), ((V)(8D))), face_949));
}
}
{
V M0_2211 = default;
V N0_2212 = default;
M0_2211 = (GetC(D_902, "mouth", ref _ic[1204]) is var _t2213 && Truthy(_t2213) ? _t2213 : Arr(((V)(50D)), ((V)(58D))));
N0_2212 = (GetC(D_902, "nose", ref _ic[1205]) is var _t2214 && Truthy(_t2214) ? _t2214 : Arr(((V)(50D)), ((V)(54D))));
Set(GetC(I_899, "W", ref _ic[1206]), "mouth", Call(face_949, V.Undef, GetIdx(M0_2211, 0D), GetIdx(M0_2211, 1D)));
if (!(Truthy(GetC(D_902, "snout", ref _ic[1207])))) {
Set(GetC(I_899, "W", ref _ic[1208]), "nose", Call(face_949, V.Undef, GetIdx(N0_2212, 0D), GetIdx(N0_2212, 1D)));
}
}
Set(GetC(I_899, "W", ref _ic[1209]), "body", Call(glob_939, V.Undef, ((V)(50D)), ((V)(78D))));
Set(GetC(I_899, "W", ref _ic[1210]), "belly", Call(glob_939, V.Undef, ((V)(50D)), ((V)(83D))));
Set(GetC(I_899, "W", ref _ic[1211]), "sideL", Call(glob_939, V.Undef, ((V)(30D)), ((V)(78D))));
Set(GetC(I_899, "W", ref _ic[1212]), "sideR", Call(glob_939, V.Undef, ((V)(70D)), ((V)(78D))));
wk_980 = H374(ToNum((GetC(P_900, "wsk", ref _ic[1213]) is var _t2215 && Truthy(_t2215) ? _t2215 : ((V)(0D)))), 0D, 1D);
wFold_981 = Fn((V _arrowThis2224, int _argc2216, V w_2222, V sg_2223, V _a2220, V _a2221, V[] _rest2217) => {
V r0_2225 = default;
double a_2226 = 0;
double ca_2227 = 0;
double sa_2228 = 0;
double k_2229 = 0;
r0_2225 = GetIdx(GetC(GetIdx(w_2222, 0D), "p", ref _ic[1214]), 0D);
a_2226 = ((0.34 * wk_980) * ToNum(sg_2223));
ca_2227 = FdLibm.Cos(a_2226);
sa_2228 = FdLibm.Sin(a_2226);
k_2229 = (1D - (0.5 * wk_980));
return InvokeC(w_2222, "map", ref _ic[1219], Fn((V _arrowThis2237, int _argc2230, V g_2236, V _a2233, V _a2234, V _a2235, V[] _rest2231) => {
return (SEqS(GetC(g_2236, "c", ref _ic[1218]), "Z") ? g_2236 : NewObj(2).Put("c", GetC(g_2236, "c", ref _ic[1215])).Put("p", InvokeC(GetC(g_2236, "p", ref _ic[1216]), "map", ref _ic[1217], FnTup((V _arrowThis2249, int _argc2238, V _a2240, V _a2241, V _a2242, V _a2243, V[] _rest2239) => {
double dx_2250 = 0;
double dy_2251 = 0;
V x_2246 = default;
V y_2248 = default;
{ V _t2244 = ListOf(_a2240);
{ V _t2245 = GetIdx(_t2244, 0D);
x_2246 = _t2245; }
{ V _t2247 = GetIdx(_t2244, 1D);
y_2248 = _t2247; }
}
dx_2250 = ((ToNum(x_2246) - ToNum(GetIdx(r0_2225, 0D))) * k_2229);
dy_2251 = ((ToNum(y_2248) - ToNum(GetIdx(r0_2225, 1D))) * k_2229);
return new Tup(((V)((ToNum(Add(GetIdx(r0_2225, 0D), ((V)((dx_2250 * ca_2227))))) - (dy_2251 * sa_2228)))), Add(Add(GetIdx(r0_2225, 1D), ((V)((dx_2250 * sa_2228)))), ((V)((dy_2251 * ca_2227)))));
return default;
}, 1, "", true))).V);
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_903, "wh", ref _ic[1222]), "forEach", ref _ic[1223], Fn((V _arrowThis2260, int _argc2252, V w_2258, V i_2259, V _a2256, V _a2257, V[] _rest2253) => {
double sd_2261 = 0;
double far_2262 = 0;
sd_2261 = (LtN(i_2259, 2D) ? (-1D) : 1D);
far_2262 = (1D - H372((((syh_925 * sd_2261) - 0.06) / 0.22)));
Call(set_961, V.Undef, GetK(GetC(E_904, "wh", ref _ic[1220]), i_2259), ((V)("d")), Call(toD_25, V.Undef, ((wk_980 > 0.01) ? Call(wFold_981, V.Undef, w_2258, ((V)(((SEqN(i_2259, 0D) || SEqN(i_2259, 3D)) ? 1D : (-1D))))) : w_2258), face_949));
Call(set_961, V.Undef, GetK(GetC(E_904, "wh", ref _ic[1221]), i_2259), ((V)("opacity")), ((V)(H378(((0.8 * ToNum(Call(zc_953, V.Undef, ((V)((LtN(i_2259, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2262)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_904, "spots3", ref _ic[1224]) is var _t2263 && !Truthy(_t2263) ? _t2263 : GetC(D_902, "body3", ref _ic[1225])))) {
V bx_2264 = default;
V by_2265 = default;
V bz_2266 = default;
V brx_2267 = default;
V bry_2268 = default;
V brz_2269 = default;
double t3_2270 = 0;
double c3_2271 = 0;
double s3_2272 = 0;
JsStrBuf dd_2273 = null;
{ V _t2274 = GetC(GetC(D_902, "body3", ref _ic[1226]), "c", ref _ic[1227]);
{ V _t2275 = ListOf(_t2274);
{ V _t2276 = GetIdx(_t2275, 0D);
bx_2264 = _t2276; }
{ V _t2277 = GetIdx(_t2275, 1D);
by_2265 = _t2277; }
{ V _t2278 = GetIdx(_t2275, 2D);
bz_2266 = _t2278; }
} }
{ V _t2279 = GetC(GetC(D_902, "body3", ref _ic[1228]), "r", ref _ic[1229]);
{ V _t2280 = ListOf(_t2279);
{ V _t2281 = GetIdx(_t2280, 0D);
brx_2267 = _t2281; }
{ V _t2282 = GetIdx(_t2280, 1D);
bry_2268 = _t2282; }
{ V _t2283 = GetIdx(_t2280, 2D);
brz_2269 = _t2283; }
} }
t3_2270 = (ToNum((GetC(GetC(D_902, "body3", ref _ic[1230]), "tilt", ref _ic[1231]) is var _t2284 && Truthy(_t2284) ? _t2284 : ((V)(0D)))) * D2R_11);
c3_2271 = FdLibm.Cos(t3_2270);
s3_2272 = FdLibm.Sin(t3_2270);
dd_2273 = new JsStrBuf("");
InvokeC(GetC(GetC(D_902, "spots3", ref _ic[1233]), "pts", ref _ic[1234]), "forEach", ref _ic[1235], Fn((V _arrowThis2298, int _argc2285, V _a2287, V _a2288, V _a2289, V _a2290, V[] _rest2286) => {
double A_2299 = 0;
double B_2300 = 0;
double lx_2301 = 0;
double ly_2302 = 0;
double lz_2303 = 0;
double X_2304 = 0;
double Y_2305 = 0;
double Z_2306 = 0;
double nlx_2307 = 0;
double nly_2308 = 0;
double nlz_2309 = 0;
double NX_2310 = 0;
double NY_2311 = 0;
double NZ_2312 = 0;
V NL_2313 = default;
double fz_2314 = 0;
double sx_2315 = 0;
V sy_2316 = default;
double nxs_2317 = 0;
double nys_2318 = 0;
V nl_2319 = default;
double ux_2320 = 0;
double uy_2321 = 0;
double mn_2322 = 0;
V pts_2323 = default;
V a_2293 = default;
V b_2295 = default;
V r_2297 = default;
{ V _t2291 = ListOf(_a2287);
{ V _t2292 = GetIdx(_t2291, 0D);
a_2293 = _t2292; }
{ V _t2294 = GetIdx(_t2291, 1D);
b_2295 = _t2294; }
{ V _t2296 = GetIdx(_t2291, 2D);
r_2297 = _t2296; }
}
A_2299 = (ToNum(a_2293) * D2R_11);
B_2300 = (ToNum(b_2295) * D2R_11);
lx_2301 = ((ToNum(brx_2267) * FdLibm.Cos(B_2300)) * FdLibm.Sin(A_2299));
ly_2302 = ((-ToNum(bry_2268)) * FdLibm.Sin(B_2300));
lz_2303 = ((ToNum(brz_2269) * FdLibm.Cos(B_2300)) * FdLibm.Cos(A_2299));
X_2304 = lx_2301;
Y_2305 = ((ly_2302 * c3_2271) - (lz_2303 * s3_2272));
Z_2306 = ((ly_2302 * s3_2272) + (lz_2303 * c3_2271));
nlx_2307 = (lx_2301 / (ToNum(brx_2267) * ToNum(brx_2267)));
nly_2308 = (ly_2302 / (ToNum(bry_2268) * ToNum(bry_2268)));
nlz_2309 = (lz_2303 / (ToNum(brz_2269) * ToNum(brz_2269)));
NX_2310 = nlx_2307;
NY_2311 = ((nly_2308 * c3_2271) - (nlz_2309 * s3_2272));
NZ_2312 = ((nly_2308 * s3_2272) + (nlz_2309 * c3_2271));
NL_2313 = (((V)(Hypot(NX_2310, NY_2311, NZ_2312))) is var _t2324 && Truthy(_t2324) ? _t2324 : ((V)(1D)));
fz_2314 = ((((-NX_2310) * syb_923) + (NZ_2312 * cyb_922)) / ToNum(NL_2313));
if ((fz_2314 < 0.06)) {
return default;
}
sx_2315 = ((50D + ((ToNum(Add(bx_2264, ((V)(X_2304)))) - 50D) * cyb_922)) + (ToNum(Add(bz_2266, ((V)(Z_2306)))) * syb_923));
sy_2316 = Add(by_2265, ((V)(Y_2305)));
nxs_2317 = ((NX_2310 * cyb_922) + (NZ_2312 * syb_923));
nys_2318 = NY_2311;
nl_2319 = (((V)(Hypot(nxs_2317, nys_2318))) is var _t2325 && Truthy(_t2325) ? _t2325 : ((V)(1D)));
ux_2320 = (nxs_2317 / ToNum(nl_2319));
uy_2321 = (nys_2318 / ToNum(nl_2319));
mn_2322 = (ToNum(r_2297) * fz_2314);
pts_2323 = Arr();
{
double k_2326 = 0;
k_2326 = 0D;
while (true) {
if (!((k_2326 < 10D))) break;
double t_2328 = 0;
double c_2329 = 0;
double s_2330 = 0;
t_2328 = ((k_2326 / 10D) * TAU_12);
c_2329 = FdLibm.Cos(t_2328);
s_2330 = FdLibm.Sin(t_2328);
InvokeC(pts_2323, "push", ref _ic[1232], Call(glob_939, V.Undef, ((V)(((sx_2315 - ((uy_2321 * ToNum(r_2297)) * c_2329)) + ((ux_2320 * mn_2322) * s_2330)))), Add(Add(sy_2316, ((V)(((ux_2320 * ToNum(r_2297)) * c_2329)))), ((V)(((uy_2321 * mn_2322) * s_2330))))));
k_2326++;
}
}
dd_2273.V(Call(closedD_29, V.Undef, pts_2323));
return default;
}, 1, "", true));
Call(set_961, V.Undef, GetC(E_904, "spots3", ref _ic[1236]), ((V)("d")), (((V)(dd_2273.Str)) is var _t2331 && Truthy(_t2331) ? _t2331 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_904, "belly", ref _ic[1237]) is var _t2332 && !Truthy(_t2332) ? _t2332 : GetC(D_902, "body3", ref _ic[1238])) is var _t2333 && !Truthy(_t2333) ? _t2333 : GetC(D_902, "belly", ref _ic[1239])))) {
V bx_2334 = default;
V by_2335 = default;
V bz_2336 = default;
V brx_2337 = default;
V bry_2338 = default;
V brz_2339 = default;
V bf_2340 = default;
{ V _t2341 = GetC(GetC(D_902, "body3", ref _ic[1240]), "c", ref _ic[1241]);
{ V _t2342 = ListOf(_t2341);
{ V _t2343 = GetIdx(_t2342, 0D);
bx_2334 = _t2343; }
{ V _t2344 = GetIdx(_t2342, 1D);
by_2335 = _t2344; }
{ V _t2345 = GetIdx(_t2342, 2D);
bz_2336 = _t2345; }
} }
{ V _t2346 = GetC(GetC(D_902, "body3", ref _ic[1242]), "r", ref _ic[1243]);
{ V _t2347 = ListOf(_t2346);
{ V _t2348 = GetIdx(_t2347, 0D);
brx_2337 = _t2348; }
{ V _t2349 = GetIdx(_t2347, 1D);
bry_2338 = _t2349; }
{ V _t2350 = GetIdx(_t2347, 2D);
brz_2339 = _t2350; }
} }
bf_2340 = FnTup((V _arrowThis2359, int _argc2351, V x_2357, V y_2358, V _a2355, V _a2356, V[] _rest2352) => {
double dx_2360 = 0;
double v_2361 = 0;
double cw_2362 = 0;
double w_2363 = 0;
double dd_2364 = 0;
double q_2365 = 0;
V z_2366 = default;
double rim_2367 = 0;
double Xc_2368 = 0;
dx_2360 = (ToNum(x_2357) - ToNum(bx_2334));
v_2361 = H374(((ToNum(y_2358) - ToNum(by_2335)) / ToNum(bry_2338)), (-0.98), 0.98);
cw_2362 = System.Math.Sqrt((1D - (v_2361 * v_2361)));
w_2363 = (ToNum(brx_2337) * cw_2362);
dd_2364 = (ToNum(brz_2339) * cw_2362);
q_2365 = (1D - ((dx_2360 / w_2363) * (dx_2360 / w_2363)));
z_2366 = Add(bz_2336, ((V)((dd_2364 * System.Math.Sqrt(Max(0D, q_2365))))));
rim_2367 = Hypot((w_2363 * cyb_922), (dd_2364 * syb_923));
Xc_2368 = (ToNum(bz_2336) * syb_923);
return CallT(glob_939, V.Undef, ((V)((50D + H374(((dx_2360 * cyb_922) + (ToNum(z_2366) * syb_923)), (Xc_2368 - rim_2367), (Xc_2368 + rim_2367))))), y_2358);
return default;
}, 2, "", true);
Call(set_961, V.Undef, GetC(E_904, "belly", ref _ic[1244]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC((GetC(R_903, "bellyP", ref _ic[1245]) is var _t2377 && Truthy(_t2377) ? _t2377 : Set(R_903, "bellyP", InvokeC(Call(flat_27, V.Undef, GetC(R_903, "belly", ref _ic[1246]), ((V)(4D))), "slice", ref _ic[1247], ((V)(0D)), ((V)((-1D)))))), "map", ref _ic[1248], FnTup((V _arrowThis2376, int _argc2369, V p_2375, V _a2372, V _a2373, V _a2374, V[] _rest2370) => {
return CallT(bf_2340, V.Undef, GetIdx(p_2375, 0D), GetIdx(p_2375, 1D));
}, 1, "", true))));
Call(set_961, V.Undef, GetC(E_904, "belly", ref _ic[1249]), ((V)("opacity")), ((V)(H378(H372(((cyb_922 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_904, "belly", ref _ic[1250]))) {
if (Truthy((GetC(D_902, "bellyTurn", ref _ic[1251]) is var _t2378 && !Truthy(_t2378) ? _t2378 : GetC(D_902, "belly", ref _ic[1252])))) {
V BX_2379 = default;
V BY_2380 = default;
V BW_2381 = default;
V BH_2382 = default;
V bf_2383 = default;
{ V _t2384 = GetC(D_902, "body", ref _ic[1253]);
{ V _t2385 = ListOf(_t2384);
{ V _t2386 = GetIdx(_t2385, 0D);
BX_2379 = _t2386; }
{ V _t2387 = GetIdx(_t2385, 1D);
BY_2380 = _t2387; }
{ V _t2388 = GetIdx(_t2385, 2D);
BW_2381 = _t2388; }
{ V _t2389 = GetIdx(_t2385, 3D);
BH_2382 = _t2389; }
} }
bf_2383 = FnTup((V _arrowThis2398, int _argc2390, V x_2396, V y_2397, V _a2394, V _a2395, V[] _rest2391) => {
double dx_2399 = 0;
double v_2400 = 0;
double w_2401 = 0;
double wc_2402 = 0;
double q_2403 = 0;
double z_2404 = 0;
double X_2405 = 0;
dx_2399 = (ToNum(x_2396) - ToNum(BX_2379));
v_2400 = H374(((ToNum(y_2397) - ToNum(BY_2380)) / ToNum(BH_2382)), (-1D), 1D);
w_2401 = (ToNum(BW_2381) * System.Math.Sqrt((1D - (v_2400 * v_2400))));
wc_2402 = (ToNum(BW_2381) * System.Math.Sqrt((1D - ((v_2400 * v_2400) * 0.36))));
q_2403 = ((wc_2402 * wc_2402) - (dx_2399 * dx_2399));
z_2404 = ((q_2403 > 0D) ? System.Math.Sqrt(q_2403) : 0D);
X_2405 = ((dx_2399 * cyb_922) + (z_2404 * syb_923));
if (((((-dx_2399) * syb_923) + (z_2404 * cyb_922)) < 0D)) {
X_2405 = (((X_2405 < 0D) ? (-1D) : 1D) * wc_2402);
}
return CallT(glob_939, V.Undef, Add(BX_2379, ((V)(H374(X_2405, (-w_2401), w_2401)))), y_2397);
return default;
}, 2, "", true);
Call(set_961, V.Undef, GetC(E_904, "belly", ref _ic[1254]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC((GetC(R_903, "bellyP", ref _ic[1255]) is var _t2414 && Truthy(_t2414) ? _t2414 : Set(R_903, "bellyP", InvokeC(Call(flat_27, V.Undef, GetC(R_903, "belly", ref _ic[1256]), ((V)(4D))), "slice", ref _ic[1257], ((V)(0D)), ((V)((-1D)))))), "map", ref _ic[1258], FnTup((V _arrowThis2413, int _argc2406, V p_2412, V _a2409, V _a2410, V _a2411, V[] _rest2407) => {
return CallT(bf_2383, V.Undef, GetIdx(p_2412, 0D), GetIdx(p_2412, 1D));
}, 1, "", true))));
Call(set_961, V.Undef, GetC(E_904, "belly", ref _ic[1259]), ((V)("opacity")), ((V)(H378(H372(((cyb_922 + 0.3) / 0.4))))));
} else {
Call(set_961, V.Undef, GetC(E_904, "belly", ref _ic[1260]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "belly", ref _ic[1261]), glob_939));
}
}
}
if (Truthy(GetC(E_904, "coat", ref _ic[1262]))) {
V K_2415 = default;
V ed_2416 = default;
V ld_2417 = default;
V p2s_2418 = default;
double br_2419 = 0;
V LA_2420 = default;
double gl_2421 = 0;
V PJ_2422 = default;
V SM2_2423 = default;
JsStrBuf mB_2424 = null;
JsStrBuf mBF_2425 = null;
JsStrBuf mHF_2426 = null;
V LS_2427 = default;
V cS_2428 = default;
V f_2429 = default;
V put_2430 = default;
K_2415 = GetC(R_903, "coat", ref _ic[1263]);
ed_2416 = (GetC(I_899, "ed", ref _ic[1264]) is var _t2431 && Truthy(_t2431) ? _t2431 : ((V)(0D)));
ld_2417 = (GetC(I_899, "ld", ref _ic[1265]) is var _t2432 && Truthy(_t2432) ? _t2432 : ((V)(0D)));
p2s_2418 = Fn((V _arrowThis2440, int _argc2433, V q_2439, V _a2436, V _a2437, V _a2438, V[] _rest2434) => {
return ((V)(JsStrBuf.Begin().N(H378(ToNum(GetIdx(q_2439, 0D)))).S(" ").N(H378(ToNum(GetIdx(q_2439, 1D)))).End()));
}, 1, "", true);
br_2419 = H374(Max(ToNum((GetC(P_900, "bristle", ref _ic[1266]) is var _t2441 && Truthy(_t2441) ? _t2441 : ((V)(0D)))), (H374(ToNum(GetC(P_900, "wide", ref _ic[1267])), 0D, 1D) * 0.85), (H372((((-ToNum(GetC(P_900, "pitch", ref _ic[1268]))) - 0.3) / 0.25)) * H372(((sq_933 - 0.08) / 0.06)))), 0D, 1D);
LA_2420 = InvokeC(GetC(K_2415, "lay", ref _ic[1270]), "map", ref _ic[1271], Fn((V _arrowThis2450, int _argc2442, V v_2448, V j_2449, V _a2446, V _a2447, V[] _rest2443) => {
return Add(v_2448, ((V)(((ToNum(GetK(GetC(K_2415, "layUp", ref _ic[1269]), j_2449)) - ToNum(v_2448)) * br_2419))));
}, 2, "", true));
gl_2421 = (1D + (br_2419 * 0.22));
PJ_2422 = FnTup((V _arrowThis2459, int _argc2451, V p_2457, V w_2458, V _a2455, V _a2456, V[] _rest2452) => {
V B_2460 = default;
V zb_2461 = default;
V A_2462 = default;
V za_2463 = default;
B_2460 = Call(byw_959, V.Undef, GetIdx(p_2457, 0D), GetIdx(p_2457, 1D), GetIdx(p_2457, 2D));
zb_2461 = Call(bywZ_960, V.Undef, GetIdx(p_2457, 0D), GetIdx(p_2457, 2D));
if (LeN(w_2458, 0.002)) {
return new Tup(B_2460, zb_2461);
}
A_2462 = Call(sph_947, V.Undef, GetIdx(p_2457, 0D), GetIdx(p_2457, 1D), GetIdx(p_2457, 2D));
za_2463 = Call(sphZ_948, V.Undef, GetIdx(p_2457, 0D), GetIdx(p_2457, 1D), GetIdx(p_2457, 2D));
if (GeN(w_2458, 0.998)) {
return new Tup(A_2462, za_2463);
}
return new Tup(Arr(Add(GetIdx(B_2460, 0D), ((V)(((ToNum(GetIdx(A_2462, 0D)) - ToNum(GetIdx(B_2460, 0D))) * ToNum(w_2458))))), Add(GetIdx(B_2460, 1D), ((V)(((ToNum(GetIdx(A_2462, 1D)) - ToNum(GetIdx(B_2460, 1D))) * ToNum(w_2458)))))), Add(zb_2461, ((V)(((ToNum(za_2463) - ToNum(zb_2461)) * ToNum(w_2458))))));
return default;
}, 2, "", true);
SM2_2423 = InvokeC(GetC(K_2415, "mesh", ref _ic[1276]), "map", ref _ic[1277], Fn((V _arrowThis2471, int _argc2464, V row_2470, V _a2467, V _a2468, V _a2469, V[] _rest2465) => {
return InvokeC(row_2470, "map", ref _ic[1275], Fn((V _arrowThis2479, int _argc2472, V v_2478, V _a2475, V _a2476, V _a2477, V[] _rest2473) => {
V q_2480 = default;
V z_2481 = default;
{ Tup _t2482 = CallT(PJ_2422, V.Undef, GetC(v_2478, "p", ref _ic[1272]), GetC(v_2478, "w", ref _ic[1273])).Listed();
q_2480 = _t2482.Get(0);
z_2481 = _t2482.Get(1);
}
return NewObj(3).Put("q", q_2480).Put("z", z_2481).Put("w", GetC(v_2478, "w", ref _ic[1274])).V;
return default;
}, 1, "", true));
}, 1, "", true));
mB_2424 = JsStrBuf.Local("");
mBF_2425 = JsStrBuf.Local("");
mHF_2426 = JsStrBuf.Local("");
{
double r_2483 = 0;
r_2483 = 0D;
while (true) {
if (!((r_2483 < (ToNum(GetC(SM2_2423, "length", ref _ic[1278])) - 1D)))) break;
{
double i_2485 = 0;
i_2485 = 0D;
while (true) {
if (!(Lt(((V)(i_2485)), GetC(GetIdx(SM2_2423, r_2483), "length", ref _ic[1279])))) break;
double i2_2487 = 0;
V c_2488 = default;
V w_2489 = default;
double ar_2490 = 0;
V d_2491 = default;
i2_2487 = ((i_2485 + 1D) % ToNum(GetC(GetIdx(SM2_2423, r_2483), "length", ref _ic[1280])));
c_2488 = Arr(GetIdx(GetIdx(SM2_2423, r_2483), i_2485), GetIdx(GetIdx(SM2_2423, r_2483), i2_2487), GetIdx(GetIdx(SM2_2423, (r_2483 + 1D)), i2_2487), GetIdx(GetIdx(SM2_2423, (r_2483 + 1D)), i_2485));
w_2489 = InvokeC(c_2488, "map", ref _ic[1282], Fn((V _arrowThis2499, int _argc2492, V o_2498, V _a2495, V _a2496, V _a2497, V[] _rest2493) => {
return GetC(o_2498, "q", ref _ic[1281]);
}, 1, "", true));
ar_2490 = 0D;
{
double k_2500 = 0;
k_2500 = 0D;
while (true) {
if (!((k_2500 < 4D))) break;
V A_2502 = default;
V B_2503 = default;
A_2502 = GetIdx(w_2489, k_2500);
B_2503 = GetIdx(w_2489, ((k_2500 + 1D) % 4D));
ar_2490 = (ar_2490 + ((ToNum(GetIdx(A_2502, 0D)) * ToNum(GetIdx(B_2503, 1D))) - (ToNum(GetIdx(B_2503, 0D)) * ToNum(GetIdx(A_2502, 1D)))));
k_2500++;
}
}
if ((ar_2490 < 0D)) {
InvokeC(w_2489, "reverse", ref _ic[1283]);
}
d_2491 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2489, "map", ref _ic[1284], p2s_2418), "join", ref _ic[1285], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetIdx(c_2488, 0D), "z", ref _ic[1286]), GetC(GetIdx(c_2488, 1D), "z", ref _ic[1287])), GetC(GetIdx(c_2488, 2D), "z", ref _ic[1288])), GetC(GetIdx(c_2488, 3D), "z", ref _ic[1289]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetIdx(c_2488, 0D), "w", ref _ic[1290]), GetC(GetIdx(c_2488, 1D), "w", ref _ic[1291])), GetC(GetIdx(c_2488, 2D), "w", ref _ic[1292])), GetC(GetIdx(c_2488, 3D), "w", ref _ic[1293]))) / 4D) > 0.5)) {
mHF_2426.V(d_2491);
} else {
mBF_2425.V(d_2491);
}
} else {
mB_2424.V(d_2491);
}
i_2485++;
}
}
r_2483++;
}
}
LS_2427 = NewObj(3).Put("back", Arr()).Put("bodyF", Arr()).Put("headF", Arr()).V;
cS_2428 = CallT(PJ_2422, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2429 = GetC(K_2415, "tipF", ref _ic[1294]);
InvokeC(GetC(K_2415, "sp", ref _ic[1310]), "forEach", ref _ic[1311], Fn((V _arrowThis2511, int _argc2504, V s_2510, V _a2507, V _a2508, V _a2509, V[] _rest2505) => {
V ou_2512 = default;
V dv_2513 = default;
V dl_2514 = default;
double ln_2515 = 0;
V tip_2516 = default;
V A_2517 = default;
V zr_2518 = default;
V Tt_2519 = default;
V zt_2520 = default;
double k_2521 = 0;
double vx_2522 = 0;
double vy_2523 = 0;
double L_2524 = 0;
double nx_2525 = 0;
double ny_2526 = 0;
V w_2527 = default;
double wob_2528 = 0;
V T_2529 = default;
V B1_2530 = default;
V B2_2531 = default;
V d_2532 = default;
V dt_2533 = default;
ou_2512 = Add(GetIdx(LA_2420, 0D), ((V)((ToNum(GetC(s_2510, "rim", ref _ic[1295])) * (1D - br_2419)))));
dv_2513 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1298], Fn((V _arrowThis2541, int _argc2534, V j_2540, V _a2537, V _a2538, V _a2539, V[] _rest2535) => {
return Add(((V)(((ToNum(GetK(GetC(s_2510, "n", ref _ic[1296]), j_2540)) * ToNum(ou_2512)) + (ToNum(GetK(GetC(s_2510, "e", ref _ic[1297]), j_2540)) * ToNum(GetIdx(LA_2420, 1D)))))), (SEqN(j_2540, 1D) ? GetIdx(LA_2420, 2D) : ((V)(0D))));
}, 1, "", true));
dl_2514 = (((V)(Hypot(ToNum(GetIdx(dv_2513, 0D)), ToNum(GetIdx(dv_2513, 1D)), ToNum(GetIdx(dv_2513, 2D))))) is var _t2542 && Truthy(_t2542) ? _t2542 : ((V)(1D)));
ln_2515 = ((ToNum(GetC(s_2510, "len", ref _ic[1299])) * gl_2421) / ToNum(dl_2514));
tip_2516 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1301], Fn((V _arrowThis2550, int _argc2543, V j_2549, V _a2546, V _a2547, V _a2548, V[] _rest2544) => {
return Add(GetK(GetC(s_2510, "r", ref _ic[1300]), j_2549), ((V)((ToNum(GetK(dv_2513, j_2549)) * ln_2515))));
}, 1, "", true));
{ Tup _t2551 = CallT(PJ_2422, V.Undef, GetC(s_2510, "r", ref _ic[1302]), GetC(s_2510, "o", ref _ic[1303])).Listed();
A_2517 = _t2551.Get(0);
zr_2518 = _t2551.Get(1);
}
{ Tup _t2552 = CallT(PJ_2422, V.Undef, tip_2516, GetC(s_2510, "o", ref _ic[1304])).Listed();
Tt_2519 = _t2552.Get(0);
zt_2520 = _t2552.Get(1);
}
k_2521 = (ToNum(GetC(s_2510, "len", ref _ic[1305])) / 10D);
vx_2522 = (ToNum(GetIdx(Tt_2519, 0D)) - ToNum(GetIdx(A_2517, 0D)));
vy_2523 = (ToNum(GetIdx(Tt_2519, 1D)) - ToNum(GetIdx(A_2517, 1D)));
L_2524 = Hypot(vx_2522, vy_2523);
if ((L_2524 < 1.2)) {
double ox_2553 = 0;
double oy_2554 = 0;
V ol_2555 = default;
ox_2553 = (ToNum(GetIdx(A_2517, 0D)) - ToNum(GetIdx(cS_2428, 0D)));
oy_2554 = (ToNum(GetIdx(A_2517, 1D)) - ToNum(GetIdx(cS_2428, 1D)));
ol_2555 = (((V)(Hypot(ox_2553, oy_2554))) is var _t2556 && Truthy(_t2556) ? _t2556 : ((V)(1D)));
vx_2522 = ((ox_2553 / ToNum(ol_2555)) * 1.2);
vy_2523 = ((oy_2554 / ToNum(ol_2555)) * 1.2);
L_2524 = 1.2;
}
nx_2525 = ((-vy_2523) / L_2524);
ny_2526 = (vx_2522 / L_2524);
w_2527 = GetC(s_2510, "w", ref _ic[1306]);
wob_2528 = ((FdLibm.Sin(((ToNum(now_901) / 520D) + (ToNum(GetC(s_2510, "i", ref _ic[1307])) * 1.7))) * 0.2) * k_2521);
T_2529 = Arr(Add(Add(Add(GetIdx(A_2517, 0D), ((V)(vx_2522))), ((V)(((ToNum(ed_2416) * 0.3) * k_2521)))), ((V)((nx_2525 * wob_2528)))), ((V)(((ToNum(Add(GetIdx(A_2517, 1D), ((V)(vy_2523)))) - ((ToNum(ld_2417) * 0.25) * k_2521)) + (ny_2526 * wob_2528)))));
B1_2530 = Arr(Add(GetIdx(A_2517, 0D), ((V)((nx_2525 * ToNum(w_2527))))), Add(GetIdx(A_2517, 1D), ((V)((ny_2526 * ToNum(w_2527))))));
B2_2531 = Arr(((V)((ToNum(GetIdx(A_2517, 0D)) - (nx_2525 * ToNum(w_2527))))), ((V)((ToNum(GetIdx(A_2517, 1D)) - (ny_2526 * ToNum(w_2527))))));
d_2532 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2418, V.Undef, B1_2530)).S(" L").V(Call(p2s_2418, V.Undef, T_2529)).S(" L").V(Call(p2s_2418, V.Undef, B2_2531)).End()));
dt_2533 = ((V)((Truthy(f_2429) ? JsStrBuf.Begin().S("M").V(Call(p2s_2418, V.Undef, Arr(Add(GetIdx(B1_2530, 0D), ((V)(((ToNum(GetIdx(T_2529, 0D)) - ToNum(GetIdx(B1_2530, 0D))) * ToNum(f_2429))))), Add(GetIdx(B1_2530, 1D), ((V)(((ToNum(GetIdx(T_2529, 1D)) - ToNum(GetIdx(B1_2530, 1D))) * ToNum(f_2429)))))))).S(" L").V(Call(p2s_2418, V.Undef, T_2529)).S(" L").V(Call(p2s_2418, V.Undef, Arr(Add(GetIdx(B2_2531, 0D), ((V)(((ToNum(GetIdx(T_2529, 0D)) - ToNum(GetIdx(B2_2531, 0D))) * ToNum(f_2429))))), Add(GetIdx(B2_2531, 1D), ((V)(((ToNum(GetIdx(T_2529, 1D)) - ToNum(GetIdx(B2_2531, 1D))) * ToNum(f_2429)))))))).S("Z").End() : "")));
InvokeC(GetK(LS_2427, ((V)((GtN(zr_2518, (-1.5)) ? (GtN(GetC(s_2510, "o", ref _ic[1308]), 0.5) ? "headF" : "bodyF") : "back")))), "push", ref _ic[1309], Arr(((V)((ToNum(Add(zr_2518, zt_2520)) / 2D))), d_2532, dt_2533));
return default;
}, 1, "", true));
put_2430 = Fn((V _arrowThis2565, int _argc2557, V pool_2563, V list_2564, V _a2561, V _a2562, V[] _rest2558) => {
InvokeC(list_2564, "sort", ref _ic[1312], Fn((V _arrowThis2574, int _argc2566, V a_2572, V b_2573, V _a2570, V _a2571, V[] _rest2567) => {
return ((V)((ToNum(GetIdx(a_2572, 0D)) - ToNum(GetIdx(b_2573, 0D)))));
}, 2, "", true));
InvokeC(pool_2563, "forEach", ref _ic[1317], Fn((V _arrowThis2583, int _argc2575, V el_2581, V i_2582, V _a2579, V _a2580, V[] _rest2576) => {
V v_2584 = default;
V d_2585 = default;
V dt_2586 = default;
v_2584 = GetK(list_2564, i_2582);
d_2585 = (Truthy(v_2584) ? GetIdx(v_2584, 1D) : ((V)("")));
dt_2586 = (Truthy(v_2584) ? GetIdx(v_2584, 2D) : ((V)("")));
if (!SEq(GetC(el_2581, "_d", ref _ic[1313]), d_2585)) {
Set(el_2581, "_d", d_2585);
Call(set_961, V.Undef, GetC(el_2581, "firstChild", ref _ic[1314]), ((V)("d")), d_2585);
}
if (!SEq(GetC(el_2581, "_t", ref _ic[1315]), dt_2586)) {
Set(el_2581, "_t", dt_2586);
Call(set_961, V.Undef, GetC(el_2581, "lastChild", ref _ic[1316]), ((V)("d")), dt_2586);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2430, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1318]), "back", ref _ic[1319]), GetC(LS_2427, "back", ref _ic[1320]));
Call(put_2430, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1321]), "bodyF", ref _ic[1322]), GetC(LS_2427, "bodyF", ref _ic[1323]));
Call(put_2430, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1324]), "headF", ref _ic[1325]), GetC(LS_2427, "headF", ref _ic[1326]));
Call(set_961, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1327]), "mB", ref _ic[1328]), ((V)("d")), ((V)(mB_2424.Str)));
Call(set_961, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1329]), "mBF", ref _ic[1330]), ((V)("d")), ((V)(mBF_2425.Str)));
Call(set_961, V.Undef, GetC(GetC(E_904, "coat", ref _ic[1331]), "mHF", ref _ic[1332]), ((V)("d")), ((V)(mHF_2426.Str)));
} else {
if (Truthy(GetC(E_904, "hog", ref _ic[1333]))) {
V K_2587 = default;
V ed_2588 = default;
V ld_2589 = default;
double grow_2590 = 0;
V BX0_2591 = default;
V BY0_2592 = default;
V BW0_2593 = default;
V BH0_2594 = default;
double BZ_2595 = 0;
V hw_2596 = default;
double dyw_2597 = 0;
V rot_2598 = default;
V fac_2599 = default;
V p2s_2600 = default;
V W2_2601 = default;
V surf_2602 = default;
V S_2603 = default;
V na_2604 = default;
JsStrBuf dB_2605 = null;
JsStrBuf dF_2606 = null;
V LS_2607 = default;
V put_2608 = default;
K_2587 = GetC(R_903, "hog", ref _ic[1334]);
ed_2588 = (GetC(I_899, "ed", ref _ic[1335]) is var _t2609 && Truthy(_t2609) ? _t2609 : ((V)(0D)));
ld_2589 = (GetC(I_899, "ld", ref _ic[1336]) is var _t2610 && Truthy(_t2610) ? _t2610 : ((V)(0D)));
grow_2590 = ((1D + (H374(ToNum(GetC(P_900, "wide", ref _ic[1337])), 0D, 1D) * 0.2)) + (Max(0D, sq_933) * 0.15));
{ V _t2611 = GetC(D_902, "body", ref _ic[1338]);
{ V _t2612 = ListOf(_t2611);
{ V _t2613 = GetIdx(_t2612, 0D);
BX0_2591 = _t2613; }
{ V _t2614 = GetIdx(_t2612, 1D);
BY0_2592 = _t2614; }
{ V _t2615 = GetIdx(_t2612, 2D);
BW0_2593 = _t2615; }
{ V _t2616 = GetIdx(_t2612, 3D);
BH0_2594 = _t2616; }
} }
BZ_2595 = (ToNum(BW0_2593) * 0.75);
hw_2596 = Fn((V _arrowThis2624, int _argc2617, V p_2623, V _a2620, V _a2621, V _a2622, V[] _rest2618) => {
return ((V)((H372(((60D - ToNum(GetIdx(p_2623, 1D))) / 18D)) * H372((ToNum(Add(GetIdx(p_2623, 2D), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2597 = (yh_917 - yb_916);
rot_2598 = FnTup((V _arrowThis2633, int _argc2625, V p_2631, V w_2632, V _a2629, V _a2630, V[] _rest2626) => {
double a_2634 = 0;
double c_2635 = 0;
double s_2636 = 0;
double x_2637 = 0;
V y_2638 = default;
double z_2639 = 0;
if (!(Truthy(w_2632))) {
return new Tup(((V)(((50D + ((ToNum(GetIdx(p_2631, 0D)) - 50D) * cyb_922)) + (ToNum(GetIdx(p_2631, 2D)) * syb_923)))), GetIdx(p_2631, 1D), ((V)((((-(ToNum(GetIdx(p_2631, 0D)) - 50D)) * syb_923) + (ToNum(GetIdx(p_2631, 2D)) * cyb_922)))));
}
a_2634 = (yb_916 + (dyw_2597 * ToNum(w_2632)));
c_2635 = FdLibm.Cos(a_2634);
s_2636 = FdLibm.Sin(a_2634);
x_2637 = ((50D + ((ToNum(GetIdx(p_2631, 0D)) - 50D) * c_2635)) + (ToNum(GetIdx(p_2631, 2D)) * s_2636));
y_2638 = GetIdx(p_2631, 1D);
z_2639 = (((-(ToNum(GetIdx(p_2631, 0D)) - 50D)) * s_2636) + (ToNum(GetIdx(p_2631, 2D)) * c_2635));
if (NumTruthy(ph_921)) {
double pa_2640 = 0;
double cc_2641 = 0;
double ss_2642 = 0;
double dy_2643 = 0;
pa_2640 = (ph_921 * ToNum(w_2632));
cc_2641 = FdLibm.Cos(pa_2640);
ss_2642 = FdLibm.Sin(pa_2640);
dy_2643 = (ToNum(y_2638) - ToNum(HY_908));
y_2638 = ((V)((ToNum(Add(HY_908, ((V)((dy_2643 * cc_2641))))) - (z_2639 * ss_2642))));
z_2639 = ((dy_2643 * ss_2642) + (z_2639 * cc_2641));
}
return new Tup(((V)(x_2637)), y_2638, ((V)(z_2639)));
return default;
}, 2, "", true);
fac_2599 = Fn((V _arrowThis2652, int _argc2644, V n_2650, V w_2651, V _a2648, V _a2649, V[] _rest2645) => {
double a_2653 = 0;
if (!(Truthy(w_2651))) {
return ((V)((((-ToNum(GetIdx(n_2650, 0D))) * syb_923) + (ToNum(GetIdx(n_2650, 2D)) * cyb_922))));
}
a_2653 = (yb_916 + (dyw_2597 * ToNum(w_2651)));
return ((V)((((-ToNum(GetIdx(n_2650, 0D))) * FdLibm.Sin(a_2653)) + (ToNum(GetIdx(n_2650, 2D)) * FdLibm.Cos(a_2653)))));
return default;
}, 2, "", true);
p2s_2600 = Fn((V _arrowThis2661, int _argc2654, V q_2660, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
return ((V)(JsStrBuf.Begin().N(H378(ToNum(GetIdx(q_2660, 0D)))).S(" ").N(H378(ToNum(GetIdx(q_2660, 1D)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2587, "GW", ref _ic[1339])))) {
Set(K_2587, "GW", InvokeC(GetC(K_2587, "G", ref _ic[1341]), "map", ref _ic[1342], Fn((V _arrowThis2669, int _argc2662, V row_2668, V _a2665, V _a2666, V _a2667, V[] _rest2663) => {
return InvokeC(row_2668, "map", ref _ic[1340], hw_2596);
}, 1, "", true)));
InvokeC(GetC(K_2587, "sp", ref _ic[1349]), "forEach", ref _ic[1350], Fn((V _arrowThis2677, int _argc2670, V s_2676, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
Set(s_2676, "hw", Call(hw_2596, V.Undef, Arr(((V)((ToNum(Add(GetIdx(GetC(s_2676, "b1", ref _ic[1343]), 0D), GetIdx(GetC(s_2676, "b2", ref _ic[1344]), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetC(s_2676, "b1", ref _ic[1345]), 1D), GetIdx(GetC(s_2676, "b2", ref _ic[1346]), 1D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetC(s_2676, "b1", ref _ic[1347]), 2D), GetIdx(GetC(s_2676, "b2", ref _ic[1348]), 2D))) / 2D))))));
return default;
}, 1, "", true));
}
W2_2601 = FnTup((V _arrowThis2686, int _argc2678, V X_2684, V Y_2685, V _a2682, V _a2683, V[] _rest2679) => {
double w_2687 = 0;
V a_2688 = default;
Tup b_2689 = default;
w_2687 = H372(((ToNum(NY_915) - ToNum(Y_2685)) / 12D));
if ((w_2687 <= 0D)) {
return CallT(glob_939, V.Undef, X_2684, Y_2685);
}
a_2688 = Call(headT_945, V.Undef, X_2684, Y_2685);
if ((w_2687 >= 1D)) {
return Tup.Of(a_2688);
}
b_2689 = CallT(glob_939, V.Undef, X_2684, Y_2685);
return new Tup(Add(b_2689.Get(0), ((V)(((ToNum(GetIdx(a_2688, 0D)) - ToNum(b_2689.Get(0))) * w_2687)))), Add(b_2689.Get(1), ((V)(((ToNum(GetIdx(a_2688, 1D)) - ToNum(b_2689.Get(1))) * w_2687)))));
return default;
}, 2, "", true);
surf_2602 = Fn((V _arrowThis2698, int _argc2690, V X_2696, V Y_2697, V _a2694, V _a2695, V[] _rest2691) => {
double a_2699 = 0;
double b_2700 = 0;
a_2699 = ((1D - Pow(((ToNum(X_2696) - ToNum(HX_907)) / ToNum(SR_910)), 2D)) - Pow(((ToNum(Y_2697) - ToNum(HY_908)) / ToNum(SRY_912)), 2D));
b_2700 = ((1D - Pow(((ToNum(X_2696) - ToNum(BX0_2591)) / ToNum(BW0_2593)), 2D)) - Pow(((ToNum(Y_2697) - ToNum(BY0_2592)) / ToNum(BH0_2594)), 2D));
return ((V)(Max(((a_2699 > 0D) ? (ToNum(SR_910) * System.Math.Sqrt(a_2699)) : (-1000000000D)), ((b_2700 > 0D) ? (BZ_2595 * System.Math.Sqrt(b_2700)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2603 = InvokeC(GetC(K_2587, "G", ref _ic[1353]), "map", ref _ic[1354], Fn((V _arrowThis2709, int _argc2701, V row_2707, V j_2708, V _a2705, V _a2706, V[] _rest2702) => {
return InvokeC(row_2707, "map", ref _ic[1352], Fn((V _arrowThis2718, int _argc2710, V p_2716, V i_2717, V _a2714, V _a2715, V[] _rest2711) => {
V q_2719 = default;
q_2719 = Call(rot_2598, V.Undef, p_2716, GetK(GetK(GetC(K_2587, "GW", ref _ic[1351]), j_2708), i_2717));
return NewObj(2).Put("q", q_2719).Put("w", Call(W2_2601, V.Undef, GetIdx(q_2719, 0D), GetIdx(q_2719, 1D))).V;
return default;
}, 2, "", true));
}, 2, "", true));
na_2604 = GetC(GetC(K_2587, "A", ref _ic[1355]), "length", ref _ic[1356]);
dB_2605 = JsStrBuf.Local("");
dF_2606 = JsStrBuf.Local("");
{
double j_2720 = 0;
j_2720 = 0D;
while (true) {
if (!((j_2720 < (ToNum(GetC(GetC(K_2587, "B", ref _ic[1357]), "length", ref _ic[1358])) - 1D)))) break;
{
double i_2722 = 0;
i_2722 = 0D;
while (true) {
if (!(Lt(((V)(i_2722)), na_2604))) break;
double i2_2724 = 0;
V c_2725 = default;
V w_2726 = default;
double ar_2727 = 0;
V d_2728 = default;
i2_2724 = ((i_2722 + 1D) % ToNum(na_2604));
c_2725 = Arr(GetIdx(GetIdx(S_2603, j_2720), i_2722), GetIdx(GetIdx(S_2603, j_2720), i2_2724), GetIdx(GetIdx(S_2603, (j_2720 + 1D)), i2_2724), GetIdx(GetIdx(S_2603, (j_2720 + 1D)), i_2722));
w_2726 = InvokeC(c_2725, "map", ref _ic[1360], Fn((V _arrowThis2736, int _argc2729, V o_2735, V _a2732, V _a2733, V _a2734, V[] _rest2730) => {
return GetC(o_2735, "w", ref _ic[1359]);
}, 1, "", true));
ar_2727 = 0D;
{
double k_2737 = 0;
k_2737 = 0D;
while (true) {
if (!((k_2737 < 4D))) break;
V a_2739 = default;
V b_2740 = default;
a_2739 = GetIdx(w_2726, k_2737);
b_2740 = GetIdx(w_2726, ((k_2737 + 1D) % 4D));
ar_2727 = (ar_2727 + ((ToNum(GetIdx(a_2739, 0D)) * ToNum(GetIdx(b_2740, 1D))) - (ToNum(GetIdx(b_2740, 0D)) * ToNum(GetIdx(a_2739, 1D)))));
k_2737++;
}
}
if ((ar_2727 < 0D)) {
InvokeC(w_2726, "reverse", ref _ic[1361]);
}
d_2728 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2726, "map", ref _ic[1362], p2s_2600), "join", ref _ic[1363], ((V)(" L")))).S("Z").End()));
dB_2605.V(d_2728);
if (GtN(Call(fac_2599, V.Undef, GetIdx(GetIdx(GetC(K_2587, "QN", ref _ic[1364]), j_2720), i_2722), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2587, "GW", ref _ic[1365]), j_2720), i_2722), GetIdx(GetIdx(GetC(K_2587, "GW", ref _ic[1366]), (j_2720 + 1D)), ((i_2722 + 1D) % ToNum(na_2604))))) / 2D)))), 0.02)) {
double mx_2741 = 0;
double my_2742 = 0;
double mz_2743 = 0;
mx_2741 = (ToNum(Add(GetIdx(GetC(GetIdx(c_2725, 0D), "q", ref _ic[1367]), 0D), GetIdx(GetC(GetIdx(c_2725, 2D), "q", ref _ic[1368]), 0D))) / 2D);
my_2742 = (ToNum(Add(GetIdx(GetC(GetIdx(c_2725, 0D), "q", ref _ic[1369]), 1D), GetIdx(GetC(GetIdx(c_2725, 2D), "q", ref _ic[1370]), 1D))) / 2D);
mz_2743 = (ToNum(Add(Add(Add(GetIdx(GetC(GetIdx(c_2725, 0D), "q", ref _ic[1371]), 2D), GetIdx(GetC(GetIdx(c_2725, 1D), "q", ref _ic[1372]), 2D)), GetIdx(GetC(GetIdx(c_2725, 2D), "q", ref _ic[1373]), 2D)), GetIdx(GetC(GetIdx(c_2725, 3D), "q", ref _ic[1374]), 2D))) / 4D);
if ((mz_2743 > (ToNum(Call(surf_2602, V.Undef, ((V)(mx_2741)), ((V)(my_2742)))) - 1.5))) {
dF_2606.V(d_2728);
}
}
i_2722++;
}
}
j_2720++;
}
}
LS_2607 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2587, "sp", ref _ic[1395]), "forEach", ref _ic[1396], Fn((V _arrowThis2751, int _argc2744, V s_2750, V _a2747, V _a2748, V _a2749, V[] _rest2745) => {
V bc_2752 = default;
V t3_2753 = default;
Tup q1_2754 = default;
Tup q2_2755 = default;
Tup qt_2756 = default;
V f_2757 = default;
double k_2758 = 0;
double wob_2759 = 0;
V A1_2760 = default;
V A2_2761 = default;
Tup At_2762 = default;
double tx_2763 = 0;
double ty_2764 = 0;
V tl_2765 = default;
V Tp_2766 = default;
double vis_2767 = 0;
Tup qc_2768 = default;
V front_2769 = default;
bc_2752 = Arr(((V)((ToNum(Add(GetIdx(GetC(s_2750, "b1", ref _ic[1375]), 0D), GetIdx(GetC(s_2750, "b2", ref _ic[1376]), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetC(s_2750, "b1", ref _ic[1377]), 1D), GetIdx(GetC(s_2750, "b2", ref _ic[1378]), 1D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetC(s_2750, "b1", ref _ic[1379]), 2D), GetIdx(GetC(s_2750, "b2", ref _ic[1380]), 2D))) / 2D))));
t3_2753 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1382], Fn((V _arrowThis2777, int _argc2770, V k_2776, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
return Add(GetK(bc_2752, k_2776), ((V)(((ToNum(GetK(GetC(s_2750, "t", ref _ic[1381]), k_2776)) - ToNum(GetK(bc_2752, k_2776))) * grow_2590))));
}, 1, "", true));
q1_2754 = CallT(rot_2598, V.Undef, GetC(s_2750, "b1", ref _ic[1383]), GetC(s_2750, "hw", ref _ic[1384]));
q2_2755 = CallT(rot_2598, V.Undef, GetC(s_2750, "b2", ref _ic[1385]), GetC(s_2750, "hw", ref _ic[1386]));
qt_2756 = CallT(rot_2598, V.Undef, t3_2753, GetC(s_2750, "hw", ref _ic[1387]));
f_2757 = Call(fac_2599, V.Undef, GetC(s_2750, "n", ref _ic[1388]), GetC(s_2750, "hw", ref _ic[1389]));
k_2758 = (ToNum(GetC(s_2750, "len", ref _ic[1390])) / 10D);
wob_2759 = ((FdLibm.Sin(((ToNum(now_901) / 520D) + (ToNum(GetC(s_2750, "i", ref _ic[1391])) * 1.7))) * 0.25) * k_2758);
A1_2760 = Call(W2_2601, V.Undef, q1_2754.Get(0), q1_2754.Get(1));
A2_2761 = Call(W2_2601, V.Undef, q2_2755.Get(0), q2_2755.Get(1));
At_2762 = CallT(W2_2601, V.Undef, qt_2756.Get(0), qt_2756.Get(1));
{
double mx_2778 = 0;
double my_2779 = 0;
double ax_2780 = 0;
double ay_2781 = 0;
V al_2782 = default;
double px_2783 = 0;
double py_2784 = 0;
double hx_2785 = 0;
double hy_2786 = 0;
double dp_2787 = 0;
double need_2788 = 0;
mx_2778 = (ToNum(Add(GetIdx(A1_2760, 0D), GetIdx(A2_2761, 0D))) / 2D);
my_2779 = (ToNum(Add(GetIdx(A1_2760, 1D), GetIdx(A2_2761, 1D))) / 2D);
ax_2780 = (ToNum(At_2762.Get(0)) - mx_2778);
ay_2781 = (ToNum(At_2762.Get(1)) - my_2779);
al_2782 = (((V)(Hypot(ax_2780, ay_2781))) is var _t2789 && Truthy(_t2789) ? _t2789 : ((V)(1D)));
px_2783 = ((-ay_2781) / ToNum(al_2782));
py_2784 = (ax_2780 / ToNum(al_2782));
hx_2785 = ((ToNum(GetIdx(A2_2761, 0D)) - ToNum(GetIdx(A1_2760, 0D))) / 2D);
hy_2786 = ((ToNum(GetIdx(A2_2761, 1D)) - ToNum(GetIdx(A1_2760, 1D))) / 2D);
dp_2787 = ((hx_2785 * px_2783) + (hy_2786 * py_2784));
need_2788 = ((ToNum(GetC(s_2750, "w", ref _ic[1392])) * 0.8) - System.Math.Abs(dp_2787));
if ((need_2788 > 0D)) {
double sg_2790 = 0;
double nx_2791 = 0;
double ny_2792 = 0;
sg_2790 = ((dp_2787 < 0D) ? (-1D) : 1D);
nx_2791 = (hx_2785 + ((px_2783 * need_2788) * sg_2790));
ny_2792 = (hy_2786 + ((py_2784 * need_2788) * sg_2790));
A1_2760 = Arr(((V)((mx_2778 - nx_2791))), ((V)((my_2779 - ny_2792))));
A2_2761 = Arr(((V)((mx_2778 + nx_2791))), ((V)((my_2779 + ny_2792))));
}
}
tx_2763 = (ToNum(GetIdx(A2_2761, 0D)) - ToNum(GetIdx(A1_2760, 0D)));
ty_2764 = (ToNum(GetIdx(A2_2761, 1D)) - ToNum(GetIdx(A1_2760, 1D)));
tl_2765 = (((V)(Hypot(tx_2763, ty_2764))) is var _t2793 && Truthy(_t2793) ? _t2793 : ((V)(1D)));
Tp_2766 = Arr(Add(Add(At_2762.Get(0), ((V)(((ToNum(ed_2588) * 0.35) * k_2758)))), ((V)(((tx_2763 / ToNum(tl_2765)) * wob_2759)))), ((V)(((ToNum(At_2762.Get(1)) - ((ToNum(ld_2589) * 0.3) * k_2758)) + ((ty_2764 / ToNum(tl_2765)) * wob_2759)))));
vis_2767 = (System.Math.Abs((((ToNum(GetIdx(Tp_2766, 0D)) - ToNum(GetIdx(A1_2760, 0D))) * ty_2764) - ((ToNum(GetIdx(Tp_2766, 1D)) - ToNum(GetIdx(A1_2760, 1D))) * tx_2763))) / (ToNum(tl_2765) * Max(1D, (ToNum(GetC(s_2750, "len", ref _ic[1393])) * grow_2590))));
qc_2768 = new Tup(((V)((ToNum(Add(q1_2754.Get(0), q2_2755.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2754.Get(1), q2_2755.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2754.Get(2), q2_2755.Get(2))) / 2D))));
front_2769 = ((GtN(f_2757, 0.1) && GtN(qc_2768.Get(2), (ToNum(Call(surf_2602, V.Undef, qc_2768.Get(0), qc_2768.Get(1))) - 1.5))) ? V.True : V.False);
InvokeC(GetIdx(LS_2607, (Truthy(front_2769) ? 2D : (LtN(f_2757, (-0.01)) ? 0D : 1D))), "push", ref _ic[1394], Arr(((V)((ToNum(Add(qc_2768.Get(2), qt_2756.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2600, V.Undef, A1_2760)).S(" L").V(Call(p2s_2600, V.Undef, Tp_2766)).S(" L").V(Call(p2s_2600, V.Undef, A2_2761)).End())), ((V)(H378(H372((vis_2767 * 3D)))))));
return default;
}, 1, "", true));
put_2608 = Fn((V _arrowThis2802, int _argc2794, V pool_2800, V list_2801, V _a2798, V _a2799, V[] _rest2795) => {
InvokeC(list_2801, "sort", ref _ic[1397], Fn((V _arrowThis2811, int _argc2803, V a_2809, V b_2810, V _a2807, V _a2808, V[] _rest2804) => {
return ((V)((ToNum(GetIdx(a_2809, 0D)) - ToNum(GetIdx(b_2810, 0D)))));
}, 2, "", true));
InvokeC(pool_2800, "forEach", ref _ic[1400], Fn((V _arrowThis2820, int _argc2812, V el_2818, V i_2819, V _a2816, V _a2817, V[] _rest2813) => {
V v_2821 = default;
V d_2822 = default;
V o_2823 = default;
v_2821 = GetK(list_2801, i_2819);
d_2822 = (Truthy(v_2821) ? GetIdx(v_2821, 1D) : ((V)("")));
o_2823 = (Truthy(v_2821) ? GetIdx(v_2821, 2D) : ((V)(1D)));
if (!SEq(GetC(el_2818, "_d", ref _ic[1398]), d_2822)) {
Set(el_2818, "_d", d_2822);
Call(set_961, V.Undef, el_2818, ((V)("d")), d_2822);
}
if (!SEq(GetC(el_2818, "_o", ref _ic[1399]), o_2823)) {
Set(el_2818, "_o", o_2823);
Call(set_961, V.Undef, el_2818, ((V)("stroke-opacity")), o_2823);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2608, V.Undef, GetC(GetC(E_904, "hog", ref _ic[1401]), "pre", ref _ic[1402]), GetIdx(LS_2607, 0D));
Call(put_2608, V.Undef, GetC(GetC(E_904, "hog", ref _ic[1403]), "post", ref _ic[1404]), GetIdx(LS_2607, 1D));
Call(put_2608, V.Undef, GetC(GetC(E_904, "hog", ref _ic[1405]), "fs", ref _ic[1406]), GetIdx(LS_2607, 2D));
Call(set_961, V.Undef, GetC(GetC(E_904, "hog", ref _ic[1407]), "domeB", ref _ic[1408]), ((V)("d")), ((V)(dB_2605.Str)));
Call(set_961, V.Undef, GetC(GetC(E_904, "hog", ref _ic[1409]), "domeF", ref _ic[1410]), ((V)("d")), ((V)(dF_2606.Str)));
} else {
if (Truthy((GetC(E_904, "mane", ref _ic[1411]) is var _t2824 && !Truthy(_t2824) ? _t2824 : GetC(R_903, "spk", ref _ic[1412])))) {
V K_2825 = default;
V cx0_2826 = default;
V cy0_2827 = default;
double grow_2828 = 0;
V tris_2829 = default;
double cY_2830 = 0;
double sY_2831 = 0;
V rot_2832 = default;
V pth_2833 = default;
K_2825 = GetC(R_903, "spk", ref _ic[1413]);
{ V _t2834 = GetC(K_2825, "C", ref _ic[1414]);
{ V _t2835 = ListOf(_t2834);
{ V _t2836 = GetIdx(_t2835, 0D);
cx0_2826 = _t2836; }
{ V _t2837 = GetIdx(_t2835, 1D);
cy0_2827 = _t2837; }
} }
grow_2828 = (1D + (H374(ToNum(GetC(P_900, "wide", ref _ic[1415])), 0D, 1D) * 0.12));
tris_2829 = Arr();
cY_2830 = FdLibm.Cos(yh_917);
sY_2831 = FdLibm.Sin(yh_917);
rot_2832 = FnTup((V _arrowThis2845, int _argc2838, V v_2844, V _a2841, V _a2842, V _a2843, V[] _rest2839) => {
double x1_2846 = 0;
double z0_2847 = 0;
x1_2846 = ((ToNum(GetIdx(v_2844, 0D)) * cY_2830) + (ToNum(GetIdx(v_2844, 2D)) * sY_2831));
z0_2847 = (((-ToNum(GetIdx(v_2844, 0D))) * sY_2831) + (ToNum(GetIdx(v_2844, 2D)) * cY_2830));
return new Tup(((V)(x1_2846)), ((V)(((ToNum(GetIdx(v_2844, 1D)) * cp_926) - (z0_2847 * sp_927)))), ((V)(((ToNum(GetIdx(v_2844, 1D)) * sp_927) + (z0_2847 * cp_926)))));
return default;
}, 1, "", true);
{
foreach (V _k2848 in new JsIter(GetC(K_2825, "list", ref _ic[1416]))) {
V q_2849 = default;
q_2849 = _k2848;
double sT_2850 = 0;
double ct2_2851 = 0;
double st2_2852 = 0;
Tup d_2853 = default;
Tup tg_2854 = default;
V pr_2855 = default;
sT_2850 = FdLibm.Sin(ToNum(GetC(q_2849, "th", ref _ic[1417])));
ct2_2851 = FdLibm.Cos(ToNum(GetC(q_2849, "t", ref _ic[1418])));
st2_2852 = FdLibm.Sin(ToNum(GetC(q_2849, "t", ref _ic[1419])));
d_2853 = CallT(rot_2832, V.Undef, Arr(((V)((sT_2850 * ct2_2851))), ((V)((sT_2850 * st2_2852))), ((V)((-FdLibm.Cos(ToNum(GetC(q_2849, "th", ref _ic[1420]))))))));
tg_2854 = CallT(rot_2832, V.Undef, (Truthy(GetC(q_2849, "th", ref _ic[1421])) ? Arr(((V)((-st2_2852))), ((V)(ct2_2851)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_2855 = FnTup((V _arrowThis2864, int _argc2856, V rr_2862, V ww_2863, V _a2860, V _a2861, V[] _rest2857) => {
return CallT(headT_945, V.Undef, Add(Add(cx0_2826, ((V)((ToNum(d_2853.Get(0)) * ToNum(rr_2862))))), ((V)((ToNum(tg_2854.Get(0)) * ToNum(ww_2863))))), Add(Add(cy0_2827, ((V)((ToNum(d_2853.Get(1)) * ToNum(rr_2862))))), ((V)((ToNum(tg_2854.Get(1)) * ToNum(ww_2863))))));
}, 2, "", true);
InvokeC(tris_2829, "push", ref _ic[1427], Arr(d_2853.Get(2), Call(pr_2855, V.Undef, ((V)((ToNum(GetC(K_2825, "rb", ref _ic[1422])) * 0.9))), GetC(K_2825, "w", ref _ic[1423])), Call(pr_2855, V.Undef, ((V)((ToNum(GetC(K_2825, "rt", ref _ic[1424])) * grow_2828))), ((V)(0D))), Call(pr_2855, V.Undef, ((V)((ToNum(GetC(K_2825, "rb", ref _ic[1425])) * 0.9))), ((V)((-ToNum(GetC(K_2825, "w", ref _ic[1426]))))))));
}
}
InvokeC(tris_2829, "sort", ref _ic[1428], Fn((V _arrowThis2873, int _argc2865, V a_2871, V b_2872, V _a2869, V _a2870, V[] _rest2866) => {
return ((V)((ToNum(GetIdx(a_2871, 0D)) - ToNum(GetIdx(b_2872, 0D)))));
}, 2, "", true));
pth_2833 = Fn((V _arrowThis2881, int _argc2874, V L_2880, V _a2877, V _a2878, V _a2879, V[] _rest2875) => {
return InvokeC(InvokeC(L_2880, "map", ref _ic[1429], Fn((V _arrowThis2897, int _argc2882, V _a2884, V _a2885, V _a2886, V _a2887, V[] _rest2883) => {
V z_2890 = default;
V a_2892 = default;
V b_2894 = default;
V c_2896 = default;
{ V _t2888 = ListOf(_a2884);
{ V _t2889 = GetIdx(_t2888, 0D);
z_2890 = _t2889; }
{ V _t2891 = GetIdx(_t2888, 1D);
a_2892 = _t2891; }
{ V _t2893 = GetIdx(_t2888, 2D);
b_2894 = _t2893; }
{ V _t2895 = GetIdx(_t2888, 3D);
c_2896 = _t2895; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H378(ToNum(GetIdx(a_2892, 0D)))).S(" ").N(H378(ToNum(GetIdx(a_2892, 1D)))).S(" L").N(H378(ToNum(GetIdx(b_2894, 0D)))).S(" ").N(H378(ToNum(GetIdx(b_2894, 1D)))).S(" L").N(H378(ToNum(GetIdx(c_2896, 0D)))).S(" ").N(H378(ToNum(GetIdx(c_2896, 1D)))).S("Z").End()));
}, 1, "", true)), "join", ref _ic[1430], ((V)(" ")));
}, 1, "", true);
Call(set_961, V.Undef, GetC(E_904, "mane", ref _ic[1431]), ((V)("d")), Call(pth_2833, V.Undef, InvokeC(tris_2829, "filter", ref _ic[1432], Fn((V _arrowThis2905, int _argc2898, V t_2904, V _a2901, V _a2902, V _a2903, V[] _rest2899) => {
return (LtN(GetIdx(t_2904, 0D), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_904, "maneF", ref _ic[1433]))) {
Call(set_961, V.Undef, GetC(E_904, "maneF", ref _ic[1434]), ((V)("d")), Call(pth_2833, V.Undef, InvokeC(tris_2829, "filter", ref _ic[1435], Fn((V _arrowThis2913, int _argc2906, V t_2912, V _a2909, V _a2910, V _a2911, V[] _rest2907) => {
return (GeN(GetIdx(t_2912, 0D), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_904, "mane", ref _ic[1436]))) {
double k_2914 = 0;
double rp_2915 = 0;
double tt_2916 = 0;
V HC_2917 = default;
V T_2918 = default;
k_2914 = ((1D + (H374(ToNum(GetC(P_900, "wide", ref _ic[1437])), 0D, 1D) * 0.1)) + (Max(0D, sq_933) * 0.05));
rp_2915 = (0.025 + (H374(ToNum(GetC(P_900, "wide", ref _ic[1438])), 0D, 1D) * 0.05));
tt_2916 = (ToNum(now_901) / 260D);
HC_2917 = (GetC(GetC(D_902, "mane", ref _ic[1439]), "c", ref _ic[1440]) is var _t2919 && Truthy(_t2919) ? _t2919 : Arr(HX_907, HY_908));
T_2918 = (SEqS(GetC(GetC(D_902, "mane", ref _ic[1441]), "mode", ref _ic[1442]), "body") ? glob_939 : headT_945);
Call(set_961, V.Undef, GetC(E_904, "mane", ref _ic[1443]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "mane", ref _ic[1444]), FnTup((V _arrowThis2928, int _argc2920, V x_2926, V y_2927, V _a2924, V _a2925, V[] _rest2921) => {
double dx_2929 = 0;
double dy_2930 = 0;
double th_2931 = 0;
double m_2932 = 0;
dx_2929 = (ToNum(x_2926) - ToNum(GetIdx(HC_2917, 0D)));
dy_2930 = (ToNum(y_2927) - ToNum(GetIdx(HC_2917, 1D)));
th_2931 = FdLibm.Atan2(dy_2930, dx_2929);
m_2932 = (k_2914 * (1D + ((rp_2915 * H374(ToNum(GetC(P_900, "wide", ref _ic[1445])), 0D, 1D)) * FdLibm.Sin((th_2931 * 7D)))));
return CallT(T_2918, V.Undef, Add(GetIdx(HC_2917, 0D), ((V)((dx_2929 * m_2932)))), Add(GetIdx(HC_2917, 1D), ((V)((dy_2930 * m_2932)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_904, "hx", ref _ic[1447]) is var _t2942 && Truthy(_t2942) ? _t2942 : Arr()), "forEach", ref _ic[1448], Fn((V _arrowThis2941, int _argc2933, V el_2939, V i_2940, V _a2937, V _a2938, V[] _rest2934) => {
return Call(set_961, V.Undef, el_2939, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_903, "hx", ref _ic[1446]), i_2940), wrapF_951));
}, 2, "", true));
if (Truthy(GetC(GetC(E_904, "crown", ref _ic[1449]), "length", ref _ic[1450]))) {
double ang_2943 = 0;
V bx_2944 = default;
V by_2945 = default;
double c_2946 = 0;
double sn_2947 = 0;
ang_2943 = (((((ToNum(GetC(P_900, "earR", ref _ic[1451])) - ToNum(GetC(P_900, "earL", ref _ic[1452]))) * 0.25) - (ToNum((GetC(I_899, "ed", ref _ic[1453]) is var _t2948 && Truthy(_t2948) ? _t2948 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_900, "htilt", ref _ic[1454])) * 0.3)) * D2R_11);
{ V _t2949 = GetC(D_902, "crownBase", ref _ic[1455]);
{ V _t2950 = ListOf(_t2949);
{ V _t2951 = GetIdx(_t2950, 0D);
bx_2944 = _t2951; }
{ V _t2952 = GetIdx(_t2950, 1D);
by_2945 = _t2952; }
} }
c_2946 = FdLibm.Cos(ang_2943);
sn_2947 = FdLibm.Sin(ang_2943);
InvokeC(GetC(E_904, "crown", ref _ic[1460]), "forEach", ref _ic[1461], Fn((V _arrowThis2961, int _argc2953, V el_2959, V i_2960, V _a2957, V _a2958, V[] _rest2954) => {
return Call(set_961, V.Undef, el_2959, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_903, "crown", ref _ic[1456]), i_2960), FnTup((V _arrowThis2970, int _argc2962, V x_2968, V y_2969, V _a2966, V _a2967, V[] _rest2963) => {
double vx_2971 = 0;
double vy_2972 = 0;
vx_2971 = (ToNum(x_2968) - ToNum(bx_2944));
vy_2972 = (ToNum(y_2969) - ToNum(by_2945));
return CallT(sph_947, V.Undef, ((V)((ToNum(Add(bx_2944, ((V)((vx_2971 * c_2946))))) - (vy_2972 * sn_2947)))), Add(Add(Add(Add(by_2945, ((V)((vx_2971 * sn_2947)))), ((V)((vy_2972 * c_2946)))), ((V)((Min(0D, sq_933) * 2D)))), (GetC(D_902, "crownDy", ref _ic[1457]) is var _t2973 && Truthy(_t2973) ? _t2973 : ((V)(0D)))), (!GetC(D_902, "crownZ", ref _ic[1459]).IsNullish ? GetC(D_902, "crownZ", ref _ic[1458]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetC(GetC(E_904, "pup", ref _ic[1462]), "length", ref _ic[1463]))) {
V pcx_2974 = default;
V pcy_2975 = default;
V pr_2976 = default;
V BX_2977 = default;
V BY_2978 = default;
V BW_2979 = default;
V BH_2980 = default;
double t_2981 = 0;
double pdt_2982 = 0;
double pj_2983 = 0;
double fb_2984 = 0;
double td_2985 = 0;
double tl_2986 = 0;
double ca_2987 = 0;
double sa_2988 = 0;
double sq_2989 = 0;
double bl_2990 = 0;
{ V _t2991 = (GetC(D_902, "pupC", ref _ic[1464]) is var _t2992 && Truthy(_t2992) ? _t2992 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t2993 = ListOf(_t2991);
{ V _t2994 = GetIdx(_t2993, 0D);
pcx_2974 = _t2994; }
{ V _t2995 = GetIdx(_t2993, 1D);
pcy_2975 = _t2995; }
{ V _t2996 = GetIdx(_t2993, 2D);
pr_2976 = _t2996; }
} }
{ V _t2997 = GetC(D_902, "body", ref _ic[1465]);
{ V _t2998 = ListOf(_t2997);
{ V _t2999 = GetIdx(_t2998, 0D);
BX_2977 = _t2999; }
{ V _t3000 = GetIdx(_t2998, 1D);
BY_2978 = _t3000; }
{ V _t3001 = GetIdx(_t2998, 2D);
BW_2979 = _t3001; }
{ V _t3002 = GetIdx(_t2998, 3D);
BH_2980 = _t3002; }
} }
t_2981 = (ToNum(now_901) / 1000D);
pdt_2982 = (Truthy(GetC(I_899, "pjT", ref _ic[1467])) ? Min(0.05, ((ToNum(now_901) - ToNum(GetC(I_899, "pjT", ref _ic[1466]))) / 1000D)) : 0.016);
Set(I_899, "pjT", now_901);
Set(I_899, "pj", Add((GetC(I_899, "pj", ref _ic[1468]) is var _t3003 && Truthy(_t3003) ? _t3003 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _ic[1471], GetC(GetC(I_899, "cur", ref _ic[1469]), "name", ref _ic[1470]))) ? 1D : 0D) - ToNum((GetC(I_899, "pj", ref _ic[1472]) is var _t3004 && Truthy(_t3004) ? _t3004 : ((V)(0D))))) * Min(1D, (pdt_2982 * 5D)))))));
pj_2983 = H372(ToNum(GetC(I_899, "pj", ref _ic[1473])));
fb_2984 = (ToNum(Add(pcy_2975, pr_2976)) - 1D);
td_2985 = ((((FdLibm.Sin((t_2981 * 1.3)) * 6D) * (1D - pj_2983)) + ((FdLibm.Sin(((t_2981 * System.Math.PI) * 2D)) * 9D) * pj_2983)) + (H374(ToNum((GetC(I_899, "ed", ref _ic[1474]) is var _t3005 && Truthy(_t3005) ? _t3005 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_2986 = (td_2985 * D2R_11);
ca_2987 = FdLibm.Cos(tl_2986);
sa_2988 = FdLibm.Sin(tl_2986);
sq_2989 = ((((FdLibm.Sin((t_2981 * 2.6)) * 0.03) * (1D - pj_2983)) - ((H374(ToNum((GetC(P_900, "sq", ref _ic[1475]) is var _t3006 && Truthy(_t3006) ? _t3006 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_2983)) + (H374(ToNum((GetC(I_899, "ld", ref _ic[1476]) is var _t3007 && Truthy(_t3007) ? _t3007 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_2990 = (((ToNum(now_901) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_904, "pup", ref _ic[1507]), "forEach", ref _ic[1508], Fn((V _arrowThis3016, int _argc3008, V el_3014, V i_3015, V _a3012, V _a3013, V[] _rest3009) => {
V h_3017 = default;
double ea_3018 = 0;
double ec_3019 = 0;
double es_3020 = 0;
double cs_3021 = 0;
h_3017 = GetK(GetC(D_902, "pup", ref _ic[1477]), i_3015);
ea_3018 = (Truthy(GetC(h_3017, "ear", ref _ic[1480])) ? ((((-ToNum(GetIdx(GetC(h_3017, "ear", ref _ic[1478]), 2D))) * (((5D + ((FdLibm.Sin(((t_2981 * 2.6) - 0.9)) * 5D) * (1D - pj_2983))) + ((System.Math.Abs(FdLibm.Sin((((t_2981 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_2983)) + (H374(ToNum((GetC(I_899, "ld", ref _ic[1479]) is var _t3022 && Truthy(_t3022) ? _t3022 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_2985 * 0.5) * D2R_11)) : 0D);
ec_3019 = FdLibm.Cos(ea_3018);
es_3020 = FdLibm.Sin(ea_3018);
cs_3021 = (Truthy(GetC(h_3017, "cheek", ref _ic[1481])) ? (1D + (pj_2983 * 0.18)) : 1D);
if (Truthy((((GetC(h_3017, "shine", ref _ic[1482]) is var _t3023 && Truthy(_t3023) ? _t3023 : GetC(h_3017, "mouthLine", ref _ic[1483])) is var _t3024 && Truthy(_t3024) ? _t3024 : GetC(h_3017, "joy", ref _ic[1484])) is var _t3025 && Truthy(_t3025) ? _t3025 : GetC(h_3017, "cheek", ref _ic[1485])))) {
Call(set_961, V.Undef, el_3014, ((V)("opacity")), ((V)(H378((Truthy(GetC(h_3017, "joy", ref _ic[1489])) ? pj_2983 : (Truthy(GetC(h_3017, "cheek", ref _ic[1488])) ? Min(1D, ToNum(Add((GetC(h_3017, "op", ref _ic[1486]) is var _t3026 && Truthy(_t3026) ? _t3026 : ((V)(1D))), ((V)((pj_2983 * 0.4)))))) : (ToNum((GetC(h_3017, "op", ref _ic[1487]) is var _t3027 && Truthy(_t3027) ? _t3027 : ((V)(1D)))) * (1D - pj_2983))))))));
}
Call(set_961, V.Undef, el_3014, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_903, "pup", ref _ic[1490]), i_3015), FnTup((V _arrowThis3036, int _argc3028, V x_3034, V y_3035, V _a3032, V _a3033, V[] _rest3029) => {
double u0_3037 = 0;
double v0_3038 = 0;
double zp_3039 = 0;
double p_3040 = 0;
double q_3041 = 0;
double dx_3042 = 0;
double v_3043 = 0;
double wc_3044 = 0;
double zb_3045 = 0;
if (Truthy(GetC(h_3017, "eye", ref _ic[1491]))) {
double dy_3046 = 0;
dy_3046 = (ToNum(y_3035) - ToNum(GetIdx(GetC(h_3017, "eye", ref _ic[1492]), 1D)));
y_3035 = ((V)(((ToNum(GetIdx(GetC(h_3017, "eye", ref _ic[1493]), 1D)) - (pj_2983 * 0.5)) + (dy_3046 * ((dy_3046 > 0D) ? (bl_2990 * (1D - (1.75 * pj_2983))) : bl_2990)))));
}
if (Truthy(GetC(h_3017, "joy", ref _ic[1494]))) {
y_3035 = Add(GetIdx(GetC(h_3017, "joy", ref _ic[1495]), 1D), ((V)(((ToNum(y_3035) - ToNum(GetIdx(GetC(h_3017, "joy", ref _ic[1496]), 1D))) * Max(0.05, pj_2983)))));
}
if (Truthy(GetC(h_3017, "cheek", ref _ic[1497]))) {
x_3034 = Add(GetIdx(GetC(h_3017, "cheek", ref _ic[1498]), 0D), ((V)(((ToNum(x_3034) - ToNum(GetIdx(GetC(h_3017, "cheek", ref _ic[1499]), 0D))) * cs_3021))));
y_3035 = Add(GetIdx(GetC(h_3017, "cheek", ref _ic[1500]), 1D), ((V)(((ToNum(y_3035) - ToNum(GetIdx(GetC(h_3017, "cheek", ref _ic[1501]), 1D))) * cs_3021))));
}
if (Truthy(GetC(h_3017, "ear", ref _ic[1502]))) {
double p_3047 = 0;
double q_3048 = 0;
p_3047 = (ToNum(x_3034) - ToNum(GetIdx(GetC(h_3017, "ear", ref _ic[1503]), 0D)));
q_3048 = (ToNum(y_3035) - ToNum(GetIdx(GetC(h_3017, "ear", ref _ic[1504]), 1D)));
x_3034 = ((V)((ToNum(Add(GetIdx(GetC(h_3017, "ear", ref _ic[1505]), 0D), ((V)((p_3047 * ec_3019))))) - (q_3048 * es_3020))));
y_3035 = Add(Add(GetIdx(GetC(h_3017, "ear", ref _ic[1506]), 1D), ((V)((p_3047 * es_3020)))), ((V)((q_3048 * ec_3019))));
}
u0_3037 = (ToNum(x_3034) - ToNum(pcx_2974));
v0_3038 = (ToNum(y_3035) - ToNum(pcy_2975));
zp_3039 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3037 * u0_3037) + (v0_3038 * v0_3038)) / (ToNum(pr_2976) * ToNum(pr_2976)))))) * ToNum(pr_2976)) * 0.5);
x_3034 = Add(pcx_2974, ((V)((u0_3037 * (1D - (sq_2989 * 0.5))))));
y_3035 = ((V)((fb_2984 + ((ToNum(y_3035) - fb_2984) * (1D + sq_2989)))));
p_3040 = (ToNum(x_3034) - ToNum(pcx_2974));
q_3041 = (ToNum(y_3035) - fb_2984);
x_3034 = ((V)((ToNum(Add(pcx_2974, ((V)((p_3040 * ca_2987))))) - (q_3041 * sa_2988))));
y_3035 = ((V)(((fb_2984 + (p_3040 * sa_2988)) + (q_3041 * ca_2987))));
dx_3042 = (ToNum(x_3034) - ToNum(BX_2977));
v_3043 = H374(((ToNum(y_3035) - ToNum(BY_2978)) / ToNum(BH_2980)), (-1D), 1D);
wc_3044 = (ToNum(BW_2979) * System.Math.Sqrt((1D - ((v_3043 * v_3043) * 0.36))));
zb_3045 = System.Math.Sqrt(Max(0D, ((wc_3044 * wc_3044) - (dx_3042 * dx_3042))));
return CallT(glob_939, V.Undef, Add(Add(BX_2977, ((V)((dx_3042 * cyb_922)))), ((V)(((zb_3045 + zp_3039) * syb_923)))), y_3035);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_961, V.Undef, GetC(GetC(I_899, "pg", ref _ic[1509]), "pup", ref _ic[1510]), ((V)("opacity")), ((V)(H378(H372(((cyb_922 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_904, "cr", ref _ic[1511]))) {
V C_3049 = default;
V Q_3050 = default;
double N_3051 = 0;
V W_3052 = default;
V ty_3053 = default;
V keys2_3054 = default;
V RB_3055 = default;
V rS_3056 = default;
V pt_3057 = default;
V dep_3058 = default;
V P2_3059 = default;
V hx_3060 = default;
V cD_3061 = default;
V cB_3062 = default;
V cL_3063 = default;
V mix_3064 = default;
V vis_3065 = default;
double k0_3066 = 0;
V run_3067 = default;
V line_3068 = default;
Call(set_961, V.Undef, GetIdx(GetC(GetC(E_904, "cr", ref _ic[1512]), "mk", ref _ic[1513]), 0D), ((V)("d")), InvokeC(GetC(E_904, "body", ref _ic[1514]), "getAttribute", ref _ic[1515], ((V)("d"))));
Call(set_961, V.Undef, GetIdx(GetC(GetC(E_904, "cr", ref _ic[1516]), "mk", ref _ic[1517]), 1D), ((V)("d")), skD_964);
C_3049 = GetC(GetC(D_902, "collar", ref _ic[1518]), "ring", ref _ic[1519]);
Q_3050 = GetC(E_904, "cr", ref _ic[1520]);
N_3051 = 48D;
W_3052 = GetC(C_3049, "w", ref _ic[1521]);
ty_3053 = Fn((V _arrowThis3076, int _argc3069, V t_3075, V _a3072, V _a3073, V _a3074, V[] _rest3070) => {
double c_3077 = 0;
c_3077 = FdLibm.Cos(ToNum(t_3075));
return Add(GetC(C_3049, "ys", ref _ic[1522]), ((V)(((ToNum(((c_3077 >= 0D) ? GetC(C_3049, "af", ref _ic[1523]) : GetC(C_3049, "ab", ref _ic[1524]))) * c_3077) * c_3077))));
return default;
}, 1, "", true);
keys2_3054 = keys_967;
Set(keys2_3054, "collar", ((V)(1.5)));
RB_3055 = GetC(D_902, "body", ref _ic[1525]);
rS_3056 = Fn((V _arrowThis3085, int _argc3078, V y_3084, V _a3081, V _a3082, V _a3083, V[] _rest3079) => {
double a_3086 = 0;
double b_3087 = 0;
a_3086 = ((ToNum(y_3084) - ToNum(HY_908)) / ToNum(SRY_912));
b_3087 = ((ToNum(y_3084) - ToNum(GetIdx(RB_3055, 1D))) / ToNum(GetIdx(RB_3055, 3D)));
return Add(((V)(Max((((a_3086 * a_3086) < 1D) ? (ToNum(SR_910) * System.Math.Sqrt((1D - (a_3086 * a_3086)))) : 0D), (((b_3087 * b_3087) < 1D) ? (ToNum(GetIdx(RB_3055, 2D)) * System.Math.Sqrt((1D - (b_3087 * b_3087)))) : 0D)))), (GetC(C_3049, "pad", ref _ic[1526]) is var _t3088 && Truthy(_t3088) ? _t3088 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3057 = FnTup((V _arrowThis3097, int _argc3089, V t_3095, V dy_3096, V _a3093, V _a3094, V[] _rest3090) => {
V y_3098 = default;
V r_3099 = default;
y_3098 = Add(Call(ty_3053, V.Undef, t_3095), dy_3096);
r_3099 = Call(rS_3056, V.Undef, y_3098);
return CallT(byw_959, V.Undef, ((V)((50D + (ToNum(r_3099) * FdLibm.Sin(ToNum(t_3095)))))), y_3098, ((V)((ToNum(r_3099) * FdLibm.Cos(ToNum(t_3095))))));
return default;
}, 2, "", true);
dep_3058 = Fn((V _arrowThis3107, int _argc3100, V t_3106, V _a3103, V _a3104, V _a3105, V[] _rest3101) => {
return ((V)(((((-ToNum(GetC(C_3049, "rx", ref _ic[1527]))) * FdLibm.Sin(ToNum(t_3106))) * syb_923) + ((ToNum(GetC(C_3049, "rz", ref _ic[1528])) * FdLibm.Cos(ToNum(t_3106))) * cyb_922))));
}, 1, "", true);
P2_3059 = Fn((V _arrowThis3115, int _argc3108, V q_3114, V _a3111, V _a3112, V _a3113, V[] _rest3109) => {
return ((V)(JsStrBuf.Begin().N(H378(ToNum(GetIdx(q_3114, 0D)))).S(" ").N(H378(ToNum(GetIdx(q_3114, 1D)))).End()));
}, 1, "", true);
hx_3060 = FnTup((V _arrowThis3123, int _argc3116, V c_3122, V _a3119, V _a3120, V _a3121, V[] _rest3117) => {
return new Tup(((V)(ParseInt(InvokeC(c_3122, "slice", ref _ic[1529], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3122, "slice", ref _ic[1530], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3122, "slice", ref _ic[1531], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3061 = Call(hx_3060, V.Undef, GetC(C_3049, "dark", ref _ic[1532]));
cB_3062 = Call(hx_3060, V.Undef, GetC(GetC(D_902, "collar", ref _ic[1533]), "fill", ref _ic[1534]));
cL_3063 = Call(hx_3060, V.Undef, GetC(C_3049, "light", ref _ic[1535]));
mix_3064 = Fn((V _arrowThis3133, int _argc3124, V a_3130, V b_3131, V f_3132, V _a3129, V[] _rest3125) => {
return InvokeC(a_3130, "map", ref _ic[1536], Fn((V _arrowThis3142, int _argc3134, V v_3140, V i_3141, V _a3138, V _a3139, V[] _rest3135) => {
return ((V)(Round(ToNum(Add(v_3140, ((V)(((ToNum(GetK(b_3131, i_3141)) - ToNum(v_3140)) * ToNum(f_3132)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3065 = Arr();
{
double i_3143 = 0;
i_3143 = 0D;
while (true) {
if (!((i_3143 < N_3051))) break;
double t0_3145 = 0;
double t1_3146 = 0;
double tm_3147 = 0;
V seg_3148 = default;
double nx_3149 = 0;
double nz_3150 = 0;
double lam_3151 = 0;
V col_3152 = default;
V cs_3153 = default;
t0_3145 = ((i_3143 / N_3051) * TAU_12);
t1_3146 = (((i_3143 + 1D) / N_3051) * TAU_12);
tm_3147 = ((t0_3145 + t1_3146) / 2D);
seg_3148 = GetIdx(GetC(Q_3050, "segs", ref _ic[1537]), i_3143);
if (LeN(Call(dep_3058, V.Undef, ((V)(tm_3147))), 0D)) {
InvokeC(seg_3148, "setAttribute", ref _ic[1538], ((V)("d")), ((V)("")));
goto _cont3144;
}
InvokeC(vis_3065, "push", ref _ic[1539], ((V)(i_3143)));
nx_3149 = ((FdLibm.Sin(tm_3147) * cyb_922) + (FdLibm.Cos(tm_3147) * syb_923));
nz_3150 = (((-FdLibm.Sin(tm_3147)) * syb_923) + (FdLibm.Cos(tm_3147) * cyb_922));
lam_3151 = H374(((((-0.42) * nx_3149) + (0.9 * nz_3150)) / 0.993), 0D, 1D);
col_3152 = ((lam_3151 < 0.6) ? Call(mix_3064, V.Undef, cD_3061, cB_3062, ((V)((lam_3151 / 0.6)))) : Call(mix_3064, V.Undef, cB_3062, cL_3063, ((V)((((lam_3151 - 0.6) / 0.4) * 0.45)))));
cs_3153 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3152, "join", ref _ic[1540], ((V)(",")))).S(")").End()));
Call(set_961, V.Undef, seg_3148, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3057, V.Undef, ((V)(t0_3145)), ((V)(0D))), Call(pt_3057, V.Undef, ((V)(t1_3146)), ((V)(0D))), Call(pt_3057, V.Undef, ((V)(t1_3146)), W_3052), Call(pt_3057, V.Undef, ((V)(t0_3145)), W_3052)), "map", ref _ic[1541], P2_3059), "join", ref _ic[1542], ((V)("L")))).S("Z").End())));
Call(set_961, V.Undef, seg_3148, ((V)("fill")), cs_3153);
Call(set_961, V.Undef, seg_3148, ((V)("stroke")), cs_3153);
_cont3144: ;
i_3143++;
}
}
k0_3066 = 0D;
{
double j_3154 = 0;
j_3154 = 0D;
while (true) {
if (!(Lt(((V)(j_3154)), GetC(vis_3065, "length", ref _ic[1543])))) break;
if (!SEqN(GetIdx(vis_3065, ((ToNum(Add(((V)(j_3154)), GetC(vis_3065, "length", ref _ic[1544]))) - 1D) % ToNum(GetC(vis_3065, "length", ref _ic[1545])))), ((ToNum(Add(GetIdx(vis_3065, j_3154), ((V)(N_3051)))) - 1D) % N_3051))) {
k0_3066 = j_3154;
break;
}
j_3154++;
}
}
run_3067 = InvokeC(InvokeC(vis_3065, "slice", ref _ic[1547], ((V)(k0_3066))), "concat", ref _ic[1548], InvokeC(vis_3065, "slice", ref _ic[1546], ((V)(0D)), ((V)(k0_3066))));
line_3068 = Fn((V _arrowThis3163, int _argc3156, V dy_3162, V _a3159, V _a3160, V _a3161, V[] _rest3157) => {
return ((V)((Truthy(GetC(run_3067, "length", ref _ic[1553])) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3067, "map", ref _ic[1550], Fn((V _arrowThis3171, int _argc3164, V i_3170, V _a3167, V _a3168, V _a3169, V[] _rest3165) => {
return Call(P2_3059, V.Undef, Call(pt_3057, V.Undef, ((V)(((ToNum(i_3170) / N_3051) * TAU_12))), dy_3162));
}, 1, "", true)), "concat", ref _ic[1551], Arr(Call(P2_3059, V.Undef, Call(pt_3057, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3067, (ToNum(GetC(run_3067, "length", ref _ic[1549])) - 1D)), ((V)(1D)))) / N_3051) * TAU_12))), dy_3162)))), "join", ref _ic[1552], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_961, V.Undef, GetC(Q_3050, "sh", ref _ic[1554]), ((V)("d")), Call(line_3068, V.Undef, Add(W_3052, ((V)(0.7)))));
Call(set_961, V.Undef, GetC(Q_3050, "hl", ref _ic[1555]), ((V)("d")), Call(line_3068, V.Undef, ((V)(0.45))));
Call(set_961, V.Undef, GetC(Q_3050, "lo", ref _ic[1556]), ((V)("d")), Call(line_3068, V.Undef, ((V)((ToNum(W_3052) - 0.35)))));
Call(set_961, V.Undef, GetC(Q_3050, "st", ref _ic[1557]), ((V)("d")), Call(line_3068, V.Undef, ((V)((ToNum(W_3052) * 0.5)))));
{
V db_3172 = default;
double o_3173 = 0;
double d1_3174 = 0;
double d2_3175 = 0;
V Bq_3176 = default;
db_3172 = Call(dep_3058, V.Undef, ((V)(System.Math.PI)));
o_3173 = H372(((ToNum(db_3172) - 5D) / 5D));
d1_3174 = (2.4 / ToNum(GetC(C_3049, "rz", ref _ic[1558])));
d2_3175 = (1.25 / ToNum(GetC(C_3049, "rz", ref _ic[1559])));
Bq_3176 = Fn((V _arrowThis3186, int _argc3177, V a_3183, V y0_3184, V y1_3185, V _a3182, V[] _rest3178) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3057, V.Undef, ((V)((System.Math.PI - ToNum(a_3183)))), y0_3184), Call(pt_3057, V.Undef, Add(((V)(System.Math.PI)), a_3183), y0_3184), Call(pt_3057, V.Undef, Add(((V)(System.Math.PI)), a_3183), y1_3185), Call(pt_3057, V.Undef, ((V)((System.Math.PI - ToNum(a_3183)))), y1_3185)), "map", ref _ic[1560], P2_3059), "join", ref _ic[1561], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3173 > 0.01)) {
Call(set_961, V.Undef, GetC(Q_3050, "bk", ref _ic[1562]), ((V)("d")), Call(Bq_3176, V.Undef, ((V)(d1_3174)), ((V)((-0.9))), Add(W_3052, ((V)(0.9)))));
Call(set_961, V.Undef, GetC(Q_3050, "bki", ref _ic[1563]), ((V)("d")), Call(Bq_3176, V.Undef, ((V)(d2_3175)), ((V)(0.25)), ((V)((ToNum(W_3052) - 0.25)))));
Call(set_961, V.Undef, GetC(Q_3050, "bkp", ref _ic[1564]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3059, V.Undef, Call(pt_3057, V.Undef, ((V)((System.Math.PI - d2_3175))), ((V)((ToNum(W_3052) / 2D)))))).S("L").V(Call(P2_3059, V.Undef, Call(pt_3057, V.Undef, ((V)((System.Math.PI + (d1_3174 * 0.15)))), ((V)((ToNum(W_3052) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _ic[1565], Fn((V _arrowThis3194, int _argc3187, V k_3193, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
return Call(set_961, V.Undef, GetK(Q_3050, k_3193), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _ic[1566], Fn((V _arrowThis3202, int _argc3195, V k_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
return Call(set_961, V.Undef, GetK(Q_3050, k_3201), ((V)("opacity")), ((V)(H378(o_3173))));
}, 1, "", true));
}
{
V T_3203 = default;
Tup A_3204 = default;
V df_3205 = default;
double o_3206 = 0;
V G2_3207 = default;
double dt_3208 = 0;
double vx_3209 = 0;
double vy_3210 = 0;
double ax_3211 = 0;
double ay_3212 = 0;
V Lh_3213 = default;
double g_3214 = 0;
V a_3215 = default;
Tup rc_3216 = default;
V tc_3217 = default;
double fx_3218 = 0;
V rot_3219 = default;
T_3203 = GetC(D_902, "tag", ref _ic[1567]);
A_3204 = CallT(pt_3057, V.Undef, ((V)(0D)), Add(W_3052, ((V)(0.2))));
df_3205 = Call(dep_3058, V.Undef, ((V)(0D)));
o_3206 = H372(((cyb_922 + 0.06) / 0.16));
G2_3207 = (GetC(I_899, "tgp", ref _ic[1568]) is var _t3220 && Truthy(_t3220) ? _t3220 : Set(I_899, "tgp", NewObj(7).Put("a", ((V)(0D))).Put("v", ((V)(0D))).Put("x", A_3204.Get(0)).Put("y", A_3204.Get(1)).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("t", now_901).V));
dt_3208 = H374(((ToNum(now_901) - ToNum(GetC(G2_3207, "t", ref _ic[1569]))) / 1000D), 0.001, 0.05);
vx_3209 = ((ToNum(A_3204.Get(0)) - ToNum(GetC(G2_3207, "x", ref _ic[1570]))) / dt_3208);
vy_3210 = ((ToNum(A_3204.Get(1)) - ToNum(GetC(G2_3207, "y", ref _ic[1571]))) / dt_3208);
ax_3211 = H374(((vx_3209 - ToNum(GetC(G2_3207, "vx", ref _ic[1572]))) / dt_3208), (-4000D), 4000D);
ay_3212 = H374(((vy_3210 - ToNum(GetC(G2_3207, "vy", ref _ic[1573]))) / dt_3208), (-4000D), 4000D);
Lh_3213 = Add(GetC(T_3203, "r", ref _ic[1574]), ((V)(1.7)));
g_3214 = 700D;
OpSet(G2_3207, "v", 0, ((V)(((((((-(g_3214 - ay_3212)) / ToNum(Lh_3213)) * FdLibm.Sin(ToNum(GetC(G2_3207, "a", ref _ic[1575])))) - ((ax_3211 / ToNum(Lh_3213)) * FdLibm.Cos(ToNum(GetC(G2_3207, "a", ref _ic[1576]))))) - (3.2 * ToNum(GetC(G2_3207, "v", ref _ic[1577])))) * dt_3208))));
Set(G2_3207, "a", ((V)(H374(ToNum(Add(GetC(G2_3207, "a", ref _ic[1578]), ((V)((ToNum(GetC(G2_3207, "v", ref _ic[1579])) * dt_3208))))), (-0.95), 0.95))));
Set(G2_3207, "x", A_3204.Get(0));
Set(G2_3207, "y", A_3204.Get(1));
Set(G2_3207, "vx", ((V)(vx_3209)));
Set(G2_3207, "vy", ((V)(vy_3210)));
Set(G2_3207, "t", now_901);
a_3215 = Add(GetC(G2_3207, "a", ref _ic[1580]), ((V)((FdLibm.Sin((ToNum(now_901) / 900D)) * 0.035))));
rc_3216 = new Tup(Add(A_3204.Get(0), ((V)((FdLibm.Sin(ToNum(a_3215)) * 1.1)))), Add(A_3204.Get(1), ((V)((FdLibm.Cos(ToNum(a_3215)) * 1.1)))));
tc_3217 = Arr(Add(A_3204.Get(0), ((V)((FdLibm.Sin(ToNum(a_3215)) * ToNum(Lh_3213))))), Add(A_3204.Get(1), ((V)((FdLibm.Cos(ToNum(a_3215)) * ToNum(Lh_3213))))));
fx_3218 = (0.22 + (0.78 * System.Math.Abs(cyb_922)));
rot_3219 = ((V)(JsStrBuf.Begin().S("rotate(").N(H378(((-ToNum(a_3215)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3059, V.Undef, tc_3217), "replace", ref _ic[1581], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_961, V.Undef, GetC(Q_3050, "rg", ref _ic[1582]), ((V)("cx")), ((V)(H378(ToNum(rc_3216.Get(0))))));
Call(set_961, V.Undef, GetC(Q_3050, "rg", ref _ic[1583]), ((V)("cy")), ((V)(H378(ToNum(rc_3216.Get(1))))));
Call(set_961, V.Undef, GetC(Q_3050, "rg", ref _ic[1584]), ((V)("rx")), ((V)(H378((1.05 * fx_3218)))));
Call(set_961, V.Undef, GetC(Q_3050, "rg", ref _ic[1585]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3050, "tg", ref _ic[1588]), ((V)(1D))), Arr(GetC(Q_3050, "ti", ref _ic[1589]), ((V)(0.62)))), "forEach", ref _ic[1590], Fn((V _arrowThis3232, int _argc3221, V _a3223, V _a3224, V _a3225, V _a3226, V[] _rest3222) => {
V e_3229 = default;
V k_3231 = default;
{ V _t3227 = ListOf(_a3223);
{ V _t3228 = GetIdx(_t3227, 0D);
e_3229 = _t3228; }
{ V _t3230 = GetIdx(_t3227, 1D);
k_3231 = _t3230; }
}
Call(set_961, V.Undef, e_3229, ((V)("cx")), ((V)(H378(ToNum(GetIdx(tc_3217, 0D))))));
Call(set_961, V.Undef, e_3229, ((V)("cy")), ((V)(H378(ToNum(GetIdx(tc_3217, 1D))))));
Call(set_961, V.Undef, e_3229, ((V)("rx")), ((V)(H378(((ToNum(GetC(T_3203, "r", ref _ic[1586])) * ToNum(k_3231)) * fx_3218)))));
Call(set_961, V.Undef, e_3229, ((V)("ry")), ((V)(H378((ToNum(GetC(T_3203, "r", ref _ic[1587])) * ToNum(k_3231))))));
Call(set_961, V.Undef, e_3229, ((V)("transform")), rot_3219);
return default;
}, 1, "", true));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1591]), ((V)("cx")), ((V)(H378((ToNum(GetIdx(tc_3217, 0D)) - ((ToNum(GetC(T_3203, "r", ref _ic[1592])) * 0.38) * fx_3218))))));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1593]), ((V)("cy")), ((V)(H378((ToNum(GetIdx(tc_3217, 1D)) - (ToNum(GetC(T_3203, "r", ref _ic[1594])) * 0.42))))));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1595]), ((V)("rx")), ((V)(H378(((ToNum(GetC(T_3203, "r", ref _ic[1596])) * 0.3) * fx_3218)))));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1597]), ((V)("ry")), ((V)(H378((ToNum(GetC(T_3203, "r", ref _ic[1598])) * 0.2)))));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1599]), ((V)("transform")), rot_3219);
InvokeC(Arr(GetC(Q_3050, "rg", ref _ic[1600]), GetC(Q_3050, "tg", ref _ic[1601]), GetC(Q_3050, "ti", ref _ic[1602])), "forEach", ref _ic[1603], Fn((V _arrowThis3240, int _argc3233, V e_3239, V _a3236, V _a3237, V _a3238, V[] _rest3234) => {
return Call(set_961, V.Undef, e_3239, ((V)("opacity")), ((V)(H378(o_3206))));
}, 1, "", true));
Call(set_961, V.Undef, GetC(Q_3050, "gl", ref _ic[1604]), ((V)("opacity")), ((V)(H378((o_3206 * 0.75)))));
}
}
if (Truthy(GetC(E_904, "collar", ref _ic[1605]))) {
if (Truthy(GetC(GetC(D_902, "collar", ref _ic[1606]), "head", ref _ic[1607]))) {
V T_3241 = default;
double fa_3242 = 0;
double ca_3243 = 0;
double sa_3244 = 0;
double fl_3245 = 0;
T_3241 = (GetC(D_902, "tag", ref _ic[1608]) is var _t3246 && Truthy(_t3246) ? _t3246 : NewObj(2).Put("x", ((V)(50D))).Put("y", ((V)(66D))).V);
fa_3242 = (((((((-ToNum((GetC(I_899, "ed", ref _ic[1609]) is var _t3247 && Truthy(_t3247) ? _t3247 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_900, "lean", ref _ic[1610])) * 1.5)) + (ToNum(GetC(P_900, "htilt", ref _ic[1611])) * 0.4)) - (ToNum((GetC(I_899, "ld", ref _ic[1612]) is var _t3248 && Truthy(_t3248) ? _t3248 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_901) / 520D)) * 2D)) * D2R_11);
ca_3243 = FdLibm.Cos(fa_3242);
sa_3244 = FdLibm.Sin(fa_3242);
fl_3245 = ((1D + (FdLibm.Sin((ToNum(now_901) / 430D)) * 0.05)) + (H374(ToNum((GetC(I_899, "ld", ref _ic[1613]) is var _t3249 && Truthy(_t3249) ? _t3249 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_961, V.Undef, GetC(E_904, "collar", ref _ic[1614]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "collar", ref _ic[1615]), FnTup((V _arrowThis3258, int _argc3250, V x_3256, V y_3257, V _a3254, V _a3255, V[] _rest3251) => {
double u_3259 = 0;
double v_3260 = 0;
u_3259 = ((ToNum(x_3256) - ToNum(GetC(T_3241, "x", ref _ic[1616]))) * fl_3245);
v_3260 = (ToNum(y_3257) - ToNum(GetC(T_3241, "y", ref _ic[1617])));
return CallT(face_949, V.Undef, ((V)((ToNum(Add(GetC(T_3241, "x", ref _ic[1618]), ((V)((u_3259 * ca_3243))))) - (v_3260 * sa_3244)))), Add(Add(GetC(T_3241, "y", ref _ic[1619]), ((V)((u_3259 * sa_3244)))), ((V)((v_3260 * ca_3243)))));
return default;
}, 2, "", true)));
Call(set_961, V.Undef, GetC(E_904, "collar", ref _ic[1620]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, GetC(T_3241, "x", ref _ic[1621]), GetC(T_3241, "y", ref _ic[1622])))))));
} else {
if (Truthy(GetC(GetC(D_902, "collar", ref _ic[1623]), "body", ref _ic[1624]))) {
V T_3261 = default;
V cz_3262 = default;
double fa_3263 = 0;
double ca_3264 = 0;
double sa_3265 = 0;
double fl_3266 = 0;
T_3261 = GetC(D_902, "tag", ref _ic[1625]);
cz_3262 = (GetC(GetC(D_902, "collar", ref _ic[1626]), "z", ref _ic[1627]) is var _t3267 && Truthy(_t3267) ? _t3267 : ((V)(14D)));
fa_3263 = ((((FdLibm.Sin((ToNum(now_901) / 520D)) * 3D) + (ToNum(GetC(P_900, "lean", ref _ic[1628])) * 1.5)) - (ToNum((GetC(I_899, "ld", ref _ic[1629]) is var _t3268 && Truthy(_t3268) ? _t3268 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3264 = FdLibm.Cos(fa_3263);
sa_3265 = FdLibm.Sin(fa_3263);
fl_3266 = (1D + (FdLibm.Sin((ToNum(now_901) / 430D)) * 0.05));
Call(set_961, V.Undef, GetC(E_904, "collar", ref _ic[1630]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "collar", ref _ic[1631]), FnTup((V _arrowThis3277, int _argc3269, V x_3275, V y_3276, V _a3273, V _a3274, V[] _rest3270) => {
double u_3278 = 0;
double v_3279 = 0;
u_3278 = ((ToNum(x_3275) - ToNum(GetC(T_3261, "x", ref _ic[1632]))) * fl_3266);
v_3279 = (ToNum(y_3276) - ToNum(GetC(T_3261, "y", ref _ic[1633])));
return CallT(byw_959, V.Undef, ((V)((ToNum(Add(GetC(T_3261, "x", ref _ic[1634]), ((V)((u_3278 * ca_3264))))) - (v_3279 * sa_3265)))), Add(Add(GetC(T_3261, "y", ref _ic[1635]), ((V)((u_3278 * sa_3265)))), ((V)((v_3279 * ca_3264)))), cz_3262);
return default;
}, 2, "", true)));
Call(set_961, V.Undef, GetC(E_904, "collar", ref _ic[1636]), ((V)("opacity")), ((V)(H378(H372((ToNum(Call(bywZ_960, V.Undef, GetC(T_3261, "x", ref _ic[1637]), cz_3262)) / 4D))))));
} else {
Call(set_961, V.Undef, GetC(E_904, "collar", ref _ic[1638]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_903, "collar", ref _ic[1639]), glob_939));
}
}
}
if (Truthy((GetC(E_904, "tag", ref _ic[1640]) is var _t3280 && !Truthy(_t3280) ? _t3280 : GetC(GetC(D_902, "collar", ref _ic[1641]), "head", ref _ic[1642])))) {
V T_3281 = default;
T_3281 = GetC(D_902, "tag", ref _ic[1643]);
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1644]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, GetC(T_3281, "x", ref _ic[1645]), GetC(T_3281, "y", ref _ic[1646]), GetC(T_3281, "r", ref _ic[1647]), GetC(T_3281, "r", ref _ic[1648]), ((V)(0D)), ((V)(8D))), face_949));
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1649]), ((V)("opacity")), ((V)(H378(ToNum(Call(zc_953, V.Undef, GetC(T_3281, "x", ref _ic[1650]), GetC(T_3281, "y", ref _ic[1651])))))));
} else {
if (Truthy((GetC(E_904, "tag", ref _ic[1652]) is var _t3282 && !Truthy(_t3282) ? _t3282 : GetC(GetC(D_902, "collar", ref _ic[1653]), "body", ref _ic[1654])))) {
V T_3283 = default;
V cz_3284 = default;
T_3283 = GetC(D_902, "tag", ref _ic[1655]);
cz_3284 = Add((GetC(GetC(D_902, "collar", ref _ic[1656]), "z", ref _ic[1657]) is var _t3285 && Truthy(_t3285) ? _t3285 : ((V)(14D))), ((V)(0.5)));
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1658]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, GetC(T_3283, "x", ref _ic[1659]), GetC(T_3283, "y", ref _ic[1660]), GetC(T_3283, "r", ref _ic[1661]), GetC(T_3283, "r", ref _ic[1662]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3294, int _argc3286, V x_3292, V y_3293, V _a3290, V _a3291, V[] _rest3287) => {
return CallT(byw_959, V.Undef, x_3292, y_3293, cz_3284);
}, 2, "", true)));
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1663]), ((V)("opacity")), ((V)(H378(H372((ToNum(Call(bywZ_960, V.Undef, GetC(T_3283, "x", ref _ic[1664]), cz_3284)) / 4D))))));
} else {
if (Truthy(GetC(E_904, "tag", ref _ic[1665]))) {
V T_3295 = default;
double sw_3296 = 0;
double cz_3297 = 0;
V tx_3298 = default;
V ty_3299 = default;
double X_3300 = 0;
T_3295 = GetC(D_902, "tag", ref _ic[1666]);
sw_3296 = ((((((-ToNum((GetC(I_899, "ed", ref _ic[1667]) is var _t3301 && Truthy(_t3301) ? _t3301 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_901) / 360D)) * 4D)) + (ToNum(GetC(P_900, "lean", ref _ic[1668])) * 2D)) - (ToNum((GetC(I_899, "ld", ref _ic[1669]) is var _t3302 && Truthy(_t3302) ? _t3302 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3297 = 13D;
tx_3298 = Add(GetC(T_3295, "x", ref _ic[1670]), ((V)(((FdLibm.Sin(sw_3296) * ToNum(GetC(T_3295, "r", ref _ic[1671]))) * 1.2))));
ty_3299 = Add(GetC(T_3295, "y", ref _ic[1672]), ((V)(((FdLibm.Cos(sw_3296) - 1D) * ToNum(GetC(T_3295, "r", ref _ic[1673]))))));
X_3300 = ((50D + ((ToNum(tx_3298) - 50D) * cyb_922)) + (cz_3297 * syb_923));
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1674]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, ((V)(X_3300)), ty_3299, ((V)((ToNum(GetC(T_3295, "r", ref _ic[1675])) * (0.75 + (0.25 * System.Math.Abs(cyb_922)))))), GetC(T_3295, "r", ref _ic[1676]), ((V)(0D)), ((V)(8D))), glob_939));
Call(set_961, V.Undef, GetC(E_904, "tag", ref _ic[1677]), ((V)("opacity")), ((V)(H378(H372(((((-(ToNum(tx_3298) - 50D)) * syb_923) + (cz_3297 * cyb_922)) / 4D))))));
}
}
}
Set(I_899, "topW", Call(headT_945, V.Undef, ((V)(50D)), GetC(D_902, "top", ref _ic[1678])));
Set(GetC(I_899, "W", ref _ic[1680]), "head", GetC(I_899, "topW", ref _ic[1679]));
gl_982 = Max(0D, ToNum(GetC(P_900, "lift", ref _ic[1681])));
Call(set_961, V.Undef, GetC(I_899, "shadow", ref _ic[1682]), ((V)("cx")), ((V)(H378(ToNum(Add(Add(((V)(50D)), GetC(P_900, "x", ref _ic[1683])), ((V)((ToNum(GetC(P_900, "lean", ref _ic[1684])) * 0.15)))))))));
Call(set_961, V.Undef, GetC(I_899, "shadow", ref _ic[1685]), ((V)("cy")), ((V)(H378(ToNum(Add(G_905, ((V)(0.6))))))));
Call(set_961, V.Undef, GetC(I_899, "shadow", ref _ic[1686]), ((V)("rx")), ((V)(H378(((25D * (1D + (sq_933 * 0.45))) * (1D - (gl_982 / 70D)))))));
Call(set_961, V.Undef, GetC(I_899, "shadow", ref _ic[1687]), ((V)("ry")), ((V)(H378((3.6 * (1D - (gl_982 / 90D)))))));
Call(set_961, V.Undef, GetC(I_899, "shadow", ref _ic[1688]), ((V)("opacity")), ((V)(H378((((0.2 * ToNum((Truthy((GetC(I_899, "lt", ref _ic[1692]) is var _t3304 && !Truthy(_t3304) ? _t3304 : GetC(GetC(I_899, "lt", ref _ic[1693]), "L", ref _ic[1694]))) ? (GetC(GetC(GetC(I_899, "lt", ref _ic[1689]), "L", ref _ic[1690]), "contact", ref _ic[1691]) is var _t3303 && Truthy(_t3303) ? _t3303 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_982 / 50D))) * (1D - H374(ToNum((GetC(P_900, "dbb", ref _ic[1695]) is var _t3305 && Truthy(_t3305) ? _t3305 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_899, "lt", ref _ic[1696]))) {
Call(litTick_94, V.Undef, I_899, P_900, G_905, ((V)(sq_933)), ((V)(gl_982)));
}
if (Truthy((GetC(I_899, "propArm", ref _ic[1697]) is var _t3306 && !Truthy(_t3306) ? _t3306 : (!GetK(keys_967, GetC(I_899, "propArm", ref _ic[1698])).IsNullish ? V.True : V.False)))) {
Set(keys_967, "prop", Add(GetK(keys_967, GetC(I_899, "propArm", ref _ic[1699])), (!GetC(I_899, "propK", ref _ic[1701]).IsNullish ? GetC(I_899, "propK", ref _ic[1700]) : ((V)(0.3)))));
}
order_983 = InvokeC(Object_keys(keys_967), "sort", ref _ic[1702], Fn((V _arrowThis3315, int _argc3307, V a_3313, V b_3314, V _a3311, V _a3312, V[] _rest3308) => {
return ((V)((ToNum(GetK(keys_967, a_3313)) - ToNum(GetK(keys_967, b_3314)))));
}, 2, "", true));
os_984 = InvokeC(order_983, "join", ref _ic[1703]);
if (!SEq(os_984, GetC(I_899, "order", ref _ic[1704]))) {
Set(I_899, "order", os_984);
InvokeC(order_983, "forEach", ref _ic[1719], Fn((V _arrowThis3323, int _argc3316, V k_3322, V _a3319, V _a3320, V _a3321, V[] _rest3317) => {
V O_3324 = default;
V Q_3325 = default;
O_3324 = (((SEqS(k_3322, "tail") ? V.True : V.False) is var _t3326 && !Truthy(_t3326) ? _t3326 : GetC(I_899, "lt", ref _ic[1705])) is var _t3327 && !Truthy(_t3327) ? _t3327 : GetC(GetC(I_899, "lt", ref _ic[1706]), "tailOL", ref _ic[1707]));
if (Truthy(O_3324)) {
InvokeC(GetC(I_899, "root", ref _ic[1708]), "appendChild", ref _ic[1709], O_3324);
}
InvokeC(GetC(I_899, "root", ref _ic[1711]), "appendChild", ref _ic[1712], GetK(GetC(I_899, "pg", ref _ic[1710]), k_3322));
Q_3325 = (GetC(I_899, "lt", ref _ic[1713]) is var _t3328 && !Truthy(_t3328) ? _t3328 : GetK(GetC(GetC(I_899, "lt", ref _ic[1714]), "part", ref _ic[1715]), k_3322));
if (Truthy(Q_3325)) {
InvokeC(GetC(I_899, "root", ref _ic[1717]), "appendChild", ref _ic[1718], GetC(Q_3325, "g", ref _ic[1716]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_899, "lt", ref _ic[1720]))) {
InvokeC(GetC(I_899, "root", ref _ic[1723]), "appendChild", ref _ic[1724], GetC(GetC(I_899, "lt", ref _ic[1721]), "gm", ref _ic[1722]));
}
}
return default;
}, 3, "render", false);
coatBuild_63 = Fn((V _self3329, int _argc3330, V D_3336, V _a3333, V _a3334, V _a3335, V[] _rest3331) => {
V H_3337 = default;
V HX_3338 = default;
V HY_3339 = default;
V HR_3340 = default;
V SR_3341 = default;
V SRY_3342 = default;
V BX_3343 = default;
V BY_3344 = default;
V BW_3345 = default;
V BH_3346 = default;
double BZ_3347 = 0;
V SH_3348 = default;
V CX_3349 = default;
V CY_3350 = default;
V RX_3351 = default;
V RY_3352 = default;
V RZ_3353 = default;
V tab_3354 = default;
V hA_3355 = default;
V bA_3356 = default;
V dir_3357 = default;
V nrm_3358 = default;
V S_3359 = default;
V NY_3360 = default;
V NS_3361 = default;
V own_3362 = default;
V ang_3363 = default;
V cov_3364 = default;
V NA_3365 = default;
V NR_3366 = default;
double PM_3367 = 0;
V edge_3368 = default;
double zig_3369 = 0;
V mesh_3370 = default;
V hs_3371 = default;
V sp_3372 = default;
V n_3373 = default;
V L0_3374 = default;
V W0_3375 = default;
V nH_3376 = default;
if (_self3329.IsNullish) _self3329 = GlobalV;
H_3337 = GetC(GetC(GetC(D_3336, "mane", ref _ic[1725]), "hog", ref _ic[1726]), "coat", ref _ic[1727]);
{ V _t3377 = GetC(D_3336, "head", ref _ic[1728]);
{ V _t3378 = ListOf(_t3377);
{ V _t3379 = GetIdx(_t3378, 0D);
HX_3338 = _t3379; }
{ V _t3380 = GetIdx(_t3378, 1D);
HY_3339 = _t3380; }
{ V _t3381 = GetIdx(_t3378, 2D);
HR_3340 = _t3381; }
} }
SR_3341 = Add(HR_3340, ((V)(0.5)));
SRY_3342 = Add((GetIdx(GetC(D_3336, "head", ref _ic[1729]), 3D) is var _t3382 && Truthy(_t3382) ? _t3382 : HR_3340), ((V)(0.5)));
{ V _t3383 = GetC(D_3336, "body", ref _ic[1730]);
{ V _t3384 = ListOf(_t3383);
{ V _t3385 = GetIdx(_t3384, 0D);
BX_3343 = _t3385; }
{ V _t3386 = GetIdx(_t3384, 1D);
BY_3344 = _t3386; }
{ V _t3387 = GetIdx(_t3384, 2D);
BW_3345 = _t3387; }
{ V _t3388 = GetIdx(_t3384, 3D);
BH_3346 = _t3388; }
} }
BZ_3347 = (ToNum(BW_3345) * 0.75);
SH_3348 = (GetC(H_3337, "shell", ref _ic[1731]) is var _t3389 && Truthy(_t3389) ? _t3389 : NewObj(2).Put("c", Arr(((V)(50D)), ((V)(62D)))).Put("r", Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))).V);
{ V _t3390 = GetC(SH_3348, "c", ref _ic[1732]);
{ V _t3391 = ListOf(_t3390);
{ V _t3392 = GetIdx(_t3391, 0D);
CX_3349 = _t3392; }
{ V _t3393 = GetIdx(_t3391, 1D);
CY_3350 = _t3393; }
} }
{ V _t3394 = GetC(SH_3348, "r", ref _ic[1733]);
{ V _t3395 = ListOf(_t3394);
{ V _t3396 = GetIdx(_t3395, 0D);
RX_3351 = _t3396; }
{ V _t3397 = GetIdx(_t3395, 1D);
RY_3352 = _t3397; }
{ V _t3398 = GetIdx(_t3395, 2D);
RZ_3353 = _t3398; }
} }
tab_3354 = Fn((V _arrowThis3407, int _argc3399, V T_3405, V a_3406, V _a3403, V _a3404, V[] _rest3400) => {
if (Le(a_3406, GetIdx(GetIdx(T_3405, 0D), 0D))) {
return GetIdx(GetIdx(T_3405, 0D), 1D);
}
{
double i_3408 = 0;
i_3408 = 1D;
while (true) {
if (!(Lt(((V)(i_3408)), GetC(T_3405, "length", ref _ic[1734])))) break;
if (Le(a_3406, GetIdx(GetIdx(T_3405, i_3408), 0D))) {
return Call(lerp_15, V.Undef, GetIdx(GetIdx(T_3405, (i_3408 - 1D)), 1D), GetIdx(GetIdx(T_3405, i_3408), 1D), ((V)(((ToNum(a_3406) - ToNum(GetIdx(GetIdx(T_3405, (i_3408 - 1D)), 0D))) / (ToNum(GetIdx(GetIdx(T_3405, i_3408), 0D)) - ToNum(GetIdx(GetIdx(T_3405, (i_3408 - 1D)), 0D)))))));
}
i_3408++;
}
}
return GetIdx(GetIdx(T_3405, (ToNum(GetC(T_3405, "length", ref _ic[1735])) - 1D)), 1D);
return default;
}, 2, "", true);
hA_3355 = (GetC(H_3337, "headEdge", ref _ic[1736]) is var _t3410 && Truthy(_t3410) ? _t3410 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3356 = (GetC(H_3337, "bodyEdge", ref _ic[1737]) is var _t3411 && Truthy(_t3411) ? _t3411 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3357 = FnTup((V _arrowThis3420, int _argc3412, V pa_3418, V ph_3419, V _a3416, V _a3417, V[] _rest3413) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3418)) * FdLibm.Sin(ToNum(ph_3419))))), ((V)(((-FdLibm.Sin(ToNum(pa_3418))) * FdLibm.Cos(ToNum(ph_3419))))), ((V)(FdLibm.Cos(ToNum(pa_3418)))));
}, 2, "", true);
nrm_3358 = FnTup((V _arrowThis3428, int _argc3421, V v_3427, V _a3424, V _a3425, V _a3426, V[] _rest3422) => {
V l_3429 = default;
l_3429 = (((V)(Hypot(ToNum(GetIdx(v_3427, 0D)), ToNum(GetIdx(v_3427, 1D)), ToNum(GetIdx(v_3427, 2D))))) is var _t3430 && Truthy(_t3430) ? _t3430 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(v_3427, 0D)) / ToNum(l_3429)))), ((V)((ToNum(GetIdx(v_3427, 1D)) / ToNum(l_3429)))), ((V)((ToNum(GetIdx(v_3427, 2D)) / ToNum(l_3429)))));
return default;
}, 1, "", true);
S_3359 = FnTup((V _arrowThis3439, int _argc3431, V u_3437, V k_3438, V _a3435, V _a3436, V[] _rest3432) => {
return new Tup(Add(CX_3349, ((V)(((ToNum(RX_3351) * ToNum(GetIdx(u_3437, 0D))) * ToNum(k_3438))))), Add(CY_3350, ((V)(((ToNum(RY_3352) * ToNum(GetIdx(u_3437, 1D))) * ToNum(k_3438))))), ((V)(((ToNum(RZ_3353) * ToNum(GetIdx(u_3437, 2D))) * ToNum(k_3438)))));
}, 2, "", true);
NY_3360 = (GetC(H_3337, "neckY", ref _ic[1738]) is var _t3440 && Truthy(_t3440) ? _t3440 : ((V)(66D)));
NS_3361 = (GetC(H_3337, "neckSpan", ref _ic[1739]) is var _t3441 && Truthy(_t3441) ? _t3441 : ((V)(12D)));
own_3362 = Fn((V _arrowThis3449, int _argc3442, V p_3448, V _a3445, V _a3446, V _a3447, V[] _rest3443) => {
return ((V)(H372(((ToNum(Add(NY_3360, NS_3361)) - ToNum(GetIdx(p_3448, 1D))) / ToNum(NS_3361)))));
}, 1, "", true);
ang_3363 = FnTup((V _arrowThis3459, int _argc3450, V x_3456, V y_3457, V z_3458, V _a3455, V[] _rest3451) => {
V l_3460 = default;
l_3460 = (((V)(Hypot(ToNum(x_3456), ToNum(y_3457), ToNum(z_3458)))) is var _t3461 && Truthy(_t3461) ? _t3461 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H374((ToNum(z_3458) / ToNum(l_3460)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3456), (-ToNum(y_3457)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3364 = Fn((V _arrowThis3469, int _argc3462, V p_3468, V _a3465, V _a3466, V _a3467, V[] _rest3463) => {
V hpa_3470 = default;
V hph_3471 = default;
V bpa_3472 = default;
V bph_3473 = default;
V w_3474 = default;
{ Tup _t3475 = CallT(ang_3363, V.Undef, ((V)(((ToNum(GetIdx(p_3468, 0D)) - ToNum(HX_3338)) / ToNum(SR_3341)))), ((V)(((ToNum(GetIdx(p_3468, 1D)) - ToNum(HY_3339)) / ToNum(SRY_3342)))), ((V)((ToNum(GetIdx(p_3468, 2D)) / ToNum(SR_3341))))).Listed();
hpa_3470 = _t3475.Get(0);
hph_3471 = _t3475.Get(1);
}
{ Tup _t3476 = CallT(ang_3363, V.Undef, ((V)(((ToNum(GetIdx(p_3468, 0D)) - ToNum(BX_3343)) / ToNum(BW_3345)))), ((V)(((ToNum(GetIdx(p_3468, 1D)) - ToNum(BY_3344)) / ToNum(BH_3346)))), ((V)((ToNum(GetIdx(p_3468, 2D)) / BZ_3347)))).Listed();
bpa_3472 = _t3476.Get(0);
bph_3473 = _t3476.Get(1);
}
w_3474 = Call(own_3362, V.Undef, p_3468);
return ((V)(((ToNum(w_3474) * (ToNum(hpa_3470) - ToNum(Call(tab_3354, V.Undef, hA_3355, hph_3471)))) + ((1D - ToNum(w_3474)) * (ToNum(bpa_3472) - ToNum(Call(tab_3354, V.Undef, bA_3356, bph_3473)))))));
return default;
}, 1, "", true);
NA_3365 = (GetC(H_3337, "meshA", ref _ic[1740]) is var _t3477 && Truthy(_t3477) ? _t3477 : ((V)(44D)));
NR_3366 = (GetC(H_3337, "meshR", ref _ic[1741]) is var _t3478 && Truthy(_t3478) ? _t3478 : ((V)(8D)));
PM_3367 = (System.Math.PI * 0.985);
edge_3368 = Array_from(NewObj(1).Put("length", NA_3365).V, Fn((V _arrowThis3487, int _argc3479, V __3485, V i_3486, V _a3483, V _a3484, V[] _rest3480) => {
double ph_3488 = 0;
double lo_3489 = 0;
double hi_3490 = 0;
ph_3488 = ((ToNum(i_3486) / ToNum(NA_3365)) * TAU_12);
lo_3489 = 0D;
hi_3490 = PM_3367;
if (LeN(Call(cov_3364, V.Undef, Call(S_3359, V.Undef, Call(dir_3357, V.Undef, ((V)(hi_3490)), ((V)(ph_3488))), ((V)(1D)))), 0D)) {
return ((V)(hi_3490));
}
if (GtN(Call(cov_3364, V.Undef, Call(S_3359, V.Undef, Call(dir_3357, V.Undef, ((V)(lo_3489)), ((V)(ph_3488))), ((V)(1D)))), 0D)) {
return ((V)(lo_3489));
}
{
double k_3491 = 0;
k_3491 = 0D;
while (true) {
if (!((k_3491 < 24D))) break;
double m_3493 = 0;
m_3493 = ((lo_3489 + hi_3490) / 2D);
if (GtN(Call(cov_3364, V.Undef, Call(S_3359, V.Undef, Call(dir_3357, V.Undef, ((V)(m_3493)), ((V)(ph_3488))), ((V)(1D)))), 0D)) {
hi_3490 = m_3493;
} else {
lo_3489 = m_3493;
}
k_3491++;
}
}
return ((V)(hi_3490));
return default;
}, 2, "", true));
zig_3369 = (ToNum((!GetC(H_3337, "zig", ref _ic[1743]).IsNullish ? GetC(H_3337, "zig", ref _ic[1742]) : ((V)(7D)))) * D2R_11);
mesh_3370 = Arr();
{
double r_3494 = 0;
r_3494 = 0D;
while (true) {
if (!(Le(((V)(r_3494)), NR_3366))) break;
V row_3496 = default;
row_3496 = Arr();
{
double i_3497 = 0;
i_3497 = 0D;
while (true) {
if (!(Lt(((V)(i_3497)), NA_3365))) break;
double ph_3499 = 0;
V a0_3500 = default;
V a_3501 = default;
V p_3502 = default;
ph_3499 = ((i_3497 / ToNum(NA_3365)) * TAU_12);
a0_3500 = GetIdx(edge_3368, i_3497);
a_3501 = ((r_3494 == 0D) ? ((V)(Max(0D, (ToNum(a0_3500) - (NumTruthy((i_3497 % 2D)) ? 0D : zig_3369))))) : Add(a0_3500, ((V)((((PM_3367 - ToNum(a0_3500)) * r_3494) / ToNum(NR_3366))))));
p_3502 = Call(S_3359, V.Undef, Call(dir_3357, V.Undef, a_3501, ((V)(ph_3499))), ((V)(0.985)));
InvokeC(row_3496, "push", ref _ic[1744], NewObj(2).Put("p", p_3502).Put("w", Call(own_3362, V.Undef, p_3502)).V);
i_3497++;
}
}
InvokeC(mesh_3370, "push", ref _ic[1745], row_3496);
r_3494++;
}
}
hs_3371 = Fn((V _arrowThis3510, int _argc3503, V i_3509, V _a3506, V _a3507, V _a3508, V[] _rest3504) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3509) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3372 = Arr();
n_3373 = (GetC(H_3337, "n", ref _ic[1746]) is var _t3511 && Truthy(_t3511) ? _t3511 : ((V)(300D)));
L0_3374 = (GetC(H_3337, "len", ref _ic[1747]) is var _t3512 && Truthy(_t3512) ? _t3512 : ((V)(9D)));
W0_3375 = (GetC(H_3337, "w", ref _ic[1748]) is var _t3513 && Truthy(_t3513) ? _t3513 : ((V)(3.4)));
{
double i_3514 = 0;
i_3514 = 0D;
while (true) {
if (!(Lt(((V)(i_3514)), n_3373))) break;
double y_3516 = 0;
double rr_3517 = 0;
double t_3518 = 0;
V u_3519 = default;
V root_3520 = default;
double pa_3521 = 0;
double ph_3522 = 0;
V nr_3523 = default;
V e_3524 = default;
y_3516 = (1D - ((2D * (i_3514 + 0.5)) / ToNum(n_3373)));
rr_3517 = System.Math.Sqrt((1D - (y_3516 * y_3516)));
t_3518 = (i_3514 * 2.399963);
u_3519 = Arr(((V)((rr_3517 * FdLibm.Cos(t_3518)))), ((V)(y_3516)), ((V)((rr_3517 * FdLibm.Sin(t_3518)))));
root_3520 = Call(S_3359, V.Undef, u_3519, ((V)(1D)));
if (LtN(Call(cov_3364, V.Undef, root_3520), 3D)) {
goto _cont3515;
}
pa_3521 = FdLibm.Acos(H374(ToNum(GetIdx(u_3519, 2D)), (-1D), 1D));
ph_3522 = FdLibm.Atan2(ToNum(GetIdx(u_3519, 0D)), (-ToNum(GetIdx(u_3519, 1D))));
nr_3523 = Call(nrm_3358, V.Undef, Arr(((V)((ToNum(GetIdx(u_3519, 0D)) / ToNum(RX_3351)))), ((V)((ToNum(GetIdx(u_3519, 1D)) / ToNum(RY_3352)))), ((V)((ToNum(GetIdx(u_3519, 2D)) / ToNum(RZ_3353))))));
e_3524 = Call(nrm_3358, V.Undef, Arr(((V)(((ToNum(RX_3351) * FdLibm.Cos(pa_3521)) * FdLibm.Sin(ph_3522)))), ((V)((((-ToNum(RY_3352)) * FdLibm.Cos(pa_3521)) * FdLibm.Cos(ph_3522)))), ((V)(((-ToNum(RZ_3353)) * FdLibm.Sin(pa_3521))))));
if (Truthy(GetC(H_3337, "comb", ref _ic[1749]))) {
V v_3525 = default;
double vn_3526 = 0;
v_3525 = Arr(((V)(0D)), Add(GetIdx(GetC(H_3337, "comb", ref _ic[1750]), 0D), ((V)((ToNum(GetIdx(GetC(H_3337, "comb", ref _ic[1751]), 1D)) * Max(0D, (-ToNum(GetIdx(nr_3523, 2D)))))))), ((V)((-1D))));
vn_3526 = ((ToNum(GetIdx(v_3525, 1D)) * ToNum(GetIdx(nr_3523, 1D))) + (ToNum(GetIdx(v_3525, 2D)) * ToNum(GetIdx(nr_3523, 2D))));
e_3524 = InvokeC(v_3525, "map", ref _ic[1752], Fn((V _arrowThis3535, int _argc3527, V x_3533, V j_3534, V _a3531, V _a3532, V[] _rest3528) => {
return ((V)((ToNum(x_3533) - (vn_3526 * ToNum(GetK(nr_3523, j_3534))))));
}, 2, "", true));
OpSetK(e_3524, ((V)(0D)), 2, ((V)((1D - (H372((ToNum(GetIdx(nr_3523, 1D)) / 0.5)) * H372(((-ToNum(GetIdx(nr_3523, 2D))) / 0.4)))))));
e_3524 = Call(nrm_3358, V.Undef, e_3524);
}
InvokeC(sp_3372, "push", ref _ic[1756], NewObj(8).Put("r", root_3520).Put("n", nr_3523).Put("e", e_3524).Put("len", ((V)((ToNum(L0_3374) * (0.8 + (0.4 * H3536(i_3514))))))).Put("w", W0_3375).Put("o", Call(own_3362, V.Undef, root_3520)).Put("rim", ((V)((ToNum((!GetC(H_3337, "rim", ref _ic[1754]).IsNullish ? GetC(H_3337, "rim", ref _ic[1753]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetIdx(nr_3523, 2D)))), 2D))))).Put("i", GetC(sp_3372, "length", ref _ic[1755])).V);
_cont3515: ;
i_3514++;
}
}
nH_3376 = GetC(InvokeC(sp_3372, "filter", ref _ic[1758], Fn((V _arrowThis3544, int _argc3537, V q_3543, V _a3540, V _a3541, V _a3542, V[] _rest3538) => {
return (GtN(GetC(q_3543, "o", ref _ic[1757]), 0.5) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[1759]);
return NewObj(7).Put("mesh", mesh_3370).Put("sp", sp_3372).Put("nH", nH_3376).Put("nB", ((V)((ToNum(GetC(sp_3372, "length", ref _ic[1760])) - ToNum(nH_3376))))).Put("tipF", (!GetC(H_3337, "tipF", ref _ic[1762]).IsNullish ? GetC(H_3337, "tipF", ref _ic[1761]) : ((V)(0.62)))).Put("lay", (GetC(H_3337, "lay", ref _ic[1763]) is var _t3545 && Truthy(_t3545) ? _t3545 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22))))).Put("layUp", (GetC(H_3337, "layUp", ref _ic[1764]) is var _t3546 && Truthy(_t3546) ? _t3546 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D))))).V;
return default;
}, 1, "coatBuild", false);
hogBuild_64 = Fn((V _self3547, int _argc3548, V D_3554, V _a3551, V _a3552, V _a3553, V[] _rest3549) => {
V M_3555 = default;
V H_3556 = default;
V C_3557 = default;
V zc_3558 = default;
V RZ_3559 = default;
V P_3560 = default;
V ring_3561 = default;
V c0_3562 = default;
V c1_3563 = default;
V ang_3564 = default;
V rad_3565 = default;
V V_3566 = default;
V T_3567 = default;
V prof_3568 = default;
V rim_3569 = default;
V rv0_3570 = default;
V rt_3571 = default;
double aE_3572 = 0;
double yc_3573 = 0;
V rv_3574 = default;
V zr_3575 = default;
V sh_3576 = default;
V nrm_3577 = default;
V A_3578 = default;
V B_3579 = default;
V G_3580 = default;
V QN_3581 = default;
V sp_3582 = default;
if (_self3547.IsNullish) _self3547 = GlobalV;
M_3555 = GetC(D_3554, "mane", ref _ic[1765]);
H_3556 = GetC(M_3555, "hog", ref _ic[1766]);
C_3557 = GetC(M_3555, "c", ref _ic[1767]);
zc_3558 = (!GetC(H_3556, "z", ref _ic[1769]).IsNullish ? GetC(H_3556, "z", ref _ic[1768]) : ((V)((-5D))));
RZ_3559 = (GetC(H_3556, "rz", ref _ic[1770]) is var _t3583 && Truthy(_t3583) ? _t3583 : ((V)(30D)));
P_3560 = Call(flat_27, V.Undef, Call(parsePath_21, V.Undef, GetC(M_3555, "d", ref _ic[1771])), ((V)(1D)));
ring_3561 = InvokeC(P_3560, "slice", ref _ic[1773], ((V)(1D)), ((V)((ToNum(GetC(P_3560, "length", ref _ic[1772])) - 2D))));
c0_3562 = GetIdx(P_3560, 0D);
c1_3563 = GetIdx(P_3560, (ToNum(GetC(P_3560, "length", ref _ic[1774])) - 2D));
ang_3564 = Fn((V _arrowThis3591, int _argc3584, V p_3590, V _a3587, V _a3588, V _a3589, V[] _rest3585) => {
return ((V)(FdLibm.Atan2((ToNum(GetIdx(p_3590, 0D)) - ToNum(GetIdx(C_3557, 0D))), (ToNum(GetIdx(C_3557, 1D)) - ToNum(GetIdx(p_3590, 1D))))));
}, 1, "", true);
rad_3565 = Fn((V _arrowThis3599, int _argc3592, V p_3598, V _a3595, V _a3596, V _a3597, V[] _rest3593) => {
return ((V)(Hypot((ToNum(GetIdx(p_3598, 0D)) - ToNum(GetIdx(C_3557, 0D))), (ToNum(GetIdx(p_3598, 1D)) - ToNum(GetIdx(C_3557, 1D))))));
}, 1, "", true);
V_3566 = InvokeC(ring_3561, "filter", ref _ic[1775], Fn((V _arrowThis3608, int _argc3600, V p_3606, V i_3607, V _a3604, V _a3605, V[] _rest3601) => {
return (((ToNum(i_3607) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3567 = InvokeC(ring_3561, "filter", ref _ic[1776], Fn((V _arrowThis3617, int _argc3609, V p_3615, V i_3616, V _a3613, V _a3614, V[] _rest3610) => {
return (((ToNum(i_3616) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3568 = Fn((V _arrowThis3625, int _argc3618, V L_3624, V _a3621, V _a3622, V _a3623, V[] _rest3619) => {
V A_3626 = default;
A_3626 = InvokeC(InvokeC(L_3624, "map", ref _ic[1777], FnTup((V _arrowThis3643, int _argc3636, V p_3642, V _a3639, V _a3640, V _a3641, V[] _rest3637) => {
return new Tup(Call(ang_3564, V.Undef, p_3642), Call(rad_3565, V.Undef, p_3642));
}, 1, "", true)), "sort", ref _ic[1778], Fn((V _arrowThis3635, int _argc3627, V a_3633, V b_3634, V _a3631, V _a3632, V[] _rest3628) => {
return ((V)((ToNum(GetIdx(a_3633, 0D)) - ToNum(GetIdx(b_3634, 0D)))));
}, 2, "", true));
return Fn((V _arrowThis3651, int _argc3644, V a_3650, V _a3647, V _a3648, V _a3649, V[] _rest3645) => {
if (Le(a_3650, GetIdx(GetIdx(A_3626, 0D), 0D))) {
return GetIdx(GetIdx(A_3626, 0D), 1D);
}
{
double i_3652 = 0;
i_3652 = 1D;
while (true) {
if (!(Lt(((V)(i_3652)), GetC(A_3626, "length", ref _ic[1779])))) break;
if (Le(a_3650, GetIdx(GetIdx(A_3626, i_3652), 0D))) {
return Call(lerp_15, V.Undef, GetIdx(GetIdx(A_3626, (i_3652 - 1D)), 1D), GetIdx(GetIdx(A_3626, i_3652), 1D), ((V)(((ToNum(a_3650) - ToNum(GetIdx(GetIdx(A_3626, (i_3652 - 1D)), 0D))) / (ToNum(GetIdx(GetIdx(A_3626, i_3652), 0D)) - ToNum(GetIdx(GetIdx(A_3626, (i_3652 - 1D)), 0D)))))));
}
i_3652++;
}
}
return GetIdx(GetIdx(A_3626, (ToNum(GetC(A_3626, "length", ref _ic[1780])) - 1D)), 1D);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3569 = new ArrBuilder().Add(c0_3562).Spread(V_3566).Add(c1_3563).V;
rv0_3570 = Call(prof_3568, V.Undef, rim_3569);
rt_3571 = Call(prof_3568, V.Undef, T_3567);
aE_3572 = System.Math.Abs(ToNum(Call(ang_3564, V.Undef, c0_3562)));
yc_3573 = (ToNum(Add(GetIdx(c0_3562, 1D), GetIdx(c1_3563, 1D))) / 2D);
rv_3574 = Fn((V _arrowThis3661, int _argc3654, V a_3660, V _a3657, V _a3658, V _a3659, V[] _rest3655) => {
return ((System.Math.Abs(ToNum(a_3660)) <= aE_3572) ? Call(rv0_3570, V.Undef, a_3660) : ((V)(((yc_3573 - ToNum(GetIdx(C_3557, 1D))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3660))))))));
}, 1, "", true);
zr_3575 = Fn((V _arrowThis3669, int _argc3662, V a_3668, V _a3665, V _a3666, V _a3667, V[] _rest3663) => {
return ((V)((ToNum(Add(zc_3558, ((V)((ToNum((!GetC(H_3556, "zt", ref _ic[1782]).IsNullish ? GetC(H_3556, "zt", ref _ic[1781]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_3668)))))))) - (ToNum((!GetC(H_3556, "zb", ref _ic[1784]).IsNullish ? GetC(H_3556, "zb", ref _ic[1783]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_3668))))))));
}, 1, "", true);
sh_3576 = FnTup((V _arrowThis3680, int _argc3670, V a_3676, V b_3677, V r_3678, V rz_3679, V[] _rest3671) => {
return new Tup(Add(GetIdx(C_3557, 0D), ((V)(((ToNum(r_3678) * FdLibm.Cos(ToNum(b_3677))) * FdLibm.Sin(ToNum(a_3676)))))), ((V)((ToNum(GetIdx(C_3557, 1D)) - ((ToNum(r_3678) * FdLibm.Cos(ToNum(b_3677))) * FdLibm.Cos(ToNum(a_3676)))))), ((V)(((ToNum(zc_3558) - (ToNum(rz_3679) * FdLibm.Sin(ToNum(b_3677)))) + ((ToNum(Call(zr_3575, V.Undef, a_3676)) - ToNum(zc_3558)) * FdLibm.Cos(ToNum(b_3677)))))));
}, 4, "", true);
nrm_3577 = FnTup((V _arrowThis3689, int _argc3681, V a_3687, V b_3688, V _a3685, V _a3686, V[] _rest3682) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_3688)) * FdLibm.Sin(ToNum(a_3687))))), ((V)(((-FdLibm.Cos(ToNum(b_3688))) * FdLibm.Cos(ToNum(a_3687))))), ((V)((-FdLibm.Sin(ToNum(b_3688))))));
}, 2, "", true);
A_3578 = InvokeC(InvokeC(rim_3569, "map", ref _ic[1786], ang_3564), "concat", ref _ic[1787], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[1785], Fn((V _arrowThis3697, int _argc3690, V k_3696, V _a3693, V _a3694, V _a3695, V[] _rest3691) => {
return ((V)((aE_3572 + ((ToNum(k_3696) * (TAU_12 - (2D * aE_3572))) / 4D))));
}, 1, "", true)));
B_3579 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _ic[1788], Fn((V _arrowThis3705, int _argc3698, V d_3704, V _a3701, V _a3702, V _a3703, V[] _rest3699) => {
return ((V)((ToNum(d_3704) * D2R_11)));
}, 1, "", true));
G_3580 = InvokeC(B_3579, "map", ref _ic[1790], Fn((V _arrowThis3713, int _argc3706, V b_3712, V _a3709, V _a3710, V _a3711, V[] _rest3707) => {
return InvokeC(A_3578, "map", ref _ic[1789], FnTup((V _arrowThis3721, int _argc3714, V a_3720, V _a3717, V _a3718, V _a3719, V[] _rest3715) => {
return CallT(sh_3576, V.Undef, a_3720, b_3712, Call(rv_3574, V.Undef, a_3720), RZ_3559);
}, 1, "", true));
}, 1, "", true));
QN_3581 = InvokeC(InvokeC(B_3579, "slice", ref _ic[1793], ((V)(0D)), ((V)((-1D)))), "map", ref _ic[1794], Fn((V _arrowThis3730, int _argc3722, V b_3728, V j_3729, V _a3726, V _a3727, V[] _rest3723) => {
return InvokeC(A_3578, "map", ref _ic[1792], FnTup((V _arrowThis3739, int _argc3731, V a_3737, V i_3738, V _a3735, V _a3736, V[] _rest3732) => {
V a2_3740 = default;
a2_3740 = GetIdx(A_3578, (ToNum(Add(i_3738, ((V)(1D)))) % ToNum(GetC(A_3578, "length", ref _ic[1791]))));
if (Lt(a2_3740, a_3737)) {
a2_3740 = Add(a2_3740, ((V)(TAU_12)));
}
return CallT(nrm_3577, V.Undef, ((V)((ToNum(Add(a_3737, a2_3740)) / 2D))), ((V)((ToNum(Add(b_3728, GetK(B_3579, Add(j_3729, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3582 = Arr();
{
double k_3741 = 0;
k_3741 = 0D;
while (true) {
if (!(Lt(((V)(k_3741)), GetC(T_3567, "length", ref _ic[1795])))) break;
V b1_3743 = default;
V b2_3744 = default;
V t_3745 = default;
double len_3746 = 0;
b1_3743 = GetIdx(V_3566, k_3741);
b2_3744 = GetIdx(V_3566, (k_3741 + 1D));
t_3745 = GetIdx(T_3567, k_3741);
len_3746 = (ToNum(Call(rad_3565, V.Undef, t_3745)) - (ToNum(Add(Call(rad_3565, V.Undef, b1_3743), Call(rad_3565, V.Undef, b2_3744))) / 2D));
InvokeC(sp_3582, "push", ref _ic[1799], NewObj(6).Put("b1", Arr(GetIdx(b1_3743, 0D), GetIdx(b1_3743, 1D), Call(zr_3575, V.Undef, Call(ang_3564, V.Undef, b1_3743)))).Put("b2", Arr(GetIdx(b2_3744, 0D), GetIdx(b2_3744, 1D), Call(zr_3575, V.Undef, Call(ang_3564, V.Undef, b2_3744)))).Put("t", Arr(GetIdx(t_3745, 0D), GetIdx(t_3745, 1D), ((V)((ToNum(Call(zr_3575, V.Undef, Call(ang_3564, V.Undef, t_3745))) - (len_3746 * ToNum(Add((!GetC(H_3556, "tilt", ref _ic[1797]).IsNullish ? GetC(H_3556, "tilt", ref _ic[1796]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3564, V.Undef, t_3745))))))))))))))).Put("n", Call(nrm_3577, V.Undef, Call(ang_3564, V.Undef, t_3745), ((V)(0D)))).Put("len", ((V)(len_3746))).Put("i", GetC(sp_3582, "length", ref _ic[1798])).V);
k_3741++;
}
}
InvokeC((GetC(H_3556, "rows", ref _ic[1803]) is var _t3771 && Truthy(_t3771) ? _t3771 : Arr()), "forEach", ref _ic[1804], Fn((V _arrowThis3760, int _argc3747, V _a3749, V _a3750, V _a3751, V _a3752, V[] _rest3748) => {
double b_3761 = 0;
V full_3762 = default;
double stp_3763 = 0;
double a0_3764 = 0;
V bd_3755 = default;
V m_3757 = default;
V am_3759 = default;
{ V _t3753 = ListOf(_a3749);
{ V _t3754 = GetIdx(_t3753, 0D);
bd_3755 = _t3754; }
{ V _t3756 = GetIdx(_t3753, 1D);
m_3757 = _t3756; }
{ V _t3758 = GetIdx(_t3753, 2D);
am_3759 = _t3758; }
}
b_3761 = (ToNum(bd_3755) * D2R_11);
full_3762 = (GeN(am_3759, 180D) ? V.True : V.False);
stp_3763 = (((Truthy(full_3762) ? 360D : (2D * ToNum(am_3759))) / ToNum(m_3757)) * D2R_11);
a0_3764 = (Truthy(full_3762) ? (-System.Math.PI) : ((-ToNum(am_3759)) * D2R_11));
{
double j_3765 = 0;
j_3765 = 0D;
while (true) {
if (!(Lt(((V)(j_3765)), m_3757))) break;
double a_3767 = 0;
double da_3768 = 0;
double len_3769 = 0;
a_3767 = (a0_3764 + ((j_3765 + 0.5) * stp_3763));
da_3768 = (stp_3763 / 2D);
len_3769 = Max(2D, ((ToNum(Call(rt_3571, V.Undef, ((V)(a_3767)))) - ToNum(Call(rv_3574, V.Undef, ((V)(a_3767))))) * ToNum((GetC(H_3556, "lk", ref _ic[1800]) is var _t3770 && Truthy(_t3770) ? _t3770 : ((V)(0.9))))));
InvokeC(sp_3582, "push", ref _ic[1802], NewObj(6).Put("b1", Call(sh_3576, V.Undef, ((V)((a_3767 - da_3768))), ((V)(b_3761)), Call(rv_3574, V.Undef, ((V)((a_3767 - da_3768)))), RZ_3559)).Put("b2", Call(sh_3576, V.Undef, ((V)((a_3767 + da_3768))), ((V)(b_3761)), Call(rv_3574, V.Undef, ((V)((a_3767 + da_3768)))), RZ_3559)).Put("t", Call(sh_3576, V.Undef, ((V)(a_3767)), ((V)(b_3761)), Add(Call(rv_3574, V.Undef, ((V)(a_3767))), ((V)(len_3769))), Add(RZ_3559, ((V)(len_3769))))).Put("n", Call(nrm_3577, V.Undef, ((V)(a_3767)), ((V)(b_3761)))).Put("len", ((V)(len_3769))).Put("i", GetC(sp_3582, "length", ref _ic[1801])).V);
j_3765++;
}
}
return default;
}, 1, "", true));
return NewObj(5).Put("A", A_3578).Put("B", B_3579).Put("G", G_3580).Put("QN", QN_3581).Put("sp", InvokeC(sp_3582, "map", ref _ic[1811], Fn((V _arrowThis3779, int _argc3772, V s_3778, V _a3775, V _a3776, V _a3777, V[] _rest3773) => {
return Object_assign(s_3778, NewObj(1).Put("w", ((V)((Hypot((ToNum(GetIdx(GetC(s_3778, "b2", ref _ic[1805]), 0D)) - ToNum(GetIdx(GetC(s_3778, "b1", ref _ic[1806]), 0D))), (ToNum(GetIdx(GetC(s_3778, "b2", ref _ic[1807]), 1D)) - ToNum(GetIdx(GetC(s_3778, "b1", ref _ic[1808]), 1D))), (ToNum(GetIdx(GetC(s_3778, "b2", ref _ic[1809]), 2D)) - ToNum(GetIdx(GetC(s_3778, "b1", ref _ic[1810]), 2D)))) / 2D)))).V);
}, 1, "", true))).V;
return default;
}, 1, "hogBuild", false);
loop_69 = Fn((V _self3780, int _argc3781, V now_3787, V _a3784, V _a3785, V _a3786, V[] _rest3782) => {
V SP_3788 = default;
V N_3789 = default;
double F_3790 = 0;
double j_3791 = 0;
V c0_3792 = default;
if (_self3780.IsNullish) _self3780 = GlobalV;
SP_3788 = GetC(G("window"), "SquishPerf", ref _ic[1812]);
if (Truthy((SP_3788 is var _t3793 && !Truthy(_t3793) ? _t3793 : GetC(SP_3788, "freeze", ref _ic[1813])))) {
V back_3794 = default;
if (Truthy(raf_66)) {
Call(G("cancelAnimationFrame"), V.Undef, raf_66);
}
raf_66 = ((V)(0D));
last_67 = now_3787;
Call(G("clearTimeout"), V.Undef, GetC(loop_69, "fz", ref _ic[1815]));
back_3794 = Fn((V _arrowThis3801, int _argc3795, V _a3797, V _a3798, V _a3799, V _a3800, V[] _rest3796) => {
if (Truthy(GetC(SP_3788, "freeze", ref _ic[1816]))) {
Set(loop_69, "fz", Call(G("setTimeout"), V.Undef, back_3794, ((V)(120D))));
return default;
}
if (Truthy(((!(Truthy(raf_66)) ? V.True : V.False) is var _t3802 && !Truthy(_t3802) ? _t3802 : GetC(ALL_65, "size", ref _ic[1817])))) {
raf_66 = Call(G("requestAnimationFrame"), V.Undef, loop_69);
}
return default;
}, 0, "", true);
Set(loop_69, "fz", Call(G("setTimeout"), V.Undef, back_3794, ((V)(120D))));
return default;
}
raf_66 = (Truthy(GetC(ALL_65, "size", ref _ic[1818])) ? Call(G("requestAnimationFrame"), V.Undef, loop_69) : ((V)(0D)));
N_3789 = (Truthy((SP_3788 is var _t3803 && !Truthy(_t3803) ? _t3803 : GetC(SP_3788, "rigStride", ref _ic[1820]))) ? InvokeC(SP_3788, "rigStride", ref _ic[1819]) : ((V)(1D)));
F_3790 = ToNum(Set(loop_69, "f", ((V)((ToNum(Add((GetC(loop_69, "f", ref _ic[1821]) is var _t3804 && Truthy(_t3804) ? _t3804 : ((V)(0D))), ((V)(1D)))) % 997920D)))));
j_3791 = 0D;
last_67 = now_3787;
c0_3792 = InvokeC(G("performance"), "now", ref _ic[1822]);
InvokeC(ALL_65, "forEach", ref _ic[1832], Fn((V _arrowThis3812, int _argc3805, V I_3811, V _a3808, V _a3809, V _a3810, V[] _rest3806) => {
double dt_3813 = 0;
if (Truthy(GetC(I_3811, "sqHold", ref _ic[1823]))) {
return default;
}
if (NumTruthy(((j_3791++ + F_3790) % ToNum(N_3789)))) {
return default;
}
if (Truthy((GetC(I_3811, "key", ref _ic[1824]) is var _t3814 && !Truthy(_t3814) ? _t3814 : GetC(G("window"), "SquishLazy", ref _ic[1825])))) {
InvokeC(GetC(G("window"), "SquishLazy", ref _ic[1827]), "need", ref _ic[1828], GetC(I_3811, "key", ref _ic[1826]));
}
dt_3813 = H374(((ToNum(now_3787) - ToNum((GetC(I_3811, "sqT", ref _ic[1829]) is var _t3815 && Truthy(_t3815) ? _t3815 : ((V)((ToNum(now_3787) - (16D * ToNum(N_3789)))))))) / 1000D), 0.001, (1D / 20D));
Set(I_3811, "sqT", now_3787);
try {
Call(tick_59, V.Undef, I_3811, now_3787, ((V)(dt_3813)));
} catch (System.Exception _ex3816) {
V e_3817 = default;
e_3817 = Caught(_ex3816);
if (!(Truthy(GetC(I_3811, "err", ref _ic[1830])))) {
Set(I_3811, "err", ((V)(1D)));
InvokeC(G("console"), "error", ref _ic[1831], ((V)("RiveRig")), e_3817);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_3788 is var _t3818 && !Truthy(_t3818) ? _t3818 : GetC(SP_3788, "rigCost", ref _ic[1833])) is var _t3819 && !Truthy(_t3819) ? _t3819 : ((V)(j_3791))))) {
InvokeC(SP_3788, "rigCost", ref _ic[1835], ((V)((ToNum(InvokeC(G("performance"), "now", ref _ic[1834])) - ToNum(c0_3792)))), N_3789);
}
return default;
}, 1, "loop", false);
rgbOf_78 = FnTup((V _self3820, int _argc3821, V e_3827, V _a3824, V _a3825, V _a3826, V[] _rest3822) => {
if (_self3820.IsNullish) _self3820 = GlobalV;
try {
V f_3828 = default;
V m_3829 = default;
f_3828 = (GetC(Call(G("getComputedStyle"), V.Undef, e_3827), "fill", ref _ic[1836]) is var _t3830 && Truthy(_t3830) ? _t3830 : ((V)("")));
m_3829 = InvokeC(f_3828, "match", ref _ic[1837], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_3829)) {
V svg_3831 = default;
V g_3832 = default;
V cs_3833 = default;
svg_3831 = GetC(e_3827, "ownerSVGElement", ref _ic[1838]);
g_3832 = (svg_3831 is var _t3834 && !Truthy(_t3834) ? _t3834 : InvokeC(svg_3831, "querySelector", ref _ic[1839], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetIdx(m_3829, 1D)).S("\"]").End()))));
{
double i_3835 = 0;
i_3835 = 0D;
while (true) {
if (!(Truthy(((((i_3835 < 3D) ? V.True : V.False) is var _t3837 && !Truthy(_t3837) ? _t3837 : g_3832) is var _t3838 && !Truthy(_t3838) ? _t3838 : (!(Truthy(InvokeC(g_3832, "querySelector", ref _ic[1840], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_3839 = default;
hr_3839 = InvokeC(((InvokeC(g_3832, "getAttribute", ref _ic[1841], ((V)("href"))) is var _t3840 && Truthy(_t3840) ? _t3840 : InvokeC(g_3832, "getAttribute", ref _ic[1842], ((V)("xlink:href")))) is var _t3841 && Truthy(_t3841) ? _t3841 : ((V)(""))), "slice", ref _ic[1843], ((V)(1D)));
g_3832 = (Truthy(hr_3839) ? InvokeC(svg_3831, "querySelector", ref _ic[1844], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_3839).S("\"]").End()))) : V.Null);
i_3835++;
}
}
cs_3833 = (Truthy(g_3832) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_3832, "querySelectorAll", ref _ic[1846], ((V)("stop")))).V, "map", ref _ic[1847], FnTup((V _arrowThis3849, int _argc3842, V s_3848, V _a3845, V _a3846, V _a3847, V[] _rest3843) => {
return CallT(rgbP_77, V.Undef, GetC(Call(G("getComputedStyle"), V.Undef, s_3848), "stopColor", ref _ic[1845]));
}, 1, "", true)), "filter", ref _ic[1848], G("Boolean")) : Arr());
if (!(Truthy(GetC(cs_3833, "length", ref _ic[1849])))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1852], Fn((V _arrowThis3857, int _argc3850, V i_3856, V _a3853, V _a3854, V _a3855, V[] _rest3851) => {
return ((V)((ToNum(InvokeC(cs_3833, "reduce", ref _ic[1850], Fn((V _arrowThis3866, int _argc3858, V a_3864, V c_3865, V _a3862, V _a3863, V[] _rest3859) => {
return Add(a_3864, GetK(c_3865, i_3856));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(cs_3833, "length", ref _ic[1851])))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_77, V.Undef, f_3828) is var _t3867 && Truthy(_t3867) ? _t3867 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex3868) {
V x_3869 = default;
x_3869 = Caught(_ex3868);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_79 = FnTup((V _self3870, int _argc3871, V _a3873, V _a3874, V _a3875, V _a3876, V[] _rest3872) => {
double mx_3884 = 0;
double mn_3885 = 0;
double l_3886 = 0;
double h_3887 = 0;
double s_3888 = 0;
V r_3879 = default;
V g_3881 = default;
V b_3883 = default;
if (_self3870.IsNullish) _self3870 = GlobalV;
{ V _t3877 = ListOf(_a3873);
{ V _t3878 = GetIdx(_t3877, 0D);
r_3879 = _t3878; }
{ V _t3880 = GetIdx(_t3877, 1D);
g_3881 = _t3880; }
{ V _t3882 = GetIdx(_t3877, 2D);
b_3883 = _t3882; }
}
r_3879 = ((V)((ToNum(r_3879) / 255D)));
g_3881 = ((V)((ToNum(g_3881) / 255D)));
b_3883 = ((V)((ToNum(b_3883) / 255D)));
mx_3884 = Max(ToNum(r_3879), ToNum(g_3881), ToNum(b_3883));
mn_3885 = Min(ToNum(r_3879), ToNum(g_3881), ToNum(b_3883));
l_3886 = ((mx_3884 + mn_3885) / 2D);
h_3887 = 0D;
s_3888 = 0D;
if ((mx_3884 != mn_3885)) {
double d_3889 = 0;
d_3889 = (mx_3884 - mn_3885);
s_3888 = ((l_3886 > 0.5) ? (d_3889 / ((2D - mx_3884) - mn_3885)) : (d_3889 / (mx_3884 + mn_3885)));
h_3887 = (SEqN(r_3879, mx_3884) ? (((ToNum(g_3881) - ToNum(b_3883)) / d_3889) + (Lt(g_3881, b_3883) ? 6D : 0D)) : (SEqN(g_3881, mx_3884) ? (((ToNum(b_3883) - ToNum(r_3879)) / d_3889) + 2D) : (((ToNum(r_3879) - ToNum(g_3881)) / d_3889) + 4D)));
h_3887 = (h_3887 / 6D);
}
return new Tup(((V)(h_3887)), ((V)(s_3888)), ((V)(l_3886)));
return default;
}, 1, "hsl", false);
hex_80 = Fn((V _self3890, int _argc3891, V _a3893, V _a3894, V _a3895, V _a3896, V[] _rest3892) => {
V f_3904 = default;
V h_3899 = default;
V s_3901 = default;
V l_3903 = default;
if (_self3890.IsNullish) _self3890 = GlobalV;
{ V _t3897 = ListOf(_a3893);
{ V _t3898 = GetIdx(_t3897, 0D);
h_3899 = _t3898; }
{ V _t3900 = GetIdx(_t3897, 1D);
s_3901 = _t3900; }
{ V _t3902 = GetIdx(_t3897, 2D);
l_3903 = _t3902; }
}
f_3904 = Fn((V _arrowThis3912, int _argc3905, V n_3911, V _a3908, V _a3909, V _a3910, V[] _rest3906) => {
double k_3913 = 0;
double a_3914 = 0;
k_3913 = (ToNum(Add(n_3911, ((V)((ToNum(h_3899) * 12D))))) % 12D);
a_3914 = (ToNum(s_3901) * Min(ToNum(l_3903), (1D - ToNum(l_3903))));
return ((V)(Round((255D * (ToNum(l_3903) - (a_3914 * Max((-1D), Min((k_3913 - 3D), (9D - k_3913), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_3904, V.Undef, ((V)(0D))), Call(f_3904, V.Undef, ((V)(8D))), Call(f_3904, V.Undef, ((V)(4D)))), "map", ref _ic[1855], Fn((V _arrowThis3922, int _argc3915, V v_3921, V _a3918, V _a3919, V _a3920, V[] _rest3916) => {
return InvokeC(InvokeC(v_3921, "toString", ref _ic[1853], ((V)(16D))), "padStart", ref _ic[1854], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _ic[1856], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_84 = Fn((V _self3923, int _argc3924, V I_3930, V k_3931, V _a3928, V _a3929, V[] _rest3925) => {
V E_3932 = default;
if (_self3923.IsNullish) _self3923 = GlobalV;
E_3932 = (GetC(I_3930, "E", ref _ic[1857]) is var _t3933 && Truthy(_t3933) ? _t3933 : NewObj(0).V);
if (SEqS(k_3931, "head")) {
return GetC(E_3932, "skull", ref _ic[1858]);
}
if (SEqS(k_3931, "body")) {
return GetC(E_3932, "body", ref _ic[1859]);
}
if (SEqS(k_3931, "mane")) {
return GetC(E_3932, "mane", ref _ic[1860]);
}
if (SEqS(k_3931, "tail")) {
return GetC(E_3932, "tailF", ref _ic[1861]);
}
if ((SEqS(k_3931, "armL") || SEqS(k_3931, "armR"))) {
return (GetC(E_3932, "arms", ref _ic[1862]) is var _t3934 && !Truthy(_t3934) ? _t3934 : GetIdx(GetC(E_3932, "arms", ref _ic[1863]), (SEqS(k_3931, "armL") ? 0D : 1D)));
}
if ((SEqS(k_3931, "footL") || SEqS(k_3931, "footR"))) {
return ((GetC(E_3932, "feet", ref _ic[1864]) is var _t3935 && !Truthy(_t3935) ? _t3935 : GetIdx(GetC(E_3932, "feet", ref _ic[1865]), (SEqS(k_3931, "footL") ? 0D : 1D))) is var _t3936 && !Truthy(_t3936) ? _t3936 : GetC(GetIdx(GetC(E_3932, "feet", ref _ic[1866]), (SEqS(k_3931, "footL") ? 0D : 1D)), "f", ref _ic[1867]));
}
if ((SEqS(k_3931, "earL") || SEqS(k_3931, "earR"))) {
V e_3937 = default;
e_3937 = InvokeC((GetC(E_3932, "ears", ref _ic[1872]) is var _t3947 && Truthy(_t3947) ? _t3947 : Arr()), "find", ref _ic[1873], Fn((V _arrowThis3945, int _argc3938, V x_3944, V _a3941, V _a3942, V _a3943, V[] _rest3939) => {
return (GetC(x_3944, "o", ref _ic[1868]) is var _t3946 && !Truthy(_t3946) ? _t3946 : (SEq(GetC(GetC(x_3944, "o", ref _ic[1869]), "parentNode", ref _ic[1870]), GetK(GetC(I_3930, "pg", ref _ic[1871]), k_3931)) ? V.True : V.False));
}, 1, "", true));
return (e_3937 is var _t3948 && !Truthy(_t3948) ? _t3948 : GetC(e_3937, "o", ref _ic[1874]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_86 = Fn((V _self3949, int _argc3950, V I_3956, V _a3953, V _a3954, V _a3955, V[] _rest3951) => {
V LK_3957 = default;
V L_3958 = default;
if (_self3949.IsNullish) _self3949 = GlobalV;
LK_3957 = (!GetC(I_3956, "lookM", ref _ic[1876]).IsNullish ? GetC(I_3956, "lookM", ref _ic[1875]) : ((V)(LOOK_76)));
L_3958 = (Truthy(LK_3957) ? Object_assign(NewObj(0).V, (GetC(I_3956, "sceneL", ref _ic[1877]) is var _t3959 && Truthy(_t3959) ? _t3959 : LOOK0_74), (GetK(MODES_75, LK_3957) is var _t3960 && Truthy(_t3960) ? _t3960 : NewObj(0).V)) : V.Null);
if (Truthy((L_3958 is var _t3961 && !Truthy(_t3961) ? _t3961 : (SEq(GetC(L_3958, "lineC", ref _ic[1878]), V.Null) ? V.True : V.False)))) {
Delete(L_3958, "lineC");
}
if (Truthy(((L_3958 is var _t3962 && !Truthy(_t3962) ? _t3962 : (GetC(L_3958, "face", ref _ic[1879]).IsNullish ? V.True : V.False)) is var _t3963 && !Truthy(_t3963) ? _t3963 : InvokeC(FACE_85, "has", ref _ic[1881], GetC(I_3956, "key", ref _ic[1880]))))) {
Set(L_3958, "face", InvokeC(FACE_85, "get", ref _ic[1883], GetC(I_3956, "key", ref _ic[1882])));
}
Set(I_3956, "curL", L_3958);
if (Truthy(GetC(I_3956, "root", ref _ic[1884]))) {
Call(setLight_93, V.Undef, I_3956, L_3958);
}
Set(I_3956, "olDirty", ((V)(1D)));
return default;
}, 1, "applyLook", false);
faceLines_87 = Fn((V _self3964, int _argc3965, V I_3971, V L_3972, V _a3969, V _a3970, V[] _rest3966) => {
V E_3973 = default;
V fw_3974 = default;
V NS_3975 = default;
V one_3976 = default;
if (_self3964.IsNullish) _self3964 = GlobalV;
E_3973 = (GetC(I_3971, "E", ref _ic[1885]) is var _t3977 && Truthy(_t3977) ? _t3977 : NewObj(0).V);
fw_3974 = ((L_3972 is var _t3978 && !Truthy(_t3978) ? _t3978 : GetC(L_3972, "face", ref _ic[1886])) is var _t3979 && Truthy(_t3979) ? _t3979 : ((V)(0D)));
NS_3975 = ((V)("http://www.w3.org/2000/svg"));
Set(I_3971, "faceW", fw_3974);
one_3976 = Fn((V _arrowThis3988, int _argc3980, V e_3986, V w_3987, V _a3984, V _a3985, V[] _rest3981) => {
if (!(Truthy(e_3986))) {
return default;
}
if (Truthy(fw_3974)) {
InvokeC(e_3986, "setAttribute", ref _ic[1887], ((V)("stroke")), Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, e_3986)));
InvokeC(e_3986, "setAttribute", ref _ic[1888], ((V)("stroke-width")), ((V)(H378(ToNum(w_3987)))));
InvokeC(e_3986, "setAttribute", ref _ic[1889], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_3986, "setAttribute", ref _ic[1890], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _ic[1892], Fn((V _arrowThis3996, int _argc3989, V a_3995, V _a3992, V _a3993, V _a3994, V[] _rest3990) => {
return InvokeC(e_3986, "removeAttribute", ref _ic[1891], a_3995);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_3976, V.Undef, GetC(E_3973, "nose", ref _ic[1893]), ((V)((ToNum(fw_3974) * 1.7))));
Call(one_3976, V.Undef, GetC(E_3973, "mopen", ref _ic[1894]), ((V)((ToNum(fw_3974) * 1.7))));
if (Truthy(GetC(E_3973, "muzzle", ref _ic[1895]))) {
Call(one_3976, V.Undef, GetC(E_3973, "muzzle", ref _ic[1896]), ((V)((ToNum(fw_3974) * 1.6))));
if (Truthy(fw_3974)) {
InvokeC(GetC(E_3973, "muzzle", ref _ic[1899]), "setAttribute", ref _ic[1900], ((V)("stroke")), Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, (GetC(E_3973, "skull", ref _ic[1897]) is var _t3997 && Truthy(_t3997) ? _t3997 : GetC(E_3973, "muzzle", ref _ic[1898])))));
InvokeC(GetC(E_3973, "muzzle", ref _ic[1901]), "setAttribute", ref _ic[1902], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_3973, "muzzle", ref _ic[1903]), "removeAttribute", ref _ic[1904], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_3973, "mouth", ref _ic[1905]))) {
if (GetC(I_3971, "mouthW0", ref _ic[1906]).IsNullish) {
Set(I_3971, "mouthW0", (InvokeC(GetC(E_3973, "mouth", ref _ic[1907]), "getAttribute", ref _ic[1908], ((V)("stroke-width"))) is var _t3998 && Truthy(_t3998) ? _t3998 : ((V)("1.2"))));
}
InvokeC(GetC(E_3973, "mouth", ref _ic[1912]), "setAttribute", ref _ic[1913], ((V)("stroke-width")), (Truthy(fw_3974) ? ((V)(H378(Max(ToNum(GetC(I_3971, "mouthW0", ref _ic[1909])), (ToNum(GetC(I_3971, "mouthW0", ref _ic[1910])) + (ToNum(fw_3974) * 0.55)))))) : GetC(I_3971, "mouthW0", ref _ic[1911])));
}
InvokeC((GetC(E_3973, "eyes", ref _ic[1928]) is var _t4019 && Truthy(_t4019) ? _t4019 : Arr()), "forEach", ref _ic[1929], Fn((V _arrowThis4006, int _argc3999, V o_4005, V _a4002, V _a4003, V _a4004, V[] _rest4000) => {
if (!(Truthy(GetC(o_4005, "e", ref _ic[1914])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4005, "ring", ref _ic[1915]))) ? V.True : V.False) is var _t4007 && !Truthy(_t4007) ? _t4007 : fw_3974))) {
Set(o_4005, "ring", InvokeC(G("document"), "createElementNS", ref _ic[1916], NS_3975, ((V)("path"))));
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _ic[1919], Fn((V _arrowThis4018, int _argc4008, V k_4014, V v_4015, V i_4016, V a_4017, V[] _rest4009) => {
if (NumTruthy((ToNum(i_4016) % 2D))) {
InvokeC(GetC(o_4005, "ring", ref _ic[1917]), "setAttribute", ref _ic[1918], GetIdx(a_4017, (ToNum(i_4016) - 1D)), v_4015);
}
return k_4014;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4005, "e", ref _ic[1921]), "before", ref _ic[1922], GetC(o_4005, "ring", ref _ic[1920]));
Set(o_4005, "ringD", V.Null);
}
if (Truthy(GetC(o_4005, "ring", ref _ic[1923]))) {
Set(GetC(GetC(o_4005, "ring", ref _ic[1924]), "style", ref _ic[1925]), "display", ((V)((Truthy(fw_3974) ? "" : "none"))));
InvokeC(GetC(o_4005, "ring", ref _ic[1926]), "setAttribute", ref _ic[1927], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_88 = Fn((V _self4020, int _argc4021, V e_4027, V x_4028, V y_4029, V _a4026, V[] _rest4022) => {
V s_4030 = default;
V q_4031 = default;
if (_self4020.IsNullish) _self4020 = GlobalV;
s_4030 = GetC(e_4027, "ownerSVGElement", ref _ic[1930]);
if ((!(Truthy(s_4030)) || !(Truthy(GetC(s_4030, "createSVGPoint", ref _ic[1931]))))) {
return New(G("DOMPoint"), x_4028, y_4029);
}
q_4031 = InvokeC(s_4030, "createSVGPoint", ref _ic[1932]);
Set(q_4031, "x", x_4028);
Set(q_4031, "y", y_4029);
return q_4031;
return default;
}, 3, "sqSvgPt", false);
outlineEls_89 = Fn((V _self4032, int _argc4033, V I_4039, V _a4036, V _a4037, V _a4038, V[] _rest4034) => {
V root_4040 = default;
V els_4041 = default;
V info_4042 = default;
V all_4043 = default;
V late_4044 = default;
V tubes_4045 = default;
V filledT_4046 = default;
V rb_4047 = default;
double RA_4048 = 0;
V each_4049 = default;
V RSE_4050 = default;
V PART_4051 = default;
V roleOf_4052 = default;
V footOf_4053 = default;
V BE_4054 = default;
V fillA_4055 = default;
V @out_4056 = default;
V R0_4057 = default;
V rs_4058 = default;
V grp_4059 = default;
double ci_4060 = 0;
V tb_4061 = default;
if (_self4032.IsNullish) _self4032 = GlobalV;
root_4040 = (GetC(I_4039, "root", ref _ic[1933]) is var _t4062 && Truthy(_t4062) ? _t4062 : GetC(I_4039, "art", ref _ic[1934]));
if (((!(Truthy(root_4040)) || !(Truthy(GetC(root_4040, "getCTM", ref _ic[1935])))) || !(Truthy(InvokeC(root_4040, "getCTM", ref _ic[1936]))))) {
return V.Null;
}
els_4041 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4040, "querySelectorAll", ref _ic[1938], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _ic[1939], Fn((V _arrowThis4070, int _argc4063, V e_4069, V _a4066, V _a4067, V _a4068, V[] _rest4064) => {
return (!(Truthy(InvokeC(e_4069, "closest", ref _ic[1937], ((V)("defs,clipPath,mask,pattern,[data-lt]"))))) ? V.True : V.False);
}, 1, "", true));
info_4042 = Arr();
all_4043 = Arr();
late_4044 = Arr();
tubes_4045 = Arr();
filledT_4046 = New(G("Set"));
rb_4047 = InvokeC(root_4040, "getBoundingClientRect", ref _ic[1940]);
RA_4048 = Max(1D, (ToNum(GetC(rb_4047, "width", ref _ic[1941])) * ToNum(GetC(rb_4047, "height", ref _ic[1942]))));
each_4049 = Arr();
RSE_4050 = Call(Fn((V _arrowThis4078, int _argc4071, V q_4077, V _a4074, V _a4075, V _a4076, V[] _rest4072) => {
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4077, "a", ref _ic[1944])) * ToNum(GetC(q_4077, "d", ref _ic[1945]))) - (ToNum(GetC(q_4077, "b", ref _ic[1946])) * ToNum(GetC(q_4077, "c", ref _ic[1947])))))))) is var _t4079 && Truthy(_t4079) ? _t4079 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4040, "getCTM", ref _ic[1943]));
PART_4051 = New(G("Set"), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4052 = New(G("Map"));
InvokeC((GetC(I_4039, "items", ref _ic[1955]) is var _t4090 && Truthy(_t4090) ? _t4090 : Arr()), "forEach", ref _ic[1956], Fn((V _arrowThis4087, int _argc4080, V q_4086, V _a4083, V _a4084, V _a4085, V[] _rest4081) => {
if (Truthy((q_4086 is var _t4088 && !Truthy(_t4088) ? _t4088 : GetC(q_4086, "e", ref _ic[1948])))) {
InvokeC(roleOf_4052, "set", ref _ic[1954], GetC(q_4086, "e", ref _ic[1949]), (InvokeC(PART_4051, "has", ref _ic[1951], GetC(q_4086, "role", ref _ic[1950])) is var _t4089 && Truthy(_t4089) ? _t4089 : InvokeC(PART_4051, "has", ref _ic[1953], GetC(q_4086, "pet", ref _ic[1952]))));
}
return default;
}, 1, "", true));
footOf_4053 = New(G("Map"));
BE_4054 = ((!(Truthy(GetC(I_4039, "generic", ref _ic[1957]))) ? V.True : V.False) is var _t4091 && !Truthy(_t4091) ? _t4091 : GetC(I_4039, "E", ref _ic[1958]));
if (Truthy(BE_4054)) {
InvokeC(InvokeC(Arr(GetC(BE_4054, "skull", ref _ic[1964]), GetC(BE_4054, "tailF", ref _ic[1965])), "concat", ref _ic[1966], (GetC(BE_4054, "arms", ref _ic[1960]) is var _t4100 && Truthy(_t4100) ? _t4100 : Arr()), InvokeC((GetC(BE_4054, "ears", ref _ic[1962]) is var _t4110 && Truthy(_t4110) ? _t4110 : Arr()), "map", ref _ic[1963], Fn((V _arrowThis4108, int _argc4101, V x_4107, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
return (x_4107 is var _t4109 && !Truthy(_t4109) ? _t4109 : GetC(x_4107, "o", ref _ic[1961]));
}, 1, "", true))), "forEach", ref _ic[1967], Fn((V _arrowThis4099, int _argc4092, V e_4098, V _a4095, V _a4096, V _a4097, V[] _rest4093) => {
if (Truthy(e_4098)) {
InvokeC(roleOf_4052, "set", ref _ic[1959], e_4098, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4054, "feet", ref _ic[1973]) is var _t4121 && Truthy(_t4121) ? _t4121 : Arr()), "forEach", ref _ic[1974], Fn((V _arrowThis4119, int _argc4111, V f_4117, V i_4118, V _a4115, V _a4116, V[] _rest4112) => {
if (Truthy((f_4117 is var _t4120 && !Truthy(_t4120) ? _t4120 : GetC(f_4117, "f", ref _ic[1968])))) {
InvokeC(roleOf_4052, "set", ref _ic[1970], GetC(f_4117, "f", ref _ic[1969]), (true ? V.True : V.False));
InvokeC(footOf_4053, "set", ref _ic[1972], GetC(f_4117, "f", ref _ic[1971]), ((V)((Truthy(i_4118) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4054, "collar", ref _ic[1975]))) {
InvokeC(roleOf_4052, "set", ref _ic[1977], GetC(BE_4054, "collar", ref _ic[1976]), (true ? V.True : V.False));
}
}
fillA_4055 = Fn((V _arrowThis4130, int _argc4122, V e_4128, V cs_4129, V _a4126, V _a4127, V[] _rest4123) => {
double a_4131 = 0;
V m_4132 = default;
a_4131 = ToNum(GetC(cs_4129, "fillOpacity", ref _ic[1978]));
m_4132 = InvokeC((GetC(cs_4129, "fill", ref _ic[1979]) is var _t4133 && Truthy(_t4133) ? _t4133 : ((V)(""))), "match", ref _ic[1980], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4132)) {
V svg_4134 = default;
V g_4135 = default;
V st_4136 = default;
svg_4134 = GetC(e_4128, "ownerSVGElement", ref _ic[1981]);
g_4135 = (svg_4134 is var _t4137 && !Truthy(_t4137) ? _t4137 : InvokeC(svg_4134, "querySelector", ref _ic[1982], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetIdx(m_4132, 1D)).S("\"]").End()))));
st_4136 = (Truthy(g_4135) ? new ArrBuilder().Spread(InvokeC(g_4135, "querySelectorAll", ref _ic[1983], ((V)("stop")))).V : Arr());
if (Truthy(GetC(st_4136, "length", ref _ic[1984]))) {
a_4131 = (a_4131 * (ToNum(InvokeC(st_4136, "reduce", ref _ic[1986], Fn((V _arrowThis4146, int _argc4138, V t_4144, V x_4145, V _a4142, V _a4143, V[] _rest4139) => {
return Add(t_4144, ((V)(ToNum(GetC(Call(G("getComputedStyle"), V.Undef, x_4145), "stopOpacity", ref _ic[1985])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(st_4136, "length", ref _ic[1987]))));
}
}
return ((V)(a_4131));
return default;
}, 2, "", true);
InvokeC(els_4041, "forEach", ref _ic[2035], Fn((V _arrowThis4154, int _argc4147, V e_4153, V _a4150, V _a4151, V _a4152, V[] _rest4148) => {
V cs_4155 = default;
double op_4156 = 0;
V cl_4157 = default;
V a_4158 = default;
V hid_4159 = default;
V ctm_4160 = default;
double fa_4161 = 0;
V it_4162 = default;
V olg_4163 = default;
V ss_4164 = default;
V r_4165 = default;
cs_4155 = Call(G("getComputedStyle"), V.Undef, e_4153);
if ((!(Truthy(GetC(cs_4155, "fill", ref _ic[1988]))) || SEqS(GetC(cs_4155, "fill", ref _ic[1989]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4153, "tagName", ref _ic[1990]), "path") ? V.True : V.False) is var _t4166 && !Truthy(_t4166) ? _t4166 : GetC(cs_4155, "stroke", ref _ic[1991])) is var _t4167 && !Truthy(_t4167) ? _t4167 : (!SEqS(GetC(cs_4155, "stroke", ref _ic[1992]), "none") ? V.True : V.False)) is var _t4168 && !Truthy(_t4168) ? _t4168 : ((!(Truthy(GetC(cs_4155, "strokeDasharray", ref _ic[1993]))) || SEqS(GetC(cs_4155, "strokeDasharray", ref _ic[1994]), "none")) ? V.True : V.False)) is var _t4169 && !Truthy(_t4169) ? _t4169 : (!(Truthy(InvokeC(e_4153, "getAttribute", ref _ic[1995], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4170 && !Truthy(_t4170) ? _t4170 : (!(Truthy(InvokeC(e_4153, "getAttribute", ref _ic[1996], ((V)("mask"))))) ? V.True : V.False)))) {
InvokeC(tubes_4045, "push", ref _ic[1997], e_4153);
}
return default;
}
if (SEqS(GetC(cs_4155, "visibility", ref _ic[1998]), "hidden")) {
return default;
}
op_4156 = (SEqS(GetC(cs_4155, "display", ref _ic[2000]), "none") ? 0D : ToNum(GetC(cs_4155, "opacity", ref _ic[1999])));
cl_4157 = (!(!(Truthy((InvokeC(e_4153, "getAttribute", ref _ic[2001], ((V)("clip-path"))) is var _t4171 && Truthy(_t4171) ? _t4171 : InvokeC(e_4153, "getAttribute", ref _ic[2002], ((V)("mask"))))))) ? V.True : V.False);
a_4158 = GetC(e_4153, "parentNode", ref _ic[2003]);
hid_4159 = (SEqS(GetC(cs_4155, "display", ref _ic[2004]), "none") ? V.True : V.False);
while (Truthy(((a_4158 is var _t4172 && !Truthy(_t4172) ? _t4172 : (!SEq(a_4158, root_4040) ? V.True : V.False)) is var _t4173 && !Truthy(_t4173) ? _t4173 : (SEqN(GetC(a_4158, "nodeType", ref _ic[2005]), 1D) ? V.True : V.False)))) {
V s2_4174 = default;
if (Truthy(((InvokeC(a_4158, "getAttribute", ref _ic[2006], ((V)("clip-path"))) is var _t4175 && Truthy(_t4175) ? _t4175 : InvokeC(a_4158, "getAttribute", ref _ic[2007], ((V)("mask")))) is var _t4178 && !Truthy(_t4178) ? _t4178 : (!(Truthy(((BE_4054 is var _t4176 && !Truthy(_t4176) ? _t4176 : InvokeC(roleOf_4052, "get", ref _ic[2008], e_4153)) is var _t4177 && !Truthy(_t4177) ? _t4177 : (SEq(GetC(a_4158, "parentNode", ref _ic[2009]), root_4040) ? V.True : V.False)))) ? V.True : V.False)))) {
cl_4157 = (true ? V.True : V.False);
}
s2_4174 = Call(G("getComputedStyle"), V.Undef, a_4158);
if (SEqS(GetC(s2_4174, "display", ref _ic[2010]), "none")) {
hid_4159 = (true ? V.True : V.False);
break;
}
op_4156 = (op_4156 * ToNum(GetC(s2_4174, "opacity", ref _ic[2011])));
a_4158 = GetC(a_4158, "parentNode", ref _ic[2012]);
}
if (Truthy((hid_4159 is var _t4179 && Truthy(_t4179) ? _t4179 : ((op_4156 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4157))) {
InvokeC(late_4044, "push", ref _ic[2013], e_4153);
}
return default;
}
ctm_4160 = InvokeC(e_4153, "getCTM", ref _ic[2014]);
if (!(Truthy(ctm_4160))) {
return default;
}
fa_4161 = (ToNum(Call(fillA_4055, V.Undef, e_4153, cs_4155)) * op_4156);
it_4162 = NewObj(4).Put("e", e_4153).Put("ctm", ctm_4160).Put("inv", InvokeC(ctm_4160, "inverse", ref _ic[2015])).Put("idx", GetC(all_4043, "length", ref _ic[2016])).V;
if ((fa_4161 >= 0.35)) {
InvokeC(all_4043, "push", ref _ic[2017], it_4162);
}
olg_4163 = ((!(Truthy(cl_4157)) ? V.True : V.False) is var _t4180 && !Truthy(_t4180) ? _t4180 : InvokeC(e_4153, "closest", ref _ic[2018], ((V)("[data-ol]"))));
if (Truthy((olg_4163 is var _t4181 && !Truthy(_t4181) ? _t4181 : ((fa_4161 >= 0.6) ? V.True : V.False)))) {
InvokeC(each_4049, "push", ref _ic[2024], NewObj(5).Put("e", e_4153).Put("col", Call(rgbOf_78, V.Undef, e_4153)).Put("sc", (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4160, "a", ref _ic[2019])) * ToNum(GetC(ctm_4160, "d", ref _ic[2020]))) - (ToNum(GetC(ctm_4160, "b", ref _ic[2021])) * ToNum(GetC(ctm_4160, "c", ref _ic[2022])))))) / ToNum(RSE_4050)))) is var _t4182 && Truthy(_t4182) ? _t4182 : ((V)(1D)))).Put("forced", (true ? V.True : V.False)).Put("k", (((V)(ToNum(InvokeC(olg_4163, "getAttribute", ref _ic[2023], ((V)("data-ol")))))) is var _t4183 && Truthy(_t4183) ? _t4183 : ((V)(1D)))).V);
return default;
}
ss_4164 = (((((!(Truthy(cl_4157)) && (fa_4161 >= 0.6)) ? V.True : V.False) is var _t4184 && !Truthy(_t4184) ? _t4184 : GetC(cs_4155, "stroke", ref _ic[2025])) is var _t4185 && !Truthy(_t4185) ? _t4185 : (!SEqS(GetC(cs_4155, "stroke", ref _ic[2026]), "none") ? V.True : V.False)) is var _t4186 && !Truthy(_t4186) ? _t4186 : (SEq(GetC(cs_4155, "stroke", ref _ic[2027]), GetC(cs_4155, "fill", ref _ic[2028])) ? V.True : V.False));
if (Truthy(ss_4164)) {
Set(it_4162, "ss", ((V)(1D)));
}
if (Truthy(((cl_4157 is var _t4187 && Truthy(_t4187) ? _t4187 : ((fa_4161 < 0.6) ? V.True : V.False)) is var _t4190 && Truthy(_t4190) ? _t4190 : ((GetC(cs_4155, "stroke", ref _ic[2029]) is var _t4188 && !Truthy(_t4188) ? _t4188 : (!SEqS(GetC(cs_4155, "stroke", ref _ic[2030]), "none") ? V.True : V.False)) is var _t4189 && !Truthy(_t4189) ? _t4189 : (!(Truthy(ss_4164)) ? V.True : V.False))))) {
return default;
}
r_4165 = InvokeC(e_4153, "getBoundingClientRect", ref _ic[2031]);
if (((ToNum(GetC(r_4165, "width", ref _ic[2032])) * ToNum(GetC(r_4165, "height", ref _ic[2033]))) < (RA_4048 * 0.004))) {
return default;
}
InvokeC(info_4042, "push", ref _ic[2034], it_4162);
return default;
}, 1, "", true));
@out_4056 = Arr();
R0_4057 = InvokeC(root_4040, "getCTM", ref _ic[2036]);
rs_4058 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4057, "a", ref _ic[2037])) * ToNum(GetC(R0_4057, "d", ref _ic[2038]))) - (ToNum(GetC(R0_4057, "b", ref _ic[2039])) * ToNum(GetC(R0_4057, "c", ref _ic[2040])))))))) is var _t4191 && Truthy(_t4191) ? _t4191 : ((V)(1D)));
InvokeC(info_4042, "forEach", ref _ic[2095], Fn((V _arrowThis4200, int _argc4192, V it_4198, V i_4199, V _a4196, V _a4197, V[] _rest4193) => {
V len_4201 = default;
V bb_4202 = default;
double N_4203 = 0;
double cov_4204 = 0;
V under_4205 = default;
V bx_4206 = default;
V by_4207 = default;
len_4201 = ((V)(0D));
bb_4202 = V.Null;
try {
len_4201 = InvokeC(GetC(it_4198, "e", ref _ic[2041]), "getTotalLength", ref _ic[2042]);
bb_4202 = InvokeC(GetC(it_4198, "e", ref _ic[2043]), "getBBox", ref _ic[2044]);
} catch (System.Exception _ex4208) {
V x_4209 = default;
x_4209 = Caught(_ex4208);

}
if ((!(Truthy(len_4201)) || !(Truthy(bb_4202)))) {
return default;
}
N_4203 = 28D;
cov_4204 = 0D;
under_4205 = InvokeC(all_4043, "slice", ref _ic[2046], ((V)(0D)), GetC(it_4198, "idx", ref _ic[2045]));
bx_4206 = Add(GetC(bb_4202, "x", ref _ic[2047]), ((V)((ToNum(GetC(bb_4202, "width", ref _ic[2048])) / 2D))));
by_4207 = Add(GetC(bb_4202, "y", ref _ic[2049]), ((V)((ToNum(GetC(bb_4202, "height", ref _ic[2050])) / 2D))));
{
double j_4210 = 0;
j_4210 = 0D;
while (true) {
if (!((j_4210 < N_4203))) break;
V p0_4212 = default;
double vx_4213 = 0;
double vy_4214 = 0;
V vl_4215 = default;
double nd_4216 = 0;
V sp_4217 = default;
p0_4212 = InvokeC(GetC(it_4198, "e", ref _ic[2051]), "getPointAtLength", ref _ic[2052], ((V)(((ToNum(len_4201) * (j_4210 + 0.5)) / N_4203))));
vx_4213 = (ToNum(bx_4206) - ToNum(GetC(p0_4212, "x", ref _ic[2053])));
vy_4214 = (ToNum(by_4207) - ToNum(GetC(p0_4212, "y", ref _ic[2054])));
vl_4215 = (((V)(Hypot(vx_4213, vy_4214))) is var _t4218 && Truthy(_t4218) ? _t4218 : ((V)(1D)));
nd_4216 = Min(1.2, (ToNum(vl_4215) * 0.5));
sp_4217 = InvokeC(New(G("DOMPoint"), Add(GetC(p0_4212, "x", ref _ic[2056]), ((V)(((vx_4213 / ToNum(vl_4215)) * nd_4216)))), Add(GetC(p0_4212, "y", ref _ic[2057]), ((V)(((vy_4214 / ToNum(vl_4215)) * nd_4216))))), "matrixTransform", ref _ic[2058], GetC(it_4198, "ctm", ref _ic[2055]));
{
double k_4219 = 0;
k_4219 = 0D;
while (true) {
if (!(Lt(((V)(k_4219)), GetC(under_4205, "length", ref _ic[2059])))) break;
V lp_4221 = default;
if (Truthy(((GetC(it_4198, "ss", ref _ic[2060]) is var _t4222 && !Truthy(_t4222) ? _t4222 : GetC(GetIdx(under_4205, k_4219), "ss", ref _ic[2061])) is var _t4223 && !Truthy(_t4223) ? _t4223 : (SEq(GetC(GetC(GetIdx(under_4205, k_4219), "e", ref _ic[2062]), "parentNode", ref _ic[2063]), GetC(GetC(it_4198, "e", ref _ic[2064]), "parentNode", ref _ic[2065])) ? V.True : V.False)))) {
goto _cont4220;
}
lp_4221 = InvokeC(sp_4217, "matrixTransform", ref _ic[2067], GetC(GetIdx(under_4205, k_4219), "inv", ref _ic[2066]));
if (Truthy(InvokeC(GetC(GetIdx(under_4205, k_4219), "e", ref _ic[2071]), "isPointInFill", ref _ic[2072], Call(sqSvgPt_88, V.Undef, GetC(GetIdx(under_4205, k_4219), "e", ref _ic[2068]), GetC(lp_4221, "x", ref _ic[2069]), GetC(lp_4221, "y", ref _ic[2070]))))) {
cov_4204++;
break;
}
_cont4220: ;
k_4219++;
}
}
j_4210++;
}
}
if (Truthy(GetC(it_4198, "ss", ref _ic[2073]))) {
if (Truthy(((((cov_4204 / N_4203) < 0.88) ? V.True : V.False) is var _t4224 && Truthy(_t4224) ? _t4224 : InvokeC(roleOf_4052, "get", ref _ic[2075], GetC(it_4198, "e", ref _ic[2074]))))) {
InvokeC(tubes_4045, "push", ref _ic[2077], GetC(it_4198, "e", ref _ic[2076]));
InvokeC(filledT_4046, "add", ref _ic[2079], GetC(it_4198, "e", ref _ic[2078]));
}
return default;
}
if (Truthy(((((cov_4204 / N_4203) < 0.88) ? V.True : V.False) is var _t4225 && Truthy(_t4225) ? _t4225 : InvokeC(roleOf_4052, "get", ref _ic[2081], GetC(it_4198, "e", ref _ic[2080]))))) {
InvokeC(@out_4056, "push", ref _ic[2094], NewObj(5).Put("e", GetC(it_4198, "e", ref _ic[2082])).Put("col", Call(rgbOf_78, V.Undef, GetC(it_4198, "e", ref _ic[2083]))).Put("sc", (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4198, "ctm", ref _ic[2084]), "a", ref _ic[2085])) * ToNum(GetC(GetC(it_4198, "ctm", ref _ic[2086]), "d", ref _ic[2087]))) - (ToNum(GetC(GetC(it_4198, "ctm", ref _ic[2088]), "b", ref _ic[2089])) * ToNum(GetC(GetC(it_4198, "ctm", ref _ic[2090]), "c", ref _ic[2091])))))) / ToNum(rs_4058)))) is var _t4226 && Truthy(_t4226) ? _t4226 : ((V)(1D)))).Put("forced", (((cov_4204 / N_4203) >= 0.88) ? V.True : V.False)).Put("ft", InvokeC(footOf_4053, "get", ref _ic[2093], GetC(it_4198, "e", ref _ic[2092]))).V);
}
return default;
}, 2, "", true));
grp_4059 = New(G("Map"));
InvokeC(@out_4056, "forEach", ref _ic[2111], Fn((V _arrowThis4234, int _argc4227, V o_4233, V _a4230, V _a4231, V _a4232, V[] _rest4228) => {
V k_4235 = default;
k_4235 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4233, "e", ref _ic[2096]), "parentNode", ref _ic[2097]) is var _t4236 && !Truthy(_t4236) ? _t4236 : GetC(GetC(GetC(o_4233, "e", ref _ic[2098]), "parentNode", ref _ic[2099]), "__olk", ref _ic[2100])) is var _t4237 && Truthy(_t4237) ? _t4237 : Set(GetC(GetC(o_4233, "e", ref _ic[2102]), "parentNode", ref _ic[2103]), "__olk", InvokeC(G("Math"), "random", ref _ic[2101])))).S(":").V(InvokeC(InvokeC(GetC(o_4233, "col", ref _ic[2104]), "map", ref _ic[2105], Fn((V _arrowThis4245, int _argc4238, V v_4244, V _a4241, V _a4242, V _a4243, V[] _rest4239) => {
return ((V)(Round((ToNum(v_4244) / 22D))));
}, 1, "", true)), "join", ref _ic[2106], ((V)(",")))).End()));
InvokeC((InvokeC(grp_4059, "get", ref _ic[2107], k_4235) is var _t4246 && Truthy(_t4246) ? _t4246 : InvokeC(InvokeC(grp_4059, "set", ref _ic[2108], k_4235, Arr()), "get", ref _ic[2109], k_4235)), "push", ref _ic[2110], o_4233);
return default;
}, 1, "", true));
ci_4060 = 0D;
InvokeC(grp_4059, "forEach", ref _ic[2114], Fn((V _arrowThis4254, int _argc4247, V list_4253, V _a4250, V _a4251, V _a4252, V[] _rest4248) => {
if (GeN(GetC(list_4253, "length", ref _ic[2112]), 5D)) {
ci_4060++;
InvokeC(list_4253, "forEach", ref _ic[2113], Fn((V _arrowThis4262, int _argc4255, V o_4261, V _a4258, V _a4259, V _a4260, V[] _rest4256) => {
Set(o_4261, "cl", ((V)(ci_4060)));
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4049, "forEach", ref _ic[2116], Fn((V _arrowThis4270, int _argc4263, V o_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
return InvokeC(@out_4056, "push", ref _ic[2115], o_4269);
}, 1, "", true));
tb_4061 = InvokeC(tubes_4045, "map", ref _ic[2127], Fn((V _arrowThis4278, int _argc4271, V e_4277, V _a4274, V _a4275, V _a4276, V[] _rest4272) => {
V cs_4279 = default;
V c_4280 = default;
V fl_4281 = default;
cs_4279 = Call(G("getComputedStyle"), V.Undef, e_4277);
c_4280 = InvokeC(e_4277, "getCTM", ref _ic[2117]);
fl_4281 = InvokeC(filledT_4046, "has", ref _ic[2118], e_4277);
return NewObj(7).Put("e", e_4277).Put("fl", fl_4281).Put("sw0", (((V)(ParseFloat(GetC(cs_4279, "strokeWidth", ref _ic[2119])))) is var _t4282 && Truthy(_t4282) ? _t4282 : ((V)((Truthy(fl_4281) ? 0D : 1D))))).Put("cap", (GetC(cs_4279, "strokeLinecap", ref _ic[2120]) is var _t4283 && Truthy(_t4283) ? _t4283 : ((V)("round")))).Put("join", (GetC(cs_4279, "strokeLinejoin", ref _ic[2121]) is var _t4284 && Truthy(_t4284) ? _t4284 : ((V)("round")))).Put("col", (Truthy(fl_4281) ? Call(rgbOf_78, V.Undef, e_4277) : (Call(rgbP_77, V.Undef, GetC(cs_4279, "stroke", ref _ic[2122])) is var _t4285 && Truthy(_t4285) ? _t4285 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D)))))).Put("sc", (Truthy(c_4280) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4280, "a", ref _ic[2123])) * ToNum(GetC(c_4280, "d", ref _ic[2124]))) - (ToNum(GetC(c_4280, "b", ref _ic[2125])) * ToNum(GetC(c_4280, "c", ref _ic[2126])))))) / ToNum(rs_4058)))) is var _t4286 && Truthy(_t4286) ? _t4286 : ((V)(1D))) : ((V)(1D)))).V;
return default;
}, 1, "", true));
return NewObj(3).Put("out", @out_4056).Put("late", late_4044).Put("tubes", tb_4061).V;
return default;
}, 1, "outlineEls", false);
outline_91 = Fn((V _self4287, int _argc4288, V I_4294, V _a4291, V _a4292, V _a4293, V[] _rest4289) => {
V L_4295 = default;
V lw_4296 = default;
V stk_4297 = default;
if (_self4287.IsNullish) _self4287 = GlobalV;
if (Truthy((GetC(I_4294, "generic", ref _ic[2128]) is var _t4298 && !Truthy(_t4298) ? _t4298 : (!(Truthy(GetC(I_4294, "ready", ref _ic[2129]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4294, "olEls", ref _ic[2130]))) && !(Truthy((GetC(I_4294, "curL", ref _ic[2131]) is var _t4299 && !Truthy(_t4299) ? _t4299 : GetC(GetC(I_4294, "curL", ref _ic[2132]), "line", ref _ic[2133])))))) {
Set(I_4294, "olDirty", ((V)(0D)));
return default;
}
if (!(Truthy(GetC(I_4294, "olEls", ref _ic[2134])))) {
V r_4300 = default;
r_4300 = Call(outlineEls_89, V.Undef, I_4294);
if (!(Truthy(r_4300))) {
return default;
}
Set(I_4294, "olEls", GetC(r_4300, "out", ref _ic[2135]));
Set(I_4294, "olLate", GetC(r_4300, "late", ref _ic[2136]));
Set(I_4294, "olTubes", GetC(r_4300, "tubes", ref _ic[2137]));
Set(I_4294, "olN", ((V)(0D)));
}
L_4295 = GetC(I_4294, "curL", ref _ic[2138]);
lw_4296 = ((L_4295 is var _t4301 && !Truthy(_t4301) ? _t4301 : GetC(L_4295, "line", ref _ic[2139])) is var _t4302 && Truthy(_t4302) ? _t4302 : ((V)(0D)));
Set(I_4294, "olDirty", ((V)(0D)));
if (!(Truthy(GetC(I_4294, "generic", ref _ic[2140])))) {
Call(faceLines_87, V.Undef, I_4294, L_4295);
}
InvokeC(GetC(I_4294, "olEls", ref _ic[2204]), "forEach", ref _ic[2205], Fn((V _arrowThis4310, int _argc4303, V o_4309, V _a4306, V _a4307, V _a4308, V[] _rest4304) => {
V e_4311 = default;
e_4311 = GetC(o_4309, "e", ref _ic[2141]);
if (Truthy(GetC(o_4309, "cl", ref _ic[2142]))) {
V g_4312 = default;
g_4312 = GetK((GetC(I_4294, "olCl", ref _ic[2143]) is var _t4313 && Truthy(_t4313) ? _t4313 : Set(I_4294, "olCl", NewObj(0).V)), GetC(o_4309, "cl", ref _ic[2144]));
if (!(Truthy(g_4312))) {
g_4312 = SetK(GetC(I_4294, "olCl", ref _ic[2146]), GetC(o_4309, "cl", ref _ic[2147]), InvokeC(G("document"), "createElementNS", ref _ic[2145], SVGNS_90, ((V)("g"))));
InvokeC(g_4312, "setAttribute", ref _ic[2148], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4312, "setAttribute", ref _ic[2149], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4311, "before", ref _ic[2150], g_4312);
}
if (!(Truthy(GetC(o_4309, "use", ref _ic[2151])))) {
if (!(Truthy(GetC(e_4311, "id", ref _ic[2152])))) {
Set(e_4311, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4294, "u", ref _ic[2153]) is var _t4314 && Truthy(_t4314) ? _t4314 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(G("Math"), "random", ref _ic[2154]), "toString", ref _ic[2155], ((V)(36D))), "slice", ref _ic[2156], ((V)(2D)), ((V)(8D)))).End())));
}
Set(o_4309, "use", InvokeC(G("document"), "createElementNS", ref _ic[2157], SVGNS_90, ((V)("use"))));
InvokeC(GetC(o_4309, "use", ref _ic[2159]), "setAttribute", ref _ic[2160], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4311, "id", ref _ic[2158])).End())));
InvokeC(g_4312, "appendChild", ref _ic[2162], GetC(o_4309, "use", ref _ic[2161]));
}
Set(GetC(g_4312, "style", ref _ic[2163]), "display", ((V)((Truthy(lw_4296) ? "" : "none"))));
if (Truthy(lw_4296)) {
InvokeC(g_4312, "setAttribute", ref _ic[2166], ((V)("stroke")), (GetC(L_4295, "lineC", ref _ic[2164]) is var _t4315 && Truthy(_t4315) ? _t4315 : Call(lineOf_81, V.Undef, GetC(o_4309, "col", ref _ic[2165]))));
InvokeC(g_4312, "setAttribute", ref _ic[2168], ((V)("stroke-width")), ((V)(H378(((ToNum(lw_4296) * 2D) / ToNum(GetC(o_4309, "sc", ref _ic[2167])))))));
InvokeC(g_4312, "setAttribute", ref _ic[2169], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4309, "ft", ref _ic[2170]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _ic[2172], Fn((V _arrowThis4323, int _argc4316, V a_4322, V _a4319, V _a4320, V _a4321, V[] _rest4317) => {
return InvokeC(e_4311, "removeAttribute", ref _ic[2171], a_4322);
}, 1, "", true));
if (!(Truthy(GetC(o_4309, "fo", ref _ic[2173])))) {
Set(o_4309, "fo", InvokeC(G("document"), "createElementNS", ref _ic[2174], SVGNS_90, ((V)("path"))));
InvokeC(GetC(o_4309, "fo", ref _ic[2175]), "setAttribute", ref _ic[2176], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4309, "fo", ref _ic[2177]), "setAttribute", ref _ic[2178], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4309, "fo", ref _ic[2179]), "setAttribute", ref _ic[2180], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4309, "fo", ref _ic[2181]), "setAttribute", ref _ic[2182], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4311, "before", ref _ic[2184], GetC(o_4309, "fo", ref _ic[2183]));
}
Set(GetC(GetC(o_4309, "fo", ref _ic[2185]), "style", ref _ic[2186]), "display", ((V)((Truthy(lw_4296) ? "" : "none"))));
Set(o_4309, "fd", V.Null);
if (Truthy(lw_4296)) {
InvokeC(GetC(o_4309, "fo", ref _ic[2189]), "setAttribute", ref _ic[2190], ((V)("stroke")), (GetC(L_4295, "lineC", ref _ic[2187]) is var _t4324 && Truthy(_t4324) ? _t4324 : Call(lineOf_81, V.Undef, GetC(o_4309, "col", ref _ic[2188]))));
InvokeC(GetC(o_4309, "fo", ref _ic[2192]), "setAttribute", ref _ic[2193], ((V)("stroke-width")), ((V)(H378(((ToNum(lw_4296) * 2D) / ToNum(GetC(o_4309, "sc", ref _ic[2191])))))));
}
return default;
}
if (Truthy(lw_4296)) {
InvokeC(e_4311, "setAttribute", ref _ic[2196], ((V)("stroke")), (GetC(L_4295, "lineC", ref _ic[2194]) is var _t4325 && Truthy(_t4325) ? _t4325 : Call(lineOf_81, V.Undef, GetC(o_4309, "col", ref _ic[2195]))));
InvokeC(e_4311, "setAttribute", ref _ic[2199], ((V)("stroke-width")), ((V)(H378((((ToNum(lw_4296) * 2D) * ToNum((GetC(o_4309, "k", ref _ic[2197]) is var _t4326 && Truthy(_t4326) ? _t4326 : ((V)(1D))))) / ToNum(GetC(o_4309, "sc", ref _ic[2198])))))));
InvokeC(e_4311, "setAttribute", ref _ic[2200], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4311, "setAttribute", ref _ic[2201], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _ic[2203], Fn((V _arrowThis4334, int _argc4327, V a_4333, V _a4330, V _a4331, V _a4332, V[] _rest4328) => {
return InvokeC(e_4311, "removeAttribute", ref _ic[2202], a_4333);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4294, "generic", ref _ic[2206]))) ? V.True : V.False) is var _t4335 && !Truthy(_t4335) ? _t4335 : GetC(I_4294, "E", ref _ic[2207])))) {
InvokeC((GetC(GetC(I_4294, "E", ref _ic[2214]), "ears", ref _ic[2215]) is var _t4353 && Truthy(_t4353) ? _t4353 : Arr()), "forEach", ref _ic[2216], Fn((V _arrowThis4343, int _argc4336, V x_4342, V _a4339, V _a4340, V _a4341, V[] _rest4337) => {
return InvokeC((GetC(x_4342, "mk", ref _ic[2212]) is var _t4352 && Truthy(_t4352) ? _t4352 : Arr()), "forEach", ref _ic[2213], Fn((V _arrowThis4351, int _argc4344, V m_4350, V _a4347, V _a4348, V _a4349, V[] _rest4345) => {
if (Truthy(lw_4296)) {
InvokeC(m_4350, "setAttribute", ref _ic[2208], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4350, "setAttribute", ref _ic[2209], ((V)("stroke-width")), ((V)(H378((ToNum(lw_4296) * 2D)))));
InvokeC(m_4350, "setAttribute", ref _ic[2210], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4350, "removeAttribute", ref _ic[2211], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4297 = (GetC(I_4294, "olStk", ref _ic[2217]) is var _t4354 && Truthy(_t4354) ? _t4354 : Set(I_4294, "olStk", New(G("Map"))));
InvokeC((GetC(I_4294, "olTubes", ref _ic[2244]) is var _t4366 && Truthy(_t4366) ? _t4366 : Arr()), "forEach", ref _ic[2245], Fn((V _arrowThis4362, int _argc4355, V t_4361, V _a4358, V _a4359, V _a4360, V[] _rest4356) => {
V par_4363 = default;
V S_4364 = default;
if (!(Truthy(GetC(t_4361, "fl", ref _ic[2218])))) {
return default;
}
par_4363 = GetC(GetC(t_4361, "e", ref _ic[2219]), "parentNode", ref _ic[2220]);
if (!(Truthy(par_4363))) {
return default;
}
S_4364 = InvokeC(stk_4297, "get", ref _ic[2221], par_4363);
if (!(Truthy(S_4364))) {
V g_4365 = default;
g_4365 = GetC(par_4363, "__olTube", ref _ic[2222]);
if ((!(Truthy(g_4365)) || !SEq(GetC(g_4365, "parentNode", ref _ic[2223]), par_4363))) {
g_4365 = Set(par_4363, "__olTube", InvokeC(G("document"), "createElementNS", ref _ic[2224], SVGNS_90, ((V)("g"))));
InvokeC(g_4365, "setAttribute", ref _ic[2225], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4365, "setAttribute", ref _ic[2226], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4365, "setAttribute", ref _ic[2227], ((V)("fill")), ((V)("none")));
InvokeC(par_4363, "insertBefore", ref _ic[2229], g_4365, GetC(par_4363, "firstChild", ref _ic[2228]));
}
S_4364 = NewObj(3).Put("par", par_4363).Put("ts", Arr()).Put("p", InvokeC(G("document"), "createElementNS", ref _ic[2230], SVGNS_90, ((V)("path")))).V;
InvokeC(GetC(S_4364, "p", ref _ic[2231]), "setAttribute", ref _ic[2232], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4364, "p", ref _ic[2233]), "setAttribute", ref _ic[2234], ((V)("stroke-linejoin")), ((V)("round")));
Set(GetC(GetC(S_4364, "p", ref _ic[2235]), "style", ref _ic[2236]), "display", ((V)("none")));
InvokeC(g_4365, "appendChild", ref _ic[2238], GetC(S_4364, "p", ref _ic[2237]));
InvokeC(stk_4297, "set", ref _ic[2239], par_4363, S_4364);
}
if (LtN(InvokeC(GetC(S_4364, "ts", ref _ic[2240]), "indexOf", ref _ic[2241], t_4361), 0D)) {
InvokeC(GetC(S_4364, "ts", ref _ic[2242]), "push", ref _ic[2243], t_4361);
}
return default;
}, 1, "", true));
InvokeC(stk_4297, "forEach", ref _ic[2253], Fn((V _arrowThis4374, int _argc4367, V S_4373, V _a4370, V _a4371, V _a4372, V[] _rest4368) => {
InvokeC(GetC(S_4373, "p", ref _ic[2249]), "setAttribute", ref _ic[2250], ((V)("stroke")), ((L_4295 is var _t4375 && !Truthy(_t4375) ? _t4375 : GetC(L_4295, "lineC", ref _ic[2246])) is var _t4376 && Truthy(_t4376) ? _t4376 : Call(lineOf_81, V.Undef, GetC(GetIdx(GetC(S_4373, "ts", ref _ic[2247]), 0D), "col", ref _ic[2248]))));
Set(S_4373, "d", Set(S_4373, "w", Set(S_4373, "o", Set(S_4373, "tr", V.Undef))));
if (!(Truthy(lw_4296))) {
Set(GetC(GetC(S_4373, "p", ref _ic[2251]), "style", ref _ic[2252]), "display", ((V)("none")));
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4294, "olTubes", ref _ic[2283]) is var _t4390 && Truthy(_t4390) ? _t4390 : Arr()), "forEach", ref _ic[2284], Fn((V _arrowThis4384, int _argc4377, V t_4383, V _a4380, V _a4381, V _a4382, V[] _rest4378) => {
V par_4385 = default;
par_4385 = GetC(GetC(t_4383, "e", ref _ic[2254]), "parentNode", ref _ic[2255]);
if (Truthy(((!(Truthy(par_4385)) ? V.True : V.False) is var _t4386 && Truthy(_t4386) ? _t4386 : GetC(t_4383, "fl", ref _ic[2256])))) {
return default;
}
if (!(Truthy(GetC(t_4383, "p", ref _ic[2257])))) {
V g_4387 = default;
g_4387 = GetC(par_4385, "__olTube", ref _ic[2258]);
if ((!(Truthy(g_4387)) || !SEq(GetC(g_4387, "parentNode", ref _ic[2259]), par_4385))) {
g_4387 = Set(par_4385, "__olTube", InvokeC(G("document"), "createElementNS", ref _ic[2260], SVGNS_90, ((V)("g"))));
InvokeC(g_4387, "setAttribute", ref _ic[2261], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4387, "setAttribute", ref _ic[2262], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4387, "setAttribute", ref _ic[2263], ((V)("fill")), ((V)("none")));
InvokeC(par_4385, "insertBefore", ref _ic[2265], g_4387, GetC(par_4385, "firstChild", ref _ic[2264]));
}
Set(t_4383, "p", InvokeC(G("document"), "createElementNS", ref _ic[2266], SVGNS_90, ((V)("path"))));
InvokeC(GetC(t_4383, "p", ref _ic[2268]), "setAttribute", ref _ic[2269], ((V)("stroke-linecap")), GetC(t_4383, "cap", ref _ic[2267]));
InvokeC(GetC(t_4383, "p", ref _ic[2271]), "setAttribute", ref _ic[2272], ((V)("stroke-linejoin")), GetC(t_4383, "join", ref _ic[2270]));
Set(GetC(GetC(t_4383, "p", ref _ic[2273]), "style", ref _ic[2274]), "display", ((V)("none")));
InvokeC(g_4387, "appendChild", ref _ic[2276], GetC(t_4383, "p", ref _ic[2275]));
Set(t_4383, "d", Set(t_4383, "w", Set(t_4383, "o", Set(t_4383, "tr", V.Null))));
}
InvokeC(GetC(t_4383, "p", ref _ic[2279]), "setAttribute", ref _ic[2280], ((V)("stroke")), ((L_4295 is var _t4388 && !Truthy(_t4388) ? _t4388 : GetC(L_4295, "lineC", ref _ic[2277])) is var _t4389 && Truthy(_t4389) ? _t4389 : Call(lineOf_81, V.Undef, GetC(t_4383, "col", ref _ic[2278]))));
Set(t_4383, "w", V.Null);
if (!(Truthy(lw_4296))) {
Set(GetC(GetC(t_4383, "p", ref _ic[2281]), "style", ref _ic[2282]), "display", ((V)("none")));
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_92 = Fn((V _self4391, int _argc4392, V I_4398, V _a4395, V _a4396, V _a4397, V[] _rest4393) => {
V L_4399 = default;
V lw_4400 = default;
if (_self4391.IsNullish) _self4391 = GlobalV;
L_4399 = GetC(I_4398, "curL", ref _ic[2285]);
lw_4400 = ((L_4399 is var _t4401 && !Truthy(_t4401) ? _t4401 : GetC(L_4399, "line", ref _ic[2286])) is var _t4402 && Truthy(_t4402) ? _t4402 : ((V)(0D)));
if ((!(Truthy(lw_4400)) || !(Truthy(GetC(I_4398, "olEls", ref _ic[2287]))))) {
return default;
}
if (!(Truthy(GetC(I_4398, "generic", ref _ic[2288])))) {
V pb_4403 = default;
pb_4403 = GetC(GetC(I_4398, "pg", ref _ic[2289]), "body", ref _ic[2290]);
InvokeC(GetC(I_4398, "olEls", ref _ic[2339]), "forEach", ref _ic[2340], Fn((V _arrowThis4411, int _argc4404, V o_4410, V _a4407, V _a4408, V _a4409, V[] _rest4405) => {
V e_4412 = default;
V pf_4413 = default;
V vis_4414 = default;
V d_4415 = default;
if (!(Truthy(GetC(o_4410, "fo", ref _ic[2291])))) {
return default;
}
e_4412 = GetC(o_4410, "e", ref _ic[2292]);
pf_4413 = GetK(GetC(I_4398, "pg", ref _ic[2293]), GetC(o_4410, "ft", ref _ic[2294]));
vis_4414 = ((GetC(e_4412, "isConnected", ref _ic[2295]) is var _t4416 && !Truthy(_t4416) ? _t4416 : (!SEqS(GetC(GetC(e_4412, "style", ref _ic[2296]), "display", ref _ic[2297]), "none") ? V.True : V.False)) is var _t4417 && !Truthy(_t4417) ? _t4417 : (!SEqS(InvokeC(e_4412, "getAttribute", ref _ic[2298], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4414))) {
if (!SEqS(GetC(GetC(GetC(o_4410, "fo", ref _ic[2299]), "style", ref _ic[2300]), "display", ref _ic[2301]), "none")) {
Set(GetC(GetC(o_4410, "fo", ref _ic[2302]), "style", ref _ic[2303]), "display", ((V)("none")));
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4410, "fo", ref _ic[2304]), "style", ref _ic[2305]), "display", ref _ic[2306]), "none")) {
Set(GetC(GetC(o_4410, "fo", ref _ic[2307]), "style", ref _ic[2308]), "display", ((V)("")));
}
if (Truthy(((pb_4403 is var _t4418 && !Truthy(_t4418) ? _t4418 : pf_4413) is var _t4419 && !Truthy(_t4419) ? _t4419 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4403, "compareDocumentPosition", ref _ic[2309], pf_4413))) & ToInt32(4D)))))))) {
V g_4420 = default;
V po_4421 = default;
g_4420 = GetC(I_4398, "olFootG", ref _ic[2310]);
if ((!(Truthy(g_4420)) || !SEq(GetC(g_4420, "parentNode", ref _ic[2311]), pb_4403))) {
g_4420 = Set(I_4398, "olFootG", InvokeC(G("document"), "createElementNS", ref _ic[2312], SVGNS_90, ((V)("g"))));
InvokeC(g_4420, "setAttribute", ref _ic[2313], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4420, "setAttribute", ref _ic[2314], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4403, "firstChild", ref _ic[2315]), g_4420)) {
InvokeC(pb_4403, "insertBefore", ref _ic[2317], g_4420, GetC(pb_4403, "firstChild", ref _ic[2316]));
}
if (!SEq(GetC(GetC(o_4410, "fo", ref _ic[2318]), "parentNode", ref _ic[2319]), g_4420)) {
InvokeC(g_4420, "appendChild", ref _ic[2321], GetC(o_4410, "fo", ref _ic[2320]));
}
po_4421 = InvokeC(pf_4413, "getAttribute", ref _ic[2322], ((V)("opacity")));
if (!SEq(GetC(o_4410, "po", ref _ic[2323]), po_4421)) {
Set(o_4410, "po", po_4421);
if (po_4421.IsNullish) {
InvokeC(GetC(o_4410, "fo", ref _ic[2324]), "removeAttribute", ref _ic[2325], ((V)("opacity")));
} else {
InvokeC(GetC(o_4410, "fo", ref _ic[2326]), "setAttribute", ref _ic[2327], ((V)("opacity")), po_4421);
}
}
} else {
if (!SEq(GetC(GetC(o_4410, "fo", ref _ic[2328]), "nextSibling", ref _ic[2329]), e_4412)) {
InvokeC(e_4412, "before", ref _ic[2331], GetC(o_4410, "fo", ref _ic[2330]));
}
if (!GetC(o_4410, "po", ref _ic[2332]).IsNullish) {
Set(o_4410, "po", V.Null);
InvokeC(GetC(o_4410, "fo", ref _ic[2333]), "removeAttribute", ref _ic[2334], ((V)("opacity")));
}
}
d_4415 = (InvokeC(e_4412, "getAttribute", ref _ic[2335], ((V)("d"))) is var _t4422 && Truthy(_t4422) ? _t4422 : ((V)("")));
if (!SEq(GetC(o_4410, "fd", ref _ic[2336]), d_4415)) {
Set(o_4410, "fd", d_4415);
InvokeC(GetC(o_4410, "fo", ref _ic[2337]), "setAttribute", ref _ic[2338], ((V)("d")), d_4415);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4398, "olStk", ref _ic[2341]))) {
InvokeC(GetC(I_4398, "olStk", ref _ic[2389]), "forEach", ref _ic[2390], Fn((V _arrowThis4430, int _argc4423, V S_4429, V _a4426, V _a4427, V _a4428, V[] _rest4424) => {
JsStrBuf d_4431 = null;
V w_4432 = default;
V o_4433 = default;
V tr_4434 = default;
double f_4435 = 0;
V g_4436 = default;
d_4431 = JsStrBuf.Local("");
w_4432 = ((V)(0D));
o_4433 = V.Null;
tr_4434 = V.Null;
f_4435 = 1D;
{
foreach (V _k4437 in new JsIter(GetC(S_4429, "ts", ref _ic[2342]))) {
V t_4438 = default;
t_4438 = _k4437;
V e_4439 = default;
V op_4440 = default;
V dd_4441 = default;
V swA_4442 = default;
V sw_4443 = default;
e_4439 = GetC(t_4438, "e", ref _ic[2343]);
if (((!(Truthy(GetC(e_4439, "isConnected", ref _ic[2344]))) || !SEq(GetC(e_4439, "parentNode", ref _ic[2345]), GetC(S_4429, "par", ref _ic[2346]))) || SEqS(GetC(GetC(e_4439, "style", ref _ic[2347]), "display", ref _ic[2348]), "none"))) {
continue;
}
op_4440 = InvokeC(e_4439, "getAttribute", ref _ic[2349], ((V)("opacity")));
dd_4441 = InvokeC(e_4439, "getAttribute", ref _ic[2350], ((V)("d")));
if ((SEqS(op_4440, "0") || !(Truthy(dd_4441)))) {
continue;
}
d_4431.V(dd_4441).S(" ");
swA_4442 = InvokeC(e_4439, "getAttribute", ref _ic[2351], ((V)("stroke-width")));
sw_4443 = Add((!swA_4442.IsNullish ? ((V)(ParseFloat(swA_4442))) : GetC(t_4438, "sw0", ref _ic[2352])), ((V)(((2D * ToNum(lw_4400)) / ToNum(GetC(t_4438, "sc", ref _ic[2353]))))));
if (Gt(sw_4443, w_4432)) {
w_4432 = sw_4443;
}
if (NumTruthy(f_4435)) {
f_4435 = 0D;
o_4433 = op_4440;
tr_4434 = InvokeC(e_4439, "getAttribute", ref _ic[2354], ((V)("transform")));
}
}
}
if (!(((d_4431.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4429, "p", ref _ic[2355]), "style", ref _ic[2356]), "display", ref _ic[2357]), "none")) {
Set(GetC(GetC(S_4429, "p", ref _ic[2358]), "style", ref _ic[2359]), "display", ((V)("none")));
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4429, "p", ref _ic[2360]), "style", ref _ic[2361]), "display", ref _ic[2362]), "none")) {
Set(GetC(GetC(S_4429, "p", ref _ic[2363]), "style", ref _ic[2364]), "display", ((V)("")));
}
g_4436 = GetC(GetC(S_4429, "p", ref _ic[2365]), "parentNode", ref _ic[2366]);
if (Truthy((g_4436 is var _t4444 && !Truthy(_t4444) ? _t4444 : (!SEq(GetC(GetC(S_4429, "par", ref _ic[2367]), "firstChild", ref _ic[2368]), g_4436) ? V.True : V.False)))) {
InvokeC(GetC(S_4429, "par", ref _ic[2371]), "insertBefore", ref _ic[2372], g_4436, GetC(GetC(S_4429, "par", ref _ic[2369]), "firstChild", ref _ic[2370]));
}
if (!SEqS(GetC(S_4429, "d", ref _ic[2373]), d_4431.Str)) {
Set(S_4429, "d", ((V)(d_4431.Str)));
InvokeC(GetC(S_4429, "p", ref _ic[2374]), "setAttribute", ref _ic[2375], ((V)("d")), ((V)(d_4431.Str)));
}
w_4432 = ((V)(H378(ToNum(w_4432))));
if (!SEq(GetC(S_4429, "w", ref _ic[2376]), w_4432)) {
Set(S_4429, "w", w_4432);
InvokeC(GetC(S_4429, "p", ref _ic[2377]), "setAttribute", ref _ic[2378], ((V)("stroke-width")), w_4432);
}
if (!SEq(GetC(S_4429, "o", ref _ic[2379]), o_4433)) {
Set(S_4429, "o", o_4433);
if (o_4433.IsNullish) {
InvokeC(GetC(S_4429, "p", ref _ic[2380]), "removeAttribute", ref _ic[2381], ((V)("opacity")));
} else {
InvokeC(GetC(S_4429, "p", ref _ic[2382]), "setAttribute", ref _ic[2383], ((V)("opacity")), o_4433);
}
}
if (!SEq(GetC(S_4429, "tr", ref _ic[2384]), tr_4434)) {
Set(S_4429, "tr", tr_4434);
if (tr_4434.IsNullish) {
InvokeC(GetC(S_4429, "p", ref _ic[2385]), "removeAttribute", ref _ic[2386], ((V)("transform")));
} else {
InvokeC(GetC(S_4429, "p", ref _ic[2387]), "setAttribute", ref _ic[2388], ((V)("transform")), tr_4434);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4398, "olTubes", ref _ic[2454]) is var _t4466 && Truthy(_t4466) ? _t4466 : Arr()), "forEach", ref _ic[2455], Fn((V _arrowThis4452, int _argc4445, V t_4451, V _a4448, V _a4449, V _a4450, V[] _rest4446) => {
V e_4453 = default;
V swA_4454 = default;
V sw_4455 = default;
V op_4456 = default;
V par_4457 = default;
V d_4458 = default;
double w_4459 = 0;
V tr_4460 = default;
if (!(Truthy(GetC(t_4451, "p", ref _ic[2391])))) {
return default;
}
e_4453 = GetC(t_4451, "e", ref _ic[2392]);
swA_4454 = InvokeC(e_4453, "getAttribute", ref _ic[2393], ((V)("stroke-width")));
sw_4455 = (!swA_4454.IsNullish ? ((V)(ParseFloat(swA_4454))) : GetC(t_4451, "sw0", ref _ic[2394]));
op_4456 = InvokeC(e_4453, "getAttribute", ref _ic[2395], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4453, "style", ref _ic[2396]), "display", ref _ic[2397]), "none") || SEqS(op_4456, "0")) || !(Truthy((GetC(t_4451, "fl", ref _ic[2398]) is var _t4461 && Truthy(_t4461) ? _t4461 : (GeN(sw_4455, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4453, "isConnected", ref _ic[2399]))))) {
if (!SEqS(GetC(GetC(GetC(t_4451, "p", ref _ic[2400]), "style", ref _ic[2401]), "display", ref _ic[2402]), "none")) {
Set(GetC(GetC(t_4451, "p", ref _ic[2403]), "style", ref _ic[2404]), "display", ((V)("none")));
}
return default;
}
par_4457 = GetC(e_4453, "parentNode", ref _ic[2405]);
if (Truthy((GetC(GetC(t_4451, "p", ref _ic[2406]), "parentNode", ref _ic[2407]) is var _t4462 && !Truthy(_t4462) ? _t4462 : (!SEq(GetC(GetC(GetC(t_4451, "p", ref _ic[2408]), "parentNode", ref _ic[2409]), "parentNode", ref _ic[2410]), par_4457) ? V.True : V.False)))) {
V g_4463 = default;
g_4463 = GetC(par_4457, "__olTube", ref _ic[2411]);
if ((!(Truthy(g_4463)) || !SEq(GetC(g_4463, "parentNode", ref _ic[2412]), par_4457))) {
g_4463 = Set(par_4457, "__olTube", InvokeC(G("document"), "createElementNS", ref _ic[2413], SVGNS_90, ((V)("g"))));
InvokeC(g_4463, "setAttribute", ref _ic[2414], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4463, "setAttribute", ref _ic[2415], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4463, "setAttribute", ref _ic[2416], ((V)("fill")), ((V)("none")));
InvokeC(par_4457, "insertBefore", ref _ic[2418], g_4463, GetC(par_4457, "firstChild", ref _ic[2417]));
}
InvokeC(g_4463, "appendChild", ref _ic[2420], GetC(t_4451, "p", ref _ic[2419]));
} else {
if (Truthy(((!SEq(GetC(par_4457, "firstChild", ref _ic[2421]), GetC(GetC(t_4451, "p", ref _ic[2422]), "parentNode", ref _ic[2423])) ? V.True : V.False) is var _t4464 && !Truthy(_t4464) ? _t4464 : GetC(GetC(t_4451, "p", ref _ic[2424]), "parentNode", ref _ic[2425])))) {
InvokeC(par_4457, "insertBefore", ref _ic[2429], GetC(GetC(t_4451, "p", ref _ic[2426]), "parentNode", ref _ic[2427]), GetC(par_4457, "firstChild", ref _ic[2428]));
}
}
if (SEqS(GetC(GetC(GetC(t_4451, "p", ref _ic[2430]), "style", ref _ic[2431]), "display", ref _ic[2432]), "none")) {
Set(GetC(GetC(t_4451, "p", ref _ic[2433]), "style", ref _ic[2434]), "display", ((V)("")));
}
d_4458 = (InvokeC(e_4453, "getAttribute", ref _ic[2435], ((V)("d"))) is var _t4465 && Truthy(_t4465) ? _t4465 : ((V)("")));
if (!SEq(GetC(t_4451, "d", ref _ic[2436]), d_4458)) {
Set(t_4451, "d", d_4458);
InvokeC(GetC(t_4451, "p", ref _ic[2437]), "setAttribute", ref _ic[2438], ((V)("d")), d_4458);
}
w_4459 = H378(ToNum(Add(sw_4455, ((V)(((2D * ToNum(lw_4400)) / ToNum(GetC(t_4451, "sc", ref _ic[2439]))))))));
if (!SEqN(GetC(t_4451, "w", ref _ic[2440]), w_4459)) {
Set(t_4451, "w", ((V)(w_4459)));
InvokeC(GetC(t_4451, "p", ref _ic[2441]), "setAttribute", ref _ic[2442], ((V)("stroke-width")), ((V)(w_4459)));
}
if (!SEq(GetC(t_4451, "o", ref _ic[2443]), op_4456)) {
Set(t_4451, "o", op_4456);
if (op_4456.IsNullish) {
InvokeC(GetC(t_4451, "p", ref _ic[2444]), "removeAttribute", ref _ic[2445], ((V)("opacity")));
} else {
InvokeC(GetC(t_4451, "p", ref _ic[2446]), "setAttribute", ref _ic[2447], ((V)("opacity")), op_4456);
}
}
tr_4460 = InvokeC(e_4453, "getAttribute", ref _ic[2448], ((V)("transform")));
if (!SEq(GetC(t_4451, "tr", ref _ic[2449]), tr_4460)) {
Set(t_4451, "tr", tr_4460);
if (tr_4460.IsNullish) {
InvokeC(GetC(t_4451, "p", ref _ic[2450]), "removeAttribute", ref _ic[2451], ((V)("transform")));
} else {
InvokeC(GetC(t_4451, "p", ref _ic[2452]), "setAttribute", ref _ic[2453], ((V)("transform")), tr_4460);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4398, "olLate", ref _ic[2456]) is var _t4467 && !Truthy(_t4467) ? _t4467 : GetC(GetC(I_4398, "olLate", ref _ic[2457]), "length", ref _ic[2458])) is var _t4468 && !Truthy(_t4468) ? _t4468 : (((IncM(I_4398, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4469 = default;
V seen_4470 = default;
root_4469 = (GetC(I_4398, "root", ref _ic[2459]) is var _t4471 && Truthy(_t4471) ? _t4471 : GetC(I_4398, "art", ref _ic[2460]));
seen_4470 = InvokeC(GetC(I_4398, "olLate", ref _ic[2466]), "some", ref _ic[2467], Fn((V _arrowThis4479, int _argc4472, V e_4478, V _a4475, V _a4476, V _a4477, V[] _rest4473) => {
V a_4480 = default;
double op_4481 = 0;
if (!(Truthy(GetC(e_4478, "isConnected", ref _ic[2461])))) {
return (false ? V.True : V.False);
}
a_4480 = e_4478;
op_4481 = 1D;
while (Truthy(((a_4480 is var _t4482 && !Truthy(_t4482) ? _t4482 : (!SEq(a_4480, root_4469) ? V.True : V.False)) is var _t4483 && !Truthy(_t4483) ? _t4483 : (SEqN(GetC(a_4480, "nodeType", ref _ic[2462]), 1D) ? V.True : V.False)))) {
V s2_4484 = default;
s2_4484 = Call(G("getComputedStyle"), V.Undef, a_4480);
if (SEqS(GetC(s2_4484, "display", ref _ic[2463]), "none")) {
return (false ? V.True : V.False);
}
op_4481 = (op_4481 * ToNum(GetC(s2_4484, "opacity", ref _ic[2464])));
a_4480 = GetC(a_4480, "parentNode", ref _ic[2465]);
}
return ((op_4481 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4470)) {
V r_4485 = default;
r_4485 = Call(outlineEls_89, V.Undef, I_4398);
if (Truthy(r_4485)) {
V have_4486 = default;
V tb_4487 = default;
have_4486 = New(G("Set"), InvokeC(GetC(I_4398, "olEls", ref _ic[2469]), "map", ref _ic[2470], Fn((V _arrowThis4495, int _argc4488, V o_4494, V _a4491, V _a4492, V _a4493, V[] _rest4489) => {
return GetC(o_4494, "e", ref _ic[2468]);
}, 1, "", true)));
tb_4487 = New(G("Set"), InvokeC((GetC(I_4398, "olTubes", ref _ic[2472]) is var _t4504 && Truthy(_t4504) ? _t4504 : Arr()), "map", ref _ic[2473], Fn((V _arrowThis4503, int _argc4496, V t_4502, V _a4499, V _a4500, V _a4501, V[] _rest4497) => {
return GetC(t_4502, "e", ref _ic[2471]);
}, 1, "", true)));
InvokeC(GetC(r_4485, "out", ref _ic[2478]), "forEach", ref _ic[2479], Fn((V _arrowThis4512, int _argc4505, V o_4511, V _a4508, V _a4509, V _a4510, V[] _rest4506) => {
if (!(Truthy(InvokeC(have_4486, "has", ref _ic[2475], GetC(o_4511, "e", ref _ic[2474]))))) {
InvokeC(GetC(I_4398, "olEls", ref _ic[2476]), "push", ref _ic[2477], o_4511);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4485, "tubes", ref _ic[2484]), "forEach", ref _ic[2485], Fn((V _arrowThis4520, int _argc4513, V t_4519, V _a4516, V _a4517, V _a4518, V[] _rest4514) => {
if (!(Truthy(InvokeC(tb_4487, "has", ref _ic[2481], GetC(t_4519, "e", ref _ic[2480]))))) {
InvokeC(GetC(I_4398, "olTubes", ref _ic[2482]), "push", ref _ic[2483], t_4519);
}
return default;
}, 1, "", true));
Set(I_4398, "olLate", InvokeC(GetC(I_4398, "olLate", ref _ic[2488]), "filter", ref _ic[2489], Fn((V _arrowThis4528, int _argc4521, V e_4527, V _a4524, V _a4525, V _a4526, V[] _rest4522) => {
return (GeN(InvokeC(GetC(r_4485, "late", ref _ic[2486]), "indexOf", ref _ic[2487], e_4527), 0D) ? V.True : V.False);
}, 1, "", true)));
Call(outline_91, V.Undef, I_4398);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_93 = Fn((V _self4529, int _argc4530, V I_4536, V L_4537, V _a4534, V _a4535, V[] _rest4531) => {
V svg_4538 = default;
V u_4539 = default;
V NS_4540 = default;
V df_4541 = default;
V mkL_4542 = default;
V T_4543 = default;
V tintOn_4544 = default;
V st_4545 = default;
V ac_4546 = default;
V rc_4547 = default;
V sh_4548 = default;
V mix_4549 = default;
V d_4550 = default;
V n_4551 = default;
V oc_4552 = default;
if (_self4529.IsNullish) _self4529 = GlobalV;
svg_4538 = (GetC(I_4536, "root", ref _ic[2490]) is var _t4553 && !Truthy(_t4553) ? _t4553 : GetC(GetC(I_4536, "root", ref _ic[2491]), "ownerSVGElement", ref _ic[2492]));
if (!(Truthy(svg_4538))) {
return default;
}
u_4539 = GetC(I_4536, "u", ref _ic[2493]);
NS_4540 = ((V)("http://www.w3.org/2000/svg"));
df_4541 = InvokeC(svg_4538, "querySelector", ref _ic[2494], ((V)("defs")));
mkL_4542 = Fn((V _arrowThis4563, int _argc4554, V tag_4560, V at_4561, V par_4562, V _a4559, V[] _rest4555) => {
V e_4564 = default;
e_4564 = InvokeC(G("document"), "createElementNS", ref _ic[2495], NS_4540, tag_4560);
InvokeC(Object_keys(at_4561), "forEach", ref _ic[2497], Fn((V _arrowThis4572, int _argc4565, V k_4571, V _a4568, V _a4569, V _a4570, V[] _rest4566) => {
return InvokeC(e_4564, "setAttribute", ref _ic[2496], k_4571, GetK(at_4561, k_4571));
}, 1, "", true));
if (Truthy(par_4562)) {
InvokeC(par_4562, "appendChild", ref _ic[2498], e_4564);
}
return e_4564;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4536, "lt", ref _ic[2499])))) {
V R_4573 = default;
V gm_4574 = default;
V tint_4575 = default;
V cast_4576 = default;
V part_4577 = default;
V E0_4578 = default;
V tailOL_4579 = default;
V wg0_4580 = default;
V whOL_4581 = default;
V WHISK_4582 = default;
if (!(Truthy(L_4537))) {
return default;
}
InvokeC(Object_keys(GetC(I_4536, "pg", ref _ic[2501])), "forEach", ref _ic[2502], Fn((V _arrowThis4590, int _argc4583, V k_4589, V _a4586, V _a4587, V _a4588, V[] _rest4584) => {
Set(GetK(GetC(I_4536, "pg", ref _ic[2500]), k_4589), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_4589).V(u_4539).End())));
return default;
}, 1, "", true));
InvokeC(df_4541, "insertAdjacentHTML", ref _ic[2506], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4539).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4536, "pg", ref _ic[2503])), "map", ref _ic[2504], Fn((V _arrowThis4598, int _argc4591, V k_4597, V _a4594, V _a4595, V _a4596, V[] _rest4592) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_4597).V(u_4539).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[2505], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4539).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4539).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4539).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_4573 = NewObj(4).Put("x", ((V)((-12D)))).Put("y", ((V)((-25D)))).Put("width", ((V)(124D))).Put("height", ((V)(128D))).V;
gm_4574 = Call(mkL_4542, V.Undef, ((V)("g")), NewObj(2).Put("mask", ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4539).S(")").End()))).Put("data-lt", ((V)(1D))).V);
Set(GetC(gm_4574, "style", ref _ic[2507]), "mixBlendMode", ((V)("multiply")));
tint_4575 = Call(mkL_4542, V.Undef, ((V)("rect")), Object_assign(NewObj(1).Put("fill", ((V)("#ffffff"))).V, R_4573), gm_4574);
Call(mkL_4542, V.Undef, ((V)("rect")), Object_assign(NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#la").V(u_4539).S(")").End()))).V, R_4573), gm_4574);
cast_4576 = Call(mkL_4542, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4539).S(")").End()))).Put("data-lt", ((V)(1D))).V);
InvokeC(GetC(GetC(I_4536, "shadow", ref _ic[2509]), "parentNode", ref _ic[2510]), "insertBefore", ref _ic[2511], cast_4576, GetC(I_4536, "shadow", ref _ic[2508]));
part_4577 = NewObj(0).V;
InvokeC(LPARTS_71, "forEach", ref _ic[2527], Fn((V _arrowThis4612, int _argc4599, V _a4601, V _a4602, V _a4603, V _a4604, V[] _rest4600) => {
V src_4613 = default;
V g_4614 = default;
V tube_4615 = default;
V P_4616 = default;
V mA_4617 = default;
V k_4607 = default;
V size_4609 = default;
V mode_4611 = default;
{ V _t4605 = ListOf(_a4601);
{ V _t4606 = GetIdx(_t4605, 0D);
k_4607 = _t4606; }
{ V _t4608 = GetIdx(_t4605, 1D);
size_4609 = _t4608; }
{ V _t4610 = GetIdx(_t4605, 2D);
mode_4611 = _t4610; }
}
src_4613 = Call(lightSrc_84, V.Undef, I_4536, k_4607);
if ((!(Truthy(src_4613)) || !(Truthy(GetK(GetC(I_4536, "pg", ref _ic[2512]), k_4607))))) {
return default;
}
g_4614 = Call(mkL_4542, V.Undef, ((V)("g")), NewObj(2).Put("pointer-events", ((V)("none"))).Put("data-lt", ((V)(1D))).V);
tube_4615 = (SEqS(mode_4611, "tube") ? V.True : V.False);
if (Truthy(tube_4615)) {
InvokeC(df_4541, "insertAdjacentHTML", ref _ic[2513], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_4607).V(u_4539).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4541, "insertAdjacentHTML", ref _ic[2514], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_4607).V(u_4539).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_4616 = NewObj(11).Put("k", k_4607).Put("size", size_4609).Put("src", src_4613).Put("g", g_4614).Put("tube", tube_4615).Put("occ", Arr()).Put("col", Call(rgbOf_78, V.Undef, src_4613)).Put("gs", (Truthy(tube_4615) ? V.Null : InvokeC(df_4541, "querySelector", ref _ic[2515], ((V)(JsStrBuf.Begin().S("#lsg").V(k_4607).V(u_4539).End()))))).Put("sh", Call(mkL_4542, V.Undef, ((V)("path")), (Truthy(tube_4615) ? NewObj(1).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_4607).V(u_4539).S(")").End()))).V : NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_4607).V(u_4539).S(")").End()))).V), g_4614)).Put("hi", (Truthy(tube_4615) ? V.Null : Call(mkL_4542, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4539).S(")").End()))).V, g_4614))).Put("tc", (Truthy(tube_4615) ? InvokeC(df_4541, "querySelector", ref _ic[2516], ((V)(JsStrBuf.Begin().S("#ltc").V(k_4607).V(u_4539).S(" path").End()))) : V.Null)).V;
InvokeC((GetK(LOCC_72, k_4607) is var _t4632 && Truthy(_t4632) ? _t4632 : Arr()), "forEach", ref _ic[2521], Fn((V _arrowThis4629, int _argc4618, V _a4620, V _a4621, V _a4622, V _a4623, V[] _rest4619) => {
V os_4630 = default;
V id_4631 = default;
V o_4626 = default;
V w_4628 = default;
{ V _t4624 = ListOf(_a4620);
{ V _t4625 = GetIdx(_t4624, 0D);
o_4626 = _t4625; }
{ V _t4627 = GetIdx(_t4624, 1D);
w_4628 = _t4627; }
}
os_4630 = Call(lightSrc_84, V.Undef, I_4536, o_4626);
if (!(Truthy(os_4630))) {
return default;
}
id_4631 = ((V)(JsStrBuf.Begin().S("lo").V(k_4607).V(o_4626).V(u_4539).End()));
InvokeC(df_4541, "insertAdjacentHTML", ref _ic[2517], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_4631).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
InvokeC(GetC(P_4616, "occ", ref _ic[2519]), "push", ref _ic[2520], NewObj(5).Put("o", o_4626).Put("w", w_4628).Put("src", os_4630).Put("c", InvokeC(df_4541, "querySelector", ref _ic[2518], ((V)(JsStrBuf.Begin().S("#").V(id_4631).S(" path").End())))).Put("e", Call(mkL_4542, V.Undef, ((V)("path")), NewObj(1).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#").V(id_4631).S(")").End()))).V, g_4614)).V);
return default;
}, 1, "", true));
mA_4617 = InvokeC(GetK(GetC(I_4536, "pg", ref _ic[2522]), k_4607), "getAttribute", ref _ic[2523], ((V)("mask")));
if (Truthy(mA_4617)) {
InvokeC(g_4614, "setAttribute", ref _ic[2524], ((V)("mask")), mA_4617);
}
SetK(part_4577, k_4607, P_4616);
InvokeC(GetK(GetC(I_4536, "pg", ref _ic[2525]), k_4607), "after", ref _ic[2526], g_4614);
return default;
}, 1, "", true));
E0_4578 = (GetC(I_4536, "E", ref _ic[2528]) is var _t4633 && Truthy(_t4633) ? _t4633 : NewObj(0).V);
tailOL_4579 = V.Null;
if (Truthy(((GetC(E0_4578, "tail", ref _ic[2529]) is var _t4634 && !Truthy(_t4634) ? _t4634 : (!(Truthy(GetC(E0_4578, "tailF", ref _ic[2530]))) ? V.True : V.False)) is var _t4635 && !Truthy(_t4635) ? _t4635 : (!(Truthy(GetC(part_4577, "tail", ref _ic[2531]))) ? V.True : V.False)))) {
V g_4636 = default;
V mp_4637 = default;
V tc_4638 = default;
InvokeC(df_4541, "insertAdjacentHTML", ref _ic[2532], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4539).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_4636 = Call(mkL_4542, V.Undef, ((V)("g")), NewObj(2).Put("pointer-events", ((V)("none"))).Put("data-lt", ((V)(1D))).V);
mp_4637 = InvokeC(df_4541, "querySelectorAll", ref _ic[2533], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4539).S(" path").End())));
tc_4638 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_4638 = (Call(rgbP_77, V.Undef, GetC(Call(G("getComputedStyle"), V.Undef, GetC(E0_4578, "tail", ref _ic[2535])), "stroke", ref _ic[2536])) is var _t4639 && Truthy(_t4639) ? _t4639 : tc_4638);
} catch (System.Exception _ex4640) {
V x_4641 = default;
x_4641 = Caught(_ex4640);

}
Set(part_4577, "tail", NewObj(10).Put("k", ((V)("tail"))).Put("size", ((V)(16D))).Put("src", GetC(E0_4578, "tail", ref _ic[2537])).Put("g", g_4636).Put("occ", Arr()).Put("st", (true ? V.True : V.False)).Put("col", tc_4638).Put("sh", Call(mkL_4542, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("mask", ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4539).S(")").End()))).V, g_4636)).Put("mw", GetIdx(mp_4637, 0D)).Put("mb", GetIdx(mp_4637, 1D)).V);
InvokeC(GetC(GetC(I_4536, "pg", ref _ic[2538]), "tail", ref _ic[2539]), "after", ref _ic[2540], g_4636);
}
wg0_4580 = ((GetC(E0_4578, "wh", ref _ic[2541]) is var _t4642 && !Truthy(_t4642) ? _t4642 : GetIdx(GetC(E0_4578, "wh", ref _ic[2542]), 0D)) is var _t4643 && !Truthy(_t4643) ? _t4643 : GetC(GetIdx(GetC(E0_4578, "wh", ref _ic[2543]), 0D), "parentNode", ref _ic[2544]));
whOL_4581 = V.Null;
WHISK_4582 = (false ? V.True : V.False);
if (Truthy(((WHISK_4582 is var _t4644 && !Truthy(_t4644) ? _t4644 : wg0_4580) is var _t4646 && !Truthy(_t4646) ? _t4646 : (!SEqS((InvokeC(wg0_4580, "getAttribute", ref _ic[2545], ((V)("stroke"))) is var _t4645 && Truthy(_t4645) ? _t4645 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_4647 = default;
g_4647 = Call(mkL_4542, V.Undef, ((V)("g")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("pointer-events", ((V)("none"))).Put("data-lt", ((V)(1D))).V);
InvokeC(wg0_4580, "before", ref _ic[2546], g_4647);
whOL_4581 = NewObj(5).Put("g", g_4647).Put("wg", wg0_4580).Put("c0", InvokeC(wg0_4580, "getAttribute", ref _ic[2547], ((V)("stroke")))).Put("w0", (((V)(ToNum(InvokeC(wg0_4580, "getAttribute", ref _ic[2548], ((V)("stroke-width")))))) is var _t4648 && Truthy(_t4648) ? _t4648 : ((V)(0.9)))).Put("ps", InvokeC(GetC(E0_4578, "wh", ref _ic[2549]), "map", ref _ic[2550], Fn((V _arrowThis4655, int _argc4649, V _a4651, V _a4652, V _a4653, V _a4654, V[] _rest4650) => {
return Call(mkL_4542, V.Undef, ((V)("path")), NewObj(0).V, g_4647);
}, 0, "", true))).V;
}
InvokeC(GetC(I_4536, "root", ref _ic[2551]), "appendChild", ref _ic[2552], gm_4574);
Set(I_4536, "lt", NewObj(8).Put("gm", gm_4574).Put("tint", tint_4575).Put("cast", cast_4576).Put("part", part_4577).Put("tailOL", tailOL_4579).Put("whOL", whOL_4581).Put("ga", InvokeC(df_4541, "querySelector", ref _ic[2553], ((V)(JsStrBuf.Begin().S("#la").V(u_4539).End())))).Put("ghi", InvokeC(df_4541, "querySelector", ref _ic[2554], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4539).End())))).V);
}
T_4543 = GetC(I_4536, "lt", ref _ic[2555]);
Set(T_4543, "L", (L_4537 is var _t4656 && Truthy(_t4656) ? _t4656 : V.Null));
InvokeC(InvokeC(Arr(GetC(T_4543, "cast", ref _ic[2560])), "concat", ref _ic[2561], InvokeC(Object_values(GetC(T_4543, "part", ref _ic[2558])), "map", ref _ic[2559], Fn((V _arrowThis4672, int _argc4665, V P_4671, V _a4668, V _a4669, V _a4670, V[] _rest4666) => {
return GetC(P_4671, "g", ref _ic[2557]);
}, 1, "", true))), "forEach", ref _ic[2562], Fn((V _arrowThis4664, int _argc4657, V e_4663, V _a4660, V _a4661, V _a4662, V[] _rest4658) => {
Set(GetC(e_4663, "style", ref _ic[2556]), "display", ((V)((Truthy(L_4537) ? "" : "none"))));
return default;
}, 1, "", true));
InvokeC(GetC(I_4536, "shadow", ref _ic[2565]), "setAttribute", ref _ic[2566], ((V)("fill")), (Truthy((L_4537 is var _t4673 && !Truthy(_t4673) ? _t4673 : GetC(L_4537, "castC", ref _ic[2564]))) ? GetC(L_4537, "castC", ref _ic[2563]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4537))) {
Set(GetC(GetC(T_4543, "gm", ref _ic[2567]), "style", ref _ic[2568]), "display", ((V)("none")));
if (Truthy(GetC(T_4543, "tailOL", ref _ic[2569]))) {
Set(GetC(GetC(T_4543, "tailOL", ref _ic[2570]), "style", ref _ic[2571]), "display", ((V)("none")));
}
if (Truthy(GetC(T_4543, "whOL", ref _ic[2572]))) {
Set(GetC(GetC(GetC(T_4543, "whOL", ref _ic[2573]), "g", ref _ic[2574]), "style", ref _ic[2575]), "display", ((V)("none")));
InvokeC(GetC(GetC(T_4543, "whOL", ref _ic[2578]), "wg", ref _ic[2579]), "setAttribute", ref _ic[2580], ((V)("stroke")), GetC(GetC(T_4543, "whOL", ref _ic[2576]), "c0", ref _ic[2577]));
}
return default;
}
tintOn_4544 = ((!(!(Truthy((GetC(L_4537, "tint", ref _ic[2581]) is var _t4674 && !Truthy(_t4674) ? _t4674 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _ic[2583], GetC(L_4537, "tint", ref _ic[2582])))) ? V.True : V.False))))) || GtN((GetC(L_4537, "ao", ref _ic[2584]) is var _t4675 && Truthy(_t4675) ? _t4675 : ((V)(0D))), 0D)) ? V.True : V.False);
Set(GetC(GetC(T_4543, "gm", ref _ic[2585]), "style", ref _ic[2586]), "display", ((V)((Truthy(tintOn_4544) ? "" : "none"))));
st_4545 = Fn((V _arrowThis4684, int _argc4676, V g_4682, V cols_4683, V _a4680, V _a4681, V[] _rest4677) => {
return InvokeC(new ArrBuilder().Spread(GetC(g_4682, "children", ref _ic[2589])).V, "forEach", ref _ic[2590], Fn((V _arrowThis4693, int _argc4685, V s_4691, V i_4692, V _a4689, V _a4690, V[] _rest4686) => {
InvokeC(s_4691, "setAttribute", ref _ic[2587], ((V)("stop-color")), GetIdx(GetK(cols_4683, i_4692), 0D));
InvokeC(s_4691, "setAttribute", ref _ic[2588], ((V)("stop-opacity")), GetIdx(GetK(cols_4683, i_4692), 1D));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4546 = ((GetC(L_4537, "aoC", ref _ic[2591]) is var _t4694 && Truthy(_t4694) ? _t4694 : GetC(L_4537, "shC", ref _ic[2592])) is var _t4695 && Truthy(_t4695) ? _t4695 : ((V)("#5a2a48")));
rc_4547 = (GetC(L_4537, "rimC", ref _ic[2593]) is var _t4696 && Truthy(_t4696) ? _t4696 : ((V)("#fff3d2")));
sh_4548 = (GetC(L_4537, "sh", ref _ic[2595]).IsNullish ? ((V)(0.4)) : GetC(L_4537, "sh", ref _ic[2594]));
mix_4549 = (GetC(L_4537, "shMix", ref _ic[2597]).IsNullish ? ((V)(1D)) : GetC(L_4537, "shMix", ref _ic[2596]));
Call(st_4545, V.Undef, GetC(T_4543, "ga", ref _ic[2598]), Arr(Arr(ac_4546, ((V)(0D))), Arr(ac_4546, (GetC(L_4537, "ao", ref _ic[2599]) is var _t4697 && Truthy(_t4697) ? _t4697 : ((V)(0D))))));
InvokeC(GetC(T_4543, "tint", ref _ic[2601]), "setAttribute", ref _ic[2602], ((V)("fill")), (GetC(L_4537, "tint", ref _ic[2600]) is var _t4698 && Truthy(_t4698) ? _t4698 : ((V)("#ffffff"))));
Call(st_4545, V.Undef, GetC(T_4543, "ghi", ref _ic[2603]), Arr(Arr(rc_4547, (GetC(L_4537, "rim", ref _ic[2604]) is var _t4699 && Truthy(_t4699) ? _t4699 : ((V)(0D)))), Arr(rc_4547, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4543, "cast", ref _ic[2607]), "ownerSVGElement", ref _ic[2608]), "querySelector", ref _ic[2609], ((V)(JsStrBuf.Begin().S("#lc").V(u_4539).End()))), "children", ref _ic[2610])).V, "forEach", ref _ic[2611], Fn((V _arrowThis4707, int _argc4700, V s_4706, V _a4703, V _a4704, V _a4705, V[] _rest4701) => {
return InvokeC(s_4706, "setAttribute", ref _ic[2606], ((V)("stop-color")), (GetC(L_4537, "castC", ref _ic[2605]) is var _t4708 && Truthy(_t4708) ? _t4708 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4550 = (GetC(L_4537, "dir", ref _ic[2612]) is var _t4709 && Truthy(_t4709) ? _t4709 : Arr(((V)(0.7)), ((V)(0.6))));
n_4551 = (((V)(Hypot(ToNum(GetIdx(d_4550, 0D)), ToNum(GetIdx(d_4550, 1D))))) is var _t4710 && Truthy(_t4710) ? _t4710 : ((V)(1D)));
Set(T_4543, "dx", ((V)((ToNum(GetIdx(d_4550, 0D)) / ToNum(n_4551)))));
Set(T_4543, "dy", ((V)((ToNum(GetIdx(d_4550, 1D)) / ToNum(n_4551)))));
InvokeC(GetC(T_4543, "ghi", ref _ic[2614]), "setAttribute", ref _ic[2615], ((V)("cx")), ((V)(H378((0.5 - (0.24 * ToNum(GetC(T_4543, "dx", ref _ic[2613]))))))));
InvokeC(GetC(T_4543, "ghi", ref _ic[2617]), "setAttribute", ref _ic[2618], ((V)("cy")), ((V)(H378((0.42 - (0.24 * ToNum(GetC(T_4543, "dy", ref _ic[2616]))))))));
InvokeC(Object_values(GetC(T_4543, "part", ref _ic[2642])), "forEach", ref _ic[2643], Fn((V _arrowThis4718, int _argc4711, V P_4717, V _a4714, V _a4715, V _a4716, V[] _rest4712) => {
V sc_4719 = default;
Set(P_4717, "sc", (Truthy(GetC(L_4537, "shC", ref _ic[2622])) ? Call(mixHex_83, V.Undef, Call(shadeOf_82, V.Undef, GetC(P_4717, "col", ref _ic[2619])), GetC(L_4537, "shC", ref _ic[2620]), mix_4549) : Call(shadeOf_82, V.Undef, GetC(P_4717, "col", ref _ic[2621]))));
sc_4719 = GetC(P_4717, "sc", ref _ic[2623]);
if (Truthy(GetC(P_4717, "gs", ref _ic[2624]))) {
Call(st_4545, V.Undef, GetC(P_4717, "gs", ref _ic[2625]), Arr(Arr(sc_4719, ((V)(0D))), Arr(sc_4719, ((V)((ToNum(sh_4548) * 0.42)))), Arr(sc_4719, ((V)((ToNum(sh_4548) * 0.85)))), Arr(sc_4719, sh_4548)));
InvokeC(GetC(P_4717, "gs", ref _ic[2627]), "setAttribute", ref _ic[2628], ((V)("cx")), ((V)(H378((0.5 - (0.2 * ToNum(GetC(T_4543, "dx", ref _ic[2626]))))))));
InvokeC(GetC(P_4717, "gs", ref _ic[2630]), "setAttribute", ref _ic[2631], ((V)("cy")), ((V)(H378((0.5 - (0.2 * ToNum(GetC(T_4543, "dy", ref _ic[2629]))))))));
}
if (Truthy(GetC(P_4717, "tube", ref _ic[2632]))) {
InvokeC(GetC(P_4717, "sh", ref _ic[2633]), "setAttribute", ref _ic[2634], ((V)("fill")), sc_4719);
InvokeC(GetC(P_4717, "sh", ref _ic[2635]), "setAttribute", ref _ic[2636], ((V)("opacity")), ((V)(H378((ToNum(sh_4548) * 0.8)))));
}
if (Truthy(GetC(P_4717, "st", ref _ic[2637]))) {
InvokeC(GetC(P_4717, "sh", ref _ic[2638]), "setAttribute", ref _ic[2639], ((V)("stroke")), sc_4719);
InvokeC(GetC(P_4717, "sh", ref _ic[2640]), "setAttribute", ref _ic[2641], ((V)("opacity")), ((V)(H378((ToNum(sh_4548) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4552 = (GetC(L_4537, "occ", ref _ic[2645]).IsNullish ? sh_4548 : GetC(L_4537, "occ", ref _ic[2644]));
InvokeC(Object_values(GetC(T_4543, "part", ref _ic[2654])), "forEach", ref _ic[2655], Fn((V _arrowThis4727, int _argc4720, V P_4726, V _a4723, V _a4724, V _a4725, V[] _rest4721) => {
return InvokeC(GetC(P_4726, "occ", ref _ic[2652]), "forEach", ref _ic[2653], Fn((V _arrowThis4735, int _argc4728, V O_4734, V _a4731, V _a4732, V _a4733, V[] _rest4729) => {
InvokeC(GetC(O_4734, "e", ref _ic[2647]), "setAttribute", ref _ic[2648], ((V)("fill")), GetC(P_4726, "sc", ref _ic[2646]));
InvokeC(GetC(O_4734, "e", ref _ic[2650]), "setAttribute", ref _ic[2651], ((V)("opacity")), ((V)(H378(Min(0.9, ((ToNum(oc_4552) * ToNum(GetC(O_4734, "w", ref _ic[2649]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
Set(T_4543, "lw", (GetC(L_4537, "line", ref _ic[2656]) is var _t4736 && Truthy(_t4736) ? _t4736 : ((V)(0D))));
Set(T_4543, "dirty", ((V)(1D)));
if (Truthy(GetC(T_4543, "whOL", ref _ic[2657]))) {
V W_4737 = default;
W_4737 = GetC(T_4543, "whOL", ref _ic[2658]);
Set(GetC(GetC(W_4737, "g", ref _ic[2660]), "style", ref _ic[2661]), "display", ((V)((Truthy(GetC(T_4543, "lw", ref _ic[2659])) ? "" : "none"))));
InvokeC(GetC(W_4737, "wg", ref _ic[2665]), "setAttribute", ref _ic[2666], ((V)("stroke")), (Truthy(GetC(T_4543, "lw", ref _ic[2664])) ? Call(mixHex_83, V.Undef, GetC(W_4737, "c0", ref _ic[2662]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_4737, "c0", ref _ic[2663])));
InvokeC(GetC(W_4737, "g", ref _ic[2672]), "setAttribute", ref _ic[2673], ((V)("stroke")), (GetC(L_4537, "lineC", ref _ic[2667]) is var _t4740 && Truthy(_t4740) ? _t4740 : Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, ((GetC(I_4536, "E", ref _ic[2668]) is var _t4738 && !Truthy(_t4738) ? _t4738 : GetC(GetC(I_4536, "E", ref _ic[2669]), "skull", ref _ic[2670])) is var _t4739 && Truthy(_t4739) ? _t4739 : GetC(I_4536, "root", ref _ic[2671]))))));
InvokeC(GetC(W_4737, "g", ref _ic[2676]), "setAttribute", ref _ic[2677], ((V)("stroke-width")), ((V)(H378(ToNum(Add(GetC(W_4737, "w0", ref _ic[2674]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4543, "lw", ref _ic[2675])) * 0.3)))))))))));
InvokeC(GetC(W_4737, "ps", ref _ic[2678]), "forEach", ref _ic[2679], Fn((V _arrowThis4748, int _argc4741, V q_4747, V _a4744, V _a4745, V _a4746, V[] _rest4742) => {
Set(q_4747, "_d", V.Null);
Set(q_4747, "_o", V.Null);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_94 = Fn((V _self4749, int _argc4750, V I_4756, V P_4757, V G_4758, V sq_4759, V[] _rest4751) => {
V T_4761 = default;
V L_4762 = default;
V S_4763 = default;
V cx_4764 = default;
V dx_4765 = default;
V dy_4766 = default;
double len_4767 = 0;
double off_4768 = 0;
V gl_4760 = default;
if (_self4749.IsNullish) _self4749 = GlobalV;
gl_4760 = (_argc4750 > 4 ? _rest4751[0] : V.Undef);
T_4761 = GetC(I_4756, "lt", ref _ic[2680]);
L_4762 = (T_4761 is var _t4769 && !Truthy(_t4769) ? _t4769 : GetC(T_4761, "L", ref _ic[2681]));
if (!(Truthy(L_4762))) {
return default;
}
S_4763 = Fn((V _arrowThis4779, int _argc4770, V e_4776, V a_4777, V v_4778, V _a4775, V[] _rest4771) => {
return InvokeC(e_4776, "setAttribute", ref _ic[2682], a_4777, ((V)(H378(ToNum(v_4778)))));
}, 3, "", true);
cx_4764 = Add(Add(((V)(50D)), GetC(P_4757, "x", ref _ic[2683])), ((V)((ToNum(GetC(P_4757, "lean", ref _ic[2684])) * 0.1))));
dx_4765 = GetC(T_4761, "dx", ref _ic[2685]);
dy_4766 = GetC(T_4761, "dy", ref _ic[2686]);
if (!SEqS(GetC(GetC(GetC(T_4761, "gm", ref _ic[2687]), "style", ref _ic[2688]), "display", ref _ic[2689]), "none")) {
Call(S_4763, V.Undef, GetC(T_4761, "ga", ref _ic[2690]), ((V)("y1")), ((V)(((ToNum(G_4758) - 19D) - (ToNum(gl_4760) * 0.6)))));
Call(S_4763, V.Undef, GetC(T_4761, "ga", ref _ic[2691]), ((V)("y2")), ((V)((ToNum(Add(G_4758, ((V)(1D)))) - (ToNum(gl_4760) * 0.6)))));
}
InvokeC(Object_values(GetC(T_4761, "part", ref _ic[2794])), "forEach", ref _ic[2795], Fn((V _arrowThis4787, int _argc4780, V Q_4786, V _a4783, V _a4784, V _a4785, V[] _rest4781) => {
V dd_4788 = default;
V vis_4789 = default;
V O_4790 = default;
V po_4791 = default;
V so_4792 = default;
double op_4793 = 0;
V fr_4794 = default;
dd_4788 = (InvokeC(GetC(Q_4786, "src", ref _ic[2692]), "getAttribute", ref _ic[2693], ((V)("d"))) is var _t4795 && Truthy(_t4795) ? _t4795 : ((V)("")));
vis_4789 = ((dd_4788 is var _t4796 && !Truthy(_t4796) ? _t4796 : (!SEqS(GetC(GetC(GetC(Q_4786, "src", ref _ic[2694]), "style", ref _ic[2695]), "display", ref _ic[2696]), "none") ? V.True : V.False)) is var _t4797 && !Truthy(_t4797) ? _t4797 : (!SEqS(InvokeC(GetC(Q_4786, "src", ref _ic[2697]), "getAttribute", ref _ic[2698], ((V)("opacity"))), "0") ? V.True : V.False));
O_4790 = (Truthy((GetC(Q_4786, "st", ref _ic[2700]) is var _t4798 && !Truthy(_t4798) ? _t4798 : GetC(T_4761, "lw", ref _ic[2701]))) ? GetC(T_4761, "tailOL", ref _ic[2699]) : V.Null);
if (!(Truthy(vis_4789))) {
if (!SEqS(GetC(GetC(GetC(Q_4786, "g", ref _ic[2702]), "style", ref _ic[2703]), "display", ref _ic[2704]), "none")) {
Set(GetC(GetC(Q_4786, "g", ref _ic[2705]), "style", ref _ic[2706]), "display", ((V)("none")));
}
if (Truthy(O_4790)) {
Set(GetC(O_4790, "style", ref _ic[2707]), "display", ((V)("none")));
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_4786, "g", ref _ic[2708]), "style", ref _ic[2709]), "display", ref _ic[2710]), "none")) {
Set(GetC(GetC(Q_4786, "g", ref _ic[2711]), "style", ref _ic[2712]), "display", ((V)("")));
}
if (!SEq(GetC(GetC(Q_4786, "g", ref _ic[2713]), "previousSibling", ref _ic[2714]), GetK(GetC(I_4756, "pg", ref _ic[2715]), GetC(Q_4786, "k", ref _ic[2716])))) {
InvokeC(GetK(GetC(I_4756, "pg", ref _ic[2718]), GetC(Q_4786, "k", ref _ic[2719])), "after", ref _ic[2720], GetC(Q_4786, "g", ref _ic[2717]));
}
po_4791 = InvokeC(GetK(GetC(I_4756, "pg", ref _ic[2721]), GetC(Q_4786, "k", ref _ic[2722])), "getAttribute", ref _ic[2723], ((V)("opacity")));
so_4792 = InvokeC(GetC(Q_4786, "src", ref _ic[2724]), "getAttribute", ref _ic[2725], ((V)("opacity")));
op_4793 = ((po_4791.IsNullish ? 1D : ToNum(po_4791)) * (so_4792.IsNullish ? 1D : ToNum(so_4792)));
InvokeC(GetC(Q_4786, "g", ref _ic[2726]), "setAttribute", ref _ic[2727], ((V)("opacity")), ((V)(H378(op_4793))));
if (Truthy(GetC(Q_4786, "st", ref _ic[2728]))) {
V tw_4799 = default;
V key_4800 = default;
double sw_4801 = 0;
double w_4802 = 0;
if (Truthy(O_4790)) {
if (SEqS(GetC(GetC(O_4790, "style", ref _ic[2729]), "display", ref _ic[2730]), "none")) {
Set(GetC(O_4790, "style", ref _ic[2731]), "display", ((V)("")));
}
if (!SEq(GetC(O_4790, "nextSibling", ref _ic[2732]), GetC(GetC(I_4756, "pg", ref _ic[2733]), "tail", ref _ic[2734]))) {
InvokeC(GetC(GetC(I_4756, "pg", ref _ic[2735]), "tail", ref _ic[2736]), "before", ref _ic[2737], O_4790);
}
InvokeC(O_4790, "setAttribute", ref _ic[2738], ((V)("opacity")), ((V)(H378(op_4793))));
}
tw_4799 = (((V)(ToNum(InvokeC(GetC(Q_4786, "src", ref _ic[2739]), "getAttribute", ref _ic[2740], ((V)("stroke-width")))))) is var _t4803 && Truthy(_t4803) ? _t4803 : ((V)(7D)));
key_4800 = Add(Add(dd_4788, tw_4799), GetC(T_4761, "lw", ref _ic[2741]));
if ((SEq(GetC(Q_4786, "d", ref _ic[2742]), key_4800) && !(Truthy(GetC(T_4761, "dirty", ref _ic[2743]))))) {
return default;
}
Set(Q_4786, "d", key_4800);
sw_4801 = H378(ToNum(tw_4799));
w_4802 = (ToNum(tw_4799) * 0.36);
InvokeC(Arr(GetC(Q_4786, "sh", ref _ic[2746]), GetC(Q_4786, "mw", ref _ic[2747]), GetC(Q_4786, "mb", ref _ic[2748])), "forEach", ref _ic[2749], Fn((V _arrowThis4811, int _argc4804, V e_4810, V _a4807, V _a4808, V _a4809, V[] _rest4805) => {
InvokeC(e_4810, "setAttribute", ref _ic[2744], ((V)("d")), dd_4788);
InvokeC(e_4810, "setAttribute", ref _ic[2745], ((V)("stroke-width")), ((V)(sw_4801)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_4786, "mb", ref _ic[2750]), "setAttribute", ref _ic[2751], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H378(((-ToNum(dx_4765)) * w_4802))).S(" ").N(H378(((-ToNum(dy_4766)) * w_4802))).S(")").End())));
if (Truthy(O_4790)) {
InvokeC(O_4790, "setAttribute", ref _ic[2752], ((V)("d")), dd_4788);
InvokeC(O_4790, "setAttribute", ref _ic[2754], ((V)("stroke-width")), ((V)(H378(ToNum(Add(tw_4799, ((V)((2D * ToNum(GetC(T_4761, "lw", ref _ic[2753])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_4786, "d", ref _ic[2755]), dd_4788) ? V.True : V.False) is var _t4812 && Truthy(_t4812) ? _t4812 : GetC(T_4761, "dirty", ref _ic[2756])))) {
Set(Q_4786, "d", dd_4788);
InvokeC(GetC(Q_4786, "sh", ref _ic[2757]), "setAttribute", ref _ic[2758], ((V)("d")), dd_4788);
if (Truthy(GetC(Q_4786, "hi", ref _ic[2759]))) {
InvokeC(GetC(Q_4786, "hi", ref _ic[2760]), "setAttribute", ref _ic[2761], ((V)("d")), dd_4788);
}
if (Truthy(GetC(Q_4786, "tc", ref _ic[2762]))) {
double w_4813 = 0;
w_4813 = (ToNum(GetC(Q_4786, "size", ref _ic[2763])) * 0.22);
InvokeC(GetC(Q_4786, "tc", ref _ic[2764]), "setAttribute", ref _ic[2765], ((V)("d")), Add(LRECT_73, dd_4788));
InvokeC(GetC(Q_4786, "tc", ref _ic[2766]), "setAttribute", ref _ic[2767], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H378(((-ToNum(dx_4765)) * w_4813))).S(" ").N(H378(((-ToNum(dy_4766)) * w_4813))).S(")").End())));
}
}
fr_4794 = ((SEqS(GetIdx(GetC(Q_4786, "k", ref _ic[2768]), 0D), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_4756, "pg", ref _ic[2771]), "body", ref _ic[2772]), "compareDocumentPosition", ref _ic[2773], GetK(GetC(I_4756, "pg", ref _ic[2769]), GetC(Q_4786, "k", ref _ic[2770]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_4786, "occ", ref _ic[2792]), "forEach", ref _ic[2793], Fn((V _arrowThis4821, int _argc4814, V O_4820, V _a4817, V _a4818, V _a4819, V[] _rest4815) => {
V od_4822 = default;
double k_4823 = 0;
if (SEqS(GetC(O_4820, "o", ref _ic[2774]), "body")) {
V dp_4824 = default;
dp_4824 = ((V)((Truthy(fr_4794) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_4820, "e", ref _ic[2775]), "style", ref _ic[2776]), "display", ref _ic[2777]), dp_4824)) {
Set(GetC(GetC(O_4820, "e", ref _ic[2778]), "style", ref _ic[2779]), "display", dp_4824);
}
}
od_4822 = (InvokeC(GetC(O_4820, "src", ref _ic[2780]), "getAttribute", ref _ic[2781], ((V)("d"))) is var _t4825 && Truthy(_t4825) ? _t4825 : ((V)("")));
if (((SEq(GetC(O_4820, "d", ref _ic[2782]), od_4822) && SEq(GetC(O_4820, "dd", ref _ic[2783]), dd_4788)) && !(Truthy(GetC(T_4761, "dirty", ref _ic[2784]))))) {
return default;
}
Set(O_4820, "d", od_4822);
Set(O_4820, "dd", dd_4788);
InvokeC(GetC(O_4820, "e", ref _ic[2785]), "setAttribute", ref _ic[2786], ((V)("d")), dd_4788);
InvokeC(GetC(O_4820, "c", ref _ic[2787]), "setAttribute", ref _ic[2788], ((V)("d")), od_4822);
k_4823 = (SEqS(GetC(O_4820, "o", ref _ic[2789]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_4820, "c", ref _ic[2790]), "setAttribute", ref _ic[2791], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H378(((ToNum(dx_4765) * 2.2) * k_4823))).S(" ").N(H378(((2.6 + (Max(0D, ToNum(dy_4766)) * 1.8)) * k_4823))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
Set(T_4761, "dirty", ((V)(0D)));
if (Truthy((GetC(T_4761, "whOL", ref _ic[2796]) is var _t4826 && !Truthy(_t4826) ? _t4826 : GetC(T_4761, "lw", ref _ic[2797])))) {
InvokeC(GetC(GetC(I_4756, "E", ref _ic[2806]), "wh", ref _ic[2807]), "forEach", ref _ic[2808], Fn((V _arrowThis4835, int _argc4827, V w_4833, V i_4834, V _a4831, V _a4832, V[] _rest4828) => {
V q_4836 = default;
V d_4837 = default;
V o_4838 = default;
q_4836 = GetK(GetC(GetC(T_4761, "whOL", ref _ic[2798]), "ps", ref _ic[2799]), i_4834);
if (!(Truthy(q_4836))) {
return default;
}
d_4837 = (InvokeC(w_4833, "getAttribute", ref _ic[2800], ((V)("d"))) is var _t4839 && Truthy(_t4839) ? _t4839 : ((V)("")));
o_4838 = InvokeC(w_4833, "getAttribute", ref _ic[2801], ((V)("opacity")));
if (!SEq(GetC(q_4836, "_d", ref _ic[2802]), d_4837)) {
Set(q_4836, "_d", d_4837);
InvokeC(q_4836, "setAttribute", ref _ic[2803], ((V)("d")), d_4837);
}
if (!SEq(GetC(q_4836, "_o", ref _ic[2804]), o_4838)) {
Set(q_4836, "_o", o_4838);
if (!o_4838.IsNullish) {
InvokeC(q_4836, "setAttribute", ref _ic[2805], ((V)("opacity")), ((V)(H378(Min(1D, (ToNum(o_4838) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_4756, "faceW", ref _ic[2809]))) {
InvokeC((GetC(GetC(I_4756, "E", ref _ic[2826]), "eyes", ref _ic[2827]) is var _t4854 && Truthy(_t4854) ? _t4854 : Arr()), "forEach", ref _ic[2828], Fn((V _arrowThis4847, int _argc4840, V o_4846, V _a4843, V _a4844, V _a4845, V[] _rest4841) => {
V ed_4848 = default;
V sw_4849 = default;
double w_4850 = 0;
V op_4851 = default;
if (!(Truthy(GetC(o_4846, "ring", ref _ic[2810])))) {
return default;
}
ed_4848 = (InvokeC(GetC(o_4846, "e", ref _ic[2811]), "getAttribute", ref _ic[2812], ((V)("d"))) is var _t4852 && Truthy(_t4852) ? _t4852 : ((V)("")));
sw_4849 = (((V)(ToNum(InvokeC(GetC(o_4846, "e", ref _ic[2813]), "getAttribute", ref _ic[2814], ((V)("stroke-width")))))) is var _t4853 && Truthy(_t4853) ? _t4853 : ((V)(0D)));
w_4850 = H378(ToNum(Add(sw_4849, ((V)((ToNum(GetC(I_4756, "faceW", ref _ic[2815])) * 1.7))))));
op_4851 = InvokeC(GetC(o_4846, "e", ref _ic[2816]), "getAttribute", ref _ic[2817], ((V)("opacity")));
if (!SEq(GetC(o_4846, "ringD", ref _ic[2818]), ed_4848)) {
Set(o_4846, "ringD", ed_4848);
InvokeC(GetC(o_4846, "ring", ref _ic[2819]), "setAttribute", ref _ic[2820], ((V)("d")), ed_4848);
}
if (!SEqN(GetC(o_4846, "ringW", ref _ic[2821]), w_4850)) {
Set(o_4846, "ringW", ((V)(w_4850)));
InvokeC(GetC(o_4846, "ring", ref _ic[2822]), "setAttribute", ref _ic[2823], ((V)("stroke-width")), ((V)(w_4850)));
}
if (!op_4851.IsNullish) {
InvokeC(GetC(o_4846, "ring", ref _ic[2824]), "setAttribute", ref _ic[2825], ((V)("opacity")), op_4851);
}
return default;
}, 1, "", true));
}
len_4767 = (ToNum((GetC(L_4762, "castLen", ref _ic[2829]) is var _t4855 && Truthy(_t4855) ? _t4855 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_4760) / 60D))));
off_4768 = ((ToNum(dx_4765) * len_4767) * 0.55);
Call(S_4763, V.Undef, GetC(T_4761, "cast", ref _ic[2830]), ((V)("cx")), Add(cx_4764, ((V)(off_4768))));
Call(S_4763, V.Undef, GetC(T_4761, "cast", ref _ic[2831]), ((V)("cy")), Add(Add(G_4758, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_4766)) * 0.6)))));
Call(S_4763, V.Undef, GetC(T_4761, "cast", ref _ic[2832]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_4759) * 0.45))) + (System.Math.Abs(off_4768) * 0.8)))));
Call(S_4763, V.Undef, GetC(T_4761, "cast", ref _ic[2833]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_4760) / 90D))))));
InvokeC(GetC(T_4761, "cast", ref _ic[2835]), "setAttribute", ref _ic[2836], ((V)("opacity")), ((V)(H378((ToNum((GetC(L_4762, "cast", ref _ic[2834]) is var _t4856 && Truthy(_t4856) ? _t4856 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_4760) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_95 = Fn((V _self4857, int _argc4858, V host_4864, V key_4865, V opts_4866, V _a4863, V[] _rest4859) => {
V ak0_4867 = default;
V D_4868 = default;
V u_4869 = default;
V now_4870 = default;
V I_4871 = default;
V wrap_4872 = default;
V svg_4873 = default;
V loc_4874 = default;
V up_4875 = default;
if (_self4857.IsNullish) _self4857 = GlobalV;
ak0_4867 = key_4865;
key_4865 = ((GetC(G("window"), "SQ_ALIAS", ref _ic[2837]) is var _t4876 && !Truthy(_t4876) ? _t4876 : GetK(GetC(G("window"), "SQ_ALIAS", ref _ic[2838]), key_4865)) is var _t4877 && Truthy(_t4877) ? _t4877 : key_4865);
opts_4866 = (opts_4866 is var _t4878 && Truthy(_t4878) ? _t4878 : NewObj(0).V);
D_4868 = (GetK(DEFS_34, key_4865) is var _t4879 && Truthy(_t4879) ? _t4879 : GetC(DEFS_34, "mittens", ref _ic[2839]));
u_4869 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_68).End()));
now_4870 = InvokeC(G("performance"), "now", ref _ic[2840]);
I_4871 = NewObj(33).Put("D", D_4868).Put("lookM", (!GetC(opts_4866, "look", ref _ic[2842]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_4866, "look", ref _ic[2841]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_4866, "onState", ref _ic[2843])).Put("cur", NewObj(2).Put("name", ((V)("idle"))).Put("t0", now_4870).V).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_4870, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_4870, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_4866, "fidgets", ref _ic[2844]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_4867).Put("flw", New(Fol_20, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_20, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_20, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_4872 = InvokeC(G("document"), "createElement", ref _ic[2845], ((V)("div")));
Set(GetC(wrap_4872, "style", ref _ic[2846]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")));
Set(host_4864, "innerHTML", ((V)("")));
InvokeC(host_4864, "appendChild", ref _ic[2847], wrap_4872);
svg_4873 = Call(mk_32, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)("0 0 100 100"))).Put("width", ((V)("100%"))).Put("height", ((V)("100%"))).V);
Set(GetC(svg_4873, "style", ref _ic[2848]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")));
InvokeC(wrap_4872, "appendChild", ref _ic[2849], svg_4873);
if (Truthy(((!(Truthy(GetK(DEFS_34, key_4865))) ? V.True : V.False) is var _t4880 && !Truthy(_t4880) ? _t4880 : GetC(G("window"), "RiveGeneric", ref _ic[2850])))) {
Set(I_4871, "generic", (true ? V.True : V.False));
Set(I_4871, "key", key_4865);
Set(I_4871, "u", u_4869);
InvokeC(GetC(G("window"), "RiveGeneric", ref _ic[2851]), "build", ref _ic[2852], I_4871, svg_4873, key_4865, NewObj(17).Put("mk", mk_32).Put("ellS", ellS_22).Put("toD", toD_25).Put("parsePath", parsePath_21).Put("ellAx", ellAx_30).Put("smoothD", smoothD_26).Put("SM", SM_16).Put("clamp", clamp_13).Put("lerp", lerp_15).Put("r2", r2_14).Put("D2R", ((V)(D2R_11))).Put("TAU", ((V)(TAU_12))).Put("Fol", Fol_20).Put("earSec", earSec_31).Put("flat", flat_27).Put("hull", hull_28).Put("closedD", closedD_29).V);
} else {
V g_4881 = default;
V FUR_4882 = default;
V CF_4883 = default;
V pg_4884 = default;
V E_4885 = default;
V face_4886 = default;
V wg_4887 = default;
V t0_4888 = default;
V t1_4889 = default;
V t2_4890 = default;
V t3_4891 = default;
V cub_4892 = default;
Set(I_4871, "key", key_4865);
g_4881 = GetC(GetC(D_4868, "c", ref _ic[2853]), "g", ref _ic[2854]);
Set(Call(mk_32, V.Undef, ((V)("defs")), NewObj(0).V, svg_4873), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_4869).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetIdx(g_4881, 0D)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetIdx(g_4881, 1D)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetIdx(g_4881, 2D)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_4868, "c", ref _ic[2861]), "ge", ref _ic[2862])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_4869).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetIdx(GetC(GetC(D_4868, "c", ref _ic[2855]), "ge", ref _ic[2856]), 0D)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetIdx(GetC(GetC(D_4868, "c", ref _ic[2857]), "ge", ref _ic[2858]), 1D)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetIdx(GetC(GetC(D_4868, "c", ref _ic[2859]), "ge", ref _ic[2860]), 2D)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_4869).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_4869).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[2863], Fn((V _arrowThis4900, int _argc4893, V i_4899, V _a4896, V _a4897, V _a4898, V[] _rest4894) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_4899).V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_4899).V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _ic[2864], ((V)("")))).S("<clipPath id=\"ec0").V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
if (Truthy(((SEqS(key_4865, "mittens") ? V.True : V.False) is var _t4901 && !Truthy(_t4901) ? _t4901 : GetC(D_4868, "arms", ref _ic[2865])))) {
Set(I_4871, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetIdx(GetC(GetIdx(GetC(D_4868, "arms", ref _ic[2866]), 0D), "e", ref _ic[2867]), 0D)))) / 18D))));
}
if (Truthy((((((!SEqS(key_4865, "mittens") && !(Truthy(GetC(D_4868, "mittensFrame", ref _ic[2868])))) ? V.True : V.False) is var _t4902 && !Truthy(_t4902) ? _t4902 : GetC(D_4868, "mouth", ref _ic[2869])) is var _t4903 && !Truthy(_t4903) ? _t4903 : GetC(D_4868, "eyes", ref _ic[2870])) is var _t4904 && !Truthy(_t4904) ? _t4904 : GetC(D_4868, "arms", ref _ic[2871])))) {
double pawY_4905 = 0;
V pawX_4906 = default;
V MY_4907 = default;
V CY_4908 = default;
V pl_4909 = default;
double kx_4910 = 0;
double mxk_4911 = 0;
pawY_4905 = (ToNum(Add(GetIdx(GetC(GetIdx(GetC(D_4868, "arms", ref _ic[2872]), 0D), "e", ref _ic[2873]), 1D), GetIdx(GetC(GetIdx(GetC(D_4868, "arms", ref _ic[2874]), 1D), "e", ref _ic[2875]), 1D))) / 2D);
pawX_4906 = GetIdx(GetC(GetIdx(GetC(D_4868, "arms", ref _ic[2876]), 0D), "e", ref _ic[2877]), 0D);
MY_4907 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_4908 = InvokeC(Arr(GetC(D_4868, "top", ref _ic[2878]), GetIdx(GetIdx(GetC(D_4868, "eyes", ref _ic[2879]), 0D), 1D), GetIdx(GetC(D_4868, "mouth", ref _ic[2880]), 1D), ((V)(pawY_4905)), GetC(D_4868, "G", ref _ic[2881])), "map", ref _ic[2882], Fn((V _arrowThis4921, int _argc4912, V v_4918, V i_4919, V a2_4920, V _a4917, V[] _rest4913) => {
return (Truthy((i_4919 is var _t4922 && !Truthy(_t4922) ? _t4922 : (Le(v_4918, GetIdx(a2_4920, (ToNum(i_4919) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_4920, (ToNum(i_4919) - 1D)), ((V)(1D))) : v_4918);
}, 3, "", true));
pl_4909 = Fn((V _arrowThis4932, int _argc4923, V A_4929, V B_4930, V v_4931, V _a4928, V[] _rest4924) => {
{
double i_4933 = 0;
i_4933 = 1D;
while (true) {
if (!(Lt(((V)(i_4933)), GetC(A_4929, "length", ref _ic[2883])))) break;
if ((Le(v_4931, GetIdx(A_4929, i_4933)) || (i_4933 == (ToNum(GetC(A_4929, "length", ref _ic[2884])) - 1D)))) {
return Add(GetIdx(B_4930, (i_4933 - 1D)), ((V)((((ToNum(v_4931) - ToNum(GetIdx(A_4929, (i_4933 - 1D)))) * (ToNum(GetIdx(B_4930, i_4933)) - ToNum(GetIdx(B_4930, (i_4933 - 1D))))) / (ToNum(GetIdx(A_4929, i_4933)) - ToNum(GetIdx(A_4929, (i_4933 - 1D))))))));
}
i_4933++;
}
}
return default;
}, 3, "", true);
kx_4910 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_4906))) / 18D));
mxk_4911 = ((System.Math.Abs((50D - ToNum(GetIdx(GetC(D_4868, "mouth", ref _ic[2885]), 0D)))) < 1D) ? 1D : 1D);
Set(I_4871, "mapHand", FnTup((V _arrowThis4943, int _argc4935, V inX_4941, V hy_4942, V _a4939, V _a4940, V[] _rest4936) => {
return new Tup(((V)((ToNum(inX_4941) * kx_4910))), ((V)((ToNum(Call(pl_4909, V.Undef, MY_4907, CY_4908, Add(((V)(76D)), hy_4942))) - pawY_4905))));
}, 2, "", true));
Set(I_4871, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_4905 - ToNum(GetIdx(GetC(D_4868, "mouth", ref _ic[2886]), 1D))) / 18D))))));
Set(I_4871, "toM", FnTup((V _arrowThis4952, int _argc4944, V x_4950, V y_4951, V _a4948, V _a4949, V[] _rest4945) => {
return new Tup(((V)((50D + (((ToNum(x_4950) - ToNum(GetIdx(GetC(D_4868, "head", ref _ic[2887]), 0D))) / ToNum(GetIdx(GetC(D_4868, "head", ref _ic[2888]), 2D))) * 29D)))), Call(pl_4909, V.Undef, CY_4908, MY_4907, y_4951));
}, 2, "", true));
Set(I_4871, "fromM", FnTup((V _arrowThis4961, int _argc4953, V x_4959, V y_4960, V _a4957, V _a4958, V[] _rest4954) => {
return new Tup(Add(GetIdx(GetC(D_4868, "head", ref _ic[2889]), 0D), ((V)((((ToNum(x_4959) - 50D) / 29D) * ToNum(GetIdx(GetC(D_4868, "head", ref _ic[2890]), 2D)))))), Call(pl_4909, V.Undef, MY_4907, CY_4908, y_4960));
}, 2, "", true));
}
FUR_4882 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_4869).S(")").End()));
CF_4883 = Fn((V _arrowThis4969, int _argc4962, V f_4968, V _a4965, V _a4966, V _a4967, V[] _rest4963) => {
return (Truthy(f_4968) ? InvokeC(((V)(ToStrS(f_4968))), "replace", ref _ic[2891], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_4869).S(")").End()))) : FUR_4882);
}, 1, "", true);
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2892], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2893], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_4869).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_4868, "grads", ref _ic[2894]))) {
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2901], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2902], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_4868, "grads", ref _ic[2898])), "map", ref _ic[2899], Fn((V _arrowThis4977, int _argc4970, V id_4976, V _a4973, V _a4974, V _a4975, V[] _rest4971) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_4976).V(u_4869).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_4868, "grads", ref _ic[2895]), id_4976), "map", ref _ic[2896], Fn((V _arrowThis4989, int _argc4978, V _a4980, V _a4981, V _a4982, V _a4983, V[] _rest4979) => {
V o_4986 = default;
V c_4988 = default;
{ V _t4984 = ListOf(_a4980);
{ V _t4985 = GetIdx(_t4984, 0D);
o_4986 = _t4985; }
{ V _t4987 = GetIdx(_t4984, 1D);
c_4988 = _t4987; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_4986).S("\" stop-color=\"").V(c_4988).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[2897], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _ic[2900], ((V)(""))));
}
if (Truthy((GetC(D_4868, "mane", ref _ic[2903]) is var _t4990 && !Truthy(_t4990) ? _t4990 : GetC(GetC(D_4868, "mane", ref _ic[2904]), "hog", ref _ic[2905])))) {
V gs_4991 = default;
gs_4991 = ((GetC(D_4868, "grads", ref _ic[2906]) is var _t4993 && !Truthy(_t4993) ? _t4993 : GetK(GetC(D_4868, "grads", ref _ic[2907]), GetIdx((InvokeC(((V)(ToStrS(GetC(GetC(D_4868, "mane", ref _ic[2908]), "fill", ref _ic[2909])))), "match", ref _ic[2910], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t4992 && Truthy(_t4992) ? _t4992 : Arr()), 1D))) is var _t4994 && Truthy(_t4994) ? _t4994 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2913], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2914], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_4869).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_4991, "map", ref _ic[2911], Fn((V _arrowThis5006, int _argc4995, V _a4997, V _a4998, V _a4999, V _a5000, V[] _rest4996) => {
V o_5003 = default;
V c_5005 = default;
{ V _t5001 = ListOf(_a4997);
{ V _t5002 = GetIdx(_t5001, 0D);
o_5003 = _t5002; }
{ V _t5004 = GetIdx(_t5001, 1D);
c_5005 = _t5004; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5003).S("\" stop-color=\"").V(c_5005).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[2912], ((V)("")))).S("</radialGradient>").End())));
}
Set(I_4871, "shadow", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#6a1b9a"))).Put("opacity", ((V)(0.2))).V, svg_4873));
Set(I_4871, "root", Call(mk_32, V.Undef, ((V)("g")), NewObj(1).Put("filter", ((V)(JsStrBuf.Begin().S("url(#ft").V(u_4869).S(")").End()))).V, svg_4873));
Set(I_4871, "pg", NewObj(0).V);
Set(I_4871, "u", u_4869);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _ic[2917], Fn((V _arrowThis5014, int _argc5007, V k_5013, V _a5010, V _a5011, V _a5012, V[] _rest5008) => {
return SetK(GetC(I_4871, "pg", ref _ic[2916]), k_5013, Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_4871, "root", ref _ic[2915])));
}, 1, "", true));
pg_4884 = GetC(I_4871, "pg", ref _ic[2918]);
E_4885 = Set(I_4871, "E", NewObj(0).V);
if (Truthy((GetC(D_4868, "collar", ref _ic[2919]) is var _t5015 && !Truthy(_t5015) ? _t5015 : GetC(GetC(D_4868, "collar", ref _ic[2920]), "ring", ref _ic[2921])))) {
V g_5016 = default;
V Q0_5017 = default;
V gb_5018 = default;
g_5016 = GetC(pg_4884, "collar", ref _ic[2922]);
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2926], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2927], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5028, int _argc5021, V M_5027, V _a5024, V _a5025, V _a5026, V[] _rest5022) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_4869).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetIdx(M_5027, 0D)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetIdx(M_5027, 1D)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetIdx(M_5027, 2D)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_4868, "tag", ref _ic[2923]) is var _t5019 && !Truthy(_t5019) ? _t5019 : GetC(GetC(D_4868, "tag", ref _ic[2924]), "metal", ref _ic[2925])) is var _t5020 && Truthy(_t5020) ? _t5020 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_4869).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_4869).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
Set(E_4885, "cr", NewObj(12).Put("sh", Call(mk_32, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#6a3d14"))).Put("stroke-width", ((V)(1.7))).Put("opacity", ((V)(0.22))).Put("stroke-linecap", ((V)("round"))).Put("filter", ((V)(JsStrBuf.Begin().S("url(#csb").V(u_4869).S(")").End()))).V, g_5016)).Put("segs", Array_from(NewObj(1).Put("length", ((V)(48D))).V, Fn((V _arrowThis5035, int _argc5029, V _a5031, V _a5032, V _a5033, V _a5034, V[] _rest5030) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("stroke-width", ((V)(0.3))).Put("stroke-linejoin", ((V)("round"))).V, g_5016);
}, 0, "", true))).Put("hl", Call(mk_32, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(GetC(D_4868, "collar", ref _ic[2928]), "ring", ref _ic[2929]), "light", ref _ic[2930])).Put("stroke-width", ((V)(0.6))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, g_5016)).Put("lo", Call(mk_32, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(GetC(D_4868, "collar", ref _ic[2931]), "ring", ref _ic[2932]), "dark", ref _ic[2933])).Put("stroke-width", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.7))).V, g_5016)).Put("st", Call(mk_32, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", (GetC(GetC(GetC(D_4868, "collar", ref _ic[2934]), "ring", ref _ic[2935]), "stitch", ref _ic[2936]) is var _t5036 && Truthy(_t5036) ? _t5036 : ((V)("#ffd6df")))).Put("stroke-width", ((V)(0.32))).Put("stroke-dasharray", ((V)("0.9 0.75"))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V, g_5016)).Put("bk", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)(JsStrBuf.Begin().S("url(#bg").V(u_4869).S(")").End()))).Put("stroke", ((V)("#a8761a"))).Put("stroke-width", ((V)(0.35))).V, g_5016)).Put("bki", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(GetC(D_4868, "collar", ref _ic[2937]), "ring", ref _ic[2938]), "dark", ref _ic[2939])).V, g_5016)).Put("bkp", Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c9921c"))).Put("stroke-width", ((V)(0.6))).Put("stroke-linecap", ((V)("round"))).V, g_5016)).Put("rg", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", (((GetC(D_4868, "tag", ref _ic[2940]) is var _t5037 && !Truthy(_t5037) ? _t5037 : GetC(GetC(D_4868, "tag", ref _ic[2941]), "metal", ref _ic[2942])) is var _t5038 && !Truthy(_t5038) ? _t5038 : GetIdx(GetC(GetC(D_4868, "tag", ref _ic[2943]), "metal", ref _ic[2944]), 3D)) is var _t5039 && Truthy(_t5039) ? _t5039 : ((V)("#c9921c")))).Put("stroke-width", ((V)(0.55))).V, g_5016)).Put("tg", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(3).Put("fill", ((V)(JsStrBuf.Begin().S("url(#tg").V(u_4869).S(")").End()))).Put("stroke", (((GetC(D_4868, "tag", ref _ic[2945]) is var _t5040 && !Truthy(_t5040) ? _t5040 : GetC(GetC(D_4868, "tag", ref _ic[2946]), "metal", ref _ic[2947])) is var _t5041 && !Truthy(_t5041) ? _t5041 : GetIdx(GetC(GetC(D_4868, "tag", ref _ic[2948]), "metal", ref _ic[2949]), 3D)) is var _t5042 && Truthy(_t5042) ? _t5042 : ((V)("#b07d14")))).Put("stroke-width", ((V)(0.45))).V, g_5016)).Put("ti", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", (((GetC(D_4868, "tag", ref _ic[2950]) is var _t5043 && !Truthy(_t5043) ? _t5043 : GetC(GetC(D_4868, "tag", ref _ic[2951]), "metal", ref _ic[2952])) is var _t5044 && !Truthy(_t5044) ? _t5044 : GetIdx(GetC(GetC(D_4868, "tag", ref _ic[2953]), "metal", ref _ic[2954]), 2D)) is var _t5045 && Truthy(_t5045) ? _t5045 : ((V)("#e8b52c")))).Put("stroke-width", ((V)(0.35))).V, g_5016)).Put("gl", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.75))).V, g_5016)).V);
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2955], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2956], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_4869).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5017 = GetC(E_4885, "cr", ref _ic[2957]);
gb_5018 = Call(mk_32, V.Undef, ((V)("g")), NewObj(1).Put("mask", ((V)(JsStrBuf.Begin().S("url(#cm").V(u_4869).S(")").End()))).V, g_5016);
InvokeC(g_5016, "insertBefore", ref _ic[2959], gb_5018, GetC(g_5016, "firstChild", ref _ic[2958]));
InvokeC(InvokeC(Arr(GetC(Q0_5017, "sh", ref _ic[2968])), "concat", ref _ic[2969], GetC(Q0_5017, "segs", ref _ic[2961]), Arr(GetC(Q0_5017, "hl", ref _ic[2962]), GetC(Q0_5017, "lo", ref _ic[2963]), GetC(Q0_5017, "st", ref _ic[2964]), GetC(Q0_5017, "bk", ref _ic[2965]), GetC(Q0_5017, "bki", ref _ic[2966]), GetC(Q0_5017, "bkp", ref _ic[2967]))), "forEach", ref _ic[2970], Fn((V _arrowThis5053, int _argc5046, V e_5052, V _a5049, V _a5050, V _a5051, V[] _rest5047) => {
return InvokeC(gb_5018, "appendChild", ref _ic[2960], e_5052);
}, 1, "", true));
Set(Q0_5017, "mk", new ArrBuilder().Spread(InvokeC(svg_4873, "querySelectorAll", ref _ic[2971], ((V)(JsStrBuf.Begin().S("#cm").V(u_4869).S(" path").End())))).V);
} else {
if (Truthy(GetC(D_4868, "collar", ref _ic[2972]))) {
Set(E_4885, "collar", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(D_4868, "collar", ref _ic[2973]), "fill", ref _ic[2974])).V, GetC(pg_4884, "collar", ref _ic[2975])));
Set(E_4885, "tag", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", GetC(GetC(D_4868, "tag", ref _ic[2976]), "fill", ref _ic[2977])).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(0.8))).V, GetC(pg_4884, "collar", ref _ic[2978])));
}
}
if (Truthy(GetC(D_4868, "tail3", ref _ic[2979]))) {
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2986], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2987], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_4869).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_4868, "c", ref _ic[2980]), "tailB", ref _ic[2981]) is var _t5054 && Truthy(_t5054) ? _t5054 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_4868, "c", ref _ic[2982]), "tailB", ref _ic[2983]) is var _t5055 && Truthy(_t5055) ? _t5055 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_4868, "c", ref _ic[2984]), "tailB", ref _ic[2985]) is var _t5056 && Truthy(_t5056) ? _t5056 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
Set(E_4885, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _ic[2991], Fn((V _arrowThis5063, int _argc5057, V _a5059, V _a5060, V _a5061, V _a5062, V[] _rest5058) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[2988]), "tail", ref _ic[2989])).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, GetC(pg_4884, "tail", ref _ic[2990]));
}, 0, "", true)));
if (Truthy(GetC(D_4868, "tailTaper", ref _ic[2992]))) {
Set(E_4885, "tailF", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(D_4868, "c", ref _ic[2993]), "tail", ref _ic[2994])).V, GetC(pg_4884, "tail", ref _ic[2995])));
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[2996], ((V)("defs"))), "insertAdjacentHTML", ref _ic[2997], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_4869).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
Set(E_4885, "tailS", Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", (GetC(D_4868, "tailShade", ref _ic[2998]) is var _t5064 && Truthy(_t5064) ? _t5064 : ((V)("#c9873f")))).Put("opacity", ((V)(0.38))).Put("filter", ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_4869).S(")").End()))).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_4869).S(")").End()))).V, GetC(pg_4884, "tail", ref _ic[2999])));
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[3000], ((V)("defs"))), "insertAdjacentHTML", ref _ic[3001], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_4869).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
Set(E_4885, "tailSC", InvokeC(svg_4873, "querySelector", ref _ic[3002], ((V)(JsStrBuf.Begin().S("#tsc").V(u_4869).S(" path").End()))));
}
}
Set(E_4885, "tail", Call(mk_32, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3003]), "tail", ref _ic[3004])).Put("stroke-width", ((V)(7D))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, GetC(pg_4884, "tail", ref _ic[3005])));
Set(E_4885, "tailH", Call(mk_32, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", (GetC(GetC(D_4868, "c", ref _ic[3006]), "tailHL", ref _ic[3007]) is var _t5065 && Truthy(_t5065) ? _t5065 : ((V)("#ffd2a3")))).Put("stroke-width", ((V)(2D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.55))).V, GetC(pg_4884, "tail", ref _ic[3008])));
if (Truthy(GetC(D_4868, "tail3", ref _ic[3009]))) {
Set(E_4885, "tailB", Call(mk_32, V.Undef, ((V)("ellipse")), NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#tb").V(u_4869).S(")").End()))).V, GetC(pg_4884, "tail", ref _ic[3010])));
}
Set(E_4885, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3024], Fn((V _arrowThis5073, int _argc5066, V i_5072, V _a5069, V _a5070, V _a5071, V[] _rest5067) => {
V p_5074 = default;
V lg_5075 = default;
p_5074 = GetK(pg_4884, ((V)((Truthy(i_5072) ? "footR" : "footL"))));
lg_5075 = (Truthy((GetC(D_4868, "web", ref _ic[3016]) is var _t5077 && !Truthy(_t5077) ? _t5077 : GetC(GetC(D_4868, "web", ref _ic[3017]), "leg", ref _ic[3018]))) ? Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", Call(CF_4883, V.Undef, (GetC(GetC(GetC(D_4868, "web", ref _ic[3011]), "leg", ref _ic[3012]), "fill", ref _ic[3013]) is var _t5076 && Truthy(_t5076) ? _t5076 : GetC(GetC(D_4868, "c", ref _ic[3014]), "foot", ref _ic[3015])))).Put("stroke-linecap", ((V)("round"))).V, p_5074) : V.Null);
return NewObj(4).Put("leg", lg_5075).Put("f", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, GetC(GetC(D_4868, "c", ref _ic[3019]), "foot", ref _ic[3020]))).V, p_5074)).Put("p", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", GetC(GetC(D_4868, "c", ref _ic[3021]), "pad", ref _ic[3022])).Put("opacity", ((V)(0.9))).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5072).V(u_4869).S(")").End()))).V, p_5074)).Put("clip", InvokeC(svg_4873, "querySelector", ref _ic[3023], ((V)(JsStrBuf.Begin().S("#fk").V(i_5072).V(u_4869).S(" path").End())))).V;
return default;
}, 1, "", true)));
if (Truthy(GetC(D_4868, "mane", ref _ic[3025]))) {
V ma_5078 = default;
ma_5078 = NewObj(4).Put("fill", Call(CF_4883, V.Undef, GetC(GetC(D_4868, "mane", ref _ic[3026]), "fill", ref _ic[3027]))).Put("stroke", (Truthy(GetC(GetC(D_4868, "mane", ref _ic[3030]), "stroke", ref _ic[3031])) ? Call(CF_4883, V.Undef, GetC(GetC(D_4868, "mane", ref _ic[3028]), "stroke", ref _ic[3029])) : ((V)("none")))).Put("stroke-width", (GetC(GetC(D_4868, "mane", ref _ic[3032]), "sw", ref _ic[3033]) is var _t5079 && Truthy(_t5079) ? _t5079 : ((V)(0D)))).Put("stroke-linejoin", ((V)("round"))).V;
Set(E_4885, "mane", Call(mk_32, V.Undef, ((V)("path")), ma_5078, GetC(pg_4884, "mane", ref _ic[3034])));
if (Truthy(GetC(GetC(D_4868, "mane", ref _ic[3035]), "spiky", ref _ic[3036]))) {
Set(E_4885, "maneF", Call(mk_32, V.Undef, ((V)("path")), ma_5078, GetC(pg_4884, "maneF", ref _ic[3037])));
}
}
Set(E_4885, "body", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, GetC(GetC(D_4868, "c", ref _ic[3038]), "body", ref _ic[3039]))).V, GetC(pg_4884, "body", ref _ic[3040])));
if (Truthy(GetC(D_4868, "hideBody", ref _ic[3041]))) {
Set(GetC(GetC(E_4885, "body", ref _ic[3042]), "style", ref _ic[3043]), "display", ((V)("none")));
}
if (Truthy((GetC(D_4868, "belly", ref _ic[3044]) is var _t5080 && Truthy(_t5080) ? _t5080 : GetC(D_4868, "bellyD", ref _ic[3045])))) {
Set(E_4885, "belly", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (Truthy(GetC(D_4868, "bellyD", ref _ic[3049])) ? GetC(GetC(D_4868, "bellyD", ref _ic[3046]), "fill", ref _ic[3047]) : GetIdx(GetC(D_4868, "belly", ref _ic[3048]), 4D)))).V, GetC(pg_4884, "body", ref _ic[3050])));
}
Set(E_4885, "bodyG", Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#93b84a"))).Put("opacity", ((V)(0D))).V, GetC(pg_4884, "body", ref _ic[3051])));
if (Truthy(GetC(D_4868, "neck3", ref _ic[3052]))) {
Set(E_4885, "neck3", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (GetC(GetC(D_4868, "neck3", ref _ic[3053]), "fill", ref _ic[3054]) is var _t5081 && Truthy(_t5081) ? _t5081 : GetC(GetC(D_4868, "c", ref _ic[3055]), "body", ref _ic[3056])))).V, GetC(pg_4884, "body", ref _ic[3057])));
InvokeC(GetC(pg_4884, "body", ref _ic[3060]), "insertBefore", ref _ic[3061], GetC(E_4885, "neck3", ref _ic[3058]), GetC(E_4885, "body", ref _ic[3059]));
}
if (Truthy(GetC(D_4868, "lumps", ref _ic[3062]))) {
Set(E_4885, "lumps", InvokeC(GetC(D_4868, "lumps", ref _ic[3067]), "map", ref _ic[3068], Fn((V _arrowThis5089, int _argc5082, V L_5088, V _a5085, V _a5086, V _a5087, V[] _rest5083) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (GetC(L_5088, "fill", ref _ic[3063]) is var _t5090 && Truthy(_t5090) ? _t5090 : GetC(GetC(D_4868, "c", ref _ic[3064]), "body", ref _ic[3065])))).V, GetC(pg_4884, "body", ref _ic[3066]));
}, 1, "", true)));
}
if (Truthy((GetC(D_4868, "spots3", ref _ic[3069]) is var _t5091 && !Truthy(_t5091) ? _t5091 : GetC(D_4868, "body3", ref _ic[3070])))) {
Set(E_4885, "spots3", Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", Call(CF_4883, V.Undef, (GetC(GetC(D_4868, "spots3", ref _ic[3071]), "fill", ref _ic[3072]) is var _t5092 && Truthy(_t5092) ? _t5092 : ((V)("#5a3a1e"))))).Put("opacity", (!GetC(GetC(D_4868, "spots3", ref _ic[3075]), "op", ref _ic[3076]).IsNullish ? GetC(GetC(D_4868, "spots3", ref _ic[3073]), "op", ref _ic[3074]) : ((V)(1D)))).V, GetC(pg_4884, "body", ref _ic[3077])));
}
Set(E_4885, "ears", InvokeC(GetC(D_4868, "ears", ref _ic[3088]), "map", ref _ic[3089], Fn((V _arrowThis5101, int _argc5093, V ed_5099, V i_5100, V _a5097, V _a5098, V[] _rest5094) => {
V p_5102 = default;
p_5102 = GetK(pg_4884, ((V)((GtN(GetC(ed_5099, "side", ref _ic[3078]), 0D) ? "earR" : "earL"))));
return NewObj(3).Put("o", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", (Truthy(GetC(ed_5099, "fill", ref _ic[3082])) ? Call(CF_4883, V.Undef, GetC(ed_5099, "fill", ref _ic[3079])) : (Truthy(GetC(GetC(D_4868, "c", ref _ic[3080]), "ge", ref _ic[3081])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_4869).S(")").End())) : FUR_4882))).V, p_5102)).Put("n", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", Call(CF_4883, V.Undef, (GetC(ed_5099, "innerFill", ref _ic[3083]) is var _t5103 && Truthy(_t5103) ? _t5103 : GetC(GetC(D_4868, "c", ref _ic[3084]), "inner", ref _ic[3085])))).Put("opacity", (GetC(ed_5099, "innerOp", ref _ic[3086]) is var _t5104 && Truthy(_t5104) ? _t5104 : ((V)(0.8)))).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5100).V(u_4869).S(")").End()))).V, p_5102)).Put("clip", InvokeC(svg_4873, "querySelector", ref _ic[3087], ((V)(JsStrBuf.Begin().S("#ek").V(i_5100).V(u_4869).S(" path").End())))).V;
return default;
}, 2, "", true)));
InvokeC(GetC(D_4868, "ears", ref _ic[3095]), "forEach", ref _ic[3096], Fn((V _arrowThis5113, int _argc5105, V ed_5111, V i_5112, V _a5109, V _a5110, V[] _rest5106) => {
V m_5114 = default;
if (!(Truthy(GetC(ed_5111, "lobe", ref _ic[3090])))) {
return default;
}
m_5114 = Call(mk_32, V.Undef, ((V)("mask")), NewObj(6).Put("id", ((V)(JsStrBuf.Begin().S("em").V(i_5112).V(u_4869).End()))).Put("maskUnits", ((V)("userSpaceOnUse"))).Put("x", ((V)((-50D)))).Put("y", ((V)((-50D)))).Put("width", ((V)(200D))).Put("height", ((V)(200D))).V, InvokeC(svg_4873, "querySelector", ref _ic[3091], ((V)("defs"))));
Call(mk_32, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-50D)))).Put("y", ((V)((-50D)))).Put("width", ((V)(200D))).Put("height", ((V)(200D))).Put("fill", ((V)("#fff"))).V, m_5114);
Set(GetK(GetC(E_4885, "ears", ref _ic[3092]), i_5112), "mk", Arr(Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#000"))).V, m_5114), Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#000"))).V, m_5114)));
InvokeC(GetK(pg_4884, ((V)((GtN(GetC(ed_5111, "side", ref _ic[3093]), 0D) ? "earR" : "earL")))), "setAttribute", ref _ic[3094], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5112).V(u_4869).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_4868, "tufts", ref _ic[3097]))) {
Set(E_4885, "tuftB", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_4884, "head", ref _ic[3098])));
}
Set(E_4885, "skull", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, GetC(GetC(D_4868, "c", ref _ic[3099]), "head", ref _ic[3100]))).V, GetC(pg_4884, "head", ref _ic[3101])));
Set(E_4885, "hx", InvokeC((GetC(D_4868, "headExtra", ref _ic[3105]) is var _t5124 && Truthy(_t5124) ? _t5124 : Arr()), "map", ref _ic[3106], Fn((V _arrowThis5122, int _argc5115, V h_5121, V _a5118, V _a5119, V _a5120, V[] _rest5116) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", Call(CF_4883, V.Undef, GetC(h_5121, "fill", ref _ic[3102]))).Put("opacity", (GetC(h_5121, "op", ref _ic[3103]) is var _t5123 && Truthy(_t5123) ? _t5123 : ((V)(1D)))).V, GetC(pg_4884, "head", ref _ic[3104]));
}, 1, "", true)));
if (Truthy(GetC(D_4868, "crest", ref _ic[3107]))) {
Set(E_4885, "crest", InvokeC(GetC(D_4868, "crest", ref _ic[3112]), "map", ref _ic[3113], Fn((V _arrowThis5132, int _argc5125, V c_5131, V _a5128, V _a5129, V _a5130, V[] _rest5126) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (GetC(c_5131, "fill", ref _ic[3108]) is var _t5133 && Truthy(_t5133) ? _t5133 : GetC(GetC(D_4868, "c", ref _ic[3109]), "inner", ref _ic[3110])))).V, GetC(pg_4884, "earL", ref _ic[3111]));
}, 1, "", true)));
}
if (Truthy(GetC(D_4868, "tufts", ref _ic[3114]))) {
Set(E_4885, "tuftF", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_4884, "head", ref _ic[3115])));
Set(E_4885, "tuftG", InvokeC(GetC(D_4868, "tufts", ref _ic[3117]), "map", ref _ic[3118], Fn((V _arrowThis5140, int _argc5134, V _a5136, V _a5137, V _a5138, V _a5139, V[] _rest5135) => {
return Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_4885, "tuftF", ref _ic[3116]));
}, 0, "", true)));
Set(E_4885, "tufts", InvokeC(GetC(D_4868, "tufts", ref _ic[3121]), "map", ref _ic[3122], Fn((V _arrowThis5149, int _argc5141, V t_5147, V i_5148, V _a5145, V _a5146, V[] _rest5142) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (GetC(t_5147, "fill", ref _ic[3119]) is var _t5150 && Truthy(_t5150) ? _t5150 : ((V)("url(#wcr)"))))).V, GetK(GetC(E_4885, "tuftG", ref _ic[3120]), i_5148));
}, 2, "", true)));
Set(E_4885, "tuftsB", InvokeC(GetC(D_4868, "tufts", ref _ic[3125]), "map", ref _ic[3126], Fn((V _arrowThis5158, int _argc5151, V t_5157, V _a5154, V _a5155, V _a5156, V[] _rest5152) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, (GetC(t_5157, "fill", ref _ic[3123]) is var _t5159 && Truthy(_t5159) ? _t5159 : ((V)("url(#wcr)"))))).V, GetC(E_4885, "tuftB", ref _ic[3124]));
}, 1, "", true)));
Set(E_4885, "tuftsW", InvokeC(GetC(D_4868, "tufts", ref _ic[3130]), "map", ref _ic[3131], Fn((V _arrowThis5168, int _argc5160, V t_5166, V i_5167, V _a5164, V _a5165, V[] _rest5161) => {
return (Truthy(GetC(t_5166, "white", ref _ic[3129])) ? Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", (GetIdx(GetC(t_5166, "white", ref _ic[3127]), 3D) is var _t5169 && Truthy(_t5169) ? _t5169 : ((V)("#fffef4")))).V, GetK(GetC(E_4885, "tuftG", ref _ic[3128]), i_5167)) : V.Null);
}, 2, "", true)));
InvokeC(InvokeC(svg_4873, "querySelector", ref _ic[3135], ((V)("defs"))), "insertAdjacentHTML", ref _ic[3136], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_4868, "tufts", ref _ic[3132]), "map", ref _ic[3133], Fn((V _arrowThis5178, int _argc5170, V t_5176, V i_5177, V _a5174, V _a5175, V[] _rest5171) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5177).V(u_4869).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5177).V(u_4869).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5177).V(u_4869).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _ic[3134], ((V)(""))));
InvokeC(GetC(E_4885, "tufts", ref _ic[3141]), "forEach", ref _ic[3142], Fn((V _arrowThis5187, int _argc5179, V el_5185, V i_5186, V _a5183, V _a5184, V[] _rest5180) => {
V gq_5188 = default;
InvokeC(GetK(GetC(E_4885, "tuftG", ref _ic[3137]), i_5186), "setAttribute", ref _ic[3138], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5186).V(u_4869).S(")").End())));
gq_5188 = InvokeC(svg_4873, "querySelector", ref _ic[3139], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5186).V(u_4869).End())));
Set(el_5185, "_g", gq_5188);
Set(el_5185, "_s", InvokeC(gq_5188, "querySelectorAll", ref _ic[3140], ((V)("stop"))));
return default;
}, 2, "", true));
}
face_4886 = Call(mk_32, V.Undef, ((V)("g")), NewObj(1).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#fc").V(u_4869).S(")").End()))).V, GetC(pg_4884, "head", ref _ic[3143]));
Set(E_4885, "muzzle", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(D_4868, "c", ref _ic[3144]), "muzzle", ref _ic[3145])).V, face_4886));
InvokeC((GetC(E_4885, "hx", ref _ic[3148]) is var _t5197 && Truthy(_t5197) ? _t5197 : Arr()), "forEach", ref _ic[3149], Fn((V _arrowThis5196, int _argc5189, V el_5195, V _a5192, V _a5193, V _a5194, V[] _rest5190) => {
return InvokeC(face_4886, "insertBefore", ref _ic[3147], el_5195, GetC(E_4885, "muzzle", ref _ic[3146]));
}, 1, "", true));
Set(E_4885, "tintR", Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#ff4040"))).Put("opacity", ((V)(0D))).V, face_4886));
Set(E_4885, "tintG", Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#93b84a"))).Put("opacity", ((V)(0D))).V, face_4886));
Set(E_4885, "stripes", Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3150]), "stripe", ref _ic[3151])).Put("stroke-width", ((V)(2D))).Put("stroke-linecap", ((V)("round"))).V, face_4886));
Set(E_4885, "back", Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3152]), "stripe", ref _ic[3153])).Put("stroke-width", (GetC(D_4868, "backW", ref _ic[3154]) is var _t5198 && Truthy(_t5198) ? _t5198 : ((V)(2.2)))).Put("stroke-linecap", ((V)("round"))).V, face_4886));
Set(E_4885, "fx", InvokeC((GetC(D_4868, "faceExtra", ref _ic[3162]) is var _t5211 && Truthy(_t5211) ? _t5211 : Arr()), "map", ref _ic[3163], Fn((V _arrowThis5206, int _argc5199, V fe_5205, V _a5202, V _a5203, V _a5204, V[] _rest5200) => {
return Call(mk_32, V.Undef, ((V)("path")), (Truthy((GetC(fe_5205, "stroke", ref _ic[3160]) is var _t5210 && !Truthy(_t5210) ? _t5210 : (!(Truthy(GetC(fe_5205, "fill", ref _ic[3161]))) ? V.True : V.False))) ? NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(fe_5205, "stroke", ref _ic[3155])).Put("stroke-width", (GetC(fe_5205, "sw", ref _ic[3156]) is var _t5207 && Truthy(_t5207) ? _t5207 : ((V)(1D)))).Put("stroke-linecap", ((V)("round"))).V : NewObj(3).Put("fill", Call(CF_4883, V.Undef, GetC(fe_5205, "fill", ref _ic[3157]))).Put("stroke", (GetC(fe_5205, "stroke", ref _ic[3158]) is var _t5208 && Truthy(_t5208) ? _t5208 : ((V)("none")))).Put("stroke-width", (GetC(fe_5205, "sw", ref _ic[3159]) is var _t5209 && Truthy(_t5209) ? _t5209 : ((V)(0D)))).V), face_4886);
}, 1, "", true)));
Set(E_4885, "nose", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(D_4868, "c", ref _ic[3164]), "nose", ref _ic[3165])).V, face_4886));
if (Truthy(GetC(D_4868, "noseHL", ref _ic[3166]))) {
Set(E_4885, "noseHL", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#ffffff"))).V, face_4886));
}
Set(E_4885, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3169], Fn((V _arrowThis5218, int _argc5212, V _a5214, V _a5215, V _a5216, V _a5217, V[] _rest5213) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(GetC(D_4868, "c", ref _ic[3167]), "cheek", ref _ic[3168])).V, face_4886);
}, 0, "", true)));
Set(E_4885, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3171], Fn((V _arrowThis5226, int _argc5219, V i_5225, V _a5222, V _a5223, V _a5224, V[] _rest5220) => {
V gg_5227 = default;
V e_5228 = default;
V hg_5229 = default;
gg_5227 = Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, face_4886);
e_5228 = Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)(JsStrBuf.Begin().S("url(#ey").V(u_4869).S(")").End()))).Put("stroke", ((V)("#2a1a30"))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, gg_5227);
hg_5229 = Call(mk_32, V.Undef, ((V)("g")), NewObj(1).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5225).V(u_4869).S(")").End()))).V, gg_5227);
return NewObj(6).Put("g", gg_5227).Put("e", e_5228).Put("tp", Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#a8dcff"))).Put("opacity", ((V)(0D))).V, hg_5229)).Put("h1", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#fff"))).V, hg_5229)).Put("h2", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#fff"))).V, hg_5229)).Put("clip", InvokeC(svg_4873, "querySelector", ref _ic[3170], ((V)(JsStrBuf.Begin().S("#ec").V(i_5225).V(u_4869).S(" path").End())))).V;
return default;
}, 1, "", true)));
if (Truthy((GetC(D_4868, "eyeDome", ref _ic[3172]) is var _t5230 && !Truthy(_t5230) ? _t5230 : GetC(E_4885, "tuftG", ref _ic[3173])))) {
InvokeC(GetC(E_4885, "eyes", ref _ic[3178]), "forEach", ref _ic[3179], Fn((V _arrowThis5239, int _argc5231, V o_5237, V i_5238, V _a5235, V _a5236, V[] _rest5232) => {
if (Truthy(GetK(GetC(E_4885, "tuftG", ref _ic[3174]), i_5238))) {
InvokeC(GetK(GetC(E_4885, "tuftG", ref _ic[3176]), i_5238), "appendChild", ref _ic[3177], GetC(o_5237, "g", ref _ic[3175]));
}
return default;
}, 2, "", true));
}
Set(E_4885, "mopen", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#7a2a40"))).V, face_4886));
Set(E_4885, "tongue", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#ff8fa3"))).V, face_4886));
Set(E_4885, "mouth", Call(mk_32, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3180]), "mouth", ref _ic[3181])).Put("stroke-width", ((V)(1.2))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, face_4886));
Set(E_4885, "tout", Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("#ff7f9a"))).Put("stroke", ((V)("#e0607e"))).Put("stroke-width", ((V)(0.3))).Put("opacity", ((V)(0D))).V, face_4886));
wg_4887 = Call(mk_32, V.Undef, ((V)("g")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3182]), "whisker", ref _ic[3183])).Put("stroke-width", ((V)(0.9))).Put("stroke-linecap", ((V)("round"))).V, GetC(pg_4884, "head", ref _ic[3184]));
Set(E_4885, "wh", InvokeC(GetC(D_4868, "whiskers", ref _ic[3185]), "map", ref _ic[3186], Fn((V _arrowThis5246, int _argc5240, V _a5242, V _a5243, V _a5244, V _a5245, V[] _rest5241) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(0).V, wg_4887);
}, 0, "", true)));
if (Truthy(GetC(D_4868, "snout", ref _ic[3187]))) {
if (Truthy(GetC(GetC(D_4868, "snout", ref _ic[3188]), "jaw", ref _ic[3189]))) {
Set(E_4885, "snoutJ", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", Call(CF_4883, V.Undef, ((GetC(GetC(GetC(D_4868, "snout", ref _ic[3190]), "jaw", ref _ic[3191]), "fill", ref _ic[3192]) is var _t5247 && Truthy(_t5247) ? _t5247 : GetC(GetC(D_4868, "snout", ref _ic[3193]), "fill", ref _ic[3194])) is var _t5248 && Truthy(_t5248) ? _t5248 : GetC(GetC(D_4868, "c", ref _ic[3195]), "muzzle", ref _ic[3196])))).Put("stroke", (GetC(GetC(D_4868, "snout", ref _ic[3197]), "stroke", ref _ic[3198]) is var _t5249 && Truthy(_t5249) ? _t5249 : ((V)("none")))).Put("stroke-width", (GetC(GetC(D_4868, "snout", ref _ic[3199]), "sw", ref _ic[3200]) is var _t5250 && Truthy(_t5250) ? _t5250 : ((V)(0D)))).V, GetC(pg_4884, "head", ref _ic[3201])));
}
Set(E_4885, "snout", Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", Call(CF_4883, V.Undef, (GetC(GetC(D_4868, "snout", ref _ic[3202]), "fill", ref _ic[3203]) is var _t5251 && Truthy(_t5251) ? _t5251 : GetC(GetC(D_4868, "c", ref _ic[3204]), "muzzle", ref _ic[3205])))).Put("stroke", (GetC(GetC(D_4868, "snout", ref _ic[3206]), "stroke", ref _ic[3207]) is var _t5252 && Truthy(_t5252) ? _t5252 : ((V)("none")))).Put("stroke-width", (GetC(GetC(D_4868, "snout", ref _ic[3208]), "sw", ref _ic[3209]) is var _t5253 && Truthy(_t5253) ? _t5253 : ((V)(0D)))).V, GetC(pg_4884, "head", ref _ic[3210])));
Set(E_4885, "snoutN", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, ((GetC(GetC(D_4868, "snout", ref _ic[3211]), "nose", ref _ic[3212]) is var _t5254 && !Truthy(_t5254) ? _t5254 : GetC(GetC(GetC(D_4868, "snout", ref _ic[3213]), "nose", ref _ic[3214]), "fill", ref _ic[3215])) is var _t5255 && Truthy(_t5255) ? _t5255 : ((V)("#3a2340"))))).V, GetC(pg_4884, "head", ref _ic[3216])));
Set(E_4885, "snoutH", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)("#ffffff"))).V, GetC(pg_4884, "head", ref _ic[3217])));
}
Set(E_4885, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3220], Fn((V _arrowThis5263, int _argc5256, V i_5262, V _a5259, V _a5260, V _a5261, V[] _rest5257) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(GetC(D_4868, "c", ref _ic[3218]), "arm", ref _ic[3219])).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0D))).V, GetK(pg_4884, ((V)((Truthy(i_5262) ? "armR" : "armL")))));
}, 1, "", true)));
Set(E_4885, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3223], Fn((V _arrowThis5271, int _argc5264, V i_5270, V _a5267, V _a5268, V _a5269, V[] _rest5265) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", Call(CF_4883, V.Undef, GetC(GetC(D_4868, "c", ref _ic[3221]), "armFill", ref _ic[3222]))).V, GetK(pg_4884, ((V)((Truthy(i_5270) ? "armR" : "armL")))));
}, 1, "", true)));
if (Truthy((GetC(D_4868, "wing", ref _ic[3224]) is var _t5272 && !Truthy(_t5272) ? _t5272 : GetC(GetC(D_4868, "wing", ref _ic[3225]), "f", ref _ic[3226])))) {
Set(E_4885, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[3231], Fn((V _arrowThis5280, int _argc5273, V i_5279, V _a5276, V _a5277, V _a5278, V[] _rest5274) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", (GetC(GetC(D_4868, "wing", ref _ic[3227]), "fc", ref _ic[3228]) is var _t5281 && Truthy(_t5281) ? _t5281 : ((V)("#e8b43a")))).Put("stroke-width", (GetC(GetC(D_4868, "wing", ref _ic[3229]), "sw", ref _ic[3230]) is var _t5282 && Truthy(_t5282) ? _t5282 : ((V)(0.5)))).Put("stroke-linecap", ((V)("round"))).V, GetK(pg_4884, ((V)((Truthy(i_5279) ? "armR" : "armL")))));
}, 1, "", true)));
}
Set(E_4885, "crown", InvokeC((GetC(D_4868, "crown", ref _ic[3236]) is var _t5293 && Truthy(_t5293) ? _t5293 : Arr()), "map", ref _ic[3237], Fn((V _arrowThis5290, int _argc5283, V h_5289, V _a5286, V _a5287, V _a5288, V[] _rest5284) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(3).Put("fill", Call(CF_4883, V.Undef, GetC(h_5289, "fill", ref _ic[3232]))).Put("stroke", (GetC(h_5289, "stroke", ref _ic[3233]) is var _t5291 && Truthy(_t5291) ? _t5291 : ((V)("none")))).Put("stroke-width", (GetC(h_5289, "sw", ref _ic[3234]) is var _t5292 && Truthy(_t5292) ? _t5292 : ((V)(0D)))).V, GetC(pg_4884, "head", ref _ic[3235]));
}, 1, "", true)));
Set(E_4885, "pup", InvokeC((GetC(D_4868, "pup", ref _ic[3245]) is var _t5305 && Truthy(_t5305) ? _t5305 : Arr()), "map", ref _ic[3246], Fn((V _arrowThis5301, int _argc5294, V h_5300, V _a5297, V _a5298, V _a5299, V[] _rest5295) => {
return Call(mk_32, V.Undef, ((V)("path")), (Truthy((GetC(h_5300, "stroke", ref _ic[3242]) is var _t5304 && !Truthy(_t5304) ? _t5304 : (!(Truthy(GetC(h_5300, "fill", ref _ic[3243]))) ? V.True : V.False))) ? NewObj(4).Put("fill", ((V)("none"))).Put("stroke", GetC(h_5300, "stroke", ref _ic[3238])).Put("stroke-width", (GetC(h_5300, "sw", ref _ic[3239]) is var _t5302 && Truthy(_t5302) ? _t5302 : ((V)(1D)))).Put("stroke-linecap", ((V)("round"))).V : NewObj(2).Put("fill", Call(CF_4883, V.Undef, GetC(h_5300, "fill", ref _ic[3240]))).Put("opacity", (GetC(h_5300, "op", ref _ic[3241]) is var _t5303 && Truthy(_t5303) ? _t5303 : ((V)(1D)))).V), GetC(pg_4884, "pup", ref _ic[3244]));
}, 1, "", true)));
if (!(Truthy(GetC(D_4868, "tail", ref _ic[3247])))) {
Set(GetC(GetC(pg_4884, "tail", ref _ic[3248]), "style", ref _ic[3249]), "display", ((V)("none")));
}
if (SEq(GetC(D_4868, "muzzle", ref _ic[3250]), V.Null)) {
Set(GetC(GetC(E_4885, "muzzle", ref _ic[3251]), "style", ref _ic[3252]), "display", ((V)("none")));
}
if (SEq(GetC(D_4868, "nose", ref _ic[3253]), V.Null)) {
Set(GetC(GetC(E_4885, "nose", ref _ic[3254]), "style", ref _ic[3255]), "display", ((V)("none")));
}
Set(E_4885, "clip", InvokeC(svg_4873, "querySelector", ref _ic[3256], ((V)(JsStrBuf.Begin().S("#fc").V(u_4869).S(" path").End()))));
Set(I_4871, "fxG", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, svg_4873));
{ V _t5306 = (GetC(D_4868, "tail", ref _ic[3257]) is var _t5307 && Truthy(_t5307) ? _t5307 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5308 = ListOf(_t5306);
{ V _t5309 = GetIdx(_t5308, 0D);
t0_4888 = _t5309; }
{ V _t5310 = GetIdx(_t5308, 1D);
t1_4889 = _t5310; }
{ V _t5311 = GetIdx(_t5308, 2D);
t2_4890 = _t5311; }
{ V _t5312 = GetIdx(_t5308, 3D);
t3_4891 = _t5312; }
} }
cub_4892 = Fn((V _arrowThis5324, int _argc5313, V a_5319, V b_5320, V c_5321, V d_5322, V[] _rest5314) => {
double m_5325 = 0;
V t_5323 = default;
t_5323 = (_argc5313 > 4 ? _rest5314[0] : V.Undef);
m_5325 = (1D - ToNum(t_5323));
return ((V)(((((((m_5325 * m_5325) * m_5325) * ToNum(a_5319)) + ((((3D * m_5325) * m_5325) * ToNum(t_5323)) * ToNum(b_5320))) + ((((3D * m_5325) * ToNum(t_5323)) * ToNum(t_5323)) * ToNum(c_5321))) + (((ToNum(t_5323) * ToNum(t_5323)) * ToNum(t_5323)) * ToNum(d_5322)))));
return default;
}, 5, "", true);
Set(I_4871, "furH", (Truthy(GetC(D_4868, "headD", ref _ic[3260])) ? Call(furRing_23, V.Undef, GetC(D_4868, "headD", ref _ic[3258]), GetC(D_4868, "head", ref _ic[3259])) : V.Null));
Set(I_4871, "furB", (Truthy((GetC(D_4868, "bodyD", ref _ic[3263]) is var _t5326 && !Truthy(_t5326) ? _t5326 : (!(Truthy(GetC(D_4868, "body3", ref _ic[3264]))) ? V.True : V.False))) ? Call(furRing_23, V.Undef, GetC(D_4868, "bodyD", ref _ic[3261]), GetC(D_4868, "body", ref _ic[3262])) : V.Null));
Set(I_4871, "RG", NewObj(28).Put("body", (Truthy(GetC(D_4868, "bodyD", ref _ic[3270])) ? Call(parsePath_21, V.Undef, GetC(D_4868, "bodyD", ref _ic[3265])) : Call(ellS_22, V.Undef, GetIdx(GetC(D_4868, "body", ref _ic[3266]), 0D), GetIdx(GetC(D_4868, "body", ref _ic[3267]), 1D), GetIdx(GetC(D_4868, "body", ref _ic[3268]), 2D), GetIdx(GetC(D_4868, "body", ref _ic[3269]), 3D), ((V)(0D)), ((V)(16D))))).Put("skull", (Truthy(GetC(D_4868, "headD", ref _ic[3277])) ? Call(parsePath_21, V.Undef, GetC(D_4868, "headD", ref _ic[3271])) : Call(ellS_22, V.Undef, GetIdx(GetC(D_4868, "head", ref _ic[3272]), 0D), GetIdx(GetC(D_4868, "head", ref _ic[3273]), 1D), GetIdx(GetC(D_4868, "head", ref _ic[3274]), 2D), (GetIdx(GetC(D_4868, "head", ref _ic[3275]), 3D) is var _t5327 && Truthy(_t5327) ? _t5327 : GetIdx(GetC(D_4868, "head", ref _ic[3276]), 2D)), ((V)(0D)), ((V)(16D))))).Put("muzzle", (SEq(GetC(D_4868, "muzzle", ref _ic[3280]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_4868, "muzzle", ref _ic[3278]) is var _t5328 && Truthy(_t5328) ? _t5328 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _ic[3279], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V))).Put("mane", (Truthy(GetC(D_4868, "mane", ref _ic[3283])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "mane", ref _ic[3281]), "d", ref _ic[3282])) : V.Null)).Put("spk", (Truthy((GetC(D_4868, "mane", ref _ic[3304]) is var _t5423 && !Truthy(_t5423) ? _t5423 : GetC(GetC(D_4868, "mane", ref _ic[3305]), "spiky", ref _ic[3306]))) ? Call(Fn((V _arrowThis5335, int _argc5329, V _a5331, V _a5332, V _a5333, V _a5334, V[] _rest5330) => {
V C_5336 = default;
V P_5337 = default;
double avg_5338 = 0;
V tips_5339 = default;
V vals_5340 = default;
double rt_5341 = 0;
double rb_5342 = 0;
V n_5343 = default;
V th_5344 = default;
V list_5345 = default;
C_5336 = (GetC(GetC(D_4868, "mane", ref _ic[3284]), "c", ref _ic[3285]) is var _t5346 && Truthy(_t5346) ? _t5346 : Arr(GetIdx(GetC(D_4868, "head", ref _ic[3286]), 0D), GetIdx(GetC(D_4868, "head", ref _ic[3287]), 1D)));
P_5337 = InvokeC(Call(flat_27, V.Undef, Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "mane", ref _ic[3288]), "d", ref _ic[3289])), ((V)(1D))), "map", ref _ic[3290], FnTup((V _arrowThis5354, int _argc5347, V p_5353, V _a5350, V _a5351, V _a5352, V[] _rest5348) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetIdx(p_5353, 1D)) - ToNum(GetIdx(C_5336, 1D))), (ToNum(GetIdx(p_5353, 0D)) - ToNum(GetIdx(C_5336, 0D)))))), ((V)(Hypot((ToNum(GetIdx(p_5353, 0D)) - ToNum(GetIdx(C_5336, 0D))), (ToNum(GetIdx(p_5353, 1D)) - ToNum(GetIdx(C_5336, 1D)))))));
}, 1, "", true));
avg_5338 = (ToNum(InvokeC(P_5337, "reduce", ref _ic[3291], Fn((V _arrowThis5363, int _argc5355, V a_5361, V q_5362, V _a5359, V _a5360, V[] _rest5356) => {
return Add(a_5361, GetIdx(q_5362, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(P_5337, "length", ref _ic[3292])));
tips_5339 = InvokeC(P_5337, "filter", ref _ic[3293], Fn((V _arrowThis5371, int _argc5364, V q_5370, V _a5367, V _a5368, V _a5369, V[] _rest5365) => {
return (GtN(GetIdx(q_5370, 1D), avg_5338) ? V.True : V.False);
}, 1, "", true));
vals_5340 = InvokeC(P_5337, "filter", ref _ic[3294], Fn((V _arrowThis5379, int _argc5372, V q_5378, V _a5375, V _a5376, V _a5377, V[] _rest5373) => {
return (LeN(GetIdx(q_5378, 1D), avg_5338) ? V.True : V.False);
}, 1, "", true));
rt_5341 = (ToNum(InvokeC(tips_5339, "reduce", ref _ic[3295], Fn((V _arrowThis5388, int _argc5380, V a_5386, V q_5387, V _a5384, V _a5385, V[] _rest5381) => {
return Add(a_5386, GetIdx(q_5387, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(tips_5339, "length", ref _ic[3296])));
rb_5342 = (ToNum(InvokeC(vals_5340, "reduce", ref _ic[3297], Fn((V _arrowThis5397, int _argc5389, V a_5395, V q_5396, V _a5393, V _a5394, V[] _rest5390) => {
return Add(a_5395, GetIdx(q_5396, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(vals_5340, "length", ref _ic[3298])));
n_5343 = GetC(tips_5339, "length", ref _ic[3299]);
th_5344 = InvokeC(tips_5339, "map", ref _ic[3300], Fn((V _arrowThis5405, int _argc5398, V q_5404, V _a5401, V _a5402, V _a5403, V[] _rest5399) => {
return GetIdx(q_5404, 0D);
}, 1, "", true));
list_5345 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _ic[3302], Fn((V _arrowThis5419, int _argc5406, V _a5408, V _a5409, V _a5410, V _a5411, V[] _rest5407) => {
double m_5420 = 0;
V tq_5414 = default;
V f_5416 = default;
V off_5418 = default;
{ V _t5412 = ListOf(_a5408);
{ V _t5413 = GetIdx(_t5412, 0D);
tq_5414 = _t5413; }
{ V _t5415 = GetIdx(_t5412, 1D);
f_5416 = _t5415; }
{ V _t5417 = GetIdx(_t5412, 2D);
off_5418 = _t5417; }
}
m_5420 = Max(3D, Round((ToNum(n_5343) * ToNum(f_5416))));
{
double k_5421 = 0;
k_5421 = 0D;
while (true) {
if (!((k_5421 < m_5420))) break;
InvokeC(list_5345, "push", ref _ic[3301], NewObj(2).Put("th", ((V)((ToNum(tq_5414) * D2R_11)))).Put("t", Add(((V)(((ToNum(Add(((V)(k_5421)), off_5418)) / m_5420) * TAU_12))), (SEqN(f_5416, 1D) ? GetIdx(th_5344, 0D) : ((V)(0D))))).V);
k_5421++;
}
}
return default;
}, 1, "", true));
InvokeC(list_5345, "push", ref _ic[3303], NewObj(2).Put("th", ((V)(0D))).Put("t", ((V)(0D))).V);
return NewObj(5).Put("C", C_5336).Put("rt", ((V)(rt_5341))).Put("rb", ((V)(rb_5342))).Put("w", ((V)(((rb_5342 * FdLibm.Sin((System.Math.PI / ToNum(n_5343)))) * 1.05)))).Put("list", list_5345).V;
return default;
}, 0, "", true), V.Undef) : V.Null)).Put("hx", InvokeC((GetC(D_4868, "headExtra", ref _ic[3308]) is var _t5432 && Truthy(_t5432) ? _t5432 : Arr()), "map", ref _ic[3309], Fn((V _arrowThis5431, int _argc5424, V h_5430, V _a5427, V _a5428, V _a5429, V[] _rest5425) => {
return Call(parsePath_21, V.Undef, GetC(h_5430, "d", ref _ic[3307]));
}, 1, "", true))).Put("crown", InvokeC((GetC(D_4868, "crown", ref _ic[3311]) is var _t5441 && Truthy(_t5441) ? _t5441 : Arr()), "map", ref _ic[3312], Fn((V _arrowThis5440, int _argc5433, V h_5439, V _a5436, V _a5437, V _a5438, V[] _rest5434) => {
return Call(parsePath_21, V.Undef, GetC(h_5439, "d", ref _ic[3310]));
}, 1, "", true))).Put("pup", InvokeC((GetC(D_4868, "pup", ref _ic[3314]) is var _t5450 && Truthy(_t5450) ? _t5450 : Arr()), "map", ref _ic[3315], Fn((V _arrowThis5449, int _argc5442, V h_5448, V _a5445, V _a5446, V _a5447, V[] _rest5443) => {
return Call(parsePath_21, V.Undef, GetC(h_5448, "d", ref _ic[3313]));
}, 1, "", true))).Put("nose", (SEq(GetC(D_4868, "nose", ref _ic[3317]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread((GetC(D_4868, "nose", ref _ic[3316]) is var _t5451 && Truthy(_t5451) ? _t5451 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V))).Put("noseHL", (Truthy(GetC(D_4868, "noseHL", ref _ic[3319])) ? CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(GetC(D_4868, "noseHL", ref _ic[3318])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null)).Put("belly", (Truthy(GetC(D_4868, "bellyD", ref _ic[3327])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "bellyD", ref _ic[3320]), "d", ref _ic[3321])) : (Truthy(GetC(D_4868, "belly", ref _ic[3326])) ? Call(ellS_22, V.Undef, GetIdx(GetC(D_4868, "belly", ref _ic[3322]), 0D), GetIdx(GetC(D_4868, "belly", ref _ic[3323]), 1D), GetIdx(GetC(D_4868, "belly", ref _ic[3324]), 2D), GetIdx(GetC(D_4868, "belly", ref _ic[3325]), 3D), ((V)(0D)), ((V)(12D))) : V.Null))).Put("collar", (Truthy(GetC(D_4868, "collar", ref _ic[3330])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "collar", ref _ic[3328]), "d", ref _ic[3329])) : V.Null)).Put("fx", InvokeC((GetC(D_4868, "faceExtra", ref _ic[3332]) is var _t5460 && Truthy(_t5460) ? _t5460 : Arr()), "map", ref _ic[3333], Fn((V _arrowThis5459, int _argc5452, V fe_5458, V _a5455, V _a5456, V _a5457, V[] _rest5453) => {
return Call(parsePath_21, V.Undef, GetC(fe_5458, "d", ref _ic[3331]));
}, 1, "", true))).Put("fxBig", InvokeC((GetC(D_4868, "faceExtra", ref _ic[3343]) is var _t5492 && Truthy(_t5492) ? _t5492 : Arr()), "map", ref _ic[3344], Fn((V _arrowThis5468, int _argc5461, V fe_5467, V _a5464, V _a5465, V _a5466, V[] _rest5462) => {
V P_5469 = default;
V hx_5470 = default;
V hy_5471 = default;
V rx_5472 = default;
V ry_5473 = default;
P_5469 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5467, "d", ref _ic[3335])), "flatMap", ref _ic[3336], Fn((V _arrowThis5481, int _argc5474, V g_5480, V _a5477, V _a5478, V _a5479, V[] _rest5475) => {
return (GetC(g_5480, "p", ref _ic[3334]) is var _t5482 && Truthy(_t5482) ? _t5482 : Arr());
}, 1, "", true));
hx_5470 = GetIdx(GetC(D_4868, "head", ref _ic[3337]), 0D);
hy_5471 = GetIdx(GetC(D_4868, "head", ref _ic[3338]), 1D);
rx_5472 = GetIdx(GetC(D_4868, "head", ref _ic[3339]), 2D);
ry_5473 = (GetIdx(GetC(D_4868, "head", ref _ic[3340]), 3D) is var _t5483 && Truthy(_t5483) ? _t5483 : GetIdx(GetC(D_4868, "head", ref _ic[3341]), 2D));
return InvokeC(P_5469, "some", ref _ic[3342], Fn((V _arrowThis5491, int _argc5484, V p_5490, V _a5487, V _a5488, V _a5489, V[] _rest5485) => {
return (((Pow(((ToNum(GetIdx(p_5490, 0D)) - ToNum(hx_5470)) / ToNum(rx_5472)), 2D) + Pow(((ToNum(GetIdx(p_5490, 1D)) - ToNum(hy_5471)) / ToNum(ry_5473)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true))).Put("fxC", InvokeC((GetC(D_4868, "faceExtra", ref _ic[3352]) is var _t5529 && Truthy(_t5529) ? _t5529 : Arr()), "map", ref _ic[3353], FnTup((V _arrowThis5500, int _argc5493, V fe_5499, V _a5496, V _a5497, V _a5498, V[] _rest5494) => {
V P_5501 = default;
P_5501 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5499, "d", ref _ic[3346])), "flatMap", ref _ic[3347], Fn((V _arrowThis5509, int _argc5502, V g_5508, V _a5505, V _a5506, V _a5507, V[] _rest5503) => {
return (GetC(g_5508, "p", ref _ic[3345]) is var _t5510 && Truthy(_t5510) ? _t5510 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_5501, "reduce", ref _ic[3348], Fn((V _arrowThis5519, int _argc5511, V a_5517, V p_5518, V _a5515, V _a5516, V[] _rest5512) => {
return Add(a_5517, GetIdx(p_5518, 0D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(P_5501, "length", ref _ic[3349]))))), ((V)((ToNum(InvokeC(P_5501, "reduce", ref _ic[3350], Fn((V _arrowThis5528, int _argc5520, V a_5526, V p_5527, V _a5524, V _a5525, V[] _rest5521) => {
return Add(a_5526, GetIdx(p_5527, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(P_5501, "length", ref _ic[3351]))))));
return default;
}, 1, "", true))).Put("feet", InvokeC(GetC(D_4868, "feet", ref _ic[3354]), "map", ref _ic[3355], Fn((V _arrowThis5541, int _argc5530, V _a5532, V _a5533, V _a5534, V _a5535, V[] _rest5531) => {
V x_5538 = default;
V y_5540 = default;
{ V _t5536 = ListOf(_a5532);
{ V _t5537 = GetIdx(_t5536, 0D);
x_5538 = _t5537; }
{ V _t5539 = GetIdx(_t5536, 1D);
y_5540 = _t5539; }
}
return NewObj(2).Put("x", x_5538).Put("y", y_5540).V;
}, 1, "", true))).Put("web", (Truthy(GetC(D_4868, "web", ref _ic[3358])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "web", ref _ic[3356]), "d", ref _ic[3357])) : V.Null)).Put("wing", (Truthy(GetC(D_4868, "wing", ref _ic[3361])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "wing", ref _ic[3359]), "d", ref _ic[3360])) : V.Null)).Put("wingF", (Truthy((GetC(D_4868, "wing", ref _ic[3364]) is var _t5542 && !Truthy(_t5542) ? _t5542 : GetC(GetC(D_4868, "wing", ref _ic[3365]), "f", ref _ic[3366]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "wing", ref _ic[3362]), "f", ref _ic[3363])) : V.Null)).Put("webT", (Truthy((GetC(D_4868, "web", ref _ic[3369]) is var _t5543 && !Truthy(_t5543) ? _t5543 : GetC(GetC(D_4868, "web", ref _ic[3370]), "toes", ref _ic[3371]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_4868, "web", ref _ic[3367]), "toes", ref _ic[3368])) : V.Null)).Put("ears", InvokeC(GetC(D_4868, "ears", ref _ic[3380]), "map", ref _ic[3381], Fn((V _arrowThis5551, int _argc5544, V e_5550, V _a5547, V _a5548, V _a5549, V[] _rest5545) => {
double vx_5552 = 0;
double vy_5553 = 0;
double len_5554 = 0;
V q_5555 = default;
vx_5552 = (ToNum(GetIdx(GetC(e_5550, "tip", ref _ic[3372]), 0D)) - ToNum(GetIdx(GetC(e_5550, "pivot", ref _ic[3373]), 0D)));
vy_5553 = (ToNum(GetIdx(GetC(e_5550, "tip", ref _ic[3374]), 1D)) - ToNum(GetIdx(GetC(e_5550, "pivot", ref _ic[3375]), 1D)));
len_5554 = Hypot(vx_5552, vy_5553);
q_5555 = Object_assign(NewObj(0).V, e_5550, NewObj(5).Put("o", Call(parsePath_21, V.Undef, GetC(e_5550, "d", ref _ic[3376]))).Put("n", (Truthy(GetC(e_5550, "inner", ref _ic[3378])) ? Call(parsePath_21, V.Undef, GetC(e_5550, "inner", ref _ic[3377])) : V.Null)).Put("ux", ((V)((vx_5552 / len_5554)))).Put("uy", ((V)((vy_5553 / len_5554)))).Put("len", ((V)(len_5554))).V);
Set(q_5555, "S", Call(earSec_31, V.Undef, q_5555, Call(flat_27, V.Undef, GetC(q_5555, "o", ref _ic[3379]), ((V)(14D)))));
return q_5555;
return default;
}, 1, "", true))).Put("arms", InvokeC(GetC(D_4868, "arms", ref _ic[3387]), "map", ref _ic[3388], Fn((V _arrowThis5563, int _argc5556, V a_5562, V _a5559, V _a5560, V _a5561, V[] _rest5557) => {
return Object_assign(NewObj(0).V, a_5562, NewObj(1).Put("s", Call(ellS_22, V.Undef, GetIdx(GetC(a_5562, "e", ref _ic[3382]), 0D), GetIdx(GetC(a_5562, "e", ref _ic[3383]), 1D), GetIdx(GetC(a_5562, "e", ref _ic[3384]), 2D), GetIdx(GetC(a_5562, "e", ref _ic[3385]), 3D), GetIdx(GetC(a_5562, "e", ref _ic[3386]), 4D), ((V)(8D)))).V);
}, 1, "", true))).Put("tail", (Truthy((GetC(D_4868, "tail3", ref _ic[3393]) is var _t5634 && !Truthy(_t5634) ? _t5634 : (GtN(GetC(GetC(D_4868, "tail3", ref _ic[3394]), "length", ref _ic[3395]), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis5570, int _argc5564, V _a5566, V _a5567, V _a5568, V _a5569, V[] _rest5565) => {
V Q_5571 = default;
double m_5572 = 0;
double n_5573 = 0;
V cr_5574 = default;
Q_5571 = GetC(D_4868, "tail3", ref _ic[3389]);
m_5572 = (ToNum(GetC(Q_5571, "length", ref _ic[3390])) - 1D);
n_5573 = (m_5572 * 4D);
cr_5574 = Fn((V _arrowThis5586, int _argc5575, V p0_5581, V p1_5582, V p2_5583, V p3_5584, V[] _rest5576) => {
V t_5585 = default;
t_5585 = (_argc5575 > 4 ? _rest5576[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_5582)) + ((ToNum(p2_5583) - ToNum(p0_5581)) * ToNum(t_5585))) + ((((((2D * ToNum(p0_5581)) - (5D * ToNum(p1_5582))) + (4D * ToNum(p2_5583))) - ToNum(p3_5584)) * ToNum(t_5585)) * ToNum(t_5585))) + (((ToNum(Add(((V)((((3D * ToNum(p1_5582)) - ToNum(p0_5581)) - (3D * ToNum(p2_5583))))), p3_5584)) * ToNum(t_5585)) * ToNum(t_5585)) * ToNum(t_5585))))));
}, 5, "", true);
return Array_from(NewObj(1).Put("length", ((V)((n_5573 + 1D)))).V, Fn((V _arrowThis5595, int _argc5587, V __5593, V i_5594, V _a5591, V _a5592, V[] _rest5588) => {
double u_5596 = 0;
double j_5597 = 0;
double t_5598 = 0;
V A_5599 = default;
V B_5600 = default;
V C_5601 = default;
V E2_5602 = default;
u_5596 = Min((ToNum(i_5594) / 4D), (m_5572 - 0.000001));
j_5597 = System.Math.Floor(u_5596);
t_5598 = (u_5596 - j_5597);
A_5599 = GetIdx(Q_5571, Max(0D, (j_5597 - 1D)));
B_5600 = GetIdx(Q_5571, j_5597);
C_5601 = GetIdx(Q_5571, (j_5597 + 1D));
E2_5602 = GetIdx(Q_5571, Min(m_5572, (j_5597 + 2D)));
return Arr(Call(cr_5574, V.Undef, GetIdx(A_5599, 0D), GetIdx(B_5600, 0D), GetIdx(C_5601, 0D), GetIdx(E2_5602, 0D), ((V)(t_5598))), Call(cr_5574, V.Undef, GetIdx(A_5599, 1D), GetIdx(B_5600, 1D), GetIdx(C_5601, 1D), GetIdx(E2_5602, 1D), ((V)(t_5598))), ((V)((ToNum(i_5594) / n_5573))), Call(cr_5574, V.Undef, GetIdx(A_5599, 2D), GetIdx(B_5600, 2D), GetIdx(C_5601, 2D), GetIdx(E2_5602, 2D), ((V)(t_5598))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_4868, "tail3", ref _ic[3392])) ? Array_from(NewObj(1).Put("length", ((V)(16D))).V, Fn((V _arrowThis5611, int _argc5603, V __5609, V i_5610, V _a5607, V _a5608, V[] _rest5604) => {
double s_5612 = 0;
V a_5613 = default;
V b_5614 = default;
V c_5615 = default;
V d_5616 = default;
s_5612 = (ToNum(i_5610) / 15D);
{ V _t5617 = GetC(D_4868, "tail3", ref _ic[3391]);
{ V _t5618 = ListOf(_t5617);
{ V _t5619 = GetIdx(_t5618, 0D);
a_5613 = _t5619; }
{ V _t5620 = GetIdx(_t5618, 1D);
b_5614 = _t5620; }
{ V _t5621 = GetIdx(_t5618, 2D);
c_5615 = _t5621; }
{ V _t5622 = GetIdx(_t5618, 3D);
d_5616 = _t5622; }
} }
return Arr(Call(cub_4892, V.Undef, GetIdx(a_5613, 0D), GetIdx(b_5614, 0D), GetIdx(c_5615, 0D), GetIdx(d_5616, 0D), ((V)(s_5612))), Call(cub_4892, V.Undef, GetIdx(a_5613, 1D), GetIdx(b_5614, 1D), GetIdx(c_5615, 1D), GetIdx(d_5616, 1D), ((V)(s_5612))), ((V)(s_5612)), Call(cub_4892, V.Undef, GetIdx(a_5613, 2D), GetIdx(b_5614, 2D), GetIdx(c_5615, 2D), GetIdx(d_5616, 2D), ((V)(s_5612))));
return default;
}, 2, "", true)) : Array_from(NewObj(1).Put("length", ((V)(14D))).V, Fn((V _arrowThis5631, int _argc5623, V __5629, V i_5630, V _a5627, V _a5628, V[] _rest5624) => {
double s_5632 = 0;
double ins_5633 = 0;
s_5632 = (ToNum(i_5630) / 13D);
ins_5633 = ((1D - H372((s_5632 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_4892, V.Undef, GetIdx(t0_4888, 0D), GetIdx(t1_4889, 0D), GetIdx(t2_4890, 0D), GetIdx(t3_4891, 0D), ((V)(s_5632)))) - ins_5633))), Add(Call(cub_4892, V.Undef, GetIdx(t0_4888, 1D), GetIdx(t1_4889, 1D), GetIdx(t2_4890, 1D), GetIdx(t3_4891, 1D), ((V)(s_5632))), ((V)((ins_5633 * 0.25)))), ((V)(s_5632)), ((V)(((-9D) - (9D * Pow(s_5632, 0.9))))));
return default;
}, 2, "", true))))).Put("stripes", Call(parsePath_21, V.Undef, GetC(D_4868, "stripes", ref _ic[3396]))).Put("back", Call(parsePath_21, V.Undef, GetC(D_4868, "back", ref _ic[3397]))).Put("wh", InvokeC(GetC(D_4868, "whiskers", ref _ic[3398]), "map", ref _ic[3399], parsePath_21)).Put("tufts", InvokeC((GetC(D_4868, "tufts", ref _ic[3401]) is var _t5643 && Truthy(_t5643) ? _t5643 : Arr()), "map", ref _ic[3402], Fn((V _arrowThis5642, int _argc5635, V t_5641, V _a5638, V _a5639, V _a5640, V[] _rest5636) => {
return Call(parsePath_21, V.Undef, GetC(t_5641, "d", ref _ic[3400]));
}, 1, "", true))).Put("crest", InvokeC((GetC(D_4868, "crest", ref _ic[3404]) is var _t5652 && Truthy(_t5652) ? _t5652 : Arr()), "map", ref _ic[3405], Fn((V _arrowThis5651, int _argc5644, V c_5650, V _a5647, V _a5648, V _a5649, V[] _rest5645) => {
return Call(parsePath_21, V.Undef, GetC(c_5650, "d", ref _ic[3403]));
}, 1, "", true))).V);
if (Truthy(((GetC(D_4868, "mane", ref _ic[3406]) is var _t5653 && !Truthy(_t5653) ? _t5653 : GetC(GetC(D_4868, "mane", ref _ic[3407]), "hog", ref _ic[3408])) is var _t5654 && !Truthy(_t5654) ? _t5654 : GetC(GetC(GetC(D_4868, "mane", ref _ic[3409]), "hog", ref _ic[3410]), "coat", ref _ic[3411])))) {
V K_5655 = default;
V CT_5656 = default;
V HF_5657 = default;
V sa_5658 = default;
V pool_5659 = default;
V mB_5660 = default;
V back_5661 = default;
V mBF_5662 = default;
V bodyF_5663 = default;
V mHF_5664 = default;
V headF_5665 = default;
K_5655 = Set(GetC(I_4871, "RG", ref _ic[3412]), "coat", Call(coatBuild_63, V.Undef, D_4868));
CT_5656 = GetC(GetC(GetC(D_4868, "mane", ref _ic[3413]), "hog", ref _ic[3414]), "coat", ref _ic[3415]);
HF_5657 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_4869).S(")").End()));
sa_5658 = NewObj(5).Put("fill", HF_5657).Put("stroke", ((GetC(CT_5656, "stroke", ref _ic[3416]) is var _t5666 && Truthy(_t5666) ? _t5666 : GetC(GetC(D_4868, "mane", ref _ic[3417]), "stroke", ref _ic[3418])) is var _t5667 && Truthy(_t5667) ? _t5667 : ((V)("none")))).Put("stroke-width", (!GetC(CT_5656, "sw", ref _ic[3422]).IsNullish ? GetC(CT_5656, "sw", ref _ic[3419]) : (GetC(GetC(D_4868, "mane", ref _ic[3420]), "sw", ref _ic[3421]) is var _t5668 && Truthy(_t5668) ? _t5668 : ((V)(0D))))).Put("stroke-linejoin", ((V)("round"))).Put("stroke-linecap", ((V)("round"))).V;
pool_5659 = Fn((V _arrowThis5677, int _argc5669, V par_5675, V n_5676, V _a5673, V _a5674, V[] _rest5670) => {
return Array_from(NewObj(1).Put("length", n_5676).V, Fn((V _arrowThis5684, int _argc5678, V _a5680, V _a5681, V _a5682, V _a5683, V[] _rest5679) => {
V g_5685 = default;
g_5685 = Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, par_5675);
Call(mk_32, V.Undef, ((V)("path")), sa_5658, g_5685);
Call(mk_32, V.Undef, ((V)("path")), NewObj(2).Put("fill", (GetC(CT_5656, "tip", ref _ic[3423]) is var _t5686 && Truthy(_t5686) ? _t5686 : ((V)("#f3e2c4")))).Put("stroke", ((V)("none"))).V, g_5685);
return g_5685;
return default;
}, 0, "", true));
}, 2, "", true);
Set(GetC(GetC(E_4885, "mane", ref _ic[3424]), "style", ref _ic[3425]), "display", ((V)("none")));
mB_5660 = Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", HF_5657).V, GetC(pg_4884, "mane", ref _ic[3426]));
back_5661 = Call(pool_5659, V.Undef, GetC(pg_4884, "mane", ref _ic[3427]), GetC(GetC(K_5655, "sp", ref _ic[3428]), "length", ref _ic[3429]));
mBF_5662 = Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", HF_5657).V, GetC(pg_4884, "coatB", ref _ic[3430]));
bodyF_5663 = Call(pool_5659, V.Undef, GetC(pg_4884, "coatB", ref _ic[3431]), GetC(K_5655, "nB", ref _ic[3432]));
mHF_5664 = Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", HF_5657).V, GetC(pg_4884, "maneF", ref _ic[3433]));
headF_5665 = Call(pool_5659, V.Undef, GetC(pg_4884, "maneF", ref _ic[3434]), GetC(K_5655, "nH", ref _ic[3435]));
Set(E_4885, "coat", NewObj(6).Put("mB", mB_5660).Put("back", back_5661).Put("mBF", mBF_5662).Put("bodyF", bodyF_5663).Put("mHF", mHF_5664).Put("headF", headF_5665).V);
} else {
if (Truthy((GetC(D_4868, "mane", ref _ic[3436]) is var _t5687 && !Truthy(_t5687) ? _t5687 : GetC(GetC(D_4868, "mane", ref _ic[3437]), "hog", ref _ic[3438])))) {
V n_5688 = default;
V HF_5689 = default;
V sa_5690 = default;
V pool_5691 = default;
Set(GetC(I_4871, "RG", ref _ic[3439]), "hog", Call(hogBuild_64, V.Undef, D_4868));
n_5688 = GetC(GetC(GetC(GetC(I_4871, "RG", ref _ic[3440]), "hog", ref _ic[3441]), "sp", ref _ic[3442]), "length", ref _ic[3443]);
HF_5689 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_4869).S(")").End()));
sa_5690 = NewObj(5).Put("fill", HF_5689).Put("stroke", (GetC(GetC(D_4868, "mane", ref _ic[3444]), "stroke", ref _ic[3445]) is var _t5692 && Truthy(_t5692) ? _t5692 : ((V)("none")))).Put("stroke-width", (GetC(GetC(D_4868, "mane", ref _ic[3446]), "sw", ref _ic[3447]) is var _t5693 && Truthy(_t5693) ? _t5693 : ((V)(0D)))).Put("stroke-linejoin", ((V)("round"))).Put("stroke-linecap", ((V)("round"))).V;
pool_5691 = Fn((V _arrowThis5701, int _argc5694, V par_5700, V _a5697, V _a5698, V _a5699, V[] _rest5695) => {
return Array_from(NewObj(1).Put("length", n_5688).V, Fn((V _arrowThis5708, int _argc5702, V _a5704, V _a5705, V _a5706, V _a5707, V[] _rest5703) => {
return Call(mk_32, V.Undef, ((V)("path")), sa_5690, par_5700);
}, 0, "", true));
}, 1, "", true);
Set(GetC(GetC(E_4885, "mane", ref _ic[3448]), "style", ref _ic[3449]), "display", ((V)("none")));
Set(E_4885, "hog", NewObj(5).Put("pre", Call(pool_5691, V.Undef, GetC(pg_4884, "mane", ref _ic[3450]))).Put("domeB", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", HF_5689).V, GetC(pg_4884, "mane", ref _ic[3451]))).Put("post", Call(pool_5691, V.Undef, GetC(pg_4884, "mane", ref _ic[3452]))).Put("domeF", Call(mk_32, V.Undef, ((V)("path")), NewObj(1).Put("fill", HF_5689).V, GetC(pg_4884, "maneF", ref _ic[3453]))).Put("fs", Call(pool_5691, V.Undef, GetC(pg_4884, "maneF", ref _ic[3454]))).V);
}
}
}
loc_4874 = Fn((V _arrowThis5716, int _argc5709, V e_5715, V _a5712, V _a5713, V _a5714, V[] _rest5710) => {
V r_5717 = default;
r_5717 = InvokeC(wrap_4872, "getBoundingClientRect", ref _ic[3455]);
return NewObj(3).Put("r", r_5717).Put("x", ((V)((((ToNum(GetC(e_5715, "clientX", ref _ic[3456])) - ToNum(GetC(r_5717, "left", ref _ic[3457]))) / ToNum(GetC(r_5717, "width", ref _ic[3458]))) * 100D)))).Put("y", ((V)((((ToNum(GetC(e_5715, "clientY", ref _ic[3459])) - ToNum(GetC(r_5717, "top", ref _ic[3460]))) / ToNum(GetC(r_5717, "height", ref _ic[3461]))) * 100D)))).V;
return default;
}, 1, "", true);
InvokeC(wrap_4872, "addEventListener", ref _ic[3477], ((V)("pointermove")), Fn((V _arrowThis5725, int _argc5718, V e_5724, V _a5721, V _a5722, V _a5723, V[] _rest5719) => {
V p_5726 = default;
p_5726 = Call(loc_4874, V.Undef, e_5724);
Set(I_4871, "ptr", NewObj(2).Put("x", ((V)(H374(((ToNum(GetC(p_5726, "x", ref _ic[3462])) - 50D) / 42D), (-1D), 1D)))).Put("y", ((V)(H374(((ToNum(GetC(p_5726, "y", ref _ic[3463])) - 46D) / 42D), (-1D), 1D)))).V);
if (Truthy(GetC(I_4871, "down", ref _ic[3464]))) {
double dx_5727 = 0;
dx_5727 = (ToNum(GetC(e_5724, "clientX", ref _ic[3465])) - ToNum(GetC(GetC(I_4871, "down", ref _ic[3466]), "cx", ref _ic[3467])));
if (((!(Truthy(GetC(I_4871, "drag", ref _ic[3468]))) && !(Truthy(GetC(I_4871, "press", ref _ic[3469])))) && (System.Math.Abs(dx_5727) > 10D))) {
Set(I_4871, "drag", (true ? V.True : V.False));
Call(G("clearTimeout"), V.Undef, GetC(I_4871, "ht", ref _ic[3471]));
Set(I_4871, "spinTw", V.Null);
Set(I_4871, "spin0", GetC(I_4871, "spinOff", ref _ic[3472]));
}
if (Truthy(GetC(I_4871, "drag", ref _ic[3473]))) {
Set(I_4871, "spinOff", Add(GetC(I_4871, "spin0", ref _ic[3474]), ((V)(((dx_5727 / ToNum(GetC(GetC(p_5726, "r", ref _ic[3475]), "width", ref _ic[3476]))) * 360D)))));
}
}
return default;
}, 1, "", true));
InvokeC(wrap_4872, "addEventListener", ref _ic[3478], ((V)("pointerleave")), Fn((V _arrowThis5734, int _argc5728, V _a5730, V _a5731, V _a5732, V _a5733, V[] _rest5729) => {
Set(I_4871, "ptr", V.Null);
return default;
}, 0, "", true));
InvokeC(wrap_4872, "addEventListener", ref _ic[3495], ((V)("pointerdown")), Fn((V _arrowThis5742, int _argc5735, V e_5741, V _a5738, V _a5739, V _a5740, V[] _rest5736) => {
V p_5743 = default;
V n_5744 = default;
try {
InvokeC(wrap_4872, "setPointerCapture", ref _ic[3480], GetC(e_5741, "pointerId", ref _ic[3479]));
} catch (System.Exception _ex5745) {
V x_5746 = default;
x_5746 = Caught(_ex5745);

}
p_5743 = Call(loc_4874, V.Undef, e_5741);
n_5744 = InvokeC(G("performance"), "now", ref _ic[3481]);
if (!SEqS(GetC(GetC(I_4871, "cur", ref _ic[3482]), "name", ref _ic[3483]), "idle")) {
Call(setState_45, V.Undef, I_4871, ((V)("idle")), n_5744);
}
Set(I_4871, "down", NewObj(3).Put("cx", GetC(e_5741, "clientX", ref _ic[3484])).Put("x", GetC(p_5743, "x", ref _ic[3485])).Put("y", GetC(p_5743, "y", ref _ic[3486])).V);
Set(I_4871, "drag", (false ? V.True : V.False));
Call(G("clearTimeout"), V.Undef, GetC(I_4871, "ht", ref _ic[3488]));
Set(I_4871, "ht", Call(G("setTimeout"), V.Undef, Fn((V _arrowThis5761, int _argc5755, V _a5757, V _a5758, V _a5759, V _a5760, V[] _rest5756) => {
if (Truthy((GetC(I_4871, "down", ref _ic[3492]) is var _t5762 && !Truthy(_t5762) ? _t5762 : (!(Truthy(GetC(I_4871, "drag", ref _ic[3493]))) ? V.True : V.False)))) {
Set(I_4871, "press", (true ? V.True : V.False));
Set(I_4871, "pressT", InvokeC(G("performance"), "now", ref _ic[3494]));
}
return default;
}, 0, "", true), ((V)(170D))));
return default;
}, 1, "", true));
up_4875 = Fn((V _arrowThis5769, int _argc5763, V _a5765, V _a5766, V _a5767, V _a5768, V[] _rest5764) => {
V n_5770 = default;
if (!(Truthy(GetC(I_4871, "down", ref _ic[3496])))) {
return default;
}
Call(G("clearTimeout"), V.Undef, GetC(I_4871, "ht", ref _ic[3498]));
n_5770 = InvokeC(G("performance"), "now", ref _ic[3499]);
if (Truthy(GetC(I_4871, "drag", ref _ic[3500]))) {
Set(I_4871, "spinTw", NewObj(4).Put("from", GetC(I_4871, "spinOff", ref _ic[3501])).Put("to", ((V)((Round((ToNum(GetC(I_4871, "spinOff", ref _ic[3502])) / 360D)) * 360D)))).Put("t0", n_5770).Put("d", ((V)(650D))).V);
} else {
if (Truthy(GetC(I_4871, "press", ref _ic[3503]))) {
V RS_5771 = default;
Set(I_4871, "press", (false ? V.True : V.False));
RS_5771 = ((GetC(I_4871, "key", ref _ic[3504]) is var _t5772 && !Truthy(_t5772) ? _t5772 : GetK(REL_99, GetC(I_4871, "key", ref _ic[3505]))) is var _t5773 && Truthy(_t5773) ? _t5773 : RELEASE_39);
InvokeC(GetC(I_4871, "shots", ref _ic[3506]), "push", ref _ic[3507], NewObj(2).Put("S", RS_5771).Put("t0", n_5770).V);
InvokeC((GetC(RS_5771, "em", ref _ic[3508]) is var _t5782 && Truthy(_t5782) ? _t5782 : Arr()), "forEach", ref _ic[3509], Fn((V _arrowThis5781, int _argc5774, V m_5780, V _a5777, V _a5778, V _a5779, V[] _rest5775) => {
return Call(emit_51, V.Undef, I_4871, GetIdx(m_5780, 0D), GetIdx(m_5780, 1D), GetIdx(m_5780, 2D));
}, 1, "", true));
} else {
V nm_5783 = default;
nm_5783 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_48, V.Undef, I_4871, GetC(GetC(I_4871, "down", ref _ic[3510]), "x", ref _ic[3511]), GetC(GetC(I_4871, "down", ref _ic[3512]), "y", ref _ic[3513]))).End()));
InvokeC(GetC(I_4871, "shots", ref _ic[3518]), "push", ref _ic[3519], NewObj(4).Put("S", DENT_44).Put("t0", n_5770).Put("x", GetC(GetC(I_4871, "down", ref _ic[3514]), "x", ref _ic[3515])).Put("y", GetC(GetC(I_4871, "down", ref _ic[3516]), "y", ref _ic[3517])).V);
if (Truthy(GetK(STATES_38, nm_5783))) {
V tp_5784 = default;
tp_5784 = GetC(GetK(STATES_38, nm_5783), "tap", ref _ic[3520]);
Set(GetK(STATES_38, nm_5783), "tap", V.Null);
Call(setState_45, V.Undef, I_4871, nm_5783, n_5770);
Set(GetK(STATES_38, nm_5783), "tap", tp_5784);
} else {
Call(poke_47, V.Undef, I_4871, GetC(GetC(I_4871, "down", ref _ic[3521]), "x", ref _ic[3522]), GetC(GetC(I_4871, "down", ref _ic[3523]), "y", ref _ic[3524]), n_5770);
}
}
}
Set(I_4871, "down", V.Null);
Set(I_4871, "drag", (false ? V.True : V.False));
return default;
}, 0, "", true);
InvokeC(wrap_4872, "addEventListener", ref _ic[3525], ((V)("pointerup")), up_4875);
InvokeC(wrap_4872, "addEventListener", ref _ic[3526], ((V)("pointercancel")), up_4875);
InvokeC(ALL_65, "add", ref _ic[3527], I_4871);
Call(applyLook_86, V.Undef, I_4871);
Call(kick_70, V.Undef);
Call(tick_59, V.Undef, I_4871, now_4870, ((V)(0.016)));
return Set(GetC(G("window"), "RiveRig", ref _ic[3537]), "_last", NewObj(7).Put("play", Fn((V _arrowThis5792, int _argc5785, V n_5791, V _a5788, V _a5789, V _a5790, V[] _rest5786) => {
return Call(setState_45, V.Undef, I_4871, n_5791, InvokeC(G("performance"), "now", ref _ic[3528]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis5800, int _argc5793, V o_5799, V _a5796, V _a5797, V _a5798, V[] _rest5794) => {
Set(I_4871, "ext", o_5799);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis5808, int _argc5801, V L_5807, V _a5804, V _a5805, V _a5806, V[] _rest5802) => {
Set(I_4871, "sceneL", (L_5807 is var _t5809 && Truthy(_t5809) ? _t5809 : V.Null));
Call(applyLook_86, V.Undef, I_4871);
Call(tick_59, V.Undef, I_4871, InvokeC(G("performance"), "now", ref _ic[3529]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis5816, int _argc5810, V _a5812, V _a5813, V _a5814, V _a5815, V[] _rest5811) => {
InvokeC(ALL_65, "delete", ref _ic[3530], I_4871);
Call(G("clearTimeout"), V.Undef, GetC(I_4871, "ht", ref _ic[3532]));
Set(host_4864, "innerHTML", ((V)("")));
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis5825, int _argc5817, V name_5823, V t_5824, V _a5821, V _a5822, V[] _rest5818) => {
V n_5826 = default;
n_5826 = InvokeC(G("performance"), "now", ref _ic[3533]);
Set(I_4871, "cur", NewObj(2).Put("name", name_5823).Put("t0", ((V)((ToNum(n_5826) - ToNum(t_5824))))).V);
Set(I_4871, "prev", V.Null);
Set(I_4871, "shots", Arr());
Set(GetC(I_4871, "flw", ref _ic[3534]), "v", ((V)(0D)));
Call(tick_59, V.Undef, I_4871, n_5826, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self5827, int _argc5828, V _a5830, V _a5831, V _a5832, V _a5833, V[] _rest5829) => {
if (_self5827.IsNullish) _self5827 = GlobalV;
return GetC(GetC(I_4871, "cur", ref _ic[3535]), "name", ref _ic[3536]);
return default;
}, 0, "state", false)).Put("_I", I_4871).V);
return default;
}, 3, "mount", false);
if (Truthy(GetC(G("window"), "RiveRig", ref _ic[3538]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis5840, int _argc5834, V v_377, V a_375, V b_376, V _a5839, V[] _rest5835) => {
return ((V)(Max(ToNum(a_375), Min(ToNum(b_376), ToNum(v_377)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis5847, int _argc5841, V n_379, V _a5844, V _a5845, V _a5846, V[] _rest5842) => {
return ((V)((Round((ToNum(n_379) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis5854, int _argc5848, V a_2188, V b_2189, V t_2190, V _a5853, V[] _rest5849) => {
return Add(a_2188, ((V)(((ToNum(b_2189) - ToNum(a_2188)) * ToNum(t_2190)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis5861, int _argc5855, V x_373, V _a5858, V _a5859, V _a5860, V[] _rest5856) => {
x_373 = ((V)(H374(ToNum(x_373), 0D, 1D)));
return ((V)(((ToNum(x_373) * ToNum(x_373)) * (3D - (2D * ToNum(x_373))))));
return default;
}, 1, "", true), 2);
bez_17 = Fn((V _arrowThis5872, int _argc5862, V x1_5868, V y1_5869, V x2_5870, V y2_5871, V[] _rest5863) => {
double cx_5873 = 0;
double bx_5874 = 0;
double ax_5875 = 0;
double cy_5876 = 0;
double by_5877 = 0;
double ay_5878 = 0;
V X_5879 = default;
V dX_5880 = default;
V Y_5881 = default;
cx_5873 = (3D * ToNum(x1_5868));
bx_5874 = ((3D * (ToNum(x2_5870) - ToNum(x1_5868))) - cx_5873);
ax_5875 = ((1D - cx_5873) - bx_5874);
cy_5876 = (3D * ToNum(y1_5869));
by_5877 = ((3D * (ToNum(y2_5871) - ToNum(y1_5869))) - cy_5876);
ay_5878 = ((1D - cy_5876) - by_5877);
X_5879 = Fn((V _arrowThis5889, int _argc5882, V t_5888, V _a5885, V _a5886, V _a5887, V[] _rest5883) => {
return ((V)((((((ax_5875 * ToNum(t_5888)) + bx_5874) * ToNum(t_5888)) + cx_5873) * ToNum(t_5888))));
}, 1, "", true);
dX_5880 = Fn((V _arrowThis5897, int _argc5890, V t_5896, V _a5893, V _a5894, V _a5895, V[] _rest5891) => {
return ((V)((((((3D * ax_5875) * ToNum(t_5896)) + (2D * bx_5874)) * ToNum(t_5896)) + cx_5873)));
}, 1, "", true);
Y_5881 = Fn((V _arrowThis5905, int _argc5898, V t_5904, V _a5901, V _a5902, V _a5903, V[] _rest5899) => {
return ((V)((((((ay_5878 * ToNum(t_5904)) + by_5877) * ToNum(t_5904)) + cy_5876) * ToNum(t_5904))));
}, 1, "", true);
return Fn((V _arrowThis5913, int _argc5906, V x_5912, V _a5909, V _a5910, V _a5911, V[] _rest5907) => {
V t_5914 = default;
if (LeN(x_5912, 0D)) {
return ((V)(0D));
}
if (GeN(x_5912, 1D)) {
return ((V)(1D));
}
t_5914 = x_5912;
{
double i_5915 = 0;
i_5915 = 0D;
while (true) {
if (!((i_5915 < 8D))) break;
V d_5917 = default;
d_5917 = Call(dX_5880, V.Undef, t_5914);
if ((System.Math.Abs(ToNum(d_5917)) < 0.00001)) {
break;
}
t_5914 = ((V)(H374((ToNum(t_5914) - ((ToNum(Call(X_5879, V.Undef, t_5914)) - ToNum(x_5912)) / ToNum(d_5917))), 0D, 1D)));
i_5915++;
}
}
return Call(Y_5881, V.Undef, t_5914);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_18 = NewObj(6).Put("l", Fn((V _arrowThis5925, int _argc5918, V x_5924, V _a5921, V _a5922, V _a5923, V[] _rest5919) => {
return x_5924;
}, 1, "l", true)).Put("io", Call(bez_17, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D)))).Put("s", Call(bez_17, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D)))).Put("o", Fn((V _arrowThis5933, int _argc5926, V x_5932, V _a5929, V _a5930, V _a5931, V[] _rest5927) => {
return ((V)((1D - Pow((1D - ToNum(x_5932)), 2.4))));
}, 1, "o", true)).Put("i", Fn((V _arrowThis5941, int _argc5934, V x_5940, V _a5937, V _a5938, V _a5939, V[] _rest5935) => {
return ((V)(Pow(ToNum(x_5940), 2.2)));
}, 1, "i", true)).Put("bk", Call(bez_17, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D)))).V;
kv_19 = Fn((V _arrowThis5950, int _argc5942, V K_5948, V t_5949, V _a5946, V _a5947, V[] _rest5943) => {
if (Le(t_5949, GetIdx(GetIdx(K_5948, 0D), 0D))) {
return GetIdx(GetIdx(K_5948, 0D), 1D);
}
{
double i_5951 = 0;
i_5951 = 1D;
while (true) {
if (!(Lt(((V)(i_5951)), GetC(K_5948, "length", ref _ic[3539])))) break;
V b_5953 = default;
b_5953 = GetIdx(K_5948, i_5951);
if (Le(t_5949, GetIdx(b_5953, 0D))) {
V a_5954 = default;
a_5954 = GetIdx(K_5948, (i_5951 - 1D));
return Add(GetIdx(a_5954, 1D), ((V)(((ToNum(GetIdx(b_5953, 1D)) - ToNum(GetIdx(a_5954, 1D))) * ToNum(InvokeK(EZ_18, (GetIdx(b_5953, 2D) is var _t5955 && Truthy(_t5955) ? _t5955 : ((V)("io"))), ((V)(((ToNum(t_5949) - ToNum(GetIdx(a_5954, 0D))) / Max(1D, (ToNum(GetIdx(b_5953, 0D)) - ToNum(GetIdx(a_5954, 0D)))))))))))));
}
i_5951++;
}
}
return GetIdx(GetIdx(K_5948, (ToNum(GetC(K_5948, "length", ref _ic[3540])) - 1D)), 1D);
return default;
}, 2, "", true);
Fol_20 = ClassOf(Fn((V _self5956, int _argc5957, V v_5963, V w_5964, V z_5965, V _a5962, V[] _rest5958) => {
if (_self5956.IsNullish) _self5956 = GlobalV;
Set(_self5956, "v", (v_5963 is var _t5966 && Truthy(_t5966) ? _t5966 : ((V)(0D))));
Set(_self5956, "d", ((V)(0D)));
Set(_self5956, "w", w_5964);
Set(_self5956, "z", (z_5965.IsNullish ? ((V)(1D)) : z_5965));
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self5967, int _argc5968, V t_5974, V dt_5975, V _a5972, V _a5973, V[] _rest5969) => {
double n_5976 = 0;
double h_5977 = 0;
if (_self5967.IsNullish) _self5967 = GlobalV;
n_5976 = Max(1D, System.Math.Ceiling((ToNum(dt_5975) / 0.006)));
h_5977 = (ToNum(dt_5975) / n_5976);
{
double i_5978 = 0;
i_5978 = 0D;
while (true) {
if (!((i_5978 < n_5976))) break;
OpSet(_self5967, "d", 0, ((V)(((((ToNum(GetC(_self5967, "w", ref _ic[3541])) * ToNum(GetC(_self5967, "w", ref _ic[3542]))) * (ToNum(t_5974) - ToNum(GetC(_self5967, "v", ref _ic[3543])))) - (((2D * ToNum(GetC(_self5967, "z", ref _ic[3544]))) * ToNum(GetC(_self5967, "w", ref _ic[3545]))) * ToNum(GetC(_self5967, "d", ref _ic[3546])))) * h_5977))));
OpSet(_self5967, "v", 0, ((V)((ToNum(GetC(_self5967, "d", ref _ic[3547])) * h_5977))));
i_5978++;
}
}
return GetC(_self5967, "v", ref _ic[3548]);
return default;
}, 2, "step", false)).V;
ellS_22 = Fn((V _arrowThis5992, int _argc5980, V cx_5986, V cy_5987, V rx_5988, V ry_5989, V[] _rest5981) => {
double k_5993 = 0;
double c_5994 = 0;
double s_5995 = 0;
V P_5996 = default;
V @out_5997 = default;
V rot_5990 = default;
V n_5991 = default;
rot_5990 = (_argc5980 > 4 ? _rest5981[0] : V.Undef);
n_5991 = (_argc5980 > 5 ? _rest5981[1] : V.Undef);
n_5991 = (n_5991 is var _t5998 && Truthy(_t5998) ? _t5998 : ((V)(8D)));
k_5993 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_5991)))));
c_5994 = FdLibm.Cos((ToNum((rot_5990 is var _t5999 && Truthy(_t5999) ? _t5999 : ((V)(0D)))) * D2R_11));
s_5995 = FdLibm.Sin((ToNum((rot_5990 is var _t6000 && Truthy(_t6000) ? _t6000 : ((V)(0D)))) * D2R_11));
P_5996 = FnTup((V _arrowThis6009, int _argc6001, V x_6007, V y_6008, V _a6005, V _a6006, V[] _rest6002) => {
return new Tup(((V)((ToNum(Add(cx_5986, ((V)((ToNum(x_6007) * c_5994))))) - (ToNum(y_6008) * s_5995)))), Add(Add(cy_5987, ((V)((ToNum(x_6007) * s_5995)))), ((V)((ToNum(y_6008) * c_5994)))));
}, 2, "", true);
@out_5997 = Arr(NewObj(2).Put("c", ((V)("M"))).Put("p", Arr(Call(P_5996, V.Undef, rx_5988, ((V)(0D))))).V);
{
double i_6010 = 0;
i_6010 = 0D;
while (true) {
if (!(Lt(((V)(i_6010)), n_5991))) break;
double a0_6012 = 0;
double a1_6013 = 0;
double c0_6014 = 0;
double s0_6015 = 0;
double c1_6016 = 0;
double s1_6017 = 0;
a0_6012 = ((i_6010 / ToNum(n_5991)) * TAU_12);
a1_6013 = (((i_6010 + 1D) / ToNum(n_5991)) * TAU_12);
c0_6014 = FdLibm.Cos(a0_6012);
s0_6015 = FdLibm.Sin(a0_6012);
c1_6016 = FdLibm.Cos(a1_6013);
s1_6017 = FdLibm.Sin(a1_6013);
InvokeC(@out_5997, "push", ref _ic[3549], NewObj(2).Put("c", ((V)("C"))).Put("p", Arr(Call(P_5996, V.Undef, ((V)((ToNum(rx_5988) * (c0_6014 - (k_5993 * s0_6015))))), ((V)((ToNum(ry_5989) * (s0_6015 + (k_5993 * c0_6014)))))), Call(P_5996, V.Undef, ((V)((ToNum(rx_5988) * (c1_6016 + (k_5993 * s1_6017))))), ((V)((ToNum(ry_5989) * (s1_6017 - (k_5993 * c1_6016)))))), Call(P_5996, V.Undef, ((V)((ToNum(rx_5988) * c1_6016))), ((V)((ToNum(ry_5989) * s1_6017)))))).V);
i_6010++;
}
}
InvokeC(@out_5997, "push", ref _ic[3550], NewObj(1).Put("c", ((V)("Z"))).V);
return @out_5997;
return default;
}, 6, "", true);
furRing_23 = Fn((V _arrowThis6026, int _argc6018, V d_6024, V E_6025, V _a6022, V _a6023, V[] _rest6019) => {
V n_6027 = default;
V cx_6028 = default;
V cy_6029 = default;
V rx_6030 = default;
V ry0_6031 = default;
V ry_6032 = default;
V v_6033 = default;
V pol_6034 = default;
V V_6035 = default;
V Pk_6036 = default;
V p0_6037 = default;
V wrap_6038 = default;
V Vs_6039 = default;
V vfn_6040 = default;
V T_6041 = default;
V T2_6042 = default;
n_6027 = GetC((InvokeC(d_6024, "match", ref _ic[3551], NewRegExp(RX8, "Q", "g")) is var _t6043 && Truthy(_t6043) ? _t6043 : Arr()), "length", ref _ic[3552]);
if (Truthy(((LtN(n_6027, 8D) ? V.True : V.False) is var _t6044 && Truthy(_t6044) ? _t6044 : InvokeC(NewRegExp(RX10, "[CLAHVS]", "i"), "test", ref _ic[3554], InvokeC(d_6024, "replace", ref _ic[3553], NewRegExp(RX9, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6045 = E_6025;
{ V _t6046 = ListOf(_t6045);
{ V _t6047 = GetIdx(_t6046, 0D);
cx_6028 = _t6047; }
{ V _t6048 = GetIdx(_t6046, 1D);
cy_6029 = _t6048; }
{ V _t6049 = GetIdx(_t6046, 2D);
rx_6030 = _t6049; }
{ V _t6050 = GetIdx(_t6046, 3D);
ry0_6031 = _t6050; }
} }
ry_6032 = (ry0_6031 is var _t6051 && Truthy(_t6051) ? _t6051 : rx_6030);
v_6033 = InvokeC((InvokeC(d_6024, "match", ref _ic[3555], NewRegExp(RX11, "-?\\d+\\.?\\d*", "g")) is var _t6052 && Truthy(_t6052) ? _t6052 : Arr()), "map", ref _ic[3556], G("Number"));
pol_6034 = FnTup((V _arrowThis6061, int _argc6053, V x_6059, V y_6060, V _a6057, V _a6058, V[] _rest6054) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6059) - ToNum(cx_6028)) / ToNum(rx_6030)), ((-(ToNum(y_6060) - ToNum(cy_6029))) / ToNum(ry_6032))))), ((V)(Hypot(((ToNum(x_6059) - ToNum(cx_6028)) / ToNum(rx_6030)), ((ToNum(y_6060) - ToNum(cy_6029)) / ToNum(ry_6032))))));
}, 2, "", true);
V_6035 = Arr();
Pk_6036 = Arr();
p0_6037 = Arr(GetIdx(v_6033, 0D), GetIdx(v_6033, 1D));
{
double k_6062 = 0;
k_6062 = 2D;
while (true) {
if (!(Lt(((V)((k_6062 + 3D))), GetC(v_6033, "length", ref _ic[3557])))) break;
Tup c_6064 = default;
V p1_6065 = default;
V best_6066 = default;
c_6064 = new Tup(GetIdx(v_6033, k_6062), GetIdx(v_6033, (k_6062 + 1D)));
p1_6065 = Arr(GetIdx(v_6033, (k_6062 + 2D)), GetIdx(v_6033, (k_6062 + 3D)));
InvokeC(V_6035, "push", ref _ic[3558], Call(pol_6034, V.Undef, GetIdx(p0_6037, 0D), GetIdx(p0_6037, 1D)));
best_6066 = V.Null;
{
double i_6067 = 0;
i_6067 = 1D;
while (true) {
if (!((i_6067 < 20D))) break;
double t_6069 = 0;
double u_6070 = 0;
V q_6071 = default;
t_6069 = (i_6067 / 20D);
u_6070 = (1D - t_6069);
q_6071 = Call(pol_6034, V.Undef, ((V)(((((u_6070 * u_6070) * ToNum(GetIdx(p0_6037, 0D))) + (((2D * u_6070) * t_6069) * ToNum(c_6064.Get(0)))) + ((t_6069 * t_6069) * ToNum(GetIdx(p1_6065, 0D)))))), ((V)(((((u_6070 * u_6070) * ToNum(GetIdx(p0_6037, 1D))) + (((2D * u_6070) * t_6069) * ToNum(c_6064.Get(1)))) + ((t_6069 * t_6069) * ToNum(GetIdx(p1_6065, 1D)))))));
if ((!(Truthy(best_6066)) || Gt(GetIdx(q_6071, 1D), GetIdx(best_6066, 1D)))) {
best_6066 = q_6071;
}
i_6067++;
}
}
InvokeC(Pk_6036, "push", ref _ic[3559], best_6066);
p0_6037 = p1_6065;
k_6062 = (k_6062 + 4D);
}
}
wrap_6038 = Fn((V _arrowThis6079, int _argc6072, V a_6078, V _a6075, V _a6076, V _a6077, V[] _rest6073) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6078)), FdLibm.Cos(ToNum(a_6078)))));
}, 1, "", true);
Vs_6039 = InvokeC(InvokeC(V_6035, "slice", ref _ic[3560]), "sort", ref _ic[3561], Fn((V _arrowThis6088, int _argc6080, V a_6086, V b_6087, V _a6084, V _a6085, V[] _rest6081) => {
return ((V)((ToNum(GetIdx(a_6086, 0D)) - ToNum(GetIdx(b_6087, 0D)))));
}, 2, "", true));
vfn_6040 = Fn((V _arrowThis6096, int _argc6089, V th_6095, V _a6092, V _a6093, V _a6094, V[] _rest6090) => {
th_6095 = ((V)(H6097(ToNum(th_6095))));
{
double i_6098 = 0;
i_6098 = 0D;
while (true) {
if (!(Lt(((V)(i_6098)), GetC(Vs_6039, "length", ref _ic[3562])))) break;
V a_6100 = default;
V b_6101 = default;
double span_6102 = 0;
double o_6103 = 0;
a_6100 = GetIdx(Vs_6039, i_6098);
b_6101 = GetIdx(Vs_6039, ((i_6098 + 1D) % ToNum(GetC(Vs_6039, "length", ref _ic[3563]))));
span_6102 = H6097((ToNum(GetIdx(b_6101, 0D)) - ToNum(GetIdx(a_6100, 0D))));
if ((span_6102 <= 0D)) {
span_6102 = (span_6102 + TAU_12);
}
o_6103 = H6097((ToNum(th_6095) - ToNum(GetIdx(a_6100, 0D))));
if ((o_6103 < 0D)) {
o_6103 = (o_6103 + TAU_12);
}
if ((o_6103 <= span_6102)) {
return Add(GetIdx(a_6100, 1D), ((V)((((ToNum(GetIdx(b_6101, 1D)) - ToNum(GetIdx(a_6100, 1D))) * o_6103) / span_6102))));
}
i_6098++;
}
}
return GetIdx(GetIdx(Vs_6039, 0D), 1D);
return default;
}, 1, "", true);
T_6041 = InvokeC(Pk_6036, "map", ref _ic[3564], Fn((V _arrowThis6112, int _argc6104, V q_6110, V i_6111, V _a6108, V _a6109, V[] _rest6105) => {
V pv_6113 = default;
V nx_6114 = default;
double dl_6115 = 0;
double vv_6116 = 0;
double lo_6117 = 0;
V hi_6118 = default;
double r_6119 = 0;
pv_6113 = GetIdx(Pk_6036, (ToNum(Add(((V)((ToNum(i_6111) - 1D))), n_6027)) % ToNum(n_6027)));
nx_6114 = GetIdx(Pk_6036, (ToNum(Add(i_6111, ((V)(1D)))) % ToNum(n_6027)));
dl_6115 = ((System.Math.Abs(H6097((ToNum(GetIdx(q_6110, 0D)) - ToNum(GetIdx(pv_6113, 0D))))) + System.Math.Abs(H6097((ToNum(GetIdx(nx_6114, 0D)) - ToNum(GetIdx(q_6110, 0D)))))) / 4D);
vv_6116 = (ToNum(Add(Call(vfn_6040, V.Undef, ((V)((ToNum(GetIdx(q_6110, 0D)) - dl_6115)))), Call(vfn_6040, V.Undef, Add(GetIdx(q_6110, 0D), ((V)(dl_6115)))))) / 2D);
lo_6117 = 0.001;
hi_6118 = GetIdx(q_6110, 1D);
{
double it_6120 = 0;
it_6120 = 0D;
while (true) {
if (!((it_6120 < 40D))) break;
double r_6122 = 0;
double D0_6123 = 0;
double f_6124 = 0;
r_6122 = (ToNum(Add(((V)(lo_6117)), hi_6118)) / 2D);
D0_6123 = (ToNum(GetIdx(q_6110, 1D)) - r_6122);
f_6124 = (((D0_6123 * FdLibm.Cos(dl_6115)) + System.Math.Sqrt(Max(0D, ((r_6122 * r_6122) - (((D0_6123 * D0_6123) * FdLibm.Sin(dl_6115)) * FdLibm.Sin(dl_6115)))))) - vv_6116);
if ((f_6124 > 0D)) {
hi_6118 = ((V)(r_6122));
} else {
lo_6117 = r_6122;
}
it_6120++;
}
}
r_6119 = (ToNum(Add(((V)(lo_6117)), hi_6118)) / 2D);
return NewObj(3).Put("th", GetIdx(q_6110, 0D)).Put("D", ((V)((ToNum(GetIdx(q_6110, 1D)) - r_6119)))).Put("r", ((V)(r_6119))).V;
return default;
}, 2, "", true));
T2_6042 = InvokeC(T_6041, "map", ref _ic[3572], Fn((V _arrowThis6133, int _argc6125, V t_6131, V i_6132, V _a6129, V _a6130, V[] _rest6126) => {
V u_6134 = default;
u_6134 = GetIdx(T_6041, (ToNum(Add(i_6132, ((V)(1D)))) % ToNum(n_6027)));
return NewObj(3).Put("th", Add(GetC(t_6131, "th", ref _ic[3565]), ((V)((H6097((ToNum(GetC(u_6134, "th", ref _ic[3566])) - ToNum(GetC(t_6131, "th", ref _ic[3567])))) / 2D))))).Put("D", ((V)((ToNum(Add(GetC(t_6131, "D", ref _ic[3568]), GetC(u_6134, "D", ref _ic[3569]))) / 2D)))).Put("r", ((V)((ToNum(Add(GetC(t_6131, "r", ref _ic[3570]), GetC(u_6134, "r", ref _ic[3571]))) / 2D)))).V;
return default;
}, 2, "", true));
return NewObj(7).Put("R", Arr(Arr(((V)((System.Math.PI / 2D))), T_6041), Arr(((V)(0D)), T_6041), Arr(((V)((System.Math.PI / 4D))), T2_6042), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6042))).Put("cx", cx_6028).Put("cy", cy_6029).Put("rx", rx_6030).Put("ry", ry_6032).Put("vfn", vfn_6040).Put("n", n_6027).V;
return default;
}, 2, "", true);
furPts_24 = Fn((V _arrowThis6143, int _argc6135, V F_6141, V yaw_6142, V _a6139, V _a6140, V[] _rest6136) => {
double M_6144 = 0;
V @out_6145 = default;
V C_6146 = default;
M_6144 = 168D;
@out_6145 = Arr();
C_6146 = Arr();
InvokeC(GetC(F_6141, "R", ref _ic[3580]), "forEach", ref _ic[3581], Fn((V _arrowThis6158, int _argc6147, V _a6149, V _a6150, V _a6151, V _a6152, V[] _rest6148) => {
double xs_6159 = 0;
V l0_6155 = default;
V T_6157 = default;
{ V _t6153 = ListOf(_a6149);
{ V _t6154 = GetIdx(_t6153, 0D);
l0_6155 = _t6154; }
{ V _t6156 = GetIdx(_t6153, 1D);
T_6157 = _t6156; }
}
xs_6159 = FdLibm.Sin(ToNum(Add(l0_6155, yaw_6142)));
InvokeC(T_6157, "forEach", ref _ic[3579], Fn((V _arrowThis6167, int _argc6160, V t_6166, V _a6163, V _a6164, V _a6165, V[] _rest6161) => {
double x_6168 = 0;
double y_6169 = 0;
x_6168 = ((FdLibm.Sin(ToNum(GetC(t_6166, "th", ref _ic[3573]))) * ToNum(GetC(t_6166, "D", ref _ic[3574]))) * xs_6159);
y_6169 = (FdLibm.Cos(ToNum(GetC(t_6166, "th", ref _ic[3575]))) * ToNum(GetC(t_6166, "D", ref _ic[3576])));
InvokeC(C_6146, "push", ref _ic[3578], NewObj(3).Put("s", ((V)(Hypot(x_6168, y_6169)))).Put("ph", ((V)(FdLibm.Atan2(x_6168, y_6169)))).Put("r", GetC(t_6166, "r", ref _ic[3577])).V);
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6170 = 0;
i_6170 = 0D;
while (true) {
if (!((i_6170 < M_6144))) break;
double th_6172 = 0;
double rho_6173 = 0;
th_6172 = ((i_6170 / M_6144) * TAU_12);
rho_6173 = (ToNum(InvokeC(F_6141, "vfn", ref _ic[3582], ((V)(th_6172)))) * 0.995);
{
foreach (V _k6174 in new JsIter(C_6146)) {
V q_6175 = default;
q_6175 = _k6174;
double dl_6176 = 0;
double sn_6177 = 0;
dl_6176 = (th_6172 - ToNum(GetC(q_6175, "ph", ref _ic[3583])));
sn_6177 = (ToNum(GetC(q_6175, "s", ref _ic[3584])) * FdLibm.Sin(dl_6176));
if ((Lt(((V)(System.Math.Abs(sn_6177))), GetC(q_6175, "r", ref _ic[3585])) && (FdLibm.Cos(dl_6176) > 0D))) {
double e_6178 = 0;
e_6178 = ((ToNum(GetC(q_6175, "s", ref _ic[3586])) * FdLibm.Cos(dl_6176)) + System.Math.Sqrt(((ToNum(GetC(q_6175, "r", ref _ic[3587])) * ToNum(GetC(q_6175, "r", ref _ic[3588]))) - (sn_6177 * sn_6177))));
if ((e_6178 > rho_6173)) {
rho_6173 = e_6178;
}
}
}
}
InvokeC(@out_6145, "push", ref _ic[3593], Arr(Add(GetC(F_6141, "cx", ref _ic[3589]), ((V)(((ToNum(GetC(F_6141, "rx", ref _ic[3590])) * rho_6173) * FdLibm.Sin(th_6172))))), ((V)((ToNum(GetC(F_6141, "cy", ref _ic[3591])) - ((ToNum(GetC(F_6141, "ry", ref _ic[3592])) * rho_6173) * FdLibm.Cos(th_6172)))))));
i_6170++;
}
}
return @out_6145;
return default;
}, 2, "", true);
toD_25 = Fn((V _arrowThis6187, int _argc6179, V segs_6185, V F_6186, V _a6183, V _a6184, V[] _rest6180) => {
JsStrBuf s_6188 = null;
s_6188 = JsStrBuf.Local("");
{
foreach (V _k6189 in new JsIter(segs_6185)) {
V g_6190 = default;
g_6190 = _k6189;
if (SEqS(GetC(g_6190, "c", ref _ic[3594]), "Z")) {
s_6188.S("Z");
continue;
}
s_6188.V(GetC(g_6190, "c", ref _ic[3595]));
{
foreach (V _k6191 in new JsIter(GetC(g_6190, "p", ref _ic[3596]))) {
V p_6192 = default;
p_6192 = _k6191;
Tup q_6193 = default;
q_6193 = CallT(F_6186, V.Undef, GetIdx(p_6192, 0D), GetIdx(p_6192, 1D));
s_6188.N(H378(ToNum(q_6193.Get(0)))).S(" ").N(H378(ToNum(q_6193.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6188.Str));
return default;
}, 2, "", true);
smoothD_26 = Fn((V _arrowThis6201, int _argc6194, V P_6200, V _a6197, V _a6198, V _a6199, V[] _rest6195) => {
JsStrBuf s_6202 = null;
s_6202 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H378(ToNum(GetIdx(GetIdx(P_6200, 0D), 0D)))).S(" ").N(H378(ToNum(GetIdx(GetIdx(P_6200, 0D), 1D)))).End());
{
double i_6203 = 0;
i_6203 = 0D;
while (true) {
if (!((i_6203 < (ToNum(GetC(P_6200, "length", ref _ic[3597])) - 1D)))) break;
V p0_6205 = default;
V p1_6206 = default;
V p2_6207 = default;
V p3_6208 = default;
p0_6205 = (GetIdx(P_6200, (i_6203 - 1D)) is var _t6209 && Truthy(_t6209) ? _t6209 : GetIdx(P_6200, i_6203));
p1_6206 = GetIdx(P_6200, i_6203);
p2_6207 = GetIdx(P_6200, (i_6203 + 1D));
p3_6208 = (GetIdx(P_6200, (i_6203 + 2D)) is var _t6210 && Truthy(_t6210) ? _t6210 : p2_6207);
s_6202.S(" C").N(H378(ToNum(Add(GetIdx(p1_6206, 0D), ((V)(((ToNum(GetIdx(p2_6207, 0D)) - ToNum(GetIdx(p0_6205, 0D))) / 6D))))))).S(" ").N(H378(ToNum(Add(GetIdx(p1_6206, 1D), ((V)(((ToNum(GetIdx(p2_6207, 1D)) - ToNum(GetIdx(p0_6205, 1D))) / 6D))))))).S(" ").N(H378((ToNum(GetIdx(p2_6207, 0D)) - ((ToNum(GetIdx(p3_6208, 0D)) - ToNum(GetIdx(p1_6206, 0D))) / 6D)))).S(" ").N(H378((ToNum(GetIdx(p2_6207, 1D)) - ((ToNum(GetIdx(p3_6208, 1D)) - ToNum(GetIdx(p1_6206, 1D))) / 6D)))).S(" ").N(H378(ToNum(GetIdx(p2_6207, 0D)))).S(" ").N(H378(ToNum(GetIdx(p2_6207, 1D))));
i_6203++;
}
}
return ((V)(s_6202.Str));
return default;
}, 1, "", true);
flat_27 = Fn((V _arrowThis6219, int _argc6211, V segs_6217, V n_6218, V _a6215, V _a6216, V[] _rest6212) => {
V @out_6220 = default;
V p_6221 = default;
@out_6220 = Arr();
p_6221 = V.Null;
{
foreach (V _k6222 in new JsIter(segs_6217)) {
V g_6223 = default;
g_6223 = _k6222;
if ((SEqS(GetC(g_6223, "c", ref _ic[3598]), "M") || SEqS(GetC(g_6223, "c", ref _ic[3599]), "L"))) {
p_6221 = GetIdx(GetC(g_6223, "p", ref _ic[3600]), 0D);
InvokeC(@out_6220, "push", ref _ic[3601], p_6221);
} else {
if (SEqS(GetC(g_6223, "c", ref _ic[3602]), "Q")) {
V a_6224 = default;
V b_6225 = default;
{ V _t6226 = GetC(g_6223, "p", ref _ic[3603]);
{ V _t6227 = ListOf(_t6226);
{ V _t6228 = GetIdx(_t6227, 0D);
a_6224 = _t6228; }
{ V _t6229 = GetIdx(_t6227, 1D);
b_6225 = _t6229; }
} }
{
double i_6230 = 0;
i_6230 = 1D;
while (true) {
if (!(Le(((V)(i_6230)), n_6218))) break;
double t_6232 = 0;
double m_6233 = 0;
t_6232 = (i_6230 / ToNum(n_6218));
m_6233 = (1D - t_6232);
InvokeC(@out_6220, "push", ref _ic[3604], Arr(((V)(((((m_6233 * m_6233) * ToNum(GetIdx(p_6221, 0D))) + (((2D * m_6233) * t_6232) * ToNum(GetIdx(a_6224, 0D)))) + ((t_6232 * t_6232) * ToNum(GetIdx(b_6225, 0D)))))), ((V)(((((m_6233 * m_6233) * ToNum(GetIdx(p_6221, 1D))) + (((2D * m_6233) * t_6232) * ToNum(GetIdx(a_6224, 1D)))) + ((t_6232 * t_6232) * ToNum(GetIdx(b_6225, 1D))))))));
i_6230++;
}
}
p_6221 = b_6225;
} else {
if (SEqS(GetC(g_6223, "c", ref _ic[3605]), "C")) {
V a_6234 = default;
V b_6235 = default;
V c_6236 = default;
{ V _t6237 = GetC(g_6223, "p", ref _ic[3606]);
{ V _t6238 = ListOf(_t6237);
{ V _t6239 = GetIdx(_t6238, 0D);
a_6234 = _t6239; }
{ V _t6240 = GetIdx(_t6238, 1D);
b_6235 = _t6240; }
{ V _t6241 = GetIdx(_t6238, 2D);
c_6236 = _t6241; }
} }
{
double i_6242 = 0;
i_6242 = 1D;
while (true) {
if (!(Le(((V)(i_6242)), n_6218))) break;
double t_6244 = 0;
double m_6245 = 0;
t_6244 = (i_6242 / ToNum(n_6218));
m_6245 = (1D - t_6244);
InvokeC(@out_6220, "push", ref _ic[3607], Arr(((V)(((((((m_6245 * m_6245) * m_6245) * ToNum(GetIdx(p_6221, 0D))) + ((((3D * m_6245) * m_6245) * t_6244) * ToNum(GetIdx(a_6234, 0D)))) + ((((3D * m_6245) * t_6244) * t_6244) * ToNum(GetIdx(b_6235, 0D)))) + (((t_6244 * t_6244) * t_6244) * ToNum(GetIdx(c_6236, 0D)))))), ((V)(((((((m_6245 * m_6245) * m_6245) * ToNum(GetIdx(p_6221, 1D))) + ((((3D * m_6245) * m_6245) * t_6244) * ToNum(GetIdx(a_6234, 1D)))) + ((((3D * m_6245) * t_6244) * t_6244) * ToNum(GetIdx(b_6235, 1D)))) + (((t_6244 * t_6244) * t_6244) * ToNum(GetIdx(c_6236, 1D))))))));
i_6242++;
}
}
p_6221 = c_6236;
}
}
}
}
}
return @out_6220;
return default;
}, 2, "", true);
hull_28 = Fn(Natives.HullFn, 1, "hull", true);
closedD_29 = Fn((V _arrowThis6253, int _argc6246, V P_6252, V _a6249, V _a6250, V _a6251, V[] _rest6247) => {
V n_6254 = default;
JsStrBuf s_6255 = null;
n_6254 = GetC(P_6252, "length", ref _ic[3608]);
if (LtN(n_6254, 3D)) {
return ((V)(""));
}
s_6255 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H378(ToNum(GetIdx(GetIdx(P_6252, 0D), 0D)))).S(" ").N(H378(ToNum(GetIdx(GetIdx(P_6252, 0D), 1D)))).End());
{
double i_6256 = 0;
i_6256 = 0D;
while (true) {
if (!(Lt(((V)(i_6256)), n_6254))) break;
V p0_6258 = default;
V p1_6259 = default;
V p2_6260 = default;
V p3_6261 = default;
p0_6258 = GetIdx(P_6252, (ToNum(Add(((V)((i_6256 - 1D))), n_6254)) % ToNum(n_6254)));
p1_6259 = GetIdx(P_6252, i_6256);
p2_6260 = GetIdx(P_6252, ((i_6256 + 1D) % ToNum(n_6254)));
p3_6261 = GetIdx(P_6252, ((i_6256 + 2D) % ToNum(n_6254)));
s_6255.S(" C").N(H378(ToNum(Add(GetIdx(p1_6259, 0D), ((V)(((ToNum(GetIdx(p2_6260, 0D)) - ToNum(GetIdx(p0_6258, 0D))) / 6D))))))).S(" ").N(H378(ToNum(Add(GetIdx(p1_6259, 1D), ((V)(((ToNum(GetIdx(p2_6260, 1D)) - ToNum(GetIdx(p0_6258, 1D))) / 6D))))))).S(" ").N(H378((ToNum(GetIdx(p2_6260, 0D)) - ((ToNum(GetIdx(p3_6261, 0D)) - ToNum(GetIdx(p1_6259, 0D))) / 6D)))).S(" ").N(H378((ToNum(GetIdx(p2_6260, 1D)) - ((ToNum(GetIdx(p3_6261, 1D)) - ToNum(GetIdx(p1_6259, 1D))) / 6D)))).S(" ").N(H378(ToNum(GetIdx(p2_6260, 0D)))).S(" ").N(H378(ToNum(GetIdx(p2_6260, 1D))));
i_6256++;
}
}
return ((V)(string.Concat(s_6255.Str, "Z")));
return default;
}, 1, "", true);
ellAx_30 = Fn((V _arrowThis6271, int _argc6262, V cx_6268, V cy_6269, V A_6270, V _a6267, V[] _rest6263) => {
double a_6272 = 0;
double b_6273 = 0;
double c_6274 = 0;
double tr_6275 = 0;
double df_6276 = 0;
a_6272 = 0D;
b_6273 = 0D;
c_6274 = 0D;
{
foreach (V _k6277 in new JsIter(A_6270)) {
V v_6278 = default;
v_6278 = _k6277;
a_6272 = (a_6272 + (ToNum(GetIdx(v_6278, 0D)) * ToNum(GetIdx(v_6278, 0D))));
b_6273 = (b_6273 + (ToNum(GetIdx(v_6278, 0D)) * ToNum(GetIdx(v_6278, 1D))));
c_6274 = (c_6274 + (ToNum(GetIdx(v_6278, 1D)) * ToNum(GetIdx(v_6278, 1D))));
}
}
tr_6275 = ((a_6272 + c_6274) / 2D);
df_6276 = System.Math.Sqrt(Max(0D, ((((a_6272 - c_6274) * (a_6272 - c_6274)) / 4D) + (b_6273 * b_6273))));
return Call(ellS_22, V.Undef, cx_6268, cy_6269, ((V)(System.Math.Sqrt((tr_6275 + df_6276)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6275 - df_6276))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6273), (a_6272 - c_6274))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_31 = Fn((V _arrowThis6287, int _argc6279, V e_6285, V poly_6286, V _a6283, V _a6284, V[] _rest6280) => {
V px_6288 = default;
V py_6289 = default;
V ux_6290 = default;
V uy_6291 = default;
double nx_6292 = 0;
V ny_6293 = default;
V A_6294 = default;
V amax_6295 = default;
double amin_6296 = 0;
V secs_6297 = default;
{ V _t6298 = GetC(e_6285, "pivot", ref _ic[3609]);
{ V _t6299 = ListOf(_t6298);
{ V _t6300 = GetIdx(_t6299, 0D);
px_6288 = _t6300; }
{ V _t6301 = GetIdx(_t6299, 1D);
py_6289 = _t6301; }
} }
ux_6290 = GetC(e_6285, "ux", ref _ic[3610]);
uy_6291 = GetC(e_6285, "uy", ref _ic[3611]);
nx_6292 = (-ToNum(uy_6291));
ny_6293 = ux_6290;
A_6294 = InvokeC(poly_6286, "map", ref _ic[3612], FnTup((V _arrowThis6313, int _argc6302, V _a6304, V _a6305, V _a6306, V _a6307, V[] _rest6303) => {
V x_6310 = default;
V y_6312 = default;
{ V _t6308 = ListOf(_a6304);
{ V _t6309 = GetIdx(_t6308, 0D);
x_6310 = _t6309; }
{ V _t6311 = GetIdx(_t6308, 1D);
y_6312 = _t6311; }
}
return new Tup(((V)((((ToNum(x_6310) - ToNum(px_6288)) * ToNum(ux_6290)) + ((ToNum(y_6312) - ToNum(py_6289)) * ToNum(uy_6291))))), ((V)((((ToNum(x_6310) - ToNum(px_6288)) * nx_6292) + ((ToNum(y_6312) - ToNum(py_6289)) * ToNum(ny_6293))))));
}, 1, "", true));
amax_6295 = InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(InvokeC(A_6294, "map", ref _ic[3613], Fn((V _arrowThis6321, int _argc6314, V a_6320, V _a6317, V _a6318, V _a6319, V[] _rest6315) => {
return GetIdx(a_6320, 0D);
}, 1, "", true))).V);
amin_6296 = Max(ToNum(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(InvokeC(A_6294, "map", ref _ic[3614], Fn((V _arrowThis6329, int _argc6322, V a_6328, V _a6325, V _a6326, V _a6327, V[] _rest6323) => {
return GetIdx(a_6328, 0D);
}, 1, "", true))).V)), (-4D));
secs_6297 = Arr();
{
double i_6330 = 0;
i_6330 = 0D;
while (true) {
if (!((i_6330 <= 13D))) break;
double a_6332 = 0;
double lo_6333 = 0;
double hi_6334 = 0;
double hw_6335 = 0;
double tc_6336 = 0;
double s_6337 = 0;
a_6332 = (amin_6296 + ((((ToNum(amax_6295) - amin_6296) - 0.5) * i_6330) / 13D));
lo_6333 = 1000000000D;
hi_6334 = (-1000000000D);
{
double j_6338 = 0;
j_6338 = 0D;
while (true) {
if (!(Lt(((V)(j_6338)), GetC(A_6294, "length", ref _ic[3615])))) break;
V p_6340 = default;
V q_6341 = default;
p_6340 = GetIdx(A_6294, j_6338);
q_6341 = GetIdx(A_6294, ((j_6338 + 1D) % ToNum(GetC(A_6294, "length", ref _ic[3616]))));
if (((((ToNum(GetIdx(p_6340, 0D)) - a_6332) * (ToNum(GetIdx(q_6341, 0D)) - a_6332)) <= 0D) && !SEq(GetIdx(p_6340, 0D), GetIdx(q_6341, 0D)))) {
V t_6342 = default;
t_6342 = Add(GetIdx(p_6340, 1D), ((V)((((ToNum(GetIdx(q_6341, 1D)) - ToNum(GetIdx(p_6340, 1D))) * (a_6332 - ToNum(GetIdx(p_6340, 0D)))) / (ToNum(GetIdx(q_6341, 0D)) - ToNum(GetIdx(p_6340, 0D)))))));
lo_6333 = Min(lo_6333, ToNum(t_6342));
hi_6334 = Max(hi_6334, ToNum(t_6342));
}
j_6338++;
}
}
if ((lo_6333 > hi_6334)) {
goto _cont6331;
}
hw_6335 = Max(0.8, ((hi_6334 - lo_6333) / 2D));
tc_6336 = ((hi_6334 + lo_6333) / 2D);
s_6337 = H374((a_6332 / ToNum(amax_6295)), 0D, 1D);
InvokeC(secs_6297, "push", ref _ic[3617], NewObj(5).Put("s", ((V)(s_6337))).Put("cx", Add(Add(px_6288, ((V)((a_6332 * ToNum(ux_6290))))), ((V)((tc_6336 * nx_6292))))).Put("cy", Add(Add(py_6289, ((V)((a_6332 * ToNum(uy_6291))))), ((V)((tc_6336 * ToNum(ny_6293)))))).Put("hw", ((V)(hw_6335))).Put("hd", ((V)(Max(0.8, ((hw_6335 * 0.55) * (0.3 + (0.7 * H372(((s_6337 - 0.1) / 0.4))))))))).V);
_cont6331: ;
i_6330++;
}
}
return NewObj(4).Put("secs", secs_6297).Put("amax", amax_6295).Put("nx", ((V)(nx_6292))).Put("ny", ny_6293).V;
return default;
}, 2, "", true);
mk_32 = Fn((V _arrowThis6352, int _argc6343, V tag_6349, V at_6350, V par_6351, V _a6348, V[] _rest6344) => {
V e_6353 = default;
e_6353 = InvokeC(G("document"), "createElementNS", ref _ic[3618], NS_10, tag_6349);
{
foreach (V _k6354 in ForInKeys(at_6350)) {
V k_6355 = default;
k_6355 = _k6354;
InvokeC(e_6353, "setAttribute", ref _ic[3619], k_6355, GetK(at_6350, k_6355));
}
}
if (Truthy(par_6351)) {
InvokeC(par_6351, "appendChild", ref _ic[3620], e_6353);
}
return e_6353;
return default;
}, 3, "", true);
star4_33 = Fn((V _arrowThis6365, int _argc6356, V x_6362, V y_6363, V r_6364, V _a6361, V[] _rest6357) => {
return ((V)(JsStrBuf.Begin().S("M").N(H378(ToNum(x_6362))).S(" ").N(H378((ToNum(y_6363) - ToNum(r_6364)))).S(" Q").N(H378(ToNum(x_6362))).S(" ").N(H378(ToNum(y_6363))).S(" ").N(H378(ToNum(Add(x_6362, r_6364)))).S(" ").N(H378(ToNum(y_6363))).S(" Q").N(H378(ToNum(x_6362))).S(" ").N(H378(ToNum(y_6363))).S(" ").N(H378(ToNum(x_6362))).S(" ").N(H378(ToNum(Add(y_6363, r_6364)))).S(" Q").N(H378(ToNum(x_6362))).S(" ").N(H378(ToNum(y_6363))).S(" ").N(H378((ToNum(x_6362) - ToNum(r_6364)))).S(" ").N(H378(ToNum(y_6363))).S(" Q").N(H378(ToNum(x_6362))).S(" ").N(H378(ToNum(y_6363))).S(" ").N(H378(ToNum(x_6362))).S(" ").N(H378((ToNum(y_6363) - ToNum(r_6364)))).S("Z").End()));
}, 3, "", true);
DEFS_34 = NewObj(1).Put("mittens", NewObj(16).Put("G", ((V)(95.5))).Put("top", ((V)(17D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(29D)))).Put("neck", Arr(((V)(50D)), ((V)(73D)))).Put("c", NewObj(11).Put("tail", ((V)("#e59a58"))).Put("pad", ((V)("#ffb8c6"))).Put("inner", ((V)("#ffb3c1"))).Put("muzzle", ((V)("#fff1e2"))).Put("nose", ((V)("#e8798f"))).Put("cheek", ((V)("#ff8fa3"))).Put("mouth", ((V)("#6a3a3a"))).Put("whisker", ((V)("#a86a3a"))).Put("stripe", ((V)("#e08e48"))).Put("arm", ((V)("#f0aa6a"))).Put("g", Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))).V).Put("body", Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D)))).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("ears", Arr(NewObj(5).Put("side", ((V)((-1D)))).Put("pivot", Arr(((V)(34D)), ((V)(30D)))).Put("tip", Arr(((V)(26D)), ((V)(9D)))).Put("d", ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z"))).Put("inner", ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))).V, NewObj(5).Put("side", ((V)(1D))).Put("pivot", Arr(((V)(66D)), ((V)(30D)))).Put("tip", Arr(((V)(74D)), ((V)(9D)))).Put("d", ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z"))).Put("inner", ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z"))).V)).Put("arms", Arr(NewObj(3).Put("side", ((V)((-1D)))).Put("e", Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D)))).Put("pivot", Arr(((V)(33.2)), ((V)(68.6)))).V, NewObj(3).Put("side", ((V)(1D))).Put("e", Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D))))).Put("pivot", Arr(((V)(66.8)), ((V)(68.6)))).V)).Put("tail", Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D)))))).Put("whiskers", Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60")))).Put("stripes", ((V)("M44 18 L45 24 M56 18 L55 24"))).Put("back", ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))).V).V;
Set(DEFS_34, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", NewObj(14).Put("tail", ((V)("#e8a45a"))).Put("tailB", ((V)("#e2a056"))).Put("pad", ((V)("#7a4a2a"))).Put("inner", ((V)("#c98a50"))).Put("muzzle", ((V)("#fff1de"))).Put("nose", ((V)("#2a1a30"))).Put("cheek", ((V)("#ff8fa3"))).Put("mouth", ((V)("#6a3a3a"))).Put("whisker", ((V)("none"))).Put("stripe", ((V)("#fff1de"))).Put("arm", ((V)("#efae62"))).Put("g", Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e")))).Put("ge", Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724")))).Put("tailHL", ((V)("#ffe2b8"))).V).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(NewObj(6).Put("side", ((V)((-1D)))).Put("flop", (true ? V.True : V.False)).Put("lobe", Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D)))).Put("pivot", Arr(((V)(27D)), ((V)(30D)))).Put("tip", Arr(((V)(15D)), ((V)(58D)))).Put("d", ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))).V, NewObj(6).Put("side", ((V)(1D))).Put("flop", (true ? V.True : V.False)).Put("lobe", Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D))))).Put("pivot", Arr(((V)(73D)), ((V)(30D)))).Put("tip", Arr(((V)(85D)), ((V)(58D)))).Put("d", ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))).V)).Put("arms", Arr(NewObj(3).Put("side", ((V)((-1D)))).Put("e", Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D)))).Put("pivot", Arr(((V)(32.7)), ((V)(69.3)))).V, NewObj(3).Put("side", ((V)(1D))).Put("e", Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D))))).Put("pivot", Arr(((V)(67.3)), ((V)(69.3)))).V)).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(NewObj(3).Put("d", ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z"))).Put("fill", ((V)("#fff1de"))).Put("op", ((V)(0.9))).V, NewObj(3).Put("d", ((V)("M50 56 L50 59"))).Put("stroke", ((V)("#6a3a3a"))).Put("sw", ((V)(1.2))).V)).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", NewObj(3).Put("d", ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z"))).Put("fill", ((V)("#ff6f86"))).Put("ring", NewObj(8).Put("ys", ((V)(64D))).Put("af", ((V)(4D))).Put("ab", ((V)(1.5))).Put("w", ((V)(4D))).Put("rx", ((V)(20D))).Put("rz", ((V)(20D))).Put("dark", ((V)("#c8445d"))).Put("light", ((V)("#ff9cb0"))).V).V).Put("tag", NewObj(4).Put("x", ((V)(50D))).Put("y", ((V)(74D))).Put("r", ((V)(3.4))).Put("fill", ((V)("#ffd84a"))).V).V);
Set(DEFS_34, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", NewObj(13).Put("tail", ((V)("#e8953e"))).Put("tailB", ((V)("#e0903c"))).Put("pad", ((V)("#fff1de"))).Put("inner", ((V)("#ffd29a"))).Put("muzzle", ((V)("#fff1de"))).Put("nose", ((V)("#2a1a30"))).Put("cheek", ((V)("#ff8fa3"))).Put("mouth", ((V)("#6a3a3a"))).Put("whisker", ((V)("none"))).Put("stripe", ((V)("#fff1de"))).Put("arm", ((V)("#eda052"))).Put("g", Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424")))).Put("tailHL", ((V)("#ffd29a"))).V).Put("grads", NewObj(1).Put("wcr", Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8"))))).V).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(NewObj(4).Put("side", ((V)((-1D)))).Put("pivot", Arr(((V)(33D)), ((V)(34D)))).Put("tip", Arr(((V)(28D)), ((V)(7D)))).Put("d", ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))).V, NewObj(4).Put("side", ((V)(1D))).Put("pivot", Arr(((V)(67D)), ((V)(34D)))).Put("tip", Arr(((V)(72D)), ((V)(7D)))).Put("d", ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))).V)).Put("arms", Arr(NewObj(3).Put("side", ((V)((-1D)))).Put("e", Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D)))).Put("pivot", Arr(((V)(32.7)), ((V)(69.3)))).V, NewObj(3).Put("side", ((V)(1D))).Put("e", Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D))))).Put("pivot", Arr(((V)(67.3)), ((V)(69.3)))).V)).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(NewObj(2).Put("c", Arr(((V)(26D)), ((V)(58D)))).Put("d", ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))).V, NewObj(2).Put("c", Arr(((V)(74D)), ((V)(58D)))).Put("d", ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))).V)).Put("faceExtra", Arr(NewObj(3).Put("d", ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z"))).Put("fill", ((V)("url(#wcr)"))).Put("op", ((V)(0.85))).V, NewObj(3).Put("d", ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z"))).Put("fill", ((V)("#fff1de"))).Put("op", ((V)(0.9))).V, NewObj(3).Put("d", ((V)("M50 56 L50 59"))).Put("stroke", ((V)("#6a3a3a"))).Put("sw", ((V)(1.2))).V, NewObj(2).Put("d", ((V)("M47.5 61 Q50 67 52.5 61Z"))).Put("fill", ((V)("#ff7f96"))).V)).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", NewObj(3).Put("d", ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z"))).Put("fill", ((V)("#b86424"))).Put("ring", NewObj(9).Put("ys", ((V)(66D))).Put("af", ((V)(4D))).Put("ab", ((V)(1.5))).Put("w", ((V)(4D))).Put("rx", ((V)(20D))).Put("rz", ((V)(20D))).Put("dark", ((V)("#7e3f12"))).Put("light", ((V)("#d9894a"))).Put("stitch", ((V)("#f2c48c"))).V).V).Put("tag", NewObj(5).Put("x", ((V)(50D))).Put("y", ((V)(74D))).Put("r", ((V)(3.4))).Put("fill", ((V)("#fff8ee"))).Put("metal", Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478")))).V).V);
Set(DEFS_34, "truffle", NewObj(29).Put("G", ((V)(95.5))).Put("top", ((V)(21D))).Put("head", Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", NewObj(12).Put("tail", ((V)("#f095ad"))).Put("tailB", ((V)("#f4a3b8"))).Put("pad", ((V)("#d9718f"))).Put("inner", ((V)("#f59ab2"))).Put("muzzle", ((V)("#ff9fb6"))).Put("nose", ((V)("#b8506e"))).Put("cheek", ((V)("#ff7f9a"))).Put("mouth", ((V)("#6a3a3a"))).Put("whisker", ((V)("none"))).Put("stripe", ((V)("none"))).Put("arm", ((V)("#ffb3c6"))).Put("g", Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))).V).Put("grads", NewObj(1).Put("pcr", Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))).V).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6))))).Put("ears", Arr(NewObj(5).Put("side", ((V)((-1D)))).Put("pivot", Arr(((V)(32D)), ((V)(30D)))).Put("tip", Arr(((V)(27D)), ((V)(13.5)))).Put("d", ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z"))).Put("inner", ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))).V, NewObj(5).Put("side", ((V)(1D))).Put("pivot", Arr(((V)(68D)), ((V)(30D)))).Put("tip", Arr(((V)(73D)), ((V)(13.5)))).Put("d", ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z"))).Put("inner", ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z"))).V)).Put("arms", Arr(NewObj(3).Put("side", ((V)((-1D)))).Put("e", Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D)))).Put("pivot", Arr(((V)(32.7)), ((V)(69.3)))).V, NewObj(3).Put("side", ((V)(1D))).Put("e", Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D))))).Put("pivot", Arr(((V)(67.3)), ((V)(69.3)))).V)).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D)))))).Put("tailWag", ((V)(1.3))).Put("tailK", ((V)(2.1))).Put("tailTaper", Arr(((V)(1D)), ((V)(0.78)))).Put("tailShade", ((V)("#d9718f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D)))).Put("nose", V.Null).Put("mouth", Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6)))).Put("cheeks", Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D))))).Put("faceExtra", Arr(NewObj(2).Put("d", ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z"))).Put("fill", ((V)("#b8506e"))).V, NewObj(2).Put("d", ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z"))).Put("fill", ((V)("#b8506e"))).V, NewObj(3).Put("d", ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z"))).Put("fill", ((V)("#ffffff"))).Put("op", ((V)(0.45))).V)).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).V);
Set(DEFS_34, "ribbit", NewObj(26).Put("G", ((V)(95.5))).Put("top", ((V)(19D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D)))).Put("neck", Arr(((V)(50D)), ((V)(70D)))).Put("c", NewObj(10).Put("pad", ((V)("#b9e88e"))).Put("inner", ((V)("#9fdb66"))).Put("muzzle", ((V)("#fff2b8"))).Put("nose", ((V)("#3f7a26"))).Put("cheek", ((V)("#ff4f86"))).Put("mouth", ((V)("#6a3a3a"))).Put("whisker", ((V)("none"))).Put("stripe", ((V)("none"))).Put("arm", ((V)("#9fdb66"))).Put("g", Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))).V).Put("grads", NewObj(1).Put("fcr", Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))).V).Put("body", Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D)))).Put("belly", Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D))))).Put("footS", Arr(((V)(10.5)), ((V)(5D)), ((V)(8D)))).Put("pads", Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))))).Put("tufts", Arr(NewObj(6).Put("c", Arr(((V)(33D)), ((V)(31D)))).Put("r", ((V)(12D))).Put("lift", ((V)(3D))).Put("white", Arr(((V)(0D)), ((V)(0D)), ((V)(8D)))).Put("d", ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z"))).Put("fill", ((V)("url(#g)"))).V, NewObj(6).Put("c", Arr(((V)(67D)), ((V)(31D)))).Put("r", ((V)(12D))).Put("lift", ((V)(3D))).Put("white", Arr(((V)(0D)), ((V)(0D)), ((V)(8D)))).Put("d", ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z"))).Put("fill", ((V)("url(#g)"))).V)).Put("eyeDome", (true ? V.True : V.False)).Put("ears", Arr()).Put("arms", Arr(NewObj(3).Put("side", ((V)((-1D)))).Put("e", Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D)))).Put("pivot", Arr(((V)(33.1)), ((V)(69.5)))).V, NewObj(3).Put("side", ((V)(1D))).Put("e", Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D))))).Put("pivot", Arr(((V)(66.9)), ((V)(69.5)))).V)).Put("eyes", Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D))))).Put("eyeR", ((V)(5.6))).Put("muzzle", V.Null).Put("nose", V.Null).Put("mouth", Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8)))).Put("cheeks", Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D))))).Put("faceExtra", Arr(NewObj(3).Put("d", ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z"))).Put("fill", ((V)("#5f9e38"))).Put("op", ((V)(0.45))).V, NewObj(3).Put("d", ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z"))).Put("fill", ((V)("#5f9e38"))).Put("op", ((V)(0.45))).V, NewObj(3).Put("d", ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z"))).Put("fill", ((V)("#5f9e38"))).Put("op", ((V)(0.45))).V, NewObj(3).Put("d", ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z"))).Put("fill", ((V)("#5f9e38"))).Put("op", ((V)(0.45))).V, NewObj(2).Put("d", ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z"))).Put("fill", ((V)("#3f7a26"))).V, NewObj(2).Put("d", ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z"))).Put("fill", ((V)("#3f7a26"))).V)).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).V);
REST_35 = NewObj(53).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).V;
AR_36 = Fn((V _arrowThis6373, int _argc6366, V K_6372, V _a6369, V _a6370, V _a6371, V[] _rest6367) => {
return NewObj(2).Put("armL", K_6372).Put("armR", K_6372).V;
}, 1, "", true);
ER_37 = Fn((V _arrowThis6381, int _argc6374, V K_6380, V _a6377, V _a6378, V _a6379, V[] _rest6375) => {
return NewObj(2).Put("earL", K_6380).Put("earR", K_6380).V;
}, 1, "", true);
STATES_38 = NewObj(8).Put("idle", NewObj(3).Put("loop", ((V)(8400D))).Put("look", (true ? V.True : V.False)).Put("k", NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io"))))).V).V).Put("look", NewObj(3).Put("dur", ((V)(6000D))).Put("ev", Arr(Arr(((V)(1950D)), ((V)("blink"))), Arr(((V)(4500D)), ((V)("blink"))))).Put("k", NewObj(11).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-1D)))), Arr(((V)(1880D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3200D)), ((V)(1D))), Arr(((V)(3380D)), ((V)(0D)), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0D))), Arr(((V)(3580D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(4400D)), ((V)((-1D)))), Arr(((V)(4580D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(5200D)), ((V)(0.8))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)((-0.97))), ((V)("io"))), Arr(((V)(1050D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-0.9)))), Arr(((V)(2550D)), ((V)(0.97)), ((V)("io"))), Arr(((V)(2750D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3300D)), ((V)(0.9))), Arr(((V)(3750D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(3950D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4450D)), ((V)(0.7))), Arr(((V)(4950D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(5250D)), ((V)((-0.5)))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-4D)))), Arr(((V)(2600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(4D))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(950D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-1.5)))), Arr(((V)(2650D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(3300D)), ((V)(1.5))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4450D)), ((V)((-0.04)))), Arr(((V)(4950D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(5250D)), ((V)(0.03))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)(10D)), ((V)("io"))), Arr(((V)(1950D)), ((V)(10D))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1950D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(10D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(10D))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io"))))).Put("footL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(550D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(750D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))), Arr(((V)(2200D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3350D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io"))))).Put("footR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0D))), Arr(((V)(700D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2150D)), ((V)(0D))), Arr(((V)(2350D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3500D)), ((V)(0D))), Arr(((V)(3700D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3900D)), ((V)(0D)), ((V)("io"))))).V).V).Put("squish", NewObj(3).Put("dur", ((V)(5400D))).Put("loop", ((V)(1800D))).Put("k", NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V).V).Put("spin", NewObj(3).Put("dur", ((V)(5400D))).Put("ev", Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink"))))).Put("k", NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V).V).Put("hop", NewObj(3).Put("dur", ((V)(5700D))).Put("loop", ((V)(1900D))).Put("k", NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V).V).Put("happy", NewObj(3).Put("dur", ((V)(7200D))).Put("loop", ((V)(2400D))).Put("k", NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V).V).Put("surprised", NewObj(3).Put("dur", ((V)(5200D))).Put("ev", Arr(Arr(((V)(2400D)), ((V)("blink2"))))).Put("k", NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V).V).Put("sleep", NewObj(4).Put("dur", ((V)(9000D))).Put("noBlink", (true ? V.True : V.False)).Put("ev", Arr(Arr(((V)(8550D)), ((V)("blink2"))))).Put("k", NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V).V).V;
RELEASE_39 = NewObj(2).Put("dur", ((V)(1000D))).Put("k", NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V).V;
POKE_40 = Fn((V _arrowThis6389, int _argc6382, V s_6388, V _a6385, V _a6386, V _a6387, V[] _rest6383) => {
return NewObj(2).Put("dur", ((V)(1100D))).Put("k", NewObj(7).Put("dent", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_6388)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_6388)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))).V).V;
}, 1, "", true);
HYAW_41 = New(G("Set"), Arr());
SOFT_42 = New(G("Set"), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_44 = NewObj(2).Put("dur", ((V)(600D))).Put("k", NewObj(2).Put("dent", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))).V).V;
PRE_49 = NewObj(23).Put("crumb", NewObj(8).Put("n", ((V)(3D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-6D)))).Put("g", ((V)(90D))).Put("life", ((V)(650D))).Put("r", Arr(((V)(0.5)), ((V)(0.9)))).Put("col", Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890")))).Put("kind", ((V)("dot"))).V).Put("drop", NewObj(8).Put("n", ((V)(5D))).Put("sp", ((V)(20D))).Put("vy", ((V)((-16D)))).Put("g", ((V)(80D))).Put("life", ((V)(750D))).Put("r", Arr(((V)(0.7)), ((V)(1.2)))).Put("col", Arr(((V)("#8fd3ff")), ((V)("#bfe8ff")))).Put("kind", ((V)("drop"))).V).Put("splash", NewObj(8).Put("n", ((V)(8D))).Put("sp", ((V)(28D))).Put("vy", ((V)((-28D)))).Put("g", ((V)(95D))).Put("life", ((V)(820D))).Put("r", Arr(((V)(0.8)), ((V)(1.4)))).Put("col", Arr(((V)("#8fd3ff")), ((V)("#bfe8ff")))).Put("kind", ((V)("drop"))).V).Put("tear", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0.6))).Put("vy", ((V)(3D))).Put("g", ((V)(16D))).Put("life", ((V)(1150D))).Put("r", Arr(((V)(1D)), ((V)(1.2)))).Put("col", Arr(((V)("#8fd3ff")))).Put("kind", ((V)("drop"))).V).Put("gush", NewObj(10).Put("n", ((V)(2D))).Put("sp", ((V)(5D))).Put("vx", ((V)(24D))).Put("vy", ((V)((-15D)))).Put("g", ((V)(75D))).Put("life", ((V)(760D))).Put("r", Arr(((V)(0.9)), ((V)(1.4)))).Put("col", Arr(((V)("#8fd3ff")), ((V)("#bfe8ff")))).Put("kind", ((V)("drop"))).Put("out", ((V)(1D))).V).Put("bubble", NewObj(7).Put("n", ((V)(2D))).Put("sp", ((V)(7D))).Put("vy", ((V)((-9D)))).Put("g", ((V)((-3D)))).Put("life", ((V)(1700D))).Put("r", Arr(((V)(1.2)), ((V)(2.6)))).Put("kind", ((V)("bubble"))).V).Put("bigbubble", NewObj(9).Put("n", ((V)(1D))).Put("sp", ((V)(3D))).Put("vx", ((V)(7D))).Put("vy", ((V)((-6D)))).Put("g", ((V)((-1.5)))).Put("life", ((V)(2600D))).Put("r", Arr(((V)(3.6)), ((V)(4.6)))).Put("kind", ((V)("bubble"))).Put("out", ((V)(1D))).V).Put("spark", NewObj(8).Put("n", ((V)(4D))).Put("sp", ((V)(16D))).Put("vy", ((V)((-6D)))).Put("g", ((V)(0D))).Put("life", ((V)(700D))).Put("r", Arr(((V)(1.4)), ((V)(2.4)))).Put("col", Arr(((V)("#fff3a0")), ((V)("#ffffff")))).Put("kind", ((V)("star"))).V).Put("heart", NewObj(7).Put("n", ((V)(1D))).Put("sp", ((V)(7D))).Put("vy", ((V)((-12D)))).Put("g", ((V)((-2D)))).Put("life", ((V)(1300D))).Put("r", Arr(((V)(0.8)), ((V)(1.1)))).Put("kind", ((V)("heart"))).V).Put("stink", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(7D))).Put("vy", ((V)((-7D)))).Put("g", ((V)((-1D)))).Put("life", ((V)(1900D))).Put("r", Arr(((V)(1D)), ((V)(1.3)))).Put("col", Arr(((V)("#8fae55")), ((V)("#a3c266")))).Put("kind", ((V)("wave"))).V).Put("steam", NewObj(8).Put("n", ((V)(2D))).Put("sp", ((V)(3D))).Put("vy", ((V)((-13D)))).Put("g", ((V)((-4D)))).Put("life", ((V)(900D))).Put("r", Arr(((V)(1.6)), ((V)(2.6)))).Put("col", Arr(((V)("#ffffff")))).Put("kind", ((V)("puff"))).V).Put("foam", NewObj(8).Put("n", ((V)(2D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-3D)))).Put("g", ((V)(0D))).Put("life", ((V)(1300D))).Put("r", Arr(((V)(1.6)), ((V)(2.8)))).Put("col", Arr(((V)("#ffffff")))).Put("kind", ((V)("puff"))).V).Put("seed", NewObj(10).Put("n", ((V)(1D))).Put("sp", ((V)(2D))).Put("vx", ((V)(20D))).Put("vy", ((V)((-10D)))).Put("g", ((V)(70D))).Put("life", ((V)(800D))).Put("r", Arr(((V)(0.7)), ((V)(0.8)))).Put("col", Arr(((V)("#2a1a30")))).Put("kind", ((V)("seed"))).Put("out", ((V)(1D))).V).Put("sneeze", NewObj(8).Put("n", ((V)(9D))).Put("sp", ((V)(20D))).Put("vy", ((V)(2D))).Put("g", ((V)(18D))).Put("life", ((V)(620D))).Put("r", Arr(((V)(0.5)), ((V)(1D)))).Put("col", Arr(((V)("#d6f2fc")), ((V)("#ffffff")))).Put("kind", ((V)("dot"))).V).Put("note", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-11D)))).Put("g", ((V)((-2D)))).Put("life", ((V)(1400D))).Put("r", Arr(((V)(1D)), ((V)(1D)))).Put("col", Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6")))).Put("kind", ((V)("note"))).V).Put("sweat", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0D))).Put("vy", ((V)(2D))).Put("g", ((V)(20D))).Put("life", ((V)(900D))).Put("r", Arr(((V)(1.1)), ((V)(1.1)))).Put("col", Arr(((V)("#8fd3ff")))).Put("kind", ((V)("drop"))).V).Put("duck", NewObj(10).Put("n", ((V)(1D))).Put("sp", ((V)(0D))).Put("vx", ((V)(2.2))).Put("vy", ((V)((-24D)))).Put("g", ((V)(120D))).Put("life", ((V)(3600D))).Put("r", Arr(((V)(1D)), ((V)(1.15)))).Put("kind", ((V)("duck"))).Put("out", ((V)(1D))).Put("hop", ((V)(1D))).V).Put("dust", NewObj(8).Put("n", ((V)(3D))).Put("sp", ((V)(8D))).Put("vy", ((V)((-2D)))).Put("g", ((V)(5D))).Put("life", ((V)(1500D))).Put("r", Arr(((V)(0.35)), ((V)(0.75)))).Put("col", Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff")))).Put("kind", ((V)("dot"))).V).Put("sprinkle", NewObj(8).Put("n", ((V)(4D))).Put("sp", ((V)(22D))).Put("vy", ((V)((-22D)))).Put("g", ((V)(90D))).Put("life", ((V)(950D))).Put("r", Arr(((V)(0.7)), ((V)(0.9)))).Put("col", Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6")))).Put("kind", ((V)("seed"))).V).Put("salt", NewObj(8).Put("n", ((V)(3D))).Put("sp", ((V)(10D))).Put("vy", ((V)(2D))).Put("g", ((V)(70D))).Put("life", ((V)(900D))).Put("r", Arr(((V)(0.45)), ((V)(0.75)))).Put("col", Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6")))).Put("kind", ((V)("dot"))).V).Put("ketchup", NewObj(8).Put("n", ((V)(3D))).Put("sp", ((V)(14D))).Put("vy", ((V)((-15D)))).Put("g", ((V)(90D))).Put("life", ((V)(800D))).Put("r", Arr(((V)(0.9)), ((V)(1.4)))).Put("col", Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c")))).Put("kind", ((V)("drop"))).V).Put("coffee", NewObj(8).Put("n", ((V)(4D))).Put("sp", ((V)(18D))).Put("vy", ((V)((-20D)))).Put("g", ((V)(90D))).Put("life", ((V)(800D))).Put("r", Arr(((V)(0.8)), ((V)(1.3)))).Put("col", Arr(((V)("#8a5a3a")), ((V)("#b07a52")))).Put("kind", ((V)("drop"))).V).Put("gust", NewObj(10).Put("n", ((V)(1D))).Put("sp", ((V)(3D))).Put("vx", ((V)(26D))).Put("vy", ((V)((-3D)))).Put("g", ((V)(0D))).Put("life", ((V)(1000D))).Put("r", Arr(((V)(0.9)), ((V)(1.4)))).Put("col", Arr(((V)("#9ad8cc")), ((V)("#7cc8ff")))).Put("kind", ((V)("wisp"))).Put("out", ((V)(1D))).V).V;
DUCK_54 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_55 = Fn((V _arrowThis6400, int _argc6390, V x_6396, V y_6397, V r_6398, V op_6399, V[] _rest6391) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H378(ToNum(x_6396))).S("\" cy=\"").N(H378(ToNum(y_6397))).S("\" r=\"").N(H378(ToNum(r_6398))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H378(ToNum(op_6399))).S("\"/><circle cx=\"").N(H378((ToNum(x_6396) - (ToNum(r_6398) * 0.35)))).S("\" cy=\"").N(H378((ToNum(y_6397) - (ToNum(r_6398) * 0.38)))).S("\" r=\"").N(H378((ToNum(r_6398) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H378(ToNum(op_6399))).S("\"/>").End()));
}, 4, "", true);
blinkC_58 = Fn((V _arrowThis6408, int _argc6401, V t_6407, V _a6404, V _a6405, V _a6406, V[] _rest6402) => {
return (LtN(t_6407, 0D) ? ((V)(0D)) : (LtN(t_6407, 75D) ? InvokeC(EZ_18, "i", ref _ic[3621], ((V)((ToNum(t_6407) / 75D)))) : ((V)((LtN(t_6407, 105D) ? 1D : (LtN(t_6407, 240D) ? (1D - ToNum(InvokeC(EZ_18, "o", ref _ic[3622], ((V)(((ToNum(t_6407) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_61 = NewObj(3).Put("sleep", Fn((V _self6409, int _argc6410, V I_6416, V t_6417, V _a6414, V _a6415, V[] _rest6411) => {
JsStrBuf h_6418 = null;
V x0_6419 = default;
V y0_6420 = default;
if (_self6409.IsNullish) _self6409 = GlobalV;
if ((LtN(t_6417, 2900D) || GtN(t_6417, 8150D))) {
return ((V)(""));
}
h_6418 = JsStrBuf.Local("");
{ V _t6421 = GetC(I_6416, "topW", ref _ic[3623]);
{ V _t6422 = ListOf(_t6421);
{ V _t6423 = GetIdx(_t6422, 0D);
x0_6419 = _t6423; }
{ V _t6424 = GetIdx(_t6422, 1D);
y0_6420 = _t6424; }
} }
{
double i_6425 = 0;
i_6425 = 0D;
while (true) {
if (!((i_6425 < 3D))) break;
double u_6427 = 0;
V x_6428 = default;
double y_6429 = 0;
u_6427 = ((((ToNum(t_6417) - 2900D) / 2600D) + (i_6425 / 3D)) % 1D);
x_6428 = Add(Add(Add(x0_6419, ((V)(16D))), ((V)((u_6427 * 14D)))), ((V)((FdLibm.Sin((u_6427 * TAU_12)) * 2D))));
y_6429 = (ToNum(Add(y0_6420, ((V)(4D)))) - (u_6427 * 22D));
h_6418.S("<text x=\"").N(H378(ToNum(x_6428))).S("\" y=\"").N(H378(y_6429)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H378((5D + (u_6427 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H378(FdLibm.Sin((System.Math.PI * u_6427)))).S("\">z</text>");
i_6425++;
}
}
return ((V)(h_6418.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self6430, int _argc6431, V I_6437, V t_6438, V _a6435, V _a6436, V[] _rest6432) => {
JsStrBuf h_6439 = null;
if (_self6430.IsNullish) _self6430 = GlobalV;
h_6439 = JsStrBuf.Local("");
{
double i_6440 = 0;
i_6440 = 0D;
while (true) {
if (!((i_6440 < 8D))) break;
double a_6442 = 0;
double u_6443 = 0;
double r_6444 = 0;
a_6442 = (((i_6440 / 8D) * TAU_12) + (i_6440 * 0.7));
u_6443 = (((ToNum(t_6438) / 900D) + (i_6440 / 8D)) % 1D);
r_6444 = (36D * (0.55 + (0.45 * u_6443)));
h_6439.S("<path d=\"").V(Call(star4_33, V.Undef, ((V)((50D + (FdLibm.Cos(a_6442) * r_6444)))), ((V)((52D + ((FdLibm.Sin(a_6442) * r_6444) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_6443)))))))).S("\" fill=\"").S((NumTruthy((i_6440 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H378(FdLibm.Sin((System.Math.PI * u_6443)))).S("\"/>");
i_6440++;
}
}
return ((V)(h_6439.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self6445, int _argc6446, V I_6452, V t_6453, V _a6450, V _a6451, V[] _rest6447) => {
double u_6454 = 0;
V x0_6455 = default;
V y0_6456 = default;
double a_6457 = 0;
JsStrBuf h_6458 = null;
if (_self6445.IsNullish) _self6445 = GlobalV;
u_6454 = H374(((ToNum(t_6453) - 300D) / 700D), 0D, 1D);
if (((u_6454 <= 0D) || (u_6454 >= 1D))) {
return ((V)(""));
}
{ V _t6459 = GetC(I_6452, "topW", ref _ic[3624]);
{ V _t6460 = ListOf(_t6459);
{ V _t6461 = GetIdx(_t6460, 0D);
x0_6455 = _t6461; }
{ V _t6462 = GetIdx(_t6460, 1D);
y0_6456 = _t6462; }
} }
a_6457 = FdLibm.Sin((System.Math.PI * u_6454));
h_6458 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _ic[3625], Fn((V _arrowThis6470, int _argc6463, V d_6469, V _a6466, V _a6467, V _a6468, V[] _rest6464) => {
double r_6471 = 0;
double s_6472 = 0;
V x1_6473 = default;
double y1_6474 = 0;
V x2_6475 = default;
double y2_6476 = 0;
r_6471 = (ToNum(d_6469) * D2R_11);
s_6472 = (6D + (u_6454 * 4D));
x1_6473 = Add(x0_6455, ((V)((FdLibm.Sin(r_6471) * s_6472))));
y1_6474 = ((ToNum(y0_6456) - 3D) - (FdLibm.Cos(r_6471) * s_6472));
x2_6475 = Add(x0_6455, ((V)((FdLibm.Sin(r_6471) * (s_6472 + 5D)))));
y2_6476 = ((ToNum(y0_6456) - 3D) - (FdLibm.Cos(r_6471) * (s_6472 + 5D)));
h_6458.S("<path d=\"M").N(H378(ToNum(x1_6473))).S(" ").N(H378(y1_6474)).S(" L").N(H378(ToNum(x2_6475))).S(" ").N(H378(y2_6476)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H378(a_6457)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_6458.Str));
return default;
}, 2, "surprised", false)).V;
ALL_65 = New(G("Set"));
raf_66 = ((V)(0D));
last_67 = ((V)(0D));
UID_68 = 0D;
kick_70 = Fn((V _arrowThis6483, int _argc6477, V _a6479, V _a6480, V _a6481, V _a6482, V[] _rest6478) => {
if (!(Truthy(raf_66))) {
last_67 = ((V)(0D));
raf_66 = Call(G("requestAnimationFrame"), V.Undef, loop_69);
}
return default;
}, 0, "", true);
Call(G("setInterval"), V.Undef, Fn((V _arrowThis6500, int _argc6494, V _a6496, V _a6497, V _a6498, V _a6499, V[] _rest6495) => {
V n_6491 = default;
n_6491 = InvokeC(G("performance"), "now", ref _ic[3628]);
if (Truthy((GetC(ALL_65, "size", ref _ic[3629]) is var _t6501 && !Truthy(_t6501) ? _t6501 : (((ToNum(n_6491) - ToNum(last_67)) > 80D) ? V.True : V.False)))) {
V r_6493 = default;
r_6493 = raf_66;
raf_66 = ((V)(0D));
if (Truthy(r_6493)) {
Call(G("cancelAnimationFrame"), V.Undef, r_6493);
}
Call(loop_69, V.Undef, n_6491);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_71 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_72 = NewObj(4).Put("body", Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6))))).Put("footL", Arr(Arr(((V)("body")), ((V)(0.45))))).Put("footR", Arr(Arr(((V)("body")), ((V)(0.45))))).Put("tail", Arr(Arr(((V)("body")), ((V)(0.6))))).V;
LRECT_73 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_74 = NewObj(7).Put("dir", Arr(((V)(0.75)), ((V)(0.55)))).Put("sh", ((V)(0.5))).Put("rim", ((V)(0.42))).Put("rimC", ((V)("#fff4dc"))).Put("line", ((V)(1.05))).Put("cast", ((V)(0D))).Put("contact", ((V)(1D))).V;
MODES_75 = NewObj(4).Put("1", NewObj(1).Put("line", ((V)(0D))).V).Put("2", NewObj(2).Put("line", ((V)(0.7))).Put("lineC", ((V)("#4a3a2e"))).V).Put("3", NewObj(2).Put("line", ((V)(1.05))).Put("lineC", ((V)("#4a3a2e"))).V).Put("4", NewObj(2).Put("line", ((V)(1.05))).Put("lineC", V.Null).V).V;
LOOK_76 = 4D;
rgbP_77 = FnTup((V _arrowThis6509, int _argc6502, V c_6508, V _a6505, V _a6506, V _a6507, V[] _rest6503) => {
V m_6510 = default;
V h_6511 = default;
V x_6512 = default;
m_6510 = InvokeC(((V)(ToStrS((c_6508 is var _t6513 && Truthy(_t6513) ? _t6513 : ((V)("")))))), "match", ref _ic[3630], NewRegExp(RX12, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_6510)) {
return new Tup(((V)(ToNum(GetIdx(m_6510, 1D)))), ((V)(ToNum(GetIdx(m_6510, 2D)))), ((V)(ToNum(GetIdx(m_6510, 3D)))));
}
h_6511 = InvokeC(((V)(ToStrS((c_6508 is var _t6514 && Truthy(_t6514) ? _t6514 : ((V)("")))))), "match", ref _ic[3631], NewRegExp(RX13, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_6511))) {
return Tup.Of(V.Null);
}
x_6512 = GetIdx(h_6511, 1D);
if (SEqN(GetC(x_6512, "length", ref _ic[3632]), 3D)) {
x_6512 = InvokeC(x_6512, "replace", ref _ic[3633], NewRegExp(RX14, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _ic[3635], Fn((V _arrowThis6522, int _argc6515, V i_6521, V _a6518, V _a6519, V _a6520, V[] _rest6516) => {
return ((V)(ParseInt(InvokeC(x_6512, "slice", ref _ic[3634], i_6521, Add(i_6521, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_81 = Fn((V _arrowThis6530, int _argc6523, V c_6529, V _a6526, V _a6527, V _a6528, V[] _rest6524) => {
V h_6531 = default;
V s_6532 = default;
V l_6533 = default;
{ Tup _t6534 = CallT(hsl_79, V.Undef, c_6529).Listed();
h_6531 = _t6534.Get(0);
s_6532 = _t6534.Get(1);
l_6533 = _t6534.Get(2);
}
if (LtN(s_6532, 0.1)) {
h_6531 = (LtN(s_6532, 0.03) ? ((V)(0.08)) : h_6531);
s_6532 = ((V)(0.22));
}
return Call(hex_80, V.Undef, Arr(h_6531, ((V)(Min(1D, ((ToNum(s_6532) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_6533) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_82 = Fn((V _arrowThis6542, int _argc6535, V c_6541, V _a6538, V _a6539, V _a6540, V[] _rest6536) => {
V h_6543 = default;
V s_6544 = default;
V l_6545 = default;
{ Tup _t6546 = CallT(hsl_79, V.Undef, c_6541).Listed();
h_6543 = _t6546.Get(0);
s_6544 = _t6546.Get(1);
l_6545 = _t6546.Get(2);
}
return Call(hex_80, V.Undef, Arr(h_6543, ((V)(Min(1D, ((ToNum(s_6544) * 1.05) + 0.05)))), ((V)((ToNum(l_6545) * 0.55)))));
return default;
}, 1, "", true);
mixHex_83 = Fn((V _arrowThis6556, int _argc6547, V a_6553, V b_6554, V t_6555, V _a6552, V[] _rest6548) => {
V A_6557 = default;
V B_6558 = default;
A_6557 = Call(rgbP_77, V.Undef, a_6553);
B_6558 = Call(rgbP_77, V.Undef, b_6554);
return Call(hex_80, V.Undef, Call(hsl_79, V.Undef, InvokeC(A_6557, "map", ref _ic[3636], Fn((V _arrowThis6567, int _argc6559, V v_6565, V i_6566, V _a6563, V _a6564, V[] _rest6560) => {
return Add(v_6565, ((V)(((ToNum(GetK(B_6558, i_6566)) - ToNum(v_6565)) * ToNum(t_6555)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_85 = New(G("Map"));
SVGNS_90 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_96 = Arr();
FIDK_97 = NewObj(0).V;
PRESS_98 = NewObj(0).V;
REL_99 = NewObj(0).V;
Set(G("window"), "RiveRig", NewObj(24).Put("v", ((V)(2D))).Put("setLook", Fn((V _arrowThis6575, int _argc6568, V m_6574, V _a6571, V _a6572, V _a6573, V[] _rest6569) => {
LOOK_76 = (SEq(m_6574, (true ? V.True : V.False)) ? 4D : (SEq(m_6574, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_6574)) | ToInt32(0D)))))));
InvokeC(ALL_65, "forEach", ref _ic[3638], Fn((V _arrowThis6583, int _argc6576, V I_6582, V _a6579, V _a6580, V _a6581, V[] _rest6577) => {
Call(applyLook_86, V.Undef, I_6582);
try {
Call(tick_59, V.Undef, I_6582, InvokeC(G("performance"), "now", ref _ic[3637]), ((V)(0.016)));
} catch (System.Exception _ex6584) {
V e_6585 = default;
e_6585 = Caught(_ex6584);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true)).Put("look", Fn((V _arrowThis6592, int _argc6586, V _a6588, V _a6589, V _a6590, V _a6591, V[] _rest6587) => {
return ((V)(LOOK_76));
}, 0, "look", true)).Put("lineOf", lineOf_81).Put("HYAW", HYAW_41).Put("SOFT", SOFT_42).Put("DEFS", DEFS_34).Put("mount", mount_95).Put("STATES", STATES_38).Put("REST", REST_35).Put("FIDGETS", FIDGETS_96).Put("FIDK", FIDK_97).Put("PRESS", PRESS_98).Put("REL", REL_99).Put("PRE", PRE_49).Put("EZ", EZ_18).Put("kv", kv_19).Put("r2", r2_14).Put("star4", star4_33).Put("clamp", clamp_13).Put("SM", SM_16).Put("add", Fn((V _arrowThis6600, int _argc6593, V o_6599, V _a6596, V _a6597, V _a6598, V[] _rest6594) => {
return Object_assign(STATES_38, o_6599);
}, 1, "add", true)).Put("emit", emit_51).Put("tick1", Fn((V _arrowThis6608, int _argc6601, V I_6607, V _a6604, V _a6605, V _a6606, V[] _rest6602) => {
try {
Call(tick_59, V.Undef, I_6607, InvokeC(G("performance"), "now", ref _ic[3639]), ((V)(0.016)));
} catch (System.Exception _ex6609) {
V e_6610 = default;
e_6610 = Caught(_ex6609);
if (!(Truthy(GetC(I_6607, "err", ref _ic[3640])))) {
Set(I_6607, "err", ((V)(1D)));
InvokeC(G("console"), "error", ref _ic[3641], ((V)("RiveRig")), e_6610);
}
}
return default;
}, 1, "tick1", true)).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
