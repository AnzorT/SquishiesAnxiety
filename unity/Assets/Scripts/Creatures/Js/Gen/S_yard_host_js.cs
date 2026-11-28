// yard-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("yg-intro", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("yg-show", "");

        static readonly IC[] _ic = new IC[136];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V G_8, V _a5, V _a6, V _a7, V[] _rest3) => {
V s0_9 = default;
V root_10 = default;
V app_11 = default;
V closed_12 = default;
V sfx_13 = default;
V hooked_14 = default;
V tid_15 = default;
V f0_16 = default;
V Y_17 = default;
V q_18 = default;
V ev_19 = default;
V txt_20 = default;
V cls_21 = default;
V hook_22 = default;
V pc_23 = default;
Y_17 = Fn((V _self24, int _argc25, V _a27, V _a28, V _a29, V _a30, V[] _rest26) => {
return GetC(G_8, "YardGames", ref _ic[0]);
return default;
}, 0, "Y", false);
q_18 = Fn((V _self31, int _argc32, V sel_38, V _a35, V _a36, V _a37, V[] _rest33) => {
return (Truthy(root_10) ? InvokeC(root_10, "querySelector", ref _ic[1], sel_38) : V.Null);
return default;
}, 1, "q", false);
ev_19 = Fn((V _self39, int _argc40, V type_46, V x_47, V y_48, V _a45, V[] _rest41) => {
return NewObj(7).Put("type", type_46).Put("clientX", (x_47 is var _t49 && Truthy(_t49) ? _t49 : ((V)(0D)))).Put("clientY", (y_48 is var _t50 && Truthy(_t50) ? _t50 : ((V)(0D)))).Put("pointerId", ((V)(1D))).Put("button", ((V)(0D))).Put("preventDefault", f0_16).Put("stopPropagation", f0_16).V;
return default;
}, 3, "ev", false);
txt_20 = Fn((V _self51, int _argc52, V el_58, V _a55, V _a56, V _a57, V[] _rest53) => {
return (Truthy(el_58) ? GetC(el_58, "textContent", ref _ic[2]) : ((V)("")));
return default;
}, 1, "txt", false);
cls_21 = Fn((V _self59, int _argc60, V el_66, V c_67, V _a64, V _a65, V[] _rest61) => {
return (!(!(Truthy(((el_66 is var _t68 && !Truthy(_t68) ? _t68 : GetC(el_66, "classList", ref _ic[3])) is var _t69 && !Truthy(_t69) ? _t69 : InvokeC(GetC(el_66, "classList", ref _ic[4]), "contains", ref _ic[5], c_67))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_22 = Fn((V _self70, int _argc71, V _a73, V _a74, V _a75, V _a76, V[] _rest72) => {
V y_77 = default;
y_77 = Call(Y_17, V.Undef);
if (Truthy(((!(Truthy(y_77)) ? V.True : V.False) is var _t78 && Truthy(_t78) ? _t78 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_77, "SFX", ref _ic[8])), "forEach", ref _ic[9], Fn((V _self79, int _argc80, V k_86, V _a83, V _a84, V _a85, V[] _rest81) => {
SetK(GetC(y_77, "SFX", ref _ic[7]), k_86, Fn((V _self87, int _argc88, V _a90, V _a91, V _a92, V _a93, V[] _rest89) => {
InvokeC(sfx_13, "push", ref _ic[6], k_86);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_23 = Fn((V _self94, int _argc95, V v_101, V _a98, V _a99, V _a100, V[] _rest96) => {
V n_102 = default;
n_102 = ((V)(ParseFloat(v_101)));
return (double.IsNaN(ToNum(n_102)) ? ((V)(0D)) : n_102);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic[10]) is var _t103 && !Truthy(_t103) ? _t103 : InvokeC(G_8, "__readFile", ref _ic[11], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic[12]), "setItem", ref _ic[13], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex104) {
V e_105 = default;
e_105 = Caught(_ex104);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
f0_16 = Fn((V _self106, int _argc107, V _a109, V _a110, V _a111, V _a112, V[] _rest108) => {

return default;
}, 0, "", false);
Set(G_8, "__yard", NewObj(12).Put("open", Fn((V _self113, int _argc114, V id_120, V key_121, V _a118, V _a119, V[] _rest115) => {
V y_122 = default;
V g_123 = default;
V SQ_124 = default;
V c_125 = default;
V picks_126 = default;
V i_127 = default;
V hub0_128 = default;
Call(hook_22, V.Undef);
y_122 = Call(Y_17, V.Undef);
if ((!(Truthy(y_122)) || !(Truthy(GetC(y_122, "mount", ref _ic[14]))))) {
return (false ? V.True : V.False);
}
g_123 = GetIdx(InvokeC(GetC(y_122, "GAMES", ref _ic[16]), "filter", ref _ic[17], Fn((V _self129, int _argc130, V x_136, V _a133, V _a134, V _a135, V[] _rest131) => {
return (SEq(GetC(x_136, "id", ref _ic[15]), id_120) ? V.True : V.False);
return default;
}, 1, "", false)), 0D);
if (!(Truthy(g_123))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(G("document"), "createElement", ref _ic[18], ((V)("div")));
Set(root_10, "className", ((V)("sq-yard-host")));
InvokeC(GetC(G("document"), "body", ref _ic[19]), "appendChild", ref _ic[20], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_122, "mount", ref _ic[21], root_10);
SQ_124 = GetC(G_8, "SquishSquad", ref _ic[22]);
c_125 = (Truthy((SQ_124 is var _t146 && !Truthy(_t146) ? _t146 : GetC(SQ_124, "ROSTER", ref _ic[26]))) ? GetIdx(InvokeC(GetC(SQ_124, "ROSTER", ref _ic[24]), "filter", ref _ic[25], Fn((V _self137, int _argc138, V x_144, V _a141, V _a142, V _a143, V[] _rest139) => {
return (x_144 is var _t145 && !Truthy(_t145) ? _t145 : (SEq(GetC(x_144, "key", ref _ic[23]), key_121) ? V.True : V.False));
return default;
}, 1, "", false)), 0D) : V.Null);
if (Truthy(c_125)) {
picks_126 = InvokeC(root_10, "querySelectorAll", ref _ic[27], ((V)(".yg-pick")));
{
i_127 = ((V)(0D));
while (true) {
if (!(Lt(i_127, GetC(picks_126, "length", ref _ic[28])))) break;
if (SEq(GetC(GetK(picks_126, i_127), "title", ref _ic[29]), GetC(c_125, "name", ref _ic[30]))) {
InvokeC(GetK(picks_126, i_127), "dispatchEvent", ref _ic[31], Call(ev_19, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_127, 1D);
}
}
}
hub0_128 = GetC(app_11, "hub", ref _ic[32]);
Set(app_11, "hub", Fn((V _self148, int _argc149, V _a151, V _a152, V _a153, V _a154, V[] _rest150) => {
Call(hub0_128, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false));
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _ic[33], g_123);
return (true ? V.True : V.False);
return default;
}, 2, "open", false)).Put("close", Fn((V _self155, int _argc156, V _a158, V _a159, V _a160, V _a161, V[] _rest157) => {
if (Truthy((app_11 is var _t162 && !Truthy(_t162) ? _t162 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _ic[34]);
} catch (System.Exception _ex163) {
V e_164 = default;
e_164 = Caught(_ex163);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false)).Put("closed", Fn((V _self165, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
return closed_12;
return default;
}, 0, "closed", false)).Put("stage", Fn((V _self172, int _argc173, V _a175, V _a176, V _a177, V _a178, V[] _rest174) => {
V st_179 = default;
st_179 = Call(q_18, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_179) ? GetC(st_179, "childNodes", ref _ic[35]) : Arr());
return default;
}, 0, "stage", false)).Put("box", Fn((V _self180, int _argc181, V h_187, V _a184, V _a185, V _a186, V[] _rest182) => {
V s_188 = default;
V m_189 = default;
V o_190 = default;
s_188 = GetC(h_187, "style", ref _ic[36]);
m_189 = InvokeC(NewRegExp(RX0, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _ic[38], (GetC(s_188, "transform", ref _ic[37]) is var _t191 && Truthy(_t191) ? _t191 : ((V)(""))));
o_190 = InvokeC((GetC(s_188, "transformOrigin", ref _ic[39]) is var _t192 && Truthy(_t192) ? _t192 : ((V)("50% 93%"))), "split", ref _ic[40], ((V)(" ")));
return Arr(Call(pc_23, V.Undef, GetC(s_188, "left", ref _ic[41])), Call(pc_23, V.Undef, GetC(s_188, "top", ref _ic[42])), Call(pc_23, V.Undef, GetC(s_188, "width", ref _ic[43])), Call(pc_23, V.Undef, GetC(s_188, "height", ref _ic[44])), ((V)((Truthy(m_189) ? ToNum(GetIdx(m_189, 1D)) : 0D))), Call(pc_23, V.Undef, GetIdx(o_190, 0D)), Call(pc_23, V.Undef, GetIdx(o_190, 1D)), (((V)(ToNum(GetC(s_188, "zIndex", ref _ic[45])))) is var _t193 && Truthy(_t193) ? _t193 : ((V)(0D))), ((V)((SEqS(GetC(s_188, "visibility", ref _ic[46]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_188, "display", ref _ic[47]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false)).Put("ui", Fn((V _self194, int _argc195, V _a197, V _a198, V _a199, V _a200, V[] _rest196) => {
V y_201 = default;
V o_202 = default;
V ov_203 = default;
V oc_204 = default;
V tm_205 = default;
V hud_206 = default;
V i_207 = default;
V e_208 = default;
V spans_209 = default;
V kids_210 = default;
V j_211 = default;
V bs_212 = default;
V btns_213 = default;
V b_214 = default;
V ic_215 = default;
V bl_216 = default;
V tl_217 = default;
V t_218 = default;
V te_219 = default;
V how_220 = default;
V li_221 = default;
V opts_222 = default;
V ob_223 = default;
V k_224 = default;
V p_225 = default;
V st_226 = default;
V bt_227 = default;
V labels_228 = default;
V r_229 = default;
V te2_230 = default;
V svgT_231 = default;
y_201 = Call(Y_17, V.Undef);
o_202 = NewObj(2).Put("W", GetC(y_201, "W", ref _ic[48])).Put("H", GetC(y_201, "H", ref _ic[49])).V;
ov_203 = Call(q_18, V.Undef, ((V)(".yg-ov")));
oc_204 = (Truthy(ov_203) ? GetC(ov_203, "className", ref _ic[50]) : ((V)("")));
Set(o_202, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX2, "yg-show", ""), "test", ref _ic[52], oc_204)) ? (Truthy(InvokeC(NewRegExp(RX1, "yg-intro", ""), "test", ref _ic[51], oc_204)) ? "intro" : (Truthy(Call(q_18, V.Undef, ((V)(".yg-res")))) ? "result" : "card")) : "play"))));
tm_205 = Call(q_18, V.Undef, ((V)(".yg-time")));
Set(o_202, "ttl", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-ttl")))));
Set(o_202, "score", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-score")))));
Set(o_202, "time", (Truthy((tm_205 is var _t232 && !Truthy(_t232) ? _t232 : (!SEqS(GetC(GetC(tm_205, "style", ref _ic[53]), "display", ref _ic[54]), "none") ? V.True : V.False))) ? Call(txt_20, V.Undef, tm_205) : ((V)(""))));
Set(o_202, "hurry", Call(cls_21, V.Undef, tm_205, ((V)("yg-hurry"))));
Set(o_202, "hint", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-hint")))));
Set(o_202, "extra", Arr());
hud_206 = Call(q_18, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_206)) {
{
i_207 = ((V)(0D));
while (true) {
if (!(Lt(i_207, GetC(GetC(hud_206, "childNodes", ref _ic[55]), "length", ref _ic[56])))) break;
e_208 = GetK(GetC(hud_206, "childNodes", ref _ic[57]), i_207);
if (Truthy((((!(Truthy(GetC(e_208, "classList", ref _ic[58]))) ? V.True : V.False) is var _t234 && Truthy(_t234) ? _t234 : Call(cls_21, V.Undef, e_208, ((V)("yg-top")))) is var _t235 && Truthy(_t235) ? _t235 : Call(cls_21, V.Undef, e_208, ((V)("yg-hint")))))) {
goto _cont233;
}
if (Truthy(Call(cls_21, V.Undef, e_208, ((V)("yg-pill"))))) {
spans_209 = Arr();
kids_210 = GetC(e_208, "childNodes", ref _ic[59]);
{
j_211 = ((V)(0D));
while (true) {
if (!(Lt(j_211, GetC(kids_210, "length", ref _ic[60])))) break;
if (SEqN(GetC(GetK(kids_210, j_211), "nodeType", ref _ic[61]), 1D)) {
InvokeC(spans_209, "push", ref _ic[65], Arr(GetC(GetK(kids_210, j_211), "textContent", ref _ic[62]), (GetC(GetC(GetK(kids_210, j_211), "style", ref _ic[63]), "color", ref _ic[64]) is var _t237 && Truthy(_t237) ? _t237 : ((V)("")))));
}
PostInc(ref j_211, 1D);
}
}
InvokeC(GetC(o_202, "extra", ref _ic[69]), "push", ref _ic[70], NewObj(4).Put("kind", ((V)("pill"))).Put("css", GetC(GetC(e_208, "style", ref _ic[66]), "cssText", ref _ic[67])).Put("text", GetC(e_208, "textContent", ref _ic[68])).Put("spans", spans_209).V);
} else {
bs_212 = Arr();
btns_213 = InvokeC(e_208, "querySelectorAll", ref _ic[71], ((V)("button")));
{
b_214 = ((V)(0D));
while (true) {
if (!(Lt(b_214, GetC(btns_213, "length", ref _ic[72])))) break;
ic_215 = InvokeC(GetK(btns_213, b_214), "querySelector", ref _ic[73], ((V)("svg")));
bl_216 = GetIdx(GetC(GetK(btns_213, b_214), "childNodes", ref _ic[74]), (ToNum(GetC(GetC(GetK(btns_213, b_214), "childNodes", ref _ic[75]), "length", ref _ic[76])) - 1D));
InvokeC(bs_212, "push", ref _ic[83], NewObj(4).Put("label", (Truthy(bl_216) ? GetC(bl_216, "textContent", ref _ic[77]) : ((V)("")))).Put("color", GetC(GetC(GetK(btns_213, b_214), "style", ref _ic[78]), "color", ref _ic[79])).Put("css", GetC(GetC(GetK(btns_213, b_214), "style", ref _ic[80]), "cssText", ref _ic[81])).Put("icon", (Truthy(ic_215) ? GetC(ic_215, "outerHTML", ref _ic[82]) : ((V)("")))).V);
PostInc(ref b_214, 1D);
}
}
InvokeC(GetC(o_202, "extra", ref _ic[86]), "push", ref _ic[87], NewObj(3).Put("kind", ((V)("buttons"))).Put("css", GetC(GetC(e_208, "style", ref _ic[84]), "cssText", ref _ic[85])).Put("buttons", bs_212).V);
}
_cont233: ;
PostInc(ref i_207, 1D);
}
}
}
Set(o_202, "toasts", Arr());
tl_217 = Call(q_18, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_217)) {
{
t_218 = ((V)(0D));
while (true) {
if (!(Lt(t_218, GetC(GetC(tl_217, "childNodes", ref _ic[88]), "length", ref _ic[89])))) break;
te_219 = GetK(GetC(tl_217, "childNodes", ref _ic[90]), t_218);
if (!(Truthy(GetC(te_219, "__tid", ref _ic[91])))) {
Set(te_219, "__tid", ((V)(PreInc(ref tid_15, 1D))));
}
InvokeC(GetC(o_202, "toasts", ref _ic[100]), "push", ref _ic[101], NewObj(6).Put("id", GetC(te_219, "__tid", ref _ic[92])).Put("text", GetC(te_219, "textContent", ref _ic[93])).Put("x", Call(pc_23, V.Undef, GetC(GetC(te_219, "style", ref _ic[94]), "left", ref _ic[95]))).Put("y", Call(pc_23, V.Undef, GetC(GetC(te_219, "style", ref _ic[96]), "top", ref _ic[97]))).Put("col", (GetC(GetC(te_219, "style", ref _ic[98]), "color", ref _ic[99]) is var _t240 && Truthy(_t240) ? _t240 : ((V)("#ffffff")))).Put("big", Call(cls_21, V.Undef, te_219, ((V)("yg-big")))).V);
PostInc(ref t_218, 1D);
}
}
}
if (SEqS(GetC(o_202, "phase", ref _ic[102]), "intro")) {
how_220 = Arr();
li_221 = InvokeC(root_10, "querySelectorAll", ref _ic[103], ((V)(".yg-isheet .yg-how li")));
opts_222 = Arr();
ob_223 = InvokeC(root_10, "querySelectorAll", ref _ic[104], ((V)(".yg-isheet .yg-opt")));
{
k_224 = ((V)(0D));
while (true) {
if (!(Lt(k_224, GetC(li_221, "length", ref _ic[105])))) break;
InvokeC(how_220, "push", ref _ic[107], GetC(GetK(li_221, k_224), "textContent", ref _ic[106]));
PostInc(ref k_224, 1D);
}
}
{
p_225 = ((V)(0D));
while (true) {
if (!(Lt(p_225, GetC(ob_223, "length", ref _ic[108])))) break;
InvokeC(opts_222, "push", ref _ic[110], NewObj(2).Put("label", GetC(GetK(ob_223, p_225), "textContent", ref _ic[109])).Put("on", Call(cls_21, V.Undef, GetK(ob_223, p_225), ((V)("on")))).V);
PostInc(ref p_225, 1D);
}
}
Set(o_202, "intro", NewObj(4).Put("how", how_220).Put("opts", opts_222).Put("best", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-isheet .yg-best"))))).Put("color", (Truthy(GetC(GetC(ov_203, "style", ref _ic[113]), "getPropertyValue", ref _ic[114])) ? InvokeC(GetC(ov_203, "style", ref _ic[111]), "getPropertyValue", ref _ic[112], ((V)("--gc"))) : ((V)("")))).V);
} else {
if (SEqS(GetC(o_202, "phase", ref _ic[115]), "result")) {
st_226 = GetC(InvokeC(root_10, "querySelectorAll", ref _ic[116], ((V)(".yg-res .yg-star.on"))), "length", ref _ic[117]);
bt_227 = InvokeC(root_10, "querySelectorAll", ref _ic[118], ((V)(".yg-res .yg-btn")));
labels_228 = Arr();
{
r_229 = ((V)(0D));
while (true) {
if (!(Lt(r_229, GetC(bt_227, "length", ref _ic[119])))) break;
InvokeC(labels_228, "push", ref _ic[121], GetC(GetK(bt_227, r_229), "textContent", ref _ic[120]));
PostInc(ref r_229, 1D);
}
}
te2_230 = Call(q_18, V.Undef, ((V)(".yg-res-t")));
svgT_231 = (te2_230 is var _t244 && !Truthy(_t244) ? _t244 : InvokeC(te2_230, "querySelector", ref _ic[122], ((V)("svg"))));
Set(o_202, "result", NewObj(6).Put("title", (Truthy(svgT_231) ? InvokeC(svgT_231, "getAttribute", ref _ic[123], ((V)("aria-label"))) : Call(txt_20, V.Undef, te2_230))).Put("stars", st_226).Put("score", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-res-score"))))).Put("sub", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-res-sub"))))).Put("coins", Call(txt_20, V.Undef, Call(q_18, V.Undef, ((V)(".yg-res-coins"))))).Put("buttons", labels_228).V);
}
}
return InvokeC(G("JSON"), "stringify", ref _ic[124], o_202);
return default;
}, 0, "ui", false)).Put("el", Fn((V _self245, int _argc246, V what_252, V i_253, V _a250, V _a251, V[] _rest247) => {
V hud_254 = default;
V all_255 = default;
if (SEqS(what_252, "play")) {
return Call(q_18, V.Undef, ((V)(".yg-isheet .yg-go")));
}
if (SEqS(what_252, "iback")) {
return Call(q_18, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_252, "back")) {
return Call(q_18, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_252, "opt")) {
return (GetK((Truthy(root_10) ? InvokeC(root_10, "querySelectorAll", ref _ic[125], ((V)(".yg-isheet .yg-opt"))) : Arr()), i_253) is var _t256 && Truthy(_t256) ? _t256 : V.Null);
}
if (SEqS(what_252, "res")) {
return (GetK((Truthy(root_10) ? InvokeC(root_10, "querySelectorAll", ref _ic[126], ((V)(".yg-res .yg-btn"))) : Arr()), i_253) is var _t257 && Truthy(_t257) ? _t257 : V.Null);
}
if (SEqS(what_252, "btn")) {
hud_254 = Call(q_18, V.Undef, ((V)(".yg-hud")));
all_255 = (Truthy(hud_254) ? InvokeC(hud_254, "querySelectorAll", ref _ic[127], ((V)("button"))) : Arr());
return (GetK(all_255, i_253) is var _t258 && Truthy(_t258) ? _t258 : V.Null);
}
if (SEqS(what_252, "art")) {
return Call(q_18, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false)).Put("click", Fn((V _self259, int _argc260, V el_266, V _a263, V _a264, V _a265, V[] _rest261) => {
if (Truthy(el_266)) {
InvokeC(el_266, "dispatchEvent", ref _ic[128], Call(ev_19, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false)).Put("press", Fn((V _self267, int _argc268, V el_274, V _a271, V _a272, V _a273, V[] _rest269) => {
if (Truthy(el_274)) {
InvokeC(el_274, "dispatchEvent", ref _ic[129], Call(ev_19, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false)).Put("pointer", Fn((V _self275, int _argc276, V type_282, V x_283, V y_284, V _a281, V[] _rest277) => {
V inp_285 = default;
inp_285 = Call(q_18, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_285))) {
return default;
}
Set(inp_285, "__rect", NewObj(4).Put("left", ((V)(0D))).Put("top", ((V)(0D))).Put("width", GetC(Call(Y_17, V.Undef), "W", ref _ic[130])).Put("height", GetC(Call(Y_17, V.Undef), "H", ref _ic[131])).V);
InvokeC(inp_285, "dispatchEvent", ref _ic[132], Call(ev_19, V.Undef, type_282, x_283, y_284));
return default;
}, 3, "pointer", false)).Put("sfx", Fn((V _self286, int _argc287, V _a289, V _a290, V _a291, V _a292, V[] _rest288) => {
V s_293 = default;
s_293 = sfx_13;
sfx_13 = Arr();
return s_293;
return default;
}, 0, "sfx", false)).Put("saved", Fn((V _self294, int _argc295, V _a297, V _a298, V _a299, V _a300, V[] _rest296) => {
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic[133]), "getItem", ref _ic[134], ((V)("yardgames.v1")));
} catch (System.Exception _ex301) {
V e_302 = default;
e_302 = Caught(_ex301);
return V.Null;
}
return default;
}, 0, "saved", false)).V);
Set(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic[135]) is var _t303 && Truthy(_t303) ? _t303 : NewObj(0).V));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
