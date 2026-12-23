// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H532(double v_533) { return (Round((v_533 * 100D)) / 100D); }
        // cl (yard-games.js:21), called directly
        static double H1598(double v_852, double a_853, double b_854) { return ((v_852 < a_853) ? a_853 : ((v_852 > b_854) ? b_854 : v_852)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(460);
_mc = NewMC(183);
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
MC[] _mc971 = _mc;
IC[] _ic793 = _ic;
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
V cntB_c = Truthy(Get(YG_12, "countBest")) ? Invoke(YG_12, "countBest", SAVE_23, Get(G_107, "id")) : V.Null;   // (before this round's points are kept: Hoop Climb's old best comes from them)
best_156 = (GetK(GetC(SAVE_23, "best", ref _ic161[20]), GetC(G_107, "id", ref _ic161[21])) is var _t162 && Truthy(_t162) ? _t162 : ((V)(0D)));
nb_157 = (Gt(score_128, best_156) ? V.True : V.False);
if (Truthy(nb_157)) {
SetK(GetC(SAVE_23, "best", ref _ic161[22]), GetC(G_107, "id", ref _ic161[23]), score_128);
}
// (2026-12-23, the user) the card's number and its best are what was done ("12 baskets": yard-host.js YardGames.count), not the
// points, which the player never sees; the points' best stays in `best` (the achievements read it), the counts' in `counts`
V cnt_c = Truthy(Get(YG_12, "count")) ? Invoke(YG_12, "count", Get(G_107, "id"), Get(extra_155, "sub")) : V.Null;
if (Truthy(cnt_c)) {
if (!Truthy(Get(SAVE_23, "counts"))) SetK(SAVE_23, ((V)("counts")), NewObj(0).V);
best_156 = cntB_c;
nb_157 = (Gt(Get(cnt_c, "n"), best_156) ? V.True : V.False);
if (Truthy(nb_157)) SetK(Get(SAVE_23, "counts"), Get(G_107, "id"), Get(cnt_c, "n"));
extra_155 = Object_assign(NewObj(0).V, extra_155);
SetK(extra_155, ((V)("sub")), Get(cnt_c, "sub"));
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
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[4], _ln[4], ((V)("yg-res-score"))), card_159, (Truthy(cnt_c) ? Get(cnt_c, "text") : ((V)(ToStrS(score_128)))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[5], _ln[5], ((V)("yg-res-sub"))), card_159, ((V)(string.Concat((Truthy(GetC(extra_155, "sub", ref _ic161[35])) ? JsStrBuf.Begin().V(GetC(extra_155, "sub", ref _ic161[34])).S(" \u00b7 ").End() : ""), (Truthy(nb_157) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_156).End())))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[6], _ln[6], ((V)("yg-res-coins"))), card_159, ((V)(JsStrBuf.Begin().S("+").N(Truthy(Get(YG_12, "earned")) && Invoke(YG_12, "earned", Get(G_107, "id")) is var earn_c && !earn_c.IsNullish ? ToNum(earn_c) : Max(1D, Round((ToNum(score_128) * ToNum((GetC(G_107, "coinK", ref _ic161[36]) is var _t178 && Truthy(_t178) ? _t178 : ((V)(1D)))))))).S(" coins (preview)").End())));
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
if (Truthy(Get(YG_12, "earned"))) { V earn_c = Invoke(YG_12, "earned", Get(G_107, "id")); if (!earn_c.IsNullish) return earn_c; }   // (2026-12-23: the round's coins as it wins them, yard-host.js YardGames.pay)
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
if (GtN(GetLen(creatures_134), 2D)) {
InvokeC(creatures_134, "forEach", ref _mc357[52], Fn((V _arrowThis366, int _argc358, V x_364, V i_365, V _a362, V _a363, V[] _rest359) => {
IC[] _ic367 = _ic;
if (Truthy((GetC(x_364, "I", ref _ic367[133]) is var _t368 && !Truthy(_t368) ? _t368 : (!SEq(GetC(x_364, "key", ref _ic367[134]), GetC(pl_109, "key", ref _ic367[135])) ? V.True : V.False)))) {
SetC(GetC(x_364, "I", ref _ic367[136]), "sqEvery", ((V)(2D)), ref _ic367[137]);
SetC(GetC(x_364, "I", ref _ic367[138]), "sqK", i_365, ref _ic367[139]);
}
return default;
}, 2, "", true));
}
return c_356;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self369, int _argc370, V n_376, V _a373, V _a374, V _a375, V[] _rest371) => {
MC[] _mc398 = _mc;
IC[] _ic401 = _ic;
V pool_377 = default;
V @out_378 = default;
if (_self369.IsNullish) _self369 = GlobalV;
pool_377 = InvokeC(InvokeC(Call(roster_38, V.Undef), "map", ref _mc398[53], Fn((V _arrowThis396, int _argc389, V c_395, V _a392, V _a393, V _a394, V[] _rest390) => {
IC[] _ic397 = _ic;
return GetC(c_395, "key", ref _ic397[141]);
}, 1, "", true)), "filter", ref _mc398[54], Fn((V _arrowThis386, int _argc379, V k_385, V _a382, V _a383, V _a384, V[] _rest380) => {
IC[] _ic387 = _ic;
return (k_385 is var _t388 && !Truthy(_t388) ? _t388 : (!SEq(k_385, GetC(pl_109, "key", ref _ic387[140])) ? V.True : V.False));
}, 1, "", true));
@out_378 = Arr();
while (Truthy(((Lt(GetLen(@out_378), (n_376 is var _t399 && Truthy(_t399) ? _t399 : ((V)(1D)))) ? V.True : V.False) is var _t400 && !Truthy(_t400) ? _t400 : GetLen(pool_377)))) {
PushC(@out_378, ref _mc398[57], GetI(InvokeC(pool_377, "splice", ref _mc398[56], ((V)(System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic401[142]), "random", ref _mc398[55])) * ToNum(GetLen(pool_377)))))), ((V)(1D))), 0));
}
return (Truthy(n_376) ? @out_378 : GetI(@out_378, 0));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self402, int _argc403, V key_409, V _a406, V _a407, V _a408, V[] _rest404) => {
MC[] _mc422 = _mc;
IC[] _ic421 = _ic;
V c_410 = default;
if (_self402.IsNullish) _self402 = GlobalV;
c_410 = (R_108 is var _t423 && !Truthy(_t423) ? _t423 : InvokeC(GetC(R_108, "ROSTER", ref _ic421[144]), "find", ref _mc422[58], Fn((V _arrowThis418, int _argc411, V x_417, V _a414, V _a415, V _a416, V[] _rest412) => {
IC[] _ic419 = _ic;
return (x_417 is var _t420 && !Truthy(_t420) ? _t420 : (SEq(GetC(x_417, "key", ref _ic419[143]), key_409) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_410) ? GetC(c_410, "name", ref _ic421[145]) : key_409);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self424, int _argc425, V _a427, V _a428, V _a429, V _a430, V[] _rest426) => {
if (_self424.IsNullish) _self424 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("add", Fn((V _self431, int _argc432, V n_438, V x_439, V y_440, V txt_441, V[] _rest433) => {
MC[] _mc443 = _mc;
V col_442 = default;
if (_self431.IsNullish) _self431 = GlobalV;
col_442 = (_argc432 > 4 ? _rest433[0] : V.Undef);
score_128 = ((V)(Max(0D, ToNum(Add(score_128, n_438)))));
Call(showCoins_138, V.Undef);
if (Truthy(txt_441)) {
InvokeC(ctx_139, "toast", ref _mc443[59], txt_441, x_439, y_440, col_442);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self444, int _argc445, V n_451, V _a448, V _a449, V _a450, V[] _rest446) => {
if (_self444.IsNullish) _self444 = GlobalV;
score_128 = n_451;
Call(showCoins_138, V.Undef);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self452, int _argc453, V s_459, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc462 = _mc;
IC[] _ic460 = _ic;
if (_self452.IsNullish) _self452 = GlobalV;
if (Truthy((GetC(G_107, "dur", ref _ic460[146]) is var _t461 && !Truthy(_t461) ? _t461 : playing_127))) {
left_129 = Add(left_129, s_459);
InvokeC(GetC(tmP_123, "classList", ref _ic460[147]), "remove", ref _mc462[60], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self463, int _argc464, V txt_470, V icon_471, V _a468, V _a469, V[] _rest465) => {
MC[] _mc474 = _mc;
IC[] _ic472 = _ic;
if (_self463.IsNullish) _self463 = GlobalV;
SetC(tmP_123, "textContent", txt_470, ref _ic472[148]);
SetC(GetC(tmP_123, "style", ref _ic472[149]), "display", ((V)((Truthy(txt_470) ? "" : "none"))), ref _ic472[150]);
InvokeC(tmP_123, "setAttribute", ref _mc474[61], ((V)("data-icon")), (icon_471 is var _t473 && Truthy(_t473) ? _t473 : ((V)(""))));
return default;
}, 2, "timer", false)).Put("hearts", Fn((V _self475, int _argc476, V n_482, V _a479, V _a480, V _a481, V[] _rest477) => {
MC[] _mc487 = _mc;
IC[] _ic483 = _ic;
if (_self475.IsNullish) _self475 = GlobalV;
if (Truthy((((GetC(GV("window", ref _ic483[151]), "__ygGod", ref _ic483[152]) is var _t484 && !Truthy(_t484) ? _t484 : (!hearts_136.IsNullish ? V.True : V.False)) is var _t485 && !Truthy(_t485) ? _t485 : (!n_482.IsNullish ? V.True : V.False)) is var _t486 && !Truthy(_t486) ? _t486 : (Lt(n_482, hearts_136) ? V.True : V.False)))) {
n_482 = hearts_136;
}
hearts_136 = n_482;
InvokeC(hud_115, "setAttribute", ref _mc487[62], ((V)("data-hearts")), ((V)((n_482.IsNullish ? "" : ToStrS(n_482)))));
return default;
}, 1, "hearts", false)).Getter("heartsLeft", Fn((V _self488, int _argc489, V _a491, V _a492, V _a493, V _a494, V[] _rest490) => {
if (_self488.IsNullish) _self488 = GlobalV;
return hearts_136;
return default;
}, 0, "heartsLeft", false)).Put("hint", Fn((V _self495, int _argc496, V t_502, V _a499, V _a500, V _a501, V[] _rest497) => {
IC[] _ic504 = _ic;
if (_self495.IsNullish) _self495 = GlobalV;
SetC(hint_124, "textContent", (t_502 is var _t503 && Truthy(_t503) ? _t503 : ((V)(""))), ref _ic504[153]);
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self505, int _argc506, V _a508, V _a509, V _a510, V _a511, V[] _rest507) => {
if (_self505.IsNullish) _self505 = GlobalV;
return left_129;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self512, int _argc513, V _a515, V _a516, V _a517, V _a518, V[] _rest514) => {
if (_self512.IsNullish) _self512 = GlobalV;
return playing_127;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self519, int _argc520, V txt_526, V x_527, V y_528, V col_529, V[] _rest521) => {
IC[] _ic551 = _ic;
V e_531 = default;
V big_530 = default;
if (_self519.IsNullish) _self519 = GlobalV;
big_530 = (_argc520 > 4 ? _rest521[0] : V.Undef);
e_531 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)(string.Concat("yg-toast", (Truthy(big_530) ? " yg-big" : "")))), ((V)(JsStrBuf.Begin().S("left:").N(H532(((ToNum((x_527.IsNullish ? ((V)((W_10 / 2D))) : x_527)) / W_10) * 100D))).S("%;top:").N(H532(((ToNum((y_528.IsNullish ? ((V)((H_11 * 0.4))) : y_528)) / H_11) * 100D))).S("%;color:").V((col_529 is var _t534 && Truthy(_t534) ? _t534 : ((V)("#ffffff")))).End()))), toastL_125, txt_526);
Call(GV("setTimeout", ref _ic551[154]), V.Undef, Fn((V _arrowThis549, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc550 = _mc;
return InvokeC(e_531, "remove", ref _mc550[64]);
}, 0, "", true), ((V)((Truthy(big_530) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self552, int _argc553, V x_559, V y_560, V kind_561, V n_562, V[] _rest554) => {
MC[] _mc573 = _mc;
IC[] _ic572 = _ic;
V o_563 = default;
if (_self552.IsNullish) _self552 = GlobalV;
o_563 = (_argc553 > 4 ? _rest554[0] : V.Undef);
o_563 = (o_563 is var _t564 && Truthy(_t564) ? _t564 : NewObj(0).V);
{
double i_565 = 0;
i_565 = 0D;
while (true) {
if (!(Lt(((V)(i_565)), (n_562 is var _t567 && Truthy(_t567) ? _t567 : ((V)(10D)))))) break;
V a_568 = default;
double v_569 = 0;
V col_570 = default;
V e_571 = default;
a_568 = Add((!GetC(o_563, "dir", ref _ic572[156]).IsNullish ? GetC(o_563, "dir", ref _ic572[155]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic572[157]), "random", ref _mc573[65])) - 0.5) * ToNum((GetC(o_563, "spread", ref _ic572[158]) is var _t574 && Truthy(_t574) ? _t574 : ((V)(TAU_9))))))));
v_569 = (ToNum((GetC(o_563, "v", ref _ic572[159]) is var _t575 && Truthy(_t575) ? _t575 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(GV("Math", ref _ic572[160]), "random", ref _mc573[66])) * 0.7)));
col_570 = (GetC(o_563, "col", ref _ic572[161]) is var _t576 && Truthy(_t576) ? _t576 : (SEqS(kind_561, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_561, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_565 % 5D)))));
e_571 = ((SEqS(kind_561, "star") || SEqS(kind_561, "spark")) ? Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z")), col_570), (GetC(o_563, "layer", ref _ic572[162]) is var _t577 && Truthy(_t577) ? _t577 : fg_114)) : (SEqS(kind_561, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[44], _ln[44], ((V)((-2.5))), ((V)((-1.5))), ((V)(5D)), ((V)(3D)), col_570), (GetC(o_563, "layer", ref _ic572[163]) is var _t578 && Truthy(_t578) ? _t578 : fg_114)) : Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)((SEqS(kind_561, "dust") ? 4D : 2.6))), col_570, ((V)(0.9))), (GetC(o_563, "layer", ref _ic572[164]) is var _t579 && Truthy(_t579) ? _t579 : fg_114))));
PushC(parts_133, ref _mc573[70], Lit(ref _sh[46], _ln[46], e_571, x_559, y_560, ((V)((FdLibm.Cos(ToNum(a_568)) * v_569))), ((V)((FdLibm.Sin(ToNum(a_568)) * v_569))), (!GetC(o_563, "g", ref _ic572[166]).IsNullish ? GetC(o_563, "g", ref _ic572[165]) : ((V)((SEqS(kind_561, "dust") ? (-20D) : 260D)))), ((V)((ToNum((GetC(o_563, "life", ref _ic572[167]) is var _t580 && Truthy(_t580) ? _t580 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(GV("Math", ref _ic572[168]), "random", ref _mc573[67])) * 0.5))))), ((V)(0D)), ((V)((ToNum(InvokeC(GV("Math", ref _ic572[169]), "random", ref _mc573[68])) * 360D))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic572[170]), "random", ref _mc573[69])) - 0.5) * 600D))), (GetC(o_563, "k", ref _ic572[171]) is var _t581 && Truthy(_t581) ? _t581 : ((V)((SEqS(kind_561, "dust") ? 1.8 : 1D))))));
i_565++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self582, int _argc583, V extra_589, V _a586, V _a587, V _a588, V[] _rest584) => {
IC[] _ic598 = _ic;
if (_self582.IsNullish) _self582 = GlobalV;
if (Truthy(ended_135)) {
return default;
}
ended_135 = (true ? V.True : V.False);
playing_127 = (false ? V.True : V.False);
Call(GV("setTimeout", ref _ic598[176]), V.Undef, Fn((V _arrowThis606, int _argc600, V _a602, V _a603, V _a604, V _a605, V[] _rest601) => {
return Call(results_140, V.Undef, (extra_589 is var _t607 && Truthy(_t607) ? _t607 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_589 is var _t608 && !Truthy(_t608) ? _t608 : (!GetC(extra_589, "delay", ref _ic598[175]).IsNullish ? V.True : V.False))) ? GetC(extra_589, "delay", ref _ic598[174]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis617, int _argc609, V ev_615, V fn_616, V _a613, V _a614, V[] _rest610) => {
return SetK(ctx_139, ((V)(JsStrBuf.Begin().S("_").V(ev_615).End())), fn_616);
}, 2, "on", true)).V;
loop_144 = Fn((V _arrowThis625, int _argc618, V t_624, V _a621, V _a622, V _a623, V[] _rest619) => {
MC[] _mc630 = _mc;
IC[] _ic627 = _ic;
double dt_626 = 0;
if (!(Truthy(alive_126))) {
return default;
}
dt_626 = Min(0.05, (Truthy(last_131) ? ((ToNum(t_624) - ToNum(last_131)) / 1000D) : 0.016));
last_131 = t_624;
if (Truthy((playing_127 is var _t628 && !Truthy(_t628) ? _t628 : GetC(G_107, "dur", ref _ic627[177])))) {
double pl0_629 = 0;
pl0_629 = System.Math.Ceiling(ToNum(left_129));
left_129 = ((V)(Max(0D, (ToNum(left_129) - dt_626))));
if ((((System.Math.Ceiling(ToNum(left_129)) != pl0_629) && LeN(left_129, 5D)) && GtN(left_129, 0D))) {
InvokeC(SFX_30, "tick", ref _mc630[71]);
}
InvokeC(ctx_139, "timer", ref _mc630[72], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_129))).S("s").End())));
InvokeC(GetC(tmP_123, "classList", ref _ic627[178]), "toggle", ref _mc630[73], ((V)("yg-hurry")), (LeN(left_129, 5D) ? V.True : V.False));
if (LeN(left_129, 0D)) {
if (Truthy(GetC(inst_132, "timeUp", ref _ic627[179]))) {
InvokeC(inst_132, "timeUp", ref _mc630[74]);
} else {
InvokeC(ctx_139, "finish", ref _mc630[75]);
}
}
}
try {
InvokeC(inst_132, "update", ref _mc630[76], ((V)(dt_626)), t_624);
} catch (System.Exception _ex631) {
V e_632 = default;
e_632 = Caught(_ex631);
if (!(Truthy(GetC(loop_144, "err", ref _ic627[180])))) {
SetC(loop_144, "err", ((V)(1D)), ref _ic627[181]);
InvokeC(GV("console", ref _ic627[183]), "error", ref _mc630[77], ((V)("YardGames")), GetC(G_107, "id", ref _ic627[182]), e_632);
}
}
{
double i_633 = 0;
i_633 = (ToNum(GetLen(parts_133)) - 1D);
while (true) {
if (!((i_633 >= 0D))) break;
V q_635 = default;
double u_636 = 0;
q_635 = GetIdx(parts_133, i_633);
OpSetC(q_635, "t", 0, ((V)(dt_626)), ref _ic627[184]);
if (Ge(GetC(q_635, "t", ref _ic627[185]), GetC(q_635, "life", ref _ic627[186]))) {
InvokeC(GetC(q_635, "e", ref _ic627[187]), "remove", ref _mc630[78]);
InvokeC(parts_133, "splice", ref _mc630[79], ((V)(i_633)), ((V)(1D)));
goto _cont634;
}
OpSetC(q_635, "vy", 0, ((V)((ToNum(GetC(q_635, "g", ref _ic627[188])) * dt_626))), ref _ic627[189]);
OpSetC(q_635, "x", 0, ((V)((ToNum(GetC(q_635, "vx", ref _ic627[190])) * dt_626))), ref _ic627[191]);
OpSetC(q_635, "y", 0, ((V)((ToNum(GetC(q_635, "vy", ref _ic627[192])) * dt_626))), ref _ic627[193]);
OpSetC(q_635, "rot", 0, ((V)((ToNum(GetC(q_635, "vr", ref _ic627[194])) * dt_626))), ref _ic627[195]);
u_636 = (ToNum(GetC(q_635, "t", ref _ic627[196])) / ToNum(GetC(q_635, "life", ref _ic627[197])));
InvokeC(GetC(q_635, "e", ref _ic627[202]), "setAttribute", ref _mc630[80], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H532(ToNum(GetC(q_635, "x", ref _ic627[198])))).S(" ").N(H532(ToNum(GetC(q_635, "y", ref _ic627[199])))).S(") rotate(").N(Round(ToNum(GetC(q_635, "rot", ref _ic627[200])))).S(") scale(").N(H532(((1D - (u_636 * 0.5)) * ToNum(GetC(q_635, "k", ref _ic627[201]))))).S(")").End())));
InvokeC(GetC(q_635, "e", ref _ic627[203]), "setAttribute", ref _mc630[81], ((V)("opacity")), ((V)(H532((1D - (u_636 * u_636))))));
_cont634: ;
i_633--;
}
}
raf_130 = Call(GV("requestAnimationFrame", ref _ic627[204]), V.Undef, loop_144);
return default;
}, 1, "", true);
pt_145 = Fn((V _arrowThis644, int _argc637, V e_643, V _a640, V _a641, V _a642, V[] _rest638) => {
MC[] _mc646 = _mc;
IC[] _ic647 = _ic;
V r_645 = default;
r_645 = InvokeC(inp_116, "getBoundingClientRect", ref _mc646[82]);
return Lit(ref _sh[47], _ln[47], ((V)((((ToNum(GetC(e_643, "clientX", ref _ic647[205])) - ToNum(GetC(r_645, "left", ref _ic647[206]))) / ToNum(GetC(r_645, "width", ref _ic647[207]))) * W_10))), ((V)((((ToNum(GetC(e_643, "clientY", ref _ic647[208])) - ToNum(GetC(r_645, "top", ref _ic647[209]))) / ToNum(GetC(r_645, "height", ref _ic647[210]))) * H_11))), InvokeC(GV("performance", ref _ic647[211]), "now", ref _mc646[83]), GetC(e_643, "pointerId", ref _ic647[212]));
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc324[87], ((V)("pointerdown")), Fn((V _arrowThis655, int _argc648, V e_654, V _a651, V _a652, V _a653, V[] _rest649) => {
MC[] _mc656 = _mc;
IC[] _ic657 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
InvokeC(e_654, "preventDefault", ref _mc656[84]);
try {
InvokeC(inp_116, "setPointerCapture", ref _mc656[85], GetC(e_654, "pointerId", ref _ic657[213]));
} catch (System.Exception _ex658) {
V x_659 = default;
x_659 = Caught(_ex658);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_132, "down", ref _ic657[214]))) {
InvokeC(inst_132, "down", ref _mc656[86], Call(pt_145, V.Undef, e_654));
}
return default;
}, 1, "", true));
InvokeC(inp_116, "addEventListener", ref _mc324[89], ((V)("pointermove")), Fn((V _arrowThis667, int _argc660, V e_666, V _a663, V _a664, V _a665, V[] _rest661) => {
MC[] _mc669 = _mc;
IC[] _ic668 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "move", ref _ic668[215]))) {
InvokeC(inst_132, "move", ref _mc669[88], Call(pt_145, V.Undef, e_666));
}
return default;
}, 1, "", true));
up_146 = Fn((V _arrowThis677, int _argc670, V e_676, V _a673, V _a674, V _a675, V[] _rest671) => {
MC[] _mc679 = _mc;
IC[] _ic678 = _ic;
if (!(Truthy(playing_127))) {
return default;
}
if (Truthy(GetC(inst_132, "up", ref _ic678[216]))) {
InvokeC(inst_132, "up", ref _mc679[90], Call(pt_145, V.Undef, e_676));
}
return default;
}, 1, "", true);
InvokeC(inp_116, "addEventListener", ref _mc324[91], ((V)("pointerup")), up_146);
InvokeC(inp_116, "addEventListener", ref _mc324[92], ((V)("pointercancel")), up_146);
key_147 = Fn((V _arrowThis687, int _argc680, V e_686, V _a683, V _a684, V _a685, V[] _rest681) => {
MC[] _mc689 = _mc;
IC[] _ic688 = _ic;
if ((!(Truthy(playing_127)) || !(Truthy(GetC(inst_132, "key", ref _ic688[217]))))) {
return default;
}
if (Truthy(InvokeC(inst_132, "key", ref _mc689[93], GetC(e_686, "key", ref _ic688[218]), (SEqS(GetC(e_686, "type", ref _ic688[219]), "keydown") ? V.True : V.False)))) {
InvokeC(e_686, "preventDefault", ref _mc689[94]);
}
return default;
}, 1, "", true);
InvokeC(GV("window", ref _ic323[220]), "addEventListener", ref _mc324[95], ((V)("keydown")), key_147);
InvokeC(GV("window", ref _ic323[221]), "addEventListener", ref _mc324[96], ((V)("keyup")), key_147);
InvokeC(back_119, "addEventListener", ref _mc324[98], ((V)("click")), Fn((V _arrowThis696, int _argc690, V _a692, V _a693, V _a694, V _a695, V[] _rest691) => {
MC[] _mc697 = _mc;
return InvokeC(app_106, "hub", ref _mc697[97]);
}, 0, "", true));
InvokeC(ctx_139, "timer", ref _mc324[99], ((V)((Truthy(GetC(G_107, "dur", ref _ic323[223])) ? JsStrBuf.Begin().V(GetC(G_107, "dur", ref _ic323[222])).S("s").End() : ""))));
inst_132 = (InvokeC(G_107, "make", ref _mc324[100], ctx_139) is var _t698 && Truthy(_t698) ? _t698 : NewObj(0).V);
if (!(Truthy(GetC(inst_132, "update", ref _ic323[224])))) {
SetC(inst_132, "update", Fn((V _arrowThis705, int _argc699, V _a701, V _a702, V _a703, V _a704, V[] _rest700) => {

return default;
}, 0, "", true), ref _ic323[225]);
}
Call(intro_142, V.Undef);
raf_130 = Call(GV("requestAnimationFrame", ref _ic323[226]), V.Undef, loop_144);
SetC(YG_12, "_cur", NewObj(6).Put("G", G_107).Put("ctx", ctx_139).Put("inst", inst_132).Getter("score", Fn((V _self706, int _argc707, V _a709, V _a710, V _a711, V _a712, V[] _rest708) => {
if (_self706.IsNullish) _self706 = GlobalV;
return score_128;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis719, int _argc713, V _a715, V _a716, V _a717, V _a718, V[] _rest714) => {
MC[] _mc721 = _mc;
IC[] _ic720 = _ic;
SetC(ov_117, "className", ((V)("yg-ov")), ref _ic720[227]);
InvokeC(GetC(GetC(app_106, "root", ref _ic720[228]), "classList", ref _ic720[229]), "remove", ref _mc721[101], ((V)("yg-introing")));
Call(start_143, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V, ref _ic323[230]);
return Fn((V _arrowThis728, int _argc722, V _a724, V _a725, V _a726, V _a727, V[] _rest723) => {
MC[] _mc730 = _mc;
IC[] _ic729 = _ic;
alive_126 = (false ? V.True : V.False);
Call(GV("cancelAnimationFrame", ref _ic729[231]), V.Undef, raf_130);
InvokeC(GetC(GetC(app_106, "root", ref _ic729[232]), "classList", ref _ic729[233]), "remove", ref _mc730[102], ((V)("yg-introing")));
InvokeC(GV("window", ref _ic729[234]), "removeEventListener", ref _mc730[103], ((V)("keydown")), key_147);
InvokeC(GV("window", ref _ic729[235]), "removeEventListener", ref _mc730[104], ((V)("keyup")), key_147);
try {
if (Truthy(GetC(inst_132, "destroy", ref _ic729[236]))) {
InvokeC(inst_132, "destroy", ref _mc730[105]);
}
} catch (System.Exception _ex731) {
V e_732 = default;
e_732 = Caught(_ex731);

}
InvokeC(creatures_134, "forEach", ref _mc730[107], Fn((V _arrowThis740, int _argc733, V c_739, V _a736, V _a737, V _a738, V[] _rest734) => {
MC[] _mc741 = _mc;
return InvokeC(c_739, "destroy", ref _mc741[106]);
}, 1, "", true));
InvokeC(GetC(GetC(app_106, "root", ref _ic729[237]), "classList", ref _ic729[238]), "remove", ref _mc730[108], ((V)("yg-playing")));
SetC(YG_12, "_cur", V.Null, ref _ic729[239]);
return default;
}, 0, "", true);
return default;
}, 2, "run", false);
roster_38 = Fn((V _self742, int _argc743, V _a745, V _a746, V _a747, V _a748, V[] _rest744) => {
MC[] _mc763 = _mc;
IC[] _ic750 = _ic;
V R_749 = default;
if (_self742.IsNullish) _self742 = GlobalV;
R_749 = GetC(GV("window", ref _ic750[240]), "SquishSquad", ref _ic750[241]);
if (!(Truthy(R_749))) {
return Arr();
}
return InvokeC(GetC(R_749, "ROSTER", ref _ic750[245]), "filter", ref _mc763[111], Fn((V _arrowThis758, int _argc751, V c_757, V _a754, V _a755, V _a756, V[] _rest752) => {
MC[] _mc760 = _mc;
IC[] _ic759 = _ic;
return ((c_757 is var _t761 && !Truthy(_t761) ? _t761 : InvokeC(R_749, "src", ref _mc760[109], GetC(c_757, "id", ref _ic759[242]))) is var _t762 && !Truthy(_t762) ? _t762 : InvokeC(GetC(YG_12, "SETS", ref _ic759[244]), "includes", ref _mc760[110], GetC(c_757, "set", ref _ic759[243])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_39 = Fn((V _self764, int _argc765, V _a767, V _a768, V _a769, V _a770, V[] _rest766) => {
MC[] _mc781 = _mc;
V L_771 = default;
if (_self764.IsNullish) _self764 = GlobalV;
L_771 = Call(roster_38, V.Undef);
return ((InvokeC(L_771, "find", ref _mc781[112], Fn((V _arrowThis779, int _argc772, V c_778, V _a775, V _a776, V _a777, V[] _rest773) => {
IC[] _ic780 = _ic;
return (SEq(GetC(c_778, "id", ref _ic780[246]), GetC(SAVE_23, "player", ref _ic780[247])) ? V.True : V.False);
}, 1, "", true)) is var _t791 && Truthy(_t791) ? _t791 : InvokeC(L_771, "find", ref _mc781[113], Fn((V _arrowThis789, int _argc782, V c_788, V _a785, V _a786, V _a787, V[] _rest783) => {
IC[] _ic790 = _ic;
return (SEqS(GetC(c_788, "key", ref _ic790[248]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t792 && Truthy(_t792) ? _t792 : GetI(L_771, 0));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = SetC(GV("window", ref _ic793[251]), "YardGames", (GetC(GV("window", ref _ic793[249]), "YardGames", ref _ic793[250]) is var _t794 && Truthy(_t794) ? _t794 : Lit(ref _sh[48], _ln[48], Arr())), ref _ic793[252]);
SetC(YG_12, "W", ((V)(W_10)), ref _ic793[253]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic793[254]);
SetC(YG_12, "add", Fn((V _arrowThis802, int _argc795, V g_801, V _a798, V _a799, V _a800, V[] _rest796) => {
MC[] _mc814 = _mc;
IC[] _ic813 = _ic;
V i_803 = default;
i_803 = InvokeC(GetC(YG_12, "GAMES", ref _ic813[257]), "findIndex", ref _mc814[114], Fn((V _arrowThis811, int _argc804, V x_810, V _a807, V _a808, V _a809, V[] _rest805) => {
IC[] _ic812 = _ic;
return (SEq(GetC(x_810, "id", ref _ic812[255]), GetC(g_801, "id", ref _ic812[256])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_803, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic813[258]), i_803, g_801);
} else {
PushC(GetC(YG_12, "GAMES", ref _ic813[259]), ref _mc814[115], g_801);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic813[260]))) {
InvokeC(YG_12, "_hub", ref _mc814[116]);
}
return default;
}, 1, "", true), ref _ic793[261]);
S_13 = Fn((V _arrowThis824, int _argc815, V tag_821, V a_822, V p_823, V _a820, V[] _rest816) => {
MC[] _mc827 = _mc;
IC[] _ic826 = _ic;
V e_825 = default;
e_825 = InvokeC(GV("document", ref _ic826[262]), "createElementNS", ref _mc827[117], NS_8, tag_821);
if (Truthy(a_822)) {
{
foreach (V _k828 in ForInKeys(a_822)) {
V k_829 = default;
k_829 = _k828;
if (!GetK(a_822, k_829).IsNullish) {
InvokeC(e_825, "setAttribute", ref _mc827[118], k_829, GetK(a_822, k_829));
}
}
}
}
if (Truthy(p_823)) {
InvokeC(p_823, "appendChild", ref _mc827[119], e_825);
}
return e_825;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis840, int _argc830, V tag_836, V a_837, V p_838, V txt_839, V[] _rest831) => {
MC[] _mc843 = _mc;
IC[] _ic842 = _ic;
V e_841 = default;
e_841 = InvokeC(GV("document", ref _ic842[263]), "createElement", ref _mc843[120], tag_836);
if (Truthy(a_837)) {
{
foreach (V _k844 in ForInKeys(a_837)) {
V k_845 = default;
k_845 = _k844;
if (SEqS(k_845, "style")) {
SetC(GetC(e_841, "style", ref _ic842[264]), "cssText", GetK(a_837, k_845), ref _ic842[265]);
} else {
if (SEqS(k_845, "cls")) {
SetC(e_841, "className", GetK(a_837, k_845), ref _ic842[266]);
} else {
if (Truthy(InvokeC(k_845, "startsWith", ref _mc843[121], ((V)("on"))))) {
InvokeC(e_841, "addEventListener", ref _mc843[123], InvokeC(k_845, "slice", ref _mc843[122], ((V)(2D))), GetK(a_837, k_845));
} else {
InvokeC(e_841, "setAttribute", ref _mc843[124], k_845, GetK(a_837, k_845));
}
}
}
}
}
}
if (!txt_839.IsNullish) {
SetC(e_841, "textContent", txt_839, ref _ic842[267]);
}
if (Truthy(p_838)) {
InvokeC(p_838, "appendChild", ref _mc843[125], e_841);
}
return e_841;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis855, int _argc846, V v_852, V a_853, V b_854, V _a851, V[] _rest847) => {
return (Lt(v_852, a_853) ? a_853 : (Gt(v_852, b_854) ? b_854 : v_852));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis865, int _argc856, V a_862, V b_863, V u_864, V _a861, V[] _rest857) => {
return Add(a_862, ((V)(((ToNum(b_863) - ToNum(a_862)) * ToNum(u_864)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis873, int _argc866, V u_872, V _a869, V _a870, V _a871, V[] _rest867) => {
u_872 = Call(cl_15, V.Undef, u_872, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_872) * ToNum(u_872)) * (3D - (2D * ToNum(u_872))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis880, int _argc874, V v_533, V _a877, V _a878, V _a879, V[] _rest875) => {
return ((V)((Round((ToNum(v_533) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis890, int _argc881, V e_887, V k_888, V v_889, V _a886, V[] _rest882) => {
MC[] _mc892 = _mc;
IC[] _ic891 = _ic;
if (SEq(GetC(e_887, "_c", ref _ic891[268]), V.Undef)) {
SetC(e_887, "_c", NewObj(0).V, ref _ic891[269]);
}
if (!SEq(GetK(GetC(e_887, "_c", ref _ic891[270]), k_888), v_889)) {
SetK(GetC(e_887, "_c", ref _ic891[271]), k_888, v_889);
InvokeC(e_887, "setAttribute", ref _mc892[126], k_888, v_889);
}
return default;
}, 3, "", true);
ease_20 = Lit(ref _sh[49], _ln[49], Fn((V _arrowThis900, int _argc893, V u_899, V _a896, V _a897, V _a898, V[] _rest894) => {
return ((V)((1D - ((1D - ToNum(u_899)) * (1D - ToNum(u_899))))));
}, 1, "o", true), Fn((V _arrowThis908, int _argc901, V u_907, V _a904, V _a905, V _a906, V[] _rest902) => {
return ((V)((ToNum(u_907) * ToNum(u_907))));
}, 1, "i", true), Fn((V _arrowThis916, int _argc909, V u_915, V _a912, V _a913, V _a914, V[] _rest910) => {
return ((V)((LtN(u_915, 0.5) ? ((2D * ToNum(u_915)) * ToNum(u_915)) : (1D - ((2D * (1D - ToNum(u_915))) * (1D - ToNum(u_915)))))));
}, 1, "io", true), Fn((V _arrowThis924, int _argc917, V u_923, V _a920, V _a921, V _a922, V[] _rest918) => {
double c_925 = 0;
c_925 = 1.7;
return ((V)(((1D + ((c_925 + 1D) * Pow((ToNum(u_923) - 1D), 3D))) + (c_925 * Pow((ToNum(u_923) - 1D), 2D)))));
return default;
}, 1, "back", true));
track_21 = Fn((V _arrowThis934, int _argc926, V keys_932, V t_933, V _a930, V _a931, V[] _rest927) => {
MC[] _mc956 = _mc;
IC[] _ic937 = _ic;
V o_935 = default;
V chs_936 = default;
o_935 = NewObj(0).V;
chs_936 = New(GV("Set", ref _ic937[272]));
InvokeC(keys_932, "forEach", ref _mc956[129], Fn((V _arrowThis945, int _argc938, V k_944, V _a941, V _a942, V _a943, V[] _rest939) => {
MC[] _mc955 = _mc;
return InvokeC(Object_keys(GetI(k_944, 1)), "forEach", ref _mc955[128], Fn((V _arrowThis953, int _argc946, V c_952, V _a949, V _a950, V _a951, V[] _rest947) => {
MC[] _mc954 = _mc;
return InvokeC(chs_936, "add", ref _mc954[127], c_952);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_936, "forEach", ref _mc956[132], Fn((V _arrowThis964, int _argc957, V c_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc969 = _mc;
V a_965 = default;
V b_966 = default;
a_965 = V.Null;
b_966 = V.Null;
{
foreach (V _k967 in new JsIter(keys_932)) {
V k_968 = default;
k_968 = _k967;
if (GetK(GetI(k_968, 1), c_963).IsNullish) {
continue;
}
if (Le(GetI(k_968, 0), t_933)) {
a_965 = k_968;
} else {
b_966 = k_968;
break;
}
}
}
SetK(o_935, c_963, (!(Truthy(a_965)) ? (Truthy(b_966) ? GetK(GetI(b_966, 1), c_963) : ((V)(0D))) : (!(Truthy(b_966)) ? GetK(GetI(a_965, 1), c_963) : Call(lerp_16, V.Undef, GetK(GetI(a_965, 1), c_963), GetK(GetI(b_966, 1), c_963), InvokeC(ease_20, "io", ref _mc969[131], ((V)(((ToNum(t_933) - ToNum(GetI(a_965, 0))) / Max(1D, (ToNum(GetI(b_966, 0)) - ToNum(GetI(a_965, 0))))))))))));
return default;
}, 1, "", true));
return o_935;
return default;
}, 2, "", true);
Object_assign(YG_12, Lit(ref _sh[50], _ln[50], S_13, D_14, cl_15, lerp_16, SM_17, r2_18, set_19, ease_20, track_21, ((V)(TAU_9))));
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = Lit(ref _sh[51], _ln[51], NewObj(0).V, V.Null, NewObj(0).V);
try {
V s_970 = default;
s_970 = InvokeC(GV("JSON", ref _ic793[274]), "parse", ref _mc971[134], (InvokeC(GV("localStorage", ref _ic793[273]), "getItem", ref _mc971[133], LS_22) is var _t972 && Truthy(_t972) ? _t972 : ((V)("null"))));
if (Truthy((s_970 is var _t973 && !Truthy(_t973) ? _t973 : GetC(s_970, "best", ref _ic793[275])))) {
SAVE_23 = Object_assign(SAVE_23, s_970);
}
} catch (System.Exception _ex974) {
V e_975 = default;
e_975 = Caught(_ex974);

}
save_24 = Fn((V _arrowThis982, int _argc976, V _a978, V _a979, V _a980, V _a981, V[] _rest977) => {
MC[] _mc984 = _mc;
IC[] _ic983 = _ic;
try {
InvokeC(GV("localStorage", ref _ic983[277]), "setItem", ref _mc984[136], LS_22, InvokeC(GV("JSON", ref _ic983[276]), "stringify", ref _mc984[135], SAVE_23));
} catch (System.Exception _ex985) {
V e_986 = default;
e_986 = Caught(_ex985);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(GV("localStorage", ref _ic793[278]), "getItem", ref _mc971[137], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex987) {
V e_988 = default;
e_988 = Caught(_ex987);

}
ac_27 = Fn((V _arrowThis995, int _argc989, V _a991, V _a992, V _a993, V _a994, V[] _rest990) => {
MC[] _mc998 = _mc;
IC[] _ic996 = _ic;
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(GV("window", ref _ic996[279]), "AudioContext", ref _ic996[280]) is var _t997 && Truthy(_t997) ? _t997 : GetC(GV("window", ref _ic996[281]), "webkitAudioContext", ref _ic996[282])));
}
if (SEqS(GetC(AC_25, "state", ref _ic996[283]), "suspended")) {
InvokeC(AC_25, "resume", ref _mc998[138]);
}
} catch (System.Exception _ex999) {
V e_1000 = default;
e_1000 = Caught(_ex999);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = Lit(ref _sh[52], _ln[52], Fn((V _arrowThis1007, int _argc1001, V _a1003, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true), Fn((V _arrowThis1014, int _argc1008, V _a1010, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true), Fn((V _arrowThis1021, int _argc1015, V _a1017, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true), Fn((V _arrowThis1028, int _argc1022, V _a1024, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true), Fn((V _arrowThis1035, int _argc1029, V _a1031, V _a1032, V _a1033, V _a1034, V[] _rest1030) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true), Fn((V _arrowThis1042, int _argc1036, V _a1038, V _a1039, V _a1040, V _a1041, V[] _rest1037) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true), Fn((V _arrowThis1049, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true), Fn((V _arrowThis1056, int _argc1050, V _a1052, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true), Fn((V _arrowThis1063, int _argc1057, V _a1059, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true), Fn((V _arrowThis1070, int _argc1064, V _a1066, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true), Fn((V _arrowThis1077, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true), Fn((V _arrowThis1084, int _argc1078, V _a1080, V _a1081, V _a1082, V _a1083, V[] _rest1079) => {
MC[] _mc1094 = _mc;
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _mc1094[139], Fn((V _arrowThis1093, int _argc1085, V f_1091, V i_1092, V _a1089, V _a1090, V[] _rest1086) => {
return Call(tone_28, V.Undef, f_1091, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_1092) * 0.1))));
}, 2, "", true));
}, 0, "win", true));
SetC(YG_12, "SFX", SFX_30, ref _ic793[284]);
SetC(YG_12, "creature", Fn((V _self1095, int _argc1096, V layer_1102, V key_1103, V o_1104, V _a1101, V[] _rest1097) => {
MC[] _mc1113 = _mc;
IC[] _ic1112 = _ic;
V host_1105 = default;
V R_1106 = default;
V ctrl_1107 = default;
V I_1108 = default;
V E_1109 = default;
V c_1110 = default;
if (_self1095.IsNullish) _self1095 = GlobalV;
o_1104 = (o_1104 is var _t1111 && Truthy(_t1111) ? _t1111 : NewObj(0).V);
host_1105 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[53], _ln[53], ((V)("yg-cr")), ((V)("position:absolute;pointer-events:none;"))), layer_1102);
R_1106 = GetC(GV("window", ref _ic1112[285]), "RiveRig", ref _ic1112[286]);
ctrl_1107 = V.Null;
try {
ctrl_1107 = InvokeC(R_1106, "mount", ref _mc1113[140], host_1105, key_1103, Lit(ref _sh[54], _ln[54], (false ? V.True : V.False)));
} catch (System.Exception _ex1114) {
V e_1115 = default;
e_1115 = Caught(_ex1114);
InvokeC(GV("console", ref _ic1112[287]), "warn", ref _mc1113[141], ((V)("YardGames rig")), key_1103, e_1115);
}
I_1108 = (ctrl_1107 is var _t1116 && !Truthy(_t1116) ? _t1116 : GetC(ctrl_1107, "_I", ref _ic1112[288]));
E_1109 = NewObj(0).V;
if (Truthy(I_1108)) {
SetC(I_1108, "ext", E_1109, ref _ic1112[289]);
SetC(I_1108, "fidgets", (false ? V.True : V.False), ref _ic1112[290]);
SetC(I_1108, "ptr", Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ref _ic1112[291]);
}
c_1110 = NewObj(22).Put("key", key_1103).Put("host", host_1105).Put("ctrl", ctrl_1107).Put("I", I_1108).Put("E", E_1109).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self1117, int _argc1118, V x_1124, V y_1125, V size_1126, V _a1123, V[] _rest1119) => {
IC[] _ic1128 = _ic;
V s_1127 = default;
if (_self1117.IsNullish) _self1117 = GlobalV;
if (!x_1124.IsNullish) {
SetC(_self1117, "x", x_1124, ref _ic1128[292]);
}
if (!y_1125.IsNullish) {
SetC(_self1117, "y", y_1125, ref _ic1128[293]);
}
if (!size_1126.IsNullish) {
SetC(_self1117, "size", size_1126, ref _ic1128[294]);
}
s_1127 = GetC(_self1117, "size", ref _ic1128[295]);
SetC(GetC(host_1105, "style", ref _ic1128[297]), "left", ((V)(JsStrBuf.Begin().N(H532((((ToNum(GetC(_self1117, "x", ref _ic1128[296])) - (ToNum(s_1127) / 2D)) / W_10) * 100D))).S("%").End())), ref _ic1128[298]);
SetC(GetC(host_1105, "style", ref _ic1128[300]), "top", ((V)(JsStrBuf.Begin().N(H532((((ToNum(GetC(_self1117, "y", ref _ic1128[299])) - (ToNum(s_1127) * 0.93)) / H_11) * 100D))).S("%").End())), ref _ic1128[301]);
SetC(GetC(host_1105, "style", ref _ic1128[302]), "width", ((V)(JsStrBuf.Begin().N(H532(((ToNum(s_1127) / W_10) * 100D))).S("%").End())), ref _ic1128[303]);
SetC(GetC(host_1105, "style", ref _ic1128[304]), "height", ((V)(JsStrBuf.Begin().N(H532(((ToNum(s_1127) / H_11) * 100D))).S("%").End())), ref _ic1128[305]);
return _self1117;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self1129, int _argc1130, V deg_1136, V ox_1137, V oy_1138, V _a1135, V[] _rest1131) => {
IC[] _ic1139 = _ic;
if (_self1129.IsNullish) _self1129 = GlobalV;
SetC(_self1129, "r", deg_1136, ref _ic1139[306]);
if (!ox_1137.IsNullish) {
SetC(_self1129, "ox", ox_1137, ref _ic1139[307]);
SetC(_self1129, "oy", oy_1138, ref _ic1139[308]);
}
SetC(GetC(host_1105, "style", ref _ic1139[311]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self1129, "ox", ref _ic1139[309])).S("% ").V(GetC(_self1129, "oy", ref _ic1139[310])).S("%").End())), ref _ic1139[312]);
SetC(GetC(host_1105, "style", ref _ic1139[313]), "transform", ((V)((Truthy(deg_1136) ? JsStrBuf.Begin().S("rotate(").N(H532(ToNum(deg_1136))).S("deg)").End() : ""))), ref _ic1139[314]);
return _self1129;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self1140, int _argc1141, V deg_1147, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
IC[] _ic1148 = _ic;
if (_self1140.IsNullish) _self1140 = GlobalV;
if (Truthy(I_1108)) {
SetC(I_1108, "spinOff", deg_1147, ref _ic1148[315]);
}
return _self1140;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self1149, int _argc1150, V n_1156, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
MC[] _mc1157 = _mc;
if (_self1149.IsNullish) _self1149 = GlobalV;
if (Truthy(ctrl_1107)) {
InvokeC(ctrl_1107, "play", ref _mc1157[142], n_1156);
}
return _self1149;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1158, int _argc1159, V p_1165, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
if (_self1158.IsNullish) _self1158 = GlobalV;
{
foreach (V _k1166 in ForInKeys(E_1109)) {
V k_1167 = default;
k_1167 = _k1166;
SetK(E_1109, k_1167, ((V)(0D)));
}
}
if (Truthy(p_1165)) {
Object_assign(E_1109, p_1165);
}
return _self1158;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1168, int _argc1169, V dt_1175, V w_1176, V spin_1177, V _a1174, V[] _rest1170) => {
IC[] _ic1178 = _ic;
if (_self1168.IsNullish) _self1168 = GlobalV;
if (Truthy(((GtN(w_1176, 0.01) ? V.True : V.False) is var _t1179 && !Truthy(_t1179) ? _t1179 : GetC(GV("window", ref _ic1178[316]), "HouseWalk", ref _ic1178[317])))) {
try {
Invoke(GetC(GV("window", ref _ic1178[319]), "HouseWalk", ref _ic1178[320]), "step", key_1103, GetC(_self1168, "ws", ref _ic1178[318]), E_1109, w_1176, dt_1175, ((V)(1D)), (spin_1177 is var _t1180 && Truthy(_t1180) ? _t1180 : ((V)(0D))));
} catch (System.Exception _ex1181) {
V e_1182 = default;
e_1182 = Caught(_ex1181);

}
}
return _self1168;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1183, int _argc1184, V z_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
IC[] _ic1191 = _ic;
if (_self1183.IsNullish) _self1183 = GlobalV;
SetC(_self1183, "z", z_1190, ref _ic1191[321]);
SetC(GetC(host_1105, "style", ref _ic1191[322]), "zIndex", ((V)(Round(ToNum(z_1190)))), ref _ic1191[323]);
return _self1183;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1192, int _argc1193, V v_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
IC[] _ic1200 = _ic;
if (_self1192.IsNullish) _self1192 = GlobalV;
SetC(GetC(host_1105, "style", ref _ic1200[324]), "visibility", ((V)((Truthy(v_1199) ? "hidden" : ""))), ref _ic1200[325]);
return _self1192;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1201, int _argc1202, V _a1204, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
MC[] _mc1208 = _mc;
if (_self1201.IsNullish) _self1201 = GlobalV;
try {
if (Truthy(ctrl_1107)) {
InvokeC(ctrl_1107, "destroy", ref _mc1208[143]);
}
} catch (System.Exception _ex1209) {
V e_1210 = default;
e_1210 = Caught(_ex1209);

}
InvokeC(host_1105, "remove", ref _mc1208[144]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_1108 is var _t1211 && !Truthy(_t1211) ? _t1211 : GetC(I_1108, "shadow", ref _ic1112[326])) is var _t1212 && !Truthy(_t1212) ? _t1212 : (!(Truthy(GetC(o_1104, "shadow", ref _ic1112[327]))) ? V.True : V.False)))) {
SetC(GetC(GetC(I_1108, "shadow", ref _ic1112[328]), "style", ref _ic1112[329]), "display", ((V)("none")), ref _ic1112[330]);
InvokeC(GetC(I_1108, "shadow", ref _ic1112[331]), "setAttribute", ref _mc1113[145], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_1104, "yaw", ref _ic1112[332]).IsNullish) {
InvokeC(c_1110, "yaw", ref _mc1113[146], GetC(o_1104, "yaw", ref _ic1112[333]));
}
InvokeC(c_1110, "set", ref _mc1113[147], (GetC(o_1104, "x", ref _ic1112[334]) is var _t1213 && Truthy(_t1213) ? _t1213 : ((V)((W_10 / 2D)))), (GetC(o_1104, "y", ref _ic1112[335]) is var _t1214 && Truthy(_t1214) ? _t1214 : ((V)((H_11 - 60D)))), (GetC(o_1104, "size", ref _ic1112[336]) is var _t1215 && Truthy(_t1215) ? _t1215 : ((V)(140D))));
return c_1110;
return default;
}, 3, "", false), ref _ic793[337]);
SetC(YG_12, "cam", Fn((V _arrowThis1226, int _argc1216, V Dc_1222, V CH_1223, V HY_1224, V K_1225, V[] _rest1217) => {
return FnTup((V _arrowThis1236, int _argc1227, V x_1233, V y_1234, V z_1235, V _a1232, V[] _rest1228) => {
double s_1237 = 0;
s_1237 = (ToNum(Dc_1222) / ToNum(Add(Dc_1222, z_1235)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1233) * s_1237) * ToNum(K_1225))))), Add(HY_1224, ((V)((((ToNum(CH_1223) - ToNum(y_1234)) * s_1237) * ToNum(K_1225))))), ((V)((s_1237 * ToNum(K_1225)))));
return default;
}, 3, "", true);
}, 4, "", true), ref _ic793[338]);
SetC(YG_12, "shadow", Fn((V _arrowThis1249, int _argc1238, V p_1244, V x_1245, V y_1246, V rx_1247, V[] _rest1239) => {
V op_1248 = default;
op_1248 = (_argc1238 > 4 ? _rest1239[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), Lit(ref _sh[56], _ln[56], x_1245, y_1246, rx_1247, ((V)((ToNum(rx_1247) * 0.22))), ((V)("#3a2a55")), (op_1248.IsNullish ? ((V)(0.18)) : op_1248)), p_1244);
}, 5, "", true), ref _ic793[339]);
ST_32 = SetC(YG_12, "ST", NewObj(0).V, ref _ic793[340]);
SetC(ST_32, "INK", ((V)("#4b3b22")), ref _ic793[341]);
SetC(ST_32, "LIVE", Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c"))), ref _ic793[342]);
SetC(ST_32, "MID", Arr(((V)("#6a5a40")), ((V)("#8f7256")), ((V)("#63ad55")), ((V)("#8fcc73")), ((V)("#bfe6a2"))), ref _ic793[343]);
SetC(ST_32, "PALE", Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc"))), ref _ic793[344]);
SetC(ST_32, "DOTS", Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink"))), ref _ic793[345]);
SetC(ST_32, "rnd", Fn((V _arrowThis1257, int _argc1250, V seed_1256, V _a1253, V _a1254, V _a1255, V[] _rest1251) => {
V sd_1258 = default;
sd_1258 = seed_1256;
return Fn((V _arrowThis1265, int _argc1259, V _a1261, V _a1262, V _a1263, V _a1264, V[] _rest1260) => {
return ((V)((ToNum((sd_1258 = ((V)((((ToNum(sd_1258) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
return default;
}, 1, "", true), ref _ic793[346]);
SetC(ST_32, "C", Fn((V _arrowThis1275, int _argc1266, V x_1272, V y_1273, V r_1274, V _a1271, V[] _rest1267) => {
return ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(x_1272) - ToNum(r_1274)))).S(" ").N(H532(ToNum(y_1273))).S("a").N(H532(ToNum(r_1274))).S(" ").N(H532(ToNum(r_1274))).S(" 0 1 0 ").N(H532((2D * ToNum(r_1274)))).S(" 0a").N(H532(ToNum(r_1274))).S(" ").N(H532(ToNum(r_1274))).S(" 0 1 0 ").N(H532(((-2D) * ToNum(r_1274)))).S(" 0").End()));
}, 3, "", true), ref _ic793[347]);
SetC(ST_32, "P", Fn((V _arrowThis1286, int _argc1276, V g_1282, V d_1283, V fill_1284, V more_1285, V[] _rest1277) => {
V a_1287 = default;
a_1287 = Lit(ref _sh[57], _ln[57], d_1283, fill_1284);
if (Truthy(more_1285)) {
{
foreach (V _k1288 in ForInKeys(more_1285)) {
V k_1289 = default;
k_1289 = _k1288;
SetK(a_1287, k_1289, GetK(more_1285, k_1289));
}
}
}
return Call(S_13, V.Undef, ((V)("path")), a_1287, g_1282);
return default;
}, 4, "", true), ref _ic793[348]);
C_33 = GetC(ST_32, "C", ref _ic793[349]);
P_34 = GetC(ST_32, "P", ref _ic793[350]);
SetC(ST_32, "sky", Fn((V _arrowThis1302, int _argc1290, V g_1296, V y0_1297, V y1_1298, V sx_1299, V[] _rest1291) => {
V sy_1300 = default;
V sk_1301 = default;
sy_1300 = (_argc1290 > 4 ? _rest1291[0] : V.Undef);
sk_1301 = (_argc1290 > 5 ? _rest1291[1] : V.Undef);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[58], _ln[58], ((V)((-20D))), y0_1297, ((V)((W_10 + 40D))), ((V)((ToNum(y1_1298) - ToNum(y0_1297)))), ((V)("url(#ygSkyS)"))), g_1296);
if (!sx_1299.IsNullish) {
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[59], _ln[59], ((V)(H532(ToNum(sx_1299)))), ((V)(H532(ToNum(sy_1300)))), ((V)(H532((130D * ToNum(sk_1301))))), ((V)("url(#ygSunS)"))), g_1296);
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[60], _ln[60], ((V)(H532(ToNum(sx_1299)))), ((V)(H532(ToNum(sy_1300)))), ((V)(H532((24D * ToNum(sk_1301))))), ((V)("#fbefbd"))), g_1296);
}
return default;
}, 6, "", true), ref _ic793[351]);
SetC(ST_32, "cloud", Fn((V _arrowThis1313, int _argc1303, V g_1309, V x_1310, V y_1311, V k_1312, V[] _rest1304) => {
V p_1314 = default;
p_1314 = Fn((V _arrowThis1324, int _argc1315, V a_1321, V b_1322, V r_1323, V _a1320, V[] _rest1316) => {
return Call(C_33, V.Undef, Add(x_1310, ((V)((ToNum(a_1321) * ToNum(k_1312))))), Add(y_1311, ((V)((ToNum(b_1322) * ToNum(k_1312))))), ((V)((ToNum(r_1323) * ToNum(k_1312)))));
}, 3, "", true);
Call(P_34, V.Undef, g_1309, ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(x_1310) - (50D * ToNum(k_1312))))).S(" ").N(H532(ToNum(Add(y_1311, ((V)((12D * ToNum(k_1312)))))))).S("a").N(H532((50D * ToNum(k_1312)))).S(" ").N(H532((9D * ToNum(k_1312)))).S(" 0 1 0 ").N(H532((100D * ToNum(k_1312)))).S(" 0a").N(H532((50D * ToNum(k_1312)))).S(" ").N(H532((9D * ToNum(k_1312)))).S(" 0 1 0 ").N(H532(((-100D) * ToNum(k_1312)))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_34, V.Undef, g_1309, Add(Add(Add(Add(Call(p_1314, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_1314, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_1314, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_1314, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_1314, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_34, V.Undef, g_1309, ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(x_1310) - (42D * ToNum(k_1312))))).S(" ").N(H532(ToNum(Add(y_1311, ((V)((4D * ToNum(k_1312)))))))).S("H").N(H532(ToNum(Add(x_1310, ((V)((42D * ToNum(k_1312)))))))).S("V").N(H532(ToNum(Add(y_1311, ((V)((14D * ToNum(k_1312)))))))).S("H").N(H532((ToNum(x_1310) - (42D * ToNum(k_1312))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true), ref _ic793[352]);
BL_35 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
SetC(ST_32, "tree", Fn((V _arrowThis1338, int _argc1325, V g_1331, V x_1332, V y_1333, V k_1334, V[] _rest1326) => {
MC[] _mc1355 = _mc;
V rnd_1339 = default;
V q_1340 = default;
V cs_1341 = default;
V ink_1342 = default;
V trunk_1343 = default;
V dk_1344 = default;
V mid_1345 = default;
V lt_1346 = default;
double lw_1347 = 0;
Tup A_1348 = default;
Tup B_1349 = default;
Tup Cc_1350 = default;
Tup E_1351 = default;
V ring_1352 = default;
V all_1353 = default;
JsStrBuf lf_1354 = null;
V pal_1335 = default;
V seed_1336 = default;
V dots_1337 = default;
pal_1335 = (_argc1325 > 4 ? _rest1326[0] : V.Undef);
seed_1336 = (_argc1325 > 5 ? _rest1326[1] : V.Undef);
dots_1337 = (_argc1325 > 6 ? _rest1326[2] : V.Undef);
rnd_1339 = InvokeC(ST_32, "rnd", ref _mc1355[148], seed_1336);
q_1340 = FnTup((V _arrowThis1364, int _argc1356, V a_1362, V b_1363, V _a1360, V _a1361, V[] _rest1357) => {
return new Tup(Add(x_1332, ((V)((ToNum(a_1362) * ToNum(k_1334))))), Add(y_1333, ((V)((ToNum(b_1363) * ToNum(k_1334))))));
}, 2, "", true);
cs_1341 = InvokeC(BL_35, "map", ref _mc1355[149], FnTup((V _arrowThis1378, int _argc1365, V _a1367, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
V a_1373 = default;
V b_1375 = default;
V r_1377 = default;
{ V _t1371 = ListOf(_a1367);
{ V _t1372 = GetIdx(_t1371, 0D);
a_1373 = _t1372; }
{ V _t1374 = GetIdx(_t1371, 1D);
b_1375 = _t1374; }
{ V _t1376 = GetIdx(_t1371, 2D);
r_1377 = _t1376; }
}
return new Tup(Add(a_1373, ((V)(((ToNum(Call(rnd_1339, V.Undef)) - 0.5) * 6D)))), Add(b_1375, ((V)(((ToNum(Call(rnd_1339, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1377) * (0.9 + (ToNum(Call(rnd_1339, V.Undef)) * 0.2))))));
}, 1, "", true));
ink_1342 = GetI(pal_1335, 0);
trunk_1343 = GetI(pal_1335, 1);
dk_1344 = GetI(pal_1335, 2);
mid_1345 = GetI(pal_1335, 3);
lt_1346 = GetI(pal_1335, 4);
lw_1347 = ((2.2 * ToNum(k_1334)) + 0.6);
A_1348 = CallT(q_1340, V.Undef, ((V)((-6D))), ((V)(0D)));
B_1349 = CallT(q_1340, V.Undef, ((V)((-4D))), ((V)((-66D))));
Cc_1350 = CallT(q_1340, V.Undef, ((V)(4D)), ((V)((-66D))));
E_1351 = CallT(q_1340, V.Undef, ((V)(6D)), ((V)(0D)));
Call(P_34, V.Undef, g_1331, ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(A_1348.Get(0)) - (3D * ToNum(k_1334))))).S(" ").N(H532(ToNum(A_1348.Get(1)))).S("Q").N(H532(ToNum(A_1348.Get(0)))).S(" ").N(H532((ToNum(A_1348.Get(1)) - (6D * ToNum(k_1334))))).S(" ").N(H532(ToNum(B_1349.Get(0)))).S(" ").N(H532(ToNum(B_1349.Get(1)))).S("L").N(H532(ToNum(Cc_1350.Get(0)))).S(" ").N(H532(ToNum(Cc_1350.Get(1)))).S("Q").N(H532(ToNum(E_1351.Get(0)))).S(" ").N(H532((ToNum(E_1351.Get(1)) - (6D * ToNum(k_1334))))).S(" ").N(H532(ToNum(Add(E_1351.Get(0), ((V)((3D * ToNum(k_1334)))))))).S(" ").N(H532(ToNum(E_1351.Get(1)))).S("Z").End())), trunk_1343, (Truthy(ink_1342) ? Lit(ref _sh[61], _ln[61], ink_1342, ((V)(H532(lw_1347))), ((V)("round"))) : V.Null));
ring_1352 = Fn((V _arrowThis1390, int _argc1379, V f_1385, V dx_1386, V dy_1387, V rk_1388, V[] _rest1380) => {
MC[] _mc1400 = _mc;
V add_1389 = default;
add_1389 = (_argc1379 > 4 ? _rest1380[0] : V.Undef);
return InvokeC(InvokeC(InvokeC(cs_1341, "filter", ref _mc1400[150], f_1385), "map", ref _mc1400[151], Fn((V _arrowThis1398, int _argc1391, V c_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
Tup o_1399 = default;
o_1399 = CallT(q_1340, V.Undef, Add(GetI(c_1397, 0), ((V)((ToNum(dx_1386) * ToNum(GetI(c_1397, 2)))))), Add(GetI(c_1397, 1), ((V)((ToNum(dy_1387) * ToNum(GetI(c_1397, 2)))))));
return Call(C_33, V.Undef, o_1399.Get(0), o_1399.Get(1), Add(((V)(((ToNum(GetI(c_1397, 2)) * ToNum(k_1334)) * ToNum(rk_1388)))), add_1389));
return default;
}, 1, "", true)), "join", ref _mc1400[152], ((V)("")));
}, 5, "", true);
all_1353 = Fn((V _arrowThis1407, int _argc1401, V _a1403, V _a1404, V _a1405, V _a1406, V[] _rest1402) => {
return (true ? V.True : V.False);
}, 0, "", true);
if (Truthy(ink_1342)) {
Call(P_34, V.Undef, g_1331, Call(ring_1352, V.Undef, all_1353, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(((2.4 * ToNum(k_1334)) + 0.6)))), ink_1342);
}
Call(P_34, V.Undef, g_1331, Call(ring_1352, V.Undef, all_1353, ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), dk_1344);
Call(P_34, V.Undef, g_1331, Call(ring_1352, V.Undef, all_1353, ((V)((-0.14))), ((V)((-0.16))), ((V)(0.78)), ((V)(0D))), mid_1345);
Call(P_34, V.Undef, g_1331, Call(ring_1352, V.Undef, Fn((V _arrowThis1416, int _argc1408, V c_1414, V i_1415, V _a1412, V _a1413, V[] _rest1409) => {
return (((ToNum(i_1415) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true), ((V)((-0.3))), ((V)((-0.34))), ((V)(0.36)), ((V)(0D))), lt_1346);
if (!(Truthy(ink_1342))) {
return default;
}
lf_1354 = JsStrBuf.Local("");
{
double i_1417 = 0;
i_1417 = 0D;
while (true) {
if (!((i_1417 < 7D))) break;
V c_1419 = default;
Tup o_1420 = default;
double w_1421 = 0;
double h_1422 = 0;
c_1419 = GetIdx(cs_1341, (i_1417 % 6D));
o_1420 = CallT(q_1340, V.Undef, Add(GetI(c_1419, 0), ((V)(((ToNum(Call(rnd_1339, V.Undef)) - 0.5) * ToNum(GetI(c_1419, 2)))))), Add(GetI(c_1419, 1), ((V)((((ToNum(Call(rnd_1339, V.Undef)) - 0.3) * ToNum(GetI(c_1419, 2))) * 0.8)))));
w_1421 = (2.4 * ToNum(k_1334));
h_1422 = (1.2 * ToNum(k_1334));
lf_1354.S("M").N(H532((ToNum(o_1420.Get(0)) - w_1421))).S(" ").N(H532(ToNum(Add(o_1420.Get(1), ((V)(h_1422)))))).S("Q").N(H532(ToNum(o_1420.Get(0)))).S(" ").N(H532((ToNum(o_1420.Get(1)) - (2D * h_1422)))).S(" ").N(H532(ToNum(Add(o_1420.Get(0), ((V)(w_1421)))))).S(" ").N(H532((ToNum(o_1420.Get(1)) - h_1422))).S("Q").N(H532(ToNum(o_1420.Get(0)))).S(" ").N(H532(ToNum(Add(o_1420.Get(1), ((V)((2D * h_1422))))))).S(" ").N(H532((ToNum(o_1420.Get(0)) - w_1421))).S(" ").N(H532(ToNum(Add(o_1420.Get(1), ((V)(h_1422)))))).S("Z");
i_1417++;
}
}
Call(P_34, V.Undef, g_1331, ((V)(lf_1354.Str)), dk_1344);
if (Truthy(dots_1337)) {
JsStrBuf d_1423 = null;
double n_1424 = 0;
d_1423 = JsStrBuf.Local("");
n_1424 = (SEqS(dots_1337, "apple") ? 6D : 9D);
{
double i_1425 = 0;
i_1425 = 0D;
while (true) {
if (!((i_1425 < n_1424))) break;
V c_1427 = default;
Tup o_1428 = default;
c_1427 = GetIdx(cs_1341, (i_1425 % 6D));
o_1428 = CallT(q_1340, V.Undef, Add(GetI(c_1427, 0), ((V)((((ToNum(Call(rnd_1339, V.Undef)) - 0.5) * ToNum(GetI(c_1427, 2))) * 1.3)))), Add(GetI(c_1427, 1), ((V)((((ToNum(Call(rnd_1339, V.Undef)) - 0.5) * ToNum(GetI(c_1427, 2))) * 1.2)))));
d_1423.V(Call(C_33, V.Undef, o_1428.Get(0), o_1428.Get(1), ((V)((((SEqS(dots_1337, "apple") ? 2.7 : 1.5) * ToNum(k_1334)) + 0.3)))));
i_1425++;
}
}
Call(P_34, V.Undef, g_1331, ((V)(d_1423.Str)), ((V)((SEqS(dots_1337, "apple") ? "#e8392f" : (SEqS(dots_1337, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_1337, "apple") ? Lit(ref _sh[62], _ln[62], ((V)("#8f1f18")), ((V)(H532(((0.8 * ToNum(k_1334)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true), ref _ic793[353]);
SetC(ST_32, "trees", Fn((V _arrowThis1444, int _argc1429, V g_1435, V x0_1436, V x1_1437, V y_1438, V[] _rest1430) => {
MC[] _mc1446 = _mc;
IC[] _ic1451 = _ic;
V jr_1445 = default;
V step_1439 = default;
V k_1440 = default;
V pal_1441 = default;
V seed_1442 = default;
V skip_1443 = default;
step_1439 = (_argc1429 > 4 ? _rest1430[0] : V.Undef);
k_1440 = (_argc1429 > 5 ? _rest1430[1] : V.Undef);
pal_1441 = (_argc1429 > 6 ? _rest1430[2] : V.Undef);
seed_1442 = (_argc1429 > 7 ? _rest1430[3] : V.Undef);
skip_1443 = (_argc1429 > 8 ? _rest1430[4] : V.Undef);
jr_1445 = InvokeC(ST_32, "rnd", ref _mc1446[153], Add(seed_1442, ((V)(5D))));
{
double i_1447 = 0;
V x_1448 = default;
i_1447 = 0D;
x_1448 = x0_1436;
while (true) {
if (!(Lt(x_1448, x1_1437))) break;
if (!(Truthy((skip_1443 is var _t1450 && !Truthy(_t1450) ? _t1450 : Call(skip_1443, V.Undef, x_1448))))) {
Invoke(ST_32, "tree", g_1435, x_1448, y_1438, ((V)((ToNum(k_1440) * (0.94 + (((i_1447 * 71D) % 10D) / 45D))))), pal_1441, Add(seed_1442, ((V)((i_1447 * 13D)))), (Truthy((GetI(pal_1441, 0) is var _t1452 && !Truthy(_t1452) ? _t1452 : (!SEq(pal_1441, GetC(ST_32, "MID", ref _ic1451[356])) ? V.True : V.False))) ? GetIdx(GetC(ST_32, "DOTS", ref _ic1451[354]), (i_1447 % 8D)) : (SEq(pal_1441, GetC(ST_32, "MID", ref _ic1451[355])) ? ((V)((NumTruthy((i_1447 % 3D)) ? "white" : "pink"))) : V.Null)));
}
i_1447++;
x_1448 = Add(x_1448, ((V)((ToNum(step_1439) * (0.7 + (ToNum(Call(jr_1445, V.Undef)) * 0.6))))));
}
}
return default;
}, 9, "", true), ref _ic793[357]);
SetC(ST_32, "HOUSES", Arr(Arr(((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc")))), ref _ic793[358]);
SetC(ST_32, "house", Fn((V _arrowThis1464, int _argc1453, V g_1459, V x_1460, V y_1461, V k_1462, V[] _rest1454) => {
MC[] _mc1497 = _mc;
IC[] _ic1478 = _ic;
V wall_1465 = default;
V board_1466 = default;
V roof_1467 = default;
V roofHi_1468 = default;
V INK_1469 = default;
double w_1470 = 0;
double h_1471 = 0;
double rh_1472 = 0;
double L_1473 = 0;
double T_1474 = 0;
V ol_1475 = default;
JsStrBuf d_1476 = null;
double ox_1477 = 0;
V look_1463 = default;
look_1463 = (_argc1453 > 4 ? _rest1454[0] : V.Undef);
wall_1465 = GetI(look_1463, 0);
board_1466 = GetI(look_1463, 1);
roof_1467 = GetI(look_1463, 2);
roofHi_1468 = GetI(look_1463, 3);
INK_1469 = GetC(ST_32, "INK", ref _ic1478[359]);
w_1470 = (150D * ToNum(k_1462));
h_1471 = (62D * ToNum(k_1462));
rh_1472 = (44D * ToNum(k_1462));
L_1473 = (ToNum(x_1460) - (w_1470 / 2D));
T_1474 = (ToNum(y_1461) - h_1471);
ol_1475 = Lit(ref _sh[63], _ln[63], INK_1469, ((V)(2D)), ((V)("round")));
Call(P_34, V.Undef, g_1459, ((V)(JsStrBuf.Begin().S("M").N(H532(L_1473)).S(" ").N(H532(T_1474)).S("H").N(H532((L_1473 + w_1470))).S("V").N(H532(ToNum(Add(y_1461, ((V)(30D)))))).S("H").N(H532(L_1473)).S("Z").End())), wall_1465, ol_1475);
d_1476 = JsStrBuf.Local("");
{
double yy_1479 = 0;
yy_1479 = (T_1474 + (7D * ToNum(k_1462)));
while (true) {
if (!(Lt(((V)(yy_1479)), Add(y_1461, ((V)(30D)))))) break;
d_1476.S("M").N(H532((L_1473 + 1D))).S(" ").N(H532(yy_1479)).S("H").N(H532(((L_1473 + w_1470) - 1D)));
yy_1479 = (yy_1479 + (7D * ToNum(k_1462)));
}
}
Call(P_34, V.Undef, g_1459, ((V)(d_1476.Str)), ((V)("none")), Lit(ref _sh[64], _ln[64], board_1466, ((V)(1.2))));
Call(P_34, V.Undef, g_1459, ((V)(JsStrBuf.Begin().S("M").N(H532((L_1473 - 2D))).S(" ").N(H532(T_1474)).S("H").N(H532(((L_1473 + w_1470) + 2D))).S("V").N(H532((T_1474 + (5D * ToNum(k_1462))))).S("H").N(H532((L_1473 - 2D))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[65], _ln[65], INK_1469, ((V)(1.4))));
ox_1477 = (10D * ToNum(k_1462));
Call(P_34, V.Undef, g_1459, ((V)(JsStrBuf.Begin().S("M").N(H532((L_1473 - ox_1477))).S(" ").N(H532((T_1474 + 1D))).S("L").N(H532(ToNum(x_1460))).S(" ").N(H532((T_1474 - rh_1472))).S("L").N(H532(((L_1473 + w_1470) + ox_1477))).S(" ").N(H532((T_1474 + 1D))).S("Z").End())), roof_1467, ol_1475);
d_1476.Set("");
{
double j_1481 = 0;
j_1481 = 1D;
while (true) {
if (!((j_1481 <= 3D))) break;
double f_1483 = 0;
double yy_1484 = 0;
f_1483 = (j_1481 / 4D);
yy_1484 = ((T_1474 - rh_1472) + (rh_1472 * f_1483));
d_1476.S("M").N(H532(((ToNum(x_1460) - (((w_1470 / 2D) + ox_1477) * f_1483)) + 3D))).S(" ").N(H532(yy_1484)).S("H").N(H532((ToNum(Add(x_1460, ((V)((((w_1470 / 2D) + ox_1477) * f_1483))))) - 3D)));
j_1481++;
}
}
Call(P_34, V.Undef, g_1459, ((V)(d_1476.Str)), ((V)("none")), Lit(ref _sh[66], _ln[66], roofHi_1468, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1497[154], Fn((V _arrowThis1492, int _argc1485, V u_1491, V _a1488, V _a1489, V _a1490, V[] _rest1486) => {
V cx_1493 = default;
double ww_1494 = 0;
double hh_1495 = 0;
double wy_1496 = 0;
cx_1493 = Add(x_1460, ((V)((ToNum(u_1491) * w_1470))));
ww_1494 = (22D * ToNum(k_1462));
hh_1495 = (20D * ToNum(k_1462));
wy_1496 = (T_1474 + (14D * ToNum(k_1462)));
Call(P_34, V.Undef, g_1459, ((V)(JsStrBuf.Begin().S("M").N(H532(((ToNum(cx_1493) - (ww_1494 / 2D)) - (8D * ToNum(k_1462))))).S(" ").N(H532(wy_1496)).S("h").N(H532((7D * ToNum(k_1462)))).S("v").N(H532(hh_1495)).S("h").N(H532(((-7D) * ToNum(k_1462)))).S("ZM").N(H532(ToNum(Add(Add(cx_1493, ((V)((ww_1494 / 2D)))), k_1462)))).S(" ").N(H532(wy_1496)).S("h").N(H532((7D * ToNum(k_1462)))).S("v").N(H532(hh_1495)).S("h").N(H532(((-7D) * ToNum(k_1462)))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[67], _ln[67], INK_1469, ((V)(1.2))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], ((V)(H532((ToNum(cx_1493) - (ww_1494 / 2D))))), ((V)(H532(wy_1496))), ((V)(H532(ww_1494))), ((V)(H532(hh_1495))), ((V)(2D)), ((V)("url(#ygPaneS)")), ((V)("#ffffff")), ((V)(2.6))), g_1459);
Call(P_34, V.Undef, g_1459, ((V)(JsStrBuf.Begin().S("M").N(H532(ToNum(cx_1493))).S(" ").N(H532(wy_1496)).S("v").N(H532(hh_1495)).S("M").N(H532((ToNum(cx_1493) - (ww_1494 / 2D)))).S(" ").N(H532((wy_1496 + (hh_1495 / 2D)))).S("h").N(H532(ww_1494)).End())), ((V)("none")), Lit(ref _sh[69], _ln[69], ((V)("#ffffff")), ((V)(1.8))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[70], _ln[70], ((V)(H532(((ToNum(cx_1493) - (ww_1494 / 2D)) - 1.3)))), ((V)(H532((wy_1496 - 1.3)))), ((V)(H532((ww_1494 + 2.6)))), ((V)(H532((hh_1495 + 2.6)))), ((V)(3D)), ((V)("none")), INK_1469, ((V)(1D))), g_1459);
return default;
}, 1, "", true));
return default;
}, 5, "", true), ref _ic793[360]);
SetC(ST_32, "fence", Fn((V _arrowThis1510, int _argc1498, V g_1504, V x0_1505, V x1_1506, V fy_1507, V[] _rest1499) => {
IC[] _ic1520 = _ic;
V INK_1511 = default;
JsStrBuf bo_1512 = null;
JsStrBuf bd_1513 = null;
JsStrBuf bm_1514 = null;
JsStrBuf bl_1515 = null;
V r1_1516 = default;
V r2y_1517 = default;
JsStrBuf d_1518 = null;
JsStrBuf gr_1519 = null;
V fh_1508 = default;
V skip_1509 = default;
fh_1508 = (_argc1498 > 4 ? _rest1499[0] : V.Undef);
skip_1509 = (_argc1498 > 5 ? _rest1499[1] : V.Undef);
INK_1511 = GetC(ST_32, "INK", ref _ic1520[361]);
bo_1512 = JsStrBuf.Local("");
bd_1513 = JsStrBuf.Local("");
bm_1514 = JsStrBuf.Local("");
bl_1515 = JsStrBuf.Local("");
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[71], _ln[71], ((V)(H532(ToNum(x0_1505)))), ((V)(H532(ToNum(Add(fy_1507, ((V)(4D))))))), ((V)(H532((ToNum(x1_1506) - ToNum(x0_1505))))), ((V)(H532((ToNum(fh_1508) - 2D)))), ((V)("#5daa45"))), g_1504);
{
V x_1521 = default;
x_1521 = Add(x0_1505, ((V)(8D)));
while (true) {
if (!(Lt(x_1521, x1_1506))) break;
double r_1523 = 0;
V cy_1524 = default;
if (Truthy((skip_1509 is var _t1525 && !Truthy(_t1525) ? _t1525 : Call(skip_1509, V.Undef, x_1521)))) {
goto _cont1522;
}
r_1523 = (11D + ((Round(ToNum(x_1521)) * 7D) % 5D));
cy_1524 = Add(fy_1507, ((V)(2D)));
bo_1512.V(Call(C_33, V.Undef, x_1521, cy_1524, ((V)((r_1523 + 2.2)))));
bd_1513.V(Call(C_33, V.Undef, x_1521, cy_1524, ((V)(r_1523))));
bm_1514.V(Call(C_33, V.Undef, ((V)((ToNum(x_1521) - (r_1523 * 0.18)))), ((V)((ToNum(cy_1524) - (r_1523 * 0.2)))), ((V)((r_1523 * 0.74)))));
bl_1515.V(Call(C_33, V.Undef, ((V)((ToNum(x_1521) - (r_1523 * 0.36)))), ((V)((ToNum(cy_1524) - (r_1523 * 0.4)))), ((V)((r_1523 * 0.3)))));
_cont1522: ;
x_1521 = Add(x_1521, ((V)(30D)));
}
}
if (((bo_1512.Str).Length != 0)) {
Call(P_34, V.Undef, g_1504, ((V)(bo_1512.Str)), INK_1511);
Call(P_34, V.Undef, g_1504, ((V)(bd_1513.Str)), ((V)("#3f9e37")));
Call(P_34, V.Undef, g_1504, ((V)(bm_1514.Str)), ((V)("#6cc24f")));
Call(P_34, V.Undef, g_1504, ((V)(bl_1515.Str)), ((V)("#aee87c")));
}
r1_1516 = Add(fy_1507, ((V)((ToNum(fh_1508) * 0.25))));
r2y_1517 = Add(fy_1507, ((V)((ToNum(fh_1508) * 0.65))));
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)(H532(ToNum(x0_1505)))), ((V)(H532(ToNum(r1_1516)))), ((V)(H532((ToNum(x1_1506) - ToNum(x0_1505))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1504);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[73], _ln[73], ((V)(H532(ToNum(x0_1505)))), ((V)(H532(ToNum(r2y_1517)))), ((V)(H532((ToNum(x1_1506) - ToNum(x0_1505))))), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1504);
d_1518 = JsStrBuf.Local("");
gr_1519 = JsStrBuf.Local("");
{
V x_1526 = default;
double i_1527 = 0;
x_1526 = x0_1505;
i_1527 = 0D;
while (true) {
if (!(Lt(x_1526, x1_1506))) break;
d_1518.S("M").N(H532(ToNum(x_1526))).S(" ").N(H532(ToNum(Add(fy_1507, fh_1508)))).S("V").N(H532(ToNum(Add(fy_1507, ((V)(6D)))))).S("L").N(H532(ToNum(Add(x_1526, ((V)(6D)))))).S(" ").N(H532(ToNum(fy_1507))).S("L").N(H532(ToNum(Add(x_1526, ((V)(12D)))))).S(" ").N(H532(ToNum(Add(fy_1507, ((V)(6D)))))).S("V").N(H532(ToNum(Add(fy_1507, fh_1508)))).S("Z");
if (((i_1527 % 2D) == 0D)) {
gr_1519.S("M").N(H532(ToNum(Add(x_1526, ((V)(5D)))))).S(" ").N(H532(ToNum(Add(fy_1507, ((V)(14D)))))).S("v").N(H532(Min((ToNum(fh_1508) - 20D), (10D + (i_1527 % 7D)))));
}
x_1526 = Add(x_1526, ((V)(18D)));
i_1527++;
}
}
Call(P_34, V.Undef, g_1504, ((V)(d_1518.Str)), ((V)("#ecdcbc")), Lit(ref _sh[74], _ln[74], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_34, V.Undef, g_1504, ((V)(gr_1519.Str)), ((V)("none")), Lit(ref _sh[75], _ln[75], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 6, "", true), ref _ic793[362]);
SetC(ST_32, "lawn", Fn((V _arrowThis1541, int _argc1529, V g_1535, V x0_1536, V x1_1537, V y0_1538, V[] _rest1530) => {
MC[] _mc1550 = _mc;
IC[] _ic1548 = _ic;
V rnd_1542 = default;
double w_1543 = 0;
double kw_1544 = 0;
V kk_1545 = default;
JsStrBuf d_1546 = null;
V y1_1539 = default;
V o_1540 = default;
y1_1539 = (_argc1529 > 4 ? _rest1530[0] : V.Undef);
o_1540 = (_argc1529 > 5 ? _rest1530[1] : V.Undef);
o_1540 = (o_1540 is var _t1547 && Truthy(_t1547) ? _t1547 : NewObj(0).V);
rnd_1542 = InvokeC(ST_32, "rnd", ref _mc1550[155], (GetC(o_1540, "seed", ref _ic1548[363]) is var _t1549 && Truthy(_t1549) ? _t1549 : ((V)(7D))));
w_1543 = (ToNum(x1_1537) - ToNum(x0_1536));
kw_1544 = (w_1543 / 780D);
kk_1545 = Fn((V _arrowThis1558, int _argc1551, V y_1557, V _a1554, V _a1555, V _a1556, V[] _rest1552) => {
return ((V)((0.6 + (((ToNum(y_1557) - ToNum(y0_1538)) / Max(1D, (ToNum(y1_1539) - ToNum(y0_1538)))) * 0.8))));
}, 1, "", true);
d_1546 = JsStrBuf.Local("");
{
double i_1559 = 0;
double n_1560 = 0;
i_1559 = 0D;
n_1560 = Round((ToNum((GetC(o_1540, "blades", ref _ic1548[364]) is var _t1561 && Truthy(_t1561) ? _t1561 : ((V)(60D)))) * kw_1544));
while (true) {
if (!((i_1559 < n_1560))) break;
V x_1563 = default;
V y_1564 = default;
V k_1565 = default;
x_1563 = Add(x0_1536, ((V)((ToNum(Call(rnd_1542, V.Undef)) * w_1543))));
y_1564 = Add(Add(y0_1538, ((V)(6D))), ((V)((ToNum(Call(rnd_1542, V.Undef)) * ((ToNum(y1_1539) - ToNum(y0_1538)) - 6D)))));
k_1565 = Call(kk_1545, V.Undef, y_1564);
d_1546.S("M").N(H532((ToNum(x_1563) - (3D * ToNum(k_1565))))).S(" ").N(H532((ToNum(y_1564) - (6D * ToNum(k_1565))))).S("L").N(H532((ToNum(x_1563) - (1D * ToNum(k_1565))))).S(" ").N(H532(ToNum(y_1564))).S("M").N(H532(ToNum(Add(x_1563, ((V)((0.4 * ToNum(k_1565)))))))).S(" ").N(H532((ToNum(y_1564) - (8D * ToNum(k_1565))))).S("L").N(H532(ToNum(x_1563))).S(" ").N(H532(ToNum(y_1564))).S("M").N(H532(ToNum(Add(x_1563, ((V)((3.2 * ToNum(k_1565)))))))).S(" ").N(H532((ToNum(y_1564) - (5.5 * ToNum(k_1565))))).S("L").N(H532(ToNum(Add(x_1563, ((V)((1D * ToNum(k_1565)))))))).S(" ").N(H532(ToNum(y_1564)));
i_1559++;
}
}
Call(P_34, V.Undef, g_1535, ((V)(d_1546.Str)), ((V)("none")), Lit(ref _sh[76], _ln[76], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
if (!SEq(GetC(o_1540, "flowers", ref _ic1548[365]), (false ? V.True : V.False))) {
{
double i_1566 = 0;
double n_1567 = 0;
i_1566 = 0D;
n_1567 = Round((14D * kw_1544));
while (true) {
if (!((i_1566 < n_1567))) break;
V x_1569 = default;
V y_1570 = default;
V k_1571 = default;
V c_1572 = default;
JsStrBuf f_1573 = null;
x_1569 = Add(x0_1536, ((V)((ToNum(Call(rnd_1542, V.Undef)) * w_1543))));
y_1570 = Add(Add(y0_1538, ((V)(12D))), ((V)((ToNum(Call(rnd_1542, V.Undef)) * ((ToNum(y1_1539) - ToNum(y0_1538)) - 24D)))));
k_1571 = Add(Call(kk_1545, V.Undef, y_1570), ((V)(0.1)));
c_1572 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1566 % 4D));
f_1573 = JsStrBuf.Local("");
{
double j_1574 = 0;
j_1574 = 0D;
while (true) {
if (!((j_1574 < 5D))) break;
f_1573.V(Call(C_33, V.Undef, Add(x_1569, ((V)(((FdLibm.Cos((j_1574 * 1.2566)) * 2.6) * ToNum(k_1571))))), Add(y_1570, ((V)(((FdLibm.Sin((j_1574 * 1.2566)) * 2.6) * ToNum(k_1571))))), ((V)((1.9 * ToNum(k_1571))))));
j_1574++;
}
}
Call(P_34, V.Undef, g_1535, ((V)(f_1573.Str)), c_1572);
Call(P_34, V.Undef, g_1535, Call(C_33, V.Undef, x_1569, y_1570, ((V)((1.3 * ToNum(k_1571))))), ((V)("#ffb84a")));
i_1566++;
}
}
}
if (SEq(GetC(o_1540, "bits", ref _ic1548[366]), (false ? V.True : V.False))) {
return default;
}
{
double i_1576 = 0;
double n_1577 = 0;
i_1576 = 0D;
n_1577 = Max(1D, Round((4D * kw_1544)));
while (true) {
if (!((i_1576 < n_1577))) break;
V sx_1579 = default;
V u_1580 = default;
V y_1581 = default;
double k_1582 = 0;
sx_1579 = Add(x0_1536, ((V)(((((i_1576 + 0.5) + ((ToNum(Call(rnd_1542, V.Undef)) - 0.5) * 0.6)) * w_1543) / n_1577))));
u_1580 = Call(rnd_1542, V.Undef);
y_1581 = Add(Add(y0_1538, ((V)(10D))), ((V)((ToNum(u_1580) * ((ToNum(y1_1539) - ToNum(y0_1538)) - 18D)))));
k_1582 = (1.5 + (ToNum(u_1580) * 0.9));
Call(P_34, V.Undef, g_1535, ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(sx_1579) - (7D * k_1582)))).S(" ").N(H532(ToNum(y_1581))).S("Q").N(H532((ToNum(sx_1579) - (6D * k_1582)))).S(" ").N(H532((ToNum(y_1581) - (6D * k_1582)))).S(" ").N(H532(ToNum(sx_1579))).S(" ").N(H532((ToNum(y_1581) - (6D * k_1582)))).S("Q").N(H532(ToNum(Add(sx_1579, ((V)((7D * k_1582))))))).S(" ").N(H532((ToNum(y_1581) - (6D * k_1582)))).S(" ").N(H532(ToNum(Add(sx_1579, ((V)((7D * k_1582))))))).S(" ").N(H532(ToNum(y_1581))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[77], _ln[77], ((V)("#6f757d")), ((V)(0.8))));
Call(P_34, V.Undef, g_1535, ((V)(JsStrBuf.Begin().S("M").N(H532((ToNum(sx_1579) - (4D * k_1582)))).S(" ").N(H532((ToNum(y_1581) - (3.6 * k_1582)))).S("Q").N(H532(ToNum(sx_1579))).S(" ").N(H532((ToNum(y_1581) - (5.6 * k_1582)))).S(" ").N(H532(ToNum(Add(sx_1579, ((V)((3D * k_1582))))))).S(" ").N(H532((ToNum(y_1581) - (4.4 * k_1582)))).End())), ((V)("none")), Lit(ref _sh[78], _ln[78], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
i_1576++;
}
}
return default;
}, 6, "", true), ref _ic793[367]);
SetC(YG_12, "yard", Fn((V _self1583, int _argc1584, V p_1590, V o_1591, V _a1588, V _a1589, V[] _rest1585) => {
MC[] _mc1614 = _mc;
IC[] _ic1596 = _ic;
V hz_1592 = default;
double kw_1593 = 0;
double kt_1594 = 0;
if (_self1583.IsNullish) _self1583 = GlobalV;
o_1591 = (o_1591 is var _t1595 && Truthy(_t1595) ? _t1595 : NewObj(0).V);
hz_1592 = (GetC(o_1591, "hz", ref _ic1596[368]) is var _t1597 && Truthy(_t1597) ? _t1597 : ((V)(250D)));
kw_1593 = (W_10 / 360D);
kt_1594 = H1598((ToNum(hz_1592) / 220D), 0.5, 1D);
if (!SEq(GetC(o_1591, "sky", ref _ic1596[369]), (false ? V.True : V.False))) {
Invoke(ST_32, "sky", p_1590, ((V)((-20D))), Add(hz_1592, ((V)(20D))), ((V)((W_10 * 0.6))), ((V)((ToNum(hz_1592) * 0.28))), ((V)(kt_1594)));
InvokeC(((kw_1593 > 1.5) ? Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))) : Arr(Arr(((V)(60D)), ((V)(50D)), ((V)(0.8))), Arr(((V)(270D)), ((V)(34D)), ((V)(0.7))))), "forEach", ref _mc1614[157], Fn((V _arrowThis1612, int _argc1599, V _a1601, V _a1602, V _a1603, V _a1604, V[] _rest1600) => {
MC[] _mc1613 = _mc;
V x_1607 = default;
V y_1609 = default;
V k_1611 = default;
{ V _t1605 = ListOf(_a1601);
{ V _t1606 = GetIdx(_t1605, 0D);
x_1607 = _t1606; }
{ V _t1608 = GetIdx(_t1605, 1D);
y_1609 = _t1608; }
{ V _t1610 = GetIdx(_t1605, 2D);
k_1611 = _t1610; }
}
return InvokeC(ST_32, "cloud", ref _mc1613[156], p_1590, x_1607, ((V)(((ToNum(y_1609) * ToNum(hz_1592)) / 250D))), ((V)((ToNum(k_1611) * Max(0.7, kt_1594)))));
}, 1, "", true));
}
if (!SEq(GetC(o_1591, "trees", ref _ic1596[370]), (false ? V.True : V.False))) {
double fy_1615 = 0;
fy_1615 = (ToNum(hz_1592) - 34D);
Call(P_34, V.Undef, p_1590, ((V)(JsStrBuf.Begin().S("M-10 ").N(H532(ToNum(hz_1592))).S("V").N(H532((ToNum(hz_1592) - (16D * kt_1594)))).S("Q").N(H532((W_10 * 0.25))).S(" ").N(H532((ToNum(hz_1592) - (28D * kt_1594)))).S(" ").N(H532((W_10 * 0.5))).S(" ").N(H532((ToNum(hz_1592) - (17D * kt_1594)))).S("T").N(H532((W_10 + 10D))).S(" ").N(H532((ToNum(hz_1592) - (16D * kt_1594)))).S("V").N(H532(ToNum(hz_1592))).S("Z").End())), ((V)("#cfe7bf")));
Invoke(ST_32, "trees", p_1590, ((V)(40D)), ((V)((W_10 + 30D))), ((V)((ToNum(hz_1592) - (12D * kt_1594)))), ((V)((115D * kt_1594))), ((V)((0.5 * kt_1594))), GetC(ST_32, "PALE", ref _ic1596[371]), ((V)(11D)));
Invoke(ST_32, "trees", p_1590, ((V)(60D)), ((V)((W_10 + 40D))), ((V)(Min(ToNum(Add(hz_1592, ((V)(2D)))), (fy_1615 + 26D)))), ((V)((170D * kt_1594))), ((V)(kt_1594)), GetC(ST_32, "LIVE", ref _ic1596[372]), ((V)(5D)));
}
if (!SEq(GetC(o_1591, "fence", ref _ic1596[373]), (false ? V.True : V.False))) {
Invoke(ST_32, "fence", p_1590, ((V)((-10D))), ((V)((W_10 + 10D))), ((V)((ToNum(hz_1592) - 34D))), ((V)(36D)));
}
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), hz_1592, ((V)((W_10 + 40D))), ((V)(((H_11 - ToNum(hz_1592)) + 20D))), ((V)("url(#ygGrassS)"))), p_1590);
Invoke(ST_32, "lawn", p_1590, ((V)((-10D))), ((V)((W_10 + 10D))), hz_1592, ((V)(H_11)), Lit(ref _sh[80], _ln[80], GetC(o_1591, "flowers", ref _ic1596[374]), GetC(o_1591, "bits", ref _ic1596[375]), ((V)(60D))));
return default;
}, 2, "", false), ref _ic793[376]);
Call(Fn((V _self1616, int _argc1617, V _a1619, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
MC[] _mc1625 = _mc;
IC[] _ic1624 = _ic;
V st_1623 = default;
if (_self1616.IsNullish) _self1616 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1624[377]), "getElementById", ref _mc1625[158], ((V)("yg-land-css"))))) {
return default;
}
st_1623 = InvokeC(GV("document", ref _ic1624[378]), "createElement", ref _mc1625[159], ((V)("style")));
SetC(st_1623, "id", ((V)("yg-land-css")), ref _ic1624[379]);
SetC(st_1623, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")), ref _ic1624[380]);
InvokeC(GetC(GV("document", ref _ic1624[381]), "head", ref _ic1624[382]), "appendChild", ref _mc1625[160], st_1623);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1626, int _argc1627, V _a1629, V _a1630, V _a1631, V _a1632, V[] _rest1628) => {
MC[] _mc1635 = _mc;
IC[] _ic1634 = _ic;
V st_1633 = default;
if (_self1626.IsNullish) _self1626 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1634[383]), "getElementById", ref _mc1635[161], ((V)("yg-v2-css"))))) {
return default;
}
st_1633 = InvokeC(GV("document", ref _ic1634[384]), "createElement", ref _mc1635[162], ((V)("style")));
SetC(st_1633, "id", ((V)("yg-v2-css")), ref _ic1634[385]);
SetC(st_1633, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())), ref _ic1634[386]);
InvokeC(GetC(GV("document", ref _ic1634[387]), "head", ref _ic1634[388]), "appendChild", ref _mc1635[163], st_1633);
return default;
}, 0, "css", false), V.Undef);
pid_36 = 0D;
SetC(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))), ref _ic793[389]);
thumb_40 = Fn((V _arrowThis1643, int _argc1636, V c_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
MC[] _mc1647 = _mc;
IC[] _ic1646 = _ic;
V R_1644 = default;
V s_1645 = default;
R_1644 = GetC(GV("window", ref _ic1646[390]), "SquishSquad", ref _ic1646[391]);
s_1645 = InvokeC(R_1644, "src", ref _mc1647[164], GetC(c_1642, "id", ref _ic1646[392]));
return ((GetC(GV("window", ref _ic1646[393]), "SQ_THUMBS", ref _ic1646[394]) is var _t1648 && !Truthy(_t1648) ? _t1648 : GetK(GetC(GV("window", ref _ic1646[395]), "SQ_THUMBS", ref _ic1646[396]), s_1645)) is var _t1649 && Truthy(_t1649) ? _t1649 : s_1645);
return default;
}, 1, "", true);
SetC(YG_12, "mount", Fn((V _self1650, int _argc1651, V el_1657, V _a1654, V _a1655, V _a1656, V[] _rest1652) => {
MC[] _mc1800 = _mc;
IC[] _ic1773 = _ic;
V root_1658 = default;
V app_1659 = default;
V stop_1660 = default;
V hubC_1661 = default;
V frame_1662 = default;
V hubEl_1663 = default;
V drawHub_1664 = default;
if (_self1650.IsNullish) _self1650 = GlobalV;
drawHub_1664 = Fn((V _self1665, int _argc1666, V _a1668, V _a1669, V _a1670, V _a1671, V[] _rest1667) => {
MC[] _mc1680 = _mc;
IC[] _ic1681 = _ic;
V pc_1672 = default;
V head_1673 = default;
V mute_1674 = default;
V me_1675 = default;
V meSt_1676 = default;
V meTx_1677 = default;
V strip_1678 = default;
V grid_1679 = default;
if (_self1665.IsNullish) _self1665 = GlobalV;
if (Truthy(hubC_1661)) {
InvokeC(hubC_1661, "destroy", ref _mc1680[165]);
hubC_1661 = V.Null;
}
SetC(hubEl_1663, "innerHTML", ((V)("")), ref _ic1681[397]);
pc_1672 = Call(playerC_39, V.Undef);
head_1673 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[81], _ln[81], ((V)("yg-hhead"))), hubEl_1663);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[82], _ln[82], ((V)("yg-htitle"))), head_1673, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[83], _ln[83], ((V)("yg-hsub"))), head_1673, ((V)("Play with the games in your backyard")));
mute_1674 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[84], _ln[84], ((V)("yg-mute")), ((V)("Sound on or off")), Fn((V _arrowThis1688, int _argc1682, V _a1684, V _a1685, V _a1686, V _a1687, V[] _rest1683) => {
MC[] _mc1690 = _mc;
IC[] _ic1689 = _ic;
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic1689[398]), "setItem", ref _mc1690[166], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1691) {
V e_1692 = default;
e_1692 = Caught(_ex1691);

}
SetC(mute_1674, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))), ref _ic1689[399]);
return default;
}, 0, "onclick", true)), head_1673, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1675 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[85], _ln[85], ((V)("yg-me"))), hubEl_1663);
meSt_1676 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[86], _ln[86], ((V)("yg-me-st"))), me_1675);
meTx_1677 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[87], _ln[87], ((V)("yg-me-tx"))), me_1675);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[88], _ln[88], ((V)("yg-me-k"))), meTx_1677, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[89], _ln[89], ((V)("yg-me-n"))), meTx_1677, (Truthy(pc_1672) ? GetC(pc_1672, "name", ref _ic1681[400]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[90], _ln[90], ((V)("yg-me-h"))), meTx_1677, ((V)("Pick anyone below")));
if (Truthy(pc_1672)) {
hubC_1661 = InvokeC(YG_12, "creature", ref _mc1680[167], meSt_1676, GetC(pc_1672, "key", ref _ic1681[401]), Lit(ref _sh[91], _ln[91], ((V)((W_10 / 2D))), ((V)((H_11 * 0.92))), ((V)((H_11 * 0.95))), ((V)(1D))));
OpSetC(GetC(GetC(hubC_1661, "host", ref _ic1681[402]), "style", ref _ic1681[403]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")), ref _ic1681[404]);
InvokeC(hubC_1661, "play", ref _mc1680[168], ((V)("happy")));
Call(GV("setTimeout", ref _ic1681[405]), V.Undef, Fn((V _arrowThis1708, int _argc1702, V _a1704, V _a1705, V _a1706, V _a1707, V[] _rest1703) => {
MC[] _mc1709 = _mc;
return (hubC_1661 is var _t1710 && !Truthy(_t1710) ? _t1710 : InvokeC(hubC_1661, "play", ref _mc1709[170], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1678 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[92], _ln[92], ((V)("yg-strip")), ((V)("list"))), hubEl_1663);
InvokeC(Call(roster_38, V.Undef), "forEach", ref _mc1680[172], Fn((V _arrowThis1718, int _argc1711, V c_1717, V _a1714, V _a1715, V _a1716, V[] _rest1712) => {
IC[] _ic1720 = _ic;
V b_1719 = default;
b_1719 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[93], _ln[93], ((V)(string.Concat("yg-pick", (Truthy((pc_1672 is var _t1721 && !Truthy(_t1721) ? _t1721 : (SEq(GetC(c_1717, "id", ref _ic1720[406]), GetC(pc_1672, "id", ref _ic1720[407])) ? V.True : V.False))) ? " on" : "")))), GetC(c_1717, "name", ref _ic1720[408]), GetC(c_1717, "name", ref _ic1720[409]), ((V)("listitem")), Fn((V _arrowThis1728, int _argc1722, V _a1724, V _a1725, V _a1726, V _a1727, V[] _rest1723) => {
MC[] _mc1730 = _mc;
IC[] _ic1729 = _ic;
SetC(SAVE_23, "player", GetC(c_1717, "id", ref _ic1729[410]), ref _ic1729[411]);
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _mc1730[171]);
Call(drawHub_1664, V.Undef);
return default;
}, 0, "onclick", true)), strip_1678);
Call(D_14, V.Undef, ((V)("img")), Lit(ref _sh[94], _ln[94], Call(thumb_40, V.Undef, c_1717), ((V)("")), ((V)("lazy"))), b_1719);
return default;
}, 1, "", true));
Call(GV("setTimeout", ref _ic1681[420]), V.Undef, Fn((V _arrowThis1747, int _argc1741, V _a1743, V _a1744, V _a1745, V _a1746, V[] _rest1742) => {
MC[] _mc1748 = _mc;
IC[] _ic1749 = _ic;
V on_1738 = default;
on_1738 = InvokeC(strip_1678, "querySelector", ref _mc1748[174], ((V)(".on")));
if (Truthy(on_1738)) {
SetC(strip_1678, "scrollLeft", ((V)(((ToNum(GetC(on_1738, "offsetLeft", ref _ic1749[416])) - (ToNum(GetC(strip_1678, "clientWidth", ref _ic1749[417])) / 2D)) + (ToNum(GetC(on_1738, "offsetWidth", ref _ic1749[418])) / 2D)))), ref _ic1749[419]);
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1679 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[95], _ln[95], ((V)("yg-grid"))), hubEl_1663);
InvokeC(GetC(YG_12, "GAMES", ref _ic1681[434]), "forEach", ref _mc1680[178], Fn((V _arrowThis1757, int _argc1750, V G_1756, V _a1753, V _a1754, V _a1755, V[] _rest1751) => {
MC[] _mc1772 = _mc;
IC[] _ic1760 = _ic;
V b_1758 = default;
V ic_1759 = default;
b_1758 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[96], _ln[96], ((V)("yg-gcard")), ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1756, "color", ref _ic1760[421]) is var _t1761 && Truthy(_t1761) ? _t1761 : ((V)("#ff8a3d")))).End())), Fn((V _arrowThis1768, int _argc1762, V _a1764, V _a1765, V _a1766, V _a1767, V[] _rest1763) => {
MC[] _mc1769 = _mc;
InvokeC(SFX_30, "pop", ref _mc1769[175]);
InvokeC(app_1659, "play", ref _mc1769[176], G_1756);
return default;
}, 0, "onclick", true)), grid_1679);
ic_1759 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[97], _ln[97], ((V)("yg-gic"))), b_1758);
SetC(ic_1759, "innerHTML", (GetC(G_1756, "icon", ref _ic1760[422]) is var _t1770 && Truthy(_t1770) ? _t1770 : ((V)(""))), ref _ic1760[423]);
if (Truthy((GetC(ic_1759, "firstChild", ref _ic1760[424]) is var _t1771 && !Truthy(_t1771) ? _t1771 : GetC(GetC(ic_1759, "firstChild", ref _ic1760[425]), "setAttribute", ref _ic1760[426])))) {
InvokeC(GetC(ic_1759, "firstChild", ref _ic1760[427]), "setAttribute", ref _mc1772[177], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[98], _ln[98], ((V)("yg-gname"))), b_1758, GetC(G_1756, "name", ref _ic1760[428]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[99], _ln[99], ((V)("yg-gitem"))), b_1758, GetC(G_1756, "item", ref _ic1760[429]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[100], _ln[100], ((V)("yg-gbest"))), b_1758, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic1760[432]), GetC(G_1756, "id", ref _ic1760[433]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic1760[430]), GetC(G_1756, "id", ref _ic1760[431]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[101], _ln[101], ((V)("yg-foot"))), hubEl_1663, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
SetC(el_1657, "innerHTML", ((V)("")), ref _ic1773[435]);
root_1658 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[102], _ln[102], ((V)("yg-root"))), el_1657);
app_1659 = Lit(ref _sh[103], _ln[103], root_1658);
stop_1660 = V.Null;
hubC_1661 = V.Null;
frame_1662 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[104], _ln[104], ((V)("yg-frame"))), root_1658);
SetC(app_1659, "frame", frame_1662, ref _ic1773[436]);
SetC(app_1659, "stage", Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[105], _ln[105], ((V)("yg-stage"))), frame_1662), ref _ic1773[437]);
hubEl_1663 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[106], _ln[106], ((V)("yg-hubwrap"))), frame_1662);
SetC(app_1659, "hub", Fn((V _arrowThis1780, int _argc1774, V _a1776, V _a1777, V _a1778, V _a1779, V[] _rest1775) => {
MC[] _mc1782 = _mc;
IC[] _ic1781 = _ic;
if (Truthy(stop_1660)) {
Call(stop_1660, V.Undef);
stop_1660 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
SetC(YG_12, "W", ((V)(W_10)), ref _ic1781[438]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic1781[439]);
InvokeC(GetC(frame_1662, "classList", ref _ic1781[440]), "remove", ref _mc1782[179], ((V)("yg-port")));
SetC(GetC(app_1659, "stage", ref _ic1781[441]), "innerHTML", ((V)("")), ref _ic1781[442]);
SetC(GetC(GetC(app_1659, "stage", ref _ic1781[443]), "style", ref _ic1781[444]), "display", ((V)("none")), ref _ic1781[445]);
SetC(GetC(hubEl_1663, "style", ref _ic1781[446]), "display", ((V)("")), ref _ic1781[447]);
Call(drawHub_1664, V.Undef);
return default;
}, 0, "", true), ref _ic1773[448]);
SetC(app_1659, "play", Fn((V _arrowThis1790, int _argc1783, V G_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
MC[] _mc1791 = _mc;
IC[] _ic1792 = _ic;
if (Truthy(stop_1660)) {
Call(stop_1660, V.Undef);
stop_1660 = V.Null;
}
if (Truthy(hubC_1661)) {
InvokeC(hubC_1661, "destroy", ref _mc1791[180]);
hubC_1661 = V.Null;
}
InvokeC(GetC(frame_1662, "classList", ref _ic1792[450]), "toggle", ref _mc1791[181], ((V)("yg-port")), (!(Truthy(GetC(G_1789, "land", ref _ic1792[449]))) ? V.True : V.False));
SetC(GetC(hubEl_1663, "style", ref _ic1792[451]), "display", ((V)("none")), ref _ic1792[452]);
SetC(GetC(GetC(app_1659, "stage", ref _ic1792[453]), "style", ref _ic1792[454]), "display", ((V)("")), ref _ic1792[455]);
stop_1660 = Call(run_37, V.Undef, app_1659, G_1789);
return default;
}, 1, "", true), ref _ic1773[456]);
SetC(YG_12, "_hub", Fn((V _arrowThis1799, int _argc1793, V _a1795, V _a1796, V _a1797, V _a1798, V[] _rest1794) => {
if (!(Truthy(stop_1660))) {
Call(drawHub_1664, V.Undef);
}
return default;
}, 0, "", true), ref _ic1773[457]);
SetC(YG_12, "_app", app_1659, ref _ic1773[458]);
InvokeC(app_1659, "hub", ref _mc1800[182]);
return app_1659;
return default;
}, 1, "", false), ref _ic793[459]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
