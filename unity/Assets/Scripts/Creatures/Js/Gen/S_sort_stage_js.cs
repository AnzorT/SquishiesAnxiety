// sort-stage.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_sort_stage_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // sm (sort-stage.js:32), called directly
        static double H167(double t_147) { return ((t_147 * t_147) * (3D - (2D * t_147))); }
        // clamp (sort-stage.js:12), called directly
        static double H343(double v_346, double a_344, double b_345) { return Max(a_344, Min(b_345, v_346)); }
        // parab (sort-stage.js:18), called directly
        static double H475(double u_476) { return (((u_476 <= 0D) || (u_476 >= 1D)) ? 0D : ((4D * u_476) * (1D - u_476))); }
        // outQ (sort-stage.js:14), called directly
        static double H478(double u_479) { return (1D - ((1D - u_479) * (1D - u_479))); }
        // SM (sort-stage.js:13), called directly
        static double H1120(double x_675) { x_675 = H343(x_675, 0D, 1D); return ((x_675 * x_675) * (3D - (2D * x_675))); }
        // lerp (sort-stage.js:12), called directly
        static double H1122(double a_665, double b_666, double t_667) { return (a_665 + ((b_666 - a_665) * t_667)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
_ic = NewIC(564);
_mc = NewMC(145);
_sh = new Shape[64];
_ln = new string[][] {
new string[] { "win", "board" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "sortSweat", "sortSpark", "sortHeart", "sortTear" },
new string[] { "loop", "blend", "k" },
new string[] { "hap", "smile", "open", "blush", "wag" },
new string[] { "dur", "blend", "k" },
new string[] { "dur", "blend", "k" },
new string[] { "dur", "blend", "k" },
new string[] { "frown", "smile", "htilt", "lx" },
new string[] { "dur", "blend", "k" },
new string[] { "dur", "blend", "next", "k" },
new string[] { "loop", "blend", "noBlink", "k" },
new string[] { "sortHeld", "sortJoy", "sortNope", "sortCaught", "sortHuh", "sortDroop", "sortSad" },
new string[] { "fidgets" },
new string[] { "cx", "gy", "bw", "top" },
new string[] { "sq" },
new string[] { "armL", "armR" },
new string[] { "body", "ext" },
new string[] { "sq", "armL", "armR" },
new string[] { "ext" },
new string[] { "x", "y", "s" },
new string[] { "armL", "armR", "lean" },
new string[] { "lift", "sq", "tilt" },
new string[] { "z", "body", "ext" },
new string[] { "lift", "sq", "tilt" },
new string[] { "z", "ext" },
new string[] { "type", "tag", "ok", "key" },
new string[] { "dx", "dy" },
new string[] { "type", "tag", "ok" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "id", "key", "moves", "vx", "vy", "lastR", "settle" },
new string[] { "P", "x", "y", "s", "o", "z", "held", "cur", "sway" },
new string[] { "x", "y", "s", "z" },
new string[] { "x", "y", "s", "z", "o" },
new string[] { "o" },
new string[] { "x", "y", "s", "z", "o" },
new string[] { "o" },
new string[] { "sq", "tilt" },
new string[] { "armL", "armR", "wide", "open" },
new string[] { "o", "body", "ext" },
new string[] { "mode", "rel" },
new string[] { "lift", "sq", "tilt", "lean", "x", "armL", "armR", "earL", "earR", "footL", "footR" },
new string[] { "z", "ext" },
new string[] { "kind", "ms", "h", "back", "land" },
new string[] { "sq", "lift", "armL", "armR", "close", "tilt" },
new string[] { "ext" },
new string[] { "ext" },
new string[] { "kind", "ms", "h", "land" },
new string[] { "kind", "ms", "h", "land" },
new string[] { "x", "y" },
new string[] { "z", "k", "o", "ext" },
new string[] { "id", "delay" },
new string[] { "sq", "lift", "tilt" },
new string[] { "armL", "armR" },
new string[] { "body", "ext" },
new string[] { "t0", "ms", "deg", "persp", "list", "lead" },
new string[] { "t0", "ph" },
new string[] { "sleeping", "userPaused", "drawn" },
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
SetC((GetC(G_8, "__stages", ref _ic14[10]) is var _t35 && Truthy(_t35) ? _t35 : SetC(G_8, "__stages", NewObj(0).V, ref _ic14[11])), "sort", Lit(ref _sh[0], _ln[0], W_13, b_11), ref _ic14[12]);
Call(Fn((V _self36, int _argc37, V window_43, V _a40, V _a41, V _a42, V[] _rest38) => {
if (_self36.IsNullish) _self36 = GlobalV;
Call(Fn((V _self44, int _argc45, V _a47, V _a48, V _a49, V _a50, V[] _rest46) => {
MC[] _mc651 = _mc;
IC[] _ic650 = _ic;
V post_51 = default;
V board_52 = default;
V clamp_53 = default;
V lerp_54 = default;
V SM_55 = default;
V outQ_56 = default;
V outBack_57 = default;
V bounce_58 = default;
V parab_59 = default;
V kv_60 = default;
V AR_61 = default;
V ER_62 = default;
double BUDGET_63 = 0;
double LIFT_CAP_64 = 0;
V FAB_65 = default;
V fabric_66 = default;
V isGrain_67 = default;
V bakeGrain_68 = default;
V addStates_69 = default;
V C_70 = default;
V castTag_71 = default;
V mount_72 = default;
V unmount_73 = default;
V measure_74 = default;
V ready_75 = default;
V draw_76 = default;
V toU_77 = default;
V start_78 = default;
V stop_79 = default;
V TRAVEL_80 = default;
V land_81 = default;
V travel_82 = default;
V burst_83 = default;
V glow_84 = default;
V later_85 = default;
V letGo_86 = default;
V play_87 = default;
V shut_88 = default;
V edgeOf_89 = default;
V doorClip_90 = default;
V api_91 = default;
V running_92 = default;
V userPaused_93 = default;
V sleeping_94 = default;
V sync_95 = default;
V frame_96 = default;
V kick_97 = default;
V boot_98 = default;
if (_self44.IsNullish) _self44 = GlobalV;
fabric_66 = Fn((V _self99, int _argc100, V _a102, V _a103, V _a104, V _a105, V[] _rest101) => {
MC[] _mc119 = _mc;
IC[] _ic118 = _ic;
if (_self99.IsNullish) _self99 = GlobalV;
if (!SEq(FAB_65, V.Null)) {
return FAB_65;
}
FAB_65 = ((V)(""));
try {
double S_106 = 0;
V cv_107 = default;
V x_108 = default;
V im_109 = default;
double sd_110 = 0;
V rnd_111 = default;
V oct_112 = default;
V o1_113 = default;
V o2_114 = default;
double B_115 = 0;
V cb_116 = default;
V xb_117 = default;
S_106 = 128D;
cv_107 = InvokeC(GV("document", ref _ic118[13]), "createElement", ref _mc119[6], ((V)("canvas")));
SetC(cv_107, "width", SetC(cv_107, "height", ((V)(S_106)), ref _ic118[14]), ref _ic118[15]);
x_108 = InvokeC(cv_107, "getContext", ref _mc119[7], ((V)("2d")));
im_109 = InvokeC(x_108, "createImageData", ref _mc119[8], ((V)(S_106)), ((V)(S_106)));
sd_110 = 7D;
rnd_111 = Fn((V _arrowThis126, int _argc120, V _a122, V _a123, V _a124, V _a125, V[] _rest121) => {
return ((V)(((sd_110 = ((sd_110 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_112 = Fn((V _arrowThis134, int _argc127, V n_133, V _a130, V _a131, V _a132, V[] _rest128) => {
MC[] _mc140 = _mc;
V g_135 = default;
double c_136 = 0;
V sm_137 = default;
g_135 = Arr();
{
double i_138 = 0;
i_138 = 0D;
while (true) {
if (!((i_138 < (ToNum(n_133) * ToNum(n_133))))) break;
PushC(g_135, ref _mc140[9], Call(rnd_111, V.Undef));
i_138++;
}
}
c_136 = (S_106 / ToNum(n_133));
sm_137 = Fn((V _arrowThis148, int _argc141, V t_147, V _a144, V _a145, V _a146, V[] _rest142) => {
return ((V)(((ToNum(t_147) * ToNum(t_147)) * (3D - (2D * ToNum(t_147))))));
}, 1, "", true);
return Fn((V _arrowThis157, int _argc149, V px_155, V py_156, V _a153, V _a154, V[] _rest150) => {
double gx_158 = 0;
double gy_159 = 0;
double x0_160 = 0;
double y0_161 = 0;
double fx_162 = 0;
double fy_163 = 0;
V a_164 = default;
V t_165 = default;
V b_166 = default;
gx_158 = (ToNum(px_155) / c_136);
gy_159 = (ToNum(py_156) / c_136);
x0_160 = System.Math.Floor(gx_158);
y0_161 = System.Math.Floor(gy_159);
fx_162 = H167((gx_158 - x0_160));
fy_163 = H167((gy_159 - y0_161));
a_164 = Fn((V _arrowThis176, int _argc168, V i_174, V j_175, V _a172, V _a173, V[] _rest169) => {
return GetIdx(g_135, (((ToNum(Add(((V)((ToNum(j_175) % ToNum(n_133)))), n_133)) % ToNum(n_133)) * ToNum(n_133)) + (ToNum(Add(((V)((ToNum(i_174) % ToNum(n_133)))), n_133)) % ToNum(n_133))));
}, 2, "", true);
t_165 = Add(Call(a_164, V.Undef, ((V)(x0_160)), ((V)(y0_161))), ((V)(((ToNum(Call(a_164, V.Undef, ((V)((x0_160 + 1D))), ((V)(y0_161)))) - ToNum(Call(a_164, V.Undef, ((V)(x0_160)), ((V)(y0_161))))) * fx_162))));
b_166 = Add(Call(a_164, V.Undef, ((V)(x0_160)), ((V)((y0_161 + 1D)))), ((V)(((ToNum(Call(a_164, V.Undef, ((V)((x0_160 + 1D))), ((V)((y0_161 + 1D))))) - ToNum(Call(a_164, V.Undef, ((V)(x0_160)), ((V)((y0_161 + 1D)))))) * fx_162))));
return Add(t_165, ((V)(((ToNum(b_166) - ToNum(t_165)) * fy_163))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_113 = Call(oct_112, V.Undef, ((V)(32D)));
o2_114 = Call(oct_112, V.Undef, ((V)(64D)));
{
double y_177 = 0;
y_177 = 0D;
while (true) {
if (!((y_177 < S_106))) break;
{
double X_179 = 0;
X_179 = 0D;
while (true) {
if (!((X_179 < S_106))) break;
double v_181 = 0;
double k_182 = 0;
v_181 = (ToNum(Add(Call(o1_113, V.Undef, ((V)(X_179)), ((V)(y_177))), Call(o2_114, V.Undef, ((V)(X_179)), ((V)(y_177))))) / 2D);
k_182 = (((y_177 * S_106) + X_179) * 4D);
SetIdx(GetC(im_109, "data", ref _ic118[16]), (k_182 + 3D), ((V)(Round(((0.2 * 255D) * v_181)))));
X_179++;
}
}
y_177++;
}
}
InvokeC(x_108, "putImageData", ref _mc119[10], im_109, ((V)(0D)), ((V)(0D)));
B_115 = 1024D;
cb_116 = InvokeC(GV("document", ref _ic118[17]), "createElement", ref _mc119[11], ((V)("canvas")));
SetC(cb_116, "width", SetC(cb_116, "height", ((V)(B_115)), ref _ic118[18]), ref _ic118[19]);
xb_117 = InvokeC(cb_116, "getContext", ref _mc119[12], ((V)("2d")));
SetC(xb_117, "fillStyle", InvokeC(xb_117, "createPattern", ref _mc119[13], cv_107, ((V)("repeat"))), ref _ic118[20]);
InvokeC(xb_117, "fillRect", ref _mc119[14], ((V)(0D)), ((V)(0D)), ((V)(B_115)), ((V)(B_115)));
FAB_65 = InvokeC(cb_116, "toDataURL", ref _mc119[15], ((V)("image/png")));
} catch (System.Exception _ex183) {
V e_184 = default;
e_184 = Caught(_ex183);
FAB_65 = ((V)(""));
}
return FAB_65;
return default;
}, 0, "fabric", false);
bakeGrain_68 = Fn((V _self185, int _argc186, V svg_192, V _a189, V _a190, V _a191, V[] _rest187) => {
MC[] _mc212 = _mc;
IC[] _ic213 = _ic;
V els_193 = default;
V id_194 = default;
V f_195 = default;
V t_196 = default;
V im_197 = default;
V cm_198 = default;
V top_199 = default;
if (_self185.IsNullish) _self185 = GlobalV;
if ((!(Truthy(svg_192)) || !(Truthy(Call(fabric_66, V.Undef))))) {
return default;
}
els_193 = InvokeC(new ArrBuilder().Spread(InvokeC(svg_192, "querySelectorAll", ref _mc212[19], ((V)("[filter]")))).V, "filter", ref _mc212[20], Fn((V _arrowThis207, int _argc200, V e_206, V _a203, V _a204, V _a205, V[] _rest201) => {
MC[] _mc209 = _mc;
V id_208 = default;
id_208 = GetI((InvokeC(InvokeC(e_206, "getAttribute", ref _mc209[16], ((V)("filter"))), "match", ref _mc209[17], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")) is var _t210 && Truthy(_t210) ? _t210 : Arr()), 1);
return (id_208 is var _t211 && !Truthy(_t211) ? _t211 : Call(isGrain_67, V.Undef, InvokeC(svg_192, "getElementById", ref _mc209[18], id_208)));
return default;
}, 1, "", true));
if (!(Truthy(GetLen(els_193)))) {
return default;
}
id_194 = GetI(InvokeC(InvokeC(GetI(els_193, 0), "getAttribute", ref _mc212[21], ((V)("filter"))), "match", ref _mc212[22], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")), 1);
f_195 = InvokeC(svg_192, "getElementById", ref _mc212[23], id_194);
t_196 = InvokeC(f_195, "querySelector", ref _mc212[24], ((V)("feTurbulence")));
im_197 = InvokeC(GV("document", ref _ic213[21]), "createElementNS", ref _mc212[25], ((V)("http://www.w3.org/2000/svg")), ((V)("feImage")));
InvokeC(Arr(Arr(((V)("href")), FAB_65), Arr(((V)("x")), ((V)((-30D)))), Arr(((V)("y")), ((V)((-30D)))), Arr(((V)("width")), ((V)(160D))), Arr(((V)("height")), ((V)(160D))), Arr(((V)("preserveAspectRatio")), ((V)("none")))), "forEach", ref _mc212[27], Fn((V _arrowThis225, int _argc214, V _a216, V _a217, V _a218, V _a219, V[] _rest215) => {
MC[] _mc226 = _mc;
V a_222 = default;
V v_224 = default;
{ V _t220 = ListOf(_a216);
{ V _t221 = GetIdx(_t220, 0D);
a_222 = _t221; }
{ V _t223 = GetIdx(_t220, 1D);
v_224 = _t223; }
}
return InvokeC(im_197, "setAttribute", ref _mc226[26], a_222, v_224);
}, 1, "", true));
cm_198 = GetC(t_196, "nextElementSibling", ref _ic213[22]);
InvokeC(t_196, "replaceWith", ref _mc212[28], im_197);
if (Truthy((cm_198 is var _t227 && !Truthy(_t227) ? _t227 : (SEqS(GetC(cm_198, "tagName", ref _ic213[23]), "feColorMatrix") ? V.True : V.False)))) {
InvokeC(cm_198, "remove", ref _mc212[29]);
}
top_199 = GetC(GetI(els_193, 0), "parentNode", ref _ic213[24]);
while ((!SEq(top_199, svg_192) && !(Truthy(InvokeC(els_193, "every", ref _mc212[31], Fn((V _arrowThis235, int _argc228, V e_234, V _a231, V _a232, V _a233, V[] _rest229) => {
MC[] _mc236 = _mc;
return InvokeC(top_199, "contains", ref _mc236[30], e_234);
}, 1, "", true)))))) {
top_199 = GetC(top_199, "parentNode", ref _ic213[25]);
}
if (SEq(top_199, svg_192)) {
InvokeC(els_193, "forEach", ref _mc212[33], Fn((V _arrowThis244, int _argc237, V e_243, V _a240, V _a241, V _a242, V[] _rest238) => {
MC[] _mc245 = _mc;
return InvokeC(e_243, "setAttribute", ref _mc245[32], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_194).S(")").End())));
}, 1, "", true));
return default;
}
InvokeC(els_193, "forEach", ref _mc212[35], Fn((V _arrowThis253, int _argc246, V e_252, V _a249, V _a250, V _a251, V[] _rest247) => {
MC[] _mc254 = _mc;
return InvokeC(e_252, "removeAttribute", ref _mc254[34], ((V)("filter")));
}, 1, "", true));
InvokeC(top_199, "setAttribute", ref _mc212[36], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_194).S(")").End())));
return default;
}, 1, "bakeGrain", false);
addStates_69 = Fn((V _self255, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc263 = _mc;
IC[] _ic262 = _ic;
if (_self255.IsNullish) _self255 = GlobalV;
Object_assign(GetC(GetC(window_43, "RiveRig", ref _ic262[26]), "PRE", ref _ic262[27]), Lit(ref _sh[5], _ln[5], Lit(ref _sh[1], _ln[1], ((V)(1D)), ((V)(0D)), ((V)(6D)), ((V)(34D)), ((V)(950D)), Arr(((V)(3D)), ((V)(3.4))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[2], _ln[2], ((V)(7D)), ((V)(34D)), ((V)((-12D))), ((V)(0D)), ((V)(720D)), Arr(((V)(3.6)), ((V)(5.6))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star"))), Lit(ref _sh[3], _ln[3], ((V)(1D)), ((V)(9D)), ((V)((-16D))), ((V)((-3D))), ((V)(1100D)), Arr(((V)(1.8)), ((V)(2.2))), ((V)("heart"))), Lit(ref _sh[4], _ln[4], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(18D)), ((V)(1100D)), Arr(((V)(2.2)), ((V)(2.5))), Arr(((V)("#8fd3ff"))), ((V)("drop")))));
InvokeC(GetC(window_43, "RiveRig", ref _ic262[28]), "add", ref _mc263[37], Lit(ref _sh[15], _ln[15], Lit(ref _sh[6], _ln[6], ((V)(1000D)), ((V)(90D)), NewObj(6).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.8))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.45))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.35))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0.35))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.4))))).Spread(Call(ER_62, V.Undef, Arr(Arr(((V)(0D)), ((V)(12D)))))).V), Lit(ref _sh[8], _ln[8], ((V)(1500D)), ((V)(80D)), Lit(ref _sh[7], _ln[7], Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1100D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1200D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(18D)), ((V)("io"))), Arr(((V)(400D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(600D)), ((V)(18D)), ((V)("io"))), Arr(((V)(800D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[9], _ln[9], ((V)(1700D)), ((V)(70D)), NewObj(5).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1400D)), ((V)(1D))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(1400D)), ((V)(0.35))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(1400D)), ((V)(0.35))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_62, V.Undef, Arr(Arr(((V)(0D)), ((V)((-16D)))), Arr(((V)(1400D)), ((V)((-12D)))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io")))))).V), Lit(ref _sh[10], _ln[10], ((V)(1400D)), ((V)(50D)), NewObj(6).Put("wide", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.75))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.55))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.8))))).Spread(Call(ER_62, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).V), Lit(ref _sh[12], _ln[12], ((V)(1600D)), ((V)(160D)), Lit(ref _sh[11], _ln[11], Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(1300D)), ((V)(0.3))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(700D)), ((V)(7D))), Arr(((V)(1000D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(1400D)), ((V)((-7D)))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.9)))), Arr(((V)(1000D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0.9))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[13], _ln[13], ((V)(760D)), ((V)(120D)), ((V)("sortSad")), NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(520D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.16)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.15)), ((V)("o"))), Arr(((V)(600D)), ((V)((-0.6))), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.6)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(1D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.7)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(520D)), ((V)(0.25)), ((V)("io"))))).Spread(Call(ER_62, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-18D))), ((V)("io")))))).Spread(Call(AR_61, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io")))))).V), Lit(ref _sh[14], _ln[14], ((V)(2600D)), ((V)(220D)), (true ? V.True : V.False), NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.16))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.6)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.7))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0.25))))).Spread(Call(ER_62, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).Spread(Call(AR_61, V.Undef, Arr(Arr(((V)(0D)), ((V)((-16D))))))).V)));
return default;
}, 0, "addStates", false);
mount_72 = Fn((V _self264, int _argc265, V c_271, V _a268, V _a269, V _a270, V[] _rest266) => {
MC[] _mc273 = _mc;
IC[] _ic272 = _ic;
if (_self264.IsNullish) _self264 = GlobalV;
SetC(c_271, "sh", InvokeC(GV("document", ref _ic272[29]), "createElement", ref _mc273[38], ((V)("div"))), ref _ic272[30]);
SetC(GetC(c_271, "sh", ref _ic272[31]), "className", ((V)("sh")), ref _ic272[32]);
SetC(GetC(GetC(c_271, "sh", ref _ic272[33]), "style", ref _ic272[34]), "opacity", ((V)("0")), ref _ic272[35]);
InvokeC(board_52, "appendChild", ref _mc273[39], GetC(c_271, "sh", ref _ic272[36]));
SetC(c_271, "el", InvokeC(GV("document", ref _ic272[37]), "createElement", ref _mc273[40], ((V)("div"))), ref _ic272[38]);
SetC(GetC(c_271, "el", ref _ic272[39]), "className", ((V)("ch")), ref _ic272[40]);
SetC(c_271, "inner", InvokeC(GV("document", ref _ic272[41]), "createElement", ref _mc273[41], ((V)("div"))), ref _ic272[42]);
InvokeC(GetC(c_271, "el", ref _ic272[44]), "appendChild", ref _mc273[42], GetC(c_271, "inner", ref _ic272[43]));
InvokeC(board_52, "appendChild", ref _mc273[43], GetC(c_271, "el", ref _ic272[45]));
SetC(GetC(GetC(c_271, "el", ref _ic272[46]), "style", ref _ic272[47]), "opacity", ((V)("0")), ref _ic272[48]);
if (Truthy(GetC(window_43, "__rgI", ref _ic272[49]))) {
DeleteK(GetC(window_43, "__rgI", ref _ic272[50]), GetC(c_271, "key", ref _ic272[51]));
}
SetC(c_271, "ctrl", InvokeC(GetC(window_43, "RiveRig", ref _ic272[54]), "mount", ref _mc273[44], GetC(c_271, "inner", ref _ic272[52]), GetC(c_271, "key", ref _ic272[53]), Lit(ref _sh[16], _ln[16], (false ? V.True : V.False))), ref _ic272[55]);
SetC(c_271, "I", GetC(GetC(c_271, "ctrl", ref _ic272[56]), "_I", ref _ic272[57]), ref _ic272[58]);
SetC(c_271, "t0", InvokeC(GV("performance", ref _ic272[59]), "now", ref _mc273[45]), ref _ic272[60]);
return default;
}, 1, "mount", false);
unmount_73 = Fn((V _self274, int _argc275, V c_281, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc283 = _mc;
IC[] _ic282 = _ic;
if (_self274.IsNullish) _self274 = GlobalV;
if (Truthy(GetC(c_281, "ctrl", ref _ic282[61]))) {
InvokeC(GetC(c_281, "ctrl", ref _ic282[62]), "destroy", ref _mc283[46]);
}
if (Truthy(GetC(c_281, "el", ref _ic282[63]))) {
InvokeC(GetC(c_281, "el", ref _ic282[64]), "remove", ref _mc283[47]);
}
if (Truthy(GetC(c_281, "sh", ref _ic282[65]))) {
InvokeC(GetC(c_281, "sh", ref _ic282[66]), "remove", ref _mc283[48]);
}
return default;
}, 1, "unmount", false);
measure_74 = Fn((V _self284, int _argc285, V c_291, V _a288, V _a289, V _a290, V[] _rest286) => {
MC[] _mc295 = _mc;
IC[] _ic294 = _ic;
V svg_292 = default;
V b_293 = default;
if (_self284.IsNullish) _self284 = GlobalV;
svg_292 = InvokeC(GetC(c_291, "inner", ref _ic294[67]), "querySelector", ref _mc295[49], ((V)("svg")));
if (!(Truthy(svg_292))) {
return V.Null;
}
b_293 = V.Null;
try {
b_293 = InvokeC(svg_292, "getBBox", ref _mc295[50]);
} catch (System.Exception _ex296) {
V e_297 = default;
e_297 = Caught(_ex296);

}
if ((!(Truthy(b_293)) || !(GtN(GetC(b_293, "width", ref _ic294[68]), 1D)))) {
return V.Null;
}
return Lit(ref _sh[17], _ln[17], Add(GetC(b_293, "x", ref _ic294[69]), ((V)((ToNum(GetC(b_293, "width", ref _ic294[70])) / 2D)))), Add(GetC(b_293, "y", ref _ic294[71]), GetC(b_293, "height", ref _ic294[72])), GetC(b_293, "width", ref _ic294[73]), GetC(b_293, "y", ref _ic294[74]));
return default;
}, 1, "measure", false);
ready_75 = Fn((V _self298, int _argc299, V c_305, V _a302, V _a303, V _a304, V[] _rest300) => {
MC[] _mc309 = _mc;
IC[] _ic307 = _ic;
V bb_306 = default;
if (_self298.IsNullish) _self298 = GlobalV;
if (Truthy(GetC(c_305, "bb", ref _ic307[75]))) {
return (true ? V.True : V.False);
}
if (!(Truthy(GetC(c_305, "I", ref _ic307[76])))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(GetC(c_305, "I", ref _ic307[77]), "generic", ref _ic307[78]) is var _t308 && !Truthy(_t308) ? _t308 : (!(Truthy(GetC(GetC(c_305, "I", ref _ic307[79]), "ready", ref _ic307[80]))) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
InvokeC(GetC(c_305, "ctrl", ref _ic307[81]), "_pose", ref _mc309[51], ((V)("idle")), ((V)(0D)));
bb_306 = Call(measure_74, V.Undef, c_305);
if (!(Truthy(bb_306))) {
return (false ? V.True : V.False);
}
SetC(c_305, "bb", bb_306, ref _ic307[82]);
Call(bakeGrain_68, V.Undef, InvokeC(GetC(c_305, "inner", ref _ic307[83]), "querySelector", ref _mc309[52], ((V)("svg"))));
SetC(c_305, "settle", Add(InvokeC(GV("performance", ref _ic307[84]), "now", ref _mc309[53]), ((V)(80D))), ref _ic307[85]);
return (true ? V.True : V.False);
return default;
}, 1, "ready", false);
draw_76 = Fn((V _self310, int _argc311, V c_317, V b_318, V _a315, V _a316, V[] _rest312) => {
MC[] _mc347 = _mc;
IC[] _ic338 = _ic;
V m_319 = default;
double side_320 = 0;
double k_321 = 0;
double x_322 = 0;
double y_323 = 0;
V fx_324 = default;
V fy_325 = default;
double sq_326 = 0;
double sx_327 = 0;
double sy_328 = 0;
JsStrBuf tf_329 = null;
V z_330 = default;
double o_331 = 0;
V up_332 = default;
double f_333 = 0;
double w_334 = 0;
double h_335 = 0;
double shx_336 = 0;
double shy_337 = 0;
if (_self310.IsNullish) _self310 = GlobalV;
if ((!(Truthy(GetC(c_317, "bb", ref _ic338[86]))) || !(Truthy(GetC(c_317, "el", ref _ic338[87]))))) {
return default;
}
m_319 = (GetC(c_317, "cur", ref _ic338[88]) is var _t339 && Truthy(_t339) ? _t339 : NewObj(0).V);
side_320 = ((ToNum(GetC(c_317, "P", ref _ic338[89])) * ToNum(GetC(c_317, "s", ref _ic338[90]))) * ToNum((GetC(m_319, "k", ref _ic338[92]).IsNullish ? ((V)(1D)) : GetC(m_319, "k", ref _ic338[91]))));
k_321 = ((0.88 * side_320) / 100D);
x_322 = ((ToNum(Add(Add(GetC(c_317, "x", ref _ic338[93]), ((V)((ToNum(GetC(c_317, "P", ref _ic338[94])) / 2D)))), (GetC(m_319, "dx", ref _ic338[95]) is var _t340 && Truthy(_t340) ? _t340 : ((V)(0D))))) - (side_320 / 2D)) + (0.06 * side_320));
y_323 = ((ToNum(Add(Add(GetC(c_317, "y", ref _ic338[96]), ((V)((ToNum(GetC(c_317, "P", ref _ic338[97])) / 2D)))), (GetC(m_319, "dy", ref _ic338[98]) is var _t341 && Truthy(_t341) ? _t341 : ((V)(0D))))) - (side_320 / 2D)) + (0.06 * side_320));
fx_324 = GetC(GetC(c_317, "bb", ref _ic338[99]), "cx", ref _ic338[100]);
fy_325 = GetC(GetC(c_317, "bb", ref _ic338[101]), "gy", ref _ic338[102]);
sq_326 = H343(ToNum((GetC(b_318, "sq", ref _ic338[103]) is var _t342 && Truthy(_t342) ? _t342 : ((V)(0D)))), (-0.45), 0.45);
sx_327 = (1D + (sq_326 * 0.42));
sy_328 = (1D - (sq_326 * 0.5));
tf_329 = JsStrBuf.Local(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(x_322)), "toFixed", ref _mc347[54], ((V)(2D)))).S("px,").V(InvokeC(((V)((y_323 - ToNum((GetC(b_318, "lift", ref _ic338[104]) is var _t348 && Truthy(_t348) ? _t348 : ((V)(0D))))))), "toFixed", ref _mc347[55], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(k_321)), "toFixed", ref _mc347[56], ((V)(4D)))).S(")").End());
if (Truthy((((V)(sq_326)) is var _t349 && Truthy(_t349) ? _t349 : GetC(b_318, "tilt", ref _ic338[105])))) {
tf_329.S(" translate(").V(InvokeC(fx_324, "toFixed", ref _mc347[57], ((V)(2D)))).S("px,").V(InvokeC(fy_325, "toFixed", ref _mc347[58], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(b_318, "tilt", ref _ic338[106]) is var _t350 && Truthy(_t350) ? _t350 : ((V)(0D))), "toFixed", ref _mc347[59], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)(sx_327)), "toFixed", ref _mc347[60], ((V)(3D)))).S(",").V(InvokeC(((V)(sy_328)), "toFixed", ref _mc347[61], ((V)(3D)))).S(") translate(").V(InvokeC(((V)((-ToNum(fx_324)))), "toFixed", ref _mc347[62], ((V)(2D)))).S("px,").V(InvokeC(((V)((-ToNum(fy_325)))), "toFixed", ref _mc347[63], ((V)(2D)))).S("px)");
}
SetC(GetC(GetC(c_317, "el", ref _ic338[107]), "style", ref _ic338[108]), "transform", ((V)(tf_329.Str)), ref _ic338[109]);
z_330 = (!GetC(m_319, "z", ref _ic338[112]).IsNullish ? GetC(m_319, "z", ref _ic338[110]) : GetC(c_317, "z", ref _ic338[111]));
SetC(GetC(GetC(c_317, "el", ref _ic338[113]), "style", ref _ic338[114]), "zIndex", ((V)(ToStrS(z_330))), ref _ic338[115]);
o_331 = (ToNum(GetC(c_317, "o", ref _ic338[116])) * ToNum((GetC(m_319, "o", ref _ic338[118]).IsNullish ? ((V)(1D)) : GetC(m_319, "o", ref _ic338[117]))));
SetC(GetC(GetC(c_317, "el", ref _ic338[119]), "style", ref _ic338[120]), "opacity", ((V)(ToStrS(((V)((Round((o_331 * 100D)) / 100D)))))), ref _ic338[121]);
SetC(c_317, "kNow", ((V)(k_321)), ref _ic338[122]);
up_332 = Add((GetC(b_318, "lift", ref _ic338[123]) is var _t351 && Truthy(_t351) ? _t351 : ((V)(0D))), ((V)((ToNum((GetC(b_318, "rigLift", ref _ic338[124]) is var _t352 && Truthy(_t352) ? _t352 : ((V)(0D)))) * k_321))));
f_333 = (1D - H343((ToNum(up_332) / (ToNum(GetC(c_317, "P", ref _ic338[125])) * 0.9)), 0D, 0.55));
w_334 = (((ToNum(GetC(GetC(c_317, "bb", ref _ic338[126]), "bw", ref _ic338[127])) * k_321) * 0.94) * f_333);
h_335 = (w_334 * 0.2);
shx_336 = ((x_322 + (ToNum(fx_324) * k_321)) - (w_334 / 2D));
shy_337 = ((y_323 + (ToNum(fy_325) * k_321)) - (h_335 * 0.55));
SetC(GetC(GetC(c_317, "sh", ref _ic338[128]), "style", ref _ic338[129]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(shx_336)), "toFixed", ref _mc347[64], ((V)(2D)))).S("px,").V(InvokeC(((V)(shy_337)), "toFixed", ref _mc347[65], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((w_334 / 100D))), "toFixed", ref _mc347[66], ((V)(4D)))).S(",").V(InvokeC(((V)((h_335 / 100D))), "toFixed", ref _mc347[67], ((V)(4D)))).S(")").End())), ref _ic338[130]);
SetC(GetC(GetC(c_317, "sh", ref _ic338[131]), "style", ref _ic338[132]), "zIndex", ((V)(ToStrS(((V)((ToNum(z_330) - 1D)))))), ref _ic338[133]);
SetC(GetC(GetC(c_317, "sh", ref _ic338[136]), "style", ref _ic338[137]), "opacity", ((V)((Truthy(InvokeC(GetC(GetC(c_317, "el", ref _ic338[134]), "classList", ref _ic338[135]), "contains", ref _mc347[68], ((V)("air")))) ? "0" : ToStrS(((V)((Round(((o_331 * f_333) * 100D)) / 100D))))))), ref _ic338[138]);
return default;
}, 2, "draw", false);
start_78 = Fn((V _self353, int _argc354, V c_360, V mv_361, V _a358, V _a359, V[] _rest355) => {
MC[] _mc363 = _mc;
IC[] _ic362 = _ic;
if (_self353.IsNullish) _self353 = GlobalV;
SetC(mv_361, "t0", Add(InvokeC(GV("performance", ref _ic362[139]), "now", ref _mc363[69]), (GetC(mv_361, "delay", ref _ic362[140]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0D)))), ref _ic362[141]);
if (GetC(mv_361, "prio", ref _ic362[142]).IsNullish) {
SetC(mv_361, "prio", ((V)(2D)), ref _ic362[143]);
}
PushC(GetC(c_360, "moves", ref _ic362[144]), ref _mc363[70], mv_361);
Call(kick_97, V.Undef);
return mv_361;
return default;
}, 2, "start", false);
stop_79 = Fn((V _self365, int _argc366, V c_372, V kinds_373, V _a370, V _a371, V[] _rest367) => {
MC[] _mc396 = _mc;
IC[] _ic395 = _ic;
V hit_374 = default;
if (_self365.IsNullish) _self365 = GlobalV;
hit_374 = Fn((V _arrowThis382, int _argc375, V m_381, V _a378, V _a379, V _a380, V[] _rest376) => {
MC[] _mc384 = _mc;
IC[] _ic383 = _ic;
return ((!(Truthy(kinds_373)) ? V.True : V.False) is var _t385 && Truthy(_t385) ? _t385 : InvokeC(kinds_373, "includes", ref _mc384[71], GetC(m_381, "kind", ref _ic383[145])));
}, 1, "", true);
InvokeC(GetC(c_372, "moves", ref _ic395[147]), "forEach", ref _mc396[72], Fn((V _arrowThis393, int _argc386, V m_392, V _a389, V _a390, V _a391, V[] _rest387) => {
IC[] _ic394 = _ic;
if (Truthy(Call(hit_374, V.Undef, m_392))) {
SetC(m_392, "dead", (true ? V.True : V.False), ref _ic394[146]);
}
return default;
}, 1, "", true));
if (Truthy(GetC(c_372, "iter", ref _ic395[148]))) {
InvokeC(GetC(c_372, "iter", ref _ic395[150]), "forEach", ref _mc396[73], Fn((V _arrowThis404, int _argc397, V m_403, V _a400, V _a401, V _a402, V[] _rest398) => {
IC[] _ic405 = _ic;
if (Truthy(Call(hit_374, V.Undef, m_403))) {
SetC(m_403, "dead", (true ? V.True : V.False), ref _ic405[149]);
}
return default;
}, 1, "", true));
}
SetC(c_372, "moves", InvokeC(GetC(c_372, "moves", ref _ic395[152]), "filter", ref _mc396[74], Fn((V _arrowThis413, int _argc406, V m_412, V _a409, V _a410, V _a411, V[] _rest407) => {
IC[] _ic414 = _ic;
return (!(Truthy(GetC(m_412, "dead", ref _ic414[151]))) ? V.True : V.False);
}, 1, "", true)), ref _ic395[153]);
return default;
}, 2, "stop", false);
land_81 = Fn((V _self415, int _argc416, V c_422, V _a419, V _a420, V _a421, V[] _rest417) => {
double D_427 = 0;
V sq_428 = default;
V arms_429 = default;
V hard_424 = default;
V crowd_426 = default;
if (_self415.IsNullish) _self415 = GlobalV;
{ V _t423 = _a419; if (_t423.IsUndef) _t423 = ((V)(0.3));
hard_424 = _t423; }
{ V _t425 = _a420; if (_t425.IsUndef) _t425 = (false ? V.True : V.False);
crowd_426 = _t425; }
D_427 = 380D;
sq_428 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), hard_424, ((V)("o"))), Arr(((V)(140D)), ((V)(((-ToNum(hard_424)) * 0.45))), ((V)("io"))), Arr(((V)(240D)), ((V)((ToNum(hard_424) * 0.2))), ((V)("io"))), Arr(((V)(320D)), ((V)(((-ToNum(hard_424)) * 0.08))), ((V)("io"))), Arr(((V)(D_427)), ((V)(0D)), ((V)("io"))));
arms_429 = Arr(Arr(((V)(0D)), ((V)(16D))), Arr(((V)(60D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(200D)), ((V)(8D)), ((V)("io"))), Arr(((V)(D_427)), ((V)(0D)), ((V)("io"))));
return Call(start_78, V.Undef, c_422, NewObj(4).Put("kind", ((V)("land"))).Put("dur", ((V)(D_427))).Put("prio", ((V)((Truthy(crowd_426) ? 1D : 2D)))).Put("run", Fn((V _self430, int _argc431, V c_437, V t_438, V _a435, V _a436, V[] _rest432) => {
V s_439 = default;
V a_440 = default;
if (_self430.IsNullish) _self430 = GlobalV;
s_439 = Call(kv_60, V.Undef, sq_428, t_438);
a_440 = Call(kv_60, V.Undef, arms_429, t_438);
return (Truthy(crowd_426) ? Lit(ref _sh[20], _ln[20], Lit(ref _sh[18], _ln[18], s_439), Lit(ref _sh[19], _ln[19], a_440, a_440)) : Lit(ref _sh[22], _ln[22], Lit(ref _sh[21], _ln[21], s_439, a_440, a_440)));
return default;
}, 2, "run", false)).V);
return default;
}, 3, "land", false);
travel_82 = Fn((V _self441, int _argc442, V c_448, V to_449, V o_450, V then_451, V[] _rest443) => {
IC[] _ic459 = _ic;
V from_452 = default;
double dist_453 = 0;
V D_454 = default;
V H_455 = default;
double side_456 = 0;
V ease_457 = default;
V crowd_458 = default;
if (_self441.IsNullish) _self441 = GlobalV;
from_452 = Lit(ref _sh[23], _ln[23], GetC(c_448, "x", ref _ic459[154]), GetC(c_448, "y", ref _ic459[155]), GetC(c_448, "s", ref _ic459[156]));
dist_453 = Hypot((ToNum(GetC(to_449, "x", ref _ic459[157])) - ToNum(GetC(from_452, "x", ref _ic459[158]))), (ToNum(GetC(to_449, "y", ref _ic459[159])) - ToNum(GetC(from_452, "y", ref _ic459[160]))));
D_454 = (GetC(o_450, "ms", ref _ic459[161]) is var _t460 && Truthy(_t460) ? _t460 : ((V)(H343((200D + (dist_453 * 0.6)), 220D, 520D))));
H_455 = (!GetC(o_450, "h", ref _ic459[164]).IsNullish ? GetC(o_450, "h", ref _ic459[162]) : ((V)(Min((ToNum(GetC(c_448, "P", ref _ic459[163])) * 0.7), (8D + (dist_453 * 0.25))))));
side_456 = (Sign((ToNum(GetC(to_449, "x", ref _ic459[165])) - ToNum(GetC(from_452, "x", ref _ic459[166])))) * Min(1D, (System.Math.Abs((ToNum(GetC(to_449, "x", ref _ic459[167])) - ToNum(GetC(from_452, "x", ref _ic459[168])))) / (ToNum(GetC(c_448, "P", ref _ic459[169])) * 1.5))));
ease_457 = (Truthy(GetC(o_450, "back", ref _ic459[170])) ? outBack_57 : outQ_56);
crowd_458 = (!(!(Truthy(GetC(o_450, "crowd", ref _ic459[171])))) ? V.True : V.False);
return Call(start_78, V.Undef, c_448, NewObj(6).Put("kind", (GetC(o_450, "kind", ref _ic459[172]) is var _t461 && Truthy(_t461) ? _t461 : ((V)("go")))).Put("delay", GetC(o_450, "delay", ref _ic459[173])).Put("dur", D_454).Put("prio", ((V)((Truthy(crowd_458) ? 1D : 2D)))).Put("run", Fn((V _self462, int _argc463, V c_469, V t_470, V _a467, V _a468, V[] _rest464) => {
IC[] _ic477 = _ic;
double u_471 = 0;
V e_472 = default;
double air_473 = 0;
V arms_474 = default;
if (_self462.IsNullish) _self462 = GlobalV;
u_471 = H343((ToNum(t_470) / ToNum(D_454)), 0D, 1D);
e_472 = Call(ease_457, V.Undef, ((V)(u_471)));
air_473 = H475(u_471);
SetC(c_469, "x", Call(lerp_54, V.Undef, GetC(from_452, "x", ref _ic477[176]), GetC(to_449, "x", ref _ic477[177]), e_472), ref _ic477[178]);
SetC(c_469, "y", Call(lerp_54, V.Undef, GetC(from_452, "y", ref _ic477[181]), GetC(to_449, "y", ref _ic477[182]), e_472), ref _ic477[183]);
SetC(c_469, "s", Call(lerp_54, V.Undef, GetC(from_452, "s", ref _ic477[188]), (GetC(to_449, "s", ref _ic477[191]).IsNullish ? GetC(from_452, "s", ref _ic477[189]) : GetC(to_449, "s", ref _ic477[190])), ((V)(H478(u_471)))), ref _ic477[192]);
arms_474 = Lit(ref _sh[24], _ln[24], ((V)((34D * air_473))), ((V)((34D * air_473))), ((V)(((side_456 * 2.5) * air_473))));
return (Truthy(crowd_458) ? Lit(ref _sh[26], _ln[26], ((V)(40D)), Lit(ref _sh[25], _ln[25], ((V)((ToNum(H_455) * air_473))), ((V)(((-0.24) * air_473))), ((V)(((side_456 * 10D) * air_473)))), arms_474) : Lit(ref _sh[28], _ln[28], ((V)(40D)), Object_assign(Lit(ref _sh[27], _ln[27], Call(toU_77, V.Undef, c_469, ((V)((ToNum(H_455) * air_473)))), ((V)(((-0.24) * air_473))), ((V)(((side_456 * 10D) * air_473)))), arms_474)));
return default;
}, 2, "run", false)).Put("done", Fn((V _self480, int _argc481, V _a483, V _a484, V _a485, V _a486, V[] _rest482) => {
IC[] _ic487 = _ic;
if (_self480.IsNullish) _self480 = GlobalV;
SetC(c_448, "x", GetC(to_449, "x", ref _ic487[193]), ref _ic487[194]);
SetC(c_448, "y", GetC(to_449, "y", ref _ic487[195]), ref _ic487[196]);
if (!GetC(to_449, "s", ref _ic487[197]).IsNullish) {
SetC(c_448, "s", GetC(to_449, "s", ref _ic487[198]), ref _ic487[199]);
}
SetC(c_448, "z", (!GetC(to_449, "z", ref _ic487[201]).IsNullish ? GetC(to_449, "z", ref _ic487[200]) : ((V)(10D))), ref _ic487[202]);
if (!SEq(GetC(o_450, "land", ref _ic487[203]), (false ? V.True : V.False))) {
Call(land_81, V.Undef, c_448, (GetC(o_450, "land", ref _ic487[204]) is var _t488 && Truthy(_t488) ? _t488 : ((V)(0.3))), crowd_458);
}
if (Truthy(then_451)) {
Call(then_451, V.Undef);
}
return default;
}, 0, "done", false)).V);
return default;
}, 4, "travel", false);
burst_83 = Fn((V _self489, int _argc490, V c_496, V kind_497, V where_498, V n_499, V[] _rest491) => {
IC[] _ic503 = _ic;
V b_500 = default;
V W_501 = default;
V p_502 = default;
if (_self489.IsNullish) _self489 = GlobalV;
if ((!(Truthy(GetC(c_496, "I", ref _ic503[205]))) || !(Truthy(GetC(c_496, "bb", ref _ic503[206]))))) {
return default;
}
b_500 = GetC(c_496, "bb", ref _ic503[207]);
W_501 = (GetC(GetC(c_496, "I", ref _ic503[208]), "W", ref _ic503[209]) is var _t504 && Truthy(_t504) ? _t504 : NewObj(0).V);
p_502 = (SEqS(where_498, "feet") ? Arr(GetC(b_500, "cx", ref _ic503[210]), ((V)((ToNum(GetC(b_500, "gy", ref _ic503[211])) - 2D)))) : (SEqS(where_498, "head") ? Arr(GetC(b_500, "cx", ref _ic503[212]), Add(GetC(b_500, "top", ref _ic503[213]), ((V)(4D)))) : (SEqS(where_498, "temple") ? Arr(Add(GetC(b_500, "cx", ref _ic503[214]), ((V)((ToNum(GetC(b_500, "bw", ref _ic503[215])) * 0.34)))), Add(GetC(b_500, "top", ref _ic503[216]), ((V)((ToNum(GetC(b_500, "bw", ref _ic503[217])) * 0.2))))) : (GetK(W_501, where_498) is var _t505 && Truthy(_t505) ? _t505 : Arr(((V)(50D)), ((V)(50D)))))));
try {
V e_506 = default;
e_506 = GetC(GetC(window_43, "RiveRig", ref _ic503[218]), "emit", ref _ic503[219]);
if (Truthy(e_506)) {
Call(e_506, V.Undef, GetC(c_496, "I", ref _ic503[220]), kind_497, p_502, n_499);
}
} catch (System.Exception _ex507) {
V x_508 = default;
x_508 = Caught(_ex507);

}
return default;
}, 4, "burst", false);
edgeOf_89 = Fn((V _self509, int _argc510, V d_516, V th_517, V p_518, V _a515, V[] _rest511) => {
IC[] _ic521 = _ic;
double f_519 = 0;
double r_520 = 0;
if (_self509.IsNullish) _self509 = GlobalV;
f_519 = (ToNum(p_518) / (ToNum(p_518) - (ToNum(GetC(d_516, "w", ref _ic521[221])) * FdLibm.Sin(ToNum(th_517)))));
r_520 = (((ToNum(GetC(d_516, "w", ref _ic521[222])) * FdLibm.Cos(ToNum(th_517))) - (ToNum(GetC(d_516, "w", ref _ic521[223])) / 2D)) * f_519);
return (SEqS(GetC(d_516, "hinge", ref _ic521[228]), "left") ? Add(Add(GetC(d_516, "x0", ref _ic521[224]), ((V)((ToNum(GetC(d_516, "w", ref _ic521[225])) / 2D)))), ((V)(r_520))) : ((V)((ToNum(Add(GetC(d_516, "x0", ref _ic521[226]), ((V)((ToNum(GetC(d_516, "w", ref _ic521[227])) / 2D))))) - r_520))));
return default;
}, 3, "edgeOf", false);
doorClip_90 = Fn((V _self522, int _argc523, V now_529, V _a526, V _a527, V _a528, V[] _rest524) => {
MC[] _mc541 = _mc;
IC[] _ic537 = _ic;
double t_530 = 0;
double u_531 = 0;
double open_532 = 0;
double th_533 = 0;
double L_534 = 0;
double R_535 = 0;
V W_536 = default;
if (_self522.IsNullish) _self522 = GlobalV;
if (!(Truthy(shut_88))) {
return (false ? V.True : V.False);
}
t_530 = (ToNum(now_529) - ToNum(GetC(shut_88, "t0", ref _ic537[229])));
if ((t_530 < 0D)) {
return (true ? V.True : V.False);
}
u_531 = H343((t_530 / ToNum(GetC(shut_88, "ms", ref _ic537[230]))), 0D, 1D);
open_532 = (1D - (u_531 * u_531));
th_533 = (((ToNum(GetC(shut_88, "deg", ref _ic537[231])) * open_532) * System.Math.PI) / 180D);
L_534 = (-10000D);
R_535 = 10000D;
{
foreach (V _k538 in new JsIter(GetC(shut_88, "list", ref _ic537[232]))) {
V d_539 = default;
d_539 = _k538;
V e_540 = default;
e_540 = Call(edgeOf_89, V.Undef, d_539, ((V)(th_533)), GetC(shut_88, "persp", ref _ic537[233]));
if (SEqS(GetC(d_539, "hinge", ref _ic537[234]), "left")) {
if (Gt(e_540, GetC(d_539, "x0", ref _ic537[235]))) {
L_534 = Max(L_534, ToNum(Add(e_540, GetC(shut_88, "lead", ref _ic537[236]))));
}
} else {
if (Lt(e_540, Add(GetC(d_539, "x0", ref _ic537[237]), GetC(d_539, "w", ref _ic537[238])))) {
R_535 = Min(R_535, (ToNum(e_540) - ToNum(GetC(shut_88, "lead", ref _ic537[239]))));
}
}
}
}
W_536 = GetC(window_43, "innerWidth", ref _ic537[240]);
SetC(GetC(board_52, "style", ref _ic537[241]), "clipPath", ((V)(((L_534 >= R_535) ? "inset(0 0 0 100%)" : JsStrBuf.Begin().S("inset(0px ").V(InvokeC(((V)(Max(0D, (ToNum(W_536) - R_535)))), "toFixed", ref _mc541[75], ((V)(1D)))).S("px 0px ").V(InvokeC(((V)(Max(0D, L_534))), "toFixed", ref _mc541[76], ((V)(1D)))).S("px)").End()))), ref _ic537[242]);
return ((u_531 < 1D) ? V.True : V.False);
return default;
}, 1, "doorClip", false);
frame_96 = Fn((V _self542, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc557 = _mc;
IC[] _ic556 = _ic;
V now_549 = default;
V busy_550 = default;
V allReady_551 = default;
V want_552 = default;
V must_553 = default;
V rest_554 = default;
V on_555 = default;
if (_self542.IsNullish) _self542 = GlobalV;
now_549 = InvokeC(GV("performance", ref _ic556[243]), "now", ref _mc557[77]);
busy_550 = Call(doorClip_90, V.Undef, now_549);
allReady_551 = (true ? V.True : V.False);
want_552 = Arr();
{
foreach (V _k558 in new JsIter(InvokeC(C_70, "values", ref _mc557[78]))) {
V c_559 = default;
c_559 = _k558;
V ext_560 = default;
V body_561 = default;
V cur_562 = default;
double prio_563 = 0;
V list_564 = default;
V kept_565 = default;
if (!(Truthy(Call(ready_75, V.Undef, c_559)))) {
if (((((ToNum(now_549) - ToNum(GetC(c_559, "t0", ref _ic556[244]))) > 9000D) && !castTag_71.IsNullish) && !SEq(GetC(api_91, "_sent", ref _ic556[245]), castTag_71))) {
SetC(api_91, "_sent", castTag_71, ref _ic556[246]);
Call(post_51, V.Undef, Lit(ref _sh[29], _ln[29], ((V)("cast")), castTag_71, (false ? V.True : V.False), GetC(c_559, "key", ref _ic556[247])));
}
allReady_551 = (false ? V.True : V.False);
busy_550 = (busy_550 is var _t566 && Truthy(_t566) ? _t566 : (((ToNum(now_549) - ToNum(GetC(c_559, "t0", ref _ic556[248]))) < 9000D) ? V.True : V.False));
continue;
}
ext_560 = NewObj(0).V;
body_561 = NewObj(0).V;
cur_562 = Lit(ref _sh[30], _ln[30], ((V)(0D)), ((V)(0D)));
prio_563 = 0D;
list_564 = GetC(c_559, "moves", ref _ic556[249]);
SetC(c_559, "moves", Arr(), ref _ic556[250]);
SetC(c_559, "iter", list_564, ref _ic556[251]);
kept_565 = Arr();
{
foreach (V _k567 in new JsIter(list_564)) {
V m_568 = default;
m_568 = _k567;
double t_569 = 0;
V r_570 = default;
if (Truthy(GetC(m_568, "dead", ref _ic556[252]))) {
continue;
}
t_569 = (ToNum(now_549) - ToNum(GetC(m_568, "t0", ref _ic556[253])));
if ((t_569 < 0D)) {
if (Truthy(GetC(m_568, "before", ref _ic556[254]))) {
Object_assign(cur_562, GetC(m_568, "before", ref _ic556[255]));
}
PushC(kept_565, ref _mc557[79], m_568);
continue;
}
if (Ge(((V)(t_569)), GetC(m_568, "dur", ref _ic556[256]))) {
InvokeC(m_568, "run", ref _mc557[80], c_559, GetC(m_568, "dur", ref _ic556[257]));
if (Truthy(((!(Truthy(GetC(m_568, "dead", ref _ic556[258]))) ? V.True : V.False) is var _t571 && !Truthy(_t571) ? _t571 : GetC(m_568, "done", ref _ic556[259])))) {
InvokeC(m_568, "done", ref _mc557[81]);
}
continue;
}
r_570 = (InvokeC(m_568, "run", ref _mc557[82], c_559, ((V)(t_569))) is var _t572 && Truthy(_t572) ? _t572 : NewObj(0).V);
if (Truthy(GetC(m_568, "fin", ref _ic556[260]))) {
continue;
}
prio_563 = Max(prio_563, ToNum(GetC(m_568, "prio", ref _ic556[261])));
if (Truthy(GetC(r_570, "dx", ref _ic556[262]))) {
OpSetC(cur_562, "dx", 0, GetC(r_570, "dx", ref _ic556[263]), ref _ic556[264]);
}
if (Truthy(GetC(r_570, "dy", ref _ic556[265]))) {
OpSetC(cur_562, "dy", 0, GetC(r_570, "dy", ref _ic556[266]), ref _ic556[267]);
}
if (!GetC(r_570, "k", ref _ic556[268]).IsNullish) {
SetC(cur_562, "k", ((V)((ToNum((GetC(cur_562, "k", ref _ic556[270]).IsNullish ? ((V)(1D)) : GetC(cur_562, "k", ref _ic556[269]))) * ToNum(GetC(r_570, "k", ref _ic556[271]))))), ref _ic556[272]);
}
if (!GetC(r_570, "o", ref _ic556[273]).IsNullish) {
SetC(cur_562, "o", ((V)((ToNum((GetC(cur_562, "o", ref _ic556[275]).IsNullish ? ((V)(1D)) : GetC(cur_562, "o", ref _ic556[274]))) * ToNum(GetC(r_570, "o", ref _ic556[276]))))), ref _ic556[277]);
}
if (!GetC(r_570, "z", ref _ic556[278]).IsNullish) {
SetC(cur_562, "z", ((V)(Max(ToNum((GetC(cur_562, "z", ref _ic556[279]) is var _t573 && Truthy(_t573) ? _t573 : ((V)(0D)))), ToNum(GetC(r_570, "z", ref _ic556[280]))))), ref _ic556[281]);
}
if (Truthy(GetC(r_570, "ext", ref _ic556[282]))) {
{
foreach (V _k574 in ForInKeys(GetC(r_570, "ext", ref _ic556[283]))) {
V k_575 = default;
k_575 = _k574;
SetK(ext_560, k_575, Add((GetK(ext_560, k_575) is var _t576 && Truthy(_t576) ? _t576 : ((V)(0D))), GetK(GetC(r_570, "ext", ref _ic556[284]), k_575)));
}
}
}
if (Truthy(GetC(r_570, "body", ref _ic556[285]))) {
{
foreach (V _k577 in ForInKeys(GetC(r_570, "body", ref _ic556[286]))) {
V k_578 = default;
k_578 = _k577;
SetK(body_561, k_578, Add((GetK(body_561, k_578) is var _t579 && Truthy(_t579) ? _t579 : ((V)(0D))), GetK(GetC(r_570, "body", ref _ic556[287]), k_578)));
}
}
}
PushC(kept_565, ref _mc557[83], m_568);
}
}
SetC(c_559, "iter", V.Null, ref _ic556[288]);
SetC(c_559, "moves", InvokeC(InvokeC(kept_565, "filter", ref _mc557[84], Fn((V _arrowThis587, int _argc580, V m_586, V _a583, V _a584, V _a585, V[] _rest581) => {
IC[] _ic588 = _ic;
return (!(Truthy(GetC(m_586, "dead", ref _ic588[290]))) ? V.True : V.False);
}, 1, "", true)), "concat", ref _mc557[85], GetC(c_559, "moves", ref _ic556[289])), ref _ic556[291]);
OpSetC(c_559, "vx", 2, ((V)(0.86)), ref _ic556[292]);
OpSetC(c_559, "vy", 2, ((V)(0.86)), ref _ic556[293]);
if (Truthy((GetC(c_559, "sway", ref _ic556[294]) is var _t589 && !Truthy(_t589) ? _t589 : (Gt(now_549, GetC(GetC(c_559, "sway", ref _ic556[295]), "t0", ref _ic556[296])) ? V.True : V.False)))) {
double w_590 = 0;
w_590 = ((ToNum(now_549) - ToNum(GetC(GetC(c_559, "sway", ref _ic556[297]), "t0", ref _ic556[298]))) / 1000D);
SetC(body_561, "tilt", Add((GetC(body_561, "tilt", ref _ic556[299]) is var _t591 && Truthy(_t591) ? _t591 : ((V)(0D))), ((V)((3D * FdLibm.Sin(ToNum(Add(((V)((w_590 * 2.4))), GetC(GetC(c_559, "sway", ref _ic556[300]), "ph", ref _ic556[301])))))))), ref _ic556[302]);
SetC(body_561, "sq", Add((GetC(body_561, "sq", ref _ic556[303]) is var _t592 && Truthy(_t592) ? _t592 : ((V)(0D))), ((V)((0.02 * FdLibm.Sin(ToNum(Add(((V)((w_590 * 4.8))), GetC(GetC(c_559, "sway", ref _ic556[304]), "ph", ref _ic556[305])))))))), ref _ic556[306]);
busy_550 = (true ? V.True : V.False);
}
if (!GetC(ext_560, "sq", ref _ic556[307]).IsNullish) {
SetC(ext_560, "sq", ((V)(H343(ToNum(GetC(ext_560, "sq", ref _ic556[308])), (-0.45), 0.45))), ref _ic556[309]);
}
if (GtN(GetC(ext_560, "lift", ref _ic556[310]), LIFT_CAP_64)) {
SetC(body_561, "lift", Add((GetC(body_561, "lift", ref _ic556[311]) is var _t593 && Truthy(_t593) ? _t593 : ((V)(0D))), ((V)(((ToNum(GetC(ext_560, "lift", ref _ic556[312])) - LIFT_CAP_64) * ToNum((GetC(c_559, "kNow", ref _ic556[313]) is var _t594 && Truthy(_t594) ? _t594 : ((V)(0D)))))))), ref _ic556[314]);
SetC(ext_560, "lift", ((V)(LIFT_CAP_64)), ref _ic556[315]);
}
SetC(body_561, "rigLift", (GetC(ext_560, "lift", ref _ic556[316]) is var _t595 && Truthy(_t595) ? _t595 : ((V)(0D))), ref _ic556[317]);
SetC(c_559, "cur", cur_562, ref _ic556[318]);
if (Truthy(GetC(c_559, "ctrl", ref _ic556[319]))) {
InvokeC(GetC(c_559, "ctrl", ref _ic556[320]), "ext", ref _mc557[86], ext_560);
}
Call(draw_76, V.Undef, c_559, body_561);
if (Truthy(GetLen(GetC(c_559, "moves", ref _ic556[321])))) {
SetC(c_559, "settle", Add(now_549, ((V)(450D))), ref _ic556[322]);
busy_550 = (true ? V.True : V.False);
}
SetC(c_559, "prio", ((V)(prio_563)), ref _ic556[323]);
if (Truthy((GetLen(GetC(c_559, "moves", ref _ic556[324])) is var _t596 && Truthy(_t596) ? _t596 : (Lt(now_549, GetC(c_559, "settle", ref _ic556[325])) ? V.True : V.False)))) {
PushC(want_552, ref _mc557[87], c_559);
if (Truthy(GetC(c_559, "I", ref _ic556[326]))) {
SetC(GetC(c_559, "I", ref _ic556[329]), "blinkAt", ((V)(Max(ToNum(GetC(GetC(c_559, "I", ref _ic556[327]), "blinkAt", ref _ic556[328])), ToNum(Add(now_549, ((V)(700D))))))), ref _ic556[330]);
if (!(Truthy(GetLen(GetC(c_559, "moves", ref _ic556[331]))))) {
SetC(GetC(c_559, "I", ref _ic556[332]), "gl", Arr(((V)(0D)), ((V)(0D))), ref _ic556[333]);
SetC(GetC(c_559, "I", ref _ic556[334]), "glAt", Add(now_549, ((V)(4000D))), ref _ic556[335]);
}
}
busy_550 = (true ? V.True : V.False);
}
}
}
must_553 = InvokeC(want_552, "filter", ref _mc557[88], Fn((V _arrowThis604, int _argc597, V c_603, V _a600, V _a601, V _a602, V[] _rest598) => {
IC[] _ic605 = _ic;
return (GeN(GetC(c_603, "prio", ref _ic605[336]), 2D) ? V.True : V.False);
}, 1, "", true));
rest_554 = InvokeC(InvokeC(InvokeC(want_552, "filter", ref _mc557[89], Fn((V _arrowThis623, int _argc616, V c_622, V _a619, V _a620, V _a621, V[] _rest617) => {
IC[] _ic624 = _ic;
return (LtN(GetC(c_622, "prio", ref _ic624[339]), 2D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _mc557[90], Fn((V _arrowThis614, int _argc606, V a_612, V b_613, V _a610, V _a611, V[] _rest607) => {
IC[] _ic615 = _ic;
return ((V)((ToNum(GetC(a_612, "lastR", ref _ic615[337])) - ToNum(GetC(b_613, "lastR", ref _ic615[338])))));
}, 2, "", true)), "slice", ref _mc557[91], ((V)(0D)), ((V)(BUDGET_63)));
on_555 = New(GV("Set", ref _ic556[340]), InvokeC(must_553, "concat", ref _mc557[92], rest_554));
{
foreach (V _k625 in new JsIter(InvokeC(C_70, "values", ref _mc557[93]))) {
V c_626 = default;
c_626 = _k625;
if (((!(Truthy(GetC(c_626, "bb", ref _ic556[341]))) || !(Truthy(GetC(c_626, "I", ref _ic556[342])))) || !(Truthy(GetC(GetC(c_626, "I", ref _ic556[343]), "generic", ref _ic556[344]))))) {
continue;
}
SetC(GetC(c_626, "I", ref _ic556[345]), "ready", InvokeC(on_555, "has", ref _mc557[94], c_626), ref _ic556[346]);
if (Truthy(GetC(GetC(c_626, "I", ref _ic556[347]), "ready", ref _ic556[348]))) {
SetC(c_626, "lastR", now_549, ref _ic556[349]);
}
}
}
if (Truthy((((allReady_551 is var _t627 && !Truthy(_t627) ? _t627 : (!castTag_71.IsNullish ? V.True : V.False)) is var _t628 && !Truthy(_t628) ? _t628 : GetC(C_70, "size", ref _ic556[350])) is var _t629 && !Truthy(_t629) ? _t629 : (!(Truthy(GetC(api_91, "_sent", ref _ic556[351]))) ? V.True : V.False)))) {
SetC(api_91, "_sent", castTag_71, ref _ic556[352]);
Call(post_51, V.Undef, Lit(ref _sh[31], _ln[31], ((V)("cast")), castTag_71, (true ? V.True : V.False)));
}
if (Truthy(busy_550)) {
Call(GV("requestAnimationFrame", ref _ic556[353]), V.Undef, frame_96);
} else {
running_92 = (false ? V.True : V.False);
sleeping_94 = (true ? V.True : V.False);
Call(sync_95, V.Undef);
}
return default;
}, 0, "frame", false);
kick_97 = Fn((V _self630, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
IC[] _ic637 = _ic;
if (_self630.IsNullish) _self630 = GlobalV;
if (Truthy(sleeping_94)) {
sleeping_94 = (false ? V.True : V.False);
Call(sync_95, V.Undef);
}
if (!(Truthy(running_92))) {
running_92 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic637[354]), V.Undef, frame_96);
}
return default;
}, 0, "kick", false);
post_51 = Fn((V _arrowThis645, int _argc638, V m_644, V _a641, V _a642, V _a643, V[] _rest639) => {
MC[] _mc648 = _mc;
IC[] _ic647 = _ic;
V s_646 = default;
s_646 = InvokeC(GV("JSON", ref _ic647[355]), "stringify", ref _mc648[95], m_644);
if (Truthy(GetC(window_43, "ReactNativeWebView", ref _ic647[356]))) {
InvokeC(GetC(window_43, "ReactNativeWebView", ref _ic647[357]), "postMessage", ref _mc648[96], s_646);
} else {
PushC(SetC(window_43, "__sortOut", (GetC(window_43, "__sortOut", ref _ic647[358]) is var _t649 && Truthy(_t649) ? _t649 : Arr()), ref _ic647[359]), ref _mc648[97], m_644);
}
return default;
}, 1, "", true);
board_52 = InvokeC(GV("document", ref _ic650[360]), "getElementById", ref _mc651[98], ((V)("board")));
clamp_53 = Fn((V _arrowThis658, int _argc652, V v_346, V a_344, V b_345, V _a657, V[] _rest653) => {
return ((V)(Max(ToNum(a_344), Min(ToNum(b_345), ToNum(v_346)))));
}, 3, "", true);
lerp_54 = Fn((V _arrowThis668, int _argc659, V a_665, V b_666, V t_667, V _a664, V[] _rest660) => {
return Add(a_665, ((V)(((ToNum(b_666) - ToNum(a_665)) * ToNum(t_667)))));
}, 3, "", true);
SM_55 = Fn((V _arrowThis676, int _argc669, V x_675, V _a672, V _a673, V _a674, V[] _rest670) => {
x_675 = ((V)(H343(ToNum(x_675), 0D, 1D)));
return ((V)(((ToNum(x_675) * ToNum(x_675)) * (3D - (2D * ToNum(x_675))))));
return default;
}, 1, "", true);
outQ_56 = Fn((V _arrowThis683, int _argc677, V u_479, V _a680, V _a681, V _a682, V[] _rest678) => {
return ((V)((1D - ((1D - ToNum(u_479)) * (1D - ToNum(u_479))))));
}, 1, "", true);
outBack_57 = Fn((V _arrowThis691, int _argc684, V u_690, V _a687, V _a688, V _a689, V[] _rest685) => {
double v_692 = 0;
v_692 = (ToNum(u_690) - 1D);
return ((V)(((1D + (((2.70158 * v_692) * v_692) * v_692)) + ((1.70158 * v_692) * v_692))));
return default;
}, 1, "", true);
bounce_58 = Fn((V _arrowThis700, int _argc693, V t_699, V _a696, V _a697, V _a698, V[] _rest694) => {
double u_701 = 0;
if (LtN(t_699, (1D / 2.75))) {
return ((V)(((7.5625 * ToNum(t_699)) * ToNum(t_699))));
}
if (LtN(t_699, (2D / 2.75))) {
double u_702 = 0;
u_702 = (ToNum(t_699) - (1.5 / 2.75));
return ((V)((((7.5625 * u_702) * u_702) + 0.75)));
}
if (LtN(t_699, (2.5 / 2.75))) {
double u_703 = 0;
u_703 = (ToNum(t_699) - (2.25 / 2.75));
return ((V)((((7.5625 * u_703) * u_703) + 0.9375)));
}
u_701 = (ToNum(t_699) - (2.625 / 2.75));
return ((V)((((7.5625 * u_701) * u_701) + 0.984375)));
return default;
}, 1, "", true);
parab_59 = Fn((V _arrowThis710, int _argc704, V u_476, V _a707, V _a708, V _a709, V[] _rest705) => {
return ((V)(((LeN(u_476, 0D) || GeN(u_476, 1D)) ? 0D : ((4D * ToNum(u_476)) * (1D - ToNum(u_476))))));
}, 1, "", true);
kv_60 = V.Null;
AR_61 = Fn((V _arrowThis718, int _argc711, V K_717, V _a714, V _a715, V _a716, V[] _rest712) => {
return Lit(ref _sh[32], _ln[32], K_717, K_717);
}, 1, "", true);
ER_62 = Fn((V _arrowThis726, int _argc719, V K_725, V _a722, V _a723, V _a724, V[] _rest720) => {
return Lit(ref _sh[33], _ln[33], K_725, K_725);
}, 1, "", true);
BUDGET_63 = 2D;
LIFT_CAP_64 = 40D;
FAB_65 = V.Null;
isGrain_67 = Fn((V _arrowThis734, int _argc727, V f_733, V _a730, V _a731, V _a732, V[] _rest728) => {
MC[] _mc735 = _mc;
return (((f_733 is var _t736 && !Truthy(_t736) ? _t736 : InvokeC(f_733, "querySelector", ref _mc735[99], ((V)("feTurbulence")))) is var _t737 && !Truthy(_t737) ? _t737 : (!(Truthy(InvokeC(f_733, "querySelector", ref _mc735[100], ((V)("feDisplacementMap"))))) ? V.True : V.False)) is var _t738 && !Truthy(_t738) ? _t738 : InvokeC(f_733, "querySelector", ref _mc735[101], ((V)("feBlend[mode=\"multiply\"]"))));
}, 1, "", true);
C_70 = New(GV("Map", ref _ic650[361]));
castTag_71 = V.Null;
toU_77 = Fn((V _arrowThis747, int _argc739, V c_745, V dp_746, V _a743, V _a744, V[] _rest740) => {
IC[] _ic748 = _ic;
return ((V)((Truthy(GetC(c_745, "kNow", ref _ic748[363])) ? (ToNum(dp_746) / ToNum(GetC(c_745, "kNow", ref _ic748[362]))) : 0D)));
}, 2, "", true);
TRAVEL_80 = Arr(((V)("go")), ((V)("tumble")), ((V)("correct")), ((V)("wrong")), ((V)("caught")), ((V)("win")), ((V)("land")), ((V)("huh")), ((V)("sad")));
glow_84 = Fn((V _arrowThis757, int _argc749, V c_755, V ms_756, V _a753, V _a754, V[] _rest750) => {
return Call(start_78, V.Undef, c_755, NewObj(3).Put("kind", ((V)("glow"))).Put("dur", ms_756).Put("run", Fn((V _self758, int _argc759, V _a761, V _a762, V _a763, V _a764, V[] _rest760) => {
if (_self758.IsNullish) _self758 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
}, 2, "", true);
later_85 = Fn((V _arrowThis773, int _argc765, V ms_771, V fn_772, V _a769, V _a770, V[] _rest766) => {
IC[] _ic774 = _ic;
return Call(GV("setTimeout", ref _ic774[364]), V.Undef, fn_772, ms_771);
}, 2, "", true);
letGo_86 = Fn((V _arrowThis782, int _argc775, V c_781, V _a778, V _a779, V _a780, V[] _rest776) => {
MC[] _mc785 = _mc;
IC[] _ic783 = _ic;
if (Truthy((GetC(c_781, "held", ref _ic783[365]) is var _t784 && !Truthy(_t784) ? _t784 : (!(Truthy(GetC(GetC(c_781, "held", ref _ic783[366]), "rel", ref _ic783[367]))) ? V.True : V.False)))) {
SetC(GetC(c_781, "held", ref _ic783[369]), "rel", InvokeC(GV("performance", ref _ic783[368]), "now", ref _mc785[102]), ref _ic783[370]);
}
SetC(c_781, "held", V.Null, ref _ic783[371]);
InvokeC(GetC(GetC(c_781, "el", ref _ic783[372]), "classList", ref _ic783[373]), "remove", ref _mc785[103], ((V)("air")));
return default;
}, 1, "", true);
play_87 = Fn((V _arrowThis794, int _argc786, V c_792, V name_793, V _a790, V _a791, V[] _rest787) => {
MC[] _mc798 = _mc;
IC[] _ic795 = _ic;
if (Truthy(((GetC(c_792, "ctrl", ref _ic795[374]) is var _t796 && !Truthy(_t796) ? _t796 : GetC(c_792, "I", ref _ic795[375])) is var _t797 && !Truthy(_t797) ? _t797 : (!SEq(GetC(GetC(GetC(c_792, "I", ref _ic795[376]), "cur", ref _ic795[377]), "name", ref _ic795[378]), name_793) ? V.True : V.False)))) {
InvokeC(GetC(c_792, "ctrl", ref _ic795[379]), "play", ref _mc798[104], name_793);
}
return default;
}, 2, "", true);
shut_88 = V.Null;
api_91 = NewObj(15).Put("cast", Fn((V _self799, int _argc800, V list_806, V tag_807, V _a804, V _a805, V[] _rest801) => {
MC[] _mc819 = _mc;
IC[] _ic809 = _ic;
V ids_808 = default;
if (_self799.IsNullish) _self799 = GlobalV;
castTag_71 = tag_807;
SetC(api_91, "_sent", V.Null, ref _ic809[380]);
shut_88 = V.Null;
SetC(GetC(board_52, "style", ref _ic809[381]), "clipPath", ((V)("")), ref _ic809[382]);
ids_808 = New(GV("Set", ref _ic809[384]), InvokeC(list_806, "map", ref _mc819[105], Fn((V _arrowThis817, int _argc810, V c_816, V _a813, V _a814, V _a815, V[] _rest811) => {
IC[] _ic818 = _ic;
return GetC(c_816, "id", ref _ic818[383]);
}, 1, "", true)));
{
foreach (V _k820 in new JsIter(C_70)) {
V id_821 = default;
V c_822 = default;
{ V _t823 = ListOf(_k820);
{ V _t824 = GetIdx(_t823, 0D);
id_821 = _t824; }
{ V _t825 = GetIdx(_t823, 1D);
c_822 = _t825; }
}
if (!(Truthy(InvokeC(ids_808, "has", ref _mc819[106], id_821)))) {
Call(unmount_73, V.Undef, c_822);
InvokeC(C_70, "delete", ref _mc819[107], id_821);
}
}
}
{
foreach (V _k826 in new JsIter(list_806)) {
V it_827 = default;
it_827 = _k826;
V c_828 = default;
c_828 = InvokeC(C_70, "get", ref _mc819[108], GetC(it_827, "id", ref _ic809[385]));
if (Truthy((c_828 is var _t829 && !Truthy(_t829) ? _t829 : (!SEq(GetC(c_828, "key", ref _ic809[386]), GetC(it_827, "key", ref _ic809[387])) ? V.True : V.False)))) {
Call(unmount_73, V.Undef, c_828);
InvokeC(C_70, "delete", ref _mc819[109], GetC(it_827, "id", ref _ic809[388]));
c_828 = V.Null;
}
if (!(Truthy(c_828))) {
c_828 = Lit(ref _sh[34], _ln[34], GetC(it_827, "id", ref _ic809[389]), GetC(it_827, "key", ref _ic809[390]), Arr(), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
InvokeC(C_70, "set", ref _mc819[110], GetC(it_827, "id", ref _ic809[391]), c_828);
Call(mount_72, V.Undef, c_828);
}
Object_assign(c_828, Lit(ref _sh[35], _ln[35], GetC(it_827, "P", ref _ic809[392]), ((V)((-1000D))), ((V)((-1000D))), ((V)(1D)), ((V)(0D)), ((V)(10D)), V.Null, V.Null, V.Null));
SetC(c_828, "moves", Arr(), ref _ic809[393]);
InvokeC(GetC(GetC(c_828, "el", ref _ic809[394]), "classList", ref _ic809[395]), "remove", ref _mc819[111], ((V)("air")));
if (Truthy(GetC(c_828, "bb", ref _ic809[396]))) {
Call(play_87, V.Undef, c_828, ((V)("idle")));
SetC(c_828, "settle", Add(InvokeC(GV("performance", ref _ic809[397]), "now", ref _mc819[112]), ((V)(300D))), ref _ic809[398]);
}
}
}
Call(kick_97, V.Undef);
return default;
}, 2, "cast", false)).Put("place", Fn((V _self830, int _argc831, V id_837, V p_838, V _a835, V _a836, V[] _rest832) => {
MC[] _mc840 = _mc;
IC[] _ic841 = _ic;
V c_839 = default;
if (_self830.IsNullish) _self830 = GlobalV;
c_839 = InvokeC(C_70, "get", ref _mc840[113], id_837);
if (!(Truthy(c_839))) {
return default;
}
Call(stop_79, V.Undef, c_839);
SetC(c_839, "held", V.Null, ref _ic841[399]);
SetC(c_839, "sway", V.Null, ref _ic841[400]);
InvokeC(GetC(GetC(c_839, "el", ref _ic841[401]), "classList", ref _ic841[402]), "remove", ref _mc840[114], ((V)("air")));
Object_assign(c_839, Lit(ref _sh[36], _ln[36], GetC(p_838, "x", ref _ic841[403]), GetC(p_838, "y", ref _ic841[404]), (GetC(p_838, "s", ref _ic841[406]).IsNullish ? ((V)(1D)) : GetC(p_838, "s", ref _ic841[405])), (GetC(p_838, "z", ref _ic841[408]).IsNullish ? ((V)(10D)) : GetC(p_838, "z", ref _ic841[407]))));
if (!GetC(p_838, "o", ref _ic841[409]).IsNullish) {
SetC(c_839, "o", GetC(p_838, "o", ref _ic841[410]), ref _ic841[411]);
}
Call(play_87, V.Undef, c_839, ((V)("idle")));
SetC(c_839, "settle", Add(InvokeC(GV("performance", ref _ic841[412]), "now", ref _mc840[115]), ((V)(300D))), ref _ic841[413]);
Call(kick_97, V.Undef);
return default;
}, 2, "place", false)).Put("hideAll", Fn((V _self842, int _argc843, V _a845, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc850 = _mc;
IC[] _ic852 = _ic;
if (_self842.IsNullish) _self842 = GlobalV;
{
foreach (V _k849 in new JsIter(InvokeC(C_70, "values", ref _mc850[116]))) {
V c_851 = default;
c_851 = _k849;
Call(stop_79, V.Undef, c_851);
SetC(c_851, "held", V.Null, ref _ic852[414]);
SetC(c_851, "sway", V.Null, ref _ic852[415]);
SetC(c_851, "o", ((V)(0D)), ref _ic852[416]);
}
}
shut_88 = V.Null;
SetC(GetC(board_52, "style", ref _ic852[417]), "clipPath", ((V)("")), ref _ic852[418]);
Call(kick_97, V.Undef);
return default;
}, 0, "hideAll", false)).Put("tumble", Fn((V _self853, int _argc854, V id_860, V from_861, V to_862, V delay_863, V[] _rest855) => {
MC[] _mc869 = _mc;
IC[] _ic870 = _ic;
V c_866 = default;
double D_867 = 0;
double up_868 = 0;
V peak_864 = default;
V inside_865 = default;
if (_self853.IsNullish) _self853 = GlobalV;
peak_864 = (_argc854 > 4 ? _rest855[0] : V.Undef);
inside_865 = (_argc854 > 5 ? _rest855[1] : V.Undef);
c_866 = InvokeC(C_70, "get", ref _mc869[117], id_860);
if (!(Truthy(c_866))) {
return default;
}
Call(stop_79, V.Undef, c_866);
SetC(c_866, "held", V.Null, ref _ic870[419]);
SetC(c_866, "sway", V.Null, ref _ic870[420]);
Call(play_87, V.Undef, c_866, ((V)("idle")));
if (Truthy(inside_865)) {
Object_assign(c_866, Lit(ref _sh[37], _ln[37], GetC(to_862, "x", ref _ic870[421]), GetC(to_862, "y", ref _ic870[422]), GetC(to_862, "s", ref _ic870[423]), ((V)(10D)), ((V)(1D))));
Call(start_78, V.Undef, c_866, NewObj(4).Put("kind", ((V)("tumble"))).Put("dur", ((V)(140D))).Put("prio", ((V)(1D))).Put("run", Fn((V _self871, int _argc872, V c_878, V t_879, V _a876, V _a877, V[] _rest873) => {
if (_self871.IsNullish) _self871 = GlobalV;
return Lit(ref _sh[38], _ln[38], ((V)((ToNum(t_879) / 140D))));
return default;
}, 2, "run", false)).V);
return default;
}
Object_assign(c_866, Lit(ref _sh[39], _ln[39], GetC(from_861, "x", ref _ic870[424]), GetC(from_861, "y", ref _ic870[425]), GetC(from_861, "s", ref _ic870[426]), ((V)(30D)), ((V)(1D))));
D_867 = 560D;
up_868 = 230D;
Call(start_78, V.Undef, c_866, NewObj(7).Put("kind", ((V)("tumble"))).Put("delay", delay_863).Put("dur", ((V)(D_867))).Put("prio", ((V)(1D))).Put("before", Lit(ref _sh[40], _ln[40], ((V)(0D)))).Put("run", Fn((V _self880, int _argc881, V c_887, V t_888, V _a885, V _a886, V[] _rest882) => {
IC[] _ic891 = _ic;
double u_889 = 0;
double fall_890 = 0;
if (_self880.IsNullish) _self880 = GlobalV;
u_889 = (ToNum(t_888) / D_867);
SetC(c_887, "x", Call(lerp_54, V.Undef, GetC(from_861, "x", ref _ic891[429]), GetC(to_862, "x", ref _ic891[430]), ((V)(H478(u_889)))), ref _ic891[431]);
SetC(c_887, "y", (LtN(t_888, up_868) ? Call(lerp_54, V.Undef, GetC(from_861, "y", ref _ic891[433]), peak_864, ((V)(H478((ToNum(t_888) / up_868))))) : Call(lerp_54, V.Undef, peak_864, GetC(to_862, "y", ref _ic891[435]), Call(bounce_58, V.Undef, ((V)(((ToNum(t_888) - up_868) / (D_867 - up_868))))))), ref _ic891[436]);
SetC(c_887, "s", Call(lerp_54, V.Undef, GetC(from_861, "s", ref _ic891[439]), GetC(to_862, "s", ref _ic891[440]), ((V)(u_889))), ref _ic891[441]);
fall_890 = (LtN(t_888, up_868) ? 1D : H343((1D - ((ToNum(t_888) - up_868) / 160D)), 0D, 1D));
return Lit(ref _sh[43], _ln[43], ((V)(H343((ToNum(t_888) / 90D), 0D, 1D))), Lit(ref _sh[41], _ln[41], ((V)(((-0.2) * fall_890))), ((V)(((9D * fall_890) * FdLibm.Sin((ToNum(t_888) / 45D)))))), Lit(ref _sh[42], _ln[42], ((V)((44D * fall_890))), ((V)((44D * fall_890))), ((V)(fall_890)), ((V)((0.5 * fall_890)))));
return default;
}, 2, "run", false)).Put("done", Fn((V _self892, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
IC[] _ic899 = _ic;
if (_self892.IsNullish) _self892 = GlobalV;
SetC(c_866, "x", GetC(to_862, "x", ref _ic899[442]), ref _ic899[443]);
SetC(c_866, "y", GetC(to_862, "y", ref _ic899[444]), ref _ic899[445]);
SetC(c_866, "s", GetC(to_862, "s", ref _ic899[446]), ref _ic899[447]);
SetC(c_866, "z", ((V)(10D)), ref _ic899[448]);
Call(land_81, V.Undef, c_866, ((V)(0.26)), (true ? V.True : V.False));
return default;
}, 0, "done", false)).V);
return default;
}, 6, "tumble", false)).Put("hold", Fn((V _self900, int _argc901, V id_907, V mode_908, V _a905, V _a906, V[] _rest902) => {
MC[] _mc911 = _mc;
IC[] _ic912 = _ic;
V c_909 = default;
V h_910 = default;
if (_self900.IsNullish) _self900 = GlobalV;
c_909 = InvokeC(C_70, "get", ref _mc911[118], id_907);
if (!(Truthy(c_909))) {
return default;
}
if (!(Truthy(mode_908))) {
if (!(Truthy(GetC(c_909, "held", ref _ic912[449])))) {
return default;
}
SetC(GetC(c_909, "held", ref _ic912[451]), "rel", InvokeC(GV("performance", ref _ic912[450]), "now", ref _mc911[119]), ref _ic912[452]);
SetC(c_909, "held", V.Null, ref _ic912[453]);
InvokeC(GetC(GetC(c_909, "el", ref _ic912[454]), "classList", ref _ic912[455]), "remove", ref _mc911[120], ((V)("air")));
Call(play_87, V.Undef, c_909, ((V)("idle")));
Call(kick_97, V.Undef);
return default;
}
Call(stop_79, V.Undef, c_909, InvokeC(TRAVEL_80, "concat", ref _mc911[121], ((V)("held"))));
SetC(c_909, "sway", V.Null, ref _ic912[456]);
SetC(c_909, "vx", ((V)(0D)), ref _ic912[457]);
SetC(c_909, "vy", ((V)(0D)), ref _ic912[458]);
if (SEqS(mode_908, "drag")) {
InvokeC(GetC(GetC(c_909, "el", ref _ic912[459]), "classList", ref _ic912[460]), "add", ref _mc911[122], ((V)("air")));
} else {
InvokeC(GetC(GetC(c_909, "el", ref _ic912[461]), "classList", ref _ic912[462]), "remove", ref _mc911[123], ((V)("air")));
}
Call(play_87, V.Undef, c_909, ((V)("sortHeld")));
h_910 = Lit(ref _sh[44], _ln[44], mode_908, ((V)(0D)));
SetC(c_909, "held", h_910, ref _ic912[463]);
Call(start_78, V.Undef, c_909, NewObj(4).Put("kind", ((V)("held"))).Put("dur", ((V)(1000000000D))).Put("prio", ((V)(3D))).Put("run", Fn((V _self913, int _argc914, V c_920, V t_921, V _a918, V _a919, V[] _rest915) => {
MC[] _mc932 = _mc;
IC[] _ic931 = _ic;
V now_922 = default;
double env_923 = 0;
V drag_924 = default;
double w_925 = 0;
V pop_926 = default;
double wig_927 = 0;
double sway_928 = 0;
double lift_929 = 0;
double kick_930 = 0;
if (_self913.IsNullish) _self913 = GlobalV;
now_922 = InvokeC(GV("performance", ref _ic931[464]), "now", ref _mc932[124]);
env_923 = (Truthy(GetC(h_910, "rel", ref _ic931[466])) ? (1D - H343(((ToNum(now_922) - ToNum(GetC(h_910, "rel", ref _ic931[465]))) / 160D), 0D, 1D)) : H343((ToNum(t_921) / 110D), 0D, 1D));
if (Truthy((GetC(h_910, "rel", ref _ic931[467]) is var _t933 && !Truthy(_t933) ? _t933 : ((env_923 <= 0D) ? V.True : V.False)))) {
SetC(_self913, "fin", (true ? V.True : V.False), ref _ic931[468]);
return NewObj(0).V;
}
drag_924 = (SEqS(GetC(h_910, "mode", ref _ic931[469]), "drag") ? V.True : V.False);
w_925 = (ToNum(t_921) / 1000D);
pop_926 = Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.36))), ((V)("o"))), Arr(((V)(220D)), ((V)((-0.18))), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.24))), ((V)("io")))), ((V)(Min(ToNum(t_921), 340D))));
wig_927 = FdLibm.Sin((((w_925 * System.Math.PI) * 2D) * (Truthy(drag_924) ? 3.2 : 2.2)));
sway_928 = H343(((-ToNum(GetC(c_920, "vx", ref _ic931[470]))) * 0.022), (-16D), 16D);
lift_929 = (Truthy(drag_924) ? 5D : (6D + (2D * FdLibm.Sin((((w_925 * System.Math.PI) * 2D) * 1.2)))));
kick_930 = (Truthy(drag_924) ? FdLibm.Sin((((w_925 * System.Math.PI) * 2D) * 3.2)) : 0D);
return Lit(ref _sh[46], _ln[46], ((V)(60D)), Lit(ref _sh[45], _ln[45], Call(toU_77, V.Undef, c_920, ((V)((lift_929 * env_923)))), ((V)((ToNum(Add(pop_926, ((V)(((Truthy(drag_924) ? 0.04 : 0.03) * FdLibm.Sin((((w_925 * System.Math.PI) * 2D) * 4.4))))))) * env_923))), ((V)(((((Truthy(drag_924) ? 7D : 4D) * wig_927) + sway_928) * env_923))), ((V)(((((Truthy(drag_924) ? 1.6 : 1D) * wig_927) + (sway_928 * 0.12)) * env_923))), ((V)((H343(((-ToNum(GetC(c_920, "vx", ref _ic931[471]))) * 0.004), (-3D), 3D) * env_923))), ((V)((((38D + (10D * wig_927)) - (sway_928 * 0.8)) * env_923))), ((V)((((38D - (10D * wig_927)) - (sway_928 * 0.8)) * env_923))), ((V)((((-sway_928) * 0.7) * env_923))), ((V)((((-sway_928) * 0.7) * env_923))), ((V)(((2.4 * Max(0D, kick_930)) * env_923))), ((V)(((2.4 * Max(0D, (-kick_930))) * env_923)))));
return default;
}, 2, "run", false)).V);
return default;
}, 2, "hold", false)).Put("drag", Fn((V _self934, int _argc935, V id_941, V x_942, V y_943, V _a940, V[] _rest936) => {
MC[] _mc949 = _mc;
IC[] _ic950 = _ic;
V c_944 = default;
V now_945 = default;
double dt_946 = 0;
double vx_947 = 0;
double vy_948 = 0;
if (_self934.IsNullish) _self934 = GlobalV;
c_944 = InvokeC(C_70, "get", ref _mc949[125], id_941);
if (!(Truthy(c_944))) {
return default;
}
now_945 = InvokeC(GV("performance", ref _ic950[472]), "now", ref _mc949[126]);
dt_946 = Max(8D, (ToNum(now_945) - ToNum((GetC(c_944, "dragAt", ref _ic950[473]) is var _t951 && Truthy(_t951) ? _t951 : ((V)((ToNum(now_945) - 16D)))))));
vx_947 = (((ToNum(x_942) - ToNum(GetC(c_944, "x", ref _ic950[474]))) / dt_946) * 1000D);
vy_948 = (((ToNum(y_943) - ToNum(GetC(c_944, "y", ref _ic950[475]))) / dt_946) * 1000D);
SetC(c_944, "vx", Call(lerp_54, V.Undef, GetC(c_944, "vx", ref _ic950[477]), ((V)(H343(vx_947, (-2500D), 2500D))), ((V)(0.35))), ref _ic950[478]);
SetC(c_944, "vy", Call(lerp_54, V.Undef, GetC(c_944, "vy", ref _ic950[480]), ((V)(H343(vy_948, (-2500D), 2500D))), ((V)(0.35))), ref _ic950[481]);
SetC(c_944, "dragAt", now_945, ref _ic950[482]);
SetC(c_944, "x", x_942, ref _ic950[483]);
SetC(c_944, "y", y_943, ref _ic950[484]);
SetC(c_944, "s", ((V)(1D)), ref _ic950[485]);
Call(kick_97, V.Undef);
return default;
}, 3, "drag", false)).Put("go", Fn((V _self952, int _argc953, V id_959, V to_960, V o_961, V _a958, V[] _rest954) => {
MC[] _mc963 = _mc;
IC[] _ic964 = _ic;
V c_962 = default;
if (_self952.IsNullish) _self952 = GlobalV;
c_962 = InvokeC(C_70, "get", ref _mc963[127], id_959);
if (!(Truthy(c_962))) {
return default;
}
Call(stop_79, V.Undef, c_962, TRAVEL_80);
Call(letGo_86, V.Undef, c_962);
SetC(c_962, "sway", V.Null, ref _ic964[486]);
Call(travel_82, V.Undef, c_962, to_960, (o_961 is var _t965 && Truthy(_t965) ? _t965 : NewObj(0).V));
return default;
}, 3, "go", false)).Put("correct", Fn((V _self966, int _argc967, V id_973, V to_974, V _a971, V _a972, V[] _rest968) => {
MC[] _mc977 = _mc;
IC[] _ic978 = _ic;
V c_975 = default;
double dist_976 = 0;
if (_self966.IsNullish) _self966 = GlobalV;
c_975 = InvokeC(C_70, "get", ref _mc977[128], id_973);
if (!(Truthy(c_975))) {
return default;
}
Call(stop_79, V.Undef, c_975, TRAVEL_80);
Call(letGo_86, V.Undef, c_975);
SetC(c_975, "sway", V.Null, ref _ic978[487]);
dist_976 = Hypot((ToNum(GetC(to_974, "x", ref _ic978[488])) - ToNum(GetC(c_975, "x", ref _ic978[489]))), (ToNum(GetC(to_974, "y", ref _ic978[490])) - ToNum(GetC(c_975, "y", ref _ic978[491]))));
Call(travel_82, V.Undef, c_975, to_974, Lit(ref _sh[47], _ln[47], ((V)("correct")), ((V)(H343((170D + (dist_976 * 0.5)), 200D, 440D))), ((V)(Min((ToNum(GetC(c_975, "P", ref _ic978[492])) * 0.6), (dist_976 * 0.3)))), (true ? V.True : V.False), (false ? V.True : V.False)), Fn((V _arrowThis985, int _argc979, V _a981, V _a982, V _a983, V _a984, V[] _rest980) => {
IC[] _ic989 = _ic;
V sq_986 = default;
V lift_987 = default;
V arms_988 = default;
Call(play_87, V.Undef, c_975, ((V)("sortJoy")));
sq_986 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.34)), ((V)("o"))), Arr(((V)(150D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(200D)), ((V)((-0.3))), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(520D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(620D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(720D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))));
lift_987 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(170D)), ((V)(0D))), Arr(((V)(360D)), ((V)((ToNum(GetC(c_975, "P", ref _ic989[493])) * 0.34))), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("i"))), Arr(((V)(800D)), ((V)(0D))));
arms_988 = Arr(Arr(((V)(0D)), ((V)((-12D)))), Arr(((V)(150D)), ((V)((-14D)))), Arr(((V)(220D)), ((V)(50D)), ((V)("o"))), Arr(((V)(480D)), ((V)(44D))), Arr(((V)(560D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))));
Call(start_78, V.Undef, c_975, NewObj(3).Put("kind", ((V)("correct"))).Put("dur", ((V)(800D))).Put("run", Fn((V _self990, int _argc991, V c_997, V t_998, V _a995, V _a996, V[] _rest992) => {
V L_999 = default;
if (_self990.IsNullish) _self990 = GlobalV;
L_999 = Call(kv_60, V.Undef, lift_987, t_998);
return Lit(ref _sh[49], _ln[49], Lit(ref _sh[48], _ln[48], Call(kv_60, V.Undef, sq_986, t_998), Call(toU_77, V.Undef, c_997, L_999), Call(kv_60, V.Undef, arms_988, t_998), Call(kv_60, V.Undef, arms_988, t_998), Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(160D)), ((V)(0.7))), Arr(((V)(220D)), ((V)(0D)), ((V)("o")))), t_998), Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(6D)), ((V)("io"))), Arr(((V)(420D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), t_998)));
return default;
}, 2, "run", false)).V);
Call(glow_84, V.Undef, c_975, ((V)(1600D)));
Call(later_85, V.Undef, ((V)(240D)), Fn((V _arrowThis1006, int _argc1000, V _a1002, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
return Call(burst_83, V.Undef, c_975, ((V)("sortSpark")), ((V)("head")), ((V)(7D)));
}, 0, "", true));
Call(later_85, V.Undef, ((V)(520D)), Fn((V _arrowThis1013, int _argc1007, V _a1009, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
return Call(burst_83, V.Undef, c_975, ((V)("sortSpark")), ((V)("feet")), ((V)(5D)));
}, 0, "", true));
Call(later_85, V.Undef, ((V)(300D)), Fn((V _arrowThis1020, int _argc1014, V _a1016, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
return Call(burst_83, V.Undef, c_975, ((V)("sortHeart")), ((V)("head")), ((V)(1D)));
}, 0, "", true));
return default;
}, 0, "", true));
return default;
}, 2, "correct", false)).Put("wrong", Fn((V _self1021, int _argc1022, V id_1028, V at_1029, V back_1030, V _a1027, V[] _rest1023) => {
MC[] _mc1033 = _mc;
IC[] _ic1034 = _ic;
V c_1031 = default;
V shake_1032 = default;
if (_self1021.IsNullish) _self1021 = GlobalV;
c_1031 = InvokeC(C_70, "get", ref _mc1033[129], id_1028);
if (!(Truthy(c_1031))) {
return default;
}
Call(stop_79, V.Undef, c_1031, TRAVEL_80);
Call(letGo_86, V.Undef, c_1031);
SetC(c_1031, "sway", V.Null, ref _ic1034[494]);
shake_1032 = Fn((V _arrowThis1041, int _argc1035, V _a1037, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
V no_1042 = default;
Call(play_87, V.Undef, c_1031, ((V)("sortNope")));
Call(burst_83, V.Undef, c_1031, ((V)("sortSweat")), ((V)("temple")));
Call(later_85, V.Undef, ((V)(380D)), Fn((V _arrowThis1049, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
return Call(burst_83, V.Undef, c_1031, ((V)("sortSweat")), ((V)("temple")));
}, 0, "", true));
no_1042 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0.95)), ((V)("io"))), Arr(((V)(170D)), ((V)((-0.95))), ((V)("io"))), Arr(((V)(270D)), ((V)(0.85)), ((V)("io"))), Arr(((V)(370D)), ((V)((-0.65))), ((V)("io"))), Arr(((V)(460D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))));
Call(start_78, V.Undef, c_1031, NewObj(4).Put("kind", ((V)("wrong"))).Put("dur", ((V)(560D))).Put("run", Fn((V _self1050, int _argc1051, V c_1057, V t_1058, V _a1055, V _a1056, V[] _rest1052) => {
V n_1059 = default;
if (_self1050.IsNullish) _self1050 = GlobalV;
n_1059 = Call(kv_60, V.Undef, no_1042, t_1058);
return Lit(ref _sh[50], _ln[50], NewObj(5).Put("turn", n_1059).Put("lx", n_1059).Put("htilt", ((V)((ToNum(n_1059) * 5D)))).Put("sq", Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.2))), Arr(((V)(80D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(560D)), ((V)(0.04)))), t_1058)).Spread(Call(AR_61, V.Undef, Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)((-6D)))), Arr(((V)(120D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(560D)), ((V)((-12D))))), t_1058))).V);
return default;
}, 2, "run", false)).Put("done", Fn((V _self1060, int _argc1061, V _a1063, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
IC[] _ic1067 = _ic;
if (_self1060.IsNullish) _self1060 = GlobalV;
Call(travel_82, V.Undef, c_1031, back_1030, Lit(ref _sh[51], _ln[51], ((V)("wrong")), ((V)(460D)), ((V)((ToNum(GetC(c_1031, "P", ref _ic1067[495])) * 0.75))), ((V)(0.34))), Fn((V _arrowThis1074, int _argc1068, V _a1070, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
Call(burst_83, V.Undef, c_1031, ((V)("sortSweat")), ((V)("temple")));
Call(glow_84, V.Undef, c_1031, ((V)(1000D)));
return default;
}, 0, "", true));
return default;
}, 0, "done", false)).V);
return default;
}, 0, "", true);
Call(glow_84, V.Undef, c_1031, ((V)(2400D)));
if ((Hypot((ToNum(GetC(at_1029, "x", ref _ic1034[496])) - ToNum(GetC(c_1031, "x", ref _ic1034[497]))), (ToNum(GetC(at_1029, "y", ref _ic1034[498])) - ToNum(GetC(c_1031, "y", ref _ic1034[499])))) > 3D)) {
Call(travel_82, V.Undef, c_1031, at_1029, Lit(ref _sh[52], _ln[52], ((V)("wrong")), ((V)(200D)), ((V)(10D)), (false ? V.True : V.False)), shake_1032);
} else {
Call(shake_1032, V.Undef);
}
return default;
}, 3, "wrong", false)).Put("caught", Fn((V _self1075, int _argc1076, V id_1082, V dir_1083, V delay_1084, V _a1081, V[] _rest1077) => {
MC[] _mc1092 = _mc;
IC[] _ic1093 = _ic;
V c_1085 = default;
double J_1086 = 0;
double D_1087 = 0;
V from_1088 = default;
V W_1089 = default;
double off_1090 = 0;
V up_1091 = default;
if (_self1075.IsNullish) _self1075 = GlobalV;
c_1085 = InvokeC(C_70, "get", ref _mc1092[130], id_1082);
if (!(Truthy(c_1085))) {
return default;
}
Call(stop_79, V.Undef, c_1085, TRAVEL_80);
Call(letGo_86, V.Undef, c_1085);
SetC(c_1085, "sway", V.Null, ref _ic1093[500]);
Call(later_85, V.Undef, (delay_1084 is var _t1094 && Truthy(_t1094) ? _t1094 : ((V)(0D))), Fn((V _arrowThis1101, int _argc1095, V _a1097, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
Call(play_87, V.Undef, c_1085, ((V)("sortCaught")));
Call(burst_83, V.Undef, c_1085, ((V)("sortSweat")), ((V)("temple")));
Call(later_85, V.Undef, ((V)(160D)), Fn((V _arrowThis1108, int _argc1102, V _a1104, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
return Call(burst_83, V.Undef, c_1085, ((V)("sortSweat")), ((V)("temple")));
}, 0, "", true));
return default;
}, 0, "", true));
J_1086 = 420D;
D_1087 = 1150D;
from_1088 = Lit(ref _sh[53], _ln[53], GetC(c_1085, "x", ref _ic1093[501]), GetC(c_1085, "y", ref _ic1093[502]));
W_1089 = GetC(window_43, "innerWidth", ref _ic1093[503]);
off_1090 = (LtN(dir_1083, 0D) ? (((-ToNum(GetC(c_1085, "P", ref _ic1093[504]))) * 1.6) - ToNum(GetC(from_1088, "x", ref _ic1093[505]))) : ((ToNum(W_1089) - ToNum(GetC(from_1088, "x", ref _ic1093[506]))) + (ToNum(GetC(c_1085, "P", ref _ic1093[507])) * 0.6)));
up_1091 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0D))), Arr(((V)((J_1086 * 0.55))), ((V)((ToNum(GetC(c_1085, "P", ref _ic1093[508])) * 0.5))), ((V)("o"))), Arr(((V)(J_1086)), ((V)((ToNum(GetC(c_1085, "P", ref _ic1093[509])) * 0.38))), ((V)("io"))), Arr(((V)(D_1087)), ((V)((ToNum(GetC(c_1085, "P", ref _ic1093[510])) * 0.38)))));
Call(start_78, V.Undef, c_1085, NewObj(5).Put("kind", ((V)("caught"))).Put("delay", delay_1084).Put("dur", ((V)(D_1087))).Put("run", Fn((V _self1109, int _argc1110, V c_1116, V t_1117, V _a1114, V _a1115, V[] _rest1111) => {
IC[] _ic1121 = _ic;
V lift_1118 = default;
double away_1119 = 0;
if (_self1109.IsNullish) _self1109 = GlobalV;
lift_1118 = Call(kv_60, V.Undef, up_1091, t_1117);
away_1119 = (LtN(t_1117, (J_1086 * 0.75)) ? 0D : H1120(((ToNum(t_1117) - (J_1086 * 0.75)) / (D_1087 - (J_1086 * 0.75)))));
SetC(c_1116, "x", Add(GetC(from_1088, "x", ref _ic1121[511]), ((V)((off_1090 * away_1119)))), ref _ic1121[512]);
SetC(c_1116, "y", ((V)((ToNum(GetC(from_1088, "y", ref _ic1121[513])) - ((ToNum(GetC(c_1116, "P", ref _ic1121[514])) * 0.9) * FdLibm.Sin(((away_1119 * System.Math.PI) * 0.6)))))), ref _ic1121[515]);
return Lit(ref _sh[54], _ln[54], ((V)(70D)), ((V)(H1122(1D, 0.45, away_1119))), ((V)(((away_1119 < 0.7) ? 1D : (1D - ((away_1119 - 0.7) / 0.3))))), NewObj(6).Put("lift", Call(toU_77, V.Undef, c_1116, lift_1118)).Put("sq", Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(140D)), ((V)((-0.34))), ((V)("o"))), Arr(((V)(J_1086)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(D_1087)), ((V)((-0.1))))), t_1117)).Spread(Call(AR_61, V.Undef, Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(52D)), ((V)("o"))), Arr(((V)(J_1086)), ((V)(46D))), Arr(((V)(D_1087)), ((V)(40D)))), t_1117))).Put("wide", ((V)(1D))).Put("spin", Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((J_1086 * 0.8))), ((V)(0D))), Arr(((V)(D_1087)), ((V)((ToNum(dir_1083) * 900D))), ((V)("i")))), t_1117)).Put("tilt", Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((J_1086 * 0.8))), ((V)(0D))), Arr(((V)(D_1087)), ((V)((ToNum(dir_1083) * 40D))), ((V)("i")))), t_1117)).V);
return default;
}, 2, "run", false)).Put("done", Fn((V _self1123, int _argc1124, V _a1126, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
IC[] _ic1130 = _ic;
if (_self1123.IsNullish) _self1123 = GlobalV;
SetC(c_1085, "o", ((V)(0D)), ref _ic1130[516]);
return default;
}, 0, "done", false)).V);
return default;
}, 3, "caught", false)).Put("huh", Fn((V _self1131, int _argc1132, V id_1138, V _a1135, V _a1136, V _a1137, V[] _rest1133) => {
MC[] _mc1140 = _mc;
IC[] _ic1141 = _ic;
V c_1139 = default;
if (_self1131.IsNullish) _self1131 = GlobalV;
c_1139 = InvokeC(C_70, "get", ref _mc1140[131], id_1138);
if (Truthy((((!(Truthy(c_1139)) ? V.True : V.False) is var _t1142 && Truthy(_t1142) ? _t1142 : GetC(c_1139, "held", ref _ic1141[517])) is var _t1143 && Truthy(_t1143) ? _t1143 : GetLen(GetC(c_1139, "moves", ref _ic1141[518]))))) {
return default;
}
Call(play_87, V.Undef, c_1139, ((V)("sortHuh")));
Call(start_78, V.Undef, c_1139, NewObj(3).Put("kind", ((V)("huh"))).Put("dur", ((V)(1700D))).Put("run", Fn((V _self1144, int _argc1145, V _a1147, V _a1148, V _a1149, V _a1150, V[] _rest1146) => {
if (_self1144.IsNullish) _self1144 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
return default;
}, 1, "huh", false)).Put("win", Fn((V _self1151, int _argc1152, V list_1158, V doors_1159, V _a1156, V _a1157, V[] _rest1153) => {
MC[] _mc1162 = _mc;
IC[] _ic1161 = _ic;
V now_1160 = default;
if (_self1151.IsNullish) _self1151 = GlobalV;
now_1160 = InvokeC(GV("performance", ref _ic1161[519]), "now", ref _mc1162[132]);
{
foreach (V _k1163 in new JsIter(list_1158)) {
V it0_1164 = default;
it0_1164 = _k1163;
V c_1165 = default;
V rem_1166 = default;
V it_1167 = default;
double D_1168 = 0;
double h_1169 = 0;
V sq_1170 = default;
V lift_1171 = default;
V wave_1172 = default;
c_1165 = InvokeC(C_70, "get", ref _mc1162[133], GetC(it0_1164, "id", ref _ic1161[520]));
if (!(Truthy(c_1165))) {
continue;
}
Call(letGo_86, V.Undef, c_1165);
SetC(c_1165, "sway", V.Null, ref _ic1161[521]);
rem_1166 = InvokeC(InvokeC(GetC(c_1165, "moves", ref _ic1161[527]), "filter", ref _mc1162[134], Fn((V _arrowThis1190, int _argc1183, V m_1189, V _a1186, V _a1187, V _a1188, V[] _rest1184) => {
IC[] _ic1191 = _ic;
return (((!(Truthy(GetC(m_1189, "dead", ref _ic1191[524]))) && LtN(GetC(m_1189, "dur", ref _ic1191[525]), 100000000D)) && !SEqS(GetC(m_1189, "kind", ref _ic1191[526]), "glow")) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc1162[135], Fn((V _arrowThis1181, int _argc1173, V a_1179, V m_1180, V _a1177, V _a1178, V[] _rest1174) => {
IC[] _ic1182 = _ic;
return ((V)(Max(ToNum(a_1179), (ToNum(Add(GetC(m_1180, "t0", ref _ic1182[522]), GetC(m_1180, "dur", ref _ic1182[523]))) - ToNum(now_1160)))));
}, 2, "", true), ((V)(0D)));
it_1167 = Lit(ref _sh[55], _ln[55], GetC(it0_1164, "id", ref _ic1161[528]), ((V)(Max(ToNum(GetC(it0_1164, "delay", ref _ic1161[529])), ToNum(rem_1166)))));
Call(later_85, V.Undef, GetC(it_1167, "delay", ref _ic1161[530]), Fn((V _arrowThis1198, int _argc1192, V _a1194, V _a1195, V _a1196, V _a1197, V[] _rest1193) => {
return Call(play_87, V.Undef, c_1165, ((V)("sortJoy")));
}, 0, "", true));
D_1168 = 760D;
h_1169 = (ToNum(GetC(c_1165, "P", ref _ic1161[531])) * 0.42);
sq_1170 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(150D)), ((V)((-0.32))), ((V)("o"))), Arr(((V)(330D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(420D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(600D)), ((V)(0.18)), ((V)("o"))), Arr(((V)(680D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(D_1168)), ((V)(0D)), ((V)("io"))));
lift_1171 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0D))), Arr(((V)(250D)), ((V)(h_1169)), ((V)("o"))), Arr(((V)(420D)), ((V)(0D)), ((V)("i"))), Arr(((V)(480D)), ((V)(0D))), Arr(((V)(540D)), ((V)((h_1169 * 0.3))), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("i"))), Arr(((V)(D_1168)), ((V)(0D))));
wave_1172 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(54D)), ((V)("o"))), Arr(((V)(200D)), ((V)(40D)), ((V)("io"))), Arr(((V)(300D)), ((V)(56D)), ((V)("io"))), Arr(((V)(420D)), ((V)(30D)), ((V)("io"))), Arr(((V)(D_1168)), ((V)(0D)), ((V)("io"))));
Call(start_78, V.Undef, c_1165, NewObj(5).Put("kind", ((V)("win"))).Put("delay", GetC(it_1167, "delay", ref _ic1161[532])).Put("dur", ((V)(D_1168))).Put("prio", ((V)(1D))).Put("run", Fn((V _self1199, int _argc1200, V c_1206, V t_1207, V _a1204, V _a1205, V[] _rest1201) => {
V wv_1208 = default;
if (_self1199.IsNullish) _self1199 = GlobalV;
wv_1208 = Call(kv_60, V.Undef, wave_1172, t_1207);
return Lit(ref _sh[58], _ln[58], Lit(ref _sh[56], _ln[56], Call(kv_60, V.Undef, sq_1170, t_1207), Call(kv_60, V.Undef, lift_1171, t_1207), Call(kv_60, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-5D))), ((V)("io"))), Arr(((V)(330D)), ((V)(5D)), ((V)("io"))), Arr(((V)(480D)), ((V)(0D)), ((V)("io")))), t_1207)), Lit(ref _sh[57], _ln[57], wv_1208, ((V)((ToNum(wv_1208) * 0.85)))));
return default;
}, 2, "run", false)).V);
}
}
if (Truthy(doors_1159)) {
shut_88 = Lit(ref _sh[59], _ln[59], Add(InvokeC(GV("performance", ref _ic1161[533]), "now", ref _mc1162[136]), (GetC(doors_1159, "delay", ref _ic1161[534]) is var _t1209 && Truthy(_t1209) ? _t1209 : ((V)(0D)))), GetC(doors_1159, "ms", ref _ic1161[535]), GetC(doors_1159, "deg", ref _ic1161[536]), GetC(doors_1159, "persp", ref _ic1161[537]), GetC(doors_1159, "list", ref _ic1161[538]), (GetC(doors_1159, "lead", ref _ic1161[539]) is var _t1210 && Truthy(_t1210) ? _t1210 : ((V)(3D))));
Call(kick_97, V.Undef);
}
return default;
}, 2, "win", false)).Put("unshut", Fn((V _self1211, int _argc1212, V _a1214, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
IC[] _ic1218 = _ic;
if (_self1211.IsNullish) _self1211 = GlobalV;
shut_88 = V.Null;
SetC(GetC(board_52, "style", ref _ic1218[540]), "clipPath", ((V)("")), ref _ic1218[541]);
return default;
}, 0, "unshut", false)).Put("lose", Fn((V _self1219, int _argc1220, V list_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1231 = _mc;
IC[] _ic1230 = _ic;
if (_self1219.IsNullish) _self1219 = GlobalV;
{
foreach (V _k1227 in new JsIter(list_1226)) {
V it_1228 = default;
it_1228 = _k1227;
V c_1229 = default;
c_1229 = InvokeC(C_70, "get", ref _mc1231[137], GetC(it_1228, "id", ref _ic1230[542]));
if (!(Truthy(c_1229))) {
continue;
}
Call(letGo_86, V.Undef, c_1229);
Call(later_85, V.Undef, GetC(it_1228, "delay", ref _ic1230[543]), Fn((V _arrowThis1238, int _argc1232, V _a1234, V _a1235, V _a1236, V _a1237, V[] _rest1233) => {
MC[] _mc1247 = _mc;
IC[] _ic1246 = _ic;
Call(stop_79, V.Undef, c_1229, Arr(((V)("huh"))));
Call(play_87, V.Undef, c_1229, ((V)("sortDroop")));
Call(start_78, V.Undef, c_1229, NewObj(4).Put("kind", ((V)("sad"))).Put("dur", ((V)(1100D))).Put("prio", ((V)(1D))).Put("run", Fn((V _self1239, int _argc1240, V _a1242, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
if (_self1239.IsNullish) _self1239 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
SetC(c_1229, "sway", Lit(ref _sh[60], _ln[60], Add(InvokeC(GV("performance", ref _ic1246[544]), "now", ref _mc1247[138]), ((V)(700D))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic1246[545]), "random", ref _mc1247[139])) * System.Math.PI) * 2D)))), ref _ic1246[546]);
Call(later_85, V.Undef, ((V)(800D)), Fn((V _arrowThis1254, int _argc1248, V _a1250, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
Call(burst_83, V.Undef, c_1229, ((V)("sortTear")), ((V)("eyeL")));
Call(glow_84, V.Undef, c_1229, ((V)(1200D)));
return default;
}, 0, "", true));
return default;
}, 0, "", true));
}
}
return default;
}, 1, "lose", false)).Put("pause", Fn((V _self1255, int _argc1256, V on_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
if (_self1255.IsNullish) _self1255 = GlobalV;
userPaused_93 = (!(!(Truthy(on_1262))) ? V.True : V.False);
Call(sync_95, V.Undef);
return default;
}, 1, "pause", false)).V;
running_92 = (false ? V.True : V.False);
userPaused_93 = (false ? V.True : V.False);
sleeping_94 = (false ? V.True : V.False);
sync_95 = Fn((V _arrowThis1269, int _argc1263, V _a1265, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
MC[] _mc1271 = _mc;
return InvokeC(window_43, "__rigPause", ref _mc1271[140], (userPaused_93 is var _t1270 && Truthy(_t1270) ? _t1270 : sleeping_94));
}, 0, "", true);
SetC(window_43, "sortStage", api_91, ref _ic650[547]);
SetC(api_91, "_C", C_70, ref _ic650[548]);
SetC(api_91, "_state", Fn((V _arrowThis1278, int _argc1272, V _a1274, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
MC[] _mc1298 = _mc;
return Lit(ref _sh[61], _ln[61], sleeping_94, userPaused_93, InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(C_70, "values", ref _mc1298[141])).V, "filter", ref _mc1298[142], Fn((V _arrowThis1295, int _argc1288, V c_1294, V _a1291, V _a1292, V _a1293, V[] _rest1289) => {
IC[] _ic1296 = _ic;
return (GetC(c_1294, "I", ref _ic1296[550]) is var _t1297 && !Truthy(_t1297) ? _t1297 : GetC(GetC(c_1294, "I", ref _ic1296[551]), "ready", ref _ic1296[552]));
}, 1, "", true)), "map", ref _mc1298[143], Fn((V _arrowThis1286, int _argc1279, V c_1285, V _a1282, V _a1283, V _a1284, V[] _rest1280) => {
IC[] _ic1287 = _ic;
return GetC(c_1285, "id", ref _ic1287[549]);
}, 1, "", true)));
}, 0, "", true), ref _ic650[553]);
boot_98 = Fn((V _arrowThis1305, int _argc1299, V _a1301, V _a1302, V _a1303, V _a1304, V[] _rest1300) => {
IC[] _ic1307 = _ic;
V R_1306 = default;
R_1306 = GetC(window_43, "RiveRig", ref _ic1307[554]);
if (Truthy((((((R_1306 is var _t1308 && !Truthy(_t1308) ? _t1308 : GetC(R_1306, "REST", ref _ic1307[555])) is var _t1309 && !Truthy(_t1309) ? _t1309 : GetC(R_1306, "DEFS", ref _ic1307[556])) is var _t1310 && !Truthy(_t1310) ? _t1310 : GetC(GetC(R_1306, "DEFS", ref _ic1307[557]), "prickle", ref _ic1307[558])) is var _t1311 && !Truthy(_t1311) ? _t1311 : GetC(R_1306, "movesV", ref _ic1307[559])) is var _t1312 && !Truthy(_t1312) ? _t1312 : GetC(window_43, "RiveGeneric", ref _ic1307[560])))) {
kv_60 = GetC(R_1306, "kv", ref _ic1307[561]);
Call(addStates_69, V.Undef);
Call(post_51, V.Undef, Lit(ref _sh[62], _ln[62], ((V)("ready"))));
} else {
Call(GV("setTimeout", ref _ic1307[562]), V.Undef, boot_98, ((V)(25D)));
}
return default;
}, 0, "", true);
Call(boot_98, V.Undef);
SetC(window_43, "onerror", Fn((V _arrowThis1320, int _argc1313, V m_1319, V _a1316, V _a1317, V _a1318, V[] _rest1314) => {
return Call(post_51, V.Undef, Lit(ref _sh[63], _ln[63], ((V)("error")), ((V)(ToStrS(m_1319)))));
}, 1, "", true), ref _ic650[563]);
return default;
}, 0, "", false), V.Undef);
return default;
}, 1, "", false), V.Undef, W_13);
InvokeC(b_11, "removeAttribute", ref _mc15[144], ((V)("id")));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
