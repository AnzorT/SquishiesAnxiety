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
_ic = NewIC(188);
_mc = NewMC(72);
_sh = new Shape[19];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "cssText" },
new string[] { "style" },
new string[] { "key", "host", "play", "destroy" },
new string[] { "ctx", "steps", "n", "best", "coins", "id", "won", "x", "y" },
new string[] { "start", "hit", "miss" },
new string[] { "W", "H" },
new string[] { "n", "best", "coins", "id", "won", "x", "y", "from", "to" },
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
MC[] _mc247 = _mc;
IC[] _ic246 = _ic;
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
V cb_20 = default;
V f0_21 = default;
V Y_22 = default;
V qc_23 = default;
V qone_24 = default;
V qcls_25 = default;
V HOP_26 = default;
V under_27 = default;
V q_28 = default;
V qo_29 = default;
V comboNext_30 = default;
V comboPrev_31 = default;
V comboPays_32 = default;
V COMBO_33 = default;
V ev_34 = default;
V txt_35 = default;
V padBtns_36 = default;
V cls_37 = default;
V hook_38 = default;
V pc_39 = default;
Y_22 = Fn((V _self40, int _argc41, V _a43, V _a44, V _a45, V _a46, V[] _rest42) => {
IC[] _ic47 = _ic;
return GetC(G_8, "YardGames", ref _ic47[0]);
return default;
}, 0, "Y", false);
under_27 = Fn((V _self48, int _argc49, V e_55, V _a52, V _a53, V _a54, V[] _rest50) => {
IC[] _ic58 = _ic;
V p_56 = default;
{
p_56 = e_55;
while (true) {
if (!(Truthy(p_56))) break;
if (SEq(p_56, root_10)) {
return (true ? V.True : V.False);
}
p_56 = GetC(p_56, "parentNode", ref _ic58[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_28 = Fn((V _self59, int _argc60, V sel_66, V _a63, V _a64, V _a65, V[] _rest61) => {
MC[] _mc69 = _mc;
IC[] _ic71 = _ic;
V one_67 = default;
V e_68 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
if (!(Truthy(InvokeC(HOP_26, "call", ref _mc69[0], qone_24, sel_66)))) {
SetK(qone_24, sel_66, InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc69[1], sel_66));
SetK(qcls_25, sel_66, InvokeC(sel_66, "slice", ref _mc69[2], ((V)(1D))));
}
one_67 = GetK(qone_24, sel_66);
e_68 = (Truthy(one_67) ? GetK(qc_23, sel_66) : V.Null);
if (Truthy(((e_68 is var _t70 && !Truthy(_t70) ? _t70 : Call(under_27, V.Undef, e_68)) is var _t72 && !Truthy(_t72) ? _t72 : InvokeC(GetC(e_68, "classList", ref _ic71[2]), "contains", ref _mc69[3], GetK(qcls_25, sel_66))))) {
return e_68;
}
e_68 = InvokeC(root_10, "querySelector", ref _mc69[4], sel_66);
if (Truthy(one_67)) {
SetK(qc_23, sel_66, e_68);
}
return e_68;
return default;
}, 1, "q", false);
qo_29 = Fn((V _self73, int _argc74, V sel_80, V _a77, V _a78, V _a79, V[] _rest75) => {
MC[] _mc84 = _mc;
IC[] _ic85 = _ic;
V e_81 = default;
V ov_82 = default;
e_81 = GetK(qc_23, sel_80);
if (Truthy(((e_81 is var _t83 && !Truthy(_t83) ? _t83 : Call(under_27, V.Undef, e_81)) is var _t86 && !Truthy(_t86) ? _t86 : InvokeC(GetC(e_81, "classList", ref _ic85[3]), "contains", ref _mc84[6], InvokeC(sel_80, "slice", ref _mc84[5], ((V)(1D))))))) {
return e_81;
}
ov_82 = Call(q_28, V.Undef, ((V)(".yg-ov")));
e_81 = (Truthy(ov_82) ? InvokeC(ov_82, "querySelector", ref _mc84[7], sel_80) : V.Null);
SetK(qc_23, sel_80, e_81);
return e_81;
return default;
}, 1, "qo", false);
comboNext_30 = Fn((V _self87, int _argc88, V n_94, V _a91, V _a92, V _a93, V[] _rest89) => {
IC[] _ic98 = _ic;
V s_95 = default;
V l_96 = default;
V i_97 = default;
s_95 = GetC(cb_20, "steps", ref _ic98[4]);
l_96 = GetI(GetIdx(s_95, (ToNum(GetLen(s_95)) - 1D)), 0);
{
i_97 = ((V)(0D));
while (true) {
if (!(Lt(i_97, GetLen(s_95)))) break;
if (Lt(n_94, GetI(GetK(s_95, i_97), 0))) {
return GetI(GetK(s_95, i_97), 0);
}
PostInc(ref i_97, 1D);
}
}
return Add(l_96, ((V)((5D * (System.Math.Floor(((ToNum(n_94) - ToNum(l_96)) / 5D)) + 1D)))));
return default;
}, 1, "comboNext", false);
comboPrev_31 = Fn((V _self100, int _argc101, V n_107, V _a104, V _a105, V _a106, V[] _rest102) => {
IC[] _ic112 = _ic;
V s_108 = default;
V l_109 = default;
V p_110 = default;
V i_111 = default;
s_108 = GetC(cb_20, "steps", ref _ic112[5]);
l_109 = GetI(GetIdx(s_108, (ToNum(GetLen(s_108)) - 1D)), 0);
p_110 = ((V)(0D));
if (Ge(n_107, l_109)) {
return Add(l_109, ((V)((5D * System.Math.Floor(((ToNum(n_107) - ToNum(l_109)) / 5D))))));
}
{
i_111 = ((V)(0D));
while (true) {
if (!(Lt(i_111, GetLen(s_108)))) break;
if (Ge(n_107, GetI(GetK(s_108, i_111), 0))) {
p_110 = GetI(GetK(s_108, i_111), 0);
}
PostInc(ref i_111, 1D);
}
}
return p_110;
return default;
}, 1, "comboPrev", false);
comboPays_32 = Fn((V _self114, int _argc115, V n_121, V _a118, V _a119, V _a120, V[] _rest116) => {
IC[] _ic125 = _ic;
V s_122 = default;
V l_123 = default;
V i_124 = default;
s_122 = GetC(cb_20, "steps", ref _ic125[6]);
l_123 = GetIdx(s_122, (ToNum(GetLen(s_122)) - 1D));
{
i_124 = ((V)(0D));
while (true) {
if (!(Lt(i_124, GetLen(s_122)))) break;
if (SEq(n_121, GetI(GetK(s_122, i_124), 0))) {
return GetI(GetK(s_122, i_124), 1);
}
PostInc(ref i_124, 1D);
}
}
return ((Gt(n_121, GetI(l_123, 0)) && (((ToNum(n_121) - ToNum(GetI(l_123, 0))) % 5D) == 0D)) ? GetI(l_123, 1) : ((V)(0D)));
return default;
}, 1, "comboPays", false);
ev_34 = Fn((V _self127, int _argc128, V type_134, V x_135, V y_136, V _a133, V[] _rest129) => {
return Lit(ref _sh[0], _ln[0], type_134, (x_135 is var _t137 && Truthy(_t137) ? _t137 : ((V)(0D))), (y_136 is var _t138 && Truthy(_t138) ? _t138 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_21, f0_21);
return default;
}, 3, "ev", false);
txt_35 = Fn((V _self139, int _argc140, V el_146, V _a143, V _a144, V _a145, V[] _rest141) => {
IC[] _ic147 = _ic;
return (Truthy(el_146) ? GetC(el_146, "textContent", ref _ic147[7]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_36 = Fn((V _self148, int _argc149, V _a151, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc163 = _mc;
IC[] _ic160 = _ic;
V st_155 = default;
V k_156 = default;
V o_157 = default;
V i_158 = default;
V j_159 = default;
st_155 = Call(q_28, V.Undef, ((V)(".yg-stage")));
k_156 = (Truthy(st_155) ? GetC(st_155, "childNodes", ref _ic160[8]) : Arr());
o_157 = Arr();
{
i_158 = ((V)(0D));
while (true) {
if (!(Lt(i_158, GetLen(k_156)))) break;
if (Truthy(Call(cls_37, V.Undef, GetK(k_156, i_158), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_156, i_158), "style", ref _ic160[9]), "display", ref _ic160[10]), "none")) {
return o_157;
}
{
j_159 = ((V)(0D));
while (true) {
if (!(Lt(j_159, GetLen(GetC(GetK(k_156, i_158), "childNodes", ref _ic160[11]))))) break;
if (Truthy(Call(cls_37, V.Undef, GetK(GetC(GetK(k_156, i_158), "childNodes", ref _ic160[12]), j_159), ((V)("ygs-btn"))))) {
PushC(o_157, ref _mc163[8], GetK(GetC(GetK(k_156, i_158), "childNodes", ref _ic160[13]), j_159));
}
PostInc(ref j_159, 1D);
}
}
return o_157;
}
PostInc(ref i_158, 1D);
}
}
return o_157;
return default;
}, 0, "padBtns", false);
cls_37 = Fn((V _self164, int _argc165, V el_171, V c_172, V _a169, V _a170, V[] _rest166) => {
MC[] _mc175 = _mc;
IC[] _ic173 = _ic;
return (!(!(Truthy(((el_171 is var _t174 && !Truthy(_t174) ? _t174 : GetC(el_171, "classList", ref _ic173[14])) is var _t176 && !Truthy(_t176) ? _t176 : InvokeC(GetC(el_171, "classList", ref _ic173[15]), "contains", ref _mc175[9], c_172))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_38 = Fn((V _self177, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc205 = _mc;
IC[] _ic187 = _ic;
V y_184 = default;
V mkC_185 = default;
y_184 = Call(Y_22, V.Undef);
if (Truthy(((!(Truthy(y_184)) ? V.True : V.False) is var _t186 && Truthy(_t186) ? _t186 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
SetC(y_184, "combo", COMBO_33, ref _ic187[16]);
InvokeC(Object_keys(GetC(y_184, "SFX", ref _ic187[18])), "forEach", ref _mc205[11], Fn((V _self188, int _argc189, V k_195, V _a192, V _a193, V _a194, V[] _rest190) => {
IC[] _ic204 = _ic;
SetK(GetC(y_184, "SFX", ref _ic204[17]), k_195, Fn((V _self196, int _argc197, V _a199, V _a200, V _a201, V _a202, V[] _rest198) => {
MC[] _mc203 = _mc;
PushC(sfx_13, ref _mc203[10], k_195);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
mkC_185 = GetC(y_184, "creature", ref _ic187[19]);
SetC(y_184, "creature", Fn((V _self206, int _argc207, V layer_213, V key_214, V o_215, V _a212, V[] _rest208) => {
MC[] _mc219 = _mc;
IC[] _ic217 = _ic;
V c_216 = default;
if (Truthy(((layer_213 is var _t218 && !Truthy(_t218) ? _t218 : GetC(layer_213, "classList", ref _ic217[20])) is var _t220 && !Truthy(_t220) ? _t220 : InvokeC(GetC(layer_213, "classList", ref _ic217[21]), "contains", ref _mc219[12], ((V)("yg-me-st")))))) {
return Lit(ref _sh[3], _ln[3], key_214, Lit(ref _sh[2], _ln[2], Lit(ref _sh[1], _ln[1], ((V)("")))), Fn((V _self221, int _argc222, V _a224, V _a225, V _a226, V _a227, V[] _rest223) => {
return _self221;
return default;
}, 0, "play", false), Fn((V _self228, int _argc229, V _a231, V _a232, V _a233, V _a234, V[] _rest230) => {

return default;
}, 0, "destroy", false));
}
c_216 = InvokeC(mkC_185, "call", ref _mc219[13], y_184, layer_213, key_214, o_215);
if (Truthy(((c_216 is var _t235 && !Truthy(_t235) ? _t235 : GetC(c_216, "host", ref _ic217[22])) is var _t236 && !Truthy(_t236) ? _t236 : GetC(c_216, "I", ref _ic217[23])))) {
SetC(GetC(c_216, "host", ref _ic217[25]), "__sqI", GetC(c_216, "I", ref _ic217[24]), ref _ic217[26]);
}
return c_216;
return default;
}, 3, "", false), ref _ic187[27]);
return default;
}, 0, "hook", false);
pc_39 = Fn((V _self237, int _argc238, V v_244, V _a241, V _a242, V _a243, V[] _rest239) => {
V n_245 = default;
n_245 = ((V)(ParseFloat(v_244)));
return (double.IsNaN(ToNum(n_245)) ? ((V)(0D)) : n_245);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic246[28]) is var _t248 && !Truthy(_t248) ? _t248 : InvokeC(G_8, "__readFile", ref _mc247[14], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic246[29]), "setItem", ref _mc247[15], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex249) {
V e_250 = default;
e_250 = Caught(_ex249);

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
cb_20 = V.Null;
f0_21 = Fn((V _self251, int _argc252, V _a254, V _a255, V _a256, V _a257, V[] _rest253) => {

return default;
}, 0, "", false);
qc_23 = NewObj(0).V;
qone_24 = NewObj(0).V;
qcls_25 = NewObj(0).V;
HOP_26 = GetC(GetC(GV("Object", ref _ic246[30]), "prototype", ref _ic246[31]), "hasOwnProperty", ref _ic246[32]);
COMBO_33 = Lit(ref _sh[5], _ln[5], Fn((V _self258, int _argc259, V ctx_265, V steps_266, V _a263, V _a264, V[] _rest260) => {
cb_20 = Lit(ref _sh[4], _ln[4], ctx_265, steps_266, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
return default;
}, 2, "start", false), Fn((V _self267, int _argc268, V x_274, V y_275, V _a272, V _a273, V[] _rest269) => {
IC[] _ic279 = _ic;
V c_276 = default;
V own_277 = default;
V won_278 = default;
if ((!(Truthy(cb_20)) || !(Truthy(GetC(GetC(cb_20, "ctx", ref _ic279[33]), "playing", ref _ic279[34]))))) {
return ((V)(0D));
}
IncM(cb_20, "n", 1D, false);
if (Gt(GetC(cb_20, "n", ref _ic279[35]), GetC(cb_20, "best", ref _ic279[36]))) {
SetC(cb_20, "best", GetC(cb_20, "n", ref _ic279[37]), ref _ic279[38]);
}
c_276 = GetC(cb_20, "ctx", ref _ic279[39]);
own_277 = ((V)(Round((ToNum(GetC(c_276, "score", ref _ic279[40])) * ToNum((GetC(GetC(c_276, "G", ref _ic279[41]), "coinK", ref _ic279[42]) is var _t280 && Truthy(_t280) ? _t280 : ((V)(1D))))))));
won_278 = ((V)(Max(0D, Min(ToNum(Call(comboPays_32, V.Undef, GetC(cb_20, "n", ref _ic279[43]))), (ToNum(own_277) - ToNum(GetC(cb_20, "coins", ref _ic279[44])))))));
if (GtN(won_278, 0D)) {
OpSetC(cb_20, "coins", 0, won_278, ref _ic279[45]);
SetC(cb_20, "won", won_278, ref _ic279[46]);
IncM(cb_20, "id", 1D, false);
SetC(cb_20, "x", x_274, ref _ic279[47]);
SetC(cb_20, "y", y_275, ref _ic279[48]);
}
return won_278;
return default;
}, 2, "hit", false), Fn((V _self281, int _argc282, V _a284, V _a285, V _a286, V _a287, V[] _rest283) => {
IC[] _ic288 = _ic;
if (Truthy(cb_20)) {
SetC(cb_20, "n", ((V)(0D)), ref _ic288[49]);
}
return default;
}, 0, "miss", false));
SetC(G_8, "__yard", Lit(ref _sh[18], _ln[18], Fn((V _self289, int _argc290, V id_296, V key_297, V lite_298, V _a295, V[] _rest291) => {
MC[] _mc320 = _mc;
IC[] _ic310 = _ic;
V y_299 = default;
V g_300 = default;
V lk_301 = default;
V own_302 = default;
V ln_303 = default;
V j_304 = default;
V SQ_305 = default;
V c_306 = default;
V picks_307 = default;
V i_308 = default;
V hub0_309 = default;
Call(hook_38, V.Undef);
y_299 = Call(Y_22, V.Undef);
if ((!(Truthy(y_299)) || !(Truthy(GetC(y_299, "mount", ref _ic310[50]))))) {
return (false ? V.True : V.False);
}
SetC(y_299, "camLite", (!SEq(lite_298, (false ? V.True : V.False)) ? V.True : V.False), ref _ic310[51]);
g_300 = GetI(InvokeC(GetC(y_299, "GAMES", ref _ic310[53]), "filter", ref _mc320[16], Fn((V _self311, int _argc312, V x_318, V _a315, V _a316, V _a317, V[] _rest313) => {
IC[] _ic319 = _ic;
return (SEq(GetC(x_318, "id", ref _ic319[52]), id_296) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_300))) {
return (false ? V.True : V.False);
}
cur_17 = g_300;
lk_301 = GetK(LOCKS_16, id_296);
if (Truthy((GetC(g_300, "options", ref _ic310[54]) is var _t321 && !Truthy(_t321) ? _t321 : lk_301))) {
own_302 = InvokeC(Object_keys(lk_301), "filter", ref _mc320[18], Fn((V _self322, int _argc323, V k_329, V _a326, V _a327, V _a328, V[] _rest324) => {
MC[] _mc340 = _mc;
IC[] _ic339 = _ic;
return ((!(Truthy(GetK(lk_301, k_329))) ? V.True : V.False) is var _t341 && !Truthy(_t341) ? _t341 : InvokeC(GetC(g_300, "options", ref _ic339[56]), "some", ref _mc340[17], Fn((V _self330, int _argc331, V o_337, V _a334, V _a335, V _a336, V[] _rest332) => {
IC[] _ic338 = _ic;
return (SEq(GetC(o_337, "id", ref _ic338[55]), k_329) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_302))) {
SetC(g_300, "_opt", GetI(own_302, 0), ref _ic310[57]);
}
}
ln_303 = GetK(LENS_18, id_296);
lenI_19 = ((V)((-1D)));
SetC(g_300, "_len", V.Null, ref _ic310[58]);
if (Truthy(ln_303)) {
{
j_304 = ((V)((ToNum(GetLen(ln_303)) - 1D)));
while (true) {
if (!(GeN(j_304, 0D))) break;
if (!(Truthy(GetC(GetK(ln_303, j_304), "lock", ref _ic310[59])))) {
lenI_19 = j_304;
SetC(g_300, "_len", GetC(GetK(ln_303, j_304), "len", ref _ic310[60]), ref _ic310[61]);
break;
}
PostInc(ref j_304, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic310[62]), "createElement", ref _mc320[19], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic310[63]);
InvokeC(GetC(GV("document", ref _ic310[64]), "body", ref _ic310[65]), "appendChild", ref _mc320[20], root_10);
}
sfx_13 = Arr();
cb_20 = V.Null;
app_11 = InvokeC(y_299, "mount", ref _mc320[21], root_10);
SQ_305 = GetC(G_8, "SquishSquad", ref _ic310[66]);
c_306 = (Truthy((SQ_305 is var _t353 && !Truthy(_t353) ? _t353 : GetC(SQ_305, "ROSTER", ref _ic310[69]))) ? GetI(InvokeC(GetC(SQ_305, "ROSTER", ref _ic310[68]), "filter", ref _mc320[22], Fn((V _self343, int _argc344, V x_350, V _a347, V _a348, V _a349, V[] _rest345) => {
IC[] _ic351 = _ic;
return (x_350 is var _t352 && !Truthy(_t352) ? _t352 : (SEq(GetC(x_350, "key", ref _ic351[67]), key_297) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_306)) {
picks_307 = InvokeC(root_10, "querySelectorAll", ref _mc320[23], ((V)(".yg-pick")));
{
i_308 = ((V)(0D));
while (true) {
if (!(Lt(i_308, GetLen(picks_307)))) break;
if (SEq(GetC(GetK(picks_307, i_308), "title", ref _ic310[70]), GetC(c_306, "name", ref _ic310[71]))) {
InvokeC(GetK(picks_307, i_308), "dispatchEvent", ref _mc320[24], Call(ev_34, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_308, 1D);
}
}
}
hub0_309 = GetC(app_11, "hub", ref _ic310[72]);
SetC(app_11, "hub", Fn((V _self355, int _argc356, V _a358, V _a359, V _a360, V _a361, V[] _rest357) => {
Call(hub0_309, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic310[73]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc320[25], g_300);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self362, int _argc363, V _a365, V _a366, V _a367, V _a368, V[] _rest364) => {
MC[] _mc370 = _mc;
if (Truthy((app_11 is var _t369 && !Truthy(_t369) ? _t369 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc370[26]);
} catch (System.Exception _ex371) {
V e_372 = default;
e_372 = Caught(_ex371);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self373, int _argc374, V _a376, V _a377, V _a378, V _a379, V[] _rest375) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self380, int _argc381, V _a383, V _a384, V _a385, V _a386, V[] _rest382) => {
IC[] _ic388 = _ic;
V st_387 = default;
st_387 = Call(q_28, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_387) ? GetC(st_387, "childNodes", ref _ic388[74]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self389, int _argc390, V h_396, V _a393, V _a394, V _a395, V[] _rest391) => {
MC[] _mc402 = _mc;
IC[] _ic400 = _ic;
V s_397 = default;
V m_398 = default;
V o_399 = default;
s_397 = GetC(h_396, "style", ref _ic400[75]);
m_398 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc402[27], (GetC(s_397, "transform", ref _ic400[76]) is var _t401 && Truthy(_t401) ? _t401 : ((V)(""))));
o_399 = InvokeC((GetC(s_397, "transformOrigin", ref _ic400[77]) is var _t403 && Truthy(_t403) ? _t403 : ((V)("50% 93%"))), "split", ref _mc402[28], ((V)(" ")));
return Arr(Call(pc_39, V.Undef, GetC(s_397, "left", ref _ic400[78])), Call(pc_39, V.Undef, GetC(s_397, "top", ref _ic400[79])), Call(pc_39, V.Undef, GetC(s_397, "width", ref _ic400[80])), Call(pc_39, V.Undef, GetC(s_397, "height", ref _ic400[81])), ((V)((Truthy(m_398) ? ToNum(GetI(m_398, 1)) : 0D))), Call(pc_39, V.Undef, GetI(o_399, 0)), Call(pc_39, V.Undef, GetI(o_399, 1)), (((V)(ToNum(GetC(s_397, "zIndex", ref _ic400[82])))) is var _t404 && Truthy(_t404) ? _t404 : ((V)(0D))), ((V)((SEqS(GetC(s_397, "visibility", ref _ic400[83]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_397, "display", ref _ic400[84]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self405, int _argc406, V el_412, V _a409, V _a410, V _a411, V[] _rest407) => {
MC[] _mc424 = _mc;
IC[] _ic421 = _ic;
V s_413 = default;
V t_414 = default;
V op_415 = default;
V no_416 = default;
V tx_417 = default;
V ty_418 = default;
V sc_419 = default;
V o_420 = default;
s_413 = GetC(el_412, "style", ref _ic421[85]);
t_414 = (GetC(s_413, "transform", ref _ic421[86]) is var _t422 && Truthy(_t422) ? _t422 : ((V)("")));
op_415 = GetC(s_413, "opacity", ref _ic421[87]);
no_416 = ((SEqS(op_415, "") || op_415.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_414)) ? V.True : V.False) is var _t423 && !Truthy(_t423) ? _t423 : no_416))) {
return ((V)(0D));
}
tx_417 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc424[29], t_414);
ty_418 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc424[30], t_414);
sc_419 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc424[31], t_414);
o_420 = InvokeC((GetC(s_413, "transformOrigin", ref _ic421[88]) is var _t425 && Truthy(_t425) ? _t425 : ((V)("50% 50%"))), "split", ref _mc424[32], ((V)(" ")));
return Arr(((V)((Truthy(tx_417) ? ToNum(GetI(tx_417, 1)) : 0D))), ((V)((Truthy(ty_418) ? ToNum(GetI(ty_418, 1)) : 0D))), ((V)((Truthy(sc_419) ? ToNum(GetI(sc_419, 1)) : 1D))), Call(pc_39, V.Undef, GetI(o_420, 0)), Call(pc_39, V.Undef, (GetI(o_420, 1) is var _t426 && Truthy(_t426) ? _t426 : ((V)("50%")))), ((V)((Truthy(no_416) ? 1D : ToNum(op_415)))));
return default;
}, 1, "layer", false), Fn((V _self427, int _argc428, V _a430, V _a431, V _a432, V _a433, V[] _rest429) => {
MC[] _mc479 = _mc;
IC[] _ic478 = _ic;
V y_434 = default;
V o_435 = default;
V ov_436 = default;
V oc_437 = default;
V tm_438 = default;
V scE_439 = default;
V hh_440 = default;
V ha_441 = default;
V hud_442 = default;
V i_443 = default;
V e_444 = default;
V spans_445 = default;
V kids_446 = default;
V j_447 = default;
V bs_448 = default;
V btns_449 = default;
V b_450 = default;
V ic_451 = default;
V bl_452 = default;
V pb_453 = default;
V pk_454 = default;
V pi_455 = default;
V tl_456 = default;
V t_457 = default;
V te_458 = default;
V sh_459 = default;
V how_460 = default;
V li_461 = default;
V opts_462 = default;
V ob_463 = default;
V k_464 = default;
V lk2_465 = default;
V og_466 = default;
V p_467 = default;
V lens_468 = default;
V ln2_469 = default;
V m_470 = default;
V rc_471 = default;
V st_472 = default;
V bt_473 = default;
V labels_474 = default;
V r_475 = default;
V te2_476 = default;
V svgT_477 = default;
y_434 = Call(Y_22, V.Undef);
o_435 = Lit(ref _sh[6], _ln[6], GetC(y_434, "W", ref _ic478[89]), GetC(y_434, "H", ref _ic478[90]));
ov_436 = Call(q_28, V.Undef, ((V)(".yg-ov")));
oc_437 = (Truthy(ov_436) ? GetC(ov_436, "className", ref _ic478[91]) : ((V)("")));
SetC(o_435, "phase", ((V)((GeN(InvokeC(oc_437, "indexOf", ref _mc479[35], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_437, "indexOf", ref _mc479[34], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_436, "querySelector", ref _mc479[33], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic478[92]);
tm_438 = Call(q_28, V.Undef, ((V)(".yg-time")));
scE_439 = Call(q_28, V.Undef, ((V)(".yg-score")));
SetC(o_435, "ttl", Call(txt_35, V.Undef, Call(q_28, V.Undef, ((V)(".yg-ttl")))), ref _ic478[93]);
SetC(o_435, "score", (Truthy((scE_439 is var _t480 && !Truthy(_t480) ? _t480 : (SEqS(GetC(GetC(scE_439, "style", ref _ic478[94]), "display", ref _ic478[95]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_35, V.Undef, scE_439)), ref _ic478[96]);
SetC(o_435, "time", (Truthy((tm_438 is var _t481 && !Truthy(_t481) ? _t481 : (!SEqS(GetC(GetC(tm_438, "style", ref _ic478[97]), "display", ref _ic478[98]), "none") ? V.True : V.False))) ? Call(txt_35, V.Undef, tm_438) : ((V)(""))), ref _ic478[99]);
SetC(o_435, "hurry", Call(cls_37, V.Undef, tm_438, ((V)("yg-hurry"))), ref _ic478[100]);
SetC(o_435, "hint", Call(txt_35, V.Undef, Call(q_28, V.Undef, ((V)(".yg-hint")))), ref _ic478[101]);
hh_440 = Call(q_28, V.Undef, ((V)(".yg-hud")));
ha_441 = (Truthy(hh_440) ? InvokeC(hh_440, "getAttribute", ref _mc479[36], ((V)("data-hearts"))) : V.Null);
SetC(o_435, "hearts", ((V)(((ha_441.IsNullish || SEqS(ha_441, "")) ? (-1D) : ToNum(ha_441)))), ref _ic478[102]);
SetC(o_435, "icon", (Truthy(tm_438) ? (InvokeC(tm_438, "getAttribute", ref _mc479[37], ((V)("data-icon"))) is var _t482 && Truthy(_t482) ? _t482 : ((V)(""))) : ((V)(""))), ref _ic478[103]);
if (Truthy(cb_20)) {
SetC(o_435, "combo", Lit(ref _sh[7], _ln[7], GetC(cb_20, "n", ref _ic478[104]), GetC(cb_20, "best", ref _ic478[105]), GetC(cb_20, "coins", ref _ic478[106]), GetC(cb_20, "id", ref _ic478[107]), GetC(cb_20, "won", ref _ic478[108]), GetC(cb_20, "x", ref _ic478[109]), GetC(cb_20, "y", ref _ic478[110]), Call(comboPrev_31, V.Undef, GetC(cb_20, "n", ref _ic478[111])), Call(comboNext_30, V.Undef, GetC(cb_20, "n", ref _ic478[112]))), ref _ic478[113]);
}
SetC(o_435, "extra", Arr(), ref _ic478[114]);
hud_442 = Call(q_28, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_442)) {
{
i_443 = ((V)(0D));
while (true) {
if (!(Lt(i_443, GetLen(GetC(hud_442, "childNodes", ref _ic478[115]))))) break;
e_444 = GetK(GetC(hud_442, "childNodes", ref _ic478[116]), i_443);
if (Truthy((((!(Truthy(GetC(e_444, "classList", ref _ic478[117]))) ? V.True : V.False) is var _t484 && Truthy(_t484) ? _t484 : Call(cls_37, V.Undef, e_444, ((V)("yg-top")))) is var _t485 && Truthy(_t485) ? _t485 : Call(cls_37, V.Undef, e_444, ((V)("yg-hint")))))) {
goto _cont483;
}
if (Truthy(Call(cls_37, V.Undef, e_444, ((V)("yg-pill"))))) {
spans_445 = Arr();
kids_446 = GetC(e_444, "childNodes", ref _ic478[118]);
{
j_447 = ((V)(0D));
while (true) {
if (!(Lt(j_447, GetLen(kids_446)))) break;
if (SEqN(GetC(GetK(kids_446, j_447), "nodeType", ref _ic478[119]), 1D)) {
PushC(spans_445, ref _mc479[38], Arr(GetC(GetK(kids_446, j_447), "textContent", ref _ic478[120]), (GetC(GetC(GetK(kids_446, j_447), "style", ref _ic478[121]), "color", ref _ic478[122]) is var _t487 && Truthy(_t487) ? _t487 : ((V)("")))));
}
PostInc(ref j_447, 1D);
}
}
PushC(GetC(o_435, "extra", ref _ic478[126]), ref _mc479[39], Lit(ref _sh[8], _ln[8], ((V)("pill")), GetC(GetC(e_444, "style", ref _ic478[123]), "cssText", ref _ic478[124]), GetC(e_444, "textContent", ref _ic478[125]), spans_445));
} else {
bs_448 = Arr();
btns_449 = InvokeC(e_444, "querySelectorAll", ref _mc479[40], ((V)("button")));
{
b_450 = ((V)(0D));
while (true) {
if (!(Lt(b_450, GetLen(btns_449)))) break;
ic_451 = InvokeC(GetK(btns_449, b_450), "querySelector", ref _mc479[41], ((V)("svg")));
bl_452 = GetIdx(GetC(GetK(btns_449, b_450), "childNodes", ref _ic478[127]), (ToNum(GetLen(GetC(GetK(btns_449, b_450), "childNodes", ref _ic478[128]))) - 1D));
PushC(bs_448, ref _mc479[42], Lit(ref _sh[9], _ln[9], (Truthy(bl_452) ? GetC(bl_452, "textContent", ref _ic478[129]) : ((V)(""))), GetC(GetC(GetK(btns_449, b_450), "style", ref _ic478[130]), "color", ref _ic478[131]), GetC(GetC(GetK(btns_449, b_450), "style", ref _ic478[132]), "cssText", ref _ic478[133]), (Truthy(ic_451) ? GetC(ic_451, "outerHTML", ref _ic478[134]) : ((V)("")))));
PostInc(ref b_450, 1D);
}
}
PushC(GetC(o_435, "extra", ref _ic478[137]), ref _mc479[43], Lit(ref _sh[10], _ln[10], ((V)("buttons")), GetC(GetC(e_444, "style", ref _ic478[135]), "cssText", ref _ic478[136]), bs_448));
}
_cont483: ;
PostInc(ref i_443, 1D);
}
}
}
SetC(o_435, "pad", Arr(), ref _ic478[138]);
pb_453 = Call(padBtns_36, V.Undef);
{
pk_454 = ((V)(0D));
while (true) {
if (!(Lt(pk_454, GetLen(pb_453)))) break;
pi_455 = InvokeC(GetK(pb_453, pk_454), "querySelector", ref _mc479[44], ((V)("svg")));
PushC(GetC(o_435, "pad", ref _ic478[142]), ref _mc479[46], Lit(ref _sh[11], _ln[11], ((V)((Truthy(InvokeC(NewRegExp(RX5, "(^|;)\\s*right\\s*:", ""), "test", ref _mc479[45], GetC(GetC(GetK(pb_453, pk_454), "style", ref _ic478[139]), "cssText", ref _ic478[140]))) ? 1D : 0D))), (Truthy(pi_455) ? GetC(pi_455, "outerHTML", ref _ic478[141]) : ((V)("")))));
PostInc(ref pk_454, 1D);
}
}
SetC(o_435, "toasts", Arr(), ref _ic478[143]);
tl_456 = Call(q_28, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_456)) {
{
t_457 = ((V)(0D));
while (true) {
if (!(Lt(t_457, GetLen(GetC(tl_456, "childNodes", ref _ic478[144]))))) break;
te_458 = GetK(GetC(tl_456, "childNodes", ref _ic478[145]), t_457);
if (!(Truthy(GetC(te_458, "__tid", ref _ic478[146])))) {
SetC(te_458, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic478[147]);
}
PushC(GetC(o_435, "toasts", ref _ic478[156]), ref _mc479[47], Lit(ref _sh[12], _ln[12], GetC(te_458, "__tid", ref _ic478[148]), GetC(te_458, "textContent", ref _ic478[149]), Call(pc_39, V.Undef, GetC(GetC(te_458, "style", ref _ic478[150]), "left", ref _ic478[151])), Call(pc_39, V.Undef, GetC(GetC(te_458, "style", ref _ic478[152]), "top", ref _ic478[153])), (GetC(GetC(te_458, "style", ref _ic478[154]), "color", ref _ic478[155]) is var _t491 && Truthy(_t491) ? _t491 : ((V)("#ffffff"))), Call(cls_37, V.Undef, te_458, ((V)("yg-big")))));
PostInc(ref t_457, 1D);
}
}
}
if (SEqS(GetC(o_435, "phase", ref _ic478[157]), "intro")) {
sh_459 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
how_460 = Arr();
li_461 = (Truthy(sh_459) ? InvokeC(sh_459, "querySelectorAll", ref _mc479[48], ((V)(".yg-how li"))) : Arr());
opts_462 = Arr();
ob_463 = (Truthy(sh_459) ? InvokeC(sh_459, "querySelectorAll", ref _mc479[49], ((V)(".yg-opt"))) : Arr());
{
k_464 = ((V)(0D));
while (true) {
if (!(Lt(k_464, GetLen(li_461)))) break;
PushC(how_460, ref _mc479[50], GetC(GetK(li_461, k_464), "textContent", ref _ic478[158]));
PostInc(ref k_464, 1D);
}
}
lk2_465 = (cur_17 is var _t493 && !Truthy(_t493) ? _t493 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic478[159])));
og_466 = (Truthy((cur_17 is var _t494 && !Truthy(_t494) ? _t494 : GetC(cur_17, "options", ref _ic478[161]))) ? GetC(cur_17, "options", ref _ic478[160]) : Arr());
{
p_467 = ((V)(0D));
while (true) {
if (!(Lt(p_467, GetLen(ob_463)))) break;
PushC(opts_462, ref _mc479[51], Lit(ref _sh[13], _ln[13], GetC(GetK(ob_463, p_467), "textContent", ref _ic478[162]), Call(cls_37, V.Undef, GetK(ob_463, p_467), ((V)("on"))), (((lk2_465 is var _t496 && !Truthy(_t496) ? _t496 : GetK(og_466, p_467)) is var _t497 && !Truthy(_t497) ? _t497 : GetK(lk2_465, GetC(GetK(og_466, p_467), "id", ref _ic478[163]))) is var _t498 && Truthy(_t498) ? _t498 : ((V)("")))));
PostInc(ref p_467, 1D);
}
}
lens_468 = Arr();
ln2_469 = (cur_17 is var _t499 && !Truthy(_t499) ? _t499 : GetK(LENS_18, GetC(cur_17, "id", ref _ic478[164])));
if (Truthy(ln2_469)) {
{
m_470 = ((V)(0D));
while (true) {
if (!(Lt(m_470, GetLen(ln2_469)))) break;
PushC(lens_468, ref _mc479[52], Lit(ref _sh[14], _ln[14], GetC(GetK(ln2_469, m_470), "label", ref _ic478[165]), (SEq(m_470, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_469, m_470), "lock", ref _ic478[166]) is var _t501 && Truthy(_t501) ? _t501 : ((V)("")))));
PostInc(ref m_470, 1D);
}
}
}
SetC(o_435, "intro", Lit(ref _sh[15], _ln[15], how_460, opts_462, lens_468, Call(txt_35, V.Undef, (Truthy(sh_459) ? InvokeC(sh_459, "querySelector", ref _mc479[53], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_436, "style", ref _ic478[168]), "getPropertyValue", ref _ic478[169])) ? InvokeC(GetC(ov_436, "style", ref _ic478[167]), "getPropertyValue", ref _mc479[54], ((V)("--gc"))) : ((V)("")))), ref _ic478[170]);
} else {
if (SEqS(GetC(o_435, "phase", ref _ic478[171]), "result")) {
rc_471 = Call(qo_29, V.Undef, ((V)(".yg-res")));
st_472 = (Truthy(rc_471) ? (Truthy(InvokeC(rc_471, "querySelector", ref _mc479[56], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_471, "querySelectorAll", ref _mc479[55], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_473 = (Truthy(rc_471) ? InvokeC(rc_471, "querySelectorAll", ref _mc479[57], ((V)(".yg-btn"))) : Arr());
labels_474 = Arr();
{
r_475 = ((V)(0D));
while (true) {
if (!(Lt(r_475, GetLen(bt_473)))) break;
PushC(labels_474, ref _mc479[58], GetC(GetK(bt_473, r_475), "textContent", ref _ic478[172]));
PostInc(ref r_475, 1D);
}
}
te2_476 = Call(qo_29, V.Undef, ((V)(".yg-res-t")));
svgT_477 = (te2_476 is var _t503 && !Truthy(_t503) ? _t503 : InvokeC(te2_476, "querySelector", ref _mc479[59], ((V)("svg"))));
SetC(o_435, "result", Lit(ref _sh[16], _ln[16], (Truthy(svgT_477) ? InvokeC(svgT_477, "getAttribute", ref _mc479[60], ((V)("aria-label"))) : Call(txt_35, V.Undef, te2_476)), st_472, Call(txt_35, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-score")))), Call(txt_35, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-sub")))), Call(txt_35, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-coins")))), labels_474), ref _ic478[173]);
}
}
return InvokeC(GV("JSON", ref _ic478[174]), "stringify", ref _mc479[61], o_435);
return default;
}, 0, "ui", false), Fn((V _self504, int _argc505, V what_511, V i_512, V _a509, V _a510, V[] _rest506) => {
MC[] _mc518 = _mc;
V sh_513 = default;
V s2_514 = default;
V r2_515 = default;
V hud_516 = default;
V all_517 = default;
if (SEqS(what_511, "play")) {
sh_513 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_513) ? InvokeC(sh_513, "querySelector", ref _mc518[62], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_511, "iback")) {
return Call(q_28, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_511, "back")) {
return Call(q_28, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_511, "opt")) {
s2_514 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_514) ? InvokeC(s2_514, "querySelectorAll", ref _mc518[63], ((V)(".yg-opt"))) : Arr()), i_512) is var _t519 && Truthy(_t519) ? _t519 : V.Null);
}
if (SEqS(what_511, "res")) {
r2_515 = Call(qo_29, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_515) ? InvokeC(r2_515, "querySelectorAll", ref _mc518[64], ((V)(".yg-btn"))) : Arr()), i_512) is var _t520 && Truthy(_t520) ? _t520 : V.Null);
}
if (SEqS(what_511, "btn")) {
hud_516 = Call(q_28, V.Undef, ((V)(".yg-hud")));
all_517 = (Truthy(hud_516) ? InvokeC(hud_516, "querySelectorAll", ref _mc518[65], ((V)("button"))) : Arr());
return (GetK(all_517, i_512) is var _t521 && Truthy(_t521) ? _t521 : V.Null);
}
if (SEqS(what_511, "pad")) {
return (GetK(Call(padBtns_36, V.Undef), i_512) is var _t522 && Truthy(_t522) ? _t522 : V.Null);
}
if (SEqS(what_511, "art")) {
return Call(q_28, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self523, int _argc524, V el_530, V _a527, V _a528, V _a529, V[] _rest525) => {
MC[] _mc531 = _mc;
if (Truthy(el_530)) {
InvokeC(el_530, "dispatchEvent", ref _mc531[66], Call(ev_34, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self532, int _argc533, V el_539, V _a536, V _a537, V _a538, V[] _rest534) => {
MC[] _mc540 = _mc;
if (Truthy(el_539)) {
InvokeC(el_539, "dispatchEvent", ref _mc540[67], Call(ev_34, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self541, int _argc542, V type_548, V x_549, V y_550, V _a547, V[] _rest543) => {
MC[] _mc553 = _mc;
IC[] _ic552 = _ic;
V inp_551 = default;
inp_551 = Call(q_28, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_551))) {
return default;
}
SetC(inp_551, "__rect", Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)(0D)), GetC(Call(Y_22, V.Undef), "W", ref _ic552[175]), GetC(Call(Y_22, V.Undef), "H", ref _ic552[176])), ref _ic552[177]);
InvokeC(inp_551, "dispatchEvent", ref _mc553[68], Call(ev_34, V.Undef, type_548, x_549, y_550));
return default;
}, 3, "pointer", false), Fn((V _self554, int _argc555, V _a557, V _a558, V _a559, V _a560, V[] _rest556) => {
V s_561 = default;
s_561 = sfx_13;
sfx_13 = Arr();
return s_561;
return default;
}, 0, "sfx", false), Fn((V _self562, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc570 = _mc;
IC[] _ic569 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic569[178]), "getItem", ref _mc570[69], ((V)("yardgames.v1")));
} catch (System.Exception _ex571) {
V e_572 = default;
e_572 = Caught(_ex571);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self573, int _argc574, V json_580, V _a577, V _a578, V _a579, V[] _rest575) => {
MC[] _mc582 = _mc;
IC[] _ic581 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic581[179]), "parse", ref _mc582[70], json_580) is var _t583 && Truthy(_t583) ? _t583 : NewObj(0).V);
} catch (System.Exception _ex584) {
V e_585 = default;
e_585 = Caught(_ex584);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self586, int _argc587, V json_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
IC[] _ic594 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic594[180]), "parse", ref _mc595[71], json_593) is var _t596 && Truthy(_t596) ? _t596 : NewObj(0).V);
} catch (System.Exception _ex597) {
V e_598 = default;
e_598 = Caught(_ex597);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self599, int _argc600, V i_606, V _a603, V _a604, V _a605, V[] _rest601) => {
IC[] _ic608 = _ic;
V ln_607 = default;
ln_607 = (cur_17 is var _t609 && !Truthy(_t609) ? _t609 : GetK(LENS_18, GetC(cur_17, "id", ref _ic608[181])));
if (Truthy((((!(Truthy(ln_607)) || !(Truthy(GetK(ln_607, i_606)))) ? V.True : V.False) is var _t610 && Truthy(_t610) ? _t610 : GetC(GetK(ln_607, i_606), "lock", ref _ic608[182])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_606;
SetC(cur_17, "_len", GetC(GetK(ln_607, i_606), "len", ref _ic608[183]), ref _ic608[184]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic246[185]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic246[186]) is var _t611 && Truthy(_t611) ? _t611 : NewObj(0).V), ref _ic246[187]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
