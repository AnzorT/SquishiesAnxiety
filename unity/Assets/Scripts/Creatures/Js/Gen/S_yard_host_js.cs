// yard-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("yg-intro", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("yg-show", "");

        static readonly IC[] _ic = new IC[144];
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
V qc_18 = default;
V under_19 = default;
V q_20 = default;
V ev_21 = default;
V txt_22 = default;
V cls_23 = default;
V hook_24 = default;
V pc_25 = default;
Y_17 = Fn((V _self26, int _argc27, V _a29, V _a30, V _a31, V _a32, V[] _rest28) => {
return GetC(G_8, "YardGames", ref _ic[0]);
return default;
}, 0, "Y", false);
under_19 = Fn((V _self33, int _argc34, V e_40, V _a37, V _a38, V _a39, V[] _rest35) => {
V p_41 = default;
{
p_41 = e_40;
while (true) {
if (!(Truthy(p_41))) break;
if (SEq(p_41, root_10)) {
return (true ? V.True : V.False);
}
p_41 = GetC(p_41, "parentNode", ref _ic[1]);
}
}
return (false ? V.True : V.False);
return default;
}, 1, "under", false);
q_20 = Fn((V _self43, int _argc44, V sel_50, V _a47, V _a48, V _a49, V[] _rest45) => {
V one_51 = default;
V e_52 = default;
if (!(Truthy(root_10))) {
return V.Null;
}
one_51 = InvokeC(NewRegExp(RX0, "^\\.[\\w-]+$", ""), "test", ref _ic[2], sel_50);
e_52 = (Truthy(one_51) ? GetK(qc_18, sel_50) : V.Null);
if (Truthy(((e_52 is var _t53 && !Truthy(_t53) ? _t53 : Call(under_19, V.Undef, e_52)) is var _t54 && !Truthy(_t54) ? _t54 : InvokeC(GetC(e_52, "classList", ref _ic[4]), "contains", ref _ic[5], InvokeC(sel_50, "slice", ref _ic[3], ((V)(1D))))))) {
return e_52;
}
e_52 = InvokeC(root_10, "querySelector", ref _ic[6], sel_50);
if (Truthy(one_51)) {
SetK(qc_18, sel_50, e_52);
}
return e_52;
return default;
}, 1, "q", false);
ev_21 = Fn((V _self55, int _argc56, V type_62, V x_63, V y_64, V _a61, V[] _rest57) => {
return NewObj(7).Put("type", type_62).Put("clientX", (x_63 is var _t65 && Truthy(_t65) ? _t65 : ((V)(0D)))).Put("clientY", (y_64 is var _t66 && Truthy(_t66) ? _t66 : ((V)(0D)))).Put("pointerId", ((V)(1D))).Put("button", ((V)(0D))).Put("preventDefault", f0_16).Put("stopPropagation", f0_16).V;
return default;
}, 3, "ev", false);
txt_22 = Fn((V _self67, int _argc68, V el_74, V _a71, V _a72, V _a73, V[] _rest69) => {
return (Truthy(el_74) ? GetC(el_74, "textContent", ref _ic[7]) : ((V)("")));
return default;
}, 1, "txt", false);
cls_23 = Fn((V _self75, int _argc76, V el_82, V c_83, V _a80, V _a81, V[] _rest77) => {
return (!(!(Truthy(((el_82 is var _t84 && !Truthy(_t84) ? _t84 : GetC(el_82, "classList", ref _ic[8])) is var _t85 && !Truthy(_t85) ? _t85 : InvokeC(GetC(el_82, "classList", ref _ic[9]), "contains", ref _ic[10], c_83))))) ? V.True : V.False);
return default;
}, 2, "cls", false);
hook_24 = Fn((V _self86, int _argc87, V _a89, V _a90, V _a91, V _a92, V[] _rest88) => {
V y_93 = default;
y_93 = Call(Y_17, V.Undef);
if (Truthy(((!(Truthy(y_93)) ? V.True : V.False) is var _t94 && Truthy(_t94) ? _t94 : hooked_14))) {
return default;
}
hooked_14 = (true ? V.True : V.False);
InvokeC(Object_keys(GetC(y_93, "SFX", ref _ic[13])), "forEach", ref _ic[14], Fn((V _self95, int _argc96, V k_102, V _a99, V _a100, V _a101, V[] _rest97) => {
SetK(GetC(y_93, "SFX", ref _ic[12]), k_102, Fn((V _self103, int _argc104, V _a106, V _a107, V _a108, V _a109, V[] _rest105) => {
InvokeC(sfx_13, "push", ref _ic[11], k_102);
return default;
}, 0, "", false));
return default;
}, 1, "", false));
return default;
}, 0, "hook", false);
pc_25 = Fn((V _self110, int _argc111, V v_117, V _a114, V _a115, V _a116, V[] _rest112) => {
V n_118 = default;
n_118 = ((V)(ParseFloat(v_117)));
return (double.IsNaN(ToNum(n_118)) ? ((V)(0D)) : n_118);
return default;
}, 1, "pc", false);
try {
s0_9 = (GetC(G_8, "__readFile", ref _ic[15]) is var _t119 && !Truthy(_t119) ? _t119 : InvokeC(G_8, "__readFile", ref _ic[16], ((V)("local/yardgames.v1"))));
if (Truthy(s0_9)) {
InvokeC(GetC(G_8, "localStorage", ref _ic[17]), "setItem", ref _ic[18], ((V)("yardgames.v1")), s0_9);
}
} catch (System.Exception _ex120) {
V e_121 = default;
e_121 = Caught(_ex120);

}
root_10 = V.Null;
app_11 = V.Null;
closed_12 = (true ? V.True : V.False);
sfx_13 = Arr();
hooked_14 = (false ? V.True : V.False);
tid_15 = ((V)(0D));
f0_16 = Fn((V _self122, int _argc123, V _a125, V _a126, V _a127, V _a128, V[] _rest124) => {

return default;
}, 0, "", false);
qc_18 = NewObj(0).V;
Set(G_8, "__yard", NewObj(12).Put("open", Fn((V _self129, int _argc130, V id_136, V key_137, V _a134, V _a135, V[] _rest131) => {
V y_138 = default;
V g_139 = default;
V SQ_140 = default;
V c_141 = default;
V picks_142 = default;
V i_143 = default;
V hub0_144 = default;
Call(hook_24, V.Undef);
y_138 = Call(Y_17, V.Undef);
if ((!(Truthy(y_138)) || !(Truthy(GetC(y_138, "mount", ref _ic[19]))))) {
return (false ? V.True : V.False);
}
g_139 = GetIdx(InvokeC(GetC(y_138, "GAMES", ref _ic[21]), "filter", ref _ic[22], Fn((V _self145, int _argc146, V x_152, V _a149, V _a150, V _a151, V[] _rest147) => {
return (SEq(GetC(x_152, "id", ref _ic[20]), id_136) ? V.True : V.False);
return default;
}, 1, "", false)), 0D);
if (!(Truthy(g_139))) {
return (false ? V.True : V.False);
}
if (!(Truthy(root_10))) {
root_10 = InvokeC(G("document"), "createElement", ref _ic[23], ((V)("div")));
Set(root_10, "className", ((V)("sq-yard-host")));
InvokeC(GetC(G("document"), "body", ref _ic[24]), "appendChild", ref _ic[25], root_10);
}
sfx_13 = Arr();
app_11 = InvokeC(y_138, "mount", ref _ic[26], root_10);
SQ_140 = GetC(G_8, "SquishSquad", ref _ic[27]);
c_141 = (Truthy((SQ_140 is var _t162 && !Truthy(_t162) ? _t162 : GetC(SQ_140, "ROSTER", ref _ic[31]))) ? GetIdx(InvokeC(GetC(SQ_140, "ROSTER", ref _ic[29]), "filter", ref _ic[30], Fn((V _self153, int _argc154, V x_160, V _a157, V _a158, V _a159, V[] _rest155) => {
return (x_160 is var _t161 && !Truthy(_t161) ? _t161 : (SEq(GetC(x_160, "key", ref _ic[28]), key_137) ? V.True : V.False));
return default;
}, 1, "", false)), 0D) : V.Null);
if (Truthy(c_141)) {
picks_142 = InvokeC(root_10, "querySelectorAll", ref _ic[32], ((V)(".yg-pick")));
{
i_143 = ((V)(0D));
while (true) {
if (!(Lt(i_143, GetC(picks_142, "length", ref _ic[33])))) break;
if (SEq(GetC(GetK(picks_142, i_143), "title", ref _ic[34]), GetC(c_141, "name", ref _ic[35]))) {
InvokeC(GetK(picks_142, i_143), "dispatchEvent", ref _ic[36], Call(ev_21, V.Undef, ((V)("click"))));
break;
}
PostInc(ref i_143, 1D);
}
}
}
hub0_144 = GetC(app_11, "hub", ref _ic[37]);
Set(app_11, "hub", Fn((V _self164, int _argc165, V _a167, V _a168, V _a169, V _a170, V[] _rest166) => {
Call(hub0_144, V.Undef);
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "", false));
closed_12 = (false ? V.True : V.False);
InvokeC(app_11, "play", ref _ic[38], g_139);
return (true ? V.True : V.False);
return default;
}, 2, "open", false)).Put("close", Fn((V _self171, int _argc172, V _a174, V _a175, V _a176, V _a177, V[] _rest173) => {
if (Truthy((app_11 is var _t178 && !Truthy(_t178) ? _t178 : (!(Truthy(closed_12)) ? V.True : V.False)))) {
try {
InvokeC(app_11, "hub", ref _ic[39]);
} catch (System.Exception _ex179) {
V e_180 = default;
e_180 = Caught(_ex179);

}
}
closed_12 = (true ? V.True : V.False);
return default;
}, 0, "close", false)).Put("closed", Fn((V _self181, int _argc182, V _a184, V _a185, V _a186, V _a187, V[] _rest183) => {
return closed_12;
return default;
}, 0, "closed", false)).Put("stage", Fn((V _self188, int _argc189, V _a191, V _a192, V _a193, V _a194, V[] _rest190) => {
V st_195 = default;
st_195 = Call(q_20, V.Undef, ((V)(".yg-stage")));
return (Truthy(st_195) ? GetC(st_195, "childNodes", ref _ic[40]) : Arr());
return default;
}, 0, "stage", false)).Put("box", Fn((V _self196, int _argc197, V h_203, V _a200, V _a201, V _a202, V[] _rest198) => {
V s_204 = default;
V m_205 = default;
V o_206 = default;
s_204 = GetC(h_203, "style", ref _ic[41]);
m_205 = InvokeC(NewRegExp(RX1, "rotate\\(([-\\d.e]+)deg\\)", ""), "exec", ref _ic[43], (GetC(s_204, "transform", ref _ic[42]) is var _t207 && Truthy(_t207) ? _t207 : ((V)(""))));
o_206 = InvokeC((GetC(s_204, "transformOrigin", ref _ic[44]) is var _t208 && Truthy(_t208) ? _t208 : ((V)("50% 93%"))), "split", ref _ic[45], ((V)(" ")));
return Arr(Call(pc_25, V.Undef, GetC(s_204, "left", ref _ic[46])), Call(pc_25, V.Undef, GetC(s_204, "top", ref _ic[47])), Call(pc_25, V.Undef, GetC(s_204, "width", ref _ic[48])), Call(pc_25, V.Undef, GetC(s_204, "height", ref _ic[49])), ((V)((Truthy(m_205) ? ToNum(GetIdx(m_205, 1D)) : 0D))), Call(pc_25, V.Undef, GetIdx(o_206, 0D)), Call(pc_25, V.Undef, GetIdx(o_206, 1D)), (((V)(ToNum(GetC(s_204, "zIndex", ref _ic[50])))) is var _t209 && Truthy(_t209) ? _t209 : ((V)(0D))), ((V)((SEqS(GetC(s_204, "visibility", ref _ic[51]), "hidden") ? 1D : 0D))), ((V)((SEqS(GetC(s_204, "display", ref _ic[52]), "none") ? 1D : 0D))));
return default;
}, 1, "box", false)).Put("ui", Fn((V _self210, int _argc211, V _a213, V _a214, V _a215, V _a216, V[] _rest212) => {
V y_217 = default;
V o_218 = default;
V ov_219 = default;
V oc_220 = default;
V tm_221 = default;
V hud_222 = default;
V i_223 = default;
V e_224 = default;
V spans_225 = default;
V kids_226 = default;
V j_227 = default;
V bs_228 = default;
V btns_229 = default;
V b_230 = default;
V ic_231 = default;
V bl_232 = default;
V tl_233 = default;
V t_234 = default;
V te_235 = default;
V sh_236 = default;
V how_237 = default;
V li_238 = default;
V opts_239 = default;
V ob_240 = default;
V k_241 = default;
V p_242 = default;
V rc_243 = default;
V st_244 = default;
V bt_245 = default;
V labels_246 = default;
V r_247 = default;
V te2_248 = default;
V svgT_249 = default;
y_217 = Call(Y_17, V.Undef);
o_218 = NewObj(2).Put("W", GetC(y_217, "W", ref _ic[53])).Put("H", GetC(y_217, "H", ref _ic[54])).V;
ov_219 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_220 = (Truthy(ov_219) ? GetC(ov_219, "className", ref _ic[55]) : ((V)("")));
Set(o_218, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX3, "yg-show", ""), "test", ref _ic[58], oc_220)) ? (Truthy(InvokeC(NewRegExp(RX2, "yg-intro", ""), "test", ref _ic[57], oc_220)) ? "intro" : (Truthy(InvokeC(ov_219, "querySelector", ref _ic[56], ((V)(".yg-res")))) ? "result" : "card")) : "play"))));
tm_221 = Call(q_20, V.Undef, ((V)(".yg-time")));
Set(o_218, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))));
Set(o_218, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))));
Set(o_218, "time", (Truthy((tm_221 is var _t250 && !Truthy(_t250) ? _t250 : (!SEqS(GetC(GetC(tm_221, "style", ref _ic[59]), "display", ref _ic[60]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_221) : ((V)(""))));
Set(o_218, "hurry", Call(cls_23, V.Undef, tm_221, ((V)("yg-hurry"))));
Set(o_218, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))));
Set(o_218, "extra", Arr());
hud_222 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_222)) {
{
i_223 = ((V)(0D));
while (true) {
if (!(Lt(i_223, GetC(GetC(hud_222, "childNodes", ref _ic[61]), "length", ref _ic[62])))) break;
e_224 = GetK(GetC(hud_222, "childNodes", ref _ic[63]), i_223);
if (Truthy((((!(Truthy(GetC(e_224, "classList", ref _ic[64]))) ? V.True : V.False) is var _t252 && Truthy(_t252) ? _t252 : Call(cls_23, V.Undef, e_224, ((V)("yg-top")))) is var _t253 && Truthy(_t253) ? _t253 : Call(cls_23, V.Undef, e_224, ((V)("yg-hint")))))) {
goto _cont251;
}
if (Truthy(Call(cls_23, V.Undef, e_224, ((V)("yg-pill"))))) {
spans_225 = Arr();
kids_226 = GetC(e_224, "childNodes", ref _ic[65]);
{
j_227 = ((V)(0D));
while (true) {
if (!(Lt(j_227, GetC(kids_226, "length", ref _ic[66])))) break;
if (SEqN(GetC(GetK(kids_226, j_227), "nodeType", ref _ic[67]), 1D)) {
InvokeC(spans_225, "push", ref _ic[71], Arr(GetC(GetK(kids_226, j_227), "textContent", ref _ic[68]), (GetC(GetC(GetK(kids_226, j_227), "style", ref _ic[69]), "color", ref _ic[70]) is var _t255 && Truthy(_t255) ? _t255 : ((V)("")))));
}
PostInc(ref j_227, 1D);
}
}
InvokeC(GetC(o_218, "extra", ref _ic[75]), "push", ref _ic[76], NewObj(4).Put("kind", ((V)("pill"))).Put("css", GetC(GetC(e_224, "style", ref _ic[72]), "cssText", ref _ic[73])).Put("text", GetC(e_224, "textContent", ref _ic[74])).Put("spans", spans_225).V);
} else {
bs_228 = Arr();
btns_229 = InvokeC(e_224, "querySelectorAll", ref _ic[77], ((V)("button")));
{
b_230 = ((V)(0D));
while (true) {
if (!(Lt(b_230, GetC(btns_229, "length", ref _ic[78])))) break;
ic_231 = InvokeC(GetK(btns_229, b_230), "querySelector", ref _ic[79], ((V)("svg")));
bl_232 = GetIdx(GetC(GetK(btns_229, b_230), "childNodes", ref _ic[80]), (ToNum(GetC(GetC(GetK(btns_229, b_230), "childNodes", ref _ic[81]), "length", ref _ic[82])) - 1D));
InvokeC(bs_228, "push", ref _ic[89], NewObj(4).Put("label", (Truthy(bl_232) ? GetC(bl_232, "textContent", ref _ic[83]) : ((V)("")))).Put("color", GetC(GetC(GetK(btns_229, b_230), "style", ref _ic[84]), "color", ref _ic[85])).Put("css", GetC(GetC(GetK(btns_229, b_230), "style", ref _ic[86]), "cssText", ref _ic[87])).Put("icon", (Truthy(ic_231) ? GetC(ic_231, "outerHTML", ref _ic[88]) : ((V)("")))).V);
PostInc(ref b_230, 1D);
}
}
InvokeC(GetC(o_218, "extra", ref _ic[92]), "push", ref _ic[93], NewObj(3).Put("kind", ((V)("buttons"))).Put("css", GetC(GetC(e_224, "style", ref _ic[90]), "cssText", ref _ic[91])).Put("buttons", bs_228).V);
}
_cont251: ;
PostInc(ref i_223, 1D);
}
}
}
Set(o_218, "toasts", Arr());
tl_233 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_233)) {
{
t_234 = ((V)(0D));
while (true) {
if (!(Lt(t_234, GetC(GetC(tl_233, "childNodes", ref _ic[94]), "length", ref _ic[95])))) break;
te_235 = GetK(GetC(tl_233, "childNodes", ref _ic[96]), t_234);
if (!(Truthy(GetC(te_235, "__tid", ref _ic[97])))) {
Set(te_235, "__tid", ((V)(PreInc(ref tid_15, 1D))));
}
InvokeC(GetC(o_218, "toasts", ref _ic[106]), "push", ref _ic[107], NewObj(6).Put("id", GetC(te_235, "__tid", ref _ic[98])).Put("text", GetC(te_235, "textContent", ref _ic[99])).Put("x", Call(pc_25, V.Undef, GetC(GetC(te_235, "style", ref _ic[100]), "left", ref _ic[101]))).Put("y", Call(pc_25, V.Undef, GetC(GetC(te_235, "style", ref _ic[102]), "top", ref _ic[103]))).Put("col", (GetC(GetC(te_235, "style", ref _ic[104]), "color", ref _ic[105]) is var _t258 && Truthy(_t258) ? _t258 : ((V)("#ffffff")))).Put("big", Call(cls_23, V.Undef, te_235, ((V)("yg-big")))).V);
PostInc(ref t_234, 1D);
}
}
}
if (SEqS(GetC(o_218, "phase", ref _ic[108]), "intro")) {
sh_236 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_237 = Arr();
li_238 = (Truthy(sh_236) ? InvokeC(sh_236, "querySelectorAll", ref _ic[109], ((V)(".yg-how li"))) : Arr());
opts_239 = Arr();
ob_240 = (Truthy(sh_236) ? InvokeC(sh_236, "querySelectorAll", ref _ic[110], ((V)(".yg-opt"))) : Arr());
{
k_241 = ((V)(0D));
while (true) {
if (!(Lt(k_241, GetC(li_238, "length", ref _ic[111])))) break;
InvokeC(how_237, "push", ref _ic[113], GetC(GetK(li_238, k_241), "textContent", ref _ic[112]));
PostInc(ref k_241, 1D);
}
}
{
p_242 = ((V)(0D));
while (true) {
if (!(Lt(p_242, GetC(ob_240, "length", ref _ic[114])))) break;
InvokeC(opts_239, "push", ref _ic[116], NewObj(2).Put("label", GetC(GetK(ob_240, p_242), "textContent", ref _ic[115])).Put("on", Call(cls_23, V.Undef, GetK(ob_240, p_242), ((V)("on")))).V);
PostInc(ref p_242, 1D);
}
}
Set(o_218, "intro", NewObj(4).Put("how", how_237).Put("opts", opts_239).Put("best", Call(txt_22, V.Undef, (Truthy(sh_236) ? InvokeC(sh_236, "querySelector", ref _ic[117], ((V)(".yg-best"))) : V.Null))).Put("color", (Truthy(GetC(GetC(ov_219, "style", ref _ic[120]), "getPropertyValue", ref _ic[121])) ? InvokeC(GetC(ov_219, "style", ref _ic[118]), "getPropertyValue", ref _ic[119], ((V)("--gc"))) : ((V)("")))).V);
} else {
if (SEqS(GetC(o_218, "phase", ref _ic[122]), "result")) {
rc_243 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_244 = (Truthy(rc_243) ? GetC(InvokeC(rc_243, "querySelectorAll", ref _ic[123], ((V)(".yg-star.on"))), "length", ref _ic[124]) : ((V)(0D)));
bt_245 = (Truthy(rc_243) ? InvokeC(rc_243, "querySelectorAll", ref _ic[125], ((V)(".yg-btn"))) : Arr());
labels_246 = Arr();
{
r_247 = ((V)(0D));
while (true) {
if (!(Lt(r_247, GetC(bt_245, "length", ref _ic[126])))) break;
InvokeC(labels_246, "push", ref _ic[128], GetC(GetK(bt_245, r_247), "textContent", ref _ic[127]));
PostInc(ref r_247, 1D);
}
}
te2_248 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_249 = (te2_248 is var _t262 && !Truthy(_t262) ? _t262 : InvokeC(te2_248, "querySelector", ref _ic[129], ((V)("svg"))));
Set(o_218, "result", NewObj(6).Put("title", (Truthy(svgT_249) ? InvokeC(svgT_249, "getAttribute", ref _ic[130], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_248))).Put("stars", st_244).Put("score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score"))))).Put("sub", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub"))))).Put("coins", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins"))))).Put("buttons", labels_246).V);
}
}
return InvokeC(G("JSON"), "stringify", ref _ic[131], o_218);
return default;
}, 0, "ui", false)).Put("el", Fn((V _self263, int _argc264, V what_270, V i_271, V _a268, V _a269, V[] _rest265) => {
V sh_272 = default;
V s2_273 = default;
V r2_274 = default;
V hud_275 = default;
V all_276 = default;
if (SEqS(what_270, "play")) {
sh_272 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_272) ? InvokeC(sh_272, "querySelector", ref _ic[132], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_270, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_270, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_270, "opt")) {
s2_273 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_273) ? InvokeC(s2_273, "querySelectorAll", ref _ic[133], ((V)(".yg-opt"))) : Arr()), i_271) is var _t277 && Truthy(_t277) ? _t277 : V.Null);
}
if (SEqS(what_270, "res")) {
r2_274 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_274) ? InvokeC(r2_274, "querySelectorAll", ref _ic[134], ((V)(".yg-btn"))) : Arr()), i_271) is var _t278 && Truthy(_t278) ? _t278 : V.Null);
}
if (SEqS(what_270, "btn")) {
hud_275 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_276 = (Truthy(hud_275) ? InvokeC(hud_275, "querySelectorAll", ref _ic[135], ((V)("button"))) : Arr());
return (GetK(all_276, i_271) is var _t279 && Truthy(_t279) ? _t279 : V.Null);
}
if (SEqS(what_270, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false)).Put("click", Fn((V _self280, int _argc281, V el_287, V _a284, V _a285, V _a286, V[] _rest282) => {
if (Truthy(el_287)) {
InvokeC(el_287, "dispatchEvent", ref _ic[136], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false)).Put("press", Fn((V _self288, int _argc289, V el_295, V _a292, V _a293, V _a294, V[] _rest290) => {
if (Truthy(el_295)) {
InvokeC(el_295, "dispatchEvent", ref _ic[137], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false)).Put("pointer", Fn((V _self296, int _argc297, V type_303, V x_304, V y_305, V _a302, V[] _rest298) => {
V inp_306 = default;
inp_306 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_306))) {
return default;
}
Set(inp_306, "__rect", NewObj(4).Put("left", ((V)(0D))).Put("top", ((V)(0D))).Put("width", GetC(Call(Y_17, V.Undef), "W", ref _ic[138])).Put("height", GetC(Call(Y_17, V.Undef), "H", ref _ic[139])).V);
InvokeC(inp_306, "dispatchEvent", ref _ic[140], Call(ev_21, V.Undef, type_303, x_304, y_305));
return default;
}, 3, "pointer", false)).Put("sfx", Fn((V _self307, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
V s_314 = default;
s_314 = sfx_13;
sfx_13 = Arr();
return s_314;
return default;
}, 0, "sfx", false)).Put("saved", Fn((V _self315, int _argc316, V _a318, V _a319, V _a320, V _a321, V[] _rest317) => {
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic[141]), "getItem", ref _ic[142], ((V)("yardgames.v1")));
} catch (System.Exception _ex322) {
V e_323 = default;
e_323 = Caught(_ex322);
return V.Null;
}
return default;
}, 0, "saved", false)).V);
Set(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic[143]) is var _t324 && Truthy(_t324) ? _t324 : NewObj(0).V));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
