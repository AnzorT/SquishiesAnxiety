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

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
RX1 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
RX2 = JsRegExp.Compile("yg-intro", "");
RX3 = JsRegExp.Compile("yg-show", "");
_ic = NewIC(103);
_mc = NewMC(50);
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
new string[] { "open", "close", "closed", "stage", "box", "ui", "el", "click", "press", "pointer", "sfx", "saved" }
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
}, 1, "box", false), Fn((V _self231, int _argc232, V _a234, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc272 = _mc;
IC[] _ic271 = _ic;
V y_238 = default;
V o_239 = default;
V ov_240 = default;
V oc_241 = default;
V tm_242 = default;
V hud_243 = default;
V i_244 = default;
V e_245 = default;
V spans_246 = default;
V kids_247 = default;
V j_248 = default;
V bs_249 = default;
V btns_250 = default;
V b_251 = default;
V ic_252 = default;
V bl_253 = default;
V tl_254 = default;
V t_255 = default;
V te_256 = default;
V sh_257 = default;
V how_258 = default;
V li_259 = default;
V opts_260 = default;
V ob_261 = default;
V k_262 = default;
V p_263 = default;
V rc_264 = default;
V st_265 = default;
V bt_266 = default;
V labels_267 = default;
V r_268 = default;
V te2_269 = default;
V svgT_270 = default;
y_238 = Call(Y_17, V.Undef);
o_239 = Lit(ref _sh[1], _ln[1], GetC(y_238, "W", ref _ic271[36]), GetC(y_238, "H", ref _ic271[37]));
ov_240 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_241 = (Truthy(ov_240) ? GetC(ov_240, "className", ref _ic271[38]) : ((V)("")));
SetC(o_239, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX3, "yg-show", ""), "test", ref _mc272[22], oc_241)) ? (Truthy(InvokeC(NewRegExp(RX2, "yg-intro", ""), "test", ref _mc272[21], oc_241)) ? "intro" : (Truthy(InvokeC(ov_240, "querySelector", ref _mc272[20], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic271[39]);
tm_242 = Call(q_20, V.Undef, ((V)(".yg-time")));
SetC(o_239, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))), ref _ic271[40]);
SetC(o_239, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))), ref _ic271[41]);
SetC(o_239, "time", (Truthy((tm_242 is var _t273 && !Truthy(_t273) ? _t273 : (!SEqS(GetC(GetC(tm_242, "style", ref _ic271[42]), "display", ref _ic271[43]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_242) : ((V)(""))), ref _ic271[44]);
SetC(o_239, "hurry", Call(cls_23, V.Undef, tm_242, ((V)("yg-hurry"))), ref _ic271[45]);
SetC(o_239, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))), ref _ic271[46]);
SetC(o_239, "extra", Arr(), ref _ic271[47]);
hud_243 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_243)) {
{
i_244 = ((V)(0D));
while (true) {
if (!(Lt(i_244, GetLen(GetC(hud_243, "childNodes", ref _ic271[48]))))) break;
e_245 = GetK(GetC(hud_243, "childNodes", ref _ic271[49]), i_244);
if (Truthy((((!(Truthy(GetC(e_245, "classList", ref _ic271[50]))) ? V.True : V.False) is var _t275 && Truthy(_t275) ? _t275 : Call(cls_23, V.Undef, e_245, ((V)("yg-top")))) is var _t276 && Truthy(_t276) ? _t276 : Call(cls_23, V.Undef, e_245, ((V)("yg-hint")))))) {
goto _cont274;
}
if (Truthy(Call(cls_23, V.Undef, e_245, ((V)("yg-pill"))))) {
spans_246 = Arr();
kids_247 = GetC(e_245, "childNodes", ref _ic271[51]);
{
j_248 = ((V)(0D));
while (true) {
if (!(Lt(j_248, GetLen(kids_247)))) break;
if (SEqN(GetC(GetK(kids_247, j_248), "nodeType", ref _ic271[52]), 1D)) {
PushC(spans_246, ref _mc272[23], Arr(GetC(GetK(kids_247, j_248), "textContent", ref _ic271[53]), (GetC(GetC(GetK(kids_247, j_248), "style", ref _ic271[54]), "color", ref _ic271[55]) is var _t278 && Truthy(_t278) ? _t278 : ((V)("")))));
}
PostInc(ref j_248, 1D);
}
}
PushC(GetC(o_239, "extra", ref _ic271[59]), ref _mc272[24], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_245, "style", ref _ic271[56]), "cssText", ref _ic271[57]), GetC(e_245, "textContent", ref _ic271[58]), spans_246));
} else {
bs_249 = Arr();
btns_250 = InvokeC(e_245, "querySelectorAll", ref _mc272[25], ((V)("button")));
{
b_251 = ((V)(0D));
while (true) {
if (!(Lt(b_251, GetLen(btns_250)))) break;
ic_252 = InvokeC(GetK(btns_250, b_251), "querySelector", ref _mc272[26], ((V)("svg")));
bl_253 = GetIdx(GetC(GetK(btns_250, b_251), "childNodes", ref _ic271[60]), (ToNum(GetLen(GetC(GetK(btns_250, b_251), "childNodes", ref _ic271[61]))) - 1D));
PushC(bs_249, ref _mc272[27], Lit(ref _sh[3], _ln[3], (Truthy(bl_253) ? GetC(bl_253, "textContent", ref _ic271[62]) : ((V)(""))), GetC(GetC(GetK(btns_250, b_251), "style", ref _ic271[63]), "color", ref _ic271[64]), GetC(GetC(GetK(btns_250, b_251), "style", ref _ic271[65]), "cssText", ref _ic271[66]), (Truthy(ic_252) ? GetC(ic_252, "outerHTML", ref _ic271[67]) : ((V)("")))));
PostInc(ref b_251, 1D);
}
}
PushC(GetC(o_239, "extra", ref _ic271[70]), ref _mc272[28], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_245, "style", ref _ic271[68]), "cssText", ref _ic271[69]), bs_249));
}
_cont274: ;
PostInc(ref i_244, 1D);
}
}
}
SetC(o_239, "toasts", Arr(), ref _ic271[71]);
tl_254 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_254)) {
{
t_255 = ((V)(0D));
while (true) {
if (!(Lt(t_255, GetLen(GetC(tl_254, "childNodes", ref _ic271[72]))))) break;
te_256 = GetK(GetC(tl_254, "childNodes", ref _ic271[73]), t_255);
if (!(Truthy(GetC(te_256, "__tid", ref _ic271[74])))) {
SetC(te_256, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic271[75]);
}
PushC(GetC(o_239, "toasts", ref _ic271[84]), ref _mc272[29], Lit(ref _sh[5], _ln[5], GetC(te_256, "__tid", ref _ic271[76]), GetC(te_256, "textContent", ref _ic271[77]), Call(pc_25, V.Undef, GetC(GetC(te_256, "style", ref _ic271[78]), "left", ref _ic271[79])), Call(pc_25, V.Undef, GetC(GetC(te_256, "style", ref _ic271[80]), "top", ref _ic271[81])), (GetC(GetC(te_256, "style", ref _ic271[82]), "color", ref _ic271[83]) is var _t281 && Truthy(_t281) ? _t281 : ((V)("#ffffff"))), Call(cls_23, V.Undef, te_256, ((V)("yg-big")))));
PostInc(ref t_255, 1D);
}
}
}
if (SEqS(GetC(o_239, "phase", ref _ic271[85]), "intro")) {
sh_257 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_258 = Arr();
li_259 = (Truthy(sh_257) ? InvokeC(sh_257, "querySelectorAll", ref _mc272[30], ((V)(".yg-how li"))) : Arr());
opts_260 = Arr();
ob_261 = (Truthy(sh_257) ? InvokeC(sh_257, "querySelectorAll", ref _mc272[31], ((V)(".yg-opt"))) : Arr());
{
k_262 = ((V)(0D));
while (true) {
if (!(Lt(k_262, GetLen(li_259)))) break;
PushC(how_258, ref _mc272[32], GetC(GetK(li_259, k_262), "textContent", ref _ic271[86]));
PostInc(ref k_262, 1D);
}
}
{
p_263 = ((V)(0D));
while (true) {
if (!(Lt(p_263, GetLen(ob_261)))) break;
PushC(opts_260, ref _mc272[33], Lit(ref _sh[6], _ln[6], GetC(GetK(ob_261, p_263), "textContent", ref _ic271[87]), Call(cls_23, V.Undef, GetK(ob_261, p_263), ((V)("on")))));
PostInc(ref p_263, 1D);
}
}
SetC(o_239, "intro", Lit(ref _sh[7], _ln[7], how_258, opts_260, Call(txt_22, V.Undef, (Truthy(sh_257) ? InvokeC(sh_257, "querySelector", ref _mc272[34], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_240, "style", ref _ic271[89]), "getPropertyValue", ref _ic271[90])) ? InvokeC(GetC(ov_240, "style", ref _ic271[88]), "getPropertyValue", ref _mc272[35], ((V)("--gc"))) : ((V)("")))), ref _ic271[91]);
} else {
if (SEqS(GetC(o_239, "phase", ref _ic271[92]), "result")) {
rc_264 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_265 = (Truthy(rc_264) ? GetLen(InvokeC(rc_264, "querySelectorAll", ref _mc272[36], ((V)(".yg-star.on")))) : ((V)(0D)));
bt_266 = (Truthy(rc_264) ? InvokeC(rc_264, "querySelectorAll", ref _mc272[37], ((V)(".yg-btn"))) : Arr());
labels_267 = Arr();
{
r_268 = ((V)(0D));
while (true) {
if (!(Lt(r_268, GetLen(bt_266)))) break;
PushC(labels_267, ref _mc272[38], GetC(GetK(bt_266, r_268), "textContent", ref _ic271[93]));
PostInc(ref r_268, 1D);
}
}
te2_269 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_270 = (te2_269 is var _t285 && !Truthy(_t285) ? _t285 : InvokeC(te2_269, "querySelector", ref _mc272[39], ((V)("svg"))));
SetC(o_239, "result", Lit(ref _sh[8], _ln[8], (Truthy(svgT_270) ? InvokeC(svgT_270, "getAttribute", ref _mc272[40], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_269)), st_265, Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins")))), labels_267), ref _ic271[94]);
}
}
return InvokeC(GV("JSON", ref _ic271[95]), "stringify", ref _mc272[41], o_239);
return default;
}, 0, "ui", false), Fn((V _self286, int _argc287, V what_293, V i_294, V _a291, V _a292, V[] _rest288) => {
MC[] _mc300 = _mc;
V sh_295 = default;
V s2_296 = default;
V r2_297 = default;
V hud_298 = default;
V all_299 = default;
if (SEqS(what_293, "play")) {
sh_295 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_295) ? InvokeC(sh_295, "querySelector", ref _mc300[42], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_293, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_293, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_293, "opt")) {
s2_296 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_296) ? InvokeC(s2_296, "querySelectorAll", ref _mc300[43], ((V)(".yg-opt"))) : Arr()), i_294) is var _t301 && Truthy(_t301) ? _t301 : V.Null);
}
if (SEqS(what_293, "res")) {
r2_297 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_297) ? InvokeC(r2_297, "querySelectorAll", ref _mc300[44], ((V)(".yg-btn"))) : Arr()), i_294) is var _t302 && Truthy(_t302) ? _t302 : V.Null);
}
if (SEqS(what_293, "btn")) {
hud_298 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_299 = (Truthy(hud_298) ? InvokeC(hud_298, "querySelectorAll", ref _mc300[45], ((V)("button"))) : Arr());
return (GetK(all_299, i_294) is var _t303 && Truthy(_t303) ? _t303 : V.Null);
}
if (SEqS(what_293, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self304, int _argc305, V el_311, V _a308, V _a309, V _a310, V[] _rest306) => {
MC[] _mc312 = _mc;
if (Truthy(el_311)) {
InvokeC(el_311, "dispatchEvent", ref _mc312[46], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self313, int _argc314, V el_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc321 = _mc;
if (Truthy(el_320)) {
InvokeC(el_320, "dispatchEvent", ref _mc321[47], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self322, int _argc323, V type_329, V x_330, V y_331, V _a328, V[] _rest324) => {
MC[] _mc334 = _mc;
IC[] _ic333 = _ic;
V inp_332 = default;
inp_332 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_332))) {
return default;
}
SetC(inp_332, "__rect", Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), GetC(Call(Y_17, V.Undef), "W", ref _ic333[96]), GetC(Call(Y_17, V.Undef), "H", ref _ic333[97])), ref _ic333[98]);
InvokeC(inp_332, "dispatchEvent", ref _mc334[48], Call(ev_21, V.Undef, type_329, x_330, y_331));
return default;
}, 3, "pointer", false), Fn((V _self335, int _argc336, V _a338, V _a339, V _a340, V _a341, V[] _rest337) => {
V s_342 = default;
s_342 = sfx_13;
sfx_13 = Arr();
return s_342;
return default;
}, 0, "sfx", false), Fn((V _self343, int _argc344, V _a346, V _a347, V _a348, V _a349, V[] _rest345) => {
MC[] _mc351 = _mc;
IC[] _ic350 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic350[99]), "getItem", ref _mc351[49], ((V)("yardgames.v1")));
} catch (System.Exception _ex352) {
V e_353 = default;
e_353 = Caught(_ex352);
return V.Null;
}
return default;
}, 0, "saved", false)), ref _ic130[100]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic130[101]) is var _t354 && Truthy(_t354) ? _t354 : NewObj(0).V), ref _ic130[102]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
