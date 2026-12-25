// hop-stage.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_hop_stage_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // sm (hop-stage.js:24), called directly
        static double H159(double t_139) { return ((t_139 * t_139) * (3D - (2D * t_139))); }
        // clamp (hop-stage.js:12), called directly
        static double H368(double v_371, double a_369, double b_370) { return Max(a_369, Min(b_370, v_371)); }
        // SM (hop-stage.js:13), called directly
        static double H436(double x_437) { x_437 = H368(x_437, 0D, 1D); return ((x_437 * x_437) * (3D - (2D * x_437))); }
        // lerp (hop-stage.js:12), called directly
        static double H438(double a_439, double b_440, double t_441) { return (a_439 + ((b_440 - a_439) * t_441)); }
        // parab (hop-stage.js:16), called directly
        static double H456(double u_457) { return (((u_457 <= 0D) || (u_457 >= 1D)) ? 0D : ((4D * u_457) * (1D - u_457))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
_ic = NewIC(441);
_mc = NewMC(114);
_sh = new Shape[49];
_ln = new string[][] {
new string[] { "win", "board" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "hopSweat", "hopDust", "hopHeart", "hopSpark", "hopPop" },
new string[] { "loop", "blend", "k" },
new string[] { "dur", "blend", "next", "k" },
new string[] { "dur", "blend", "k" },
new string[] { "dur", "blend", "k" },
new string[] { "dur", "blend", "k" },
new string[] { "hap", "smile", "open", "blush", "wag" },
new string[] { "dur", "blend", "k" },
new string[] { "hopSad", "hopSadLook", "hopPerk", "hopGiggle", "hopOops", "hopJoy" },
new string[] { "fidgets" },
new string[] { "cx", "gy", "bw", "top" },
new string[] { "sq", "armL", "armR", "tilt", "lean", "pitch", "ly" },
new string[] { "z", "up", "ext" },
new string[] { "sq", "armL", "armR" },
new string[] { "ext" },
new string[] { "type", "tag", "ok", "key" },
new string[] { "dx", "dy" },
new string[] { "type", "tag", "ok" },
new string[] { "id", "key", "moves", "face", "faceNow", "o", "k" },
new string[] { "W", "x", "y", "s", "z", "o" },
new string[] { "x", "y", "s", "z" },
new string[] { "x", "y", "s", "z", "o", "k", "face", "faceNow" },
new string[] { "o" },
new string[] { "sq" },
new string[] { "k", "o", "ext" },
new string[] { "sq", "armL", "armR" },
new string[] { "o", "up", "ext" },
new string[] { "x", "y", "s", "z" },
new string[] { "x", "y", "s", "z" },
new string[] { "turn", "sq", "tilt", "x", "lx" },
new string[] { "dx", "dy", "ext" },
new string[] { "x", "y" },
new string[] { "x", "y" },
new string[] { "sq", "armL", "armR", "tilt", "spin" },
new string[] { "z", "k", "o", "up", "sh", "ext" },
new string[] { "x", "y", "s", "z", "o", "k" },
new string[] { "k" },
new string[] { "sq", "armL", "armR", "tilt", "spin" },
new string[] { "up", "ext" },
new string[] { "type" },
new string[] { "type", "message" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc15 = _mc;
IC[] _ic14 = _ic;
V d_9 = default;
V old_10 = default;
V b_11 = default;
V hid_12 = default;
V W_13 = default;
if (_self1.IsNullish) _self1 = GlobalV;
d_9 = GetC(G_8, "document", ref _ic14[0]);
old_10 = InvokeC(d_9, "getElementById", ref _mc15[0], ((V)("board")));
if (Truthy(old_10)) {
InvokeC(old_10, "removeAttribute", ref _mc15[1], ((V)("id")));
}
b_11 = InvokeC(d_9, "createElement", ref _mc15[2], ((V)("div")));
InvokeC(b_11, "setAttribute", ref _mc15[3], ((V)("id")), ((V)("board")));
InvokeC(GetC(d_9, "body", ref _ic14[1]), "appendChild", ref _mc15[4], b_11);
hid_12 = GetC(G_8, "__cssHidden", ref _ic14[2]);
SetC(G_8, "__cssHidden", Fn((V _self16, int _argc17, V el_23, V _a20, V _a21, V _a22, V[] _rest18) => {
MC[] _mc26 = _mc;
IC[] _ic25 = _ic;
V p_24 = default;
if (_self16.IsNullish) _self16 = GlobalV;
if ((SEqS(GetC(el_23, "localName", ref _ic25[3]), "ellipse") && SEqS(InvokeC(el_23, "getAttribute", ref _mc26[5], ((V)("fill"))), "#6a1b9a"))) {
{
p_24 = GetC(el_23, "parentNode", ref _ic25[4]);
while (true) {
if (!(Truthy(p_24))) break;
if (SEq(p_24, b_11)) {
return (true ? V.True : V.False);
}
p_24 = GetC(p_24, "parentNode", ref _ic25[5]);
}
}
}
return (Truthy(hid_12) ? Call(hid_12, V.Undef, el_23) : (false ? V.True : V.False));
return default;
}, 1, "", false), ref _ic14[6]);
W_13 = Object_create(G_8);
SetC(W_13, "innerWidth", ((V)(400D)), ref _ic14[7]);
SetC(W_13, "innerHeight", ((V)(300D)), ref _ic14[8]);
SetC(W_13, "__rigPause", Fn((V _self28, int _argc29, V _a31, V _a32, V _a33, V _a34, V[] _rest30) => {
if (_self28.IsNullish) _self28 = GlobalV;

return default;
}, 0, "", false), ref _ic14[9]);
SetC((GetC(G_8, "__stages", ref _ic14[10]) is var _t35 && Truthy(_t35) ? _t35 : SetC(G_8, "__stages", NewObj(0).V, ref _ic14[11])), "hop", Lit(ref _sh[0], _ln[0], W_13, b_11), ref _ic14[12]);
Call(Fn((V _self36, int _argc37, V window_43, V _a40, V _a41, V _a42, V[] _rest38) => {
if (_self36.IsNullish) _self36 = GlobalV;
Call(Fn((V _self44, int _argc45, V _a47, V _a48, V _a49, V _a50, V[] _rest46) => {
MC[] _mc621 = _mc;
IC[] _ic620 = _ic;
V post_51 = default;
V board_52 = default;
V clamp_53 = default;
V lerp_54 = default;
V SM_55 = default;
V kv_56 = default;
V parab_57 = default;
V FAB_58 = default;
V fabric_59 = default;
V isGrain_60 = default;
V bakeGrain_61 = default;
V addStates_62 = default;
V C_63 = default;
V origin_64 = default;
V castTag_65 = default;
V mount_66 = default;
V unmount_67 = default;
V measure_68 = default;
V ready_69 = default;
double SH_O_70 = 0;
V draw_71 = default;
V start_72 = default;
V stopMoves_73 = default;
V toU_74 = default;
double WIND_75 = 0;
double SPRING_76 = 0;
double END_SQ_77 = 0;
double END_ARMS_78 = 0;
V leg_79 = default;
V land_80 = default;
V faceTo_81 = default;
V DIRS_82 = default;
V api_83 = default;
V hearts_84 = default;
V burst_85 = default;
V running_86 = default;
V frame_87 = default;
V kick_88 = default;
V castRaw_89 = default;
V boot_90 = default;
if (_self44.IsNullish) _self44 = GlobalV;
fabric_59 = Fn((V _self91, int _argc92, V _a94, V _a95, V _a96, V _a97, V[] _rest93) => {
MC[] _mc111 = _mc;
IC[] _ic110 = _ic;
if (_self91.IsNullish) _self91 = GlobalV;
if (!SEq(FAB_58, V.Null)) {
return FAB_58;
}
FAB_58 = ((V)(""));
try {
double S_98 = 0;
V cv_99 = default;
V x_100 = default;
V im_101 = default;
double sd_102 = 0;
V rnd_103 = default;
V oct_104 = default;
V o1_105 = default;
V o2_106 = default;
double B_107 = 0;
V cb_108 = default;
V xb_109 = default;
S_98 = 128D;
cv_99 = InvokeC(GV("document", ref _ic110[13]), "createElement", ref _mc111[6], ((V)("canvas")));
SetC(cv_99, "width", SetC(cv_99, "height", ((V)(S_98)), ref _ic110[14]), ref _ic110[15]);
x_100 = InvokeC(cv_99, "getContext", ref _mc111[7], ((V)("2d")));
im_101 = InvokeC(x_100, "createImageData", ref _mc111[8], ((V)(S_98)), ((V)(S_98)));
sd_102 = 7D;
rnd_103 = Fn((V _arrowThis118, int _argc112, V _a114, V _a115, V _a116, V _a117, V[] _rest113) => {
return ((V)(((sd_102 = ((sd_102 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_104 = Fn((V _arrowThis126, int _argc119, V n_125, V _a122, V _a123, V _a124, V[] _rest120) => {
MC[] _mc132 = _mc;
V g_127 = default;
double c_128 = 0;
V sm_129 = default;
g_127 = Arr();
{
double i_130 = 0;
i_130 = 0D;
while (true) {
if (!((i_130 < (ToNum(n_125) * ToNum(n_125))))) break;
PushC(g_127, ref _mc132[9], Call(rnd_103, V.Undef));
i_130++;
}
}
c_128 = (S_98 / ToNum(n_125));
sm_129 = Fn((V _arrowThis140, int _argc133, V t_139, V _a136, V _a137, V _a138, V[] _rest134) => {
return ((V)(((ToNum(t_139) * ToNum(t_139)) * (3D - (2D * ToNum(t_139))))));
}, 1, "", true);
return Fn((V _arrowThis149, int _argc141, V px_147, V py_148, V _a145, V _a146, V[] _rest142) => {
double gx_150 = 0;
double gy_151 = 0;
double x0_152 = 0;
double y0_153 = 0;
double fx_154 = 0;
double fy_155 = 0;
V a_156 = default;
V t_157 = default;
V b_158 = default;
gx_150 = (ToNum(px_147) / c_128);
gy_151 = (ToNum(py_148) / c_128);
x0_152 = System.Math.Floor(gx_150);
y0_153 = System.Math.Floor(gy_151);
fx_154 = H159((gx_150 - x0_152));
fy_155 = H159((gy_151 - y0_153));
a_156 = Fn((V _arrowThis168, int _argc160, V i_166, V j_167, V _a164, V _a165, V[] _rest161) => {
return GetIdx(g_127, (((ToNum(Add(((V)((ToNum(j_167) % ToNum(n_125)))), n_125)) % ToNum(n_125)) * ToNum(n_125)) + (ToNum(Add(((V)((ToNum(i_166) % ToNum(n_125)))), n_125)) % ToNum(n_125))));
}, 2, "", true);
t_157 = Add(Call(a_156, V.Undef, ((V)(x0_152)), ((V)(y0_153))), ((V)(((ToNum(Call(a_156, V.Undef, ((V)((x0_152 + 1D))), ((V)(y0_153)))) - ToNum(Call(a_156, V.Undef, ((V)(x0_152)), ((V)(y0_153))))) * fx_154))));
b_158 = Add(Call(a_156, V.Undef, ((V)(x0_152)), ((V)((y0_153 + 1D)))), ((V)(((ToNum(Call(a_156, V.Undef, ((V)((x0_152 + 1D))), ((V)((y0_153 + 1D))))) - ToNum(Call(a_156, V.Undef, ((V)(x0_152)), ((V)((y0_153 + 1D)))))) * fx_154))));
return Add(t_157, ((V)(((ToNum(b_158) - ToNum(t_157)) * fy_155))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_105 = Call(oct_104, V.Undef, ((V)(32D)));
o2_106 = Call(oct_104, V.Undef, ((V)(64D)));
{
double y_169 = 0;
y_169 = 0D;
while (true) {
if (!((y_169 < S_98))) break;
{
double X_171 = 0;
X_171 = 0D;
while (true) {
if (!((X_171 < S_98))) break;
double v_173 = 0;
double k_174 = 0;
v_173 = (ToNum(Add(Call(o1_105, V.Undef, ((V)(X_171)), ((V)(y_169))), Call(o2_106, V.Undef, ((V)(X_171)), ((V)(y_169))))) / 2D);
k_174 = (((y_169 * S_98) + X_171) * 4D);
SetIdx(GetC(im_101, "data", ref _ic110[16]), (k_174 + 3D), ((V)(Round(((0.2 * 255D) * v_173)))));
X_171++;
}
}
y_169++;
}
}
InvokeC(x_100, "putImageData", ref _mc111[10], im_101, ((V)(0D)), ((V)(0D)));
B_107 = 1024D;
cb_108 = InvokeC(GV("document", ref _ic110[17]), "createElement", ref _mc111[11], ((V)("canvas")));
SetC(cb_108, "width", SetC(cb_108, "height", ((V)(B_107)), ref _ic110[18]), ref _ic110[19]);
xb_109 = InvokeC(cb_108, "getContext", ref _mc111[12], ((V)("2d")));
SetC(xb_109, "fillStyle", InvokeC(xb_109, "createPattern", ref _mc111[13], cv_99, ((V)("repeat"))), ref _ic110[20]);
InvokeC(xb_109, "fillRect", ref _mc111[14], ((V)(0D)), ((V)(0D)), ((V)(B_107)), ((V)(B_107)));
FAB_58 = InvokeC(cb_108, "toDataURL", ref _mc111[15], ((V)("image/png")));
} catch (System.Exception _ex175) {
V e_176 = default;
e_176 = Caught(_ex175);
FAB_58 = ((V)(""));
}
return FAB_58;
return default;
}, 0, "fabric", false);
bakeGrain_61 = Fn((V _self177, int _argc178, V svg_184, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc204 = _mc;
IC[] _ic205 = _ic;
V els_185 = default;
V id_186 = default;
V f_187 = default;
V t_188 = default;
V im_189 = default;
V cm_190 = default;
V top_191 = default;
if (_self177.IsNullish) _self177 = GlobalV;
if ((!(Truthy(svg_184)) || !(Truthy(Call(fabric_59, V.Undef))))) {
return default;
}
els_185 = InvokeC(new ArrBuilder().Spread(InvokeC(svg_184, "querySelectorAll", ref _mc204[19], ((V)("[filter]")))).V, "filter", ref _mc204[20], Fn((V _arrowThis199, int _argc192, V e_198, V _a195, V _a196, V _a197, V[] _rest193) => {
MC[] _mc201 = _mc;
V id_200 = default;
id_200 = GetI((InvokeC(InvokeC(e_198, "getAttribute", ref _mc201[16], ((V)("filter"))), "match", ref _mc201[17], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")) is var _t202 && Truthy(_t202) ? _t202 : Arr()), 1);
return (id_200 is var _t203 && !Truthy(_t203) ? _t203 : Call(isGrain_60, V.Undef, InvokeC(svg_184, "getElementById", ref _mc201[18], id_200)));
return default;
}, 1, "", true));
if (!(Truthy(GetLen(els_185)))) {
return default;
}
id_186 = GetI(InvokeC(InvokeC(GetI(els_185, 0), "getAttribute", ref _mc204[21], ((V)("filter"))), "match", ref _mc204[22], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")), 1);
f_187 = InvokeC(svg_184, "getElementById", ref _mc204[23], id_186);
t_188 = InvokeC(f_187, "querySelector", ref _mc204[24], ((V)("feTurbulence")));
im_189 = InvokeC(GV("document", ref _ic205[21]), "createElementNS", ref _mc204[25], ((V)("http://www.w3.org/2000/svg")), ((V)("feImage")));
InvokeC(Arr(Arr(((V)("href")), FAB_58), Arr(((V)("x")), ((V)((-30D)))), Arr(((V)("y")), ((V)((-30D)))), Arr(((V)("width")), ((V)(160D))), Arr(((V)("height")), ((V)(160D))), Arr(((V)("preserveAspectRatio")), ((V)("none")))), "forEach", ref _mc204[27], Fn((V _arrowThis217, int _argc206, V _a208, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc218 = _mc;
V a_214 = default;
V v_216 = default;
{ V _t212 = ListOf(_a208);
{ V _t213 = GetIdx(_t212, 0D);
a_214 = _t213; }
{ V _t215 = GetIdx(_t212, 1D);
v_216 = _t215; }
}
return InvokeC(im_189, "setAttribute", ref _mc218[26], a_214, v_216);
}, 1, "", true));
cm_190 = GetC(t_188, "nextElementSibling", ref _ic205[22]);
InvokeC(t_188, "replaceWith", ref _mc204[28], im_189);
if (Truthy((cm_190 is var _t219 && !Truthy(_t219) ? _t219 : (SEqS(GetC(cm_190, "tagName", ref _ic205[23]), "feColorMatrix") ? V.True : V.False)))) {
InvokeC(cm_190, "remove", ref _mc204[29]);
}
top_191 = GetC(GetI(els_185, 0), "parentNode", ref _ic205[24]);
while ((!SEq(top_191, svg_184) && !(Truthy(InvokeC(els_185, "every", ref _mc204[31], Fn((V _arrowThis227, int _argc220, V e_226, V _a223, V _a224, V _a225, V[] _rest221) => {
MC[] _mc228 = _mc;
return InvokeC(top_191, "contains", ref _mc228[30], e_226);
}, 1, "", true)))))) {
top_191 = GetC(top_191, "parentNode", ref _ic205[25]);
}
if (SEq(top_191, svg_184)) {
InvokeC(els_185, "forEach", ref _mc204[33], Fn((V _arrowThis236, int _argc229, V e_235, V _a232, V _a233, V _a234, V[] _rest230) => {
MC[] _mc237 = _mc;
return InvokeC(e_235, "setAttribute", ref _mc237[32], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_186).S(")").End())));
}, 1, "", true));
return default;
}
InvokeC(els_185, "forEach", ref _mc204[35], Fn((V _arrowThis245, int _argc238, V e_244, V _a241, V _a242, V _a243, V[] _rest239) => {
MC[] _mc246 = _mc;
return InvokeC(e_244, "removeAttribute", ref _mc246[34], ((V)("filter")));
}, 1, "", true));
InvokeC(top_191, "setAttribute", ref _mc204[36], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_186).S(")").End())));
return default;
}, 1, "bakeGrain", false);
addStates_62 = Fn((V _self247, int _argc248, V _a250, V _a251, V _a252, V _a253, V[] _rest249) => {
MC[] _mc273 = _mc;
IC[] _ic272 = _ic;
V AR_254 = default;
V ER_255 = default;
if (_self247.IsNullish) _self247 = GlobalV;
AR_254 = Fn((V _arrowThis263, int _argc256, V K_262, V _a259, V _a260, V _a261, V[] _rest257) => {
return Lit(ref _sh[1], _ln[1], K_262, K_262);
}, 1, "", true);
ER_255 = Fn((V _arrowThis271, int _argc264, V K_270, V _a267, V _a268, V _a269, V[] _rest265) => {
return Lit(ref _sh[2], _ln[2], K_270, K_270);
}, 1, "", true);
Object_assign(GetC(GetC(window_43, "RiveRig", ref _ic272[26]), "PRE", ref _ic272[27]), Lit(ref _sh[8], _ln[8], Lit(ref _sh[3], _ln[3], ((V)(1D)), ((V)(0D)), ((V)(6D)), ((V)(34D)), ((V)(950D)), Arr(((V)(2.6)), ((V)(3D))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[4], _ln[4], ((V)(7D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(620D)), Arr(((V)(2D)), ((V)(3.6))), Arr(((V)("#ffffff")), ((V)("#fdf3ff")), ((V)("#efe4ff"))), ((V)("dot"))), Lit(ref _sh[5], _ln[5], ((V)(1D)), ((V)(9D)), ((V)((-16D))), ((V)((-3D))), ((V)(1200D)), Arr(((V)(1.6)), ((V)(2D))), ((V)("heart"))), Lit(ref _sh[6], _ln[6], ((V)(6D)), ((V)(30D)), ((V)((-10D))), ((V)(0D)), ((V)(700D)), Arr(((V)(3.2)), ((V)(5D))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a"))), ((V)("star"))), Lit(ref _sh[7], _ln[7], ((V)(6D)), ((V)(30D)), ((V)((-6D))), ((V)((-4D))), ((V)(560D)), Arr(((V)(2.2)), ((V)(3.8))), ((V)("bubble")))));
InvokeC(GetC(window_43, "RiveRig", ref _ic272[28]), "add", ref _mc273[37], Lit(ref _sh[16], _ln[16], Lit(ref _sh[9], _ln[9], ((V)(2400D)), ((V)(220D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.14))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.55)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.55))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.7))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_255, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).Spread(Call(AR_254, V.Undef, Arr(Arr(((V)(0D)), ((V)((-14D))))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-2.4))), ((V)("s"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(1800D)), ((V)(2.4)), ((V)("s"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("s"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-3D))), ((V)("s"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(1800D)), ((V)(3D)), ((V)("s"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("s"))))).V), Lit(ref _sh[10], _ln[10], ((V)(850D)), ((V)(160D)), ((V)("hopSad")), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.14)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.45))), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(1D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.5)), ((V)("io"))))).Spread(Call(ER_255, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-18D))), ((V)("o")))))).Spread(Call(AR_254, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-14D))), ((V)("o")))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.95))), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.95)))), Arr(((V)(610D)), ((V)(0.95)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.95))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(480D)), ((V)((-1D)))), Arr(((V)(580D)), ((V)(1D)), ((V)("io"))), Arr(((V)(760D)), ((V)(1D))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[11], _ln[11], ((V)(320D)), ((V)(90D)), NewObj(4).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.08))), Arr(((V)(90D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(200D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(320D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(3D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0D)), ((V)("i"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(320D)), ((V)(0D))))).Spread(Call(ER_255, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(10D)), ((V)("o"))), Arr(((V)(320D)), ((V)(0D)), ((V)("io")))))).V), Lit(ref _sh[12], _ln[12], ((V)(620D)), ((V)(90D)), NewObj(6).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0.18)), ((V)("o"))), Arr(((V)(180D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(300D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(420D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(1D)), ((V)("o"))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(620D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(1D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(1D))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(620D)), ((V)(0D))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(260D)), ((V)(6D)), ((V)("io"))), Arr(((V)(400D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(520D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_254, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(30D)), ((V)("o"))), Arr(((V)(400D)), ((V)(24D))), Arr(((V)(620D)), ((V)(0D)), ((V)("io")))))).V), Lit(ref _sh[13], _ln[13], ((V)(560D)), ((V)(60D)), NewObj(3).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(1D)), ((V)("o"))), Arr(((V)(380D)), ((V)(1D))), Arr(((V)(560D)), ((V)(0D)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(400D)), ((V)(0.8))), Arr(((V)(560D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_255, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(420D)), ((V)((-10D)))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))))).V), Lit(ref _sh[15], _ln[15], ((V)(2000D)), ((V)(80D)), Lit(ref _sh[14], _ln[14], Arr(Arr(((V)(0D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(0.6)))), Arr(Arr(((V)(0D)), ((V)(0.6)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(18D)), ((V)("io"))), Arr(((V)(500D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(750D)), ((V)(18D)), ((V)("io"))), Arr(((V)(1000D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(1250D)), ((V)(18D)), ((V)("io"))), Arr(((V)(1500D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(1750D)), ((V)(12D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))))));
return default;
}, 0, "addStates", false);
mount_66 = Fn((V _self274, int _argc275, V c_281, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc283 = _mc;
IC[] _ic282 = _ic;
if (_self274.IsNullish) _self274 = GlobalV;
SetC(c_281, "sh", InvokeC(GV("document", ref _ic282[29]), "createElement", ref _mc283[38], ((V)("div"))), ref _ic282[30]);
SetC(GetC(c_281, "sh", ref _ic282[31]), "className", ((V)("sh")), ref _ic282[32]);
SetC(GetC(GetC(c_281, "sh", ref _ic282[33]), "style", ref _ic282[34]), "opacity", ((V)("0")), ref _ic282[35]);
InvokeC(board_52, "appendChild", ref _mc283[39], GetC(c_281, "sh", ref _ic282[36]));
SetC(c_281, "el", InvokeC(GV("document", ref _ic282[37]), "createElement", ref _mc283[40], ((V)("div"))), ref _ic282[38]);
SetC(GetC(c_281, "el", ref _ic282[39]), "className", ((V)("ch")), ref _ic282[40]);
SetC(c_281, "inner", InvokeC(GV("document", ref _ic282[41]), "createElement", ref _mc283[41], ((V)("div"))), ref _ic282[42]);
InvokeC(GetC(c_281, "el", ref _ic282[44]), "appendChild", ref _mc283[42], GetC(c_281, "inner", ref _ic282[43]));
InvokeC(board_52, "appendChild", ref _mc283[43], GetC(c_281, "el", ref _ic282[45]));
SetC(GetC(GetC(c_281, "el", ref _ic282[46]), "style", ref _ic282[47]), "opacity", ((V)("0")), ref _ic282[48]);
if (Truthy(GetC(window_43, "__rgI", ref _ic282[49]))) {
DeleteK(GetC(window_43, "__rgI", ref _ic282[50]), GetC(c_281, "key", ref _ic282[51]));
}
SetC(c_281, "ctrl", InvokeC(GetC(window_43, "RiveRig", ref _ic282[54]), "mount", ref _mc283[44], GetC(c_281, "inner", ref _ic282[52]), GetC(c_281, "key", ref _ic282[53]), Lit(ref _sh[17], _ln[17], (false ? V.True : V.False))), ref _ic282[55]);
SetC(c_281, "I", GetC(GetC(c_281, "ctrl", ref _ic282[56]), "_I", ref _ic282[57]), ref _ic282[58]);
SetC(c_281, "t0", InvokeC(GV("performance", ref _ic282[59]), "now", ref _mc283[45]), ref _ic282[60]);
return default;
}, 1, "mount", false);
unmount_67 = Fn((V _self284, int _argc285, V c_291, V _a288, V _a289, V _a290, V[] _rest286) => {
MC[] _mc293 = _mc;
IC[] _ic292 = _ic;
if (_self284.IsNullish) _self284 = GlobalV;
if (Truthy(GetC(c_291, "ctrl", ref _ic292[61]))) {
InvokeC(GetC(c_291, "ctrl", ref _ic292[62]), "destroy", ref _mc293[46]);
}
if (Truthy(GetC(c_291, "el", ref _ic292[63]))) {
InvokeC(GetC(c_291, "el", ref _ic292[64]), "remove", ref _mc293[47]);
}
if (Truthy(GetC(c_291, "sh", ref _ic292[65]))) {
InvokeC(GetC(c_291, "sh", ref _ic292[66]), "remove", ref _mc293[48]);
}
Call(GV("clearInterval", ref _ic292[69]), V.Undef, GetC(c_291, "sweat", ref _ic292[68]));
return default;
}, 1, "unmount", false);
measure_68 = Fn((V _self294, int _argc295, V c_301, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc306 = _mc;
IC[] _ic305 = _ic;
V svg_302 = default;
V sh_303 = default;
V b_304 = default;
if (_self294.IsNullish) _self294 = GlobalV;
svg_302 = InvokeC(GetC(c_301, "inner", ref _ic305[70]), "querySelector", ref _mc306[49], ((V)("svg")));
if (!(Truthy(svg_302))) {
return V.Null;
}
sh_303 = new ArrBuilder().Spread(InvokeC(svg_302, "querySelectorAll", ref _mc306[50], ((V)("ellipse[fill=\"#6a1b9a\"]")))).V;
InvokeC(sh_303, "forEach", ref _mc306[51], Fn((V _arrowThis314, int _argc307, V e_313, V _a310, V _a311, V _a312, V[] _rest308) => {
IC[] _ic315 = _ic;
return SetC(GetC(e_313, "style", ref _ic315[71]), "display", ((V)("none")), ref _ic315[72]);
}, 1, "", true));
b_304 = V.Null;
try {
b_304 = InvokeC(svg_302, "getBBox", ref _mc306[52]);
} catch (System.Exception _ex316) {
V e_317 = default;
e_317 = Caught(_ex316);

}
InvokeC(sh_303, "forEach", ref _mc306[53], Fn((V _arrowThis325, int _argc318, V e_324, V _a321, V _a322, V _a323, V[] _rest319) => {
IC[] _ic326 = _ic;
return SetC(GetC(e_324, "style", ref _ic326[73]), "display", ((V)("")), ref _ic326[74]);
}, 1, "", true));
if ((!(Truthy(b_304)) || !(GtN(GetC(b_304, "width", ref _ic305[75]), 1D)))) {
return V.Null;
}
return Lit(ref _sh[18], _ln[18], Add(GetC(b_304, "x", ref _ic305[76]), ((V)((ToNum(GetC(b_304, "width", ref _ic305[77])) / 2D)))), Add(GetC(b_304, "y", ref _ic305[78]), GetC(b_304, "height", ref _ic305[79])), GetC(b_304, "width", ref _ic305[80]), GetC(b_304, "y", ref _ic305[81]));
return default;
}, 1, "measure", false);
ready_69 = Fn((V _self327, int _argc328, V c_334, V _a331, V _a332, V _a333, V[] _rest329) => {
MC[] _mc338 = _mc;
IC[] _ic336 = _ic;
V bb_335 = default;
if (_self327.IsNullish) _self327 = GlobalV;
if (Truthy(GetC(c_334, "bb", ref _ic336[82]))) {
return (true ? V.True : V.False);
}
if (!(Truthy(GetC(c_334, "I", ref _ic336[83])))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(GetC(c_334, "I", ref _ic336[84]), "generic", ref _ic336[85]) is var _t337 && !Truthy(_t337) ? _t337 : (!(Truthy(GetC(GetC(c_334, "I", ref _ic336[86]), "ready", ref _ic336[87]))) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
InvokeC(GetC(c_334, "ctrl", ref _ic336[88]), "_pose", ref _mc338[54], ((V)("idle")), ((V)(0D)));
bb_335 = Call(measure_68, V.Undef, c_334);
if (!(Truthy(bb_335))) {
return (false ? V.True : V.False);
}
SetC(c_334, "bb", bb_335, ref _ic336[89]);
Call(bakeGrain_61, V.Undef, InvokeC(GetC(c_334, "inner", ref _ic336[90]), "querySelector", ref _mc338[55], ((V)("svg"))));
return (true ? V.True : V.False);
return default;
}, 1, "ready", false);
draw_71 = Fn((V _self339, int _argc340, V c_346, V now_347, V _a344, V _a345, V[] _rest341) => {
MC[] _mc366 = _mc;
IC[] _ic361 = _ic;
V m_348 = default;
double s_349 = 0;
double k_350 = 0;
V x_351 = default;
V y_352 = default;
double up_353 = 0;
V z_354 = default;
double o_355 = 0;
double bw_356 = 0;
double hi_357 = 0;
double w_358 = 0;
double h_359 = 0;
double f_360 = 0;
if (_self339.IsNullish) _self339 = GlobalV;
if ((!(Truthy(GetC(c_346, "bb", ref _ic361[91]))) || !(Truthy(GetC(c_346, "el", ref _ic361[92]))))) {
return default;
}
m_348 = (GetC(c_346, "cur", ref _ic361[93]) is var _t362 && Truthy(_t362) ? _t362 : NewObj(0).V);
s_349 = ((ToNum(GetC(c_346, "s", ref _ic361[94])) * ToNum((GetC(m_348, "k", ref _ic361[96]).IsNullish ? ((V)(1D)) : GetC(m_348, "k", ref _ic361[95])))) * ToNum((GetC(c_346, "k", ref _ic361[98]).IsNullish ? ((V)(1D)) : GetC(c_346, "k", ref _ic361[97]))));
k_350 = ((ToNum(GetC(c_346, "W", ref _ic361[99])) * s_349) / ToNum(GetC(GetC(c_346, "bb", ref _ic361[100]), "bw", ref _ic361[101])));
x_351 = Add(GetC(c_346, "x", ref _ic361[102]), (GetC(m_348, "dx", ref _ic361[103]) is var _t363 && Truthy(_t363) ? _t363 : ((V)(0D))));
y_352 = Add(GetC(c_346, "y", ref _ic361[104]), (GetC(m_348, "dy", ref _ic361[105]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0D))));
up_353 = Max(0D, ToNum((GetC(m_348, "up", ref _ic361[106]) is var _t365 && Truthy(_t365) ? _t365 : ((V)(0D)))));
SetC(GetC(GetC(c_346, "el", ref _ic361[111]), "style", ref _ic361[112]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(x_351) - (ToNum(GetC(GetC(c_346, "bb", ref _ic361[107]), "cx", ref _ic361[108])) * k_350)))), "toFixed", ref _mc366[56], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(y_352) - up_353) - (ToNum(GetC(GetC(c_346, "bb", ref _ic361[109]), "gy", ref _ic361[110])) * k_350)))), "toFixed", ref _mc366[57], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(k_350)), "toFixed", ref _mc366[58], ((V)(4D)))).S(")").End())), ref _ic361[113]);
z_354 = (!GetC(m_348, "z", ref _ic361[116]).IsNullish ? GetC(m_348, "z", ref _ic361[114]) : GetC(c_346, "z", ref _ic361[115]));
SetC(GetC(GetC(c_346, "el", ref _ic361[117]), "style", ref _ic361[118]), "zIndex", ((V)(ToStrS(z_354))), ref _ic361[119]);
o_355 = (ToNum(GetC(c_346, "o", ref _ic361[120])) * ToNum((GetC(m_348, "o", ref _ic361[122]).IsNullish ? ((V)(1D)) : GetC(m_348, "o", ref _ic361[121]))));
SetC(GetC(GetC(c_346, "el", ref _ic361[123]), "style", ref _ic361[124]), "opacity", ((V)(ToStrS(((V)((Round((o_355 * 100D)) / 100D)))))), ref _ic361[125]);
SetC(c_346, "kNow", ((V)(k_350)), ref _ic361[126]);
bw_356 = (ToNum(GetC(c_346, "W", ref _ic361[127])) * s_349);
hi_357 = (up_353 / bw_356);
w_358 = (((bw_356 * 0.94) * (1D + (H368(ToNum((GetC(c_346, "sqNow", ref _ic361[128]) is var _t367 && Truthy(_t367) ? _t367 : ((V)(0D)))), (-0.45), 0.4) * 0.45))) * (1D - H368((hi_357 / 1.2), 0D, 0.6)));
h_359 = (w_358 * 0.2);
f_360 = ((1D - H368((hi_357 / 0.9), 0D, 1D)) * ToNum((GetC(m_348, "sh", ref _ic361[130]).IsNullish ? ((V)(1D)) : GetC(m_348, "sh", ref _ic361[129]))));
SetC(GetC(GetC(c_346, "sh", ref _ic361[131]), "style", ref _ic361[132]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(x_351) - (w_358 / 2D)))), "toFixed", ref _mc366[59], ((V)(2D)))).S("px,").V(InvokeC(((V)((ToNum(y_352) - (h_359 * 0.55)))), "toFixed", ref _mc366[60], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((w_358 / 100D))), "toFixed", ref _mc366[61], ((V)(4D)))).S(",").V(InvokeC(((V)((h_359 / 100D))), "toFixed", ref _mc366[62], ((V)(4D)))).S(")").End())), ref _ic361[133]);
SetC(GetC(GetC(c_346, "sh", ref _ic361[134]), "style", ref _ic361[135]), "zIndex", ((V)(ToStrS(((V)((ToNum(z_354) - 1D)))))), ref _ic361[136]);
SetC(GetC(GetC(c_346, "sh", ref _ic361[137]), "style", ref _ic361[138]), "opacity", ((V)(ToStrS(((V)((Round((((o_355 * f_360) * SH_O_70) * 100D)) / 100D)))))), ref _ic361[139]);
return default;
}, 2, "draw", false);
start_72 = Fn((V _self372, int _argc373, V c_379, V mv_380, V _a377, V _a378, V[] _rest374) => {
MC[] _mc382 = _mc;
IC[] _ic381 = _ic;
if (_self372.IsNullish) _self372 = GlobalV;
SetC(mv_380, "t0", Add(InvokeC(GV("performance", ref _ic381[140]), "now", ref _mc382[63]), (GetC(mv_380, "delay", ref _ic381[141]) is var _t383 && Truthy(_t383) ? _t383 : ((V)(0D)))), ref _ic381[142]);
PushC(GetC(c_379, "moves", ref _ic381[143]), ref _mc382[64], mv_380);
Call(kick_88, V.Undef);
return mv_380;
return default;
}, 2, "start", false);
stopMoves_73 = Fn((V _self384, int _argc385, V c_391, V kind_392, V _a389, V _a390, V[] _rest386) => {
MC[] _mc403 = _mc;
IC[] _ic402 = _ic;
if (_self384.IsNullish) _self384 = GlobalV;
SetC(c_391, "moves", InvokeC(GetC(c_391, "moves", ref _ic402[145]), "filter", ref _mc403[65], Fn((V _arrowThis400, int _argc393, V m_399, V _a396, V _a397, V _a398, V[] _rest394) => {
IC[] _ic401 = _ic;
return ((Truthy(kind_392) ? !SEq(GetC(m_399, "kind", ref _ic401[144]), kind_392) : false) ? V.True : V.False);
}, 1, "", true)), ref _ic402[146]);
return default;
}, 2, "stopMoves", false);
leg_79 = Fn((V _self404, int _argc405, V c_411, V L_412, V from_413, V dir_414, V[] _rest406) => {
IC[] _ic426 = _ic;
V D_416 = default;
V go_417 = default;
V H_418 = default;
double g_419 = 0;
V dx_420 = default;
V dy_421 = default;
V ease_422 = default;
V crouch_423 = default;
V arms_424 = default;
V lean_425 = default;
V onDone_415 = default;
if (_self404.IsNullish) _self404 = GlobalV;
onDone_415 = (_argc405 > 4 ? _rest406[0] : V.Undef);
D_416 = GetC(L_412, "ms", ref _ic426[147]);
go_417 = (!GetC(L_412, "go", ref _ic426[150]).IsNullish ? GetC(L_412, "go", ref _ic426[148]) : ((V)((Truthy(GetC(L_412, "boing", ref _ic426[149])) ? SPRING_76 : WIND_75))));
H_418 = GetC(L_412, "h", ref _ic426[151]);
g_419 = (ToNum(D_416) * ToNum(go_417));
dx_420 = (Truthy(GetK(DIRS_82, dir_414)) ? GetI(GetK(DIRS_82, dir_414), 0) : ((V)(0D)));
dy_421 = (Truthy(GetK(DIRS_82, dir_414)) ? GetI(GetK(DIRS_82, dir_414), 1) : ((V)(0D)));
ease_422 = Fn((V _arrowThis434, int _argc427, V u_433, V _a430, V _a431, V _a432, V[] _rest428) => {
double f_435 = 0;
f_435 = H368(((ToNum(u_433) - ToNum(go_417)) / (1D - ToNum(go_417))), 0D, 1D);
return ((V)(H438(f_435, H436(f_435), 0.35)));
return default;
}, 1, "", true);
crouch_423 = (Truthy(GetC(L_412, "boing", ref _ic426[152])) ? Arr(Arr(((V)(0D)), ((V)(END_SQ_77))), Arr(((V)((g_419 * 0.5))), ((V)(0.3)), ((V)("o"))), Arr(((V)(g_419)), ((V)(0.24)), ((V)("io"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.08)))), ((V)((-0.34))), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.56))), ((V)((-0.05))), ((V)("io"))), Arr(((V)((ToNum(D_416) * 0.86))), ((V)((-0.16))), ((V)("io"))), Arr(D_416, ((V)(END_SQ_77)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_419 * 0.65))), ((V)(0.32)), ((V)("io"))), Arr(((V)(g_419)), ((V)(0.29)), ((V)("io"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.07)))), ((V)((-0.34))), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.62))), ((V)((-0.05))), ((V)("io"))), Arr(((V)((ToNum(D_416) * 0.88))), ((V)((-0.16))), ((V)("io"))), Arr(D_416, ((V)(END_SQ_77)), ((V)("io")))));
arms_424 = (Truthy(GetC(L_412, "boing", ref _ic426[153])) ? Arr(Arr(((V)(0D)), ((V)(END_ARMS_78))), Arr(((V)((g_419 * 0.5))), ((V)((-12D))), ((V)("o"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.08)))), ((V)(50D)), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.75))), ((V)(30D)), ((V)("io"))), Arr(D_416, ((V)(END_ARMS_78)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_419 * 0.65))), ((V)((-24D))), ((V)("io"))), Arr(((V)(g_419)), ((V)((-22D))), ((V)("io"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.08)))), ((V)(52D)), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.72))), ((V)(30D)), ((V)("io"))), Arr(D_416, ((V)(END_ARMS_78)), ((V)("io")))));
lean_425 = (Truthy(GetC(L_412, "boing", ref _ic426[154])) ? Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(g_419)), ((V)(0.6)), ((V)("io"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.1)))), ((V)(1D)), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.7))), ((V)(0.45)), ((V)("io"))), Arr(D_416, ((V)(0D)), ((V)("io")))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((g_419 * 0.65))), ((V)((-0.6))), ((V)("io"))), Arr(((V)(g_419)), ((V)((-0.5))), ((V)("io"))), Arr(((V)((g_419 + (ToNum(D_416) * 0.1)))), ((V)(1D)), ((V)("o"))), Arr(((V)((ToNum(D_416) * 0.7))), ((V)(0.45)), ((V)("io"))), Arr(D_416, ((V)(0D)), ((V)("io")))));
return Call(start_72, V.Undef, c_411, NewObj(4).Put("kind", ((V)("hop"))).Put("dur", D_416).Put("run", Fn((V _self442, int _argc443, V c_449, V t_450, V _a447, V _a448, V[] _rest444) => {
IC[] _ic455 = _ic;
double u_451 = 0;
V e_452 = default;
double air_453 = 0;
V ln_454 = default;
if (_self442.IsNullish) _self442 = GlobalV;
u_451 = H368((ToNum(t_450) / ToNum(D_416)), 0D, 1D);
e_452 = Call(ease_422, V.Undef, ((V)(u_451)));
SetC(c_449, "x", Call(lerp_54, V.Undef, GetC(from_413, "x", ref _ic455[157]), GetC(L_412, "x", ref _ic455[158]), e_452), ref _ic455[159]);
SetC(c_449, "y", Call(lerp_54, V.Undef, GetC(from_413, "y", ref _ic455[162]), GetC(L_412, "y", ref _ic455[163]), e_452), ref _ic455[164]);
SetC(c_449, "s", Call(lerp_54, V.Undef, GetC(from_413, "s", ref _ic455[167]), GetC(L_412, "s", ref _ic455[168]), e_452), ref _ic455[169]);
air_453 = (H456(((u_451 - ToNum(go_417)) / (1D - ToNum(go_417)))) * (Truthy(GetC(L_412, "boing", ref _ic455[170])) ? 1.15 : 1D));
ln_454 = Call(kv_56, V.Undef, lean_425, t_450);
return Lit(ref _sh[20], _ln[20], ((V)(Max(ToNum(GetC(from_413, "z", ref _ic455[171])), ToNum(GetC(L_412, "z", ref _ic455[172]))))), ((V)((ToNum(H_418) * air_453))), Lit(ref _sh[19], _ln[19], Call(kv_56, V.Undef, crouch_423, t_450), Call(kv_56, V.Undef, arms_424, t_450), Call(kv_56, V.Undef, arms_424, t_450), ((V)(((ToNum(ln_454) * 11D) * ToNum(dx_420)))), ((V)(((ToNum(ln_454) * 3D) * ToNum(dx_420)))), ((V)((((-ToNum(ln_454)) * 0.55) * ToNum(dy_421)))), ((V)(((ToNum(ln_454) * 0.7) * ToNum(dy_421))))));
return default;
}, 2, "run", false)).Put("done", onDone_415).V);
return default;
}, 5, "leg", false);
land_80 = Fn((V _self458, int _argc459, V c_465, V _a462, V _a463, V _a464, V[] _rest460) => {
IC[] _ic473 = _ic;
double D_470 = 0;
V sq_471 = default;
V arms_472 = default;
V sq0_467 = default;
V arms0_469 = default;
if (_self458.IsNullish) _self458 = GlobalV;
{ V _t466 = _a462; if (_t466.IsUndef) _t466 = ((V)(END_SQ_77));
sq0_467 = _t466; }
{ V _t468 = _a463; if (_t468.IsUndef) _t468 = ((V)(END_ARMS_78));
arms0_469 = _t468; }
D_470 = 460D;
sq_471 = Arr(Arr(((V)(0D)), sq0_467), Arr(((V)(50D)), ((V)(0.34)), ((V)("o"))), Arr(((V)(150D)), ((V)((-0.14))), ((V)("io"))), Arr(((V)(250D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(D_470)), ((V)(0D)), ((V)("io"))));
arms_472 = Arr(Arr(((V)(0D)), arms0_469), Arr(((V)(60D)), ((V)((-22D))), ((V)("o"))), Arr(((V)(200D)), ((V)(10D)), ((V)("io"))), Arr(((V)(D_470)), ((V)(0D)), ((V)("io"))));
Call(stopMoves_73, V.Undef, c_465, ((V)("land")));
if (Truthy((GetC(c_465, "I", ref _ic473[173]) is var _t474 && !Truthy(_t474) ? _t474 : GetC(c_465, "bb", ref _ic473[174])))) {
Call(burst_85, V.Undef, c_465, ((V)("hopDust")), ((V)("feet")));
}
Call(start_72, V.Undef, c_465, NewObj(3).Put("kind", ((V)("land"))).Put("dur", ((V)(D_470))).Put("run", Fn((V _self475, int _argc476, V c_482, V t_483, V _a480, V _a481, V[] _rest477) => {
if (_self475.IsNullish) _self475 = GlobalV;
return Lit(ref _sh[22], _ln[22], Lit(ref _sh[21], _ln[21], Call(kv_56, V.Undef, sq_471, t_483), Call(kv_56, V.Undef, arms_472, t_483), Call(kv_56, V.Undef, arms_472, t_483)));
return default;
}, 2, "run", false)).V);
return default;
}, 3, "land", false);
faceTo_81 = Fn((V _self484, int _argc485, V c_491, V dir_492, V _a489, V _a490, V[] _rest486) => {
IC[] _ic495 = _ic;
V to_493 = default;
V from_494 = default;
if (_self484.IsNullish) _self484 = GlobalV;
to_493 = (SEqN(dir_492, 1D) ? ((V)(0.55)) : (SEqN(dir_492, 3D) ? ((V)((-0.55))) : ((SEqN(dir_492, 0D) || SEqN(dir_492, 2D)) ? ((V)(0D)) : GetC(c_491, "face", ref _ic495[175]))));
if (SEq(to_493, GetC(c_491, "face", ref _ic495[176]))) {
return default;
}
from_494 = GetC(c_491, "face", ref _ic495[177]);
SetC(c_491, "face", to_493, ref _ic495[178]);
Call(stopMoves_73, V.Undef, c_491, ((V)("face")));
Call(start_72, V.Undef, c_491, NewObj(4).Put("kind", ((V)("face"))).Put("dur", ((V)(140D))).Put("keep", (true ? V.True : V.False)).Put("run", Fn((V _self496, int _argc497, V c_503, V t_504, V _a501, V _a502, V[] _rest498) => {
IC[] _ic505 = _ic;
if (_self496.IsNullish) _self496 = GlobalV;
SetC(c_503, "faceNow", Call(lerp_54, V.Undef, from_494, to_493, ((V)(H436((ToNum(t_504) / 140D))))), ref _ic505[179]);
return NewObj(0).V;
return default;
}, 2, "run", false)).V);
return default;
}, 2, "faceTo", false);
hearts_84 = Fn((V _self506, int _argc507, V c_513, V n_514, V every_515, V _a512, V[] _rest508) => {
IC[] _ic536 = _ic;
if (_self506.IsNullish) _self506 = GlobalV;
{
double i_516 = 0;
i_516 = 0D;
while (true) {
if (!(Lt(((V)(i_516)), n_514))) break;
Call(GV("setTimeout", ref _ic536[184]), V.Undef, Fn((V _arrowThis533, int _argc527, V _a529, V _a530, V _a531, V _a532, V[] _rest528) => {
IC[] _ic534 = _ic;
if (Truthy((GetC(c_513, "I", ref _ic534[182]) is var _t535 && !Truthy(_t535) ? _t535 : GetC(c_513, "bb", ref _ic534[183])))) {
Call(burst_85, V.Undef, c_513, ((V)("hopHeart")), ((V)("head")), ((V)(1D)));
}
return default;
}, 0, "", true), ((V)((i_516 * ToNum(every_515)))));
i_516++;
}
}
return default;
}, 3, "hearts", false);
burst_85 = Fn((V _self537, int _argc538, V c_544, V kind_545, V where_546, V n_547, V[] _rest539) => {
IC[] _ic551 = _ic;
V b_548 = default;
V W_549 = default;
V p_550 = default;
if (_self537.IsNullish) _self537 = GlobalV;
b_548 = GetC(c_544, "bb", ref _ic551[185]);
W_549 = (GetC(GetC(c_544, "I", ref _ic551[186]), "W", ref _ic551[187]) is var _t552 && Truthy(_t552) ? _t552 : NewObj(0).V);
p_550 = (SEqS(where_546, "feet") ? Arr(GetC(b_548, "cx", ref _ic551[188]), ((V)((ToNum(GetC(b_548, "gy", ref _ic551[189])) - 2D)))) : (SEqS(where_546, "head") ? Arr(GetC(b_548, "cx", ref _ic551[190]), Add(GetC(b_548, "top", ref _ic551[191]), ((V)(4D)))) : (SEqS(where_546, "temple") ? Arr(Add(GetC(b_548, "cx", ref _ic551[192]), ((V)((ToNum(GetC(b_548, "bw", ref _ic551[193])) * 0.34)))), Add(GetC(b_548, "top", ref _ic551[194]), ((V)((ToNum(GetC(b_548, "bw", ref _ic551[195])) * 0.2))))) : (GetK(W_549, where_546) is var _t553 && Truthy(_t553) ? _t553 : Arr(((V)(50D)), ((V)(50D)))))));
try {
V e_554 = default;
e_554 = GetC(GetC(window_43, "RiveRig", ref _ic551[196]), "emit", ref _ic551[197]);
if (Truthy(e_554)) {
Call(e_554, V.Undef, GetC(c_544, "I", ref _ic551[198]), kind_545, p_550, n_547);
}
} catch (System.Exception _ex555) {
V x_556 = default;
x_556 = Caught(_ex555);

}
return default;
}, 4, "burst", false);
frame_87 = Fn((V _self557, int _argc558, V _a560, V _a561, V _a562, V _a563, V[] _rest559) => {
MC[] _mc568 = _mc;
IC[] _ic567 = _ic;
V now_564 = default;
V busy_565 = default;
V allReady_566 = default;
if (_self557.IsNullish) _self557 = GlobalV;
now_564 = InvokeC(GV("performance", ref _ic567[199]), "now", ref _mc568[66]);
busy_565 = (false ? V.True : V.False);
allReady_566 = (true ? V.True : V.False);
{
foreach (V _k569 in new JsIter(InvokeC(C_63, "values", ref _mc568[67]))) {
V c_570 = default;
c_570 = _k569;
V ext_571 = default;
V cur_572 = default;
V list_573 = default;
V kept_574 = default;
if (!(Truthy(Call(ready_69, V.Undef, c_570)))) {
if (((((ToNum(now_564) - ToNum(GetC(c_570, "t0", ref _ic567[200]))) > 9000D) && !castTag_65.IsNullish) && !SEq(GetC(api_83, "_sent", ref _ic567[201]), castTag_65))) {
SetC(api_83, "_sent", castTag_65, ref _ic567[202]);
Call(post_51, V.Undef, Lit(ref _sh[23], _ln[23], ((V)("cast")), castTag_65, (false ? V.True : V.False), GetC(c_570, "key", ref _ic567[203])));
}
allReady_566 = (false ? V.True : V.False);
busy_565 = (((ToNum(now_564) - ToNum(GetC(c_570, "t0", ref _ic567[204]))) < 9000D) ? V.True : V.False);
continue;
}
ext_571 = NewObj(0).V;
cur_572 = Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)));
list_573 = GetC(c_570, "moves", ref _ic567[205]);
SetC(c_570, "moves", Arr(), ref _ic567[206]);
kept_574 = InvokeC(list_573, "filter", ref _mc568[71], Fn((V _arrowThis582, int _argc575, V m_581, V _a578, V _a579, V _a580, V[] _rest576) => {
MC[] _mc586 = _mc;
IC[] _ic585 = _ic;
double t_583 = 0;
V r_584 = default;
t_583 = (ToNum(now_564) - ToNum(GetC(m_581, "t0", ref _ic585[207])));
if ((t_583 < 0D)) {
if (Truthy(GetC(m_581, "before", ref _ic585[208]))) {
cur_572 = Object_assign(cur_572, GetC(m_581, "before", ref _ic585[209]));
}
return (true ? V.True : V.False);
}
if (Ge(((V)(t_583)), GetC(m_581, "dur", ref _ic585[210]))) {
if (Truthy(GetC(m_581, "run", ref _ic585[211]))) {
InvokeC(m_581, "run", ref _mc586[68], c_570, GetC(m_581, "dur", ref _ic585[212]));
}
if (Truthy(GetC(m_581, "done", ref _ic585[213]))) {
InvokeC(m_581, "done", ref _mc586[69]);
}
return (false ? V.True : V.False);
}
r_584 = (InvokeC(m_581, "run", ref _mc586[70], c_570, ((V)(t_583))) is var _t587 && Truthy(_t587) ? _t587 : NewObj(0).V);
if (Truthy(GetC(r_584, "dx", ref _ic585[214]))) {
OpSetC(cur_572, "dx", 0, GetC(r_584, "dx", ref _ic585[215]), ref _ic585[216]);
}
if (Truthy(GetC(r_584, "dy", ref _ic585[217]))) {
OpSetC(cur_572, "dy", 0, GetC(r_584, "dy", ref _ic585[218]), ref _ic585[219]);
}
if (Truthy(GetC(r_584, "up", ref _ic585[220]))) {
SetC(cur_572, "up", Add((GetC(cur_572, "up", ref _ic585[221]) is var _t588 && Truthy(_t588) ? _t588 : ((V)(0D))), GetC(r_584, "up", ref _ic585[222])), ref _ic585[223]);
}
if (!GetC(r_584, "sh", ref _ic585[224]).IsNullish) {
SetC(cur_572, "sh", ((V)((ToNum((GetC(cur_572, "sh", ref _ic585[226]).IsNullish ? ((V)(1D)) : GetC(cur_572, "sh", ref _ic585[225]))) * ToNum(GetC(r_584, "sh", ref _ic585[227]))))), ref _ic585[228]);
}
if (!GetC(r_584, "k", ref _ic585[229]).IsNullish) {
SetC(cur_572, "k", ((V)((ToNum((GetC(cur_572, "k", ref _ic585[231]).IsNullish ? ((V)(1D)) : GetC(cur_572, "k", ref _ic585[230]))) * ToNum(GetC(r_584, "k", ref _ic585[232]))))), ref _ic585[233]);
}
if (!GetC(r_584, "o", ref _ic585[234]).IsNullish) {
SetC(cur_572, "o", ((V)((ToNum((GetC(cur_572, "o", ref _ic585[236]).IsNullish ? ((V)(1D)) : GetC(cur_572, "o", ref _ic585[235]))) * ToNum(GetC(r_584, "o", ref _ic585[237]))))), ref _ic585[238]);
}
if (!GetC(r_584, "z", ref _ic585[239]).IsNullish) {
SetC(cur_572, "z", GetC(r_584, "z", ref _ic585[240]), ref _ic585[241]);
}
if (Truthy(GetC(r_584, "ext", ref _ic585[242]))) {
{
foreach (V _k589 in ForInKeys(GetC(r_584, "ext", ref _ic585[243]))) {
V k_590 = default;
k_590 = _k589;
SetK(ext_571, k_590, Add((GetK(ext_571, k_590) is var _t591 && Truthy(_t591) ? _t591 : ((V)(0D))), GetK(GetC(r_584, "ext", ref _ic585[244]), k_590)));
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
SetC(c_570, "moves", InvokeC(kept_574, "concat", ref _mc568[72], GetC(c_570, "moves", ref _ic567[245])), ref _ic567[246]);
if (Truthy(GetLen(GetC(c_570, "moves", ref _ic567[247])))) {
busy_565 = (true ? V.True : V.False);
}
SetC(ext_571, "turn", Add((GetC(ext_571, "turn", ref _ic567[248]) is var _t592 && Truthy(_t592) ? _t592 : ((V)(0D))), GetC(c_570, "faceNow", ref _ic567[249])), ref _ic567[250]);
if (!GetC(ext_571, "sq", ref _ic567[251]).IsNullish) {
SetC(ext_571, "sq", ((V)(H368(ToNum(GetC(ext_571, "sq", ref _ic567[252])), (-0.45), 0.4))), ref _ic567[253]);
}
SetC(c_570, "sqNow", (GetC(ext_571, "sq", ref _ic567[254]) is var _t593 && Truthy(_t593) ? _t593 : ((V)(0D))), ref _ic567[255]);
if (Truthy(GetC(cur_572, "up", ref _ic567[256]))) {
V u_594 = default;
u_594 = Call(toU_74, V.Undef, c_570, GetC(cur_572, "up", ref _ic567[257]));
SetC(ext_571, "lift", Add((GetC(ext_571, "lift", ref _ic567[258]) is var _t595 && Truthy(_t595) ? _t595 : ((V)(0D))), u_594), ref _ic567[259]);
SetC(ext_571, "sk", Add((GetC(ext_571, "sk", ref _ic567[260]) is var _t596 && Truthy(_t596) ? _t596 : ((V)(0D))), u_594), ref _ic567[261]);
}
SetC(c_570, "cur", cur_572, ref _ic567[262]);
if (Truthy(GetC(c_570, "ctrl", ref _ic567[263]))) {
InvokeC(GetC(c_570, "ctrl", ref _ic567[264]), "ext", ref _mc568[73], ext_571);
}
Call(draw_71, V.Undef, c_570, now_564);
}
}
if (Truthy((((allReady_566 is var _t597 && !Truthy(_t597) ? _t597 : (!castTag_65.IsNullish ? V.True : V.False)) is var _t598 && !Truthy(_t598) ? _t598 : GetC(C_63, "size", ref _ic567[265])) is var _t599 && !Truthy(_t599) ? _t599 : (!(Truthy(GetC(api_83, "_sent", ref _ic567[266]))) ? V.True : V.False)))) {
SetC(api_83, "_sent", castTag_65, ref _ic567[267]);
Call(post_51, V.Undef, Lit(ref _sh[25], _ln[25], ((V)("cast")), castTag_65, (true ? V.True : V.False)));
}
if (Truthy(busy_565)) {
Call(GV("requestAnimationFrame", ref _ic567[268]), V.Undef, frame_87);
} else {
running_86 = (false ? V.True : V.False);
}
return default;
}, 0, "frame", false);
kick_88 = Fn((V _self600, int _argc601, V _a603, V _a604, V _a605, V _a606, V[] _rest602) => {
IC[] _ic607 = _ic;
if (_self600.IsNullish) _self600 = GlobalV;
if (!(Truthy(running_86))) {
running_86 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic607[269]), V.Undef, frame_87);
}
return default;
}, 0, "kick", false);
post_51 = Fn((V _arrowThis615, int _argc608, V m_614, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc618 = _mc;
IC[] _ic617 = _ic;
V s_616 = default;
s_616 = InvokeC(GV("JSON", ref _ic617[270]), "stringify", ref _mc618[74], m_614);
if (Truthy(GetC(window_43, "ReactNativeWebView", ref _ic617[271]))) {
InvokeC(GetC(window_43, "ReactNativeWebView", ref _ic617[272]), "postMessage", ref _mc618[75], s_616);
} else {
PushC(SetC(window_43, "__hopOut", (GetC(window_43, "__hopOut", ref _ic617[273]) is var _t619 && Truthy(_t619) ? _t619 : Arr()), ref _ic617[274]), ref _mc618[76], m_614);
}
return default;
}, 1, "", true);
board_52 = InvokeC(GV("document", ref _ic620[275]), "getElementById", ref _mc621[77], ((V)("board")));
clamp_53 = Fn((V _arrowThis628, int _argc622, V v_371, V a_369, V b_370, V _a627, V[] _rest623) => {
return ((V)(Max(ToNum(a_369), Min(ToNum(b_370), ToNum(v_371)))));
}, 3, "", true);
lerp_54 = Fn((V _arrowThis635, int _argc629, V a_439, V b_440, V t_441, V _a634, V[] _rest630) => {
return Add(a_439, ((V)(((ToNum(b_440) - ToNum(a_439)) * ToNum(t_441)))));
}, 3, "", true);
SM_55 = Fn((V _arrowThis642, int _argc636, V x_437, V _a639, V _a640, V _a641, V[] _rest637) => {
x_437 = ((V)(H368(ToNum(x_437), 0D, 1D)));
return ((V)(((ToNum(x_437) * ToNum(x_437)) * (3D - (2D * ToNum(x_437))))));
return default;
}, 1, "", true);
kv_56 = V.Null;
parab_57 = Fn((V _arrowThis649, int _argc643, V u_457, V _a646, V _a647, V _a648, V[] _rest644) => {
return ((V)(((LeN(u_457, 0D) || GeN(u_457, 1D)) ? 0D : ((4D * ToNum(u_457)) * (1D - ToNum(u_457))))));
}, 1, "", true);
FAB_58 = V.Null;
isGrain_60 = Fn((V _arrowThis657, int _argc650, V f_656, V _a653, V _a654, V _a655, V[] _rest651) => {
MC[] _mc658 = _mc;
return (((f_656 is var _t659 && !Truthy(_t659) ? _t659 : InvokeC(f_656, "querySelector", ref _mc658[78], ((V)("feTurbulence")))) is var _t660 && !Truthy(_t660) ? _t660 : (!(Truthy(InvokeC(f_656, "querySelector", ref _mc658[79], ((V)("feDisplacementMap"))))) ? V.True : V.False)) is var _t661 && !Truthy(_t661) ? _t661 : InvokeC(f_656, "querySelector", ref _mc658[80], ((V)("feBlend[mode=\"multiply\"]"))));
}, 1, "", true);
C_63 = New(GV("Map", ref _ic620[276]));
origin_64 = Arr(((V)(0D)), ((V)(0D)));
castTag_65 = V.Null;
SH_O_70 = 0.6;
toU_74 = Fn((V _arrowThis670, int _argc662, V c_668, V dp_669, V _a666, V _a667, V[] _rest663) => {
IC[] _ic671 = _ic;
return ((V)((Truthy(GetC(c_668, "kNow", ref _ic671[278])) ? (ToNum(dp_669) / ToNum(GetC(c_668, "kNow", ref _ic671[277]))) : 0D)));
}, 2, "", true);
WIND_75 = 0.33;
SPRING_76 = 0.12;
END_SQ_77 = (-0.14);
END_ARMS_78 = 22D;
DIRS_82 = Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(0D))));
api_83 = NewObj(14).Put("origin", Fn((V _self672, int _argc673, V x_679, V y_680, V _a677, V _a678, V[] _rest674) => {
if (_self672.IsNullish) _self672 = GlobalV;
origin_64 = Arr(x_679, y_680);
return default;
}, 2, "origin", false)).Put("cast", Fn((V _self681, int _argc682, V list_688, V tag_689, V _a686, V _a687, V[] _rest683) => {
MC[] _mc700 = _mc;
IC[] _ic701 = _ic;
V ids_690 = default;
if (_self681.IsNullish) _self681 = GlobalV;
castTag_65 = tag_689;
ids_690 = New(GV("Set", ref _ic701[280]), InvokeC(list_688, "map", ref _mc700[81], Fn((V _arrowThis698, int _argc691, V c_697, V _a694, V _a695, V _a696, V[] _rest692) => {
IC[] _ic699 = _ic;
return GetC(c_697, "id", ref _ic699[279]);
}, 1, "", true)));
{
foreach (V _k702 in new JsIter(C_63)) {
V id_703 = default;
V c_704 = default;
{ V _t705 = ListOf(_k702);
{ V _t706 = GetIdx(_t705, 0D);
id_703 = _t706; }
{ V _t707 = GetIdx(_t705, 1D);
c_704 = _t707; }
}
if (!(Truthy(InvokeC(ids_690, "has", ref _mc700[82], id_703)))) {
Call(unmount_67, V.Undef, c_704);
InvokeC(C_63, "delete", ref _mc700[83], id_703);
}
}
}
{
foreach (V _k708 in new JsIter(list_688)) {
V it_709 = default;
it_709 = _k708;
V c_710 = default;
c_710 = InvokeC(C_63, "get", ref _mc700[84], GetC(it_709, "id", ref _ic701[281]));
if (Truthy((c_710 is var _t711 && !Truthy(_t711) ? _t711 : (!SEq(GetC(c_710, "key", ref _ic701[282]), GetC(it_709, "key", ref _ic701[283])) ? V.True : V.False)))) {
Call(unmount_67, V.Undef, c_710);
InvokeC(C_63, "delete", ref _mc700[85], GetC(it_709, "id", ref _ic701[284]));
c_710 = V.Null;
}
if (!(Truthy(c_710))) {
c_710 = Lit(ref _sh[26], _ln[26], GetC(it_709, "id", ref _ic701[285]), GetC(it_709, "key", ref _ic701[286]), Arr(), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)));
InvokeC(C_63, "set", ref _mc700[86], GetC(it_709, "id", ref _ic701[287]), c_710);
Call(mount_66, V.Undef, c_710);
}
Object_assign(c_710, Lit(ref _sh[27], _ln[27], GetC(it_709, "W", ref _ic701[288]), Add(GetC(it_709, "x", ref _ic701[289]), GetI(origin_64, 0)), Add(GetC(it_709, "y", ref _ic701[290]), GetI(origin_64, 1)), GetC(it_709, "s", ref _ic701[291]), GetC(it_709, "z", ref _ic701[292]), (GetC(it_709, "o", ref _ic701[294]).IsNullish ? ((V)(1D)) : GetC(it_709, "o", ref _ic701[293]))));
SetC(c_710, "moves", Arr(), ref _ic701[295]);
SetC(c_710, "cur", V.Null, ref _ic701[296]);
}
}
Call(kick_88, V.Undef);
return default;
}, 2, "cast", false)).Put("place", Fn((V _self712, int _argc713, V id_719, V p_720, V _a717, V _a718, V[] _rest714) => {
MC[] _mc722 = _mc;
IC[] _ic732 = _ic;
V c_721 = default;
if (_self712.IsNullish) _self712 = GlobalV;
c_721 = InvokeC(C_63, "get", ref _mc722[87], id_719);
if (!(Truthy(c_721))) {
return default;
}
SetC(c_721, "moves", InvokeC(GetC(c_721, "moves", ref _ic732[298]), "filter", ref _mc722[88], Fn((V _arrowThis730, int _argc723, V m_729, V _a726, V _a727, V _a728, V[] _rest724) => {
IC[] _ic731 = _ic;
return GetC(m_729, "keep", ref _ic731[297]);
}, 1, "", true)), ref _ic732[299]);
Object_assign(c_721, Lit(ref _sh[28], _ln[28], Add(GetC(p_720, "x", ref _ic732[300]), GetI(origin_64, 0)), Add(GetC(p_720, "y", ref _ic732[301]), GetI(origin_64, 1)), GetC(p_720, "s", ref _ic732[302]), GetC(p_720, "z", ref _ic732[303])));
if (!GetC(p_720, "o", ref _ic732[304]).IsNullish) {
SetC(c_721, "o", GetC(p_720, "o", ref _ic732[305]), ref _ic732[306]);
}
SetC(c_721, "k", ((V)(1D)), ref _ic732[307]);
Call(kick_88, V.Undef);
return default;
}, 2, "place", false)).Put("show", Fn((V _self733, int _argc734, V id_740, V o_741, V _a738, V _a739, V[] _rest735) => {
MC[] _mc743 = _mc;
IC[] _ic744 = _ic;
V c_742 = default;
if (_self733.IsNullish) _self733 = GlobalV;
c_742 = InvokeC(C_63, "get", ref _mc743[89], id_740);
if (Truthy(c_742)) {
SetC(c_742, "o", o_741, ref _ic744[308]);
Call(kick_88, V.Undef);
}
return default;
}, 2, "show", false)).Put("enter", Fn((V _self745, int _argc746, V id_752, V p_753, V delay_754, V pop_755, V[] _rest747) => {
MC[] _mc758 = _mc;
IC[] _ic759 = _ic;
V c_756 = default;
double D_757 = 0;
if (_self745.IsNullish) _self745 = GlobalV;
c_756 = InvokeC(C_63, "get", ref _mc758[90], id_752);
if (!(Truthy(c_756))) {
return default;
}
Call(GV("clearInterval", ref _ic759[311]), V.Undef, GetC(c_756, "sweat", ref _ic759[310]));
SetC(c_756, "moves", Arr(), ref _ic759[312]);
Object_assign(c_756, Lit(ref _sh[29], _ln[29], Add(GetC(p_753, "x", ref _ic759[313]), GetI(origin_64, 0)), Add(GetC(p_753, "y", ref _ic759[314]), GetI(origin_64, 1)), GetC(p_753, "s", ref _ic759[315]), GetC(p_753, "z", ref _ic759[316]), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)(0D))));
if (Truthy(GetC(c_756, "ctrl", ref _ic759[317]))) {
InvokeC(GetC(c_756, "ctrl", ref _ic759[318]), "play", ref _mc758[91], ((V)("idle")));
}
D_757 = (Truthy(pop_755) ? 340D : 460D);
Call(start_72, V.Undef, c_756, NewObj(5).Put("kind", ((V)("enter"))).Put("delay", delay_754).Put("dur", ((V)(D_757))).Put("before", Lit(ref _sh[30], _ln[30], ((V)(0D)))).Put("run", Fn((V _self760, int _argc761, V c_767, V t_768, V _a765, V _a766, V[] _rest762) => {
IC[] _ic771 = _ic;
V fall_769 = default;
if (_self760.IsNullish) _self760 = GlobalV;
if (Truthy(pop_755)) {
double u_770 = 0;
u_770 = (ToNum(t_768) / D_757);
return Lit(ref _sh[32], _ln[32], ((V)((0.3 + (0.7 * ToNum(Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_757 * 0.7))), ((V)(1.12)), ((V)("o"))), Arr(((V)(D_757)), ((V)(1D)), ((V)("io")))), t_768)))))), ((V)(H368((u_770 * 3D), 0D, 1D))), Lit(ref _sh[31], _ln[31], Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_757 * 0.5))), ((V)((-0.2))), ((V)("o"))), Arr(((V)((D_757 * 0.8))), ((V)(0.1)), ((V)("io"))), Arr(((V)(D_757)), ((V)(0D)), ((V)("io")))), t_768)));
}
fall_769 = Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)((D_757 * 0.62))), ((V)(0D)), ((V)("i"))), Arr(((V)(D_757)), ((V)(0D)))), t_768);
return Lit(ref _sh[34], _ln[34], ((V)(H368((ToNum(t_768) / 120D), 0D, 1D))), ((V)(((90D * ToNum(GetC(c_767, "s", ref _ic771[319]))) * ToNum(fall_769)))), Lit(ref _sh[33], _ln[33], Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.2)))), Arr(((V)((D_757 * 0.62))), ((V)((-0.25))), ((V)("i"))), Arr(((V)((D_757 * 0.7))), ((V)(0.4)), ((V)("o"))), Arr(((V)((D_757 * 0.85))), ((V)((-0.1))), ((V)("io"))), Arr(((V)(D_757)), ((V)(0D)), ((V)("io")))), t_768), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(40D))), Arr(((V)((D_757 * 0.62))), ((V)(40D))), Arr(((V)((D_757 * 0.75))), ((V)((-14D))), ((V)("o"))), Arr(((V)(D_757)), ((V)(0D)), ((V)("io")))), t_768), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(40D))), Arr(((V)((D_757 * 0.62))), ((V)(40D))), Arr(((V)((D_757 * 0.75))), ((V)((-14D))), ((V)("o"))), Arr(((V)(D_757)), ((V)(0D)), ((V)("io")))), t_768)));
return default;
}, 2, "run", false)).V);
return default;
}, 4, "enter", false)).Put("hop", Fn((V _self772, int _argc773, V id_779, V legs_780, V dir_781, V _a778, V[] _rest774) => {
MC[] _mc786 = _mc;
IC[] _ic787 = _ic;
V c_782 = default;
V E_783 = default;
double i_784 = 0;
V next_785 = default;
if (_self772.IsNullish) _self772 = GlobalV;
c_782 = InvokeC(C_63, "get", ref _mc786[92], id_779);
if (!(Truthy(c_782))) {
return default;
}
if (Truthy((GetC(c_782, "hopEnd", ref _ic787[320]) is var _t797 && !Truthy(_t797) ? _t797 : InvokeC(GetC(c_782, "moves", ref _ic787[322]), "some", ref _mc786[93], Fn((V _arrowThis795, int _argc788, V m_794, V _a791, V _a792, V _a793, V[] _rest789) => {
IC[] _ic796 = _ic;
return (SEqS(GetC(m_794, "kind", ref _ic796[321]), "hop") ? V.True : V.False);
}, 1, "", true))))) {
Object_assign(c_782, GetC(c_782, "hopEnd", ref _ic787[323]));
Call(land_80, V.Undef, c_782);
}
SetC(c_782, "hopEnd", V.Null, ref _ic787[324]);
SetC(c_782, "moves", InvokeC(GetC(c_782, "moves", ref _ic787[327]), "filter", ref _mc786[94], Fn((V _arrowThis805, int _argc798, V m_804, V _a801, V _a802, V _a803, V[] _rest799) => {
IC[] _ic806 = _ic;
return ((SEqS(GetC(m_804, "kind", ref _ic806[325]), "land") ? V.True : V.False) is var _t807 && Truthy(_t807) ? _t807 : GetC(m_804, "keep", ref _ic806[326]));
}, 1, "", true)), ref _ic787[328]);
if (Truthy(((GetC(c_782, "ctrl", ref _ic787[329]) is var _t808 && !Truthy(_t808) ? _t808 : GetC(c_782, "I", ref _ic787[330])) is var _t809 && !Truthy(_t809) ? _t809 : (!SEqS(GetC(GetC(GetC(c_782, "I", ref _ic787[331]), "cur", ref _ic787[332]), "name", ref _ic787[333]), "idle") ? V.True : V.False)))) {
InvokeC(GetC(c_782, "ctrl", ref _ic787[334]), "play", ref _mc786[95], ((V)("idle")));
}
if (GeN(dir_781, 0D)) {
Call(faceTo_81, V.Undef, c_782, dir_781);
}
if (!(Truthy(GetLen(legs_780)))) {
return default;
}
E_783 = GetIdx(legs_780, (ToNum(GetLen(legs_780)) - 1D));
SetC(c_782, "hopEnd", Lit(ref _sh[35], _ln[35], Add(GetC(E_783, "x", ref _ic787[335]), GetI(origin_64, 0)), Add(GetC(E_783, "y", ref _ic787[336]), GetI(origin_64, 1)), GetC(E_783, "s", ref _ic787[337]), GetC(E_783, "z", ref _ic787[338])), ref _ic787[339]);
i_784 = 0D;
next_785 = Fn((V _arrowThis816, int _argc810, V _a812, V _a813, V _a814, V _a815, V[] _rest811) => {
IC[] _ic820 = _ic;
V L_817 = default;
V from_818 = default;
V last_819 = default;
if (Ge(((V)(i_784)), GetLen(legs_780))) {
return default;
}
L_817 = Object_assign(NewObj(0).V, GetIdx(legs_780, i_784));
OpSetC(L_817, "x", 0, GetI(origin_64, 0), ref _ic820[340]);
OpSetC(L_817, "y", 0, GetI(origin_64, 1), ref _ic820[341]);
from_818 = Lit(ref _sh[36], _ln[36], GetC(c_782, "x", ref _ic820[342]), GetC(c_782, "y", ref _ic820[343]), GetC(c_782, "s", ref _ic820[344]), GetC(c_782, "z", ref _ic820[345]));
last_819 = ((i_784 == (ToNum(GetLen(legs_780)) - 1D)) ? V.True : V.False);
i_784++;
if (Truthy(((GetC(L_817, "boing", ref _ic820[346]) is var _t821 && !Truthy(_t821) ? _t821 : GetC(c_782, "I", ref _ic820[347])) is var _t822 && !Truthy(_t822) ? _t822 : GetC(c_782, "bb", ref _ic820[348])))) {
Call(burst_85, V.Undef, c_782, ((V)("hopPop")), ((V)("feet")));
}
Call(leg_79, V.Undef, c_782, L_817, from_818, dir_781, Fn((V _arrowThis829, int _argc823, V _a825, V _a826, V _a827, V _a828, V[] _rest824) => {
IC[] _ic830 = _ic;
SetC(c_782, "x", GetC(L_817, "x", ref _ic830[349]), ref _ic830[350]);
SetC(c_782, "y", GetC(L_817, "y", ref _ic830[351]), ref _ic830[352]);
SetC(c_782, "s", GetC(L_817, "s", ref _ic830[353]), ref _ic830[354]);
SetC(c_782, "z", GetC(L_817, "z", ref _ic830[355]), ref _ic830[356]);
if (Truthy(last_819)) {
SetC(c_782, "hopEnd", V.Null, ref _ic830[357]);
Call(land_80, V.Undef, c_782);
}
Call(next_785, V.Undef);
return default;
}, 0, "", true));
return default;
}, 0, "", true);
Call(next_785, V.Undef);
return default;
}, 3, "hop", false)).Put("bump", Fn((V _self831, int _argc832, V id_838, V dx_839, V dy_840, V shake_841, V[] _rest833) => {
MC[] _mc845 = _mc;
IC[] _ic846 = _ic;
V c_842 = default;
double D_843 = 0;
double side_844 = 0;
if (_self831.IsNullish) _self831 = GlobalV;
c_842 = InvokeC(C_63, "get", ref _mc845[96], id_838);
if (!(Truthy(c_842))) {
return default;
}
if (Truthy((shake_841 is var _t847 && !Truthy(_t847) ? _t847 : GetC(c_842, "ctrl", ref _ic846[358])))) {
InvokeC(GetC(c_842, "ctrl", ref _ic846[359]), "play", ref _mc845[97], ((V)("hopOops")));
}
D_843 = (Truthy(shake_841) ? 620D : 380D);
side_844 = Sign(ToNum(dx_839));
Call(start_72, V.Undef, c_842, NewObj(3).Put("kind", ((V)("bump"))).Put("dur", ((V)(D_843))).Put("run", Fn((V _self848, int _argc849, V c_855, V t_856, V _a853, V _a854, V[] _rest850) => {
V @out_857 = default;
V no_858 = default;
V squish_859 = default;
if (_self848.IsNullish) _self848 = GlobalV;
@out_857 = Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0D)), ((V)("io")))), t_856);
no_858 = (Truthy(shake_841) ? Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0D))), Arr(((V)(220D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(320D)), ((V)((-0.8))), ((V)("io"))), Arr(((V)(420D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(520D)), ((V)((-0.25))), ((V)("io"))), Arr(((V)(D_843)), ((V)(0D)), ((V)("io")))), t_856) : ((V)(0D)));
squish_859 = (Truthy(shake_841) ? Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(1D)), ((V)("o"))), Arr(((V)(180D)), ((V)(0D)), ((V)("io")))), t_856) : ((V)(0D)));
return Lit(ref _sh[38], _ln[38], ((V)((ToNum(dx_839) * ToNum(@out_857)))), ((V)((ToNum(dy_840) * ToNum(@out_857)))), Lit(ref _sh[37], _ln[37], no_858, ((V)((ToNum(squish_859) * (NumTruthy(side_844) ? 0.18 : 0.32)))), ((V)((((-side_844) * ToNum(squish_859)) * 9D))), ((V)((((-side_844) * ToNum(squish_859)) * 2.5))), no_858));
return default;
}, 2, "run", false)).V);
return default;
}, 4, "bump", false)).Put("pickup", Fn((V _self860, int _argc861, V id_867, V tx_868, V ty_869, V ms_870, V[] _rest862) => {
MC[] _mc877 = _mc;
IC[] _ic878 = _ic;
V c_871 = default;
V D_872 = default;
double go_873 = 0;
V from_874 = default;
V to_875 = default;
double kEnd_876 = 0;
if (_self860.IsNullish) _self860 = GlobalV;
c_871 = InvokeC(C_63, "get", ref _mc877[98], id_867);
if (!(Truthy(c_871))) {
return default;
}
SetC(c_871, "moves", Arr(), ref _ic878[360]);
if (Truthy(GetC(c_871, "ctrl", ref _ic878[361]))) {
InvokeC(GetC(c_871, "ctrl", ref _ic878[362]), "play", ref _mc877[99], ((V)("hopJoy")));
}
Call(hearts_84, V.Undef, c_871, ((V)(2D)), ((V)(160D)));
D_872 = (ms_870 is var _t879 && Truthy(_t879) ? _t879 : ((V)(760D)));
go_873 = (ToNum(D_872) * 0.34);
from_874 = Lit(ref _sh[39], _ln[39], GetC(c_871, "x", ref _ic878[363]), GetC(c_871, "y", ref _ic878[364]));
to_875 = Lit(ref _sh[40], _ln[40], Add(tx_868, GetI(origin_64, 0)), Add(ty_869, GetI(origin_64, 1)));
kEnd_876 = (Truthy(GetC(c_871, "bb", ref _ic878[367])) ? Max(0.15, (26D / (ToNum(GetC(c_871, "W", ref _ic878[365])) * ToNum(GetC(c_871, "s", ref _ic878[366]))))) : 0.3);
Call(start_72, V.Undef, c_871, NewObj(4).Put("kind", ((V)("pickup"))).Put("dur", D_872).Put("run", Fn((V _self880, int _argc881, V c_887, V t_888, V _a885, V _a886, V[] _rest882) => {
IC[] _ic892 = _ic;
double u_889 = 0;
double hopUp_890 = 0;
double fly_891 = 0;
if (_self880.IsNullish) _self880 = GlobalV;
u_889 = (LtN(t_888, go_873) ? 0D : H436(((ToNum(t_888) - go_873) / (ToNum(D_872) - go_873))));
SetC(c_887, "x", Call(lerp_54, V.Undef, GetC(from_874, "x", ref _ic892[370]), GetC(to_875, "x", ref _ic892[371]), ((V)(u_889))), ref _ic892[372]);
SetC(c_887, "y", Call(lerp_54, V.Undef, GetC(from_874, "y", ref _ic892[375]), GetC(to_875, "y", ref _ic892[376]), ((V)(u_889))), ref _ic892[377]);
hopUp_890 = (H456((ToNum(t_888) / (go_873 * 0.9))) * 26D);
fly_891 = (H456(((ToNum(t_888) - go_873) / (ToNum(D_872) - go_873))) * 60D);
return Lit(ref _sh[42], _ln[42], (LtN(t_888, go_873) ? GetC(c_887, "z", ref _ic892[378]) : ((V)(90D))), ((V)(H438(1D, kEnd_876, u_889))), ((V)((LtN(t_888, (ToNum(D_872) * 0.8)) ? 1D : (1D - ((ToNum(t_888) - (ToNum(D_872) * 0.8)) / (ToNum(D_872) * 0.2)))))), ((V)(((hopUp_890 + fly_891) * ToNum(GetC(c_887, "s", ref _ic892[379]))))), ((V)((1D - H436(((ToNum(t_888) - go_873) / (ToNum(D_872) * 0.2)))))), Lit(ref _sh[41], _ln[41], Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_873 * 0.15))), ((V)(0.3)), ((V)("io"))), Arr(((V)((go_873 * 0.32))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((go_873 * 0.8))), ((V)((-0.05))), ((V)("io"))), Arr(((V)(go_873)), ((V)(0.25)), ((V)("o"))), Arr(((V)((go_873 * 1.15))), ((V)((-0.3))), ((V)("o"))), Arr(D_872, ((V)(0D)), ((V)("io")))), t_888), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_873 * 0.3))), ((V)(50D)), ((V)("o"))), Arr(D_872, ((V)(40D)))), t_888), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_873 * 0.3))), ((V)(50D)), ((V)("o"))), Arr(D_872, ((V)(40D)))), t_888), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((go_873 * 0.3))), ((V)(8D)), ((V)("io"))), Arr(((V)((go_873 * 0.6))), ((V)((-8D))), ((V)("io"))), Arr(((V)(go_873)), ((V)(0D)), ((V)("io")))), t_888), Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(go_873)), ((V)(0D))), Arr(((V)((ToNum(D_872) * 0.9))), ((V)(360D)), ((V)("io"))), Arr(D_872, ((V)(360D)))), t_888)));
return default;
}, 2, "run", false)).Put("done", Fn((V _self893, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
IC[] _ic900 = _ic;
if (_self893.IsNullish) _self893 = GlobalV;
SetC(c_871, "o", ((V)(0D)), ref _ic900[380]);
SetC(c_871, "x", GetC(to_875, "x", ref _ic900[381]), ref _ic900[382]);
SetC(c_871, "y", GetC(to_875, "y", ref _ic900[383]), ref _ic900[384]);
return default;
}, 0, "done", false)).V);
return default;
}, 4, "pickup", false)).Put("restore", Fn((V _self901, int _argc902, V id_908, V p_909, V _a906, V _a907, V[] _rest903) => {
MC[] _mc912 = _mc;
IC[] _ic913 = _ic;
V c_910 = default;
double D_911 = 0;
if (_self901.IsNullish) _self901 = GlobalV;
c_910 = InvokeC(C_63, "get", ref _mc912[100], id_908);
if (!(Truthy(c_910))) {
return default;
}
SetC(c_910, "moves", Arr(), ref _ic913[385]);
Object_assign(c_910, Lit(ref _sh[43], _ln[43], Add(GetC(p_909, "x", ref _ic913[386]), GetI(origin_64, 0)), Add(GetC(p_909, "y", ref _ic913[387]), GetI(origin_64, 1)), GetC(p_909, "s", ref _ic913[388]), GetC(p_909, "z", ref _ic913[389]), ((V)(1D)), ((V)(1D))));
if (Truthy(GetC(c_910, "ctrl", ref _ic913[390]))) {
InvokeC(GetC(c_910, "ctrl", ref _ic913[391]), "play", ref _mc912[101], ((V)("idle")));
}
D_911 = 300D;
Call(start_72, V.Undef, c_910, NewObj(3).Put("kind", ((V)("enter"))).Put("dur", ((V)(D_911))).Put("run", Fn((V _self914, int _argc915, V c_921, V t_922, V _a919, V _a920, V[] _rest916) => {
if (_self914.IsNullish) _self914 = GlobalV;
return Lit(ref _sh[44], _ln[44], ((V)((0.3 + (0.7 * ToNum(Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((D_911 * 0.7))), ((V)(1.12)), ((V)("o"))), Arr(((V)(D_911)), ((V)(1D)), ((V)("io")))), t_922)))))));
return default;
}, 2, "run", false)).V);
return default;
}, 2, "restore", false)).Put("win", Fn((V _self923, int _argc924, V id_930, V ms_931, V _a928, V _a929, V[] _rest925) => {
MC[] _mc939 = _mc;
IC[] _ic940 = _ic;
V c_932 = default;
V D_933 = default;
V lift_934 = default;
V sq_935 = default;
V arm_936 = default;
V tilt_937 = default;
V spin_938 = default;
if (_self923.IsNullish) _self923 = GlobalV;
c_932 = InvokeC(C_63, "get", ref _mc939[102], id_930);
if (!(Truthy(c_932))) {
return default;
}
if (Truthy(GetC(c_932, "ctrl", ref _ic940[392]))) {
InvokeC(GetC(c_932, "ctrl", ref _ic940[393]), "play", ref _mc939[103], ((V)("hopJoy")));
}
D_933 = (ms_931 is var _t941 && Truthy(_t941) ? _t941 : ((V)(1800D)));
Call(faceTo_81, V.Undef, c_932, ((V)(2D)));
lift_934 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.05))), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.145))), ((V)(34D)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.24))), ((V)(0D)), ((V)("i"))), Arr(((V)((ToNum(D_933) * 0.34))), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.45))), ((V)(40D)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.56))), ((V)(0D)), ((V)("i"))), Arr(((V)((ToNum(D_933) * 0.64))), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.8))), ((V)(62D)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.95))), ((V)(0D)), ((V)("i"))), Arr(D_933, ((V)(0D))));
sq_935 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.04))), ((V)(0.22)), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.08))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.2))), ((V)((-0.08))), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.25))), ((V)(0.26)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.31))), ((V)(0.2)), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.37))), ((V)((-0.3))), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.5))), ((V)((-0.08))), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.56))), ((V)(0.26)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.62))), ((V)(0.24)), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.68))), ((V)((-0.36))), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.86))), ((V)((-0.1))), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.95))), ((V)(0.28)), ((V)("o"))), Arr(D_933, ((V)(0.06)), ((V)("io"))));
arm_936 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.08))), ((V)(46D)), ((V)("o"))), Arr(((V)((ToNum(D_933) * 0.9))), ((V)(46D))), Arr(D_933, ((V)(10D)), ((V)("io"))));
tilt_937 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.13))), ((V)(7D)), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.27))), ((V)(0D)), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.43))), ((V)((-7D))), ((V)("io"))), Arr(((V)((ToNum(D_933) * 0.57))), ((V)(0D)), ((V)("io"))));
spin_938 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.68))), ((V)(0D))), Arr(((V)((ToNum(D_933) * 0.92))), ((V)(360D)), ((V)("io"))), Arr(D_933, ((V)(360D))));
Call(start_72, V.Undef, c_932, NewObj(4).Put("kind", ((V)("win"))).Put("dur", D_933).Put("run", Fn((V _self942, int _argc943, V c_949, V t_950, V _a947, V _a948, V[] _rest944) => {
IC[] _ic951 = _ic;
if (_self942.IsNullish) _self942 = GlobalV;
return Lit(ref _sh[46], _ln[46], ((V)((ToNum(Call(kv_56, V.Undef, lift_934, t_950)) * ToNum(GetC(c_949, "s", ref _ic951[394]))))), Lit(ref _sh[45], _ln[45], Call(kv_56, V.Undef, sq_935, t_950), Call(kv_56, V.Undef, arm_936, t_950), Call(kv_56, V.Undef, arm_936, t_950), Call(kv_56, V.Undef, tilt_937, t_950), (Lt(t_950, D_933) ? Call(kv_56, V.Undef, spin_938, t_950) : ((V)(0D)))));
return default;
}, 2, "run", false)).Put("done", Fn((V _self952, int _argc953, V _a955, V _a956, V _a957, V _a958, V[] _rest954) => {
if (_self952.IsNullish) _self952 = GlobalV;
Call(land_80, V.Undef, c_932, ((V)(0.06)), ((V)(10D)));
return default;
}, 0, "done", false)).V);
InvokeC(Arr(((V)(0.26)), ((V)(0.56)), ((V)(0.96))), "forEach", ref _mc939[104], Fn((V _arrowThis966, int _argc959, V f_965, V _a962, V _a963, V _a964, V[] _rest960) => {
IC[] _ic985 = _ic;
return Call(GV("setTimeout", ref _ic985[399]), V.Undef, Fn((V _arrowThis982, int _argc976, V _a978, V _a979, V _a980, V _a981, V[] _rest977) => {
IC[] _ic983 = _ic;
if (Truthy((GetC(c_932, "I", ref _ic983[397]) is var _t984 && !Truthy(_t984) ? _t984 : GetC(c_932, "bb", ref _ic983[398])))) {
Call(burst_85, V.Undef, c_932, ((V)("hopSpark")), ((V)("feet")), ((V)(4D)));
}
return default;
}, 0, "", true), ((V)((ToNum(D_933) * ToNum(f_965)))));
}, 1, "", true));
Call(GV("setTimeout", ref _ic940[404]), V.Undef, Fn((V _arrowThis1001, int _argc995, V _a997, V _a998, V _a999, V _a1000, V[] _rest996) => {
IC[] _ic1002 = _ic;
if (Truthy((GetC(c_932, "I", ref _ic1002[402]) is var _t1003 && !Truthy(_t1003) ? _t1003 : GetC(c_932, "bb", ref _ic1002[403])))) {
Call(burst_85, V.Undef, c_932, ((V)("hopSpark")), ((V)("head")), ((V)(7D)));
}
return default;
}, 0, "", true), ((V)((ToNum(D_933) * 0.8))));
Call(hearts_84, V.Undef, c_932, ((V)(4D)), ((V)((ToNum(D_933) * 0.23))));
return default;
}, 2, "win", false)).Put("stuck", Fn((V _self1004, int _argc1005, V id_1011, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
MC[] _mc1014 = _mc;
IC[] _ic1025 = _ic;
V c_1012 = default;
V drip_1013 = default;
if (_self1004.IsNullish) _self1004 = GlobalV;
c_1012 = InvokeC(C_63, "get", ref _mc1014[105], id_1011);
if (!(Truthy(c_1012))) {
return default;
}
SetC(c_1012, "moves", InvokeC(GetC(c_1012, "moves", ref _ic1025[407]), "filter", ref _mc1014[106], Fn((V _arrowThis1022, int _argc1015, V m_1021, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
IC[] _ic1023 = _ic;
return ((SEqS(GetC(m_1021, "kind", ref _ic1023[405]), "land") ? V.True : V.False) is var _t1024 && Truthy(_t1024) ? _t1024 : GetC(m_1021, "keep", ref _ic1023[406]));
}, 1, "", true)), ref _ic1025[408]);
if (Truthy(GetC(c_1012, "ctrl", ref _ic1025[409]))) {
InvokeC(GetC(c_1012, "ctrl", ref _ic1025[410]), "play", ref _mc1014[107], ((V)("hopSadLook")));
}
Call(faceTo_81, V.Undef, c_1012, ((V)(2D)));
Call(GV("clearInterval", ref _ic1025[413]), V.Undef, GetC(c_1012, "sweat", ref _ic1025[412]));
drip_1013 = Fn((V _arrowThis1032, int _argc1026, V _a1028, V _a1029, V _a1030, V _a1031, V[] _rest1027) => {
IC[] _ic1033 = _ic;
if (Truthy((GetC(c_1012, "I", ref _ic1033[414]) is var _t1034 && !Truthy(_t1034) ? _t1034 : GetC(c_1012, "bb", ref _ic1033[415])))) {
Call(burst_85, V.Undef, c_1012, ((V)("hopSweat")), ((V)("temple")));
}
return default;
}, 0, "", true);
Call(GV("setTimeout", ref _ic1025[416]), V.Undef, drip_1013, ((V)(360D)));
SetC(c_1012, "sweat", Call(GV("setInterval", ref _ic1025[417]), V.Undef, drip_1013, ((V)(720D))), ref _ic1025[418]);
return default;
}, 1, "stuck", false)).Put("unstuck", Fn((V _self1035, int _argc1036, V id_1042, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
MC[] _mc1044 = _mc;
IC[] _ic1045 = _ic;
V c_1043 = default;
if (_self1035.IsNullish) _self1035 = GlobalV;
c_1043 = InvokeC(C_63, "get", ref _mc1044[108], id_1042);
if (!(Truthy(c_1043))) {
return default;
}
Call(GV("clearInterval", ref _ic1045[421]), V.Undef, GetC(c_1043, "sweat", ref _ic1045[420]));
if (Truthy(GetC(c_1043, "ctrl", ref _ic1045[422]))) {
InvokeC(GetC(c_1043, "ctrl", ref _ic1045[423]), "play", ref _mc1044[109], ((V)("hopPerk")));
}
return default;
}, 1, "unstuck", false)).Put("giggle", Fn((V _self1046, int _argc1047, V id_1053, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
MC[] _mc1055 = _mc;
IC[] _ic1056 = _ic;
V c_1054 = default;
if (_self1046.IsNullish) _self1046 = GlobalV;
c_1054 = InvokeC(C_63, "get", ref _mc1055[110], id_1053);
if (Truthy((c_1054 is var _t1057 && !Truthy(_t1057) ? _t1057 : GetC(c_1054, "ctrl", ref _ic1056[424])))) {
InvokeC(GetC(c_1054, "ctrl", ref _ic1056[425]), "play", ref _mc1055[111], ((V)("hopGiggle")));
}
return default;
}, 1, "giggle", false)).Put("pause", Fn((V _self1058, int _argc1059, V on_1065, V _a1062, V _a1063, V _a1064, V[] _rest1060) => {
MC[] _mc1066 = _mc;
if (_self1058.IsNullish) _self1058 = GlobalV;
InvokeC(window_43, "__rigPause", ref _mc1066[112], on_1065);
return default;
}, 1, "pause", false)).V;
running_86 = (false ? V.True : V.False);
castRaw_89 = GetC(api_83, "cast", ref _ic620[426]);
SetC(api_83, "cast", Fn((V _arrowThis1075, int _argc1067, V list_1073, V tag_1074, V _a1071, V _a1072, V[] _rest1068) => {
IC[] _ic1076 = _ic;
SetC(api_83, "_sent", V.Null, ref _ic1076[427]);
Call(castRaw_89, V.Undef, list_1073, tag_1074);
return default;
}, 2, "", true), ref _ic620[428]);
SetC(window_43, "hopStage", api_83, ref _ic620[429]);
SetC(api_83, "_C", C_63, ref _ic620[430]);
boot_90 = Fn((V _arrowThis1083, int _argc1077, V _a1079, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
IC[] _ic1085 = _ic;
V R_1084 = default;
R_1084 = GetC(window_43, "RiveRig", ref _ic1085[431]);
if (Truthy((((((R_1084 is var _t1086 && !Truthy(_t1086) ? _t1086 : GetC(R_1084, "REST", ref _ic1085[432])) is var _t1087 && !Truthy(_t1087) ? _t1087 : GetC(R_1084, "DEFS", ref _ic1085[433])) is var _t1088 && !Truthy(_t1088) ? _t1088 : GetC(GetC(R_1084, "DEFS", ref _ic1085[434]), "prickle", ref _ic1085[435])) is var _t1089 && !Truthy(_t1089) ? _t1089 : GetC(R_1084, "movesV", ref _ic1085[436])) is var _t1090 && !Truthy(_t1090) ? _t1090 : GetC(window_43, "RiveGeneric", ref _ic1085[437])))) {
kv_56 = GetC(R_1084, "kv", ref _ic1085[438]);
Call(addStates_62, V.Undef);
Call(post_51, V.Undef, Lit(ref _sh[47], _ln[47], ((V)("ready"))));
} else {
Call(GV("setTimeout", ref _ic1085[439]), V.Undef, boot_90, ((V)(25D)));
}
return default;
}, 0, "", true);
Call(boot_90, V.Undef);
SetC(window_43, "onerror", Fn((V _arrowThis1098, int _argc1091, V m_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
return Call(post_51, V.Undef, Lit(ref _sh[48], _ln[48], ((V)("error")), ((V)(ToStrS(m_1097)))));
}, 1, "", true), ref _ic620[440]);
return default;
}, 0, "", false), V.Undef);
return default;
}, 1, "", false), V.Undef, W_13);
InvokeC(b_11, "removeAttribute", ref _mc15[113], ((V)("id")));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
