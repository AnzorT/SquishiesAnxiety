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
        static System.Text.RegularExpressions.Regex RX19;
        static System.Text.RegularExpressions.Regex RX20;
        static System.Text.RegularExpressions.Regex RX21;
        static System.Text.RegularExpressions.Regex RX22;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
RX1 = JsRegExp.Compile(" \u00b7 $", "");
RX2 = JsRegExp.Compile(" \u00b7  \u00b7 ", "");
RX3 = JsRegExp.Compile("^ \u00b7 ", "");
RX4 = JsRegExp.Compile("You (\\d+) \u2013 (\\d+)", "");
RX5 = JsRegExp.Compile("^top ", "");
RX6 = JsRegExp.Compile(" \u00b7 \\d+ twirls$", "");
RX7 = JsRegExp.Compile("(\\d+) baskets?", "");
RX8 = JsRegExp.Compile("(\\d+) hoops?", "");
RX9 = JsRegExp.Compile("(\\d+) goals?", "");
RX10 = JsRegExp.Compile("(\\d+) laps?", "");
RX11 = JsRegExp.Compile("(\\d+) bounces?", "");
RX12 = JsRegExp.Compile("(\\d+) in the hole", "");
RX13 = JsRegExp.Compile("Hit the pool at (\\d+) km\\/h", "");
RX14 = JsRegExp.Compile("best rally (\\d+)", "");
RX15 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
RX16 = JsRegExp.Compile("translateX\\(([-\\d.e]+)%\\)", "");
RX17 = JsRegExp.Compile("translateY\\(([-\\d.e]+)%\\)", "");
RX18 = JsRegExp.Compile("scale\\(([-\\d.e]+)\\)", "");
RX19 = JsRegExp.Compile("(^|;)\\s*right\\s*:", "");
RX20 = JsRegExp.Compile("\\d+", "");
RX21 = JsRegExp.Compile("^.*Best (\\d+)$", "");
RX22 = JsRegExp.Compile("New best", "");
_ic = NewIC(237);
_mc = NewMC(90);
_sh = new Shape[23];
_ln = new string[][] {
new string[] { "n", "text", "sub" },
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "cssText" },
new string[] { "style" },
new string[] { "key", "host", "play", "destroy" },
new string[] { "ctx", "steps", "n", "best", "coins", "id", "won", "x", "y" },
new string[] { "start", "hit", "miss" },
new string[] { "ctx", "kinds", "n" },
new string[] { "start", "hit", "set" },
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
MC[] _mc325 = _mc;
IC[] _ic324 = _ic;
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
V pd_21 = default;
V f0_22 = default;
V Y_23 = default;
V qc_24 = default;
V qone_25 = default;
V qcls_26 = default;
V HOP_27 = default;
V under_28 = default;
V q_29 = default;
V qo_30 = default;
V comboNext_31 = default;
V comboPrev_32 = default;
V comboPays_33 = default;
V COMBO_34 = default;
V paid_35 = default;
V PAY_36 = default;
V earned_37 = default;
V lines_38 = default;
V COUNTS_39 = default;
V count_40 = default;
V countBest_41 = default;
V ev_42 = default;
V txt_43 = default;
V padBtns_44 = default;
V cls_45 = default;
V hook_46 = default;
V pc_47 = default;
Y_23 = Fn((V _self48, int _argc49, V _a51, V _a52, V _a53, V _a54, V[] _rest50) => {
IC[] _ic55 = _ic;
return GetC(G_8, "YardGames", ref _ic55[0]);
return default;
}, 0, "Y", false);
under_28 = Fn((V _self56, int _argc57, V e_63, V _a60, V _a61, V _a62, V[] _rest58) => {
IC[] _ic66 = _ic;
V p_64 = default;
{
p_64 = e_63;
while (true) {
if (!(Truthy(p_64))) break;
if (SEq(p_64, root_10)) {
return (true ? V.True : V.False);
}
p_64 = GetC(p_64, "parentNode", ref _ic66[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_29 = Fn((V _self67, int _argc68, V sel_74, V _a71, V _a72, V _a73, V[] _rest69) => {
MC[] _mc77 = _mc;
IC[] _ic79 = _ic;
V one_75 = default;
V e_76 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
if (!(Truthy(InvokeC(HOP_27, "call", ref _mc77[0], qone_25, sel_74)))) {
SetK(qone_25, sel_74, InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc77[1], sel_74));
SetK(qcls_26, sel_74, InvokeC(sel_74, "slice", ref _mc77[2], ((V)(1D))));
}
one_75 = GetK(qone_25, sel_74);
e_76 = (Truthy(one_75) ? GetK(qc_24, sel_74) : V.Null);
if (Truthy(((e_76 is var _t78 && !Truthy(_t78) ? _t78 : Call(under_28, V.Undef, e_76)) is var _t80 && !Truthy(_t80) ? _t80 : InvokeC(GetC(e_76, "classList", ref _ic79[2]), "contains", ref _mc77[3], GetK(qcls_26, sel_74))))) {
return e_76;
}
e_76 = InvokeC(root_10, "querySelector", ref _mc77[4], sel_74);
if (Truthy(one_75)) {
SetK(qc_24, sel_74, e_76);
}
return e_76;
return default;
}, 1, "q", false);
qo_30 = Fn((V _self81, int _argc82, V sel_88, V _a85, V _a86, V _a87, V[] _rest83) => {
MC[] _mc92 = _mc;
IC[] _ic93 = _ic;
V e_89 = default;
V ov_90 = default;
e_89 = GetK(qc_24, sel_88);
if (Truthy(((e_89 is var _t91 && !Truthy(_t91) ? _t91 : Call(under_28, V.Undef, e_89)) is var _t94 && !Truthy(_t94) ? _t94 : InvokeC(GetC(e_89, "classList", ref _ic93[3]), "contains", ref _mc92[6], InvokeC(sel_88, "slice", ref _mc92[5], ((V)(1D))))))) {
return e_89;
}
ov_90 = Call(q_29, V.Undef, ((V)(".yg-ov")));
e_89 = (Truthy(ov_90) ? InvokeC(ov_90, "querySelector", ref _mc92[7], sel_88) : V.Null);
SetK(qc_24, sel_88, e_89);
return e_89;
return default;
}, 1, "qo", false);
comboNext_31 = Fn((V _self95, int _argc96, V n_102, V _a99, V _a100, V _a101, V[] _rest97) => {
IC[] _ic106 = _ic;
V s_103 = default;
V l_104 = default;
V i_105 = default;
s_103 = GetC(cb_20, "steps", ref _ic106[4]);
l_104 = GetI(GetIdx(s_103, (ToNum(GetLen(s_103)) - 1D)), 0);
{
i_105 = ((V)(0D));
while (true) {
if (!(Lt(i_105, GetLen(s_103)))) break;
if (Lt(n_102, GetI(GetK(s_103, i_105), 0))) {
return GetI(GetK(s_103, i_105), 0);
}
PostInc(ref i_105, 1D);
}
}
return Add(l_104, ((V)((5D * (System.Math.Floor(((ToNum(n_102) - ToNum(l_104)) / 5D)) + 1D)))));
return default;
}, 1, "comboNext", false);
comboPrev_32 = Fn((V _self108, int _argc109, V n_115, V _a112, V _a113, V _a114, V[] _rest110) => {
IC[] _ic120 = _ic;
V s_116 = default;
V l_117 = default;
V p_118 = default;
V i_119 = default;
s_116 = GetC(cb_20, "steps", ref _ic120[5]);
l_117 = GetI(GetIdx(s_116, (ToNum(GetLen(s_116)) - 1D)), 0);
p_118 = ((V)(0D));
if (Ge(n_115, l_117)) {
return Add(l_117, ((V)((5D * System.Math.Floor(((ToNum(n_115) - ToNum(l_117)) / 5D))))));
}
{
i_119 = ((V)(0D));
while (true) {
if (!(Lt(i_119, GetLen(s_116)))) break;
if (Ge(n_115, GetI(GetK(s_116, i_119), 0))) {
p_118 = GetI(GetK(s_116, i_119), 0);
}
PostInc(ref i_119, 1D);
}
}
return p_118;
return default;
}, 1, "comboPrev", false);
comboPays_33 = Fn((V _self122, int _argc123, V n_129, V _a126, V _a127, V _a128, V[] _rest124) => {
IC[] _ic133 = _ic;
V s_130 = default;
V l_131 = default;
V i_132 = default;
s_130 = GetC(cb_20, "steps", ref _ic133[6]);
l_131 = GetIdx(s_130, (ToNum(GetLen(s_130)) - 1D));
{
i_132 = ((V)(0D));
while (true) {
if (!(Lt(i_132, GetLen(s_130)))) break;
if (SEq(n_129, GetI(GetK(s_130, i_132), 0))) {
return GetI(GetK(s_130, i_132), 1);
}
PostInc(ref i_132, 1D);
}
}
return ((Gt(n_129, GetI(l_131, 0)) && (((ToNum(n_129) - ToNum(GetI(l_131, 0))) % 5D) == 0D)) ? GetI(l_131, 1) : ((V)(0D)));
return default;
}, 1, "comboPays", false);
paid_35 = Fn((V _self135, int _argc136, V _a138, V _a139, V _a140, V _a141, V[] _rest137) => {
IC[] _ic145 = _ic;
V s_142 = default;
V i_143 = default;
s_142 = ((V)(0D));
{
i_143 = ((V)(0D));
while (true) {
if (!(Lt(i_143, GetLen(GetC(pd_21, "kinds", ref _ic145[7]))))) break;
s_142 = Add(s_142, ((V)((ToNum(GetK(GetC(pd_21, "n", ref _ic145[8]), i_143)) * ToNum(GetI(GetK(GetC(pd_21, "kinds", ref _ic145[9]), i_143), 2))))));
PostInc(ref i_143, 1D);
}
}
return s_142;
return default;
}, 0, "paid", false);
earned_37 = Fn((V _self146, int _argc147, V id_153, V _a150, V _a151, V _a152, V[] _rest148) => {
IC[] _ic154 = _ic;
return (Truthy((pd_21 is var _t155 && !Truthy(_t155) ? _t155 : (SEq(GetC(GetC(GetC(pd_21, "ctx", ref _ic154[10]), "G", ref _ic154[11]), "id", ref _ic154[12]), id_153) ? V.True : V.False))) ? Call(paid_35, V.Undef) : V.Null);
return default;
}, 1, "earned", false);
lines_38 = FnTup((V _self156, int _argc157, V id_163, V coins_164, V _a161, V _a162, V[] _rest158) => {
MC[] _mc171 = _mc;
IC[] _ic169 = _ic;
V o_165 = default;
V i_166 = default;
V n_167 = default;
V k_168 = default;
if ((!(Truthy(pd_21)) || !SEq(GetC(GetC(GetC(pd_21, "ctx", ref _ic169[13]), "G", ref _ic169[14]), "id", ref _ic169[15]), id_163))) {
return new Tup(Arr(((V)((SEqS(id_163, "slide") ? "Big splash" : "Coins"))), coins_164));
}
o_165 = Arr();
{
i_166 = ((V)(0D));
while (true) {
if (!(Lt(i_166, GetLen(GetC(pd_21, "kinds", ref _ic169[16]))))) break;
n_167 = GetK(GetC(pd_21, "n", ref _ic169[17]), i_166);
k_168 = GetK(GetC(pd_21, "kinds", ref _ic169[18]), i_166);
if (GtN(n_167, 0D)) {
PushC(o_165, ref _mc171[8], Arr(((V)(JsStrBuf.Begin().V(n_167).S(" ").V((SEqN(n_167, 1D) ? GetI(k_168, 0) : GetI(k_168, 1))).S(" \u00d7 ").V(GetI(k_168, 2)).End())), ((V)((ToNum(n_167) * ToNum(GetI(k_168, 2)))))));
}
PostInc(ref i_166, 1D);
}
}
if (!(Truthy(GetLen(o_165)))) {
PushC(o_165, ref _mc171[9], Arr(((V)(JsStrBuf.Begin().S("0 ").V(GetI(GetI(GetC(pd_21, "kinds", ref _ic169[19]), 0), 1)).S(" \u00d7 ").V(GetI(GetI(GetC(pd_21, "kinds", ref _ic169[20]), 0), 2)).End())), ((V)(0D))));
}
return Tup.Of(o_165);
return default;
}, 2, "lines", false);
count_40 = Fn((V _self172, int _argc173, V id_179, V sub_180, V _a177, V _a178, V[] _rest174) => {
MC[] _mc187 = _mc;
V c_181 = default;
V m_182 = default;
V n_183 = default;
V rest_184 = default;
V text_185 = default;
V p_186 = default;
c_181 = (Truthy(InvokeC(HOP_27, "call", ref _mc187[10], COUNTS_39, id_179)) ? GetK(COUNTS_39, id_179) : V.Null);
m_182 = (c_181 is var _t189 && !Truthy(_t189) ? _t189 : InvokeC(GetI(c_181, 0), "exec", ref _mc187[11], (sub_180 is var _t188 && Truthy(_t188) ? _t188 : ((V)("")))));
if (!(Truthy(m_182))) {
return V.Null;
}
n_183 = ((V)(ToNum(GetI(m_182, 1))));
rest_184 = InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(sub_180, "replace", ref _mc187[12], GetI(m_182, 0), ((V)(""))), "replace", ref _mc187[13], NewRegExp(RX3, "^ \u00b7 ", ""), ((V)(""))), "replace", ref _mc187[14], NewRegExp(RX2, " \u00b7  \u00b7 ", ""), ((V)(" \u00b7 "))), "replace", ref _mc187[15], NewRegExp(RX1, " \u00b7 $", ""), ((V)(""))), "trim", ref _mc187[16]);
text_185 = Add(n_183, (SEqN(n_183, 1D) ? GetI(c_181, 1) : GetI(c_181, 2)));
if (SEqS(id_179, "pong")) {
p_186 = InvokeC(NewRegExp(RX4, "You (\\d+) \u2013 (\\d+)", ""), "exec", ref _mc187[17], sub_180);
text_185 = ((V)((Truthy(p_186) ? JsStrBuf.Begin().V(GetI(p_186, 1)).S(" \u2013 ").V(GetI(p_186, 2)).End() : "")));
rest_184 = ((V)(JsStrBuf.Begin().S("Longest rally ").V(n_183).End()));
}
if (SEqS(id_179, "slide")) {
rest_184 = InvokeC(rest_184, "replace", ref _mc187[18], NewRegExp(RX5, "^top ", ""), ((V)("Top speed ")));
}
if (SEqS(id_179, "tramp")) {
rest_184 = InvokeC(rest_184, "replace", ref _mc187[19], NewRegExp(RX6, " \u00b7 \\d+ twirls$", ""), ((V)("")));
}
if ((SEqS(id_179, "corn") || SEqS(id_179, "hop"))) {
rest_184 = ((V)(""));
}
return Lit(ref _sh[0], _ln[0], n_183, text_185, rest_184);
return default;
}, 2, "count", false);
countBest_41 = Fn((V _self190, int _argc191, V save_197, V id_198, V _a195, V _a196, V[] _rest192) => {
IC[] _ic200 = _ic;
V n_199 = default;
n_199 = (GetC(save_197, "counts", ref _ic200[21]) is var _t201 && !Truthy(_t201) ? _t201 : GetK(GetC(save_197, "counts", ref _ic200[22]), id_198));
return (n_199 is var _t204 && Truthy(_t204) ? _t204 : ((V)((Truthy((((SEqS(id_198, "climb") ? V.True : V.False) is var _t202 && !Truthy(_t202) ? _t202 : GetC(save_197, "best", ref _ic200[25])) is var _t203 && !Truthy(_t203) ? _t203 : GetC(GetC(save_197, "best", ref _ic200[26]), "climb", ref _ic200[27]))) ? System.Math.Floor((ToNum(GetC(GetC(save_197, "best", ref _ic200[23]), "climb", ref _ic200[24])) / 2D)) : 0D))));
return default;
}, 2, "countBest", false);
ev_42 = Fn((V _self205, int _argc206, V type_212, V x_213, V y_214, V _a211, V[] _rest207) => {
return Lit(ref _sh[1], _ln[1], type_212, (x_213 is var _t215 && Truthy(_t215) ? _t215 : ((V)(0D))), (y_214 is var _t216 && Truthy(_t216) ? _t216 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_22, f0_22);
return default;
}, 3, "ev", false);
txt_43 = Fn((V _self217, int _argc218, V el_224, V _a221, V _a222, V _a223, V[] _rest219) => {
IC[] _ic225 = _ic;
return (Truthy(el_224) ? GetC(el_224, "textContent", ref _ic225[28]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_44 = Fn((V _self226, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc241 = _mc;
IC[] _ic238 = _ic;
V st_233 = default;
V k_234 = default;
V o_235 = default;
V i_236 = default;
V j_237 = default;
st_233 = Call(q_29, V.Undef, ((V)(".yg-stage")));
k_234 = (Truthy(st_233) ? GetC(st_233, "childNodes", ref _ic238[29]) : Arr());
o_235 = Arr();
{
i_236 = ((V)(0D));
while (true) {
if (!(Lt(i_236, GetLen(k_234)))) break;
if (Truthy(Call(cls_45, V.Undef, GetK(k_234, i_236), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_234, i_236), "style", ref _ic238[30]), "display", ref _ic238[31]), "none")) {
return o_235;
}
{
j_237 = ((V)(0D));
while (true) {
if (!(Lt(j_237, GetLen(GetC(GetK(k_234, i_236), "childNodes", ref _ic238[32]))))) break;
if (Truthy(Call(cls_45, V.Undef, GetK(GetC(GetK(k_234, i_236), "childNodes", ref _ic238[33]), j_237), ((V)("ygs-btn"))))) {
PushC(o_235, ref _mc241[20], GetK(GetC(GetK(k_234, i_236), "childNodes", ref _ic238[34]), j_237));
}
PostInc(ref j_237, 1D);
}
}
return o_235;
}
PostInc(ref i_236, 1D);
}
}
return o_235;
return default;
}, 0, "padBtns", false);
cls_45 = Fn((V _self242, int _argc243, V el_249, V c_250, V _a247, V _a248, V[] _rest244) => {
MC[] _mc253 = _mc;
IC[] _ic251 = _ic;
return (!(!(Truthy(((el_249 is var _t252 && !Truthy(_t252) ? _t252 : GetC(el_249, "classList", ref _ic251[35])) is var _t254 && !Truthy(_t254) ? _t254 : InvokeC(GetC(el_249, "classList", ref _ic251[36]), "contains", ref _mc253[21], c_250))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_46 = Fn((V _self255, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc283 = _mc;
IC[] _ic265 = _ic;
V y_262 = default;
V mkC_263 = default;
y_262 = Call(Y_23, V.Undef);
if (Truthy(((!(Truthy(y_262)) ? V.True : V.False) is var _t264 && Truthy(_t264) ? _t264 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
SetC(y_262, "combo", COMBO_34, ref _ic265[37]);
SetC(y_262, "count", count_40, ref _ic265[38]);
SetC(y_262, "countBest", countBest_41, ref _ic265[39]);
SetC(y_262, "pay", PAY_36, ref _ic265[40]);
SetC(y_262, "earned", earned_37, ref _ic265[41]);
InvokeC(Object_keys(GetC(y_262, "SFX", ref _ic265[43])), "forEach", ref _mc283[23], Fn((V _self266, int _argc267, V k_273, V _a270, V _a271, V _a272, V[] _rest268) => {
IC[] _ic282 = _ic;
SetK(GetC(y_262, "SFX", ref _ic282[42]), k_273, Fn((V _self274, int _argc275, V _a277, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc281 = _mc;
PushC(sfx_13, ref _mc281[22], k_273);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
mkC_263 = GetC(y_262, "creature", ref _ic265[44]);
SetC(y_262, "creature", Fn((V _self284, int _argc285, V layer_291, V key_292, V o_293, V _a290, V[] _rest286) => {
MC[] _mc297 = _mc;
IC[] _ic295 = _ic;
V c_294 = default;
if (Truthy(((layer_291 is var _t296 && !Truthy(_t296) ? _t296 : GetC(layer_291, "classList", ref _ic295[45])) is var _t298 && !Truthy(_t298) ? _t298 : InvokeC(GetC(layer_291, "classList", ref _ic295[46]), "contains", ref _mc297[24], ((V)("yg-me-st")))))) {
return Lit(ref _sh[4], _ln[4], key_292, Lit(ref _sh[3], _ln[3], Lit(ref _sh[2], _ln[2], ((V)("")))), Fn((V _self299, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
return _self299;
return default;
}, 0, "play", false), Fn((V _self306, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {

return default;
}, 0, "destroy", false));
}
c_294 = InvokeC(mkC_263, "call", ref _mc297[25], y_262, layer_291, key_292, o_293);
if (Truthy(((c_294 is var _t313 && !Truthy(_t313) ? _t313 : GetC(c_294, "host", ref _ic295[47])) is var _t314 && !Truthy(_t314) ? _t314 : GetC(c_294, "I", ref _ic295[48])))) {
SetC(GetC(c_294, "host", ref _ic295[50]), "__sqI", GetC(c_294, "I", ref _ic295[49]), ref _ic295[51]);
}
return c_294;
return default;
}, 3, "", false), ref _ic265[52]);
return default;
}, 0, "hook", false);
pc_47 = Fn((V _self315, int _argc316, V v_322, V _a319, V _a320, V _a321, V[] _rest317) => {
V n_323 = default;
n_323 = ((V)(ParseFloat(v_322)));
return (double.IsNaN(ToNum(n_323)) ? ((V)(0D)) : n_323);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic324[53]) is var _t326 && !Truthy(_t326) ? _t326 : InvokeC(G_8, "__readFile", ref _mc325[26], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic324[54]), "setItem", ref _mc325[27], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex327) {
V e_328 = default;
e_328 = Caught(_ex327);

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
pd_21 = V.Null;
f0_22 = Fn((V _self329, int _argc330, V _a332, V _a333, V _a334, V _a335, V[] _rest331) => {

return default;
}, 0, "", false);
qc_24 = NewObj(0).V;
qone_25 = NewObj(0).V;
qcls_26 = NewObj(0).V;
HOP_27 = GetC(GetC(GV("Object", ref _ic324[55]), "prototype", ref _ic324[56]), "hasOwnProperty", ref _ic324[57]);
COMBO_34 = Lit(ref _sh[6], _ln[6], Fn((V _self336, int _argc337, V ctx_343, V steps_344, V _a341, V _a342, V[] _rest338) => {
cb_20 = Lit(ref _sh[5], _ln[5], ctx_343, steps_344, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
return default;
}, 2, "start", false), Fn((V _self345, int _argc346, V x_352, V y_353, V _a350, V _a351, V[] _rest347) => {
IC[] _ic357 = _ic;
V c_354 = default;
V own_355 = default;
V won_356 = default;
if ((!(Truthy(cb_20)) || !(Truthy(GetC(GetC(cb_20, "ctx", ref _ic357[58]), "playing", ref _ic357[59]))))) {
return ((V)(0D));
}
IncM(cb_20, "n", 1D, false);
if (Gt(GetC(cb_20, "n", ref _ic357[60]), GetC(cb_20, "best", ref _ic357[61]))) {
SetC(cb_20, "best", GetC(cb_20, "n", ref _ic357[62]), ref _ic357[63]);
}
c_354 = GetC(cb_20, "ctx", ref _ic357[64]);
own_355 = (Truthy((pd_21 is var _t359 && !Truthy(_t359) ? _t359 : (SEq(GetC(pd_21, "ctx", ref _ic357[68]), c_354) ? V.True : V.False))) ? Call(paid_35, V.Undef) : ((V)(Round((ToNum(GetC(c_354, "score", ref _ic357[65])) * ToNum((GetC(GetC(c_354, "G", ref _ic357[66]), "coinK", ref _ic357[67]) is var _t358 && Truthy(_t358) ? _t358 : ((V)(1D)))))))));
won_356 = ((V)(Max(0D, Min(ToNum(Call(comboPays_33, V.Undef, GetC(cb_20, "n", ref _ic357[69]))), (ToNum(own_355) - ToNum(GetC(cb_20, "coins", ref _ic357[70])))))));
if (GtN(won_356, 0D)) {
OpSetC(cb_20, "coins", 0, won_356, ref _ic357[71]);
SetC(cb_20, "won", won_356, ref _ic357[72]);
IncM(cb_20, "id", 1D, false);
SetC(cb_20, "x", x_352, ref _ic357[73]);
SetC(cb_20, "y", y_353, ref _ic357[74]);
}
return won_356;
return default;
}, 2, "hit", false), Fn((V _self360, int _argc361, V _a363, V _a364, V _a365, V _a366, V[] _rest362) => {
IC[] _ic367 = _ic;
if (Truthy(cb_20)) {
SetC(cb_20, "n", ((V)(0D)), ref _ic367[75]);
}
return default;
}, 0, "miss", false));
PAY_36 = Lit(ref _sh[8], _ln[8], Fn((V _self368, int _argc369, V ctx_375, V kinds_376, V _a373, V _a374, V[] _rest370) => {
MC[] _mc384 = _mc;
pd_21 = Lit(ref _sh[7], _ln[7], ctx_375, kinds_376, InvokeC(kinds_376, "map", ref _mc384[28], Fn((V _self377, int _argc378, V _a380, V _a381, V _a382, V _a383, V[] _rest379) => {
return ((V)(0D));
return default;
}, 0, "", false)));
return default;
}, 2, "start", false), Fn((V _self385, int _argc386, V i_392, V x_393, V y_394, V _a391, V[] _rest387) => {
MC[] _mc396 = _mc;
IC[] _ic395 = _ic;
if ((!(Truthy(pd_21)) || !(Truthy(GetC(GetC(pd_21, "ctx", ref _ic395[76]), "playing", ref _ic395[77]))))) {
return default;
}
IncK(GetC(pd_21, "n", ref _ic395[78]), i_392, 1D, false);
if (!x_393.IsNullish) {
InvokeC(GetC(pd_21, "ctx", ref _ic395[80]), "toast", ref _mc396[29], ((V)(JsStrBuf.Begin().S("+").V(GetI(GetK(GetC(pd_21, "kinds", ref _ic395[79]), i_392), 2)).S(" coins").End())), x_393, y_394, ((V)("#ffd84a")));
}
return default;
}, 3, "hit", false), Fn((V _self397, int _argc398, V i_404, V n_405, V _a402, V _a403, V[] _rest399) => {
IC[] _ic406 = _ic;
if ((!(Truthy(pd_21)) || SEq(GetK(GetC(pd_21, "n", ref _ic406[81]), i_404), n_405))) {
return (false ? V.True : V.False);
}
SetK(GetC(pd_21, "n", ref _ic406[82]), i_404, n_405);
return (true ? V.True : V.False);
return default;
}, 2, "set", false));
COUNTS_39 = Lit(ref _sh[9], _ln[9], Arr(NewRegExp(RX7, "(\\d+) baskets?", ""), ((V)(" basket")), ((V)(" baskets"))), Arr(NewRegExp(RX8, "(\\d+) hoops?", ""), ((V)(" hoop")), ((V)(" hoops"))), Arr(NewRegExp(RX9, "(\\d+) goals?", ""), ((V)(" goal")), ((V)(" goals"))), Arr(NewRegExp(RX10, "(\\d+) laps?", ""), ((V)(" lap")), ((V)(" laps"))), Arr(NewRegExp(RX11, "(\\d+) bounces?", ""), ((V)(" bounce")), ((V)(" bounces"))), Arr(NewRegExp(RX12, "(\\d+) in the hole", ""), ((V)(" in the hole")), ((V)(" in the hole"))), Arr(NewRegExp(RX13, "Hit the pool at (\\d+) km\\/h", ""), ((V)(" km/h")), ((V)(" km/h"))), Arr(NewRegExp(RX14, "best rally (\\d+)", ""), ((V)("")), ((V)(""))));
SetC(G_8, "__yard", Lit(ref _sh[22], _ln[22], Fn((V _self407, int _argc408, V id_414, V key_415, V lite_416, V _a413, V[] _rest409) => {
MC[] _mc438 = _mc;
IC[] _ic428 = _ic;
V y_417 = default;
V g_418 = default;
V lk_419 = default;
V own_420 = default;
V ln_421 = default;
V j_422 = default;
V SQ_423 = default;
V c_424 = default;
V picks_425 = default;
V i_426 = default;
V hub0_427 = default;
Call(hook_46, V.Undef);
y_417 = Call(Y_23, V.Undef);
if ((!(Truthy(y_417)) || !(Truthy(GetC(y_417, "mount", ref _ic428[83]))))) {
return (false ? V.True : V.False);
}
SetC(y_417, "camLite", (!SEq(lite_416, (false ? V.True : V.False)) ? V.True : V.False), ref _ic428[84]);
g_418 = GetI(InvokeC(GetC(y_417, "GAMES", ref _ic428[86]), "filter", ref _mc438[30], Fn((V _self429, int _argc430, V x_436, V _a433, V _a434, V _a435, V[] _rest431) => {
IC[] _ic437 = _ic;
return (SEq(GetC(x_436, "id", ref _ic437[85]), id_414) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_418))) {
return (false ? V.True : V.False);
}
cur_17 = g_418;
lk_419 = GetK(LOCKS_16, id_414);
if (Truthy((GetC(g_418, "options", ref _ic428[87]) is var _t439 && !Truthy(_t439) ? _t439 : lk_419))) {
own_420 = InvokeC(Object_keys(lk_419), "filter", ref _mc438[32], Fn((V _self440, int _argc441, V k_447, V _a444, V _a445, V _a446, V[] _rest442) => {
MC[] _mc458 = _mc;
IC[] _ic457 = _ic;
return ((!(Truthy(GetK(lk_419, k_447))) ? V.True : V.False) is var _t459 && !Truthy(_t459) ? _t459 : InvokeC(GetC(g_418, "options", ref _ic457[89]), "some", ref _mc458[31], Fn((V _self448, int _argc449, V o_455, V _a452, V _a453, V _a454, V[] _rest450) => {
IC[] _ic456 = _ic;
return (SEq(GetC(o_455, "id", ref _ic456[88]), k_447) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_420))) {
SetC(g_418, "_opt", GetI(own_420, 0), ref _ic428[90]);
}
}
ln_421 = GetK(LENS_18, id_414);
lenI_19 = ((V)((-1D)));
SetC(g_418, "_len", V.Null, ref _ic428[91]);
if (Truthy(ln_421)) {
{
j_422 = ((V)((ToNum(GetLen(ln_421)) - 1D)));
while (true) {
if (!(GeN(j_422, 0D))) break;
if (!(Truthy(GetC(GetK(ln_421, j_422), "lock", ref _ic428[92])))) {
lenI_19 = j_422;
SetC(g_418, "_len", GetC(GetK(ln_421, j_422), "len", ref _ic428[93]), ref _ic428[94]);
break;
}
PostInc(ref j_422, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic428[95]), "createElement", ref _mc438[33], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic428[96]);
InvokeC(GetC(GV("document", ref _ic428[97]), "body", ref _ic428[98]), "appendChild", ref _mc438[34], root_10);
}
sfx_13 = Arr();
cb_20 = V.Null;
pd_21 = V.Null;
app_11 = InvokeC(y_417, "mount", ref _mc438[35], root_10);
SQ_423 = GetC(G_8, "SquishSquad", ref _ic428[99]);
c_424 = (Truthy((SQ_423 is var _t471 && !Truthy(_t471) ? _t471 : GetC(SQ_423, "ROSTER", ref _ic428[102]))) ? GetI(InvokeC(GetC(SQ_423, "ROSTER", ref _ic428[101]), "filter", ref _mc438[36], Fn((V _self461, int _argc462, V x_468, V _a465, V _a466, V _a467, V[] _rest463) => {
IC[] _ic469 = _ic;
return (x_468 is var _t470 && !Truthy(_t470) ? _t470 : (SEq(GetC(x_468, "key", ref _ic469[100]), key_415) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_424)) {
picks_425 = InvokeC(root_10, "querySelectorAll", ref _mc438[37], ((V)(".yg-pick")));
{
i_426 = ((V)(0D));
while (true) {
if (!(Lt(i_426, GetLen(picks_425)))) break;
if (SEq(GetC(GetK(picks_425, i_426), "title", ref _ic428[103]), GetC(c_424, "name", ref _ic428[104]))) {
InvokeC(GetK(picks_425, i_426), "dispatchEvent", ref _mc438[38], Call(ev_42, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_426, 1D);
}
}
}
hub0_427 = GetC(app_11, "hub", ref _ic428[105]);
SetC(app_11, "hub", Fn((V _self473, int _argc474, V _a476, V _a477, V _a478, V _a479, V[] _rest475) => {
Call(hub0_427, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic428[106]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc438[39], g_418);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self480, int _argc481, V _a483, V _a484, V _a485, V _a486, V[] _rest482) => {
MC[] _mc488 = _mc;
if (Truthy((app_11 is var _t487 && !Truthy(_t487) ? _t487 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc488[40]);
} catch (System.Exception _ex489) {
V e_490 = default;
e_490 = Caught(_ex489);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self491, int _argc492, V _a494, V _a495, V _a496, V _a497, V[] _rest493) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self498, int _argc499, V _a501, V _a502, V _a503, V _a504, V[] _rest500) => {
IC[] _ic506 = _ic;
V st_505 = default;
st_505 = Call(q_29, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_505) ? GetC(st_505, "childNodes", ref _ic506[107]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self507, int _argc508, V h_514, V _a511, V _a512, V _a513, V[] _rest509) => {
MC[] _mc520 = _mc;
IC[] _ic518 = _ic;
V s_515 = default;
V m_516 = default;
V o_517 = default;
s_515 = GetC(h_514, "style", ref _ic518[108]);
m_516 = InvokeC(NewRegExp(RX15, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc520[41], (GetC(s_515, "transform", ref _ic518[109]) is var _t519 && Truthy(_t519) ? _t519 : ((V)(""))));
o_517 = InvokeC((GetC(s_515, "transformOrigin", ref _ic518[110]) is var _t521 && Truthy(_t521) ? _t521 : ((V)("50% 93%"))), "split", ref _mc520[42], ((V)(" ")));
return Arr(Call(pc_47, V.Undef, GetC(s_515, "left", ref _ic518[111])), Call(pc_47, V.Undef, GetC(s_515, "top", ref _ic518[112])), Call(pc_47, V.Undef, GetC(s_515, "width", ref _ic518[113])), Call(pc_47, V.Undef, GetC(s_515, "height", ref _ic518[114])), ((V)((Truthy(m_516) ? ToNum(GetI(m_516, 1)) : 0D))), Call(pc_47, V.Undef, GetI(o_517, 0)), Call(pc_47, V.Undef, GetI(o_517, 1)), (((V)(ToNum(GetC(s_515, "zIndex", ref _ic518[115])))) is var _t522 && Truthy(_t522) ? _t522 : ((V)(0D))), ((V)((SEqS(GetC(s_515, "visibility", ref _ic518[116]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_515, "display", ref _ic518[117]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self523, int _argc524, V el_530, V _a527, V _a528, V _a529, V[] _rest525) => {
MC[] _mc542 = _mc;
IC[] _ic539 = _ic;
V s_531 = default;
V t_532 = default;
V op_533 = default;
V no_534 = default;
V tx_535 = default;
V ty_536 = default;
V sc_537 = default;
V o_538 = default;
s_531 = GetC(el_530, "style", ref _ic539[118]);
t_532 = (GetC(s_531, "transform", ref _ic539[119]) is var _t540 && Truthy(_t540) ? _t540 : ((V)("")));
op_533 = GetC(s_531, "opacity", ref _ic539[120]);
no_534 = ((SEqS(op_533, "") || op_533.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_532)) ? V.True : V.False) is var _t541 && !Truthy(_t541) ? _t541 : no_534))) {
return ((V)(0D));
}
tx_535 = InvokeC(NewRegExp(RX16, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc542[43], t_532);
ty_536 = InvokeC(NewRegExp(RX17, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc542[44], t_532);
sc_537 = InvokeC(NewRegExp(RX18, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc542[45], t_532);
o_538 = InvokeC((GetC(s_531, "transformOrigin", ref _ic539[121]) is var _t543 && Truthy(_t543) ? _t543 : ((V)("50% 50%"))), "split", ref _mc542[46], ((V)(" ")));
return Arr(((V)((Truthy(tx_535) ? ToNum(GetI(tx_535, 1)) : 0D))), ((V)((Truthy(ty_536) ? ToNum(GetI(ty_536, 1)) : 0D))), ((V)((Truthy(sc_537) ? ToNum(GetI(sc_537, 1)) : 1D))), Call(pc_47, V.Undef, GetI(o_538, 0)), Call(pc_47, V.Undef, (GetI(o_538, 1) is var _t544 && Truthy(_t544) ? _t544 : ((V)("50%")))), ((V)((Truthy(no_534) ? 1D : ToNum(op_533)))));
return default;
}, 1, "layer", false), Fn((V _self545, int _argc546, V _a548, V _a549, V _a550, V _a551, V[] _rest547) => {
MC[] _mc598 = _mc;
IC[] _ic597 = _ic;
V y_552 = default;
V o_553 = default;
V ov_554 = default;
V oc_555 = default;
V tm_556 = default;
V scE_557 = default;
V hh_558 = default;
V ha_559 = default;
V hud_560 = default;
V i_561 = default;
V e_562 = default;
V spans_563 = default;
V kids_564 = default;
V j_565 = default;
V bs_566 = default;
V btns_567 = default;
V b_568 = default;
V ic_569 = default;
V bl_570 = default;
V pb_571 = default;
V pk_572 = default;
V pi_573 = default;
V tl_574 = default;
V t_575 = default;
V te_576 = default;
V sh_577 = default;
V how_578 = default;
V li_579 = default;
V opts_580 = default;
V ob_581 = default;
V k_582 = default;
V lk2_583 = default;
V og_584 = default;
V p_585 = default;
V lens_586 = default;
V ln2_587 = default;
V m_588 = default;
V rc_589 = default;
V st_590 = default;
V bt_591 = default;
V labels_592 = default;
V r_593 = default;
V te2_594 = default;
V svgT_595 = default;
V hp_596 = default;
y_552 = Call(Y_23, V.Undef);
o_553 = Lit(ref _sh[10], _ln[10], GetC(y_552, "W", ref _ic597[122]), GetC(y_552, "H", ref _ic597[123]));
ov_554 = Call(q_29, V.Undef, ((V)(".yg-ov")));
oc_555 = (Truthy(ov_554) ? GetC(ov_554, "className", ref _ic597[124]) : ((V)("")));
SetC(o_553, "phase", ((V)((GeN(InvokeC(oc_555, "indexOf", ref _mc598[49], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_555, "indexOf", ref _mc598[48], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_554, "querySelector", ref _mc598[47], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic597[125]);
tm_556 = Call(q_29, V.Undef, ((V)(".yg-time")));
scE_557 = Call(q_29, V.Undef, ((V)(".yg-score")));
SetC(o_553, "ttl", Call(txt_43, V.Undef, Call(q_29, V.Undef, ((V)(".yg-ttl")))), ref _ic597[126]);
SetC(o_553, "score", (Truthy((scE_557 is var _t599 && !Truthy(_t599) ? _t599 : (SEqS(GetC(GetC(scE_557, "style", ref _ic597[127]), "display", ref _ic597[128]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_43, V.Undef, scE_557)), ref _ic597[129]);
SetC(o_553, "time", (Truthy((tm_556 is var _t600 && !Truthy(_t600) ? _t600 : (!SEqS(GetC(GetC(tm_556, "style", ref _ic597[130]), "display", ref _ic597[131]), "none") ? V.True : V.False))) ? Call(txt_43, V.Undef, tm_556) : ((V)(""))), ref _ic597[132]);
SetC(o_553, "hurry", Call(cls_45, V.Undef, tm_556, ((V)("yg-hurry"))), ref _ic597[133]);
SetC(o_553, "hint", Call(txt_43, V.Undef, Call(q_29, V.Undef, ((V)(".yg-hint")))), ref _ic597[134]);
hh_558 = Call(q_29, V.Undef, ((V)(".yg-hud")));
ha_559 = (Truthy(hh_558) ? InvokeC(hh_558, "getAttribute", ref _mc598[50], ((V)("data-hearts"))) : V.Null);
SetC(o_553, "hearts", ((V)(((ha_559.IsNullish || SEqS(ha_559, "")) ? (-1D) : ToNum(ha_559)))), ref _ic597[135]);
SetC(o_553, "icon", (Truthy(tm_556) ? (InvokeC(tm_556, "getAttribute", ref _mc598[51], ((V)("data-icon"))) is var _t601 && Truthy(_t601) ? _t601 : ((V)(""))) : ((V)(""))), ref _ic597[136]);
if (Truthy(cb_20)) {
SetC(o_553, "combo", Lit(ref _sh[11], _ln[11], GetC(cb_20, "n", ref _ic597[137]), GetC(cb_20, "best", ref _ic597[138]), GetC(cb_20, "coins", ref _ic597[139]), GetC(cb_20, "id", ref _ic597[140]), GetC(cb_20, "won", ref _ic597[141]), GetC(cb_20, "x", ref _ic597[142]), GetC(cb_20, "y", ref _ic597[143]), Call(comboPrev_32, V.Undef, GetC(cb_20, "n", ref _ic597[144])), Call(comboNext_31, V.Undef, GetC(cb_20, "n", ref _ic597[145]))), ref _ic597[146]);
}
SetC(o_553, "extra", Arr(), ref _ic597[147]);
hud_560 = Call(q_29, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_560)) {
{
i_561 = ((V)(0D));
while (true) {
if (!(Lt(i_561, GetLen(GetC(hud_560, "childNodes", ref _ic597[148]))))) break;
e_562 = GetK(GetC(hud_560, "childNodes", ref _ic597[149]), i_561);
if (Truthy((((!(Truthy(GetC(e_562, "classList", ref _ic597[150]))) ? V.True : V.False) is var _t603 && Truthy(_t603) ? _t603 : Call(cls_45, V.Undef, e_562, ((V)("yg-top")))) is var _t604 && Truthy(_t604) ? _t604 : Call(cls_45, V.Undef, e_562, ((V)("yg-hint")))))) {
goto _cont602;
}
if (Truthy(Call(cls_45, V.Undef, e_562, ((V)("yg-pill"))))) {
spans_563 = Arr();
kids_564 = GetC(e_562, "childNodes", ref _ic597[151]);
{
j_565 = ((V)(0D));
while (true) {
if (!(Lt(j_565, GetLen(kids_564)))) break;
if (SEqN(GetC(GetK(kids_564, j_565), "nodeType", ref _ic597[152]), 1D)) {
PushC(spans_563, ref _mc598[52], Arr(GetC(GetK(kids_564, j_565), "textContent", ref _ic597[153]), (GetC(GetC(GetK(kids_564, j_565), "style", ref _ic597[154]), "color", ref _ic597[155]) is var _t606 && Truthy(_t606) ? _t606 : ((V)("")))));
}
PostInc(ref j_565, 1D);
}
}
PushC(GetC(o_553, "extra", ref _ic597[159]), ref _mc598[53], Lit(ref _sh[12], _ln[12], ((V)("pill")), GetC(GetC(e_562, "style", ref _ic597[156]), "cssText", ref _ic597[157]), GetC(e_562, "textContent", ref _ic597[158]), spans_563));
} else {
bs_566 = Arr();
btns_567 = InvokeC(e_562, "querySelectorAll", ref _mc598[54], ((V)("button")));
{
b_568 = ((V)(0D));
while (true) {
if (!(Lt(b_568, GetLen(btns_567)))) break;
ic_569 = InvokeC(GetK(btns_567, b_568), "querySelector", ref _mc598[55], ((V)("svg")));
bl_570 = GetIdx(GetC(GetK(btns_567, b_568), "childNodes", ref _ic597[160]), (ToNum(GetLen(GetC(GetK(btns_567, b_568), "childNodes", ref _ic597[161]))) - 1D));
PushC(bs_566, ref _mc598[56], Lit(ref _sh[13], _ln[13], (Truthy(bl_570) ? GetC(bl_570, "textContent", ref _ic597[162]) : ((V)(""))), GetC(GetC(GetK(btns_567, b_568), "style", ref _ic597[163]), "color", ref _ic597[164]), GetC(GetC(GetK(btns_567, b_568), "style", ref _ic597[165]), "cssText", ref _ic597[166]), (Truthy(ic_569) ? GetC(ic_569, "outerHTML", ref _ic597[167]) : ((V)("")))));
PostInc(ref b_568, 1D);
}
}
PushC(GetC(o_553, "extra", ref _ic597[170]), ref _mc598[57], Lit(ref _sh[14], _ln[14], ((V)("buttons")), GetC(GetC(e_562, "style", ref _ic597[168]), "cssText", ref _ic597[169]), bs_566));
}
_cont602: ;
PostInc(ref i_561, 1D);
}
}
}
SetC(o_553, "pad", Arr(), ref _ic597[171]);
pb_571 = Call(padBtns_44, V.Undef);
{
pk_572 = ((V)(0D));
while (true) {
if (!(Lt(pk_572, GetLen(pb_571)))) break;
pi_573 = InvokeC(GetK(pb_571, pk_572), "querySelector", ref _mc598[58], ((V)("svg")));
PushC(GetC(o_553, "pad", ref _ic597[175]), ref _mc598[60], Lit(ref _sh[15], _ln[15], ((V)((Truthy(InvokeC(NewRegExp(RX19, "(^|;)\\s*right\\s*:", ""), "test", ref _mc598[59], GetC(GetC(GetK(pb_571, pk_572), "style", ref _ic597[172]), "cssText", ref _ic597[173]))) ? 1D : 0D))), (Truthy(pi_573) ? GetC(pi_573, "outerHTML", ref _ic597[174]) : ((V)("")))));
PostInc(ref pk_572, 1D);
}
}
SetC(o_553, "toasts", Arr(), ref _ic597[176]);
tl_574 = Call(q_29, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_574)) {
{
t_575 = ((V)(0D));
while (true) {
if (!(Lt(t_575, GetLen(GetC(tl_574, "childNodes", ref _ic597[177]))))) break;
te_576 = GetK(GetC(tl_574, "childNodes", ref _ic597[178]), t_575);
if (!(Truthy(GetC(te_576, "__tid", ref _ic597[179])))) {
SetC(te_576, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic597[180]);
}
PushC(GetC(o_553, "toasts", ref _ic597[189]), ref _mc598[61], Lit(ref _sh[16], _ln[16], GetC(te_576, "__tid", ref _ic597[181]), GetC(te_576, "textContent", ref _ic597[182]), Call(pc_47, V.Undef, GetC(GetC(te_576, "style", ref _ic597[183]), "left", ref _ic597[184])), Call(pc_47, V.Undef, GetC(GetC(te_576, "style", ref _ic597[185]), "top", ref _ic597[186])), (GetC(GetC(te_576, "style", ref _ic597[187]), "color", ref _ic597[188]) is var _t610 && Truthy(_t610) ? _t610 : ((V)("#ffffff"))), Call(cls_45, V.Undef, te_576, ((V)("yg-big")))));
PostInc(ref t_575, 1D);
}
}
}
if (SEqS(GetC(o_553, "phase", ref _ic597[190]), "intro")) {
sh_577 = Call(q_29, V.Undef, ((V)(".yg-isheet")));
how_578 = Arr();
li_579 = (Truthy(sh_577) ? InvokeC(sh_577, "querySelectorAll", ref _mc598[62], ((V)(".yg-how li"))) : Arr());
opts_580 = Arr();
ob_581 = (Truthy(sh_577) ? InvokeC(sh_577, "querySelectorAll", ref _mc598[63], ((V)(".yg-opt"))) : Arr());
{
k_582 = ((V)(0D));
while (true) {
if (!(Lt(k_582, GetLen(li_579)))) break;
PushC(how_578, ref _mc598[64], GetC(GetK(li_579, k_582), "textContent", ref _ic597[191]));
PostInc(ref k_582, 1D);
}
}
lk2_583 = (cur_17 is var _t612 && !Truthy(_t612) ? _t612 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic597[192])));
og_584 = (Truthy((cur_17 is var _t613 && !Truthy(_t613) ? _t613 : GetC(cur_17, "options", ref _ic597[194]))) ? GetC(cur_17, "options", ref _ic597[193]) : Arr());
{
p_585 = ((V)(0D));
while (true) {
if (!(Lt(p_585, GetLen(ob_581)))) break;
PushC(opts_580, ref _mc598[65], Lit(ref _sh[17], _ln[17], GetC(GetK(ob_581, p_585), "textContent", ref _ic597[195]), Call(cls_45, V.Undef, GetK(ob_581, p_585), ((V)("on"))), (((lk2_583 is var _t615 && !Truthy(_t615) ? _t615 : GetK(og_584, p_585)) is var _t616 && !Truthy(_t616) ? _t616 : GetK(lk2_583, GetC(GetK(og_584, p_585), "id", ref _ic597[196]))) is var _t617 && Truthy(_t617) ? _t617 : ((V)("")))));
PostInc(ref p_585, 1D);
}
}
lens_586 = Arr();
ln2_587 = (cur_17 is var _t618 && !Truthy(_t618) ? _t618 : GetK(LENS_18, GetC(cur_17, "id", ref _ic597[197])));
if (Truthy(ln2_587)) {
{
m_588 = ((V)(0D));
while (true) {
if (!(Lt(m_588, GetLen(ln2_587)))) break;
PushC(lens_586, ref _mc598[66], Lit(ref _sh[18], _ln[18], GetC(GetK(ln2_587, m_588), "label", ref _ic597[198]), (SEq(m_588, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_587, m_588), "lock", ref _ic597[199]) is var _t620 && Truthy(_t620) ? _t620 : ((V)("")))));
PostInc(ref m_588, 1D);
}
}
}
SetC(o_553, "intro", Lit(ref _sh[19], _ln[19], how_578, opts_580, lens_586, Call(txt_43, V.Undef, (Truthy(sh_577) ? InvokeC(sh_577, "querySelector", ref _mc598[67], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_554, "style", ref _ic597[201]), "getPropertyValue", ref _ic597[202])) ? InvokeC(GetC(ov_554, "style", ref _ic597[200]), "getPropertyValue", ref _mc598[68], ((V)("--gc"))) : ((V)("")))), ref _ic597[203]);
} else {
if (SEqS(GetC(o_553, "phase", ref _ic597[204]), "result")) {
rc_589 = Call(qo_30, V.Undef, ((V)(".yg-res")));
st_590 = (Truthy(rc_589) ? (Truthy(InvokeC(rc_589, "querySelector", ref _mc598[70], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_589, "querySelectorAll", ref _mc598[69], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_591 = (Truthy(rc_589) ? InvokeC(rc_589, "querySelectorAll", ref _mc598[71], ((V)(".yg-btn"))) : Arr());
labels_592 = Arr();
{
r_593 = ((V)(0D));
while (true) {
if (!(Lt(r_593, GetLen(bt_591)))) break;
PushC(labels_592, ref _mc598[72], GetC(GetK(bt_591, r_593), "textContent", ref _ic597[205]));
PostInc(ref r_593, 1D);
}
}
te2_594 = Call(qo_30, V.Undef, ((V)(".yg-res-t")));
svgT_595 = (te2_594 is var _t622 && !Truthy(_t622) ? _t622 : InvokeC(te2_594, "querySelector", ref _mc598[73], ((V)("svg"))));
SetC(o_553, "result", Lit(ref _sh[20], _ln[20], (Truthy(svgT_595) ? InvokeC(svgT_595, "getAttribute", ref _mc598[74], ((V)("aria-label"))) : Call(txt_43, V.Undef, te2_594)), st_590, Call(txt_43, V.Undef, Call(qo_30, V.Undef, ((V)(".yg-res-score")))), Call(txt_43, V.Undef, Call(qo_30, V.Undef, ((V)(".yg-res-sub")))), Call(txt_43, V.Undef, Call(qo_30, V.Undef, ((V)(".yg-res-coins")))), labels_592), ref _ic597[206]);
SetC(GetC(o_553, "result", ref _ic597[210]), "lines", Call(lines_38, V.Undef, (Truthy(cur_17) ? GetC(cur_17, "id", ref _ic597[207]) : ((V)(""))), ((V)(ToNum(GetI((InvokeC(NewRegExp(RX20, "\\d+", ""), "exec", ref _mc598[75], GetC(GetC(o_553, "result", ref _ic597[208]), "coins", ref _ic597[209])) is var _t623 && Truthy(_t623) ? _t623 : Arr(((V)(0D)))), 0))))), ref _ic597[211]);
if (Truthy((cur_17 is var _t624 && !Truthy(_t624) ? _t624 : (SEqS(GetC(cur_17, "id", ref _ic597[212]), "dunk") ? V.True : V.False)))) {
hp_596 = InvokeC(NewRegExp(RX8, "(\\d+) hoops?", ""), "exec", ref _mc598[76], GetC(GetC(o_553, "result", ref _ic597[213]), "sub", ref _ic597[214]));
if (Truthy(hp_596)) {
SetC(GetC(o_553, "result", ref _ic597[215]), "score", GetI(hp_596, 0), ref _ic597[216]);
SetC(GetC(o_553, "result", ref _ic597[221]), "sub", (Truthy(InvokeC(NewRegExp(RX22, "New best", ""), "test", ref _mc598[78], GetC(GetC(o_553, "result", ref _ic597[219]), "sub", ref _ic597[220]))) ? ((V)("New best!")) : InvokeC(GetC(GetC(o_553, "result", ref _ic597[217]), "sub", ref _ic597[218]), "replace", ref _mc598[77], NewRegExp(RX21, "^.*Best (\\d+)$", ""), ((V)("Best $1 coins")))), ref _ic597[222]);
}
}
}
}
return InvokeC(GV("JSON", ref _ic597[223]), "stringify", ref _mc598[79], o_553);
return default;
}, 0, "ui", false), Fn((V _self625, int _argc626, V what_632, V i_633, V _a630, V _a631, V[] _rest627) => {
MC[] _mc639 = _mc;
V sh_634 = default;
V s2_635 = default;
V r2_636 = default;
V hud_637 = default;
V all_638 = default;
if (SEqS(what_632, "play")) {
sh_634 = Call(q_29, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_634) ? InvokeC(sh_634, "querySelector", ref _mc639[80], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_632, "iback")) {
return Call(q_29, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_632, "back")) {
return Call(q_29, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_632, "opt")) {
s2_635 = Call(q_29, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_635) ? InvokeC(s2_635, "querySelectorAll", ref _mc639[81], ((V)(".yg-opt"))) : Arr()), i_633) is var _t640 && Truthy(_t640) ? _t640 : V.Null);
}
if (SEqS(what_632, "res")) {
r2_636 = Call(qo_30, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_636) ? InvokeC(r2_636, "querySelectorAll", ref _mc639[82], ((V)(".yg-btn"))) : Arr()), i_633) is var _t641 && Truthy(_t641) ? _t641 : V.Null);
}
if (SEqS(what_632, "btn")) {
hud_637 = Call(q_29, V.Undef, ((V)(".yg-hud")));
all_638 = (Truthy(hud_637) ? InvokeC(hud_637, "querySelectorAll", ref _mc639[83], ((V)("button"))) : Arr());
return (GetK(all_638, i_633) is var _t642 && Truthy(_t642) ? _t642 : V.Null);
}
if (SEqS(what_632, "pad")) {
return (GetK(Call(padBtns_44, V.Undef), i_633) is var _t643 && Truthy(_t643) ? _t643 : V.Null);
}
if (SEqS(what_632, "art")) {
return Call(q_29, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self644, int _argc645, V el_651, V _a648, V _a649, V _a650, V[] _rest646) => {
MC[] _mc652 = _mc;
if (Truthy(el_651)) {
InvokeC(el_651, "dispatchEvent", ref _mc652[84], Call(ev_42, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self653, int _argc654, V el_660, V _a657, V _a658, V _a659, V[] _rest655) => {
MC[] _mc661 = _mc;
if (Truthy(el_660)) {
InvokeC(el_660, "dispatchEvent", ref _mc661[85], Call(ev_42, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self662, int _argc663, V type_669, V x_670, V y_671, V _a668, V[] _rest664) => {
MC[] _mc674 = _mc;
IC[] _ic673 = _ic;
V inp_672 = default;
inp_672 = Call(q_29, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_672))) {
return default;
}
SetC(inp_672, "__rect", Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)(0D)), GetC(Call(Y_23, V.Undef), "W", ref _ic673[224]), GetC(Call(Y_23, V.Undef), "H", ref _ic673[225])), ref _ic673[226]);
InvokeC(inp_672, "dispatchEvent", ref _mc674[86], Call(ev_42, V.Undef, type_669, x_670, y_671));
return default;
}, 3, "pointer", false), Fn((V _self675, int _argc676, V _a678, V _a679, V _a680, V _a681, V[] _rest677) => {
V s_682 = default;
s_682 = sfx_13;
sfx_13 = Arr();
return s_682;
return default;
}, 0, "sfx", false), Fn((V _self683, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
MC[] _mc691 = _mc;
IC[] _ic690 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic690[227]), "getItem", ref _mc691[87], ((V)("yardgames.v1")));
} catch (System.Exception _ex692) {
V e_693 = default;
e_693 = Caught(_ex692);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self694, int _argc695, V json_701, V _a698, V _a699, V _a700, V[] _rest696) => {
MC[] _mc703 = _mc;
IC[] _ic702 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic702[228]), "parse", ref _mc703[88], json_701) is var _t704 && Truthy(_t704) ? _t704 : NewObj(0).V);
} catch (System.Exception _ex705) {
V e_706 = default;
e_706 = Caught(_ex705);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self707, int _argc708, V json_714, V _a711, V _a712, V _a713, V[] _rest709) => {
MC[] _mc716 = _mc;
IC[] _ic715 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic715[229]), "parse", ref _mc716[89], json_714) is var _t717 && Truthy(_t717) ? _t717 : NewObj(0).V);
} catch (System.Exception _ex718) {
V e_719 = default;
e_719 = Caught(_ex718);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self720, int _argc721, V i_727, V _a724, V _a725, V _a726, V[] _rest722) => {
IC[] _ic729 = _ic;
V ln_728 = default;
ln_728 = (cur_17 is var _t730 && !Truthy(_t730) ? _t730 : GetK(LENS_18, GetC(cur_17, "id", ref _ic729[230])));
if (Truthy((((!(Truthy(ln_728)) || !(Truthy(GetK(ln_728, i_727)))) ? V.True : V.False) is var _t731 && Truthy(_t731) ? _t731 : GetC(GetK(ln_728, i_727), "lock", ref _ic729[231])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_727;
SetC(cur_17, "_len", GetC(GetK(ln_728, i_727), "len", ref _ic729[232]), ref _ic729[233]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic324[234]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic324[235]) is var _t732 && Truthy(_t732) ? _t732 : NewObj(0).V), ref _ic324[236]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
