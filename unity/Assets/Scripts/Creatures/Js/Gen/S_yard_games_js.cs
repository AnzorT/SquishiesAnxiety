// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H473(double v_474) { return (Round((v_474 * 100D)) / 100D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(419);
_mc = NewMC(174);
_sh = new Shape[98];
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
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "opacity", "transform" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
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
MC[] _mc912 = _mc;
IC[] _ic734 = _ic;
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
double pid_32 = 0;
V run_33 = default;
V roster_34 = default;
V playerC_35 = default;
V thumb_36 = default;
if (_self1.IsNullish) _self1 = GlobalV;
tone_28 = Fn((V _self37, int _argc38, V f0_44, V f1_45, V dur_46, V type_47, V[] _rest39) => {
MC[] _mc56 = _mc;
IC[] _ic54 = _ic;
V a_50 = default;
V t_51 = default;
V o_52 = default;
V g_53 = default;
V vol_48 = default;
V delay_49 = default;
if (_self37.IsNullish) _self37 = GlobalV;
vol_48 = (_argc38 > 4 ? _rest39[0] : V.Undef);
delay_49 = (_argc38 > 5 ? _rest39[1] : V.Undef);
a_50 = Call(ac_27, V.Undef);
if (!(Truthy(a_50))) {
return default;
}
t_51 = Add(GetC(a_50, "currentTime", ref _ic54[0]), (delay_49 is var _t55 && Truthy(_t55) ? _t55 : ((V)(0D))));
o_52 = InvokeC(a_50, "createOscillator", ref _mc56[0]);
g_53 = InvokeC(a_50, "createGain", ref _mc56[1]);
SetC(o_52, "type", (type_47 is var _t57 && Truthy(_t57) ? _t57 : ((V)("sine"))), ref _ic54[1]);
InvokeC(GetC(o_52, "frequency", ref _ic54[2]), "setValueAtTime", ref _mc56[2], f0_44, t_51);
if (Truthy(f1_45)) {
InvokeC(GetC(o_52, "frequency", ref _ic54[3]), "exponentialRampToValueAtTime", ref _mc56[3], f1_45, Add(t_51, dur_46));
}
InvokeC(GetC(g_53, "gain", ref _ic54[4]), "setValueAtTime", ref _mc56[4], ((V)(0.0001)), t_51);
InvokeC(GetC(g_53, "gain", ref _ic54[5]), "exponentialRampToValueAtTime", ref _mc56[5], (vol_48 is var _t58 && Truthy(_t58) ? _t58 : ((V)(0.18))), Add(t_51, ((V)(0.012))));
InvokeC(GetC(g_53, "gain", ref _ic54[6]), "exponentialRampToValueAtTime", ref _mc56[6], ((V)(0.0001)), Add(t_51, dur_46));
InvokeC(o_52, "connect", ref _mc56[7], g_53);
InvokeC(g_53, "connect", ref _mc56[8], GetC(a_50, "destination", ref _ic54[7]));
InvokeC(o_52, "start", ref _mc56[9], t_51);
InvokeC(o_52, "stop", ref _mc56[10], Add(Add(t_51, dur_46), ((V)(0.02))));
return default;
}, 6, "tone", false);
noise_29 = Fn((V _self59, int _argc60, V dur_66, V vol_67, V lp_68, V delay_69, V[] _rest61) => {
MC[] _mc80 = _mc;
IC[] _ic78 = _ic;
V a_70 = default;
V t_71 = default;
double n_72 = 0;
V b_73 = default;
V d_74 = default;
V s_75 = default;
V f_76 = default;
V g_77 = default;
if (_self59.IsNullish) _self59 = GlobalV;
a_70 = Call(ac_27, V.Undef);
if (!(Truthy(a_70))) {
return default;
}
t_71 = Add(GetC(a_70, "currentTime", ref _ic78[8]), (delay_69 is var _t79 && Truthy(_t79) ? _t79 : ((V)(0D))));
n_72 = System.Math.Floor((ToNum(GetC(a_70, "sampleRate", ref _ic78[9])) * ToNum(dur_66)));
b_73 = InvokeC(a_70, "createBuffer", ref _mc80[11], ((V)(1D)), ((V)(n_72)), GetC(a_70, "sampleRate", ref _ic78[10]));
d_74 = InvokeC(b_73, "getChannelData", ref _mc80[12], ((V)(0D)));
{
double i_81 = 0;
i_81 = 0D;
while (true) {
if (!((i_81 < n_72))) break;
SetIdx(d_74, i_81, ((V)((((ToNum(InvokeC(GV("Math", ref _ic78[11]), "random", ref _mc80[13])) * 2D) - 1D) * Pow((1D - (i_81 / n_72)), 2D)))));
i_81++;
}
}
s_75 = InvokeC(a_70, "createBufferSource", ref _mc80[14]);
f_76 = InvokeC(a_70, "createBiquadFilter", ref _mc80[15]);
g_77 = InvokeC(a_70, "createGain", ref _mc80[16]);
SetC(s_75, "buffer", b_73, ref _ic78[12]);
SetC(f_76, "type", ((V)("lowpass")), ref _ic78[13]);
SetC(GetC(f_76, "frequency", ref _ic78[14]), "value", (lp_68 is var _t83 && Truthy(_t83) ? _t83 : ((V)(1800D))), ref _ic78[15]);
SetC(GetC(g_77, "gain", ref _ic78[16]), "value", (vol_67 is var _t84 && Truthy(_t84) ? _t84 : ((V)(0.2))), ref _ic78[17]);
InvokeC(s_75, "connect", ref _mc80[17], f_76);
InvokeC(f_76, "connect", ref _mc80[18], g_77);
InvokeC(g_77, "connect", ref _mc80[19], GetC(a_70, "destination", ref _ic78[18]));
InvokeC(s_75, "start", ref _mc80[20], t_71);
return default;
}, 4, "noise", false);
defs_31 = Fn((V _self85, int _argc86, V svg_92, V _a89, V _a90, V _a91, V[] _rest87) => {
IC[] _ic94 = _ic;
V d_93 = default;
if (_self85.IsNullish) _self85 = GlobalV;
d_93 = Call(S_13, V.Undef, ((V)("defs")), NewObj(0).V, svg_92);
SetC(d_93, "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"ygBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<radialGradient id=\"ygWhite\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.6\" stop-color=\"#eef0f6\"/><stop offset=\"1\" stop-color=\"#b8bccb\"/></radialGradient>").S("<radialGradient id=\"ygGlow\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ygSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cc6ff\"/><stop offset=\"0.65\" stop-color=\"#bfe6ff\"/><stop offset=\"1\" stop-color=\"#eaf7ff\"/></linearGradient>").S("<linearGradient id=\"ygGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5fb04a\"/></linearGradient>").S("<linearGradient id=\"ygWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#c98d54\"/><stop offset=\"0.5\" stop-color=\"#e2ad74\"/><stop offset=\"1\" stop-color=\"#b47740\"/></linearGradient>").S("<filter id=\"ygFuzz\" x=\"-10%\" y=\"-10%\" width=\"120%\" height=\"120%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"1.6\" numOctaves=\"2\" seed=\"4\"/><feColorMatrix values=\"0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 0.16 0\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"screen\"/></filter>").S("<filter id=\"ygSoft\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"2.2\"/></filter>").End())), ref _ic94[19]);
return default;
}, 1, "defs", false);
run_33 = Fn((V _self95, int _argc96, V app_102, V G_103, V _a100, V _a101, V[] _rest97) => {
MC[] _mc317 = _mc;
IC[] _ic316 = _ic;
V R_104 = default;
V pl_105 = default;
V stageWrap_106 = default;
V now0_107 = default;
V bg_108 = default;
V crL_109 = default;
V fg_110 = default;
V hud_111 = default;
V inp_112 = default;
V ov_113 = default;
V top_114 = default;
V back_115 = default;
V ttl_116 = default;
V pills_117 = default;
V scP_118 = default;
V tmP_119 = default;
V hint_120 = default;
V toastL_121 = default;
V alive_122 = default;
V playing_123 = default;
V score_124 = default;
V left_125 = default;
V raf_126 = default;
V last_127 = default;
V inst_128 = default;
V parts_129 = default;
V creatures_130 = default;
V ended_131 = default;
V ctx_132 = default;
V results_133 = default;
V opts_134 = default;
V intro_135 = default;
V start_136 = default;
V loop_137 = default;
V pt_138 = default;
V up_139 = default;
V key_140 = default;
if (_self95.IsNullish) _self95 = GlobalV;
results_133 = Fn((V _self141, int _argc142, V extra_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc165 = _mc;
IC[] _ic154 = _ic;
V best_149 = default;
V nb_150 = default;
V st_151 = default;
V card_152 = default;
V row_153 = default;
if (_self141.IsNullish) _self141 = GlobalV;
if (!(Truthy(alive_122))) {
return default;
}
best_149 = (GetK(GetC(SAVE_23, "best", ref _ic154[20]), GetC(G_103, "id", ref _ic154[21])) is var _t155 && Truthy(_t155) ? _t155 : ((V)(0D)));
nb_150 = (Gt(score_124, best_149) ? V.True : V.False);
if (Truthy(nb_150)) {
SetK(GetC(SAVE_23, "best", ref _ic154[22]), GetC(G_103, "id", ref _ic154[23]), score_124);
}
SetK(GetC(SAVE_23, "plays", ref _ic154[26]), GetC(G_103, "id", ref _ic154[27]), Add((GetK(GetC(SAVE_23, "plays", ref _ic154[24]), GetC(G_103, "id", ref _ic154[25])) is var _t156 && Truthy(_t156) ? _t156 : ((V)(0D))), ((V)(1D))));
Call(save_24, V.Undef);
st_151 = (Truthy(GetC(G_103, "stars", ref _ic154[29])) ? GetLen(InvokeC(GetC(G_103, "stars", ref _ic154[28]), "filter", ref _mc165[21], Fn((V _arrowThis164, int _argc157, V v_163, V _a160, V _a161, V _a162, V[] _rest158) => {
return (Ge(score_124, v_163) ? V.True : V.False);
}, 1, "", true))) : ((V)(0D)));
if (Truthy((nb_150 is var _t166 && Truthy(_t166) ? _t166 : (GeN(st_151, 2D) ? V.True : V.False)))) {
InvokeC(SFX_30, "win", ref _mc165[22]);
}
SetC(ov_113, "innerHTML", ((V)("")), ref _ic154[30]);
SetC(ov_113, "className", ((V)("yg-ov yg-show")), ref _ic154[31]);
card_152 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[0], _ln[0], ((V)("yg-card yg-res"))), ov_113);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[1], _ln[1], ((V)("yg-res-t"))), card_152, (GetC(extra_148, "title", ref _ic154[32]) is var _t167 && Truthy(_t167) ? _t167 : ((V)((GeN(st_151, 3D) ? "Amazing!" : (SEqN(st_151, 2D) ? "Great job!" : (SEqN(st_151, 1D) ? "Nice!" : "Good try!")))))));
if (Truthy(GetC(G_103, "stars", ref _ic154[33]))) {
V sr_168 = default;
sr_168 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[2], _ln[2], ((V)("yg-stars"))), card_152);
{
double i_169 = 0;
i_169 = 0D;
while (true) {
if (!((i_169 < 3D))) break;
Call(D_14, V.Undef, ((V)("span")), Lit(ref _sh[3], _ln[3], ((V)(string.Concat("yg-star", (Lt(((V)(i_169)), st_151) ? " on" : "")))), ((V)(JsStrBuf.Begin().S("animation-delay:").N(((i_169 * 0.15) + 0.1)).S("s").End()))), sr_168, ((V)("\u2605")));
i_169++;
}
}
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[4], _ln[4], ((V)("yg-res-score"))), card_152, ((V)(ToStrS(score_124))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[5], _ln[5], ((V)("yg-res-sub"))), card_152, ((V)(string.Concat((Truthy(GetC(extra_148, "sub", ref _ic154[35])) ? JsStrBuf.Begin().V(GetC(extra_148, "sub", ref _ic154[34])).S(" \u00b7 ").End() : ""), (Truthy(nb_150) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_149).End())))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[6], _ln[6], ((V)("yg-res-coins"))), card_152, ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((ToNum(score_124) * ToNum((GetC(G_103, "coinK", ref _ic154[36]) is var _t171 && Truthy(_t171) ? _t171 : ((V)(1D)))))))).S(" coins (preview)").End())));
row_153 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[7], _ln[7], ((V)("yg-row"))), card_152);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[8], _ln[8], ((V)("yg-btn yg-ghost")), Fn((V _arrowThis178, int _argc172, V _a174, V _a175, V _a176, V _a177, V[] _rest173) => {
MC[] _mc179 = _mc;
return InvokeC(app_102, "hub", ref _mc179[23]);
}, 0, "onclick", true)), row_153, ((V)((Truthy(GetC(GV("window", ref _ic154[37]), "SquishApp", ref _ic154[38])) ? "Yard games" : "Yard"))));
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[9], _ln[9], ((V)("yg-btn")), Fn((V _arrowThis186, int _argc180, V _a182, V _a183, V _a184, V _a185, V[] _rest181) => {
MC[] _mc187 = _mc;
return InvokeC(app_102, "play", ref _mc187[24], G_103);
}, 0, "onclick", true)), row_153, ((V)("Play again")));
if (Truthy((GetC(GV("window", ref _ic154[39]), "SquishApp", ref _ic154[40]) is var _t188 && !Truthy(_t188) ? _t188 : GetC(GetC(GV("window", ref _ic154[41]), "SquishApp", ref _ic154[42]), "yardPopup", ref _ic154[43])))) {
try {
InvokeC(GetC(GV("window", ref _ic154[44]), "SquishApp", ref _ic154[45]), "yardPopup", ref _mc165[25], card_152, ((V)("result")), st_151);
} catch (System.Exception _ex189) {
V e_190 = default;
e_190 = Caught(_ex189);
InvokeC(GV("console", ref _ic154[46]), "warn", ref _mc165[26], ((V)("[yard popup]")), e_190);
}
}
if (Truthy((inst_128 is var _t191 && !Truthy(_t191) ? _t191 : GetC(inst_128, "celebrate", ref _ic154[47])))) {
try {
InvokeC(inst_128, "celebrate", ref _mc165[27], st_151);
} catch (System.Exception _ex192) {
V e_193 = default;
e_193 = Caught(_ex192);

}
}
return default;
}, 1, "results", false);
opts_134 = Fn((V _self194, int _argc195, V card_201, V _a198, V _a199, V _a200, V[] _rest196) => {
MC[] _mc234 = _mc;
IC[] _ic203 = _ic;
V op_202 = default;
if (_self194.IsNullish) _self194 = GlobalV;
if (!(Truthy(GetC(G_103, "options", ref _ic203[48])))) {
return default;
}
op_202 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[10], _ln[10], ((V)("yg-opts"))), card_201);
InvokeC(GetC(G_103, "options", ref _ic203[61]), "forEach", ref _mc234[32], Fn((V _arrowThis211, int _argc204, V o2_210, V _a207, V _a208, V _a209, V[] _rest205) => {
IC[] _ic213 = _ic;
V b_212 = default;
b_212 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[11], _ln[11], ((V)(string.Concat("yg-opt", ((SEq(GetC(G_103, "_opt", ref _ic213[49]), GetC(o2_210, "id", ref _ic213[50])) || (!(Truthy(GetC(G_103, "_opt", ref _ic213[51]))) && SEq(o2_210, GetI(GetC(G_103, "options", ref _ic213[52]), 0)))) ? " on" : "")))), Fn((V _arrowThis220, int _argc214, V _a216, V _a217, V _a218, V _a219, V[] _rest215) => {
MC[] _mc232 = _mc;
IC[] _ic221 = _ic;
SetC(G_103, "_opt", GetC(o2_210, "id", ref _ic221[53]), ref _ic221[54]);
InvokeC(new ArrBuilder().Spread(GetC(op_202, "children", ref _ic221[56])).V, "forEach", ref _mc232[29], Fn((V _arrowThis229, int _argc222, V x_228, V _a225, V _a226, V _a227, V[] _rest223) => {
MC[] _mc231 = _mc;
IC[] _ic230 = _ic;
return InvokeC(GetC(x_228, "classList", ref _ic230[55]), "remove", ref _mc231[28], ((V)("on")));
}, 1, "", true));
InvokeC(GetC(b_212, "classList", ref _ic221[57]), "add", ref _mc232[30], ((V)("on")));
if (Truthy((inst_128 is var _t233 && !Truthy(_t233) ? _t233 : GetC(inst_128, "option", ref _ic221[58])))) {
InvokeC(inst_128, "option", ref _mc232[31], GetC(o2_210, "id", ref _ic221[59]));
}
return default;
}, 0, "onclick", true)), op_202, GetC(o2_210, "label", ref _ic213[60]));
return default;
}, 1, "", true));
return default;
}, 1, "opts", false);
intro_135 = Fn((V _self235, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
MC[] _mc251 = _mc;
IC[] _ic247 = _ic;
V PO_242 = default;
V art_243 = default;
V card_244 = default;
V ic_245 = default;
V ul_246 = default;
if (_self235.IsNullish) _self235 = GlobalV;
SetC(ov_113, "innerHTML", ((V)("")), ref _ic247[62]);
PO_242 = (GetC(YG_12, "POSTER", ref _ic247[63]) is var _t248 && !Truthy(_t248) ? _t248 : GetK(GetC(YG_12, "POSTER", ref _ic247[64]), GetC(G_103, "id", ref _ic247[65])));
art_243 = ((V)(""));
if (Truthy(PO_242)) {
try {
art_243 = Call(PO_242, V.Undef, ((V)(JsStrBuf.Begin().S("ygp").N(++pid_32).S("_").End())), Lit(ref _sh[12], _ln[12], Call(thumb_36, V.Undef, pl_105), GetC(pl_105, "name", ref _ic247[66])));
} catch (System.Exception _ex249) {
V e_250 = default;
e_250 = Caught(_ex249);
InvokeC(GV("console", ref _ic247[68]), "warn", ref _mc251[33], ((V)("YardGames poster")), GetC(G_103, "id", ref _ic247[67]), e_250);
}
}
if (Truthy(art_243)) {
V artEl_252 = default;
V sh_253 = default;
V ul_254 = default;
SetC(ov_113, "className", ((V)("yg-ov yg-show yg-intro")), ref _ic247[69]);
InvokeC(GetC(ov_113, "style", ref _ic247[71]), "setProperty", ref _mc251[34], ((V)("--gc")), (GetC(G_103, "color", ref _ic247[70]) is var _t255 && Truthy(_t255) ? _t255 : ((V)("#ff8a3d"))));
InvokeC(GetC(GetC(app_102, "root", ref _ic247[72]), "classList", ref _ic247[73]), "add", ref _mc251[35], ((V)("yg-introing")));
artEl_252 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[13], _ln[13], ((V)("yg-iart"))), ov_113);
SetC(artEl_252, "innerHTML", art_243, ref _ic247[74]);
if (Truthy(GetC(YG_12, "posterRig", ref _ic247[75]))) {
try {
InvokeC(YG_12, "posterRig", ref _mc251[36], artEl_252, GetC(pl_105, "key", ref _ic247[76]), Lit(ref _sh[14], _ln[14], (inst_128 is var _t256 && !Truthy(_t256) ? _t256 : GetC(inst_128, "oppKey", ref _ic247[77]))));
} catch (System.Exception _ex257) {
V e_258 = default;
e_258 = Caught(_ex257);
InvokeC(GV("console", ref _ic247[78]), "warn", ref _mc251[37], ((V)("YardGames poster rig")), e_258);
}
}
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[15], _ln[15], ((V)("yg-iback")), ((V)("Back to the yard")), Fn((V _arrowThis265, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
MC[] _mc266 = _mc;
return InvokeC(app_102, "hub", ref _mc266[38]);
}, 0, "onclick", true)), ov_113, ((V)("\u2039")));
sh_253 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[16], _ln[16], ((V)("yg-isheet")), ((V)("dialog")), GetC(G_103, "name", ref _ic247[79])), ov_113);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[17], _ln[17], ((V)("yg-ihead"))), sh_253, ((V)("How to play")));
ul_254 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[18], _ln[18], ((V)("yg-how"))), sh_253);
InvokeC((GetC(G_103, "how", ref _ic247[80]) is var _t275 && Truthy(_t275) ? _t275 : Arr()), "forEach", ref _mc251[39], Fn((V _arrowThis274, int _argc267, V t_273, V _a270, V _a271, V _a272, V[] _rest268) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_254, t_273);
}, 1, "", true));
Call(opts_134, V.Undef, sh_253);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[19], _ln[19], ((V)("yg-btn yg-go")), Fn((V _arrowThis282, int _argc276, V _a278, V _a279, V _a280, V _a281, V[] _rest277) => {
MC[] _mc284 = _mc;
IC[] _ic283 = _ic;
Call(ac_27, V.Undef);
SetC(ov_113, "className", ((V)("yg-ov")), ref _ic283[81]);
InvokeC(GetC(GetC(app_102, "root", ref _ic283[82]), "classList", ref _ic283[83]), "remove", ref _mc284[40], ((V)("yg-introing")));
Call(start_136, V.Undef);
return default;
}, 0, "onclick", true)), sh_253, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[20], _ln[20], ((V)("yg-best"))), sh_253, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic247[86]), GetC(G_103, "id", ref _ic247[87]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic247[84]), GetC(G_103, "id", ref _ic247[85]))).End() : "No best yet"))));
if (Truthy((GetC(GV("window", ref _ic247[88]), "SquishApp", ref _ic247[89]) is var _t285 && !Truthy(_t285) ? _t285 : GetC(GetC(GV("window", ref _ic247[90]), "SquishApp", ref _ic247[91]), "yardPopup", ref _ic247[92])))) {
try {
InvokeC(GetC(GV("window", ref _ic247[93]), "SquishApp", ref _ic247[94]), "yardPopup", ref _mc251[41], sh_253, ((V)("intro")));
} catch (System.Exception _ex286) {
V e_287 = default;
e_287 = Caught(_ex286);
InvokeC(GV("console", ref _ic247[95]), "warn", ref _mc251[42], ((V)("[yard popup]")), e_287);
}
}
return default;
}
SetC(ov_113, "className", ((V)("yg-ov yg-show")), ref _ic247[96]);
card_244 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[21], _ln[21], ((V)("yg-card"))), ov_113);
ic_245 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[22], _ln[22], ((V)("yg-ic"))), card_244);
SetC(ic_245, "innerHTML", (GetC(G_103, "icon", ref _ic247[97]) is var _t288 && Truthy(_t288) ? _t288 : ((V)(""))), ref _ic247[98]);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[23], _ln[23], ((V)("yg-card-t"))), card_244, GetC(G_103, "name", ref _ic247[99]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[24], _ln[24], ((V)("yg-card-s"))), card_244, ((V)(JsStrBuf.Begin().S("Yard: ").V(GetC(G_103, "item", ref _ic247[100])).End())));
ul_246 = Call(D_14, V.Undef, ((V)("ul")), Lit(ref _sh[25], _ln[25], ((V)("yg-how"))), card_244);
InvokeC((GetC(G_103, "how", ref _ic247[101]) is var _t297 && Truthy(_t297) ? _t297 : Arr()), "forEach", ref _mc251[43], Fn((V _arrowThis296, int _argc289, V t_295, V _a292, V _a293, V _a294, V[] _rest290) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_246, t_295);
}, 1, "", true));
Call(opts_134, V.Undef, card_244);
Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[26], _ln[26], ((V)("yg-btn yg-go")), Fn((V _arrowThis304, int _argc298, V _a300, V _a301, V _a302, V _a303, V[] _rest299) => {
IC[] _ic305 = _ic;
Call(ac_27, V.Undef);
SetC(ov_113, "className", ((V)("yg-ov")), ref _ic305[102]);
Call(start_136, V.Undef);
return default;
}, 0, "onclick", true)), card_244, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[27], _ln[27], ((V)("yg-best"))), card_244, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic247[105]), GetC(G_103, "id", ref _ic247[106]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic247[103]), GetC(G_103, "id", ref _ic247[104]))).End() : "No best yet"))));
return default;
}, 0, "intro", false);
start_136 = Fn((V _self306, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {
MC[] _mc315 = _mc;
IC[] _ic313 = _ic;
if (_self306.IsNullish) _self306 = GlobalV;
playing_123 = (true ? V.True : V.False);
ended_131 = (false ? V.True : V.False);
score_124 = ((V)(0D));
SetC(scP_118, "textContent", ((V)("0")), ref _ic313[107]);
left_125 = (GetC(G_103, "dur", ref _ic313[108]) is var _t314 && Truthy(_t314) ? _t314 : ((V)(0D)));
Invoke(ctx_132, "toast", ((V)("Go!")), ((V)((W_10 / 2D))), ((V)((H_11 * 0.42))), ((V)("#ffffff")), (true ? V.True : V.False));
InvokeC(SFX_30, "pop", ref _mc315[44]);
if (Truthy(GetC(inst_128, "start", ref _ic313[109]))) {
InvokeC(inst_128, "start", ref _mc315[45]);
}
return default;
}, 0, "start", false);
W_10 = (Truthy(GetC(G_103, "land", ref _ic316[110])) ? 780D : 360D);
H_11 = (Truthy(GetC(G_103, "land", ref _ic316[111])) ? 360D : 640D);
SetC(YG_12, "W", ((V)(W_10)), ref _ic316[112]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic316[113]);
R_104 = GetC(GV("window", ref _ic316[114]), "SquishSquad", ref _ic316[115]);
pl_105 = Call(playerC_35, V.Undef);
stageWrap_106 = GetC(app_102, "stage", ref _ic316[116]);
now0_107 = InvokeC(GV("performance", ref _ic316[117]), "now", ref _mc317[46]);
SetC(stageWrap_106, "innerHTML", ((V)("")), ref _ic316[118]);
InvokeC(GetC(GetC(app_102, "root", ref _ic316[119]), "classList", ref _ic316[120]), "add", ref _mc317[47], ((V)("yg-playing")));
bg_108 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_106);
Call(defs_31, V.Undef, bg_108);
crL_109 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[29], _ln[29], ((V)("yg-layer yg-crl"))), stageWrap_106);
fg_110 = Call(S_13, V.Undef, ((V)("svg")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End())), ((V)("yg-layer")), ((V)("none"))), stageWrap_106);
hud_111 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[31], _ln[31], ((V)("yg-hud"))), stageWrap_106);
inp_112 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("yg-input"))), stageWrap_106);
ov_113 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("yg-ov"))), stageWrap_106);
top_114 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[34], _ln[34], ((V)("yg-top"))), hud_111);
back_115 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[35], _ln[35], ((V)("yg-back")), ((V)("Back to the yard"))), top_114, ((V)("\u2039")));
ttl_116 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[36], _ln[36], ((V)("yg-ttl"))), top_114, GetC(G_103, "name", ref _ic316[121]));
pills_117 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[37], _ln[37], ((V)("yg-pills"))), top_114);
scP_118 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[38], _ln[38], ((V)("yg-pill yg-score"))), pills_117, ((V)("0")));
tmP_119 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[39], _ln[39], ((V)("yg-pill yg-time"))), pills_117, ((V)("")));
hint_120 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[40], _ln[40], ((V)("yg-hint"))), hud_111, (GetC(G_103, "hint", ref _ic316[122]) is var _t318 && Truthy(_t318) ? _t318 : ((V)(""))));
toastL_121 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[41], _ln[41], ((V)("yg-toasts"))), stageWrap_106);
alive_122 = (true ? V.True : V.False);
playing_123 = (false ? V.True : V.False);
score_124 = ((V)(0D));
left_125 = (GetC(G_103, "dur", ref _ic316[123]) is var _t319 && Truthy(_t319) ? _t319 : ((V)(0D)));
raf_126 = ((V)(0D));
last_127 = ((V)(0D));
inst_128 = V.Null;
parts_129 = Arr();
creatures_130 = Arr();
ended_131 = (false ? V.True : V.False);
ctx_132 = NewObj(27).Put("W", ((V)(W_10))).Put("H", ((V)(H_11))).Put("bg", bg_108).Put("fg", fg_110).Put("crl", crL_109).Put("G", G_103).Put("S", S_13).Put("D", D_14).Put("YG", YG_12).Put("SFX", SFX_30).Put("playerKey", GetC(pl_105, "key", ref _ic316[124])).Put("playerName", GetC(pl_105, "name", ref _ic316[125])).Put("creature", Fn((V _self320, int _argc321, V key_327, V o_328, V _a325, V _a326, V[] _rest322) => {
MC[] _mc330 = _mc;
V c_329 = default;
if (_self320.IsNullish) _self320 = GlobalV;
c_329 = InvokeC(YG_12, "creature", ref _mc330[48], crL_109, key_327, o_328);
PushC(creatures_130, ref _mc330[49], c_329);
return c_329;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self331, int _argc332, V n_338, V _a335, V _a336, V _a337, V[] _rest333) => {
MC[] _mc360 = _mc;
IC[] _ic363 = _ic;
V pool_339 = default;
V @out_340 = default;
if (_self331.IsNullish) _self331 = GlobalV;
pool_339 = InvokeC(InvokeC(Call(roster_34, V.Undef), "map", ref _mc360[50], Fn((V _arrowThis358, int _argc351, V c_357, V _a354, V _a355, V _a356, V[] _rest352) => {
IC[] _ic359 = _ic;
return GetC(c_357, "key", ref _ic359[127]);
}, 1, "", true)), "filter", ref _mc360[51], Fn((V _arrowThis348, int _argc341, V k_347, V _a344, V _a345, V _a346, V[] _rest342) => {
IC[] _ic349 = _ic;
return (k_347 is var _t350 && !Truthy(_t350) ? _t350 : (!SEq(k_347, GetC(pl_105, "key", ref _ic349[126])) ? V.True : V.False));
}, 1, "", true));
@out_340 = Arr();
while (Truthy(((Lt(GetLen(@out_340), (n_338 is var _t361 && Truthy(_t361) ? _t361 : ((V)(1D)))) ? V.True : V.False) is var _t362 && !Truthy(_t362) ? _t362 : GetLen(pool_339)))) {
PushC(@out_340, ref _mc360[54], GetI(InvokeC(pool_339, "splice", ref _mc360[53], ((V)(System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic363[128]), "random", ref _mc360[52])) * ToNum(GetLen(pool_339)))))), ((V)(1D))), 0));
}
return (Truthy(n_338) ? @out_340 : GetI(@out_340, 0));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self364, int _argc365, V key_371, V _a368, V _a369, V _a370, V[] _rest366) => {
MC[] _mc384 = _mc;
IC[] _ic383 = _ic;
V c_372 = default;
if (_self364.IsNullish) _self364 = GlobalV;
c_372 = (R_104 is var _t385 && !Truthy(_t385) ? _t385 : InvokeC(GetC(R_104, "ROSTER", ref _ic383[130]), "find", ref _mc384[55], Fn((V _arrowThis380, int _argc373, V x_379, V _a376, V _a377, V _a378, V[] _rest374) => {
IC[] _ic381 = _ic;
return (x_379 is var _t382 && !Truthy(_t382) ? _t382 : (SEq(GetC(x_379, "key", ref _ic381[129]), key_371) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_372) ? GetC(c_372, "name", ref _ic383[131]) : key_371);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self386, int _argc387, V _a389, V _a390, V _a391, V _a392, V[] _rest388) => {
if (_self386.IsNullish) _self386 = GlobalV;
return score_124;
return default;
}, 0, "score", false)).Put("add", Fn((V _self393, int _argc394, V n_400, V x_401, V y_402, V txt_403, V[] _rest395) => {
MC[] _mc406 = _mc;
IC[] _ic405 = _ic;
V col_404 = default;
if (_self393.IsNullish) _self393 = GlobalV;
col_404 = (_argc394 > 4 ? _rest395[0] : V.Undef);
score_124 = ((V)(Max(0D, ToNum(Add(score_124, n_400)))));
SetC(scP_118, "textContent", score_124, ref _ic405[132]);
InvokeC(GetC(scP_118, "classList", ref _ic405[133]), "remove", ref _mc406[56], ((V)("yg-bump")));
_ = GetC(scP_118, "offsetWidth", ref _ic405[134]);
InvokeC(GetC(scP_118, "classList", ref _ic405[135]), "add", ref _mc406[57], ((V)("yg-bump")));
if (Truthy(txt_403)) {
InvokeC(ctx_132, "toast", ref _mc406[58], txt_403, x_401, y_402, col_404);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self407, int _argc408, V n_414, V _a411, V _a412, V _a413, V[] _rest409) => {
IC[] _ic415 = _ic;
if (_self407.IsNullish) _self407 = GlobalV;
score_124 = n_414;
SetC(scP_118, "textContent", score_124, ref _ic415[136]);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self416, int _argc417, V s_423, V _a420, V _a421, V _a422, V[] _rest418) => {
MC[] _mc426 = _mc;
IC[] _ic424 = _ic;
if (_self416.IsNullish) _self416 = GlobalV;
if (Truthy((GetC(G_103, "dur", ref _ic424[137]) is var _t425 && !Truthy(_t425) ? _t425 : playing_123))) {
left_125 = Add(left_125, s_423);
InvokeC(GetC(tmP_119, "classList", ref _ic424[138]), "remove", ref _mc426[59], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self427, int _argc428, V txt_434, V _a431, V _a432, V _a433, V[] _rest429) => {
IC[] _ic435 = _ic;
if (_self427.IsNullish) _self427 = GlobalV;
SetC(tmP_119, "textContent", txt_434, ref _ic435[139]);
SetC(GetC(tmP_119, "style", ref _ic435[140]), "display", ((V)((Truthy(txt_434) ? "" : "none"))), ref _ic435[141]);
return default;
}, 1, "timer", false)).Put("hint", Fn((V _self436, int _argc437, V t_443, V _a440, V _a441, V _a442, V[] _rest438) => {
IC[] _ic445 = _ic;
if (_self436.IsNullish) _self436 = GlobalV;
SetC(hint_120, "textContent", (t_443 is var _t444 && Truthy(_t444) ? _t444 : ((V)(""))), ref _ic445[142]);
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self446, int _argc447, V _a449, V _a450, V _a451, V _a452, V[] _rest448) => {
if (_self446.IsNullish) _self446 = GlobalV;
return left_125;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self453, int _argc454, V _a456, V _a457, V _a458, V _a459, V[] _rest455) => {
if (_self453.IsNullish) _self453 = GlobalV;
return playing_123;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self460, int _argc461, V txt_467, V x_468, V y_469, V col_470, V[] _rest462) => {
IC[] _ic492 = _ic;
V e_472 = default;
V big_471 = default;
if (_self460.IsNullish) _self460 = GlobalV;
big_471 = (_argc461 > 4 ? _rest462[0] : V.Undef);
e_472 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[42], _ln[42], ((V)(string.Concat("yg-toast", (Truthy(big_471) ? " yg-big" : "")))), ((V)(JsStrBuf.Begin().S("left:").N(H473(((ToNum((x_468.IsNullish ? ((V)((W_10 / 2D))) : x_468)) / W_10) * 100D))).S("%;top:").N(H473(((ToNum((y_469.IsNullish ? ((V)((H_11 * 0.4))) : y_469)) / H_11) * 100D))).S("%;color:").V((col_470 is var _t475 && Truthy(_t475) ? _t475 : ((V)("#ffffff")))).End()))), toastL_121, txt_467);
Call(GV("setTimeout", ref _ic492[143]), V.Undef, Fn((V _arrowThis490, int _argc484, V _a486, V _a487, V _a488, V _a489, V[] _rest485) => {
MC[] _mc491 = _mc;
return InvokeC(e_472, "remove", ref _mc491[61]);
}, 0, "", true), ((V)((Truthy(big_471) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self493, int _argc494, V x_500, V y_501, V kind_502, V n_503, V[] _rest495) => {
MC[] _mc514 = _mc;
IC[] _ic513 = _ic;
V o_504 = default;
if (_self493.IsNullish) _self493 = GlobalV;
o_504 = (_argc494 > 4 ? _rest495[0] : V.Undef);
o_504 = (o_504 is var _t505 && Truthy(_t505) ? _t505 : NewObj(0).V);
{
double i_506 = 0;
i_506 = 0D;
while (true) {
if (!(Lt(((V)(i_506)), (n_503 is var _t508 && Truthy(_t508) ? _t508 : ((V)(10D)))))) break;
V a_509 = default;
double v_510 = 0;
V col_511 = default;
V e_512 = default;
a_509 = Add((!GetC(o_504, "dir", ref _ic513[145]).IsNullish ? GetC(o_504, "dir", ref _ic513[144]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic513[146]), "random", ref _mc514[62])) - 0.5) * ToNum((GetC(o_504, "spread", ref _ic513[147]) is var _t515 && Truthy(_t515) ? _t515 : ((V)(TAU_9))))))));
v_510 = (ToNum((GetC(o_504, "v", ref _ic513[148]) is var _t516 && Truthy(_t516) ? _t516 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(GV("Math", ref _ic513[149]), "random", ref _mc514[63])) * 0.7)));
col_511 = (GetC(o_504, "col", ref _ic513[150]) is var _t517 && Truthy(_t517) ? _t517 : (SEqS(kind_502, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_502, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_506 % 5D)))));
e_512 = ((SEqS(kind_502, "star") || SEqS(kind_502, "spark")) ? Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[43], _ln[43], ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z")), col_511), (GetC(o_504, "layer", ref _ic513[151]) is var _t518 && Truthy(_t518) ? _t518 : fg_110)) : (SEqS(kind_502, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[44], _ln[44], ((V)((-2.5))), ((V)((-1.5))), ((V)(5D)), ((V)(3D)), col_511), (GetC(o_504, "layer", ref _ic513[152]) is var _t519 && Truthy(_t519) ? _t519 : fg_110)) : Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[45], _ln[45], ((V)((SEqS(kind_502, "dust") ? 4D : 2.6))), col_511, ((V)(0.9))), (GetC(o_504, "layer", ref _ic513[153]) is var _t520 && Truthy(_t520) ? _t520 : fg_110))));
PushC(parts_129, ref _mc514[67], Lit(ref _sh[46], _ln[46], e_512, x_500, y_501, ((V)((FdLibm.Cos(ToNum(a_509)) * v_510))), ((V)((FdLibm.Sin(ToNum(a_509)) * v_510))), (!GetC(o_504, "g", ref _ic513[155]).IsNullish ? GetC(o_504, "g", ref _ic513[154]) : ((V)((SEqS(kind_502, "dust") ? (-20D) : 260D)))), ((V)((ToNum((GetC(o_504, "life", ref _ic513[156]) is var _t521 && Truthy(_t521) ? _t521 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(GV("Math", ref _ic513[157]), "random", ref _mc514[64])) * 0.5))))), ((V)(0D)), ((V)((ToNum(InvokeC(GV("Math", ref _ic513[158]), "random", ref _mc514[65])) * 360D))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic513[159]), "random", ref _mc514[66])) - 0.5) * 600D))), (GetC(o_504, "k", ref _ic513[160]) is var _t522 && Truthy(_t522) ? _t522 : ((V)((SEqS(kind_502, "dust") ? 1.8 : 1D))))));
i_506++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self523, int _argc524, V extra_530, V _a527, V _a528, V _a529, V[] _rest525) => {
IC[] _ic539 = _ic;
if (_self523.IsNullish) _self523 = GlobalV;
if (Truthy(ended_131)) {
return default;
}
ended_131 = (true ? V.True : V.False);
playing_123 = (false ? V.True : V.False);
Call(GV("setTimeout", ref _ic539[165]), V.Undef, Fn((V _arrowThis547, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
return Call(results_133, V.Undef, (extra_530 is var _t548 && Truthy(_t548) ? _t548 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_530 is var _t549 && !Truthy(_t549) ? _t549 : (!GetC(extra_530, "delay", ref _ic539[164]).IsNullish ? V.True : V.False))) ? GetC(extra_530, "delay", ref _ic539[163]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis558, int _argc550, V ev_556, V fn_557, V _a554, V _a555, V[] _rest551) => {
return SetK(ctx_132, ((V)(JsStrBuf.Begin().S("_").V(ev_556).End())), fn_557);
}, 2, "on", true)).V;
loop_137 = Fn((V _arrowThis566, int _argc559, V t_565, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc571 = _mc;
IC[] _ic568 = _ic;
double dt_567 = 0;
if (!(Truthy(alive_122))) {
return default;
}
dt_567 = Min(0.05, (Truthy(last_127) ? ((ToNum(t_565) - ToNum(last_127)) / 1000D) : 0.016));
last_127 = t_565;
if (Truthy((playing_123 is var _t569 && !Truthy(_t569) ? _t569 : GetC(G_103, "dur", ref _ic568[166])))) {
double pl0_570 = 0;
pl0_570 = System.Math.Ceiling(ToNum(left_125));
left_125 = ((V)(Max(0D, (ToNum(left_125) - dt_567))));
if ((((System.Math.Ceiling(ToNum(left_125)) != pl0_570) && LeN(left_125, 5D)) && GtN(left_125, 0D))) {
InvokeC(SFX_30, "tick", ref _mc571[68]);
}
InvokeC(ctx_132, "timer", ref _mc571[69], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_125))).S("s").End())));
InvokeC(GetC(tmP_119, "classList", ref _ic568[167]), "toggle", ref _mc571[70], ((V)("yg-hurry")), (LeN(left_125, 5D) ? V.True : V.False));
if (LeN(left_125, 0D)) {
if (Truthy(GetC(inst_128, "timeUp", ref _ic568[168]))) {
InvokeC(inst_128, "timeUp", ref _mc571[71]);
} else {
InvokeC(ctx_132, "finish", ref _mc571[72]);
}
}
}
try {
InvokeC(inst_128, "update", ref _mc571[73], ((V)(dt_567)), t_565);
} catch (System.Exception _ex572) {
V e_573 = default;
e_573 = Caught(_ex572);
if (!(Truthy(GetC(loop_137, "err", ref _ic568[169])))) {
SetC(loop_137, "err", ((V)(1D)), ref _ic568[170]);
InvokeC(GV("console", ref _ic568[172]), "error", ref _mc571[74], ((V)("YardGames")), GetC(G_103, "id", ref _ic568[171]), e_573);
}
}
{
double i_574 = 0;
i_574 = (ToNum(GetLen(parts_129)) - 1D);
while (true) {
if (!((i_574 >= 0D))) break;
V q_576 = default;
double u_577 = 0;
q_576 = GetIdx(parts_129, i_574);
OpSetC(q_576, "t", 0, ((V)(dt_567)), ref _ic568[173]);
if (Ge(GetC(q_576, "t", ref _ic568[174]), GetC(q_576, "life", ref _ic568[175]))) {
InvokeC(GetC(q_576, "e", ref _ic568[176]), "remove", ref _mc571[75]);
InvokeC(parts_129, "splice", ref _mc571[76], ((V)(i_574)), ((V)(1D)));
goto _cont575;
}
OpSetC(q_576, "vy", 0, ((V)((ToNum(GetC(q_576, "g", ref _ic568[177])) * dt_567))), ref _ic568[178]);
OpSetC(q_576, "x", 0, ((V)((ToNum(GetC(q_576, "vx", ref _ic568[179])) * dt_567))), ref _ic568[180]);
OpSetC(q_576, "y", 0, ((V)((ToNum(GetC(q_576, "vy", ref _ic568[181])) * dt_567))), ref _ic568[182]);
OpSetC(q_576, "rot", 0, ((V)((ToNum(GetC(q_576, "vr", ref _ic568[183])) * dt_567))), ref _ic568[184]);
u_577 = (ToNum(GetC(q_576, "t", ref _ic568[185])) / ToNum(GetC(q_576, "life", ref _ic568[186])));
InvokeC(GetC(q_576, "e", ref _ic568[191]), "setAttribute", ref _mc571[77], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H473(ToNum(GetC(q_576, "x", ref _ic568[187])))).S(" ").N(H473(ToNum(GetC(q_576, "y", ref _ic568[188])))).S(") rotate(").N(Round(ToNum(GetC(q_576, "rot", ref _ic568[189])))).S(") scale(").N(H473(((1D - (u_577 * 0.5)) * ToNum(GetC(q_576, "k", ref _ic568[190]))))).S(")").End())));
InvokeC(GetC(q_576, "e", ref _ic568[192]), "setAttribute", ref _mc571[78], ((V)("opacity")), ((V)(H473((1D - (u_577 * u_577))))));
_cont575: ;
i_574--;
}
}
raf_126 = Call(GV("requestAnimationFrame", ref _ic568[193]), V.Undef, loop_137);
return default;
}, 1, "", true);
pt_138 = Fn((V _arrowThis585, int _argc578, V e_584, V _a581, V _a582, V _a583, V[] _rest579) => {
MC[] _mc587 = _mc;
IC[] _ic588 = _ic;
V r_586 = default;
r_586 = InvokeC(inp_112, "getBoundingClientRect", ref _mc587[79]);
return Lit(ref _sh[47], _ln[47], ((V)((((ToNum(GetC(e_584, "clientX", ref _ic588[194])) - ToNum(GetC(r_586, "left", ref _ic588[195]))) / ToNum(GetC(r_586, "width", ref _ic588[196]))) * W_10))), ((V)((((ToNum(GetC(e_584, "clientY", ref _ic588[197])) - ToNum(GetC(r_586, "top", ref _ic588[198]))) / ToNum(GetC(r_586, "height", ref _ic588[199]))) * H_11))), InvokeC(GV("performance", ref _ic588[200]), "now", ref _mc587[80]), GetC(e_584, "pointerId", ref _ic588[201]));
return default;
}, 1, "", true);
InvokeC(inp_112, "addEventListener", ref _mc317[84], ((V)("pointerdown")), Fn((V _arrowThis596, int _argc589, V e_595, V _a592, V _a593, V _a594, V[] _rest590) => {
MC[] _mc597 = _mc;
IC[] _ic598 = _ic;
if (!(Truthy(playing_123))) {
return default;
}
InvokeC(e_595, "preventDefault", ref _mc597[81]);
try {
InvokeC(inp_112, "setPointerCapture", ref _mc597[82], GetC(e_595, "pointerId", ref _ic598[202]));
} catch (System.Exception _ex599) {
V x_600 = default;
x_600 = Caught(_ex599);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_128, "down", ref _ic598[203]))) {
InvokeC(inst_128, "down", ref _mc597[83], Call(pt_138, V.Undef, e_595));
}
return default;
}, 1, "", true));
InvokeC(inp_112, "addEventListener", ref _mc317[86], ((V)("pointermove")), Fn((V _arrowThis608, int _argc601, V e_607, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc610 = _mc;
IC[] _ic609 = _ic;
if (!(Truthy(playing_123))) {
return default;
}
if (Truthy(GetC(inst_128, "move", ref _ic609[204]))) {
InvokeC(inst_128, "move", ref _mc610[85], Call(pt_138, V.Undef, e_607));
}
return default;
}, 1, "", true));
up_139 = Fn((V _arrowThis618, int _argc611, V e_617, V _a614, V _a615, V _a616, V[] _rest612) => {
MC[] _mc620 = _mc;
IC[] _ic619 = _ic;
if (!(Truthy(playing_123))) {
return default;
}
if (Truthy(GetC(inst_128, "up", ref _ic619[205]))) {
InvokeC(inst_128, "up", ref _mc620[87], Call(pt_138, V.Undef, e_617));
}
return default;
}, 1, "", true);
InvokeC(inp_112, "addEventListener", ref _mc317[88], ((V)("pointerup")), up_139);
InvokeC(inp_112, "addEventListener", ref _mc317[89], ((V)("pointercancel")), up_139);
key_140 = Fn((V _arrowThis628, int _argc621, V e_627, V _a624, V _a625, V _a626, V[] _rest622) => {
MC[] _mc630 = _mc;
IC[] _ic629 = _ic;
if ((!(Truthy(playing_123)) || !(Truthy(GetC(inst_128, "key", ref _ic629[206]))))) {
return default;
}
if (Truthy(InvokeC(inst_128, "key", ref _mc630[90], GetC(e_627, "key", ref _ic629[207]), (SEqS(GetC(e_627, "type", ref _ic629[208]), "keydown") ? V.True : V.False)))) {
InvokeC(e_627, "preventDefault", ref _mc630[91]);
}
return default;
}, 1, "", true);
InvokeC(GV("window", ref _ic316[209]), "addEventListener", ref _mc317[92], ((V)("keydown")), key_140);
InvokeC(GV("window", ref _ic316[210]), "addEventListener", ref _mc317[93], ((V)("keyup")), key_140);
InvokeC(back_115, "addEventListener", ref _mc317[95], ((V)("click")), Fn((V _arrowThis637, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
MC[] _mc638 = _mc;
return InvokeC(app_102, "hub", ref _mc638[94]);
}, 0, "", true));
InvokeC(ctx_132, "timer", ref _mc317[96], ((V)((Truthy(GetC(G_103, "dur", ref _ic316[212])) ? JsStrBuf.Begin().V(GetC(G_103, "dur", ref _ic316[211])).S("s").End() : ""))));
inst_128 = (InvokeC(G_103, "make", ref _mc317[97], ctx_132) is var _t639 && Truthy(_t639) ? _t639 : NewObj(0).V);
if (!(Truthy(GetC(inst_128, "update", ref _ic316[213])))) {
SetC(inst_128, "update", Fn((V _arrowThis646, int _argc640, V _a642, V _a643, V _a644, V _a645, V[] _rest641) => {

return default;
}, 0, "", true), ref _ic316[214]);
}
Call(intro_135, V.Undef);
raf_126 = Call(GV("requestAnimationFrame", ref _ic316[215]), V.Undef, loop_137);
SetC(YG_12, "_cur", NewObj(6).Put("G", G_103).Put("ctx", ctx_132).Put("inst", inst_128).Getter("score", Fn((V _self647, int _argc648, V _a650, V _a651, V _a652, V _a653, V[] _rest649) => {
if (_self647.IsNullish) _self647 = GlobalV;
return score_124;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis660, int _argc654, V _a656, V _a657, V _a658, V _a659, V[] _rest655) => {
MC[] _mc662 = _mc;
IC[] _ic661 = _ic;
SetC(ov_113, "className", ((V)("yg-ov")), ref _ic661[216]);
InvokeC(GetC(GetC(app_102, "root", ref _ic661[217]), "classList", ref _ic661[218]), "remove", ref _mc662[98], ((V)("yg-introing")));
Call(start_136, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V, ref _ic316[219]);
return Fn((V _arrowThis669, int _argc663, V _a665, V _a666, V _a667, V _a668, V[] _rest664) => {
MC[] _mc671 = _mc;
IC[] _ic670 = _ic;
alive_122 = (false ? V.True : V.False);
Call(GV("cancelAnimationFrame", ref _ic670[220]), V.Undef, raf_126);
InvokeC(GetC(GetC(app_102, "root", ref _ic670[221]), "classList", ref _ic670[222]), "remove", ref _mc671[99], ((V)("yg-introing")));
InvokeC(GV("window", ref _ic670[223]), "removeEventListener", ref _mc671[100], ((V)("keydown")), key_140);
InvokeC(GV("window", ref _ic670[224]), "removeEventListener", ref _mc671[101], ((V)("keyup")), key_140);
try {
if (Truthy(GetC(inst_128, "destroy", ref _ic670[225]))) {
InvokeC(inst_128, "destroy", ref _mc671[102]);
}
} catch (System.Exception _ex672) {
V e_673 = default;
e_673 = Caught(_ex672);

}
InvokeC(creatures_130, "forEach", ref _mc671[104], Fn((V _arrowThis681, int _argc674, V c_680, V _a677, V _a678, V _a679, V[] _rest675) => {
MC[] _mc682 = _mc;
return InvokeC(c_680, "destroy", ref _mc682[103]);
}, 1, "", true));
InvokeC(GetC(GetC(app_102, "root", ref _ic670[226]), "classList", ref _ic670[227]), "remove", ref _mc671[105], ((V)("yg-playing")));
SetC(YG_12, "_cur", V.Null, ref _ic670[228]);
return default;
}, 0, "", true);
return default;
}, 2, "run", false);
roster_34 = Fn((V _self683, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
MC[] _mc704 = _mc;
IC[] _ic691 = _ic;
V R_690 = default;
if (_self683.IsNullish) _self683 = GlobalV;
R_690 = GetC(GV("window", ref _ic691[229]), "SquishSquad", ref _ic691[230]);
if (!(Truthy(R_690))) {
return Arr();
}
return InvokeC(GetC(R_690, "ROSTER", ref _ic691[234]), "filter", ref _mc704[108], Fn((V _arrowThis699, int _argc692, V c_698, V _a695, V _a696, V _a697, V[] _rest693) => {
MC[] _mc701 = _mc;
IC[] _ic700 = _ic;
return ((c_698 is var _t702 && !Truthy(_t702) ? _t702 : InvokeC(R_690, "src", ref _mc701[106], GetC(c_698, "id", ref _ic700[231]))) is var _t703 && !Truthy(_t703) ? _t703 : InvokeC(GetC(YG_12, "SETS", ref _ic700[233]), "includes", ref _mc701[107], GetC(c_698, "set", ref _ic700[232])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_35 = Fn((V _self705, int _argc706, V _a708, V _a709, V _a710, V _a711, V[] _rest707) => {
MC[] _mc722 = _mc;
V L_712 = default;
if (_self705.IsNullish) _self705 = GlobalV;
L_712 = Call(roster_34, V.Undef);
return ((InvokeC(L_712, "find", ref _mc722[109], Fn((V _arrowThis720, int _argc713, V c_719, V _a716, V _a717, V _a718, V[] _rest714) => {
IC[] _ic721 = _ic;
return (SEq(GetC(c_719, "id", ref _ic721[235]), GetC(SAVE_23, "player", ref _ic721[236])) ? V.True : V.False);
}, 1, "", true)) is var _t732 && Truthy(_t732) ? _t732 : InvokeC(L_712, "find", ref _mc722[110], Fn((V _arrowThis730, int _argc723, V c_729, V _a726, V _a727, V _a728, V[] _rest724) => {
IC[] _ic731 = _ic;
return (SEqS(GetC(c_729, "key", ref _ic731[237]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t733 && Truthy(_t733) ? _t733 : GetI(L_712, 0));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = SetC(GV("window", ref _ic734[240]), "YardGames", (GetC(GV("window", ref _ic734[238]), "YardGames", ref _ic734[239]) is var _t735 && Truthy(_t735) ? _t735 : Lit(ref _sh[48], _ln[48], Arr())), ref _ic734[241]);
SetC(YG_12, "W", ((V)(W_10)), ref _ic734[242]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic734[243]);
SetC(YG_12, "add", Fn((V _arrowThis743, int _argc736, V g_742, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc755 = _mc;
IC[] _ic754 = _ic;
V i_744 = default;
i_744 = InvokeC(GetC(YG_12, "GAMES", ref _ic754[246]), "findIndex", ref _mc755[111], Fn((V _arrowThis752, int _argc745, V x_751, V _a748, V _a749, V _a750, V[] _rest746) => {
IC[] _ic753 = _ic;
return (SEq(GetC(x_751, "id", ref _ic753[244]), GetC(g_742, "id", ref _ic753[245])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_744, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic754[247]), i_744, g_742);
} else {
PushC(GetC(YG_12, "GAMES", ref _ic754[248]), ref _mc755[112], g_742);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic754[249]))) {
InvokeC(YG_12, "_hub", ref _mc755[113]);
}
return default;
}, 1, "", true), ref _ic734[250]);
S_13 = Fn((V _arrowThis765, int _argc756, V tag_762, V a_763, V p_764, V _a761, V[] _rest757) => {
MC[] _mc768 = _mc;
IC[] _ic767 = _ic;
V e_766 = default;
e_766 = InvokeC(GV("document", ref _ic767[251]), "createElementNS", ref _mc768[114], NS_8, tag_762);
if (Truthy(a_763)) {
{
foreach (V _k769 in ForInKeys(a_763)) {
V k_770 = default;
k_770 = _k769;
if (!GetK(a_763, k_770).IsNullish) {
InvokeC(e_766, "setAttribute", ref _mc768[115], k_770, GetK(a_763, k_770));
}
}
}
}
if (Truthy(p_764)) {
InvokeC(p_764, "appendChild", ref _mc768[116], e_766);
}
return e_766;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis781, int _argc771, V tag_777, V a_778, V p_779, V txt_780, V[] _rest772) => {
MC[] _mc784 = _mc;
IC[] _ic783 = _ic;
V e_782 = default;
e_782 = InvokeC(GV("document", ref _ic783[252]), "createElement", ref _mc784[117], tag_777);
if (Truthy(a_778)) {
{
foreach (V _k785 in ForInKeys(a_778)) {
V k_786 = default;
k_786 = _k785;
if (SEqS(k_786, "style")) {
SetC(GetC(e_782, "style", ref _ic783[253]), "cssText", GetK(a_778, k_786), ref _ic783[254]);
} else {
if (SEqS(k_786, "cls")) {
SetC(e_782, "className", GetK(a_778, k_786), ref _ic783[255]);
} else {
if (Truthy(InvokeC(k_786, "startsWith", ref _mc784[118], ((V)("on"))))) {
InvokeC(e_782, "addEventListener", ref _mc784[120], InvokeC(k_786, "slice", ref _mc784[119], ((V)(2D))), GetK(a_778, k_786));
} else {
InvokeC(e_782, "setAttribute", ref _mc784[121], k_786, GetK(a_778, k_786));
}
}
}
}
}
}
if (!txt_780.IsNullish) {
SetC(e_782, "textContent", txt_780, ref _ic783[256]);
}
if (Truthy(p_779)) {
InvokeC(p_779, "appendChild", ref _mc784[122], e_782);
}
return e_782;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis796, int _argc787, V v_793, V a_794, V b_795, V _a792, V[] _rest788) => {
return (Lt(v_793, a_794) ? a_794 : (Gt(v_793, b_795) ? b_795 : v_793));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis806, int _argc797, V a_803, V b_804, V u_805, V _a802, V[] _rest798) => {
return Add(a_803, ((V)(((ToNum(b_804) - ToNum(a_803)) * ToNum(u_805)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis814, int _argc807, V u_813, V _a810, V _a811, V _a812, V[] _rest808) => {
u_813 = Call(cl_15, V.Undef, u_813, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_813) * ToNum(u_813)) * (3D - (2D * ToNum(u_813))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis821, int _argc815, V v_474, V _a818, V _a819, V _a820, V[] _rest816) => {
return ((V)((Round((ToNum(v_474) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis831, int _argc822, V e_828, V k_829, V v_830, V _a827, V[] _rest823) => {
MC[] _mc833 = _mc;
IC[] _ic832 = _ic;
if (SEq(GetC(e_828, "_c", ref _ic832[257]), V.Undef)) {
SetC(e_828, "_c", NewObj(0).V, ref _ic832[258]);
}
if (!SEq(GetK(GetC(e_828, "_c", ref _ic832[259]), k_829), v_830)) {
SetK(GetC(e_828, "_c", ref _ic832[260]), k_829, v_830);
InvokeC(e_828, "setAttribute", ref _mc833[123], k_829, v_830);
}
return default;
}, 3, "", true);
ease_20 = Lit(ref _sh[49], _ln[49], Fn((V _arrowThis841, int _argc834, V u_840, V _a837, V _a838, V _a839, V[] _rest835) => {
return ((V)((1D - ((1D - ToNum(u_840)) * (1D - ToNum(u_840))))));
}, 1, "o", true), Fn((V _arrowThis849, int _argc842, V u_848, V _a845, V _a846, V _a847, V[] _rest843) => {
return ((V)((ToNum(u_848) * ToNum(u_848))));
}, 1, "i", true), Fn((V _arrowThis857, int _argc850, V u_856, V _a853, V _a854, V _a855, V[] _rest851) => {
return ((V)((LtN(u_856, 0.5) ? ((2D * ToNum(u_856)) * ToNum(u_856)) : (1D - ((2D * (1D - ToNum(u_856))) * (1D - ToNum(u_856)))))));
}, 1, "io", true), Fn((V _arrowThis865, int _argc858, V u_864, V _a861, V _a862, V _a863, V[] _rest859) => {
double c_866 = 0;
c_866 = 1.7;
return ((V)(((1D + ((c_866 + 1D) * Pow((ToNum(u_864) - 1D), 3D))) + (c_866 * Pow((ToNum(u_864) - 1D), 2D)))));
return default;
}, 1, "back", true));
track_21 = Fn((V _arrowThis875, int _argc867, V keys_873, V t_874, V _a871, V _a872, V[] _rest868) => {
MC[] _mc897 = _mc;
IC[] _ic878 = _ic;
V o_876 = default;
V chs_877 = default;
o_876 = NewObj(0).V;
chs_877 = New(GV("Set", ref _ic878[261]));
InvokeC(keys_873, "forEach", ref _mc897[126], Fn((V _arrowThis886, int _argc879, V k_885, V _a882, V _a883, V _a884, V[] _rest880) => {
MC[] _mc896 = _mc;
return InvokeC(Object_keys(GetI(k_885, 1)), "forEach", ref _mc896[125], Fn((V _arrowThis894, int _argc887, V c_893, V _a890, V _a891, V _a892, V[] _rest888) => {
MC[] _mc895 = _mc;
return InvokeC(chs_877, "add", ref _mc895[124], c_893);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_877, "forEach", ref _mc897[129], Fn((V _arrowThis905, int _argc898, V c_904, V _a901, V _a902, V _a903, V[] _rest899) => {
MC[] _mc910 = _mc;
V a_906 = default;
V b_907 = default;
a_906 = V.Null;
b_907 = V.Null;
{
foreach (V _k908 in new JsIter(keys_873)) {
V k_909 = default;
k_909 = _k908;
if (GetK(GetI(k_909, 1), c_904).IsNullish) {
continue;
}
if (Le(GetI(k_909, 0), t_874)) {
a_906 = k_909;
} else {
b_907 = k_909;
break;
}
}
}
SetK(o_876, c_904, (!(Truthy(a_906)) ? (Truthy(b_907) ? GetK(GetI(b_907, 1), c_904) : ((V)(0D))) : (!(Truthy(b_907)) ? GetK(GetI(a_906, 1), c_904) : Call(lerp_16, V.Undef, GetK(GetI(a_906, 1), c_904), GetK(GetI(b_907, 1), c_904), InvokeC(ease_20, "io", ref _mc910[128], ((V)(((ToNum(t_874) - ToNum(GetI(a_906, 0))) / Max(1D, (ToNum(GetI(b_907, 0)) - ToNum(GetI(a_906, 0))))))))))));
return default;
}, 1, "", true));
return o_876;
return default;
}, 2, "", true);
Object_assign(YG_12, Lit(ref _sh[50], _ln[50], S_13, D_14, cl_15, lerp_16, SM_17, r2_18, set_19, ease_20, track_21, ((V)(TAU_9))));
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = Lit(ref _sh[51], _ln[51], NewObj(0).V, V.Null, NewObj(0).V);
try {
V s_911 = default;
s_911 = InvokeC(GV("JSON", ref _ic734[263]), "parse", ref _mc912[131], (InvokeC(GV("localStorage", ref _ic734[262]), "getItem", ref _mc912[130], LS_22) is var _t913 && Truthy(_t913) ? _t913 : ((V)("null"))));
if (Truthy((s_911 is var _t914 && !Truthy(_t914) ? _t914 : GetC(s_911, "best", ref _ic734[264])))) {
SAVE_23 = Object_assign(SAVE_23, s_911);
}
} catch (System.Exception _ex915) {
V e_916 = default;
e_916 = Caught(_ex915);

}
save_24 = Fn((V _arrowThis923, int _argc917, V _a919, V _a920, V _a921, V _a922, V[] _rest918) => {
MC[] _mc925 = _mc;
IC[] _ic924 = _ic;
try {
InvokeC(GV("localStorage", ref _ic924[266]), "setItem", ref _mc925[133], LS_22, InvokeC(GV("JSON", ref _ic924[265]), "stringify", ref _mc925[132], SAVE_23));
} catch (System.Exception _ex926) {
V e_927 = default;
e_927 = Caught(_ex926);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(GV("localStorage", ref _ic734[267]), "getItem", ref _mc912[134], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex928) {
V e_929 = default;
e_929 = Caught(_ex928);

}
ac_27 = Fn((V _arrowThis936, int _argc930, V _a932, V _a933, V _a934, V _a935, V[] _rest931) => {
MC[] _mc939 = _mc;
IC[] _ic937 = _ic;
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(GV("window", ref _ic937[268]), "AudioContext", ref _ic937[269]) is var _t938 && Truthy(_t938) ? _t938 : GetC(GV("window", ref _ic937[270]), "webkitAudioContext", ref _ic937[271])));
}
if (SEqS(GetC(AC_25, "state", ref _ic937[272]), "suspended")) {
InvokeC(AC_25, "resume", ref _mc939[135]);
}
} catch (System.Exception _ex940) {
V e_941 = default;
e_941 = Caught(_ex940);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = Lit(ref _sh[52], _ln[52], Fn((V _arrowThis948, int _argc942, V _a944, V _a945, V _a946, V _a947, V[] _rest943) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true), Fn((V _arrowThis955, int _argc949, V _a951, V _a952, V _a953, V _a954, V[] _rest950) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true), Fn((V _arrowThis962, int _argc956, V _a958, V _a959, V _a960, V _a961, V[] _rest957) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true), Fn((V _arrowThis969, int _argc963, V _a965, V _a966, V _a967, V _a968, V[] _rest964) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true), Fn((V _arrowThis976, int _argc970, V _a972, V _a973, V _a974, V _a975, V[] _rest971) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true), Fn((V _arrowThis983, int _argc977, V _a979, V _a980, V _a981, V _a982, V[] _rest978) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true), Fn((V _arrowThis990, int _argc984, V _a986, V _a987, V _a988, V _a989, V[] _rest985) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true), Fn((V _arrowThis997, int _argc991, V _a993, V _a994, V _a995, V _a996, V[] _rest992) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true), Fn((V _arrowThis1004, int _argc998, V _a1000, V _a1001, V _a1002, V _a1003, V[] _rest999) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true), Fn((V _arrowThis1011, int _argc1005, V _a1007, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true), Fn((V _arrowThis1018, int _argc1012, V _a1014, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true), Fn((V _arrowThis1025, int _argc1019, V _a1021, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
MC[] _mc1035 = _mc;
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _mc1035[136], Fn((V _arrowThis1034, int _argc1026, V f_1032, V i_1033, V _a1030, V _a1031, V[] _rest1027) => {
return Call(tone_28, V.Undef, f_1032, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_1033) * 0.1))));
}, 2, "", true));
}, 0, "win", true));
SetC(YG_12, "SFX", SFX_30, ref _ic734[273]);
SetC(YG_12, "creature", Fn((V _self1036, int _argc1037, V layer_1043, V key_1044, V o_1045, V _a1042, V[] _rest1038) => {
MC[] _mc1054 = _mc;
IC[] _ic1053 = _ic;
V host_1046 = default;
V R_1047 = default;
V ctrl_1048 = default;
V I_1049 = default;
V E_1050 = default;
V c_1051 = default;
if (_self1036.IsNullish) _self1036 = GlobalV;
o_1045 = (o_1045 is var _t1052 && Truthy(_t1052) ? _t1052 : NewObj(0).V);
host_1046 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[53], _ln[53], ((V)("yg-cr")), ((V)("position:absolute;pointer-events:none;"))), layer_1043);
R_1047 = GetC(GV("window", ref _ic1053[274]), "RiveRig", ref _ic1053[275]);
ctrl_1048 = V.Null;
try {
ctrl_1048 = InvokeC(R_1047, "mount", ref _mc1054[137], host_1046, key_1044, Lit(ref _sh[54], _ln[54], (false ? V.True : V.False)));
} catch (System.Exception _ex1055) {
V e_1056 = default;
e_1056 = Caught(_ex1055);
InvokeC(GV("console", ref _ic1053[276]), "warn", ref _mc1054[138], ((V)("YardGames rig")), key_1044, e_1056);
}
I_1049 = (ctrl_1048 is var _t1057 && !Truthy(_t1057) ? _t1057 : GetC(ctrl_1048, "_I", ref _ic1053[277]));
E_1050 = NewObj(0).V;
if (Truthy(I_1049)) {
SetC(I_1049, "ext", E_1050, ref _ic1053[278]);
SetC(I_1049, "fidgets", (false ? V.True : V.False), ref _ic1053[279]);
SetC(I_1049, "ptr", Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ref _ic1053[280]);
}
c_1051 = NewObj(22).Put("key", key_1044).Put("host", host_1046).Put("ctrl", ctrl_1048).Put("I", I_1049).Put("E", E_1050).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self1058, int _argc1059, V x_1065, V y_1066, V size_1067, V _a1064, V[] _rest1060) => {
IC[] _ic1069 = _ic;
V s_1068 = default;
if (_self1058.IsNullish) _self1058 = GlobalV;
if (!x_1065.IsNullish) {
SetC(_self1058, "x", x_1065, ref _ic1069[281]);
}
if (!y_1066.IsNullish) {
SetC(_self1058, "y", y_1066, ref _ic1069[282]);
}
if (!size_1067.IsNullish) {
SetC(_self1058, "size", size_1067, ref _ic1069[283]);
}
s_1068 = GetC(_self1058, "size", ref _ic1069[284]);
SetC(GetC(host_1046, "style", ref _ic1069[286]), "left", ((V)(JsStrBuf.Begin().N(H473((((ToNum(GetC(_self1058, "x", ref _ic1069[285])) - (ToNum(s_1068) / 2D)) / W_10) * 100D))).S("%").End())), ref _ic1069[287]);
SetC(GetC(host_1046, "style", ref _ic1069[289]), "top", ((V)(JsStrBuf.Begin().N(H473((((ToNum(GetC(_self1058, "y", ref _ic1069[288])) - (ToNum(s_1068) * 0.93)) / H_11) * 100D))).S("%").End())), ref _ic1069[290]);
SetC(GetC(host_1046, "style", ref _ic1069[291]), "width", ((V)(JsStrBuf.Begin().N(H473(((ToNum(s_1068) / W_10) * 100D))).S("%").End())), ref _ic1069[292]);
SetC(GetC(host_1046, "style", ref _ic1069[293]), "height", ((V)(JsStrBuf.Begin().N(H473(((ToNum(s_1068) / H_11) * 100D))).S("%").End())), ref _ic1069[294]);
return _self1058;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self1070, int _argc1071, V deg_1077, V ox_1078, V oy_1079, V _a1076, V[] _rest1072) => {
IC[] _ic1080 = _ic;
if (_self1070.IsNullish) _self1070 = GlobalV;
SetC(_self1070, "r", deg_1077, ref _ic1080[295]);
if (!ox_1078.IsNullish) {
SetC(_self1070, "ox", ox_1078, ref _ic1080[296]);
SetC(_self1070, "oy", oy_1079, ref _ic1080[297]);
}
SetC(GetC(host_1046, "style", ref _ic1080[300]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self1070, "ox", ref _ic1080[298])).S("% ").V(GetC(_self1070, "oy", ref _ic1080[299])).S("%").End())), ref _ic1080[301]);
SetC(GetC(host_1046, "style", ref _ic1080[302]), "transform", ((V)((Truthy(deg_1077) ? JsStrBuf.Begin().S("rotate(").N(H473(ToNum(deg_1077))).S("deg)").End() : ""))), ref _ic1080[303]);
return _self1070;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self1081, int _argc1082, V deg_1088, V _a1085, V _a1086, V _a1087, V[] _rest1083) => {
IC[] _ic1089 = _ic;
if (_self1081.IsNullish) _self1081 = GlobalV;
if (Truthy(I_1049)) {
SetC(I_1049, "spinOff", deg_1088, ref _ic1089[304]);
}
return _self1081;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self1090, int _argc1091, V n_1097, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
MC[] _mc1098 = _mc;
if (_self1090.IsNullish) _self1090 = GlobalV;
if (Truthy(ctrl_1048)) {
InvokeC(ctrl_1048, "play", ref _mc1098[139], n_1097);
}
return _self1090;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1099, int _argc1100, V p_1106, V _a1103, V _a1104, V _a1105, V[] _rest1101) => {
if (_self1099.IsNullish) _self1099 = GlobalV;
{
foreach (V _k1107 in ForInKeys(E_1050)) {
V k_1108 = default;
k_1108 = _k1107;
SetK(E_1050, k_1108, ((V)(0D)));
}
}
if (Truthy(p_1106)) {
Object_assign(E_1050, p_1106);
}
return _self1099;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1109, int _argc1110, V dt_1116, V w_1117, V spin_1118, V _a1115, V[] _rest1111) => {
IC[] _ic1119 = _ic;
if (_self1109.IsNullish) _self1109 = GlobalV;
if (Truthy(((GtN(w_1117, 0.01) ? V.True : V.False) is var _t1120 && !Truthy(_t1120) ? _t1120 : GetC(GV("window", ref _ic1119[305]), "HouseWalk", ref _ic1119[306])))) {
try {
Invoke(GetC(GV("window", ref _ic1119[308]), "HouseWalk", ref _ic1119[309]), "step", key_1044, GetC(_self1109, "ws", ref _ic1119[307]), E_1050, w_1117, dt_1116, ((V)(1D)), (spin_1118 is var _t1121 && Truthy(_t1121) ? _t1121 : ((V)(0D))));
} catch (System.Exception _ex1122) {
V e_1123 = default;
e_1123 = Caught(_ex1122);

}
}
return _self1109;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1124, int _argc1125, V z_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
IC[] _ic1132 = _ic;
if (_self1124.IsNullish) _self1124 = GlobalV;
SetC(_self1124, "z", z_1131, ref _ic1132[310]);
SetC(GetC(host_1046, "style", ref _ic1132[311]), "zIndex", ((V)(Round(ToNum(z_1131)))), ref _ic1132[312]);
return _self1124;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1133, int _argc1134, V v_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
IC[] _ic1141 = _ic;
if (_self1133.IsNullish) _self1133 = GlobalV;
SetC(GetC(host_1046, "style", ref _ic1141[313]), "visibility", ((V)((Truthy(v_1140) ? "hidden" : ""))), ref _ic1141[314]);
return _self1133;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1142, int _argc1143, V _a1145, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
MC[] _mc1149 = _mc;
if (_self1142.IsNullish) _self1142 = GlobalV;
try {
if (Truthy(ctrl_1048)) {
InvokeC(ctrl_1048, "destroy", ref _mc1149[140]);
}
} catch (System.Exception _ex1150) {
V e_1151 = default;
e_1151 = Caught(_ex1150);

}
InvokeC(host_1046, "remove", ref _mc1149[141]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_1049 is var _t1152 && !Truthy(_t1152) ? _t1152 : GetC(I_1049, "shadow", ref _ic1053[315])) is var _t1153 && !Truthy(_t1153) ? _t1153 : (!(Truthy(GetC(o_1045, "shadow", ref _ic1053[316]))) ? V.True : V.False)))) {
SetC(GetC(GetC(I_1049, "shadow", ref _ic1053[317]), "style", ref _ic1053[318]), "display", ((V)("none")), ref _ic1053[319]);
InvokeC(GetC(I_1049, "shadow", ref _ic1053[320]), "setAttribute", ref _mc1054[142], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_1045, "yaw", ref _ic1053[321]).IsNullish) {
InvokeC(c_1051, "yaw", ref _mc1054[143], GetC(o_1045, "yaw", ref _ic1053[322]));
}
InvokeC(c_1051, "set", ref _mc1054[144], (GetC(o_1045, "x", ref _ic1053[323]) is var _t1154 && Truthy(_t1154) ? _t1154 : ((V)((W_10 / 2D)))), (GetC(o_1045, "y", ref _ic1053[324]) is var _t1155 && Truthy(_t1155) ? _t1155 : ((V)((H_11 - 60D)))), (GetC(o_1045, "size", ref _ic1053[325]) is var _t1156 && Truthy(_t1156) ? _t1156 : ((V)(140D))));
return c_1051;
return default;
}, 3, "", false), ref _ic734[326]);
SetC(YG_12, "cam", Fn((V _arrowThis1167, int _argc1157, V Dc_1163, V CH_1164, V HY_1165, V K_1166, V[] _rest1158) => {
return FnTup((V _arrowThis1177, int _argc1168, V x_1174, V y_1175, V z_1176, V _a1173, V[] _rest1169) => {
double s_1178 = 0;
s_1178 = (ToNum(Dc_1163) / ToNum(Add(Dc_1163, z_1176)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1174) * s_1178) * ToNum(K_1166))))), Add(HY_1165, ((V)((((ToNum(CH_1164) - ToNum(y_1175)) * s_1178) * ToNum(K_1166))))), ((V)((s_1178 * ToNum(K_1166)))));
return default;
}, 3, "", true);
}, 4, "", true), ref _ic734[327]);
SetC(YG_12, "shadow", Fn((V _arrowThis1190, int _argc1179, V p_1185, V x_1186, V y_1187, V rx_1188, V[] _rest1180) => {
V op_1189 = default;
op_1189 = (_argc1179 > 4 ? _rest1180[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), Lit(ref _sh[56], _ln[56], x_1186, y_1187, rx_1188, ((V)((ToNum(rx_1188) * 0.22))), ((V)("#3a2a55")), (op_1189.IsNullish ? ((V)(0.18)) : op_1189)), p_1185);
}, 5, "", true), ref _ic734[328]);
SetC(YG_12, "yard", Fn((V _self1191, int _argc1192, V p_1198, V o_1199, V _a1196, V _a1197, V[] _rest1193) => {
MC[] _mc1238 = _mc;
IC[] _ic1206 = _ic;
V hz_1200 = default;
double kw_1201 = 0;
double sd_1202 = 0;
V rnd_1203 = default;
V tg_1204 = default;
if (_self1191.IsNullish) _self1191 = GlobalV;
o_1199 = (o_1199 is var _t1205 && Truthy(_t1205) ? _t1205 : NewObj(0).V);
hz_1200 = (GetC(o_1199, "hz", ref _ic1206[329]) is var _t1207 && Truthy(_t1207) ? _t1207 : ((V)(250D)));
if (!SEq(GetC(o_1199, "sky", ref _ic1206[330]), (false ? V.True : V.False))) {
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[57], _ln[57], ((V)((-20D))), ((V)((-20D))), ((V)((W_10 + 40D))), Add(hz_1200, ((V)(40D))), ((V)("url(#ygSky)"))), p_1198);
}
kw_1201 = (W_10 / 360D);
if (!SEq(GetC(o_1199, "sky", ref _ic1206[331]), (false ? V.True : V.False))) {
InvokeC(((kw_1201 > 1.5) ? Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))), Arr(((V)(470D)), ((V)(60D)), ((V)(0.9))), Arr(((V)(610D)), ((V)(110D)), ((V)(0.6))), Arr(((V)(730D)), ((V)(40D)), ((V)(0.75)))) : Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))))), "forEach", ref _mc1238[146], Fn((V _arrowThis1221, int _argc1208, V _a1210, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
MC[] _mc1237 = _mc;
V g_1222 = default;
V x_1216 = default;
V y_1218 = default;
V k_1220 = default;
{ V _t1214 = ListOf(_a1210);
{ V _t1215 = GetIdx(_t1214, 0D);
x_1216 = _t1215; }
{ V _t1217 = GetIdx(_t1214, 1D);
y_1218 = _t1217; }
{ V _t1219 = GetIdx(_t1214, 2D);
k_1220 = _t1219; }
}
g_1222 = Call(S_13, V.Undef, ((V)("g")), Lit(ref _sh[58], _ln[58], ((V)(0.92)), ((V)(JsStrBuf.Begin().S("translate(").V(x_1216).S(" ").N(((ToNum(y_1218) * ToNum(hz_1200)) / 250D)).S(") scale(").V(k_1220).S(")").End()))), p_1198);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _mc1237[145], Fn((V _arrowThis1236, int _argc1223, V _a1225, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
V a_1231 = default;
V b_1233 = default;
V r_1235 = default;
{ V _t1229 = ListOf(_a1225);
{ V _t1230 = GetIdx(_t1229, 0D);
a_1231 = _t1230; }
{ V _t1232 = GetIdx(_t1229, 1D);
b_1233 = _t1232; }
{ V _t1234 = GetIdx(_t1229, 2D);
r_1235 = _t1234; }
}
return Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[59], _ln[59], a_1231, b_1233, r_1235, ((V)("#ffffff"))), g_1222);
}, 1, "", true));
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1199, "trees", ref _ic1206[332]), (false ? V.True : V.False))) {
InvokeC(((kw_1201 > 1.5) ? Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(120D)), ((V)(0.75))), Arr(((V)(250D)), ((V)(1.05))), Arr(((V)(520D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(690D)), ((V)(0.7))), Arr(((V)(762D)), ((V)(0.95)))) : Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(342D)), ((V)(1.1))), Arr(((V)(300D)), ((V)(0.7))))), "forEach", ref _mc1238[148], Fn((V _arrowThis1250, int _argc1239, V _a1241, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
MC[] _mc1266 = _mc;
V g_1251 = default;
V x_1247 = default;
V k_1249 = default;
{ V _t1245 = ListOf(_a1241);
{ V _t1246 = GetIdx(_t1245, 0D);
x_1247 = _t1246; }
{ V _t1248 = GetIdx(_t1245, 1D);
k_1249 = _t1248; }
}
g_1251 = Call(S_13, V.Undef, ((V)("g")), Lit(ref _sh[60], _ln[60], ((V)(JsStrBuf.Begin().S("translate(").V(x_1247).S(" ").N((ToNum(hz_1200) - 6D)).S(") scale(").V(k_1249).S(")").End()))), p_1198);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[61], _ln[61], ((V)((-4D))), ((V)((-34D))), ((V)(8D)), ((V)(36D)), ((V)(3D)), ((V)("#8a5a34"))), g_1251);
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-44D))), ((V)(18D))), Arr(((V)(12D)), ((V)((-46D))), ((V)(20D))), Arr(((V)(0D)), ((V)((-62D))), ((V)(22D))), Arr(((V)((-4D))), ((V)((-40D))), ((V)(16D)))), "forEach", ref _mc1266[147], Fn((V _arrowThis1265, int _argc1252, V _a1254, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
V a_1260 = default;
V b_1262 = default;
V r_1264 = default;
{ V _t1258 = ListOf(_a1254);
{ V _t1259 = GetIdx(_t1258, 0D);
a_1260 = _t1259; }
{ V _t1261 = GetIdx(_t1258, 1D);
b_1262 = _t1261; }
{ V _t1263 = GetIdx(_t1258, 2D);
r_1264 = _t1263; }
}
return Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[62], _ln[62], a_1260, b_1262, r_1264, ((V)("#57a854"))), g_1251);
}, 1, "", true));
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[63], _ln[63], ((V)((-6D))), ((V)((-66D))), ((V)(9D)), ((V)("#7cc46a")), ((V)(0.8))), g_1251);
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1199, "fence", ref _ic1206[333]), (false ? V.True : V.False))) {
double fy_1267 = 0;
V g_1268 = default;
fy_1267 = (ToNum(hz_1200) - 34D);
g_1268 = Call(S_13, V.Undef, ((V)("g")), NewObj(0).V, p_1198);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[64], _ln[64], ((V)((-10D))), ((V)((fy_1267 + 10D))), ((V)((W_10 + 20D))), ((V)(6D)), ((V)("#f3e8da"))), g_1268);
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[65], _ln[65], ((V)((-10D))), ((V)((fy_1267 + 26D))), ((V)((W_10 + 20D))), ((V)(6D)), ((V)("#f3e8da"))), g_1268);
{
double x_1269 = 0;
x_1269 = (-6D);
while (true) {
if (!((x_1269 < (W_10 + 10D)))) break;
Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)(JsStrBuf.Begin().S("M").N(x_1269).S(" ").N((fy_1267 + 38D)).S("V").N((fy_1267 + 6D)).S("L").N((x_1269 + 6D)).S(" ").N(fy_1267).S("L").N((x_1269 + 12D)).S(" ").N((fy_1267 + 6D)).S("V").N((fy_1267 + 38D)).S("Z").End())), ((V)("#fff8ee")), ((V)("#e2cfb8")), ((V)(1D))), g_1268);
x_1269 = (x_1269 + 18D);
}
}
}
Call(S_13, V.Undef, ((V)("rect")), Lit(ref _sh[67], _ln[67], ((V)((-20D))), hz_1200, ((V)((W_10 + 40D))), ((V)(((H_11 - ToNum(hz_1200)) + 20D))), ((V)("url(#ygGrass)"))), p_1198);
sd_1202 = 7D;
rnd_1203 = Fn((V _arrowThis1277, int _argc1271, V _a1273, V _a1274, V _a1275, V _a1276, V[] _rest1272) => {
return ((V)(((sd_1202 = (((sd_1202 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
tg_1204 = Call(S_13, V.Undef, ((V)("g")), Lit(ref _sh[68], _ln[68], ((V)(0.55))), p_1198);
{
double i_1278 = 0;
i_1278 = 0D;
while (true) {
if (!((i_1278 < Round((46D * kw_1201))))) break;
double x_1280 = 0;
V y_1281 = default;
double k_1282 = 0;
x_1280 = (ToNum(Call(rnd_1203, V.Undef)) * W_10);
y_1281 = Add(Add(hz_1200, ((V)(8D))), ((V)((ToNum(Call(rnd_1203, V.Undef)) * ((H_11 - ToNum(hz_1200)) - 10D)))));
k_1282 = (0.6 + (((ToNum(y_1281) - ToNum(hz_1200)) / (H_11 - ToNum(hz_1200))) * 0.9));
Call(S_13, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("M").N(H473((x_1280 - (3D * k_1282)))).S(" ").N(H473(ToNum(y_1281))).S("q").N(H473((1D * k_1282))).S(" ").N(H473(((-6D) * k_1282))).S(" ").N(H473((2D * k_1282))).S(" ").N(H473(((-8D) * k_1282))).S("q").N(H473((0.5 * k_1282))).S(" ").N(H473((5D * k_1282))).S(" ").N(H473((1.6 * k_1282))).S(" ").N(H473((8D * k_1282))).S("q").N(H473((1D * k_1282))).S(" ").N(H473(((-5D) * k_1282))).S(" ").N(H473((3D * k_1282))).S(" ").N(H473(((-7D) * k_1282))).S("q").N(H473(((-0.6) * k_1282))).S(" ").N(H473((5D * k_1282))).S(" ").N(H473((0.4 * k_1282))).S(" ").N(H473((7D * k_1282))).S("Z").End())), ((V)("#4f9a3e"))), tg_1204);
i_1278++;
}
}
if (!SEq(GetC(o_1199, "flowers", ref _ic1206[334]), (false ? V.True : V.False))) {
{
double i_1283 = 0;
i_1283 = 0D;
while (true) {
if (!((i_1283 < Round((9D * kw_1201))))) break;
double x_1285 = 0;
V y_1286 = default;
double k_1287 = 0;
V c_1288 = default;
x_1285 = (ToNum(Call(rnd_1203, V.Undef)) * W_10);
y_1286 = Add(Add(hz_1200, ((V)(14D))), ((V)((ToNum(Call(rnd_1203, V.Undef)) * ((H_11 - ToNum(hz_1200)) - 30D)))));
k_1287 = (0.7 + (((ToNum(y_1286) - ToNum(hz_1200)) / (H_11 - ToNum(hz_1200))) * 0.8));
c_1288 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1283 % 4D));
{
double j_1289 = 0;
j_1289 = 0D;
while (true) {
if (!((j_1289 < 5D))) break;
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[70], _ln[70], ((V)(H473((x_1285 + ((FdLibm.Cos((j_1289 * 1.2566)) * 2.6) * k_1287))))), ((V)(H473(ToNum(Add(y_1286, ((V)(((FdLibm.Sin((j_1289 * 1.2566)) * 2.6) * k_1287)))))))), ((V)(H473((1.9 * k_1287)))), c_1288), p_1198);
j_1289++;
}
}
Call(S_13, V.Undef, ((V)("circle")), Lit(ref _sh[71], _ln[71], ((V)(H473(x_1285))), ((V)(H473(ToNum(y_1286)))), ((V)(H473((1.3 * k_1287)))), ((V)("#ffb84a"))), p_1198);
i_1283++;
}
}
}
return default;
}, 2, "", false), ref _ic734[335]);
Call(Fn((V _self1291, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
MC[] _mc1300 = _mc;
IC[] _ic1299 = _ic;
V st_1298 = default;
if (_self1291.IsNullish) _self1291 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1299[336]), "getElementById", ref _mc1300[149], ((V)("yg-land-css"))))) {
return default;
}
st_1298 = InvokeC(GV("document", ref _ic1299[337]), "createElement", ref _mc1300[150], ((V)("style")));
SetC(st_1298, "id", ((V)("yg-land-css")), ref _ic1299[338]);
SetC(st_1298, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")), ref _ic1299[339]);
InvokeC(GetC(GV("document", ref _ic1299[340]), "head", ref _ic1299[341]), "appendChild", ref _mc1300[151], st_1298);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1301, int _argc1302, V _a1304, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
MC[] _mc1310 = _mc;
IC[] _ic1309 = _ic;
V st_1308 = default;
if (_self1301.IsNullish) _self1301 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic1309[342]), "getElementById", ref _mc1310[152], ((V)("yg-v2-css"))))) {
return default;
}
st_1308 = InvokeC(GV("document", ref _ic1309[343]), "createElement", ref _mc1310[153], ((V)("style")));
SetC(st_1308, "id", ((V)("yg-v2-css")), ref _ic1309[344]);
SetC(st_1308, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())), ref _ic1309[345]);
InvokeC(GetC(GV("document", ref _ic1309[346]), "head", ref _ic1309[347]), "appendChild", ref _mc1310[154], st_1308);
return default;
}, 0, "css", false), V.Undef);
pid_32 = 0D;
SetC(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))), ref _ic734[348]);
thumb_36 = Fn((V _arrowThis1318, int _argc1311, V c_1317, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
MC[] _mc1322 = _mc;
IC[] _ic1321 = _ic;
V R_1319 = default;
V s_1320 = default;
R_1319 = GetC(GV("window", ref _ic1321[349]), "SquishSquad", ref _ic1321[350]);
s_1320 = InvokeC(R_1319, "src", ref _mc1322[155], GetC(c_1317, "id", ref _ic1321[351]));
return ((GetC(GV("window", ref _ic1321[352]), "SQ_THUMBS", ref _ic1321[353]) is var _t1323 && !Truthy(_t1323) ? _t1323 : GetK(GetC(GV("window", ref _ic1321[354]), "SQ_THUMBS", ref _ic1321[355]), s_1320)) is var _t1324 && Truthy(_t1324) ? _t1324 : s_1320);
return default;
}, 1, "", true);
SetC(YG_12, "mount", Fn((V _self1325, int _argc1326, V el_1332, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
MC[] _mc1475 = _mc;
IC[] _ic1448 = _ic;
V root_1333 = default;
V app_1334 = default;
V stop_1335 = default;
V hubC_1336 = default;
V frame_1337 = default;
V hubEl_1338 = default;
V drawHub_1339 = default;
if (_self1325.IsNullish) _self1325 = GlobalV;
drawHub_1339 = Fn((V _self1340, int _argc1341, V _a1343, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
MC[] _mc1355 = _mc;
IC[] _ic1356 = _ic;
V pc_1347 = default;
V head_1348 = default;
V mute_1349 = default;
V me_1350 = default;
V meSt_1351 = default;
V meTx_1352 = default;
V strip_1353 = default;
V grid_1354 = default;
if (_self1340.IsNullish) _self1340 = GlobalV;
if (Truthy(hubC_1336)) {
InvokeC(hubC_1336, "destroy", ref _mc1355[156]);
hubC_1336 = V.Null;
}
SetC(hubEl_1338, "innerHTML", ((V)("")), ref _ic1356[356]);
pc_1347 = Call(playerC_35, V.Undef);
head_1348 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[72], _ln[72], ((V)("yg-hhead"))), hubEl_1338);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[73], _ln[73], ((V)("yg-htitle"))), head_1348, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[74], _ln[74], ((V)("yg-hsub"))), head_1348, ((V)("Play with the games in your backyard")));
mute_1349 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[75], _ln[75], ((V)("yg-mute")), ((V)("Sound on or off")), Fn((V _arrowThis1363, int _argc1357, V _a1359, V _a1360, V _a1361, V _a1362, V[] _rest1358) => {
MC[] _mc1365 = _mc;
IC[] _ic1364 = _ic;
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic1364[357]), "setItem", ref _mc1365[157], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1366) {
V e_1367 = default;
e_1367 = Caught(_ex1366);

}
SetC(mute_1349, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))), ref _ic1364[358]);
return default;
}, 0, "onclick", true)), head_1348, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1350 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[76], _ln[76], ((V)("yg-me"))), hubEl_1338);
meSt_1351 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[77], _ln[77], ((V)("yg-me-st"))), me_1350);
meTx_1352 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[78], _ln[78], ((V)("yg-me-tx"))), me_1350);
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[79], _ln[79], ((V)("yg-me-k"))), meTx_1352, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[80], _ln[80], ((V)("yg-me-n"))), meTx_1352, (Truthy(pc_1347) ? GetC(pc_1347, "name", ref _ic1356[359]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[81], _ln[81], ((V)("yg-me-h"))), meTx_1352, ((V)("Pick anyone below")));
if (Truthy(pc_1347)) {
hubC_1336 = InvokeC(YG_12, "creature", ref _mc1355[158], meSt_1351, GetC(pc_1347, "key", ref _ic1356[360]), Lit(ref _sh[82], _ln[82], ((V)((W_10 / 2D))), ((V)((H_11 * 0.92))), ((V)((H_11 * 0.95))), ((V)(1D))));
OpSetC(GetC(GetC(hubC_1336, "host", ref _ic1356[361]), "style", ref _ic1356[362]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")), ref _ic1356[363]);
InvokeC(hubC_1336, "play", ref _mc1355[159], ((V)("happy")));
Call(GV("setTimeout", ref _ic1356[364]), V.Undef, Fn((V _arrowThis1383, int _argc1377, V _a1379, V _a1380, V _a1381, V _a1382, V[] _rest1378) => {
MC[] _mc1384 = _mc;
return (hubC_1336 is var _t1385 && !Truthy(_t1385) ? _t1385 : InvokeC(hubC_1336, "play", ref _mc1384[161], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1353 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[83], _ln[83], ((V)("yg-strip")), ((V)("list"))), hubEl_1338);
InvokeC(Call(roster_34, V.Undef), "forEach", ref _mc1355[163], Fn((V _arrowThis1393, int _argc1386, V c_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
IC[] _ic1395 = _ic;
V b_1394 = default;
b_1394 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[84], _ln[84], ((V)(string.Concat("yg-pick", (Truthy((pc_1347 is var _t1396 && !Truthy(_t1396) ? _t1396 : (SEq(GetC(c_1392, "id", ref _ic1395[365]), GetC(pc_1347, "id", ref _ic1395[366])) ? V.True : V.False))) ? " on" : "")))), GetC(c_1392, "name", ref _ic1395[367]), GetC(c_1392, "name", ref _ic1395[368]), ((V)("listitem")), Fn((V _arrowThis1403, int _argc1397, V _a1399, V _a1400, V _a1401, V _a1402, V[] _rest1398) => {
MC[] _mc1405 = _mc;
IC[] _ic1404 = _ic;
SetC(SAVE_23, "player", GetC(c_1392, "id", ref _ic1404[369]), ref _ic1404[370]);
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _mc1405[162]);
Call(drawHub_1339, V.Undef);
return default;
}, 0, "onclick", true)), strip_1353);
Call(D_14, V.Undef, ((V)("img")), Lit(ref _sh[85], _ln[85], Call(thumb_36, V.Undef, c_1392), ((V)("")), ((V)("lazy"))), b_1394);
return default;
}, 1, "", true));
Call(GV("setTimeout", ref _ic1356[379]), V.Undef, Fn((V _arrowThis1422, int _argc1416, V _a1418, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
MC[] _mc1423 = _mc;
IC[] _ic1424 = _ic;
V on_1413 = default;
on_1413 = InvokeC(strip_1353, "querySelector", ref _mc1423[165], ((V)(".on")));
if (Truthy(on_1413)) {
SetC(strip_1353, "scrollLeft", ((V)(((ToNum(GetC(on_1413, "offsetLeft", ref _ic1424[375])) - (ToNum(GetC(strip_1353, "clientWidth", ref _ic1424[376])) / 2D)) + (ToNum(GetC(on_1413, "offsetWidth", ref _ic1424[377])) / 2D)))), ref _ic1424[378]);
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1354 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[86], _ln[86], ((V)("yg-grid"))), hubEl_1338);
InvokeC(GetC(YG_12, "GAMES", ref _ic1356[393]), "forEach", ref _mc1355[169], Fn((V _arrowThis1432, int _argc1425, V G_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
MC[] _mc1447 = _mc;
IC[] _ic1435 = _ic;
V b_1433 = default;
V ic_1434 = default;
b_1433 = Call(D_14, V.Undef, ((V)("button")), Lit(ref _sh[87], _ln[87], ((V)("yg-gcard")), ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1431, "color", ref _ic1435[380]) is var _t1436 && Truthy(_t1436) ? _t1436 : ((V)("#ff8a3d")))).End())), Fn((V _arrowThis1443, int _argc1437, V _a1439, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
MC[] _mc1444 = _mc;
InvokeC(SFX_30, "pop", ref _mc1444[166]);
InvokeC(app_1334, "play", ref _mc1444[167], G_1431);
return default;
}, 0, "onclick", true)), grid_1354);
ic_1434 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[88], _ln[88], ((V)("yg-gic"))), b_1433);
SetC(ic_1434, "innerHTML", (GetC(G_1431, "icon", ref _ic1435[381]) is var _t1445 && Truthy(_t1445) ? _t1445 : ((V)(""))), ref _ic1435[382]);
if (Truthy((GetC(ic_1434, "firstChild", ref _ic1435[383]) is var _t1446 && !Truthy(_t1446) ? _t1446 : GetC(GetC(ic_1434, "firstChild", ref _ic1435[384]), "setAttribute", ref _ic1435[385])))) {
InvokeC(GetC(ic_1434, "firstChild", ref _ic1435[386]), "setAttribute", ref _mc1447[168], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[89], _ln[89], ((V)("yg-gname"))), b_1433, GetC(G_1431, "name", ref _ic1435[387]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[90], _ln[90], ((V)("yg-gitem"))), b_1433, GetC(G_1431, "item", ref _ic1435[388]));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[91], _ln[91], ((V)("yg-gbest"))), b_1433, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic1435[391]), GetC(G_1431, "id", ref _ic1435[392]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic1435[389]), GetC(G_1431, "id", ref _ic1435[390]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[92], _ln[92], ((V)("yg-foot"))), hubEl_1338, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
SetC(el_1332, "innerHTML", ((V)("")), ref _ic1448[394]);
root_1333 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[93], _ln[93], ((V)("yg-root"))), el_1332);
app_1334 = Lit(ref _sh[94], _ln[94], root_1333);
stop_1335 = V.Null;
hubC_1336 = V.Null;
frame_1337 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[95], _ln[95], ((V)("yg-frame"))), root_1333);
SetC(app_1334, "frame", frame_1337, ref _ic1448[395]);
SetC(app_1334, "stage", Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[96], _ln[96], ((V)("yg-stage"))), frame_1337), ref _ic1448[396]);
hubEl_1338 = Call(D_14, V.Undef, ((V)("div")), Lit(ref _sh[97], _ln[97], ((V)("yg-hubwrap"))), frame_1337);
SetC(app_1334, "hub", Fn((V _arrowThis1455, int _argc1449, V _a1451, V _a1452, V _a1453, V _a1454, V[] _rest1450) => {
MC[] _mc1457 = _mc;
IC[] _ic1456 = _ic;
if (Truthy(stop_1335)) {
Call(stop_1335, V.Undef);
stop_1335 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
SetC(YG_12, "W", ((V)(W_10)), ref _ic1456[397]);
SetC(YG_12, "H", ((V)(H_11)), ref _ic1456[398]);
InvokeC(GetC(frame_1337, "classList", ref _ic1456[399]), "remove", ref _mc1457[170], ((V)("yg-port")));
SetC(GetC(app_1334, "stage", ref _ic1456[400]), "innerHTML", ((V)("")), ref _ic1456[401]);
SetC(GetC(GetC(app_1334, "stage", ref _ic1456[402]), "style", ref _ic1456[403]), "display", ((V)("none")), ref _ic1456[404]);
SetC(GetC(hubEl_1338, "style", ref _ic1456[405]), "display", ((V)("")), ref _ic1456[406]);
Call(drawHub_1339, V.Undef);
return default;
}, 0, "", true), ref _ic1448[407]);
SetC(app_1334, "play", Fn((V _arrowThis1465, int _argc1458, V G_1464, V _a1461, V _a1462, V _a1463, V[] _rest1459) => {
MC[] _mc1466 = _mc;
IC[] _ic1467 = _ic;
if (Truthy(stop_1335)) {
Call(stop_1335, V.Undef);
stop_1335 = V.Null;
}
if (Truthy(hubC_1336)) {
InvokeC(hubC_1336, "destroy", ref _mc1466[171]);
hubC_1336 = V.Null;
}
InvokeC(GetC(frame_1337, "classList", ref _ic1467[409]), "toggle", ref _mc1466[172], ((V)("yg-port")), (!(Truthy(GetC(G_1464, "land", ref _ic1467[408]))) ? V.True : V.False));
SetC(GetC(hubEl_1338, "style", ref _ic1467[410]), "display", ((V)("none")), ref _ic1467[411]);
SetC(GetC(GetC(app_1334, "stage", ref _ic1467[412]), "style", ref _ic1467[413]), "display", ((V)("")), ref _ic1467[414]);
stop_1335 = Call(run_33, V.Undef, app_1334, G_1464);
return default;
}, 1, "", true), ref _ic1448[415]);
SetC(YG_12, "_hub", Fn((V _arrowThis1474, int _argc1468, V _a1470, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
if (!(Truthy(stop_1335))) {
Call(drawHub_1339, V.Undef);
}
return default;
}, 0, "", true), ref _ic1448[416]);
SetC(YG_12, "_app", app_1334, ref _ic1448[417]);
InvokeC(app_1334, "hub", ref _mc1475[173]);
return app_1334;
return default;
}, 1, "", false), ref _ic734[418]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
