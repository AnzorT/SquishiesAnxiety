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
_ic = NewIC(156);
_mc = NewMC(69);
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
MC[] _mc187 = _mc;
IC[] _ic186 = _ic;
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
MC[] _mc145 = _mc;
IC[] _ic144 = _ic;
V y_124 = default;
V mkC_125 = default;
y_124 = Call(Y_21, V.Undef);
if (Truthy(((!(Truthy(y_124)) ? V.True : V.False) is var _t126 && Truthy(_t126) ? _t126 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_124, "SFX", ref _ic144[13])), "forEach", ref _mc145[8], Fn((V _self127, int _argc128, V k_134, V _a131, V _a132, V _a133, V[] _rest129) => {
IC[] _ic143 = _ic;
SetK(GetC(y_124, "SFX", ref _ic143[12]), k_134, Fn((V _self135, int _argc136, V _a138, V _a139, V _a140, V _a141, V[] _rest137) => {
MC[] _mc142 = _mc;
PushC(sfx_13, ref _mc142[7], k_134);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
mkC_125 = GetC(y_124, "creature", ref _ic144[14]);
SetC(y_124, "creature", Fn((V _self146, int _argc147, V layer_153, V key_154, V o_155, V _a152, V[] _rest148) => {
MC[] _mc159 = _mc;
IC[] _ic157 = _ic;
V c_156 = default;
if (Truthy(((layer_153 is var _t158 && !Truthy(_t158) ? _t158 : GetC(layer_153, "classList", ref _ic157[15])) is var _t160 && !Truthy(_t160) ? _t160 : InvokeC(GetC(layer_153, "classList", ref _ic157[16]), "contains", ref _mc159[9], ((V)("yg-me-st")))))) {
return Lit(ref _sh[3], _ln[3], key_154, Lit(ref _sh[2], _ln[2], Lit(ref _sh[1], _ln[1], ((V)("")))), Fn((V _self161, int _argc162, V _a164, V _a165, V _a166, V _a167, V[] _rest163) => {
return _self161;
return default;
}, 0, "play", false), Fn((V _self168, int _argc169, V _a171, V _a172, V _a173, V _a174, V[] _rest170) => {

return default;
}, 0, "destroy", false));
}
c_156 = InvokeC(mkC_125, "call", ref _mc159[10], y_124, layer_153, key_154, o_155);
if (Truthy(((c_156 is var _t175 && !Truthy(_t175) ? _t175 : GetC(c_156, "host", ref _ic157[17])) is var _t176 && !Truthy(_t176) ? _t176 : GetC(c_156, "I", ref _ic157[18])))) {
SetC(GetC(c_156, "host", ref _ic157[20]), "__sqI", GetC(c_156, "I", ref _ic157[19]), ref _ic157[21]);
}
return c_156;
return default;
}, 3, "", false), ref _ic144[22]);
return default;
}, 0, "hook", false);
pc_33 = Fn((V _self177, int _argc178, V v_184, V _a181, V _a182, V _a183, V[] _rest179) => {
V n_185 = default;
n_185 = ((V)(ParseFloat(v_184)));
return (double.IsNaN(ToNum(n_185)) ? ((V)(0D)) : n_185);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic186[23]) is var _t188 && !Truthy(_t188) ? _t188 : InvokeC(G_8, "__readFile", ref _mc187[11], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic186[24]), "setItem", ref _mc187[12], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex189) {
V e_190 = default;
e_190 = Caught(_ex189);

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
f0_20 = Fn((V _self191, int _argc192, V _a194, V _a195, V _a196, V _a197, V[] _rest193) => {

return default;
}, 0, "", false);
qc_22 = NewObj(0).V;
qone_23 = NewObj(0).V;
qcls_24 = NewObj(0).V;
HOP_25 = GetC(GetC(GV("Object", ref _ic186[25]), "prototype", ref _ic186[26]), "hasOwnProperty", ref _ic186[27]);
SetC(G_8, "__yard", Lit(ref _sh[15], _ln[15], Fn((V _self198, int _argc199, V id_205, V key_206, V lite_207, V _a204, V[] _rest200) => {
MC[] _mc229 = _mc;
IC[] _ic219 = _ic;
V y_208 = default;
V g_209 = default;
V lk_210 = default;
V own_211 = default;
V ln_212 = default;
V j_213 = default;
V SQ_214 = default;
V c_215 = default;
V picks_216 = default;
V i_217 = default;
V hub0_218 = default;
Call(hook_32, V.Undef);
y_208 = Call(Y_21, V.Undef);
if ((!(Truthy(y_208)) || !(Truthy(GetC(y_208, "mount", ref _ic219[28]))))) {
return (false ? V.True : V.False);
}
SetC(y_208, "camLite", (!SEq(lite_207, (false ? V.True : V.False)) ? V.True : V.False), ref _ic219[29]);
g_209 = GetI(InvokeC(GetC(y_208, "GAMES", ref _ic219[31]), "filter", ref _mc229[13], Fn((V _self220, int _argc221, V x_227, V _a224, V _a225, V _a226, V[] _rest222) => {
IC[] _ic228 = _ic;
return (SEq(GetC(x_227, "id", ref _ic228[30]), id_205) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_209))) {
return (false ? V.True : V.False);
}
cur_17 = g_209;
lk_210 = GetK(LOCKS_16, id_205);
if (Truthy((GetC(g_209, "options", ref _ic219[32]) is var _t230 && !Truthy(_t230) ? _t230 : lk_210))) {
own_211 = InvokeC(Object_keys(lk_210), "filter", ref _mc229[15], Fn((V _self231, int _argc232, V k_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc249 = _mc;
IC[] _ic248 = _ic;
return ((!(Truthy(GetK(lk_210, k_238))) ? V.True : V.False) is var _t250 && !Truthy(_t250) ? _t250 : InvokeC(GetC(g_209, "options", ref _ic248[34]), "some", ref _mc249[14], Fn((V _self239, int _argc240, V o_246, V _a243, V _a244, V _a245, V[] _rest241) => {
IC[] _ic247 = _ic;
return (SEq(GetC(o_246, "id", ref _ic247[33]), k_238) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_211))) {
SetC(g_209, "_opt", GetI(own_211, 0), ref _ic219[35]);
}
}
ln_212 = GetK(LENS_18, id_205);
lenI_19 = ((V)((-1D)));
SetC(g_209, "_len", V.Null, ref _ic219[36]);
if (Truthy(ln_212)) {
{
j_213 = ((V)((ToNum(GetLen(ln_212)) - 1D)));
while (true) {
if (!(GeN(j_213, 0D))) break;
if (!(Truthy(GetC(GetK(ln_212, j_213), "lock", ref _ic219[37])))) {
lenI_19 = j_213;
SetC(g_209, "_len", GetC(GetK(ln_212, j_213), "len", ref _ic219[38]), ref _ic219[39]);
break;
}
PostInc(ref j_213, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic219[40]), "createElement", ref _mc229[16], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic219[41]);
InvokeC(GetC(GV("document", ref _ic219[42]), "body", ref _ic219[43]), "appendChild", ref _mc229[17], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_208, "mount", ref _mc229[18], root_10);
SQ_214 = GetC(G_8, "SquishSquad", ref _ic219[44]);
c_215 = (Truthy((SQ_214 is var _t262 && !Truthy(_t262) ? _t262 : GetC(SQ_214, "ROSTER", ref _ic219[47]))) ? GetI(InvokeC(GetC(SQ_214, "ROSTER", ref _ic219[46]), "filter", ref _mc229[19], Fn((V _self252, int _argc253, V x_259, V _a256, V _a257, V _a258, V[] _rest254) => {
IC[] _ic260 = _ic;
return (x_259 is var _t261 && !Truthy(_t261) ? _t261 : (SEq(GetC(x_259, "key", ref _ic260[45]), key_206) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_215)) {
picks_216 = InvokeC(root_10, "querySelectorAll", ref _mc229[20], ((V)(".yg-pick")));
{
i_217 = ((V)(0D));
while (true) {
if (!(Lt(i_217, GetLen(picks_216)))) break;
if (SEq(GetC(GetK(picks_216, i_217), "title", ref _ic219[48]), GetC(c_215, "name", ref _ic219[49]))) {
InvokeC(GetK(picks_216, i_217), "dispatchEvent", ref _mc229[21], Call(ev_28, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_217, 1D);
}
}
}
hub0_218 = GetC(app_11, "hub", ref _ic219[50]);
SetC(app_11, "hub", Fn((V _self264, int _argc265, V _a267, V _a268, V _a269, V _a270, V[] _rest266) => {
Call(hub0_218, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic219[51]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc229[22], g_209);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self271, int _argc272, V _a274, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc279 = _mc;
if (Truthy((app_11 is var _t278 && !Truthy(_t278) ? _t278 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc279[23]);
} catch (System.Exception _ex280) {
V e_281 = default;
e_281 = Caught(_ex280);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self282, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self289, int _argc290, V _a292, V _a293, V _a294, V _a295, V[] _rest291) => {
IC[] _ic297 = _ic;
V st_296 = default;
st_296 = Call(q_27, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_296) ? GetC(st_296, "childNodes", ref _ic297[52]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self298, int _argc299, V h_305, V _a302, V _a303, V _a304, V[] _rest300) => {
MC[] _mc311 = _mc;
IC[] _ic309 = _ic;
V s_306 = default;
V m_307 = default;
V o_308 = default;
s_306 = GetC(h_305, "style", ref _ic309[53]);
m_307 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc311[24], (GetC(s_306, "transform", ref _ic309[54]) is var _t310 && Truthy(_t310) ? _t310 : ((V)(""))));
o_308 = InvokeC((GetC(s_306, "transformOrigin", ref _ic309[55]) is var _t312 && Truthy(_t312) ? _t312 : ((V)("50% 93%"))), "split", ref _mc311[25], ((V)(" ")));
return Arr(Call(pc_33, V.Undef, GetC(s_306, "left", ref _ic309[56])), Call(pc_33, V.Undef, GetC(s_306, "top", ref _ic309[57])), Call(pc_33, V.Undef, GetC(s_306, "width", ref _ic309[58])), Call(pc_33, V.Undef, GetC(s_306, "height", ref _ic309[59])), ((V)((Truthy(m_307) ? ToNum(GetI(m_307, 1)) : 0D))), Call(pc_33, V.Undef, GetI(o_308, 0)), Call(pc_33, V.Undef, GetI(o_308, 1)), (((V)(ToNum(GetC(s_306, "zIndex", ref _ic309[60])))) is var _t313 && Truthy(_t313) ? _t313 : ((V)(0D))), ((V)((SEqS(GetC(s_306, "visibility", ref _ic309[61]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_306, "display", ref _ic309[62]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self314, int _argc315, V el_321, V _a318, V _a319, V _a320, V[] _rest316) => {
MC[] _mc333 = _mc;
IC[] _ic330 = _ic;
V s_322 = default;
V t_323 = default;
V op_324 = default;
V no_325 = default;
V tx_326 = default;
V ty_327 = default;
V sc_328 = default;
V o_329 = default;
s_322 = GetC(el_321, "style", ref _ic330[63]);
t_323 = (GetC(s_322, "transform", ref _ic330[64]) is var _t331 && Truthy(_t331) ? _t331 : ((V)("")));
op_324 = GetC(s_322, "opacity", ref _ic330[65]);
no_325 = ((SEqS(op_324, "") || op_324.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_323)) ? V.True : V.False) is var _t332 && !Truthy(_t332) ? _t332 : no_325))) {
return ((V)(0D));
}
tx_326 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc333[26], t_323);
ty_327 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc333[27], t_323);
sc_328 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc333[28], t_323);
o_329 = InvokeC((GetC(s_322, "transformOrigin", ref _ic330[66]) is var _t334 && Truthy(_t334) ? _t334 : ((V)("50% 50%"))), "split", ref _mc333[29], ((V)(" ")));
return Arr(((V)((Truthy(tx_326) ? ToNum(GetI(tx_326, 1)) : 0D))), ((V)((Truthy(ty_327) ? ToNum(GetI(ty_327, 1)) : 0D))), ((V)((Truthy(sc_328) ? ToNum(GetI(sc_328, 1)) : 1D))), Call(pc_33, V.Undef, GetI(o_329, 0)), Call(pc_33, V.Undef, (GetI(o_329, 1) is var _t335 && Truthy(_t335) ? _t335 : ((V)("50%")))), ((V)((Truthy(no_325) ? 1D : ToNum(op_324)))));
return default;
}, 1, "layer", false), Fn((V _self336, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc388 = _mc;
IC[] _ic387 = _ic;
V y_343 = default;
V o_344 = default;
V ov_345 = default;
V oc_346 = default;
V tm_347 = default;
V scE_348 = default;
V hh_349 = default;
V ha_350 = default;
V hud_351 = default;
V i_352 = default;
V e_353 = default;
V spans_354 = default;
V kids_355 = default;
V j_356 = default;
V bs_357 = default;
V btns_358 = default;
V b_359 = default;
V ic_360 = default;
V bl_361 = default;
V pb_362 = default;
V pk_363 = default;
V pi_364 = default;
V tl_365 = default;
V t_366 = default;
V te_367 = default;
V sh_368 = default;
V how_369 = default;
V li_370 = default;
V opts_371 = default;
V ob_372 = default;
V k_373 = default;
V lk2_374 = default;
V og_375 = default;
V p_376 = default;
V lens_377 = default;
V ln2_378 = default;
V m_379 = default;
V rc_380 = default;
V st_381 = default;
V bt_382 = default;
V labels_383 = default;
V r_384 = default;
V te2_385 = default;
V svgT_386 = default;
y_343 = Call(Y_21, V.Undef);
o_344 = Lit(ref _sh[4], _ln[4], GetC(y_343, "W", ref _ic387[67]), GetC(y_343, "H", ref _ic387[68]));
ov_345 = Call(q_27, V.Undef, ((V)(".yg-ov")));
oc_346 = (Truthy(ov_345) ? GetC(ov_345, "className", ref _ic387[69]) : ((V)("")));
SetC(o_344, "phase", ((V)((GeN(InvokeC(oc_346, "indexOf", ref _mc388[32], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_346, "indexOf", ref _mc388[31], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_345, "querySelector", ref _mc388[30], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic387[70]);
tm_347 = Call(q_27, V.Undef, ((V)(".yg-time")));
scE_348 = Call(q_27, V.Undef, ((V)(".yg-score")));
SetC(o_344, "ttl", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-ttl")))), ref _ic387[71]);
SetC(o_344, "score", (Truthy((scE_348 is var _t389 && !Truthy(_t389) ? _t389 : (SEqS(GetC(GetC(scE_348, "style", ref _ic387[72]), "display", ref _ic387[73]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_29, V.Undef, scE_348)), ref _ic387[74]);
SetC(o_344, "time", (Truthy((tm_347 is var _t390 && !Truthy(_t390) ? _t390 : (!SEqS(GetC(GetC(tm_347, "style", ref _ic387[75]), "display", ref _ic387[76]), "none") ? V.True : V.False))) ? Call(txt_29, V.Undef, tm_347) : ((V)(""))), ref _ic387[77]);
SetC(o_344, "hurry", Call(cls_31, V.Undef, tm_347, ((V)("yg-hurry"))), ref _ic387[78]);
SetC(o_344, "hint", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-hint")))), ref _ic387[79]);
hh_349 = Call(q_27, V.Undef, ((V)(".yg-hud")));
ha_350 = (Truthy(hh_349) ? InvokeC(hh_349, "getAttribute", ref _mc388[33], ((V)("data-hearts"))) : V.Null);
SetC(o_344, "hearts", ((V)(((ha_350.IsNullish || SEqS(ha_350, "")) ? (-1D) : ToNum(ha_350)))), ref _ic387[80]);
SetC(o_344, "icon", (Truthy(tm_347) ? (InvokeC(tm_347, "getAttribute", ref _mc388[34], ((V)("data-icon"))) is var _t391 && Truthy(_t391) ? _t391 : ((V)(""))) : ((V)(""))), ref _ic387[81]);
SetC(o_344, "extra", Arr(), ref _ic387[82]);
hud_351 = Call(q_27, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_351)) {
{
i_352 = ((V)(0D));
while (true) {
if (!(Lt(i_352, GetLen(GetC(hud_351, "childNodes", ref _ic387[83]))))) break;
e_353 = GetK(GetC(hud_351, "childNodes", ref _ic387[84]), i_352);
if (Truthy((((!(Truthy(GetC(e_353, "classList", ref _ic387[85]))) ? V.True : V.False) is var _t393 && Truthy(_t393) ? _t393 : Call(cls_31, V.Undef, e_353, ((V)("yg-top")))) is var _t394 && Truthy(_t394) ? _t394 : Call(cls_31, V.Undef, e_353, ((V)("yg-hint")))))) {
goto _cont392;
}
if (Truthy(Call(cls_31, V.Undef, e_353, ((V)("yg-pill"))))) {
spans_354 = Arr();
kids_355 = GetC(e_353, "childNodes", ref _ic387[86]);
{
j_356 = ((V)(0D));
while (true) {
if (!(Lt(j_356, GetLen(kids_355)))) break;
if (SEqN(GetC(GetK(kids_355, j_356), "nodeType", ref _ic387[87]), 1D)) {
PushC(spans_354, ref _mc388[35], Arr(GetC(GetK(kids_355, j_356), "textContent", ref _ic387[88]), (GetC(GetC(GetK(kids_355, j_356), "style", ref _ic387[89]), "color", ref _ic387[90]) is var _t396 && Truthy(_t396) ? _t396 : ((V)("")))));
}
PostInc(ref j_356, 1D);
}
}
PushC(GetC(o_344, "extra", ref _ic387[94]), ref _mc388[36], Lit(ref _sh[5], _ln[5], ((V)("pill")), GetC(GetC(e_353, "style", ref _ic387[91]), "cssText", ref _ic387[92]), GetC(e_353, "textContent", ref _ic387[93]), spans_354));
} else {
bs_357 = Arr();
btns_358 = InvokeC(e_353, "querySelectorAll", ref _mc388[37], ((V)("button")));
{
b_359 = ((V)(0D));
while (true) {
if (!(Lt(b_359, GetLen(btns_358)))) break;
ic_360 = InvokeC(GetK(btns_358, b_359), "querySelector", ref _mc388[38], ((V)("svg")));
bl_361 = GetIdx(GetC(GetK(btns_358, b_359), "childNodes", ref _ic387[95]), (ToNum(GetLen(GetC(GetK(btns_358, b_359), "childNodes", ref _ic387[96]))) - 1D));
PushC(bs_357, ref _mc388[39], Lit(ref _sh[6], _ln[6], (Truthy(bl_361) ? GetC(bl_361, "textContent", ref _ic387[97]) : ((V)(""))), GetC(GetC(GetK(btns_358, b_359), "style", ref _ic387[98]), "color", ref _ic387[99]), GetC(GetC(GetK(btns_358, b_359), "style", ref _ic387[100]), "cssText", ref _ic387[101]), (Truthy(ic_360) ? GetC(ic_360, "outerHTML", ref _ic387[102]) : ((V)("")))));
PostInc(ref b_359, 1D);
}
}
PushC(GetC(o_344, "extra", ref _ic387[105]), ref _mc388[40], Lit(ref _sh[7], _ln[7], ((V)("buttons")), GetC(GetC(e_353, "style", ref _ic387[103]), "cssText", ref _ic387[104]), bs_357));
}
_cont392: ;
PostInc(ref i_352, 1D);
}
}
}
SetC(o_344, "pad", Arr(), ref _ic387[106]);
pb_362 = Call(padBtns_30, V.Undef);
{
pk_363 = ((V)(0D));
while (true) {
if (!(Lt(pk_363, GetLen(pb_362)))) break;
pi_364 = InvokeC(GetK(pb_362, pk_363), "querySelector", ref _mc388[41], ((V)("svg")));
PushC(GetC(o_344, "pad", ref _ic387[110]), ref _mc388[43], Lit(ref _sh[8], _ln[8], ((V)((Truthy(InvokeC(NewRegExp(RX5, "(^|;)\\s*right\\s*:", ""), "test", ref _mc388[42], GetC(GetC(GetK(pb_362, pk_363), "style", ref _ic387[107]), "cssText", ref _ic387[108]))) ? 1D : 0D))), (Truthy(pi_364) ? GetC(pi_364, "outerHTML", ref _ic387[109]) : ((V)("")))));
PostInc(ref pk_363, 1D);
}
}
SetC(o_344, "toasts", Arr(), ref _ic387[111]);
tl_365 = Call(q_27, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_365)) {
{
t_366 = ((V)(0D));
while (true) {
if (!(Lt(t_366, GetLen(GetC(tl_365, "childNodes", ref _ic387[112]))))) break;
te_367 = GetK(GetC(tl_365, "childNodes", ref _ic387[113]), t_366);
if (!(Truthy(GetC(te_367, "__tid", ref _ic387[114])))) {
SetC(te_367, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic387[115]);
}
PushC(GetC(o_344, "toasts", ref _ic387[124]), ref _mc388[44], Lit(ref _sh[9], _ln[9], GetC(te_367, "__tid", ref _ic387[116]), GetC(te_367, "textContent", ref _ic387[117]), Call(pc_33, V.Undef, GetC(GetC(te_367, "style", ref _ic387[118]), "left", ref _ic387[119])), Call(pc_33, V.Undef, GetC(GetC(te_367, "style", ref _ic387[120]), "top", ref _ic387[121])), (GetC(GetC(te_367, "style", ref _ic387[122]), "color", ref _ic387[123]) is var _t400 && Truthy(_t400) ? _t400 : ((V)("#ffffff"))), Call(cls_31, V.Undef, te_367, ((V)("yg-big")))));
PostInc(ref t_366, 1D);
}
}
}
if (SEqS(GetC(o_344, "phase", ref _ic387[125]), "intro")) {
sh_368 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
how_369 = Arr();
li_370 = (Truthy(sh_368) ? InvokeC(sh_368, "querySelectorAll", ref _mc388[45], ((V)(".yg-how li"))) : Arr());
opts_371 = Arr();
ob_372 = (Truthy(sh_368) ? InvokeC(sh_368, "querySelectorAll", ref _mc388[46], ((V)(".yg-opt"))) : Arr());
{
k_373 = ((V)(0D));
while (true) {
if (!(Lt(k_373, GetLen(li_370)))) break;
PushC(how_369, ref _mc388[47], GetC(GetK(li_370, k_373), "textContent", ref _ic387[126]));
PostInc(ref k_373, 1D);
}
}
lk2_374 = (cur_17 is var _t402 && !Truthy(_t402) ? _t402 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic387[127])));
og_375 = (Truthy((cur_17 is var _t403 && !Truthy(_t403) ? _t403 : GetC(cur_17, "options", ref _ic387[129]))) ? GetC(cur_17, "options", ref _ic387[128]) : Arr());
{
p_376 = ((V)(0D));
while (true) {
if (!(Lt(p_376, GetLen(ob_372)))) break;
PushC(opts_371, ref _mc388[48], Lit(ref _sh[10], _ln[10], GetC(GetK(ob_372, p_376), "textContent", ref _ic387[130]), Call(cls_31, V.Undef, GetK(ob_372, p_376), ((V)("on"))), (((lk2_374 is var _t405 && !Truthy(_t405) ? _t405 : GetK(og_375, p_376)) is var _t406 && !Truthy(_t406) ? _t406 : GetK(lk2_374, GetC(GetK(og_375, p_376), "id", ref _ic387[131]))) is var _t407 && Truthy(_t407) ? _t407 : ((V)("")))));
PostInc(ref p_376, 1D);
}
}
lens_377 = Arr();
ln2_378 = (cur_17 is var _t408 && !Truthy(_t408) ? _t408 : GetK(LENS_18, GetC(cur_17, "id", ref _ic387[132])));
if (Truthy(ln2_378)) {
{
m_379 = ((V)(0D));
while (true) {
if (!(Lt(m_379, GetLen(ln2_378)))) break;
PushC(lens_377, ref _mc388[49], Lit(ref _sh[11], _ln[11], GetC(GetK(ln2_378, m_379), "label", ref _ic387[133]), (SEq(m_379, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_378, m_379), "lock", ref _ic387[134]) is var _t410 && Truthy(_t410) ? _t410 : ((V)("")))));
PostInc(ref m_379, 1D);
}
}
}
SetC(o_344, "intro", Lit(ref _sh[12], _ln[12], how_369, opts_371, lens_377, Call(txt_29, V.Undef, (Truthy(sh_368) ? InvokeC(sh_368, "querySelector", ref _mc388[50], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_345, "style", ref _ic387[136]), "getPropertyValue", ref _ic387[137])) ? InvokeC(GetC(ov_345, "style", ref _ic387[135]), "getPropertyValue", ref _mc388[51], ((V)("--gc"))) : ((V)("")))), ref _ic387[138]);
} else {
if (SEqS(GetC(o_344, "phase", ref _ic387[139]), "result")) {
rc_380 = Call(q_27, V.Undef, ((V)(".yg-res")));
st_381 = (Truthy(rc_380) ? (Truthy(InvokeC(rc_380, "querySelector", ref _mc388[53], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_380, "querySelectorAll", ref _mc388[52], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_382 = (Truthy(rc_380) ? InvokeC(rc_380, "querySelectorAll", ref _mc388[54], ((V)(".yg-btn"))) : Arr());
labels_383 = Arr();
{
r_384 = ((V)(0D));
while (true) {
if (!(Lt(r_384, GetLen(bt_382)))) break;
PushC(labels_383, ref _mc388[55], GetC(GetK(bt_382, r_384), "textContent", ref _ic387[140]));
PostInc(ref r_384, 1D);
}
}
te2_385 = Call(q_27, V.Undef, ((V)(".yg-res-t")));
svgT_386 = (te2_385 is var _t412 && !Truthy(_t412) ? _t412 : InvokeC(te2_385, "querySelector", ref _mc388[56], ((V)("svg"))));
SetC(o_344, "result", Lit(ref _sh[13], _ln[13], (Truthy(svgT_386) ? InvokeC(svgT_386, "getAttribute", ref _mc388[57], ((V)("aria-label"))) : Call(txt_29, V.Undef, te2_385)), st_381, Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-score")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-sub")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-coins")))), labels_383), ref _ic387[141]);
}
}
return InvokeC(GV("JSON", ref _ic387[142]), "stringify", ref _mc388[58], o_344);
return default;
}, 0, "ui", false), Fn((V _self413, int _argc414, V what_420, V i_421, V _a418, V _a419, V[] _rest415) => {
MC[] _mc427 = _mc;
V sh_422 = default;
V s2_423 = default;
V r2_424 = default;
V hud_425 = default;
V all_426 = default;
if (SEqS(what_420, "play")) {
sh_422 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_422) ? InvokeC(sh_422, "querySelector", ref _mc427[59], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_420, "iback")) {
return Call(q_27, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_420, "back")) {
return Call(q_27, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_420, "opt")) {
s2_423 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_423) ? InvokeC(s2_423, "querySelectorAll", ref _mc427[60], ((V)(".yg-opt"))) : Arr()), i_421) is var _t428 && Truthy(_t428) ? _t428 : V.Null);
}
if (SEqS(what_420, "res")) {
r2_424 = Call(q_27, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_424) ? InvokeC(r2_424, "querySelectorAll", ref _mc427[61], ((V)(".yg-btn"))) : Arr()), i_421) is var _t429 && Truthy(_t429) ? _t429 : V.Null);
}
if (SEqS(what_420, "btn")) {
hud_425 = Call(q_27, V.Undef, ((V)(".yg-hud")));
all_426 = (Truthy(hud_425) ? InvokeC(hud_425, "querySelectorAll", ref _mc427[62], ((V)("button"))) : Arr());
return (GetK(all_426, i_421) is var _t430 && Truthy(_t430) ? _t430 : V.Null);
}
if (SEqS(what_420, "pad")) {
return (GetK(Call(padBtns_30, V.Undef), i_421) is var _t431 && Truthy(_t431) ? _t431 : V.Null);
}
if (SEqS(what_420, "art")) {
return Call(q_27, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self432, int _argc433, V el_439, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc440 = _mc;
if (Truthy(el_439)) {
InvokeC(el_439, "dispatchEvent", ref _mc440[63], Call(ev_28, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self441, int _argc442, V el_448, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc449 = _mc;
if (Truthy(el_448)) {
InvokeC(el_448, "dispatchEvent", ref _mc449[64], Call(ev_28, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self450, int _argc451, V type_457, V x_458, V y_459, V _a456, V[] _rest452) => {
MC[] _mc462 = _mc;
IC[] _ic461 = _ic;
V inp_460 = default;
inp_460 = Call(q_27, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_460))) {
return default;
}
SetC(inp_460, "__rect", Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic461[143]), GetC(Call(Y_21, V.Undef), "H", ref _ic461[144])), ref _ic461[145]);
InvokeC(inp_460, "dispatchEvent", ref _mc462[65], Call(ev_28, V.Undef, type_457, x_458, y_459));
return default;
}, 3, "pointer", false), Fn((V _self463, int _argc464, V _a466, V _a467, V _a468, V _a469, V[] _rest465) => {
V s_470 = default;
s_470 = sfx_13;
sfx_13 = Arr();
return s_470;
return default;
}, 0, "sfx", false), Fn((V _self471, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
MC[] _mc479 = _mc;
IC[] _ic478 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic478[146]), "getItem", ref _mc479[66], ((V)("yardgames.v1")));
} catch (System.Exception _ex480) {
V e_481 = default;
e_481 = Caught(_ex480);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self482, int _argc483, V json_489, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc491 = _mc;
IC[] _ic490 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic490[147]), "parse", ref _mc491[67], json_489) is var _t492 && Truthy(_t492) ? _t492 : NewObj(0).V);
} catch (System.Exception _ex493) {
V e_494 = default;
e_494 = Caught(_ex493);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self495, int _argc496, V json_502, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc504 = _mc;
IC[] _ic503 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic503[148]), "parse", ref _mc504[68], json_502) is var _t505 && Truthy(_t505) ? _t505 : NewObj(0).V);
} catch (System.Exception _ex506) {
V e_507 = default;
e_507 = Caught(_ex506);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self508, int _argc509, V i_515, V _a512, V _a513, V _a514, V[] _rest510) => {
IC[] _ic517 = _ic;
V ln_516 = default;
ln_516 = (cur_17 is var _t518 && !Truthy(_t518) ? _t518 : GetK(LENS_18, GetC(cur_17, "id", ref _ic517[149])));
if (Truthy((((!(Truthy(ln_516)) || !(Truthy(GetK(ln_516, i_515)))) ? V.True : V.False) is var _t519 && Truthy(_t519) ? _t519 : GetC(GetK(ln_516, i_515), "lock", ref _ic517[150])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_515;
SetC(cur_17, "_len", GetC(GetK(ln_516, i_515), "len", ref _ic517[151]), ref _ic517[152]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic186[153]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic186[154]) is var _t520 && Truthy(_t520) ? _t520 : NewObj(0).V), ref _ic186[155]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
