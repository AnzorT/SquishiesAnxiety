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
_ic = NewIC(144);
_mc = NewMC(66);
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
MC[] _mc353 = _mc;
IC[] _ic352 = _ic;
V y_308 = default;
V o_309 = default;
V ov_310 = default;
V oc_311 = default;
V tm_312 = default;
V scE_313 = default;
V hh_314 = default;
V ha_315 = default;
V hud_316 = default;
V i_317 = default;
V e_318 = default;
V spans_319 = default;
V kids_320 = default;
V j_321 = default;
V bs_322 = default;
V btns_323 = default;
V b_324 = default;
V ic_325 = default;
V bl_326 = default;
V pb_327 = default;
V pk_328 = default;
V pi_329 = default;
V tl_330 = default;
V t_331 = default;
V te_332 = default;
V sh_333 = default;
V how_334 = default;
V li_335 = default;
V opts_336 = default;
V ob_337 = default;
V k_338 = default;
V lk2_339 = default;
V og_340 = default;
V p_341 = default;
V lens_342 = default;
V ln2_343 = default;
V m_344 = default;
V rc_345 = default;
V st_346 = default;
V bt_347 = default;
V labels_348 = default;
V r_349 = default;
V te2_350 = default;
V svgT_351 = default;
y_308 = Call(Y_21, V.Undef);
o_309 = Lit(ref _sh[1], _ln[1], GetC(y_308, "W", ref _ic352[55]), GetC(y_308, "H", ref _ic352[56]));
ov_310 = Call(q_24, V.Undef, ((V)(".yg-ov")));
oc_311 = (Truthy(ov_310) ? GetC(ov_310, "className", ref _ic352[57]) : ((V)("")));
SetC(o_309, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _mc353[29], oc_311)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _mc353[28], oc_311)) ? "intro" : (Truthy(InvokeC(ov_310, "querySelector", ref _mc353[27], ((V)(".yg-res")))) ? "result" : "card")) : "play"))), ref _ic352[58]);
tm_312 = Call(q_24, V.Undef, ((V)(".yg-time")));
scE_313 = Call(q_24, V.Undef, ((V)(".yg-score")));
SetC(o_309, "ttl", Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-ttl")))), ref _ic352[59]);
SetC(o_309, "score", (Truthy((scE_313 is var _t354 && !Truthy(_t354) ? _t354 : (SEqS(GetC(GetC(scE_313, "style", ref _ic352[60]), "display", ref _ic352[61]), "none") ? V.True : V.False))) ? ((V)("")) : Call(txt_26, V.Undef, scE_313)), ref _ic352[62]);
SetC(o_309, "time", (Truthy((tm_312 is var _t355 && !Truthy(_t355) ? _t355 : (!SEqS(GetC(GetC(tm_312, "style", ref _ic352[63]), "display", ref _ic352[64]), "none") ? V.True : V.False))) ? Call(txt_26, V.Undef, tm_312) : ((V)(""))), ref _ic352[65]);
SetC(o_309, "hurry", Call(cls_28, V.Undef, tm_312, ((V)("yg-hurry"))), ref _ic352[66]);
SetC(o_309, "hint", Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-hint")))), ref _ic352[67]);
hh_314 = Call(q_24, V.Undef, ((V)(".yg-hud")));
ha_315 = (Truthy(hh_314) ? InvokeC(hh_314, "getAttribute", ref _mc353[30], ((V)("data-hearts"))) : V.Null);
SetC(o_309, "hearts", ((V)(((ha_315.IsNullish || SEqS(ha_315, "")) ? (-1D) : ToNum(ha_315)))), ref _ic352[68]);
SetC(o_309, "icon", (Truthy(tm_312) ? (InvokeC(tm_312, "getAttribute", ref _mc353[31], ((V)("data-icon"))) is var _t356 && Truthy(_t356) ? _t356 : ((V)(""))) : ((V)(""))), ref _ic352[69]);
SetC(o_309, "extra", Arr(), ref _ic352[70]);
hud_316 = Call(q_24, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_316)) {
{
i_317 = ((V)(0D));
while (true) {
if (!(Lt(i_317, GetLen(GetC(hud_316, "childNodes", ref _ic352[71]))))) break;
e_318 = GetK(GetC(hud_316, "childNodes", ref _ic352[72]), i_317);
if (Truthy((((!(Truthy(GetC(e_318, "classList", ref _ic352[73]))) ? V.True : V.False) is var _t358 && Truthy(_t358) ? _t358 : Call(cls_28, V.Undef, e_318, ((V)("yg-top")))) is var _t359 && Truthy(_t359) ? _t359 : Call(cls_28, V.Undef, e_318, ((V)("yg-hint")))))) {
goto _cont357;
}
if (Truthy(Call(cls_28, V.Undef, e_318, ((V)("yg-pill"))))) {
spans_319 = Arr();
kids_320 = GetC(e_318, "childNodes", ref _ic352[74]);
{
j_321 = ((V)(0D));
while (true) {
if (!(Lt(j_321, GetLen(kids_320)))) break;
if (SEqN(GetC(GetK(kids_320, j_321), "nodeType", ref _ic352[75]), 1D)) {
PushC(spans_319, ref _mc353[32], Arr(GetC(GetK(kids_320, j_321), "textContent", ref _ic352[76]), (GetC(GetC(GetK(kids_320, j_321), "style", ref _ic352[77]), "color", ref _ic352[78]) is var _t361 && Truthy(_t361) ? _t361 : ((V)("")))));
}
PostInc(ref j_321, 1D);
}
}
PushC(GetC(o_309, "extra", ref _ic352[82]), ref _mc353[33], Lit(ref _sh[2], _ln[2], ((V)("pill")), GetC(GetC(e_318, "style", ref _ic352[79]), "cssText", ref _ic352[80]), GetC(e_318, "textContent", ref _ic352[81]), spans_319));
} else {
bs_322 = Arr();
btns_323 = InvokeC(e_318, "querySelectorAll", ref _mc353[34], ((V)("button")));
{
b_324 = ((V)(0D));
while (true) {
if (!(Lt(b_324, GetLen(btns_323)))) break;
ic_325 = InvokeC(GetK(btns_323, b_324), "querySelector", ref _mc353[35], ((V)("svg")));
bl_326 = GetIdx(GetC(GetK(btns_323, b_324), "childNodes", ref _ic352[83]), (ToNum(GetLen(GetC(GetK(btns_323, b_324), "childNodes", ref _ic352[84]))) - 1D));
PushC(bs_322, ref _mc353[36], Lit(ref _sh[3], _ln[3], (Truthy(bl_326) ? GetC(bl_326, "textContent", ref _ic352[85]) : ((V)(""))), GetC(GetC(GetK(btns_323, b_324), "style", ref _ic352[86]), "color", ref _ic352[87]), GetC(GetC(GetK(btns_323, b_324), "style", ref _ic352[88]), "cssText", ref _ic352[89]), (Truthy(ic_325) ? GetC(ic_325, "outerHTML", ref _ic352[90]) : ((V)("")))));
PostInc(ref b_324, 1D);
}
}
PushC(GetC(o_309, "extra", ref _ic352[93]), ref _mc353[37], Lit(ref _sh[4], _ln[4], ((V)("buttons")), GetC(GetC(e_318, "style", ref _ic352[91]), "cssText", ref _ic352[92]), bs_322));
}
_cont357: ;
PostInc(ref i_317, 1D);
}
}
}
SetC(o_309, "pad", Arr(), ref _ic352[94]);
pb_327 = Call(padBtns_27, V.Undef);
{
pk_328 = ((V)(0D));
while (true) {
if (!(Lt(pk_328, GetLen(pb_327)))) break;
pi_329 = InvokeC(GetK(pb_327, pk_328), "querySelector", ref _mc353[38], ((V)("svg")));
PushC(GetC(o_309, "pad", ref _ic352[98]), ref _mc353[40], Lit(ref _sh[5], _ln[5], ((V)((Truthy(InvokeC(NewRegExp(RX7, "(^|;)\\s*right\\s*:", ""), "test", ref _mc353[39], GetC(GetC(GetK(pb_327, pk_328), "style", ref _ic352[95]), "cssText", ref _ic352[96]))) ? 1D : 0D))), (Truthy(pi_329) ? GetC(pi_329, "outerHTML", ref _ic352[97]) : ((V)("")))));
PostInc(ref pk_328, 1D);
}
}
SetC(o_309, "toasts", Arr(), ref _ic352[99]);
tl_330 = Call(q_24, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_330)) {
{
t_331 = ((V)(0D));
while (true) {
if (!(Lt(t_331, GetLen(GetC(tl_330, "childNodes", ref _ic352[100]))))) break;
te_332 = GetK(GetC(tl_330, "childNodes", ref _ic352[101]), t_331);
if (!(Truthy(GetC(te_332, "__tid", ref _ic352[102])))) {
SetC(te_332, "__tid", ((V)(PreInc(ref tid_15, 1D))), ref _ic352[103]);
}
PushC(GetC(o_309, "toasts", ref _ic352[112]), ref _mc353[41], Lit(ref _sh[6], _ln[6], GetC(te_332, "__tid", ref _ic352[104]), GetC(te_332, "textContent", ref _ic352[105]), Call(pc_30, V.Undef, GetC(GetC(te_332, "style", ref _ic352[106]), "left", ref _ic352[107])), Call(pc_30, V.Undef, GetC(GetC(te_332, "style", ref _ic352[108]), "top", ref _ic352[109])), (GetC(GetC(te_332, "style", ref _ic352[110]), "color", ref _ic352[111]) is var _t365 && Truthy(_t365) ? _t365 : ((V)("#ffffff"))), Call(cls_28, V.Undef, te_332, ((V)("yg-big")))));
PostInc(ref t_331, 1D);
}
}
}
if (SEqS(GetC(o_309, "phase", ref _ic352[113]), "intro")) {
sh_333 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
how_334 = Arr();
li_335 = (Truthy(sh_333) ? InvokeC(sh_333, "querySelectorAll", ref _mc353[42], ((V)(".yg-how li"))) : Arr());
opts_336 = Arr();
ob_337 = (Truthy(sh_333) ? InvokeC(sh_333, "querySelectorAll", ref _mc353[43], ((V)(".yg-opt"))) : Arr());
{
k_338 = ((V)(0D));
while (true) {
if (!(Lt(k_338, GetLen(li_335)))) break;
PushC(how_334, ref _mc353[44], GetC(GetK(li_335, k_338), "textContent", ref _ic352[114]));
PostInc(ref k_338, 1D);
}
}
lk2_339 = (cur_17 is var _t367 && !Truthy(_t367) ? _t367 : GetK(LOCKS_16, GetC(cur_17, "id", ref _ic352[115])));
og_340 = (Truthy((cur_17 is var _t368 && !Truthy(_t368) ? _t368 : GetC(cur_17, "options", ref _ic352[117]))) ? GetC(cur_17, "options", ref _ic352[116]) : Arr());
{
p_341 = ((V)(0D));
while (true) {
if (!(Lt(p_341, GetLen(ob_337)))) break;
PushC(opts_336, ref _mc353[45], Lit(ref _sh[7], _ln[7], GetC(GetK(ob_337, p_341), "textContent", ref _ic352[118]), Call(cls_28, V.Undef, GetK(ob_337, p_341), ((V)("on"))), (((lk2_339 is var _t370 && !Truthy(_t370) ? _t370 : GetK(og_340, p_341)) is var _t371 && !Truthy(_t371) ? _t371 : GetK(lk2_339, GetC(GetK(og_340, p_341), "id", ref _ic352[119]))) is var _t372 && Truthy(_t372) ? _t372 : ((V)("")))));
PostInc(ref p_341, 1D);
}
}
lens_342 = Arr();
ln2_343 = (cur_17 is var _t373 && !Truthy(_t373) ? _t373 : GetK(LENS_18, GetC(cur_17, "id", ref _ic352[120])));
if (Truthy(ln2_343)) {
{
m_344 = ((V)(0D));
while (true) {
if (!(Lt(m_344, GetLen(ln2_343)))) break;
PushC(lens_342, ref _mc353[46], Lit(ref _sh[8], _ln[8], GetC(GetK(ln2_343, m_344), "label", ref _ic352[121]), (SEq(m_344, lenI_19) ? V.True : V.False), (GetC(GetK(ln2_343, m_344), "lock", ref _ic352[122]) is var _t375 && Truthy(_t375) ? _t375 : ((V)("")))));
PostInc(ref m_344, 1D);
}
}
}
SetC(o_309, "intro", Lit(ref _sh[9], _ln[9], how_334, opts_336, lens_342, Call(txt_26, V.Undef, (Truthy(sh_333) ? InvokeC(sh_333, "querySelector", ref _mc353[47], ((V)(".yg-best"))) : V.Null)), (Truthy(GetC(GetC(ov_310, "style", ref _ic352[124]), "getPropertyValue", ref _ic352[125])) ? InvokeC(GetC(ov_310, "style", ref _ic352[123]), "getPropertyValue", ref _mc353[48], ((V)("--gc"))) : ((V)("")))), ref _ic352[126]);
} else {
if (SEqS(GetC(o_309, "phase", ref _ic352[127]), "result")) {
rc_345 = Call(q_24, V.Undef, ((V)(".yg-res")));
st_346 = (Truthy(rc_345) ? (Truthy(InvokeC(rc_345, "querySelector", ref _mc353[50], ((V)(".yg-stars")))) ? GetLen(InvokeC(rc_345, "querySelectorAll", ref _mc353[49], ((V)(".yg-star.on")))) : ((V)((-1D)))) : ((V)(0D)));
bt_347 = (Truthy(rc_345) ? InvokeC(rc_345, "querySelectorAll", ref _mc353[51], ((V)(".yg-btn"))) : Arr());
labels_348 = Arr();
{
r_349 = ((V)(0D));
while (true) {
if (!(Lt(r_349, GetLen(bt_347)))) break;
PushC(labels_348, ref _mc353[52], GetC(GetK(bt_347, r_349), "textContent", ref _ic352[128]));
PostInc(ref r_349, 1D);
}
}
te2_350 = Call(q_24, V.Undef, ((V)(".yg-res-t")));
svgT_351 = (te2_350 is var _t377 && !Truthy(_t377) ? _t377 : InvokeC(te2_350, "querySelector", ref _mc353[53], ((V)("svg"))));
SetC(o_309, "result", Lit(ref _sh[10], _ln[10], (Truthy(svgT_351) ? InvokeC(svgT_351, "getAttribute", ref _mc353[54], ((V)("aria-label"))) : Call(txt_26, V.Undef, te2_350)), st_346, Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-score")))), Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-sub")))), Call(txt_26, V.Undef, Call(q_24, V.Undef, ((V)(".yg-res-coins")))), labels_348), ref _ic352[129]);
}
}
return InvokeC(GV("JSON", ref _ic352[130]), "stringify", ref _mc353[55], o_309);
return default;
}, 0, "ui", false), Fn((V _self378, int _argc379, V what_385, V i_386, V _a383, V _a384, V[] _rest380) => {
MC[] _mc392 = _mc;
V sh_387 = default;
V s2_388 = default;
V r2_389 = default;
V hud_390 = default;
V all_391 = default;
if (SEqS(what_385, "play")) {
sh_387 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_387) ? InvokeC(sh_387, "querySelector", ref _mc392[56], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_385, "iback")) {
return Call(q_24, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_385, "back")) {
return Call(q_24, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_385, "opt")) {
s2_388 = Call(q_24, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_388) ? InvokeC(s2_388, "querySelectorAll", ref _mc392[57], ((V)(".yg-opt"))) : Arr()), i_386) is var _t393 && Truthy(_t393) ? _t393 : V.Null);
}
if (SEqS(what_385, "res")) {
r2_389 = Call(q_24, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_389) ? InvokeC(r2_389, "querySelectorAll", ref _mc392[58], ((V)(".yg-btn"))) : Arr()), i_386) is var _t394 && Truthy(_t394) ? _t394 : V.Null);
}
if (SEqS(what_385, "btn")) {
hud_390 = Call(q_24, V.Undef, ((V)(".yg-hud")));
all_391 = (Truthy(hud_390) ? InvokeC(hud_390, "querySelectorAll", ref _mc392[59], ((V)("button"))) : Arr());
return (GetK(all_391, i_386) is var _t395 && Truthy(_t395) ? _t395 : V.Null);
}
if (SEqS(what_385, "pad")) {
return (GetK(Call(padBtns_27, V.Undef), i_386) is var _t396 && Truthy(_t396) ? _t396 : V.Null);
}
if (SEqS(what_385, "art")) {
return Call(q_24, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false), Fn((V _self397, int _argc398, V el_404, V _a401, V _a402, V _a403, V[] _rest399) => {
MC[] _mc405 = _mc;
if (Truthy(el_404)) {
InvokeC(el_404, "dispatchEvent", ref _mc405[60], Call(ev_25, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false), Fn((V _self406, int _argc407, V el_413, V _a410, V _a411, V _a412, V[] _rest408) => {
MC[] _mc414 = _mc;
if (Truthy(el_413)) {
InvokeC(el_413, "dispatchEvent", ref _mc414[61], Call(ev_25, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false), Fn((V _self415, int _argc416, V type_422, V x_423, V y_424, V _a421, V[] _rest417) => {
MC[] _mc427 = _mc;
IC[] _ic426 = _ic;
V inp_425 = default;
inp_425 = Call(q_24, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_425))) {
return default;
}
SetC(inp_425, "__rect", Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0D)), GetC(Call(Y_21, V.Undef), "W", ref _ic426[131]), GetC(Call(Y_21, V.Undef), "H", ref _ic426[132])), ref _ic426[133]);
InvokeC(inp_425, "dispatchEvent", ref _mc427[62], Call(ev_25, V.Undef, type_422, x_423, y_424));
return default;
}, 3, "pointer", false), Fn((V _self428, int _argc429, V _a431, V _a432, V _a433, V _a434, V[] _rest430) => {
V s_435 = default;
s_435 = sfx_13;
sfx_13 = Arr();
return s_435;
return default;
}, 0, "sfx", false), Fn((V _self436, int _argc437, V _a439, V _a440, V _a441, V _a442, V[] _rest438) => {
MC[] _mc444 = _mc;
IC[] _ic443 = _ic;
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic443[134]), "getItem", ref _mc444[63], ((V)("yardgames.v1")));
} catch (System.Exception _ex445) {
V e_446 = default;
e_446 = Caught(_ex445);
return V.Null;
}
return default;
}, 0, "saved", false), Fn((V _self447, int _argc448, V json_454, V _a451, V _a452, V _a453, V[] _rest449) => {
MC[] _mc456 = _mc;
IC[] _ic455 = _ic;
try {
LOCKS_16 = (InvokeC(GV("JSON", ref _ic455[135]), "parse", ref _mc456[64], json_454) is var _t457 && Truthy(_t457) ? _t457 : NewObj(0).V);
} catch (System.Exception _ex458) {
V e_459 = default;
e_459 = Caught(_ex458);
LOCKS_16 = NewObj(0).V;
}
return default;
}, 1, "locks", false), Fn((V _self460, int _argc461, V json_467, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc469 = _mc;
IC[] _ic468 = _ic;
try {
LENS_18 = (InvokeC(GV("JSON", ref _ic468[136]), "parse", ref _mc469[65], json_467) is var _t470 && Truthy(_t470) ? _t470 : NewObj(0).V);
} catch (System.Exception _ex471) {
V e_472 = default;
e_472 = Caught(_ex471);
LENS_18 = NewObj(0).V;
}
return default;
}, 1, "lens", false), Fn((V _self473, int _argc474, V i_480, V _a477, V _a478, V _a479, V[] _rest475) => {
IC[] _ic482 = _ic;
V ln_481 = default;
ln_481 = (cur_17 is var _t483 && !Truthy(_t483) ? _t483 : GetK(LENS_18, GetC(cur_17, "id", ref _ic482[137])));
if (Truthy((((!(Truthy(ln_481)) || !(Truthy(GetK(ln_481, i_480)))) ? V.True : V.False) is var _t484 && Truthy(_t484) ? _t484 : GetC(GetK(ln_481, i_480), "lock", ref _ic482[138])))) {
return (false ? V.True : V.False);
}
lenI_19 = i_480;
SetC(cur_17, "_len", GetC(GetK(ln_481, i_480), "len", ref _ic482[139]), ref _ic482[140]);
return (true ? V.True : V.False);
return default;
}, 1, "len", false)), ref _ic151[141]);
SetC(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic151[142]) is var _t485 && Truthy(_t485) ? _t485 : NewObj(0).V), ref _ic151[143]);
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
