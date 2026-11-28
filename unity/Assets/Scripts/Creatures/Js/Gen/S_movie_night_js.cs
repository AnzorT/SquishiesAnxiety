// movie-night.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_night_js
    {

        // bk (movie-night.js:115), called directly
        static double H416(double x_417) { return ((1D + (2D * Pow((x_417 - 1D), 3D))) + Pow((x_417 - 1D), 2D)); }
        // mtof (movie-night.js:26), called directly
        static double H1759(double m_1716) { return (440D * Pow(2D, ((m_1716 - 69D) / 12D))); }
        static readonly IC[] _ic = new IC[1027];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
double BEAT_8 = 0;
double DIM_9 = 0;
double AD_10 = 0;
double UP_11 = 0;
double STEP_12 = 0;
V INK_13 = default;
V NOTE_14 = default;
V NC_15 = default;
V csrc_16 = default;
V cl_17 = default;
V E_18 = default;
V P_19 = default;
V A_20 = default;
V CUR_21 = default;
V ac_22 = default;
V mtof_23 = default;
V env_24 = default;
V tone_25 = default;
V noise_26 = default;
V kick_27 = default;
V snare_28 = default;
V hat_29 = default;
V bass_30 = default;
V lead_31 = default;
V bell_32 = default;
V chord_33 = default;
V crash_34 = default;
V squishS_35 = default;
V PROG_36 = default;
V MEL_37 = default;
V groove_38 = default;
V K_39 = default;
V J_40 = default;
V startJam_41 = default;
V stopJam_42 = default;
V resetEl_43 = default;
V toggle_44 = default;
V stop_45 = default;
V TH_46 = default;
V L_47 = default;
V RM_48 = default;
V prevReady_49 = default;
V SH_50 = default;
V ART_51 = default;
V FZ_52 = default;
double FZD_53 = 0;
V noProp_54 = default;
V el_55 = default;
V nodes_56 = default;
V ovl_57 = default;
V focus_58 = default;
V fsApi_59 = default;
V fzOff_60 = default;
V fzEnd_61 = default;
V bk_62 = default;
V fzStep_63 = default;
V theater_64 = default;
V centerOf_65 = default;
V quad_66 = default;
V hull_67 = default;
V ML_68 = default;
V AdMv_69 = default;
V lsG_70 = default;
V lsS_71 = default;
V fmt_72 = default;
V REACT_73 = default;
V CAST_74 = default;
V unlocked_75 = default;
V pickMv_76 = default;
V mkFilm_77 = default;
V mkBus_78 = default;
V killBus_79 = default;
V idxOf_80 = default;
V savePos_81 = default;
V play_82 = default;
V setPause_83 = default;
V sched_84 = default;
V cues_85 = default;
V popOut_86 = default;
V confetti_87 = default;
V stopShow_88 = default;
V ICON_89 = default;
V mkUI_90 = default;
V menu_91 = default;
V uiUpd_92 = default;
V adAudio_93 = default;
V OUT_94 = default;
V mkVideo_95 = default;
V RAF_96 = default;
V TO_97 = default;
V loop_98 = default;
V spawn_99 = default;
V bounce_100 = default;
V frame_101 = default;
V subs_102 = default;
V emit_103 = default;
if (_self1.IsNullish) _self1 = GlobalV;
ac_22 = Fn((V _self104, int _argc105, V _a107, V _a108, V _a109, V _a110, V[] _rest106) => {
V AC_111 = default;
V c_112 = default;
V comp_113 = default;
V n_114 = default;
V b_115 = default;
V d_116 = default;
if (_self104.IsNullish) _self104 = GlobalV;
if (Truthy(GetC(A_20, "ctx", ref _ic[0]))) {
if (SEqS(GetC(GetC(A_20, "ctx", ref _ic[1]), "state", ref _ic[2]), "suspended")) {
InvokeC(GetC(A_20, "ctx", ref _ic[3]), "resume", ref _ic[4]);
}
return GetC(A_20, "ctx", ref _ic[5]);
}
AC_111 = (GetC(G("window"), "AudioContext", ref _ic[6]) is var _t117 && Truthy(_t117) ? _t117 : GetC(G("window"), "webkitAudioContext", ref _ic[7]));
if (!(Truthy(AC_111))) {
return V.Null;
}
c_112 = Set(A_20, "ctx", New(AC_111));
comp_113 = InvokeC(c_112, "createDynamicsCompressor", ref _ic[8]);
Set(GetC(comp_113, "threshold", ref _ic[9]), "value", ((V)((-14D))));
Set(GetC(comp_113, "ratio", ref _ic[10]), "value", ((V)(4D)));
InvokeC(comp_113, "connect", ref _ic[12], GetC(c_112, "destination", ref _ic[11]));
Set(A_20, "out", InvokeC(c_112, "createGain", ref _ic[13]));
Set(GetC(GetC(A_20, "out", ref _ic[14]), "gain", ref _ic[15]), "value", ((V)(0.5)));
InvokeC(GetC(A_20, "out", ref _ic[16]), "connect", ref _ic[17], comp_113);
n_114 = GetC(c_112, "sampleRate", ref _ic[18]);
b_115 = InvokeC(c_112, "createBuffer", ref _ic[19], ((V)(1D)), n_114, n_114);
d_116 = InvokeC(b_115, "getChannelData", ref _ic[20], ((V)(0D)));
{
double i_118 = 0;
i_118 = 0D;
while (true) {
if (!(Lt(((V)(i_118)), n_114))) break;
SetIdx(d_116, i_118, ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[21])) * 2D) - 1D))));
i_118++;
}
}
Set(A_20, "nb", b_115);
return c_112;
return default;
}, 0, "ac", false);
env_24 = Fn((V _self120, int _argc121, V g_127, V t_128, V v_129, V at_130, V[] _rest122) => {
V dur_131 = default;
V sus_132 = default;
if (_self120.IsNullish) _self120 = GlobalV;
dur_131 = (_argc121 > 4 ? _rest122[0] : V.Undef);
sus_132 = (_argc121 > 5 ? _rest122[1] : V.Undef);
InvokeC(GetC(g_127, "gain", ref _ic[22]), "setValueAtTime", ref _ic[23], ((V)(0.0001)), t_128);
InvokeC(GetC(g_127, "gain", ref _ic[24]), "exponentialRampToValueAtTime", ref _ic[25], ((V)(Max(ToNum(v_129), 0.0002))), Add(t_128, at_130));
if (Truthy(sus_132)) {
double h_133 = 0;
h_133 = Max(ToNum(Add(t_128, at_130)), ToNum(Add(t_128, ((V)((ToNum(dur_131) * 0.72))))));
InvokeC(GetC(g_127, "gain", ref _ic[26]), "setValueAtTime", ref _ic[27], ((V)(Max(ToNum(v_129), 0.0002))), ((V)(h_133)));
}
InvokeC(GetC(g_127, "gain", ref _ic[28]), "exponentialRampToValueAtTime", ref _ic[29], ((V)(0.0001)), Add(t_128, dur_131));
return default;
}, 6, "env", false);
tone_25 = Fn((V _self134, int _argc135, V t_141, V f_142, V dur_143, V _a140, V[] _rest136) => {
V c_146 = default;
V os_147 = default;
V g_148 = default;
V node_149 = default;
V o_145 = default;
if (_self134.IsNullish) _self134 = GlobalV;
{ V _t144 = _a140; if (_t144.IsUndef) _t144 = NewObj(0).V;
o_145 = _t144; }
c_146 = GetC(A_20, "ctx", ref _ic[30]);
if (!(Truthy(c_146))) {
return default;
}
os_147 = InvokeC(c_146, "createOscillator", ref _ic[31]);
g_148 = InvokeC(c_146, "createGain", ref _ic[32]);
Set(os_147, "type", (GetC(o_145, "type", ref _ic[33]) is var _t150 && Truthy(_t150) ? _t150 : ((V)("sine"))));
InvokeC(GetC(os_147, "frequency", ref _ic[34]), "setValueAtTime", ref _ic[35], f_142, t_141);
if (Truthy(GetC(o_145, "to", ref _ic[36]))) {
InvokeC(GetC(os_147, "frequency", ref _ic[39]), "exponentialRampToValueAtTime", ref _ic[40], GetC(o_145, "to", ref _ic[37]), Add(t_141, (GetC(o_145, "slide", ref _ic[38]) is var _t151 && Truthy(_t151) ? _t151 : dur_143)));
}
if (Truthy(GetC(o_145, "vib", ref _ic[41]))) {
V lf_152 = default;
V lg_153 = default;
lf_152 = InvokeC(c_146, "createOscillator", ref _ic[42]);
lg_153 = InvokeC(c_146, "createGain", ref _ic[43]);
Set(GetC(lf_152, "frequency", ref _ic[45]), "value", GetIdx(GetC(o_145, "vib", ref _ic[44]), 0D));
InvokeC(GetC(lg_153, "gain", ref _ic[46]), "setValueAtTime", ref _ic[47], ((V)(0D)), t_141);
InvokeC(GetC(lg_153, "gain", ref _ic[49]), "linearRampToValueAtTime", ref _ic[50], GetIdx(GetC(o_145, "vib", ref _ic[48]), 1D), Add(t_141, ((V)(Min(0.35, (ToNum(dur_143) * 0.4))))));
InvokeC(lf_152, "connect", ref _ic[51], lg_153);
InvokeC(lg_153, "connect", ref _ic[53], GetC(os_147, "frequency", ref _ic[52]));
InvokeC(lf_152, "start", ref _ic[54], t_141);
InvokeC(lf_152, "stop", ref _ic[55], Add(Add(t_141, dur_143), ((V)(0.05))));
}
node_149 = os_147;
if (Truthy(GetC(o_145, "lp", ref _ic[56]))) {
V lp_154 = default;
lp_154 = InvokeC(c_146, "createBiquadFilter", ref _ic[57]);
Set(lp_154, "type", ((V)("lowpass")));
Set(GetC(lp_154, "frequency", ref _ic[59]), "value", GetC(o_145, "lp", ref _ic[58]));
InvokeC(os_147, "connect", ref _ic[60], lp_154);
node_149 = lp_154;
}
InvokeC(node_149, "connect", ref _ic[61], g_148);
InvokeC(g_148, "connect", ref _ic[63], (CUR_21 is var _t155 && Truthy(_t155) ? _t155 : GetC(A_20, "out", ref _ic[62])));
Call(env_24, V.Undef, g_148, t_141, (GetC(o_145, "vol", ref _ic[64]) is var _t156 && Truthy(_t156) ? _t156 : ((V)(0.2))), (GetC(o_145, "at", ref _ic[65]) is var _t157 && Truthy(_t157) ? _t157 : ((V)(0.005))), dur_143, GetC(o_145, "sus", ref _ic[66]));
InvokeC(os_147, "start", ref _ic[67], t_141);
InvokeC(os_147, "stop", ref _ic[68], Add(Add(t_141, dur_143), ((V)(0.05))));
return default;
}, 4, "tone", false);
noise_26 = Fn((V _self158, int _argc159, V t_165, V dur_166, V _a163, V _a164, V[] _rest160) => {
V c_169 = default;
V s_170 = default;
V f_171 = default;
V g_172 = default;
V o_168 = default;
if (_self158.IsNullish) _self158 = GlobalV;
{ V _t167 = _a163; if (_t167.IsUndef) _t167 = NewObj(0).V;
o_168 = _t167; }
c_169 = GetC(A_20, "ctx", ref _ic[69]);
if (!(Truthy(c_169))) {
return default;
}
s_170 = InvokeC(c_169, "createBufferSource", ref _ic[70]);
Set(s_170, "buffer", GetC(A_20, "nb", ref _ic[71]));
f_171 = InvokeC(c_169, "createBiquadFilter", ref _ic[72]);
Set(f_171, "type", (GetC(o_168, "ft", ref _ic[73]) is var _t173 && Truthy(_t173) ? _t173 : ((V)("highpass"))));
InvokeC(GetC(f_171, "frequency", ref _ic[75]), "setValueAtTime", ref _ic[76], (GetC(o_168, "f", ref _ic[74]) is var _t174 && Truthy(_t174) ? _t174 : ((V)(6000D))), t_165);
if (Truthy(GetC(o_168, "fTo", ref _ic[77]))) {
InvokeC(GetC(f_171, "frequency", ref _ic[79]), "exponentialRampToValueAtTime", ref _ic[80], GetC(o_168, "fTo", ref _ic[78]), Add(t_165, dur_166));
}
Set(GetC(f_171, "Q", ref _ic[82]), "value", (GetC(o_168, "q", ref _ic[81]) is var _t175 && Truthy(_t175) ? _t175 : ((V)(0.7))));
g_172 = InvokeC(c_169, "createGain", ref _ic[83]);
InvokeC(s_170, "connect", ref _ic[84], f_171);
InvokeC(f_171, "connect", ref _ic[85], g_172);
InvokeC(g_172, "connect", ref _ic[87], (CUR_21 is var _t176 && Truthy(_t176) ? _t176 : GetC(A_20, "out", ref _ic[86])));
Call(env_24, V.Undef, g_172, t_165, (GetC(o_168, "vol", ref _ic[88]) is var _t177 && Truthy(_t177) ? _t177 : ((V)(0.1))), (GetC(o_168, "at", ref _ic[89]) is var _t178 && Truthy(_t178) ? _t178 : ((V)(0.002))), dur_166, GetC(o_168, "sus", ref _ic[90]));
InvokeC(s_170, "start", ref _ic[92], t_165, ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[91])) * 0.5))));
InvokeC(s_170, "stop", ref _ic[93], Add(Add(t_165, dur_166), ((V)(0.05))));
return default;
}, 3, "noise", false);
groove_38 = Fn((V _self179, int _argc180, V t_186, V s_187, V _a184, V _a185, V[] _rest181) => {
double bar_188 = 0;
double i_189 = 0;
V rt_190 = default;
V m_191 = default;
if (_self179.IsNullish) _self179 = GlobalV;
bar_188 = (System.Math.Floor((ToNum(s_187) / 16D)) % 4D);
i_189 = (ToNum(s_187) % 16D);
rt_190 = GetIdx(GetIdx(PROG_36, bar_188), 0D);
if (((i_189 % 4D) == 0D)) {
Call(kick_27, V.Undef, t_186, ((V)(0.85)));
}
if (((bar_188 == 3D) && (i_189 == 14D))) {
Call(kick_27, V.Undef, t_186, ((V)(0.55)));
}
if (((i_189 == 4D) || (i_189 == 12D))) {
Call(snare_28, V.Undef, t_186);
}
if (((i_189 % 2D) == 1D)) {
Call(hat_29, V.Undef, t_186, ((V)((((i_189 % 4D) == 3D) ? 0.09 : 0.05))));
}
if (((i_189 % 2D) == 0D)) {
Call(bass_30, V.Undef, t_186, Add(rt_190, ((V)((((i_189 % 8D) == 6D) ? 12D : 0D)))));
}
if ((i_189 == 0D)) {
Call(chord_33, V.Undef, t_186, GetIdx(GetIdx(PROG_36, bar_188), 1D), ((V)(0.9)), ((V)(0.03)));
}
m_191 = GetIdx(MEL_37, ((i_189 + (bar_188 * 5D)) % 16D));
if (Truthy((m_191 is var _t192 && !Truthy(_t192) ? _t192 : (((bar_188 != 3D) || (i_189 < 10D)) ? V.True : V.False)))) {
Call(lead_31, V.Undef, t_186, m_191);
}
return default;
}, 2, "groove", false);
startJam_41 = Fn((V _self193, int _argc194, V _a196, V _a197, V _a198, V _a199, V[] _rest195) => {
V c_200 = default;
if (_self193.IsNullish) _self193 = GlobalV;
if (Truthy((GetC(J_40, "on", ref _ic[94]) is var _t201 && Truthy(_t201) ? _t201 : SH_50))) {
return default;
}
Set(J_40, "on", (true ? V.True : V.False));
Set(J_40, "p0", Add(InvokeC(G("performance"), "now", ref _ic[95]), ((V)(60D))));
Set(J_40, "step", ((V)(0D)));
c_200 = Call(ac_22, V.Undef);
if (Truthy(c_200)) {
V tick_202 = default;
Set(J_40, "bus", InvokeC(c_200, "createGain", ref _ic[96]));
Set(GetC(GetC(J_40, "bus", ref _ic[98]), "gain", ref _ic[99]), "value", ((V)((Truthy(GetC(J_40, "mute", ref _ic[97])) ? 0.0001 : 1D))));
InvokeC(GetC(J_40, "bus", ref _ic[101]), "connect", ref _ic[102], GetC(A_20, "out", ref _ic[100]));
Set(J_40, "t0", Add(GetC(c_200, "currentTime", ref _ic[103]), ((V)(0.06))));
tick_202 = Fn((V _arrowThis209, int _argc203, V _a205, V _a206, V _a207, V _a208, V[] _rest204) => {
CUR_21 = GetC(J_40, "bus", ref _ic[104]);
while (Lt(Add(GetC(J_40, "t0", ref _ic[105]), ((V)((ToNum(GetC(J_40, "step", ref _ic[106])) * STEP_12)))), Add(GetC(c_200, "currentTime", ref _ic[107]), ((V)(0.2))))) {
Call(groove_38, V.Undef, Add(GetC(J_40, "t0", ref _ic[108]), ((V)((ToNum(GetC(J_40, "step", ref _ic[109])) * STEP_12)))), GetC(J_40, "step", ref _ic[110]));
IncM(J_40, "step", 1D, false);
}
CUR_21 = V.Null;
return default;
}, 0, "", true);
Call(tick_202, V.Undef);
Set(J_40, "timer", Call(G("setInterval"), V.Undef, tick_202, ((V)(40D))));
}
return default;
}, 0, "startJam", false);
stopJam_42 = Fn((V _self210, int _argc211, V _a213, V _a214, V _a215, V _a216, V[] _rest212) => {
V b_217 = default;
V c_218 = default;
if (_self210.IsNullish) _self210 = GlobalV;
if (!(Truthy(GetC(J_40, "on", ref _ic[111])))) {
return default;
}
Set(J_40, "on", (false ? V.True : V.False));
Call(G("clearInterval"), V.Undef, GetC(J_40, "timer", ref _ic[113]));
b_217 = GetC(J_40, "bus", ref _ic[114]);
c_218 = GetC(A_20, "ctx", ref _ic[115]);
Set(J_40, "bus", V.Null);
if (Truthy((b_217 is var _t219 && !Truthy(_t219) ? _t219 : c_218))) {
InvokeC(GetC(b_217, "gain", ref _ic[117]), "setTargetAtTime", ref _ic[118], ((V)(0.0001)), GetC(c_218, "currentTime", ref _ic[116]), ((V)(0.05)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis235, int _argc229, V _a231, V _a232, V _a233, V _a234, V[] _rest230) => {
try {
InvokeC(b_217, "disconnect", ref _ic[120]);
} catch (System.Exception _ex236) {
V e_228 = default;
e_228 = Caught(_ex236);

}
return default;
}, 0, "", true), ((V)(400D)));
}
return default;
}, 0, "stopJam", false);
resetEl_43 = Fn((V _self237, int _argc238, V el_244, V _a241, V _a242, V _a243, V[] _rest239) => {
if (_self237.IsNullish) _self237 = GlobalV;
if (Truthy(el_244)) {
Set(GetC(el_244, "style", ref _ic[121]), "transform", ((V)("")));
Set(el_244, "_mnB", V.Undef);
}
return default;
}, 1, "resetEl", false);
toggle_44 = Fn((V _self245, int _argc246, V key_252, V get_253, V _a250, V _a251, V[] _rest247) => {
if (_self245.IsNullish) _self245 = GlobalV;
if (Truthy(InvokeC(K_39, "has", ref _ic[122], key_252))) {
Call(stop_45, V.Undef, key_252);
return (false ? V.True : V.False);
}
InvokeC(K_39, "set", ref _ic[123], key_252, get_253);
Call(startJam_41, V.Undef);
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return (true ? V.True : V.False);
return default;
}, 2, "toggle", false);
stop_45 = Fn((V _self254, int _argc255, V key_261, V _a258, V _a259, V _a260, V[] _rest256) => {
V g_262 = default;
V o_263 = default;
if (_self254.IsNullish) _self254 = GlobalV;
g_262 = InvokeC(K_39, "get", ref _ic[124], key_261);
if (!(Truthy(g_262))) {
return default;
}
o_263 = Call(g_262, V.Undef);
if (Truthy(o_263)) {
Call(resetEl_43, V.Undef, GetC(o_263, "el", ref _ic[125]));
}
InvokeC(K_39, "delete", ref _ic[126], key_261);
if (!(Truthy(GetC(K_39, "size", ref _ic[127])))) {
Call(stopJam_42, V.Undef);
}
Call(emit_103, V.Undef);
return default;
}, 1, "stop", false);
el_55 = Fn((V _self264, int _argc265, V tag_271, V css_272, V parent_273, V txt_274, V[] _rest266) => {
V n_275 = default;
if (_self264.IsNullish) _self264 = GlobalV;
n_275 = InvokeC(G("document"), "createElement", ref _ic[128], tag_271);
if (Truthy(css_272)) {
Set(GetC(n_275, "style", ref _ic[129]), "cssText", css_272);
}
if (!txt_274.IsNullish) {
Set(n_275, "textContent", txt_274);
}
if (Truthy(parent_273)) {
InvokeC(parent_273, "appendChild", ref _ic[130], n_275);
}
return n_275;
return default;
}, 4, "el", false);
nodes_56 = Fn((V _self276, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
V N_283 = default;
if (_self276.IsNullish) _self276 = GlobalV;
if (Truthy(GetC(L_47, "_mn", ref _ic[131]))) {
return GetC(L_47, "_mn", ref _ic[132]);
}
N_283 = NewObj(0).V;
Set(N_283, "dim", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:-60px;opacity:0;")), L_47));
Set(N_283, "svg", InvokeC(G("document"), "createElementNS", ref _ic[133], ((V)("http://www.w3.org/2000/svg")), ((V)("svg"))));
InvokeC(GetC(N_283, "svg", ref _ic[134]), "setAttribute", ref _ic[135], ((V)("style")), ((V)("position:absolute;left:0;top:0;width:100%;height:100%;overflow:visible;")));
InvokeC(L_47, "appendChild", ref _ic[137], GetC(N_283, "svg", ref _ic[136]));
Set(GetC(N_283, "svg", ref _ic[138]), "innerHTML", ((V)("<defs><linearGradient id=\"mnBeam\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.8\"></stop><stop offset=\"1\" stop-color=\"#d6ecff\" stop-opacity=\"0.14\"></stop></linearGradient></defs><polygon fill=\"url(#mnBeam)\" opacity=\"0\"></polygon><g></g>")));
Set(N_283, "grad", InvokeC(GetC(N_283, "svg", ref _ic[139]), "querySelector", ref _ic[140], ((V)("linearGradient"))));
Set(N_283, "beam", InvokeC(GetC(N_283, "svg", ref _ic[141]), "querySelector", ref _ic[142], ((V)("polygon"))));
Set(N_283, "links", InvokeC(GetC(N_283, "svg", ref _ic[143]), "querySelector", ref _ic[144], ((V)("g"))));
Set(N_283, "vh", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;")), L_47));
Set(N_283, "fb", Call(el_55, V.Undef, ((V)("button")), ((V)("position:absolute;left:0;top:0;width:34px;height:34px;border-radius:50%;border:2px solid #8a6420;background:#e2b14a;color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;pointer-events:none;opacity:0;transform:scale(0.6);transition:opacity .25s ease, transform .25s cubic-bezier(.3,1.6,.5,1);box-shadow:0 3px 0 rgba(90,58,30,0.35), 0 0 0 3px rgba(255,236,170,0.3);z-index:4;")), L_47));
Set(GetC(N_283, "fb", ref _ic[146]), "innerHTML", GetC(ICON_89, "full", ref _ic[145]));
Set(GetC(N_283, "fb", ref _ic[147]), "title", ((V)("Watch full screen")));
InvokeC(GetC(N_283, "fb", ref _ic[148]), "setAttribute", ref _ic[149], ((V)("aria-label")), ((V)("Watch full screen")));
Call(noProp_54, V.Undef, GetC(N_283, "fb", ref _ic[150]));
Set(GetC(N_283, "fb", ref _ic[151]), "onclick", Fn((V _arrowThis290, int _argc284, V _a286, V _a287, V _a288, V _a289, V[] _rest285) => {
return Call(focus_58, V.Undef, (true ? V.True : V.False));
}, 0, "", true));
Set(L_47, "_mn", N_283);
Call(mkUI_90, V.Undef, N_283);
return N_283;
return default;
}, 0, "nodes", false);
ovl_57 = Fn((V _self291, int _argc292, V N_298, V _a295, V _a296, V _a297, V[] _rest293) => {
V ov_299 = default;
if (_self291.IsNullish) _self291 = GlobalV;
if (Truthy(GetC(N_298, "ov", ref _ic[152]))) {
return GetC(N_298, "ov", ref _ic[153]);
}
ov_299 = Set(N_298, "ov", Call(el_55, V.Undef, ((V)("div")), ((V)("position:fixed;left:0;top:0;width:100vw;height:100vh;z-index:2147483000;display:none;pointer-events:auto;overflow:hidden;")), GetC(G("document"), "body", ref _ic[154])));
Set(N_298, "bd", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:rgba(0,0,0,0);")), ov_299));
Set(N_298, "fv", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;")), ov_299));
Set(N_298, "gl", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:0;height:0;pointer-events:none;opacity:0;background:linear-gradient(105deg,rgba(255,255,255,0) 40%,rgba(255,255,255,0.3) 50%,rgba(255,255,255,0) 60%);background-size:300% 100%;background-repeat:no-repeat;")), ov_299));
Set(N_298, "xb", Call(el_55, V.Undef, ((V)("button")), ((V)("position:absolute;top:22px;right:28px;width:40px;height:40px;border-radius:50%;border:2px solid #8a6420;background:#e2b14a;color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;opacity:0;transition:opacity .3s ease;box-shadow:0 3px 0 rgba(0,0,0,0.45);")), ov_299));
Set(GetC(N_298, "xb", ref _ic[156]), "innerHTML", GetC(ICON_89, "shrink", ref _ic[155]));
Set(GetC(N_298, "xb", ref _ic[157]), "title", ((V)("Back to the room")));
InvokeC(GetC(N_298, "xb", ref _ic[158]), "setAttribute", ref _ic[159], ((V)("aria-label")), ((V)("Back to the room")));
Set(GetC(N_298, "xb", ref _ic[160]), "onclick", Fn((V _arrowThis306, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
return Call(focus_58, V.Undef, (false ? V.True : V.False));
}, 0, "", true));
Call(noProp_54, V.Undef, ov_299);
InvokeC(Arr(((V)("pointermove")), ((V)("pointerdown"))), "forEach", ref _ic[163], Fn((V _arrowThis314, int _argc307, V ev_313, V _a310, V _a311, V _a312, V[] _rest308) => {
return InvokeC(ov_299, "addEventListener", ref _ic[162], ev_313, Fn((V _arrowThis321, int _argc315, V _a317, V _a318, V _a319, V _a320, V[] _rest316) => {
Set(FZ_52, "ctl", InvokeC(G("performance"), "now", ref _ic[161]));
return default;
}, 0, "", true));
}, 1, "", true));
return ov_299;
return default;
}, 1, "ovl", false);
focus_58 = Fn((V _self322, int _argc323, V on_329, V _a326, V _a327, V _a328, V[] _rest324) => {
V N_330 = default;
V c_331 = default;
if (_self322.IsNullish) _self322 = GlobalV;
N_330 = (L_47 is var _t332 && !Truthy(_t332) ? _t332 : GetC(L_47, "_mn", ref _ic[164]));
if (!(Truthy(N_330))) {
return default;
}
on_329 = (!(!(Truthy(on_329))) ? V.True : V.False);
if (Truthy((on_329 is var _t333 && !Truthy(_t333) ? _t333 : (((!(Truthy(SH_50)) || !(Truthy(TH_46))) || !(Truthy(GetC(TH_46, "screen", ref _ic[165])))) ? V.True : V.False)))) {
return default;
}
if (SEq(on_329, GetC(FZ_52, "on", ref _ic[166]))) {
return default;
}
Set(FZ_52, "on", on_329);
Set(FZ_52, "last", Set(FZ_52, "ctl", InvokeC(G("performance"), "now", ref _ic[167])));
Call(fsApi_59, V.Undef, on_329);
if (Truthy(on_329)) {
V ov_334 = default;
ov_334 = Call(ovl_57, V.Undef, N_330);
Set(GetC(ov_334, "style", ref _ic[168]), "display", ((V)("block")));
Set(GetC(ov_334, "style", ref _ic[169]), "opacity", ((V)("1")));
Set(FZ_52, "gd", ((V)(0D)));
Set(GetC(GetC(N_330, "gl", ref _ic[170]), "style", ref _ic[171]), "opacity", ((V)("0")));
InvokeC(GetC(N_330, "fv", ref _ic[174]), "appendChild", ref _ic[175], GetC(GetC(SH_50, "vid", ref _ic[172]), "root", ref _ic[173]));
InvokeC(ov_334, "appendChild", ref _ic[177], GetC(N_330, "ui", ref _ic[176]));
Set(GetC(GetC(N_330, "ui", ref _ic[178]), "style", ref _ic[179]), "transition", ((V)("opacity .3s ease")));
Set(GetC(GetC(N_330, "fb", ref _ic[180]), "style", ref _ic[181]), "opacity", ((V)("0")));
Set(GetC(GetC(N_330, "fb", ref _ic[182]), "style", ref _ic[183]), "pointerEvents", ((V)("none")));
Call(menu_91, V.Undef, (false ? V.True : V.False));
}
c_331 = GetC(A_20, "ctx", ref _ic[184]);
if (Truthy(c_331)) {
V t_335 = default;
t_335 = GetC(c_331, "currentTime", ref _ic[185]);
Call(noise_26, V.Undef, t_335, ((V)(0.5)), NewObj(6).Put("ft", ((V)("bandpass"))).Put("f", ((V)((Truthy(on_329) ? 500D : 2600D)))).Put("fTo", ((V)((Truthy(on_329) ? 3000D : 420D)))).Put("q", ((V)(1.1))).Put("vol", ((V)(0.05))).Put("at", ((V)(0.22))).V);
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "focus", false);
fsApi_59 = Fn((V _self336, int _argc337, V on_343, V _a340, V _a341, V _a342, V[] _rest338) => {
if (_self336.IsNullish) _self336 = GlobalV;
try {
V d_344 = default;
V cur_345 = default;
d_344 = G("document");
cur_345 = (GetC(d_344, "fullscreenElement", ref _ic[186]) is var _t346 && Truthy(_t346) ? _t346 : GetC(d_344, "webkitFullscreenElement", ref _ic[187]));
if (Truthy((on_343 is var _t347 && !Truthy(_t347) ? _t347 : (!(Truthy(cur_345)) ? V.True : V.False)))) {
V r_348 = default;
V f_349 = default;
r_348 = GetC(d_344, "documentElement", ref _ic[188]);
f_349 = (GetC(r_348, "requestFullscreen", ref _ic[189]) is var _t350 && Truthy(_t350) ? _t350 : GetC(r_348, "webkitRequestFullscreen", ref _ic[190]));
if (Truthy(f_349)) {
V p_351 = default;
p_351 = InvokeC(f_349, "call", ref _ic[191], r_348);
if (Truthy((p_351 is var _t352 && !Truthy(_t352) ? _t352 : GetC(p_351, "catch", ref _ic[192])))) {
InvokeC(p_351, "catch", ref _ic[193], Fn((V _arrowThis359, int _argc353, V _a355, V _a356, V _a357, V _a358, V[] _rest354) => {

return default;
}, 0, "", true));
}
}
} else {
if (Truthy(((!(Truthy(on_343)) ? V.True : V.False) is var _t360 && !Truthy(_t360) ? _t360 : cur_345))) {
V f_361 = default;
f_361 = (GetC(d_344, "exitFullscreen", ref _ic[194]) is var _t362 && Truthy(_t362) ? _t362 : GetC(d_344, "webkitExitFullscreen", ref _ic[195]));
if (Truthy(f_361)) {
V p_363 = default;
p_363 = InvokeC(f_361, "call", ref _ic[196], d_344);
if (Truthy((p_363 is var _t364 && !Truthy(_t364) ? _t364 : GetC(p_363, "catch", ref _ic[197])))) {
InvokeC(p_363, "catch", ref _ic[198], Fn((V _arrowThis371, int _argc365, V _a367, V _a368, V _a369, V _a370, V[] _rest366) => {

return default;
}, 0, "", true));
}
}
}
}
} catch (System.Exception _ex372) {
V e_373 = default;
e_373 = Caught(_ex372);

}
return default;
}, 1, "fsApi", false);
fzOff_60 = Fn((V _self374, int _argc375, V N_381, V _a378, V _a379, V _a380, V[] _rest376) => {
if (_self374.IsNullish) _self374 = GlobalV;
if (Truthy(GetC(N_381, "ov", ref _ic[199]))) {
Set(GetC(GetC(N_381, "ov", ref _ic[200]), "style", ref _ic[201]), "display", ((V)("none")));
Set(GetC(GetC(N_381, "ov", ref _ic[202]), "style", ref _ic[203]), "opacity", ((V)("1")));
}
if (Truthy((SH_50 is var _t382 && !Truthy(_t382) ? _t382 : (!SEq(GetC(GetC(GetC(SH_50, "vid", ref _ic[204]), "root", ref _ic[205]), "parentNode", ref _ic[206]), GetC(N_381, "vh", ref _ic[207])) ? V.True : V.False)))) {
InvokeC(GetC(N_381, "vh", ref _ic[210]), "appendChild", ref _ic[211], GetC(GetC(SH_50, "vid", ref _ic[208]), "root", ref _ic[209]));
}
if (!SEq(GetC(GetC(N_381, "ui", ref _ic[212]), "parentNode", ref _ic[213]), L_47)) {
InvokeC(L_47, "appendChild", ref _ic[215], GetC(N_381, "ui", ref _ic[214]));
}
Set(GetC(GetC(N_381, "ui", ref _ic[216]), "style", ref _ic[217]), "opacity", ((V)("")));
Set(GetC(GetC(N_381, "ui", ref _ic[218]), "style", ref _ic[219]), "pointerEvents", ((V)("auto")));
Set(GetC(GetC(N_381, "ui", ref _ic[220]), "style", ref _ic[221]), "transition", ((V)("")));
return default;
}, 1, "fzOff", false);
fzEnd_61 = Fn((V _self383, int _argc384, V N_390, V _a387, V _a388, V _a389, V[] _rest385) => {
V was_391 = default;
if (_self383.IsNullish) _self383 = GlobalV;
was_391 = (GetC(N_390, "ov", ref _ic[222]) is var _t392 && !Truthy(_t392) ? _t392 : (!SEqS(GetC(GetC(GetC(N_390, "ov", ref _ic[223]), "style", ref _ic[224]), "display", ref _ic[225]), "none") ? V.True : V.False));
Set(FZ_52, "on", (false ? V.True : V.False));
Set(FZ_52, "p", ((V)(0D)));
if (!SEq(GetC(GetC(N_390, "ui", ref _ic[226]), "parentNode", ref _ic[227]), L_47)) {
InvokeC(L_47, "appendChild", ref _ic[229], GetC(N_390, "ui", ref _ic[228]));
}
Set(GetC(GetC(N_390, "ui", ref _ic[230]), "style", ref _ic[231]), "opacity", ((V)("")));
Set(GetC(GetC(N_390, "ui", ref _ic[232]), "style", ref _ic[233]), "pointerEvents", ((V)("auto")));
Set(GetC(GetC(N_390, "ui", ref _ic[234]), "style", ref _ic[235]), "transition", ((V)("")));
if (Truthy(was_391)) {
Set(InvokeC(GetC(N_390, "ov", ref _ic[237]), "animate", ref _ic[238], Arr(NewObj(1).Put("opacity", ((V)(1D))).V, NewObj(1).Put("opacity", ((V)(0D))).V), NewObj(2).Put("duration", ((V)(450D))).Put("easing", ((V)("ease-out"))).V), "onfinish", Fn((V _arrowThis399, int _argc393, V _a395, V _a396, V _a397, V _a398, V[] _rest394) => {
if (!(Truthy(GetC(FZ_52, "on", ref _ic[236])))) {
Call(fzOff_60, V.Undef, N_390);
}
return default;
}, 0, "", true));
}
return default;
}, 1, "fzEnd", false);
fzStep_63 = Fn((V _self400, int _argc401, V N_407, V now_408, V _a405, V _a406, V[] _rest402) => {
double dt_409 = 0;
V p_410 = default;
double e_411 = 0;
V show_412 = default;
V op_413 = default;
if (_self400.IsNullish) _self400 = GlobalV;
if ((!(Truthy(GetC(FZ_52, "on", ref _ic[239]))) && SEqN(GetC(FZ_52, "p", ref _ic[240]), 0D))) {
if (Truthy((GetC(N_407, "ov", ref _ic[241]) is var _t414 && !Truthy(_t414) ? _t414 : (!SEqS(GetC(GetC(GetC(N_407, "ov", ref _ic[242]), "style", ref _ic[243]), "display", ref _ic[244]), "none") ? V.True : V.False)))) {
Call(fzOff_60, V.Undef, N_407);
}
return ((V)(0D));
}
dt_409 = Min(0.1, Max(0D, ((ToNum(now_408) - ToNum((GetC(FZ_52, "last", ref _ic[245]) is var _t415 && Truthy(_t415) ? _t415 : now_408))) / 1000D)));
Set(FZ_52, "last", now_408);
Set(FZ_52, "p", Call(cl_17, V.Undef, Add(GetC(FZ_52, "p", ref _ic[246]), ((V)(((Truthy(GetC(FZ_52, "on", ref _ic[247])) ? dt_409 : (-dt_409)) / FZD_53))))));
if ((!(Truthy(GetC(FZ_52, "on", ref _ic[248]))) && SEqN(GetC(FZ_52, "p", ref _ic[249]), 0D))) {
Call(fzOff_60, V.Undef, N_407);
return ((V)(0D));
}
p_410 = GetC(FZ_52, "p", ref _ic[250]);
e_411 = H416(((ToNum(p_410) * ToNum(p_410)) * (3D - (2D * ToNum(p_410)))));
Set(GetC(GetC(N_407, "bd", ref _ic[252]), "style", ref _ic[253]), "background", ((V)(JsStrBuf.Begin().S("rgba(0,0,0,").V(InvokeC(Call(cl_17, V.Undef, ((V)((ToNum(p_410) * 1.4)))), "toFixed", ref _ic[251], ((V)(3D)))).S(")").End())));
Set(GetC(GetC(N_407, "bd", ref _ic[257]), "style", ref _ic[258]), "backdropFilter", Set(GetC(GetC(N_407, "bd", ref _ic[255]), "style", ref _ic[256]), "webkitBackdropFilter", ((V)(JsStrBuf.Begin().S("blur(").V(InvokeC(((V)((10D * ToNum(p_410)))), "toFixed", ref _ic[254], ((V)(1D)))).S("px)").End()))));
show_412 = ((GetC(FZ_52, "on", ref _ic[259]) is var _t418 && !Truthy(_t418) ? _t418 : (GtN(p_410, 0.85) ? V.True : V.False)) is var _t422 && !Truthy(_t422) ? _t422 : (((((ToNum(now_408) - ToNum(GetC(FZ_52, "ctl", ref _ic[260]))) < 2600D) ? V.True : V.False) is var _t420 && Truthy(_t420) ? _t420 : (SH_50 is var _t419 && !Truthy(_t419) ? _t419 : GetC(SH_50, "pause", ref _ic[261]))) is var _t421 && Truthy(_t421) ? _t421 : (!SEqS(GetC(GetC(GetC(N_407, "menu", ref _ic[262]), "style", ref _ic[263]), "display", ref _ic[264]), "none") ? V.True : V.False)));
op_413 = ((V)((Truthy(show_412) ? "1" : "0")));
if (!SEq(GetC(GetC(GetC(N_407, "xb", ref _ic[265]), "style", ref _ic[266]), "opacity", ref _ic[267]), op_413)) {
Set(GetC(GetC(N_407, "xb", ref _ic[268]), "style", ref _ic[269]), "opacity", op_413);
Set(GetC(GetC(N_407, "ui", ref _ic[270]), "style", ref _ic[271]), "opacity", op_413);
Set(GetC(GetC(N_407, "xb", ref _ic[274]), "style", ref _ic[275]), "pointerEvents", Set(GetC(GetC(N_407, "ui", ref _ic[272]), "style", ref _ic[273]), "pointerEvents", ((V)((Truthy(show_412) ? "auto" : "none")))));
Set(GetC(GetC(N_407, "ov", ref _ic[277]), "style", ref _ic[278]), "cursor", ((V)((Truthy((show_412 is var _t423 && Truthy(_t423) ? _t423 : (!(Truthy(GetC(FZ_52, "on", ref _ic[276]))) ? V.True : V.False))) ? "" : "none"))));
}
if (Truthy((((GetC(FZ_52, "on", ref _ic[279]) is var _t424 && !Truthy(_t424) ? _t424 : (SEqN(p_410, 1D) ? V.True : V.False)) is var _t425 && !Truthy(_t425) ? _t425 : (!(Truthy(GetC(FZ_52, "gd", ref _ic[280]))) ? V.True : V.False)) is var _t426 && !Truthy(_t426) ? _t426 : GetC(FZ_52, "box", ref _ic[281])))) {
V b_427 = default;
Set(FZ_52, "gd", ((V)(1D)));
b_427 = GetC(FZ_52, "box", ref _ic[282]);
Object_assign(GetC(GetC(N_407, "gl", ref _ic[283]), "style", ref _ic[284]), NewObj(4).Put("left", ((V)(JsStrBuf.Begin().V(GetIdx(b_427, 0D)).S("px").End()))).Put("top", ((V)(JsStrBuf.Begin().V(GetIdx(b_427, 1D)).S("px").End()))).Put("width", ((V)(JsStrBuf.Begin().V(GetIdx(b_427, 2D)).S("px").End()))).Put("height", ((V)(JsStrBuf.Begin().V(GetIdx(b_427, 3D)).S("px").End()))).V);
InvokeC(GetC(N_407, "gl", ref _ic[285]), "animate", ref _ic[286], Arr(NewObj(2).Put("opacity", ((V)(0D))).Put("backgroundPosition", ((V)("100% 0"))).V, NewObj(2).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.2))).V, NewObj(2).Put("opacity", ((V)(0D))).Put("backgroundPosition", ((V)("0% 0"))).V), NewObj(2).Put("duration", ((V)(950D))).Put("easing", ((V)("ease-out"))).V);
}
return ((V)(e_411));
return default;
}, 2, "fzStep", false);
theater_64 = Fn((V _self428, int _argc429, V layer_435, V room_436, V info_437, V art_438, V[] _rest430) => {
if (_self428.IsNullish) _self428 = GlobalV;
if (Truthy(art_438)) {
ART_51 = art_438;
}
if ((!(Truthy(layer_435)) || !(Truthy(info_437)))) {
if (Truthy(SH_50)) {
Set(SH_50, "done", (true ? V.True : V.False));
Call(stopShow_88, V.Undef);
}
InvokeC(Call(ML_68, V.Undef), "forEach", ref _ic[288], Fn((V _arrowThis446, int _argc439, V m_445, V _a442, V _a443, V _a444, V[] _rest440) => {
return Call(lsS_71, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(m_445, "id", ref _ic[287])).End())), V.Null);
}, 1, "", true));
if (Truthy((L_47 is var _t447 && !Truthy(_t447) ? _t447 : GetC(L_47, "_mn", ref _ic[289])))) {
Set(GetC(GetC(L_47, "_mn", ref _ic[290]), "links", ref _ic[291]), "innerHTML", ((V)("")));
}
TH_46 = V.Null;
L_47 = (layer_435 is var _t448 && Truthy(_t448) ? _t448 : V.Null);
RM_48 = (room_436 is var _t449 && Truthy(_t449) ? _t449 : V.Null);
prevReady_49 = (false ? V.True : V.False);
return default;
}
L_47 = layer_435;
RM_48 = room_436;
TH_46 = info_437;
Call(nodes_56, V.Undef);
if (Truthy((SH_50 is var _t450 && !Truthy(_t450) ? _t450 : (!(Truthy(GetC(info_437, "ready", ref _ic[292]))) ? V.True : V.False)))) {
Call(stopShow_88, V.Undef);
}
if (Truthy(((GetC(info_437, "ready", ref _ic[293]) is var _t451 && !Truthy(_t451) ? _t451 : (!(Truthy(prevReady_49)) ? V.True : V.False)) is var _t452 && !Truthy(_t452) ? _t452 : (!(Truthy(SH_50)) ? V.True : V.False)))) {
Call(play_82, V.Undef);
}
prevReady_49 = GetC(info_437, "ready", ref _ic[294]);
Call(loop_98, V.Undef);
return default;
}, 4, "theater", false);
centerOf_65 = FnTup((V _self453, int _argc454, V u_460, V fy_461, V _a458, V _a459, V[] _rest455) => {
V n_462 = default;
if (_self453.IsNullish) _self453 = GlobalV;
n_462 = (RM_48 is var _t463 && !Truthy(_t463) ? _t463 : InvokeC(RM_48, "querySelector", ref _ic[295], ((V)(JsStrBuf.Begin().S("[data-u=\"").V(u_460).S("\"]").End()))));
if (!(Truthy(n_462))) {
return Tup.Of(V.Null);
}
return new Tup(Add(GetC(n_462, "offsetLeft", ref _ic[296]), ((V)((ToNum(GetC(n_462, "offsetWidth", ref _ic[297])) / 2D)))), Add(GetC(n_462, "offsetTop", ref _ic[298]), ((V)((ToNum(GetC(n_462, "offsetHeight", ref _ic[299])) * ToNum((fy_461.IsNullish ? ((V)(0.5)) : fy_461)))))));
return default;
}, 2, "centerOf", false);
quad_66 = Fn((V _self464, int _argc465, V sc_471, V _a468, V _a469, V _a470, V[] _rest466) => {
V m_472 = default;
if (_self464.IsNullish) _self464 = GlobalV;
m_472 = GetC(sc_471, "m", ref _ic[300]);
return InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(GetC(sc_471, "w", ref _ic[301]), ((V)(0D))), Arr(GetC(sc_471, "w", ref _ic[302]), GetC(sc_471, "h", ref _ic[303])), Arr(((V)(0D)), GetC(sc_471, "h", ref _ic[304]))), "map", ref _ic[305], FnTup((V _arrowThis484, int _argc473, V _a475, V _a476, V _a477, V _a478, V[] _rest474) => {
V x_481 = default;
V y_483 = default;
{ V _t479 = ListOf(_a475);
{ V _t480 = GetIdx(_t479, 0D);
x_481 = _t480; }
{ V _t482 = GetIdx(_t479, 1D);
y_483 = _t482; }
}
return new Tup(Add(((V)(((ToNum(GetIdx(m_472, 0D)) * ToNum(x_481)) + (ToNum(GetIdx(m_472, 2D)) * ToNum(y_483))))), GetIdx(m_472, 4D)), Add(((V)(((ToNum(GetIdx(m_472, 1D)) * ToNum(x_481)) + (ToNum(GetIdx(m_472, 3D)) * ToNum(y_483))))), GetIdx(m_472, 5D)));
}, 1, "", true));
return default;
}, 1, "quad", false);
hull_67 = Fn((V _self485, int _argc486, V pts_492, V _a489, V _a490, V _a491, V[] _rest487) => {
V p_493 = default;
V cr_494 = default;
V lo_495 = default;
V up_496 = default;
if (_self485.IsNullish) _self485 = GlobalV;
p_493 = InvokeC(InvokeC(pts_492, "slice", ref _ic[306]), "sort", ref _ic[307], Fn((V _arrowThis505, int _argc497, V a_503, V b_504, V _a501, V _a502, V[] _rest498) => {
return (((V)((ToNum(GetIdx(a_503, 0D)) - ToNum(GetIdx(b_504, 0D))))) is var _t506 && Truthy(_t506) ? _t506 : ((V)((ToNum(GetIdx(a_503, 1D)) - ToNum(GetIdx(b_504, 1D))))));
}, 2, "", true));
cr_494 = Fn((V _arrowThis516, int _argc507, V o_513, V a_514, V b_515, V _a512, V[] _rest508) => {
return ((V)((((ToNum(GetIdx(a_514, 0D)) - ToNum(GetIdx(o_513, 0D))) * (ToNum(GetIdx(b_515, 1D)) - ToNum(GetIdx(o_513, 1D)))) - ((ToNum(GetIdx(a_514, 1D)) - ToNum(GetIdx(o_513, 1D))) * (ToNum(GetIdx(b_515, 0D)) - ToNum(GetIdx(o_513, 0D)))))));
}, 3, "", true);
lo_495 = Arr();
up_496 = Arr();
InvokeC(p_493, "forEach", ref _ic[313], Fn((V _arrowThis524, int _argc517, V q_523, V _a520, V _a521, V _a522, V[] _rest518) => {
while ((GtN(GetC(lo_495, "length", ref _ic[308]), 1D) && LeN(Call(cr_494, V.Undef, GetIdx(lo_495, (ToNum(GetC(lo_495, "length", ref _ic[309])) - 2D)), GetIdx(lo_495, (ToNum(GetC(lo_495, "length", ref _ic[310])) - 1D)), q_523), 0D))) {
InvokeC(lo_495, "pop", ref _ic[311]);
}
InvokeC(lo_495, "push", ref _ic[312], q_523);
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(p_493, "slice", ref _ic[319]), "reverse", ref _ic[320]), "forEach", ref _ic[321], Fn((V _arrowThis532, int _argc525, V q_531, V _a528, V _a529, V _a530, V[] _rest526) => {
while ((GtN(GetC(up_496, "length", ref _ic[314]), 1D) && LeN(Call(cr_494, V.Undef, GetIdx(up_496, (ToNum(GetC(up_496, "length", ref _ic[315])) - 2D)), GetIdx(up_496, (ToNum(GetC(up_496, "length", ref _ic[316])) - 1D)), q_531), 0D))) {
InvokeC(up_496, "pop", ref _ic[317]);
}
InvokeC(up_496, "push", ref _ic[318], q_531);
return default;
}, 1, "", true));
return InvokeC(InvokeC(lo_495, "slice", ref _ic[323], ((V)(0D)), ((V)((-1D)))), "concat", ref _ic[324], InvokeC(up_496, "slice", ref _ic[322], ((V)(0D)), ((V)((-1D)))));
return default;
}, 1, "hull", false);
unlocked_75 = Fn((V _self533, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
V tr_540 = default;
if (_self533.IsNullish) _self533 = GlobalV;
tr_540 = ((TH_46 is var _t541 && !Truthy(_t541) ? _t541 : GetC(TH_46, "tier", ref _ic[325])) is var _t542 && Truthy(_t542) ? _t542 : ((V)(1D)));
return InvokeC(Call(ML_68, V.Undef), "filter", ref _ic[328], Fn((V _arrowThis550, int _argc543, V m_549, V _a546, V _a547, V _a548, V[] _rest544) => {
return (GetC(m_549, "mk", ref _ic[326]) is var _t551 && !Truthy(_t551) ? _t551 : (Le(GetC(m_549, "tier", ref _ic[327]), tr_540) ? V.True : V.False));
}, 1, "", true));
return default;
}, 0, "unlocked", false);
pickMv_76 = Fn((V _self552, int _argc553, V id_559, V _a556, V _a557, V _a558, V[] _rest554) => {
V A_560 = default;
V w_561 = default;
if (_self552.IsNullish) _self552 = GlobalV;
A_560 = Call(unlocked_75, V.Undef);
if (!(Truthy(GetC(A_560, "length", ref _ic[329])))) {
return AdMv_69;
}
w_561 = (id_559 is var _t562 && Truthy(_t562) ? _t562 : Call(lsG_70, V.Undef, ((V)("mn.pick"))));
return (InvokeC(A_560, "find", ref _ic[331], Fn((V _arrowThis570, int _argc563, V m_569, V _a566, V _a567, V _a568, V[] _rest564) => {
return (SEq(GetC(m_569, "id", ref _ic[330]), w_561) ? V.True : V.False);
}, 1, "", true)) is var _t571 && Truthy(_t571) ? _t571 : GetIdx(A_560, (ToNum(GetC(A_560, "length", ref _ic[332])) - 1D)));
return default;
}, 1, "pickMv", false);
mkFilm_77 = Fn((V _self572, int _argc573, V mv_579, V _a576, V _a577, V _a578, V[] _rest574) => {
V root_580 = default;
V st_581 = default;
V F_582 = default;
V LK_583 = default;
if (_self572.IsNullish) _self572 = GlobalV;
root_580 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;transform-origin:0 0;overflow:hidden;background:#05030a;border-radius:1px;")));
st_581 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;transform-origin:0 0;overflow:hidden;")), root_580);
F_582 = InvokeC(mv_579, "mk", ref _ic[333], (ART_51 is var _t584 && Truthy(_t584) ? _t584 : NewObj(0).V));
InvokeC(st_581, "appendChild", ref _ic[335], GetC(F_582, "root", ref _ic[334]));
LK_583 = InvokeC(GetC(G("window"), "SquadMovies", ref _ic[338]), "look", ref _ic[339], ((TH_46 is var _t585 && !Truthy(_t585) ? _t585 : GetC(TH_46, "tier", ref _ic[336])) is var _t586 && Truthy(_t586) ? _t586 : ((V)(1D))), st_581, GetC(F_582, "root", ref _ic[337]));
return NewObj(3).Put("root", root_580).Put("st", st_581).Put("upd", Fn((V _arrowThis594, int _argc587, V t_593, V _a590, V _a591, V _a592, V[] _rest588) => {
V o_595 = default;
o_595 = InvokeC(F_582, "upd", ref _ic[340], t_593);
InvokeC(LK_583, "upd", ref _ic[342], InvokeC(G("performance"), "now", ref _ic[341]));
return o_595;
return default;
}, 1, "upd", true)).V;
return default;
}, 1, "mkFilm", false);
mkBus_78 = Fn((V _self596, int _argc597, V c_603, V mv_604, V _a601, V _a602, V[] _rest598) => {
V g_605 = default;
if (_self596.IsNullish) _self596 = GlobalV;
g_605 = InvokeC(c_603, "createGain", ref _ic[343]);
if (Truthy(GetC(mv_604, "old", ref _ic[344]))) {
V hp_606 = default;
V lp_607 = default;
hp_606 = InvokeC(c_603, "createBiquadFilter", ref _ic[345]);
lp_607 = InvokeC(c_603, "createBiquadFilter", ref _ic[346]);
Set(hp_606, "type", ((V)("highpass")));
Set(GetC(hp_606, "frequency", ref _ic[347]), "value", ((V)(180D)));
Set(lp_607, "type", ((V)("lowpass")));
Set(GetC(lp_607, "frequency", ref _ic[348]), "value", ((V)(3400D)));
InvokeC(g_605, "connect", ref _ic[349], hp_606);
InvokeC(hp_606, "connect", ref _ic[350], lp_607);
InvokeC(lp_607, "connect", ref _ic[352], GetC(A_20, "out", ref _ic[351]));
Set(g_605, "_ch", Arr(hp_606, lp_607));
} else {
InvokeC(g_605, "connect", ref _ic[354], GetC(A_20, "out", ref _ic[353]));
}
return g_605;
return default;
}, 2, "mkBus", false);
killBus_79 = Fn((V _self608, int _argc609, V b_615, V _a612, V _a613, V _a614, V[] _rest610) => {
V c_616 = default;
if (_self608.IsNullish) _self608 = GlobalV;
c_616 = GetC(A_20, "ctx", ref _ic[355]);
if ((!(Truthy(b_615)) || !(Truthy(c_616)))) {
return default;
}
InvokeC(GetC(b_615, "gain", ref _ic[357]), "setTargetAtTime", ref _ic[358], ((V)(0.0001)), GetC(c_616, "currentTime", ref _ic[356]), ((V)(0.06)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
try {
InvokeC(b_615, "disconnect", ref _ic[363]);
InvokeC((GetC(b_615, "_ch", ref _ic[365]) is var _t649 && Truthy(_t649) ? _t649 : Arr()), "forEach", ref _ic[366], Fn((V _arrowThis648, int _argc642, V n_630, V _a645, V _a646, V _a647, V[] _rest643) => {
return InvokeC(n_630, "disconnect", ref _ic[364]);
}, 1, "", true));
} catch (System.Exception _ex650) {
V e_634 = default;
e_634 = Caught(_ex650);

}
return default;
}, 0, "", true), ((V)(600D)));
return default;
}, 1, "killBus", false);
idxOf_80 = Fn((V _self651, int _argc652, V mv_658, V t_659, V _a656, V _a657, V[] _rest653) => {
V R_660 = default;
double i_661 = 0;
if (_self651.IsNullish) _self651 = GlobalV;
if (Truthy(GetC(mv_658, "ad", ref _ic[367]))) {
return ((V)(0D));
}
R_660 = InvokeC(GetC(G("window"), "SquadMovies", ref _ic[368]), "record", ref _ic[369], mv_658);
i_661 = 0D;
while ((Lt(((V)(i_661)), GetC(R_660, "length", ref _ic[370])) && LtN(GetIdx(GetIdx(R_660, i_661), 0D), (ToNum(t_659) - 0.001)))) {
i_661++;
}
return ((V)(i_661));
return default;
}, 2, "idxOf", false);
savePos_81 = Fn((V _self662, int _argc663, V s_669, V _a666, V _a667, V _a668, V[] _rest664) => {
V m_670 = default;
if (_self662.IsNullish) _self662 = GlobalV;
if (Truthy(((!(Truthy(s_669)) ? V.True : V.False) is var _t671 && Truthy(_t671) ? _t671 : GetC(GetC(s_669, "mv", ref _ic[371]), "ad", ref _ic[372])))) {
return default;
}
m_670 = GetC(s_669, "mt", ref _ic[373]);
Call(lsS_71, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(GetC(s_669, "mv", ref _ic[374]), "id", ref _ic[375])).End())), (((!(Truthy(GetC(s_669, "done", ref _ic[377]))) && GtN(m_670, 2D)) && LtN(m_670, (ToNum(GetC(GetC(s_669, "mv", ref _ic[378]), "dur", ref _ic[379])) - 3D))) ? InvokeC(m_670, "toFixed", ref _ic[376], ((V)(1D))) : V.Null));
return default;
}, 1, "savePos", false);
play_82 = Fn((V _self672, int _argc673, V id_679, V _a676, V _a677, V _a678, V[] _rest674) => {
V mv_680 = default;
double pos_681 = 0;
V c_682 = default;
V N_683 = default;
if (_self672.IsNullish) _self672 = GlobalV;
if (((!(Truthy(TH_46)) || !(Truthy(GetC(TH_46, "synced", ref _ic[380])))) || !(Truthy(L_47)))) {
return default;
}
mv_680 = Call(pickMv_76, V.Undef, id_679);
if (Truthy(SH_50)) {
Call(stopShow_88, V.Undef, (true ? V.True : V.False));
}
Call(stopJam_42, V.Undef);
if (!(Truthy(GetC(mv_680, "ad", ref _ic[381])))) {
Call(lsS_71, V.Undef, ((V)("mn.pick")), GetC(mv_680, "id", ref _ic[382]));
}
pos_681 = (Truthy(GetC(mv_680, "ad", ref _ic[384])) ? 0D : ToNum((Call(lsG_70, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(mv_680, "id", ref _ic[383])).End()))) is var _t684 && Truthy(_t684) ? _t684 : ((V)(0D)))));
if (!(((pos_681 > 2D) && (pos_681 < (ToNum(GetC(mv_680, "dur", ref _ic[385])) - 3D))))) {
pos_681 = 0D;
}
c_682 = Call(ac_22, V.Undef);
N_683 = Call(nodes_56, V.Undef);
SH_50 = NewObj(14).Put("mv", mv_680).Put("vid", (Truthy(GetC(mv_680, "ad", ref _ic[386])) ? Call(mkVideo_95, V.Undef, (ART_51 is var _t685 && Truthy(_t685) ? _t685 : NewObj(0).V)) : Call(mkFilm_77, V.Undef, mv_680))).Put("mt", ((V)((pos_681 - DIM_9)))).Put("age", ((V)(0D))).Put("pause", (false ? V.True : V.False)).Put("last", InvokeC(G("performance"), "now", ref _ic[387])).Put("done", (false ? V.True : V.False)).Put("endA", ((V)(0D))).Put("bus", V.Null).Put("ei", ((V)(0D))).Put("a0", ((V)(0D))).Put("sv", ((V)((-1D)))).Put("msg", ((V)((NumTruthy(pos_681) ? JsStrBuf.Begin().S("Resuming at ").V(Call(fmt_72, V.Undef, ((V)(pos_681)))).End() : "")))).Put("msgT", ((V)(3D))).V;
InvokeC((Truthy((GetC(FZ_52, "on", ref _ic[392]) is var _t686 && !Truthy(_t686) ? _t686 : GetC(N_683, "fv", ref _ic[393]))) ? GetC(N_683, "fv", ref _ic[390]) : GetC(N_683, "vh", ref _ic[391])), "appendChild", ref _ic[394], GetC(GetC(SH_50, "vid", ref _ic[388]), "root", ref _ic[389]));
if (Truthy(c_682)) {
V t_687 = default;
Set(SH_50, "bus", Call(mkBus_78, V.Undef, c_682, mv_680));
CUR_21 = GetC(SH_50, "bus", ref _ic[395]);
t_687 = GetC(c_682, "currentTime", ref _ic[396]);
Call(noise_26, V.Undef, t_687, ((V)(1.1)), NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(1400D))).Put("fTo", ((V)(160D))).Put("vol", ((V)(0.06))).Put("at", ((V)(0.3))).V);
Call(noise_26, V.Undef, ((V)((ToNum(Add(t_687, ((V)(DIM_9)))) - 0.18))), ((V)(0.03)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(3200D))).Put("q", ((V)(2D))).Put("vol", ((V)(0.25))).V);
if (Truthy(GetC(mv_680, "ad", ref _ic[397]))) {
Call(adAudio_93, V.Undef, Add(t_687, ((V)(DIM_9))));
}
CUR_21 = V.Null;
Set(SH_50, "a0", ((V)((ToNum(t_687) - ToNum(GetC(SH_50, "mt", ref _ic[398]))))));
Set(SH_50, "ei", Call(idxOf_80, V.Undef, mv_680, ((V)(pos_681))));
}
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "play", false);
setPause_83 = Fn((V _self688, int _argc689, V p_695, V _a692, V _a693, V _a694, V[] _rest690) => {
V c_696 = default;
if (_self688.IsNullish) _self688 = GlobalV;
if (Truthy((((!(Truthy(SH_50)) ? V.True : V.False) is var _t697 && Truthy(_t697) ? _t697 : GetC(SH_50, "done", ref _ic[399])) is var _t698 && Truthy(_t698) ? _t698 : (SEq(GetC(SH_50, "pause", ref _ic[400]), (!(!(Truthy(p_695))) ? V.True : V.False)) ? V.True : V.False)))) {
return default;
}
Set(SH_50, "pause", (!(!(Truthy(p_695))) ? V.True : V.False));
c_696 = GetC(A_20, "ctx", ref _ic[401]);
if (Truthy(p_695)) {
Call(killBus_79, V.Undef, GetC(SH_50, "bus", ref _ic[402]));
Set(SH_50, "bus", V.Null);
Call(savePos_81, V.Undef, SH_50);
} else {
Set(SH_50, "last", InvokeC(G("performance"), "now", ref _ic[403]));
if (Truthy((c_696 is var _t699 && !Truthy(_t699) ? _t699 : (!(Truthy(GetC(GetC(SH_50, "mv", ref _ic[404]), "ad", ref _ic[405]))) ? V.True : V.False)))) {
Call(ac_22, V.Undef);
Set(SH_50, "bus", Call(mkBus_78, V.Undef, c_696, GetC(SH_50, "mv", ref _ic[406])));
Set(SH_50, "a0", ((V)((ToNum(GetC(c_696, "currentTime", ref _ic[407])) - ToNum(GetC(SH_50, "mt", ref _ic[408]))))));
Set(SH_50, "ei", Call(idxOf_80, V.Undef, GetC(SH_50, "mv", ref _ic[409]), ((V)(Max(0D, ToNum(GetC(SH_50, "mt", ref _ic[410])))))));
}
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "setPause", false);
sched_84 = Fn((V _self700, int _argc701, V s_707, V _a704, V _a705, V _a706, V[] _rest702) => {
V c_708 = default;
V R_709 = default;
V ah_710 = default;
if (_self700.IsNullish) _self700 = GlobalV;
c_708 = GetC(A_20, "ctx", ref _ic[411]);
R_709 = InvokeC(GetC(G("window"), "SquadMovies", ref _ic[413]), "record", ref _ic[414], GetC(s_707, "mv", ref _ic[412]));
if (!SEqS(GetC(c_708, "state", ref _ic[415]), "running")) {
while ((Lt(GetC(s_707, "ei", ref _ic[416]), GetC(R_709, "length", ref _ic[417])) && Lt(GetIdx(GetK(R_709, GetC(s_707, "ei", ref _ic[418])), 0D), GetC(s_707, "mt", ref _ic[419])))) {
IncM(s_707, "ei", 1D, false);
}
Set(s_707, "a0", ((V)((ToNum(GetC(c_708, "currentTime", ref _ic[420])) - ToNum(GetC(s_707, "mt", ref _ic[421]))))));
return default;
}
if ((System.Math.Abs(((ToNum(GetC(c_708, "currentTime", ref _ic[422])) - ToNum(GetC(s_707, "a0", ref _ic[423]))) - ToNum(GetC(s_707, "mt", ref _ic[424])))) > 0.12)) {
Set(s_707, "a0", ((V)((ToNum(GetC(c_708, "currentTime", ref _ic[425])) - ToNum(GetC(s_707, "mt", ref _ic[426]))))));
}
ah_710 = Add(GetC(s_707, "mt", ref _ic[427]), ((V)(0.3)));
CUR_21 = GetC(s_707, "bus", ref _ic[428]);
while ((Lt(GetC(s_707, "ei", ref _ic[429]), GetC(R_709, "length", ref _ic[430])) && Lt(GetIdx(GetK(R_709, GetC(s_707, "ei", ref _ic[431])), 0D), ah_710))) {
V r_711 = default;
V w_712 = default;
double at_713 = 0;
r_711 = GetIdx(R_709, IncM(s_707, "ei", 1D, false));
w_712 = Add(GetC(s_707, "a0", ref _ic[432]), GetIdx(r_711, 0D));
if (LtN(w_712, (ToNum(GetC(c_708, "currentTime", ref _ic[433])) - 0.05))) {
continue;
}
at_713 = Max(ToNum(w_712), ToNum(GetC(c_708, "currentTime", ref _ic[434])));
if (SEqS(GetIdx(r_711, 1D), "t")) {
Call(tone_25, V.Undef, ((V)(at_713)), GetIdx(r_711, 2D), GetIdx(r_711, 3D), GetIdx(r_711, 4D));
} else {
Call(noise_26, V.Undef, ((V)(at_713)), GetIdx(r_711, 2D), GetIdx(r_711, 3D));
}
}
CUR_21 = V.Null;
return default;
}, 1, "sched", false);
cues_85 = Fn((V _self714, int _argc715, V m0_721, V m1_722, V _a719, V _a720, V[] _rest716) => {
V C_723 = default;
if (_self714.IsNullish) _self714 = GlobalV;
C_723 = (SH_50 is var _t724 && !Truthy(_t724) ? _t724 : GetC(GetC(SH_50, "mv", ref _ic[435]), "cues", ref _ic[436]));
if ((!(Truthy(C_723)) || ((ToNum(m1_722) - ToNum(m0_721)) > 1D))) {
return default;
}
InvokeC(C_723, "forEach", ref _ic[437], Fn((V _arrowThis740, int _argc725, V _a727, V _a728, V _a729, V _a730, V[] _rest726) => {
V t_733 = default;
V k_735 = default;
V a1_737 = default;
V a2_739 = default;
{ V _t731 = ListOf(_a727);
{ V _t732 = GetIdx(_t731, 0D);
t_733 = _t732; }
{ V _t734 = GetIdx(_t731, 1D);
k_735 = _t734; }
{ V _t736 = GetIdx(_t731, 2D);
a1_737 = _t736; }
{ V _t738 = GetIdx(_t731, 3D);
a2_739 = _t738; }
}
if ((Gt(t_733, m0_721) && Le(t_733, m1_722))) {
if (SEqS(k_735, "confetti")) {
Call(confetti_87, V.Undef);
} else {
if (SEqS(k_735, "pop")) {
Call(popOut_86, V.Undef, a1_737, a2_739);
} else {
if (Truthy(REACT_73)) {
try {
Call(REACT_73, V.Undef, k_735);
} catch (System.Exception _ex741) {
V e_742 = default;
e_742 = Caught(_ex741);

}
}
}
}
}
return default;
}, 1, "", true));
return default;
}, 2, "cues", false);
popOut_86 = Fn((V _self743, int _argc744, V key_750, V x_751, V _a748, V _a749, V[] _rest745) => {
V sc_752 = default;
Tup q_753 = default;
double u_754 = 0;
V px_755 = default;
V py_756 = default;
double hs_757 = 0;
double sz_758 = 0;
double cx_759 = 0;
double dx_760 = 0;
V f_761 = default;
V im_762 = default;
V C_763 = default;
if (_self743.IsNullish) _self743 = GlobalV;
sc_752 = (TH_46 is var _t764 && !Truthy(_t764) ? _t764 : GetC(TH_46, "screen", ref _ic[438]));
if (Truthy(((((!(Truthy(sc_752)) || !(Truthy(L_47))) ? V.True : V.False) is var _t765 && Truthy(_t765) ? _t765 : GetC(FZ_52, "on", ref _ic[439])) is var _t766 && Truthy(_t766) ? _t766 : (!(Truthy(key_750)) ? V.True : V.False)))) {
return default;
}
q_753 = CallT(quad_66, V.Undef, sc_752);
u_754 = Max(0D, Min(1D, (ToNum((x_751.IsNullish ? ((V)(160D)) : x_751)) / 320D)));
px_755 = Add(GetIdx(q_753.Get(0), 0D), ((V)(((ToNum(GetIdx(q_753.Get(1), 0D)) - ToNum(GetIdx(q_753.Get(0), 0D))) * u_754))));
py_756 = Add(GetIdx(q_753.Get(0), 1D), ((V)(((ToNum(GetIdx(q_753.Get(1), 1D)) - ToNum(GetIdx(q_753.Get(0), 1D))) * u_754))));
hs_757 = Hypot((ToNum(GetIdx(q_753.Get(3), 0D)) - ToNum(GetIdx(q_753.Get(0), 0D))), (ToNum(GetIdx(q_753.Get(3), 1D)) - ToNum(GetIdx(q_753.Get(0), 1D))));
sz_758 = Max(40D, (hs_757 * 0.8));
cx_759 = (ToNum(Add(GetIdx(q_753.Get(0), 0D), GetIdx(q_753.Get(2), 0D))) / 2D);
dx_760 = ((cx_759 - ToNum(px_755)) * 0.25);
f_761 = Fn((V _arrowThis774, int _argc767, V v_773, V _a770, V _a771, V _a772, V[] _rest768) => {
return InvokeC(v_773, "toFixed", ref _ic[440], ((V)(0D)));
}, 1, "", true);
im_762 = Call(el_55, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_761, V.Undef, ((V)((ToNum(px_755) - (sz_758 / 2D)))))).S("px;top:").V(Call(f_761, V.Undef, ((V)((ToNum(py_756) - (sz_758 * 0.94)))))).S("px;width:").V(Call(f_761, V.Undef, ((V)(sz_758)))).S("px;height:").V(Call(f_761, V.Undef, ((V)(sz_758)))).S("px;transform-origin:50% 94%;pointer-events:none;opacity:0;filter:drop-shadow(0 0 3px rgba(150,240,255,0.95)) drop-shadow(0 8px 6px rgba(0,0,0,0.35));").End())), L_47);
Set(im_762, "alt", ((V)("")));
Set(im_762, "onerror", Fn((V _arrowThis781, int _argc775, V _a777, V _a778, V _a779, V _a780, V[] _rest776) => {
return InvokeC(im_762, "remove", ref _ic[441]);
}, 0, "", true));
Set(im_762, "src", ((V)(JsStrBuf.Begin().S("export/tripo/").V(key_750).S("/").V(key_750).S("-front.svg").End())));
Set(InvokeC(im_762, "animate", ref _ic[443], Arr(NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0px,").V(Call(f_761, V.Undef, ((V)((sz_758 * 0.55))))).S("px) scale(0.45)").End()))).Put("opacity", ((V)(0D))).V, NewObj(4).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_761, V.Undef, ((V)((dx_760 * 0.3))))).S("px,").V(Call(f_761, V.Undef, ((V)(((-sz_758) * 0.2))))).S("px) scale(1.05) rotate(-8deg)").End()))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.18))).Put("easing", ((V)("ease-out"))).V, NewObj(3).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_761, V.Undef, ((V)((dx_760 * 0.7))))).S("px,").V(Call(f_761, V.Undef, ((V)(((-sz_758) * 0.42))))).S("px) scale(1.15) rotate(8deg)").End()))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.5))).V, NewObj(4).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_761, V.Undef, ((V)(dx_760)))).S("px,").V(Call(f_761, V.Undef, ((V)(((-sz_758) * 0.3))))).S("px) scale(1.08) rotate(-3deg)").End()))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.78))).Put("easing", ((V)("ease-in"))).V, NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_761, V.Undef, ((V)((dx_760 * 0.4))))).S("px,").V(Call(f_761, V.Undef, ((V)((sz_758 * 0.7))))).S("px) scale(0.5)").End()))).Put("opacity", ((V)(0D))).V), NewObj(4).Put("duration", ((V)(1650D))).Put("delay", ((V)(380D))).Put("easing", ((V)("ease-in-out"))).Put("fill", ((V)("both"))).V), "onfinish", Fn((V _arrowThis788, int _argc782, V _a784, V _a785, V _a786, V _a787, V[] _rest783) => {
return InvokeC(im_762, "remove", ref _ic[442]);
}, 0, "", true));
InvokeC(Arr(((V)(380D)), ((V)(1880D))), "forEach", ref _ic[446], Fn((V _arrowThis796, int _argc789, V dl_795, V _a792, V _a793, V _a794, V[] _rest790) => {
V rg_797 = default;
rg_797 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_761, V.Undef, ((V)((ToNum(px_755) - (sz_758 * 0.4)))))).S("px;top:").V(Call(f_761, V.Undef, ((V)((ToNum(py_756) - (sz_758 * 0.08)))))).S("px;width:").V(Call(f_761, V.Undef, ((V)((sz_758 * 0.8))))).S("px;height:").V(Call(f_761, V.Undef, ((V)((sz_758 * 0.16))))).S("px;border-radius:50%;border:2px solid rgba(160,240,255,0.95);box-sizing:border-box;box-shadow:0 0 10px rgba(140,230,255,0.8);pointer-events:none;opacity:0;").End())), L_47);
Set(InvokeC(rg_797, "animate", ref _ic[445], Arr(NewObj(2).Put("transform", ((V)("scale(0.3)"))).Put("opacity", ((V)(0.95))).V, NewObj(2).Put("transform", ((V)("scale(1.6)"))).Put("opacity", ((V)(0D))).V), NewObj(4).Put("duration", ((V)(700D))).Put("delay", dl_795).Put("easing", ((V)("ease-out"))).Put("fill", ((V)("both"))).V), "onfinish", Fn((V _arrowThis804, int _argc798, V _a800, V _a801, V _a802, V _a803, V[] _rest799) => {
return InvokeC(rg_797, "remove", ref _ic[444]);
}, 0, "", true));
return default;
}, 1, "", true));
C_763 = Arr(((V)("#ffffff")), ((V)("#a6f4ff")), ((V)("#ffd66b")), ((V)("#ff8fb8")));
{
double i_805 = 0;
i_805 = 0D;
while (true) {
if (!((i_805 < 14D))) break;
V p_807 = default;
double a_808 = 0;
double sp_809 = 0;
p_807 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_761, V.Undef, px_755)).S("px;top:").V(Call(f_761, V.Undef, py_756)).S("px;width:4px;height:4px;border-radius:50%;background:").V(GetIdx(C_763, (i_805 % 4D))).S(";box-shadow:0 0 4px ").V(GetIdx(C_763, (i_805 % 4D))).S(";pointer-events:none;opacity:0;").End())), L_47);
a_808 = (System.Math.PI + (ToNum(InvokeC(G("Math"), "random", ref _ic[447])) * System.Math.PI));
sp_809 = (sz_758 * (0.3 + (ToNum(InvokeC(G("Math"), "random", ref _ic[448])) * 0.5)));
Set(InvokeC(p_807, "animate", ref _ic[451], Arr(NewObj(2).Put("transform", ((V)("translate(0,0) scale(1)"))).Put("opacity", ((V)(1D))).V, NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_761, V.Undef, ((V)((FdLibm.Cos(a_808) * sp_809))))).S("px,").V(Call(f_761, V.Undef, ((V)(((FdLibm.Sin(a_808) * sp_809) * 0.8))))).S("px) scale(0.3)").End()))).Put("opacity", ((V)(0D))).V), NewObj(4).Put("duration", ((V)((600D + (ToNum(InvokeC(G("Math"), "random", ref _ic[450])) * 300D))))).Put("delay", ((V)(400D))).Put("easing", ((V)("ease-out"))).Put("fill", ((V)("both"))).V), "onfinish", Fn((V _arrowThis816, int _argc810, V _a812, V _a813, V _a814, V _a815, V[] _rest811) => {
return InvokeC(p_807, "remove", ref _ic[449]);
}, 0, "", true));
i_805++;
}
}
return default;
}, 2, "popOut", false);
confetti_87 = Fn((V _self817, int _argc818, V _a820, V _a821, V _a822, V _a823, V[] _rest819) => {
V sc_824 = default;
Tup q_825 = default;
double cx_826 = 0;
double cy_827 = 0;
V H_828 = default;
V C_829 = default;
if (_self817.IsNullish) _self817 = GlobalV;
sc_824 = (TH_46 is var _t830 && !Truthy(_t830) ? _t830 : GetC(TH_46, "screen", ref _ic[452]));
if ((!(Truthy(sc_824)) || !(Truthy(L_47)))) {
return default;
}
q_825 = CallT(quad_66, V.Undef, sc_824);
cx_826 = (ToNum(Add(GetIdx(q_825.Get(0), 0D), GetIdx(q_825.Get(2), 0D))) / 2D);
cy_827 = (ToNum(Add(GetIdx(q_825.Get(0), 1D), GetIdx(q_825.Get(2), 1D))) / 2D);
H_828 = (GetC(L_47, "offsetHeight", ref _ic[453]) is var _t831 && Truthy(_t831) ? _t831 : ((V)(393D)));
C_829 = Arr(((V)("#ffd66b")), ((V)("#ff8fb8")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#c9a6ff")), ((V)("#ffb36b")));
{
double i_832 = 0;
i_832 = 0D;
while (true) {
if (!((i_832 < 70D))) break;
double w_834 = 0;
V p_835 = default;
double a_836 = 0;
double sp_837 = 0;
double dx_838 = 0;
double up_839 = 0;
double fall_840 = 0;
double d_841 = 0;
double r_842 = 0;
w_834 = (4D + (ToNum(InvokeC(G("Math"), "random", ref _ic[454])) * 5D));
p_835 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(InvokeC(((V)(cx_826)), "toFixed", ref _ic[455], ((V)(0D)))).S("px;top:").V(InvokeC(((V)(cy_827)), "toFixed", ref _ic[456], ((V)(0D)))).S("px;width:").V(InvokeC(((V)(w_834)), "toFixed", ref _ic[457], ((V)(1D)))).S("px;height:").V(InvokeC(((V)((w_834 * 0.55))), "toFixed", ref _ic[458], ((V)(1D)))).S("px;border-radius:1px;background:").V(GetIdx(C_829, (i_832 % 6D))).S(";pointer-events:none;").End())), L_47);
a_836 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[459])) * System.Math.PI) * 2D);
sp_837 = (80D + (ToNum(InvokeC(G("Math"), "random", ref _ic[460])) * 260D));
dx_838 = (FdLibm.Cos(a_836) * sp_837);
up_839 = ((((-System.Math.Abs(FdLibm.Sin(a_836))) * sp_837) * 0.6) - 40D);
fall_840 = ((ToNum(H_828) - cy_827) + 40D);
d_841 = (2600D + (ToNum(InvokeC(G("Math"), "random", ref _ic[461])) * 2200D));
r_842 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[462])) - 0.5) * 1400D);
Set(InvokeC(p_835, "animate", ref _ic[470], Arr(NewObj(2).Put("transform", ((V)("translate(0,0) rotate(0deg)"))).Put("opacity", ((V)(1D))).V, NewObj(3).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((dx_838 * 0.7))), "toFixed", ref _ic[464], ((V)(0D)))).S("px,").V(InvokeC(((V)(up_839)), "toFixed", ref _ic[465], ((V)(0D)))).S("px) rotate(").V(InvokeC(((V)((r_842 * 0.3))), "toFixed", ref _ic[466], ((V)(0D)))).S("deg)").End()))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.25))).V, NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((dx_838 + (FdLibm.Sin((a_836 * 5D)) * 30D)))), "toFixed", ref _ic[467], ((V)(0D)))).S("px,").V(InvokeC(((V)(fall_840)), "toFixed", ref _ic[468], ((V)(0D)))).S("px) rotate(").V(InvokeC(((V)(r_842)), "toFixed", ref _ic[469], ((V)(0D)))).S("deg)").End()))).Put("opacity", ((V)(0.85))).V), NewObj(2).Put("duration", ((V)(d_841))).Put("easing", ((V)("cubic-bezier(.2,.6,.4,1)"))).V), "onfinish", Fn((V _arrowThis849, int _argc843, V _a845, V _a846, V _a847, V _a848, V[] _rest844) => {
return InvokeC(p_835, "remove", ref _ic[463]);
}, 0, "", true));
i_832++;
}
}
return default;
}, 0, "confetti", false);
stopShow_88 = Fn((V _self850, int _argc851, V keep_857, V _a854, V _a855, V _a856, V[] _rest852) => {
V s_858 = default;
if (_self850.IsNullish) _self850 = GlobalV;
if (!(Truthy(SH_50))) {
return default;
}
s_858 = SH_50;
Call(savePos_81, V.Undef, s_858);
SH_50 = V.Null;
Call(killBus_79, V.Undef, GetC(s_858, "bus", ref _ic[471]));
if (Truthy(GetC(GetC(GetC(s_858, "vid", ref _ic[472]), "root", ref _ic[473]), "parentNode", ref _ic[474]))) {
InvokeC(GetC(GetC(GetC(s_858, "vid", ref _ic[477]), "root", ref _ic[478]), "parentNode", ref _ic[479]), "removeChild", ref _ic[480], GetC(GetC(s_858, "vid", ref _ic[475]), "root", ref _ic[476]));
}
if (Truthy((L_47 is var _t859 && !Truthy(_t859) ? _t859 : GetC(L_47, "_mn", ref _ic[481])))) {
V N_860 = default;
N_860 = GetC(L_47, "_mn", ref _ic[482]);
Set(GetC(GetC(N_860, "dim", ref _ic[483]), "style", ref _ic[484]), "opacity", ((V)("0")));
InvokeC(GetC(N_860, "beam", ref _ic[485]), "setAttribute", ref _ic[486], ((V)("opacity")), ((V)("0")));
Set(GetC(GetC(N_860, "fb", ref _ic[487]), "style", ref _ic[488]), "opacity", ((V)("0")));
Set(GetC(GetC(N_860, "fb", ref _ic[489]), "style", ref _ic[490]), "pointerEvents", ((V)("none")));
if (!SEq(keep_857, (true ? V.True : V.False))) {
Call(fzEnd_61, V.Undef, N_860);
}
}
if (Truthy(RM_48)) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _ic[492], ((V)("[data-kind=\"spk\"],[data-kind=\"crew\"]"))), "forEach", ref _ic[493], Fn((V _arrowThis868, int _argc861, V n_867, V _a864, V _a865, V _a866, V[] _rest862) => {
return Call(resetEl_43, V.Undef, GetC(n_867, "firstElementChild", ref _ic[491]));
}, 1, "", true));
}
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(uiUpd_92, V.Undef);
if (Truthy(REACT_73)) {
try {
Call(REACT_73, V.Undef, ((V)("end")));
} catch (System.Exception _ex869) {
V e_870 = default;
e_870 = Caught(_ex869);

}
}
if (Truthy(GetC(K_39, "size", ref _ic[494]))) {
Call(startJam_41, V.Undef);
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "stopShow", false);
mkUI_90 = Fn((V _self871, int _argc872, V N_878, V _a875, V _a876, V _a877, V[] _rest873) => {
V u_879 = default;
V B_880 = default;
V mid_881 = default;
V row_882 = default;
V bar_883 = default;
if (_self871.IsNullish) _self871 = GlobalV;
u_879 = Set(N_878, "ui", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:50%;bottom:12px;transform:translateX(-50%);display:none;align-items:center;gap:8px;padding:5px 6px;border-radius:999px;background:#f6ead2;border:2px solid #c9ad86;box-shadow:0 3px 0 rgba(90,58,30,0.28);pointer-events:auto;font-family:'Fredoka',sans-serif;font-weight:600;color:#5a3a1e;user-select:none;-webkit-user-select:none;z-index:5;")), L_47));
InvokeC(Arr(((V)("pointerdown")), ((V)("pointerup")), ((V)("click")), ((V)("mousedown")), ((V)("touchstart")), ((V)("wheel"))), "forEach", ref _ic[497], Fn((V _arrowThis891, int _argc884, V ev_890, V _a887, V _a888, V _a889, V[] _rest885) => {
return InvokeC(u_879, "addEventListener", ref _ic[496], ev_890, Fn((V _arrowThis899, int _argc892, V e_898, V _a895, V _a896, V _a897, V[] _rest893) => {
return InvokeC(e_898, "stopPropagation", ref _ic[495]);
}, 1, "", true));
}, 1, "", true));
B_880 = Fn((V _arrowThis909, int _argc900, V ic_906, V tip_907, V main_908, V _a905, V[] _rest901) => {
V b_910 = default;
b_910 = Call(el_55, V.Undef, ((V)("button")), ((V)(JsStrBuf.Begin().S("width:34px;height:34px;border-radius:50%;border:2px solid ").S((Truthy(main_908) ? "#8a6420" : "#c9ad86")).S(";background:").S((Truthy(main_908) ? "#e2b14a" : "#fbf3e3")).S(";color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;flex:none;").End())), u_879);
Set(b_910, "innerHTML", GetK(ICON_89, ic_906));
Set(b_910, "_ic", ic_906);
Set(b_910, "title", tip_907);
return b_910;
return default;
}, 3, "", true);
Set(N_878, "pp", Call(B_880, V.Undef, ((V)("pause")), ((V)("Pause")), (true ? V.True : V.False)));
mid_881 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;flex-direction:column;gap:4px;width:180px;")), u_879);
row_882 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;align-items:baseline;justify-content:space-between;gap:6px;")), mid_881);
Set(N_878, "ttl", Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12px;line-height:1.15;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;min-width:0;")), row_882));
Set(N_878, "tm", Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:10.5px;line-height:1.15;white-space:nowrap;font-variant-numeric:tabular-nums;color:#8a5a2e;flex:none;")), row_882));
bar_883 = Call(el_55, V.Undef, ((V)("div")), ((V)("height:7px;border-radius:99px;background:#e2cfa8;overflow:hidden;")), mid_881);
Set(N_878, "fill", Call(el_55, V.Undef, ((V)("div")), ((V)("height:100%;width:0;border-radius:99px;background:#8a6420;")), bar_883));
Set(N_878, "ls", Call(B_880, V.Undef, ((V)("list")), ((V)("Pick a movie"))));
Set(N_878, "fs", Call(B_880, V.Undef, ((V)("full")), ((V)("Watch full screen"))));
Set(N_878, "sk", Call(B_880, V.Undef, ((V)("skip")), ((V)("End the movie"))));
Set(GetC(N_878, "fs", ref _ic[499]), "onclick", Fn((V _arrowThis917, int _argc911, V _a913, V _a914, V _a915, V _a916, V[] _rest912) => {
return Call(focus_58, V.Undef, (!(Truthy(GetC(FZ_52, "on", ref _ic[498]))) ? V.True : V.False));
}, 0, "", true));
Set(N_878, "menu", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;right:0;bottom:48px;width:270px;display:none;flex-direction:column;gap:3px;padding:8px;border-radius:18px;background:#fbf3e3;border:2px solid #c9ad86;box-shadow:0 4px 0 rgba(90,58,30,0.25);")), u_879));
Set(GetC(N_878, "pp", ref _ic[501]), "onclick", Fn((V _arrowThis924, int _argc918, V _a920, V _a921, V _a922, V _a923, V[] _rest919) => {
if (Truthy(SH_50)) {
Call(setPause_83, V.Undef, (!(Truthy(GetC(SH_50, "pause", ref _ic[500]))) ? V.True : V.False));
}
return default;
}, 0, "", true));
Set(GetC(N_878, "sk", ref _ic[502]), "onclick", Fn((V _arrowThis931, int _argc925, V _a927, V _a928, V _a929, V _a930, V[] _rest926) => {
if (Truthy(SH_50)) {
Call(stopShow_88, V.Undef);
}
return default;
}, 0, "", true));
Set(GetC(N_878, "ls", ref _ic[506]), "onclick", Fn((V _arrowThis938, int _argc932, V _a934, V _a935, V _a936, V _a937, V[] _rest933) => {
return Call(menu_91, V.Undef, (SEqS(GetC(GetC(GetC(N_878, "menu", ref _ic[503]), "style", ref _ic[504]), "display", ref _ic[505]), "none") ? V.True : V.False));
}, 0, "", true));
return default;
}, 1, "mkUI", false);
menu_91 = Fn((V _self939, int _argc940, V on_946, V _a943, V _a944, V _a945, V[] _rest941) => {
V N_947 = default;
V tr_948 = default;
if (_self939.IsNullish) _self939 = GlobalV;
N_947 = (L_47 is var _t949 && !Truthy(_t949) ? _t949 : GetC(L_47, "_mn", ref _ic[507]));
if ((!(Truthy(N_947)) || !(Truthy(GetC(N_947, "menu", ref _ic[508]))))) {
return default;
}
if (!(Truthy(on_946))) {
Set(GetC(GetC(N_947, "menu", ref _ic[509]), "style", ref _ic[510]), "display", ((V)("none")));
return default;
}
Set(GetC(N_947, "menu", ref _ic[511]), "innerHTML", ((V)("")));
Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12px;color:#8a5a2e;padding:2px 6px 3px;")), GetC(N_947, "menu", ref _ic[512]), ((V)("Movies")));
tr_948 = ((TH_46 is var _t950 && !Truthy(_t950) ? _t950 : GetC(TH_46, "tier", ref _ic[513])) is var _t951 && Truthy(_t951) ? _t951 : ((V)(1D)));
InvokeC(Call(ML_68, V.Undef), "forEach", ref _ic[528], Fn((V _arrowThis959, int _argc952, V m_958, V _a955, V _a956, V _a957, V[] _rest953) => {
V ok_960 = default;
V cur_961 = default;
V rs_962 = default;
V sub_963 = default;
V b_964 = default;
V tx_965 = default;
ok_960 = ((!(!(Truthy(GetC(m_958, "mk", ref _ic[514])))) && Le(GetC(m_958, "tier", ref _ic[515]), tr_948)) ? V.True : V.False);
cur_961 = (!(!(Truthy((SH_50 is var _t966 && !Truthy(_t966) ? _t966 : (SEq(GetC(GetC(SH_50, "mv", ref _ic[516]), "id", ref _ic[517]), GetC(m_958, "id", ref _ic[518])) ? V.True : V.False))))) ? V.True : V.False);
rs_962 = ((ToNum((Call(lsG_70, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(m_958, "id", ref _ic[519])).End()))) is var _t967 && Truthy(_t967) ? _t967 : ((V)(0D)))) > 2D) ? V.True : V.False);
sub_963 = ((V)((Gt(GetC(m_958, "tier", ref _ic[523]), tr_948) ? JsStrBuf.Begin().S("Needs a tier ").V(GetC(m_958, "tier", ref _ic[520])).S(" screen").End() : (!(Truthy(GetC(m_958, "mk", ref _ic[522]))) ? "Unlocked \u00b7 movie coming soon" : (Truthy(cur_961) ? "Now showing" : JsStrBuf.Begin().N(Round((ToNum(GetC(m_958, "dur", ref _ic[521])) / 60D))).S(" min").S((Truthy(rs_962) ? " \u00b7 resumes where you left off" : "")).End())))));
b_964 = Call(el_55, V.Undef, ((V)("button")), ((V)(JsStrBuf.Begin().S("display:flex;align-items:center;gap:8px;text-align:left;padding:6px 9px;min-height:42px;border-radius:12px;border:2px solid ").S((Truthy(cur_961) ? "#8a6420" : "transparent")).S(";background:").S((Truthy(cur_961) ? "#f3dca6" : (Truthy(ok_960) ? "#ffffff" : "transparent"))).S(";cursor:").S((Truthy((ok_960 is var _t968 && !Truthy(_t968) ? _t968 : (!(Truthy(cur_961)) ? V.True : V.False))) ? "pointer" : "default")).S(";font-family:'Fredoka',sans-serif;color:").S((Truthy(ok_960) ? "#3a1a5c" : "#9a8262")).S(";").End())), GetC(N_947, "menu", ref _ic[524]));
Call(el_55, V.Undef, ((V)("div")), ((V)(string.Concat("width:22px;height:22px;border-radius:50%;flex:none;display:flex;align-items:center;justify-content:center;font-size:11px;font-weight:700;background:", (Truthy(ok_960) ? "#e2b14a" : "#eadcc2"), ";color:#3a1a5c;"))), b_964, ((V)(ToStrS(GetC(m_958, "tier", ref _ic[525])))));
tx_965 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;flex-direction:column;gap:1px;min-width:0;")), b_964);
Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12.5px;font-weight:600;line-height:1.15;")), tx_965, GetC(m_958, "title", ref _ic[526]));
Call(el_55, V.Undef, ((V)("div")), ((V)(string.Concat("font-size:10.5px;font-weight:500;line-height:1.15;color:", (Truthy(ok_960) ? "#8a5a2e" : "#a8916f"), ";"))), tx_965, sub_963);
if (Truthy((ok_960 is var _t969 && !Truthy(_t969) ? _t969 : (!(Truthy(cur_961)) ? V.True : V.False)))) {
Set(b_964, "onclick", Fn((V _arrowThis976, int _argc970, V _a972, V _a973, V _a974, V _a975, V[] _rest971) => {
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(play_82, V.Undef, GetC(m_958, "id", ref _ic[527]));
return default;
}, 0, "", true));
}
return default;
}, 1, "", true));
Set(GetC(GetC(N_947, "menu", ref _ic[529]), "style", ref _ic[530]), "display", ((V)("flex")));
return default;
}, 1, "menu", false);
uiUpd_92 = Fn((V _self977, int _argc978, V _a980, V _a981, V _a982, V _a983, V[] _rest979) => {
V N_984 = default;
V on_985 = default;
V d_986 = default;
V mv_987 = default;
double m_988 = 0;
V ttl_989 = default;
V tm_990 = default;
V ic_991 = default;
if (_self977.IsNullish) _self977 = GlobalV;
N_984 = (L_47 is var _t992 && !Truthy(_t992) ? _t992 : GetC(L_47, "_mn", ref _ic[531]));
if ((!(Truthy(N_984)) || !(Truthy(GetC(N_984, "ui", ref _ic[532]))))) {
return default;
}
on_985 = (!(!(Truthy(SH_50))) ? V.True : V.False);
d_986 = ((V)((Truthy(on_985) ? "flex" : "none")));
if (!SEq(GetC(GetC(GetC(N_984, "ui", ref _ic[533]), "style", ref _ic[534]), "display", ref _ic[535]), d_986)) {
Set(GetC(GetC(N_984, "ui", ref _ic[536]), "style", ref _ic[537]), "display", d_986);
}
if (!(Truthy(on_985))) {
return default;
}
{
V fr_993 = default;
V rr_994 = default;
double k_995 = 0;
V top_996 = default;
fr_993 = InvokeC(L_47, "getBoundingClientRect", ref _ic[538]);
rr_994 = (Truthy(RM_48) ? InvokeC(RM_48, "getBoundingClientRect", ref _ic[539]) : fr_993);
k_995 = (Truthy(GetC(fr_993, "height", ref _ic[542])) ? (ToNum(GetC(L_47, "offsetHeight", ref _ic[540])) / ToNum(GetC(fr_993, "height", ref _ic[541]))) : 1D);
top_996 = ((V)(JsStrBuf.Begin().V(InvokeC(((V)((!SEq(GetC(GetC(N_984, "ui", ref _ic[546]), "parentNode", ref _ic[547]), L_47) ? (ToNum(GetC(G("window"), "innerHeight", ref _ic[543])) - 70D) : (((ToNum(GetC(rr_994, "bottom", ref _ic[544])) - ToNum(GetC(fr_993, "top", ref _ic[545]))) * k_995) - 104D)))), "toFixed", ref _ic[548], ((V)(0D)))).S("px").End()));
if (!SEq(GetC(GetC(GetC(N_984, "ui", ref _ic[549]), "style", ref _ic[550]), "top", ref _ic[551]), top_996)) {
Set(GetC(GetC(N_984, "ui", ref _ic[552]), "style", ref _ic[553]), "top", top_996);
Set(GetC(GetC(N_984, "ui", ref _ic[554]), "style", ref _ic[555]), "bottom", ((V)("auto")));
}
}
{
V fi_997 = default;
fi_997 = ((V)((Truthy(GetC(FZ_52, "on", ref _ic[556])) ? "shrink" : "full")));
if (Truthy((GetC(N_984, "fs", ref _ic[557]) is var _t998 && !Truthy(_t998) ? _t998 : (!SEq(GetC(GetC(N_984, "fs", ref _ic[558]), "_ic", ref _ic[559]), fi_997) ? V.True : V.False)))) {
Set(GetC(N_984, "fs", ref _ic[560]), "_ic", fi_997);
Set(GetC(N_984, "fs", ref _ic[561]), "innerHTML", GetK(ICON_89, fi_997));
Set(GetC(N_984, "fs", ref _ic[563]), "title", ((V)((Truthy(GetC(FZ_52, "on", ref _ic[562])) ? "Back to the room" : "Watch full screen"))));
}
}
mv_987 = GetC(SH_50, "mv", ref _ic[564]);
m_988 = Max(0D, Min(ToNum(GetC(mv_987, "dur", ref _ic[565])), ToNum(GetC(SH_50, "mt", ref _ic[566]))));
ttl_989 = (Truthy(((GtN(GetC(SH_50, "msgT", ref _ic[569]), 0D) ? V.True : V.False) is var _t999 && !Truthy(_t999) ? _t999 : GetC(SH_50, "msg", ref _ic[570]))) ? GetC(SH_50, "msg", ref _ic[567]) : GetC(mv_987, "title", ref _ic[568]));
tm_990 = ((V)(JsStrBuf.Begin().V(Call(fmt_72, V.Undef, ((V)(m_988)))).S(" / ").V(Call(fmt_72, V.Undef, GetC(mv_987, "dur", ref _ic[571]))).End()));
ic_991 = ((V)((Truthy(GetC(SH_50, "pause", ref _ic[572])) ? "play" : "pause")));
if (!SEq(GetC(GetC(N_984, "ttl", ref _ic[573]), "textContent", ref _ic[574]), ttl_989)) {
Set(GetC(N_984, "ttl", ref _ic[575]), "textContent", ttl_989);
}
if (!SEq(GetC(GetC(N_984, "tm", ref _ic[576]), "textContent", ref _ic[577]), tm_990)) {
Set(GetC(N_984, "tm", ref _ic[578]), "textContent", tm_990);
}
Set(GetC(GetC(N_984, "fill", ref _ic[581]), "style", ref _ic[582]), "width", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((100D * m_988) / ToNum(GetC(mv_987, "dur", ref _ic[579]))))), "toFixed", ref _ic[580], ((V)(2D)))).S("%").End())));
if (!SEq(GetC(GetC(N_984, "pp", ref _ic[583]), "_ic", ref _ic[584]), ic_991)) {
Set(GetC(N_984, "pp", ref _ic[585]), "_ic", ic_991);
Set(GetC(N_984, "pp", ref _ic[586]), "innerHTML", GetK(ICON_89, ic_991));
Set(GetC(N_984, "pp", ref _ic[588]), "title", ((V)((Truthy(GetC(SH_50, "pause", ref _ic[587])) ? "Play" : "Pause"))));
}
return default;
}, 0, "uiUpd", false);
adAudio_93 = Fn((V _self1000, int _argc1001, V t0_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
if (_self1000.IsNullish) _self1000 = GlobalV;
Call(noise_26, V.Undef, t0_1007, ((V)(0.5)), NewObj(6).Put("ft", ((V)("bandpass"))).Put("f", ((V)(400D))).Put("fTo", ((V)(5000D))).Put("q", ((V)(1.2))).Put("vol", ((V)(0.12))).Put("at", ((V)(0.4))).V);
Call(tone_25, V.Undef, ((V)((ToNum(t0_1007) - 0.3))), ((V)(58D)), ((V)(10.8)), NewObj(2).Put("vol", ((V)(0.02))).Put("at", ((V)(0.3))).V);
Call(kick_27, V.Undef, Add(t0_1007, ((V)(0.5))), ((V)(1D)));
Call(crash_34, V.Undef, Add(t0_1007, ((V)(0.5))));
Call(chord_33, V.Undef, Add(t0_1007, ((V)(0.5))), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(0.9)));
InvokeC(Arr(((V)(84D)), ((V)(88D)), ((V)(91D)), ((V)(96D))), "forEach", ref _ic[589], Fn((V _arrowThis1016, int _argc1008, V m_1014, V i_1015, V _a1012, V _a1013, V[] _rest1009) => {
return Call(bell_32, V.Undef, Add(Add(t0_1007, ((V)(0.62))), ((V)((ToNum(i_1015) * 0.06)))), m_1014, ((V)(0.6)), ((V)(0.06)));
}, 2, "", true));
Call(kick_27, V.Undef, Add(t0_1007, ((V)(1D))), ((V)(0.6)));
Call(kick_27, V.Undef, Add(t0_1007, ((V)(1.5))), ((V)(0.6)));
Call(hat_29, V.Undef, Add(t0_1007, ((V)(1.25))));
Call(hat_29, V.Undef, Add(t0_1007, ((V)(1.75))));
{
double s_1017 = 0;
s_1017 = 0D;
while (true) {
if (!((s_1017 < 52D))) break;
Call(groove_38, V.Undef, Add(Add(t0_1007, ((V)(2D))), ((V)((s_1017 * STEP_12)))), ((V)(s_1017)));
s_1017++;
}
}
InvokeC(Arr(((V)(2.5)), ((V)(3D)), ((V)(3.5)), ((V)(4D))), "forEach", ref _ic[590], Fn((V _arrowThis1027, int _argc1019, V x_1025, V k_1026, V _a1023, V _a1024, V[] _rest1020) => {
return Call(squishS_35, V.Undef, Add(t0_1007, x_1025), k_1026);
}, 2, "", true));
InvokeC(Arr(((V)(72D)), ((V)(74D)), ((V)(76D)), ((V)(79D)), ((V)(81D)), ((V)(84D))), "forEach", ref _ic[591], Fn((V _arrowThis1036, int _argc1028, V m_1034, V i_1035, V _a1032, V _a1033, V[] _rest1029) => {
return Call(bell_32, V.Undef, Add(Add(t0_1007, ((V)(4.6))), ((V)((0.16 * ToNum(i_1035))))), m_1034, ((V)(0.4)), ((V)(0.14)));
}, 2, "", true));
Call(tone_25, V.Undef, Add(t0_1007, ((V)(7D))), ((V)(180D)), ((V)(0.4)), NewObj(4).Put("to", ((V)(420D))).Put("slide", ((V)(0.25))).Put("vol", ((V)(0.2))).Put("type", ((V)("triangle"))).V);
Call(kick_27, V.Undef, Add(t0_1007, ((V)(8.5))), ((V)(1D)));
Call(crash_34, V.Undef, Add(t0_1007, ((V)(8.5))));
Call(chord_33, V.Undef, Add(t0_1007, ((V)(8.5))), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(1.3)));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(84D)), ((V)(88D))), "forEach", ref _ic[592], Fn((V _arrowThis1045, int _argc1037, V m_1043, V i_1044, V _a1041, V _a1042, V[] _rest1038) => {
return Call(lead_31, V.Undef, Add(Add(t0_1007, ((V)(8.6))), ((V)((ToNum(i_1044) * 0.1)))), m_1043, ((V)(0.25)), ((V)(0.1)));
}, 2, "", true));
Call(kick_27, V.Undef, Add(t0_1007, ((V)(9D))), ((V)(0.7)));
Call(snare_28, V.Undef, Add(t0_1007, ((V)(9.25))), ((V)(0.25)));
Call(kick_27, V.Undef, Add(t0_1007, ((V)(9.5))), ((V)(0.9)));
Call(chord_33, V.Undef, Add(t0_1007, ((V)(9.5))), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(1.2)), ((V)(0.045)));
InvokeC(Arr(((V)(96D)), ((V)(100D)), ((V)(103D)), ((V)(108D))), "forEach", ref _ic[593], Fn((V _arrowThis1054, int _argc1046, V m_1052, V i_1053, V _a1050, V _a1051, V[] _rest1047) => {
return Call(bell_32, V.Undef, Add(Add(t0_1007, ((V)(9.6))), ((V)((ToNum(i_1053) * 0.05)))), m_1052, ((V)(0.7)), ((V)(0.05)));
}, 2, "", true));
return default;
}, 1, "adAudio", false);
mkVideo_95 = Fn((V _self1055, int _argc1056, V art_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
V root_1063 = default;
V st_1064 = default;
V bg_1065 = default;
V rays_1066 = default;
V sc_1067 = default;
V T_1068 = default;
V I_1069 = default;
V put_1070 = default;
V foot_1071 = default;
V star_1072 = default;
V V_1073 = default;
V so_1074 = default;
V leader_1075 = default;
V flash_1076 = default;
V blk_1077 = default;
V BG_1078 = default;
V SPILL_1079 = default;
V press_1080 = default;
V upd_1081 = default;
if (_self1055.IsNullish) _self1055 = GlobalV;
upd_1081 = Fn((V _self1082, int _argc1083, V t_1089, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
double si_1090 = 0;
double ph_1091 = 0;
double bn_1092 = 0;
double bp_1093 = 0;
double hop_1094 = 0;
double fl_1095 = 0;
if (_self1082.IsNullish) _self1082 = GlobalV;
si_1090 = (LtN(t_1089, 2D) ? 0D : (LtN(t_1089, 4.5) ? 1D : (LtN(t_1089, 7D) ? 2D : (LtN(t_1089, 8.5) ? 3D : 4D))));
ph_1091 = ((((ToNum(t_1089) % BEAT_8) + BEAT_8) % BEAT_8) / BEAT_8);
bn_1092 = System.Math.Floor((ToNum(t_1089) / BEAT_8));
bp_1093 = FdLibm.Exp(((-ph_1091) * 5D));
hop_1094 = FdLibm.Sin((System.Math.PI * ph_1091));
InvokeC(sc_1067, "forEach", ref _ic[595], Fn((V _arrowThis1104, int _argc1096, V s_1102, V i_1103, V _a1100, V _a1101, V[] _rest1097) => {
Set(GetC(s_1102, "style", ref _ic[594]), "display", ((V)(((GeN(t_1089, 0D) && SEqN(i_1103, si_1090)) ? "block" : "none"))));
return default;
}, 2, "", true));
Set(GetC(bg_1065, "style", ref _ic[596]), "background", (LtN(t_1089, 0D) ? ((V)("#05030a")) : GetIdx(BG_1078, si_1090)));
Set(GetC(bg_1065, "style", ref _ic[597]), "opacity", ((si_1090 == 0D) ? Call(P_19, V.Undef, t_1089, ((V)(0D)), ((V)(0.4))) : ((V)(1D))));
Set(GetC(rays_1066, "style", ref _ic[598]), "display", ((V)(((GeN(t_1089, 0D) && ((si_1090 == 0D) || (si_1090 == 4D))) ? "block" : "none"))));
Set(GetC(rays_1066, "style", ref _ic[599]), "opacity", ((V)((0.12 + (0.08 * bp_1093)))));
Set(GetC(rays_1066, "style", ref _ic[600]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").N((ToNum(t_1089) * 25D)).S("deg)").End())));
Call(put_1070, V.Undef, leader_1075, ((V)(160D)), ((V)(90D)), ((V)(1D)), ((V)(0D)), ((V)((LtN(t_1089, 0D) ? (ToNum(Call(P_19, V.Undef, t_1089, ((V)((-1D))), ((V)((-0.6))))) * (1D - ToNum(Call(P_19, V.Undef, t_1089, ((V)((-0.25))), ((V)(0D)))))) : 0D))));
if ((si_1090 == 0D)) {
V k1_1105 = default;
V k2_1106 = default;
double pu_1107 = 0;
V ex_1108 = default;
k1_1105 = Call(P_19, V.Undef, t_1089, ((V)(0.42)), ((V)(0.85)), GetC(E_18, "back", ref _ic[601]));
k2_1106 = Call(P_19, V.Undef, t_1089, ((V)(0.6)), ((V)(1.02)), GetC(E_18, "back", ref _ic[602]));
pu_1107 = (GtN(t_1089, 1D) ? (1D + (0.05 * bp_1093)) : 1D);
ex_1108 = Call(P_19, V.Undef, t_1089, ((V)(1.8)), ((V)(2D)));
Call(put_1070, V.Undef, GetC(V_1073, "a1", ref _ic[603]), ((V)(160D)), ((V)(70D)), ((V)(((ToNum(k1_1105) * pu_1107) * (1D + (ToNum(ex_1108) * 0.3))))), ((V)(((-4D) * (1D - ToNum(k1_1105))))), ((V)((GtN(k1_1105, 0D) ? (1D - ToNum(ex_1108)) : 0D))));
Call(put_1070, V.Undef, GetC(V_1073, "a2", ref _ic[604]), ((V)(160D)), ((V)(116D)), ((V)(((ToNum(k2_1106) * pu_1107) * (1D + (ToNum(ex_1108) * 0.3))))), ((V)((3D * (1D - ToNum(k2_1106))))), ((V)((GtN(k2_1106, 0D) ? (1D - ToNum(ex_1108)) : 0D))));
Call(foot_1071, V.Undef, GetIdx(GetC(V_1073, "ap", ref _ic[605]), 0D), ((V)(56D)), ((V)((214D - (54D * ToNum(Call(P_19, V.Undef, t_1089, ((V)(1D)), ((V)(1.35)), GetC(E_18, "back", ref _ic[606]))))))), ((V)(1D)), ((V)(1D)), ((V)((-8D))));
Call(foot_1071, V.Undef, GetIdx(GetC(V_1073, "ap", ref _ic[607]), 1D), ((V)(264D)), ((V)((214D - (54D * ToNum(Call(P_19, V.Undef, t_1089, ((V)(1.1)), ((V)(1.45)), GetC(E_18, "back", ref _ic[608]))))))), ((V)(1D)), ((V)(1D)), ((V)(8D)));
InvokeC(Arr(Arr(((V)(50D)), ((V)(38D))), Arr(((V)(272D)), ((V)(34D))), Arr(((V)(32D)), ((V)(124D))), Arr(((V)(290D)), ((V)(130D)))), "forEach", ref _ic[610], Fn((V _arrowThis1121, int _argc1109, V _a1111, V i_1115, V _a1113, V _a1114, V[] _rest1110) => {
V x_1118 = default;
V y_1120 = default;
{ V _t1116 = ListOf(_a1111);
{ V _t1117 = GetIdx(_t1116, 0D);
x_1118 = _t1117; }
{ V _t1119 = GetIdx(_t1116, 1D);
y_1120 = _t1119; }
}
return Call(put_1070, V.Undef, GetK(GetC(V_1073, "as", ref _ic[609]), i_1115), x_1118, y_1120, ((V)((0.8 + (0.4 * FdLibm.Sin(((ToNum(t_1089) * 9D) + (ToNum(i_1115) * 2D))))))), ((V)(0D)), ((V)((ToNum(Call(P_19, V.Undef, t_1089, ((V)(0.5)), ((V)(0.7)))) * (0.55 + (0.45 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1089) * 7D))), i_1115)))))))));
}, 2, "", true));
}
if ((si_1090 == 1D)) {
V pr_1122 = default;
V en_1123 = default;
V rd_1124 = default;
V W_1125 = default;
pr_1122 = Call(press_1080, V.Undef, t_1089, Arr(((V)(2.5)), ((V)(3D)), ((V)(3.5)), ((V)(4D))));
en_1123 = Call(P_19, V.Undef, t_1089, ((V)(2D)), ((V)(2.35)), GetC(E_18, "back", ref _ic[611]));
Call(put_1070, V.Undef, GetC(V_1073, "bc", ref _ic[612]), ((V)(160D)), ((V)(24D)), Call(P_19, V.Undef, t_1089, ((V)(2D)), ((V)(2.3)), GetC(E_18, "back", ref _ic[613])), ((V)(0D)), ((V)(1D)));
Call(foot_1071, V.Undef, GetC(V_1073, "bm", ref _ic[614]), ((V)(160D)), ((V)(((178D + (70D * (1D - ToNum(en_1123)))) - (Truthy(GetC(pr_1122, "n", ref _ic[615])) ? 0D : (4D * hop_1094))))), ((V)((1D + (0.32 * ToNum(GetC(pr_1122, "sq", ref _ic[616])))))), ((V)((1D - (0.3 * ToNum(GetC(pr_1122, "sq", ref _ic[617])))))), ((V)(0D)), ((V)(1D)));
rd_1124 = Call(cl_17, V.Undef, ((V)((ToNum(GetC(pr_1122, "d", ref _ic[618])) / 0.45))));
Set(GetC(GetC(V_1073, "br", ref _ic[619]), "style", ref _ic[620]), "transform", ((V)(JsStrBuf.Begin().S("translate(160px,112px) translate(-50%,-50%) scale(").N((0.3 + (1.6 * ToNum(rd_1124)))).S(")").End())));
Set(GetC(GetC(V_1073, "br", ref _ic[622]), "style", ref _ic[623]), "opacity", ((V)((Truthy(GetC(pr_1122, "n", ref _ic[621])) ? (0.85 * (1D - ToNum(rd_1124))) : 0D))));
W_1125 = GetIdx(Arr(Arr(((V)(250D)), ((V)(66D)), ((V)(12D))), Arr(((V)(72D)), ((V)(70D)), ((V)((-12D)))), Arr(((V)(252D)), ((V)(100D)), ((V)(10D))), Arr(((V)(70D)), ((V)(104D)), ((V)((-10D))))), Max(0D, (ToNum(GetC(pr_1122, "n", ref _ic[624])) - 1D)));
Call(put_1070, V.Undef, GetC(V_1073, "bw", ref _ic[625]), GetIdx(W_1125, 0D), GetIdx(W_1125, 1D), Call(P_19, V.Undef, GetC(pr_1122, "d", ref _ic[626]), ((V)(0D)), ((V)(0.2)), GetC(E_18, "back", ref _ic[627])), GetIdx(W_1125, 2D), ((V)((Truthy(GetC(pr_1122, "n", ref _ic[629])) ? (1D - ToNum(Call(P_19, V.Undef, GetC(pr_1122, "d", ref _ic[628]), ((V)(0.32)), ((V)(0.5))))) : 0D))));
Set(GetC(V_1073, "bx", ref _ic[631]), "textContent", ((V)(JsStrBuf.Begin().S("COMBO x").N(Max(1D, ToNum(GetC(pr_1122, "n", ref _ic[630])))).End())));
Call(put_1070, V.Undef, GetC(V_1073, "bx", ref _ic[632]), ((V)(262D)), ((V)(156D)), ((V)((1D + (0.4 * FdLibm.Exp(((-ToNum(GetC(pr_1122, "d", ref _ic[633]))) * 8D)))))), ((V)((-4D))), ((V)((Truthy(GetC(pr_1122, "n", ref _ic[634])) ? 1D : 0D))));
}
if ((si_1090 == 2D)) {
Call(put_1070, V.Undef, GetC(V_1073, "cc", ref _ic[635]), ((V)(160D)), ((V)(26D)), Call(P_19, V.Undef, t_1089, ((V)(4.5)), ((V)(4.8)), GetC(E_18, "back", ref _ic[636])), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(V_1073, "ck", ref _ic[639]), "forEach", ref _ic[640], Fn((V _arrowThis1134, int _argc1126, V n_1132, V i_1133, V _a1130, V _a1131, V[] _rest1127) => {
double a_1135 = 0;
V k_1136 = default;
double h_1137 = 0;
double x_1138 = 0;
double y_1139 = 0;
a_1135 = (4.6 + (0.16 * ToNum(i_1133)));
k_1136 = Call(P_19, V.Undef, t_1089, ((V)(a_1135)), ((V)((a_1135 + 0.32))), GetC(E_18, "back", ref _ic[637]));
h_1137 = (NumTruthy((ToNum(Add(((V)(bn_1092)), i_1133)) % 2D)) ? 0D : ((hop_1094 * 7D) * (GtN(t_1089, 5.6) ? 1D : 0D)));
x_1138 = (38D + (48.8 * ToNum(i_1133)));
y_1139 = (150D + (NumTruthy((ToNum(i_1133) % 2D)) ? 14D : 0D));
Call(foot_1071, V.Undef, n_1132, ((V)(x_1138)), ((V)((y_1139 - h_1137))), k_1136, k_1136, ((V)(((NumTruthy((ToNum(i_1133) % 2D)) ? 4D : (-4D)) * hop_1094))), ((V)((GtN(k_1136, 0.01) ? 1D : 0D))));
Call(put_1070, V.Undef, GetK(GetC(V_1073, "cs", ref _ic[638]), i_1133), ((V)((x_1138 + 18D))), ((V)((y_1139 - 52D))), Add(((V)(0.6)), Call(P_19, V.Undef, t_1089, ((V)(a_1135)), ((V)((a_1135 + 0.2))))), ((V)(0D)), ((V)((GtN(t_1089, a_1135) ? (1D - ToNum(Call(P_19, V.Undef, t_1089, ((V)((a_1135 + 0.15))), ((V)((a_1135 + 0.5)))))) : 0D))));
return default;
}, 2, "", true));
}
if ((si_1090 == 3D)) {
V k_1140 = default;
V seats_1141 = default;
Call(put_1070, V.Undef, GetC(V_1073, "dc", ref _ic[641]), ((V)(160D)), ((V)(24D)), Call(P_19, V.Undef, t_1089, ((V)(7D)), ((V)(7.3)), GetC(E_18, "back", ref _ic[642])), ((V)(0D)), ((V)(1D)));
k_1140 = Call(P_19, V.Undef, t_1089, ((V)(7D)), ((V)(7.32)), GetC(E_18, "back", ref _ic[643]));
seats_1141 = Arr(Arr(((V)(112D)), ((V)(140D))), Arr(((V)(160D)), ((V)(140D))), Arr(((V)(208D)), ((V)(140D))));
if (Truthy(GetC(V_1073, "ds", ref _ic[644]))) {
double s_1142 = 0;
double w_1143 = 0;
double h_1144 = 0;
double x0_1145 = 0;
double y0_1146 = 0;
double cw_1147 = 0;
s_1142 = Min((210D / ToNum(GetC(so_1074, "w", ref _ic[645]))), (108D / ToNum(GetC(so_1074, "h", ref _ic[646]))));
w_1143 = (ToNum(GetC(so_1074, "w", ref _ic[647])) * s_1142);
h_1144 = (ToNum(GetC(so_1074, "h", ref _ic[648])) * s_1142);
x0_1145 = (160D - (w_1143 / 2D));
y0_1146 = (172D - h_1144);
Set(GetC(GetC(V_1073, "ds", ref _ic[649]), "style", ref _ic[650]), "width", ((V)(JsStrBuf.Begin().N(w_1143).S("px").End())));
Set(GetC(GetC(V_1073, "ds", ref _ic[651]), "style", ref _ic[652]), "height", ((V)(JsStrBuf.Begin().N(h_1144).S("px").End())));
Set(GetC(GetC(V_1073, "ds", ref _ic[653]), "style", ref _ic[654]), "transform", ((V)(JsStrBuf.Begin().S("translate(").N(x0_1145).S("px,").N(y0_1146).S("px) scale(").V(k_1140).S(")").End())));
Set(GetC(GetC(V_1073, "ds", ref _ic[655]), "style", ref _ic[656]), "opacity", ((V)((GtN(k_1140, 0.01) ? 1D : 0D))));
if (Truthy((GetC(so_1074, "seats", ref _ic[657]) is var _t1148 && !Truthy(_t1148) ? _t1148 : (GeN(GetC(GetC(so_1074, "seats", ref _ic[658]), "length", ref _ic[659]), 3D) ? V.True : V.False)))) {
V bb_1149 = default;
V pick_1150 = default;
bb_1149 = (GetC(so_1074, "bb", ref _ic[660]) is var _t1151 && Truthy(_t1151) ? _t1151 : Arr(((V)(0D)), ((V)(0D)), GetC(so_1074, "w", ref _ic[661]), GetC(so_1074, "h", ref _ic[662])));
pick_1150 = (GtN(GetC(GetC(so_1074, "seats", ref _ic[667]), "length", ref _ic[668]), 3D) ? Arr(((V)(0D)), ((V)(System.Math.Floor((ToNum(GetC(GetC(so_1074, "seats", ref _ic[663]), "length", ref _ic[664])) / 2D)))), ((V)((ToNum(GetC(GetC(so_1074, "seats", ref _ic[665]), "length", ref _ic[666])) - 1D)))) : Arr(((V)(0D)), ((V)(1D)), ((V)(2D))));
seats_1141 = InvokeC(pick_1150, "map", ref _ic[673], FnTup((V _arrowThis1159, int _argc1152, V j_1158, V _a1155, V _a1156, V _a1157, V[] _rest1153) => {
return new Tup(((V)((x0_1145 + ((ToNum(GetC(GetK(GetC(so_1074, "seats", ref _ic[669]), j_1158), "x", ref _ic[670])) - ToNum(GetIdx(bb_1149, 0D))) * s_1142)))), ((V)((y0_1146 + ((ToNum(GetC(GetK(GetC(so_1074, "seats", ref _ic[671]), j_1158), "y", ref _ic[672])) - ToNum(GetIdx(bb_1149, 1D))) * s_1142)))));
}, 1, "", true));
}
cw_1147 = Max(44D, Min(72D, (78D * s_1142)));
InvokeC(GetC(V_1073, "dk", ref _ic[676]), "forEach", ref _ic[677], Fn((V _arrowThis1167, int _argc1160, V n_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
Set(n_1166, "_w", ((V)(cw_1147)));
Set(GetC(n_1166, "style", ref _ic[674]), "width", ((V)(JsStrBuf.Begin().N(cw_1147).S("px").End())));
Set(GetC(n_1166, "style", ref _ic[675]), "height", ((V)(JsStrBuf.Begin().N(cw_1147).S("px").End())));
return default;
}, 1, "", true));
}
InvokeC(GetC(V_1073, "dk", ref _ic[679]), "forEach", ref _ic[680], Fn((V _arrowThis1176, int _argc1168, V n_1174, V i_1175, V _a1172, V _a1173, V[] _rest1169) => {
double a_1177 = 0;
V d_1178 = default;
double h_1179 = 0;
V x_1180 = default;
V y_1181 = default;
a_1177 = (7.2 + (0.15 * ToNum(i_1175)));
d_1178 = Call(P_19, V.Undef, t_1089, ((V)(a_1177)), ((V)((a_1177 + 0.3))), GetC(E_18, "back", ref _ic[678]));
h_1179 = (NumTruthy((ToNum(Add(((V)(bn_1092)), i_1175)) % 2D)) ? 0D : ((hop_1094 * 4D) * (GtN(t_1089, 7.7) ? 1D : 0D)));
{ V _t1182 = GetK(seats_1141, i_1175);
{ V _t1183 = ListOf(_t1182);
{ V _t1184 = GetIdx(_t1183, 0D);
x_1180 = _t1184; }
{ V _t1185 = GetIdx(_t1183, 1D);
y_1181 = _t1185; }
} }
Call(foot_1071, V.Undef, n_1174, x_1180, ((V)(((ToNum(y_1181) - (70D * (1D - ToNum(d_1178)))) - h_1179))), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((GtN(t_1089, a_1177) ? 1D : 0D))));
return default;
}, 2, "", true));
}
if ((si_1090 == 4D)) {
V k_1186 = default;
k_1186 = Call(P_19, V.Undef, t_1089, ((V)(8.5)), ((V)(8.85)), GetC(E_18, "back", ref _ic[681]));
Call(put_1070, V.Undef, GetC(V_1073, "e1", ref _ic[682]), ((V)(160D)), ((V)(52D)), ((V)((ToNum(k_1186) * (1D + (0.04 * bp_1093))))), ((V)(0D)), ((V)((GtN(k_1186, 0.01) ? 1D : 0D))));
Call(put_1070, V.Undef, GetC(V_1073, "e2", ref _ic[683]), ((V)(160D)), ((V)(86D)), ((V)(1D)), ((V)(0D)), Call(P_19, V.Undef, t_1089, ((V)(8.8)), ((V)(9D))));
Call(put_1070, V.Undef, GetC(V_1073, "eb", ref _ic[684]), ((V)(160D)), ((V)(126D)), ((V)((ToNum(Call(P_19, V.Undef, t_1089, ((V)(8.9)), ((V)(9.2)), GetC(E_18, "back", ref _ic[685]))) * (1D + (0.07 * bp_1093))))), ((V)(0D)), ((V)((GtN(t_1089, 8.9) ? 1D : 0D))));
Call(foot_1071, V.Undef, GetIdx(GetC(V_1073, "ek", ref _ic[686]), 0D), ((V)((46D - (90D * (1D - ToNum(Call(P_19, V.Undef, t_1089, ((V)(8.6)), ((V)(8.95)), GetC(E_18, "back", ref _ic[687])))))))), ((V)((186D - (NumTruthy((bn_1092 % 2D)) ? 0D : (hop_1094 * 6D))))), ((V)(1D)), ((V)(1D)), ((V)((-6D))));
Call(foot_1071, V.Undef, GetIdx(GetC(V_1073, "ek", ref _ic[688]), 1D), ((V)((274D + (90D * (1D - ToNum(Call(P_19, V.Undef, t_1089, ((V)(8.65)), ((V)(9D)), GetC(E_18, "back", ref _ic[689])))))))), ((V)((186D - (NumTruthy((bn_1092 % 2D)) ? (hop_1094 * 6D) : 0D)))), ((V)(1D)), ((V)(1D)), ((V)(6D)));
InvokeC(Arr(Arr(((V)(118D)), ((V)(18D))), Arr(((V)(212D)), ((V)(22D))), Arr(((V)(252D)), ((V)(92D)))), "forEach", ref _ic[691], Fn((V _arrowThis1199, int _argc1187, V _a1189, V i_1193, V _a1191, V _a1192, V[] _rest1188) => {
V x_1196 = default;
V y_1198 = default;
{ V _t1194 = ListOf(_a1189);
{ V _t1195 = GetIdx(_t1194, 0D);
x_1196 = _t1195; }
{ V _t1197 = GetIdx(_t1194, 1D);
y_1198 = _t1197; }
}
return Call(put_1070, V.Undef, GetK(GetC(V_1073, "es", ref _ic[690]), i_1193), x_1196, y_1198, ((V)((0.8 + (0.4 * FdLibm.Sin(((ToNum(t_1089) * 9D) + (ToNum(i_1193) * 2D))))))), ((V)(0D)), ((V)((ToNum(Call(P_19, V.Undef, t_1089, ((V)(9D)), ((V)(9.2)))) * (0.55 + (0.45 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1089) * 7D))), i_1193)))))))));
}, 2, "", true));
}
fl_1095 = 0D;
InvokeC(Arr(((V)(2D)), ((V)(4.5)), ((V)(7D)), ((V)(8.5))), "forEach", ref _ic[692], Fn((V _arrowThis1207, int _argc1200, V c_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
fl_1095 = Max(fl_1095, (1D - (System.Math.Abs((ToNum(t_1089) - ToNum(c_1206))) / 0.1)));
return default;
}, 1, "", true));
Set(GetC(flash_1076, "style", ref _ic[693]), "opacity", ((V)((0.85 * ToNum(Call(cl_17, V.Undef, ((V)(fl_1095))))))));
Set(GetC(blk_1077, "style", ref _ic[694]), "opacity", Call(P_19, V.Undef, t_1089, ((V)(AD_10)), ((V)((AD_10 + 0.5)))));
return NewObj(2).Put("rgb", (LtN(t_1089, 0D) ? ((V)("200,210,255")) : GetIdx(SPILL_1079, si_1090))).Put("lit", ((V)((LtN(t_1089, 0D) ? 0.25 : (((1D - ToNum(Call(P_19, V.Undef, t_1089, ((V)(AD_10)), ((V)((AD_10 + 0.5)))))) * (0.85 + (0.15 * bp_1093))) + (fl_1095 * 0.6)))))).V;
return default;
}, 1, "upd", false);
root_1063 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;transform-origin:0 0;overflow:hidden;background:#05030a;border-radius:1px;")));
st_1064 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;transform-origin:0 0;overflow:hidden;font-family:'Fredoka',sans-serif;font-weight:700;")), root_1063);
bg_1065 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), st_1064);
rays_1066 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:-40px;top:-110px;width:400px;height:400px;")), st_1064);
Set(rays_1066, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"-200 -200 400 400\" width=\"400\" height=\"400\">").V(InvokeC(Array_from(NewObj(1).Put("length", ((V)(12D))).V, Fn((V _arrowThis1216, int _argc1208, V __1214, V i_1215, V _a1212, V _a1213, V[] _rest1209) => {
double a_1217 = 0;
double b_1218 = 0;
a_1217 = (((ToNum(i_1215) / 12D) * System.Math.PI) * 2D);
b_1218 = (a_1217 + (System.Math.PI / 12D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(InvokeC(((V)((FdLibm.Cos(a_1217) * 260D))), "toFixed", ref _ic[695], ((V)(1D)))).S(" ").V(InvokeC(((V)((FdLibm.Sin(a_1217) * 260D))), "toFixed", ref _ic[696], ((V)(1D)))).S("L").V(InvokeC(((V)((FdLibm.Cos(b_1218) * 260D))), "toFixed", ref _ic[697], ((V)(1D)))).S(" ").V(InvokeC(((V)((FdLibm.Sin(b_1218) * 260D))), "toFixed", ref _ic[698], ((V)(1D)))).S("Z\" fill=\"#ffffff\"></path>").End()));
return default;
}, 2, "", true)), "join", ref _ic[699], ((V)("")))).S("</svg>").End())));
sc_1067 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[700], Fn((V _arrowThis1225, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
return Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;")), st_1064);
}, 0, "", true));
T_1068 = Fn((V _arrowThis1238, int _argc1226, V p_1232, V s_1233, V size_1234, V col_1235, V[] _rest1227) => {
V sh_1236 = default;
V extra_1237 = default;
sh_1236 = (_argc1226 > 4 ? _rest1227[0] : V.Undef);
extra_1237 = (_argc1226 > 5 ? _rest1227[1] : V.Undef);
return Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;white-space:nowrap;line-height:1;font-size:").V(size_1234).S("px;color:").V(col_1235).S(";text-shadow:").V(sh_1236).S(";").V((extra_1237 is var _t1239 && Truthy(_t1239) ? _t1239 : ((V)("")))).End())), p_1232, s_1233);
}, 6, "", true);
I_1069 = Fn((V _arrowThis1249, int _argc1240, V p_1246, V k_1247, V w_1248, V _a1245, V[] _rest1241) => {
V n_1250 = default;
n_1250 = Call(el_55, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_1248).S("px;height:").V(w_1248).S("px;transform-origin:50% 94%;filter:drop-shadow(0 4px 4px rgba(20,8,40,0.35));").End())), p_1246);
Set(n_1250, "src", Call(csrc_16, V.Undef, k_1247));
Set(n_1250, "alt", ((V)("")));
Set(n_1250, "_w", w_1248);
return n_1250;
return default;
}, 3, "", true);
put_1070 = Fn((V _arrowThis1266, int _argc1251, V n_1257, V x_1258, V y_1259, V _a1256, V[] _rest1252) => {
V k_1261 = default;
V r_1263 = default;
V o_1265 = default;
{ V _t1260 = _a1256; if (_t1260.IsUndef) _t1260 = ((V)(1D));
k_1261 = _t1260; }
{ V _t1262 = (_argc1251 > 4 ? _rest1252[0] : V.Undef); if (_t1262.IsUndef) _t1262 = ((V)(0D));
r_1263 = _t1262; }
{ V _t1264 = (_argc1251 > 5 ? _rest1252[1] : V.Undef); if (_t1264.IsUndef) _t1264 = ((V)(1D));
o_1265 = _t1264; }
Set(GetC(n_1257, "style", ref _ic[701]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1258).S("px,").V(y_1259).S("px) translate(-50%,-50%) rotate(").V(r_1263).S("deg) scale(").V(k_1261).S(")").End())));
Set(GetC(n_1257, "style", ref _ic[702]), "opacity", o_1265);
return default;
}, 6, "", true);
foot_1071 = Fn((V _arrowThis1284, int _argc1267, V n_1273, V x_1274, V y_1275, V _a1272, V[] _rest1268) => {
V w_1285 = default;
V sx_1277 = default;
V sy_1279 = default;
V r_1281 = default;
V o_1283 = default;
{ V _t1276 = _a1272; if (_t1276.IsUndef) _t1276 = ((V)(1D));
sx_1277 = _t1276; }
{ V _t1278 = (_argc1267 > 4 ? _rest1268[0] : V.Undef); if (_t1278.IsUndef) _t1278 = ((V)(1D));
sy_1279 = _t1278; }
{ V _t1280 = (_argc1267 > 5 ? _rest1268[1] : V.Undef); if (_t1280.IsUndef) _t1280 = ((V)(0D));
r_1281 = _t1280; }
{ V _t1282 = (_argc1267 > 6 ? _rest1268[2] : V.Undef); if (_t1282.IsUndef) _t1282 = ((V)(1D));
o_1283 = _t1282; }
w_1285 = GetC(n_1273, "_w", ref _ic[703]);
Set(GetC(n_1273, "style", ref _ic[704]), "transform", ((V)(JsStrBuf.Begin().S("translate(").N((ToNum(x_1274) - (ToNum(w_1285) / 2D))).S("px,").N((ToNum(y_1275) - (ToNum(w_1285) * 0.94))).S("px) rotate(").V(r_1281).S("deg) scale(").V(sx_1277).S(",").V(sy_1279).S(")").End())));
Set(GetC(n_1273, "style", ref _ic[705]), "opacity", o_1283);
return default;
}, 7, "", true);
star_1072 = Fn((V _arrowThis1294, int _argc1286, V p_1292, V c_1293, V _a1290, V _a1291, V[] _rest1287) => {
return Call(T_1068, V.Undef, p_1292, ((V)("\u2726")), ((V)(14D)), (c_1293 is var _t1295 && Truthy(_t1295) ? _t1295 : ((V)("#fff"))), ((V)("0 0 6px rgba(255,255,255,0.8)")));
}, 2, "", true);
V_1073 = NewObj(0).V;
Set(V_1073, "a1", Call(T_1068, V.Undef, GetIdx(sc_1067, 0D), ((V)("SQUISH")), ((V)(54D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))));
Set(V_1073, "a2", Call(T_1068, V.Undef, GetIdx(sc_1067, 0D), ((V)("SQUAD")), ((V)(46D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))));
Set(V_1073, "ap", Arr(Call(I_1069, V.Undef, GetIdx(sc_1067, 0D), ((V)("mittens")), ((V)(78D))), Call(I_1069, V.Undef, GetIdx(sc_1067, 0D), ((V)("pip")), ((V)(72D)))));
Set(V_1073, "as", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[706], Fn((V _arrowThis1302, int _argc1296, V _a1298, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
return Call(star_1072, V.Undef, GetIdx(sc_1067, 0D));
}, 0, "", true)));
Set(V_1073, "bc", Call(T_1068, V.Undef, GetIdx(sc_1067, 1D), ((V)("SQUISH THEM!")), ((V)(22D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))));
Set(V_1073, "br", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:100px;height:100px;border-radius:50%;border:3px solid #ffffff;box-sizing:border-box;")), GetIdx(sc_1067, 1D)));
Set(V_1073, "bm", Call(I_1069, V.Undef, GetIdx(sc_1067, 1D), ((V)("mittens")), ((V)(128D))));
Set(V_1073, "bw", Call(T_1068, V.Undef, GetIdx(sc_1067, 1D), ((V)("SQUISH!")), ((V)(28D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))));
Set(V_1073, "bx", Call(T_1068, V.Undef, GetIdx(sc_1067, 1D), ((V)("COMBO x1")), ((V)(18D)), ((V)("#a6f06a")), Call(OUT_94, V.Undef, INK_13, ((V)(2D)))));
Set(V_1073, "cc", Call(T_1068, V.Undef, GetIdx(sc_1067, 2D), ((V)("COLLECT THEM ALL!")), ((V)(21D)), INK_13, Call(OUT_94, V.Undef, ((V)("#ffffff")), ((V)(2.5)))));
Set(V_1073, "ck", InvokeC(Arr(((V)("mochi")), ((V)("boba")), ((V)("kiwi")), ((V)("floof")), ((V)("gumdrop")), ((V)("mallow"))), "map", ref _ic[707], Fn((V _arrowThis1310, int _argc1303, V k_1309, V _a1306, V _a1307, V _a1308, V[] _rest1304) => {
return Call(I_1069, V.Undef, GetIdx(sc_1067, 2D), k_1309, ((V)(58D)));
}, 1, "", true)));
Set(V_1073, "cs", InvokeC(GetC(V_1073, "ck", ref _ic[708]), "map", ref _ic[709], Fn((V _arrowThis1317, int _argc1311, V _a1313, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
return Call(star_1072, V.Undef, GetIdx(sc_1067, 2D), ((V)("#fff8d0")));
}, 0, "", true)));
Set(V_1073, "dc", Call(T_1068, V.Undef, GetIdx(sc_1067, 3D), ((V)("BUILD YOUR SQUAD HOUSE")), ((V)(19D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))));
so_1074 = GetC(art_1062, "sofa", ref _ic[710]);
if (Truthy((so_1074 is var _t1318 && !Truthy(_t1318) ? _t1318 : GetC(so_1074, "src", ref _ic[711])))) {
Set(V_1073, "ds", Call(el_55, V.Undef, ((V)("img")), ((V)("position:absolute;left:0;top:0;transform-origin:50% 100%;filter:drop-shadow(0 5px 5px rgba(0,30,30,0.35));")), GetIdx(sc_1067, 3D)));
Set(GetC(V_1073, "ds", ref _ic[713]), "src", GetC(so_1074, "src", ref _ic[712]));
Set(GetC(V_1073, "ds", ref _ic[714]), "alt", ((V)("")));
}
Set(V_1073, "dk", InvokeC(Arr(((V)("pip")), ((V)("mittens")), ((V)("boba"))), "map", ref _ic[715], Fn((V _arrowThis1326, int _argc1319, V k_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
return Call(I_1069, V.Undef, GetIdx(sc_1067, 3D), k_1325, ((V)(60D)));
}, 1, "", true)));
Set(V_1073, "e1", Call(T_1068, V.Undef, GetIdx(sc_1067, 4D), ((V)("SQUISH SQUAD")), ((V)(38D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))));
Set(V_1073, "e2", Call(T_1068, V.Undef, GetIdx(sc_1067, 4D), ((V)("FREE TO PLAY")), ((V)(13D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(1.5))), ((V)("letter-spacing:2px;"))));
Set(V_1073, "eb", Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:132px;height:36px;border-radius:999px;border:3px solid #ffffff;box-sizing:border-box;background:linear-gradient(#ffe27a,#f5b02a);box-shadow:0 4px 0 ").V(INK_13).S(";display:flex;align-items:center;justify-content:center;font-size:17px;color:").V(INK_13).S(";").End())), GetIdx(sc_1067, 4D), ((V)("PLAY NOW"))));
Set(V_1073, "ek", Arr(Call(I_1069, V.Undef, GetIdx(sc_1067, 4D), ((V)("mittens")), ((V)(88D))), Call(I_1069, V.Undef, GetIdx(sc_1067, 4D), ((V)("boba")), ((V)(84D)))));
Set(V_1073, "es", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[716], Fn((V _arrowThis1333, int _argc1327, V _a1329, V _a1330, V _a1331, V _a1332, V[] _rest1328) => {
return Call(star_1072, V.Undef, GetIdx(sc_1067, 4D));
}, 0, "", true)));
leader_1075 = Call(T_1068, V.Undef, st_1064, ((V)("NOW SHOWING")), ((V)(16D)), ((V)("#ffffff")), ((V)("none")), ((V)("letter-spacing:3px;")));
flash_1076 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#ffffff;opacity:0;")), st_1064);
blk_1077 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#05030a;opacity:0;")), st_1064);
BG_1078 = Arr(((V)("radial-gradient(circle at 50% 45%, #8a4ad8, #2a0f4f 75%)")), ((V)("radial-gradient(circle at 50% 55%, #5a74ee, #1d2a7a 78%)")), ((V)("radial-gradient(circle at 50% 60%, #ffe58a, #f59a2a 80%)")), ((V)("radial-gradient(circle at 50% 60%, #5fe0c8, #0f6a6a 80%)")), ((V)("radial-gradient(circle at 50% 45%, #8a4ad8, #2a0f4f 75%)")));
SPILL_1079 = Arr(((V)("155,92,240")), ((V)("90,116,238")), ((V)("255,207,74")), ((V)("63,208,184")), ((V)("155,92,240")));
press_1080 = Fn((V _arrowThis1342, int _argc1334, V t_1340, V list_1341, V _a1338, V _a1339, V[] _rest1335) => {
V last_1343 = default;
double d_1344 = 0;
V n_1345 = default;
last_1343 = V.Null;
InvokeC(list_1341, "forEach", ref _ic[717], Fn((V _arrowThis1353, int _argc1346, V p_1352, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
if (Ge(t_1340, p_1352)) {
last_1343 = p_1352;
}
return default;
}, 1, "", true));
if (SEq(last_1343, V.Null)) {
return NewObj(3).Put("sq", ((V)(0D))).Put("n", ((V)(0D))).Put("d", ((V)(99D))).V;
}
d_1344 = (ToNum(t_1340) - ToNum(last_1343));
n_1345 = GetC(InvokeC(list_1341, "filter", ref _ic[718], Fn((V _arrowThis1361, int _argc1354, V p_1360, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
return (Ge(t_1340, p_1360) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[719]);
return NewObj(3).Put("sq", ((V)(((d_1344 < 0.08) ? (d_1344 / 0.08) : ((d_1344 < 0.15) ? 1D : Max(0D, (FdLibm.Cos(((d_1344 - 0.15) * 14D)) * FdLibm.Exp(((-(d_1344 - 0.15)) * 7D))))))))).Put("n", n_1345).Put("d", ((V)(d_1344))).V;
return default;
}, 2, "", true);
return NewObj(3).Put("root", root_1063).Put("st", st_1064).Put("upd", upd_1081).V;
return default;
}, 1, "mkVideo", false);
loop_98 = Fn((V _self1362, int _argc1363, V _a1365, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
if (_self1362.IsNullish) _self1362 = GlobalV;
if (Truthy(RAF_96)) {
return default;
}
RAF_96 = Call(G("requestAnimationFrame"), V.Undef, frame_101);
TO_97 = Call(G("setTimeout"), V.Undef, frame_101, ((V)(60D)));
return default;
}, 0, "loop", false);
spawn_99 = Fn((V _self1369, int _argc1370, V fx_1376, V tgt_1377, V n_1378, V _a1375, V[] _rest1371) => {
V a_1379 = default;
V b_1380 = default;
double cx_1381 = 0;
double cy_1382 = 0;
double w_1383 = 0;
V c_1384 = default;
V r_1385 = default;
double sz_1386 = 0;
double dx_1387 = 0;
V s_1388 = default;
if (_self1369.IsNullish) _self1369 = GlobalV;
if ((!(Truthy(fx_1376)) || !(Truthy(GetC(fx_1376, "isConnected", ref _ic[720]))))) {
return default;
}
a_1379 = InvokeC(tgt_1377, "getBoundingClientRect", ref _ic[721]);
b_1380 = InvokeC(fx_1376, "getBoundingClientRect", ref _ic[722]);
if (!(Truthy(GetC(a_1379, "width", ref _ic[723])))) {
return default;
}
cx_1381 = ((ToNum(GetC(a_1379, "left", ref _ic[724])) - ToNum(GetC(b_1380, "left", ref _ic[725]))) + (ToNum(GetC(a_1379, "width", ref _ic[726])) / 2D));
cy_1382 = ((ToNum(GetC(a_1379, "top", ref _ic[727])) - ToNum(GetC(b_1380, "top", ref _ic[728]))) + (ToNum(GetC(a_1379, "height", ref _ic[729])) * 0.45));
w_1383 = Max(24D, (ToNum(GetC(a_1379, "width", ref _ic[730])) * 0.7));
c_1384 = GetIdx(NC_15, (ToNum(n_1378) % ToNum(GetC(NC_15, "length", ref _ic[731]))));
r_1385 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((cx_1381 - (w_1383 / 2D))).S("px;top:").N((cy_1382 - (w_1383 / 2D))).S("px;width:").N(w_1383).S("px;height:").N(w_1383).S("px;border-radius:50%;border:2.5px solid ").V(c_1384).S(";box-sizing:border-box;pointer-events:none;").End())), fx_1376);
Set(InvokeC(r_1385, "animate", ref _ic[733], Arr(NewObj(2).Put("transform", ((V)("scale(0.35)"))).Put("opacity", ((V)(0.9))).V, NewObj(2).Put("transform", ((V)("scale(1.7)"))).Put("opacity", ((V)(0D))).V), NewObj(2).Put("duration", ((V)(620D))).Put("easing", ((V)("ease-out"))).V), "onfinish", Fn((V _arrowThis1395, int _argc1389, V _a1391, V _a1392, V _a1393, V _a1394, V[] _rest1390) => {
return InvokeC(r_1385, "remove", ref _ic[732]);
}, 0, "", true));
sz_1386 = Max(15D, Min(34D, (ToNum(GetC(a_1379, "width", ref _ic[734])) * 0.3)));
dx_1387 = ((NumTruthy((ToNum(n_1378) % 2D)) ? 1D : (-1D)) * ((ToNum(GetC(a_1379, "width", ref _ic[735])) * 0.35) + (ToNum(InvokeC(G("Math"), "random", ref _ic[736])) * 10D)));
s_1388 = Call(el_55, V.Undef, ((V)("span")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((cx_1381 - (sz_1386 / 3D))).S("px;top:").N((((ToNum(GetC(a_1379, "top", ref _ic[737])) - ToNum(GetC(b_1380, "top", ref _ic[738]))) + (ToNum(GetC(a_1379, "height", ref _ic[739])) * 0.2)) - (sz_1386 / 2D))).S("px;font-family:'Fredoka',sans-serif;font-weight:700;font-size:").N(sz_1386).S("px;line-height:1;color:").V(c_1384).S(";text-shadow:0 2px 0 ").V(INK_13).S(";pointer-events:none;").End())), fx_1376, GetIdx(NOTE_14, (ToNum(n_1378) % 3D)));
Set(InvokeC(s_1388, "animate", ref _ic[743], Arr(NewObj(2).Put("transform", ((V)("translate(0,0) rotate(0deg) scale(0.6)"))).Put("opacity", ((V)(0D))).V, NewObj(3).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N((dx_1387 * 0.4)).S("px,").N(((-ToNum(GetC(a_1379, "height", ref _ic[741]))) * 0.35)).S("px) rotate(").N(((dx_1387 > 0D) ? 10D : (-10D))).S("deg) scale(1.1)").End()))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.25))).V, NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N(dx_1387).S("px,").N((((-ToNum(GetC(a_1379, "height", ref _ic[742]))) * 0.95) - 20D)).S("px) rotate(").N(((dx_1387 > 0D) ? (-12D) : 12D)).S("deg) scale(0.9)").End()))).Put("opacity", ((V)(0D))).V), NewObj(2).Put("duration", ((V)(1300D))).Put("easing", ((V)("ease-out"))).V), "onfinish", Fn((V _arrowThis1402, int _argc1396, V _a1398, V _a1399, V _a1400, V _a1401, V[] _rest1397) => {
return InvokeC(s_1388, "remove", ref _ic[740]);
}, 0, "", true));
return default;
}, 3, "spawn", false);
bounce_100 = Fn((V _self1403, int _argc1404, V tgt_1410, V fx_1411, V ph_1412, V n_1413, V[] _rest1405) => {
double hop_1416 = 0;
double sq_1417 = 0;
double big_1418 = 0;
V H_1419 = default;
double jx_1420 = 0;
double jy_1421 = 0;
double ty_1422 = 0;
double sx_1423 = 0;
double sy_1424 = 0;
double rot_1425 = 0;
V now_1414 = default;
V amp_1415 = default;
if (_self1403.IsNullish) _self1403 = GlobalV;
now_1414 = (_argc1404 > 4 ? _rest1405[0] : V.Undef);
amp_1415 = (_argc1404 > 5 ? _rest1405[1] : V.Undef);
hop_1416 = FdLibm.Sin((System.Math.PI * ToNum(ph_1412)));
sq_1417 = FdLibm.Exp(((-ToNum(ph_1412)) * 9D));
big_1418 = (((ToNum(n_1413) % 4D) == 0D) ? 1.6 : 1D);
H_1419 = (GetC(tgt_1410, "offsetHeight", ref _ic[744]) is var _t1426 && Truthy(_t1426) ? _t1426 : ((V)(60D)));
jx_1420 = (((FdLibm.Sin((ToNum(now_1414) * 0.11)) * 1.5) * ToNum(amp_1415)) * (0.35 + sq_1417));
jy_1421 = (((FdLibm.Cos((ToNum(now_1414) * 0.137)) * 0.9) * ToNum(amp_1415)) * (0.35 + sq_1417));
ty_1422 = (((((-hop_1416) * ToNum(H_1419)) * 0.1) * big_1418) * ToNum(amp_1415));
sx_1423 = ((1D + ((0.14 * sq_1417) * ToNum(amp_1415))) - (0.04 * hop_1416));
sy_1424 = ((1D - ((0.14 * sq_1417) * ToNum(amp_1415))) + ((0.06 * hop_1416) * ToNum(amp_1415)));
rot_1425 = (((((NumTruthy((ToNum(n_1413) % 2D)) ? 1D : (-1D)) * 3D) * hop_1416) * ToNum(amp_1415)) * big_1418);
Set(GetC(tgt_1410, "style", ref _ic[745]), "transformOrigin", ((V)("50% 100%")));
Set(GetC(tgt_1410, "style", ref _ic[751]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(jx_1420)), "toFixed", ref _ic[746], ((V)(2D)))).S("px,").V(InvokeC(((V)((ty_1422 + jy_1421))), "toFixed", ref _ic[747], ((V)(2D)))).S("px) rotate(").V(InvokeC(((V)(rot_1425)), "toFixed", ref _ic[748], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)(sx_1423)), "toFixed", ref _ic[749], ((V)(3D)))).S(",").V(InvokeC(((V)(sy_1424)), "toFixed", ref _ic[750], ((V)(3D)))).S(")").End())));
if (!SEq(GetC(tgt_1410, "_mnB", ref _ic[752]), n_1413)) {
Set(tgt_1410, "_mnB", n_1413);
Call(spawn_99, V.Undef, fx_1411, tgt_1410, n_1413);
}
return default;
}, 6, "bounce", false);
frame_101 = Fn((V _self1427, int _argc1428, V _a1430, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
V now_1434 = default;
V beat_1435 = default;
V list_1436 = default;
V dead_1437 = default;
if (_self1427.IsNullish) _self1427 = GlobalV;
Call(G("cancelAnimationFrame"), V.Undef, RAF_96);
Call(G("clearTimeout"), V.Undef, TO_97);
RAF_96 = ((V)(0D));
now_1434 = InvokeC(G("performance"), "now", ref _ic[753]);
beat_1435 = V.Null;
if (Truthy(SH_50)) {
double dt_1438 = 0;
dt_1438 = Min(0.25, Max(0D, ((ToNum(now_1434) - ToNum(GetC(SH_50, "last", ref _ic[754]))) / 1000D)));
Set(SH_50, "last", now_1434);
if (!(Truthy(GetC(SH_50, "pause", ref _ic[755])))) {
OpSet(SH_50, "age", 0, ((V)(dt_1438)));
if (!(Truthy(GetC(SH_50, "done", ref _ic[756])))) {
V m0_1439 = default;
m0_1439 = GetC(SH_50, "mt", ref _ic[757]);
OpSet(SH_50, "mt", 0, ((V)(dt_1438)));
if (Ge(GetC(SH_50, "mt", ref _ic[758]), GetC(GetC(SH_50, "mv", ref _ic[759]), "dur", ref _ic[760]))) {
Set(SH_50, "mt", GetC(GetC(SH_50, "mv", ref _ic[761]), "dur", ref _ic[762]));
Set(SH_50, "done", (true ? V.True : V.False));
}
Call(cues_85, V.Undef, m0_1439, GetC(SH_50, "mt", ref _ic[763]));
if (!SEqN(GetC(SH_50, "sv", ref _ic[765]), System.Math.Floor(ToNum(GetC(SH_50, "mt", ref _ic[764]))))) {
Set(SH_50, "sv", ((V)(System.Math.Floor(ToNum(GetC(SH_50, "mt", ref _ic[766]))))));
Call(savePos_81, V.Undef, SH_50);
}
} else {
OpSet(SH_50, "endA", 0, ((V)(dt_1438)));
}
if ((GtN(GetC(SH_50, "msgT", ref _ic[767]), 0D) && GtN(GetC(SH_50, "mt", ref _ic[768]), 0D))) {
OpSet(SH_50, "msgT", 1, ((V)(dt_1438)));
}
}
if (Truthy((GetC(SH_50, "done", ref _ic[769]) is var _t1440 && !Truthy(_t1440) ? _t1440 : (GtN(GetC(SH_50, "endA", ref _ic[770]), (UP_11 + 0.6)) ? V.True : V.False)))) {
Call(stopShow_88, V.Undef);
}
}
if (Truthy((((SH_50 is var _t1441 && !Truthy(_t1441) ? _t1441 : (!(Truthy(GetC(SH_50, "pause", ref _ic[771]))) ? V.True : V.False)) is var _t1442 && !Truthy(_t1442) ? _t1442 : (!(Truthy(GetC(SH_50, "done", ref _ic[772]))) ? V.True : V.False)) is var _t1443 && !Truthy(_t1443) ? _t1443 : (GeN(GetC(SH_50, "mt", ref _ic[773]), 0D) ? V.True : V.False)))) {
if (Truthy(GetC(GetC(SH_50, "mv", ref _ic[774]), "ad", ref _ic[775]))) {
double b_1444 = 0;
b_1444 = (ToNum(GetC(SH_50, "mt", ref _ic[776])) / BEAT_8);
beat_1435 = NewObj(3).Put("n", ((V)(System.Math.Floor(b_1444)))).Put("ph", ((V)((b_1444 - System.Math.Floor(b_1444))))).Put("amp", ((V)((LtN(GetC(SH_50, "mt", ref _ic[777]), 2D) ? 0.55 : 1D)))).V;
} else {
if (Truthy(GetC(GetC(SH_50, "mv", ref _ic[778]), "beat", ref _ic[779]))) {
beat_1435 = InvokeC(GetC(SH_50, "mv", ref _ic[781]), "beat", ref _ic[782], GetC(SH_50, "mt", ref _ic[780]));
}
}
} else {
if (Truthy(((!(Truthy(SH_50)) ? V.True : V.False) is var _t1445 && !Truthy(_t1445) ? _t1445 : GetC(J_40, "on", ref _ic[783])))) {
double b_1446 = 0;
b_1446 = Max(0D, ((ToNum(now_1434) - ToNum(GetC(J_40, "p0", ref _ic[784]))) / 500D));
beat_1435 = NewObj(3).Put("n", ((V)(System.Math.Floor(b_1446)))).Put("ph", ((V)((b_1446 - System.Math.Floor(b_1446))))).Put("amp", ((V)(1D))).V;
}
}
if (Truthy(((((SH_50 is var _t1447 && !Truthy(_t1447) ? _t1447 : (!(Truthy(GetC(SH_50, "pause", ref _ic[785]))) ? V.True : V.False)) is var _t1448 && !Truthy(_t1448) ? _t1448 : (!(Truthy(GetC(GetC(SH_50, "mv", ref _ic[786]), "ad", ref _ic[787]))) ? V.True : V.False)) is var _t1449 && !Truthy(_t1449) ? _t1449 : GetC(SH_50, "bus", ref _ic[788])) is var _t1450 && !Truthy(_t1450) ? _t1450 : GetC(A_20, "ctx", ref _ic[789])))) {
Call(sched_84, V.Undef, SH_50);
}
list_1436 = Arr();
dead_1437 = Arr();
InvokeC(K_39, "forEach", ref _ic[795], Fn((V _arrowThis1459, int _argc1451, V g_1457, V key_1458, V _a1455, V _a1456, V[] _rest1452) => {
V o_1460 = default;
o_1460 = Call(g_1457, V.Undef);
if (((!(Truthy(o_1460)) || !(Truthy(GetC(o_1460, "el", ref _ic[790])))) || !(Truthy(GetC(GetC(o_1460, "el", ref _ic[791]), "isConnected", ref _ic[792]))))) {
InvokeC(dead_1437, "push", ref _ic[793], key_1458);
} else {
InvokeC(list_1436, "push", ref _ic[794], o_1460);
}
return default;
}, 2, "", true));
InvokeC(dead_1437, "forEach", ref _ic[796], Fn((V _arrowThis1468, int _argc1461, V k_1467, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
return Call(stop_45, V.Undef, k_1467);
}, 1, "", true));
if (Truthy((SH_50 is var _t1469 && !Truthy(_t1469) ? _t1469 : RM_48))) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _ic[801], ((V)("[data-kind=\"spk\"]"))), "forEach", ref _ic[802], Fn((V _arrowThis1477, int _argc1470, V n_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
V t_1478 = default;
t_1478 = GetC(n_1476, "firstElementChild", ref _ic[797]);
if (Truthy((t_1478 is var _t1487 && !Truthy(_t1487) ? _t1487 : (!(Truthy(InvokeC(list_1436, "some", ref _ic[799], Fn((V _arrowThis1486, int _argc1479, V o_1485, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
return (SEq(GetC(o_1485, "el", ref _ic[798]), t_1478) ? V.True : V.False);
}, 1, "", true)))) ? V.True : V.False)))) {
InvokeC(list_1436, "push", ref _ic[800], NewObj(2).Put("el", t_1478).Put("fx", L_47).V);
}
return default;
}, 1, "", true));
}
InvokeC(list_1436, "forEach", ref _ic[809], Fn((V _arrowThis1495, int _argc1488, V o_1494, V _a1491, V _a1492, V _a1493, V[] _rest1489) => {
if (Truthy(beat_1435)) {
Call(bounce_100, V.Undef, GetC(o_1494, "el", ref _ic[803]), GetC(o_1494, "fx", ref _ic[804]), GetC(beat_1435, "ph", ref _ic[805]), GetC(beat_1435, "n", ref _ic[806]), now_1434, GetC(beat_1435, "amp", ref _ic[807]));
} else {
Call(resetEl_43, V.Undef, GetC(o_1494, "el", ref _ic[808]));
}
return default;
}, 1, "", true));
if (Truthy(((SH_50 is var _t1496 && !Truthy(_t1496) ? _t1496 : RM_48) is var _t1497 && !Truthy(_t1497) ? _t1497 : beat_1435))) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _ic[817], ((V)("[data-kind=\"crew\"]"))), "forEach", ref _ic[818], Fn((V _arrowThis1506, int _argc1498, V n_1504, V i_1505, V _a1502, V _a1503, V[] _rest1499) => {
V t_1507 = default;
double h_1508 = 0;
V H_1509 = default;
t_1507 = GetC(n_1504, "firstElementChild", ref _ic[810]);
if (!(Truthy(t_1507))) {
return default;
}
h_1508 = (NumTruthy((ToNum(Add(GetC(beat_1435, "n", ref _ic[812]), i_1505)) % 2D)) ? 0D : FdLibm.Sin((System.Math.PI * ToNum(GetC(beat_1435, "ph", ref _ic[811])))));
H_1509 = (GetC(t_1507, "offsetHeight", ref _ic[813]) is var _t1510 && Truthy(_t1510) ? _t1510 : ((V)(40D)));
Set(GetC(t_1507, "style", ref _ic[814]), "transformOrigin", ((V)("50% 90%")));
Set(GetC(t_1507, "style", ref _ic[816]), "transform", ((V)(JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)((((-h_1508) * ToNum(H_1509)) * 0.08))), "toFixed", ref _ic[815], ((V)(2D)))).S("px) scale(").N((1D + (0.04 * h_1508))).S(",").N((1D - (0.03 * h_1508))).S(")").End())));
return default;
}, 2, "", true));
}
if (Truthy(((TH_46 is var _t1511 && !Truthy(_t1511) ? _t1511 : L_47) is var _t1512 && !Truthy(_t1512) ? _t1512 : GetC(L_47, "_mn", ref _ic[819])))) {
V N_1513 = default;
V sc_1514 = default;
V q_1515 = default;
V cen_1516 = default;
V pl_1517 = default;
N_1513 = GetC(L_47, "_mn", ref _ic[820]);
sc_1514 = GetC(TH_46, "screen", ref _ic[821]);
q_1515 = (Truthy(sc_1514) ? Call(quad_66, V.Undef, sc_1514) : V.Null);
cen_1516 = (Truthy(q_1515) ? Arr(((V)((ToNum(Add(GetIdx(GetIdx(q_1515, 0D), 0D), GetIdx(GetIdx(q_1515, 2D), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetIdx(q_1515, 0D), 1D), GetIdx(GetIdx(q_1515, 2D), 1D))) / 2D)))) : V.Null);
pl_1517 = (Truthy(GetC(TH_46, "player", ref _ic[823])) ? Call(centerOf_65, V.Undef, GetC(TH_46, "player", ref _ic[822]), ((V)(0.35))) : V.Null);
if (Truthy((((GetC(TH_46, "synced", ref _ic[824]) is var _t1518 && !Truthy(_t1518) ? _t1518 : (!SEq(GetC(TH_46, "edit", ref _ic[825]), (false ? V.True : V.False)) ? V.True : V.False)) is var _t1519 && !Truthy(_t1519) ? _t1519 : (!(Truthy(SH_50)) ? V.True : V.False)) is var _t1520 && !Truthy(_t1520) ? _t1520 : cen_1516))) {
V pts_1521 = default;
double pu_1522 = 0;
V off_1523 = default;
JsStrBuf s_1524 = null;
pts_1521 = InvokeC(Arr(cen_1516), "concat", ref _ic[829], InvokeC(InvokeC((GetC(TH_46, "spk", ref _ic[826]) is var _t1533 && Truthy(_t1533) ? _t1533 : Arr()), "map", ref _ic[827], FnTup((V _arrowThis1532, int _argc1525, V u_1531, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
return CallT(centerOf_65, V.Undef, u_1531, ((V)(0.4)));
}, 1, "", true)), "filter", ref _ic[828], G("Boolean")));
pu_1522 = FdLibm.Exp(((-((ToNum(now_1434) / 500D) % 1D)) * 4D));
off_1523 = InvokeC(((V)(((-ToNum(now_1434)) * 0.03))), "toFixed", ref _ic[830], ((V)(1D)));
s_1524 = new JsStrBuf("");
if (Truthy(pl_1517)) {
InvokeC(pts_1521, "forEach", ref _ic[835], Fn((V _arrowThis1541, int _argc1534, V p_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
s_1524.S("<line x1=\"").V(InvokeC(GetIdx(pl_1517, 0D), "toFixed", ref _ic[831], ((V)(1D)))).S("\" y1=\"").V(InvokeC(GetIdx(pl_1517, 1D), "toFixed", ref _ic[832], ((V)(1D)))).S("\" x2=\"").V(InvokeC(GetIdx(p_1540, 0D), "toFixed", ref _ic[833], ((V)(1D)))).S("\" y2=\"").V(InvokeC(GetIdx(p_1540, 1D), "toFixed", ref _ic[834], ((V)(1D)))).S("\" stroke=\"#6fe39a\" stroke-width=\"2\" stroke-dasharray=\"5 6\" stroke-dashoffset=\"").V(off_1523).S("\" stroke-linecap=\"round\" opacity=\"0.75\"></line>");
return default;
}, 1, "", true));
}
InvokeC(InvokeC((Truthy(pl_1517) ? Arr(pl_1517) : Arr()), "concat", ref _ic[842], pts_1521), "forEach", ref _ic[843], Fn((V _arrowThis1549, int _argc1542, V p_1548, V _a1545, V _a1546, V _a1547, V[] _rest1543) => {
s_1524.S("<circle cx=\"").V(InvokeC(GetIdx(p_1548, 0D), "toFixed", ref _ic[836], ((V)(1D)))).S("\" cy=\"").V(InvokeC(GetIdx(p_1548, 1D), "toFixed", ref _ic[837], ((V)(1D)))).S("\" r=\"").V(InvokeC(((V)((6D + (6D * pu_1522)))), "toFixed", ref _ic[838], ((V)(1D)))).S("\" fill=\"#6fe39a\" opacity=\"").V(InvokeC(((V)((0.25 * pu_1522))), "toFixed", ref _ic[839], ((V)(2D)))).S("\"></circle><circle cx=\"").V(InvokeC(GetIdx(p_1548, 0D), "toFixed", ref _ic[840], ((V)(1D)))).S("\" cy=\"").V(InvokeC(GetIdx(p_1548, 1D), "toFixed", ref _ic[841], ((V)(1D)))).S("\" r=\"3.5\" fill=\"#6fe39a\" stroke=\"#1e4a2a\" stroke-width=\"1.5\"></circle>");
return default;
}, 1, "", true));
Set(GetC(N_1513, "links", ref _ic[844]), "innerHTML", ((V)(s_1524.Str)));
} else {
Set(GetC(N_1513, "links", ref _ic[845]), "innerHTML", ((V)("")));
}
Call(uiUpd_92, V.Undef);
if (Truthy((SH_50 is var _t1550 && !Truthy(_t1550) ? _t1550 : q_1515))) {
V dOp_1551 = default;
V v_1552 = default;
V m_1553 = default;
double s_1554 = 0;
double fin_1555 = 0;
V fe_1556 = default;
V o_1557 = default;
V on_1558 = default;
double R_1559 = 0;
dOp_1551 = (Truthy(GetC(SH_50, "done", ref _ic[849])) ? ((V)((1D - ToNum(Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "endA", ref _ic[846])) / UP_11)))))))) : InvokeC(E_18, "out", ref _ic[848], Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "age", ref _ic[847])) / DIM_9))))));
v_1552 = GetC(SH_50, "vid", ref _ic[850]);
m_1553 = GetC(sc_1514, "m", ref _ic[851]);
s_1554 = Max((ToNum(GetC(sc_1514, "w", ref _ic[852])) / 320D), (ToNum(GetC(sc_1514, "h", ref _ic[853])) / 180D));
fin_1555 = (Truthy(GetC(SH_50, "done", ref _ic[855])) ? (1D - ToNum(Call(cl_17, V.Undef, ((V)(((ToNum(GetC(SH_50, "endA", ref _ic[854])) - 0.5) / 0.6)))))) : 1D);
fe_1556 = Call(fzStep_63, V.Undef, N_1513, now_1434);
if (LeN(fe_1556, 0D)) {
Set(GetC(GetC(v_1552, "root", ref _ic[857]), "style", ref _ic[858]), "width", ((V)(JsStrBuf.Begin().V(GetC(sc_1514, "w", ref _ic[856])).S("px").End())));
Set(GetC(GetC(v_1552, "root", ref _ic[860]), "style", ref _ic[861]), "height", ((V)(JsStrBuf.Begin().V(GetC(sc_1514, "h", ref _ic[859])).S("px").End())));
Set(GetC(GetC(v_1552, "root", ref _ic[865]), "style", ref _ic[866]), "transform", ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(m_1553, "map", ref _ic[863], Fn((V _arrowThis1567, int _argc1560, V x_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
return InvokeC(x_1566, "toFixed", ref _ic[862], ((V)(4D)));
}, 1, "", true)), "join", ref _ic[864], ((V)(",")))).S(")").End())));
Set(GetC(GetC(v_1552, "st", ref _ic[872]), "style", ref _ic[873]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(((ToNum(GetC(sc_1514, "w", ref _ic[867])) - (320D * s_1554)) / 2D))), "toFixed", ref _ic[868], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(sc_1514, "h", ref _ic[869])) - (180D * s_1554)) / 2D))), "toFixed", ref _ic[870], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(s_1554)), "toFixed", ref _ic[871], ((V)(4D)))).S(")").End())));
} else {
V m0_1568 = default;
V LR_1569 = default;
double kk_1570 = 0;
V mm_1571 = default;
V W_1572 = default;
V Hh_1573 = default;
V sx_1574 = default;
V sy_1575 = default;
V Wt_1576 = default;
V Ht_1577 = default;
double tx_1578 = 0;
double ty_1579 = 0;
double s1_1580 = 0;
V lp_1581 = default;
m0_1568 = ((((ToNum(GetIdx(m_1553, 0D)) * ToNum(GetIdx(m_1553, 3D))) - (ToNum(GetIdx(m_1553, 1D)) * ToNum(GetIdx(m_1553, 2D)))) < 0D) ? Arr(((V)((-ToNum(GetIdx(m_1553, 0D))))), ((V)((-ToNum(GetIdx(m_1553, 1D))))), GetIdx(m_1553, 2D), GetIdx(m_1553, 3D), Add(GetIdx(m_1553, 4D), ((V)((ToNum(GetIdx(m_1553, 0D)) * ToNum(GetC(sc_1514, "w", ref _ic[874])))))), Add(GetIdx(m_1553, 5D), ((V)((ToNum(GetIdx(m_1553, 1D)) * ToNum(GetC(sc_1514, "w", ref _ic[875]))))))) : m_1553);
LR_1569 = InvokeC(L_47, "getBoundingClientRect", ref _ic[876]);
kk_1570 = (ToNum(GetC(LR_1569, "width", ref _ic[877])) / ToNum(((GetC(L_47, "offsetWidth", ref _ic[878]) is var _t1582 && Truthy(_t1582) ? _t1582 : GetC(LR_1569, "width", ref _ic[879])) is var _t1583 && Truthy(_t1583) ? _t1583 : ((V)(1D)))));
mm_1571 = Arr(((V)((ToNum(GetIdx(m0_1568, 0D)) * kk_1570))), ((V)((ToNum(GetIdx(m0_1568, 1D)) * kk_1570))), ((V)((ToNum(GetIdx(m0_1568, 2D)) * kk_1570))), ((V)((ToNum(GetIdx(m0_1568, 3D)) * kk_1570))), Add(GetC(LR_1569, "left", ref _ic[880]), ((V)((ToNum(GetIdx(m0_1568, 4D)) * kk_1570)))), Add(GetC(LR_1569, "top", ref _ic[881]), ((V)((ToNum(GetIdx(m0_1568, 5D)) * kk_1570)))));
W_1572 = (GetC(G("window"), "innerWidth", ref _ic[882]) is var _t1584 && Truthy(_t1584) ? _t1584 : ((V)(852D)));
Hh_1573 = (GetC(G("window"), "innerHeight", ref _ic[883]) is var _t1585 && Truthy(_t1585) ? _t1585 : ((V)(393D)));
sx_1574 = (((V)(Hypot(ToNum(GetIdx(mm_1571, 0D)), ToNum(GetIdx(mm_1571, 1D))))) is var _t1586 && Truthy(_t1586) ? _t1586 : ((V)(1D)));
sy_1575 = (((V)(Hypot(ToNum(GetIdx(mm_1571, 2D)), ToNum(GetIdx(mm_1571, 3D))))) is var _t1587 && Truthy(_t1587) ? _t1587 : ((V)(1D)));
Wt_1576 = ((V)(((ToNum(Hh_1573) * 16D) / 9D)));
Ht_1577 = Hh_1573;
if (Gt(Wt_1576, W_1572)) {
Wt_1576 = W_1572;
Ht_1577 = ((V)(((ToNum(W_1572) * 9D) / 16D)));
}
tx_1578 = ((ToNum(W_1572) - ToNum(Wt_1576)) / 2D);
ty_1579 = ((ToNum(Hh_1573) - ToNum(Ht_1577)) / 2D);
s1_1580 = Min((ToNum(Wt_1576) / 320D), (ToNum(Ht_1577) / 180D));
lp_1581 = Fn((V _arrowThis1596, int _argc1588, V a_1594, V b_1595, V _a1592, V _a1593, V[] _rest1589) => {
return Add(a_1594, ((V)(((ToNum(b_1595) - ToNum(a_1594)) * ToNum(fe_1556)))));
}, 2, "", true);
Set(FZ_52, "box", Arr(((V)(tx_1578)), ((V)(ty_1579)), Wt_1576, Ht_1577));
Set(GetC(GetC(v_1552, "root", ref _ic[886]), "style", ref _ic[887]), "width", ((V)(JsStrBuf.Begin().V(InvokeC(Call(lp_1581, V.Undef, ((V)((ToNum(GetC(sc_1514, "w", ref _ic[884])) * ToNum(sx_1574)))), Wt_1576), "toFixed", ref _ic[885], ((V)(2D)))).S("px").End())));
Set(GetC(GetC(v_1552, "root", ref _ic[890]), "style", ref _ic[891]), "height", ((V)(JsStrBuf.Begin().V(InvokeC(Call(lp_1581, V.Undef, ((V)((ToNum(GetC(sc_1514, "h", ref _ic[888])) * ToNum(sy_1575)))), Ht_1577), "toFixed", ref _ic[889], ((V)(2D)))).S("px").End())));
Set(GetC(GetC(v_1552, "root", ref _ic[895]), "style", ref _ic[896]), "transform", ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(Call(lp_1581, V.Undef, ((V)((ToNum(GetIdx(mm_1571, 0D)) / ToNum(sx_1574)))), ((V)(1D))), Call(lp_1581, V.Undef, ((V)((ToNum(GetIdx(mm_1571, 1D)) / ToNum(sx_1574)))), ((V)(0D))), Call(lp_1581, V.Undef, ((V)((ToNum(GetIdx(mm_1571, 2D)) / ToNum(sy_1575)))), ((V)(0D))), Call(lp_1581, V.Undef, ((V)((ToNum(GetIdx(mm_1571, 3D)) / ToNum(sy_1575)))), ((V)(1D))), Call(lp_1581, V.Undef, GetIdx(mm_1571, 4D), ((V)(tx_1578))), Call(lp_1581, V.Undef, GetIdx(mm_1571, 5D), ((V)(ty_1579)))), "map", ref _ic[893], Fn((V _arrowThis1604, int _argc1597, V x_1603, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
return InvokeC(x_1603, "toFixed", ref _ic[892], ((V)(4D)));
}, 1, "", true)), "join", ref _ic[894], ((V)(",")))).S(")").End())));
Set(GetC(GetC(v_1552, "st", ref _ic[903]), "style", ref _ic[904]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(Call(lp_1581, V.Undef, ((V)((((ToNum(GetC(sc_1514, "w", ref _ic[897])) - (320D * s_1554)) / 2D) * ToNum(sx_1574)))), ((V)(((ToNum(Wt_1576) - (320D * s1_1580)) / 2D)))), "toFixed", ref _ic[898], ((V)(2D)))).S("px,").V(InvokeC(Call(lp_1581, V.Undef, ((V)((((ToNum(GetC(sc_1514, "h", ref _ic[899])) - (180D * s_1554)) / 2D) * ToNum(sy_1575)))), ((V)(((ToNum(Ht_1577) - (180D * s1_1580)) / 2D)))), "toFixed", ref _ic[900], ((V)(2D)))).S("px) scale(").V(InvokeC(Call(lp_1581, V.Undef, ((V)((s_1554 * ToNum(sx_1574)))), ((V)(s1_1580))), "toFixed", ref _ic[901], ((V)(4D)))).S(",").V(InvokeC(Call(lp_1581, V.Undef, ((V)((s_1554 * ToNum(sy_1575)))), ((V)(s1_1580))), "toFixed", ref _ic[902], ((V)(4D)))).S(")").End())));
}
o_1557 = InvokeC(v_1552, "upd", ref _ic[906], GetC(SH_50, "mt", ref _ic[905]));
on_1558 = Call(cl_17, V.Undef, ((V)((((ToNum(GetC(SH_50, "age", ref _ic[907])) - DIM_9) + 0.6) / 0.6))));
Set(GetC(GetC(v_1552, "root", ref _ic[909]), "style", ref _ic[910]), "opacity", InvokeC(((V)((ToNum(on_1558) * fin_1555))), "toFixed", ref _ic[908], ((V)(3D))));
Set(GetC(GetC(v_1552, "root", ref _ic[920]), "style", ref _ic[921]), "boxShadow", ((V)((GtN(fe_1556, 0D) ? JsStrBuf.Begin().S("0 0 ").V(InvokeC(((V)((50D * ToNum(fe_1556)))), "toFixed", ref _ic[911], ((V)(1D)))).S("px ").V(InvokeC(((V)((8D * ToNum(fe_1556)))), "toFixed", ref _ic[912], ((V)(1D)))).S("px rgba(").V(GetC(o_1557, "rgb", ref _ic[913])).S(",").V(InvokeC(((V)((((0.4 * ToNum(GetC(o_1557, "lit", ref _ic[914]))) * ToNum(on_1558)) * Min(1D, ToNum(fe_1556))))), "toFixed", ref _ic[915], ((V)(2D)))).S(")").End() : JsStrBuf.Begin().S("0 0 ").V(InvokeC(((V)((8D / Max(0.3, System.Math.Abs(ToNum(GetIdx(m_1553, 0D))))))), "toFixed", ref _ic[916], ((V)(1D)))).S("px 2px rgba(").V(GetC(o_1557, "rgb", ref _ic[917])).S(",").V(InvokeC(((V)(((0.7 * ToNum(GetC(o_1557, "lit", ref _ic[918]))) * ToNum(on_1558)))), "toFixed", ref _ic[919], ((V)(2D)))).S(")").End()))));
{
V fbOn_1605 = default;
V b_1606 = default;
V bo_1607 = default;
fbOn_1605 = (false ? V.True : V.False);
b_1606 = GetC(N_1513, "fb", ref _ic[922]);
if (Truthy(fbOn_1605)) {
V a_1608 = default;
Tup d1_1609 = default;
Tup d2_1610 = default;
V l1_1611 = default;
V l2_1612 = default;
double i1_1613 = 0;
double i2_1614 = 0;
a_1608 = GetIdx(q_1515, 1D);
d1_1609 = new Tup(((V)((ToNum(GetIdx(GetIdx(q_1515, 0D), 0D)) - ToNum(GetIdx(a_1608, 0D))))), ((V)((ToNum(GetIdx(GetIdx(q_1515, 0D), 1D)) - ToNum(GetIdx(a_1608, 1D))))));
d2_1610 = new Tup(((V)((ToNum(GetIdx(GetIdx(q_1515, 2D), 0D)) - ToNum(GetIdx(a_1608, 0D))))), ((V)((ToNum(GetIdx(GetIdx(q_1515, 2D), 1D)) - ToNum(GetIdx(a_1608, 1D))))));
l1_1611 = (((V)(Hypot(ToNum(d1_1609.Get(0)), ToNum(d1_1609.Get(1))))) is var _t1615 && Truthy(_t1615) ? _t1615 : ((V)(1D)));
l2_1612 = (((V)(Hypot(ToNum(d2_1610.Get(0)), ToNum(d2_1610.Get(1))))) is var _t1616 && Truthy(_t1616) ? _t1616 : ((V)(1D)));
i1_1613 = (Min(24D, (ToNum(l1_1611) * 0.2)) / ToNum(l1_1611));
i2_1614 = (Min(24D, (ToNum(l2_1612) * 0.25)) / ToNum(l2_1612));
Set(GetC(b_1606, "style", ref _ic[924]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Add(Add(GetIdx(a_1608, 0D), ((V)((ToNum(d1_1609.Get(0)) * i1_1613)))), ((V)((ToNum(d2_1610.Get(0)) * i2_1614))))) - 17D))), "toFixed", ref _ic[923], ((V)(1D)))).S("px").End())));
Set(GetC(b_1606, "style", ref _ic[926]), "top", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Add(Add(GetIdx(a_1608, 1D), ((V)((ToNum(d1_1609.Get(1)) * i1_1613)))), ((V)((ToNum(d2_1610.Get(1)) * i2_1614))))) - 17D))), "toFixed", ref _ic[925], ((V)(1D)))).S("px").End())));
}
bo_1607 = ((V)((Truthy(fbOn_1605) ? "1" : "0")));
if (!SEq(GetC(GetC(b_1606, "style", ref _ic[927]), "opacity", ref _ic[928]), bo_1607)) {
Set(GetC(b_1606, "style", ref _ic[929]), "opacity", bo_1607);
Set(GetC(b_1606, "style", ref _ic[930]), "transform", ((V)((Truthy(fbOn_1605) ? "scale(1)" : "scale(0.6)"))));
Set(GetC(b_1606, "style", ref _ic[931]), "pointerEvents", ((V)((Truthy(fbOn_1605) ? "auto" : "none"))));
}
}
R_1559 = (Max(System.Math.Abs((ToNum(GetIdx(GetIdx(q_1515, 1D), 0D)) - ToNum(GetIdx(GetIdx(q_1515, 0D), 0D)))), 80D) * 1.4);
Set(GetC(GetC(N_1513, "dim", ref _ic[933]), "style", ref _ic[934]), "opacity", InvokeC(dOp_1551, "toFixed", ref _ic[932], ((V)(3D))));
Set(GetC(GetC(N_1513, "dim", ref _ic[944]), "style", ref _ic[945]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at ").V(InvokeC(Add(GetIdx(cen_1516, 0D), ((V)(60D))), "toFixed", ref _ic[935], ((V)(0D)))).S("px ").V(InvokeC(Add(GetIdx(cen_1516, 1D), ((V)(60D))), "toFixed", ref _ic[936], ((V)(0D)))).S("px, rgba(").V(GetC(o_1557, "rgb", ref _ic[937])).S(",").V(InvokeC(((V)(((0.3 * ToNum(GetC(o_1557, "lit", ref _ic[938]))) * ToNum(on_1558)))), "toFixed", ref _ic[939], ((V)(2D)))).S(") 0, rgba(").V(GetC(o_1557, "rgb", ref _ic[940])).S(",0) ").V(InvokeC(((V)(R_1559)), "toFixed", ref _ic[941], ((V)(0D)))).S("px), radial-gradient(ellipse at ").V(InvokeC(Add(GetIdx(cen_1516, 0D), ((V)(60D))), "toFixed", ref _ic[942], ((V)(0D)))).S("px ").V(InvokeC(Add(GetIdx(cen_1516, 1D), ((V)(60D))), "toFixed", ref _ic[943], ((V)(0D)))).S("px, rgba(8,5,18,0.5), rgba(8,5,18,0.88) 70%)").End())));
if (Truthy(pl_1517)) {
InvokeC(GetC(N_1513, "beam", ref _ic[951]), "setAttribute", ref _ic[952], ((V)("points")), InvokeC(InvokeC(Call(hull_67, V.Undef, InvokeC(Arr(pl_1517), "concat", ref _ic[948], q_1515)), "map", ref _ic[949], Fn((V _arrowThis1624, int _argc1617, V p_1623, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
return ((V)(JsStrBuf.Begin().V(InvokeC(GetIdx(p_1623, 0D), "toFixed", ref _ic[946], ((V)(1D)))).S(",").V(InvokeC(GetIdx(p_1623, 1D), "toFixed", ref _ic[947], ((V)(1D)))).End()));
}, 1, "", true)), "join", ref _ic[950], ((V)(" "))));
InvokeC(GetC(N_1513, "grad", ref _ic[953]), "setAttribute", ref _ic[954], ((V)("x1")), GetIdx(pl_1517, 0D));
InvokeC(GetC(N_1513, "grad", ref _ic[955]), "setAttribute", ref _ic[956], ((V)("y1")), GetIdx(pl_1517, 1D));
InvokeC(GetC(N_1513, "grad", ref _ic[957]), "setAttribute", ref _ic[958], ((V)("x2")), GetIdx(cen_1516, 0D));
InvokeC(GetC(N_1513, "grad", ref _ic[959]), "setAttribute", ref _ic[960], ((V)("y2")), GetIdx(cen_1516, 1D));
InvokeC(GetC(N_1513, "beam", ref _ic[965]), "setAttribute", ref _ic[966], ((V)("opacity")), InvokeC(((V)((((0.32 * ToNum(on_1558)) * Min(1D, ToNum(Add(GetC(o_1557, "lit", ref _ic[961]), ((V)(0.2)))))) * (Truthy(GetC(SH_50, "done", ref _ic[963])) ? (1D - ToNum(Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "endA", ref _ic[962])) / 0.6)))))) : 1D)))), "toFixed", ref _ic[964], ((V)(3D))));
} else {
InvokeC(GetC(N_1513, "beam", ref _ic[967]), "setAttribute", ref _ic[968], ((V)("opacity")), ((V)("0")));
}
}
}
if (Truthy(((GetC(K_39, "size", ref _ic[969]) is var _t1625 && Truthy(_t1625) ? _t1625 : SH_50) is var _t1627 && Truthy(_t1627) ? _t1627 : (TH_46 is var _t1626 && !Truthy(_t1626) ? _t1626 : GetC(TH_46, "synced", ref _ic[970]))))) {
Call(loop_98, V.Undef);
}
return default;
}, 0, "frame", false);
emit_103 = Fn((V _self1628, int _argc1629, V _a1631, V _a1632, V _a1633, V _a1634, V[] _rest1630) => {
if (_self1628.IsNullish) _self1628 = GlobalV;
InvokeC(subs_102, "forEach", ref _ic[971], Fn((V _arrowThis1642, int _argc1635, V f_1641, V _a1638, V _a1639, V _a1640, V[] _rest1636) => {
try {
Call(f_1641, V.Undef);
} catch (System.Exception _ex1643) {
V e_1644 = default;
e_1644 = Caught(_ex1643);

}
return default;
}, 1, "", true));
return default;
}, 0, "emit", false);
if (Truthy(GetC(G("window"), "MovieNight", ref _ic[972]))) {
return default;
}
BEAT_8 = 0.5;
DIM_9 = 1.2;
AD_10 = 10D;
UP_11 = 1.2;
STEP_12 = (BEAT_8 / 4D);
INK_13 = ((V)("#3a1a5c"));
NOTE_14 = Arr(((V)("\u266a")), ((V)("\u266b")), ((V)("\u266c")));
NC_15 = Arr(((V)("#ffd66b")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#ffb36b")), ((V)("#c9a6ff")));
csrc_16 = Fn((V _arrowThis1652, int _argc1645, V k_1651, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_1651).S("/").V(k_1651).S("-front.svg").End()));
}, 1, "", true);
cl_17 = Fn((V _arrowThis1664, int _argc1653, V v_1659, V _a1656, V _a1657, V _a1658, V[] _rest1654) => {
V a_1661 = default;
V b_1663 = default;
{ V _t1660 = _a1656; if (_t1660.IsUndef) _t1660 = ((V)(0D));
a_1661 = _t1660; }
{ V _t1662 = _a1657; if (_t1662.IsUndef) _t1662 = ((V)(1D));
b_1663 = _t1662; }
return ((V)(Max(ToNum(a_1661), Min(ToNum(b_1663), ToNum(v_1659)))));
}, 3, "", true);
E_18 = NewObj(2).Put("out", Fn((V _arrowThis1672, int _argc1665, V x_1671, V _a1668, V _a1669, V _a1670, V[] _rest1666) => {
return ((V)((1D - Pow((1D - ToNum(x_1671)), 3D))));
}, 1, "out", true)).Put("back", Fn((V _arrowThis1680, int _argc1673, V x_1679, V _a1676, V _a1677, V _a1678, V[] _rest1674) => {
double c1_1681 = 0;
double c3_1682 = 0;
c1_1681 = 1.70158;
c3_1682 = (c1_1681 + 1D);
return ((V)(((1D + (c3_1682 * Pow((ToNum(x_1679) - 1D), 3D))) + (c1_1681 * Pow((ToNum(x_1679) - 1D), 2D)))));
return default;
}, 1, "back", true)).V;
P_19 = Fn((V _arrowThis1694, int _argc1683, V t_1689, V a_1690, V b_1691, V _a1688, V[] _rest1684) => {
V e_1693 = default;
{ V _t1692 = _a1688; if (_t1692.IsUndef) _t1692 = GetC(E_18, "out", ref _ic[973]);
e_1693 = _t1692; }
return Call(e_1693, V.Undef, Call(cl_17, V.Undef, ((V)(((ToNum(t_1689) - ToNum(a_1690)) / (ToNum(b_1691) - ToNum(a_1690)))))));
}, 4, "", true);
A_20 = NewObj(3).Put("ctx", V.Null).Put("out", V.Null).Put("nb", V.Null).V;
CUR_21 = V.Null;
InvokeC(Arr(((V)("pointerdown")), ((V)("keydown")), ((V)("touchstart"))), "forEach", ref _ic[975], Fn((V _arrowThis1702, int _argc1695, V ev_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
return InvokeC(G("window"), "addEventListener", ref _ic[974], ev_1701, Fn((V _arrowThis1709, int _argc1703, V _a1705, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
return Call(ac_22, V.Undef);
}, 0, "", true), NewObj(2).Put("capture", (true ? V.True : V.False)).Put("passive", (true ? V.True : V.False)).V);
}, 1, "", true));
mtof_23 = Fn((V _arrowThis1717, int _argc1710, V m_1716, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
return ((V)((440D * Pow(2D, ((ToNum(m_1716) - 69D) / 12D)))));
}, 1, "", true);
kick_27 = Fn((V _arrowThis1727, int _argc1718, V t_1724, V _a1721, V _a1722, V _a1723, V[] _rest1719) => {
V v_1726 = default;
{ V _t1725 = _a1721; if (_t1725.IsUndef) _t1725 = ((V)(0.9));
v_1726 = _t1725; }
return Call(tone_25, V.Undef, t_1724, ((V)(150D)), ((V)(0.32)), NewObj(4).Put("to", ((V)(42D))).Put("slide", ((V)(0.12))).Put("vol", v_1726).Put("at", ((V)(0.002))).V);
}, 2, "", true);
snare_28 = Fn((V _arrowThis1737, int _argc1728, V t_1734, V _a1731, V _a1732, V _a1733, V[] _rest1729) => {
V v_1736 = default;
{ V _t1735 = _a1731; if (_t1735.IsUndef) _t1735 = ((V)(0.32));
v_1736 = _t1735; }
Call(noise_26, V.Undef, t_1734, ((V)(0.16)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(1800D))).Put("q", ((V)(0.8))).Put("vol", v_1736).V);
Call(tone_25, V.Undef, t_1734, ((V)(220D)), ((V)(0.08)), NewObj(3).Put("to", ((V)(160D))).Put("vol", ((V)((ToNum(v_1736) * 0.5)))).Put("type", ((V)("triangle"))).V);
return default;
}, 2, "", true);
hat_29 = Fn((V _arrowThis1747, int _argc1738, V t_1744, V _a1741, V _a1742, V _a1743, V[] _rest1739) => {
V v_1746 = default;
{ V _t1745 = _a1741; if (_t1745.IsUndef) _t1745 = ((V)(0.07));
v_1746 = _t1745; }
return Call(noise_26, V.Undef, t_1744, ((V)(0.04)), NewObj(2).Put("f", ((V)(7500D))).Put("vol", v_1746).V);
}, 2, "", true);
bass_30 = Fn((V _arrowThis1758, int _argc1748, V t_1754, V m_1755, V _a1752, V _a1753, V[] _rest1749) => {
V v_1757 = default;
{ V _t1756 = _a1752; if (_t1756.IsUndef) _t1756 = ((V)(0.26));
v_1757 = _t1756; }
return Call(tone_25, V.Undef, t_1754, ((V)(H1759(ToNum(m_1755)))), ((V)(0.2)), NewObj(4).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(520D))).Put("vol", v_1757).Put("at", ((V)(0.008))).V);
}, 3, "", true);
lead_31 = Fn((V _arrowThis1772, int _argc1760, V t_1766, V m_1767, V _a1764, V _a1765, V[] _rest1761) => {
V d_1769 = default;
V v_1771 = default;
{ V _t1768 = _a1764; if (_t1768.IsUndef) _t1768 = ((V)(0.18));
d_1769 = _t1768; }
{ V _t1770 = _a1765; if (_t1770.IsUndef) _t1770 = ((V)(0.1));
v_1771 = _t1770; }
Call(tone_25, V.Undef, t_1766, ((V)(H1759(ToNum(m_1767)))), d_1769, NewObj(4).Put("type", ((V)("square"))).Put("lp", ((V)(2600D))).Put("vol", v_1771).Put("at", ((V)(0.006))).V);
Call(tone_25, V.Undef, t_1766, ((V)(H1759(ToNum(Add(m_1767, ((V)(12D))))))), ((V)((ToNum(d_1769) * 0.7))), NewObj(2).Put("type", ((V)("triangle"))).Put("vol", ((V)((ToNum(v_1771) * 0.4)))).V);
return default;
}, 4, "", true);
bell_32 = Fn((V _arrowThis1785, int _argc1773, V t_1779, V m_1780, V _a1777, V _a1778, V[] _rest1774) => {
V d_1782 = default;
V v_1784 = default;
{ V _t1781 = _a1777; if (_t1781.IsUndef) _t1781 = ((V)(0.5));
d_1782 = _t1781; }
{ V _t1783 = _a1778; if (_t1783.IsUndef) _t1783 = ((V)(0.12));
v_1784 = _t1783; }
Call(tone_25, V.Undef, t_1779, ((V)(H1759(ToNum(m_1780)))), d_1782, NewObj(1).Put("vol", v_1784).V);
Call(tone_25, V.Undef, t_1779, ((V)((H1759(ToNum(m_1780)) * 2.76))), ((V)((ToNum(d_1782) * 0.4))), NewObj(1).Put("vol", ((V)((ToNum(v_1784) * 0.25)))).V);
return default;
}, 4, "", true);
chord_33 = Fn((V _arrowThis1797, int _argc1786, V t_1792, V ms_1793, V d_1794, V _a1791, V[] _rest1787) => {
V v_1796 = default;
{ V _t1795 = _a1791; if (_t1795.IsUndef) _t1795 = ((V)(0.06));
v_1796 = _t1795; }
return InvokeC(ms_1793, "forEach", ref _ic[976], Fn((V _arrowThis1805, int _argc1798, V m_1804, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
return Call(tone_25, V.Undef, t_1792, ((V)(H1759(ToNum(m_1804)))), d_1794, NewObj(4).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(1800D))).Put("vol", v_1796).Put("at", ((V)(0.01))).V);
}, 1, "", true));
}, 4, "", true);
crash_34 = Fn((V _arrowThis1815, int _argc1806, V t_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
V v_1814 = default;
{ V _t1813 = _a1809; if (_t1813.IsUndef) _t1813 = ((V)(0.18));
v_1814 = _t1813; }
return Call(noise_26, V.Undef, t_1812, ((V)(1.3)), NewObj(2).Put("f", ((V)(5000D))).Put("vol", v_1814).V);
}, 2, "", true);
squishS_35 = Fn((V _arrowThis1824, int _argc1816, V t_1822, V k_1823, V _a1820, V _a1821, V[] _rest1817) => {
Call(tone_25, V.Undef, t_1822, ((V)((280D - (ToNum(k_1823) * 10D)))), ((V)(0.2)), NewObj(3).Put("to", ((V)(90D))).Put("slide", ((V)(0.15))).Put("vol", ((V)(0.5))).V);
Call(tone_25, V.Undef, Add(t_1822, ((V)(0.04))), ((V)((520D + (ToNum(k_1823) * 80D)))), ((V)(0.1)), NewObj(3).Put("to", ((V)((1100D + (ToNum(k_1823) * 120D))))).Put("slide", ((V)(0.07))).Put("vol", ((V)(0.18))).V);
return default;
}, 2, "", true);
PROG_36 = Arr(Arr(((V)(36D)), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)))), Arr(((V)(33D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D)))), Arr(((V)(29D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(31D)), Arr(((V)(55D)), ((V)(59D)), ((V)(62D)))));
MEL_37 = Arr(((V)(76D)), ((V)(0D)), ((V)(79D)), ((V)(0D)), ((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(0D)), ((V)(74D)), ((V)(0D)), ((V)(76D)), ((V)(72D)), ((V)(0D)), ((V)(74D)), ((V)(76D)), ((V)(0D)));
K_39 = New(G("Map"));
J_40 = NewObj(6).Put("on", (false ? V.True : V.False)).Put("timer", ((V)(0D))).Put("t0", ((V)(0D))).Put("step", ((V)(0D))).Put("p0", ((V)(0D))).Put("bus", V.Null).V;
TH_46 = V.Null;
L_47 = V.Null;
RM_48 = V.Null;
prevReady_49 = (false ? V.True : V.False);
SH_50 = V.Null;
ART_51 = V.Null;
FZ_52 = NewObj(6).Put("on", (false ? V.True : V.False)).Put("p", ((V)(0D))).Put("last", ((V)(0D))).Put("ctl", ((V)(0D))).Put("gd", ((V)(0D))).Put("box", V.Null).V;
FZD_53 = 0.75;
noProp_54 = Fn((V _arrowThis1832, int _argc1825, V n_1831, V _a1828, V _a1829, V _a1830, V[] _rest1826) => {
return InvokeC(Arr(((V)("pointerdown")), ((V)("pointerup")), ((V)("click")), ((V)("mousedown")), ((V)("touchstart")), ((V)("wheel")), ((V)("contextmenu"))), "forEach", ref _ic[979], Fn((V _arrowThis1840, int _argc1833, V ev_1839, V _a1836, V _a1837, V _a1838, V[] _rest1834) => {
return InvokeC(n_1831, "addEventListener", ref _ic[978], ev_1839, Fn((V _arrowThis1848, int _argc1841, V e_1847, V _a1844, V _a1845, V _a1846, V[] _rest1842) => {
return InvokeC(e_1847, "stopPropagation", ref _ic[977]);
}, 1, "", true));
}, 1, "", true));
}, 1, "", true);
InvokeC(Arr(((V)("fullscreenchange")), ((V)("webkitfullscreenchange"))), "forEach", ref _ic[986], Fn((V _arrowThis1856, int _argc1849, V ev_1855, V _a1852, V _a1853, V _a1854, V[] _rest1850) => {
return InvokeC(G("document"), "addEventListener", ref _ic[985], ev_1855, Fn((V _arrowThis1863, int _argc1857, V _a1859, V _a1860, V _a1861, V _a1862, V[] _rest1858) => {
if (Truthy((((!(Truthy((GetC(G("document"), "fullscreenElement", ref _ic[980]) is var _t1864 && Truthy(_t1864) ? _t1864 : GetC(G("document"), "webkitFullscreenElement", ref _ic[981])))) ? V.True : V.False) is var _t1865 && !Truthy(_t1865) ? _t1865 : GetC(FZ_52, "on", ref _ic[982])) is var _t1866 && !Truthy(_t1866) ? _t1866 : (((ToNum(InvokeC(G("performance"), "now", ref _ic[983])) - ToNum(GetC(FZ_52, "last", ref _ic[984]))) > 400D) ? V.True : V.False)))) {
Call(focus_58, V.Undef, (false ? V.True : V.False));
}
return default;
}, 0, "", true));
}, 1, "", true));
bk_62 = Fn((V _arrowThis1873, int _argc1867, V x_417, V _a1870, V _a1871, V _a1872, V[] _rest1868) => {
return ((V)(((1D + (2D * Pow((ToNum(x_417) - 1D), 3D))) + Pow((ToNum(x_417) - 1D), 2D))));
}, 1, "", true);
ML_68 = Fn((V _arrowThis1880, int _argc1874, V _a1876, V _a1877, V _a1878, V _a1879, V[] _rest1875) => {
return ((GetC(G("window"), "SquadMovies", ref _ic[987]) is var _t1881 && !Truthy(_t1881) ? _t1881 : GetC(GetC(G("window"), "SquadMovies", ref _ic[988]), "list", ref _ic[989])) is var _t1882 && Truthy(_t1882) ? _t1882 : Arr());
}, 0, "", true);
AdMv_69 = NewObj(5).Put("id", ((V)("ad"))).Put("tier", ((V)(0D))).Put("title", ((V)("Squish Squad trailer"))).Put("dur", ((V)(AD_10))).Put("ad", (true ? V.True : V.False)).V;
lsG_70 = Fn((V _arrowThis1890, int _argc1883, V k_1889, V _a1886, V _a1887, V _a1888, V[] _rest1884) => {
try {
return InvokeC(G("localStorage"), "getItem", ref _ic[990], k_1889);
} catch (System.Exception _ex1891) {
V e_1892 = default;
e_1892 = Caught(_ex1891);
return V.Null;
}
return default;
}, 1, "", true);
lsS_71 = Fn((V _arrowThis1901, int _argc1893, V k_1899, V v_1900, V _a1897, V _a1898, V[] _rest1894) => {
try {
if (v_1900.IsNullish) {
InvokeC(G("localStorage"), "removeItem", ref _ic[991], k_1899);
} else {
InvokeC(G("localStorage"), "setItem", ref _ic[992], k_1899, ((V)(ToStrS(v_1900))));
}
} catch (System.Exception _ex1902) {
V e_1903 = default;
e_1903 = Caught(_ex1902);

}
return default;
}, 2, "", true);
fmt_72 = Fn((V _arrowThis1911, int _argc1904, V s_1910, V _a1907, V _a1908, V _a1909, V[] _rest1905) => {
return ((V)(JsStrBuf.Begin().N(System.Math.Floor((ToNum(s_1910) / 60D))).S(":").V(InvokeC(((V)(ToStrS(((V)(System.Math.Floor((ToNum(s_1910) % 60D))))))), "padStart", ref _ic[993], ((V)(2D)), ((V)("0")))).End()));
}, 1, "", true);
REACT_73 = V.Null;
CAST_74 = Arr();
ICON_89 = NewObj(6).Put("pause", ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><rect x=\"3\" y=\"2\" width=\"3.6\" height=\"12\" rx=\"1.2\" fill=\"currentColor\"></rect><rect x=\"9.4\" y=\"2\" width=\"3.6\" height=\"12\" rx=\"1.2\" fill=\"currentColor\"></rect></svg>"))).Put("play", ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><path d=\"M4.5 2.5 L13.5 8 L4.5 13.5Z\" fill=\"currentColor\" stroke=\"currentColor\" stroke-width=\"1.4\" stroke-linejoin=\"round\"></path></svg>"))).Put("list", ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\"><path d=\"M3 4h10M3 8h10M3 12h10\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\"></path></svg>"))).Put("skip", ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><path d=\"M2.5 3 L8 8 L2.5 13Z M7.5 3 L13 8 L7.5 13Z\" fill=\"currentColor\" stroke=\"currentColor\" stroke-width=\"1\" stroke-linejoin=\"round\"></path><rect x=\"12.6\" y=\"3\" width=\"2\" height=\"10\" rx=\"0.8\" fill=\"currentColor\"></rect></svg>"))).Put("full", ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.1\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M2.5 6.2V2.5h3.7M9.8 2.5h3.7v3.7M13.5 9.8v3.7H9.8M6.2 13.5H2.5V9.8\"></path></svg>"))).Put("shrink", ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.1\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M6 2.5V6H2.5M13.5 6H10V2.5M10 13.5V10h3.5M2.5 10H6v3.5\"></path></svg>"))).V;
OUT_94 = Fn((V _arrowThis1920, int _argc1912, V c_1918, V w_1919, V _a1916, V _a1917, V[] _rest1913) => {
return ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(Arr(Arr(w_1919, ((V)(0D))), Arr(((V)((-ToNum(w_1919)))), ((V)(0D))), Arr(((V)(0D)), w_1919), Arr(((V)(0D)), ((V)((-ToNum(w_1919))))), Arr(((V)((ToNum(w_1919) * 0.7))), ((V)((ToNum(w_1919) * 0.7)))), Arr(((V)(((-ToNum(w_1919)) * 0.7))), ((V)((ToNum(w_1919) * 0.7)))), Arr(((V)((ToNum(w_1919) * 0.7))), ((V)(((-ToNum(w_1919)) * 0.7)))), Arr(((V)(((-ToNum(w_1919)) * 0.7))), ((V)(((-ToNum(w_1919)) * 0.7))))), "map", ref _ic[994], Fn((V _arrowThis1932, int _argc1921, V _a1923, V _a1924, V _a1925, V _a1926, V[] _rest1922) => {
V x_1929 = default;
V y_1931 = default;
{ V _t1927 = ListOf(_a1923);
{ V _t1928 = GetIdx(_t1927, 0D);
x_1929 = _t1928; }
{ V _t1930 = GetIdx(_t1927, 1D);
y_1931 = _t1930; }
}
return ((V)(JsStrBuf.Begin().V(x_1929).S("px ").V(y_1931).S("px 0 ").V(c_1918).End()));
}, 1, "", true)), "join", ref _ic[995], ((V)(",")))).S(",0 ").V(Add(w_1919, ((V)(1.5)))).S("px 0 ").V(c_1918).End()));
}, 2, "", true);
RAF_96 = ((V)(0D));
TO_97 = ((V)(0D));
subs_102 = New(G("Set"));
Set(G("window"), "MovieNight", NewObj(19).Put("jamMute", Fn((V _arrowThis1940, int _argc1933, V v_1939, V _a1936, V _a1937, V _a1938, V[] _rest1934) => {
Set(J_40, "mute", (!(!(Truthy(v_1939))) ? V.True : V.False));
if (Truthy((GetC(J_40, "bus", ref _ic[996]) is var _t1941 && !Truthy(_t1941) ? _t1941 : GetC(A_20, "ctx", ref _ic[997])))) {
InvokeC(GetC(GetC(J_40, "bus", ref _ic[1000]), "gain", ref _ic[1001]), "setTargetAtTime", ref _ic[1002], ((V)((Truthy(v_1939) ? 0.0001 : 1D))), GetC(GetC(A_20, "ctx", ref _ic[998]), "currentTime", ref _ic[999]), ((V)(0.05)));
}
return default;
}, 1, "jamMute", true)).Put("toggle", toggle_44).Put("stop", stop_45).Put("isOn", Fn((V _arrowThis1949, int _argc1942, V k_1948, V _a1945, V _a1946, V _a1947, V[] _rest1943) => {
return InvokeC(K_39, "has", ref _ic[1003], k_1948);
}, 1, "isOn", true)).Put("theater", theater_64).Put("play", Fn((V _arrowThis1957, int _argc1950, V id_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
return Call(play_82, V.Undef, id_1956);
}, 1, "play", true)).Put("stopShow", stopShow_88).Put("showing", Fn((V _arrowThis1964, int _argc1958, V _a1960, V _a1961, V _a1962, V _a1963, V[] _rest1959) => {
return (!(!(Truthy(SH_50))) ? V.True : V.False);
}, 0, "showing", true)).Put("paused", Fn((V _arrowThis1971, int _argc1965, V _a1967, V _a1968, V _a1969, V _a1970, V[] _rest1966) => {
return (!(!(Truthy((SH_50 is var _t1972 && !Truthy(_t1972) ? _t1972 : GetC(SH_50, "pause", ref _ic[1004]))))) ? V.True : V.False);
}, 0, "paused", true)).Put("pause", Fn((V _arrowThis1979, int _argc1973, V _a1975, V _a1976, V _a1977, V _a1978, V[] _rest1974) => {
return Call(setPause_83, V.Undef, (true ? V.True : V.False));
}, 0, "pause", true)).Put("resume", Fn((V _arrowThis1986, int _argc1980, V _a1982, V _a1983, V _a1984, V _a1985, V[] _rest1981) => {
return Call(setPause_83, V.Undef, (false ? V.True : V.False));
}, 0, "resume", true)).Put("togglePause", Fn((V _arrowThis1993, int _argc1987, V _a1989, V _a1990, V _a1991, V _a1992, V[] _rest1988) => {
if (Truthy(SH_50)) {
Call(setPause_83, V.Undef, (!(Truthy(GetC(SH_50, "pause", ref _ic[1005]))) ? V.True : V.False));
}
return default;
}, 0, "togglePause", true)).Put("focus", Fn((V _arrowThis2001, int _argc1994, V v_2000, V _a1997, V _a1998, V _a1999, V[] _rest1995) => {
return Call(focus_58, V.Undef, (SEq(v_2000, V.Undef) ? (!(Truthy(GetC(FZ_52, "on", ref _ic[1006]))) ? V.True : V.False) : v_2000));
}, 1, "focus", true)).Put("focused", Fn((V _arrowThis2008, int _argc2002, V _a2004, V _a2005, V _a2006, V _a2007, V[] _rest2003) => {
return GetC(FZ_52, "on", ref _ic[1007]);
}, 0, "focused", true)).Put("onReact", Fn((V _arrowThis2016, int _argc2009, V f_2015, V _a2012, V _a2013, V _a2014, V[] _rest2010) => {
REACT_73 = f_2015;
return default;
}, 1, "onReact", true)).Put("cast", Fn((V _arrowThis2024, int _argc2017, V v_2023, V _a2020, V _a2021, V _a2022, V[] _rest2018) => {
if (!SEq(v_2023, V.Undef)) {
CAST_74 = ((v_2023.O is JsArray) ? v_2023 : Arr());
}
return CAST_74;
return default;
}, 1, "cast", true)).Put("now", Fn((V _arrowThis2031, int _argc2025, V _a2027, V _a2028, V _a2029, V _a2030, V[] _rest2026) => {
return (SH_50 is var _t2032 && !Truthy(_t2032) ? _t2032 : NewObj(5).Put("id", GetC(GetC(SH_50, "mv", ref _ic[1008]), "id", ref _ic[1009])).Put("title", GetC(GetC(SH_50, "mv", ref _ic[1010]), "title", ref _ic[1011])).Put("t", GetC(SH_50, "mt", ref _ic[1012])).Put("dur", GetC(GetC(SH_50, "mv", ref _ic[1013]), "dur", ref _ic[1014])).Put("paused", GetC(SH_50, "pause", ref _ic[1015])).V);
}, 0, "now", true)).Put("_seek", Fn((V _arrowThis2040, int _argc2033, V s_2039, V _a2036, V _a2037, V _a2038, V[] _rest2034) => {
if (Truthy(SH_50)) {
Set(SH_50, "mt", s_2039);
Set(SH_50, "age", ((V)(Max(ToNum(GetC(SH_50, "age", ref _ic[1016])), (DIM_9 + 1D)))));
if (Truthy((GetC(A_20, "ctx", ref _ic[1017]) is var _t2041 && !Truthy(_t2041) ? _t2041 : GetC(SH_50, "bus", ref _ic[1018])))) {
Set(SH_50, "a0", ((V)((ToNum(GetC(GetC(A_20, "ctx", ref _ic[1019]), "currentTime", ref _ic[1020])) - ToNum(s_2039)))));
Set(SH_50, "ei", Call(idxOf_80, V.Undef, GetC(SH_50, "mv", ref _ic[1021]), s_2039));
}
Call(frame_101, V.Undef);
}
return default;
}, 1, "_seek", true)).Put("sub", Fn((V _arrowThis2049, int _argc2042, V f_2048, V _a2045, V _a2046, V _a2047, V[] _rest2043) => {
InvokeC(subs_102, "add", ref _ic[1022], f_2048);
return Fn((V _arrowThis2056, int _argc2050, V _a2052, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
return InvokeC(subs_102, "delete", ref _ic[1023], f_2048);
}, 0, "", true);
return default;
}, 1, "sub", true)).V);
InvokeC(G("document"), "addEventListener", ref _ic[1026], ((V)("keydown")), Fn((V _arrowThis2064, int _argc2057, V e_2063, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
if (Truthy(((SEqS(GetC(e_2063, "key", ref _ic[1024]), "Escape") ? V.True : V.False) is var _t2065 && !Truthy(_t2065) ? _t2065 : GetC(FZ_52, "on", ref _ic[1025])))) {
Call(focus_58, V.Undef, (false ? V.True : V.False));
}
return default;
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
