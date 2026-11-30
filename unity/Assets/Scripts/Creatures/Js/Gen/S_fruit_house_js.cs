// fruit-house.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_fruit_house_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(103);
_mc = NewMC(94);
_sh = new Shape[177];
_ln = new string[][] {
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "pose", "lpose" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "cv" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "pol" },
new string[] { "pol" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "fz" },
new string[] { "fz" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "stw", "crf" },
new string[] { "stw" },
new string[] { "stw", "crf" },
new string[] { "lf", "close", "blush", "smile" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "cv", "close" },
new string[] { "lf", "close" },
new string[] { "lf", "close" },
new string[] { "lf", "close" },
new string[] { "lf", "close" },
new string[] { "rl", "close" },
new string[] { "fz", "close" },
new string[] { "tilt", "close" },
new string[] { "crf", "close" },
new string[] { "lf", "close", "blush" },
new string[] { "jig", "close" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "perry", "coco" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "f", "lf" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "cv" },
new string[] { "stw", "lf" },
new string[] { "lf", "stw" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "crf" },
new string[] { "fz" },
new string[] { "lf" },
new string[] { "crf" },
new string[] { "lf" },
new string[] { "jig" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "dr", "wk", "s" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "a", "b", "f" },
new string[] { "sw", "k", "s" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "cv" },
new string[] { "cheer" },
new string[] { "lf", "stw" },
new string[] { "cheer" },
new string[] { "lf", "stw" },
new string[] { "cheer", "cheerFx" },
new string[] { "lf" },
new string[] { "cheer", "cheerFx" },
new string[] { "lf" },
new string[] { "cheer", "cheerFx" },
new string[] { "crf" },
new string[] { "cheer" },
new string[] { "fz" },
new string[] { "cheer", "cheerFx" },
new string[] { "lf" },
new string[] { "cheer" },
new string[] { "crf" },
new string[] { "cheer", "cheerFx" },
new string[] { "lf" },
new string[] { "cheer", "cheerFx" },
new string[] { "jig" },
new string[] { "cheer", "cheerFx" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx" },
new string[] { "sn", "p", "sp" },
new string[] { "swingOrd" },
new string[] { "nana", "bing", "plummy", "clemmy", "appy", "blueby", "coco", "perry", "grana", "mangie", "razzy" },
new string[] { "fc", "tk", "tb", "sn" },
new string[] { "ks", "pc", "hc", "mc" },
new string[] { "lf" },
new string[] { "jig" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "cv" },
new string[] { "plummy", "razzy", "bing", "clemmy", "nana" },
new string[] { "cv" },
new string[] { "g", "a", "x" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "g", "a" },
new string[] { "g", "a" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "g", "a" },
new string[] { "lf" },
new string[] { "g", "a", "x" },
new string[] { "jig" },
new string[] { "g", "a", "x" },
new string[] { "cv", "x" },
new string[] { "cv", "x" },
new string[] { "cv", "x" },
new string[] { "cv", "lift", "armL", "armR" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "lift", "sq", "armL", "armR", "lf" },
new string[] { "spin" },
new string[] { "spin", "lf" },
new string[] { "lift", "sq", "armL", "armR" },
new string[] { "pol" },
new string[] { "pol" },
new string[] { "stw", "lf" },
new string[] { "stw" },
new string[] { "stw", "lf" },
new string[] { "lf" },
new string[] { "lf" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "rl", "x" },
new string[] { "stw", "crf" },
new string[] { "stw" },
new string[] { "stw", "crf" },
new string[] { "fz" },
new string[] { "fz" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "rl" },
new string[] { "rl", "x" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "tilt", "turn" },
new string[] { "tilt", "turn" },
new string[] { "tilt", "turn" },
new string[] { "stw", "crf" },
new string[] { "stw" },
new string[] { "stw", "crf" },
new string[] { "lf", "close", "blush", "smile" },
new string[] { "jig" },
new string[] { "jig" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc353 = _mc;
IC[] _ic351 = _ic;
V K_8 = default;
V walks_9 = default;
if (_self1.IsNullish) _self1 = GlobalV;
K_8 = Arr(((V)("nana")), ((V)("bing")), ((V)("plummy")), ((V)("clemmy")), ((V)("appy")), ((V)("blueby")), ((V)("coco")), ((V)("perry")), ((V)("grana")), ((V)("mangie")), ((V)("razzy")));
PushC(SetC(GV("window", ref _ic351[55]), "HouseCreatures", (GetC(GV("window", ref _ic351[53]), "HouseCreatures", ref _ic351[54]) is var _t352 && Truthy(_t352) ? _t352 : Arr()), ref _ic351[56]), ref _mc353[46], Fn((V _self10, int _argc11, V H_17, V _a14, V _a15, V _a16, V[] _rest12) => {
MC[] _mc314 = _mc;
IC[] _ic292 = _ic;
V build_18 = default;
V bedBuild_19 = default;
V waterBuild_20 = default;
V playBuild_21 = default;
V bBuild_22 = default;
V o_23 = default;
V sp_24 = default;
V bk_25 = default;
V hop_26 = default;
V RL_27 = default;
V mk_28 = default;
V SIG_29 = default;
V SLEEPY_30 = default;
V NOLEG_31 = default;
V DR_32 = default;
V WK_33 = default;
V SW_34 = default;
V SN_35 = default;
V CHEER_36 = default;
V FC_37 = default;
V TBC_38 = default;
if (_self10.IsNullish) _self10 = GlobalV;
{ V _t39 = H_17;
if (_t39.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t39));
{ V _t40 = Get(_t39, "build");
build_18 = _t40; }
{ V _t41 = Get(_t39, "bedBuild");
bedBuild_19 = _t41; }
{ V _t42 = Get(_t39, "waterBuild");
waterBuild_20 = _t42; }
{ V _t43 = Get(_t39, "playBuild");
playBuild_21 = _t43; }
{ V _t44 = Get(_t39, "bBuild");
bBuild_22 = _t44; }
{ V _t45 = Get(_t39, "o");
o_23 = _t45; } }
sp_24 = Fn((V _arrowThis56, int _argc46, V t_52, V v_53, V d_54, V hold_55, V[] _rest47) => {
MC[] _mc67 = _mc;
V b_57 = default;
b_57 = NewObj(0).V;
InvokeC(Object_keys(v_53), "forEach", ref _mc67[0], Fn((V _arrowThis65, int _argc58, V k_64, V _a61, V _a62, V _a63, V[] _rest59) => {
IC[] _ic66 = _ic;
return SetK(b_57, k_64, (!GetK(GetC(t_52, "B", ref _ic66[1]), k_64).IsNullish ? GetK(GetC(t_52, "B", ref _ic66[0]), k_64) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_52, "to", ref _mc67[1], ((V)((ToNum((d_54 is var _t70 && Truthy(_t70) ? _t70 : ((V)(700D)))) * 0.4))), v_53, ((V)("o"))), "wait", ref _mc67[2], (hold_55 is var _t69 && Truthy(_t69) ? _t69 : ((V)(300D)))), "to", ref _mc67[3], ((V)((ToNum((d_54 is var _t68 && Truthy(_t68) ? _t68 : ((V)(700D)))) * 0.6))), b_57, ((V)("io")));
return t_52;
return default;
}, 4, "", true);
bk_25 = Fn((V _arrowThis79, int _argc71, V t_77, V d_78, V _a75, V _a76, V[] _rest72) => {
MC[] _mc81 = _mc;
return InvokeC(t_77, "back", ref _mc81[4], (d_78 is var _t80 && Truthy(_t80) ? _t80 : ((V)(420D))));
}, 2, "", true);
hop_26 = Lit(ref _sh[0], _ln[0], ((V)("hop")), ((V)("hop")));
RL_27 = Lit(ref _sh[1], _ln[1], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D)));
mk_28 = Fn((V _arrowThis91, int _argc82, V key_88, V @base_89, V P_90, V _a87, V[] _rest83) => {
IC[] _ic92 = _ic;
return Call(build_18, V.Undef, key_88, Call(o_23, V.Undef, @base_89, P_90, Lit(ref _sh[2], _ln[2], Call(o_23, V.Undef, (GetC(@base_89, "pose", ref _ic92[2]) is var _t93 && Truthy(_t93) ? _t93 : NewObj(0).V), (GetC(P_90, "pose", ref _ic92[3]) is var _t94 && Truthy(_t94) ? _t94 : NewObj(0).V)), Call(o_23, V.Undef, (GetC(@base_89, "lpose", ref _ic92[4]) is var _t95 && Truthy(_t95) ? _t95 : NewObj(0).V), RL_27, (GetC(P_90, "lpose", ref _ic92[5]) is var _t96 && Truthy(_t96) ? _t96 : NewObj(0).V)))));
}, 3, "", true);
SIG_29 = Lit(ref _sh[34], _ln[34], Fn((V _arrowThis104, int _argc97, V t_103, V _a100, V _a101, V _a102, V[] _rest98) => {
MC[] _mc105 = _mc;
InvokeC(Invoke(t_103, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[4], _ln[4], ((V)(0.6))), Lit(ref _sh[5], _ln[5], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc105[5], ((V)(200D)), Lit(ref _sh[3], _ln[3], ((V)(0D))));
return Call(bk_25, V.Undef, t_103);
return default;
}, 1, "nana", true), Fn((V _arrowThis113, int _argc106, V t_112, V _a109, V _a110, V _a111, V[] _rest107) => {
MC[] _mc114 = _mc;
InvokeC(InvokeC(InvokeC(t_112, "to", ref _mc114[6], ((V)(700D)), Lit(ref _sh[8], _ln[8], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc114[7], ((V)(1D)), Lit(ref _sh[7], _ln[7], ((V)((-1D)))), ((V)("l"))), "to", ref _mc114[8], ((V)(500D)), Lit(ref _sh[6], _ln[6], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(bk_25, V.Undef, t_112);
return default;
}, 1, "bing", true), Fn((V _arrowThis122, int _argc115, V t_121, V _a118, V _a119, V _a120, V[] _rest116) => {
MC[] _mc123 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_121, "to", ref _mc123[9], ((V)(700D)), Lit(ref _sh[13], _ln[13], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc123[10], ((V)(1D)), Lit(ref _sh[12], _ln[12], ((V)((-1D)))), ((V)("l"))), "to", ref _mc123[11], ((V)(500D)), Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc123[12], ((V)(300D)), Lit(ref _sh[10], _ln[10], ((V)(1D))), ((V)("io"))), "fx", ref _mc123[13], ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc123[14], ((V)(1000D)), Lit(ref _sh[9], _ln[9], ((V)(0D))), ((V)("io")));
return Call(bk_25, V.Undef, t_121);
return default;
}, 1, "plummy", true), Fn((V _arrowThis131, int _argc124, V t_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc132 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_130, "to", ref _mc132[15], ((V)(800D)), Lit(ref _sh[16], _ln[16], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc132[16], ((V)(1D)), Lit(ref _sh[15], _ln[15], ((V)((-1D)))), ((V)("l"))), "to", ref _mc132[17], ((V)(400D)), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc132[18], ((V)("zest")), ((V)("head")), ((V)(3D)));
return Call(bk_25, V.Undef, t_130);
return default;
}, 1, "clemmy", true), Fn((V _arrowThis140, int _argc133, V t_139, V _a136, V _a137, V _a138, V[] _rest134) => {
MC[] _mc141 = _mc;
InvokeC(InvokeC(InvokeC(t_139, "to", ref _mc141[19], ((V)(200D)), Lit(ref _sh[18], _ln[18], ((V)(1D))), ((V)("o"))), "to", ref _mc141[20], ((V)(300D)), Lit(ref _sh[17], _ln[17], ((V)(0D))), ((V)("io"))), "fx", ref _mc141[21], ((V)("spark")), ((V)("head")), ((V)(2D)));
return Call(bk_25, V.Undef, t_139);
return default;
}, 1, "appy", true), Fn((V _arrowThis149, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc154 = _mc;
IC[] _ic150 = _ic;
InvokeC(Invoke(t_148, "osc", ((V)(1200D)), ((V)(2D)), Lit(ref _sh[20], _ln[20], ((V)(16D)), Add((GetC(GetC(t_148, "B", ref _ic150[8]), "x", ref _ic150[9]) is var _t152 && Truthy(_t152) ? _t152 : ((V)(0D))), ((V)(2D)))), Lit(ref _sh[21], _ln[21], ((V)((-16D))), ((V)((ToNum((GetC(GetC(t_148, "B", ref _ic150[10]), "x", ref _ic150[11]) is var _t153 && Truthy(_t153) ? _t153 : ((V)(0D)))) - 2D)))), ((V)("io"))), "to", ref _mc154[22], ((V)(300D)), Lit(ref _sh[19], _ln[19], ((V)(0D)), (GetC(GetC(t_148, "B", ref _ic150[6]), "x", ref _ic150[7]) is var _t151 && Truthy(_t151) ? _t151 : ((V)(0D)))), ((V)("io")));
return Call(bk_25, V.Undef, t_148);
return default;
}, 1, "blueby", true), Fn((V _arrowThis162, int _argc155, V t_161, V _a158, V _a159, V _a160, V[] _rest156) => {
MC[] _mc163 = _mc;
InvokeC(InvokeC(InvokeC(t_161, "to", ref _mc163[23], ((V)(150D)), Lit(ref _sh[23], _ln[23], ((V)(0.9))), ((V)("o"))), "fx", ref _mc163[24], ((V)("knock")), ((V)("head")), ((V)(1D))), "to", ref _mc163[25], ((V)(500D)), Lit(ref _sh[22], _ln[22], ((V)(0D))), ((V)("io")));
return Call(bk_25, V.Undef, t_161);
return default;
}, 1, "coco", true), Fn((V _arrowThis171, int _argc164, V t_170, V _a167, V _a168, V _a169, V[] _rest165) => {
MC[] _mc177 = _mc;
IC[] _ic172 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_170, "to", ref _mc177[26], ((V)(300D)), Lit(ref _sh[27], _ln[27], Add((GetC(GetC(t_170, "B", ref _ic172[18]), "tilt", ref _ic172[19]) is var _t176 && Truthy(_t176) ? _t176 : ((V)(0D))), ((V)(8D)))), ((V)("o"))), "to", ref _mc177[27], ((V)(300D)), Lit(ref _sh[26], _ln[26], ((V)((ToNum((GetC(GetC(t_170, "B", ref _ic172[16]), "tilt", ref _ic172[17]) is var _t175 && Truthy(_t175) ? _t175 : ((V)(0D)))) - 5D)))), ((V)("io"))), "to", ref _mc177[28], ((V)(300D)), Lit(ref _sh[25], _ln[25], Add((GetC(GetC(t_170, "B", ref _ic172[14]), "tilt", ref _ic172[15]) is var _t174 && Truthy(_t174) ? _t174 : ((V)(0D))), ((V)(2D)))), ((V)("io"))), "to", ref _mc177[29], ((V)(300D)), Lit(ref _sh[24], _ln[24], (GetC(GetC(t_170, "B", ref _ic172[12]), "tilt", ref _ic172[13]) is var _t173 && Truthy(_t173) ? _t173 : ((V)(0D)))), ((V)("io")));
return Call(bk_25, V.Undef, t_170);
return default;
}, 1, "perry", true), Fn((V _arrowThis185, int _argc178, V t_184, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc186 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_184, "to", ref _mc186[30], ((V)(900D)), Lit(ref _sh[30], _ln[30], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc186[31], ((V)(1D)), Lit(ref _sh[29], _ln[29], ((V)((-1D)))), ((V)("l"))), "to", ref _mc186[32], ((V)(400D)), Lit(ref _sh[28], _ln[28], ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc186[33], ((V)("arils")), ((V)("head")), ((V)(3D)));
return Call(bk_25, V.Undef, t_184);
return default;
}, 1, "grana", true), Fn((V _arrowThis194, int _argc187, V t_193, V _a190, V _a191, V _a192, V[] _rest188) => {
return Call(sp_24, V.Undef, t_193, Lit(ref _sh[31], _ln[31], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(1D))), ((V)(1200D)), ((V)(800D)));
}, 1, "mangie", true), Fn((V _arrowThis202, int _argc195, V t_201, V _a198, V _a199, V _a200, V[] _rest196) => {
MC[] _mc203 = _mc;
InvokeC(InvokeC(InvokeC(t_201, "to", ref _mc203[34], ((V)(200D)), Lit(ref _sh[33], _ln[33], ((V)(1.3))), ((V)("o"))), "fx", ref _mc203[35], ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc203[36], ((V)(700D)), Lit(ref _sh[32], _ln[32], ((V)(0D))), ((V)("io")));
return Call(bk_25, V.Undef, t_201);
return default;
}, 1, "razzy", true));
SLEEPY_30 = Lit(ref _sh[46], _ln[46], Fn((V _arrowThis211, int _argc204, V t_210, V _a207, V _a208, V _a209, V[] _rest205) => {
return Call(sp_24, V.Undef, t_210, Lit(ref _sh[35], _ln[35], ((V)(0.8)), ((V)(1D))), ((V)(1800D)), ((V)(1600D)));
}, 1, "nana", true), Fn((V _arrowThis219, int _argc212, V t_218, V _a215, V _a216, V _a217, V[] _rest213) => {
return Call(sp_24, V.Undef, t_218, Lit(ref _sh[36], _ln[36], ((V)(0.4)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "bing", true), Fn((V _arrowThis227, int _argc220, V t_226, V _a223, V _a224, V _a225, V[] _rest221) => {
return Call(sp_24, V.Undef, t_226, Lit(ref _sh[37], _ln[37], ((V)(0.4)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "plummy", true), Fn((V _arrowThis235, int _argc228, V t_234, V _a231, V _a232, V _a233, V[] _rest229) => {
return Call(sp_24, V.Undef, t_234, Lit(ref _sh[38], _ln[38], ((V)(0.4)), ((V)(0.9))), ((V)(1400D)), ((V)(1200D)));
}, 1, "clemmy", true), Fn((V _arrowThis243, int _argc236, V t_242, V _a239, V _a240, V _a241, V[] _rest237) => {
return Call(sp_24, V.Undef, t_242, Lit(ref _sh[39], _ln[39], ((V)(0.3)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "appy", true), Fn((V _arrowThis251, int _argc244, V t_250, V _a247, V _a248, V _a249, V[] _rest245) => {
return Call(sp_24, V.Undef, t_250, Lit(ref _sh[40], _ln[40], ((V)(12D)), ((V)(1D))), ((V)(1800D)), ((V)(1600D)));
}, 1, "blueby", true), Fn((V _arrowThis259, int _argc252, V t_258, V _a255, V _a256, V _a257, V[] _rest253) => {
return Call(sp_24, V.Undef, t_258, Lit(ref _sh[41], _ln[41], ((V)(0.3)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "coco", true), Fn((V _arrowThis267, int _argc260, V t_266, V _a263, V _a264, V _a265, V[] _rest261) => {
return Call(sp_24, V.Undef, t_266, Lit(ref _sh[42], _ln[42], ((V)(6D)), ((V)(1D))), ((V)(1800D)), ((V)(1600D)));
}, 1, "perry", true), Fn((V _arrowThis275, int _argc268, V t_274, V _a271, V _a272, V _a273, V[] _rest269) => {
return Call(sp_24, V.Undef, t_274, Lit(ref _sh[43], _ln[43], ((V)((-0.3))), ((V)(0.9))), ((V)(1600D)), ((V)(1400D)));
}, 1, "grana", true), Fn((V _arrowThis283, int _argc276, V t_282, V _a279, V _a280, V _a281, V[] _rest277) => {
return Call(sp_24, V.Undef, t_282, Lit(ref _sh[44], _ln[44], ((V)(0.5)), ((V)(1D)), ((V)(0.4))), ((V)(1600D)), ((V)(1400D)));
}, 1, "mangie", true), Fn((V _arrowThis291, int _argc284, V t_290, V _a287, V _a288, V _a289, V[] _rest285) => {
return Call(sp_24, V.Undef, t_290, Lit(ref _sh[45], _ln[45], ((V)(0.3)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "razzy", true));
Call(mk_28, V.Undef, ((V)("nana")), hop_26, Lit(ref _sh[47], _ln[47], Arr(((V)("look")), GetC(SIG_29, "nana", ref _ic292[20]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), GetC(SLEEPY_30, "nana", ref _ic292[21]), ((V)("doze")), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("bing")), hop_26, Lit(ref _sh[48], _ln[48], Arr(((V)("look")), GetC(SIG_29, "bing", ref _ic292[22]), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "bing", ref _ic292[23]), ((V)("belly")))));
NOLEG_31 = Lit(ref _sh[49], _ln[49], ((V)(1D)), ((V)(1D)));
Call(mk_28, V.Undef, ((V)("plummy")), hop_26, Lit(ref _sh[50], _ln[50], Arr(((V)("look")), GetC(SIG_29, "plummy", ref _ic292[24]), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "plummy", ref _ic292[25]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("clemmy")), hop_26, Lit(ref _sh[51], _ln[51], Arr(((V)("look")), GetC(SIG_29, "clemmy", ref _ic292[26]), ((V)("kick")), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "clemmy", ref _ic292[27]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("appy")), hop_26, Lit(ref _sh[52], _ln[52], Arr(((V)("look")), GetC(SIG_29, "appy", ref _ic292[28]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "appy", ref _ic292[29]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("blueby")), hop_26, Lit(ref _sh[53], _ln[53], Arr(((V)("look")), GetC(SIG_29, "blueby", ref _ic292[30]), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "blueby", ref _ic292[31]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("coco")), hop_26, Lit(ref _sh[57], _ln[57], Arr(((V)("look")), GetC(SIG_29, "coco", ref _ic292[32]), ((V)("pat")), Fn((V _arrowThis300, int _argc293, V t_299, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc305 = _mc;
IC[] _ic301 = _ic;
InvokeC(InvokeC(InvokeC(t_299, "to", ref _mc305[37], ((V)(500D)), Lit(ref _sh[56], _ln[56], ((V)(18D)), Add((GetC(GetC(t_299, "B", ref _ic301[37]), "x", ref _ic301[38]) is var _t304 && Truthy(_t304) ? _t304 : ((V)(0D))), ((V)(2D)))), ((V)("io"))), "to", ref _mc305[38], ((V)(500D)), Lit(ref _sh[55], _ln[55], ((V)((-10D))), ((V)((ToNum((GetC(GetC(t_299, "B", ref _ic301[35]), "x", ref _ic301[36]) is var _t303 && Truthy(_t303) ? _t303 : ((V)(0D)))) - 1D)))), ((V)("io"))), "to", ref _mc305[39], ((V)(400D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), (GetC(GetC(t_299, "B", ref _ic301[33]), "x", ref _ic301[34]) is var _t302 && Truthy(_t302) ? _t302 : ((V)(0D)))), ((V)("io")));
return Call(bk_25, V.Undef, t_299);
return default;
}, 1, "", true)), Arr(((V)("sigh")), GetC(SLEEPY_30, "coco", ref _ic292[39]), ((V)("doze")), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("perry")), hop_26, Lit(ref _sh[58], _ln[58], Arr(((V)("look")), GetC(SIG_29, "perry", ref _ic292[40]), ((V)("hum")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "perry", ref _ic292[41]), ((V)("belly")))));
Call(mk_28, V.Undef, ((V)("grana")), hop_26, Lit(ref _sh[59], _ln[59], Arr(((V)("look")), GetC(SIG_29, "grana", ref _ic292[42]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "grana", ref _ic292[43]), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("mangie")), hop_26, Lit(ref _sh[60], _ln[60], Arr(((V)("look")), GetC(SIG_29, "mangie", ref _ic292[44]), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), GetC(SLEEPY_30, "mangie", ref _ic292[45]), ((V)("doze")), ((V)("stretch")))));
Call(mk_28, V.Undef, ((V)("razzy")), hop_26, Lit(ref _sh[61], _ln[61], Arr(((V)("look")), GetC(SIG_29, "razzy", ref _ic292[46]), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), GetC(SLEEPY_30, "razzy", ref _ic292[47]), ((V)("belly")))));
DR_32 = Lit(ref _sh[62], _ln[62], ((V)("sun")), ((V)("cherry")), ((V)("star")), ((V)("sun")), ((V)("apple")), ((V)("berry")), ((V)("shell")), ((V)("leaf")), ((V)("crown")), ((V)("sun")), ((V)("star")));
WK_33 = Lit(ref _sh[74], _ln[74], Lit(ref _sh[63], _ln[63], ((V)((-0.8)))), Lit(ref _sh[64], _ln[64], ((V)(0.6)), ((V)(1D))), Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(0.4))), Lit(ref _sh[66], _ln[66], ((V)(1D))), Lit(ref _sh[67], _ln[67], ((V)(1D))), Lit(ref _sh[68], _ln[68], ((V)(0.8))), Lit(ref _sh[69], _ln[69], ((V)(1D))), Lit(ref _sh[70], _ln[70], ((V)(1D))), Lit(ref _sh[71], _ln[71], ((V)(1D))), Lit(ref _sh[72], _ln[72], ((V)(1D))), Lit(ref _sh[73], _ln[73], ((V)(1D))));
InvokeC(K_8, "forEach", ref _mc314[40], Fn((V _arrowThis313, int _argc306, V k_312, V _a309, V _a310, V _a311, V[] _rest307) => {
return Call(bedBuild_19, V.Undef, k_312, Lit(ref _sh[75], _ln[75], GetK(DR_32, k_312), GetK(WK_33, k_312), GetK(SLEEPY_30, k_312)));
}, 1, "", true));
SW_34 = Lit(ref _sh[76], _ln[76], ((V)("float")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("bob")), ((V)("float")), ((V)("bob")), ((V)("bob")), ((V)("float")), ((V)("bob")));
InvokeC(K_8, "forEach", ref _mc314[41], Fn((V _arrowThis322, int _argc315, V k_321, V _a318, V _a319, V _a320, V[] _rest316) => {
return Call(waterBuild_20, V.Undef, k_321, Lit(ref _sh[78], _ln[78], GetK(SW_34, k_321), Lit(ref _sh[77], _ln[77], GetK(WK_33, k_321), NewObj(0).V, GetK(WK_33, k_321)), GetK(SIG_29, k_321)));
}, 1, "", true));
SN_35 = Lit(ref _sh[79], _ln[79], ((V)("honey")), ((V)("cherry")), ((V)("candy")), ((V)("drop")), ((V)("apple")), ((V)("berry")), ((V)("cup")), ((V)("honey")), ((V)("cake")), ((V)("drop")), ((V)("candy")));
CHEER_36 = Lit(ref _sh[102], _ln[102], Lit(ref _sh[81], _ln[81], Lit(ref _sh[80], _ln[80], ((V)((-0.8))))), Lit(ref _sh[83], _ln[83], Lit(ref _sh[82], _ln[82], ((V)(1D)), ((V)(0.6)))), Lit(ref _sh[85], _ln[85], Lit(ref _sh[84], _ln[84], ((V)(1D)), ((V)(0.6))), Arr(((V)("pljuice")), ((V)("head")))), Lit(ref _sh[87], _ln[87], Lit(ref _sh[86], _ln[86], ((V)(1D))), Arr(((V)("zest")), ((V)("head")))), Lit(ref _sh[89], _ln[89], Lit(ref _sh[88], _ln[88], ((V)(1D))), Arr(((V)("spark")), ((V)("head")))), Lit(ref _sh[91], _ln[91], Lit(ref _sh[90], _ln[90], ((V)(1D)))), Lit(ref _sh[93], _ln[93], Lit(ref _sh[92], _ln[92], ((V)(1D))), Arr(((V)("knock")), ((V)("head")))), Lit(ref _sh[95], _ln[95], Lit(ref _sh[94], _ln[94], ((V)(1D)))), Lit(ref _sh[97], _ln[97], Lit(ref _sh[96], _ln[96], ((V)(1D))), Arr(((V)("arils")), ((V)("head")))), Lit(ref _sh[99], _ln[99], Lit(ref _sh[98], _ln[98], ((V)(1D))), Arr(((V)("mjuice")), ((V)("head")))), Lit(ref _sh[101], _ln[101], Lit(ref _sh[100], _ln[100], ((V)(1.3))), Arr(((V)("spark")), ((V)("head")))));
InvokeC(K_8, "forEach", ref _mc314[42], Fn((V _arrowThis330, int _argc323, V k_329, V _a326, V _a327, V _a328, V[] _rest324) => {
return Call(playBuild_21, V.Undef, k_329, Call(o_23, V.Undef, GetK(CHEER_36, k_329), Lit(ref _sh[104], _ln[104], GetK(SN_35, k_329), GetK(SIG_29, k_329), Lit(ref _sh[103], _ln[103], ((V)(42D)), ((V)(42D)), ((V)((-7D))), ((V)((-7D))), ((V)(1D)), ((V)((-1D))))), (Truthy(GetK(NOLEG_31, k_329)) ? Lit(ref _sh[105], _ln[105], Arr(((V)("wheee")), ((V)("peek")), ((V)("sig")), ((V)("breeze")), ((V)("onehand")), ((V)("higher")), ((V)("giggle")))) : NewObj(0).V)));
}, 1, "", true));
FC_37 = Lit(ref _sh[106], _ln[106], ((V)("leaf")), ((V)("cherry")), ((V)("star")), ((V)("leaf")), ((V)("apple")), ((V)("pearl")), ((V)("shell")), ((V)("leaf")), ((V)("crown")), ((V)("flower")), ((V)("star")));
TBC_38 = Arr(((V)("#5fb8e8")), ((V)("#7cc35a")), ((V)("#ff8fa8")), ((V)("#ffcc3a")), ((V)("#b98ae8")), ((V)("#ff8a4a")));
InvokeC(K_8, "forEach", ref _mc314[43], Fn((V _arrowThis339, int _argc331, V k_337, V i_338, V _a335, V _a336, V[] _rest332) => {
return Call(bBuild_22, V.Undef, k_337, Call(o_23, V.Undef, GetK(CHEER_36, k_337), Lit(ref _sh[107], _ln[107], GetK(FC_37, k_337), Call(o_23, V.Undef, GetK(WK_33, k_337)), GetIdx(TBC_38, (ToNum(i_338) % ToNum(GetLen(TBC_38)))), GetK(SN_35, k_337))));
}, 2, "", true));
if (Truthy(GetC(H_17, "cBuild", ref _ic292[48]))) {
InvokeC(K_8, "forEach", ref _mc314[45], Fn((V _arrowThis347, int _argc340, V k_346, V _a343, V _a344, V _a345, V[] _rest341) => {
MC[] _mc349 = _mc;
return InvokeC(H_17, "cBuild", ref _mc349[44], k_346, Lit(ref _sh[108], _ln[108], ((V)((Truthy(((SEqS(k_346, "blueby") ? V.True : V.False) is var _t348 && Truthy(_t348) ? _t348 : GetK(NOLEG_31, k_346))) ? "body" : "foot"))), ((V)("#7cc35a")), ((V)("#7cc35a")), ((V)("#3b3b4a"))));
}, 1, "", true));
}
SetC(GV("window", ref _ic292[51]), "HouseWalkRUN", Object_assign((GetC(GV("window", ref _ic292[49]), "HouseWalkRUN", ref _ic292[50]) is var _t350 && Truthy(_t350) ? _t350 : NewObj(0).V), Lit(ref _sh[114], _ln[114], Lit(ref _sh[109], _ln[109], ((V)(0.6))), Lit(ref _sh[110], _ln[110], ((V)(0.6))), Lit(ref _sh[111], _ln[111], ((V)(0.6))), Lit(ref _sh[112], _ln[112], ((V)(0.6))), Lit(ref _sh[113], _ln[113], ((V)(0.3))))), ref _ic292[52]);
return default;
}, 1, "", false));
walks_9 = Fn((V _arrowThis361, int _argc354, V W_360, V _a357, V _a358, V _a359, V[] _rest355) => {
IC[] _ic373 = _ic;
V d_362 = default;
d_362 = Fn((V _arrowThis371, int _argc363, V k_369, V P_370, V _a367, V _a368, V[] _rest364) => {
MC[] _mc372 = _mc;
return InvokeC(W_360, "def", ref _mc372[47], k_369, P_370);
}, 2, "", true);
Call(d_362, V.Undef, ((V)("nana")), Lit(ref _sh[116], _ln[116], ((V)("waddle")), ((V)(0.85)), Lit(ref _sh[115], _ln[115], Arr(((V)(0.35)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_362, V.Undef, ((V)("bing")), Lit(ref _sh[118], _ln[118], ((V)("bounce")), ((V)(0.9)), Lit(ref _sh[117], _ln[117], Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_362, V.Undef, ((V)("plummy")), Lit(ref _sh[120], _ln[120], ((V)("prance")), ((V)(0.85)), Lit(ref _sh[119], _ln[119], Arr(((V)(0.5)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_362, V.Undef, ((V)("clemmy")), Lit(ref _sh[122], _ln[122], ((V)("bounce")), ((V)(0.95)), Lit(ref _sh[121], _ln[121], Arr(((V)(0.4)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
Call(d_362, V.Undef, ((V)("appy")), Lit(ref _sh[124], _ln[124], ((V)("shuffle")), ((V)(0.85)), Lit(ref _sh[123], _ln[123], Arr(((V)(0.3)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_362, V.Undef, ((V)("blueby")), Lit(ref _sh[125], _ln[125], ((V)("eggroll")), ((V)(0.8))));
Call(d_362, V.Undef, ((V)("coco")), Lit(ref _sh[126], _ln[126], ((V)("eggroll")), ((V)(0.8))));
Call(d_362, V.Undef, ((V)("perry")), Lit(ref _sh[128], _ln[128], ((V)("roll")), ((V)(0.9)), Lit(ref _sh[127], _ln[127], Arr(((V)(0.3)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_362, V.Undef, ((V)("grana")), Lit(ref _sh[129], _ln[129], ((V)("prance")), ((V)(0.75))));
Call(d_362, V.Undef, ((V)("mangie")), Lit(ref _sh[131], _ln[131], ((V)("prance")), ((V)(0.9)), Lit(ref _sh[130], _ln[130], Arr(((V)(0.4)), ((V)(1D)), ((V)(0D)), ((V)(0D))))));
Call(d_362, V.Undef, ((V)("razzy")), Lit(ref _sh[133], _ln[133], ((V)("bounce")), ((V)(0.9)), Lit(ref _sh[132], _ln[132], Arr(((V)(0.6)), ((V)(2D)), ((V)(0D)), ((V)(1D))))));
SetC(GetC(W_360, "G", ref _ic373[62]), "eggroll", (GetC(GetC(W_360, "G", ref _ic373[57]), "eggroll", ref _ic373[58]) is var _t385 && Truthy(_t385) ? _t385 : NewObj(3).Put("r", ((V)(0.9))).Put("dl", ((V)(0D))).Put("f", Fn((V _self374, int _argc375, V p_381, V A_382, V o_383, V _a380, V[] _rest376) => {
IC[] _ic384 = _ic;
if (_self374.IsNullish) _self374 = GlobalV;
SetC(o_383, "armL", ((V)((24D + ((7D * ToNum(A_382)) * FdLibm.Sin(ToNum(p_381)))))), ref _ic384[59]);
SetC(o_383, "armR", ((V)((24D - ((7D * ToNum(A_382)) * FdLibm.Sin(ToNum(p_381)))))), ref _ic384[60]);
SetC(o_383, "sq", ((V)(((0.02 * ToNum(A_382)) * FdLibm.Sin((2D * ToNum(p_381)))))), ref _ic384[61]);
return default;
}, 3, "f", false)).V), ref _ic373[63]);
if (!(Truthy(GetC(W_360, "__frRoll", ref _ic373[64])))) {
V st0_386 = default;
SetC(W_360, "__frRoll", ((V)(1D)), ref _ic373[65]);
st0_386 = GetC(W_360, "step", ref _ic373[66]);
SetC(W_360, "step", Fn((V _self387, int _argc388, V key_394, V st_395, V E_396, V w_397, V[] _rest389) => {
MC[] _mc405 = _mc;
IC[] _ic408 = _ic;
V r_402 = default;
double dir_403 = 0;
V mv_404 = default;
V dt_398 = default;
V spd_399 = default;
V spin_400 = default;
if (_self387.IsNullish) _self387 = GlobalV;
dt_398 = (_argc388 > 4 ? _rest389[0] : V.Undef);
spd_399 = (_argc388 > 5 ? _rest389[1] : V.Undef);
spin_400 = (_argc388 > 6 ? _rest389[2] : V.Undef);
V _arguments401 = Arguments(_argc388, key_394, st_395, E_396, w_397, _rest389);
r_402 = InvokeC(st0_386, "apply", ref _mc405[48], _self387, _arguments401);
if ((!SEqS(key_394, "blueby") && !SEqS(key_394, "coco"))) {
return r_402;
}
dir_403 = FdLibm.Sin(((ToNum((spin_400 is var _t406 && Truthy(_t406) ? _t406 : ((V)(0D)))) * System.Math.PI) / 180D));
mv_404 = ((GtN((spd_399 is var _t407 && Truthy(_t407) ? _t407 : ((V)(0D))), 0D) && GtN(w_397, 0.3)) ? V.True : V.False);
SetC(st_395, "ra", (GetC(st_395, "ra", ref _ic408[67]) is var _t409 && Truthy(_t409) ? _t409 : ((V)(0D))), ref _ic408[68]);
SetC(st_395, "rv", (GetC(st_395, "rv", ref _ic408[69]) is var _t410 && Truthy(_t410) ? _t410 : ((V)(0D))), ref _ic408[70]);
if (Truthy(mv_404)) {
double tv_411 = 0;
tv_411 = (((300D * ToNum(spd_399)) * (Truthy(GetC(st_395, "run", ref _ic408[71])) ? 1.6 : 1D)) * ((System.Math.Abs(dir_403) < 0.3) ? ((dir_403 < 0D) ? (-0.3) : 0.3) : dir_403));
OpSetC(st_395, "rv", 0, ((V)(((tv_411 - ToNum(GetC(st_395, "rv", ref _ic408[72]))) * Min(1D, (ToNum(dt_398) * 6D))))), ref _ic408[73]);
OpSetC(st_395, "ra", 0, ((V)((ToNum(GetC(st_395, "rv", ref _ic408[74])) * ToNum(dt_398)))), ref _ic408[75]);
} else {
double tg_412 = 0;
tg_412 = (Round((ToNum(GetC(st_395, "ra", ref _ic408[76])) / 360D)) * 360D);
OpSetC(st_395, "rv", 0, ((V)(((((tg_412 - ToNum(GetC(st_395, "ra", ref _ic408[77]))) * 60D) - (ToNum(GetC(st_395, "rv", ref _ic408[78])) * 7D)) * Min(ToNum(dt_398), 0.05)))), ref _ic408[79]);
OpSetC(st_395, "ra", 0, ((V)((ToNum(GetC(st_395, "rv", ref _ic408[80])) * Min(ToNum(dt_398), 0.05)))), ref _ic408[81]);
if (((System.Math.Abs((tg_412 - ToNum(GetC(st_395, "ra", ref _ic408[82])))) < 0.3) && (System.Math.Abs(ToNum(GetC(st_395, "rv", ref _ic408[83]))) < 2D))) {
SetC(st_395, "ra", ((V)(0D)), ref _ic408[84]);
SetC(st_395, "rv", ((V)(0D)), ref _ic408[85]);
}
}
SetC(E_396, "rl", ((V)((ToNum(Add((GetC(E_396, "rl", ref _ic408[86]) is var _t413 && Truthy(_t413) ? _t413 : ((V)(0D))), ((V)((((ToNum(GetC(st_395, "ra", ref _ic408[87])) % 360D) + 540D) % 360D))))) - 180D))), ref _ic408[88]);
return r_402;
return default;
}, 7, "", false), ref _ic373[89]);
}
return default;
}, 1, "", true);
if (Truthy(GetC(GV("window", ref _ic351[90]), "HouseWalk", ref _ic351[91]))) {
Call(walks_9, V.Undef, GetC(GV("window", ref _ic351[92]), "HouseWalk", ref _ic351[93]));
} else {
PushC(SetC(GV("window", ref _ic351[96]), "HouseWalkC", (GetC(GV("window", ref _ic351[94]), "HouseWalkC", ref _ic351[95]) is var _t414 && Truthy(_t414) ? _t414 : Arr()), ref _ic351[97]), ref _mc353[49], walks_9);
}
PushC(SetC(GV("window", ref _ic351[101]), "HouseIdleC", (GetC(GV("window", ref _ic351[99]), "HouseIdleC", ref _ic351[100]) is var _t578 && Truthy(_t578) ? _t578 : Arr()), ref _ic351[102]), ref _mc353[93], Fn((V _self415, int _argc416, V W_422, V _a419, V _a420, V _a421, V[] _rest417) => {
IC[] _ic425 = _ic;
V sp_423 = default;
V d_424 = default;
if (_self415.IsNullish) _self415 = GlobalV;
sp_423 = GetC(W_422, "sp", ref _ic425[98]);
d_424 = Fn((V _arrowThis434, int _argc426, V k_432, V L_433, V _a430, V _a431, V[] _rest427) => {
MC[] _mc435 = _mc;
return InvokeC(W_422, "build", ref _mc435[50], k_432, L_433);
}, 2, "", true);
Call(d_424, V.Undef, ((V)("nana")), Arr(Fn((V _arrowThis443, int _argc436, V t_442, V _a439, V _a440, V _a441, V[] _rest437) => {
MC[] _mc444 = _mc;
InvokeC(Invoke(t_442, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[135], _ln[135], ((V)(0.6)), ((V)(1D))), Lit(ref _sh[136], _ln[136], ((V)((-0.4))), ((V)((-1D)))), ((V)("io"))), "to", ref _mc444[51], ((V)(300D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis452, int _argc445, V t_451, V _a448, V _a449, V _a450, V[] _rest446) => {
return Call(sp_423, V.Undef, t_451, Lit(ref _sh[137], _ln[137], ((V)((-0.9))), ((V)(2D)), ((V)(150D)), ((V)(150D))), ((V)(1400D)), ((V)(500D)));
}, 1, "", true), ((V)("hum"))));
Call(d_424, V.Undef, ((V)("bing")), Arr(Fn((V _arrowThis460, int _argc453, V t_459, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc461 = _mc;
InvokeC(InvokeC(InvokeC(t_459, "to", ref _mc461[52], ((V)(700D)), Lit(ref _sh[140], _ln[140], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc461[53], ((V)(1D)), Lit(ref _sh[139], _ln[139], ((V)((-1D)))), ((V)("l"))), "to", ref _mc461[54], ((V)(500D)), Lit(ref _sh[138], _ln[138], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("giggle"))));
Call(d_424, V.Undef, ((V)("plummy")), Arr(Fn((V _arrowThis469, int _argc462, V t_468, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc470 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_468, "to", ref _mc470[55], ((V)(260D)), Lit(ref _sh[144], _ln[144], ((V)(1.5)), ((V)((-0.04))), ((V)(150D)), ((V)(150D))), ((V)("io"))), "to", ref _mc470[56], ((V)(800D)), Lit(ref _sh[143], _ln[143], ((V)(360D)), ((V)(1D))), ((V)("io"))), "to", ref _mc470[57], ((V)(1D)), Lit(ref _sh[142], _ln[142], ((V)(0D))), ((V)("l"))), "to", ref _mc470[58], ((V)(260D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis478, int _argc471, V t_477, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc479 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_477, "to", ref _mc479[59], ((V)(320D)), Lit(ref _sh[146], _ln[146], ((V)(1D))), ((V)("io"))), "fx", ref _mc479[60], ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc479[61], ((V)(400D))), "to", ref _mc479[62], ((V)(1200D)), Lit(ref _sh[145], _ln[145], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("curtsy"))));
Call(d_424, V.Undef, ((V)("clemmy")), Arr(Fn((V _arrowThis487, int _argc480, V t_486, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc488 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_486, "to", ref _mc488[63], ((V)(800D)), Lit(ref _sh[149], _ln[149], ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc488[64], ((V)(1D)), Lit(ref _sh[148], _ln[148], ((V)((-1D)))), ((V)("l"))), "to", ref _mc488[65], ((V)(400D)), Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc488[66], ((V)("zest")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("bounce"))));
Call(d_424, V.Undef, ((V)("appy")), Arr(Fn((V _arrowThis496, int _argc489, V t_495, V _a492, V _a493, V _a494, V[] _rest490) => {
MC[] _mc497 = _mc;
InvokeC(InvokeC(InvokeC(t_495, "to", ref _mc497[67], ((V)(200D)), Lit(ref _sh[151], _ln[151], ((V)(1D))), ((V)("o"))), "to", ref _mc497[68], ((V)(300D)), Lit(ref _sh[150], _ln[150], ((V)(0D))), ((V)("io"))), "fx", ref _mc497[69], ((V)("spark")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true), ((V)("clap")), ((V)("hum"))));
Call(d_424, V.Undef, ((V)("blueby")), Arr(Fn((V _arrowThis505, int _argc498, V t_504, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc506 = _mc;
InvokeC(Invoke(t_504, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[153], _ln[153], ((V)(16D)), ((V)(3D))), Lit(ref _sh[154], _ln[154], ((V)((-16D))), ((V)((-3D)))), ((V)("io"))), "to", ref _mc506[70], ((V)(300D)), Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis514, int _argc507, V t_513, V _a510, V _a511, V _a512, V[] _rest508) => {
MC[] _mc515 = _mc;
InvokeC(InvokeC(InvokeC(t_513, "to", ref _mc515[71], ((V)(600D)), Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc515[72], ((V)(1D)), Lit(ref _sh[156], _ln[156], ((V)((-1D)))), ((V)("l"))), "to", ref _mc515[73], ((V)(400D)), Lit(ref _sh[155], _ln[155], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("curtsy"))));
Call(d_424, V.Undef, ((V)("coco")), Arr(Fn((V _arrowThis523, int _argc516, V t_522, V _a519, V _a520, V _a521, V[] _rest517) => {
MC[] _mc524 = _mc;
InvokeC(InvokeC(InvokeC(t_522, "to", ref _mc524[74], ((V)(150D)), Lit(ref _sh[159], _ln[159], ((V)(0.9))), ((V)("o"))), "fx", ref _mc524[75], ((V)("knock")), ((V)("head")), ((V)(1D))), "to", ref _mc524[76], ((V)(500D)), Lit(ref _sh[158], _ln[158], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis532, int _argc525, V t_531, V _a528, V _a529, V _a530, V[] _rest526) => {
MC[] _mc533 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_531, "to", ref _mc533[77], ((V)(700D)), Lit(ref _sh[163], _ln[163], ((V)(360D)), ((V)(6D))), ((V)("io"))), "to", ref _mc533[78], ((V)(1D)), Lit(ref _sh[162], _ln[162], ((V)(0D))), ((V)("l"))), "to", ref _mc533[79], ((V)(700D)), Lit(ref _sh[161], _ln[161], ((V)((-360D))), ((V)(0D))), ((V)("io"))), "to", ref _mc533[80], ((V)(1D)), Lit(ref _sh[160], _ln[160], ((V)(0D))), ((V)("l")));
return default;
}, 1, "", true), ((V)("nod"))));
Call(d_424, V.Undef, ((V)("perry")), Arr(Fn((V _arrowThis541, int _argc534, V t_540, V _a537, V _a538, V _a539, V[] _rest535) => {
MC[] _mc542 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_540, "to", ref _mc542[81], ((V)(400D)), Lit(ref _sh[167], _ln[167], ((V)(10D))), ((V)("o"))), "to", ref _mc542[82], ((V)(380D)), Lit(ref _sh[166], _ln[166], ((V)((-6D)))), ((V)("io"))), "to", ref _mc542[83], ((V)(360D)), Lit(ref _sh[165], _ln[165], ((V)(3D))), ((V)("io"))), "to", ref _mc542[84], ((V)(340D)), Lit(ref _sh[164], _ln[164], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis550, int _argc543, V t_549, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc551 = _mc;
InvokeC(Invoke(t_549, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[169], _ln[169], ((V)(6D)), ((V)(0.12))), Lit(ref _sh[170], _ln[170], ((V)((-6D))), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc551[85], ((V)(300D)), Lit(ref _sh[168], _ln[168], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("hum"))));
Call(d_424, V.Undef, ((V)("grana")), Arr(Fn((V _arrowThis559, int _argc552, V t_558, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc560 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_558, "to", ref _mc560[86], ((V)(900D)), Lit(ref _sh[173], _ln[173], ((V)(1D)), ((V)(0.6))), ((V)("io"))), "to", ref _mc560[87], ((V)(1D)), Lit(ref _sh[172], _ln[172], ((V)((-1D)))), ((V)("l"))), "to", ref _mc560[88], ((V)(400D)), Lit(ref _sh[171], _ln[171], ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc560[89], ((V)("arils")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("bow")), ((V)("nod"))));
Call(d_424, V.Undef, ((V)("mangie")), Arr(Fn((V _arrowThis568, int _argc561, V t_567, V _a564, V _a565, V _a566, V[] _rest562) => {
return Call(sp_423, V.Undef, t_567, Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(1D))), ((V)(1200D)), ((V)(800D)));
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("curtsy"))));
Call(d_424, V.Undef, ((V)("razzy")), Arr(Fn((V _arrowThis576, int _argc569, V t_575, V _a572, V _a573, V _a574, V[] _rest570) => {
MC[] _mc577 = _mc;
InvokeC(InvokeC(InvokeC(t_575, "to", ref _mc577[90], ((V)(200D)), Lit(ref _sh[176], _ln[176], ((V)(1.3))), ((V)("o"))), "fx", ref _mc577[91], ((V)("spark")), ((V)("head")), ((V)(2D))), "to", ref _mc577[92], ((V)(700D)), Lit(ref _sh[175], _ln[175], ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("giggle"))));
return default;
}, 1, "", false));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
