// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H433(double v_434) { return (Round((v_434 * 100D)) / 100D); }
        static readonly IC[] _ic = new IC[438];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
t_51 = Add(GetC(a_50, "currentTime", ref _ic[0]), (delay_49 is var _t54 && Truthy(_t54) ? _t54 : ((V)(0D))));
o_52 = InvokeC(a_50, "createOscillator", ref _ic[1]);
g_53 = InvokeC(a_50, "createGain", ref _ic[2]);
Set(o_52, "type", (type_47 is var _t55 && Truthy(_t55) ? _t55 : ((V)("sine"))));
InvokeC(GetC(o_52, "frequency", ref _ic[3]), "setValueAtTime", ref _ic[4], f0_44, t_51);
if (Truthy(f1_45)) {
InvokeC(GetC(o_52, "frequency", ref _ic[5]), "exponentialRampToValueAtTime", ref _ic[6], f1_45, Add(t_51, dur_46));
}
InvokeC(GetC(g_53, "gain", ref _ic[7]), "setValueAtTime", ref _ic[8], ((V)(0.0001)), t_51);
InvokeC(GetC(g_53, "gain", ref _ic[9]), "exponentialRampToValueAtTime", ref _ic[10], (vol_48 is var _t56 && Truthy(_t56) ? _t56 : ((V)(0.18))), Add(t_51, ((V)(0.012))));
InvokeC(GetC(g_53, "gain", ref _ic[11]), "exponentialRampToValueAtTime", ref _ic[12], ((V)(0.0001)), Add(t_51, dur_46));
InvokeC(o_52, "connect", ref _ic[13], g_53);
InvokeC(g_53, "connect", ref _ic[15], GetC(a_50, "destination", ref _ic[14]));
InvokeC(o_52, "start", ref _ic[16], t_51);
InvokeC(o_52, "stop", ref _ic[17], Add(Add(t_51, dur_46), ((V)(0.02))));
return default;
}, 6, "tone", false);
noise_29 = Fn((V _self57, int _argc58, V dur_64, V vol_65, V lp_66, V delay_67, V[] _rest59) => {
V a_68 = default;
V t_69 = default;
double n_70 = 0;
V b_71 = default;
V d_72 = default;
V s_73 = default;
V f_74 = default;
V g_75 = default;
if (_self57.IsNullish) _self57 = GlobalV;
a_68 = Call(ac_27, V.Undef);
if (!(Truthy(a_68))) {
return default;
}
t_69 = Add(GetC(a_68, "currentTime", ref _ic[18]), (delay_67 is var _t76 && Truthy(_t76) ? _t76 : ((V)(0D))));
n_70 = System.Math.Floor((ToNum(GetC(a_68, "sampleRate", ref _ic[19])) * ToNum(dur_64)));
b_71 = InvokeC(a_68, "createBuffer", ref _ic[21], ((V)(1D)), ((V)(n_70)), GetC(a_68, "sampleRate", ref _ic[20]));
d_72 = InvokeC(b_71, "getChannelData", ref _ic[22], ((V)(0D)));
{
double i_77 = 0;
i_77 = 0D;
while (true) {
if (!((i_77 < n_70))) break;
SetIdx(d_72, i_77, ((V)((((ToNum(InvokeC(G("Math"), "random", ref _ic[23])) * 2D) - 1D) * Pow((1D - (i_77 / n_70)), 2D)))));
i_77++;
}
}
s_73 = InvokeC(a_68, "createBufferSource", ref _ic[24]);
f_74 = InvokeC(a_68, "createBiquadFilter", ref _ic[25]);
g_75 = InvokeC(a_68, "createGain", ref _ic[26]);
Set(s_73, "buffer", b_71);
Set(f_74, "type", ((V)("lowpass")));
Set(GetC(f_74, "frequency", ref _ic[27]), "value", (lp_66 is var _t79 && Truthy(_t79) ? _t79 : ((V)(1800D))));
Set(GetC(g_75, "gain", ref _ic[28]), "value", (vol_65 is var _t80 && Truthy(_t80) ? _t80 : ((V)(0.2))));
InvokeC(s_73, "connect", ref _ic[29], f_74);
InvokeC(f_74, "connect", ref _ic[30], g_75);
InvokeC(g_75, "connect", ref _ic[32], GetC(a_68, "destination", ref _ic[31]));
InvokeC(s_73, "start", ref _ic[33], t_69);
return default;
}, 4, "noise", false);
defs_31 = Fn((V _self81, int _argc82, V svg_88, V _a85, V _a86, V _a87, V[] _rest83) => {
V d_89 = default;
if (_self81.IsNullish) _self81 = GlobalV;
d_89 = Call(S_13, V.Undef, ((V)("defs")), NewObj(0).V, svg_88);
Set(d_89, "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"ygBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<radialGradient id=\"ygWhite\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.6\" stop-color=\"#eef0f6\"/><stop offset=\"1\" stop-color=\"#b8bccb\"/></radialGradient>").S("<radialGradient id=\"ygGlow\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"ygSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cc6ff\"/><stop offset=\"0.65\" stop-color=\"#bfe6ff\"/><stop offset=\"1\" stop-color=\"#eaf7ff\"/></linearGradient>").S("<linearGradient id=\"ygGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5fb04a\"/></linearGradient>").S("<linearGradient id=\"ygWood\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#c98d54\"/><stop offset=\"0.5\" stop-color=\"#e2ad74\"/><stop offset=\"1\" stop-color=\"#b47740\"/></linearGradient>").S("<filter id=\"ygFuzz\" x=\"-10%\" y=\"-10%\" width=\"120%\" height=\"120%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"1.6\" numOctaves=\"2\" seed=\"4\"/><feColorMatrix values=\"0 0 0 0 1  0 0 0 0 1  0 0 0 0 1  0 0 0 0.16 0\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"screen\"/></filter>").S("<filter id=\"ygSoft\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"2.2\"/></filter>").End())));
return default;
}, 1, "defs", false);
run_33 = Fn((V _self90, int _argc91, V app_97, V G_98, V again_99, V _a96, V[] _rest92) => {
V R_100 = default;
V pl_101 = default;
V stageWrap_102 = default;
V now0_103 = default;
V bg_104 = default;
V crL_105 = default;
V fg_106 = default;
V hud_107 = default;
V inp_108 = default;
V ov_109 = default;
V top_110 = default;
V back_111 = default;
V ttl_112 = default;
V pills_113 = default;
V scP_114 = default;
V tmP_115 = default;
V hint_116 = default;
V toastL_117 = default;
V alive_118 = default;
V playing_119 = default;
V score_120 = default;
V left_121 = default;
V raf_122 = default;
V last_123 = default;
V inst_124 = default;
V parts_125 = default;
V creatures_126 = default;
V ended_127 = default;
V ctx_128 = default;
V results_129 = default;
V opts_130 = default;
V intro_131 = default;
V start_132 = default;
V loop_133 = default;
V pt_134 = default;
V up_135 = default;
V key_136 = default;
if (_self90.IsNullish) _self90 = GlobalV;
results_129 = Fn((V _self137, int _argc138, V extra_144, V _a141, V _a142, V _a143, V[] _rest139) => {
V best_145 = default;
V nb_146 = default;
V st_147 = default;
V card_148 = default;
V sr_149 = default;
V row_150 = default;
if (_self137.IsNullish) _self137 = GlobalV;
if (!(Truthy(alive_118))) {
return default;
}
best_145 = (GetK(GetC(SAVE_23, "best", ref _ic[34]), GetC(G_98, "id", ref _ic[35])) is var _t151 && Truthy(_t151) ? _t151 : ((V)(0D)));
nb_146 = (Gt(score_120, best_145) ? V.True : V.False);
if (Truthy(nb_146)) {
SetK(GetC(SAVE_23, "best", ref _ic[36]), GetC(G_98, "id", ref _ic[37]), score_120);
}
SetK(GetC(SAVE_23, "plays", ref _ic[40]), GetC(G_98, "id", ref _ic[41]), Add((GetK(GetC(SAVE_23, "plays", ref _ic[38]), GetC(G_98, "id", ref _ic[39])) is var _t152 && Truthy(_t152) ? _t152 : ((V)(0D))), ((V)(1D))));
Call(save_24, V.Undef);
st_147 = (Truthy(GetC(G_98, "stars", ref _ic[45])) ? GetC(InvokeC(GetC(G_98, "stars", ref _ic[42]), "filter", ref _ic[43], Fn((V _arrowThis160, int _argc153, V v_159, V _a156, V _a157, V _a158, V[] _rest154) => {
return (Ge(score_120, v_159) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[44]) : ((V)(0D)));
if (Truthy((nb_146 is var _t161 && Truthy(_t161) ? _t161 : (GeN(st_147, 2D) ? V.True : V.False)))) {
InvokeC(SFX_30, "win", ref _ic[46]);
}
Set(ov_109, "innerHTML", ((V)("")));
Set(ov_109, "className", ((V)("yg-ov yg-show")));
card_148 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card yg-res"))).V, ov_109);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-t"))).V, card_148, (GetC(extra_144, "title", ref _ic[47]) is var _t162 && Truthy(_t162) ? _t162 : ((V)((GeN(st_147, 3D) ? "Amazing!" : (SEqN(st_147, 2D) ? "Great job!" : (SEqN(st_147, 1D) ? "Nice!" : "Good try!")))))));
sr_149 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-stars"))).V, card_148);
{
double i_163 = 0;
i_163 = 0D;
while (true) {
if (!((i_163 < 3D))) break;
Call(D_14, V.Undef, ((V)("span")), NewObj(2).Put("cls", ((V)(string.Concat("yg-star", (Lt(((V)(i_163)), st_147) ? " on" : ""))))).Put("style", ((V)(JsStrBuf.Begin().S("animation-delay:").N(((i_163 * 0.15) + 0.1)).S("s").End()))).V, sr_149, ((V)("\u2605")));
i_163++;
}
}
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-score"))).V, card_148, ((V)(ToStrS(score_120))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-sub"))).V, card_148, ((V)(string.Concat((Truthy(GetC(extra_144, "sub", ref _ic[49])) ? JsStrBuf.Begin().V(GetC(extra_144, "sub", ref _ic[48])).S(" \u00b7 ").End() : ""), (Truthy(nb_146) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_145).End())))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-coins"))).V, card_148, ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((ToNum(score_120) * ToNum((GetC(G_98, "coinK", ref _ic[50]) is var _t165 && Truthy(_t165) ? _t165 : ((V)(1D)))))))).S(" coins (preview)").End())));
row_150 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-row"))).V, card_148);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-ghost"))).Put("onclick", Fn((V _arrowThis172, int _argc166, V _a168, V _a169, V _a170, V _a171, V[] _rest167) => {
return InvokeC(app_97, "hub", ref _ic[51]);
}, 0, "onclick", true)).V, row_150, ((V)((Truthy(GetC(G("window"), "SquishApp", ref _ic[52])) ? "Yard games" : "Yard"))));
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn"))).Put("onclick", Fn((V _arrowThis179, int _argc173, V _a175, V _a176, V _a177, V _a178, V[] _rest174) => {
return InvokeC(app_97, "play", ref _ic[53], G_98, (true ? V.True : V.False));
}, 0, "onclick", true)).V, row_150, ((V)("Play again")));
if (Truthy((GetC(G("window"), "SquishApp", ref _ic[54]) is var _t180 && !Truthy(_t180) ? _t180 : GetC(GetC(G("window"), "SquishApp", ref _ic[55]), "yardPopup", ref _ic[56])))) {
try {
InvokeC(GetC(G("window"), "SquishApp", ref _ic[57]), "yardPopup", ref _ic[58], card_148, ((V)("result")), st_147);
} catch (System.Exception _ex181) {
V e_182 = default;
e_182 = Caught(_ex181);
InvokeC(G("console"), "warn", ref _ic[59], ((V)("[yard popup]")), e_182);
}
}
if (Truthy((inst_124 is var _t183 && !Truthy(_t183) ? _t183 : GetC(inst_124, "celebrate", ref _ic[60])))) {
try {
InvokeC(inst_124, "celebrate", ref _ic[61], st_147);
} catch (System.Exception _ex184) {
V e_185 = default;
e_185 = Caught(_ex184);

}
}
return default;
}, 1, "results", false);
opts_130 = Fn((V _self186, int _argc187, V card_193, V _a190, V _a191, V _a192, V[] _rest188) => {
V op_194 = default;
if (_self186.IsNullish) _self186 = GlobalV;
if (!(Truthy(GetC(G_98, "options", ref _ic[62])))) {
return default;
}
op_194 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-opts"))).V, card_193);
InvokeC(GetC(G_98, "options", ref _ic[78]), "forEach", ref _ic[79], Fn((V _arrowThis202, int _argc195, V o2_201, V _a198, V _a199, V _a200, V[] _rest196) => {
V b_203 = default;
b_203 = Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)(string.Concat("yg-opt", ((SEq(GetC(G_98, "_opt", ref _ic[63]), GetC(o2_201, "id", ref _ic[64])) || (!(Truthy(GetC(G_98, "_opt", ref _ic[65]))) && SEq(o2_201, GetIdx(GetC(G_98, "options", ref _ic[66]), 0D)))) ? " on" : ""))))).Put("onclick", Fn((V _arrowThis210, int _argc204, V _a206, V _a207, V _a208, V _a209, V[] _rest205) => {
Set(G_98, "_opt", GetC(o2_201, "id", ref _ic[67]));
InvokeC(new ArrBuilder().Spread(GetC(op_194, "children", ref _ic[70])).V, "forEach", ref _ic[71], Fn((V _arrowThis218, int _argc211, V x_217, V _a214, V _a215, V _a216, V[] _rest212) => {
return InvokeC(GetC(x_217, "classList", ref _ic[68]), "remove", ref _ic[69], ((V)("on")));
}, 1, "", true));
InvokeC(GetC(b_203, "classList", ref _ic[72]), "add", ref _ic[73], ((V)("on")));
if (Truthy((inst_124 is var _t219 && !Truthy(_t219) ? _t219 : GetC(inst_124, "option", ref _ic[74])))) {
InvokeC(inst_124, "option", ref _ic[76], GetC(o2_201, "id", ref _ic[75]));
}
return default;
}, 0, "onclick", true)).V, op_194, GetC(o2_201, "label", ref _ic[77]));
return default;
}, 1, "", true));
return default;
}, 1, "opts", false);
intro_131 = Fn((V _self220, int _argc221, V _a223, V _a224, V _a225, V _a226, V[] _rest222) => {
V PO_227 = default;
V art_228 = default;
V card_229 = default;
V ic_230 = default;
V ul_231 = default;
if (_self220.IsNullish) _self220 = GlobalV;
Set(ov_109, "innerHTML", ((V)("")));
PO_227 = (GetC(YG_12, "POSTER", ref _ic[80]) is var _t232 && !Truthy(_t232) ? _t232 : GetK(GetC(YG_12, "POSTER", ref _ic[81]), GetC(G_98, "id", ref _ic[82])));
art_228 = ((V)(""));
if (Truthy(PO_227)) {
try {
art_228 = Call(PO_227, V.Undef, ((V)(JsStrBuf.Begin().S("ygp").N(++pid_32).S("_").End())), NewObj(2).Put("src", Call(thumb_36, V.Undef, pl_101)).Put("name", GetC(pl_101, "name", ref _ic[83])).V);
} catch (System.Exception _ex233) {
V e_234 = default;
e_234 = Caught(_ex233);
InvokeC(G("console"), "warn", ref _ic[85], ((V)("YardGames poster")), GetC(G_98, "id", ref _ic[84]), e_234);
}
}
if (Truthy(art_228)) {
V artEl_235 = default;
V sh_236 = default;
V ul_237 = default;
Set(ov_109, "className", ((V)("yg-ov yg-show yg-intro")));
InvokeC(GetC(ov_109, "style", ref _ic[87]), "setProperty", ref _ic[88], ((V)("--gc")), (GetC(G_98, "color", ref _ic[86]) is var _t238 && Truthy(_t238) ? _t238 : ((V)("#ff8a3d"))));
InvokeC(GetC(GetC(app_97, "root", ref _ic[89]), "classList", ref _ic[90]), "add", ref _ic[91], ((V)("yg-introing")));
artEl_235 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-iart"))).V, ov_109);
Set(artEl_235, "innerHTML", art_228);
if (Truthy(GetC(YG_12, "posterRig", ref _ic[92]))) {
try {
InvokeC(YG_12, "posterRig", ref _ic[95], artEl_235, GetC(pl_101, "key", ref _ic[93]), NewObj(1).Put("opp", (inst_124 is var _t239 && !Truthy(_t239) ? _t239 : GetC(inst_124, "oppKey", ref _ic[94]))).V);
} catch (System.Exception _ex240) {
V e_241 = default;
e_241 = Caught(_ex240);
InvokeC(G("console"), "warn", ref _ic[96], ((V)("YardGames poster rig")), e_241);
}
}
Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-iback"))).Put("aria-label", ((V)("Back to the yard"))).Put("onclick", Fn((V _arrowThis248, int _argc242, V _a244, V _a245, V _a246, V _a247, V[] _rest243) => {
return InvokeC(app_97, "hub", ref _ic[97]);
}, 0, "onclick", true)).V, ov_109, ((V)("\u2039")));
sh_236 = Call(D_14, V.Undef, ((V)("div")), NewObj(3).Put("cls", ((V)("yg-isheet"))).Put("role", ((V)("dialog"))).Put("aria-label", GetC(G_98, "name", ref _ic[98])).V, ov_109);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ihead"))).V, sh_236, ((V)("How to play")));
ul_237 = Call(D_14, V.Undef, ((V)("ul")), NewObj(1).Put("cls", ((V)("yg-how"))).V, sh_236);
InvokeC((GetC(G_98, "how", ref _ic[99]) is var _t257 && Truthy(_t257) ? _t257 : Arr()), "forEach", ref _ic[100], Fn((V _arrowThis256, int _argc249, V t_255, V _a252, V _a253, V _a254, V[] _rest250) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_237, t_255);
}, 1, "", true));
Call(opts_130, V.Undef, sh_236);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-go"))).Put("onclick", Fn((V _arrowThis264, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
Call(ac_27, V.Undef);
Set(ov_109, "className", ((V)("yg-ov")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[101]), "classList", ref _ic[102]), "remove", ref _ic[103], ((V)("yg-introing")));
Call(start_132, V.Undef);
return default;
}, 0, "onclick", true)).V, sh_236, ((V)("Got it!")));
if (Truthy((GetC(G("window"), "SquishApp", ref _ic[104]) is var _t265 && !Truthy(_t265) ? _t265 : GetC(GetC(G("window"), "SquishApp", ref _ic[105]), "yardPopup", ref _ic[106])))) {
try {
InvokeC(GetC(G("window"), "SquishApp", ref _ic[107]), "yardPopup", ref _ic[108], sh_236, ((V)("intro")));
} catch (System.Exception _ex266) {
V e_267 = default;
e_267 = Caught(_ex266);
InvokeC(G("console"), "warn", ref _ic[109], ((V)("[yard popup]")), e_267);
}
}
return default;
}
Set(ov_109, "className", ((V)("yg-ov yg-show")));
card_229 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card"))).V, ov_109);
ic_230 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ic"))).V, card_229);
Set(ic_230, "innerHTML", (GetC(G_98, "icon", ref _ic[110]) is var _t268 && Truthy(_t268) ? _t268 : ((V)(""))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card-t"))).V, card_229, GetC(G_98, "name", ref _ic[111]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card-s"))).V, card_229, ((V)(JsStrBuf.Begin().S("Yard: ").V(GetC(G_98, "item", ref _ic[112])).End())));
ul_231 = Call(D_14, V.Undef, ((V)("ul")), NewObj(1).Put("cls", ((V)("yg-how"))).V, card_229);
InvokeC((GetC(G_98, "how", ref _ic[113]) is var _t277 && Truthy(_t277) ? _t277 : Arr()), "forEach", ref _ic[114], Fn((V _arrowThis276, int _argc269, V t_275, V _a272, V _a273, V _a274, V[] _rest270) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_231, t_275);
}, 1, "", true));
Call(opts_130, V.Undef, card_229);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-go"))).Put("onclick", Fn((V _arrowThis284, int _argc278, V _a280, V _a281, V _a282, V _a283, V[] _rest279) => {
Call(ac_27, V.Undef);
Set(ov_109, "className", ((V)("yg-ov")));
Call(start_132, V.Undef);
return default;
}, 0, "onclick", true)).V, card_229, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-best"))).V, card_229, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic[117]), GetC(G_98, "id", ref _ic[118]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic[115]), GetC(G_98, "id", ref _ic[116]))).End() : "No best yet"))));
return default;
}, 0, "intro", false);
start_132 = Fn((V _self285, int _argc286, V _a288, V _a289, V _a290, V _a291, V[] _rest287) => {
if (_self285.IsNullish) _self285 = GlobalV;
playing_119 = (true ? V.True : V.False);
ended_127 = (false ? V.True : V.False);
score_120 = ((V)(0D));
Set(scP_114, "textContent", ((V)("0")));
left_121 = (GetC(G_98, "dur", ref _ic[119]) is var _t292 && Truthy(_t292) ? _t292 : ((V)(0D)));
Invoke(ctx_128, "toast", ((V)("Go!")), ((V)((W_10 / 2D))), ((V)((H_11 * 0.42))), ((V)("#ffffff")), (true ? V.True : V.False));
InvokeC(SFX_30, "pop", ref _ic[120]);
if (Truthy(GetC(inst_124, "start", ref _ic[121]))) {
InvokeC(inst_124, "start", ref _ic[122]);
}
return default;
}, 0, "start", false);
W_10 = (Truthy(GetC(G_98, "land", ref _ic[123])) ? 780D : 360D);
H_11 = (Truthy(GetC(G_98, "land", ref _ic[124])) ? 360D : 640D);
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
R_100 = GetC(G("window"), "SquishSquad", ref _ic[125]);
pl_101 = Call(playerC_35, V.Undef);
stageWrap_102 = GetC(app_97, "stage", ref _ic[126]);
now0_103 = InvokeC(G("performance"), "now", ref _ic[127]);
Set(stageWrap_102, "innerHTML", ((V)("")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[128]), "classList", ref _ic[129]), "add", ref _ic[130], ((V)("yg-playing")));
bg_104 = Call(S_13, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).V, stageWrap_102);
Call(defs_31, V.Undef, bg_104);
crL_105 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V, stageWrap_102);
fg_106 = Call(S_13, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).V, stageWrap_102);
hud_107 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hud"))).V, stageWrap_102);
inp_108 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-input"))).V, stageWrap_102);
ov_109 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ov"))).V, stageWrap_102);
top_110 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-top"))).V, hud_107);
back_111 = Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-back"))).Put("aria-label", ((V)("Back to the yard"))).V, top_110, ((V)("\u2039")));
ttl_112 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ttl"))).V, top_110, GetC(G_98, "name", ref _ic[131]));
pills_113 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pills"))).V, top_110);
scP_114 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pill yg-score"))).V, pills_113, ((V)("0")));
tmP_115 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pill yg-time"))).V, pills_113, ((V)("")));
hint_116 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hint"))).V, hud_107, (GetC(G_98, "hint", ref _ic[132]) is var _t293 && Truthy(_t293) ? _t293 : ((V)(""))));
toastL_117 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-toasts"))).V, stageWrap_102);
alive_118 = (true ? V.True : V.False);
playing_119 = (false ? V.True : V.False);
score_120 = ((V)(0D));
left_121 = (GetC(G_98, "dur", ref _ic[133]) is var _t294 && Truthy(_t294) ? _t294 : ((V)(0D)));
raf_122 = ((V)(0D));
last_123 = ((V)(0D));
inst_124 = V.Null;
parts_125 = Arr();
creatures_126 = Arr();
ended_127 = (false ? V.True : V.False);
ctx_128 = NewObj(27).Put("W", ((V)(W_10))).Put("H", ((V)(H_11))).Put("bg", bg_104).Put("fg", fg_106).Put("crl", crL_105).Put("G", G_98).Put("S", S_13).Put("D", D_14).Put("YG", YG_12).Put("SFX", SFX_30).Put("playerKey", GetC(pl_101, "key", ref _ic[134])).Put("playerName", GetC(pl_101, "name", ref _ic[135])).Put("creature", Fn((V _self295, int _argc296, V key_302, V o_303, V _a300, V _a301, V[] _rest297) => {
V c_304 = default;
if (_self295.IsNullish) _self295 = GlobalV;
c_304 = InvokeC(YG_12, "creature", ref _ic[136], crL_105, key_302, o_303);
InvokeC(creatures_126, "push", ref _ic[137], c_304);
return c_304;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self305, int _argc306, V n_312, V _a309, V _a310, V _a311, V[] _rest307) => {
V pool_313 = default;
V @out_314 = default;
if (_self305.IsNullish) _self305 = GlobalV;
pool_313 = InvokeC(InvokeC(Call(roster_34, V.Undef), "map", ref _ic[140], Fn((V _arrowThis331, int _argc324, V c_330, V _a327, V _a328, V _a329, V[] _rest325) => {
return GetC(c_330, "key", ref _ic[139]);
}, 1, "", true)), "filter", ref _ic[141], Fn((V _arrowThis322, int _argc315, V k_321, V _a318, V _a319, V _a320, V[] _rest316) => {
return (k_321 is var _t323 && !Truthy(_t323) ? _t323 : (!SEq(k_321, GetC(pl_101, "key", ref _ic[138])) ? V.True : V.False));
}, 1, "", true));
@out_314 = Arr();
while (Truthy(((Lt(GetC(@out_314, "length", ref _ic[142]), (n_312 is var _t332 && Truthy(_t332) ? _t332 : ((V)(1D)))) ? V.True : V.False) is var _t333 && !Truthy(_t333) ? _t333 : GetC(pool_313, "length", ref _ic[143])))) {
InvokeC(@out_314, "push", ref _ic[147], GetIdx(InvokeC(pool_313, "splice", ref _ic[146], ((V)(System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[144])) * ToNum(GetC(pool_313, "length", ref _ic[145])))))), ((V)(1D))), 0D));
}
return (Truthy(n_312) ? @out_314 : GetIdx(@out_314, 0D));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self334, int _argc335, V key_341, V _a338, V _a339, V _a340, V[] _rest336) => {
V c_342 = default;
if (_self334.IsNullish) _self334 = GlobalV;
c_342 = (R_100 is var _t352 && !Truthy(_t352) ? _t352 : InvokeC(GetC(R_100, "ROSTER", ref _ic[149]), "find", ref _ic[150], Fn((V _arrowThis350, int _argc343, V x_349, V _a346, V _a347, V _a348, V[] _rest344) => {
return (x_349 is var _t351 && !Truthy(_t351) ? _t351 : (SEq(GetC(x_349, "key", ref _ic[148]), key_341) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_342) ? GetC(c_342, "name", ref _ic[151]) : key_341);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self353, int _argc354, V _a356, V _a357, V _a358, V _a359, V[] _rest355) => {
if (_self353.IsNullish) _self353 = GlobalV;
return score_120;
return default;
}, 0, "score", false)).Put("add", Fn((V _self360, int _argc361, V n_367, V x_368, V y_369, V txt_370, V[] _rest362) => {
V col_371 = default;
if (_self360.IsNullish) _self360 = GlobalV;
col_371 = (_argc361 > 4 ? _rest362[0] : V.Undef);
score_120 = ((V)(Max(0D, ToNum(Add(score_120, n_367)))));
Set(scP_114, "textContent", score_120);
InvokeC(GetC(scP_114, "classList", ref _ic[152]), "remove", ref _ic[153], ((V)("yg-bump")));
_ = GetC(scP_114, "offsetWidth", ref _ic[154]);
InvokeC(GetC(scP_114, "classList", ref _ic[155]), "add", ref _ic[156], ((V)("yg-bump")));
if (Truthy(txt_370)) {
InvokeC(ctx_128, "toast", ref _ic[157], txt_370, x_368, y_369, col_371);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self372, int _argc373, V n_379, V _a376, V _a377, V _a378, V[] _rest374) => {
if (_self372.IsNullish) _self372 = GlobalV;
score_120 = n_379;
Set(scP_114, "textContent", score_120);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self380, int _argc381, V s_387, V _a384, V _a385, V _a386, V[] _rest382) => {
if (_self380.IsNullish) _self380 = GlobalV;
if (Truthy((GetC(G_98, "dur", ref _ic[158]) is var _t388 && !Truthy(_t388) ? _t388 : playing_119))) {
left_121 = Add(left_121, s_387);
InvokeC(GetC(tmP_115, "classList", ref _ic[159]), "remove", ref _ic[160], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self389, int _argc390, V txt_396, V _a393, V _a394, V _a395, V[] _rest391) => {
if (_self389.IsNullish) _self389 = GlobalV;
Set(tmP_115, "textContent", txt_396);
Set(GetC(tmP_115, "style", ref _ic[161]), "display", ((V)((Truthy(txt_396) ? "" : "none"))));
return default;
}, 1, "timer", false)).Put("hint", Fn((V _self397, int _argc398, V t_404, V _a401, V _a402, V _a403, V[] _rest399) => {
if (_self397.IsNullish) _self397 = GlobalV;
Set(hint_116, "textContent", (t_404 is var _t405 && Truthy(_t405) ? _t405 : ((V)(""))));
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self406, int _argc407, V _a409, V _a410, V _a411, V _a412, V[] _rest408) => {
if (_self406.IsNullish) _self406 = GlobalV;
return left_121;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self413, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
if (_self413.IsNullish) _self413 = GlobalV;
return playing_119;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self420, int _argc421, V txt_427, V x_428, V y_429, V col_430, V[] _rest422) => {
V e_432 = default;
V big_431 = default;
if (_self420.IsNullish) _self420 = GlobalV;
big_431 = (_argc421 > 4 ? _rest422[0] : V.Undef);
e_432 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)(string.Concat("yg-toast", (Truthy(big_431) ? " yg-big" : ""))))).Put("style", ((V)(JsStrBuf.Begin().S("left:").N(H433(((ToNum((x_428.IsNullish ? ((V)((W_10 / 2D))) : x_428)) / W_10) * 100D))).S("%;top:").N(H433(((ToNum((y_429.IsNullish ? ((V)((H_11 * 0.4))) : y_429)) / H_11) * 100D))).S("%;color:").V((col_430 is var _t435 && Truthy(_t435) ? _t435 : ((V)("#ffffff")))).End()))).V, toastL_117, txt_427);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis449, int _argc443, V _a445, V _a446, V _a447, V _a448, V[] _rest444) => {
return InvokeC(e_432, "remove", ref _ic[163]);
}, 0, "", true), ((V)((Truthy(big_431) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self450, int _argc451, V x_457, V y_458, V kind_459, V n_460, V[] _rest452) => {
V o_461 = default;
if (_self450.IsNullish) _self450 = GlobalV;
o_461 = (_argc451 > 4 ? _rest452[0] : V.Undef);
o_461 = (o_461 is var _t462 && Truthy(_t462) ? _t462 : NewObj(0).V);
{
double i_463 = 0;
i_463 = 0D;
while (true) {
if (!(Lt(((V)(i_463)), (n_460 is var _t465 && Truthy(_t465) ? _t465 : ((V)(10D)))))) break;
V a_466 = default;
double v_467 = 0;
V col_468 = default;
V e_469 = default;
a_466 = Add((!GetC(o_461, "dir", ref _ic[165]).IsNullish ? GetC(o_461, "dir", ref _ic[164]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[166])) - 0.5) * ToNum((GetC(o_461, "spread", ref _ic[167]) is var _t470 && Truthy(_t470) ? _t470 : ((V)(TAU_9))))))));
v_467 = (ToNum((GetC(o_461, "v", ref _ic[168]) is var _t471 && Truthy(_t471) ? _t471 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(G("Math"), "random", ref _ic[169])) * 0.7)));
col_468 = (GetC(o_461, "col", ref _ic[170]) is var _t472 && Truthy(_t472) ? _t472 : (SEqS(kind_459, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_459, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_463 % 5D)))));
e_469 = ((SEqS(kind_459, "star") || SEqS(kind_459, "spark")) ? Call(S_13, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z"))).Put("fill", col_468).V, (GetC(o_461, "layer", ref _ic[171]) is var _t473 && Truthy(_t473) ? _t473 : fg_106)) : (SEqS(kind_459, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-2.5)))).Put("y", ((V)((-1.5)))).Put("width", ((V)(5D))).Put("height", ((V)(3D))).Put("fill", col_468).V, (GetC(o_461, "layer", ref _ic[172]) is var _t474 && Truthy(_t474) ? _t474 : fg_106)) : Call(S_13, V.Undef, ((V)("circle")), NewObj(3).Put("r", ((V)((SEqS(kind_459, "dust") ? 4D : 2.6)))).Put("fill", col_468).Put("opacity", ((V)(0.9))).V, (GetC(o_461, "layer", ref _ic[173]) is var _t475 && Truthy(_t475) ? _t475 : fg_106))));
InvokeC(parts_125, "push", ref _ic[181], NewObj(11).Put("e", e_469).Put("x", x_457).Put("y", y_458).Put("vx", ((V)((FdLibm.Cos(ToNum(a_466)) * v_467)))).Put("vy", ((V)((FdLibm.Sin(ToNum(a_466)) * v_467)))).Put("g", (!GetC(o_461, "g", ref _ic[175]).IsNullish ? GetC(o_461, "g", ref _ic[174]) : ((V)((SEqS(kind_459, "dust") ? (-20D) : 260D))))).Put("life", ((V)((ToNum((GetC(o_461, "life", ref _ic[176]) is var _t476 && Truthy(_t476) ? _t476 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(G("Math"), "random", ref _ic[177])) * 0.5)))))).Put("t", ((V)(0D))).Put("rot", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[178])) * 360D)))).Put("vr", ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[179])) - 0.5) * 600D)))).Put("k", (GetC(o_461, "k", ref _ic[180]) is var _t477 && Truthy(_t477) ? _t477 : ((V)((SEqS(kind_459, "dust") ? 1.8 : 1D))))).V);
i_463++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self478, int _argc479, V extra_485, V _a482, V _a483, V _a484, V[] _rest480) => {
if (_self478.IsNullish) _self478 = GlobalV;
if (Truthy(ended_127)) {
return default;
}
ended_127 = (true ? V.True : V.False);
playing_119 = (false ? V.True : V.False);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis501, int _argc495, V _a497, V _a498, V _a499, V _a500, V[] _rest496) => {
return Call(results_129, V.Undef, (extra_485 is var _t502 && Truthy(_t502) ? _t502 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_485 is var _t503 && !Truthy(_t503) ? _t503 : (!GetC(extra_485, "delay", ref _ic[185]).IsNullish ? V.True : V.False))) ? GetC(extra_485, "delay", ref _ic[184]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis512, int _argc504, V ev_510, V fn_511, V _a508, V _a509, V[] _rest505) => {
return SetK(ctx_128, ((V)(JsStrBuf.Begin().S("_").V(ev_510).End())), fn_511);
}, 2, "on", true)).V;
loop_133 = Fn((V _arrowThis520, int _argc513, V t_519, V _a516, V _a517, V _a518, V[] _rest514) => {
double dt_521 = 0;
if (!(Truthy(alive_118))) {
return default;
}
dt_521 = Min(0.05, (Truthy(last_123) ? ((ToNum(t_519) - ToNum(last_123)) / 1000D) : 0.016));
last_123 = t_519;
if (Truthy((playing_119 is var _t522 && !Truthy(_t522) ? _t522 : GetC(G_98, "dur", ref _ic[186])))) {
double pl0_523 = 0;
pl0_523 = System.Math.Ceiling(ToNum(left_121));
left_121 = ((V)(Max(0D, (ToNum(left_121) - dt_521))));
if ((((System.Math.Ceiling(ToNum(left_121)) != pl0_523) && LeN(left_121, 5D)) && GtN(left_121, 0D))) {
InvokeC(SFX_30, "tick", ref _ic[187]);
}
InvokeC(ctx_128, "timer", ref _ic[188], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_121))).S("s").End())));
InvokeC(GetC(tmP_115, "classList", ref _ic[189]), "toggle", ref _ic[190], ((V)("yg-hurry")), (LeN(left_121, 5D) ? V.True : V.False));
if (LeN(left_121, 0D)) {
if (Truthy(GetC(inst_124, "timeUp", ref _ic[191]))) {
InvokeC(inst_124, "timeUp", ref _ic[192]);
} else {
InvokeC(ctx_128, "finish", ref _ic[193]);
}
}
}
try {
InvokeC(inst_124, "update", ref _ic[194], ((V)(dt_521)), t_519);
} catch (System.Exception _ex524) {
V e_525 = default;
e_525 = Caught(_ex524);
if (!(Truthy(GetC(loop_133, "err", ref _ic[195])))) {
Set(loop_133, "err", ((V)(1D)));
InvokeC(G("console"), "error", ref _ic[197], ((V)("YardGames")), GetC(G_98, "id", ref _ic[196]), e_525);
}
}
{
double i_526 = 0;
i_526 = (ToNum(GetC(parts_125, "length", ref _ic[198])) - 1D);
while (true) {
if (!((i_526 >= 0D))) break;
V q_528 = default;
double u_529 = 0;
q_528 = GetIdx(parts_125, i_526);
OpSet(q_528, "t", 0, ((V)(dt_521)));
if (Ge(GetC(q_528, "t", ref _ic[199]), GetC(q_528, "life", ref _ic[200]))) {
InvokeC(GetC(q_528, "e", ref _ic[201]), "remove", ref _ic[202]);
InvokeC(parts_125, "splice", ref _ic[203], ((V)(i_526)), ((V)(1D)));
goto _cont527;
}
OpSet(q_528, "vy", 0, ((V)((ToNum(GetC(q_528, "g", ref _ic[204])) * dt_521))));
OpSet(q_528, "x", 0, ((V)((ToNum(GetC(q_528, "vx", ref _ic[205])) * dt_521))));
OpSet(q_528, "y", 0, ((V)((ToNum(GetC(q_528, "vy", ref _ic[206])) * dt_521))));
OpSet(q_528, "rot", 0, ((V)((ToNum(GetC(q_528, "vr", ref _ic[207])) * dt_521))));
u_529 = (ToNum(GetC(q_528, "t", ref _ic[208])) / ToNum(GetC(q_528, "life", ref _ic[209])));
InvokeC(GetC(q_528, "e", ref _ic[214]), "setAttribute", ref _ic[215], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H433(ToNum(GetC(q_528, "x", ref _ic[210])))).S(" ").N(H433(ToNum(GetC(q_528, "y", ref _ic[211])))).S(") rotate(").N(Round(ToNum(GetC(q_528, "rot", ref _ic[212])))).S(") scale(").N(H433(((1D - (u_529 * 0.5)) * ToNum(GetC(q_528, "k", ref _ic[213]))))).S(")").End())));
InvokeC(GetC(q_528, "e", ref _ic[216]), "setAttribute", ref _ic[217], ((V)("opacity")), ((V)(H433((1D - (u_529 * u_529))))));
_cont527: ;
i_526--;
}
}
raf_122 = Call(G("requestAnimationFrame"), V.Undef, loop_133);
return default;
}, 1, "", true);
pt_134 = Fn((V _arrowThis537, int _argc530, V e_536, V _a533, V _a534, V _a535, V[] _rest531) => {
V r_538 = default;
r_538 = InvokeC(inp_108, "getBoundingClientRect", ref _ic[218]);
return NewObj(4).Put("x", ((V)((((ToNum(GetC(e_536, "clientX", ref _ic[219])) - ToNum(GetC(r_538, "left", ref _ic[220]))) / ToNum(GetC(r_538, "width", ref _ic[221]))) * W_10)))).Put("y", ((V)((((ToNum(GetC(e_536, "clientY", ref _ic[222])) - ToNum(GetC(r_538, "top", ref _ic[223]))) / ToNum(GetC(r_538, "height", ref _ic[224]))) * H_11)))).Put("t", InvokeC(G("performance"), "now", ref _ic[225])).Put("id", GetC(e_536, "pointerId", ref _ic[226])).V;
return default;
}, 1, "", true);
InvokeC(inp_108, "addEventListener", ref _ic[232], ((V)("pointerdown")), Fn((V _arrowThis546, int _argc539, V e_545, V _a542, V _a543, V _a544, V[] _rest540) => {
if (!(Truthy(playing_119))) {
return default;
}
InvokeC(e_545, "preventDefault", ref _ic[227]);
try {
InvokeC(inp_108, "setPointerCapture", ref _ic[229], GetC(e_545, "pointerId", ref _ic[228]));
} catch (System.Exception _ex547) {
V x_548 = default;
x_548 = Caught(_ex547);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_124, "down", ref _ic[230]))) {
InvokeC(inst_124, "down", ref _ic[231], Call(pt_134, V.Undef, e_545));
}
return default;
}, 1, "", true));
InvokeC(inp_108, "addEventListener", ref _ic[235], ((V)("pointermove")), Fn((V _arrowThis556, int _argc549, V e_555, V _a552, V _a553, V _a554, V[] _rest550) => {
if (!(Truthy(playing_119))) {
return default;
}
if (Truthy(GetC(inst_124, "move", ref _ic[233]))) {
InvokeC(inst_124, "move", ref _ic[234], Call(pt_134, V.Undef, e_555));
}
return default;
}, 1, "", true));
up_135 = Fn((V _arrowThis564, int _argc557, V e_563, V _a560, V _a561, V _a562, V[] _rest558) => {
if (!(Truthy(playing_119))) {
return default;
}
if (Truthy(GetC(inst_124, "up", ref _ic[236]))) {
InvokeC(inst_124, "up", ref _ic[237], Call(pt_134, V.Undef, e_563));
}
return default;
}, 1, "", true);
InvokeC(inp_108, "addEventListener", ref _ic[238], ((V)("pointerup")), up_135);
InvokeC(inp_108, "addEventListener", ref _ic[239], ((V)("pointercancel")), up_135);
key_136 = Fn((V _arrowThis572, int _argc565, V e_571, V _a568, V _a569, V _a570, V[] _rest566) => {
if ((!(Truthy(playing_119)) || !(Truthy(GetC(inst_124, "key", ref _ic[240]))))) {
return default;
}
if (Truthy(InvokeC(inst_124, "key", ref _ic[243], GetC(e_571, "key", ref _ic[241]), (SEqS(GetC(e_571, "type", ref _ic[242]), "keydown") ? V.True : V.False)))) {
InvokeC(e_571, "preventDefault", ref _ic[244]);
}
return default;
}, 1, "", true);
InvokeC(G("window"), "addEventListener", ref _ic[245], ((V)("keydown")), key_136);
InvokeC(G("window"), "addEventListener", ref _ic[246], ((V)("keyup")), key_136);
InvokeC(back_111, "addEventListener", ref _ic[248], ((V)("click")), Fn((V _arrowThis579, int _argc573, V _a575, V _a576, V _a577, V _a578, V[] _rest574) => {
return InvokeC(app_97, "hub", ref _ic[247]);
}, 0, "", true));
InvokeC(ctx_128, "timer", ref _ic[251], ((V)((Truthy(GetC(G_98, "dur", ref _ic[250])) ? JsStrBuf.Begin().V(GetC(G_98, "dur", ref _ic[249])).S("s").End() : ""))));
inst_124 = (InvokeC(G_98, "make", ref _ic[252], ctx_128) is var _t580 && Truthy(_t580) ? _t580 : NewObj(0).V);
if (!(Truthy(GetC(inst_124, "update", ref _ic[253])))) {
Set(inst_124, "update", Fn((V _arrowThis587, int _argc581, V _a583, V _a584, V _a585, V _a586, V[] _rest582) => {

return default;
}, 0, "", true));
}
if (Truthy(again_99)) {
Call(ac_27, V.Undef);
Call(start_132, V.Undef);
} else {
Call(intro_131, V.Undef);
}
raf_122 = Call(G("requestAnimationFrame"), V.Undef, loop_133);
Set(YG_12, "_cur", NewObj(6).Put("G", G_98).Put("ctx", ctx_128).Put("inst", inst_124).Getter("score", Fn((V _self588, int _argc589, V _a591, V _a592, V _a593, V _a594, V[] _rest590) => {
if (_self588.IsNullish) _self588 = GlobalV;
return score_120;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis601, int _argc595, V _a597, V _a598, V _a599, V _a600, V[] _rest596) => {
Set(ov_109, "className", ((V)("yg-ov")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[254]), "classList", ref _ic[255]), "remove", ref _ic[256], ((V)("yg-introing")));
Call(start_132, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V);
return Fn((V _arrowThis608, int _argc602, V _a604, V _a605, V _a606, V _a607, V[] _rest603) => {
alive_118 = (false ? V.True : V.False);
Call(G("cancelAnimationFrame"), V.Undef, raf_122);
InvokeC(GetC(GetC(app_97, "root", ref _ic[257]), "classList", ref _ic[258]), "remove", ref _ic[259], ((V)("yg-introing")));
InvokeC(G("window"), "removeEventListener", ref _ic[260], ((V)("keydown")), key_136);
InvokeC(G("window"), "removeEventListener", ref _ic[261], ((V)("keyup")), key_136);
try {
if (Truthy(GetC(inst_124, "destroy", ref _ic[262]))) {
InvokeC(inst_124, "destroy", ref _ic[263]);
}
} catch (System.Exception _ex609) {
V e_610 = default;
e_610 = Caught(_ex609);

}
InvokeC(creatures_126, "forEach", ref _ic[265], Fn((V _arrowThis618, int _argc611, V c_617, V _a614, V _a615, V _a616, V[] _rest612) => {
return InvokeC(c_617, "destroy", ref _ic[264]);
}, 1, "", true));
InvokeC(GetC(GetC(app_97, "root", ref _ic[266]), "classList", ref _ic[267]), "remove", ref _ic[268], ((V)("yg-playing")));
Set(YG_12, "_cur", V.Null);
return default;
}, 0, "", true);
return default;
}, 3, "run", false);
roster_34 = Fn((V _self619, int _argc620, V _a622, V _a623, V _a624, V _a625, V[] _rest621) => {
V R_626 = default;
if (_self619.IsNullish) _self619 = GlobalV;
R_626 = GetC(G("window"), "SquishSquad", ref _ic[269]);
if (!(Truthy(R_626))) {
return Arr();
}
return InvokeC(GetC(R_626, "ROSTER", ref _ic[275]), "filter", ref _ic[276], Fn((V _arrowThis634, int _argc627, V c_633, V _a630, V _a631, V _a632, V[] _rest628) => {
return ((c_633 is var _t635 && !Truthy(_t635) ? _t635 : InvokeC(R_626, "src", ref _ic[271], GetC(c_633, "id", ref _ic[270]))) is var _t636 && !Truthy(_t636) ? _t636 : InvokeC(GetC(YG_12, "SETS", ref _ic[273]), "includes", ref _ic[274], GetC(c_633, "set", ref _ic[272])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_35 = Fn((V _self637, int _argc638, V _a640, V _a641, V _a642, V _a643, V[] _rest639) => {
V L_644 = default;
if (_self637.IsNullish) _self637 = GlobalV;
L_644 = Call(roster_34, V.Undef);
return ((InvokeC(L_644, "find", ref _ic[279], Fn((V _arrowThis652, int _argc645, V c_651, V _a648, V _a649, V _a650, V[] _rest646) => {
return (SEq(GetC(c_651, "id", ref _ic[277]), GetC(SAVE_23, "player", ref _ic[278])) ? V.True : V.False);
}, 1, "", true)) is var _t661 && Truthy(_t661) ? _t661 : InvokeC(L_644, "find", ref _ic[281], Fn((V _arrowThis660, int _argc653, V c_659, V _a656, V _a657, V _a658, V[] _rest654) => {
return (SEqS(GetC(c_659, "key", ref _ic[280]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t662 && Truthy(_t662) ? _t662 : GetIdx(L_644, 0D));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = Set(G("window"), "YardGames", (GetC(G("window"), "YardGames", ref _ic[282]) is var _t663 && Truthy(_t663) ? _t663 : NewObj(1).Put("GAMES", Arr()).V));
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
Set(YG_12, "add", Fn((V _arrowThis671, int _argc664, V g_670, V _a667, V _a668, V _a669, V[] _rest665) => {
V i_672 = default;
i_672 = InvokeC(GetC(YG_12, "GAMES", ref _ic[285]), "findIndex", ref _ic[286], Fn((V _arrowThis680, int _argc673, V x_679, V _a676, V _a677, V _a678, V[] _rest674) => {
return (SEq(GetC(x_679, "id", ref _ic[283]), GetC(g_670, "id", ref _ic[284])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_672, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic[287]), i_672, g_670);
} else {
InvokeC(GetC(YG_12, "GAMES", ref _ic[288]), "push", ref _ic[289], g_670);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic[290]))) {
InvokeC(YG_12, "_hub", ref _ic[291]);
}
return default;
}, 1, "", true));
S_13 = Fn((V _arrowThis690, int _argc681, V tag_687, V a_688, V p_689, V _a686, V[] _rest682) => {
V e_691 = default;
e_691 = InvokeC(G("document"), "createElementNS", ref _ic[292], NS_8, tag_687);
if (Truthy(a_688)) {
{
foreach (V _k692 in ForInKeys(a_688)) {
V k_693 = default;
k_693 = _k692;
if (!GetK(a_688, k_693).IsNullish) {
InvokeC(e_691, "setAttribute", ref _ic[293], k_693, GetK(a_688, k_693));
}
}
}
}
if (Truthy(p_689)) {
InvokeC(p_689, "appendChild", ref _ic[294], e_691);
}
return e_691;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis704, int _argc694, V tag_700, V a_701, V p_702, V txt_703, V[] _rest695) => {
V e_705 = default;
e_705 = InvokeC(G("document"), "createElement", ref _ic[295], tag_700);
if (Truthy(a_701)) {
{
foreach (V _k706 in ForInKeys(a_701)) {
V k_707 = default;
k_707 = _k706;
if (SEqS(k_707, "style")) {
Set(GetC(e_705, "style", ref _ic[296]), "cssText", GetK(a_701, k_707));
} else {
if (SEqS(k_707, "cls")) {
Set(e_705, "className", GetK(a_701, k_707));
} else {
if (Truthy(InvokeC(k_707, "startsWith", ref _ic[297], ((V)("on"))))) {
InvokeC(e_705, "addEventListener", ref _ic[299], InvokeC(k_707, "slice", ref _ic[298], ((V)(2D))), GetK(a_701, k_707));
} else {
InvokeC(e_705, "setAttribute", ref _ic[300], k_707, GetK(a_701, k_707));
}
}
}
}
}
}
if (!txt_703.IsNullish) {
Set(e_705, "textContent", txt_703);
}
if (Truthy(p_702)) {
InvokeC(p_702, "appendChild", ref _ic[301], e_705);
}
return e_705;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis717, int _argc708, V v_714, V a_715, V b_716, V _a713, V[] _rest709) => {
return (Lt(v_714, a_715) ? a_715 : (Gt(v_714, b_716) ? b_716 : v_714));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis727, int _argc718, V a_724, V b_725, V u_726, V _a723, V[] _rest719) => {
return Add(a_724, ((V)(((ToNum(b_725) - ToNum(a_724)) * ToNum(u_726)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis735, int _argc728, V u_734, V _a731, V _a732, V _a733, V[] _rest729) => {
u_734 = Call(cl_15, V.Undef, u_734, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_734) * ToNum(u_734)) * (3D - (2D * ToNum(u_734))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis742, int _argc736, V v_434, V _a739, V _a740, V _a741, V[] _rest737) => {
return ((V)((Round((ToNum(v_434) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis752, int _argc743, V e_749, V k_750, V v_751, V _a748, V[] _rest744) => {
if (SEq(GetC(e_749, "_c", ref _ic[302]), V.Undef)) {
Set(e_749, "_c", NewObj(0).V);
}
if (!SEq(GetK(GetC(e_749, "_c", ref _ic[303]), k_750), v_751)) {
SetK(GetC(e_749, "_c", ref _ic[304]), k_750, v_751);
InvokeC(e_749, "setAttribute", ref _ic[305], k_750, v_751);
}
return default;
}, 3, "", true);
ease_20 = NewObj(4).Put("o", Fn((V _arrowThis760, int _argc753, V u_759, V _a756, V _a757, V _a758, V[] _rest754) => {
return ((V)((1D - ((1D - ToNum(u_759)) * (1D - ToNum(u_759))))));
}, 1, "o", true)).Put("i", Fn((V _arrowThis768, int _argc761, V u_767, V _a764, V _a765, V _a766, V[] _rest762) => {
return ((V)((ToNum(u_767) * ToNum(u_767))));
}, 1, "i", true)).Put("io", Fn((V _arrowThis776, int _argc769, V u_775, V _a772, V _a773, V _a774, V[] _rest770) => {
return ((V)((LtN(u_775, 0.5) ? ((2D * ToNum(u_775)) * ToNum(u_775)) : (1D - ((2D * (1D - ToNum(u_775))) * (1D - ToNum(u_775)))))));
}, 1, "io", true)).Put("back", Fn((V _arrowThis784, int _argc777, V u_783, V _a780, V _a781, V _a782, V[] _rest778) => {
double c_785 = 0;
c_785 = 1.7;
return ((V)(((1D + ((c_785 + 1D) * Pow((ToNum(u_783) - 1D), 3D))) + (c_785 * Pow((ToNum(u_783) - 1D), 2D)))));
return default;
}, 1, "back", true)).V;
track_21 = Fn((V _arrowThis794, int _argc786, V keys_792, V t_793, V _a790, V _a791, V[] _rest787) => {
V o_795 = default;
V chs_796 = default;
o_795 = NewObj(0).V;
chs_796 = New(G("Set"));
InvokeC(keys_792, "forEach", ref _ic[308], Fn((V _arrowThis804, int _argc797, V k_803, V _a800, V _a801, V _a802, V[] _rest798) => {
return InvokeC(Object_keys(GetIdx(k_803, 1D)), "forEach", ref _ic[307], Fn((V _arrowThis812, int _argc805, V c_811, V _a808, V _a809, V _a810, V[] _rest806) => {
return InvokeC(chs_796, "add", ref _ic[306], c_811);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_796, "forEach", ref _ic[311], Fn((V _arrowThis820, int _argc813, V c_819, V _a816, V _a817, V _a818, V[] _rest814) => {
V a_821 = default;
V b_822 = default;
a_821 = V.Null;
b_822 = V.Null;
{
foreach (V _k823 in new JsIter(keys_792)) {
V k_824 = default;
k_824 = _k823;
if (GetK(GetIdx(k_824, 1D), c_819).IsNullish) {
continue;
}
if (Le(GetIdx(k_824, 0D), t_793)) {
a_821 = k_824;
} else {
b_822 = k_824;
break;
}
}
}
SetK(o_795, c_819, (!(Truthy(a_821)) ? (Truthy(b_822) ? GetK(GetIdx(b_822, 1D), c_819) : ((V)(0D))) : (!(Truthy(b_822)) ? GetK(GetIdx(a_821, 1D), c_819) : Call(lerp_16, V.Undef, GetK(GetIdx(a_821, 1D), c_819), GetK(GetIdx(b_822, 1D), c_819), InvokeC(ease_20, "io", ref _ic[310], ((V)(((ToNum(t_793) - ToNum(GetIdx(a_821, 0D))) / Max(1D, (ToNum(GetIdx(b_822, 0D)) - ToNum(GetIdx(a_821, 0D))))))))))));
return default;
}, 1, "", true));
return o_795;
return default;
}, 2, "", true);
Object_assign(YG_12, NewObj(10).Put("S", S_13).Put("D", D_14).Put("cl", cl_15).Put("lerp", lerp_16).Put("SM", SM_17).Put("r2", r2_18).Put("set", set_19).Put("ease", ease_20).Put("track", track_21).Put("TAU", ((V)(TAU_9))).V);
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = NewObj(3).Put("best", NewObj(0).V).Put("player", V.Null).Put("plays", NewObj(0).V).V;
try {
V s_825 = default;
s_825 = InvokeC(G("JSON"), "parse", ref _ic[313], (InvokeC(G("localStorage"), "getItem", ref _ic[312], LS_22) is var _t826 && Truthy(_t826) ? _t826 : ((V)("null"))));
if (Truthy((s_825 is var _t827 && !Truthy(_t827) ? _t827 : GetC(s_825, "best", ref _ic[314])))) {
SAVE_23 = Object_assign(SAVE_23, s_825);
}
} catch (System.Exception _ex828) {
V e_829 = default;
e_829 = Caught(_ex828);

}
save_24 = Fn((V _arrowThis836, int _argc830, V _a832, V _a833, V _a834, V _a835, V[] _rest831) => {
try {
InvokeC(G("localStorage"), "setItem", ref _ic[316], LS_22, InvokeC(G("JSON"), "stringify", ref _ic[315], SAVE_23));
} catch (System.Exception _ex837) {
V e_838 = default;
e_838 = Caught(_ex837);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[317], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex839) {
V e_840 = default;
e_840 = Caught(_ex839);

}
ac_27 = Fn((V _arrowThis847, int _argc841, V _a843, V _a844, V _a845, V _a846, V[] _rest842) => {
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(G("window"), "AudioContext", ref _ic[318]) is var _t848 && Truthy(_t848) ? _t848 : GetC(G("window"), "webkitAudioContext", ref _ic[319])));
}
if (SEqS(GetC(AC_25, "state", ref _ic[320]), "suspended")) {
InvokeC(AC_25, "resume", ref _ic[321]);
}
} catch (System.Exception _ex849) {
V e_850 = default;
e_850 = Caught(_ex849);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = NewObj(12).Put("pop", Fn((V _arrowThis857, int _argc851, V _a853, V _a854, V _a855, V _a856, V[] _rest852) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true)).Put("boing", Fn((V _arrowThis864, int _argc858, V _a860, V _a861, V _a862, V _a863, V[] _rest859) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true)).Put("thud", Fn((V _arrowThis871, int _argc865, V _a867, V _a868, V _a869, V _a870, V[] _rest866) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true)).Put("swish", Fn((V _arrowThis878, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true)).Put("score", Fn((V _arrowThis885, int _argc879, V _a881, V _a882, V _a883, V _a884, V[] _rest880) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true)).Put("miss", Fn((V _arrowThis892, int _argc886, V _a888, V _a889, V _a890, V _a891, V[] _rest887) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true)).Put("tick", Fn((V _arrowThis899, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true)).Put("splash", Fn((V _arrowThis906, int _argc900, V _a902, V _a903, V _a904, V _a905, V[] _rest901) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true)).Put("clang", Fn((V _arrowThis913, int _argc907, V _a909, V _a910, V _a911, V _a912, V[] _rest908) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true)).Put("whoosh", Fn((V _arrowThis920, int _argc914, V _a916, V _a917, V _a918, V _a919, V[] _rest915) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true)).Put("tap", Fn((V _arrowThis927, int _argc921, V _a923, V _a924, V _a925, V _a926, V[] _rest922) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true)).Put("win", Fn((V _arrowThis934, int _argc928, V _a930, V _a931, V _a932, V _a933, V[] _rest929) => {
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _ic[322], Fn((V _arrowThis943, int _argc935, V f_941, V i_942, V _a939, V _a940, V[] _rest936) => {
return Call(tone_28, V.Undef, f_941, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_942) * 0.1))));
}, 2, "", true));
}, 0, "win", true)).V;
Set(YG_12, "SFX", SFX_30);
Set(YG_12, "creature", Fn((V _self944, int _argc945, V layer_951, V key_952, V o_953, V _a950, V[] _rest946) => {
V host_954 = default;
V R_955 = default;
V ctrl_956 = default;
V I_957 = default;
V E_958 = default;
V c_959 = default;
if (_self944.IsNullish) _self944 = GlobalV;
o_953 = (o_953 is var _t960 && Truthy(_t960) ? _t960 : NewObj(0).V);
host_954 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-cr"))).Put("style", ((V)("position:absolute;pointer-events:none;"))).V, layer_951);
R_955 = GetC(G("window"), "RiveRig", ref _ic[323]);
ctrl_956 = V.Null;
try {
ctrl_956 = InvokeC(R_955, "mount", ref _ic[324], host_954, key_952, NewObj(1).Put("fidgets", (false ? V.True : V.False)).V);
} catch (System.Exception _ex961) {
V e_962 = default;
e_962 = Caught(_ex961);
InvokeC(G("console"), "warn", ref _ic[325], ((V)("YardGames rig")), key_952, e_962);
}
I_957 = (ctrl_956 is var _t963 && !Truthy(_t963) ? _t963 : GetC(ctrl_956, "_I", ref _ic[326]));
E_958 = NewObj(0).V;
if (Truthy(I_957)) {
Set(I_957, "ext", E_958);
Set(I_957, "fidgets", (false ? V.True : V.False));
Set(I_957, "ptr", NewObj(2).Put("x", ((V)(0D))).Put("y", ((V)(0D))).V);
}
c_959 = NewObj(22).Put("key", key_952).Put("host", host_954).Put("ctrl", ctrl_956).Put("I", I_957).Put("E", E_958).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self964, int _argc965, V x_971, V y_972, V size_973, V _a970, V[] _rest966) => {
V s_974 = default;
if (_self964.IsNullish) _self964 = GlobalV;
if (!x_971.IsNullish) {
Set(_self964, "x", x_971);
}
if (!y_972.IsNullish) {
Set(_self964, "y", y_972);
}
if (!size_973.IsNullish) {
Set(_self964, "size", size_973);
}
s_974 = GetC(_self964, "size", ref _ic[327]);
Set(GetC(host_954, "style", ref _ic[329]), "left", ((V)(JsStrBuf.Begin().N(H433((((ToNum(GetC(_self964, "x", ref _ic[328])) - (ToNum(s_974) / 2D)) / W_10) * 100D))).S("%").End())));
Set(GetC(host_954, "style", ref _ic[331]), "top", ((V)(JsStrBuf.Begin().N(H433((((ToNum(GetC(_self964, "y", ref _ic[330])) - (ToNum(s_974) * 0.93)) / H_11) * 100D))).S("%").End())));
Set(GetC(host_954, "style", ref _ic[332]), "width", ((V)(JsStrBuf.Begin().N(H433(((ToNum(s_974) / W_10) * 100D))).S("%").End())));
Set(GetC(host_954, "style", ref _ic[333]), "height", ((V)(JsStrBuf.Begin().N(H433(((ToNum(s_974) / H_11) * 100D))).S("%").End())));
return _self964;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self975, int _argc976, V deg_982, V ox_983, V oy_984, V _a981, V[] _rest977) => {
if (_self975.IsNullish) _self975 = GlobalV;
Set(_self975, "r", deg_982);
if (!ox_983.IsNullish) {
Set(_self975, "ox", ox_983);
Set(_self975, "oy", oy_984);
}
Set(GetC(host_954, "style", ref _ic[336]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self975, "ox", ref _ic[334])).S("% ").V(GetC(_self975, "oy", ref _ic[335])).S("%").End())));
Set(GetC(host_954, "style", ref _ic[337]), "transform", ((V)((Truthy(deg_982) ? JsStrBuf.Begin().S("rotate(").N(H433(ToNum(deg_982))).S("deg)").End() : ""))));
return _self975;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self985, int _argc986, V deg_992, V _a989, V _a990, V _a991, V[] _rest987) => {
if (_self985.IsNullish) _self985 = GlobalV;
if (Truthy(I_957)) {
Set(I_957, "spinOff", deg_992);
}
return _self985;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self993, int _argc994, V n_1000, V _a997, V _a998, V _a999, V[] _rest995) => {
if (_self993.IsNullish) _self993 = GlobalV;
if (Truthy(ctrl_956)) {
InvokeC(ctrl_956, "play", ref _ic[338], n_1000);
}
return _self993;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1001, int _argc1002, V p_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
if (_self1001.IsNullish) _self1001 = GlobalV;
{
foreach (V _k1009 in ForInKeys(E_958)) {
V k_1010 = default;
k_1010 = _k1009;
SetK(E_958, k_1010, ((V)(0D)));
}
}
if (Truthy(p_1008)) {
Object_assign(E_958, p_1008);
}
return _self1001;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1011, int _argc1012, V dt_1018, V w_1019, V spin_1020, V _a1017, V[] _rest1013) => {
if (_self1011.IsNullish) _self1011 = GlobalV;
if (Truthy(((GtN(w_1019, 0.01) ? V.True : V.False) is var _t1021 && !Truthy(_t1021) ? _t1021 : GetC(G("window"), "HouseWalk", ref _ic[339])))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[341]), "step", key_952, GetC(_self1011, "ws", ref _ic[340]), E_958, w_1019, dt_1018, ((V)(1D)), (spin_1020 is var _t1022 && Truthy(_t1022) ? _t1022 : ((V)(0D))));
} catch (System.Exception _ex1023) {
V e_1024 = default;
e_1024 = Caught(_ex1023);

}
}
return _self1011;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1025, int _argc1026, V z_1032, V _a1029, V _a1030, V _a1031, V[] _rest1027) => {
if (_self1025.IsNullish) _self1025 = GlobalV;
Set(_self1025, "z", z_1032);
Set(GetC(host_954, "style", ref _ic[342]), "zIndex", ((V)(Round(ToNum(z_1032)))));
return _self1025;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1033, int _argc1034, V v_1040, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
if (_self1033.IsNullish) _self1033 = GlobalV;
Set(GetC(host_954, "style", ref _ic[343]), "visibility", ((V)((Truthy(v_1040) ? "hidden" : ""))));
return _self1033;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1041, int _argc1042, V _a1044, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
if (_self1041.IsNullish) _self1041 = GlobalV;
try {
if (Truthy(ctrl_956)) {
InvokeC(ctrl_956, "destroy", ref _ic[344]);
}
} catch (System.Exception _ex1048) {
V e_1049 = default;
e_1049 = Caught(_ex1048);

}
InvokeC(host_954, "remove", ref _ic[345]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_957 is var _t1050 && !Truthy(_t1050) ? _t1050 : GetC(I_957, "shadow", ref _ic[346])) is var _t1051 && !Truthy(_t1051) ? _t1051 : (!(Truthy(GetC(o_953, "shadow", ref _ic[347]))) ? V.True : V.False)))) {
Set(GetC(GetC(I_957, "shadow", ref _ic[348]), "style", ref _ic[349]), "display", ((V)("none")));
InvokeC(GetC(I_957, "shadow", ref _ic[350]), "setAttribute", ref _ic[351], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_953, "yaw", ref _ic[352]).IsNullish) {
InvokeC(c_959, "yaw", ref _ic[354], GetC(o_953, "yaw", ref _ic[353]));
}
InvokeC(c_959, "set", ref _ic[358], (GetC(o_953, "x", ref _ic[355]) is var _t1052 && Truthy(_t1052) ? _t1052 : ((V)((W_10 / 2D)))), (GetC(o_953, "y", ref _ic[356]) is var _t1053 && Truthy(_t1053) ? _t1053 : ((V)((H_11 - 60D)))), (GetC(o_953, "size", ref _ic[357]) is var _t1054 && Truthy(_t1054) ? _t1054 : ((V)(140D))));
return c_959;
return default;
}, 3, "", false));
Set(YG_12, "cam", Fn((V _arrowThis1065, int _argc1055, V Dc_1061, V CH_1062, V HY_1063, V K_1064, V[] _rest1056) => {
return FnTup((V _arrowThis1075, int _argc1066, V x_1072, V y_1073, V z_1074, V _a1071, V[] _rest1067) => {
double s_1076 = 0;
s_1076 = (ToNum(Dc_1061) / ToNum(Add(Dc_1061, z_1074)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1072) * s_1076) * ToNum(K_1064))))), Add(HY_1063, ((V)((((ToNum(CH_1062) - ToNum(y_1073)) * s_1076) * ToNum(K_1064))))), ((V)((s_1076 * ToNum(K_1064)))));
return default;
}, 3, "", true);
}, 4, "", true));
Set(YG_12, "shadow", Fn((V _arrowThis1088, int _argc1077, V p_1083, V x_1084, V y_1085, V rx_1086, V[] _rest1078) => {
V op_1087 = default;
op_1087 = (_argc1077 > 4 ? _rest1078[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", x_1084).Put("cy", y_1085).Put("rx", rx_1086).Put("ry", ((V)((ToNum(rx_1086) * 0.22)))).Put("fill", ((V)("#3a2a55"))).Put("opacity", (op_1087.IsNullish ? ((V)(0.18)) : op_1087)).V, p_1083);
}, 5, "", true));
Set(YG_12, "yard", Fn((V _self1089, int _argc1090, V p_1096, V o_1097, V _a1094, V _a1095, V[] _rest1091) => {
V hz_1098 = default;
double kw_1099 = 0;
double sd_1100 = 0;
V rnd_1101 = default;
V tg_1102 = default;
if (_self1089.IsNullish) _self1089 = GlobalV;
o_1097 = (o_1097 is var _t1103 && Truthy(_t1103) ? _t1103 : NewObj(0).V);
hz_1098 = (GetC(o_1097, "hz", ref _ic[359]) is var _t1104 && Truthy(_t1104) ? _t1104 : ((V)(250D)));
if (!SEq(GetC(o_1097, "sky", ref _ic[360]), (false ? V.True : V.False))) {
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", ((V)((W_10 + 40D)))).Put("height", Add(hz_1098, ((V)(40D)))).Put("fill", ((V)("url(#ygSky)"))).V, p_1096);
}
kw_1099 = (W_10 / 360D);
if (!SEq(GetC(o_1097, "sky", ref _ic[361]), (false ? V.True : V.False))) {
InvokeC(((kw_1099 > 1.5) ? Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))), Arr(((V)(470D)), ((V)(60D)), ((V)(0.9))), Arr(((V)(610D)), ((V)(110D)), ((V)(0.6))), Arr(((V)(730D)), ((V)(40D)), ((V)(0.75)))) : Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))))), "forEach", ref _ic[363], Fn((V _arrowThis1118, int _argc1105, V _a1107, V _a1108, V _a1109, V _a1110, V[] _rest1106) => {
V g_1119 = default;
V x_1113 = default;
V y_1115 = default;
V k_1117 = default;
{ V _t1111 = ListOf(_a1107);
{ V _t1112 = GetIdx(_t1111, 0D);
x_1113 = _t1112; }
{ V _t1114 = GetIdx(_t1111, 1D);
y_1115 = _t1114; }
{ V _t1116 = GetIdx(_t1111, 2D);
k_1117 = _t1116; }
}
g_1119 = Call(S_13, V.Undef, ((V)("g")), NewObj(2).Put("opacity", ((V)(0.92))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1113).S(" ").N(((ToNum(y_1115) * ToNum(hz_1098)) / 250D)).S(") scale(").V(k_1117).S(")").End()))).V, p_1096);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _ic[362], Fn((V _arrowThis1133, int _argc1120, V _a1122, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
V a_1128 = default;
V b_1130 = default;
V r_1132 = default;
{ V _t1126 = ListOf(_a1122);
{ V _t1127 = GetIdx(_t1126, 0D);
a_1128 = _t1127; }
{ V _t1129 = GetIdx(_t1126, 1D);
b_1130 = _t1129; }
{ V _t1131 = GetIdx(_t1126, 2D);
r_1132 = _t1131; }
}
return Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_1128).Put("cy", b_1130).Put("r", r_1132).Put("fill", ((V)("#ffffff"))).V, g_1119);
}, 1, "", true));
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1097, "trees", ref _ic[364]), (false ? V.True : V.False))) {
InvokeC(((kw_1099 > 1.5) ? Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(120D)), ((V)(0.75))), Arr(((V)(250D)), ((V)(1.05))), Arr(((V)(520D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(690D)), ((V)(0.7))), Arr(((V)(762D)), ((V)(0.95)))) : Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(342D)), ((V)(1.1))), Arr(((V)(300D)), ((V)(0.7))))), "forEach", ref _ic[366], Fn((V _arrowThis1145, int _argc1134, V _a1136, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
V g_1146 = default;
V x_1142 = default;
V k_1144 = default;
{ V _t1140 = ListOf(_a1136);
{ V _t1141 = GetIdx(_t1140, 0D);
x_1142 = _t1141; }
{ V _t1143 = GetIdx(_t1140, 1D);
k_1144 = _t1143; }
}
g_1146 = Call(S_13, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1142).S(" ").N((ToNum(hz_1098) - 6D)).S(") scale(").V(k_1144).S(")").End()))).V, p_1096);
Call(S_13, V.Undef, ((V)("rect")), NewObj(6).Put("x", ((V)((-4D)))).Put("y", ((V)((-34D)))).Put("width", ((V)(8D))).Put("height", ((V)(36D))).Put("rx", ((V)(3D))).Put("fill", ((V)("#8a5a34"))).V, g_1146);
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-44D))), ((V)(18D))), Arr(((V)(12D)), ((V)((-46D))), ((V)(20D))), Arr(((V)(0D)), ((V)((-62D))), ((V)(22D))), Arr(((V)((-4D))), ((V)((-40D))), ((V)(16D)))), "forEach", ref _ic[365], Fn((V _arrowThis1160, int _argc1147, V _a1149, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
V a_1155 = default;
V b_1157 = default;
V r_1159 = default;
{ V _t1153 = ListOf(_a1149);
{ V _t1154 = GetIdx(_t1153, 0D);
a_1155 = _t1154; }
{ V _t1156 = GetIdx(_t1153, 1D);
b_1157 = _t1156; }
{ V _t1158 = GetIdx(_t1153, 2D);
r_1159 = _t1158; }
}
return Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_1155).Put("cy", b_1157).Put("r", r_1159).Put("fill", ((V)("#57a854"))).V, g_1146);
}, 1, "", true));
Call(S_13, V.Undef, ((V)("circle")), NewObj(5).Put("cx", ((V)((-6D)))).Put("cy", ((V)((-66D)))).Put("r", ((V)(9D))).Put("fill", ((V)("#7cc46a"))).Put("opacity", ((V)(0.8))).V, g_1146);
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1097, "fence", ref _ic[367]), (false ? V.True : V.False))) {
double fy_1161 = 0;
V g_1162 = default;
fy_1161 = (ToNum(hz_1098) - 34D);
g_1162 = Call(S_13, V.Undef, ((V)("g")), NewObj(0).V, p_1096);
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((fy_1161 + 10D)))).Put("width", ((V)((W_10 + 20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_1162);
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((fy_1161 + 26D)))).Put("width", ((V)((W_10 + 20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_1162);
{
double x_1163 = 0;
x_1163 = (-6D);
while (true) {
if (!((x_1163 < (W_10 + 10D)))) break;
Call(S_13, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").N(x_1163).S(" ").N((fy_1161 + 38D)).S("V").N((fy_1161 + 6D)).S("L").N((x_1163 + 6D)).S(" ").N(fy_1161).S("L").N((x_1163 + 12D)).S(" ").N((fy_1161 + 6D)).S("V").N((fy_1161 + 38D)).S("Z").End()))).Put("fill", ((V)("#fff8ee"))).Put("stroke", ((V)("#e2cfb8"))).Put("stroke-width", ((V)(1D))).V, g_1162);
x_1163 = (x_1163 + 18D);
}
}
}
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", hz_1098).Put("width", ((V)((W_10 + 40D)))).Put("height", ((V)(((H_11 - ToNum(hz_1098)) + 20D)))).Put("fill", ((V)("url(#ygGrass)"))).V, p_1096);
sd_1100 = 7D;
rnd_1101 = Fn((V _arrowThis1171, int _argc1165, V _a1167, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
return ((V)(((sd_1100 = (((sd_1100 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
tg_1102 = Call(S_13, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0.55))).V, p_1096);
{
double i_1172 = 0;
i_1172 = 0D;
while (true) {
if (!((i_1172 < Round((46D * kw_1099))))) break;
double x_1174 = 0;
V y_1175 = default;
double k_1176 = 0;
x_1174 = (ToNum(Call(rnd_1101, V.Undef)) * W_10);
y_1175 = Add(Add(hz_1098, ((V)(8D))), ((V)((ToNum(Call(rnd_1101, V.Undef)) * ((H_11 - ToNum(hz_1098)) - 10D)))));
k_1176 = (0.6 + (((ToNum(y_1175) - ToNum(hz_1098)) / (H_11 - ToNum(hz_1098))) * 0.9));
Call(S_13, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").N(H433((x_1174 - (3D * k_1176)))).S(" ").N(H433(ToNum(y_1175))).S("q").N(H433((1D * k_1176))).S(" ").N(H433(((-6D) * k_1176))).S(" ").N(H433((2D * k_1176))).S(" ").N(H433(((-8D) * k_1176))).S("q").N(H433((0.5 * k_1176))).S(" ").N(H433((5D * k_1176))).S(" ").N(H433((1.6 * k_1176))).S(" ").N(H433((8D * k_1176))).S("q").N(H433((1D * k_1176))).S(" ").N(H433(((-5D) * k_1176))).S(" ").N(H433((3D * k_1176))).S(" ").N(H433(((-7D) * k_1176))).S("q").N(H433(((-0.6) * k_1176))).S(" ").N(H433((5D * k_1176))).S(" ").N(H433((0.4 * k_1176))).S(" ").N(H433((7D * k_1176))).S("Z").End()))).Put("fill", ((V)("#4f9a3e"))).V, tg_1102);
i_1172++;
}
}
if (!SEq(GetC(o_1097, "flowers", ref _ic[368]), (false ? V.True : V.False))) {
{
double i_1177 = 0;
i_1177 = 0D;
while (true) {
if (!((i_1177 < Round((9D * kw_1099))))) break;
double x_1179 = 0;
V y_1180 = default;
double k_1181 = 0;
V c_1182 = default;
x_1179 = (ToNum(Call(rnd_1101, V.Undef)) * W_10);
y_1180 = Add(Add(hz_1098, ((V)(14D))), ((V)((ToNum(Call(rnd_1101, V.Undef)) * ((H_11 - ToNum(hz_1098)) - 30D)))));
k_1181 = (0.7 + (((ToNum(y_1180) - ToNum(hz_1098)) / (H_11 - ToNum(hz_1098))) * 0.8));
c_1182 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1177 % 4D));
{
double j_1183 = 0;
j_1183 = 0D;
while (true) {
if (!((j_1183 < 5D))) break;
Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(H433((x_1179 + ((FdLibm.Cos((j_1183 * 1.2566)) * 2.6) * k_1181)))))).Put("cy", ((V)(H433(ToNum(Add(y_1180, ((V)(((FdLibm.Sin((j_1183 * 1.2566)) * 2.6) * k_1181))))))))).Put("r", ((V)(H433((1.9 * k_1181))))).Put("fill", c_1182).V, p_1096);
j_1183++;
}
}
Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(H433(x_1179)))).Put("cy", ((V)(H433(ToNum(y_1180))))).Put("r", ((V)(H433((1.3 * k_1181))))).Put("fill", ((V)("#ffb84a"))).V, p_1096);
i_1177++;
}
}
}
return default;
}, 2, "", false));
Call(Fn((V _self1185, int _argc1186, V _a1188, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
V st_1192 = default;
if (_self1185.IsNullish) _self1185 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[369], ((V)("yg-land-css"))))) {
return default;
}
st_1192 = InvokeC(G("document"), "createElement", ref _ic[370], ((V)("style")));
Set(st_1192, "id", ((V)("yg-land-css")));
Set(st_1192, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")));
InvokeC(GetC(G("document"), "head", ref _ic[371]), "appendChild", ref _ic[372], st_1192);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1193, int _argc1194, V _a1196, V _a1197, V _a1198, V _a1199, V[] _rest1195) => {
V st_1200 = default;
if (_self1193.IsNullish) _self1193 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[373], ((V)("yg-v2-css"))))) {
return default;
}
st_1200 = InvokeC(G("document"), "createElement", ref _ic[374], ((V)("style")));
Set(st_1200, "id", ((V)("yg-v2-css")));
Set(st_1200, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())));
InvokeC(GetC(G("document"), "head", ref _ic[375]), "appendChild", ref _ic[376], st_1200);
return default;
}, 0, "css", false), V.Undef);
pid_32 = 0D;
Set(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))));
thumb_36 = Fn((V _arrowThis1208, int _argc1201, V c_1207, V _a1204, V _a1205, V _a1206, V[] _rest1202) => {
V R_1209 = default;
V s_1210 = default;
R_1209 = GetC(G("window"), "SquishSquad", ref _ic[377]);
s_1210 = InvokeC(R_1209, "src", ref _ic[379], GetC(c_1207, "id", ref _ic[378]));
return ((GetC(G("window"), "SQ_THUMBS", ref _ic[380]) is var _t1211 && !Truthy(_t1211) ? _t1211 : GetK(GetC(G("window"), "SQ_THUMBS", ref _ic[381]), s_1210)) is var _t1212 && Truthy(_t1212) ? _t1212 : s_1210);
return default;
}, 1, "", true);
Set(YG_12, "mount", Fn((V _self1213, int _argc1214, V el_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
V root_1221 = default;
V app_1222 = default;
V stop_1223 = default;
V hubC_1224 = default;
V frame_1225 = default;
V hubEl_1226 = default;
V drawHub_1227 = default;
if (_self1213.IsNullish) _self1213 = GlobalV;
drawHub_1227 = Fn((V _self1228, int _argc1229, V _a1231, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
V pc_1235 = default;
V head_1236 = default;
V mute_1237 = default;
V me_1238 = default;
V meSt_1239 = default;
V meTx_1240 = default;
V strip_1241 = default;
V grid_1242 = default;
if (_self1228.IsNullish) _self1228 = GlobalV;
if (Truthy(hubC_1224)) {
InvokeC(hubC_1224, "destroy", ref _ic[382]);
hubC_1224 = V.Null;
}
Set(hubEl_1226, "innerHTML", ((V)("")));
pc_1235 = Call(playerC_35, V.Undef);
head_1236 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hhead"))).V, hubEl_1226);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-htitle"))).V, head_1236, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hsub"))).V, head_1236, ((V)("Play with the games in your backyard")));
mute_1237 = Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-mute"))).Put("aria-label", ((V)("Sound on or off"))).Put("onclick", Fn((V _arrowThis1249, int _argc1243, V _a1245, V _a1246, V _a1247, V _a1248, V[] _rest1244) => {
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(G("localStorage"), "setItem", ref _ic[383], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1250) {
V e_1251 = default;
e_1251 = Caught(_ex1250);

}
Set(mute_1237, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
return default;
}, 0, "onclick", true)).V, head_1236, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1238 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me"))).V, hubEl_1226);
meSt_1239 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-st"))).V, me_1238);
meTx_1240 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-tx"))).V, me_1238);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-k"))).V, meTx_1240, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-n"))).V, meTx_1240, (Truthy(pc_1235) ? GetC(pc_1235, "name", ref _ic[384]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-h"))).V, meTx_1240, ((V)("Pick anyone below")));
if (Truthy(pc_1235)) {
hubC_1224 = InvokeC(YG_12, "creature", ref _ic[386], meSt_1239, GetC(pc_1235, "key", ref _ic[385]), NewObj(4).Put("x", ((V)((W_10 / 2D)))).Put("y", ((V)((H_11 * 0.92)))).Put("size", ((V)((H_11 * 0.95)))).Put("shadow", ((V)(1D))).V);
OpSet(GetC(GetC(hubC_1224, "host", ref _ic[387]), "style", ref _ic[388]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")));
InvokeC(hubC_1224, "play", ref _ic[389], ((V)("happy")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1266, int _argc1260, V _a1262, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
return (hubC_1224 is var _t1267 && !Truthy(_t1267) ? _t1267 : InvokeC(hubC_1224, "play", ref _ic[391], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1241 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-strip"))).Put("role", ((V)("list"))).V, hubEl_1226);
InvokeC(Call(roster_34, V.Undef), "forEach", ref _ic[398], Fn((V _arrowThis1275, int _argc1268, V c_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
V b_1276 = default;
b_1276 = Call(D_14, V.Undef, ((V)("button")), NewObj(5).Put("cls", ((V)(string.Concat("yg-pick", (Truthy((pc_1235 is var _t1277 && !Truthy(_t1277) ? _t1277 : (SEq(GetC(c_1274, "id", ref _ic[392]), GetC(pc_1235, "id", ref _ic[393])) ? V.True : V.False))) ? " on" : ""))))).Put("aria-label", GetC(c_1274, "name", ref _ic[394])).Put("title", GetC(c_1274, "name", ref _ic[395])).Put("role", ((V)("listitem"))).Put("onclick", Fn((V _arrowThis1284, int _argc1278, V _a1280, V _a1281, V _a1282, V _a1283, V[] _rest1279) => {
Set(SAVE_23, "player", GetC(c_1274, "id", ref _ic[396]));
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _ic[397]);
Call(drawHub_1227, V.Undef);
return default;
}, 0, "onclick", true)).V, strip_1241);
Call(D_14, V.Undef, ((V)("img")), NewObj(3).Put("src", Call(thumb_36, V.Undef, c_1274)).Put("alt", ((V)(""))).Put("loading", ((V)("lazy"))).V, b_1276);
return default;
}, 1, "", true));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1299, int _argc1293, V _a1295, V _a1296, V _a1297, V _a1298, V[] _rest1294) => {
V on_1292 = default;
on_1292 = InvokeC(strip_1241, "querySelector", ref _ic[403], ((V)(".on")));
if (Truthy(on_1292)) {
Set(strip_1241, "scrollLeft", ((V)(((ToNum(GetC(on_1292, "offsetLeft", ref _ic[404])) - (ToNum(GetC(strip_1241, "clientWidth", ref _ic[405])) / 2D)) + (ToNum(GetC(on_1292, "offsetWidth", ref _ic[406])) / 2D)))));
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1242 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-grid"))).V, hubEl_1226);
InvokeC(GetC(YG_12, "GAMES", ref _ic[422]), "forEach", ref _ic[423], Fn((V _arrowThis1307, int _argc1300, V G_1306, V _a1303, V _a1304, V _a1305, V[] _rest1301) => {
V b_1308 = default;
V ic_1309 = default;
b_1308 = Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-gcard"))).Put("style", ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1306, "color", ref _ic[407]) is var _t1310 && Truthy(_t1310) ? _t1310 : ((V)("#ff8a3d")))).End()))).Put("onclick", Fn((V _arrowThis1317, int _argc1311, V _a1313, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
InvokeC(SFX_30, "pop", ref _ic[408]);
InvokeC(app_1222, "play", ref _ic[409], G_1306);
return default;
}, 0, "onclick", true)).V, grid_1242);
ic_1309 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gic"))).V, b_1308);
Set(ic_1309, "innerHTML", (GetC(G_1306, "icon", ref _ic[410]) is var _t1318 && Truthy(_t1318) ? _t1318 : ((V)(""))));
if (Truthy((GetC(ic_1309, "firstChild", ref _ic[411]) is var _t1319 && !Truthy(_t1319) ? _t1319 : GetC(GetC(ic_1309, "firstChild", ref _ic[412]), "setAttribute", ref _ic[413])))) {
InvokeC(GetC(ic_1309, "firstChild", ref _ic[414]), "setAttribute", ref _ic[415], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gname"))).V, b_1308, GetC(G_1306, "name", ref _ic[416]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gitem"))).V, b_1308, GetC(G_1306, "item", ref _ic[417]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gbest"))).V, b_1308, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic[420]), GetC(G_1306, "id", ref _ic[421]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic[418]), GetC(G_1306, "id", ref _ic[419]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-foot"))).V, hubEl_1226, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
Set(el_1220, "innerHTML", ((V)("")));
root_1221 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-root"))).V, el_1220);
app_1222 = NewObj(1).Put("root", root_1221).V;
stop_1223 = V.Null;
hubC_1224 = V.Null;
frame_1225 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-frame"))).V, root_1221);
Set(app_1222, "frame", frame_1225);
Set(app_1222, "stage", Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-stage"))).V, frame_1225));
hubEl_1226 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hubwrap"))).V, frame_1225);
Set(app_1222, "hub", Fn((V _arrowThis1326, int _argc1320, V _a1322, V _a1323, V _a1324, V _a1325, V[] _rest1321) => {
if (Truthy(stop_1223)) {
Call(stop_1223, V.Undef);
stop_1223 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
InvokeC(GetC(frame_1225, "classList", ref _ic[424]), "remove", ref _ic[425], ((V)("yg-port")));
Set(GetC(app_1222, "stage", ref _ic[426]), "innerHTML", ((V)("")));
Set(GetC(GetC(app_1222, "stage", ref _ic[427]), "style", ref _ic[428]), "display", ((V)("none")));
Set(GetC(hubEl_1226, "style", ref _ic[429]), "display", ((V)("")));
Call(drawHub_1227, V.Undef);
return default;
}, 0, "", true));
Set(app_1222, "play", Fn((V _arrowThis1335, int _argc1327, V G_1333, V again_1334, V _a1331, V _a1332, V[] _rest1328) => {
if (Truthy(stop_1223)) {
Call(stop_1223, V.Undef);
stop_1223 = V.Null;
}
if (Truthy(hubC_1224)) {
InvokeC(hubC_1224, "destroy", ref _ic[430]);
hubC_1224 = V.Null;
}
InvokeC(GetC(frame_1225, "classList", ref _ic[432]), "toggle", ref _ic[433], ((V)("yg-port")), (!(Truthy(GetC(G_1333, "land", ref _ic[431]))) ? V.True : V.False));
Set(GetC(hubEl_1226, "style", ref _ic[434]), "display", ((V)("none")));
Set(GetC(GetC(app_1222, "stage", ref _ic[435]), "style", ref _ic[436]), "display", ((V)("")));
stop_1223 = Call(run_33, V.Undef, app_1222, G_1333, again_1334);
return default;
}, 2, "", true));
Set(YG_12, "_hub", Fn((V _arrowThis1342, int _argc1336, V _a1338, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
if (!(Truthy(stop_1223))) {
Call(drawHub_1227, V.Undef);
}
return default;
}, 0, "", true));
Set(YG_12, "_app", app_1222);
InvokeC(app_1222, "hub", ref _ic[437]);
return app_1222;
return default;
}, 1, "", false));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
