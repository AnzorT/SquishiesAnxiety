// sort-stage.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_sort_stage_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
        // sm (sort-stage.js:32), called directly
        static double H160(double t_140) { return ((t_140 * t_140) * (3D - (2D * t_140))); }
        // clamp (sort-stage.js:12), called directly
        static double H318(double v_321, double a_319, double b_320) { return Max(a_319, Min(b_320, v_321)); }
        // parab (sort-stage.js:18), called directly
        static double H439(double u_440) { return (((u_440 <= 0D) || (u_440 >= 1D)) ? 0D : ((4D * u_440) * (1D - u_440))); }
        // outQ (sort-stage.js:14), called directly
        static double H441(double u_442) { return (1D - ((1D - u_442) * (1D - u_442))); }
        // SM (sort-stage.js:13), called directly
        static double H1033(double x_622) { x_622 = H318(x_622, 0D, 1D); return ((x_622 * x_622) * (3D - (2D * x_622))); }
        // lerp (sort-stage.js:12), called directly
        static double H1034(double a_612, double b_613, double t_614) { return (a_612 + ((b_613 - a_612) * t_614)); }
        static readonly IC[] _ic = new IC[564];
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
Set((GetC(G_8, "__stages", ref _ic[12]) is var _t31 && Truthy(_t31) ? _t31 : Set(G_8, "__stages", NewObj(0).V)), "sort", NewObj(2).Put("win", W_13).Put("board", b_11).V);
Call(Fn((V _self32, int _argc33, V window_39, V _a36, V _a37, V _a38, V[] _rest34) => {
if (_self32.IsNullish) _self32 = GlobalV;
Call(Fn((V _self40, int _argc41, V _a43, V _a44, V _a45, V _a46, V[] _rest42) => {
V post_47 = default;
V board_48 = default;
V clamp_49 = default;
V lerp_50 = default;
V SM_51 = default;
V outQ_52 = default;
V outBack_53 = default;
V bounce_54 = default;
V parab_55 = default;
V kv_56 = default;
V AR_57 = default;
V ER_58 = default;
double BUDGET_59 = 0;
double LIFT_CAP_60 = 0;
V FAB_61 = default;
V fabric_62 = default;
V isGrain_63 = default;
V bakeGrain_64 = default;
V addStates_65 = default;
V C_66 = default;
V castTag_67 = default;
V mount_68 = default;
V unmount_69 = default;
V measure_70 = default;
V ready_71 = default;
V draw_72 = default;
V toU_73 = default;
V start_74 = default;
V stop_75 = default;
V TRAVEL_76 = default;
V land_77 = default;
V travel_78 = default;
V burst_79 = default;
V glow_80 = default;
V later_81 = default;
V letGo_82 = default;
V play_83 = default;
V shut_84 = default;
V edgeOf_85 = default;
V doorClip_86 = default;
V api_87 = default;
V running_88 = default;
V userPaused_89 = default;
V sleeping_90 = default;
V sync_91 = default;
V frame_92 = default;
V kick_93 = default;
V boot_94 = default;
if (_self40.IsNullish) _self40 = GlobalV;
fabric_62 = Fn((V _self95, int _argc96, V _a98, V _a99, V _a100, V _a101, V[] _rest97) => {
if (_self95.IsNullish) _self95 = GlobalV;
if (!SEq(FAB_61, V.Null)) {
return FAB_61;
}
FAB_61 = ((V)(""));
try {
double S_102 = 0;
V cv_103 = default;
V x_104 = default;
V im_105 = default;
double sd_106 = 0;
V rnd_107 = default;
V oct_108 = default;
V o1_109 = default;
V o2_110 = default;
double B_111 = 0;
V cb_112 = default;
V xb_113 = default;
S_102 = 128D;
cv_103 = InvokeC(G("document"), "createElement", ref _ic[13], ((V)("canvas")));
Set(cv_103, "width", Set(cv_103, "height", ((V)(S_102))));
x_104 = InvokeC(cv_103, "getContext", ref _ic[14], ((V)("2d")));
im_105 = InvokeC(x_104, "createImageData", ref _ic[15], ((V)(S_102)), ((V)(S_102)));
sd_106 = 7D;
rnd_107 = Fn((V _arrowThis120, int _argc114, V _a116, V _a117, V _a118, V _a119, V[] _rest115) => {
return ((V)(((sd_106 = ((sd_106 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_108 = Fn((V _arrowThis128, int _argc121, V n_127, V _a124, V _a125, V _a126, V[] _rest122) => {
V g_129 = default;
double c_130 = 0;
V sm_131 = default;
g_129 = Arr();
{
double i_132 = 0;
i_132 = 0D;
while (true) {
if (!((i_132 < (ToNum(n_127) * ToNum(n_127))))) break;
InvokeC(g_129, "push", ref _ic[16], Call(rnd_107, V.Undef));
i_132++;
}
}
c_130 = (S_102 / ToNum(n_127));
sm_131 = Fn((V _arrowThis141, int _argc134, V t_140, V _a137, V _a138, V _a139, V[] _rest135) => {
return ((V)(((ToNum(t_140) * ToNum(t_140)) * (3D - (2D * ToNum(t_140))))));
}, 1, "", true);
return Fn((V _arrowThis150, int _argc142, V px_148, V py_149, V _a146, V _a147, V[] _rest143) => {
double gx_151 = 0;
double gy_152 = 0;
double x0_153 = 0;
double y0_154 = 0;
double fx_155 = 0;
double fy_156 = 0;
V a_157 = default;
V t_158 = default;
V b_159 = default;
gx_151 = (ToNum(px_148) / c_130);
gy_152 = (ToNum(py_149) / c_130);
x0_153 = System.Math.Floor(gx_151);
y0_154 = System.Math.Floor(gy_152);
fx_155 = H160((gx_151 - x0_153));
fy_156 = H160((gy_152 - y0_154));
a_157 = Fn((V _arrowThis169, int _argc161, V i_167, V j_168, V _a165, V _a166, V[] _rest162) => {
return GetIdx(g_129, (((ToNum(Add(((V)((ToNum(j_168) % ToNum(n_127)))), n_127)) % ToNum(n_127)) * ToNum(n_127)) + (ToNum(Add(((V)((ToNum(i_167) % ToNum(n_127)))), n_127)) % ToNum(n_127))));
}, 2, "", true);
t_158 = Add(Call(a_157, V.Undef, ((V)(x0_153)), ((V)(y0_154))), ((V)(((ToNum(Call(a_157, V.Undef, ((V)((x0_153 + 1D))), ((V)(y0_154)))) - ToNum(Call(a_157, V.Undef, ((V)(x0_153)), ((V)(y0_154))))) * fx_155))));
b_159 = Add(Call(a_157, V.Undef, ((V)(x0_153)), ((V)((y0_154 + 1D)))), ((V)(((ToNum(Call(a_157, V.Undef, ((V)((x0_153 + 1D))), ((V)((y0_154 + 1D))))) - ToNum(Call(a_157, V.Undef, ((V)(x0_153)), ((V)((y0_154 + 1D)))))) * fx_155))));
return Add(t_158, ((V)(((ToNum(b_159) - ToNum(t_158)) * fy_156))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_109 = Call(oct_108, V.Undef, ((V)(32D)));
o2_110 = Call(oct_108, V.Undef, ((V)(64D)));
{
double y_170 = 0;
y_170 = 0D;
while (true) {
if (!((y_170 < S_102))) break;
{
double X_172 = 0;
X_172 = 0D;
while (true) {
if (!((X_172 < S_102))) break;
double v_174 = 0;
double k_175 = 0;
v_174 = (ToNum(Add(Call(o1_109, V.Undef, ((V)(X_172)), ((V)(y_170))), Call(o2_110, V.Undef, ((V)(X_172)), ((V)(y_170))))) / 2D);
k_175 = (((y_170 * S_102) + X_172) * 4D);
SetIdx(GetC(im_105, "data", ref _ic[17]), (k_175 + 3D), ((V)(Round(((0.2 * 255D) * v_174)))));
X_172++;
}
}
y_170++;
}
}
InvokeC(x_104, "putImageData", ref _ic[18], im_105, ((V)(0D)), ((V)(0D)));
B_111 = 1024D;
cb_112 = InvokeC(G("document"), "createElement", ref _ic[19], ((V)("canvas")));
Set(cb_112, "width", Set(cb_112, "height", ((V)(B_111))));
xb_113 = InvokeC(cb_112, "getContext", ref _ic[20], ((V)("2d")));
Set(xb_113, "fillStyle", InvokeC(xb_113, "createPattern", ref _ic[21], cv_103, ((V)("repeat"))));
InvokeC(xb_113, "fillRect", ref _ic[22], ((V)(0D)), ((V)(0D)), ((V)(B_111)), ((V)(B_111)));
FAB_61 = InvokeC(cb_112, "toDataURL", ref _ic[23], ((V)("image/png")));
} catch (System.Exception _ex176) {
V e_177 = default;
e_177 = Caught(_ex176);
FAB_61 = ((V)(""));
}
return FAB_61;
return default;
}, 0, "fabric", false);
bakeGrain_64 = Fn((V _self178, int _argc179, V svg_185, V _a182, V _a183, V _a184, V[] _rest180) => {
V els_186 = default;
V id_187 = default;
V f_188 = default;
V t_189 = default;
V im_190 = default;
V cm_191 = default;
V top_192 = default;
if (_self178.IsNullish) _self178 = GlobalV;
if ((!(Truthy(svg_185)) || !(Truthy(Call(fabric_62, V.Undef))))) {
return default;
}
els_186 = InvokeC(new ArrBuilder().Spread(InvokeC(svg_185, "querySelectorAll", ref _ic[27], ((V)("[filter]")))).V, "filter", ref _ic[28], Fn((V _arrowThis200, int _argc193, V e_199, V _a196, V _a197, V _a198, V[] _rest194) => {
V id_201 = default;
id_201 = GetIdx((InvokeC(InvokeC(e_199, "getAttribute", ref _ic[24], ((V)("filter"))), "match", ref _ic[25], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")) is var _t202 && Truthy(_t202) ? _t202 : Arr()), 1D);
return (id_201 is var _t203 && !Truthy(_t203) ? _t203 : Call(isGrain_63, V.Undef, InvokeC(svg_185, "getElementById", ref _ic[26], id_201)));
return default;
}, 1, "", true));
if (!(Truthy(GetC(els_186, "length", ref _ic[29])))) {
return default;
}
id_187 = GetIdx(InvokeC(InvokeC(GetIdx(els_186, 0D), "getAttribute", ref _ic[30], ((V)("filter"))), "match", ref _ic[31], NewRegExp(RX0, "url\\(#([^)]+)\\)", "")), 1D);
f_188 = InvokeC(svg_185, "getElementById", ref _ic[32], id_187);
t_189 = InvokeC(f_188, "querySelector", ref _ic[33], ((V)("feTurbulence")));
im_190 = InvokeC(G("document"), "createElementNS", ref _ic[34], ((V)("http://www.w3.org/2000/svg")), ((V)("feImage")));
InvokeC(Arr(Arr(((V)("href")), FAB_61), Arr(((V)("x")), ((V)((-30D)))), Arr(((V)("y")), ((V)((-30D)))), Arr(((V)("width")), ((V)(160D))), Arr(((V)("height")), ((V)(160D))), Arr(((V)("preserveAspectRatio")), ((V)("none")))), "forEach", ref _ic[36], Fn((V _arrowThis215, int _argc204, V _a206, V _a207, V _a208, V _a209, V[] _rest205) => {
V a_212 = default;
V v_214 = default;
{ V _t210 = ListOf(_a206);
{ V _t211 = GetIdx(_t210, 0D);
a_212 = _t211; }
{ V _t213 = GetIdx(_t210, 1D);
v_214 = _t213; }
}
return InvokeC(im_190, "setAttribute", ref _ic[35], a_212, v_214);
}, 1, "", true));
cm_191 = GetC(t_189, "nextElementSibling", ref _ic[37]);
InvokeC(t_189, "replaceWith", ref _ic[38], im_190);
if (Truthy((cm_191 is var _t216 && !Truthy(_t216) ? _t216 : (SEqS(GetC(cm_191, "tagName", ref _ic[39]), "feColorMatrix") ? V.True : V.False)))) {
InvokeC(cm_191, "remove", ref _ic[40]);
}
top_192 = GetC(GetIdx(els_186, 0D), "parentNode", ref _ic[41]);
while ((!SEq(top_192, svg_185) && !(Truthy(InvokeC(els_186, "every", ref _ic[43], Fn((V _arrowThis224, int _argc217, V e_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return InvokeC(top_192, "contains", ref _ic[42], e_223);
}, 1, "", true)))))) {
top_192 = GetC(top_192, "parentNode", ref _ic[44]);
}
if (SEq(top_192, svg_185)) {
InvokeC(els_186, "forEach", ref _ic[46], Fn((V _arrowThis232, int _argc225, V e_231, V _a228, V _a229, V _a230, V[] _rest226) => {
return InvokeC(e_231, "setAttribute", ref _ic[45], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_187).S(")").End())));
}, 1, "", true));
return default;
}
InvokeC(els_186, "forEach", ref _ic[48], Fn((V _arrowThis240, int _argc233, V e_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return InvokeC(e_239, "removeAttribute", ref _ic[47], ((V)("filter")));
}, 1, "", true));
InvokeC(top_192, "setAttribute", ref _ic[49], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#").V(id_187).S(")").End())));
return default;
}, 1, "bakeGrain", false);
addStates_65 = Fn((V _self241, int _argc242, V _a244, V _a245, V _a246, V _a247, V[] _rest243) => {
if (_self241.IsNullish) _self241 = GlobalV;
Object_assign(GetC(GetC(window_39, "RiveRig", ref _ic[50]), "PRE", ref _ic[51]), NewObj(4).Put("sortSweat", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0D))).Put("vy", ((V)(6D))).Put("g", ((V)(34D))).Put("life", ((V)(950D))).Put("r", Arr(((V)(3D)), ((V)(3.4)))).Put("col", Arr(((V)("#8fd3ff")))).Put("kind", ((V)("drop"))).V).Put("sortSpark", NewObj(8).Put("n", ((V)(7D))).Put("sp", ((V)(34D))).Put("vy", ((V)((-12D)))).Put("g", ((V)(0D))).Put("life", ((V)(720D))).Put("r", Arr(((V)(3.6)), ((V)(5.6)))).Put("col", Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5")))).Put("kind", ((V)("star"))).V).Put("sortHeart", NewObj(7).Put("n", ((V)(1D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-16D)))).Put("g", ((V)((-3D)))).Put("life", ((V)(1100D))).Put("r", Arr(((V)(1.8)), ((V)(2.2)))).Put("kind", ((V)("heart"))).V).Put("sortTear", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0.6))).Put("vy", ((V)(3D))).Put("g", ((V)(18D))).Put("life", ((V)(1100D))).Put("r", Arr(((V)(2.2)), ((V)(2.5)))).Put("col", Arr(((V)("#8fd3ff")))).Put("kind", ((V)("drop"))).V).V);
InvokeC(GetC(window_39, "RiveRig", ref _ic[52]), "add", ref _ic[53], NewObj(7).Put("sortHeld", NewObj(3).Put("loop", ((V)(1000D))).Put("blend", ((V)(90D))).Put("k", NewObj(6).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.8))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.45))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.35))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0.35))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.4))))).Spread(Call(ER_58, V.Undef, Arr(Arr(((V)(0D)), ((V)(12D)))))).V).V).Put("sortJoy", NewObj(3).Put("dur", ((V)(1500D))).Put("blend", ((V)(80D))).Put("k", NewObj(5).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1200D)), ((V)(1D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1100D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1200D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(18D)), ((V)("io"))), Arr(((V)(400D)), ((V)((-18D))), ((V)("io"))), Arr(((V)(600D)), ((V)(18D)), ((V)("io"))), Arr(((V)(800D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V).V).Put("sortNope", NewObj(3).Put("dur", ((V)(1700D))).Put("blend", ((V)(70D))).Put("k", NewObj(5).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1400D)), ((V)(1D))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(1400D)), ((V)(0.35))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(1400D)), ((V)(0.35))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_58, V.Undef, Arr(Arr(((V)(0D)), ((V)((-16D)))), Arr(((V)(1400D)), ((V)((-12D)))), Arr(((V)(1700D)), ((V)(0D)), ((V)("io")))))).V).V).Put("sortCaught", NewObj(3).Put("dur", ((V)(1400D))).Put("blend", ((V)(50D))).Put("k", NewObj(6).Put("wide", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.75))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.55))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.8))))).Spread(Call(ER_58, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).V).V).Put("sortHuh", NewObj(3).Put("dur", ((V)(1600D))).Put("blend", ((V)(160D))).Put("k", NewObj(4).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(1300D)), ((V)(0.3))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(700D)), ((V)(7D))), Arr(((V)(1000D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(1400D)), ((V)((-7D)))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.9)))), Arr(((V)(1000D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0.9))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).V).V).Put("sortDroop", NewObj(4).Put("dur", ((V)(760D))).Put("blend", ((V)(120D))).Put("next", ((V)("sortSad"))).Put("k", NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.12))), ((V)("o"))), Arr(((V)(520D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.16)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.15)), ((V)("o"))), Arr(((V)(600D)), ((V)((-0.6))), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.6)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(1D)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.7)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(520D)), ((V)(0.25)), ((V)("io"))))).Spread(Call(ER_58, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-18D))), ((V)("io")))))).Spread(Call(AR_57, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io")))))).V).V).Put("sortSad", NewObj(4).Put("loop", ((V)(2600D))).Put("blend", ((V)(220D))).Put("noBlink", (true ? V.True : V.False)).Put("k", NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.16))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.6)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.7))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0.25))))).Spread(Call(ER_58, V.Undef, Arr(Arr(((V)(0D)), ((V)((-18D))))))).Spread(Call(AR_57, V.Undef, Arr(Arr(((V)(0D)), ((V)((-16D))))))).V).V).V);
return default;
}, 0, "addStates", false);
mount_68 = Fn((V _self248, int _argc249, V c_255, V _a252, V _a253, V _a254, V[] _rest250) => {
if (_self248.IsNullish) _self248 = GlobalV;
Set(c_255, "sh", InvokeC(G("document"), "createElement", ref _ic[54], ((V)("div"))));
Set(GetC(c_255, "sh", ref _ic[55]), "className", ((V)("sh")));
Set(GetC(GetC(c_255, "sh", ref _ic[56]), "style", ref _ic[57]), "opacity", ((V)("0")));
InvokeC(board_48, "appendChild", ref _ic[59], GetC(c_255, "sh", ref _ic[58]));
Set(c_255, "el", InvokeC(G("document"), "createElement", ref _ic[60], ((V)("div"))));
Set(GetC(c_255, "el", ref _ic[61]), "className", ((V)("ch")));
Set(c_255, "inner", InvokeC(G("document"), "createElement", ref _ic[62], ((V)("div"))));
InvokeC(GetC(c_255, "el", ref _ic[64]), "appendChild", ref _ic[65], GetC(c_255, "inner", ref _ic[63]));
InvokeC(board_48, "appendChild", ref _ic[67], GetC(c_255, "el", ref _ic[66]));
Set(GetC(GetC(c_255, "el", ref _ic[68]), "style", ref _ic[69]), "opacity", ((V)("0")));
if (Truthy(GetC(window_39, "__rgI", ref _ic[70]))) {
DeleteK(GetC(window_39, "__rgI", ref _ic[71]), GetC(c_255, "key", ref _ic[72]));
}
Set(c_255, "ctrl", InvokeC(GetC(window_39, "RiveRig", ref _ic[75]), "mount", ref _ic[76], GetC(c_255, "inner", ref _ic[73]), GetC(c_255, "key", ref _ic[74]), NewObj(1).Put("fidgets", (false ? V.True : V.False)).V));
Set(c_255, "I", GetC(GetC(c_255, "ctrl", ref _ic[77]), "_I", ref _ic[78]));
Set(c_255, "t0", InvokeC(G("performance"), "now", ref _ic[79]));
return default;
}, 1, "mount", false);
unmount_69 = Fn((V _self256, int _argc257, V c_263, V _a260, V _a261, V _a262, V[] _rest258) => {
if (_self256.IsNullish) _self256 = GlobalV;
if (Truthy(GetC(c_263, "ctrl", ref _ic[80]))) {
InvokeC(GetC(c_263, "ctrl", ref _ic[81]), "destroy", ref _ic[82]);
}
if (Truthy(GetC(c_263, "el", ref _ic[83]))) {
InvokeC(GetC(c_263, "el", ref _ic[84]), "remove", ref _ic[85]);
}
if (Truthy(GetC(c_263, "sh", ref _ic[86]))) {
InvokeC(GetC(c_263, "sh", ref _ic[87]), "remove", ref _ic[88]);
}
return default;
}, 1, "unmount", false);
measure_70 = Fn((V _self264, int _argc265, V c_271, V _a268, V _a269, V _a270, V[] _rest266) => {
V svg_272 = default;
V b_273 = default;
if (_self264.IsNullish) _self264 = GlobalV;
svg_272 = InvokeC(GetC(c_271, "inner", ref _ic[89]), "querySelector", ref _ic[90], ((V)("svg")));
if (!(Truthy(svg_272))) {
return V.Null;
}
b_273 = V.Null;
try {
b_273 = InvokeC(svg_272, "getBBox", ref _ic[91]);
} catch (System.Exception _ex274) {
V e_275 = default;
e_275 = Caught(_ex274);

}
if ((!(Truthy(b_273)) || !(GtN(GetC(b_273, "width", ref _ic[92]), 1D)))) {
return V.Null;
}
return NewObj(4).Put("cx", Add(GetC(b_273, "x", ref _ic[93]), ((V)((ToNum(GetC(b_273, "width", ref _ic[94])) / 2D))))).Put("gy", Add(GetC(b_273, "y", ref _ic[95]), GetC(b_273, "height", ref _ic[96]))).Put("bw", GetC(b_273, "width", ref _ic[97])).Put("top", GetC(b_273, "y", ref _ic[98])).V;
return default;
}, 1, "measure", false);
ready_71 = Fn((V _self276, int _argc277, V c_283, V _a280, V _a281, V _a282, V[] _rest278) => {
V bb_284 = default;
if (_self276.IsNullish) _self276 = GlobalV;
if (Truthy(GetC(c_283, "bb", ref _ic[99]))) {
return (true ? V.True : V.False);
}
if (!(Truthy(GetC(c_283, "I", ref _ic[100])))) {
return (false ? V.True : V.False);
}
if (Truthy((GetC(GetC(c_283, "I", ref _ic[101]), "generic", ref _ic[102]) is var _t285 && !Truthy(_t285) ? _t285 : (!(Truthy(GetC(GetC(c_283, "I", ref _ic[103]), "ready", ref _ic[104]))) ? V.True : V.False)))) {
return (false ? V.True : V.False);
}
InvokeC(GetC(c_283, "ctrl", ref _ic[105]), "_pose", ref _ic[106], ((V)("idle")), ((V)(0D)));
bb_284 = Call(measure_70, V.Undef, c_283);
if (!(Truthy(bb_284))) {
return (false ? V.True : V.False);
}
Set(c_283, "bb", bb_284);
Call(bakeGrain_64, V.Undef, InvokeC(GetC(c_283, "inner", ref _ic[107]), "querySelector", ref _ic[108], ((V)("svg"))));
Set(c_283, "settle", Add(InvokeC(G("performance"), "now", ref _ic[109]), ((V)(80D))));
return (true ? V.True : V.False);
return default;
}, 1, "ready", false);
draw_72 = Fn((V _self286, int _argc287, V c_293, V b_294, V _a291, V _a292, V[] _rest288) => {
V m_295 = default;
double side_296 = 0;
double k_297 = 0;
double x_298 = 0;
double y_299 = 0;
V fx_300 = default;
V fy_301 = default;
double sq_302 = 0;
double sx_303 = 0;
double sy_304 = 0;
JsStrBuf tf_305 = null;
V z_306 = default;
double o_307 = 0;
V up_308 = default;
double f_309 = 0;
double w_310 = 0;
double h_311 = 0;
double shx_312 = 0;
double shy_313 = 0;
if (_self286.IsNullish) _self286 = GlobalV;
if ((!(Truthy(GetC(c_293, "bb", ref _ic[110]))) || !(Truthy(GetC(c_293, "el", ref _ic[111]))))) {
return default;
}
m_295 = (GetC(c_293, "cur", ref _ic[112]) is var _t314 && Truthy(_t314) ? _t314 : NewObj(0).V);
side_296 = ((ToNum(GetC(c_293, "P", ref _ic[113])) * ToNum(GetC(c_293, "s", ref _ic[114]))) * ToNum((GetC(m_295, "k", ref _ic[116]).IsNullish ? ((V)(1D)) : GetC(m_295, "k", ref _ic[115]))));
k_297 = ((0.88 * side_296) / 100D);
x_298 = ((ToNum(Add(Add(GetC(c_293, "x", ref _ic[117]), ((V)((ToNum(GetC(c_293, "P", ref _ic[118])) / 2D)))), (GetC(m_295, "dx", ref _ic[119]) is var _t315 && Truthy(_t315) ? _t315 : ((V)(0D))))) - (side_296 / 2D)) + (0.06 * side_296));
y_299 = ((ToNum(Add(Add(GetC(c_293, "y", ref _ic[120]), ((V)((ToNum(GetC(c_293, "P", ref _ic[121])) / 2D)))), (GetC(m_295, "dy", ref _ic[122]) is var _t316 && Truthy(_t316) ? _t316 : ((V)(0D))))) - (side_296 / 2D)) + (0.06 * side_296));
fx_300 = GetC(GetC(c_293, "bb", ref _ic[123]), "cx", ref _ic[124]);
fy_301 = GetC(GetC(c_293, "bb", ref _ic[125]), "gy", ref _ic[126]);
sq_302 = H318(ToNum((GetC(b_294, "sq", ref _ic[127]) is var _t317 && Truthy(_t317) ? _t317 : ((V)(0D)))), (-0.45), 0.45);
sx_303 = (1D + (sq_302 * 0.42));
sy_304 = (1D - (sq_302 * 0.5));
tf_305 = JsStrBuf.Local(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(x_298)), "toFixed", ref _ic[128], ((V)(2D)))).S("px,").V(InvokeC(((V)((y_299 - ToNum((GetC(b_294, "lift", ref _ic[129]) is var _t322 && Truthy(_t322) ? _t322 : ((V)(0D))))))), "toFixed", ref _ic[130], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(k_297)), "toFixed", ref _ic[131], ((V)(4D)))).S(")").End());
if (Truthy((((V)(sq_302)) is var _t323 && Truthy(_t323) ? _t323 : GetC(b_294, "tilt", ref _ic[132])))) {
tf_305.S(" translate(").V(InvokeC(fx_300, "toFixed", ref _ic[133], ((V)(2D)))).S("px,").V(InvokeC(fy_301, "toFixed", ref _ic[134], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(b_294, "tilt", ref _ic[135]) is var _t324 && Truthy(_t324) ? _t324 : ((V)(0D))), "toFixed", ref _ic[136], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)(sx_303)), "toFixed", ref _ic[137], ((V)(3D)))).S(",").V(InvokeC(((V)(sy_304)), "toFixed", ref _ic[138], ((V)(3D)))).S(") translate(").V(InvokeC(((V)((-ToNum(fx_300)))), "toFixed", ref _ic[139], ((V)(2D)))).S("px,").V(InvokeC(((V)((-ToNum(fy_301)))), "toFixed", ref _ic[140], ((V)(2D)))).S("px)");
}
Set(GetC(GetC(c_293, "el", ref _ic[141]), "style", ref _ic[142]), "transform", ((V)(tf_305.Str)));
z_306 = (!GetC(m_295, "z", ref _ic[145]).IsNullish ? GetC(m_295, "z", ref _ic[143]) : GetC(c_293, "z", ref _ic[144]));
Set(GetC(GetC(c_293, "el", ref _ic[146]), "style", ref _ic[147]), "zIndex", ((V)(ToStrS(z_306))));
o_307 = (ToNum(GetC(c_293, "o", ref _ic[148])) * ToNum((GetC(m_295, "o", ref _ic[150]).IsNullish ? ((V)(1D)) : GetC(m_295, "o", ref _ic[149]))));
Set(GetC(GetC(c_293, "el", ref _ic[151]), "style", ref _ic[152]), "opacity", ((V)(ToStrS(((V)((Round((o_307 * 100D)) / 100D)))))));
Set(c_293, "kNow", ((V)(k_297)));
up_308 = Add((GetC(b_294, "lift", ref _ic[153]) is var _t325 && Truthy(_t325) ? _t325 : ((V)(0D))), ((V)((ToNum((GetC(b_294, "rigLift", ref _ic[154]) is var _t326 && Truthy(_t326) ? _t326 : ((V)(0D)))) * k_297))));
f_309 = (1D - H318((ToNum(up_308) / (ToNum(GetC(c_293, "P", ref _ic[155])) * 0.9)), 0D, 0.55));
w_310 = (((ToNum(GetC(GetC(c_293, "bb", ref _ic[156]), "bw", ref _ic[157])) * k_297) * 0.94) * f_309);
h_311 = (w_310 * 0.2);
shx_312 = ((x_298 + (ToNum(fx_300) * k_297)) - (w_310 / 2D));
shy_313 = ((y_299 + (ToNum(fy_301) * k_297)) - (h_311 * 0.55));
Set(GetC(GetC(c_293, "sh", ref _ic[162]), "style", ref _ic[163]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(shx_312)), "toFixed", ref _ic[158], ((V)(2D)))).S("px,").V(InvokeC(((V)(shy_313)), "toFixed", ref _ic[159], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((w_310 / 100D))), "toFixed", ref _ic[160], ((V)(4D)))).S(",").V(InvokeC(((V)((h_311 / 100D))), "toFixed", ref _ic[161], ((V)(4D)))).S(")").End())));
Set(GetC(GetC(c_293, "sh", ref _ic[164]), "style", ref _ic[165]), "zIndex", ((V)(ToStrS(((V)((ToNum(z_306) - 1D)))))));
Set(GetC(GetC(c_293, "sh", ref _ic[169]), "style", ref _ic[170]), "opacity", ((V)((Truthy(InvokeC(GetC(GetC(c_293, "el", ref _ic[166]), "classList", ref _ic[167]), "contains", ref _ic[168], ((V)("air")))) ? "0" : ToStrS(((V)((Round(((o_307 * f_309) * 100D)) / 100D))))))));
return default;
}, 2, "draw", false);
start_74 = Fn((V _self327, int _argc328, V c_334, V mv_335, V _a332, V _a333, V[] _rest329) => {
if (_self327.IsNullish) _self327 = GlobalV;
Set(mv_335, "t0", Add(InvokeC(G("performance"), "now", ref _ic[171]), (GetC(mv_335, "delay", ref _ic[172]) is var _t336 && Truthy(_t336) ? _t336 : ((V)(0D)))));
if (GetC(mv_335, "prio", ref _ic[173]).IsNullish) {
Set(mv_335, "prio", ((V)(2D)));
}
InvokeC(GetC(c_334, "moves", ref _ic[174]), "push", ref _ic[175], mv_335);
Call(kick_93, V.Undef);
return mv_335;
return default;
}, 2, "start", false);
stop_75 = Fn((V _self337, int _argc338, V c_344, V kinds_345, V _a342, V _a343, V[] _rest339) => {
V hit_346 = default;
if (_self337.IsNullish) _self337 = GlobalV;
hit_346 = Fn((V _arrowThis354, int _argc347, V m_353, V _a350, V _a351, V _a352, V[] _rest348) => {
return ((!(Truthy(kinds_345)) ? V.True : V.False) is var _t355 && Truthy(_t355) ? _t355 : InvokeC(kinds_345, "includes", ref _ic[177], GetC(m_353, "kind", ref _ic[176])));
}, 1, "", true);
InvokeC(GetC(c_344, "moves", ref _ic[178]), "forEach", ref _ic[179], Fn((V _arrowThis363, int _argc356, V m_362, V _a359, V _a360, V _a361, V[] _rest357) => {
if (Truthy(Call(hit_346, V.Undef, m_362))) {
Set(m_362, "dead", (true ? V.True : V.False));
}
return default;
}, 1, "", true));
if (Truthy(GetC(c_344, "iter", ref _ic[180]))) {
InvokeC(GetC(c_344, "iter", ref _ic[181]), "forEach", ref _ic[182], Fn((V _arrowThis371, int _argc364, V m_370, V _a367, V _a368, V _a369, V[] _rest365) => {
if (Truthy(Call(hit_346, V.Undef, m_370))) {
Set(m_370, "dead", (true ? V.True : V.False));
}
return default;
}, 1, "", true));
}
Set(c_344, "moves", InvokeC(GetC(c_344, "moves", ref _ic[184]), "filter", ref _ic[185], Fn((V _arrowThis379, int _argc372, V m_378, V _a375, V _a376, V _a377, V[] _rest373) => {
return (!(Truthy(GetC(m_378, "dead", ref _ic[183]))) ? V.True : V.False);
}, 1, "", true)));
return default;
}, 2, "stop", false);
land_77 = Fn((V _self380, int _argc381, V c_387, V _a384, V _a385, V _a386, V[] _rest382) => {
double D_392 = 0;
V sq_393 = default;
V arms_394 = default;
V hard_389 = default;
V crowd_391 = default;
if (_self380.IsNullish) _self380 = GlobalV;
{ V _t388 = _a384; if (_t388.IsUndef) _t388 = ((V)(0.3));
hard_389 = _t388; }
{ V _t390 = _a385; if (_t390.IsUndef) _t390 = (false ? V.True : V.False);
crowd_391 = _t390; }
D_392 = 380D;
sq_393 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), hard_389, ((V)("o"))), Arr(((V)(140D)), ((V)(((-ToNum(hard_389)) * 0.45))), ((V)("io"))), Arr(((V)(240D)), ((V)((ToNum(hard_389) * 0.2))), ((V)("io"))), Arr(((V)(320D)), ((V)(((-ToNum(hard_389)) * 0.08))), ((V)("io"))), Arr(((V)(D_392)), ((V)(0D)), ((V)("io"))));
arms_394 = Arr(Arr(((V)(0D)), ((V)(16D))), Arr(((V)(60D)), ((V)((-16D))), ((V)("o"))), Arr(((V)(200D)), ((V)(8D)), ((V)("io"))), Arr(((V)(D_392)), ((V)(0D)), ((V)("io"))));
return Call(start_74, V.Undef, c_387, NewObj(4).Put("kind", ((V)("land"))).Put("dur", ((V)(D_392))).Put("prio", ((V)((Truthy(crowd_391) ? 1D : 2D)))).Put("run", Fn((V _self395, int _argc396, V c_402, V t_403, V _a400, V _a401, V[] _rest397) => {
V s_404 = default;
V a_405 = default;
if (_self395.IsNullish) _self395 = GlobalV;
s_404 = Call(kv_56, V.Undef, sq_393, t_403);
a_405 = Call(kv_56, V.Undef, arms_394, t_403);
return (Truthy(crowd_391) ? NewObj(2).Put("body", NewObj(1).Put("sq", s_404).V).Put("ext", NewObj(2).Put("armL", a_405).Put("armR", a_405).V).V : NewObj(1).Put("ext", NewObj(3).Put("sq", s_404).Put("armL", a_405).Put("armR", a_405).V).V);
return default;
}, 2, "run", false)).V);
return default;
}, 3, "land", false);
travel_78 = Fn((V _self406, int _argc407, V c_413, V to_414, V o_415, V then_416, V[] _rest408) => {
V from_417 = default;
double dist_418 = 0;
V D_419 = default;
V H_420 = default;
double side_421 = 0;
V ease_422 = default;
V crowd_423 = default;
if (_self406.IsNullish) _self406 = GlobalV;
from_417 = NewObj(3).Put("x", GetC(c_413, "x", ref _ic[186])).Put("y", GetC(c_413, "y", ref _ic[187])).Put("s", GetC(c_413, "s", ref _ic[188])).V;
dist_418 = Hypot((ToNum(GetC(to_414, "x", ref _ic[189])) - ToNum(GetC(from_417, "x", ref _ic[190]))), (ToNum(GetC(to_414, "y", ref _ic[191])) - ToNum(GetC(from_417, "y", ref _ic[192]))));
D_419 = (GetC(o_415, "ms", ref _ic[193]) is var _t424 && Truthy(_t424) ? _t424 : ((V)(H318((200D + (dist_418 * 0.6)), 220D, 520D))));
H_420 = (!GetC(o_415, "h", ref _ic[196]).IsNullish ? GetC(o_415, "h", ref _ic[194]) : ((V)(Min((ToNum(GetC(c_413, "P", ref _ic[195])) * 0.7), (8D + (dist_418 * 0.25))))));
side_421 = (Sign((ToNum(GetC(to_414, "x", ref _ic[197])) - ToNum(GetC(from_417, "x", ref _ic[198])))) * Min(1D, (System.Math.Abs((ToNum(GetC(to_414, "x", ref _ic[199])) - ToNum(GetC(from_417, "x", ref _ic[200])))) / (ToNum(GetC(c_413, "P", ref _ic[201])) * 1.5))));
ease_422 = (Truthy(GetC(o_415, "back", ref _ic[202])) ? outBack_53 : outQ_52);
crowd_423 = (!(!(Truthy(GetC(o_415, "crowd", ref _ic[203])))) ? V.True : V.False);
return Call(start_74, V.Undef, c_413, NewObj(6).Put("kind", (GetC(o_415, "kind", ref _ic[204]) is var _t425 && Truthy(_t425) ? _t425 : ((V)("go")))).Put("delay", GetC(o_415, "delay", ref _ic[205])).Put("dur", D_419).Put("prio", ((V)((Truthy(crowd_423) ? 1D : 2D)))).Put("run", Fn((V _self426, int _argc427, V c_433, V t_434, V _a431, V _a432, V[] _rest428) => {
double u_435 = 0;
V e_436 = default;
double air_437 = 0;
V arms_438 = default;
if (_self426.IsNullish) _self426 = GlobalV;
u_435 = H318((ToNum(t_434) / ToNum(D_419)), 0D, 1D);
e_436 = Call(ease_422, V.Undef, ((V)(u_435)));
air_437 = H439(u_435);
Set(c_433, "x", Call(lerp_50, V.Undef, GetC(from_417, "x", ref _ic[208]), GetC(to_414, "x", ref _ic[209]), e_436));
Set(c_433, "y", Call(lerp_50, V.Undef, GetC(from_417, "y", ref _ic[212]), GetC(to_414, "y", ref _ic[213]), e_436));
Set(c_433, "s", Call(lerp_50, V.Undef, GetC(from_417, "s", ref _ic[218]), (GetC(to_414, "s", ref _ic[221]).IsNullish ? GetC(from_417, "s", ref _ic[219]) : GetC(to_414, "s", ref _ic[220])), ((V)(H441(u_435)))));
arms_438 = NewObj(3).Put("armL", ((V)((34D * air_437)))).Put("armR", ((V)((34D * air_437)))).Put("lean", ((V)(((side_421 * 2.5) * air_437)))).V;
return (Truthy(crowd_423) ? NewObj(3).Put("z", ((V)(40D))).Put("body", NewObj(3).Put("lift", ((V)((ToNum(H_420) * air_437)))).Put("sq", ((V)(((-0.24) * air_437)))).Put("tilt", ((V)(((side_421 * 10D) * air_437)))).V).Put("ext", arms_438).V : NewObj(2).Put("z", ((V)(40D))).Put("ext", Object_assign(NewObj(3).Put("lift", Call(toU_73, V.Undef, c_433, ((V)((ToNum(H_420) * air_437))))).Put("sq", ((V)(((-0.24) * air_437)))).Put("tilt", ((V)(((side_421 * 10D) * air_437)))).V, arms_438)).V);
return default;
}, 2, "run", false)).Put("done", Fn((V _self443, int _argc444, V _a446, V _a447, V _a448, V _a449, V[] _rest445) => {
if (_self443.IsNullish) _self443 = GlobalV;
Set(c_413, "x", GetC(to_414, "x", ref _ic[222]));
Set(c_413, "y", GetC(to_414, "y", ref _ic[223]));
if (!GetC(to_414, "s", ref _ic[224]).IsNullish) {
Set(c_413, "s", GetC(to_414, "s", ref _ic[225]));
}
Set(c_413, "z", (!GetC(to_414, "z", ref _ic[227]).IsNullish ? GetC(to_414, "z", ref _ic[226]) : ((V)(10D))));
if (!SEq(GetC(o_415, "land", ref _ic[228]), (false ? V.True : V.False))) {
Call(land_77, V.Undef, c_413, (GetC(o_415, "land", ref _ic[229]) is var _t450 && Truthy(_t450) ? _t450 : ((V)(0.3))), crowd_423);
}
if (Truthy(then_416)) {
Call(then_416, V.Undef);
}
return default;
}, 0, "done", false)).V);
return default;
}, 4, "travel", false);
burst_79 = Fn((V _self451, int _argc452, V c_458, V kind_459, V where_460, V n_461, V[] _rest453) => {
V b_462 = default;
V W_463 = default;
V p_464 = default;
if (_self451.IsNullish) _self451 = GlobalV;
if ((!(Truthy(GetC(c_458, "I", ref _ic[230]))) || !(Truthy(GetC(c_458, "bb", ref _ic[231]))))) {
return default;
}
b_462 = GetC(c_458, "bb", ref _ic[232]);
W_463 = (GetC(GetC(c_458, "I", ref _ic[233]), "W", ref _ic[234]) is var _t465 && Truthy(_t465) ? _t465 : NewObj(0).V);
p_464 = (SEqS(where_460, "feet") ? Arr(GetC(b_462, "cx", ref _ic[235]), ((V)((ToNum(GetC(b_462, "gy", ref _ic[236])) - 2D)))) : (SEqS(where_460, "head") ? Arr(GetC(b_462, "cx", ref _ic[237]), Add(GetC(b_462, "top", ref _ic[238]), ((V)(4D)))) : (SEqS(where_460, "temple") ? Arr(Add(GetC(b_462, "cx", ref _ic[239]), ((V)((ToNum(GetC(b_462, "bw", ref _ic[240])) * 0.34)))), Add(GetC(b_462, "top", ref _ic[241]), ((V)((ToNum(GetC(b_462, "bw", ref _ic[242])) * 0.2))))) : (GetK(W_463, where_460) is var _t466 && Truthy(_t466) ? _t466 : Arr(((V)(50D)), ((V)(50D)))))));
try {
V e_467 = default;
e_467 = GetC(GetC(window_39, "RiveRig", ref _ic[243]), "emit", ref _ic[244]);
if (Truthy(e_467)) {
Call(e_467, V.Undef, GetC(c_458, "I", ref _ic[245]), kind_459, p_464, n_461);
}
} catch (System.Exception _ex468) {
V x_469 = default;
x_469 = Caught(_ex468);

}
return default;
}, 4, "burst", false);
edgeOf_85 = Fn((V _self470, int _argc471, V d_477, V th_478, V p_479, V _a476, V[] _rest472) => {
double f_480 = 0;
double r_481 = 0;
if (_self470.IsNullish) _self470 = GlobalV;
f_480 = (ToNum(p_479) / (ToNum(p_479) - (ToNum(GetC(d_477, "w", ref _ic[246])) * FdLibm.Sin(ToNum(th_478)))));
r_481 = (((ToNum(GetC(d_477, "w", ref _ic[247])) * FdLibm.Cos(ToNum(th_478))) - (ToNum(GetC(d_477, "w", ref _ic[248])) / 2D)) * f_480);
return (SEqS(GetC(d_477, "hinge", ref _ic[253]), "left") ? Add(Add(GetC(d_477, "x0", ref _ic[249]), ((V)((ToNum(GetC(d_477, "w", ref _ic[250])) / 2D)))), ((V)(r_481))) : ((V)((ToNum(Add(GetC(d_477, "x0", ref _ic[251]), ((V)((ToNum(GetC(d_477, "w", ref _ic[252])) / 2D))))) - r_481))));
return default;
}, 3, "edgeOf", false);
doorClip_86 = Fn((V _self482, int _argc483, V now_489, V _a486, V _a487, V _a488, V[] _rest484) => {
double t_490 = 0;
double u_491 = 0;
double open_492 = 0;
double th_493 = 0;
double L_494 = 0;
double R_495 = 0;
V W_496 = default;
if (_self482.IsNullish) _self482 = GlobalV;
if (!(Truthy(shut_84))) {
return (false ? V.True : V.False);
}
t_490 = (ToNum(now_489) - ToNum(GetC(shut_84, "t0", ref _ic[254])));
if ((t_490 < 0D)) {
return (true ? V.True : V.False);
}
u_491 = H318((t_490 / ToNum(GetC(shut_84, "ms", ref _ic[255]))), 0D, 1D);
open_492 = (1D - (u_491 * u_491));
th_493 = (((ToNum(GetC(shut_84, "deg", ref _ic[256])) * open_492) * System.Math.PI) / 180D);
L_494 = (-10000D);
R_495 = 10000D;
{
foreach (V _k497 in new JsIter(GetC(shut_84, "list", ref _ic[257]))) {
V d_498 = default;
d_498 = _k497;
V e_499 = default;
e_499 = Call(edgeOf_85, V.Undef, d_498, ((V)(th_493)), GetC(shut_84, "persp", ref _ic[258]));
if (SEqS(GetC(d_498, "hinge", ref _ic[259]), "left")) {
if (Gt(e_499, GetC(d_498, "x0", ref _ic[260]))) {
L_494 = Max(L_494, ToNum(Add(e_499, GetC(shut_84, "lead", ref _ic[261]))));
}
} else {
if (Lt(e_499, Add(GetC(d_498, "x0", ref _ic[262]), GetC(d_498, "w", ref _ic[263])))) {
R_495 = Min(R_495, (ToNum(e_499) - ToNum(GetC(shut_84, "lead", ref _ic[264]))));
}
}
}
}
W_496 = GetC(window_39, "innerWidth", ref _ic[265]);
Set(GetC(board_48, "style", ref _ic[268]), "clipPath", ((V)(((L_494 >= R_495) ? "inset(0 0 0 100%)" : JsStrBuf.Begin().S("inset(0px ").V(InvokeC(((V)(Max(0D, (ToNum(W_496) - R_495)))), "toFixed", ref _ic[266], ((V)(1D)))).S("px 0px ").V(InvokeC(((V)(Max(0D, L_494))), "toFixed", ref _ic[267], ((V)(1D)))).S("px)").End()))));
return ((u_491 < 1D) ? V.True : V.False);
return default;
}, 1, "doorClip", false);
frame_92 = Fn((V _self500, int _argc501, V _a503, V _a504, V _a505, V _a506, V[] _rest502) => {
V now_507 = default;
V busy_508 = default;
V allReady_509 = default;
V want_510 = default;
V must_511 = default;
V rest_512 = default;
V on_513 = default;
if (_self500.IsNullish) _self500 = GlobalV;
now_507 = InvokeC(G("performance"), "now", ref _ic[269]);
busy_508 = Call(doorClip_86, V.Undef, now_507);
allReady_509 = (true ? V.True : V.False);
want_510 = Arr();
{
foreach (V _k514 in new JsIter(InvokeC(C_66, "values", ref _ic[270]))) {
V c_515 = default;
c_515 = _k514;
V ext_516 = default;
V body_517 = default;
V cur_518 = default;
double prio_519 = 0;
V list_520 = default;
V kept_521 = default;
if (!(Truthy(Call(ready_71, V.Undef, c_515)))) {
if (((((ToNum(now_507) - ToNum(GetC(c_515, "t0", ref _ic[271]))) > 9000D) && !castTag_67.IsNullish) && !SEq(GetC(api_87, "_sent", ref _ic[272]), castTag_67))) {
Set(api_87, "_sent", castTag_67);
Call(post_47, V.Undef, NewObj(4).Put("type", ((V)("cast"))).Put("tag", castTag_67).Put("ok", (false ? V.True : V.False)).Put("key", GetC(c_515, "key", ref _ic[273])).V);
}
allReady_509 = (false ? V.True : V.False);
busy_508 = (busy_508 is var _t522 && Truthy(_t522) ? _t522 : (((ToNum(now_507) - ToNum(GetC(c_515, "t0", ref _ic[274]))) < 9000D) ? V.True : V.False));
continue;
}
ext_516 = NewObj(0).V;
body_517 = NewObj(0).V;
cur_518 = NewObj(2).Put("dx", ((V)(0D))).Put("dy", ((V)(0D))).V;
prio_519 = 0D;
list_520 = GetC(c_515, "moves", ref _ic[275]);
Set(c_515, "moves", Arr());
Set(c_515, "iter", list_520);
kept_521 = Arr();
{
foreach (V _k523 in new JsIter(list_520)) {
V m_524 = default;
m_524 = _k523;
double t_525 = 0;
V r_526 = default;
if (Truthy(GetC(m_524, "dead", ref _ic[276]))) {
continue;
}
t_525 = (ToNum(now_507) - ToNum(GetC(m_524, "t0", ref _ic[277])));
if ((t_525 < 0D)) {
if (Truthy(GetC(m_524, "before", ref _ic[278]))) {
Object_assign(cur_518, GetC(m_524, "before", ref _ic[279]));
}
InvokeC(kept_521, "push", ref _ic[280], m_524);
continue;
}
if (Ge(((V)(t_525)), GetC(m_524, "dur", ref _ic[281]))) {
InvokeC(m_524, "run", ref _ic[283], c_515, GetC(m_524, "dur", ref _ic[282]));
if (Truthy(((!(Truthy(GetC(m_524, "dead", ref _ic[284]))) ? V.True : V.False) is var _t527 && !Truthy(_t527) ? _t527 : GetC(m_524, "done", ref _ic[285])))) {
InvokeC(m_524, "done", ref _ic[286]);
}
continue;
}
r_526 = (InvokeC(m_524, "run", ref _ic[287], c_515, ((V)(t_525))) is var _t528 && Truthy(_t528) ? _t528 : NewObj(0).V);
if (Truthy(GetC(m_524, "fin", ref _ic[288]))) {
continue;
}
prio_519 = Max(prio_519, ToNum(GetC(m_524, "prio", ref _ic[289])));
if (Truthy(GetC(r_526, "dx", ref _ic[290]))) {
OpSet(cur_518, "dx", 0, GetC(r_526, "dx", ref _ic[291]));
}
if (Truthy(GetC(r_526, "dy", ref _ic[292]))) {
OpSet(cur_518, "dy", 0, GetC(r_526, "dy", ref _ic[293]));
}
if (!GetC(r_526, "k", ref _ic[294]).IsNullish) {
Set(cur_518, "k", ((V)((ToNum((GetC(cur_518, "k", ref _ic[296]).IsNullish ? ((V)(1D)) : GetC(cur_518, "k", ref _ic[295]))) * ToNum(GetC(r_526, "k", ref _ic[297]))))));
}
if (!GetC(r_526, "o", ref _ic[298]).IsNullish) {
Set(cur_518, "o", ((V)((ToNum((GetC(cur_518, "o", ref _ic[300]).IsNullish ? ((V)(1D)) : GetC(cur_518, "o", ref _ic[299]))) * ToNum(GetC(r_526, "o", ref _ic[301]))))));
}
if (!GetC(r_526, "z", ref _ic[302]).IsNullish) {
Set(cur_518, "z", ((V)(Max(ToNum((GetC(cur_518, "z", ref _ic[303]) is var _t529 && Truthy(_t529) ? _t529 : ((V)(0D)))), ToNum(GetC(r_526, "z", ref _ic[304]))))));
}
if (Truthy(GetC(r_526, "ext", ref _ic[305]))) {
{
foreach (V _k530 in ForInKeys(GetC(r_526, "ext", ref _ic[306]))) {
V k_531 = default;
k_531 = _k530;
SetK(ext_516, k_531, Add((GetK(ext_516, k_531) is var _t532 && Truthy(_t532) ? _t532 : ((V)(0D))), GetK(GetC(r_526, "ext", ref _ic[307]), k_531)));
}
}
}
if (Truthy(GetC(r_526, "body", ref _ic[308]))) {
{
foreach (V _k533 in ForInKeys(GetC(r_526, "body", ref _ic[309]))) {
V k_534 = default;
k_534 = _k533;
SetK(body_517, k_534, Add((GetK(body_517, k_534) is var _t535 && Truthy(_t535) ? _t535 : ((V)(0D))), GetK(GetC(r_526, "body", ref _ic[310]), k_534)));
}
}
}
InvokeC(kept_521, "push", ref _ic[311], m_524);
}
}
Set(c_515, "iter", V.Null);
Set(c_515, "moves", InvokeC(InvokeC(kept_521, "filter", ref _ic[314], Fn((V _arrowThis543, int _argc536, V m_542, V _a539, V _a540, V _a541, V[] _rest537) => {
return (!(Truthy(GetC(m_542, "dead", ref _ic[313]))) ? V.True : V.False);
}, 1, "", true)), "concat", ref _ic[315], GetC(c_515, "moves", ref _ic[312])));
OpSet(c_515, "vx", 2, ((V)(0.86)));
OpSet(c_515, "vy", 2, ((V)(0.86)));
if (Truthy((GetC(c_515, "sway", ref _ic[316]) is var _t544 && !Truthy(_t544) ? _t544 : (Gt(now_507, GetC(GetC(c_515, "sway", ref _ic[317]), "t0", ref _ic[318])) ? V.True : V.False)))) {
double w_545 = 0;
w_545 = ((ToNum(now_507) - ToNum(GetC(GetC(c_515, "sway", ref _ic[319]), "t0", ref _ic[320]))) / 1000D);
Set(body_517, "tilt", Add((GetC(body_517, "tilt", ref _ic[321]) is var _t546 && Truthy(_t546) ? _t546 : ((V)(0D))), ((V)((3D * FdLibm.Sin(ToNum(Add(((V)((w_545 * 2.4))), GetC(GetC(c_515, "sway", ref _ic[322]), "ph", ref _ic[323])))))))));
Set(body_517, "sq", Add((GetC(body_517, "sq", ref _ic[324]) is var _t547 && Truthy(_t547) ? _t547 : ((V)(0D))), ((V)((0.02 * FdLibm.Sin(ToNum(Add(((V)((w_545 * 4.8))), GetC(GetC(c_515, "sway", ref _ic[325]), "ph", ref _ic[326])))))))));
busy_508 = (true ? V.True : V.False);
}
if (!GetC(ext_516, "sq", ref _ic[327]).IsNullish) {
Set(ext_516, "sq", ((V)(H318(ToNum(GetC(ext_516, "sq", ref _ic[328])), (-0.45), 0.45))));
}
if (GtN(GetC(ext_516, "lift", ref _ic[329]), LIFT_CAP_60)) {
Set(body_517, "lift", Add((GetC(body_517, "lift", ref _ic[330]) is var _t548 && Truthy(_t548) ? _t548 : ((V)(0D))), ((V)(((ToNum(GetC(ext_516, "lift", ref _ic[331])) - LIFT_CAP_60) * ToNum((GetC(c_515, "kNow", ref _ic[332]) is var _t549 && Truthy(_t549) ? _t549 : ((V)(0D)))))))));
Set(ext_516, "lift", ((V)(LIFT_CAP_60)));
}
Set(body_517, "rigLift", (GetC(ext_516, "lift", ref _ic[333]) is var _t550 && Truthy(_t550) ? _t550 : ((V)(0D))));
Set(c_515, "cur", cur_518);
if (Truthy(GetC(c_515, "ctrl", ref _ic[334]))) {
InvokeC(GetC(c_515, "ctrl", ref _ic[335]), "ext", ref _ic[336], ext_516);
}
Call(draw_72, V.Undef, c_515, body_517);
if (Truthy(GetC(GetC(c_515, "moves", ref _ic[337]), "length", ref _ic[338]))) {
Set(c_515, "settle", Add(now_507, ((V)(450D))));
busy_508 = (true ? V.True : V.False);
}
Set(c_515, "prio", ((V)(prio_519)));
if (Truthy((GetC(GetC(c_515, "moves", ref _ic[339]), "length", ref _ic[340]) is var _t551 && Truthy(_t551) ? _t551 : (Lt(now_507, GetC(c_515, "settle", ref _ic[341])) ? V.True : V.False)))) {
InvokeC(want_510, "push", ref _ic[342], c_515);
if (Truthy(GetC(c_515, "I", ref _ic[343]))) {
Set(GetC(c_515, "I", ref _ic[346]), "blinkAt", ((V)(Max(ToNum(GetC(GetC(c_515, "I", ref _ic[344]), "blinkAt", ref _ic[345])), ToNum(Add(now_507, ((V)(700D))))))));
if (!(Truthy(GetC(GetC(c_515, "moves", ref _ic[347]), "length", ref _ic[348])))) {
Set(GetC(c_515, "I", ref _ic[349]), "gl", Arr(((V)(0D)), ((V)(0D))));
Set(GetC(c_515, "I", ref _ic[350]), "glAt", Add(now_507, ((V)(4000D))));
}
}
busy_508 = (true ? V.True : V.False);
}
}
}
must_511 = InvokeC(want_510, "filter", ref _ic[352], Fn((V _arrowThis559, int _argc552, V c_558, V _a555, V _a556, V _a557, V[] _rest553) => {
return (GeN(GetC(c_558, "prio", ref _ic[351]), 2D) ? V.True : V.False);
}, 1, "", true));
rest_512 = InvokeC(InvokeC(InvokeC(want_510, "filter", ref _ic[356], Fn((V _arrowThis576, int _argc569, V c_575, V _a572, V _a573, V _a574, V[] _rest570) => {
return (LtN(GetC(c_575, "prio", ref _ic[355]), 2D) ? V.True : V.False);
}, 1, "", true)), "sort", ref _ic[357], Fn((V _arrowThis568, int _argc560, V a_566, V b_567, V _a564, V _a565, V[] _rest561) => {
return ((V)((ToNum(GetC(a_566, "lastR", ref _ic[353])) - ToNum(GetC(b_567, "lastR", ref _ic[354])))));
}, 2, "", true)), "slice", ref _ic[358], ((V)(0D)), ((V)(BUDGET_59)));
on_513 = New(G("Set"), InvokeC(must_511, "concat", ref _ic[359], rest_512));
{
foreach (V _k577 in new JsIter(InvokeC(C_66, "values", ref _ic[360]))) {
V c_578 = default;
c_578 = _k577;
if (((!(Truthy(GetC(c_578, "bb", ref _ic[361]))) || !(Truthy(GetC(c_578, "I", ref _ic[362])))) || !(Truthy(GetC(GetC(c_578, "I", ref _ic[363]), "generic", ref _ic[364]))))) {
continue;
}
Set(GetC(c_578, "I", ref _ic[366]), "ready", InvokeC(on_513, "has", ref _ic[365], c_578));
if (Truthy(GetC(GetC(c_578, "I", ref _ic[367]), "ready", ref _ic[368]))) {
Set(c_578, "lastR", now_507);
}
}
}
if (Truthy((((allReady_509 is var _t579 && !Truthy(_t579) ? _t579 : (!castTag_67.IsNullish ? V.True : V.False)) is var _t580 && !Truthy(_t580) ? _t580 : GetC(C_66, "size", ref _ic[369])) is var _t581 && !Truthy(_t581) ? _t581 : (!(Truthy(GetC(api_87, "_sent", ref _ic[370]))) ? V.True : V.False)))) {
Set(api_87, "_sent", castTag_67);
Call(post_47, V.Undef, NewObj(3).Put("type", ((V)("cast"))).Put("tag", castTag_67).Put("ok", (true ? V.True : V.False)).V);
}
if (Truthy(busy_508)) {
Call(G("requestAnimationFrame"), V.Undef, frame_92);
} else {
running_88 = (false ? V.True : V.False);
sleeping_90 = (true ? V.True : V.False);
Call(sync_91, V.Undef);
}
return default;
}, 0, "frame", false);
kick_93 = Fn((V _self582, int _argc583, V _a585, V _a586, V _a587, V _a588, V[] _rest584) => {
if (_self582.IsNullish) _self582 = GlobalV;
if (Truthy(sleeping_90)) {
sleeping_90 = (false ? V.True : V.False);
Call(sync_91, V.Undef);
}
if (!(Truthy(running_88))) {
running_88 = (true ? V.True : V.False);
Call(G("requestAnimationFrame"), V.Undef, frame_92);
}
return default;
}, 0, "kick", false);
post_47 = Fn((V _arrowThis596, int _argc589, V m_595, V _a592, V _a593, V _a594, V[] _rest590) => {
V s_597 = default;
s_597 = InvokeC(G("JSON"), "stringify", ref _ic[371], m_595);
if (Truthy(GetC(window_39, "ReactNativeWebView", ref _ic[372]))) {
InvokeC(GetC(window_39, "ReactNativeWebView", ref _ic[373]), "postMessage", ref _ic[374], s_597);
} else {
InvokeC(Set(window_39, "__sortOut", (GetC(window_39, "__sortOut", ref _ic[375]) is var _t598 && Truthy(_t598) ? _t598 : Arr())), "push", ref _ic[376], m_595);
}
return default;
}, 1, "", true);
board_48 = InvokeC(G("document"), "getElementById", ref _ic[377], ((V)("board")));
clamp_49 = Fn((V _arrowThis605, int _argc599, V v_321, V a_319, V b_320, V _a604, V[] _rest600) => {
return ((V)(Max(ToNum(a_319), Min(ToNum(b_320), ToNum(v_321)))));
}, 3, "", true);
lerp_50 = Fn((V _arrowThis615, int _argc606, V a_612, V b_613, V t_614, V _a611, V[] _rest607) => {
return Add(a_612, ((V)(((ToNum(b_613) - ToNum(a_612)) * ToNum(t_614)))));
}, 3, "", true);
SM_51 = Fn((V _arrowThis623, int _argc616, V x_622, V _a619, V _a620, V _a621, V[] _rest617) => {
x_622 = ((V)(H318(ToNum(x_622), 0D, 1D)));
return ((V)(((ToNum(x_622) * ToNum(x_622)) * (3D - (2D * ToNum(x_622))))));
return default;
}, 1, "", true);
outQ_52 = Fn((V _arrowThis630, int _argc624, V u_442, V _a627, V _a628, V _a629, V[] _rest625) => {
return ((V)((1D - ((1D - ToNum(u_442)) * (1D - ToNum(u_442))))));
}, 1, "", true);
outBack_53 = Fn((V _arrowThis638, int _argc631, V u_637, V _a634, V _a635, V _a636, V[] _rest632) => {
double v_639 = 0;
v_639 = (ToNum(u_637) - 1D);
return ((V)(((1D + (((2.70158 * v_639) * v_639) * v_639)) + ((1.70158 * v_639) * v_639))));
return default;
}, 1, "", true);
bounce_54 = Fn((V _arrowThis647, int _argc640, V t_646, V _a643, V _a644, V _a645, V[] _rest641) => {
double u_648 = 0;
if (LtN(t_646, (1D / 2.75))) {
return ((V)(((7.5625 * ToNum(t_646)) * ToNum(t_646))));
}
if (LtN(t_646, (2D / 2.75))) {
double u_649 = 0;
u_649 = (ToNum(t_646) - (1.5 / 2.75));
return ((V)((((7.5625 * u_649) * u_649) + 0.75)));
}
if (LtN(t_646, (2.5 / 2.75))) {
double u_650 = 0;
u_650 = (ToNum(t_646) - (2.25 / 2.75));
return ((V)((((7.5625 * u_650) * u_650) + 0.9375)));
}
u_648 = (ToNum(t_646) - (2.625 / 2.75));
return ((V)((((7.5625 * u_648) * u_648) + 0.984375)));
return default;
}, 1, "", true);
parab_55 = Fn((V _arrowThis657, int _argc651, V u_440, V _a654, V _a655, V _a656, V[] _rest652) => {
return ((V)(((LeN(u_440, 0D) || GeN(u_440, 1D)) ? 0D : ((4D * ToNum(u_440)) * (1D - ToNum(u_440))))));
}, 1, "", true);
kv_56 = V.Null;
AR_57 = Fn((V _arrowThis665, int _argc658, V K_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return NewObj(2).Put("armL", K_664).Put("armR", K_664).V;
}, 1, "", true);
ER_58 = Fn((V _arrowThis673, int _argc666, V K_672, V _a669, V _a670, V _a671, V[] _rest667) => {
return NewObj(2).Put("earL", K_672).Put("earR", K_672).V;
}, 1, "", true);
BUDGET_59 = 2D;
LIFT_CAP_60 = 40D;
FAB_61 = V.Null;
isGrain_63 = Fn((V _arrowThis681, int _argc674, V f_680, V _a677, V _a678, V _a679, V[] _rest675) => {
return (((f_680 is var _t682 && !Truthy(_t682) ? _t682 : InvokeC(f_680, "querySelector", ref _ic[378], ((V)("feTurbulence")))) is var _t683 && !Truthy(_t683) ? _t683 : (!(Truthy(InvokeC(f_680, "querySelector", ref _ic[379], ((V)("feDisplacementMap"))))) ? V.True : V.False)) is var _t684 && !Truthy(_t684) ? _t684 : InvokeC(f_680, "querySelector", ref _ic[380], ((V)("feBlend[mode=\"multiply\"]"))));
}, 1, "", true);
C_66 = New(G("Map"));
castTag_67 = V.Null;
toU_73 = Fn((V _arrowThis693, int _argc685, V c_691, V dp_692, V _a689, V _a690, V[] _rest686) => {
return ((V)((Truthy(GetC(c_691, "kNow", ref _ic[382])) ? (ToNum(dp_692) / ToNum(GetC(c_691, "kNow", ref _ic[381]))) : 0D)));
}, 2, "", true);
TRAVEL_76 = Arr(((V)("go")), ((V)("tumble")), ((V)("correct")), ((V)("wrong")), ((V)("caught")), ((V)("win")), ((V)("land")), ((V)("huh")), ((V)("sad")));
glow_80 = Fn((V _arrowThis702, int _argc694, V c_700, V ms_701, V _a698, V _a699, V[] _rest695) => {
return Call(start_74, V.Undef, c_700, NewObj(3).Put("kind", ((V)("glow"))).Put("dur", ms_701).Put("run", Fn((V _self703, int _argc704, V _a706, V _a707, V _a708, V _a709, V[] _rest705) => {
if (_self703.IsNullish) _self703 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
}, 2, "", true);
later_81 = Fn((V _arrowThis718, int _argc710, V ms_716, V fn_717, V _a714, V _a715, V[] _rest711) => {
return Call(G("setTimeout"), V.Undef, fn_717, ms_716);
}, 2, "", true);
letGo_82 = Fn((V _arrowThis726, int _argc719, V c_725, V _a722, V _a723, V _a724, V[] _rest720) => {
if (Truthy((GetC(c_725, "held", ref _ic[383]) is var _t727 && !Truthy(_t727) ? _t727 : (!(Truthy(GetC(GetC(c_725, "held", ref _ic[384]), "rel", ref _ic[385]))) ? V.True : V.False)))) {
Set(GetC(c_725, "held", ref _ic[387]), "rel", InvokeC(G("performance"), "now", ref _ic[386]));
}
Set(c_725, "held", V.Null);
InvokeC(GetC(GetC(c_725, "el", ref _ic[388]), "classList", ref _ic[389]), "remove", ref _ic[390], ((V)("air")));
return default;
}, 1, "", true);
play_83 = Fn((V _arrowThis736, int _argc728, V c_734, V name_735, V _a732, V _a733, V[] _rest729) => {
if (Truthy(((GetC(c_734, "ctrl", ref _ic[391]) is var _t737 && !Truthy(_t737) ? _t737 : GetC(c_734, "I", ref _ic[392])) is var _t738 && !Truthy(_t738) ? _t738 : (!SEq(GetC(GetC(GetC(c_734, "I", ref _ic[393]), "cur", ref _ic[394]), "name", ref _ic[395]), name_735) ? V.True : V.False)))) {
InvokeC(GetC(c_734, "ctrl", ref _ic[396]), "play", ref _ic[397], name_735);
}
return default;
}, 2, "", true);
shut_84 = V.Null;
api_87 = NewObj(15).Put("cast", Fn((V _self739, int _argc740, V list_746, V tag_747, V _a744, V _a745, V[] _rest741) => {
V ids_748 = default;
if (_self739.IsNullish) _self739 = GlobalV;
castTag_67 = tag_747;
Set(api_87, "_sent", V.Null);
shut_84 = V.Null;
Set(GetC(board_48, "style", ref _ic[398]), "clipPath", ((V)("")));
ids_748 = New(G("Set"), InvokeC(list_746, "map", ref _ic[400], Fn((V _arrowThis756, int _argc749, V c_755, V _a752, V _a753, V _a754, V[] _rest750) => {
return GetC(c_755, "id", ref _ic[399]);
}, 1, "", true)));
{
foreach (V _k757 in new JsIter(C_66)) {
V id_758 = default;
V c_759 = default;
{ V _t760 = ListOf(_k757);
{ V _t761 = GetIdx(_t760, 0D);
id_758 = _t761; }
{ V _t762 = GetIdx(_t760, 1D);
c_759 = _t762; }
}
if (!(Truthy(InvokeC(ids_748, "has", ref _ic[401], id_758)))) {
Call(unmount_69, V.Undef, c_759);
InvokeC(C_66, "delete", ref _ic[402], id_758);
}
}
}
{
foreach (V _k763 in new JsIter(list_746)) {
V it_764 = default;
it_764 = _k763;
V c_765 = default;
c_765 = InvokeC(C_66, "get", ref _ic[404], GetC(it_764, "id", ref _ic[403]));
if (Truthy((c_765 is var _t766 && !Truthy(_t766) ? _t766 : (!SEq(GetC(c_765, "key", ref _ic[405]), GetC(it_764, "key", ref _ic[406])) ? V.True : V.False)))) {
Call(unmount_69, V.Undef, c_765);
InvokeC(C_66, "delete", ref _ic[408], GetC(it_764, "id", ref _ic[407]));
c_765 = V.Null;
}
if (!(Truthy(c_765))) {
c_765 = NewObj(7).Put("id", GetC(it_764, "id", ref _ic[409])).Put("key", GetC(it_764, "key", ref _ic[410])).Put("moves", Arr()).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("lastR", ((V)(0D))).Put("settle", ((V)(0D))).V;
InvokeC(C_66, "set", ref _ic[412], GetC(it_764, "id", ref _ic[411]), c_765);
Call(mount_68, V.Undef, c_765);
}
Object_assign(c_765, NewObj(9).Put("P", GetC(it_764, "P", ref _ic[413])).Put("x", ((V)((-1000D)))).Put("y", ((V)((-1000D)))).Put("s", ((V)(1D))).Put("o", ((V)(0D))).Put("z", ((V)(10D))).Put("held", V.Null).Put("cur", V.Null).Put("sway", V.Null).V);
Set(c_765, "moves", Arr());
InvokeC(GetC(GetC(c_765, "el", ref _ic[414]), "classList", ref _ic[415]), "remove", ref _ic[416], ((V)("air")));
if (Truthy(GetC(c_765, "bb", ref _ic[417]))) {
Call(play_83, V.Undef, c_765, ((V)("idle")));
Set(c_765, "settle", Add(InvokeC(G("performance"), "now", ref _ic[418]), ((V)(300D))));
}
}
}
Call(kick_93, V.Undef);
return default;
}, 2, "cast", false)).Put("place", Fn((V _self767, int _argc768, V id_774, V p_775, V _a772, V _a773, V[] _rest769) => {
V c_776 = default;
if (_self767.IsNullish) _self767 = GlobalV;
c_776 = InvokeC(C_66, "get", ref _ic[419], id_774);
if (!(Truthy(c_776))) {
return default;
}
Call(stop_75, V.Undef, c_776);
Set(c_776, "held", V.Null);
Set(c_776, "sway", V.Null);
InvokeC(GetC(GetC(c_776, "el", ref _ic[420]), "classList", ref _ic[421]), "remove", ref _ic[422], ((V)("air")));
Object_assign(c_776, NewObj(4).Put("x", GetC(p_775, "x", ref _ic[423])).Put("y", GetC(p_775, "y", ref _ic[424])).Put("s", (GetC(p_775, "s", ref _ic[426]).IsNullish ? ((V)(1D)) : GetC(p_775, "s", ref _ic[425]))).Put("z", (GetC(p_775, "z", ref _ic[428]).IsNullish ? ((V)(10D)) : GetC(p_775, "z", ref _ic[427]))).V);
if (!GetC(p_775, "o", ref _ic[429]).IsNullish) {
Set(c_776, "o", GetC(p_775, "o", ref _ic[430]));
}
Call(play_83, V.Undef, c_776, ((V)("idle")));
Set(c_776, "settle", Add(InvokeC(G("performance"), "now", ref _ic[431]), ((V)(300D))));
Call(kick_93, V.Undef);
return default;
}, 2, "place", false)).Put("hideAll", Fn((V _self777, int _argc778, V _a780, V _a781, V _a782, V _a783, V[] _rest779) => {
if (_self777.IsNullish) _self777 = GlobalV;
{
foreach (V _k784 in new JsIter(InvokeC(C_66, "values", ref _ic[432]))) {
V c_785 = default;
c_785 = _k784;
Call(stop_75, V.Undef, c_785);
Set(c_785, "held", V.Null);
Set(c_785, "sway", V.Null);
Set(c_785, "o", ((V)(0D)));
}
}
shut_84 = V.Null;
Set(GetC(board_48, "style", ref _ic[433]), "clipPath", ((V)("")));
Call(kick_93, V.Undef);
return default;
}, 0, "hideAll", false)).Put("tumble", Fn((V _self786, int _argc787, V id_793, V from_794, V to_795, V delay_796, V[] _rest788) => {
V c_799 = default;
double D_800 = 0;
double up_801 = 0;
V peak_797 = default;
V inside_798 = default;
if (_self786.IsNullish) _self786 = GlobalV;
peak_797 = (_argc787 > 4 ? _rest788[0] : V.Undef);
inside_798 = (_argc787 > 5 ? _rest788[1] : V.Undef);
c_799 = InvokeC(C_66, "get", ref _ic[434], id_793);
if (!(Truthy(c_799))) {
return default;
}
Call(stop_75, V.Undef, c_799);
Set(c_799, "held", V.Null);
Set(c_799, "sway", V.Null);
Call(play_83, V.Undef, c_799, ((V)("idle")));
if (Truthy(inside_798)) {
Object_assign(c_799, NewObj(5).Put("x", GetC(to_795, "x", ref _ic[435])).Put("y", GetC(to_795, "y", ref _ic[436])).Put("s", GetC(to_795, "s", ref _ic[437])).Put("z", ((V)(10D))).Put("o", ((V)(1D))).V);
Call(start_74, V.Undef, c_799, NewObj(4).Put("kind", ((V)("tumble"))).Put("dur", ((V)(140D))).Put("prio", ((V)(1D))).Put("run", Fn((V _self802, int _argc803, V c_809, V t_810, V _a807, V _a808, V[] _rest804) => {
if (_self802.IsNullish) _self802 = GlobalV;
return NewObj(1).Put("o", ((V)((ToNum(t_810) / 140D)))).V;
return default;
}, 2, "run", false)).V);
return default;
}
Object_assign(c_799, NewObj(5).Put("x", GetC(from_794, "x", ref _ic[438])).Put("y", GetC(from_794, "y", ref _ic[439])).Put("s", GetC(from_794, "s", ref _ic[440])).Put("z", ((V)(30D))).Put("o", ((V)(1D))).V);
D_800 = 560D;
up_801 = 230D;
Call(start_74, V.Undef, c_799, NewObj(7).Put("kind", ((V)("tumble"))).Put("delay", delay_796).Put("dur", ((V)(D_800))).Put("prio", ((V)(1D))).Put("before", NewObj(1).Put("o", ((V)(0D))).V).Put("run", Fn((V _self811, int _argc812, V c_818, V t_819, V _a816, V _a817, V[] _rest813) => {
double u_820 = 0;
double fall_821 = 0;
if (_self811.IsNullish) _self811 = GlobalV;
u_820 = (ToNum(t_819) / D_800);
Set(c_818, "x", Call(lerp_50, V.Undef, GetC(from_794, "x", ref _ic[443]), GetC(to_795, "x", ref _ic[444]), ((V)(H441(u_820)))));
Set(c_818, "y", (LtN(t_819, up_801) ? Call(lerp_50, V.Undef, GetC(from_794, "y", ref _ic[446]), peak_797, ((V)(H441((ToNum(t_819) / up_801))))) : Call(lerp_50, V.Undef, peak_797, GetC(to_795, "y", ref _ic[448]), Call(bounce_54, V.Undef, ((V)(((ToNum(t_819) - up_801) / (D_800 - up_801))))))));
Set(c_818, "s", Call(lerp_50, V.Undef, GetC(from_794, "s", ref _ic[451]), GetC(to_795, "s", ref _ic[452]), ((V)(u_820))));
fall_821 = (LtN(t_819, up_801) ? 1D : H318((1D - ((ToNum(t_819) - up_801) / 160D)), 0D, 1D));
return NewObj(3).Put("o", ((V)(H318((ToNum(t_819) / 90D), 0D, 1D)))).Put("body", NewObj(2).Put("sq", ((V)(((-0.2) * fall_821)))).Put("tilt", ((V)(((9D * fall_821) * FdLibm.Sin((ToNum(t_819) / 45D)))))).V).Put("ext", NewObj(4).Put("armL", ((V)((44D * fall_821)))).Put("armR", ((V)((44D * fall_821)))).Put("wide", ((V)(fall_821))).Put("open", ((V)((0.5 * fall_821)))).V).V;
return default;
}, 2, "run", false)).Put("done", Fn((V _self822, int _argc823, V _a825, V _a826, V _a827, V _a828, V[] _rest824) => {
if (_self822.IsNullish) _self822 = GlobalV;
Set(c_799, "x", GetC(to_795, "x", ref _ic[453]));
Set(c_799, "y", GetC(to_795, "y", ref _ic[454]));
Set(c_799, "s", GetC(to_795, "s", ref _ic[455]));
Set(c_799, "z", ((V)(10D)));
Call(land_77, V.Undef, c_799, ((V)(0.26)), (true ? V.True : V.False));
return default;
}, 0, "done", false)).V);
return default;
}, 6, "tumble", false)).Put("hold", Fn((V _self829, int _argc830, V id_836, V mode_837, V _a834, V _a835, V[] _rest831) => {
V c_838 = default;
V h_839 = default;
if (_self829.IsNullish) _self829 = GlobalV;
c_838 = InvokeC(C_66, "get", ref _ic[456], id_836);
if (!(Truthy(c_838))) {
return default;
}
if (!(Truthy(mode_837))) {
if (!(Truthy(GetC(c_838, "held", ref _ic[457])))) {
return default;
}
Set(GetC(c_838, "held", ref _ic[459]), "rel", InvokeC(G("performance"), "now", ref _ic[458]));
Set(c_838, "held", V.Null);
InvokeC(GetC(GetC(c_838, "el", ref _ic[460]), "classList", ref _ic[461]), "remove", ref _ic[462], ((V)("air")));
Call(play_83, V.Undef, c_838, ((V)("idle")));
Call(kick_93, V.Undef);
return default;
}
Call(stop_75, V.Undef, c_838, InvokeC(TRAVEL_76, "concat", ref _ic[463], ((V)("held"))));
Set(c_838, "sway", V.Null);
Set(c_838, "vx", ((V)(0D)));
Set(c_838, "vy", ((V)(0D)));
if (SEqS(mode_837, "drag")) {
InvokeC(GetC(GetC(c_838, "el", ref _ic[464]), "classList", ref _ic[465]), "add", ref _ic[466], ((V)("air")));
} else {
InvokeC(GetC(GetC(c_838, "el", ref _ic[467]), "classList", ref _ic[468]), "remove", ref _ic[469], ((V)("air")));
}
Call(play_83, V.Undef, c_838, ((V)("sortHeld")));
h_839 = NewObj(2).Put("mode", mode_837).Put("rel", ((V)(0D))).V;
Set(c_838, "held", h_839);
Call(start_74, V.Undef, c_838, NewObj(4).Put("kind", ((V)("held"))).Put("dur", ((V)(1000000000D))).Put("prio", ((V)(3D))).Put("run", Fn((V _self840, int _argc841, V c_847, V t_848, V _a845, V _a846, V[] _rest842) => {
V now_849 = default;
double env_850 = 0;
V drag_851 = default;
double w_852 = 0;
V pop_853 = default;
double wig_854 = 0;
double sway_855 = 0;
double lift_856 = 0;
double kick_857 = 0;
if (_self840.IsNullish) _self840 = GlobalV;
now_849 = InvokeC(G("performance"), "now", ref _ic[470]);
env_850 = (Truthy(GetC(h_839, "rel", ref _ic[472])) ? (1D - H318(((ToNum(now_849) - ToNum(GetC(h_839, "rel", ref _ic[471]))) / 160D), 0D, 1D)) : H318((ToNum(t_848) / 110D), 0D, 1D));
if (Truthy((GetC(h_839, "rel", ref _ic[473]) is var _t858 && !Truthy(_t858) ? _t858 : ((env_850 <= 0D) ? V.True : V.False)))) {
Set(_self840, "fin", (true ? V.True : V.False));
return NewObj(0).V;
}
drag_851 = (SEqS(GetC(h_839, "mode", ref _ic[474]), "drag") ? V.True : V.False);
w_852 = (ToNum(t_848) / 1000D);
pop_853 = Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)((-0.36))), ((V)("o"))), Arr(((V)(220D)), ((V)((-0.18))), ((V)("io"))), Arr(((V)(340D)), ((V)((-0.24))), ((V)("io")))), ((V)(Min(ToNum(t_848), 340D))));
wig_854 = FdLibm.Sin((((w_852 * System.Math.PI) * 2D) * (Truthy(drag_851) ? 3.2 : 2.2)));
sway_855 = H318(((-ToNum(GetC(c_847, "vx", ref _ic[475]))) * 0.022), (-16D), 16D);
lift_856 = (Truthy(drag_851) ? 5D : (6D + (2D * FdLibm.Sin((((w_852 * System.Math.PI) * 2D) * 1.2)))));
kick_857 = (Truthy(drag_851) ? FdLibm.Sin((((w_852 * System.Math.PI) * 2D) * 3.2)) : 0D);
return NewObj(2).Put("z", ((V)(60D))).Put("ext", NewObj(11).Put("lift", Call(toU_73, V.Undef, c_847, ((V)((lift_856 * env_850))))).Put("sq", ((V)((ToNum(Add(pop_853, ((V)(((Truthy(drag_851) ? 0.04 : 0.03) * FdLibm.Sin((((w_852 * System.Math.PI) * 2D) * 4.4))))))) * env_850)))).Put("tilt", ((V)(((((Truthy(drag_851) ? 7D : 4D) * wig_854) + sway_855) * env_850)))).Put("lean", ((V)(((((Truthy(drag_851) ? 1.6 : 1D) * wig_854) + (sway_855 * 0.12)) * env_850)))).Put("x", ((V)((H318(((-ToNum(GetC(c_847, "vx", ref _ic[476]))) * 0.004), (-3D), 3D) * env_850)))).Put("armL", ((V)((((38D + (10D * wig_854)) - (sway_855 * 0.8)) * env_850)))).Put("armR", ((V)((((38D - (10D * wig_854)) - (sway_855 * 0.8)) * env_850)))).Put("earL", ((V)((((-sway_855) * 0.7) * env_850)))).Put("earR", ((V)((((-sway_855) * 0.7) * env_850)))).Put("footL", ((V)(((2.4 * Max(0D, kick_857)) * env_850)))).Put("footR", ((V)(((2.4 * Max(0D, (-kick_857))) * env_850)))).V).V;
return default;
}, 2, "run", false)).V);
return default;
}, 2, "hold", false)).Put("drag", Fn((V _self859, int _argc860, V id_866, V x_867, V y_868, V _a865, V[] _rest861) => {
V c_869 = default;
V now_870 = default;
double dt_871 = 0;
double vx_872 = 0;
double vy_873 = 0;
if (_self859.IsNullish) _self859 = GlobalV;
c_869 = InvokeC(C_66, "get", ref _ic[477], id_866);
if (!(Truthy(c_869))) {
return default;
}
now_870 = InvokeC(G("performance"), "now", ref _ic[478]);
dt_871 = Max(8D, (ToNum(now_870) - ToNum((GetC(c_869, "dragAt", ref _ic[479]) is var _t874 && Truthy(_t874) ? _t874 : ((V)((ToNum(now_870) - 16D)))))));
vx_872 = (((ToNum(x_867) - ToNum(GetC(c_869, "x", ref _ic[480]))) / dt_871) * 1000D);
vy_873 = (((ToNum(y_868) - ToNum(GetC(c_869, "y", ref _ic[481]))) / dt_871) * 1000D);
Set(c_869, "vx", Call(lerp_50, V.Undef, GetC(c_869, "vx", ref _ic[483]), ((V)(H318(vx_872, (-2500D), 2500D))), ((V)(0.35))));
Set(c_869, "vy", Call(lerp_50, V.Undef, GetC(c_869, "vy", ref _ic[485]), ((V)(H318(vy_873, (-2500D), 2500D))), ((V)(0.35))));
Set(c_869, "dragAt", now_870);
Set(c_869, "x", x_867);
Set(c_869, "y", y_868);
Set(c_869, "s", ((V)(1D)));
Call(kick_93, V.Undef);
return default;
}, 3, "drag", false)).Put("go", Fn((V _self875, int _argc876, V id_882, V to_883, V o_884, V _a881, V[] _rest877) => {
V c_885 = default;
if (_self875.IsNullish) _self875 = GlobalV;
c_885 = InvokeC(C_66, "get", ref _ic[486], id_882);
if (!(Truthy(c_885))) {
return default;
}
Call(stop_75, V.Undef, c_885, TRAVEL_76);
Call(letGo_82, V.Undef, c_885);
Set(c_885, "sway", V.Null);
Call(travel_78, V.Undef, c_885, to_883, (o_884 is var _t886 && Truthy(_t886) ? _t886 : NewObj(0).V));
return default;
}, 3, "go", false)).Put("correct", Fn((V _self887, int _argc888, V id_894, V to_895, V _a892, V _a893, V[] _rest889) => {
V c_896 = default;
double dist_897 = 0;
if (_self887.IsNullish) _self887 = GlobalV;
c_896 = InvokeC(C_66, "get", ref _ic[487], id_894);
if (!(Truthy(c_896))) {
return default;
}
Call(stop_75, V.Undef, c_896, TRAVEL_76);
Call(letGo_82, V.Undef, c_896);
Set(c_896, "sway", V.Null);
dist_897 = Hypot((ToNum(GetC(to_895, "x", ref _ic[488])) - ToNum(GetC(c_896, "x", ref _ic[489]))), (ToNum(GetC(to_895, "y", ref _ic[490])) - ToNum(GetC(c_896, "y", ref _ic[491]))));
Call(travel_78, V.Undef, c_896, to_895, NewObj(5).Put("kind", ((V)("correct"))).Put("ms", ((V)(H318((170D + (dist_897 * 0.5)), 200D, 440D)))).Put("h", ((V)(Min((ToNum(GetC(c_896, "P", ref _ic[492])) * 0.6), (dist_897 * 0.3))))).Put("back", (true ? V.True : V.False)).Put("land", (false ? V.True : V.False)).V, Fn((V _arrowThis904, int _argc898, V _a900, V _a901, V _a902, V _a903, V[] _rest899) => {
V sq_905 = default;
V lift_906 = default;
V arms_907 = default;
Call(play_83, V.Undef, c_896, ((V)("sortJoy")));
sq_905 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.34)), ((V)("o"))), Arr(((V)(150D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(200D)), ((V)((-0.3))), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(520D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(620D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(720D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))));
lift_906 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(170D)), ((V)(0D))), Arr(((V)(360D)), ((V)((ToNum(GetC(c_896, "P", ref _ic[493])) * 0.34))), ((V)("o"))), Arr(((V)(520D)), ((V)(0D)), ((V)("i"))), Arr(((V)(800D)), ((V)(0D))));
arms_907 = Arr(Arr(((V)(0D)), ((V)((-12D)))), Arr(((V)(150D)), ((V)((-14D)))), Arr(((V)(220D)), ((V)(50D)), ((V)("o"))), Arr(((V)(480D)), ((V)(44D))), Arr(((V)(560D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))));
Call(start_74, V.Undef, c_896, NewObj(3).Put("kind", ((V)("correct"))).Put("dur", ((V)(800D))).Put("run", Fn((V _self908, int _argc909, V c_915, V t_916, V _a913, V _a914, V[] _rest910) => {
V L_917 = default;
if (_self908.IsNullish) _self908 = GlobalV;
L_917 = Call(kv_56, V.Undef, lift_906, t_916);
return NewObj(1).Put("ext", NewObj(6).Put("sq", Call(kv_56, V.Undef, sq_905, t_916)).Put("lift", Call(toU_73, V.Undef, c_915, L_917)).Put("armL", Call(kv_56, V.Undef, arms_907, t_916)).Put("armR", Call(kv_56, V.Undef, arms_907, t_916)).Put("close", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(160D)), ((V)(0.7))), Arr(((V)(220D)), ((V)(0D)), ((V)("o")))), t_916)).Put("tilt", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(6D)), ((V)("io"))), Arr(((V)(420D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(560D)), ((V)(0D)), ((V)("io")))), t_916)).V).V;
return default;
}, 2, "run", false)).V);
Call(glow_80, V.Undef, c_896, ((V)(1600D)));
Call(later_81, V.Undef, ((V)(240D)), Fn((V _arrowThis924, int _argc918, V _a920, V _a921, V _a922, V _a923, V[] _rest919) => {
return Call(burst_79, V.Undef, c_896, ((V)("sortSpark")), ((V)("head")), ((V)(7D)));
}, 0, "", true));
Call(later_81, V.Undef, ((V)(520D)), Fn((V _arrowThis931, int _argc925, V _a927, V _a928, V _a929, V _a930, V[] _rest926) => {
return Call(burst_79, V.Undef, c_896, ((V)("sortSpark")), ((V)("feet")), ((V)(5D)));
}, 0, "", true));
Call(later_81, V.Undef, ((V)(300D)), Fn((V _arrowThis938, int _argc932, V _a934, V _a935, V _a936, V _a937, V[] _rest933) => {
return Call(burst_79, V.Undef, c_896, ((V)("sortHeart")), ((V)("head")), ((V)(1D)));
}, 0, "", true));
return default;
}, 0, "", true));
return default;
}, 2, "correct", false)).Put("wrong", Fn((V _self939, int _argc940, V id_946, V at_947, V back_948, V _a945, V[] _rest941) => {
V c_949 = default;
V shake_950 = default;
if (_self939.IsNullish) _self939 = GlobalV;
c_949 = InvokeC(C_66, "get", ref _ic[494], id_946);
if (!(Truthy(c_949))) {
return default;
}
Call(stop_75, V.Undef, c_949, TRAVEL_76);
Call(letGo_82, V.Undef, c_949);
Set(c_949, "sway", V.Null);
shake_950 = Fn((V _arrowThis957, int _argc951, V _a953, V _a954, V _a955, V _a956, V[] _rest952) => {
V no_958 = default;
Call(play_83, V.Undef, c_949, ((V)("sortNope")));
Call(burst_79, V.Undef, c_949, ((V)("sortSweat")), ((V)("temple")));
Call(later_81, V.Undef, ((V)(380D)), Fn((V _arrowThis965, int _argc959, V _a961, V _a962, V _a963, V _a964, V[] _rest960) => {
return Call(burst_79, V.Undef, c_949, ((V)("sortSweat")), ((V)("temple")));
}, 0, "", true));
no_958 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0.95)), ((V)("io"))), Arr(((V)(170D)), ((V)((-0.95))), ((V)("io"))), Arr(((V)(270D)), ((V)(0.85)), ((V)("io"))), Arr(((V)(370D)), ((V)((-0.65))), ((V)("io"))), Arr(((V)(460D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))));
Call(start_74, V.Undef, c_949, NewObj(4).Put("kind", ((V)("wrong"))).Put("dur", ((V)(560D))).Put("run", Fn((V _self966, int _argc967, V c_973, V t_974, V _a971, V _a972, V[] _rest968) => {
V n_975 = default;
if (_self966.IsNullish) _self966 = GlobalV;
n_975 = Call(kv_56, V.Undef, no_958, t_974);
return NewObj(1).Put("ext", NewObj(5).Put("turn", n_975).Put("lx", n_975).Put("htilt", ((V)((ToNum(n_975) * 5D)))).Put("sq", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0.2))), Arr(((V)(80D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(560D)), ((V)(0.04)))), t_974)).Spread(Call(AR_57, V.Undef, Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)((-6D)))), Arr(((V)(120D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(560D)), ((V)((-12D))))), t_974))).V).V;
return default;
}, 2, "run", false)).Put("done", Fn((V _self976, int _argc977, V _a979, V _a980, V _a981, V _a982, V[] _rest978) => {
if (_self976.IsNullish) _self976 = GlobalV;
Call(travel_78, V.Undef, c_949, back_948, NewObj(4).Put("kind", ((V)("wrong"))).Put("ms", ((V)(460D))).Put("h", ((V)((ToNum(GetC(c_949, "P", ref _ic[495])) * 0.75)))).Put("land", ((V)(0.34))).V, Fn((V _arrowThis989, int _argc983, V _a985, V _a986, V _a987, V _a988, V[] _rest984) => {
Call(burst_79, V.Undef, c_949, ((V)("sortSweat")), ((V)("temple")));
Call(glow_80, V.Undef, c_949, ((V)(1000D)));
return default;
}, 0, "", true));
return default;
}, 0, "done", false)).V);
return default;
}, 0, "", true);
Call(glow_80, V.Undef, c_949, ((V)(2400D)));
if ((Hypot((ToNum(GetC(at_947, "x", ref _ic[496])) - ToNum(GetC(c_949, "x", ref _ic[497]))), (ToNum(GetC(at_947, "y", ref _ic[498])) - ToNum(GetC(c_949, "y", ref _ic[499])))) > 3D)) {
Call(travel_78, V.Undef, c_949, at_947, NewObj(4).Put("kind", ((V)("wrong"))).Put("ms", ((V)(200D))).Put("h", ((V)(10D))).Put("land", (false ? V.True : V.False)).V, shake_950);
} else {
Call(shake_950, V.Undef);
}
return default;
}, 3, "wrong", false)).Put("caught", Fn((V _self990, int _argc991, V id_997, V dir_998, V delay_999, V _a996, V[] _rest992) => {
V c_1000 = default;
double J_1001 = 0;
double D_1002 = 0;
V from_1003 = default;
V W_1004 = default;
double off_1005 = 0;
V up_1006 = default;
if (_self990.IsNullish) _self990 = GlobalV;
c_1000 = InvokeC(C_66, "get", ref _ic[500], id_997);
if (!(Truthy(c_1000))) {
return default;
}
Call(stop_75, V.Undef, c_1000, TRAVEL_76);
Call(letGo_82, V.Undef, c_1000);
Set(c_1000, "sway", V.Null);
Call(later_81, V.Undef, (delay_999 is var _t1007 && Truthy(_t1007) ? _t1007 : ((V)(0D))), Fn((V _arrowThis1014, int _argc1008, V _a1010, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
Call(play_83, V.Undef, c_1000, ((V)("sortCaught")));
Call(burst_79, V.Undef, c_1000, ((V)("sortSweat")), ((V)("temple")));
Call(later_81, V.Undef, ((V)(160D)), Fn((V _arrowThis1021, int _argc1015, V _a1017, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
return Call(burst_79, V.Undef, c_1000, ((V)("sortSweat")), ((V)("temple")));
}, 0, "", true));
return default;
}, 0, "", true));
J_1001 = 420D;
D_1002 = 1150D;
from_1003 = NewObj(2).Put("x", GetC(c_1000, "x", ref _ic[501])).Put("y", GetC(c_1000, "y", ref _ic[502])).V;
W_1004 = GetC(window_39, "innerWidth", ref _ic[503]);
off_1005 = (LtN(dir_998, 0D) ? (((-ToNum(GetC(c_1000, "P", ref _ic[504]))) * 1.6) - ToNum(GetC(from_1003, "x", ref _ic[505]))) : ((ToNum(W_1004) - ToNum(GetC(from_1003, "x", ref _ic[506]))) + (ToNum(GetC(c_1000, "P", ref _ic[507])) * 0.6)));
up_1006 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0D))), Arr(((V)((J_1001 * 0.55))), ((V)((ToNum(GetC(c_1000, "P", ref _ic[508])) * 0.5))), ((V)("o"))), Arr(((V)(J_1001)), ((V)((ToNum(GetC(c_1000, "P", ref _ic[509])) * 0.38))), ((V)("io"))), Arr(((V)(D_1002)), ((V)((ToNum(GetC(c_1000, "P", ref _ic[510])) * 0.38)))));
Call(start_74, V.Undef, c_1000, NewObj(5).Put("kind", ((V)("caught"))).Put("delay", delay_999).Put("dur", ((V)(D_1002))).Put("run", Fn((V _self1022, int _argc1023, V c_1029, V t_1030, V _a1027, V _a1028, V[] _rest1024) => {
V lift_1031 = default;
double away_1032 = 0;
if (_self1022.IsNullish) _self1022 = GlobalV;
lift_1031 = Call(kv_56, V.Undef, up_1006, t_1030);
away_1032 = (LtN(t_1030, (J_1001 * 0.75)) ? 0D : H1033(((ToNum(t_1030) - (J_1001 * 0.75)) / (D_1002 - (J_1001 * 0.75)))));
Set(c_1029, "x", Add(GetC(from_1003, "x", ref _ic[511]), ((V)((off_1005 * away_1032)))));
Set(c_1029, "y", ((V)((ToNum(GetC(from_1003, "y", ref _ic[512])) - ((ToNum(GetC(c_1029, "P", ref _ic[513])) * 0.9) * FdLibm.Sin(((away_1032 * System.Math.PI) * 0.6)))))));
return NewObj(4).Put("z", ((V)(70D))).Put("k", ((V)(H1034(1D, 0.45, away_1032)))).Put("o", ((V)(((away_1032 < 0.7) ? 1D : (1D - ((away_1032 - 0.7) / 0.3)))))).Put("ext", NewObj(6).Put("lift", Call(toU_73, V.Undef, c_1029, lift_1031)).Put("sq", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(140D)), ((V)((-0.34))), ((V)("o"))), Arr(((V)(J_1001)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(D_1002)), ((V)((-0.1))))), t_1030)).Spread(Call(AR_57, V.Undef, Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(100D)), ((V)(52D)), ((V)("o"))), Arr(((V)(J_1001)), ((V)(46D))), Arr(((V)(D_1002)), ((V)(40D)))), t_1030))).Put("wide", ((V)(1D))).Put("spin", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((J_1001 * 0.8))), ((V)(0D))), Arr(((V)(D_1002)), ((V)((ToNum(dir_998) * 900D))), ((V)("i")))), t_1030)).Put("tilt", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((J_1001 * 0.8))), ((V)(0D))), Arr(((V)(D_1002)), ((V)((ToNum(dir_998) * 40D))), ((V)("i")))), t_1030)).V).V;
return default;
}, 2, "run", false)).Put("done", Fn((V _self1035, int _argc1036, V _a1038, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
if (_self1035.IsNullish) _self1035 = GlobalV;
Set(c_1000, "o", ((V)(0D)));
return default;
}, 0, "done", false)).V);
return default;
}, 3, "caught", false)).Put("huh", Fn((V _self1042, int _argc1043, V id_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
V c_1050 = default;
if (_self1042.IsNullish) _self1042 = GlobalV;
c_1050 = InvokeC(C_66, "get", ref _ic[514], id_1049);
if (Truthy((((!(Truthy(c_1050)) ? V.True : V.False) is var _t1051 && Truthy(_t1051) ? _t1051 : GetC(c_1050, "held", ref _ic[515])) is var _t1052 && Truthy(_t1052) ? _t1052 : GetC(GetC(c_1050, "moves", ref _ic[516]), "length", ref _ic[517])))) {
return default;
}
Call(play_83, V.Undef, c_1050, ((V)("sortHuh")));
Call(start_74, V.Undef, c_1050, NewObj(3).Put("kind", ((V)("huh"))).Put("dur", ((V)(1700D))).Put("run", Fn((V _self1053, int _argc1054, V _a1056, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
if (_self1053.IsNullish) _self1053 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
return default;
}, 1, "huh", false)).Put("win", Fn((V _self1060, int _argc1061, V list_1067, V doors_1068, V _a1065, V _a1066, V[] _rest1062) => {
V now_1069 = default;
if (_self1060.IsNullish) _self1060 = GlobalV;
now_1069 = InvokeC(G("performance"), "now", ref _ic[518]);
{
foreach (V _k1070 in new JsIter(list_1067)) {
V it0_1071 = default;
it0_1071 = _k1070;
V c_1072 = default;
V rem_1073 = default;
V it_1074 = default;
double D_1075 = 0;
double h_1076 = 0;
V sq_1077 = default;
V lift_1078 = default;
V wave_1079 = default;
c_1072 = InvokeC(C_66, "get", ref _ic[520], GetC(it0_1071, "id", ref _ic[519]));
if (!(Truthy(c_1072))) {
continue;
}
Call(letGo_82, V.Undef, c_1072);
Set(c_1072, "sway", V.Null);
rem_1073 = InvokeC(InvokeC(GetC(c_1072, "moves", ref _ic[526]), "filter", ref _ic[527], Fn((V _arrowThis1096, int _argc1089, V m_1095, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
return (((!(Truthy(GetC(m_1095, "dead", ref _ic[523]))) && LtN(GetC(m_1095, "dur", ref _ic[524]), 100000000D)) && !SEqS(GetC(m_1095, "kind", ref _ic[525]), "glow")) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _ic[528], Fn((V _arrowThis1088, int _argc1080, V a_1086, V m_1087, V _a1084, V _a1085, V[] _rest1081) => {
return ((V)(Max(ToNum(a_1086), (ToNum(Add(GetC(m_1087, "t0", ref _ic[521]), GetC(m_1087, "dur", ref _ic[522]))) - ToNum(now_1069)))));
}, 2, "", true), ((V)(0D)));
it_1074 = NewObj(2).Put("id", GetC(it0_1071, "id", ref _ic[529])).Put("delay", ((V)(Max(ToNum(GetC(it0_1071, "delay", ref _ic[530])), ToNum(rem_1073))))).V;
Call(later_81, V.Undef, GetC(it_1074, "delay", ref _ic[531]), Fn((V _arrowThis1103, int _argc1097, V _a1099, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
return Call(play_83, V.Undef, c_1072, ((V)("sortJoy")));
}, 0, "", true));
D_1075 = 760D;
h_1076 = (ToNum(GetC(c_1072, "P", ref _ic[532])) * 0.42);
sq_1077 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(150D)), ((V)((-0.32))), ((V)("o"))), Arr(((V)(330D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(420D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.1))), ((V)("io"))), Arr(((V)(600D)), ((V)(0.18)), ((V)("o"))), Arr(((V)(680D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(D_1075)), ((V)(0D)), ((V)("io"))));
lift_1078 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(80D)), ((V)(0D))), Arr(((V)(250D)), ((V)(h_1076)), ((V)("o"))), Arr(((V)(420D)), ((V)(0D)), ((V)("i"))), Arr(((V)(480D)), ((V)(0D))), Arr(((V)(540D)), ((V)((h_1076 * 0.3))), ((V)("o"))), Arr(((V)(600D)), ((V)(0D)), ((V)("i"))), Arr(((V)(D_1075)), ((V)(0D))));
wave_1079 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(90D)), ((V)(54D)), ((V)("o"))), Arr(((V)(200D)), ((V)(40D)), ((V)("io"))), Arr(((V)(300D)), ((V)(56D)), ((V)("io"))), Arr(((V)(420D)), ((V)(30D)), ((V)("io"))), Arr(((V)(D_1075)), ((V)(0D)), ((V)("io"))));
Call(start_74, V.Undef, c_1072, NewObj(5).Put("kind", ((V)("win"))).Put("delay", GetC(it_1074, "delay", ref _ic[533])).Put("dur", ((V)(D_1075))).Put("prio", ((V)(1D))).Put("run", Fn((V _self1104, int _argc1105, V c_1111, V t_1112, V _a1109, V _a1110, V[] _rest1106) => {
V wv_1113 = default;
if (_self1104.IsNullish) _self1104 = GlobalV;
wv_1113 = Call(kv_56, V.Undef, wave_1079, t_1112);
return NewObj(2).Put("body", NewObj(3).Put("sq", Call(kv_56, V.Undef, sq_1077, t_1112)).Put("lift", Call(kv_56, V.Undef, lift_1078, t_1112)).Put("tilt", Call(kv_56, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-5D))), ((V)("io"))), Arr(((V)(330D)), ((V)(5D)), ((V)("io"))), Arr(((V)(480D)), ((V)(0D)), ((V)("io")))), t_1112)).V).Put("ext", NewObj(2).Put("armL", wv_1113).Put("armR", ((V)((ToNum(wv_1113) * 0.85)))).V).V;
return default;
}, 2, "run", false)).V);
}
}
if (Truthy(doors_1068)) {
shut_84 = NewObj(6).Put("t0", Add(InvokeC(G("performance"), "now", ref _ic[534]), (GetC(doors_1068, "delay", ref _ic[535]) is var _t1114 && Truthy(_t1114) ? _t1114 : ((V)(0D))))).Put("ms", GetC(doors_1068, "ms", ref _ic[536])).Put("deg", GetC(doors_1068, "deg", ref _ic[537])).Put("persp", GetC(doors_1068, "persp", ref _ic[538])).Put("list", GetC(doors_1068, "list", ref _ic[539])).Put("lead", (GetC(doors_1068, "lead", ref _ic[540]) is var _t1115 && Truthy(_t1115) ? _t1115 : ((V)(3D)))).V;
Call(kick_93, V.Undef);
}
return default;
}, 2, "win", false)).Put("unshut", Fn((V _self1116, int _argc1117, V _a1119, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
if (_self1116.IsNullish) _self1116 = GlobalV;
shut_84 = V.Null;
Set(GetC(board_48, "style", ref _ic[541]), "clipPath", ((V)("")));
return default;
}, 0, "unshut", false)).Put("lose", Fn((V _self1123, int _argc1124, V list_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
if (_self1123.IsNullish) _self1123 = GlobalV;
{
foreach (V _k1131 in new JsIter(list_1130)) {
V it_1132 = default;
it_1132 = _k1131;
V c_1133 = default;
c_1133 = InvokeC(C_66, "get", ref _ic[543], GetC(it_1132, "id", ref _ic[542]));
if (!(Truthy(c_1133))) {
continue;
}
Call(letGo_82, V.Undef, c_1133);
Call(later_81, V.Undef, GetC(it_1132, "delay", ref _ic[544]), Fn((V _arrowThis1140, int _argc1134, V _a1136, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
Call(stop_75, V.Undef, c_1133, Arr(((V)("huh"))));
Call(play_83, V.Undef, c_1133, ((V)("sortDroop")));
Call(start_74, V.Undef, c_1133, NewObj(4).Put("kind", ((V)("sad"))).Put("dur", ((V)(1100D))).Put("prio", ((V)(1D))).Put("run", Fn((V _self1141, int _argc1142, V _a1144, V _a1145, V _a1146, V _a1147, V[] _rest1143) => {
if (_self1141.IsNullish) _self1141 = GlobalV;
return NewObj(0).V;
return default;
}, 0, "run", false)).V);
Set(c_1133, "sway", NewObj(2).Put("t0", Add(InvokeC(G("performance"), "now", ref _ic[545]), ((V)(700D)))).Put("ph", ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[546])) * System.Math.PI) * 2D)))).V);
Call(later_81, V.Undef, ((V)(800D)), Fn((V _arrowThis1154, int _argc1148, V _a1150, V _a1151, V _a1152, V _a1153, V[] _rest1149) => {
Call(burst_79, V.Undef, c_1133, ((V)("sortTear")), ((V)("eyeL")));
Call(glow_80, V.Undef, c_1133, ((V)(1200D)));
return default;
}, 0, "", true));
return default;
}, 0, "", true));
}
}
return default;
}, 1, "lose", false)).Put("pause", Fn((V _self1155, int _argc1156, V on_1162, V _a1159, V _a1160, V _a1161, V[] _rest1157) => {
if (_self1155.IsNullish) _self1155 = GlobalV;
userPaused_89 = (!(!(Truthy(on_1162))) ? V.True : V.False);
Call(sync_91, V.Undef);
return default;
}, 1, "pause", false)).V;
running_88 = (false ? V.True : V.False);
userPaused_89 = (false ? V.True : V.False);
sleeping_90 = (false ? V.True : V.False);
sync_91 = Fn((V _arrowThis1169, int _argc1163, V _a1165, V _a1166, V _a1167, V _a1168, V[] _rest1164) => {
return InvokeC(window_39, "__rigPause", ref _ic[547], (userPaused_89 is var _t1170 && Truthy(_t1170) ? _t1170 : sleeping_90));
}, 0, "", true);
Set(window_39, "sortStage", api_87);
Set(api_87, "_C", C_66);
Set(api_87, "_state", Fn((V _arrowThis1177, int _argc1171, V _a1173, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
return NewObj(3).Put("sleeping", sleeping_90).Put("userPaused", userPaused_89).Put("drawn", InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(C_66, "values", ref _ic[552])).V, "filter", ref _ic[553], Fn((V _arrowThis1193, int _argc1186, V c_1192, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
return (GetC(c_1192, "I", ref _ic[549]) is var _t1194 && !Truthy(_t1194) ? _t1194 : GetC(GetC(c_1192, "I", ref _ic[550]), "ready", ref _ic[551]));
}, 1, "", true)), "map", ref _ic[554], Fn((V _arrowThis1185, int _argc1178, V c_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
return GetC(c_1184, "id", ref _ic[548]);
}, 1, "", true))).V;
}, 0, "", true));
boot_94 = Fn((V _arrowThis1201, int _argc1195, V _a1197, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
V R_1202 = default;
R_1202 = GetC(window_39, "RiveRig", ref _ic[555]);
if (Truthy((((((R_1202 is var _t1203 && !Truthy(_t1203) ? _t1203 : GetC(R_1202, "REST", ref _ic[556])) is var _t1204 && !Truthy(_t1204) ? _t1204 : GetC(R_1202, "DEFS", ref _ic[557])) is var _t1205 && !Truthy(_t1205) ? _t1205 : GetC(GetC(R_1202, "DEFS", ref _ic[558]), "prickle", ref _ic[559])) is var _t1206 && !Truthy(_t1206) ? _t1206 : GetC(R_1202, "movesV", ref _ic[560])) is var _t1207 && !Truthy(_t1207) ? _t1207 : GetC(window_39, "RiveGeneric", ref _ic[561])))) {
kv_56 = GetC(R_1202, "kv", ref _ic[562]);
Call(addStates_65, V.Undef);
Call(post_47, V.Undef, NewObj(1).Put("type", ((V)("ready"))).V);
} else {
Call(G("setTimeout"), V.Undef, boot_94, ((V)(25D)));
}
return default;
}, 0, "", true);
Call(boot_94, V.Undef);
Set(window_39, "onerror", Fn((V _arrowThis1215, int _argc1208, V m_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
return Call(post_47, V.Undef, NewObj(2).Put("type", ((V)("error"))).Put("message", ((V)(ToStrS(m_1214)))).V);
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
return default;
}, 1, "", false), V.Undef, W_13);
InvokeC(b_11, "removeAttribute", ref _ic[563], ((V)("id")));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
