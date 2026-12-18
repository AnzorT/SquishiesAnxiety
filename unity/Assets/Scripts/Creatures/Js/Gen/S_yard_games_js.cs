// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H517(double v_518) { return (Round((v_518 * 100D)) / 100D); }
        // cl (yard-games.js:21), called directly
        static double H1583(double v_837, double a_838, double b_839) { return ((v_837 < a_838) ? a_838 : ((v_837 > b_839) ? b_839 : v_837)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(451);
_mc = NewMC(182);
_sh = new Shape[107];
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
new string[] { "cls", "style" },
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
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "flowers", "bits", "blades" },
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
MC[] _mc956 = _mc;
IC[] _ic778 = _ic;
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
MC[] _mc324 = _mc;
IC[] _ic323 = _ic;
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
V hearts_136 = default;
V coinsOf_137 = default;
V showCoins_138 = default;
V ctx_139 = default;
V results_140 = default;
V opts_141 = default;
V intro_142 = default;
V start_143 = default;
V loop_144 = default;
V pt_145 = default;
V up_146 = default;
V key_147 = default;
if (_self99.IsNullish) _self99 = GlobalV;
results_140 = Fn((V _self148, int _argc149, V extra_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc172 = _mc;
IC[] _ic161 = _ic;
V best_156 = default;
V nb_157 = default;
V st_158 = default;
V card_159 = default;
V row_160 = default;
if (_self148.IsNullish) _self148 = GlobalV;
if (!(Truthy(alive_126))) {
return default;
}
best_156 = (GetK(GetC(SAVE_23, "best", ref _ic161[20]), GetC(G_107, "id", ref _ic161[21])) is var _t162 && Truthy(_t162) ? _t162 : ((V)(0D)));
nb_157 = (Gt(score_128, best_156) ? V.True : V.False);
if (Truthy(nb_157)) {
SetK(GetC(SAVE_23, "best", ref _ic161[22]), GetC(G_107, "id", ref _ic161[23]), score_128);
}
SetK(GetC(SAVE_23, "plays", ref _ic161[26]), GetC(G_107, "id", ref _ic161[27]), Add((GetK(GetC(SAVE_23, "plays", ref _ic161[24]), GetC(G_107, "id", ref _ic161[25])) is var _t163 && Truthy(_t163) ? _t163 : ((V)(0D))), ((V)(1D))));
Call(save_24, V.Undef);
st_158 = (Truthy(GetC(G_107, "stars", ref _ic161[29])) ? GetLen(InvokeC(GetC(G_107, "stars", ref _ic161[28]), "filter", ref _mc172[21], Fn((V _arrowThis171, int _argc164, V v_170, V _a167, V _a168, V _a169, V[] _rest165) => {
return (Ge(score_128, v_170) ? V.True : V.False);
}, 1, "", true))) : ((V)(0D)));
if (Truthy((nb_157 is var _t173 && Truthy(_t173) ? _t173 : (GeN(st_158, 2D) ? V.True : V.False)))) {
InvokeC(SFX_30, "win", ref _mc172[22]);
}
SetC(ov_117, "innerHTML", ((V)("")), ref _ic161[30]);
SetC(ov_117, "className", ((V)("yg-ov yg-show")), ref _ic161[31]);
card_159 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[0], _ln[0], ((V)("yg-card yg-res"))), ov_117);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[1], _ln[1], ((V)("yg-res-t"))), card_159, (GetC(extra_155, "title", ref _ic161[32]) is var _t174 && Truthy(_t174) ? _t174 : ((V)((GeN(st_158, 3D) ? "Amazing!" : (SEqN(st_158, 2D) ? "Great job!" : (SEqN(st_158, 1D) ? "Nice!" : "Good try!")))))));
if (Truthy(GetC(G_107, "stars", ref _ic161[33]))) {
V sr_175 = default;
sr_175 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[2], _ln[2], ((V)("yg-stars"))), card_159);
{
double i_176 = 0;
i_176 = 0D;
while (true) {
if (!((i_176 < 3D))) break;
Call(D_14, V.Undef, ((V)("span")), Lit(ref _sh[3], _ln[3], ((V)(string.Concat("yg-star", (Lt(((V)(i_176)), st_158) ? " on" : "")))), ((V)(JsStrBuf.Begin().S("animation-delay:").N(((i_176 * 0.15) + 0.1)).S("s").End()))), sr_175, ((V)("\u2605")));
i_176++;
}
}
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[4], _ln[4], ((V)("yg-res-score"))), card_159, ((V)(ToStrS(score_128))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[5], _ln[5], ((V)("yg-res-sub"))), card_159, ((V)(string.Concat((Truthy(GetC(extra_155, "sub", ref _ic161[35])) ? JsStrBuf.Begin().V(GetC(extra_155, "sub", ref _ic161[34])).S(" \u00b7 ").End() : ""), (Truthy(nb_157) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_156).End())))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[6], _ln[6], ((V)("yg-res-coins"))), card_159, ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((ToNum(score_128) * ToNum((GetC(G_107, "coinK", ref _ic161[36]) is var _t178 && Truthy(_t178) ? _t178 : ((V)(1D)))))))).S(" coins (preview)").End())));
row_160 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[7], _ln[7], ((V)("yg-row"))), card_159);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[8], _ln[8], ((V)("yg-btn yg-ghost")), Fn((V _arrowThis185, int _argc179, V _a181, V _a182, V _a183, V _a184, V[] _rest180) => {
MC[] _mc186 = _mc;
return InvokeC(app_106, "hub", ref _mc186[23]);
}, 0, "onclick", true)), row_160, ((V)((Truthy(GetC(GV("window", ref _ic161[37]), "SquishApp", ref _ic161[38])) ? "Yard games" : "Yard"))));
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[9], _ln[9], ((V)("yg-btn")), Fn((V _arrowThis193, int _argc187, V _a189, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc194 = _mc;
return InvokeC(app_106, "play", ref _mc194[24], G_107);
}, 0, "onclick", true)), row_160, ((V)("Play again")));
if (Truthy((GetC(GV("window", ref _ic161[39]), "SquishApp", ref _ic161[40]) is var _t195 && !Truthy(_t195) ? _t195 : GetC(GetC(GV("window", ref _ic161[41]), "SquishApp", ref _ic161[42]), "yardPopup", ref _ic161[43])))) {
try {
InvokeC(GetC(GV("window", ref _ic161[44]), "SquishApp", ref _ic161[45]), "yardPopup", ref _mc172[25], card_159, ((V)("result")), st_158);
} catch (System.Exception _ex196) {
V e_197 = default;
e_197 = Caught(_ex196);
InvokeC(GV("console", ref _ic161[46]), "warn", ref _mc172[26], ((V)("[yard popup]")), e_197);
}
}
if (Truthy((inst_132 is var _t198 && !Truthy(_t198) ? _t198 : GetC(inst_132, "celebrate", ref _ic161[47])))) {
try {
InvokeC(inst_132, "celebrate", ref _mc172[27], st_158);
} catch (System.Exception _ex199) {
V e_200 = default;
e_200 = Caught(_ex199);

}
}
return default;
}, 1, "results", false);
opts_141 = Fn((V _self201, int _argc202, V card_208, V _a205, V _a206, V _a207, V[] _rest203) => {
MC[] _mc241 = _mc;
IC[] _ic210 = _ic;
V op_209 = default;
if (_self201.IsNullish) _self201 = GlobalV;
if (!(Truthy(GetC(G_107, "options", ref _ic210[48])))) {
return default;
}
op_209 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[10], _ln[10], ((V)("yg-opts"))), card_208);
InvokeC(GetC(G_107, "options", ref _ic210[61]), "forEach", ref _mc241[32], Fn((V _arrowThis218, int _argc211, V o2_217, V _a214, V _a215, V _a216, V[] _rest212) => {
IC[] _ic220 = _ic;
V b_219 = default;
b_219 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[11], _ln[11], ((V)(string.Concat("yg-opt", ((SEq(GetC(G_107, "_opt", ref _ic220[49]), GetC(o2_217, "id", ref _ic220[50])) || (!(Truthy(GetC(G_107, "_opt", ref _ic220[51]))) && SEq(o2_217, GetI(GetC(G_107, "options", ref _ic220[52]), 0)))) ? " on" : "")))), Fn((V _arrowThis227, int _argc221, V _a223, V _a224, V _a225, V _a226, V[] _rest222) => {
MC[] _mc239 = _mc;
IC[] _ic228 = _ic;
SetC(G_107, "_opt", GetC(o2_217, "id", ref _ic228[53]), ref _ic228[54]);
InvokeC(new ArrBuilder().Spread(GetC(op_209, "children", ref _ic228[56])).V, "forEach", ref _mc239[29], Fn((V _arrowThis236, int _argc229, V x_235, V _a232, V _a233, V _a234, V[] _rest230) => {
MC[] _mc238 = _mc;
IC[] _ic237 = _ic;
return InvokeC(GetC(x_235, "classList", ref _ic237[55]), "remove", ref _mc238[28], ((V)("on")));
}, 1, "", true));
InvokeC(GetC(b_219, "classList", ref _ic228[57]), "add", ref _mc239[30], ((V)("on")));
if (Truthy((inst_132 is var _t240 && !Truthy(_t240) ? _t240 : GetC(inst_132, "option", ref _ic228[58])))) {
InvokeC(inst_132, "option", ref _mc239[31], GetC(o2_217, "id", ref _ic228[59]));
}
return default;
}, 0, "onclick", true)), op_209, GetC(o2_217, "label", ref _ic220[60]));
return default;
}, 1, "", true));
return default;
}, 1, "opts", false);
intro_142 = Fn((V _self242, int _argc243, V _a245, V _a246, V _a247, V _a248, V[] _rest244) => {
MC[] _mc258 = _mc;
IC[] _ic254 = _ic;
V PO_249 = default;
V art_250 = default;
V card_251 = default;
V ic_252 = default;
V ul_253 = default;
if (_self242.IsNullish) _self242 = GlobalV;
SetC(ov_117, "innerHTML", ((V)("")), ref _ic254[62]);
PO_249 = (GetC(YG_12, "POSTER", ref _ic254[63]) is var _t255 && !Truthy(_t255) ? _t255 : GetK(GetC(YG_12, "POSTER", ref _ic254[64]), GetC(G_107, "id", ref _ic254[65])));
art_250 = ((V)(""));
if (Truthy(PO_249)) {
try {
art_250 = Call(PO_249, V.Undef, ((V)(JsStrBuf.Begin().S("ygp").N(++pid_36).S("_").End())), Lit(ref _sh[12], _ln[12], Call(thumb_40, V.Undef, pl_109), GetC(pl_109, "name", ref _ic254[66])));
} catch (System.Exception _ex256) {
V e_257 = default;
e_257 = Caught(_ex256);
InvokeC(GV("console", ref _ic254[68]), "warn", ref _mc258[33], ((V)("YardGames poster")), GetC(G_107, "id", ref _ic254[67]), e_257);
}
}
if (Truthy(art_250)) {
V artEl_259 = default;
V sh_260 = default;
V ul_261 = default;
SetC(ov_117, "className", ((V)("yg-ov yg-show yg-intro")), ref _ic254[69]);
InvokeC(GetC(ov_117, "style", ref _ic254[71]), "setProperty", ref _mc258[34], ((V)("--gc")), (GetC(G_107, "color", ref _ic254[70]) is var _t262 && Truthy(_t262) ? _t262 : ((V)("#ff8a3d"))));
InvokeC(GetC(GetC(app_106, "root", ref _ic254[72]), "classList", ref _ic254[73]), "add", ref _mc258[35], ((V)("yg-introing")));
artEl_259 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[13], _ln[13], ((V)("yg-iart"))), ov_117);
SetC(artEl_259, "innerHTML", art_250, ref _ic254[74]);
if (Truthy(GetC(YG_12, "posterRig", ref _ic254[75]))) {
try {
InvokeC(YG_12, "posterRig", ref _mc258[36], artEl_259, GetC(pl_109, "key", ref _ic254[76]), Lit(ref _sh[14], _ln[14], (inst_132 is var _t263 && !Truthy(_t263) ? _t263 : GetC(inst_132, "oppKey", ref _ic254[77]))));
} catch (System.Exception _ex264) {
V e_265 = default;
e_265 = Caught(_ex264);
InvokeC(GV("console", ref _ic254[78]), "warn", ref _mc258[37], ((V)("YardGames poster rig")), e_265);
}
}
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[15], _ln[15], ((V)("yg-iback")), ((V)("Back to the yard")), Fn((V _arrowThis272, int _argc266, V _a268, V _a269, V _a270, V _a271, V[] _rest267) => {
MC[] _mc273 = _mc;
return InvokeC(app_106, "hub", ref _mc273[38]);
}, 0, "onclick", true)), ov_117, ((V)("\u2039")));
sh_260 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[16], _ln[16], ((V)("yg-isheet")), ((V)("dialog")), GetC(G_107, "name", ref _ic254[79])), ov_117);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[17], _ln[17], ((V)("yg-ihead"))), sh_260, ((V)("How to play")));
ul_261 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[18], _ln[18], ((V)("yg-how"))), sh_260);
InvokeC((GetC(G_107, "how", ref _ic254[80]) is var _t282 && Truthy(_t282) ? _t282 : Arr()), "forEach", ref _mc258[39], Fn((V _arrowThis281, int _argc274, V t_280, V _a277, V _a278, V _a279, V[] _rest275) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_261, t_280);
}, 1, "", true));
Call(opts_141, V.Undef, sh_260);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[19], _ln[19], ((V)("yg-btn yg-go")), Fn((V _arrowThis289, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc291 = _mc;
IC[] _ic290 = _ic;
Call(ac_27, V.Undef);
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic290[81]);
InvokeC(GetC(GetC(app_106, "root", ref _ic290[82]), "classList", ref _ic290[83]), "remove", ref _mc291[40], ((V)("yg-introing")));
Call(start_143, V.Undef);
return default;
}, 0, "onclick", true)), sh_260, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[20], _ln[20], ((V)("yg-best"))), sh_260, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic254[86]), GetC(G_107, "id", ref _ic254[87]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic254[84]), GetC(G_107, "id", ref _ic254[85]))).End() : "No best yet"))));
if (Truthy((GetC(GV("window", ref _ic254[88]), "SquishApp", ref _ic254[89]) is var _t292 && !Truthy(_t292) ? _t292 : GetC(GetC(GV("window", ref _ic254[90]), "SquishApp", ref _ic254[91]), "yardPopup", ref _ic254[92])))) {
try {
InvokeC(GetC(GV("window", ref _ic254[93]), "SquishApp", ref _ic254[94]), "yardPopup", ref _mc258[41], sh_260, ((V)("intro")));
} catch (System.Exception _ex293) {
V e_294 = default;
e_294 = Caught(_ex293);
InvokeC(GV("console", ref _ic254[95]), "warn", ref _mc258[42], ((V)("[yard popup]")), e_294);
}
}
return default;
}
SetC(ov_117, "className", ((V)("yg-ov yg-show")), ref _ic254[96]);
card_251 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[21], _ln[21], ((V)("yg-card"))), ov_117);
ic_252 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[22], _ln[22], ((V)("yg-ic"))), card_251);
SetC(ic_252, "innerHTML", (GetC(G_107, "icon", ref _ic254[97]) is var _t295 && Truthy(_t295) ? _t295 : ((V)(""))), ref _ic254[98]);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[23], _ln[23], ((V)("yg-card-t"))), card_251, GetC(G_107, "name", ref _ic254[99]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[24], _ln[24], ((V)("yg-card-s"))), card_251, ((V)(JsStrBuf.Begin().S("Yard: ").V(GetC(G_107, "item", ref _ic254[100])).End())));
ul_253 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[25], _ln[25], ((V)("yg-how"))), card_251);
InvokeC((GetC(G_107, "how", ref _ic254[101]) is var _t304 && Truthy(_t304) ? _t304 : Arr()), "forEach", ref _mc258[43], Fn((V _arrowThis303, int _argc296, V t_302, V _a299, V _a300, V _a301, V[] _rest297) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_253, t_302);
}, 1, "", true));
Call(opts_141, V.Undef, card_251);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[26], _ln[26], ((V)("yg-btn yg-go")), Fn((V _arrowThis311, int _argc305, V _a307, V _a308, V _a309, V _a310, V[] _rest306) => {
IC[] _ic312 = _ic;
Call(ac_27, V.Undef);
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic312[102]);
Call(start_143, V.Undef);
return default;
}, 0, "onclick", true)), card_251, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("yg-best"))), card_251, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic254[105]), GetC(G_107, "id", ref _ic254[106]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic254[103]), GetC(G_107, "id", ref _ic254[104]))).End() : "No best yet"))));
return default;
}, 0, "intro", false);
start_143 = Fn((V _self313, int _argc314, V _a316, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc322 = _mc;
IC[] _ic320 = _ic;
if (_self313.IsNullish) _self313 = GlobalV;
playing_127 = (true ? V.True : V.False);
ended_135 = (false ? V.True : V.False);
score_128 = ((V)(0D));
SetC(scP_122, "textContent", ((V)("0")), ref _ic320[107]);
left_129 = (GetC(G_107, "dur", ref _ic320[108]) is var _t321 && Truthy(_t321) ? _t321 : ((V)(0D)));
Invoke(ctx_139, "toast", ((V)("Go!")), ((V)((W_10 / 2D))), ((V)((H_11 * 0.42))), ((V)("#ffffff")), (true ? V.True : V.False));
InvokeC(SFX_30, "pop", ref _mc322[44]);
if (Truthy(GetC(inst_132, "start", ref _ic320[109]))) {
InvokeC(inst_132, "start", ref _mc322[45]);
}
return default;
}, 0, "start", false);
W_10 = (Truthy(GetC(G_107, "land", ref _ic323[110])) ? 780D : 360D);
H_11 = (Truthy(GetC(G_107, "land", ref _ic323[111])) ? 360D : 640D);
SetC(YG_12, "W", ((V)(W_10)), ref _ic323[112]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic323[113]);
R_108 = GetC(GV("window", ref _ic323[114]), "SquishSquad", ref _ic323[115]);
pl_109 = Call(playerC_39, V.Undef);
stageWrap_110 = GetC(app_106, "stage", ref _ic323[116]);
now0_111 = InvokeC(GV("performance", ref _ic323[117]), "now", ref _mc324[46]);
SetC(stageWrap_110, "innerHTML", ((V)("")), ref _ic323[118]);
InvokeC(GetC(GetC(app_106, "root", ref _ic323[119]), "classList", ref _ic323[120]), "add", ref _mc324[47], ((V)("yg-playing")));
bg_112 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_110);
Call(defs_31, V.Undef, bg_112);
crL_113 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("yg-layer yg-crl"))), stageWrap_110);
fg_114 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_110);
hud_115 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("yg-hud"))), stageWrap_110);
inp_116 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("yg-input"))), stageWrap_110);
ov_117 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("yg-ov"))), stageWrap_110);
top_118 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[34], _ln[34], ((V)("yg-top"))), hud_115);
back_119 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[35], _ln[35], ((V)("yg-back")), ((V)("Back to the yard"))), top_118, ((V)("\u2039")));
ttl_120 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[36], _ln[36], ((V)("yg-ttl"))), top_118, GetC(G_107, "name", ref _ic323[121]));
pills_121 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[37], _ln[37], ((V)("yg-pills"))), top_118);
scP_122 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[38], _ln[38], ((V)("yg-pill yg-score")), ((V)((Truthy(GetC(G_107, "noScore", ref _ic323[122])) ? "display:none" : "")))), pills_121, ((V)("0")));
tmP_123 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[39], _ln[39], ((V)("yg-pill yg-time"))), pills_121, ((V)("")));
hint_124 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("yg-hint"))), hud_115, (GetC(G_107, "hint", ref _ic323[123]) is var _t325 && Truthy(_t325) ? _t325 : ((V)(""))));
toastL_125 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("yg-toasts"))), stageWrap_110);
alive_126 = (true ? V.True : V.False);
playing_127 = (false ? V.True : V.False);
score_128 = ((V)(0D));
left_129 = (GetC(G_107, "dur", ref _ic323[124]) is var _t326 && Truthy(_t326) ? _t326 : ((V)(0D)));
raf_130 = ((V)(0D));
last_131 = ((V)(0D));
inst_132 = V.Null;
parts_133 = Arr();
creatures_134 = Arr();
ended_135 = (false ? V.True : V.False);
hearts_136 = V.Null;
coinsOf_137 = Fn((V _arrowThis334, int _argc327, V s_333, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic335 = _ic;
return ((V)(Round((ToNum(s_333) * ToNum((GetC(G_107, "coinK", ref _ic335[125]) is var _t336 && Truthy(_t336) ? _t336 : ((V)(1D))))))));
}, 1, "", true);
showCoins_138 = Fn((V _arrowThis343, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc346 = _mc;
IC[] _ic345 = _ic;
V c_344 = default;
c_344 = ((V)(ToStrS(Call(coinsOf_137, V.Undef, score_128))));
if (!SEq(GetC(scP_122, "textContent", ref _ic345[126]), c_344)) {
SetC(scP_122, "textContent", c_344, ref _ic345[127]);
InvokeC(GetC(scP_122, "classList", ref _ic345[128]), "remove", ref _mc346[48], ((V)("yg-bump")));
_ = GetC(scP_122, "offsetWidth", ref _ic345[129]);
InvokeC(GetC(scP_122, "classList", ref _ic345[130]), "add", ref _mc346[49], ((V)("yg-bump")));
}
return default;
}, 0, "", true);
ctx_139 = NewObj(29).Put("W", ((V)(W_10))).Put("H", ((V)(H_11))).Put("bg", bg_112).Put("fg", fg_114).Put("crl", crL_113).Put("G", G_107).Put("S", S_13).Put("D", D_14).Put("YG", YG_12).Put("SFX", SFX_30).Put("playerKey", GetC(pl_109, "key", ref _ic323[131])).Put("playerName", GetC(pl_109, "name", ref _ic323[132])).Put("creature", Fn((V _self347, int _argc348, V key_354, V o_355, V _a352, V _a353, V[] _rest349) => {
MC[] _mc357 = _mc;
V c_356 = default;
if (_self347.IsNullish) _self347 = GlobalV;
c_356 = InvokeC(YG_12, "creature", ref _mc357[50], crL_113, key_354, o_355);
PushC(creatures_134, ref _mc357[51], c_356);
return c_356;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self358, int _argc359, V n_365, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc387 = _mc;
IC[] _ic390 = _ic;
V pool_366 = default;
V @out_367 = default;
if (_self358.IsNullish) _self358 = GlobalV;
pool_366 = InvokeC(InvokeC(Call(roster_38, V.Undef), "map", ref _mc387[52], Fn((V _arrowThis385, int _argc378, V c_384, V _a381, V _a382, V _a383, V[] _rest379) => {
IC[] _ic386 = _ic;
return GetC(c_384, "key", ref _ic386[134]);
}, 1, "", true)), "filter", ref _mc387[53], Fn((V _arrowThis375, int _argc368, V k_374, V _a371, V _a372, V _a373, V[] _rest369) => {
IC[] _ic376 = _ic;
return (k_374 is var _t377 && !Truthy(_t377) ? _t377 : (!SEq(k_374, GetC(pl_109, "key", ref _ic376[133])) ? V.True : V.False));
}, 1, "", true));
@out_367 = Arr();
while (Truthy(((Lt(GetLen(@out_367), (n_365 is var _t388 && Truthy(_t388) ? _t388 : ((V)(1D)))) ? V.True : V.False) is var _t389 && !Truthy(_t389) ? _t389 : GetLen(pool_366)))) {
PushC(@out_367, ref _mc387[56], GetI(InvokeC(pool_366, "splice", ref _mc387[55], ((V)(System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic390[135]), "random", ref _mc387[54])) * ToNum(GetLen(pool_366)))))), ((V)(1D))), 0));
}
return (Truthy(n_365) ? @out_367 : GetI(@out_367, 0));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self391, int _argc392, V key_398, V _a395, V _a396, V _a397, V[] _rest393) => {
MC[] _mc411 = _mc;
IC[] _ic410 = _ic;
V c_399 = default;
if (_self391.IsNullish) _self391 = GlobalV;
c_399 = (R_108 is var _t412 && !Truthy(_t412) ? _t412 : InvokeC(GetC(R_108, "ROSTER", ref _ic410[137]), "find", ref _mc411[57], Fn((V _arrowThis407, int _argc400, V x_406, V _a403, V _a404, V _a405, V[] _rest401) => {
IC[] _ic408 = _ic;
return (x_406 is var _t409 && !Truthy(_t409) ? _t409 : (SEq(GetC(x_406, "key", ref _ic408[136]), key_398) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_399) ? GetC(c_399, "name", ref _ic410[138]) : key_398);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self413, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
if (_self413.IsNullish) _self413 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("add", Fn((V _self420, int _argc421, V n_427, V x_428, V y_429, V txt_430, V[] _rest422) => {
MC[] _mc432 = _mc;
V col_431 = default;
if (_self420.IsNullish) _self420 = GlobalV;
col_431 = (_argc421 > 4 ? _rest422[0] : V.Undef);
score_128 = ((V)(Max(0D, ToNum(Add(score_128, n_427)))));
Call(showCoins_138, V.Undef);
if (Truthy(txt_430)) {
InvokeC(ctx_139, "toast", ref _mc432[58], txt_430, x_428, y_429, col_431);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self433, int _argc434, V n_440, V _a437, V _a438, V _a439, V[] _rest435) => {
if (_self433.IsNullish) _self433 = GlobalV;
score_128 = n_440;
Call(showCoins_138, V.Undef);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self441, int _argc442, V s_448, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc451 = _mc;
IC[] _ic449 = _ic;
if (_self441.IsNullish) _self441 = GlobalV;
if (Truthy((GetC(G_107, "dur", ref _ic449[139]) is var _t450 && !Truthy(_t450) ? _t450 : playing_127))) {
left_129 = Add(left_129, s_448);
InvokeC(GetC(tmP_123, "classList", ref _ic449[140]), "remove", ref _mc451[59], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self452, int _argc453, V txt_459, V icon_460, V _a457, V _a458, V[] _rest454) => {
MC[] _mc463 = _mc;
IC[] _ic461 = _ic;
if (_self452.IsNullish) _self452 = GlobalV;
SetC(tmP_123, "textContent", txt_459, ref _ic461[141]);
SetC(GetC(tmP_123, "style", ref _ic461[142]), "display", ((V)((Truthy(txt_459) ? "" : "none"))), ref _ic461[143]);
InvokeC(tmP_123, "setAttribute", ref _mc463[60], ((V)("data-icon")), (icon_460 is var _t462 && Truthy(_t462) ? _t462 : ((V)(""))));
return default;
}, 2, "timer", false)).Put("hearts", Fn((V _self464, int _argc465, V n_471, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc472 = _mc;
if (_self464.IsNullish) _self464 = GlobalV;
if (Rt.Truthy(Rt.Get(Rt.GlobalV, "__ygGod")) && !hearts_136.IsNullish && !n_471.IsNullish && ToNum(n_471) < ToNum(hearts_136)) n_471 = hearts_136;   // (window.__ygGod: Developer mode's god mode)
hearts_136 = n_471;
InvokeC(hud_115, "setAttribute", ref _mc472[61], ((V)("data-hearts")), ((V)((n_471.IsNullish ? "" : ToStrS(n_471)))));
return default;
}, 1, "hearts", false)).Getter("heartsLeft", Fn((V _self473, int _argc474, V _a476, V _a477, V _a478, V _a479, V[] _rest475) => {
if (_self473.IsNullish) _self473 = GlobalV;
return hearts_136;
return default;
}, 0, "heartsLeft", false)).Put("hint", Fn((V _self480, int _argc481, V t_487, V _a484, V _a485, V _a486, V[] _rest482) => {
IC[] _ic489 = _ic;
if (_self480.IsNullish) _self480 = GlobalV;
SetC(hint_124, "textContent", (t_487 is var _t488 && Truthy(_t488) ? _t488 : ((V)(""))), ref _ic489[144]);
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self490, int _argc491, V _a493, V _a494, V _a495, V _a496, V[] _rest492) => {
if (_self490.IsNullish) _self490 = GlobalV;
return left_129;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self497, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
if (_self497.IsNullish) _self497 = GlobalV;
return playing_127;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self504, int _argc505, V txt_511, V x_512, V y_513, V col_514, V[] _rest506) => {
IC[] _ic536 = _ic;
V e_516 = default;
V big_515 = default;
if (_self504.IsNullish) _self504 = GlobalV;
big_515 = (_argc505 > 4 ? _rest506[0] : V.Undef);
e_516 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)(string.Concat("yg-toast", (Truthy(big_515) ? " yg-big" : "")))), ((V)(JsStrBuf.Begin().S("left:").N(H517(((ToNum((x_512.IsNullish ? ((V)((W_10 / 2D))) : x_512)) / W_10) * 100D))).S("%;top:").N(H517(((ToNum((y_513.IsNullish ? ((V)((H_11 * 0.4))) : y_513)) / H_11) * 100D))).S("%;color:").V((col_514 is var _t519 && Truthy(_t519) ? _t519 : ((V)("#ffffff")))).End()))), toastL_125, txt_511);
Call(GV("setTimeout", ref _ic536[145]), V.Undef, Fn((V _arrowThis534, int _argc528, V _a530, V _a531, V _a532, V _a533, V[] _rest529) => {
MC[] _mc535 = _mc;
return InvokeC(e_516, "remove", ref _mc535[63]);
}, 0, "", true), ((V)((Truthy(big_515) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self537, int _argc538, V x_544, V y_545, V kind_546, V n_547, V[] _rest539) => {
MC[] _mc558 = _mc;
IC[] _ic557 = _ic;
V o_548 = default;
if (_self537.IsNullish) _self537 = GlobalV;
o_548 = (_argc538 > 4 ? _rest539[0] : V.Undef);
o_548 = (o_548 is var _t549 && Truthy(_t549) ? _t549 : NewObj(0).V);
{
double i_550 = 0;
i_550 = 0D;
while (true) {
if (!(Lt(((V)(i_550)), (n_547 is var _t552 && Truthy(_t552) ? _t552 : ((V)(10D)))))) break;
V a_553 = default;
double v_554 = 0;
V col_555 = default;
V e_556 = default;
a_553 = Add((!GetC(o_548, "dir", ref _ic557[147]).IsNullish ? GetC(o_548, "dir", ref _ic557[146]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic557[148]), "random", ref _mc558[64])) - 0.5) * ToNum((GetC(o_548, "spread", ref _ic557[149]) is var _t559 && Truthy(_t559) ? _t559 : ((V)(TAU_9))))))));
v_554 = (ToNum((GetC(o_548, "v", ref _ic557[150]) is var _t560 && Truthy(_t560) ? _t560 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(GV("Math", ref _ic557[151]), "random", ref _mc558[65])) * 0.7)));
col_555 = (GetC(o_548, "col", ref _ic557[152]) is var _t561 && Truthy(_t561) ? _t561 : (SEqS(kind_546, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_546, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_550 % 5D)))));
e_556 = ((SEqS(kind_546, "star") || SEqS(kind_546, "spark")) ? Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z")), col_555), (GetC(o_548, "layer", ref _ic557[153]) is var _t562 && Truthy(_t562) ? _t562 : fg_114)) : (SEqS(kind_546, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[44], _ln[44], ((V)((-2.5))), ((V)((-1.5))), ((V)(5D)), ((V)(3D)), col_555), (GetC(o_548, "layer", ref _ic557[154]) is var _t563 && Truthy(_t563) ? _t563 : fg_114)) : Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)((SEqS(kind_546, "dust") ? 4D : 2.6))), col_555, ((V)(0.9))), (GetC(o_548, "layer", ref _ic557[155]) is var _t564 && Truthy(_t564) ? _t564 : fg_114))));
PushC(parts_133, ref _mc558[69], Lit(ref _sh[46], _ln[46], e_556, x_544, y_545, ((V)((FdLibm.Cos(ToNum(a_553)) * v_554))), ((V)((FdLibm.Sin(ToNum(a_553)) * v_554))), (!GetC(o_548, "g", ref _ic557[157]).IsNullish ? GetC(o_548, "g", ref _ic557[156]) : ((V)((SEqS(kind_546, "dust") ? (-20D) : 260D)))), ((V)((ToNum((GetC(o_548, "life", ref _ic557[158]) is var _t565 && Truthy(_t565) ? _t565 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(GV("Math", ref _ic557[159]), "random", ref _mc558[66])) * 0.5))))), ((V)(0D)), ((V)((ToNum(InvokeC(GV("Math", ref _ic557[160]), "random", ref _mc558[67])) * 360D))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic557[161]), "random", ref _mc558[68])) - 0.5) * 600D))), (GetC(o_548, "k", ref _ic557[162]) is var _t566 && Truthy(_t566) ? _t566 : ((V)((SEqS(kind_546, "dust") ? 1.8 : 1D))))));
i_550++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self567, int _argc568, V extra_574, V _a571, V _a572, V _a573, V[] _rest569) => {
IC[] _ic583 = _ic;
if (_self567.IsNullish) _self567 = GlobalV;
if (Truthy(ended_135)) {
return default;
}
ended_135 = (true ? V.True : V.False);
playing_127 = (false ? V.True : V.False);
Call(GV("setTimeout", ref _ic583[167]), V.Undef, Fn((V _arrowThis591, int _argc585, V _a587, V _a588, V _a589, V _a590, V[] _rest586) => {
return Call(results_140, V.Undef, (extra_574 is var _t592 && Truthy(_t592) ? _t592 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_574 is var _t593 && !Truthy(_t593) ? _t593 : (!GetC(extra_574, "delay", ref _ic583[166]).IsNullish ? V.True : V.False))) ? GetC(extra_574, "delay", ref _ic583[165]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis602, int _argc594, V ev_600, V fn_601, V _a598, V _a599, V[] _rest595) => {
return SetK(ctx_139, ((V)(JsStrBuf.Begin().S("_").V(ev_600).End())), fn_601);
}, 2, "on", true)).V;
loop_144 = Fn((V _arrowThis610, int _argc603, V t_609, V _a606, V _a607, V _a608, V[] _rest604) => {
MC[] _mc615 = _mc;
IC[] _ic612 = _ic;
double dt_611 = 0;
if (!(Truthy(alive_126))) {
return default;
}
dt_611 = Min(0.05, (Truthy(last_131) ? ((ToNum(t_609) - ToNum(last_131)) / 1000D) : 0.016));
last_131 = t_609;
if (Truthy((playing_127 is var _t613 && !Truthy(_t613) ? _t613 : GetC(G_107, "dur", ref _ic612[168])))) {
double pl0_614 = 0;
pl0_614 = System.Math.Ceiling(ToNum(left_129));
left_129 = ((V)(Max(0D, (ToNum(left_129) - dt_611))));
if ((((System.Math.Ceiling(ToNum(left_129)) != pl0_614) && LeN(left_129, 5D)) && GtN(left_129, 0D))) {
InvokeC(SFX_30, "tick", ref _mc615[70]);
}
InvokeC(ctx_139, "timer", ref _mc615[71], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_129))).S("s").End())));
InvokeC(GetC(tmP_123, "classList", ref _ic612[169]), "toggle", ref _mc615[72], ((V)("yg-hurry")), (LeN(left_129, 5D) ? V.True : V.False));
if (LeN(left_129, 0D)) {
if (Truthy(GetC(inst_132, "timeUp", ref _ic612[170]))) {
InvokeC(inst_132, "timeUp", ref _mc615[73]);
} else {
InvokeC(ctx_139, "finish", ref _mc615[74]);
}
}
}
try {
InvokeC(inst_132, "update", ref _mc615[75], ((V)(dt_611)), t_609);
} catch (System.Exception _ex616) {
V e_617 = default;
e_617 = Caught(_ex616);
if (!(Truthy(GetC(loop_144, "err", ref _ic612[171])))) {
SetC(loop_144, "err", ((V)(1D)), ref _ic612[172]);
InvokeC(GV("console", ref _ic612[174]), "error", ref _mc615[76], ((V)("YardGames")), GetC(G_107, "id", ref _ic612[173]), e_617);
}
}
{
double i_618 = 0;
i_618 = (ToNum(GetLen(parts_133)) - 1D);
while (true) {
if (!((i_618 >= 0D))) break;
V q_620 = default;
double u_621 = 0;
q_620 = GetIdx(parts_133, i_618);
OpSetC(q_620, "t", 0, ((V)(dt_611)), ref _ic612[175]);
if (Ge(GetC(q_620, "t", ref _ic612[176]), GetC(q_620, "life", ref _ic612[177]))) {
InvokeC(GetC(q_620, "e", ref _ic612[178]), "remove", ref _mc615[77]);
InvokeC(parts_133, "splice", ref _mc615[78], ((V)(i_618)), ((V)(1D)));
goto _cont619;
}
OpSetC(q_620, "vy", 0, ((V)((ToNum(GetC(q_620, "g", ref _ic612[179])) * dt_611))), ref _ic612[180]);
OpSetC(q_620, "x", 0, ((V)((ToNum(GetC(q_620, "vx", ref _ic612[181])) * dt_611))), ref _ic612[182]);
OpSetC(q_620, "y", 0, ((V)((ToNum(GetC(q_620, "vy", ref _ic612[183])) * dt_611))), ref _ic612[184]);
OpSetC(q_620, "rot", 0, ((V)((ToNum(GetC(q_620, "vr", ref _ic612[185])) * dt_611))), ref _ic612[186]);
u_621 = (ToNum(GetC(q_620, "t", ref _ic612[187])) / ToNum(GetC(q_620, "life", ref _ic612[188])));
InvokeC(GetC(q_620, "e", ref _ic612[193]), "setAttribute", ref _mc615[79], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H517(ToNum(GetC(q_620, "x", ref _ic612[189])))).S(" ").N(H517(ToNum(GetC(q_620, "y", ref _ic612[190])))).S(") rotate(").N(Round(ToNum(GetC(q_620, "rot", ref _ic612[191])))).S(") scale(").N(H517(((1D - (u_621 * 0.5)) * ToNum(GetC(q_620, "k", ref _ic612[192]))))).S(")").End())));
InvokeC(GetC(q_620, "e", ref _ic612[194]), "setAttribute", ref _mc615[80], ((V)("opacity")), ((V)(H517((1D - (u_621 * u_621))))));
_cont619: ;
i_618--;
}
}
raf_130 = Call(GV("requestAnimationFrame", ref _ic612[195]), V.Undef, loop_144);
return default;
}, 1, "", true);
pt_145 = Fn((V _arrowThis629, int _argc622, V e_628, V _a625, V _a626, V _a627, V[] _rest623) => {
MC[] _mc631 = _mc;
IC[] _ic632 = _ic;
V r_630 = default;
r_630 = InvokeC(inp_116, "getBoundingClientRect", ref _mc631[81]);
return Lit(ref _sh[47], _ln[47], ((V)((((ToNum(GetC(e_628, "clientX", ref _ic632[196])) - ToNum(GetC(r_630, "left", ref _ic632[197]))) / ToNum(GetC(r_630, "width", ref _ic632[198]))) * W_10))), ((V)((((ToNum(GetC(e_628, "clientY", ref _ic632[199])) - ToNum(GetC(r_630, "top", ref _ic632[200]))) / ToNum(GetC(r_630, "height", ref _ic632[201]))) * H_11))), InvokeC(GV("performance", ref _ic632[202]), "now", ref _mc631[82]), GetC(e_628, "pointerId", ref _ic632[203]));
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc324[86], ((V)("pointerdown")), Fn((V _arrowThis640, int _argc633, V e_639, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc641 = _mc;
IC[] _ic642 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
InvokeC(e_639, "preventDefault", ref _mc641[83]);
try {
InvokeC(inp_116, "setPointerCapture", ref _mc641[84], GetC(e_639, "pointerId", ref _ic642[204]));
} catch (System.Exception _ex643) {
V x_644 = default;
x_644 = Caught(_ex643);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_132, "down", ref _ic642[205]))) {
InvokeC(inst_132, "down", ref _mc641[85], Call(pt_145, V.Undef, e_639));
}
return default;
}, 1, "", true));
InvokeC(inp_116, "addEventListener", ref _mc324[88], ((V)("pointermove")), Fn((V _arrowThis652, int _argc645, V e_651, V _a648, V _a649, V _a650, V[] _rest646) => {
MC[] _mc654 = _mc;
IC[] _ic653 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "move", ref _ic653[206]))) {
InvokeC(inst_132, "move", ref _mc654[87], Call(pt_145, V.Undef, e_651));
}
return default;
}, 1, "", true));
up_146 = Fn((V _arrowThis662, int _argc655, V e_661, V _a658, V _a659, V _a660, V[] _rest656) => {
MC[] _mc664 = _mc;
IC[] _ic663 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "up", ref _ic663[207]))) {
InvokeC(inst_132, "up", ref _mc664[89], Call(pt_145, V.Undef, e_661));
}
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc324[90], ((V)("pointerup")), up_146);
InvokeC(inp_116, "addEventListener", ref _mc324[91], ((V)("pointercancel")), up_146);
key_147 = Fn((V _arrowThis672, int _argc665, V e_671, V _a668, V _a669, V _a670, V[] _rest666) => {
MC[] _mc674 = _mc;
IC[] _ic673 = _ic;
if ((!(Truthy(playing_127)) || !(Truthy(GetC(inst_132, "key", ref _ic673[208]))))) {
return default;
}
if (Truthy(InvokeC(inst_132, "key", ref _mc674[92], GetC(e_671, "key", ref _ic673[209]), (SEqS(GetC(e_671, "type", ref _ic673[210]), "keydown") ? V.True : V.False)))) {
InvokeC(e_671, "preventDefault", ref _mc674[93]);
}
return default;
}, 1, "", true);
InvokeC(GV("window", ref _ic323[211]), "addEventListener", ref _mc324[94], ((V)("keydown")), key_147);
InvokeC(GV("window", ref _ic323[212]), "addEventListener", ref _mc324[95], ((V)("keyup")), key_147);
InvokeC(back_119, "addEventListener", ref _mc324[97], ((V)("click")), Fn((V _arrowThis681, int _argc675, V _a677, V _a678, V _a679, V _a680, V[] _rest676) => {
MC[] _mc682 = _mc;
return InvokeC(app_106, "hub", ref _mc682[96]);
}, 0, "", true));
InvokeC(ctx_139, "timer", ref _mc324[98], ((V)((Truthy(GetC(G_107, "dur", ref _ic323[214])) ? JsStrBuf.Begin().V(GetC(G_107, "dur", ref _ic323[213])).S("s").End() : ""))));
inst_132 = (InvokeC(G_107, "make", ref _mc324[99], ctx_139) is var _t683 && Truthy(_t683) ? _t683 : NewObj(0).V);
if (!(Truthy(GetC(inst_132, "update", ref _ic323[215])))) {
SetC(inst_132, "update", Fn((V _arrowThis690, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {

return default;
}, 0, "", true), ref _ic323[216]);
}
Call(intro_142, V.Undef);
raf_130 = Call(GV("requestAnimationFrame", ref _ic323[217]), V.Undef, loop_144);
SetC(YG_12, "_cur", NewObj(6).Put("G", G_107).Put("ctx", ctx_139).Put("inst", inst_132).Getter("score", Fn((V _self691, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
if (_self691.IsNullish) _self691 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis704, int _argc698, V _a700, V _a701, V _a702, V _a703, V[] _rest699) => {
MC[] _mc706 = _mc;
IC[] _ic705 = _ic;
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic705[218]);
InvokeC(GetC(GetC(app_106, "root", ref _ic705[219]), "classList", ref _ic705[220]), "remove", ref _mc706[100], ((V)("yg-introing")));
Call(start_143, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V, ref _ic323[221]);
return Fn((V _arrowThis713, int _argc707, V _a709, V _a710, V _a711, V _a712, V[] _rest708) => {
MC[] _mc715 = _mc;
IC[] _ic714 = _ic;
alive_126 = (false ? V.True : V.False);
Call(GV("cancelAnimationFrame", ref _ic714[222]), V.Undef, raf_130);
InvokeC(GetC(GetC(app_106, "root", ref _ic714[223]), "classList", ref _ic714[224]), "remove", ref _mc715[101], ((V)("yg-introing")));
InvokeC(GV("window", ref _ic714[225]), "removeEventListener", ref _mc715[102], ((V)("keydown")), key_147);
InvokeC(GV("window", ref _ic714[226]), "removeEventListener", ref _mc715[103], ((V)("keyup")), key_147);
try {
if (Truthy(GetC(inst_132, "destroy", ref _ic714[227]))) {
InvokeC(inst_132, "destroy", ref _mc715[104]);
}
} catch (System.Exception _ex716) {
V e_717 = default;
e_717 = Caught(_ex716);

}
InvokeC(creatures_134, "forEach", ref _mc715[106], Fn((V _arrowThis725, int _argc718, V c_724, V _a721, V _a722, V _a723, V[] _rest719) => {
MC[] _mc726 = _mc;
return InvokeC(c_724, "destroy", ref _mc726[105]);
}, 1, "", true));
InvokeC(GetC(GetC(app_106, "root", ref _ic714[228]), "classList", ref _ic714[229]), "remove", ref _mc715[107], ((V)("yg-playing")));
SetC(YG_12, "_cur", V.Null, ref _ic714[230]);
return default;
}, 0, "", true);
return default;
}, 2, "run", false);
roster_38 = Fn((V _self727, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc748 = _mc;
IC[] _ic735 = _ic;
V R_734 = default;
if (_self727.IsNullish) _self727 = GlobalV;
R_734 = GetC(GV("window", ref _ic735[231]), "SquishSquad", ref _ic735[232]);
if (!(Truthy(R_734))) {
return Arr();
}
return InvokeC(GetC(R_734, "ROSTER", ref _ic735[236]), "filter", ref _mc748[110], Fn((V _arrowThis743, int _argc736, V c_742, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc745 = _mc;
IC[] _ic744 = _ic;
return ((c_742 is var _t746 && !Truthy(_t746) ? _t746 : InvokeC(R_734, "src", ref _mc745[108], GetC(c_742, "id", ref _ic744[233]))) is var _t747 && !Truthy(_t747) ? _t747 : InvokeC(GetC(YG_12, "SETS", ref _ic744[235]), "includes", ref _mc745[109], GetC(c_742, "set", ref _ic744[234])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_39 = Fn((V _self749, int _argc750, V _a752, V _a753, V _a754, V _a755, V[] _rest751) => {
MC[] _mc766 = _mc;
V L_756 = default;
if (_self749.IsNullish) _self749 = GlobalV;
L_756 = Call(roster_38, V.Undef);
return ((InvokeC(L_756, "find", ref _mc766[111], Fn((V _arrowThis764, int _argc757, V c_763, V _a760, V _a761, V _a762, V[] _rest758) => {
IC[] _ic765 = _ic;
return (SEq(GetC(c_763, "id", ref _ic765[237]), GetC(SAVE_23, "player", ref _ic765[238])) ? V.True : V.False);
}, 1, "", true)) is var _t776 && Truthy(_t776) ? _t776 : InvokeC(L_756, "find", ref _mc766[112], Fn((V _arrowThis774, int _argc767, V c_773, V _a770, V _a771, V _a772, V[] _rest768) => {
IC[] _ic775 = _ic;
return (SEqS(GetC(c_773, "key", ref _ic775[239]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t777 && Truthy(_t777) ? _t777 : GetI(L_756, 0));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = SetC(GV("window", ref _ic778[242]), "YardGames", (GetC(GV("window", ref _ic778[240]), "YardGames", ref _ic778[241]) is var _t779 && Truthy(_t779) ? _t779 : Lit(ref _sh[48], _ln[48], Arr())), ref _ic778[243]);
SetC(YG_12, "W", ((V)(W_10)), ref _ic778[244]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic778[245]);
SetC(YG_12, "add", Fn((V _arrowThis787, int _argc780, V g_786, V _a783, V _a784, V _a785, V[] _rest781) => {
MC[] _mc799 = _mc;
IC[] _ic798 = _ic;
V i_788 = default;
i_788 = InvokeC(GetC(YG_12, "GAMES", ref _ic798[248]), "findIndex", ref _mc799[113], Fn((V _arrowThis796, int _argc789, V x_795, V _a792, V _a793, V _a794, V[] _rest790) => {
IC[] _ic797 = _ic;
return (SEq(GetC(x_795, "id", ref _ic797[246]), GetC(g_786, "id", ref _ic797[247])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_788, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic798[249]), i_788, g_786);
} else {
PushC(GetC(YG_12, "GAMES", ref _ic798[250]), ref _mc799[114], g_786);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic798[251]))) {
InvokeC(YG_12, "_hub", ref _mc799[115]);
}
return default;
}, 1, "", true), ref _ic778[252]);
S_13 = Fn((V _arrowThis809, int _argc800, V tag_806, V a_807, V p_808, V _a805, V[] _rest801) => {
MC[] _mc812 = _mc;
IC[] _ic811 = _ic;
V e_810 = default;
e_810 = InvokeC(GV("document", ref _ic811[253]), "createElementNS", ref _mc812[116], NS_8, tag_806);
if (Truthy(a_807)) {
{
foreach (V _k813 in ForInKeys(a_807)) {
V k_814 = default;
k_814 = _k813;
if (!GetK(a_807, k_814).IsNullish) {
InvokeC(e_810, "setAttribute", ref _mc812[117], k_814, GetK(a_807, k_814));
}
}
}
}
if (Truthy(p_808)) {
InvokeC(p_808, "appendChild", ref _mc812[118], e_810);
}
return e_810;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis825, int _argc815, V tag_821, V a_822, V p_823, V txt_824, V[] _rest816) => {
MC[] _mc828 = _mc;
IC[] _ic827 = _ic;
V e_826 = default;
e_826 = InvokeC(GV("document", ref _ic827[254]), "createElement", ref _mc828[119], tag_821);
if (Truthy(a_822)) {
{
foreach (V _k829 in ForInKeys(a_822)) {
V k_830 = default;
k_830 = _k829;
if (SEqS(k_830, "style")) {
SetC(GetC(e_826, "style", ref _ic827[255]), "cssText", GetK(a_822, k_830), ref _ic827[256]);
} else {
if (SEqS(k_830, "cls")) {
SetC(e_826, "className", GetK(a_822, k_830), ref _ic827[257]);
} else {
if (Truthy(InvokeC(k_830, "startsWith", ref _mc828[120], ((V)("on"))))) {
InvokeC(e_826, "addEventListener", ref _mc828[122], InvokeC(k_830, "slice", ref _mc828[121], ((V)(2D))), GetK(a_822, k_830));
} else {
InvokeC(e_826, "setAttribute", ref _mc828[123], k_830, GetK(a_822, k_830));
}
}
}
}
}
}
if (!txt_824.IsNullish) {
SetC(e_826, "textContent", txt_824, ref _ic827[258]);
}
if (Truthy(p_823)) {
InvokeC(p_823, "appendChild", ref _mc828[124], e_826);
}
return e_826;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis840, int _argc831, V v_837, V a_838, V b_839, V _a836, V[] _rest832) => {
return (Lt(v_837, a_838) ? a_838 : (Gt(v_837, b_839) ? b_839 : v_837));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis850, int _argc841, V a_847, V b_848, V u_849, V _a846, V[] _rest842) => {
return Add(a_847, ((V)(((ToNum(b_848) - ToNum(a_847)) * ToNum(u_849)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis858, int _argc851, V u_857, V _a854, V _a855, V _a856, V[] _rest852) => {
u_857 = Call(cl_15, V.Undef, u_857, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_857) * ToNum(u_857)) * (3D - (2D * ToNum(u_857))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis865, int _argc859, V v_518, V _a862, V _a863, V _a864, V[] _rest860) => {
return ((V)((Round((ToNum(v_518) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis875, int _argc866, V e_872, V k_873, V v_874, V _a871, V[] _rest867) => {
MC[] _mc877 = _mc;
IC[] _ic876 = _ic;
if (SEq(GetC(e_872, "_c", ref _ic876[259]), V.Undef)) {
SetC(e_872, "_c", NewObj(0).V, ref _ic876[260]);
}
if (!SEq(GetK(GetC(e_872, "_c", ref _ic876[261]), k_873), v_874)) {
SetK(GetC(e_872, "_c", ref _ic876[262]), k_873, v_874);
InvokeC(e_872, "setAttribute", ref _mc877[125], k_873, v_874);
}
return default;
}, 3, "", true);
ease_20 = Lit(ref _sh[49], _ln[49], Fn((V _arrowThis885, int _argc878, V u_884, V _a881, V _a882, V _a883, V[] _rest879) => {
return ((V)((1D - ((1D - ToNum(u_884)) * (1D - ToNum(u_884))))));
}, 1, "o", true), Fn((V _arrowThis893, int _argc886, V u_892, V _a889, V _a890, V _a891, V[] _rest887) => {
return ((V)((ToNum(u_892) * ToNum(u_892))));
}, 1, "i", true), Fn((V _arrowThis901, int _argc894, V u_900, V _a897, V _a898, V _a899, V[] _rest895) => {
return ((V)((LtN(u_900, 0.5) ? ((2D * ToNum(u_900)) * ToNum(u_900)) : (1D - ((2D * (1D - ToNum(u_900))) * (1D - ToNum(u_900)))))));
}, 1, "io", true), Fn((V _arrowThis909, int _argc902, V u_908, V _a905, V _a906, V _a907, V[] _rest903) => {
double c_910 = 0;
c_910 = 1.7;
return ((V)(((1D + ((c_910 + 1D) * Pow((ToNum(u_908) - 1D), 3D))) + (c_910 * Pow((ToNum(u_908) - 1D), 2D)))));
return default;
}, 1, "back", true));
track_21 = Fn((V _arrowThis919, int _argc911, V keys_917, V t_918, V _a915, V _a916, V[] _rest912) => {
MC[] _mc941 = _mc;
IC[] _ic922 = _ic;
V o_920 = default;
V chs_921 = default;
o_920 = NewObj(0).V;
chs_921 = New(GV("Set", ref _ic922[263]));
InvokeC(keys_917, "forEach", ref _mc941[128], Fn((V _arrowThis930, int _argc923, V k_929, V _a926, V _a927, V _a928, V[] _rest924) => {
MC[] _mc940 = _mc;
return InvokeC(Object_keys(GetI(k_929, 1)), "forEach", ref _mc940[127], Fn((V _arrowThis938, int _argc931, V c_937, V _a934, V _a935, V _a936, V[] _rest932) => {
MC[] _mc939 = _mc;
return InvokeC(chs_921, "add", ref _mc939[126], c_937);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_921, "forEach", ref _mc941[131], Fn((V _arrowThis949, int _argc942, V c_948, V _a945, V _a946, V _a947, V[] _rest943) => {
MC[] _mc954 = _mc;
V a_950 = default;
V b_951 = default;
a_950 = V.Null;
b_951 = V.Null;
{
foreach (V _k952 in new JsIter(keys_917)) {
V k_953 = default;
k_953 = _k952;
if (GetK(GetI(k_953, 1), c_948).IsNullish) {
continue;
}
if (Le(GetI(k_953, 0), t_918)) {
a_950 = k_953;
} else {
b_951 = k_953;
break;
}
}
}
SetK(o_920, c_948, (!(Truthy(a_950)) ? (Truthy(b_951) ? GetK(GetI(b_951, 1), c_948) : ((V)(0D))) : (!(Truthy(b_951)) ? GetK(GetI(a_950, 1), c_948) : Call(lerp_16, V.Undef, GetK(GetI(a_950, 1), c_948), GetK(GetI(b_951, 1), c_948), InvokeC(ease_20, "io", ref _mc954[130], ((V)(((ToNum(t_918) - ToNum(GetI(a_950, 0))) / Max(1D, (ToNum(GetI(b_951, 0)) - ToNum(GetI(a_950, 0))))))))))));
return default;
}, 1, "", true));
return o_920;
return default;
}, 2, "", true);
Object_assign(YG_12, Lit(ref _sh[50], _ln[50], S_13, D_14, cl_15, lerp_16, SM_17, r2_18, set_19, ease_20, track_21, ((V)(TAU_9))));
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = Lit(ref _sh[51], _ln[51], NewObj(0).V, V.Null, NewObj(0).V);
try {
V s_955 = default;
s_955 = InvokeC(GV("JSON", ref _ic778[265]), "parse", ref _mc956[133], (InvokeC(GV("localStorage", ref _ic778[264]), "getItem", ref _mc956[132], LS_22) is var _t957 && Truthy(_t957) ? _t957 : ((V)("null"))));
if (Truthy((s_955 is var _t958 && !Truthy(_t958) ? _t958 : GetC(s_955, "best", ref _ic778[266])))) {
SAVE_23 = Object_assign(SAVE_23, s_955);
}
} catch (System.Exception _ex959) {
V e_960 = default;
e_960 = Caught(_ex959);

}
save_24 = Fn((V _arrowThis967, int _argc961, V _a963, V _a964, V _a965, V _a966, V[] _rest962) => {
MC[] _mc969 = _mc;
IC[] _ic968 = _ic;
try {
InvokeC(GV("localStorage", ref _ic968[268]), "setItem", ref _mc969[135], LS_22, InvokeC(GV("JSON", ref _ic968[267]), "stringify", ref _mc969[134], SAVE_23));
} catch (System.Exception _ex970) {
V e_971 = default;
e_971 = Caught(_ex970);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(GV("localStorage", ref _ic778[269]), "getItem", ref _mc956[136], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex972) {
V e_973 = default;
e_973 = Caught(_ex972);

}
ac_27 = Fn((V _arrowThis980, int _argc974, V _a976, V _a977, V _a978, V _a979, V[] _rest975) => {
MC[] _mc983 = _mc;
IC[] _ic981 = _ic;
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(GV("window", ref _ic981[270]), "AudioContext", ref _ic981[271]) is var _t982 && Truthy(_t982) ? _t982 : GetC(GV("window", ref _ic981[272]), "webkitAudioContext", ref _ic981[273])));
}
if (SEqS(GetC(AC_25, "state", ref _ic981[274]), "suspended")) {
InvokeC(AC_25, "resume", ref _mc983[137]);
}
} catch (System.Exception _ex984) {
V e_985 = default;
e_985 = Caught(_ex984);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = Lit(ref _sh[52], _ln[52], Fn((V _arrowThis992, int _argc986, V _a988, V _a989, V _a990, V _a991, V[] _rest987) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true), Fn((V _arrowThis999, int _argc993, V _a995, V _a996, V _a997, V _a998, V[] _rest994) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true), Fn((V _arrowThis1006, int _argc1000, V _a1002, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true), Fn((V _arrowThis1013, int _argc1007, V _a1009, V _a1010, V _a1011, V _a1012, V[] _rest1008) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true), Fn((V _arrowThis1020, int _argc1014, V _a1016, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true), Fn((V _arrowThis1027, int _argc1021, V _a1023, V _a1024, V _a1025, V _a1026, V[] _rest1022) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true), Fn((V _arrowThis1034, int _argc1028, V _a1030, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true), Fn((V _arrowThis1041, int _argc1035, V _a1037, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true), Fn((V _arrowThis1048, int _argc1042, V _a1044, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true), Fn((V _arrowThis1055, int _argc1049, V _a1051, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true), Fn((V _arrowThis1062, int _argc1056, V _a1058, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true), Fn((V _arrowThis1069, int _argc1063, V _a1065, V _a1066, V _a1067, V _a1068, V[] _rest1064) => {
MC[] _mc1079 = _mc;
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _mc1079[138], Fn((V _arrowThis1078, int _argc1070, V f_1076, V i_1077, V _a1074, V _a1075, V[] _rest1071) => {
return Call(tone_28, V.Undef, f_1076, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_1077) * 0.1))));
}, 2, "", true));
}, 0, "win", true));
SetC(YG_12, "SFX", SFX_30, ref _ic778[275]);
SetC(YG_12, "creature", Fn((V _self1080, int _argc1081, V layer_1087, V key_1088, V o_1089, V _a1086, V[] _rest1082) => {
MC[] _mc1098 = _mc;
IC[] _ic1097 = _ic;
V host_1090 = default;
V R_1091 = default;
V ctrl_1092 = default;
V I_1093 = default;
V E_1094 = default;
V c_1095 = default;
if (_self1080.IsNullish) _self1080 = GlobalV;
o_1089 = (o_1089 is var _t1096 && Truthy(_t1096) ? _t1096 : NewObj(0).V);
host_1090 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[53], _ln[53], ((V)("yg-cr")), ((V)("position:absolute;pointer-events:none;"))), layer_1087);
R_1091 = GetC(GV("window", ref _ic1097[276]), "RiveRig", ref _ic1097[277]);
ctrl_1092 = V.Null;
try {
ctrl_1092 = InvokeC(R_1091, "mount", ref _mc1098[139], host_1090, key_1088, Lit(ref _sh[54], _ln[54], (false ? V.True : V.False)));
} catch (System.Exception _ex1099) {
V e_1100 = default;
e_1100 = Caught(_ex1099);
InvokeC(GV("console", ref _ic1097[278]), "warn", ref _mc1098[140], ((V)("YardGames rig")), key_1088, e_1100);
}
I_1093 = (ctrl_1092 is var _t1101 && !Truthy(_t1101) ? _t1101 : GetC(ctrl_1092, "_I", ref _ic1097[279]));
E_1094 = NewObj(0).V;
if (Truthy(I_1093)) {
SetC(I_1093, "ext", E_1094, ref _ic1097[280]);
SetC(I_1093, "fidgets", (false ? V.True : V.False), ref _ic1097[281]);
SetC(I_1093, "ptr", Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ref _ic1097[282]);
}
c_1095 = NewObj(22).Put("key", key_1088).Put("host", host_1090).Put("ctrl", ctrl_1092).Put("I", I_1093).Put("E", E_1094).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self1102, int _argc1103, V x_1109, V y_1110, V size_1111, V _a1108, V[] _rest1104) => {
IC[] _ic1113 = _ic;
V s_1112 = default;
if (_self1102.IsNullish) _self1102 = GlobalV;
if (!x_1109.IsNullish) {
SetC(_self1102, "x", x_1109, ref _ic1113[283]);
}
if (!y_1110.IsNullish) {
SetC(_self1102, "y", y_1110, ref _ic1113[284]);
}
if (!size_1111.IsNullish) {
SetC(_self1102, "size", size_1111, ref _ic1113[285]);
}
s_1112 = GetC(_self1102, "size", ref _ic1113[286]);
SetC(GetC(host_1090, "style", ref _ic1113[288]), "left", ((V)(JsStrBuf.Begin().N(H517((((ToNum(GetC(_self1102, "x", ref _ic1113[287])) - (ToNum(s_1112) / 2D)) / W_10) * 100D))).S("%").End())), ref _ic1113[289]);
SetC(GetC(host_1090, "style", ref _ic1113[291]), "top", ((V)(JsStrBuf.Begin().N(H517((((ToNum(GetC(_self1102, "y", ref _ic1113[290])) - (ToNum(s_1112) * 0.93)) / H_11) * 100D))).S("%").End())), ref _ic1113[292]);
SetC(GetC(host_1090, "style", ref _ic1113[293]), "width", ((V)(JsStrBuf.Begin().N(H517(((ToNum(s_1112) / W_10) * 100D))).S("%").End())), ref _ic1113[294]);
SetC(GetC(host_1090, "style", ref _ic1113[295]), "height", ((V)(JsStrBuf.Begin().N(H517(((ToNum(s_1112) / H_11) * 100D))).S("%").End())), ref _ic1113[296]);
return _self1102;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self1114, int _argc1115, V deg_1121, V ox_1122, V oy_1123, V _a1120, V[] _rest1116) => {
IC[] _ic1124 = _ic;
if (_self1114.IsNullish) _self1114 = GlobalV;
SetC(_self1114, "r", deg_1121, ref _ic1124[297]);
if (!ox_1122.IsNullish) {
SetC(_self1114, "ox", ox_1122, ref _ic1124[298]);
SetC(_self1114, "oy", oy_1123, ref _ic1124[299]);
}
SetC(GetC(host_1090, "style", ref _ic1124[302]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self1114, "ox", ref _ic1124[300])).S("% ").V(GetC(_self1114, "oy", ref _ic1124[301])).S("%").End())), ref _ic1124[303]);
SetC(GetC(host_1090, "style", ref _ic1124[304]), "transform", ((V)((Truthy(deg_1121) ? JsStrBuf.Begin().S("rotate(").N(H517(ToNum(deg_1121))).S("deg)").End() : ""))), ref _ic1124[305]);
return _self1114;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self1125, int _argc1126, V deg_1132, V _a1129, V _a1130, V _a1131, V[] _rest1127) => {
IC[] _ic1133 = _ic;
if (_self1125.IsNullish) _self1125 = GlobalV;
if (Truthy(I_1093)) {
SetC(I_1093, "spinOff", deg_1132, ref _ic1133[306]);
}
return _self1125;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self1134, int _argc1135, V n_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
MC[] _mc1142 = _mc;
if (_self1134.IsNullish) _self1134 = GlobalV;
if (Truthy(ctrl_1092)) {
InvokeC(ctrl_1092, "play", ref _mc1142[141], n_1141);
}
return _self1134;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1143, int _argc1144, V p_1150, V _a1147, V _a1148, V _a1149, V[] _rest1145) => {
if (_self1143.IsNullish) _self1143 = GlobalV;
{
foreach (V _k1151 in ForInKeys(E_1094)) {
V k_1152 = default;
k_1152 = _k1151;
SetK(E_1094, k_1152, ((V)(0D)));
}
}
if (Truthy(p_1150)) {
Object_assign(E_1094, p_1150);
}
return _self1143;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1153, int _argc1154, V dt_1160, V w_1161, V spin_1162, V _a1159, V[] _rest1155) => {
IC[] _ic1163 = _ic;
if (_self1153.IsNullish) _self1153 = GlobalV;
if (Truthy(((GtN(w_1161, 0.01) ? V.True : V.False) is var _t1164 && !Truthy(_t1164) ? _t1164 : GetC(GV("window", ref _ic1163[307]), "HouseWalk", ref _ic1163[308])))) {
try {
Invoke(GetC(GV("window", ref _ic1163[310]), "HouseWalk", ref _ic1163[311]), "step", key_1088, GetC(_self1153, "ws", ref _ic1163[309]), E_1094, w_1161, dt_1160, ((V)(1D)), (spin_1162 is var _t1165 && Truthy(_t1165) ? _t1165 : ((V)(0D))));
} catch (System.Exception _ex1166) {
V e_1167 = default;
e_1167 = Caught(_ex1166);

}
}
return _self1153;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1168, int _argc1169, V z_1175, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
IC[] _ic1176 = _ic;
if (_self1168.IsNullish) _self1168 = GlobalV;
SetC(_self1168, "z", z_1175, ref _ic1176[312]);
SetC(GetC(host_1090, "style", ref _ic1176[313]), "zIndex", ((V)(Round(ToNum(z_1175)))), ref _ic1176[314]);
return _self1168;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1177, int _argc1178, V v_1184, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
IC[] _ic1185 = _ic;
if (_self1177.IsNullish) _self1177 = GlobalV;
SetC(GetC(host_1090, "style", ref _ic1185[315]), "visibility", ((V)((Truthy(v_1184) ? "hidden" : ""))), ref _ic1185[316]);
return _self1177;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1186, int _argc1187, V _a1189, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
MC[] _mc1193 = _mc;
if (_self1186.IsNullish) _self1186 = GlobalV;
try {
if (Truthy(ctrl_1092)) {
InvokeC(ctrl_1092, "destroy", ref _mc1193[142]);
}
} catch (System.Exception _ex1194) {
V e_1195 = default;
e_1195 = Caught(_ex1194);

}
InvokeC(host_1090, "remove", ref _mc1193[143]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_1093 is var _t1196 && !Truthy(_t1196) ? _t1196 : GetC(I_1093, "shadow", ref _ic1097[317])) is var _t1197 && !Truthy(_t1197) ? _t1197 : (!(Truthy(GetC(o_1089, "shadow", ref _ic1097[318]))) ? V.True : V.False)))) {
SetC(GetC(GetC(I_1093, "shadow", ref _ic1097[319]), "style", ref _ic1097[320]), "display", ((V)("none")), ref _ic1097[321]);
InvokeC(GetC(I_1093, "shadow", ref _ic1097[322]), "setAttribute", ref _mc1098[144], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_1089, "yaw", ref _ic1097[323]).IsNullish) {
InvokeC(c_1095, "yaw", ref _mc1098[145], GetC(o_1089, "yaw", ref _ic1097[324]));
}
InvokeC(c_1095, "set", ref _mc1098[146], (GetC(o_1089, "x", ref _ic1097[325]) is var _t1198 && Truthy(_t1198) ? _t1198 : ((V)((W_10 / 2D)))), (GetC(o_1089, "y", ref _ic1097[326]) is var _t1199 && Truthy(_t1199) ? _t1199 : ((V)((H_11 - 60D)))), (GetC(o_1089, "size", ref _ic1097[327]) is var _t1200 && Truthy(_t1200) ? _t1200 : ((V)(140D))));
return c_1095;
return default;
}, 3, "", false), ref _ic778[328]);
SetC(YG_12, "cam", Fn((V _arrowThis1211, int _argc1201, V Dc_1207, V CH_1208, V HY_1209, V K_1210, V[] _rest1202) => {
return FnTup((V _arrowThis1221, int _argc1212, V x_1218, V y_1219, V z_1220, V _a1217, V[] _rest1213) => {
double s_1222 = 0;
s_1222 = (ToNum(Dc_1207) / ToNum(Add(Dc_1207, z_1220)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1218) * s_1222) * ToNum(K_1210))))), Add(HY_1209, ((V)((((ToNum(CH_1208) - ToNum(y_1219)) * s_1222) * ToNum(K_1210))))), ((V)((s_1222 * ToNum(K_1210)))));
return default;
}, 3, "", true);
}, 4, "", true), ref _ic778[329]);
SetC(YG_12, "shadow", Fn((V _arrowThis1234, int _argc1223, V p_1229, V x_1230, V y_1231, V rx_1232, V[] _rest1224) => {
V op_1233 = default;
op_1233 = (_argc1223 > 4 ? _rest1224[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), Lit(ref _sh[56], _ln[56], x_1230, y_1231, rx_1232, ((V)((ToNum(rx_1232) * 0.22))), ((V)("#3a2a55")), (op_1233.IsNullish ? ((V)(0.18)) : op_1233)), p_1229);
}, 5, "", true), ref _ic778[330]);
ST_32 = SetC(YG_12, "ST", NewObj(0).V, ref _ic778[331]);
SetC(ST_32, "INK", ((V)("#4b3b22")), ref _ic778[332]);
SetC(ST_32, "LIVE", Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c"))), ref _ic778[333]);
SetC(ST_32, "MID", Arr(((V)("#6a5a40")), ((V)("#8f7256")), ((V)("#63ad55")), ((V)("#8fcc73")), ((V)("#bfe6a2"))), ref _ic778[334]);
SetC(ST_32, "PALE", Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc"))), ref _ic778[335]);
SetC(ST_32, "DOTS", Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink"))), ref _ic778[336]);
SetC(ST_32, "rnd", Fn((V _arrowThis1242, int _argc1235, V seed_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
V sd_1243 = default;
sd_1243 = seed_1241;
return Fn((V _arrowThis1250, int _argc1244, V _a1246, V _a1247, V _a1248, V _a1249, V[] _rest1245) => {
return ((V)((ToNum((sd_1243 = ((V)((((ToNum(sd_1243) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
return default;
}, 1, "", true), ref _ic778[337]);
SetC(ST_32, "C", Fn((V _arrowThis1260, int _argc1251, V x_1257, V y_1258, V r_1259, V _a1256, V[] _rest1252) => {
return ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(x_1257) - ToNum(r_1259)))).S(" ").N(H517(ToNum(y_1258))).S("a").N(H517(ToNum(r_1259))).S(" ").N(H517(ToNum(r_1259))).S(" 0 1 0 ").N(H517((2D * ToNum(r_1259)))).S(" 0a").N(H517(ToNum(r_1259))).S(" ").N(H517(ToNum(r_1259))).S(" 0 1 0 ").N(H517(((-2D) * ToNum(r_1259)))).S(" 0").End()));
}, 3, "", true), ref _ic778[338]);
SetC(ST_32, "P", Fn((V _arrowThis1271, int _argc1261, V g_1267, V d_1268, V fill_1269, V more_1270, V[] _rest1262) => {
V a_1272 = default;
a_1272 = Lit(ref _sh[57], _ln[57], d_1268, fill_1269);
if (Truthy(more_1270)) {
{
foreach (V _k1273 in ForInKeys(more_1270)) {
V k_1274 = default;
k_1274 = _k1273;
SetK(a_1272, k_1274, GetK(more_1270, k_1274));
}
}
}
return Call(S_13, V.Undef, ((V)("path")), a_1272, g_1267);
return default;
}, 4, "", true), ref _ic778[339]);
C_33 = GetC(ST_32, "C", ref _ic778[340]);
P_34 = GetC(ST_32, "P", ref _ic778[341]);
SetC(ST_32, "sky", Fn((V _arrowThis1287, int _argc1275, V g_1281, V y0_1282, V y1_1283, V sx_1284, V[] _rest1276) => {
V sy_1285 = default;
V sk_1286 = default;
sy_1285 = (_argc1275 > 4 ? _rest1276[0] : V.Undef);
sk_1286 = (_argc1275 > 5 ? _rest1276[1] : V.Undef);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[58], _ln[58], ((V)((-20D))), y0_1282, ((V)((W_10 + 40D))), ((V)((ToNum(y1_1283) - ToNum(y0_1282)))), ((V)("url(#ygSkyS)"))), g_1281);
if (!sx_1284.IsNullish) {
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[59], _ln[59], ((V)(H517(ToNum(sx_1284)))), ((V)(H517(ToNum(sy_1285)))), ((V)(H517((130D * ToNum(sk_1286))))), ((V)("url(#ygSunS)"))), g_1281);
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[60], _ln[60], ((V)(H517(ToNum(sx_1284)))), ((V)(H517(ToNum(sy_1285)))), ((V)(H517((24D * ToNum(sk_1286))))), ((V)("#fbefbd"))), g_1281);
}
return default;
}, 6, "", true), ref _ic778[342]);
SetC(ST_32, "cloud", Fn((V _arrowThis1298, int _argc1288, V g_1294, V x_1295, V y_1296, V k_1297, V[] _rest1289) => {
V p_1299 = default;
p_1299 = Fn((V _arrowThis1309, int _argc1300, V a_1306, V b_1307, V r_1308, V _a1305, V[] _rest1301) => {
return Call(C_33, V.Undef, Add(x_1295, ((V)((ToNum(a_1306) * ToNum(k_1297))))), Add(y_1296, ((V)((ToNum(b_1307) * ToNum(k_1297))))), ((V)((ToNum(r_1308) * ToNum(k_1297)))));
}, 3, "", true);
Call(P_34, V.Undef, g_1294, ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(x_1295) - (50D * ToNum(k_1297))))).S(" ").N(H517(ToNum(Add(y_1296, ((V)((12D * ToNum(k_1297)))))))).S("a").N(H517((50D * ToNum(k_1297)))).S(" ").N(H517((9D * ToNum(k_1297)))).S(" 0 1 0 ").N(H517((100D * ToNum(k_1297)))).S(" 0a").N(H517((50D * ToNum(k_1297)))).S(" ").N(H517((9D * ToNum(k_1297)))).S(" 0 1 0 ").N(H517(((-100D) * ToNum(k_1297)))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_34, V.Undef, g_1294, Add(Add(Add(Add(Call(p_1299, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_1299, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_1299, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_1299, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_1299, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_34, V.Undef, g_1294, ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(x_1295) - (42D * ToNum(k_1297))))).S(" ").N(H517(ToNum(Add(y_1296, ((V)((4D * ToNum(k_1297)))))))).S("H").N(H517(ToNum(Add(x_1295, ((V)((42D * ToNum(k_1297)))))))).S("V").N(H517(ToNum(Add(y_1296, ((V)((14D * ToNum(k_1297)))))))).S("H").N(H517((ToNum(x_1295) - (42D * ToNum(k_1297))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true), ref _ic778[343]);
BL_35 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
SetC(ST_32, "tree", Fn((V _arrowThis1323, int _argc1310, V g_1316, V x_1317, V y_1318, V k_1319, V[] _rest1311) => {
MC[] _mc1340 = _mc;
V rnd_1324 = default;
V q_1325 = default;
V cs_1326 = default;
V ink_1327 = default;
V trunk_1328 = default;
V dk_1329 = default;
V mid_1330 = default;
V lt_1331 = default;
double lw_1332 = 0;
Tup A_1333 = default;
Tup B_1334 = default;
Tup Cc_1335 = default;
Tup E_1336 = default;
V ring_1337 = default;
V all_1338 = default;
JsStrBuf lf_1339 = null;
V pal_1320 = default;
V seed_1321 = default;
V dots_1322 = default;
pal_1320 = (_argc1310 > 4 ? _rest1311[0] : V.Undef);
seed_1321 = (_argc1310 > 5 ? _rest1311[1] : V.Undef);
dots_1322 = (_argc1310 > 6 ? _rest1311[2] : V.Undef);
rnd_1324 = InvokeC(ST_32, "rnd", ref _mc1340[147], seed_1321);
q_1325 = FnTup((V _arrowThis1349, int _argc1341, V a_1347, V b_1348, V _a1345, V _a1346, V[] _rest1342) => {
return new Tup(Add(x_1317, ((V)((ToNum(a_1347) * ToNum(k_1319))))), Add(y_1318, ((V)((ToNum(b_1348) * ToNum(k_1319))))));
}, 2, "", true);
cs_1326 = InvokeC(BL_35, "map", ref _mc1340[148], FnTup((V _arrowThis1363, int _argc1350, V _a1352, V _a1353, V _a1354, V _a1355, V[] _rest1351) => {
V a_1358 = default;
V b_1360 = default;
V r_1362 = default;
{ V _t1356 = ListOf(_a1352);
{ V _t1357 = GetIdx(_t1356, 0D);
a_1358 = _t1357; }
{ V _t1359 = GetIdx(_t1356, 1D);
b_1360 = _t1359; }
{ V _t1361 = GetIdx(_t1356, 2D);
r_1362 = _t1361; }
}
return new Tup(Add(a_1358, ((V)(((ToNum(Call(rnd_1324, V.Undef)) - 0.5) * 6D)))), Add(b_1360, ((V)(((ToNum(Call(rnd_1324, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1362) * (0.9 + (ToNum(Call(rnd_1324, V.Undef)) * 0.2))))));
}, 1, "", true));
ink_1327 = GetI(pal_1320, 0);
trunk_1328 = GetI(pal_1320, 1);
dk_1329 = GetI(pal_1320, 2);
mid_1330 = GetI(pal_1320, 3);
lt_1331 = GetI(pal_1320, 4);
lw_1332 = ((2.2 * ToNum(k_1319)) + 0.6);
A_1333 = CallT(q_1325, V.Undef, ((V)((-6D))), ((V)(0D)));
B_1334 = CallT(q_1325, V.Undef, ((V)((-4D))), ((V)((-66D))));
Cc_1335 = CallT(q_1325, V.Undef, ((V)(4D)), ((V)((-66D))));
E_1336 = CallT(q_1325, V.Undef, ((V)(6D)), ((V)(0D)));
Call(P_34, V.Undef, g_1316, ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(A_1333.Get(0)) - (3D * ToNum(k_1319))))).S(" ").N(H517(ToNum(A_1333.Get(1)))).S("Q").N(H517(ToNum(A_1333.Get(0)))).S(" ").N(H517((ToNum(A_1333.Get(1)) - (6D * ToNum(k_1319))))).S(" ").N(H517(ToNum(B_1334.Get(0)))).S(" ").N(H517(ToNum(B_1334.Get(1)))).S("L").N(H517(ToNum(Cc_1335.Get(0)))).S(" ").N(H517(ToNum(Cc_1335.Get(1)))).S("Q").N(H517(ToNum(E_1336.Get(0)))).S(" ").N(H517((ToNum(E_1336.Get(1)) - (6D * ToNum(k_1319))))).S(" ").N(H517(ToNum(Add(E_1336.Get(0), ((V)((3D * ToNum(k_1319)))))))).S(" ").N(H517(ToNum(E_1336.Get(1)))).S("Z").End())), trunk_1328, (Truthy(ink_1327) ? Lit(ref _sh[61], _ln[61], ink_1327, ((V)(H517(lw_1332))), ((V)("round"))) : V.Null));
ring_1337 = Fn((V _arrowThis1375, int _argc1364, V f_1370, V dx_1371, V dy_1372, V rk_1373, V[] _rest1365) => {
MC[] _mc1385 = _mc;
V add_1374 = default;
add_1374 = (_argc1364 > 4 ? _rest1365[0] : V.Undef);
return InvokeC(InvokeC(InvokeC(cs_1326, "filter", ref _mc1385[149], f_1370), "map", ref _mc1385[150], Fn((V _arrowThis1383, int _argc1376, V c_1382, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
Tup o_1384 = default;
o_1384 = CallT(q_1325, V.Undef, Add(GetI(c_1382, 0), ((V)((ToNum(dx_1371) * ToNum(GetI(c_1382, 2)))))), Add(GetI(c_1382, 1), ((V)((ToNum(dy_1372) * ToNum(GetI(c_1382, 2)))))));
return Call(C_33, V.Undef, o_1384.Get(0), o_1384.Get(1), Add(((V)(((ToNum(GetI(c_1382, 2)) * ToNum(k_1319)) * ToNum(rk_1373)))), add_1374));
return default;
}, 1, "", true)), "join", ref _mc1385[151], ((V)("")));
}, 5, "", true);
all_1338 = Fn((V _arrowThis1392, int _argc1386, V _a1388, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
return (true ? V.True : V.False);
}, 0, "", true);
if (Truthy(ink_1327)) {
Call(P_34, V.Undef, g_1316, Call(ring_1337, V.Undef, all_1338, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(((2.4 * ToNum(k_1319)) + 0.6)))), ink_1327);
}
Call(P_34, V.Undef, g_1316, Call(ring_1337, V.Undef, all_1338, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), dk_1329);
Call(P_34, V.Undef, g_1316, Call(ring_1337, V.Undef, all_1338, ((V)((-0.14))), ((V)((-0.16))), ((V)(0.78)), ((V)(0D))), mid_1330);
Call(P_34, V.Undef, g_1316, Call(ring_1337, V.Undef, Fn((V _arrowThis1401, int _argc1393, V c_1399, V i_1400, V _a1397, V _a1398, V[] _rest1394) => {
return (((ToNum(i_1400) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true), ((V)((-0.3))), ((V)((-0.34))), ((V)(0.36)), ((V)(0D))), lt_1331);
if (!(Truthy(ink_1327))) {
return default;
}
lf_1339 = JsStrBuf.Local("");
{
double i_1402 = 0;
i_1402 = 0D;
while (true) {
if (!((i_1402 < 7D))) break;
V c_1404 = default;
Tup o_1405 = default;
double w_1406 = 0;
double h_1407 = 0;
c_1404 = GetIdx(cs_1326, (i_1402 % 6D));
o_1405 = CallT(q_1325, V.Undef, Add(GetI(c_1404, 0), ((V)(((ToNum(Call(rnd_1324, V.Undef)) - 0.5) * ToNum(GetI(c_1404, 2)))))), Add(GetI(c_1404, 1), ((V)((((ToNum(Call(rnd_1324, V.Undef)) - 0.3) * ToNum(GetI(c_1404, 2))) * 0.8)))));
w_1406 = (2.4 * ToNum(k_1319));
h_1407 = (1.2 * ToNum(k_1319));
lf_1339.S("M").N(H517((ToNum(o_1405.Get(0)) - w_1406))).S(" ").N(H517(ToNum(Add(o_1405.Get(1), ((V)(h_1407)))))).S("Q").N(H517(ToNum(o_1405.Get(0)))).S(" ").N(H517((ToNum(o_1405.Get(1)) - (2D * h_1407)))).S(" ").N(H517(ToNum(Add(o_1405.Get(0), ((V)(w_1406)))))).S(" ").N(H517((ToNum(o_1405.Get(1)) - h_1407))).S("Q").N(H517(ToNum(o_1405.Get(0)))).S(" ").N(H517(ToNum(Add(o_1405.Get(1), ((V)((2D * h_1407))))))).S(" ").N(H517((ToNum(o_1405.Get(0)) - w_1406))).S(" ").N(H517(ToNum(Add(o_1405.Get(1), ((V)(h_1407)))))).S("Z");
i_1402++;
}
}
Call(P_34, V.Undef, g_1316, ((V)(lf_1339.Str)), dk_1329);
if (Truthy(dots_1322)) {
JsStrBuf d_1408 = null;
double n_1409 = 0;
d_1408 = JsStrBuf.Local("");
n_1409 = (SEqS(dots_1322, "apple") ? 6D : 9D);
{
double i_1410 = 0;
i_1410 = 0D;
while (true) {
if (!((i_1410 < n_1409))) break;
V c_1412 = default;
Tup o_1413 = default;
c_1412 = GetIdx(cs_1326, (i_1410 % 6D));
o_1413 = CallT(q_1325, V.Undef, Add(GetI(c_1412, 0), ((V)((((ToNum(Call(rnd_1324, V.Undef)) - 0.5) * ToNum(GetI(c_1412, 2))) * 1.3)))), Add(GetI(c_1412, 1), ((V)((((ToNum(Call(rnd_1324, V.Undef)) - 0.5) * ToNum(GetI(c_1412, 2))) * 1.2)))));
d_1408.V(Call(C_33, V.Undef, o_1413.Get(0), o_1413.Get(1), ((V)((((SEqS(dots_1322, "apple") ? 2.7 : 1.5) * ToNum(k_1319)) + 0.3)))));
i_1410++;
}
}
Call(P_34, V.Undef, g_1316, ((V)(d_1408.Str)), ((V)((SEqS(dots_1322, "apple") ? "#e8392f" : (SEqS(dots_1322, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_1322, "apple") ? Lit(ref _sh[62], _ln[62], ((V)("#8f1f18")), ((V)(H517(((0.8 * ToNum(k_1319)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true), ref _ic778[344]);
SetC(ST_32, "trees", Fn((V _arrowThis1429, int _argc1414, V g_1420, V x0_1421, V x1_1422, V y_1423, V[] _rest1415) => {
MC[] _mc1431 = _mc;
IC[] _ic1436 = _ic;
V jr_1430 = default;
V step_1424 = default;
V k_1425 = default;
V pal_1426 = default;
V seed_1427 = default;
V skip_1428 = default;
step_1424 = (_argc1414 > 4 ? _rest1415[0] : V.Undef);
k_1425 = (_argc1414 > 5 ? _rest1415[1] : V.Undef);
pal_1426 = (_argc1414 > 6 ? _rest1415[2] : V.Undef);
seed_1427 = (_argc1414 > 7 ? _rest1415[3] : V.Undef);
skip_1428 = (_argc1414 > 8 ? _rest1415[4] : V.Undef);
jr_1430 = InvokeC(ST_32, "rnd", ref _mc1431[152], Add(seed_1427, ((V)(5D))));
{
double i_1432 = 0;
V x_1433 = default;
i_1432 = 0D;
x_1433 = x0_1421;
while (true) {
if (!(Lt(x_1433, x1_1422))) break;
if (!(Truthy((skip_1428 is var _t1435 && !Truthy(_t1435) ? _t1435 : Call(skip_1428, V.Undef, x_1433))))) {
Invoke(ST_32, "tree", g_1420, x_1433, y_1423, ((V)((ToNum(k_1425) * (0.94 + (((i_1432 * 71D) % 10D) / 45D))))), pal_1426, Add(seed_1427, ((V)((i_1432 * 13D)))), (Truthy((GetI(pal_1426, 0) is var _t1437 && !Truthy(_t1437) ? _t1437 : (!SEq(pal_1426, GetC(ST_32, "MID", ref _ic1436[347])) ? V.True : V.False))) ? GetIdx(GetC(ST_32, "DOTS", ref _ic1436[345]), (i_1432 % 8D)) : (SEq(pal_1426, GetC(ST_32, "MID", ref _ic1436[346])) ? ((V)((NumTruthy((i_1432 % 3D)) ? "white" : "pink"))) : V.Null)));
}
i_1432++;
x_1433 = Add(x_1433, ((V)((ToNum(step_1424) * (0.7 + (ToNum(Call(jr_1430, V.Undef)) * 0.6))))));
}
}
return default;
}, 9, "", true), ref _ic778[348]);
SetC(ST_32, "HOUSES", Arr(Arr(((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc")))), ref _ic778[349]);
SetC(ST_32, "house", Fn((V _arrowThis1449, int _argc1438, V g_1444, V x_1445, V y_1446, V k_1447, V[] _rest1439) => {
MC[] _mc1482 = _mc;
IC[] _ic1463 = _ic;
V wall_1450 = default;
V board_1451 = default;
V roof_1452 = default;
V roofHi_1453 = default;
V INK_1454 = default;
double w_1455 = 0;
double h_1456 = 0;
double rh_1457 = 0;
double L_1458 = 0;
double T_1459 = 0;
V ol_1460 = default;
JsStrBuf d_1461 = null;
double ox_1462 = 0;
V look_1448 = default;
look_1448 = (_argc1438 > 4 ? _rest1439[0] : V.Undef);
wall_1450 = GetI(look_1448, 0);
board_1451 = GetI(look_1448, 1);
roof_1452 = GetI(look_1448, 2);
roofHi_1453 = GetI(look_1448, 3);
INK_1454 = GetC(ST_32, "INK", ref _ic1463[350]);
w_1455 = (150D * ToNum(k_1447));
h_1456 = (62D * ToNum(k_1447));
rh_1457 = (44D * ToNum(k_1447));
L_1458 = (ToNum(x_1445) - (w_1455 / 2D));
T_1459 = (ToNum(y_1446) - h_1456);
ol_1460 = Lit(ref _sh[63], _ln[63], INK_1454, ((V)(2D)), ((V)("round")));
Call(P_34, V.Undef, g_1444, ((V)(JsStrBuf.Begin().S("M").N(H517(L_1458)).S(" ").N(H517(T_1459)).S("H").N(H517((L_1458 + w_1455))).S("V").N(H517(ToNum(Add(y_1446, ((V)(30D)))))).S("H").N(H517(L_1458)).S("Z").End())), wall_1450, ol_1460);
d_1461 = JsStrBuf.Local("");
{
double yy_1464 = 0;
yy_1464 = (T_1459 + (7D * ToNum(k_1447)));
while (true) {
if (!(Lt(((V)(yy_1464)), Add(y_1446, ((V)(30D)))))) break;
d_1461.S("M").N(H517((L_1458 + 1D))).S(" ").N(H517(yy_1464)).S("H").N(H517(((L_1458 + w_1455) - 1D)));
yy_1464 = (yy_1464 + (7D * ToNum(k_1447)));
}
}
Call(P_34, V.Undef, g_1444, ((V)(d_1461.Str)), ((V)("none")), Lit(ref _sh[64], _ln[64], board_1451, ((V)(1.2))));
Call(P_34, V.Undef, g_1444, ((V)(JsStrBuf.Begin().S("M").N(H517((L_1458 - 2D))).S(" ").N(H517(T_1459)).S("H").N(H517(((L_1458 + w_1455) + 2D))).S("V").N(H517((T_1459 + (5D * ToNum(k_1447))))).S("H").N(H517((L_1458 - 2D))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[65], _ln[65], INK_1454, ((V)(1.4))));
ox_1462 = (10D * ToNum(k_1447));
Call(P_34, V.Undef, g_1444, ((V)(JsStrBuf.Begin().S("M").N(H517((L_1458 - ox_1462))).S(" ").N(H517((T_1459 + 1D))).S("L").N(H517(ToNum(x_1445))).S(" ").N(H517((T_1459 - rh_1457))).S("L").N(H517(((L_1458 + w_1455) + ox_1462))).S(" ").N(H517((T_1459 + 1D))).S("Z").End())), roof_1452, ol_1460);
d_1461.Set("");
{
double j_1466 = 0;
j_1466 = 1D;
while (true) {
if (!((j_1466 <= 3D))) break;
double f_1468 = 0;
double yy_1469 = 0;
f_1468 = (j_1466 / 4D);
yy_1469 = ((T_1459 - rh_1457) + (rh_1457 * f_1468));
d_1461.S("M").N(H517(((ToNum(x_1445) - (((w_1455 / 2D) + ox_1462) * f_1468)) + 3D))).S(" ").N(H517(yy_1469)).S("H").N(H517((ToNum(Add(x_1445, ((V)((((w_1455 / 2D) + ox_1462) * f_1468))))) - 3D)));
j_1466++;
}
}
Call(P_34, V.Undef, g_1444, ((V)(d_1461.Str)), ((V)("none")), Lit(ref _sh[66], _ln[66], roofHi_1453, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1482[153], Fn((V _arrowThis1477, int _argc1470, V u_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
V cx_1478 = default;
double ww_1479 = 0;
double hh_1480 = 0;
double wy_1481 = 0;
cx_1478 = Add(x_1445, ((V)((ToNum(u_1476) * w_1455))));
ww_1479 = (22D * ToNum(k_1447));
hh_1480 = (20D * ToNum(k_1447));
wy_1481 = (T_1459 + (14D * ToNum(k_1447)));
Call(P_34, V.Undef, g_1444, ((V)(JsStrBuf.Begin().S("M").N(H517(((ToNum(cx_1478) - (ww_1479 / 2D)) - (8D * ToNum(k_1447))))).S(" ").N(H517(wy_1481)).S("h").N(H517((7D * ToNum(k_1447)))).S("v").N(H517(hh_1480)).S("h").N(H517(((-7D) * ToNum(k_1447)))).S("ZM").N(H517(ToNum(Add(Add(cx_1478, ((V)((ww_1479 / 2D)))), k_1447)))).S(" ").N(H517(wy_1481)).S("h").N(H517((7D * ToNum(k_1447)))).S("v").N(H517(hh_1480)).S("h").N(H517(((-7D) * ToNum(k_1447)))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[67], _ln[67], INK_1454, ((V)(1.2))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], ((V)(H517((ToNum(cx_1478) - (ww_1479 / 2D))))), ((V)(H517(wy_1481))), ((V)(H517(ww_1479))), ((V)(H517(hh_1480))), ((V)(2D)), ((V)("url(#ygPaneS)")), ((V)("#ffffff")), ((V)(2.6))), g_1444);
Call(P_34, V.Undef, g_1444, ((V)(JsStrBuf.Begin().S("M").N(H517(ToNum(cx_1478))).S(" ").N(H517(wy_1481)).S("v").N(H517(hh_1480)).S("M").N(H517((ToNum(cx_1478) - (ww_1479 / 2D)))).S(" ").N(H517((wy_1481 + (hh_1480 / 2D)))).S("h").N(H517(ww_1479)).End())), ((V)("none")), Lit(ref _sh[69], _ln[69], ((V)("#ffffff")), ((V)(1.8))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[70], _ln[70], ((V)(H517(((ToNum(cx_1478) - (ww_1479 / 2D)) - 1.3)))), ((V)(H517((wy_1481 - 1.3)))), ((V)(H517((ww_1479 + 2.6)))), ((V)(H517((hh_1480 + 2.6)))), ((V)(3D)), ((V)("none")), INK_1454, ((V)(1D))), g_1444);
return default;
}, 1, "", true));
return default;
}, 5, "", true), ref _ic778[351]);
SetC(ST_32, "fence", Fn((V _arrowThis1495, int _argc1483, V g_1489, V x0_1490, V x1_1491, V fy_1492, V[] _rest1484) => {
IC[] _ic1505 = _ic;
V INK_1496 = default;
JsStrBuf bo_1497 = null;
JsStrBuf bd_1498 = null;
JsStrBuf bm_1499 = null;
JsStrBuf bl_1500 = null;
V r1_1501 = default;
V r2y_1502 = default;
JsStrBuf d_1503 = null;
JsStrBuf gr_1504 = null;
V fh_1493 = default;
V skip_1494 = default;
fh_1493 = (_argc1483 > 4 ? _rest1484[0] : V.Undef);
skip_1494 = (_argc1483 > 5 ? _rest1484[1] : V.Undef);
INK_1496 = GetC(ST_32, "INK", ref _ic1505[352]);
bo_1497 = JsStrBuf.Local("");
bd_1498 = JsStrBuf.Local("");
bm_1499 = JsStrBuf.Local("");
bl_1500 = JsStrBuf.Local("");
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], ((V)(H517(ToNum(x0_1490)))), ((V)(H517(ToNum(Add(fy_1492, ((V)(4D))))))), ((V)(H517((ToNum(x1_1491) - ToNum(x0_1490))))), ((V)(H517((ToNum(fh_1493) - 2D)))), ((V)("#5daa45"))), g_1489);
{
V x_1506 = default;
x_1506 = Add(x0_1490, ((V)(8D)));
while (true) {
if (!(Lt(x_1506, x1_1491))) break;
double r_1508 = 0;
V cy_1509 = default;
if (Truthy((skip_1494 is var _t1510 && !Truthy(_t1510) ? _t1510 : Call(skip_1494, V.Undef, x_1506)))) {
goto _cont1507;
}
r_1508 = (11D + ((Round(ToNum(x_1506)) * 7D) % 5D));
cy_1509 = Add(fy_1492, ((V)(2D)));
bo_1497.V(Call(C_33, V.Undef, x_1506, cy_1509, ((V)((r_1508 + 2.2)))));
bd_1498.V(Call(C_33, V.Undef, x_1506, cy_1509, ((V)(r_1508))));
bm_1499.V(Call(C_33, V.Undef, ((V)((ToNum(x_1506) - (r_1508 * 0.18)))), ((V)((ToNum(cy_1509) - (r_1508 * 0.2)))), ((V)((r_1508 * 0.74)))));
bl_1500.V(Call(C_33, V.Undef, ((V)((ToNum(x_1506) - (r_1508 * 0.36)))), ((V)((ToNum(cy_1509) - (r_1508 * 0.4)))), ((V)((r_1508 * 0.3)))));
_cont1507: ;
x_1506 = Add(x_1506, ((V)(30D)));
}
}
if (((bo_1497.Str).Length != 0)) {
Call(P_34, V.Undef, g_1489, ((V)(bo_1497.Str)), INK_1496);
Call(P_34, V.Undef, g_1489, ((V)(bd_1498.Str)), ((V)("#3f9e37")));
Call(P_34, V.Undef, g_1489, ((V)(bm_1499.Str)), ((V)("#6cc24f")));
Call(P_34, V.Undef, g_1489, ((V)(bl_1500.Str)), ((V)("#aee87c")));
}
r1_1501 = Add(fy_1492, ((V)((ToNum(fh_1493) * 0.25))));
r2y_1502 = Add(fy_1492, ((V)((ToNum(fh_1493) * 0.65))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)(H517(ToNum(x0_1490)))), ((V)(H517(ToNum(r1_1501)))), ((V)(H517((ToNum(x1_1491) - ToNum(x0_1490))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1489);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], ((V)(H517(ToNum(x0_1490)))), ((V)(H517(ToNum(r2y_1502)))), ((V)(H517((ToNum(x1_1491) - ToNum(x0_1490))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1489);
d_1503 = JsStrBuf.Local("");
gr_1504 = JsStrBuf.Local("");
{
V x_1511 = default;
double i_1512 = 0;
x_1511 = x0_1490;
i_1512 = 0D;
while (true) {
if (!(Lt(x_1511, x1_1491))) break;
d_1503.S("M").N(H517(ToNum(x_1511))).S(" ").N(H517(ToNum(Add(fy_1492, fh_1493)))).S("V").N(H517(ToNum(Add(fy_1492, ((V)(6D)))))).S("L").N(H517(ToNum(Add(x_1511, ((V)(6D)))))).S(" ").N(H517(ToNum(fy_1492))).S("L").N(H517(ToNum(Add(x_1511, ((V)(12D)))))).S(" ").N(H517(ToNum(Add(fy_1492, ((V)(6D)))))).S("V").N(H517(ToNum(Add(fy_1492, fh_1493)))).S("Z");
if (((i_1512 % 2D) == 0D)) {
gr_1504.S("M").N(H517(ToNum(Add(x_1511, ((V)(5D)))))).S(" ").N(H517(ToNum(Add(fy_1492, ((V)(14D)))))).S("v").N(H517(Min((ToNum(fh_1493) - 20D), (10D + (i_1512 % 7D)))));
}
x_1511 = Add(x_1511, ((V)(18D)));
i_1512++;
}
}
Call(P_34, V.Undef, g_1489, ((V)(d_1503.Str)), ((V)("#ecdcbc")), Lit(ref _sh[74], _ln[74], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_34, V.Undef, g_1489, ((V)(gr_1504.Str)), ((V)("none")), Lit(ref _sh[75], _ln[75], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 6, "", true), ref _ic778[353]);
SetC(ST_32, "lawn", Fn((V _arrowThis1526, int _argc1514, V g_1520, V x0_1521, V x1_1522, V y0_1523, V[] _rest1515) => {
MC[] _mc1535 = _mc;
IC[] _ic1533 = _ic;
V rnd_1527 = default;
double w_1528 = 0;
double kw_1529 = 0;
V kk_1530 = default;
JsStrBuf d_1531 = null;
V y1_1524 = default;
V o_1525 = default;
y1_1524 = (_argc1514 > 4 ? _rest1515[0] : V.Undef);
o_1525 = (_argc1514 > 5 ? _rest1515[1] : V.Undef);
o_1525 = (o_1525 is var _t1532 && Truthy(_t1532) ? _t1532 : NewObj(0).V);
rnd_1527 = InvokeC(ST_32, "rnd", ref _mc1535[154], (GetC(o_1525, "seed", ref _ic1533[354]) is var _t1534 && Truthy(_t1534) ? _t1534 : ((V)(7D))));
w_1528 = (ToNum(x1_1522) - ToNum(x0_1521));
kw_1529 = (w_1528 / 780D);
kk_1530 = Fn((V _arrowThis1543, int _argc1536, V y_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
return ((V)((0.6 + (((ToNum(y_1542) - ToNum(y0_1523)) / Max(1D, (ToNum(y1_1524) - ToNum(y0_1523)))) * 0.8))));
}, 1, "", true);
d_1531 = JsStrBuf.Local("");
{
double i_1544 = 0;
double n_1545 = 0;
i_1544 = 0D;
n_1545 = Round((ToNum((GetC(o_1525, "blades", ref _ic1533[355]) is var _t1546 && Truthy(_t1546) ? _t1546 : ((V)(60D)))) * kw_1529));
while (true) {
if (!((i_1544 < n_1545))) break;
V x_1548 = default;
V y_1549 = default;
V k_1550 = default;
x_1548 = Add(x0_1521, ((V)((ToNum(Call(rnd_1527, V.Undef)) * w_1528))));
y_1549 = Add(Add(y0_1523, ((V)(6D))), ((V)((ToNum(Call(rnd_1527, V.Undef)) * ((ToNum(y1_1524) - ToNum(y0_1523)) - 6D)))));
k_1550 = Call(kk_1530, V.Undef, y_1549);
d_1531.S("M").N(H517((ToNum(x_1548) - (3D * ToNum(k_1550))))).S(" ").N(H517((ToNum(y_1549) - (6D * ToNum(k_1550))))).S("L").N(H517((ToNum(x_1548) - (1D * ToNum(k_1550))))).S(" ").N(H517(ToNum(y_1549))).S("M").N(H517(ToNum(Add(x_1548, ((V)((0.4 * ToNum(k_1550)))))))).S(" ").N(H517((ToNum(y_1549) - (8D * ToNum(k_1550))))).S("L").N(H517(ToNum(x_1548))).S(" ").N(H517(ToNum(y_1549))).S("M").N(H517(ToNum(Add(x_1548, ((V)((3.2 * ToNum(k_1550)))))))).S(" ").N(H517((ToNum(y_1549) - (5.5 * ToNum(k_1550))))).S("L").N(H517(ToNum(Add(x_1548, ((V)((1D * ToNum(k_1550)))))))).S(" ").N(H517(ToNum(y_1549)));
i_1544++;
}
}
Call(P_34, V.Undef, g_1520, ((V)(d_1531.Str)), ((V)("none")), Lit(ref _sh[76], _ln[76], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
if (!SEq(GetC(o_1525, "flowers", ref _ic1533[356]), (false ? V.True : V.False))) {
{
double i_1551 = 0;
double n_1552 = 0;
i_1551 = 0D;
n_1552 = Round((14D * kw_1529));
while (true) {
if (!((i_1551 < n_1552))) break;
V x_1554 = default;
V y_1555 = default;
V k_1556 = default;
V c_1557 = default;
JsStrBuf f_1558 = null;
x_1554 = Add(x0_1521, ((V)((ToNum(Call(rnd_1527, V.Undef)) * w_1528))));
y_1555 = Add(Add(y0_1523, ((V)(12D))), ((V)((ToNum(Call(rnd_1527, V.Undef)) * ((ToNum(y1_1524) - ToNum(y0_1523)) - 24D)))));
k_1556 = Add(Call(kk_1530, V.Undef, y_1555), ((V)(0.1)));
c_1557 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1551 % 4D));
f_1558 = JsStrBuf.Local("");
{
double j_1559 = 0;
j_1559 = 0D;
while (true) {
if (!((j_1559 < 5D))) break;
f_1558.V(Call(C_33, V.Undef, Add(x_1554, ((V)(((FdLibm.Cos((j_1559 * 1.2566)) * 2.6) * ToNum(k_1556))))), Add(y_1555, ((V)(((FdLibm.Sin((j_1559 * 1.2566)) * 2.6) * ToNum(k_1556))))), ((V)((1.9 * ToNum(k_1556))))));
j_1559++;
}
}
Call(P_34, V.Undef, g_1520, ((V)(f_1558.Str)), c_1557);
Call(P_34, V.Undef, g_1520, Call(C_33, V.Undef, x_1554, y_1555, ((V)((1.3 * ToNum(k_1556))))), ((V)("#ffb84a")));
i_1551++;
}
}
}
if (SEq(GetC(o_1525, "bits", ref _ic1533[357]), (false ? V.True : V.False))) {
return default;
}
{
double i_1561 = 0;
double n_1562 = 0;
i_1561 = 0D;
n_1562 = Max(1D, Round((4D * kw_1529)));
while (true) {
if (!((i_1561 < n_1562))) break;
V sx_1564 = default;
V u_1565 = default;
V y_1566 = default;
double k_1567 = 0;
sx_1564 = Add(x0_1521, ((V)(((((i_1561 + 0.5) + ((ToNum(Call(rnd_1527, V.Undef)) - 0.5) * 0.6)) * w_1528) / n_1562))));
u_1565 = Call(rnd_1527, V.Undef);
y_1566 = Add(Add(y0_1523, ((V)(10D))), ((V)((ToNum(u_1565) * ((ToNum(y1_1524) - ToNum(y0_1523)) - 18D)))));
k_1567 = (1.5 + (ToNum(u_1565) * 0.9));
Call(P_34, V.Undef, g_1520, ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(sx_1564) - (7D * k_1567)))).S(" ").N(H517(ToNum(y_1566))).S("Q").N(H517((ToNum(sx_1564) - (6D * k_1567)))).S(" ").N(H517((ToNum(y_1566) - (6D * k_1567)))).S(" ").N(H517(ToNum(sx_1564))).S(" ").N(H517((ToNum(y_1566) - (6D * k_1567)))).S("Q").N(H517(ToNum(Add(sx_1564, ((V)((7D * k_1567))))))).S(" ").N(H517((ToNum(y_1566) - (6D * k_1567)))).S(" ").N(H517(ToNum(Add(sx_1564, ((V)((7D * k_1567))))))).S(" ").N(H517(ToNum(y_1566))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[77], _ln[77], ((V)("#6f757d")), ((V)(0.8))));
Call(P_34, V.Undef, g_1520, ((V)(JsStrBuf.Begin().S("M").N(H517((ToNum(sx_1564) - (4D * k_1567)))).S(" ").N(H517((ToNum(y_1566) - (3.6 * k_1567)))).S("Q").N(H517(ToNum(sx_1564))).S(" ").N(H517((ToNum(y_1566) - (5.6 * k_1567)))).S(" ").N(H517(ToNum(Add(sx_1564, ((V)((3D * k_1567))))))).S(" ").N(H517((ToNum(y_1566) - (4.4 * k_1567)))).End())), ((V)("none")), Lit(ref _sh[78], _ln[78], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
i_1561++;
}
}
return default;
}, 6, "", true), ref _ic778[358]);
SetC(YG_12, "yard", Fn((V _self1568, int _argc1569, V p_1575, V o_1576, V _a1573, V _a1574, V[] _rest1570) => {
MC[] _mc1599 = _mc;
IC[] _ic1581 = _ic;
V hz_1577 = default;
double kw_1578 = 0;
double kt_1579 = 0;
if (_self1568.IsNullish) _self1568 = GlobalV;
o_1576 = (o_1576 is var _t1580 && Truthy(_t1580) ? _t1580 : NewObj(0).V);
hz_1577 = (GetC(o_1576, "hz", ref _ic1581[359]) is var _t1582 && Truthy(_t1582) ? _t1582 : ((V)(250D)));
kw_1578 = (W_10 / 360D);
kt_1579 = H1583((ToNum(hz_1577) / 220D), 0.5, 1D);
if (!SEq(GetC(o_1576, "sky", ref _ic1581[360]), (false ? V.True : V.False))) {
Invoke(ST_32, "sky", p_1575, ((V)((-20D))), Add(hz_1577, ((V)(20D))), ((V)((W_10 * 0.6))), ((V)((ToNum(hz_1577) * 0.28))), ((V)(kt_1579)));
InvokeC(((kw_1578 > 1.5) ? Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))) : Arr(Arr(((V)(60D)), ((V)(50D)), ((V)(0.8))), Arr(((V)(270D)), ((V)(34D)), ((V)(0.7))))), "forEach", ref _mc1599[156], Fn((V _arrowThis1597, int _argc1584, V _a1586, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
MC[] _mc1598 = _mc;
V x_1592 = default;
V y_1594 = default;
V k_1596 = default;
{ V _t1590 = ListOf(_a1586);
{ V _t1591 = GetIdx(_t1590, 0D);
x_1592 = _t1591; }
{ V _t1593 = GetIdx(_t1590, 1D);
y_1594 = _t1593; }
{ V _t1595 = GetIdx(_t1590, 2D);
k_1596 = _t1595; }
}
return InvokeC(ST_32, "cloud", ref _mc1598[155], p_1575, x_1592, ((V)(((ToNum(y_1594) * ToNum(hz_1577)) / 250D))), ((V)((ToNum(k_1596) * Max(0.7, kt_1579)))));
}, 1, "", true));
}
if (!SEq(GetC(o_1576, "trees", ref _ic1581[361]), (false ? V.True : V.False))) {
double fy_1600 = 0;
fy_1600 = (ToNum(hz_1577) - 34D);
Call(P_34, V.Undef, p_1575, ((V)(JsStrBuf.Begin().S("M-10 ").N(H517(ToNum(hz_1577))).S("V").N(H517((ToNum(hz_1577) - (16D * kt_1579)))).S("Q").N(H517((W_10 * 0.25))).S(" ").N(H517((ToNum(hz_1577) - (28D * kt_1579)))).S(" ").N(H517((W_10 * 0.5))).S(" ").N(H517((ToNum(hz_1577) - (17D * kt_1579)))).S("T").N(H517((W_10 + 10D))).S(" ").N(H517((ToNum(hz_1577) - (16D * kt_1579)))).S("V").N(H517(ToNum(hz_1577))).S("Z").End())), ((V)("#cfe7bf")));
Invoke(ST_32, "trees", p_1575, ((V)(40D)), ((V)((W_10 + 30D))), ((V)((ToNum(hz_1577) - (12D * kt_1579)))), ((V)((115D * kt_1579))), ((V)((0.5 * kt_1579))), GetC(ST_32, "PALE", ref _ic1581[362]), ((V)(11D)));
Invoke(ST_32, "trees", p_1575, ((V)(60D)), ((V)((W_10 + 40D))), ((V)(Min(ToNum(Add(hz_1577, ((V)(2D)))), (fy_1600 + 26D)))), ((V)((170D * kt_1579))), ((V)(kt_1579)), GetC(ST_32, "LIVE", ref _ic1581[363]), ((V)(5D)));
}
if (!SEq(GetC(o_1576, "fence", ref _ic1581[364]), (false ? V.True : V.False))) {
Invoke(ST_32, "fence", p_1575, ((V)((-10D))), ((V)((W_10 + 10D))), ((V)((ToNum(hz_1577) - 34D))), ((V)(36D)));
}
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), hz_1577, ((V)((W_10 + 40D))), ((V)(((H_11 - ToNum(hz_1577)) + 20D))), ((V)("url(#ygGrassS)"))), p_1575);
Invoke(ST_32, "lawn", p_1575, ((V)((-10D))), ((V)((W_10 + 10D))), hz_1577, ((V)(H_11)), Lit(ref _sh[80], _ln[80], GetC(o_1576, "flowers", ref _ic1581[365]), GetC(o_1576, "bits", ref _ic1581[366]), ((V)(60D))));
return default;
}, 2, "", false), ref _ic778[367]);
Call(Fn((V _self1601, int _argc1602, V _a1604, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
MC[] _mc1610 = _mc;
IC[] _ic1609 = _ic;
V st_1608 = default;
if (_self1601.IsNullish) _self1601 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1609[368]), "getElementById", ref _mc1610[157], ((V)("yg-land-css"))))) {
return default;
}
st_1608 = InvokeC(GV("document", ref _ic1609[369]), "createElement", ref _mc1610[158], ((V)("style")));
SetC(st_1608, "id", ((V)("yg-land-css")), ref _ic1609[370]);
SetC(st_1608, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")), ref _ic1609[371]);
InvokeC(GetC(GV("document", ref _ic1609[372]), "head", ref _ic1609[373]), "appendChild", ref _mc1610[159], st_1608);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1611, int _argc1612, V _a1614, V _a1615, V _a1616, V _a1617, V[] _rest1613) => {
MC[] _mc1620 = _mc;
IC[] _ic1619 = _ic;
V st_1618 = default;
if (_self1611.IsNullish) _self1611 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1619[374]), "getElementById", ref _mc1620[160], ((V)("yg-v2-css"))))) {
return default;
}
st_1618 = InvokeC(GV("document", ref _ic1619[375]), "createElement", ref _mc1620[161], ((V)("style")));
SetC(st_1618, "id", ((V)("yg-v2-css")), ref _ic1619[376]);
SetC(st_1618, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())), ref _ic1619[377]);
InvokeC(GetC(GV("document", ref _ic1619[378]), "head", ref _ic1619[379]), "appendChild", ref _mc1620[162], st_1618);
return default;
}, 0, "css", false), V.Undef);
pid_36 = 0D;
SetC(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))), ref _ic778[380]);
thumb_40 = Fn((V _arrowThis1628, int _argc1621, V c_1627, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
MC[] _mc1632 = _mc;
IC[] _ic1631 = _ic;
V R_1629 = default;
V s_1630 = default;
R_1629 = GetC(GV("window", ref _ic1631[381]), "SquishSquad", ref _ic1631[382]);
s_1630 = InvokeC(R_1629, "src", ref _mc1632[163], GetC(c_1627, "id", ref _ic1631[383]));
return ((GetC(GV("window", ref _ic1631[384]), "SQ_THUMBS", ref _ic1631[385]) is var _t1633 && !Truthy(_t1633) ? _t1633 : GetK(GetC(GV("window", ref _ic1631[386]), "SQ_THUMBS", ref _ic1631[387]), s_1630)) is var _t1634 && Truthy(_t1634) ? _t1634 : s_1630);
return default;
}, 1, "", true);
SetC(YG_12, "mount", Fn((V _self1635, int _argc1636, V el_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
MC[] _mc1785 = _mc;
IC[] _ic1758 = _ic;
V root_1643 = default;
V app_1644 = default;
V stop_1645 = default;
V hubC_1646 = default;
V frame_1647 = default;
V hubEl_1648 = default;
V drawHub_1649 = default;
if (_self1635.IsNullish) _self1635 = GlobalV;
drawHub_1649 = Fn((V _self1650, int _argc1651, V _a1653, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
MC[] _mc1665 = _mc;
IC[] _ic1666 = _ic;
V pc_1657 = default;
V head_1658 = default;
V mute_1659 = default;
V me_1660 = default;
V meSt_1661 = default;
V meTx_1662 = default;
V strip_1663 = default;
V grid_1664 = default;
if (_self1650.IsNullish) _self1650 = GlobalV;
if (Truthy(hubC_1646)) {
InvokeC(hubC_1646, "destroy", ref _mc1665[164]);
hubC_1646 = V.Null;
}
SetC(hubEl_1648, "innerHTML", ((V)("")), ref _ic1666[388]);
pc_1657 = Call(playerC_39, V.Undef);
head_1658 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[81], _ln[81], ((V)("yg-hhead"))), hubEl_1648);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[82], _ln[82], ((V)("yg-htitle"))), head_1658, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[83], _ln[83], ((V)("yg-hsub"))), head_1658, ((V)("Play with the games in your backyard")));
mute_1659 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[84], _ln[84], ((V)("yg-mute")), ((V)("Sound on or off")), Fn((V _arrowThis1673, int _argc1667, V _a1669, V _a1670, V _a1671, V _a1672, V[] _rest1668) => {
MC[] _mc1675 = _mc;
IC[] _ic1674 = _ic;
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic1674[389]), "setItem", ref _mc1675[165], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1676) {
V e_1677 = default;
e_1677 = Caught(_ex1676);

}
SetC(mute_1659, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))), ref _ic1674[390]);
return default;
}, 0, "onclick", true)), head_1658, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1660 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[85], _ln[85], ((V)("yg-me"))), hubEl_1648);
meSt_1661 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[86], _ln[86], ((V)("yg-me-st"))), me_1660);
meTx_1662 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[87], _ln[87], ((V)("yg-me-tx"))), me_1660);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[88], _ln[88], ((V)("yg-me-k"))), meTx_1662, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[89], _ln[89], ((V)("yg-me-n"))), meTx_1662, (Truthy(pc_1657) ? GetC(pc_1657, "name", ref _ic1666[391]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[90], _ln[90], ((V)("yg-me-h"))), meTx_1662, ((V)("Pick anyone below")));
if (Truthy(pc_1657)) {
hubC_1646 = InvokeC(YG_12, "creature", ref _mc1665[166], meSt_1661, GetC(pc_1657, "key", ref _ic1666[392]), Lit(ref _sh[91], _ln[91], ((V)((W_10 / 2D))), ((V)((H_11 * 0.92))), ((V)((H_11 * 0.95))), ((V)(1D))));
OpSetC(GetC(GetC(hubC_1646, "host", ref _ic1666[393]), "style", ref _ic1666[394]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")), ref _ic1666[395]);
InvokeC(hubC_1646, "play", ref _mc1665[167], ((V)("happy")));
Call(GV("setTimeout", ref _ic1666[396]), V.Undef, Fn((V _arrowThis1693, int _argc1687, V _a1689, V _a1690, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1694 = _mc;
return (hubC_1646 is var _t1695 && !Truthy(_t1695) ? _t1695 : InvokeC(hubC_1646, "play", ref _mc1694[169], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1663 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[92], _ln[92], ((V)("yg-strip")), ((V)("list"))), hubEl_1648);
InvokeC(Call(roster_38, V.Undef), "forEach", ref _mc1665[171], Fn((V _arrowThis1703, int _argc1696, V c_1702, V _a1699, V _a1700, V _a1701, V[] _rest1697) => {
IC[] _ic1705 = _ic;
V b_1704 = default;
b_1704 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[93], _ln[93], ((V)(string.Concat("yg-pick", (Truthy((pc_1657 is var _t1706 && !Truthy(_t1706) ? _t1706 : (SEq(GetC(c_1702, "id", ref _ic1705[397]), GetC(pc_1657, "id", ref _ic1705[398])) ? V.True : V.False))) ? " on" : "")))), GetC(c_1702, "name", ref _ic1705[399]), GetC(c_1702, "name", ref _ic1705[400]), ((V)("listitem")), Fn((V _arrowThis1713, int _argc1707, V _a1709, V _a1710, V _a1711, V _a1712, V[] _rest1708) => {
MC[] _mc1715 = _mc;
IC[] _ic1714 = _ic;
SetC(SAVE_23, "player", GetC(c_1702, "id", ref _ic1714[401]), ref _ic1714[402]);
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _mc1715[170]);
Call(drawHub_1649, V.Undef);
return default;
}, 0, "onclick", true)), strip_1663);
Call(D_14, V.Undef, ((V)("img")), Lit(ref _sh[94], _ln[94], Call(thumb_40, V.Undef, c_1702), ((V)("")), ((V)("lazy"))), b_1704);
return default;
}, 1, "", true));
Call(GV("setTimeout", ref _ic1666[411]), V.Undef, Fn((V _arrowThis1732, int _argc1726, V _a1728, V _a1729, V _a1730, V _a1731, V[] _rest1727) => {
MC[] _mc1733 = _mc;
IC[] _ic1734 = _ic;
V on_1723 = default;
on_1723 = InvokeC(strip_1663, "querySelector", ref _mc1733[173], ((V)(".on")));
if (Truthy(on_1723)) {
SetC(strip_1663, "scrollLeft", ((V)(((ToNum(GetC(on_1723, "offsetLeft", ref _ic1734[407])) - (ToNum(GetC(strip_1663, "clientWidth", ref _ic1734[408])) / 2D)) + (ToNum(GetC(on_1723, "offsetWidth", ref _ic1734[409])) / 2D)))), ref _ic1734[410]);
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1664 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[95], _ln[95], ((V)("yg-grid"))), hubEl_1648);
InvokeC(GetC(YG_12, "GAMES", ref _ic1666[425]), "forEach", ref _mc1665[177], Fn((V _arrowThis1742, int _argc1735, V G_1741, V _a1738, V _a1739, V _a1740, V[] _rest1736) => {
MC[] _mc1757 = _mc;
IC[] _ic1745 = _ic;
V b_1743 = default;
V ic_1744 = default;
b_1743 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[96], _ln[96], ((V)("yg-gcard")), ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1741, "color", ref _ic1745[412]) is var _t1746 && Truthy(_t1746) ? _t1746 : ((V)("#ff8a3d")))).End())), Fn((V _arrowThis1753, int _argc1747, V _a1749, V _a1750, V _a1751, V _a1752, V[] _rest1748) => {
MC[] _mc1754 = _mc;
InvokeC(SFX_30, "pop", ref _mc1754[174]);
InvokeC(app_1644, "play", ref _mc1754[175], G_1741);
return default;
}, 0, "onclick", true)), grid_1664);
ic_1744 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[97], _ln[97], ((V)("yg-gic"))), b_1743);
SetC(ic_1744, "innerHTML", (GetC(G_1741, "icon", ref _ic1745[413]) is var _t1755 && Truthy(_t1755) ? _t1755 : ((V)(""))), ref _ic1745[414]);
if (Truthy((GetC(ic_1744, "firstChild", ref _ic1745[415]) is var _t1756 && !Truthy(_t1756) ? _t1756 : GetC(GetC(ic_1744, "firstChild", ref _ic1745[416]), "setAttribute", ref _ic1745[417])))) {
InvokeC(GetC(ic_1744, "firstChild", ref _ic1745[418]), "setAttribute", ref _mc1757[176], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[98], _ln[98], ((V)("yg-gname"))), b_1743, GetC(G_1741, "name", ref _ic1745[419]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[99], _ln[99], ((V)("yg-gitem"))), b_1743, GetC(G_1741, "item", ref _ic1745[420]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[100], _ln[100], ((V)("yg-gbest"))), b_1743, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic1745[423]), GetC(G_1741, "id", ref _ic1745[424]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic1745[421]), GetC(G_1741, "id", ref _ic1745[422]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[101], _ln[101], ((V)("yg-foot"))), hubEl_1648, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
SetC(el_1642, "innerHTML", ((V)("")), ref _ic1758[426]);
root_1643 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[102], _ln[102], ((V)("yg-root"))), el_1642);
app_1644 = Lit(ref _sh[103], _ln[103], root_1643);
stop_1645 = V.Null;
hubC_1646 = V.Null;
frame_1647 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[104], _ln[104], ((V)("yg-frame"))), root_1643);
SetC(app_1644, "frame", frame_1647, ref _ic1758[427]);
SetC(app_1644, "stage", Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[105], _ln[105], ((V)("yg-stage"))), frame_1647), ref _ic1758[428]);
hubEl_1648 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[106], _ln[106], ((V)("yg-hubwrap"))), frame_1647);
SetC(app_1644, "hub", Fn((V _arrowThis1765, int _argc1759, V _a1761, V _a1762, V _a1763, V _a1764, V[] _rest1760) => {
MC[] _mc1767 = _mc;
IC[] _ic1766 = _ic;
if (Truthy(stop_1645)) {
Call(stop_1645, V.Undef);
stop_1645 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
SetC(YG_12, "W", ((V)(W_10)), ref _ic1766[429]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic1766[430]);
InvokeC(GetC(frame_1647, "classList", ref _ic1766[431]), "remove", ref _mc1767[178], ((V)("yg-port")));
SetC(GetC(app_1644, "stage", ref _ic1766[432]), "innerHTML", ((V)("")), ref _ic1766[433]);
SetC(GetC(GetC(app_1644, "stage", ref _ic1766[434]), "style", ref _ic1766[435]), "display", ((V)("none")), ref _ic1766[436]);
SetC(GetC(hubEl_1648, "style", ref _ic1766[437]), "display", ((V)("")), ref _ic1766[438]);
Call(drawHub_1649, V.Undef);
return default;
}, 0, "", true), ref _ic1758[439]);
SetC(app_1644, "play", Fn((V _arrowThis1775, int _argc1768, V G_1774, V _a1771, V _a1772, V _a1773, V[] _rest1769) => {
MC[] _mc1776 = _mc;
IC[] _ic1777 = _ic;
if (Truthy(stop_1645)) {
Call(stop_1645, V.Undef);
stop_1645 = V.Null;
}
if (Truthy(hubC_1646)) {
InvokeC(hubC_1646, "destroy", ref _mc1776[179]);
hubC_1646 = V.Null;
}
InvokeC(GetC(frame_1647, "classList", ref _ic1777[441]), "toggle", ref _mc1776[180], ((V)("yg-port")), (!(Truthy(GetC(G_1774, "land", ref _ic1777[440]))) ? V.True : V.False));
SetC(GetC(hubEl_1648, "style", ref _ic1777[442]), "display", ((V)("none")), ref _ic1777[443]);
SetC(GetC(GetC(app_1644, "stage", ref _ic1777[444]), "style", ref _ic1777[445]), "display", ((V)("")), ref _ic1777[446]);
stop_1645 = Call(run_37, V.Undef, app_1644, G_1774);
return default;
}, 1, "", true), ref _ic1758[447]);
SetC(YG_12, "_hub", Fn((V _arrowThis1784, int _argc1778, V _a1780, V _a1781, V _a1782, V _a1783, V[] _rest1779) => {
if (!(Truthy(stop_1645))) {
Call(drawHub_1649, V.Undef);
}
return default;
}, 0, "", true), ref _ic1758[448]);
SetC(YG_12, "_app", app_1644, ref _ic1758[449]);
InvokeC(app_1644, "hub", ref _mc1785[181]);
return app_1644;
return default;
}, 1, "", false), ref _ic778[450]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
