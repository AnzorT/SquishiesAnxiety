// movie-night.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movie_night_js
    {

        // bk (movie-night.js:115), called directly
        static double H454(double x_455) { return ((1D + (2D * Pow((x_455 - 1D), 3D))) + Pow((x_455 - 1D), 2D)); }
        // mtof (movie-night.js:26), called directly
        static double H1913(double m_1870) { return (440D * Pow(2D, ((m_1870 - 69D) / 12D))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(992);
_mc = NewMC(300);
_sh = new Shape[69];
_ln = new string[][] {
new string[] { "ft", "f", "fTo", "q", "vol", "at" },
new string[] { "opacity" },
new string[] { "opacity" },
new string[] { "duration", "easing" },
new string[] { "left", "top", "width", "height" },
new string[] { "opacity", "backgroundPosition" },
new string[] { "opacity", "offset" },
new string[] { "opacity", "backgroundPosition" },
new string[] { "duration", "easing" },
new string[] { "root", "st", "upd" },
new string[] { "mv", "vid", "mt", "age", "pause", "last", "done", "endA", "bus", "ei", "a0", "sv", "msg", "msgT" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset", "easing" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity", "offset", "easing" },
new string[] { "transform", "opacity" },
new string[] { "duration", "delay", "easing", "fill" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "duration", "delay", "easing", "fill" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "duration", "delay", "easing", "fill" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "duration", "easing" },
new string[] { "ft", "f", "fTo", "q", "vol", "at" },
new string[] { "vol", "at" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "rgb", "lit" },
new string[] { "length" },
new string[] { "sq", "n", "d" },
new string[] { "sq", "n", "d" },
new string[] { "root", "st", "upd" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "duration", "easing" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "duration", "easing" },
new string[] { "n", "ph", "amp" },
new string[] { "n", "ph", "amp" },
new string[] { "el", "fx" },
new string[] { "out", "back" },
new string[] { "ctx", "out", "nb" },
new string[] { "capture", "passive" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "to", "vol", "type" },
new string[] { "f", "vol" },
new string[] { "type", "lp", "vol", "at" },
new string[] { "type", "lp", "vol", "at" },
new string[] { "type", "vol" },
new string[] { "vol" },
new string[] { "vol" },
new string[] { "type", "lp", "vol", "at" },
new string[] { "f", "vol" },
new string[] { "to", "slide", "vol" },
new string[] { "to", "slide", "vol" },
new string[] { "on", "timer", "t0", "step", "p0", "bus" },
new string[] { "on", "p", "last", "ctl", "gd", "box" },
new string[] { "id", "tier", "title", "dur", "ad" },
new string[] { "pause", "play", "list", "skip", "full", "shrink" },
new string[] { "id", "title", "t", "dur", "paused" },
new string[] { "jamMute", "toggle", "stop", "isOn", "theater", "play", "stopShow", "showing", "paused", "pause", "resume", "togglePause", "focus", "focused", "onReact", "cast", "now", "_seek", "sub" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc1863 = _mc;
IC[] _ic1794 = _ic;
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
MC[] _mc118 = _mc;
IC[] _ic117 = _ic;
V AC_111 = default;
V c_112 = default;
V comp_113 = default;
V n_114 = default;
V b_115 = default;
V d_116 = default;
if (_self104.IsNullish) _self104 = GlobalV;
if (Truthy(GetC(A_20, "ctx", ref _ic117[0]))) {
if (SEqS(GetC(GetC(A_20, "ctx", ref _ic117[1]), "state", ref _ic117[2]), "suspended")) {
InvokeC(GetC(A_20, "ctx", ref _ic117[3]), "resume", ref _mc118[0]);
}
return GetC(A_20, "ctx", ref _ic117[4]);
}
AC_111 = (GetC(GV("window", ref _ic117[5]), "AudioContext", ref _ic117[6]) is var _t119 && Truthy(_t119) ? _t119 : GetC(GV("window", ref _ic117[7]), "webkitAudioContext", ref _ic117[8]));
if (!(Truthy(AC_111))) {
return V.Null;
}
c_112 = SetC(A_20, "ctx", New(AC_111), ref _ic117[9]);
comp_113 = InvokeC(c_112, "createDynamicsCompressor", ref _mc118[1]);
SetC(GetC(comp_113, "threshold", ref _ic117[10]), "value", ((V)((-14D))), ref _ic117[11]);
SetC(GetC(comp_113, "ratio", ref _ic117[12]), "value", ((V)(4D)), ref _ic117[13]);
InvokeC(comp_113, "connect", ref _mc118[2], GetC(c_112, "destination", ref _ic117[14]));
SetC(A_20, "out", InvokeC(c_112, "createGain", ref _mc118[3]), ref _ic117[15]);
SetC(GetC(GetC(A_20, "out", ref _ic117[16]), "gain", ref _ic117[17]), "value", ((V)(0.5)), ref _ic117[18]);
InvokeC(GetC(A_20, "out", ref _ic117[19]), "connect", ref _mc118[4], comp_113);
n_114 = GetC(c_112, "sampleRate", ref _ic117[20]);
b_115 = InvokeC(c_112, "createBuffer", ref _mc118[5], ((V)(1D)), n_114, n_114);
d_116 = InvokeC(b_115, "getChannelData", ref _mc118[6], ((V)(0D)));
{
double i_120 = 0;
i_120 = 0D;
while (true) {
if (!(Lt(((V)(i_120)), n_114))) break;
SetIdx(d_116, i_120, ((V)(((ToNum(InvokeC(GV("Math", ref _ic117[21]), "random", ref _mc118[7])) * 2D) - 1D))));
i_120++;
}
}
SetC(A_20, "nb", b_115, ref _ic117[22]);
return c_112;
return default;
}, 0, "ac", false);
env_24 = Fn((V _self122, int _argc123, V g_129, V t_130, V v_131, V at_132, V[] _rest124) => {
MC[] _mc136 = _mc;
IC[] _ic135 = _ic;
V dur_133 = default;
V sus_134 = default;
if (_self122.IsNullish) _self122 = GlobalV;
dur_133 = (_argc123 > 4 ? _rest124[0] : V.Undef);
sus_134 = (_argc123 > 5 ? _rest124[1] : V.Undef);
InvokeC(GetC(g_129, "gain", ref _ic135[23]), "setValueAtTime", ref _mc136[8], ((V)(0.0001)), t_130);
InvokeC(GetC(g_129, "gain", ref _ic135[24]), "exponentialRampToValueAtTime", ref _mc136[9], ((V)(Max(ToNum(v_131), 0.0002))), Add(t_130, at_132));
if (Truthy(sus_134)) {
double h_137 = 0;
h_137 = Max(ToNum(Add(t_130, at_132)), ToNum(Add(t_130, ((V)((ToNum(dur_133) * 0.72))))));
InvokeC(GetC(g_129, "gain", ref _ic135[25]), "setValueAtTime", ref _mc136[10], ((V)(Max(ToNum(v_131), 0.0002))), ((V)(h_137)));
}
InvokeC(GetC(g_129, "gain", ref _ic135[26]), "exponentialRampToValueAtTime", ref _mc136[11], ((V)(0.0001)), Add(t_130, dur_133));
return default;
}, 6, "env", false);
tone_25 = Fn((V _self138, int _argc139, V t_145, V f_146, V dur_147, V _a144, V[] _rest140) => {
MC[] _mc155 = _mc;
IC[] _ic154 = _ic;
V c_150 = default;
V os_151 = default;
V g_152 = default;
V node_153 = default;
V o_149 = default;
if (_self138.IsNullish) _self138 = GlobalV;
{ V _t148 = _a144; if (_t148.IsUndef) _t148 = NewObj(0).V;
o_149 = _t148; }
c_150 = GetC(A_20, "ctx", ref _ic154[27]);
if (!(Truthy(c_150))) {
return default;
}
os_151 = InvokeC(c_150, "createOscillator", ref _mc155[12]);
g_152 = InvokeC(c_150, "createGain", ref _mc155[13]);
SetC(os_151, "type", (GetC(o_149, "type", ref _ic154[28]) is var _t156 && Truthy(_t156) ? _t156 : ((V)("sine"))), ref _ic154[29]);
InvokeC(GetC(os_151, "frequency", ref _ic154[30]), "setValueAtTime", ref _mc155[14], f_146, t_145);
if (Truthy(GetC(o_149, "to", ref _ic154[31]))) {
InvokeC(GetC(os_151, "frequency", ref _ic154[34]), "exponentialRampToValueAtTime", ref _mc155[15], GetC(o_149, "to", ref _ic154[32]), Add(t_145, (GetC(o_149, "slide", ref _ic154[33]) is var _t157 && Truthy(_t157) ? _t157 : dur_147)));
}
if (Truthy(GetC(o_149, "vib", ref _ic154[35]))) {
V lf_158 = default;
V lg_159 = default;
lf_158 = InvokeC(c_150, "createOscillator", ref _mc155[16]);
lg_159 = InvokeC(c_150, "createGain", ref _mc155[17]);
SetC(GetC(lf_158, "frequency", ref _ic154[37]), "value", GetI(GetC(o_149, "vib", ref _ic154[36]), 0), ref _ic154[38]);
InvokeC(GetC(lg_159, "gain", ref _ic154[39]), "setValueAtTime", ref _mc155[18], ((V)(0D)), t_145);
InvokeC(GetC(lg_159, "gain", ref _ic154[41]), "linearRampToValueAtTime", ref _mc155[19], GetI(GetC(o_149, "vib", ref _ic154[40]), 1), Add(t_145, ((V)(Min(0.35, (ToNum(dur_147) * 0.4))))));
InvokeC(lf_158, "connect", ref _mc155[20], lg_159);
InvokeC(lg_159, "connect", ref _mc155[21], GetC(os_151, "frequency", ref _ic154[42]));
InvokeC(lf_158, "start", ref _mc155[22], t_145);
InvokeC(lf_158, "stop", ref _mc155[23], Add(Add(t_145, dur_147), ((V)(0.05))));
}
node_153 = os_151;
if (Truthy(GetC(o_149, "lp", ref _ic154[43]))) {
V lp_160 = default;
lp_160 = InvokeC(c_150, "createBiquadFilter", ref _mc155[24]);
SetC(lp_160, "type", ((V)("lowpass")), ref _ic154[44]);
SetC(GetC(lp_160, "frequency", ref _ic154[46]), "value", GetC(o_149, "lp", ref _ic154[45]), ref _ic154[47]);
InvokeC(os_151, "connect", ref _mc155[25], lp_160);
node_153 = lp_160;
}
InvokeC(node_153, "connect", ref _mc155[26], g_152);
InvokeC(g_152, "connect", ref _mc155[27], (CUR_21 is var _t161 && Truthy(_t161) ? _t161 : GetC(A_20, "out", ref _ic154[48])));
Call(env_24, V.Undef, g_152, t_145, (GetC(o_149, "vol", ref _ic154[49]) is var _t162 && Truthy(_t162) ? _t162 : ((V)(0.2))), (GetC(o_149, "at", ref _ic154[50]) is var _t163 && Truthy(_t163) ? _t163 : ((V)(0.005))), dur_147, GetC(o_149, "sus", ref _ic154[51]));
InvokeC(os_151, "start", ref _mc155[28], t_145);
InvokeC(os_151, "stop", ref _mc155[29], Add(Add(t_145, dur_147), ((V)(0.05))));
return default;
}, 4, "tone", false);
noise_26 = Fn((V _self164, int _argc165, V t_171, V dur_172, V _a169, V _a170, V[] _rest166) => {
MC[] _mc180 = _mc;
IC[] _ic179 = _ic;
V c_175 = default;
V s_176 = default;
V f_177 = default;
V g_178 = default;
V o_174 = default;
if (_self164.IsNullish) _self164 = GlobalV;
{ V _t173 = _a169; if (_t173.IsUndef) _t173 = NewObj(0).V;
o_174 = _t173; }
c_175 = GetC(A_20, "ctx", ref _ic179[52]);
if (!(Truthy(c_175))) {
return default;
}
s_176 = InvokeC(c_175, "createBufferSource", ref _mc180[30]);
SetC(s_176, "buffer", GetC(A_20, "nb", ref _ic179[53]), ref _ic179[54]);
f_177 = InvokeC(c_175, "createBiquadFilter", ref _mc180[31]);
SetC(f_177, "type", (GetC(o_174, "ft", ref _ic179[55]) is var _t181 && Truthy(_t181) ? _t181 : ((V)("highpass"))), ref _ic179[56]);
InvokeC(GetC(f_177, "frequency", ref _ic179[58]), "setValueAtTime", ref _mc180[32], (GetC(o_174, "f", ref _ic179[57]) is var _t182 && Truthy(_t182) ? _t182 : ((V)(6000D))), t_171);
if (Truthy(GetC(o_174, "fTo", ref _ic179[59]))) {
InvokeC(GetC(f_177, "frequency", ref _ic179[61]), "exponentialRampToValueAtTime", ref _mc180[33], GetC(o_174, "fTo", ref _ic179[60]), Add(t_171, dur_172));
}
SetC(GetC(f_177, "Q", ref _ic179[63]), "value", (GetC(o_174, "q", ref _ic179[62]) is var _t183 && Truthy(_t183) ? _t183 : ((V)(0.7))), ref _ic179[64]);
g_178 = InvokeC(c_175, "createGain", ref _mc180[34]);
InvokeC(s_176, "connect", ref _mc180[35], f_177);
InvokeC(f_177, "connect", ref _mc180[36], g_178);
InvokeC(g_178, "connect", ref _mc180[37], (CUR_21 is var _t184 && Truthy(_t184) ? _t184 : GetC(A_20, "out", ref _ic179[65])));
Call(env_24, V.Undef, g_178, t_171, (GetC(o_174, "vol", ref _ic179[66]) is var _t185 && Truthy(_t185) ? _t185 : ((V)(0.1))), (GetC(o_174, "at", ref _ic179[67]) is var _t186 && Truthy(_t186) ? _t186 : ((V)(0.002))), dur_172, GetC(o_174, "sus", ref _ic179[68]));
InvokeC(s_176, "start", ref _mc180[39], t_171, ((V)((ToNum(InvokeC(GV("Math", ref _ic179[69]), "random", ref _mc180[38])) * 0.5))));
InvokeC(s_176, "stop", ref _mc180[40], Add(Add(t_171, dur_172), ((V)(0.05))));
return default;
}, 3, "noise", false);
groove_38 = Fn((V _self187, int _argc188, V t_194, V s_195, V _a192, V _a193, V[] _rest189) => {
double bar_196 = 0;
double i_197 = 0;
V rt_198 = default;
V m_199 = default;
if (_self187.IsNullish) _self187 = GlobalV;
bar_196 = (System.Math.Floor((ToNum(s_195) / 16D)) % 4D);
i_197 = (ToNum(s_195) % 16D);
rt_198 = GetI(GetIdx(PROG_36, bar_196), 0);
if (((i_197 % 4D) == 0D)) {
Call(kick_27, V.Undef, t_194, ((V)(0.85)));
}
if (((bar_196 == 3D) && (i_197 == 14D))) {
Call(kick_27, V.Undef, t_194, ((V)(0.55)));
}
if (((i_197 == 4D) || (i_197 == 12D))) {
Call(snare_28, V.Undef, t_194);
}
if (((i_197 % 2D) == 1D)) {
Call(hat_29, V.Undef, t_194, ((V)((((i_197 % 4D) == 3D) ? 0.09 : 0.05))));
}
if (((i_197 % 2D) == 0D)) {
Call(bass_30, V.Undef, t_194, Add(rt_198, ((V)((((i_197 % 8D) == 6D) ? 12D : 0D)))));
}
if ((i_197 == 0D)) {
Call(chord_33, V.Undef, t_194, GetI(GetIdx(PROG_36, bar_196), 1), ((V)(0.9)), ((V)(0.03)));
}
m_199 = GetIdx(MEL_37, ((i_197 + (bar_196 * 5D)) % 16D));
if (Truthy((m_199 is var _t200 && !Truthy(_t200) ? _t200 : (((bar_196 != 3D) || (i_197 < 10D)) ? V.True : V.False)))) {
Call(lead_31, V.Undef, t_194, m_199);
}
return default;
}, 2, "groove", false);
startJam_41 = Fn((V _self201, int _argc202, V _a204, V _a205, V _a206, V _a207, V[] _rest203) => {
MC[] _mc211 = _mc;
IC[] _ic209 = _ic;
V c_208 = default;
if (_self201.IsNullish) _self201 = GlobalV;
if (Truthy((GetC(J_40, "on", ref _ic209[70]) is var _t210 && Truthy(_t210) ? _t210 : SH_50))) {
return default;
}
SetC(J_40, "on", (true ? V.True : V.False), ref _ic209[71]);
SetC(J_40, "p0", Add(InvokeC(GV("performance", ref _ic209[72]), "now", ref _mc211[41]), ((V)(60D))), ref _ic209[73]);
SetC(J_40, "step", ((V)(0D)), ref _ic209[74]);
c_208 = Call(ac_22, V.Undef);
if (Truthy(c_208)) {
V tick_212 = default;
SetC(J_40, "bus", InvokeC(c_208, "createGain", ref _mc211[42]), ref _ic209[75]);
SetC(GetC(GetC(J_40, "bus", ref _ic209[77]), "gain", ref _ic209[78]), "value", ((V)((Truthy(GetC(J_40, "mute", ref _ic209[76])) ? 0.0001 : 1D))), ref _ic209[79]);
InvokeC(GetC(J_40, "bus", ref _ic209[81]), "connect", ref _mc211[43], GetC(A_20, "out", ref _ic209[80]));
SetC(J_40, "t0", Add(GetC(c_208, "currentTime", ref _ic209[82]), ((V)(0.06))), ref _ic209[83]);
tick_212 = Fn((V _arrowThis219, int _argc213, V _a215, V _a216, V _a217, V _a218, V[] _rest214) => {
IC[] _ic220 = _ic;
CUR_21 = GetC(J_40, "bus", ref _ic220[84]);
while (Lt(Add(GetC(J_40, "t0", ref _ic220[85]), ((V)((ToNum(GetC(J_40, "step", ref _ic220[86])) * STEP_12)))), Add(GetC(c_208, "currentTime", ref _ic220[87]), ((V)(0.2))))) {
Call(groove_38, V.Undef, Add(GetC(J_40, "t0", ref _ic220[88]), ((V)((ToNum(GetC(J_40, "step", ref _ic220[89])) * STEP_12)))), GetC(J_40, "step", ref _ic220[90]));
IncM(J_40, "step", 1D, false);
}
CUR_21 = V.Null;
return default;
}, 0, "", true);
Call(tick_212, V.Undef);
SetC(J_40, "timer", Call(GV("setInterval", ref _ic209[91]), V.Undef, tick_212, ((V)(40D))), ref _ic209[92]);
}
return default;
}, 0, "startJam", false);
stopJam_42 = Fn((V _self221, int _argc222, V _a224, V _a225, V _a226, V _a227, V[] _rest223) => {
MC[] _mc232 = _mc;
IC[] _ic230 = _ic;
V b_228 = default;
V c_229 = default;
if (_self221.IsNullish) _self221 = GlobalV;
if (!(Truthy(GetC(J_40, "on", ref _ic230[93])))) {
return default;
}
SetC(J_40, "on", (false ? V.True : V.False), ref _ic230[94]);
Call(GV("clearInterval", ref _ic230[97]), V.Undef, GetC(J_40, "timer", ref _ic230[96]));
b_228 = GetC(J_40, "bus", ref _ic230[98]);
c_229 = GetC(A_20, "ctx", ref _ic230[99]);
SetC(J_40, "bus", V.Null, ref _ic230[100]);
if (Truthy((b_228 is var _t231 && !Truthy(_t231) ? _t231 : c_229))) {
InvokeC(GetC(b_228, "gain", ref _ic230[102]), "setTargetAtTime", ref _mc232[44], ((V)(0.0001)), GetC(c_229, "currentTime", ref _ic230[101]), ((V)(0.05)));
Call(GV("setTimeout", ref _ic230[103]), V.Undef, Fn((V _arrowThis249, int _argc243, V _a245, V _a246, V _a247, V _a248, V[] _rest244) => {
MC[] _mc250 = _mc;
try {
InvokeC(b_228, "disconnect", ref _mc250[46]);
} catch (System.Exception _ex251) {
V e_242 = default;
e_242 = Caught(_ex251);

}
return default;
}, 0, "", true), ((V)(400D)));
}
return default;
}, 0, "stopJam", false);
resetEl_43 = Fn((V _self252, int _argc253, V el_259, V _a256, V _a257, V _a258, V[] _rest254) => {
IC[] _ic260 = _ic;
if (_self252.IsNullish) _self252 = GlobalV;
if (Truthy(el_259)) {
SetC(GetC(el_259, "style", ref _ic260[104]), "transform", ((V)("")), ref _ic260[105]);
SetC(el_259, "_mnB", V.Undef, ref _ic260[106]);
}
return default;
}, 1, "resetEl", false);
toggle_44 = Fn((V _self261, int _argc262, V key_268, V get_269, V _a266, V _a267, V[] _rest263) => {
MC[] _mc270 = _mc;
if (_self261.IsNullish) _self261 = GlobalV;
if (Truthy(InvokeC(K_39, "has", ref _mc270[47], key_268))) {
Call(stop_45, V.Undef, key_268);
return (false ? V.True : V.False);
}
InvokeC(K_39, "set", ref _mc270[48], key_268, get_269);
Call(startJam_41, V.Undef);
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return (true ? V.True : V.False);
return default;
}, 2, "toggle", false);
stop_45 = Fn((V _self271, int _argc272, V key_278, V _a275, V _a276, V _a277, V[] _rest273) => {
MC[] _mc281 = _mc;
IC[] _ic282 = _ic;
V g_279 = default;
V o_280 = default;
if (_self271.IsNullish) _self271 = GlobalV;
g_279 = InvokeC(K_39, "get", ref _mc281[49], key_278);
if (!(Truthy(g_279))) {
return default;
}
o_280 = Call(g_279, V.Undef);
if (Truthy(o_280)) {
Call(resetEl_43, V.Undef, GetC(o_280, "el", ref _ic282[107]));
}
InvokeC(K_39, "delete", ref _mc281[50], key_278);
if (!(Truthy(GetC(K_39, "size", ref _ic282[108])))) {
Call(stopJam_42, V.Undef);
}
Call(emit_103, V.Undef);
return default;
}, 1, "stop", false);
el_55 = Fn((V _self283, int _argc284, V tag_290, V css_291, V parent_292, V txt_293, V[] _rest285) => {
MC[] _mc296 = _mc;
IC[] _ic295 = _ic;
V n_294 = default;
if (_self283.IsNullish) _self283 = GlobalV;
n_294 = InvokeC(GV("document", ref _ic295[109]), "createElement", ref _mc296[51], tag_290);
if (Truthy(css_291)) {
SetC(GetC(n_294, "style", ref _ic295[110]), "cssText", css_291, ref _ic295[111]);
}
if (!txt_293.IsNullish) {
SetC(n_294, "textContent", txt_293, ref _ic295[112]);
}
if (Truthy(parent_292)) {
InvokeC(parent_292, "appendChild", ref _mc296[52], n_294);
}
return n_294;
return default;
}, 4, "el", false);
nodes_56 = Fn((V _self297, int _argc298, V _a300, V _a301, V _a302, V _a303, V[] _rest299) => {
MC[] _mc306 = _mc;
IC[] _ic305 = _ic;
V N_304 = default;
if (_self297.IsNullish) _self297 = GlobalV;
if (Truthy(GetC(L_47, "_mn", ref _ic305[113]))) {
return GetC(L_47, "_mn", ref _ic305[114]);
}
N_304 = NewObj(0).V;
SetC(N_304, "dim", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:-60px;opacity:0;")), L_47), ref _ic305[115]);
SetC(N_304, "svg", InvokeC(GV("document", ref _ic305[116]), "createElementNS", ref _mc306[53], ((V)("http://www.w3.org/2000/svg")), ((V)("svg"))), ref _ic305[117]);
InvokeC(GetC(N_304, "svg", ref _ic305[118]), "setAttribute", ref _mc306[54], ((V)("style")), ((V)("position:absolute;left:0;top:0;width:100%;height:100%;overflow:visible;")));
InvokeC(L_47, "appendChild", ref _mc306[55], GetC(N_304, "svg", ref _ic305[119]));
SetC(GetC(N_304, "svg", ref _ic305[120]), "innerHTML", ((V)("<defs><linearGradient id=\"mnBeam\" gradientUnits=\"userSpaceOnUse\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.8\"></stop><stop offset=\"1\" stop-color=\"#d6ecff\" stop-opacity=\"0.14\"></stop></linearGradient></defs><polygon fill=\"url(#mnBeam)\" opacity=\"0\"></polygon><g></g>")), ref _ic305[121]);
SetC(N_304, "grad", InvokeC(GetC(N_304, "svg", ref _ic305[122]), "querySelector", ref _mc306[56], ((V)("linearGradient"))), ref _ic305[123]);
SetC(N_304, "beam", InvokeC(GetC(N_304, "svg", ref _ic305[124]), "querySelector", ref _mc306[57], ((V)("polygon"))), ref _ic305[125]);
SetC(N_304, "links", InvokeC(GetC(N_304, "svg", ref _ic305[126]), "querySelector", ref _mc306[58], ((V)("g"))), ref _ic305[127]);
SetC(N_304, "vh", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;")), L_47), ref _ic305[128]);
SetC(N_304, "fb", Call(el_55, V.Undef, ((V)("button")), ((V)("position:absolute;left:0;top:0;width:34px;height:34px;border-radius:50%;border:2px solid #8a6420;background:#e2b14a;color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;pointer-events:none;opacity:0;transform:scale(0.6);transition:opacity .25s ease, transform .25s cubic-bezier(.3,1.6,.5,1);box-shadow:0 3px 0 rgba(90,58,30,0.35), 0 0 0 3px rgba(255,236,170,0.3);z-index:4;")), L_47), ref _ic305[129]);
SetC(GetC(N_304, "fb", ref _ic305[131]), "innerHTML", GetC(ICON_89, "full", ref _ic305[130]), ref _ic305[132]);
SetC(GetC(N_304, "fb", ref _ic305[133]), "title", ((V)("Watch full screen")), ref _ic305[134]);
InvokeC(GetC(N_304, "fb", ref _ic305[135]), "setAttribute", ref _mc306[59], ((V)("aria-label")), ((V)("Watch full screen")));
Call(noProp_54, V.Undef, GetC(N_304, "fb", ref _ic305[136]));
SetC(GetC(N_304, "fb", ref _ic305[137]), "onclick", Fn((V _arrowThis313, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {
return Call(focus_58, V.Undef, (true ? V.True : V.False));
}, 0, "", true), ref _ic305[138]);
SetC(L_47, "_mn", N_304, ref _ic305[139]);
Call(mkUI_90, V.Undef, N_304);
return N_304;
return default;
}, 0, "nodes", false);
ovl_57 = Fn((V _self314, int _argc315, V N_321, V _a318, V _a319, V _a320, V[] _rest316) => {
MC[] _mc324 = _mc;
IC[] _ic323 = _ic;
V ov_322 = default;
if (_self314.IsNullish) _self314 = GlobalV;
if (Truthy(GetC(N_321, "ov", ref _ic323[140]))) {
return GetC(N_321, "ov", ref _ic323[141]);
}
ov_322 = SetC(N_321, "ov", Call(el_55, V.Undef, ((V)("div")), ((V)("position:fixed;left:0;top:0;width:100vw;height:100vh;z-index:2147483000;display:none;pointer-events:auto;overflow:hidden;")), GetC(GV("document", ref _ic323[142]), "body", ref _ic323[143])), ref _ic323[144]);
SetC(N_321, "bd", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:rgba(0,0,0,0);")), ov_322), ref _ic323[145]);
SetC(N_321, "fv", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;")), ov_322), ref _ic323[146]);
SetC(N_321, "gl", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:0;height:0;pointer-events:none;opacity:0;background:linear-gradient(105deg,rgba(255,255,255,0) 40%,rgba(255,255,255,0.3) 50%,rgba(255,255,255,0) 60%);background-size:300% 100%;background-repeat:no-repeat;")), ov_322), ref _ic323[147]);
SetC(N_321, "xb", Call(el_55, V.Undef, ((V)("button")), ((V)("position:absolute;top:22px;right:28px;width:40px;height:40px;border-radius:50%;border:2px solid #8a6420;background:#e2b14a;color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;opacity:0;transition:opacity .3s ease;box-shadow:0 3px 0 rgba(0,0,0,0.45);")), ov_322), ref _ic323[148]);
SetC(GetC(N_321, "xb", ref _ic323[150]), "innerHTML", GetC(ICON_89, "shrink", ref _ic323[149]), ref _ic323[151]);
SetC(GetC(N_321, "xb", ref _ic323[152]), "title", ((V)("Back to the room")), ref _ic323[153]);
InvokeC(GetC(N_321, "xb", ref _ic323[154]), "setAttribute", ref _mc324[60], ((V)("aria-label")), ((V)("Back to the room")));
SetC(GetC(N_321, "xb", ref _ic323[155]), "onclick", Fn((V _arrowThis331, int _argc325, V _a327, V _a328, V _a329, V _a330, V[] _rest326) => {
return Call(focus_58, V.Undef, (false ? V.True : V.False));
}, 0, "", true), ref _ic323[156]);
Call(noProp_54, V.Undef, ov_322);
InvokeC(Arr(((V)("pointermove")), ((V)("pointerdown"))), "forEach", ref _mc324[63], Fn((V _arrowThis339, int _argc332, V ev_338, V _a335, V _a336, V _a337, V[] _rest333) => {
MC[] _mc349 = _mc;
return InvokeC(ov_322, "addEventListener", ref _mc349[62], ev_338, Fn((V _arrowThis346, int _argc340, V _a342, V _a343, V _a344, V _a345, V[] _rest341) => {
MC[] _mc348 = _mc;
IC[] _ic347 = _ic;
SetC(FZ_52, "ctl", InvokeC(GV("performance", ref _ic347[157]), "now", ref _mc348[61]), ref _ic347[158]);
return default;
}, 0, "", true));
}, 1, "", true));
return ov_322;
return default;
}, 1, "ovl", false);
focus_58 = Fn((V _self350, int _argc351, V on_357, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc363 = _mc;
IC[] _ic360 = _ic;
V N_358 = default;
V c_359 = default;
if (_self350.IsNullish) _self350 = GlobalV;
N_358 = (L_47 is var _t361 && !Truthy(_t361) ? _t361 : GetC(L_47, "_mn", ref _ic360[159]));
if (!(Truthy(N_358))) {
return default;
}
on_357 = (!(!(Truthy(on_357))) ? V.True : V.False);
if (Truthy((on_357 is var _t362 && !Truthy(_t362) ? _t362 : (((!(Truthy(SH_50)) || !(Truthy(TH_46))) || !(Truthy(GetC(TH_46, "screen", ref _ic360[160])))) ? V.True : V.False)))) {
return default;
}
if (SEq(on_357, GetC(FZ_52, "on", ref _ic360[161]))) {
return default;
}
SetC(FZ_52, "on", on_357, ref _ic360[162]);
SetC(FZ_52, "last", SetC(FZ_52, "ctl", InvokeC(GV("performance", ref _ic360[163]), "now", ref _mc363[64]), ref _ic360[164]), ref _ic360[165]);
Call(fsApi_59, V.Undef, on_357);
if (Truthy(on_357)) {
V ov_364 = default;
ov_364 = Call(ovl_57, V.Undef, N_358);
SetC(GetC(ov_364, "style", ref _ic360[166]), "display", ((V)("block")), ref _ic360[167]);
SetC(GetC(ov_364, "style", ref _ic360[168]), "opacity", ((V)("1")), ref _ic360[169]);
SetC(FZ_52, "gd", ((V)(0D)), ref _ic360[170]);
SetC(GetC(GetC(N_358, "gl", ref _ic360[171]), "style", ref _ic360[172]), "opacity", ((V)("0")), ref _ic360[173]);
InvokeC(GetC(N_358, "fv", ref _ic360[176]), "appendChild", ref _mc363[65], GetC(GetC(SH_50, "vid", ref _ic360[174]), "root", ref _ic360[175]));
InvokeC(ov_364, "appendChild", ref _mc363[66], GetC(N_358, "ui", ref _ic360[177]));
SetC(GetC(GetC(N_358, "ui", ref _ic360[178]), "style", ref _ic360[179]), "transition", ((V)("opacity .3s ease")), ref _ic360[180]);
SetC(GetC(GetC(N_358, "fb", ref _ic360[181]), "style", ref _ic360[182]), "opacity", ((V)("0")), ref _ic360[183]);
SetC(GetC(GetC(N_358, "fb", ref _ic360[184]), "style", ref _ic360[185]), "pointerEvents", ((V)("none")), ref _ic360[186]);
Call(menu_91, V.Undef, (false ? V.True : V.False));
}
c_359 = GetC(A_20, "ctx", ref _ic360[187]);
if (Truthy(c_359)) {
V t_365 = default;
t_365 = GetC(c_359, "currentTime", ref _ic360[188]);
Call(noise_26, V.Undef, t_365, ((V)(0.5)), Lit(ref _sh[0], _ln[0], ((V)("bandpass")), ((V)((Truthy(on_357) ? 500D : 2600D))), ((V)((Truthy(on_357) ? 3000D : 420D))), ((V)(1.1)), ((V)(0.05)), ((V)(0.22))));
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "focus", false);
fsApi_59 = Fn((V _self366, int _argc367, V on_373, V _a370, V _a371, V _a372, V[] _rest368) => {
MC[] _mc383 = _mc;
IC[] _ic376 = _ic;
if (_self366.IsNullish) _self366 = GlobalV;
try {
V d_374 = default;
V cur_375 = default;
d_374 = GV("document", ref _ic376[189]);
cur_375 = (GetC(d_374, "fullscreenElement", ref _ic376[190]) is var _t377 && Truthy(_t377) ? _t377 : GetC(d_374, "webkitFullscreenElement", ref _ic376[191]));
if (Truthy((on_373 is var _t378 && !Truthy(_t378) ? _t378 : (!(Truthy(cur_375)) ? V.True : V.False)))) {
V r_379 = default;
V f_380 = default;
r_379 = GetC(d_374, "documentElement", ref _ic376[192]);
f_380 = (GetC(r_379, "requestFullscreen", ref _ic376[193]) is var _t381 && Truthy(_t381) ? _t381 : GetC(r_379, "webkitRequestFullscreen", ref _ic376[194]));
if (Truthy(f_380)) {
V p_382 = default;
p_382 = InvokeC(f_380, "call", ref _mc383[67], r_379);
if (Truthy((p_382 is var _t384 && !Truthy(_t384) ? _t384 : GetC(p_382, "catch", ref _ic376[195])))) {
InvokeC(p_382, "catch", ref _mc383[68], Fn((V _arrowThis391, int _argc385, V _a387, V _a388, V _a389, V _a390, V[] _rest386) => {

return default;
}, 0, "", true));
}
}
} else {
if (Truthy(((!(Truthy(on_373)) ? V.True : V.False) is var _t392 && !Truthy(_t392) ? _t392 : cur_375))) {
V f_393 = default;
f_393 = (GetC(d_374, "exitFullscreen", ref _ic376[196]) is var _t394 && Truthy(_t394) ? _t394 : GetC(d_374, "webkitExitFullscreen", ref _ic376[197]));
if (Truthy(f_393)) {
V p_395 = default;
p_395 = InvokeC(f_393, "call", ref _mc383[69], d_374);
if (Truthy((p_395 is var _t396 && !Truthy(_t396) ? _t396 : GetC(p_395, "catch", ref _ic376[198])))) {
InvokeC(p_395, "catch", ref _mc383[70], Fn((V _arrowThis403, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {

return default;
}, 0, "", true));
}
}
}
}
} catch (System.Exception _ex404) {
V e_405 = default;
e_405 = Caught(_ex404);

}
return default;
}, 1, "fsApi", false);
fzOff_60 = Fn((V _self406, int _argc407, V N_413, V _a410, V _a411, V _a412, V[] _rest408) => {
MC[] _mc416 = _mc;
IC[] _ic414 = _ic;
if (_self406.IsNullish) _self406 = GlobalV;
if (Truthy(GetC(N_413, "ov", ref _ic414[199]))) {
SetC(GetC(GetC(N_413, "ov", ref _ic414[200]), "style", ref _ic414[201]), "display", ((V)("none")), ref _ic414[202]);
SetC(GetC(GetC(N_413, "ov", ref _ic414[203]), "style", ref _ic414[204]), "opacity", ((V)("1")), ref _ic414[205]);
}
if (Truthy((SH_50 is var _t415 && !Truthy(_t415) ? _t415 : (!SEq(GetC(GetC(GetC(SH_50, "vid", ref _ic414[206]), "root", ref _ic414[207]), "parentNode", ref _ic414[208]), GetC(N_413, "vh", ref _ic414[209])) ? V.True : V.False)))) {
InvokeC(GetC(N_413, "vh", ref _ic414[212]), "appendChild", ref _mc416[71], GetC(GetC(SH_50, "vid", ref _ic414[210]), "root", ref _ic414[211]));
}
if (!SEq(GetC(GetC(N_413, "ui", ref _ic414[213]), "parentNode", ref _ic414[214]), L_47)) {
InvokeC(L_47, "appendChild", ref _mc416[72], GetC(N_413, "ui", ref _ic414[215]));
}
SetC(GetC(GetC(N_413, "ui", ref _ic414[216]), "style", ref _ic414[217]), "opacity", ((V)("")), ref _ic414[218]);
SetC(GetC(GetC(N_413, "ui", ref _ic414[219]), "style", ref _ic414[220]), "pointerEvents", ((V)("auto")), ref _ic414[221]);
SetC(GetC(GetC(N_413, "ui", ref _ic414[222]), "style", ref _ic414[223]), "transition", ((V)("")), ref _ic414[224]);
return default;
}, 1, "fzOff", false);
fzEnd_61 = Fn((V _self417, int _argc418, V N_424, V _a421, V _a422, V _a423, V[] _rest419) => {
MC[] _mc428 = _mc;
IC[] _ic426 = _ic;
V was_425 = default;
if (_self417.IsNullish) _self417 = GlobalV;
was_425 = (GetC(N_424, "ov", ref _ic426[225]) is var _t427 && !Truthy(_t427) ? _t427 : (!SEqS(GetC(GetC(GetC(N_424, "ov", ref _ic426[226]), "style", ref _ic426[227]), "display", ref _ic426[228]), "none") ? V.True : V.False));
SetC(FZ_52, "on", (false ? V.True : V.False), ref _ic426[229]);
SetC(FZ_52, "p", ((V)(0D)), ref _ic426[230]);
if (!SEq(GetC(GetC(N_424, "ui", ref _ic426[231]), "parentNode", ref _ic426[232]), L_47)) {
InvokeC(L_47, "appendChild", ref _mc428[73], GetC(N_424, "ui", ref _ic426[233]));
}
SetC(GetC(GetC(N_424, "ui", ref _ic426[234]), "style", ref _ic426[235]), "opacity", ((V)("")), ref _ic426[236]);
SetC(GetC(GetC(N_424, "ui", ref _ic426[237]), "style", ref _ic426[238]), "pointerEvents", ((V)("auto")), ref _ic426[239]);
SetC(GetC(GetC(N_424, "ui", ref _ic426[240]), "style", ref _ic426[241]), "transition", ((V)("")), ref _ic426[242]);
if (Truthy(was_425)) {
SetC(InvokeC(GetC(N_424, "ov", ref _ic426[244]), "animate", ref _mc428[74], Arr(Lit(ref _sh[1], _ln[1], ((V)(1D))), Lit(ref _sh[2], _ln[2], ((V)(0D)))), Lit(ref _sh[3], _ln[3], ((V)(450D)), ((V)("ease-out")))), "onfinish", Fn((V _arrowThis435, int _argc429, V _a431, V _a432, V _a433, V _a434, V[] _rest430) => {
IC[] _ic436 = _ic;
if (!(Truthy(GetC(FZ_52, "on", ref _ic436[243])))) {
Call(fzOff_60, V.Undef, N_424);
}
return default;
}, 0, "", true), ref _ic426[245]);
}
return default;
}, 1, "fzEnd", false);
fzStep_63 = Fn((V _self437, int _argc438, V N_444, V now_445, V _a442, V _a443, V[] _rest439) => {
MC[] _mc456 = _mc;
IC[] _ic451 = _ic;
double dt_446 = 0;
V p_447 = default;
double e_448 = 0;
V show_449 = default;
V op_450 = default;
if (_self437.IsNullish) _self437 = GlobalV;
if ((!(Truthy(GetC(FZ_52, "on", ref _ic451[246]))) && SEqN(GetC(FZ_52, "p", ref _ic451[247]), 0D))) {
if (Truthy((GetC(N_444, "ov", ref _ic451[248]) is var _t452 && !Truthy(_t452) ? _t452 : (!SEqS(GetC(GetC(GetC(N_444, "ov", ref _ic451[249]), "style", ref _ic451[250]), "display", ref _ic451[251]), "none") ? V.True : V.False)))) {
Call(fzOff_60, V.Undef, N_444);
}
return ((V)(0D));
}
dt_446 = Min(0.1, Max(0D, ((ToNum(now_445) - ToNum((GetC(FZ_52, "last", ref _ic451[252]) is var _t453 && Truthy(_t453) ? _t453 : now_445))) / 1000D)));
SetC(FZ_52, "last", now_445, ref _ic451[253]);
SetC(FZ_52, "p", Call(cl_17, V.Undef, Add(GetC(FZ_52, "p", ref _ic451[254]), ((V)(((Truthy(GetC(FZ_52, "on", ref _ic451[255])) ? dt_446 : (-dt_446)) / FZD_53))))), ref _ic451[256]);
if ((!(Truthy(GetC(FZ_52, "on", ref _ic451[257]))) && SEqN(GetC(FZ_52, "p", ref _ic451[258]), 0D))) {
Call(fzOff_60, V.Undef, N_444);
return ((V)(0D));
}
p_447 = GetC(FZ_52, "p", ref _ic451[259]);
e_448 = H454(((ToNum(p_447) * ToNum(p_447)) * (3D - (2D * ToNum(p_447)))));
SetC(GetC(GetC(N_444, "bd", ref _ic451[260]), "style", ref _ic451[261]), "background", ((V)(JsStrBuf.Begin().S("rgba(0,0,0,").V(InvokeC(Call(cl_17, V.Undef, ((V)((ToNum(p_447) * 1.4)))), "toFixed", ref _mc456[75], ((V)(3D)))).S(")").End())), ref _ic451[262]);
SetC(GetC(GetC(N_444, "bd", ref _ic451[266]), "style", ref _ic451[267]), "backdropFilter", SetC(GetC(GetC(N_444, "bd", ref _ic451[263]), "style", ref _ic451[264]), "webkitBackdropFilter", ((V)(JsStrBuf.Begin().S("blur(").V(InvokeC(((V)((10D * ToNum(p_447)))), "toFixed", ref _mc456[76], ((V)(1D)))).S("px)").End())), ref _ic451[265]), ref _ic451[268]);
show_449 = ((GetC(FZ_52, "on", ref _ic451[269]) is var _t457 && !Truthy(_t457) ? _t457 : (GtN(p_447, 0.85) ? V.True : V.False)) is var _t461 && !Truthy(_t461) ? _t461 : (((((ToNum(now_445) - ToNum(GetC(FZ_52, "ctl", ref _ic451[270]))) < 2600D) ? V.True : V.False) is var _t459 && Truthy(_t459) ? _t459 : (SH_50 is var _t458 && !Truthy(_t458) ? _t458 : GetC(SH_50, "pause", ref _ic451[271]))) is var _t460 && Truthy(_t460) ? _t460 : (!SEqS(GetC(GetC(GetC(N_444, "menu", ref _ic451[272]), "style", ref _ic451[273]), "display", ref _ic451[274]), "none") ? V.True : V.False)));
op_450 = ((V)((Truthy(show_449) ? "1" : "0")));
if (!SEq(GetC(GetC(GetC(N_444, "xb", ref _ic451[275]), "style", ref _ic451[276]), "opacity", ref _ic451[277]), op_450)) {
SetC(GetC(GetC(N_444, "xb", ref _ic451[278]), "style", ref _ic451[279]), "opacity", op_450, ref _ic451[280]);
SetC(GetC(GetC(N_444, "ui", ref _ic451[281]), "style", ref _ic451[282]), "opacity", op_450, ref _ic451[283]);
SetC(GetC(GetC(N_444, "xb", ref _ic451[287]), "style", ref _ic451[288]), "pointerEvents", SetC(GetC(GetC(N_444, "ui", ref _ic451[284]), "style", ref _ic451[285]), "pointerEvents", ((V)((Truthy(show_449) ? "auto" : "none"))), ref _ic451[286]), ref _ic451[289]);
SetC(GetC(GetC(N_444, "ov", ref _ic451[291]), "style", ref _ic451[292]), "cursor", ((V)((Truthy((show_449 is var _t462 && Truthy(_t462) ? _t462 : (!(Truthy(GetC(FZ_52, "on", ref _ic451[290]))) ? V.True : V.False))) ? "" : "none"))), ref _ic451[293]);
}
if (Truthy((((GetC(FZ_52, "on", ref _ic451[294]) is var _t463 && !Truthy(_t463) ? _t463 : (SEqN(p_447, 1D) ? V.True : V.False)) is var _t464 && !Truthy(_t464) ? _t464 : (!(Truthy(GetC(FZ_52, "gd", ref _ic451[295]))) ? V.True : V.False)) is var _t465 && !Truthy(_t465) ? _t465 : GetC(FZ_52, "box", ref _ic451[296])))) {
V b_466 = default;
SetC(FZ_52, "gd", ((V)(1D)), ref _ic451[297]);
b_466 = GetC(FZ_52, "box", ref _ic451[298]);
Object_assign(GetC(GetC(N_444, "gl", ref _ic451[299]), "style", ref _ic451[300]), Lit(ref _sh[4], _ln[4], ((V)(JsStrBuf.Begin().V(GetI(b_466, 0)).S("px").End())), ((V)(JsStrBuf.Begin().V(GetI(b_466, 1)).S("px").End())), ((V)(JsStrBuf.Begin().V(GetI(b_466, 2)).S("px").End())), ((V)(JsStrBuf.Begin().V(GetI(b_466, 3)).S("px").End()))));
InvokeC(GetC(N_444, "gl", ref _ic451[301]), "animate", ref _mc456[77], Arr(Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)("100% 0"))), Lit(ref _sh[6], _ln[6], ((V)(1D)), ((V)(0.2))), Lit(ref _sh[7], _ln[7], ((V)(0D)), ((V)("0% 0")))), Lit(ref _sh[8], _ln[8], ((V)(950D)), ((V)("ease-out"))));
}
return ((V)(e_448));
return default;
}, 2, "fzStep", false);
theater_64 = Fn((V _self467, int _argc468, V layer_474, V room_475, V info_476, V art_477, V[] _rest469) => {
MC[] _mc488 = _mc;
IC[] _ic478 = _ic;
if (_self467.IsNullish) _self467 = GlobalV;
if (Truthy(art_477)) {
ART_51 = art_477;
}
if ((!(Truthy(layer_474)) || !(Truthy(info_476)))) {
if (Truthy(SH_50)) {
SetC(SH_50, "done", (true ? V.True : V.False), ref _ic478[302]);
Call(stopShow_88, V.Undef);
}
InvokeC(Call(ML_68, V.Undef), "forEach", ref _mc488[78], Fn((V _arrowThis486, int _argc479, V m_485, V _a482, V _a483, V _a484, V[] _rest480) => {
IC[] _ic487 = _ic;
return Call(lsS_71, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(m_485, "id", ref _ic487[303])).End())), V.Null);
}, 1, "", true));
if (Truthy((L_47 is var _t489 && !Truthy(_t489) ? _t489 : GetC(L_47, "_mn", ref _ic478[304])))) {
SetC(GetC(GetC(L_47, "_mn", ref _ic478[305]), "links", ref _ic478[306]), "innerHTML", ((V)("")), ref _ic478[307]);
}
TH_46 = V.Null;
L_47 = (layer_474 is var _t490 && Truthy(_t490) ? _t490 : V.Null);
RM_48 = (room_475 is var _t491 && Truthy(_t491) ? _t491 : V.Null);
prevReady_49 = (false ? V.True : V.False);
return default;
}
L_47 = layer_474;
RM_48 = room_475;
TH_46 = info_476;
Call(nodes_56, V.Undef);
if (Truthy((SH_50 is var _t492 && !Truthy(_t492) ? _t492 : (!(Truthy(GetC(info_476, "ready", ref _ic478[308]))) ? V.True : V.False)))) {
Call(stopShow_88, V.Undef);
}
if (Truthy(((GetC(info_476, "ready", ref _ic478[309]) is var _t493 && !Truthy(_t493) ? _t493 : (!(Truthy(prevReady_49)) ? V.True : V.False)) is var _t494 && !Truthy(_t494) ? _t494 : (!(Truthy(SH_50)) ? V.True : V.False)))) {
Call(play_82, V.Undef);
}
prevReady_49 = GetC(info_476, "ready", ref _ic478[310]);
Call(loop_98, V.Undef);
return default;
}, 4, "theater", false);
centerOf_65 = FnTup((V _self495, int _argc496, V u_502, V fy_503, V _a500, V _a501, V[] _rest497) => {
MC[] _mc505 = _mc;
IC[] _ic507 = _ic;
V n_504 = default;
if (_self495.IsNullish) _self495 = GlobalV;
n_504 = (RM_48 is var _t506 && !Truthy(_t506) ? _t506 : InvokeC(RM_48, "querySelector", ref _mc505[79], ((V)(JsStrBuf.Begin().S("[data-u=\"").V(u_502).S("\"]").End()))));
if (!(Truthy(n_504))) {
return Tup.Of(V.Null);
}
return new Tup(Add(GetC(n_504, "offsetLeft", ref _ic507[311]), ((V)((ToNum(GetC(n_504, "offsetWidth", ref _ic507[312])) / 2D)))), Add(GetC(n_504, "offsetTop", ref _ic507[313]), ((V)((ToNum(GetC(n_504, "offsetHeight", ref _ic507[314])) * ToNum((fy_503.IsNullish ? ((V)(0.5)) : fy_503)))))));
return default;
}, 2, "centerOf", false);
quad_66 = Fn((V _self508, int _argc509, V sc_515, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc530 = _mc;
IC[] _ic517 = _ic;
V m_516 = default;
if (_self508.IsNullish) _self508 = GlobalV;
m_516 = GetC(sc_515, "m", ref _ic517[315]);
return InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(GetC(sc_515, "w", ref _ic517[316]), ((V)(0D))), Arr(GetC(sc_515, "w", ref _ic517[317]), GetC(sc_515, "h", ref _ic517[318])), Arr(((V)(0D)), GetC(sc_515, "h", ref _ic517[319]))), "map", ref _mc530[80], FnTup((V _arrowThis529, int _argc518, V _a520, V _a521, V _a522, V _a523, V[] _rest519) => {
V x_526 = default;
V y_528 = default;
{ V _t524 = ListOf(_a520);
{ V _t525 = GetIdx(_t524, 0D);
x_526 = _t525; }
{ V _t527 = GetIdx(_t524, 1D);
y_528 = _t527; }
}
return new Tup(Add(((V)(((ToNum(GetI(m_516, 0)) * ToNum(x_526)) + (ToNum(GetI(m_516, 2)) * ToNum(y_528))))), GetI(m_516, 4)), Add(((V)(((ToNum(GetI(m_516, 1)) * ToNum(x_526)) + (ToNum(GetI(m_516, 3)) * ToNum(y_528))))), GetI(m_516, 5)));
}, 1, "", true));
return default;
}, 1, "quad", false);
hull_67 = Fn((V _self531, int _argc532, V pts_538, V _a535, V _a536, V _a537, V[] _rest533) => {
MC[] _mc553 = _mc;
V p_539 = default;
V cr_540 = default;
V lo_541 = default;
V up_542 = default;
if (_self531.IsNullish) _self531 = GlobalV;
p_539 = InvokeC(InvokeC(pts_538, "slice", ref _mc553[81]), "sort", ref _mc553[82], Fn((V _arrowThis551, int _argc543, V a_549, V b_550, V _a547, V _a548, V[] _rest544) => {
return (((V)((ToNum(GetI(a_549, 0)) - ToNum(GetI(b_550, 0))))) is var _t552 && Truthy(_t552) ? _t552 : ((V)((ToNum(GetI(a_549, 1)) - ToNum(GetI(b_550, 1))))));
}, 2, "", true));
cr_540 = Fn((V _arrowThis563, int _argc554, V o_560, V a_561, V b_562, V _a559, V[] _rest555) => {
return ((V)((((ToNum(GetI(a_561, 0)) - ToNum(GetI(o_560, 0))) * (ToNum(GetI(b_562, 1)) - ToNum(GetI(o_560, 1)))) - ((ToNum(GetI(a_561, 1)) - ToNum(GetI(o_560, 1))) * (ToNum(GetI(b_562, 0)) - ToNum(GetI(o_560, 0)))))));
}, 3, "", true);
lo_541 = Arr();
up_542 = Arr();
InvokeC(p_539, "forEach", ref _mc553[85], Fn((V _arrowThis571, int _argc564, V q_570, V _a567, V _a568, V _a569, V[] _rest565) => {
MC[] _mc572 = _mc;
while ((GtN(GetLen(lo_541), 1D) && LeN(Call(cr_540, V.Undef, GetIdx(lo_541, (ToNum(GetLen(lo_541)) - 2D)), GetIdx(lo_541, (ToNum(GetLen(lo_541)) - 1D)), q_570), 0D))) {
InvokeC(lo_541, "pop", ref _mc572[83]);
}
PushC(lo_541, ref _mc572[84], q_570);
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(p_539, "slice", ref _mc553[88]), "reverse", ref _mc553[89]), "forEach", ref _mc553[90], Fn((V _arrowThis580, int _argc573, V q_579, V _a576, V _a577, V _a578, V[] _rest574) => {
MC[] _mc581 = _mc;
while ((GtN(GetLen(up_542), 1D) && LeN(Call(cr_540, V.Undef, GetIdx(up_542, (ToNum(GetLen(up_542)) - 2D)), GetIdx(up_542, (ToNum(GetLen(up_542)) - 1D)), q_579), 0D))) {
InvokeC(up_542, "pop", ref _mc581[86]);
}
PushC(up_542, ref _mc581[87], q_579);
return default;
}, 1, "", true));
return InvokeC(InvokeC(lo_541, "slice", ref _mc553[92], ((V)(0D)), ((V)((-1D)))), "concat", ref _mc553[93], InvokeC(up_542, "slice", ref _mc553[91], ((V)(0D)), ((V)((-1D)))));
return default;
}, 1, "hull", false);
unlocked_75 = Fn((V _self582, int _argc583, V _a585, V _a586, V _a587, V _a588, V[] _rest584) => {
MC[] _mc603 = _mc;
IC[] _ic590 = _ic;
V tr_589 = default;
if (_self582.IsNullish) _self582 = GlobalV;
tr_589 = ((TH_46 is var _t591 && !Truthy(_t591) ? _t591 : GetC(TH_46, "tier", ref _ic590[320])) is var _t592 && Truthy(_t592) ? _t592 : ((V)(1D)));
return InvokeC(Call(ML_68, V.Undef), "filter", ref _mc603[94], Fn((V _arrowThis600, int _argc593, V m_599, V _a596, V _a597, V _a598, V[] _rest594) => {
IC[] _ic601 = _ic;
return (GetC(m_599, "mk", ref _ic601[321]) is var _t602 && !Truthy(_t602) ? _t602 : (Le(GetC(m_599, "tier", ref _ic601[322]), tr_589) ? V.True : V.False));
}, 1, "", true));
return default;
}, 0, "unlocked", false);
pickMv_76 = Fn((V _self604, int _argc605, V id_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc624 = _mc;
V A_612 = default;
V w_613 = default;
if (_self604.IsNullish) _self604 = GlobalV;
A_612 = Call(unlocked_75, V.Undef);
if (!(Truthy(GetLen(A_612)))) {
return AdMv_69;
}
w_613 = (id_611 is var _t614 && Truthy(_t614) ? _t614 : Call(lsG_70, V.Undef, ((V)("mn.pick"))));
return (InvokeC(A_612, "find", ref _mc624[95], Fn((V _arrowThis622, int _argc615, V m_621, V _a618, V _a619, V _a620, V[] _rest616) => {
IC[] _ic623 = _ic;
return (SEq(GetC(m_621, "id", ref _ic623[323]), w_613) ? V.True : V.False);
}, 1, "", true)) is var _t625 && Truthy(_t625) ? _t625 : GetIdx(A_612, (ToNum(GetLen(A_612)) - 1D)));
return default;
}, 1, "pickMv", false);
mkFilm_77 = Fn((V _self626, int _argc627, V mv_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc639 = _mc;
IC[] _ic640 = _ic;
V root_634 = default;
V st_635 = default;
V F_636 = default;
V LK_637 = default;
if (_self626.IsNullish) _self626 = GlobalV;
root_634 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;transform-origin:0 0;overflow:hidden;background:#05030a;border-radius:1px;")));
st_635 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;transform-origin:0 0;overflow:hidden;")), root_634);
F_636 = InvokeC(mv_633, "mk", ref _mc639[96], (ART_51 is var _t638 && Truthy(_t638) ? _t638 : NewObj(0).V));
InvokeC(st_635, "appendChild", ref _mc639[97], GetC(F_636, "root", ref _ic640[324]));
LK_637 = InvokeC(GetC(GV("window", ref _ic640[327]), "SquadMovies", ref _ic640[328]), "look", ref _mc639[98], ((TH_46 is var _t641 && !Truthy(_t641) ? _t641 : GetC(TH_46, "tier", ref _ic640[325])) is var _t642 && Truthy(_t642) ? _t642 : ((V)(1D))), st_635, GetC(F_636, "root", ref _ic640[326]));
return Lit(ref _sh[9], _ln[9], root_634, st_635, Fn((V _arrowThis650, int _argc643, V t_649, V _a646, V _a647, V _a648, V[] _rest644) => {
MC[] _mc652 = _mc;
IC[] _ic653 = _ic;
V o_651 = default;
o_651 = InvokeC(F_636, "upd", ref _mc652[99], t_649);
InvokeC(LK_637, "upd", ref _mc652[101], InvokeC(GV("performance", ref _ic653[329]), "now", ref _mc652[100]));
return o_651;
return default;
}, 1, "upd", true));
return default;
}, 1, "mkFilm", false);
mkBus_78 = Fn((V _self654, int _argc655, V c_661, V mv_662, V _a659, V _a660, V[] _rest656) => {
MC[] _mc664 = _mc;
IC[] _ic665 = _ic;
V g_663 = default;
if (_self654.IsNullish) _self654 = GlobalV;
g_663 = InvokeC(c_661, "createGain", ref _mc664[102]);
if (Truthy(GetC(mv_662, "old", ref _ic665[330]))) {
V hp_666 = default;
V lp_667 = default;
hp_666 = InvokeC(c_661, "createBiquadFilter", ref _mc664[103]);
lp_667 = InvokeC(c_661, "createBiquadFilter", ref _mc664[104]);
SetC(hp_666, "type", ((V)("highpass")), ref _ic665[331]);
SetC(GetC(hp_666, "frequency", ref _ic665[332]), "value", ((V)(180D)), ref _ic665[333]);
SetC(lp_667, "type", ((V)("lowpass")), ref _ic665[334]);
SetC(GetC(lp_667, "frequency", ref _ic665[335]), "value", ((V)(3400D)), ref _ic665[336]);
InvokeC(g_663, "connect", ref _mc664[105], hp_666);
InvokeC(hp_666, "connect", ref _mc664[106], lp_667);
InvokeC(lp_667, "connect", ref _mc664[107], GetC(A_20, "out", ref _ic665[337]));
SetC(g_663, "_ch", Arr(hp_666, lp_667), ref _ic665[338]);
} else {
InvokeC(g_663, "connect", ref _mc664[108], GetC(A_20, "out", ref _ic665[339]));
}
return g_663;
return default;
}, 2, "mkBus", false);
killBus_79 = Fn((V _self668, int _argc669, V b_675, V _a672, V _a673, V _a674, V[] _rest670) => {
MC[] _mc678 = _mc;
IC[] _ic677 = _ic;
V c_676 = default;
if (_self668.IsNullish) _self668 = GlobalV;
c_676 = GetC(A_20, "ctx", ref _ic677[340]);
if ((!(Truthy(b_675)) || !(Truthy(c_676)))) {
return default;
}
InvokeC(GetC(b_675, "gain", ref _ic677[342]), "setTargetAtTime", ref _mc678[109], ((V)(0.0001)), GetC(c_676, "currentTime", ref _ic677[341]), ((V)(0.06)));
Call(GV("setTimeout", ref _ic677[345]), V.Undef, Fn((V _arrowThis706, int _argc700, V _a702, V _a703, V _a704, V _a705, V[] _rest701) => {
MC[] _mc707 = _mc;
IC[] _ic716 = _ic;
try {
InvokeC(b_675, "disconnect", ref _mc707[113]);
InvokeC((GetC(b_675, "_ch", ref _ic716[344]) is var _t717 && Truthy(_t717) ? _t717 : Arr()), "forEach", ref _mc707[115], Fn((V _arrowThis714, int _argc708, V n_693, V _a711, V _a712, V _a713, V[] _rest709) => {
MC[] _mc715 = _mc;
return InvokeC(n_693, "disconnect", ref _mc715[114]);
}, 1, "", true));
} catch (System.Exception _ex718) {
V e_699 = default;
e_699 = Caught(_ex718);

}
return default;
}, 0, "", true), ((V)(600D)));
return default;
}, 1, "killBus", false);
idxOf_80 = Fn((V _self719, int _argc720, V mv_726, V t_727, V _a724, V _a725, V[] _rest721) => {
MC[] _mc731 = _mc;
IC[] _ic730 = _ic;
V R_728 = default;
double i_729 = 0;
if (_self719.IsNullish) _self719 = GlobalV;
if (Truthy(GetC(mv_726, "ad", ref _ic730[346]))) {
return ((V)(0D));
}
R_728 = InvokeC(GetC(GV("window", ref _ic730[347]), "SquadMovies", ref _ic730[348]), "record", ref _mc731[116], mv_726);
i_729 = 0D;
while ((Lt(((V)(i_729)), GetLen(R_728)) && LtN(GetI(GetIdx(R_728, i_729), 0), (ToNum(t_727) - 0.001)))) {
i_729++;
}
return ((V)(i_729));
return default;
}, 2, "idxOf", false);
savePos_81 = Fn((V _self732, int _argc733, V s_739, V _a736, V _a737, V _a738, V[] _rest734) => {
MC[] _mc743 = _mc;
IC[] _ic741 = _ic;
V m_740 = default;
if (_self732.IsNullish) _self732 = GlobalV;
if (Truthy(((!(Truthy(s_739)) ? V.True : V.False) is var _t742 && Truthy(_t742) ? _t742 : GetC(GetC(s_739, "mv", ref _ic741[349]), "ad", ref _ic741[350])))) {
return default;
}
m_740 = GetC(s_739, "mt", ref _ic741[351]);
Call(lsS_71, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(GetC(s_739, "mv", ref _ic741[352]), "id", ref _ic741[353])).End())), (((!(Truthy(GetC(s_739, "done", ref _ic741[354]))) && GtN(m_740, 2D)) && LtN(m_740, (ToNum(GetC(GetC(s_739, "mv", ref _ic741[355]), "dur", ref _ic741[356])) - 3D))) ? InvokeC(m_740, "toFixed", ref _mc743[117], ((V)(1D))) : V.Null));
return default;
}, 1, "savePos", false);
play_82 = Fn((V _self744, int _argc745, V id_751, V _a748, V _a749, V _a750, V[] _rest746) => {
MC[] _mc759 = _mc;
IC[] _ic756 = _ic;
V mv_752 = default;
double pos_753 = 0;
V c_754 = default;
V N_755 = default;
if (_self744.IsNullish) _self744 = GlobalV;
if (((!(Truthy(TH_46)) || !(Truthy(GetC(TH_46, "synced", ref _ic756[357])))) || !(Truthy(L_47)))) {
return default;
}
mv_752 = Call(pickMv_76, V.Undef, id_751);
if (Truthy(SH_50)) {
Call(stopShow_88, V.Undef, (true ? V.True : V.False));
}
Call(stopJam_42, V.Undef);
if (!(Truthy(GetC(mv_752, "ad", ref _ic756[358])))) {
Call(lsS_71, V.Undef, ((V)("mn.pick")), GetC(mv_752, "id", ref _ic756[359]));
}
pos_753 = (Truthy(GetC(mv_752, "ad", ref _ic756[361])) ? 0D : ToNum((Call(lsG_70, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(mv_752, "id", ref _ic756[360])).End()))) is var _t757 && Truthy(_t757) ? _t757 : ((V)(0D)))));
if (!(((pos_753 > 2D) && (pos_753 < (ToNum(GetC(mv_752, "dur", ref _ic756[362])) - 3D))))) {
pos_753 = 0D;
}
c_754 = Call(ac_22, V.Undef);
N_755 = Call(nodes_56, V.Undef);
SH_50 = Lit(ref _sh[10], _ln[10], mv_752, (Truthy(GetC(mv_752, "ad", ref _ic756[363])) ? Call(mkVideo_95, V.Undef, (ART_51 is var _t758 && Truthy(_t758) ? _t758 : NewObj(0).V)) : Call(mkFilm_77, V.Undef, mv_752)), ((V)((pos_753 - DIM_9))), ((V)(0D)), (false ? V.True : V.False), InvokeC(GV("performance", ref _ic756[364]), "now", ref _mc759[118]), (false ? V.True : V.False), ((V)(0D)), V.Null, ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((NumTruthy(pos_753) ? JsStrBuf.Begin().S("Resuming at ").V(Call(fmt_72, V.Undef, ((V)(pos_753)))).End() : ""))), ((V)(3D)));
InvokeC((Truthy((GetC(FZ_52, "on", ref _ic756[369]) is var _t760 && !Truthy(_t760) ? _t760 : GetC(N_755, "fv", ref _ic756[370]))) ? GetC(N_755, "fv", ref _ic756[367]) : GetC(N_755, "vh", ref _ic756[368])), "appendChild", ref _mc759[119], GetC(GetC(SH_50, "vid", ref _ic756[365]), "root", ref _ic756[366]));
if (Truthy(c_754)) {
V t_761 = default;
SetC(SH_50, "bus", Call(mkBus_78, V.Undef, c_754, mv_752), ref _ic756[371]);
CUR_21 = GetC(SH_50, "bus", ref _ic756[372]);
t_761 = GetC(c_754, "currentTime", ref _ic756[373]);
Call(noise_26, V.Undef, t_761, ((V)(1.1)), Lit(ref _sh[11], _ln[11], ((V)("lowpass")), ((V)(1400D)), ((V)(160D)), ((V)(0.06)), ((V)(0.3))));
Call(noise_26, V.Undef, ((V)((ToNum(Add(t_761, ((V)(DIM_9)))) - 0.18))), ((V)(0.03)), Lit(ref _sh[12], _ln[12], ((V)("bandpass")), ((V)(3200D)), ((V)(2D)), ((V)(0.25))));
if (Truthy(GetC(mv_752, "ad", ref _ic756[374]))) {
Call(adAudio_93, V.Undef, Add(t_761, ((V)(DIM_9))));
}
CUR_21 = V.Null;
SetC(SH_50, "a0", ((V)((ToNum(t_761) - ToNum(GetC(SH_50, "mt", ref _ic756[375]))))), ref _ic756[376]);
SetC(SH_50, "ei", Call(idxOf_80, V.Undef, mv_752, ((V)(pos_753))), ref _ic756[377]);
}
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "play", false);
setPause_83 = Fn((V _self762, int _argc763, V p_769, V _a766, V _a767, V _a768, V[] _rest764) => {
MC[] _mc774 = _mc;
IC[] _ic771 = _ic;
V c_770 = default;
if (_self762.IsNullish) _self762 = GlobalV;
if (Truthy((((!(Truthy(SH_50)) ? V.True : V.False) is var _t772 && Truthy(_t772) ? _t772 : GetC(SH_50, "done", ref _ic771[378])) is var _t773 && Truthy(_t773) ? _t773 : (SEq(GetC(SH_50, "pause", ref _ic771[379]), (!(!(Truthy(p_769))) ? V.True : V.False)) ? V.True : V.False)))) {
return default;
}
SetC(SH_50, "pause", (!(!(Truthy(p_769))) ? V.True : V.False), ref _ic771[380]);
c_770 = GetC(A_20, "ctx", ref _ic771[381]);
if (Truthy(p_769)) {
Call(killBus_79, V.Undef, GetC(SH_50, "bus", ref _ic771[382]));
SetC(SH_50, "bus", V.Null, ref _ic771[383]);
Call(savePos_81, V.Undef, SH_50);
} else {
SetC(SH_50, "last", InvokeC(GV("performance", ref _ic771[384]), "now", ref _mc774[120]), ref _ic771[385]);
if (Truthy((c_770 is var _t775 && !Truthy(_t775) ? _t775 : (!(Truthy(GetC(GetC(SH_50, "mv", ref _ic771[386]), "ad", ref _ic771[387]))) ? V.True : V.False)))) {
Call(ac_22, V.Undef);
SetC(SH_50, "bus", Call(mkBus_78, V.Undef, c_770, GetC(SH_50, "mv", ref _ic771[388])), ref _ic771[389]);
SetC(SH_50, "a0", ((V)((ToNum(GetC(c_770, "currentTime", ref _ic771[390])) - ToNum(GetC(SH_50, "mt", ref _ic771[391]))))), ref _ic771[392]);
SetC(SH_50, "ei", Call(idxOf_80, V.Undef, GetC(SH_50, "mv", ref _ic771[393]), ((V)(Max(0D, ToNum(GetC(SH_50, "mt", ref _ic771[394])))))), ref _ic771[395]);
}
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "setPause", false);
sched_84 = Fn((V _self776, int _argc777, V s_783, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc788 = _mc;
IC[] _ic787 = _ic;
V c_784 = default;
V R_785 = default;
V ah_786 = default;
if (_self776.IsNullish) _self776 = GlobalV;
c_784 = GetC(A_20, "ctx", ref _ic787[396]);
R_785 = InvokeC(GetC(GV("window", ref _ic787[398]), "SquadMovies", ref _ic787[399]), "record", ref _mc788[121], GetC(s_783, "mv", ref _ic787[397]));
if (!SEqS(GetC(c_784, "state", ref _ic787[400]), "running")) {
while ((Lt(GetC(s_783, "ei", ref _ic787[401]), GetLen(R_785)) && Lt(GetI(GetK(R_785, GetC(s_783, "ei", ref _ic787[402])), 0), GetC(s_783, "mt", ref _ic787[403])))) {
IncM(s_783, "ei", 1D, false);
}
SetC(s_783, "a0", ((V)((ToNum(GetC(c_784, "currentTime", ref _ic787[404])) - ToNum(GetC(s_783, "mt", ref _ic787[405]))))), ref _ic787[406]);
return default;
}
if ((System.Math.Abs(((ToNum(GetC(c_784, "currentTime", ref _ic787[407])) - ToNum(GetC(s_783, "a0", ref _ic787[408]))) - ToNum(GetC(s_783, "mt", ref _ic787[409])))) > 0.12)) {
SetC(s_783, "a0", ((V)((ToNum(GetC(c_784, "currentTime", ref _ic787[410])) - ToNum(GetC(s_783, "mt", ref _ic787[411]))))), ref _ic787[412]);
}
ah_786 = Add(GetC(s_783, "mt", ref _ic787[413]), ((V)(0.3)));
CUR_21 = GetC(s_783, "bus", ref _ic787[414]);
while ((Lt(GetC(s_783, "ei", ref _ic787[415]), GetLen(R_785)) && Lt(GetI(GetK(R_785, GetC(s_783, "ei", ref _ic787[416])), 0), ah_786))) {
V r_789 = default;
V w_790 = default;
double at_791 = 0;
r_789 = GetIdx(R_785, IncM(s_783, "ei", 1D, false));
w_790 = Add(GetC(s_783, "a0", ref _ic787[417]), GetI(r_789, 0));
if (LtN(w_790, (ToNum(GetC(c_784, "currentTime", ref _ic787[418])) - 0.05))) {
continue;
}
at_791 = Max(ToNum(w_790), ToNum(GetC(c_784, "currentTime", ref _ic787[419])));
if (SEqS(GetI(r_789, 1), "t")) {
Call(tone_25, V.Undef, ((V)(at_791)), GetI(r_789, 2), GetI(r_789, 3), GetI(r_789, 4));
} else {
Call(noise_26, V.Undef, ((V)(at_791)), GetI(r_789, 2), GetI(r_789, 3));
}
}
CUR_21 = V.Null;
return default;
}, 1, "sched", false);
cues_85 = Fn((V _self792, int _argc793, V m0_799, V m1_800, V _a797, V _a798, V[] _rest794) => {
MC[] _mc822 = _mc;
IC[] _ic802 = _ic;
V C_801 = default;
if (_self792.IsNullish) _self792 = GlobalV;
C_801 = (SH_50 is var _t803 && !Truthy(_t803) ? _t803 : GetC(GetC(SH_50, "mv", ref _ic802[420]), "cues", ref _ic802[421]));
if ((!(Truthy(C_801)) || ((ToNum(m1_800) - ToNum(m0_799)) > 1D))) {
return default;
}
InvokeC(C_801, "forEach", ref _mc822[122], Fn((V _arrowThis819, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
V t_812 = default;
V k_814 = default;
V a1_816 = default;
V a2_818 = default;
{ V _t810 = ListOf(_a806);
{ V _t811 = GetIdx(_t810, 0D);
t_812 = _t811; }
{ V _t813 = GetIdx(_t810, 1D);
k_814 = _t813; }
{ V _t815 = GetIdx(_t810, 2D);
a1_816 = _t815; }
{ V _t817 = GetIdx(_t810, 3D);
a2_818 = _t817; }
}
if ((Gt(t_812, m0_799) && Le(t_812, m1_800))) {
if (SEqS(k_814, "confetti")) {
Call(confetti_87, V.Undef);
} else {
if (SEqS(k_814, "pop")) {
Call(popOut_86, V.Undef, a1_816, a2_818);
} else {
if (Truthy(REACT_73)) {
try {
Call(REACT_73, V.Undef, k_814);
} catch (System.Exception _ex820) {
V e_821 = default;
e_821 = Caught(_ex820);

}
}
}
}
}
return default;
}, 1, "", true));
return default;
}, 2, "cues", false);
popOut_86 = Fn((V _self823, int _argc824, V key_830, V x_831, V _a828, V _a829, V[] _rest825) => {
MC[] _mc873 = _mc;
IC[] _ic844 = _ic;
V sc_832 = default;
Tup q_833 = default;
double u_834 = 0;
V px_835 = default;
V py_836 = default;
double hs_837 = 0;
double sz_838 = 0;
double cx_839 = 0;
double dx_840 = 0;
V f_841 = default;
V im_842 = default;
V C_843 = default;
if (_self823.IsNullish) _self823 = GlobalV;
sc_832 = (TH_46 is var _t845 && !Truthy(_t845) ? _t845 : GetC(TH_46, "screen", ref _ic844[422]));
if (Truthy(((((!(Truthy(sc_832)) || !(Truthy(L_47))) ? V.True : V.False) is var _t846 && Truthy(_t846) ? _t846 : GetC(FZ_52, "on", ref _ic844[423])) is var _t847 && Truthy(_t847) ? _t847 : (!(Truthy(key_830)) ? V.True : V.False)))) {
return default;
}
q_833 = CallT(quad_66, V.Undef, sc_832);
u_834 = Max(0D, Min(1D, (ToNum((x_831.IsNullish ? ((V)(160D)) : x_831)) / 320D)));
px_835 = Add(GetI(q_833.Get(0), 0), ((V)(((ToNum(GetI(q_833.Get(1), 0)) - ToNum(GetI(q_833.Get(0), 0))) * u_834))));
py_836 = Add(GetI(q_833.Get(0), 1), ((V)(((ToNum(GetI(q_833.Get(1), 1)) - ToNum(GetI(q_833.Get(0), 1))) * u_834))));
hs_837 = Hypot((ToNum(GetI(q_833.Get(3), 0)) - ToNum(GetI(q_833.Get(0), 0))), (ToNum(GetI(q_833.Get(3), 1)) - ToNum(GetI(q_833.Get(0), 1))));
sz_838 = Max(40D, (hs_837 * 0.8));
cx_839 = (ToNum(Add(GetI(q_833.Get(0), 0), GetI(q_833.Get(2), 0))) / 2D);
dx_840 = ((cx_839 - ToNum(px_835)) * 0.25);
f_841 = Fn((V _arrowThis855, int _argc848, V v_854, V _a851, V _a852, V _a853, V[] _rest849) => {
MC[] _mc856 = _mc;
return InvokeC(v_854, "toFixed", ref _mc856[123], ((V)(0D)));
}, 1, "", true);
im_842 = Call(el_55, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_841, V.Undef, ((V)((ToNum(px_835) - (sz_838 / 2D)))))).S("px;top:").V(Call(f_841, V.Undef, ((V)((ToNum(py_836) - (sz_838 * 0.94)))))).S("px;width:").V(Call(f_841, V.Undef, ((V)(sz_838)))).S("px;height:").V(Call(f_841, V.Undef, ((V)(sz_838)))).S("px;transform-origin:50% 94%;pointer-events:none;opacity:0;filter:drop-shadow(0 0 3px rgba(150,240,255,0.95)) drop-shadow(0 8px 6px rgba(0,0,0,0.35));").End())), L_47);
SetC(im_842, "alt", ((V)("")), ref _ic844[424]);
SetC(im_842, "onerror", Fn((V _arrowThis863, int _argc857, V _a859, V _a860, V _a861, V _a862, V[] _rest858) => {
MC[] _mc864 = _mc;
return InvokeC(im_842, "remove", ref _mc864[124]);
}, 0, "", true), ref _ic844[425]);
SetC(im_842, "src", ((V)(JsStrBuf.Begin().S("export/tripo/").V(key_830).S("/").V(key_830).S("-front.svg").End())), ref _ic844[426]);
SetC(InvokeC(im_842, "animate", ref _mc873[126], Arr(Lit(ref _sh[13], _ln[13], ((V)(JsStrBuf.Begin().S("translate(0px,").V(Call(f_841, V.Undef, ((V)((sz_838 * 0.55))))).S("px) scale(0.45)").End())), ((V)(0D))), Lit(ref _sh[14], _ln[14], ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_841, V.Undef, ((V)((dx_840 * 0.3))))).S("px,").V(Call(f_841, V.Undef, ((V)(((-sz_838) * 0.2))))).S("px) scale(1.05) rotate(-8deg)").End())), ((V)(1D)), ((V)(0.18)), ((V)("ease-out"))), Lit(ref _sh[15], _ln[15], ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_841, V.Undef, ((V)((dx_840 * 0.7))))).S("px,").V(Call(f_841, V.Undef, ((V)(((-sz_838) * 0.42))))).S("px) scale(1.15) rotate(8deg)").End())), ((V)(1D)), ((V)(0.5))), Lit(ref _sh[16], _ln[16], ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_841, V.Undef, ((V)(dx_840)))).S("px,").V(Call(f_841, V.Undef, ((V)(((-sz_838) * 0.3))))).S("px) scale(1.08) rotate(-3deg)").End())), ((V)(1D)), ((V)(0.78)), ((V)("ease-in"))), Lit(ref _sh[17], _ln[17], ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_841, V.Undef, ((V)((dx_840 * 0.4))))).S("px,").V(Call(f_841, V.Undef, ((V)((sz_838 * 0.7))))).S("px) scale(0.5)").End())), ((V)(0D)))), Lit(ref _sh[18], _ln[18], ((V)(1650D)), ((V)(380D)), ((V)("ease-in-out")), ((V)("both")))), "onfinish", Fn((V _arrowThis871, int _argc865, V _a867, V _a868, V _a869, V _a870, V[] _rest866) => {
MC[] _mc872 = _mc;
return InvokeC(im_842, "remove", ref _mc872[125]);
}, 0, "", true), ref _ic844[427]);
InvokeC(Arr(((V)(380D)), ((V)(1880D))), "forEach", ref _mc873[129], Fn((V _arrowThis881, int _argc874, V dl_880, V _a877, V _a878, V _a879, V[] _rest875) => {
MC[] _mc891 = _mc;
IC[] _ic892 = _ic;
V rg_882 = default;
rg_882 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_841, V.Undef, ((V)((ToNum(px_835) - (sz_838 * 0.4)))))).S("px;top:").V(Call(f_841, V.Undef, ((V)((ToNum(py_836) - (sz_838 * 0.08)))))).S("px;width:").V(Call(f_841, V.Undef, ((V)((sz_838 * 0.8))))).S("px;height:").V(Call(f_841, V.Undef, ((V)((sz_838 * 0.16))))).S("px;border-radius:50%;border:2px solid rgba(160,240,255,0.95);box-sizing:border-box;box-shadow:0 0 10px rgba(140,230,255,0.8);pointer-events:none;opacity:0;").End())), L_47);
SetC(InvokeC(rg_882, "animate", ref _mc891[128], Arr(Lit(ref _sh[19], _ln[19], ((V)("scale(0.3)")), ((V)(0.95))), Lit(ref _sh[20], _ln[20], ((V)("scale(1.6)")), ((V)(0D)))), Lit(ref _sh[21], _ln[21], ((V)(700D)), dl_880, ((V)("ease-out")), ((V)("both")))), "onfinish", Fn((V _arrowThis889, int _argc883, V _a885, V _a886, V _a887, V _a888, V[] _rest884) => {
MC[] _mc890 = _mc;
return InvokeC(rg_882, "remove", ref _mc890[127]);
}, 0, "", true), ref _ic892[428]);
return default;
}, 1, "", true));
C_843 = Arr(((V)("#ffffff")), ((V)("#a6f4ff")), ((V)("#ffd66b")), ((V)("#ff8fb8")));
{
double i_893 = 0;
i_893 = 0D;
while (true) {
if (!((i_893 < 14D))) break;
V p_895 = default;
double a_896 = 0;
double sp_897 = 0;
p_895 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(Call(f_841, V.Undef, px_835)).S("px;top:").V(Call(f_841, V.Undef, py_836)).S("px;width:4px;height:4px;border-radius:50%;background:").V(GetIdx(C_843, (i_893 % 4D))).S(";box-shadow:0 0 4px ").V(GetIdx(C_843, (i_893 % 4D))).S(";pointer-events:none;opacity:0;").End())), L_47);
a_896 = (System.Math.PI + (ToNum(InvokeC(GV("Math", ref _ic844[429]), "random", ref _mc873[130])) * System.Math.PI));
sp_897 = (sz_838 * (0.3 + (ToNum(InvokeC(GV("Math", ref _ic844[430]), "random", ref _mc873[131])) * 0.5)));
SetC(InvokeC(p_895, "animate", ref _mc873[134], Arr(Lit(ref _sh[22], _ln[22], ((V)("translate(0,0) scale(1)")), ((V)(1D))), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("translate(").V(Call(f_841, V.Undef, ((V)((FdLibm.Cos(a_896) * sp_897))))).S("px,").V(Call(f_841, V.Undef, ((V)(((FdLibm.Sin(a_896) * sp_897) * 0.8))))).S("px) scale(0.3)").End())), ((V)(0D)))), Lit(ref _sh[24], _ln[24], ((V)((600D + (ToNum(InvokeC(GV("Math", ref _ic844[431]), "random", ref _mc873[133])) * 300D)))), ((V)(400D)), ((V)("ease-out")), ((V)("both")))), "onfinish", Fn((V _arrowThis904, int _argc898, V _a900, V _a901, V _a902, V _a903, V[] _rest899) => {
MC[] _mc905 = _mc;
return InvokeC(p_895, "remove", ref _mc905[132]);
}, 0, "", true), ref _ic844[432]);
i_893++;
}
}
return default;
}, 2, "popOut", false);
confetti_87 = Fn((V _self906, int _argc907, V _a909, V _a910, V _a911, V _a912, V[] _rest908) => {
MC[] _mc933 = _mc;
IC[] _ic919 = _ic;
V sc_913 = default;
Tup q_914 = default;
double cx_915 = 0;
double cy_916 = 0;
V H_917 = default;
V C_918 = default;
if (_self906.IsNullish) _self906 = GlobalV;
sc_913 = (TH_46 is var _t920 && !Truthy(_t920) ? _t920 : GetC(TH_46, "screen", ref _ic919[433]));
if ((!(Truthy(sc_913)) || !(Truthy(L_47)))) {
return default;
}
q_914 = CallT(quad_66, V.Undef, sc_913);
cx_915 = (ToNum(Add(GetI(q_914.Get(0), 0), GetI(q_914.Get(2), 0))) / 2D);
cy_916 = (ToNum(Add(GetI(q_914.Get(0), 1), GetI(q_914.Get(2), 1))) / 2D);
H_917 = (GetC(L_47, "offsetHeight", ref _ic919[434]) is var _t921 && Truthy(_t921) ? _t921 : ((V)(393D)));
C_918 = Arr(((V)("#ffd66b")), ((V)("#ff8fb8")), ((V)("#8fe8ff")), ((V)("#a6f06a")), ((V)("#c9a6ff")), ((V)("#ffb36b")));
{
double i_922 = 0;
i_922 = 0D;
while (true) {
if (!((i_922 < 70D))) break;
double w_924 = 0;
V p_925 = default;
double a_926 = 0;
double sp_927 = 0;
double dx_928 = 0;
double up_929 = 0;
double fall_930 = 0;
double d_931 = 0;
double r_932 = 0;
w_924 = (4D + (ToNum(InvokeC(GV("Math", ref _ic919[435]), "random", ref _mc933[135])) * 5D));
p_925 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").V(InvokeC(((V)(cx_915)), "toFixed", ref _mc933[136], ((V)(0D)))).S("px;top:").V(InvokeC(((V)(cy_916)), "toFixed", ref _mc933[137], ((V)(0D)))).S("px;width:").V(InvokeC(((V)(w_924)), "toFixed", ref _mc933[138], ((V)(1D)))).S("px;height:").V(InvokeC(((V)((w_924 * 0.55))), "toFixed", ref _mc933[139], ((V)(1D)))).S("px;border-radius:1px;background:").V(GetIdx(C_918, (i_922 % 6D))).S(";pointer-events:none;").End())), L_47);
a_926 = ((ToNum(InvokeC(GV("Math", ref _ic919[436]), "random", ref _mc933[140])) * System.Math.PI) * 2D);
sp_927 = (80D + (ToNum(InvokeC(GV("Math", ref _ic919[437]), "random", ref _mc933[141])) * 260D));
dx_928 = (FdLibm.Cos(a_926) * sp_927);
up_929 = ((((-System.Math.Abs(FdLibm.Sin(a_926))) * sp_927) * 0.6) - 40D);
fall_930 = ((ToNum(H_917) - cy_916) + 40D);
d_931 = (2600D + (ToNum(InvokeC(GV("Math", ref _ic919[438]), "random", ref _mc933[142])) * 2200D));
r_932 = ((ToNum(InvokeC(GV("Math", ref _ic919[439]), "random", ref _mc933[143])) - 0.5) * 1400D);
SetC(InvokeC(p_925, "animate", ref _mc933[151], Arr(Lit(ref _sh[25], _ln[25], ((V)("translate(0,0) rotate(0deg)")), ((V)(1D))), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((dx_928 * 0.7))), "toFixed", ref _mc933[145], ((V)(0D)))).S("px,").V(InvokeC(((V)(up_929)), "toFixed", ref _mc933[146], ((V)(0D)))).S("px) rotate(").V(InvokeC(((V)((r_932 * 0.3))), "toFixed", ref _mc933[147], ((V)(0D)))).S("deg)").End())), ((V)(1D)), ((V)(0.25))), Lit(ref _sh[27], _ln[27], ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((dx_928 + (FdLibm.Sin((a_926 * 5D)) * 30D)))), "toFixed", ref _mc933[148], ((V)(0D)))).S("px,").V(InvokeC(((V)(fall_930)), "toFixed", ref _mc933[149], ((V)(0D)))).S("px) rotate(").V(InvokeC(((V)(r_932)), "toFixed", ref _mc933[150], ((V)(0D)))).S("deg)").End())), ((V)(0.85)))), Lit(ref _sh[28], _ln[28], ((V)(d_931)), ((V)("cubic-bezier(.2,.6,.4,1)")))), "onfinish", Fn((V _arrowThis940, int _argc934, V _a936, V _a937, V _a938, V _a939, V[] _rest935) => {
MC[] _mc941 = _mc;
return InvokeC(p_925, "remove", ref _mc941[144]);
}, 0, "", true), ref _ic919[440]);
i_922++;
}
}
return default;
}, 0, "confetti", false);
stopShow_88 = Fn((V _self942, int _argc943, V keep_949, V _a946, V _a947, V _a948, V[] _rest944) => {
MC[] _mc952 = _mc;
IC[] _ic951 = _ic;
V s_950 = default;
if (_self942.IsNullish) _self942 = GlobalV;
if (!(Truthy(SH_50))) {
return default;
}
s_950 = SH_50;
Call(savePos_81, V.Undef, s_950);
SH_50 = V.Null;
Call(killBus_79, V.Undef, GetC(s_950, "bus", ref _ic951[441]));
if (Truthy(GetC(GetC(GetC(s_950, "vid", ref _ic951[442]), "root", ref _ic951[443]), "parentNode", ref _ic951[444]))) {
InvokeC(GetC(GetC(GetC(s_950, "vid", ref _ic951[447]), "root", ref _ic951[448]), "parentNode", ref _ic951[449]), "removeChild", ref _mc952[152], GetC(GetC(s_950, "vid", ref _ic951[445]), "root", ref _ic951[446]));
}
if (Truthy((L_47 is var _t953 && !Truthy(_t953) ? _t953 : GetC(L_47, "_mn", ref _ic951[450])))) {
V N_954 = default;
N_954 = GetC(L_47, "_mn", ref _ic951[451]);
SetC(GetC(GetC(N_954, "dim", ref _ic951[452]), "style", ref _ic951[453]), "opacity", ((V)("0")), ref _ic951[454]);
InvokeC(GetC(N_954, "beam", ref _ic951[455]), "setAttribute", ref _mc952[153], ((V)("opacity")), ((V)("0")));
SetC(GetC(GetC(N_954, "fb", ref _ic951[456]), "style", ref _ic951[457]), "opacity", ((V)("0")), ref _ic951[458]);
SetC(GetC(GetC(N_954, "fb", ref _ic951[459]), "style", ref _ic951[460]), "pointerEvents", ((V)("none")), ref _ic951[461]);
if (!SEq(keep_949, (true ? V.True : V.False))) {
Call(fzEnd_61, V.Undef, N_954);
}
}
if (Truthy(RM_48)) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _mc952[154], ((V)("[data-kind=\"spk\"],[data-kind=\"crew\"]"))), "forEach", ref _mc952[155], Fn((V _arrowThis962, int _argc955, V n_961, V _a958, V _a959, V _a960, V[] _rest956) => {
IC[] _ic963 = _ic;
return Call(resetEl_43, V.Undef, GetC(n_961, "firstElementChild", ref _ic963[462]));
}, 1, "", true));
}
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(uiUpd_92, V.Undef);
if (Truthy(REACT_73)) {
try {
Call(REACT_73, V.Undef, ((V)("end")));
} catch (System.Exception _ex964) {
V e_965 = default;
e_965 = Caught(_ex964);

}
}
if (Truthy(GetC(K_39, "size", ref _ic951[463]))) {
Call(startJam_41, V.Undef);
}
Call(emit_103, V.Undef);
Call(loop_98, V.Undef);
return default;
}, 1, "stopShow", false);
mkUI_90 = Fn((V _self966, int _argc967, V N_973, V _a970, V _a971, V _a972, V[] _rest968) => {
MC[] _mc998 = _mc;
IC[] _ic979 = _ic;
V u_974 = default;
V B_975 = default;
V mid_976 = default;
V row_977 = default;
V bar_978 = default;
if (_self966.IsNullish) _self966 = GlobalV;
u_974 = SetC(N_973, "ui", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:50%;bottom:12px;transform:translateX(-50%);display:none;align-items:center;gap:8px;padding:5px 6px;border-radius:999px;background:#f6ead2;border:2px solid #c9ad86;box-shadow:0 3px 0 rgba(90,58,30,0.28);pointer-events:auto;font-family:'Fredoka',sans-serif;font-weight:600;color:#5a3a1e;user-select:none;-webkit-user-select:none;z-index:5;")), L_47), ref _ic979[464]);
InvokeC(Arr(((V)("pointerdown")), ((V)("pointerup")), ((V)("click")), ((V)("mousedown")), ((V)("touchstart")), ((V)("wheel"))), "forEach", ref _mc998[158], Fn((V _arrowThis987, int _argc980, V ev_986, V _a983, V _a984, V _a985, V[] _rest981) => {
MC[] _mc997 = _mc;
return InvokeC(u_974, "addEventListener", ref _mc997[157], ev_986, Fn((V _arrowThis995, int _argc988, V e_994, V _a991, V _a992, V _a993, V[] _rest989) => {
MC[] _mc996 = _mc;
return InvokeC(e_994, "stopPropagation", ref _mc996[156]);
}, 1, "", true));
}, 1, "", true));
B_975 = Fn((V _arrowThis1008, int _argc999, V ic_1005, V tip_1006, V main_1007, V _a1004, V[] _rest1000) => {
IC[] _ic1010 = _ic;
V b_1009 = default;
b_1009 = Call(el_55, V.Undef, ((V)("button")), ((V)(JsStrBuf.Begin().S("width:34px;height:34px;border-radius:50%;border:2px solid ").S((Truthy(main_1007) ? "#8a6420" : "#c9ad86")).S(";background:").S((Truthy(main_1007) ? "#e2b14a" : "#fbf3e3")).S(";color:#3a1a5c;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;flex:none;").End())), u_974);
SetC(b_1009, "innerHTML", GetK(ICON_89, ic_1005), ref _ic1010[465]);
SetC(b_1009, "_ic", ic_1005, ref _ic1010[466]);
SetC(b_1009, "title", tip_1006, ref _ic1010[467]);
return b_1009;
return default;
}, 3, "", true);
SetC(N_973, "pp", Call(B_975, V.Undef, ((V)("pause")), ((V)("Pause")), (true ? V.True : V.False)), ref _ic979[468]);
mid_976 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;flex-direction:column;gap:4px;width:180px;")), u_974);
row_977 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;align-items:baseline;justify-content:space-between;gap:6px;")), mid_976);
SetC(N_973, "ttl", Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12px;line-height:1.15;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;min-width:0;")), row_977), ref _ic979[469]);
SetC(N_973, "tm", Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:10.5px;line-height:1.15;white-space:nowrap;font-variant-numeric:tabular-nums;color:#8a5a2e;flex:none;")), row_977), ref _ic979[470]);
bar_978 = Call(el_55, V.Undef, ((V)("div")), ((V)("height:7px;border-radius:99px;background:#e2cfa8;overflow:hidden;")), mid_976);
SetC(N_973, "fill", Call(el_55, V.Undef, ((V)("div")), ((V)("height:100%;width:0;border-radius:99px;background:#8a6420;")), bar_978), ref _ic979[471]);
SetC(N_973, "ls", Call(B_975, V.Undef, ((V)("list")), ((V)("Pick a movie"))), ref _ic979[472]);
SetC(N_973, "fs", Call(B_975, V.Undef, ((V)("full")), ((V)("Watch full screen"))), ref _ic979[473]);
SetC(N_973, "sk", Call(B_975, V.Undef, ((V)("skip")), ((V)("End the movie"))), ref _ic979[474]);
SetC(GetC(N_973, "fs", ref _ic979[476]), "onclick", Fn((V _arrowThis1017, int _argc1011, V _a1013, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
IC[] _ic1018 = _ic;
return Call(focus_58, V.Undef, (!(Truthy(GetC(FZ_52, "on", ref _ic1018[475]))) ? V.True : V.False));
}, 0, "", true), ref _ic979[477]);
SetC(N_973, "menu", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;right:0;bottom:48px;width:270px;display:none;flex-direction:column;gap:3px;padding:8px;border-radius:18px;background:#fbf3e3;border:2px solid #c9ad86;box-shadow:0 4px 0 rgba(90,58,30,0.25);")), u_974), ref _ic979[478]);
SetC(GetC(N_973, "pp", ref _ic979[480]), "onclick", Fn((V _arrowThis1025, int _argc1019, V _a1021, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
IC[] _ic1026 = _ic;
if (Truthy(SH_50)) {
Call(setPause_83, V.Undef, (!(Truthy(GetC(SH_50, "pause", ref _ic1026[479]))) ? V.True : V.False));
}
return default;
}, 0, "", true), ref _ic979[481]);
SetC(GetC(N_973, "sk", ref _ic979[482]), "onclick", Fn((V _arrowThis1033, int _argc1027, V _a1029, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
if (Truthy(SH_50)) {
Call(stopShow_88, V.Undef);
}
return default;
}, 0, "", true), ref _ic979[483]);
SetC(GetC(N_973, "ls", ref _ic979[487]), "onclick", Fn((V _arrowThis1040, int _argc1034, V _a1036, V _a1037, V _a1038, V _a1039, V[] _rest1035) => {
IC[] _ic1041 = _ic;
return Call(menu_91, V.Undef, (SEqS(GetC(GetC(GetC(N_973, "menu", ref _ic1041[484]), "style", ref _ic1041[485]), "display", ref _ic1041[486]), "none") ? V.True : V.False));
}, 0, "", true), ref _ic979[488]);
return default;
}, 1, "mkUI", false);
menu_91 = Fn((V _self1042, int _argc1043, V on_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
MC[] _mc1083 = _mc;
IC[] _ic1052 = _ic;
V N_1050 = default;
V tr_1051 = default;
if (_self1042.IsNullish) _self1042 = GlobalV;
N_1050 = (L_47 is var _t1053 && !Truthy(_t1053) ? _t1053 : GetC(L_47, "_mn", ref _ic1052[489]));
if ((!(Truthy(N_1050)) || !(Truthy(GetC(N_1050, "menu", ref _ic1052[490]))))) {
return default;
}
if (!(Truthy(on_1049))) {
SetC(GetC(GetC(N_1050, "menu", ref _ic1052[491]), "style", ref _ic1052[492]), "display", ((V)("none")), ref _ic1052[493]);
return default;
}
SetC(GetC(N_1050, "menu", ref _ic1052[494]), "innerHTML", ((V)("")), ref _ic1052[495]);
Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12px;color:#8a5a2e;padding:2px 6px 3px;")), GetC(N_1050, "menu", ref _ic1052[496]), ((V)("Movies")));
tr_1051 = ((TH_46 is var _t1054 && !Truthy(_t1054) ? _t1054 : GetC(TH_46, "tier", ref _ic1052[497])) is var _t1055 && Truthy(_t1055) ? _t1055 : ((V)(1D)));
InvokeC(Call(ML_68, V.Undef), "forEach", ref _mc1083[159], Fn((V _arrowThis1063, int _argc1056, V m_1062, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
IC[] _ic1070 = _ic;
V ok_1064 = default;
V cur_1065 = default;
V rs_1066 = default;
V sub_1067 = default;
V b_1068 = default;
V tx_1069 = default;
ok_1064 = ((!(!(Truthy(GetC(m_1062, "mk", ref _ic1070[498])))) && Le(GetC(m_1062, "tier", ref _ic1070[499]), tr_1051)) ? V.True : V.False);
cur_1065 = (!(!(Truthy((SH_50 is var _t1071 && !Truthy(_t1071) ? _t1071 : (SEq(GetC(GetC(SH_50, "mv", ref _ic1070[500]), "id", ref _ic1070[501]), GetC(m_1062, "id", ref _ic1070[502])) ? V.True : V.False))))) ? V.True : V.False);
rs_1066 = ((ToNum((Call(lsG_70, V.Undef, ((V)(JsStrBuf.Begin().S("mn.pos.").V(GetC(m_1062, "id", ref _ic1070[503])).End()))) is var _t1072 && Truthy(_t1072) ? _t1072 : ((V)(0D)))) > 2D) ? V.True : V.False);
sub_1067 = ((V)((Gt(GetC(m_1062, "tier", ref _ic1070[507]), tr_1051) ? JsStrBuf.Begin().S("Needs a tier ").V(GetC(m_1062, "tier", ref _ic1070[504])).S(" screen").End() : (!(Truthy(GetC(m_1062, "mk", ref _ic1070[506]))) ? "Unlocked \u00b7 movie coming soon" : (Truthy(cur_1065) ? "Now showing" : JsStrBuf.Begin().N(Round((ToNum(GetC(m_1062, "dur", ref _ic1070[505])) / 60D))).S(" min").S((Truthy(rs_1066) ? " \u00b7 resumes where you left off" : "")).End())))));
b_1068 = Call(el_55, V.Undef, ((V)("button")), ((V)(JsStrBuf.Begin().S("display:flex;align-items:center;gap:8px;text-align:left;padding:6px 9px;min-height:42px;border-radius:12px;border:2px solid ").S((Truthy(cur_1065) ? "#8a6420" : "transparent")).S(";background:").S((Truthy(cur_1065) ? "#f3dca6" : (Truthy(ok_1064) ? "#ffffff" : "transparent"))).S(";cursor:").S((Truthy((ok_1064 is var _t1073 && !Truthy(_t1073) ? _t1073 : (!(Truthy(cur_1065)) ? V.True : V.False))) ? "pointer" : "default")).S(";font-family:'Fredoka',sans-serif;color:").S((Truthy(ok_1064) ? "#3a1a5c" : "#9a8262")).S(";").End())), GetC(N_1050, "menu", ref _ic1070[508]));
Call(el_55, V.Undef, ((V)("div")), ((V)(string.Concat("width:22px;height:22px;border-radius:50%;flex:none;display:flex;align-items:center;justify-content:center;font-size:11px;font-weight:700;background:", (Truthy(ok_1064) ? "#e2b14a" : "#eadcc2"), ";color:#3a1a5c;"))), b_1068, ((V)(ToStrS(GetC(m_1062, "tier", ref _ic1070[509])))));
tx_1069 = Call(el_55, V.Undef, ((V)("div")), ((V)("display:flex;flex-direction:column;gap:1px;min-width:0;")), b_1068);
Call(el_55, V.Undef, ((V)("div")), ((V)("font-size:12.5px;font-weight:600;line-height:1.15;")), tx_1069, GetC(m_1062, "title", ref _ic1070[510]));
Call(el_55, V.Undef, ((V)("div")), ((V)(string.Concat("font-size:10.5px;font-weight:500;line-height:1.15;color:", (Truthy(ok_1064) ? "#8a5a2e" : "#a8916f"), ";"))), tx_1069, sub_1067);
if (Truthy((ok_1064 is var _t1074 && !Truthy(_t1074) ? _t1074 : (!(Truthy(cur_1065)) ? V.True : V.False)))) {
SetC(b_1068, "onclick", Fn((V _arrowThis1081, int _argc1075, V _a1077, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
IC[] _ic1082 = _ic;
Call(menu_91, V.Undef, (false ? V.True : V.False));
Call(play_82, V.Undef, GetC(m_1062, "id", ref _ic1082[511]));
return default;
}, 0, "", true), ref _ic1070[512]);
}
return default;
}, 1, "", true));
SetC(GetC(GetC(N_1050, "menu", ref _ic1052[513]), "style", ref _ic1052[514]), "display", ((V)("flex")), ref _ic1052[515]);
return default;
}, 1, "menu", false);
uiUpd_92 = Fn((V _self1084, int _argc1085, V _a1087, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
MC[] _mc1105 = _mc;
IC[] _ic1099 = _ic;
V N_1091 = default;
V on_1092 = default;
V d_1093 = default;
V mv_1094 = default;
double m_1095 = 0;
V ttl_1096 = default;
V tm_1097 = default;
V ic_1098 = default;
if (_self1084.IsNullish) _self1084 = GlobalV;
N_1091 = (L_47 is var _t1100 && !Truthy(_t1100) ? _t1100 : GetC(L_47, "_mn", ref _ic1099[516]));
if ((!(Truthy(N_1091)) || !(Truthy(GetC(N_1091, "ui", ref _ic1099[517]))))) {
return default;
}
on_1092 = (!(!(Truthy(SH_50))) ? V.True : V.False);
d_1093 = ((V)((Truthy(on_1092) ? "flex" : "none")));
if (!SEq(GetC(GetC(GetC(N_1091, "ui", ref _ic1099[518]), "style", ref _ic1099[519]), "display", ref _ic1099[520]), d_1093)) {
SetC(GetC(GetC(N_1091, "ui", ref _ic1099[521]), "style", ref _ic1099[522]), "display", d_1093, ref _ic1099[523]);
}
if (!(Truthy(on_1092))) {
return default;
}
{
V fr_1101 = default;
V rr_1102 = default;
double k_1103 = 0;
V top_1104 = default;
fr_1101 = InvokeC(L_47, "getBoundingClientRect", ref _mc1105[160]);
rr_1102 = (Truthy(RM_48) ? InvokeC(RM_48, "getBoundingClientRect", ref _mc1105[161]) : fr_1101);
k_1103 = (Truthy(GetC(fr_1101, "height", ref _ic1099[526])) ? (ToNum(GetC(L_47, "offsetHeight", ref _ic1099[524])) / ToNum(GetC(fr_1101, "height", ref _ic1099[525]))) : 1D);
top_1104 = ((V)(JsStrBuf.Begin().V(InvokeC(((V)((!SEq(GetC(GetC(N_1091, "ui", ref _ic1099[531]), "parentNode", ref _ic1099[532]), L_47) ? (ToNum(GetC(GV("window", ref _ic1099[527]), "innerHeight", ref _ic1099[528])) - 70D) : (((ToNum(GetC(rr_1102, "bottom", ref _ic1099[529])) - ToNum(GetC(fr_1101, "top", ref _ic1099[530]))) * k_1103) - 104D)))), "toFixed", ref _mc1105[162], ((V)(0D)))).S("px").End()));
if (!SEq(GetC(GetC(GetC(N_1091, "ui", ref _ic1099[533]), "style", ref _ic1099[534]), "top", ref _ic1099[535]), top_1104)) {
SetC(GetC(GetC(N_1091, "ui", ref _ic1099[536]), "style", ref _ic1099[537]), "top", top_1104, ref _ic1099[538]);
SetC(GetC(GetC(N_1091, "ui", ref _ic1099[539]), "style", ref _ic1099[540]), "bottom", ((V)("auto")), ref _ic1099[541]);
}
}
{
V fi_1106 = default;
fi_1106 = ((V)((Truthy(GetC(FZ_52, "on", ref _ic1099[542])) ? "shrink" : "full")));
if (Truthy((GetC(N_1091, "fs", ref _ic1099[543]) is var _t1107 && !Truthy(_t1107) ? _t1107 : (!SEq(GetC(GetC(N_1091, "fs", ref _ic1099[544]), "_ic", ref _ic1099[545]), fi_1106) ? V.True : V.False)))) {
SetC(GetC(N_1091, "fs", ref _ic1099[546]), "_ic", fi_1106, ref _ic1099[547]);
SetC(GetC(N_1091, "fs", ref _ic1099[548]), "innerHTML", GetK(ICON_89, fi_1106), ref _ic1099[549]);
SetC(GetC(N_1091, "fs", ref _ic1099[551]), "title", ((V)((Truthy(GetC(FZ_52, "on", ref _ic1099[550])) ? "Back to the room" : "Watch full screen"))), ref _ic1099[552]);
}
}
mv_1094 = GetC(SH_50, "mv", ref _ic1099[553]);
m_1095 = Max(0D, Min(ToNum(GetC(mv_1094, "dur", ref _ic1099[554])), ToNum(GetC(SH_50, "mt", ref _ic1099[555]))));
ttl_1096 = (Truthy(((GtN(GetC(SH_50, "msgT", ref _ic1099[558]), 0D) ? V.True : V.False) is var _t1108 && !Truthy(_t1108) ? _t1108 : GetC(SH_50, "msg", ref _ic1099[559]))) ? GetC(SH_50, "msg", ref _ic1099[556]) : GetC(mv_1094, "title", ref _ic1099[557]));
tm_1097 = ((V)(JsStrBuf.Begin().V(Call(fmt_72, V.Undef, ((V)(m_1095)))).S(" / ").V(Call(fmt_72, V.Undef, GetC(mv_1094, "dur", ref _ic1099[560]))).End()));
ic_1098 = ((V)((Truthy(GetC(SH_50, "pause", ref _ic1099[561])) ? "play" : "pause")));
if (!SEq(GetC(GetC(N_1091, "ttl", ref _ic1099[562]), "textContent", ref _ic1099[563]), ttl_1096)) {
SetC(GetC(N_1091, "ttl", ref _ic1099[564]), "textContent", ttl_1096, ref _ic1099[565]);
}
if (!SEq(GetC(GetC(N_1091, "tm", ref _ic1099[566]), "textContent", ref _ic1099[567]), tm_1097)) {
SetC(GetC(N_1091, "tm", ref _ic1099[568]), "textContent", tm_1097, ref _ic1099[569]);
}
SetC(GetC(GetC(N_1091, "fill", ref _ic1099[571]), "style", ref _ic1099[572]), "width", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(((100D * m_1095) / ToNum(GetC(mv_1094, "dur", ref _ic1099[570]))))), "toFixed", ref _mc1105[163], ((V)(2D)))).S("%").End())), ref _ic1099[573]);
if (!SEq(GetC(GetC(N_1091, "pp", ref _ic1099[574]), "_ic", ref _ic1099[575]), ic_1098)) {
SetC(GetC(N_1091, "pp", ref _ic1099[576]), "_ic", ic_1098, ref _ic1099[577]);
SetC(GetC(N_1091, "pp", ref _ic1099[578]), "innerHTML", GetK(ICON_89, ic_1098), ref _ic1099[579]);
SetC(GetC(N_1091, "pp", ref _ic1099[581]), "title", ((V)((Truthy(GetC(SH_50, "pause", ref _ic1099[580])) ? "Play" : "Pause"))), ref _ic1099[582]);
}
return default;
}, 0, "uiUpd", false);
adAudio_93 = Fn((V _self1109, int _argc1110, V t0_1116, V _a1113, V _a1114, V _a1115, V[] _rest1111) => {
MC[] _mc1126 = _mc;
if (_self1109.IsNullish) _self1109 = GlobalV;
Call(noise_26, V.Undef, t0_1116, ((V)(0.5)), Lit(ref _sh[29], _ln[29], ((V)("bandpass")), ((V)(400D)), ((V)(5000D)), ((V)(1.2)), ((V)(0.12)), ((V)(0.4))));
Call(tone_25, V.Undef, ((V)((ToNum(t0_1116) - 0.3))), ((V)(58D)), ((V)(10.8)), Lit(ref _sh[30], _ln[30], ((V)(0.02)), ((V)(0.3))));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(0.5))), ((V)(1D)));
Call(crash_34, V.Undef, Add(t0_1116, ((V)(0.5))));
Call(chord_33, V.Undef, Add(t0_1116, ((V)(0.5))), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(0.9)));
InvokeC(Arr(((V)(84D)), ((V)(88D)), ((V)(91D)), ((V)(96D))), "forEach", ref _mc1126[164], Fn((V _arrowThis1125, int _argc1117, V m_1123, V i_1124, V _a1121, V _a1122, V[] _rest1118) => {
return Call(bell_32, V.Undef, Add(Add(t0_1116, ((V)(0.62))), ((V)((ToNum(i_1124) * 0.06)))), m_1123, ((V)(0.6)), ((V)(0.06)));
}, 2, "", true));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(1D))), ((V)(0.6)));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(1.5))), ((V)(0.6)));
Call(hat_29, V.Undef, Add(t0_1116, ((V)(1.25))));
Call(hat_29, V.Undef, Add(t0_1116, ((V)(1.75))));
{
double s_1127 = 0;
s_1127 = 0D;
while (true) {
if (!((s_1127 < 52D))) break;
Call(groove_38, V.Undef, Add(Add(t0_1116, ((V)(2D))), ((V)((s_1127 * STEP_12)))), ((V)(s_1127)));
s_1127++;
}
}
InvokeC(Arr(((V)(2.5)), ((V)(3D)), ((V)(3.5)), ((V)(4D))), "forEach", ref _mc1126[165], Fn((V _arrowThis1137, int _argc1129, V x_1135, V k_1136, V _a1133, V _a1134, V[] _rest1130) => {
return Call(squishS_35, V.Undef, Add(t0_1116, x_1135), k_1136);
}, 2, "", true));
InvokeC(Arr(((V)(72D)), ((V)(74D)), ((V)(76D)), ((V)(79D)), ((V)(81D)), ((V)(84D))), "forEach", ref _mc1126[166], Fn((V _arrowThis1146, int _argc1138, V m_1144, V i_1145, V _a1142, V _a1143, V[] _rest1139) => {
return Call(bell_32, V.Undef, Add(Add(t0_1116, ((V)(4.6))), ((V)((0.16 * ToNum(i_1145))))), m_1144, ((V)(0.4)), ((V)(0.14)));
}, 2, "", true));
Call(tone_25, V.Undef, Add(t0_1116, ((V)(7D))), ((V)(180D)), ((V)(0.4)), Lit(ref _sh[31], _ln[31], ((V)(420D)), ((V)(0.25)), ((V)(0.2)), ((V)("triangle"))));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(8.5))), ((V)(1D)));
Call(crash_34, V.Undef, Add(t0_1116, ((V)(8.5))));
Call(chord_33, V.Undef, Add(t0_1116, ((V)(8.5))), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(1.3)));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(84D)), ((V)(88D))), "forEach", ref _mc1126[167], Fn((V _arrowThis1155, int _argc1147, V m_1153, V i_1154, V _a1151, V _a1152, V[] _rest1148) => {
return Call(lead_31, V.Undef, Add(Add(t0_1116, ((V)(8.6))), ((V)((ToNum(i_1154) * 0.1)))), m_1153, ((V)(0.25)), ((V)(0.1)));
}, 2, "", true));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(9D))), ((V)(0.7)));
Call(snare_28, V.Undef, Add(t0_1116, ((V)(9.25))), ((V)(0.25)));
Call(kick_27, V.Undef, Add(t0_1116, ((V)(9.5))), ((V)(0.9)));
Call(chord_33, V.Undef, Add(t0_1116, ((V)(9.5))), Arr(((V)(48D)), ((V)(55D)), ((V)(60D)), ((V)(64D)), ((V)(67D)), ((V)(72D))), ((V)(1.2)), ((V)(0.045)));
InvokeC(Arr(((V)(96D)), ((V)(100D)), ((V)(103D)), ((V)(108D))), "forEach", ref _mc1126[168], Fn((V _arrowThis1164, int _argc1156, V m_1162, V i_1163, V _a1160, V _a1161, V[] _rest1157) => {
return Call(bell_32, V.Undef, Add(Add(t0_1116, ((V)(9.6))), ((V)((ToNum(i_1163) * 0.05)))), m_1162, ((V)(0.7)), ((V)(0.05)));
}, 2, "", true));
return default;
}, 1, "adAudio", false);
mkVideo_95 = Fn((V _self1165, int _argc1166, V art_1172, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
MC[] _mc1339 = _mc;
IC[] _ic1340 = _ic;
V root_1173 = default;
V st_1174 = default;
V bg_1175 = default;
V rays_1176 = default;
V sc_1177 = default;
V T_1178 = default;
V I_1179 = default;
V put_1180 = default;
V foot_1181 = default;
V star_1182 = default;
V V_1183 = default;
V so_1184 = default;
V leader_1185 = default;
V flash_1186 = default;
V blk_1187 = default;
V BG_1188 = default;
V SPILL_1189 = default;
V press_1190 = default;
V upd_1191 = default;
if (_self1165.IsNullish) _self1165 = GlobalV;
upd_1191 = Fn((V _self1192, int _argc1193, V t_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1216 = _mc;
IC[] _ic1217 = _ic;
double si_1200 = 0;
double ph_1201 = 0;
double bn_1202 = 0;
double bp_1203 = 0;
double hop_1204 = 0;
double fl_1205 = 0;
if (_self1192.IsNullish) _self1192 = GlobalV;
si_1200 = (LtN(t_1199, 2D) ? 0D : (LtN(t_1199, 4.5) ? 1D : (LtN(t_1199, 7D) ? 2D : (LtN(t_1199, 8.5) ? 3D : 4D))));
ph_1201 = ((((ToNum(t_1199) % BEAT_8) + BEAT_8) % BEAT_8) / BEAT_8);
bn_1202 = System.Math.Floor((ToNum(t_1199) / BEAT_8));
bp_1203 = FdLibm.Exp(((-ph_1201) * 5D));
hop_1204 = FdLibm.Sin((System.Math.PI * ph_1201));
InvokeC(sc_1177, "forEach", ref _mc1216[169], Fn((V _arrowThis1214, int _argc1206, V s_1212, V i_1213, V _a1210, V _a1211, V[] _rest1207) => {
IC[] _ic1215 = _ic;
SetC(GetC(s_1212, "style", ref _ic1215[583]), "display", ((V)(((GeN(t_1199, 0D) && SEqN(i_1213, si_1200)) ? "block" : "none"))), ref _ic1215[584]);
return default;
}, 2, "", true));
SetC(GetC(bg_1175, "style", ref _ic1217[585]), "background", (LtN(t_1199, 0D) ? ((V)("#05030a")) : GetIdx(BG_1188, si_1200)), ref _ic1217[586]);
SetC(GetC(bg_1175, "style", ref _ic1217[587]), "opacity", ((si_1200 == 0D) ? Call(P_19, V.Undef, t_1199, ((V)(0D)), ((V)(0.4))) : ((V)(1D))), ref _ic1217[588]);
SetC(GetC(rays_1176, "style", ref _ic1217[589]), "display", ((V)(((GeN(t_1199, 0D) && ((si_1200 == 0D) || (si_1200 == 4D))) ? "block" : "none"))), ref _ic1217[590]);
SetC(GetC(rays_1176, "style", ref _ic1217[591]), "opacity", ((V)((0.12 + (0.08 * bp_1203)))), ref _ic1217[592]);
SetC(GetC(rays_1176, "style", ref _ic1217[593]), "transform", ((V)(JsStrBuf.Begin().S("rotate(").N((ToNum(t_1199) * 25D)).S("deg)").End())), ref _ic1217[594]);
Call(put_1180, V.Undef, leader_1185, ((V)(160D)), ((V)(90D)), ((V)(1D)), ((V)(0D)), ((V)((LtN(t_1199, 0D) ? (ToNum(Call(P_19, V.Undef, t_1199, ((V)((-1D))), ((V)((-0.6))))) * (1D - ToNum(Call(P_19, V.Undef, t_1199, ((V)((-0.25))), ((V)(0D)))))) : 0D))));
if ((si_1200 == 0D)) {
V k1_1218 = default;
V k2_1219 = default;
double pu_1220 = 0;
V ex_1221 = default;
k1_1218 = Call(P_19, V.Undef, t_1199, ((V)(0.42)), ((V)(0.85)), GetC(E_18, "back", ref _ic1217[595]));
k2_1219 = Call(P_19, V.Undef, t_1199, ((V)(0.6)), ((V)(1.02)), GetC(E_18, "back", ref _ic1217[596]));
pu_1220 = (GtN(t_1199, 1D) ? (1D + (0.05 * bp_1203)) : 1D);
ex_1221 = Call(P_19, V.Undef, t_1199, ((V)(1.8)), ((V)(2D)));
Call(put_1180, V.Undef, GetC(V_1183, "a1", ref _ic1217[597]), ((V)(160D)), ((V)(70D)), ((V)(((ToNum(k1_1218) * pu_1220) * (1D + (ToNum(ex_1221) * 0.3))))), ((V)(((-4D) * (1D - ToNum(k1_1218))))), ((V)((GtN(k1_1218, 0D) ? (1D - ToNum(ex_1221)) : 0D))));
Call(put_1180, V.Undef, GetC(V_1183, "a2", ref _ic1217[598]), ((V)(160D)), ((V)(116D)), ((V)(((ToNum(k2_1219) * pu_1220) * (1D + (ToNum(ex_1221) * 0.3))))), ((V)((3D * (1D - ToNum(k2_1219))))), ((V)((GtN(k2_1219, 0D) ? (1D - ToNum(ex_1221)) : 0D))));
Call(foot_1181, V.Undef, GetI(GetC(V_1183, "ap", ref _ic1217[599]), 0), ((V)(56D)), ((V)((214D - (54D * ToNum(Call(P_19, V.Undef, t_1199, ((V)(1D)), ((V)(1.35)), GetC(E_18, "back", ref _ic1217[600]))))))), ((V)(1D)), ((V)(1D)), ((V)((-8D))));
Call(foot_1181, V.Undef, GetI(GetC(V_1183, "ap", ref _ic1217[601]), 1), ((V)(264D)), ((V)((214D - (54D * ToNum(Call(P_19, V.Undef, t_1199, ((V)(1.1)), ((V)(1.45)), GetC(E_18, "back", ref _ic1217[602]))))))), ((V)(1D)), ((V)(1D)), ((V)(8D)));
InvokeC(Arr(Arr(((V)(50D)), ((V)(38D))), Arr(((V)(272D)), ((V)(34D))), Arr(((V)(32D)), ((V)(124D))), Arr(((V)(290D)), ((V)(130D)))), "forEach", ref _mc1216[170], Fn((V _arrowThis1234, int _argc1222, V _a1224, V i_1228, V _a1226, V _a1227, V[] _rest1223) => {
IC[] _ic1235 = _ic;
V x_1231 = default;
V y_1233 = default;
{ V _t1229 = ListOf(_a1224);
{ V _t1230 = GetIdx(_t1229, 0D);
x_1231 = _t1230; }
{ V _t1232 = GetIdx(_t1229, 1D);
y_1233 = _t1232; }
}
return Call(put_1180, V.Undef, GetK(GetC(V_1183, "as", ref _ic1235[603]), i_1228), x_1231, y_1233, ((V)((0.8 + (0.4 * FdLibm.Sin(((ToNum(t_1199) * 9D) + (ToNum(i_1228) * 2D))))))), ((V)(0D)), ((V)((ToNum(Call(P_19, V.Undef, t_1199, ((V)(0.5)), ((V)(0.7)))) * (0.55 + (0.45 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1199) * 7D))), i_1228)))))))));
}, 2, "", true));
}
if ((si_1200 == 1D)) {
V pr_1236 = default;
V en_1237 = default;
V rd_1238 = default;
V W_1239 = default;
pr_1236 = Call(press_1190, V.Undef, t_1199, Arr(((V)(2.5)), ((V)(3D)), ((V)(3.5)), ((V)(4D))));
en_1237 = Call(P_19, V.Undef, t_1199, ((V)(2D)), ((V)(2.35)), GetC(E_18, "back", ref _ic1217[604]));
Call(put_1180, V.Undef, GetC(V_1183, "bc", ref _ic1217[605]), ((V)(160D)), ((V)(24D)), Call(P_19, V.Undef, t_1199, ((V)(2D)), ((V)(2.3)), GetC(E_18, "back", ref _ic1217[606])), ((V)(0D)), ((V)(1D)));
Call(foot_1181, V.Undef, GetC(V_1183, "bm", ref _ic1217[607]), ((V)(160D)), ((V)(((178D + (70D * (1D - ToNum(en_1237)))) - (Truthy(GetC(pr_1236, "n", ref _ic1217[608])) ? 0D : (4D * hop_1204))))), ((V)((1D + (0.32 * ToNum(GetC(pr_1236, "sq", ref _ic1217[609])))))), ((V)((1D - (0.3 * ToNum(GetC(pr_1236, "sq", ref _ic1217[610])))))), ((V)(0D)), ((V)(1D)));
rd_1238 = Call(cl_17, V.Undef, ((V)((ToNum(GetC(pr_1236, "d", ref _ic1217[611])) / 0.45))));
SetC(GetC(GetC(V_1183, "br", ref _ic1217[612]), "style", ref _ic1217[613]), "transform", ((V)(JsStrBuf.Begin().S("translate(160px,112px) translate(-50%,-50%) scale(").N((0.3 + (1.6 * ToNum(rd_1238)))).S(")").End())), ref _ic1217[614]);
SetC(GetC(GetC(V_1183, "br", ref _ic1217[616]), "style", ref _ic1217[617]), "opacity", ((V)((Truthy(GetC(pr_1236, "n", ref _ic1217[615])) ? (0.85 * (1D - ToNum(rd_1238))) : 0D))), ref _ic1217[618]);
W_1239 = GetIdx(Arr(Arr(((V)(250D)), ((V)(66D)), ((V)(12D))), Arr(((V)(72D)), ((V)(70D)), ((V)((-12D)))), Arr(((V)(252D)), ((V)(100D)), ((V)(10D))), Arr(((V)(70D)), ((V)(104D)), ((V)((-10D))))), Max(0D, (ToNum(GetC(pr_1236, "n", ref _ic1217[619])) - 1D)));
Call(put_1180, V.Undef, GetC(V_1183, "bw", ref _ic1217[620]), GetI(W_1239, 0), GetI(W_1239, 1), Call(P_19, V.Undef, GetC(pr_1236, "d", ref _ic1217[621]), ((V)(0D)), ((V)(0.2)), GetC(E_18, "back", ref _ic1217[622])), GetI(W_1239, 2), ((V)((Truthy(GetC(pr_1236, "n", ref _ic1217[624])) ? (1D - ToNum(Call(P_19, V.Undef, GetC(pr_1236, "d", ref _ic1217[623]), ((V)(0.32)), ((V)(0.5))))) : 0D))));
SetC(GetC(V_1183, "bx", ref _ic1217[626]), "textContent", ((V)(JsStrBuf.Begin().S("COMBO x").N(Max(1D, ToNum(GetC(pr_1236, "n", ref _ic1217[625])))).End())), ref _ic1217[627]);
Call(put_1180, V.Undef, GetC(V_1183, "bx", ref _ic1217[628]), ((V)(262D)), ((V)(156D)), ((V)((1D + (0.4 * FdLibm.Exp(((-ToNum(GetC(pr_1236, "d", ref _ic1217[629]))) * 8D)))))), ((V)((-4D))), ((V)((Truthy(GetC(pr_1236, "n", ref _ic1217[630])) ? 1D : 0D))));
}
if ((si_1200 == 2D)) {
Call(put_1180, V.Undef, GetC(V_1183, "cc", ref _ic1217[631]), ((V)(160D)), ((V)(26D)), Call(P_19, V.Undef, t_1199, ((V)(4.5)), ((V)(4.8)), GetC(E_18, "back", ref _ic1217[632])), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(V_1183, "ck", ref _ic1217[635]), "forEach", ref _mc1216[171], Fn((V _arrowThis1248, int _argc1240, V n_1246, V i_1247, V _a1244, V _a1245, V[] _rest1241) => {
IC[] _ic1254 = _ic;
double a_1249 = 0;
V k_1250 = default;
double h_1251 = 0;
double x_1252 = 0;
double y_1253 = 0;
a_1249 = (4.6 + (0.16 * ToNum(i_1247)));
k_1250 = Call(P_19, V.Undef, t_1199, ((V)(a_1249)), ((V)((a_1249 + 0.32))), GetC(E_18, "back", ref _ic1254[633]));
h_1251 = (NumTruthy((ToNum(Add(((V)(bn_1202)), i_1247)) % 2D)) ? 0D : ((hop_1204 * 7D) * (GtN(t_1199, 5.6) ? 1D : 0D)));
x_1252 = (38D + (48.8 * ToNum(i_1247)));
y_1253 = (150D + (NumTruthy((ToNum(i_1247) % 2D)) ? 14D : 0D));
Call(foot_1181, V.Undef, n_1246, ((V)(x_1252)), ((V)((y_1253 - h_1251))), k_1250, k_1250, ((V)(((NumTruthy((ToNum(i_1247) % 2D)) ? 4D : (-4D)) * hop_1204))), ((V)((GtN(k_1250, 0.01) ? 1D : 0D))));
Call(put_1180, V.Undef, GetK(GetC(V_1183, "cs", ref _ic1254[634]), i_1247), ((V)((x_1252 + 18D))), ((V)((y_1253 - 52D))), Add(((V)(0.6)), Call(P_19, V.Undef, t_1199, ((V)(a_1249)), ((V)((a_1249 + 0.2))))), ((V)(0D)), ((V)((GtN(t_1199, a_1249) ? (1D - ToNum(Call(P_19, V.Undef, t_1199, ((V)((a_1249 + 0.15))), ((V)((a_1249 + 0.5)))))) : 0D))));
return default;
}, 2, "", true));
}
if ((si_1200 == 3D)) {
V k_1255 = default;
V seats_1256 = default;
Call(put_1180, V.Undef, GetC(V_1183, "dc", ref _ic1217[636]), ((V)(160D)), ((V)(24D)), Call(P_19, V.Undef, t_1199, ((V)(7D)), ((V)(7.3)), GetC(E_18, "back", ref _ic1217[637])), ((V)(0D)), ((V)(1D)));
k_1255 = Call(P_19, V.Undef, t_1199, ((V)(7D)), ((V)(7.32)), GetC(E_18, "back", ref _ic1217[638]));
seats_1256 = Arr(Arr(((V)(112D)), ((V)(140D))), Arr(((V)(160D)), ((V)(140D))), Arr(((V)(208D)), ((V)(140D))));
if (Truthy(GetC(V_1183, "ds", ref _ic1217[639]))) {
double s_1257 = 0;
double w_1258 = 0;
double h_1259 = 0;
double x0_1260 = 0;
double y0_1261 = 0;
double cw_1262 = 0;
s_1257 = Min((210D / ToNum(GetC(so_1184, "w", ref _ic1217[640]))), (108D / ToNum(GetC(so_1184, "h", ref _ic1217[641]))));
w_1258 = (ToNum(GetC(so_1184, "w", ref _ic1217[642])) * s_1257);
h_1259 = (ToNum(GetC(so_1184, "h", ref _ic1217[643])) * s_1257);
x0_1260 = (160D - (w_1258 / 2D));
y0_1261 = (172D - h_1259);
SetC(GetC(GetC(V_1183, "ds", ref _ic1217[644]), "style", ref _ic1217[645]), "width", ((V)(JsStrBuf.Begin().N(w_1258).S("px").End())), ref _ic1217[646]);
SetC(GetC(GetC(V_1183, "ds", ref _ic1217[647]), "style", ref _ic1217[648]), "height", ((V)(JsStrBuf.Begin().N(h_1259).S("px").End())), ref _ic1217[649]);
SetC(GetC(GetC(V_1183, "ds", ref _ic1217[650]), "style", ref _ic1217[651]), "transform", ((V)(JsStrBuf.Begin().S("translate(").N(x0_1260).S("px,").N(y0_1261).S("px) scale(").V(k_1255).S(")").End())), ref _ic1217[652]);
SetC(GetC(GetC(V_1183, "ds", ref _ic1217[653]), "style", ref _ic1217[654]), "opacity", ((V)((GtN(k_1255, 0.01) ? 1D : 0D))), ref _ic1217[655]);
if (Truthy((GetC(so_1184, "seats", ref _ic1217[656]) is var _t1263 && !Truthy(_t1263) ? _t1263 : (GeN(GetLen(GetC(so_1184, "seats", ref _ic1217[657])), 3D) ? V.True : V.False)))) {
V bb_1264 = default;
V pick_1265 = default;
bb_1264 = (GetC(so_1184, "bb", ref _ic1217[658]) is var _t1266 && Truthy(_t1266) ? _t1266 : Arr(((V)(0D)), ((V)(0D)), GetC(so_1184, "w", ref _ic1217[659]), GetC(so_1184, "h", ref _ic1217[660])));
pick_1265 = (GtN(GetLen(GetC(so_1184, "seats", ref _ic1217[663])), 3D) ? Arr(((V)(0D)), ((V)(System.Math.Floor((ToNum(GetLen(GetC(so_1184, "seats", ref _ic1217[661]))) / 2D)))), ((V)((ToNum(GetLen(GetC(so_1184, "seats", ref _ic1217[662]))) - 1D)))) : Arr(((V)(0D)), ((V)(1D)), ((V)(2D))));
seats_1256 = InvokeC(pick_1265, "map", ref _mc1216[172], FnTup((V _arrowThis1274, int _argc1267, V j_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
IC[] _ic1275 = _ic;
return new Tup(((V)((x0_1260 + ((ToNum(GetC(GetK(GetC(so_1184, "seats", ref _ic1275[664]), j_1273), "x", ref _ic1275[665])) - ToNum(GetI(bb_1264, 0))) * s_1257)))), ((V)((y0_1261 + ((ToNum(GetC(GetK(GetC(so_1184, "seats", ref _ic1275[666]), j_1273), "y", ref _ic1275[667])) - ToNum(GetI(bb_1264, 1))) * s_1257)))));
}, 1, "", true));
}
cw_1262 = Max(44D, Min(72D, (78D * s_1257)));
InvokeC(GetC(V_1183, "dk", ref _ic1217[673]), "forEach", ref _mc1216[173], Fn((V _arrowThis1283, int _argc1276, V n_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
IC[] _ic1284 = _ic;
SetC(n_1282, "_w", ((V)(cw_1262)), ref _ic1284[668]);
SetC(GetC(n_1282, "style", ref _ic1284[669]), "width", ((V)(JsStrBuf.Begin().N(cw_1262).S("px").End())), ref _ic1284[670]);
SetC(GetC(n_1282, "style", ref _ic1284[671]), "height", ((V)(JsStrBuf.Begin().N(cw_1262).S("px").End())), ref _ic1284[672]);
return default;
}, 1, "", true));
}
InvokeC(GetC(V_1183, "dk", ref _ic1217[675]), "forEach", ref _mc1216[174], Fn((V _arrowThis1293, int _argc1285, V n_1291, V i_1292, V _a1289, V _a1290, V[] _rest1286) => {
IC[] _ic1299 = _ic;
double a_1294 = 0;
V d_1295 = default;
double h_1296 = 0;
V x_1297 = default;
V y_1298 = default;
a_1294 = (7.2 + (0.15 * ToNum(i_1292)));
d_1295 = Call(P_19, V.Undef, t_1199, ((V)(a_1294)), ((V)((a_1294 + 0.3))), GetC(E_18, "back", ref _ic1299[674]));
h_1296 = (NumTruthy((ToNum(Add(((V)(bn_1202)), i_1292)) % 2D)) ? 0D : ((hop_1204 * 4D) * (GtN(t_1199, 7.7) ? 1D : 0D)));
{ V _t1300 = GetK(seats_1256, i_1292);
{ V _t1301 = ListOf(_t1300);
{ V _t1302 = GetIdx(_t1301, 0D);
x_1297 = _t1302; }
{ V _t1303 = GetIdx(_t1301, 1D);
y_1298 = _t1303; }
} }
Call(foot_1181, V.Undef, n_1291, x_1297, ((V)(((ToNum(y_1298) - (70D * (1D - ToNum(d_1295)))) - h_1296))), ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((GtN(t_1199, a_1294) ? 1D : 0D))));
return default;
}, 2, "", true));
}
if ((si_1200 == 4D)) {
V k_1304 = default;
k_1304 = Call(P_19, V.Undef, t_1199, ((V)(8.5)), ((V)(8.85)), GetC(E_18, "back", ref _ic1217[676]));
Call(put_1180, V.Undef, GetC(V_1183, "e1", ref _ic1217[677]), ((V)(160D)), ((V)(52D)), ((V)((ToNum(k_1304) * (1D + (0.04 * bp_1203))))), ((V)(0D)), ((V)((GtN(k_1304, 0.01) ? 1D : 0D))));
Call(put_1180, V.Undef, GetC(V_1183, "e2", ref _ic1217[678]), ((V)(160D)), ((V)(86D)), ((V)(1D)), ((V)(0D)), Call(P_19, V.Undef, t_1199, ((V)(8.8)), ((V)(9D))));
Call(put_1180, V.Undef, GetC(V_1183, "eb", ref _ic1217[679]), ((V)(160D)), ((V)(126D)), ((V)((ToNum(Call(P_19, V.Undef, t_1199, ((V)(8.9)), ((V)(9.2)), GetC(E_18, "back", ref _ic1217[680]))) * (1D + (0.07 * bp_1203))))), ((V)(0D)), ((V)((GtN(t_1199, 8.9) ? 1D : 0D))));
Call(foot_1181, V.Undef, GetI(GetC(V_1183, "ek", ref _ic1217[681]), 0), ((V)((46D - (90D * (1D - ToNum(Call(P_19, V.Undef, t_1199, ((V)(8.6)), ((V)(8.95)), GetC(E_18, "back", ref _ic1217[682])))))))), ((V)((186D - (NumTruthy((bn_1202 % 2D)) ? 0D : (hop_1204 * 6D))))), ((V)(1D)), ((V)(1D)), ((V)((-6D))));
Call(foot_1181, V.Undef, GetI(GetC(V_1183, "ek", ref _ic1217[683]), 1), ((V)((274D + (90D * (1D - ToNum(Call(P_19, V.Undef, t_1199, ((V)(8.65)), ((V)(9D)), GetC(E_18, "back", ref _ic1217[684])))))))), ((V)((186D - (NumTruthy((bn_1202 % 2D)) ? (hop_1204 * 6D) : 0D)))), ((V)(1D)), ((V)(1D)), ((V)(6D)));
InvokeC(Arr(Arr(((V)(118D)), ((V)(18D))), Arr(((V)(212D)), ((V)(22D))), Arr(((V)(252D)), ((V)(92D)))), "forEach", ref _mc1216[175], Fn((V _arrowThis1317, int _argc1305, V _a1307, V i_1311, V _a1309, V _a1310, V[] _rest1306) => {
IC[] _ic1318 = _ic;
V x_1314 = default;
V y_1316 = default;
{ V _t1312 = ListOf(_a1307);
{ V _t1313 = GetIdx(_t1312, 0D);
x_1314 = _t1313; }
{ V _t1315 = GetIdx(_t1312, 1D);
y_1316 = _t1315; }
}
return Call(put_1180, V.Undef, GetK(GetC(V_1183, "es", ref _ic1318[685]), i_1311), x_1314, y_1316, ((V)((0.8 + (0.4 * FdLibm.Sin(((ToNum(t_1199) * 9D) + (ToNum(i_1311) * 2D))))))), ((V)(0D)), ((V)((ToNum(Call(P_19, V.Undef, t_1199, ((V)(9D)), ((V)(9.2)))) * (0.55 + (0.45 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_1199) * 7D))), i_1311)))))))));
}, 2, "", true));
}
fl_1205 = 0D;
InvokeC(Arr(((V)(2D)), ((V)(4.5)), ((V)(7D)), ((V)(8.5))), "forEach", ref _mc1216[176], Fn((V _arrowThis1326, int _argc1319, V c_1325, V _a1322, V _a1323, V _a1324, V[] _rest1320) => {
fl_1205 = Max(fl_1205, (1D - (System.Math.Abs((ToNum(t_1199) - ToNum(c_1325))) / 0.1)));
return default;
}, 1, "", true));
SetC(GetC(flash_1186, "style", ref _ic1217[686]), "opacity", ((V)((0.85 * ToNum(Call(cl_17, V.Undef, ((V)(fl_1205))))))), ref _ic1217[687]);
SetC(GetC(blk_1187, "style", ref _ic1217[688]), "opacity", Call(P_19, V.Undef, t_1199, ((V)(AD_10)), ((V)((AD_10 + 0.5)))), ref _ic1217[689]);
return Lit(ref _sh[32], _ln[32], (LtN(t_1199, 0D) ? ((V)("200,210,255")) : GetIdx(SPILL_1189, si_1200)), ((V)((LtN(t_1199, 0D) ? 0.25 : (((1D - ToNum(Call(P_19, V.Undef, t_1199, ((V)(AD_10)), ((V)((AD_10 + 0.5)))))) * (0.85 + (0.15 * bp_1203))) + (fl_1205 * 0.6))))));
return default;
}, 1, "upd", false);
root_1173 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;transform-origin:0 0;overflow:hidden;background:#05030a;border-radius:1px;")));
st_1174 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:320px;height:180px;transform-origin:0 0;overflow:hidden;font-family:'Fredoka',sans-serif;font-weight:700;")), root_1173);
bg_1175 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;")), st_1174);
rays_1176 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:-40px;top:-110px;width:400px;height:400px;")), st_1174);
SetC(rays_1176, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"-200 -200 400 400\" width=\"400\" height=\"400\">").V(InvokeC(Array_from(Lit(ref _sh[33], _ln[33], ((V)(12D))), Fn((V _arrowThis1335, int _argc1327, V __1333, V i_1334, V _a1331, V _a1332, V[] _rest1328) => {
MC[] _mc1338 = _mc;
double a_1336 = 0;
double b_1337 = 0;
a_1336 = (((ToNum(i_1334) / 12D) * System.Math.PI) * 2D);
b_1337 = (a_1336 + (System.Math.PI / 12D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(InvokeC(((V)((FdLibm.Cos(a_1336) * 260D))), "toFixed", ref _mc1338[177], ((V)(1D)))).S(" ").V(InvokeC(((V)((FdLibm.Sin(a_1336) * 260D))), "toFixed", ref _mc1338[178], ((V)(1D)))).S("L").V(InvokeC(((V)((FdLibm.Cos(b_1337) * 260D))), "toFixed", ref _mc1338[179], ((V)(1D)))).S(" ").V(InvokeC(((V)((FdLibm.Sin(b_1337) * 260D))), "toFixed", ref _mc1338[180], ((V)(1D)))).S("Z\" fill=\"#ffffff\"></path>").End()));
return default;
}, 2, "", true)), "join", ref _mc1339[181], ((V)("")))).S("</svg>").End())), ref _ic1340[690]);
sc_1177 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _mc1339[182], Fn((V _arrowThis1347, int _argc1341, V _a1343, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
return Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;display:none;")), st_1174);
}, 0, "", true));
T_1178 = Fn((V _arrowThis1360, int _argc1348, V p_1354, V s_1355, V size_1356, V col_1357, V[] _rest1349) => {
V sh_1358 = default;
V extra_1359 = default;
sh_1358 = (_argc1348 > 4 ? _rest1349[0] : V.Undef);
extra_1359 = (_argc1348 > 5 ? _rest1349[1] : V.Undef);
return Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;white-space:nowrap;line-height:1;font-size:").V(size_1356).S("px;color:").V(col_1357).S(";text-shadow:").V(sh_1358).S(";").V((extra_1359 is var _t1361 && Truthy(_t1361) ? _t1361 : ((V)("")))).End())), p_1354, s_1355);
}, 6, "", true);
I_1179 = Fn((V _arrowThis1371, int _argc1362, V p_1368, V k_1369, V w_1370, V _a1367, V[] _rest1363) => {
IC[] _ic1373 = _ic;
V n_1372 = default;
n_1372 = Call(el_55, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_1370).S("px;height:").V(w_1370).S("px;transform-origin:50% 94%;filter:drop-shadow(0 4px 4px rgba(20,8,40,0.35));").End())), p_1368);
SetC(n_1372, "src", Call(csrc_16, V.Undef, k_1369), ref _ic1373[691]);
SetC(n_1372, "alt", ((V)("")), ref _ic1373[692]);
SetC(n_1372, "_w", w_1370, ref _ic1373[693]);
return n_1372;
return default;
}, 3, "", true);
put_1180 = Fn((V _arrowThis1389, int _argc1374, V n_1380, V x_1381, V y_1382, V _a1379, V[] _rest1375) => {
IC[] _ic1390 = _ic;
V k_1384 = default;
V r_1386 = default;
V o_1388 = default;
{ V _t1383 = _a1379; if (_t1383.IsUndef) _t1383 = ((V)(1D));
k_1384 = _t1383; }
{ V _t1385 = (_argc1374 > 4 ? _rest1375[0] : V.Undef); if (_t1385.IsUndef) _t1385 = ((V)(0D));
r_1386 = _t1385; }
{ V _t1387 = (_argc1374 > 5 ? _rest1375[1] : V.Undef); if (_t1387.IsUndef) _t1387 = ((V)(1D));
o_1388 = _t1387; }
SetC(GetC(n_1380, "style", ref _ic1390[694]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_1381).S("px,").V(y_1382).S("px) translate(-50%,-50%) rotate(").V(r_1386).S("deg) scale(").V(k_1384).S(")").End())), ref _ic1390[695]);
SetC(GetC(n_1380, "style", ref _ic1390[696]), "opacity", o_1388, ref _ic1390[697]);
return default;
}, 6, "", true);
foot_1181 = Fn((V _arrowThis1408, int _argc1391, V n_1397, V x_1398, V y_1399, V _a1396, V[] _rest1392) => {
IC[] _ic1410 = _ic;
V w_1409 = default;
V sx_1401 = default;
V sy_1403 = default;
V r_1405 = default;
V o_1407 = default;
{ V _t1400 = _a1396; if (_t1400.IsUndef) _t1400 = ((V)(1D));
sx_1401 = _t1400; }
{ V _t1402 = (_argc1391 > 4 ? _rest1392[0] : V.Undef); if (_t1402.IsUndef) _t1402 = ((V)(1D));
sy_1403 = _t1402; }
{ V _t1404 = (_argc1391 > 5 ? _rest1392[1] : V.Undef); if (_t1404.IsUndef) _t1404 = ((V)(0D));
r_1405 = _t1404; }
{ V _t1406 = (_argc1391 > 6 ? _rest1392[2] : V.Undef); if (_t1406.IsUndef) _t1406 = ((V)(1D));
o_1407 = _t1406; }
w_1409 = GetC(n_1397, "_w", ref _ic1410[698]);
SetC(GetC(n_1397, "style", ref _ic1410[699]), "transform", ((V)(JsStrBuf.Begin().S("translate(").N((ToNum(x_1398) - (ToNum(w_1409) / 2D))).S("px,").N((ToNum(y_1399) - (ToNum(w_1409) * 0.94))).S("px) rotate(").V(r_1405).S("deg) scale(").V(sx_1401).S(",").V(sy_1403).S(")").End())), ref _ic1410[700]);
SetC(GetC(n_1397, "style", ref _ic1410[701]), "opacity", o_1407, ref _ic1410[702]);
return default;
}, 7, "", true);
star_1182 = Fn((V _arrowThis1419, int _argc1411, V p_1417, V c_1418, V _a1415, V _a1416, V[] _rest1412) => {
return Call(T_1178, V.Undef, p_1417, ((V)("\u2726")), ((V)(14D)), (c_1418 is var _t1420 && Truthy(_t1420) ? _t1420 : ((V)("#fff"))), ((V)("0 0 6px rgba(255,255,255,0.8)")));
}, 2, "", true);
V_1183 = NewObj(0).V;
SetC(V_1183, "a1", Call(T_1178, V.Undef, GetI(sc_1177, 0), ((V)("SQUISH")), ((V)(54D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))), ref _ic1340[703]);
SetC(V_1183, "a2", Call(T_1178, V.Undef, GetI(sc_1177, 0), ((V)("SQUAD")), ((V)(46D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))), ref _ic1340[704]);
SetC(V_1183, "ap", Arr(Call(I_1179, V.Undef, GetI(sc_1177, 0), ((V)("mittens")), ((V)(78D))), Call(I_1179, V.Undef, GetI(sc_1177, 0), ((V)("pip")), ((V)(72D)))), ref _ic1340[705]);
SetC(V_1183, "as", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc1339[183], Fn((V _arrowThis1427, int _argc1421, V _a1423, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
return Call(star_1182, V.Undef, GetI(sc_1177, 0));
}, 0, "", true)), ref _ic1340[706]);
SetC(V_1183, "bc", Call(T_1178, V.Undef, GetI(sc_1177, 1), ((V)("SQUISH THEM!")), ((V)(22D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))), ref _ic1340[707]);
SetC(V_1183, "br", Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;left:0;top:0;width:100px;height:100px;border-radius:50%;border:3px solid #ffffff;box-sizing:border-box;")), GetI(sc_1177, 1)), ref _ic1340[708]);
SetC(V_1183, "bm", Call(I_1179, V.Undef, GetI(sc_1177, 1), ((V)("mittens")), ((V)(128D))), ref _ic1340[709]);
SetC(V_1183, "bw", Call(T_1178, V.Undef, GetI(sc_1177, 1), ((V)("SQUISH!")), ((V)(28D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))), ref _ic1340[710]);
SetC(V_1183, "bx", Call(T_1178, V.Undef, GetI(sc_1177, 1), ((V)("COMBO x1")), ((V)(18D)), ((V)("#a6f06a")), Call(OUT_94, V.Undef, INK_13, ((V)(2D)))), ref _ic1340[711]);
SetC(V_1183, "cc", Call(T_1178, V.Undef, GetI(sc_1177, 2), ((V)("COLLECT THEM ALL!")), ((V)(21D)), INK_13, Call(OUT_94, V.Undef, ((V)("#ffffff")), ((V)(2.5)))), ref _ic1340[712]);
SetC(V_1183, "ck", InvokeC(Arr(((V)("mochi")), ((V)("boba")), ((V)("kiwi")), ((V)("floof")), ((V)("gumdrop")), ((V)("mallow"))), "map", ref _mc1339[184], Fn((V _arrowThis1435, int _argc1428, V k_1434, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
return Call(I_1179, V.Undef, GetI(sc_1177, 2), k_1434, ((V)(58D)));
}, 1, "", true)), ref _ic1340[713]);
SetC(V_1183, "cs", InvokeC(GetC(V_1183, "ck", ref _ic1340[714]), "map", ref _mc1339[185], Fn((V _arrowThis1442, int _argc1436, V _a1438, V _a1439, V _a1440, V _a1441, V[] _rest1437) => {
return Call(star_1182, V.Undef, GetI(sc_1177, 2), ((V)("#fff8d0")));
}, 0, "", true)), ref _ic1340[715]);
SetC(V_1183, "dc", Call(T_1178, V.Undef, GetI(sc_1177, 3), ((V)("BUILD YOUR SQUAD HOUSE")), ((V)(19D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(2.5)))), ref _ic1340[716]);
so_1184 = GetC(art_1172, "sofa", ref _ic1340[717]);
if (Truthy((so_1184 is var _t1443 && !Truthy(_t1443) ? _t1443 : GetC(so_1184, "src", ref _ic1340[718])))) {
SetC(V_1183, "ds", Call(el_55, V.Undef, ((V)("img")), ((V)("position:absolute;left:0;top:0;transform-origin:50% 100%;filter:drop-shadow(0 5px 5px rgba(0,30,30,0.35));")), GetI(sc_1177, 3)), ref _ic1340[719]);
SetC(GetC(V_1183, "ds", ref _ic1340[721]), "src", GetC(so_1184, "src", ref _ic1340[720]), ref _ic1340[722]);
SetC(GetC(V_1183, "ds", ref _ic1340[723]), "alt", ((V)("")), ref _ic1340[724]);
}
SetC(V_1183, "dk", InvokeC(Arr(((V)("pip")), ((V)("mittens")), ((V)("boba"))), "map", ref _mc1339[186], Fn((V _arrowThis1451, int _argc1444, V k_1450, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
return Call(I_1179, V.Undef, GetI(sc_1177, 3), k_1450, ((V)(60D)));
}, 1, "", true)), ref _ic1340[725]);
SetC(V_1183, "e1", Call(T_1178, V.Undef, GetI(sc_1177, 4), ((V)("SQUISH SQUAD")), ((V)(38D)), ((V)("#ffd66b")), Call(OUT_94, V.Undef, INK_13, ((V)(3D)))), ref _ic1340[726]);
SetC(V_1183, "e2", Call(T_1178, V.Undef, GetI(sc_1177, 4), ((V)("FREE TO PLAY")), ((V)(13D)), ((V)("#ffffff")), Call(OUT_94, V.Undef, INK_13, ((V)(1.5))), ((V)("letter-spacing:2px;"))), ref _ic1340[727]);
SetC(V_1183, "eb", Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:132px;height:36px;border-radius:999px;border:3px solid #ffffff;box-sizing:border-box;background:linear-gradient(#ffe27a,#f5b02a);box-shadow:0 4px 0 ").V(INK_13).S(";display:flex;align-items:center;justify-content:center;font-size:17px;color:").V(INK_13).S(";").End())), GetI(sc_1177, 4), ((V)("PLAY NOW"))), ref _ic1340[728]);
SetC(V_1183, "ek", Arr(Call(I_1179, V.Undef, GetI(sc_1177, 4), ((V)("mittens")), ((V)(88D))), Call(I_1179, V.Undef, GetI(sc_1177, 4), ((V)("boba")), ((V)(84D)))), ref _ic1340[729]);
SetC(V_1183, "es", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc1339[187], Fn((V _arrowThis1458, int _argc1452, V _a1454, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
return Call(star_1182, V.Undef, GetI(sc_1177, 4));
}, 0, "", true)), ref _ic1340[730]);
leader_1185 = Call(T_1178, V.Undef, st_1174, ((V)("NOW SHOWING")), ((V)(16D)), ((V)("#ffffff")), ((V)("none")), ((V)("letter-spacing:3px;")));
flash_1186 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#ffffff;opacity:0;")), st_1174);
blk_1187 = Call(el_55, V.Undef, ((V)("div")), ((V)("position:absolute;inset:0;background:#05030a;opacity:0;")), st_1174);
BG_1188 = Arr(((V)("radial-gradient(circle at 50% 45%, #8a4ad8, #2a0f4f 75%)")), ((V)("radial-gradient(circle at 50% 55%, #5a74ee, #1d2a7a 78%)")), ((V)("radial-gradient(circle at 50% 60%, #ffe58a, #f59a2a 80%)")), ((V)("radial-gradient(circle at 50% 60%, #5fe0c8, #0f6a6a 80%)")), ((V)("radial-gradient(circle at 50% 45%, #8a4ad8, #2a0f4f 75%)")));
SPILL_1189 = Arr(((V)("155,92,240")), ((V)("90,116,238")), ((V)("255,207,74")), ((V)("63,208,184")), ((V)("155,92,240")));
press_1190 = Fn((V _arrowThis1467, int _argc1459, V t_1465, V list_1466, V _a1463, V _a1464, V[] _rest1460) => {
MC[] _mc1479 = _mc;
V last_1468 = default;
double d_1469 = 0;
V n_1470 = default;
last_1468 = V.Null;
InvokeC(list_1466, "forEach", ref _mc1479[188], Fn((V _arrowThis1478, int _argc1471, V p_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
if (Ge(t_1465, p_1477)) {
last_1468 = p_1477;
}
return default;
}, 1, "", true));
if (SEq(last_1468, V.Null)) {
return Lit(ref _sh[34], _ln[34], ((V)(0D)), ((V)(0D)), ((V)(99D)));
}
d_1469 = (ToNum(t_1465) - ToNum(last_1468));
n_1470 = GetLen(InvokeC(list_1466, "filter", ref _mc1479[189], Fn((V _arrowThis1487, int _argc1480, V p_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
return (Ge(t_1465, p_1486) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[35], _ln[35], ((V)(((d_1469 < 0.08) ? (d_1469 / 0.08) : ((d_1469 < 0.15) ? 1D : Max(0D, (FdLibm.Cos(((d_1469 - 0.15) * 14D)) * FdLibm.Exp(((-(d_1469 - 0.15)) * 7D)))))))), n_1470, ((V)(d_1469)));
return default;
}, 2, "", true);
return Lit(ref _sh[36], _ln[36], root_1173, st_1174, upd_1191);
return default;
}, 1, "mkVideo", false);
loop_98 = Fn((V _self1488, int _argc1489, V _a1491, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
IC[] _ic1495 = _ic;
if (_self1488.IsNullish) _self1488 = GlobalV;
if (Truthy(RAF_96)) {
return default;
}
RAF_96 = Call(GV("requestAnimationFrame", ref _ic1495[731]), V.Undef, frame_101);
TO_97 = Call(GV("setTimeout", ref _ic1495[732]), V.Undef, frame_101, ((V)(60D)));
return default;
}, 0, "loop", false);
spawn_99 = Fn((V _self1496, int _argc1497, V fx_1503, V tgt_1504, V n_1505, V _a1502, V[] _rest1498) => {
MC[] _mc1517 = _mc;
IC[] _ic1516 = _ic;
V a_1506 = default;
V b_1507 = default;
double cx_1508 = 0;
double cy_1509 = 0;
double w_1510 = 0;
V c_1511 = default;
V r_1512 = default;
double sz_1513 = 0;
double dx_1514 = 0;
V s_1515 = default;
if (_self1496.IsNullish) _self1496 = GlobalV;
if ((!(Truthy(fx_1503)) || !(Truthy(GetC(fx_1503, "isConnected", ref _ic1516[733]))))) {
return default;
}
a_1506 = InvokeC(tgt_1504, "getBoundingClientRect", ref _mc1517[190]);
b_1507 = InvokeC(fx_1503, "getBoundingClientRect", ref _mc1517[191]);
if (!(Truthy(GetC(a_1506, "width", ref _ic1516[734])))) {
return default;
}
cx_1508 = ((ToNum(GetC(a_1506, "left", ref _ic1516[735])) - ToNum(GetC(b_1507, "left", ref _ic1516[736]))) + (ToNum(GetC(a_1506, "width", ref _ic1516[737])) / 2D));
cy_1509 = ((ToNum(GetC(a_1506, "top", ref _ic1516[738])) - ToNum(GetC(b_1507, "top", ref _ic1516[739]))) + (ToNum(GetC(a_1506, "height", ref _ic1516[740])) * 0.45));
w_1510 = Max(24D, (ToNum(GetC(a_1506, "width", ref _ic1516[741])) * 0.7));
c_1511 = GetIdx(NC_15, (ToNum(n_1505) % ToNum(GetLen(NC_15))));
r_1512 = Call(el_55, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((cx_1508 - (w_1510 / 2D))).S("px;top:").N((cy_1509 - (w_1510 / 2D))).S("px;width:").N(w_1510).S("px;height:").N(w_1510).S("px;border-radius:50%;border:2.5px solid ").V(c_1511).S(";box-sizing:border-box;pointer-events:none;").End())), fx_1503);
SetC(InvokeC(r_1512, "animate", ref _mc1517[193], Arr(Lit(ref _sh[37], _ln[37], ((V)("scale(0.35)")), ((V)(0.9))), Lit(ref _sh[38], _ln[38], ((V)("scale(1.7)")), ((V)(0D)))), Lit(ref _sh[39], _ln[39], ((V)(620D)), ((V)("ease-out")))), "onfinish", Fn((V _arrowThis1524, int _argc1518, V _a1520, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
MC[] _mc1525 = _mc;
return InvokeC(r_1512, "remove", ref _mc1525[192]);
}, 0, "", true), ref _ic1516[742]);
sz_1513 = Max(15D, Min(34D, (ToNum(GetC(a_1506, "width", ref _ic1516[743])) * 0.3)));
dx_1514 = ((NumTruthy((ToNum(n_1505) % 2D)) ? 1D : (-1D)) * ((ToNum(GetC(a_1506, "width", ref _ic1516[744])) * 0.35) + (ToNum(InvokeC(GV("Math", ref _ic1516[745]), "random", ref _mc1517[194])) * 10D)));
s_1515 = Call(el_55, V.Undef, ((V)("span")), ((V)(JsStrBuf.Begin().S("position:absolute;left:").N((cx_1508 - (sz_1513 / 3D))).S("px;top:").N((((ToNum(GetC(a_1506, "top", ref _ic1516[746])) - ToNum(GetC(b_1507, "top", ref _ic1516[747]))) + (ToNum(GetC(a_1506, "height", ref _ic1516[748])) * 0.2)) - (sz_1513 / 2D))).S("px;font-family:'Fredoka',sans-serif;font-weight:700;font-size:").N(sz_1513).S("px;line-height:1;color:").V(c_1511).S(";text-shadow:0 2px 0 ").V(INK_13).S(";pointer-events:none;").End())), fx_1503, GetIdx(NOTE_14, (ToNum(n_1505) % 3D)));
SetC(InvokeC(s_1515, "animate", ref _mc1517[196], Arr(Lit(ref _sh[40], _ln[40], ((V)("translate(0,0) rotate(0deg) scale(0.6)")), ((V)(0D))), Lit(ref _sh[41], _ln[41], ((V)(JsStrBuf.Begin().S("translate(").N((dx_1514 * 0.4)).S("px,").N(((-ToNum(GetC(a_1506, "height", ref _ic1516[749]))) * 0.35)).S("px) rotate(").N(((dx_1514 > 0D) ? 10D : (-10D))).S("deg) scale(1.1)").End())), ((V)(1D)), ((V)(0.25))), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("translate(").N(dx_1514).S("px,").N((((-ToNum(GetC(a_1506, "height", ref _ic1516[750]))) * 0.95) - 20D)).S("px) rotate(").N(((dx_1514 > 0D) ? (-12D) : 12D)).S("deg) scale(0.9)").End())), ((V)(0D)))), Lit(ref _sh[43], _ln[43], ((V)(1300D)), ((V)("ease-out")))), "onfinish", Fn((V _arrowThis1532, int _argc1526, V _a1528, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
MC[] _mc1533 = _mc;
return InvokeC(s_1515, "remove", ref _mc1533[195]);
}, 0, "", true), ref _ic1516[751]);
return default;
}, 3, "spawn", false);
bounce_100 = Fn((V _self1534, int _argc1535, V tgt_1541, V fx_1542, V ph_1543, V n_1544, V[] _rest1536) => {
MC[] _mc1559 = _mc;
IC[] _ic1557 = _ic;
double hop_1547 = 0;
double sq_1548 = 0;
double big_1549 = 0;
V H_1550 = default;
double jx_1551 = 0;
double jy_1552 = 0;
double ty_1553 = 0;
double sx_1554 = 0;
double sy_1555 = 0;
double rot_1556 = 0;
V now_1545 = default;
V amp_1546 = default;
if (_self1534.IsNullish) _self1534 = GlobalV;
now_1545 = (_argc1535 > 4 ? _rest1536[0] : V.Undef);
amp_1546 = (_argc1535 > 5 ? _rest1536[1] : V.Undef);
hop_1547 = FdLibm.Sin((System.Math.PI * ToNum(ph_1543)));
sq_1548 = FdLibm.Exp(((-ToNum(ph_1543)) * 9D));
big_1549 = (((ToNum(n_1544) % 4D) == 0D) ? 1.6 : 1D);
H_1550 = (GetC(tgt_1541, "offsetHeight", ref _ic1557[752]) is var _t1558 && Truthy(_t1558) ? _t1558 : ((V)(60D)));
jx_1551 = (((FdLibm.Sin((ToNum(now_1545) * 0.11)) * 1.5) * ToNum(amp_1546)) * (0.35 + sq_1548));
jy_1552 = (((FdLibm.Cos((ToNum(now_1545) * 0.137)) * 0.9) * ToNum(amp_1546)) * (0.35 + sq_1548));
ty_1553 = (((((-hop_1547) * ToNum(H_1550)) * 0.1) * big_1549) * ToNum(amp_1546));
sx_1554 = ((1D + ((0.14 * sq_1548) * ToNum(amp_1546))) - (0.04 * hop_1547));
sy_1555 = ((1D - ((0.14 * sq_1548) * ToNum(amp_1546))) + ((0.06 * hop_1547) * ToNum(amp_1546)));
rot_1556 = (((((NumTruthy((ToNum(n_1544) % 2D)) ? 1D : (-1D)) * 3D) * hop_1547) * ToNum(amp_1546)) * big_1549);
SetC(GetC(tgt_1541, "style", ref _ic1557[753]), "transformOrigin", ((V)("50% 100%")), ref _ic1557[754]);
SetC(GetC(tgt_1541, "style", ref _ic1557[755]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(jx_1551)), "toFixed", ref _mc1559[197], ((V)(2D)))).S("px,").V(InvokeC(((V)((ty_1553 + jy_1552))), "toFixed", ref _mc1559[198], ((V)(2D)))).S("px) rotate(").V(InvokeC(((V)(rot_1556)), "toFixed", ref _mc1559[199], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)(sx_1554)), "toFixed", ref _mc1559[200], ((V)(3D)))).S(",").V(InvokeC(((V)(sy_1555)), "toFixed", ref _mc1559[201], ((V)(3D)))).S(")").End())), ref _ic1557[756]);
if (!SEq(GetC(tgt_1541, "_mnB", ref _ic1557[757]), n_1544)) {
SetC(tgt_1541, "_mnB", n_1544, ref _ic1557[758]);
Call(spawn_99, V.Undef, fx_1542, tgt_1541, n_1544);
}
return default;
}, 6, "bounce", false);
frame_101 = Fn((V _self1560, int _argc1561, V _a1563, V _a1564, V _a1565, V _a1566, V[] _rest1562) => {
MC[] _mc1572 = _mc;
IC[] _ic1571 = _ic;
V now_1567 = default;
V beat_1568 = default;
V list_1569 = default;
V dead_1570 = default;
if (_self1560.IsNullish) _self1560 = GlobalV;
Call(GV("cancelAnimationFrame", ref _ic1571[759]), V.Undef, RAF_96);
Call(GV("clearTimeout", ref _ic1571[760]), V.Undef, TO_97);
RAF_96 = ((V)(0D));
now_1567 = InvokeC(GV("performance", ref _ic1571[761]), "now", ref _mc1572[202]);
beat_1568 = V.Null;
if (Truthy(SH_50)) {
double dt_1573 = 0;
dt_1573 = Min(0.25, Max(0D, ((ToNum(now_1567) - ToNum(GetC(SH_50, "last", ref _ic1571[762]))) / 1000D)));
SetC(SH_50, "last", now_1567, ref _ic1571[763]);
if (!(Truthy(GetC(SH_50, "pause", ref _ic1571[764])))) {
OpSetC(SH_50, "age", 0, ((V)(dt_1573)), ref _ic1571[765]);
if (!(Truthy(GetC(SH_50, "done", ref _ic1571[766])))) {
V m0_1574 = default;
m0_1574 = GetC(SH_50, "mt", ref _ic1571[767]);
OpSetC(SH_50, "mt", 0, ((V)(dt_1573)), ref _ic1571[768]);
if (Ge(GetC(SH_50, "mt", ref _ic1571[769]), GetC(GetC(SH_50, "mv", ref _ic1571[770]), "dur", ref _ic1571[771]))) {
SetC(SH_50, "mt", GetC(GetC(SH_50, "mv", ref _ic1571[772]), "dur", ref _ic1571[773]), ref _ic1571[774]);
SetC(SH_50, "done", (true ? V.True : V.False), ref _ic1571[775]);
}
Call(cues_85, V.Undef, m0_1574, GetC(SH_50, "mt", ref _ic1571[776]));
if (!SEqN(GetC(SH_50, "sv", ref _ic1571[778]), System.Math.Floor(ToNum(GetC(SH_50, "mt", ref _ic1571[777]))))) {
SetC(SH_50, "sv", ((V)(System.Math.Floor(ToNum(GetC(SH_50, "mt", ref _ic1571[779]))))), ref _ic1571[780]);
Call(savePos_81, V.Undef, SH_50);
}
} else {
OpSetC(SH_50, "endA", 0, ((V)(dt_1573)), ref _ic1571[781]);
}
if ((GtN(GetC(SH_50, "msgT", ref _ic1571[782]), 0D) && GtN(GetC(SH_50, "mt", ref _ic1571[783]), 0D))) {
OpSetC(SH_50, "msgT", 1, ((V)(dt_1573)), ref _ic1571[784]);
}
}
if (Truthy((GetC(SH_50, "done", ref _ic1571[785]) is var _t1575 && !Truthy(_t1575) ? _t1575 : (GtN(GetC(SH_50, "endA", ref _ic1571[786]), (UP_11 + 0.6)) ? V.True : V.False)))) {
Call(stopShow_88, V.Undef);
}
}
if (Truthy((((SH_50 is var _t1576 && !Truthy(_t1576) ? _t1576 : (!(Truthy(GetC(SH_50, "pause", ref _ic1571[787]))) ? V.True : V.False)) is var _t1577 && !Truthy(_t1577) ? _t1577 : (!(Truthy(GetC(SH_50, "done", ref _ic1571[788]))) ? V.True : V.False)) is var _t1578 && !Truthy(_t1578) ? _t1578 : (GeN(GetC(SH_50, "mt", ref _ic1571[789]), 0D) ? V.True : V.False)))) {
if (Truthy(GetC(GetC(SH_50, "mv", ref _ic1571[790]), "ad", ref _ic1571[791]))) {
double b_1579 = 0;
b_1579 = (ToNum(GetC(SH_50, "mt", ref _ic1571[792])) / BEAT_8);
beat_1568 = Lit(ref _sh[44], _ln[44], ((V)(System.Math.Floor(b_1579))), ((V)((b_1579 - System.Math.Floor(b_1579)))), ((V)((LtN(GetC(SH_50, "mt", ref _ic1571[793]), 2D) ? 0.55 : 1D))));
} else {
if (Truthy(GetC(GetC(SH_50, "mv", ref _ic1571[794]), "beat", ref _ic1571[795]))) {
beat_1568 = InvokeC(GetC(SH_50, "mv", ref _ic1571[797]), "beat", ref _mc1572[203], GetC(SH_50, "mt", ref _ic1571[796]));
}
}
} else {
if (Truthy(((!(Truthy(SH_50)) ? V.True : V.False) is var _t1580 && !Truthy(_t1580) ? _t1580 : GetC(J_40, "on", ref _ic1571[798])))) {
double b_1581 = 0;
b_1581 = Max(0D, ((ToNum(now_1567) - ToNum(GetC(J_40, "p0", ref _ic1571[799]))) / 500D));
beat_1568 = Lit(ref _sh[45], _ln[45], ((V)(System.Math.Floor(b_1581))), ((V)((b_1581 - System.Math.Floor(b_1581)))), ((V)(1D)));
}
}
if (Truthy(((((SH_50 is var _t1582 && !Truthy(_t1582) ? _t1582 : (!(Truthy(GetC(SH_50, "pause", ref _ic1571[800]))) ? V.True : V.False)) is var _t1583 && !Truthy(_t1583) ? _t1583 : (!(Truthy(GetC(GetC(SH_50, "mv", ref _ic1571[801]), "ad", ref _ic1571[802]))) ? V.True : V.False)) is var _t1584 && !Truthy(_t1584) ? _t1584 : GetC(SH_50, "bus", ref _ic1571[803])) is var _t1585 && !Truthy(_t1585) ? _t1585 : GetC(A_20, "ctx", ref _ic1571[804])))) {
Call(sched_84, V.Undef, SH_50);
}
list_1569 = Arr();
dead_1570 = Arr();
InvokeC(K_39, "forEach", ref _mc1572[206], Fn((V _arrowThis1594, int _argc1586, V g_1592, V key_1593, V _a1590, V _a1591, V[] _rest1587) => {
MC[] _mc1597 = _mc;
IC[] _ic1596 = _ic;
V o_1595 = default;
o_1595 = Call(g_1592, V.Undef);
if (((!(Truthy(o_1595)) || !(Truthy(GetC(o_1595, "el", ref _ic1596[805])))) || !(Truthy(GetC(GetC(o_1595, "el", ref _ic1596[806]), "isConnected", ref _ic1596[807]))))) {
PushC(dead_1570, ref _mc1597[204], key_1593);
} else {
PushC(list_1569, ref _mc1597[205], o_1595);
}
return default;
}, 2, "", true));
InvokeC(dead_1570, "forEach", ref _mc1572[207], Fn((V _arrowThis1605, int _argc1598, V k_1604, V _a1601, V _a1602, V _a1603, V[] _rest1599) => {
return Call(stop_45, V.Undef, k_1604);
}, 1, "", true));
if (Truthy((SH_50 is var _t1606 && !Truthy(_t1606) ? _t1606 : RM_48))) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _mc1572[210], ((V)("[data-kind=\"spk\"]"))), "forEach", ref _mc1572[211], Fn((V _arrowThis1614, int _argc1607, V n_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
MC[] _mc1626 = _mc;
IC[] _ic1616 = _ic;
V t_1615 = default;
t_1615 = GetC(n_1613, "firstElementChild", ref _ic1616[808]);
if (Truthy((t_1615 is var _t1627 && !Truthy(_t1627) ? _t1627 : (!(Truthy(InvokeC(list_1569, "some", ref _mc1626[208], Fn((V _arrowThis1624, int _argc1617, V o_1623, V _a1620, V _a1621, V _a1622, V[] _rest1618) => {
IC[] _ic1625 = _ic;
return (SEq(GetC(o_1623, "el", ref _ic1625[809]), t_1615) ? V.True : V.False);
}, 1, "", true)))) ? V.True : V.False)))) {
PushC(list_1569, ref _mc1626[209], Lit(ref _sh[46], _ln[46], t_1615, L_47));
}
return default;
}, 1, "", true));
}
InvokeC(list_1569, "forEach", ref _mc1572[212], Fn((V _arrowThis1635, int _argc1628, V o_1634, V _a1631, V _a1632, V _a1633, V[] _rest1629) => {
IC[] _ic1636 = _ic;
if (Truthy(beat_1568)) {
Call(bounce_100, V.Undef, GetC(o_1634, "el", ref _ic1636[810]), GetC(o_1634, "fx", ref _ic1636[811]), GetC(beat_1568, "ph", ref _ic1636[812]), GetC(beat_1568, "n", ref _ic1636[813]), now_1567, GetC(beat_1568, "amp", ref _ic1636[814]));
} else {
Call(resetEl_43, V.Undef, GetC(o_1634, "el", ref _ic1636[815]));
}
return default;
}, 1, "", true));
if (Truthy(((SH_50 is var _t1637 && !Truthy(_t1637) ? _t1637 : RM_48) is var _t1638 && !Truthy(_t1638) ? _t1638 : beat_1568))) {
InvokeC(InvokeC(RM_48, "querySelectorAll", ref _mc1572[214], ((V)("[data-kind=\"crew\"]"))), "forEach", ref _mc1572[215], Fn((V _arrowThis1647, int _argc1639, V n_1645, V i_1646, V _a1643, V _a1644, V[] _rest1640) => {
MC[] _mc1653 = _mc;
IC[] _ic1651 = _ic;
V t_1648 = default;
double h_1649 = 0;
V H_1650 = default;
t_1648 = GetC(n_1645, "firstElementChild", ref _ic1651[816]);
if (!(Truthy(t_1648))) {
return default;
}
h_1649 = (NumTruthy((ToNum(Add(GetC(beat_1568, "n", ref _ic1651[818]), i_1646)) % 2D)) ? 0D : FdLibm.Sin((System.Math.PI * ToNum(GetC(beat_1568, "ph", ref _ic1651[817])))));
H_1650 = (GetC(t_1648, "offsetHeight", ref _ic1651[819]) is var _t1652 && Truthy(_t1652) ? _t1652 : ((V)(40D)));
SetC(GetC(t_1648, "style", ref _ic1651[820]), "transformOrigin", ((V)("50% 90%")), ref _ic1651[821]);
SetC(GetC(t_1648, "style", ref _ic1651[822]), "transform", ((V)(JsStrBuf.Begin().S("translateY(").V(InvokeC(((V)((((-h_1649) * ToNum(H_1650)) * 0.08))), "toFixed", ref _mc1653[213], ((V)(2D)))).S("px) scale(").N((1D + (0.04 * h_1649))).S(",").N((1D - (0.03 * h_1649))).S(")").End())), ref _ic1651[823]);
return default;
}, 2, "", true));
}
if (Truthy(((TH_46 is var _t1654 && !Truthy(_t1654) ? _t1654 : L_47) is var _t1655 && !Truthy(_t1655) ? _t1655 : GetC(L_47, "_mn", ref _ic1571[824])))) {
V N_1656 = default;
V sc_1657 = default;
V q_1658 = default;
V cen_1659 = default;
V pl_1660 = default;
N_1656 = GetC(L_47, "_mn", ref _ic1571[825]);
sc_1657 = GetC(TH_46, "screen", ref _ic1571[826]);
q_1658 = (Truthy(sc_1657) ? Call(quad_66, V.Undef, sc_1657) : V.Null);
cen_1659 = (Truthy(q_1658) ? Arr(((V)((ToNum(Add(GetI(GetI(q_1658, 0), 0), GetI(GetI(q_1658, 2), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetI(q_1658, 0), 1), GetI(GetI(q_1658, 2), 1))) / 2D)))) : V.Null);
pl_1660 = (Truthy(GetC(TH_46, "player", ref _ic1571[828])) ? Call(centerOf_65, V.Undef, GetC(TH_46, "player", ref _ic1571[827]), ((V)(0.35))) : V.Null);
if (Truthy((((GetC(TH_46, "synced", ref _ic1571[829]) is var _t1661 && !Truthy(_t1661) ? _t1661 : (!SEq(GetC(TH_46, "edit", ref _ic1571[830]), (false ? V.True : V.False)) ? V.True : V.False)) is var _t1662 && !Truthy(_t1662) ? _t1662 : (!(Truthy(SH_50)) ? V.True : V.False)) is var _t1663 && !Truthy(_t1663) ? _t1663 : cen_1659))) {
V pts_1664 = default;
double pu_1665 = 0;
V off_1666 = default;
JsStrBuf s_1667 = null;
pts_1664 = InvokeC(Arr(cen_1659), "concat", ref _mc1572[218], InvokeC(InvokeC((GetC(TH_46, "spk", ref _ic1571[832]) is var _t1676 && Truthy(_t1676) ? _t1676 : Arr()), "map", ref _mc1572[216], FnTup((V _arrowThis1675, int _argc1668, V u_1674, V _a1671, V _a1672, V _a1673, V[] _rest1669) => {
return CallT(centerOf_65, V.Undef, u_1674, ((V)(0.4)));
}, 1, "", true)), "filter", ref _mc1572[217], GV("Boolean", ref _ic1571[831])));
pu_1665 = FdLibm.Exp(((-((ToNum(now_1567) / 500D) % 1D)) * 4D));
off_1666 = InvokeC(((V)(((-ToNum(now_1567)) * 0.03))), "toFixed", ref _mc1572[219], ((V)(1D)));
s_1667 = new JsStrBuf("");
if (Truthy(pl_1660)) {
InvokeC(pts_1664, "forEach", ref _mc1572[224], Fn((V _arrowThis1684, int _argc1677, V p_1683, V _a1680, V _a1681, V _a1682, V[] _rest1678) => {
MC[] _mc1685 = _mc;
s_1667.S("<line x1=\"").V(InvokeC(GetI(pl_1660, 0), "toFixed", ref _mc1685[220], ((V)(1D)))).S("\" y1=\"").V(InvokeC(GetI(pl_1660, 1), "toFixed", ref _mc1685[221], ((V)(1D)))).S("\" x2=\"").V(InvokeC(GetI(p_1683, 0), "toFixed", ref _mc1685[222], ((V)(1D)))).S("\" y2=\"").V(InvokeC(GetI(p_1683, 1), "toFixed", ref _mc1685[223], ((V)(1D)))).S("\" stroke=\"#6fe39a\" stroke-width=\"2\" stroke-dasharray=\"5 6\" stroke-dashoffset=\"").V(off_1666).S("\" stroke-linecap=\"round\" opacity=\"0.75\"></line>");
return default;
}, 1, "", true));
}
InvokeC(InvokeC((Truthy(pl_1660) ? Arr(pl_1660) : Arr()), "concat", ref _mc1572[231], pts_1664), "forEach", ref _mc1572[232], Fn((V _arrowThis1693, int _argc1686, V p_1692, V _a1689, V _a1690, V _a1691, V[] _rest1687) => {
MC[] _mc1694 = _mc;
s_1667.S("<circle cx=\"").V(InvokeC(GetI(p_1692, 0), "toFixed", ref _mc1694[225], ((V)(1D)))).S("\" cy=\"").V(InvokeC(GetI(p_1692, 1), "toFixed", ref _mc1694[226], ((V)(1D)))).S("\" r=\"").V(InvokeC(((V)((6D + (6D * pu_1665)))), "toFixed", ref _mc1694[227], ((V)(1D)))).S("\" fill=\"#6fe39a\" opacity=\"").V(InvokeC(((V)((0.25 * pu_1665))), "toFixed", ref _mc1694[228], ((V)(2D)))).S("\"></circle><circle cx=\"").V(InvokeC(GetI(p_1692, 0), "toFixed", ref _mc1694[229], ((V)(1D)))).S("\" cy=\"").V(InvokeC(GetI(p_1692, 1), "toFixed", ref _mc1694[230], ((V)(1D)))).S("\" r=\"3.5\" fill=\"#6fe39a\" stroke=\"#1e4a2a\" stroke-width=\"1.5\"></circle>");
return default;
}, 1, "", true));
SetC(GetC(N_1656, "links", ref _ic1571[833]), "innerHTML", ((V)(s_1667.Str)), ref _ic1571[834]);
} else {
SetC(GetC(N_1656, "links", ref _ic1571[835]), "innerHTML", ((V)("")), ref _ic1571[836]);
}
Call(uiUpd_92, V.Undef);
if (Truthy((SH_50 is var _t1695 && !Truthy(_t1695) ? _t1695 : q_1658))) {
V dOp_1696 = default;
V v_1697 = default;
V m_1698 = default;
double s_1699 = 0;
double fin_1700 = 0;
V fe_1701 = default;
V o_1702 = default;
V on_1703 = default;
double R_1704 = 0;
dOp_1696 = (Truthy(GetC(SH_50, "done", ref _ic1571[839])) ? ((V)((1D - ToNum(Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "endA", ref _ic1571[837])) / UP_11)))))))) : InvokeC(E_18, "out", ref _mc1572[233], Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "age", ref _ic1571[838])) / DIM_9))))));
v_1697 = GetC(SH_50, "vid", ref _ic1571[840]);
m_1698 = GetC(sc_1657, "m", ref _ic1571[841]);
s_1699 = Max((ToNum(GetC(sc_1657, "w", ref _ic1571[842])) / 320D), (ToNum(GetC(sc_1657, "h", ref _ic1571[843])) / 180D));
fin_1700 = (Truthy(GetC(SH_50, "done", ref _ic1571[845])) ? (1D - ToNum(Call(cl_17, V.Undef, ((V)(((ToNum(GetC(SH_50, "endA", ref _ic1571[844])) - 0.5) / 0.6)))))) : 1D);
fe_1701 = Call(fzStep_63, V.Undef, N_1656, now_1567);
if (LeN(fe_1701, 0D)) {
SetC(GetC(GetC(v_1697, "root", ref _ic1571[847]), "style", ref _ic1571[848]), "width", ((V)(JsStrBuf.Begin().V(GetC(sc_1657, "w", ref _ic1571[846])).S("px").End())), ref _ic1571[849]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[851]), "style", ref _ic1571[852]), "height", ((V)(JsStrBuf.Begin().V(GetC(sc_1657, "h", ref _ic1571[850])).S("px").End())), ref _ic1571[853]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[854]), "style", ref _ic1571[855]), "transform", ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(m_1698, "map", ref _mc1572[235], Fn((V _arrowThis1712, int _argc1705, V x_1711, V _a1708, V _a1709, V _a1710, V[] _rest1706) => {
MC[] _mc1713 = _mc;
return InvokeC(x_1711, "toFixed", ref _mc1713[234], ((V)(4D)));
}, 1, "", true)), "join", ref _mc1572[236], ((V)(",")))).S(")").End())), ref _ic1571[856]);
SetC(GetC(GetC(v_1697, "st", ref _ic1571[859]), "style", ref _ic1571[860]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)(((ToNum(GetC(sc_1657, "w", ref _ic1571[857])) - (320D * s_1699)) / 2D))), "toFixed", ref _mc1572[237], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(sc_1657, "h", ref _ic1571[858])) - (180D * s_1699)) / 2D))), "toFixed", ref _mc1572[238], ((V)(2D)))).S("px) scale(").V(InvokeC(((V)(s_1699)), "toFixed", ref _mc1572[239], ((V)(4D)))).S(")").End())), ref _ic1571[861]);
} else {
V m0_1714 = default;
V LR_1715 = default;
double kk_1716 = 0;
V mm_1717 = default;
V W_1718 = default;
V Hh_1719 = default;
V sx_1720 = default;
V sy_1721 = default;
V Wt_1722 = default;
V Ht_1723 = default;
double tx_1724 = 0;
double ty_1725 = 0;
double s1_1726 = 0;
V lp_1727 = default;
m0_1714 = ((((ToNum(GetI(m_1698, 0)) * ToNum(GetI(m_1698, 3))) - (ToNum(GetI(m_1698, 1)) * ToNum(GetI(m_1698, 2)))) < 0D) ? Arr(((V)((-ToNum(GetI(m_1698, 0))))), ((V)((-ToNum(GetI(m_1698, 1))))), GetI(m_1698, 2), GetI(m_1698, 3), Add(GetI(m_1698, 4), ((V)((ToNum(GetI(m_1698, 0)) * ToNum(GetC(sc_1657, "w", ref _ic1571[862])))))), Add(GetI(m_1698, 5), ((V)((ToNum(GetI(m_1698, 1)) * ToNum(GetC(sc_1657, "w", ref _ic1571[863]))))))) : m_1698);
LR_1715 = InvokeC(L_47, "getBoundingClientRect", ref _mc1572[240]);
kk_1716 = (ToNum(GetC(LR_1715, "width", ref _ic1571[864])) / ToNum(((GetC(L_47, "offsetWidth", ref _ic1571[865]) is var _t1728 && Truthy(_t1728) ? _t1728 : GetC(LR_1715, "width", ref _ic1571[866])) is var _t1729 && Truthy(_t1729) ? _t1729 : ((V)(1D)))));
mm_1717 = Arr(((V)((ToNum(GetI(m0_1714, 0)) * kk_1716))), ((V)((ToNum(GetI(m0_1714, 1)) * kk_1716))), ((V)((ToNum(GetI(m0_1714, 2)) * kk_1716))), ((V)((ToNum(GetI(m0_1714, 3)) * kk_1716))), Add(GetC(LR_1715, "left", ref _ic1571[867]), ((V)((ToNum(GetI(m0_1714, 4)) * kk_1716)))), Add(GetC(LR_1715, "top", ref _ic1571[868]), ((V)((ToNum(GetI(m0_1714, 5)) * kk_1716)))));
W_1718 = (GetC(GV("window", ref _ic1571[869]), "innerWidth", ref _ic1571[870]) is var _t1730 && Truthy(_t1730) ? _t1730 : ((V)(852D)));
Hh_1719 = (GetC(GV("window", ref _ic1571[871]), "innerHeight", ref _ic1571[872]) is var _t1731 && Truthy(_t1731) ? _t1731 : ((V)(393D)));
sx_1720 = (((V)(Hypot(ToNum(GetI(mm_1717, 0)), ToNum(GetI(mm_1717, 1))))) is var _t1732 && Truthy(_t1732) ? _t1732 : ((V)(1D)));
sy_1721 = (((V)(Hypot(ToNum(GetI(mm_1717, 2)), ToNum(GetI(mm_1717, 3))))) is var _t1733 && Truthy(_t1733) ? _t1733 : ((V)(1D)));
Wt_1722 = ((V)(((ToNum(Hh_1719) * 16D) / 9D)));
Ht_1723 = Hh_1719;
if (Gt(Wt_1722, W_1718)) {
Wt_1722 = W_1718;
Ht_1723 = ((V)(((ToNum(W_1718) * 9D) / 16D)));
}
tx_1724 = ((ToNum(W_1718) - ToNum(Wt_1722)) / 2D);
ty_1725 = ((ToNum(Hh_1719) - ToNum(Ht_1723)) / 2D);
s1_1726 = Min((ToNum(Wt_1722) / 320D), (ToNum(Ht_1723) / 180D));
lp_1727 = Fn((V _arrowThis1742, int _argc1734, V a_1740, V b_1741, V _a1738, V _a1739, V[] _rest1735) => {
return Add(a_1740, ((V)(((ToNum(b_1741) - ToNum(a_1740)) * ToNum(fe_1701)))));
}, 2, "", true);
SetC(FZ_52, "box", Arr(((V)(tx_1724)), ((V)(ty_1725)), Wt_1722, Ht_1723), ref _ic1571[873]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[875]), "style", ref _ic1571[876]), "width", ((V)(JsStrBuf.Begin().V(InvokeC(Call(lp_1727, V.Undef, ((V)((ToNum(GetC(sc_1657, "w", ref _ic1571[874])) * ToNum(sx_1720)))), Wt_1722), "toFixed", ref _mc1572[241], ((V)(2D)))).S("px").End())), ref _ic1571[877]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[879]), "style", ref _ic1571[880]), "height", ((V)(JsStrBuf.Begin().V(InvokeC(Call(lp_1727, V.Undef, ((V)((ToNum(GetC(sc_1657, "h", ref _ic1571[878])) * ToNum(sy_1721)))), Ht_1723), "toFixed", ref _mc1572[242], ((V)(2D)))).S("px").End())), ref _ic1571[881]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[882]), "style", ref _ic1571[883]), "transform", ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(Call(lp_1727, V.Undef, ((V)((ToNum(GetI(mm_1717, 0)) / ToNum(sx_1720)))), ((V)(1D))), Call(lp_1727, V.Undef, ((V)((ToNum(GetI(mm_1717, 1)) / ToNum(sx_1720)))), ((V)(0D))), Call(lp_1727, V.Undef, ((V)((ToNum(GetI(mm_1717, 2)) / ToNum(sy_1721)))), ((V)(0D))), Call(lp_1727, V.Undef, ((V)((ToNum(GetI(mm_1717, 3)) / ToNum(sy_1721)))), ((V)(1D))), Call(lp_1727, V.Undef, GetI(mm_1717, 4), ((V)(tx_1724))), Call(lp_1727, V.Undef, GetI(mm_1717, 5), ((V)(ty_1725)))), "map", ref _mc1572[244], Fn((V _arrowThis1750, int _argc1743, V x_1749, V _a1746, V _a1747, V _a1748, V[] _rest1744) => {
MC[] _mc1751 = _mc;
return InvokeC(x_1749, "toFixed", ref _mc1751[243], ((V)(4D)));
}, 1, "", true)), "join", ref _mc1572[245], ((V)(",")))).S(")").End())), ref _ic1571[884]);
SetC(GetC(GetC(v_1697, "st", ref _ic1571[887]), "style", ref _ic1571[888]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(Call(lp_1727, V.Undef, ((V)((((ToNum(GetC(sc_1657, "w", ref _ic1571[885])) - (320D * s_1699)) / 2D) * ToNum(sx_1720)))), ((V)(((ToNum(Wt_1722) - (320D * s1_1726)) / 2D)))), "toFixed", ref _mc1572[246], ((V)(2D)))).S("px,").V(InvokeC(Call(lp_1727, V.Undef, ((V)((((ToNum(GetC(sc_1657, "h", ref _ic1571[886])) - (180D * s_1699)) / 2D) * ToNum(sy_1721)))), ((V)(((ToNum(Ht_1723) - (180D * s1_1726)) / 2D)))), "toFixed", ref _mc1572[247], ((V)(2D)))).S("px) scale(").V(InvokeC(Call(lp_1727, V.Undef, ((V)((s_1699 * ToNum(sx_1720)))), ((V)(s1_1726))), "toFixed", ref _mc1572[248], ((V)(4D)))).S(",").V(InvokeC(Call(lp_1727, V.Undef, ((V)((s_1699 * ToNum(sy_1721)))), ((V)(s1_1726))), "toFixed", ref _mc1572[249], ((V)(4D)))).S(")").End())), ref _ic1571[889]);
}
o_1702 = InvokeC(v_1697, "upd", ref _mc1572[250], GetC(SH_50, "mt", ref _ic1571[890]));
on_1703 = Call(cl_17, V.Undef, ((V)((((ToNum(GetC(SH_50, "age", ref _ic1571[891])) - DIM_9) + 0.6) / 0.6))));
SetC(GetC(GetC(v_1697, "root", ref _ic1571[892]), "style", ref _ic1571[893]), "opacity", InvokeC(((V)((ToNum(on_1703) * fin_1700))), "toFixed", ref _mc1572[251], ((V)(3D))), ref _ic1571[894]);
SetC(GetC(GetC(v_1697, "root", ref _ic1571[899]), "style", ref _ic1571[900]), "boxShadow", ((V)((GtN(fe_1701, 0D) ? JsStrBuf.Begin().S("0 0 ").V(InvokeC(((V)((50D * ToNum(fe_1701)))), "toFixed", ref _mc1572[252], ((V)(1D)))).S("px ").V(InvokeC(((V)((8D * ToNum(fe_1701)))), "toFixed", ref _mc1572[253], ((V)(1D)))).S("px rgba(").V(GetC(o_1702, "rgb", ref _ic1571[895])).S(",").V(InvokeC(((V)((((0.4 * ToNum(GetC(o_1702, "lit", ref _ic1571[896]))) * ToNum(on_1703)) * Min(1D, ToNum(fe_1701))))), "toFixed", ref _mc1572[254], ((V)(2D)))).S(")").End() : JsStrBuf.Begin().S("0 0 ").V(InvokeC(((V)((8D / Max(0.3, System.Math.Abs(ToNum(GetI(m_1698, 0))))))), "toFixed", ref _mc1572[255], ((V)(1D)))).S("px 2px rgba(").V(GetC(o_1702, "rgb", ref _ic1571[897])).S(",").V(InvokeC(((V)(((0.7 * ToNum(GetC(o_1702, "lit", ref _ic1571[898]))) * ToNum(on_1703)))), "toFixed", ref _mc1572[256], ((V)(2D)))).S(")").End()))), ref _ic1571[901]);
{
V fbOn_1752 = default;
V b_1753 = default;
V bo_1754 = default;
fbOn_1752 = (false ? V.True : V.False);
b_1753 = GetC(N_1656, "fb", ref _ic1571[902]);
if (Truthy(fbOn_1752)) {
V a_1755 = default;
Tup d1_1756 = default;
Tup d2_1757 = default;
V l1_1758 = default;
V l2_1759 = default;
double i1_1760 = 0;
double i2_1761 = 0;
a_1755 = GetI(q_1658, 1);
d1_1756 = new Tup(((V)((ToNum(GetI(GetI(q_1658, 0), 0)) - ToNum(GetI(a_1755, 0))))), ((V)((ToNum(GetI(GetI(q_1658, 0), 1)) - ToNum(GetI(a_1755, 1))))));
d2_1757 = new Tup(((V)((ToNum(GetI(GetI(q_1658, 2), 0)) - ToNum(GetI(a_1755, 0))))), ((V)((ToNum(GetI(GetI(q_1658, 2), 1)) - ToNum(GetI(a_1755, 1))))));
l1_1758 = (((V)(Hypot(ToNum(d1_1756.Get(0)), ToNum(d1_1756.Get(1))))) is var _t1762 && Truthy(_t1762) ? _t1762 : ((V)(1D)));
l2_1759 = (((V)(Hypot(ToNum(d2_1757.Get(0)), ToNum(d2_1757.Get(1))))) is var _t1763 && Truthy(_t1763) ? _t1763 : ((V)(1D)));
i1_1760 = (Min(24D, (ToNum(l1_1758) * 0.2)) / ToNum(l1_1758));
i2_1761 = (Min(24D, (ToNum(l2_1759) * 0.25)) / ToNum(l2_1759));
SetC(GetC(b_1753, "style", ref _ic1571[903]), "left", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Add(Add(GetI(a_1755, 0), ((V)((ToNum(d1_1756.Get(0)) * i1_1760)))), ((V)((ToNum(d2_1757.Get(0)) * i2_1761))))) - 17D))), "toFixed", ref _mc1572[257], ((V)(1D)))).S("px").End())), ref _ic1571[904]);
SetC(GetC(b_1753, "style", ref _ic1571[905]), "top", ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Add(Add(GetI(a_1755, 1), ((V)((ToNum(d1_1756.Get(1)) * i1_1760)))), ((V)((ToNum(d2_1757.Get(1)) * i2_1761))))) - 17D))), "toFixed", ref _mc1572[258], ((V)(1D)))).S("px").End())), ref _ic1571[906]);
}
bo_1754 = ((V)((Truthy(fbOn_1752) ? "1" : "0")));
if (!SEq(GetC(GetC(b_1753, "style", ref _ic1571[907]), "opacity", ref _ic1571[908]), bo_1754)) {
SetC(GetC(b_1753, "style", ref _ic1571[909]), "opacity", bo_1754, ref _ic1571[910]);
SetC(GetC(b_1753, "style", ref _ic1571[911]), "transform", ((V)((Truthy(fbOn_1752) ? "scale(1)" : "scale(0.6)"))), ref _ic1571[912]);
SetC(GetC(b_1753, "style", ref _ic1571[913]), "pointerEvents", ((V)((Truthy(fbOn_1752) ? "auto" : "none"))), ref _ic1571[914]);
}
}
R_1704 = (Max(System.Math.Abs((ToNum(GetI(GetI(q_1658, 1), 0)) - ToNum(GetI(GetI(q_1658, 0), 0)))), 80D) * 1.4);
SetC(GetC(GetC(N_1656, "dim", ref _ic1571[915]), "style", ref _ic1571[916]), "opacity", InvokeC(dOp_1696, "toFixed", ref _mc1572[259], ((V)(3D))), ref _ic1571[917]);
SetC(GetC(GetC(N_1656, "dim", ref _ic1571[921]), "style", ref _ic1571[922]), "background", ((V)(JsStrBuf.Begin().S("radial-gradient(circle at ").V(InvokeC(Add(GetI(cen_1659, 0), ((V)(60D))), "toFixed", ref _mc1572[260], ((V)(0D)))).S("px ").V(InvokeC(Add(GetI(cen_1659, 1), ((V)(60D))), "toFixed", ref _mc1572[261], ((V)(0D)))).S("px, rgba(").V(GetC(o_1702, "rgb", ref _ic1571[918])).S(",").V(InvokeC(((V)(((0.3 * ToNum(GetC(o_1702, "lit", ref _ic1571[919]))) * ToNum(on_1703)))), "toFixed", ref _mc1572[262], ((V)(2D)))).S(") 0, rgba(").V(GetC(o_1702, "rgb", ref _ic1571[920])).S(",0) ").V(InvokeC(((V)(R_1704)), "toFixed", ref _mc1572[263], ((V)(0D)))).S("px), radial-gradient(ellipse at ").V(InvokeC(Add(GetI(cen_1659, 0), ((V)(60D))), "toFixed", ref _mc1572[264], ((V)(0D)))).S("px ").V(InvokeC(Add(GetI(cen_1659, 1), ((V)(60D))), "toFixed", ref _mc1572[265], ((V)(0D)))).S("px, rgba(8,5,18,0.5), rgba(8,5,18,0.88) 70%)").End())), ref _ic1571[923]);
if (Truthy(pl_1660)) {
InvokeC(GetC(N_1656, "beam", ref _ic1571[924]), "setAttribute", ref _mc1572[271], ((V)("points")), InvokeC(InvokeC(Call(hull_67, V.Undef, InvokeC(Arr(pl_1660), "concat", ref _mc1572[268], q_1658)), "map", ref _mc1572[269], Fn((V _arrowThis1771, int _argc1764, V p_1770, V _a1767, V _a1768, V _a1769, V[] _rest1765) => {
MC[] _mc1772 = _mc;
return ((V)(JsStrBuf.Begin().V(InvokeC(GetI(p_1770, 0), "toFixed", ref _mc1772[266], ((V)(1D)))).S(",").V(InvokeC(GetI(p_1770, 1), "toFixed", ref _mc1772[267], ((V)(1D)))).End()));
}, 1, "", true)), "join", ref _mc1572[270], ((V)(" "))));
InvokeC(GetC(N_1656, "grad", ref _ic1571[925]), "setAttribute", ref _mc1572[272], ((V)("x1")), GetI(pl_1660, 0));
InvokeC(GetC(N_1656, "grad", ref _ic1571[926]), "setAttribute", ref _mc1572[273], ((V)("y1")), GetI(pl_1660, 1));
InvokeC(GetC(N_1656, "grad", ref _ic1571[927]), "setAttribute", ref _mc1572[274], ((V)("x2")), GetI(cen_1659, 0));
InvokeC(GetC(N_1656, "grad", ref _ic1571[928]), "setAttribute", ref _mc1572[275], ((V)("y2")), GetI(cen_1659, 1));
InvokeC(GetC(N_1656, "beam", ref _ic1571[932]), "setAttribute", ref _mc1572[277], ((V)("opacity")), InvokeC(((V)((((0.32 * ToNum(on_1703)) * Min(1D, ToNum(Add(GetC(o_1702, "lit", ref _ic1571[929]), ((V)(0.2)))))) * (Truthy(GetC(SH_50, "done", ref _ic1571[931])) ? (1D - ToNum(Call(cl_17, V.Undef, ((V)((ToNum(GetC(SH_50, "endA", ref _ic1571[930])) / 0.6)))))) : 1D)))), "toFixed", ref _mc1572[276], ((V)(3D))));
} else {
InvokeC(GetC(N_1656, "beam", ref _ic1571[933]), "setAttribute", ref _mc1572[278], ((V)("opacity")), ((V)("0")));
}
}
}
if (Truthy(((GetC(K_39, "size", ref _ic1571[934]) is var _t1773 && Truthy(_t1773) ? _t1773 : SH_50) is var _t1775 && Truthy(_t1775) ? _t1775 : (TH_46 is var _t1774 && !Truthy(_t1774) ? _t1774 : GetC(TH_46, "synced", ref _ic1571[935]))))) {
Call(loop_98, V.Undef);
}
return default;
}, 0, "frame", false);
emit_103 = Fn((V _self1776, int _argc1777, V _a1779, V _a1780, V _a1781, V _a1782, V[] _rest1778) => {
MC[] _mc1793 = _mc;
if (_self1776.IsNullish) _self1776 = GlobalV;
InvokeC(subs_102, "forEach", ref _mc1793[279], Fn((V _arrowThis1790, int _argc1783, V f_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
try {
Call(f_1789, V.Undef);
} catch (System.Exception _ex1791) {
V e_1792 = default;
e_1792 = Caught(_ex1791);

}
return default;
}, 1, "", true));
return default;
}, 0, "emit", false);
if (Truthy(GetC(GV("window", ref _ic1794[936]), "MovieNight", ref _ic1794[937]))) {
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
csrc_16 = Fn((V _arrowThis1802, int _argc1795, V k_1801, V _a1798, V _a1799, V _a1800, V[] _rest1796) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_1801).S("/").V(k_1801).S("-front.svg").End()));
}, 1, "", true);
cl_17 = Fn((V _arrowThis1814, int _argc1803, V v_1809, V _a1806, V _a1807, V _a1808, V[] _rest1804) => {
V a_1811 = default;
V b_1813 = default;
{ V _t1810 = _a1806; if (_t1810.IsUndef) _t1810 = ((V)(0D));
a_1811 = _t1810; }
{ V _t1812 = _a1807; if (_t1812.IsUndef) _t1812 = ((V)(1D));
b_1813 = _t1812; }
return ((V)(Max(ToNum(a_1811), Min(ToNum(b_1813), ToNum(v_1809)))));
}, 3, "", true);
E_18 = Lit(ref _sh[47], _ln[47], Fn((V _arrowThis1822, int _argc1815, V x_1821, V _a1818, V _a1819, V _a1820, V[] _rest1816) => {
return ((V)((1D - Pow((1D - ToNum(x_1821)), 3D))));
}, 1, "out", true), Fn((V _arrowThis1830, int _argc1823, V x_1829, V _a1826, V _a1827, V _a1828, V[] _rest1824) => {
double c1_1831 = 0;
double c3_1832 = 0;
c1_1831 = 1.70158;
c3_1832 = (c1_1831 + 1D);
return ((V)(((1D + (c3_1832 * Pow((ToNum(x_1829) - 1D), 3D))) + (c1_1831 * Pow((ToNum(x_1829) - 1D), 2D)))));
return default;
}, 1, "back", true));
P_19 = Fn((V _arrowThis1845, int _argc1833, V t_1839, V a_1840, V b_1841, V _a1838, V[] _rest1834) => {
IC[] _ic1843 = _ic;
V e_1844 = default;
{ V _t1842 = _a1838; if (_t1842.IsUndef) _t1842 = GetC(E_18, "out", ref _ic1843[938]);
e_1844 = _t1842; }
return Call(e_1844, V.Undef, Call(cl_17, V.Undef, ((V)(((ToNum(t_1839) - ToNum(a_1840)) / (ToNum(b_1841) - ToNum(a_1840)))))));
}, 4, "", true);
A_20 = Lit(ref _sh[48], _ln[48], V.Null, V.Null, V.Null);
CUR_21 = V.Null;
InvokeC(Arr(((V)("pointerdown")), ((V)("keydown")), ((V)("touchstart"))), "forEach", ref _mc1863[281], Fn((V _arrowThis1853, int _argc1846, V ev_1852, V _a1849, V _a1850, V _a1851, V[] _rest1847) => {
MC[] _mc1862 = _mc;
IC[] _ic1861 = _ic;
return InvokeC(GV("window", ref _ic1861[939]), "addEventListener", ref _mc1862[280], ev_1852, Fn((V _arrowThis1860, int _argc1854, V _a1856, V _a1857, V _a1858, V _a1859, V[] _rest1855) => {
return Call(ac_22, V.Undef);
}, 0, "", true), Lit(ref _sh[49], _ln[49], (true ? V.True : V.False), (true ? V.True : V.False)));
}, 1, "", true));
mtof_23 = Fn((V _arrowThis1871, int _argc1864, V m_1870, V _a1867, V _a1868, V _a1869, V[] _rest1865) => {
return ((V)((440D * Pow(2D, ((ToNum(m_1870) - 69D) / 12D)))));
}, 1, "", true);
kick_27 = Fn((V _arrowThis1881, int _argc1872, V t_1878, V _a1875, V _a1876, V _a1877, V[] _rest1873) => {
V v_1880 = default;
{ V _t1879 = _a1875; if (_t1879.IsUndef) _t1879 = ((V)(0.9));
v_1880 = _t1879; }
return Call(tone_25, V.Undef, t_1878, ((V)(150D)), ((V)(0.32)), Lit(ref _sh[50], _ln[50], ((V)(42D)), ((V)(0.12)), v_1880, ((V)(0.002))));
}, 2, "", true);
snare_28 = Fn((V _arrowThis1891, int _argc1882, V t_1888, V _a1885, V _a1886, V _a1887, V[] _rest1883) => {
V v_1890 = default;
{ V _t1889 = _a1885; if (_t1889.IsUndef) _t1889 = ((V)(0.32));
v_1890 = _t1889; }
Call(noise_26, V.Undef, t_1888, ((V)(0.16)), Lit(ref _sh[51], _ln[51], ((V)("bandpass")), ((V)(1800D)), ((V)(0.8)), v_1890));
Call(tone_25, V.Undef, t_1888, ((V)(220D)), ((V)(0.08)), Lit(ref _sh[52], _ln[52], ((V)(160D)), ((V)((ToNum(v_1890) * 0.5))), ((V)("triangle"))));
return default;
}, 2, "", true);
hat_29 = Fn((V _arrowThis1901, int _argc1892, V t_1898, V _a1895, V _a1896, V _a1897, V[] _rest1893) => {
V v_1900 = default;
{ V _t1899 = _a1895; if (_t1899.IsUndef) _t1899 = ((V)(0.07));
v_1900 = _t1899; }
return Call(noise_26, V.Undef, t_1898, ((V)(0.04)), Lit(ref _sh[53], _ln[53], ((V)(7500D)), v_1900));
}, 2, "", true);
bass_30 = Fn((V _arrowThis1912, int _argc1902, V t_1908, V m_1909, V _a1906, V _a1907, V[] _rest1903) => {
V v_1911 = default;
{ V _t1910 = _a1906; if (_t1910.IsUndef) _t1910 = ((V)(0.26));
v_1911 = _t1910; }
return Call(tone_25, V.Undef, t_1908, ((V)(H1913(ToNum(m_1909)))), ((V)(0.2)), Lit(ref _sh[54], _ln[54], ((V)("sawtooth")), ((V)(520D)), v_1911, ((V)(0.008))));
}, 3, "", true);
lead_31 = Fn((V _arrowThis1926, int _argc1914, V t_1920, V m_1921, V _a1918, V _a1919, V[] _rest1915) => {
V d_1923 = default;
V v_1925 = default;
{ V _t1922 = _a1918; if (_t1922.IsUndef) _t1922 = ((V)(0.18));
d_1923 = _t1922; }
{ V _t1924 = _a1919; if (_t1924.IsUndef) _t1924 = ((V)(0.1));
v_1925 = _t1924; }
Call(tone_25, V.Undef, t_1920, ((V)(H1913(ToNum(m_1921)))), d_1923, Lit(ref _sh[55], _ln[55], ((V)("square")), ((V)(2600D)), v_1925, ((V)(0.006))));
Call(tone_25, V.Undef, t_1920, ((V)(H1913(ToNum(Add(m_1921, ((V)(12D))))))), ((V)((ToNum(d_1923) * 0.7))), Lit(ref _sh[56], _ln[56], ((V)("triangle")), ((V)((ToNum(v_1925) * 0.4)))));
return default;
}, 4, "", true);
bell_32 = Fn((V _arrowThis1939, int _argc1927, V t_1933, V m_1934, V _a1931, V _a1932, V[] _rest1928) => {
V d_1936 = default;
V v_1938 = default;
{ V _t1935 = _a1931; if (_t1935.IsUndef) _t1935 = ((V)(0.5));
d_1936 = _t1935; }
{ V _t1937 = _a1932; if (_t1937.IsUndef) _t1937 = ((V)(0.12));
v_1938 = _t1937; }
Call(tone_25, V.Undef, t_1933, ((V)(H1913(ToNum(m_1934)))), d_1936, Lit(ref _sh[57], _ln[57], v_1938));
Call(tone_25, V.Undef, t_1933, ((V)((H1913(ToNum(m_1934)) * 2.76))), ((V)((ToNum(d_1936) * 0.4))), Lit(ref _sh[58], _ln[58], ((V)((ToNum(v_1938) * 0.25)))));
return default;
}, 4, "", true);
chord_33 = Fn((V _arrowThis1951, int _argc1940, V t_1946, V ms_1947, V d_1948, V _a1945, V[] _rest1941) => {
MC[] _mc1960 = _mc;
V v_1950 = default;
{ V _t1949 = _a1945; if (_t1949.IsUndef) _t1949 = ((V)(0.06));
v_1950 = _t1949; }
return InvokeC(ms_1947, "forEach", ref _mc1960[282], Fn((V _arrowThis1959, int _argc1952, V m_1958, V _a1955, V _a1956, V _a1957, V[] _rest1953) => {
return Call(tone_25, V.Undef, t_1946, ((V)(H1913(ToNum(m_1958)))), d_1948, Lit(ref _sh[59], _ln[59], ((V)("sawtooth")), ((V)(1800D)), v_1950, ((V)(0.01))));
}, 1, "", true));
}, 4, "", true);
crash_34 = Fn((V _arrowThis1970, int _argc1961, V t_1967, V _a1964, V _a1965, V _a1966, V[] _rest1962) => {
V v_1969 = default;
{ V _t1968 = _a1964; if (_t1968.IsUndef) _t1968 = ((V)(0.18));
v_1969 = _t1968; }
return Call(noise_26, V.Undef, t_1967, ((V)(1.3)), Lit(ref _sh[60], _ln[60], ((V)(5000D)), v_1969));
}, 2, "", true);
squishS_35 = Fn((V _arrowThis1979, int _argc1971, V t_1977, V k_1978, V _a1975, V _a1976, V[] _rest1972) => {
Call(tone_25, V.Undef, t_1977, ((V)((280D - (ToNum(k_1978) * 10D)))), ((V)(0.2)), Lit(ref _sh[61], _ln[61], ((V)(90D)), ((V)(0.15)), ((V)(0.5))));
Call(tone_25, V.Undef, Add(t_1977, ((V)(0.04))), ((V)((520D + (ToNum(k_1978) * 80D)))), ((V)(0.1)), Lit(ref _sh[62], _ln[62], ((V)((1100D + (ToNum(k_1978) * 120D)))), ((V)(0.07)), ((V)(0.18))));
return default;
}, 2, "", true);
PROG_36 = Arr(Arr(((V)(36D)), Arr(((V)(60D)), ((V)(64D)), ((V)(67D)))), Arr(((V)(33D)), Arr(((V)(57D)), ((V)(60D)), ((V)(64D)))), Arr(((V)(29D)), Arr(((V)(53D)), ((V)(57D)), ((V)(60D)))), Arr(((V)(31D)), Arr(((V)(55D)), ((V)(59D)), ((V)(62D)))));
MEL_37 = Arr(((V)(76D)), ((V)(0D)), ((V)(79D)), ((V)(0D)), ((V)(81D)), ((V)(79D)), ((V)(76D)), ((V)(0D)), ((V)(74D)), ((V)(0D)), ((V)(76D)), ((V)(72D)), ((V)(0D)), ((V)(74D)), ((V)(76D)), ((V)(0D)));
K_39 = New(GV("Map", ref _ic1794[940]));
J_40 = Lit(ref _sh[63], _ln[63], (false ? V.True : V.False), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), V.Null);
TH_46 = V.Null;
L_47 = V.Null;
RM_48 = V.Null;
prevReady_49 = (false ? V.True : V.False);
SH_50 = V.Null;
ART_51 = V.Null;
FZ_52 = Lit(ref _sh[64], _ln[64], (false ? V.True : V.False), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), V.Null);
FZD_53 = 0.75;
noProp_54 = Fn((V _arrowThis1987, int _argc1980, V n_1986, V _a1983, V _a1984, V _a1985, V[] _rest1981) => {
MC[] _mc2006 = _mc;
return InvokeC(Arr(((V)("pointerdown")), ((V)("pointerup")), ((V)("click")), ((V)("mousedown")), ((V)("touchstart")), ((V)("wheel")), ((V)("contextmenu"))), "forEach", ref _mc2006[285], Fn((V _arrowThis1995, int _argc1988, V ev_1994, V _a1991, V _a1992, V _a1993, V[] _rest1989) => {
MC[] _mc2005 = _mc;
return InvokeC(n_1986, "addEventListener", ref _mc2005[284], ev_1994, Fn((V _arrowThis2003, int _argc1996, V e_2002, V _a1999, V _a2000, V _a2001, V[] _rest1997) => {
MC[] _mc2004 = _mc;
return InvokeC(e_2002, "stopPropagation", ref _mc2004[283]);
}, 1, "", true));
}, 1, "", true));
}, 1, "", true);
InvokeC(Arr(((V)("fullscreenchange")), ((V)("webkitfullscreenchange"))), "forEach", ref _mc1863[288], Fn((V _arrowThis2014, int _argc2007, V ev_2013, V _a2010, V _a2011, V _a2012, V[] _rest2008) => {
MC[] _mc2028 = _mc;
IC[] _ic2027 = _ic;
return InvokeC(GV("document", ref _ic2027[948]), "addEventListener", ref _mc2028[287], ev_2013, Fn((V _arrowThis2021, int _argc2015, V _a2017, V _a2018, V _a2019, V _a2020, V[] _rest2016) => {
MC[] _mc2025 = _mc;
IC[] _ic2022 = _ic;
if (Truthy((((!(Truthy((GetC(GV("document", ref _ic2022[941]), "fullscreenElement", ref _ic2022[942]) is var _t2023 && Truthy(_t2023) ? _t2023 : GetC(GV("document", ref _ic2022[943]), "webkitFullscreenElement", ref _ic2022[944])))) ? V.True : V.False) is var _t2024 && !Truthy(_t2024) ? _t2024 : GetC(FZ_52, "on", ref _ic2022[945])) is var _t2026 && !Truthy(_t2026) ? _t2026 : (((ToNum(InvokeC(GV("performance", ref _ic2022[946]), "now", ref _mc2025[286])) - ToNum(GetC(FZ_52, "last", ref _ic2022[947]))) > 400D) ? V.True : V.False)))) {
Call(focus_58, V.Undef, (false ? V.True : V.False));
}
return default;
}, 0, "", true));
}, 1, "", true));
bk_62 = Fn((V _arrowThis2035, int _argc2029, V x_455, V _a2032, V _a2033, V _a2034, V[] _rest2030) => {
return ((V)(((1D + (2D * Pow((ToNum(x_455) - 1D), 3D))) + Pow((ToNum(x_455) - 1D), 2D))));
}, 1, "", true);
ML_68 = Fn((V _arrowThis2042, int _argc2036, V _a2038, V _a2039, V _a2040, V _a2041, V[] _rest2037) => {
IC[] _ic2043 = _ic;
return ((GetC(GV("window", ref _ic2043[949]), "SquadMovies", ref _ic2043[950]) is var _t2044 && !Truthy(_t2044) ? _t2044 : GetC(GetC(GV("window", ref _ic2043[951]), "SquadMovies", ref _ic2043[952]), "list", ref _ic2043[953])) is var _t2045 && Truthy(_t2045) ? _t2045 : Arr());
}, 0, "", true);
AdMv_69 = Lit(ref _sh[65], _ln[65], ((V)("ad")), ((V)(0D)), ((V)("Squish Squad trailer")), ((V)(AD_10)), (true ? V.True : V.False));
lsG_70 = Fn((V _arrowThis2053, int _argc2046, V k_2052, V _a2049, V _a2050, V _a2051, V[] _rest2047) => {
MC[] _mc2055 = _mc;
IC[] _ic2054 = _ic;
try {
return InvokeC(GV("localStorage", ref _ic2054[954]), "getItem", ref _mc2055[289], k_2052);
} catch (System.Exception _ex2056) {
V e_2057 = default;
e_2057 = Caught(_ex2056);
return V.Null;
}
return default;
}, 1, "", true);
lsS_71 = Fn((V _arrowThis2066, int _argc2058, V k_2064, V v_2065, V _a2062, V _a2063, V[] _rest2059) => {
MC[] _mc2068 = _mc;
IC[] _ic2067 = _ic;
try {
if (v_2065.IsNullish) {
InvokeC(GV("localStorage", ref _ic2067[955]), "removeItem", ref _mc2068[290], k_2064);
} else {
InvokeC(GV("localStorage", ref _ic2067[956]), "setItem", ref _mc2068[291], k_2064, ((V)(ToStrS(v_2065))));
}
} catch (System.Exception _ex2069) {
V e_2070 = default;
e_2070 = Caught(_ex2069);

}
return default;
}, 2, "", true);
fmt_72 = Fn((V _arrowThis2078, int _argc2071, V s_2077, V _a2074, V _a2075, V _a2076, V[] _rest2072) => {
MC[] _mc2079 = _mc;
return ((V)(JsStrBuf.Begin().N(System.Math.Floor((ToNum(s_2077) / 60D))).S(":").V(InvokeC(((V)(ToStrS(((V)(System.Math.Floor((ToNum(s_2077) % 60D))))))), "padStart", ref _mc2079[292], ((V)(2D)), ((V)("0")))).End()));
}, 1, "", true);
REACT_73 = V.Null;
CAST_74 = Arr();
ICON_89 = Lit(ref _sh[66], _ln[66], ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><rect x=\"3\" y=\"2\" width=\"3.6\" height=\"12\" rx=\"1.2\" fill=\"currentColor\"></rect><rect x=\"9.4\" y=\"2\" width=\"3.6\" height=\"12\" rx=\"1.2\" fill=\"currentColor\"></rect></svg>")), ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><path d=\"M4.5 2.5 L13.5 8 L4.5 13.5Z\" fill=\"currentColor\" stroke=\"currentColor\" stroke-width=\"1.4\" stroke-linejoin=\"round\"></path></svg>")), ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\"><path d=\"M3 4h10M3 8h10M3 12h10\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\"></path></svg>")), ((V)("<svg viewBox=\"0 0 16 16\" width=\"14\" height=\"14\"><path d=\"M2.5 3 L8 8 L2.5 13Z M7.5 3 L13 8 L7.5 13Z\" fill=\"currentColor\" stroke=\"currentColor\" stroke-width=\"1\" stroke-linejoin=\"round\"></path><rect x=\"12.6\" y=\"3\" width=\"2\" height=\"10\" rx=\"0.8\" fill=\"currentColor\"></rect></svg>")), ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.1\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M2.5 6.2V2.5h3.7M9.8 2.5h3.7v3.7M13.5 9.8v3.7H9.8M6.2 13.5H2.5V9.8\"></path></svg>")), ((V)("<svg viewBox=\"0 0 16 16\" width=\"15\" height=\"15\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2.1\" stroke-linecap=\"round\" stroke-linejoin=\"round\"><path d=\"M6 2.5V6H2.5M13.5 6H10V2.5M10 13.5V10h3.5M2.5 10H6v3.5\"></path></svg>")));
OUT_94 = Fn((V _arrowThis2088, int _argc2080, V c_2086, V w_2087, V _a2084, V _a2085, V[] _rest2081) => {
MC[] _mc2101 = _mc;
return ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(Arr(Arr(w_2087, ((V)(0D))), Arr(((V)((-ToNum(w_2087)))), ((V)(0D))), Arr(((V)(0D)), w_2087), Arr(((V)(0D)), ((V)((-ToNum(w_2087))))), Arr(((V)((ToNum(w_2087) * 0.7))), ((V)((ToNum(w_2087) * 0.7)))), Arr(((V)(((-ToNum(w_2087)) * 0.7))), ((V)((ToNum(w_2087) * 0.7)))), Arr(((V)((ToNum(w_2087) * 0.7))), ((V)(((-ToNum(w_2087)) * 0.7)))), Arr(((V)(((-ToNum(w_2087)) * 0.7))), ((V)(((-ToNum(w_2087)) * 0.7))))), "map", ref _mc2101[293], Fn((V _arrowThis2100, int _argc2089, V _a2091, V _a2092, V _a2093, V _a2094, V[] _rest2090) => {
V x_2097 = default;
V y_2099 = default;
{ V _t2095 = ListOf(_a2091);
{ V _t2096 = GetIdx(_t2095, 0D);
x_2097 = _t2096; }
{ V _t2098 = GetIdx(_t2095, 1D);
y_2099 = _t2098; }
}
return ((V)(JsStrBuf.Begin().V(x_2097).S("px ").V(y_2099).S("px 0 ").V(c_2086).End()));
}, 1, "", true)), "join", ref _mc2101[294], ((V)(",")))).S(",0 ").V(Add(w_2087, ((V)(1.5)))).S("px 0 ").V(c_2086).End()));
}, 2, "", true);
RAF_96 = ((V)(0D));
TO_97 = ((V)(0D));
subs_102 = New(GV("Set", ref _ic1794[957]));
SetC(GV("window", ref _ic1794[987]), "MovieNight", Lit(ref _sh[68], _ln[68], Fn((V _arrowThis2109, int _argc2102, V v_2108, V _a2105, V _a2106, V _a2107, V[] _rest2103) => {
MC[] _mc2112 = _mc;
IC[] _ic2110 = _ic;
SetC(J_40, "mute", (!(!(Truthy(v_2108))) ? V.True : V.False), ref _ic2110[958]);
if (Truthy((GetC(J_40, "bus", ref _ic2110[959]) is var _t2111 && !Truthy(_t2111) ? _t2111 : GetC(A_20, "ctx", ref _ic2110[960])))) {
InvokeC(GetC(GetC(J_40, "bus", ref _ic2110[963]), "gain", ref _ic2110[964]), "setTargetAtTime", ref _mc2112[295], ((V)((Truthy(v_2108) ? 0.0001 : 1D))), GetC(GetC(A_20, "ctx", ref _ic2110[961]), "currentTime", ref _ic2110[962]), ((V)(0.05)));
}
return default;
}, 1, "jamMute", true), toggle_44, stop_45, Fn((V _arrowThis2120, int _argc2113, V k_2119, V _a2116, V _a2117, V _a2118, V[] _rest2114) => {
MC[] _mc2121 = _mc;
return InvokeC(K_39, "has", ref _mc2121[296], k_2119);
}, 1, "isOn", true), theater_64, Fn((V _arrowThis2129, int _argc2122, V id_2128, V _a2125, V _a2126, V _a2127, V[] _rest2123) => {
return Call(play_82, V.Undef, id_2128);
}, 1, "play", true), stopShow_88, Fn((V _arrowThis2136, int _argc2130, V _a2132, V _a2133, V _a2134, V _a2135, V[] _rest2131) => {
return (!(!(Truthy(SH_50))) ? V.True : V.False);
}, 0, "showing", true), Fn((V _arrowThis2143, int _argc2137, V _a2139, V _a2140, V _a2141, V _a2142, V[] _rest2138) => {
IC[] _ic2144 = _ic;
return (!(!(Truthy((SH_50 is var _t2145 && !Truthy(_t2145) ? _t2145 : GetC(SH_50, "pause", ref _ic2144[965]))))) ? V.True : V.False);
}, 0, "paused", true), Fn((V _arrowThis2152, int _argc2146, V _a2148, V _a2149, V _a2150, V _a2151, V[] _rest2147) => {
return Call(setPause_83, V.Undef, (true ? V.True : V.False));
}, 0, "pause", true), Fn((V _arrowThis2159, int _argc2153, V _a2155, V _a2156, V _a2157, V _a2158, V[] _rest2154) => {
return Call(setPause_83, V.Undef, (false ? V.True : V.False));
}, 0, "resume", true), Fn((V _arrowThis2166, int _argc2160, V _a2162, V _a2163, V _a2164, V _a2165, V[] _rest2161) => {
IC[] _ic2167 = _ic;
if (Truthy(SH_50)) {
Call(setPause_83, V.Undef, (!(Truthy(GetC(SH_50, "pause", ref _ic2167[966]))) ? V.True : V.False));
}
return default;
}, 0, "togglePause", true), Fn((V _arrowThis2175, int _argc2168, V v_2174, V _a2171, V _a2172, V _a2173, V[] _rest2169) => {
IC[] _ic2176 = _ic;
return Call(focus_58, V.Undef, (SEq(v_2174, V.Undef) ? (!(Truthy(GetC(FZ_52, "on", ref _ic2176[967]))) ? V.True : V.False) : v_2174));
}, 1, "focus", true), Fn((V _arrowThis2183, int _argc2177, V _a2179, V _a2180, V _a2181, V _a2182, V[] _rest2178) => {
IC[] _ic2184 = _ic;
return GetC(FZ_52, "on", ref _ic2184[968]);
}, 0, "focused", true), Fn((V _arrowThis2192, int _argc2185, V f_2191, V _a2188, V _a2189, V _a2190, V[] _rest2186) => {
REACT_73 = f_2191;
return default;
}, 1, "onReact", true), Fn((V _arrowThis2200, int _argc2193, V v_2199, V _a2196, V _a2197, V _a2198, V[] _rest2194) => {
if (!SEq(v_2199, V.Undef)) {
CAST_74 = (v_2199.IsArr ? v_2199 : Arr());
}
return CAST_74;
return default;
}, 1, "cast", true), Fn((V _arrowThis2207, int _argc2201, V _a2203, V _a2204, V _a2205, V _a2206, V[] _rest2202) => {
IC[] _ic2208 = _ic;
return (SH_50 is var _t2209 && !Truthy(_t2209) ? _t2209 : Lit(ref _sh[67], _ln[67], GetC(GetC(SH_50, "mv", ref _ic2208[969]), "id", ref _ic2208[970]), GetC(GetC(SH_50, "mv", ref _ic2208[971]), "title", ref _ic2208[972]), GetC(SH_50, "mt", ref _ic2208[973]), GetC(GetC(SH_50, "mv", ref _ic2208[974]), "dur", ref _ic2208[975]), GetC(SH_50, "pause", ref _ic2208[976])));
}, 0, "now", true), Fn((V _arrowThis2217, int _argc2210, V s_2216, V _a2213, V _a2214, V _a2215, V[] _rest2211) => {
IC[] _ic2218 = _ic;
if (Truthy(SH_50)) {
SetC(SH_50, "mt", s_2216, ref _ic2218[977]);
SetC(SH_50, "age", ((V)(Max(ToNum(GetC(SH_50, "age", ref _ic2218[978])), (DIM_9 + 1D)))), ref _ic2218[979]);
if (Truthy((GetC(A_20, "ctx", ref _ic2218[980]) is var _t2219 && !Truthy(_t2219) ? _t2219 : GetC(SH_50, "bus", ref _ic2218[981])))) {
SetC(SH_50, "a0", ((V)((ToNum(GetC(GetC(A_20, "ctx", ref _ic2218[982]), "currentTime", ref _ic2218[983])) - ToNum(s_2216)))), ref _ic2218[984]);
SetC(SH_50, "ei", Call(idxOf_80, V.Undef, GetC(SH_50, "mv", ref _ic2218[985]), s_2216), ref _ic2218[986]);
}
Call(frame_101, V.Undef);
}
return default;
}, 1, "_seek", true), Fn((V _arrowThis2227, int _argc2220, V f_2226, V _a2223, V _a2224, V _a2225, V[] _rest2221) => {
MC[] _mc2228 = _mc;
InvokeC(subs_102, "add", ref _mc2228[297], f_2226);
return Fn((V _arrowThis2235, int _argc2229, V _a2231, V _a2232, V _a2233, V _a2234, V[] _rest2230) => {
MC[] _mc2236 = _mc;
return InvokeC(subs_102, "delete", ref _mc2236[298], f_2226);
}, 0, "", true);
return default;
}, 1, "sub", true)), ref _ic1794[988]);
InvokeC(GV("document", ref _ic1794[991]), "addEventListener", ref _mc1863[299], ((V)("keydown")), Fn((V _arrowThis2244, int _argc2237, V e_2243, V _a2240, V _a2241, V _a2242, V[] _rest2238) => {
IC[] _ic2245 = _ic;
if (Truthy(((SEqS(GetC(e_2243, "key", ref _ic2245[989]), "Escape") ? V.True : V.False) is var _t2246 && !Truthy(_t2246) ? _t2246 : GetC(FZ_52, "on", ref _ic2245[990])))) {
Call(focus_58, V.Undef, (false ? V.True : V.False));
}
return default;
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
