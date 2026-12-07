// yard-host.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_host_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^\\.[\\w-]+$", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("rotate\\(([-\\d.e]+)deg\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("translateX\\(([-\\d.e]+)%\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("translateY\\(([-\\d.e]+)%\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("scale\\(([-\\d.e]+)\\)", "");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("yg-intro", "");
        static readonly System.Text.RegularExpressions.Regex RX6 = JsRegExp.Compile("yg-show", "");

        static readonly IC[] _ic = new IC[153];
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
Set(G_8, "__yard", NewObj(13).Put("open", Fn((V _self129, int _argc130, V id_136, V key_137, V _a134, V _a135, V[] _rest131) => {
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
}, 1, "box", false)).Put("layer", Fn((V _self210, int _argc211, V el_217, V _a214, V _a215, V _a216, V[] _rest212) => {
V s_218 = default;
V t_219 = default;
V op_220 = default;
V no_221 = default;
V tx_222 = default;
V ty_223 = default;
V sc_224 = default;
V o_225 = default;
s_218 = GetC(el_217, "style", ref _ic[53]);
t_219 = (GetC(s_218, "transform", ref _ic[54]) is var _t226 && Truthy(_t226) ? _t226 : ((V)("")));
op_220 = GetC(s_218, "opacity", ref _ic[55]);
no_221 = ((SEqS(op_220, "") || op_220.IsNullish) ? V.True : V.False);
if (Truthy(((!(Truthy(t_219)) ? V.True : V.False) is var _t227 && !Truthy(_t227) ? _t227 : no_221))) {
return ((V)(0D));
}
tx_222 = InvokeC(NewRegExp(RX2, "translateX\\(([-\\d.e]+)%\\)", ""), "exec", ref _ic[56], t_219);
ty_223 = InvokeC(NewRegExp(RX3, "translateY\\(([-\\d.e]+)%\\)", ""), "exec", ref _ic[57], t_219);
sc_224 = InvokeC(NewRegExp(RX4, "scale\\(([-\\d.e]+)\\)", ""), "exec", ref _ic[58], t_219);
o_225 = InvokeC((GetC(s_218, "transformOrigin", ref _ic[59]) is var _t228 && Truthy(_t228) ? _t228 : ((V)("50% 50%"))), "split", ref _ic[60], ((V)(" ")));
return Arr(((V)((Truthy(tx_222) ? ToNum(GetIdx(tx_222, 1D)) : 0D))), ((V)((Truthy(ty_223) ? ToNum(GetIdx(ty_223, 1D)) : 0D))), ((V)((Truthy(sc_224) ? ToNum(GetIdx(sc_224, 1D)) : 1D))), Call(pc_25, V.Undef, GetIdx(o_225, 0D)), Call(pc_25, V.Undef, (GetIdx(o_225, 1D) is var _t229 && Truthy(_t229) ? _t229 : ((V)("50%")))), ((V)((Truthy(no_221) ? 1D : ToNum(op_220)))));
return default;
}, 1, "layer", false)).Put("ui", Fn((V _self230, int _argc231, V _a233, V _a234, V _a235, V _a236, V[] _rest232) => {
V y_237 = default;
V o_238 = default;
V ov_239 = default;
V oc_240 = default;
V tm_241 = default;
V hud_242 = default;
V i_243 = default;
V e_244 = default;
V spans_245 = default;
V kids_246 = default;
V j_247 = default;
V bs_248 = default;
V btns_249 = default;
V b_250 = default;
V ic_251 = default;
V bl_252 = default;
V tl_253 = default;
V t_254 = default;
V te_255 = default;
V sh_256 = default;
V how_257 = default;
V li_258 = default;
V opts_259 = default;
V ob_260 = default;
V k_261 = default;
V p_262 = default;
V rc_263 = default;
V st_264 = default;
V bt_265 = default;
V labels_266 = default;
V r_267 = default;
V te2_268 = default;
V svgT_269 = default;
y_237 = Call(Y_17, V.Undef);
o_238 = NewObj(2).Put("W", GetC(y_237, "W", ref _ic[61])).Put("H", GetC(y_237, "H", ref _ic[62])).V;
ov_239 = Call(q_20, V.Undef, ((V)(".yg-ov")));
oc_240 = (Truthy(ov_239) ? GetC(ov_239, "className", ref _ic[63]) : ((V)("")));
Set(o_238, "phase", ((V)((Truthy(InvokeC(NewRegExp(RX6, "yg-show", ""), "test", ref _ic[66], oc_240)) ? (Truthy(InvokeC(NewRegExp(RX5, "yg-intro", ""), "test", ref _ic[65], oc_240)) ? "intro" : (Truthy(InvokeC(ov_239, "querySelector", ref _ic[64], ((V)(".yg-res")))) ? "result" : "card")) : "play"))));
tm_241 = Call(q_20, V.Undef, ((V)(".yg-time")));
Set(o_238, "ttl", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-ttl")))));
Set(o_238, "score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-score")))));
Set(o_238, "time", (Truthy((tm_241 is var _t270 && !Truthy(_t270) ? _t270 : (!SEqS(GetC(GetC(tm_241, "style", ref _ic[67]), "display", ref _ic[68]), "none") ? V.True : V.False))) ? Call(txt_22, V.Undef, tm_241) : ((V)(""))));
Set(o_238, "hurry", Call(cls_23, V.Undef, tm_241, ((V)("yg-hurry"))));
Set(o_238, "hint", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-hint")))));
Set(o_238, "extra", Arr());
hud_242 = Call(q_20, V.Undef, ((V)(".yg-hud")));
if (Truthy(hud_242)) {
{
i_243 = ((V)(0D));
while (true) {
if (!(Lt(i_243, GetC(GetC(hud_242, "childNodes", ref _ic[69]), "length", ref _ic[70])))) break;
e_244 = GetK(GetC(hud_242, "childNodes", ref _ic[71]), i_243);
if (Truthy((((!(Truthy(GetC(e_244, "classList", ref _ic[72]))) ? V.True : V.False) is var _t272 && Truthy(_t272) ? _t272 : Call(cls_23, V.Undef, e_244, ((V)("yg-top")))) is var _t273 && Truthy(_t273) ? _t273 : Call(cls_23, V.Undef, e_244, ((V)("yg-hint")))))) {
goto _cont271;
}
if (Truthy(Call(cls_23, V.Undef, e_244, ((V)("yg-pill"))))) {
spans_245 = Arr();
kids_246 = GetC(e_244, "childNodes", ref _ic[73]);
{
j_247 = ((V)(0D));
while (true) {
if (!(Lt(j_247, GetC(kids_246, "length", ref _ic[74])))) break;
if (SEqN(GetC(GetK(kids_246, j_247), "nodeType", ref _ic[75]), 1D)) {
InvokeC(spans_245, "push", ref _ic[79], Arr(GetC(GetK(kids_246, j_247), "textContent", ref _ic[76]), (GetC(GetC(GetK(kids_246, j_247), "style", ref _ic[77]), "color", ref _ic[78]) is var _t275 && Truthy(_t275) ? _t275 : ((V)("")))));
}
PostInc(ref j_247, 1D);
}
}
InvokeC(GetC(o_238, "extra", ref _ic[83]), "push", ref _ic[84], NewObj(4).Put("kind", ((V)("pill"))).Put("css", GetC(GetC(e_244, "style", ref _ic[80]), "cssText", ref _ic[81])).Put("text", GetC(e_244, "textContent", ref _ic[82])).Put("spans", spans_245).V);
} else {
bs_248 = Arr();
btns_249 = InvokeC(e_244, "querySelectorAll", ref _ic[85], ((V)("button")));
{
b_250 = ((V)(0D));
while (true) {
if (!(Lt(b_250, GetC(btns_249, "length", ref _ic[86])))) break;
ic_251 = InvokeC(GetK(btns_249, b_250), "querySelector", ref _ic[87], ((V)("svg")));
bl_252 = GetIdx(GetC(GetK(btns_249, b_250), "childNodes", ref _ic[88]), (ToNum(GetC(GetC(GetK(btns_249, b_250), "childNodes", ref _ic[89]), "length", ref _ic[90])) - 1D));
InvokeC(bs_248, "push", ref _ic[97], NewObj(4).Put("label", (Truthy(bl_252) ? GetC(bl_252, "textContent", ref _ic[91]) : ((V)("")))).Put("color", GetC(GetC(GetK(btns_249, b_250), "style", ref _ic[92]), "color", ref _ic[93])).Put("css", GetC(GetC(GetK(btns_249, b_250), "style", ref _ic[94]), "cssText", ref _ic[95])).Put("icon", (Truthy(ic_251) ? GetC(ic_251, "outerHTML", ref _ic[96]) : ((V)("")))).V);
PostInc(ref b_250, 1D);
}
}
InvokeC(GetC(o_238, "extra", ref _ic[100]), "push", ref _ic[101], NewObj(3).Put("kind", ((V)("buttons"))).Put("css", GetC(GetC(e_244, "style", ref _ic[98]), "cssText", ref _ic[99])).Put("buttons", bs_248).V);
}
_cont271: ;
PostInc(ref i_243, 1D);
}
}
}
Set(o_238, "toasts", Arr());
tl_253 = Call(q_20, V.Undef, ((V)(".yg-toasts")));
if (Truthy(tl_253)) {
{
t_254 = ((V)(0D));
while (true) {
if (!(Lt(t_254, GetC(GetC(tl_253, "childNodes", ref _ic[102]), "length", ref _ic[103])))) break;
te_255 = GetK(GetC(tl_253, "childNodes", ref _ic[104]), t_254);
if (!(Truthy(GetC(te_255, "__tid", ref _ic[105])))) {
Set(te_255, "__tid", ((V)(PreInc(ref tid_15, 1D))));
}
InvokeC(GetC(o_238, "toasts", ref _ic[114]), "push", ref _ic[115], NewObj(6).Put("id", GetC(te_255, "__tid", ref _ic[106])).Put("text", GetC(te_255, "textContent", ref _ic[107])).Put("x", Call(pc_25, V.Undef, GetC(GetC(te_255, "style", ref _ic[108]), "left", ref _ic[109]))).Put("y", Call(pc_25, V.Undef, GetC(GetC(te_255, "style", ref _ic[110]), "top", ref _ic[111]))).Put("col", (GetC(GetC(te_255, "style", ref _ic[112]), "color", ref _ic[113]) is var _t278 && Truthy(_t278) ? _t278 : ((V)("#ffffff")))).Put("big", Call(cls_23, V.Undef, te_255, ((V)("yg-big")))).V);
PostInc(ref t_254, 1D);
}
}
}
if (SEqS(GetC(o_238, "phase", ref _ic[116]), "intro")) {
sh_256 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
how_257 = Arr();
li_258 = (Truthy(sh_256) ? InvokeC(sh_256, "querySelectorAll", ref _ic[117], ((V)(".yg-how li"))) : Arr());
opts_259 = Arr();
ob_260 = (Truthy(sh_256) ? InvokeC(sh_256, "querySelectorAll", ref _ic[118], ((V)(".yg-opt"))) : Arr());
{
k_261 = ((V)(0D));
while (true) {
if (!(Lt(k_261, GetC(li_258, "length", ref _ic[119])))) break;
InvokeC(how_257, "push", ref _ic[121], GetC(GetK(li_258, k_261), "textContent", ref _ic[120]));
PostInc(ref k_261, 1D);
}
}
{
p_262 = ((V)(0D));
while (true) {
if (!(Lt(p_262, GetC(ob_260, "length", ref _ic[122])))) break;
InvokeC(opts_259, "push", ref _ic[124], NewObj(2).Put("label", GetC(GetK(ob_260, p_262), "textContent", ref _ic[123])).Put("on", Call(cls_23, V.Undef, GetK(ob_260, p_262), ((V)("on")))).V);
PostInc(ref p_262, 1D);
}
}
Set(o_238, "intro", NewObj(4).Put("how", how_257).Put("opts", opts_259).Put("best", Call(txt_22, V.Undef, (Truthy(sh_256) ? InvokeC(sh_256, "querySelector", ref _ic[125], ((V)(".yg-best"))) : V.Null))).Put("color", (Truthy(GetC(GetC(ov_239, "style", ref _ic[128]), "getPropertyValue", ref _ic[129])) ? InvokeC(GetC(ov_239, "style", ref _ic[126]), "getPropertyValue", ref _ic[127], ((V)("--gc"))) : ((V)("")))).V);
} else {
if (SEqS(GetC(o_238, "phase", ref _ic[130]), "result")) {
rc_263 = Call(q_20, V.Undef, ((V)(".yg-res")));
st_264 = (Truthy(rc_263) ? (Truthy(InvokeC(rc_263, "querySelector", ref _ic[133], ((V)(".yg-stars")))) ? GetC(InvokeC(rc_263, "querySelectorAll", ref _ic[131], ((V)(".yg-star.on"))), "length", ref _ic[132]) : ((V)((-1D)))) : ((V)(0D)));
bt_265 = (Truthy(rc_263) ? InvokeC(rc_263, "querySelectorAll", ref _ic[134], ((V)(".yg-btn"))) : Arr());
labels_266 = Arr();
{
r_267 = ((V)(0D));
while (true) {
if (!(Lt(r_267, GetC(bt_265, "length", ref _ic[135])))) break;
InvokeC(labels_266, "push", ref _ic[137], GetC(GetK(bt_265, r_267), "textContent", ref _ic[136]));
PostInc(ref r_267, 1D);
}
}
te2_268 = Call(q_20, V.Undef, ((V)(".yg-res-t")));
svgT_269 = (te2_268 is var _t282 && !Truthy(_t282) ? _t282 : InvokeC(te2_268, "querySelector", ref _ic[138], ((V)("svg"))));
Set(o_238, "result", NewObj(6).Put("title", (Truthy(svgT_269) ? InvokeC(svgT_269, "getAttribute", ref _ic[139], ((V)("aria-label"))) : Call(txt_22, V.Undef, te2_268))).Put("stars", st_264).Put("score", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-score"))))).Put("sub", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-sub"))))).Put("coins", Call(txt_22, V.Undef, Call(q_20, V.Undef, ((V)(".yg-res-coins"))))).Put("buttons", labels_266).V);
}
}
return InvokeC(G("JSON"), "stringify", ref _ic[140], o_238);
return default;
}, 0, "ui", false)).Put("el", Fn((V _self283, int _argc284, V what_290, V i_291, V _a288, V _a289, V[] _rest285) => {
V sh_292 = default;
V s2_293 = default;
V r2_294 = default;
V hud_295 = default;
V all_296 = default;
if (SEqS(what_290, "play")) {
sh_292 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (Truthy(sh_292) ? InvokeC(sh_292, "querySelector", ref _ic[141], ((V)(".yg-go"))) : V.Null);
}
if (SEqS(what_290, "iback")) {
return Call(q_20, V.Undef, ((V)(".yg-iback")));
}
if (SEqS(what_290, "back")) {
return Call(q_20, V.Undef, ((V)(".yg-back")));
}
if (SEqS(what_290, "opt")) {
s2_293 = Call(q_20, V.Undef, ((V)(".yg-isheet")));
return (GetK((Truthy(s2_293) ? InvokeC(s2_293, "querySelectorAll", ref _ic[142], ((V)(".yg-opt"))) : Arr()), i_291) is var _t297 && Truthy(_t297) ? _t297 : V.Null);
}
if (SEqS(what_290, "res")) {
r2_294 = Call(q_20, V.Undef, ((V)(".yg-res")));
return (GetK((Truthy(r2_294) ? InvokeC(r2_294, "querySelectorAll", ref _ic[143], ((V)(".yg-btn"))) : Arr()), i_291) is var _t298 && Truthy(_t298) ? _t298 : V.Null);
}
if (SEqS(what_290, "btn")) {
hud_295 = Call(q_20, V.Undef, ((V)(".yg-hud")));
all_296 = (Truthy(hud_295) ? InvokeC(hud_295, "querySelectorAll", ref _ic[144], ((V)("button"))) : Arr());
return (GetK(all_296, i_291) is var _t299 && Truthy(_t299) ? _t299 : V.Null);
}
if (SEqS(what_290, "art")) {
return Call(q_20, V.Undef, ((V)(".yg-iart")));
}
return V.Null;
return default;
}, 2, "el", false)).Put("click", Fn((V _self300, int _argc301, V el_307, V _a304, V _a305, V _a306, V[] _rest302) => {
if (Truthy(el_307)) {
InvokeC(el_307, "dispatchEvent", ref _ic[145], Call(ev_21, V.Undef, ((V)("click"))));
}
return default;
}, 1, "click", false)).Put("press", Fn((V _self308, int _argc309, V el_315, V _a312, V _a313, V _a314, V[] _rest310) => {
if (Truthy(el_315)) {
InvokeC(el_315, "dispatchEvent", ref _ic[146], Call(ev_21, V.Undef, ((V)("pointerdown"))));
}
return default;
}, 1, "press", false)).Put("pointer", Fn((V _self316, int _argc317, V type_323, V x_324, V y_325, V _a322, V[] _rest318) => {
V inp_326 = default;
inp_326 = Call(q_20, V.Undef, ((V)(".yg-input")));
if (!(Truthy(inp_326))) {
return default;
}
Set(inp_326, "__rect", NewObj(4).Put("left", ((V)(0D))).Put("top", ((V)(0D))).Put("width", GetC(Call(Y_17, V.Undef), "W", ref _ic[147])).Put("height", GetC(Call(Y_17, V.Undef), "H", ref _ic[148])).V);
InvokeC(inp_326, "dispatchEvent", ref _ic[149], Call(ev_21, V.Undef, type_323, x_324, y_325));
return default;
}, 3, "pointer", false)).Put("sfx", Fn((V _self327, int _argc328, V _a330, V _a331, V _a332, V _a333, V[] _rest329) => {
V s_334 = default;
s_334 = sfx_13;
sfx_13 = Arr();
return s_334;
return default;
}, 0, "sfx", false)).Put("saved", Fn((V _self335, int _argc336, V _a338, V _a339, V _a340, V _a341, V[] _rest337) => {
try {
return InvokeC(GetC(G_8, "localStorage", ref _ic[150]), "getItem", ref _ic[151], ((V)("yardgames.v1")));
} catch (System.Exception _ex342) {
V e_343 = default;
e_343 = Caught(_ex342);
return V.Null;
}
return default;
}, 0, "saved", false)).V);
Set(G_8, "SquishApp", (GetC(G_8, "SquishApp", ref _ic[152]) is var _t344 && Truthy(_t344) ? _t344 : NewObj(0).V));
return default;
}, 1, "", false), V.Undef, (!string.Equals(GTypeof("globalThis"), "undefined") ? G("globalThis") : GlobalV));
        }
    }
}
