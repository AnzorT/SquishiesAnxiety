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
_ic = NewIC(151);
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
MC[] _mc184 = _mc;
IC[] _ic183 = _ic;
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
MC[] _mc158 = _mc;
IC[] _ic156 = _ic;
if (Truthy(((layer_153 is var _t157 && !Truthy(_t157) ? _t157 : GetC(layer_153, "classList", ref _ic156[15])) is var _t159 && !Truthy(_t159) ? _t159 : InvokeC(GetC(layer_153, "classList", ref _ic156[16]), "contains", ref _mc158[9], ((V)("yg-me-st")))))) {
return Lit(ref _sh[3], _ln[3], key_154, Lit(ref _sh[2], _ln[2], Lit(ref _sh[1], _ln[1], ((V)("")))), Fn((V _self160, int _argc161, V _a163, V _a164, V _a165, V _a166, V[] _rest162) => {
return _self160;
return default;
}, 0, "play", false), Fn((V _self167, int _argc168, V _a170, V _a171, V _a172, V _a173, V[] _rest169) => {

return default;
}, 0, "destroy", false));
}
return InvokeC(mkC_125, "call", ref _mc158[10], y_124, layer_153, key_154, o_155);
return default;
}, 3, "", false), ref _ic144[17]);
return default;
}, 0, "hook", false);
pc_33 = Fn((V _self174, int _argc175, V v_181, V _a178, V _a179, V _a180, V[] _rest176) => {
V n_182 = default;
n_182 = ((V)(ParseFloat(v_181)));
return (double.IsNaN(ToNum(n_182)) ? ((V)(0D)) : n_182);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic183[18]) is var _t185 && !Truthy(_t185) ? _t185 : InvokeC(G_8, "__readFile", ref _mc184[11], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic183[19]), "setItem", ref _mc184[12], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex186) {
V e_187 = default;
e_187 = Caught(_ex186);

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
f0_20 = Fn((V _self188, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {

return default;
}, 0, "", false);
qc_22 = NewObj(0).V;
qone_23 = NewObj(0).V;
qcls_24 = NewObj(0).V;
HOP_25 = GetC(GetC(GV("Object", ref _ic183[20]), "prototype", ref _ic183[21]), "hasOwnProperty", ref _ic183[22]);
SetC(G_8, "__yard", Lit(ref _sh[15], _ln[15], Fn((V _self195, int _argc196, V id_202, V key_203, V lite_204, V _a201, V[] _rest197) => {
MC[] _mc226 = _mc;
IC[] _ic216 = _ic;
V y_205 = default;
V g_206 = default;
V lk_207 = default;
V own_208 = default;
V ln_209 = default;
V j_210 = default;
V SQ_211 = default;
V c_212 = default;
V picks_213 = default;
V i_214 = default;
V hub0_215 = default;
Call(hook_32, V.Undef);
y_205 = Call(Y_21, V.Undef);
if ((!(Truthy(y_205)) || !(Truthy(GetC(y_205, "mount", ref _ic216[23]))))) {
return (false ? V.True : V.False);
}
SetC(y_205, "camLite", (!SEq(lite_204, (false ? V.True : V.False)) ? V.True : V.False), ref _ic216[24]);
g_206 = GetI(InvokeC(GetC(y_205, "GAMES", ref _ic216[26]), "filter", ref _mc226[13], Fn((V _self217, int _argc218, V x_224, V _a221, V _a222, V _a223, V[] _rest219) => {
IC[] _ic225 = _ic;
return (SEq(GetC(x_224, "id", ref _ic225[25]), id_202) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_206))) {
return (false ? V.True : V.False);
}
cur_17 = g_206;
lk_207 = GetK(LOCKS_16, id_202);
if (Truthy((GetC(g_206, "options", ref _ic216[27]) is var _t227 && !Truthy(_t227) ? _t227 : lk_207))) {
own_208 = InvokeC(Object_keys(lk_207), "filter", ref _mc226[15], Fn((V _self228, int _argc229, V k_235, V _a232, V _a233, V _a234, V[] _rest230) => {
MC[] _mc246 = _mc;
IC[] _ic245 = _ic;
return ((!(Truthy(GetK(lk_207, k_235))) ? V.True : V.False) is var _t247 && !Truthy(_t247) ? _t247 : InvokeC(GetC(g_206, "options", ref _ic245[29]), "some", ref _mc246[14], Fn((V _self236, int _argc237, V o_243, V _a240, V _a241, V _a242, V[] _rest238) => {
IC[] _ic244 = _ic;
return (SEq(GetC(o_243, "id", ref _ic244[28]), k_235) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_208))) {
SetC(g_206, "_opt", GetI(own_208, 0), ref _ic216[30]);
}
}
ln_209 = GetK(LENS_18, id_202);
lenI_19 = ((V)((-1D)));
SetC(g_206, "_len", V.Null, ref _ic216[31]);
if (Truthy(ln_209)) {
{
j_210 = ((V)((ToNum(GetLen(ln_209)) - 1D)));
while (true) {
if (!(GeN(j_210, 0D))) break;
if (!(Truthy(GetC(GetK(ln_209, j_210), "lock", ref _ic216[32])))) {
lenI_19 = j_210;
SetC(g_206, "_len", GetC(GetK(ln_209, j_210), "len", ref _ic216[33]), ref _ic216[34]);
break;
}
PostInc(ref j_210, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic216[35]), "createElement", ref _mc226[16], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic216[36]);
InvokeC(GetC(GV("document", ref _ic216[37]), "body", ref _ic216[38]), "appendChild", ref _mc226[17], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_205, "mount", ref _mc226[18], root_10);
SQ_211 = GetC(G_8, "SquishSquad", ref _ic216[39]);
c_212 = (Truthy((SQ_211 is var _t259 && !Truthy(_t259) ? _t259 : GetC(SQ_211, "ROSTER", ref _ic216[42]))) ? GetI(InvokeC(GetC(SQ_211, "ROSTER", ref _ic216[41]), "filter", ref _mc226[19], Fn((V _self249, int _argc250, V x_256, V _a253, V _a254, V _a255, V[] _rest251) => {
IC[] _ic257 = _ic;
return (x_256 is var _t258 && !Truthy(_t258) ? _t258 : (SEq(GetC(x_256, "key", ref _ic257[40]), key_203) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_212)) {
picks_213 = InvokeC(root_10, "querySelectorAll", ref _mc226[20], ((V)(".yg-pick")));
{
i_214 = ((V)(0D));
while (true) {
if (!(Lt(i_214, GetLen(picks_213)))) break;
if (SEq(GetC(GetK(picks_213, i_214), "title", ref _ic216[43]), GetC(c_212, "name", ref _ic216[44]))) {
InvokeC(GetK(picks_213, i_214), "dispatchEvent", ref _mc226[21], Call(ev_28, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_214, 1D);
}
}
}
hub0_215 = GetC(app_11, "hub", ref _ic216[45]);
SetC(app_11, "hub", Fn((V _self261, int _argc262, V _a264, V _a265, V _a266, V _a267, V[] _rest263) => {
Call(hub0_215, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic216[46]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc226[22], g_206);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self268, int _argc269, V _a271, V _a272, V _a273, V _a274, V[] _rest270) => {
MC[] _mc276 = _mc;
if (Truthy((app_11 is var _t275 && !Truthy(_t275) ? _t275 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc276[23]);
} catch (System.Exception _ex277) {
V e_278 = default;
e_278 = Caught(_ex277);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self279, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self286, int _argc287, V _a289, V _a290, V _a291, V _a292, V[] _rest288) => {
IC[] _ic294 = _ic;
V st_293 = default;
st_293 = Call(q_27, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_293) ? GetC(st_293, "childNodes", ref _ic294[47]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self295, int _argc296, V h_302, V _a299, V _a300, V _a301, V[] _rest297) => {
MC[] _mc308 = _mc;
IC[] _ic306 = _ic;
V s_303 = default;
V m_304 = default;
V o_305 = default;
s_303 = GetC(h_302, "style", ref _ic306[48]);
m_304 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc308[24], (GetC(s_303, "transform", ref _ic306[49]) is var _t307 && Truthy(_t307) ? _t307 : ((V)(""))));
o_305 = InvokeC((GetC(s_303, "transformOrigin", ref _ic306[50]) is var _t309 && Truthy(_t309) ? _t309 : ((V)("50% 93%"))), "split", ref _mc308[25], ((V)(" ")));
return Arr(Call(pc_33, V.Undef, GetC(s_303, "left", ref _ic306[51])), Call(pc_33, V.Undef, GetC(s_303, "top", ref _ic306[52])), Call(pc_33, V.Undef, GetC(s_303, "width", ref _ic306[53])), Call(pc_33, V.Undef, GetC(s_303, "height", ref _ic306[54])), ((V)((Truthy(m_304) ? ToNum(GetI(m_304, 1)) : 0D))), Call(pc_33, V.Undef, GetI(o_305, 0)), Call(pc_33, V.Undef, GetI(o_305, 1)), (((V)(ToNum(GetC(s_303, "zIndex", ref _ic306[55])))) is var _t310 && Truthy(_t310) ? _t310 : ((V)(0D))), ((V)((SEqS(GetC(s_303, "visibility", ref _ic306[56]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_303, "display", ref _ic306[57]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self311, int _argc312, V el_318, V _a315, V _a316, V _a317, V[] _rest313) => {
MC[] _mc330 = _mc;
IC[] _ic327 = _ic;
V s_319 = default;
V t_320 = default;
V op_321 = default;
V no_322 = default;
V tx_323 = default;
V ty_324 = default;
V sc_325 = default;
V o_326 = default;
s_319 = GetC(el_318, "style", ref _ic327[58]);
t_320 = (GetC(s_319, "transform", ref _ic327[59]) is var _t328 && Truthy(_t328) ? _t328 : ((V)("")));
op_321 = GetC(s_319, "opacity", ref _ic327[60]);
no_322 = ((SEqS(op_321, "") || op_321.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_320)) ? V.True : V.False) is var _t329 && !Truthy(_t329) ? _t329 : no_322))) {
return ((V)(0D));
}
tx_323 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc330[26], t_320);
ty_324 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc330[27], t_320);
sc_325 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc330[28], t_320);
o_326 = InvokeC((GetC(s_319, "transformOrigin", ref _ic327[61]) is var _t331 && Truthy(_t331) ? _t331 : ((V)("50% 50%"))), "split", ref _mc330[29], ((V)(" ")));
return Arr(((V)((Truthy(tx_323) ? ToNum(GetI(tx_323, 1)) : 0D))), ((V)((Truthy(ty_324) ? ToNum(GetI(ty_324, 1)) : 0D))), ((V)((Truthy(sc_325) ? ToNum(GetI(sc_325, 1)) : 1D))), Call(pc_33, V.Undef, GetI(o_326, 0)), Call(pc_33, V.Undef, (GetI(o_326, 1) is var _t332 && Truthy(_t332) ? _t332 : ((V)("50%")))), ((V)((Truthy(no_322) ? 1D : ToNum(op_321)))));
return default;
}, 1, "layer", false), Fn((V _self333, int _argc334, V _a336, V _a337, V _a338, V _a339, V[] _rest335) => {
MC[] _mc385 = _mc;
IC[] _ic384 = _ic;
V y_340 = default;
V o_341 = default;
V ov_342 = default;
V oc_343 = default;
V tm_344 = default;
V scE_345 = default;
V hh_346 = default;
V ha_347 = default;
V hud_348 = default;
V i_349 = default;
V e_350 = default;
V spans_351 = default;
V kids_352 = default;
V j_353 = default;
V bs_354 = default;
V btns_355 = default;
V b_356 = default;
V ic_357 = default;
V bl_358 = default;
V pb_359 = default;
V pk_360 = default;
V pi_361 = default;
V tl_362 = default;
V t_363 = default;
V te_364 = default;
V sh_365 = default;
V how_366 = default;
V li_367 = default;
V opts_368 = default;
V ob_369 = default;
V k_370 = default;
V lk2_371 = default;
V og_372 = default;
V p_373 = default;
V lens_374 = default;
V ln2_375 = default;
V m_376 = default;
V rc_377 = default;
V st_378 = default;
V bt_379 = default;
V labels_380 = default;
V r_381 = default;
V te2_382 = default;
V svgT_383 = default;
y_340 = Call(Y_21, V.Undef);
o_341 = Lit(ref _sh[4], _ln[4], GetC(y_340, "W", ref _ic384[62]), GetC(y_340, "H", ref _ic384[63]));
ov_342 = Call(q_27, V.Undef, ((V)(".yg-ov")));
oc_343 = (Truthy(ov_342) ? GetC(ov_342, "className", ref _ic384[64]) : ((V)("")));
SetC(o_341, "phase", ((V)((GeN(InvokeC(oc_343, "indexOf", ref _mc385[32], ((V)("yg-show"))), 0D) ? (GeN(InvokeC(oc_343, "indexOf", ref _mc385[31], ((V)("yg-intro"))), 0D) ? "intro" : (Truthy(InvokeC(ov_342, "querySelector", ref _mc385[30], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic384[65]);
tm_344 = Call(q_27, V.Undef, ((V)(".yg-time")));
scE_345 = Call(q_27, V.Undef, ((V)(".yg-score")));
SetC(o_341, "ttl", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-ttl")))), ref _ic384[66]);
SetC(o_341, "score", (Truthy((scE_345 is var _t386 && !Truthy(_t386) ? _t386 : (SEqS(GetC(GetC(scE_345, "style", ref _ic384[67]), "display", ref _ic384[68]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_29, V.Undef, scE_345)), ref _ic384[69]);
SetC(o_341, "time", (Truthy((tm_344 is var _t387 && !Truthy(_t387) ? _t387 : (!SEqS(GetC(GetC(tm_344, "style", ref _ic384[70]), "display", ref _ic384[71]), "none") ? V.True : V.False))) ? Call(txt_29, V.Undef, tm_344) : ((V)(""))), ref _ic384[72]);
SetC(o_341, "hurry", Call(cls_31, V.Undef, tm_344, ((V)("yg-hurry"))), ref _ic384[73]);
SetC(o_341, "hint", Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-hint")))), ref _ic384[74]);
hh_346 = Call(q_27, V.Undef, ((V)(".yg-hud")));
ha_347 = (Truthy(hh_346) ? InvokeC(hh_346, "getAttribute", ref _mc385[33], ((V)("data-hearts"))) : V.Null);
SetC(o_341, "hearts", ((V)(((ha_347.IsNullish || SEqS(ha_347, "")) ? (-1D) : ToNum(ha_347)))), ref _ic384[75]);
SetC(o_341, "icon", (Truthy(tm_344) ? (InvokeC(tm_344, "getAttribute", ref _mc385[34], ((V)("data-icon"))) is var _t388 && Truthy(_t388) ? _t388 : ((V)(""))) : ((V)(""))), ref _ic384[76]);
SetC(o_341, "extra", Arr(), ref _ic384[77]);
hud_348 = Call(q_27, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_348)) {
{
i_349 = ((V)(0D));
while (true) {
if (!(Lt(i_349, GetLen(GetC(hud_348, "childNodes", ref _ic384[78]))))) break;
e_350 = GetK(GetC(hud_348, "childNodes", ref _ic384[79]), i_349);
if (Truthy((((!(Truthy(GetC(e_350, "classList", ref _ic384[80]))) ? V.True : V.False) is var _t390 && Truthy(_t390) ? _t390 : Call(cls_31, V.Undef, e_350, ((V)("yg-top")))) is var _t391 && Truthy(_t391) ? _t391 : Call(cls_31, V.Undef, e_350, ((V)("yg-hint")))))) {
goto _cont389;
}
if (Truthy(Call(cls_31, V.Undef, e_350, ((V)("yg-pill"))))) {
spans_351 = Arr();
kids_352 = GetC(e_350, "childNodes", ref _ic384[81]);
{
j_353 = ((V)(0D));
while (true) {
if (!(Lt(j_353, GetLen(kids_352)))) break;
if (SEqN(GetC(GetK(kids_352, j_353), "nodeType", ref _ic384[82]), 1D)) {
PushC(spans_351, ref _mc385[35], Arr(GetC(GetK(kids_352, j_353), "textContent", ref _ic384[83]), (GetC(GetC(GetK(kids_352, j_353), "style", ref _ic384[84]), "color", ref _ic384[85]) is var _t393 && Truthy(_t393) ? _t393 : ((V)("")))));
}
PostInc(ref j_353, 1D);
}
}
PushC(GetC(o_341, "extra", ref _ic384[89]), ref _mc385[36], Lit(ref _sh[5], _ln[5], ((V)("pill")), GetC(GetC(e_350, "style", ref _ic384[86]), "cssText", ref _ic384[87]), GetC(e_350, "textContent", ref _ic384[88]), spans_351));
} else {
bs_354 = Arr();
btns_355 = InvokeC(e_350, "querySelectorAll", ref _mc385[37], ((V)("button")));
{
b_356 = ((V)(0D));
while (true) {
if (!(Lt(b_356, GetLen(btns_355)))) break;
ic_357 = InvokeC(GetK(btns_355, b_356), "querySelector", ref _mc385[38], ((V)("svg")));
bl_358 = GetIdx(GetC(GetK(btns_355, b_356), "childNodes", ref _ic384[90]), (ToNum(GetLen(GetC(GetK(btns_355, b_356), "childNodes", ref _ic384[91]))) - 1D));
PushC(bs_354, ref _mc385[39], Lit(ref _sh[6], _ln[6], (Truthy(bl_358) ? GetC(bl_358, "textContent", ref _ic384[92]) : ((V)(""))), GetC(GetC(GetK(btns_355, b_356), "style", ref _ic384[93]), "color", ref _ic384[94]), GetC(GetC(GetK(btns_355, b_356), "style", ref _ic384[95]), "cssText", ref _ic384[96]), (Truthy(ic_357) ? GetC(ic_357, "outerHTML", ref _ic384[97]) : ((V)("")))));
PostInc(ref b_356, 1D);
}
}
PushC(GetC(o_341, "extra", ref _ic384[100]), ref _mc385[40], Lit(ref _sh[7], _ln[7], ((V)("buttons")), GetC(GetC(e_350, "style", ref _ic384[98]), "cssText", ref _ic384[99]), bs_354));
}
_cont389: ;
PostInc(ref i_349, 1D);
}
}
}
SetC(o_341, "pad", Arr(), ref _ic384[101]);
pb_359 = Call(padBtns_30, V.Undef);
{
pk_360 = ((V)(0D));
while (true) {
if (!(Lt(pk_360, GetLen(pb_359)))) break;
pi_361 = InvokeC(GetK(pb_359, pk_360), "querySelector", ref _mc385[41], ((V)("svg")));
PushC(GetC(o_341, "pad", ref _ic384[105]), ref _mc385[43], Lit(ref _sh[8], _ln[8], ((V)((Truthy(InvokeC(NewRegExp(RX5, "(^|;)\\s*right\\s*:", ""), "test", ref _mc385[42], GetC(GetC(GetK(pb_359, pk_360), "style", ref _ic384[102]), "cssText", ref _ic384[103]))) ? 1D : 0D))), (Truthy(pi_361) ? GetC(pi_361, "outerHTML", ref _ic384[104]) : ((V)("")))));
PostInc(ref pk_360, 1D);
}
}
SetC(o_341, "toasts", Arr(), ref _ic384[106]);
tl_362 = Call(q_27, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_362)) {
{
t_363 = ((V)(0D));
while (true) {
if (!(Lt(t_363, GetLen(GetC(tl_362, "childNodes", ref _ic384[107]))))) break;
te_364 = GetK(GetC(tl_362, "childNodes", ref _ic384[108]), t_363);
if (!(Truthy(GetC(te_364, "__tid", ref _ic384[109])))) {
SetC(te_364, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic384[110]);
}
PushC(GetC(o_341, "toasts", ref _ic384[119]), ref _mc385[44], Lit(ref _sh[9], _ln[9], GetC(te_364, "__tid", ref _ic384[111]), GetC(te_364, "textContent", ref _ic384[112]), Call(pc_33, V.Undef, GetC(GetC(te_364, "style", ref _ic384[113]), "left", ref _ic384[114])), Call(pc_33, V.Undef, GetC(GetC(te_364, "style", ref _ic384[115]), "top", ref _ic384[116])), (GetC(GetC(te_364, "style", ref _ic384[117]), "color", ref _ic384[118]) is var _t397 && Truthy(_t397) ? _t397 : ((V)("#ffffff"))), Call(cls_31, V.Undef, te_364, ((V)("yg-big")))));
PostInc(ref t_363, 1D);
}
}
}
if (SEqS(GetC(o_341, "phase", ref _ic384[120]), "intro")) {
sh_365 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
how_366 = Arr();
li_367 = (Truthy(sh_365) ? InvokeC(sh_365, "querySelectorAll", ref _mc385[45], ((V)(".yg-how li"))) : Arr());
opts_368 = Arr();
ob_369 = (Truthy(sh_365) ? InvokeC(sh_365, "querySelectorAll", ref _mc385[46], ((V)(".yg-opt"))) : Arr());
{
k_370 = ((V)(0D));
while (true) {
if (!(Lt(k_370, GetLen(li_367)))) break;
PushC(how_366, ref _mc385[47], GetC(GetK(li_367, k_370), "textContent", ref _ic384[121]));
PostInc(ref k_370, 1D);
}
}
lk2_371 = (cur_17 is var _t399 && !Truthy(_t399) ? _t399 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic384[122])));
og_372 = (Truthy((cur_17 is var _t400 && !Truthy(_t400) ? _t400 : GetC(cur_17, "options", ref _ic384[124]))) ? GetC(cur_17, "options", ref _ic384[123]) : Arr());
{
p_373 = ((V)(0D));
while (true) {
if (!(Lt(p_373, GetLen(ob_369)))) break;
PushC(opts_368, ref _mc385[48], Lit(ref _sh[10], _ln[10], GetC(GetK(ob_369, p_373), "textContent", ref _ic384[125]), Call(cls_31, V.Undef, GetK(ob_369, p_373), ((V)("on"))), (((lk2_371 is var _t402 && !Truthy(_t402) ? _t402 : GetK(og_372, p_373)) is var _t403 && !Truthy(_t403) ? _t403 : GetK(lk2_371, GetC(GetK(og_372, p_373), "id", ref _ic384[126]))) is var _t404 && Truthy(_t404) ? _t404 : ((V)("")))));
PostInc(ref p_373, 1D);
}
}
lens_374 = Arr();
ln2_375 = (cur_17 is var _t405 && !Truthy(_t405) ? _t405 : GetK(LENS_18, GetC(cur_17, "id", ref _ic384[127])));
if (Truthy(ln2_375)) {
{
m_376 = ((V)(0D));
while (true) {
if (!(Lt(m_376, GetLen(ln2_375)))) break;
PushC(lens_374, ref _mc385[49], Lit(ref _sh[11], _ln[11], GetC(GetK(ln2_375, m_376), "label", ref _ic384[128]), (SEq(m_376, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_375, m_376), "lock", ref _ic384[129]) is var _t407 && Truthy(_t407) ? _t407 : ((V)("")))));
PostInc(ref m_376, 1D);
}
}
}
SetC(o_341, "intro", Lit(ref _sh[12], _ln[12], how_366, opts_368, lens_374, Call(txt_29, V.Undef, (Truthy(sh_365) ? InvokeC(sh_365, "querySelector", ref _mc385[50], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_342, "style", ref _ic384[131]), "getPropertyValue", ref _ic384[132])) ? InvokeC(GetC(ov_342, "style", ref _ic384[130]), "getPropertyValue", ref _mc385[51], ((V)("--gc"))) : ((V)("")))), ref _ic384[133]);
} else {
if (SEqS(GetC(o_341, "phase", ref _ic384[134]), "result")) {
rc_377 = Call(q_27, V.Undef, ((V)(".yg-res")));
st_378 = (Truthy(rc_377) ? (Truthy(InvokeC(rc_377, "querySelector", ref _mc385[53], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_377, "querySelectorAll", ref _mc385[52], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_379 = (Truthy(rc_377) ? InvokeC(rc_377, "querySelectorAll", ref _mc385[54], ((V)(".yg-btn"))) : Arr());
labels_380 = Arr();
{
r_381 = ((V)(0D));
while (true) {
if (!(Lt(r_381, GetLen(bt_379)))) break;
PushC(labels_380, ref _mc385[55], GetC(GetK(bt_379, r_381), "textContent", ref _ic384[135]));
PostInc(ref r_381, 1D);
}
}
te2_382 = Call(q_27, V.Undef, ((V)(".yg-res-t")));
svgT_383 = (te2_382 is var _t409 && !Truthy(_t409) ? _t409 : InvokeC(te2_382, "querySelector", ref _mc385[56], ((V)("svg"))));
SetC(o_341, "result", Lit(ref _sh[13], _ln[13], (Truthy(svgT_383) ? InvokeC(svgT_383, "getAttribute", ref _mc385[57], ((V)("aria-label"))) : Call(txt_29, V.Undef, te2_382)), st_378, Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-score")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-sub")))), Call(txt_29, V.Undef, Call(q_27, V.Undef, ((V)(".yg-res-coins")))), labels_380), ref _ic384[136]);
}
}
return InvokeC(GV("JSON", ref _ic384[137]), "stringify", ref _mc385[58], o_341);
return default;
}, 0, "ui", false), Fn((V _self410, int _argc411, V what_417, V i_418, V _a415, V _a416, V[] _rest412) => {
MC[] _mc424 = _mc;
V sh_419 = default;
V s2_420 = default;
V r2_421 = default;
V hud_422 = default;
V all_423 = default;
if (SEqS(what_417, "play")) {
sh_419 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_419) ? InvokeC(sh_419, "querySelector", ref _mc424[59], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_417, "iback")) {
return Call(q_27, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_417, "back")) {
return Call(q_27, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_417, "opt")) {
s2_420 = Call(q_27, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_420) ? InvokeC(s2_420, "querySelectorAll", ref _mc424[60], ((V)(".yg-opt"))) : Arr()), i_418) is var _t425 && Truthy(_t425) ? _t425 : V.Null);
}
if (SEqS(what_417, "res")) {
r2_421 = Call(q_27, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_421) ? InvokeC(r2_421, "querySelectorAll", ref _mc424[61], ((V)(".yg-btn"))) : Arr()), i_418) is var _t426 && Truthy(_t426) ? _t426 : V.Null);
}
if (SEqS(what_417, "btn")) {
hud_422 = Call(q_27, V.Undef, ((V)(".yg-hud")));
all_423 = (Truthy(hud_422) ? InvokeC(hud_422, "querySelectorAll", ref _mc424[62], ((V)("button"))) : Arr());
return (GetK(all_423, i_418) is var _t427 && Truthy(_t427) ? _t427 : V.Null);
}
if (SEqS(what_417, "pad")) {
return (GetK(Call(padBtns_30, V.Undef), i_418) is var _t428 && Truthy(_t428) ? _t428 : V.Null);
}
if (SEqS(what_417, "art")) {
return Call(q_27, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self429, int _argc430, V el_436, V _a433, V _a434, V _a435, V[] _rest431) => {
MC[] _mc437 = _mc;
if (Truthy(el_436)) {
InvokeC(el_436, "dispatchEvent", ref _mc437[63], Call(ev_28, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self438, int _argc439, V el_445, V _a442, V _a443, V _a444, V[] _rest440) => {
MC[] _mc446 = _mc;
if (Truthy(el_445)) {
InvokeC(el_445, "dispatchEvent", ref _mc446[64], Call(ev_28, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self447, int _argc448, V type_454, V x_455, V y_456, V _a453, V[] _rest449) => {
MC[] _mc459 = _mc;
IC[] _ic458 = _ic;
V inp_457 = default;
inp_457 = Call(q_27, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_457))) {
return default;
}
SetC(inp_457, "__rect", Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic458[138]), GetC(Call(Y_21, V.Undef), "H", ref _ic458[139])), ref _ic458[140]);
InvokeC(inp_457, "dispatchEvent", ref _mc459[65], Call(ev_28, V.Undef, type_454, x_455, y_456));
return default;
}, 3, "pointer", false), Fn((V _self460, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
V s_467 = default;
s_467 = sfx_13;
sfx_13 = Arr();
return s_467;
return default;
}, 0, "sfx", false), Fn((V _self468, int _argc469, V _a471, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc476 = _mc;
IC[] _ic475 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic475[141]), "getItem", ref _mc476[66], ((V)("yardgames.v1")));
} catch (System.Exception _ex477) {
V e_478 = default;
e_478 = Caught(_ex477);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self479, int _argc480, V json_486, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc488 = _mc;
IC[] _ic487 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic487[142]), "parse", ref _mc488[67], json_486) is var _t489 && Truthy(_t489) ? _t489 : NewObj(0).V);
} catch (System.Exception _ex490) {
V e_491 = default;
e_491 = Caught(_ex490);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self492, int _argc493, V json_499, V _a496, V _a497, V _a498, V[] _rest494) => {
MC[] _mc501 = _mc;
IC[] _ic500 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic500[143]), "parse", ref _mc501[68], json_499) is var _t502 && Truthy(_t502) ? _t502 : NewObj(0).V);
} catch (System.Exception _ex503) {
V e_504 = default;
e_504 = Caught(_ex503);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self505, int _argc506, V i_512, V _a509, V _a510, V _a511, V[] _rest507) => {
IC[] _ic514 = _ic;
V ln_513 = default;
ln_513 = (cur_17 is var _t515 && !Truthy(_t515) ? _t515 : GetK(LENS_18, GetC(cur_17, "id", ref _ic514[144])));
if (Truthy((((!(Truthy(ln_513)) || !(Truthy(GetK(ln_513, i_512)))) ? V.True : V.False) is var _t516 && Truthy(_t516) ? _t516 : GetC(GetK(ln_513, i_512), "lock", ref _ic514[145])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_512;
SetC(cur_17, "_len", GetC(GetK(ln_513, i_512), "len", ref _ic514[146]), ref _ic514[147]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic183[148]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic183[149]) is var _t517 && Truthy(_t517) ? _t517 : NewObj(0).V), ref _ic183[150]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
