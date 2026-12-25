// snack2-house.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack2_house_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(90);
_mc = NewMC(78);
_sh = new Shape[158];
_ln = new string[][] {
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "pose", "lpose" },
new string[] { "hug", "sq", "smile", "close" },
new string[] { "pop", "cfz" },
new string[] { "pop" },
new string[] { "cfz" },
new string[] { "flop", "close", "smile" },
new string[] { "ume" },
new string[] { "ume" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close" },
new string[] { "cap", "wob", "smile", "hap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "veg", "smile", "hap" },
new string[] { "slurp", "puff", "mw", "hap", "smile" },
new string[] { "slurp", "puff", "mw" },
new string[] { "fluff", "smile", "hap" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "hug", "close" },
new string[] { "cfz", "close" },
new string[] { "flop", "close" },
new string[] { "nwr", "close" },
new string[] { "cap", "close" },
new string[] { "snap", "close" },
new string[] { "cork", "close" },
new string[] { "kt", "close" },
new string[] { "veg", "close" },
new string[] { "fluff", "close" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "dn", "up" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "f", "lf" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "hug" },
new string[] { "pop" },
new string[] { "flop" },
new string[] { "ume" },
new string[] { "cap" },
new string[] { "snap" },
new string[] { "cork" },
new string[] { "knot" },
new string[] { "veg" },
new string[] { "lid" },
new string[] { "fluff" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "dr", "wk", "s" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "a", "b", "f" },
new string[] { "sw", "k", "s" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "hug" },
new string[] { "cheer", "cheerFx" },
new string[] { "pop" },
new string[] { "cheer", "cheerFx" },
new string[] { "pull" },
new string[] { "cheer" },
new string[] { "ume" },
new string[] { "cheer" },
new string[] { "cap" },
new string[] { "cheer" },
new string[] { "snap" },
new string[] { "cheer", "cheerFx" },
new string[] { "cork" },
new string[] { "cheer", "cheerFx" },
new string[] { "knot" },
new string[] { "cheer" },
new string[] { "veg" },
new string[] { "cheer" },
new string[] { "lid" },
new string[] { "cheer", "cheerFx" },
new string[] { "fluff" },
new string[] { "cheer", "cheerFx" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx" },
new string[] { "sn", "p", "sp" },
new string[] { "frankie", "corny", "peppi", "nori", "sunny", "toco", "churro", "khinki", "maki", "noodle", "flossie" },
new string[] { "fc", "tk", "tb", "sn" },
new string[] { "ks", "pc", "hc", "mc" },
new string[] { "pop" },
new string[] { "snap" },
new string[] { "fluff" },
new string[] { "knot" },
new string[] { "corny", "toco", "flossie", "khinki" },
new string[] { "slip" },
new string[] { "g", "a", "x" },
new string[] { "pop" },
new string[] { "g", "a", "x" },
new string[] { "flop" },
new string[] { "g", "a", "x" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "snap" },
new string[] { "g", "a", "x" },
new string[] { "cork" },
new string[] { "g", "a", "x" },
new string[] { "knot" },
new string[] { "g", "a", "x" },
new string[] { "veg" },
new string[] { "g", "a", "x" },
new string[] { "lid" },
new string[] { "g", "a", "x", "fx" },
new string[] { "g", "a" },
new string[] { "hug", "sq", "smile", "close" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "slip" },
new string[] { "pop", "cfz" },
new string[] { "pop" },
new string[] { "cfz" },
new string[] { "flop", "close", "smile" },
new string[] { "pull", "lift" },
new string[] { "pull", "lift" },
new string[] { "ume" },
new string[] { "ume" },
new string[] { "pitch", "close" },
new string[] { "pitch", "close" },
new string[] { "cap", "wob", "smile", "hap" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "snap" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "cork" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "knot" },
new string[] { "veg", "smile", "hap" },
new string[] { "slurp", "puff", "mw", "hap", "smile" },
new string[] { "slurp", "puff", "mw" },
new string[] { "fluff", "smile", "hap" },
new string[] { "swirl" },
new string[] { "swirl" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc355 = _mc;
IC[] _ic353 = _ic;
V K_8 = default;
V walks_9 = default;
if (_self1.IsNullish) _self1 = GlobalV;
K_8 = Arr(((V)("frankie")), ((V)("corny")), ((V)("peppi")), ((V)("nori")), ((V)("sunny")), ((V)("toco")), ((V)("churro")), ((V)("khinki")), ((V)("maki")), ((V)("noodle")), ((V)("flossie")));
PushC(SetC(GV("window", ref _ic353[39]), "HouseCreatures", (GetC(GV("window", ref _ic353[37]), "HouseCreatures", ref _ic353[38]) is var _t354 && Truthy(_t354) ? _t354 : Arr()), ref _ic353[40]), ref _mc355[41], Fn((V _self10, int _argc11, V H_17, V _a14, V _a15, V _a16, V[] _rest12) => {
MC[] _mc317 = _mc;
IC[] _ic290 = _ic;
V build_18 = default;
V bedBuild_19 = default;
V waterBuild_20 = default;
V playBuild_21 = default;
V bBuild_22 = default;
V hand_23 = default;
V both_24 = default;
V o_25 = default;
V sp_26 = default;
V bk_27 = default;
V hop_28 = default;
V RL_29 = default;
V mk_30 = default;
V SIG_31 = default;
V SLEEPY_32 = default;
V DR_33 = default;
V WK_34 = default;
V SW_35 = default;
V SN_36 = default;
V CHEER_37 = default;
V FC_38 = default;
V TBC_39 = default;
if (_self10.IsNullish) _self10 = GlobalV;
{ V _t40 = H_17;
if (_t40.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t40));
{ V _t41 = Get(_t40, "build");
build_18 = _t41; }
{ V _t42 = Get(_t40, "bedBuild");
bedBuild_19 = _t42; }
{ V _t43 = Get(_t40, "waterBuild");
waterBuild_20 = _t43; }
{ V _t44 = Get(_t40, "playBuild");
playBuild_21 = _t44; }
{ V _t45 = Get(_t40, "bBuild");
bBuild_22 = _t45; }
{ V _t46 = Get(_t40, "hand");
hand_23 = _t46; }
{ V _t47 = Get(_t40, "both");
both_24 = _t47; }
{ V _t48 = Get(_t40, "o");
o_25 = _t48; } }
sp_26 = Fn((V _arrowThis59, int _argc49, V t_55, V v_56, V d_57, V hold_58, V[] _rest50) => {
MC[] _mc70 = _mc;
V b_60 = default;
b_60 = NewObj(0).V;
InvokeC(Object_keys(v_56), "forEach", ref _mc70[0], Fn((V _arrowThis68, int _argc61, V k_67, V _a64, V _a65, V _a66, V[] _rest62) => {
IC[] _ic69 = _ic;
return SetK(b_60, k_67, (!GetK(GetC(t_55, "B", ref _ic69[1]), k_67).IsNullish ? GetK(GetC(t_55, "B", ref _ic69[0]), k_67) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_55, "to", ref _mc70[1], ((V)((ToNum((d_57 is var _t73 && Truthy(_t73) ? _t73 : ((V)(700D)))) * 0.4))), v_56, ((V)("o"))), "wait", ref _mc70[2], (hold_58 is var _t72 && Truthy(_t72) ? _t72 : ((V)(300D)))), "to", ref _mc70[3], ((V)((ToNum((d_57 is var _t71 && Truthy(_t71) ? _t71 : ((V)(700D)))) * 0.6))), b_60, ((V)("io")));
return t_55;
return default;
}, 4, "", true);
bk_27 = Fn((V _arrowThis82, int _argc74, V t_80, V d_81, V _a78, V _a79, V[] _rest75) => {
MC[] _mc84 = _mc;
return InvokeC(t_80, "back", ref _mc84[4], (d_81 is var _t83 && Truthy(_t83) ? _t83 : ((V)(420D))));
}, 2, "", true);
hop_28 = Lit(ref _sh[0], _ln[0], ((V)("hop")), ((V)("hop")));
RL_29 = Lit(ref _sh[1], _ln[1], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D)));
mk_30 = Fn((V _arrowThis94, int _argc85, V key_91, V @base_92, V P_93, V _a90, V[] _rest86) => {
IC[] _ic95 = _ic;
return Call(build_18, V.Undef, key_91, Call(o_25, V.Undef, @base_92, P_93, Lit(ref _sh[2], _ln[2], Call(o_25, V.Undef, (GetC(@base_92, "pose", ref _ic95[2]) is var _t96 && Truthy(_t96) ? _t96 : NewObj(0).V), (GetC(P_93, "pose", ref _ic95[3]) is var _t97 && Truthy(_t97) ? _t97 : NewObj(0).V)), Call(o_25, V.Undef, (GetC(@base_92, "lpose", ref _ic95[4]) is var _t98 && Truthy(_t98) ? _t98 : NewObj(0).V), RL_29, (GetC(P_93, "lpose", ref _ic95[5]) is var _t99 && Truthy(_t99) ? _t99 : NewObj(0).V)))));
}, 3, "", true);
SIG_31 = Lit(ref _sh[26], _ln[26], Fn((V _arrowThis107, int _argc100, V t_106, V _a103, V _a104, V _a105, V[] _rest101) => {
MC[] _mc109 = _mc;
IC[] _ic108 = _ic;
Call(sp_26, V.Undef, t_106, Lit(ref _sh[3], _ln[3], ((V)((-0.7))), Add(GetC(GetC(t_106, "B", ref _ic108[6]), "sq", ref _ic108[7]), ((V)(0.04))), ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(900D)));
InvokeC(t_106, "fx", ref _mc109[5], ((V)("mustard")), ((V)("head")));
return t_106;
return default;
}, 1, "frankie", true), Fn((V _arrowThis117, int _argc110, V t_116, V _a113, V _a114, V _a115, V[] _rest111) => {
MC[] _mc118 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_116, "to", ref _mc118[6], ((V)(200D)), Lit(ref _sh[6], _ln[6], ((V)(1D)))), "wait", ref _mc118[7], ((V)(300D))), "to", ref _mc118[8], ((V)(120D)), Lit(ref _sh[5], _ln[5], ((V)(1D))), ((V)("o"))), "fx", ref _mc118[9], ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc118[10], ((V)(380D)), Lit(ref _sh[4], _ln[4], ((V)(0D)), ((V)(0D))), ((V)("i")));
return Call(bk_27, V.Undef, t_116);
return default;
}, 1, "corny", true), Fn((V _arrowThis126, int _argc119, V t_125, V _a122, V _a123, V _a124, V[] _rest120) => {
return Call(sp_26, V.Undef, t_125, Lit(ref _sh[7], _ln[7], ((V)(0.8)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "peppi", true), Fn((V _arrowThis134, int _argc127, V t_133, V _a130, V _a131, V _a132, V[] _rest128) => {
MC[] _mc138 = _mc;
IC[] _ic135 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_133, "to", ref _mc138[11], ((V)(300D)), Lit(ref _sh[11], _ln[11], ((V)((ToNum((GetC(GetC(t_133, "B", ref _ic135[10]), "pitch", ref _ic135[11]) is var _t137 && Truthy(_t137) ? _t137 : ((V)(0D)))) - 0.15))), ((V)(0.6)))), "wait", ref _mc138[12], ((V)(200D))), "to", ref _mc138[13], ((V)(300D)), Lit(ref _sh[10], _ln[10], (GetC(GetC(t_133, "B", ref _ic135[8]), "pitch", ref _ic135[9]) is var _t136 && Truthy(_t136) ? _t136 : ((V)(0D))), ((V)(0D)))), "to", ref _mc138[14], ((V)(140D)), Lit(ref _sh[9], _ln[9], ((V)(1D))), ((V)("o"))), "to", ref _mc138[15], ((V)(300D)), Lit(ref _sh[8], _ln[8], ((V)(0D))), ((V)("i")));
return Call(bk_27, V.Undef, t_133);
return default;
}, 1, "nori", true), Fn((V _arrowThis146, int _argc139, V t_145, V _a142, V _a143, V _a144, V[] _rest140) => {
return Call(sp_26, V.Undef, t_145, Lit(ref _sh[12], _ln[12], ((V)(0.7)), ((V)(0.8)), ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(700D)));
}, 1, "sunny", true), Fn((V _arrowThis154, int _argc147, V t_153, V _a150, V _a151, V _a152, V[] _rest148) => {
MC[] _mc157 = _mc;
{
double i_155 = 0;
i_155 = 0D;
while (true) {
if (!((i_155 < 2D))) break;
InvokeC(InvokeC(t_153, "to", ref _mc157[16], ((V)(110D)), Lit(ref _sh[14], _ln[14], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc157[17], ((V)(200D)), Lit(ref _sh[13], _ln[13], ((V)(0.4))), ((V)("io")));
i_155++;
}
}
InvokeC(InvokeC(t_153, "to", ref _mc157[18], ((V)(150D)), Lit(ref _sh[15], _ln[15], ((V)(0D)))), "fx", ref _mc157[19], ((V)("lettuce")), ((V)("head")), ((V)(2D)));
return Call(bk_27, V.Undef, t_153);
return default;
}, 1, "toco", true), Fn((V _arrowThis165, int _argc158, V t_164, V _a161, V _a162, V _a163, V[] _rest159) => {
MC[] _mc166 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_164, "to", ref _mc166[20], ((V)(400D)), Lit(ref _sh[18], _ln[18], ((V)(0.8))), ((V)("io"))), "to", ref _mc166[21], ((V)(400D)), Lit(ref _sh[17], _ln[17], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc166[22], ((V)(300D)), Lit(ref _sh[16], _ln[16], ((V)(0D))), ((V)("io"))), "fx", ref _mc166[23], ((V)("sugar")), ((V)("head")), ((V)(3D)));
return Call(bk_27, V.Undef, t_164);
return default;
}, 1, "churro", true), Fn((V _arrowThis174, int _argc167, V t_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc175 = _mc;
InvokeC(Invoke(t_173, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[20], _ln[20], ((V)(0.6))), Lit(ref _sh[21], _ln[21], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc175[24], ((V)(150D)), Lit(ref _sh[19], _ln[19], ((V)(0D))));
return Call(bk_27, V.Undef, t_173);
return default;
}, 1, "khinki", true), Fn((V _arrowThis183, int _argc176, V t_182, V _a179, V _a180, V _a181, V[] _rest177) => {
return Call(sp_26, V.Undef, t_182, Lit(ref _sh[22], _ln[22], ((V)(0.9)), ((V)(1D)), ((V)(0.5))), ((V)(900D)), ((V)(600D)));
}, 1, "maki", true), Fn((V _arrowThis191, int _argc184, V t_190, V _a187, V _a188, V _a189, V[] _rest185) => {
MC[] _mc192 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_190, "to", ref _mc192[25], ((V)(300D)), Lit(ref _sh[24], _ln[24], ((V)(1D)), ((V)((-0.3))), ((V)(0.5)))), "wait", ref _mc192[26], ((V)(300D))), "to", ref _mc192[27], ((V)(250D)), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc192[28], ((V)("steam")), ((V)("head")));
return Call(bk_27, V.Undef, t_190);
return default;
}, 1, "noodle", true), Fn((V _arrowThis200, int _argc193, V t_199, V _a196, V _a197, V _a198, V[] _rest194) => {
return Call(sp_26, V.Undef, t_199, Lit(ref _sh[25], _ln[25], ((V)(1D)), ((V)(1D)), ((V)(0.6))), ((V)(1000D)), ((V)(700D)));
}, 1, "flossie", true));
SLEEPY_32 = Lit(ref _sh[37], _ln[37], Fn((V _arrowThis208, int _argc201, V t_207, V _a204, V _a205, V _a206, V[] _rest202) => {
return Call(sp_26, V.Undef, t_207, Lit(ref _sh[27], _ln[27], ((V)((-0.5))), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "frankie", true), Fn((V _arrowThis216, int _argc209, V t_215, V _a212, V _a213, V _a214, V[] _rest210) => {
return Call(sp_26, V.Undef, t_215, Lit(ref _sh[28], _ln[28], ((V)(0.5)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
}, 1, "corny", true), Fn((V _arrowThis224, int _argc217, V t_223, V _a220, V _a221, V _a222, V[] _rest218) => {
return Call(sp_26, V.Undef, t_223, Lit(ref _sh[29], _ln[29], ((V)(1D)), ((V)(1D))), ((V)(2000D)), ((V)(1800D)));
}, 1, "peppi", true), Fn((V _arrowThis232, int _argc225, V t_231, V _a228, V _a229, V _a230, V[] _rest226) => {
return Call(sp_26, V.Undef, t_231, Lit(ref _sh[30], _ln[30], ((V)(0.5)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
}, 1, "nori", true), Fn((V _arrowThis240, int _argc233, V t_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return Call(sp_26, V.Undef, t_239, Lit(ref _sh[31], _ln[31], ((V)(0.3)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "sunny", true), Fn((V _arrowThis248, int _argc241, V t_247, V _a244, V _a245, V _a246, V[] _rest242) => {
return Call(sp_26, V.Undef, t_247, Lit(ref _sh[32], _ln[32], ((V)(0.6)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
}, 1, "toco", true), Fn((V _arrowThis256, int _argc249, V t_255, V _a252, V _a253, V _a254, V[] _rest250) => {
return Call(sp_26, V.Undef, t_255, Lit(ref _sh[33], _ln[33], ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1400D)));
}, 1, "churro", true), Fn((V _arrowThis264, int _argc257, V t_263, V _a260, V _a261, V _a262, V[] _rest258) => {
return Call(sp_26, V.Undef, t_263, Lit(ref _sh[34], _ln[34], ((V)(0.6)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
}, 1, "khinki", true), Fn((V _arrowThis272, int _argc265, V t_271, V _a268, V _a269, V _a270, V[] _rest266) => {
return Call(sp_26, V.Undef, t_271, Lit(ref _sh[35], _ln[35], ((V)(0.4)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "maki", true), Fn((V _arrowThis280, int _argc273, V t_279, V _a276, V _a277, V _a278, V[] _rest274) => {
MC[] _mc281 = _mc;
InvokeC(InvokeC(InvokeC(t_279, "fx", ref _mc281[29], ((V)("steam")), ((V)("head"))), "wait", ref _mc281[30], ((V)(800D))), "fx", ref _mc281[31], ((V)("steam")), ((V)("head")));
return t_279;
return default;
}, 1, "noodle", true), Fn((V _arrowThis289, int _argc282, V t_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return Call(sp_26, V.Undef, t_288, Lit(ref _sh[36], _ln[36], ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "flossie", true));
Call(mk_30, V.Undef, ((V)("frankie")), hop_28, Lit(ref _sh[41], _ln[41], Arr(((V)("look")), GetC(SIG_31, "frankie", ref _ic290[12]), Fn((V _arrowThis298, int _argc291, V t_297, V _a294, V _a295, V _a296, V[] _rest292) => {
MC[] _mc299 = _mc;
InvokeC(Invoke(t_297, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[39], _ln[39], ((V)(0.4))), Lit(ref _sh[40], _ln[40], ((V)((-0.4)))), ((V)("s"))), "to", ref _mc299[32], ((V)(200D)), Lit(ref _sh[38], _ln[38], ((V)(0D))));
Call(bk_27, V.Undef, t_297);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), GetC(SLEEPY_32, "frankie", ref _ic290[13]), ((V)("doze")), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("corny")), hop_28, Lit(ref _sh[42], _ln[42], Arr(((V)("look")), GetC(SIG_31, "corny", ref _ic290[14]), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "corny", ref _ic290[15]), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("peppi")), hop_28, Lit(ref _sh[43], _ln[43], Arr(((V)("look")), GetC(SIG_31, "peppi", ref _ic290[16]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), GetC(SLEEPY_32, "peppi", ref _ic290[17]), ((V)("doze")), ((V)("stretch")))));
Call(mk_30, V.Undef, ((V)("nori")), hop_28, Lit(ref _sh[44], _ln[44], Arr(((V)("look")), GetC(SIG_31, "nori", ref _ic290[18]), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "nori", ref _ic290[19]), ((V)("stretch")))));
Call(mk_30, V.Undef, ((V)("sunny")), hop_28, Lit(ref _sh[45], _ln[45], Arr(((V)("look")), GetC(SIG_31, "sunny", ref _ic290[20]), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "sunny", ref _ic290[21]), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("toco")), hop_28, Lit(ref _sh[46], _ln[46], Arr(((V)("look")), GetC(SIG_31, "toco", ref _ic290[22]), ((V)("kick")), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "toco", ref _ic290[23]), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("churro")), hop_28, Lit(ref _sh[47], _ln[47], Arr(((V)("look")), GetC(SIG_31, "churro", ref _ic290[24]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("stretch")), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("khinki")), hop_28, Lit(ref _sh[48], _ln[48], Arr(((V)("look")), GetC(SIG_31, "khinki", ref _ic290[25]), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "khinki", ref _ic290[26]), ((V)("belly")))));
Call(mk_30, V.Undef, ((V)("maki")), hop_28, Lit(ref _sh[49], _ln[49], Arr(((V)("look")), GetC(SIG_31, "maki", ref _ic290[27]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_30, V.Undef, ((V)("noodle")), hop_28, Lit(ref _sh[50], _ln[50], Arr(((V)("look")), GetC(SIG_31, "noodle", ref _ic290[28]), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), GetC(SLEEPY_32, "noodle", ref _ic290[29]), ((V)("doze")), ((V)("stretch")))));
Call(mk_30, V.Undef, ((V)("flossie")), Lit(ref _sh[51], _ln[51], ((V)("float")), ((V)("float"))), Lit(ref _sh[54], _ln[54], Arr(((V)("look")), GetC(SIG_31, "flossie", ref _ic290[30]), Fn((V _arrowThis307, int _argc300, V t_306, V _a303, V _a304, V _a305, V[] _rest301) => {
MC[] _mc308 = _mc;
InvokeC(InvokeC(t_306, "to", ref _mc308[33], ((V)(1400D)), Lit(ref _sh[53], _ln[53], ((V)(1D))), ((V)("io"))), "to", ref _mc308[34], ((V)(1D)), Lit(ref _sh[52], _ln[52], ((V)(0D))), ((V)("l")));
Call(bk_27, V.Undef, t_306);
return default;
}, 1, "", true), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_32, "flossie", ref _ic290[31]), ((V)("stretch")))));
DR_33 = Lit(ref _sh[55], _ln[55], ((V)("ketchup")), ((V)("star")), ((V)("cheese")), ((V)("fish")), ((V)("sun")), ((V)("cheese")), ((V)("cookie")), ((V)("cup")), ((V)("fish")), ((V)("cup")), ((V)("cloud")));
WK_34 = Lit(ref _sh[67], _ln[67], Lit(ref _sh[56], _ln[56], ((V)(0.6))), Lit(ref _sh[57], _ln[57], ((V)(0.8))), Lit(ref _sh[58], _ln[58], ((V)((-0.6)))), Lit(ref _sh[59], _ln[59], ((V)(0.8))), Lit(ref _sh[60], _ln[60], ((V)(0.6))), Lit(ref _sh[61], _ln[61], ((V)(0.8))), Lit(ref _sh[62], _ln[62], ((V)(0.8))), Lit(ref _sh[63], _ln[63], ((V)(0.6))), Lit(ref _sh[64], _ln[64], ((V)(0.8))), Lit(ref _sh[65], _ln[65], ((V)(0.8))), Lit(ref _sh[66], _ln[66], ((V)(1D))));
InvokeC(K_8, "forEach", ref _mc317[35], Fn((V _arrowThis316, int _argc309, V k_315, V _a312, V _a313, V _a314, V[] _rest310) => {
return Call(bedBuild_19, V.Undef, k_315, Lit(ref _sh[68], _ln[68], GetK(DR_33, k_315), GetK(WK_34, k_315), GetK(SLEEPY_32, k_315)));
}, 1, "", true));
SW_35 = Lit(ref _sh[69], _ln[69], ((V)("bob")), ((V)("bob")), ((V)("float")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("float")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("float")));
InvokeC(K_8, "forEach", ref _mc317[36], Fn((V _arrowThis325, int _argc318, V k_324, V _a321, V _a322, V _a323, V[] _rest319) => {
return Call(waterBuild_20, V.Undef, k_324, Lit(ref _sh[71], _ln[71], GetK(SW_35, k_324), Lit(ref _sh[70], _ln[70], GetK(WK_34, k_324), NewObj(0).V, GetK(WK_34, k_324)), GetK(SIG_31, k_324)));
}, 1, "", true));
SN_36 = Lit(ref _sh[72], _ln[72], ((V)("ketchup")), ((V)("candy")), ((V)("cheese")), ((V)("fish")), ((V)("cookie")), ((V)("cheese")), ((V)("cookie")), ((V)("cup")), ((V)("fish")), ((V)("cup")), ((V)("candy")));
CHEER_37 = Lit(ref _sh[95], _ln[95], Lit(ref _sh[74], _ln[74], Lit(ref _sh[73], _ln[73], ((V)(0.6))), Arr(((V)("mustard")), ((V)("head")))), Lit(ref _sh[76], _ln[76], Lit(ref _sh[75], _ln[75], ((V)(1D))), Arr(((V)("popk")), ((V)("head")))), Lit(ref _sh[78], _ln[78], Lit(ref _sh[77], _ln[77], ((V)(0.6)))), Lit(ref _sh[80], _ln[80], Lit(ref _sh[79], _ln[79], ((V)(1D)))), Lit(ref _sh[82], _ln[82], Lit(ref _sh[81], _ln[81], ((V)(0.8)))), Lit(ref _sh[84], _ln[84], Lit(ref _sh[83], _ln[83], ((V)(0.8))), Arr(((V)("lettuce")), ((V)("head")))), Lit(ref _sh[86], _ln[86], Lit(ref _sh[85], _ln[85], ((V)(0.8))), Arr(((V)("sugar")), ((V)("head")))), Lit(ref _sh[88], _ln[88], Lit(ref _sh[87], _ln[87], ((V)(0.6)))), Lit(ref _sh[90], _ln[90], Lit(ref _sh[89], _ln[89], ((V)(1D)))), Lit(ref _sh[92], _ln[92], Lit(ref _sh[91], _ln[91], ((V)(0.8))), Arr(((V)("steam")), ((V)("head")))), Lit(ref _sh[94], _ln[94], Lit(ref _sh[93], _ln[93], ((V)(1D))), Arr(((V)("floss")), ((V)("head")))));
InvokeC(K_8, "forEach", ref _mc317[37], Fn((V _arrowThis333, int _argc326, V k_332, V _a329, V _a330, V _a331, V[] _rest327) => {
return Call(playBuild_21, V.Undef, k_332, Call(o_25, V.Undef, GetK(CHEER_37, k_332), Lit(ref _sh[97], _ln[97], GetK(SN_36, k_332), GetK(SIG_31, k_332), Lit(ref _sh[96], _ln[96], ((V)(42D)), ((V)(42D)), ((V)((-7D))), ((V)((-7D))), ((V)(1D)), ((V)((-1D)))))));
}, 1, "", true));
FC_38 = Lit(ref _sh[98], _ln[98], ((V)("boot")), ((V)("star")), ((V)("cheese")), ((V)("fish")), ((V)("shell")), ((V)("leaf")), ((V)("cookie")), ((V)("cup")), ((V)("fish")), ((V)("cup")), ((V)("cloud")));
TBC_39 = Arr(((V)("#5fb8e8")), ((V)("#7cc35a")), ((V)("#ff8fa8")), ((V)("#ffcc3a")), ((V)("#b98ae8")), ((V)("#ff8a4a")));
InvokeC(K_8, "forEach", ref _mc317[38], Fn((V _arrowThis342, int _argc334, V k_340, V i_341, V _a338, V _a339, V[] _rest335) => {
return Call(bBuild_22, V.Undef, k_340, Call(o_25, V.Undef, GetK(CHEER_37, k_340), Lit(ref _sh[99], _ln[99], GetK(FC_38, k_340), Call(o_25, V.Undef, GetK(WK_34, k_340)), GetIdx(TBC_39, (ToNum(i_341) % ToNum(GetLen(TBC_39)))), GetK(SN_36, k_340))));
}, 2, "", true));
if (Truthy(GetC(H_17, "cBuild", ref _ic290[32]))) {
InvokeC(K_8, "forEach", ref _mc317[40], Fn((V _arrowThis350, int _argc343, V k_349, V _a346, V _a347, V _a348, V[] _rest344) => {
MC[] _mc351 = _mc;
return InvokeC(H_17, "cBuild", ref _mc351[39], k_349, Lit(ref _sh[100], _ln[100], ((V)(((((SEqS(k_349, "maki") || SEqS(k_349, "corny")) || SEqS(k_349, "noodle")) || SEqS(k_349, "sunny")) ? "body" : "foot"))), ((V)("#ffb84a")), ((V)("#ffb84a")), ((V)((SEqS(k_349, "flossie") ? "#ff8fc8" : "#3b3b4a")))));
}, 1, "", true));
}
SetC(GV("window", ref _ic290[35]), "HouseWalkRUN", Object_assign((GetC(GV("window", ref _ic290[33]), "HouseWalkRUN", ref _ic290[34]) is var _t352 && Truthy(_t352) ? _t352 : NewObj(0).V), Lit(ref _sh[105], _ln[105], Lit(ref _sh[101], _ln[101], ((V)(0.4))), Lit(ref _sh[102], _ln[102], ((V)(0.3))), Lit(ref _sh[103], _ln[103], ((V)(0.4))), Lit(ref _sh[104], _ln[104], ((V)(0.4))))), ref _ic290[36]);
return default;
}, 1, "", false));
walks_9 = Fn((V _arrowThis363, int _argc356, V W_362, V _a359, V _a360, V _a361, V[] _rest357) => {
IC[] _ic375 = _ic;
V d_364 = default;
d_364 = Fn((V _arrowThis373, int _argc365, V k_371, V P_372, V _a369, V _a370, V[] _rest366) => {
MC[] _mc374 = _mc;
return InvokeC(W_362, "def", ref _mc374[42], k_371, P_372);
}, 2, "", true);
Call(d_364, V.Undef, ((V)("frankie")), Lit(ref _sh[107], _ln[107], ((V)("shuffle")), ((V)(0.9)), Lit(ref _sh[106], _ln[106], Arr(((V)(0.25)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_364, V.Undef, ((V)("corny")), Lit(ref _sh[109], _ln[109], ((V)("bounce")), ((V)(0.9)), Lit(ref _sh[108], _ln[108], Arr(((V)(0.35)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_364, V.Undef, ((V)("peppi")), Lit(ref _sh[111], _ln[111], ((V)("waddle")), ((V)(0.8)), Lit(ref _sh[110], _ln[110], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_364, V.Undef, ((V)("nori")), Lit(ref _sh[112], _ln[112], ((V)("shuffle")), ((V)(0.8))));
Call(d_364, V.Undef, ((V)("sunny")), Lit(ref _sh[113], _ln[113], ((V)("eggroll")), ((V)(0.8))));
Call(d_364, V.Undef, ((V)("toco")), Lit(ref _sh[115], _ln[115], ((V)("bounce")), ((V)(0.9)), Lit(ref _sh[114], _ln[114], Arr(((V)(0.35)), ((V)(2D)), ((V)(0D)), ((V)(0D))))));
Call(d_364, V.Undef, ((V)("churro")), Lit(ref _sh[117], _ln[117], ((V)("prance")), ((V)(0.9)), Lit(ref _sh[116], _ln[116], Arr(((V)(0.3)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_364, V.Undef, ((V)("khinki")), Lit(ref _sh[119], _ln[119], ((V)("waddle")), ((V)(0.85)), Lit(ref _sh[118], _ln[118], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_364, V.Undef, ((V)("maki")), Lit(ref _sh[121], _ln[121], ((V)("shuffle")), ((V)(0.85)), Lit(ref _sh[120], _ln[120], Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_364, V.Undef, ((V)("noodle")), Lit(ref _sh[123], _ln[123], ((V)("bounce")), ((V)(0.8)), Lit(ref _sh[122], _ln[122], Arr(((V)(0.3)), ((V)(2D)), ((V)(0D)), ((V)(1D)))), Arr(((V)("steam")), ((V)(1100D)))));
Call(d_364, V.Undef, ((V)("flossie")), Lit(ref _sh[124], _ln[124], ((V)("float")), ((V)(0.9))));
SetC(GetC(W_362, "G", ref _ic375[46]), "eggroll", (GetC(GetC(W_362, "G", ref _ic375[41]), "eggroll", ref _ic375[42]) is var _t387 && Truthy(_t387) ? _t387 : NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(0D))).Put("f", Fn((V _self376, int _argc377, V p_383, V A_384, V o_385, V _a382, V[] _rest378) => {
IC[] _ic386 = _ic;
if (_self376.IsNullish) _self376 = GlobalV;
SetC(o_385, "armL", ((V)((24D + ((7D * ToNum(A_384)) * FdLibm.Sin(ToNum(p_383)))))), ref _ic386[43]);
SetC(o_385, "armR", ((V)((24D - ((7D * ToNum(A_384)) * FdLibm.Sin(ToNum(p_383)))))), ref _ic386[44]);
SetC(o_385, "sq", ((V)(((0.02 * ToNum(A_384)) * FdLibm.Sin((2D * ToNum(p_383)))))), ref _ic386[45]);
return default;
}, 3, "f", false)).V), ref _ic375[47]);
if (!(Truthy(GetC(W_362, "__snRoll", ref _ic375[48])))) {
V st0_388 = default;
SetC(W_362, "__snRoll", ((V)(1D)), ref _ic375[49]);
st0_388 = GetC(W_362, "step", ref _ic375[50]);
SetC(W_362, "step", Fn((V _self389, int _argc390, V key_396, V st_397, V E_398, V w_399, V[] _rest391) => {
MC[] _mc407 = _mc;
IC[] _ic410 = _ic;
V r_404 = default;
double dir_405 = 0;
V mv_406 = default;
V dt_400 = default;
V spd_401 = default;
V spin_402 = default;
if (_self389.IsNullish) _self389 = GlobalV;
dt_400 = (_argc390 > 4 ? _rest391[0] : V.Undef);
spd_401 = (_argc390 > 5 ? _rest391[1] : V.Undef);
spin_402 = (_argc390 > 6 ? _rest391[2] : V.Undef);
V _arguments403 = Arguments(_argc390, key_396, st_397, E_398, w_399, _rest391);
r_404 = InvokeC(st0_388, "apply", ref _mc407[43], _self389, _arguments403);
if (!SEqS(key_396, "sunny")) {
return r_404;
}
dir_405 = FdLibm.Sin(((ToNum((spin_402 is var _t408 && Truthy(_t408) ? _t408 : ((V)(0D)))) * System.Math.PI) / 180D));
mv_406 = ((GtN((spd_401 is var _t409 && Truthy(_t409) ? _t409 : ((V)(0D))), 0D) && GtN(w_399, 0.3)) ? V.True : V.False);
SetC(st_397, "ra", (GetC(st_397, "ra", ref _ic410[51]) is var _t411 && Truthy(_t411) ? _t411 : ((V)(0D))), ref _ic410[52]);
SetC(st_397, "rv", (GetC(st_397, "rv", ref _ic410[53]) is var _t412 && Truthy(_t412) ? _t412 : ((V)(0D))), ref _ic410[54]);
if (Truthy(mv_406)) {
double tv_413 = 0;
tv_413 = (((300D * ToNum(spd_401)) * (Truthy(GetC(st_397, "run", ref _ic410[55])) ? 1.6 : 1D)) * ((System.Math.Abs(dir_405) < 0.3) ? ((dir_405 < 0D) ? (-0.3) : 0.3) : dir_405));
OpSetC(st_397, "rv", 0, ((V)(((tv_413 - ToNum(GetC(st_397, "rv", ref _ic410[56]))) * Min(1D, (ToNum(dt_400) * 6D))))), ref _ic410[57]);
OpSetC(st_397, "ra", 0, ((V)((ToNum(GetC(st_397, "rv", ref _ic410[58])) * ToNum(dt_400)))), ref _ic410[59]);
} else {
double tg_414 = 0;
tg_414 = (Round((ToNum(GetC(st_397, "ra", ref _ic410[60])) / 360D)) * 360D);
OpSetC(st_397, "rv", 0, ((V)(((((tg_414 - ToNum(GetC(st_397, "ra", ref _ic410[61]))) * 60D) - (ToNum(GetC(st_397, "rv", ref _ic410[62])) * 7D)) * Min(ToNum(dt_400), 0.05)))), ref _ic410[63]);
OpSetC(st_397, "ra", 0, ((V)((ToNum(GetC(st_397, "rv", ref _ic410[64])) * Min(ToNum(dt_400), 0.05)))), ref _ic410[65]);
if (((System.Math.Abs((tg_414 - ToNum(GetC(st_397, "ra", ref _ic410[66])))) < 0.3) && (System.Math.Abs(ToNum(GetC(st_397, "rv", ref _ic410[67]))) < 2D))) {
SetC(st_397, "ra", ((V)(0D)), ref _ic410[68]);
SetC(st_397, "rv", ((V)(0D)), ref _ic410[69]);
}
}
SetC(E_398, "rl", ((V)((ToNum(Add((GetC(E_398, "rl", ref _ic410[70]) is var _t415 && Truthy(_t415) ? _t415 : ((V)(0D))), ((V)((((ToNum(GetC(st_397, "ra", ref _ic410[71])) % 360D) + 540D) % 360D))))) - 180D))), ref _ic410[72]);
return r_404;
return default;
}, 7, "", false), ref _ic375[73]);
}
return default;
}, 1, "", true);
if (Truthy(GetC(GV("window", ref _ic353[74]), "HouseWalk", ref _ic353[75]))) {
Call(walks_9, V.Undef, GetC(GV("window", ref _ic353[76]), "HouseWalk", ref _ic353[77]));
} else {
PushC(SetC(GV("window", ref _ic353[80]), "HouseWalkC", (GetC(GV("window", ref _ic353[78]), "HouseWalkC", ref _ic353[79]) is var _t416 && Truthy(_t416) ? _t416 : Arr()), ref _ic353[81]), ref _mc355[44], walks_9);
}
PushC(SetC(GV("window", ref _ic353[88]), "HouseIdleC", (GetC(GV("window", ref _ic353[86]), "HouseIdleC", ref _ic353[87]) is var _t576 && Truthy(_t576) ? _t576 : Arr()), ref _ic353[89]), ref _mc355[77], Fn((V _self417, int _argc418, V W_424, V _a421, V _a422, V _a423, V[] _rest419) => {
IC[] _ic430 = _ic;
V hand_425 = default;
V o_426 = default;
V sp_427 = default;
V d_428 = default;
if (_self417.IsNullish) _self417 = GlobalV;
{ V _t429 = GetC(GetC(GV("window", ref _ic430[82]), "RiveRig", ref _ic430[83]), "HOUSE", ref _ic430[84]);
if (_t429.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t429));
{ V _t431 = Get(_t429, "hand");
hand_425 = _t431; }
{ V _t432 = Get(_t429, "o");
o_426 = _t432; } }
sp_427 = GetC(W_424, "sp", ref _ic430[85]);
d_428 = Fn((V _arrowThis441, int _argc433, V k_439, V L_440, V _a437, V _a438, V[] _rest434) => {
MC[] _mc442 = _mc;
return InvokeC(W_424, "build", ref _mc442[45], k_439, L_440);
}, 2, "", true);
Call(d_428, V.Undef, ((V)("frankie")), Arr(Fn((V _arrowThis450, int _argc443, V t_449, V _a446, V _a447, V _a448, V[] _rest444) => {
MC[] _mc451 = _mc;
Call(sp_427, V.Undef, t_449, Lit(ref _sh[125], _ln[125], ((V)((-0.7))), ((V)(0.04)), ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(900D)));
InvokeC(t_449, "fx", ref _mc451[46], ((V)("mustard")), ((V)("head")));
return default;
}, 1, "", true), Fn((V _arrowThis459, int _argc452, V t_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc460 = _mc;
InvokeC(Invoke(t_458, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[127], _ln[127], ((V)(0.4))), Lit(ref _sh[128], _ln[128], ((V)((-0.4)))), ((V)("s"))), "to", ref _mc460[47], ((V)(200D)), Lit(ref _sh[126], _ln[126], ((V)(0D))));
return default;
}, 1, "", true), ((V)("clap"))));
Call(d_428, V.Undef, ((V)("corny")), Arr(Fn((V _arrowThis468, int _argc461, V t_467, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc469 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_467, "to", ref _mc469[48], ((V)(200D)), Lit(ref _sh[131], _ln[131], ((V)(1D)))), "wait", ref _mc469[49], ((V)(300D))), "to", ref _mc469[50], ((V)(120D)), Lit(ref _sh[130], _ln[130], ((V)(1D))), ((V)("o"))), "fx", ref _mc469[51], ((V)("popk")), ((V)("head")), ((V)(3D))), "to", ref _mc469[52], ((V)(380D)), Lit(ref _sh[129], _ln[129], ((V)(0D)), ((V)(0D))), ((V)("i")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("giggle"))));
Call(d_428, V.Undef, ((V)("peppi")), Arr(Fn((V _arrowThis477, int _argc470, V t_476, V _a473, V _a474, V _a475, V[] _rest471) => {
return Call(sp_427, V.Undef, t_476, Lit(ref _sh[132], _ln[132], ((V)(0.8)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), Fn((V _arrowThis485, int _argc478, V t_484, V _a481, V _a482, V _a483, V[] _rest479) => {
MC[] _mc486 = _mc;
InvokeC(InvokeC(InvokeC(t_484, "to", ref _mc486[53], ((V)(300D)), Lit(ref _sh[134], _ln[134], ((V)(1D)), ((V)(2D))), ((V)("o"))), "to", ref _mc486[54], ((V)(260D)), Lit(ref _sh[133], _ln[133], ((V)(0D)), ((V)(0D))), ((V)("i"))), "fx", ref _mc486[55], ((V)("cheese")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true), ((V)("hum"))));
Call(d_428, V.Undef, ((V)("nori")), Arr(Fn((V _arrowThis494, int _argc487, V t_493, V _a490, V _a491, V _a492, V[] _rest488) => {
MC[] _mc495 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_493, "to", ref _mc495[56], ((V)(300D)), Lit(ref _sh[138], _ln[138], ((V)((-0.15))), ((V)(0.6)))), "wait", ref _mc495[57], ((V)(200D))), "to", ref _mc495[58], ((V)(300D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)))), "to", ref _mc495[59], ((V)(140D)), Lit(ref _sh[136], _ln[136], ((V)(1D))), ((V)("o"))), "to", ref _mc495[60], ((V)(300D)), Lit(ref _sh[135], _ln[135], ((V)(0D))), ((V)("i")));
return default;
}, 1, "", true), ((V)("bow")), ((V)("nod"))));
Call(d_428, V.Undef, ((V)("sunny")), Arr(Fn((V _arrowThis503, int _argc496, V t_502, V _a499, V _a500, V _a501, V[] _rest497) => {
return Call(sp_427, V.Undef, t_502, Lit(ref _sh[139], _ln[139], ((V)(0.7)), ((V)(0.8)), ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(700D)));
}, 1, "", true), Fn((V _arrowThis511, int _argc504, V t_510, V _a507, V _a508, V _a509, V[] _rest505) => {
MC[] _mc512 = _mc;
InvokeC(Invoke(t_510, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[141], _ln[141], ((V)(14D)), ((V)(3D))), Lit(ref _sh[142], _ln[142], ((V)((-14D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc512[61], ((V)(300D)), Lit(ref _sh[140], _ln[140], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("curtsy"))));
Call(d_428, V.Undef, ((V)("toco")), Arr(Fn((V _arrowThis520, int _argc513, V t_519, V _a516, V _a517, V _a518, V[] _rest514) => {
MC[] _mc523 = _mc;
{
double i_521 = 0;
i_521 = 0D;
while (true) {
if (!((i_521 < 2D))) break;
InvokeC(InvokeC(t_519, "to", ref _mc523[62], ((V)(110D)), Lit(ref _sh[144], _ln[144], ((V)((-0.5)))), ((V)("o"))), "to", ref _mc523[63], ((V)(200D)), Lit(ref _sh[143], _ln[143], ((V)(0.4))), ((V)("io")));
i_521++;
}
}
InvokeC(InvokeC(t_519, "to", ref _mc523[64], ((V)(150D)), Lit(ref _sh[145], _ln[145], ((V)(0D)))), "fx", ref _mc523[65], ((V)("lettuce")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true), ((V)("clap")), ((V)("wiggle"))));
Call(d_428, V.Undef, ((V)("churro")), Arr(Fn((V _arrowThis531, int _argc524, V t_530, V _a527, V _a528, V _a529, V[] _rest525) => {
MC[] _mc532 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_530, "to", ref _mc532[66], ((V)(400D)), Lit(ref _sh[148], _ln[148], ((V)(0.8))), ((V)("io"))), "to", ref _mc532[67], ((V)(400D)), Lit(ref _sh[147], _ln[147], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc532[68], ((V)(300D)), Lit(ref _sh[146], _ln[146], ((V)(0D))), ((V)("io"))), "fx", ref _mc532[69], ((V)("sugar")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("bow"))));
Call(d_428, V.Undef, ((V)("khinki")), Arr(Fn((V _arrowThis540, int _argc533, V t_539, V _a536, V _a537, V _a538, V[] _rest534) => {
MC[] _mc541 = _mc;
InvokeC(Invoke(t_539, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[150], _ln[150], ((V)(0.6))), Lit(ref _sh[151], _ln[151], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc541[70], ((V)(150D)), Lit(ref _sh[149], _ln[149], ((V)(0D))));
return default;
}, 1, "", true), ((V)("belly")), ((V)("nod"))));
Call(d_428, V.Undef, ((V)("maki")), Arr(Fn((V _arrowThis549, int _argc542, V t_548, V _a545, V _a546, V _a547, V[] _rest543) => {
return Call(sp_427, V.Undef, t_548, Lit(ref _sh[152], _ln[152], ((V)(0.9)), ((V)(1D)), ((V)(0.5))), ((V)(900D)), ((V)(600D)));
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("bow"))));
Call(d_428, V.Undef, ((V)("noodle")), Arr(Fn((V _arrowThis557, int _argc550, V t_556, V _a553, V _a554, V _a555, V[] _rest551) => {
MC[] _mc558 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_556, "to", ref _mc558[71], ((V)(300D)), Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)((-0.3))), ((V)(0.5)))), "wait", ref _mc558[72], ((V)(300D))), "to", ref _mc558[73], ((V)(250D)), Lit(ref _sh[153], _ln[153], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc558[74], ((V)("steam")), ((V)("head")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("hum"))));
Call(d_428, V.Undef, ((V)("flossie")), Arr(Fn((V _arrowThis566, int _argc559, V t_565, V _a562, V _a563, V _a564, V[] _rest560) => {
return Call(sp_427, V.Undef, t_565, Lit(ref _sh[155], _ln[155], ((V)(1D)), ((V)(1D)), ((V)(0.6))), ((V)(1000D)), ((V)(700D)));
}, 1, "", true), Fn((V _arrowThis574, int _argc567, V t_573, V _a570, V _a571, V _a572, V[] _rest568) => {
MC[] _mc575 = _mc;
InvokeC(InvokeC(t_573, "to", ref _mc575[75], ((V)(1400D)), Lit(ref _sh[157], _ln[157], ((V)(1D))), ((V)("io"))), "to", ref _mc575[76], ((V)(1D)), Lit(ref _sh[156], _ln[156], ((V)(0D))), ((V)("l")));
return default;
}, 1, "", true), ((V)("curtsy"))));
return default;
}, 1, "", false));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
