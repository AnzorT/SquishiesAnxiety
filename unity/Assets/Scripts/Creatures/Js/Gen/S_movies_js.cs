// movies.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movies_js
    {

        // mtof (movies.js:25), called directly
        static double H108(double m_109) { return (440D * Pow(2D, ((m_109 - 69D) / 12D))); }
        // lerp (movies.js:7), called directly
        static double H500(double a_501, double b_502, double u_503) { return (a_501 + ((b_502 - a_501) * u_503)); }
        static readonly IC[] _ic = new IC[311];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V cl_8 = default;
V lerp_9 = default;
V E_10 = default;
V P_11 = default;
V kf_12 = default;
V hop_13 = default;
V el_14 = default;
V art_15 = default;
V actor_16 = default;
V pose_17 = default;
V put_18 = default;
V show_19 = default;
V rnd_20 = default;
V mtof_21 = default;
V kit_22 = default;
V RCH_23 = default;
V RMEL_24 = default;
V rag_25 = default;
V sneak_26 = default;
V look_27 = default;
double FY_28 = 0;
double W_29 = 0;
V CARDS_30 = default;
V SCN_31 = default;
V cakeCaper_32 = default;
V cakeScore_33 = default;
V beatsOf_34 = default;
V list_35 = default;
V record_36 = default;
V def_37 = default;
if (_self1.IsNullish) _self1 = GlobalV;
el_14 = Fn((V _self38, int _argc39, V tag_45, V css_46, V parent_47, V html_48, V[] _rest40) => {
V n_49 = default;
if (_self38.IsNullish) _self38 = GlobalV;
n_49 = InvokeC(G("document"), "createElement", ref _ic[0], tag_45);
if (Truthy(css_46)) {
Set(GetC(n_49, "style", ref _ic[1]), "cssText", css_46);
}
if (!html_48.IsNullish) {
Set(n_49, "innerHTML", html_48);
}
if (Truthy(parent_47)) {
InvokeC(parent_47, "appendChild", ref _ic[2], n_49);
}
return n_49;
return default;
}, 4, "el", false);
actor_16 = Fn((V _self50, int _argc51, V p_57, V k_58, V w_59, V _a56, V[] _rest52) => {
V n_60 = default;
if (_self50.IsNullish) _self50 = GlobalV;
n_60 = Call(el_14, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_59).S("px;height:").V(w_59).S("px;transform-origin:50% 94%;display:none;").End())), p_57);
Set(n_60, "alt", ((V)("")));
Set(n_60, "draggable", (false ? V.True : V.False));
Set(n_60, "_k", k_58);
Set(n_60, "_w", w_59);
Set(n_60, "_v", ((V)("")));
InvokeC(Arr(((V)("front")), ((V)("left")), ((V)("right"))), "forEach", ref _ic[3], Fn((V _arrowThis68, int _argc61, V v_67, V _a64, V _a65, V _a66, V[] _rest62) => {
V i_69 = default;
i_69 = New(G("Image"));
Set(i_69, "src", Call(art_15, V.Undef, k_58, v_67));
return default;
}, 1, "", true));
return n_60;
return default;
}, 3, "actor", false);
pose_17 = Fn((V _self70, int _argc71, V n_77, V s_78, V _a75, V _a76, V[] _rest72) => {
V w_79 = default;
double ra_80 = 0;
double ly_81 = 0;
if (_self70.IsNullish) _self70 = GlobalV;
if (!(Truthy(s_78))) {
if (!SEqS(GetC(GetC(n_77, "style", ref _ic[4]), "display", ref _ic[5]), "none")) {
Set(GetC(n_77, "style", ref _ic[6]), "display", ((V)("none")));
}
return default;
}
if (!SEq(GetC(n_77, "_v", ref _ic[7]), GetC(s_78, "v", ref _ic[8]))) {
Set(n_77, "_v", GetC(s_78, "v", ref _ic[9]));
Set(n_77, "src", Call(art_15, V.Undef, GetC(n_77, "_k", ref _ic[10]), GetC(s_78, "v", ref _ic[11])));
}
w_79 = GetC(n_77, "_w", ref _ic[12]);
ra_80 = ((Min(90D, System.Math.Abs(ToNum((GetC(s_78, "r", ref _ic[13]) is var _t82 && Truthy(_t82) ? _t82 : ((V)(0D)))))) * System.Math.PI) / 180D);
ly_81 = ((Pow(FdLibm.Sin(ra_80), 2D) * ToNum(w_79)) * 0.4);
Set(GetC(n_77, "style", ref _ic[14]), "display", ((V)("block")));
Set(GetC(n_77, "style", ref _ic[25]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(s_78, "x", ref _ic[15])) - (ToNum(w_79) / 2D)))), "toFixed", ref _ic[16], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(s_78, "y", ref _ic[17])) - ly_81) - (ToNum(w_79) * 0.94)))), "toFixed", ref _ic[18], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(s_78, "r", ref _ic[19]) is var _t83 && Truthy(_t83) ? _t83 : ((V)(0D))), "toFixed", ref _ic[20], ((V)(2D)))).S("deg) scale(").V(InvokeC((GetC(s_78, "sx", ref _ic[21]) is var _t84 && Truthy(_t84) ? _t84 : ((V)(1D))), "toFixed", ref _ic[22], ((V)(3D)))).S(",").V(InvokeC((GetC(s_78, "sy", ref _ic[23]) is var _t85 && Truthy(_t85) ? _t85 : ((V)(1D))), "toFixed", ref _ic[24], ((V)(3D)))).S(")").End())));
return default;
}, 2, "pose", false);
kit_22 = Fn((V _self86, int _argc87, V Q_93, V _a90, V _a91, V _a92, V[] _rest88) => {
V I_94 = default;
if (_self86.IsNullish) _self86 = GlobalV;
I_94 = NewObj(10).Put("piano", Fn((V _arrowThis107, int _argc95, V t_101, V m_102, V _a99, V _a100, V[] _rest96) => {
V d_104 = default;
V v_106 = default;
{ V _t103 = _a99; if (_t103.IsUndef) _t103 = ((V)(0.3));
d_104 = _t103; }
{ V _t105 = _a100; if (_t105.IsUndef) _t105 = ((V)(0.1));
v_106 = _t105; }
InvokeC(Q_93, "tone", ref _ic[26], t_101, ((V)(H108(ToNum(m_102)))), d_104, NewObj(3).Put("type", ((V)("triangle"))).Put("vol", v_106).Put("at", ((V)(0.003))).V);
InvokeC(Q_93, "tone", ref _ic[27], t_101, ((V)((H108(ToNum(m_102)) * 1.004))), ((V)((ToNum(d_104) * 0.8))), NewObj(2).Put("vol", ((V)((ToNum(v_106) * 0.55)))).Put("at", ((V)(0.003))).V);
InvokeC(Q_93, "tone", ref _ic[28], t_101, ((V)((H108(ToNum(m_102)) * 2D))), ((V)((ToNum(d_104) * 0.3))), NewObj(2).Put("vol", ((V)((ToNum(v_106) * 0.16)))).Put("at", ((V)(0.002))).V);
return default;
}, 4, "piano", true)).Put("chord", Fn((V _arrowThis122, int _argc110, V t_116, V ms_117, V d_118, V v_119, V[] _rest111) => {
V roll_121 = default;
{ V _t120 = (_argc110 > 4 ? _rest111[0] : V.Undef); if (_t120.IsUndef) _t120 = ((V)(0D));
roll_121 = _t120; }
return InvokeC(ms_117, "forEach", ref _ic[30], Fn((V _arrowThis131, int _argc123, V m_129, V i_130, V _a127, V _a128, V[] _rest124) => {
return InvokeC(I_94, "piano", ref _ic[29], Add(t_116, ((V)((ToNum(i_130) * ToNum(roll_121))))), m_129, d_118, v_119);
}, 2, "", true));
}, 5, "chord", true)).Put("thud", Fn((V _arrowThis141, int _argc132, V t_138, V _a135, V _a136, V _a137, V[] _rest133) => {
V v_140 = default;
{ V _t139 = _a135; if (_t139.IsUndef) _t139 = ((V)(0.45));
v_140 = _t139; }
return InvokeC(Q_93, "tone", ref _ic[31], t_138, ((V)(120D)), ((V)(0.2)), NewObj(4).Put("to", ((V)(48D))).Put("slide", ((V)(0.12))).Put("vol", v_140).Put("at", ((V)(0.002))).V);
}, 2, "thud", true)).Put("tok", Fn((V _arrowThis151, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
V v_150 = default;
{ V _t149 = _a145; if (_t149.IsUndef) _t149 = ((V)(0.14));
v_150 = _t149; }
return InvokeC(Q_93, "tone", ref _ic[32], t_148, ((V)(880D)), ((V)(0.05)), NewObj(5).Put("to", ((V)(600D))).Put("slide", ((V)(0.04))).Put("type", ((V)("triangle"))).Put("vol", v_150).Put("at", ((V)(0.001))).V);
}, 2, "tok", true)).Put("whistle", Fn((V _arrowThis164, int _argc152, V t_158, V f0_159, V f1_160, V d_161, V[] _rest153) => {
V v_163 = default;
{ V _t162 = (_argc152 > 4 ? _rest153[0] : V.Undef); if (_t162.IsUndef) _t162 = ((V)(0.08));
v_163 = _t162; }
return InvokeC(Q_93, "tone", ref _ic[33], t_158, f0_159, d_161, NewObj(4).Put("to", f1_160).Put("slide", d_161).Put("vol", v_163).Put("at", ((V)(0.03))).V);
}, 5, "whistle", true)).Put("splat", Fn((V _arrowThis172, int _argc165, V t_171, V _a168, V _a169, V _a170, V[] _rest166) => {
InvokeC(Q_93, "noise", ref _ic[34], t_171, ((V)(0.35)), NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(2200D))).Put("fTo", ((V)(180D))).Put("vol", ((V)(0.38))).Put("at", ((V)(0.002))).V);
InvokeC(Q_93, "tone", ref _ic[35], t_171, ((V)(170D)), ((V)(0.22)), NewObj(3).Put("to", ((V)(55D))).Put("slide", ((V)(0.18))).Put("vol", ((V)(0.28))).V);
return default;
}, 1, "splat", true)).Put("crash", Fn((V _arrowThis182, int _argc173, V t_179, V _a176, V _a177, V _a178, V[] _rest174) => {
V v_181 = default;
{ V _t180 = _a176; if (_t180.IsUndef) _t180 = ((V)(0.14));
v_181 = _t180; }
return InvokeC(Q_93, "noise", ref _ic[36], t_179, ((V)(1.2)), NewObj(2).Put("f", ((V)(4200D))).Put("vol", v_181).V);
}, 2, "crash", true)).Put("whoosh", Fn((V _arrowThis194, int _argc183, V t_189, V _a186, V _a187, V _a188, V[] _rest184) => {
V d_191 = default;
V v_193 = default;
{ V _t190 = _a186; if (_t190.IsUndef) _t190 = ((V)(0.4));
d_191 = _t190; }
{ V _t192 = _a187; if (_t192.IsUndef) _t192 = ((V)(0.09));
v_193 = _t192; }
return InvokeC(Q_93, "noise", ref _ic[37], t_189, d_191, NewObj(6).Put("ft", ((V)("bandpass"))).Put("f", ((V)(700D))).Put("fTo", ((V)(3200D))).Put("q", ((V)(1.1))).Put("vol", v_193).Put("at", ((V)((ToNum(d_191) * 0.4)))).V);
}, 3, "whoosh", true)).Put("chirp", Fn((V _arrowThis204, int _argc195, V t_201, V _a198, V _a199, V _a200, V[] _rest196) => {
V v_203 = default;
{ V _t202 = _a198; if (_t202.IsUndef) _t202 = ((V)(0.05));
v_203 = _t202; }
return InvokeC(Q_93, "tone", ref _ic[38], t_201, ((V)(2300D)), ((V)(0.09)), NewObj(4).Put("to", ((V)(3300D))).Put("slide", ((V)(0.07))).Put("vol", v_203).Put("at", ((V)(0.004))).V);
}, 2, "chirp", true)).Put("slurp", Fn((V _arrowThis214, int _argc205, V t_211, V _a208, V _a209, V _a210, V[] _rest206) => {
V v_213 = default;
{ V _t212 = _a208; if (_t212.IsUndef) _t212 = ((V)(0.1));
v_213 = _t212; }
return InvokeC(Q_93, "tone", ref _ic[39], t_211, ((V)(420D)), ((V)(0.28)), NewObj(5).Put("to", ((V)(1500D))).Put("slide", ((V)(0.24))).Put("type", ((V)("triangle"))).Put("vol", v_213).Put("at", ((V)(0.01))).V);
}, 2, "slurp", true)).V;
return I_94;
return default;
}, 1, "kit", false);
rag_25 = Fn((V _self215, int _argc216, V I_222, V t0_223, V t1_224, V B_225, V[] _rest217) => {
V v_226 = default;
V bar0_228 = default;
if (_self215.IsNullish) _self215 = GlobalV;
v_226 = (_argc216 > 4 ? _rest217[0] : V.Undef);
{ V _t227 = (_argc216 > 5 ? _rest217[1] : V.Undef); if (_t227.IsUndef) _t227 = ((V)(0D));
bar0_228 = _t227; }
{
V b_229 = default;
V t_230 = default;
b_229 = bar0_228;
t_230 = t0_223;
while (true) {
V t_230_it = t_230;
if (!(LtN(t_230_it, (ToNum(t1_224) - 0.01)))) break;
double k_232 = 0;
V ch_233 = default;
k_232 = (ToNum(b_229) % 8D);
ch_233 = GetIdx(RCH_23, k_232);
{
double j_234 = 0;
j_234 = 0D;
while (true) {
if (!((j_234 < 4D))) break;
V tj_236 = default;
tj_236 = Add(t_230_it, ((V)((j_234 * ToNum(B_225)))));
if (Ge(tj_236, t1_224)) {
break;
}
if (((j_234 % 2D) == 0D)) {
InvokeC(I_222, "piano", ref _ic[40], tj_236, GetIdx(ch_233, (j_234 / 2D)), ((V)((ToNum(B_225) * 0.95))), ((V)((ToNum(v_226) * 1.15))));
} else {
InvokeC(I_222, "chord", ref _ic[41], tj_236, GetIdx(ch_233, 2D), ((V)((ToNum(B_225) * 0.5))), ((V)((ToNum(v_226) * 0.42))));
}
j_234++;
}
}
InvokeC(GetIdx(RMEL_24, k_232), "forEach", ref _ic[43], Fn((V _arrowThis250, int _argc237, V _a239, V _a240, V _a241, V _a242, V[] _rest238) => {
V tm_251 = default;
V o_245 = default;
V m_247 = default;
V d_249 = default;
{ V _t243 = ListOf(_a239);
{ V _t244 = GetIdx(_t243, 0D);
o_245 = _t244; }
{ V _t246 = GetIdx(_t243, 1D);
m_247 = _t246; }
{ V _t248 = GetIdx(_t243, 2D);
d_249 = _t248; }
}
tm_251 = Add(t_230_it, ((V)((ToNum(o_245) * ToNum(B_225)))));
if (Lt(tm_251, t1_224)) {
InvokeC(I_222, "piano", ref _ic[42], tm_251, m_247, ((V)(((ToNum(d_249) * ToNum(B_225)) * 1.15))), ((V)((ToNum(v_226) * 0.85))));
}
return default;
}, 1, "", true));
t_230 = t_230_it;
PostInc(ref b_229, 1D);
t_230 = Add(t_230, ((V)((4D * ToNum(B_225)))));
}
}
return default;
}, 6, "rag", false);
sneak_26 = Fn((V _self252, int _argc253, V I_259, V t0_260, V t1_261, V B_262, V[] _rest254) => {
V W_264 = default;
double i_265 = 0;
V v_263 = default;
if (_self252.IsNullish) _self252 = GlobalV;
v_263 = (_argc253 > 4 ? _rest254[0] : V.Undef);
W_264 = Arr(((V)(45D)), ((V)(48D)), ((V)(52D)), ((V)(51D)), ((V)(50D)), ((V)(49D)), ((V)(48D)), ((V)(47D)));
i_265 = 0D;
{
V t_266 = default;
t_266 = t0_260;
while (true) {
if (!(LtN(t_266, (ToNum(t1_261) - 0.01)))) break;
InvokeC(I_259, "piano", ref _ic[44], t_266, GetIdx(W_264, (i_265 % 8D)), ((V)(0.13)), v_263);
if (NumTruthy((i_265 % 2D))) {
InvokeC(I_259, "piano", ref _ic[45], Add(t_266, ((V)((ToNum(B_262) / 2D)))), Add(GetIdx(W_264, (i_265 % 8D)), ((V)(12D))), ((V)(0.08)), ((V)((ToNum(v_263) * 0.4))));
}
t_266 = Add(t_266, B_262);
i_265++;
}
}
return default;
}, 5, "sneak", false);
look_27 = Fn((V _self268, int _argc269, V tier_275, V st_276, V film_277, V _a274, V[] _rest270) => {
V L_278 = default;
V top_279 = default;
if (_self268.IsNullish) _self268 = GlobalV;
L_278 = NewObj(1).Put("upd", Fn((V _self280, int _argc281, V _a283, V _a284, V _a285, V _a286, V[] _rest282) => {
if (_self280.IsNullish) _self280 = GlobalV;

return default;
}, 0, "upd", false)).V;
top_279 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;pointer-events:none;")), st_276);
if (LeN(tier_275, 1D)) {
V folds_287 = default;
V cv_288 = default;
V cx_289 = default;
V img_290 = default;
V fl_291 = default;
V sc_292 = default;
V hair_293 = default;
V last_294 = default;
V hairT_295 = default;
Set(GetC(film_277, "style", ref _ic[46]), "filter", ((V)("blur(0.35px)")));
folds_287 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:-20px;background:linear-gradient(103deg,rgba(0,0,0,0) 0 14%,rgba(0,0,0,0.13) 18%,rgba(255,255,255,0.07) 22%,rgba(0,0,0,0) 27% 52%,rgba(0,0,0,0.11) 57%,rgba(255,255,255,0.06) 61%,rgba(0,0,0,0) 66% 80%,rgba(0,0,0,0.09) 86%,rgba(0,0,0,0) 92%),linear-gradient(8deg,rgba(0,0,0,0) 0 60%,rgba(0,0,0,0.08) 70%,rgba(0,0,0,0) 78%);")), top_279);
cv_288 = Call(el_14, V.Undef, ((V)("canvas")), ((V)("position:absolute;inset:0;width:100%;height:100%;opacity:0.3;mix-blend-mode:overlay;")), top_279);
Set(cv_288, "width", ((V)(96D)));
Set(cv_288, "height", ((V)(54D)));
cx_289 = InvokeC(cv_288, "getContext", ref _ic[47], ((V)("2d")));
img_290 = InvokeC(cx_289, "createImageData", ref _ic[48], ((V)(96D)), ((V)(54D)));
fl_291 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#000;opacity:0;")), top_279);
sc_292 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[49], Fn((V _arrowThis302, int _argc296, V _a298, V _a299, V _a300, V _a301, V[] _rest297) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:0;width:1px;height:180px;background:rgba(250,240,220,0.55);display:none;")), top_279);
}, 0, "", true));
hair_293 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:250px;top:120px;width:60px;height:60px;display:none;")), top_279, ((V)("<svg viewBox=\"0 0 60 60\" width=\"60\" height=\"60\"><path d=\"M58 58 C40 50 46 30 30 26 S12 18 6 4\" stroke=\"#1a120a\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.7\"></path></svg>")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:radial-gradient(ellipse at 50% 50%,rgba(0,0,0,0) 52%,rgba(0,0,0,0.5) 100%);")), top_279);
last_294 = ((V)(0D));
hairT_295 = ((V)(0D));
Set(L_278, "upd", Fn((V _arrowThis310, int _argc303, V now_309, V _a306, V _a307, V _a308, V[] _rest304) => {
V d_311 = default;
if (((ToNum(now_309) - ToNum(last_294)) < 83D)) {
return default;
}
last_294 = now_309;
d_311 = GetC(img_290, "data", ref _ic[50]);
{
double i_312 = 0;
i_312 = 0D;
while (true) {
if (!(Lt(((V)(i_312)), GetC(d_311, "length", ref _ic[51])))) break;
double g_314 = 0;
g_314 = (ToNum(InvokeC(G("Math"), "random", ref _ic[52])) * 255D);
SetIdx(d_311, i_312, SetIdx(d_311, (i_312 + 1D), SetIdx(d_311, (i_312 + 2D), ((V)(g_314)))));
SetIdx(d_311, (i_312 + 3D), ((V)(255D)));
i_312 = (i_312 + 4D);
}
}
InvokeC(cx_289, "putImageData", ref _ic[53], img_290, ((V)(0D)), ((V)(0D)));
Set(GetC(fl_291, "style", ref _ic[56]), "opacity", InvokeC(((V)((0.03 + (ToNum(InvokeC(G("Math"), "random", ref _ic[54])) * 0.1)))), "toFixed", ref _ic[55], ((V)(3D))));
Set(GetC(film_277, "style", ref _ic[63]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[57])) - 0.5) * 1.4))), "toFixed", ref _ic[58], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[59])) - 0.5) * 1.8))), "toFixed", ref _ic[60], ((V)(2D)))).S("px) rotate(").V(InvokeC(((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[61])) - 0.5) * 0.3))), "toFixed", ref _ic[62], ((V)(2D)))).S("deg)").End())));
Set(GetC(folds_287, "style", ref _ic[66]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(now_309) / 2300D)) * 4D))), "toFixed", ref _ic[64], ((V)(1D)))).S("px,").V(InvokeC(((V)((FdLibm.Sin((ToNum(now_309) / 3100D)) * 2D))), "toFixed", ref _ic[65], ((V)(1D)))).S("px)").End())));
InvokeC(sc_292, "forEach", ref _ic[72], Fn((V _arrowThis322, int _argc315, V s_321, V _a318, V _a319, V _a320, V[] _rest316) => {
V on_323 = default;
on_323 = (LtN(InvokeC(G("Math"), "random", ref _ic[67]), 0.28) ? V.True : V.False);
Set(GetC(s_321, "style", ref _ic[68]), "display", ((V)((Truthy(on_323) ? "block" : "none"))));
if (Truthy(on_323)) {
Set(GetC(s_321, "style", ref _ic[71]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[69])) * 320D))), "toFixed", ref _ic[70], ((V)(0D)))).S("px").End())));
}
return default;
}, 1, "", true));
if (Gt(now_309, hairT_295)) {
hairT_295 = Add(Add(now_309, ((V)(3000D))), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[73])) * 5000D))));
Set(GetC(hair_293, "style", ref _ic[75]), "display", ((V)((LtN(InvokeC(G("Math"), "random", ref _ic[74]), 0.35) ? "block" : "none"))));
}
return default;
}, 1, "", true));
} else {
if (SEqN(tier_275, 2D)) {
V roll_324 = default;
Set(GetC(film_277, "style", ref _ic[76]), "filter", ((V)("saturate(1.25) blur(0.3px)")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:repeating-linear-gradient(0deg,rgba(0,0,0,0.2) 0 1px,rgba(0,0,0,0) 1px 3px);")), top_279);
roll_324 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;width:100%;height:26px;background:linear-gradient(rgba(255,255,255,0),rgba(255,255,255,0.08),rgba(255,255,255,0));")), top_279);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;border-radius:10px;box-shadow:inset 0 0 22px 6px rgba(0,0,0,0.6);")), top_279);
Set(L_278, "upd", Fn((V _arrowThis332, int _argc325, V now_331, V _a328, V _a329, V _a330, V[] _rest326) => {
Set(GetC(roll_324, "style", ref _ic[78]), "top", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(now_331) / 6000D) % 1D) * 230D) - 30D))), "toFixed", ref _ic[77], ((V)(1D)))).S("px").End())));
Set(GetC(film_277, "style", ref _ic[82]), "transform", ((V)((LtN(InvokeC(G("Math"), "random", ref _ic[81]), 0.01) ? JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[79])) - 0.5) * 3D))), "toFixed", ref _ic[80], ((V)(1D)))).S("px)").End() : ""))));
return default;
}, 1, "", true));
} else {
if (SEqN(tier_275, 4D)) {
Set(GetC(film_277, "style", ref _ic[83]), "filter", ((V)("contrast(1.06) saturate(1.1)")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:100%;height:10px;background:#000;")), top_279);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;bottom:0;width:100%;height:10px;background:#000;")), top_279);
} else {
if (GeN(tier_275, 5D)) {
V edge_333 = default;
V sheen_334 = default;
Set(GetC(film_277, "style", ref _ic[84]), "filter", ((V)("contrast(1.04) saturate(1.15) brightness(1.03)")));
edge_333 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), top_279);
sheen_334 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:-20px;width:60px;height:220px;background:linear-gradient(90deg,rgba(255,255,255,0),rgba(255,255,255,0.14),rgba(255,255,255,0));transform:rotate(18deg);")), top_279);
Set(L_278, "upd", Fn((V _arrowThis342, int _argc335, V now_341, V _a338, V _a339, V _a340, V[] _rest336) => {
double h_343 = 0;
h_343 = ((ToNum(now_341) / 20D) % 360D);
Set(GetC(edge_333, "style", ref _ic[87]), "boxShadow", ((V)(JsStrBuf.Begin().S("inset 0 0 12px 2px hsla(").V(InvokeC(((V)(h_343)), "toFixed", ref _ic[85], ((V)(0D)))).S(",90%,70%,0.55),inset 0 0 3px 1px hsla(").V(InvokeC(((V)(((h_343 + 120D) % 360D))), "toFixed", ref _ic[86], ((V)(0D)))).S(",90%,75%,0.6)").End())));
Set(GetC(sheen_334, "style", ref _ic[89]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(now_341) / 5000D) % 1D) * 520D) - 100D))), "toFixed", ref _ic[88], ((V)(0D)))).S("px").End())));
return default;
}, 1, "", true));
}
}
}
}
return L_278;
return default;
}, 3, "look", false);
cakeCaper_32 = Fn((V _self344, int _argc345, V _a347, V _a348, V _a349, V _a350, V[] _rest346) => {
V root_351 = default;
V film_352 = default;
V ld_353 = default;
V ldW_354 = default;
V ldN_355 = default;
V cd_356 = default;
V cdT_357 = default;
V cdI_358 = default;
V sc_359 = default;
V set_360 = default;
V win_361 = default;
V clk_362 = default;
V hM_363 = default;
V hH_364 = default;
V pie_365 = default;
V bulb_366 = default;
V shade_367 = default;
V tsh_368 = default;
V tb_369 = default;
V ck_370 = default;
V flame_371 = default;
V bite1_372 = default;
V bite2_373 = default;
V cksh_374 = default;
V shd_375 = default;
V chef_376 = default;
V fry_377 = default;
V cak_378 = default;
V sil_379 = default;
V peel_380 = default;
V splat_381 = default;
V mark_382 = default;
V hearts_383 = default;
V stars_384 = default;
V dust_385 = default;
V lines_386 = default;
V slices_387 = default;
V burn_388 = default;
V flap_389 = default;
V bar_390 = default;
V walk_391 = default;
V run_392 = default;
V stand_393 = default;
V chefAt_394 = default;
V fryAt_395 = default;
V cakAt_396 = default;
V upd_397 = default;
if (_self344.IsNullish) _self344 = GlobalV;
chefAt_394 = Fn((V _self398, int _argc399, V t_405, V _a402, V _a403, V _a404, V[] _rest400) => {
if (_self398.IsNullish) _self398 = GlobalV;
if ((GeN(t_405, 8.6) && LtN(t_405, 11D))) {
return Call(walk_391, V.Undef, t_405, ((V)(8.6)), ((V)(11D)), ((V)((-40D))), ((V)(122D)), ((V)("right")));
}
if ((GeN(t_405, 11D) && LtN(t_405, 11.6))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(122D)), NewObj(1).Put("r", ((V)(((-5D) * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_405, ((V)(11D)), ((V)(11.6)), GetC(E_10, "lin", ref _ic[90]))))))))).V);
}
if ((GeN(t_405, 11.6) && LtN(t_405, 12.6))) {
V h_406 = default;
h_406 = Add(Call(hop_13, V.Undef, t_405, ((V)(11.7)), ((V)(0.38)), ((V)(8D))), Call(hop_13, V.Undef, t_405, ((V)(12.1)), ((V)(0.38)), ((V)(8D))));
return Call(stand_393, V.Undef, ((V)("front")), ((V)(122D)), NewObj(3).Put("y", ((V)((FY_28 - ToNum(h_406))))).Put("sy", ((V)((1D + (ToNum(h_406) * 0.008))))).Put("sx", ((V)((1D - (ToNum(h_406) * 0.006))))).V);
}
if ((GeN(t_405, 12.6) && LtN(t_405, 14.2))) {
return Call(walk_391, V.Undef, t_405, ((V)(12.6)), ((V)(14.2)), ((V)(122D)), ((V)(360D)), ((V)("right")));
}
if ((GeN(t_405, 23.8) && LtN(t_405, 24.8))) {
return Call(walk_391, V.Undef, t_405, ((V)(23.8)), ((V)(24.8)), ((V)((-40D))), ((V)(112D)), ((V)("right")));
}
if ((GeN(t_405, 24.8) && LtN(t_405, 25.6))) {
return Call(stand_393, V.Undef, ((V)("front")), ((V)(112D)), NewObj(1).Put("r", ((V)((FdLibm.Sin(((ToNum(t_405) - 24.8) * 9D)) * 4D)))).V);
}
if ((GeN(t_405, 25.6) && LtN(t_405, 26.3))) {
return Call(walk_391, V.Undef, t_405, ((V)(25.6)), ((V)(26.3)), ((V)(112D)), ((V)(210D)), ((V)("right")));
}
if ((GeN(t_405, 26.3) && LtN(t_405, 26.8))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(210D)), NewObj(1).Put("r", ((V)((10D * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_405, ((V)(26.35)), ((V)(26.7)), GetC(E_10, "lin", ref _ic[91]))))))))).V);
}
if ((GeN(t_405, 26.8) && LtN(t_405, 27.5))) {
return Call(walk_391, V.Undef, t_405, ((V)(26.8)), ((V)(27.5)), ((V)(210D)), ((V)(190D)), ((V)("left")), ((V)(1.5)));
}
if ((GeN(t_405, 27.5) && LtN(t_405, 28.1))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(190D)), NewObj(1).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_405, ((V)(27.5)), ((V)(0.22)), ((V)(5D)))))))).V);
}
if ((GeN(t_405, 28.1) && LtN(t_405, 28.7))) {
return Call(walk_391, V.Undef, t_405, ((V)(28.1)), ((V)(28.7)), ((V)(190D)), ((V)(172D)), ((V)("left")), ((V)(1.5)));
}
if ((GeN(t_405, 28.7) && LtN(t_405, 29.4))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(172D)), NewObj(1).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_405, ((V)(28.7)), ((V)(0.22)), ((V)(5D)))))))).V);
}
if ((GeN(t_405, 29.4) && LtN(t_405, 30D))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(172D)), NewObj(1).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_405, ((V)(29.5)), ((V)(0.35)), ((V)(10D)))))))).V);
}
if ((GeN(t_405, 31.6) && LtN(t_405, 33.6))) {
return Call(run_392, V.Undef, t_405, ((V)(31.6)), ((V)(33.6)), ((V)(420D)), ((V)((-50D))));
}
if ((GeN(t_405, 33.8) && LtN(t_405, 35.4))) {
return Call(run_392, V.Undef, t_405, ((V)(33.8)), ((V)(35.4)), ((V)((-50D))), ((V)(370D)));
}
if ((GeN(t_405, 35.9) && LtN(t_405, 36.85))) {
return Call(run_392, V.Undef, t_405, ((V)(35.9)), ((V)(36.85)), ((V)(380D)), ((V)(176D)));
}
if ((GeN(t_405, 36.85) && LtN(t_405, 37D))) {
return Call(stand_393, V.Undef, ((V)("left")), ((V)(176D)), NewObj(1).Put("r", ((V)((-8D)))).V);
}
if ((GeN(t_405, 37D) && LtN(t_405, 38.3))) {
double d_407 = 0;
double k_408 = 0;
d_407 = (ToNum(t_405) - 37D);
k_408 = FdLibm.Exp(((-d_407) * 6D));
return Call(stand_393, V.Undef, ((V)("left")), ((V)((176D + (6D * ToNum(Call(P_11, V.Undef, t_405, ((V)(37D)), ((V)(37.15)))))))), NewObj(3).Put("r", ((V)(((14D * FdLibm.Exp(((-d_407) * 3D))) * FdLibm.Cos((d_407 * 9D)))))).Put("sx", ((V)((1D + (0.1 * k_408))))).Put("sy", ((V)((1D - (0.1 * k_408))))).V);
}
if ((GeN(t_405, 38.3) && LtN(t_405, 39.4))) {
return Call(run_392, V.Undef, t_405, ((V)(38.3)), ((V)(39.4)), ((V)(182D)), ((V)(128D)));
}
if ((GeN(t_405, 39.4) && LtN(t_405, 41.8))) {
V r_409 = default;
r_409 = (LtN(t_405, 40.1) ? Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(39.4)), ((V)(0D))), Arr(((V)(39.75)), ((V)(112D))), Arr(((V)(40.1)), ((V)(92D)))), GetC(E_10, "io", ref _ic[92])) : ((V)(((GtN(t_405, 41.2) && LtN(t_405, 41.6)) ? (92D + (FdLibm.Sin(((ToNum(t_405) - 41.2) * 32D)) * 7D)) : 92D))));
return NewObj(4).Put("v", ((V)("left"))).Put("x", ((V)(128D))).Put("y", ((V)(((FY_28 - ToNum(Call(hop_13, V.Undef, t_405, ((V)(39.4)), ((V)(0.7)), ((V)(26D))))) + (GeN(t_405, 40.1) ? 2D : 0D))))).Put("r", r_409).V;
}
if ((GeN(t_405, 41.8) && LtN(t_405, 42.6))) {
return NewObj(4).Put("v", ((V)((LtN(t_405, 42.3) ? "left" : "front")))).Put("x", ((V)(128D))).Put("y", ((V)(FY_28))).Put("r", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(41.8)), ((V)(92D))), Arr(((V)(42.4)), ((V)(0D)))), GetC(E_10, "io", ref _ic[93]))).V;
}
if ((GeN(t_405, 42.6) && LtN(t_405, 45D))) {
double ph_410 = 0;
ph_410 = (ToNum(t_405) * 12D);
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(42.6)), ((V)(128D))), Arr(((V)(43.3)), ((V)(90D))), Arr(((V)(44D)), ((V)(200D))), Arr(((V)(44.6)), ((V)(104D))), Arr(((V)(45D)), ((V)(104D)))), GetC(E_10, "io", ref _ic[94]))).Put("y", ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_410)) * 3D))))).Put("r", ((V)((FdLibm.Sin(ph_410) * 5D)))).V;
}
if ((GeN(t_405, 45D) && LtN(t_405, 46.8))) {
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(45D)), ((V)(104D))), Arr(((V)(45.45)), ((V)(122D)))), GetC(E_10, "out", ref _ic[95]))).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_405, ((V)(45D)), ((V)(0.45)), ((V)(12D)))))))).Put("r", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(45D)), ((V)(0D))), Arr(((V)(45.45)), ((V)(84D)))), GetC(E_10, "in", ref _ic[96]))).V;
}
if ((GeN(t_405, 46.8) && LtN(t_405, 48D))) {
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(46.8)), ((V)(122D))), Arr(((V)(47.2)), ((V)(112D)))))).Put("y", ((V)((FY_28 - (GtN(t_405, 47.2) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_405) - 47.2) * System.Math.PI) / 0.4))) * 7D) : 0D))))).Put("r", Call(kf_12, V.Undef, t_405, Arr(Arr(((V)(46.8)), ((V)(84D))), Arr(((V)(47.2)), ((V)(0D)))), GetC(E_10, "io", ref _ic[97]))).V;
}
if ((GeN(t_405, 50.4) && LtN(t_405, 56.2))) {
double h_411 = 0;
double lf_412 = 0;
h_411 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_405) - 50.4) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_405, 55.2) ? 1D : 0D));
lf_412 = (GeN(t_405, 55.3) ? FdLibm.Sin((ToNum(t_405) * 40D)) : 0D);
return NewObj(5).Put("v", ((V)("front"))).Put("x", ((V)(100D))).Put("y", ((V)((FY_28 - h_411)))).Put("r", ((V)((lf_412 * 3D)))).Put("sy", ((V)((1D + (0.04 * lf_412))))).V;
}
return V.Null;
return default;
}, 1, "chefAt", false);
fryAt_395 = Fn((V _self413, int _argc414, V t_420, V _a417, V _a418, V _a419, V[] _rest415) => {
if (_self413.IsNullish) _self413 = GlobalV;
if ((GeN(t_420, 16.4) && LtN(t_420, 19D))) {
double s_421 = 0;
double k_422 = 0;
double u_423 = 0;
s_421 = ((ToNum(t_420) - 16.4) / 0.52);
k_422 = Min(4D, System.Math.Floor(s_421));
u_423 = Min(1D, (s_421 - k_422));
return NewObj(5).Put("v", ((V)("left"))).Put("x", ((V)((350D - (30.8 * ToNum(Add(((V)(k_422)), InvokeC(E_10, "io", ref _ic[98], ((V)(u_423)))))))))).Put("y", ((V)((FY_28 - (FdLibm.Sin((System.Math.PI * u_423)) * 9D))))).Put("r", ((V)((7D - (FdLibm.Sin((System.Math.PI * u_423)) * 4D))))).Put("sx", ((V)(0.96))).V;
}
if ((GeN(t_420, 19D) && LtN(t_420, 19.9))) {
return Call(stand_393, V.Undef, ((V)((LtN(t_420, 19.35) ? "left" : (LtN(t_420, 19.7) ? "right" : "front")))), ((V)(196D)));
}
if ((GeN(t_420, 19.9) && LtN(t_420, 20.6))) {
return Call(stand_393, V.Undef, ((V)("left")), ((V)((196D - (6D * ToNum(Call(P_11, V.Undef, t_420, ((V)(19.9)), ((V)(20.3)))))))), NewObj(1).Put("r", ((V)((((-16D) * ToNum(Call(P_11, V.Undef, t_420, ((V)(19.9)), ((V)(20.25))))) * (1D - ToNum(Call(P_11, V.Undef, t_420, ((V)(20.45)), ((V)(20.6))))))))).V);
}
if ((GeN(t_420, 20.6) && LtN(t_420, 22.4))) {
double w_424 = 0;
w_424 = (LtN(t_420, 21.8) ? 1D : (1D - ToNum(Call(P_11, V.Undef, t_420, ((V)(21.8)), ((V)(22.2))))));
return Call(stand_393, V.Undef, ((V)("front")), ((V)(190D)), NewObj(3).Put("r", ((V)(((FdLibm.Sin((ToNum(t_420) * 13D)) * 6D) * w_424)))).Put("sx", ((V)((1D + ((0.04 * FdLibm.Sin((ToNum(t_420) * 26D))) * w_424))))).Put("sy", ((V)((1D - ((0.04 * FdLibm.Sin((ToNum(t_420) * 26D))) * w_424))))).V);
}
if ((GeN(t_420, 22.4) && LtN(t_420, 22.9))) {
return Call(stand_393, V.Undef, ((V)("front")), ((V)(190D)), NewObj(1).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_420, ((V)(22.5)), ((V)(0.32)), ((V)(12D)))))))).V);
}
if ((GeN(t_420, 22.9) && LtN(t_420, 23.5))) {
return Call(run_392, V.Undef, t_420, ((V)(22.9)), ((V)(23.5)), ((V)(190D)), ((V)(252D)));
}
if ((GeN(t_420, 23.5) && LtN(t_420, 29.35))) {
V x_425 = default;
V sl_426 = default;
double d_427 = 0;
double tap_428 = 0;
x_425 = Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(23.5)), ((V)(252D))), Arr(((V)(26.8)), ((V)(252D))), Arr(((V)(27.5)), ((V)(240D))), Arr(((V)(28.1)), ((V)(240D))), Arr(((V)(28.7)), ((V)(228D)))));
sl_426 = (((GtN(t_420, 26.8) && LtN(t_420, 27.5)) || (GtN(t_420, 28.1) && LtN(t_420, 28.7))) ? V.True : V.False);
d_427 = (ToNum(t_420) - 26.5);
tap_428 = (((d_427 > 0D) && (d_427 < 0.8)) ? ((FdLibm.Sin((d_427 * 30D)) * 4D) * FdLibm.Exp(((-d_427) * 5D))) : 0D);
return Call(stand_393, V.Undef, ((V)("front")), x_425, NewObj(2).Put("y", ((V)((FY_28 - (Truthy(sl_426) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_420) * 22D))) * 1.5) : 0D))))).Put("r", ((V)(tap_428))).V);
}
if ((GeN(t_420, 29.35) && LtN(t_420, 30D))) {
double d_429 = 0;
double w_430 = 0;
d_429 = (ToNum(t_420) - 29.35);
w_430 = ((d_429 < 0.12) ? (-d_429) : ((0.12 * FdLibm.Exp(((-(d_429 - 0.12)) * 5D))) * FdLibm.Cos(((d_429 - 0.12) * 20D))));
return Call(stand_393, V.Undef, ((V)("front")), ((V)(228D)), NewObj(2).Put("sx", ((V)((1D - (w_430 * 0.8))))).Put("sy", ((V)((1D + w_430)))).V);
}
if ((GeN(t_420, 31.6) && LtN(t_420, 33.2))) {
return Call(run_392, V.Undef, t_420, ((V)(31.6)), ((V)(33.2)), ((V)(290D)), ((V)((-50D))));
}
if ((GeN(t_420, 34.1) && LtN(t_420, 35.7))) {
return Call(run_392, V.Undef, t_420, ((V)(34.1)), ((V)(35.7)), ((V)((-50D))), ((V)(370D)));
}
if ((GeN(t_420, 35.8) && LtN(t_420, 36.4))) {
return Call(run_392, V.Undef, t_420, ((V)(35.8)), ((V)(36.4)), ((V)((-40D))), ((V)(78D)));
}
if ((GeN(t_420, 36.4) && LtN(t_420, 37D))) {
return Call(stand_393, V.Undef, ((V)("right")), ((V)(78D)), NewObj(1).Put("r", (LtN(t_420, 36.6) ? ((V)(0D)) : Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(36.6)), ((V)((-10D)))), Arr(((V)(36.8)), ((V)(12D))), Arr(((V)(37D)), ((V)(0D))))))).V);
}
if ((GeN(t_420, 37D) && LtN(t_420, 38.2))) {
return Call(stand_393, V.Undef, ((V)("front")), ((V)(78D)), NewObj(2).Put("y", ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin((ToNum(t_420) * 16D))) * 3D))))).Put("r", ((V)((FdLibm.Sin((ToNum(t_420) * 16D)) * 4D)))).V);
}
if ((GeN(t_420, 38.2) && LtN(t_420, 39D))) {
return Call(run_392, V.Undef, t_420, ((V)(38.2)), ((V)(39D)), ((V)(78D)), ((V)((-50D))));
}
if ((GeN(t_420, 41.8) && LtN(t_420, 42.6))) {
return Call(run_392, V.Undef, t_420, ((V)(41.8)), ((V)(42.6)), ((V)((-40D))), ((V)(84D)));
}
if ((GeN(t_420, 42.6) && LtN(t_420, 45D))) {
double ph_431 = 0;
ph_431 = ((ToNum(t_420) * 12D) + 1D);
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(42.6)), ((V)(84D))), Arr(((V)(43.3)), ((V)(214D))), Arr(((V)(44D)), ((V)(150D))), Arr(((V)(44.6)), ((V)(232D))), Arr(((V)(45D)), ((V)(232D)))), GetC(E_10, "io", ref _ic[99]))).Put("y", ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_431)) * 3D))))).Put("r", ((V)((FdLibm.Sin(ph_431) * 5D)))).V;
}
if ((GeN(t_420, 45D) && LtN(t_420, 46.8))) {
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(45D)), ((V)(232D))), Arr(((V)(45.45)), ((V)(214D)))), GetC(E_10, "out", ref _ic[100]))).Put("y", ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_420, ((V)(45D)), ((V)(0.45)), ((V)(12D)))))))).Put("r", Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(45D)), ((V)(0D))), Arr(((V)(45.45)), ((V)((-84D))))), GetC(E_10, "in", ref _ic[101]))).V;
}
if ((GeN(t_420, 46.8) && LtN(t_420, 48D))) {
return NewObj(4).Put("v", ((V)("front"))).Put("x", Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(46.8)), ((V)(214D))), Arr(((V)(47.2)), ((V)(220D)))))).Put("y", ((V)((FY_28 - (GtN(t_420, 47.2) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_420) - 47D) * System.Math.PI) / 0.4))) * 7D) : 0D))))).Put("r", Call(kf_12, V.Undef, t_420, Arr(Arr(((V)(46.8)), ((V)((-84D)))), Arr(((V)(47.2)), ((V)(0D)))), GetC(E_10, "io", ref _ic[102]))).V;
}
if ((GeN(t_420, 50.4) && LtN(t_420, 56.2))) {
double h_432 = 0;
if ((GeN(t_420, 54.8) && LtN(t_420, 55.5))) {
return Call(stand_393, V.Undef, ((V)("left")), ((V)((220D - (8D * ToNum(Call(P_11, V.Undef, t_420, ((V)(54.8)), ((V)(55.1)))))))), NewObj(1).Put("r", ((V)((((-18D) * ToNum(Call(P_11, V.Undef, t_420, ((V)(54.8)), ((V)(55.1))))) * (1D - ToNum(Call(P_11, V.Undef, t_420, ((V)(55.35)), ((V)(55.5))))))))).V);
}
h_432 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_420) - 50.2) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_420, 54.8) ? 1D : 0D));
return Call(stand_393, V.Undef, ((V)("front")), ((V)(220D)), NewObj(2).Put("y", ((V)((FY_28 - h_432)))).Put("r", ((V)((GeN(t_420, 55.5) ? (FdLibm.Sin((ToNum(t_420) * 40D)) * 3D) : 0D)))).V);
}
return V.Null;
return default;
}, 1, "fryAt", false);
cakAt_396 = Fn((V _self433, int _argc434, V t_440, V _a437, V _a438, V _a439, V[] _rest435) => {
if (_self433.IsNullish) _self433 = GlobalV;
if ((GeN(t_440, 43.6) && LtN(t_440, 45.2))) {
return Call(walk_391, V.Undef, t_440, ((V)(43.6)), ((V)(45.2)), ((V)(380D)), ((V)(168D)), ((V)("left")));
}
if ((GeN(t_440, 45.2) && LtN(t_440, 48D))) {
double d_441 = 0;
double q_442 = 0;
double h_443 = 0;
d_441 = (ToNum(t_440) - 46.2);
q_442 = ((d_441 > 0D) ? ((0.2 * FdLibm.Exp(((-d_441) * 5D))) * FdLibm.Cos((d_441 * 18D))) : 0D);
h_443 = (GtN(t_440, 46.6) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_440) - 46.6) * System.Math.PI) / 0.4))) * 6D) : 0D);
return Call(stand_393, V.Undef, ((V)("front")), ((V)(168D)), NewObj(3).Put("y", ((V)((FY_28 - h_443)))).Put("sx", ((V)((1D + (q_442 * 0.7))))).Put("sy", ((V)((1D - q_442)))).V);
}
if ((GeN(t_440, 50.4) && LtN(t_440, 56.2))) {
double h_444 = 0;
h_444 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_440) - 50.3) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_440, 55.2) ? 1D : 0D));
return Call(stand_393, V.Undef, ((V)(((GeN(t_440, 55.25) && LtN(t_440, 55.9)) ? "right" : "front"))), ((V)(160D)), NewObj(2).Put("y", ((V)((FY_28 - h_444)))).Put("r", ((V)((GtN(t_440, 55.9) ? (FdLibm.Sin((ToNum(t_440) * 40D)) * 2.5) : 0D)))).V);
}
return V.Null;
return default;
}, 1, "cakAt", false);
upd_397 = Fn((V _self445, int _argc446, V t_452, V _a449, V _a450, V _a451, V[] _rest447) => {
V lead_453 = default;
V ci_454 = default;
V inS_455 = default;
double lit_456 = 0;
if (_self445.IsNullish) _self445 = GlobalV;
lead_453 = ((GeN(t_452, 0D) && LtN(t_452, 3D)) ? V.True : V.False);
ci_454 = InvokeC(CARDS_30, "findIndex", ref _ic[103], Fn((V _arrowThis464, int _argc457, V c_463, V _a460, V _a461, V _a462, V[] _rest458) => {
return ((Ge(t_452, GetIdx(c_463, 0D)) && Lt(t_452, GetIdx(c_463, 1D))) ? V.True : V.False);
}, 1, "", true));
inS_455 = InvokeC(SCN_31, "some", ref _ic[104], Fn((V _arrowThis472, int _argc465, V s_471, V _a468, V _a469, V _a470, V[] _rest466) => {
return ((Ge(t_452, GetIdx(s_471, 0D)) && Lt(t_452, GetIdx(s_471, 1D))) ? V.True : V.False);
}, 1, "", true));
Call(show_19, V.Undef, ld_353, lead_453);
Call(show_19, V.Undef, cd_356, (GeN(ci_454, 0D) ? V.True : V.False));
Call(show_19, V.Undef, sc_359, inS_455);
if (Truthy(lead_453)) {
double n_473 = 0;
double f_474 = 0;
n_473 = (3D - System.Math.Floor(ToNum(t_452)));
f_474 = (ToNum(t_452) % 1D);
Set(ldN_355, "textContent", ((V)(ToStrS(((V)(n_473))))));
Set(GetC(ldW_354, "style", ref _ic[107]), "background", ((V)(JsStrBuf.Begin().S("conic-gradient(rgba(40,30,20,0.38) 0deg ").V(InvokeC(((V)((f_474 * 360D))), "toFixed", ref _ic[105], ((V)(1D)))).S("deg,rgba(0,0,0,0) ").V(InvokeC(((V)((f_474 * 360D))), "toFixed", ref _ic[106], ((V)(1D)))).S("deg)").End())));
Set(GetC(ld_353, "style", ref _ic[108]), "background", ((V)(((f_474 < 0.06) ? "#f6efe0" : "#d8cbb0"))));
}
if (GeN(ci_454, 0D)) {
V C_475 = default;
double o_476 = 0;
C_475 = GetK(CARDS_30, ci_454);
if (!SEq(cdI_358, ci_454)) {
cdI_358 = ci_454;
Set(cdT_357, "innerHTML", GetIdx(C_475, 2D));
}
o_476 = (ToNum(Call(P_11, V.Undef, t_452, GetIdx(C_475, 0D), Add(GetIdx(C_475, 0D), ((V)(0.3))))) * (SEqN(ci_454, (ToNum(GetC(CARDS_30, "length", ref _ic[109])) - 1D)) ? 1D : (1D - ToNum(Call(P_11, V.Undef, t_452, ((V)((ToNum(GetIdx(C_475, 1D)) - 0.25))), GetIdx(C_475, 1D))))));
Set(GetC(cdT_357, "style", ref _ic[111]), "opacity", InvokeC(((V)(o_476)), "toFixed", ref _ic[110], ((V)(3D))));
Set(GetC(cdT_357, "style", ref _ic[115]), "transform", ((V)((SEqN(ci_454, 3D) ? JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_452) * 61D)) * 1.6))), "toFixed", ref _ic[112], ((V)(2D)))).S("px,").V(InvokeC(((V)((FdLibm.Cos((ToNum(t_452) * 53D)) * 1.6))), "toFixed", ref _ic[113], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((1D + (0.15 * FdLibm.Exp(((-(ToNum(t_452) - 30D)) * 6D)))))), "toFixed", ref _ic[114], ((V)(3D)))).S(")").End() : ""))));
}
if (Truthy(inS_455)) {
V ir_477 = default;
double ix_478 = 0;
double iy_479 = 0;
double quake_480 = 0;
V C_481 = default;
V F_482 = default;
V K_483 = default;
double sh_484 = 0;
V S_485 = default;
V L_486 = default;
V M_487 = default;
V R_488 = default;
ir_477 = V.Null;
ix_478 = 160D;
iy_479 = 112D;
if (LtN(t_452, 9.4)) {
ir_477 = ((V)((10D + (ToNum(Call(P_11, V.Undef, t_452, ((V)(8.6)), ((V)(9.4)), GetC(E_10, "in", ref _ic[116]))) * 230D))));
} else {
if ((GeN(t_452, 16.4) && LtN(t_452, 16.9))) {
ir_477 = ((V)((10D + (ToNum(Call(P_11, V.Undef, t_452, ((V)(16.4)), ((V)(16.9)), GetC(E_10, "in", ref _ic[117]))) * 230D))));
} else {
if (GeN(t_452, 55.6)) {
ir_477 = ((V)((230D * (1D - ToNum(Call(P_11, V.Undef, t_452, ((V)(55.6)), ((V)(56.15)), GetC(E_10, "in", ref _ic[118])))))));
ix_478 = 160D;
iy_479 = 118D;
}
}
}
Set(GetC(sc_359, "style", ref _ic[120]), "clipPath", ((V)((ir_477.IsNullish ? "none" : JsStrBuf.Begin().S("circle(").V(InvokeC(ir_477, "toFixed", ref _ic[119], ((V)(1D)))).S("px at ").N(ix_478).S("px ").N(iy_479).S("px)").End()))));
quake_480 = ((GeN(t_452, 40.1) && LtN(t_452, 40.4)) ? ((FdLibm.Sin(((ToNum(t_452) - 40.1) * 70D)) * 2D) * (1D - ((ToNum(t_452) - 40.1) / 0.3))) : ((GeN(t_452, 46.2) && LtN(t_452, 46.5)) ? ((FdLibm.Sin(((ToNum(t_452) - 46.2) * 70D)) * 1.5) * (1D - ((ToNum(t_452) - 46.2) / 0.3))) : 0D));
Set(GetC(set_360, "style", ref _ic[122]), "transform", ((V)((NumTruthy(quake_480) ? JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)(quake_480)), "toFixed", ref _ic[121], ((V)(2D)))).S("px)").End() : ""))));
Set(GetC(hM_363, "style", ref _ic[124]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").V(InvokeC(((V)((ToNum(t_452) * 36D))), "toFixed", ref _ic[123], ((V)(1D)))).S("deg)").End())));
Set(GetC(hH_364, "style", ref _ic[126]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").V(InvokeC(((V)((120D + (ToNum(t_452) * 3D)))), "toFixed", ref _ic[125], ((V)(1D)))).S("deg)").End())));
C_481 = Call(chefAt_394, V.Undef, t_452);
F_482 = Call(fryAt_395, V.Undef, t_452);
K_483 = Call(cakAt_396, V.Undef, t_452);
Call(pose_17, V.Undef, chef_376, C_481);
Call(pose_17, V.Undef, fry_377, F_482);
Call(pose_17, V.Undef, cak_378, K_483);
InvokeC(Arr(C_481, F_482, K_483), "forEach", ref _ic[130], Fn((V _arrowThis497, int _argc489, V s_495, V i_496, V _a493, V _a494, V[] _rest490) => {
double k_498 = 0;
if ((!(Truthy(s_495)) || (System.Math.Abs(ToNum((GetC(s_495, "r", ref _ic[127]) is var _t499 && Truthy(_t499) ? _t499 : ((V)(0D))))) > 60D))) {
Call(show_19, V.Undef, GetK(shd_375, i_496), (false ? V.True : V.False));
return default;
}
k_498 = (1D - (ToNum(Call(cl_8, V.Undef, ((V)(((FY_28 - ToNum(GetC(s_495, "y", ref _ic[128]))) / 40D))))) * 0.5));
Call(put_18, V.Undef, GetK(shd_375, i_496), GetC(s_495, "x", ref _ic[129]), ((V)((FY_28 + 1D))), ((V)(k_498)), ((V)(0D)), ((V)((0.9 * k_498))));
return default;
}, 2, "", true));
sh_484 = ((GeN(t_452, 41.6) && LtN(t_452, 42D)) ? ((FdLibm.Sin(((ToNum(t_452) - 41.6) * 60D)) * 2.5) * (1D - ((ToNum(t_452) - 41.6) / 0.4))) : 0D);
Set(GetC(tb_369, "style", ref _ic[132]), "transform", ((V)((NumTruthy(sh_484) ? JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(sh_484)), "toFixed", ref _ic[131], ((V)(2D)))).S("px)").End() : ""))));
if ((GeN(t_452, 22.4) && LtN(t_452, 23.9))) {
Call(pose_17, V.Undef, sil_379, NewObj(5).Put("v", ((V)("right"))).Put("x", ((V)(H500((-30D), 40D, ToNum(Call(P_11, V.Undef, t_452, ((V)(22.4)), ((V)(23.8)), GetC(E_10, "lin", ref _ic[133]))))))).Put("y", ((V)(150D))).Put("sx", ((V)(H500(1.3, 0.9, ToNum(Call(P_11, V.Undef, t_452, ((V)(22.4)), ((V)(23.8)))))))).Put("sy", ((V)(H500(1.3, 0.9, ToNum(Call(P_11, V.Undef, t_452, ((V)(22.4)), ((V)(23.8)))))))).V);
} else {
Call(pose_17, V.Undef, sil_379, V.Null);
}
S_485 = V.Null;
if (Truthy(((C_481 is var _t504 && !Truthy(_t504) ? _t504 : (GeN(t_452, 8.6) ? V.True : V.False)) is var _t505 && !Truthy(_t505) ? _t505 : (LtN(t_452, 11D) ? V.True : V.False)))) {
S_485 = NewObj(3).Put("x", Add(GetC(C_481, "x", ref _ic[134]), ((V)(3D)))).Put("yb", ((V)((ToNum(GetC(C_481, "y", ref _ic[135])) - 53D)))).Put("r", GetC(C_481, "r", ref _ic[136])).V;
} else {
if ((GeN(t_452, 11D) && LtN(t_452, 11.6))) {
V u_506 = default;
u_506 = Call(P_11, V.Undef, t_452, ((V)(11D)), ((V)(11.6)), GetC(E_10, "io", ref _ic[137]));
S_485 = NewObj(2).Put("x", ((V)(H500(125D, 160D, ToNum(u_506))))).Put("yb", ((V)((H500((FY_28 - 53D), 113D, ToNum(u_506)) - (FdLibm.Sin((System.Math.PI * ToNum(u_506))) * 8D))))).V;
} else {
if ((GeN(t_452, 11.6) && LtN(t_452, 41.6))) {
S_485 = NewObj(2).Put("x", ((V)((160D + sh_484)))).Put("yb", ((V)(113D))).V;
} else {
if ((GeN(t_452, 41.6) && LtN(t_452, 42.7))) {
V u_507 = default;
u_507 = Call(P_11, V.Undef, t_452, ((V)(41.6)), ((V)(42.7)), GetC(E_10, "lin", ref _ic[138]));
S_485 = NewObj(3).Put("x", ((V)((160D + (ToNum(u_507) * 12D))))).Put("yb", ((V)((113D - (ToNum(InvokeC(E_10, "out", ref _ic[139], u_507)) * 200D))))).Put("r", ((V)((ToNum(u_507) * 420D)))).V;
} else {
if (Truthy((((GeN(t_452, 45.4) && LtN(t_452, 46.2)) ? V.True : V.False) is var _t508 && !Truthy(_t508) ? _t508 : K_483))) {
V u_509 = default;
u_509 = Call(P_11, V.Undef, t_452, ((V)(45.4)), ((V)(46.2)), GetC(E_10, "in", ref _ic[140]));
S_485 = NewObj(3).Put("x", GetC(K_483, "x", ref _ic[141])).Put("yb", ((V)(H500((-40D), (ToNum(GetC(K_483, "y", ref _ic[142])) - 47D), ToNum(u_509))))).Put("r", ((V)(((1D - ToNum(u_509)) * 200D)))).V;
} else {
if (Truthy((K_483 is var _t510 && !Truthy(_t510) ? _t510 : (GeN(t_452, 46.2) ? V.True : V.False)))) {
S_485 = NewObj(5).Put("x", GetC(K_483, "x", ref _ic[143])).Put("yb", ((V)((ToNum(GetC(K_483, "y", ref _ic[144])) - (47D * ToNum((GetC(K_483, "sy", ref _ic[145]) is var _t511 && Truthy(_t511) ? _t511 : ((V)(1D))))))))).Put("r", (GetC(K_483, "r", ref _ic[146]) is var _t512 && Truthy(_t512) ? _t512 : ((V)(0D)))).Put("sx", GetC(K_483, "sx", ref _ic[147])).Put("sy", GetC(K_483, "sy", ref _ic[148])).V;
}
}
}
}
}
}
if (Truthy(S_485)) {
Call(show_19, V.Undef, ck_370, (true ? V.True : V.False));
Set(GetC(ck_370, "style", ref _ic[159]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(S_485, "x", ref _ic[149])) - 15D))), "toFixed", ref _ic[150], ((V)(2D)))).S("px,").V(InvokeC(((V)((ToNum(GetC(S_485, "yb", ref _ic[151])) - 30D))), "toFixed", ref _ic[152], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(S_485, "r", ref _ic[153]) is var _t513 && Truthy(_t513) ? _t513 : ((V)(0D))), "toFixed", ref _ic[154], ((V)(1D)))).S("deg) scale(").V(InvokeC((GetC(S_485, "sx", ref _ic[155]) is var _t514 && Truthy(_t514) ? _t514 : ((V)(1D))), "toFixed", ref _ic[156], ((V)(3D)))).S(",").V(InvokeC((GetC(S_485, "sy", ref _ic[157]) is var _t515 && Truthy(_t515) ? _t515 : ((V)(1D))), "toFixed", ref _ic[158], ((V)(3D)))).S(")").End())));
} else {
Call(show_19, V.Undef, ck_370, (false ? V.True : V.False));
}
Call(show_19, V.Undef, bite1_372, (GeN(t_452, 20.3) ? V.True : V.False));
Call(show_19, V.Undef, bite2_373, (GeN(t_452, 55.1) ? V.True : V.False));
if (GeN(t_452, 50.6)) {
Call(show_19, V.Undef, flame_371, (true ? V.True : V.False));
Set(GetC(flame_371, "style", ref _ic[163]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(((V)((0.9 + (0.15 * FdLibm.Sin((ToNum(t_452) * 31D)))))), "toFixed", ref _ic[160], ((V)(3D)))).S(",").V(InvokeC(((V)((0.9 + (0.2 * FdLibm.Sin(((ToNum(t_452) * 23D) + 1D)))))), "toFixed", ref _ic[161], ((V)(3D)))).S(") rotate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_452) * 17D)) * 8D))), "toFixed", ref _ic[162], ((V)(1D)))).S("deg)").End())));
} else {
Call(show_19, V.Undef, flame_371, (false ? V.True : V.False));
}
if ((GeN(t_452, 43.4) && LtN(t_452, 46.2))) {
V k_516 = default;
k_516 = Call(P_11, V.Undef, t_452, ((V)(43.4)), ((V)(46.2)), GetC(E_10, "in", ref _ic[164]));
Call(put_18, V.Undef, cksh_374, Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(43.4)), ((V)(180D))), Arr(((V)(44.2)), ((V)(140D))), Arr(((V)(44.8)), ((V)(176D))), Arr(((V)(45.4)), ((V)(168D)))), GetC(E_10, "io", ref _ic[165])), ((V)((FY_28 + 1D))), ((V)((0.3 + (0.8 * ToNum(k_516))))), ((V)(0D)), ((V)((0.3 + (0.6 * ToNum(k_516))))));
} else {
Call(show_19, V.Undef, cksh_374, (false ? V.True : V.False));
}
L_486 = NewObj(3).Put("x", ((V)(272D))).Put("y", ((V)(87D))).Put("r", ((V)(0D))).V;
if (Truthy(((F_482 is var _t517 && !Truthy(_t517) ? _t517 : (GeN(t_452, 23.5) ? V.True : V.False)) is var _t518 && !Truthy(_t518) ? _t518 : (LtN(t_452, 23.8) ? V.True : V.False)))) {
V u_519 = default;
u_519 = Call(P_11, V.Undef, t_452, ((V)(23.5)), ((V)(23.8)), GetC(E_10, "io", ref _ic[166]));
L_486 = NewObj(3).Put("x", ((V)(H500(272D, ToNum(GetC(F_482, "x", ref _ic[167])), ToNum(u_519))))).Put("y", ((V)((H500(87D, (ToNum(GetC(F_482, "y", ref _ic[168])) - 44D), ToNum(u_519)) - (FdLibm.Sin((System.Math.PI * ToNum(u_519))) * 12D))))).Put("r", ((V)((ToNum(u_519) * (-20D))))).V;
} else {
if (Truthy(((F_482 is var _t520 && !Truthy(_t520) ? _t520 : (GeN(t_452, 23.8) ? V.True : V.False)) is var _t521 && !Truthy(_t521) ? _t521 : (LtN(t_452, 29.45) ? V.True : V.False)))) {
L_486 = NewObj(3).Put("x", ((V)((ToNum(GetC(F_482, "x", ref _ic[169])) - (FdLibm.Sin(((ToNum((GetC(F_482, "r", ref _ic[170]) is var _t522 && Truthy(_t522) ? _t522 : ((V)(0D)))) * System.Math.PI) / 180D)) * 44D))))).Put("y", ((V)((ToNum(GetC(F_482, "y", ref _ic[171])) - (44D * ToNum((GetC(F_482, "sy", ref _ic[172]) is var _t523 && Truthy(_t523) ? _t523 : ((V)(1D))))))))).Put("r", (GetC(F_482, "r", ref _ic[173]) is var _t524 && Truthy(_t524) ? _t524 : ((V)(0D)))).V;
} else {
if ((GeN(t_452, 29.45) && LtN(t_452, 30D))) {
double d_525 = 0;
d_525 = ((ToNum(t_452) - 29.45) / 0.55);
L_486 = NewObj(3).Put("x", ((V)((228D + (d_525 * 50D))))).Put("y", ((V)(((FY_28 - 44D) - (ToNum(InvokeC(E_10, "out", ref _ic[174], ((V)(d_525)))) * 230D))))).Put("r", ((V)((d_525 * 720D)))).V;
}
}
}
Call(put_18, V.Undef, shade_367, GetC(L_486, "x", ref _ic[175]), GetC(L_486, "y", ref _ic[176]), ((V)(1D)), GetC(L_486, "r", ref _ic[177]), ((V)(1D)));
Set(GetC(bulb_366, "style", ref _ic[178]), "boxShadow", ((V)(((GeN(t_452, 23.5) && LtN(t_452, 30D)) ? "0 0 10px 5px rgba(255,248,215,0.9)" : "none"))));
if (LtN(t_452, 36.4)) {
Call(put_18, V.Undef, pie_365, ((V)(60D)), ((V)(79D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
if (Truthy((F_482 is var _t526 && !Truthy(_t526) ? _t526 : (LtN(t_452, 36.6) ? V.True : V.False)))) {
Call(put_18, V.Undef, pie_365, Add(GetC(F_482, "x", ref _ic[179]), ((V)(10D))), ((V)((ToNum(GetC(F_482, "y", ref _ic[180])) - 50D))), ((V)(1D)), ((V)((-10D))), ((V)(1D)));
} else {
if (LtN(t_452, 37D)) {
V u_527 = default;
u_527 = Call(P_11, V.Undef, t_452, ((V)(36.6)), ((V)(37D)), GetC(E_10, "lin", ref _ic[181]));
Call(put_18, V.Undef, pie_365, ((V)(H500(92D, 172D, ToNum(u_527)))), ((V)((H500(112D, 138D, ToNum(u_527)) - (FdLibm.Sin((System.Math.PI * ToNum(u_527))) * 26D)))), ((V)(1D)), ((V)((ToNum(u_527) * 300D))), ((V)(1D)));
} else {
Call(show_19, V.Undef, pie_365, (false ? V.True : V.False));
}
}
}
if (Truthy(((C_481 is var _t528 && !Truthy(_t528) ? _t528 : (GeN(t_452, 37D) ? V.True : V.False)) is var _t529 && !Truthy(_t529) ? _t529 : (LtN(t_452, 38.3) ? V.True : V.False)))) {
Call(put_18, V.Undef, splat_381, ((V)((ToNum(GetC(C_481, "x", ref _ic[182])) - 6D))), ((V)((ToNum(GetC(C_481, "y", ref _ic[183])) - 24D))), Call(P_11, V.Undef, t_452, ((V)(37D)), ((V)(37.1)), GetC(E_10, "back", ref _ic[184])), ((V)(0D)), ((V)((1D - ToNum(Call(P_11, V.Undef, t_452, ((V)(37.9)), ((V)(38.3))))))));
} else {
Call(show_19, V.Undef, splat_381, (false ? V.True : V.False));
}
if ((GeN(t_452, 38.4) && LtN(t_452, 38.75))) {
V u_530 = default;
u_530 = Call(P_11, V.Undef, t_452, ((V)(38.4)), ((V)(38.75)), GetC(E_10, "lin", ref _ic[185]));
Call(put_18, V.Undef, peel_380, ((V)(H500(64D, 128D, ToNum(u_530)))), ((V)((H500(126D, 161D, ToNum(u_530)) - (FdLibm.Sin((System.Math.PI * ToNum(u_530))) * 18D)))), ((V)(1D)), ((V)((ToNum(u_530) * 360D))), ((V)(1D)));
} else {
if ((GeN(t_452, 38.75) && LtN(t_452, 39.4))) {
Call(put_18, V.Undef, peel_380, ((V)(128D)), ((V)(161D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
if ((GeN(t_452, 39.4) && LtN(t_452, 40.1))) {
V u_531 = default;
u_531 = Call(P_11, V.Undef, t_452, ((V)(39.4)), ((V)(40.1)), GetC(E_10, "lin", ref _ic[186]));
Call(put_18, V.Undef, peel_380, ((V)(H500(128D, 60D, ToNum(u_531)))), ((V)((H500(161D, 30D, ToNum(u_531)) + ((ToNum(u_531) * ToNum(u_531)) * 60D)))), ((V)(1D)), ((V)(((-ToNum(u_531)) * 700D))), ((V)(1D)));
} else {
Call(show_19, V.Undef, peel_380, (false ? V.True : V.False));
}
}
}
M_487 = V.Null;
if (Truthy(((F_482 is var _t532 && !Truthy(_t532) ? _t532 : (GeN(t_452, 22.5) ? V.True : V.False)) is var _t533 && !Truthy(_t533) ? _t533 : (LtN(t_452, 23D) ? V.True : V.False)))) {
M_487 = Arr(((V)("!")), Add(GetC(F_482, "x", ref _ic[187]), ((V)(16D))), ((V)((ToNum(GetC(F_482, "y", ref _ic[188])) - 64D))), ((V)((ToNum(t_452) - 22.5))));
} else {
if (Truthy(((C_481 is var _t534 && !Truthy(_t534) ? _t534 : (GeN(t_452, 24.9) ? V.True : V.False)) is var _t535 && !Truthy(_t535) ? _t535 : (LtN(t_452, 26.1) ? V.True : V.False)))) {
M_487 = Arr(((V)("?")), Add(GetC(C_481, "x", ref _ic[189]), ((V)(14D))), ((V)((ToNum(GetC(C_481, "y", ref _ic[190])) - 64D))), ((V)((ToNum(t_452) - 24.9))));
} else {
if (Truthy(((C_481 is var _t536 && !Truthy(_t536) ? _t536 : (GeN(t_452, 29.55) ? V.True : V.False)) is var _t537 && !Truthy(_t537) ? _t537 : (LtN(t_452, 30D) ? V.True : V.False)))) {
M_487 = Arr(((V)("!")), Add(GetC(C_481, "x", ref _ic[191]), ((V)(14D))), ((V)((ToNum(GetC(C_481, "y", ref _ic[192])) - 66D))), ((V)((ToNum(t_452) - 29.55))));
}
}
}
if (Truthy(M_487)) {
if (!SEq(GetC(mark_382, "textContent", ref _ic[193]), GetIdx(M_487, 0D))) {
Set(mark_382, "textContent", GetIdx(M_487, 0D));
}
Call(put_18, V.Undef, mark_382, GetIdx(M_487, 1D), GetIdx(M_487, 2D), Call(P_11, V.Undef, GetIdx(M_487, 3D), ((V)(0D)), ((V)(0.15)), GetC(E_10, "back", ref _ic[194])), ((V)(8D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, mark_382, (false ? V.True : V.False));
}
InvokeC(hearts_383, "forEach", ref _ic[195], Fn((V _arrowThis546, int _argc538, V h_544, V k_545, V _a542, V _a543, V[] _rest539) => {
V on_547 = default;
V x_548 = default;
double y_549 = 0;
double a_550 = 0;
on_547 = (false ? V.True : V.False);
x_548 = ((V)(0D));
y_549 = 0D;
a_550 = 0D;
if (((GeN(t_452, 20.7) && LtN(t_452, 22.4)) && LtN(k_545, 3D))) {
a_550 = ((((ToNum(t_452) - 20.7) * 0.8) + (ToNum(k_545) / 3D)) % 1D);
x_548 = ((V)(((188D + ((ToNum(k_545) - 1D) * 9D)) + (FdLibm.Sin(ToNum(Add(((V)((a_550 * 6D))), k_545))) * 4D))));
y_549 = (106D - (a_550 * 42D));
on_547 = (true ? V.True : V.False);
} else {
if ((GeN(t_452, 52.8) && LtN(t_452, 55.4))) {
a_550 = ((((ToNum(t_452) - 52.8) * 0.7) + (ToNum(k_545) / 6D)) % 1D);
x_548 = Add(Add(GetIdx(Arr(((V)(100D)), ((V)(160D)), ((V)(220D))), (ToNum(k_545) % 3D)), ((V)((GtN(k_545, 2D) ? 8D : (-8D))))), ((V)((FdLibm.Sin(ToNum(Add(((V)((a_550 * 6D))), k_545))) * 4D))));
y_549 = (104D - (a_550 * 46D));
on_547 = (true ? V.True : V.False);
}
}
if (Truthy(on_547)) {
Call(put_18, V.Undef, h_544, x_548, ((V)(y_549)), ((V)((0.7 + (0.5 * a_550)))), ((V)((FdLibm.Sin((a_550 * 8D)) * 12D))), ((V)(FdLibm.Sin((System.Math.PI * a_550)))));
} else {
Call(show_19, V.Undef, h_544, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
InvokeC(stars_384, "forEach", ref _ic[196], Fn((V _arrowThis559, int _argc551, V s_557, V k_558, V _a555, V _a556, V[] _rest552) => {
if ((GeN(t_452, 40.1) && LtN(t_452, 41.8))) {
double a_560 = 0;
a_560 = ((ToNum(t_452) * 7D) + (ToNum(k_558) * 2.1));
Call(put_18, V.Undef, s_557, ((V)((182D + (FdLibm.Cos(a_560) * 13D)))), ((V)((126D + (FdLibm.Sin(a_560) * 4D)))), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, s_557, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
R_488 = InvokeC(Arr(C_481, F_482, K_483), "filter", ref _ic[198], Fn((V _arrowThis568, int _argc561, V s_567, V _a564, V _a565, V _a566, V[] _rest562) => {
return (s_567 is var _t569 && !Truthy(_t569) ? _t569 : GetC(s_567, "run", ref _ic[197]));
}, 1, "", true));
InvokeC(dust_385, "forEach", ref _ic[201], Fn((V _arrowThis578, int _argc570, V d_576, V i_577, V _a574, V _a575, V[] _rest571) => {
V s_579 = default;
double a_580 = 0;
s_579 = GetIdx(R_488, System.Math.Floor((ToNum(i_577) / 3D)));
if (!(Truthy(s_579))) {
Call(show_19, V.Undef, d_576, (false ? V.True : V.False));
return default;
}
a_580 = (((ToNum(t_452) * 5D) + ((ToNum(i_577) % 3D) / 3D)) % 1D);
Call(put_18, V.Undef, d_576, ((V)((ToNum(GetC(s_579, "x", ref _ic[199])) - (ToNum(GetC(s_579, "run", ref _ic[200])) * (10D + (a_580 * 20D)))))), ((V)(((FY_28 - 3D) - (a_580 * 6D)))), ((V)((0.5 + (a_580 * 0.9)))), ((V)(0D)), ((V)((0.7 * (1D - a_580)))));
return default;
}, 2, "", true));
InvokeC(lines_386, "forEach", ref _ic[205], Fn((V _arrowThis589, int _argc581, V l_587, V i_588, V _a585, V _a586, V[] _rest582) => {
V s_590 = default;
double j_591 = 0;
s_590 = GetIdx(R_488, System.Math.Floor((ToNum(i_588) / 3D)));
if (!(Truthy(s_590))) {
Call(show_19, V.Undef, l_587, (false ? V.True : V.False));
return default;
}
j_591 = (ToNum(i_588) % 3D);
Call(put_18, V.Undef, l_587, ((V)((ToNum(GetC(s_590, "x", ref _ic[202])) - (ToNum(GetC(s_590, "run", ref _ic[203])) * (34D + (j_591 * 6D)))))), ((V)(((ToNum(GetC(s_590, "y", ref _ic[204])) - 18D) - (j_591 * 10D)))), ((V)(1D)), ((V)(0D)), ((V)((0.55 * (0.6 + (0.4 * FdLibm.Sin(((ToNum(t_452) * 40D) + j_591))))))));
return default;
}, 2, "", true));
InvokeC(slices_387, "forEach", ref _ic[207], Fn((V _arrowThis600, int _argc592, V n_598, V k_599, V _a596, V _a597, V[] _rest593) => {
double a_601 = 0;
a_601 = (52D + (ToNum(k_599) * 0.4));
if (GeN(t_452, a_601)) {
Call(put_18, V.Undef, n_598, ((V)((Truthy(k_599) ? 200D : 120D))), ((V)(144D)), ((V)((1.4 * ToNum(Call(P_11, V.Undef, t_452, ((V)(a_601)), ((V)((a_601 + 0.3))), GetC(E_10, "back", ref _ic[206])))))), ((V)(0D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, n_598, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
}
if ((GeN(t_452, 58.4) && LtN(t_452, 59.2))) {
double R_602 = 0;
R_602 = (ToNum(Call(P_11, V.Undef, t_452, ((V)(58.4)), ((V)(59.2)), GetC(E_10, "in", ref _ic[208]))) * 280D);
Call(show_19, V.Undef, burn_388, (true ? V.True : V.False));
Set(GetC(burn_388, "style", ref _ic[213]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at 196px 82px,#fffdf6 0,#fffdf6 ").V(InvokeC(((V)(R_602)), "toFixed", ref _ic[209], ((V)(1D)))).S("px,#ffcf6a ").V(InvokeC(((V)((R_602 + 2D))), "toFixed", ref _ic[210], ((V)(1D)))).S("px,#6a3008 ").V(InvokeC(((V)((R_602 + 5D))), "toFixed", ref _ic[211], ((V)(1D)))).S("px,rgba(40,20,5,0) ").V(InvokeC(((V)((R_602 + 12D))), "toFixed", ref _ic[212], ((V)(1D)))).S("px)").End())));
} else {
Call(show_19, V.Undef, burn_388, (false ? V.True : V.False));
}
if (GeN(t_452, 59.2)) {
Call(show_19, V.Undef, flap_389, (true ? V.True : V.False));
Set(GetC(flap_389, "style", ref _ic[215]), "opacity", InvokeC(((V)((0.92 + (0.08 * System.Math.Abs(FdLibm.Sin((ToNum(t_452) * 47D))))))), "toFixed", ref _ic[214], ((V)(3D))));
Set(GetC(bar_390, "style", ref _ic[217]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(t_452) * 14D) % 1D) * 340D) - 20D))), "toFixed", ref _ic[216], ((V)(1D)))).S("px").End())));
Set(GetC(bar_390, "style", ref _ic[219]), "opacity", InvokeC(((V)((0.5 + (0.5 * System.Math.Abs(FdLibm.Sin((ToNum(t_452) * 29D))))))), "toFixed", ref _ic[218], ((V)(2D))));
} else {
Call(show_19, V.Undef, flap_389, (false ? V.True : V.False));
}
lit_456 = (LtN(t_452, 0D) ? 0D : (GeN(t_452, 59.2) ? 1.25 : (GeN(t_452, 58.4) ? (0.4 + (ToNum(Call(P_11, V.Undef, t_452, ((V)(58.4)), ((V)(59.2)))) * 0.8)) : (Truthy(lead_453) ? 0.6 : (GeN(ci_454, 0D) ? 0.28 : 0.85)))));
return NewObj(2).Put("rgb", ((V)("240,220,180"))).Put("lit", ((V)(lit_456))).V;
return default;
}, 1, "upd", false);
root_351 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;overflow:hidden;background:#0d0a06;font-family:'Limelight',Georgia,serif;")));
film_352 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;filter:sepia(0.85) saturate(0.65) contrast(1.22) brightness(0.96);")), root_351);
ld_353 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#d8cbb0;")), film_352);
ldW_354 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:90px;top:20px;width:140px;height:140px;border-radius:50%;")), ld_353);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:159px;top:0;width:1.5px;height:180px;background:#3a2f22;")), ld_353);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:89px;width:320px;height:1.5px;background:#3a2f22;")), ld_353);
InvokeC(Arr(((V)(140D)), ((V)(112D))), "forEach", ref _ic[220], Fn((V _arrowThis610, int _argc603, V d_609, V _a606, V _a607, V _a608, V[] _rest604) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((160D - (ToNum(d_609) / 2D))).S("px;top:").N((90D - (ToNum(d_609) / 2D))).S("px;width:").V(d_609).S("px;height:").V(d_609).S("px;border-radius:50%;border:2px solid #f6efe0;box-sizing:border-box;").End())), ld_353);
}, 1, "", true));
ldN_355 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:flex;align-items:center;justify-content:center;font-size:78px;line-height:1;color:#241b12;")), ld_353, ((V)("3")));
cd_356 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#100c07;")), film_352);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10px;top:10px;right:10px;bottom:10px;border:1.5px solid #e9dfc6;border-radius:3px;")), cd_356);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:15px;top:15px;right:15px;bottom:15px;border:0.75px solid #e9dfc6;")), cd_356);
InvokeC(Arr(Arr(((V)(16D)), ((V)(16D))), Arr(((V)(304D)), ((V)(16D))), Arr(((V)(16D)), ((V)(164D))), Arr(((V)(304D)), ((V)(164D)))), "forEach", ref _ic[221], Fn((V _arrowThis622, int _argc611, V _a613, V _a614, V _a615, V _a616, V[] _rest612) => {
V x_619 = default;
V y_621 = default;
{ V _t617 = ListOf(_a613);
{ V _t618 = GetIdx(_t617, 0D);
x_619 = _t618; }
{ V _t620 = GetIdx(_t617, 1D);
y_621 = _t620; }
}
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((ToNum(x_619) - 4D)).S("px;top:").N((ToNum(y_621) - 4D)).S("px;width:8px;height:8px;background:#e9dfc6;transform:rotate(45deg);").End())), cd_356);
}, 1, "", true));
cdT_357 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;text-align:center;color:#f3ebd8;font-size:16px;line-height:1.35;padding:0 24px;")), cd_356);
cdI_358 = ((V)((-1D)));
sc_359 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#0d0a06;")), film_352);
set_360 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), sc_359);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:138px;background:repeating-linear-gradient(90deg,rgba(70,50,25,0.16) 0 6px,rgba(0,0,0,0) 6px 16px),#bfae8c;")), set_360);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:112px;width:320px;height:26px;background:repeating-linear-gradient(90deg,rgba(40,25,10,0.35) 0 1px,rgba(0,0,0,0) 1px 22px),#8f7656;border-top:3px solid #8a7050;box-sizing:border-box;")), set_360);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:138px;width:320px;height:42px;background:repeating-conic-gradient(#3d3024 0% 25%,#d6c9ae 0% 50%) 0 0/26px 14px;")), set_360);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:138px;width:320px;height:10px;background:linear-gradient(rgba(30,20,10,0.35),rgba(30,20,10,0));")), set_360);
win_361 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:186px;top:20px;width:56px;height:54px;background:linear-gradient(#fbf8f0,#eee6d2);border:3px solid #6b5236;box-sizing:border-box;")), set_360);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:23.5px;top:0;width:3px;height:100%;background:#6b5236;")), win_361);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:22.5px;width:100%;height:3px;background:#6b5236;")), win_361);
InvokeC(Arr(((V)(180D)), ((V)(230D))), "forEach", ref _ic[222], Fn((V _arrowThis630, int _argc623, V x_629, V _a626, V _a627, V _a628, V[] _rest624) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_629).S("px;top:16px;width:18px;height:64px;background:repeating-linear-gradient(90deg,#d9c7a6 0 3px,#c8b38e 3px 6px);border-radius:0 0 8px 8px;").End())), set_360);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:176px;top:13px;width:76px;height:5px;background:#6b5236;border-radius:3px;")), set_360);
clk_362 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:104px;top:24px;width:26px;height:26px;border-radius:50%;background:#f6f0e2;border:2.5px solid #5d4630;box-sizing:border-box;")), set_360);
hM_363 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10.5px;top:2px;width:1.6px;height:9px;background:#2a2018;transform-origin:50% 100%;")), clk_362);
hH_364 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10.3px;top:5px;width:2px;height:6px;background:#2a2018;transform-origin:50% 100%;")), clk_362);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:26px;top:84px;width:68px;height:4px;background:#6b5236;border-radius:2px;")), set_360);
InvokeC(Arr(((V)(32D)), ((V)(84D))), "forEach", ref _ic[223], Fn((V _arrowThis638, int _argc631, V x_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_637).S("px;top:88px;width:4px;height:8px;background:#6b5236;").End())), set_360);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:30px;top:68px;width:12px;height:16px;border-radius:3px 3px 2px 2px;background:linear-gradient(90deg,#cfd8d8,#eef3f2 40%,#b9c4c4);border:1px solid #7a8282;box-sizing:border-box;")), set_360);
pie_365 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:26px;height:11px;")), sc_359, ((V)("<svg viewBox=\"0 0 26 11\" width=\"26\" height=\"11\"><path d=\"M1 5 L25 5 L22 10.5 L4 10.5Z\" fill=\"#8f8a80\"></path><ellipse cx=\"13\" cy=\"5\" rx=\"12.5\" ry=\"4.2\" fill=\"#d9a866\"></ellipse><path d=\"M4 4.5 Q13 0.5 22 4.5\" stroke=\"#f6e2b8\" stroke-width=\"1.6\" fill=\"none\"></path><circle cx=\"9\" cy=\"4\" r=\"0.9\" fill=\"#a8743a\"></circle><circle cx=\"15\" cy=\"3.4\" r=\"0.9\" fill=\"#a8743a\"></circle></svg>")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:259px;top:157px;width:26px;height:7px;border-radius:50%;background:#4a3826;")), set_360);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:270.5px;top:94px;width:3px;height:66px;background:#4a3826;")), set_360);
bulb_366 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:266px;top:86px;width:12px;height:12px;border-radius:50%;background:#fffbe8;")), set_360);
shade_367 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:36px;height:24px;")), sc_359, ((V)("<svg viewBox=\"0 0 36 24\" width=\"36\" height=\"24\"><path d=\"M9 1 L27 1 L35 20 L1 20Z\" fill=\"#ead6a6\" stroke=\"#6b5236\" stroke-width=\"1.2\"></path><path d=\"M13 1 L10 20 M18 1 L18 20 M23 1 L26 20\" stroke=\"#c8ae78\" stroke-width=\"1\"></path><path d=\"M1 20 L35 20\" stroke=\"#6b5236\" stroke-width=\"1.6\"></path><path d=\"M3 21 v2.5 M7 21 v2.5 M11 21 v2.5 M15 21 v2.5 M19 21 v2.5 M23 21 v2.5 M27 21 v2.5 M31 21 v2.5\" stroke=\"#8a7050\" stroke-width=\"1.1\"></path></svg>")));
tsh_368 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:118px;top:154px;width:84px;height:10px;border-radius:50%;background:rgba(30,20,10,0.3);")), sc_359);
tb_369 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;")), sc_359);
InvokeC(Arr(((V)(132D)), ((V)(184D))), "forEach", ref _ic[224], Fn((V _arrowThis646, int _argc639, V x_645, V _a642, V _a643, V _a644, V[] _rest640) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_645).S("px;top:126px;width:4px;height:32px;background:#6b5236;").End())), tb_369);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:124px;top:112px;width:72px;height:22px;border-radius:3px 3px 0 0;background:radial-gradient(circle at 4px 22px,rgba(0,0,0,0) 3.5px,#f2ead8 4px) -4px 0/8px 22px repeat-x;")), tb_369);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:124px;top:112px;width:72px;height:4px;border-radius:2px;background:#fbf7ee;box-shadow:0 1px 0 rgba(90,70,40,0.35);")), tb_369);
ck_370 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:30px;height:30px;transform-origin:50% 100%;")), sc_359);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:-2px;bottom:0;width:34px;height:4px;border-radius:50%;background:#fbf7ee;border:1px solid #b9a98a;box-sizing:border-box;")), ck_370);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:2px;bottom:3px;width:26px;height:12px;border-radius:3px 3px 2px 2px;background:#f2b6c2;")), ck_370);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:2px;bottom:11px;width:26px;height:5px;border-radius:3px;background:radial-gradient(circle at 2.2px 4px,#fffaf2 2.2px,rgba(0,0,0,0) 2.6px) 0 1px/4.33px 5px repeat-x,linear-gradient(#fffaf2 0 2px,rgba(0,0,0,0) 2px);")), ck_370);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:7px;bottom:15px;width:16px;height:9px;border-radius:3px 3px 1px 1px;background:#bfe6d2;")), ck_370);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:7px;bottom:20px;width:16px;height:4px;border-radius:2px;background:radial-gradient(circle at 2px 3px,#fffaf2 2px,rgba(0,0,0,0) 2.4px) 0 1px/4px 4px repeat-x,linear-gradient(#fffaf2 0 1.6px,rgba(0,0,0,0) 1.6px);")), ck_370);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:13.8px;bottom:24px;width:2.6px;height:7px;background:repeating-linear-gradient(160deg,#fffaf2 0 1.5px,#e88aa0 1.5px 3px);")), ck_370);
flame_371 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:12.6px;bottom:30.5px;width:5px;height:7px;border-radius:50% 50% 50% 50%/62% 62% 38% 38%;background:radial-gradient(circle at 50% 70%,#fffbe0 0 30%,#ffc94a 60%,#ff8a2a);transform-origin:50% 100%;display:none;")), ck_370);
bite1_372 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:23px;bottom:9px;width:9px;height:9px;border-radius:50%;background:#bfae8c;display:none;")), ck_370);
bite2_373 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:3.5px;bottom:18.5px;width:7px;height:7px;border-radius:50%;background:#bfae8c;display:none;")), ck_370);
cksh_374 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:40px;height:8px;border-radius:50%;background:rgba(30,20,10,0.4);display:none;")), sc_359);
shd_375 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[225], Fn((V _arrowThis653, int _argc647, V _a649, V _a650, V _a651, V _a652, V[] _rest648) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:44px;height:7px;border-radius:50%;background:rgba(30,20,10,0.32);display:none;")), sc_359);
}, 0, "", true));
chef_376 = Call(actor_16, V.Undef, sc_359, ((V)("chefbun")), ((V)(W_29)));
fry_377 = Call(actor_16, V.Undef, sc_359, ((V)("frybo")), ((V)(W_29)));
cak_378 = Call(actor_16, V.Undef, sc_359, ((V)("cakey")), ((V)(W_29)));
sil_379 = Call(actor_16, V.Undef, sc_359, ((V)("chefbun")), ((V)(120D)));
Set(GetC(sil_379, "style", ref _ic[226]), "filter", ((V)("brightness(0) blur(1.5px)")));
Set(GetC(sil_379, "style", ref _ic[227]), "opacity", ((V)("0.4")));
InvokeC(Arr(sil_379, chef_376, fry_377, cak_378), "forEach", ref _ic[229], Fn((V _arrowThis662, int _argc654, V n_660, V i_661, V _a658, V _a659, V[] _rest655) => {
Set(GetC(n_660, "style", ref _ic[228]), "zIndex", ((V)((Truthy(i_661) ? 5D : 1D))));
return default;
}, 2, "", true));
InvokeC(Arr(ck_370, shade_367, pie_365), "forEach", ref _ic[231], Fn((V _arrowThis670, int _argc663, V n_669, V _a666, V _a667, V _a668, V[] _rest664) => {
Set(GetC(n_669, "style", ref _ic[230]), "zIndex", ((V)(6D)));
return default;
}, 1, "", true));
peel_380 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:18px;height:10px;z-index:6;display:none;")), sc_359, ((V)("<svg viewBox=\"0 0 18 10\" width=\"18\" height=\"10\"><path d=\"M9 7 C6 2 3 2 1 4 C4 4 6 6 8 8Z M9 7 C12 2 15 2 17 4 C14 4 12 6 10 8Z M8 8 C8 4 9 1 10 1 C10 4 10 6 10 8Z\" fill=\"#f2d65a\" stroke=\"#6b5236\" stroke-width=\"0.7\"></path><ellipse cx=\"9\" cy=\"8.4\" rx=\"2.4\" ry=\"1.4\" fill=\"#d9b23a\"></ellipse></svg>")));
splat_381 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:36px;height:29px;z-index:7;display:none;")), sc_359, ((V)("<svg viewBox=\"0 0 30 24\" width=\"36\" height=\"29\"><path d=\"M15 2 C19 1 20 5 23 4 C27 3 29 8 26 10 C30 12 28 17 24 16 C25 21 20 23 17 20 C14 24 9 22 9 18 C4 20 1 15 4 12 C0 9 3 4 7 6 C8 2 12 0 15 2Z\" fill=\"#7a3a2a\" stroke=\"#2a1a10\" stroke-width=\"1\"></path><path d=\"M11 6 C14 4 18 6 20 8 C23 10 22 14 19 15 C16 17 11 16 9 13 C7 10 8 7 11 6Z\" fill=\"#fbf3e0\"></path><circle cx=\"22\" cy=\"6\" r=\"1.4\" fill=\"#d9a866\"></circle><circle cx=\"6\" cy=\"14\" r=\"1.4\" fill=\"#d9a866\"></circle><path d=\"M10 20 q0 3.5 1.5 3.5 q1.5 0 1.5-3.5\" fill=\"#7a3a2a\"></path></svg>")));
mark_382 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:20px;line-height:1;color:#241b12;text-shadow:0 0 2px #fff8e8,0 0 2px #fff8e8;z-index:8;display:none;")), sc_359, ((V)("!")));
hearts_383 = Array_from(NewObj(1).Put("length", ((V)(6D))).V, Fn((V _arrowThis677, int _argc671, V _a673, V _a674, V _a675, V _a676, V[] _rest672) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:11px;line-height:1;color:#e05a7a;z-index:8;display:none;")), sc_359, ((V)("\u2665")));
}, 0, "", true));
stars_384 = Array_from(NewObj(1).Put("length", ((V)(3D))).V, Fn((V _arrowThis684, int _argc678, V _a680, V _a681, V _a682, V _a683, V[] _rest679) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:9px;line-height:1;color:#f6d36a;text-shadow:0 0 1px #241b12;z-index:8;display:none;")), sc_359, ((V)("\u2726")));
}, 0, "", true));
dust_385 = Array_from(NewObj(1).Put("length", ((V)(6D))).V, Fn((V _arrowThis691, int _argc685, V _a687, V _a688, V _a689, V _a690, V[] _rest686) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:9px;height:9px;border-radius:50%;background:#efe6d4;border:1px solid rgba(90,70,40,0.4);box-sizing:border-box;z-index:4;display:none;")), sc_359);
}, 0, "", true));
lines_386 = Array_from(NewObj(1).Put("length", ((V)(6D))).V, Fn((V _arrowThis698, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:18px;height:1.5px;border-radius:1px;background:#3a2f22;z-index:4;display:none;")), sc_359);
}, 0, "", true));
slices_387 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[232], Fn((V _arrowThis705, int _argc699, V _a701, V _a702, V _a703, V _a704, V[] _rest700) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:20px;height:12px;z-index:8;display:none;")), sc_359, ((V)("<svg viewBox=\"0 0 20 12\" width=\"20\" height=\"12\"><ellipse cx=\"10\" cy=\"10\" rx=\"9.5\" ry=\"2\" fill=\"#fbf7ee\" stroke=\"#b9a98a\" stroke-width=\"0.6\"></ellipse><path d=\"M4 9 L16 9 L16 4 L4 6.5Z\" fill=\"#f2b6c2\"></path><path d=\"M4 6.5 L16 4 L16 2.4 L4 5Z\" fill=\"#fffaf2\"></path></svg>")));
}, 0, "", true));
burn_388 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;z-index:20;")), root_351);
flap_389 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#fff8e8;z-index:21;")), root_351);
bar_390 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:0;width:16px;height:180px;background:#2a1e12;")), flap_389);
walk_391 = Fn((V _arrowThis720, int _argc706, V t_712, V t0_713, V t1_714, V x0_715, V[] _rest707) => {
double ph_721 = 0;
V x1_716 = default;
V v_717 = default;
V amp_719 = default;
x1_716 = (_argc706 > 4 ? _rest707[0] : V.Undef);
v_717 = (_argc706 > 5 ? _rest707[1] : V.Undef);
{ V _t718 = (_argc706 > 6 ? _rest707[2] : V.Undef); if (_t718.IsUndef) _t718 = ((V)(2.5));
amp_719 = _t718; }
ph_721 = ((ToNum(t_712) - ToNum(t0_713)) * 10D);
return NewObj(4).Put("v", v_717).Put("x", Call(lerp_9, V.Undef, x0_715, x1_716, Call(cl_8, V.Undef, ((V)(((ToNum(t_712) - ToNum(t0_713)) / (ToNum(t1_714) - ToNum(t0_713)))))))).Put("y", ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_721)) * ToNum(amp_719)))))).Put("r", ((V)((FdLibm.Sin(ph_721) * 3D)))).V;
return default;
}, 7, "", true);
run_392 = Fn((V _arrowThis733, int _argc722, V t_728, V t0_729, V t1_730, V x0_731, V[] _rest723) => {
double d_734 = 0;
double ph_735 = 0;
V x1_732 = default;
x1_732 = (_argc722 > 4 ? _rest723[0] : V.Undef);
d_734 = (Gt(x1_732, x0_731) ? 1D : (-1D));
ph_735 = ((ToNum(t_728) - ToNum(t0_729)) * 19D);
return NewObj(5).Put("v", ((V)(((d_734 > 0D) ? "right" : "left")))).Put("x", Call(lerp_9, V.Undef, x0_731, x1_732, Call(cl_8, V.Undef, ((V)(((ToNum(t_728) - ToNum(t0_729)) / (ToNum(t1_730) - ToNum(t0_729)))))))).Put("y", ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_735)) * 5D))))).Put("r", ((V)(((d_734 * 9D) + (FdLibm.Sin(ph_735) * 2D))))).Put("run", ((V)(d_734))).V;
return default;
}, 5, "", true);
stand_393 = Fn((V _arrowThis745, int _argc736, V v_742, V x_743, V o_744, V _a741, V[] _rest737) => {
return Object_assign(NewObj(4).Put("v", v_742).Put("x", x_743).Put("y", ((V)(FY_28))).Put("r", ((V)(0D))).V, o_744);
}, 3, "", true);
return NewObj(2).Put("root", root_351).Put("upd", upd_397).V;
return default;
}, 0, "cakeCaper", false);
cakeScore_33 = Fn((V _self746, int _argc747, V Q_753, V _a750, V _a751, V _a752, V[] _rest748) => {
V I_754 = default;
V r_755 = default;
if (_self746.IsNullish) _self746 = GlobalV;
I_754 = Call(kit_22, V.Undef, Q_753);
r_755 = Call(rnd_20, V.Undef, ((V)(7D)));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[234], Fn((V _arrowThis763, int _argc756, V s_762, V _a759, V _a760, V _a761, V[] _rest757) => {
return InvokeC(Q_753, "tone", ref _ic[233], Add(s_762, ((V)(0.02))), ((V)(1000D)), ((V)(0.13)), NewObj(1).Put("vol", ((V)(0.07))).V);
}, 1, "", true));
{
double t_764 = 0;
t_764 = 0D;
while (true) {
if (!((t_764 < 59.2))) break;
InvokeC(Q_753, "noise", ref _ic[235], ((V)(t_764)), ((V)(0.012)), NewObj(2).Put("f", ((V)(2600D))).Put("vol", ((V)((0.01 + (0.005 * (Round((t_764 * 12D)) % 2D)))))).V);
t_764 = (t_764 + (1D / 12D));
}
}
{
double i_766 = 0;
i_766 = 0D;
while (true) {
if (!((i_766 < 160D))) break;
InvokeC(Q_753, "noise", ref _ic[236], ((V)((ToNum(Call(r_755, V.Undef)) * 59D))), ((V)(0.008)), NewObj(2).Put("f", ((V)(1200D))).Put("vol", ((V)((0.015 + (0.03 * ToNum(Call(r_755, V.Undef))))))).V);
i_766++;
}
}
Call(rag_25, V.Undef, I_754, ((V)(3D)), ((V)(16.4)), ((V)(0.4)), ((V)(0.085)));
Call(sneak_26, V.Undef, I_754, ((V)(16.4)), ((V)(20.3)), ((V)(0.3)), ((V)(0.1)));
{
double k_768 = 0;
k_768 = 0D;
while (true) {
if (!((k_768 < 5D))) break;
InvokeC(I_754, "piano", ref _ic[237], ((V)(((16.4 + (k_768 * 0.52)) + 0.26))), ((V)(91D)), ((V)(0.1)), ((V)(0.05)));
k_768++;
}
}
InvokeC(I_754, "slurp", ref _ic[238], ((V)(20.3)));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(83D)), ((V)(84D)), ((V)(83D)), ((V)(79D)), ((V)(76D)), ((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(83D))), "forEach", ref _ic[240], Fn((V _arrowThis778, int _argc770, V m_776, V i_777, V _a774, V _a775, V[] _rest771) => {
return InvokeC(I_754, "piano", ref _ic[239], ((V)((20.7 + (ToNum(i_777) * 0.14)))), m_776, ((V)(0.3)), ((V)(0.05)));
}, 2, "", true));
InvokeC(I_754, "thud", ref _ic[241], ((V)(22.4)), ((V)(0.35)));
InvokeC(I_754, "thud", ref _ic[242], ((V)(22.75)), ((V)(0.4)));
{
double k_779 = 0;
k_779 = 0D;
while (true) {
if (!((k_779 < 8D))) break;
InvokeC(I_754, "chord", ref _ic[243], ((V)((22.55 + (k_779 * 0.06)))), Arr(((V)(56D)), ((V)(59D)), ((V)(62D)), ((V)(65D))), ((V)(0.1)), ((V)(0.04)));
k_779++;
}
}
{
double k_781 = 0;
k_781 = 0D;
while (true) {
if (!((k_781 < 5D))) break;
InvokeC(I_754, "piano", ref _ic[244], ((V)((22.9 + (k_781 * 0.12)))), ((V)((84D + (k_781 * 2D)))), ((V)(0.08)), ((V)(0.05)));
k_781++;
}
}
Call(sneak_26, V.Undef, I_754, ((V)(23.9)), ((V)(29.3)), ((V)(0.6)), ((V)(0.07)));
InvokeC(I_754, "tok", ref _ic[245], ((V)(26.5)));
InvokeC(I_754, "tok", ref _ic[246], ((V)(26.62)), ((V)(0.1)));
InvokeC(Arr(((V)(27.5)), ((V)(28.7))), "forEach", ref _ic[248], Fn((V _arrowThis790, int _argc783, V t_789, V _a786, V _a787, V _a788, V[] _rest784) => {
return InvokeC(I_754, "chord", ref _ic[247], t_789, Arr(((V)(48D)), ((V)(54D)), ((V)(60D)), ((V)(63D))), ((V)(0.4)), ((V)(0.09)));
}, 1, "", true));
InvokeC(Q_753, "tone", ref _ic[249], ((V)(29.05)), ((V)(300D)), ((V)(0.32)), NewObj(6).Put("to", ((V)(560D))).Put("slide", ((V)(0.3))).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(1400D))).Put("vol", ((V)(0.04))).Put("at", ((V)(0.05))).V);
InvokeC(Q_753, "noise", ref _ic[250], ((V)(29.4)), ((V)(0.25)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(2200D))).Put("q", ((V)(0.9))).Put("vol", ((V)(0.28))).V);
InvokeC(I_754, "whistle", ref _ic[251], ((V)(29.45)), ((V)(600D)), ((V)(1900D)), ((V)(0.5)));
InvokeC(I_754, "chord", ref _ic[252], ((V)(29.55)), Arr(((V)(55D)), ((V)(61D)), ((V)(64D)), ((V)(70D))), ((V)(0.5)), ((V)(0.08)));
InvokeC(I_754, "chord", ref _ic[253], ((V)(30D)), Arr(((V)(36D)), ((V)(43D)), ((V)(48D)), ((V)(55D))), ((V)(1.2)), ((V)(0.1)));
InvokeC(I_754, "crash", ref _ic[254], ((V)(30D)));
Call(rag_25, V.Undef, I_754, ((V)(31.6)), ((V)(39.4)), ((V)(0.25)), ((V)(0.08)));
InvokeC(Arr(((V)(31.6)), ((V)(33.8))), "forEach", ref _ic[255], Fn((V _arrowThis798, int _argc791, V t_797, V _a794, V _a795, V _a796, V[] _rest792) => {
return Invoke(I_754, "whistle", t_797, ((V)(900D)), ((V)(1500D)), ((V)(0.25)), ((V)(0.05)));
}, 1, "", true));
InvokeC(I_754, "whoosh", ref _ic[256], ((V)(36.6)));
InvokeC(I_754, "splat", ref _ic[257], ((V)(37D)));
Invoke(I_754, "whistle", ((V)(38.4)), ((V)(1200D)), ((V)(1800D)), ((V)(0.3)), ((V)(0.05)));
Invoke(I_754, "whistle", ((V)(39.4)), ((V)(420D)), ((V)(1700D)), ((V)(0.35)), ((V)(0.1)));
InvokeC(I_754, "thud", ref _ic[258], ((V)(40.1)), ((V)(0.55)));
InvokeC(Q_753, "noise", ref _ic[259], ((V)(40.1)), ((V)(0.3)), NewObj(3).Put("ft", ((V)("lowpass"))).Put("f", ((V)(900D))).Put("vol", ((V)(0.2))).V);
{
double k_799 = 0;
k_799 = 0D;
while (true) {
if (!((k_799 < 5D))) break;
InvokeC(I_754, "chirp", ref _ic[260], ((V)((40.3 + (k_799 * 0.24)))));
k_799++;
}
}
InvokeC(I_754, "tok", ref _ic[261], ((V)(41.2)), ((V)(0.08)));
InvokeC(I_754, "tok", ref _ic[262], ((V)(41.35)), ((V)(0.08)));
InvokeC(I_754, "thud", ref _ic[263], ((V)(41.6)), ((V)(0.4)));
InvokeC(I_754, "tok", ref _ic[264], ((V)(41.6)), ((V)(0.16)));
Invoke(I_754, "whistle", ((V)(41.6)), ((V)(500D)), ((V)(2100D)), ((V)(0.9)), ((V)(0.08)));
{
double t_801 = 0;
t_801 = 41.9;
while (true) {
if (!((t_801 < 46.2))) break;
InvokeC(Q_753, "noise", ref _ic[265], ((V)(t_801)), ((V)(0.04)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(1600D))).Put("q", ((V)(0.8))).Put("vol", ((V)((0.025 + ((0.07 * (t_801 - 41.9)) / 4.3))))).V);
t_801 = (t_801 + 0.045);
}
}
Invoke(I_754, "whistle", ((V)(45.4)), ((V)(2000D)), ((V)(520D)), ((V)(0.8)), ((V)(0.08)));
InvokeC(I_754, "thud", ref _ic[266], ((V)(45.45)), ((V)(0.3)));
InvokeC(I_754, "thud", ref _ic[267], ((V)(45.5)), ((V)(0.3)));
InvokeC(I_754, "crash", ref _ic[268], ((V)(46.2)), ((V)(0.16)));
Invoke(I_754, "chord", ((V)(46.2)), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(0.9)), ((V)(0.08)), ((V)(0.02)));
InvokeC(Q_753, "tone", ref _ic[269], ((V)(46.2)), ((V)(200D)), ((V)(0.3)), NewObj(3).Put("to", ((V)(620D))).Put("slide", ((V)(0.25))).Put("vol", ((V)(0.12))).V);
Call(rag_25, V.Undef, I_754, ((V)(46.4)), ((V)(48D)), ((V)(0.4)), ((V)(0.08)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(67D)), ((V)(0.75))), Arr(((V)(0.75)), ((V)(67D)), ((V)(0.25))), Arr(((V)(1D)), ((V)(69D)), ((V)(1D))), Arr(((V)(2D)), ((V)(67D)), ((V)(1D))), Arr(((V)(3D)), ((V)(72D)), ((V)(1D))), Arr(((V)(4D)), ((V)(71D)), ((V)(2D)))), "forEach", ref _ic[272], Fn((V _arrowThis816, int _argc803, V _a805, V _a806, V _a807, V _a808, V[] _rest804) => {
V o_811 = default;
V m_813 = default;
V d_815 = default;
{ V _t809 = ListOf(_a805);
{ V _t810 = GetIdx(_t809, 0D);
o_811 = _t810; }
{ V _t812 = GetIdx(_t809, 1D);
m_813 = _t812; }
{ V _t814 = GetIdx(_t809, 2D);
d_815 = _t814; }
}
InvokeC(I_754, "piano", ref _ic[270], ((V)((48.3 + (ToNum(o_811) * 0.32)))), Add(m_813, ((V)(12D))), ((V)(((ToNum(d_815) * 0.32) + 0.1))), ((V)(0.08)));
InvokeC(I_754, "piano", ref _ic[271], ((V)((48.3 + (ToNum(o_811) * 0.32)))), m_813, ((V)((ToNum(d_815) * 0.32))), ((V)(0.04)));
return default;
}, 1, "", true));
Call(rag_25, V.Undef, I_754, ((V)(50.4)), ((V)(55.6)), ((V)(0.4)), ((V)(0.085)), ((V)(4D)));
InvokeC(I_754, "slurp", ref _ic[273], ((V)(55.1)), ((V)(0.08)));
InvokeC(Arr(((V)(84D)), ((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(72D)), ((V)(76D)), ((V)(79D))), "forEach", ref _ic[275], Fn((V _arrowThis825, int _argc817, V m_823, V i_824, V _a821, V _a822, V[] _rest818) => {
return InvokeC(I_754, "piano", ref _ic[274], ((V)((55.4 + (ToNum(i_824) * 0.08)))), m_823, ((V)(0.1)), ((V)(0.06)));
}, 2, "", true));
Invoke(I_754, "chord", ((V)(56.2)), Arr(((V)(43D)), ((V)(53D)), ((V)(59D)), ((V)(62D)), ((V)(67D))), ((V)(0.7)), ((V)(0.07)), ((V)(0.04)));
Invoke(I_754, "chord", ((V)(56.9)), Arr(((V)(36D)), ((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(72D))), ((V)(1.6)), ((V)(0.08)), ((V)(0.04)));
InvokeC(Q_753, "noise", ref _ic[276], ((V)(58.4)), ((V)(0.8)), NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(400D))).Put("fTo", ((V)(3000D))).Put("vol", ((V)(0.06))).Put("at", ((V)(0.5))).V);
{
double t_826 = 0;
t_826 = 59.2;
while (true) {
if (!((t_826 < 60D))) break;
InvokeC(Q_753, "noise", ref _ic[277], ((V)(t_826)), ((V)(0.015)), NewObj(2).Put("f", ((V)(1200D))).Put("vol", ((V)(0.06))).V);
t_826 = (t_826 + (1D / 14D));
}
}
return default;
}, 1, "cakeScore", false);
record_36 = Fn((V _self828, int _argc829, V mv_835, V _a832, V _a833, V _a834, V[] _rest830) => {
V R_836 = default;
V Q_837 = default;
if (_self828.IsNullish) _self828 = GlobalV;
if (Truthy(GetC(mv_835, "_rec", ref _ic[278]))) {
return GetC(mv_835, "_rec", ref _ic[279]);
}
R_836 = Arr();
Q_837 = NewObj(2).Put("tone", Fn((V _arrowThis848, int _argc838, V t_844, V f_845, V d_846, V o_847, V[] _rest839) => {
return InvokeC(R_836, "push", ref _ic[280], Arr(t_844, ((V)("t")), f_845, d_846, (o_847 is var _t849 && Truthy(_t849) ? _t849 : NewObj(0).V)));
}, 4, "tone", true)).Put("noise", Fn((V _arrowThis859, int _argc850, V t_856, V d_857, V o_858, V _a855, V[] _rest851) => {
return InvokeC(R_836, "push", ref _ic[281], Arr(t_856, ((V)("n")), d_857, (o_858 is var _t860 && Truthy(_t860) ? _t860 : NewObj(0).V)));
}, 3, "noise", true)).V;
if (Truthy(GetC(mv_835, "score", ref _ic[282]))) {
InvokeC(mv_835, "score", ref _ic[283], Q_837);
}
InvokeC(R_836, "sort", ref _ic[284], Fn((V _arrowThis869, int _argc861, V a_867, V b_868, V _a865, V _a866, V[] _rest862) => {
return ((V)((ToNum(GetIdx(a_867, 0D)) - ToNum(GetIdx(b_868, 0D)))));
}, 2, "", true));
return Set(mv_835, "_rec", R_836);
return default;
}, 1, "record", false);
if (Truthy(GetC(G("window"), "SquadMovies", ref _ic[285]))) {
return default;
}
if (!(Truthy(InvokeC(G("document"), "querySelector", ref _ic[286], ((V)("link[data-sm-font]")))))) {
V l_870 = default;
l_870 = InvokeC(G("document"), "createElement", ref _ic[287], ((V)("link")));
Set(l_870, "rel", ((V)("stylesheet")));
Set(l_870, "href", ((V)("vendor/css/g-51f30313213d.css")));
InvokeC(l_870, "setAttribute", ref _ic[288], ((V)("data-sm-font")), ((V)("1")));
InvokeC(GetC(G("document"), "head", ref _ic[289]), "appendChild", ref _ic[290], l_870);
}
cl_8 = Fn((V _arrowThis882, int _argc871, V v_877, V _a874, V _a875, V _a876, V[] _rest872) => {
V a_879 = default;
V b_881 = default;
{ V _t878 = _a874; if (_t878.IsUndef) _t878 = ((V)(0D));
a_879 = _t878; }
{ V _t880 = _a875; if (_t880.IsUndef) _t880 = ((V)(1D));
b_881 = _t880; }
return ((V)(Max(ToNum(a_879), Min(ToNum(b_881), ToNum(v_877)))));
}, 3, "", true);
lerp_9 = Fn((V _arrowThis889, int _argc883, V a_501, V b_502, V u_503, V _a888, V[] _rest884) => {
return Add(a_501, ((V)(((ToNum(b_502) - ToNum(a_501)) * ToNum(u_503)))));
}, 3, "", true);
E_10 = NewObj(5).Put("lin", Fn((V _arrowThis897, int _argc890, V x_896, V _a893, V _a894, V _a895, V[] _rest891) => {
return x_896;
}, 1, "lin", true)).Put("in", Fn((V _arrowThis905, int _argc898, V x_904, V _a901, V _a902, V _a903, V[] _rest899) => {
return ((V)((ToNum(x_904) * ToNum(x_904))));
}, 1, "in", true)).Put("out", Fn((V _arrowThis913, int _argc906, V x_912, V _a909, V _a910, V _a911, V[] _rest907) => {
return ((V)((1D - Pow((1D - ToNum(x_912)), 3D))));
}, 1, "out", true)).Put("io", Fn((V _arrowThis921, int _argc914, V x_920, V _a917, V _a918, V _a919, V[] _rest915) => {
return ((V)((LtN(x_920, 0.5) ? (((4D * ToNum(x_920)) * ToNum(x_920)) * ToNum(x_920)) : (1D - (Pow((((-2D) * ToNum(x_920)) + 2D), 3D) / 2D)))));
}, 1, "io", true)).Put("back", Fn((V _arrowThis929, int _argc922, V x_928, V _a925, V _a926, V _a927, V[] _rest923) => {
double c1_930 = 0;
double c3_931 = 0;
c1_930 = 1.70158;
c3_931 = (c1_930 + 1D);
return ((V)(((1D + (c3_931 * Pow((ToNum(x_928) - 1D), 3D))) + (c1_930 * Pow((ToNum(x_928) - 1D), 2D)))));
return default;
}, 1, "back", true)).V;
P_11 = Fn((V _arrowThis943, int _argc932, V t_938, V a_939, V b_940, V _a937, V[] _rest933) => {
V e_942 = default;
{ V _t941 = _a937; if (_t941.IsUndef) _t941 = GetC(E_10, "out", ref _ic[291]);
e_942 = _t941; }
return Call(e_942, V.Undef, Call(cl_8, V.Undef, ((V)(((ToNum(t_938) - ToNum(a_939)) / (ToNum(b_940) - ToNum(a_939)))))));
}, 4, "", true);
kf_12 = Fn((V _arrowThis954, int _argc944, V t_950, V K_951, V _a948, V _a949, V[] _rest945) => {
V e_953 = default;
{ V _t952 = _a948; if (_t952.IsUndef) _t952 = GetC(E_10, "lin", ref _ic[292]);
e_953 = _t952; }
if (Le(t_950, GetIdx(GetIdx(K_951, 0D), 0D))) {
return GetIdx(GetIdx(K_951, 0D), 1D);
}
{
double i_955 = 0;
i_955 = 1D;
while (true) {
if (!(Lt(((V)(i_955)), GetC(K_951, "length", ref _ic[293])))) break;
if (Le(t_950, GetIdx(GetIdx(K_951, i_955), 0D))) {
V a_957 = default;
V b_958 = default;
a_957 = GetIdx(K_951, (i_955 - 1D));
b_958 = GetIdx(K_951, i_955);
return Call(lerp_9, V.Undef, GetIdx(a_957, 1D), GetIdx(b_958, 1D), Call(e_953, V.Undef, ((V)(((ToNum(t_950) - ToNum(GetIdx(a_957, 0D))) / ToNum((((V)((ToNum(GetIdx(b_958, 0D)) - ToNum(GetIdx(a_957, 0D))))) is var _t960 && Truthy(_t960) ? _t960 : ((V)(1D)))))))));
}
i_955++;
}
}
return GetIdx(GetIdx(K_951, (ToNum(GetC(K_951, "length", ref _ic[294])) - 1D)), 1D);
return default;
}, 3, "", true);
hop_13 = Fn((V _arrowThis971, int _argc961, V t_967, V a_968, V d_969, V h_970, V[] _rest962) => {
return ((V)(((Gt(t_967, a_968) && Lt(t_967, Add(a_968, d_969))) ? (FdLibm.Sin(((System.Math.PI * (ToNum(t_967) - ToNum(a_968))) / ToNum(d_969))) * ToNum(h_970)) : 0D)));
}, 4, "", true);
art_15 = Fn((V _arrowThis980, int _argc972, V k_978, V v_979, V _a976, V _a977, V[] _rest973) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_978).S("/").V(k_978).S("-").V(v_979).S(".svg").End()));
}, 2, "", true);
put_18 = Fn((V _arrowThis996, int _argc981, V n_987, V x_988, V y_989, V _a986, V[] _rest982) => {
V k_991 = default;
V r_993 = default;
V o_995 = default;
{ V _t990 = _a986; if (_t990.IsUndef) _t990 = ((V)(1D));
k_991 = _t990; }
{ V _t992 = (_argc981 > 4 ? _rest982[0] : V.Undef); if (_t992.IsUndef) _t992 = ((V)(0D));
r_993 = _t992; }
{ V _t994 = (_argc981 > 5 ? _rest982[1] : V.Undef); if (_t994.IsUndef) _t994 = ((V)(1D));
o_995 = _t994; }
if (LeN(o_995, 0.001)) {
Set(GetC(n_987, "style", ref _ic[295]), "display", ((V)("none")));
return default;
}
Set(GetC(n_987, "style", ref _ic[296]), "display", ((V)("block")));
Set(GetC(n_987, "style", ref _ic[298]), "opacity", InvokeC(o_995, "toFixed", ref _ic[297], ((V)(3D))));
Set(GetC(n_987, "style", ref _ic[303]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_988, "toFixed", ref _ic[299], ((V)(2D)))).S("px,").V(InvokeC(y_989, "toFixed", ref _ic[300], ((V)(2D)))).S("px) translate(-50%,-50%) rotate(").V(InvokeC(r_993, "toFixed", ref _ic[301], ((V)(2D)))).S("deg) scale(").V(InvokeC(k_991, "toFixed", ref _ic[302], ((V)(3D)))).S(")").End())));
return default;
}, 6, "", true);
show_19 = Fn((V _arrowThis1005, int _argc997, V n_1003, V on_1004, V _a1001, V _a1002, V[] _rest998) => {
V d_1006 = default;
d_1006 = ((V)((Truthy(on_1004) ? "block" : "none")));
if (!SEq(GetC(GetC(n_1003, "style", ref _ic[304]), "display", ref _ic[305]), d_1006)) {
Set(GetC(n_1003, "style", ref _ic[306]), "display", d_1006);
}
return default;
}, 2, "", true);
rnd_20 = Fn((V _arrowThis1014, int _argc1007, V s_1013, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
return Fn((V _arrowThis1021, int _argc1015, V _a1017, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
V x_1022 = default;
s_1013 = ((V)(((double)(ToInt32(ToNum(s_1013)) | ToInt32(0D)))));
s_1013 = ((V)(((double)(ToInt32(ToNum(Add(s_1013, ((V)(1831565813D))))) | ToInt32(0D)))));
x_1022 = InvokeC(G("Math"), "imul", ref _ic[307], ((V)(((double)(ToInt32(ToNum(s_1013)) ^ ToInt32(((double)(ToUint32(ToNum(s_1013)) >> (int)(ToUint32(15D) & 31)))))))), ((V)(((double)(ToInt32(1D) | ToInt32(ToNum(s_1013)))))));
x_1022 = ((V)(((double)(ToInt32(ToNum(Add(x_1022, InvokeC(G("Math"), "imul", ref _ic[308], ((V)(((double)(ToInt32(ToNum(x_1022)) ^ ToInt32(((double)(ToUint32(ToNum(x_1022)) >> (int)(ToUint32(7D) & 31)))))))), ((V)(((double)(ToInt32(61D) | ToInt32(ToNum(x_1022)))))))))) ^ ToInt32(ToNum(x_1022))))));
return ((V)((((double)(ToUint32(((double)(ToInt32(ToNum(x_1022)) ^ ToInt32(((double)(ToUint32(ToNum(x_1022)) >> (int)(ToUint32(14D) & 31))))))) >> (int)(ToUint32(0D) & 31))) / 4294967296D)));
return default;
}, 0, "", true);
}, 1, "", true);
mtof_21 = Fn((V _arrowThis1029, int _argc1023, V m_109, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
return ((V)((440D * Pow(2D, ((ToNum(m_109) - 69D) / 12D)))));
}, 1, "", true);
RCH_23 = Arr(Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(41D)), ((V)(36D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(41D)), ((V)(36D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(45D)), ((V)(40D)), Arr(((V)(55D)), ((V)(61D)), ((V)(64D)))), Arr(((V)(38D)), ((V)(45D)), Arr(((V)(54D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(43D)), ((V)(38D)), Arr(((V)(53D)), ((V)(59D)), ((V)(62D)))));
RMEL_24 = Arr(Arr(Arr(((V)(0D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.75))), Arr(((V)(2D)), ((V)(83D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(79D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(1D))), Arr(((V)(3D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(3.5)), ((V)(72D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.75))), Arr(((V)(2D)), ((V)(81D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(86D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(84D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(81D)), ((V)(1D))), Arr(((V)(3D)), ((V)(80D)), ((V)(0.5))), Arr(((V)(3.5)), ((V)(81D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(79D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(72D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(79D)), ((V)(0.75))), Arr(((V)(3D)), ((V)(84D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(85D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(81D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(74D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(72D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(71D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(74D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(1D))), Arr(((V)(2.5)), ((V)(83D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(84D)), ((V)(1D)))));
FY_28 = 164D;
W_29 = 60D;
CARDS_30 = Arr(Arr(((V)(3D)), ((V)(6.2)), ((V)("<div style=\"font-size:10px;letter-spacing:3px;\">THE GREAT</div><div style=\"font-size:32px;line-height:1.05;margin-top:2px;\">CAKE CAPER</div><div style=\"font-size:7.5px;letter-spacing:2px;margin-top:10px;\">STARRING CHEF BUN &middot; FRYBO &middot; CAKEY</div>"))), Arr(((V)(6.2)), ((V)(8.6)), ((V)("Chef Bun baked a birthday cake<br>for Cakey..."))), Arr(((V)(14.2)), ((V)(16.4)), ((V)("...but somebody else<br>could smell frosting!"))), Arr(((V)(30D)), ((V)(31.6)), ((V)("<div style=\"font-size:42px;\">HEY!!</div>"))), Arr(((V)(48D)), ((V)(50.4)), ((V)("Happy Birthday,<br><span style=\"font-size:28px;\">Cakey!</span>"))), Arr(((V)(56.2)), ((V)(60D)), ((V)("<div style=\"font-size:36px;\">THE END</div><div style=\"font-size:7.5px;letter-spacing:2px;margin-top:8px;white-space:nowrap;\">A CUTEFUNNYCREATURES PICTURE</div>"))));
SCN_31 = Arr(Arr(((V)(8.6)), ((V)(14.2))), Arr(((V)(16.4)), ((V)(30D))), Arr(((V)(31.6)), ((V)(48D))), Arr(((V)(50.4)), ((V)(56.2))));
beatsOf_34 = Fn((V _arrowThis1037, int _argc1030, V S_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
return Fn((V _arrowThis1045, int _argc1038, V t_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
{
foreach (V _k1046 in new JsIter(S_1036)) {
V a_1047 = default;
V b_1048 = default;
V B_1049 = default;
{ V _t1050 = ListOf(_k1046);
{ V _t1051 = GetIdx(_t1050, 0D);
a_1047 = _t1051; }
{ V _t1052 = GetIdx(_t1050, 1D);
b_1048 = _t1052; }
{ V _t1053 = GetIdx(_t1050, 2D);
B_1049 = _t1053; }
}
if ((Ge(t_1044, a_1047) && Lt(t_1044, b_1048))) {
double x_1054 = 0;
x_1054 = ((ToNum(t_1044) - ToNum(a_1047)) / ToNum(B_1049));
return NewObj(3).Put("n", ((V)(System.Math.Floor(x_1054)))).Put("ph", ((V)((x_1054 - System.Math.Floor(x_1054))))).Put("amp", ((V)((LtN(B_1049, 0.3) ? 1D : 0.7)))).V;
}
}
}
return V.Null;
return default;
}, 1, "", true);
}, 1, "", true);
list_35 = Arr(NewObj(9).Put("id", ((V)("cake"))).Put("tier", ((V)(1D))).Put("title", ((V)("The Great Cake Caper"))).Put("dur", ((V)(60D))).Put("old", (true ? V.True : V.False)).Put("mk", cakeCaper_32).Put("score", cakeScore_33).Put("beat", Call(beatsOf_34, V.Undef, Arr(Arr(((V)(3D)), ((V)(16.4)), ((V)(0.4))), Arr(((V)(16.4)), ((V)(20.3)), ((V)(0.6))), Arr(((V)(23.9)), ((V)(29.3)), ((V)(0.6))), Arr(((V)(31.6)), ((V)(39.4)), ((V)(0.25))), Arr(((V)(46.4)), ((V)(48D)), ((V)(0.4))), Arr(((V)(50.4)), ((V)(55.6)), ((V)(0.4)))))).Put("cues", Arr(Arr(((V)(20.6)), ((V)("laugh"))), Arr(((V)(24.3)), ((V)("laugh"))), Arr(((V)(27.7)), ((V)("laugh"))), Arr(((V)(29.6)), ((V)("gasp"))), Arr(((V)(37.1)), ((V)("laugh"))), Arr(((V)(39.7)), ((V)("laugh"))), Arr(((V)(41.8)), ((V)("gasp"))), Arr(((V)(46.4)), ((V)("cheer"))), Arr(((V)(53.5)), ((V)("cheer"))), Arr(((V)(55.4)), ((V)("laugh"))), Arr(((V)(59.3)), ((V)("laugh"))))).V, NewObj(4).Put("id", ((V)("moonpie"))).Put("tier", ((V)(2D))).Put("title", ((V)("Who Ate the Moon Pie?"))).Put("dur", ((V)(120D))).V, NewObj(4).Put("id", ((V)("lantern"))).Put("tier", ((V)(3D))).Put("title", ((V)("The Lantern of Lost Woods"))).Put("dur", ((V)(180D))).V, NewObj(4).Put("id", ((V)("trek"))).Put("tier", ((V)(4D))).Put("title", ((V)("Squad Trek: Mission to Planet Sprinkle"))).Put("dur", ((V)(240D))).V, NewObj(4).Put("id", ((V)("musical"))).Put("tier", ((V)(5D))).Put("title", ((V)("Squish Squad: The Musical"))).Put("dur", ((V)(300D))).V);
def_37 = Fn((V _arrowThis1063, int _argc1055, V id_1061, V o_1062, V _a1059, V _a1060, V[] _rest1056) => {
V m_1064 = default;
m_1064 = InvokeC(list_35, "find", ref _ic[310], Fn((V _arrowThis1072, int _argc1065, V x_1071, V _a1068, V _a1069, V _a1070, V[] _rest1066) => {
return (SEq(GetC(x_1071, "id", ref _ic[309]), id_1061) ? V.True : V.False);
}, 1, "", true));
if (Truthy(m_1064)) {
Object_assign(m_1064, o_1062);
Set(m_1064, "_rec", V.Null);
}
return default;
}, 2, "", true);
Set(G("window"), "SquadMovies", NewObj(4).Put("list", list_35).Put("look", look_27).Put("record", record_36).Put("def", def_37).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
