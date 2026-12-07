// yard-games.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yard_games_js
    {

        // r2 (yard-games.js:22), called directly
        static double H432(double v_433) { return (Round((v_433 * 100D)) / 100D); }
        static readonly IC[] _ic = new IC[443];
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
run_33 = Fn((V _self90, int _argc91, V app_97, V G_98, V _a95, V _a96, V[] _rest92) => {
V R_99 = default;
V pl_100 = default;
V stageWrap_101 = default;
V now0_102 = default;
V bg_103 = default;
V crL_104 = default;
V fg_105 = default;
V hud_106 = default;
V inp_107 = default;
V ov_108 = default;
V top_109 = default;
V back_110 = default;
V ttl_111 = default;
V pills_112 = default;
V scP_113 = default;
V tmP_114 = default;
V hint_115 = default;
V toastL_116 = default;
V alive_117 = default;
V playing_118 = default;
V score_119 = default;
V left_120 = default;
V raf_121 = default;
V last_122 = default;
V inst_123 = default;
V parts_124 = default;
V creatures_125 = default;
V ended_126 = default;
V ctx_127 = default;
V results_128 = default;
V opts_129 = default;
V intro_130 = default;
V start_131 = default;
V loop_132 = default;
V pt_133 = default;
V up_134 = default;
V key_135 = default;
if (_self90.IsNullish) _self90 = GlobalV;
results_128 = Fn((V _self136, int _argc137, V extra_143, V _a140, V _a141, V _a142, V[] _rest138) => {
V best_144 = default;
V nb_145 = default;
V st_146 = default;
V card_147 = default;
V row_148 = default;
if (_self136.IsNullish) _self136 = GlobalV;
if (!(Truthy(alive_117))) {
return default;
}
best_144 = (GetK(GetC(SAVE_23, "best", ref _ic[34]), GetC(G_98, "id", ref _ic[35])) is var _t149 && Truthy(_t149) ? _t149 : ((V)(0D)));
nb_145 = (Gt(score_119, best_144) ? V.True : V.False);
if (Truthy(nb_145)) {
SetK(GetC(SAVE_23, "best", ref _ic[36]), GetC(G_98, "id", ref _ic[37]), score_119);
}
SetK(GetC(SAVE_23, "plays", ref _ic[40]), GetC(G_98, "id", ref _ic[41]), Add((GetK(GetC(SAVE_23, "plays", ref _ic[38]), GetC(G_98, "id", ref _ic[39])) is var _t150 && Truthy(_t150) ? _t150 : ((V)(0D))), ((V)(1D))));
Call(save_24, V.Undef);
st_146 = (Truthy(GetC(G_98, "stars", ref _ic[45])) ? GetC(InvokeC(GetC(G_98, "stars", ref _ic[42]), "filter", ref _ic[43], Fn((V _arrowThis158, int _argc151, V v_157, V _a154, V _a155, V _a156, V[] _rest152) => {
return (Ge(score_119, v_157) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[44]) : ((V)(0D)));
if (Truthy((nb_145 is var _t159 && Truthy(_t159) ? _t159 : (GeN(st_146, 2D) ? V.True : V.False)))) {
InvokeC(SFX_30, "win", ref _ic[46]);
}
Set(ov_108, "innerHTML", ((V)("")));
Set(ov_108, "className", ((V)("yg-ov yg-show")));
card_147 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card yg-res"))).V, ov_108);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-t"))).V, card_147, (GetC(extra_143, "title", ref _ic[47]) is var _t160 && Truthy(_t160) ? _t160 : ((V)((GeN(st_146, 3D) ? "Amazing!" : (SEqN(st_146, 2D) ? "Great job!" : (SEqN(st_146, 1D) ? "Nice!" : "Good try!")))))));
if (Truthy(GetC(G_98, "stars", ref _ic[48]))) {
V sr_161 = default;
sr_161 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-stars"))).V, card_147);
{
double i_162 = 0;
i_162 = 0D;
while (true) {
if (!((i_162 < 3D))) break;
Call(D_14, V.Undef, ((V)("span")), NewObj(2).Put("cls", ((V)(string.Concat("yg-star", (Lt(((V)(i_162)), st_146) ? " on" : ""))))).Put("style", ((V)(JsStrBuf.Begin().S("animation-delay:").N(((i_162 * 0.15) + 0.1)).S("s").End()))).V, sr_161, ((V)("\u2605")));
i_162++;
}
}
}
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-score"))).V, card_147, ((V)(ToStrS(score_119))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-sub"))).V, card_147, ((V)(string.Concat((Truthy(GetC(extra_143, "sub", ref _ic[50])) ? JsStrBuf.Begin().V(GetC(extra_143, "sub", ref _ic[49])).S(" \u00b7 ").End() : ""), (Truthy(nb_145) ? "New best!" : JsStrBuf.Begin().S("Best ").V(best_144).End())))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-res-coins"))).V, card_147, ((V)(JsStrBuf.Begin().S("+").N(Max(1D, Round((ToNum(score_119) * ToNum((GetC(G_98, "coinK", ref _ic[51]) is var _t164 && Truthy(_t164) ? _t164 : ((V)(1D)))))))).S(" coins (preview)").End())));
row_148 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-row"))).V, card_147);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-ghost"))).Put("onclick", Fn((V _arrowThis171, int _argc165, V _a167, V _a168, V _a169, V _a170, V[] _rest166) => {
return InvokeC(app_97, "hub", ref _ic[52]);
}, 0, "onclick", true)).V, row_148, ((V)((Truthy(GetC(G("window"), "SquishApp", ref _ic[53])) ? "Yard games" : "Yard"))));
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn"))).Put("onclick", Fn((V _arrowThis178, int _argc172, V _a174, V _a175, V _a176, V _a177, V[] _rest173) => {
return InvokeC(app_97, "play", ref _ic[54], G_98);
}, 0, "onclick", true)).V, row_148, ((V)("Play again")));
if (Truthy((GetC(G("window"), "SquishApp", ref _ic[55]) is var _t179 && !Truthy(_t179) ? _t179 : GetC(GetC(G("window"), "SquishApp", ref _ic[56]), "yardPopup", ref _ic[57])))) {
try {
InvokeC(GetC(G("window"), "SquishApp", ref _ic[58]), "yardPopup", ref _ic[59], card_147, ((V)("result")), st_146);
} catch (System.Exception _ex180) {
V e_181 = default;
e_181 = Caught(_ex180);
InvokeC(G("console"), "warn", ref _ic[60], ((V)("[yard popup]")), e_181);
}
}
if (Truthy((inst_123 is var _t182 && !Truthy(_t182) ? _t182 : GetC(inst_123, "celebrate", ref _ic[61])))) {
try {
InvokeC(inst_123, "celebrate", ref _ic[62], st_146);
} catch (System.Exception _ex183) {
V e_184 = default;
e_184 = Caught(_ex183);

}
}
return default;
}, 1, "results", false);
opts_129 = Fn((V _self185, int _argc186, V card_192, V _a189, V _a190, V _a191, V[] _rest187) => {
V op_193 = default;
if (_self185.IsNullish) _self185 = GlobalV;
if (!(Truthy(GetC(G_98, "options", ref _ic[63])))) {
return default;
}
op_193 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-opts"))).V, card_192);
InvokeC(GetC(G_98, "options", ref _ic[79]), "forEach", ref _ic[80], Fn((V _arrowThis201, int _argc194, V o2_200, V _a197, V _a198, V _a199, V[] _rest195) => {
V b_202 = default;
b_202 = Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)(string.Concat("yg-opt", ((SEq(GetC(G_98, "_opt", ref _ic[64]), GetC(o2_200, "id", ref _ic[65])) || (!(Truthy(GetC(G_98, "_opt", ref _ic[66]))) && SEq(o2_200, GetIdx(GetC(G_98, "options", ref _ic[67]), 0D)))) ? " on" : ""))))).Put("onclick", Fn((V _arrowThis209, int _argc203, V _a205, V _a206, V _a207, V _a208, V[] _rest204) => {
Set(G_98, "_opt", GetC(o2_200, "id", ref _ic[68]));
InvokeC(new ArrBuilder().Spread(GetC(op_193, "children", ref _ic[71])).V, "forEach", ref _ic[72], Fn((V _arrowThis217, int _argc210, V x_216, V _a213, V _a214, V _a215, V[] _rest211) => {
return InvokeC(GetC(x_216, "classList", ref _ic[69]), "remove", ref _ic[70], ((V)("on")));
}, 1, "", true));
InvokeC(GetC(b_202, "classList", ref _ic[73]), "add", ref _ic[74], ((V)("on")));
if (Truthy((inst_123 is var _t218 && !Truthy(_t218) ? _t218 : GetC(inst_123, "option", ref _ic[75])))) {
InvokeC(inst_123, "option", ref _ic[77], GetC(o2_200, "id", ref _ic[76]));
}
return default;
}, 0, "onclick", true)).V, op_193, GetC(o2_200, "label", ref _ic[78]));
return default;
}, 1, "", true));
return default;
}, 1, "opts", false);
intro_130 = Fn((V _self219, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
V PO_226 = default;
V art_227 = default;
V card_228 = default;
V ic_229 = default;
V ul_230 = default;
if (_self219.IsNullish) _self219 = GlobalV;
Set(ov_108, "innerHTML", ((V)("")));
PO_226 = (GetC(YG_12, "POSTER", ref _ic[81]) is var _t231 && !Truthy(_t231) ? _t231 : GetK(GetC(YG_12, "POSTER", ref _ic[82]), GetC(G_98, "id", ref _ic[83])));
art_227 = ((V)(""));
if (Truthy(PO_226)) {
try {
art_227 = Call(PO_226, V.Undef, ((V)(JsStrBuf.Begin().S("ygp").N(++pid_32).S("_").End())), NewObj(2).Put("src", Call(thumb_36, V.Undef, pl_100)).Put("name", GetC(pl_100, "name", ref _ic[84])).V);
} catch (System.Exception _ex232) {
V e_233 = default;
e_233 = Caught(_ex232);
InvokeC(G("console"), "warn", ref _ic[86], ((V)("YardGames poster")), GetC(G_98, "id", ref _ic[85]), e_233);
}
}
if (Truthy(art_227)) {
V artEl_234 = default;
V sh_235 = default;
V ul_236 = default;
Set(ov_108, "className", ((V)("yg-ov yg-show yg-intro")));
InvokeC(GetC(ov_108, "style", ref _ic[88]), "setProperty", ref _ic[89], ((V)("--gc")), (GetC(G_98, "color", ref _ic[87]) is var _t237 && Truthy(_t237) ? _t237 : ((V)("#ff8a3d"))));
InvokeC(GetC(GetC(app_97, "root", ref _ic[90]), "classList", ref _ic[91]), "add", ref _ic[92], ((V)("yg-introing")));
artEl_234 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-iart"))).V, ov_108);
Set(artEl_234, "innerHTML", art_227);
if (Truthy(GetC(YG_12, "posterRig", ref _ic[93]))) {
try {
InvokeC(YG_12, "posterRig", ref _ic[96], artEl_234, GetC(pl_100, "key", ref _ic[94]), NewObj(1).Put("opp", (inst_123 is var _t238 && !Truthy(_t238) ? _t238 : GetC(inst_123, "oppKey", ref _ic[95]))).V);
} catch (System.Exception _ex239) {
V e_240 = default;
e_240 = Caught(_ex239);
InvokeC(G("console"), "warn", ref _ic[97], ((V)("YardGames poster rig")), e_240);
}
}
Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-iback"))).Put("aria-label", ((V)("Back to the yard"))).Put("onclick", Fn((V _arrowThis247, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
return InvokeC(app_97, "hub", ref _ic[98]);
}, 0, "onclick", true)).V, ov_108, ((V)("\u2039")));
sh_235 = Call(D_14, V.Undef, ((V)("div")), NewObj(3).Put("cls", ((V)("yg-isheet"))).Put("role", ((V)("dialog"))).Put("aria-label", GetC(G_98, "name", ref _ic[99])).V, ov_108);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ihead"))).V, sh_235, ((V)("How to play")));
ul_236 = Call(D_14, V.Undef, ((V)("ul")), NewObj(1).Put("cls", ((V)("yg-how"))).V, sh_235);
InvokeC((GetC(G_98, "how", ref _ic[100]) is var _t256 && Truthy(_t256) ? _t256 : Arr()), "forEach", ref _ic[101], Fn((V _arrowThis255, int _argc248, V t_254, V _a251, V _a252, V _a253, V[] _rest249) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_236, t_254);
}, 1, "", true));
Call(opts_129, V.Undef, sh_235);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-go"))).Put("onclick", Fn((V _arrowThis263, int _argc257, V _a259, V _a260, V _a261, V _a262, V[] _rest258) => {
Call(ac_27, V.Undef);
Set(ov_108, "className", ((V)("yg-ov")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[102]), "classList", ref _ic[103]), "remove", ref _ic[104], ((V)("yg-introing")));
Call(start_131, V.Undef);
return default;
}, 0, "onclick", true)).V, sh_235, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-best"))).V, sh_235, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic[107]), GetC(G_98, "id", ref _ic[108]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic[105]), GetC(G_98, "id", ref _ic[106]))).End() : "No best yet"))));
if (Truthy((GetC(G("window"), "SquishApp", ref _ic[109]) is var _t264 && !Truthy(_t264) ? _t264 : GetC(GetC(G("window"), "SquishApp", ref _ic[110]), "yardPopup", ref _ic[111])))) {
try {
InvokeC(GetC(G("window"), "SquishApp", ref _ic[112]), "yardPopup", ref _ic[113], sh_235, ((V)("intro")));
} catch (System.Exception _ex265) {
V e_266 = default;
e_266 = Caught(_ex265);
InvokeC(G("console"), "warn", ref _ic[114], ((V)("[yard popup]")), e_266);
}
}
return default;
}
Set(ov_108, "className", ((V)("yg-ov yg-show")));
card_228 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card"))).V, ov_108);
ic_229 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ic"))).V, card_228);
Set(ic_229, "innerHTML", (GetC(G_98, "icon", ref _ic[115]) is var _t267 && Truthy(_t267) ? _t267 : ((V)(""))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card-t"))).V, card_228, GetC(G_98, "name", ref _ic[116]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-card-s"))).V, card_228, ((V)(JsStrBuf.Begin().S("Yard: ").V(GetC(G_98, "item", ref _ic[117])).End())));
ul_230 = Call(D_14, V.Undef, ((V)("ul")), NewObj(1).Put("cls", ((V)("yg-how"))).V, card_228);
InvokeC((GetC(G_98, "how", ref _ic[118]) is var _t276 && Truthy(_t276) ? _t276 : Arr()), "forEach", ref _ic[119], Fn((V _arrowThis275, int _argc268, V t_274, V _a271, V _a272, V _a273, V[] _rest269) => {
return Call(D_14, V.Undef, ((V)("li")), NewObj(0).V, ul_230, t_274);
}, 1, "", true));
Call(opts_129, V.Undef, card_228);
Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-btn yg-go"))).Put("onclick", Fn((V _arrowThis283, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
Call(ac_27, V.Undef);
Set(ov_108, "className", ((V)("yg-ov")));
Call(start_131, V.Undef);
return default;
}, 0, "onclick", true)).V, card_228, ((V)("Play")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-best"))).V, card_228, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic[122]), GetC(G_98, "id", ref _ic[123]))) ? JsStrBuf.Begin().S("Best ").V(GetK(GetC(SAVE_23, "best", ref _ic[120]), GetC(G_98, "id", ref _ic[121]))).End() : "No best yet"))));
return default;
}, 0, "intro", false);
start_131 = Fn((V _self284, int _argc285, V _a287, V _a288, V _a289, V _a290, V[] _rest286) => {
if (_self284.IsNullish) _self284 = GlobalV;
playing_118 = (true ? V.True : V.False);
ended_126 = (false ? V.True : V.False);
score_119 = ((V)(0D));
Set(scP_113, "textContent", ((V)("0")));
left_120 = (GetC(G_98, "dur", ref _ic[124]) is var _t291 && Truthy(_t291) ? _t291 : ((V)(0D)));
Invoke(ctx_127, "toast", ((V)("Go!")), ((V)((W_10 / 2D))), ((V)((H_11 * 0.42))), ((V)("#ffffff")), (true ? V.True : V.False));
InvokeC(SFX_30, "pop", ref _ic[125]);
if (Truthy(GetC(inst_123, "start", ref _ic[126]))) {
InvokeC(inst_123, "start", ref _ic[127]);
}
return default;
}, 0, "start", false);
W_10 = (Truthy(GetC(G_98, "land", ref _ic[128])) ? 780D : 360D);
H_11 = (Truthy(GetC(G_98, "land", ref _ic[129])) ? 360D : 640D);
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
R_99 = GetC(G("window"), "SquishSquad", ref _ic[130]);
pl_100 = Call(playerC_35, V.Undef);
stageWrap_101 = GetC(app_97, "stage", ref _ic[131]);
now0_102 = InvokeC(G("performance"), "now", ref _ic[132]);
Set(stageWrap_101, "innerHTML", ((V)("")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[133]), "classList", ref _ic[134]), "add", ref _ic[135], ((V)("yg-playing")));
bg_103 = Call(S_13, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).V, stageWrap_101);
Call(defs_31, V.Undef, bg_103);
crL_104 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-layer yg-crl"))).V, stageWrap_101);
fg_105 = Call(S_13, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").N(W_10).S(" ").N(H_11).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).V, stageWrap_101);
hud_106 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hud"))).V, stageWrap_101);
inp_107 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-input"))).V, stageWrap_101);
ov_108 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ov"))).V, stageWrap_101);
top_109 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-top"))).V, hud_106);
back_110 = Call(D_14, V.Undef, ((V)("button")), NewObj(2).Put("cls", ((V)("yg-back"))).Put("aria-label", ((V)("Back to the yard"))).V, top_109, ((V)("\u2039")));
ttl_111 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-ttl"))).V, top_109, GetC(G_98, "name", ref _ic[136]));
pills_112 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pills"))).V, top_109);
scP_113 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pill yg-score"))).V, pills_112, ((V)("0")));
tmP_114 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-pill yg-time"))).V, pills_112, ((V)("")));
hint_115 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hint"))).V, hud_106, (GetC(G_98, "hint", ref _ic[137]) is var _t292 && Truthy(_t292) ? _t292 : ((V)(""))));
toastL_116 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-toasts"))).V, stageWrap_101);
alive_117 = (true ? V.True : V.False);
playing_118 = (false ? V.True : V.False);
score_119 = ((V)(0D));
left_120 = (GetC(G_98, "dur", ref _ic[138]) is var _t293 && Truthy(_t293) ? _t293 : ((V)(0D)));
raf_121 = ((V)(0D));
last_122 = ((V)(0D));
inst_123 = V.Null;
parts_124 = Arr();
creatures_125 = Arr();
ended_126 = (false ? V.True : V.False);
ctx_127 = NewObj(27).Put("W", ((V)(W_10))).Put("H", ((V)(H_11))).Put("bg", bg_103).Put("fg", fg_105).Put("crl", crL_104).Put("G", G_98).Put("S", S_13).Put("D", D_14).Put("YG", YG_12).Put("SFX", SFX_30).Put("playerKey", GetC(pl_100, "key", ref _ic[139])).Put("playerName", GetC(pl_100, "name", ref _ic[140])).Put("creature", Fn((V _self294, int _argc295, V key_301, V o_302, V _a299, V _a300, V[] _rest296) => {
V c_303 = default;
if (_self294.IsNullish) _self294 = GlobalV;
c_303 = InvokeC(YG_12, "creature", ref _ic[141], crL_104, key_301, o_302);
InvokeC(creatures_125, "push", ref _ic[142], c_303);
return c_303;
return default;
}, 2, "creature", false)).Put("opponent", Fn((V _self304, int _argc305, V n_311, V _a308, V _a309, V _a310, V[] _rest306) => {
V pool_312 = default;
V @out_313 = default;
if (_self304.IsNullish) _self304 = GlobalV;
pool_312 = InvokeC(InvokeC(Call(roster_34, V.Undef), "map", ref _ic[145], Fn((V _arrowThis330, int _argc323, V c_329, V _a326, V _a327, V _a328, V[] _rest324) => {
return GetC(c_329, "key", ref _ic[144]);
}, 1, "", true)), "filter", ref _ic[146], Fn((V _arrowThis321, int _argc314, V k_320, V _a317, V _a318, V _a319, V[] _rest315) => {
return (k_320 is var _t322 && !Truthy(_t322) ? _t322 : (!SEq(k_320, GetC(pl_100, "key", ref _ic[143])) ? V.True : V.False));
}, 1, "", true));
@out_313 = Arr();
while (Truthy(((Lt(GetC(@out_313, "length", ref _ic[147]), (n_311 is var _t331 && Truthy(_t331) ? _t331 : ((V)(1D)))) ? V.True : V.False) is var _t332 && !Truthy(_t332) ? _t332 : GetC(pool_312, "length", ref _ic[148])))) {
InvokeC(@out_313, "push", ref _ic[152], GetIdx(InvokeC(pool_312, "splice", ref _ic[151], ((V)(System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[149])) * ToNum(GetC(pool_312, "length", ref _ic[150])))))), ((V)(1D))), 0D));
}
return (Truthy(n_311) ? @out_313 : GetIdx(@out_313, 0D));
return default;
}, 1, "opponent", false)).Put("nameOf", Fn((V _self333, int _argc334, V key_340, V _a337, V _a338, V _a339, V[] _rest335) => {
V c_341 = default;
if (_self333.IsNullish) _self333 = GlobalV;
c_341 = (R_99 is var _t351 && !Truthy(_t351) ? _t351 : InvokeC(GetC(R_99, "ROSTER", ref _ic[154]), "find", ref _ic[155], Fn((V _arrowThis349, int _argc342, V x_348, V _a345, V _a346, V _a347, V[] _rest343) => {
return (x_348 is var _t350 && !Truthy(_t350) ? _t350 : (SEq(GetC(x_348, "key", ref _ic[153]), key_340) ? V.True : V.False));
}, 1, "", true)));
return (Truthy(c_341) ? GetC(c_341, "name", ref _ic[156]) : key_340);
return default;
}, 1, "nameOf", false)).Getter("score", Fn((V _self352, int _argc353, V _a355, V _a356, V _a357, V _a358, V[] _rest354) => {
if (_self352.IsNullish) _self352 = GlobalV;
return score_119;
return default;
}, 0, "score", false)).Put("add", Fn((V _self359, int _argc360, V n_366, V x_367, V y_368, V txt_369, V[] _rest361) => {
V col_370 = default;
if (_self359.IsNullish) _self359 = GlobalV;
col_370 = (_argc360 > 4 ? _rest361[0] : V.Undef);
score_119 = ((V)(Max(0D, ToNum(Add(score_119, n_366)))));
Set(scP_113, "textContent", score_119);
InvokeC(GetC(scP_113, "classList", ref _ic[157]), "remove", ref _ic[158], ((V)("yg-bump")));
_ = GetC(scP_113, "offsetWidth", ref _ic[159]);
InvokeC(GetC(scP_113, "classList", ref _ic[160]), "add", ref _ic[161], ((V)("yg-bump")));
if (Truthy(txt_369)) {
InvokeC(ctx_127, "toast", ref _ic[162], txt_369, x_367, y_368, col_370);
}
return default;
}, 5, "add", false)).Put("setScore", Fn((V _self371, int _argc372, V n_378, V _a375, V _a376, V _a377, V[] _rest373) => {
if (_self371.IsNullish) _self371 = GlobalV;
score_119 = n_378;
Set(scP_113, "textContent", score_119);
return default;
}, 1, "setScore", false)).Put("addTime", Fn((V _self379, int _argc380, V s_386, V _a383, V _a384, V _a385, V[] _rest381) => {
if (_self379.IsNullish) _self379 = GlobalV;
if (Truthy((GetC(G_98, "dur", ref _ic[163]) is var _t387 && !Truthy(_t387) ? _t387 : playing_118))) {
left_120 = Add(left_120, s_386);
InvokeC(GetC(tmP_114, "classList", ref _ic[164]), "remove", ref _ic[165], ((V)("yg-hurry")));
}
return default;
}, 1, "addTime", false)).Put("timer", Fn((V _self388, int _argc389, V txt_395, V _a392, V _a393, V _a394, V[] _rest390) => {
if (_self388.IsNullish) _self388 = GlobalV;
Set(tmP_114, "textContent", txt_395);
Set(GetC(tmP_114, "style", ref _ic[166]), "display", ((V)((Truthy(txt_395) ? "" : "none"))));
return default;
}, 1, "timer", false)).Put("hint", Fn((V _self396, int _argc397, V t_403, V _a400, V _a401, V _a402, V[] _rest398) => {
if (_self396.IsNullish) _self396 = GlobalV;
Set(hint_115, "textContent", (t_403 is var _t404 && Truthy(_t404) ? _t404 : ((V)(""))));
return default;
}, 1, "hint", false)).Getter("time", Fn((V _self405, int _argc406, V _a408, V _a409, V _a410, V _a411, V[] _rest407) => {
if (_self405.IsNullish) _self405 = GlobalV;
return left_120;
return default;
}, 0, "time", false)).Getter("playing", Fn((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {
if (_self412.IsNullish) _self412 = GlobalV;
return playing_118;
return default;
}, 0, "playing", false)).Put("toast", Fn((V _self419, int _argc420, V txt_426, V x_427, V y_428, V col_429, V[] _rest421) => {
V e_431 = default;
V big_430 = default;
if (_self419.IsNullish) _self419 = GlobalV;
big_430 = (_argc420 > 4 ? _rest421[0] : V.Undef);
e_431 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)(string.Concat("yg-toast", (Truthy(big_430) ? " yg-big" : ""))))).Put("style", ((V)(JsStrBuf.Begin().S("left:").N(H432(((ToNum((x_427.IsNullish ? ((V)((W_10 / 2D))) : x_427)) / W_10) * 100D))).S("%;top:").N(H432(((ToNum((y_428.IsNullish ? ((V)((H_11 * 0.4))) : y_428)) / H_11) * 100D))).S("%;color:").V((col_429 is var _t434 && Truthy(_t434) ? _t434 : ((V)("#ffffff")))).End()))).V, toastL_116, txt_426);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis448, int _argc442, V _a444, V _a445, V _a446, V _a447, V[] _rest443) => {
return InvokeC(e_431, "remove", ref _ic[168]);
}, 0, "", true), ((V)((Truthy(big_430) ? 1400D : 1000D))));
return default;
}, 5, "toast", false)).Put("burst", Fn((V _self449, int _argc450, V x_456, V y_457, V kind_458, V n_459, V[] _rest451) => {
V o_460 = default;
if (_self449.IsNullish) _self449 = GlobalV;
o_460 = (_argc450 > 4 ? _rest451[0] : V.Undef);
o_460 = (o_460 is var _t461 && Truthy(_t461) ? _t461 : NewObj(0).V);
{
double i_462 = 0;
i_462 = 0D;
while (true) {
if (!(Lt(((V)(i_462)), (n_459 is var _t464 && Truthy(_t464) ? _t464 : ((V)(10D)))))) break;
V a_465 = default;
double v_466 = 0;
V col_467 = default;
V e_468 = default;
a_465 = Add((!GetC(o_460, "dir", ref _ic[170]).IsNullish ? GetC(o_460, "dir", ref _ic[169]) : ((V)(((-System.Math.PI) / 2D)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[171])) - 0.5) * ToNum((GetC(o_460, "spread", ref _ic[172]) is var _t469 && Truthy(_t469) ? _t469 : ((V)(TAU_9))))))));
v_466 = (ToNum((GetC(o_460, "v", ref _ic[173]) is var _t470 && Truthy(_t470) ? _t470 : ((V)(120D)))) * (0.5 + (ToNum(InvokeC(G("Math"), "random", ref _ic[174])) * 0.7)));
col_467 = (GetC(o_460, "col", ref _ic[175]) is var _t471 && Truthy(_t471) ? _t471 : (SEqS(kind_458, "drop") ? ((V)("#8fd3ff")) : (SEqS(kind_458, "dust") ? ((V)("#d8c7a8")) : GetIdx(Arr(((V)("#ffd84a")), ((V)("#ff8fc8")), ((V)("#8fe0ff")), ((V)("#b6f07a")), ((V)("#ffffff"))), (i_462 % 5D)))));
e_468 = ((SEqS(kind_458, "star") || SEqS(kind_458, "spark")) ? Call(S_13, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)("M0-5L1.4-1.4L5 0L1.4 1.4L0 5L-1.4 1.4L-5 0L-1.4-1.4Z"))).Put("fill", col_467).V, (GetC(o_460, "layer", ref _ic[176]) is var _t472 && Truthy(_t472) ? _t472 : fg_105)) : (SEqS(kind_458, "confetti") ? Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-2.5)))).Put("y", ((V)((-1.5)))).Put("width", ((V)(5D))).Put("height", ((V)(3D))).Put("fill", col_467).V, (GetC(o_460, "layer", ref _ic[177]) is var _t473 && Truthy(_t473) ? _t473 : fg_105)) : Call(S_13, V.Undef, ((V)("circle")), NewObj(3).Put("r", ((V)((SEqS(kind_458, "dust") ? 4D : 2.6)))).Put("fill", col_467).Put("opacity", ((V)(0.9))).V, (GetC(o_460, "layer", ref _ic[178]) is var _t474 && Truthy(_t474) ? _t474 : fg_105))));
InvokeC(parts_124, "push", ref _ic[186], NewObj(11).Put("e", e_468).Put("x", x_456).Put("y", y_457).Put("vx", ((V)((FdLibm.Cos(ToNum(a_465)) * v_466)))).Put("vy", ((V)((FdLibm.Sin(ToNum(a_465)) * v_466)))).Put("g", (!GetC(o_460, "g", ref _ic[180]).IsNullish ? GetC(o_460, "g", ref _ic[179]) : ((V)((SEqS(kind_458, "dust") ? (-20D) : 260D))))).Put("life", ((V)((ToNum((GetC(o_460, "life", ref _ic[181]) is var _t475 && Truthy(_t475) ? _t475 : ((V)(0.8)))) * (0.7 + (ToNum(InvokeC(G("Math"), "random", ref _ic[182])) * 0.5)))))).Put("t", ((V)(0D))).Put("rot", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[183])) * 360D)))).Put("vr", ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[184])) - 0.5) * 600D)))).Put("k", (GetC(o_460, "k", ref _ic[185]) is var _t476 && Truthy(_t476) ? _t476 : ((V)((SEqS(kind_458, "dust") ? 1.8 : 1D))))).V);
i_462++;
}
}
return default;
}, 5, "burst", false)).Put("finish", Fn((V _self477, int _argc478, V extra_484, V _a481, V _a482, V _a483, V[] _rest479) => {
if (_self477.IsNullish) _self477 = GlobalV;
if (Truthy(ended_126)) {
return default;
}
ended_126 = (true ? V.True : V.False);
playing_118 = (false ? V.True : V.False);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis500, int _argc494, V _a496, V _a497, V _a498, V _a499, V[] _rest495) => {
return Call(results_128, V.Undef, (extra_484 is var _t501 && Truthy(_t501) ? _t501 : NewObj(0).V));
}, 0, "", true), (Truthy((extra_484 is var _t502 && !Truthy(_t502) ? _t502 : (!GetC(extra_484, "delay", ref _ic[190]).IsNullish ? V.True : V.False))) ? GetC(extra_484, "delay", ref _ic[189]) : ((V)(700D))));
return default;
}, 1, "finish", false)).Put("on", Fn((V _arrowThis511, int _argc503, V ev_509, V fn_510, V _a507, V _a508, V[] _rest504) => {
return SetK(ctx_127, ((V)(JsStrBuf.Begin().S("_").V(ev_509).End())), fn_510);
}, 2, "on", true)).V;
loop_132 = Fn((V _arrowThis519, int _argc512, V t_518, V _a515, V _a516, V _a517, V[] _rest513) => {
double dt_520 = 0;
if (!(Truthy(alive_117))) {
return default;
}
dt_520 = Min(0.05, (Truthy(last_122) ? ((ToNum(t_518) - ToNum(last_122)) / 1000D) : 0.016));
last_122 = t_518;
if (Truthy((playing_118 is var _t521 && !Truthy(_t521) ? _t521 : GetC(G_98, "dur", ref _ic[191])))) {
double pl0_522 = 0;
pl0_522 = System.Math.Ceiling(ToNum(left_120));
left_120 = ((V)(Max(0D, (ToNum(left_120) - dt_520))));
if ((((System.Math.Ceiling(ToNum(left_120)) != pl0_522) && LeN(left_120, 5D)) && GtN(left_120, 0D))) {
InvokeC(SFX_30, "tick", ref _ic[192]);
}
InvokeC(ctx_127, "timer", ref _ic[193], ((V)(JsStrBuf.Begin().N(System.Math.Ceiling(ToNum(left_120))).S("s").End())));
InvokeC(GetC(tmP_114, "classList", ref _ic[194]), "toggle", ref _ic[195], ((V)("yg-hurry")), (LeN(left_120, 5D) ? V.True : V.False));
if (LeN(left_120, 0D)) {
if (Truthy(GetC(inst_123, "timeUp", ref _ic[196]))) {
InvokeC(inst_123, "timeUp", ref _ic[197]);
} else {
InvokeC(ctx_127, "finish", ref _ic[198]);
}
}
}
try {
InvokeC(inst_123, "update", ref _ic[199], ((V)(dt_520)), t_518);
} catch (System.Exception _ex523) {
V e_524 = default;
e_524 = Caught(_ex523);
if (!(Truthy(GetC(loop_132, "err", ref _ic[200])))) {
Set(loop_132, "err", ((V)(1D)));
InvokeC(G("console"), "error", ref _ic[202], ((V)("YardGames")), GetC(G_98, "id", ref _ic[201]), e_524);
}
}
{
double i_525 = 0;
i_525 = (ToNum(GetC(parts_124, "length", ref _ic[203])) - 1D);
while (true) {
if (!((i_525 >= 0D))) break;
V q_527 = default;
double u_528 = 0;
q_527 = GetIdx(parts_124, i_525);
OpSet(q_527, "t", 0, ((V)(dt_520)));
if (Ge(GetC(q_527, "t", ref _ic[204]), GetC(q_527, "life", ref _ic[205]))) {
InvokeC(GetC(q_527, "e", ref _ic[206]), "remove", ref _ic[207]);
InvokeC(parts_124, "splice", ref _ic[208], ((V)(i_525)), ((V)(1D)));
goto _cont526;
}
OpSet(q_527, "vy", 0, ((V)((ToNum(GetC(q_527, "g", ref _ic[209])) * dt_520))));
OpSet(q_527, "x", 0, ((V)((ToNum(GetC(q_527, "vx", ref _ic[210])) * dt_520))));
OpSet(q_527, "y", 0, ((V)((ToNum(GetC(q_527, "vy", ref _ic[211])) * dt_520))));
OpSet(q_527, "rot", 0, ((V)((ToNum(GetC(q_527, "vr", ref _ic[212])) * dt_520))));
u_528 = (ToNum(GetC(q_527, "t", ref _ic[213])) / ToNum(GetC(q_527, "life", ref _ic[214])));
InvokeC(GetC(q_527, "e", ref _ic[219]), "setAttribute", ref _ic[220], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H432(ToNum(GetC(q_527, "x", ref _ic[215])))).S(" ").N(H432(ToNum(GetC(q_527, "y", ref _ic[216])))).S(") rotate(").N(Round(ToNum(GetC(q_527, "rot", ref _ic[217])))).S(") scale(").N(H432(((1D - (u_528 * 0.5)) * ToNum(GetC(q_527, "k", ref _ic[218]))))).S(")").End())));
InvokeC(GetC(q_527, "e", ref _ic[221]), "setAttribute", ref _ic[222], ((V)("opacity")), ((V)(H432((1D - (u_528 * u_528))))));
_cont526: ;
i_525--;
}
}
raf_121 = Call(G("requestAnimationFrame"), V.Undef, loop_132);
return default;
}, 1, "", true);
pt_133 = Fn((V _arrowThis536, int _argc529, V e_535, V _a532, V _a533, V _a534, V[] _rest530) => {
V r_537 = default;
r_537 = InvokeC(inp_107, "getBoundingClientRect", ref _ic[223]);
return NewObj(4).Put("x", ((V)((((ToNum(GetC(e_535, "clientX", ref _ic[224])) - ToNum(GetC(r_537, "left", ref _ic[225]))) / ToNum(GetC(r_537, "width", ref _ic[226]))) * W_10)))).Put("y", ((V)((((ToNum(GetC(e_535, "clientY", ref _ic[227])) - ToNum(GetC(r_537, "top", ref _ic[228]))) / ToNum(GetC(r_537, "height", ref _ic[229]))) * H_11)))).Put("t", InvokeC(G("performance"), "now", ref _ic[230])).Put("id", GetC(e_535, "pointerId", ref _ic[231])).V;
return default;
}, 1, "", true);
InvokeC(inp_107, "addEventListener", ref _ic[237], ((V)("pointerdown")), Fn((V _arrowThis545, int _argc538, V e_544, V _a541, V _a542, V _a543, V[] _rest539) => {
if (!(Truthy(playing_118))) {
return default;
}
InvokeC(e_544, "preventDefault", ref _ic[232]);
try {
InvokeC(inp_107, "setPointerCapture", ref _ic[234], GetC(e_544, "pointerId", ref _ic[233]));
} catch (System.Exception _ex546) {
V x_547 = default;
x_547 = Caught(_ex546);

}
Call(ac_27, V.Undef);
if (Truthy(GetC(inst_123, "down", ref _ic[235]))) {
InvokeC(inst_123, "down", ref _ic[236], Call(pt_133, V.Undef, e_544));
}
return default;
}, 1, "", true));
InvokeC(inp_107, "addEventListener", ref _ic[240], ((V)("pointermove")), Fn((V _arrowThis555, int _argc548, V e_554, V _a551, V _a552, V _a553, V[] _rest549) => {
if (!(Truthy(playing_118))) {
return default;
}
if (Truthy(GetC(inst_123, "move", ref _ic[238]))) {
InvokeC(inst_123, "move", ref _ic[239], Call(pt_133, V.Undef, e_554));
}
return default;
}, 1, "", true));
up_134 = Fn((V _arrowThis563, int _argc556, V e_562, V _a559, V _a560, V _a561, V[] _rest557) => {
if (!(Truthy(playing_118))) {
return default;
}
if (Truthy(GetC(inst_123, "up", ref _ic[241]))) {
InvokeC(inst_123, "up", ref _ic[242], Call(pt_133, V.Undef, e_562));
}
return default;
}, 1, "", true);
InvokeC(inp_107, "addEventListener", ref _ic[243], ((V)("pointerup")), up_134);
InvokeC(inp_107, "addEventListener", ref _ic[244], ((V)("pointercancel")), up_134);
key_135 = Fn((V _arrowThis571, int _argc564, V e_570, V _a567, V _a568, V _a569, V[] _rest565) => {
if ((!(Truthy(playing_118)) || !(Truthy(GetC(inst_123, "key", ref _ic[245]))))) {
return default;
}
if (Truthy(InvokeC(inst_123, "key", ref _ic[248], GetC(e_570, "key", ref _ic[246]), (SEqS(GetC(e_570, "type", ref _ic[247]), "keydown") ? V.True : V.False)))) {
InvokeC(e_570, "preventDefault", ref _ic[249]);
}
return default;
}, 1, "", true);
InvokeC(G("window"), "addEventListener", ref _ic[250], ((V)("keydown")), key_135);
InvokeC(G("window"), "addEventListener", ref _ic[251], ((V)("keyup")), key_135);
InvokeC(back_110, "addEventListener", ref _ic[253], ((V)("click")), Fn((V _arrowThis578, int _argc572, V _a574, V _a575, V _a576, V _a577, V[] _rest573) => {
return InvokeC(app_97, "hub", ref _ic[252]);
}, 0, "", true));
InvokeC(ctx_127, "timer", ref _ic[256], ((V)((Truthy(GetC(G_98, "dur", ref _ic[255])) ? JsStrBuf.Begin().V(GetC(G_98, "dur", ref _ic[254])).S("s").End() : ""))));
inst_123 = (InvokeC(G_98, "make", ref _ic[257], ctx_127) is var _t579 && Truthy(_t579) ? _t579 : NewObj(0).V);
if (!(Truthy(GetC(inst_123, "update", ref _ic[258])))) {
Set(inst_123, "update", Fn((V _arrowThis586, int _argc580, V _a582, V _a583, V _a584, V _a585, V[] _rest581) => {

return default;
}, 0, "", true));
}
Call(intro_130, V.Undef);
raf_121 = Call(G("requestAnimationFrame"), V.Undef, loop_132);
Set(YG_12, "_cur", NewObj(6).Put("G", G_98).Put("ctx", ctx_127).Put("inst", inst_123).Getter("score", Fn((V _self587, int _argc588, V _a590, V _a591, V _a592, V _a593, V[] _rest589) => {
if (_self587.IsNullish) _self587 = GlobalV;
return score_119;
return default;
}, 0, "score", false)).Put("start", Fn((V _arrowThis600, int _argc594, V _a596, V _a597, V _a598, V _a599, V[] _rest595) => {
Set(ov_108, "className", ((V)("yg-ov")));
InvokeC(GetC(GetC(app_97, "root", ref _ic[259]), "classList", ref _ic[260]), "remove", ref _ic[261], ((V)("yg-introing")));
Call(start_131, V.Undef);
return default;
}, 0, "start", true)).Put("step", V.Null).V);
return Fn((V _arrowThis607, int _argc601, V _a603, V _a604, V _a605, V _a606, V[] _rest602) => {
alive_117 = (false ? V.True : V.False);
Call(G("cancelAnimationFrame"), V.Undef, raf_121);
InvokeC(GetC(GetC(app_97, "root", ref _ic[262]), "classList", ref _ic[263]), "remove", ref _ic[264], ((V)("yg-introing")));
InvokeC(G("window"), "removeEventListener", ref _ic[265], ((V)("keydown")), key_135);
InvokeC(G("window"), "removeEventListener", ref _ic[266], ((V)("keyup")), key_135);
try {
if (Truthy(GetC(inst_123, "destroy", ref _ic[267]))) {
InvokeC(inst_123, "destroy", ref _ic[268]);
}
} catch (System.Exception _ex608) {
V e_609 = default;
e_609 = Caught(_ex608);

}
InvokeC(creatures_125, "forEach", ref _ic[270], Fn((V _arrowThis617, int _argc610, V c_616, V _a613, V _a614, V _a615, V[] _rest611) => {
return InvokeC(c_616, "destroy", ref _ic[269]);
}, 1, "", true));
InvokeC(GetC(GetC(app_97, "root", ref _ic[271]), "classList", ref _ic[272]), "remove", ref _ic[273], ((V)("yg-playing")));
Set(YG_12, "_cur", V.Null);
return default;
}, 0, "", true);
return default;
}, 2, "run", false);
roster_34 = Fn((V _self618, int _argc619, V _a621, V _a622, V _a623, V _a624, V[] _rest620) => {
V R_625 = default;
if (_self618.IsNullish) _self618 = GlobalV;
R_625 = GetC(G("window"), "SquishSquad", ref _ic[274]);
if (!(Truthy(R_625))) {
return Arr();
}
return InvokeC(GetC(R_625, "ROSTER", ref _ic[280]), "filter", ref _ic[281], Fn((V _arrowThis633, int _argc626, V c_632, V _a629, V _a630, V _a631, V[] _rest627) => {
return ((c_632 is var _t634 && !Truthy(_t634) ? _t634 : InvokeC(R_625, "src", ref _ic[276], GetC(c_632, "id", ref _ic[275]))) is var _t635 && !Truthy(_t635) ? _t635 : InvokeC(GetC(YG_12, "SETS", ref _ic[278]), "includes", ref _ic[279], GetC(c_632, "set", ref _ic[277])));
}, 1, "", true));
return default;
}, 0, "roster", false);
playerC_35 = Fn((V _self636, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
V L_643 = default;
if (_self636.IsNullish) _self636 = GlobalV;
L_643 = Call(roster_34, V.Undef);
return ((InvokeC(L_643, "find", ref _ic[284], Fn((V _arrowThis651, int _argc644, V c_650, V _a647, V _a648, V _a649, V[] _rest645) => {
return (SEq(GetC(c_650, "id", ref _ic[282]), GetC(SAVE_23, "player", ref _ic[283])) ? V.True : V.False);
}, 1, "", true)) is var _t660 && Truthy(_t660) ? _t660 : InvokeC(L_643, "find", ref _ic[286], Fn((V _arrowThis659, int _argc652, V c_658, V _a655, V _a656, V _a657, V[] _rest653) => {
return (SEqS(GetC(c_658, "key", ref _ic[285]), "mittens") ? V.True : V.False);
}, 1, "", true))) is var _t661 && Truthy(_t661) ? _t661 : GetIdx(L_643, 0D));
return default;
}, 0, "playerC", false);
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
W_10 = 780D;
H_11 = 360D;
YG_12 = Set(G("window"), "YardGames", (GetC(G("window"), "YardGames", ref _ic[287]) is var _t662 && Truthy(_t662) ? _t662 : NewObj(1).Put("GAMES", Arr()).V));
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
Set(YG_12, "add", Fn((V _arrowThis670, int _argc663, V g_669, V _a666, V _a667, V _a668, V[] _rest664) => {
V i_671 = default;
i_671 = InvokeC(GetC(YG_12, "GAMES", ref _ic[290]), "findIndex", ref _ic[291], Fn((V _arrowThis679, int _argc672, V x_678, V _a675, V _a676, V _a677, V[] _rest673) => {
return (SEq(GetC(x_678, "id", ref _ic[288]), GetC(g_669, "id", ref _ic[289])) ? V.True : V.False);
}, 1, "", true));
if (GeN(i_671, 0D)) {
SetK(GetC(YG_12, "GAMES", ref _ic[292]), i_671, g_669);
} else {
InvokeC(GetC(YG_12, "GAMES", ref _ic[293]), "push", ref _ic[294], g_669);
}
if (Truthy(GetC(YG_12, "_hub", ref _ic[295]))) {
InvokeC(YG_12, "_hub", ref _ic[296]);
}
return default;
}, 1, "", true));
S_13 = Fn((V _arrowThis689, int _argc680, V tag_686, V a_687, V p_688, V _a685, V[] _rest681) => {
V e_690 = default;
e_690 = InvokeC(G("document"), "createElementNS", ref _ic[297], NS_8, tag_686);
if (Truthy(a_687)) {
{
foreach (V _k691 in ForInKeys(a_687)) {
V k_692 = default;
k_692 = _k691;
if (!GetK(a_687, k_692).IsNullish) {
InvokeC(e_690, "setAttribute", ref _ic[298], k_692, GetK(a_687, k_692));
}
}
}
}
if (Truthy(p_688)) {
InvokeC(p_688, "appendChild", ref _ic[299], e_690);
}
return e_690;
return default;
}, 3, "", true);
D_14 = Fn((V _arrowThis703, int _argc693, V tag_699, V a_700, V p_701, V txt_702, V[] _rest694) => {
V e_704 = default;
e_704 = InvokeC(G("document"), "createElement", ref _ic[300], tag_699);
if (Truthy(a_700)) {
{
foreach (V _k705 in ForInKeys(a_700)) {
V k_706 = default;
k_706 = _k705;
if (SEqS(k_706, "style")) {
Set(GetC(e_704, "style", ref _ic[301]), "cssText", GetK(a_700, k_706));
} else {
if (SEqS(k_706, "cls")) {
Set(e_704, "className", GetK(a_700, k_706));
} else {
if (Truthy(InvokeC(k_706, "startsWith", ref _ic[302], ((V)("on"))))) {
InvokeC(e_704, "addEventListener", ref _ic[304], InvokeC(k_706, "slice", ref _ic[303], ((V)(2D))), GetK(a_700, k_706));
} else {
InvokeC(e_704, "setAttribute", ref _ic[305], k_706, GetK(a_700, k_706));
}
}
}
}
}
}
if (!txt_702.IsNullish) {
Set(e_704, "textContent", txt_702);
}
if (Truthy(p_701)) {
InvokeC(p_701, "appendChild", ref _ic[306], e_704);
}
return e_704;
return default;
}, 4, "", true);
cl_15 = Fn((V _arrowThis716, int _argc707, V v_713, V a_714, V b_715, V _a712, V[] _rest708) => {
return (Lt(v_713, a_714) ? a_714 : (Gt(v_713, b_715) ? b_715 : v_713));
}, 3, "", true);
lerp_16 = Fn((V _arrowThis726, int _argc717, V a_723, V b_724, V u_725, V _a722, V[] _rest718) => {
return Add(a_723, ((V)(((ToNum(b_724) - ToNum(a_723)) * ToNum(u_725)))));
}, 3, "", true);
SM_17 = Fn((V _arrowThis734, int _argc727, V u_733, V _a730, V _a731, V _a732, V[] _rest728) => {
u_733 = Call(cl_15, V.Undef, u_733, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(u_733) * ToNum(u_733)) * (3D - (2D * ToNum(u_733))))));
return default;
}, 1, "", true);
r2_18 = Fn((V _arrowThis741, int _argc735, V v_433, V _a738, V _a739, V _a740, V[] _rest736) => {
return ((V)((Round((ToNum(v_433) * 100D)) / 100D)));
}, 1, "", true);
set_19 = Fn((V _arrowThis751, int _argc742, V e_748, V k_749, V v_750, V _a747, V[] _rest743) => {
if (SEq(GetC(e_748, "_c", ref _ic[307]), V.Undef)) {
Set(e_748, "_c", NewObj(0).V);
}
if (!SEq(GetK(GetC(e_748, "_c", ref _ic[308]), k_749), v_750)) {
SetK(GetC(e_748, "_c", ref _ic[309]), k_749, v_750);
InvokeC(e_748, "setAttribute", ref _ic[310], k_749, v_750);
}
return default;
}, 3, "", true);
ease_20 = NewObj(4).Put("o", Fn((V _arrowThis759, int _argc752, V u_758, V _a755, V _a756, V _a757, V[] _rest753) => {
return ((V)((1D - ((1D - ToNum(u_758)) * (1D - ToNum(u_758))))));
}, 1, "o", true)).Put("i", Fn((V _arrowThis767, int _argc760, V u_766, V _a763, V _a764, V _a765, V[] _rest761) => {
return ((V)((ToNum(u_766) * ToNum(u_766))));
}, 1, "i", true)).Put("io", Fn((V _arrowThis775, int _argc768, V u_774, V _a771, V _a772, V _a773, V[] _rest769) => {
return ((V)((LtN(u_774, 0.5) ? ((2D * ToNum(u_774)) * ToNum(u_774)) : (1D - ((2D * (1D - ToNum(u_774))) * (1D - ToNum(u_774)))))));
}, 1, "io", true)).Put("back", Fn((V _arrowThis783, int _argc776, V u_782, V _a779, V _a780, V _a781, V[] _rest777) => {
double c_784 = 0;
c_784 = 1.7;
return ((V)(((1D + ((c_784 + 1D) * Pow((ToNum(u_782) - 1D), 3D))) + (c_784 * Pow((ToNum(u_782) - 1D), 2D)))));
return default;
}, 1, "back", true)).V;
track_21 = Fn((V _arrowThis793, int _argc785, V keys_791, V t_792, V _a789, V _a790, V[] _rest786) => {
V o_794 = default;
V chs_795 = default;
o_794 = NewObj(0).V;
chs_795 = New(G("Set"));
InvokeC(keys_791, "forEach", ref _ic[313], Fn((V _arrowThis803, int _argc796, V k_802, V _a799, V _a800, V _a801, V[] _rest797) => {
return InvokeC(Object_keys(GetIdx(k_802, 1D)), "forEach", ref _ic[312], Fn((V _arrowThis811, int _argc804, V c_810, V _a807, V _a808, V _a809, V[] _rest805) => {
return InvokeC(chs_795, "add", ref _ic[311], c_810);
}, 1, "", true));
}, 1, "", true));
InvokeC(chs_795, "forEach", ref _ic[316], Fn((V _arrowThis819, int _argc812, V c_818, V _a815, V _a816, V _a817, V[] _rest813) => {
V a_820 = default;
V b_821 = default;
a_820 = V.Null;
b_821 = V.Null;
{
foreach (V _k822 in new JsIter(keys_791)) {
V k_823 = default;
k_823 = _k822;
if (GetK(GetIdx(k_823, 1D), c_818).IsNullish) {
continue;
}
if (Le(GetIdx(k_823, 0D), t_792)) {
a_820 = k_823;
} else {
b_821 = k_823;
break;
}
}
}
SetK(o_794, c_818, (!(Truthy(a_820)) ? (Truthy(b_821) ? GetK(GetIdx(b_821, 1D), c_818) : ((V)(0D))) : (!(Truthy(b_821)) ? GetK(GetIdx(a_820, 1D), c_818) : Call(lerp_16, V.Undef, GetK(GetIdx(a_820, 1D), c_818), GetK(GetIdx(b_821, 1D), c_818), InvokeC(ease_20, "io", ref _ic[315], ((V)(((ToNum(t_792) - ToNum(GetIdx(a_820, 0D))) / Max(1D, (ToNum(GetIdx(b_821, 0D)) - ToNum(GetIdx(a_820, 0D))))))))))));
return default;
}, 1, "", true));
return o_794;
return default;
}, 2, "", true);
Object_assign(YG_12, NewObj(10).Put("S", S_13).Put("D", D_14).Put("cl", cl_15).Put("lerp", lerp_16).Put("SM", SM_17).Put("r2", r2_18).Put("set", set_19).Put("ease", ease_20).Put("track", track_21).Put("TAU", ((V)(TAU_9))).V);
LS_22 = ((V)("yardgames.v1"));
SAVE_23 = NewObj(3).Put("best", NewObj(0).V).Put("player", V.Null).Put("plays", NewObj(0).V).V;
try {
V s_824 = default;
s_824 = InvokeC(G("JSON"), "parse", ref _ic[318], (InvokeC(G("localStorage"), "getItem", ref _ic[317], LS_22) is var _t825 && Truthy(_t825) ? _t825 : ((V)("null"))));
if (Truthy((s_824 is var _t826 && !Truthy(_t826) ? _t826 : GetC(s_824, "best", ref _ic[319])))) {
SAVE_23 = Object_assign(SAVE_23, s_824);
}
} catch (System.Exception _ex827) {
V e_828 = default;
e_828 = Caught(_ex827);

}
save_24 = Fn((V _arrowThis835, int _argc829, V _a831, V _a832, V _a833, V _a834, V[] _rest830) => {
try {
InvokeC(G("localStorage"), "setItem", ref _ic[321], LS_22, InvokeC(G("JSON"), "stringify", ref _ic[320], SAVE_23));
} catch (System.Exception _ex836) {
V e_837 = default;
e_837 = Caught(_ex836);

}
return default;
}, 0, "", true);
AC_25 = V.Null;
muted_26 = (false ? V.True : V.False);
try {
muted_26 = (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[322], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End()))), "1") ? V.True : V.False);
} catch (System.Exception _ex838) {
V e_839 = default;
e_839 = Caught(_ex838);

}
ac_27 = Fn((V _arrowThis846, int _argc840, V _a842, V _a843, V _a844, V _a845, V[] _rest841) => {
if (Truthy(muted_26)) {
return V.Null;
}
try {
if (!(Truthy(AC_25))) {
AC_25 = New((GetC(G("window"), "AudioContext", ref _ic[323]) is var _t847 && Truthy(_t847) ? _t847 : GetC(G("window"), "webkitAudioContext", ref _ic[324])));
}
if (SEqS(GetC(AC_25, "state", ref _ic[325]), "suspended")) {
InvokeC(AC_25, "resume", ref _ic[326]);
}
} catch (System.Exception _ex848) {
V e_849 = default;
e_849 = Caught(_ex848);
AC_25 = V.Null;
}
return AC_25;
return default;
}, 0, "", true);
SFX_30 = NewObj(12).Put("pop", Fn((V _arrowThis856, int _argc850, V _a852, V _a853, V _a854, V _a855, V[] _rest851) => {
return Call(tone_28, V.Undef, ((V)(520D)), ((V)(880D)), ((V)(0.09)), ((V)("sine")), ((V)(0.16)));
}, 0, "pop", true)).Put("boing", Fn((V _arrowThis863, int _argc857, V _a859, V _a860, V _a861, V _a862, V[] _rest858) => {
return Call(tone_28, V.Undef, ((V)(180D)), ((V)(520D)), ((V)(0.22)), ((V)("triangle")), ((V)(0.18)));
}, 0, "boing", true)).Put("thud", Fn((V _arrowThis870, int _argc864, V _a866, V _a867, V _a868, V _a869, V[] _rest865) => {
Call(tone_28, V.Undef, ((V)(140D)), ((V)(60D)), ((V)(0.12)), ((V)("sine")), ((V)(0.22)));
Call(noise_29, V.Undef, ((V)(0.08)), ((V)(0.12)), ((V)(600D)));
return default;
}, 0, "thud", true)).Put("swish", Fn((V _arrowThis877, int _argc871, V _a873, V _a874, V _a875, V _a876, V[] _rest872) => {
return Call(noise_29, V.Undef, ((V)(0.22)), ((V)(0.16)), ((V)(3200D)));
}, 0, "swish", true)).Put("score", Fn((V _arrowThis884, int _argc878, V _a880, V _a881, V _a882, V _a883, V[] _rest879) => {
Call(tone_28, V.Undef, ((V)(660D)), ((V)(0D)), ((V)(0.1)), ((V)("triangle")), ((V)(0.16)));
Call(tone_28, V.Undef, ((V)(880D)), ((V)(0D)), ((V)(0.12)), ((V)("triangle")), ((V)(0.16)), ((V)(0.08)));
Call(tone_28, V.Undef, ((V)(1320D)), ((V)(0D)), ((V)(0.16)), ((V)("triangle")), ((V)(0.14)), ((V)(0.16)));
return default;
}, 0, "score", true)).Put("miss", Fn((V _arrowThis891, int _argc885, V _a887, V _a888, V _a889, V _a890, V[] _rest886) => {
return Call(tone_28, V.Undef, ((V)(330D)), ((V)(180D)), ((V)(0.25)), ((V)("sine")), ((V)(0.14)));
}, 0, "miss", true)).Put("tick", Fn((V _arrowThis898, int _argc892, V _a894, V _a895, V _a896, V _a897, V[] _rest893) => {
return Call(tone_28, V.Undef, ((V)(1200D)), ((V)(0D)), ((V)(0.04)), ((V)("square")), ((V)(0.05)));
}, 0, "tick", true)).Put("splash", Fn((V _arrowThis905, int _argc899, V _a901, V _a902, V _a903, V _a904, V[] _rest900) => {
Call(noise_29, V.Undef, ((V)(0.45)), ((V)(0.22)), ((V)(1400D)));
Call(tone_28, V.Undef, ((V)(300D)), ((V)(120D)), ((V)(0.2)), ((V)("sine")), ((V)(0.1)));
return default;
}, 0, "splash", true)).Put("clang", Fn((V _arrowThis912, int _argc906, V _a908, V _a909, V _a910, V _a911, V[] _rest907) => {
Call(tone_28, V.Undef, ((V)(900D)), ((V)(860D)), ((V)(0.25)), ((V)("triangle")), ((V)(0.1)));
Call(tone_28, V.Undef, ((V)(1340D)), ((V)(1300D)), ((V)(0.2)), ((V)("sine")), ((V)(0.06)));
return default;
}, 0, "clang", true)).Put("whoosh", Fn((V _arrowThis919, int _argc913, V _a915, V _a916, V _a917, V _a918, V[] _rest914) => {
return Call(noise_29, V.Undef, ((V)(0.3)), ((V)(0.1)), ((V)(900D)));
}, 0, "whoosh", true)).Put("tap", Fn((V _arrowThis926, int _argc920, V _a922, V _a923, V _a924, V _a925, V[] _rest921) => {
return Call(tone_28, V.Undef, ((V)(760D)), ((V)(0D)), ((V)(0.05)), ((V)("sine")), ((V)(0.1)));
}, 0, "tap", true)).Put("win", Fn((V _arrowThis933, int _argc927, V _a929, V _a930, V _a931, V _a932, V[] _rest928) => {
return InvokeC(Arr(((V)(523D)), ((V)(659D)), ((V)(784D)), ((V)(1046D))), "forEach", ref _ic[327], Fn((V _arrowThis942, int _argc934, V f_940, V i_941, V _a938, V _a939, V[] _rest935) => {
return Call(tone_28, V.Undef, f_940, ((V)(0D)), ((V)(0.18)), ((V)("triangle")), ((V)(0.14)), ((V)((ToNum(i_941) * 0.1))));
}, 2, "", true));
}, 0, "win", true)).V;
Set(YG_12, "SFX", SFX_30);
Set(YG_12, "creature", Fn((V _self943, int _argc944, V layer_950, V key_951, V o_952, V _a949, V[] _rest945) => {
V host_953 = default;
V R_954 = default;
V ctrl_955 = default;
V I_956 = default;
V E_957 = default;
V c_958 = default;
if (_self943.IsNullish) _self943 = GlobalV;
o_952 = (o_952 is var _t959 && Truthy(_t959) ? _t959 : NewObj(0).V);
host_953 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-cr"))).Put("style", ((V)("position:absolute;pointer-events:none;"))).V, layer_950);
R_954 = GetC(G("window"), "RiveRig", ref _ic[328]);
ctrl_955 = V.Null;
try {
ctrl_955 = InvokeC(R_954, "mount", ref _ic[329], host_953, key_951, NewObj(1).Put("fidgets", (false ? V.True : V.False)).V);
} catch (System.Exception _ex960) {
V e_961 = default;
e_961 = Caught(_ex960);
InvokeC(G("console"), "warn", ref _ic[330], ((V)("YardGames rig")), key_951, e_961);
}
I_956 = (ctrl_955 is var _t962 && !Truthy(_t962) ? _t962 : GetC(ctrl_955, "_I", ref _ic[331]));
E_957 = NewObj(0).V;
if (Truthy(I_956)) {
Set(I_956, "ext", E_957);
Set(I_956, "fidgets", (false ? V.True : V.False));
Set(I_956, "ptr", NewObj(2).Put("x", ((V)(0D))).Put("y", ((V)(0D))).V);
}
c_958 = NewObj(22).Put("key", key_951).Put("host", host_953).Put("ctrl", ctrl_955).Put("I", I_956).Put("E", E_957).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("size", ((V)(100D))).Put("r", ((V)(0D))).Put("ox", ((V)(50D))).Put("oy", ((V)(93D))).Put("ws", NewObj(0).V).Put("z", ((V)(0D))).Put("set", Fn((V _self963, int _argc964, V x_970, V y_971, V size_972, V _a969, V[] _rest965) => {
V s_973 = default;
if (_self963.IsNullish) _self963 = GlobalV;
if (!x_970.IsNullish) {
Set(_self963, "x", x_970);
}
if (!y_971.IsNullish) {
Set(_self963, "y", y_971);
}
if (!size_972.IsNullish) {
Set(_self963, "size", size_972);
}
s_973 = GetC(_self963, "size", ref _ic[332]);
Set(GetC(host_953, "style", ref _ic[334]), "left", ((V)(JsStrBuf.Begin().N(H432((((ToNum(GetC(_self963, "x", ref _ic[333])) - (ToNum(s_973) / 2D)) / W_10) * 100D))).S("%").End())));
Set(GetC(host_953, "style", ref _ic[336]), "top", ((V)(JsStrBuf.Begin().N(H432((((ToNum(GetC(_self963, "y", ref _ic[335])) - (ToNum(s_973) * 0.93)) / H_11) * 100D))).S("%").End())));
Set(GetC(host_953, "style", ref _ic[337]), "width", ((V)(JsStrBuf.Begin().N(H432(((ToNum(s_973) / W_10) * 100D))).S("%").End())));
Set(GetC(host_953, "style", ref _ic[338]), "height", ((V)(JsStrBuf.Begin().N(H432(((ToNum(s_973) / H_11) * 100D))).S("%").End())));
return _self963;
return default;
}, 3, "set", false)).Put("rot", Fn((V _self974, int _argc975, V deg_981, V ox_982, V oy_983, V _a980, V[] _rest976) => {
if (_self974.IsNullish) _self974 = GlobalV;
Set(_self974, "r", deg_981);
if (!ox_982.IsNullish) {
Set(_self974, "ox", ox_982);
Set(_self974, "oy", oy_983);
}
Set(GetC(host_953, "style", ref _ic[341]), "transformOrigin", ((V)(JsStrBuf.Begin().V(GetC(_self974, "ox", ref _ic[339])).S("% ").V(GetC(_self974, "oy", ref _ic[340])).S("%").End())));
Set(GetC(host_953, "style", ref _ic[342]), "transform", ((V)((Truthy(deg_981) ? JsStrBuf.Begin().S("rotate(").N(H432(ToNum(deg_981))).S("deg)").End() : ""))));
return _self974;
return default;
}, 3, "rot", false)).Put("yaw", Fn((V _self984, int _argc985, V deg_991, V _a988, V _a989, V _a990, V[] _rest986) => {
if (_self984.IsNullish) _self984 = GlobalV;
if (Truthy(I_956)) {
Set(I_956, "spinOff", deg_991);
}
return _self984;
return default;
}, 1, "yaw", false)).Put("play", Fn((V _self992, int _argc993, V n_999, V _a996, V _a997, V _a998, V[] _rest994) => {
if (_self992.IsNullish) _self992 = GlobalV;
if (Truthy(ctrl_955)) {
InvokeC(ctrl_955, "play", ref _ic[343], n_999);
}
return _self992;
return default;
}, 1, "play", false)).Put("pose", Fn((V _self1000, int _argc1001, V p_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
if (_self1000.IsNullish) _self1000 = GlobalV;
{
foreach (V _k1008 in ForInKeys(E_957)) {
V k_1009 = default;
k_1009 = _k1008;
SetK(E_957, k_1009, ((V)(0D)));
}
}
if (Truthy(p_1007)) {
Object_assign(E_957, p_1007);
}
return _self1000;
return default;
}, 1, "pose", false)).Put("walk", Fn((V _self1010, int _argc1011, V dt_1017, V w_1018, V spin_1019, V _a1016, V[] _rest1012) => {
if (_self1010.IsNullish) _self1010 = GlobalV;
if (Truthy(((GtN(w_1018, 0.01) ? V.True : V.False) is var _t1020 && !Truthy(_t1020) ? _t1020 : GetC(G("window"), "HouseWalk", ref _ic[344])))) {
try {
Invoke(GetC(G("window"), "HouseWalk", ref _ic[346]), "step", key_951, GetC(_self1010, "ws", ref _ic[345]), E_957, w_1018, dt_1017, ((V)(1D)), (spin_1019 is var _t1021 && Truthy(_t1021) ? _t1021 : ((V)(0D))));
} catch (System.Exception _ex1022) {
V e_1023 = default;
e_1023 = Caught(_ex1022);

}
}
return _self1010;
return default;
}, 3, "walk", false)).Put("depth", Fn((V _self1024, int _argc1025, V z_1031, V _a1028, V _a1029, V _a1030, V[] _rest1026) => {
if (_self1024.IsNullish) _self1024 = GlobalV;
Set(_self1024, "z", z_1031);
Set(GetC(host_953, "style", ref _ic[347]), "zIndex", ((V)(Round(ToNum(z_1031)))));
return _self1024;
return default;
}, 1, "depth", false)).Put("hide", Fn((V _self1032, int _argc1033, V v_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
if (_self1032.IsNullish) _self1032 = GlobalV;
Set(GetC(host_953, "style", ref _ic[348]), "visibility", ((V)((Truthy(v_1039) ? "hidden" : ""))));
return _self1032;
return default;
}, 1, "hide", false)).Put("destroy", Fn((V _self1040, int _argc1041, V _a1043, V _a1044, V _a1045, V _a1046, V[] _rest1042) => {
if (_self1040.IsNullish) _self1040 = GlobalV;
try {
if (Truthy(ctrl_955)) {
InvokeC(ctrl_955, "destroy", ref _ic[349]);
}
} catch (System.Exception _ex1047) {
V e_1048 = default;
e_1048 = Caught(_ex1047);

}
InvokeC(host_953, "remove", ref _ic[350]);
return default;
}, 0, "destroy", false)).V;
if (Truthy(((I_956 is var _t1049 && !Truthy(_t1049) ? _t1049 : GetC(I_956, "shadow", ref _ic[351])) is var _t1050 && !Truthy(_t1050) ? _t1050 : (!(Truthy(GetC(o_952, "shadow", ref _ic[352]))) ? V.True : V.False)))) {
Set(GetC(GetC(I_956, "shadow", ref _ic[353]), "style", ref _ic[354]), "display", ((V)("none")));
InvokeC(GetC(I_956, "shadow", ref _ic[355]), "setAttribute", ref _ic[356], ((V)("rx")), ((V)(0D)));
}
if (!GetC(o_952, "yaw", ref _ic[357]).IsNullish) {
InvokeC(c_958, "yaw", ref _ic[359], GetC(o_952, "yaw", ref _ic[358]));
}
InvokeC(c_958, "set", ref _ic[363], (GetC(o_952, "x", ref _ic[360]) is var _t1051 && Truthy(_t1051) ? _t1051 : ((V)((W_10 / 2D)))), (GetC(o_952, "y", ref _ic[361]) is var _t1052 && Truthy(_t1052) ? _t1052 : ((V)((H_11 - 60D)))), (GetC(o_952, "size", ref _ic[362]) is var _t1053 && Truthy(_t1053) ? _t1053 : ((V)(140D))));
return c_958;
return default;
}, 3, "", false));
Set(YG_12, "cam", Fn((V _arrowThis1064, int _argc1054, V Dc_1060, V CH_1061, V HY_1062, V K_1063, V[] _rest1055) => {
return FnTup((V _arrowThis1074, int _argc1065, V x_1071, V y_1072, V z_1073, V _a1070, V[] _rest1066) => {
double s_1075 = 0;
s_1075 = (ToNum(Dc_1060) / ToNum(Add(Dc_1060, z_1073)));
return new Tup(((V)(((W_10 / 2D) + ((ToNum(x_1071) * s_1075) * ToNum(K_1063))))), Add(HY_1062, ((V)((((ToNum(CH_1061) - ToNum(y_1072)) * s_1075) * ToNum(K_1063))))), ((V)((s_1075 * ToNum(K_1063)))));
return default;
}, 3, "", true);
}, 4, "", true));
Set(YG_12, "shadow", Fn((V _arrowThis1087, int _argc1076, V p_1082, V x_1083, V y_1084, V rx_1085, V[] _rest1077) => {
V op_1086 = default;
op_1086 = (_argc1076 > 4 ? _rest1077[0] : V.Undef);
return Call(S_13, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", x_1083).Put("cy", y_1084).Put("rx", rx_1085).Put("ry", ((V)((ToNum(rx_1085) * 0.22)))).Put("fill", ((V)("#3a2a55"))).Put("opacity", (op_1086.IsNullish ? ((V)(0.18)) : op_1086)).V, p_1082);
}, 5, "", true));
Set(YG_12, "yard", Fn((V _self1088, int _argc1089, V p_1095, V o_1096, V _a1093, V _a1094, V[] _rest1090) => {
V hz_1097 = default;
double kw_1098 = 0;
double sd_1099 = 0;
V rnd_1100 = default;
V tg_1101 = default;
if (_self1088.IsNullish) _self1088 = GlobalV;
o_1096 = (o_1096 is var _t1102 && Truthy(_t1102) ? _t1102 : NewObj(0).V);
hz_1097 = (GetC(o_1096, "hz", ref _ic[364]) is var _t1103 && Truthy(_t1103) ? _t1103 : ((V)(250D)));
if (!SEq(GetC(o_1096, "sky", ref _ic[365]), (false ? V.True : V.False))) {
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", ((V)((W_10 + 40D)))).Put("height", Add(hz_1097, ((V)(40D)))).Put("fill", ((V)("url(#ygSky)"))).V, p_1095);
}
kw_1098 = (W_10 / 360D);
if (!SEq(GetC(o_1096, "sky", ref _ic[366]), (false ? V.True : V.False))) {
InvokeC(((kw_1098 > 1.5) ? Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))), Arr(((V)(470D)), ((V)(60D)), ((V)(0.9))), Arr(((V)(610D)), ((V)(110D)), ((V)(0.6))), Arr(((V)(730D)), ((V)(40D)), ((V)(0.75)))) : Arr(Arr(((V)(60D)), ((V)(70D)), ((V)(1D))), Arr(((V)(250D)), ((V)(46D)), ((V)(0.8))), Arr(((V)(320D)), ((V)(120D)), ((V)(0.6))), Arr(((V)(140D)), ((V)(140D)), ((V)(0.55))))), "forEach", ref _ic[368], Fn((V _arrowThis1117, int _argc1104, V _a1106, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
V g_1118 = default;
V x_1112 = default;
V y_1114 = default;
V k_1116 = default;
{ V _t1110 = ListOf(_a1106);
{ V _t1111 = GetIdx(_t1110, 0D);
x_1112 = _t1111; }
{ V _t1113 = GetIdx(_t1110, 1D);
y_1114 = _t1113; }
{ V _t1115 = GetIdx(_t1110, 2D);
k_1116 = _t1115; }
}
g_1118 = Call(S_13, V.Undef, ((V)("g")), NewObj(2).Put("opacity", ((V)(0.92))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1112).S(" ").N(((ToNum(y_1114) * ToNum(hz_1097)) / 250D)).S(") scale(").V(k_1116).S(")").End()))).V, p_1095);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _ic[367], Fn((V _arrowThis1132, int _argc1119, V _a1121, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
V a_1127 = default;
V b_1129 = default;
V r_1131 = default;
{ V _t1125 = ListOf(_a1121);
{ V _t1126 = GetIdx(_t1125, 0D);
a_1127 = _t1126; }
{ V _t1128 = GetIdx(_t1125, 1D);
b_1129 = _t1128; }
{ V _t1130 = GetIdx(_t1125, 2D);
r_1131 = _t1130; }
}
return Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_1127).Put("cy", b_1129).Put("r", r_1131).Put("fill", ((V)("#ffffff"))).V, g_1118);
}, 1, "", true));
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1096, "trees", ref _ic[369]), (false ? V.True : V.False))) {
InvokeC(((kw_1098 > 1.5) ? Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(120D)), ((V)(0.75))), Arr(((V)(250D)), ((V)(1.05))), Arr(((V)(520D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(690D)), ((V)(0.7))), Arr(((V)(762D)), ((V)(0.95)))) : Arr(Arr(((V)(18D)), ((V)(0.9))), Arr(((V)(342D)), ((V)(1.1))), Arr(((V)(300D)), ((V)(0.7))))), "forEach", ref _ic[371], Fn((V _arrowThis1144, int _argc1133, V _a1135, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
V g_1145 = default;
V x_1141 = default;
V k_1143 = default;
{ V _t1139 = ListOf(_a1135);
{ V _t1140 = GetIdx(_t1139, 0D);
x_1141 = _t1140; }
{ V _t1142 = GetIdx(_t1139, 1D);
k_1143 = _t1142; }
}
g_1145 = Call(S_13, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1141).S(" ").N((ToNum(hz_1097) - 6D)).S(") scale(").V(k_1143).S(")").End()))).V, p_1095);
Call(S_13, V.Undef, ((V)("rect")), NewObj(6).Put("x", ((V)((-4D)))).Put("y", ((V)((-34D)))).Put("width", ((V)(8D))).Put("height", ((V)(36D))).Put("rx", ((V)(3D))).Put("fill", ((V)("#8a5a34"))).V, g_1145);
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-44D))), ((V)(18D))), Arr(((V)(12D)), ((V)((-46D))), ((V)(20D))), Arr(((V)(0D)), ((V)((-62D))), ((V)(22D))), Arr(((V)((-4D))), ((V)((-40D))), ((V)(16D)))), "forEach", ref _ic[370], Fn((V _arrowThis1159, int _argc1146, V _a1148, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
V a_1154 = default;
V b_1156 = default;
V r_1158 = default;
{ V _t1152 = ListOf(_a1148);
{ V _t1153 = GetIdx(_t1152, 0D);
a_1154 = _t1153; }
{ V _t1155 = GetIdx(_t1152, 1D);
b_1156 = _t1155; }
{ V _t1157 = GetIdx(_t1152, 2D);
r_1158 = _t1157; }
}
return Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_1154).Put("cy", b_1156).Put("r", r_1158).Put("fill", ((V)("#57a854"))).V, g_1145);
}, 1, "", true));
Call(S_13, V.Undef, ((V)("circle")), NewObj(5).Put("cx", ((V)((-6D)))).Put("cy", ((V)((-66D)))).Put("r", ((V)(9D))).Put("fill", ((V)("#7cc46a"))).Put("opacity", ((V)(0.8))).V, g_1145);
return default;
}, 1, "", true));
}
if (!SEq(GetC(o_1096, "fence", ref _ic[372]), (false ? V.True : V.False))) {
double fy_1160 = 0;
V g_1161 = default;
fy_1160 = (ToNum(hz_1097) - 34D);
g_1161 = Call(S_13, V.Undef, ((V)("g")), NewObj(0).V, p_1095);
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((fy_1160 + 10D)))).Put("width", ((V)((W_10 + 20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_1161);
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((fy_1160 + 26D)))).Put("width", ((V)((W_10 + 20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_1161);
{
double x_1162 = 0;
x_1162 = (-6D);
while (true) {
if (!((x_1162 < (W_10 + 10D)))) break;
Call(S_13, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").N(x_1162).S(" ").N((fy_1160 + 38D)).S("V").N((fy_1160 + 6D)).S("L").N((x_1162 + 6D)).S(" ").N(fy_1160).S("L").N((x_1162 + 12D)).S(" ").N((fy_1160 + 6D)).S("V").N((fy_1160 + 38D)).S("Z").End()))).Put("fill", ((V)("#fff8ee"))).Put("stroke", ((V)("#e2cfb8"))).Put("stroke-width", ((V)(1D))).V, g_1161);
x_1162 = (x_1162 + 18D);
}
}
}
Call(S_13, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", hz_1097).Put("width", ((V)((W_10 + 40D)))).Put("height", ((V)(((H_11 - ToNum(hz_1097)) + 20D)))).Put("fill", ((V)("url(#ygGrass)"))).V, p_1095);
sd_1099 = 7D;
rnd_1100 = Fn((V _arrowThis1170, int _argc1164, V _a1166, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
return ((V)(((sd_1099 = (((sd_1099 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
tg_1101 = Call(S_13, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0.55))).V, p_1095);
{
double i_1171 = 0;
i_1171 = 0D;
while (true) {
if (!((i_1171 < Round((46D * kw_1098))))) break;
double x_1173 = 0;
V y_1174 = default;
double k_1175 = 0;
x_1173 = (ToNum(Call(rnd_1100, V.Undef)) * W_10);
y_1174 = Add(Add(hz_1097, ((V)(8D))), ((V)((ToNum(Call(rnd_1100, V.Undef)) * ((H_11 - ToNum(hz_1097)) - 10D)))));
k_1175 = (0.6 + (((ToNum(y_1174) - ToNum(hz_1097)) / (H_11 - ToNum(hz_1097))) * 0.9));
Call(S_13, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").N(H432((x_1173 - (3D * k_1175)))).S(" ").N(H432(ToNum(y_1174))).S("q").N(H432((1D * k_1175))).S(" ").N(H432(((-6D) * k_1175))).S(" ").N(H432((2D * k_1175))).S(" ").N(H432(((-8D) * k_1175))).S("q").N(H432((0.5 * k_1175))).S(" ").N(H432((5D * k_1175))).S(" ").N(H432((1.6 * k_1175))).S(" ").N(H432((8D * k_1175))).S("q").N(H432((1D * k_1175))).S(" ").N(H432(((-5D) * k_1175))).S(" ").N(H432((3D * k_1175))).S(" ").N(H432(((-7D) * k_1175))).S("q").N(H432(((-0.6) * k_1175))).S(" ").N(H432((5D * k_1175))).S(" ").N(H432((0.4 * k_1175))).S(" ").N(H432((7D * k_1175))).S("Z").End()))).Put("fill", ((V)("#4f9a3e"))).V, tg_1101);
i_1171++;
}
}
if (!SEq(GetC(o_1096, "flowers", ref _ic[373]), (false ? V.True : V.False))) {
{
double i_1176 = 0;
i_1176 = 0D;
while (true) {
if (!((i_1176 < Round((9D * kw_1098))))) break;
double x_1178 = 0;
V y_1179 = default;
double k_1180 = 0;
V c_1181 = default;
x_1178 = (ToNum(Call(rnd_1100, V.Undef)) * W_10);
y_1179 = Add(Add(hz_1097, ((V)(14D))), ((V)((ToNum(Call(rnd_1100, V.Undef)) * ((H_11 - ToNum(hz_1097)) - 30D)))));
k_1180 = (0.7 + (((ToNum(y_1179) - ToNum(hz_1097)) / (H_11 - ToNum(hz_1097))) * 0.8));
c_1181 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1176 % 4D));
{
double j_1182 = 0;
j_1182 = 0D;
while (true) {
if (!((j_1182 < 5D))) break;
Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(H432((x_1178 + ((FdLibm.Cos((j_1182 * 1.2566)) * 2.6) * k_1180)))))).Put("cy", ((V)(H432(ToNum(Add(y_1179, ((V)(((FdLibm.Sin((j_1182 * 1.2566)) * 2.6) * k_1180))))))))).Put("r", ((V)(H432((1.9 * k_1180))))).Put("fill", c_1181).V, p_1095);
j_1182++;
}
}
Call(S_13, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(H432(x_1178)))).Put("cy", ((V)(H432(ToNum(y_1179))))).Put("r", ((V)(H432((1.3 * k_1180))))).Put("fill", ((V)("#ffb84a"))).V, p_1095);
i_1176++;
}
}
}
return default;
}, 2, "", false));
Call(Fn((V _self1184, int _argc1185, V _a1187, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
V st_1191 = default;
if (_self1184.IsNullish) _self1184 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[374], ((V)("yg-land-css"))))) {
return default;
}
st_1191 = InvokeC(G("document"), "createElement", ref _ic[375], ((V)("style")));
Set(st_1191, "id", ((V)("yg-land-css")));
Set(st_1191, "textContent", ((V)(".yg-frame:not(.yg-port) .yg-top{gap:2cqh;padding:2.6cqh 3cqh}.yg-frame:not(.yg-port) .yg-back{width:10cqh;height:10cqh;font:700 8cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 #c9b6f2;padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-ttl{font:700 5.2cqh/1.1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-pills{gap:1.6cqh}.yg-frame:not(.yg-port) .yg-pill{min-width:11cqh;padding:1.4cqh 2.8cqh;font:700 4.4cqh/1 'Fredoka',sans-serif;box-shadow:0 0.8cqh 0 rgba(106,47,176,0.25)}.yg-frame:not(.yg-port) .yg-hint{left:4cqh;right:4cqh;bottom:3.5cqh;font:800 3.6cqh/1.25 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-toast{font:700 6cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:0.5cqh #4a1a73}.yg-frame:not(.yg-port) .yg-toast.yg-big{font-size:12cqh}.yg-frame:not(.yg-port) .yg-ov{padding:6cqh}.yg-frame:not(.yg-port) .yg-card{border-radius:7cqh;padding:6cqh 6cqh 5cqh;box-shadow:0 2cqh 0 #c9b6f2, 0 6cqh 16cqh rgba(40,10,80,0.3)}.yg-frame:not(.yg-port) .yg-ic{width:34cqh;height:24cqh;margin:-2cqh auto 1cqh}.yg-frame:not(.yg-port) .yg-card-t{font:700 8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-card-s{font:800 3.4cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-how{margin:4cqh 0 2cqh;padding:0 0 0 5cqh;font:700 3.9cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-how li{margin:1cqh 0}.yg-frame:not(.yg-port) .yg-opts{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-opt{border:0.6cqh solid #e0d2f7;padding:1.6cqh 3.4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-btn{padding:3.2cqh 7cqh;font:700 5.4cqh/1 'Fredoka',sans-serif;box-shadow:0 1.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-btn:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 #a8287a}.yg-frame:not(.yg-port) .yg-ghost{box-shadow:0 1.4cqh 0 #c9b6f2}.yg-frame:not(.yg-port) .yg-go{margin-top:3cqh;padding:3.6cqh 14cqh;font-size:6.4cqh}.yg-frame:not(.yg-port) .yg-best{margin-top:3cqh;font:800 3.4cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-res-t{font:700 8.6cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-stars{gap:2cqh;margin:2cqh 0 1cqh}.yg-frame:not(.yg-port) .yg-star{font-size:11cqh}.yg-frame:not(.yg-port) .yg-star.on{text-shadow:0 0.8cqh 0 #e09a14}.yg-frame:not(.yg-port) .yg-res-score{font:700 14cqh/1 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-res-sub{font:800 3.8cqh/1.3 'Nunito',sans-serif;margin-top:1cqh}.yg-frame:not(.yg-port) .yg-res-coins{margin:3cqh 0 4cqh;padding:1.6cqh 4cqh;font:800 3.6cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-row{gap:3cqh}.yg-frame:not(.yg-port) .yg-hubwrap{padding:0 0 4cqh}.yg-frame:not(.yg-port) .yg-hhead{padding:5cqh 5cqh 1cqh}.yg-frame:not(.yg-port) .yg-htitle{font:700 10cqh/1 'Fredoka',sans-serif;-webkit-text-stroke:1cqh #6a2fb0;text-shadow:0 1.2cqh 0 #6a2fb0}.yg-frame:not(.yg-port) .yg-hsub{margin-top:2cqh;font:800 3.6cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-mute{right:3cqh;top:3cqh;width:10cqh;height:10cqh;font-size:5cqh}.yg-frame:not(.yg-port) .yg-me{gap:3cqh;margin:2cqh 4cqh 0;padding:2cqh 4cqh 2cqh 2cqh;border-radius:6cqh;box-shadow:0 1.2cqh 0 rgba(80,140,60,0.35)}.yg-frame:not(.yg-port) .yg-me-st{width:28cqh;height:28cqh;border-radius:5cqh}.yg-frame:not(.yg-port) .yg-me-k{font:800 3.2cqh/1 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-me-n{font:700 7.2cqh/1.1 'Fredoka',sans-serif;margin:1cqh 0}.yg-frame:not(.yg-port) .yg-me-h{font:700 3.4cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-strip{gap:2cqh;padding:3cqh 4cqh 3cqh}.yg-frame:not(.yg-port) .yg-pick{width:15cqh;height:15cqh;border:0.8cqh solid #ffffff;box-shadow:0 0.8cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-pick.on{box-shadow:0 0 0 0.8cqh #ffffff, 0 1.2cqh 0 rgba(60,110,40,0.35)}.yg-frame:not(.yg-port) .yg-grid{gap:3.4cqh;padding:1cqh 4cqh 2cqh}.yg-frame:not(.yg-port) .yg-gcard{border-radius:6cqh;padding:2.6cqh 2.6cqh 3cqh;box-shadow:0 1.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gcard:active{transform:translateY(1cqh);box-shadow:0 0.4cqh 0 color-mix(in srgb, var(--gc) 55%, #3b2457)}.yg-frame:not(.yg-port) .yg-gic{height:22cqh;border-radius:4cqh}.yg-frame:not(.yg-port) .yg-gname{margin-top:2cqh;font:700 4.8cqh/1.05 'Fredoka',sans-serif}.yg-frame:not(.yg-port) .yg-gitem{margin-top:0.6cqh;font:800 2.9cqh/1.2 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-gbest{top:3.6cqh;right:3.6cqh;padding:0.8cqh 2cqh;font:800 2.7cqh/1 'Nunito',sans-serif;box-shadow:0 0.4cqh 0 rgba(0,0,0,0.1)}.yg-frame:not(.yg-port) .yg-foot{margin:2cqh 6cqh 0;font:700 3cqh/1.35 'Nunito',sans-serif}.yg-frame:not(.yg-port) .yg-iback{left:3cqh;top:3cqh;width:10cqh;height:10cqh;font:700 8cqh/1 Fredoka,sans-serif;box-shadow:0 0.8cqh 0 rgba(40,10,80,0.35);padding:0 0 1cqh}.yg-frame:not(.yg-port) .yg-isheet{left:4cqh;right:4cqh;bottom:4cqh;border-radius:7cqh;padding:3.4cqh 5cqh 3.4cqh;box-shadow:0 1.6cqh 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqh 14cqh rgba(30,8,60,0.35)}.yg-frame:not(.yg-port) .yg-ihead{gap:2.4cqh;font:800 3.1cqh/1 Nunito,sans-serif}.yg-frame:not(.yg-port) .yg-ihead::before,.yg-frame:not(.yg-port) .yg-ihead::after{height:0.5cqh;border-radius:1cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2cqh 0 0.4cqh;font-size:3.4cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-how li{margin:0.6cqh 0}.yg-frame:not(.yg-port) .yg-isheet .yg-opts{margin:1.4cqh 0 0.2cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-go{margin-top:2cqh;padding:3cqh 13cqh;font-size:6cqh}.yg-frame:not(.yg-port) .yg-isheet .yg-best{margin-top:1.8cqh}.yg-frame:not(.yg-port){width:min(900px,calc(100vw - 24px),calc((100dvh - 24px) * 2.1667));aspect-ratio:780/360;container-type:size;border-radius:26px;}.yg-frame:not(.yg-port) .yg-isheet{left:auto;right:3cqh;top:3cqh;bottom:3cqh;width:43%;display:flex;flex-direction:column;justify-content:center;padding:3.4cqh 5cqh;border-radius:7cqh;}.yg-frame:not(.yg-port) .yg-isheet .yg-how{margin:2.4cqh 0 0.6cqh;font-size:3.7cqh;}.yg-frame:not(.yg-port) .yg-ov:not(.yg-intro){padding:4cqh;}.yg-frame:not(.yg-port) .yg-card{width:auto;min-width:46%;max-width:60%;padding:4.4cqh 7cqh 4cqh;}.yg-frame:not(.yg-port) .yg-hubwrap{display:grid;grid-template-columns:37% minmax(0,1fr);grid-template-rows:auto auto auto 1fr;overflow:hidden;padding:0;background:linear-gradient(180deg,#8fd0ff 0%,#bfe6ff 30%,#bfe6ff 32%,#a8dc8a 32.2%,#8fcf73 100%);}.yg-frame:not(.yg-port) .yg-hhead{grid-column:1;grid-row:1;padding:4.5cqh 4cqh 1cqh;}.yg-frame:not(.yg-port) .yg-htitle{font-size:9cqh;}.yg-frame:not(.yg-port) .yg-hsub{font-size:3.4cqh;margin-top:1.6cqh;}.yg-frame:not(.yg-port) .yg-mute{right:auto;left:3cqh;top:3cqh;width:9cqh;height:9cqh;font-size:4.4cqh;}.yg-frame:not(.yg-port) .yg-me{grid-column:1;grid-row:2;margin:1.6cqh 3cqh 0 4cqh;}.yg-frame:not(.yg-port) .yg-me-st{width:25cqh;height:25cqh;}.yg-frame:not(.yg-port) .yg-strip{grid-column:1;grid-row:3;padding:2.6cqh 3cqh 2cqh 4cqh;}.yg-frame:not(.yg-port) .yg-foot{grid-column:1;grid-row:4;align-self:end;margin:0 4cqh 3cqh;font-size:2.7cqh;}.yg-frame:not(.yg-port) .yg-grid{grid-column:2;grid-row:1 / 5;overflow-y:auto;align-content:start;grid-template-columns:repeat(3,minmax(0,1fr));gap:3cqh;padding:4cqh 4cqh 5cqh 1cqh;scrollbar-width:thin;}.yg-frame:not(.yg-port) .yg-gic{height:19cqh;}.yg-frame:not(.yg-port) .yg-hint{left:auto;right:3cqh;bottom:2.6cqh;max-width:44%;text-align:right;}")));
InvokeC(GetC(G("document"), "head", ref _ic[376]), "appendChild", ref _ic[377], st_1191);
return default;
}, 0, "cssL", false), V.Undef);
Call(Fn((V _self1192, int _argc1193, V _a1195, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
V st_1199 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[378], ((V)("yg-v2-css"))))) {
return default;
}
st_1199 = InvokeC(G("document"), "createElement", ref _ic[379], ((V)("style")));
Set(st_1199, "id", ((V)("yg-v2-css")));
Set(st_1199, "textContent", ((V)(JsStrBuf.Begin().S(".yg-ov.yg-show.yg-intro{display:block;padding:0;background:#24103e;}").S(".yg-iart{position:absolute;inset:0;}.yg-iart svg{width:100%;height:100%;display:block;}").S(".yg-iback{position:absolute;left:3cqw;top:3cqw;z-index:2;width:10cqw;height:10cqw;border-radius:50%;border:0;background:#ffffff;color:#6a2fb0;font:700 8cqw/1 Fredoka,sans-serif;box-shadow:0 0.8cqw 0 rgba(40,10,80,0.35);cursor:pointer;padding:0 0 1cqw;}").S(".yg-iback:focus-visible{outline:3px solid #ffffff;outline-offset:2px;}").S(".yg-isheet{position:absolute;left:4cqw;right:4cqw;bottom:4cqw;box-sizing:border-box;background:rgba(255,255,255,0.97);border-radius:7cqw;padding:3.4cqw 5cqw 3.4cqw;text-align:center;").S("box-shadow:0 1.6cqw 0 color-mix(in srgb,var(--gc) 60%,#3b2457),0 5cqw 14cqw rgba(30,8,60,0.35);animation:ygPop .35s cubic-bezier(.2,1.4,.4,1);}").S(".yg-ihead{display:flex;align-items:center;gap:2.4cqw;font:800 3.1cqw/1 Nunito,sans-serif;letter-spacing:0.12em;text-transform:uppercase;color:color-mix(in srgb,var(--gc) 50%,#3b2457);}").S(".yg-ihead::before,.yg-ihead::after{content:\"\";height:0.5cqw;flex:1;border-radius:1cqw;background:color-mix(in srgb,var(--gc) 40%,#ffffff);}").S(".yg-isheet .yg-how{margin:2cqw 0 0.4cqw;font-size:3.4cqw;line-height:1.25;}.yg-isheet .yg-how li{margin:0.6cqw 0;}").S(".yg-isheet .yg-opts{margin:1.4cqw 0 0.2cqw;}.yg-isheet .yg-go{margin-top:2cqw;padding:3cqw 13cqw;font-size:6cqw;}.yg-isheet .yg-best{margin-top:1.8cqw;}").S(".yg-introing .yg-top,.yg-introing .yg-hint{visibility:hidden;}").End())));
InvokeC(GetC(G("document"), "head", ref _ic[380]), "appendChild", ref _ic[381], st_1199);
return default;
}, 0, "css", false), V.Undef);
pid_32 = 0D;
Set(YG_12, "SETS", Arr(((V)("snack")), ((V)("fruit")), ((V)("pet"))));
thumb_36 = Fn((V _arrowThis1207, int _argc1200, V c_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
V R_1208 = default;
V s_1209 = default;
R_1208 = GetC(G("window"), "SquishSquad", ref _ic[382]);
s_1209 = InvokeC(R_1208, "src", ref _ic[384], GetC(c_1206, "id", ref _ic[383]));
return ((GetC(G("window"), "SQ_THUMBS", ref _ic[385]) is var _t1210 && !Truthy(_t1210) ? _t1210 : GetK(GetC(G("window"), "SQ_THUMBS", ref _ic[386]), s_1209)) is var _t1211 && Truthy(_t1211) ? _t1211 : s_1209);
return default;
}, 1, "", true);
Set(YG_12, "mount", Fn((V _self1212, int _argc1213, V el_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
V root_1220 = default;
V app_1221 = default;
V stop_1222 = default;
V hubC_1223 = default;
V frame_1224 = default;
V hubEl_1225 = default;
V drawHub_1226 = default;
if (_self1212.IsNullish) _self1212 = GlobalV;
drawHub_1226 = Fn((V _self1227, int _argc1228, V _a1230, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
V pc_1234 = default;
V head_1235 = default;
V mute_1236 = default;
V me_1237 = default;
V meSt_1238 = default;
V meTx_1239 = default;
V strip_1240 = default;
V grid_1241 = default;
if (_self1227.IsNullish) _self1227 = GlobalV;
if (Truthy(hubC_1223)) {
InvokeC(hubC_1223, "destroy", ref _ic[387]);
hubC_1223 = V.Null;
}
Set(hubEl_1225, "innerHTML", ((V)("")));
pc_1234 = Call(playerC_35, V.Undef);
head_1235 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hhead"))).V, hubEl_1225);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-htitle"))).V, head_1235, ((V)("Yard Games")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hsub"))).V, head_1235, ((V)("Play with the games in your backyard")));
mute_1236 = Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-mute"))).Put("aria-label", ((V)("Sound on or off"))).Put("onclick", Fn((V _arrowThis1248, int _argc1242, V _a1244, V _a1245, V _a1246, V _a1247, V[] _rest1243) => {
muted_26 = (!(Truthy(muted_26)) ? V.True : V.False);
try {
InvokeC(G("localStorage"), "setItem", ref _ic[388], ((V)(JsStrBuf.Begin().V(LS_22).S(".mute").End())), ((V)((Truthy(muted_26) ? "1" : "0"))));
} catch (System.Exception _ex1249) {
V e_1250 = default;
e_1250 = Caught(_ex1249);

}
Set(mute_1236, "textContent", ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
return default;
}, 0, "onclick", true)).V, head_1235, ((V)((Truthy(muted_26) ? "\ud83d\udd07" : "\ud83d\udd0a"))));
me_1237 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me"))).V, hubEl_1225);
meSt_1238 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-st"))).V, me_1237);
meTx_1239 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-tx"))).V, me_1237);
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-k"))).V, meTx_1239, ((V)("Your player")));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-n"))).V, meTx_1239, (Truthy(pc_1234) ? GetC(pc_1234, "name", ref _ic[389]) : ((V)("\u2026"))));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-me-h"))).V, meTx_1239, ((V)("Pick anyone below")));
if (Truthy(pc_1234)) {
hubC_1223 = InvokeC(YG_12, "creature", ref _ic[391], meSt_1238, GetC(pc_1234, "key", ref _ic[390]), NewObj(4).Put("x", ((V)((W_10 / 2D)))).Put("y", ((V)((H_11 * 0.92)))).Put("size", ((V)((H_11 * 0.95)))).Put("shadow", ((V)(1D))).V);
OpSet(GetC(GetC(hubC_1223, "host", ref _ic[392]), "style", ref _ic[393]), "cssText", 0, ((V)(";left:0;top:0;width:100%;height:100%;")));
InvokeC(hubC_1223, "play", ref _ic[394], ((V)("happy")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1265, int _argc1259, V _a1261, V _a1262, V _a1263, V _a1264, V[] _rest1260) => {
return (hubC_1223 is var _t1266 && !Truthy(_t1266) ? _t1266 : InvokeC(hubC_1223, "play", ref _ic[396], ((V)("idle"))));
}, 0, "", true), ((V)(2400D)));
}
strip_1240 = Call(D_14, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-strip"))).Put("role", ((V)("list"))).V, hubEl_1225);
InvokeC(Call(roster_34, V.Undef), "forEach", ref _ic[403], Fn((V _arrowThis1274, int _argc1267, V c_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
V b_1275 = default;
b_1275 = Call(D_14, V.Undef, ((V)("button")), NewObj(5).Put("cls", ((V)(string.Concat("yg-pick", (Truthy((pc_1234 is var _t1276 && !Truthy(_t1276) ? _t1276 : (SEq(GetC(c_1273, "id", ref _ic[397]), GetC(pc_1234, "id", ref _ic[398])) ? V.True : V.False))) ? " on" : ""))))).Put("aria-label", GetC(c_1273, "name", ref _ic[399])).Put("title", GetC(c_1273, "name", ref _ic[400])).Put("role", ((V)("listitem"))).Put("onclick", Fn((V _arrowThis1283, int _argc1277, V _a1279, V _a1280, V _a1281, V _a1282, V[] _rest1278) => {
Set(SAVE_23, "player", GetC(c_1273, "id", ref _ic[401]));
Call(save_24, V.Undef);
InvokeC(SFX_30, "pop", ref _ic[402]);
Call(drawHub_1226, V.Undef);
return default;
}, 0, "onclick", true)).V, strip_1240);
Call(D_14, V.Undef, ((V)("img")), NewObj(3).Put("src", Call(thumb_36, V.Undef, c_1273)).Put("alt", ((V)(""))).Put("loading", ((V)("lazy"))).V, b_1275);
return default;
}, 1, "", true));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1298, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
V on_1291 = default;
on_1291 = InvokeC(strip_1240, "querySelector", ref _ic[408], ((V)(".on")));
if (Truthy(on_1291)) {
Set(strip_1240, "scrollLeft", ((V)(((ToNum(GetC(on_1291, "offsetLeft", ref _ic[409])) - (ToNum(GetC(strip_1240, "clientWidth", ref _ic[410])) / 2D)) + (ToNum(GetC(on_1291, "offsetWidth", ref _ic[411])) / 2D)))));
}
return default;
}, 0, "", true), ((V)(30D)));
grid_1241 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-grid"))).V, hubEl_1225);
InvokeC(GetC(YG_12, "GAMES", ref _ic[427]), "forEach", ref _ic[428], Fn((V _arrowThis1306, int _argc1299, V G_1305, V _a1302, V _a1303, V _a1304, V[] _rest1300) => {
V b_1307 = default;
V ic_1308 = default;
b_1307 = Call(D_14, V.Undef, ((V)("button")), NewObj(3).Put("cls", ((V)("yg-gcard"))).Put("style", ((V)(JsStrBuf.Begin().S("--gc:").V((GetC(G_1305, "color", ref _ic[412]) is var _t1309 && Truthy(_t1309) ? _t1309 : ((V)("#ff8a3d")))).End()))).Put("onclick", Fn((V _arrowThis1316, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
InvokeC(SFX_30, "pop", ref _ic[413]);
InvokeC(app_1221, "play", ref _ic[414], G_1305);
return default;
}, 0, "onclick", true)).V, grid_1241);
ic_1308 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gic"))).V, b_1307);
Set(ic_1308, "innerHTML", (GetC(G_1305, "icon", ref _ic[415]) is var _t1317 && Truthy(_t1317) ? _t1317 : ((V)(""))));
if (Truthy((GetC(ic_1308, "firstChild", ref _ic[416]) is var _t1318 && !Truthy(_t1318) ? _t1318 : GetC(GetC(ic_1308, "firstChild", ref _ic[417]), "setAttribute", ref _ic[418])))) {
InvokeC(GetC(ic_1308, "firstChild", ref _ic[419]), "setAttribute", ref _ic[420], ((V)("preserveAspectRatio")), ((V)("xMidYMid slice")));
}
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gname"))).V, b_1307, GetC(G_1305, "name", ref _ic[421]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gitem"))).V, b_1307, GetC(G_1305, "item", ref _ic[422]));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-gbest"))).V, b_1307, ((V)((Truthy(GetK(GetC(SAVE_23, "best", ref _ic[425]), GetC(G_1305, "id", ref _ic[426]))) ? JsStrBuf.Begin().S("\u2605 Best ").V(GetK(GetC(SAVE_23, "best", ref _ic[423]), GetC(G_1305, "id", ref _ic[424]))).End() : "New!"))));
return default;
}, 1, "", true));
Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-foot"))).V, hubEl_1225, ((V)("Examples of the backyard mini games. Coins are shown as a preview and not added to your wallet.")));
return default;
}, 0, "drawHub", false);
Set(el_1219, "innerHTML", ((V)("")));
root_1220 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-root"))).V, el_1219);
app_1221 = NewObj(1).Put("root", root_1220).V;
stop_1222 = V.Null;
hubC_1223 = V.Null;
frame_1224 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-frame"))).V, root_1220);
Set(app_1221, "frame", frame_1224);
Set(app_1221, "stage", Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-stage"))).V, frame_1224));
hubEl_1225 = Call(D_14, V.Undef, ((V)("div")), NewObj(1).Put("cls", ((V)("yg-hubwrap"))).V, frame_1224);
Set(app_1221, "hub", Fn((V _arrowThis1325, int _argc1319, V _a1321, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
if (Truthy(stop_1222)) {
Call(stop_1222, V.Undef);
stop_1222 = V.Null;
}
W_10 = 780D;
H_11 = 360D;
Set(YG_12, "W", ((V)(W_10)));
Set(YG_12, "H", ((V)(H_11)));
InvokeC(GetC(frame_1224, "classList", ref _ic[429]), "remove", ref _ic[430], ((V)("yg-port")));
Set(GetC(app_1221, "stage", ref _ic[431]), "innerHTML", ((V)("")));
Set(GetC(GetC(app_1221, "stage", ref _ic[432]), "style", ref _ic[433]), "display", ((V)("none")));
Set(GetC(hubEl_1225, "style", ref _ic[434]), "display", ((V)("")));
Call(drawHub_1226, V.Undef);
return default;
}, 0, "", true));
Set(app_1221, "play", Fn((V _arrowThis1333, int _argc1326, V G_1332, V _a1329, V _a1330, V _a1331, V[] _rest1327) => {
if (Truthy(stop_1222)) {
Call(stop_1222, V.Undef);
stop_1222 = V.Null;
}
if (Truthy(hubC_1223)) {
InvokeC(hubC_1223, "destroy", ref _ic[435]);
hubC_1223 = V.Null;
}
InvokeC(GetC(frame_1224, "classList", ref _ic[437]), "toggle", ref _ic[438], ((V)("yg-port")), (!(Truthy(GetC(G_1332, "land", ref _ic[436]))) ? V.True : V.False));
Set(GetC(hubEl_1225, "style", ref _ic[439]), "display", ((V)("none")));
Set(GetC(GetC(app_1221, "stage", ref _ic[440]), "style", ref _ic[441]), "display", ((V)("")));
stop_1222 = Call(run_33, V.Undef, app_1221, G_1332);
return default;
}, 1, "", true));
Set(YG_12, "_hub", Fn((V _arrowThis1340, int _argc1334, V _a1336, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
if (!(Truthy(stop_1222))) {
Call(drawHub_1226, V.Undef);
}
return default;
}, 0, "", true));
Set(YG_12, "_app", app_1221);
InvokeC(app_1221, "hub", ref _ic[442]);
return app_1221;
return default;
}, 1, "", false));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
