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

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
RX1 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
RX2 = JsRegExp.Compile("translateX\\(([-\\d.e]+)%\\)", "");
RX3 = JsRegExp.Compile("translateY\\(([-\\d.e]+)%\\)", "");
RX4 = JsRegExp.Compile("scale\\(([-\\d.e]+)\\)", "");
RX5 = JsRegExp.Compile("(^|;)\\s*right\\s*:", "");
_ic = NewIC(147);
_mc = NewMC(67);
_sh = new Shape[13];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "W", "H" },
new string[] { "kind", "css", "text", "spans" },
new string[] { "label", "color", "css", "icon" },
new string[] { "kind", "css", "buttons" },
new string[] { "right", "icon" },
new string[] { "id", "text", "x", "y", "col", "big" },
new string[] { "label", "on", "lock" },
new string[] { "label", "on", "lock" },
new string[] { "how", "opts", "lens", "best", "color" },
new string[] { "title", "stars", "score", "sub", "coins", "buttons" },
new string[] { "left", "top", "width", "height" },
new string[] { "open", "close", "closed", "stage", "box", "layer", "ui", "el", "click", "press", "pointer", "sfx", "saved", "locks", "lens", "len" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc155 = _mc;
IC[] _ic154 = _ic;
V s0_9 = default;
V root_10 = default;
V app_11 = default;
V closed_12 = default;
V sfx_13 = default;
V hooked_14 = default;
V tid_15 = default;
V LOCKS_16 = default;
V cur_17 = default;
V LENS_18 = default;
V lenI_19 = default;
V f0_20 = default;
V Y_21 = default;
V qc_22 = default;
V qone_23 = default;
V qcls_24 = default;
V HOP_25 = default;
V under_26 = default;
V q_27 = default;
V ev_28 = default;
V txt_29 = default;
V padBtns_30 = default;
V cls_31 = default;
V hook_32 = default;
V pc_33 = default;
Y_21 = Fn((V _self34, int _argc35, V _a37, V _a38, V _a39, V _a40, V[] _rest36) => {
IC[] _ic41 = _ic;
return GetC(G_8, "YardGames", ref _ic41[0]);
return default;
}, 0, "Y", false);
under_26 = Fn((V _self42, int _argc43, V e_49, V _a46, V _a47, V _a48, V[] _rest44) => {
IC[] _ic52 = _ic;
V p_50 = default;
{
p_50 = e_49;
while (true) {
if (!(Truthy(p_50))) break;
if (SEq(p_50, root_10)) {
return (true ? V.True : V.False);
}
p_50 = GetC(p_50, "parentNode", ref _ic52[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_27 = Fn((V _self53, int _argc54, V sel_60, V _a57, V _a58, V _a59, V[] _rest55) => {
MC[] _mc63 = _mc;
IC[] _ic65 = _ic;
V one_61 = default;
V e_62 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
if (!(Truthy(InvokeC(HOP_25, "call", ref _mc63[0], qone_23, sel_60)))) {
SetK(qone_23, sel_60, InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc63[1], sel_60));
SetK(qcls_24, sel_60, InvokeC(sel_60, "slice", ref _mc63[2], ((V)(1D))));
}
one_61 = GetK(qone_23, sel_60);
e_62 = (Truthy(one_61) ? GetK(qc_22, sel_60) : V.Null);
if (Truthy(((e_62 is var _t64 && !Truthy(_t64) ? _t64 : Call(under_26, V.Undef, e_62)) is var _t66 && !Truthy(_t66) ? _t66 : InvokeC(GetC(e_62, "classList", ref _ic65[2]), "contains", ref _mc63[3], GetK(qcls_24, sel_60))))) {
return e_62;
}
e_62 = InvokeC(root_10, "querySelector", ref _mc63[4], sel_60);
if (Truthy(one_61)) {
SetK(qc_22, sel_60, e_62);
}
return e_62;
return default;
}, 1, "q", false);
ev_28 = Fn((V _self67, int _argc68, V type_74, V x_75, V y_76, V _a73, V[] _rest69) => {
return Lit(ref _sh[0], _ln[0], type_74, (x_75 is var _t77 && Truthy(_t77) ? _t77 : ((V)(0D))), (y_76 is var _t78 && Truthy(_t78) ? _t78 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_20, f0_20);
return default;
}, 3, "ev", false);
txt_29 = Fn((V _self79, int _argc80, V el_86, V _a83, V _a84, V _a85, V[] _rest81) => {
IC[] _ic87 = _ic;
return (Truthy(el_86) ? GetC(el_86, "textContent", ref _ic87[3]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_30 = Fn((V _self88, int _argc89, V _a91, V _a92, V _a93, V _a94, V[] _rest90) => {
MC[] _mc103 = _mc;
IC[] _ic100 = _ic;
V st_95 = default;
V k_96 = default;
V o_97 = default;
V i_98 = default;
V j_99 = default;
st_95 = Call(q_27, V.Undef, ((V)(".yg-stage")));
k_96 = (Truthy(st_95) ? GetC(st_95, "childNodes", ref _ic100[4]) : Arr());
o_97 = Arr();
{
i_98 = ((V)(0D));
while (true) {
if (!(Lt(i_98, GetLen(k_96)))) break;
if (Truthy(Call(cls_31, V.Undef, GetK(k_96, i_98), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_96, i_98), "style", ref _ic100[5]), "display", ref _ic100[6]), "none")) {
return o_97;
}
{
j_99 = ((V)(0D));
while (true) {
if (!(Lt(j_99, GetLen(GetC(GetK(k_96, i_98), "childNodes", ref _ic100[7]))))) break;
if (Truthy(Call(cls_31, V.Undef, GetK(GetC(GetK(k_96, i_98), "childNodes", ref _ic100[8]), j_99), ((V)("ygs-btn"))))) {
PushC(o_97, ref _mc103[5], GetK(GetC(GetK(k_96, i_98), "childNodes", ref _ic100[9]), j_99));
}
PostInc(ref j_99, 1D);
}
}
return o_97;
}
PostInc(ref i_98, 1D);
}
}
return o_97;
return default;
}, 0, "padBtns", false);
cls_31 = Fn((V _self104, int _argc105, V el_111, V c_112, V _a109, V _a110, V[] _rest106) => {
MC[] _mc115 = _mc;
IC[] _ic113 = _ic;
return (!(!(Truthy(((el_111 is var _t114 && !Truthy(_t114) ? _t114 : GetC(el_111, "classList", ref _ic113[10])) is var _t116 && !Truthy(_t116) ? _t116 : InvokeC(GetC(el_111, "classList", ref _ic113[11]), "contains", ref _mc115[6], c_112))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_32 = Fn((V _self117, int _argc118, V _a120, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc144 = _mc;
IC[] _ic143 = _ic;
V y_124 = default;
y_124 = Call(Y_21, V.Undef);
if (Truthy(((!(Truthy(y_124)) ? V.True : V.False) is var _t125 && Truthy(_t125) ? _t125 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_124, "SFX", ref _ic143[13])), "forEach", ref _mc144[8], Fn((V _self126, int _argc127, V k_133, V _a130, V _a131, V _a132, V[] _rest128) => {
IC[] _ic142 = _ic;
SetK(GetC(y_124, "SFX", ref _ic142[12]), k_133, Fn((V _self134, int _argc135, V _a137, V _a138, V _a139, V _a140, V[] _rest136) => {
MC[] _mc141 = _mc;
PushC(sfx_13, ref _mc141[7], k_133);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_33 = Fn((V _self145, int _argc146, V v_152, V _a149, V _a150, V _a151, V[] _rest147) => {
V n_153 = default;
n_153 = ((V)(ParseFloat(v_152)));
return (double.IsNaN(ToNum(n_153)) ? ((V)(0D)) : n_153);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic154[14]) is var _t156 && !Truthy(_t156) ? _t156 : InvokeC(G_8, "__readFile", ref _mc155[9], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic154[15]), "setItem", ref _mc155[10], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex157) {
V e_158 = default;
e_158 = Caught(_ex157);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
LOCKS_16 = NewObj(0).V;
cur_17 = V.Null;
LENS_18 = NewObj(0).V;
lenI_19 = ((V)((-1D)));
f0_20 = Fn((V _self159, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {

return default;
}, 0, "", false);
qc_22 = NewObj(0).V;
qone_23 = NewObj(0).V;
qcls_24 = NewObj(0).V;
HOP_25 = GetC(GetC(GV("Object", ref _ic154[16]), "prototype", ref _ic154[17]), "hasOwnProperty", ref _ic154[18]);
SetC(G_8, "__yard", Lit(ref _sh[12], _ln[12], Fn((V _self166, int _argc167, V id_173, V key_174, V lite_175, V _a172, V[] _rest168) => {
MC[] _mc197 = _mc;
IC[] _ic187 = _ic;
V y_176 = default;
V g_177 = default;
V lk_178 = default;
V own_179 = default;
V ln_180 = default;
V j_181 = default;
V SQ_182 = default;
V c_183 = default;
V picks_184 = default;
V i_185 = default;
V hub0_186 = default;
Call(hook_32, V.Undef);
y_176 = Call(Y_21, V.Undef);
if ((!(Truthy(y_176)) || !(Truthy(GetC(y_176, "mount", ref _ic187[19]))))) {
return (false ? V.True : V.False);
}
SetC(y_176, "camLite", (!SEq(lite_175, (false ? V.True : V.False)) ? V.True : V.False), ref _ic187[20]);
g_177 = GetI(InvokeC(GetC(y_176, "GAMES", ref _ic187[22]), "filter", ref _mc197[11], Fn((V _self188, int _argc189, V x_195, V _a192, V _a193, V _a194, V[] _rest190) => {
IC[] _ic196 = _ic;
return (SEq(GetC(x_195, "id", ref _ic196[21]), id_173) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_177))) {
return (false ? V.True : V.False);
}
cur_17 = g_177;
lk_178 = GetK(LOCKS_16, id_173);
if (Truthy((GetC(g_177, "options", ref _ic187[23]) is var _t198 && !Truthy(_t198) ? _t198 : lk_178))) {
own_179 = InvokeC(Object_keys(lk_178), "filter", ref _mc197[13], Fn((V _self199, int _argc200, V k_206, V _a203, V _a204, V _a205, V[] _rest201) => {
MC[] _mc217 = _mc;
IC[] _ic216 = _ic;
return ((!(Truthy(GetK(lk_178, k_206))) ? V.True : V.False) is var _t218 && !Truthy(_t218) ? _t218 : InvokeC(GetC(g_177, "options", ref _ic216[25]), "some", ref _mc217[12], Fn((V _self207, int _argc208, V o_214, V _a211, V _a212, V _a213, V[] _rest209) => {
IC[] _ic215 = _ic;
return (SEq(GetC(o_214, "id", ref _ic215[24]), k_206) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_179))) {
SetC(g_177, "_opt", GetI(own_179, 0), ref _ic187[26]);
}
}
ln_180 = GetK(LENS_18, id_173);
lenI_19 = ((V)((-1D)));
SetC(g_177, "_len", V.Null, ref _ic187[27]);
if (Truthy(ln_180)) {
{
j_181 = ((V)((ToNum(GetLen(ln_180)) - 1D)));
while (true) {
if (!(GeN(j_181, 0D))) break;
if (!(Truthy(GetC(GetK(ln_180, j_181), "lock", ref _ic187[28])))) {
lenI_19 = j_181;
SetC(g_177, "_len", GetC(GetK(ln_180, j_181), "len", ref _ic187[29]), ref _ic187[30]);
break;
}
PostInc(ref j_181, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic187[31]), "createElement", ref _mc197[14], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic187[32]);
InvokeC(GetC(GV("document", ref _ic187[33]), "body", ref _ic187[34]), "appendChild", ref _mc197[15], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_176, "mount", ref _mc197[16], root_10);
SQ_182 = GetC(G_8, "SquishSquad", ref _ic187[35]);
c_183 = (Truthy((SQ_182 is var _t230 && !Truthy(_t230) ? _t230 : GetC(SQ_182, "ROSTER", ref _ic187[38]))) ? GetI(InvokeC(GetC(SQ_182, "ROSTER", ref _ic187[37]), "filter", ref _mc197[17], Fn((V _self220, int _argc221, V x_227, V _a224, V _a225, V _a226, V[] _rest222) => {
IC[] _ic228 = _ic;
return (x_227 is var _t229 && !Truthy(_t229) ? _t229 : (SEq(GetC(x_227, "key", ref _ic228[36]), key_174) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_183)) {
picks_184 = InvokeC(root_10, "querySelectorAll", ref _mc197[18], ((V)(".yg-pick")));
{
i_185 = ((V)(0D));
while (true) {
if (!(Lt(i_185, GetLen(picks_184)))) break;
if (SEq(GetC(GetK(picks_184, i_185), "title", ref _ic187[39]), GetC(c_183, "name", ref _ic187[40]))) {
InvokeC(GetK(picks_184, i_185), "dispatchEvent", ref _mc197[19], Call(ev_28, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_185, 1D);
}
}
}
hub0_186 = GetC(app_11, "hub", ref _ic187[41]);
SetC(app_11, "hub", Fn((V _self232, int _argc233, V _a235, V _a236, V _a237, V _a238, V[] _rest234) => {
Call(hub0_186, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic187[42]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc197[20], g_177);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self239, int _argc240, V _a242, V _a243, V _a244, V _a245, V[] _rest241) => {
MC[] _mc247 = _mc;
if (Truthy((app_11 is var _t246 && !Truthy(_t246) ? _t246 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc247[21]);
} catch (System.Exception _ex248) {
V e_249 = default;
e_249 = Caught(_ex248);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self250, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self257, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
IC[] _ic265 = _ic;
V st_264 = default;
st_264 = Call(q_27, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_264) ? GetC(st_264, "childNodes", ref _ic265[43]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self266, int _argc267, V h_273, V _a270, V _a271, V _a272, V[] _rest268) => {
MC[] _mc279 = _mc;
IC[] _ic277 = _ic;
V s_274 = default;
V m_275 = default;
V o_276 = default;
s_274 = GetC(h_273, "style", ref _ic277[44]);
m_275 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc279[22], (GetC(s_274, "transform", ref _ic277[45]) is var _t278 && Truthy(_t278) ? _t278 : ((V)(""))));
o_276 = InvokeC((GetC(s_274, "transformOrigin", ref _ic277[46]) is var _t280 && Truthy(_t280) ? _t280 : ((V)("50% 93%"))), "split", ref _mc279[23], ((V)(" ")));
return Arr(Call(pc_33, V.Undef, GetC(s_274, "left", ref _ic277[47])), Call(pc_33, V.Undef, GetC(s_274, "top", ref _ic277[48])), Call(pc_33, V.Undef, GetC(s_274, "width", ref _ic277[49])), Call(pc_33, V.Undef, GetC(s_274, "height", ref _ic277[50])), ((V)((Truthy(m_275) ? ToNum(GetI(m_275, 1)) : 0D))), Call(pc_33, V.Undef, GetI(o_276, 0)), Call(pc_33, V.Undef, GetI(o_276, 1)), (((V)(ToNum(GetC(s_274, "zIndex", ref _ic277[51])))) is var _t281 && Truthy(_t281) ? _t281 : ((V)(0D))), ((V)((SEqS(GetC(s_274, "visibility", ref _ic277[52]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_274, "display", ref _ic277[53]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self282, int _argc283, V el_289, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc301 = _mc;
IC[] _ic298 = _ic;
V s_290 = default;
V t_291 = default;
V op_292 = default;
V no_293 = default;
V tx_294 = default;
V ty_295 = default;
V sc_296 = default;
V o_297 = default;
s_290 = GetC(el_289, "style", ref _ic298[54]);
t_291 = (GetC(s_290, "transform", ref _ic298[55]) is var _t299 && Truthy(_t299) ? _t299 : ((V)("")));
op_292 = GetC(s_290, "opacity", ref _ic298[56]);
no_293 = ((SEqS(op_292, "") || op_292.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_291)) ? V.True : V.False) is var _t300 && !Truthy(_t300) ? _t300 : no_293))) {
return ((V)(0D));
}
tx_294 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc301[24], t_291);
ty_295 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc301[25], t_291);
sc_296 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc301[26], t_291);
o_297 = InvokeC((GetC(s_290, "transformOrigin", ref _ic298[57]) is var _t302 && Truthy(_t302) ? _t302 : ((V)("50% 50%"))), "split", ref _mc301[27], ((V)(" ")));
return Arr(((V)((Truthy(tx_294) ? ToNum(GetI(tx_294, 1)) : 0D))), ((V)((Truthy(ty_295) ? ToNum(GetI(ty_295, 1)) : 0D))), ((V)((Truthy(sc_296) ? ToNum(GetI(sc_296, 1)) : 1D))), Call(pc_33, V.Undef, GetI(o_297, 0)), Call(pc_33, V.Undef, (GetI(o_297, 1) is var _t303 && Truthy(_t303) ? _t303 : ((V)("50%")))), ((V)((Truthy(no_293) ? 1D : ToNum(op_292)))));
return default;
}, 1, "layer", false), Fn((V _self304, int _argc305, V _a307, V _a308, V _a309, V _a310, V[] _rest306) => {
MC[] _mc356 = _mc;
IC[] _ic355 = _ic;
V y_311 = default;
V o_312 = default;
V ov_313 = default;
V oc_314 = default;
V tm_315 = default;
V scE_316 = default;
V hh_317 = default;
V ha_318 = default;
V hud_319 = default;
V i_320 = default;
V e_321 = default;
V spans_322 = default;
V kids_323 = default;
V j_324 = default;
V bs_325 = default;
V btns_326 = default;
V b_327 = default;
V ic_328 = default;
V bl_329 = default;
V pb_330 = default;
V pk_331 = default;
V pi_332 = default;
V tl_333 = default;
V t_334 = default;
V te_335 = default;
V sh_336 = default;
V how_337 = default;
V li_338 = default;
V opts_339 = default;
V ob_340 = default;
V k_341 = default;
V lk2_342 = default;
V og_343 = default;
V p_344 = default;
V lens_345 = default;
V ln2_346 = default;
V m_347 = default;
V rc_348 = default;
V st_349 = default;
V bt_350 = default;
V labels_351 = default;
V r_352 = default;
V te2_353 = default;
V svgT_354 = default;
y_311 = Call(Y_21, V.Undef);
o_312 = Lit(ref _sh[1], _ln[1], GetC(y_311, "W", ref _ic355[58]), GetC(y_311, "H", ref _ic355[59]));
ov_313 = Call(q_27, V.Undef, ((V)(".yg-ov")));
oc_314 = (Truthy(ov_313) ? GetC(ov_313, "className", ref _ic355[60]) : ((V)("")));
SetC(o_312, "phase", ((V)((GeN(InvokeC(oc_314, "indexOf", ref _mc356[30], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_314, "indexOf", ref _mc356[29], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_313, "querySelector", ref _mc356[28], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic355[61]);
tm_315 = Call(q_27, V.Undef, ((V)(".yg-time")));
scE_316 = Call(q_27, V.Undef, ((V)(".yg-score")));
SetC(o_312, "ttl", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-ttl")))), ref _ic355[62]);
SetC(o_312, "score", (Truthy((scE_316 is var _t357 && !Truthy(_t357) ? _t357 : (SEqS(GetC(GetC(scE_316, "style", ref _ic355[63]), "display", ref _ic355[64]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_29, V.Undef, scE_316)), ref _ic355[65]);
SetC(o_312, "time", (Truthy((tm_315 is var _t358 && !Truthy(_t358) ? _t358 : (!SEqS(GetC(GetC(tm_315, "style", ref _ic355[66]), "display", ref _ic355[67]), "none") ? V.True : V.False))) ? Call(txt_29, V.Undef, tm_315) : ((V)(""))), ref _ic355[68]);
SetC(o_312, "hurry", Call(cls_31, V.Undef, tm_315, ((V)("yg-hurry"))), ref _ic355[69]);
SetC(o_312, "hint", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-hint")))), ref _ic355[70]);
hh_317 = Call(q_27, V.Undef, ((V)(".yg-hud")));
ha_318 = (Truthy(hh_317) ? InvokeC(hh_317, "getAttribute", ref _mc356[31], ((V)("data-hearts"))) : V.Null);
SetC(o_312, "hearts", ((V)(((ha_318.IsNullish || SEqS(ha_318, "")) ? (-1D) : ToNum(ha_318)))), ref _ic355[71]);
SetC(o_312, "icon", (Truthy(tm_315) ? (InvokeC(tm_315, "getAttribute", ref _mc356[32], ((V)("data-icon"))) is var _t359 && Truthy(_t359) ? _t359 : ((V)(""))) : ((V)(""))), ref _ic355[72]);
SetC(o_312, "extra", Arr(), ref _ic355[73]);
hud_319 = Call(q_27, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_319)) {
{
i_320 = ((V)(0D));
while (true) {
if (!(Lt(i_320, GetLen(GetC(hud_319, "childNodes", ref _ic355[74]))))) break;
e_321 = GetK(GetC(hud_319, "childNodes", ref _ic355[75]), i_320);
if (Truthy((((!(Truthy(GetC(e_321, "classList", ref _ic355[76]))) ? V.True : V.False) is var _t361 && Truthy(_t361) ? _t361 : Call(cls_31, V.Undef, e_321, ((V)("yg-top")))) is var _t362 && Truthy(_t362) ? _t362 : Call(cls_31, V.Undef, e_321, ((V)("yg-hint")))))) {
goto _cont360;
}
if (Truthy(Call(cls_31, V.Undef, e_321, ((V)("yg-pill"))))) {
spans_322 = Arr();
kids_323 = GetC(e_321, "childNodes", ref _ic355[77]);
{
j_324 = ((V)(0D));
while (true) {
if (!(Lt(j_324, GetLen(kids_323)))) break;
if (SEqN(GetC(GetK(kids_323, j_324), "nodeType", ref _ic355[78]), 1D)) {
PushC(spans_322, ref _mc356[33], Arr(GetC(GetK(kids_323, j_324), "textContent", ref _ic355[79]), (GetC(GetC(GetK(kids_323, j_324), "style", ref _ic355[80]), "color", ref _ic355[81]) is var _t364 && Truthy(_t364) ? _t364 : ((V)("")))));
}
PostInc(ref j_324, 1D);
}
}
PushC(GetC(o_312, "extra", ref _ic355[85]), ref _mc356[34], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_321, "style", ref _ic355[82]), "cssText", ref _ic355[83]), GetC(e_321, "textContent", ref _ic355[84]), spans_322));
} else {
bs_325 = Arr();
btns_326 = InvokeC(e_321, "querySelectorAll", ref _mc356[35], ((V)("button")));
{
b_327 = ((V)(0D));
while (true) {
if (!(Lt(b_327, GetLen(btns_326)))) break;
ic_328 = InvokeC(GetK(btns_326, b_327), "querySelector", ref _mc356[36], ((V)("svg")));
bl_329 = GetIdx(GetC(GetK(btns_326, b_327), "childNodes", ref _ic355[86]), (ToNum(GetLen(GetC(GetK(btns_326, b_327), "childNodes", ref _ic355[87]))) - 1D));
PushC(bs_325, ref _mc356[37], Lit(ref _sh[3], _ln[3], (Truthy(bl_329) ? GetC(bl_329, "textContent", ref _ic355[88]) : ((V)(""))), GetC(GetC(GetK(btns_326, b_327), "style", ref _ic355[89]), "color", ref _ic355[90]), GetC(GetC(GetK(btns_326, b_327), "style", ref _ic355[91]), "cssText", ref _ic355[92]), (Truthy(ic_328) ? GetC(ic_328, "outerHTML", ref _ic355[93]) : ((V)("")))));
PostInc(ref b_327, 1D);
}
}
PushC(GetC(o_312, "extra", ref _ic355[96]), ref _mc356[38], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_321, "style", ref _ic355[94]), "cssText", ref _ic355[95]), bs_325));
}
_cont360: ;
PostInc(ref i_320, 1D);
}
}
}
SetC(o_312, "pad", Arr(), ref _ic355[97]);
pb_330 = Call(padBtns_30, V.Undef);
{
pk_331 = ((V)(0D));
while (true) {
if (!(Lt(pk_331, GetLen(pb_330)))) break;
pi_332 = InvokeC(GetK(pb_330, pk_331), "querySelector", ref _mc356[39], ((V)("svg")));
PushC(GetC(o_312, "pad", ref _ic355[101]), ref _mc356[41], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX5, "(^|;)\\s*right\\s*:", ""), "test", ref _mc356[40], GetC(GetC(GetK(pb_330, pk_331), "style", ref _ic355[98]), "cssText", ref _ic355[99]))) ? 1D : 0D))), (Truthy(pi_332) ? GetC(pi_332, "outerHTML", ref _ic355[100]) : ((V)("")))));
PostInc(ref pk_331, 1D);
}
}
SetC(o_312, "toasts", Arr(), ref _ic355[102]);
tl_333 = Call(q_27, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_333)) {
{
t_334 = ((V)(0D));
while (true) {
if (!(Lt(t_334, GetLen(GetC(tl_333, "childNodes", ref _ic355[103]))))) break;
te_335 = GetK(GetC(tl_333, "childNodes", ref _ic355[104]), t_334);
if (!(Truthy(GetC(te_335, "__tid", ref _ic355[105])))) {
SetC(te_335, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic355[106]);
}
PushC(GetC(o_312, "toasts", ref _ic355[115]), ref _mc356[42], Lit(ref _sh[6], _ln[6], GetC(te_335, "__tid", ref _ic355[107]), GetC(te_335, "textContent", ref _ic355[108]), Call(pc_33, V.Undef, GetC(GetC(te_335, "style", ref _ic355[109]), "left", ref _ic355[110])), Call(pc_33, V.Undef, GetC(GetC(te_335, "style", ref _ic355[111]), "top", ref _ic355[112])), (GetC(GetC(te_335, "style", ref _ic355[113]), "color", ref _ic355[114]) is var _t368 && Truthy(_t368) ? _t368 : ((V)("#ffffff"))), Call(cls_31, V.Undef, te_335, ((V)("yg-big")))));
PostInc(ref t_334, 1D);
}
}
}
if (SEqS(GetC(o_312, "phase", ref _ic355[116]), "intro")) {
sh_336 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
how_337 = Arr();
li_338 = (Truthy(sh_336) ? InvokeC(sh_336, "querySelectorAll", ref _mc356[43], ((V)(".yg-how li"))) : Arr());
opts_339 = Arr();
ob_340 = (Truthy(sh_336) ? InvokeC(sh_336, "querySelectorAll", ref _mc356[44], ((V)(".yg-opt"))) : Arr());
{
k_341 = ((V)(0D));
while (true) {
if (!(Lt(k_341, GetLen(li_338)))) break;
PushC(how_337, ref _mc356[45], GetC(GetK(li_338, k_341), "textContent", ref _ic355[117]));
PostInc(ref k_341, 1D);
}
}
lk2_342 = (cur_17 is var _t370 && !Truthy(_t370) ? _t370 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic355[118])));
og_343 = (Truthy((cur_17 is var _t371 && !Truthy(_t371) ? _t371 : GetC(cur_17, "options", ref _ic355[120]))) ? GetC(cur_17, "options", ref _ic355[119]) : Arr());
{
p_344 = ((V)(0D));
while (true) {
if (!(Lt(p_344, GetLen(ob_340)))) break;
PushC(opts_339, ref _mc356[46], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_340, p_344), "textContent", ref _ic355[121]), Call(cls_31, V.Undef, GetK(ob_340, p_344), ((V)("on"))), (((lk2_342 is var _t373 && !Truthy(_t373) ? _t373 : GetK(og_343, p_344)) is var _t374 && !Truthy(_t374) ? _t374 : GetK(lk2_342, GetC(GetK(og_343, p_344), "id", ref _ic355[122]))) is var _t375 && Truthy(_t375) ? _t375 : ((V)("")))));
PostInc(ref p_344, 1D);
}
}
lens_345 = Arr();
ln2_346 = (cur_17 is var _t376 && !Truthy(_t376) ? _t376 : GetK(LENS_18, GetC(cur_17, "id", ref _ic355[123])));
if (Truthy(ln2_346)) {
{
m_347 = ((V)(0D));
while (true) {
if (!(Lt(m_347, GetLen(ln2_346)))) break;
PushC(lens_345, ref _mc356[47], Lit(ref _sh[8], _ln[8], GetC(GetK(ln2_346, m_347), "label", ref _ic355[124]), (SEq(m_347, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_346, m_347), "lock", ref _ic355[125]) is var _t378 && Truthy(_t378) ? _t378 : ((V)("")))));
PostInc(ref m_347, 1D);
}
}
}
SetC(o_312, "intro", Lit(ref _sh[9], _ln[9], how_337, opts_339, lens_345, Call(txt_29, V.Undef, (Truthy(sh_336) ? InvokeC(sh_336, "querySelector", ref _mc356[48], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_313, "style", ref _ic355[127]), "getPropertyValue", ref _ic355[128])) ? InvokeC(GetC(ov_313, "style", ref _ic355[126]), "getPropertyValue", ref _mc356[49], ((V)("--gc"))) : ((V)("")))), ref _ic355[129]);
} else {
if (SEqS(GetC(o_312, "phase", ref _ic355[130]), "result")) {
rc_348 = Call(q_27, V.Undef, ((V)(".yg-res")));
st_349 = (Truthy(rc_348) ? (Truthy(InvokeC(rc_348, "querySelector", ref _mc356[51], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_348, "querySelectorAll", ref _mc356[50], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_350 = (Truthy(rc_348) ? InvokeC(rc_348, "querySelectorAll", ref _mc356[52], ((V)(".yg-btn"))) : Arr());
labels_351 = Arr();
{
r_352 = ((V)(0D));
while (true) {
if (!(Lt(r_352, GetLen(bt_350)))) break;
PushC(labels_351, ref _mc356[53], GetC(GetK(bt_350, r_352), "textContent", ref _ic355[131]));
PostInc(ref r_352, 1D);
}
}
te2_353 = Call(q_27, V.Undef, ((V)(".yg-res-t")));
svgT_354 = (te2_353 is var _t380 && !Truthy(_t380) ? _t380 : InvokeC(te2_353, "querySelector", ref _mc356[54], ((V)("svg"))));
SetC(o_312, "result", Lit(ref _sh[10], _ln[10], (Truthy(svgT_354) ? InvokeC(svgT_354, "getAttribute", ref _mc356[55], ((V)("aria-label"))) : Call(txt_29, V.Undef, te2_353)), st_349, Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-score")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-sub")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-coins")))), labels_351), ref _ic355[132]);
}
}
return InvokeC(GV("JSON", ref _ic355[133]), "stringify", ref _mc356[56], o_312);
return default;
}, 0, "ui", false), Fn((V _self381, int _argc382, V what_388, V i_389, V _a386, V _a387, V[] _rest383) => {
MC[] _mc395 = _mc;
V sh_390 = default;
V s2_391 = default;
V r2_392 = default;
V hud_393 = default;
V all_394 = default;
if (SEqS(what_388, "play")) {
sh_390 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_390) ? InvokeC(sh_390, "querySelector", ref _mc395[57], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_388, "iback")) {
return Call(q_27, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_388, "back")) {
return Call(q_27, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_388, "opt")) {
s2_391 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_391) ? InvokeC(s2_391, "querySelectorAll", ref _mc395[58], ((V)(".yg-opt"))) : Arr()), i_389) is var _t396 && Truthy(_t396) ? _t396 : V.Null);
}
if (SEqS(what_388, "res")) {
r2_392 = Call(q_27, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_392) ? InvokeC(r2_392, "querySelectorAll", ref _mc395[59], ((V)(".yg-btn"))) : Arr()), i_389) is var _t397 && Truthy(_t397) ? _t397 : V.Null);
}
if (SEqS(what_388, "btn")) {
hud_393 = Call(q_27, V.Undef, ((V)(".yg-hud")));
all_394 = (Truthy(hud_393) ? InvokeC(hud_393, "querySelectorAll", ref _mc395[60], ((V)("button"))) : Arr());
return (GetK(all_394, i_389) is var _t398 && Truthy(_t398) ? _t398 : V.Null);
}
if (SEqS(what_388, "pad")) {
return (GetK(Call(padBtns_30, V.Undef), i_389) is var _t399 && Truthy(_t399) ? _t399 : V.Null);
}
if (SEqS(what_388, "art")) {
return Call(q_27, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self400, int _argc401, V el_407, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc408 = _mc;
if (Truthy(el_407)) {
InvokeC(el_407, "dispatchEvent", ref _mc408[61], Call(ev_28, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self409, int _argc410, V el_416, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc417 = _mc;
if (Truthy(el_416)) {
InvokeC(el_416, "dispatchEvent", ref _mc417[62], Call(ev_28, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self418, int _argc419, V type_425, V x_426, V y_427, V _a424, V[] _rest420) => {
MC[] _mc430 = _mc;
IC[] _ic429 = _ic;
V inp_428 = default;
inp_428 = Call(q_27, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_428))) {
return default;
}
SetC(inp_428, "__rect", Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic429[134]), GetC(Call(Y_21, V.Undef), "H", ref _ic429[135])), ref _ic429[136]);
InvokeC(inp_428, "dispatchEvent", ref _mc430[63], Call(ev_28, V.Undef, type_425, x_426, y_427));
return default;
}, 3, "pointer", false), Fn((V _self431, int _argc432, V _a434, V _a435, V _a436, V _a437, V[] _rest433) => {
V s_438 = default;
s_438 = sfx_13;
sfx_13 = Arr();
return s_438;
return default;
}, 0, "sfx", false), Fn((V _self439, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
MC[] _mc447 = _mc;
IC[] _ic446 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic446[137]), "getItem", ref _mc447[64], ((V)("yardgames.v1")));
} catch (System.Exception _ex448) {
V e_449 = default;
e_449 = Caught(_ex448);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self450, int _argc451, V json_457, V _a454, V _a455, V _a456, V[] _rest452) => {
MC[] _mc459 = _mc;
IC[] _ic458 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic458[138]), "parse", ref _mc459[65], json_457) is var _t460 && Truthy(_t460) ? _t460 : NewObj(0).V);
} catch (System.Exception _ex461) {
V e_462 = default;
e_462 = Caught(_ex461);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self463, int _argc464, V json_470, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc472 = _mc;
IC[] _ic471 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic471[139]), "parse", ref _mc472[66], json_470) is var _t473 && Truthy(_t473) ? _t473 : NewObj(0).V);
} catch (System.Exception _ex474) {
V e_475 = default;
e_475 = Caught(_ex474);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self476, int _argc477, V i_483, V _a480, V _a481, V _a482, V[] _rest478) => {
IC[] _ic485 = _ic;
V ln_484 = default;
ln_484 = (cur_17 is var _t486 && !Truthy(_t486) ? _t486 : GetK(LENS_18, GetC(cur_17, "id", ref _ic485[140])));
if (Truthy((((!(Truthy(ln_484)) || !(Truthy(GetK(ln_484, i_483)))) ? V.True : V.False) is var _t487 && Truthy(_t487) ? _t487 : GetC(GetK(ln_484, i_483), "lock", ref _ic485[141])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_483;
SetC(cur_17, "_len", GetC(GetK(ln_484, i_483), "len", ref _ic485[142]), ref _ic485[143]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic154[144]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic154[145]) is var _t488 && Truthy(_t488) ? _t488 : NewObj(0).V), ref _ic154[146]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
