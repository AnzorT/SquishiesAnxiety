// hop-stage.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_hop_stage_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
        // sm (hop-stage.js:24), called directly
        static double H152(double t_132) { return ((t_132 * t_132) * (3D - (2D * t_132))); }
        // clamp (hop-stage.js:12), called directly
        static double H340(double v_343, double a_341, double b_342) { return Max(a_341, Min(b_342, v_343)); }
        // SM (hop-stage.js:13), called directly
        static double H402(double x_403) { x_403 = H340(x_403, 0D, 1D); return ((x_403 * x_403) * (3D - (2D * x_403))); }
        // lerp (hop-stage.js:12), called directly
        static double H404(double a_405, double b_406, double t_407) { return (a_405 + ((b_406 - a_405) * t_407)); }
        // parab (hop-stage.js:16), called directly
        static double H421(double u_422) { return (((u_422 <= 0D) || (u_422 >= 1D)) ? 0D : ((4D * u_422) * (1D - u_422))); }
        static readonly IC[] _ic = new IC[449];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V d_9 = default;
V old_10 = default;
V b_11 = default;
V hid_12 = default;
V W_13 = default;
if (_self1.IsNullish) _self1 = GlobalV;
d_9 = GetC(G_8, "document", ref _ic[0]);
old_10 = InvokeC(d_9, "getElementById", ref _ic[1], ((V)("board")));
if (Truthy(old_10)) {
InvokeC(old_10, "removeAttribute", ref _ic[2], ((V)("id")));
}
b_11 = InvokeC(d_9, "createElement", ref _ic[3], ((V)("div")));
InvokeC(b_11, "setAttribute", ref _ic[4], ((V)("id")), ((V)("board")));
InvokeC(GetC(d_9, "body", ref _ic[5]), "appendChild", ref _ic[6], b_11);
hid_12 = GetC(G_8, "__cssHidden", ref _ic[7]);
Set(G_8, "__cssHidden", Fn((V _self14, int _argc15, V el_21, V _a18, V _a19, V _a20, V[] _rest16) => {
V p_22 = default;
if (_self14.IsNullish) _self14 = GlobalV;
if ((SEqS(GetC(el_21, "localName", ref _ic[8]), "ellipse") && SEqS(InvokeC(el_21, "getAttribute", ref _ic[9], ((V)("fill"))), "#6a1b9a"))) {
{
p_22 = GetC(el_21, "parentNode", ref _ic[10]);
while (true) {
if (!(Truthy(p_22))) break;
if (SEq(p_22, b_11)) {
return (true ? V.True : V.False);
}
p_22 = GetC(p_22, "parentNode", ref _ic[11]);
}
}
}
return (Truthy(hid_12) ? Call(hid_12, V.Undef, el_21) : (false ? V.True : V.False));
return default;
}, 1, "", false));
W_13 = Object_create(G_8);
Set(W_13, "innerWidth", ((V)(400D)));
Set(W_13, "innerHeight", ((V)(300D)));
Set(W_13, "__rigPause", Fn((V _self24, int _argc25, V _a27, V _a28, V _a29, V _a30, V[] _rest26) => {
if (_self24.IsNullish) _self24 = GlobalV;

return default;
}, 0, "", false));
Set((GetC(G_8, "__stages", ref _ic[12]) is var _t31 && Truthy(_t31) ? _t31 : Set(G_8, "__stages", NewObj(0).V)), "hop", NewObj(2).Put("win", W_13).Put("board", b_11).V);
Call(Fn((V _self32, int _argc33, V window_39, V _a36, V _a37, V _a38, V[] _rest34) => {
if (_self32.IsNullish) _self32 = GlobalV;
Call(Fn((V _self40, int _argc41, V _a43, V _a44, V _a45, V _a46, V[] _rest42) => {
V post_47 = default;
V board_48 = default;
V clamp_49 = default;
V lerp_50 = default;
V SM_51 = default;
V kv_52 = default;
V parab_53 = default;
V FAB_54 = default;
V fabric_55 = default;
V isGrain_56 = default;
V bakeGrain_57 = default;
V addStates_58 = default;
V C_59 = default;
V origin_60 = default;
V castTag_61 = default;
V mount_62 = default;
V unmount_63 = default;
V measure_64 = default;
V ready_65 = default;
double SH_O_66 = 0;
V draw_67 = default;
V start_68 = default;
V stopMoves_69 = default;
V toU_70 = default;
double WIND_71 = 0;
double SPRING_72 = 0;
double END_SQ_73 = 0;
double END_ARMS_74 = 0;
V leg_75 = default;
V land_76 = default;
V faceTo_77 = default;
V DIRS_78 = default;
V api_79 = default;
V hearts_80 = default;
V burst_81 = default;
V running_82 = default;
V frame_83 = default;
V kick_84 = default;
V castRaw_85 = default;
V boot_86 = default;
if (_self40.IsNullish) _self40 = GlobalV;
fabric_55 = Fn((V _self87, int _argc88, V _a90, V _a91, V _a92, V _a93, V[] _rest89) => {
if (_self87.IsNullish) _self87 = GlobalV;
if (!SEq(FAB_54, V.Null)) {
return FAB_54;
}
FAB_54 = ((V)(""));
try {
double S_94 = 0;
V cv_95 = default;
V x_96 = default;
V im_97 = default;
double sd_98 = 0;
V rnd_99 = default;
V oct_100 = default;
V o1_101 = default;
V o2_102 = default;
double B_103 = 0;
V cb_104 = default;
V xb_105 = default;
S_94 = 128D;
cv_95 = InvokeC(G("document"), "createElement", ref _ic[13], ((V)("canvas")));
Set(cv_95, "width", Set(cv_95, "height", ((V)(S_94))));
x_96 = InvokeC(cv_95, "getContext", ref _ic[14], ((V)("2d")));
im_97 = InvokeC(x_96, "createImageData", ref _ic[15], ((V)(S_94)), ((V)(S_94)));
sd_98 = 7D;
rnd_99 = Fn((V _arrowThis112, int _argc106, V _a108, V _a109, V _a110, V _a111, V[] _rest107) => {
return ((V)(((sd_98 = ((sd_98 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_100 = Fn((V _arrowThis120, int _argc113, V n_119, V _a116, V _a117, V _a118, V[] _rest114) => {
V g_121 = default;
double c_122 = 0;
V sm_123 = default;
g_121 = Arr();
{
double i_124 = 0;
i_124 = 0D;
while (true) {
if (!((i_124 < (ToNum(n_119) * ToNum(n_119))))) break;
InvokeC(g_121, "push", ref _ic[16], Call(rnd_99, V.Undef));
i_124++;
}
}
c_122 = (S_94 / ToNum(n_119));
sm_123 = Fn((V _arrowThis133, int _argc126, V t_132, V _a129, V _a130, V _a131, V[] _rest127) => {
return ((V)(((ToNum(t_132) * ToNum(t_132)) * (3D - (2D * ToNum(t_132))))));
}, 1, "", true);
return Fn((V _arrowThis142, int _argc134, V px_140, V py_141, V _a138, V _a139, V[] _rest135) => {
double gx_143 = 0;
double gy_144 = 0;
double x0_145 = 0;
double y0_146 = 0;
double fx_147 = 0;
double fy_148 = 0;
V a_149 = default;
V t_150 = default;
V b_151 = default;
gx_143 = (ToNum(px_140) / c_122);
gy_144 = (ToNum(py_141) / c_122);
x0_145 = System.Math.Floor(gx_143);
y0_146 = System.Math.Floor(gy_144);
fx_147 = H152((gx_143 - x0_145));
fy_148 = H152((gy_144 - y0_146));
a_149 = Fn((V _arrowThis161, int _argc153, V i_159, V j_160, V _a157, V _a158, V[] _rest154) => {
return GetIdx(g_121, (((ToNum(Add(((V)((ToNum(j_160) % ToNum(n_119)))), n_119)) % ToNum(n_119)) * ToNum(n_119)) + (ToNum(Add(((V)((ToNum(i_159) % ToNum(n_119)))), n_119)) % ToNum(n_119))));
}, 2, "", true);
t_150 = Add(Call(a_149, V.Undef, ((V)(x0_145)), ((V)(y0_146))), ((V)(((ToNum(Call(a_149, V.Undef, ((V)((x0_145 + 1D))), ((V)(y0_146)))) - ToNum(Call(a_149, V.Undef, ((V)(x0_145)), ((V)(y0_146))))) * fx_147))));
b_151 = Add(Call(a_149, V.Undef, ((V)(x0_145)), ((V)((y0_146 + 1D)))), ((V)(((ToNum(Call(a_149, V.Undef, ((V)((x0_145 + 1D))), ((V)((y0_146 + 1D))))) - ToNum(Call(a_149, V.Undef, ((V)(x0_145)), ((V)((y0_146 + 1D)))))) * fx_147))));
return Add(t_150, ((V)(((ToNum(b_151) - ToNum(t_150)) * fy_148))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_101 = Call(oct_100, V.Undef, ((V)(32D)));
o2_102 = Call(oct_100, V.Undef, ((V)(64D)));
{
double y_162 = 0;
y_162 = 0D;
while (true) {
if (!((y_162 < S_94))) break;
{
double X_164 = 0;
X_164 = 0D;
while (true) {
if (!((X_164 < S_94))) break;
double v_166 = 0;
double k_167 = 0;
v_166 = (ToNum(Add(Call(o1_101, V.Undef, ((V)(X_164)), ((V)(y_162))), Call(o2_102, V.Undef, ((V)(X_164)), ((V)(y_162))))) / 2D);
k_167 = (((y_162 * S_94) + X_164) * 4D);
SetIdx(GetC(im_97, "data", ref _ic[17]), (k_167 + 3D), ((V)(Round(((0.2 * 255D) * v_166)))));
X_164++;
}
}
y_162++;
}
}
InvokeC(x_96, "putImageData", ref _ic[18], im_97, ((V)(0D)), ((V)(0D)));
B_103 = 1024D;
cb_104 = InvokeC(G("document"), "createElement", ref _ic[19], ((V)("canvas")));
Set(cb_104, "width", Set(cb_104, "height", ((V)(B_103))));
xb_105 = InvokeC(cb_104, "getContext", ref _ic[20], ((V)("2d")));
Set(xb_105, "fillStyle", InvokeC(xb_105, "createPattern", ref _ic[21], cv_95, ((V)("repeat"))));
InvokeC(xb_105, "fillRect", ref _ic[22], ((V)(0D)), ((V)(0D)), ((V)(B_103)), ((V)(B_103)));
FAB_54 = InvokeC(cb_104, "toDataURL", ref _ic[23], ((V)("image/png")));
} catch (System.Exception _ex168) {
V e_169 = default;
e_169 = Caught(_ex168);
FAB_54 = ((V)(""));
}
return FAB_54;
return default;
}, 0, "fabric", false);
bakeGrain_57 = Fn((V _self170, int _argc171, V svg_177, V _a174, V _a175, V _a176, V[] _rest172) => {
V els_178 = default;
V id_179 = default;
V f_180 = default;
V t_181 = default;
V im_182 = default;
V cm_183 = default;
V top_184 = default;
if (_self170.IsNullish) _self170 = GlobalV;
if ((!(Truthy(svg_177)) || !(Truthy(Call(fabric_55, V.Undef))))) {
return default;
}
els_178 = InvokeC(new ArrBuilder().Spread(InvokeC(svg_177, "querySelectorAll", ref _ic[27], ((V)("[filter]")))).V, "filter", ref _ic[28], Fn((V _arrowThis192, int _argc185, V e_191, V _a188, V _a189, V _a190, V[] _rest186) => {
V id_193 = default;
id_193 = GetIdx((InvokeC(InvokeC(e_191, "getAttribute", ref _ic[24], ((V)("filter"))), "match", ref _ic[25], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")) is var _t194 && Truthy(_t194) ? _t194 : Arr()), 1D);
return (id_193 is var _t195 && !Truthy(_t195) ? _t195 : Call(isGrain_56, V.Undef, InvokeC(svg_177, "getElementById", ref _ic[26], id_193)));
return default;
}, 1, "", true));
if (!(Truthy(GetC(els_178, "length", ref _ic[29])))) {
return default;
}
id_179 = GetIdx(InvokeC(InvokeC(GetIdx(els_178, 0D), "getAttribute", ref _ic[30], ((V)("filter"))), "match", ref _ic[31], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")), 1D);
f_180 = InvokeC(svg_177, "getElementById", ref _ic[32], id_179);
t_181 = InvokeC(f_180, "querySelector", ref _ic[33], ((V)("feTurbulence")));
im_182 = InvokeC(G("document"), "createElementNS", ref _ic[34], ((V)("http://www.w3.org/2000/svg")), ((V)("feImage")));
InvokeC(Arr(Arr(((V)("href")), FAB_54), Arr(((V)("x")), ((V)((-30D)))), Arr(((V)("y")), ((V)((-30D)))), Arr(((V)("width")), ((V)(160D))), Arr(((V)("height")), ((V)(160D))), Arr(((V)("preserveAspectRatio")), ((V)("none")))), "forEach", ref _ic[36], Fn((V _arrowThis207, int _argc196, V _a198, V _a199, V _a200, V _a201, V[] _rest197) => {
V a_204 = default;
V v_206 = default;
{ V _t202 = ListOf(_a198);
{ V _t203 = GetIdx(_t202, 0D);
a_204 = _t203; }
{ V _t205 = GetIdx(_t202, 1D);
v_206 = _t205; }
}
return InvokeC(im_182, "setAttribute", ref _ic[35], a_204, v_206);
}, 1, "", true));
cm_183 = GetC(t_181, "nextElementSibling", ref _ic[37]);
InvokeC(t_181, "replaceWith", ref _ic[38], im_182);
if (Truthy((cm_183 is var _t208 && !Truthy(_t208) ? _t208 : (SEqS(GetC(cm_183, "tagName", ref _ic[39]), "feColorMatrix") ? V.True : V.False)))) {
InvokeC(cm_183, "remove", ref _ic[40]);
}
top_184 = GetC(GetIdx(els_178, 0D), "parentNode", ref _ic[41]);
while ((!SEq(top_184, svg_177) && !(Truthy(InvokeC(els_178, "every", ref _ic[43], Fn((V _arrowThis216, int _argc209, V e_215, V _a212, V _a213, V _a214, V[] _rest210) => {
return InvokeC(top_184, "contains", ref _ic[42], e_215);
}, 1, "", true)))))) {
top_184 = GetC(top_184, "parentNode", ref _ic[44]);
}
if (SEq(top_184, svg_177)) {
InvokeC(els_178, "forEach", ref _ic[46], Fn((V _arrowThis224, int _argc217, V e_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return InvokeC(e_223, "setAttribute", ref _ic[45], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_179).S(")").End())));
}, 1, "", true));
return default;
}
InvokeC(els_178, "forEach", ref _ic[48], Fn((V _arrowThis232, int _argc225, V e_231, V _a228, V _a229, V _a230, V[] _rest226) => {
return InvokeC(e_231, "removeAttribute", ref _ic[47], ((V)("filter")));
}, 1, "", true));
InvokeC(top_184, "setAttribute", ref _ic[49], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_179).S(")").End())));
return default;
}, 1, "bakeGrain", false);
addStates_58 = Fn((V _self233, int _argc234, V _a236, V _a237, V _a238, V _a239, V[] _rest235) => {
V AR_240 = default;
V ER_241 = default;
if (_self233.IsNullish) _self233 = GlobalV;
AR_240 = Fn((V _arrowThis249, int _argc242, V K_248, V _a245, V _a246, V _a247, V[] _rest243) => {
return NewObj(2).Put("armL", K_248).Put("armR", K_248).V;
}, 1, "", true);
ER_241 = Fn((V _arrowThis257, int _argc250, V K_256, V _a253, V _a254, V _a255, V[] _rest251) => {
return NewObj(2).Put("earL", K_256).Put("earR", K_256).V;
}, 1, "", true);
Object_assign(GetC(GetC(window_39, "RiveRig", ref _ic[50]), "PRE", ref _ic[51]), NewObj(5).Put("hopSweat", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0D))).Put("vy", ((V)(6D))).Put("g", ((V)(34D))).Put("life", ((V)(950D))).Put("r", Arr(((V)(2.6)), ((V)(3D)))).Put("col", Arr(((V)("#8fd3ff")))).Put("kind", ((V)("drop"))).V).Put("hopDust", NewObj(8).Put("n", ((V)(7D))).Put("sp", ((V)(26D))).Put("vy", ((V)((-5D)))).Put("g", ((V)(10D))).Put("life", ((V)(620D))).Put("r", Arr(((V)(2D)), ((V)(3.6)))).Put("col", Arr(((V)("#ffffff")), ((V)("#fdf3ff")), ((V)("#efe4ff")))).Put("kind", ((V)("dot"))).V).Put("hopHeart", NewObj(7).Put("n", ((V)(1D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-16D)))).Put("g", ((V)((-3D)))).Put("life", ((V)(1200D))).Put("r", Arr(((V)(1.6)), ((V)(2D)))).Put("kind", ((V)("heart"))).V).Put("hopSpark", NewObj(8).Put("n", ((V)(6D))).Put("sp", ((V)(30D))).Put("vy", ((V)((-10D)))).Put("g", ((V)(0D))).Put("life", ((V)(700D))).Put("r", Arr(((V)(3.2)), ((V)(5D)))).Put("col", Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")))).Put("kind", ((V)("star"))).V).Put("hopPop", NewObj(7).Put("n", ((V)(6D))).Put("sp", ((V)(30D))).Put("vy", ((V)((-6D)))).Put("g", ((V)((-4D)))).Put("life", ((V)(560D))).Put("r", Arr(((V)(2.2)), ((V)(3.8)))).Put("kind", ((V)("bubble"))).V).V);
InvokeC(GetC(window_39, "RiveRig", ref _ic[52]), "add", ref _ic[53], NewObj(6).Put("hopSad", NewObj(3).Put("loop", ((V)(2400D))).Put("blend", ((V)(220D))).Put("k", NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.14))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.55)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.55))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.7))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_241, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).Spread(Call(AR_240, V.Undef, Arr(Arr(((V)(0D)), ((V)((-14D))))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-2.4))), ((V)("s"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(1800D)), ((V)(2.4)), ((V)("s"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("s"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-3D))), ((V)("s"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(1800D)), ((V)(3D)), ((V)("s"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("s"))))).V).V).Put("hopSadLook", NewObj(4).Put("dur", ((V)(850D))).Put("blend", ((V)(160D))).Put("next", ((V)("hopSad"))).Put("k", NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.14)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.45))), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.5)), ((V)("io"))))).Spread(Call(ER_241, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-18D))), ((V)("o")))))).Spread(Call(AR_240, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-14D))), ((V)("o")))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.95))), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.95)))), Arr(((V)(610D)), ((V)(0.95)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.95))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(480D)), ((V)((-1D)))), Arr(((V)(580D)), ((V)(1D)), ((V)("io"))), Arr(((V)(760D)), ((V)(1D))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))))).V).V).Put("hopPerk", NewObj(3).Put("dur", ((V)(320D))).Put("blend", ((V)(90D))).Put("k", NewObj(4).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.08))), Arr(((V)(90D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(200D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(320D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(3D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0D)), ((V)("i"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(320D)), ((V)(0D))))).Spread(Call(ER_241, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(10D)), ((V)("o"))), Arr(((V)(320D)), ((V)(0D)), ((V)("io")))))).V).V).Put("hopGiggle", NewObj(3).Put("dur", ((V)(620D))).Put("blend", ((V)(90D))).Put("k", NewObj(6).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0.18)), ((V)("o"))), Arr(((V)(180D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(300D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(1D)), ((V)("o"))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(620D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(1D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(1D))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(620D)), ((V)(0D))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(260D)), ((V)(6D)), ((V)("io"))), Arr(((V)(400D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_240, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(30D)), ((V)("o"))), Arr(((V)(400D)), ((V)(24D))), Arr(((V)(620D)), ((V)(0D)), ((V)("io")))))).V).V).Put("hopOops", NewObj(3).Put("dur", ((V)(560D))).Put("blend", ((V)(60D))).Put("k", NewObj(3).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(1D)), ((V)("o"))), Arr(((V)(380D)), ((V)(1D))), Arr(((V)(560D)), ((V)(0D)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(400D)), ((V)(0.8))), Arr(((V)(560D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_241, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(420D)), ((V)((-10D)))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))))).V).V).Put("hopJoy", NewObj(3).Put("dur", ((V)(2000D))).Put("blend", ((V)(80D))).Put("k", NewObj(5).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(18D)), ((V)("io"))), Arr(((V)(500D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(750D)), ((V)(18D)), ((V)("io"))), Arr(((V)(1000D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(1250D)), ((V)(18D)), ((V)("io"))), Arr(((V)(1500D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(1750D)), ((V)(12D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).V).V).V);
return default;
}, 0, "addStates", false);
mount_62 = Fn((V _self258, int _argc259, V c_265, V _a262, V _a263, V _a264, V[] _rest260) => {
if (_self258.IsNullish) _self258 = GlobalV;
Set(c_265, "sh", InvokeC(G("document"), "createElement", ref _ic[54], ((V)("div"))));
Set(GetC(c_265, "sh", ref _ic[55]), "className", ((V)("sh")));
Set(GetC(GetC(c_265, "sh", ref _ic[56]), "style", ref _ic[57]), "opacity", ((V)("0")));
InvokeC(board_48, "appendChild", ref _ic[59], GetC(c_265, "sh", ref _ic[58]));
Set(c_265, "el", InvokeC(G("document"), "createElement", ref _ic[60], ((V)("div"))));
Set(GetC(c_265, "el", ref _ic[61]), "className", ((V)("ch")));
Set(c_265, "inner", InvokeC(G("document"), "createElement", ref _ic[62], ((V)("div"))));
InvokeC(GetC(c_265, "el", ref _ic[64]), "appendChild", ref _ic[65], GetC(c_265, "inner", ref _ic[63]));
InvokeC(board_48, "appendChild", ref _ic[67], GetC(c_265, "el", ref _ic[66]));
Set(GetC(GetC(c_265, "el", ref _ic[68]), "style", ref _ic[69]), "opacity", ((V)("0")));
if (Truthy(GetC(window_39, "__rgI", ref _ic[70]))) {
DeleteK(GetC(window_39, "__rgI", ref _ic[71]), GetC(c_265, "key", ref _ic[72]));
}
Set(c_265, "ctrl", InvokeC(GetC(window_39, "RiveRig", ref _ic[75]), "mount", ref _ic[76], GetC(c_265, "inner", ref _ic[73]), GetC(c_265, "key", ref _ic[74]), NewObj(1).Put("fidgets", (false ? V.True : V.False)).V));
Set(c_265, "I", GetC(GetC(c_265, "ctrl", ref _ic[77]), "_I", ref _ic[78]));
Set(c_265, "t0", InvokeC(G("performance"), "now", ref _ic[79]));
return default;
}, 1, "mount", false);
unmount_63 = Fn((V _self266, int _argc267, V c_273, V _a270, V _a271, V _a272, V[] _rest268) => {
if (_self266.IsNullish) _self266 = GlobalV;
if (Truthy(GetC(c_273, "ctrl", ref _ic[80]))) {
InvokeC(GetC(c_273, "ctrl", ref _ic[81]), "destroy", ref _ic[82]);
}
if (Truthy(GetC(c_273, "el", ref _ic[83]))) {
InvokeC(GetC(c_273, "el", ref _ic[84]), "remove", ref _ic[85]);
}
if (Truthy(GetC(c_273, "sh", ref _ic[86]))) {
InvokeC(GetC(c_273, "sh", ref _ic[87]), "remove", ref _ic[88]);
}
Call(G("clearInterval"), V.Undef, GetC(c_273, "sweat", ref _ic[90]));
return default;
}, 1, "unmount", false);
measure_64 = Fn((V _self274, int _argc275, V c_281, V _a278, V _a279, V _a280, V[] _rest276) => {
V svg_282 = default;
V sh_283 = default;
V b_284 = default;
if (_self274.IsNullish) _self274 = GlobalV;
svg_282 = InvokeC(GetC(c_281, "inner", ref _ic[91]), "querySelector", ref _ic[92], ((V)("svg")));
if (!(Truthy(svg_282))) {
return V.Null;
}
sh_283 = new ArrBuilder().Spread(InvokeC(svg_282, "querySelectorAll", ref _ic[93], ((V)("ellipse[fill=\"#6a1b9a\"]")))).V;
InvokeC(sh_283, "forEach", ref _ic[95], Fn((V _arrowThis292, int _argc285, V e_291, V _a288, V _a289, V _a290, V[] _rest286) => {
return Set(GetC(e_291, "style", ref _ic[94]), "display", ((V)("none")));
}, 1, "", true));
b_284 = V.Null;
try {
b_284 = InvokeC(svg_282, "getBBox", ref _ic[96]);
} catch (System.Exception _ex293) {
V e_294 = default;
e_294 = Caught(_ex293);

}
InvokeC(sh_283, "forEach", ref _ic[98], Fn((V _arrowThis302, int _argc295, V e_301, V _a298, V _a299, V _a300, V[] _rest296) => {
return Set(GetC(e_301, "style", ref _ic[97]), "display", ((V)("")));
}, 1, "", true));
if ((!(Truthy(b_284)) || !(GtN(GetC(b_284, "width", ref _ic[99]), 1D)))) {
return V.Null;
}
return NewObj(4).Put("cx", Add(GetC(b_284, "x", ref _ic[100]), ((V)((ToNum(GetC(b_284, "width", ref _ic[101])) / 2D))))).Put("gy", Add(GetC(b_284, "y", ref _ic[102]), GetC(b_284, "height", ref _ic[103]))).Put("bw", GetC(b_284, "width", ref _ic[104])).Put("top", GetC(b_284, "y", ref _ic[105])).V;
return default;
}, 1, "measure", false);
ready_65 = Fn((V _self303, int _argc304, V c_310, V _a307, V _a308, V _a309, V[] _rest305) => {
V bb_311 = default;
if (_self303.IsNullish) _self303 = GlobalV;
if (Truthy(GetC(c_310, "bb", ref _ic[106]))) {
return (true ? V.True : V.False);
}
if (!(Truthy(GetC(c_310, "I", ref _ic[107])))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(GetC(c_310, "I", ref _ic[108]), "generic", ref _ic[109]) is var _t312 && !Truthy(_t312) ? _t312 : (!(Truthy(GetC(GetC(c_310, "I", ref _ic[110]), "ready", ref _ic[111]))) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
InvokeC(GetC(c_310, "ctrl", ref _ic[112]), "_pose", ref _ic[113], ((V)("idle")), ((V)(0D)));
bb_311 = Call(measure_64, V.Undef, c_310);
if (!(Truthy(bb_311))) {
return (false ? V.True : V.False);
}
Set(c_310, "bb", bb_311);
Call(bakeGrain_57, V.Undef, InvokeC(GetC(c_310, "inner", ref _ic[114]), "querySelector", ref _ic[115], ((V)("svg"))));
return (true ? V.True : V.False);
return default;
}, 1, "ready", false);
draw_67 = Fn((V _self313, int _argc314, V c_320, V now_321, V _a318, V _a319, V[] _rest315) => {
V m_322 = default;
double s_323 = 0;
double k_324 = 0;
V x_325 = default;
V y_326 = default;
double up_327 = 0;
V z_328 = default;
double o_329 = 0;
double bw_330 = 0;
double hi_331 = 0;
double w_332 = 0;
double h_333 = 0;
double f_334 = 0;
if (_self313.IsNullish) _self313 = GlobalV;
if ((!(Truthy(GetC(c_320, "bb", ref _ic[116]))) || !(Truthy(GetC(c_320, "el", ref _ic[117]))))) {
return default;
}
m_322 = (GetC(c_320, "cur", ref _ic[118]) is var _t335 && Truthy(_t335) ? _t335 : NewObj(0).V);
s_323 = ((ToNum(GetC(c_320, "s", ref _ic[119])) * ToNum((GetC(m_322, "k", ref _ic[121]).IsNullish ? ((V)(1D)) : GetC(m_322, "k", ref _ic[120])))) * ToNum((GetC(c_320, "k", ref _ic[123]).IsNullish ? ((V)(1D)) : GetC(c_320, "k", ref _ic[122]))));
k_324 = ((ToNum(GetC(c_320, "W", ref _ic[124])) * s_323) / ToNum(GetC(GetC(c_320, "bb", ref _ic[125]), "bw", ref _ic[126])));
x_325 = Add(GetC(c_320, "x", ref _ic[127]), (GetC(m_322, "dx", ref _ic[128]) is var _t336 && Truthy(_t336) ? _t336 : ((V)(0D))));
y_326 = Add(GetC(c_320, "y", ref _ic[129]), (GetC(m_322, "dy", ref _ic[130]) is var _t337 && Truthy(_t337) ? _t337 : ((V)(0D))));
up_327 = Max(0D, ToNum((GetC(m_322, "up", ref _ic[131]) is var _t338 && Truthy(_t338) ? _t338 : ((V)(0D)))));
Set(GetC(GetC(c_320, "el", ref _ic[139]), "style", ref _ic[140]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(x_325) - (ToNum(GetC(GetC(c_320, "bb", ref _ic[132]), "cx", ref _ic[133])) * k_324)))), "toFixed", ref _ic[134], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(y_326) - up_327) - (ToNum(GetC(GetC(c_320, "bb", ref _ic[135]), "gy", ref _ic[136])) * k_324)))), "toFixed", ref _ic[137], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(k_324)), "toFixed", ref _ic[138], ((V)(4D)))).S(")").End())));
z_328 = (!GetC(m_322, "z", ref _ic[143]).IsNullish ? GetC(m_322, "z", ref _ic[141]) : GetC(c_320, "z", ref _ic[142]));
Set(GetC(GetC(c_320, "el", ref _ic[144]), "style", ref _ic[145]), "zIndex", ((V)(ToStrS(z_328))));
o_329 = (ToNum(GetC(c_320, "o", ref _ic[146])) * ToNum((GetC(m_322, "o", ref _ic[148]).IsNullish ? ((V)(1D)) : GetC(m_322, "o", ref _ic[147]))));
Set(GetC(GetC(c_320, "el", ref _ic[149]), "style", ref _ic[150]), "opacity", ((V)(ToStrS(((V)((Round((o_329 * 100D)) / 100D)))))));
Set(c_320, "kNow", ((V)(k_324)));
bw_330 = (ToNum(GetC(c_320, "W", ref _ic[151])) * s_323);
hi_331 = (up_327 / bw_330);
w_332 = (((bw_330 * 0.94) * (1D + (H340(ToNum((GetC(c_320, "sqNow", ref _ic[152]) is var _t339 && Truthy(_t339) ? _t339 : ((V)(0D)))), (-0.45), 0.4) * 0.45))) * (1D - H340((hi_331 / 1.2), 0D, 0.6)));
h_333 = (w_332 * 0.2);
f_334 = ((1D - H340((hi_331 / 0.9), 0D, 1D)) * ToNum((GetC(m_322, "sh", ref _ic[154]).IsNullish ? ((V)(1D)) : GetC(m_322, "sh", ref _ic[153]))));
Set(GetC(GetC(c_320, "sh", ref _ic[159]), "style", ref _ic[160]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(x_325) - (w_332 / 2D)))), "toFixed", ref _ic[155], ((V)(2D)))).S("px,").V(InvokeC(((V)((ToNum(y_326) - (h_333 * 0.55)))), "toFixed", ref _ic[156], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((w_332 / 100D))), "toFixed", ref _ic[157], ((V)(4D)))).S(",").V(InvokeC(((V)((h_333 / 100D))), "toFixed", ref _ic[158], ((V)(4D)))).S(")").End())));
Set(GetC(GetC(c_320, "sh", ref _ic[161]), "style", ref _ic[162]), "zIndex", ((V)(ToStrS(((V)((ToNum(z_328) - 1D)))))));
Set(GetC(GetC(c_320, "sh", ref _ic[163]), "style", ref _ic[164]), "opacity", ((V)(ToStrS(((V)((Round((((o_329 * f_334) * SH_O_66) * 100D)) / 100D)))))));
return default;
}, 2, "draw", false);
start_68 = Fn((V _self344, int _argc345, V c_351, V mv_352, V _a349, V _a350, V[] _rest346) => {
if (_self344.IsNullish) _self344 = GlobalV;
Set(mv_352, "t0", Add(InvokeC(G("performance"), "now", ref _ic[165]), (GetC(mv_352, "delay", ref _ic[166]) is var _t353 && Truthy(_t353) ? _t353 : ((V)(0D)))));
InvokeC(GetC(c_351, "moves", ref _ic[167]), "push", ref _ic[168], mv_352);
Call(kick_84, V.Undef);
return mv_352;
return default;
}, 2, "start", false);
stopMoves_69 = Fn((V _self354, int _argc355, V c_361, V kind_362, V _a359, V _a360, V[] _rest356) => {
if (_self354.IsNullish) _self354 = GlobalV;
Set(c_361, "moves", InvokeC(GetC(c_361, "moves", ref _ic[170]), "filter", ref _ic[171], Fn((V _arrowThis370, int _argc363, V m_369, V _a366, V _a367, V _a368, V[] _rest364) => {
return ((Truthy(kind_362) ? !SEq(GetC(m_369, "kind", ref _ic[169]), kind_362) : false) ? V.True : V.False);
}, 1, "", true)));
return default;
}, 2, "stopMoves", false);
leg_75 = Fn((V _self371, int _argc372, V c_378, V L_379, V from_380, V dir_381, V[] _rest373) => {
V D_383 = default;
V go_384 = default;
V H_385 = default;
double g_386 = 0;
V dx_387 = default;
V dy_388 = default;
V ease_389 = default;
V crouch_390 = default;
V arms_391 = default;
V lean_392 = default;
V onDone_382 = default;
if (_self371.IsNullish) _self371 = GlobalV;
onDone_382 = (_argc372 > 4 ? _rest373[0] : V.Undef);
D_383 = GetC(L_379, "ms", ref _ic[172]);
go_384 = (!GetC(L_379, "go", ref _ic[175]).IsNullish ? GetC(L_379, "go", ref _ic[173]) : ((V)((Truthy(GetC(L_379, "boing", ref _ic[174])) ? SPRING_72 : WIND_71))));
H_385 = GetC(L_379, "h", ref _ic[176]);
g_386 = (ToNum(D_383) * ToNum(go_384));
dx_387 = (Truthy(GetK(DIRS_78, dir_381)) ? GetIdx(GetK(DIRS_78, dir_381), 0D) : ((V)(0D)));
dy_388 = (Truthy(GetK(DIRS_78, dir_381)) ? GetIdx(GetK(DIRS_78, dir_381), 1D) : ((V)(0D)));
ease_389 = Fn((V _arrowThis400, int _argc393, V u_399, V _a396, V _a397, V _a398, V[] _rest394) => {
double f_401 = 0;
f_401 = H340(((ToNum(u_399) - ToNum(go_384)) / (1D - ToNum(go_384))), 0D, 1D);
return ((V)(H404(f_401, H402(f_401), 0.35)));
return default;
}, 1, "", true);
crouch_390 = (Truthy(GetC(L_379, "boing", ref _ic[177])) ? Arr(Arr(((V)(0D)), ((V)(END_SQ_73))), Arr(((V)((g_386 * 0.5))), ((V)(0.3)), ((V)("o"))), Arr(((V)(g_386)), ((V)(0.24)), ((V)("io"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.08)))), ((V)((-0.34))), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.56))), ((V)((-0.05))), ((V)("io"))), Arr(((V)((ToNum(D_383) * 0.86))), ((V)((-0.16))), ((V)("io"))), Arr(D_383, ((V)(END_SQ_73)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_386 * 0.65))), ((V)(0.32)), ((V)("io"))), Arr(((V)(g_386)), ((V)(0.29)), ((V)("io"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.07)))), ((V)((-0.34))), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.62))), ((V)((-0.05))), ((V)("io"))), Arr(((V)((ToNum(D_383) * 0.88))), ((V)((-0.16))), ((V)("io"))), Arr(D_383, ((V)(END_SQ_73)), ((V)("io")))));
arms_391 = (Truthy(GetC(L_379, "boing", ref _ic[178])) ? Arr(Arr(((V)(0D)), ((V)(END_ARMS_74))), Arr(((V)((g_386 * 0.5))), ((V)((-12D))), ((V)("o"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.08)))), ((V)(50D)), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.75))), ((V)(30D)), ((V)("io"))), Arr(D_383, ((V)(END_ARMS_74)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_386 * 0.65))), ((V)((-24D))), ((V)("io"))), Arr(((V)(g_386)), ((V)((-22D))), ((V)("io"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.08)))), ((V)(52D)), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.72))), ((V)(30D)), ((V)("io"))), Arr(D_383, ((V)(END_ARMS_74)), ((V)("io")))));
lean_392 = (Truthy(GetC(L_379, "boing", ref _ic[179])) ? Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(g_386)), ((V)(0.6)), ((V)("io"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.1)))), ((V)(1D)), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.7))), ((V)(0.45)), ((V)("io"))), Arr(D_383, ((V)(0D)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_386 * 0.65))), ((V)((-0.6))), ((V)("io"))), Arr(((V)(g_386)), ((V)((-0.5))), ((V)("io"))), Arr(((V)((g_386 + (ToNum(D_383) * 0.1)))), ((V)(1D)), ((V)("o"))), Arr(((V)((ToNum(D_383) * 0.7))), ((V)(0.45)), ((V)("io"))), Arr(D_383, ((V)(0D)), ((V)("io")))));
return Call(start_68, V.Undef, c_378, NewObj(4).Put("kind", ((V)("hop"))).Put("dur", D_383).Put("run", Fn((V _self408, int _argc409, V c_415, V t_416, V _a413, V _a414, V[] _rest410) => {
double u_417 = 0;
V e_418 = default;
double air_419 = 0;
V ln_420 = default;
if (_self408.IsNullish) _self408 = GlobalV;
u_417 = H340((ToNum(t_416) / ToNum(D_383)), 0D, 1D);
e_418 = Call(ease_389, V.Undef, ((V)(u_417)));
Set(c_415, "x", Call(lerp_50, V.Undef, GetC(from_380, "x", ref _ic[182]), GetC(L_379, "x", ref _ic[183]), e_418));
Set(c_415, "y", Call(lerp_50, V.Undef, GetC(from_380, "y", ref _ic[186]), GetC(L_379, "y", ref _ic[187]), e_418));
Set(c_415, "s", Call(lerp_50, V.Undef, GetC(from_380, "s", ref _ic[190]), GetC(L_379, "s", ref _ic[191]), e_418));
air_419 = (H421(((u_417 - ToNum(go_384)) / (1D - ToNum(go_384)))) * (Truthy(GetC(L_379, "boing", ref _ic[192])) ? 1.15 : 1D));
ln_420 = Call(kv_52, V.Undef, lean_392, t_416);
return NewObj(3).Put("z", ((V)(Max(ToNum(GetC(from_380, "z", ref _ic[193])), ToNum(GetC(L_379, "z", ref _ic[194])))))).Put("up", ((V)((ToNum(H_385) * air_419)))).Put("ext", NewObj(7).Put("sq", Call(kv_52, V.Undef, crouch_390, t_416)).Put("armL", Call(kv_52, V.Undef, arms_391, t_416)).Put("armR", Call(kv_52, V.Undef, arms_391, t_416)).Put("tilt", ((V)(((ToNum(ln_420) * 11D) * ToNum(dx_387))))).Put("lean", ((V)(((ToNum(ln_420) * 3D) * ToNum(dx_387))))).Put("pitch", ((V)((((-ToNum(ln_420)) * 0.55) * ToNum(dy_388))))).Put("ly", ((V)(((ToNum(ln_420) * 0.7) * ToNum(dy_388))))).V).V;
return default;
}, 2, "run", false)).Put("done", onDone_382).V);
return default;
}, 5, "leg", false);
land_76 = Fn((V _self423, int _argc424, V c_430, V _a427, V _a428, V _a429, V[] _rest425) => {
double D_435 = 0;
V sq_436 = default;
V arms_437 = default;
V sq0_432 = default;
V arms0_434 = default;
if (_self423.IsNullish) _self423 = GlobalV;
{ V _t431 = _a427; if (_t431.IsUndef) _t431 = ((V)(END_SQ_73));
sq0_432 = _t431; }
{ V _t433 = _a428; if (_t433.IsUndef) _t433 = ((V)(END_ARMS_74));
arms0_434 = _t433; }
D_435 = 460D;
sq_436 = Arr(Arr(((V)(0D)), sq0_432), Arr(((V)(50D)), ((V)(0.34)), ((V)("o"))), Arr(((V)(150D)), ((V)((-0.14))), ((V)("io"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(D_435)), ((V)(0D)), ((V)("io"))));
arms_437 = Arr(Arr(((V)(0D)), arms0_434), Arr(((V)(60D)), ((V)((-22D))), ((V)("o"))), Arr(((V)(200D)), ((V)(10D)), ((V)("io"))), Arr(((V)(D_435)), ((V)(0D)), ((V)("io"))));
Call(stopMoves_69, V.Undef, c_430, ((V)("land")));
if (Truthy((GetC(c_430, "I", ref _ic[195]) is var _t438 && !Truthy(_t438) ? _t438 : GetC(c_430, "bb", ref _ic[196])))) {
Call(burst_81, V.Undef, c_430, ((V)("hopDust")), ((V)("feet")));
}
Call(start_68, V.Undef, c_430, NewObj(3).Put("kind", ((V)("land"))).Put("dur", ((V)(D_435))).Put("run", Fn((V _self439, int _argc440, V c_446, V t_447, V _a444, V _a445, V[] _rest441) => {
if (_self439.IsNullish) _self439 = GlobalV;
return NewObj(1).Put("ext", NewObj(3).Put("sq", Call(kv_52, V.Undef, sq_436, t_447)).Put("armL", Call(kv_52, V.Undef, arms_437, t_447)).Put("armR", Call(kv_52, V.Undef, arms_437, t_447)).V).V;
return default;
}, 2, "run", false)).V);
return default;
}, 3, "land", false);
faceTo_77 = Fn((V _self448, int _argc449, V c_455, V dir_456, V _a453, V _a454, V[] _rest450) => {
V to_457 = default;
V from_458 = default;
if (_self448.IsNullish) _self448 = GlobalV;
to_457 = (SEqN(dir_456, 1D) ? ((V)(0.55)) : (SEqN(dir_456, 3D) ? ((V)((-0.55))) : ((SEqN(dir_456, 0D) || SEqN(dir_456, 2D)) ? ((V)(0D)) : GetC(c_455, "face", ref _ic[197]))));
if (SEq(to_457, GetC(c_455, "face", ref _ic[198]))) {
return default;
}
from_458 = GetC(c_455, "face", ref _ic[199]);
Set(c_455, "face", to_457);
Call(stopMoves_69, V.Undef, c_455, ((V)("face")));
Call(start_68, V.Undef, c_455, NewObj(4).Put("kind", ((V)("face"))).Put("dur", ((V)(140D))).Put("keep", (true ? V.True : V.False)).Put("run", Fn((V _self459, int _argc460, V c_466, V t_467, V _a464, V _a465, V[] _rest461) => {
if (_self459.IsNullish) _self459 = GlobalV;
Set(c_466, "faceNow", Call(lerp_50, V.Undef, from_458, to_457, ((V)(H402((ToNum(t_467) / 140D))))));
return NewObj(0).V;
return default;
}, 2, "run", false)).V);
return default;
}, 2, "faceTo", false);
hearts_80 = Fn((V _self468, int _argc469, V c_475, V n_476, V every_477, V _a474, V[] _rest470) => {
if (_self468.IsNullish) _self468 = GlobalV;
{
double i_478 = 0;
i_478 = 0D;
while (true) {
if (!(Lt(((V)(i_478)), n_476))) break;
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis494, int _argc488, V _a490, V _a491, V _a492, V _a493, V[] _rest489) => {
if (Truthy((GetC(c_475, "I", ref _ic[202]) is var _t495 && !Truthy(_t495) ? _t495 : GetC(c_475, "bb", ref _ic[203])))) {
Call(burst_81, V.Undef, c_475, ((V)("hopHeart")), ((V)("head")), ((V)(1D)));
}
return default;
}, 0, "", true), ((V)((i_478 * ToNum(every_477)))));
i_478++;
}
}
return default;
}, 3, "hearts", false);
burst_81 = Fn((V _self496, int _argc497, V c_503, V kind_504, V where_505, V n_506, V[] _rest498) => {
V b_507 = default;
V W_508 = default;
V p_509 = default;
if (_self496.IsNullish) _self496 = GlobalV;
b_507 = GetC(c_503, "bb", ref _ic[204]);
W_508 = (GetC(GetC(c_503, "I", ref _ic[205]), "W", ref _ic[206]) is var _t510 && Truthy(_t510) ? _t510 : NewObj(0).V);
p_509 = (SEqS(where_505, "feet") ? Arr(GetC(b_507, "cx", ref _ic[207]), ((V)((ToNum(GetC(b_507, "gy", ref _ic[208])) - 2D)))) : (SEqS(where_505, "head") ? Arr(GetC(b_507, "cx", ref _ic[209]), Add(GetC(b_507, "top", ref _ic[210]), ((V)(4D)))) : (SEqS(where_505, "temple") ? Arr(Add(GetC(b_507, "cx", ref _ic[211]), ((V)((ToNum(GetC(b_507, "bw", ref _ic[212])) * 0.34)))), Add(GetC(b_507, "top", ref _ic[213]), ((V)((ToNum(GetC(b_507, "bw", ref _ic[214])) * 0.2))))) : (GetK(W_508, where_505) is var _t511 && Truthy(_t511) ? _t511 : Arr(((V)(50D)), ((V)(50D)))))));
try {
V e_512 = default;
e_512 = GetC(GetC(window_39, "RiveRig", ref _ic[215]), "emit", ref _ic[216]);
if (Truthy(e_512)) {
Call(e_512, V.Undef, GetC(c_503, "I", ref _ic[217]), kind_504, p_509, n_506);
}
} catch (System.Exception _ex513) {
V x_514 = default;
x_514 = Caught(_ex513);

}
return default;
}, 4, "burst", false);
frame_83 = Fn((V _self515, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
V now_522 = default;
V busy_523 = default;
V allReady_524 = default;
if (_self515.IsNullish) _self515 = GlobalV;
now_522 = InvokeC(G("performance"), "now", ref _ic[218]);
busy_523 = (false ? V.True : V.False);
allReady_524 = (true ? V.True : V.False);
{
foreach (V _k525 in new JsIter(InvokeC(C_59, "values", ref _ic[219]))) {
V c_526 = default;
c_526 = _k525;
V ext_527 = default;
V cur_528 = default;
V list_529 = default;
V kept_530 = default;
if (!(Truthy(Call(ready_65, V.Undef, c_526)))) {
if (((((ToNum(now_522) - ToNum(GetC(c_526, "t0", ref _ic[220]))) > 9000D) && !castTag_61.IsNullish) && !SEq(GetC(api_79, "_sent", ref _ic[221]), castTag_61))) {
Set(api_79, "_sent", castTag_61);
Call(post_47, V.Undef, NewObj(4).Put("type", ((V)("cast"))).Put("tag", castTag_61).Put("ok", (false ? V.True : V.False)).Put("key", GetC(c_526, "key", ref _ic[222])).V);
}
allReady_524 = (false ? V.True : V.False);
busy_523 = (((ToNum(now_522) - ToNum(GetC(c_526, "t0", ref _ic[223]))) < 9000D) ? V.True : V.False);
continue;
}
ext_527 = NewObj(0).V;
cur_528 = NewObj(2).Put("dx", ((V)(0D))).Put("dy", ((V)(0D))).V;
list_529 = GetC(c_526, "moves", ref _ic[224]);
Set(c_526, "moves", Arr());
kept_530 = InvokeC(list_529, "filter", ref _ic[259], Fn((V _arrowThis538, int _argc531, V m_537, V _a534, V _a535, V _a536, V[] _rest532) => {
double t_539 = 0;
V r_540 = default;
t_539 = (ToNum(now_522) - ToNum(GetC(m_537, "t0", ref _ic[225])));
if ((t_539 < 0D)) {
if (Truthy(GetC(m_537, "before", ref _ic[226]))) {
cur_528 = Object_assign(cur_528, GetC(m_537, "before", ref _ic[227]));
}
return (true ? V.True : V.False);
}
if (Ge(((V)(t_539)), GetC(m_537, "dur", ref _ic[228]))) {
if (Truthy(GetC(m_537, "run", ref _ic[229]))) {
InvokeC(m_537, "run", ref _ic[231], c_526, GetC(m_537, "dur", ref _ic[230]));
}
if (Truthy(GetC(m_537, "done", ref _ic[232]))) {
InvokeC(m_537, "done", ref _ic[233]);
}
return (false ? V.True : V.False);
}
r_540 = (InvokeC(m_537, "run", ref _ic[234], c_526, ((V)(t_539))) is var _t541 && Truthy(_t541) ? _t541 : NewObj(0).V);
if (Truthy(GetC(r_540, "dx", ref _ic[235]))) {
OpSet(cur_528, "dx", 0, GetC(r_540, "dx", ref _ic[236]));
}
if (Truthy(GetC(r_540, "dy", ref _ic[237]))) {
OpSet(cur_528, "dy", 0, GetC(r_540, "dy", ref _ic[238]));
}
if (Truthy(GetC(r_540, "up", ref _ic[239]))) {
Set(cur_528, "up", Add((GetC(cur_528, "up", ref _ic[240]) is var _t542 && Truthy(_t542) ? _t542 : ((V)(0D))), GetC(r_540, "up", ref _ic[241])));
}
if (!GetC(r_540, "sh", ref _ic[242]).IsNullish) {
Set(cur_528, "sh", ((V)((ToNum((GetC(cur_528, "sh", ref _ic[244]).IsNullish ? ((V)(1D)) : GetC(cur_528, "sh", ref _ic[243]))) * ToNum(GetC(r_540, "sh", ref _ic[245]))))));
}
if (!GetC(r_540, "k", ref _ic[246]).IsNullish) {
Set(cur_528, "k", ((V)((ToNum((GetC(cur_528, "k", ref _ic[248]).IsNullish ? ((V)(1D)) : GetC(cur_528, "k", ref _ic[247]))) * ToNum(GetC(r_540, "k", ref _ic[249]))))));
}
if (!GetC(r_540, "o", ref _ic[250]).IsNullish) {
Set(cur_528, "o", ((V)((ToNum((GetC(cur_528, "o", ref _ic[252]).IsNullish ? ((V)(1D)) : GetC(cur_528, "o", ref _ic[251]))) * ToNum(GetC(r_540, "o", ref _ic[253]))))));
}
if (!GetC(r_540, "z", ref _ic[254]).IsNullish) {
Set(cur_528, "z", GetC(r_540, "z", ref _ic[255]));
}
if (Truthy(GetC(r_540, "ext", ref _ic[256]))) {
{
foreach (V _k543 in ForInKeys(GetC(r_540, "ext", ref _ic[257]))) {
V k_544 = default;
k_544 = _k543;
SetK(ext_527, k_544, Add((GetK(ext_527, k_544) is var _t545 && Truthy(_t545) ? _t545 : ((V)(0D))), GetK(GetC(r_540, "ext", ref _ic[258]), k_544)));
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Set(c_526, "moves", InvokeC(kept_530, "concat", ref _ic[261], GetC(c_526, "moves", ref _ic[260])));
if (Truthy(GetC(GetC(c_526, "moves", ref _ic[262]), "length", ref _ic[263]))) {
busy_523 = (true ? V.True : V.False);
}
Set(ext_527, "turn", Add((GetC(ext_527, "turn", ref _ic[264]) is var _t546 && Truthy(_t546) ? _t546 : ((V)(0D))), GetC(c_526, "faceNow", ref _ic[265])));
if (!GetC(ext_527, "sq", ref _ic[266]).IsNullish) {
Set(ext_527, "sq", ((V)(H340(ToNum(GetC(ext_527, "sq", ref _ic[267])), (-0.45), 0.4))));
}
Set(c_526, "sqNow", (GetC(ext_527, "sq", ref _ic[268]) is var _t547 && Truthy(_t547) ? _t547 : ((V)(0D))));
if (Truthy(GetC(cur_528, "up", ref _ic[269]))) {
V u_548 = default;
u_548 = Call(toU_70, V.Undef, c_526, GetC(cur_528, "up", ref _ic[270]));
Set(ext_527, "lift", Add((GetC(ext_527, "lift", ref _ic[271]) is var _t549 && Truthy(_t549) ? _t549 : ((V)(0D))), u_548));
Set(ext_527, "sk", Add((GetC(ext_527, "sk", ref _ic[272]) is var _t550 && Truthy(_t550) ? _t550 : ((V)(0D))), u_548));
}
Set(c_526, "cur", cur_528);
if (Truthy(GetC(c_526, "ctrl", ref _ic[273]))) {
InvokeC(GetC(c_526, "ctrl", ref _ic[274]), "ext", ref _ic[275], ext_527);
}
Call(draw_67, V.Undef, c_526, now_522);
}
}
if (Truthy((((allReady_524 is var _t551 && !Truthy(_t551) ? _t551 : (!castTag_61.IsNullish ? V.True : V.False)) is var _t552 && !Truthy(_t552) ? _t552 : GetC(C_59, "size", ref _ic[276])) is var _t553 && !Truthy(_t553) ? _t553 : (!(Truthy(GetC(api_79, "_sent", ref _ic[277]))) ? V.True : V.False)))) {
Set(api_79, "_sent", castTag_61);
Call(post_47, V.Undef, NewObj(3).Put("type", ((V)("cast"))).Put("tag", castTag_61).Put("ok", (true ? V.True : V.False)).V);
}
if (Truthy(busy_523)) {
Call(G("requestAnimationFrame"), V.Undef, frame_83);
} else {
running_82 = (false ? V.True : V.False);
}
return default;
}, 0, "frame", false);
kick_84 = Fn((V _self554, int _argc555, V _a557, V _a558, V _a559, V _a560, V[] _rest556) => {
if (_self554.IsNullish) _self554 = GlobalV;
if (!(Truthy(running_82))) {
running_82 = (true ? V.True : V.False);
Call(G("requestAnimationFrame"), V.Undef, frame_83);
}
return default;
}, 0, "kick", false);
post_47 = Fn((V _arrowThis568, int _argc561, V m_567, V _a564, V _a565, V _a566, V[] _rest562) => {
V s_569 = default;
s_569 = InvokeC(G("JSON"), "stringify", ref _ic[278], m_567);
if (Truthy(GetC(window_39, "ReactNativeWebView", ref _ic[279]))) {
InvokeC(GetC(window_39, "ReactNativeWebView", ref _ic[280]), "postMessage", ref _ic[281], s_569);
} else {
InvokeC(Set(window_39, "__hopOut", (GetC(window_39, "__hopOut", ref _ic[282]) is var _t570 && Truthy(_t570) ? _t570 : Arr())), "push", ref _ic[283], m_567);
}
return default;
}, 1, "", true);
board_48 = InvokeC(G("document"), "getElementById", ref _ic[284], ((V)("board")));
clamp_49 = Fn((V _arrowThis577, int _argc571, V v_343, V a_341, V b_342, V _a576, V[] _rest572) => {
return ((V)(Max(ToNum(a_341), Min(ToNum(b_342), ToNum(v_343)))));
}, 3, "", true);
lerp_50 = Fn((V _arrowThis584, int _argc578, V a_405, V b_406, V t_407, V _a583, V[] _rest579) => {
return Add(a_405, ((V)(((ToNum(b_406) - ToNum(a_405)) * ToNum(t_407)))));
}, 3, "", true);
SM_51 = Fn((V _arrowThis591, int _argc585, V x_403, V _a588, V _a589, V _a590, V[] _rest586) => {
x_403 = ((V)(H340(ToNum(x_403), 0D, 1D)));
return ((V)(((ToNum(x_403) * ToNum(x_403)) * (3D - (2D * ToNum(x_403))))));
return default;
}, 1, "", true);
kv_52 = V.Null;
parab_53 = Fn((V _arrowThis598, int _argc592, V u_422, V _a595, V _a596, V _a597, V[] _rest593) => {
return ((V)(((LeN(u_422, 0D) || GeN(u_422, 1D)) ? 0D : ((4D * ToNum(u_422)) * (1D - ToNum(u_422))))));
}, 1, "", true);
FAB_54 = V.Null;
isGrain_56 = Fn((V _arrowThis606, int _argc599, V f_605, V _a602, V _a603, V _a604, V[] _rest600) => {
return (((f_605 is var _t607 && !Truthy(_t607) ? _t607 : InvokeC(f_605, "querySelector", ref _ic[285], ((V)("feTurbulence")))) is var _t608 && !Truthy(_t608) ? _t608 : (!(Truthy(InvokeC(f_605, "querySelector", ref _ic[286], ((V)("feDisplacementMap"))))) ? V.True : V.False)) is var _t609 && !Truthy(_t609) ? _t609 : InvokeC(f_605, "querySelector", ref _ic[287], ((V)("feBlend[mode=\"multiply\"]"))));
}, 1, "", true);
C_59 = New(G("Map"));
origin_60 = Arr(((V)(0D)), ((V)(0D)));
castTag_61 = V.Null;
SH_O_66 = 0.6;
toU_70 = Fn((V _arrowThis618, int _argc610, V c_616, V dp_617, V _a614, V _a615, V[] _rest611) => {
return ((V)((Truthy(GetC(c_616, "kNow", ref _ic[289])) ? (ToNum(dp_617) / ToNum(GetC(c_616, "kNow", ref _ic[288]))) : 0D)));
}, 2, "", true);
WIND_71 = 0.33;
SPRING_72 = 0.12;
END_SQ_73 = (-0.14);
END_ARMS_74 = 22D;
DIRS_78 = Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(0D))));
api_79 = NewObj(14).Put("origin", Fn((V _self619, int _argc620, V x_626, V y_627, V _a624, V _a625, V[] _rest621) => {
if (_self619.IsNullish) _self619 = GlobalV;
origin_60 = Arr(x_626, y_627);
return default;
}, 2, "origin", false)).Put("cast", Fn((V _self628, int _argc629, V list_635, V tag_636, V _a633, V _a634, V[] _rest630) => {
V ids_637 = default;
if (_self628.IsNullish) _self628 = GlobalV;
castTag_61 = tag_636;
ids_637 = New(G("Set"), InvokeC(list_635, "map", ref _ic[291], Fn((V _arrowThis645, int _argc638, V c_644, V _a641, V _a642, V _a643, V[] _rest639) => {
return GetC(c_644, "id", ref _ic[290]);
}, 1, "", true)));
{
foreach (V _k646 in new JsIter(C_59)) {
V id_647 = default;
V c_648 = default;
{ V _t649 = ListOf(_k646);
{ V _t650 = GetIdx(_t649, 0D);
id_647 = _t650; }
{ V _t651 = GetIdx(_t649, 1D);
c_648 = _t651; }
}
if (!(Truthy(InvokeC(ids_637, "has", ref _ic[292], id_647)))) {
Call(unmount_63, V.Undef, c_648);
InvokeC(C_59, "delete", ref _ic[293], id_647);
}
}
}
{
foreach (V _k652 in new JsIter(list_635)) {
V it_653 = default;
it_653 = _k652;
V c_654 = default;
c_654 = InvokeC(C_59, "get", ref _ic[295], GetC(it_653, "id", ref _ic[294]));
if (Truthy((c_654 is var _t655 && !Truthy(_t655) ? _t655 : (!SEq(GetC(c_654, "key", ref _ic[296]), GetC(it_653, "key", ref _ic[297])) ? V.True : V.False)))) {
Call(unmount_63, V.Undef, c_654);
InvokeC(C_59, "delete", ref _ic[299], GetC(it_653, "id", ref _ic[298]));
c_654 = V.Null;
}
if (!(Truthy(c_654))) {
c_654 = NewObj(7).Put("id", GetC(it_653, "id", ref _ic[300])).Put("key", GetC(it_653, "key", ref _ic[301])).Put("moves", Arr()).Put("face", ((V)(0D))).Put("faceNow", ((V)(0D))).Put("o", ((V)(1D))).Put("k", ((V)(1D))).V;
InvokeC(C_59, "set", ref _ic[303], GetC(it_653, "id", ref _ic[302]), c_654);
Call(mount_62, V.Undef, c_654);
}
Object_assign(c_654, NewObj(6).Put("W", GetC(it_653, "W", ref _ic[304])).Put("x", Add(GetC(it_653, "x", ref _ic[305]), GetIdx(origin_60, 0D))).Put("y", Add(GetC(it_653, "y", ref _ic[306]), GetIdx(origin_60, 1D))).Put("s", GetC(it_653, "s", ref _ic[307])).Put("z", GetC(it_653, "z", ref _ic[308])).Put("o", (GetC(it_653, "o", ref _ic[310]).IsNullish ? ((V)(1D)) : GetC(it_653, "o", ref _ic[309]))).V);
Set(c_654, "moves", Arr());
Set(c_654, "cur", V.Null);
}
}
Call(kick_84, V.Undef);
return default;
}, 2, "cast", false)).Put("place", Fn((V _self656, int _argc657, V id_663, V p_664, V _a661, V _a662, V[] _rest658) => {
V c_665 = default;
if (_self656.IsNullish) _self656 = GlobalV;
c_665 = InvokeC(C_59, "get", ref _ic[311], id_663);
if (!(Truthy(c_665))) {
return default;
}
Set(c_665, "moves", InvokeC(GetC(c_665, "moves", ref _ic[313]), "filter", ref _ic[314], Fn((V _arrowThis673, int _argc666, V m_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return GetC(m_672, "keep", ref _ic[312]);
}, 1, "", true)));
Object_assign(c_665, NewObj(4).Put("x", Add(GetC(p_664, "x", ref _ic[315]), GetIdx(origin_60, 0D))).Put("y", Add(GetC(p_664, "y", ref _ic[316]), GetIdx(origin_60, 1D))).Put("s", GetC(p_664, "s", ref _ic[317])).Put("z", GetC(p_664, "z", ref _ic[318])).V);
if (!GetC(p_664, "o", ref _ic[319]).IsNullish) {
Set(c_665, "o", GetC(p_664, "o", ref _ic[320]));
}
Set(c_665, "k", ((V)(1D)));
Call(kick_84, V.Undef);
return default;
}, 2, "place", false)).Put("show", Fn((V _self674, int _argc675, V id_681, V o_682, V _a679, V _a680, V[] _rest676) => {
V c_683 = default;
if (_self674.IsNullish) _self674 = GlobalV;
c_683 = InvokeC(C_59, "get", ref _ic[321], id_681);
if (Truthy(c_683)) {
Set(c_683, "o", o_682);
Call(kick_84, V.Undef);
}
return default;
}, 2, "show", false)).Put("enter", Fn((V _self684, int _argc685, V id_691, V p_692, V delay_693, V pop_694, V[] _rest686) => {
V c_695 = default;
double D_696 = 0;
if (_self684.IsNullish) _self684 = GlobalV;
c_695 = InvokeC(C_59, "get", ref _ic[322], id_691);
if (!(Truthy(c_695))) {
return default;
}
Call(G("clearInterval"), V.Undef, GetC(c_695, "sweat", ref _ic[324]));
Set(c_695, "moves", Arr());
Object_assign(c_695, NewObj(8).Put("x", Add(GetC(p_692, "x", ref _ic[325]), GetIdx(origin_60, 0D))).Put("y", Add(GetC(p_692, "y", ref _ic[326]), GetIdx(origin_60, 1D))).Put("s", GetC(p_692, "s", ref _ic[327])).Put("z", GetC(p_692, "z", ref _ic[328])).Put("o", ((V)(1D))).Put("k", ((V)(1D))).Put("face", ((V)(0D))).Put("faceNow", ((V)(0D))).V);
if (Truthy(GetC(c_695, "ctrl", ref _ic[329]))) {
InvokeC(GetC(c_695, "ctrl", ref _ic[330]), "play", ref _ic[331], ((V)("idle")));
}
D_696 = (Truthy(pop_694) ? 340D : 460D);
Call(start_68, V.Undef, c_695, NewObj(5).Put("kind", ((V)("enter"))).Put("delay", delay_693).Put("dur", ((V)(D_696))).Put("before", NewObj(1).Put("o", ((V)(0D))).V).Put("run", Fn((V _self697, int _argc698, V c_704, V t_705, V _a702, V _a703, V[] _rest699) => {
V fall_706 = default;
if (_self697.IsNullish) _self697 = GlobalV;
if (Truthy(pop_694)) {
double u_707 = 0;
u_707 = (ToNum(t_705) / D_696);
return NewObj(3).Put("k", ((V)((0.3 + (0.7 * ToNum(Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_696 * 0.7))), ((V)(1.12)), ((V)("o"))), Arr(((V)(D_696)), ((V)(1D)), ((V)("io")))), t_705))))))).Put("o", ((V)(H340((u_707 * 3D), 0D, 1D)))).Put("ext", NewObj(1).Put("sq", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_696 * 0.5))), ((V)((-0.2))), ((V)("o"))), Arr(((V)((D_696 * 0.8))), ((V)(0.1)), ((V)("io"))), Arr(((V)(D_696)), ((V)(0D)), ((V)("io")))), t_705)).V).V;
}
fall_706 = Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)((D_696 * 0.62))), ((V)(0D)), ((V)("i"))), Arr(((V)(D_696)), ((V)(0D)))), t_705);
return NewObj(3).Put("o", ((V)(H340((ToNum(t_705) / 120D), 0D, 1D)))).Put("up", ((V)(((90D * ToNum(GetC(c_704, "s", ref _ic[332]))) * ToNum(fall_706))))).Put("ext", NewObj(3).Put("sq", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.2)))), Arr(((V)((D_696 * 0.62))), ((V)((-0.25))), ((V)("i"))), Arr(((V)((D_696 * 0.7))), ((V)(0.4)), ((V)("o"))), Arr(((V)((D_696 * 0.85))), ((V)((-0.1))), ((V)("io"))), Arr(((V)(D_696)), ((V)(0D)), ((V)("io")))), t_705)).Put("armL", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(40D))), Arr(((V)((D_696 * 0.62))), ((V)(40D))), Arr(((V)((D_696 * 0.75))), ((V)((-14D))), ((V)("o"))), Arr(((V)(D_696)), ((V)(0D)), ((V)("io")))), t_705)).Put("armR", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(40D))), Arr(((V)((D_696 * 0.62))), ((V)(40D))), Arr(((V)((D_696 * 0.75))), ((V)((-14D))), ((V)("o"))), Arr(((V)(D_696)), ((V)(0D)), ((V)("io")))), t_705)).V).V;
return default;
}, 2, "run", false)).V);
return default;
}, 4, "enter", false)).Put("hop", Fn((V _self708, int _argc709, V id_715, V legs_716, V dir_717, V _a714, V[] _rest710) => {
V c_718 = default;
V E_719 = default;
double i_720 = 0;
V next_721 = default;
if (_self708.IsNullish) _self708 = GlobalV;
c_718 = InvokeC(C_59, "get", ref _ic[333], id_715);
if (!(Truthy(c_718))) {
return default;
}
if (Truthy((GetC(c_718, "hopEnd", ref _ic[334]) is var _t730 && !Truthy(_t730) ? _t730 : InvokeC(GetC(c_718, "moves", ref _ic[336]), "some", ref _ic[337], Fn((V _arrowThis729, int _argc722, V m_728, V _a725, V _a726, V _a727, V[] _rest723) => {
return (SEqS(GetC(m_728, "kind", ref _ic[335]), "hop") ? V.True : V.False);
}, 1, "", true))))) {
Object_assign(c_718, GetC(c_718, "hopEnd", ref _ic[338]));
Call(land_76, V.Undef, c_718);
}
Set(c_718, "hopEnd", V.Null);
Set(c_718, "moves", InvokeC(GetC(c_718, "moves", ref _ic[341]), "filter", ref _ic[342], Fn((V _arrowThis738, int _argc731, V m_737, V _a734, V _a735, V _a736, V[] _rest732) => {
return ((SEqS(GetC(m_737, "kind", ref _ic[339]), "land") ? V.True : V.False) is var _t739 && Truthy(_t739) ? _t739 : GetC(m_737, "keep", ref _ic[340]));
}, 1, "", true)));
if (Truthy(((GetC(c_718, "ctrl", ref _ic[343]) is var _t740 && !Truthy(_t740) ? _t740 : GetC(c_718, "I", ref _ic[344])) is var _t741 && !Truthy(_t741) ? _t741 : (!SEqS(GetC(GetC(GetC(c_718, "I", ref _ic[345]), "cur", ref _ic[346]), "name", ref _ic[347]), "idle") ? V.True : V.False)))) {
InvokeC(GetC(c_718, "ctrl", ref _ic[348]), "play", ref _ic[349], ((V)("idle")));
}
if (GeN(dir_717, 0D)) {
Call(faceTo_77, V.Undef, c_718, dir_717);
}
if (!(Truthy(GetC(legs_716, "length", ref _ic[350])))) {
return default;
}
E_719 = GetIdx(legs_716, (ToNum(GetC(legs_716, "length", ref _ic[351])) - 1D));
Set(c_718, "hopEnd", NewObj(4).Put("x", Add(GetC(E_719, "x", ref _ic[352]), GetIdx(origin_60, 0D))).Put("y", Add(GetC(E_719, "y", ref _ic[353]), GetIdx(origin_60, 1D))).Put("s", GetC(E_719, "s", ref _ic[354])).Put("z", GetC(E_719, "z", ref _ic[355])).V);
i_720 = 0D;
next_721 = Fn((V _arrowThis748, int _argc742, V _a744, V _a745, V _a746, V _a747, V[] _rest743) => {
V L_749 = default;
V from_750 = default;
V last_751 = default;
if (Ge(((V)(i_720)), GetC(legs_716, "length", ref _ic[356]))) {
return default;
}
L_749 = Object_assign(NewObj(0).V, GetIdx(legs_716, i_720));
OpSet(L_749, "x", 0, GetIdx(origin_60, 0D));
OpSet(L_749, "y", 0, GetIdx(origin_60, 1D));
from_750 = NewObj(4).Put("x", GetC(c_718, "x", ref _ic[357])).Put("y", GetC(c_718, "y", ref _ic[358])).Put("s", GetC(c_718, "s", ref _ic[359])).Put("z", GetC(c_718, "z", ref _ic[360])).V;
last_751 = ((i_720 == (ToNum(GetC(legs_716, "length", ref _ic[361])) - 1D)) ? V.True : V.False);
i_720++;
if (Truthy(((GetC(L_749, "boing", ref _ic[362]) is var _t752 && !Truthy(_t752) ? _t752 : GetC(c_718, "I", ref _ic[363])) is var _t753 && !Truthy(_t753) ? _t753 : GetC(c_718, "bb", ref _ic[364])))) {
Call(burst_81, V.Undef, c_718, ((V)("hopPop")), ((V)("feet")));
}
Call(leg_75, V.Undef, c_718, L_749, from_750, dir_717, Fn((V _arrowThis760, int _argc754, V _a756, V _a757, V _a758, V _a759, V[] _rest755) => {
Set(c_718, "x", GetC(L_749, "x", ref _ic[365]));
Set(c_718, "y", GetC(L_749, "y", ref _ic[366]));
Set(c_718, "s", GetC(L_749, "s", ref _ic[367]));
Set(c_718, "z", GetC(L_749, "z", ref _ic[368]));
if (Truthy(last_751)) {
Set(c_718, "hopEnd", V.Null);
Call(land_76, V.Undef, c_718);
}
Call(next_721, V.Undef);
return default;
}, 0, "", true));
return default;
}, 0, "", true);
Call(next_721, V.Undef);
return default;
}, 3, "hop", false)).Put("bump", Fn((V _self761, int _argc762, V id_768, V dx_769, V dy_770, V shake_771, V[] _rest763) => {
V c_772 = default;
double D_773 = 0;
double side_774 = 0;
if (_self761.IsNullish) _self761 = GlobalV;
c_772 = InvokeC(C_59, "get", ref _ic[369], id_768);
if (!(Truthy(c_772))) {
return default;
}
if (Truthy((shake_771 is var _t775 && !Truthy(_t775) ? _t775 : GetC(c_772, "ctrl", ref _ic[370])))) {
InvokeC(GetC(c_772, "ctrl", ref _ic[371]), "play", ref _ic[372], ((V)("hopOops")));
}
D_773 = (Truthy(shake_771) ? 620D : 380D);
side_774 = Sign(ToNum(dx_769));
Call(start_68, V.Undef, c_772, NewObj(3).Put("kind", ((V)("bump"))).Put("dur", ((V)(D_773))).Put("run", Fn((V _self776, int _argc777, V c_783, V t_784, V _a781, V _a782, V[] _rest778) => {
V @out_785 = default;
V no_786 = default;
V squish_787 = default;
if (_self776.IsNullish) _self776 = GlobalV;
@out_785 = Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0D)), ((V)("io")))), t_784);
no_786 = (Truthy(shake_771) ? Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0D))), Arr(((V)(220D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(320D)), ((V)((-0.8))), ((V)("io"))), Arr(((V)(420D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(520D)), ((V)((-0.25))), ((V)("io"))), Arr(((V)(D_773)), ((V)(0D)), ((V)("io")))), t_784) : ((V)(0D)));
squish_787 = (Truthy(shake_771) ? Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(1D)), ((V)("o"))), Arr(((V)(180D)), ((V)(0D)), ((V)("io")))), t_784) : ((V)(0D)));
return NewObj(3).Put("dx", ((V)((ToNum(dx_769) * ToNum(@out_785))))).Put("dy", ((V)((ToNum(dy_770) * ToNum(@out_785))))).Put("ext", NewObj(5).Put("turn", no_786).Put("sq", ((V)((ToNum(squish_787) * (NumTruthy(side_774) ? 0.18 : 0.32))))).Put("tilt", ((V)((((-side_774) * ToNum(squish_787)) * 9D)))).Put("x", ((V)((((-side_774) * ToNum(squish_787)) * 2.5)))).Put("lx", no_786).V).V;
return default;
}, 2, "run", false)).V);
return default;
}, 4, "bump", false)).Put("pickup", Fn((V _self788, int _argc789, V id_795, V tx_796, V ty_797, V ms_798, V[] _rest790) => {
V c_799 = default;
V D_800 = default;
double go_801 = 0;
V from_802 = default;
V to_803 = default;
double kEnd_804 = 0;
if (_self788.IsNullish) _self788 = GlobalV;
c_799 = InvokeC(C_59, "get", ref _ic[373], id_795);
if (!(Truthy(c_799))) {
return default;
}
Set(c_799, "moves", Arr());
if (Truthy(GetC(c_799, "ctrl", ref _ic[374]))) {
InvokeC(GetC(c_799, "ctrl", ref _ic[375]), "play", ref _ic[376], ((V)("hopJoy")));
}
Call(hearts_80, V.Undef, c_799, ((V)(2D)), ((V)(160D)));
D_800 = (ms_798 is var _t805 && Truthy(_t805) ? _t805 : ((V)(760D)));
go_801 = (ToNum(D_800) * 0.34);
from_802 = NewObj(2).Put("x", GetC(c_799, "x", ref _ic[377])).Put("y", GetC(c_799, "y", ref _ic[378])).V;
to_803 = NewObj(2).Put("x", Add(tx_796, GetIdx(origin_60, 0D))).Put("y", Add(ty_797, GetIdx(origin_60, 1D))).V;
kEnd_804 = (Truthy(GetC(c_799, "bb", ref _ic[381])) ? Max(0.15, (26D / (ToNum(GetC(c_799, "W", ref _ic[379])) * ToNum(GetC(c_799, "s", ref _ic[380]))))) : 0.3);
Call(start_68, V.Undef, c_799, NewObj(4).Put("kind", ((V)("pickup"))).Put("dur", D_800).Put("run", Fn((V _self806, int _argc807, V c_813, V t_814, V _a811, V _a812, V[] _rest808) => {
double u_815 = 0;
double hopUp_816 = 0;
double fly_817 = 0;
if (_self806.IsNullish) _self806 = GlobalV;
u_815 = (LtN(t_814, go_801) ? 0D : H402(((ToNum(t_814) - go_801) / (ToNum(D_800) - go_801))));
Set(c_813, "x", Call(lerp_50, V.Undef, GetC(from_802, "x", ref _ic[384]), GetC(to_803, "x", ref _ic[385]), ((V)(u_815))));
Set(c_813, "y", Call(lerp_50, V.Undef, GetC(from_802, "y", ref _ic[388]), GetC(to_803, "y", ref _ic[389]), ((V)(u_815))));
hopUp_816 = (H421((ToNum(t_814) / (go_801 * 0.9))) * 26D);
fly_817 = (H421(((ToNum(t_814) - go_801) / (ToNum(D_800) - go_801))) * 60D);
return NewObj(6).Put("z", (LtN(t_814, go_801) ? GetC(c_813, "z", ref _ic[390]) : ((V)(90D)))).Put("k", ((V)(H404(1D, kEnd_804, u_815)))).Put("o", ((V)((LtN(t_814, (ToNum(D_800) * 0.8)) ? 1D : (1D - ((ToNum(t_814) - (ToNum(D_800) * 0.8)) / (ToNum(D_800) * 0.2))))))).Put("up", ((V)(((hopUp_816 + fly_817) * ToNum(GetC(c_813, "s", ref _ic[391])))))).Put("sh", ((V)((1D - H402(((ToNum(t_814) - go_801) / (ToNum(D_800) * 0.2))))))).Put("ext", NewObj(5).Put("sq", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_801 * 0.15))), ((V)(0.3)), ((V)("io"))), Arr(((V)((go_801 * 0.32))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((go_801 * 0.8))), ((V)((-0.05))), ((V)("io"))), Arr(((V)(go_801)), ((V)(0.25)), ((V)("o"))), Arr(((V)((go_801 * 1.15))), ((V)((-0.3))), ((V)("o"))), Arr(D_800, ((V)(0D)), ((V)("io")))), t_814)).Put("armL", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_801 * 0.3))), ((V)(50D)), ((V)("o"))), Arr(D_800, ((V)(40D)))), t_814)).Put("armR", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_801 * 0.3))), ((V)(50D)), ((V)("o"))), Arr(D_800, ((V)(40D)))), t_814)).Put("tilt", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_801 * 0.3))), ((V)(8D)), ((V)("io"))), Arr(((V)((go_801 * 0.6))), ((V)((-8D))), ((V)("io"))), Arr(((V)(go_801)), ((V)(0D)), ((V)("io")))), t_814)).Put("spin", Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(go_801)), ((V)(0D))), Arr(((V)((ToNum(D_800) * 0.9))), ((V)(360D)), ((V)("io"))), Arr(D_800, ((V)(360D)))), t_814)).V).V;
return default;
}, 2, "run", false)).Put("done", Fn((V _self818, int _argc819, V _a821, V _a822, V _a823, V _a824, V[] _rest820) => {
if (_self818.IsNullish) _self818 = GlobalV;
Set(c_799, "o", ((V)(0D)));
Set(c_799, "x", GetC(to_803, "x", ref _ic[392]));
Set(c_799, "y", GetC(to_803, "y", ref _ic[393]));
return default;
}, 0, "done", false)).V);
return default;
}, 4, "pickup", false)).Put("restore", Fn((V _self825, int _argc826, V id_832, V p_833, V _a830, V _a831, V[] _rest827) => {
V c_834 = default;
double D_835 = 0;
if (_self825.IsNullish) _self825 = GlobalV;
c_834 = InvokeC(C_59, "get", ref _ic[394], id_832);
if (!(Truthy(c_834))) {
return default;
}
Set(c_834, "moves", Arr());
Object_assign(c_834, NewObj(6).Put("x", Add(GetC(p_833, "x", ref _ic[395]), GetIdx(origin_60, 0D))).Put("y", Add(GetC(p_833, "y", ref _ic[396]), GetIdx(origin_60, 1D))).Put("s", GetC(p_833, "s", ref _ic[397])).Put("z", GetC(p_833, "z", ref _ic[398])).Put("o", ((V)(1D))).Put("k", ((V)(1D))).V);
if (Truthy(GetC(c_834, "ctrl", ref _ic[399]))) {
InvokeC(GetC(c_834, "ctrl", ref _ic[400]), "play", ref _ic[401], ((V)("idle")));
}
D_835 = 300D;
Call(start_68, V.Undef, c_834, NewObj(3).Put("kind", ((V)("enter"))).Put("dur", ((V)(D_835))).Put("run", Fn((V _self836, int _argc837, V c_843, V t_844, V _a841, V _a842, V[] _rest838) => {
if (_self836.IsNullish) _self836 = GlobalV;
return NewObj(1).Put("k", ((V)((0.3 + (0.7 * ToNum(Call(kv_52, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_835 * 0.7))), ((V)(1.12)), ((V)("o"))), Arr(((V)(D_835)), ((V)(1D)), ((V)("io")))), t_844))))))).V;
return default;
}, 2, "run", false)).V);
return default;
}, 2, "restore", false)).Put("win", Fn((V _self845, int _argc846, V id_852, V ms_853, V _a850, V _a851, V[] _rest847) => {
V c_854 = default;
V D_855 = default;
V lift_856 = default;
V sq_857 = default;
V arm_858 = default;
V tilt_859 = default;
V spin_860 = default;
if (_self845.IsNullish) _self845 = GlobalV;
c_854 = InvokeC(C_59, "get", ref _ic[402], id_852);
if (!(Truthy(c_854))) {
return default;
}
if (Truthy(GetC(c_854, "ctrl", ref _ic[403]))) {
InvokeC(GetC(c_854, "ctrl", ref _ic[404]), "play", ref _ic[405], ((V)("hopJoy")));
}
D_855 = (ms_853 is var _t861 && Truthy(_t861) ? _t861 : ((V)(1800D)));
Call(faceTo_77, V.Undef, c_854, ((V)(2D)));
lift_856 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.05))), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.145))), ((V)(34D)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.24))), ((V)(0D)), ((V)("i"))), Arr(((V)((ToNum(D_855) * 0.34))), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.45))), ((V)(40D)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.56))), ((V)(0D)), ((V)("i"))), Arr(((V)((ToNum(D_855) * 0.64))), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.8))), ((V)(62D)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.95))), ((V)(0D)), ((V)("i"))), Arr(D_855, ((V)(0D))));
sq_857 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.04))), ((V)(0.22)), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.08))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.2))), ((V)((-0.08))), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.25))), ((V)(0.26)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.31))), ((V)(0.2)), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.37))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.5))), ((V)((-0.08))), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.56))), ((V)(0.26)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.62))), ((V)(0.24)), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.68))), ((V)((-0.36))), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.86))), ((V)((-0.1))), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.95))), ((V)(0.28)), ((V)("o"))), Arr(D_855, ((V)(0.06)), ((V)("io"))));
arm_858 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.08))), ((V)(46D)), ((V)("o"))), Arr(((V)((ToNum(D_855) * 0.9))), ((V)(46D))), Arr(D_855, ((V)(10D)), ((V)("io"))));
tilt_859 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.13))), ((V)(7D)), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.27))), ((V)(0D)), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.43))), ((V)((-7D))), ((V)("io"))), Arr(((V)((ToNum(D_855) * 0.57))), ((V)(0D)), ((V)("io"))));
spin_860 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.68))), ((V)(0D))), Arr(((V)((ToNum(D_855) * 0.92))), ((V)(360D)), ((V)("io"))), Arr(D_855, ((V)(360D))));
Call(start_68, V.Undef, c_854, NewObj(4).Put("kind", ((V)("win"))).Put("dur", D_855).Put("run", Fn((V _self862, int _argc863, V c_869, V t_870, V _a867, V _a868, V[] _rest864) => {
if (_self862.IsNullish) _self862 = GlobalV;
return NewObj(2).Put("up", ((V)((ToNum(Call(kv_52, V.Undef, lift_856, t_870)) * ToNum(GetC(c_869, "s", ref _ic[406])))))).Put("ext", NewObj(5).Put("sq", Call(kv_52, V.Undef, sq_857, t_870)).Put("armL", Call(kv_52, V.Undef, arm_858, t_870)).Put("armR", Call(kv_52, V.Undef, arm_858, t_870)).Put("tilt", Call(kv_52, V.Undef, tilt_859, t_870)).Put("spin", (Lt(t_870, D_855) ? Call(kv_52, V.Undef, spin_860, t_870) : ((V)(0D)))).V).V;
return default;
}, 2, "run", false)).Put("done", Fn((V _self871, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
if (_self871.IsNullish) _self871 = GlobalV;
Call(land_76, V.Undef, c_854, ((V)(0.06)), ((V)(10D)));
return default;
}, 0, "done", false)).V);
InvokeC(Arr(((V)(0.26)), ((V)(0.56)), ((V)(0.96))), "forEach", ref _ic[411], Fn((V _arrowThis885, int _argc878, V f_884, V _a881, V _a882, V _a883, V[] _rest879) => {
return Call(G("setTimeout"), V.Undef, Fn((V _arrowThis900, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
if (Truthy((GetC(c_854, "I", ref _ic[409]) is var _t901 && !Truthy(_t901) ? _t901 : GetC(c_854, "bb", ref _ic[410])))) {
Call(burst_81, V.Undef, c_854, ((V)("hopSpark")), ((V)("feet")), ((V)(4D)));
}
return default;
}, 0, "", true), ((V)((ToNum(D_855) * ToNum(f_884)))));
}, 1, "", true));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis916, int _argc910, V _a912, V _a913, V _a914, V _a915, V[] _rest911) => {
if (Truthy((GetC(c_854, "I", ref _ic[414]) is var _t917 && !Truthy(_t917) ? _t917 : GetC(c_854, "bb", ref _ic[415])))) {
Call(burst_81, V.Undef, c_854, ((V)("hopSpark")), ((V)("head")), ((V)(7D)));
}
return default;
}, 0, "", true), ((V)((ToNum(D_855) * 0.8))));
Call(hearts_80, V.Undef, c_854, ((V)(4D)), ((V)((ToNum(D_855) * 0.23))));
return default;
}, 2, "win", false)).Put("stuck", Fn((V _self918, int _argc919, V id_925, V _a922, V _a923, V _a924, V[] _rest920) => {
V c_926 = default;
V drip_927 = default;
if (_self918.IsNullish) _self918 = GlobalV;
c_926 = InvokeC(C_59, "get", ref _ic[416], id_925);
if (!(Truthy(c_926))) {
return default;
}
Set(c_926, "moves", InvokeC(GetC(c_926, "moves", ref _ic[419]), "filter", ref _ic[420], Fn((V _arrowThis935, int _argc928, V m_934, V _a931, V _a932, V _a933, V[] _rest929) => {
return ((SEqS(GetC(m_934, "kind", ref _ic[417]), "land") ? V.True : V.False) is var _t936 && Truthy(_t936) ? _t936 : GetC(m_934, "keep", ref _ic[418]));
}, 1, "", true)));
if (Truthy(GetC(c_926, "ctrl", ref _ic[421]))) {
InvokeC(GetC(c_926, "ctrl", ref _ic[422]), "play", ref _ic[423], ((V)("hopSadLook")));
}
Call(faceTo_77, V.Undef, c_926, ((V)(2D)));
Call(G("clearInterval"), V.Undef, GetC(c_926, "sweat", ref _ic[425]));
drip_927 = Fn((V _arrowThis943, int _argc937, V _a939, V _a940, V _a941, V _a942, V[] _rest938) => {
if (Truthy((GetC(c_926, "I", ref _ic[426]) is var _t944 && !Truthy(_t944) ? _t944 : GetC(c_926, "bb", ref _ic[427])))) {
Call(burst_81, V.Undef, c_926, ((V)("hopSweat")), ((V)("temple")));
}
return default;
}, 0, "", true);
Call(G("setTimeout"), V.Undef, drip_927, ((V)(360D)));
Set(c_926, "sweat", Call(G("setInterval"), V.Undef, drip_927, ((V)(720D))));
return default;
}, 1, "stuck", false)).Put("unstuck", Fn((V _self945, int _argc946, V id_952, V _a949, V _a950, V _a951, V[] _rest947) => {
V c_953 = default;
if (_self945.IsNullish) _self945 = GlobalV;
c_953 = InvokeC(C_59, "get", ref _ic[428], id_952);
if (!(Truthy(c_953))) {
return default;
}
Call(G("clearInterval"), V.Undef, GetC(c_953, "sweat", ref _ic[430]));
if (Truthy(GetC(c_953, "ctrl", ref _ic[431]))) {
InvokeC(GetC(c_953, "ctrl", ref _ic[432]), "play", ref _ic[433], ((V)("hopPerk")));
}
return default;
}, 1, "unstuck", false)).Put("giggle", Fn((V _self954, int _argc955, V id_961, V _a958, V _a959, V _a960, V[] _rest956) => {
V c_962 = default;
if (_self954.IsNullish) _self954 = GlobalV;
c_962 = InvokeC(C_59, "get", ref _ic[434], id_961);
if (Truthy((c_962 is var _t963 && !Truthy(_t963) ? _t963 : GetC(c_962, "ctrl", ref _ic[435])))) {
InvokeC(GetC(c_962, "ctrl", ref _ic[436]), "play", ref _ic[437], ((V)("hopGiggle")));
}
return default;
}, 1, "giggle", false)).Put("pause", Fn((V _self964, int _argc965, V on_971, V _a968, V _a969, V _a970, V[] _rest966) => {
if (_self964.IsNullish) _self964 = GlobalV;
InvokeC(window_39, "__rigPause", ref _ic[438], on_971);
return default;
}, 1, "pause", false)).V;
running_82 = (false ? V.True : V.False);
castRaw_85 = GetC(api_79, "cast", ref _ic[439]);
Set(api_79, "cast", Fn((V _arrowThis980, int _argc972, V list_978, V tag_979, V _a976, V _a977, V[] _rest973) => {
Set(api_79, "_sent", V.Null);
Call(castRaw_85, V.Undef, list_978, tag_979);
return default;
}, 2, "", true));
Set(window_39, "hopStage", api_79);
Set(api_79, "_C", C_59);
boot_86 = Fn((V _arrowThis987, int _argc981, V _a983, V _a984, V _a985, V _a986, V[] _rest982) => {
V R_988 = default;
R_988 = GetC(window_39, "RiveRig", ref _ic[440]);
if (Truthy((((((R_988 is var _t989 && !Truthy(_t989) ? _t989 : GetC(R_988, "REST", ref _ic[441])) is var _t990 && !Truthy(_t990) ? _t990 : GetC(R_988, "DEFS", ref _ic[442])) is var _t991 && !Truthy(_t991) ? _t991 : GetC(GetC(R_988, "DEFS", ref _ic[443]), "prickle", ref _ic[444])) is var _t992 && !Truthy(_t992) ? _t992 : GetC(R_988, "movesV", ref _ic[445])) is var _t993 && !Truthy(_t993) ? _t993 : GetC(window_39, "RiveGeneric", ref _ic[446])))) {
kv_52 = GetC(R_988, "kv", ref _ic[447]);
Call(addStates_58, V.Undef);
Call(post_47, V.Undef, NewObj(1).Put("type", ((V)("ready"))).V);
} else {
Call(G("setTimeout"), V.Undef, boot_86, ((V)(25D)));
}
return default;
}, 0, "", true);
Call(boot_86, V.Undef);
Set(window_39, "onerror", Fn((V _arrowThis1001, int _argc994, V m_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
return Call(post_47, V.Undef, NewObj(2).Put("type", ((V)("error"))).Put("message", ((V)(ToStrS(m_1000)))).V);
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
return default;
}, 1, "", false), V.Undef, W_13);
InvokeC(b_11, "removeAttribute", ref _ic[448], ((V)("id")));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
