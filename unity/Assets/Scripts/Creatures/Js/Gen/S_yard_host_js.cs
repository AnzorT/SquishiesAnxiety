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
_ic = NewIC(119);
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
SetC(G_8, "__yard", Lit(ref _sh[11], _ln[11], Fn((V _self159, int _argc160, V id_166, V key_167, V lite_168, V _a165, V[] _rest161) => {
MC[] _mc186 = _mc;
IC[] _ic176 = _ic;
V y_169 = default;
V g_170 = default;
V SQ_171 = default;
V c_172 = default;
V picks_173 = default;
V i_174 = default;
V hub0_175 = default;
Call(hook_25, V.Undef);
y_169 = Call(Y_17, V.Undef);
if ((!(Truthy(y_169)) || !(Truthy(GetC(y_169, "mount", ref _ic176[16]))))) {
return (false ? V.True : V.False);
}
SetC(y_169, "camLite", (!SEq(lite_168, (false ? V.True : V.False)) ? V.True : V.False), ref _ic176[17]);
g_170 = GetI(InvokeC(GetC(y_169, "GAMES", ref _ic176[19]), "filter", ref _mc186[10], Fn((V _self177, int _argc178, V x_184, V _a181, V _a182, V _a183, V[] _rest179) => {
IC[] _ic185 = _ic;
return (SEq(GetC(x_184, "id", ref _ic185[18]), id_166) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_170))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic176[20]), "createElement", ref _mc186[11], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic176[21]);
InvokeC(GetC(GV("document", ref _ic176[22]), "body", ref _ic176[23]), "appendChild", ref _mc186[12], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_169, "mount", ref _mc186[13], root_10);
SQ_171 = GetC(G_8, "SquishSquad", ref _ic176[24]);
c_172 = (Truthy((SQ_171 is var _t197 && !Truthy(_t197) ? _t197 : GetC(SQ_171, "ROSTER", ref _ic176[27]))) ? GetI(InvokeC(GetC(SQ_171, "ROSTER", ref _ic176[26]), "filter", ref _mc186[14], Fn((V _self187, int _argc188, V x_194, V _a191, V _a192, V _a193, V[] _rest189) => {
IC[] _ic195 = _ic;
return (x_194 is var _t196 && !Truthy(_t196) ? _t196 : (SEq(GetC(x_194, "key", ref _ic195[25]), key_167) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_172)) {
picks_173 = InvokeC(root_10, "querySelectorAll", ref _mc186[15], ((V)(".yg-pick")));
{
i_174 = ((V)(0D));
while (true) {
if (!(Lt(i_174, GetLen(picks_173)))) break;
if (SEq(GetC(GetK(picks_173, i_174), "title", ref _ic176[28]), GetC(c_172, "name", ref _ic176[29]))) {
InvokeC(GetK(picks_173, i_174), "dispatchEvent", ref _mc186[16], Call(ev_21, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_174, 1D);
}
}
}
hub0_175 = GetC(app_11, "hub", ref _ic176[30]);
SetC(app_11, "hub", Fn((V _self199, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
Call(hub0_175, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic176[31]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc186[17], g_170);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self206, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
MC[] _mc214 = _mc;
if (Truthy((app_11 is var _t213 && !Truthy(_t213) ? _t213 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc214[18]);
} catch (System.Exception _ex215) {
V e_216 = default;
e_216 = Caught(_ex215);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self217, int _argc218, V _a220, V _a221, V _a222, V _a223, V[] _rest219) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self224, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
IC[] _ic232 = _ic;
V st_231 = default;
st_231 = Call(q_20, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_231) ? GetC(st_231, "childNodes", ref _ic232[32]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self233, int _argc234, V h_240, V _a237, V _a238, V _a239, V[] _rest235) => {
MC[] _mc246 = _mc;
IC[] _ic244 = _ic;
V s_241 = default;
V m_242 = default;
V o_243 = default;
s_241 = GetC(h_240, "style", ref _ic244[33]);
m_242 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc246[19], (GetC(s_241, "transform", ref _ic244[34]) is var _t245 && Truthy(_t245) ? _t245 : ((V)(""))));
o_243 = InvokeC((GetC(s_241, "transformOrigin", ref _ic244[35]) is var _t247 && Truthy(_t247) ? _t247 : ((V)("50% 93%"))), "split", ref _mc246[20], ((V)(" ")));
return Arr(Call(pc_26, V.Undef, GetC(s_241, "left", ref _ic244[36])), Call(pc_26, V.Undef, GetC(s_241, "top", ref _ic244[37])), Call(pc_26, V.Undef, GetC(s_241, "width", ref _ic244[38])), Call(pc_26, V.Undef, GetC(s_241, "height", ref _ic244[39])), ((V)((Truthy(m_242) ? ToNum(GetI(m_242, 1)) : 0D))), Call(pc_26, V.Undef, GetI(o_243, 0)), Call(pc_26, V.Undef, GetI(o_243, 1)), (((V)(ToNum(GetC(s_241, "zIndex", ref _ic244[40])))) is var _t248 && Truthy(_t248) ? _t248 : ((V)(0D))), ((V)((SEqS(GetC(s_241, "visibility", ref _ic244[41]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_241, "display", ref _ic244[42]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self249, int _argc250, V el_256, V _a253, V _a254, V _a255, V[] _rest251) => {
MC[] _mc268 = _mc;
IC[] _ic265 = _ic;
V s_257 = default;
V t_258 = default;
V op_259 = default;
V no_260 = default;
V tx_261 = default;
V ty_262 = default;
V sc_263 = default;
V o_264 = default;
s_257 = GetC(el_256, "style", ref _ic265[43]);
t_258 = (GetC(s_257, "transform", ref _ic265[44]) is var _t266 && Truthy(_t266) ? _t266 : ((V)("")));
op_259 = GetC(s_257, "opacity", ref _ic265[45]);
no_260 = ((SEqS(op_259, "") || op_259.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_258)) ? V.True : V.False) is var _t267 && !Truthy(_t267) ? _t267 : no_260))) {
return ((V)(0D));
}
tx_261 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc268[21], t_258);
ty_262 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc268[22], t_258);
sc_263 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc268[23], t_258);
o_264 = InvokeC((GetC(s_257, "transformOrigin", ref _ic265[46]) is var _t269 && Truthy(_t269) ? _t269 : ((V)("50% 50%"))), "split", ref _mc268[24], ((V)(" ")));
return Arr(((V)((Truthy(tx_261) ? ToNum(GetI(tx_261, 1)) : 0D))), ((V)((Truthy(ty_262) ? ToNum(GetI(ty_262, 1)) : 0D))), ((V)((Truthy(sc_263) ? ToNum(GetI(sc_263, 1)) : 1D))), Call(pc_26, V.Undef, GetI(o_264, 0)), Call(pc_26, V.Undef, (GetI(o_264, 1) is var _t270 && Truthy(_t270) ? _t270 : ((V)("50%")))), ((V)((Truthy(no_260) ? 1D : ToNum(op_259)))));
return default;
}, 1, "layer", false), Fn((V _self271, int _argc272, V _a274, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc315 = _mc;
IC[] _ic314 = _ic;
V y_278 = default;
V o_279 = default;
V ov_280 = default;
V oc_281 = default;
V tm_282 = default;
V hud_283 = default;
V i_284 = default;
V e_285 = default;
V spans_286 = default;
V kids_287 = default;
V j_288 = default;
V bs_289 = default;
V btns_290 = default;
V b_291 = default;
V ic_292 = default;
V bl_293 = default;
V pb_294 = default;
V pk_295 = default;
V pi_296 = default;
V tl_297 = default;
V t_298 = default;
V te_299 = default;
V sh_300 = default;
V how_301 = default;
V li_302 = default;
V opts_303 = default;
V ob_304 = default;
V k_305 = default;
V p_306 = default;
V rc_307 = default;
V st_308 = default;
V bt_309 = default;
V labels_310 = default;
V r_311 = default;
V te2_312 = default;
V svgT_313 = default;
y_278 = Call(Y_17, V.Undef);
o_279 = Lit(ref _sh[1], _ln[1], GetC(y_278, "W", ref _ic314[47]), GetC(y_278, "H", ref _ic314[48]));
ov_280 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_281 = (Truthy(ov_280) ? GetC(ov_280, "className", ref _ic314[49]) : ((V)("")));
SetC(o_279, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc315[27], oc_281)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc315[26], oc_281)) ? "intro" : (Truthy(InvokeC(ov_280, "querySelector", ref _mc315[25], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic314[50]);
tm_282 = Call(q_20, V.Undef, ((V)(".yg-time")));
SetC(o_279, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))), ref _ic314[51]);
SetC(o_279, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))), ref _ic314[52]);
SetC(o_279, "time", (Truthy((tm_282 is var _t316 && !Truthy(_t316) ? _t316 : (!SEqS(GetC(GetC(tm_282, "style", ref _ic314[53]), "display", ref _ic314[54]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_282) : ((V)(""))), ref _ic314[55]);
SetC(o_279, "hurry", Call(cls_24, V.Undef, tm_282, ((V)("yg-hurry"))), ref _ic314[56]);
SetC(o_279, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))), ref _ic314[57]);
SetC(o_279, "extra", Arr(), ref _ic314[58]);
hud_283 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_283)) {
{
i_284 = ((V)(0D));
while (true) {
if (!(Lt(i_284, GetLen(GetC(hud_283, "childNodes", ref _ic314[59]))))) break;
e_285 = GetK(GetC(hud_283, "childNodes", ref _ic314[60]), i_284);
if (Truthy((((!(Truthy(GetC(e_285, "classList", ref _ic314[61]))) ? V.True : V.False) is var _t318 && Truthy(_t318) ? _t318 : Call(cls_24, V.Undef, e_285, ((V)("yg-top")))) is var _t319 && Truthy(_t319) ? _t319 : Call(cls_24, V.Undef, e_285, ((V)("yg-hint")))))) {
goto _cont317;
}
if (Truthy(Call(cls_24, V.Undef, e_285, ((V)("yg-pill"))))) {
spans_286 = Arr();
kids_287 = GetC(e_285, "childNodes", ref _ic314[62]);
{
j_288 = ((V)(0D));
while (true) {
if (!(Lt(j_288, GetLen(kids_287)))) break;
if (SEqN(GetC(GetK(kids_287, j_288), "nodeType", ref _ic314[63]), 1D)) {
PushC(spans_286, ref _mc315[28], Arr(GetC(GetK(kids_287, j_288), "textContent", ref _ic314[64]), (GetC(GetC(GetK(kids_287, j_288), "style", ref _ic314[65]), "color", ref _ic314[66]) is var _t321 && Truthy(_t321) ? _t321 : ((V)("")))));
}
PostInc(ref j_288, 1D);
}
}
PushC(GetC(o_279, "extra", ref _ic314[70]), ref _mc315[29], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_285, "style", ref _ic314[67]), "cssText", ref _ic314[68]), GetC(e_285, "textContent", ref _ic314[69]), spans_286));
} else {
bs_289 = Arr();
btns_290 = InvokeC(e_285, "querySelectorAll", ref _mc315[30], ((V)("button")));
{
b_291 = ((V)(0D));
while (true) {
if (!(Lt(b_291, GetLen(btns_290)))) break;
ic_292 = InvokeC(GetK(btns_290, b_291), "querySelector", ref _mc315[31], ((V)("svg")));
bl_293 = GetIdx(GetC(GetK(btns_290, b_291), "childNodes", ref _ic314[71]), (ToNum(GetLen(GetC(GetK(btns_290, b_291), "childNodes", ref _ic314[72]))) - 1D));
PushC(bs_289, ref _mc315[32], Lit(ref _sh[3], _ln[3], (Truthy(bl_293) ? GetC(bl_293, "textContent", ref _ic314[73]) : ((V)(""))), GetC(GetC(GetK(btns_290, b_291), "style", ref _ic314[74]), "color", ref _ic314[75]), GetC(GetC(GetK(btns_290, b_291), "style", ref _ic314[76]), "cssText", ref _ic314[77]), (Truthy(ic_292) ? GetC(ic_292, "outerHTML", ref _ic314[78]) : ((V)("")))));
PostInc(ref b_291, 1D);
}
}
PushC(GetC(o_279, "extra", ref _ic314[81]), ref _mc315[33], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_285, "style", ref _ic314[79]), "cssText", ref _ic314[80]), bs_289));
}
_cont317: ;
PostInc(ref i_284, 1D);
}
}
}
SetC(o_279, "pad", Arr(), ref _ic314[82]);
pb_294 = Call(padBtns_23, V.Undef);
{
pk_295 = ((V)(0D));
while (true) {
if (!(Lt(pk_295, GetLen(pb_294)))) break;
pi_296 = InvokeC(GetK(pb_294, pk_295), "querySelector", ref _mc315[34], ((V)("svg")));
PushC(GetC(o_279, "pad", ref _ic314[86]), ref _mc315[36], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX7, "(^|;)\\s*right\\s*:", ""), "test", ref _mc315[35], GetC(GetC(GetK(pb_294, pk_295), "style", ref _ic314[83]), "cssText", ref _ic314[84]))) ? 1D : 0D))), (Truthy(pi_296) ? GetC(pi_296, "outerHTML", ref _ic314[85]) : ((V)("")))));
PostInc(ref pk_295, 1D);
}
}
SetC(o_279, "toasts", Arr(), ref _ic314[87]);
tl_297 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_297)) {
{
t_298 = ((V)(0D));
while (true) {
if (!(Lt(t_298, GetLen(GetC(tl_297, "childNodes", ref _ic314[88]))))) break;
te_299 = GetK(GetC(tl_297, "childNodes", ref _ic314[89]), t_298);
if (!(Truthy(GetC(te_299, "__tid", ref _ic314[90])))) {
SetC(te_299, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic314[91]);
}
PushC(GetC(o_279, "toasts", ref _ic314[100]), ref _mc315[37], Lit(ref _sh[6], _ln[6], GetC(te_299, "__tid", ref _ic314[92]), GetC(te_299, "textContent", ref _ic314[93]), Call(pc_26, V.Undef, GetC(GetC(te_299, "style", ref _ic314[94]), "left", ref _ic314[95])), Call(pc_26, V.Undef, GetC(GetC(te_299, "style", ref _ic314[96]), "top", ref _ic314[97])), (GetC(GetC(te_299, "style", ref _ic314[98]), "color", ref _ic314[99]) is var _t325 && Truthy(_t325) ? _t325 : ((V)("#ffffff"))), Call(cls_24, V.Undef, te_299, ((V)("yg-big")))));
PostInc(ref t_298, 1D);
}
}
}
if (SEqS(GetC(o_279, "phase", ref _ic314[101]), "intro")) {
sh_300 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_301 = Arr();
li_302 = (Truthy(sh_300) ? InvokeC(sh_300, "querySelectorAll", ref _mc315[38], ((V)(".yg-how li"))) : Arr());
opts_303 = Arr();
ob_304 = (Truthy(sh_300) ? InvokeC(sh_300, "querySelectorAll", ref _mc315[39], ((V)(".yg-opt"))) : Arr());
{
k_305 = ((V)(0D));
while (true) {
if (!(Lt(k_305, GetLen(li_302)))) break;
PushC(how_301, ref _mc315[40], GetC(GetK(li_302, k_305), "textContent", ref _ic314[102]));
PostInc(ref k_305, 1D);
}
}
{
p_306 = ((V)(0D));
while (true) {
if (!(Lt(p_306, GetLen(ob_304)))) break;
PushC(opts_303, ref _mc315[41], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_304, p_306), "textContent", ref _ic314[103]), Call(cls_24, V.Undef, GetK(ob_304, p_306), ((V)("on")))));
PostInc(ref p_306, 1D);
}
}
SetC(o_279, "intro", Lit(ref _sh[8], _ln[8], how_301, opts_303, Call(txt_22, V.Undef, (Truthy(sh_300) ? InvokeC(sh_300, "querySelector", ref _mc315[42], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_280, "style", ref _ic314[105]), "getPropertyValue", ref _ic314[106])) ? InvokeC(GetC(ov_280, "style", ref _ic314[104]), "getPropertyValue", ref _mc315[43], ((V)("--gc"))) : ((V)("")))), ref _ic314[107]);
} else {
if (SEqS(GetC(o_279, "phase", ref _ic314[108]), "result")) {
rc_307 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_308 = (Truthy(rc_307) ? (Truthy(InvokeC(rc_307, "querySelector", ref _mc315[45], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_307, "querySelectorAll", ref _mc315[44], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_309 = (Truthy(rc_307) ? InvokeC(rc_307, "querySelectorAll", ref _mc315[46], ((V)(".yg-btn"))) : Arr());
labels_310 = Arr();
{
r_311 = ((V)(0D));
while (true) {
if (!(Lt(r_311, GetLen(bt_309)))) break;
PushC(labels_310, ref _mc315[47], GetC(GetK(bt_309, r_311), "textContent", ref _ic314[109]));
PostInc(ref r_311, 1D);
}
}
te2_312 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_313 = (te2_312 is var _t329 && !Truthy(_t329) ? _t329 : InvokeC(te2_312, "querySelector", ref _mc315[48], ((V)("svg"))));
SetC(o_279, "result", Lit(ref _sh[9], _ln[9], (Truthy(svgT_313) ? InvokeC(svgT_313, "getAttribute", ref _mc315[49], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_312)), st_308, Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub")))), Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins")))), labels_310), ref _ic314[110]);
}
}
return InvokeC(GV("JSON", ref _ic314[111]), "stringify", ref _mc315[50], o_279);
return default;
}, 0, "ui", false), Fn((V _self330, int _argc331, V what_337, V i_338, V _a335, V _a336, V[] _rest332) => {
MC[] _mc344 = _mc;
V sh_339 = default;
V s2_340 = default;
V r2_341 = default;
V hud_342 = default;
V all_343 = default;
if (SEqS(what_337, "play")) {
sh_339 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_339) ? InvokeC(sh_339, "querySelector", ref _mc344[51], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_337, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_337, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_337, "opt")) {
s2_340 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_340) ? InvokeC(s2_340, "querySelectorAll", ref _mc344[52], ((V)(".yg-opt"))) : Arr()), i_338) is var _t345 && Truthy(_t345) ? _t345 : V.Null);
}
if (SEqS(what_337, "res")) {
r2_341 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_341) ? InvokeC(r2_341, "querySelectorAll", ref _mc344[53], ((V)(".yg-btn"))) : Arr()), i_338) is var _t346 && Truthy(_t346) ? _t346 : V.Null);
}
if (SEqS(what_337, "btn")) {
hud_342 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_343 = (Truthy(hud_342) ? InvokeC(hud_342, "querySelectorAll", ref _mc344[54], ((V)("button"))) : Arr());
return (GetK(all_343, i_338) is var _t347 && Truthy(_t347) ? _t347 : V.Null);
}
if (SEqS(what_337, "pad")) {
return (GetK(Call(padBtns_23, V.Undef), i_338) is var _t348 && Truthy(_t348) ? _t348 : V.Null);
}
if (SEqS(what_337, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self349, int _argc350, V el_356, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc357 = _mc;
if (Truthy(el_356)) {
InvokeC(el_356, "dispatchEvent", ref _mc357[55], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self358, int _argc359, V el_365, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc366 = _mc;
if (Truthy(el_365)) {
InvokeC(el_365, "dispatchEvent", ref _mc366[56], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self367, int _argc368, V type_374, V x_375, V y_376, V _a373, V[] _rest369) => {
MC[] _mc379 = _mc;
IC[] _ic378 = _ic;
V inp_377 = default;
inp_377 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_377))) {
return default;
}
SetC(inp_377, "__rect", Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), GetC(Call(Y_17, V.Undef), "W", ref _ic378[112]), GetC(Call(Y_17, V.Undef), "H", ref _ic378[113])), ref _ic378[114]);
InvokeC(inp_377, "dispatchEvent", ref _mc379[57], Call(ev_21, V.Undef, type_374, x_375, y_376));
return default;
}, 3, "pointer", false), Fn((V _self380, int _argc381, V _a383, V _a384, V _a385, V _a386, V[] _rest382) => {
V s_387 = default;
s_387 = sfx_13;
sfx_13 = Arr();
return s_387;
return default;
}, 0, "sfx", false), Fn((V _self388, int _argc389, V _a391, V _a392, V _a393, V _a394, V[] _rest390) => {
MC[] _mc396 = _mc;
IC[] _ic395 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic395[115]), "getItem", ref _mc396[58], ((V)("yardgames.v1")));
} catch (System.Exception _ex397) {
V e_398 = default;
e_398 = Caught(_ex397);
return V.Null;
}
return default;
}, 0, "saved", false)), ref _ic147[116]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic147[117]) is var _t399 && Truthy(_t399) ? _t399 : NewObj(0).V), ref _ic147[118]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
