// yard-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_host_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;
        static System.Text.RegularExpressions.Regex RX6;
        static System.Text.RegularExpressions.Regex RX7;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
RX1 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
RX2 = JsRegExp.Compile("translateX\\(([-\\d.e]+)%\\)", "");
RX3 = JsRegExp.Compile("translateY\\(([-\\d.e]+)%\\)", "");
RX4 = JsRegExp.Compile("scale\\(([-\\d.e]+)\\)", "");
RX5 = JsRegExp.Compile("yg-intro", "");
RX6 = JsRegExp.Compile("yg-show", "");
RX7 = JsRegExp.Compile("(^|;)\\s*right\\s*:", "");
_ic = NewIC(128);
_mc = NewMC(62);
_sh = new Shape[12];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "W", "H" },
new string[] { "kind", "css", "text", "spans" },
new string[] { "label", "color", "css", "icon" },
new string[] { "kind", "css", "buttons" },
new string[] { "right", "icon" },
new string[] { "id", "text", "x", "y", "col", "big" },
new string[] { "label", "on", "lock" },
new string[] { "how", "opts", "best", "color" },
new string[] { "title", "stars", "score", "sub", "coins", "buttons" },
new string[] { "left", "top", "width", "height" },
new string[] { "open", "close", "closed", "stage", "box", "layer", "ui", "el", "click", "press", "pointer", "sfx", "saved", "locks" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc150 = _mc;
IC[] _ic149 = _ic;
V s0_9 = default;
V root_10 = default;
V app_11 = default;
V closed_12 = default;
V sfx_13 = default;
V hooked_14 = default;
V tid_15 = default;
V LOCKS_16 = default;
V cur_17 = default;
V f0_18 = default;
V Y_19 = default;
V qc_20 = default;
V under_21 = default;
V q_22 = default;
V ev_23 = default;
V txt_24 = default;
V padBtns_25 = default;
V cls_26 = default;
V hook_27 = default;
V pc_28 = default;
Y_19 = Fn((V _self29, int _argc30, V _a32, V _a33, V _a34, V _a35, V[] _rest31) => {
IC[] _ic36 = _ic;
return GetC(G_8, "YardGames", ref _ic36[0]);
return default;
}, 0, "Y", false);
under_21 = Fn((V _self37, int _argc38, V e_44, V _a41, V _a42, V _a43, V[] _rest39) => {
IC[] _ic47 = _ic;
V p_45 = default;
{
p_45 = e_44;
while (true) {
if (!(Truthy(p_45))) break;
if (SEq(p_45, root_10)) {
return (true ? V.True : V.False);
}
p_45 = GetC(p_45, "parentNode", ref _ic47[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_22 = Fn((V _self48, int _argc49, V sel_55, V _a52, V _a53, V _a54, V[] _rest50) => {
MC[] _mc58 = _mc;
IC[] _ic60 = _ic;
V one_56 = default;
V e_57 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
one_56 = InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc58[0], sel_55);
e_57 = (Truthy(one_56) ? GetK(qc_20, sel_55) : V.Null);
if (Truthy(((e_57 is var _t59 && !Truthy(_t59) ? _t59 : Call(under_21, V.Undef, e_57)) is var _t61 && !Truthy(_t61) ? _t61 : InvokeC(GetC(e_57, "classList", ref _ic60[2]), "contains", ref _mc58[2], InvokeC(sel_55, "slice", ref _mc58[1], ((V)(1D))))))) {
return e_57;
}
e_57 = InvokeC(root_10, "querySelector", ref _mc58[3], sel_55);
if (Truthy(one_56)) {
SetK(qc_20, sel_55, e_57);
}
return e_57;
return default;
}, 1, "q", false);
ev_23 = Fn((V _self62, int _argc63, V type_69, V x_70, V y_71, V _a68, V[] _rest64) => {
return Lit(ref _sh[0], _ln[0], type_69, (x_70 is var _t72 && Truthy(_t72) ? _t72 : ((V)(0D))), (y_71 is var _t73 && Truthy(_t73) ? _t73 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_18, f0_18);
return default;
}, 3, "ev", false);
txt_24 = Fn((V _self74, int _argc75, V el_81, V _a78, V _a79, V _a80, V[] _rest76) => {
IC[] _ic82 = _ic;
return (Truthy(el_81) ? GetC(el_81, "textContent", ref _ic82[3]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_25 = Fn((V _self83, int _argc84, V _a86, V _a87, V _a88, V _a89, V[] _rest85) => {
MC[] _mc98 = _mc;
IC[] _ic95 = _ic;
V st_90 = default;
V k_91 = default;
V o_92 = default;
V i_93 = default;
V j_94 = default;
st_90 = Call(q_22, V.Undef, ((V)(".yg-stage")));
k_91 = (Truthy(st_90) ? GetC(st_90, "childNodes", ref _ic95[4]) : Arr());
o_92 = Arr();
{
i_93 = ((V)(0D));
while (true) {
if (!(Lt(i_93, GetLen(k_91)))) break;
if (Truthy(Call(cls_26, V.Undef, GetK(k_91, i_93), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_91, i_93), "style", ref _ic95[5]), "display", ref _ic95[6]), "none")) {
return o_92;
}
{
j_94 = ((V)(0D));
while (true) {
if (!(Lt(j_94, GetLen(GetC(GetK(k_91, i_93), "childNodes", ref _ic95[7]))))) break;
if (Truthy(Call(cls_26, V.Undef, GetK(GetC(GetK(k_91, i_93), "childNodes", ref _ic95[8]), j_94), ((V)("ygs-btn"))))) {
PushC(o_92, ref _mc98[4], GetK(GetC(GetK(k_91, i_93), "childNodes", ref _ic95[9]), j_94));
}
PostInc(ref j_94, 1D);
}
}
return o_92;
}
PostInc(ref i_93, 1D);
}
}
return o_92;
return default;
}, 0, "padBtns", false);
cls_26 = Fn((V _self99, int _argc100, V el_106, V c_107, V _a104, V _a105, V[] _rest101) => {
MC[] _mc110 = _mc;
IC[] _ic108 = _ic;
return (!(!(Truthy(((el_106 is var _t109 && !Truthy(_t109) ? _t109 : GetC(el_106, "classList", ref _ic108[10])) is var _t111 && !Truthy(_t111) ? _t111 : InvokeC(GetC(el_106, "classList", ref _ic108[11]), "contains", ref _mc110[5], c_107))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_27 = Fn((V _self112, int _argc113, V _a115, V _a116, V _a117, V _a118, V[] _rest114) => {
MC[] _mc139 = _mc;
IC[] _ic138 = _ic;
V y_119 = default;
y_119 = Call(Y_19, V.Undef);
if (Truthy(((!(Truthy(y_119)) ? V.True : V.False) is var _t120 && Truthy(_t120) ? _t120 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_119, "SFX", ref _ic138[13])), "forEach", ref _mc139[7], Fn((V _self121, int _argc122, V k_128, V _a125, V _a126, V _a127, V[] _rest123) => {
IC[] _ic137 = _ic;
SetK(GetC(y_119, "SFX", ref _ic137[12]), k_128, Fn((V _self129, int _argc130, V _a132, V _a133, V _a134, V _a135, V[] _rest131) => {
MC[] _mc136 = _mc;
PushC(sfx_13, ref _mc136[6], k_128);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_28 = Fn((V _self140, int _argc141, V v_147, V _a144, V _a145, V _a146, V[] _rest142) => {
V n_148 = default;
n_148 = ((V)(ParseFloat(v_147)));
return (double.IsNaN(ToNum(n_148)) ? ((V)(0D)) : n_148);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic149[14]) is var _t151 && !Truthy(_t151) ? _t151 : InvokeC(G_8, "__readFile", ref _mc150[8], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic149[15]), "setItem", ref _mc150[9], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex152) {
V e_153 = default;
e_153 = Caught(_ex152);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
LOCKS_16 = NewObj(0).V;
cur_17 = V.Null;
f0_18 = Fn((V _self154, int _argc155, V _a157, V _a158, V _a159, V _a160, V[] _rest156) => {

return default;
}, 0, "", false);
qc_20 = NewObj(0).V;
SetC(G_8, "__yard", Lit(ref _sh[11], _ln[11], Fn((V _self161, int _argc162, V id_168, V key_169, V lite_170, V _a167, V[] _rest163) => {
MC[] _mc190 = _mc;
IC[] _ic180 = _ic;
V y_171 = default;
V g_172 = default;
V lk_173 = default;
V own_174 = default;
V SQ_175 = default;
V c_176 = default;
V picks_177 = default;
V i_178 = default;
V hub0_179 = default;
Call(hook_27, V.Undef);
y_171 = Call(Y_19, V.Undef);
if ((!(Truthy(y_171)) || !(Truthy(GetC(y_171, "mount", ref _ic180[16]))))) {
return (false ? V.True : V.False);
}
SetC(y_171, "camLite", (!SEq(lite_170, (false ? V.True : V.False)) ? V.True : V.False), ref _ic180[17]);
g_172 = GetI(InvokeC(GetC(y_171, "GAMES", ref _ic180[19]), "filter", ref _mc190[10], Fn((V _self181, int _argc182, V x_188, V _a185, V _a186, V _a187, V[] _rest183) => {
IC[] _ic189 = _ic;
return (SEq(GetC(x_188, "id", ref _ic189[18]), id_168) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_172))) {
return (false ? V.True : V.False);
}
cur_17 = g_172;
lk_173 = GetK(LOCKS_16, id_168);
if (Truthy((GetC(g_172, "options", ref _ic180[20]) is var _t191 && !Truthy(_t191) ? _t191 : lk_173))) {
own_174 = InvokeC(Object_keys(lk_173), "filter", ref _mc190[12], Fn((V _self192, int _argc193, V k_199, V _a196, V _a197, V _a198, V[] _rest194) => {
MC[] _mc210 = _mc;
IC[] _ic209 = _ic;
return ((!(Truthy(GetK(lk_173, k_199))) ? V.True : V.False) is var _t211 && !Truthy(_t211) ? _t211 : InvokeC(GetC(g_172, "options", ref _ic209[22]), "some", ref _mc210[11], Fn((V _self200, int _argc201, V o_207, V _a204, V _a205, V _a206, V[] _rest202) => {
IC[] _ic208 = _ic;
return (SEq(GetC(o_207, "id", ref _ic208[21]), k_199) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_174))) {
SetC(g_172, "_opt", GetI(own_174, 0), ref _ic180[23]);
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic180[24]), "createElement", ref _mc190[13], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic180[25]);
InvokeC(GetC(GV("document", ref _ic180[26]), "body", ref _ic180[27]), "appendChild", ref _mc190[14], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_171, "mount", ref _mc190[15], root_10);
SQ_175 = GetC(G_8, "SquishSquad", ref _ic180[28]);
c_176 = (Truthy((SQ_175 is var _t222 && !Truthy(_t222) ? _t222 : GetC(SQ_175, "ROSTER", ref _ic180[31]))) ? GetI(InvokeC(GetC(SQ_175, "ROSTER", ref _ic180[30]), "filter", ref _mc190[16], Fn((V _self212, int _argc213, V x_219, V _a216, V _a217, V _a218, V[] _rest214) => {
IC[] _ic220 = _ic;
return (x_219 is var _t221 && !Truthy(_t221) ? _t221 : (SEq(GetC(x_219, "key", ref _ic220[29]), key_169) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_176)) {
picks_177 = InvokeC(root_10, "querySelectorAll", ref _mc190[17], ((V)(".yg-pick")));
{
i_178 = ((V)(0D));
while (true) {
if (!(Lt(i_178, GetLen(picks_177)))) break;
if (SEq(GetC(GetK(picks_177, i_178), "title", ref _ic180[32]), GetC(c_176, "name", ref _ic180[33]))) {
InvokeC(GetK(picks_177, i_178), "dispatchEvent", ref _mc190[18], Call(ev_23, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_178, 1D);
}
}
}
hub0_179 = GetC(app_11, "hub", ref _ic180[34]);
SetC(app_11, "hub", Fn((V _self224, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
Call(hub0_179, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic180[35]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc190[19], g_172);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self231, int _argc232, V _a234, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc239 = _mc;
if (Truthy((app_11 is var _t238 && !Truthy(_t238) ? _t238 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc239[20]);
} catch (System.Exception _ex240) {
V e_241 = default;
e_241 = Caught(_ex240);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self242, int _argc243, V _a245, V _a246, V _a247, V _a248, V[] _rest244) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self249, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
IC[] _ic257 = _ic;
V st_256 = default;
st_256 = Call(q_22, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_256) ? GetC(st_256, "childNodes", ref _ic257[36]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self258, int _argc259, V h_265, V _a262, V _a263, V _a264, V[] _rest260) => {
MC[] _mc271 = _mc;
IC[] _ic269 = _ic;
V s_266 = default;
V m_267 = default;
V o_268 = default;
s_266 = GetC(h_265, "style", ref _ic269[37]);
m_267 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc271[21], (GetC(s_266, "transform", ref _ic269[38]) is var _t270 && Truthy(_t270) ? _t270 : ((V)(""))));
o_268 = InvokeC((GetC(s_266, "transformOrigin", ref _ic269[39]) is var _t272 && Truthy(_t272) ? _t272 : ((V)("50% 93%"))), "split", ref _mc271[22], ((V)(" ")));
return Arr(Call(pc_28, V.Undef, GetC(s_266, "left", ref _ic269[40])), Call(pc_28, V.Undef, GetC(s_266, "top", ref _ic269[41])), Call(pc_28, V.Undef, GetC(s_266, "width", ref _ic269[42])), Call(pc_28, V.Undef, GetC(s_266, "height", ref _ic269[43])), ((V)((Truthy(m_267) ? ToNum(GetI(m_267, 1)) : 0D))), Call(pc_28, V.Undef, GetI(o_268, 0)), Call(pc_28, V.Undef, GetI(o_268, 1)), (((V)(ToNum(GetC(s_266, "zIndex", ref _ic269[44])))) is var _t273 && Truthy(_t273) ? _t273 : ((V)(0D))), ((V)((SEqS(GetC(s_266, "visibility", ref _ic269[45]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_266, "display", ref _ic269[46]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self274, int _argc275, V el_281, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc293 = _mc;
IC[] _ic290 = _ic;
V s_282 = default;
V t_283 = default;
V op_284 = default;
V no_285 = default;
V tx_286 = default;
V ty_287 = default;
V sc_288 = default;
V o_289 = default;
s_282 = GetC(el_281, "style", ref _ic290[47]);
t_283 = (GetC(s_282, "transform", ref _ic290[48]) is var _t291 && Truthy(_t291) ? _t291 : ((V)("")));
op_284 = GetC(s_282, "opacity", ref _ic290[49]);
no_285 = ((SEqS(op_284, "") || op_284.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_283)) ? V.True : V.False) is var _t292 && !Truthy(_t292) ? _t292 : no_285))) {
return ((V)(0D));
}
tx_286 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc293[23], t_283);
ty_287 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc293[24], t_283);
sc_288 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc293[25], t_283);
o_289 = InvokeC((GetC(s_282, "transformOrigin", ref _ic290[50]) is var _t294 && Truthy(_t294) ? _t294 : ((V)("50% 50%"))), "split", ref _mc293[26], ((V)(" ")));
return Arr(((V)((Truthy(tx_286) ? ToNum(GetI(tx_286, 1)) : 0D))), ((V)((Truthy(ty_287) ? ToNum(GetI(ty_287, 1)) : 0D))), ((V)((Truthy(sc_288) ? ToNum(GetI(sc_288, 1)) : 1D))), Call(pc_28, V.Undef, GetI(o_289, 0)), Call(pc_28, V.Undef, (GetI(o_289, 1) is var _t295 && Truthy(_t295) ? _t295 : ((V)("50%")))), ((V)((Truthy(no_285) ? 1D : ToNum(op_284)))));
return default;
}, 1, "layer", false), Fn((V _self296, int _argc297, V _a299, V _a300, V _a301, V _a302, V[] _rest298) => {
MC[] _mc342 = _mc;
IC[] _ic341 = _ic;
V y_303 = default;
V o_304 = default;
V ov_305 = default;
V oc_306 = default;
V tm_307 = default;
V hud_308 = default;
V i_309 = default;
V e_310 = default;
V spans_311 = default;
V kids_312 = default;
V j_313 = default;
V bs_314 = default;
V btns_315 = default;
V b_316 = default;
V ic_317 = default;
V bl_318 = default;
V pb_319 = default;
V pk_320 = default;
V pi_321 = default;
V tl_322 = default;
V t_323 = default;
V te_324 = default;
V sh_325 = default;
V how_326 = default;
V li_327 = default;
V opts_328 = default;
V ob_329 = default;
V k_330 = default;
V lk2_331 = default;
V og_332 = default;
V p_333 = default;
V rc_334 = default;
V st_335 = default;
V bt_336 = default;
V labels_337 = default;
V r_338 = default;
V te2_339 = default;
V svgT_340 = default;
y_303 = Call(Y_19, V.Undef);
o_304 = Lit(ref _sh[1], _ln[1], GetC(y_303, "W", ref _ic341[51]), GetC(y_303, "H", ref _ic341[52]));
ov_305 = Call(q_22, V.Undef, ((V)(".yg-ov")));
oc_306 = (Truthy(ov_305) ? GetC(ov_305, "className", ref _ic341[53]) : ((V)("")));
SetC(o_304, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc342[29], oc_306)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc342[28], oc_306)) ? "intro" : (Truthy(InvokeC(ov_305, "querySelector", ref _mc342[27], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic341[54]);
tm_307 = Call(q_22, V.Undef, ((V)(".yg-time")));
SetC(o_304, "ttl", Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-ttl")))), ref _ic341[55]);
SetC(o_304, "score", Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-score")))), ref _ic341[56]);
SetC(o_304, "time", (Truthy((tm_307 is var _t343 && !Truthy(_t343) ? _t343 : (!SEqS(GetC(GetC(tm_307, "style", ref _ic341[57]), "display", ref _ic341[58]), "none") ? V.True : V.False))) ? Call(txt_24, V.Undef, tm_307) : ((V)(""))), ref _ic341[59]);
SetC(o_304, "hurry", Call(cls_26, V.Undef, tm_307, ((V)("yg-hurry"))), ref _ic341[60]);
SetC(o_304, "hint", Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-hint")))), ref _ic341[61]);
SetC(o_304, "extra", Arr(), ref _ic341[62]);
hud_308 = Call(q_22, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_308)) {
{
i_309 = ((V)(0D));
while (true) {
if (!(Lt(i_309, GetLen(GetC(hud_308, "childNodes", ref _ic341[63]))))) break;
e_310 = GetK(GetC(hud_308, "childNodes", ref _ic341[64]), i_309);
if (Truthy((((!(Truthy(GetC(e_310, "classList", ref _ic341[65]))) ? V.True : V.False) is var _t345 && Truthy(_t345) ? _t345 : Call(cls_26, V.Undef, e_310, ((V)("yg-top")))) is var _t346 && Truthy(_t346) ? _t346 : Call(cls_26, V.Undef, e_310, ((V)("yg-hint")))))) {
goto _cont344;
}
if (Truthy(Call(cls_26, V.Undef, e_310, ((V)("yg-pill"))))) {
spans_311 = Arr();
kids_312 = GetC(e_310, "childNodes", ref _ic341[66]);
{
j_313 = ((V)(0D));
while (true) {
if (!(Lt(j_313, GetLen(kids_312)))) break;
if (SEqN(GetC(GetK(kids_312, j_313), "nodeType", ref _ic341[67]), 1D)) {
PushC(spans_311, ref _mc342[30], Arr(GetC(GetK(kids_312, j_313), "textContent", ref _ic341[68]), (GetC(GetC(GetK(kids_312, j_313), "style", ref _ic341[69]), "color", ref _ic341[70]) is var _t348 && Truthy(_t348) ? _t348 : ((V)("")))));
}
PostInc(ref j_313, 1D);
}
}
PushC(GetC(o_304, "extra", ref _ic341[74]), ref _mc342[31], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_310, "style", ref _ic341[71]), "cssText", ref _ic341[72]), GetC(e_310, "textContent", ref _ic341[73]), spans_311));
} else {
bs_314 = Arr();
btns_315 = InvokeC(e_310, "querySelectorAll", ref _mc342[32], ((V)("button")));
{
b_316 = ((V)(0D));
while (true) {
if (!(Lt(b_316, GetLen(btns_315)))) break;
ic_317 = InvokeC(GetK(btns_315, b_316), "querySelector", ref _mc342[33], ((V)("svg")));
bl_318 = GetIdx(GetC(GetK(btns_315, b_316), "childNodes", ref _ic341[75]), (ToNum(GetLen(GetC(GetK(btns_315, b_316), "childNodes", ref _ic341[76]))) - 1D));
PushC(bs_314, ref _mc342[34], Lit(ref _sh[3], _ln[3], (Truthy(bl_318) ? GetC(bl_318, "textContent", ref _ic341[77]) : ((V)(""))), GetC(GetC(GetK(btns_315, b_316), "style", ref _ic341[78]), "color", ref _ic341[79]), GetC(GetC(GetK(btns_315, b_316), "style", ref _ic341[80]), "cssText", ref _ic341[81]), (Truthy(ic_317) ? GetC(ic_317, "outerHTML", ref _ic341[82]) : ((V)("")))));
PostInc(ref b_316, 1D);
}
}
PushC(GetC(o_304, "extra", ref _ic341[85]), ref _mc342[35], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_310, "style", ref _ic341[83]), "cssText", ref _ic341[84]), bs_314));
}
_cont344: ;
PostInc(ref i_309, 1D);
}
}
}
SetC(o_304, "pad", Arr(), ref _ic341[86]);
pb_319 = Call(padBtns_25, V.Undef);
{
pk_320 = ((V)(0D));
while (true) {
if (!(Lt(pk_320, GetLen(pb_319)))) break;
pi_321 = InvokeC(GetK(pb_319, pk_320), "querySelector", ref _mc342[36], ((V)("svg")));
PushC(GetC(o_304, "pad", ref _ic341[90]), ref _mc342[38], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX7, "(^|;)\\s*right\\s*:", ""), "test", ref _mc342[37], GetC(GetC(GetK(pb_319, pk_320), "style", ref _ic341[87]), "cssText", ref _ic341[88]))) ? 1D : 0D))), (Truthy(pi_321) ? GetC(pi_321, "outerHTML", ref _ic341[89]) : ((V)("")))));
PostInc(ref pk_320, 1D);
}
}
SetC(o_304, "toasts", Arr(), ref _ic341[91]);
tl_322 = Call(q_22, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_322)) {
{
t_323 = ((V)(0D));
while (true) {
if (!(Lt(t_323, GetLen(GetC(tl_322, "childNodes", ref _ic341[92]))))) break;
te_324 = GetK(GetC(tl_322, "childNodes", ref _ic341[93]), t_323);
if (!(Truthy(GetC(te_324, "__tid", ref _ic341[94])))) {
SetC(te_324, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic341[95]);
}
PushC(GetC(o_304, "toasts", ref _ic341[104]), ref _mc342[39], Lit(ref _sh[6], _ln[6], GetC(te_324, "__tid", ref _ic341[96]), GetC(te_324, "textContent", ref _ic341[97]), Call(pc_28, V.Undef, GetC(GetC(te_324, "style", ref _ic341[98]), "left", ref _ic341[99])), Call(pc_28, V.Undef, GetC(GetC(te_324, "style", ref _ic341[100]), "top", ref _ic341[101])), (GetC(GetC(te_324, "style", ref _ic341[102]), "color", ref _ic341[103]) is var _t352 && Truthy(_t352) ? _t352 : ((V)("#ffffff"))), Call(cls_26, V.Undef, te_324, ((V)("yg-big")))));
PostInc(ref t_323, 1D);
}
}
}
if (SEqS(GetC(o_304, "phase", ref _ic341[105]), "intro")) {
sh_325 = Call(q_22, V.Undef, ((V)(".yg-isheet")));
how_326 = Arr();
li_327 = (Truthy(sh_325) ? InvokeC(sh_325, "querySelectorAll", ref _mc342[40], ((V)(".yg-how li"))) : Arr());
opts_328 = Arr();
ob_329 = (Truthy(sh_325) ? InvokeC(sh_325, "querySelectorAll", ref _mc342[41], ((V)(".yg-opt"))) : Arr());
{
k_330 = ((V)(0D));
while (true) {
if (!(Lt(k_330, GetLen(li_327)))) break;
PushC(how_326, ref _mc342[42], GetC(GetK(li_327, k_330), "textContent", ref _ic341[106]));
PostInc(ref k_330, 1D);
}
}
lk2_331 = (cur_17 is var _t354 && !Truthy(_t354) ? _t354 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic341[107])));
og_332 = (Truthy((cur_17 is var _t355 && !Truthy(_t355) ? _t355 : GetC(cur_17, "options", ref _ic341[109]))) ? GetC(cur_17, "options", ref _ic341[108]) : Arr());
{
p_333 = ((V)(0D));
while (true) {
if (!(Lt(p_333, GetLen(ob_329)))) break;
PushC(opts_328, ref _mc342[43], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_329, p_333), "textContent", ref _ic341[110]), Call(cls_26, V.Undef, GetK(ob_329, p_333), ((V)("on"))), (((lk2_331 is var _t357 && !Truthy(_t357) ? _t357 : GetK(og_332, p_333)) is var _t358 && !Truthy(_t358) ? _t358 : GetK(lk2_331, GetC(GetK(og_332, p_333), "id", ref _ic341[111]))) is var _t359 && Truthy(_t359) ? _t359 : ((V)("")))));
PostInc(ref p_333, 1D);
}
}
SetC(o_304, "intro", Lit(ref _sh[8], _ln[8], how_326, opts_328, Call(txt_24, V.Undef, (Truthy(sh_325) ? InvokeC(sh_325, "querySelector", ref _mc342[44], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_305, "style", ref _ic341[113]), "getPropertyValue", ref _ic341[114])) ? InvokeC(GetC(ov_305, "style", ref _ic341[112]), "getPropertyValue", ref _mc342[45], ((V)("--gc"))) : ((V)("")))), ref _ic341[115]);
} else {
if (SEqS(GetC(o_304, "phase", ref _ic341[116]), "result")) {
rc_334 = Call(q_22, V.Undef, ((V)(".yg-res")));
st_335 = (Truthy(rc_334) ? (Truthy(InvokeC(rc_334, "querySelector", ref _mc342[47], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_334, "querySelectorAll", ref _mc342[46], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_336 = (Truthy(rc_334) ? InvokeC(rc_334, "querySelectorAll", ref _mc342[48], ((V)(".yg-btn"))) : Arr());
labels_337 = Arr();
{
r_338 = ((V)(0D));
while (true) {
if (!(Lt(r_338, GetLen(bt_336)))) break;
PushC(labels_337, ref _mc342[49], GetC(GetK(bt_336, r_338), "textContent", ref _ic341[117]));
PostInc(ref r_338, 1D);
}
}
te2_339 = Call(q_22, V.Undef, ((V)(".yg-res-t")));
svgT_340 = (te2_339 is var _t361 && !Truthy(_t361) ? _t361 : InvokeC(te2_339, "querySelector", ref _mc342[50], ((V)("svg"))));
SetC(o_304, "result", Lit(ref _sh[9], _ln[9], (Truthy(svgT_340) ? InvokeC(svgT_340, "getAttribute", ref _mc342[51], ((V)("aria-label"))) : Call(txt_24, V.Undef, te2_339)), st_335, Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-res-score")))), Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-res-sub")))), Call(txt_24, V.Undef, Call(q_22, V.Undef, ((V)(".yg-res-coins")))), labels_337), ref _ic341[118]);
}
}
return InvokeC(GV("JSON", ref _ic341[119]), "stringify", ref _mc342[52], o_304);
return default;
}, 0, "ui", false), Fn((V _self362, int _argc363, V what_369, V i_370, V _a367, V _a368, V[] _rest364) => {
MC[] _mc376 = _mc;
V sh_371 = default;
V s2_372 = default;
V r2_373 = default;
V hud_374 = default;
V all_375 = default;
if (SEqS(what_369, "play")) {
sh_371 = Call(q_22, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_371) ? InvokeC(sh_371, "querySelector", ref _mc376[53], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_369, "iback")) {
return Call(q_22, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_369, "back")) {
return Call(q_22, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_369, "opt")) {
s2_372 = Call(q_22, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_372) ? InvokeC(s2_372, "querySelectorAll", ref _mc376[54], ((V)(".yg-opt"))) : Arr()), i_370) is var _t377 && Truthy(_t377) ? _t377 : V.Null);
}
if (SEqS(what_369, "res")) {
r2_373 = Call(q_22, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_373) ? InvokeC(r2_373, "querySelectorAll", ref _mc376[55], ((V)(".yg-btn"))) : Arr()), i_370) is var _t378 && Truthy(_t378) ? _t378 : V.Null);
}
if (SEqS(what_369, "btn")) {
hud_374 = Call(q_22, V.Undef, ((V)(".yg-hud")));
all_375 = (Truthy(hud_374) ? InvokeC(hud_374, "querySelectorAll", ref _mc376[56], ((V)("button"))) : Arr());
return (GetK(all_375, i_370) is var _t379 && Truthy(_t379) ? _t379 : V.Null);
}
if (SEqS(what_369, "pad")) {
return (GetK(Call(padBtns_25, V.Undef), i_370) is var _t380 && Truthy(_t380) ? _t380 : V.Null);
}
if (SEqS(what_369, "art")) {
return Call(q_22, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self381, int _argc382, V el_388, V _a385, V _a386, V _a387, V[] _rest383) => {
MC[] _mc389 = _mc;
if (Truthy(el_388)) {
InvokeC(el_388, "dispatchEvent", ref _mc389[57], Call(ev_23, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self390, int _argc391, V el_397, V _a394, V _a395, V _a396, V[] _rest392) => {
MC[] _mc398 = _mc;
if (Truthy(el_397)) {
InvokeC(el_397, "dispatchEvent", ref _mc398[58], Call(ev_23, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self399, int _argc400, V type_406, V x_407, V y_408, V _a405, V[] _rest401) => {
MC[] _mc411 = _mc;
IC[] _ic410 = _ic;
V inp_409 = default;
inp_409 = Call(q_22, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_409))) {
return default;
}
SetC(inp_409, "__rect", Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), GetC(Call(Y_19, V.Undef), "W", ref _ic410[120]), GetC(Call(Y_19, V.Undef), "H", ref _ic410[121])), ref _ic410[122]);
InvokeC(inp_409, "dispatchEvent", ref _mc411[59], Call(ev_23, V.Undef, type_406, x_407, y_408));
return default;
}, 3, "pointer", false), Fn((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {
V s_419 = default;
s_419 = sfx_13;
sfx_13 = Arr();
return s_419;
return default;
}, 0, "sfx", false), Fn((V _self420, int _argc421, V _a423, V _a424, V _a425, V _a426, V[] _rest422) => {
MC[] _mc428 = _mc;
IC[] _ic427 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic427[123]), "getItem", ref _mc428[60], ((V)("yardgames.v1")));
} catch (System.Exception _ex429) {
V e_430 = default;
e_430 = Caught(_ex429);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self431, int _argc432, V json_438, V _a435, V _a436, V _a437, V[] _rest433) => {
MC[] _mc440 = _mc;
IC[] _ic439 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic439[124]), "parse", ref _mc440[61], json_438) is var _t441 && Truthy(_t441) ? _t441 : NewObj(0).V);
} catch (System.Exception _ex442) {
V e_443 = default;
e_443 = Caught(_ex442);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false)), ref _ic149[125]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic149[126]) is var _t444 && Truthy(_t444) ? _t444 : NewObj(0).V), ref _ic149[127]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
