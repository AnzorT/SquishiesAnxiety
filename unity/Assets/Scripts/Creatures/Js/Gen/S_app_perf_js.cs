// app/perf.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_app_perf_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<(animate|animateTransform|animateMotion|animateColor|set)\\b[^>]*\\/>", "g");
RX1 = JsRegExp.Compile("<(animate|animateTransform|animateMotion|animateColor)\\b[^>]*>[\\s\\S]*?<\\/\\1>", "g");
RX2 = JsRegExp.Compile("%[0-9a-fA-F]{2}", "");
_ic = NewIC(219);
_mc = NewMC(133);
_sh = new Shape[11];
_ln = new string[][] {
new string[] { "raf", "caf", "setTimeout", "clearTimeout", "setInterval", "clearInterval", "now" },
new string[] { "due", "n", "run" },
new string[] { "ms", "tick", "iv" },
new string[] { "step", "t" },
new string[] { "fps", "low", "lite" },
new string[] { "type", "payload" },
new string[] { "step", "fps" },
new string[] { "get" },
new string[] { "build", "bedBuild", "waterBuild", "playBuild", "bBuild", "cBuild" },
new string[] { "configurable", "enumerable", "get", "set" },
new string[] { "house", "need", "pending" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc286 = _mc;
IC[] _ic285 = _ic;
V W_8 = default;
V perf_9 = default;
V N_10 = default;
V asleep_11 = default;
V slept_12 = default;
V fellAt_13 = default;
V subs_14 = default;
V S_15 = default;
V vnow_16 = default;
V fid_17 = default;
V frames_18 = default;
V held_19 = default;
V runFrame_20 = default;
V tid_21 = default;
V timers_22 = default;
V arm_23 = default;
V timersSleep_24 = default;
V timersWake_25 = default;
V media_26 = default;
V contexts_27 = default;
V wantPlay_28 = default;
V wantResume_29 = default;
V MP_30 = default;
V play_31 = default;
V BAC_32 = default;
V resume_33 = default;
V EP_34 = default;
V anims_35 = default;
V animate_36 = default;
V svgs_37 = default;
V style_38 = default;
V sleep_39 = default;
V wake_40 = default;
if (_self1.IsNullish) _self1 = GlobalV;
runFrame_20 = Fn((V _self41, int _argc42, V id_48, V cb_49, V _a46, V _a47, V[] _rest43) => {
if (_self41.IsNullish) _self41 = GlobalV;
return Fn((V _self50, int _argc51, V ts_57, V _a54, V _a55, V _a56, V[] _rest52) => {
if (_self50.IsNullish) _self50 = GlobalV;
DeleteK(frames_18, id_48);
if (Truthy(asleep_11)) {
SetK(held_19, id_48, cb_49);
return default;
}
Call(cb_49, V.Undef, ((V)((ToNum(ts_57) - ToNum(slept_12)))));
return default;
}, 1, "", false);
return default;
}, 2, "runFrame", false);
arm_23 = Fn((V _self58, int _argc59, V T_65, V d_66, V _a63, V _a64, V[] _rest60) => {
MC[] _mc76 = _mc;
IC[] _ic77 = _ic;
if (_self58.IsNullish) _self58 = GlobalV;
SetC(T_65, "n", InvokeC(N_10, "setTimeout", ref _mc76[1], Fn((V _self67, int _argc68, V _a70, V _a71, V _a72, V _a73, V[] _rest69) => {
MC[] _mc75 = _mc;
IC[] _ic74 = _ic;
if (_self67.IsNullish) _self67 = GlobalV;
SetC(T_65, "n", ((V)(0D)), ref _ic74[0]);
if (!(Truthy(asleep_11))) {
InvokeC(T_65, "run", ref _mc75[0]);
}
return default;
}, 0, "", false), d_66), ref _ic77[1]);
return default;
}, 2, "arm", false);
timersSleep_24 = Fn((V _self78, int _argc79, V _a81, V _a82, V _a83, V _a84, V[] _rest80) => {
MC[] _mc96 = _mc;
if (_self78.IsNullish) _self78 = GlobalV;
InvokeC(Object_keys(timers_22), "forEach", ref _mc96[4], Fn((V _self85, int _argc86, V id_92, V _a89, V _a90, V _a91, V[] _rest87) => {
MC[] _mc95 = _mc;
IC[] _ic94 = _ic;
V T_93 = default;
if (_self85.IsNullish) _self85 = GlobalV;
T_93 = GetK(timers_22, id_92);
if (Truthy(GetC(T_93, "tick", ref _ic94[2]))) {
if (Truthy(GetC(T_93, "iv", ref _ic94[3]))) {
InvokeC(N_10, "clearInterval", ref _mc95[2], GetC(T_93, "iv", ref _ic94[4]));
SetC(T_93, "iv", ((V)(0D)), ref _ic94[5]);
}
} else {
if (Truthy(GetC(T_93, "n", ref _ic94[6]))) {
InvokeC(N_10, "clearTimeout", ref _mc95[3], GetC(T_93, "n", ref _ic94[7]));
SetC(T_93, "n", ((V)(0D)), ref _ic94[8]);
}
}
return default;
}, 1, "", false));
return default;
}, 0, "timersSleep", false);
timersWake_25 = Fn((V _self97, int _argc98, V _a100, V _a101, V _a102, V _a103, V[] _rest99) => {
MC[] _mc116 = _mc;
V now_104 = default;
if (_self97.IsNullish) _self97 = GlobalV;
now_104 = Call(vnow_16, V.Undef);
InvokeC(Object_keys(timers_22), "forEach", ref _mc116[6], Fn((V _self105, int _argc106, V id_112, V _a109, V _a110, V _a111, V[] _rest107) => {
MC[] _mc115 = _mc;
IC[] _ic114 = _ic;
V T_113 = default;
if (_self105.IsNullish) _self105 = GlobalV;
T_113 = GetK(timers_22, id_112);
if (Truthy(GetC(T_113, "tick", ref _ic114[9]))) {
if (!(Truthy(GetC(T_113, "iv", ref _ic114[10])))) {
SetC(T_113, "iv", InvokeC(N_10, "setInterval", ref _mc115[5], GetC(T_113, "tick", ref _ic114[11]), GetC(T_113, "ms", ref _ic114[12])), ref _ic114[13]);
}
} else {
if (!(Truthy(GetC(T_113, "n", ref _ic114[14])))) {
Call(arm_23, V.Undef, T_113, ((V)(Max(0D, (ToNum(GetC(T_113, "due", ref _ic114[15])) - ToNum(now_104))))));
}
}
return default;
}, 1, "", false));
return default;
}, 0, "timersWake", false);
sleep_39 = Fn((V _self117, int _argc118, V _a120, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc125 = _mc;
IC[] _ic126 = _ic;
V root_124 = default;
if (_self117.IsNullish) _self117 = GlobalV;
if (Truthy(asleep_11)) {
return default;
}
fellAt_13 = InvokeC(N_10, "now", ref _mc125[7]);
asleep_11 = (true ? V.True : V.False);
root_124 = GetC(GV("document", ref _ic126[16]), "documentElement", ref _ic126[17]);
if (!(Truthy(style_38))) {
style_38 = InvokeC(GV("document", ref _ic126[18]), "createElement", ref _mc125[8], ((V)("style")));
SetC(style_38, "textContent", ((V)("html.sq-sleep *,html.sq-sleep *::before,html.sq-sleep *::after{animation-play-state:paused !important;}")), ref _ic126[19]);
InvokeC((GetC(GV("document", ref _ic126[20]), "head", ref _ic126[21]) is var _t127 && Truthy(_t127) ? _t127 : root_124), "appendChild", ref _mc125[9], style_38);
}
InvokeC(GetC(root_124, "classList", ref _ic126[22]), "add", ref _mc125[10], ((V)("sq-sleep")));
anims_35 = Arr();
try {
InvokeC(InvokeC(GV("document", ref _ic126[26]), "getAnimations", ref _mc125[13]), "forEach", ref _mc125[14], Fn((V _self128, int _argc129, V a_135, V _a132, V _a133, V _a134, V[] _rest130) => {
MC[] _mc138 = _mc;
IC[] _ic136 = _ic;
if (_self128.IsNullish) _self128 = GlobalV;
if ((SEqS(GetC(a_135, "playState", ref _ic136[23]), "running") && !(Truthy((GetC(W_8, "CSSAnimation", ref _ic136[24]) is var _t137 && !Truthy(_t137) ? _t137 : (InstanceOf(a_135, GetC(W_8, "CSSAnimation", ref _ic136[25])) ? V.True : V.False)))))) {
InvokeC(a_135, "pause", ref _mc138[11]);
PushC(anims_35, ref _mc138[12], a_135);
}
return default;
}, 1, "", false));
} catch (System.Exception _ex139) {
V e_140 = default;
e_140 = Caught(_ex139);

}
svgs_37 = Arr();
InvokeC(InvokeC(GV("document", ref _ic126[31]), "querySelectorAll", ref _mc125[19], ((V)("animate,animateTransform,animateMotion,set"))), "forEach", ref _mc125[20], Fn((V _self141, int _argc142, V e_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc152 = _mc;
IC[] _ic150 = _ic;
V s_149 = default;
if (_self141.IsNullish) _self141 = GlobalV;
s_149 = GetC(e_148, "ownerSVGElement", ref _ic150[27]);
while (Truthy((s_149 is var _t151 && !Truthy(_t151) ? _t151 : GetC(s_149, "ownerSVGElement", ref _ic150[28])))) {
s_149 = GetC(s_149, "ownerSVGElement", ref _ic150[29]);
}
if (Truthy((((s_149 is var _t153 && !Truthy(_t153) ? _t153 : (LtN(InvokeC(svgs_37, "indexOf", ref _mc152[15], s_149), 0D) ? V.True : V.False)) is var _t154 && !Truthy(_t154) ? _t154 : GetC(s_149, "pauseAnimations", ref _ic150[30])) is var _t155 && !Truthy(_t155) ? _t155 : (!(Truthy(InvokeC(s_149, "animationsPaused", ref _mc152[16]))) ? V.True : V.False)))) {
InvokeC(s_149, "pauseAnimations", ref _mc152[17]);
PushC(svgs_37, ref _mc152[18], s_149);
}
return default;
}, 1, "", false));
wantPlay_28 = Arr();
if (Truthy(media_26)) {
InvokeC(InvokeC(GV("document", ref _ic126[32]), "querySelectorAll", ref _mc125[22], ((V)("video,audio"))), "forEach", ref _mc125[23], Fn((V _self156, int _argc157, V m_163, V _a160, V _a161, V _a162, V[] _rest158) => {
MC[] _mc164 = _mc;
if (_self156.IsNullish) _self156 = GlobalV;
InvokeC(media_26, "add", ref _mc164[21], m_163);
return default;
}, 1, "", false));
InvokeC(media_26, "forEach", ref _mc125[26], Fn((V _self165, int _argc166, V m_172, V _a169, V _a170, V _a171, V[] _rest167) => {
MC[] _mc174 = _mc;
IC[] _ic173 = _ic;
if (_self165.IsNullish) _self165 = GlobalV;
if ((!(Truthy(GetC(m_172, "paused", ref _ic173[33]))) && !(Truthy(GetC(m_172, "ended", ref _ic173[34]))))) {
InvokeC(m_172, "pause", ref _mc174[24]);
PushC(wantPlay_28, ref _mc174[25], m_172);
}
return default;
}, 1, "", false));
}
wantResume_29 = Arr();
InvokeC(contexts_27, "forEach", ref _mc125[29], Fn((V _self175, int _argc176, V c_182, V _a179, V _a180, V _a181, V[] _rest177) => {
MC[] _mc184 = _mc;
IC[] _ic183 = _ic;
if (_self175.IsNullish) _self175 = GlobalV;
if (SEqS(GetC(c_182, "state", ref _ic183[35]), "running")) {
try {
InvokeC(c_182, "suspend", ref _mc184[27]);
PushC(wantResume_29, ref _mc184[28], c_182);
} catch (System.Exception _ex185) {
V e_186 = default;
e_186 = Caught(_ex185);

}
}
return default;
}, 1, "", false));
Call(timersSleep_24, V.Undef);
InvokeC(subs_14, "forEach", ref _mc125[31], Fn((V _self187, int _argc188, V f_194, V _a191, V _a192, V _a193, V[] _rest189) => {
MC[] _mc198 = _mc;
IC[] _ic197 = _ic;
if (_self187.IsNullish) _self187 = GlobalV;
try {
Call(f_194, V.Undef, (true ? V.True : V.False));
} catch (System.Exception _ex195) {
V e_196 = default;
e_196 = Caught(_ex195);
InvokeC(GV("console", ref _ic197[36]), "error", ref _mc198[30], ((V)("[SquishSleep]")), e_196);
}
return default;
}, 1, "", false));
return default;
}, 0, "sleep", false);
wake_40 = Fn((V _self199, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
MC[] _mc207 = _mc;
IC[] _ic208 = _ic;
V h_206 = default;
if (_self199.IsNullish) _self199 = GlobalV;
if (!(Truthy(asleep_11))) {
return default;
}
slept_12 = Add(slept_12, ((V)((ToNum(InvokeC(N_10, "now", ref _mc207[32])) - ToNum(fellAt_13)))));
asleep_11 = (false ? V.True : V.False);
InvokeC(GetC(GetC(GV("document", ref _ic208[37]), "documentElement", ref _ic208[38]), "classList", ref _ic208[39]), "remove", ref _mc207[33], ((V)("sq-sleep")));
InvokeC(anims_35, "forEach", ref _mc207[35], Fn((V _self209, int _argc210, V a_216, V _a213, V _a214, V _a215, V[] _rest211) => {
MC[] _mc218 = _mc;
IC[] _ic217 = _ic;
if (_self209.IsNullish) _self209 = GlobalV;
try {
if (SEqS(GetC(a_216, "playState", ref _ic217[40]), "paused")) {
InvokeC(a_216, "play", ref _mc218[34]);
}
} catch (System.Exception _ex219) {
V e_220 = default;
e_220 = Caught(_ex219);

}
return default;
}, 1, "", false));
anims_35 = Arr();
InvokeC(svgs_37, "forEach", ref _mc207[37], Fn((V _self221, int _argc222, V s_228, V _a225, V _a226, V _a227, V[] _rest223) => {
MC[] _mc229 = _mc;
if (_self221.IsNullish) _self221 = GlobalV;
try {
InvokeC(s_228, "unpauseAnimations", ref _mc229[36]);
} catch (System.Exception _ex230) {
V e_231 = default;
e_231 = Caught(_ex230);

}
return default;
}, 1, "", false));
svgs_37 = Arr();
InvokeC(wantPlay_28, "forEach", ref _mc207[40], Fn((V _self232, int _argc233, V m_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc249 = _mc;
IC[] _ic240 = _ic;
if (_self232.IsNullish) _self232 = GlobalV;
if (Truthy((GetC(m_239, "isConnected", ref _ic240[41]) is var _t241 && Truthy(_t241) ? _t241 : (SEqS(GetC(m_239, "tagName", ref _ic240[42]), "AUDIO") ? V.True : V.False)))) {
try {
InvokeC(InvokeC(GetC(S_15, "_play", ref _ic240[43]), "call", ref _mc249[38], m_239), "catch", ref _mc249[39], Fn((V _self242, int _argc243, V _a245, V _a246, V _a247, V _a248, V[] _rest244) => {
if (_self242.IsNullish) _self242 = GlobalV;

return default;
}, 0, "", false));
} catch (System.Exception _ex250) {
V e_251 = default;
e_251 = Caught(_ex250);

}
}
return default;
}, 1, "", false));
wantPlay_28 = Arr();
InvokeC(wantResume_29, "forEach", ref _mc207[42], Fn((V _self252, int _argc253, V c_259, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc261 = _mc;
IC[] _ic260 = _ic;
if (_self252.IsNullish) _self252 = GlobalV;
try {
if (SEqS(GetC(c_259, "state", ref _ic260[44]), "suspended")) {
InvokeC(resume_33, "call", ref _mc261[41], c_259);
}
} catch (System.Exception _ex262) {
V e_263 = default;
e_263 = Caught(_ex262);

}
return default;
}, 1, "", false));
wantResume_29 = Arr();
h_206 = held_19;
held_19 = NewObj(0).V;
InvokeC(Object_keys(h_206), "forEach", ref _mc207[44], Fn((V _self264, int _argc265, V id_271, V _a268, V _a269, V _a270, V[] _rest266) => {
MC[] _mc272 = _mc;
if (_self264.IsNullish) _self264 = GlobalV;
SetK(frames_18, id_271, InvokeC(N_10, "raf", ref _mc272[43], Call(runFrame_20, V.Undef, id_271, GetK(h_206, id_271))));
return default;
}, 1, "", false));
Call(timersWake_25, V.Undef);
InvokeC(subs_14, "forEach", ref _mc207[46], Fn((V _self273, int _argc274, V f_280, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc284 = _mc;
IC[] _ic283 = _ic;
if (_self273.IsNullish) _self273 = GlobalV;
try {
Call(f_280, V.Undef, (false ? V.True : V.False));
} catch (System.Exception _ex281) {
V e_282 = default;
e_282 = Caught(_ex281);
InvokeC(GV("console", ref _ic283[45]), "error", ref _mc284[45], ((V)("[SquishSleep]")), e_282);
}
return default;
}, 1, "", false));
return default;
}, 0, "wake", false);
W_8 = GV("window", ref _ic285[46]);
perf_9 = GetC(W_8, "performance", ref _ic285[47]);
N_10 = Lit(ref _sh[0], _ln[0], (GetC(W_8, "requestAnimationFrame", ref _ic285[48]) is var _t287 && !Truthy(_t287) ? _t287 : InvokeC(GetC(W_8, "requestAnimationFrame", ref _ic285[49]), "bind", ref _mc286[47], W_8)), (GetC(W_8, "cancelAnimationFrame", ref _ic285[50]) is var _t288 && !Truthy(_t288) ? _t288 : InvokeC(GetC(W_8, "cancelAnimationFrame", ref _ic285[51]), "bind", ref _mc286[48], W_8)), InvokeC(GetC(W_8, "setTimeout", ref _ic285[52]), "bind", ref _mc286[49], W_8), InvokeC(GetC(W_8, "clearTimeout", ref _ic285[53]), "bind", ref _mc286[50], W_8), InvokeC(GetC(W_8, "setInterval", ref _ic285[54]), "bind", ref _mc286[51], W_8), InvokeC(GetC(W_8, "clearInterval", ref _ic285[55]), "bind", ref _mc286[52], W_8), InvokeC(GetC(perf_9, "now", ref _ic285[56]), "bind", ref _mc286[53], perf_9));
asleep_11 = (false ? V.True : V.False);
slept_12 = ((V)(0D));
fellAt_13 = ((V)(0D));
subs_14 = Arr();
S_15 = SetC(W_8, "SquishSleep", NewObj(4).Put("native", N_10).Getter("asleep", Fn((V _self289, int _argc290, V _a292, V _a293, V _a294, V _a295, V[] _rest291) => {
if (_self289.IsNullish) _self289 = GlobalV;
return asleep_11;
return default;
}, 0, "asleep", false)).Put("sleptMs", Fn((V _self296, int _argc297, V _a299, V _a300, V _a301, V _a302, V[] _rest298) => {
if (_self296.IsNullish) _self296 = GlobalV;
return slept_12;
return default;
}, 0, "sleptMs", false)).Put("on", Fn((V _self303, int _argc304, V f_310, V _a307, V _a308, V _a309, V[] _rest305) => {
MC[] _mc311 = _mc;
if (_self303.IsNullish) _self303 = GlobalV;
PushC(subs_14, ref _mc311[54], f_310);
return default;
}, 1, "on", false)).V, ref _ic285[57]);
vnow_16 = Fn((V _self312, int _argc313, V _a315, V _a316, V _a317, V _a318, V[] _rest314) => {
MC[] _mc319 = _mc;
if (_self312.IsNullish) _self312 = GlobalV;
return ((V)((ToNum((Truthy(asleep_11) ? fellAt_13 : InvokeC(N_10, "now", ref _mc319[55]))) - ToNum(slept_12))));
return default;
}, 0, "", false);
try {
SetC(perf_9, "now", vnow_16, ref _ic285[58]);
} catch (System.Exception _ex320) {
V e_321 = default;
e_321 = Caught(_ex320);

}
fid_17 = ((V)(1000000000D));
frames_18 = NewObj(0).V;
held_19 = NewObj(0).V;
if (Truthy(GetC(N_10, "raf", ref _ic285[59]))) {
SetC(W_8, "requestAnimationFrame", Fn((V _self322, int _argc323, V cb_329, V _a326, V _a327, V _a328, V[] _rest324) => {
MC[] _mc331 = _mc;
V id_330 = default;
if (_self322.IsNullish) _self322 = GlobalV;
id_330 = ((V)(PreInc(ref fid_17, 1D)));
if (Truthy(asleep_11)) {
SetK(held_19, id_330, cb_329);
} else {
SetK(frames_18, id_330, InvokeC(N_10, "raf", ref _mc331[56], Call(runFrame_20, V.Undef, id_330, cb_329)));
}
return id_330;
return default;
}, 1, "", false), ref _ic285[60]);
SetC(W_8, "cancelAnimationFrame", Fn((V _self332, int _argc333, V id_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc340 = _mc;
if (_self332.IsNullish) _self332 = GlobalV;
if (Truthy(GetK(held_19, id_339))) {
DeleteK(held_19, id_339);
return default;
}
if (!GetK(frames_18, id_339).IsNullish) {
InvokeC(N_10, "caf", ref _mc340[57], GetK(frames_18, id_339));
DeleteK(frames_18, id_339);
} else {
if (LtN(id_339, 1000000000D)) {
InvokeC(N_10, "caf", ref _mc340[58], id_339);
}
}
return default;
}, 1, "", false), ref _ic285[61]);
}
tid_21 = ((V)(1000000000D));
timers_22 = NewObj(0).V;
SetC(W_8, "setTimeout", Fn((V _self341, int _argc342, V cb_348, V ms_349, V _a346, V _a347, V[] _rest343) => {
MC[] _mc356 = _mc;
IC[] _ic355 = _ic;
V id_351 = default;
V args_352 = default;
V d_353 = default;
V T_354 = default;
if (_self341.IsNullish) _self341 = GlobalV;
V _arguments350 = Arguments(_argc342, cb_348, ms_349, _a346, _a347, _rest343);
if (!string.Equals(Typeof(cb_348), "function")) {
return InvokeC(GetC(N_10, "setTimeout", ref _ic355[62]), "apply", ref _mc356[59], W_8, _arguments350);
}
id_351 = ((V)(PreInc(ref tid_21, 1D)));
args_352 = InvokeC(GetC(GetC(GV("Array", ref _ic355[63]), "prototype", ref _ic355[64]), "slice", ref _ic355[65]), "call", ref _mc356[60], _arguments350, ((V)(2D)));
d_353 = ((V)(Max(0D, ToNum((((V)(ToNum(ms_349))) is var _t357 && Truthy(_t357) ? _t357 : ((V)(0D)))))));
T_354 = SetK(timers_22, id_351, Lit(ref _sh[1], _ln[1], Add(Call(vnow_16, V.Undef), d_353), ((V)(0D)), Fn((V _self358, int _argc359, V _a361, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc365 = _mc;
if (_self358.IsNullish) _self358 = GlobalV;
DeleteK(timers_22, id_351);
InvokeC(cb_348, "apply", ref _mc365[61], W_8, args_352);
return default;
}, 0, "run", false)));
if (!(Truthy(asleep_11))) {
Call(arm_23, V.Undef, T_354, d_353);
}
return id_351;
return default;
}, 2, "", false), ref _ic285[66]);
SetC(W_8, "setInterval", Fn((V _self366, int _argc367, V cb_373, V ms_374, V _a371, V _a372, V[] _rest368) => {
MC[] _mc380 = _mc;
IC[] _ic379 = _ic;
V id_376 = default;
V args_377 = default;
V T_378 = default;
if (_self366.IsNullish) _self366 = GlobalV;
V _arguments375 = Arguments(_argc367, cb_373, ms_374, _a371, _a372, _rest368);
if (!string.Equals(Typeof(cb_373), "function")) {
return InvokeC(GetC(N_10, "setInterval", ref _ic379[67]), "apply", ref _mc380[62], W_8, _arguments375);
}
id_376 = ((V)(PreInc(ref tid_21, 1D)));
args_377 = InvokeC(GetC(GetC(GV("Array", ref _ic379[68]), "prototype", ref _ic379[69]), "slice", ref _ic379[70]), "call", ref _mc380[63], _arguments375, ((V)(2D)));
T_378 = SetK(timers_22, id_376, Lit(ref _sh[2], _ln[2], ms_374, Fn((V _self381, int _argc382, V _a384, V _a385, V _a386, V _a387, V[] _rest383) => {
MC[] _mc388 = _mc;
if (_self381.IsNullish) _self381 = GlobalV;
if (!(Truthy(asleep_11))) {
InvokeC(cb_373, "apply", ref _mc388[64], W_8, args_377);
}
return default;
}, 0, "tick", false), ((V)(0D))));
if (!(Truthy(asleep_11))) {
SetC(T_378, "iv", InvokeC(N_10, "setInterval", ref _mc380[65], GetC(T_378, "tick", ref _ic379[71]), ms_374), ref _ic379[72]);
}
return id_376;
return default;
}, 2, "", false), ref _ic285[73]);
SetC(W_8, "clearTimeout", SetC(W_8, "clearInterval", Fn((V _self389, int _argc390, V id_396, V _a393, V _a394, V _a395, V[] _rest391) => {
MC[] _mc399 = _mc;
IC[] _ic400 = _ic;
V T_397 = default;
if (_self389.IsNullish) _self389 = GlobalV;
T_397 = GetK(timers_22, id_396);
if (!(Truthy(T_397))) {
if (Truthy((id_396 is var _t398 && !Truthy(_t398) ? _t398 : (LtN(id_396, 1000000000D) ? V.True : V.False)))) {
InvokeC(N_10, "clearTimeout", ref _mc399[66], id_396);
}
return default;
}
DeleteK(timers_22, id_396);
if (Truthy(GetC(T_397, "tick", ref _ic400[74]))) {
if (Truthy(GetC(T_397, "iv", ref _ic400[75]))) {
InvokeC(N_10, "clearInterval", ref _mc399[67], GetC(T_397, "iv", ref _ic400[76]));
}
} else {
if (Truthy(GetC(T_397, "n", ref _ic400[77]))) {
InvokeC(N_10, "clearTimeout", ref _mc399[68], GetC(T_397, "n", ref _ic400[78]));
}
}
return default;
}, 1, "", false), ref _ic285[79]), ref _ic285[80]);
media_26 = (string.Equals(GTypeof("Set"), "function") ? New(GV("Set", ref _ic285[81])) : V.Null);
contexts_27 = Arr();
wantPlay_28 = Arr();
wantResume_29 = Arr();
MP_30 = (GetC(W_8, "HTMLMediaElement", ref _ic285[82]) is var _t401 && !Truthy(_t401) ? _t401 : GetC(GetC(W_8, "HTMLMediaElement", ref _ic285[83]), "prototype", ref _ic285[84]));
if (Truthy((MP_30 is var _t402 && !Truthy(_t402) ? _t402 : media_26))) {
play_31 = GetC(MP_30, "play", ref _ic285[85]);
SetC(MP_30, "play", Fn((V _self403, int _argc404, V _a406, V _a407, V _a408, V _a409, V[] _rest405) => {
MC[] _mc423 = _mc;
IC[] _ic411 = _ic;
if (_self403.IsNullish) _self403 = GlobalV;
V _arguments410 = Arguments(_argc404, _a406, _a407, _a408, _a409, _rest405);
if (GtN(GetC(media_26, "size", ref _ic411[86]), 40D)) {
InvokeC(media_26, "forEach", ref _mc423[70], Fn((V _self412, int _argc413, V m_419, V _a416, V _a417, V _a418, V[] _rest414) => {
MC[] _mc422 = _mc;
IC[] _ic420 = _ic;
if (_self412.IsNullish) _self412 = GlobalV;
if (Truthy(((!(Truthy(GetC(m_419, "isConnected", ref _ic420[87]))) ? V.True : V.False) is var _t421 && !Truthy(_t421) ? _t421 : GetC(m_419, "paused", ref _ic420[88])))) {
InvokeC(media_26, "delete", ref _mc422[69], m_419);
}
return default;
}, 1, "", false));
}
InvokeC(media_26, "add", ref _mc423[71], _self403);
if (Truthy(asleep_11)) {
if (LtN(InvokeC(wantPlay_28, "indexOf", ref _mc423[72], _self403), 0D)) {
PushC(wantPlay_28, ref _mc423[73], _self403);
}
return InvokeC(GV("Promise", ref _ic411[89]), "resolve", ref _mc423[74]);
}
return InvokeC(play_31, "apply", ref _mc423[75], _self403, _arguments410);
return default;
}, 0, "", false), ref _ic285[90]);
SetC(S_15, "_play", play_31, ref _ic285[91]);
}
InvokeC(Arr(((V)("AudioContext")), ((V)("webkitAudioContext"))), "forEach", ref _mc286[82], Fn((V _self424, int _argc425, V k_431, V _a428, V _a429, V _a430, V[] _rest426) => {
IC[] _ic434 = _ic;
V C_432 = default;
V Wrapped_433 = default;
if (_self424.IsNullish) _self424 = GlobalV;
C_432 = GetK(W_8, k_431);
if (Truthy(((!string.Equals(Typeof(C_432), "function") ? V.True : V.False) is var _t435 && Truthy(_t435) ? _t435 : GetC(C_432, "__sq", ref _ic434[92])))) {
return default;
}
Wrapped_433 = Fn((V _self436, int _argc437, V _a439, V _a440, V _a441, V _a442, V[] _rest438) => {
MC[] _mc446 = _mc;
IC[] _ic445 = _ic;
V c_444 = default;
if (_self436.IsNullish) _self436 = GlobalV;
V _arguments443 = Arguments(_argc437, _a439, _a440, _a441, _a442, _rest438);
c_444 = New(InvokeC(GetC(GetC(GV("Function", ref _ic445[96]), "prototype", ref _ic445[97]), "bind", ref _ic445[98]), "apply", ref _mc446[78], C_432, InvokeC(Arr(V.Null), "concat", ref _mc446[77], InvokeC(GetC(GetC(GV("Array", ref _ic445[93]), "prototype", ref _ic445[94]), "slice", ref _ic445[95]), "call", ref _mc446[76], _arguments443))));
PushC(contexts_27, ref _mc446[79], c_444);
if (Truthy((asleep_11 is var _t447 && !Truthy(_t447) ? _t447 : (SEqS(GetC(c_444, "state", ref _ic445[99]), "running") ? V.True : V.False)))) {
InvokeC(c_444, "suspend", ref _mc446[80]);
PushC(wantResume_29, ref _mc446[81], c_444);
}
return c_444;
return default;
}, 0, "", false);
SetC(Wrapped_433, "prototype", GetC(C_432, "prototype", ref _ic434[100]), ref _ic434[101]);
SetC(Wrapped_433, "__sq", (true ? V.True : V.False), ref _ic434[102]);
try {
SetK(W_8, k_431, Wrapped_433);
} catch (System.Exception _ex448) {
V e_449 = default;
e_449 = Caught(_ex448);

}
return default;
}, 1, "", false));
BAC_32 = (GetC(W_8, "BaseAudioContext", ref _ic285[103]) is var _t450 && Truthy(_t450) ? _t450 : GetC(W_8, "AudioContext", ref _ic285[104]));
resume_33 = (BAC_32 is var _t451 && !Truthy(_t451) ? _t451 : GetC(GetC(BAC_32, "prototype", ref _ic285[105]), "resume", ref _ic285[106]));
if (Truthy(resume_33)) {
SetC(GetC(BAC_32, "prototype", ref _ic285[108]), "resume", Fn((V _self452, int _argc453, V _a455, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc460 = _mc;
IC[] _ic461 = _ic;
if (_self452.IsNullish) _self452 = GlobalV;
V _arguments459 = Arguments(_argc453, _a455, _a456, _a457, _a458, _rest454);
if (Truthy(asleep_11)) {
if (LtN(InvokeC(wantResume_29, "indexOf", ref _mc460[83], _self452), 0D)) {
PushC(wantResume_29, ref _mc460[84], _self452);
}
return InvokeC(GV("Promise", ref _ic461[107]), "resolve", ref _mc460[85]);
}
return InvokeC(resume_33, "apply", ref _mc460[86], _self452, _arguments459);
return default;
}, 0, "", false), ref _ic285[109]);
}
EP_34 = (GetC(W_8, "Element", ref _ic285[110]) is var _t462 && !Truthy(_t462) ? _t462 : GetC(GetC(W_8, "Element", ref _ic285[111]), "prototype", ref _ic285[112]));
anims_35 = Arr();
if (Truthy((EP_34 is var _t463 && !Truthy(_t463) ? _t463 : GetC(EP_34, "animate", ref _ic285[113])))) {
animate_36 = GetC(EP_34, "animate", ref _ic285[114]);
SetC(EP_34, "animate", Fn((V _self464, int _argc465, V _a467, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc473 = _mc;
V a_472 = default;
if (_self464.IsNullish) _self464 = GlobalV;
V _arguments471 = Arguments(_argc465, _a467, _a468, _a469, _a470, _rest466);
a_472 = InvokeC(animate_36, "apply", ref _mc473[87], _self464, _arguments471);
if (Truthy(asleep_11)) {
try {
InvokeC(a_472, "pause", ref _mc473[88]);
PushC(anims_35, ref _mc473[89], a_472);
} catch (System.Exception _ex474) {
V e_475 = default;
e_475 = Caught(_ex474);

}
}
return a_472;
return default;
}, 0, "", false), ref _ic285[115]);
}
svgs_37 = Arr();
style_38 = V.Null;
SetC(S_15, "set", Fn((V _self476, int _argc477, V on_483, V _a480, V _a481, V _a482, V[] _rest478) => {
if (_self476.IsNullish) _self476 = GlobalV;
if (Truthy(on_483)) {
Call(sleep_39, V.Undef);
} else {
Call(wake_40, V.Undef);
}
return default;
}, 1, "", false), ref _ic285[116]);
return default;
}, 0, "", false), V.Undef);
Call(Fn((V _self484, int _argc485, V _a487, V _a488, V _a489, V _a490, V[] _rest486) => {
MC[] _mc594 = _mc;
IC[] _ic582 = _ic;
V weak_491 = default;
V P_492 = default;
V t0_493 = default;
V n_494 = default;
V slow_495 = default;
V k_496 = default;
V last_497 = default;
V watching_498 = default;
V watch_499 = default;
V begin_500 = default;
V quiet_501 = default;
V scopes_502 = default;
V scopeName_503 = default;
V @base_504 = default;
V rc_505 = default;
V rn_506 = default;
V rt_507 = default;
V upTried_508 = default;
V trialUntil_509 = default;
V post_510 = default;
V stills_511 = default;
V SMIL1_512 = default;
V SMIL2_513 = default;
V mt_514 = default;
V mlast_515 = default;
V mn_516 = default;
V mworst_517 = default;
V mid_518 = default;
V meter_519 = default;
if (_self484.IsNullish) _self484 = GlobalV;
watch_499 = Fn((V _self520, int _argc521, V now_527, V _a524, V _a525, V _a526, V[] _rest522) => {
MC[] _mc543 = _mc;
IC[] _ic531 = _ic;
V back_528 = default;
V fps_529 = default;
V trial_530 = default;
if (_self520.IsNullish) _self520 = GlobalV;
if (GeN(GetC(P_492, "step", ref _ic531[117]), 3D)) {
watching_498 = (false ? V.True : V.False);
return default;
}
if (Truthy(GetC(P_492, "freeze", ref _ic531[118]))) {
watching_498 = (false ? V.True : V.False);
t0_493 = ((V)(0D));
slow_495 = ((V)(0D));
back_528 = Fn((V _self532, int _argc533, V _a535, V _a536, V _a537, V _a538, V[] _rest534) => {
IC[] _ic539 = _ic;
if (_self532.IsNullish) _self532 = GlobalV;
if (Truthy(GetC(P_492, "freeze", ref _ic539[119]))) {
Call(GV("setTimeout", ref _ic539[120]), V.Undef, back_528, ((V)(250D)));
return default;
}
if ((!(Truthy(watching_498)) && LtN(GetC(P_492, "step", ref _ic539[121]), 3D))) {
watching_498 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic539[122]), V.Undef, watch_499);
}
return default;
}, 0, "", false);
Call(GV("setTimeout", ref _ic531[123]), V.Undef, back_528, ((V)(250D)));
return default;
}
watching_498 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic531[124]), V.Undef, watch_499);
if ((((ToNum(now_527) - ToNum(last_497)) > 1000D) || Lt(now_527, quiet_501))) {
t0_493 = ((V)(0D));
}
last_497 = now_527;
if (!(Truthy(t0_493))) {
t0_493 = now_527;
n_494 = ((V)(0D));
return default;
}
PostInc(ref n_494, 1D);
if (((ToNum(now_527) - ToNum(t0_493)) < 1000D)) {
return default;
}
fps_529 = ((V)(((ToNum(n_494) * 1000D) / (ToNum(now_527) - ToNum(t0_493)))));
SetC(P_492, "fps", fps_529, ref _ic531[125]);
t0_493 = now_527;
n_494 = ((V)(0D));
trial_530 = ((SEqN(GetC(P_492, "step", ref _ic531[126]), 1D) ? V.True : V.False) is var _t542 && !Truthy(_t542) ? _t542 : ((Lt(now_527, trialUntil_509) ? V.True : V.False) is var _t541 && Truthy(_t541) ? _t541 : ((SEqS(scopeName_503, "house") ? V.True : V.False) is var _t540 && !Truthy(_t540) ? _t540 : GetC(upTried_508, "house", ref _ic531[127]))));
slow_495 = (LtN(fps_529, (Truthy(trial_530) ? 58D : (SEqN(GetC(P_492, "step", ref _ic531[128]), 1D) ? 55D : 45D))) ? Add(slow_495, ((V)(1D))) : ((V)(0D)));
if (GeN(slow_495, (Truthy(trial_530) ? 1D : (SEqN(GetC(P_492, "step", ref _ic531[129]), 1D) ? 2D : 3D)))) {
trialUntil_509 = ((V)(0D));
IncM(P_492, "step", 1D, false);
slow_495 = ((V)(0D));
try {
InvokeC(GV("localStorage", ref _ic531[133]), "setItem", ref _mc543[92], ((V)("sq.perfStep")), InvokeC(GV("JSON", ref _ic531[132]), "stringify", ref _mc543[91], Lit(ref _sh[3], _ln[3], GetC(P_492, "step", ref _ic531[130]), InvokeC(GV("Date", ref _ic531[131]), "now", ref _mc543[90]))));
} catch (System.Exception _ex544) {
V e_545 = default;
e_545 = Caught(_ex544);

}
}
return default;
}, 1, "watch", false);
begin_500 = Fn((V _self546, int _argc547, V _a549, V _a550, V _a551, V _a552, V[] _rest548) => {
IC[] _ic569 = _ic;
if (_self546.IsNullish) _self546 = GlobalV;
Call(GV("setTimeout", ref _ic569[136]), V.Undef, Fn((V _self561, int _argc562, V _a564, V _a565, V _a566, V _a567, V[] _rest563) => {
IC[] _ic568 = _ic;
if (_self561.IsNullish) _self561 = GlobalV;
if (!(Truthy(watching_498))) {
watching_498 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic568[135]), V.Undef, watch_499);
}
return default;
}, 0, "", false), ((V)(4000D)));
return default;
}, 0, "begin", false);
meter_519 = Fn((V _self570, int _argc571, V now_577, V _a574, V _a575, V _a576, V[] _rest572) => {
MC[] _mc581 = _mc;
IC[] _ic580 = _ic;
V dt_578 = default;
V m_579 = default;
if (_self570.IsNullish) _self570 = GlobalV;
mid_518 = Call(GV("requestAnimationFrame", ref _ic580[137]), V.Undef, meter_519);
if (!(Truthy(mt_514))) {
mt_514 = (mlast_515 = now_577);
mn_516 = ((V)(0D));
mworst_517 = ((V)(0D));
return default;
}
dt_578 = ((V)((ToNum(now_577) - ToNum(mlast_515))));
mlast_515 = now_577;
PostInc(ref mn_516, 1D);
if (Gt(dt_578, mworst_517)) {
mworst_517 = dt_578;
}
if (((ToNum(now_577) - ToNum(mt_514)) < 500D)) {
return default;
}
m_579 = Lit(ref _sh[4], _ln[4], ((V)(Round(((ToNum(mn_516) * 1000D) / (ToNum(now_577) - ToNum(mt_514)))))), ((V)(Round((1000D / Max(ToNum(mworst_517), 1D))))), (GtN(GetC(P_492, "step", ref _ic580[138]), 1D) ? V.True : V.False));
mt_514 = now_577;
mn_516 = ((V)(0D));
mworst_517 = ((V)(0D));
if (Truthy(GetC(GV("window", ref _ic580[139]), "ReactNativeWebView", ref _ic580[140]))) {
InvokeC(GetC(GV("window", ref _ic580[142]), "ReactNativeWebView", ref _ic580[143]), "postMessage", ref _mc581[94], InvokeC(GV("JSON", ref _ic580[141]), "stringify", ref _mc581[93], Lit(ref _sh[5], _ln[5], ((V)("fps")), m_579)));
}
return default;
}, 1, "meter", false);
weak_491 = ((GetC(GV("navigator", ref _ic582[144]), "deviceMemory", ref _ic582[145]) is var _t583 && !Truthy(_t583) ? _t583 : (LeN(GetC(GV("navigator", ref _ic582[146]), "deviceMemory", ref _ic582[147]), 2D) ? V.True : V.False)) is var _t585 && Truthy(_t585) ? _t585 : (GetC(GV("navigator", ref _ic582[148]), "hardwareConcurrency", ref _ic582[149]) is var _t584 && !Truthy(_t584) ? _t584 : (LeN(GetC(GV("navigator", ref _ic582[150]), "hardwareConcurrency", ref _ic582[151]), 2D) ? V.True : V.False)));
P_492 = SetC(GV("window", ref _ic582[152]), "SquishPerf", Lit(ref _sh[6], _ln[6], ((V)((Truthy(weak_491) ? 2D : 1D))), ((V)(0D))), ref _ic582[153]);
Object_defineProperty(P_492, ((V)("half")), Lit(ref _sh[7], _ln[7], Fn((V _self586, int _argc587, V _a589, V _a590, V _a591, V _a592, V[] _rest588) => {
IC[] _ic593 = _ic;
if (_self586.IsNullish) _self586 = GlobalV;
return (GtN(GetC(P_492, "step", ref _ic593[154]), 1D) ? V.True : V.False);
return default;
}, 0, "get", false)));
t0_493 = ((V)(0D));
n_494 = ((V)(0D));
slow_495 = ((V)(0D));
k_496 = ((V)(0D));
last_497 = ((V)(0D));
watching_498 = (false ? V.True : V.False);
if (SEqS(GetC(GV("document", ref _ic582[155]), "readyState", ref _ic582[156]), "complete")) {
Call(begin_500, V.Undef);
} else {
InvokeC(GV("window", ref _ic582[157]), "addEventListener", ref _mc594[95], ((V)("load")), begin_500);
}
InvokeC(GV("document", ref _ic582[158]), "addEventListener", ref _mc594[96], ((V)("visibilitychange")), Fn((V _self595, int _argc596, V _a598, V _a599, V _a600, V _a601, V[] _rest597) => {
if (_self595.IsNullish) _self595 = GlobalV;
t0_493 = ((V)(0D));
slow_495 = ((V)(0D));
mt_514 = ((V)(0D));
return default;
}, 0, "", false));
quiet_501 = ((V)(0D));
if (Truthy(GetC(GV("window", ref _ic582[159]), "SquishSleep", ref _ic582[160]))) {
InvokeC(GetC(GV("window", ref _ic582[162]), "SquishSleep", ref _ic582[163]), "on", ref _mc594[98], Fn((V _self602, int _argc603, V on_609, V _a606, V _a607, V _a608, V[] _rest604) => {
MC[] _mc611 = _mc;
IC[] _ic610 = _ic;
if (_self602.IsNullish) _self602 = GlobalV;
t0_493 = ((V)(0D));
slow_495 = ((V)(0D));
mt_514 = ((V)(0D));
if (!(Truthy(on_609))) {
quiet_501 = Add(InvokeC(GV("performance", ref _ic610[161]), "now", ref _mc611[97]), ((V)(2500D)));
}
return default;
}, 1, "", false));
}
SetC(P_492, "quiet", Fn((V _self612, int _argc613, V ms_619, V _a616, V _a617, V _a618, V[] _rest614) => {
MC[] _mc621 = _mc;
IC[] _ic620 = _ic;
if (_self612.IsNullish) _self612 = GlobalV;
quiet_501 = ((V)(Max(ToNum(quiet_501), ToNum(Add(InvokeC(GV("performance", ref _ic620[164]), "now", ref _mc621[99]), (ms_619 is var _t622 && Truthy(_t622) ? _t622 : ((V)(0D))))))));
t0_493 = ((V)(0D));
slow_495 = ((V)(0D));
return default;
}, 1, "", false), ref _ic582[165]);
scopes_502 = NewObj(0).V;
scopeName_503 = ((V)("menu"));
@base_504 = GetC(P_492, "step", ref _ic582[166]);
SetC(P_492, "scope", Fn((V _self623, int _argc624, V name_630, V _a627, V _a628, V _a629, V[] _rest625) => {
MC[] _mc633 = _mc;
IC[] _ic631 = _ic;
if (_self623.IsNullish) _self623 = GlobalV;
if ((!(Truthy(name_630)) || SEq(name_630, scopeName_503))) {
return default;
}
SetK(scopes_502, scopeName_503, GetC(P_492, "step", ref _ic631[167]));
scopeName_503 = name_630;
SetC(P_492, "step", (GetK(scopes_502, name_630) is var _t632 && Truthy(_t632) ? _t632 : (SEqS(name_630, "house") ? ((V)(Max(ToNum(@base_504), 2D))) : @base_504)), ref _ic631[168]);
t0_493 = ((V)(0D));
slow_495 = ((V)(0D));
rc_505 = ((V)(0D));
rn_506 = ((V)(0D));
trialUntil_509 = ((V)(0D));
quiet_501 = ((V)(Max(ToNum(quiet_501), ToNum(Add(InvokeC(GV("performance", ref _ic631[169]), "now", ref _mc633[100]), ((V)(1500D)))))));
if (((LtN(GetC(P_492, "step", ref _ic631[170]), 3D) && !(Truthy(watching_498))) && SEqS(GetC(GV("document", ref _ic631[171]), "readyState", ref _ic631[172]), "complete"))) {
watching_498 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic631[173]), V.Undef, watch_499);
}
return default;
}, 1, "", false), ref _ic582[174]);
SetC(P_492, "skipRig", Fn((V _self634, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
IC[] _ic641 = _ic;
if (_self634.IsNullish) _self634 = GlobalV;
if (SEqN(GetC(P_492, "step", ref _ic641[175]), 1D)) {
return (false ? V.True : V.False);
}
k_496 = ((V)((ToNum(Add(k_496, ((V)(1D)))) % ToNum(GetC(P_492, "step", ref _ic641[176])))));
return (!SEqN(k_496, 0D) ? V.True : V.False);
return default;
}, 0, "", false), ref _ic582[177]);
SetC(P_492, "rigStride", Fn((V _self642, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
IC[] _ic649 = _ic;
if (_self642.IsNullish) _self642 = GlobalV;
return GetC(P_492, "step", ref _ic649[178]);
return default;
}, 0, "", false), ref _ic582[179]);
SetC(P_492, "freeze", (false ? V.True : V.False), ref _ic582[180]);
rc_505 = ((V)(0D));
rn_506 = ((V)(0D));
rt_507 = ((V)(0D));
upTried_508 = NewObj(0).V;
trialUntil_509 = ((V)(0D));
SetC(P_492, "rigCost", Fn((V _self650, int _argc651, V ms_657, V N_658, V _a655, V _a656, V[] _rest652) => {
MC[] _mc662 = _mc;
IC[] _ic660 = _ic;
V now_659 = default;
if (_self650.IsNullish) _self650 = GlobalV;
if (Truthy((((!SEqN(GetC(P_492, "step", ref _ic660[181]), 2D) ? V.True : V.False) is var _t661 && Truthy(_t661) ? _t661 : GetK(upTried_508, scopeName_503)) is var _t663 && Truthy(_t663) ? _t663 : (Lt(InvokeC(GV("performance", ref _ic660[182]), "now", ref _mc662[101]), quiet_501) ? V.True : V.False)))) {
rc_505 = ((V)(0D));
rn_506 = ((V)(0D));
rt_507 = ((V)(0D));
return default;
}
now_659 = InvokeC(GV("performance", ref _ic660[183]), "now", ref _mc662[102]);
if (!(Truthy(rt_507))) {
rt_507 = now_659;
}
rc_505 = Add(rc_505, ((V)((ToNum(ms_657) * ToNum(N_658)))));
PostInc(ref rn_506, 1D);
if (((ToNum(now_659) - ToNum(rt_507)) < 3000D)) {
return default;
}
if ((GtN(rn_506, 60D) && ((ToNum(rc_505) / ToNum(rn_506)) < 7D))) {
SetK(upTried_508, scopeName_503, (true ? V.True : V.False));
SetC(P_492, "step", ((V)(1D)), ref _ic660[184]);
slow_495 = ((V)(0D));
t0_493 = ((V)(0D));
trialUntil_509 = Add(now_659, ((V)(6000D)));
if (!(Truthy(watching_498))) {
watching_498 = (true ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic660[185]), V.Undef, watch_499);
}
}
rc_505 = ((V)(0D));
rn_506 = ((V)(0D));
rt_507 = now_659;
return default;
}, 2, "", false), ref _ic582[186]);
post_510 = Call(Fn((V _self664, int _argc665, V _a667, V _a668, V _a669, V _a670, V[] _rest666) => {
IC[] _ic682 = _ic;
V q_671 = default;
V ch_672 = default;
if (_self664.IsNullish) _self664 = GlobalV;
if (!string.Equals(GTypeof("MessageChannel"), "function")) {
return Fn((V _self673, int _argc674, V f_680, V _a677, V _a678, V _a679, V[] _rest675) => {
IC[] _ic681 = _ic;
if (_self673.IsNullish) _self673 = GlobalV;
Call(GV("setTimeout", ref _ic681[187]), V.Undef, f_680, ((V)(0D)));
return default;
}, 1, "", false);
}
q_671 = Arr();
ch_672 = New(GV("MessageChannel", ref _ic682[188]));
SetC(GetC(ch_672, "port1", ref _ic682[189]), "onmessage", Fn((V _self683, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
MC[] _mc691 = _mc;
V f_690 = default;
if (_self683.IsNullish) _self683 = GlobalV;
f_690 = InvokeC(q_671, "shift", ref _mc691[103]);
if (Truthy(f_690)) {
Call(f_690, V.Undef);
}
return default;
}, 0, "", false), ref _ic682[190]);
return Fn((V _self692, int _argc693, V f_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc700 = _mc;
IC[] _ic701 = _ic;
if (_self692.IsNullish) _self692 = GlobalV;
PushC(q_671, ref _mc700[104], f_699);
InvokeC(GetC(ch_672, "port2", ref _ic701[191]), "postMessage", ref _mc700[105], ((V)(0D)));
return default;
}, 1, "", false);
return default;
}, 0, "", false), V.Undef);
SetC(P_492, "post", post_510, ref _ic582[192]);
SetC(P_492, "painted", Fn((V _self702, int _argc703, V fn_709, V _a706, V _a707, V _a708, V[] _rest704) => {
IC[] _ic724 = _ic;
if (_self702.IsNullish) _self702 = GlobalV;
Call(GV("requestAnimationFrame", ref _ic724[193]), V.Undef, Fn((V _self717, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
if (_self717.IsNullish) _self717 = GlobalV;
Call(post_510, V.Undef, fn_709);
return default;
}, 0, "", false));
return default;
}, 1, "", false), ref _ic582[194]);
stills_511 = (string.Equals(GTypeof("Map"), "function") ? New(GV("Map", ref _ic582[195])) : V.Null);
SMIL1_512 = NewRegExp(RX0, "<(animate|animateTransform|animateMotion|animateColor|set)\\b[^>]*\\/>", "g");
SMIL2_513 = NewRegExp(RX1, "<(animate|animateTransform|animateMotion|animateColor)\\b[^>]*>[\\s\\S]*?<\\/\\1>", "g");
SetC(GV("window", ref _ic582[199]), "SquishStill", Fn((V _self725, int _argc726, V src_732, V _a729, V _a730, V _a731, V[] _rest727) => {
MC[] _mc739 = _mc;
IC[] _ic741 = _ic;
V @out_733 = default;
V i_734 = default;
V head_735 = default;
V body_736 = default;
V enc_737 = default;
V svg_738 = default;
if (_self725.IsNullish) _self725 = GlobalV;
if (((!(Truthy(src_732)) || !string.Equals(Typeof(src_732), "string")) || !SEqN(InvokeC(src_732, "indexOf", ref _mc739[106], ((V)("data:image/svg+xml"))), 0D))) {
return src_732;
}
if ((((LtN(InvokeC(src_732, "indexOf", ref _mc739[107], ((V)("%3Canimate"))), 0D) && LtN(InvokeC(src_732, "indexOf", ref _mc739[108], ((V)("%3Cset"))), 0D)) && LtN(InvokeC(src_732, "indexOf", ref _mc739[109], ((V)("<animate"))), 0D)) && LtN(InvokeC(src_732, "indexOf", ref _mc739[110], ((V)("<set"))), 0D))) {
return src_732;
}
if (Truthy((stills_511 is var _t740 && !Truthy(_t740) ? _t740 : InvokeC(stills_511, "has", ref _mc739[111], src_732)))) {
return InvokeC(stills_511, "get", ref _mc739[112], src_732);
}
@out_733 = src_732;
try {
i_734 = InvokeC(src_732, "indexOf", ref _mc739[113], ((V)(",")));
head_735 = InvokeC(src_732, "slice", ref _mc739[114], ((V)(0D)), Add(i_734, ((V)(1D))));
body_736 = InvokeC(src_732, "slice", ref _mc739[115], Add(i_734, ((V)(1D))));
enc_737 = InvokeC(NewRegExp(RX2, "%[0-9a-fA-F]{2}", ""), "test", ref _mc739[116], body_736);
svg_738 = (Truthy(enc_737) ? Call(GV("decodeURIComponent", ref _ic741[196]), V.Undef, body_736) : body_736);
svg_738 = InvokeC(InvokeC(svg_738, "replace", ref _mc739[117], SMIL1_512, ((V)(""))), "replace", ref _mc739[118], SMIL2_513, ((V)("")));
@out_733 = Add(head_735, (Truthy(enc_737) ? Call(GV("encodeURIComponent", ref _ic741[197]), V.Undef, svg_738) : svg_738));
} catch (System.Exception _ex742) {
V e_743 = default;
e_743 = Caught(_ex742);
@out_733 = src_732;
}
if (Truthy(stills_511)) {
if (GtN(GetC(stills_511, "size", ref _ic741[198]), 400D)) {
InvokeC(stills_511, "clear", ref _mc739[119]);
}
InvokeC(stills_511, "set", ref _mc739[120], src_732, @out_733);
}
return @out_733;
return default;
}, 1, "", false), ref _ic582[200]);
SetC(P_492, "steady", Fn((V _self744, int _argc745, V fn_751, V max_752, V n_753, V _a750, V[] _rest746) => {
MC[] _mc780 = _mc;
IC[] _ic779 = _ic;
V start_754 = default;
V last_755 = default;
V good_756 = default;
V done_757 = default;
V go_758 = default;
V f_759 = default;
if (_self744.IsNullish) _self744 = GlobalV;
go_758 = Fn((V _self760, int _argc761, V _a763, V _a764, V _a765, V _a766, V[] _rest762) => {
if (_self760.IsNullish) _self760 = GlobalV;
if (Truthy(done_757)) {
return default;
}
done_757 = (true ? V.True : V.False);
Call(fn_751, V.Undef);
return default;
}, 0, "go", false);
f_759 = Fn((V _self767, int _argc768, V now_774, V _a771, V _a772, V _a773, V[] _rest769) => {
IC[] _ic776 = _ic;
if (_self767.IsNullish) _self767 = GlobalV;
if (Truthy(done_757)) {
return default;
}
if (Truthy((last_755 is var _t775 && !Truthy(_t775) ? _t775 : (((ToNum(now_774) - ToNum(last_755)) < 34D) ? V.True : V.False)))) {
PostInc(ref good_756, 1D);
} else {
good_756 = ((V)(0D));
}
last_755 = now_774;
if ((Ge(good_756, n_753) || Gt(((V)((ToNum(now_774) - ToNum(start_754)))), max_752))) {
Call(go_758, V.Undef);
} else {
Call(GV("requestAnimationFrame", ref _ic776[201]), V.Undef, f_759);
}
return default;
}, 1, "f", false);
max_752 = (max_752 is var _t777 && Truthy(_t777) ? _t777 : ((V)(2000D)));
n_753 = (n_753 is var _t778 && Truthy(_t778) ? _t778 : ((V)(3D)));
start_754 = InvokeC(GV("performance", ref _ic779[202]), "now", ref _mc780[121]);
last_755 = ((V)(0D));
good_756 = ((V)(0D));
done_757 = (false ? V.True : V.False);
Call(GV("requestAnimationFrame", ref _ic779[203]), V.Undef, f_759);
return default;
}, 3, "", false), ref _ic582[204]);
SetC(P_492, "slices", Fn((V _self781, int _argc782, V steps_788, V budget_789, V _a786, V _a787, V[] _rest783) => {
IC[] _ic815 = _ic;
V i_790 = default;
if (_self781.IsNullish) _self781 = GlobalV;
budget_789 = (budget_789 is var _t791 && Truthy(_t791) ? _t791 : ((V)(6D)));
i_790 = ((V)(0D));
return New(GV("Promise", ref _ic815[208]), Fn((V _self792, int _argc793, V res_799, V _a796, V _a797, V _a798, V[] _rest794) => {
MC[] _mc814 = _mc;
V run_800 = default;
if (_self792.IsNullish) _self792 = GlobalV;
run_800 = Fn((V _self801, int _argc802, V _a804, V _a805, V _a806, V _a807, V[] _rest803) => {
MC[] _mc811 = _mc;
IC[] _ic810 = _ic;
V t0_808 = default;
V r_809 = default;
if (_self801.IsNullish) _self801 = GlobalV;
t0_808 = InvokeC(GV("performance", ref _ic810[205]), "now", ref _mc811[122]);
while (Lt(i_790, GetLen(steps_788))) {

try {
r_809 = InvokeK(steps_788, ((V)(PostInc(ref i_790, 1D))));
} catch (System.Exception _ex812) {
V e_813 = default;
e_813 = Caught(_ex812);
InvokeC(GV("console", ref _ic810[206]), "error", ref _mc811[123], ((V)("[SquishPerf.slices]")), e_813);
}
if (SEq(r_809, (false ? V.True : V.False))) {
i_790 = GetLen(steps_788);
break;
}
if (Gt(((V)((ToNum(InvokeC(GV("performance", ref _ic810[207]), "now", ref _mc811[124])) - ToNum(t0_808)))), budget_789)) {
break;
}
}
if (Lt(i_790, GetLen(steps_788))) {
InvokeC(P_492, "painted", ref _mc811[125], run_800);
} else {
Call(res_799, V.Undef);
}
return default;
}, 0, "run", false);
InvokeC(P_492, "painted", ref _mc814[126], run_800);
return default;
}, 1, "", false));
return default;
}, 2, "", false), ref _ic582[209]);
mt_514 = ((V)(0D));
mlast_515 = ((V)(0D));
mn_516 = ((V)(0D));
mworst_517 = ((V)(0D));
mid_518 = ((V)(0D));
SetC(P_492, "meter", Fn((V _self816, int _argc817, V on_823, V _a820, V _a821, V _a822, V[] _rest818) => {
IC[] _ic825 = _ic;
if (_self816.IsNullish) _self816 = GlobalV;
if (Truthy((on_823 is var _t824 && !Truthy(_t824) ? _t824 : (!(Truthy(mid_518)) ? V.True : V.False)))) {
mt_514 = ((V)(0D));
mid_518 = Call(GV("requestAnimationFrame", ref _ic825[210]), V.Undef, meter_519);
} else {
if (Truthy(((!(Truthy(on_823)) ? V.True : V.False) is var _t826 && !Truthy(_t826) ? _t826 : mid_518))) {
Call(GV("cancelAnimationFrame", ref _ic825[211]), V.Undef, mid_518);
mid_518 = ((V)(0D));
}
}
return default;
}, 1, "", false), ref _ic582[212]);
return default;
}, 0, "", false), V.Undef);
Call(Fn((V _self827, int _argc828, V _a830, V _a831, V _a832, V _a833, V[] _rest829) => {
IC[] _ic938 = _ic;
V pend_834 = default;
V done_835 = default;
V TABLE_836 = default;
V wrap_837 = default;
if (_self827.IsNullish) _self827 = GlobalV;
wrap_837 = Fn((V _self838, int _argc839, V fn_845, V H_846, V name_847, V _a844, V[] _rest840) => {
if (_self838.IsNullish) _self838 = GlobalV;
return Fn((V _self848, int _argc849, V key_855, V X_856, V _a853, V _a854, V[] _rest850) => {
MC[] _mc862 = _mc;
V self_858 = default;
V args_859 = default;
V T_860 = default;
if (_self848.IsNullish) _self848 = GlobalV;
V _arguments857 = Arguments(_argc849, key_855, X_856, _a853, _a854, _rest850);
if (Truthy((((key_855.IsNullish || SEqS(key_855, "")) ? V.True : V.False) is var _t861 && Truthy(_t861) ? _t861 : GetK(done_835, key_855)))) {
return InvokeC(fn_845, "apply", ref _mc862[127], _self848, _arguments857);
}
self_858 = _self848;
args_859 = _arguments857;
T_860 = GetK(H_846, GetK(TABLE_836, name_847));
if (Truthy((T_860 is var _t863 && !Truthy(_t863) ? _t863 : (!(HasProperty(T_860, key_855)) ? V.True : V.False)))) {
SetK(T_860, key_855, (X_856 is var _t864 && Truthy(_t864) ? _t864 : NewObj(0).V));
}
PushC((GetK(pend_834, key_855) is var _t873 && Truthy(_t873) ? _t873 : SetK(pend_834, key_855, Arr())), ref _mc862[129], Fn((V _self865, int _argc866, V _a868, V _a869, V _a870, V _a871, V[] _rest867) => {
MC[] _mc872 = _mc;
if (_self865.IsNullish) _self865 = GlobalV;
InvokeC(fn_845, "apply", ref _mc872[128], self_858, args_859);
return default;
}, 0, "", false));
return default;
}, 2, "", false);
return default;
}, 3, "wrap", false);
pend_834 = NewObj(0).V;
done_835 = NewObj(0).V;
TABLE_836 = Lit(ref _sh[8], _ln[8], ((V)("PROF")), ((V)("BED")), ((V)("WAT")), ((V)("PLY")), ((V)("BB")), ((V)("CX")));
SetC(GV("window", ref _ic938[217]), "SquishLazy", Lit(ref _sh[10], _ln[10], Fn((V _self874, int _argc875, V H_881, V _a878, V _a879, V _a880, V[] _rest876) => {
MC[] _mc891 = _mc;
IC[] _ic892 = _ic;
V cb_882 = default;
if (_self874.IsNullish) _self874 = GlobalV;
InvokeC(Arr(((V)("build")), ((V)("bedBuild")), ((V)("waterBuild")), ((V)("playBuild")), ((V)("bBuild"))), "forEach", ref _mc891[130], Fn((V _self883, int _argc884, V n_890, V _a887, V _a888, V _a889, V[] _rest885) => {
if (_self883.IsNullish) _self883 = GlobalV;
if (string.Equals(Typeof(GetK(H_881, n_890)), "function")) {
SetK(H_881, n_890, Call(wrap_837, V.Undef, GetK(H_881, n_890), H_881, n_890));
}
return default;
}, 1, "", false));
cb_882 = (string.Equals(Typeof(GetC(H_881, "cBuild", ref _ic892[215])), "function") ? Call(wrap_837, V.Undef, GetC(H_881, "cBuild", ref _ic892[213]), H_881, ((V)("cBuild"))) : GetC(H_881, "cBuild", ref _ic892[214]));
Object_defineProperty(H_881, ((V)("cBuild")), Lit(ref _sh[9], _ln[9], (true ? V.True : V.False), (true ? V.True : V.False), Fn((V _self893, int _argc894, V _a896, V _a897, V _a898, V _a899, V[] _rest895) => {
if (_self893.IsNullish) _self893 = GlobalV;
return cb_882;
return default;
}, 0, "get", false), Fn((V _self900, int _argc901, V f_907, V _a904, V _a905, V _a906, V[] _rest902) => {
if (_self900.IsNullish) _self900 = GlobalV;
cb_882 = (string.Equals(Typeof(f_907), "function") ? Call(wrap_837, V.Undef, f_907, H_881, ((V)("cBuild"))) : f_907);
return default;
}, 1, "set", false)));
return default;
}, 1, "house", false), Fn((V _self908, int _argc909, V key_915, V _a912, V _a913, V _a914, V[] _rest910) => {
MC[] _mc930 = _mc;
V q_916 = default;
if (_self908.IsNullish) _self908 = GlobalV;
if (Truthy(((!(Truthy(key_915)) ? V.True : V.False) is var _t917 && Truthy(_t917) ? _t917 : GetK(done_835, key_915)))) {
return default;
}
SetK(done_835, key_915, ((V)(1D)));
q_916 = GetK(pend_834, key_915);
if (!(Truthy(q_916))) {
return default;
}
DeleteK(pend_834, key_915);
InvokeC(q_916, "forEach", ref _mc930[132], Fn((V _self918, int _argc919, V f_925, V _a922, V _a923, V _a924, V[] _rest920) => {
MC[] _mc929 = _mc;
IC[] _ic928 = _ic;
if (_self918.IsNullish) _self918 = GlobalV;
try {
Call(f_925, V.Undef);
} catch (System.Exception _ex926) {
V e_927 = default;
e_927 = Caught(_ex926);
InvokeC(GV("console", ref _ic928[216]), "error", ref _mc929[131], ((V)("[SquishLazy]")), key_915, e_927);
}
return default;
}, 1, "", false));
return default;
}, 1, "need", false), Fn((V _self931, int _argc932, V _a934, V _a935, V _a936, V _a937, V[] _rest933) => {
if (_self931.IsNullish) _self931 = GlobalV;
return GetLen(Object_keys(pend_834));
return default;
}, 0, "pending", false)), ref _ic938[218]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
