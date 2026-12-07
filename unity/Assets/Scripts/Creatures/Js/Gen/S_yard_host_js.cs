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
_ic = NewIC(108);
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
SetC(G_8, "__yard", Lit(ref _sh[10], _ln[10], Fn((V _self142, int _argc143, V id_149, V key_150, V lite_151, V _a148, V[] _rest144) => {
MC[] _mc169 = _mc;
IC[] _ic159 = _ic;
V y_152 = default;
V g_153 = default;
V SQ_154 = default;
V c_155 = default;
V picks_156 = default;
V i_157 = default;
V hub0_158 = default;
Call(hook_24, V.Undef);
y_152 = Call(Y_17, V.Undef);
if ((!(Truthy(y_152)) || !(Truthy(GetC(y_152, "mount", ref _ic159[10]))))) {
return (false ? V.True : V.False);
}
SetC(y_152, "camLite", (!SEq(lite_151, (false ? V.True : V.False)) ? V.True : V.False), ref _ic159[11]);
g_153 = GetI(InvokeC(GetC(y_152, "GAMES", ref _ic159[13]), "filter", ref _mc169[9], Fn((V _self160, int _argc161, V x_167, V _a164, V _a165, V _a166, V[] _rest162) => {
IC[] _ic168 = _ic;
return (SEq(GetC(x_167, "id", ref _ic168[12]), id_149) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_153))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic159[14]), "createElement", ref _mc169[10], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic159[15]);
InvokeC(GetC(GV("document", ref _ic159[16]), "body", ref _ic159[17]), "appendChild", ref _mc169[11], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_152, "mount", ref _mc169[12], root_10);
SQ_154 = GetC(G_8, "SquishSquad", ref _ic159[18]);
c_155 = (Truthy((SQ_154 is var _t180 && !Truthy(_t180) ? _t180 : GetC(SQ_154, "ROSTER", ref _ic159[21]))) ? GetI(InvokeC(GetC(SQ_154, "ROSTER", ref _ic159[20]), "filter", ref _mc169[13], Fn((V _self170, int _argc171, V x_177, V _a174, V _a175, V _a176, V[] _rest172) => {
IC[] _ic178 = _ic;
return (x_177 is var _t179 && !Truthy(_t179) ? _t179 : (SEq(GetC(x_177, "key", ref _ic178[19]), key_150) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_155)) {
picks_156 = InvokeC(root_10, "querySelectorAll", ref _mc169[14], ((V)(".yg-pick")));
{
i_157 = ((V)(0D));
while (true) {
if (!(Lt(i_157, GetLen(picks_156)))) break;
if (SEq(GetC(GetK(picks_156, i_157), "title", ref _ic159[22]), GetC(c_155, "name", ref _ic159[23]))) {
InvokeC(GetK(picks_156, i_157), "dispatchEvent", ref _mc169[15], Call(ev_21, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_157, 1D);
}
}
}
hub0_158 = GetC(app_11, "hub", ref _ic159[24]);
SetC(app_11, "hub", Fn((V _self182, int _argc183, V _a185, V _a186, V _a187, V _a188, V[] _rest184) => {
Call(hub0_158, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic159[25]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc169[16], g_153);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self189, int _argc190, V _a192, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc197 = _mc;
if (Truthy((app_11 is var _t196 && !Truthy(_t196) ? _t196 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc197[17]);
} catch (System.Exception _ex198) {
V e_199 = default;
e_199 = Caught(_ex198);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self200, int _argc201, V _a203, V _a204, V _a205, V _a206, V[] _rest202) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self207, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
IC[] _ic215 = _ic;
V st_214 = default;
st_214 = Call(q_20, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_214) ? GetC(st_214, "childNodes", ref _ic215[26]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self216, int _argc217, V h_223, V _a220, V _a221, V _a222, V[] _rest218) => {
MC[] _mc229 = _mc;
IC[] _ic227 = _ic;
V s_224 = default;
V m_225 = default;
V o_226 = default;
s_224 = GetC(h_223, "style", ref _ic227[27]);
m_225 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc229[18], (GetC(s_224, "transform", ref _ic227[28]) is var _t228 && Truthy(_t228) ? _t228 : ((V)(""))));
o_226 = InvokeC((GetC(s_224, "transformOrigin", ref _ic227[29]) is var _t230 && Truthy(_t230) ? _t230 : ((V)("50% 93%"))), "split", ref _mc229[19], ((V)(" ")));
return Arr(Call(pc_25, V.Undef, GetC(s_224, "left", ref _ic227[30])), Call(pc_25, V.Undef, GetC(s_224, "top", ref _ic227[31])), Call(pc_25, V.Undef, GetC(s_224, "width", ref _ic227[32])), Call(pc_25, V.Undef, GetC(s_224, "height", ref _ic227[33])), ((V)((Truthy(m_225) ? ToNum(GetI(m_225, 1)) : 0D))), Call(pc_25, V.Undef, GetI(o_226, 0)), Call(pc_25, V.Undef, GetI(o_226, 1)), (((V)(ToNum(GetC(s_224, "zIndex", ref _ic227[34])))) is var _t231 && Truthy(_t231) ? _t231 : ((V)(0D))), ((V)((SEqS(GetC(s_224, "visibility", ref _ic227[35]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_224, "display", ref _ic227[36]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self232, int _argc233, V el_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc251 = _mc;
IC[] _ic248 = _ic;
V s_240 = default;
V t_241 = default;
V op_242 = default;
V no_243 = default;
V tx_244 = default;
V ty_245 = default;
V sc_246 = default;
V o_247 = default;
s_240 = GetC(el_239, "style", ref _ic248[37]);
t_241 = (GetC(s_240, "transform", ref _ic248[38]) is var _t249 && Truthy(_t249) ? _t249 : ((V)("")));
op_242 = GetC(s_240, "opacity", ref _ic248[39]);
no_243 = ((SEqS(op_242, "") || op_242.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_241)) ? V.True : V.False) is var _t250 && !Truthy(_t250) ? _t250 : no_243))) {
return ((V)(0D));
}
tx_244 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc251[20], t_241);
ty_245 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc251[21], t_241);
sc_246 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc251[22], t_241);
o_247 = InvokeC((GetC(s_240, "transformOrigin", ref _ic248[40]) is var _t252 && Truthy(_t252) ? _t252 : ((V)("50% 50%"))), "split", ref _mc251[23], ((V)(" ")));
return Arr(((V)((Truthy(tx_244) ? ToNum(GetI(tx_244, 1)) : 0D))), ((V)((Truthy(ty_245) ? ToNum(GetI(ty_245, 1)) : 0D))), ((V)((Truthy(sc_246) ? ToNum(GetI(sc_246, 1)) : 1D))), Call(pc_25, V.Undef, GetI(o_247, 0)), Call(pc_25, V.Undef, (GetI(o_247, 1) is var _t253 && Truthy(_t253) ? _t253 : ((V)("50%")))), ((V)((Truthy(no_243) ? 1D : ToNum(op_242)))));
return default;
}, 1, "layer", false), Fn((V _self254, int _argc255, V _a257, V _a258, V _a259, V _a260, V[] _rest256) => {
MC[] _mc295 = _mc;
IC[] _ic294 = _ic;
V y_261 = default;
V o_262 = default;
V ov_263 = default;
V oc_264 = default;
V tm_265 = default;
V hud_266 = default;
V i_267 = default;
V e_268 = default;
V spans_269 = default;
V kids_270 = default;
V j_271 = default;
V bs_272 = default;
V btns_273 = default;
V b_274 = default;
V ic_275 = default;
V bl_276 = default;
V tl_277 = default;
V t_278 = default;
V te_279 = default;
V sh_280 = default;
V how_281 = default;
V li_282 = default;
V opts_283 = default;
V ob_284 = default;
V k_285 = default;
V p_286 = default;
V rc_287 = default;
V st_288 = default;
V bt_289 = default;
V labels_290 = default;
V r_291 = default;
V te2_292 = default;
V svgT_293 = default;
y_261 = Call(Y_17, V.Undef);
o_262 = Lit(ref _sh[1], _ln[1], GetC(y_261, "W", ref _ic294[41]), GetC(y_261, "H", ref _ic294[42]));
ov_263 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_264 = (Truthy(ov_263) ? GetC(ov_263, "className", ref _ic294[43]) : ((V)("")));
SetC(o_262, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc295[26], oc_264)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc295[25], oc_264)) ? "intro" : (Truthy(InvokeC(ov_263, "querySelector", ref _mc295[24], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic294[44]);
tm_265 = Call(q_20, V.Undef, ((V)(".yg-time")));
SetC(o_262, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))), ref _ic294[45]);
SetC(o_262, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))), ref _ic294[46]);
SetC(o_262, "time", (Truthy((tm_265 is var _t296 && !Truthy(_t296) ? _t296 : (!SEqS(GetC(GetC(tm_265, "style", ref _ic294[47]), "display", ref _ic294[48]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_265) : ((V)(""))), ref _ic294[49]);
SetC(o_262, "hurry", Call(cls_23, V.Undef, tm_265, ((V)("yg-hurry"))), ref _ic294[50]);
SetC(o_262, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))), ref _ic294[51]);
SetC(o_262, "extra", Arr(), ref _ic294[52]);
hud_266 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_266)) {
{
i_267 = ((V)(0D));
while (true) {
if (!(Lt(i_267, GetLen(GetC(hud_266, "childNodes", ref _ic294[53]))))) break;
e_268 = GetK(GetC(hud_266, "childNodes", ref _ic294[54]), i_267);
if (Truthy((((!(Truthy(GetC(e_268, "classList", ref _ic294[55]))) ? V.True : V.False) is var _t298 && Truthy(_t298) ? _t298 : Call(cls_23, V.Undef, e_268, ((V)("yg-top")))) is var _t299 && Truthy(_t299) ? _t299 : Call(cls_23, V.Undef, e_268, ((V)("yg-hint")))))) {
goto _cont297;
}
if (Truthy(Call(cls_23, V.Undef, e_268, ((V)("yg-pill"))))) {
spans_269 = Arr();
kids_270 = GetC(e_268, "childNodes", ref _ic294[56]);
{
j_271 = ((V)(0D));
while (true) {
if (!(Lt(j_271, GetLen(kids_270)))) break;
if (SEqN(GetC(GetK(kids_270, j_271), "nodeType", ref _ic294[57]), 1D)) {
PushC(spans_269, ref _mc295[27], Arr(GetC(GetK(kids_270, j_271), "textContent", ref _ic294[58]), (GetC(GetC(GetK(kids_270, j_271), "style", ref _ic294[59]), "color", ref _ic294[60]) is var _t301 && Truthy(_t301) ? _t301 : ((V)("")))));
}
PostInc(ref j_271, 1D);
}
}
PushC(GetC(o_262, "extra", ref _ic294[64]), ref _mc295[28], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_268, "style", ref _ic294[61]), "cssText", ref _ic294[62]), GetC(e_268, "textContent", ref _ic294[63]), spans_269));
} else {
bs_272 = Arr();
btns_273 = InvokeC(e_268, "querySelectorAll", ref _mc295[29], ((V)("button")));
{
b_274 = ((V)(0D));
while (true) {
if (!(Lt(b_274, GetLen(btns_273)))) break;
ic_275 = InvokeC(GetK(btns_273, b_274), "querySelector", ref _mc295[30], ((V)("svg")));
bl_276 = GetIdx(GetC(GetK(btns_273, b_274), "childNodes", ref _ic294[65]), (ToNum(GetLen(GetC(GetK(btns_273, b_274), "childNodes", ref _ic294[66]))) - 1D));
PushC(bs_272, ref _mc295[31], Lit(ref _sh[3], _ln[3], (Truthy(bl_276) ? GetC(bl_276, "textContent", ref _ic294[67]) : ((V)(""))), GetC(GetC(GetK(btns_273, b_274), "style", ref _ic294[68]), "color", ref _ic294[69]), GetC(GetC(GetK(btns_273, b_274), "style", ref _ic294[70]), "cssText", ref _ic294[71]), (Truthy(ic_275) ? GetC(ic_275, "outerHTML", ref _ic294[72]) : ((V)("")))));
PostInc(ref b_274, 1D);
}
}
PushC(GetC(o_262, "extra", ref _ic294[75]), ref _mc295[32], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_268, "style", ref _ic294[73]), "cssText", ref _ic294[74]), bs_272));
}
_cont297: ;
PostInc(ref i_267, 1D);
}
}
}
SetC(o_262, "toasts", Arr(), ref _ic294[76]);
tl_277 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_277)) {
{
t_278 = ((V)(0D));
while (true) {
if (!(Lt(t_278, GetLen(GetC(tl_277, "childNodes", ref _ic294[77]))))) break;
te_279 = GetK(GetC(tl_277, "childNodes", ref _ic294[78]), t_278);
if (!(Truthy(GetC(te_279, "__tid", ref _ic294[79])))) {
SetC(te_279, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic294[80]);
}
PushC(GetC(o_262, "toasts", ref _ic294[89]), ref _mc295[33], Lit(ref _sh[5], _ln[5], GetC(te_279, "__tid", ref _ic294[81]), GetC(te_279, "textContent", ref _ic294[82]), Call(pc_25, V.Undef, GetC(GetC(te_279, "style", ref _ic294[83]), "left", ref _ic294[84])), Call(pc_25, V.Undef, GetC(GetC(te_279, "style", ref _ic294[85]), "top", ref _ic294[86])), (GetC(GetC(te_279, "style", ref _ic294[87]), "color", ref _ic294[88]) is var _t304 && Truthy(_t304) ? _t304 : ((V)("#ffffff"))), Call(cls_23, V.Undef, te_279, ((V)("yg-big")))));
PostInc(ref t_278, 1D);
}
}
}
if (SEqS(GetC(o_262, "phase", ref _ic294[90]), "intro")) {
sh_280 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_281 = Arr();
li_282 = (Truthy(sh_280) ? InvokeC(sh_280, "querySelectorAll", ref _mc295[34], ((V)(".yg-how li"))) : Arr());
opts_283 = Arr();
ob_284 = (Truthy(sh_280) ? InvokeC(sh_280, "querySelectorAll", ref _mc295[35], ((V)(".yg-opt"))) : Arr());
{
k_285 = ((V)(0D));
while (true) {
if (!(Lt(k_285, GetLen(li_282)))) break;
PushC(how_281, ref _mc295[36], GetC(GetK(li_282, k_285), "textContent", ref _ic294[91]));
PostInc(ref k_285, 1D);
}
}
{
p_286 = ((V)(0D));
while (true) {
if (!(Lt(p_286, GetLen(ob_284)))) break;
PushC(opts_283, ref _mc295[37], Lit(ref _sh[6], _ln[6], GetC(GetK(ob_284, p_286), "textContent", ref _ic294[92]), Call(cls_23, V.Undef, GetK(ob_284, p_286), ((V)("on")))));
PostInc(ref p_286, 1D);
}
}
SetC(o_262, "intro", Lit(ref _sh[7], _ln[7], how_281, opts_283, Call(txt_22, V.Undef, (Truthy(sh_280) ? InvokeC(sh_280, "querySelector", ref _mc295[38], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_263, "style", ref _ic294[94]), "getPropertyValue", ref _ic294[95])) ? InvokeC(GetC(ov_263, "style", ref _ic294[93]), "getPropertyValue", ref _mc295[39], ((V)("--gc"))) : ((V)("")))), ref _ic294[96]);
} else {
if (SEqS(GetC(o_262, "phase", ref _ic294[97]), "result")) {
rc_287 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_288 = (Truthy(rc_287) ? (Truthy(InvokeC(rc_287, "querySelector", ref _mc295[41], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_287, "querySelectorAll", ref _mc295[40], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_289 = (Truthy(rc_287) ? InvokeC(rc_287, "querySelectorAll", ref _mc295[42], ((V)(".yg-btn"))) : Arr());
labels_290 = Arr();
{
r_291 = ((V)(0D));
while (true) {
if (!(Lt(r_291, GetLen(bt_289)))) break;
PushC(labels_290, ref _mc295[43], GetC(GetK(bt_289, r_291), "textContent", ref _ic294[98]));
PostInc(ref r_291, 1D);
}
}
te2_292 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_293 = (te2_292 is var _t308 && !Truthy(_t308) ? _t308 : InvokeC(te2_292, "querySelector", ref _mc295[44], ((V)("svg"))));
SetC(o_262, "result", Lit(ref _sh[8], _ln[8], (Truthy(svgT_293) ? InvokeC(svgT_293, "getAttribute", ref _mc295[45], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_292)), st_288, Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins")))), labels_290), ref _ic294[99]);
}
}
return InvokeC(GV("JSON", ref _ic294[100]), "stringify", ref _mc295[46], o_262);
return default;
}, 0, "ui", false), Fn((V _self309, int _argc310, V what_316, V i_317, V _a314, V _a315, V[] _rest311) => {
MC[] _mc323 = _mc;
V sh_318 = default;
V s2_319 = default;
V r2_320 = default;
V hud_321 = default;
V all_322 = default;
if (SEqS(what_316, "play")) {
sh_318 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_318) ? InvokeC(sh_318, "querySelector", ref _mc323[47], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_316, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_316, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_316, "opt")) {
s2_319 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_319) ? InvokeC(s2_319, "querySelectorAll", ref _mc323[48], ((V)(".yg-opt"))) : Arr()), i_317) is var _t324 && Truthy(_t324) ? _t324 : V.Null);
}
if (SEqS(what_316, "res")) {
r2_320 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_320) ? InvokeC(r2_320, "querySelectorAll", ref _mc323[49], ((V)(".yg-btn"))) : Arr()), i_317) is var _t325 && Truthy(_t325) ? _t325 : V.Null);
}
if (SEqS(what_316, "btn")) {
hud_321 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_322 = (Truthy(hud_321) ? InvokeC(hud_321, "querySelectorAll", ref _mc323[50], ((V)("button"))) : Arr());
return (GetK(all_322, i_317) is var _t326 && Truthy(_t326) ? _t326 : V.Null);
}
if (SEqS(what_316, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self327, int _argc328, V el_334, V _a331, V _a332, V _a333, V[] _rest329) => {
MC[] _mc335 = _mc;
if (Truthy(el_334)) {
InvokeC(el_334, "dispatchEvent", ref _mc335[51], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self336, int _argc337, V el_343, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc344 = _mc;
if (Truthy(el_343)) {
InvokeC(el_343, "dispatchEvent", ref _mc344[52], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self345, int _argc346, V type_352, V x_353, V y_354, V _a351, V[] _rest347) => {
MC[] _mc357 = _mc;
IC[] _ic356 = _ic;
V inp_355 = default;
inp_355 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_355))) {
return default;
}
SetC(inp_355, "__rect", Lit(ref _sh[9], _ln[9], ((V)(0D)), ((V)(0D)), GetC(Call(Y_17, V.Undef), "W", ref _ic356[101]), GetC(Call(Y_17, V.Undef), "H", ref _ic356[102])), ref _ic356[103]);
InvokeC(inp_355, "dispatchEvent", ref _mc357[53], Call(ev_21, V.Undef, type_352, x_353, y_354));
return default;
}, 3, "pointer", false), Fn((V _self358, int _argc359, V _a361, V _a362, V _a363, V _a364, V[] _rest360) => {
V s_365 = default;
s_365 = sfx_13;
sfx_13 = Arr();
return s_365;
return default;
}, 0, "sfx", false), Fn((V _self366, int _argc367, V _a369, V _a370, V _a371, V _a372, V[] _rest368) => {
MC[] _mc374 = _mc;
IC[] _ic373 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic373[104]), "getItem", ref _mc374[54], ((V)("yardgames.v1")));
} catch (System.Exception _ex375) {
V e_376 = default;
e_376 = Caught(_ex375);
return V.Null;
}
return default;
}, 0, "saved", false)), ref _ic130[105]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic130[106]) is var _t377 && Truthy(_t377) ? _t377 : NewObj(0).V), ref _ic130[107]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
