// movies.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movies_js
    {

        // mtof (movies.js:25), called directly
        static double H115(double m_116) { return (440D * Pow(2D, ((m_116 - 69D) / 12D))); }
        // lerp (movies.js:7), called directly
        static double H537(double a_538, double b_539, double u_540) { return (a_538 + ((b_539 - a_538) * u_540)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(228);
_mc = NewMC(164);
_sh = new Shape[82];
_ln = new string[][] {
new string[] { "type", "vol", "at" },
new string[] { "vol", "at" },
new string[] { "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "to", "slide", "type", "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "to", "slide", "vol" },
new string[] { "f", "vol" },
new string[] { "ft", "f", "fTo", "q", "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "to", "slide", "type", "vol", "at" },
new string[] { "piano", "chord", "thud", "tok", "whistle", "splat", "crash", "whoosh", "chirp", "slurp" },
new string[] { "r" },
new string[] { "y", "sy", "sx" },
new string[] { "r" },
new string[] { "r" },
new string[] { "y" },
new string[] { "y" },
new string[] { "y" },
new string[] { "r" },
new string[] { "r", "sx", "sy" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r", "sy" },
new string[] { "v", "x", "y", "r", "sx" },
new string[] { "r" },
new string[] { "r", "sx", "sy" },
new string[] { "y" },
new string[] { "y", "r" },
new string[] { "sx", "sy" },
new string[] { "r" },
new string[] { "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r" },
new string[] { "r" },
new string[] { "y", "r" },
new string[] { "y", "sx", "sy" },
new string[] { "y", "r" },
new string[] { "v", "x", "y", "sx", "sy" },
new string[] { "x", "yb", "r" },
new string[] { "x", "yb" },
new string[] { "x", "yb" },
new string[] { "x", "yb", "r" },
new string[] { "x", "yb", "r" },
new string[] { "x", "yb", "r", "sx", "sy" },
new string[] { "x", "y", "r" },
new string[] { "x", "y", "r" },
new string[] { "x", "y", "r" },
new string[] { "x", "y", "r" },
new string[] { "rgb", "lit" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "v", "x", "y", "r" },
new string[] { "v", "x", "y", "r", "run" },
new string[] { "v", "x", "y", "r" },
new string[] { "root", "upd" },
new string[] { "vol" },
new string[] { "f", "vol" },
new string[] { "f", "vol" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "ft", "f", "vol" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "to", "slide", "vol" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "f", "vol" },
new string[] { "tone", "noise" },
new string[] { "lin", "in", "out", "io", "back" },
new string[] { "n", "ph", "amp" },
new string[] { "id", "tier", "title", "dur", "old", "mk", "score", "beat", "cues" },
new string[] { "id", "tier", "title", "dur" },
new string[] { "id", "tier", "title", "dur" },
new string[] { "id", "tier", "title", "dur" },
new string[] { "id", "tier", "title", "dur" },
new string[] { "list", "look", "record", "def" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc926 = _mc;
IC[] _ic925 = _ic;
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
MC[] _mc51 = _mc;
IC[] _ic50 = _ic;
V n_49 = default;
if (_self38.IsNullish) _self38 = GlobalV;
n_49 = InvokeC(GV("document", ref _ic50[0]), "createElement", ref _mc51[0], tag_45);
if (Truthy(css_46)) {
SetC(GetC(n_49, "style", ref _ic50[1]), "cssText", css_46, ref _ic50[2]);
}
if (!html_48.IsNullish) {
SetC(n_49, "innerHTML", html_48, ref _ic50[3]);
}
if (Truthy(parent_47)) {
InvokeC(parent_47, "appendChild", ref _mc51[1], n_49);
}
return n_49;
return default;
}, 4, "el", false);
actor_16 = Fn((V _self52, int _argc53, V p_59, V k_60, V w_61, V _a58, V[] _rest54) => {
MC[] _mc74 = _mc;
IC[] _ic63 = _ic;
V n_62 = default;
if (_self52.IsNullish) _self52 = GlobalV;
n_62 = Call(el_14, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_61).S("px;height:").V(w_61).S("px;transform-origin:50% 94%;display:none;").End())), p_59);
SetC(n_62, "alt", ((V)("")), ref _ic63[4]);
SetC(n_62, "draggable", (false ? V.True : V.False), ref _ic63[5]);
SetC(n_62, "_k", k_60, ref _ic63[6]);
SetC(n_62, "_w", w_61, ref _ic63[7]);
SetC(n_62, "_v", ((V)("")), ref _ic63[8]);
InvokeC(Arr(((V)("front")), ((V)("left")), ((V)("right"))), "forEach", ref _mc74[2], Fn((V _arrowThis71, int _argc64, V v_70, V _a67, V _a68, V _a69, V[] _rest65) => {
IC[] _ic73 = _ic;
V i_72 = default;
i_72 = New(GV("Image", ref _ic73[9]));
SetC(i_72, "src", Call(art_15, V.Undef, k_60, v_70), ref _ic73[10]);
return default;
}, 1, "", true));
return n_62;
return default;
}, 3, "actor", false);
pose_17 = Fn((V _self75, int _argc76, V n_82, V s_83, V _a80, V _a81, V[] _rest77) => {
MC[] _mc89 = _mc;
IC[] _ic87 = _ic;
V w_84 = default;
double ra_85 = 0;
double ly_86 = 0;
if (_self75.IsNullish) _self75 = GlobalV;
if (!(Truthy(s_83))) {
if (!SEqS(GetC(GetC(n_82, "style", ref _ic87[11]), "display", ref _ic87[12]), "none")) {
SetC(GetC(n_82, "style", ref _ic87[13]), "display", ((V)("none")), ref _ic87[14]);
}
return default;
}
if (!SEq(GetC(n_82, "_v", ref _ic87[15]), GetC(s_83, "v", ref _ic87[16]))) {
SetC(n_82, "_v", GetC(s_83, "v", ref _ic87[17]), ref _ic87[18]);
SetC(n_82, "src", Call(art_15, V.Undef, GetC(n_82, "_k", ref _ic87[19]), GetC(s_83, "v", ref _ic87[20])), ref _ic87[21]);
}
w_84 = GetC(n_82, "_w", ref _ic87[22]);
ra_85 = ((Min(90D, System.Math.Abs(ToNum((GetC(s_83, "r", ref _ic87[23]) is var _t88 && Truthy(_t88) ? _t88 : ((V)(0D)))))) * System.Math.PI) / 180D);
ly_86 = ((Pow(FdLibm.Sin(ra_85), 2D) * ToNum(w_84)) * 0.4);
SetC(GetC(n_82, "style", ref _ic87[24]), "display", ((V)("block")), ref _ic87[25]);
SetC(GetC(n_82, "style", ref _ic87[31]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(s_83, "x", ref _ic87[26])) - (ToNum(w_84) / 2D)))), "toFixed", ref _mc89[3], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(s_83, "y", ref _ic87[27])) - ly_86) - (ToNum(w_84) * 0.94)))), "toFixed", ref _mc89[4], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(s_83, "r", ref _ic87[28]) is var _t90 && Truthy(_t90) ? _t90 : ((V)(0D))), "toFixed", ref _mc89[5], ((V)(2D)))).S("deg) scale(").V(InvokeC((GetC(s_83, "sx", ref _ic87[29]) is var _t91 && Truthy(_t91) ? _t91 : ((V)(1D))), "toFixed", ref _mc89[6], ((V)(3D)))).S(",").V(InvokeC((GetC(s_83, "sy", ref _ic87[30]) is var _t92 && Truthy(_t92) ? _t92 : ((V)(1D))), "toFixed", ref _mc89[7], ((V)(3D)))).S(")").End())), ref _ic87[32]);
return default;
}, 2, "pose", false);
kit_22 = Fn((V _self93, int _argc94, V Q_100, V _a97, V _a98, V _a99, V[] _rest95) => {
V I_101 = default;
if (_self93.IsNullish) _self93 = GlobalV;
I_101 = Lit(ref _sh[12], _ln[12], Fn((V _arrowThis114, int _argc102, V t_108, V m_109, V _a106, V _a107, V[] _rest103) => {
MC[] _mc117 = _mc;
V d_111 = default;
V v_113 = default;
{ V _t110 = _a106; if (_t110.IsUndef) _t110 = ((V)(0.3));
d_111 = _t110; }
{ V _t112 = _a107; if (_t112.IsUndef) _t112 = ((V)(0.1));
v_113 = _t112; }
InvokeC(Q_100, "tone", ref _mc117[8], t_108, ((V)(H115(ToNum(m_109)))), d_111, Lit(ref _sh[0], _ln[0], ((V)("triangle")), v_113, ((V)(0.003))));
InvokeC(Q_100, "tone", ref _mc117[9], t_108, ((V)((H115(ToNum(m_109)) * 1.004))), ((V)((ToNum(d_111) * 0.8))), Lit(ref _sh[1], _ln[1], ((V)((ToNum(v_113) * 0.55))), ((V)(0.003))));
InvokeC(Q_100, "tone", ref _mc117[10], t_108, ((V)((H115(ToNum(m_109)) * 2D))), ((V)((ToNum(d_111) * 0.3))), Lit(ref _sh[2], _ln[2], ((V)((ToNum(v_113) * 0.16))), ((V)(0.002))));
return default;
}, 4, "piano", true), Fn((V _arrowThis130, int _argc118, V t_124, V ms_125, V d_126, V v_127, V[] _rest119) => {
MC[] _mc141 = _mc;
V roll_129 = default;
{ V _t128 = (_argc118 > 4 ? _rest119[0] : V.Undef); if (_t128.IsUndef) _t128 = ((V)(0D));
roll_129 = _t128; }
return InvokeC(ms_125, "forEach", ref _mc141[12], Fn((V _arrowThis139, int _argc131, V m_137, V i_138, V _a135, V _a136, V[] _rest132) => {
MC[] _mc140 = _mc;
return InvokeC(I_101, "piano", ref _mc140[11], Add(t_124, ((V)((ToNum(i_138) * ToNum(roll_129))))), m_137, d_126, v_127);
}, 2, "", true));
}, 5, "chord", true), Fn((V _arrowThis151, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc152 = _mc;
V v_150 = default;
{ V _t149 = _a145; if (_t149.IsUndef) _t149 = ((V)(0.45));
v_150 = _t149; }
return InvokeC(Q_100, "tone", ref _mc152[13], t_148, ((V)(120D)), ((V)(0.2)), Lit(ref _sh[3], _ln[3], ((V)(48D)), ((V)(0.12)), v_150, ((V)(0.002))));
}, 2, "thud", true), Fn((V _arrowThis162, int _argc153, V t_159, V _a156, V _a157, V _a158, V[] _rest154) => {
MC[] _mc163 = _mc;
V v_161 = default;
{ V _t160 = _a156; if (_t160.IsUndef) _t160 = ((V)(0.14));
v_161 = _t160; }
return InvokeC(Q_100, "tone", ref _mc163[14], t_159, ((V)(880D)), ((V)(0.05)), Lit(ref _sh[4], _ln[4], ((V)(600D)), ((V)(0.04)), ((V)("triangle")), v_161, ((V)(0.001))));
}, 2, "tok", true), Fn((V _arrowThis176, int _argc164, V t_170, V f0_171, V f1_172, V d_173, V[] _rest165) => {
MC[] _mc177 = _mc;
V v_175 = default;
{ V _t174 = (_argc164 > 4 ? _rest165[0] : V.Undef); if (_t174.IsUndef) _t174 = ((V)(0.08));
v_175 = _t174; }
return InvokeC(Q_100, "tone", ref _mc177[15], t_170, f0_171, d_173, Lit(ref _sh[5], _ln[5], f1_172, d_173, v_175, ((V)(0.03))));
}, 5, "whistle", true), Fn((V _arrowThis185, int _argc178, V t_184, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc186 = _mc;
InvokeC(Q_100, "noise", ref _mc186[16], t_184, ((V)(0.35)), Lit(ref _sh[6], _ln[6], ((V)("lowpass")), ((V)(2200D)), ((V)(180D)), ((V)(0.38)), ((V)(0.002))));
InvokeC(Q_100, "tone", ref _mc186[17], t_184, ((V)(170D)), ((V)(0.22)), Lit(ref _sh[7], _ln[7], ((V)(55D)), ((V)(0.18)), ((V)(0.28))));
return default;
}, 1, "splat", true), Fn((V _arrowThis196, int _argc187, V t_193, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc197 = _mc;
V v_195 = default;
{ V _t194 = _a190; if (_t194.IsUndef) _t194 = ((V)(0.14));
v_195 = _t194; }
return InvokeC(Q_100, "noise", ref _mc197[18], t_193, ((V)(1.2)), Lit(ref _sh[8], _ln[8], ((V)(4200D)), v_195));
}, 2, "crash", true), Fn((V _arrowThis209, int _argc198, V t_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc210 = _mc;
V d_206 = default;
V v_208 = default;
{ V _t205 = _a201; if (_t205.IsUndef) _t205 = ((V)(0.4));
d_206 = _t205; }
{ V _t207 = _a202; if (_t207.IsUndef) _t207 = ((V)(0.09));
v_208 = _t207; }
return InvokeC(Q_100, "noise", ref _mc210[19], t_204, d_206, Lit(ref _sh[9], _ln[9], ((V)("bandpass")), ((V)(700D)), ((V)(3200D)), ((V)(1.1)), v_208, ((V)((ToNum(d_206) * 0.4)))));
}, 3, "whoosh", true), Fn((V _arrowThis220, int _argc211, V t_217, V _a214, V _a215, V _a216, V[] _rest212) => {
MC[] _mc221 = _mc;
V v_219 = default;
{ V _t218 = _a214; if (_t218.IsUndef) _t218 = ((V)(0.05));
v_219 = _t218; }
return InvokeC(Q_100, "tone", ref _mc221[20], t_217, ((V)(2300D)), ((V)(0.09)), Lit(ref _sh[10], _ln[10], ((V)(3300D)), ((V)(0.07)), v_219, ((V)(0.004))));
}, 2, "chirp", true), Fn((V _arrowThis231, int _argc222, V t_228, V _a225, V _a226, V _a227, V[] _rest223) => {
MC[] _mc232 = _mc;
V v_230 = default;
{ V _t229 = _a225; if (_t229.IsUndef) _t229 = ((V)(0.1));
v_230 = _t229; }
return InvokeC(Q_100, "tone", ref _mc232[21], t_228, ((V)(420D)), ((V)(0.28)), Lit(ref _sh[11], _ln[11], ((V)(1500D)), ((V)(0.24)), ((V)("triangle")), v_230, ((V)(0.01))));
}, 2, "slurp", true));
return I_101;
return default;
}, 1, "kit", false);
rag_25 = Fn((V _self233, int _argc234, V I_240, V t0_241, V t1_242, V B_243, V[] _rest235) => {
MC[] _mc255 = _mc;
V v_244 = default;
V bar0_246 = default;
if (_self233.IsNullish) _self233 = GlobalV;
v_244 = (_argc234 > 4 ? _rest235[0] : V.Undef);
{ V _t245 = (_argc234 > 5 ? _rest235[1] : V.Undef); if (_t245.IsUndef) _t245 = ((V)(0D));
bar0_246 = _t245; }
{
V b_247 = default;
V t_248 = default;
b_247 = bar0_246;
t_248 = t0_241;
while (true) {
V t_248_it = t_248;
if (!(LtN(t_248_it, (ToNum(t1_242) - 0.01)))) break;
double k_250 = 0;
V ch_251 = default;
k_250 = (ToNum(b_247) % 8D);
ch_251 = GetIdx(RCH_23, k_250);
{
double j_252 = 0;
j_252 = 0D;
while (true) {
if (!((j_252 < 4D))) break;
V tj_254 = default;
tj_254 = Add(t_248_it, ((V)((j_252 * ToNum(B_243)))));
if (Ge(tj_254, t1_242)) {
break;
}
if (((j_252 % 2D) == 0D)) {
InvokeC(I_240, "piano", ref _mc255[22], tj_254, GetIdx(ch_251, (j_252 / 2D)), ((V)((ToNum(B_243) * 0.95))), ((V)((ToNum(v_244) * 1.15))));
} else {
InvokeC(I_240, "chord", ref _mc255[23], tj_254, GetI(ch_251, 2), ((V)((ToNum(B_243) * 0.5))), ((V)((ToNum(v_244) * 0.42))));
}
j_252++;
}
}
InvokeC(GetIdx(RMEL_24, k_250), "forEach", ref _mc255[25], Fn((V _arrowThis269, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc271 = _mc;
V tm_270 = default;
V o_264 = default;
V m_266 = default;
V d_268 = default;
{ V _t262 = ListOf(_a258);
{ V _t263 = GetIdx(_t262, 0D);
o_264 = _t263; }
{ V _t265 = GetIdx(_t262, 1D);
m_266 = _t265; }
{ V _t267 = GetIdx(_t262, 2D);
d_268 = _t267; }
}
tm_270 = Add(t_248_it, ((V)((ToNum(o_264) * ToNum(B_243)))));
if (Lt(tm_270, t1_242)) {
InvokeC(I_240, "piano", ref _mc271[24], tm_270, m_266, ((V)(((ToNum(d_268) * ToNum(B_243)) * 1.15))), ((V)((ToNum(v_244) * 0.85))));
}
return default;
}, 1, "", true));
t_248 = t_248_it;
PostInc(ref b_247, 1D);
t_248 = Add(t_248, ((V)((4D * ToNum(B_243)))));
}
}
return default;
}, 6, "rag", false);
sneak_26 = Fn((V _self272, int _argc273, V I_279, V t0_280, V t1_281, V B_282, V[] _rest274) => {
MC[] _mc288 = _mc;
V W_284 = default;
double i_285 = 0;
V v_283 = default;
if (_self272.IsNullish) _self272 = GlobalV;
v_283 = (_argc273 > 4 ? _rest274[0] : V.Undef);
W_284 = Arr(((V)(45D)), ((V)(48D)), ((V)(52D)), ((V)(51D)), ((V)(50D)), ((V)(49D)), ((V)(48D)), ((V)(47D)));
i_285 = 0D;
{
V t_286 = default;
t_286 = t0_280;
while (true) {
if (!(LtN(t_286, (ToNum(t1_281) - 0.01)))) break;
InvokeC(I_279, "piano", ref _mc288[26], t_286, GetIdx(W_284, (i_285 % 8D)), ((V)(0.13)), v_283);
if (NumTruthy((i_285 % 2D))) {
InvokeC(I_279, "piano", ref _mc288[27], Add(t_286, ((V)((ToNum(B_282) / 2D)))), Add(GetIdx(W_284, (i_285 % 8D)), ((V)(12D))), ((V)(0.08)), ((V)((ToNum(v_283) * 0.4))));
}
t_286 = Add(t_286, B_282);
i_285++;
}
}
return default;
}, 5, "sneak", false);
look_27 = Fn((V _self289, int _argc290, V tier_296, V st_297, V film_298, V _a295, V[] _rest291) => {
MC[] _mc318 = _mc;
IC[] _ic317 = _ic;
V L_299 = default;
V top_300 = default;
if (_self289.IsNullish) _self289 = GlobalV;
L_299 = NewObj(1).Put("upd", Fn((V _self301, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
if (_self301.IsNullish) _self301 = GlobalV;

return default;
}, 0, "upd", false)).V;
top_300 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;pointer-events:none;")), st_297);
if (LeN(tier_296, 1D)) {
V folds_308 = default;
V cv_309 = default;
V cx_310 = default;
V img_311 = default;
V fl_312 = default;
V sc_313 = default;
V hair_314 = default;
V last_315 = default;
V hairT_316 = default;
SetC(GetC(film_298, "style", ref _ic317[33]), "filter", ((V)("blur(0.35px)")), ref _ic317[34]);
folds_308 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:-20px;background:linear-gradient(103deg,rgba(0,0,0,0) 0 14%,rgba(0,0,0,0.13) 18%,rgba(255,255,255,0.07) 22%,rgba(0,0,0,0) 27% 52%,rgba(0,0,0,0.11) 57%,rgba(255,255,255,0.06) 61%,rgba(0,0,0,0) 66% 80%,rgba(0,0,0,0.09) 86%,rgba(0,0,0,0) 92%),linear-gradient(8deg,rgba(0,0,0,0) 0 60%,rgba(0,0,0,0.08) 70%,rgba(0,0,0,0) 78%);")), top_300);
cv_309 = Call(el_14, V.Undef, ((V)("canvas")), ((V)("position:absolute;inset:0;width:100%;height:100%;opacity:0.3;mix-blend-mode:overlay;")), top_300);
SetC(cv_309, "width", ((V)(96D)), ref _ic317[35]);
SetC(cv_309, "height", ((V)(54D)), ref _ic317[36]);
cx_310 = InvokeC(cv_309, "getContext", ref _mc318[28], ((V)("2d")));
img_311 = InvokeC(cx_310, "createImageData", ref _mc318[29], ((V)(96D)), ((V)(54D)));
fl_312 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#000;opacity:0;")), top_300);
sc_313 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc318[30], Fn((V _arrowThis325, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:0;width:1px;height:180px;background:rgba(250,240,220,0.55);display:none;")), top_300);
}, 0, "", true));
hair_314 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:250px;top:120px;width:60px;height:60px;display:none;")), top_300, ((V)("<svg viewBox=\"0 0 60 60\" width=\"60\" height=\"60\"><path d=\"M58 58 C40 50 46 30 30 26 S12 18 6 4\" stroke=\"#1a120a\" stroke-width=\"0.8\" fill=\"none\" opacity=\"0.7\"></path></svg>")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:radial-gradient(ellipse at 50% 50%,rgba(0,0,0,0) 52%,rgba(0,0,0,0.5) 100%);")), top_300);
last_315 = ((V)(0D));
hairT_316 = ((V)(0D));
SetC(L_299, "upd", Fn((V _arrowThis333, int _argc326, V now_332, V _a329, V _a330, V _a331, V[] _rest327) => {
MC[] _mc339 = _mc;
IC[] _ic335 = _ic;
V d_334 = default;
if (((ToNum(now_332) - ToNum(last_315)) < 83D)) {
return default;
}
last_315 = now_332;
d_334 = GetC(img_311, "data", ref _ic335[37]);
{
double i_336 = 0;
i_336 = 0D;
while (true) {
if (!(Lt(((V)(i_336)), GetLen(d_334)))) break;
double g_338 = 0;
g_338 = (ToNum(InvokeC(GV("Math", ref _ic335[38]), "random", ref _mc339[31])) * 255D);
SetIdx(d_334, i_336, SetIdx(d_334, (i_336 + 1D), SetIdx(d_334, (i_336 + 2D), ((V)(g_338)))));
SetIdx(d_334, (i_336 + 3D), ((V)(255D)));
i_336 = (i_336 + 4D);
}
}
InvokeC(cx_310, "putImageData", ref _mc339[32], img_311, ((V)(0D)), ((V)(0D)));
SetC(GetC(fl_312, "style", ref _ic335[40]), "opacity", InvokeC(((V)((0.03 + (ToNum(InvokeC(GV("Math", ref _ic335[39]), "random", ref _mc339[33])) * 0.1)))), "toFixed", ref _mc339[34], ((V)(3D))), ref _ic335[41]);
SetC(GetC(film_298, "style", ref _ic335[45]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(((ToNum(InvokeC(GV("Math", ref _ic335[42]), "random", ref _mc339[35])) - 0.5) * 1.4))), "toFixed", ref _mc339[36], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(InvokeC(GV("Math", ref _ic335[43]), "random", ref _mc339[37])) - 0.5) * 1.8))), "toFixed", ref _mc339[38], ((V)(2D)))).S("px) rotate(").V(InvokeC(((V)(((ToNum(InvokeC(GV("Math", ref _ic335[44]), "random", ref _mc339[39])) - 0.5) * 0.3))), "toFixed", ref _mc339[40], ((V)(2D)))).S("deg)").End())), ref _ic335[46]);
SetC(GetC(folds_308, "style", ref _ic335[47]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(now_332) / 2300D)) * 4D))), "toFixed", ref _mc339[41], ((V)(1D)))).S("px,").V(InvokeC(((V)((FdLibm.Sin((ToNum(now_332) / 3100D)) * 2D))), "toFixed", ref _mc339[42], ((V)(1D)))).S("px)").End())), ref _ic335[48]);
InvokeC(sc_313, "forEach", ref _mc339[46], Fn((V _arrowThis347, int _argc340, V s_346, V _a343, V _a344, V _a345, V[] _rest341) => {
MC[] _mc350 = _mc;
IC[] _ic349 = _ic;
V on_348 = default;
on_348 = (LtN(InvokeC(GV("Math", ref _ic349[49]), "random", ref _mc350[43]), 0.28) ? V.True : V.False);
SetC(GetC(s_346, "style", ref _ic349[50]), "display", ((V)((Truthy(on_348) ? "block" : "none"))), ref _ic349[51]);
if (Truthy(on_348)) {
SetC(GetC(s_346, "style", ref _ic349[53]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(InvokeC(GV("Math", ref _ic349[52]), "random", ref _mc350[44])) * 320D))), "toFixed", ref _mc350[45], ((V)(0D)))).S("px").End())), ref _ic349[54]);
}
return default;
}, 1, "", true));
if (Gt(now_332, hairT_316)) {
hairT_316 = Add(Add(now_332, ((V)(3000D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic335[55]), "random", ref _mc339[47])) * 5000D))));
SetC(GetC(hair_314, "style", ref _ic335[57]), "display", ((V)((LtN(InvokeC(GV("Math", ref _ic335[56]), "random", ref _mc339[48]), 0.35) ? "block" : "none"))), ref _ic335[58]);
}
return default;
}, 1, "", true), ref _ic317[59]);
} else {
if (SEqN(tier_296, 2D)) {
V roll_351 = default;
SetC(GetC(film_298, "style", ref _ic317[60]), "filter", ((V)("saturate(1.25) blur(0.3px)")), ref _ic317[61]);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:repeating-linear-gradient(0deg,rgba(0,0,0,0.2) 0 1px,rgba(0,0,0,0) 1px 3px);")), top_300);
roll_351 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;width:100%;height:26px;background:linear-gradient(rgba(255,255,255,0),rgba(255,255,255,0.08),rgba(255,255,255,0));")), top_300);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;border-radius:10px;box-shadow:inset 0 0 22px 6px rgba(0,0,0,0.6);")), top_300);
SetC(L_299, "upd", Fn((V _arrowThis359, int _argc352, V now_358, V _a355, V _a356, V _a357, V[] _rest353) => {
MC[] _mc360 = _mc;
IC[] _ic361 = _ic;
SetC(GetC(roll_351, "style", ref _ic361[62]), "top", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(now_358) / 6000D) % 1D) * 230D) - 30D))), "toFixed", ref _mc360[49], ((V)(1D)))).S("px").End())), ref _ic361[63]);
SetC(GetC(film_298, "style", ref _ic361[66]), "transform", ((V)((LtN(InvokeC(GV("Math", ref _ic361[65]), "random", ref _mc360[52]), 0.01) ? JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(((ToNum(InvokeC(GV("Math", ref _ic361[64]), "random", ref _mc360[50])) - 0.5) * 3D))), "toFixed", ref _mc360[51], ((V)(1D)))).S("px)").End() : ""))), ref _ic361[67]);
return default;
}, 1, "", true), ref _ic317[68]);
} else {
if (SEqN(tier_296, 4D)) {
SetC(GetC(film_298, "style", ref _ic317[69]), "filter", ((V)("contrast(1.06) saturate(1.1)")), ref _ic317[70]);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:100%;height:10px;background:#000;")), top_300);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;bottom:0;width:100%;height:10px;background:#000;")), top_300);
} else {
if (GeN(tier_296, 5D)) {
V edge_362 = default;
V sheen_363 = default;
SetC(GetC(film_298, "style", ref _ic317[71]), "filter", ((V)("contrast(1.04) saturate(1.15) brightness(1.03)")), ref _ic317[72]);
edge_362 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), top_300);
sheen_363 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:-20px;width:60px;height:220px;background:linear-gradient(90deg,rgba(255,255,255,0),rgba(255,255,255,0.14),rgba(255,255,255,0));transform:rotate(18deg);")), top_300);
SetC(L_299, "upd", Fn((V _arrowThis371, int _argc364, V now_370, V _a367, V _a368, V _a369, V[] _rest365) => {
MC[] _mc373 = _mc;
IC[] _ic374 = _ic;
double h_372 = 0;
h_372 = ((ToNum(now_370) / 20D) % 360D);
SetC(GetC(edge_362, "style", ref _ic374[73]), "boxShadow", ((V)(JsStrBuf.Begin().S("inset 0 0 12px 2px hsla(").V(InvokeC(((V)(h_372)), "toFixed", ref _mc373[53], ((V)(0D)))).S(",90%,70%,0.55),inset 0 0 3px 1px hsla(").V(InvokeC(((V)(((h_372 + 120D) % 360D))), "toFixed", ref _mc373[54], ((V)(0D)))).S(",90%,75%,0.6)").End())), ref _ic374[74]);
SetC(GetC(sheen_363, "style", ref _ic374[75]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(now_370) / 5000D) % 1D) * 520D) - 100D))), "toFixed", ref _mc373[55], ((V)(0D)))).S("px").End())), ref _ic374[76]);
return default;
}, 1, "", true), ref _ic317[77]);
}
}
}
}
return L_299;
return default;
}, 3, "look", false);
cakeCaper_32 = Fn((V _self375, int _argc376, V _a378, V _a379, V _a380, V _a381, V[] _rest377) => {
MC[] _mc652 = _mc;
IC[] _ic696 = _ic;
V root_382 = default;
V film_383 = default;
V ld_384 = default;
V ldW_385 = default;
V ldN_386 = default;
V cd_387 = default;
V cdT_388 = default;
V cdI_389 = default;
V sc_390 = default;
V set_391 = default;
V win_392 = default;
V clk_393 = default;
V hM_394 = default;
V hH_395 = default;
V pie_396 = default;
V bulb_397 = default;
V shade_398 = default;
V tsh_399 = default;
V tb_400 = default;
V ck_401 = default;
V flame_402 = default;
V bite1_403 = default;
V bite2_404 = default;
V cksh_405 = default;
V shd_406 = default;
V chef_407 = default;
V fry_408 = default;
V cak_409 = default;
V sil_410 = default;
V peel_411 = default;
V splat_412 = default;
V mark_413 = default;
V hearts_414 = default;
V stars_415 = default;
V dust_416 = default;
V lines_417 = default;
V slices_418 = default;
V burn_419 = default;
V flap_420 = default;
V bar_421 = default;
V walk_422 = default;
V run_423 = default;
V stand_424 = default;
V chefAt_425 = default;
V fryAt_426 = default;
V cakAt_427 = default;
V upd_428 = default;
if (_self375.IsNullish) _self375 = GlobalV;
chefAt_425 = Fn((V _self429, int _argc430, V t_436, V _a433, V _a434, V _a435, V[] _rest431) => {
IC[] _ic437 = _ic;
if (_self429.IsNullish) _self429 = GlobalV;
if ((GeN(t_436, 8.6) && LtN(t_436, 11D))) {
return Call(walk_422, V.Undef, t_436, ((V)(8.6)), ((V)(11D)), ((V)((-40D))), ((V)(122D)), ((V)("right")));
}
if ((GeN(t_436, 11D) && LtN(t_436, 11.6))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(122D)), Lit(ref _sh[13], _ln[13], ((V)(((-5D) * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_436, ((V)(11D)), ((V)(11.6)), GetC(E_10, "lin", ref _ic437[78]))))))))));
}
if ((GeN(t_436, 11.6) && LtN(t_436, 12.6))) {
V h_438 = default;
h_438 = Add(Call(hop_13, V.Undef, t_436, ((V)(11.7)), ((V)(0.38)), ((V)(8D))), Call(hop_13, V.Undef, t_436, ((V)(12.1)), ((V)(0.38)), ((V)(8D))));
return Call(stand_424, V.Undef, ((V)("front")), ((V)(122D)), Lit(ref _sh[14], _ln[14], ((V)((FY_28 - ToNum(h_438)))), ((V)((1D + (ToNum(h_438) * 0.008)))), ((V)((1D - (ToNum(h_438) * 0.006))))));
}
if ((GeN(t_436, 12.6) && LtN(t_436, 14.2))) {
return Call(walk_422, V.Undef, t_436, ((V)(12.6)), ((V)(14.2)), ((V)(122D)), ((V)(360D)), ((V)("right")));
}
if ((GeN(t_436, 23.8) && LtN(t_436, 24.8))) {
return Call(walk_422, V.Undef, t_436, ((V)(23.8)), ((V)(24.8)), ((V)((-40D))), ((V)(112D)), ((V)("right")));
}
if ((GeN(t_436, 24.8) && LtN(t_436, 25.6))) {
return Call(stand_424, V.Undef, ((V)("front")), ((V)(112D)), Lit(ref _sh[15], _ln[15], ((V)((FdLibm.Sin(((ToNum(t_436) - 24.8) * 9D)) * 4D)))));
}
if ((GeN(t_436, 25.6) && LtN(t_436, 26.3))) {
return Call(walk_422, V.Undef, t_436, ((V)(25.6)), ((V)(26.3)), ((V)(112D)), ((V)(210D)), ((V)("right")));
}
if ((GeN(t_436, 26.3) && LtN(t_436, 26.8))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(210D)), Lit(ref _sh[16], _ln[16], ((V)((10D * FdLibm.Sin((System.Math.PI * ToNum(Call(P_11, V.Undef, t_436, ((V)(26.35)), ((V)(26.7)), GetC(E_10, "lin", ref _ic437[79]))))))))));
}
if ((GeN(t_436, 26.8) && LtN(t_436, 27.5))) {
return Call(walk_422, V.Undef, t_436, ((V)(26.8)), ((V)(27.5)), ((V)(210D)), ((V)(190D)), ((V)("left")), ((V)(1.5)));
}
if ((GeN(t_436, 27.5) && LtN(t_436, 28.1))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(190D)), Lit(ref _sh[17], _ln[17], ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_436, ((V)(27.5)), ((V)(0.22)), ((V)(5D)))))))));
}
if ((GeN(t_436, 28.1) && LtN(t_436, 28.7))) {
return Call(walk_422, V.Undef, t_436, ((V)(28.1)), ((V)(28.7)), ((V)(190D)), ((V)(172D)), ((V)("left")), ((V)(1.5)));
}
if ((GeN(t_436, 28.7) && LtN(t_436, 29.4))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(172D)), Lit(ref _sh[18], _ln[18], ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_436, ((V)(28.7)), ((V)(0.22)), ((V)(5D)))))))));
}
if ((GeN(t_436, 29.4) && LtN(t_436, 30D))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(172D)), Lit(ref _sh[19], _ln[19], ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_436, ((V)(29.5)), ((V)(0.35)), ((V)(10D)))))))));
}
if ((GeN(t_436, 31.6) && LtN(t_436, 33.6))) {
return Call(run_423, V.Undef, t_436, ((V)(31.6)), ((V)(33.6)), ((V)(420D)), ((V)((-50D))));
}
if ((GeN(t_436, 33.8) && LtN(t_436, 35.4))) {
return Call(run_423, V.Undef, t_436, ((V)(33.8)), ((V)(35.4)), ((V)((-50D))), ((V)(370D)));
}
if ((GeN(t_436, 35.9) && LtN(t_436, 36.85))) {
return Call(run_423, V.Undef, t_436, ((V)(35.9)), ((V)(36.85)), ((V)(380D)), ((V)(176D)));
}
if ((GeN(t_436, 36.85) && LtN(t_436, 37D))) {
return Call(stand_424, V.Undef, ((V)("left")), ((V)(176D)), Lit(ref _sh[20], _ln[20], ((V)((-8D)))));
}
if ((GeN(t_436, 37D) && LtN(t_436, 38.3))) {
double d_439 = 0;
double k_440 = 0;
d_439 = (ToNum(t_436) - 37D);
k_440 = FdLibm.Exp(((-d_439) * 6D));
return Call(stand_424, V.Undef, ((V)("left")), ((V)((176D + (6D * ToNum(Call(P_11, V.Undef, t_436, ((V)(37D)), ((V)(37.15)))))))), Lit(ref _sh[21], _ln[21], ((V)(((14D * FdLibm.Exp(((-d_439) * 3D))) * FdLibm.Cos((d_439 * 9D))))), ((V)((1D + (0.1 * k_440)))), ((V)((1D - (0.1 * k_440))))));
}
if ((GeN(t_436, 38.3) && LtN(t_436, 39.4))) {
return Call(run_423, V.Undef, t_436, ((V)(38.3)), ((V)(39.4)), ((V)(182D)), ((V)(128D)));
}
if ((GeN(t_436, 39.4) && LtN(t_436, 41.8))) {
V r_441 = default;
r_441 = (LtN(t_436, 40.1) ? Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(39.4)), ((V)(0D))), Arr(((V)(39.75)), ((V)(112D))), Arr(((V)(40.1)), ((V)(92D)))), GetC(E_10, "io", ref _ic437[80])) : ((V)(((GtN(t_436, 41.2) && LtN(t_436, 41.6)) ? (92D + (FdLibm.Sin(((ToNum(t_436) - 41.2) * 32D)) * 7D)) : 92D))));
return Lit(ref _sh[22], _ln[22], ((V)("left")), ((V)(128D)), ((V)(((FY_28 - ToNum(Call(hop_13, V.Undef, t_436, ((V)(39.4)), ((V)(0.7)), ((V)(26D))))) + (GeN(t_436, 40.1) ? 2D : 0D)))), r_441);
}
if ((GeN(t_436, 41.8) && LtN(t_436, 42.6))) {
return Lit(ref _sh[23], _ln[23], ((V)((LtN(t_436, 42.3) ? "left" : "front"))), ((V)(128D)), ((V)(FY_28)), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(41.8)), ((V)(92D))), Arr(((V)(42.4)), ((V)(0D)))), GetC(E_10, "io", ref _ic437[81])));
}
if ((GeN(t_436, 42.6) && LtN(t_436, 45D))) {
double ph_442 = 0;
ph_442 = (ToNum(t_436) * 12D);
return Lit(ref _sh[24], _ln[24], ((V)("front")), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(42.6)), ((V)(128D))), Arr(((V)(43.3)), ((V)(90D))), Arr(((V)(44D)), ((V)(200D))), Arr(((V)(44.6)), ((V)(104D))), Arr(((V)(45D)), ((V)(104D)))), GetC(E_10, "io", ref _ic437[82])), ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_442)) * 3D)))), ((V)((FdLibm.Sin(ph_442) * 5D))));
}
if ((GeN(t_436, 45D) && LtN(t_436, 46.8))) {
return Lit(ref _sh[25], _ln[25], ((V)("front")), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(45D)), ((V)(104D))), Arr(((V)(45.45)), ((V)(122D)))), GetC(E_10, "out", ref _ic437[83])), ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_436, ((V)(45D)), ((V)(0.45)), ((V)(12D))))))), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(45D)), ((V)(0D))), Arr(((V)(45.45)), ((V)(84D)))), GetC(E_10, "in", ref _ic437[84])));
}
if ((GeN(t_436, 46.8) && LtN(t_436, 48D))) {
return Lit(ref _sh[26], _ln[26], ((V)("front")), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(46.8)), ((V)(122D))), Arr(((V)(47.2)), ((V)(112D))))), ((V)((FY_28 - (GtN(t_436, 47.2) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_436) - 47.2) * System.Math.PI) / 0.4))) * 7D) : 0D)))), Call(kf_12, V.Undef, t_436, Arr(Arr(((V)(46.8)), ((V)(84D))), Arr(((V)(47.2)), ((V)(0D)))), GetC(E_10, "io", ref _ic437[85])));
}
if ((GeN(t_436, 50.4) && LtN(t_436, 56.2))) {
double h_443 = 0;
double lf_444 = 0;
h_443 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_436) - 50.4) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_436, 55.2) ? 1D : 0D));
lf_444 = (GeN(t_436, 55.3) ? FdLibm.Sin((ToNum(t_436) * 40D)) : 0D);
return Lit(ref _sh[27], _ln[27], ((V)("front")), ((V)(100D)), ((V)((FY_28 - h_443))), ((V)((lf_444 * 3D))), ((V)((1D + (0.04 * lf_444)))));
}
return V.Null;
return default;
}, 1, "chefAt", false);
fryAt_426 = Fn((V _self445, int _argc446, V t_452, V _a449, V _a450, V _a451, V[] _rest447) => {
MC[] _mc456 = _mc;
IC[] _ic465 = _ic;
if (_self445.IsNullish) _self445 = GlobalV;
if ((GeN(t_452, 16.4) && LtN(t_452, 19D))) {
double s_453 = 0;
double k_454 = 0;
double u_455 = 0;
s_453 = ((ToNum(t_452) - 16.4) / 0.52);
k_454 = Min(4D, System.Math.Floor(s_453));
u_455 = Min(1D, (s_453 - k_454));
return Lit(ref _sh[28], _ln[28], ((V)("left")), ((V)((350D - (30.8 * ToNum(Add(((V)(k_454)), InvokeC(E_10, "io", ref _mc456[56], ((V)(u_455))))))))), ((V)((FY_28 - (FdLibm.Sin((System.Math.PI * u_455)) * 9D)))), ((V)((7D - (FdLibm.Sin((System.Math.PI * u_455)) * 4D)))), ((V)(0.96)));
}
if ((GeN(t_452, 19D) && LtN(t_452, 19.9))) {
return Call(stand_424, V.Undef, ((V)((LtN(t_452, 19.35) ? "left" : (LtN(t_452, 19.7) ? "right" : "front")))), ((V)(196D)));
}
if ((GeN(t_452, 19.9) && LtN(t_452, 20.6))) {
return Call(stand_424, V.Undef, ((V)("left")), ((V)((196D - (6D * ToNum(Call(P_11, V.Undef, t_452, ((V)(19.9)), ((V)(20.3)))))))), Lit(ref _sh[29], _ln[29], ((V)((((-16D) * ToNum(Call(P_11, V.Undef, t_452, ((V)(19.9)), ((V)(20.25))))) * (1D - ToNum(Call(P_11, V.Undef, t_452, ((V)(20.45)), ((V)(20.6))))))))));
}
if ((GeN(t_452, 20.6) && LtN(t_452, 22.4))) {
double w_457 = 0;
w_457 = (LtN(t_452, 21.8) ? 1D : (1D - ToNum(Call(P_11, V.Undef, t_452, ((V)(21.8)), ((V)(22.2))))));
return Call(stand_424, V.Undef, ((V)("front")), ((V)(190D)), Lit(ref _sh[30], _ln[30], ((V)(((FdLibm.Sin((ToNum(t_452) * 13D)) * 6D) * w_457))), ((V)((1D + ((0.04 * FdLibm.Sin((ToNum(t_452) * 26D))) * w_457)))), ((V)((1D - ((0.04 * FdLibm.Sin((ToNum(t_452) * 26D))) * w_457))))));
}
if ((GeN(t_452, 22.4) && LtN(t_452, 22.9))) {
return Call(stand_424, V.Undef, ((V)("front")), ((V)(190D)), Lit(ref _sh[31], _ln[31], ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_452, ((V)(22.5)), ((V)(0.32)), ((V)(12D)))))))));
}
if ((GeN(t_452, 22.9) && LtN(t_452, 23.5))) {
return Call(run_423, V.Undef, t_452, ((V)(22.9)), ((V)(23.5)), ((V)(190D)), ((V)(252D)));
}
if ((GeN(t_452, 23.5) && LtN(t_452, 29.35))) {
V x_458 = default;
V sl_459 = default;
double d_460 = 0;
double tap_461 = 0;
x_458 = Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(23.5)), ((V)(252D))), Arr(((V)(26.8)), ((V)(252D))), Arr(((V)(27.5)), ((V)(240D))), Arr(((V)(28.1)), ((V)(240D))), Arr(((V)(28.7)), ((V)(228D)))));
sl_459 = (((GtN(t_452, 26.8) && LtN(t_452, 27.5)) || (GtN(t_452, 28.1) && LtN(t_452, 28.7))) ? V.True : V.False);
d_460 = (ToNum(t_452) - 26.5);
tap_461 = (((d_460 > 0D) && (d_460 < 0.8)) ? ((FdLibm.Sin((d_460 * 30D)) * 4D) * FdLibm.Exp(((-d_460) * 5D))) : 0D);
return Call(stand_424, V.Undef, ((V)("front")), x_458, Lit(ref _sh[32], _ln[32], ((V)((FY_28 - (Truthy(sl_459) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_452) * 22D))) * 1.5) : 0D)))), ((V)(tap_461))));
}
if ((GeN(t_452, 29.35) && LtN(t_452, 30D))) {
double d_462 = 0;
double w_463 = 0;
d_462 = (ToNum(t_452) - 29.35);
w_463 = ((d_462 < 0.12) ? (-d_462) : ((0.12 * FdLibm.Exp(((-(d_462 - 0.12)) * 5D))) * FdLibm.Cos(((d_462 - 0.12) * 20D))));
return Call(stand_424, V.Undef, ((V)("front")), ((V)(228D)), Lit(ref _sh[33], _ln[33], ((V)((1D - (w_463 * 0.8)))), ((V)((1D + w_463)))));
}
if ((GeN(t_452, 31.6) && LtN(t_452, 33.2))) {
return Call(run_423, V.Undef, t_452, ((V)(31.6)), ((V)(33.2)), ((V)(290D)), ((V)((-50D))));
}
if ((GeN(t_452, 34.1) && LtN(t_452, 35.7))) {
return Call(run_423, V.Undef, t_452, ((V)(34.1)), ((V)(35.7)), ((V)((-50D))), ((V)(370D)));
}
if ((GeN(t_452, 35.8) && LtN(t_452, 36.4))) {
return Call(run_423, V.Undef, t_452, ((V)(35.8)), ((V)(36.4)), ((V)((-40D))), ((V)(78D)));
}
if ((GeN(t_452, 36.4) && LtN(t_452, 37D))) {
return Call(stand_424, V.Undef, ((V)("right")), ((V)(78D)), Lit(ref _sh[34], _ln[34], (LtN(t_452, 36.6) ? ((V)(0D)) : Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(36.6)), ((V)((-10D)))), Arr(((V)(36.8)), ((V)(12D))), Arr(((V)(37D)), ((V)(0D))))))));
}
if ((GeN(t_452, 37D) && LtN(t_452, 38.2))) {
return Call(stand_424, V.Undef, ((V)("front")), ((V)(78D)), Lit(ref _sh[35], _ln[35], ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin((ToNum(t_452) * 16D))) * 3D)))), ((V)((FdLibm.Sin((ToNum(t_452) * 16D)) * 4D)))));
}
if ((GeN(t_452, 38.2) && LtN(t_452, 39D))) {
return Call(run_423, V.Undef, t_452, ((V)(38.2)), ((V)(39D)), ((V)(78D)), ((V)((-50D))));
}
if ((GeN(t_452, 41.8) && LtN(t_452, 42.6))) {
return Call(run_423, V.Undef, t_452, ((V)(41.8)), ((V)(42.6)), ((V)((-40D))), ((V)(84D)));
}
if ((GeN(t_452, 42.6) && LtN(t_452, 45D))) {
double ph_464 = 0;
ph_464 = ((ToNum(t_452) * 12D) + 1D);
return Lit(ref _sh[36], _ln[36], ((V)("front")), Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(42.6)), ((V)(84D))), Arr(((V)(43.3)), ((V)(214D))), Arr(((V)(44D)), ((V)(150D))), Arr(((V)(44.6)), ((V)(232D))), Arr(((V)(45D)), ((V)(232D)))), GetC(E_10, "io", ref _ic465[86])), ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_464)) * 3D)))), ((V)((FdLibm.Sin(ph_464) * 5D))));
}
if ((GeN(t_452, 45D) && LtN(t_452, 46.8))) {
return Lit(ref _sh[37], _ln[37], ((V)("front")), Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(45D)), ((V)(232D))), Arr(((V)(45.45)), ((V)(214D)))), GetC(E_10, "out", ref _ic465[87])), ((V)((FY_28 - ToNum(Call(hop_13, V.Undef, t_452, ((V)(45D)), ((V)(0.45)), ((V)(12D))))))), Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(45D)), ((V)(0D))), Arr(((V)(45.45)), ((V)((-84D))))), GetC(E_10, "in", ref _ic465[88])));
}
if ((GeN(t_452, 46.8) && LtN(t_452, 48D))) {
return Lit(ref _sh[38], _ln[38], ((V)("front")), Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(46.8)), ((V)(214D))), Arr(((V)(47.2)), ((V)(220D))))), ((V)((FY_28 - (GtN(t_452, 47.2) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_452) - 47D) * System.Math.PI) / 0.4))) * 7D) : 0D)))), Call(kf_12, V.Undef, t_452, Arr(Arr(((V)(46.8)), ((V)((-84D)))), Arr(((V)(47.2)), ((V)(0D)))), GetC(E_10, "io", ref _ic465[89])));
}
if ((GeN(t_452, 50.4) && LtN(t_452, 56.2))) {
double h_466 = 0;
if ((GeN(t_452, 54.8) && LtN(t_452, 55.5))) {
return Call(stand_424, V.Undef, ((V)("left")), ((V)((220D - (8D * ToNum(Call(P_11, V.Undef, t_452, ((V)(54.8)), ((V)(55.1)))))))), Lit(ref _sh[39], _ln[39], ((V)((((-18D) * ToNum(Call(P_11, V.Undef, t_452, ((V)(54.8)), ((V)(55.1))))) * (1D - ToNum(Call(P_11, V.Undef, t_452, ((V)(55.35)), ((V)(55.5))))))))));
}
h_466 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_452) - 50.2) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_452, 54.8) ? 1D : 0D));
return Call(stand_424, V.Undef, ((V)("front")), ((V)(220D)), Lit(ref _sh[40], _ln[40], ((V)((FY_28 - h_466))), ((V)((GeN(t_452, 55.5) ? (FdLibm.Sin((ToNum(t_452) * 40D)) * 3D) : 0D)))));
}
return V.Null;
return default;
}, 1, "fryAt", false);
cakAt_427 = Fn((V _self467, int _argc468, V t_474, V _a471, V _a472, V _a473, V[] _rest469) => {
if (_self467.IsNullish) _self467 = GlobalV;
if ((GeN(t_474, 43.6) && LtN(t_474, 45.2))) {
return Call(walk_422, V.Undef, t_474, ((V)(43.6)), ((V)(45.2)), ((V)(380D)), ((V)(168D)), ((V)("left")));
}
if ((GeN(t_474, 45.2) && LtN(t_474, 48D))) {
double d_475 = 0;
double q_476 = 0;
double h_477 = 0;
d_475 = (ToNum(t_474) - 46.2);
q_476 = ((d_475 > 0D) ? ((0.2 * FdLibm.Exp(((-d_475) * 5D))) * FdLibm.Cos((d_475 * 18D))) : 0D);
h_477 = (GtN(t_474, 46.6) ? (System.Math.Abs(FdLibm.Sin((((ToNum(t_474) - 46.6) * System.Math.PI) / 0.4))) * 6D) : 0D);
return Call(stand_424, V.Undef, ((V)("front")), ((V)(168D)), Lit(ref _sh[41], _ln[41], ((V)((FY_28 - h_477))), ((V)((1D + (q_476 * 0.7)))), ((V)((1D - q_476)))));
}
if ((GeN(t_474, 50.4) && LtN(t_474, 56.2))) {
double h_478 = 0;
h_478 = ((System.Math.Abs(FdLibm.Sin((((ToNum(t_474) - 50.3) * System.Math.PI) / 0.4))) * 5D) * (LtN(t_474, 55.2) ? 1D : 0D));
return Call(stand_424, V.Undef, ((V)(((GeN(t_474, 55.25) && LtN(t_474, 55.9)) ? "right" : "front"))), ((V)(160D)), Lit(ref _sh[42], _ln[42], ((V)((FY_28 - h_478))), ((V)((GtN(t_474, 55.9) ? (FdLibm.Sin((ToNum(t_474) * 40D)) * 2.5) : 0D)))));
}
return V.Null;
return default;
}, 1, "cakAt", false);
upd_428 = Fn((V _self479, int _argc480, V t_486, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc499 = _mc;
IC[] _ic510 = _ic;
V lead_487 = default;
V ci_488 = default;
V inS_489 = default;
double lit_490 = 0;
if (_self479.IsNullish) _self479 = GlobalV;
lead_487 = ((GeN(t_486, 0D) && LtN(t_486, 3D)) ? V.True : V.False);
ci_488 = InvokeC(CARDS_30, "findIndex", ref _mc499[57], Fn((V _arrowThis498, int _argc491, V c_497, V _a494, V _a495, V _a496, V[] _rest492) => {
return ((Ge(t_486, GetI(c_497, 0)) && Lt(t_486, GetI(c_497, 1))) ? V.True : V.False);
}, 1, "", true));
inS_489 = InvokeC(SCN_31, "some", ref _mc499[58], Fn((V _arrowThis507, int _argc500, V s_506, V _a503, V _a504, V _a505, V[] _rest501) => {
return ((Ge(t_486, GetI(s_506, 0)) && Lt(t_486, GetI(s_506, 1))) ? V.True : V.False);
}, 1, "", true));
Call(show_19, V.Undef, ld_384, lead_487);
Call(show_19, V.Undef, cd_387, (GeN(ci_488, 0D) ? V.True : V.False));
Call(show_19, V.Undef, sc_390, inS_489);
if (Truthy(lead_487)) {
double n_508 = 0;
double f_509 = 0;
n_508 = (3D - System.Math.Floor(ToNum(t_486)));
f_509 = (ToNum(t_486) % 1D);
SetC(ldN_386, "textContent", ((V)(ToStrS(((V)(n_508))))), ref _ic510[90]);
SetC(GetC(ldW_385, "style", ref _ic510[91]), "background", ((V)(JsStrBuf.Begin().S("conic-gradient(rgba(40,30,20,0.38) 0deg ").V(InvokeC(((V)((f_509 * 360D))), "toFixed", ref _mc499[59], ((V)(1D)))).S("deg,rgba(0,0,0,0) ").V(InvokeC(((V)((f_509 * 360D))), "toFixed", ref _mc499[60], ((V)(1D)))).S("deg)").End())), ref _ic510[92]);
SetC(GetC(ld_384, "style", ref _ic510[93]), "background", ((V)(((f_509 < 0.06) ? "#f6efe0" : "#d8cbb0"))), ref _ic510[94]);
}
if (GeN(ci_488, 0D)) {
V C_511 = default;
double o_512 = 0;
C_511 = GetK(CARDS_30, ci_488);
if (!SEq(cdI_389, ci_488)) {
cdI_389 = ci_488;
SetC(cdT_388, "innerHTML", GetI(C_511, 2), ref _ic510[95]);
}
o_512 = (ToNum(Call(P_11, V.Undef, t_486, GetI(C_511, 0), Add(GetI(C_511, 0), ((V)(0.3))))) * (SEqN(ci_488, (ToNum(GetLen(CARDS_30)) - 1D)) ? 1D : (1D - ToNum(Call(P_11, V.Undef, t_486, ((V)((ToNum(GetI(C_511, 1)) - 0.25))), GetI(C_511, 1))))));
SetC(GetC(cdT_388, "style", ref _ic510[96]), "opacity", InvokeC(((V)(o_512)), "toFixed", ref _mc499[61], ((V)(3D))), ref _ic510[97]);
SetC(GetC(cdT_388, "style", ref _ic510[98]), "transform", ((V)((SEqN(ci_488, 3D) ? JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_486) * 61D)) * 1.6))), "toFixed", ref _mc499[62], ((V)(2D)))).S("px,").V(InvokeC(((V)((FdLibm.Cos((ToNum(t_486) * 53D)) * 1.6))), "toFixed", ref _mc499[63], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)((1D + (0.15 * FdLibm.Exp(((-(ToNum(t_486) - 30D)) * 6D)))))), "toFixed", ref _mc499[64], ((V)(3D)))).S(")").End() : ""))), ref _ic510[99]);
}
if (Truthy(inS_489)) {
V ir_513 = default;
double ix_514 = 0;
double iy_515 = 0;
double quake_516 = 0;
V C_517 = default;
V F_518 = default;
V K_519 = default;
double sh_520 = 0;
V S_521 = default;
V L_522 = default;
V M_523 = default;
V R_524 = default;
ir_513 = V.Null;
ix_514 = 160D;
iy_515 = 112D;
if (LtN(t_486, 9.4)) {
ir_513 = ((V)((10D + (ToNum(Call(P_11, V.Undef, t_486, ((V)(8.6)), ((V)(9.4)), GetC(E_10, "in", ref _ic510[100]))) * 230D))));
} else {
if ((GeN(t_486, 16.4) && LtN(t_486, 16.9))) {
ir_513 = ((V)((10D + (ToNum(Call(P_11, V.Undef, t_486, ((V)(16.4)), ((V)(16.9)), GetC(E_10, "in", ref _ic510[101]))) * 230D))));
} else {
if (GeN(t_486, 55.6)) {
ir_513 = ((V)((230D * (1D - ToNum(Call(P_11, V.Undef, t_486, ((V)(55.6)), ((V)(56.15)), GetC(E_10, "in", ref _ic510[102])))))));
ix_514 = 160D;
iy_515 = 118D;
}
}
}
SetC(GetC(sc_390, "style", ref _ic510[103]), "clipPath", ((V)((ir_513.IsNullish ? "none" : JsStrBuf.Begin().S("circle(").V(InvokeC(ir_513, "toFixed", ref _mc499[65], ((V)(1D)))).S("px at ").N(ix_514).S("px ").N(iy_515).S("px)").End()))), ref _ic510[104]);
quake_516 = ((GeN(t_486, 40.1) && LtN(t_486, 40.4)) ? ((FdLibm.Sin(((ToNum(t_486) - 40.1) * 70D)) * 2D) * (1D - ((ToNum(t_486) - 40.1) / 0.3))) : ((GeN(t_486, 46.2) && LtN(t_486, 46.5)) ? ((FdLibm.Sin(((ToNum(t_486) - 46.2) * 70D)) * 1.5) * (1D - ((ToNum(t_486) - 46.2) / 0.3))) : 0D));
SetC(GetC(set_391, "style", ref _ic510[105]), "transform", ((V)((NumTruthy(quake_516) ? JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)(quake_516)), "toFixed", ref _mc499[66], ((V)(2D)))).S("px)").End() : ""))), ref _ic510[106]);
SetC(GetC(hM_394, "style", ref _ic510[107]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").V(InvokeC(((V)((ToNum(t_486) * 36D))), "toFixed", ref _mc499[67], ((V)(1D)))).S("deg)").End())), ref _ic510[108]);
SetC(GetC(hH_395, "style", ref _ic510[109]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").V(InvokeC(((V)((120D + (ToNum(t_486) * 3D)))), "toFixed", ref _mc499[68], ((V)(1D)))).S("deg)").End())), ref _ic510[110]);
C_517 = Call(chefAt_425, V.Undef, t_486);
F_518 = Call(fryAt_426, V.Undef, t_486);
K_519 = Call(cakAt_427, V.Undef, t_486);
Call(pose_17, V.Undef, chef_407, C_517);
Call(pose_17, V.Undef, fry_408, F_518);
Call(pose_17, V.Undef, cak_409, K_519);
InvokeC(Arr(C_517, F_518, K_519), "forEach", ref _mc499[69], Fn((V _arrowThis533, int _argc525, V s_531, V i_532, V _a529, V _a530, V[] _rest526) => {
IC[] _ic535 = _ic;
double k_534 = 0;
if ((!(Truthy(s_531)) || (System.Math.Abs(ToNum((GetC(s_531, "r", ref _ic535[111]) is var _t536 && Truthy(_t536) ? _t536 : ((V)(0D))))) > 60D))) {
Call(show_19, V.Undef, GetK(shd_406, i_532), (false ? V.True : V.False));
return default;
}
k_534 = (1D - (ToNum(Call(cl_8, V.Undef, ((V)(((FY_28 - ToNum(GetC(s_531, "y", ref _ic535[112]))) / 40D))))) * 0.5));
Call(put_18, V.Undef, GetK(shd_406, i_532), GetC(s_531, "x", ref _ic535[113]), ((V)((FY_28 + 1D))), ((V)(k_534)), ((V)(0D)), ((V)((0.9 * k_534))));
return default;
}, 2, "", true));
sh_520 = ((GeN(t_486, 41.6) && LtN(t_486, 42D)) ? ((FdLibm.Sin(((ToNum(t_486) - 41.6) * 60D)) * 2.5) * (1D - ((ToNum(t_486) - 41.6) / 0.4))) : 0D);
SetC(GetC(tb_400, "style", ref _ic510[114]), "transform", ((V)((NumTruthy(sh_520) ? JsStrBuf.Begin().S("translateX(").V(InvokeC(((V)(sh_520)), "toFixed", ref _mc499[70], ((V)(2D)))).S("px)").End() : ""))), ref _ic510[115]);
if ((GeN(t_486, 22.4) && LtN(t_486, 23.9))) {
Call(pose_17, V.Undef, sil_410, Lit(ref _sh[43], _ln[43], ((V)("right")), ((V)(H537((-30D), 40D, ToNum(Call(P_11, V.Undef, t_486, ((V)(22.4)), ((V)(23.8)), GetC(E_10, "lin", ref _ic510[116])))))), ((V)(150D)), ((V)(H537(1.3, 0.9, ToNum(Call(P_11, V.Undef, t_486, ((V)(22.4)), ((V)(23.8))))))), ((V)(H537(1.3, 0.9, ToNum(Call(P_11, V.Undef, t_486, ((V)(22.4)), ((V)(23.8)))))))));
} else {
Call(pose_17, V.Undef, sil_410, V.Null);
}
S_521 = V.Null;
if (Truthy(((C_517 is var _t541 && !Truthy(_t541) ? _t541 : (GeN(t_486, 8.6) ? V.True : V.False)) is var _t542 && !Truthy(_t542) ? _t542 : (LtN(t_486, 11D) ? V.True : V.False)))) {
S_521 = Lit(ref _sh[44], _ln[44], Add(GetC(C_517, "x", ref _ic510[117]), ((V)(3D))), ((V)((ToNum(GetC(C_517, "y", ref _ic510[118])) - 53D))), GetC(C_517, "r", ref _ic510[119]));
} else {
if ((GeN(t_486, 11D) && LtN(t_486, 11.6))) {
V u_543 = default;
u_543 = Call(P_11, V.Undef, t_486, ((V)(11D)), ((V)(11.6)), GetC(E_10, "io", ref _ic510[120]));
S_521 = Lit(ref _sh[45], _ln[45], ((V)(H537(125D, 160D, ToNum(u_543)))), ((V)((H537((FY_28 - 53D), 113D, ToNum(u_543)) - (FdLibm.Sin((System.Math.PI * ToNum(u_543))) * 8D)))));
} else {
if ((GeN(t_486, 11.6) && LtN(t_486, 41.6))) {
S_521 = Lit(ref _sh[46], _ln[46], ((V)((160D + sh_520))), ((V)(113D)));
} else {
if ((GeN(t_486, 41.6) && LtN(t_486, 42.7))) {
V u_544 = default;
u_544 = Call(P_11, V.Undef, t_486, ((V)(41.6)), ((V)(42.7)), GetC(E_10, "lin", ref _ic510[121]));
S_521 = Lit(ref _sh[47], _ln[47], ((V)((160D + (ToNum(u_544) * 12D)))), ((V)((113D - (ToNum(InvokeC(E_10, "out", ref _mc499[71], u_544)) * 200D)))), ((V)((ToNum(u_544) * 420D))));
} else {
if (Truthy((((GeN(t_486, 45.4) && LtN(t_486, 46.2)) ? V.True : V.False) is var _t545 && !Truthy(_t545) ? _t545 : K_519))) {
V u_546 = default;
u_546 = Call(P_11, V.Undef, t_486, ((V)(45.4)), ((V)(46.2)), GetC(E_10, "in", ref _ic510[122]));
S_521 = Lit(ref _sh[48], _ln[48], GetC(K_519, "x", ref _ic510[123]), ((V)(H537((-40D), (ToNum(GetC(K_519, "y", ref _ic510[124])) - 47D), ToNum(u_546)))), ((V)(((1D - ToNum(u_546)) * 200D))));
} else {
if (Truthy((K_519 is var _t547 && !Truthy(_t547) ? _t547 : (GeN(t_486, 46.2) ? V.True : V.False)))) {
S_521 = Lit(ref _sh[49], _ln[49], GetC(K_519, "x", ref _ic510[125]), ((V)((ToNum(GetC(K_519, "y", ref _ic510[126])) - (47D * ToNum((GetC(K_519, "sy", ref _ic510[127]) is var _t548 && Truthy(_t548) ? _t548 : ((V)(1D)))))))), (GetC(K_519, "r", ref _ic510[128]) is var _t549 && Truthy(_t549) ? _t549 : ((V)(0D))), GetC(K_519, "sx", ref _ic510[129]), GetC(K_519, "sy", ref _ic510[130]));
}
}
}
}
}
}
if (Truthy(S_521)) {
Call(show_19, V.Undef, ck_401, (true ? V.True : V.False));
SetC(GetC(ck_401, "style", ref _ic510[136]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(S_521, "x", ref _ic510[131])) - 15D))), "toFixed", ref _mc499[72], ((V)(2D)))).S("px,").V(InvokeC(((V)((ToNum(GetC(S_521, "yb", ref _ic510[132])) - 30D))), "toFixed", ref _mc499[73], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(S_521, "r", ref _ic510[133]) is var _t550 && Truthy(_t550) ? _t550 : ((V)(0D))), "toFixed", ref _mc499[74], ((V)(1D)))).S("deg) scale(").V(InvokeC((GetC(S_521, "sx", ref _ic510[134]) is var _t551 && Truthy(_t551) ? _t551 : ((V)(1D))), "toFixed", ref _mc499[75], ((V)(3D)))).S(",").V(InvokeC((GetC(S_521, "sy", ref _ic510[135]) is var _t552 && Truthy(_t552) ? _t552 : ((V)(1D))), "toFixed", ref _mc499[76], ((V)(3D)))).S(")").End())), ref _ic510[137]);
} else {
Call(show_19, V.Undef, ck_401, (false ? V.True : V.False));
}
Call(show_19, V.Undef, bite1_403, (GeN(t_486, 20.3) ? V.True : V.False));
Call(show_19, V.Undef, bite2_404, (GeN(t_486, 55.1) ? V.True : V.False));
if (GeN(t_486, 50.6)) {
Call(show_19, V.Undef, flame_402, (true ? V.True : V.False));
SetC(GetC(flame_402, "style", ref _ic510[138]), "transform", ((V)(JsStrBuf.Begin().S("scale(").V(InvokeC(((V)((0.9 + (0.15 * FdLibm.Sin((ToNum(t_486) * 31D)))))), "toFixed", ref _mc499[77], ((V)(3D)))).S(",").V(InvokeC(((V)((0.9 + (0.2 * FdLibm.Sin(((ToNum(t_486) * 23D) + 1D)))))), "toFixed", ref _mc499[78], ((V)(3D)))).S(") rotate(").V(InvokeC(((V)((FdLibm.Sin((ToNum(t_486) * 17D)) * 8D))), "toFixed", ref _mc499[79], ((V)(1D)))).S("deg)").End())), ref _ic510[139]);
} else {
Call(show_19, V.Undef, flame_402, (false ? V.True : V.False));
}
if ((GeN(t_486, 43.4) && LtN(t_486, 46.2))) {
V k_553 = default;
k_553 = Call(P_11, V.Undef, t_486, ((V)(43.4)), ((V)(46.2)), GetC(E_10, "in", ref _ic510[140]));
Call(put_18, V.Undef, cksh_405, Call(kf_12, V.Undef, t_486, Arr(Arr(((V)(43.4)), ((V)(180D))), Arr(((V)(44.2)), ((V)(140D))), Arr(((V)(44.8)), ((V)(176D))), Arr(((V)(45.4)), ((V)(168D)))), GetC(E_10, "io", ref _ic510[141])), ((V)((FY_28 + 1D))), ((V)((0.3 + (0.8 * ToNum(k_553))))), ((V)(0D)), ((V)((0.3 + (0.6 * ToNum(k_553))))));
} else {
Call(show_19, V.Undef, cksh_405, (false ? V.True : V.False));
}
L_522 = Lit(ref _sh[50], _ln[50], ((V)(272D)), ((V)(87D)), ((V)(0D)));
if (Truthy(((F_518 is var _t554 && !Truthy(_t554) ? _t554 : (GeN(t_486, 23.5) ? V.True : V.False)) is var _t555 && !Truthy(_t555) ? _t555 : (LtN(t_486, 23.8) ? V.True : V.False)))) {
V u_556 = default;
u_556 = Call(P_11, V.Undef, t_486, ((V)(23.5)), ((V)(23.8)), GetC(E_10, "io", ref _ic510[142]));
L_522 = Lit(ref _sh[51], _ln[51], ((V)(H537(272D, ToNum(GetC(F_518, "x", ref _ic510[143])), ToNum(u_556)))), ((V)((H537(87D, (ToNum(GetC(F_518, "y", ref _ic510[144])) - 44D), ToNum(u_556)) - (FdLibm.Sin((System.Math.PI * ToNum(u_556))) * 12D)))), ((V)((ToNum(u_556) * (-20D)))));
} else {
if (Truthy(((F_518 is var _t557 && !Truthy(_t557) ? _t557 : (GeN(t_486, 23.8) ? V.True : V.False)) is var _t558 && !Truthy(_t558) ? _t558 : (LtN(t_486, 29.45) ? V.True : V.False)))) {
L_522 = Lit(ref _sh[52], _ln[52], ((V)((ToNum(GetC(F_518, "x", ref _ic510[145])) - (FdLibm.Sin(((ToNum((GetC(F_518, "r", ref _ic510[146]) is var _t559 && Truthy(_t559) ? _t559 : ((V)(0D)))) * System.Math.PI) / 180D)) * 44D)))), ((V)((ToNum(GetC(F_518, "y", ref _ic510[147])) - (44D * ToNum((GetC(F_518, "sy", ref _ic510[148]) is var _t560 && Truthy(_t560) ? _t560 : ((V)(1D)))))))), (GetC(F_518, "r", ref _ic510[149]) is var _t561 && Truthy(_t561) ? _t561 : ((V)(0D))));
} else {
if ((GeN(t_486, 29.45) && LtN(t_486, 30D))) {
double d_562 = 0;
d_562 = ((ToNum(t_486) - 29.45) / 0.55);
L_522 = Lit(ref _sh[53], _ln[53], ((V)((228D + (d_562 * 50D)))), ((V)(((FY_28 - 44D) - (ToNum(InvokeC(E_10, "out", ref _mc499[80], ((V)(d_562)))) * 230D)))), ((V)((d_562 * 720D))));
}
}
}
Call(put_18, V.Undef, shade_398, GetC(L_522, "x", ref _ic510[150]), GetC(L_522, "y", ref _ic510[151]), ((V)(1D)), GetC(L_522, "r", ref _ic510[152]), ((V)(1D)));
SetC(GetC(bulb_397, "style", ref _ic510[153]), "boxShadow", ((V)(((GeN(t_486, 23.5) && LtN(t_486, 30D)) ? "0 0 10px 5px rgba(255,248,215,0.9)" : "none"))), ref _ic510[154]);
if (LtN(t_486, 36.4)) {
Call(put_18, V.Undef, pie_396, ((V)(60D)), ((V)(79D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
if (Truthy((F_518 is var _t563 && !Truthy(_t563) ? _t563 : (LtN(t_486, 36.6) ? V.True : V.False)))) {
Call(put_18, V.Undef, pie_396, Add(GetC(F_518, "x", ref _ic510[155]), ((V)(10D))), ((V)((ToNum(GetC(F_518, "y", ref _ic510[156])) - 50D))), ((V)(1D)), ((V)((-10D))), ((V)(1D)));
} else {
if (LtN(t_486, 37D)) {
V u_564 = default;
u_564 = Call(P_11, V.Undef, t_486, ((V)(36.6)), ((V)(37D)), GetC(E_10, "lin", ref _ic510[157]));
Call(put_18, V.Undef, pie_396, ((V)(H537(92D, 172D, ToNum(u_564)))), ((V)((H537(112D, 138D, ToNum(u_564)) - (FdLibm.Sin((System.Math.PI * ToNum(u_564))) * 26D)))), ((V)(1D)), ((V)((ToNum(u_564) * 300D))), ((V)(1D)));
} else {
Call(show_19, V.Undef, pie_396, (false ? V.True : V.False));
}
}
}
if (Truthy(((C_517 is var _t565 && !Truthy(_t565) ? _t565 : (GeN(t_486, 37D) ? V.True : V.False)) is var _t566 && !Truthy(_t566) ? _t566 : (LtN(t_486, 38.3) ? V.True : V.False)))) {
Call(put_18, V.Undef, splat_412, ((V)((ToNum(GetC(C_517, "x", ref _ic510[158])) - 6D))), ((V)((ToNum(GetC(C_517, "y", ref _ic510[159])) - 24D))), Call(P_11, V.Undef, t_486, ((V)(37D)), ((V)(37.1)), GetC(E_10, "back", ref _ic510[160])), ((V)(0D)), ((V)((1D - ToNum(Call(P_11, V.Undef, t_486, ((V)(37.9)), ((V)(38.3))))))));
} else {
Call(show_19, V.Undef, splat_412, (false ? V.True : V.False));
}
if ((GeN(t_486, 38.4) && LtN(t_486, 38.75))) {
V u_567 = default;
u_567 = Call(P_11, V.Undef, t_486, ((V)(38.4)), ((V)(38.75)), GetC(E_10, "lin", ref _ic510[161]));
Call(put_18, V.Undef, peel_411, ((V)(H537(64D, 128D, ToNum(u_567)))), ((V)((H537(126D, 161D, ToNum(u_567)) - (FdLibm.Sin((System.Math.PI * ToNum(u_567))) * 18D)))), ((V)(1D)), ((V)((ToNum(u_567) * 360D))), ((V)(1D)));
} else {
if ((GeN(t_486, 38.75) && LtN(t_486, 39.4))) {
Call(put_18, V.Undef, peel_411, ((V)(128D)), ((V)(161D)), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
if ((GeN(t_486, 39.4) && LtN(t_486, 40.1))) {
V u_568 = default;
u_568 = Call(P_11, V.Undef, t_486, ((V)(39.4)), ((V)(40.1)), GetC(E_10, "lin", ref _ic510[162]));
Call(put_18, V.Undef, peel_411, ((V)(H537(128D, 60D, ToNum(u_568)))), ((V)((H537(161D, 30D, ToNum(u_568)) + ((ToNum(u_568) * ToNum(u_568)) * 60D)))), ((V)(1D)), ((V)(((-ToNum(u_568)) * 700D))), ((V)(1D)));
} else {
Call(show_19, V.Undef, peel_411, (false ? V.True : V.False));
}
}
}
M_523 = V.Null;
if (Truthy(((F_518 is var _t569 && !Truthy(_t569) ? _t569 : (GeN(t_486, 22.5) ? V.True : V.False)) is var _t570 && !Truthy(_t570) ? _t570 : (LtN(t_486, 23D) ? V.True : V.False)))) {
M_523 = Arr(((V)("!")), Add(GetC(F_518, "x", ref _ic510[163]), ((V)(16D))), ((V)((ToNum(GetC(F_518, "y", ref _ic510[164])) - 64D))), ((V)((ToNum(t_486) - 22.5))));
} else {
if (Truthy(((C_517 is var _t571 && !Truthy(_t571) ? _t571 : (GeN(t_486, 24.9) ? V.True : V.False)) is var _t572 && !Truthy(_t572) ? _t572 : (LtN(t_486, 26.1) ? V.True : V.False)))) {
M_523 = Arr(((V)("?")), Add(GetC(C_517, "x", ref _ic510[165]), ((V)(14D))), ((V)((ToNum(GetC(C_517, "y", ref _ic510[166])) - 64D))), ((V)((ToNum(t_486) - 24.9))));
} else {
if (Truthy(((C_517 is var _t573 && !Truthy(_t573) ? _t573 : (GeN(t_486, 29.55) ? V.True : V.False)) is var _t574 && !Truthy(_t574) ? _t574 : (LtN(t_486, 30D) ? V.True : V.False)))) {
M_523 = Arr(((V)("!")), Add(GetC(C_517, "x", ref _ic510[167]), ((V)(14D))), ((V)((ToNum(GetC(C_517, "y", ref _ic510[168])) - 66D))), ((V)((ToNum(t_486) - 29.55))));
}
}
}
if (Truthy(M_523)) {
if (!SEq(GetC(mark_413, "textContent", ref _ic510[169]), GetI(M_523, 0))) {
SetC(mark_413, "textContent", GetI(M_523, 0), ref _ic510[170]);
}
Call(put_18, V.Undef, mark_413, GetI(M_523, 1), GetI(M_523, 2), Call(P_11, V.Undef, GetI(M_523, 3), ((V)(0D)), ((V)(0.15)), GetC(E_10, "back", ref _ic510[171])), ((V)(8D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, mark_413, (false ? V.True : V.False));
}
InvokeC(hearts_414, "forEach", ref _mc499[81], Fn((V _arrowThis583, int _argc575, V h_581, V k_582, V _a579, V _a580, V[] _rest576) => {
V on_584 = default;
V x_585 = default;
double y_586 = 0;
double a_587 = 0;
on_584 = (false ? V.True : V.False);
x_585 = ((V)(0D));
y_586 = 0D;
a_587 = 0D;
if (((GeN(t_486, 20.7) && LtN(t_486, 22.4)) && LtN(k_582, 3D))) {
a_587 = ((((ToNum(t_486) - 20.7) * 0.8) + (ToNum(k_582) / 3D)) % 1D);
x_585 = ((V)(((188D + ((ToNum(k_582) - 1D) * 9D)) + (FdLibm.Sin(ToNum(Add(((V)((a_587 * 6D))), k_582))) * 4D))));
y_586 = (106D - (a_587 * 42D));
on_584 = (true ? V.True : V.False);
} else {
if ((GeN(t_486, 52.8) && LtN(t_486, 55.4))) {
a_587 = ((((ToNum(t_486) - 52.8) * 0.7) + (ToNum(k_582) / 6D)) % 1D);
x_585 = Add(Add(GetIdx(Arr(((V)(100D)), ((V)(160D)), ((V)(220D))), (ToNum(k_582) % 3D)), ((V)((GtN(k_582, 2D) ? 8D : (-8D))))), ((V)((FdLibm.Sin(ToNum(Add(((V)((a_587 * 6D))), k_582))) * 4D))));
y_586 = (104D - (a_587 * 46D));
on_584 = (true ? V.True : V.False);
}
}
if (Truthy(on_584)) {
Call(put_18, V.Undef, h_581, x_585, ((V)(y_586)), ((V)((0.7 + (0.5 * a_587)))), ((V)((FdLibm.Sin((a_587 * 8D)) * 12D))), ((V)(FdLibm.Sin((System.Math.PI * a_587)))));
} else {
Call(show_19, V.Undef, h_581, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
InvokeC(stars_415, "forEach", ref _mc499[82], Fn((V _arrowThis596, int _argc588, V s_594, V k_595, V _a592, V _a593, V[] _rest589) => {
if ((GeN(t_486, 40.1) && LtN(t_486, 41.8))) {
double a_597 = 0;
a_597 = ((ToNum(t_486) * 7D) + (ToNum(k_595) * 2.1));
Call(put_18, V.Undef, s_594, ((V)((182D + (FdLibm.Cos(a_597) * 13D)))), ((V)((126D + (FdLibm.Sin(a_597) * 4D)))), ((V)(1D)), ((V)(0D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, s_594, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
R_524 = InvokeC(Arr(C_517, F_518, K_519), "filter", ref _mc499[83], Fn((V _arrowThis605, int _argc598, V s_604, V _a601, V _a602, V _a603, V[] _rest599) => {
IC[] _ic606 = _ic;
return (s_604 is var _t607 && !Truthy(_t607) ? _t607 : GetC(s_604, "run", ref _ic606[172]));
}, 1, "", true));
InvokeC(dust_416, "forEach", ref _mc499[84], Fn((V _arrowThis616, int _argc608, V d_614, V i_615, V _a612, V _a613, V[] _rest609) => {
IC[] _ic619 = _ic;
V s_617 = default;
double a_618 = 0;
s_617 = GetIdx(R_524, System.Math.Floor((ToNum(i_615) / 3D)));
if (!(Truthy(s_617))) {
Call(show_19, V.Undef, d_614, (false ? V.True : V.False));
return default;
}
a_618 = (((ToNum(t_486) * 5D) + ((ToNum(i_615) % 3D) / 3D)) % 1D);
Call(put_18, V.Undef, d_614, ((V)((ToNum(GetC(s_617, "x", ref _ic619[173])) - (ToNum(GetC(s_617, "run", ref _ic619[174])) * (10D + (a_618 * 20D)))))), ((V)(((FY_28 - 3D) - (a_618 * 6D)))), ((V)((0.5 + (a_618 * 0.9)))), ((V)(0D)), ((V)((0.7 * (1D - a_618)))));
return default;
}, 2, "", true));
InvokeC(lines_417, "forEach", ref _mc499[85], Fn((V _arrowThis628, int _argc620, V l_626, V i_627, V _a624, V _a625, V[] _rest621) => {
IC[] _ic631 = _ic;
V s_629 = default;
double j_630 = 0;
s_629 = GetIdx(R_524, System.Math.Floor((ToNum(i_627) / 3D)));
if (!(Truthy(s_629))) {
Call(show_19, V.Undef, l_626, (false ? V.True : V.False));
return default;
}
j_630 = (ToNum(i_627) % 3D);
Call(put_18, V.Undef, l_626, ((V)((ToNum(GetC(s_629, "x", ref _ic631[175])) - (ToNum(GetC(s_629, "run", ref _ic631[176])) * (34D + (j_630 * 6D)))))), ((V)(((ToNum(GetC(s_629, "y", ref _ic631[177])) - 18D) - (j_630 * 10D)))), ((V)(1D)), ((V)(0D)), ((V)((0.55 * (0.6 + (0.4 * FdLibm.Sin(((ToNum(t_486) * 40D) + j_630))))))));
return default;
}, 2, "", true));
InvokeC(slices_418, "forEach", ref _mc499[86], Fn((V _arrowThis640, int _argc632, V n_638, V k_639, V _a636, V _a637, V[] _rest633) => {
IC[] _ic642 = _ic;
double a_641 = 0;
a_641 = (52D + (ToNum(k_639) * 0.4));
if (GeN(t_486, a_641)) {
Call(put_18, V.Undef, n_638, ((V)((Truthy(k_639) ? 200D : 120D))), ((V)(144D)), ((V)((1.4 * ToNum(Call(P_11, V.Undef, t_486, ((V)(a_641)), ((V)((a_641 + 0.3))), GetC(E_10, "back", ref _ic642[178])))))), ((V)(0D)), ((V)(1D)));
} else {
Call(show_19, V.Undef, n_638, (false ? V.True : V.False));
}
return default;
}, 2, "", true));
}
if ((GeN(t_486, 58.4) && LtN(t_486, 59.2))) {
double R_643 = 0;
R_643 = (ToNum(Call(P_11, V.Undef, t_486, ((V)(58.4)), ((V)(59.2)), GetC(E_10, "in", ref _ic510[179]))) * 280D);
Call(show_19, V.Undef, burn_419, (true ? V.True : V.False));
SetC(GetC(burn_419, "style", ref _ic510[180]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at 196px 82px,#fffdf6 0,#fffdf6 ").V(InvokeC(((V)(R_643)), "toFixed", ref _mc499[87], ((V)(1D)))).S("px,#ffcf6a ").V(InvokeC(((V)((R_643 + 2D))), "toFixed", ref _mc499[88], ((V)(1D)))).S("px,#6a3008 ").V(InvokeC(((V)((R_643 + 5D))), "toFixed", ref _mc499[89], ((V)(1D)))).S("px,rgba(40,20,5,0) ").V(InvokeC(((V)((R_643 + 12D))), "toFixed", ref _mc499[90], ((V)(1D)))).S("px)").End())), ref _ic510[181]);
} else {
Call(show_19, V.Undef, burn_419, (false ? V.True : V.False));
}
if (GeN(t_486, 59.2)) {
Call(show_19, V.Undef, flap_420, (true ? V.True : V.False));
SetC(GetC(flap_420, "style", ref _ic510[182]), "opacity", InvokeC(((V)((0.92 + (0.08 * System.Math.Abs(FdLibm.Sin((ToNum(t_486) * 47D))))))), "toFixed", ref _mc499[91], ((V)(3D))), ref _ic510[183]);
SetC(GetC(bar_421, "style", ref _ic510[184]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((((ToNum(t_486) * 14D) % 1D) * 340D) - 20D))), "toFixed", ref _mc499[92], ((V)(1D)))).S("px").End())), ref _ic510[185]);
SetC(GetC(bar_421, "style", ref _ic510[186]), "opacity", InvokeC(((V)((0.5 + (0.5 * System.Math.Abs(FdLibm.Sin((ToNum(t_486) * 29D))))))), "toFixed", ref _mc499[93], ((V)(2D))), ref _ic510[187]);
} else {
Call(show_19, V.Undef, flap_420, (false ? V.True : V.False));
}
lit_490 = (LtN(t_486, 0D) ? 0D : (GeN(t_486, 59.2) ? 1.25 : (GeN(t_486, 58.4) ? (0.4 + (ToNum(Call(P_11, V.Undef, t_486, ((V)(58.4)), ((V)(59.2)))) * 0.8)) : (Truthy(lead_487) ? 0.6 : (GeN(ci_488, 0D) ? 0.28 : 0.85)))));
return Lit(ref _sh[54], _ln[54], ((V)("240,220,180")), ((V)(lit_490)));
return default;
}, 1, "upd", false);
root_382 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;overflow:hidden;background:#0d0a06;font-family:'Limelight',Georgia,serif;")));
film_383 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;filter:sepia(0.85) saturate(0.65) contrast(1.22) brightness(0.96);")), root_382);
ld_384 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#d8cbb0;")), film_383);
ldW_385 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:90px;top:20px;width:140px;height:140px;border-radius:50%;")), ld_384);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:159px;top:0;width:1.5px;height:180px;background:#3a2f22;")), ld_384);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:89px;width:320px;height:1.5px;background:#3a2f22;")), ld_384);
InvokeC(Arr(((V)(140D)), ((V)(112D))), "forEach", ref _mc652[94], Fn((V _arrowThis651, int _argc644, V d_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((160D - (ToNum(d_650) / 2D))).S("px;top:").N((90D - (ToNum(d_650) / 2D))).S("px;width:").V(d_650).S("px;height:").V(d_650).S("px;border-radius:50%;border:2px solid #f6efe0;box-sizing:border-box;").End())), ld_384);
}, 1, "", true));
ldN_386 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:flex;align-items:center;justify-content:center;font-size:78px;line-height:1;color:#241b12;")), ld_384, ((V)("3")));
cd_387 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#100c07;")), film_383);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10px;top:10px;right:10px;bottom:10px;border:1.5px solid #e9dfc6;border-radius:3px;")), cd_387);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:15px;top:15px;right:15px;bottom:15px;border:0.75px solid #e9dfc6;")), cd_387);
InvokeC(Arr(Arr(((V)(16D)), ((V)(16D))), Arr(((V)(304D)), ((V)(16D))), Arr(((V)(16D)), ((V)(164D))), Arr(((V)(304D)), ((V)(164D)))), "forEach", ref _mc652[95], Fn((V _arrowThis664, int _argc653, V _a655, V _a656, V _a657, V _a658, V[] _rest654) => {
V x_661 = default;
V y_663 = default;
{ V _t659 = ListOf(_a655);
{ V _t660 = GetIdx(_t659, 0D);
x_661 = _t660; }
{ V _t662 = GetIdx(_t659, 1D);
y_663 = _t662; }
}
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((ToNum(x_661) - 4D)).S("px;top:").N((ToNum(y_663) - 4D)).S("px;width:8px;height:8px;background:#e9dfc6;transform:rotate(45deg);").End())), cd_387);
}, 1, "", true));
cdT_388 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;text-align:center;color:#f3ebd8;font-size:16px;line-height:1.35;padding:0 24px;")), cd_387);
cdI_389 = ((V)((-1D)));
sc_390 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#0d0a06;")), film_383);
set_391 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), sc_390);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:138px;background:repeating-linear-gradient(90deg,rgba(70,50,25,0.16) 0 6px,rgba(0,0,0,0) 6px 16px),#bfae8c;")), set_391);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:112px;width:320px;height:26px;background:repeating-linear-gradient(90deg,rgba(40,25,10,0.35) 0 1px,rgba(0,0,0,0) 1px 22px),#8f7656;border-top:3px solid #8a7050;box-sizing:border-box;")), set_391);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:138px;width:320px;height:42px;background:repeating-conic-gradient(#3d3024 0% 25%,#d6c9ae 0% 50%) 0 0/26px 14px;")), set_391);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:138px;width:320px;height:10px;background:linear-gradient(rgba(30,20,10,0.35),rgba(30,20,10,0));")), set_391);
win_392 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:186px;top:20px;width:56px;height:54px;background:linear-gradient(#fbf8f0,#eee6d2);border:3px solid #6b5236;box-sizing:border-box;")), set_391);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:23.5px;top:0;width:3px;height:100%;background:#6b5236;")), win_392);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:22.5px;width:100%;height:3px;background:#6b5236;")), win_392);
InvokeC(Arr(((V)(180D)), ((V)(230D))), "forEach", ref _mc652[96], Fn((V _arrowThis672, int _argc665, V x_671, V _a668, V _a669, V _a670, V[] _rest666) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_671).S("px;top:16px;width:18px;height:64px;background:repeating-linear-gradient(90deg,#d9c7a6 0 3px,#c8b38e 3px 6px);border-radius:0 0 8px 8px;").End())), set_391);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:176px;top:13px;width:76px;height:5px;background:#6b5236;border-radius:3px;")), set_391);
clk_393 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:104px;top:24px;width:26px;height:26px;border-radius:50%;background:#f6f0e2;border:2.5px solid #5d4630;box-sizing:border-box;")), set_391);
hM_394 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10.5px;top:2px;width:1.6px;height:9px;background:#2a2018;transform-origin:50% 100%;")), clk_393);
hH_395 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:10.3px;top:5px;width:2px;height:6px;background:#2a2018;transform-origin:50% 100%;")), clk_393);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:26px;top:84px;width:68px;height:4px;background:#6b5236;border-radius:2px;")), set_391);
InvokeC(Arr(((V)(32D)), ((V)(84D))), "forEach", ref _mc652[97], Fn((V _arrowThis680, int _argc673, V x_679, V _a676, V _a677, V _a678, V[] _rest674) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_679).S("px;top:88px;width:4px;height:8px;background:#6b5236;").End())), set_391);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:30px;top:68px;width:12px;height:16px;border-radius:3px 3px 2px 2px;background:linear-gradient(90deg,#cfd8d8,#eef3f2 40%,#b9c4c4);border:1px solid #7a8282;box-sizing:border-box;")), set_391);
pie_396 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:26px;height:11px;")), sc_390, ((V)("<svg viewBox=\"0 0 26 11\" width=\"26\" height=\"11\"><path d=\"M1 5 L25 5 L22 10.5 L4 10.5Z\" fill=\"#8f8a80\"></path><ellipse cx=\"13\" cy=\"5\" rx=\"12.5\" ry=\"4.2\" fill=\"#d9a866\"></ellipse><path d=\"M4 4.5 Q13 0.5 22 4.5\" stroke=\"#f6e2b8\" stroke-width=\"1.6\" fill=\"none\"></path><circle cx=\"9\" cy=\"4\" r=\"0.9\" fill=\"#a8743a\"></circle><circle cx=\"15\" cy=\"3.4\" r=\"0.9\" fill=\"#a8743a\"></circle></svg>")));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:259px;top:157px;width:26px;height:7px;border-radius:50%;background:#4a3826;")), set_391);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:270.5px;top:94px;width:3px;height:66px;background:#4a3826;")), set_391);
bulb_397 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:266px;top:86px;width:12px;height:12px;border-radius:50%;background:#fffbe8;")), set_391);
shade_398 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:36px;height:24px;")), sc_390, ((V)("<svg viewBox=\"0 0 36 24\" width=\"36\" height=\"24\"><path d=\"M9 1 L27 1 L35 20 L1 20Z\" fill=\"#ead6a6\" stroke=\"#6b5236\" stroke-width=\"1.2\"></path><path d=\"M13 1 L10 20 M18 1 L18 20 M23 1 L26 20\" stroke=\"#c8ae78\" stroke-width=\"1\"></path><path d=\"M1 20 L35 20\" stroke=\"#6b5236\" stroke-width=\"1.6\"></path><path d=\"M3 21 v2.5 M7 21 v2.5 M11 21 v2.5 M15 21 v2.5 M19 21 v2.5 M23 21 v2.5 M27 21 v2.5 M31 21 v2.5\" stroke=\"#8a7050\" stroke-width=\"1.1\"></path></svg>")));
tsh_399 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:118px;top:154px;width:84px;height:10px;border-radius:50%;background:rgba(30,20,10,0.3);")), sc_390);
tb_400 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;")), sc_390);
InvokeC(Arr(((V)(132D)), ((V)(184D))), "forEach", ref _mc652[98], Fn((V _arrowThis688, int _argc681, V x_687, V _a684, V _a685, V _a686, V[] _rest682) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(x_687).S("px;top:126px;width:4px;height:32px;background:#6b5236;").End())), tb_400);
}, 1, "", true));
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:124px;top:112px;width:72px;height:22px;border-radius:3px 3px 0 0;background:radial-gradient(circle at 4px 22px,rgba(0,0,0,0) 3.5px,#f2ead8 4px) -4px 0/8px 22px repeat-x;")), tb_400);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:124px;top:112px;width:72px;height:4px;border-radius:2px;background:#fbf7ee;box-shadow:0 1px 0 rgba(90,70,40,0.35);")), tb_400);
ck_401 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:30px;height:30px;transform-origin:50% 100%;")), sc_390);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:-2px;bottom:0;width:34px;height:4px;border-radius:50%;background:#fbf7ee;border:1px solid #b9a98a;box-sizing:border-box;")), ck_401);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:2px;bottom:3px;width:26px;height:12px;border-radius:3px 3px 2px 2px;background:#f2b6c2;")), ck_401);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:2px;bottom:11px;width:26px;height:5px;border-radius:3px;background:radial-gradient(circle at 2.2px 4px,#fffaf2 2.2px,rgba(0,0,0,0) 2.6px) 0 1px/4.33px 5px repeat-x,linear-gradient(#fffaf2 0 2px,rgba(0,0,0,0) 2px);")), ck_401);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:7px;bottom:15px;width:16px;height:9px;border-radius:3px 3px 1px 1px;background:#bfe6d2;")), ck_401);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:7px;bottom:20px;width:16px;height:4px;border-radius:2px;background:radial-gradient(circle at 2px 3px,#fffaf2 2px,rgba(0,0,0,0) 2.4px) 0 1px/4px 4px repeat-x,linear-gradient(#fffaf2 0 1.6px,rgba(0,0,0,0) 1.6px);")), ck_401);
Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:13.8px;bottom:24px;width:2.6px;height:7px;background:repeating-linear-gradient(160deg,#fffaf2 0 1.5px,#e88aa0 1.5px 3px);")), ck_401);
flame_402 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:12.6px;bottom:30.5px;width:5px;height:7px;border-radius:50% 50% 50% 50%/62% 62% 38% 38%;background:radial-gradient(circle at 50% 70%,#fffbe0 0 30%,#ffc94a 60%,#ff8a2a);transform-origin:50% 100%;display:none;")), ck_401);
bite1_403 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:23px;bottom:9px;width:9px;height:9px;border-radius:50%;background:#bfae8c;display:none;")), ck_401);
bite2_404 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:3.5px;bottom:18.5px;width:7px;height:7px;border-radius:50%;background:#bfae8c;display:none;")), ck_401);
cksh_405 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:40px;height:8px;border-radius:50%;background:rgba(30,20,10,0.4);display:none;")), sc_390);
shd_406 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc652[99], Fn((V _arrowThis695, int _argc689, V _a691, V _a692, V _a693, V _a694, V[] _rest690) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:44px;height:7px;border-radius:50%;background:rgba(30,20,10,0.32);display:none;")), sc_390);
}, 0, "", true));
chef_407 = Call(actor_16, V.Undef, sc_390, ((V)("chefbun")), ((V)(W_29)));
fry_408 = Call(actor_16, V.Undef, sc_390, ((V)("frybo")), ((V)(W_29)));
cak_409 = Call(actor_16, V.Undef, sc_390, ((V)("cakey")), ((V)(W_29)));
sil_410 = Call(actor_16, V.Undef, sc_390, ((V)("chefbun")), ((V)(120D)));
SetC(GetC(sil_410, "style", ref _ic696[188]), "filter", ((V)("brightness(0) blur(1.5px)")), ref _ic696[189]);
SetC(GetC(sil_410, "style", ref _ic696[190]), "opacity", ((V)("0.4")), ref _ic696[191]);
InvokeC(Arr(sil_410, chef_407, fry_408, cak_409), "forEach", ref _mc652[100], Fn((V _arrowThis705, int _argc697, V n_703, V i_704, V _a701, V _a702, V[] _rest698) => {
IC[] _ic706 = _ic;
SetC(GetC(n_703, "style", ref _ic706[192]), "zIndex", ((V)((Truthy(i_704) ? 5D : 1D))), ref _ic706[193]);
return default;
}, 2, "", true));
InvokeC(Arr(ck_401, shade_398, pie_396), "forEach", ref _mc652[101], Fn((V _arrowThis714, int _argc707, V n_713, V _a710, V _a711, V _a712, V[] _rest708) => {
IC[] _ic715 = _ic;
SetC(GetC(n_713, "style", ref _ic715[194]), "zIndex", ((V)(6D)), ref _ic715[195]);
return default;
}, 1, "", true));
peel_411 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:18px;height:10px;z-index:6;display:none;")), sc_390, ((V)("<svg viewBox=\"0 0 18 10\" width=\"18\" height=\"10\"><path d=\"M9 7 C6 2 3 2 1 4 C4 4 6 6 8 8Z M9 7 C12 2 15 2 17 4 C14 4 12 6 10 8Z M8 8 C8 4 9 1 10 1 C10 4 10 6 10 8Z\" fill=\"#f2d65a\" stroke=\"#6b5236\" stroke-width=\"0.7\"></path><ellipse cx=\"9\" cy=\"8.4\" rx=\"2.4\" ry=\"1.4\" fill=\"#d9b23a\"></ellipse></svg>")));
splat_412 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:36px;height:29px;z-index:7;display:none;")), sc_390, ((V)("<svg viewBox=\"0 0 30 24\" width=\"36\" height=\"29\"><path d=\"M15 2 C19 1 20 5 23 4 C27 3 29 8 26 10 C30 12 28 17 24 16 C25 21 20 23 17 20 C14 24 9 22 9 18 C4 20 1 15 4 12 C0 9 3 4 7 6 C8 2 12 0 15 2Z\" fill=\"#7a3a2a\" stroke=\"#2a1a10\" stroke-width=\"1\"></path><path d=\"M11 6 C14 4 18 6 20 8 C23 10 22 14 19 15 C16 17 11 16 9 13 C7 10 8 7 11 6Z\" fill=\"#fbf3e0\"></path><circle cx=\"22\" cy=\"6\" r=\"1.4\" fill=\"#d9a866\"></circle><circle cx=\"6\" cy=\"14\" r=\"1.4\" fill=\"#d9a866\"></circle><path d=\"M10 20 q0 3.5 1.5 3.5 q1.5 0 1.5-3.5\" fill=\"#7a3a2a\"></path></svg>")));
mark_413 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:20px;line-height:1;color:#241b12;text-shadow:0 0 2px #fff8e8,0 0 2px #fff8e8;z-index:8;display:none;")), sc_390, ((V)("!")));
hearts_414 = Array_from(Lit(ref _sh[55], _ln[55], ((V)(6D))), Fn((V _arrowThis722, int _argc716, V _a718, V _a719, V _a720, V _a721, V[] _rest717) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:11px;line-height:1;color:#e05a7a;z-index:8;display:none;")), sc_390, ((V)("\u2665")));
}, 0, "", true));
stars_415 = Array_from(Lit(ref _sh[56], _ln[56], ((V)(3D))), Fn((V _arrowThis729, int _argc723, V _a725, V _a726, V _a727, V _a728, V[] _rest724) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;font-size:9px;line-height:1;color:#f6d36a;text-shadow:0 0 1px #241b12;z-index:8;display:none;")), sc_390, ((V)("\u2726")));
}, 0, "", true));
dust_416 = Array_from(Lit(ref _sh[57], _ln[57], ((V)(6D))), Fn((V _arrowThis736, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:9px;height:9px;border-radius:50%;background:#efe6d4;border:1px solid rgba(90,70,40,0.4);box-sizing:border-box;z-index:4;display:none;")), sc_390);
}, 0, "", true));
lines_417 = Array_from(Lit(ref _sh[58], _ln[58], ((V)(6D))), Fn((V _arrowThis743, int _argc737, V _a739, V _a740, V _a741, V _a742, V[] _rest738) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:18px;height:1.5px;border-radius:1px;background:#3a2f22;z-index:4;display:none;")), sc_390);
}, 0, "", true));
slices_418 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc652[102], Fn((V _arrowThis750, int _argc744, V _a746, V _a747, V _a748, V _a749, V[] _rest745) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:20px;height:12px;z-index:8;display:none;")), sc_390, ((V)("<svg viewBox=\"0 0 20 12\" width=\"20\" height=\"12\"><ellipse cx=\"10\" cy=\"10\" rx=\"9.5\" ry=\"2\" fill=\"#fbf7ee\" stroke=\"#b9a98a\" stroke-width=\"0.6\"></ellipse><path d=\"M4 9 L16 9 L16 4 L4 6.5Z\" fill=\"#f2b6c2\"></path><path d=\"M4 6.5 L16 4 L16 2.4 L4 5Z\" fill=\"#fffaf2\"></path></svg>")));
}, 0, "", true));
burn_419 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;z-index:20;")), root_382);
flap_420 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;background:#fff8e8;z-index:21;")), root_382);
bar_421 = Call(el_14, V.Undef, ((V)("div")), ((V)("position:absolute;top:0;width:16px;height:180px;background:#2a1e12;")), flap_420);
walk_422 = Fn((V _arrowThis765, int _argc751, V t_757, V t0_758, V t1_759, V x0_760, V[] _rest752) => {
double ph_766 = 0;
V x1_761 = default;
V v_762 = default;
V amp_764 = default;
x1_761 = (_argc751 > 4 ? _rest752[0] : V.Undef);
v_762 = (_argc751 > 5 ? _rest752[1] : V.Undef);
{ V _t763 = (_argc751 > 6 ? _rest752[2] : V.Undef); if (_t763.IsUndef) _t763 = ((V)(2.5));
amp_764 = _t763; }
ph_766 = ((ToNum(t_757) - ToNum(t0_758)) * 10D);
return Lit(ref _sh[59], _ln[59], v_762, Call(lerp_9, V.Undef, x0_760, x1_761, Call(cl_8, V.Undef, ((V)(((ToNum(t_757) - ToNum(t0_758)) / (ToNum(t1_759) - ToNum(t0_758))))))), ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_766)) * ToNum(amp_764))))), ((V)((FdLibm.Sin(ph_766) * 3D))));
return default;
}, 7, "", true);
run_423 = Fn((V _arrowThis778, int _argc767, V t_773, V t0_774, V t1_775, V x0_776, V[] _rest768) => {
double d_779 = 0;
double ph_780 = 0;
V x1_777 = default;
x1_777 = (_argc767 > 4 ? _rest768[0] : V.Undef);
d_779 = (Gt(x1_777, x0_776) ? 1D : (-1D));
ph_780 = ((ToNum(t_773) - ToNum(t0_774)) * 19D);
return Lit(ref _sh[60], _ln[60], ((V)(((d_779 > 0D) ? "right" : "left"))), Call(lerp_9, V.Undef, x0_776, x1_777, Call(cl_8, V.Undef, ((V)(((ToNum(t_773) - ToNum(t0_774)) / (ToNum(t1_775) - ToNum(t0_774))))))), ((V)((FY_28 - (System.Math.Abs(FdLibm.Sin(ph_780)) * 5D)))), ((V)(((d_779 * 9D) + (FdLibm.Sin(ph_780) * 2D)))), ((V)(d_779)));
return default;
}, 5, "", true);
stand_424 = Fn((V _arrowThis790, int _argc781, V v_787, V x_788, V o_789, V _a786, V[] _rest782) => {
return Object_assign(Lit(ref _sh[61], _ln[61], v_787, x_788, ((V)(FY_28)), ((V)(0D))), o_789);
}, 3, "", true);
return Lit(ref _sh[62], _ln[62], root_382, upd_428);
return default;
}, 0, "cakeCaper", false);
cakeScore_33 = Fn((V _self791, int _argc792, V Q_798, V _a795, V _a796, V _a797, V[] _rest793) => {
MC[] _mc810 = _mc;
V I_799 = default;
V r_800 = default;
if (_self791.IsNullish) _self791 = GlobalV;
I_799 = Call(kit_22, V.Undef, Q_798);
r_800 = Call(rnd_20, V.Undef, ((V)(7D)));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc810[104], Fn((V _arrowThis808, int _argc801, V s_807, V _a804, V _a805, V _a806, V[] _rest802) => {
MC[] _mc809 = _mc;
return InvokeC(Q_798, "tone", ref _mc809[103], Add(s_807, ((V)(0.02))), ((V)(1000D)), ((V)(0.13)), Lit(ref _sh[63], _ln[63], ((V)(0.07))));
}, 1, "", true));
{
double t_811 = 0;
t_811 = 0D;
while (true) {
if (!((t_811 < 59.2))) break;
InvokeC(Q_798, "noise", ref _mc810[105], ((V)(t_811)), ((V)(0.012)), Lit(ref _sh[64], _ln[64], ((V)(2600D)), ((V)((0.01 + (0.005 * (Round((t_811 * 12D)) % 2D)))))));
t_811 = (t_811 + (1D / 12D));
}
}
{
double i_813 = 0;
i_813 = 0D;
while (true) {
if (!((i_813 < 160D))) break;
InvokeC(Q_798, "noise", ref _mc810[106], ((V)((ToNum(Call(r_800, V.Undef)) * 59D))), ((V)(0.008)), Lit(ref _sh[65], _ln[65], ((V)(1200D)), ((V)((0.015 + (0.03 * ToNum(Call(r_800, V.Undef))))))));
i_813++;
}
}
Call(rag_25, V.Undef, I_799, ((V)(3D)), ((V)(16.4)), ((V)(0.4)), ((V)(0.085)));
Call(sneak_26, V.Undef, I_799, ((V)(16.4)), ((V)(20.3)), ((V)(0.3)), ((V)(0.1)));
{
double k_815 = 0;
k_815 = 0D;
while (true) {
if (!((k_815 < 5D))) break;
InvokeC(I_799, "piano", ref _mc810[107], ((V)(((16.4 + (k_815 * 0.52)) + 0.26))), ((V)(91D)), ((V)(0.1)), ((V)(0.05)));
k_815++;
}
}
InvokeC(I_799, "slurp", ref _mc810[108], ((V)(20.3)));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(83D)), ((V)(84D)), ((V)(83D)), ((V)(79D)), ((V)(76D)), ((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(83D))), "forEach", ref _mc810[110], Fn((V _arrowThis825, int _argc817, V m_823, V i_824, V _a821, V _a822, V[] _rest818) => {
MC[] _mc826 = _mc;
return InvokeC(I_799, "piano", ref _mc826[109], ((V)((20.7 + (ToNum(i_824) * 0.14)))), m_823, ((V)(0.3)), ((V)(0.05)));
}, 2, "", true));
InvokeC(I_799, "thud", ref _mc810[111], ((V)(22.4)), ((V)(0.35)));
InvokeC(I_799, "thud", ref _mc810[112], ((V)(22.75)), ((V)(0.4)));
{
double k_827 = 0;
k_827 = 0D;
while (true) {
if (!((k_827 < 8D))) break;
InvokeC(I_799, "chord", ref _mc810[113], ((V)((22.55 + (k_827 * 0.06)))), Arr(((V)(56D)), ((V)(59D)), ((V)(62D)), ((V)(65D))), ((V)(0.1)), ((V)(0.04)));
k_827++;
}
}
{
double k_829 = 0;
k_829 = 0D;
while (true) {
if (!((k_829 < 5D))) break;
InvokeC(I_799, "piano", ref _mc810[114], ((V)((22.9 + (k_829 * 0.12)))), ((V)((84D + (k_829 * 2D)))), ((V)(0.08)), ((V)(0.05)));
k_829++;
}
}
Call(sneak_26, V.Undef, I_799, ((V)(23.9)), ((V)(29.3)), ((V)(0.6)), ((V)(0.07)));
InvokeC(I_799, "tok", ref _mc810[115], ((V)(26.5)));
InvokeC(I_799, "tok", ref _mc810[116], ((V)(26.62)), ((V)(0.1)));
InvokeC(Arr(((V)(27.5)), ((V)(28.7))), "forEach", ref _mc810[118], Fn((V _arrowThis838, int _argc831, V t_837, V _a834, V _a835, V _a836, V[] _rest832) => {
MC[] _mc839 = _mc;
return InvokeC(I_799, "chord", ref _mc839[117], t_837, Arr(((V)(48D)), ((V)(54D)), ((V)(60D)), ((V)(63D))), ((V)(0.4)), ((V)(0.09)));
}, 1, "", true));
InvokeC(Q_798, "tone", ref _mc810[119], ((V)(29.05)), ((V)(300D)), ((V)(0.32)), Lit(ref _sh[66], _ln[66], ((V)(560D)), ((V)(0.3)), ((V)("sawtooth")), ((V)(1400D)), ((V)(0.04)), ((V)(0.05))));
InvokeC(Q_798, "noise", ref _mc810[120], ((V)(29.4)), ((V)(0.25)), Lit(ref _sh[67], _ln[67], ((V)("bandpass")), ((V)(2200D)), ((V)(0.9)), ((V)(0.28))));
InvokeC(I_799, "whistle", ref _mc810[121], ((V)(29.45)), ((V)(600D)), ((V)(1900D)), ((V)(0.5)));
InvokeC(I_799, "chord", ref _mc810[122], ((V)(29.55)), Arr(((V)(55D)), ((V)(61D)), ((V)(64D)), ((V)(70D))), ((V)(0.5)), ((V)(0.08)));
InvokeC(I_799, "chord", ref _mc810[123], ((V)(30D)), Arr(((V)(36D)), ((V)(43D)), ((V)(48D)), ((V)(55D))), ((V)(1.2)), ((V)(0.1)));
InvokeC(I_799, "crash", ref _mc810[124], ((V)(30D)));
Call(rag_25, V.Undef, I_799, ((V)(31.6)), ((V)(39.4)), ((V)(0.25)), ((V)(0.08)));
InvokeC(Arr(((V)(31.6)), ((V)(33.8))), "forEach", ref _mc810[125], Fn((V _arrowThis847, int _argc840, V t_846, V _a843, V _a844, V _a845, V[] _rest841) => {
return Invoke(I_799, "whistle", t_846, ((V)(900D)), ((V)(1500D)), ((V)(0.25)), ((V)(0.05)));
}, 1, "", true));
InvokeC(I_799, "whoosh", ref _mc810[126], ((V)(36.6)));
InvokeC(I_799, "splat", ref _mc810[127], ((V)(37D)));
Invoke(I_799, "whistle", ((V)(38.4)), ((V)(1200D)), ((V)(1800D)), ((V)(0.3)), ((V)(0.05)));
Invoke(I_799, "whistle", ((V)(39.4)), ((V)(420D)), ((V)(1700D)), ((V)(0.35)), ((V)(0.1)));
InvokeC(I_799, "thud", ref _mc810[128], ((V)(40.1)), ((V)(0.55)));
InvokeC(Q_798, "noise", ref _mc810[129], ((V)(40.1)), ((V)(0.3)), Lit(ref _sh[68], _ln[68], ((V)("lowpass")), ((V)(900D)), ((V)(0.2))));
{
double k_848 = 0;
k_848 = 0D;
while (true) {
if (!((k_848 < 5D))) break;
InvokeC(I_799, "chirp", ref _mc810[130], ((V)((40.3 + (k_848 * 0.24)))));
k_848++;
}
}
InvokeC(I_799, "tok", ref _mc810[131], ((V)(41.2)), ((V)(0.08)));
InvokeC(I_799, "tok", ref _mc810[132], ((V)(41.35)), ((V)(0.08)));
InvokeC(I_799, "thud", ref _mc810[133], ((V)(41.6)), ((V)(0.4)));
InvokeC(I_799, "tok", ref _mc810[134], ((V)(41.6)), ((V)(0.16)));
Invoke(I_799, "whistle", ((V)(41.6)), ((V)(500D)), ((V)(2100D)), ((V)(0.9)), ((V)(0.08)));
{
double t_850 = 0;
t_850 = 41.9;
while (true) {
if (!((t_850 < 46.2))) break;
InvokeC(Q_798, "noise", ref _mc810[135], ((V)(t_850)), ((V)(0.04)), Lit(ref _sh[69], _ln[69], ((V)("bandpass")), ((V)(1600D)), ((V)(0.8)), ((V)((0.025 + ((0.07 * (t_850 - 41.9)) / 4.3))))));
t_850 = (t_850 + 0.045);
}
}
Invoke(I_799, "whistle", ((V)(45.4)), ((V)(2000D)), ((V)(520D)), ((V)(0.8)), ((V)(0.08)));
InvokeC(I_799, "thud", ref _mc810[136], ((V)(45.45)), ((V)(0.3)));
InvokeC(I_799, "thud", ref _mc810[137], ((V)(45.5)), ((V)(0.3)));
InvokeC(I_799, "crash", ref _mc810[138], ((V)(46.2)), ((V)(0.16)));
Invoke(I_799, "chord", ((V)(46.2)), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(0.9)), ((V)(0.08)), ((V)(0.02)));
InvokeC(Q_798, "tone", ref _mc810[139], ((V)(46.2)), ((V)(200D)), ((V)(0.3)), Lit(ref _sh[70], _ln[70], ((V)(620D)), ((V)(0.25)), ((V)(0.12))));
Call(rag_25, V.Undef, I_799, ((V)(46.4)), ((V)(48D)), ((V)(0.4)), ((V)(0.08)));
InvokeC(Arr(Arr(((V)(0D)), ((V)(67D)), ((V)(0.75))), Arr(((V)(0.75)), ((V)(67D)), ((V)(0.25))), Arr(((V)(1D)), ((V)(69D)), ((V)(1D))), Arr(((V)(2D)), ((V)(67D)), ((V)(1D))), Arr(((V)(3D)), ((V)(72D)), ((V)(1D))), Arr(((V)(4D)), ((V)(71D)), ((V)(2D)))), "forEach", ref _mc810[142], Fn((V _arrowThis865, int _argc852, V _a854, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc866 = _mc;
V o_860 = default;
V m_862 = default;
V d_864 = default;
{ V _t858 = ListOf(_a854);
{ V _t859 = GetIdx(_t858, 0D);
o_860 = _t859; }
{ V _t861 = GetIdx(_t858, 1D);
m_862 = _t861; }
{ V _t863 = GetIdx(_t858, 2D);
d_864 = _t863; }
}
InvokeC(I_799, "piano", ref _mc866[140], ((V)((48.3 + (ToNum(o_860) * 0.32)))), Add(m_862, ((V)(12D))), ((V)(((ToNum(d_864) * 0.32) + 0.1))), ((V)(0.08)));
InvokeC(I_799, "piano", ref _mc866[141], ((V)((48.3 + (ToNum(o_860) * 0.32)))), m_862, ((V)((ToNum(d_864) * 0.32))), ((V)(0.04)));
return default;
}, 1, "", true));
Call(rag_25, V.Undef, I_799, ((V)(50.4)), ((V)(55.6)), ((V)(0.4)), ((V)(0.085)), ((V)(4D)));
InvokeC(I_799, "slurp", ref _mc810[143], ((V)(55.1)), ((V)(0.08)));
InvokeC(Arr(((V)(84D)), ((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(72D)), ((V)(76D)), ((V)(79D))), "forEach", ref _mc810[145], Fn((V _arrowThis875, int _argc867, V m_873, V i_874, V _a871, V _a872, V[] _rest868) => {
MC[] _mc876 = _mc;
return InvokeC(I_799, "piano", ref _mc876[144], ((V)((55.4 + (ToNum(i_874) * 0.08)))), m_873, ((V)(0.1)), ((V)(0.06)));
}, 2, "", true));
Invoke(I_799, "chord", ((V)(56.2)), Arr(((V)(43D)), ((V)(53D)), ((V)(59D)), ((V)(62D)), ((V)(67D))), ((V)(0.7)), ((V)(0.07)), ((V)(0.04)));
Invoke(I_799, "chord", ((V)(56.9)), Arr(((V)(36D)), ((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(72D))), ((V)(1.6)), ((V)(0.08)), ((V)(0.04)));
InvokeC(Q_798, "noise", ref _mc810[146], ((V)(58.4)), ((V)(0.8)), Lit(ref _sh[71], _ln[71], ((V)("lowpass")), ((V)(400D)), ((V)(3000D)), ((V)(0.06)), ((V)(0.5))));
{
double t_877 = 0;
t_877 = 59.2;
while (true) {
if (!((t_877 < 60D))) break;
InvokeC(Q_798, "noise", ref _mc810[147], ((V)(t_877)), ((V)(0.015)), Lit(ref _sh[72], _ln[72], ((V)(1200D)), ((V)(0.06))));
t_877 = (t_877 + (1D / 14D));
}
}
return default;
}, 1, "cakeScore", false);
record_36 = Fn((V _self879, int _argc880, V mv_886, V _a883, V _a884, V _a885, V[] _rest881) => {
MC[] _mc915 = _mc;
IC[] _ic889 = _ic;
V R_887 = default;
V Q_888 = default;
if (_self879.IsNullish) _self879 = GlobalV;
if (Truthy(GetC(mv_886, "_rec", ref _ic889[196]))) {
return GetC(mv_886, "_rec", ref _ic889[197]);
}
R_887 = Arr();
Q_888 = Lit(ref _sh[73], _ln[73], Fn((V _arrowThis900, int _argc890, V t_896, V f_897, V d_898, V o_899, V[] _rest891) => {
MC[] _mc902 = _mc;
return PushC(R_887, ref _mc902[148], Arr(t_896, ((V)("t")), f_897, d_898, (o_899 is var _t901 && Truthy(_t901) ? _t901 : NewObj(0).V)));
}, 4, "tone", true), Fn((V _arrowThis912, int _argc903, V t_909, V d_910, V o_911, V _a908, V[] _rest904) => {
MC[] _mc914 = _mc;
return PushC(R_887, ref _mc914[149], Arr(t_909, ((V)("n")), d_910, (o_911 is var _t913 && Truthy(_t913) ? _t913 : NewObj(0).V)));
}, 3, "noise", true));
if (Truthy(GetC(mv_886, "score", ref _ic889[198]))) {
InvokeC(mv_886, "score", ref _mc915[150], Q_888);
}
InvokeC(R_887, "sort", ref _mc915[151], Fn((V _arrowThis924, int _argc916, V a_922, V b_923, V _a920, V _a921, V[] _rest917) => {
return ((V)((ToNum(GetI(a_922, 0)) - ToNum(GetI(b_923, 0)))));
}, 2, "", true));
return SetC(mv_886, "_rec", R_887, ref _ic889[199]);
return default;
}, 1, "record", false);
if (Truthy(GetC(GV("window", ref _ic925[200]), "SquadMovies", ref _ic925[201]))) {
return default;
}
if (!(Truthy(InvokeC(GV("document", ref _ic925[202]), "querySelector", ref _mc926[152], ((V)("link[data-sm-font]")))))) {
V l_927 = default;
l_927 = InvokeC(GV("document", ref _ic925[203]), "createElement", ref _mc926[153], ((V)("link")));
SetC(l_927, "rel", ((V)("stylesheet")), ref _ic925[204]);
SetC(l_927, "href", ((V)("vendor/css/g-51f30313213d.css")), ref _ic925[205]);
InvokeC(l_927, "setAttribute", ref _mc926[154], ((V)("data-sm-font")), ((V)("1")));
InvokeC(GetC(GV("document", ref _ic925[206]), "head", ref _ic925[207]), "appendChild", ref _mc926[155], l_927);
}
cl_8 = Fn((V _arrowThis939, int _argc928, V v_934, V _a931, V _a932, V _a933, V[] _rest929) => {
V a_936 = default;
V b_938 = default;
{ V _t935 = _a931; if (_t935.IsUndef) _t935 = ((V)(0D));
a_936 = _t935; }
{ V _t937 = _a932; if (_t937.IsUndef) _t937 = ((V)(1D));
b_938 = _t937; }
return ((V)(Max(ToNum(a_936), Min(ToNum(b_938), ToNum(v_934)))));
}, 3, "", true);
lerp_9 = Fn((V _arrowThis946, int _argc940, V a_538, V b_539, V u_540, V _a945, V[] _rest941) => {
return Add(a_538, ((V)(((ToNum(b_539) - ToNum(a_538)) * ToNum(u_540)))));
}, 3, "", true);
E_10 = Lit(ref _sh[74], _ln[74], Fn((V _arrowThis954, int _argc947, V x_953, V _a950, V _a951, V _a952, V[] _rest948) => {
return x_953;
}, 1, "lin", true), Fn((V _arrowThis962, int _argc955, V x_961, V _a958, V _a959, V _a960, V[] _rest956) => {
return ((V)((ToNum(x_961) * ToNum(x_961))));
}, 1, "in", true), Fn((V _arrowThis970, int _argc963, V x_969, V _a966, V _a967, V _a968, V[] _rest964) => {
return ((V)((1D - Pow((1D - ToNum(x_969)), 3D))));
}, 1, "out", true), Fn((V _arrowThis978, int _argc971, V x_977, V _a974, V _a975, V _a976, V[] _rest972) => {
return ((V)((LtN(x_977, 0.5) ? (((4D * ToNum(x_977)) * ToNum(x_977)) * ToNum(x_977)) : (1D - (Pow((((-2D) * ToNum(x_977)) + 2D), 3D) / 2D)))));
}, 1, "io", true), Fn((V _arrowThis986, int _argc979, V x_985, V _a982, V _a983, V _a984, V[] _rest980) => {
double c1_987 = 0;
double c3_988 = 0;
c1_987 = 1.70158;
c3_988 = (c1_987 + 1D);
return ((V)(((1D + (c3_988 * Pow((ToNum(x_985) - 1D), 3D))) + (c1_987 * Pow((ToNum(x_985) - 1D), 2D)))));
return default;
}, 1, "back", true));
P_11 = Fn((V _arrowThis1001, int _argc989, V t_995, V a_996, V b_997, V _a994, V[] _rest990) => {
IC[] _ic999 = _ic;
V e_1000 = default;
{ V _t998 = _a994; if (_t998.IsUndef) _t998 = GetC(E_10, "out", ref _ic999[208]);
e_1000 = _t998; }
return Call(e_1000, V.Undef, Call(cl_8, V.Undef, ((V)(((ToNum(t_995) - ToNum(a_996)) / (ToNum(b_997) - ToNum(a_996)))))));
}, 4, "", true);
kf_12 = Fn((V _arrowThis1013, int _argc1002, V t_1008, V K_1009, V _a1006, V _a1007, V[] _rest1003) => {
IC[] _ic1011 = _ic;
V e_1012 = default;
{ V _t1010 = _a1006; if (_t1010.IsUndef) _t1010 = GetC(E_10, "lin", ref _ic1011[209]);
e_1012 = _t1010; }
if (Le(t_1008, GetI(GetI(K_1009, 0), 0))) {
return GetI(GetI(K_1009, 0), 1);
}
{
double i_1014 = 0;
i_1014 = 1D;
while (true) {
if (!(Lt(((V)(i_1014)), GetLen(K_1009)))) break;
if (Le(t_1008, GetI(GetIdx(K_1009, i_1014), 0))) {
V a_1016 = default;
V b_1017 = default;
a_1016 = GetIdx(K_1009, (i_1014 - 1D));
b_1017 = GetIdx(K_1009, i_1014);
return Call(lerp_9, V.Undef, GetI(a_1016, 1), GetI(b_1017, 1), Call(e_1012, V.Undef, ((V)(((ToNum(t_1008) - ToNum(GetI(a_1016, 0))) / ToNum((((V)((ToNum(GetI(b_1017, 0)) - ToNum(GetI(a_1016, 0))))) is var _t1019 && Truthy(_t1019) ? _t1019 : ((V)(1D)))))))));
}
i_1014++;
}
}
return GetI(GetIdx(K_1009, (ToNum(GetLen(K_1009)) - 1D)), 1);
return default;
}, 3, "", true);
hop_13 = Fn((V _arrowThis1030, int _argc1020, V t_1026, V a_1027, V d_1028, V h_1029, V[] _rest1021) => {
return ((V)(((Gt(t_1026, a_1027) && Lt(t_1026, Add(a_1027, d_1028))) ? (FdLibm.Sin(((System.Math.PI * (ToNum(t_1026) - ToNum(a_1027))) / ToNum(d_1028))) * ToNum(h_1029)) : 0D)));
}, 4, "", true);
art_15 = Fn((V _arrowThis1039, int _argc1031, V k_1037, V v_1038, V _a1035, V _a1036, V[] _rest1032) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_1037).S("/").V(k_1037).S("-").V(v_1038).S(".svg").End()));
}, 2, "", true);
put_18 = Fn((V _arrowThis1055, int _argc1040, V n_1046, V x_1047, V y_1048, V _a1045, V[] _rest1041) => {
MC[] _mc1057 = _mc;
IC[] _ic1056 = _ic;
V k_1050 = default;
V r_1052 = default;
V o_1054 = default;
{ V _t1049 = _a1045; if (_t1049.IsUndef) _t1049 = ((V)(1D));
k_1050 = _t1049; }
{ V _t1051 = (_argc1040 > 4 ? _rest1041[0] : V.Undef); if (_t1051.IsUndef) _t1051 = ((V)(0D));
r_1052 = _t1051; }
{ V _t1053 = (_argc1040 > 5 ? _rest1041[1] : V.Undef); if (_t1053.IsUndef) _t1053 = ((V)(1D));
o_1054 = _t1053; }
if (LeN(o_1054, 0.001)) {
SetC(GetC(n_1046, "style", ref _ic1056[210]), "display", ((V)("none")), ref _ic1056[211]);
return default;
}
SetC(GetC(n_1046, "style", ref _ic1056[212]), "display", ((V)("block")), ref _ic1056[213]);
SetC(GetC(n_1046, "style", ref _ic1056[214]), "opacity", InvokeC(o_1054, "toFixed", ref _mc1057[156], ((V)(3D))), ref _ic1056[215]);
SetC(GetC(n_1046, "style", ref _ic1056[216]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_1047, "toFixed", ref _mc1057[157], ((V)(2D)))).S("px,").V(InvokeC(y_1048, "toFixed", ref _mc1057[158], ((V)(2D)))).S("px) translate(-50%,-50%) rotate(").V(InvokeC(r_1052, "toFixed", ref _mc1057[159], ((V)(2D)))).S("deg) scale(").V(InvokeC(k_1050, "toFixed", ref _mc1057[160], ((V)(3D)))).S(")").End())), ref _ic1056[217]);
return default;
}, 6, "", true);
show_19 = Fn((V _arrowThis1066, int _argc1058, V n_1064, V on_1065, V _a1062, V _a1063, V[] _rest1059) => {
IC[] _ic1068 = _ic;
V d_1067 = default;
d_1067 = ((V)((Truthy(on_1065) ? "block" : "none")));
if (!SEq(GetC(GetC(n_1064, "style", ref _ic1068[218]), "display", ref _ic1068[219]), d_1067)) {
SetC(GetC(n_1064, "style", ref _ic1068[220]), "display", d_1067, ref _ic1068[221]);
}
return default;
}, 2, "", true);
rnd_20 = Fn((V _arrowThis1076, int _argc1069, V s_1075, V _a1072, V _a1073, V _a1074, V[] _rest1070) => {
return Fn((V _arrowThis1083, int _argc1077, V _a1079, V _a1080, V _a1081, V _a1082, V[] _rest1078) => {
MC[] _mc1086 = _mc;
IC[] _ic1085 = _ic;
V x_1084 = default;
s_1075 = ((V)(((double)(ToInt32(ToNum(s_1075)) | ToInt32(0D)))));
s_1075 = ((V)(((double)(ToInt32(ToNum(Add(s_1075, ((V)(1831565813D))))) | ToInt32(0D)))));
x_1084 = InvokeC(GV("Math", ref _ic1085[222]), "imul", ref _mc1086[161], ((V)(((double)(ToInt32(ToNum(s_1075)) ^ ToInt32(((double)(ToUint32(ToNum(s_1075)) >> (int)(ToUint32(15D) & 31)))))))), ((V)(((double)(ToInt32(1D) | ToInt32(ToNum(s_1075)))))));
x_1084 = ((V)(((double)(ToInt32(ToNum(Add(x_1084, InvokeC(GV("Math", ref _ic1085[223]), "imul", ref _mc1086[162], ((V)(((double)(ToInt32(ToNum(x_1084)) ^ ToInt32(((double)(ToUint32(ToNum(x_1084)) >> (int)(ToUint32(7D) & 31)))))))), ((V)(((double)(ToInt32(61D) | ToInt32(ToNum(x_1084)))))))))) ^ ToInt32(ToNum(x_1084))))));
return ((V)((((double)(ToUint32(((double)(ToInt32(ToNum(x_1084)) ^ ToInt32(((double)(ToUint32(ToNum(x_1084)) >> (int)(ToUint32(14D) & 31))))))) >> (int)(ToUint32(0D) & 31))) / 4294967296D)));
return default;
}, 0, "", true);
}, 1, "", true);
mtof_21 = Fn((V _arrowThis1093, int _argc1087, V m_116, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
return ((V)((440D * Pow(2D, ((ToNum(m_116) - 69D) / 12D)))));
}, 1, "", true);
RCH_23 = Arr(Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(41D)), ((V)(36D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(41D)), ((V)(36D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(36D)), ((V)(43D)), Arr(((V)(52D)), ((V)(55D)), ((V)(60D)))), Arr(((V)(45D)), ((V)(40D)), Arr(((V)(55D)), ((V)(61D)), ((V)(64D)))), Arr(((V)(38D)), ((V)(45D)), Arr(((V)(54D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(43D)), ((V)(38D)), Arr(((V)(53D)), ((V)(59D)), ((V)(62D)))));
RMEL_24 = Arr(Arr(Arr(((V)(0D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.75))), Arr(((V)(2D)), ((V)(83D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(79D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(1D))), Arr(((V)(3D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(3.5)), ((V)(72D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.75))), Arr(((V)(2D)), ((V)(81D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(86D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(84D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(81D)), ((V)(1D))), Arr(((V)(3D)), ((V)(80D)), ((V)(0.5))), Arr(((V)(3.5)), ((V)(81D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(79D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(72D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(76D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(79D)), ((V)(0.75))), Arr(((V)(3D)), ((V)(84D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(85D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(84D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(76D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(79D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(81D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(84D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(81D)), ((V)(0.5))), Arr(((V)(2D)), ((V)(78D)), ((V)(0.5))), Arr(((V)(2.5)), ((V)(74D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(72D)), ((V)(1D)))), Arr(Arr(((V)(0D)), ((V)(71D)), ((V)(0.5))), Arr(((V)(0.5)), ((V)(74D)), ((V)(0.5))), Arr(((V)(1D)), ((V)(77D)), ((V)(0.5))), Arr(((V)(1.5)), ((V)(79D)), ((V)(1D))), Arr(((V)(2.5)), ((V)(83D)), ((V)(0.5))), Arr(((V)(3D)), ((V)(84D)), ((V)(1D)))));
FY_28 = 164D;
W_29 = 60D;
CARDS_30 = Arr(Arr(((V)(3D)), ((V)(6.2)), ((V)("<div style=\"font-size:10px;letter-spacing:3px;\">THE GREAT</div><div style=\"font-size:32px;line-height:1.05;margin-top:2px;\">CAKE CAPER</div><div style=\"font-size:7.5px;letter-spacing:2px;margin-top:10px;\">STARRING CHEF BUN &middot; FRYBO &middot; CAKEY</div>"))), Arr(((V)(6.2)), ((V)(8.6)), ((V)("Chef Bun baked a birthday cake<br>for Cakey..."))), Arr(((V)(14.2)), ((V)(16.4)), ((V)("...but somebody else<br>could smell frosting!"))), Arr(((V)(30D)), ((V)(31.6)), ((V)("<div style=\"font-size:42px;\">HEY!!</div>"))), Arr(((V)(48D)), ((V)(50.4)), ((V)("Happy Birthday,<br><span style=\"font-size:28px;\">Cakey!</span>"))), Arr(((V)(56.2)), ((V)(60D)), ((V)("<div style=\"font-size:36px;\">THE END</div><div style=\"font-size:7.5px;letter-spacing:2px;margin-top:8px;white-space:nowrap;\">A CUTEFUNNYCREATURES PICTURE</div>"))));
SCN_31 = Arr(Arr(((V)(8.6)), ((V)(14.2))), Arr(((V)(16.4)), ((V)(30D))), Arr(((V)(31.6)), ((V)(48D))), Arr(((V)(50.4)), ((V)(56.2))));
beatsOf_34 = Fn((V _arrowThis1101, int _argc1094, V S_1100, V _a1097, V _a1098, V _a1099, V[] _rest1095) => {
return Fn((V _arrowThis1109, int _argc1102, V t_1108, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
{
foreach (V _k1110 in new JsIter(S_1100)) {
V a_1111 = default;
V b_1112 = default;
V B_1113 = default;
{ V _t1114 = ListOf(_k1110);
{ V _t1115 = GetIdx(_t1114, 0D);
a_1111 = _t1115; }
{ V _t1116 = GetIdx(_t1114, 1D);
b_1112 = _t1116; }
{ V _t1117 = GetIdx(_t1114, 2D);
B_1113 = _t1117; }
}
if ((Ge(t_1108, a_1111) && Lt(t_1108, b_1112))) {
double x_1118 = 0;
x_1118 = ((ToNum(t_1108) - ToNum(a_1111)) / ToNum(B_1113));
return Lit(ref _sh[75], _ln[75], ((V)(System.Math.Floor(x_1118))), ((V)((x_1118 - System.Math.Floor(x_1118)))), ((V)((LtN(B_1113, 0.3) ? 1D : 0.7))));
}
}
}
return V.Null;
return default;
}, 1, "", true);
}, 1, "", true);
list_35 = Arr(Lit(ref _sh[76], _ln[76], ((V)("cake")), ((V)(1D)), ((V)("The Great Cake Caper")), ((V)(60D)), (true ? V.True : V.False), cakeCaper_32, cakeScore_33, Call(beatsOf_34, V.Undef, Arr(Arr(((V)(3D)), ((V)(16.4)), ((V)(0.4))), Arr(((V)(16.4)), ((V)(20.3)), ((V)(0.6))), Arr(((V)(23.9)), ((V)(29.3)), ((V)(0.6))), Arr(((V)(31.6)), ((V)(39.4)), ((V)(0.25))), Arr(((V)(46.4)), ((V)(48D)), ((V)(0.4))), Arr(((V)(50.4)), ((V)(55.6)), ((V)(0.4))))), Arr(Arr(((V)(20.6)), ((V)("laugh"))), Arr(((V)(24.3)), ((V)("laugh"))), Arr(((V)(27.7)), ((V)("laugh"))), Arr(((V)(29.6)), ((V)("gasp"))), Arr(((V)(37.1)), ((V)("laugh"))), Arr(((V)(39.7)), ((V)("laugh"))), Arr(((V)(41.8)), ((V)("gasp"))), Arr(((V)(46.4)), ((V)("cheer"))), Arr(((V)(53.5)), ((V)("cheer"))), Arr(((V)(55.4)), ((V)("laugh"))), Arr(((V)(59.3)), ((V)("laugh"))))), Lit(ref _sh[77], _ln[77], ((V)("moonpie")), ((V)(2D)), ((V)("Who Ate the Moon Pie?")), ((V)(120D))), Lit(ref _sh[78], _ln[78], ((V)("lantern")), ((V)(3D)), ((V)("The Lantern of Lost Woods")), ((V)(180D))), Lit(ref _sh[79], _ln[79], ((V)("trek")), ((V)(4D)), ((V)("Squad Trek: Mission to Planet Sprinkle")), ((V)(240D))), Lit(ref _sh[80], _ln[80], ((V)("musical")), ((V)(5D)), ((V)("Squish Squad: The Musical")), ((V)(300D))));
def_37 = Fn((V _arrowThis1127, int _argc1119, V id_1125, V o_1126, V _a1123, V _a1124, V[] _rest1120) => {
MC[] _mc1138 = _mc;
IC[] _ic1139 = _ic;
V m_1128 = default;
m_1128 = InvokeC(list_35, "find", ref _mc1138[163], Fn((V _arrowThis1136, int _argc1129, V x_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
IC[] _ic1137 = _ic;
return (SEq(GetC(x_1135, "id", ref _ic1137[224]), id_1125) ? V.True : V.False);
}, 1, "", true));
if (Truthy(m_1128)) {
Object_assign(m_1128, o_1126);
SetC(m_1128, "_rec", V.Null, ref _ic1139[225]);
}
return default;
}, 2, "", true);
SetC(GV("window", ref _ic925[226]), "SquadMovies", Lit(ref _sh[81], _ln[81], list_35, look_27, record_36, def_37), ref _ic925[227]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
