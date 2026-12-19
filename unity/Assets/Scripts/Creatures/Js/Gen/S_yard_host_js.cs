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
_ic = NewIC(157);
_mc = NewMC(72);
_sh = new Shape[16];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "cssText" },
new string[] { "style" },
new string[] { "key", "host", "play", "destroy" },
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
MC[] _mc202 = _mc;
IC[] _ic201 = _ic;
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
V qo_28 = default;
V ev_29 = default;
V txt_30 = default;
V padBtns_31 = default;
V cls_32 = default;
V hook_33 = default;
V pc_34 = default;
Y_21 = Fn((V _self35, int _argc36, V _a38, V _a39, V _a40, V _a41, V[] _rest37) => {
IC[] _ic42 = _ic;
return GetC(G_8, "YardGames", ref _ic42[0]);
return default;
}, 0, "Y", false);
under_26 = Fn((V _self43, int _argc44, V e_50, V _a47, V _a48, V _a49, V[] _rest45) => {
IC[] _ic53 = _ic;
V p_51 = default;
{
p_51 = e_50;
while (true) {
if (!(Truthy(p_51))) break;
if (SEq(p_51, root_10)) {
return (true ? V.True : V.False);
}
p_51 = GetC(p_51, "parentNode", ref _ic53[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_27 = Fn((V _self54, int _argc55, V sel_61, V _a58, V _a59, V _a60, V[] _rest56) => {
MC[] _mc64 = _mc;
IC[] _ic66 = _ic;
V one_62 = default;
V e_63 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
if (!(Truthy(InvokeC(HOP_25, "call", ref _mc64[0], qone_23, sel_61)))) {
SetK(qone_23, sel_61, InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc64[1], sel_61));
SetK(qcls_24, sel_61, InvokeC(sel_61, "slice", ref _mc64[2], ((V)(1D))));
}
one_62 = GetK(qone_23, sel_61);
e_63 = (Truthy(one_62) ? GetK(qc_22, sel_61) : V.Null);
if (Truthy(((e_63 is var _t65 && !Truthy(_t65) ? _t65 : Call(under_26, V.Undef, e_63)) is var _t67 && !Truthy(_t67) ? _t67 : InvokeC(GetC(e_63, "classList", ref _ic66[2]), "contains", ref _mc64[3], GetK(qcls_24, sel_61))))) {
return e_63;
}
e_63 = InvokeC(root_10, "querySelector", ref _mc64[4], sel_61);
if (Truthy(one_62)) {
SetK(qc_22, sel_61, e_63);
}
return e_63;
return default;
}, 1, "q", false);
qo_28 = Fn((V _self68, int _argc69, V sel_75, V _a72, V _a73, V _a74, V[] _rest70) => {
MC[] _mc79 = _mc;
IC[] _ic80 = _ic;
V e_76 = default;
V ov_77 = default;
e_76 = GetK(qc_22, sel_75);
if (Truthy(((e_76 is var _t78 && !Truthy(_t78) ? _t78 : Call(under_26, V.Undef, e_76)) is var _t81 && !Truthy(_t81) ? _t81 : InvokeC(GetC(e_76, "classList", ref _ic80[3]), "contains", ref _mc79[6], InvokeC(sel_75, "slice", ref _mc79[5], ((V)(1D))))))) {
return e_76;
}
ov_77 = Call(q_27, V.Undef, ((V)(".yg-ov")));
e_76 = (Truthy(ov_77) ? InvokeC(ov_77, "querySelector", ref _mc79[7], sel_75) : V.Null);
SetK(qc_22, sel_75, e_76);
return e_76;
return default;
}, 1, "qo", false);
ev_29 = Fn((V _self82, int _argc83, V type_89, V x_90, V y_91, V _a88, V[] _rest84) => {
return Lit(ref _sh[0], _ln[0], type_89, (x_90 is var _t92 && Truthy(_t92) ? _t92 : ((V)(0D))), (y_91 is var _t93 && Truthy(_t93) ? _t93 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_20, f0_20);
return default;
}, 3, "ev", false);
txt_30 = Fn((V _self94, int _argc95, V el_101, V _a98, V _a99, V _a100, V[] _rest96) => {
IC[] _ic102 = _ic;
return (Truthy(el_101) ? GetC(el_101, "textContent", ref _ic102[4]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_31 = Fn((V _self103, int _argc104, V _a106, V _a107, V _a108, V _a109, V[] _rest105) => {
MC[] _mc118 = _mc;
IC[] _ic115 = _ic;
V st_110 = default;
V k_111 = default;
V o_112 = default;
V i_113 = default;
V j_114 = default;
st_110 = Call(q_27, V.Undef, ((V)(".yg-stage")));
k_111 = (Truthy(st_110) ? GetC(st_110, "childNodes", ref _ic115[5]) : Arr());
o_112 = Arr();
{
i_113 = ((V)(0D));
while (true) {
if (!(Lt(i_113, GetLen(k_111)))) break;
if (Truthy(Call(cls_32, V.Undef, GetK(k_111, i_113), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_111, i_113), "style", ref _ic115[6]), "display", ref _ic115[7]), "none")) {
return o_112;
}
{
j_114 = ((V)(0D));
while (true) {
if (!(Lt(j_114, GetLen(GetC(GetK(k_111, i_113), "childNodes", ref _ic115[8]))))) break;
if (Truthy(Call(cls_32, V.Undef, GetK(GetC(GetK(k_111, i_113), "childNodes", ref _ic115[9]), j_114), ((V)("ygs-btn"))))) {
PushC(o_112, ref _mc118[8], GetK(GetC(GetK(k_111, i_113), "childNodes", ref _ic115[10]), j_114));
}
PostInc(ref j_114, 1D);
}
}
return o_112;
}
PostInc(ref i_113, 1D);
}
}
return o_112;
return default;
}, 0, "padBtns", false);
cls_32 = Fn((V _self119, int _argc120, V el_126, V c_127, V _a124, V _a125, V[] _rest121) => {
MC[] _mc130 = _mc;
IC[] _ic128 = _ic;
return (!(!(Truthy(((el_126 is var _t129 && !Truthy(_t129) ? _t129 : GetC(el_126, "classList", ref _ic128[11])) is var _t131 && !Truthy(_t131) ? _t131 : InvokeC(GetC(el_126, "classList", ref _ic128[12]), "contains", ref _mc130[9], c_127))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_33 = Fn((V _self132, int _argc133, V _a135, V _a136, V _a137, V _a138, V[] _rest134) => {
MC[] _mc160 = _mc;
IC[] _ic159 = _ic;
V y_139 = default;
V mkC_140 = default;
y_139 = Call(Y_21, V.Undef);
if (Truthy(((!(Truthy(y_139)) ? V.True : V.False) is var _t141 && Truthy(_t141) ? _t141 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_139, "SFX", ref _ic159[14])), "forEach", ref _mc160[11], Fn((V _self142, int _argc143, V k_149, V _a146, V _a147, V _a148, V[] _rest144) => {
IC[] _ic158 = _ic;
SetK(GetC(y_139, "SFX", ref _ic158[13]), k_149, Fn((V _self150, int _argc151, V _a153, V _a154, V _a155, V _a156, V[] _rest152) => {
MC[] _mc157 = _mc;
PushC(sfx_13, ref _mc157[10], k_149);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
mkC_140 = GetC(y_139, "creature", ref _ic159[15]);
SetC(y_139, "creature", Fn((V _self161, int _argc162, V layer_168, V key_169, V o_170, V _a167, V[] _rest163) => {
MC[] _mc174 = _mc;
IC[] _ic172 = _ic;
V c_171 = default;
if (Truthy(((layer_168 is var _t173 && !Truthy(_t173) ? _t173 : GetC(layer_168, "classList", ref _ic172[16])) is var _t175 && !Truthy(_t175) ? _t175 : InvokeC(GetC(layer_168, "classList", ref _ic172[17]), "contains", ref _mc174[12], ((V)("yg-me-st")))))) {
return Lit(ref _sh[3], _ln[3], key_169, Lit(ref _sh[2], _ln[2], Lit(ref _sh[1], _ln[1], ((V)("")))), Fn((V _self176, int _argc177, V _a179, V _a180, V _a181, V _a182, V[] _rest178) => {
return _self176;
return default;
}, 0, "play", false), Fn((V _self183, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {

return default;
}, 0, "destroy", false));
}
c_171 = InvokeC(mkC_140, "call", ref _mc174[13], y_139, layer_168, key_169, o_170);
if (Truthy(((c_171 is var _t190 && !Truthy(_t190) ? _t190 : GetC(c_171, "host", ref _ic172[18])) is var _t191 && !Truthy(_t191) ? _t191 : GetC(c_171, "I", ref _ic172[19])))) {
SetC(GetC(c_171, "host", ref _ic172[21]), "__sqI", GetC(c_171, "I", ref _ic172[20]), ref _ic172[22]);
}
return c_171;
return default;
}, 3, "", false), ref _ic159[23]);
return default;
}, 0, "hook", false);
pc_34 = Fn((V _self192, int _argc193, V v_199, V _a196, V _a197, V _a198, V[] _rest194) => {
V n_200 = default;
n_200 = ((V)(ParseFloat(v_199)));
return (double.IsNaN(ToNum(n_200)) ? ((V)(0D)) : n_200);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic201[24]) is var _t203 && !Truthy(_t203) ? _t203 : InvokeC(G_8, "__readFile", ref _mc202[14], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic201[25]), "setItem", ref _mc202[15], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex204) {
V e_205 = default;
e_205 = Caught(_ex204);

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
f0_20 = Fn((V _self206, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {

return default;
}, 0, "", false);
qc_22 = NewObj(0).V;
qone_23 = NewObj(0).V;
qcls_24 = NewObj(0).V;
HOP_25 = GetC(GetC(GV("Object", ref _ic201[26]), "prototype", ref _ic201[27]), "hasOwnProperty", ref _ic201[28]);
SetC(G_8, "__yard", Lit(ref _sh[15], _ln[15], Fn((V _self213, int _argc214, V id_220, V key_221, V lite_222, V _a219, V[] _rest215) => {
MC[] _mc244 = _mc;
IC[] _ic234 = _ic;
V y_223 = default;
V g_224 = default;
V lk_225 = default;
V own_226 = default;
V ln_227 = default;
V j_228 = default;
V SQ_229 = default;
V c_230 = default;
V picks_231 = default;
V i_232 = default;
V hub0_233 = default;
Call(hook_33, V.Undef);
y_223 = Call(Y_21, V.Undef);
if ((!(Truthy(y_223)) || !(Truthy(GetC(y_223, "mount", ref _ic234[29]))))) {
return (false ? V.True : V.False);
}
SetC(y_223, "camLite", (!SEq(lite_222, (false ? V.True : V.False)) ? V.True : V.False), ref _ic234[30]);
g_224 = GetI(InvokeC(GetC(y_223, "GAMES", ref _ic234[32]), "filter", ref _mc244[16], Fn((V _self235, int _argc236, V x_242, V _a239, V _a240, V _a241, V[] _rest237) => {
IC[] _ic243 = _ic;
return (SEq(GetC(x_242, "id", ref _ic243[31]), id_220) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_224))) {
return (false ? V.True : V.False);
}
cur_17 = g_224;
lk_225 = GetK(LOCKS_16, id_220);
if (Truthy((GetC(g_224, "options", ref _ic234[33]) is var _t245 && !Truthy(_t245) ? _t245 : lk_225))) {
own_226 = InvokeC(Object_keys(lk_225), "filter", ref _mc244[18], Fn((V _self246, int _argc247, V k_253, V _a250, V _a251, V _a252, V[] _rest248) => {
MC[] _mc264 = _mc;
IC[] _ic263 = _ic;
return ((!(Truthy(GetK(lk_225, k_253))) ? V.True : V.False) is var _t265 && !Truthy(_t265) ? _t265 : InvokeC(GetC(g_224, "options", ref _ic263[35]), "some", ref _mc264[17], Fn((V _self254, int _argc255, V o_261, V _a258, V _a259, V _a260, V[] _rest256) => {
IC[] _ic262 = _ic;
return (SEq(GetC(o_261, "id", ref _ic262[34]), k_253) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_226))) {
SetC(g_224, "_opt", GetI(own_226, 0), ref _ic234[36]);
}
}
ln_227 = GetK(LENS_18, id_220);
lenI_19 = ((V)((-1D)));
SetC(g_224, "_len", V.Null, ref _ic234[37]);
if (Truthy(ln_227)) {
{
j_228 = ((V)((ToNum(GetLen(ln_227)) - 1D)));
while (true) {
if (!(GeN(j_228, 0D))) break;
if (!(Truthy(GetC(GetK(ln_227, j_228), "lock", ref _ic234[38])))) {
lenI_19 = j_228;
SetC(g_224, "_len", GetC(GetK(ln_227, j_228), "len", ref _ic234[39]), ref _ic234[40]);
break;
}
PostInc(ref j_228, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic234[41]), "createElement", ref _mc244[19], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic234[42]);
InvokeC(GetC(GV("document", ref _ic234[43]), "body", ref _ic234[44]), "appendChild", ref _mc244[20], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_223, "mount", ref _mc244[21], root_10);
SQ_229 = GetC(G_8, "SquishSquad", ref _ic234[45]);
c_230 = (Truthy((SQ_229 is var _t277 && !Truthy(_t277) ? _t277 : GetC(SQ_229, "ROSTER", ref _ic234[48]))) ? GetI(InvokeC(GetC(SQ_229, "ROSTER", ref _ic234[47]), "filter", ref _mc244[22], Fn((V _self267, int _argc268, V x_274, V _a271, V _a272, V _a273, V[] _rest269) => {
IC[] _ic275 = _ic;
return (x_274 is var _t276 && !Truthy(_t276) ? _t276 : (SEq(GetC(x_274, "key", ref _ic275[46]), key_221) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_230)) {
picks_231 = InvokeC(root_10, "querySelectorAll", ref _mc244[23], ((V)(".yg-pick")));
{
i_232 = ((V)(0D));
while (true) {
if (!(Lt(i_232, GetLen(picks_231)))) break;
if (SEq(GetC(GetK(picks_231, i_232), "title", ref _ic234[49]), GetC(c_230, "name", ref _ic234[50]))) {
InvokeC(GetK(picks_231, i_232), "dispatchEvent", ref _mc244[24], Call(ev_29, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_232, 1D);
}
}
}
hub0_233 = GetC(app_11, "hub", ref _ic234[51]);
SetC(app_11, "hub", Fn((V _self279, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
Call(hub0_233, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic234[52]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc244[25], g_224);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self286, int _argc287, V _a289, V _a290, V _a291, V _a292, V[] _rest288) => {
MC[] _mc294 = _mc;
if (Truthy((app_11 is var _t293 && !Truthy(_t293) ? _t293 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc294[26]);
} catch (System.Exception _ex295) {
V e_296 = default;
e_296 = Caught(_ex295);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self297, int _argc298, V _a300, V _a301, V _a302, V _a303, V[] _rest299) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self304, int _argc305, V _a307, V _a308, V _a309, V _a310, V[] _rest306) => {
IC[] _ic312 = _ic;
V st_311 = default;
st_311 = Call(q_27, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_311) ? GetC(st_311, "childNodes", ref _ic312[53]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self313, int _argc314, V h_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc326 = _mc;
IC[] _ic324 = _ic;
V s_321 = default;
V m_322 = default;
V o_323 = default;
s_321 = GetC(h_320, "style", ref _ic324[54]);
m_322 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc326[27], (GetC(s_321, "transform", ref _ic324[55]) is var _t325 && Truthy(_t325) ? _t325 : ((V)(""))));
o_323 = InvokeC((GetC(s_321, "transformOrigin", ref _ic324[56]) is var _t327 && Truthy(_t327) ? _t327 : ((V)("50% 93%"))), "split", ref _mc326[28], ((V)(" ")));
return Arr(Call(pc_34, V.Undef, GetC(s_321, "left", ref _ic324[57])), Call(pc_34, V.Undef, GetC(s_321, "top", ref _ic324[58])), Call(pc_34, V.Undef, GetC(s_321, "width", ref _ic324[59])), Call(pc_34, V.Undef, GetC(s_321, "height", ref _ic324[60])), ((V)((Truthy(m_322) ? ToNum(GetI(m_322, 1)) : 0D))), Call(pc_34, V.Undef, GetI(o_323, 0)), Call(pc_34, V.Undef, GetI(o_323, 1)), (((V)(ToNum(GetC(s_321, "zIndex", ref _ic324[61])))) is var _t328 && Truthy(_t328) ? _t328 : ((V)(0D))), ((V)((SEqS(GetC(s_321, "visibility", ref _ic324[62]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_321, "display", ref _ic324[63]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self329, int _argc330, V el_336, V _a333, V _a334, V _a335, V[] _rest331) => {
MC[] _mc348 = _mc;
IC[] _ic345 = _ic;
V s_337 = default;
V t_338 = default;
V op_339 = default;
V no_340 = default;
V tx_341 = default;
V ty_342 = default;
V sc_343 = default;
V o_344 = default;
s_337 = GetC(el_336, "style", ref _ic345[64]);
t_338 = (GetC(s_337, "transform", ref _ic345[65]) is var _t346 && Truthy(_t346) ? _t346 : ((V)("")));
op_339 = GetC(s_337, "opacity", ref _ic345[66]);
no_340 = ((SEqS(op_339, "") || op_339.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_338)) ? V.True : V.False) is var _t347 && !Truthy(_t347) ? _t347 : no_340))) {
return ((V)(0D));
}
tx_341 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc348[29], t_338);
ty_342 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc348[30], t_338);
sc_343 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc348[31], t_338);
o_344 = InvokeC((GetC(s_337, "transformOrigin", ref _ic345[67]) is var _t349 && Truthy(_t349) ? _t349 : ((V)("50% 50%"))), "split", ref _mc348[32], ((V)(" ")));
return Arr(((V)((Truthy(tx_341) ? ToNum(GetI(tx_341, 1)) : 0D))), ((V)((Truthy(ty_342) ? ToNum(GetI(ty_342, 1)) : 0D))), ((V)((Truthy(sc_343) ? ToNum(GetI(sc_343, 1)) : 1D))), Call(pc_34, V.Undef, GetI(o_344, 0)), Call(pc_34, V.Undef, (GetI(o_344, 1) is var _t350 && Truthy(_t350) ? _t350 : ((V)("50%")))), ((V)((Truthy(no_340) ? 1D : ToNum(op_339)))));
return default;
}, 1, "layer", false), Fn((V _self351, int _argc352, V _a354, V _a355, V _a356, V _a357, V[] _rest353) => {
MC[] _mc403 = _mc;
IC[] _ic402 = _ic;
V y_358 = default;
V o_359 = default;
V ov_360 = default;
V oc_361 = default;
V tm_362 = default;
V scE_363 = default;
V hh_364 = default;
V ha_365 = default;
V hud_366 = default;
V i_367 = default;
V e_368 = default;
V spans_369 = default;
V kids_370 = default;
V j_371 = default;
V bs_372 = default;
V btns_373 = default;
V b_374 = default;
V ic_375 = default;
V bl_376 = default;
V pb_377 = default;
V pk_378 = default;
V pi_379 = default;
V tl_380 = default;
V t_381 = default;
V te_382 = default;
V sh_383 = default;
V how_384 = default;
V li_385 = default;
V opts_386 = default;
V ob_387 = default;
V k_388 = default;
V lk2_389 = default;
V og_390 = default;
V p_391 = default;
V lens_392 = default;
V ln2_393 = default;
V m_394 = default;
V rc_395 = default;
V st_396 = default;
V bt_397 = default;
V labels_398 = default;
V r_399 = default;
V te2_400 = default;
V svgT_401 = default;
y_358 = Call(Y_21, V.Undef);
o_359 = Lit(ref _sh[4], _ln[4], GetC(y_358, "W", ref _ic402[68]), GetC(y_358, "H", ref _ic402[69]));
ov_360 = Call(q_27, V.Undef, ((V)(".yg-ov")));
oc_361 = (Truthy(ov_360) ? GetC(ov_360, "className", ref _ic402[70]) : ((V)("")));
SetC(o_359, "phase", ((V)((GeN(InvokeC(oc_361, "indexOf", ref _mc403[35], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_361, "indexOf", ref _mc403[34], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_360, "querySelector", ref _mc403[33], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic402[71]);
tm_362 = Call(q_27, V.Undef, ((V)(".yg-time")));
scE_363 = Call(q_27, V.Undef, ((V)(".yg-score")));
SetC(o_359, "ttl", Call(txt_30, V.Undef, Call(q_27, V.Undef, ((V)(".yg-ttl")))), ref _ic402[72]);
SetC(o_359, "score", (Truthy((scE_363 is var _t404 && !Truthy(_t404) ? _t404 : (SEqS(GetC(GetC(scE_363, "style", ref _ic402[73]), "display", ref _ic402[74]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_30, V.Undef, scE_363)), ref _ic402[75]);
SetC(o_359, "time", (Truthy((tm_362 is var _t405 && !Truthy(_t405) ? _t405 : (!SEqS(GetC(GetC(tm_362, "style", ref _ic402[76]), "display", ref _ic402[77]), "none") ? V.True : V.False))) ? Call(txt_30, V.Undef, tm_362) : ((V)(""))), ref _ic402[78]);
SetC(o_359, "hurry", Call(cls_32, V.Undef, tm_362, ((V)("yg-hurry"))), ref _ic402[79]);
SetC(o_359, "hint", Call(txt_30, V.Undef, Call(q_27, V.Undef, ((V)(".yg-hint")))), ref _ic402[80]);
hh_364 = Call(q_27, V.Undef, ((V)(".yg-hud")));
ha_365 = (Truthy(hh_364) ? InvokeC(hh_364, "getAttribute", ref _mc403[36], ((V)("data-hearts"))) : V.Null);
SetC(o_359, "hearts", ((V)(((ha_365.IsNullish || SEqS(ha_365, "")) ? (-1D) : ToNum(ha_365)))), ref _ic402[81]);
SetC(o_359, "icon", (Truthy(tm_362) ? (InvokeC(tm_362, "getAttribute", ref _mc403[37], ((V)("data-icon"))) is var _t406 && Truthy(_t406) ? _t406 : ((V)(""))) : ((V)(""))), ref _ic402[82]);
SetC(o_359, "extra", Arr(), ref _ic402[83]);
hud_366 = Call(q_27, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_366)) {
{
i_367 = ((V)(0D));
while (true) {
if (!(Lt(i_367, GetLen(GetC(hud_366, "childNodes", ref _ic402[84]))))) break;
e_368 = GetK(GetC(hud_366, "childNodes", ref _ic402[85]), i_367);
if (Truthy((((!(Truthy(GetC(e_368, "classList", ref _ic402[86]))) ? V.True : V.False) is var _t408 && Truthy(_t408) ? _t408 : Call(cls_32, V.Undef, e_368, ((V)("yg-top")))) is var _t409 && Truthy(_t409) ? _t409 : Call(cls_32, V.Undef, e_368, ((V)("yg-hint")))))) {
goto _cont407;
}
if (Truthy(Call(cls_32, V.Undef, e_368, ((V)("yg-pill"))))) {
spans_369 = Arr();
kids_370 = GetC(e_368, "childNodes", ref _ic402[87]);
{
j_371 = ((V)(0D));
while (true) {
if (!(Lt(j_371, GetLen(kids_370)))) break;
if (SEqN(GetC(GetK(kids_370, j_371), "nodeType", ref _ic402[88]), 1D)) {
PushC(spans_369, ref _mc403[38], Arr(GetC(GetK(kids_370, j_371), "textContent", ref _ic402[89]), (GetC(GetC(GetK(kids_370, j_371), "style", ref _ic402[90]), "color", ref _ic402[91]) is var _t411 && Truthy(_t411) ? _t411 : ((V)("")))));
}
PostInc(ref j_371, 1D);
}
}
PushC(GetC(o_359, "extra", ref _ic402[95]), ref _mc403[39], Lit(ref _sh[5], _ln[5], ((V)("pill")), GetC(GetC(e_368, "style", ref _ic402[92]), "cssText", ref _ic402[93]), GetC(e_368, "textContent", ref _ic402[94]), spans_369));
} else {
bs_372 = Arr();
btns_373 = InvokeC(e_368, "querySelectorAll", ref _mc403[40], ((V)("button")));
{
b_374 = ((V)(0D));
while (true) {
if (!(Lt(b_374, GetLen(btns_373)))) break;
ic_375 = InvokeC(GetK(btns_373, b_374), "querySelector", ref _mc403[41], ((V)("svg")));
bl_376 = GetIdx(GetC(GetK(btns_373, b_374), "childNodes", ref _ic402[96]), (ToNum(GetLen(GetC(GetK(btns_373, b_374), "childNodes", ref _ic402[97]))) - 1D));
PushC(bs_372, ref _mc403[42], Lit(ref _sh[6], _ln[6], (Truthy(bl_376) ? GetC(bl_376, "textContent", ref _ic402[98]) : ((V)(""))), GetC(GetC(GetK(btns_373, b_374), "style", ref _ic402[99]), "color", ref _ic402[100]), GetC(GetC(GetK(btns_373, b_374), "style", ref _ic402[101]), "cssText", ref _ic402[102]), (Truthy(ic_375) ? GetC(ic_375, "outerHTML", ref _ic402[103]) : ((V)("")))));
PostInc(ref b_374, 1D);
}
}
PushC(GetC(o_359, "extra", ref _ic402[106]), ref _mc403[43], Lit(ref _sh[7], _ln[7], ((V)("buttons")), GetC(GetC(e_368, "style", ref _ic402[104]), "cssText", ref _ic402[105]), bs_372));
}
_cont407: ;
PostInc(ref i_367, 1D);
}
}
}
SetC(o_359, "pad", Arr(), ref _ic402[107]);
pb_377 = Call(padBtns_31, V.Undef);
{
pk_378 = ((V)(0D));
while (true) {
if (!(Lt(pk_378, GetLen(pb_377)))) break;
pi_379 = InvokeC(GetK(pb_377, pk_378), "querySelector", ref _mc403[44], ((V)("svg")));
PushC(GetC(o_359, "pad", ref _ic402[111]), ref _mc403[46], Lit(ref _sh[8], _ln[8], ((V)((Truthy(InvokeC(NewRegExp(RX5, "(^|;)\\s*right\\s*:", ""), "test", ref _mc403[45], GetC(GetC(GetK(pb_377, pk_378), "style", ref _ic402[108]), "cssText", ref _ic402[109]))) ? 1D : 0D))), (Truthy(pi_379) ? GetC(pi_379, "outerHTML", ref _ic402[110]) : ((V)("")))));
PostInc(ref pk_378, 1D);
}
}
SetC(o_359, "toasts", Arr(), ref _ic402[112]);
tl_380 = Call(q_27, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_380)) {
{
t_381 = ((V)(0D));
while (true) {
if (!(Lt(t_381, GetLen(GetC(tl_380, "childNodes", ref _ic402[113]))))) break;
te_382 = GetK(GetC(tl_380, "childNodes", ref _ic402[114]), t_381);
if (!(Truthy(GetC(te_382, "__tid", ref _ic402[115])))) {
SetC(te_382, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic402[116]);
}
PushC(GetC(o_359, "toasts", ref _ic402[125]), ref _mc403[47], Lit(ref _sh[9], _ln[9], GetC(te_382, "__tid", ref _ic402[117]), GetC(te_382, "textContent", ref _ic402[118]), Call(pc_34, V.Undef, GetC(GetC(te_382, "style", ref _ic402[119]), "left", ref _ic402[120])), Call(pc_34, V.Undef, GetC(GetC(te_382, "style", ref _ic402[121]), "top", ref _ic402[122])), (GetC(GetC(te_382, "style", ref _ic402[123]), "color", ref _ic402[124]) is var _t415 && Truthy(_t415) ? _t415 : ((V)("#ffffff"))), Call(cls_32, V.Undef, te_382, ((V)("yg-big")))));
PostInc(ref t_381, 1D);
}
}
}
if (SEqS(GetC(o_359, "phase", ref _ic402[126]), "intro")) {
sh_383 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
how_384 = Arr();
li_385 = (Truthy(sh_383) ? InvokeC(sh_383, "querySelectorAll", ref _mc403[48], ((V)(".yg-how li"))) : Arr());
opts_386 = Arr();
ob_387 = (Truthy(sh_383) ? InvokeC(sh_383, "querySelectorAll", ref _mc403[49], ((V)(".yg-opt"))) : Arr());
{
k_388 = ((V)(0D));
while (true) {
if (!(Lt(k_388, GetLen(li_385)))) break;
PushC(how_384, ref _mc403[50], GetC(GetK(li_385, k_388), "textContent", ref _ic402[127]));
PostInc(ref k_388, 1D);
}
}
lk2_389 = (cur_17 is var _t417 && !Truthy(_t417) ? _t417 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic402[128])));
og_390 = (Truthy((cur_17 is var _t418 && !Truthy(_t418) ? _t418 : GetC(cur_17, "options", ref _ic402[130]))) ? GetC(cur_17, "options", ref _ic402[129]) : Arr());
{
p_391 = ((V)(0D));
while (true) {
if (!(Lt(p_391, GetLen(ob_387)))) break;
PushC(opts_386, ref _mc403[51], Lit(ref _sh[10], _ln[10], GetC(GetK(ob_387, p_391), "textContent", ref _ic402[131]), Call(cls_32, V.Undef, GetK(ob_387, p_391), ((V)("on"))), (((lk2_389 is var _t420 && !Truthy(_t420) ? _t420 : GetK(og_390, p_391)) is var _t421 && !Truthy(_t421) ? _t421 : GetK(lk2_389, GetC(GetK(og_390, p_391), "id", ref _ic402[132]))) is var _t422 && Truthy(_t422) ? _t422 : ((V)("")))));
PostInc(ref p_391, 1D);
}
}
lens_392 = Arr();
ln2_393 = (cur_17 is var _t423 && !Truthy(_t423) ? _t423 : GetK(LENS_18, GetC(cur_17, "id", ref _ic402[133])));
if (Truthy(ln2_393)) {
{
m_394 = ((V)(0D));
while (true) {
if (!(Lt(m_394, GetLen(ln2_393)))) break;
PushC(lens_392, ref _mc403[52], Lit(ref _sh[11], _ln[11], GetC(GetK(ln2_393, m_394), "label", ref _ic402[134]), (SEq(m_394, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_393, m_394), "lock", ref _ic402[135]) is var _t425 && Truthy(_t425) ? _t425 : ((V)("")))));
PostInc(ref m_394, 1D);
}
}
}
SetC(o_359, "intro", Lit(ref _sh[12], _ln[12], how_384, opts_386, lens_392, Call(txt_30, V.Undef, (Truthy(sh_383) ? InvokeC(sh_383, "querySelector", ref _mc403[53], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_360, "style", ref _ic402[137]), "getPropertyValue", ref _ic402[138])) ? InvokeC(GetC(ov_360, "style", ref _ic402[136]), "getPropertyValue", ref _mc403[54], ((V)("--gc"))) : ((V)("")))), ref _ic402[139]);
} else {
if (SEqS(GetC(o_359, "phase", ref _ic402[140]), "result")) {
rc_395 = Call(qo_28, V.Undef, ((V)(".yg-res")));
st_396 = (Truthy(rc_395) ? (Truthy(InvokeC(rc_395, "querySelector", ref _mc403[56], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_395, "querySelectorAll", ref _mc403[55], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_397 = (Truthy(rc_395) ? InvokeC(rc_395, "querySelectorAll", ref _mc403[57], ((V)(".yg-btn"))) : Arr());
labels_398 = Arr();
{
r_399 = ((V)(0D));
while (true) {
if (!(Lt(r_399, GetLen(bt_397)))) break;
PushC(labels_398, ref _mc403[58], GetC(GetK(bt_397, r_399), "textContent", ref _ic402[141]));
PostInc(ref r_399, 1D);
}
}
te2_400 = Call(qo_28, V.Undef, ((V)(".yg-res-t")));
svgT_401 = (te2_400 is var _t427 && !Truthy(_t427) ? _t427 : InvokeC(te2_400, "querySelector", ref _mc403[59], ((V)("svg"))));
SetC(o_359, "result", Lit(ref _sh[13], _ln[13], (Truthy(svgT_401) ? InvokeC(svgT_401, "getAttribute", ref _mc403[60], ((V)("aria-label"))) : Call(txt_30, V.Undef, te2_400)), st_396, Call(txt_30, V.Undef, Call(qo_28, V.Undef, ((V)(".yg-res-score")))), Call(txt_30, V.Undef, Call(qo_28, V.Undef, ((V)(".yg-res-sub")))), Call(txt_30, V.Undef, Call(qo_28, V.Undef, ((V)(".yg-res-coins")))), labels_398), ref _ic402[142]);
}
}
return InvokeC(GV("JSON", ref _ic402[143]), "stringify", ref _mc403[61], o_359);
return default;
}, 0, "ui", false), Fn((V _self428, int _argc429, V what_435, V i_436, V _a433, V _a434, V[] _rest430) => {
MC[] _mc442 = _mc;
V sh_437 = default;
V s2_438 = default;
V r2_439 = default;
V hud_440 = default;
V all_441 = default;
if (SEqS(what_435, "play")) {
sh_437 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_437) ? InvokeC(sh_437, "querySelector", ref _mc442[62], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_435, "iback")) {
return Call(q_27, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_435, "back")) {
return Call(q_27, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_435, "opt")) {
s2_438 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_438) ? InvokeC(s2_438, "querySelectorAll", ref _mc442[63], ((V)(".yg-opt"))) : Arr()), i_436) is var _t443 && Truthy(_t443) ? _t443 : V.Null);
}
if (SEqS(what_435, "res")) {
r2_439 = Call(qo_28, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_439) ? InvokeC(r2_439, "querySelectorAll", ref _mc442[64], ((V)(".yg-btn"))) : Arr()), i_436) is var _t444 && Truthy(_t444) ? _t444 : V.Null);
}
if (SEqS(what_435, "btn")) {
hud_440 = Call(q_27, V.Undef, ((V)(".yg-hud")));
all_441 = (Truthy(hud_440) ? InvokeC(hud_440, "querySelectorAll", ref _mc442[65], ((V)("button"))) : Arr());
return (GetK(all_441, i_436) is var _t445 && Truthy(_t445) ? _t445 : V.Null);
}
if (SEqS(what_435, "pad")) {
return (GetK(Call(padBtns_31, V.Undef), i_436) is var _t446 && Truthy(_t446) ? _t446 : V.Null);
}
if (SEqS(what_435, "art")) {
return Call(q_27, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self447, int _argc448, V el_454, V _a451, V _a452, V _a453, V[] _rest449) => {
MC[] _mc455 = _mc;
if (Truthy(el_454)) {
InvokeC(el_454, "dispatchEvent", ref _mc455[66], Call(ev_29, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self456, int _argc457, V el_463, V _a460, V _a461, V _a462, V[] _rest458) => {
MC[] _mc464 = _mc;
if (Truthy(el_463)) {
InvokeC(el_463, "dispatchEvent", ref _mc464[67], Call(ev_29, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self465, int _argc466, V type_472, V x_473, V y_474, V _a471, V[] _rest467) => {
MC[] _mc477 = _mc;
IC[] _ic476 = _ic;
V inp_475 = default;
inp_475 = Call(q_27, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_475))) {
return default;
}
SetC(inp_475, "__rect", Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic476[144]), GetC(Call(Y_21, V.Undef), "H", ref _ic476[145])), ref _ic476[146]);
InvokeC(inp_475, "dispatchEvent", ref _mc477[68], Call(ev_29, V.Undef, type_472, x_473, y_474));
return default;
}, 3, "pointer", false), Fn((V _self478, int _argc479, V _a481, V _a482, V _a483, V _a484, V[] _rest480) => {
V s_485 = default;
s_485 = sfx_13;
sfx_13 = Arr();
return s_485;
return default;
}, 0, "sfx", false), Fn((V _self486, int _argc487, V _a489, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc494 = _mc;
IC[] _ic493 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic493[147]), "getItem", ref _mc494[69], ((V)("yardgames.v1")));
} catch (System.Exception _ex495) {
V e_496 = default;
e_496 = Caught(_ex495);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self497, int _argc498, V json_504, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc506 = _mc;
IC[] _ic505 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic505[148]), "parse", ref _mc506[70], json_504) is var _t507 && Truthy(_t507) ? _t507 : NewObj(0).V);
} catch (System.Exception _ex508) {
V e_509 = default;
e_509 = Caught(_ex508);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self510, int _argc511, V json_517, V _a514, V _a515, V _a516, V[] _rest512) => {
MC[] _mc519 = _mc;
IC[] _ic518 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic518[149]), "parse", ref _mc519[71], json_517) is var _t520 && Truthy(_t520) ? _t520 : NewObj(0).V);
} catch (System.Exception _ex521) {
V e_522 = default;
e_522 = Caught(_ex521);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self523, int _argc524, V i_530, V _a527, V _a528, V _a529, V[] _rest525) => {
IC[] _ic532 = _ic;
V ln_531 = default;
ln_531 = (cur_17 is var _t533 && !Truthy(_t533) ? _t533 : GetK(LENS_18, GetC(cur_17, "id", ref _ic532[150])));
if (Truthy((((!(Truthy(ln_531)) || !(Truthy(GetK(ln_531, i_530)))) ? V.True : V.False) is var _t534 && Truthy(_t534) ? _t534 : GetC(GetK(ln_531, i_530), "lock", ref _ic532[151])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_530;
SetC(cur_17, "_len", GetC(GetK(ln_531, i_530), "len", ref _ic532[152]), ref _ic532[153]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic201[154]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic201[155]) is var _t535 && Truthy(_t535) ? _t535 : NewObj(0).V), ref _ic201[156]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
