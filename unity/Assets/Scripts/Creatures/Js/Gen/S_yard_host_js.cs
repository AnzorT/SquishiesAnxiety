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
        static System.Text.RegularExpressions.Regex RX8;
        static System.Text.RegularExpressions.Regex RX9;
        static System.Text.RegularExpressions.Regex RX10;
        static System.Text.RegularExpressions.Regex RX11;
        static System.Text.RegularExpressions.Regex RX12;
        static System.Text.RegularExpressions.Regex RX13;
        static System.Text.RegularExpressions.Regex RX14;
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        static System.Text.RegularExpressions.Regex RX17;
        static System.Text.RegularExpressions.Regex RX18;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
RX1 = JsRegExp.Compile(" \u00b7 $", "");
RX2 = JsRegExp.Compile(" \u00b7  \u00b7 ", "");
RX3 = JsRegExp.Compile("^ \u00b7 ", "");
RX4 = JsRegExp.Compile("You (\\d+) \u2013 (\\d+)", "");
RX5 = JsRegExp.Compile("^top ", "");
RX6 = JsRegExp.Compile("(\\d+) baskets?", "");
RX7 = JsRegExp.Compile("(\\d+) hoops?", "");
RX8 = JsRegExp.Compile("(\\d+) goals?", "");
RX9 = JsRegExp.Compile("(\\d+) laps?", "");
RX10 = JsRegExp.Compile("(\\d+) bounces?", "");
RX11 = JsRegExp.Compile("(\\d+) in the hole", "");
RX12 = JsRegExp.Compile("Hit the pool at (\\d+) km\\/h", "");
RX13 = JsRegExp.Compile("best rally (\\d+)", "");
RX14 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
RX15 = JsRegExp.Compile("translateX\\(([-\\d.e]+)%\\)", "");
RX16 = JsRegExp.Compile("translateY\\(([-\\d.e]+)%\\)", "");
RX17 = JsRegExp.Compile("scale\\(([-\\d.e]+)\\)", "");
RX18 = JsRegExp.Compile("(^|;)\\s*right\\s*:", "");
_ic = NewIC(197);
_mc = NewMC(81);
_sh = new Shape[21];
_ln = new string[][] {
new string[] { "n", "text", "sub" },
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "cssText" },
new string[] { "style" },
new string[] { "key", "host", "play", "destroy" },
new string[] { "ctx", "steps", "n", "best", "coins", "id", "won", "x", "y" },
new string[] { "start", "hit", "miss" },
new string[] { "hoop", "climb", "soccer", "hop", "tramp", "corn", "slide", "pong" },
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
MC[] _mc283 = _mc;
IC[] _ic282 = _ic;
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
V COUNTS_34 = default;
V count_35 = default;
V countBest_36 = default;
V ev_37 = default;
V txt_38 = default;
V padBtns_39 = default;
V cls_40 = default;
V hook_41 = default;
V pc_42 = default;
Y_22 = Fn((V _self43, int _argc44, V _a46, V _a47, V _a48, V _a49, V[] _rest45) => {
IC[] _ic50 = _ic;
return GetC(G_8, "YardGames", ref _ic50[0]);
return default;
}, 0, "Y", false);
under_27 = Fn((V _self51, int _argc52, V e_58, V _a55, V _a56, V _a57, V[] _rest53) => {
IC[] _ic61 = _ic;
V p_59 = default;
{
p_59 = e_58;
while (true) {
if (!(Truthy(p_59))) break;
if (SEq(p_59, root_10)) {
return (true ? V.True : V.False);
}
p_59 = GetC(p_59, "parentNode", ref _ic61[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_28 = Fn((V _self62, int _argc63, V sel_69, V _a66, V _a67, V _a68, V[] _rest64) => {
MC[] _mc72 = _mc;
IC[] _ic74 = _ic;
V one_70 = default;
V e_71 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
if (!(Truthy(InvokeC(HOP_26, "call", ref _mc72[0], qone_24, sel_69)))) {
SetK(qone_24, sel_69, InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc72[1], sel_69));
SetK(qcls_25, sel_69, InvokeC(sel_69, "slice", ref _mc72[2], ((V)(1D))));
}
one_70 = GetK(qone_24, sel_69);
e_71 = (Truthy(one_70) ? GetK(qc_23, sel_69) : V.Null);
if (Truthy(((e_71 is var _t73 && !Truthy(_t73) ? _t73 : Call(under_27, V.Undef, e_71)) is var _t75 && !Truthy(_t75) ? _t75 : InvokeC(GetC(e_71, "classList", ref _ic74[2]), "contains", ref _mc72[3], GetK(qcls_25, sel_69))))) {
return e_71;
}
e_71 = InvokeC(root_10, "querySelector", ref _mc72[4], sel_69);
if (Truthy(one_70)) {
SetK(qc_23, sel_69, e_71);
}
return e_71;
return default;
}, 1, "q", false);
qo_29 = Fn((V _self76, int _argc77, V sel_83, V _a80, V _a81, V _a82, V[] _rest78) => {
MC[] _mc87 = _mc;
IC[] _ic88 = _ic;
V e_84 = default;
V ov_85 = default;
e_84 = GetK(qc_23, sel_83);
if (Truthy(((e_84 is var _t86 && !Truthy(_t86) ? _t86 : Call(under_27, V.Undef, e_84)) is var _t89 && !Truthy(_t89) ? _t89 : InvokeC(GetC(e_84, "classList", ref _ic88[3]), "contains", ref _mc87[6], InvokeC(sel_83, "slice", ref _mc87[5], ((V)(1D))))))) {
return e_84;
}
ov_85 = Call(q_28, V.Undef, ((V)(".yg-ov")));
e_84 = (Truthy(ov_85) ? InvokeC(ov_85, "querySelector", ref _mc87[7], sel_83) : V.Null);
SetK(qc_23, sel_83, e_84);
return e_84;
return default;
}, 1, "qo", false);
comboNext_30 = Fn((V _self90, int _argc91, V n_97, V _a94, V _a95, V _a96, V[] _rest92) => {
IC[] _ic101 = _ic;
V s_98 = default;
V l_99 = default;
V i_100 = default;
s_98 = GetC(cb_20, "steps", ref _ic101[4]);
l_99 = GetI(GetIdx(s_98, (ToNum(GetLen(s_98)) - 1D)), 0);
{
i_100 = ((V)(0D));
while (true) {
if (!(Lt(i_100, GetLen(s_98)))) break;
if (Lt(n_97, GetI(GetK(s_98, i_100), 0))) {
return GetI(GetK(s_98, i_100), 0);
}
PostInc(ref i_100, 1D);
}
}
return Add(l_99, ((V)((5D * (System.Math.Floor(((ToNum(n_97) - ToNum(l_99)) / 5D)) + 1D)))));
return default;
}, 1, "comboNext", false);
comboPrev_31 = Fn((V _self103, int _argc104, V n_110, V _a107, V _a108, V _a109, V[] _rest105) => {
IC[] _ic115 = _ic;
V s_111 = default;
V l_112 = default;
V p_113 = default;
V i_114 = default;
s_111 = GetC(cb_20, "steps", ref _ic115[5]);
l_112 = GetI(GetIdx(s_111, (ToNum(GetLen(s_111)) - 1D)), 0);
p_113 = ((V)(0D));
if (Ge(n_110, l_112)) {
return Add(l_112, ((V)((5D * System.Math.Floor(((ToNum(n_110) - ToNum(l_112)) / 5D))))));
}
{
i_114 = ((V)(0D));
while (true) {
if (!(Lt(i_114, GetLen(s_111)))) break;
if (Ge(n_110, GetI(GetK(s_111, i_114), 0))) {
p_113 = GetI(GetK(s_111, i_114), 0);
}
PostInc(ref i_114, 1D);
}
}
return p_113;
return default;
}, 1, "comboPrev", false);
comboPays_32 = Fn((V _self117, int _argc118, V n_124, V _a121, V _a122, V _a123, V[] _rest119) => {
IC[] _ic128 = _ic;
V s_125 = default;
V l_126 = default;
V i_127 = default;
s_125 = GetC(cb_20, "steps", ref _ic128[6]);
l_126 = GetIdx(s_125, (ToNum(GetLen(s_125)) - 1D));
{
i_127 = ((V)(0D));
while (true) {
if (!(Lt(i_127, GetLen(s_125)))) break;
if (SEq(n_124, GetI(GetK(s_125, i_127), 0))) {
return GetI(GetK(s_125, i_127), 1);
}
PostInc(ref i_127, 1D);
}
}
return ((Gt(n_124, GetI(l_126, 0)) && (((ToNum(n_124) - ToNum(GetI(l_126, 0))) % 5D) == 0D)) ? GetI(l_126, 1) : ((V)(0D)));
return default;
}, 1, "comboPays", false);
count_35 = Fn((V _self130, int _argc131, V id_137, V sub_138, V _a135, V _a136, V[] _rest132) => {
MC[] _mc145 = _mc;
V c_139 = default;
V m_140 = default;
V n_141 = default;
V rest_142 = default;
V text_143 = default;
V p_144 = default;
c_139 = (Truthy(InvokeC(HOP_26, "call", ref _mc145[8], COUNTS_34, id_137)) ? GetK(COUNTS_34, id_137) : V.Null);
m_140 = (c_139 is var _t147 && !Truthy(_t147) ? _t147 : InvokeC(GetI(c_139, 0), "exec", ref _mc145[9], (sub_138 is var _t146 && Truthy(_t146) ? _t146 : ((V)("")))));
if (!(Truthy(m_140))) {
return V.Null;
}
n_141 = ((V)(ToNum(GetI(m_140, 1))));
rest_142 = InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(sub_138, "replace", ref _mc145[10], GetI(m_140, 0), ((V)(""))), "replace", ref _mc145[11], NewRegExp(RX3, "^ \u00b7 ", ""), ((V)(""))), "replace", ref _mc145[12], NewRegExp(RX2, " \u00b7  \u00b7 ", ""), ((V)(" \u00b7 "))), "replace", ref _mc145[13], NewRegExp(RX1, " \u00b7 $", ""), ((V)(""))), "trim", ref _mc145[14]);
text_143 = Add(n_141, (SEqN(n_141, 1D) ? GetI(c_139, 1) : GetI(c_139, 2)));
if (SEqS(id_137, "pong")) {
p_144 = InvokeC(NewRegExp(RX4, "You (\\d+) \u2013 (\\d+)", ""), "exec", ref _mc145[15], sub_138);
text_143 = ((V)((Truthy(p_144) ? JsStrBuf.Begin().V(GetI(p_144, 1)).S(" \u2013 ").V(GetI(p_144, 2)).End() : "")));
rest_142 = ((V)(JsStrBuf.Begin().S("Longest rally ").V(n_141).End()));
}
if (SEqS(id_137, "slide")) {
rest_142 = InvokeC(rest_142, "replace", ref _mc145[16], NewRegExp(RX5, "^top ", ""), ((V)("Top speed ")));
}
return Lit(ref _sh[0], _ln[0], n_141, text_143, rest_142);
return default;
}, 2, "count", false);
countBest_36 = Fn((V _self148, int _argc149, V save_155, V id_156, V _a153, V _a154, V[] _rest150) => {
IC[] _ic158 = _ic;
V n_157 = default;
n_157 = (GetC(save_155, "counts", ref _ic158[7]) is var _t159 && !Truthy(_t159) ? _t159 : GetK(GetC(save_155, "counts", ref _ic158[8]), id_156));
return (n_157 is var _t162 && Truthy(_t162) ? _t162 : ((V)((Truthy((((SEqS(id_156, "climb") ? V.True : V.False) is var _t160 && !Truthy(_t160) ? _t160 : GetC(save_155, "best", ref _ic158[11])) is var _t161 && !Truthy(_t161) ? _t161 : GetC(GetC(save_155, "best", ref _ic158[12]), "climb", ref _ic158[13]))) ? System.Math.Floor((ToNum(GetC(GetC(save_155, "best", ref _ic158[9]), "climb", ref _ic158[10])) / 2D)) : 0D))));
return default;
}, 2, "countBest", false);
ev_37 = Fn((V _self163, int _argc164, V type_170, V x_171, V y_172, V _a169, V[] _rest165) => {
return Lit(ref _sh[1], _ln[1], type_170, (x_171 is var _t173 && Truthy(_t173) ? _t173 : ((V)(0D))), (y_172 is var _t174 && Truthy(_t174) ? _t174 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_21, f0_21);
return default;
}, 3, "ev", false);
txt_38 = Fn((V _self175, int _argc176, V el_182, V _a179, V _a180, V _a181, V[] _rest177) => {
IC[] _ic183 = _ic;
return (Truthy(el_182) ? GetC(el_182, "textContent", ref _ic183[14]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_39 = Fn((V _self184, int _argc185, V _a187, V _a188, V _a189, V _a190, V[] _rest186) => {
MC[] _mc199 = _mc;
IC[] _ic196 = _ic;
V st_191 = default;
V k_192 = default;
V o_193 = default;
V i_194 = default;
V j_195 = default;
st_191 = Call(q_28, V.Undef, ((V)(".yg-stage")));
k_192 = (Truthy(st_191) ? GetC(st_191, "childNodes", ref _ic196[15]) : Arr());
o_193 = Arr();
{
i_194 = ((V)(0D));
while (true) {
if (!(Lt(i_194, GetLen(k_192)))) break;
if (Truthy(Call(cls_40, V.Undef, GetK(k_192, i_194), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_192, i_194), "style", ref _ic196[16]), "display", ref _ic196[17]), "none")) {
return o_193;
}
{
j_195 = ((V)(0D));
while (true) {
if (!(Lt(j_195, GetLen(GetC(GetK(k_192, i_194), "childNodes", ref _ic196[18]))))) break;
if (Truthy(Call(cls_40, V.Undef, GetK(GetC(GetK(k_192, i_194), "childNodes", ref _ic196[19]), j_195), ((V)("ygs-btn"))))) {
PushC(o_193, ref _mc199[17], GetK(GetC(GetK(k_192, i_194), "childNodes", ref _ic196[20]), j_195));
}
PostInc(ref j_195, 1D);
}
}
return o_193;
}
PostInc(ref i_194, 1D);
}
}
return o_193;
return default;
}, 0, "padBtns", false);
cls_40 = Fn((V _self200, int _argc201, V el_207, V c_208, V _a205, V _a206, V[] _rest202) => {
MC[] _mc211 = _mc;
IC[] _ic209 = _ic;
return (!(!(Truthy(((el_207 is var _t210 && !Truthy(_t210) ? _t210 : GetC(el_207, "classList", ref _ic209[21])) is var _t212 && !Truthy(_t212) ? _t212 : InvokeC(GetC(el_207, "classList", ref _ic209[22]), "contains", ref _mc211[18], c_208))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_41 = Fn((V _self213, int _argc214, V _a216, V _a217, V _a218, V _a219, V[] _rest215) => {
MC[] _mc241 = _mc;
IC[] _ic223 = _ic;
V y_220 = default;
V mkC_221 = default;
y_220 = Call(Y_22, V.Undef);
if (Truthy(((!(Truthy(y_220)) ? V.True : V.False) is var _t222 && Truthy(_t222) ? _t222 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
SetC(y_220, "combo", COMBO_33, ref _ic223[23]);
SetC(y_220, "count", count_35, ref _ic223[24]);
SetC(y_220, "countBest", countBest_36, ref _ic223[25]);
InvokeC(Object_keys(GetC(y_220, "SFX", ref _ic223[27])), "forEach", ref _mc241[20], Fn((V _self224, int _argc225, V k_231, V _a228, V _a229, V _a230, V[] _rest226) => {
IC[] _ic240 = _ic;
SetK(GetC(y_220, "SFX", ref _ic240[26]), k_231, Fn((V _self232, int _argc233, V _a235, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc239 = _mc;
PushC(sfx_13, ref _mc239[19], k_231);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
mkC_221 = GetC(y_220, "creature", ref _ic223[28]);
SetC(y_220, "creature", Fn((V _self242, int _argc243, V layer_249, V key_250, V o_251, V _a248, V[] _rest244) => {
MC[] _mc255 = _mc;
IC[] _ic253 = _ic;
V c_252 = default;
if (Truthy(((layer_249 is var _t254 && !Truthy(_t254) ? _t254 : GetC(layer_249, "classList", ref _ic253[29])) is var _t256 && !Truthy(_t256) ? _t256 : InvokeC(GetC(layer_249, "classList", ref _ic253[30]), "contains", ref _mc255[21], ((V)("yg-me-st")))))) {
return Lit(ref _sh[4], _ln[4], key_250, Lit(ref _sh[3], _ln[3], Lit(ref _sh[2], _ln[2], ((V)("")))), Fn((V _self257, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
return _self257;
return default;
}, 0, "play", false), Fn((V _self264, int _argc265, V _a267, V _a268, V _a269, V _a270, V[] _rest266) => {

return default;
}, 0, "destroy", false));
}
c_252 = InvokeC(mkC_221, "call", ref _mc255[22], y_220, layer_249, key_250, o_251);
if (Truthy(((c_252 is var _t271 && !Truthy(_t271) ? _t271 : GetC(c_252, "host", ref _ic253[31])) is var _t272 && !Truthy(_t272) ? _t272 : GetC(c_252, "I", ref _ic253[32])))) {
SetC(GetC(c_252, "host", ref _ic253[34]), "__sqI", GetC(c_252, "I", ref _ic253[33]), ref _ic253[35]);
}
return c_252;
return default;
}, 3, "", false), ref _ic223[36]);
return default;
}, 0, "hook", false);
pc_42 = Fn((V _self273, int _argc274, V v_280, V _a277, V _a278, V _a279, V[] _rest275) => {
V n_281 = default;
n_281 = ((V)(ParseFloat(v_280)));
return (double.IsNaN(ToNum(n_281)) ? ((V)(0D)) : n_281);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic282[37]) is var _t284 && !Truthy(_t284) ? _t284 : InvokeC(G_8, "__readFile", ref _mc283[23], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic282[38]), "setItem", ref _mc283[24], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex285) {
V e_286 = default;
e_286 = Caught(_ex285);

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
f0_21 = Fn((V _self287, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {

return default;
}, 0, "", false);
qc_23 = NewObj(0).V;
qone_24 = NewObj(0).V;
qcls_25 = NewObj(0).V;
HOP_26 = GetC(GetC(GV("Object", ref _ic282[39]), "prototype", ref _ic282[40]), "hasOwnProperty", ref _ic282[41]);
COMBO_33 = Lit(ref _sh[6], _ln[6], Fn((V _self294, int _argc295, V ctx_301, V steps_302, V _a299, V _a300, V[] _rest296) => {
cb_20 = Lit(ref _sh[5], _ln[5], ctx_301, steps_302, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
return default;
}, 2, "start", false), Fn((V _self303, int _argc304, V x_310, V y_311, V _a308, V _a309, V[] _rest305) => {
IC[] _ic315 = _ic;
V c_312 = default;
V own_313 = default;
V won_314 = default;
if ((!(Truthy(cb_20)) || !(Truthy(GetC(GetC(cb_20, "ctx", ref _ic315[42]), "playing", ref _ic315[43]))))) {
return ((V)(0D));
}
IncM(cb_20, "n", 1D, false);
if (Gt(GetC(cb_20, "n", ref _ic315[44]), GetC(cb_20, "best", ref _ic315[45]))) {
SetC(cb_20, "best", GetC(cb_20, "n", ref _ic315[46]), ref _ic315[47]);
}
c_312 = GetC(cb_20, "ctx", ref _ic315[48]);
own_313 = ((V)(Round((ToNum(GetC(c_312, "score", ref _ic315[49])) * ToNum((GetC(GetC(c_312, "G", ref _ic315[50]), "coinK", ref _ic315[51]) is var _t316 && Truthy(_t316) ? _t316 : ((V)(1D))))))));
won_314 = ((V)(Max(0D, Min(ToNum(Call(comboPays_32, V.Undef, GetC(cb_20, "n", ref _ic315[52]))), (ToNum(own_313) - ToNum(GetC(cb_20, "coins", ref _ic315[53])))))));
if (GtN(won_314, 0D)) {
OpSetC(cb_20, "coins", 0, won_314, ref _ic315[54]);
SetC(cb_20, "won", won_314, ref _ic315[55]);
IncM(cb_20, "id", 1D, false);
SetC(cb_20, "x", x_310, ref _ic315[56]);
SetC(cb_20, "y", y_311, ref _ic315[57]);
}
return won_314;
return default;
}, 2, "hit", false), Fn((V _self317, int _argc318, V _a320, V _a321, V _a322, V _a323, V[] _rest319) => {
IC[] _ic324 = _ic;
if (Truthy(cb_20)) {
SetC(cb_20, "n", ((V)(0D)), ref _ic324[58]);
}
return default;
}, 0, "miss", false));
COUNTS_34 = Lit(ref _sh[7], _ln[7], Arr(NewRegExp(RX6, "(\\d+) baskets?", ""), ((V)(" basket")), ((V)(" baskets"))), Arr(NewRegExp(RX7, "(\\d+) hoops?", ""), ((V)(" hoop")), ((V)(" hoops"))), Arr(NewRegExp(RX8, "(\\d+) goals?", ""), ((V)(" goal")), ((V)(" goals"))), Arr(NewRegExp(RX9, "(\\d+) laps?", ""), ((V)(" lap")), ((V)(" laps"))), Arr(NewRegExp(RX10, "(\\d+) bounces?", ""), ((V)(" bounce")), ((V)(" bounces"))), Arr(NewRegExp(RX11, "(\\d+) in the hole", ""), ((V)(" in the hole")), ((V)(" in the hole"))), Arr(NewRegExp(RX12, "Hit the pool at (\\d+) km\\/h", ""), ((V)(" km/h")), ((V)(" km/h"))), Arr(NewRegExp(RX13, "best rally (\\d+)", ""), ((V)("")), ((V)(""))));
SetC(G_8, "__yard", Lit(ref _sh[20], _ln[20], Fn((V _self325, int _argc326, V id_332, V key_333, V lite_334, V _a331, V[] _rest327) => {
MC[] _mc356 = _mc;
IC[] _ic346 = _ic;
V y_335 = default;
V g_336 = default;
V lk_337 = default;
V own_338 = default;
V ln_339 = default;
V j_340 = default;
V SQ_341 = default;
V c_342 = default;
V picks_343 = default;
V i_344 = default;
V hub0_345 = default;
Call(hook_41, V.Undef);
y_335 = Call(Y_22, V.Undef);
if ((!(Truthy(y_335)) || !(Truthy(GetC(y_335, "mount", ref _ic346[59]))))) {
return (false ? V.True : V.False);
}
SetC(y_335, "camLite", (!SEq(lite_334, (false ? V.True : V.False)) ? V.True : V.False), ref _ic346[60]);
g_336 = GetI(InvokeC(GetC(y_335, "GAMES", ref _ic346[62]), "filter", ref _mc356[25], Fn((V _self347, int _argc348, V x_354, V _a351, V _a352, V _a353, V[] _rest349) => {
IC[] _ic355 = _ic;
return (SEq(GetC(x_354, "id", ref _ic355[61]), id_332) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_336))) {
return (false ? V.True : V.False);
}
cur_17 = g_336;
lk_337 = GetK(LOCKS_16, id_332);
if (Truthy((GetC(g_336, "options", ref _ic346[63]) is var _t357 && !Truthy(_t357) ? _t357 : lk_337))) {
own_338 = InvokeC(Object_keys(lk_337), "filter", ref _mc356[27], Fn((V _self358, int _argc359, V k_365, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc376 = _mc;
IC[] _ic375 = _ic;
return ((!(Truthy(GetK(lk_337, k_365))) ? V.True : V.False) is var _t377 && !Truthy(_t377) ? _t377 : InvokeC(GetC(g_336, "options", ref _ic375[65]), "some", ref _mc376[26], Fn((V _self366, int _argc367, V o_373, V _a370, V _a371, V _a372, V[] _rest368) => {
IC[] _ic374 = _ic;
return (SEq(GetC(o_373, "id", ref _ic374[64]), k_365) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_338))) {
SetC(g_336, "_opt", GetI(own_338, 0), ref _ic346[66]);
}
}
ln_339 = GetK(LENS_18, id_332);
lenI_19 = ((V)((-1D)));
SetC(g_336, "_len", V.Null, ref _ic346[67]);
if (Truthy(ln_339)) {
{
j_340 = ((V)((ToNum(GetLen(ln_339)) - 1D)));
while (true) {
if (!(GeN(j_340, 0D))) break;
if (!(Truthy(GetC(GetK(ln_339, j_340), "lock", ref _ic346[68])))) {
lenI_19 = j_340;
SetC(g_336, "_len", GetC(GetK(ln_339, j_340), "len", ref _ic346[69]), ref _ic346[70]);
break;
}
PostInc(ref j_340, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic346[71]), "createElement", ref _mc356[28], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic346[72]);
InvokeC(GetC(GV("document", ref _ic346[73]), "body", ref _ic346[74]), "appendChild", ref _mc356[29], root_10);
}
sfx_13 = Arr();
cb_20 = V.Null;
app_11 = InvokeC(y_335, "mount", ref _mc356[30], root_10);
SQ_341 = GetC(G_8, "SquishSquad", ref _ic346[75]);
c_342 = (Truthy((SQ_341 is var _t389 && !Truthy(_t389) ? _t389 : GetC(SQ_341, "ROSTER", ref _ic346[78]))) ? GetI(InvokeC(GetC(SQ_341, "ROSTER", ref _ic346[77]), "filter", ref _mc356[31], Fn((V _self379, int _argc380, V x_386, V _a383, V _a384, V _a385, V[] _rest381) => {
IC[] _ic387 = _ic;
return (x_386 is var _t388 && !Truthy(_t388) ? _t388 : (SEq(GetC(x_386, "key", ref _ic387[76]), key_333) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_342)) {
picks_343 = InvokeC(root_10, "querySelectorAll", ref _mc356[32], ((V)(".yg-pick")));
{
i_344 = ((V)(0D));
while (true) {
if (!(Lt(i_344, GetLen(picks_343)))) break;
if (SEq(GetC(GetK(picks_343, i_344), "title", ref _ic346[79]), GetC(c_342, "name", ref _ic346[80]))) {
InvokeC(GetK(picks_343, i_344), "dispatchEvent", ref _mc356[33], Call(ev_37, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_344, 1D);
}
}
}
hub0_345 = GetC(app_11, "hub", ref _ic346[81]);
SetC(app_11, "hub", Fn((V _self391, int _argc392, V _a394, V _a395, V _a396, V _a397, V[] _rest393) => {
Call(hub0_345, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic346[82]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc356[34], g_336);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self398, int _argc399, V _a401, V _a402, V _a403, V _a404, V[] _rest400) => {
MC[] _mc406 = _mc;
if (Truthy((app_11 is var _t405 && !Truthy(_t405) ? _t405 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc406[35]);
} catch (System.Exception _ex407) {
V e_408 = default;
e_408 = Caught(_ex407);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self409, int _argc410, V _a412, V _a413, V _a414, V _a415, V[] _rest411) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self416, int _argc417, V _a419, V _a420, V _a421, V _a422, V[] _rest418) => {
IC[] _ic424 = _ic;
V st_423 = default;
st_423 = Call(q_28, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_423) ? GetC(st_423, "childNodes", ref _ic424[83]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self425, int _argc426, V h_432, V _a429, V _a430, V _a431, V[] _rest427) => {
MC[] _mc438 = _mc;
IC[] _ic436 = _ic;
V s_433 = default;
V m_434 = default;
V o_435 = default;
s_433 = GetC(h_432, "style", ref _ic436[84]);
m_434 = InvokeC(NewRegExp(RX14, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc438[36], (GetC(s_433, "transform", ref _ic436[85]) is var _t437 && Truthy(_t437) ? _t437 : ((V)(""))));
o_435 = InvokeC((GetC(s_433, "transformOrigin", ref _ic436[86]) is var _t439 && Truthy(_t439) ? _t439 : ((V)("50% 93%"))), "split", ref _mc438[37], ((V)(" ")));
return Arr(Call(pc_42, V.Undef, GetC(s_433, "left", ref _ic436[87])), Call(pc_42, V.Undef, GetC(s_433, "top", ref _ic436[88])), Call(pc_42, V.Undef, GetC(s_433, "width", ref _ic436[89])), Call(pc_42, V.Undef, GetC(s_433, "height", ref _ic436[90])), ((V)((Truthy(m_434) ? ToNum(GetI(m_434, 1)) : 0D))), Call(pc_42, V.Undef, GetI(o_435, 0)), Call(pc_42, V.Undef, GetI(o_435, 1)), (((V)(ToNum(GetC(s_433, "zIndex", ref _ic436[91])))) is var _t440 && Truthy(_t440) ? _t440 : ((V)(0D))), ((V)((SEqS(GetC(s_433, "visibility", ref _ic436[92]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_433, "display", ref _ic436[93]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self441, int _argc442, V el_448, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc460 = _mc;
IC[] _ic457 = _ic;
V s_449 = default;
V t_450 = default;
V op_451 = default;
V no_452 = default;
V tx_453 = default;
V ty_454 = default;
V sc_455 = default;
V o_456 = default;
s_449 = GetC(el_448, "style", ref _ic457[94]);
t_450 = (GetC(s_449, "transform", ref _ic457[95]) is var _t458 && Truthy(_t458) ? _t458 : ((V)("")));
op_451 = GetC(s_449, "opacity", ref _ic457[96]);
no_452 = ((SEqS(op_451, "") || op_451.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_450)) ? V.True : V.False) is var _t459 && !Truthy(_t459) ? _t459 : no_452))) {
return ((V)(0D));
}
tx_453 = InvokeC(NewRegExp(RX15, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc460[38], t_450);
ty_454 = InvokeC(NewRegExp(RX16, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc460[39], t_450);
sc_455 = InvokeC(NewRegExp(RX17, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc460[40], t_450);
o_456 = InvokeC((GetC(s_449, "transformOrigin", ref _ic457[97]) is var _t461 && Truthy(_t461) ? _t461 : ((V)("50% 50%"))), "split", ref _mc460[41], ((V)(" ")));
return Arr(((V)((Truthy(tx_453) ? ToNum(GetI(tx_453, 1)) : 0D))), ((V)((Truthy(ty_454) ? ToNum(GetI(ty_454, 1)) : 0D))), ((V)((Truthy(sc_455) ? ToNum(GetI(sc_455, 1)) : 1D))), Call(pc_42, V.Undef, GetI(o_456, 0)), Call(pc_42, V.Undef, (GetI(o_456, 1) is var _t462 && Truthy(_t462) ? _t462 : ((V)("50%")))), ((V)((Truthy(no_452) ? 1D : ToNum(op_451)))));
return default;
}, 1, "layer", false), Fn((V _self463, int _argc464, V _a466, V _a467, V _a468, V _a469, V[] _rest465) => {
MC[] _mc515 = _mc;
IC[] _ic514 = _ic;
V y_470 = default;
V o_471 = default;
V ov_472 = default;
V oc_473 = default;
V tm_474 = default;
V scE_475 = default;
V hh_476 = default;
V ha_477 = default;
V hud_478 = default;
V i_479 = default;
V e_480 = default;
V spans_481 = default;
V kids_482 = default;
V j_483 = default;
V bs_484 = default;
V btns_485 = default;
V b_486 = default;
V ic_487 = default;
V bl_488 = default;
V pb_489 = default;
V pk_490 = default;
V pi_491 = default;
V tl_492 = default;
V t_493 = default;
V te_494 = default;
V sh_495 = default;
V how_496 = default;
V li_497 = default;
V opts_498 = default;
V ob_499 = default;
V k_500 = default;
V lk2_501 = default;
V og_502 = default;
V p_503 = default;
V lens_504 = default;
V ln2_505 = default;
V m_506 = default;
V rc_507 = default;
V st_508 = default;
V bt_509 = default;
V labels_510 = default;
V r_511 = default;
V te2_512 = default;
V svgT_513 = default;
y_470 = Call(Y_22, V.Undef);
o_471 = Lit(ref _sh[8], _ln[8], GetC(y_470, "W", ref _ic514[98]), GetC(y_470, "H", ref _ic514[99]));
ov_472 = Call(q_28, V.Undef, ((V)(".yg-ov")));
oc_473 = (Truthy(ov_472) ? GetC(ov_472, "className", ref _ic514[100]) : ((V)("")));
SetC(o_471, "phase", ((V)((GeN(InvokeC(oc_473, "indexOf", ref _mc515[44], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_473, "indexOf", ref _mc515[43], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_472, "querySelector", ref _mc515[42], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic514[101]);
tm_474 = Call(q_28, V.Undef, ((V)(".yg-time")));
scE_475 = Call(q_28, V.Undef, ((V)(".yg-score")));
SetC(o_471, "ttl", Call(txt_38, V.Undef, Call(q_28, V.Undef, ((V)(".yg-ttl")))), ref _ic514[102]);
SetC(o_471, "score", (Truthy((scE_475 is var _t516 && !Truthy(_t516) ? _t516 : (SEqS(GetC(GetC(scE_475, "style", ref _ic514[103]), "display", ref _ic514[104]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_38, V.Undef, scE_475)), ref _ic514[105]);
SetC(o_471, "time", (Truthy((tm_474 is var _t517 && !Truthy(_t517) ? _t517 : (!SEqS(GetC(GetC(tm_474, "style", ref _ic514[106]), "display", ref _ic514[107]), "none") ? V.True : V.False))) ? Call(txt_38, V.Undef, tm_474) : ((V)(""))), ref _ic514[108]);
SetC(o_471, "hurry", Call(cls_40, V.Undef, tm_474, ((V)("yg-hurry"))), ref _ic514[109]);
SetC(o_471, "hint", Call(txt_38, V.Undef, Call(q_28, V.Undef, ((V)(".yg-hint")))), ref _ic514[110]);
hh_476 = Call(q_28, V.Undef, ((V)(".yg-hud")));
ha_477 = (Truthy(hh_476) ? InvokeC(hh_476, "getAttribute", ref _mc515[45], ((V)("data-hearts"))) : V.Null);
SetC(o_471, "hearts", ((V)(((ha_477.IsNullish || SEqS(ha_477, "")) ? (-1D) : ToNum(ha_477)))), ref _ic514[111]);
SetC(o_471, "icon", (Truthy(tm_474) ? (InvokeC(tm_474, "getAttribute", ref _mc515[46], ((V)("data-icon"))) is var _t518 && Truthy(_t518) ? _t518 : ((V)(""))) : ((V)(""))), ref _ic514[112]);
if (Truthy(cb_20)) {
SetC(o_471, "combo", Lit(ref _sh[9], _ln[9], GetC(cb_20, "n", ref _ic514[113]), GetC(cb_20, "best", ref _ic514[114]), GetC(cb_20, "coins", ref _ic514[115]), GetC(cb_20, "id", ref _ic514[116]), GetC(cb_20, "won", ref _ic514[117]), GetC(cb_20, "x", ref _ic514[118]), GetC(cb_20, "y", ref _ic514[119]), Call(comboPrev_31, V.Undef, GetC(cb_20, "n", ref _ic514[120])), Call(comboNext_30, V.Undef, GetC(cb_20, "n", ref _ic514[121]))), ref _ic514[122]);
}
SetC(o_471, "extra", Arr(), ref _ic514[123]);
hud_478 = Call(q_28, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_478)) {
{
i_479 = ((V)(0D));
while (true) {
if (!(Lt(i_479, GetLen(GetC(hud_478, "childNodes", ref _ic514[124]))))) break;
e_480 = GetK(GetC(hud_478, "childNodes", ref _ic514[125]), i_479);
if (Truthy((((!(Truthy(GetC(e_480, "classList", ref _ic514[126]))) ? V.True : V.False) is var _t520 && Truthy(_t520) ? _t520 : Call(cls_40, V.Undef, e_480, ((V)("yg-top")))) is var _t521 && Truthy(_t521) ? _t521 : Call(cls_40, V.Undef, e_480, ((V)("yg-hint")))))) {
goto _cont519;
}
if (Truthy(Call(cls_40, V.Undef, e_480, ((V)("yg-pill"))))) {
spans_481 = Arr();
kids_482 = GetC(e_480, "childNodes", ref _ic514[127]);
{
j_483 = ((V)(0D));
while (true) {
if (!(Lt(j_483, GetLen(kids_482)))) break;
if (SEqN(GetC(GetK(kids_482, j_483), "nodeType", ref _ic514[128]), 1D)) {
PushC(spans_481, ref _mc515[47], Arr(GetC(GetK(kids_482, j_483), "textContent", ref _ic514[129]), (GetC(GetC(GetK(kids_482, j_483), "style", ref _ic514[130]), "color", ref _ic514[131]) is var _t523 && Truthy(_t523) ? _t523 : ((V)("")))));
}
PostInc(ref j_483, 1D);
}
}
PushC(GetC(o_471, "extra", ref _ic514[135]), ref _mc515[48], Lit(ref _sh[10], _ln[10], ((V)("pill")), GetC(GetC(e_480, "style", ref _ic514[132]), "cssText", ref _ic514[133]), GetC(e_480, "textContent", ref _ic514[134]), spans_481));
} else {
bs_484 = Arr();
btns_485 = InvokeC(e_480, "querySelectorAll", ref _mc515[49], ((V)("button")));
{
b_486 = ((V)(0D));
while (true) {
if (!(Lt(b_486, GetLen(btns_485)))) break;
ic_487 = InvokeC(GetK(btns_485, b_486), "querySelector", ref _mc515[50], ((V)("svg")));
bl_488 = GetIdx(GetC(GetK(btns_485, b_486), "childNodes", ref _ic514[136]), (ToNum(GetLen(GetC(GetK(btns_485, b_486), "childNodes", ref _ic514[137]))) - 1D));
PushC(bs_484, ref _mc515[51], Lit(ref _sh[11], _ln[11], (Truthy(bl_488) ? GetC(bl_488, "textContent", ref _ic514[138]) : ((V)(""))), GetC(GetC(GetK(btns_485, b_486), "style", ref _ic514[139]), "color", ref _ic514[140]), GetC(GetC(GetK(btns_485, b_486), "style", ref _ic514[141]), "cssText", ref _ic514[142]), (Truthy(ic_487) ? GetC(ic_487, "outerHTML", ref _ic514[143]) : ((V)("")))));
PostInc(ref b_486, 1D);
}
}
PushC(GetC(o_471, "extra", ref _ic514[146]), ref _mc515[52], Lit(ref _sh[12], _ln[12], ((V)("buttons")), GetC(GetC(e_480, "style", ref _ic514[144]), "cssText", ref _ic514[145]), bs_484));
}
_cont519: ;
PostInc(ref i_479, 1D);
}
}
}
SetC(o_471, "pad", Arr(), ref _ic514[147]);
pb_489 = Call(padBtns_39, V.Undef);
{
pk_490 = ((V)(0D));
while (true) {
if (!(Lt(pk_490, GetLen(pb_489)))) break;
pi_491 = InvokeC(GetK(pb_489, pk_490), "querySelector", ref _mc515[53], ((V)("svg")));
PushC(GetC(o_471, "pad", ref _ic514[151]), ref _mc515[55], Lit(ref _sh[13], _ln[13], ((V)((Truthy(InvokeC(NewRegExp(RX18, "(^|;)\\s*right\\s*:", ""), "test", ref _mc515[54], GetC(GetC(GetK(pb_489, pk_490), "style", ref _ic514[148]), "cssText", ref _ic514[149]))) ? 1D : 0D))), (Truthy(pi_491) ? GetC(pi_491, "outerHTML", ref _ic514[150]) : ((V)("")))));
PostInc(ref pk_490, 1D);
}
}
SetC(o_471, "toasts", Arr(), ref _ic514[152]);
tl_492 = Call(q_28, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_492)) {
{
t_493 = ((V)(0D));
while (true) {
if (!(Lt(t_493, GetLen(GetC(tl_492, "childNodes", ref _ic514[153]))))) break;
te_494 = GetK(GetC(tl_492, "childNodes", ref _ic514[154]), t_493);
if (!(Truthy(GetC(te_494, "__tid", ref _ic514[155])))) {
SetC(te_494, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic514[156]);
}
PushC(GetC(o_471, "toasts", ref _ic514[165]), ref _mc515[56], Lit(ref _sh[14], _ln[14], GetC(te_494, "__tid", ref _ic514[157]), GetC(te_494, "textContent", ref _ic514[158]), Call(pc_42, V.Undef, GetC(GetC(te_494, "style", ref _ic514[159]), "left", ref _ic514[160])), Call(pc_42, V.Undef, GetC(GetC(te_494, "style", ref _ic514[161]), "top", ref _ic514[162])), (GetC(GetC(te_494, "style", ref _ic514[163]), "color", ref _ic514[164]) is var _t527 && Truthy(_t527) ? _t527 : ((V)("#ffffff"))), Call(cls_40, V.Undef, te_494, ((V)("yg-big")))));
PostInc(ref t_493, 1D);
}
}
}
if (SEqS(GetC(o_471, "phase", ref _ic514[166]), "intro")) {
sh_495 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
how_496 = Arr();
li_497 = (Truthy(sh_495) ? InvokeC(sh_495, "querySelectorAll", ref _mc515[57], ((V)(".yg-how li"))) : Arr());
opts_498 = Arr();
ob_499 = (Truthy(sh_495) ? InvokeC(sh_495, "querySelectorAll", ref _mc515[58], ((V)(".yg-opt"))) : Arr());
{
k_500 = ((V)(0D));
while (true) {
if (!(Lt(k_500, GetLen(li_497)))) break;
PushC(how_496, ref _mc515[59], GetC(GetK(li_497, k_500), "textContent", ref _ic514[167]));
PostInc(ref k_500, 1D);
}
}
lk2_501 = (cur_17 is var _t529 && !Truthy(_t529) ? _t529 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic514[168])));
og_502 = (Truthy((cur_17 is var _t530 && !Truthy(_t530) ? _t530 : GetC(cur_17, "options", ref _ic514[170]))) ? GetC(cur_17, "options", ref _ic514[169]) : Arr());
{
p_503 = ((V)(0D));
while (true) {
if (!(Lt(p_503, GetLen(ob_499)))) break;
PushC(opts_498, ref _mc515[60], Lit(ref _sh[15], _ln[15], GetC(GetK(ob_499, p_503), "textContent", ref _ic514[171]), Call(cls_40, V.Undef, GetK(ob_499, p_503), ((V)("on"))), (((lk2_501 is var _t532 && !Truthy(_t532) ? _t532 : GetK(og_502, p_503)) is var _t533 && !Truthy(_t533) ? _t533 : GetK(lk2_501, GetC(GetK(og_502, p_503), "id", ref _ic514[172]))) is var _t534 && Truthy(_t534) ? _t534 : ((V)("")))));
PostInc(ref p_503, 1D);
}
}
lens_504 = Arr();
ln2_505 = (cur_17 is var _t535 && !Truthy(_t535) ? _t535 : GetK(LENS_18, GetC(cur_17, "id", ref _ic514[173])));
if (Truthy(ln2_505)) {
{
m_506 = ((V)(0D));
while (true) {
if (!(Lt(m_506, GetLen(ln2_505)))) break;
PushC(lens_504, ref _mc515[61], Lit(ref _sh[16], _ln[16], GetC(GetK(ln2_505, m_506), "label", ref _ic514[174]), (SEq(m_506, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_505, m_506), "lock", ref _ic514[175]) is var _t537 && Truthy(_t537) ? _t537 : ((V)("")))));
PostInc(ref m_506, 1D);
}
}
}
SetC(o_471, "intro", Lit(ref _sh[17], _ln[17], how_496, opts_498, lens_504, Call(txt_38, V.Undef, (Truthy(sh_495) ? InvokeC(sh_495, "querySelector", ref _mc515[62], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_472, "style", ref _ic514[177]), "getPropertyValue", ref _ic514[178])) ? InvokeC(GetC(ov_472, "style", ref _ic514[176]), "getPropertyValue", ref _mc515[63], ((V)("--gc"))) : ((V)("")))), ref _ic514[179]);
} else {
if (SEqS(GetC(o_471, "phase", ref _ic514[180]), "result")) {
rc_507 = Call(qo_29, V.Undef, ((V)(".yg-res")));
st_508 = (Truthy(rc_507) ? (Truthy(InvokeC(rc_507, "querySelector", ref _mc515[65], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_507, "querySelectorAll", ref _mc515[64], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_509 = (Truthy(rc_507) ? InvokeC(rc_507, "querySelectorAll", ref _mc515[66], ((V)(".yg-btn"))) : Arr());
labels_510 = Arr();
{
r_511 = ((V)(0D));
while (true) {
if (!(Lt(r_511, GetLen(bt_509)))) break;
PushC(labels_510, ref _mc515[67], GetC(GetK(bt_509, r_511), "textContent", ref _ic514[181]));
PostInc(ref r_511, 1D);
}
}
te2_512 = Call(qo_29, V.Undef, ((V)(".yg-res-t")));
svgT_513 = (te2_512 is var _t539 && !Truthy(_t539) ? _t539 : InvokeC(te2_512, "querySelector", ref _mc515[68], ((V)("svg"))));
SetC(o_471, "result", Lit(ref _sh[18], _ln[18], (Truthy(svgT_513) ? InvokeC(svgT_513, "getAttribute", ref _mc515[69], ((V)("aria-label"))) : Call(txt_38, V.Undef, te2_512)), st_508, Call(txt_38, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-score")))), Call(txt_38, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-sub")))), Call(txt_38, V.Undef, Call(qo_29, V.Undef, ((V)(".yg-res-coins")))), labels_510), ref _ic514[182]);
}
}
return InvokeC(GV("JSON", ref _ic514[183]), "stringify", ref _mc515[70], o_471);
return default;
}, 0, "ui", false), Fn((V _self540, int _argc541, V what_547, V i_548, V _a545, V _a546, V[] _rest542) => {
MC[] _mc554 = _mc;
V sh_549 = default;
V s2_550 = default;
V r2_551 = default;
V hud_552 = default;
V all_553 = default;
if (SEqS(what_547, "play")) {
sh_549 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_549) ? InvokeC(sh_549, "querySelector", ref _mc554[71], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_547, "iback")) {
return Call(q_28, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_547, "back")) {
return Call(q_28, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_547, "opt")) {
s2_550 = Call(q_28, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_550) ? InvokeC(s2_550, "querySelectorAll", ref _mc554[72], ((V)(".yg-opt"))) : Arr()), i_548) is var _t555 && Truthy(_t555) ? _t555 : V.Null);
}
if (SEqS(what_547, "res")) {
r2_551 = Call(qo_29, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_551) ? InvokeC(r2_551, "querySelectorAll", ref _mc554[73], ((V)(".yg-btn"))) : Arr()), i_548) is var _t556 && Truthy(_t556) ? _t556 : V.Null);
}
if (SEqS(what_547, "btn")) {
hud_552 = Call(q_28, V.Undef, ((V)(".yg-hud")));
all_553 = (Truthy(hud_552) ? InvokeC(hud_552, "querySelectorAll", ref _mc554[74], ((V)("button"))) : Arr());
return (GetK(all_553, i_548) is var _t557 && Truthy(_t557) ? _t557 : V.Null);
}
if (SEqS(what_547, "pad")) {
return (GetK(Call(padBtns_39, V.Undef), i_548) is var _t558 && Truthy(_t558) ? _t558 : V.Null);
}
if (SEqS(what_547, "art")) {
return Call(q_28, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self559, int _argc560, V el_566, V _a563, V _a564, V _a565, V[] _rest561) => {
MC[] _mc567 = _mc;
if (Truthy(el_566)) {
InvokeC(el_566, "dispatchEvent", ref _mc567[75], Call(ev_37, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self568, int _argc569, V el_575, V _a572, V _a573, V _a574, V[] _rest570) => {
MC[] _mc576 = _mc;
if (Truthy(el_575)) {
InvokeC(el_575, "dispatchEvent", ref _mc576[76], Call(ev_37, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self577, int _argc578, V type_584, V x_585, V y_586, V _a583, V[] _rest579) => {
MC[] _mc589 = _mc;
IC[] _ic588 = _ic;
V inp_587 = default;
inp_587 = Call(q_28, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_587))) {
return default;
}
SetC(inp_587, "__rect", Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(0D)), GetC(Call(Y_22, V.Undef), "W", ref _ic588[184]), GetC(Call(Y_22, V.Undef), "H", ref _ic588[185])), ref _ic588[186]);
InvokeC(inp_587, "dispatchEvent", ref _mc589[77], Call(ev_37, V.Undef, type_584, x_585, y_586));
return default;
}, 3, "pointer", false), Fn((V _self590, int _argc591, V _a593, V _a594, V _a595, V _a596, V[] _rest592) => {
V s_597 = default;
s_597 = sfx_13;
sfx_13 = Arr();
return s_597;
return default;
}, 0, "sfx", false), Fn((V _self598, int _argc599, V _a601, V _a602, V _a603, V _a604, V[] _rest600) => {
MC[] _mc606 = _mc;
IC[] _ic605 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic605[187]), "getItem", ref _mc606[78], ((V)("yardgames.v1")));
} catch (System.Exception _ex607) {
V e_608 = default;
e_608 = Caught(_ex607);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self609, int _argc610, V json_616, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc618 = _mc;
IC[] _ic617 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic617[188]), "parse", ref _mc618[79], json_616) is var _t619 && Truthy(_t619) ? _t619 : NewObj(0).V);
} catch (System.Exception _ex620) {
V e_621 = default;
e_621 = Caught(_ex620);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self622, int _argc623, V json_629, V _a626, V _a627, V _a628, V[] _rest624) => {
MC[] _mc631 = _mc;
IC[] _ic630 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic630[189]), "parse", ref _mc631[80], json_629) is var _t632 && Truthy(_t632) ? _t632 : NewObj(0).V);
} catch (System.Exception _ex633) {
V e_634 = default;
e_634 = Caught(_ex633);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self635, int _argc636, V i_642, V _a639, V _a640, V _a641, V[] _rest637) => {
IC[] _ic644 = _ic;
V ln_643 = default;
ln_643 = (cur_17 is var _t645 && !Truthy(_t645) ? _t645 : GetK(LENS_18, GetC(cur_17, "id", ref _ic644[190])));
if (Truthy((((!(Truthy(ln_643)) || !(Truthy(GetK(ln_643, i_642)))) ? V.True : V.False) is var _t646 && Truthy(_t646) ? _t646 : GetC(GetK(ln_643, i_642), "lock", ref _ic644[191])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_642;
SetC(cur_17, "_len", GetC(GetK(ln_643, i_642), "len", ref _ic644[192]), ref _ic644[193]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic282[194]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic282[195]) is var _t647 && Truthy(_t647) ? _t647 : NewObj(0).V), ref _ic282[196]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
