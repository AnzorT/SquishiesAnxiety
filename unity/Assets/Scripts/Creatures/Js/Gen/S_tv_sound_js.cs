// tv-sound.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_tv_sound_js
    {

        // mid (tv-sound.js:8), called directly
        static double H55(double n_56) { return (440D * Pow(2D, ((n_56 - 69D) / 12D))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(112);
_mc = NewMC(79);
_sh = new Shape[4];
_ln = new string[][] {
new string[] { "ch", "out", "i", "next", "nodes" },
new string[] { "st", "lead", "bass", "lt", "bt", "lv", "bv" },
new string[] { "st", "lead", "bass", "lt", "bt", "lv", "bv" },
new string[] { "play", "stop", "isOn", "stopAll", "keys" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic151 = _ic;
V AC_8 = default;
V M_9 = default;
V NB_10 = default;
V P_11 = default;
V ctx_12 = default;
V mid_13 = default;
V tone_14 = default;
V thump_15 = default;
V noiseBuf_16 = default;
V clap_17 = default;
V SONG_18 = default;
V step_19 = default;
V play_20 = default;
V stop_21 = default;
if (_self1.IsNullish) _self1 = GlobalV;
step_19 = Fn((V _self22, int _argc23, V o_29, V _a26, V _a27, V _a28, V[] _rest24) => {
MC[] _mc43 = _mc;
IC[] _ic32 = _ic;
V t_30 = default;
V i_31 = default;
if (_self22.IsNullish) _self22 = GlobalV;
t_30 = GetC(o_29, "next", ref _ic32[0]);
i_31 = GetC(o_29, "i", ref _ic32[1]);
if (SEqN(GetC(o_29, "ch", ref _ic32[2]), 2D)) {
double k_33 = 0;
k_33 = (ToNum(i_31) % 64D);
if ((((k_33 % 8D) == 0D) || ((k_33 % 8D) == 3D))) {
Call(thump_15, V.Undef, GetC(o_29, "out", ref _ic32[3]), t_30, ((V)(0.5)));
}
if (((k_33 % 8D) == 6D)) {
Call(clap_17, V.Undef, GetC(o_29, "out", ref _ic32[4]), t_30, ((V)(0.35)));
}
if (((k_33 == 2D) || (k_33 == 48D))) {
InvokeC(Arr(((V)(0D)), ((V)(0.09)), ((V)(0.18))), "forEach", ref _mc43[0], Fn((V _arrowThis41, int _argc34, V d_40, V _a37, V _a38, V _a39, V[] _rest35) => {
IC[] _ic42 = _ic;
return Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic42[5]), Add(t_30, d_40), ((V)(2900D)), ((V)(0.07)), ((V)("sine")), ((V)(0.12)));
}, 1, "", true));
}
if ((k_33 == 40D)) {
V g_44 = default;
g_44 = GetC(GetC(o_29, "cg", ref _ic32[6]), "gain", ref _ic32[7]);
InvokeC(g_44, "cancelScheduledValues", ref _mc43[1], t_30);
InvokeC(g_44, "setValueAtTime", ref _mc43[2], GetC(g_44, "value", ref _ic32[8]), t_30);
InvokeC(g_44, "linearRampToValueAtTime", ref _mc43[3], ((V)(0.75)), Add(t_30, ((V)(0.25))));
InvokeC(g_44, "linearRampToValueAtTime", ref _mc43[4], ((V)(0.75)), Add(t_30, ((V)(1.6))));
InvokeC(g_44, "linearRampToValueAtTime", ref _mc43[5], ((V)(0.22)), Add(t_30, ((V)(2.6))));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(84D))), "forEach", ref _mc43[6], Fn((V _arrowThis53, int _argc45, V n_51, V j_52, V _a49, V _a50, V[] _rest46) => {
IC[] _ic54 = _ic;
return Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic54[9]), Add(Add(t_30, ((V)(0.1))), ((V)((ToNum(j_52) * 0.12)))), ((V)(H55(ToNum(n_51)))), ((V)(0.3)), ((V)("square")), ((V)(0.08)));
}, 2, "", true));
}
OpSetC(o_29, "next", 0, ((V)(0.125)), ref _ic32[10]);
} else {
V S_57 = default;
V n_58 = default;
V b_59 = default;
S_57 = (GetK(SONG_18, GetC(o_29, "ch", ref _ic32[11])) is var _t60 && Truthy(_t60) ? _t60 : GetI(SONG_18, 1));
n_58 = GetIdx(GetC(S_57, "lead", ref _ic32[12]), (ToNum(i_31) % ToNum(GetLen(GetC(S_57, "lead", ref _ic32[13])))));
b_59 = GetIdx(GetC(S_57, "bass", ref _ic32[14]), (((double)(ToInt32(ToNum(i_31)) >> (int)(ToUint32(1D) & 31))) % ToNum(GetLen(GetC(S_57, "bass", ref _ic32[15])))));
if (Truthy(n_58)) {
Call(tone_14, V.Undef, (Truthy(GetC(o_29, "fx", ref _ic32[19])) ? Arr(GetC(o_29, "out", ref _ic32[16]), GetC(o_29, "fx", ref _ic32[17])) : GetC(o_29, "out", ref _ic32[18])), t_30, ((V)(H55(ToNum(n_58)))), ((V)((ToNum(GetC(S_57, "st", ref _ic32[20])) * (SEqN(GetC(o_29, "ch", ref _ic32[21]), 3D) ? 2.2 : 0.9)))), GetC(S_57, "lt", ref _ic32[22]), GetC(S_57, "lv", ref _ic32[23]));
}
if (Truthy((b_59 is var _t61 && !Truthy(_t61) ? _t61 : (((ToNum(i_31) % 2D) == 0D) ? V.True : V.False)))) {
Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic32[24]), t_30, ((V)(H55(ToNum(b_59)))), ((V)((ToNum(GetC(S_57, "st", ref _ic32[25])) * (SEqN(GetC(o_29, "ch", ref _ic32[26]), 3D) ? 7D : 1.6)))), GetC(S_57, "bt", ref _ic32[27]), GetC(S_57, "bv", ref _ic32[28]));
}
if ((SEqN(GetC(o_29, "ch", ref _ic32[29]), 1D) && ((ToNum(i_31) % 4D) == 2D))) {
Call(clap_17, V.Undef, GetC(o_29, "out", ref _ic32[30]), t_30, ((V)(0.12)));
}
OpSetC(o_29, "next", 0, GetC(S_57, "st", ref _ic32[31]), ref _ic32[32]);
}
IncM(o_29, "i", 1D, false);
return default;
}, 1, "step", false);
play_20 = Fn((V _self62, int _argc63, V key_69, V ch_70, V _a67, V _a68, V[] _rest64) => {
MC[] _mc74 = _mc;
IC[] _ic75 = _ic;
V cur_71 = default;
V @out_72 = default;
V o_73 = default;
if (_self62.IsNullish) _self62 = GlobalV;
if (!(Truthy(Call(ctx_12, V.Undef)))) {
return default;
}
cur_71 = InvokeC(P_11, "get", ref _mc74[7], key_69);
if (Truthy((cur_71 is var _t76 && !Truthy(_t76) ? _t76 : (SEq(GetC(cur_71, "ch", ref _ic75[33]), ch_70) ? V.True : V.False)))) {
return default;
}
if (Truthy(cur_71)) {
Call(stop_21, V.Undef, key_69);
}
@out_72 = InvokeC(AC_8, "createGain", ref _mc74[8]);
InvokeC(GetC(@out_72, "gain", ref _ic75[35]), "setValueAtTime", ref _mc74[9], ((V)(0.0001)), GetC(AC_8, "currentTime", ref _ic75[34]));
InvokeC(GetC(@out_72, "gain", ref _ic75[37]), "exponentialRampToValueAtTime", ref _mc74[10], ((V)(1D)), Add(GetC(AC_8, "currentTime", ref _ic75[36]), ((V)(0.3))));
InvokeC(@out_72, "connect", ref _mc74[11], M_9);
o_73 = Lit(ref _sh[0], _ln[0], ch_70, @out_72, ((V)(0D)), Add(GetC(AC_8, "currentTime", ref _ic75[38]), ((V)(0.08))), Arr());
if (SEqN(ch_70, 2D)) {
V s_77 = default;
V f_78 = default;
V g_79 = default;
s_77 = InvokeC(AC_8, "createBufferSource", ref _mc74[12]);
f_78 = InvokeC(AC_8, "createBiquadFilter", ref _mc74[13]);
g_79 = InvokeC(AC_8, "createGain", ref _mc74[14]);
SetC(s_77, "buffer", Call(noiseBuf_16, V.Undef), ref _ic75[39]);
SetC(s_77, "loop", (true ? V.True : V.False), ref _ic75[40]);
SetC(f_78, "type", ((V)("bandpass")), ref _ic75[41]);
SetC(GetC(f_78, "frequency", ref _ic75[42]), "value", ((V)(900D)), ref _ic75[43]);
SetC(GetC(f_78, "Q", ref _ic75[44]), "value", ((V)(0.6)), ref _ic75[45]);
SetC(GetC(g_79, "gain", ref _ic75[46]), "value", ((V)(0.22)), ref _ic75[47]);
InvokeC(s_77, "connect", ref _mc74[15], f_78);
InvokeC(f_78, "connect", ref _mc74[16], g_79);
InvokeC(g_79, "connect", ref _mc74[17], @out_72);
InvokeC(s_77, "start", ref _mc74[18]);
SetC(o_73, "cg", g_79, ref _ic75[48]);
PushC(GetC(o_73, "nodes", ref _ic75[49]), ref _mc74[19], s_77);
}
if (SEqN(ch_70, 3D)) {
V d_80 = default;
V fb_81 = default;
d_80 = InvokeC(AC_8, "createDelay", ref _mc74[20], ((V)(1D)));
fb_81 = InvokeC(AC_8, "createGain", ref _mc74[21]);
SetC(GetC(d_80, "delayTime", ref _ic75[50]), "value", ((V)(0.33)), ref _ic75[51]);
SetC(GetC(fb_81, "gain", ref _ic75[52]), "value", ((V)(0.38)), ref _ic75[53]);
InvokeC(d_80, "connect", ref _mc74[22], fb_81);
InvokeC(fb_81, "connect", ref _mc74[23], d_80);
InvokeC(d_80, "connect", ref _mc74[24], @out_72);
SetC(o_73, "fx", d_80, ref _ic75[54]);
}
SetC(o_73, "tm", Call(GV("setInterval", ref _ic75[59]), V.Undef, Fn((V _arrowThis96, int _argc90, V _a92, V _a93, V _a94, V _a95, V[] _rest91) => {
IC[] _ic97 = _ic;
while (Lt(GetC(o_73, "next", ref _ic97[57]), Add(GetC(AC_8, "currentTime", ref _ic97[58]), ((V)(0.2))))) {
Call(step_19, V.Undef, o_73);
}
return default;
}, 0, "", true), ((V)(40D))), ref _ic75[60]);
InvokeC(P_11, "set", ref _mc74[25], key_69, o_73);
return default;
}, 2, "play", false);
stop_21 = Fn((V _self98, int _argc99, V key_105, V _a102, V _a103, V _a104, V[] _rest100) => {
MC[] _mc108 = _mc;
IC[] _ic109 = _ic;
V o_106 = default;
V t_107 = default;
if (_self98.IsNullish) _self98 = GlobalV;
o_106 = InvokeC(P_11, "get", ref _mc108[26], key_105);
if (!(Truthy(o_106))) {
return default;
}
InvokeC(P_11, "delete", ref _mc108[27], key_105);
Call(GV("clearInterval", ref _ic109[63]), V.Undef, GetC(o_106, "tm", ref _ic109[62]));
t_107 = GetC(AC_8, "currentTime", ref _ic109[64]);
InvokeC(GetC(GetC(o_106, "out", ref _ic109[65]), "gain", ref _ic109[66]), "cancelScheduledValues", ref _mc108[28], t_107);
InvokeC(GetC(GetC(o_106, "out", ref _ic109[70]), "gain", ref _ic109[71]), "setValueAtTime", ref _mc108[29], GetC(GetC(GetC(o_106, "out", ref _ic109[67]), "gain", ref _ic109[68]), "value", ref _ic109[69]), t_107);
InvokeC(GetC(GetC(o_106, "out", ref _ic109[72]), "gain", ref _ic109[73]), "linearRampToValueAtTime", ref _mc108[30], ((V)(0.0001)), Add(t_107, ((V)(0.25))));
Call(GV("setTimeout", ref _ic109[78]), V.Undef, Fn((V _arrowThis138, int _argc132, V _a134, V _a135, V _a136, V _a137, V[] _rest133) => {
MC[] _mc149 = _mc;
IC[] _ic148 = _ic;
InvokeC(GetC(o_106, "nodes", ref _ic148[76]), "forEach", ref _mc149[35], Fn((V _arrowThis145, int _argc139, V n_123, V _a142, V _a143, V _a144, V[] _rest140) => {
MC[] _mc146 = _mc;
try {
InvokeC(n_123, "stop", ref _mc146[34]);
} catch (System.Exception _ex147) {
V e_127 = default;
e_127 = Caught(_ex147);

}
return default;
}, 1, "", true));
try {
InvokeC(GetC(o_106, "out", ref _ic148[77]), "disconnect", ref _mc149[36]);
} catch (System.Exception _ex150) {
V e_131 = default;
e_131 = Caught(_ex150);

}
return default;
}, 0, "", true), ((V)(400D)));
return default;
}, 1, "stop", false);
if (Truthy(GetC(GV("window", ref _ic151[79]), "TvSound", ref _ic151[80]))) {
return default;
}
AC_8 = V.Null;
M_9 = V.Null;
NB_10 = V.Null;
P_11 = New(GV("Map", ref _ic151[81]));
ctx_12 = Fn((V _arrowThis158, int _argc152, V _a154, V _a155, V _a156, V _a157, V[] _rest153) => {
MC[] _mc162 = _mc;
IC[] _ic160 = _ic;
if (!(Truthy(AC_8))) {
V A_159 = default;
A_159 = (GetC(GV("window", ref _ic160[82]), "AudioContext", ref _ic160[83]) is var _t161 && Truthy(_t161) ? _t161 : GetC(GV("window", ref _ic160[84]), "webkitAudioContext", ref _ic160[85]));
if (!(Truthy(A_159))) {
return V.Null;
}
AC_8 = New(A_159);
M_9 = InvokeC(AC_8, "createGain", ref _mc162[37]);
SetC(GetC(M_9, "gain", ref _ic160[86]), "value", ((V)(0.2)), ref _ic160[87]);
InvokeC(M_9, "connect", ref _mc162[38], GetC(AC_8, "destination", ref _ic160[88]));
}
if (SEqS(GetC(AC_8, "state", ref _ic160[89]), "suspended")) {
InvokeC(AC_8, "resume", ref _mc162[39]);
}
return AC_8;
return default;
}, 0, "", true);
mid_13 = Fn((V _arrowThis169, int _argc163, V n_56, V _a166, V _a167, V _a168, V[] _rest164) => {
return ((V)((440D * Pow(2D, ((ToNum(n_56) - 69D) / 12D)))));
}, 1, "", true);
tone_14 = Fn((V _arrowThis182, int _argc170, V dest_176, V t_177, V f_178, V d_179, V[] _rest171) => {
MC[] _mc185 = _mc;
IC[] _ic186 = _ic;
V os_183 = default;
V g_184 = default;
V type_180 = default;
V v_181 = default;
type_180 = (_argc170 > 4 ? _rest171[0] : V.Undef);
v_181 = (_argc170 > 5 ? _rest171[1] : V.Undef);
os_183 = InvokeC(AC_8, "createOscillator", ref _mc185[40]);
g_184 = InvokeC(AC_8, "createGain", ref _mc185[41]);
SetC(os_183, "type", type_180, ref _ic186[90]);
InvokeC(GetC(os_183, "frequency", ref _ic186[91]), "setValueAtTime", ref _mc185[42], f_178, t_177);
InvokeC(GetC(g_184, "gain", ref _ic186[92]), "setValueAtTime", ref _mc185[43], ((V)(0.0001)), t_177);
InvokeC(GetC(g_184, "gain", ref _ic186[93]), "exponentialRampToValueAtTime", ref _mc185[44], v_181, Add(t_177, ((V)(0.012))));
InvokeC(GetC(g_184, "gain", ref _ic186[94]), "exponentialRampToValueAtTime", ref _mc185[45], ((V)(0.0001)), Add(t_177, d_179));
InvokeC(os_183, "connect", ref _mc185[46], g_184);
InvokeC((dest_176.IsArr ? dest_176 : Arr(dest_176)), "forEach", ref _mc185[48], Fn((V _arrowThis194, int _argc187, V x_193, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc195 = _mc;
return InvokeC(g_184, "connect", ref _mc195[47], x_193);
}, 1, "", true));
InvokeC(os_183, "start", ref _mc185[49], t_177);
InvokeC(os_183, "stop", ref _mc185[50], Add(Add(t_177, d_179), ((V)(0.05))));
return default;
}, 6, "", true);
thump_15 = Fn((V _arrowThis205, int _argc196, V dest_202, V t_203, V v_204, V _a201, V[] _rest197) => {
MC[] _mc208 = _mc;
IC[] _ic209 = _ic;
V os_206 = default;
V g_207 = default;
os_206 = InvokeC(AC_8, "createOscillator", ref _mc208[51]);
g_207 = InvokeC(AC_8, "createGain", ref _mc208[52]);
SetC(os_206, "type", ((V)("sine")), ref _ic209[95]);
InvokeC(GetC(os_206, "frequency", ref _ic209[96]), "setValueAtTime", ref _mc208[53], ((V)(140D)), t_203);
InvokeC(GetC(os_206, "frequency", ref _ic209[97]), "exponentialRampToValueAtTime", ref _mc208[54], ((V)(48D)), Add(t_203, ((V)(0.18))));
InvokeC(GetC(g_207, "gain", ref _ic209[98]), "setValueAtTime", ref _mc208[55], v_204, t_203);
InvokeC(GetC(g_207, "gain", ref _ic209[99]), "exponentialRampToValueAtTime", ref _mc208[56], ((V)(0.0001)), Add(t_203, ((V)(0.25))));
InvokeC(os_206, "connect", ref _mc208[57], g_207);
InvokeC(g_207, "connect", ref _mc208[58], dest_202);
InvokeC(os_206, "start", ref _mc208[59], t_203);
InvokeC(os_206, "stop", ref _mc208[60], Add(t_203, ((V)(0.3))));
return default;
}, 3, "", true);
noiseBuf_16 = Fn((V _arrowThis216, int _argc210, V _a212, V _a213, V _a214, V _a215, V[] _rest211) => {
MC[] _mc219 = _mc;
IC[] _ic218 = _ic;
V d_217 = default;
if (Truthy(NB_10)) {
return NB_10;
}
NB_10 = InvokeC(AC_8, "createBuffer", ref _mc219[61], ((V)(1D)), ((V)((ToNum(GetC(AC_8, "sampleRate", ref _ic218[100])) * 2D))), GetC(AC_8, "sampleRate", ref _ic218[101]));
d_217 = InvokeC(NB_10, "getChannelData", ref _mc219[62], ((V)(0D)));
{
double i_220 = 0;
i_220 = 0D;
while (true) {
if (!(Lt(((V)(i_220)), GetLen(d_217)))) break;
SetIdx(d_217, i_220, ((V)(((ToNum(InvokeC(GV("Math", ref _ic218[102]), "random", ref _mc219[63])) * 2D) - 1D))));
i_220++;
}
}
return NB_10;
return default;
}, 0, "", true);
clap_17 = Fn((V _arrowThis231, int _argc222, V dest_228, V t_229, V v_230, V _a227, V[] _rest223) => {
MC[] _mc235 = _mc;
IC[] _ic236 = _ic;
V s_232 = default;
V f_233 = default;
V g_234 = default;
s_232 = InvokeC(AC_8, "createBufferSource", ref _mc235[64]);
f_233 = InvokeC(AC_8, "createBiquadFilter", ref _mc235[65]);
g_234 = InvokeC(AC_8, "createGain", ref _mc235[66]);
SetC(s_232, "buffer", Call(noiseBuf_16, V.Undef), ref _ic236[103]);
SetC(f_233, "type", ((V)("bandpass")), ref _ic236[104]);
SetC(GetC(f_233, "frequency", ref _ic236[105]), "value", ((V)(1500D)), ref _ic236[106]);
InvokeC(GetC(g_234, "gain", ref _ic236[107]), "setValueAtTime", ref _mc235[67], v_230, t_229);
InvokeC(GetC(g_234, "gain", ref _ic236[108]), "exponentialRampToValueAtTime", ref _mc235[68], ((V)(0.0001)), Add(t_229, ((V)(0.12))));
InvokeC(s_232, "connect", ref _mc235[69], f_233);
InvokeC(f_233, "connect", ref _mc235[70], g_234);
InvokeC(g_234, "connect", ref _mc235[71], dest_228);
InvokeC(s_232, "start", ref _mc235[73], t_229, InvokeC(GV("Math", ref _ic236[109]), "random", ref _mc235[72]));
InvokeC(s_232, "stop", ref _mc235[74], Add(t_229, ((V)(0.15))));
return default;
}, 3, "", true);
SONG_18 = NewObj(2).Put("1", Lit(ref _sh[1], _ln[1], ((V)(((60D / 132D) / 2D))), Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(76D)), ((V)(74D)), ((V)(77D)), ((V)(81D)), ((V)(77D)), ((V)(76D)), ((V)(79D)), ((V)(84D)), ((V)(79D)), ((V)(77D)), ((V)(74D)), ((V)(72D)), ((V)(0D)), ((V)(72D)), ((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(81D)), ((V)(79D)), ((V)(77D)), ((V)(76D)), ((V)(74D)), ((V)(77D)), ((V)(76D)), ((V)(74D)), ((V)(72D)), ((V)(0D)), ((V)(67D)), ((V)(0D))), Arr(((V)(48D)), ((V)(0D)), ((V)(55D)), ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(57D)), ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(55D)), ((V)(0D)), ((V)(53D)), ((V)(0D)), ((V)(48D)), ((V)(0D))), ((V)("triangle")), ((V)("square")), ((V)(0.35)), ((V)(0.1)))).Put("3", Lit(ref _sh[2], _ln[2], ((V)(((60D / 96D) / 2D))), Arr(((V)(64D)), ((V)(71D)), ((V)(76D)), ((V)(79D)), ((V)(76D)), ((V)(71D)), ((V)(67D)), ((V)(74D)), ((V)(79D)), ((V)(83D)), ((V)(79D)), ((V)(74D)), ((V)(64D)), ((V)(71D)), ((V)(76D)), ((V)(79D)), ((V)(62D)), ((V)(69D)), ((V)(74D)), ((V)(78D)), ((V)(74D)), ((V)(69D)), ((V)(66D)), ((V)(73D)), ((V)(78D)), ((V)(81D)), ((V)(78D)), ((V)(73D)), ((V)(62D)), ((V)(69D)), ((V)(74D)), ((V)(0D))), Arr(((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(47D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(45D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("sine")), ((V)("sine")), ((V)(0.28)), ((V)(0.22)))).V;
SetC(GV("window", ref _ic151[110]), "TvSound", Lit(ref _sh[3], _ln[3], play_20, stop_21, Fn((V _arrowThis244, int _argc237, V k_243, V _a240, V _a241, V _a242, V[] _rest238) => {
MC[] _mc245 = _mc;
return InvokeC(P_11, "has", ref _mc245[75], k_243);
}, 1, "isOn", true), Fn((V _arrowThis252, int _argc246, V _a248, V _a249, V _a250, V _a251, V[] _rest247) => {
MC[] _mc253 = _mc;
return InvokeC(new ArrBuilder().Spread(InvokeC(P_11, "keys", ref _mc253[76])).V, "forEach", ref _mc253[77], stop_21);
}, 0, "stopAll", true), Fn((V _arrowThis260, int _argc254, V _a256, V _a257, V _a258, V _a259, V[] _rest255) => {
MC[] _mc261 = _mc;
return new ArrBuilder().Spread(InvokeC(P_11, "keys", ref _mc261[78])).V;
}, 0, "keys", true)), ref _ic151[111]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
