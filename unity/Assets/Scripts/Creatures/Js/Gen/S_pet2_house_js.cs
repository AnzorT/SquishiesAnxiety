// pet2-house.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet2_house_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(54);
_mc = NewMC(90);
_sh = new Shape[152];
_ln = new string[][] {
new string[] { "dn", "up" },
new string[] { "pose", "lpose" },
new string[] { "earL", "earR" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "open", "mw" },
new string[] { "open", "mw" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sq" },
new string[] { "mw", "pitch" },
new string[] { "mw", "pitch" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "tongue", "open", "hap" },
new string[] { "lift" },
new string[] { "lift" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "close" },
new string[] { "close" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "earL", "earR", "sq", "close" },
new string[] { "sq", "close", "pitch" },
new string[] { "earL", "earR", "close", "sq" },
new string[] { "sq", "close" },
new string[] { "sq", "close", "wag" },
new string[] { "sq", "close", "pitch" },
new string[] { "sq", "close", "tongue", "open" },
new string[] { "sq", "close", "bend" },
new string[] { "close", "sq", "wag" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "lpose", "f", "lf" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "earL", "earR" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "lift" },
new string[] { "earL", "earR" },
new string[] { "wag" },
new string[] { "tongue", "open" },
new string[] { "lift" },
new string[] { "wag" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "dr", "wk", "s" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "a", "b", "f" },
new string[] { "sw", "k", "s" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "earL", "earR" },
new string[] { "cheer" },
new string[] { "armL", "armR" },
new string[] { "cheer", "cheerFx" },
new string[] { "earL", "earR" },
new string[] { "cheer" },
new string[] { "earL", "earR" },
new string[] { "cheer", "cheerFx" },
new string[] { "wag" },
new string[] { "cheer" },
new string[] { "wag" },
new string[] { "cheer", "cheerFx" },
new string[] { "tongue", "wag" },
new string[] { "cheer" },
new string[] { "bend", "wag" },
new string[] { "cheer" },
new string[] { "wag" },
new string[] { "cheer" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "sn", "p" },
new string[] { "tilly", "pico", "clover", "chilla", "mimi", "puddles", "bean", "zippy", "mango" },
new string[] { "fc", "tk", "tb", "sn" },
new string[] { "ks", "pc", "hc", "mc", "fc2" },
new string[] { "earL", "earR" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "bend" },
new string[] { "tongue", "open" },
new string[] { "tilly", "pico", "clover", "zippy", "bean" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "hyaw", "pitch", "htilt", "armL" },
new string[] { "pitch", "open" },
new string[] { "pitch", "open" },
new string[] { "hyaw", "pitch", "htilt", "armL" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "pitch" },
new string[] { "pitch" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "tilt", "x", "lift", "spin", "sq", "sit", "close", "hap", "smile", "earL", "earR", "footL", "footR", "armL", "armR", "htilt", "hyaw", "bend", "twist", "lean", "wag", "dbs", "wsk" },
new string[] { "tilt", "x", "lift", "spin", "sq", "footL", "footR", "armL", "armR", "earL", "earR", "htilt", "hyaw", "bend", "twist", "wag" },
new string[] { "tilt", "x", "lift", "spin", "sq", "footL", "footR", "armL", "armR", "earL", "earR", "htilt", "hyaw", "bend", "twist", "wag" },
new string[] { "LIE", "A", "B" },
new string[] { "lift", "sq", "close", "hap", "smile" },
new string[] { "dbb" },
new string[] { "dbb" },
new string[] { "tilt", "lift", "x", "dbh" },
new string[] { "tilt", "lift", "x" },
new string[] { "tilt", "x", "lift", "spin", "sq", "sit", "earL", "earR", "close" },
new string[] { "dbh" },
new string[] { "tilt", "lift", "sq" },
new string[] { "tilt", "x", "lift", "spin", "sit", "sq", "close", "hap", "earL", "earR", "smile", "wsk" },
new string[] { "tilt", "x", "lift", "spin", "sit", "sq", "close", "footL", "footR", "armL", "armR", "htilt", "hyaw", "bend", "twist", "lean", "wag", "dbh", "dbs", "wsk" },
new string[] { "dbh" },
new string[] { "dbb", "lift", "sq" },
new string[] { "lift" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sq" },
new string[] { "htilt", "earL", "earR" },
new string[] { "htilt" },
new string[] { "htilt", "earL", "earR" },
new string[] { "lift", "tilt" },
new string[] { "lift", "x", "tilt" },
new string[] { "sq" },
new string[] { "x" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "tongue", "open", "pitch", "htilt", "winkR" },
new string[] { "tongue", "open", "pitch", "htilt", "winkR" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc314 = _mc;
IC[] _ic312 = _ic;
V K_8 = default;
V walks_9 = default;
if (_self1.IsNullish) _self1 = GlobalV;
K_8 = Arr(((V)("tilly")), ((V)("pico")), ((V)("clover")), ((V)("chilla")), ((V)("mimi")), ((V)("puddles")), ((V)("bean")), ((V)("zippy")), ((V)("mango")));
PushC(SetC(GV("window", ref _ic312[32]), "HouseCreatures", (GetC(GV("window", ref _ic312[30]), "HouseCreatures", ref _ic312[31]) is var _t313 && Truthy(_t313) ? _t313 : Arr()), ref _ic312[33]), ref _mc314[34], Fn((V _self10, int _argc11, V H_17, V _a14, V _a15, V _a16, V[] _rest12) => {
MC[] _mc276 = _mc;
IC[] _ic267 = _ic;
V build_18 = default;
V bedBuild_19 = default;
V waterBuild_20 = default;
V playBuild_21 = default;
V bBuild_22 = default;
V o_23 = default;
V sp_24 = default;
V bk_25 = default;
V B_26 = default;
V hop_27 = default;
V mk_28 = default;
V SIG_29 = default;
V SLEEPY_30 = default;
V AR_31 = default;
V WG_32 = default;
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
{ V _t46 = Get(_t40, "o");
o_23 = _t46; } }
sp_24 = Fn((V _arrowThis57, int _argc47, V t_53, V v_54, V d_55, V hold_56, V[] _rest48) => {
MC[] _mc68 = _mc;
V b_58 = default;
b_58 = NewObj(0).V;
InvokeC(Object_keys(v_54), "forEach", ref _mc68[0], Fn((V _arrowThis66, int _argc59, V k_65, V _a62, V _a63, V _a64, V[] _rest60) => {
IC[] _ic67 = _ic;
return SetK(b_58, k_65, (!GetK(GetC(t_53, "B", ref _ic67[1]), k_65).IsNullish ? GetK(GetC(t_53, "B", ref _ic67[0]), k_65) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_53, "to", ref _mc68[1], ((V)((ToNum((d_55 is var _t71 && Truthy(_t71) ? _t71 : ((V)(700D)))) * 0.4))), v_54, ((V)("o"))), "wait", ref _mc68[2], (hold_56 is var _t70 && Truthy(_t70) ? _t70 : ((V)(300D)))), "to", ref _mc68[3], ((V)((ToNum((d_55 is var _t69 && Truthy(_t69) ? _t69 : ((V)(700D)))) * 0.6))), b_58, ((V)("io")));
return t_53;
return default;
}, 4, "", true);
bk_25 = Fn((V _arrowThis80, int _argc72, V t_78, V d_79, V _a76, V _a77, V[] _rest73) => {
MC[] _mc82 = _mc;
return InvokeC(t_78, "back", ref _mc82[4], (d_79 is var _t81 && Truthy(_t81) ? _t81 : ((V)(420D))));
}, 2, "", true);
B_26 = Fn((V _arrowThis91, int _argc83, V t_89, V k_90, V _a87, V _a88, V[] _rest84) => {
IC[] _ic92 = _ic;
return (GetK(GetC(t_89, "B", ref _ic92[2]), k_90) is var _t93 && Truthy(_t93) ? _t93 : ((V)(0D)));
}, 2, "", true);
hop_27 = Lit(ref _sh[0], _ln[0], ((V)("hop")), ((V)("hop")));
mk_28 = Fn((V _arrowThis103, int _argc94, V key_100, V @base_101, V P_102, V _a99, V[] _rest95) => {
IC[] _ic104 = _ic;
return Call(build_18, V.Undef, key_100, Call(o_23, V.Undef, @base_101, P_102, Lit(ref _sh[1], _ln[1], Call(o_23, V.Undef, (GetC(@base_101, "pose", ref _ic104[3]) is var _t105 && Truthy(_t105) ? _t105 : NewObj(0).V), (GetC(P_102, "pose", ref _ic104[4]) is var _t106 && Truthy(_t106) ? _t106 : NewObj(0).V)), Call(o_23, V.Undef, (GetC(@base_101, "lpose", ref _ic104[5]) is var _t107 && Truthy(_t107) ? _t107 : NewObj(0).V), (GetC(P_102, "lpose", ref _ic104[6]) is var _t108 && Truthy(_t108) ? _t108 : NewObj(0).V)))));
}, 3, "", true);
SIG_29 = Lit(ref _sh[28], _ln[28], Fn((V _arrowThis116, int _argc109, V t_115, V _a112, V _a113, V _a114, V[] _rest110) => {
MC[] _mc117 = _mc;
InvokeC(t_115, "to", ref _mc117[5], ((V)(160D)), Lit(ref _sh[2], _ln[2], ((V)((-24D))), ((V)((-24D)))), ((V)("o")));
{
double i_118 = 0;
i_118 = 0D;
while (true) {
if (!((i_118 < 3D))) break;
InvokeC(InvokeC(t_115, "to", ref _mc117[6], ((V)(110D)), Lit(ref _sh[4], _ln[4], ((V)((ToNum(Call(B_26, V.Undef, t_115, ((V)("pitch")))) - 0.15)))), ((V)("o"))), "to", ref _mc117[7], ((V)(160D)), Lit(ref _sh[3], _ln[3], Call(B_26, V.Undef, t_115, ((V)("pitch")))), ((V)("io")));
i_118++;
}
}
InvokeC(t_115, "fx", ref _mc117[8], ((V)("note")), ((V)("head")));
return Call(bk_25, V.Undef, t_115);
return default;
}, 1, "tilly", true), Fn((V _arrowThis127, int _argc120, V t_126, V _a123, V _a124, V _a125, V[] _rest121) => {
MC[] _mc128 = _mc;
InvokeC(Invoke(t_126, "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[5], _ln[5], ((V)(0.4)), ((V)(0.6))), Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)(1D))), ((V)("o"))), "fx", ref _mc128[9], ((V)("note")), ((V)("head")));
return Call(bk_25, V.Undef, t_126);
return default;
}, 1, "pico", true), Fn((V _arrowThis136, int _argc129, V t_135, V _a132, V _a133, V _a134, V[] _rest130) => {
MC[] _mc137 = _mc;
InvokeC(InvokeC(Invoke(t_135, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[9], _ln[9], ((V)(0.7))), Lit(ref _sh[10], _ln[10], ((V)(1D))), ((V)("o"))), "to", ref _mc137[10], ((V)(300D)), Lit(ref _sh[8], _ln[8], ((V)(16D)), ((V)(16D))), ((V)("io"))), "to", ref _mc137[11], ((V)(300D)), Lit(ref _sh[7], _ln[7], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(bk_25, V.Undef, t_135);
return default;
}, 1, "clover", true), Fn((V _arrowThis145, int _argc138, V t_144, V _a141, V _a142, V _a143, V[] _rest139) => {
MC[] _mc146 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_144, "to", ref _mc146[12], ((V)(160D)), Lit(ref _sh[13], _ln[13], Add(Call(B_26, V.Undef, t_144, ((V)("sq"))), ((V)(0.08)))), ((V)("io"))), "to", ref _mc146[13], ((V)(200D)), Lit(ref _sh[12], _ln[12], Add(Call(B_26, V.Undef, t_144, ((V)("lift"))), ((V)(4D))), ((V)((ToNum(Call(B_26, V.Undef, t_144, ((V)("sq")))) - 0.06)))), ((V)("o"))), "to", ref _mc146[14], ((V)(220D)), Lit(ref _sh[11], _ln[11], Call(B_26, V.Undef, t_144, ((V)("lift"))), Call(B_26, V.Undef, t_144, ((V)("sq")))), ((V)("i"))), "fx", ref _mc146[15], ((V)("poof")), ((V)("body")), ((V)(2D)));
return Call(bk_25, V.Undef, t_144);
return default;
}, 1, "chilla", true), Fn((V _arrowThis154, int _argc147, V t_153, V _a150, V _a151, V _a152, V[] _rest148) => {
MC[] _mc155 = _mc;
InvokeC(Invoke(t_153, "osc", ((V)(800D)), ((V)(5D)), Lit(ref _sh[14], _ln[14], ((V)(0.7)), Add(Call(B_26, V.Undef, t_153, ((V)("pitch"))), ((V)(0.05)))), Lit(ref _sh[15], _ln[15], ((V)(1D)), Call(B_26, V.Undef, t_153, ((V)("pitch")))), ((V)("o"))), "fx", ref _mc155[16], ((V)("note")), ((V)("head")));
return Call(bk_25, V.Undef, t_153);
return default;
}, 1, "mimi", true), Fn((V _arrowThis163, int _argc156, V t_162, V _a159, V _a160, V _a161, V[] _rest157) => {
MC[] _mc164 = _mc;
InvokeC(InvokeC(Invoke(t_162, "osc", ((V)(800D)), ((V)(6D)), Lit(ref _sh[17], _ln[17], ((V)(30D))), Lit(ref _sh[18], _ln[18], ((V)((-30D)))), ((V)("io"))), "to", ref _mc164[17], ((V)(120D)), Lit(ref _sh[16], _ln[16], ((V)(0D)))), "fx", ref _mc164[18], ((V)("note")), ((V)("head")));
return Call(bk_25, V.Undef, t_162);
return default;
}, 1, "puddles", true), Fn((V _arrowThis172, int _argc165, V t_171, V _a168, V _a169, V _a170, V[] _rest166) => {
MC[] _mc173 = _mc;
Invoke(InvokeC(t_171, "to", ref _mc173[19], ((V)(200D)), Lit(ref _sh[21], _ln[21], ((V)(0.7)), ((V)(0.25)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[19], _ln[19], ((V)(40D))), Lit(ref _sh[20], _ln[20], ((V)((-40D)))), ((V)("io")));
return Call(bk_25, V.Undef, t_171);
return default;
}, 1, "bean", true), Fn((V _arrowThis181, int _argc174, V t_180, V _a177, V _a178, V _a179, V[] _rest175) => {
MC[] _mc184 = _mc;
{
double i_182 = 0;
i_182 = 0D;
while (true) {
if (!((i_182 < 3D))) break;
InvokeC(InvokeC(t_180, "to", ref _mc184[20], ((V)(80D)), Lit(ref _sh[23], _ln[23], Add(Call(B_26, V.Undef, t_180, ((V)("lift"))), ((V)(1.6)))), ((V)("o"))), "to", ref _mc184[21], ((V)(90D)), Lit(ref _sh[22], _ln[22], Call(B_26, V.Undef, t_180, ((V)("lift")))), ((V)("i")));
i_182++;
}
}
InvokeC(t_180, "fx", ref _mc184[22], ((V)("note")), ((V)("head")));
return Call(bk_25, V.Undef, t_180);
return default;
}, 1, "zippy", true), Fn((V _arrowThis192, int _argc185, V t_191, V _a188, V _a189, V _a190, V[] _rest186) => {
MC[] _mc193 = _mc;
Invoke(InvokeC(InvokeC(InvokeC(t_191, "to", ref _mc193[23], ((V)(380D)), Lit(ref _sh[27], _ln[27], ((V)(1D))), ((V)("io"))), "wait", ref _mc193[24], ((V)(300D))), "to", ref _mc193[25], ((V)(400D)), Lit(ref _sh[26], _ln[26], ((V)(0D))), ((V)("io"))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[24], _ln[24], ((V)(26D))), Lit(ref _sh[25], _ln[25], ((V)((-26D)))), ((V)("io")));
return Call(bk_25, V.Undef, t_191);
return default;
}, 1, "mango", true));
SLEEPY_30 = Lit(ref _sh[38], _ln[38], Fn((V _arrowThis201, int _argc194, V t_200, V _a197, V _a198, V _a199, V[] _rest195) => {
return Call(sp_24, V.Undef, t_200, Lit(ref _sh[29], _ln[29], ((V)(22D)), ((V)(22D)), Add(Call(B_26, V.Undef, t_200, ((V)("sq"))), ((V)(0.08))), ((V)(1D))), ((V)(1600D)), ((V)(1500D)));
}, 1, "tilly", true), Fn((V _arrowThis209, int _argc202, V t_208, V _a205, V _a206, V _a207, V[] _rest203) => {
return Call(sp_24, V.Undef, t_208, Lit(ref _sh[30], _ln[30], Add(Call(B_26, V.Undef, t_208, ((V)("sq"))), ((V)(0.1))), ((V)(1D)), ((V)((ToNum(Call(B_26, V.Undef, t_208, ((V)("pitch")))) - 0.1)))), ((V)(1500D)), ((V)(1400D)));
}, 1, "pico", true), Fn((V _arrowThis217, int _argc210, V t_216, V _a213, V _a214, V _a215, V[] _rest211) => {
return Call(sp_24, V.Undef, t_216, Lit(ref _sh[31], _ln[31], ((V)((-6D))), ((V)((-6D))), ((V)(1D)), Add(Call(B_26, V.Undef, t_216, ((V)("sq"))), ((V)(0.06)))), ((V)(1600D)), ((V)(1500D)));
}, 1, "clover", true), Fn((V _arrowThis225, int _argc218, V t_224, V _a221, V _a222, V _a223, V[] _rest219) => {
return Call(sp_24, V.Undef, t_224, Lit(ref _sh[32], _ln[32], Add(Call(B_26, V.Undef, t_224, ((V)("sq"))), ((V)(0.1))), ((V)(1D))), ((V)(1500D)), ((V)(1400D)));
}, 1, "chilla", true), Fn((V _arrowThis233, int _argc226, V t_232, V _a229, V _a230, V _a231, V[] _rest227) => {
return Call(sp_24, V.Undef, t_232, Lit(ref _sh[33], _ln[33], Add(Call(B_26, V.Undef, t_232, ((V)("sq"))), ((V)(0.08))), ((V)(1D)), ((V)(14D))), ((V)(1400D)), ((V)(1300D)));
}, 1, "mimi", true), Fn((V _arrowThis241, int _argc234, V t_240, V _a237, V _a238, V _a239, V[] _rest235) => {
return Call(sp_24, V.Undef, t_240, Lit(ref _sh[34], _ln[34], Add(Call(B_26, V.Undef, t_240, ((V)("sq"))), ((V)(0.08))), ((V)(1D)), ((V)((ToNum(Call(B_26, V.Undef, t_240, ((V)("pitch")))) - 0.12)))), ((V)(1500D)), ((V)(1400D)));
}, 1, "puddles", true), Fn((V _arrowThis249, int _argc242, V t_248, V _a245, V _a246, V _a247, V[] _rest243) => {
MC[] _mc250 = _mc;
Call(sp_24, V.Undef, t_248, Lit(ref _sh[35], _ln[35], Add(Call(B_26, V.Undef, t_248, ((V)("sq"))), ((V)(0.08))), ((V)(1D)), ((V)(0.4)), ((V)(0.15))), ((V)(1700D)), ((V)(1600D)));
InvokeC(t_248, "fx", ref _mc250[26], ((V)("note")), ((V)("head")));
return t_248;
return default;
}, 1, "bean", true), Fn((V _arrowThis258, int _argc251, V t_257, V _a254, V _a255, V _a256, V[] _rest252) => {
return Call(sp_24, V.Undef, t_257, Lit(ref _sh[36], _ln[36], Add(Call(B_26, V.Undef, t_257, ((V)("sq"))), ((V)(0.12))), ((V)(1D)), ((V)(3D))), ((V)(1500D)), ((V)(1400D)));
}, 1, "zippy", true), Fn((V _arrowThis266, int _argc259, V t_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return Call(sp_24, V.Undef, t_265, Lit(ref _sh[37], _ln[37], ((V)(1D)), Add(Call(B_26, V.Undef, t_265, ((V)("sq"))), ((V)(0.06))), ((V)(18D))), ((V)(1900D)), ((V)(1800D)));
}, 1, "mango", true));
AR_31 = Lit(ref _sh[39], _ln[39], ((V)(60D)), ((V)(60D)));
WG_32 = Lit(ref _sh[40], _ln[40], ((V)(18D)), ((V)(18D)));
Call(mk_28, V.Undef, ((V)("tilly")), hop_27, Lit(ref _sh[41], _ln[41], WG_32, Arr(((V)("look")), GetC(SIG_29, "tilly", ref _ic267[7]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), GetC(SLEEPY_30, "tilly", ref _ic267[8]), ((V)("doze")), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("pico")), hop_27, Lit(ref _sh[42], _ln[42], WG_32, Arr(((V)("look")), GetC(SIG_29, "pico", ref _ic267[9]), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "pico", ref _ic267[10]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("clover")), hop_27, Lit(ref _sh[43], _ln[43], AR_31, Arr(((V)("look")), GetC(SIG_29, "clover", ref _ic267[11]), ((V)("swing")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "clover", ref _ic267[12]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("chilla")), hop_27, Lit(ref _sh[44], _ln[44], AR_31, Arr(((V)("look")), GetC(SIG_29, "chilla", ref _ic267[13]), ((V)("swing")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "chilla", ref _ic267[14]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("mimi")), hop_27, Lit(ref _sh[45], _ln[45], AR_31, Arr(((V)("look")), GetC(SIG_29, "mimi", ref _ic267[15]), ((V)("kick")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "mimi", ref _ic267[16]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("puddles")), hop_27, Lit(ref _sh[46], _ln[46], WG_32, Arr(((V)("look")), GetC(SIG_29, "puddles", ref _ic267[17]), ((V)("kick")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "puddles", ref _ic267[18]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("bean")), hop_27, Lit(ref _sh[47], _ln[47], AR_31, Arr(((V)("look")), GetC(SIG_29, "bean", ref _ic267[19]), ((V)("swing")), ((V)("kick"))), Arr(((V)("belly")), GetC(SLEEPY_30, "bean", ref _ic267[20]), ((V)("doze")), ((V)("sigh")))));
Call(mk_28, V.Undef, ((V)("zippy")), hop_27, Lit(ref _sh[48], _ln[48], AR_31, Arr(((V)("look")), GetC(SIG_29, "zippy", ref _ic267[21]), ((V)("kick")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "zippy", ref _ic267[22]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("mango")), hop_27, Lit(ref _sh[49], _ln[49], AR_31, Arr(((V)("look")), GetC(SIG_29, "mango", ref _ic267[23]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "mango", ref _ic267[24]), ((V)("belly")))));
DR_33 = Lit(ref _sh[50], _ln[50], ((V)("flower")), ((V)("nut")), ((V)("carrot")), ((V)("acorn")), ((V)("cheese")), ((V)("drop")), ((V)("bone")), ((V)("crown")), ((V)("sun")));
WK_34 = Lit(ref _sh[60], _ln[60], Lit(ref _sh[51], _ln[51], ((V)((-26D))), ((V)((-26D)))), Lit(ref _sh[52], _ln[52], ((V)(90D)), ((V)(90D))), Lit(ref _sh[53], _ln[53], ((V)(22D)), ((V)(22D))), Lit(ref _sh[54], _ln[54], ((V)(3D))), Lit(ref _sh[55], _ln[55], ((V)((-10D))), ((V)((-10D)))), Lit(ref _sh[56], _ln[56], ((V)(30D))), Lit(ref _sh[57], _ln[57], ((V)(0.7)), ((V)(0.3))), Lit(ref _sh[58], _ln[58], ((V)(2D))), Lit(ref _sh[59], _ln[59], ((V)(24D))));
InvokeC(K_8, "forEach", ref _mc276[27], Fn((V _arrowThis275, int _argc268, V k_274, V _a271, V _a272, V _a273, V[] _rest269) => {
return Call(bedBuild_19, V.Undef, k_274, Lit(ref _sh[61], _ln[61], GetK(DR_33, k_274), GetK(WK_34, k_274), GetK(SLEEPY_30, k_274)));
}, 1, "", true));
SW_35 = Lit(ref _sh[62], _ln[62], ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("glide")), ((V)("bob")), ((V)("glide")), ((V)("float")));
InvokeC(K_8, "forEach", ref _mc276[28], Fn((V _arrowThis284, int _argc277, V k_283, V _a280, V _a281, V _a282, V[] _rest278) => {
return Call(waterBuild_20, V.Undef, k_283, Lit(ref _sh[64], _ln[64], GetK(SW_35, k_283), Lit(ref _sh[63], _ln[63], GetK(WK_34, k_283), NewObj(0).V, GetK(WK_34, k_283)), GetK(SIG_29, k_283)));
}, 1, "", true));
SN_36 = Lit(ref _sh[65], _ln[65], ((V)("berry")), ((V)("apple")), ((V)("carrot")), ((V)("apple")), ((V)("cheese")), ((V)("berry")), ((V)("bone")), ((V)("apple")), ((V)("berry")));
CHEER_37 = Lit(ref _sh[84], _ln[84], Lit(ref _sh[67], _ln[67], Lit(ref _sh[66], _ln[66], ((V)((-26D))), ((V)((-26D))))), Lit(ref _sh[69], _ln[69], Lit(ref _sh[68], _ln[68], ((V)(120D)), ((V)(120D))), Arr(((V)("featherG")), ((V)("body")))), Lit(ref _sh[71], _ln[71], Lit(ref _sh[70], _ln[70], ((V)(24D)), ((V)(24D)))), Lit(ref _sh[73], _ln[73], Lit(ref _sh[72], _ln[72], ((V)(10D)), ((V)(10D))), Arr(((V)("poof")), ((V)("body")))), Lit(ref _sh[75], _ln[75], Lit(ref _sh[74], _ln[74], ((V)(30D)))), Lit(ref _sh[77], _ln[77], Lit(ref _sh[76], _ln[76], ((V)(30D))), Arr(((V)("splash")), ((V)("body")))), Lit(ref _sh[79], _ln[79], Lit(ref _sh[78], _ln[78], ((V)(0.7)), ((V)(40D)))), Lit(ref _sh[81], _ln[81], Lit(ref _sh[80], _ln[80], ((V)((-3D))), ((V)(30D)))), Lit(ref _sh[83], _ln[83], Lit(ref _sh[82], _ln[82], ((V)(30D)))));
InvokeC(K_8, "forEach", ref _mc276[29], Fn((V _arrowThis292, int _argc285, V k_291, V _a288, V _a289, V _a290, V[] _rest286) => {
return Call(playBuild_21, V.Undef, k_291, Call(o_23, V.Undef, GetK(CHEER_37, k_291), Lit(ref _sh[85], _ln[85], GetK(SN_36, k_291), GetK(SIG_29, k_291))));
}, 1, "", true));
FC_38 = Lit(ref _sh[86], _ln[86], ((V)("flower")), ((V)("star")), ((V)("carrot")), ((V)("acorn")), ((V)("cheese")), ((V)("boot")), ((V)("bone")), ((V)("crown")), ((V)("shell")));
TBC_39 = Arr(((V)("#5fb8e8")), ((V)("#7cc35a")), ((V)("#ff8fa8")), ((V)("#ffcc3a")), ((V)("#b98ae8")), ((V)("#ff8a4a")));
InvokeC(K_8, "forEach", ref _mc276[30], Fn((V _arrowThis301, int _argc293, V k_299, V i_300, V _a297, V _a298, V[] _rest294) => {
return Call(bBuild_22, V.Undef, k_299, Call(o_23, V.Undef, GetK(CHEER_37, k_299), Lit(ref _sh[87], _ln[87], GetK(FC_38, k_299), Call(o_23, V.Undef, GetK(WK_34, k_299)), GetIdx(TBC_39, (ToNum(i_300) % ToNum(GetLen(TBC_39)))), GetK(SN_36, k_299))));
}, 2, "", true));
if (Truthy(GetC(H_17, "cBuild", ref _ic267[25]))) {
InvokeC(K_8, "forEach", ref _mc276[33], Fn((V _arrowThis309, int _argc302, V k_308, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc310 = _mc;
return InvokeC(H_17, "cBuild", ref _mc310[32], k_308, Lit(ref _sh[88], _ln[88], ((V)("foot")), ((V)("#e8483c")), ((V)("#e8483c")), ((V)("#3b3b4a")), GetK(Arr(((V)("#ffcc3a")), ((V)("#5ab4f0")), ((V)("#ff8fa8")), ((V)("#b98ae8")), ((V)("#7cc35a")), ((V)("#ff8a4a")), ((V)("#ffcc3a")), ((V)("#5ab4f0")), ((V)("#ff8fa8"))), InvokeC(K_8, "indexOf", ref _mc310[31], k_308))));
}, 1, "", true));
}
SetC(GV("window", ref _ic267[28]), "HouseWalkRUN", Object_assign((GetC(GV("window", ref _ic267[26]), "HouseWalkRUN", ref _ic267[27]) is var _t311 && Truthy(_t311) ? _t311 : NewObj(0).V), Lit(ref _sh[94], _ln[94], Lit(ref _sh[89], _ln[89], ((V)((-16D))), ((V)((-16D)))), Lit(ref _sh[90], _ln[90], ((V)(50D)), ((V)(50D))), Lit(ref _sh[91], _ln[91], ((V)(14D)), ((V)(14D))), Lit(ref _sh[92], _ln[92], ((V)((-2D)))), Lit(ref _sh[93], _ln[93], ((V)(0.6)), ((V)(0.25))))), ref _ic267[29]);
return default;
}, 1, "", false));
walks_9 = Fn((V _arrowThis322, int _argc315, V W_321, V _a318, V _a319, V _a320, V[] _rest316) => {
V d_323 = default;
d_323 = Fn((V _arrowThis332, int _argc324, V k_330, V P_331, V _a328, V _a329, V[] _rest325) => {
MC[] _mc333 = _mc;
return InvokeC(W_321, "def", ref _mc333[35], k_330, P_331);
}, 2, "", true);
Call(d_323, V.Undef, ((V)("tilly")), Lit(ref _sh[95], _ln[95], ((V)("strut")), ((V)(0.9))));
Call(d_323, V.Undef, ((V)("pico")), Lit(ref _sh[96], _ln[96], ((V)("hop")), ((V)(1.1))));
Call(d_323, V.Undef, ((V)("clover")), Lit(ref _sh[97], _ln[97], ((V)("hop")), ((V)(1.2))));
Call(d_323, V.Undef, ((V)("chilla")), Lit(ref _sh[98], _ln[98], ((V)("hop")), ((V)(1.25))));
Call(d_323, V.Undef, ((V)("mimi")), Lit(ref _sh[99], _ln[99], ((V)("scurry")), ((V)(1D))));
Call(d_323, V.Undef, ((V)("puddles")), Lit(ref _sh[100], _ln[100], ((V)("waddle")), ((V)(1.1))));
Call(d_323, V.Undef, ((V)("bean")), Lit(ref _sh[101], _ln[101], ((V)("trot")), ((V)(1D))));
Call(d_323, V.Undef, ((V)("zippy")), Lit(ref _sh[102], _ln[102], ((V)("skip")), ((V)(1.1))));
Call(d_323, V.Undef, ((V)("mango")), Lit(ref _sh[103], _ln[103], ((V)("crawl")), ((V)(0.8))));
return default;
}, 1, "", true);
if (Truthy(GetC(GV("window", ref _ic312[34]), "HouseWalk", ref _ic312[35]))) {
Call(walks_9, V.Undef, GetC(GV("window", ref _ic312[36]), "HouseWalk", ref _ic312[37]));
} else {
PushC(SetC(GV("window", ref _ic312[40]), "HouseWalkC", (GetC(GV("window", ref _ic312[38]), "HouseWalkC", ref _ic312[39]) is var _t334 && Truthy(_t334) ? _t334 : Arr()), ref _ic312[41]), ref _mc314[36], walks_9);
}
PushC(SetC(GV("window", ref _ic312[52]), "HouseIdleC", (GetC(GV("window", ref _ic312[50]), "HouseIdleC", ref _ic312[51]) is var _t482 && Truthy(_t482) ? _t482 : Arr()), ref _ic312[53]), ref _mc314[89], Fn((V _self335, int _argc336, V W_342, V _a339, V _a340, V _a341, V[] _rest337) => {
IC[] _ic350 = _ic;
V hand_343 = default;
V both_344 = default;
V o_345 = default;
V sp_346 = default;
V d_347 = default;
V CB_348 = default;
if (_self335.IsNullish) _self335 = GlobalV;
{ V _t349 = GetC(GetC(GV("window", ref _ic350[42]), "RiveRig", ref _ic350[43]), "HOUSE", ref _ic350[44]);
if (_t349.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t349));
{ V _t351 = Get(_t349, "hand");
hand_343 = _t351; }
{ V _t352 = Get(_t349, "both");
both_344 = _t352; }
{ V _t353 = Get(_t349, "o");
o_345 = _t353; } }
sp_346 = GetC(W_342, "sp", ref _ic350[45]);
d_347 = Fn((V _arrowThis362, int _argc354, V k_360, V L_361, V _a358, V _a359, V[] _rest355) => {
MC[] _mc363 = _mc;
return InvokeC(W_342, "build", ref _mc363[37], k_360, L_361);
}, 2, "", true);
Call(d_347, V.Undef, ((V)("tilly")), Arr(Fn((V _arrowThis371, int _argc364, V t_370, V _a367, V _a368, V _a369, V[] _rest365) => {
MC[] _mc372 = _mc;
InvokeC(InvokeC(t_370, "to", ref _mc372[38], ((V)(160D)), Lit(ref _sh[105], _ln[105], ((V)((-24D))), ((V)((-24D)))), ((V)("o"))), "to", ref _mc372[39], ((V)(240D)), Lit(ref _sh[104], _ln[104], ((V)(96D)), ((V)(96D))), ((V)("o")));
{
double i_373 = 0;
i_373 = 0D;
while (true) {
if (!((i_373 < 3D))) break;
InvokeC(InvokeC(t_370, "to", ref _mc372[40], ((V)(110D)), Lit(ref _sh[107], _ln[107], ((V)((-0.15)))), ((V)("o"))), "to", ref _mc372[41], ((V)(160D)), Lit(ref _sh[106], _ln[106], ((V)(0D))), ((V)("io")));
i_373++;
}
}
InvokeC(InvokeC(t_370, "fx", ref _mc372[42], ((V)("note")), ((V)("head"))), "to", ref _mc372[43], ((V)(300D)), Lit(ref _sh[108], _ln[108], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis382, int _argc375, V t_381, V _a378, V _a379, V _a380, V[] _rest376) => {
MC[] _mc383 = _mc;
InvokeC(Invoke(InvokeC(t_381, "to", ref _mc383[44], ((V)(380D)), Lit(ref _sh[112], _ln[112], ((V)((-0.5))), ((V)((-0.25))), ((V)((-10D))), ((V)(30D))), ((V)("io"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[110], _ln[110], ((V)((-0.32))), ((V)(0.2))), Lit(ref _sh[111], _ln[111], ((V)((-0.22))), ((V)(0D))), ((V)("io"))), "to", ref _mc383[45], ((V)(360D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("flap"))));
Call(d_347, V.Undef, ((V)("pico")), Arr(Fn((V _arrowThis391, int _argc384, V t_390, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc392 = _mc;
InvokeC(Invoke(t_390, "osc", ((V)(1000D)), ((V)(7D)), Lit(ref _sh[113], _ln[113], ((V)(0.4)), ((V)(0.6)), ((V)(0.05))), Lit(ref _sh[114], _ln[114], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "fx", ref _mc392[46], ((V)("note")), ((V)("head")));
{
double i_393 = 0;
i_393 = 0D;
while (true) {
if (!((i_393 < 3D))) break;
InvokeC(InvokeC(t_390, "to", ref _mc392[47], ((V)(100D)), Lit(ref _sh[116], _ln[116], ((V)((-0.18)))), ((V)("o"))), "to", ref _mc392[48], ((V)(140D)), Lit(ref _sh[115], _ln[115], ((V)(0D))), ((V)("io")));
i_393++;
}
}
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D))), ((V)("flap"))));
Call(d_347, V.Undef, ((V)("clover")), Arr(Fn((V _arrowThis402, int _argc395, V t_401, V _a398, V _a399, V _a400, V[] _rest396) => {
MC[] _mc403 = _mc;
InvokeC(Invoke(InvokeC(Invoke(t_401, "osc", ((V)(600D)), ((V)(4D)), Lit(ref _sh[119], _ln[119], ((V)(0.7))), Lit(ref _sh[120], _ln[120], ((V)(1D))), ((V)("o"))), "to", ref _mc403[49], ((V)(300D)), Call(o_345, V.Undef, Call(both_344, V.Undef, ((V)(4D)), ((V)((-16D)))), Lit(ref _sh[118], _ln[118], ((V)(30D)), ((V)(30D)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Call(both_344, V.Undef, ((V)(5D)), ((V)((-22D)))), Call(both_344, V.Undef, ((V)(4D)), ((V)((-13D)))), ((V)("io"))), "to", ref _mc403[50], ((V)(280D)), Call(o_345, V.Undef, Call(both_344, V.Undef, ((V)(0D)), ((V)(0D))), Lit(ref _sh[117], _ln[117], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D))), ((V)("sniff"))));
CB_348 = Lit(ref _sh[124], _ln[124], Lit(ref _sh[121], _ln[121], ((V)(99D)), ((V)((-43.5))), ((V)(26.5)), ((V)((-16D))), ((V)(0.1)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(18D)), ((V)(50D)), ((V)(1.5)), ((V)(1.5)), ((V)((-8D))), ((V)((-8D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[122], _ln[122], ((V)(105D)), ((V)((-42D))), ((V)(28.5)), ((V)((-82D))), ((V)(0.18)), ((V)(3.4)), ((V)(1.2)), ((V)((-28D))), ((V)(6D)), ((V)(27D)), ((V)(50D)), ((V)((-11D))), ((V)((-0.14))), ((V)((-14D))), ((V)((-0.12))), ((V)((-32D)))), Lit(ref _sh[123], _ln[123], ((V)(95D)), ((V)((-46D))), ((V)(25.5)), ((V)(38D)), ((V)(0.18)), ((V)(0.6)), ((V)(3.4)), ((V)(6D)), ((V)((-28D))), ((V)(26D)), ((V)(55D)), ((V)(11D)), ((V)(0.14)), ((V)(18D)), ((V)(0.12)), ((V)(32D))));
Call(d_347, V.Undef, ((V)("chilla")), Arr(Fn((V _arrowThis411, int _argc404, V t_410, V _a407, V _a408, V _a409, V[] _rest405) => {
MC[] _mc412 = _mc;
IC[] _ic415 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_410, "to", ref _mc412[51], ((V)(240D)), Lit(ref _sh[127], _ln[127], ((V)(1.12))), ((V)("o"))), "to", ref _mc412[52], ((V)(160D)), Lit(ref _sh[126], _ln[126], ((V)(1D))), ((V)("io"))), "to", ref _mc412[53], ((V)(200D)), Lit(ref _sh[125], _ln[125], ((V)((-2.5))), ((V)(0.14)), ((V)(0.7)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "fx", ref _mc412[54], ((V)("dustbath")), Arr(((V)(50D)), ((V)(84D))), ((V)(3D)));
{
V L_413 = default;
V mx_414 = default;
L_413 = GetC(CB_348, "LIE", ref _ic415[46]);
mx_414 = Fn((V _arrowThis424, int _argc416, V q_422, V g_423, V _a420, V _a421, V[] _rest417) => {
V r_425 = default;
r_425 = NewObj(0).V;
{
foreach (V _k426 in ForInKeys(q_422)) {
V k_427 = default;
k_427 = _k426;
SetK(r_425, k_427, Add(GetK(L_413, k_427), ((V)(((ToNum(GetK(q_422, k_427)) - ToNum(GetK(L_413, k_427))) * ToNum(g_423))))));
}
}
return r_425;
return default;
}, 2, "", true);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_410, "to", ref _mc412[55], ((V)(200D)), Lit(ref _sh[130], _ln[130], ((V)(44D)), ((V)((-17D))), ((V)(9D)), ((V)((-6D))), ((V)(0.06)), ((V)(0.6)), ((V)(18D)), ((V)(18D)), ((V)(1D))), ((V)("i"))), "to", ref _mc412[56], ((V)(190D)), Object_assign(NewObj(0).V, L_413, Lit(ref _sh[129], _ln[129], ((V)(105D)), ((V)(25D)), ((V)((-42.5))))), ((V)("o"))), "fx", ref _mc412[57], ((V)("dustbath")), Arr(((V)(30D)), ((V)(83D))), ((V)(3D))), "fx", ref _mc412[58], ((V)("dustbath")), Arr(((V)(70D)), ((V)(83D))), ((V)(3D))), "to", ref _mc412[59], ((V)(170D)), Lit(ref _sh[128], _ln[128], ((V)(99D)), ((V)(26.5)), ((V)((-43.5))), ((V)(0.4))), ((V)("io")));
{
double i_428 = 0;
i_428 = 0D;
while (true) {
if (!((i_428 < 10D))) break;
double g_430 = 0;
g_430 = Min(1D, ((i_428 + 1D) / 3D), ((10D - i_428) / 3D));
InvokeC(t_410, "to", ref _mc412[60], ((V)(170D)), Object_assign(Call(mx_414, V.Undef, (NumTruthy((i_428 % 2D)) ? GetC(CB_348, "B", ref _ic415[47]) : GetC(CB_348, "A", ref _ic415[48])), ((V)(g_430))), Lit(ref _sh[131], _ln[131], ((V)(0.8)))), ((V)("io")));
if (NumTruthy((i_428 % 2D))) {
InvokeC(InvokeC(t_410, "fx", ref _mc412[61], ((V)("dustbath")), Arr(((V)((24D + ((i_428 * 13D) % 52D)))), ((V)(83D))), ((V)(2D))), "fx", ref _mc412[62], ((V)("dustspray")), Arr(((V)((((i_428 % 4D) == 1D) ? 24D : 80D))), ((V)(82D))), ((V)(2D)));
}
i_428++;
}
}
InvokeC(InvokeC(InvokeC(InvokeC(t_410, "to", ref _mc412[63], ((V)(200D)), Object_assign(Call(mx_414, V.Undef, GetC(CB_348, "A", ref _ic415[49]), ((V)(0D))), Lit(ref _sh[135], _ln[135], ((V)(0.3)))), ((V)("io"))), "to", ref _mc412[64], ((V)(230D)), Lit(ref _sh[134], _ln[134], ((V)(46D)), ((V)((-16D))), ((V)(10D)), ((V)((-6D))), ((V)(0.4)), ((V)(0.06)), ((V)(0.4)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4))), ((V)("i"))), "to", ref _mc412[65], ((V)(230D)), Lit(ref _sh[133], _ln[133], ((V)((-6D))), ((V)(0D)), ((V)((-1D))), ((V)(0D)), ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "to", ref _mc412[66], ((V)(170D)), Lit(ref _sh[132], _ln[132], ((V)(0D)), ((V)((-2.5))), ((V)(0.1))), ((V)("io")));
}
InvokeC(InvokeC(InvokeC(t_410, "to", ref _mc412[67], ((V)(180D)), Lit(ref _sh[137], _ln[137], ((V)(2D))), ((V)("o"))), "to", ref _mc412[68], ((V)(240D)), Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "fx", ref _mc412[69], ((V)("poof")), ((V)("body")), ((V)(2D)));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D))), ((V)("shake"))));
Call(d_347, V.Undef, ((V)("mimi")), Arr(Fn((V _arrowThis438, int _argc431, V t_437, V _a434, V _a435, V _a436, V[] _rest432) => {
MC[] _mc439 = _mc;
InvokeC(Invoke(InvokeC(t_437, "to", ref _mc439[70], ((V)(240D)), Call(o_345, V.Undef, Call(both_344, V.Undef, ((V)(5D)), ((V)((-15D)))), Lit(ref _sh[139], _ln[139], ((V)(34D)), ((V)(34D)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(4D)), Call(both_344, V.Undef, ((V)(9D)), ((V)((-13D)))), Call(both_344, V.Undef, ((V)(4D)), ((V)((-15D)))), ((V)("io"))), "to", ref _mc439[71], ((V)(240D)), Call(o_345, V.Undef, Call(both_344, V.Undef, ((V)(0D)), ((V)(0D))), Lit(ref _sh[138], _ln[138], ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 1, "", true), ((V)("sniff")), ((V)("clap"))));
Call(d_347, V.Undef, ((V)("puddles")), Arr(Fn((V _arrowThis447, int _argc440, V t_446, V _a443, V _a444, V _a445, V[] _rest441) => {
MC[] _mc451 = _mc;
{
double i_448 = 0;
i_448 = 0D;
while (true) {
if (!((i_448 < 4D))) break;
V f_450 = default;
f_450 = ((V)((NumTruthy((i_448 % 2D)) ? "footL" : "footR")));
InvokeC(InvokeC(InvokeC(InvokeC(t_446, "to", ref _mc451[72], ((V)(140D)), NewObj(1).PutK(f_450, ((V)(3.5))).V, ((V)("o"))), "to", ref _mc451[73], ((V)(90D)), NewObj(2).PutK(f_450, ((V)(0D))).Put("sq", ((V)(0.06))).V, ((V)("i"))), "fx", ref _mc451[74], ((V)("splash")), ((V)("body")), ((V)(2D))), "to", ref _mc451[75], ((V)(120D)), Lit(ref _sh[140], _ln[140], ((V)(0D))), ((V)("io")));
i_448++;
}
}
return default;
}, 1, "", true), ((V)("flap")), ((V)("shimmy"))));
Call(d_347, V.Undef, ((V)("bean")), Arr(Fn((V _arrowThis459, int _argc452, V t_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc460 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_458, "to", ref _mc460[76], ((V)(320D)), Lit(ref _sh[143], _ln[143], ((V)(16D)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "wait", ref _mc460[77], ((V)(400D))), "to", ref _mc460[78], ((V)(340D)), Lit(ref _sh[142], _ln[142], ((V)((-12D)))), ((V)("io"))), "wait", ref _mc460[79], ((V)(300D))), "to", ref _mc460[80], ((V)(260D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("shimmy")), ((V)("sniff"))));
Call(d_347, V.Undef, ((V)("zippy")), Arr(Fn((V _arrowThis468, int _argc461, V t_467, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc472 = _mc;
{
double i_469 = 0;
i_469 = 0D;
while (true) {
if (!((i_469 < 4D))) break;
double s_471 = 0;
s_471 = (NumTruthy((i_469 % 2D)) ? (-1D) : 1D);
InvokeC(InvokeC(InvokeC(t_467, "to", ref _mc472[81], ((V)(70D)), Lit(ref _sh[146], _ln[146], ((V)(0.1))), ((V)("io"))), "to", ref _mc472[82], ((V)(140D)), Lit(ref _sh[145], _ln[145], ((V)(5D)), ((V)((s_471 * 2.5))), ((V)((s_471 * 10D)))), ((V)("o"))), "to", ref _mc472[83], ((V)(150D)), Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_469++;
}
}
InvokeC(InvokeC(t_467, "to", ref _mc472[84], ((V)(300D)), Lit(ref _sh[147], _ln[147], ((V)(0D))), ((V)("io"))), "fx", ref _mc472[85], ((V)("note")), ((V)("head")));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(3D))), ((V)("shimmy"))));
Call(d_347, V.Undef, ((V)("mango")), Arr(Fn((V _arrowThis480, int _argc473, V t_479, V _a476, V _a477, V _a478, V[] _rest474) => {
MC[] _mc481 = _mc;
Invoke(InvokeC(InvokeC(InvokeC(t_479, "to", ref _mc481[86], ((V)(120D)), Lit(ref _sh[151], _ln[151], ((V)(1D)), ((V)(0.3)), ((V)(0.18)), ((V)(8D)), ((V)(1D))), ((V)("o"))), "to", ref _mc481[87], ((V)(180D)), Lit(ref _sh[150], _ln[150], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc481[88], ((V)(300D))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[148], _ln[148], ((V)(26D))), Lit(ref _sh[149], _ln[149], ((V)((-26D)))), ((V)("io")));
return default;
}, 1, "", true), ((V)("stretch")), ((V)("rock"))));
return default;
}, 1, "", false));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
