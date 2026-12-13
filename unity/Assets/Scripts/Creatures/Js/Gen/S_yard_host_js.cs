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
_ic = NewIC(140);
_mc = NewMC(64);
_sh = new Shape[13];
_ln = new string[][] {
new string[] { "type", "clientX", "clientY", "pointerId", "button", "preventDefault", "stopPropagation" },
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
MC[] _mc152 = _mc;
IC[] _ic151 = _ic;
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
V under_23 = default;
V q_24 = default;
V ev_25 = default;
V txt_26 = default;
V padBtns_27 = default;
V cls_28 = default;
V hook_29 = default;
V pc_30 = default;
Y_21 = Fn((V _self31, int _argc32, V _a34, V _a35, V _a36, V _a37, V[] _rest33) => {
IC[] _ic38 = _ic;
return GetC(G_8, "YardGames", ref _ic38[0]);
return default;
}, 0, "Y", false);
under_23 = Fn((V _self39, int _argc40, V e_46, V _a43, V _a44, V _a45, V[] _rest41) => {
IC[] _ic49 = _ic;
V p_47 = default;
{
p_47 = e_46;
while (true) {
if (!(Truthy(p_47))) break;
if (SEq(p_47, root_10)) {
return (true ? V.True : V.False);
}
p_47 = GetC(p_47, "parentNode", ref _ic49[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_24 = Fn((V _self50, int _argc51, V sel_57, V _a54, V _a55, V _a56, V[] _rest52) => {
MC[] _mc60 = _mc;
IC[] _ic62 = _ic;
V one_58 = default;
V e_59 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
one_58 = InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _mc60[0], sel_57);
e_59 = (Truthy(one_58) ? GetK(qc_22, sel_57) : V.Null);
if (Truthy(((e_59 is var _t61 && !Truthy(_t61) ? _t61 : Call(under_23, V.Undef, e_59)) is var _t63 && !Truthy(_t63) ? _t63 : InvokeC(GetC(e_59, "classList", ref _ic62[2]), "contains", ref _mc60[2], InvokeC(sel_57, "slice", ref _mc60[1], ((V)(1D))))))) {
return e_59;
}
e_59 = InvokeC(root_10, "querySelector", ref _mc60[3], sel_57);
if (Truthy(one_58)) {
SetK(qc_22, sel_57, e_59);
}
return e_59;
return default;
}, 1, "q", false);
ev_25 = Fn((V _self64, int _argc65, V type_71, V x_72, V y_73, V _a70, V[] _rest66) => {
return Lit(ref _sh[0], _ln[0], type_71, (x_72 is var _t74 && Truthy(_t74) ? _t74 : ((V)(0D))), (y_73 is var _t75 && Truthy(_t75) ? _t75 : ((V)(0D))), ((V)(1D)), ((V)(0D)), f0_20, f0_20);
return default;
}, 3, "ev", false);
txt_26 = Fn((V _self76, int _argc77, V el_83, V _a80, V _a81, V _a82, V[] _rest78) => {
IC[] _ic84 = _ic;
return (Truthy(el_83) ? GetC(el_83, "textContent", ref _ic84[3]) : ((V)("")));
return default;
}, 1, "txt", false);
padBtns_27 = Fn((V _self85, int _argc86, V _a88, V _a89, V _a90, V _a91, V[] _rest87) => {
MC[] _mc100 = _mc;
IC[] _ic97 = _ic;
V st_92 = default;
V k_93 = default;
V o_94 = default;
V i_95 = default;
V j_96 = default;
st_92 = Call(q_24, V.Undef, ((V)(".yg-stage")));
k_93 = (Truthy(st_92) ? GetC(st_92, "childNodes", ref _ic97[4]) : Arr());
o_94 = Arr();
{
i_95 = ((V)(0D));
while (true) {
if (!(Lt(i_95, GetLen(k_93)))) break;
if (Truthy(Call(cls_28, V.Undef, GetK(k_93, i_95), ((V)("ygs-pad"))))) {
if (SEqS(GetC(GetC(GetK(k_93, i_95), "style", ref _ic97[5]), "display", ref _ic97[6]), "none")) {
return o_94;
}
{
j_96 = ((V)(0D));
while (true) {
if (!(Lt(j_96, GetLen(GetC(GetK(k_93, i_95), "childNodes", ref _ic97[7]))))) break;
if (Truthy(Call(cls_28, V.Undef, GetK(GetC(GetK(k_93, i_95), "childNodes", ref _ic97[8]), j_96), ((V)("ygs-btn"))))) {
PushC(o_94, ref _mc100[4], GetK(GetC(GetK(k_93, i_95), "childNodes", ref _ic97[9]), j_96));
}
PostInc(ref j_96, 1D);
}
}
return o_94;
}
PostInc(ref i_95, 1D);
}
}
return o_94;
return default;
}, 0, "padBtns", false);
cls_28 = Fn((V _self101, int _argc102, V el_108, V c_109, V _a106, V _a107, V[] _rest103) => {
MC[] _mc112 = _mc;
IC[] _ic110 = _ic;
return (!(!(Truthy(((el_108 is var _t111 && !Truthy(_t111) ? _t111 : GetC(el_108, "classList", ref _ic110[10])) is var _t113 && !Truthy(_t113) ? _t113 : InvokeC(GetC(el_108, "classList", ref _ic110[11]), "contains", ref _mc112[5], c_109))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_29 = Fn((V _self114, int _argc115, V _a117, V _a118, V _a119, V _a120, V[] _rest116) => {
MC[] _mc141 = _mc;
IC[] _ic140 = _ic;
V y_121 = default;
y_121 = Call(Y_21, V.Undef);
if (Truthy(((!(Truthy(y_121)) ? V.True : V.False) is var _t122 && Truthy(_t122) ? _t122 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_121, "SFX", ref _ic140[13])), "forEach", ref _mc141[7], Fn((V _self123, int _argc124, V k_130, V _a127, V _a128, V _a129, V[] _rest125) => {
IC[] _ic139 = _ic;
SetK(GetC(y_121, "SFX", ref _ic139[12]), k_130, Fn((V _self131, int _argc132, V _a134, V _a135, V _a136, V _a137, V[] _rest133) => {
MC[] _mc138 = _mc;
PushC(sfx_13, ref _mc138[6], k_130);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_30 = Fn((V _self142, int _argc143, V v_149, V _a146, V _a147, V _a148, V[] _rest144) => {
V n_150 = default;
n_150 = ((V)(ParseFloat(v_149)));
return (double.IsNaN(ToNum(n_150)) ? ((V)(0D)) : n_150);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic151[14]) is var _t153 && !Truthy(_t153) ? _t153 : InvokeC(G_8, "__readFile", ref _mc152[8], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic151[15]), "setItem", ref _mc152[9], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex154) {
V e_155 = default;
e_155 = Caught(_ex154);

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
f0_20 = Fn((V _self156, int _argc157, V _a159, V _a160, V _a161, V _a162, V[] _rest158) => {

return default;
}, 0, "", false);
qc_22 = NewObj(0).V;
SetC(G_8, "__yard", Lit(ref _sh[12], _ln[12], Fn((V _self163, int _argc164, V id_170, V key_171, V lite_172, V _a169, V[] _rest165) => {
MC[] _mc194 = _mc;
IC[] _ic184 = _ic;
V y_173 = default;
V g_174 = default;
V lk_175 = default;
V own_176 = default;
V ln_177 = default;
V j_178 = default;
V SQ_179 = default;
V c_180 = default;
V picks_181 = default;
V i_182 = default;
V hub0_183 = default;
Call(hook_29, V.Undef);
y_173 = Call(Y_21, V.Undef);
if ((!(Truthy(y_173)) || !(Truthy(GetC(y_173, "mount", ref _ic184[16]))))) {
return (false ? V.True : V.False);
}
SetC(y_173, "camLite", (!SEq(lite_172, (false ? V.True : V.False)) ? V.True : V.False), ref _ic184[17]);
g_174 = GetI(InvokeC(GetC(y_173, "GAMES", ref _ic184[19]), "filter", ref _mc194[10], Fn((V _self185, int _argc186, V x_192, V _a189, V _a190, V _a191, V[] _rest187) => {
IC[] _ic193 = _ic;
return (SEq(GetC(x_192, "id", ref _ic193[18]), id_170) ? V.True : V.False);
return default;
}, 1, "", false)), 0);
if (!(Truthy(g_174))) {
return (false ? V.True : V.False);
}
cur_17 = g_174;
lk_175 = GetK(LOCKS_16, id_170);
if (Truthy((GetC(g_174, "options", ref _ic184[20]) is var _t195 && !Truthy(_t195) ? _t195 : lk_175))) {
own_176 = InvokeC(Object_keys(lk_175), "filter", ref _mc194[12], Fn((V _self196, int _argc197, V k_203, V _a200, V _a201, V _a202, V[] _rest198) => {
MC[] _mc214 = _mc;
IC[] _ic213 = _ic;
return ((!(Truthy(GetK(lk_175, k_203))) ? V.True : V.False) is var _t215 && !Truthy(_t215) ? _t215 : InvokeC(GetC(g_174, "options", ref _ic213[22]), "some", ref _mc214[11], Fn((V _self204, int _argc205, V o_211, V _a208, V _a209, V _a210, V[] _rest206) => {
IC[] _ic212 = _ic;
return (SEq(GetC(o_211, "id", ref _ic212[21]), k_203) ? V.True : V.False);
return default;
}, 1, "", false)));
return default;
}, 1, "", false));
if (Truthy(GetLen(own_176))) {
SetC(g_174, "_opt", GetI(own_176, 0), ref _ic184[23]);
}
}
ln_177 = GetK(LENS_18, id_170);
lenI_19 = ((V)((-1D)));
SetC(g_174, "_len", V.Null, ref _ic184[24]);
if (Truthy(ln_177)) {
{
j_178 = ((V)((ToNum(GetLen(ln_177)) - 1D)));
while (true) {
if (!(GeN(j_178, 0D))) break;
if (!(Truthy(GetC(GetK(ln_177, j_178), "lock", ref _ic184[25])))) {
lenI_19 = j_178;
SetC(g_174, "_len", GetC(GetK(ln_177, j_178), "len", ref _ic184[26]), ref _ic184[27]);
break;
}
PostInc(ref j_178, -1D);
}
}
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(GV("document", ref _ic184[28]), "createElement", ref _mc194[13], ((V)("div")));
SetC(root_10, "className", ((V)("sq-yard-host")), ref _ic184[29]);
InvokeC(GetC(GV("document", ref _ic184[30]), "body", ref _ic184[31]), "appendChild", ref _mc194[14], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_173, "mount", ref _mc194[15], root_10);
SQ_179 = GetC(G_8, "SquishSquad", ref _ic184[32]);
c_180 = (Truthy((SQ_179 is var _t227 && !Truthy(_t227) ? _t227 : GetC(SQ_179, "ROSTER", ref _ic184[35]))) ? GetI(InvokeC(GetC(SQ_179, "ROSTER", ref _ic184[34]), "filter", ref _mc194[16], Fn((V _self217, int _argc218, V x_224, V _a221, V _a222, V _a223, V[] _rest219) => {
IC[] _ic225 = _ic;
return (x_224 is var _t226 && !Truthy(_t226) ? _t226 : (SEq(GetC(x_224, "key", ref _ic225[33]), key_171) ? V.True : V.False));
return default;
}, 1, "", false)), 0) : V.Null);
if (Truthy(c_180)) {
picks_181 = InvokeC(root_10, "querySelectorAll", ref _mc194[17], ((V)(".yg-pick")));
{
i_182 = ((V)(0D));
while (true) {
if (!(Lt(i_182, GetLen(picks_181)))) break;
if (SEq(GetC(GetK(picks_181, i_182), "title", ref _ic184[36]), GetC(c_180, "name", ref _ic184[37]))) {
InvokeC(GetK(picks_181, i_182), "dispatchEvent", ref _mc194[18], Call(ev_25, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_182, 1D);
}
}
}
hub0_183 = GetC(app_11, "hub", ref _ic184[38]);
SetC(app_11, "hub", Fn((V _self229, int _argc230, V _a232, V _a233, V _a234, V _a235, V[] _rest231) => {
Call(hub0_183, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false), ref _ic184[39]);
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _mc194[19], g_174);
return (true ? V.True : V.False);
return default;
}, 3, "open", false), Fn((V _self236, int _argc237, V _a239, V _a240, V _a241, V _a242, V[] _rest238) => {
MC[] _mc244 = _mc;
if (Truthy((app_11 is var _t243 && !Truthy(_t243) ? _t243 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _mc244[20]);
} catch (System.Exception _ex245) {
V e_246 = default;
e_246 = Caught(_ex245);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false), Fn((V _self247, int _argc248, V _a250, V _a251, V _a252, V _a253, V[] _rest249) => {
return closed_12;
return default;
}, 0, "closed", false), Fn((V _self254, int _argc255, V _a257, V _a258, V _a259, V _a260, V[] _rest256) => {
IC[] _ic262 = _ic;
V st_261 = default;
st_261 = Call(q_24, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_261) ? GetC(st_261, "childNodes", ref _ic262[40]) : Arr());
return default;
}, 0, "stage", false), Fn((V _self263, int _argc264, V h_270, V _a267, V _a268, V _a269, V[] _rest265) => {
MC[] _mc276 = _mc;
IC[] _ic274 = _ic;
V s_271 = default;
V m_272 = default;
V o_273 = default;
s_271 = GetC(h_270, "style", ref _ic274[41]);
m_272 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _mc276[21], (GetC(s_271, "transform", ref _ic274[42]) is var _t275 && Truthy(_t275) ? _t275 : ((V)(""))));
o_273 = InvokeC((GetC(s_271, "transformOrigin", ref _ic274[43]) is var _t277 && Truthy(_t277) ? _t277 : ((V)("50% 93%"))), "split", ref _mc276[22], ((V)(" ")));
return Arr(Call(pc_30, V.Undef, GetC(s_271, "left", ref _ic274[44])), Call(pc_30, V.Undef, GetC(s_271, "top", ref _ic274[45])), Call(pc_30, V.Undef, GetC(s_271, "width", ref _ic274[46])), Call(pc_30, V.Undef, GetC(s_271, "height", ref _ic274[47])), ((V)((Truthy(m_272) ? ToNum(GetI(m_272, 1)) : 0D))), Call(pc_30, V.Undef, GetI(o_273, 0)), Call(pc_30, V.Undef, GetI(o_273, 1)), (((V)(ToNum(GetC(s_271, "zIndex", ref _ic274[48])))) is var _t278 && Truthy(_t278) ? _t278 : ((V)(0D))), ((V)((SEqS(GetC(s_271, "visibility", ref _ic274[49]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_271, "display", ref _ic274[50]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false), Fn((V _self279, int _argc280, V el_286, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc298 = _mc;
IC[] _ic295 = _ic;
V s_287 = default;
V t_288 = default;
V op_289 = default;
V no_290 = default;
V tx_291 = default;
V ty_292 = default;
V sc_293 = default;
V o_294 = default;
s_287 = GetC(el_286, "style", ref _ic295[51]);
t_288 = (GetC(s_287, "transform", ref _ic295[52]) is var _t296 && Truthy(_t296) ? _t296 : ((V)("")));
op_289 = GetC(s_287, "opacity", ref _ic295[53]);
no_290 = ((SEqS(op_289, "") || op_289.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_288)) ? V.True : V.False) is var _t297 && !Truthy(_t297) ? _t297 : no_290))) {
return ((V)(0D));
}
tx_291 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc298[23], t_288);
ty_292 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _mc298[24], t_288);
sc_293 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _mc298[25], t_288);
o_294 = InvokeC((GetC(s_287, "transformOrigin", ref _ic295[54]) is var _t299 && Truthy(_t299) ? _t299 : ((V)("50% 50%"))), "split", ref _mc298[26], ((V)(" ")));
return Arr(((V)((Truthy(tx_291) ? ToNum(GetI(tx_291, 1)) : 0D))), ((V)((Truthy(ty_292) ? ToNum(GetI(ty_292, 1)) : 0D))), ((V)((Truthy(sc_293) ? ToNum(GetI(sc_293, 1)) : 1D))), Call(pc_30, V.Undef, GetI(o_294, 0)), Call(pc_30, V.Undef, (GetI(o_294, 1) is var _t300 && Truthy(_t300) ? _t300 : ((V)("50%")))), ((V)((Truthy(no_290) ? 1D : ToNum(op_289)))));
return default;
}, 1, "layer", false), Fn((V _self301, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc350 = _mc;
IC[] _ic349 = _ic;
V y_308 = default;
V o_309 = default;
V ov_310 = default;
V oc_311 = default;
V tm_312 = default;
V hud_313 = default;
V i_314 = default;
V e_315 = default;
V spans_316 = default;
V kids_317 = default;
V j_318 = default;
V bs_319 = default;
V btns_320 = default;
V b_321 = default;
V ic_322 = default;
V bl_323 = default;
V pb_324 = default;
V pk_325 = default;
V pi_326 = default;
V tl_327 = default;
V t_328 = default;
V te_329 = default;
V sh_330 = default;
V how_331 = default;
V li_332 = default;
V opts_333 = default;
V ob_334 = default;
V k_335 = default;
V lk2_336 = default;
V og_337 = default;
V p_338 = default;
V lens_339 = default;
V ln2_340 = default;
V m_341 = default;
V rc_342 = default;
V st_343 = default;
V bt_344 = default;
V labels_345 = default;
V r_346 = default;
V te2_347 = default;
V svgT_348 = default;
y_308 = Call(Y_21, V.Undef);
o_309 = Lit(ref _sh[1], _ln[1], GetC(y_308, "W", ref _ic349[55]), GetC(y_308, "H", ref _ic349[56]));
ov_310 = Call(q_24, V.Undef, ((V)(".yg-ov")));
oc_311 = (Truthy(ov_310) ? GetC(ov_310, "className", ref _ic349[57]) : ((V)("")));
SetC(o_309, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc350[29], oc_311)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc350[28], oc_311)) ? "intro" : (Truthy(InvokeC(ov_310, "querySelector", ref _mc350[27], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic349[58]);
tm_312 = Call(q_24, V.Undef, ((V)(".yg-time")));
SetC(o_309, "ttl", Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-ttl")))), ref _ic349[59]);
SetC(o_309, "score", Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-score")))), ref _ic349[60]);
SetC(o_309, "time", (Truthy((tm_312 is var _t351 && !Truthy(_t351) ? _t351 : (!SEqS(GetC(GetC(tm_312, "style", ref _ic349[61]), "display", ref _ic349[62]), "none") ? V.True : V.False))) ? Call(txt_26, V.Undef, tm_312) : ((V)(""))), ref _ic349[63]);
SetC(o_309, "hurry", Call(cls_28, V.Undef, tm_312, ((V)("yg-hurry"))), ref _ic349[64]);
SetC(o_309, "hint", Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-hint")))), ref _ic349[65]);
SetC(o_309, "extra", Arr(), ref _ic349[66]);
hud_313 = Call(q_24, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_313)) {
{
i_314 = ((V)(0D));
while (true) {
if (!(Lt(i_314, GetLen(GetC(hud_313, "childNodes", ref _ic349[67]))))) break;
e_315 = GetK(GetC(hud_313, "childNodes", ref _ic349[68]), i_314);
if (Truthy((((!(Truthy(GetC(e_315, "classList", ref _ic349[69]))) ? V.True : V.False) is var _t353 && Truthy(_t353) ? _t353 : Call(cls_28, V.Undef, e_315, ((V)("yg-top")))) is var _t354 && Truthy(_t354) ? _t354 : Call(cls_28, V.Undef, e_315, ((V)("yg-hint")))))) {
goto _cont352;
}
if (Truthy(Call(cls_28, V.Undef, e_315, ((V)("yg-pill"))))) {
spans_316 = Arr();
kids_317 = GetC(e_315, "childNodes", ref _ic349[70]);
{
j_318 = ((V)(0D));
while (true) {
if (!(Lt(j_318, GetLen(kids_317)))) break;
if (SEqN(GetC(GetK(kids_317, j_318), "nodeType", ref _ic349[71]), 1D)) {
PushC(spans_316, ref _mc350[30], Arr(GetC(GetK(kids_317, j_318), "textContent", ref _ic349[72]), (GetC(GetC(GetK(kids_317, j_318), "style", ref _ic349[73]), "color", ref _ic349[74]) is var _t356 && Truthy(_t356) ? _t356 : ((V)("")))));
}
PostInc(ref j_318, 1D);
}
}
PushC(GetC(o_309, "extra", ref _ic349[78]), ref _mc350[31], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_315, "style", ref _ic349[75]), "cssText", ref _ic349[76]), GetC(e_315, "textContent", ref _ic349[77]), spans_316));
} else {
bs_319 = Arr();
btns_320 = InvokeC(e_315, "querySelectorAll", ref _mc350[32], ((V)("button")));
{
b_321 = ((V)(0D));
while (true) {
if (!(Lt(b_321, GetLen(btns_320)))) break;
ic_322 = InvokeC(GetK(btns_320, b_321), "querySelector", ref _mc350[33], ((V)("svg")));
bl_323 = GetIdx(GetC(GetK(btns_320, b_321), "childNodes", ref _ic349[79]), (ToNum(GetLen(GetC(GetK(btns_320, b_321), "childNodes", ref _ic349[80]))) - 1D));
PushC(bs_319, ref _mc350[34], Lit(ref _sh[3], _ln[3], (Truthy(bl_323) ? GetC(bl_323, "textContent", ref _ic349[81]) : ((V)(""))), GetC(GetC(GetK(btns_320, b_321), "style", ref _ic349[82]), "color", ref _ic349[83]), GetC(GetC(GetK(btns_320, b_321), "style", ref _ic349[84]), "cssText", ref _ic349[85]), (Truthy(ic_322) ? GetC(ic_322, "outerHTML", ref _ic349[86]) : ((V)("")))));
PostInc(ref b_321, 1D);
}
}
PushC(GetC(o_309, "extra", ref _ic349[89]), ref _mc350[35], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_315, "style", ref _ic349[87]), "cssText", ref _ic349[88]), bs_319));
}
_cont352: ;
PostInc(ref i_314, 1D);
}
}
}
SetC(o_309, "pad", Arr(), ref _ic349[90]);
pb_324 = Call(padBtns_27, V.Undef);
{
pk_325 = ((V)(0D));
while (true) {
if (!(Lt(pk_325, GetLen(pb_324)))) break;
pi_326 = InvokeC(GetK(pb_324, pk_325), "querySelector", ref _mc350[36], ((V)("svg")));
PushC(GetC(o_309, "pad", ref _ic349[94]), ref _mc350[38], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX7, "(^|;)\\s*right\\s*:", ""), "test", ref _mc350[37], GetC(GetC(GetK(pb_324, pk_325), "style", ref _ic349[91]), "cssText", ref _ic349[92]))) ? 1D : 0D))), (Truthy(pi_326) ? GetC(pi_326, "outerHTML", ref _ic349[93]) : ((V)("")))));
PostInc(ref pk_325, 1D);
}
}
SetC(o_309, "toasts", Arr(), ref _ic349[95]);
tl_327 = Call(q_24, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_327)) {
{
t_328 = ((V)(0D));
while (true) {
if (!(Lt(t_328, GetLen(GetC(tl_327, "childNodes", ref _ic349[96]))))) break;
te_329 = GetK(GetC(tl_327, "childNodes", ref _ic349[97]), t_328);
if (!(Truthy(GetC(te_329, "__tid", ref _ic349[98])))) {
SetC(te_329, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic349[99]);
}
PushC(GetC(o_309, "toasts", ref _ic349[108]), ref _mc350[39], Lit(ref _sh[6], _ln[6], GetC(te_329, "__tid", ref _ic349[100]), GetC(te_329, "textContent", ref _ic349[101]), Call(pc_30, V.Undef, GetC(GetC(te_329, "style", ref _ic349[102]), "left", ref _ic349[103])), Call(pc_30, V.Undef, GetC(GetC(te_329, "style", ref _ic349[104]), "top", ref _ic349[105])), (GetC(GetC(te_329, "style", ref _ic349[106]), "color", ref _ic349[107]) is var _t360 && Truthy(_t360) ? _t360 : ((V)("#ffffff"))), Call(cls_28, V.Undef, te_329, ((V)("yg-big")))));
PostInc(ref t_328, 1D);
}
}
}
if (SEqS(GetC(o_309, "phase", ref _ic349[109]), "intro")) {
sh_330 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
how_331 = Arr();
li_332 = (Truthy(sh_330) ? InvokeC(sh_330, "querySelectorAll", ref _mc350[40], ((V)(".yg-how li"))) : Arr());
opts_333 = Arr();
ob_334 = (Truthy(sh_330) ? InvokeC(sh_330, "querySelectorAll", ref _mc350[41], ((V)(".yg-opt"))) : Arr());
{
k_335 = ((V)(0D));
while (true) {
if (!(Lt(k_335, GetLen(li_332)))) break;
PushC(how_331, ref _mc350[42], GetC(GetK(li_332, k_335), "textContent", ref _ic349[110]));
PostInc(ref k_335, 1D);
}
}
lk2_336 = (cur_17 is var _t362 && !Truthy(_t362) ? _t362 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic349[111])));
og_337 = (Truthy((cur_17 is var _t363 && !Truthy(_t363) ? _t363 : GetC(cur_17, "options", ref _ic349[113]))) ? GetC(cur_17, "options", ref _ic349[112]) : Arr());
{
p_338 = ((V)(0D));
while (true) {
if (!(Lt(p_338, GetLen(ob_334)))) break;
PushC(opts_333, ref _mc350[43], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_334, p_338), "textContent", ref _ic349[114]), Call(cls_28, V.Undef, GetK(ob_334, p_338), ((V)("on"))), (((lk2_336 is var _t365 && !Truthy(_t365) ? _t365 : GetK(og_337, p_338)) is var _t366 && !Truthy(_t366) ? _t366 : GetK(lk2_336, GetC(GetK(og_337, p_338), "id", ref _ic349[115]))) is var _t367 && Truthy(_t367) ? _t367 : ((V)("")))));
PostInc(ref p_338, 1D);
}
}
lens_339 = Arr();
ln2_340 = (cur_17 is var _t368 && !Truthy(_t368) ? _t368 : GetK(LENS_18, GetC(cur_17, "id", ref _ic349[116])));
if (Truthy(ln2_340)) {
{
m_341 = ((V)(0D));
while (true) {
if (!(Lt(m_341, GetLen(ln2_340)))) break;
PushC(lens_339, ref _mc350[44], Lit(ref _sh[8], _ln[8], GetC(GetK(ln2_340, m_341), "label", ref _ic349[117]), (SEq(m_341, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_340, m_341), "lock", ref _ic349[118]) is var _t370 && Truthy(_t370) ? _t370 : ((V)("")))));
PostInc(ref m_341, 1D);
}
}
}
SetC(o_309, "intro", Lit(ref _sh[9], _ln[9], how_331, opts_333, lens_339, Call(txt_26, V.Undef, (Truthy(sh_330) ? InvokeC(sh_330, "querySelector", ref _mc350[45], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_310, "style", ref _ic349[120]), "getPropertyValue", ref _ic349[121])) ? InvokeC(GetC(ov_310, "style", ref _ic349[119]), "getPropertyValue", ref _mc350[46], ((V)("--gc"))) : ((V)("")))), ref _ic349[122]);
} else {
if (SEqS(GetC(o_309, "phase", ref _ic349[123]), "result")) {
rc_342 = Call(q_24, V.Undef, ((V)(".yg-res")));
st_343 = (Truthy(rc_342) ? (Truthy(InvokeC(rc_342, "querySelector", ref _mc350[48], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_342, "querySelectorAll", ref _mc350[47], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_344 = (Truthy(rc_342) ? InvokeC(rc_342, "querySelectorAll", ref _mc350[49], ((V)(".yg-btn"))) : Arr());
labels_345 = Arr();
{
r_346 = ((V)(0D));
while (true) {
if (!(Lt(r_346, GetLen(bt_344)))) break;
PushC(labels_345, ref _mc350[50], GetC(GetK(bt_344, r_346), "textContent", ref _ic349[124]));
PostInc(ref r_346, 1D);
}
}
te2_347 = Call(q_24, V.Undef, ((V)(".yg-res-t")));
svgT_348 = (te2_347 is var _t372 && !Truthy(_t372) ? _t372 : InvokeC(te2_347, "querySelector", ref _mc350[51], ((V)("svg"))));
SetC(o_309, "result", Lit(ref _sh[10], _ln[10], (Truthy(svgT_348) ? InvokeC(svgT_348, "getAttribute", ref _mc350[52], ((V)("aria-label"))) : Call(txt_26, V.Undef, te2_347)), st_343, Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-score")))), Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-sub")))), Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-coins")))), labels_345), ref _ic349[125]);
}
}
return InvokeC(GV("JSON", ref _ic349[126]), "stringify", ref _mc350[53], o_309);
return default;
}, 0, "ui", false), Fn((V _self373, int _argc374, V what_380, V i_381, V _a378, V _a379, V[] _rest375) => {
MC[] _mc387 = _mc;
V sh_382 = default;
V s2_383 = default;
V r2_384 = default;
V hud_385 = default;
V all_386 = default;
if (SEqS(what_380, "play")) {
sh_382 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_382) ? InvokeC(sh_382, "querySelector", ref _mc387[54], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_380, "iback")) {
return Call(q_24, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_380, "back")) {
return Call(q_24, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_380, "opt")) {
s2_383 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_383) ? InvokeC(s2_383, "querySelectorAll", ref _mc387[55], ((V)(".yg-opt"))) : Arr()), i_381) is var _t388 && Truthy(_t388) ? _t388 : V.Null);
}
if (SEqS(what_380, "res")) {
r2_384 = Call(q_24, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_384) ? InvokeC(r2_384, "querySelectorAll", ref _mc387[56], ((V)(".yg-btn"))) : Arr()), i_381) is var _t389 && Truthy(_t389) ? _t389 : V.Null);
}
if (SEqS(what_380, "btn")) {
hud_385 = Call(q_24, V.Undef, ((V)(".yg-hud")));
all_386 = (Truthy(hud_385) ? InvokeC(hud_385, "querySelectorAll", ref _mc387[57], ((V)("button"))) : Arr());
return (GetK(all_386, i_381) is var _t390 && Truthy(_t390) ? _t390 : V.Null);
}
if (SEqS(what_380, "pad")) {
return (GetK(Call(padBtns_27, V.Undef), i_381) is var _t391 && Truthy(_t391) ? _t391 : V.Null);
}
if (SEqS(what_380, "art")) {
return Call(q_24, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self392, int _argc393, V el_399, V _a396, V _a397, V _a398, V[] _rest394) => {
MC[] _mc400 = _mc;
if (Truthy(el_399)) {
InvokeC(el_399, "dispatchEvent", ref _mc400[58], Call(ev_25, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self401, int _argc402, V el_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc409 = _mc;
if (Truthy(el_408)) {
InvokeC(el_408, "dispatchEvent", ref _mc409[59], Call(ev_25, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self410, int _argc411, V type_417, V x_418, V y_419, V _a416, V[] _rest412) => {
MC[] _mc422 = _mc;
IC[] _ic421 = _ic;
V inp_420 = default;
inp_420 = Call(q_24, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_420))) {
return default;
}
SetC(inp_420, "__rect", Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic421[127]), GetC(Call(Y_21, V.Undef), "H", ref _ic421[128])), ref _ic421[129]);
InvokeC(inp_420, "dispatchEvent", ref _mc422[60], Call(ev_25, V.Undef, type_417, x_418, y_419));
return default;
}, 3, "pointer", false), Fn((V _self423, int _argc424, V _a426, V _a427, V _a428, V _a429, V[] _rest425) => {
V s_430 = default;
s_430 = sfx_13;
sfx_13 = Arr();
return s_430;
return default;
}, 0, "sfx", false), Fn((V _self431, int _argc432, V _a434, V _a435, V _a436, V _a437, V[] _rest433) => {
MC[] _mc439 = _mc;
IC[] _ic438 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic438[130]), "getItem", ref _mc439[61], ((V)("yardgames.v1")));
} catch (System.Exception _ex440) {
V e_441 = default;
e_441 = Caught(_ex440);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self442, int _argc443, V json_449, V _a446, V _a447, V _a448, V[] _rest444) => {
MC[] _mc451 = _mc;
IC[] _ic450 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic450[131]), "parse", ref _mc451[62], json_449) is var _t452 && Truthy(_t452) ? _t452 : NewObj(0).V);
} catch (System.Exception _ex453) {
V e_454 = default;
e_454 = Caught(_ex453);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self455, int _argc456, V json_462, V _a459, V _a460, V _a461, V[] _rest457) => {
MC[] _mc464 = _mc;
IC[] _ic463 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic463[132]), "parse", ref _mc464[63], json_462) is var _t465 && Truthy(_t465) ? _t465 : NewObj(0).V);
} catch (System.Exception _ex466) {
V e_467 = default;
e_467 = Caught(_ex466);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self468, int _argc469, V i_475, V _a472, V _a473, V _a474, V[] _rest470) => {
IC[] _ic477 = _ic;
V ln_476 = default;
ln_476 = (cur_17 is var _t478 && !Truthy(_t478) ? _t478 : GetK(LENS_18, GetC(cur_17, "id", ref _ic477[133])));
if (Truthy((((!(Truthy(ln_476)) || !(Truthy(GetK(ln_476, i_475)))) ? V.True : V.False) is var _t479 && Truthy(_t479) ? _t479 : GetC(GetK(ln_476, i_475), "lock", ref _ic477[134])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_475;
SetC(cur_17, "_len", GetC(GetK(ln_476, i_475), "len", ref _ic477[135]), ref _ic477[136]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic151[137]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic151[138]) is var _t480 && Truthy(_t480) ? _t480 : NewObj(0).V), ref _ic151[139]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
