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
RX7 = JsRegExp.Compile("(^|;)\\s*right\\s*:", "");
_ic = NewIC(118);
_mc = NewMC(59);
_sh = new Shape[12];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
new string[] { "W", "H" },
new string[] { "kind", "css", "text", "spans" },
new string[] { "label", "color", "css", "icon" },
new string[] { "kind", "css", "buttons" },
new string[] { "right", "icon" },
new string[] { "id", "text", "x", "y", "col", "big" },
new string[] { "label", "on" },
new string[] { "how", "opts", "best", "color" },
new string[] { "title", "stars", "score", "sub", "coins", "buttons" },
new string[] { "left", "top", "width", "height" },
new string[] { "open", "close", "closed", "stage", "box", "layer", "ui", "el", "click", "press", "pointer", "sfx", "saved" }
};
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc148 = _mc;
IC[] _ic147 = _ic;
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
V padBtns_23 = default;
V cls_24 = default;
V hook_25 = default;
V pc_26 = default;
Y_17 = Fn((V _self27, int _argc28, V _a30, V _a31, V _a32, V _a33, V[] _rest29) => {
IC[] _ic34 = _ic;
return GetC(G_8, "YardGames", ref _ic34[0]);
return default;
}, 0, "Y", false);
under_19 = Fn((V _self35, int _argc36, V e_42, V _a39, V _a40, V _a41, V[] _rest37) => {
IC[] _ic45 = _ic;
V p_43 = default;
{
p_43 = e_42;
while (true) {
if (!(Truthy(p_43))) break;
if (SEq(p_43, root_10)) {
return (true ? V.True : V.False);
}
p_43 = GetC(p_43, "parentNode", ref _ic45[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_20 = Fn((V _self46, int _argc47, V sel_53, V _a50, V _a51, V _a52, V[] _rest48) => {
MC[] _mc56 = _mc;
IC[] _ic58 = _ic;
V one_54 = default;
V e_55 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
one_54 = InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc56[0], sel_53);
e_55 = (Truthy(one_54) ? GetK(qc_18, sel_53) : V.Null);
if (Truthy(((e_55 is var _t57 && !Truthy(_t57) ? _t57 : Call(under_19, V.Undef, e_55)) is var _t59 && !Truthy(_t59) ? _t59 : InvokeC(GetC(e_55, "classList", ref _ic58[2]), "contains", ref _mc56[2], InvokeC(sel_53, "slice", ref _mc56[1], ((V)(1D))))))) {
return e_55;
}
e_55 = InvokeC(root_10, "querySelector", ref _mc56[3], sel_53);
if (Truthy(one_54)) {
SetK(qc_18, sel_53, e_55);
}
return e_55;
return default;
}, 1, "q", false);
ev_21 = Fn((V _self60, int _argc61, V type_67, V x_68, V y_69, V _a66, V[] _rest62) => {
return Lit(ref _sh[0], _ln[0], type_67, (x_68 is var _t70 && Truthy(_t70) ? _t70 : ((V)(0D))), (y_69 is var _t71 && Truthy(_t71) ? _t71 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_16, f0_16);
return default;
}, 3, "ev", false);
txt_22 = Fn((V _self72, int _argc73, V el_79, V _a76, V _a77, V _a78, V[] _rest74) => {
IC[] _ic80 = _ic;
return (Truthy(el_79) ? GetC(el_79, "textContent", ref _ic80[3]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_23 = Fn((V _self81, int _argc82, V _a84, V _a85, V _a86, V _a87, V[] _rest83) => {
MC[] _mc96 = _mc;
IC[] _ic93 = _ic;
V st_88 = default;
V k_89 = default;
V o_90 = default;
V i_91 = default;
V j_92 = default;
st_88 = Call(q_20, V.Undef, ((V)(".yg-stage")));
k_89 = (Truthy(st_88) ? GetC(st_88, "childNodes", ref _ic93[4]) : Arr());
o_90 = Arr();
{
i_91 = ((V)(0D));
while (true) {
if (!(Lt(i_91, GetLen(k_89)))) break;
if (Truthy(Call(cls_24, V.Undef, GetK(k_89, i_91), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_89, i_91), "style", ref _ic93[5]), "display", ref _ic93[6]), "none")) {
return o_90;
}
{
j_92 = ((V)(0D));
while (true) {
if (!(Lt(j_92, GetLen(GetC(GetK(k_89, i_91), "childNodes", ref _ic93[7]))))) break;
if (Truthy(Call(cls_24, V.Undef, GetK(GetC(GetK(k_89, i_91), "childNodes", ref _ic93[8]), j_92), ((V)("ygs-btn"))))) {
PushC(o_90, ref _mc96[4], GetK(GetC(GetK(k_89, i_91), "childNodes", ref _ic93[9]), j_92));
}
PostInc(ref j_92, 1D);
}
}
return o_90;
}
PostInc(ref i_91, 1D);
}
}
return o_90;
return default;
}, 0, "padBtns", false);
cls_24 = Fn((V _self97, int _argc98, V el_104, V c_105, V _a102, V _a103, V[] _rest99) => {
MC[] _mc108 = _mc;
IC[] _ic106 = _ic;
return (!(!(Truthy(((el_104 is var _t107 && !Truthy(_t107) ? _t107 : GetC(el_104, "classList", ref _ic106[10])) is var _t109 && !Truthy(_t109) ? _t109 : InvokeC(GetC(el_104, "classList", ref _ic106[11]), "contains", ref _mc108[5], c_105))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_25 = Fn((V _self110, int _argc111, V _a113, V _a114, V _a115, V _a116, V[] _rest112) => {
MC[] _mc137 = _mc;
IC[] _ic136 = _ic;
V y_117 = default;
y_117 = Call(Y_17, V.Undef);
if (Truthy(((!(Truthy(y_117)) ? V.True : V.False) is var _t118 && Truthy(_t118) ? _t118 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_117, "SFX", ref _ic136[13])), "forEach", ref _mc137[7], Fn((V _self119, int _argc120, V k_126, V _a123, V _a124, V _a125, V[] _rest121) => {
IC[] _ic135 = _ic;
SetK(GetC(y_117, "SFX", ref _ic135[12]), k_126, Fn((V _self127, int _argc128, V _a130, V _a131, V _a132, V _a133, V[] _rest129) => {
MC[] _mc134 = _mc;
PushC(sfx_13, ref _mc134[6], k_126);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_26 = Fn((V _self138, int _argc139, V v_145, V _a142, V _a143, V _a144, V[] _rest140) => {
V n_146 = default;
n_146 = ((V)(ParseFloat(v_145)));
return (double.IsNaN(ToNum(n_146)) ? ((V)(0D)) : n_146);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic147[14]) is var _t149 && !Truthy(_t149) ? _t149 : InvokeC(G_8, "__readFile", ref _mc148[8], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic147[15]), "setItem", ref _mc148[9], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex150) {
V e_151 = default;
e_151 = Caught(_ex150);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
f0_16 = Fn((V _self152, int _argc153, V _a155, V _a156, V _a157, V _a158, V[] _rest154) => {

return default;
}, 0, "", false);
qc_18 = NewObj(0).V;
SetC(G_8, "__yard", Lit(ref _sh[11], _ln[11], Fn((V _self159, int _argc160, V id_166, V key_167, V _a164, V _a165, V[] _rest161) => {
MC[] _mc185 = _mc;
IC[] _ic175 = _ic;
V y_168 = default;
V g_169 = default;
V SQ_170 = default;
V c_171 = default;
V picks_172 = default;
V i_173 = default;
V hub0_174 = default;
Call(hook_25, V.Undef);
y_168 = Call(Y_17, V.Undef);
if ((!(Truthy(y_168)) || !(Truthy(GetC(y_168, "mount", ref _ic175[16]))))) {
return (false ? V.True : V.False);
}
g_169 = GetI(InvokeC(GetC(y_168, "GAMES", ref _ic175[18]), "filter", ref _mc185[10], Fn((V _self176, int _argc177, V x_183, V _a180, V _a181, V _a182, V[] _rest178) => {
IC[] _ic184 = _ic;
return (SEq(GetC(x_183, "id", ref _ic184[17]), id_166) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_169))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic175[19]), "createElement", ref _mc185[11], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic175[20]);
InvokeC(GetC(GV("document", ref _ic175[21]), "body", ref _ic175[22]), "appendChild", ref _mc185[12], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_168, "mount", ref _mc185[13], root_10);
SQ_170 = GetC(G_8, "SquishSquad", ref _ic175[23]);
c_171 = (Truthy((SQ_170 is var _t196 && !Truthy(_t196) ? _t196 : GetC(SQ_170, "ROSTER", ref _ic175[26]))) ? GetI(InvokeC(GetC(SQ_170, "ROSTER", ref _ic175[25]), "filter", ref _mc185[14], Fn((V _self186, int _argc187, V x_193, V _a190, V _a191, V _a192, V[] _rest188) => {
IC[] _ic194 = _ic;
return (x_193 is var _t195 && !Truthy(_t195) ? _t195 : (SEq(GetC(x_193, "key", ref _ic194[24]), key_167) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_171)) {
picks_172 = InvokeC(root_10, "querySelectorAll", ref _mc185[15], ((V)(".yg-pick")));
{
i_173 = ((V)(0D));
while (true) {
if (!(Lt(i_173, GetLen(picks_172)))) break;
if (SEq(GetC(GetK(picks_172, i_173), "title", ref _ic175[27]), GetC(c_171, "name", ref _ic175[28]))) {
InvokeC(GetK(picks_172, i_173), "dispatchEvent", ref _mc185[16], Call(ev_21, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_173, 1D);
}
}
}
hub0_174 = GetC(app_11, "hub", ref _ic175[29]);
SetC(app_11, "hub", Fn((V _self198, int _argc199, V _a201, V _a202, V _a203, V _a204, V[] _rest200) => {
Call(hub0_174, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic175[30]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc185[17], g_169);
return (true ? V.True : V.False);
return default;
}, 2, "open", false), Fn((V _self205, int _argc206, V _a208, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc213 = _mc;
if (Truthy((app_11 is var _t212 && !Truthy(_t212) ? _t212 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc213[18]);
} catch (System.Exception _ex214) {
V e_215 = default;
e_215 = Caught(_ex214);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self216, int _argc217, V _a219, V _a220, V _a221, V _a222, V[] _rest218) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self223, int _argc224, V _a226, V _a227, V _a228, V _a229, V[] _rest225) => {
IC[] _ic231 = _ic;
V st_230 = default;
st_230 = Call(q_20, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_230) ? GetC(st_230, "childNodes", ref _ic231[31]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self232, int _argc233, V h_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc245 = _mc;
IC[] _ic243 = _ic;
V s_240 = default;
V m_241 = default;
V o_242 = default;
s_240 = GetC(h_239, "style", ref _ic243[32]);
m_241 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc245[19], (GetC(s_240, "transform", ref _ic243[33]) is var _t244 && Truthy(_t244) ? _t244 : ((V)(""))));
o_242 = InvokeC((GetC(s_240, "transformOrigin", ref _ic243[34]) is var _t246 && Truthy(_t246) ? _t246 : ((V)("50% 93%"))), "split", ref _mc245[20], ((V)(" ")));
return Arr(Call(pc_26, V.Undef, GetC(s_240, "left", ref _ic243[35])), Call(pc_26, V.Undef, GetC(s_240, "top", ref _ic243[36])), Call(pc_26, V.Undef, GetC(s_240, "width", ref _ic243[37])), Call(pc_26, V.Undef, GetC(s_240, "height", ref _ic243[38])), ((V)((Truthy(m_241) ? ToNum(GetI(m_241, 1)) : 0D))), Call(pc_26, V.Undef, GetI(o_242, 0)), Call(pc_26, V.Undef, GetI(o_242, 1)), (((V)(ToNum(GetC(s_240, "zIndex", ref _ic243[39])))) is var _t247 && Truthy(_t247) ? _t247 : ((V)(0D))), ((V)((SEqS(GetC(s_240, "visibility", ref _ic243[40]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_240, "display", ref _ic243[41]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self248, int _argc249, V el_255, V _a252, V _a253, V _a254, V[] _rest250) => {
MC[] _mc267 = _mc;
IC[] _ic264 = _ic;
V s_256 = default;
V t_257 = default;
V op_258 = default;
V no_259 = default;
V tx_260 = default;
V ty_261 = default;
V sc_262 = default;
V o_263 = default;
s_256 = GetC(el_255, "style", ref _ic264[42]);
t_257 = (GetC(s_256, "transform", ref _ic264[43]) is var _t265 && Truthy(_t265) ? _t265 : ((V)("")));
op_258 = GetC(s_256, "opacity", ref _ic264[44]);
no_259 = ((SEqS(op_258, "") || op_258.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_257)) ? V.True : V.False) is var _t266 && !Truthy(_t266) ? _t266 : no_259))) {
return ((V)(0D));
}
tx_260 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc267[21], t_257);
ty_261 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc267[22], t_257);
sc_262 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc267[23], t_257);
o_263 = InvokeC((GetC(s_256, "transformOrigin", ref _ic264[45]) is var _t268 && Truthy(_t268) ? _t268 : ((V)("50% 50%"))), "split", ref _mc267[24], ((V)(" ")));
return Arr(((V)((Truthy(tx_260) ? ToNum(GetI(tx_260, 1)) : 0D))), ((V)((Truthy(ty_261) ? ToNum(GetI(ty_261, 1)) : 0D))), ((V)((Truthy(sc_262) ? ToNum(GetI(sc_262, 1)) : 1D))), Call(pc_26, V.Undef, GetI(o_263, 0)), Call(pc_26, V.Undef, (GetI(o_263, 1) is var _t269 && Truthy(_t269) ? _t269 : ((V)("50%")))), ((V)((Truthy(no_259) ? 1D : ToNum(op_258)))));
return default;
}, 1, "layer", false), Fn((V _self270, int _argc271, V _a273, V _a274, V _a275, V _a276, V[] _rest272) => {
MC[] _mc314 = _mc;
IC[] _ic313 = _ic;
V y_277 = default;
V o_278 = default;
V ov_279 = default;
V oc_280 = default;
V tm_281 = default;
V hud_282 = default;
V i_283 = default;
V e_284 = default;
V spans_285 = default;
V kids_286 = default;
V j_287 = default;
V bs_288 = default;
V btns_289 = default;
V b_290 = default;
V ic_291 = default;
V bl_292 = default;
V pb_293 = default;
V pk_294 = default;
V pi_295 = default;
V tl_296 = default;
V t_297 = default;
V te_298 = default;
V sh_299 = default;
V how_300 = default;
V li_301 = default;
V opts_302 = default;
V ob_303 = default;
V k_304 = default;
V p_305 = default;
V rc_306 = default;
V st_307 = default;
V bt_308 = default;
V labels_309 = default;
V r_310 = default;
V te2_311 = default;
V svgT_312 = default;
y_277 = Call(Y_17, V.Undef);
o_278 = Lit(ref _sh[1], _ln[1], GetC(y_277, "W", ref _ic313[46]), GetC(y_277, "H", ref _ic313[47]));
ov_279 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_280 = (Truthy(ov_279) ? GetC(ov_279, "className", ref _ic313[48]) : ((V)("")));
SetC(o_278, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc314[27], oc_280)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc314[26], oc_280)) ? "intro" : (Truthy(InvokeC(ov_279, "querySelector", ref _mc314[25], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic313[49]);
tm_281 = Call(q_20, V.Undef, ((V)(".yg-time")));
SetC(o_278, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))), ref _ic313[50]);
SetC(o_278, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))), ref _ic313[51]);
SetC(o_278, "time", (Truthy((tm_281 is var _t315 && !Truthy(_t315) ? _t315 : (!SEqS(GetC(GetC(tm_281, "style", ref _ic313[52]), "display", ref _ic313[53]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_281) : ((V)(""))), ref _ic313[54]);
SetC(o_278, "hurry", Call(cls_24, V.Undef, tm_281, ((V)("yg-hurry"))), ref _ic313[55]);
SetC(o_278, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))), ref _ic313[56]);
SetC(o_278, "extra", Arr(), ref _ic313[57]);
hud_282 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_282)) {
{
i_283 = ((V)(0D));
while (true) {
if (!(Lt(i_283, GetLen(GetC(hud_282, "childNodes", ref _ic313[58]))))) break;
e_284 = GetK(GetC(hud_282, "childNodes", ref _ic313[59]), i_283);
if (Truthy((((!(Truthy(GetC(e_284, "classList", ref _ic313[60]))) ? V.True : V.False) is var _t317 && Truthy(_t317) ? _t317 : Call(cls_24, V.Undef, e_284, ((V)("yg-top")))) is var _t318 && Truthy(_t318) ? _t318 : Call(cls_24, V.Undef, e_284, ((V)("yg-hint")))))) {
goto _cont316;
}
if (Truthy(Call(cls_24, V.Undef, e_284, ((V)("yg-pill"))))) {
spans_285 = Arr();
kids_286 = GetC(e_284, "childNodes", ref _ic313[61]);
{
j_287 = ((V)(0D));
while (true) {
if (!(Lt(j_287, GetLen(kids_286)))) break;
if (SEqN(GetC(GetK(kids_286, j_287), "nodeType", ref _ic313[62]), 1D)) {
PushC(spans_285, ref _mc314[28], Arr(GetC(GetK(kids_286, j_287), "textContent", ref _ic313[63]), (GetC(GetC(GetK(kids_286, j_287), "style", ref _ic313[64]), "color", ref _ic313[65]) is var _t320 && Truthy(_t320) ? _t320 : ((V)("")))));
}
PostInc(ref j_287, 1D);
}
}
PushC(GetC(o_278, "extra", ref _ic313[69]), ref _mc314[29], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_284, "style", ref _ic313[66]), "cssText", ref _ic313[67]), GetC(e_284, "textContent", ref _ic313[68]), spans_285));
} else {
bs_288 = Arr();
btns_289 = InvokeC(e_284, "querySelectorAll", ref _mc314[30], ((V)("button")));
{
b_290 = ((V)(0D));
while (true) {
if (!(Lt(b_290, GetLen(btns_289)))) break;
ic_291 = InvokeC(GetK(btns_289, b_290), "querySelector", ref _mc314[31], ((V)("svg")));
bl_292 = GetIdx(GetC(GetK(btns_289, b_290), "childNodes", ref _ic313[70]), (ToNum(GetLen(GetC(GetK(btns_289, b_290), "childNodes", ref _ic313[71]))) - 1D));
PushC(bs_288, ref _mc314[32], Lit(ref _sh[3], _ln[3], (Truthy(bl_292) ? GetC(bl_292, "textContent", ref _ic313[72]) : ((V)(""))), GetC(GetC(GetK(btns_289, b_290), "style", ref _ic313[73]), "color", ref _ic313[74]), GetC(GetC(GetK(btns_289, b_290), "style", ref _ic313[75]), "cssText", ref _ic313[76]), (Truthy(ic_291) ? GetC(ic_291, "outerHTML", ref _ic313[77]) : ((V)("")))));
PostInc(ref b_290, 1D);
}
}
PushC(GetC(o_278, "extra", ref _ic313[80]), ref _mc314[33], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_284, "style", ref _ic313[78]), "cssText", ref _ic313[79]), bs_288));
}
_cont316: ;
PostInc(ref i_283, 1D);
}
}
}
SetC(o_278, "pad", Arr(), ref _ic313[81]);
pb_293 = Call(padBtns_23, V.Undef);
{
pk_294 = ((V)(0D));
while (true) {
if (!(Lt(pk_294, GetLen(pb_293)))) break;
pi_295 = InvokeC(GetK(pb_293, pk_294), "querySelector", ref _mc314[34], ((V)("svg")));
PushC(GetC(o_278, "pad", ref _ic313[85]), ref _mc314[36], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX7, "(^|;)\\s*right\\s*:", ""), "test", ref _mc314[35], GetC(GetC(GetK(pb_293, pk_294), "style", ref _ic313[82]), "cssText", ref _ic313[83]))) ? 1D : 0D))), (Truthy(pi_295) ? GetC(pi_295, "outerHTML", ref _ic313[84]) : ((V)("")))));
PostInc(ref pk_294, 1D);
}
}
SetC(o_278, "toasts", Arr(), ref _ic313[86]);
tl_296 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_296)) {
{
t_297 = ((V)(0D));
while (true) {
if (!(Lt(t_297, GetLen(GetC(tl_296, "childNodes", ref _ic313[87]))))) break;
te_298 = GetK(GetC(tl_296, "childNodes", ref _ic313[88]), t_297);
if (!(Truthy(GetC(te_298, "__tid", ref _ic313[89])))) {
SetC(te_298, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic313[90]);
}
PushC(GetC(o_278, "toasts", ref _ic313[99]), ref _mc314[37], Lit(ref _sh[6], _ln[6], GetC(te_298, "__tid", ref _ic313[91]), GetC(te_298, "textContent", ref _ic313[92]), Call(pc_26, V.Undef, GetC(GetC(te_298, "style", ref _ic313[93]), "left", ref _ic313[94])), Call(pc_26, V.Undef, GetC(GetC(te_298, "style", ref _ic313[95]), "top", ref _ic313[96])), (GetC(GetC(te_298, "style", ref _ic313[97]), "color", ref _ic313[98]) is var _t324 && Truthy(_t324) ? _t324 : ((V)("#ffffff"))), Call(cls_24, V.Undef, te_298, ((V)("yg-big")))));
PostInc(ref t_297, 1D);
}
}
}
if (SEqS(GetC(o_278, "phase", ref _ic313[100]), "intro")) {
sh_299 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_300 = Arr();
li_301 = (Truthy(sh_299) ? InvokeC(sh_299, "querySelectorAll", ref _mc314[38], ((V)(".yg-how li"))) : Arr());
opts_302 = Arr();
ob_303 = (Truthy(sh_299) ? InvokeC(sh_299, "querySelectorAll", ref _mc314[39], ((V)(".yg-opt"))) : Arr());
{
k_304 = ((V)(0D));
while (true) {
if (!(Lt(k_304, GetLen(li_301)))) break;
PushC(how_300, ref _mc314[40], GetC(GetK(li_301, k_304), "textContent", ref _ic313[101]));
PostInc(ref k_304, 1D);
}
}
{
p_305 = ((V)(0D));
while (true) {
if (!(Lt(p_305, GetLen(ob_303)))) break;
PushC(opts_302, ref _mc314[41], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_303, p_305), "textContent", ref _ic313[102]), Call(cls_24, V.Undef, GetK(ob_303, p_305), ((V)("on")))));
PostInc(ref p_305, 1D);
}
}
SetC(o_278, "intro", Lit(ref _sh[8], _ln[8], how_300, opts_302, Call(txt_22, V.Undef, (Truthy(sh_299) ? InvokeC(sh_299, "querySelector", ref _mc314[42], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_279, "style", ref _ic313[104]), "getPropertyValue", ref _ic313[105])) ? InvokeC(GetC(ov_279, "style", ref _ic313[103]), "getPropertyValue", ref _mc314[43], ((V)("--gc"))) : ((V)("")))), ref _ic313[106]);
} else {
if (SEqS(GetC(o_278, "phase", ref _ic313[107]), "result")) {
rc_306 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_307 = (Truthy(rc_306) ? (Truthy(InvokeC(rc_306, "querySelector", ref _mc314[45], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_306, "querySelectorAll", ref _mc314[44], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_308 = (Truthy(rc_306) ? InvokeC(rc_306, "querySelectorAll", ref _mc314[46], ((V)(".yg-btn"))) : Arr());
labels_309 = Arr();
{
r_310 = ((V)(0D));
while (true) {
if (!(Lt(r_310, GetLen(bt_308)))) break;
PushC(labels_309, ref _mc314[47], GetC(GetK(bt_308, r_310), "textContent", ref _ic313[108]));
PostInc(ref r_310, 1D);
}
}
te2_311 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_312 = (te2_311 is var _t328 && !Truthy(_t328) ? _t328 : InvokeC(te2_311, "querySelector", ref _mc314[48], ((V)("svg"))));
SetC(o_278, "result", Lit(ref _sh[9], _ln[9], (Truthy(svgT_312) ? InvokeC(svgT_312, "getAttribute", ref _mc314[49], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_311)), st_307, Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins")))), labels_309), ref _ic313[109]);
}
}
return InvokeC(GV("JSON", ref _ic313[110]), "stringify", ref _mc314[50], o_278);
return default;
}, 0, "ui", false), Fn((V _self329, int _argc330, V what_336, V i_337, V _a334, V _a335, V[] _rest331) => {
MC[] _mc343 = _mc;
V sh_338 = default;
V s2_339 = default;
V r2_340 = default;
V hud_341 = default;
V all_342 = default;
if (SEqS(what_336, "play")) {
sh_338 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_338) ? InvokeC(sh_338, "querySelector", ref _mc343[51], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_336, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_336, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_336, "opt")) {
s2_339 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_339) ? InvokeC(s2_339, "querySelectorAll", ref _mc343[52], ((V)(".yg-opt"))) : Arr()), i_337) is var _t344 && Truthy(_t344) ? _t344 : V.Null);
}
if (SEqS(what_336, "res")) {
r2_340 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_340) ? InvokeC(r2_340, "querySelectorAll", ref _mc343[53], ((V)(".yg-btn"))) : Arr()), i_337) is var _t345 && Truthy(_t345) ? _t345 : V.Null);
}
if (SEqS(what_336, "btn")) {
hud_341 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_342 = (Truthy(hud_341) ? InvokeC(hud_341, "querySelectorAll", ref _mc343[54], ((V)("button"))) : Arr());
return (GetK(all_342, i_337) is var _t346 && Truthy(_t346) ? _t346 : V.Null);
}
if (SEqS(what_336, "pad")) {
return (GetK(Call(padBtns_23, V.Undef), i_337) is var _t347 && Truthy(_t347) ? _t347 : V.Null);
}
if (SEqS(what_336, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self348, int _argc349, V el_355, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc356 = _mc;
if (Truthy(el_355)) {
InvokeC(el_355, "dispatchEvent", ref _mc356[55], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self357, int _argc358, V el_364, V _a361, V _a362, V _a363, V[] _rest359) => {
MC[] _mc365 = _mc;
if (Truthy(el_364)) {
InvokeC(el_364, "dispatchEvent", ref _mc365[56], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self366, int _argc367, V type_373, V x_374, V y_375, V _a372, V[] _rest368) => {
MC[] _mc378 = _mc;
IC[] _ic377 = _ic;
V inp_376 = default;
inp_376 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_376))) {
return default;
}
SetC(inp_376, "__rect", Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), GetC(Call(Y_17, V.Undef), "W", ref _ic377[111]), GetC(Call(Y_17, V.Undef), "H", ref _ic377[112])), ref _ic377[113]);
InvokeC(inp_376, "dispatchEvent", ref _mc378[57], Call(ev_21, V.Undef, type_373, x_374, y_375));
return default;
}, 3, "pointer", false), Fn((V _self379, int _argc380, V _a382, V _a383, V _a384, V _a385, V[] _rest381) => {
V s_386 = default;
s_386 = sfx_13;
sfx_13 = Arr();
return s_386;
return default;
}, 0, "sfx", false), Fn((V _self387, int _argc388, V _a390, V _a391, V _a392, V _a393, V[] _rest389) => {
MC[] _mc395 = _mc;
IC[] _ic394 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic394[114]), "getItem", ref _mc395[58], ((V)("yardgames.v1")));
} catch (System.Exception _ex396) {
V e_397 = default;
e_397 = Caught(_ex396);
return V.Null;
}
return default;
}, 0, "saved", false)), ref _ic147[115]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic147[116]) is var _t398 && Truthy(_t398) ? _t398 : NewObj(0).V), ref _ic147[117]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
