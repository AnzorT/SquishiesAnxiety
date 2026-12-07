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
_ic = NewIC(107);
_mc = NewMC(55);
_sh = new Shape[11];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "W", "H" },
new string[] { "kind", "css", "text", "spans" },
new string[] { "label", "color", "css", "icon" },
new string[] { "kind", "css", "buttons" },
new string[] { "id", "text", "x", "y", "col", "big" },
new string[] { "label", "on" },
new string[] { "how", "opts", "best", "color" },
new string[] { "title", "stars", "score", "sub", "coins", "buttons" },
new string[] { "left", "top", "width", "height" },
new string[] { "open", "close", "closed", "stage", "box", "layer", "ui", "el", "click", "press", "pointer", "sfx", "saved" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc131 = _mc;
IC[] _ic130 = _ic;
V s0_9 = default;
V root_10 = default;
V app_11 = default;
V closed_12 = default;
V sfx_13 = default;
V hooked_14 = default;
V tid_15 = default;
V f0_16 = default;
V Y_17 = default;
V qc_18 = default;
V under_19 = default;
V q_20 = default;
V ev_21 = default;
V txt_22 = default;
V cls_23 = default;
V hook_24 = default;
V pc_25 = default;
Y_17 = Fn((V _self26, int _argc27, V _a29, V _a30, V _a31, V _a32, V[] _rest28) => {
IC[] _ic33 = _ic;
return GetC(G_8, "YardGames", ref _ic33[0]);
return default;
}, 0, "Y", false);
under_19 = Fn((V _self34, int _argc35, V e_41, V _a38, V _a39, V _a40, V[] _rest36) => {
IC[] _ic44 = _ic;
V p_42 = default;
{
p_42 = e_41;
while (true) {
if (!(Truthy(p_42))) break;
if (SEq(p_42, root_10)) {
return (true ? V.True : V.False);
}
p_42 = GetC(p_42, "parentNode", ref _ic44[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_20 = Fn((V _self45, int _argc46, V sel_52, V _a49, V _a50, V _a51, V[] _rest47) => {
MC[] _mc55 = _mc;
IC[] _ic57 = _ic;
V one_53 = default;
V e_54 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
one_53 = InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc55[0], sel_52);
e_54 = (Truthy(one_53) ? GetK(qc_18, sel_52) : V.Null);
if (Truthy(((e_54 is var _t56 && !Truthy(_t56) ? _t56 : Call(under_19, V.Undef, e_54)) is var _t58 && !Truthy(_t58) ? _t58 : InvokeC(GetC(e_54, "classList", ref _ic57[2]), "contains", ref _mc55[2], InvokeC(sel_52, "slice", ref _mc55[1], ((V)(1D))))))) {
return e_54;
}
e_54 = InvokeC(root_10, "querySelector", ref _mc55[3], sel_52);
if (Truthy(one_53)) {
SetK(qc_18, sel_52, e_54);
}
return e_54;
return default;
}, 1, "q", false);
ev_21 = Fn((V _self59, int _argc60, V type_66, V x_67, V y_68, V _a65, V[] _rest61) => {
return Lit(ref _sh[0], _ln[0], type_66, (x_67 is var _t69 && Truthy(_t69) ? _t69 : ((V)(0D))), (y_68 is var _t70 && Truthy(_t70) ? _t70 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_16, f0_16);
return default;
}, 3, "ev", false);
txt_22 = Fn((V _self71, int _argc72, V el_78, V _a75, V _a76, V _a77, V[] _rest73) => {
IC[] _ic79 = _ic;
return (Truthy(el_78) ? GetC(el_78, "textContent", ref _ic79[3]) : ((V)("")));
return default;
}, 1, "txt", false);
cls_23 = Fn((V _self80, int _argc81, V el_87, V c_88, V _a85, V _a86, V[] _rest82) => {
MC[] _mc91 = _mc;
IC[] _ic89 = _ic;
return (!(!(Truthy(((el_87 is var _t90 && !Truthy(_t90) ? _t90 : GetC(el_87, "classList", ref _ic89[4])) is var _t92 && !Truthy(_t92) ? _t92 : InvokeC(GetC(el_87, "classList", ref _ic89[5]), "contains", ref _mc91[4], c_88))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_24 = Fn((V _self93, int _argc94, V _a96, V _a97, V _a98, V _a99, V[] _rest95) => {
MC[] _mc120 = _mc;
IC[] _ic119 = _ic;
V y_100 = default;
y_100 = Call(Y_17, V.Undef);
if (Truthy(((!(Truthy(y_100)) ? V.True : V.False) is var _t101 && Truthy(_t101) ? _t101 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_100, "SFX", ref _ic119[7])), "forEach", ref _mc120[6], Fn((V _self102, int _argc103, V k_109, V _a106, V _a107, V _a108, V[] _rest104) => {
IC[] _ic118 = _ic;
SetK(GetC(y_100, "SFX", ref _ic118[6]), k_109, Fn((V _self110, int _argc111, V _a113, V _a114, V _a115, V _a116, V[] _rest112) => {
MC[] _mc117 = _mc;
PushC(sfx_13, ref _mc117[5], k_109);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_25 = Fn((V _self121, int _argc122, V v_128, V _a125, V _a126, V _a127, V[] _rest123) => {
V n_129 = default;
n_129 = ((V)(ParseFloat(v_128)));
return (double.IsNaN(ToNum(n_129)) ? ((V)(0D)) : n_129);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic130[8]) is var _t132 && !Truthy(_t132) ? _t132 : InvokeC(G_8, "__readFile", ref _mc131[7], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic130[9]), "setItem", ref _mc131[8], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex133) {
V e_134 = default;
e_134 = Caught(_ex133);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
f0_16 = Fn((V _self135, int _argc136, V _a138, V _a139, V _a140, V _a141, V[] _rest137) => {

return default;
}, 0, "", false);
qc_18 = NewObj(0).V;
SetC(G_8, "__yard", Lit(ref _sh[10], _ln[10], Fn((V _self142, int _argc143, V id_149, V key_150, V _a147, V _a148, V[] _rest144) => {
MC[] _mc168 = _mc;
IC[] _ic158 = _ic;
V y_151 = default;
V g_152 = default;
V SQ_153 = default;
V c_154 = default;
V picks_155 = default;
V i_156 = default;
V hub0_157 = default;
Call(hook_24, V.Undef);
y_151 = Call(Y_17, V.Undef);
if ((!(Truthy(y_151)) || !(Truthy(GetC(y_151, "mount", ref _ic158[10]))))) {
return (false ? V.True : V.False);
}
g_152 = GetI(InvokeC(GetC(y_151, "GAMES", ref _ic158[12]), "filter", ref _mc168[9], Fn((V _self159, int _argc160, V x_166, V _a163, V _a164, V _a165, V[] _rest161) => {
IC[] _ic167 = _ic;
return (SEq(GetC(x_166, "id", ref _ic167[11]), id_149) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_152))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic158[13]), "createElement", ref _mc168[10], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic158[14]);
InvokeC(GetC(GV("document", ref _ic158[15]), "body", ref _ic158[16]), "appendChild", ref _mc168[11], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_151, "mount", ref _mc168[12], root_10);
SQ_153 = GetC(G_8, "SquishSquad", ref _ic158[17]);
c_154 = (Truthy((SQ_153 is var _t179 && !Truthy(_t179) ? _t179 : GetC(SQ_153, "ROSTER", ref _ic158[20]))) ? GetI(InvokeC(GetC(SQ_153, "ROSTER", ref _ic158[19]), "filter", ref _mc168[13], Fn((V _self169, int _argc170, V x_176, V _a173, V _a174, V _a175, V[] _rest171) => {
IC[] _ic177 = _ic;
return (x_176 is var _t178 && !Truthy(_t178) ? _t178 : (SEq(GetC(x_176, "key", ref _ic177[18]), key_150) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_154)) {
picks_155 = InvokeC(root_10, "querySelectorAll", ref _mc168[14], ((V)(".yg-pick")));
{
i_156 = ((V)(0D));
while (true) {
if (!(Lt(i_156, GetLen(picks_155)))) break;
if (SEq(GetC(GetK(picks_155, i_156), "title", ref _ic158[21]), GetC(c_154, "name", ref _ic158[22]))) {
InvokeC(GetK(picks_155, i_156), "dispatchEvent", ref _mc168[15], Call(ev_21, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_156, 1D);
}
}
}
hub0_157 = GetC(app_11, "hub", ref _ic158[23]);
SetC(app_11, "hub", Fn((V _self181, int _argc182, V _a184, V _a185, V _a186, V _a187, V[] _rest183) => {
Call(hub0_157, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic158[24]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc168[16], g_152);
return (true ? V.True : V.False);
return default;
}, 2, "open", false), Fn((V _self188, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc196 = _mc;
if (Truthy((app_11 is var _t195 && !Truthy(_t195) ? _t195 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc196[17]);
} catch (System.Exception _ex197) {
V e_198 = default;
e_198 = Caught(_ex197);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self199, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self206, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
IC[] _ic214 = _ic;
V st_213 = default;
st_213 = Call(q_20, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_213) ? GetC(st_213, "childNodes", ref _ic214[25]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self215, int _argc216, V h_222, V _a219, V _a220, V _a221, V[] _rest217) => {
MC[] _mc228 = _mc;
IC[] _ic226 = _ic;
V s_223 = default;
V m_224 = default;
V o_225 = default;
s_223 = GetC(h_222, "style", ref _ic226[26]);
m_224 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc228[18], (GetC(s_223, "transform", ref _ic226[27]) is var _t227 && Truthy(_t227) ? _t227 : ((V)(""))));
o_225 = InvokeC((GetC(s_223, "transformOrigin", ref _ic226[28]) is var _t229 && Truthy(_t229) ? _t229 : ((V)("50% 93%"))), "split", ref _mc228[19], ((V)(" ")));
return Arr(Call(pc_25, V.Undef, GetC(s_223, "left", ref _ic226[29])), Call(pc_25, V.Undef, GetC(s_223, "top", ref _ic226[30])), Call(pc_25, V.Undef, GetC(s_223, "width", ref _ic226[31])), Call(pc_25, V.Undef, GetC(s_223, "height", ref _ic226[32])), ((V)((Truthy(m_224) ? ToNum(GetI(m_224, 1)) : 0D))), Call(pc_25, V.Undef, GetI(o_225, 0)), Call(pc_25, V.Undef, GetI(o_225, 1)), (((V)(ToNum(GetC(s_223, "zIndex", ref _ic226[33])))) is var _t230 && Truthy(_t230) ? _t230 : ((V)(0D))), ((V)((SEqS(GetC(s_223, "visibility", ref _ic226[34]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_223, "display", ref _ic226[35]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self231, int _argc232, V el_238, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc250 = _mc;
IC[] _ic247 = _ic;
V s_239 = default;
V t_240 = default;
V op_241 = default;
V no_242 = default;
V tx_243 = default;
V ty_244 = default;
V sc_245 = default;
V o_246 = default;
s_239 = GetC(el_238, "style", ref _ic247[36]);
t_240 = (GetC(s_239, "transform", ref _ic247[37]) is var _t248 && Truthy(_t248) ? _t248 : ((V)("")));
op_241 = GetC(s_239, "opacity", ref _ic247[38]);
no_242 = ((SEqS(op_241, "") || op_241.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_240)) ? V.True : V.False) is var _t249 && !Truthy(_t249) ? _t249 : no_242))) {
return ((V)(0D));
}
tx_243 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc250[20], t_240);
ty_244 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc250[21], t_240);
sc_245 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc250[22], t_240);
o_246 = InvokeC((GetC(s_239, "transformOrigin", ref _ic247[39]) is var _t251 && Truthy(_t251) ? _t251 : ((V)("50% 50%"))), "split", ref _mc250[23], ((V)(" ")));
return Arr(((V)((Truthy(tx_243) ? ToNum(GetI(tx_243, 1)) : 0D))), ((V)((Truthy(ty_244) ? ToNum(GetI(ty_244, 1)) : 0D))), ((V)((Truthy(sc_245) ? ToNum(GetI(sc_245, 1)) : 1D))), Call(pc_25, V.Undef, GetI(o_246, 0)), Call(pc_25, V.Undef, (GetI(o_246, 1) is var _t252 && Truthy(_t252) ? _t252 : ((V)("50%")))), ((V)((Truthy(no_242) ? 1D : ToNum(op_241)))));
return default;
}, 1, "layer", false), Fn((V _self253, int _argc254, V _a256, V _a257, V _a258, V _a259, V[] _rest255) => {
MC[] _mc294 = _mc;
IC[] _ic293 = _ic;
V y_260 = default;
V o_261 = default;
V ov_262 = default;
V oc_263 = default;
V tm_264 = default;
V hud_265 = default;
V i_266 = default;
V e_267 = default;
V spans_268 = default;
V kids_269 = default;
V j_270 = default;
V bs_271 = default;
V btns_272 = default;
V b_273 = default;
V ic_274 = default;
V bl_275 = default;
V tl_276 = default;
V t_277 = default;
V te_278 = default;
V sh_279 = default;
V how_280 = default;
V li_281 = default;
V opts_282 = default;
V ob_283 = default;
V k_284 = default;
V p_285 = default;
V rc_286 = default;
V st_287 = default;
V bt_288 = default;
V labels_289 = default;
V r_290 = default;
V te2_291 = default;
V svgT_292 = default;
y_260 = Call(Y_17, V.Undef);
o_261 = Lit(ref _sh[1], _ln[1], GetC(y_260, "W", ref _ic293[40]), GetC(y_260, "H", ref _ic293[41]));
ov_262 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_263 = (Truthy(ov_262) ? GetC(ov_262, "className", ref _ic293[42]) : ((V)("")));
SetC(o_261, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc294[26], oc_263)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc294[25], oc_263)) ? "intro" : (Truthy(InvokeC(ov_262, "querySelector", ref _mc294[24], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic293[43]);
tm_264 = Call(q_20, V.Undef, ((V)(".yg-time")));
SetC(o_261, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))), ref _ic293[44]);
SetC(o_261, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))), ref _ic293[45]);
SetC(o_261, "time", (Truthy((tm_264 is var _t295 && !Truthy(_t295) ? _t295 : (!SEqS(GetC(GetC(tm_264, "style", ref _ic293[46]), "display", ref _ic293[47]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_264) : ((V)(""))), ref _ic293[48]);
SetC(o_261, "hurry", Call(cls_23, V.Undef, tm_264, ((V)("yg-hurry"))), ref _ic293[49]);
SetC(o_261, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))), ref _ic293[50]);
SetC(o_261, "extra", Arr(), ref _ic293[51]);
hud_265 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_265)) {
{
i_266 = ((V)(0D));
while (true) {
if (!(Lt(i_266, GetLen(GetC(hud_265, "childNodes", ref _ic293[52]))))) break;
e_267 = GetK(GetC(hud_265, "childNodes", ref _ic293[53]), i_266);
if (Truthy((((!(Truthy(GetC(e_267, "classList", ref _ic293[54]))) ? V.True : V.False) is var _t297 && Truthy(_t297) ? _t297 : Call(cls_23, V.Undef, e_267, ((V)("yg-top")))) is var _t298 && Truthy(_t298) ? _t298 : Call(cls_23, V.Undef, e_267, ((V)("yg-hint")))))) {
goto _cont296;
}
if (Truthy(Call(cls_23, V.Undef, e_267, ((V)("yg-pill"))))) {
spans_268 = Arr();
kids_269 = GetC(e_267, "childNodes", ref _ic293[55]);
{
j_270 = ((V)(0D));
while (true) {
if (!(Lt(j_270, GetLen(kids_269)))) break;
if (SEqN(GetC(GetK(kids_269, j_270), "nodeType", ref _ic293[56]), 1D)) {
PushC(spans_268, ref _mc294[27], Arr(GetC(GetK(kids_269, j_270), "textContent", ref _ic293[57]), (GetC(GetC(GetK(kids_269, j_270), "style", ref _ic293[58]), "color", ref _ic293[59]) is var _t300 && Truthy(_t300) ? _t300 : ((V)("")))));
}
PostInc(ref j_270, 1D);
}
}
PushC(GetC(o_261, "extra", ref _ic293[63]), ref _mc294[28], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_267, "style", ref _ic293[60]), "cssText", ref _ic293[61]), GetC(e_267, "textContent", ref _ic293[62]), spans_268));
} else {
bs_271 = Arr();
btns_272 = InvokeC(e_267, "querySelectorAll", ref _mc294[29], ((V)("button")));
{
b_273 = ((V)(0D));
while (true) {
if (!(Lt(b_273, GetLen(btns_272)))) break;
ic_274 = InvokeC(GetK(btns_272, b_273), "querySelector", ref _mc294[30], ((V)("svg")));
bl_275 = GetIdx(GetC(GetK(btns_272, b_273), "childNodes", ref _ic293[64]), (ToNum(GetLen(GetC(GetK(btns_272, b_273), "childNodes", ref _ic293[65]))) - 1D));
PushC(bs_271, ref _mc294[31], Lit(ref _sh[3], _ln[3], (Truthy(bl_275) ? GetC(bl_275, "textContent", ref _ic293[66]) : ((V)(""))), GetC(GetC(GetK(btns_272, b_273), "style", ref _ic293[67]), "color", ref _ic293[68]), GetC(GetC(GetK(btns_272, b_273), "style", ref _ic293[69]), "cssText", ref _ic293[70]), (Truthy(ic_274) ? GetC(ic_274, "outerHTML", ref _ic293[71]) : ((V)("")))));
PostInc(ref b_273, 1D);
}
}
PushC(GetC(o_261, "extra", ref _ic293[74]), ref _mc294[32], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_267, "style", ref _ic293[72]), "cssText", ref _ic293[73]), bs_271));
}
_cont296: ;
PostInc(ref i_266, 1D);
}
}
}
SetC(o_261, "toasts", Arr(), ref _ic293[75]);
tl_276 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_276)) {
{
t_277 = ((V)(0D));
while (true) {
if (!(Lt(t_277, GetLen(GetC(tl_276, "childNodes", ref _ic293[76]))))) break;
te_278 = GetK(GetC(tl_276, "childNodes", ref _ic293[77]), t_277);
if (!(Truthy(GetC(te_278, "__tid", ref _ic293[78])))) {
SetC(te_278, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic293[79]);
}
PushC(GetC(o_261, "toasts", ref _ic293[88]), ref _mc294[33], Lit(ref _sh[5], _ln[5], GetC(te_278, "__tid", ref _ic293[80]), GetC(te_278, "textContent", ref _ic293[81]), Call(pc_25, V.Undef, GetC(GetC(te_278, "style", ref _ic293[82]), "left", ref _ic293[83])), Call(pc_25, V.Undef, GetC(GetC(te_278, "style", ref _ic293[84]), "top", ref _ic293[85])), (GetC(GetC(te_278, "style", ref _ic293[86]), "color", ref _ic293[87]) is var _t303 && Truthy(_t303) ? _t303 : ((V)("#ffffff"))), Call(cls_23, V.Undef, te_278, ((V)("yg-big")))));
PostInc(ref t_277, 1D);
}
}
}
if (SEqS(GetC(o_261, "phase", ref _ic293[89]), "intro")) {
sh_279 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_280 = Arr();
li_281 = (Truthy(sh_279) ? InvokeC(sh_279, "querySelectorAll", ref _mc294[34], ((V)(".yg-how li"))) : Arr());
opts_282 = Arr();
ob_283 = (Truthy(sh_279) ? InvokeC(sh_279, "querySelectorAll", ref _mc294[35], ((V)(".yg-opt"))) : Arr());
{
k_284 = ((V)(0D));
while (true) {
if (!(Lt(k_284, GetLen(li_281)))) break;
PushC(how_280, ref _mc294[36], GetC(GetK(li_281, k_284), "textContent", ref _ic293[90]));
PostInc(ref k_284, 1D);
}
}
{
p_285 = ((V)(0D));
while (true) {
if (!(Lt(p_285, GetLen(ob_283)))) break;
PushC(opts_282, ref _mc294[37], Lit(ref _sh[6], _ln[6], GetC(GetK(ob_283, p_285), "textContent", ref _ic293[91]), Call(cls_23, V.Undef, GetK(ob_283, p_285), ((V)("on")))));
PostInc(ref p_285, 1D);
}
}
SetC(o_261, "intro", Lit(ref _sh[7], _ln[7], how_280, opts_282, Call(txt_22, V.Undef, (Truthy(sh_279) ? InvokeC(sh_279, "querySelector", ref _mc294[38], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_262, "style", ref _ic293[93]), "getPropertyValue", ref _ic293[94])) ? InvokeC(GetC(ov_262, "style", ref _ic293[92]), "getPropertyValue", ref _mc294[39], ((V)("--gc"))) : ((V)("")))), ref _ic293[95]);
} else {
if (SEqS(GetC(o_261, "phase", ref _ic293[96]), "result")) {
rc_286 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_287 = (Truthy(rc_286) ? (Truthy(InvokeC(rc_286, "querySelector", ref _mc294[41], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_286, "querySelectorAll", ref _mc294[40], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_288 = (Truthy(rc_286) ? InvokeC(rc_286, "querySelectorAll", ref _mc294[42], ((V)(".yg-btn"))) : Arr());
labels_289 = Arr();
{
r_290 = ((V)(0D));
while (true) {
if (!(Lt(r_290, GetLen(bt_288)))) break;
PushC(labels_289, ref _mc294[43], GetC(GetK(bt_288, r_290), "textContent", ref _ic293[97]));
PostInc(ref r_290, 1D);
}
}
te2_291 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_292 = (te2_291 is var _t307 && !Truthy(_t307) ? _t307 : InvokeC(te2_291, "querySelector", ref _mc294[44], ((V)("svg"))));
SetC(o_261, "result", Lit(ref _sh[8], _ln[8], (Truthy(svgT_292) ? InvokeC(svgT_292, "getAttribute", ref _mc294[45], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_291)), st_287, Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins")))), labels_289), ref _ic293[98]);
}
}
return InvokeC(GV("JSON", ref _ic293[99]), "stringify", ref _mc294[46], o_261);
return default;
}, 0, "ui", false), Fn((V _self308, int _argc309, V what_315, V i_316, V _a313, V _a314, V[] _rest310) => {
MC[] _mc322 = _mc;
V sh_317 = default;
V s2_318 = default;
V r2_319 = default;
V hud_320 = default;
V all_321 = default;
if (SEqS(what_315, "play")) {
sh_317 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_317) ? InvokeC(sh_317, "querySelector", ref _mc322[47], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_315, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_315, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_315, "opt")) {
s2_318 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_318) ? InvokeC(s2_318, "querySelectorAll", ref _mc322[48], ((V)(".yg-opt"))) : Arr()), i_316) is var _t323 && Truthy(_t323) ? _t323 : V.Null);
}
if (SEqS(what_315, "res")) {
r2_319 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_319) ? InvokeC(r2_319, "querySelectorAll", ref _mc322[49], ((V)(".yg-btn"))) : Arr()), i_316) is var _t324 && Truthy(_t324) ? _t324 : V.Null);
}
if (SEqS(what_315, "btn")) {
hud_320 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_321 = (Truthy(hud_320) ? InvokeC(hud_320, "querySelectorAll", ref _mc322[50], ((V)("button"))) : Arr());
return (GetK(all_321, i_316) is var _t325 && Truthy(_t325) ? _t325 : V.Null);
}
if (SEqS(what_315, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self326, int _argc327, V el_333, V _a330, V _a331, V _a332, V[] _rest328) => {
MC[] _mc334 = _mc;
if (Truthy(el_333)) {
InvokeC(el_333, "dispatchEvent", ref _mc334[51], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self335, int _argc336, V el_342, V _a339, V _a340, V _a341, V[] _rest337) => {
MC[] _mc343 = _mc;
if (Truthy(el_342)) {
InvokeC(el_342, "dispatchEvent", ref _mc343[52], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self344, int _argc345, V type_351, V x_352, V y_353, V _a350, V[] _rest346) => {
MC[] _mc356 = _mc;
IC[] _ic355 = _ic;
V inp_354 = default;
inp_354 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_354))) {
return default;
}
SetC(inp_354, "__rect", Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), GetC(Call(Y_17, V.Undef), "W", ref _ic355[100]), GetC(Call(Y_17, V.Undef), "H", ref _ic355[101])), ref _ic355[102]);
InvokeC(inp_354, "dispatchEvent", ref _mc356[53], Call(ev_21, V.Undef, type_351, x_352, y_353));
return default;
}, 3, "pointer", false), Fn((V _self357, int _argc358, V _a360, V _a361, V _a362, V _a363, V[] _rest359) => {
V s_364 = default;
s_364 = sfx_13;
sfx_13 = Arr();
return s_364;
return default;
}, 0, "sfx", false), Fn((V _self365, int _argc366, V _a368, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc373 = _mc;
IC[] _ic372 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic372[103]), "getItem", ref _mc373[54], ((V)("yardgames.v1")));
} catch (System.Exception _ex374) {
V e_375 = default;
e_375 = Caught(_ex374);
return V.Null;
}
return default;
}, 0, "saved", false)), ref _ic130[104]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic130[105]) is var _t376 && Truthy(_t376) ? _t376 : NewObj(0).V), ref _ic130[106]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
