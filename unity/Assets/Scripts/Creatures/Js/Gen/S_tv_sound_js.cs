// tv-sound.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_tv_sound_js
    {

        // mid (tv-sound.js:8), called directly
        static double H51(double n_52) { return (440D * Pow(2D, ((n_52 - 69D) / 12D))); }
        static readonly IC[] _ic = new IC[164];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V t_30 = default;
V i_31 = default;
if (_self22.IsNullish) _self22 = GlobalV;
t_30 = GetC(o_29, "next", ref _ic[0]);
i_31 = GetC(o_29, "i", ref _ic[1]);
if (SEqN(GetC(o_29, "ch", ref _ic[2]), 2D)) {
double k_32 = 0;
k_32 = (ToNum(i_31) % 64D);
if ((((k_32 % 8D) == 0D) || ((k_32 % 8D) == 3D))) {
Call(thump_15, V.Undef, GetC(o_29, "out", ref _ic[3]), t_30, ((V)(0.5)));
}
if (((k_32 % 8D) == 6D)) {
Call(clap_17, V.Undef, GetC(o_29, "out", ref _ic[4]), t_30, ((V)(0.35)));
}
if (((k_32 == 2D) || (k_32 == 48D))) {
InvokeC(Arr(((V)(0D)), ((V)(0.09)), ((V)(0.18))), "forEach", ref _ic[6], Fn((V _arrowThis40, int _argc33, V d_39, V _a36, V _a37, V _a38, V[] _rest34) => {
return Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic[5]), Add(t_30, d_39), ((V)(2900D)), ((V)(0.07)), ((V)("sine")), ((V)(0.12)));
}, 1, "", true));
}
if ((k_32 == 40D)) {
V g_41 = default;
g_41 = GetC(GetC(o_29, "cg", ref _ic[7]), "gain", ref _ic[8]);
InvokeC(g_41, "cancelScheduledValues", ref _ic[9], t_30);
InvokeC(g_41, "setValueAtTime", ref _ic[11], GetC(g_41, "value", ref _ic[10]), t_30);
InvokeC(g_41, "linearRampToValueAtTime", ref _ic[12], ((V)(0.75)), Add(t_30, ((V)(0.25))));
InvokeC(g_41, "linearRampToValueAtTime", ref _ic[13], ((V)(0.75)), Add(t_30, ((V)(1.6))));
InvokeC(g_41, "linearRampToValueAtTime", ref _ic[14], ((V)(0.22)), Add(t_30, ((V)(2.6))));
InvokeC(Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(84D))), "forEach", ref _ic[16], Fn((V _arrowThis50, int _argc42, V n_48, V j_49, V _a46, V _a47, V[] _rest43) => {
return Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic[15]), Add(Add(t_30, ((V)(0.1))), ((V)((ToNum(j_49) * 0.12)))), ((V)(H51(ToNum(n_48)))), ((V)(0.3)), ((V)("square")), ((V)(0.08)));
}, 2, "", true));
}
OpSet(o_29, "next", 0, ((V)(0.125)));
} else {
V S_53 = default;
V n_54 = default;
V b_55 = default;
S_53 = (GetK(SONG_18, GetC(o_29, "ch", ref _ic[17])) is var _t56 && Truthy(_t56) ? _t56 : GetIdx(SONG_18, 1D));
n_54 = GetIdx(GetC(S_53, "lead", ref _ic[18]), (ToNum(i_31) % ToNum(GetC(GetC(S_53, "lead", ref _ic[19]), "length", ref _ic[20]))));
b_55 = GetIdx(GetC(S_53, "bass", ref _ic[21]), (((double)(ToInt32(ToNum(i_31)) >> (int)(ToUint32(1D) & 31))) % ToNum(GetC(GetC(S_53, "bass", ref _ic[22]), "length", ref _ic[23]))));
if (Truthy(n_54)) {
Call(tone_14, V.Undef, (Truthy(GetC(o_29, "fx", ref _ic[27])) ? Arr(GetC(o_29, "out", ref _ic[24]), GetC(o_29, "fx", ref _ic[25])) : GetC(o_29, "out", ref _ic[26])), t_30, ((V)(H51(ToNum(n_54)))), ((V)((ToNum(GetC(S_53, "st", ref _ic[28])) * (SEqN(GetC(o_29, "ch", ref _ic[29]), 3D) ? 2.2 : 0.9)))), GetC(S_53, "lt", ref _ic[30]), GetC(S_53, "lv", ref _ic[31]));
}
if (Truthy((b_55 is var _t57 && !Truthy(_t57) ? _t57 : (((ToNum(i_31) % 2D) == 0D) ? V.True : V.False)))) {
Call(tone_14, V.Undef, GetC(o_29, "out", ref _ic[32]), t_30, ((V)(H51(ToNum(b_55)))), ((V)((ToNum(GetC(S_53, "st", ref _ic[33])) * (SEqN(GetC(o_29, "ch", ref _ic[34]), 3D) ? 7D : 1.6)))), GetC(S_53, "bt", ref _ic[35]), GetC(S_53, "bv", ref _ic[36]));
}
if ((SEqN(GetC(o_29, "ch", ref _ic[37]), 1D) && ((ToNum(i_31) % 4D) == 2D))) {
Call(clap_17, V.Undef, GetC(o_29, "out", ref _ic[38]), t_30, ((V)(0.12)));
}
OpSet(o_29, "next", 0, GetC(S_53, "st", ref _ic[39]));
}
IncM(o_29, "i", 1D, false);
return default;
}, 1, "step", false);
play_20 = Fn((V _self58, int _argc59, V key_65, V ch_66, V _a63, V _a64, V[] _rest60) => {
V cur_67 = default;
V @out_68 = default;
V o_69 = default;
if (_self58.IsNullish) _self58 = GlobalV;
if (!(Truthy(Call(ctx_12, V.Undef)))) {
return default;
}
cur_67 = InvokeC(P_11, "get", ref _ic[40], key_65);
if (Truthy((cur_67 is var _t70 && !Truthy(_t70) ? _t70 : (SEq(GetC(cur_67, "ch", ref _ic[41]), ch_66) ? V.True : V.False)))) {
return default;
}
if (Truthy(cur_67)) {
Call(stop_21, V.Undef, key_65);
}
@out_68 = InvokeC(AC_8, "createGain", ref _ic[42]);
InvokeC(GetC(@out_68, "gain", ref _ic[44]), "setValueAtTime", ref _ic[45], ((V)(0.0001)), GetC(AC_8, "currentTime", ref _ic[43]));
InvokeC(GetC(@out_68, "gain", ref _ic[47]), "exponentialRampToValueAtTime", ref _ic[48], ((V)(1D)), Add(GetC(AC_8, "currentTime", ref _ic[46]), ((V)(0.3))));
InvokeC(@out_68, "connect", ref _ic[49], M_9);
o_69 = NewObj(5).Put("ch", ch_66).Put("out", @out_68).Put("i", ((V)(0D))).Put("next", Add(GetC(AC_8, "currentTime", ref _ic[50]), ((V)(0.08)))).Put("nodes", Arr()).V;
if (SEqN(ch_66, 2D)) {
V s_71 = default;
V f_72 = default;
V g_73 = default;
s_71 = InvokeC(AC_8, "createBufferSource", ref _ic[51]);
f_72 = InvokeC(AC_8, "createBiquadFilter", ref _ic[52]);
g_73 = InvokeC(AC_8, "createGain", ref _ic[53]);
Set(s_71, "buffer", Call(noiseBuf_16, V.Undef));
Set(s_71, "loop", (true ? V.True : V.False));
Set(f_72, "type", ((V)("bandpass")));
Set(GetC(f_72, "frequency", ref _ic[54]), "value", ((V)(900D)));
Set(GetC(f_72, "Q", ref _ic[55]), "value", ((V)(0.6)));
Set(GetC(g_73, "gain", ref _ic[56]), "value", ((V)(0.22)));
InvokeC(s_71, "connect", ref _ic[57], f_72);
InvokeC(f_72, "connect", ref _ic[58], g_73);
InvokeC(g_73, "connect", ref _ic[59], @out_68);
InvokeC(s_71, "start", ref _ic[60]);
Set(o_69, "cg", g_73);
InvokeC(GetC(o_69, "nodes", ref _ic[61]), "push", ref _ic[62], s_71);
}
if (SEqN(ch_66, 3D)) {
V d_74 = default;
V fb_75 = default;
d_74 = InvokeC(AC_8, "createDelay", ref _ic[63], ((V)(1D)));
fb_75 = InvokeC(AC_8, "createGain", ref _ic[64]);
Set(GetC(d_74, "delayTime", ref _ic[65]), "value", ((V)(0.33)));
Set(GetC(fb_75, "gain", ref _ic[66]), "value", ((V)(0.38)));
InvokeC(d_74, "connect", ref _ic[67], fb_75);
InvokeC(fb_75, "connect", ref _ic[68], d_74);
InvokeC(d_74, "connect", ref _ic[69], @out_68);
Set(o_69, "fx", d_74);
}
Set(o_69, "tm", Call(G("setInterval"), V.Undef, Fn((V _arrowThis89, int _argc83, V _a85, V _a86, V _a87, V _a88, V[] _rest84) => {
while (Lt(GetC(o_69, "next", ref _ic[72]), Add(GetC(AC_8, "currentTime", ref _ic[73]), ((V)(0.2))))) {
Call(step_19, V.Undef, o_69);
}
return default;
}, 0, "", true), ((V)(40D))));
InvokeC(P_11, "set", ref _ic[74], key_65, o_69);
return default;
}, 2, "play", false);
stop_21 = Fn((V _self90, int _argc91, V key_97, V _a94, V _a95, V _a96, V[] _rest92) => {
V o_98 = default;
V t_99 = default;
if (_self90.IsNullish) _self90 = GlobalV;
o_98 = InvokeC(P_11, "get", ref _ic[75], key_97);
if (!(Truthy(o_98))) {
return default;
}
InvokeC(P_11, "delete", ref _ic[76], key_97);
Call(G("clearInterval"), V.Undef, GetC(o_98, "tm", ref _ic[78]));
t_99 = GetC(AC_8, "currentTime", ref _ic[79]);
InvokeC(GetC(GetC(o_98, "out", ref _ic[80]), "gain", ref _ic[81]), "cancelScheduledValues", ref _ic[82], t_99);
InvokeC(GetC(GetC(o_98, "out", ref _ic[86]), "gain", ref _ic[87]), "setValueAtTime", ref _ic[88], GetC(GetC(GetC(o_98, "out", ref _ic[83]), "gain", ref _ic[84]), "value", ref _ic[85]), t_99);
InvokeC(GetC(GetC(o_98, "out", ref _ic[89]), "gain", ref _ic[90]), "linearRampToValueAtTime", ref _ic[91], ((V)(0.0001)), Add(t_99, ((V)(0.25))));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis125, int _argc119, V _a121, V _a122, V _a123, V _a124, V[] _rest120) => {
InvokeC(GetC(o_98, "nodes", ref _ic[98]), "forEach", ref _ic[99], Fn((V _arrowThis132, int _argc126, V n_113, V _a129, V _a130, V _a131, V[] _rest127) => {
try {
InvokeC(n_113, "stop", ref _ic[97]);
} catch (System.Exception _ex133) {
V e_116 = default;
e_116 = Caught(_ex133);

}
return default;
}, 1, "", true));
try {
InvokeC(GetC(o_98, "out", ref _ic[100]), "disconnect", ref _ic[101]);
} catch (System.Exception _ex134) {
V e_118 = default;
e_118 = Caught(_ex134);

}
return default;
}, 0, "", true), ((V)(400D)));
return default;
}, 1, "stop", false);
if (Truthy(GetC(G("window"), "TvSound", ref _ic[102]))) {
return default;
}
AC_8 = V.Null;
M_9 = V.Null;
NB_10 = V.Null;
P_11 = New(G("Map"));
ctx_12 = Fn((V _arrowThis141, int _argc135, V _a137, V _a138, V _a139, V _a140, V[] _rest136) => {
if (!(Truthy(AC_8))) {
V A_142 = default;
A_142 = (GetC(G("window"), "AudioContext", ref _ic[103]) is var _t143 && Truthy(_t143) ? _t143 : GetC(G("window"), "webkitAudioContext", ref _ic[104]));
if (!(Truthy(A_142))) {
return V.Null;
}
AC_8 = New(A_142);
M_9 = InvokeC(AC_8, "createGain", ref _ic[105]);
Set(GetC(M_9, "gain", ref _ic[106]), "value", ((V)(0.2)));
InvokeC(M_9, "connect", ref _ic[108], GetC(AC_8, "destination", ref _ic[107]));
}
if (SEqS(GetC(AC_8, "state", ref _ic[109]), "suspended")) {
InvokeC(AC_8, "resume", ref _ic[110]);
}
return AC_8;
return default;
}, 0, "", true);
mid_13 = Fn((V _arrowThis150, int _argc144, V n_52, V _a147, V _a148, V _a149, V[] _rest145) => {
return ((V)((440D * Pow(2D, ((ToNum(n_52) - 69D) / 12D)))));
}, 1, "", true);
tone_14 = Fn((V _arrowThis163, int _argc151, V dest_157, V t_158, V f_159, V d_160, V[] _rest152) => {
V os_164 = default;
V g_165 = default;
V type_161 = default;
V v_162 = default;
type_161 = (_argc151 > 4 ? _rest152[0] : V.Undef);
v_162 = (_argc151 > 5 ? _rest152[1] : V.Undef);
os_164 = InvokeC(AC_8, "createOscillator", ref _ic[111]);
g_165 = InvokeC(AC_8, "createGain", ref _ic[112]);
Set(os_164, "type", type_161);
InvokeC(GetC(os_164, "frequency", ref _ic[113]), "setValueAtTime", ref _ic[114], f_159, t_158);
InvokeC(GetC(g_165, "gain", ref _ic[115]), "setValueAtTime", ref _ic[116], ((V)(0.0001)), t_158);
InvokeC(GetC(g_165, "gain", ref _ic[117]), "exponentialRampToValueAtTime", ref _ic[118], v_162, Add(t_158, ((V)(0.012))));
InvokeC(GetC(g_165, "gain", ref _ic[119]), "exponentialRampToValueAtTime", ref _ic[120], ((V)(0.0001)), Add(t_158, d_160));
InvokeC(os_164, "connect", ref _ic[121], g_165);
InvokeC(((dest_157.O is JsArray) ? dest_157 : Arr(dest_157)), "forEach", ref _ic[123], Fn((V _arrowThis173, int _argc166, V x_172, V _a169, V _a170, V _a171, V[] _rest167) => {
return InvokeC(g_165, "connect", ref _ic[122], x_172);
}, 1, "", true));
InvokeC(os_164, "start", ref _ic[124], t_158);
InvokeC(os_164, "stop", ref _ic[125], Add(Add(t_158, d_160), ((V)(0.05))));
return default;
}, 6, "", true);
thump_15 = Fn((V _arrowThis183, int _argc174, V dest_180, V t_181, V v_182, V _a179, V[] _rest175) => {
V os_184 = default;
V g_185 = default;
os_184 = InvokeC(AC_8, "createOscillator", ref _ic[126]);
g_185 = InvokeC(AC_8, "createGain", ref _ic[127]);
Set(os_184, "type", ((V)("sine")));
InvokeC(GetC(os_184, "frequency", ref _ic[128]), "setValueAtTime", ref _ic[129], ((V)(140D)), t_181);
InvokeC(GetC(os_184, "frequency", ref _ic[130]), "exponentialRampToValueAtTime", ref _ic[131], ((V)(48D)), Add(t_181, ((V)(0.18))));
InvokeC(GetC(g_185, "gain", ref _ic[132]), "setValueAtTime", ref _ic[133], v_182, t_181);
InvokeC(GetC(g_185, "gain", ref _ic[134]), "exponentialRampToValueAtTime", ref _ic[135], ((V)(0.0001)), Add(t_181, ((V)(0.25))));
InvokeC(os_184, "connect", ref _ic[136], g_185);
InvokeC(g_185, "connect", ref _ic[137], dest_180);
InvokeC(os_184, "start", ref _ic[138], t_181);
InvokeC(os_184, "stop", ref _ic[139], Add(t_181, ((V)(0.3))));
return default;
}, 3, "", true);
noiseBuf_16 = Fn((V _arrowThis192, int _argc186, V _a188, V _a189, V _a190, V _a191, V[] _rest187) => {
V d_193 = default;
if (Truthy(NB_10)) {
return NB_10;
}
NB_10 = InvokeC(AC_8, "createBuffer", ref _ic[142], ((V)(1D)), ((V)((ToNum(GetC(AC_8, "sampleRate", ref _ic[140])) * 2D))), GetC(AC_8, "sampleRate", ref _ic[141]));
d_193 = InvokeC(NB_10, "getChannelData", ref _ic[143], ((V)(0D)));
{
double i_194 = 0;
i_194 = 0D;
while (true) {
if (!(Lt(((V)(i_194)), GetC(d_193, "length", ref _ic[144])))) break;
SetIdx(d_193, i_194, ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[145])) * 2D) - 1D))));
i_194++;
}
}
return NB_10;
return default;
}, 0, "", true);
clap_17 = Fn((V _arrowThis205, int _argc196, V dest_202, V t_203, V v_204, V _a201, V[] _rest197) => {
V s_206 = default;
V f_207 = default;
V g_208 = default;
s_206 = InvokeC(AC_8, "createBufferSource", ref _ic[146]);
f_207 = InvokeC(AC_8, "createBiquadFilter", ref _ic[147]);
g_208 = InvokeC(AC_8, "createGain", ref _ic[148]);
Set(s_206, "buffer", Call(noiseBuf_16, V.Undef));
Set(f_207, "type", ((V)("bandpass")));
Set(GetC(f_207, "frequency", ref _ic[149]), "value", ((V)(1500D)));
InvokeC(GetC(g_208, "gain", ref _ic[150]), "setValueAtTime", ref _ic[151], v_204, t_203);
InvokeC(GetC(g_208, "gain", ref _ic[152]), "exponentialRampToValueAtTime", ref _ic[153], ((V)(0.0001)), Add(t_203, ((V)(0.12))));
InvokeC(s_206, "connect", ref _ic[154], f_207);
InvokeC(f_207, "connect", ref _ic[155], g_208);
InvokeC(g_208, "connect", ref _ic[156], dest_202);
InvokeC(s_206, "start", ref _ic[158], t_203, InvokeC(G("Math"), "random", ref _ic[157]));
InvokeC(s_206, "stop", ref _ic[159], Add(t_203, ((V)(0.15))));
return default;
}, 3, "", true);
SONG_18 = NewObj(2).Put("1", NewObj(7).Put("st", ((V)(((60D / 132D) / 2D)))).Put("lead", Arr(((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(76D)), ((V)(74D)), ((V)(77D)), ((V)(81D)), ((V)(77D)), ((V)(76D)), ((V)(79D)), ((V)(84D)), ((V)(79D)), ((V)(77D)), ((V)(74D)), ((V)(72D)), ((V)(0D)), ((V)(72D)), ((V)(72D)), ((V)(76D)), ((V)(79D)), ((V)(81D)), ((V)(79D)), ((V)(77D)), ((V)(76D)), ((V)(74D)), ((V)(77D)), ((V)(76D)), ((V)(74D)), ((V)(72D)), ((V)(0D)), ((V)(67D)), ((V)(0D)))).Put("bass", Arr(((V)(48D)), ((V)(0D)), ((V)(55D)), ((V)(0D)), ((V)(50D)), ((V)(0D)), ((V)(57D)), ((V)(0D)), ((V)(52D)), ((V)(0D)), ((V)(55D)), ((V)(0D)), ((V)(53D)), ((V)(0D)), ((V)(48D)), ((V)(0D)))).Put("lt", ((V)("triangle"))).Put("bt", ((V)("square"))).Put("lv", ((V)(0.35))).Put("bv", ((V)(0.1))).V).Put("3", NewObj(7).Put("st", ((V)(((60D / 96D) / 2D)))).Put("lead", Arr(((V)(64D)), ((V)(71D)), ((V)(76D)), ((V)(79D)), ((V)(76D)), ((V)(71D)), ((V)(67D)), ((V)(74D)), ((V)(79D)), ((V)(83D)), ((V)(79D)), ((V)(74D)), ((V)(64D)), ((V)(71D)), ((V)(76D)), ((V)(79D)), ((V)(62D)), ((V)(69D)), ((V)(74D)), ((V)(78D)), ((V)(74D)), ((V)(69D)), ((V)(66D)), ((V)(73D)), ((V)(78D)), ((V)(81D)), ((V)(78D)), ((V)(73D)), ((V)(62D)), ((V)(69D)), ((V)(74D)), ((V)(0D)))).Put("bass", Arr(((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(47D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(45D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("lt", ((V)("sine"))).Put("bt", ((V)("sine"))).Put("lv", ((V)(0.28))).Put("bv", ((V)(0.22))).V).V;
Set(G("window"), "TvSound", NewObj(5).Put("play", play_20).Put("stop", stop_21).Put("isOn", Fn((V _arrowThis216, int _argc209, V k_215, V _a212, V _a213, V _a214, V[] _rest210) => {
return InvokeC(P_11, "has", ref _ic[160], k_215);
}, 1, "isOn", true)).Put("stopAll", Fn((V _arrowThis223, int _argc217, V _a219, V _a220, V _a221, V _a222, V[] _rest218) => {
return InvokeC(new ArrBuilder().Spread(InvokeC(P_11, "keys", ref _ic[161])).V, "forEach", ref _ic[162], stop_21);
}, 0, "stopAll", true)).Put("keys", Fn((V _arrowThis230, int _argc224, V _a226, V _a227, V _a228, V _a229, V[] _rest225) => {
return new ArrBuilder().Spread(InvokeC(P_11, "keys", ref _ic[163])).V;
}, 0, "keys", true)).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
