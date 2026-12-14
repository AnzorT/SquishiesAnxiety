// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H477(double v_478) { return (Round((v_478 * 100D)) / 100D); }
        // cl (yard-games.js:21), called directly
        static double H1548(double v_797, double a_798, double b_799) { return ((v_797 < a_798) ? a_798 : ((v_797 > b_799) ? b_799 : v_797)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(449);
_mc = NewMC(179);
_sh = new Shape[109];
_ln = new string[][] {
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "style" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "onclick" },
new string[] { "cls", "onclick" },
new string[] { "cls" },
new string[] { "cls", "onclick" },
new string[] { "src", "name" },
new string[] { "cls" },
new string[] { "opp" },
new string[] { "cls", "aria-label", "onclick" },
new string[] { "cls", "role", "aria-label" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "onclick" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "onclick" },
new string[] { "cls" },
new string[] { "viewBox", "class", "preserveAspectRatio" },
new string[] { "cls" },
new string[] { "viewBox", "class", "preserveAspectRatio" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "aria-label" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "style" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "r", "fill", "opacity" },
new string[] { "e", "x", "y", "vx", "vy", "g", "life", "t", "rot", "vr", "k" },
new string[] { "x", "y", "t", "id" },
new string[] { "GAMES" },
new string[] { "o", "i", "io", "back" },
new string[] { "S", "D", "cl", "lerp", "SM", "r2", "set", "ease", "track", "TAU" },
new string[] { "best", "player", "plays" },
new string[] { "pop", "boing", "thud", "swish", "score", "miss", "tick", "splash", "clang", "whoosh", "tap", "win" },
new string[] { "cls", "style" },
new string[] { "fidgets" },
new string[] { "x", "y" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "flowers", "blades" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls", "aria-label", "onclick" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "x", "y", "size", "shadow" },
new string[] { "cls", "role" },
new string[] { "cls", "aria-label", "title", "role", "onclick" },
new string[] { "src", "alt", "loading" },
new string[] { "cls" },
new string[] { "cls", "style", "onclick" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "root" },
new string[] { "cls" },
new string[] { "cls" },
new string[] { "cls" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc916 = _mc;
IC[] _ic738 = _ic;
V NS_8 = default;
double TAU_9 = 0;
double W_10 = 0;
double H_11 = 0;
V YG_12 = default;
V S_13 = default;
V D_14 = default;
V cl_15 = default;
V lerp_16 = default;
V SM_17 = default;
V r2_18 = default;
V set_19 = default;
V ease_20 = default;
V track_21 = default;
V LS_22 = default;
V SAVE_23 = default;
V save_24 = default;
V AC_25 = default;
V muted_26 = default;
V ac_27 = default;
V tone_28 = default;
V noise_29 = default;
V SFX_30 = default;
V defs_31 = default;
V ST_32 = default;
V C_33 = default;
V P_34 = default;
V BL_35 = default;
double pid_36 = 0;
V run_37 = default;
V roster_38 = default;
V playerC_39 = default;
V thumb_40 = default;
if (_self1.IsNullish) _self1 = GlobalV;
tone_28 = Fn((V _self41, int _argc42, V f0_48, V f1_49, V dur_50, V type_51, V[] _rest43) => {
MC[] _mc60 = _mc;
IC[] _ic58 = _ic;
V a_54 = default;
V t_55 = default;
V o_56 = default;
V g_57 = default;
V vol_52 = default;
V delay_53 = default;
if (_self41.IsNullish) _self41 = GlobalV;
vol_52 = (_argc42 > 4 ? _rest43[0] : V.Undef);
delay_53 = (_argc42 > 5 ? _rest43[1] : V.Undef);
a_54 = Call(ac_27, V.Undef);
if (!(Truthy(a_54))) {
return default;
}
t_55 = Add(GetC(a_54, "currentTime", ref _ic58[0]), (delay_53 is var _t59 && Truthy(_t59) ? _t59 : ((V)(0D))));
o_56 = InvokeC(a_54, "createOscillator", ref _mc60[0]);
g_57 = InvokeC(a_54, "createGain", ref _mc60[1]);
SetC(o_56, "type", (type_51 is var _t61 && Truthy(_t61) ? _t61 : ((V)("sine"))), ref _ic58[1]);
InvokeC(GetC(o_56, "frequency", ref _ic58[2]), "setValueAtTime", ref _mc60[2], f0_48, t_55);
if (Truthy(f1_49)) {
InvokeC(GetC(o_56, "frequency", ref _ic58[3]), "exponentialRampToValueAtTime", ref _mc60[3], f1_49, Add(t_55, dur_50));
}
InvokeC(GetC(g_57, "gain", ref _ic58[4]), "setValueAtTime", ref _mc60[4], ((V)(0.0001)), t_55);
InvokeC(GetC(g_57, "gain", ref _ic58[5]), "exponentialRampToValueAtTime", ref _mc60[5], (vol_52 is var _t62 && Truthy(_t62) ? _t62 : ((V)(0.18))), Add(t_55, ((V)(0.012))));
InvokeC(GetC(g_57, "gain", ref _ic58[6]), "exponentialRampToValueAtTime", ref _mc60[6], ((V)(0.0001)), Add(t_55, dur_50));
InvokeC(o_56, "connect", ref _mc60[7], g_57);
InvokeC(g_57, "connect", ref _mc60[8], GetC(a_54, "destination", ref _ic58[7]));
InvokeC(o_56, "start", ref _mc60[9], t_55);
InvokeC(o_56, "stop", ref _mc60[10], Add(Add(t_55, dur_50), ((V)(0.02))));
return default;
}, 6, "tone", false);
noise_29 = Fn((V _self63, int _argc64, V dur_70, V vol_71, V lp_72, V delay_73, V[] _rest65) => {
MC[] _mc84 = _mc;
IC[] _ic82 = _ic;
V a_74 = default;
V t_75 = default;
double n_76 = 0;
V b_77 = default;
V d_78 = default;
V s_79 = default;
V f_80 = default;
V g_81 = default;
if (_self63.IsNullish) _self63 = GlobalV;
a_74 = Call(ac_27, V.Undef);
if (!(Truthy(a_74))) {
return default;
}
t_75 = Add(GetC(a_74, "currentTime", ref _ic82[8]), (delay_73 is var _t83 && Truthy(_t83) ? _t83 : ((V)(0D))));
n_76 = System.Math.Floor((ToNum(GetC(a_74, "sampleRate", ref _ic82[9])) * ToNum(dur_70)));
b_77 = InvokeC(a_74, "createBuffer", ref _mc84[11], ((V)(1D)), ((V)(n_76)), GetC(a_74, "sampleRate", ref _ic82[10]));
d_78 = InvokeC(b_77, "getChannelData", ref _mc84[12], ((V)(0D)));
{
double i_85 = 0;
i_85 = 0D;
while (true) {
if (!((i_85 < n_76))) break;
SetIdx(d_78, i_85, ((V)((((ToNum(InvokeC(GV("Math", ref _ic82[11]), "random", ref _mc84[13])) * 2D) - 1D) * Pow((1D - (i_85 / n_76)), 2D)))));
i_85++;
}
}
s_79 = InvokeC(a_74, "createBufferSource", ref _mc84[14]);
f_80 = InvokeC(a_74, "createBiquadFilter", ref _mc84[15]);
g_81 = InvokeC(a_74, "createGain", ref _mc84[16]);
SetC(s_79, "buffer", b_77, ref _ic82[12]);
SetC(f_80, "type", ((V)("lowpass")), ref _ic82[13]);
SetC(GetC(f_80, "frequency", ref _ic82[14]), "value", (lp_72 is var _t87 && Truthy(_t87) ? _t87 : ((V)(1800D))), ref _ic82[15]);
SetC(GetC(g_81, "gain", ref _ic82[16]), "value", (vol_71 is var _t88 && Truthy(_t88) ? _t88 : ((V)(0.2))), ref _ic82[17]);
InvokeC(s_79, "connect", ref _mc84[17], f_80);
InvokeC(f_80, "connect", ref _mc84[18], g_81);
InvokeC(g_81, "connect", ref _mc84[19], GetC(a_74, "destination", ref _ic82[18]));
InvokeC(s_79, "start", ref _mc84[20], t_75);
return default;
}, 4, "noise", false);
defs_31 = Fn((V _self89, int _argc90, V svg_96, V _a93, V _a94, V _a95, V[] _rest91) => {
IC[] _ic98 = _ic;
V d_97 = default;
if (_self89.IsNullish) _self89 = GlobalV;
d_97 = Call(S_13, V.Undef, ((V)("defs")), NewObj(0).V, svg_96);
SetC(d_97, "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"ygBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<radialGradient id=\"ygWhite\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.6\" stop-color=\"#eef0f6\"/><stop offset=\"1\" stop-color=\"#b8bccb\"/></radialGradient>").S("<radialGradient id=\"ygGlow\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ygSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cc6ff\"/><stop offset=\"0.65\" stop-color=\"#bfe6ff\"/><stop offset=\"1\" stop-color=\"#eaf7ff\"/></linearGradient>").S("<linearGradient id=\"ygGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5fb04a\"/></linearGradient>").S("<linearGradient id=\"ygSkyS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"ygSunS\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ygGrassS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").S("<linearGradient id=\"ygPaneS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>").S("<linearGradient id=\"ygWalkS\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>").S("<linearGradient id=\"ygWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#c98d54\"/><stop offset=\"0.5\" stop-color=\"#e2ad74\"/><stop offset=\"1\" stop-color=\"#b47740\"/></linearGradient>").S("<filter id=\"ygFuzz\" x=\"-10%\" y=\"-10%\" width=\"120%\" height=\"120%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"1.6\" numOctaves=\"2\" seed=\"4\"/><feColorMatrix values=\"0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 0.16 0\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"screen\"/></filter>").S("<filter id=\"ygSoft\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"2.2\"/></filter>").End())), ref _ic98[19]);
return default;
}, 1, "defs", false);
run_37 = Fn((V _self99, int _argc100, V app_106, V G_107, V _a104, V _a105, V[] _rest101) => {
MC[] _mc321 = _mc;
IC[] _ic320 = _ic;
V R_108 = default;
V pl_109 = default;
V stageWrap_110 = default;
V now0_111 = default;
V bg_112 = default;
V crL_113 = default;
V fg_114 = default;
V hud_115 = default;
V inp_116 = default;
V ov_117 = default;
V top_118 = default;
V back_119 = default;
V ttl_120 = default;
V pills_121 = default;
V scP_122 = default;
V tmP_123 = default;
V hint_124 = default;
V toastL_125 = default;
V alive_126 = default;
V playing_127 = default;
V score_128 = default;
V left_129 = default;
V raf_130 = default;
V last_131 = default;
V inst_132 = default;
V parts_133 = default;
V creatures_134 = default;
V ended_135 = default;
V ctx_136 = default;
V results_137 = default;
V opts_138 = default;
V intro_139 = default;
V start_140 = default;
V loop_141 = default;
V pt_142 = default;
V up_143 = default;
V key_144 = default;
if (_self99.IsNullish) _self99 = GlobalV;
results_137 = Fn((V _self145, int _argc146, V extra_152, V _a149, V _a150, V _a151, V[] _rest147) => {
MC[] _mc169 = _mc;
IC[] _ic158 = _ic;
V best_153 = default;
V nb_154 = default;
V st_155 = default;
V card_156 = default;
V row_157 = default;
if (_self145.IsNullish) _self145 = GlobalV;
if (!(Truthy(alive_126))) {
return default;
}
best_153 = (GetK(GetC(SAVE_23, "best", ref _ic158[20]), GetC(G_107, "id", ref _ic158[21])) is var _t159 && Truthy(_t159) ? _t159 : ((V)(0D)));
nb_154 = (Gt(score_128, best_153) ? V.True : V.False);
if (Truthy(nb_154)) {
SetK(GetC(SAVE_23, "best", ref _ic158[22]), GetC(G_107, "id", ref _ic158[23]), score_128);
}
SetK(GetC(SAVE_23, "plays", ref _ic158[26]), GetC(G_107, "id", ref _ic158[27]), Add((GetK(GetC(SAVE_23, "plays", ref _ic158[24]), GetC(G_107, "id", ref _ic158[25])) is var _t160 && Truthy(_t160) ? _t160 : ((V)(0D))), ((V)(1D))));
Call(save_24, V.Undef);
st_155 = (Truthy(GetC(G_107, "stars", ref _ic158[29])) ? GetLen(InvokeC(GetC(G_107, "stars", ref _ic158[28]), "filter", ref _mc169[21], Fn((V _arrowThis168, int _argc161, V v_167, V _a164, V _a165, V _a166, V[] _rest162) => {
return (Ge(score_128, v_167) ? V.True : V.False);
}, 1, "", true))) : ((V)(0D)));
if (Truthy((nb_154 is var _t170 && Truthy(_t170) ? _t170 : (GeN(st_155, 2D) ? V.True : V.False)))) {
InvokeC(SFX_30, "win", ref _mc169[22]);
}
SetC(ov_117, "innerHTML", ((V)("")), ref _ic158[30]);
SetC(ov_117, "className", ((V)("yg-ov yg-show")), ref _ic158[31]);
card_156 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[0], _ln[0], ((V)("yg-card yg-res"))), ov_117);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[1], _ln[1], ((V)("yg-res-t"))), card_156, (GetC(extra_152, "title", ref _ic158[32]) is var _t171 && Truthy(_t171) ? _t171 : ((V)((GeN(st_155, 3D) ? "Amazing!" : (SEqN(st_155, 2D) ? "Great job!" : (SEqN(st_155, 1D) ? "Nice!" : "Good try!")))))));
if (Truthy(GetC(G_107, "stars", ref _ic158[33]))) {
V sr_172 = default;
sr_172 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[2], _ln[2], ((V)("yg-stars"))), card_156);
{
double i_173 = 0;
i_173 = 0D;
while (true) {
if (!((i_173 < 3D))) break;
Call(D_14, V.Undef, ((V)("span")), Lit(ref _sh[3], _ln[3], ((V)(string.Concat("yg-star", (Lt(((V)(i_173)), st_155) ? " on" : "")))), ((V)(JsStrBuf.Begin().S("animation-delay:").N(((i_173 * 0.15) + 0.1)).S("s").End()))), sr_172, ((V)("\u2605")));
i_173++;
}
}
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[4], _ln[4], ((V)("yg-res-score"))), card_156, ((V)(ToStrS(score_128))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[5], _ln[5], ((V)("yg-res-sub"))), card_156, ((V)(string.Concat((Truthy(GetC(extra_152, "sub", ref _ic158[35])) ? JsStrBuf.Begin().V(GetC(extra_152, "sub", ref _ic158[34])).S(" \u00b7 ").End() : ""), (Truthy(nb_154) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_153).End())))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[6], _ln[6], ((V)("yg-res-coins"))), card_156, ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((ToNum(score_128) * ToNum((GetC(G_107, "coinK", ref _ic158[36]) is var _t175 && Truthy(_t175) ? _t175 : ((V)(1D)))))))).S(" coins (preview)").End())));
row_157 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[7], _ln[7], ((V)("yg-row"))), card_156);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[8], _ln[8], ((V)("yg-btn yg-ghost")), Fn((V _arrowThis182, int _argc176, V _a178, V _a179, V _a180, V _a181, V[] _rest177) => {
MC[] _mc183 = _mc;
return InvokeC(app_106, "hub", ref _mc183[23]);
}, 0, "onclick", true)), row_157, ((V)((Truthy(GetC(GV("window", ref _ic158[37]), "SquishApp", ref _ic158[38])) ? "Yard games" : "Yard"))));
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[9], _ln[9], ((V)("yg-btn")), Fn((V _arrowThis190, int _argc184, V _a186, V _a187, V _a188, V _a189, V[] _rest185) => {
MC[] _mc191 = _mc;
return InvokeC(app_106, "play", ref _mc191[24], G_107);
}, 0, "onclick", true)), row_157, ((V)("Play again")));
if (Truthy((GetC(GV("window", ref _ic158[39]), "SquishApp", ref _ic158[40]) is var _t192 && !Truthy(_t192) ? _t192 : GetC(GetC(GV("window", ref _ic158[41]), "SquishApp", ref _ic158[42]), "yardPopup", ref _ic158[43])))) {
try {
InvokeC(GetC(GV("window", ref _ic158[44]), "SquishApp", ref _ic158[45]), "yardPopup", ref _mc169[25], card_156, ((V)("result")), st_155);
} catch (System.Exception _ex193) {
V e_194 = default;
e_194 = Caught(_ex193);
InvokeC(GV("console", ref _ic158[46]), "warn", ref _mc169[26], ((V)("[yard popup]")), e_194);
}
}
if (Truthy((inst_132 is var _t195 && !Truthy(_t195) ? _t195 : GetC(inst_132, "celebrate", ref _ic158[47])))) {
try {
InvokeC(inst_132, "celebrate", ref _mc169[27], st_155);
} catch (System.Exception _ex196) {
V e_197 = default;
e_197 = Caught(_ex196);

}
}
return default;
}, 1, "results", false);
opts_138 = Fn((V _self198, int _argc199, V card_205, V _a202, V _a203, V _a204, V[] _rest200) => {
MC[] _mc238 = _mc;
IC[] _ic207 = _ic;
V op_206 = default;
if (_self198.IsNullish) _self198 = GlobalV;
if (!(Truthy(GetC(G_107, "options", ref _ic207[48])))) {
return default;
}
op_206 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[10], _ln[10], ((V)("yg-opts"))), card_205);
InvokeC(GetC(G_107, "options", ref _ic207[61]), "forEach", ref _mc238[32], Fn((V _arrowThis215, int _argc208, V o2_214, V _a211, V _a212, V _a213, V[] _rest209) => {
IC[] _ic217 = _ic;
V b_216 = default;
b_216 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[11], _ln[11], ((V)(string.Concat("yg-opt", ((SEq(GetC(G_107, "_opt", ref _ic217[49]), GetC(o2_214, "id", ref _ic217[50])) || (!(Truthy(GetC(G_107, "_opt", ref _ic217[51]))) && SEq(o2_214, GetI(GetC(G_107, "options", ref _ic217[52]), 0)))) ? " on" : "")))), Fn((V _arrowThis224, int _argc218, V _a220, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc236 = _mc;
IC[] _ic225 = _ic;
SetC(G_107, "_opt", GetC(o2_214, "id", ref _ic225[53]), ref _ic225[54]);
InvokeC(new ArrBuilder().Spread(GetC(op_206, "children", ref _ic225[56])).V, "forEach", ref _mc236[29], Fn((V _arrowThis233, int _argc226, V x_232, V _a229, V _a230, V _a231, V[] _rest227) => {
MC[] _mc235 = _mc;
IC[] _ic234 = _ic;
return InvokeC(GetC(x_232, "classList", ref _ic234[55]), "remove", ref _mc235[28], ((V)("on")));
}, 1, "", true));
InvokeC(GetC(b_216, "classList", ref _ic225[57]), "add", ref _mc236[30], ((V)("on")));
if (Truthy((inst_132 is var _t237 && !Truthy(_t237) ? _t237 : GetC(inst_132, "option", ref _ic225[58])))) {
InvokeC(inst_132, "option", ref _mc236[31], GetC(o2_214, "id", ref _ic225[59]));
}
return default;
}, 0, "onclick", true)), op_206, GetC(o2_214, "label", ref _ic217[60]));
return default;
}, 1, "", true));
return default;
}, 1, "opts", false);
intro_139 = Fn((V _self239, int _argc240, V _a242, V _a243, V _a244, V _a245, V[] _rest241) => {
MC[] _mc255 = _mc;
IC[] _ic251 = _ic;
V PO_246 = default;
V art_247 = default;
V card_248 = default;
V ic_249 = default;
V ul_250 = default;
if (_self239.IsNullish) _self239 = GlobalV;
SetC(ov_117, "innerHTML", ((V)("")), ref _ic251[62]);
PO_246 = (GetC(YG_12, "POSTER", ref _ic251[63]) is var _t252 && !Truthy(_t252) ? _t252 : GetK(GetC(YG_12, "POSTER", ref _ic251[64]), GetC(G_107, "id", ref _ic251[65])));
art_247 = ((V)(""));
if (Truthy(PO_246)) {
try {
art_247 = Call(PO_246, V.Undef, ((V)(JsStrBuf.Begin().S("ygp").N(++pid_36).S("_").End())), Lit(ref _sh[12], _ln[12], Call(thumb_40, V.Undef, pl_109), GetC(pl_109, "name", ref _ic251[66])));
} catch (System.Exception _ex253) {
V e_254 = default;
e_254 = Caught(_ex253);
InvokeC(GV("console", ref _ic251[68]), "warn", ref _mc255[33], ((V)("YardGames poster")), GetC(G_107, "id", ref _ic251[67]), e_254);
}
}
if (Truthy(art_247)) {
V artEl_256 = default;
V sh_257 = default;
V ul_258 = default;
SetC(ov_117, "className", ((V)("yg-ov yg-show yg-intro")), ref _ic251[69]);
InvokeC(GetC(ov_117, "style", ref _ic251[71]), "setProperty", ref _mc255[34], ((V)("--gc")), (GetC(G_107, "color", ref _ic251[70]) is var _t259 && Truthy(_t259) ? _t259 : ((V)("#ff8a3d"))));
InvokeC(GetC(GetC(app_106, "root", ref _ic251[72]), "classList", ref _ic251[73]), "add", ref _mc255[35], ((V)("yg-introing")));
artEl_256 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[13], _ln[13], ((V)("yg-iart"))), ov_117);
SetC(artEl_256, "innerHTML", art_247, ref _ic251[74]);
if (Truthy(GetC(YG_12, "posterRig", ref _ic251[75]))) {
try {
InvokeC(YG_12, "posterRig", ref _mc255[36], artEl_256, GetC(pl_109, "key", ref _ic251[76]), Lit(ref _sh[14], _ln[14], (inst_132 is var _t260 && !Truthy(_t260) ? _t260 : GetC(inst_132, "oppKey", ref _ic251[77]))));
} catch (System.Exception _ex261) {
V e_262 = default;
e_262 = Caught(_ex261);
InvokeC(GV("console", ref _ic251[78]), "warn", ref _mc255[37], ((V)("YardGames poster rig")), e_262);
}
}
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[15], _ln[15], ((V)("yg-iback")), ((V)("Back to the yard")), Fn((V _arrowThis269, int _argc263, V _a265, V _a266, V _a267, V _a268, V[] _rest264) => {
MC[] _mc270 = _mc;
return InvokeC(app_106, "hub", ref _mc270[38]);
}, 0, "onclick", true)), ov_117, ((V)("\u2039")));
sh_257 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[16], _ln[16], ((V)("yg-isheet")), ((V)("dialog")), GetC(G_107, "name", ref _ic251[79])), ov_117);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[17], _ln[17], ((V)("yg-ihead"))), sh_257, ((V)("How to play")));
ul_258 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[18], _ln[18], ((V)("yg-how"))), sh_257);
InvokeC((GetC(G_107, "how", ref _ic251[80]) is var _t279 && Truthy(_t279) ? _t279 : Arr()), "forEach", ref _mc255[39], Fn((V _arrowThis278, int _argc271, V t_277, V _a274, V _a275, V _a276, V[] _rest272) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_258, t_277);
}, 1, "", true));
Call(opts_138, V.Undef, sh_257);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[19], _ln[19], ((V)("yg-btn yg-go")), Fn((V _arrowThis286, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc288 = _mc;
IC[] _ic287 = _ic;
Call(ac_27, V.Undef);
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic287[81]);
InvokeC(GetC(GetC(app_106, "root", ref _ic287[82]), "classList", ref _ic287[83]), "remove", ref _mc288[40], ((V)("yg-introing")));
Call(start_140, V.Undef);
return default;
}, 0, "onclick", true)), sh_257, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[20], _ln[20], ((V)("yg-best"))), sh_257, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic251[86]), GetC(G_107, "id", ref _ic251[87]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic251[84]), GetC(G_107, "id", ref _ic251[85]))).End() : "No best yet"))));
if (Truthy((GetC(GV("window", ref _ic251[88]), "SquishApp", ref _ic251[89]) is var _t289 && !Truthy(_t289) ? _t289 : GetC(GetC(GV("window", ref _ic251[90]), "SquishApp", ref _ic251[91]), "yardPopup", ref _ic251[92])))) {
try {
InvokeC(GetC(GV("window", ref _ic251[93]), "SquishApp", ref _ic251[94]), "yardPopup", ref _mc255[41], sh_257, ((V)("intro")));
} catch (System.Exception _ex290) {
V e_291 = default;
e_291 = Caught(_ex290);
InvokeC(GV("console", ref _ic251[95]), "warn", ref _mc255[42], ((V)("[yard popup]")), e_291);
}
}
return default;
}
SetC(ov_117, "className", ((V)("yg-ov yg-show")), ref _ic251[96]);
card_248 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[21], _ln[21], ((V)("yg-card"))), ov_117);
ic_249 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[22], _ln[22], ((V)("yg-ic"))), card_248);
SetC(ic_249, "innerHTML", (GetC(G_107, "icon", ref _ic251[97]) is var _t292 && Truthy(_t292) ? _t292 : ((V)(""))), ref _ic251[98]);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[23], _ln[23], ((V)("yg-card-t"))), card_248, GetC(G_107, "name", ref _ic251[99]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[24], _ln[24], ((V)("yg-card-s"))), card_248, ((V)(JsStrBuf.Begin().S("Yard: ").V(GetC(G_107, "item", ref _ic251[100])).End())));
ul_250 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[25], _ln[25], ((V)("yg-how"))), card_248);
InvokeC((GetC(G_107, "how", ref _ic251[101]) is var _t301 && Truthy(_t301) ? _t301 : Arr()), "forEach", ref _mc255[43], Fn((V _arrowThis300, int _argc293, V t_299, V _a296, V _a297, V _a298, V[] _rest294) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_250, t_299);
}, 1, "", true));
Call(opts_138, V.Undef, card_248);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[26], _ln[26], ((V)("yg-btn yg-go")), Fn((V _arrowThis308, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
IC[] _ic309 = _ic;
Call(ac_27, V.Undef);
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic309[102]);
Call(start_140, V.Undef);
return default;
}, 0, "onclick", true)), card_248, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("yg-best"))), card_248, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic251[105]), GetC(G_107, "id", ref _ic251[106]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic251[103]), GetC(G_107, "id", ref _ic251[104]))).End() : "No best yet"))));
return default;
}, 0, "intro", false);
start_140 = Fn((V _self310, int _argc311, V _a313, V _a314, V _a315, V _a316, V[] _rest312) => {
MC[] _mc319 = _mc;
IC[] _ic317 = _ic;
if (_self310.IsNullish) _self310 = GlobalV;
playing_127 = (true ? V.True : V.False);
ended_135 = (false ? V.True : V.False);
score_128 = ((V)(0D));
SetC(scP_122, "textContent", ((V)("0")), ref _ic317[107]);
left_129 = (GetC(G_107, "dur", ref _ic317[108]) is var _t318 && Truthy(_t318) ? _t318 : ((V)(0D)));
Invoke(ctx_136, "toast", ((V)("Go!")), ((V)((W_10 / 2D))), ((V)((H_11 * 0.42))), ((V)("#ffffff")), (true ? V.True : V.False));
InvokeC(SFX_30, "pop", ref _mc319[44]);
if (Truthy(GetC(inst_132, "start", ref _ic317[109]))) {
InvokeC(inst_132, "start", ref _mc319[45]);
}
return default;
}, 0, "start", false);
W_10 = (Truthy(GetC(G_107, "land", ref _ic320[110])) ? 780D : 360D);
H_11 = (Truthy(GetC(G_107, "land", ref _ic320[111])) ? 360D : 640D);
SetC(YG_12, "W", ((V)(W_10)), ref _ic320[112]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic320[113]);
R_108 = GetC(GV("window", ref _ic320[114]), "SquishSquad", ref _ic320[115]);
pl_109 = Call(playerC_39, V.Undef);
stageWrap_110 = GetC(app_106, "stage", ref _ic320[116]);
now0_111 = InvokeC(GV("performance", ref _ic320[117]), "now", ref _mc321[46]);
SetC(stageWrap_110, "innerHTML", ((V)("")), ref _ic320[118]);
InvokeC(GetC(GetC(app_106, "root", ref _ic320[119]), "classList", ref _ic320[120]), "add", ref _mc321[47], ((V)("yg-playing")));
bg_112 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_110);
Call(defs_31, V.Undef, bg_112);
crL_113 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("yg-layer yg-crl"))), stageWrap_110);
fg_114 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_110);
hud_115 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("yg-hud"))), stageWrap_110);
inp_116 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("yg-input"))), stageWrap_110);
ov_117 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("yg-ov"))), stageWrap_110);
top_118 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[34], _ln[34], ((V)("yg-top"))), hud_115);
back_119 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[35], _ln[35], ((V)("yg-back")), ((V)("Back to the yard"))), top_118, ((V)("\u2039")));
ttl_120 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[36], _ln[36], ((V)("yg-ttl"))), top_118, GetC(G_107, "name", ref _ic320[121]));
pills_121 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[37], _ln[37], ((V)("yg-pills"))), top_118);
scP_122 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[38], _ln[38], ((V)("yg-pill yg-score"))), pills_121, ((V)("0")));
tmP_123 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[39], _ln[39], ((V)("yg-pill yg-time"))), pills_121, ((V)("")));
hint_124 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("yg-hint"))), hud_115, (GetC(G_107, "hint", ref _ic320[122]) is var _t322 && Truthy(_t322) ? _t322 : ((V)(""))));
toastL_125 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("yg-toasts"))), stageWrap_110);
alive_126 = (true ? V.True : V.False);
playing_127 = (false ? V.True : V.False);
score_128 = ((V)(0D));
left_129 = (GetC(G_107, "dur", ref _ic320[123]) is var _t323 && Truthy(_t323) ? _t323 : ((V)(0D)));
raf_130 = ((V)(0D));
last_131 = ((V)(0D));
inst_132 = V.Null;
parts_133 = Arr();
creatures_134 = Arr();
ended_135 = (false ? V.True : V.False);
ctx_136 = NewObj(27).Put("W", ((V)(W_10))).Put("H", ((V)(H_11))).Put("bg", bg_112).Put("fg", fg_114).Put("crl", crL_113).Put("G", G_107).Put("S", S_13).Put("D", D_14).Put("YG", YG_12).Put("SFX", SFX_30).Put("playerKey", GetC(pl_109, "key", ref _ic320[124])).Put("playerName", GetC(pl_109, "name", ref _ic320[125])).Put("creature", Fn((V _self324, int _argc325, V key_331, V o_332, V _a329, V _a330, V[] _rest326) => {
MC[] _mc334 = _mc;
V c_333 = default;
if (_self324.IsNullish) _self324 = GlobalV;
c_333 = InvokeC(YG_12, "creature", ref _mc334[48], crL_113, key_331, o_332);
PushC(creatures_134, ref _mc334[49], c_333);
return c_333;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self335, int _argc336, V n_342, V _a339, V _a340, V _a341, V[] _rest337) => {
MC[] _mc364 = _mc;
IC[] _ic367 = _ic;
V pool_343 = default;
V @out_344 = default;
if (_self335.IsNullish) _self335 = GlobalV;
pool_343 = InvokeC(InvokeC(Call(roster_38, V.Undef), "map", ref _mc364[50], Fn((V _arrowThis362, int _argc355, V c_361, V _a358, V _a359, V _a360, V[] _rest356) => {
IC[] _ic363 = _ic;
return GetC(c_361, "key", ref _ic363[127]);
}, 1, "", true)), "filter", ref _mc364[51], Fn((V _arrowThis352, int _argc345, V k_351, V _a348, V _a349, V _a350, V[] _rest346) => {
IC[] _ic353 = _ic;
return (k_351 is var _t354 && !Truthy(_t354) ? _t354 : (!SEq(k_351, GetC(pl_109, "key", ref _ic353[126])) ? V.True : V.False));
}, 1, "", true));
@out_344 = Arr();
while (Truthy(((Lt(GetLen(@out_344), (n_342 is var _t365 && Truthy(_t365) ? _t365 : ((V)(1D)))) ? V.True : V.False) is var _t366 && !Truthy(_t366) ? _t366 : GetLen(pool_343)))) {
PushC(@out_344, ref _mc364[54], GetI(InvokeC(pool_343, "splice", ref _mc364[53], ((V)(System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic367[128]), "random", ref _mc364[52])) * ToNum(GetLen(pool_343)))))), ((V)(1D))), 0));
}
return (Truthy(n_342) ? @out_344 : GetI(@out_344, 0));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self368, int _argc369, V key_375, V _a372, V _a373, V _a374, V[] _rest370) => {
MC[] _mc388 = _mc;
IC[] _ic387 = _ic;
V c_376 = default;
if (_self368.IsNullish) _self368 = GlobalV;
c_376 = (R_108 is var _t389 && !Truthy(_t389) ? _t389 : InvokeC(GetC(R_108, "ROSTER", ref _ic387[130]), "find", ref _mc388[55], Fn((V _arrowThis384, int _argc377, V x_383, V _a380, V _a381, V _a382, V[] _rest378) => {
IC[] _ic385 = _ic;
return (x_383 is var _t386 && !Truthy(_t386) ? _t386 : (SEq(GetC(x_383, "key", ref _ic385[129]), key_375) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_376) ? GetC(c_376, "name", ref _ic387[131]) : key_375);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self390, int _argc391, V _a393, V _a394, V _a395, V _a396, V[] _rest392) => {
if (_self390.IsNullish) _self390 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("add", Fn((V _self397, int _argc398, V n_404, V x_405, V y_406, V txt_407, V[] _rest399) => {
MC[] _mc410 = _mc;
IC[] _ic409 = _ic;
V col_408 = default;
if (_self397.IsNullish) _self397 = GlobalV;
col_408 = (_argc398 > 4 ? _rest399[0] : V.Undef);
score_128 = ((V)(Max(0D, ToNum(Add(score_128, n_404)))));
SetC(scP_122, "textContent", score_128, ref _ic409[132]);
InvokeC(GetC(scP_122, "classList", ref _ic409[133]), "remove", ref _mc410[56], ((V)("yg-bump")));
_ = GetC(scP_122, "offsetWidth", ref _ic409[134]);
InvokeC(GetC(scP_122, "classList", ref _ic409[135]), "add", ref _mc410[57], ((V)("yg-bump")));
if (Truthy(txt_407)) {
InvokeC(ctx_136, "toast", ref _mc410[58], txt_407, x_405, y_406, col_408);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self411, int _argc412, V n_418, V _a415, V _a416, V _a417, V[] _rest413) => {
IC[] _ic419 = _ic;
if (_self411.IsNullish) _self411 = GlobalV;
score_128 = n_418;
SetC(scP_122, "textContent", score_128, ref _ic419[136]);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self420, int _argc421, V s_427, V _a424, V _a425, V _a426, V[] _rest422) => {
MC[] _mc430 = _mc;
IC[] _ic428 = _ic;
if (_self420.IsNullish) _self420 = GlobalV;
if (Truthy((GetC(G_107, "dur", ref _ic428[137]) is var _t429 && !Truthy(_t429) ? _t429 : playing_127))) {
left_129 = Add(left_129, s_427);
InvokeC(GetC(tmP_123, "classList", ref _ic428[138]), "remove", ref _mc430[59], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self431, int _argc432, V txt_438, V _a435, V _a436, V _a437, V[] _rest433) => {
IC[] _ic439 = _ic;
if (_self431.IsNullish) _self431 = GlobalV;
SetC(tmP_123, "textContent", txt_438, ref _ic439[139]);
SetC(GetC(tmP_123, "style", ref _ic439[140]), "display", ((V)((Truthy(txt_438) ? "" : "none"))), ref _ic439[141]);
return default;
}, 1, "timer", false)).Put("hint", Fn((V _self440, int _argc441, V t_447, V _a444, V _a445, V _a446, V[] _rest442) => {
IC[] _ic449 = _ic;
if (_self440.IsNullish) _self440 = GlobalV;
SetC(hint_124, "textContent", (t_447 is var _t448 && Truthy(_t448) ? _t448 : ((V)(""))), ref _ic449[142]);
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self450, int _argc451, V _a453, V _a454, V _a455, V _a456, V[] _rest452) => {
if (_self450.IsNullish) _self450 = GlobalV;
return left_129;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self457, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
if (_self457.IsNullish) _self457 = GlobalV;
return playing_127;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self464, int _argc465, V txt_471, V x_472, V y_473, V col_474, V[] _rest466) => {
IC[] _ic496 = _ic;
V e_476 = default;
V big_475 = default;
if (_self464.IsNullish) _self464 = GlobalV;
big_475 = (_argc465 > 4 ? _rest466[0] : V.Undef);
e_476 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)(string.Concat("yg-toast", (Truthy(big_475) ? " yg-big" : "")))), ((V)(JsStrBuf.Begin().S("left:").N(H477(((ToNum((x_472.IsNullish ? ((V)((W_10 / 2D))) : x_472)) / W_10) * 100D))).S("%;top:").N(H477(((ToNum((y_473.IsNullish ? ((V)((H_11 * 0.4))) : y_473)) / H_11) * 100D))).S("%;color:").V((col_474 is var _t479 && Truthy(_t479) ? _t479 : ((V)("#ffffff")))).End()))), toastL_125, txt_471);
Call(GV("setTimeout", ref _ic496[143]), V.Undef, Fn((V _arrowThis494, int _argc488, V _a490, V _a491, V _a492, V _a493, V[] _rest489) => {
MC[] _mc495 = _mc;
return InvokeC(e_476, "remove", ref _mc495[61]);
}, 0, "", true), ((V)((Truthy(big_475) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self497, int _argc498, V x_504, V y_505, V kind_506, V n_507, V[] _rest499) => {
MC[] _mc518 = _mc;
IC[] _ic517 = _ic;
V o_508 = default;
if (_self497.IsNullish) _self497 = GlobalV;
o_508 = (_argc498 > 4 ? _rest499[0] : V.Undef);
o_508 = (o_508 is var _t509 && Truthy(_t509) ? _t509 : NewObj(0).V);
{
double i_510 = 0;
i_510 = 0D;
while (true) {
if (!(Lt(((V)(i_510)), (n_507 is var _t512 && Truthy(_t512) ? _t512 : ((V)(10D)))))) break;
V a_513 = default;
double v_514 = 0;
V col_515 = default;
V e_516 = default;
a_513 = Add((!GetC(o_508, "dir", ref _ic517[145]).IsNullish ? GetC(o_508, "dir", ref _ic517[144]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic517[146]), "random", ref _mc518[62])) - 0.5) * ToNum((GetC(o_508, "spread", ref _ic517[147]) is var _t519 && Truthy(_t519) ? _t519 : ((V)(TAU_9))))))));
v_514 = (ToNum((GetC(o_508, "v", ref _ic517[148]) is var _t520 && Truthy(_t520) ? _t520 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(GV("Math", ref _ic517[149]), "random", ref _mc518[63])) * 0.7)));
col_515 = (GetC(o_508, "col", ref _ic517[150]) is var _t521 && Truthy(_t521) ? _t521 : (SEqS(kind_506, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_506, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_510 % 5D)))));
e_516 = ((SEqS(kind_506, "star") || SEqS(kind_506, "spark")) ? Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z")), col_515), (GetC(o_508, "layer", ref _ic517[151]) is var _t522 && Truthy(_t522) ? _t522 : fg_114)) : (SEqS(kind_506, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[44], _ln[44], ((V)((-2.5))), ((V)((-1.5))), ((V)(5D)), ((V)(3D)), col_515), (GetC(o_508, "layer", ref _ic517[152]) is var _t523 && Truthy(_t523) ? _t523 : fg_114)) : Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)((SEqS(kind_506, "dust") ? 4D : 2.6))), col_515, ((V)(0.9))), (GetC(o_508, "layer", ref _ic517[153]) is var _t524 && Truthy(_t524) ? _t524 : fg_114))));
PushC(parts_133, ref _mc518[67], Lit(ref _sh[46], _ln[46], e_516, x_504, y_505, ((V)((FdLibm.Cos(ToNum(a_513)) * v_514))), ((V)((FdLibm.Sin(ToNum(a_513)) * v_514))), (!GetC(o_508, "g", ref _ic517[155]).IsNullish ? GetC(o_508, "g", ref _ic517[154]) : ((V)((SEqS(kind_506, "dust") ? (-20D) : 260D)))), ((V)((ToNum((GetC(o_508, "life", ref _ic517[156]) is var _t525 && Truthy(_t525) ? _t525 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(GV("Math", ref _ic517[157]), "random", ref _mc518[64])) * 0.5))))), ((V)(0D)), ((V)((ToNum(InvokeC(GV("Math", ref _ic517[158]), "random", ref _mc518[65])) * 360D))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic517[159]), "random", ref _mc518[66])) - 0.5) * 600D))), (GetC(o_508, "k", ref _ic517[160]) is var _t526 && Truthy(_t526) ? _t526 : ((V)((SEqS(kind_506, "dust") ? 1.8 : 1D))))));
i_510++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self527, int _argc528, V extra_534, V _a531, V _a532, V _a533, V[] _rest529) => {
IC[] _ic543 = _ic;
if (_self527.IsNullish) _self527 = GlobalV;
if (Truthy(ended_135)) {
return default;
}
ended_135 = (true ? V.True : V.False);
playing_127 = (false ? V.True : V.False);
Call(GV("setTimeout", ref _ic543[165]), V.Undef, Fn((V _arrowThis551, int _argc545, V _a547, V _a548, V _a549, V _a550, V[] _rest546) => {
return Call(results_137, V.Undef, (extra_534 is var _t552 && Truthy(_t552) ? _t552 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_534 is var _t553 && !Truthy(_t553) ? _t553 : (!GetC(extra_534, "delay", ref _ic543[164]).IsNullish ? V.True : V.False))) ? GetC(extra_534, "delay", ref _ic543[163]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis562, int _argc554, V ev_560, V fn_561, V _a558, V _a559, V[] _rest555) => {
return SetK(ctx_136, ((V)(JsStrBuf.Begin().S("_").V(ev_560).End())), fn_561);
}, 2, "on", true)).V;
loop_141 = Fn((V _arrowThis570, int _argc563, V t_569, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc575 = _mc;
IC[] _ic572 = _ic;
double dt_571 = 0;
if (!(Truthy(alive_126))) {
return default;
}
dt_571 = Min(0.05, (Truthy(last_131) ? ((ToNum(t_569) - ToNum(last_131)) / 1000D) : 0.016));
last_131 = t_569;
if (Truthy((playing_127 is var _t573 && !Truthy(_t573) ? _t573 : GetC(G_107, "dur", ref _ic572[166])))) {
double pl0_574 = 0;
pl0_574 = System.Math.Ceiling(ToNum(left_129));
left_129 = ((V)(Max(0D, (ToNum(left_129) - dt_571))));
if ((((System.Math.Ceiling(ToNum(left_129)) != pl0_574) && LeN(left_129, 5D)) && GtN(left_129, 0D))) {
InvokeC(SFX_30, "tick", ref _mc575[68]);
}
InvokeC(ctx_136, "timer", ref _mc575[69], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_129))).S("s").End())));
InvokeC(GetC(tmP_123, "classList", ref _ic572[167]), "toggle", ref _mc575[70], ((V)("yg-hurry")), (LeN(left_129, 5D) ? V.True : V.False));
if (LeN(left_129, 0D)) {
if (Truthy(GetC(inst_132, "timeUp", ref _ic572[168]))) {
InvokeC(inst_132, "timeUp", ref _mc575[71]);
} else {
InvokeC(ctx_136, "finish", ref _mc575[72]);
}
}
}
try {
InvokeC(inst_132, "update", ref _mc575[73], ((V)(dt_571)), t_569);
} catch (System.Exception _ex576) {
V e_577 = default;
e_577 = Caught(_ex576);
if (!(Truthy(GetC(loop_141, "err", ref _ic572[169])))) {
SetC(loop_141, "err", ((V)(1D)), ref _ic572[170]);
InvokeC(GV("console", ref _ic572[172]), "error", ref _mc575[74], ((V)("YardGames")), GetC(G_107, "id", ref _ic572[171]), e_577);
}
}
{
double i_578 = 0;
i_578 = (ToNum(GetLen(parts_133)) - 1D);
while (true) {
if (!((i_578 >= 0D))) break;
V q_580 = default;
double u_581 = 0;
q_580 = GetIdx(parts_133, i_578);
OpSetC(q_580, "t", 0, ((V)(dt_571)), ref _ic572[173]);
if (Ge(GetC(q_580, "t", ref _ic572[174]), GetC(q_580, "life", ref _ic572[175]))) {
InvokeC(GetC(q_580, "e", ref _ic572[176]), "remove", ref _mc575[75]);
InvokeC(parts_133, "splice", ref _mc575[76], ((V)(i_578)), ((V)(1D)));
goto _cont579;
}
OpSetC(q_580, "vy", 0, ((V)((ToNum(GetC(q_580, "g", ref _ic572[177])) * dt_571))), ref _ic572[178]);
OpSetC(q_580, "x", 0, ((V)((ToNum(GetC(q_580, "vx", ref _ic572[179])) * dt_571))), ref _ic572[180]);
OpSetC(q_580, "y", 0, ((V)((ToNum(GetC(q_580, "vy", ref _ic572[181])) * dt_571))), ref _ic572[182]);
OpSetC(q_580, "rot", 0, ((V)((ToNum(GetC(q_580, "vr", ref _ic572[183])) * dt_571))), ref _ic572[184]);
u_581 = (ToNum(GetC(q_580, "t", ref _ic572[185])) / ToNum(GetC(q_580, "life", ref _ic572[186])));
InvokeC(GetC(q_580, "e", ref _ic572[191]), "setAttribute", ref _mc575[77], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H477(ToNum(GetC(q_580, "x", ref _ic572[187])))).S(" ").N(H477(ToNum(GetC(q_580, "y", ref _ic572[188])))).S(") rotate(").N(Round(ToNum(GetC(q_580, "rot", ref _ic572[189])))).S(") scale(").N(H477(((1D - (u_581 * 0.5)) * ToNum(GetC(q_580, "k", ref _ic572[190]))))).S(")").End())));
InvokeC(GetC(q_580, "e", ref _ic572[192]), "setAttribute", ref _mc575[78], ((V)("opacity")), ((V)(H477((1D - (u_581 * u_581))))));
_cont579: ;
i_578--;
}
}
raf_130 = Call(GV("requestAnimationFrame", ref _ic572[193]), V.Undef, loop_141);
return default;
}, 1, "", true);
pt_142 = Fn((V _arrowThis589, int _argc582, V e_588, V _a585, V _a586, V _a587, V[] _rest583) => {
MC[] _mc591 = _mc;
IC[] _ic592 = _ic;
V r_590 = default;
r_590 = InvokeC(inp_116, "getBoundingClientRect", ref _mc591[79]);
return Lit(ref _sh[47], _ln[47], ((V)((((ToNum(GetC(e_588, "clientX", ref _ic592[194])) - ToNum(GetC(r_590, "left", ref _ic592[195]))) / ToNum(GetC(r_590, "width", ref _ic592[196]))) * W_10))), ((V)((((ToNum(GetC(e_588, "clientY", ref _ic592[197])) - ToNum(GetC(r_590, "top", ref _ic592[198]))) / ToNum(GetC(r_590, "height", ref _ic592[199]))) * H_11))), InvokeC(GV("performance", ref _ic592[200]), "now", ref _mc591[80]), GetC(e_588, "pointerId", ref _ic592[201]));
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc321[84], ((V)("pointerdown")), Fn((V _arrowThis600, int _argc593, V e_599, V _a596, V _a597, V _a598, V[] _rest594) => {
MC[] _mc601 = _mc;
IC[] _ic602 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
InvokeC(e_599, "preventDefault", ref _mc601[81]);
try {
InvokeC(inp_116, "setPointerCapture", ref _mc601[82], GetC(e_599, "pointerId", ref _ic602[202]));
} catch (System.Exception _ex603) {
V x_604 = default;
x_604 = Caught(_ex603);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_132, "down", ref _ic602[203]))) {
InvokeC(inst_132, "down", ref _mc601[83], Call(pt_142, V.Undef, e_599));
}
return default;
}, 1, "", true));
InvokeC(inp_116, "addEventListener", ref _mc321[86], ((V)("pointermove")), Fn((V _arrowThis612, int _argc605, V e_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc614 = _mc;
IC[] _ic613 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "move", ref _ic613[204]))) {
InvokeC(inst_132, "move", ref _mc614[85], Call(pt_142, V.Undef, e_611));
}
return default;
}, 1, "", true));
up_143 = Fn((V _arrowThis622, int _argc615, V e_621, V _a618, V _a619, V _a620, V[] _rest616) => {
MC[] _mc624 = _mc;
IC[] _ic623 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "up", ref _ic623[205]))) {
InvokeC(inst_132, "up", ref _mc624[87], Call(pt_142, V.Undef, e_621));
}
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc321[88], ((V)("pointerup")), up_143);
InvokeC(inp_116, "addEventListener", ref _mc321[89], ((V)("pointercancel")), up_143);
key_144 = Fn((V _arrowThis632, int _argc625, V e_631, V _a628, V _a629, V _a630, V[] _rest626) => {
MC[] _mc634 = _mc;
IC[] _ic633 = _ic;
if ((!(Truthy(playing_127)) || !(Truthy(GetC(inst_132, "key", ref _ic633[206]))))) {
return default;
}
if (Truthy(InvokeC(inst_132, "key", ref _mc634[90], GetC(e_631, "key", ref _ic633[207]), (SEqS(GetC(e_631, "type", ref _ic633[208]), "keydown") ? V.True : V.False)))) {
InvokeC(e_631, "preventDefault", ref _mc634[91]);
}
return default;
}, 1, "", true);
InvokeC(GV("window", ref _ic320[209]), "addEventListener", ref _mc321[92], ((V)("keydown")), key_144);
InvokeC(GV("window", ref _ic320[210]), "addEventListener", ref _mc321[93], ((V)("keyup")), key_144);
InvokeC(back_119, "addEventListener", ref _mc321[95], ((V)("click")), Fn((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
MC[] _mc642 = _mc;
return InvokeC(app_106, "hub", ref _mc642[94]);
}, 0, "", true));
InvokeC(ctx_136, "timer", ref _mc321[96], ((V)((Truthy(GetC(G_107, "dur", ref _ic320[212])) ? JsStrBuf.Begin().V(GetC(G_107, "dur", ref _ic320[211])).S("s").End() : ""))));
inst_132 = (InvokeC(G_107, "make", ref _mc321[97], ctx_136) is var _t643 && Truthy(_t643) ? _t643 : NewObj(0).V);
if (!(Truthy(GetC(inst_132, "update", ref _ic320[213])))) {
SetC(inst_132, "update", Fn((V _arrowThis650, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {

return default;
}, 0, "", true), ref _ic320[214]);
}
Call(intro_139, V.Undef);
raf_130 = Call(GV("requestAnimationFrame", ref _ic320[215]), V.Undef, loop_141);
SetC(YG_12, "_cur", NewObj(6).Put("G", G_107).Put("ctx", ctx_136).Put("inst", inst_132).Getter("score", Fn((V _self651, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
if (_self651.IsNullish) _self651 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis664, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
MC[] _mc666 = _mc;
IC[] _ic665 = _ic;
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic665[216]);
InvokeC(GetC(GetC(app_106, "root", ref _ic665[217]), "classList", ref _ic665[218]), "remove", ref _mc666[98], ((V)("yg-introing")));
Call(start_140, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V, ref _ic320[219]);
return Fn((V _arrowThis673, int _argc667, V _a669, V _a670, V _a671, V _a672, V[] _rest668) => {
MC[] _mc675 = _mc;
IC[] _ic674 = _ic;
alive_126 = (false ? V.True : V.False);
Call(GV("cancelAnimationFrame", ref _ic674[220]), V.Undef, raf_130);
InvokeC(GetC(GetC(app_106, "root", ref _ic674[221]), "classList", ref _ic674[222]), "remove", ref _mc675[99], ((V)("yg-introing")));
InvokeC(GV("window", ref _ic674[223]), "removeEventListener", ref _mc675[100], ((V)("keydown")), key_144);
InvokeC(GV("window", ref _ic674[224]), "removeEventListener", ref _mc675[101], ((V)("keyup")), key_144);
try {
if (Truthy(GetC(inst_132, "destroy", ref _ic674[225]))) {
InvokeC(inst_132, "destroy", ref _mc675[102]);
}
} catch (System.Exception _ex676) {
V e_677 = default;
e_677 = Caught(_ex676);

}
InvokeC(creatures_134, "forEach", ref _mc675[104], Fn((V _arrowThis685, int _argc678, V c_684, V _a681, V _a682, V _a683, V[] _rest679) => {
MC[] _mc686 = _mc;
return InvokeC(c_684, "destroy", ref _mc686[103]);
}, 1, "", true));
InvokeC(GetC(GetC(app_106, "root", ref _ic674[226]), "classList", ref _ic674[227]), "remove", ref _mc675[105], ((V)("yg-playing")));
SetC(YG_12, "_cur", V.Null, ref _ic674[228]);
return default;
}, 0, "", true);
return default;
}, 2, "run", false);
roster_38 = Fn((V _self687, int _argc688, V _a690, V _a691, V _a692, V _a693, V[] _rest689) => {
MC[] _mc708 = _mc;
IC[] _ic695 = _ic;
V R_694 = default;
if (_self687.IsNullish) _self687 = GlobalV;
R_694 = GetC(GV("window", ref _ic695[229]), "SquishSquad", ref _ic695[230]);
if (!(Truthy(R_694))) {
return Arr();
}
return InvokeC(GetC(R_694, "ROSTER", ref _ic695[234]), "filter", ref _mc708[108], Fn((V _arrowThis703, int _argc696, V c_702, V _a699, V _a700, V _a701, V[] _rest697) => {
MC[] _mc705 = _mc;
IC[] _ic704 = _ic;
return ((c_702 is var _t706 && !Truthy(_t706) ? _t706 : InvokeC(R_694, "src", ref _mc705[106], GetC(c_702, "id", ref _ic704[231]))) is var _t707 && !Truthy(_t707) ? _t707 : InvokeC(GetC(YG_12, "SETS", ref _ic704[233]), "includes", ref _mc705[107], GetC(c_702, "set", ref _ic704[232])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_39 = Fn((V _self709, int _argc710, V _a712, V _a713, V _a714, V _a715, V[] _rest711) => {
MC[] _mc726 = _mc;
V L_716 = default;
if (_self709.IsNullish) _self709 = GlobalV;
L_716 = Call(roster_38, V.Undef);
return ((InvokeC(L_716, "find", ref _mc726[109], Fn((V _arrowThis724, int _argc717, V c_723, V _a720, V _a721, V _a722, V[] _rest718) => {
IC[] _ic725 = _ic;
return (SEq(GetC(c_723, "id", ref _ic725[235]), GetC(SAVE_23, "player", ref _ic725[236])) ? V.True : V.False);
}, 1, "", true)) is var _t736 && Truthy(_t736) ? _t736 : InvokeC(L_716, "find", ref _mc726[110], Fn((V _arrowThis734, int _argc727, V c_733, V _a730, V _a731, V _a732, V[] _rest728) => {
IC[] _ic735 = _ic;
return (SEqS(GetC(c_733, "key", ref _ic735[237]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t737 && Truthy(_t737) ? _t737 : GetI(L_716, 0));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = SetC(GV("window", ref _ic738[240]), "YardGames", (GetC(GV("window", ref _ic738[238]), "YardGames", ref _ic738[239]) is var _t739 && Truthy(_t739) ? _t739 : Lit(ref _sh[48], _ln[48], Arr())), ref _ic738[241]);
SetC(YG_12, "W", ((V)(W_10)), ref _ic738[242]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic738[243]);
SetC(YG_12, "add", Fn((V _arrowThis747, int _argc740, V g_746, V _a743, V _a744, V _a745, V[] _rest741) => {
MC[] _mc759 = _mc;
IC[] _ic758 = _ic;
V i_748 = default;
i_748 = InvokeC(GetC(YG_12, "GAMES", ref _ic758[246]), "findIndex", ref _mc759[111], Fn((V _arrowThis756, int _argc749, V x_755, V _a752, V _a753, V _a754, V[] _rest750) => {
IC[] _ic757 = _ic;
return (SEq(GetC(x_755, "id", ref _ic757[244]), GetC(g_746, "id", ref _ic757[245])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_748, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic758[247]), i_748, g_746);
} else {
PushC(GetC(YG_12, "GAMES", ref _ic758[248]), ref _mc759[112], g_746);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic758[249]))) {
InvokeC(YG_12, "_hub", ref _mc759[113]);
}
return default;
}, 1, "", true), ref _ic738[250]);
S_13 = Fn((V _arrowThis769, int _argc760, V tag_766, V a_767, V p_768, V _a765, V[] _rest761) => {
MC[] _mc772 = _mc;
IC[] _ic771 = _ic;
V e_770 = default;
e_770 = InvokeC(GV("document", ref _ic771[251]), "createElementNS", ref _mc772[114], NS_8, tag_766);
if (Truthy(a_767)) {
{
foreach (V _k773 in ForInKeys(a_767)) {
V k_774 = default;
k_774 = _k773;
if (!GetK(a_767, k_774).IsNullish) {
InvokeC(e_770, "setAttribute", ref _mc772[115], k_774, GetK(a_767, k_774));
}
}
}
}
if (Truthy(p_768)) {
InvokeC(p_768, "appendChild", ref _mc772[116], e_770);
}
return e_770;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis785, int _argc775, V tag_781, V a_782, V p_783, V txt_784, V[] _rest776) => {
MC[] _mc788 = _mc;
IC[] _ic787 = _ic;
V e_786 = default;
e_786 = InvokeC(GV("document", ref _ic787[252]), "createElement", ref _mc788[117], tag_781);
if (Truthy(a_782)) {
{
foreach (V _k789 in ForInKeys(a_782)) {
V k_790 = default;
k_790 = _k789;
if (SEqS(k_790, "style")) {
SetC(GetC(e_786, "style", ref _ic787[253]), "cssText", GetK(a_782, k_790), ref _ic787[254]);
} else {
if (SEqS(k_790, "cls")) {
SetC(e_786, "className", GetK(a_782, k_790), ref _ic787[255]);
} else {
if (Truthy(InvokeC(k_790, "startsWith", ref _mc788[118], ((V)("on"))))) {
InvokeC(e_786, "addEventListener", ref _mc788[120], InvokeC(k_790, "slice", ref _mc788[119], ((V)(2D))), GetK(a_782, k_790));
} else {
InvokeC(e_786, "setAttribute", ref _mc788[121], k_790, GetK(a_782, k_790));
}
}
}
}
}
}
if (!txt_784.IsNullish) {
SetC(e_786, "textContent", txt_784, ref _ic787[256]);
}
if (Truthy(p_783)) {
InvokeC(p_783, "appendChild", ref _mc788[122], e_786);
}
return e_786;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis800, int _argc791, V v_797, V a_798, V b_799, V _a796, V[] _rest792) => {
return (Lt(v_797, a_798) ? a_798 : (Gt(v_797, b_799) ? b_799 : v_797));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis810, int _argc801, V a_807, V b_808, V u_809, V _a806, V[] _rest802) => {
return Add(a_807, ((V)(((ToNum(b_808) - ToNum(a_807)) * ToNum(u_809)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis818, int _argc811, V u_817, V _a814, V _a815, V _a816, V[] _rest812) => {
u_817 = Call(cl_15, V.Undef, u_817, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_817) * ToNum(u_817)) * (3D - (2D * ToNum(u_817))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis825, int _argc819, V v_478, V _a822, V _a823, V _a824, V[] _rest820) => {
return ((V)((Round((ToNum(v_478) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis835, int _argc826, V e_832, V k_833, V v_834, V _a831, V[] _rest827) => {
MC[] _mc837 = _mc;
IC[] _ic836 = _ic;
if (SEq(GetC(e_832, "_c", ref _ic836[257]), V.Undef)) {
SetC(e_832, "_c", NewObj(0).V, ref _ic836[258]);
}
if (!SEq(GetK(GetC(e_832, "_c", ref _ic836[259]), k_833), v_834)) {
SetK(GetC(e_832, "_c", ref _ic836[260]), k_833, v_834);
InvokeC(e_832, "setAttribute", ref _mc837[123], k_833, v_834);
}
return default;
}, 3, "", true);
ease_20 = Lit(ref _sh[49], _ln[49], Fn((V _arrowThis845, int _argc838, V u_844, V _a841, V _a842, V _a843, V[] _rest839) => {
return ((V)((1D - ((1D - ToNum(u_844)) * (1D - ToNum(u_844))))));
}, 1, "o", true), Fn((V _arrowThis853, int _argc846, V u_852, V _a849, V _a850, V _a851, V[] _rest847) => {
return ((V)((ToNum(u_852) * ToNum(u_852))));
}, 1, "i", true), Fn((V _arrowThis861, int _argc854, V u_860, V _a857, V _a858, V _a859, V[] _rest855) => {
return ((V)((LtN(u_860, 0.5) ? ((2D * ToNum(u_860)) * ToNum(u_860)) : (1D - ((2D * (1D - ToNum(u_860))) * (1D - ToNum(u_860)))))));
}, 1, "io", true), Fn((V _arrowThis869, int _argc862, V u_868, V _a865, V _a866, V _a867, V[] _rest863) => {
double c_870 = 0;
c_870 = 1.7;
return ((V)(((1D + ((c_870 + 1D) * Pow((ToNum(u_868) - 1D), 3D))) + (c_870 * Pow((ToNum(u_868) - 1D), 2D)))));
return default;
}, 1, "back", true));
track_21 = Fn((V _arrowThis879, int _argc871, V keys_877, V t_878, V _a875, V _a876, V[] _rest872) => {
MC[] _mc901 = _mc;
IC[] _ic882 = _ic;
V o_880 = default;
V chs_881 = default;
o_880 = NewObj(0).V;
chs_881 = New(GV("Set", ref _ic882[261]));
InvokeC(keys_877, "forEach", ref _mc901[126], Fn((V _arrowThis890, int _argc883, V k_889, V _a886, V _a887, V _a888, V[] _rest884) => {
MC[] _mc900 = _mc;
return InvokeC(Object_keys(GetI(k_889, 1)), "forEach", ref _mc900[125], Fn((V _arrowThis898, int _argc891, V c_897, V _a894, V _a895, V _a896, V[] _rest892) => {
MC[] _mc899 = _mc;
return InvokeC(chs_881, "add", ref _mc899[124], c_897);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_881, "forEach", ref _mc901[129], Fn((V _arrowThis909, int _argc902, V c_908, V _a905, V _a906, V _a907, V[] _rest903) => {
MC[] _mc914 = _mc;
V a_910 = default;
V b_911 = default;
a_910 = V.Null;
b_911 = V.Null;
{
foreach (V _k912 in new JsIter(keys_877)) {
V k_913 = default;
k_913 = _k912;
if (GetK(GetI(k_913, 1), c_908).IsNullish) {
continue;
}
if (Le(GetI(k_913, 0), t_878)) {
a_910 = k_913;
} else {
b_911 = k_913;
break;
}
}
}
SetK(o_880, c_908, (!(Truthy(a_910)) ? (Truthy(b_911) ? GetK(GetI(b_911, 1), c_908) : ((V)(0D))) : (!(Truthy(b_911)) ? GetK(GetI(a_910, 1), c_908) : Call(lerp_16, V.Undef, GetK(GetI(a_910, 1), c_908), GetK(GetI(b_911, 1), c_908), InvokeC(ease_20, "io", ref _mc914[128], ((V)(((ToNum(t_878) - ToNum(GetI(a_910, 0))) / Max(1D, (ToNum(GetI(b_911, 0)) - ToNum(GetI(a_910, 0))))))))))));
return default;
}, 1, "", true));
return o_880;
return default;
}, 2, "", true);
Object_assign(YG_12, Lit(ref _sh[50], _ln[50], S_13, D_14, cl_15, lerp_16, SM_17, r2_18, set_19, ease_20, track_21, ((V)(TAU_9))));
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = Lit(ref _sh[51], _ln[51], NewObj(0).V, V.Null, NewObj(0).V);
try {
V s_915 = default;
s_915 = InvokeC(GV("JSON", ref _ic738[263]), "parse", ref _mc916[131], (InvokeC(GV("localStorage", ref _ic738[262]), "getItem", ref _mc916[130], LS_22) is var _t917 && Truthy(_t917) ? _t917 : ((V)("null"))));
if (Truthy((s_915 is var _t918 && !Truthy(_t918) ? _t918 : GetC(s_915, "best", ref _ic738[264])))) {
SAVE_23 = Object_assign(SAVE_23, s_915);
}
} catch (System.Exception _ex919) {
V e_920 = default;
e_920 = Caught(_ex919);

}
save_24 = Fn((V _arrowThis927, int _argc921, V _a923, V _a924, V _a925, V _a926, V[] _rest922) => {
MC[] _mc929 = _mc;
IC[] _ic928 = _ic;
try {
InvokeC(GV("localStorage", ref _ic928[266]), "setItem", ref _mc929[133], LS_22, InvokeC(GV("JSON", ref _ic928[265]), "stringify", ref _mc929[132], SAVE_23));
} catch (System.Exception _ex930) {
V e_931 = default;
e_931 = Caught(_ex930);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(GV("localStorage", ref _ic738[267]), "getItem", ref _mc916[134], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex932) {
V e_933 = default;
e_933 = Caught(_ex932);

}
ac_27 = Fn((V _arrowThis940, int _argc934, V _a936, V _a937, V _a938, V _a939, V[] _rest935) => {
MC[] _mc943 = _mc;
IC[] _ic941 = _ic;
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(GV("window", ref _ic941[268]), "AudioContext", ref _ic941[269]) is var _t942 && Truthy(_t942) ? _t942 : GetC(GV("window", ref _ic941[270]), "webkitAudioContext", ref _ic941[271])));
}
if (SEqS(GetC(AC_25, "state", ref _ic941[272]), "suspended")) {
InvokeC(AC_25, "resume", ref _mc943[135]);
}
} catch (System.Exception _ex944) {
V e_945 = default;
e_945 = Caught(_ex944);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = Lit(ref _sh[52], _ln[52], Fn((V _arrowThis952, int _argc946, V _a948, V _a949, V _a950, V _a951, V[] _rest947) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true), Fn((V _arrowThis959, int _argc953, V _a955, V _a956, V _a957, V _a958, V[] _rest954) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true), Fn((V _arrowThis966, int _argc960, V _a962, V _a963, V _a964, V _a965, V[] _rest961) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true), Fn((V _arrowThis973, int _argc967, V _a969, V _a970, V _a971, V _a972, V[] _rest968) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true), Fn((V _arrowThis980, int _argc974, V _a976, V _a977, V _a978, V _a979, V[] _rest975) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true), Fn((V _arrowThis987, int _argc981, V _a983, V _a984, V _a985, V _a986, V[] _rest982) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true), Fn((V _arrowThis994, int _argc988, V _a990, V _a991, V _a992, V _a993, V[] _rest989) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true), Fn((V _arrowThis1001, int _argc995, V _a997, V _a998, V _a999, V _a1000, V[] _rest996) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true), Fn((V _arrowThis1008, int _argc1002, V _a1004, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true), Fn((V _arrowThis1015, int _argc1009, V _a1011, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true), Fn((V _arrowThis1022, int _argc1016, V _a1018, V _a1019, V _a1020, V _a1021, V[] _rest1017) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true), Fn((V _arrowThis1029, int _argc1023, V _a1025, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
MC[] _mc1039 = _mc;
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _mc1039[136], Fn((V _arrowThis1038, int _argc1030, V f_1036, V i_1037, V _a1034, V _a1035, V[] _rest1031) => {
return Call(tone_28, V.Undef, f_1036, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_1037) * 0.1))));
}, 2, "", true));
}, 0, "win", true));
SetC(YG_12, "SFX", SFX_30, ref _ic738[273]);
SetC(YG_12, "creature", Fn((V _self1040, int _argc1041, V layer_1047, V key_1048, V o_1049, V _a1046, V[] _rest1042) => {
MC[] _mc1058 = _mc;
IC[] _ic1057 = _ic;
V host_1050 = default;
V R_1051 = default;
V ctrl_1052 = default;
V I_1053 = default;
V E_1054 = default;
V c_1055 = default;
if (_self1040.IsNullish) _self1040 = GlobalV;
o_1049 = (o_1049 is var _t1056 && Truthy(_t1056) ? _t1056 : NewObj(0).V);
host_1050 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[53], _ln[53], ((V)("yg-cr")), ((V)("position:absolute;pointer-events:none;"))), layer_1047);
R_1051 = GetC(GV("window", ref _ic1057[274]), "RiveRig", ref _ic1057[275]);
ctrl_1052 = V.Null;
try {
ctrl_1052 = InvokeC(R_1051, "mount", ref _mc1058[137], host_1050, key_1048, Lit(ref _sh[54], _ln[54], (false ? V.True : V.False)));
} catch (System.Exception _ex1059) {
V e_1060 = default;
e_1060 = Caught(_ex1059);
InvokeC(GV("console", ref _ic1057[276]), "warn", ref _mc1058[138], ((V)("YardGames rig")), key_1048, e_1060);
}
I_1053 = (ctrl_1052 is var _t1061 && !Truthy(_t1061) ? _t1061 : GetC(ctrl_1052, "_I", ref _ic1057[277]));
E_1054 = NewObj(0).V;
if (Truthy(I_1053)) {
SetC(I_1053, "ext", E_1054, ref _ic1057[278]);
SetC(I_1053, "fidgets", (false ? V.True : V.False), ref _ic1057[279]);
SetC(I_1053, "ptr", Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ref _ic1057[280]);
}
c_1055 = NewObj(22).Put("key", key_1048).Put("host", host_1050).Put("ctrl", ctrl_1052).Put("I", I_1053).Put("E", E_1054).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self1062, int _argc1063, V x_1069, V y_1070, V size_1071, V _a1068, V[] _rest1064) => {
IC[] _ic1073 = _ic;
V s_1072 = default;
if (_self1062.IsNullish) _self1062 = GlobalV;
if (!x_1069.IsNullish) {
SetC(_self1062, "x", x_1069, ref _ic1073[281]);
}
if (!y_1070.IsNullish) {
SetC(_self1062, "y", y_1070, ref _ic1073[282]);
}
if (!size_1071.IsNullish) {
SetC(_self1062, "size", size_1071, ref _ic1073[283]);
}
s_1072 = GetC(_self1062, "size", ref _ic1073[284]);
SetC(GetC(host_1050, "style", ref _ic1073[286]), "left", ((V)(JsStrBuf.Begin().N(H477((((ToNum(GetC(_self1062, "x", ref _ic1073[285])) - (ToNum(s_1072) / 2D)) / W_10) * 100D))).S("%").End())), ref _ic1073[287]);
SetC(GetC(host_1050, "style", ref _ic1073[289]), "top", ((V)(JsStrBuf.Begin().N(H477((((ToNum(GetC(_self1062, "y", ref _ic1073[288])) - (ToNum(s_1072) * 0.93)) / H_11) * 100D))).S("%").End())), ref _ic1073[290]);
SetC(GetC(host_1050, "style", ref _ic1073[291]), "width", ((V)(JsStrBuf.Begin().N(H477(((ToNum(s_1072) / W_10) * 100D))).S("%").End())), ref _ic1073[292]);
SetC(GetC(host_1050, "style", ref _ic1073[293]), "height", ((V)(JsStrBuf.Begin().N(H477(((ToNum(s_1072) / H_11) * 100D))).S("%").End())), ref _ic1073[294]);
return _self1062;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self1074, int _argc1075, V deg_1081, V ox_1082, V oy_1083, V _a1080, V[] _rest1076) => {
IC[] _ic1084 = _ic;
if (_self1074.IsNullish) _self1074 = GlobalV;
SetC(_self1074, "r", deg_1081, ref _ic1084[295]);
if (!ox_1082.IsNullish) {
SetC(_self1074, "ox", ox_1082, ref _ic1084[296]);
SetC(_self1074, "oy", oy_1083, ref _ic1084[297]);
}
SetC(GetC(host_1050, "style", ref _ic1084[300]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self1074, "ox", ref _ic1084[298])).S("% ").V(GetC(_self1074, "oy", ref _ic1084[299])).S("%").End())), ref _ic1084[301]);
SetC(GetC(host_1050, "style", ref _ic1084[302]), "transform", ((V)((Truthy(deg_1081) ? JsStrBuf.Begin().S("rotate(").N(H477(ToNum(deg_1081))).S("deg)").End() : ""))), ref _ic1084[303]);
return _self1074;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self1085, int _argc1086, V deg_1092, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
IC[] _ic1093 = _ic;
if (_self1085.IsNullish) _self1085 = GlobalV;
if (Truthy(I_1053)) {
SetC(I_1053, "spinOff", deg_1092, ref _ic1093[304]);
}
return _self1085;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self1094, int _argc1095, V n_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
MC[] _mc1102 = _mc;
if (_self1094.IsNullish) _self1094 = GlobalV;
if (Truthy(ctrl_1052)) {
InvokeC(ctrl_1052, "play", ref _mc1102[139], n_1101);
}
return _self1094;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1103, int _argc1104, V p_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
if (_self1103.IsNullish) _self1103 = GlobalV;
{
foreach (V _k1111 in ForInKeys(E_1054)) {
V k_1112 = default;
k_1112 = _k1111;
SetK(E_1054, k_1112, ((V)(0D)));
}
}
if (Truthy(p_1110)) {
Object_assign(E_1054, p_1110);
}
return _self1103;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1113, int _argc1114, V dt_1120, V w_1121, V spin_1122, V _a1119, V[] _rest1115) => {
IC[] _ic1123 = _ic;
if (_self1113.IsNullish) _self1113 = GlobalV;
if (Truthy(((GtN(w_1121, 0.01) ? V.True : V.False) is var _t1124 && !Truthy(_t1124) ? _t1124 : GetC(GV("window", ref _ic1123[305]), "HouseWalk", ref _ic1123[306])))) {
try {
Invoke(GetC(GV("window", ref _ic1123[308]), "HouseWalk", ref _ic1123[309]), "step", key_1048, GetC(_self1113, "ws", ref _ic1123[307]), E_1054, w_1121, dt_1120, ((V)(1D)), (spin_1122 is var _t1125 && Truthy(_t1125) ? _t1125 : ((V)(0D))));
} catch (System.Exception _ex1126) {
V e_1127 = default;
e_1127 = Caught(_ex1126);

}
}
return _self1113;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1128, int _argc1129, V z_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
IC[] _ic1136 = _ic;
if (_self1128.IsNullish) _self1128 = GlobalV;
SetC(_self1128, "z", z_1135, ref _ic1136[310]);
SetC(GetC(host_1050, "style", ref _ic1136[311]), "zIndex", ((V)(Round(ToNum(z_1135)))), ref _ic1136[312]);
return _self1128;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1137, int _argc1138, V v_1144, V _a1141, V _a1142, V _a1143, V[] _rest1139) => {
IC[] _ic1145 = _ic;
if (_self1137.IsNullish) _self1137 = GlobalV;
SetC(GetC(host_1050, "style", ref _ic1145[313]), "visibility", ((V)((Truthy(v_1144) ? "hidden" : ""))), ref _ic1145[314]);
return _self1137;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1146, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
MC[] _mc1153 = _mc;
if (_self1146.IsNullish) _self1146 = GlobalV;
try {
if (Truthy(ctrl_1052)) {
InvokeC(ctrl_1052, "destroy", ref _mc1153[140]);
}
} catch (System.Exception _ex1154) {
V e_1155 = default;
e_1155 = Caught(_ex1154);

}
InvokeC(host_1050, "remove", ref _mc1153[141]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_1053 is var _t1156 && !Truthy(_t1156) ? _t1156 : GetC(I_1053, "shadow", ref _ic1057[315])) is var _t1157 && !Truthy(_t1157) ? _t1157 : (!(Truthy(GetC(o_1049, "shadow", ref _ic1057[316]))) ? V.True : V.False)))) {
SetC(GetC(GetC(I_1053, "shadow", ref _ic1057[317]), "style", ref _ic1057[318]), "display", ((V)("none")), ref _ic1057[319]);
InvokeC(GetC(I_1053, "shadow", ref _ic1057[320]), "setAttribute", ref _mc1058[142], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_1049, "yaw", ref _ic1057[321]).IsNullish) {
InvokeC(c_1055, "yaw", ref _mc1058[143], GetC(o_1049, "yaw", ref _ic1057[322]));
}
InvokeC(c_1055, "set", ref _mc1058[144], (GetC(o_1049, "x", ref _ic1057[323]) is var _t1158 && Truthy(_t1158) ? _t1158 : ((V)((W_10 / 2D)))), (GetC(o_1049, "y", ref _ic1057[324]) is var _t1159 && Truthy(_t1159) ? _t1159 : ((V)((H_11 - 60D)))), (GetC(o_1049, "size", ref _ic1057[325]) is var _t1160 && Truthy(_t1160) ? _t1160 : ((V)(140D))));
return c_1055;
return default;
}, 3, "", false), ref _ic738[326]);
SetC(YG_12, "cam", Fn((V _arrowThis1171, int _argc1161, V Dc_1167, V CH_1168, V HY_1169, V K_1170, V[] _rest1162) => {
return FnTup((V _arrowThis1181, int _argc1172, V x_1178, V y_1179, V z_1180, V _a1177, V[] _rest1173) => {
double s_1182 = 0;
s_1182 = (ToNum(Dc_1167) / ToNum(Add(Dc_1167, z_1180)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1178) * s_1182) * ToNum(K_1170))))), Add(HY_1169, ((V)((((ToNum(CH_1168) - ToNum(y_1179)) * s_1182) * ToNum(K_1170))))), ((V)((s_1182 * ToNum(K_1170)))));
return default;
}, 3, "", true);
}, 4, "", true), ref _ic738[327]);
SetC(YG_12, "shadow", Fn((V _arrowThis1194, int _argc1183, V p_1189, V x_1190, V y_1191, V rx_1192, V[] _rest1184) => {
V op_1193 = default;
op_1193 = (_argc1183 > 4 ? _rest1184[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), Lit(ref _sh[56], _ln[56], x_1190, y_1191, rx_1192, ((V)((ToNum(rx_1192) * 0.22))), ((V)("#3a2a55")), (op_1193.IsNullish ? ((V)(0.18)) : op_1193)), p_1189);
}, 5, "", true), ref _ic738[328]);
ST_32 = SetC(YG_12, "ST", NewObj(0).V, ref _ic738[329]);
SetC(ST_32, "INK", ((V)("#4b3b22")), ref _ic738[330]);
SetC(ST_32, "LIVE", Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c"))), ref _ic738[331]);
SetC(ST_32, "MID", Arr(((V)("#6a5a40")), ((V)("#8f7256")), ((V)("#63ad55")), ((V)("#8fcc73")), ((V)("#bfe6a2"))), ref _ic738[332]);
SetC(ST_32, "PALE", Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc"))), ref _ic738[333]);
SetC(ST_32, "DOTS", Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink"))), ref _ic738[334]);
SetC(ST_32, "rnd", Fn((V _arrowThis1202, int _argc1195, V seed_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
V sd_1203 = default;
sd_1203 = seed_1201;
return Fn((V _arrowThis1210, int _argc1204, V _a1206, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
return ((V)((ToNum((sd_1203 = ((V)((((ToNum(sd_1203) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
return default;
}, 1, "", true), ref _ic738[335]);
SetC(ST_32, "C", Fn((V _arrowThis1220, int _argc1211, V x_1217, V y_1218, V r_1219, V _a1216, V[] _rest1212) => {
return ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(x_1217) - ToNum(r_1219)))).S(" ").N(H477(ToNum(y_1218))).S("a").N(H477(ToNum(r_1219))).S(" ").N(H477(ToNum(r_1219))).S(" 0 1 0 ").N(H477((2D * ToNum(r_1219)))).S(" 0a").N(H477(ToNum(r_1219))).S(" ").N(H477(ToNum(r_1219))).S(" 0 1 0 ").N(H477(((-2D) * ToNum(r_1219)))).S(" 0").End()));
}, 3, "", true), ref _ic738[336]);
SetC(ST_32, "P", Fn((V _arrowThis1231, int _argc1221, V g_1227, V d_1228, V fill_1229, V more_1230, V[] _rest1222) => {
V a_1232 = default;
a_1232 = Lit(ref _sh[57], _ln[57], d_1228, fill_1229);
if (Truthy(more_1230)) {
{
foreach (V _k1233 in ForInKeys(more_1230)) {
V k_1234 = default;
k_1234 = _k1233;
SetK(a_1232, k_1234, GetK(more_1230, k_1234));
}
}
}
return Call(S_13, V.Undef, ((V)("path")), a_1232, g_1227);
return default;
}, 4, "", true), ref _ic738[337]);
C_33 = GetC(ST_32, "C", ref _ic738[338]);
P_34 = GetC(ST_32, "P", ref _ic738[339]);
SetC(ST_32, "sky", Fn((V _arrowThis1247, int _argc1235, V g_1241, V y0_1242, V y1_1243, V sx_1244, V[] _rest1236) => {
V sy_1245 = default;
V sk_1246 = default;
sy_1245 = (_argc1235 > 4 ? _rest1236[0] : V.Undef);
sk_1246 = (_argc1235 > 5 ? _rest1236[1] : V.Undef);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[58], _ln[58], ((V)((-20D))), y0_1242, ((V)((W_10 + 40D))), ((V)((ToNum(y1_1243) - ToNum(y0_1242)))), ((V)("url(#ygSkyS)"))), g_1241);
if (!sx_1244.IsNullish) {
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[59], _ln[59], ((V)(H477(ToNum(sx_1244)))), ((V)(H477(ToNum(sy_1245)))), ((V)(H477((130D * ToNum(sk_1246))))), ((V)("url(#ygSunS)"))), g_1241);
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[60], _ln[60], ((V)(H477(ToNum(sx_1244)))), ((V)(H477(ToNum(sy_1245)))), ((V)(H477((24D * ToNum(sk_1246))))), ((V)("#fbefbd"))), g_1241);
}
return default;
}, 6, "", true), ref _ic738[340]);
SetC(ST_32, "cloud", Fn((V _arrowThis1258, int _argc1248, V g_1254, V x_1255, V y_1256, V k_1257, V[] _rest1249) => {
V p_1259 = default;
p_1259 = Fn((V _arrowThis1269, int _argc1260, V a_1266, V b_1267, V r_1268, V _a1265, V[] _rest1261) => {
return Call(C_33, V.Undef, Add(x_1255, ((V)((ToNum(a_1266) * ToNum(k_1257))))), Add(y_1256, ((V)((ToNum(b_1267) * ToNum(k_1257))))), ((V)((ToNum(r_1268) * ToNum(k_1257)))));
}, 3, "", true);
Call(P_34, V.Undef, g_1254, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(x_1255) - (50D * ToNum(k_1257))))).S(" ").N(H477(ToNum(Add(y_1256, ((V)((12D * ToNum(k_1257)))))))).S("a").N(H477((50D * ToNum(k_1257)))).S(" ").N(H477((9D * ToNum(k_1257)))).S(" 0 1 0 ").N(H477((100D * ToNum(k_1257)))).S(" 0a").N(H477((50D * ToNum(k_1257)))).S(" ").N(H477((9D * ToNum(k_1257)))).S(" 0 1 0 ").N(H477(((-100D) * ToNum(k_1257)))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_34, V.Undef, g_1254, Add(Add(Add(Add(Call(p_1259, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_1259, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_1259, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_1259, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_1259, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_34, V.Undef, g_1254, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(x_1255) - (42D * ToNum(k_1257))))).S(" ").N(H477(ToNum(Add(y_1256, ((V)((4D * ToNum(k_1257)))))))).S("H").N(H477(ToNum(Add(x_1255, ((V)((42D * ToNum(k_1257)))))))).S("V").N(H477(ToNum(Add(y_1256, ((V)((14D * ToNum(k_1257)))))))).S("H").N(H477((ToNum(x_1255) - (42D * ToNum(k_1257))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true), ref _ic738[341]);
BL_35 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
SetC(ST_32, "tree", Fn((V _arrowThis1283, int _argc1270, V g_1276, V x_1277, V y_1278, V k_1279, V[] _rest1271) => {
MC[] _mc1300 = _mc;
V rnd_1284 = default;
V q_1285 = default;
V cs_1286 = default;
V ink_1287 = default;
V trunk_1288 = default;
V dk_1289 = default;
V mid_1290 = default;
V lt_1291 = default;
double lw_1292 = 0;
Tup A_1293 = default;
Tup B_1294 = default;
Tup Cc_1295 = default;
Tup E_1296 = default;
V ring_1297 = default;
V all_1298 = default;
JsStrBuf lf_1299 = null;
V pal_1280 = default;
V seed_1281 = default;
V dots_1282 = default;
pal_1280 = (_argc1270 > 4 ? _rest1271[0] : V.Undef);
seed_1281 = (_argc1270 > 5 ? _rest1271[1] : V.Undef);
dots_1282 = (_argc1270 > 6 ? _rest1271[2] : V.Undef);
rnd_1284 = InvokeC(ST_32, "rnd", ref _mc1300[145], seed_1281);
q_1285 = FnTup((V _arrowThis1309, int _argc1301, V a_1307, V b_1308, V _a1305, V _a1306, V[] _rest1302) => {
return new Tup(Add(x_1277, ((V)((ToNum(a_1307) * ToNum(k_1279))))), Add(y_1278, ((V)((ToNum(b_1308) * ToNum(k_1279))))));
}, 2, "", true);
cs_1286 = InvokeC(BL_35, "map", ref _mc1300[146], FnTup((V _arrowThis1323, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
V a_1318 = default;
V b_1320 = default;
V r_1322 = default;
{ V _t1316 = ListOf(_a1312);
{ V _t1317 = GetIdx(_t1316, 0D);
a_1318 = _t1317; }
{ V _t1319 = GetIdx(_t1316, 1D);
b_1320 = _t1319; }
{ V _t1321 = GetIdx(_t1316, 2D);
r_1322 = _t1321; }
}
return new Tup(Add(a_1318, ((V)(((ToNum(Call(rnd_1284, V.Undef)) - 0.5) * 6D)))), Add(b_1320, ((V)(((ToNum(Call(rnd_1284, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1322) * (0.9 + (ToNum(Call(rnd_1284, V.Undef)) * 0.2))))));
}, 1, "", true));
ink_1287 = GetI(pal_1280, 0);
trunk_1288 = GetI(pal_1280, 1);
dk_1289 = GetI(pal_1280, 2);
mid_1290 = GetI(pal_1280, 3);
lt_1291 = GetI(pal_1280, 4);
lw_1292 = ((2.2 * ToNum(k_1279)) + 0.6);
A_1293 = CallT(q_1285, V.Undef, ((V)((-6D))), ((V)(0D)));
B_1294 = CallT(q_1285, V.Undef, ((V)((-4D))), ((V)((-66D))));
Cc_1295 = CallT(q_1285, V.Undef, ((V)(4D)), ((V)((-66D))));
E_1296 = CallT(q_1285, V.Undef, ((V)(6D)), ((V)(0D)));
Call(P_34, V.Undef, g_1276, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(A_1293.Get(0)) - (3D * ToNum(k_1279))))).S(" ").N(H477(ToNum(A_1293.Get(1)))).S("Q").N(H477(ToNum(A_1293.Get(0)))).S(" ").N(H477((ToNum(A_1293.Get(1)) - (6D * ToNum(k_1279))))).S(" ").N(H477(ToNum(B_1294.Get(0)))).S(" ").N(H477(ToNum(B_1294.Get(1)))).S("L").N(H477(ToNum(Cc_1295.Get(0)))).S(" ").N(H477(ToNum(Cc_1295.Get(1)))).S("Q").N(H477(ToNum(E_1296.Get(0)))).S(" ").N(H477((ToNum(E_1296.Get(1)) - (6D * ToNum(k_1279))))).S(" ").N(H477(ToNum(Add(E_1296.Get(0), ((V)((3D * ToNum(k_1279)))))))).S(" ").N(H477(ToNum(E_1296.Get(1)))).S("Z").End())), trunk_1288, (Truthy(ink_1287) ? Lit(ref _sh[61], _ln[61], ink_1287, ((V)(H477(lw_1292))), ((V)("round"))) : V.Null));
ring_1297 = Fn((V _arrowThis1335, int _argc1324, V f_1330, V dx_1331, V dy_1332, V rk_1333, V[] _rest1325) => {
MC[] _mc1345 = _mc;
V add_1334 = default;
add_1334 = (_argc1324 > 4 ? _rest1325[0] : V.Undef);
return InvokeC(InvokeC(InvokeC(cs_1286, "filter", ref _mc1345[147], f_1330), "map", ref _mc1345[148], Fn((V _arrowThis1343, int _argc1336, V c_1342, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
Tup o_1344 = default;
o_1344 = CallT(q_1285, V.Undef, Add(GetI(c_1342, 0), ((V)((ToNum(dx_1331) * ToNum(GetI(c_1342, 2)))))), Add(GetI(c_1342, 1), ((V)((ToNum(dy_1332) * ToNum(GetI(c_1342, 2)))))));
return Call(C_33, V.Undef, o_1344.Get(0), o_1344.Get(1), Add(((V)(((ToNum(GetI(c_1342, 2)) * ToNum(k_1279)) * ToNum(rk_1333)))), add_1334));
return default;
}, 1, "", true)), "join", ref _mc1345[149], ((V)("")));
}, 5, "", true);
all_1298 = Fn((V _arrowThis1352, int _argc1346, V _a1348, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
return (true ? V.True : V.False);
}, 0, "", true);
if (Truthy(ink_1287)) {
Call(P_34, V.Undef, g_1276, Call(ring_1297, V.Undef, all_1298, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(((2.4 * ToNum(k_1279)) + 0.6)))), ink_1287);
}
Call(P_34, V.Undef, g_1276, Call(ring_1297, V.Undef, all_1298, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), dk_1289);
Call(P_34, V.Undef, g_1276, Call(ring_1297, V.Undef, all_1298, ((V)((-0.14))), ((V)((-0.16))), ((V)(0.78)), ((V)(0D))), mid_1290);
Call(P_34, V.Undef, g_1276, Call(ring_1297, V.Undef, Fn((V _arrowThis1361, int _argc1353, V c_1359, V i_1360, V _a1357, V _a1358, V[] _rest1354) => {
return (((ToNum(i_1360) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true), ((V)((-0.3))), ((V)((-0.34))), ((V)(0.36)), ((V)(0D))), lt_1291);
if (!(Truthy(ink_1287))) {
return default;
}
lf_1299 = JsStrBuf.Local("");
{
double i_1362 = 0;
i_1362 = 0D;
while (true) {
if (!((i_1362 < 7D))) break;
V c_1364 = default;
Tup o_1365 = default;
double w_1366 = 0;
double h_1367 = 0;
c_1364 = GetIdx(cs_1286, (i_1362 % 6D));
o_1365 = CallT(q_1285, V.Undef, Add(GetI(c_1364, 0), ((V)(((ToNum(Call(rnd_1284, V.Undef)) - 0.5) * ToNum(GetI(c_1364, 2)))))), Add(GetI(c_1364, 1), ((V)((((ToNum(Call(rnd_1284, V.Undef)) - 0.3) * ToNum(GetI(c_1364, 2))) * 0.8)))));
w_1366 = (2.4 * ToNum(k_1279));
h_1367 = (1.2 * ToNum(k_1279));
lf_1299.S("M").N(H477((ToNum(o_1365.Get(0)) - w_1366))).S(" ").N(H477(ToNum(Add(o_1365.Get(1), ((V)(h_1367)))))).S("Q").N(H477(ToNum(o_1365.Get(0)))).S(" ").N(H477((ToNum(o_1365.Get(1)) - (2D * h_1367)))).S(" ").N(H477(ToNum(Add(o_1365.Get(0), ((V)(w_1366)))))).S(" ").N(H477((ToNum(o_1365.Get(1)) - h_1367))).S("Q").N(H477(ToNum(o_1365.Get(0)))).S(" ").N(H477(ToNum(Add(o_1365.Get(1), ((V)((2D * h_1367))))))).S(" ").N(H477((ToNum(o_1365.Get(0)) - w_1366))).S(" ").N(H477(ToNum(Add(o_1365.Get(1), ((V)(h_1367)))))).S("Z");
i_1362++;
}
}
Call(P_34, V.Undef, g_1276, ((V)(lf_1299.Str)), dk_1289);
if (Truthy(dots_1282)) {
JsStrBuf d_1368 = null;
double n_1369 = 0;
d_1368 = JsStrBuf.Local("");
n_1369 = (SEqS(dots_1282, "apple") ? 6D : 9D);
{
double i_1370 = 0;
i_1370 = 0D;
while (true) {
if (!((i_1370 < n_1369))) break;
V c_1372 = default;
Tup o_1373 = default;
c_1372 = GetIdx(cs_1286, (i_1370 % 6D));
o_1373 = CallT(q_1285, V.Undef, Add(GetI(c_1372, 0), ((V)((((ToNum(Call(rnd_1284, V.Undef)) - 0.5) * ToNum(GetI(c_1372, 2))) * 1.3)))), Add(GetI(c_1372, 1), ((V)((((ToNum(Call(rnd_1284, V.Undef)) - 0.5) * ToNum(GetI(c_1372, 2))) * 1.2)))));
d_1368.V(Call(C_33, V.Undef, o_1373.Get(0), o_1373.Get(1), ((V)((((SEqS(dots_1282, "apple") ? 2.7 : 1.5) * ToNum(k_1279)) + 0.3)))));
i_1370++;
}
}
Call(P_34, V.Undef, g_1276, ((V)(d_1368.Str)), ((V)((SEqS(dots_1282, "apple") ? "#e8392f" : (SEqS(dots_1282, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_1282, "apple") ? Lit(ref _sh[62], _ln[62], ((V)("#8f1f18")), ((V)(H477(((0.8 * ToNum(k_1279)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true), ref _ic738[342]);
SetC(ST_32, "trees", Fn((V _arrowThis1389, int _argc1374, V g_1380, V x0_1381, V x1_1382, V y_1383, V[] _rest1375) => {
IC[] _ic1394 = _ic;
V step_1384 = default;
V k_1385 = default;
V pal_1386 = default;
V seed_1387 = default;
V skip_1388 = default;
step_1384 = (_argc1374 > 4 ? _rest1375[0] : V.Undef);
k_1385 = (_argc1374 > 5 ? _rest1375[1] : V.Undef);
pal_1386 = (_argc1374 > 6 ? _rest1375[2] : V.Undef);
seed_1387 = (_argc1374 > 7 ? _rest1375[3] : V.Undef);
skip_1388 = (_argc1374 > 8 ? _rest1375[4] : V.Undef);
{
double i_1390 = 0;
V x_1391 = default;
i_1390 = 0D;
x_1391 = x0_1381;
while (true) {
if (!(Lt(x_1391, x1_1382))) break;
if (!(Truthy((skip_1388 is var _t1393 && !Truthy(_t1393) ? _t1393 : Call(skip_1388, V.Undef, x_1391))))) {
Invoke(ST_32, "tree", g_1380, x_1391, y_1383, ((V)((ToNum(k_1385) * (0.94 + (((i_1390 * 71D) % 10D) / 45D))))), pal_1386, Add(seed_1387, ((V)((i_1390 * 13D)))), (Truthy((GetI(pal_1386, 0) is var _t1395 && !Truthy(_t1395) ? _t1395 : (!SEq(pal_1386, GetC(ST_32, "MID", ref _ic1394[345])) ? V.True : V.False))) ? GetIdx(GetC(ST_32, "DOTS", ref _ic1394[343]), (i_1390 % 8D)) : (SEq(pal_1386, GetC(ST_32, "MID", ref _ic1394[344])) ? ((V)((NumTruthy((i_1390 % 3D)) ? "white" : "pink"))) : V.Null)));
}
i_1390++;
x_1391 = Add(x_1391, step_1384);
}
}
return default;
}, 9, "", true), ref _ic738[346]);
SetC(ST_32, "HOUSES", Arr(Arr(((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc")))), ref _ic738[347]);
SetC(ST_32, "house", Fn((V _arrowThis1407, int _argc1396, V g_1402, V x_1403, V y_1404, V k_1405, V[] _rest1397) => {
MC[] _mc1440 = _mc;
IC[] _ic1421 = _ic;
V wall_1408 = default;
V board_1409 = default;
V roof_1410 = default;
V roofHi_1411 = default;
V INK_1412 = default;
double w_1413 = 0;
double h_1414 = 0;
double rh_1415 = 0;
double L_1416 = 0;
double T_1417 = 0;
V ol_1418 = default;
JsStrBuf d_1419 = null;
double ox_1420 = 0;
V look_1406 = default;
look_1406 = (_argc1396 > 4 ? _rest1397[0] : V.Undef);
wall_1408 = GetI(look_1406, 0);
board_1409 = GetI(look_1406, 1);
roof_1410 = GetI(look_1406, 2);
roofHi_1411 = GetI(look_1406, 3);
INK_1412 = GetC(ST_32, "INK", ref _ic1421[348]);
w_1413 = (150D * ToNum(k_1405));
h_1414 = (62D * ToNum(k_1405));
rh_1415 = (44D * ToNum(k_1405));
L_1416 = (ToNum(x_1403) - (w_1413 / 2D));
T_1417 = (ToNum(y_1404) - h_1414);
ol_1418 = Lit(ref _sh[63], _ln[63], INK_1412, ((V)(2D)), ((V)("round")));
Call(P_34, V.Undef, g_1402, ((V)(JsStrBuf.Begin().S("M").N(H477(L_1416)).S(" ").N(H477(T_1417)).S("H").N(H477((L_1416 + w_1413))).S("V").N(H477(ToNum(Add(y_1404, ((V)(30D)))))).S("H").N(H477(L_1416)).S("Z").End())), wall_1408, ol_1418);
d_1419 = JsStrBuf.Local("");
{
double yy_1422 = 0;
yy_1422 = (T_1417 + (7D * ToNum(k_1405)));
while (true) {
if (!(Lt(((V)(yy_1422)), Add(y_1404, ((V)(30D)))))) break;
d_1419.S("M").N(H477((L_1416 + 1D))).S(" ").N(H477(yy_1422)).S("H").N(H477(((L_1416 + w_1413) - 1D)));
yy_1422 = (yy_1422 + (7D * ToNum(k_1405)));
}
}
Call(P_34, V.Undef, g_1402, ((V)(d_1419.Str)), ((V)("none")), Lit(ref _sh[64], _ln[64], board_1409, ((V)(1.2))));
Call(P_34, V.Undef, g_1402, ((V)(JsStrBuf.Begin().S("M").N(H477((L_1416 - 2D))).S(" ").N(H477(T_1417)).S("H").N(H477(((L_1416 + w_1413) + 2D))).S("V").N(H477((T_1417 + (5D * ToNum(k_1405))))).S("H").N(H477((L_1416 - 2D))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[65], _ln[65], INK_1412, ((V)(1.4))));
ox_1420 = (10D * ToNum(k_1405));
Call(P_34, V.Undef, g_1402, ((V)(JsStrBuf.Begin().S("M").N(H477((L_1416 - ox_1420))).S(" ").N(H477((T_1417 + 1D))).S("L").N(H477(ToNum(x_1403))).S(" ").N(H477((T_1417 - rh_1415))).S("L").N(H477(((L_1416 + w_1413) + ox_1420))).S(" ").N(H477((T_1417 + 1D))).S("Z").End())), roof_1410, ol_1418);
d_1419.Set("");
{
double j_1424 = 0;
j_1424 = 1D;
while (true) {
if (!((j_1424 <= 3D))) break;
double f_1426 = 0;
double yy_1427 = 0;
f_1426 = (j_1424 / 4D);
yy_1427 = ((T_1417 - rh_1415) + (rh_1415 * f_1426));
d_1419.S("M").N(H477(((ToNum(x_1403) - (((w_1413 / 2D) + ox_1420) * f_1426)) + 3D))).S(" ").N(H477(yy_1427)).S("H").N(H477((ToNum(Add(x_1403, ((V)((((w_1413 / 2D) + ox_1420) * f_1426))))) - 3D)));
j_1424++;
}
}
Call(P_34, V.Undef, g_1402, ((V)(d_1419.Str)), ((V)("none")), Lit(ref _sh[66], _ln[66], roofHi_1411, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1440[150], Fn((V _arrowThis1435, int _argc1428, V u_1434, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
V cx_1436 = default;
double ww_1437 = 0;
double hh_1438 = 0;
double wy_1439 = 0;
cx_1436 = Add(x_1403, ((V)((ToNum(u_1434) * w_1413))));
ww_1437 = (22D * ToNum(k_1405));
hh_1438 = (20D * ToNum(k_1405));
wy_1439 = (T_1417 + (14D * ToNum(k_1405)));
Call(P_34, V.Undef, g_1402, ((V)(JsStrBuf.Begin().S("M").N(H477(((ToNum(cx_1436) - (ww_1437 / 2D)) - (8D * ToNum(k_1405))))).S(" ").N(H477(wy_1439)).S("h").N(H477((7D * ToNum(k_1405)))).S("v").N(H477(hh_1438)).S("h").N(H477(((-7D) * ToNum(k_1405)))).S("ZM").N(H477(ToNum(Add(Add(cx_1436, ((V)((ww_1437 / 2D)))), k_1405)))).S(" ").N(H477(wy_1439)).S("h").N(H477((7D * ToNum(k_1405)))).S("v").N(H477(hh_1438)).S("h").N(H477(((-7D) * ToNum(k_1405)))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[67], _ln[67], INK_1412, ((V)(1.2))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], ((V)(H477((ToNum(cx_1436) - (ww_1437 / 2D))))), ((V)(H477(wy_1439))), ((V)(H477(ww_1437))), ((V)(H477(hh_1438))), ((V)(2D)), ((V)("url(#ygPaneS)")), ((V)("#ffffff")), ((V)(2.6))), g_1402);
Call(P_34, V.Undef, g_1402, ((V)(JsStrBuf.Begin().S("M").N(H477(ToNum(cx_1436))).S(" ").N(H477(wy_1439)).S("v").N(H477(hh_1438)).S("M").N(H477((ToNum(cx_1436) - (ww_1437 / 2D)))).S(" ").N(H477((wy_1439 + (hh_1438 / 2D)))).S("h").N(H477(ww_1437)).End())), ((V)("none")), Lit(ref _sh[69], _ln[69], ((V)("#ffffff")), ((V)(1.8))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[70], _ln[70], ((V)(H477(((ToNum(cx_1436) - (ww_1437 / 2D)) - 1.3)))), ((V)(H477((wy_1439 - 1.3)))), ((V)(H477((ww_1437 + 2.6)))), ((V)(H477((hh_1438 + 2.6)))), ((V)(3D)), ((V)("none")), INK_1412, ((V)(1D))), g_1402);
return default;
}, 1, "", true));
return default;
}, 5, "", true), ref _ic738[349]);
SetC(ST_32, "fence", Fn((V _arrowThis1453, int _argc1441, V g_1447, V x0_1448, V x1_1449, V fy_1450, V[] _rest1442) => {
IC[] _ic1463 = _ic;
V INK_1454 = default;
JsStrBuf bo_1455 = null;
JsStrBuf bd_1456 = null;
JsStrBuf bm_1457 = null;
JsStrBuf bl_1458 = null;
V r1_1459 = default;
V r2y_1460 = default;
JsStrBuf d_1461 = null;
JsStrBuf gr_1462 = null;
V fh_1451 = default;
V skip_1452 = default;
fh_1451 = (_argc1441 > 4 ? _rest1442[0] : V.Undef);
skip_1452 = (_argc1441 > 5 ? _rest1442[1] : V.Undef);
INK_1454 = GetC(ST_32, "INK", ref _ic1463[350]);
bo_1455 = JsStrBuf.Local("");
bd_1456 = JsStrBuf.Local("");
bm_1457 = JsStrBuf.Local("");
bl_1458 = JsStrBuf.Local("");
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], ((V)(H477(ToNum(x0_1448)))), ((V)(H477(ToNum(Add(fy_1450, ((V)(4D))))))), ((V)(H477((ToNum(x1_1449) - ToNum(x0_1448))))), ((V)(H477((ToNum(fh_1451) - 2D)))), ((V)("#5daa45"))), g_1447);
{
V x_1464 = default;
x_1464 = Add(x0_1448, ((V)(8D)));
while (true) {
if (!(Lt(x_1464, x1_1449))) break;
double r_1466 = 0;
V cy_1467 = default;
if (Truthy((skip_1452 is var _t1468 && !Truthy(_t1468) ? _t1468 : Call(skip_1452, V.Undef, x_1464)))) {
goto _cont1465;
}
r_1466 = (11D + ((Round(ToNum(x_1464)) * 7D) % 5D));
cy_1467 = Add(fy_1450, ((V)(2D)));
bo_1455.V(Call(C_33, V.Undef, x_1464, cy_1467, ((V)((r_1466 + 2.2)))));
bd_1456.V(Call(C_33, V.Undef, x_1464, cy_1467, ((V)(r_1466))));
bm_1457.V(Call(C_33, V.Undef, ((V)((ToNum(x_1464) - (r_1466 * 0.18)))), ((V)((ToNum(cy_1467) - (r_1466 * 0.2)))), ((V)((r_1466 * 0.74)))));
bl_1458.V(Call(C_33, V.Undef, ((V)((ToNum(x_1464) - (r_1466 * 0.36)))), ((V)((ToNum(cy_1467) - (r_1466 * 0.4)))), ((V)((r_1466 * 0.3)))));
_cont1465: ;
x_1464 = Add(x_1464, ((V)(30D)));
}
}
if (((bo_1455.Str).Length != 0)) {
Call(P_34, V.Undef, g_1447, ((V)(bo_1455.Str)), INK_1454);
Call(P_34, V.Undef, g_1447, ((V)(bd_1456.Str)), ((V)("#3f9e37")));
Call(P_34, V.Undef, g_1447, ((V)(bm_1457.Str)), ((V)("#6cc24f")));
Call(P_34, V.Undef, g_1447, ((V)(bl_1458.Str)), ((V)("#aee87c")));
}
r1_1459 = Add(fy_1450, ((V)((ToNum(fh_1451) * 0.25))));
r2y_1460 = Add(fy_1450, ((V)((ToNum(fh_1451) * 0.65))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)(H477(ToNum(x0_1448)))), ((V)(H477(ToNum(r1_1459)))), ((V)(H477((ToNum(x1_1449) - ToNum(x0_1448))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1447);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], ((V)(H477(ToNum(x0_1448)))), ((V)(H477(ToNum(r2y_1460)))), ((V)(H477((ToNum(x1_1449) - ToNum(x0_1448))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1447);
d_1461 = JsStrBuf.Local("");
gr_1462 = JsStrBuf.Local("");
{
V x_1469 = default;
double i_1470 = 0;
x_1469 = x0_1448;
i_1470 = 0D;
while (true) {
if (!(Lt(x_1469, x1_1449))) break;
d_1461.S("M").N(H477(ToNum(x_1469))).S(" ").N(H477(ToNum(Add(fy_1450, fh_1451)))).S("V").N(H477(ToNum(Add(fy_1450, ((V)(6D)))))).S("L").N(H477(ToNum(Add(x_1469, ((V)(6D)))))).S(" ").N(H477(ToNum(fy_1450))).S("L").N(H477(ToNum(Add(x_1469, ((V)(12D)))))).S(" ").N(H477(ToNum(Add(fy_1450, ((V)(6D)))))).S("V").N(H477(ToNum(Add(fy_1450, fh_1451)))).S("Z");
if (((i_1470 % 2D) == 0D)) {
gr_1462.S("M").N(H477(ToNum(Add(x_1469, ((V)(5D)))))).S(" ").N(H477(ToNum(Add(fy_1450, ((V)(14D)))))).S("v").N(H477(Min((ToNum(fh_1451) - 20D), (10D + (i_1470 % 7D)))));
}
x_1469 = Add(x_1469, ((V)(18D)));
i_1470++;
}
}
Call(P_34, V.Undef, g_1447, ((V)(d_1461.Str)), ((V)("#ecdcbc")), Lit(ref _sh[74], _ln[74], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_34, V.Undef, g_1447, ((V)(gr_1462.Str)), ((V)("none")), Lit(ref _sh[75], _ln[75], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 6, "", true), ref _ic738[351]);
SetC(ST_32, "lawn", Fn((V _arrowThis1484, int _argc1472, V g_1478, V x0_1479, V x1_1480, V y0_1481, V[] _rest1473) => {
MC[] _mc1493 = _mc;
IC[] _ic1491 = _ic;
V rnd_1485 = default;
double w_1486 = 0;
double kw_1487 = 0;
V kk_1488 = default;
JsStrBuf d_1489 = null;
V y1_1482 = default;
V o_1483 = default;
y1_1482 = (_argc1472 > 4 ? _rest1473[0] : V.Undef);
o_1483 = (_argc1472 > 5 ? _rest1473[1] : V.Undef);
o_1483 = (o_1483 is var _t1490 && Truthy(_t1490) ? _t1490 : NewObj(0).V);
rnd_1485 = InvokeC(ST_32, "rnd", ref _mc1493[151], (GetC(o_1483, "seed", ref _ic1491[352]) is var _t1492 && Truthy(_t1492) ? _t1492 : ((V)(7D))));
w_1486 = (ToNum(x1_1480) - ToNum(x0_1479));
kw_1487 = (w_1486 / 780D);
kk_1488 = Fn((V _arrowThis1501, int _argc1494, V y_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
return ((V)((0.6 + (((ToNum(y_1500) - ToNum(y0_1481)) / Max(1D, (ToNum(y1_1482) - ToNum(y0_1481)))) * 0.8))));
}, 1, "", true);
d_1489 = JsStrBuf.Local("");
{
double i_1502 = 0;
double n_1503 = 0;
i_1502 = 0D;
n_1503 = Round((ToNum((GetC(o_1483, "blades", ref _ic1491[353]) is var _t1504 && Truthy(_t1504) ? _t1504 : ((V)(60D)))) * kw_1487));
while (true) {
if (!((i_1502 < n_1503))) break;
V x_1506 = default;
V y_1507 = default;
V k_1508 = default;
x_1506 = Add(x0_1479, ((V)((ToNum(Call(rnd_1485, V.Undef)) * w_1486))));
y_1507 = Add(Add(y0_1481, ((V)(6D))), ((V)((ToNum(Call(rnd_1485, V.Undef)) * ((ToNum(y1_1482) - ToNum(y0_1481)) - 6D)))));
k_1508 = Call(kk_1488, V.Undef, y_1507);
d_1489.S("M").N(H477((ToNum(x_1506) - (3D * ToNum(k_1508))))).S(" ").N(H477((ToNum(y_1507) - (6D * ToNum(k_1508))))).S("L").N(H477((ToNum(x_1506) - (1D * ToNum(k_1508))))).S(" ").N(H477(ToNum(y_1507))).S("M").N(H477(ToNum(Add(x_1506, ((V)((0.4 * ToNum(k_1508)))))))).S(" ").N(H477((ToNum(y_1507) - (8D * ToNum(k_1508))))).S("L").N(H477(ToNum(x_1506))).S(" ").N(H477(ToNum(y_1507))).S("M").N(H477(ToNum(Add(x_1506, ((V)((3.2 * ToNum(k_1508)))))))).S(" ").N(H477((ToNum(y_1507) - (5.5 * ToNum(k_1508))))).S("L").N(H477(ToNum(Add(x_1506, ((V)((1D * ToNum(k_1508)))))))).S(" ").N(H477(ToNum(y_1507)));
i_1502++;
}
}
Call(P_34, V.Undef, g_1478, ((V)(d_1489.Str)), ((V)("none")), Lit(ref _sh[76], _ln[76], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
if (!SEq(GetC(o_1483, "flowers", ref _ic1491[354]), (false ? V.True : V.False))) {
{
double i_1509 = 0;
double n_1510 = 0;
i_1509 = 0D;
n_1510 = Round((14D * kw_1487));
while (true) {
if (!((i_1509 < n_1510))) break;
V x_1512 = default;
V y_1513 = default;
V k_1514 = default;
V c_1515 = default;
JsStrBuf f_1516 = null;
x_1512 = Add(x0_1479, ((V)((ToNum(Call(rnd_1485, V.Undef)) * w_1486))));
y_1513 = Add(Add(y0_1481, ((V)(12D))), ((V)((ToNum(Call(rnd_1485, V.Undef)) * ((ToNum(y1_1482) - ToNum(y0_1481)) - 24D)))));
k_1514 = Add(Call(kk_1488, V.Undef, y_1513), ((V)(0.1)));
c_1515 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1509 % 4D));
f_1516 = JsStrBuf.Local("");
{
double j_1517 = 0;
j_1517 = 0D;
while (true) {
if (!((j_1517 < 5D))) break;
f_1516.V(Call(C_33, V.Undef, Add(x_1512, ((V)(((FdLibm.Cos((j_1517 * 1.2566)) * 2.6) * ToNum(k_1514))))), Add(y_1513, ((V)(((FdLibm.Sin((j_1517 * 1.2566)) * 2.6) * ToNum(k_1514))))), ((V)((1.9 * ToNum(k_1514))))));
j_1517++;
}
}
Call(P_34, V.Undef, g_1478, ((V)(f_1516.Str)), c_1515);
Call(P_34, V.Undef, g_1478, Call(C_33, V.Undef, x_1512, y_1513, ((V)((1.3 * ToNum(k_1514))))), ((V)("#ffb84a")));
i_1509++;
}
}
}
if (SEq(GetC(o_1483, "bits", ref _ic1491[355]), (false ? V.True : V.False))) {
return default;
}
{
double i_1519 = 0;
double n_1520 = 0;
i_1519 = 0D;
n_1520 = Max(1D, Round((4D * kw_1487)));
while (true) {
if (!((i_1519 < n_1520))) break;
V mx_1522 = default;
V u_1523 = default;
V y_1524 = default;
double k_1525 = 0;
mx_1522 = Add(x0_1479, ((V)(((((i_1519 + 0.2) + (ToNum(Call(rnd_1485, V.Undef)) * 0.6)) * w_1486) / n_1520))));
u_1523 = Call(rnd_1485, V.Undef);
y_1524 = Add(Add(y0_1481, ((V)(10D))), ((V)((ToNum(u_1523) * ((ToNum(y1_1482) - ToNum(y0_1481)) - 18D)))));
k_1525 = (1.6 + (ToNum(u_1523) * 1.1));
Call(P_34, V.Undef, g_1478, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(mx_1522) - (1.6 * k_1525)))).S(" ").N(H477(ToNum(y_1524))).S("V").N(H477((ToNum(y_1524) - (4D * k_1525)))).S("H").N(H477(ToNum(Add(mx_1522, ((V)((1.6 * k_1525))))))).S("V").N(H477(ToNum(y_1524))).S("Z").End())), ((V)("#f6ecdc")), Lit(ref _sh[77], _ln[77], ((V)("#8a6a4a")), ((V)(0.7))));
Call(P_34, V.Undef, g_1478, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(mx_1522) - (5D * k_1525)))).S(" ").N(H477((ToNum(y_1524) - (3.6 * k_1525)))).S("Q").N(H477(ToNum(mx_1522))).S(" ").N(H477((ToNum(y_1524) - (10D * k_1525)))).S(" ").N(H477(ToNum(Add(mx_1522, ((V)((5D * k_1525))))))).S(" ").N(H477((ToNum(y_1524) - (3.6 * k_1525)))).S("Z").End())), ((V)("#d9824e")), Lit(ref _sh[78], _ln[78], ((V)("#7a4428")), ((V)(0.8)), ((V)("round"))));
Call(P_34, V.Undef, g_1478, Add(Call(C_33, V.Undef, ((V)((ToNum(mx_1522) - (1.6 * k_1525)))), ((V)((ToNum(y_1524) - (5.6 * k_1525)))), ((V)((0.8 * k_1525)))), Call(C_33, V.Undef, Add(mx_1522, ((V)((1.8 * k_1525)))), ((V)((ToNum(y_1524) - (4.9 * k_1525)))), ((V)((0.6 * k_1525))))), ((V)("#fff4e6")));
i_1519++;
}
}
{
double i_1526 = 0;
double n_1527 = 0;
i_1526 = 0D;
n_1527 = Max(1D, Round((4D * kw_1487)));
while (true) {
if (!((i_1526 < n_1527))) break;
V sx_1529 = default;
V u_1530 = default;
V y_1531 = default;
double k_1532 = 0;
sx_1529 = Add(x0_1479, ((V)(((((i_1526 + 0.5) + ((ToNum(Call(rnd_1485, V.Undef)) - 0.5) * 0.6)) * w_1486) / n_1527))));
u_1530 = Call(rnd_1485, V.Undef);
y_1531 = Add(Add(y0_1481, ((V)(10D))), ((V)((ToNum(u_1530) * ((ToNum(y1_1482) - ToNum(y0_1481)) - 18D)))));
k_1532 = (1.5 + (ToNum(u_1530) * 0.9));
Call(P_34, V.Undef, g_1478, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(sx_1529) - (7D * k_1532)))).S(" ").N(H477(ToNum(y_1531))).S("Q").N(H477((ToNum(sx_1529) - (6D * k_1532)))).S(" ").N(H477((ToNum(y_1531) - (6D * k_1532)))).S(" ").N(H477(ToNum(sx_1529))).S(" ").N(H477((ToNum(y_1531) - (6D * k_1532)))).S("Q").N(H477(ToNum(Add(sx_1529, ((V)((7D * k_1532))))))).S(" ").N(H477((ToNum(y_1531) - (6D * k_1532)))).S(" ").N(H477(ToNum(Add(sx_1529, ((V)((7D * k_1532))))))).S(" ").N(H477(ToNum(y_1531))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[79], _ln[79], ((V)("#6f757d")), ((V)(0.8))));
Call(P_34, V.Undef, g_1478, ((V)(JsStrBuf.Begin().S("M").N(H477((ToNum(sx_1529) - (4D * k_1532)))).S(" ").N(H477((ToNum(y_1531) - (3.6 * k_1532)))).S("Q").N(H477(ToNum(sx_1529))).S(" ").N(H477((ToNum(y_1531) - (5.6 * k_1532)))).S(" ").N(H477(ToNum(Add(sx_1529, ((V)((3D * k_1532))))))).S(" ").N(H477((ToNum(y_1531) - (4.4 * k_1532)))).End())), ((V)("none")), Lit(ref _sh[80], _ln[80], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
i_1526++;
}
}
return default;
}, 6, "", true), ref _ic738[356]);
SetC(YG_12, "yard", Fn((V _self1533, int _argc1534, V p_1540, V o_1541, V _a1538, V _a1539, V[] _rest1535) => {
MC[] _mc1564 = _mc;
IC[] _ic1546 = _ic;
V hz_1542 = default;
double kw_1543 = 0;
double kt_1544 = 0;
if (_self1533.IsNullish) _self1533 = GlobalV;
o_1541 = (o_1541 is var _t1545 && Truthy(_t1545) ? _t1545 : NewObj(0).V);
hz_1542 = (GetC(o_1541, "hz", ref _ic1546[357]) is var _t1547 && Truthy(_t1547) ? _t1547 : ((V)(250D)));
kw_1543 = (W_10 / 360D);
kt_1544 = H1548((ToNum(hz_1542) / 220D), 0.5, 1D);
if (!SEq(GetC(o_1541, "sky", ref _ic1546[358]), (false ? V.True : V.False))) {
Invoke(ST_32, "sky", p_1540, ((V)((-20D))), Add(hz_1542, ((V)(20D))), ((V)((W_10 * 0.6))), ((V)((ToNum(hz_1542) * 0.28))), ((V)(kt_1544)));
InvokeC(((kw_1543 > 1.5) ? Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))) : Arr(Arr(((V)(60D)), ((V)(50D)), ((V)(0.8))), Arr(((V)(270D)), ((V)(34D)), ((V)(0.7))))), "forEach", ref _mc1564[153], Fn((V _arrowThis1562, int _argc1549, V _a1551, V _a1552, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1563 = _mc;
V x_1557 = default;
V y_1559 = default;
V k_1561 = default;
{ V _t1555 = ListOf(_a1551);
{ V _t1556 = GetIdx(_t1555, 0D);
x_1557 = _t1556; }
{ V _t1558 = GetIdx(_t1555, 1D);
y_1559 = _t1558; }
{ V _t1560 = GetIdx(_t1555, 2D);
k_1561 = _t1560; }
}
return InvokeC(ST_32, "cloud", ref _mc1563[152], p_1540, x_1557, ((V)(((ToNum(y_1559) * ToNum(hz_1542)) / 250D))), ((V)((ToNum(k_1561) * Max(0.7, kt_1544)))));
}, 1, "", true));
}
if (!SEq(GetC(o_1541, "trees", ref _ic1546[359]), (false ? V.True : V.False))) {
double fy_1565 = 0;
fy_1565 = (ToNum(hz_1542) - 34D);
Call(P_34, V.Undef, p_1540, ((V)(JsStrBuf.Begin().S("M-10 ").N(H477(ToNum(hz_1542))).S("V").N(H477((ToNum(hz_1542) - (16D * kt_1544)))).S("Q").N(H477((W_10 * 0.25))).S(" ").N(H477((ToNum(hz_1542) - (28D * kt_1544)))).S(" ").N(H477((W_10 * 0.5))).S(" ").N(H477((ToNum(hz_1542) - (17D * kt_1544)))).S("T").N(H477((W_10 + 10D))).S(" ").N(H477((ToNum(hz_1542) - (16D * kt_1544)))).S("V").N(H477(ToNum(hz_1542))).S("Z").End())), ((V)("#cfe7bf")));
Invoke(ST_32, "trees", p_1540, ((V)(18D)), ((V)((W_10 + 30D))), ((V)((ToNum(hz_1542) - (12D * kt_1544)))), ((V)((50D * kt_1544))), ((V)((0.5 * kt_1544))), GetC(ST_32, "PALE", ref _ic1546[360]), ((V)(11D)));
Invoke(ST_32, "trees", p_1540, ((V)(30D)), ((V)((W_10 + 40D))), ((V)(Min((ToNum(hz_1542) - 6D), (fy_1565 + 18D)))), ((V)((62D * kt_1544))), ((V)((0.72 * kt_1544))), GetC(ST_32, "MID", ref _ic1546[361]), ((V)(3D)));
Invoke(ST_32, "trees", p_1540, ((V)(20D)), ((V)((W_10 + 40D))), ((V)(Min(ToNum(Add(hz_1542, ((V)(2D)))), (fy_1565 + 26D)))), ((V)((72D * kt_1544))), ((V)(kt_1544)), GetC(ST_32, "LIVE", ref _ic1546[362]), ((V)(5D)));
}
if (!SEq(GetC(o_1541, "fence", ref _ic1546[363]), (false ? V.True : V.False))) {
Invoke(ST_32, "fence", p_1540, ((V)((-10D))), ((V)((W_10 + 10D))), ((V)((ToNum(hz_1542) - 34D))), ((V)(36D)));
}
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[81], _ln[81], ((V)((-20D))), hz_1542, ((V)((W_10 + 40D))), ((V)(((H_11 - ToNum(hz_1542)) + 20D))), ((V)("url(#ygGrassS)"))), p_1540);
Invoke(ST_32, "lawn", p_1540, ((V)((-10D))), ((V)((W_10 + 10D))), hz_1542, ((V)(H_11)), Lit(ref _sh[82], _ln[82], GetC(o_1541, "flowers", ref _ic1546[364]), ((V)(60D))));
return default;
}, 2, "", false), ref _ic738[365]);
Call(Fn((V _self1566, int _argc1567, V _a1569, V _a1570, V _a1571, V _a1572, V[] _rest1568) => {
MC[] _mc1575 = _mc;
IC[] _ic1574 = _ic;
V st_1573 = default;
if (_self1566.IsNullish) _self1566 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1574[366]), "getElementById", ref _mc1575[154], ((V)("yg-land-css"))))) {
return default;
}
st_1573 = InvokeC(GV("document", ref _ic1574[367]), "createElement", ref _mc1575[155], ((V)("style")));
SetC(st_1573, "id", ((V)("yg-land-css")), ref _ic1574[368]);
SetC(st_1573, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")), ref _ic1574[369]);
InvokeC(GetC(GV("document", ref _ic1574[370]), "head", ref _ic1574[371]), "appendChild", ref _mc1575[156], st_1573);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1576, int _argc1577, V _a1579, V _a1580, V _a1581, V _a1582, V[] _rest1578) => {
MC[] _mc1585 = _mc;
IC[] _ic1584 = _ic;
V st_1583 = default;
if (_self1576.IsNullish) _self1576 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1584[372]), "getElementById", ref _mc1585[157], ((V)("yg-v2-css"))))) {
return default;
}
st_1583 = InvokeC(GV("document", ref _ic1584[373]), "createElement", ref _mc1585[158], ((V)("style")));
SetC(st_1583, "id", ((V)("yg-v2-css")), ref _ic1584[374]);
SetC(st_1583, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())), ref _ic1584[375]);
InvokeC(GetC(GV("document", ref _ic1584[376]), "head", ref _ic1584[377]), "appendChild", ref _mc1585[159], st_1583);
return default;
}, 0, "css", false), V.Undef);
pid_36 = 0D;
SetC(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))), ref _ic738[378]);
thumb_40 = Fn((V _arrowThis1593, int _argc1586, V c_1592, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
MC[] _mc1597 = _mc;
IC[] _ic1596 = _ic;
V R_1594 = default;
V s_1595 = default;
R_1594 = GetC(GV("window", ref _ic1596[379]), "SquishSquad", ref _ic1596[380]);
s_1595 = InvokeC(R_1594, "src", ref _mc1597[160], GetC(c_1592, "id", ref _ic1596[381]));
return ((GetC(GV("window", ref _ic1596[382]), "SQ_THUMBS", ref _ic1596[383]) is var _t1598 && !Truthy(_t1598) ? _t1598 : GetK(GetC(GV("window", ref _ic1596[384]), "SQ_THUMBS", ref _ic1596[385]), s_1595)) is var _t1599 && Truthy(_t1599) ? _t1599 : s_1595);
return default;
}, 1, "", true);
SetC(YG_12, "mount", Fn((V _self1600, int _argc1601, V el_1607, V _a1604, V _a1605, V _a1606, V[] _rest1602) => {
MC[] _mc1750 = _mc;
IC[] _ic1723 = _ic;
V root_1608 = default;
V app_1609 = default;
V stop_1610 = default;
V hubC_1611 = default;
V frame_1612 = default;
V hubEl_1613 = default;
V drawHub_1614 = default;
if (_self1600.IsNullish) _self1600 = GlobalV;
drawHub_1614 = Fn((V _self1615, int _argc1616, V _a1618, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
MC[] _mc1630 = _mc;
IC[] _ic1631 = _ic;
V pc_1622 = default;
V head_1623 = default;
V mute_1624 = default;
V me_1625 = default;
V meSt_1626 = default;
V meTx_1627 = default;
V strip_1628 = default;
V grid_1629 = default;
if (_self1615.IsNullish) _self1615 = GlobalV;
if (Truthy(hubC_1611)) {
InvokeC(hubC_1611, "destroy", ref _mc1630[161]);
hubC_1611 = V.Null;
}
SetC(hubEl_1613, "innerHTML", ((V)("")), ref _ic1631[386]);
pc_1622 = Call(playerC_39, V.Undef);
head_1623 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[83], _ln[83], ((V)("yg-hhead"))), hubEl_1613);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[84], _ln[84], ((V)("yg-htitle"))), head_1623, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[85], _ln[85], ((V)("yg-hsub"))), head_1623, ((V)("Play with the games in your backyard")));
mute_1624 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[86], _ln[86], ((V)("yg-mute")), ((V)("Sound on or off")), Fn((V _arrowThis1638, int _argc1632, V _a1634, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
MC[] _mc1640 = _mc;
IC[] _ic1639 = _ic;
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic1639[387]), "setItem", ref _mc1640[162], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1641) {
V e_1642 = default;
e_1642 = Caught(_ex1641);

}
SetC(mute_1624, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))), ref _ic1639[388]);
return default;
}, 0, "onclick", true)), head_1623, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1625 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[87], _ln[87], ((V)("yg-me"))), hubEl_1613);
meSt_1626 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[88], _ln[88], ((V)("yg-me-st"))), me_1625);
meTx_1627 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[89], _ln[89], ((V)("yg-me-tx"))), me_1625);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[90], _ln[90], ((V)("yg-me-k"))), meTx_1627, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[91], _ln[91], ((V)("yg-me-n"))), meTx_1627, (Truthy(pc_1622) ? GetC(pc_1622, "name", ref _ic1631[389]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[92], _ln[92], ((V)("yg-me-h"))), meTx_1627, ((V)("Pick anyone below")));
if (Truthy(pc_1622)) {
hubC_1611 = InvokeC(YG_12, "creature", ref _mc1630[163], meSt_1626, GetC(pc_1622, "key", ref _ic1631[390]), Lit(ref _sh[93], _ln[93], ((V)((W_10 / 2D))), ((V)((H_11 * 0.92))), ((V)((H_11 * 0.95))), ((V)(1D))));
OpSetC(GetC(GetC(hubC_1611, "host", ref _ic1631[391]), "style", ref _ic1631[392]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")), ref _ic1631[393]);
InvokeC(hubC_1611, "play", ref _mc1630[164], ((V)("happy")));
Call(GV("setTimeout", ref _ic1631[394]), V.Undef, Fn((V _arrowThis1658, int _argc1652, V _a1654, V _a1655, V _a1656, V _a1657, V[] _rest1653) => {
MC[] _mc1659 = _mc;
return (hubC_1611 is var _t1660 && !Truthy(_t1660) ? _t1660 : InvokeC(hubC_1611, "play", ref _mc1659[166], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1628 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[94], _ln[94], ((V)("yg-strip")), ((V)("list"))), hubEl_1613);
InvokeC(Call(roster_38, V.Undef), "forEach", ref _mc1630[168], Fn((V _arrowThis1668, int _argc1661, V c_1667, V _a1664, V _a1665, V _a1666, V[] _rest1662) => {
IC[] _ic1670 = _ic;
V b_1669 = default;
b_1669 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[95], _ln[95], ((V)(string.Concat("yg-pick", (Truthy((pc_1622 is var _t1671 && !Truthy(_t1671) ? _t1671 : (SEq(GetC(c_1667, "id", ref _ic1670[395]), GetC(pc_1622, "id", ref _ic1670[396])) ? V.True : V.False))) ? " on" : "")))), GetC(c_1667, "name", ref _ic1670[397]), GetC(c_1667, "name", ref _ic1670[398]), ((V)("listitem")), Fn((V _arrowThis1678, int _argc1672, V _a1674, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
MC[] _mc1680 = _mc;
IC[] _ic1679 = _ic;
SetC(SAVE_23, "player", GetC(c_1667, "id", ref _ic1679[399]), ref _ic1679[400]);
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _mc1680[167]);
Call(drawHub_1614, V.Undef);
return default;
}, 0, "onclick", true)), strip_1628);
Call(D_14, V.Undef, ((V)("img")), Lit(ref _sh[96], _ln[96], Call(thumb_40, V.Undef, c_1667), ((V)("")), ((V)("lazy"))), b_1669);
return default;
}, 1, "", true));
Call(GV("setTimeout", ref _ic1631[409]), V.Undef, Fn((V _arrowThis1697, int _argc1691, V _a1693, V _a1694, V _a1695, V _a1696, V[] _rest1692) => {
MC[] _mc1698 = _mc;
IC[] _ic1699 = _ic;
V on_1688 = default;
on_1688 = InvokeC(strip_1628, "querySelector", ref _mc1698[170], ((V)(".on")));
if (Truthy(on_1688)) {
SetC(strip_1628, "scrollLeft", ((V)(((ToNum(GetC(on_1688, "offsetLeft", ref _ic1699[405])) - (ToNum(GetC(strip_1628, "clientWidth", ref _ic1699[406])) / 2D)) + (ToNum(GetC(on_1688, "offsetWidth", ref _ic1699[407])) / 2D)))), ref _ic1699[408]);
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1629 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[97], _ln[97], ((V)("yg-grid"))), hubEl_1613);
InvokeC(GetC(YG_12, "GAMES", ref _ic1631[423]), "forEach", ref _mc1630[174], Fn((V _arrowThis1707, int _argc1700, V G_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
MC[] _mc1722 = _mc;
IC[] _ic1710 = _ic;
V b_1708 = default;
V ic_1709 = default;
b_1708 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[98], _ln[98], ((V)("yg-gcard")), ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1706, "color", ref _ic1710[410]) is var _t1711 && Truthy(_t1711) ? _t1711 : ((V)("#ff8a3d")))).End())), Fn((V _arrowThis1718, int _argc1712, V _a1714, V _a1715, V _a1716, V _a1717, V[] _rest1713) => {
MC[] _mc1719 = _mc;
InvokeC(SFX_30, "pop", ref _mc1719[171]);
InvokeC(app_1609, "play", ref _mc1719[172], G_1706);
return default;
}, 0, "onclick", true)), grid_1629);
ic_1709 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[99], _ln[99], ((V)("yg-gic"))), b_1708);
SetC(ic_1709, "innerHTML", (GetC(G_1706, "icon", ref _ic1710[411]) is var _t1720 && Truthy(_t1720) ? _t1720 : ((V)(""))), ref _ic1710[412]);
if (Truthy((GetC(ic_1709, "firstChild", ref _ic1710[413]) is var _t1721 && !Truthy(_t1721) ? _t1721 : GetC(GetC(ic_1709, "firstChild", ref _ic1710[414]), "setAttribute", ref _ic1710[415])))) {
InvokeC(GetC(ic_1709, "firstChild", ref _ic1710[416]), "setAttribute", ref _mc1722[173], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[100], _ln[100], ((V)("yg-gname"))), b_1708, GetC(G_1706, "name", ref _ic1710[417]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[101], _ln[101], ((V)("yg-gitem"))), b_1708, GetC(G_1706, "item", ref _ic1710[418]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[102], _ln[102], ((V)("yg-gbest"))), b_1708, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic1710[421]), GetC(G_1706, "id", ref _ic1710[422]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic1710[419]), GetC(G_1706, "id", ref _ic1710[420]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[103], _ln[103], ((V)("yg-foot"))), hubEl_1613, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
SetC(el_1607, "innerHTML", ((V)("")), ref _ic1723[424]);
root_1608 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[104], _ln[104], ((V)("yg-root"))), el_1607);
app_1609 = Lit(ref _sh[105], _ln[105], root_1608);
stop_1610 = V.Null;
hubC_1611 = V.Null;
frame_1612 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[106], _ln[106], ((V)("yg-frame"))), root_1608);
SetC(app_1609, "frame", frame_1612, ref _ic1723[425]);
SetC(app_1609, "stage", Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[107], _ln[107], ((V)("yg-stage"))), frame_1612), ref _ic1723[426]);
hubEl_1613 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[108], _ln[108], ((V)("yg-hubwrap"))), frame_1612);
SetC(app_1609, "hub", Fn((V _arrowThis1730, int _argc1724, V _a1726, V _a1727, V _a1728, V _a1729, V[] _rest1725) => {
MC[] _mc1732 = _mc;
IC[] _ic1731 = _ic;
if (Truthy(stop_1610)) {
Call(stop_1610, V.Undef);
stop_1610 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
SetC(YG_12, "W", ((V)(W_10)), ref _ic1731[427]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic1731[428]);
InvokeC(GetC(frame_1612, "classList", ref _ic1731[429]), "remove", ref _mc1732[175], ((V)("yg-port")));
SetC(GetC(app_1609, "stage", ref _ic1731[430]), "innerHTML", ((V)("")), ref _ic1731[431]);
SetC(GetC(GetC(app_1609, "stage", ref _ic1731[432]), "style", ref _ic1731[433]), "display", ((V)("none")), ref _ic1731[434]);
SetC(GetC(hubEl_1613, "style", ref _ic1731[435]), "display", ((V)("")), ref _ic1731[436]);
Call(drawHub_1614, V.Undef);
return default;
}, 0, "", true), ref _ic1723[437]);
SetC(app_1609, "play", Fn((V _arrowThis1740, int _argc1733, V G_1739, V _a1736, V _a1737, V _a1738, V[] _rest1734) => {
MC[] _mc1741 = _mc;
IC[] _ic1742 = _ic;
if (Truthy(stop_1610)) {
Call(stop_1610, V.Undef);
stop_1610 = V.Null;
}
if (Truthy(hubC_1611)) {
InvokeC(hubC_1611, "destroy", ref _mc1741[176]);
hubC_1611 = V.Null;
}
InvokeC(GetC(frame_1612, "classList", ref _ic1742[439]), "toggle", ref _mc1741[177], ((V)("yg-port")), (!(Truthy(GetC(G_1739, "land", ref _ic1742[438]))) ? V.True : V.False));
SetC(GetC(hubEl_1613, "style", ref _ic1742[440]), "display", ((V)("none")), ref _ic1742[441]);
SetC(GetC(GetC(app_1609, "stage", ref _ic1742[442]), "style", ref _ic1742[443]), "display", ((V)("")), ref _ic1742[444]);
stop_1610 = Call(run_37, V.Undef, app_1609, G_1739);
return default;
}, 1, "", true), ref _ic1723[445]);
SetC(YG_12, "_hub", Fn((V _arrowThis1749, int _argc1743, V _a1745, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
if (!(Truthy(stop_1610))) {
Call(drawHub_1614, V.Undef);
}
return default;
}, 0, "", true), ref _ic1723[446]);
SetC(YG_12, "_app", app_1609, ref _ic1723[447]);
InvokeC(app_1609, "hub", ref _mc1750[178]);
return app_1609;
return default;
}, 1, "", false), ref _ic738[448]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
