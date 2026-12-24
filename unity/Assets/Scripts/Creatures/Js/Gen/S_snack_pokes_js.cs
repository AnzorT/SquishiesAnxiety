// snack-pokes.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack_pokes_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(39);
_mc = NewMC(149);
_sh = new Shape[173];
_ln = new string[][] {
new string[] { "h", "ant", "up", "c", "arm", "ev" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "ear", "nose", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "nose", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "nose", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "nose", "tail" },
new string[] { "ear", "lbl" },
new string[] { "ear", "nose", "belly", "side", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "nose", "belly", "tail" },
new string[] { "ear", "lbl" },
new string[] { "head", "ear", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "ear", "head", "nose", "belly", "foot", "tail" },
new string[] { "ear", "hopBack", "lbl" },
new string[] { "head", "ear", "nose", "tail" },
new string[] { "ear", "lbl" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "sq", "close", "hap" },
new string[] { "sq", "close", "hap" },
new string[] { "puff", "wide" },
new string[] { "puff", "wide" },
new string[] { "cross", "ly" },
new string[] { "ly" },
new string[] { "sq" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "puff", "close" },
new string[] { "puff", "close" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile", "ly" },
new string[] { "puff" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "frown", "puff", "wide" },
new string[] { "frown", "puff", "wide", "hap", "smile" },
new string[] { "cross", "ly" },
new string[] { "tilt", "x" },
new string[] { "tilt" },
new string[] { "x", "tilt", "wide" },
new string[] { "tilt" },
new string[] { "x", "tilt", "wide" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "earL", "earR", "sq", "fw" },
new string[] { "earL", "earR", "sq" },
new string[] { "earL", "earR", "sq" },
new string[] { "earL", "earR", "fw" },
new string[] { "fw" },
new string[] { "fw" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile", "open" },
new string[] { "hap", "smile", "open", "ly" },
new string[] { "earL", "earR" },
new string[] { "fw" },
new string[] { "fw" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sq", "split" },
new string[] { "sq", "split", "fan" },
new string[] { "sq", "fan" },
new string[] { "fan" },
new string[] { "fan" },
new string[] { "fan" },
new string[] { "cross", "ly" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "shuf", "wide" },
new string[] { "shuf", "wide" },
new string[] { "shuf" },
new string[] { "split" },
new string[] { "split" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "split" },
new string[] { "split" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "frown", "puff" },
new string[] { "frown", "puff", "hap", "smile" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "sq", "tw", "blush", "ly" },
new string[] { "melt", "sq", "tw", "close" },
new string[] { "melt", "blush", "sq", "close" },
new string[] { "cross", "ly" },
new string[] { "melt" },
new string[] { "melt" },
new string[] { "melt" },
new string[] { "melt" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "wrap" },
new string[] { "wrap" },
new string[] { "wrap" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "chy" },
new string[] { "chy" },
new string[] { "chb", "htilt" },
new string[] { "chb", "htilt" },
new string[] { "cross", "ly" },
new string[] { "close" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "close", "hap", "smile", "ly" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "tilt", "chb" },
new string[] { "tilt", "chb" },
new string[] { "tilt", "chb" },
new string[] { "chy" },
new string[] { "chy" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sup", "pop" },
new string[] { "sup", "pop" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "slurp", "mw" },
new string[] { "slurp", "mw" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile", "swirl" },
new string[] { "hap", "smile", "swirl", "ly" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "pop", "swirl" },
new string[] { "pop", "swirl" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "pop" },
new string[] { "pop" },
new string[] { "h", "ant", "up", "c", "arm", "air", "fall" },
new string[] { "swirl" },
new string[] { "swirl" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "armL", "armR", "close" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "close" },
new string[] { "cross", "ly" },
new string[] { "armR", "hap", "smile", "open" },
new string[] { "armR", "open", "mw", "close", "htilt", "pitch", "hap", "smile", "ly" },
new string[] { "open", "mw" },
new string[] { "close", "htilt", "pitch" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "mallow", "bao", "dunkie", "frybo", "bunbun", "choco", "scoop", "boba", "chefbun" }
};
Call(Named(boot_38 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic37 = _ic;
V R_8 = default;
V S_9 = default;
V hand_10 = default;
V both_11 = default;
V o_12 = default;
V NOHANDS_13 = default;
V jump_14 = default;
V shake_15 = default;
V swing_16 = default;
V jelly_17 = default;
V see_18 = default;
V unsee_19 = default;
V giggle_20 = default;
V sniff_21 = default;
V lick_22 = default;
V para_23 = default;
V leanIn_24 = default;
V happy_25 = default;
V build_26 = default;
V armUp_27 = default;
V eyeRub_28 = default;
V wobble_29 = default;
V lookBack_30 = default;
V hop_31 = default;
V tickle_32 = default;
V tasteHeart_33 = default;
V BODY_34 = default;
V RE_35 = default;
V TXT_36 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic37[0]), "RiveRig", ref _ic37[1]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "POKELIB", ref _ic37[2])))) || !(Truthy(GetC(R_8, "SNACKLIB", ref _ic37[3])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic37[4]), "poke_head", ref _ic37[5]))))) {
Call(GV("setTimeout", ref _ic37[6]), V.Undef, boot_38.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "snackPokeV", ref _ic37[7]))) {
return default;
}
SetC(R_8, "snackPokeV", ((V)(1D)), ref _ic37[8]);
{ V _t39 = GetC(R_8, "PETLIB", ref _ic37[9]);
if (_t39.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t39));
{ V _t40 = Get(_t39, "S");
S_9 = _t40; }
{ V _t41 = Get(_t39, "hand");
hand_10 = _t41; }
{ V _t42 = Get(_t39, "both");
both_11 = _t42; }
{ V _t43 = Get(_t39, "o");
o_12 = _t43; }
{ V _t44 = Get(_t39, "NOHANDS");
NOHANDS_13 = _t44; }
{ V _t45 = Get(_t39, "jump");
jump_14 = _t45; }
{ V _t46 = Get(_t39, "shake");
shake_15 = _t46; }
{ V _t47 = Get(_t39, "swing");
swing_16 = _t47; }
{ V _t48 = Get(_t39, "jelly");
jelly_17 = _t48; } }
{ V _t49 = GetC(R_8, "POKELIB", ref _ic37[10]);
if (_t49.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t49));
{ V _t50 = Get(_t49, "see");
see_18 = _t50; }
{ V _t51 = Get(_t49, "unsee");
unsee_19 = _t51; }
{ V _t52 = Get(_t49, "giggle");
giggle_20 = _t52; }
{ V _t53 = Get(_t49, "sniff");
sniff_21 = _t53; }
{ V _t54 = Get(_t49, "lick");
lick_22 = _t54; }
{ V _t55 = Get(_t49, "para");
para_23 = _t55; }
{ V _t56 = Get(_t49, "leanIn");
leanIn_24 = _t56; }
{ V _t57 = Get(_t49, "happy");
happy_25 = _t57; }
{ V _t58 = Get(_t49, "build");
build_26 = _t58; } }
armUp_27 = Fn((V _arrowThis70, int _argc59, V t_65, V s_66, V n_67, V a_68, V[] _rest60) => {
MC[] _mc75 = _mc;
IC[] _ic73 = _ic;
V k_71 = default;
V x_69 = default;
x_69 = (_argc59 > 4 ? _rest60[0] : V.Undef);
k_71 = Call(S_9, V.Undef, s_66);
a_68 = (a_68 is var _t72 && Truthy(_t72) ? _t72 : ((V)(150D)));
InvokeC(t_65, "to", ref _mc75[0], ((V)(300D)), Call(o_12, V.Undef, NewObj(1).PutK(GetC(k_71, "arm", ref _ic73[11]), a_68).V, (x_69 is var _t74 && Truthy(_t74) ? _t74 : NewObj(0).V)), ((V)("io")));
{
double i_76 = 0;
i_76 = 0D;
while (true) {
if (!(Lt(((V)(i_76)), (n_67 is var _t78 && Truthy(_t78) ? _t78 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_65, "to", ref _mc75[1], ((V)(170D)), NewObj(1).PutK(GetC(k_71, "arm", ref _ic73[13]), ((V)((ToNum(a_68) - 16D)))).V, ((V)("io"))), "to", ref _mc75[2], ((V)(170D)), NewObj(1).PutK(GetC(k_71, "arm", ref _ic73[12]), a_68).V, ((V)("io")));
i_76++;
}
}
return InvokeC(t_65, "to", ref _mc75[3], ((V)(300D)), NewObj(3).PutK(GetC(k_71, "arm", ref _ic73[14]), ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).V, ((V)("io")));
return default;
}, 5, "", true);
eyeRub_28 = Fn((V _arrowThis87, int _argc79, V t_85, V s_86, V _a83, V _a84, V[] _rest80) => {
MC[] _mc91 = _mc;
IC[] _ic90 = _ic;
V k_88 = default;
V h_89 = default;
k_88 = Call(S_9, V.Undef, s_86);
h_89 = Call(hand_10, V.Undef, s_86, ((V)(12D)), ((V)((-20D))));
InvokeC(InvokeC(t_85, "e", ref _mc91[4], ((V)("blink2"))), "to", ref _mc91[5], ((V)(300D)), Call(o_12, V.Undef, h_89, NewObj(2).PutK(GetC(k_88, "arm", ref _ic90[15]), ((V)(20D))).PutK(GetC(k_88, "wink", ref _ic90[16]), ((V)(1D))).V), ((V)("io")));
{
double i_92 = 0;
i_92 = 0D;
while (true) {
if (!((i_92 < 2D))) break;
InvokeC(InvokeC(t_85, "to", ref _mc91[6], ((V)(170D)), NewObj(2).PutK(GetC(k_88, "hx", ref _ic90[22]), Add(GetK(h_89, GetC(k_88, "hx", ref _ic90[21])), ((V)((LtN(s_86, 0D) ? 3D : (-3D)))))).PutK(GetC(k_88, "hy", ref _ic90[24]), ((V)((ToNum(GetK(h_89, GetC(k_88, "hy", ref _ic90[23]))) - 1.5)))).V, ((V)("io"))), "to", ref _mc91[7], ((V)(170D)), NewObj(2).PutK(GetC(k_88, "hx", ref _ic90[18]), GetK(h_89, GetC(k_88, "hx", ref _ic90[17]))).PutK(GetC(k_88, "hy", ref _ic90[20]), GetK(h_89, GetC(k_88, "hy", ref _ic90[19]))).V, ((V)("io")));
i_92++;
}
}
return InvokeC(InvokeC(t_85, "to", ref _mc91[8], ((V)(300D)), NewObj(4).PutK(GetC(k_88, "hx", ref _ic90[25]), ((V)(0D))).PutK(GetC(k_88, "hy", ref _ic90[26]), ((V)(0D))).PutK(GetC(k_88, "arm", ref _ic90[27]), ((V)(0D))).PutK(GetC(k_88, "wink", ref _ic90[28]), ((V)(0D))).V, ((V)("io"))), "e", ref _mc91[9], ((V)("blink")));
return default;
}, 2, "", true);
wobble_29 = Fn((V _arrowThis103, int _argc94, V t_100, V a_101, V ch_102, V _a99, V[] _rest95) => {
return Call(jelly_17, V.Undef, t_100, (a_101 is var _t104 && Truthy(_t104) ? _t104 : ((V)(0.12))), ((V)(3D)), ((V)(300D)), ch_102);
}, 3, "", true);
lookBack_30 = Fn((V _arrowThis113, int _argc105, V t_111, V hold_112, V _a109, V _a110, V[] _rest106) => {
Call(see_18, V.Undef, t_111, ((V)("tail")), ((V)(1D)), (hold_112 is var _t114 && Truthy(_t114) ? _t114 : ((V)(350D))));
return Call(unsee_19, V.Undef, t_111, ((V)(380D)));
return default;
}, 2, "", true);
hop_31 = Fn((V _arrowThis124, int _argc115, V t_121, V h_122, V ev_123, V _a120, V[] _rest116) => {
return Call(jump_14, V.Undef, t_121, Lit(ref _sh[0], _ln[0], (h_122 is var _t125 && Truthy(_t125) ? _t125 : ((V)(6D))), ((V)(140D)), ((V)(190D)), ((V)(0.14)), ((V)(40D)), ev_123));
}, 3, "", true);
tickle_32 = Fn((V _arrowThis134, int _argc126, V t_132, V extra_133, V _a130, V _a131, V[] _rest127) => {
MC[] _mc136 = _mc;
IC[] _ic137 = _ic;
V a_135 = default;
InvokeC(t_132, "to", ref _mc136[10], ((V)(220D)), Call(o_12, V.Undef, Call(both_11, V.Undef, ((V)(8D)), ((V)((-4D)))), Lit(ref _sh[1], _ln[1], ((V)(1D)), ((V)(1D)))), ((V)("io")));
a_135 = GetC(t_132, "t", ref _ic137[29]);
Call(giggle_20, V.Undef, t_132, ((V)(3D)), ((V)(0.9)));
if (Truthy(extra_133)) {
Call(para_23, V.Undef, t_132, a_135, extra_133);
}
return InvokeC(t_132, "to", ref _mc136[11], ((V)(260D)), NOHANDS_13, ((V)("io")));
return default;
}, 2, "", true);
tasteHeart_33 = Fn((V _arrowThis145, int _argc138, V t_144, V _a141, V _a142, V _a143, V[] _rest139) => {
MC[] _mc146 = _mc;
Call(lick_22, V.Undef, t_144, ((V)(2D)));
return InvokeC(InvokeC(InvokeC(InvokeC(t_144, "to", ref _mc146[12], ((V)(220D)), Lit(ref _sh[3], _ln[3], ((V)(1D)), ((V)(1D))), ((V)("io"))), "e", ref _mc146[13], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "wait", ref _mc146[14], ((V)(320D))), "to", ref _mc146[15], ((V)(220D)), Lit(ref _sh[2], _ln[2], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true);
BODY_34 = Lit(ref _sh[22], _ln[22], Lit(ref _sh[5], _ln[5], ((V)(0.6)), Lit(ref _sh[4], _ln[4], ((V)("top corner")), ((V)("Mouth")), ((V)("Back")))), Lit(ref _sh[7], _ln[7], ((V)(0.6)), Lit(ref _sh[6], _ln[6], ((V)("pleats")), ((V)("Mouth")), ((V)("Back")))), Lit(ref _sh[9], _ln[9], ((V)(0.6)), Lit(ref _sh[8], _ln[8], Fn((V _arrowThis154, int _argc147, V s_153, V _a150, V _a151, V _a152, V[] _rest148) => {
return ((V)((GtN(s_153, 0D) ? "Bite mark" : "Left of his icing")));
}, 1, "ear", true), ((V)("Mouth")), ((V)("Back")))), Lit(ref _sh[11], _ln[11], ((V)(1D)), Lit(ref _sh[10], _ln[10], ((V)("fries")), ((V)("Mouth")), ((V)("Box")))), Lit(ref _sh[13], _ln[13], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[12], _ln[12], ((V)("top bun")), ((V)("Mouth")), ((V)("Patty")), ((V)("side")), ((V)("bottom bun")), ((V)("Back")))), Lit(ref _sh[15], _ln[15], ((V)(0.6)), Lit(ref _sh[14], _ln[14], Fn((V _arrowThis162, int _argc155, V s_161, V _a158, V _a159, V _a160, V[] _rest156) => {
return ((V)((GtN(s_161, 0D) ? "Bite mark" : "Left top corner")));
}, 1, "ear", true), ((V)("Mouth")), ((V)("Wrapper")), ((V)("Wrapper (back)")))), Lit(ref _sh[17], _ln[17], ((V)(0.6)), ((V)(1D)), Lit(ref _sh[16], _ln[16], ((V)("Cherry")), ((V)("scoop")), ((V)("Mouth")), ((V)("Cone")), ((V)("cone tip")), ((V)("Cone (back)")))), Lit(ref _sh[19], _ln[19], ((V)(1D)), ((V)(1D)), Lit(ref _sh[18], _ln[18], Fn((V _arrowThis170, int _argc163, V s_169, V _a166, V _a167, V _a168, V[] _rest164) => {
return ((V)((GtN(s_169, 0D) ? "Straw" : "Left of his lid")));
}, 1, "ear", true), ((V)("Lid")), ((V)("Mouth")), ((V)("Pearls")), ((V)("cup bottom")), ((V)("Cup (back)")))), Lit(ref _sh[21], _ln[21], ((V)(1D)), Lit(ref _sh[20], _ln[20], ((V)("Chef hat")), ((V)("side of his hat")), ((V)("Mouth")), ((V)("Back")))));
RE_35 = Lit(ref _sh[162], _ln[162], Lit(ref _sh[30], _ln[30], Fn((V _arrowThis179, int _argc171, V t_177, V s_178, V _a175, V _a176, V[] _rest172) => {
MC[] _mc180 = _mc;
InvokeC(InvokeC(InvokeC(t_177, "to", ref _mc180[16], ((V)(260D)), Lit(ref _sh[24], _ln[24], ((V)(0.3)), ((V)(1D)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc180[17], ((V)(200D))), "to", ref _mc180[18], ((V)(1300D)), Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(giggle_20, V.Undef, t_177, ((V)(2D)), ((V)(0.8)));
return default;
}, 2, "head", true), Fn((V _arrowThis189, int _argc181, V t_187, V s_188, V _a185, V _a186, V[] _rest182) => {
MC[] _mc190 = _mc;
Call(see_18, V.Undef, t_187, ((V)("ear")), s_188, ((V)(150D)));
InvokeC(InvokeC(t_187, "to", ref _mc190[19], ((V)(320D)), Lit(ref _sh[26], _ln[26], ((V)(0.5)), ((V)(0.4))), ((V)("io"))), "to", ref _mc190[20], ((V)(450D)), Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(unsee_19, V.Undef, t_187);
Call(happy_25, V.Undef, t_187, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis199, int _argc191, V t_197, V s_198, V _a195, V _a196, V[] _rest192) => {
MC[] _mc200 = _mc;
InvokeC(t_197, "to", ref _mc200[21], ((V)(150D)), Lit(ref _sh[27], _ln[27], ((V)(0D)), ((V)(0.3))), ((V)("io")));
Call(tasteHeart_33, V.Undef, t_197);
InvokeC(t_197, "to", ref _mc200[22], ((V)(200D)), Lit(ref _sh[28], _ln[28], ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis209, int _argc201, V t_207, V s_208, V _a205, V _a206, V[] _rest202) => {
Call(eyeRub_28, V.Undef, t_207, s_208);
return default;
}, 2, "eye", true), Fn((V _arrowThis218, int _argc210, V t_216, V s_217, V _a214, V _a215, V[] _rest211) => {
Call(leanIn_24, V.Undef, t_216, s_217, Lit(ref _sh[29], _ln[29], ((V)(0.06))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis227, int _argc219, V t_225, V s_226, V _a223, V _a224, V[] _rest220) => {
Call(tickle_32, V.Undef, t_225, Fn((V _arrowThis235, int _argc228, V u_234, V _a231, V _a232, V _a233, V[] _rest229) => {
return Call(jelly_17, V.Undef, u_234, ((V)(0.1)), ((V)(4D)), ((V)(280D)));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis244, int _argc236, V t_242, V s_243, V _a240, V _a241, V[] _rest237) => {
Call(jelly_17, V.Undef, t_242, ((V)(4D)), ((V)(3D)), ((V)(340D)), ((V)("bend")));
Call(see_18, V.Undef, t_242, ((V)("side")), s_243, ((V)(250D)));
Call(unsee_19, V.Undef, t_242, ((V)(350D)));
return default;
}, 2, "side", true), Fn((V _arrowThis253, int _argc245, V t_251, V s_252, V _a249, V _a250, V[] _rest246) => {
MC[] _mc255 = _mc;
IC[] _ic254 = _ic;
Call(see_18, V.Undef, t_251, ((V)("foot")), s_252, ((V)(200D)));
InvokeC(t_251, "to", ref _mc255[23], ((V)(260D)), NewObj(1).PutK(GetC(Call(S_9, V.Undef, s_252), "foot", ref _ic254[30]), ((V)(0D))).V, ((V)("io")));
Call(unsee_19, V.Undef, t_251);
Call(hop_31, V.Undef, t_251, ((V)(4D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis264, int _argc256, V t_262, V s_263, V _a260, V _a261, V[] _rest257) => {
Call(wobble_29, V.Undef, t_262, ((V)(0.14)));
Call(lookBack_30, V.Undef, t_262);
return default;
}, 2, "tail", true)), Lit(ref _sh[39], _ln[39], Fn((V _arrowThis273, int _argc265, V t_271, V s_272, V _a269, V _a270, V[] _rest266) => {
MC[] _mc274 = _mc;
InvokeC(InvokeC(InvokeC(t_271, "e", ref _mc274[24], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(5D))), "to", ref _mc274[25], ((V)(200D)), Lit(ref _sh[32], _ln[32], ((V)(0.35)), ((V)(0.6))), ((V)("io"))), "to", ref _mc274[26], ((V)(300D)), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_271, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis283, int _argc275, V t_281, V s_282, V _a279, V _a280, V[] _rest276) => {
MC[] _mc284 = _mc;
Call(see_18, V.Undef, t_281, ((V)("ear")), s_282, ((V)(100D)));
InvokeC(Invoke(t_281, "osc", ((V)(520D)), ((V)(2D)), Lit(ref _sh[33], _ln[33], ((V)((ToNum(s_282) * 5D)))), Lit(ref _sh[34], _ln[34], ((V)((ToNum(s_282) * 1D)))), ((V)("io"))), "e", ref _mc284[27], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
Call(unsee_19, V.Undef, t_281);
return default;
}, 2, "ear", true), Fn((V _arrowThis293, int _argc285, V t_291, V s_292, V _a289, V _a290, V[] _rest286) => {
MC[] _mc294 = _mc;
InvokeC(t_291, "to", ref _mc294[28], ((V)(150D)), Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_21, V.Undef, t_291, ((V)(3D)));
InvokeC(InvokeC(InvokeC(InvokeC(t_291, "to", ref _mc294[29], ((V)(240D)), Lit(ref _sh[37], _ln[37], ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "e", ref _mc294[30], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D))), "wait", ref _mc294[31], ((V)(300D))), "to", ref _mc294[32], ((V)(200D)), Lit(ref _sh[36], _ln[36], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis303, int _argc295, V t_301, V s_302, V _a299, V _a300, V[] _rest296) => {
Call(eyeRub_28, V.Undef, t_301, s_302);
return default;
}, 2, "eye", true), Fn((V _arrowThis312, int _argc304, V t_310, V s_311, V _a308, V _a309, V[] _rest305) => {
Call(leanIn_24, V.Undef, t_310, s_311, Lit(ref _sh[38], _ln[38], ((V)(0.2))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis321, int _argc313, V t_319, V s_320, V _a317, V _a318, V[] _rest314) => {
MC[] _mc330 = _mc;
Call(tickle_32, V.Undef, t_319, Fn((V _arrowThis329, int _argc322, V u_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return Call(jelly_17, V.Undef, u_328, ((V)(0.09)), ((V)(4D)), ((V)(260D)));
}, 1, "", true));
InvokeC(t_319, "e", ref _mc330[33], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis339, int _argc331, V t_337, V s_338, V _a335, V _a336, V[] _rest332) => {
MC[] _mc340 = _mc;
Call(jelly_17, V.Undef, t_337, ((V)(3D)), ((V)(3D)), ((V)(320D)), ((V)("bend")));
InvokeC(t_337, "e", ref _mc340[34], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(2D)));
Call(see_18, V.Undef, t_337, ((V)("side")), s_338, ((V)(200D)));
Call(unsee_19, V.Undef, t_337, ((V)(320D)));
return default;
}, 2, "side", true), Fn((V _arrowThis349, int _argc341, V t_347, V s_348, V _a345, V _a346, V[] _rest342) => {
Call(hop_31, V.Undef, t_347, ((V)(5D)), Arr(Arr(((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis358, int _argc350, V t_356, V s_357, V _a354, V _a355, V[] _rest351) => {
MC[] _mc359 = _mc;
InvokeC(t_356, "e", ref _mc359[35], ((V)("emit")), ((V)("steam")), ((V)("head")), ((V)(3D)));
Call(lookBack_30, V.Undef, t_356);
return default;
}, 2, "tail", true)), Lit(ref _sh[48], _ln[48], Fn((V _arrowThis368, int _argc360, V t_366, V s_367, V _a364, V _a365, V[] _rest361) => {
MC[] _mc369 = _mc;
InvokeC(t_366, "e", ref _mc369[36], ((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(4D)));
Call(see_18, V.Undef, t_366, ((V)("head")), s_367, ((V)(200D)));
Call(unsee_19, V.Undef, t_366, ((V)(300D)));
Call(giggle_20, V.Undef, t_366, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis378, int _argc370, V t_376, V s_377, V _a374, V _a375, V[] _rest371) => {
MC[] _mc379 = _mc;
if (GtN(s_377, 0D)) {
Call(see_18, V.Undef, t_376, ((V)("ear")), s_377, ((V)(100D)));
InvokeC(t_376, "to", ref _mc379[37], ((V)(220D)), Lit(ref _sh[40], _ln[40], ((V)(0.45)), ((V)(0.3)), ((V)(0.4))), ((V)("io")));
Call(armUp_27, V.Undef, t_376, ((V)(1D)), ((V)(2D)), ((V)(132D)));
Call(unsee_19, V.Undef, t_376);
InvokeC(InvokeC(t_376, "to", ref _mc379[38], ((V)(250D)), Lit(ref _sh[41], _ln[41], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc379[39], ((V)(250D)));
} else {
Call(see_18, V.Undef, t_376, ((V)("ear")), s_377, ((V)(150D)));
Call(unsee_19, V.Undef, t_376);
Call(giggle_20, V.Undef, t_376, ((V)(2D)));
}
return default;
}, 2, "ear", true), Fn((V _arrowThis388, int _argc380, V t_386, V s_387, V _a384, V _a385, V[] _rest381) => {
MC[] _mc389 = _mc;
InvokeC(t_386, "to", ref _mc389[40], ((V)(150D)), Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_21, V.Undef, t_386, ((V)(2D)));
Call(tasteHeart_33, V.Undef, t_386);
return default;
}, 2, "nose", true), Fn((V _arrowThis398, int _argc390, V t_396, V s_397, V _a394, V _a395, V[] _rest391) => {
Call(eyeRub_28, V.Undef, t_396, s_397);
return default;
}, 2, "eye", true), Fn((V _arrowThis407, int _argc399, V t_405, V s_406, V _a403, V _a404, V[] _rest400) => {
Call(leanIn_24, V.Undef, t_405, s_406);
return default;
}, 2, "cheek", true), Fn((V _arrowThis416, int _argc408, V t_414, V s_415, V _a412, V _a413, V[] _rest409) => {
Call(tickle_32, V.Undef, t_414, Fn((V _arrowThis424, int _argc417, V u_423, V _a420, V _a421, V _a422, V[] _rest418) => {
return Call(swing_16, V.Undef, u_423, ((V)(900D)), ((V)(3D)), Lit(ref _sh[43], _ln[43], ((V)(8D)), ((V)(2D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis433, int _argc425, V t_431, V s_432, V _a429, V _a430, V[] _rest426) => {
MC[] _mc435 = _mc;
double d_434 = 0;
d_434 = (-ToNum(s_432));
InvokeC(InvokeC(InvokeC(InvokeC(t_431, "to", ref _mc435[41], ((V)(420D)), Lit(ref _sh[47], _ln[47], ((V)((d_434 * 6D))), ((V)((d_434 * 24D))), ((V)(0.6))), ((V)("io"))), "to", ref _mc435[42], ((V)(380D)), Lit(ref _sh[46], _ln[46], ((V)((d_434 * 18D)))), ((V)("io"))), "to", ref _mc435[43], ((V)(520D)), Lit(ref _sh[45], _ln[45], ((V)(0D)), ((V)(((-d_434) * 3D))), ((V)(0D))), ((V)("io"))), "to", ref _mc435[44], ((V)(260D)), Lit(ref _sh[44], _ln[44], ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_431, ((V)(2D)));
return default;
}, 2, "side", true), Fn((V _arrowThis444, int _argc436, V t_442, V s_443, V _a440, V _a441, V[] _rest437) => {
Call(hop_31, V.Undef, t_442, ((V)(6D)), Arr(Arr(((V)("emit")), ((V)("sprinkle")), ((V)("head")), ((V)(4D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis453, int _argc445, V t_451, V s_452, V _a449, V _a450, V[] _rest446) => {
MC[] _mc454 = _mc;
InvokeC(t_451, "e", ref _mc454[45], ((V)("emit")), ((V)("sprinkle")), ((V)("body")), ((V)(3D)));
Call(lookBack_30, V.Undef, t_451);
return default;
}, 2, "tail", true)), Lit(ref _sh[67], _ln[67], Fn((V _arrowThis463, int _argc455, V t_461, V s_462, V _a459, V _a460, V[] _rest456) => {
MC[] _mc464 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_461, "to", ref _mc464[46], ((V)(120D)), Lit(ref _sh[52], _ln[52], ((V)(12D)), ((V)(12D)), ((V)(0.6))), ((V)("o"))), "to", ref _mc464[47], ((V)(160D)), Lit(ref _sh[51], _ln[51], ((V)((-16D))), ((V)((-16D))), ((V)((-0.1)))), ((V)("o"))), "e", ref _mc464[48], ((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(5D))), "to", ref _mc464[49], ((V)(240D)), Lit(ref _sh[50], _ln[50], ((V)(3D)), ((V)(3D)), ((V)(0.03))), ((V)("io"))), "to", ref _mc464[50], ((V)(240D)), Lit(ref _sh[49], _ln[49], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_461, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis473, int _argc465, V t_471, V s_472, V _a469, V _a470, V[] _rest466) => {
MC[] _mc476 = _mc;
IC[] _ic475 = _ic;
V a_474 = default;
a_474 = GetC(t_471, "t", ref _ic475[31]);
InvokeC(InvokeC(t_471, "to", ref _mc476[51], ((V)(500D)), Lit(ref _sh[54], _ln[54], ((V)(1.3))), ((V)("io"))), "to", ref _mc476[52], ((V)(500D)), Lit(ref _sh[53], _ln[53], ((V)(0D))), ((V)("io")));
Call(para_23, V.Undef, t_471, a_474, Fn((V _arrowThis484, int _argc477, V u_483, V _a480, V _a481, V _a482, V[] _rest478) => {
Call(see_18, V.Undef, u_483, ((V)("ear")), s_472, ((V)(120D)));
Call(unsee_19, V.Undef, u_483);
return default;
}, 1, "", true));
Call(giggle_20, V.Undef, t_471, ((V)(2D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis493, int _argc485, V t_491, V s_492, V _a489, V _a490, V[] _rest486) => {
MC[] _mc494 = _mc;
InvokeC(t_491, "to", ref _mc494[53], ((V)(150D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_21, V.Undef, t_491, ((V)(3D)));
InvokeC(InvokeC(InvokeC(t_491, "to", ref _mc494[54], ((V)(260D)), Lit(ref _sh[57], _ln[57], ((V)(1D)), ((V)(1D)), ((V)(0.3)), ((V)(0D))), ((V)("io"))), "wait", ref _mc494[55], ((V)(300D))), "to", ref _mc494[56], ((V)(220D)), Lit(ref _sh[56], _ln[56], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis503, int _argc495, V t_501, V s_502, V _a499, V _a500, V[] _rest496) => {
Call(eyeRub_28, V.Undef, t_501, s_502);
return default;
}, 2, "eye", true), Fn((V _arrowThis512, int _argc504, V t_510, V s_511, V _a508, V _a509, V[] _rest505) => {
Call(leanIn_24, V.Undef, t_510, s_511, Lit(ref _sh[58], _ln[58], ((V)(((-ToNum(s_511)) * 6D))), ((V)(((-ToNum(s_511)) * 6D)))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis521, int _argc513, V t_519, V s_520, V _a517, V _a518, V[] _rest514) => {
Call(tickle_32, V.Undef, t_519, Fn((V _arrowThis529, int _argc522, V u_528, V _a525, V _a526, V _a527, V[] _rest523) => {
MC[] _mc530 = _mc;
return InvokeC(InvokeC(u_528, "to", ref _mc530[57], ((V)(500D)), Lit(ref _sh[60], _ln[60], ((V)(1D))), ((V)("io"))), "to", ref _mc530[58], ((V)(500D)), Lit(ref _sh[59], _ln[59], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis539, int _argc531, V t_537, V s_538, V _a535, V _a536, V[] _rest532) => {
MC[] _mc542 = _mc;
IC[] _ic541 = _ic;
V a_540 = default;
a_540 = GetC(t_537, "t", ref _ic541[32]);
InvokeC(InvokeC(InvokeC(t_537, "to", ref _mc542[59], ((V)(300D)), Lit(ref _sh[63], _ln[63], ((V)(((-ToNum(s_538)) * 14D))), ((V)(((-ToNum(s_538)) * 14D)))), ((V)("io"))), "to", ref _mc542[60], ((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)((ToNum(s_538) * 6D))), ((V)((ToNum(s_538) * 6D)))), ((V)("io"))), "to", ref _mc542[61], ((V)(300D)), Lit(ref _sh[61], _ln[61], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(para_23, V.Undef, t_537, a_540, Fn((V _arrowThis550, int _argc543, V u_549, V _a546, V _a547, V _a548, V[] _rest544) => {
Call(see_18, V.Undef, u_549, ((V)("side")), s_538, ((V)(200D)));
Call(unsee_19, V.Undef, u_549, ((V)(300D)));
return default;
}, 1, "", true));
return default;
}, 2, "side", true), Fn((V _arrowThis559, int _argc551, V t_557, V s_558, V _a555, V _a556, V[] _rest552) => {
Call(hop_31, V.Undef, t_557, ((V)(7D)), Arr(Arr(((V)("emit")), ((V)("salt")), ((V)("head")), ((V)(4D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis568, int _argc560, V t_566, V s_567, V _a564, V _a565, V[] _rest561) => {
MC[] _mc569 = _mc;
InvokeC(Invoke(t_566, "osc", ((V)(420D)), ((V)(3D)), Lit(ref _sh[65], _ln[65], ((V)(5D)), ((V)((-5D)))), Lit(ref _sh[66], _ln[66], ((V)((-5D))), ((V)(5D))), ((V)("io"))), "to", ref _mc569[62], ((V)(150D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(lookBack_30, V.Undef, t_566);
return default;
}, 2, "tail", true)), Lit(ref _sh[86], _ln[86], Fn((V _arrowThis578, int _argc570, V t_576, V s_577, V _a574, V _a575, V[] _rest571) => {
MC[] _mc579 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_576, "to", ref _mc579[63], ((V)(120D)), Lit(ref _sh[70], _ln[70], ((V)(0.2)), ((V)(0.3))), ((V)("o"))), "e", ref _mc579[64], ((V)("emit")), ((V)("note")), ((V)("head")), ((V)(1D))), "to", ref _mc579[65], ((V)(160D)), Lit(ref _sh[69], _ln[69], ((V)((-0.08))), ((V)(0.5)), ((V)(0D))), ((V)("o"))), "to", ref _mc579[66], ((V)(300D)), Lit(ref _sh[68], _ln[68], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_576, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis588, int _argc580, V t_586, V s_587, V _a584, V _a585, V[] _rest581) => {
MC[] _mc589 = _mc;
Call(see_18, V.Undef, t_586, ((V)("ear")), s_587, ((V)(100D)));
InvokeC(InvokeC(InvokeC(t_586, "to", ref _mc589[67], ((V)(240D)), Lit(ref _sh[73], _ln[73], ((V)((ToNum(s_587) * 0.9)))), ((V)("o"))), "to", ref _mc589[68], ((V)(260D)), Lit(ref _sh[72], _ln[72], ((V)(((-ToNum(s_587)) * 0.3)))), ((V)("io"))), "to", ref _mc589[69], ((V)(240D)), Lit(ref _sh[71], _ln[71], ((V)(0D))), ((V)("io")));
Call(unsee_19, V.Undef, t_586);
return default;
}, 2, "ear", true), Fn((V _arrowThis598, int _argc590, V t_596, V s_597, V _a594, V _a595, V[] _rest591) => {
MC[] _mc599 = _mc;
InvokeC(t_596, "to", ref _mc599[70], ((V)(150D)), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_21, V.Undef, t_596, ((V)(2D)));
Call(tasteHeart_33, V.Undef, t_596);
return default;
}, 2, "nose", true), Fn((V _arrowThis608, int _argc600, V t_606, V s_607, V _a604, V _a605, V[] _rest601) => {
Call(eyeRub_28, V.Undef, t_606, s_607);
return default;
}, 2, "eye", true), Fn((V _arrowThis617, int _argc609, V t_615, V s_616, V _a613, V _a614, V[] _rest610) => {
Call(leanIn_24, V.Undef, t_615, s_616);
return default;
}, 2, "cheek", true), Fn((V _arrowThis626, int _argc618, V t_624, V s_625, V _a622, V _a623, V[] _rest619) => {
Call(tickle_32, V.Undef, t_624, Fn((V _arrowThis634, int _argc627, V u_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc635 = _mc;
return InvokeC(Invoke(u_633, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[76], _ln[76], ((V)(0.6))), Lit(ref _sh[77], _ln[77], ((V)((-0.6)))), ((V)("io"))), "to", ref _mc635[71], ((V)(150D)), Lit(ref _sh[75], _ln[75], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis644, int _argc636, V t_642, V s_643, V _a640, V _a641, V[] _rest637) => {
MC[] _mc645 = _mc;
InvokeC(t_642, "to", ref _mc645[72], ((V)(200D)), Lit(ref _sh[78], _ln[78], ((V)(((-ToNum(s_643)) * 0.9))), ((V)(0.5))), ((V)("o")));
Call(see_18, V.Undef, t_642, ((V)("side")), s_643, ((V)(100D)));
InvokeC(InvokeC(t_642, "to", ref _mc645[73], ((V)(300D)), Call(o_12, V.Undef, Call(both_11, V.Undef, ((V)(9D)), ((V)(2D))), Lit(ref _sh[80], _ln[80], ((V)(((-ToNum(s_643)) * 0.4))))), ((V)("io"))), "to", ref _mc645[74], ((V)(300D)), Call(o_12, V.Undef, NOHANDS_13, Lit(ref _sh[79], _ln[79], ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(unsee_19, V.Undef, t_642, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis654, int _argc646, V t_652, V s_653, V _a650, V _a651, V[] _rest647) => {
Call(jump_14, V.Undef, t_652, Lit(ref _sh[83], _ln[83], ((V)(7D)), ((V)(140D)), ((V)(200D)), ((V)(0.14)), ((V)(40D)), Lit(ref _sh[81], _ln[81], ((V)(0.5))), Lit(ref _sh[82], _ln[82], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis663, int _argc655, V t_661, V s_662, V _a659, V _a660, V[] _rest656) => {
MC[] _mc664 = _mc;
InvokeC(InvokeC(t_661, "to", ref _mc664[75], ((V)(160D)), Lit(ref _sh[85], _ln[85], ((V)(0.4))), ((V)("o"))), "to", ref _mc664[76], ((V)(260D)), Lit(ref _sh[84], _ln[84], ((V)(0D))), ((V)("io")));
Call(lookBack_30, V.Undef, t_661);
return default;
}, 2, "tail", true)), Lit(ref _sh[106], _ln[106], Fn((V _arrowThis673, int _argc665, V t_671, V s_672, V _a669, V _a670, V[] _rest666) => {
MC[] _mc674 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_671, "to", ref _mc674[77], ((V)(80D)), Lit(ref _sh[88], _ln[88], ((V)(1.2))), ((V)("o"))), "e", ref _mc674[78], ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc674[79], ((V)(200D))), "to", ref _mc674[80], ((V)(300D)), Lit(ref _sh[87], _ln[87], ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_671, ((V)(1D)));
return default;
}, 2, "head", true), Fn((V _arrowThis683, int _argc675, V t_681, V s_682, V _a679, V _a680, V[] _rest676) => {
MC[] _mc684 = _mc;
if (GtN(s_682, 0D)) {
Call(see_18, V.Undef, t_681, ((V)("ear")), s_682, ((V)(100D)));
InvokeC(t_681, "to", ref _mc684[81], ((V)(220D)), Lit(ref _sh[89], _ln[89], ((V)(0.4)), ((V)(0.3))), ((V)("io")));
Call(armUp_27, V.Undef, t_681, ((V)(1D)), ((V)(2D)), ((V)(132D)));
Call(unsee_19, V.Undef, t_681);
InvokeC(InvokeC(t_681, "to", ref _mc684[82], ((V)(250D)), Lit(ref _sh[90], _ln[90], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc684[83], ((V)(200D)));
} else {
InvokeC(InvokeC(InvokeC(t_681, "to", ref _mc684[84], ((V)(80D)), Lit(ref _sh[92], _ln[92], ((V)(1D))), ((V)("o"))), "wait", ref _mc684[85], ((V)(150D))), "to", ref _mc684[86], ((V)(300D)), Lit(ref _sh[91], _ln[91], ((V)(0D))), ((V)("io")));
Call(see_18, V.Undef, t_681, ((V)("ear")), s_682, ((V)(150D)));
Call(unsee_19, V.Undef, t_681);
}
return default;
}, 2, "ear", true), Fn((V _arrowThis693, int _argc685, V t_691, V s_692, V _a689, V _a690, V[] _rest686) => {
MC[] _mc694 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_691, "to", ref _mc694[87], ((V)(150D)), Lit(ref _sh[96], _ln[96], ((V)(0D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc694[88], ((V)(700D)), Lit(ref _sh[95], _ln[95], ((V)(0.45)), ((V)(0.8)), ((V)(0.05)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc694[89], ((V)(300D))), "to", ref _mc694[90], ((V)(140D)), Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)((-0.05))), ((V)(1D)), ((V)(0D))), ((V)("o"))), "to", ref _mc694[91], ((V)(300D)), Lit(ref _sh[93], _ln[93], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis703, int _argc695, V t_701, V s_702, V _a699, V _a700, V[] _rest696) => {
Call(eyeRub_28, V.Undef, t_701, s_702);
return default;
}, 2, "eye", true), Fn((V _arrowThis712, int _argc704, V t_710, V s_711, V _a708, V _a709, V[] _rest705) => {
MC[] _mc713 = _mc;
Call(leanIn_24, V.Undef, t_710, s_711, Lit(ref _sh[97], _ln[97], ((V)(0.3))));
InvokeC(t_710, "to", ref _mc713[92], ((V)(250D)), Lit(ref _sh[98], _ln[98], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis722, int _argc714, V t_720, V s_721, V _a718, V _a719, V[] _rest715) => {
Call(tickle_32, V.Undef, t_720, Fn((V _arrowThis730, int _argc723, V u_729, V _a726, V _a727, V _a728, V[] _rest724) => {
MC[] _mc731 = _mc;
return InvokeC(InvokeC(u_729, "to", ref _mc731[93], ((V)(600D)), Lit(ref _sh[100], _ln[100], ((V)(0.5))), ((V)("io"))), "to", ref _mc731[94], ((V)(400D)), Lit(ref _sh[99], _ln[99], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis740, int _argc732, V t_738, V s_739, V _a736, V _a737, V[] _rest733) => {
MC[] _mc741 = _mc;
Call(jelly_17, V.Undef, t_738, ((V)(3D)), ((V)(2D)), ((V)(300D)), ((V)("bend")));
InvokeC(InvokeC(t_738, "to", ref _mc741[95], ((V)(80D)), Lit(ref _sh[102], _ln[102], ((V)(1D))), ((V)("o"))), "to", ref _mc741[96], ((V)(300D)), Lit(ref _sh[101], _ln[101], ((V)(0D))), ((V)("io")));
Call(see_18, V.Undef, t_738, ((V)("side")), s_739, ((V)(200D)));
Call(unsee_19, V.Undef, t_738, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis750, int _argc742, V t_748, V s_749, V _a746, V _a747, V[] _rest743) => {
Call(hop_31, V.Undef, t_748, ((V)(5D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis759, int _argc751, V t_757, V s_758, V _a755, V _a756, V[] _rest752) => {
MC[] _mc760 = _mc;
InvokeC(InvokeC(t_757, "to", ref _mc760[97], ((V)(200D)), Lit(ref _sh[104], _ln[104], ((V)(0.35))), ((V)("o"))), "to", ref _mc760[98], ((V)(260D)), Lit(ref _sh[103], _ln[103], ((V)(0.1))), ((V)("io")));
Call(lookBack_30, V.Undef, t_757, ((V)(250D)));
InvokeC(t_757, "to", ref _mc760[99], ((V)(260D)), Lit(ref _sh[105], _ln[105], ((V)(0D))), ((V)("io")));
return default;
}, 2, "tail", true)), Lit(ref _sh[127], _ln[127], Fn((V _arrowThis769, int _argc761, V t_767, V s_768, V _a765, V _a766, V[] _rest762) => {
MC[] _mc770 = _mc;
InvokeC(InvokeC(t_767, "to", ref _mc770[100], ((V)(150D)), Lit(ref _sh[108], _ln[108], ((V)(1D))), ((V)("o"))), "to", ref _mc770[101], ((V)(280D)), Lit(ref _sh[107], _ln[107], ((V)(0D))), ((V)("i")));
Call(see_18, V.Undef, t_767, ((V)("head")), s_768, ((V)(150D)));
Call(unsee_19, V.Undef, t_767);
Call(giggle_20, V.Undef, t_767, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis779, int _argc771, V t_777, V s_778, V _a775, V _a776, V[] _rest772) => {
Call(see_18, V.Undef, t_777, ((V)("ear")), s_778, ((V)(100D)));
Invoke(t_777, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[109], _ln[109], ((V)(1D)), ((V)((ToNum(s_778) * 3D)))), Lit(ref _sh[110], _ln[110], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(unsee_19, V.Undef, t_777);
return default;
}, 2, "ear", true), Fn((V _arrowThis788, int _argc780, V t_786, V s_787, V _a784, V _a785, V[] _rest781) => {
MC[] _mc789 = _mc;
InvokeC(t_786, "to", ref _mc789[102], ((V)(150D)), Lit(ref _sh[111], _ln[111], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(lick_22, V.Undef, t_786, ((V)(2D)));
InvokeC(t_786, "to", ref _mc789[103], ((V)(150D)), Lit(ref _sh[112], _ln[112], ((V)(0.4))), ((V)("io")));
Call(shake_15, V.Undef, t_786, Lit(ref _sh[113], _ln[113], ((V)(70D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(0.7)), ((V)(0.35))), ((V)(0.1)), ((V)(2D)), ((V)(0D)), ((V)(0.5))));
InvokeC(InvokeC(t_786, "to", ref _mc789[104], ((V)(260D)), Lit(ref _sh[114], _ln[114], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc789[105], ((V)(200D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis798, int _argc790, V t_796, V s_797, V _a794, V _a795, V[] _rest791) => {
Call(eyeRub_28, V.Undef, t_796, s_797);
return default;
}, 2, "eye", true), Fn((V _arrowThis807, int _argc799, V t_805, V s_806, V _a803, V _a804, V[] _rest800) => {
MC[] _mc808 = _mc;
Call(leanIn_24, V.Undef, t_805, s_806, Lit(ref _sh[115], _ln[115], ((V)(0.6))));
InvokeC(t_805, "to", ref _mc808[106], ((V)(200D)), Lit(ref _sh[116], _ln[116], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis817, int _argc809, V t_815, V s_816, V _a813, V _a814, V[] _rest810) => {
Call(tickle_32, V.Undef, t_815, Fn((V _arrowThis825, int _argc818, V u_824, V _a821, V _a822, V _a823, V[] _rest819) => {
return Invoke(u_824, "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[117], _ln[117], ((V)(1D))), Lit(ref _sh[118], _ln[118], ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis834, int _argc826, V t_832, V s_833, V _a830, V _a831, V[] _rest827) => {
MC[] _mc836 = _mc;
double d_835 = 0;
d_835 = (-ToNum(s_833));
InvokeC(InvokeC(InvokeC(t_832, "to", ref _mc836[107], ((V)(260D)), Lit(ref _sh[121], _ln[121], ((V)((d_835 * 9D))), ((V)(1D))), ((V)("o"))), "to", ref _mc836[108], ((V)(320D)), Lit(ref _sh[120], _ln[120], ((V)(((-d_835) * 4D))), ((V)(0.3))), ((V)("io"))), "to", ref _mc836[109], ((V)(300D)), Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(see_18, V.Undef, t_832, ((V)("side")), s_833, ((V)(200D)));
Call(unsee_19, V.Undef, t_832, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis845, int _argc837, V t_843, V s_844, V _a841, V _a842, V[] _rest838) => {
Call(jump_14, V.Undef, t_843, Lit(ref _sh[124], _ln[124], ((V)(5D)), ((V)(140D)), ((V)(180D)), ((V)(0.12)), ((V)(35D)), Lit(ref _sh[122], _ln[122], ((V)(0.6))), Lit(ref _sh[123], _ln[123], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis854, int _argc846, V t_852, V s_853, V _a850, V _a851, V[] _rest847) => {
Invoke(t_852, "osc", ((V)(360D)), ((V)(2D)), Lit(ref _sh[125], _ln[125], ((V)(1D))), Lit(ref _sh[126], _ln[126], ((V)(0D))), ((V)("io")));
Call(lookBack_30, V.Undef, t_852);
return default;
}, 2, "tail", true)), Lit(ref _sh[151], _ln[151], Fn((V _arrowThis863, int _argc855, V t_861, V s_862, V _a859, V _a860, V[] _rest856) => {
MC[] _mc864 = _mc;
InvokeC(InvokeC(InvokeC(t_861, "to", ref _mc864[110], ((V)(90D)), Lit(ref _sh[129], _ln[129], ((V)(1.1)), ((V)(1.6))), ((V)("o"))), "wait", ref _mc864[111], ((V)(200D))), "to", ref _mc864[112], ((V)(400D)), Lit(ref _sh[128], _ln[128], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_20, V.Undef, t_861, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis873, int _argc865, V t_871, V s_872, V _a869, V _a870, V[] _rest866) => {
MC[] _mc874 = _mc;
Call(see_18, V.Undef, t_871, ((V)("ear")), s_872, ((V)(100D)));
if (GtN(s_872, 0D)) {
InvokeC(InvokeC(t_871, "to", ref _mc874[113], ((V)(500D)), Lit(ref _sh[131], _ln[131], ((V)(1.6))), ((V)("io"))), "to", ref _mc874[114], ((V)(400D)), Lit(ref _sh[130], _ln[130], ((V)(0D))), ((V)("io")));
} else {
InvokeC(InvokeC(t_871, "to", ref _mc874[115], ((V)(400D)), Lit(ref _sh[133], _ln[133], ((V)((-1.5)))), ((V)("io"))), "to", ref _mc874[116], ((V)(400D)), Lit(ref _sh[132], _ln[132], ((V)(0D))), ((V)("io")));
}
Call(unsee_19, V.Undef, t_871);
if (GtN(s_872, 0D)) {
Call(giggle_20, V.Undef, t_871, ((V)(2D)));
}
return default;
}, 2, "ear", true), Fn((V _arrowThis883, int _argc875, V t_881, V s_882, V _a879, V _a880, V[] _rest876) => {
MC[] _mc884 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_881, "to", ref _mc884[117], ((V)(150D)), Lit(ref _sh[136], _ln[136], ((V)(0D)), ((V)(0.2))), ((V)("io"))), "to", ref _mc884[118], ((V)(300D)), Lit(ref _sh[135], _ln[135], ((V)(1D)), ((V)(0.5))), ((V)("io"))), "wait", ref _mc884[119], ((V)(700D))), "to", ref _mc884[120], ((V)(200D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(1D))), ((V)("io"))), "e", ref _mc884[121], ((V)("gulp")));
InvokeC(InvokeC(InvokeC(t_881, "to", ref _mc884[122], ((V)(260D)), Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(1D)), ((V)(1.2)), ((V)(0D))), ((V)("io"))), "wait", ref _mc884[123], ((V)(400D))), "to", ref _mc884[124], ((V)(300D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis893, int _argc885, V t_891, V s_892, V _a889, V _a890, V[] _rest886) => {
Call(eyeRub_28, V.Undef, t_891, s_892);
return default;
}, 2, "eye", true), Fn((V _arrowThis902, int _argc894, V t_900, V s_901, V _a898, V _a899, V[] _rest895) => {
MC[] _mc903 = _mc;
Call(leanIn_24, V.Undef, t_900, s_901, Lit(ref _sh[139], _ln[139], ((V)((ToNum(s_901) * 1D)))));
InvokeC(t_900, "to", ref _mc903[125], ((V)(200D)), Lit(ref _sh[140], _ln[140], ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis912, int _argc904, V t_910, V s_911, V _a908, V _a909, V[] _rest905) => {
Call(tickle_32, V.Undef, t_910, Fn((V _arrowThis920, int _argc913, V u_919, V _a916, V _a917, V _a918, V[] _rest914) => {
MC[] _mc921 = _mc;
return InvokeC(InvokeC(u_919, "to", ref _mc921[126], ((V)(300D)), Lit(ref _sh[142], _ln[142], ((V)(1.4)), ((V)(1.5))), ((V)("o"))), "to", ref _mc921[127], ((V)(700D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis930, int _argc922, V t_928, V s_929, V _a926, V _a927, V[] _rest923) => {
MC[] _mc931 = _mc;
InvokeC(InvokeC(InvokeC(t_928, "to", ref _mc931[128], ((V)(300D)), Lit(ref _sh[145], _ln[145], ((V)(((-ToNum(s_929)) * 2.2)))), ((V)("o"))), "to", ref _mc931[129], ((V)(500D)), Lit(ref _sh[144], _ln[144], ((V)((ToNum(s_929) * 0.8)))), ((V)("io"))), "to", ref _mc931[130], ((V)(400D)), Lit(ref _sh[143], _ln[143], ((V)(0D))), ((V)("io")));
Call(see_18, V.Undef, t_928, ((V)("side")), s_929, ((V)(150D)));
Call(unsee_19, V.Undef, t_928, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis940, int _argc932, V t_938, V s_939, V _a936, V _a937, V[] _rest933) => {
Call(jump_14, V.Undef, t_938, Lit(ref _sh[148], _ln[148], ((V)(6D)), ((V)(140D)), ((V)(190D)), ((V)(0.12)), ((V)(35D)), Lit(ref _sh[146], _ln[146], ((V)(1.5))), Lit(ref _sh[147], _ln[147], ((V)(0D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis949, int _argc941, V t_947, V s_948, V _a945, V _a946, V[] _rest942) => {
MC[] _mc950 = _mc;
InvokeC(InvokeC(t_947, "to", ref _mc950[131], ((V)(300D)), Lit(ref _sh[150], _ln[150], ((V)(1.5))), ((V)("io"))), "to", ref _mc950[132], ((V)(300D)), Lit(ref _sh[149], _ln[149], ((V)(0D))), ((V)("io")));
Call(lookBack_30, V.Undef, t_947);
return default;
}, 2, "tail", true)), Lit(ref _sh[161], _ln[161], Fn((V _arrowThis959, int _argc951, V t_957, V s_958, V _a955, V _a956, V[] _rest952) => {
MC[] _mc960 = _mc;
InvokeC(Invoke(InvokeC(t_957, "to", ref _mc960[133], ((V)(300D)), Call(o_12, V.Undef, Call(both_11, V.Undef, ((V)((-4D))), ((V)((-30D)))), Lit(ref _sh[155], _ln[155], ((V)(150D)), ((V)(150D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[153], _ln[153], ((V)(140D)), ((V)(140D))), Lit(ref _sh[154], _ln[154], ((V)(154D)), ((V)(154D))), ((V)("io"))), "to", ref _mc960[134], ((V)(320D)), Call(o_12, V.Undef, NOHANDS_13, Lit(ref _sh[152], _ln[152], ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
Call(happy_25, V.Undef, t_957, ((V)(1D)));
return default;
}, 2, "head", true), Fn((V _arrowThis969, int _argc961, V t_967, V s_968, V _a965, V _a966, V[] _rest962) => {
MC[] _mc972 = _mc;
IC[] _ic971 = _ic;
V k_970 = default;
k_970 = Call(S_9, V.Undef, s_968);
Call(see_18, V.Undef, t_967, ((V)("ear")), s_968, ((V)(80D)));
InvokeC(t_967, "to", ref _mc972[135], ((V)(260D)), NewObj(1).PutK(GetC(k_970, "ear", ref _ic971[33]), ((V)((-18D)))).V, ((V)("o")));
Call(armUp_27, V.Undef, t_967, s_968, ((V)(1D)), ((V)(145D)), NewObj(1).PutK(GetC(k_970, "ear", ref _ic971[34]), ((V)(0D))).V);
Call(unsee_19, V.Undef, t_967);
return default;
}, 2, "ear", true), Fn((V _arrowThis981, int _argc973, V t_979, V s_980, V _a977, V _a978, V[] _rest974) => {
MC[] _mc982 = _mc;
InvokeC(t_979, "to", ref _mc982[136], ((V)(150D)), Lit(ref _sh[156], _ln[156], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(lick_22, V.Undef, t_979, ((V)(1D)));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_979, "to", ref _mc982[137], ((V)(400D)), Lit(ref _sh[160], _ln[160], ((V)(0.85)), ((V)(6D)), ((V)(0.1))), ((V)("io"))), "wait", ref _mc982[138], ((V)(300D))), "to", ref _mc982[139], ((V)(140D)), Lit(ref _sh[159], _ln[159], ((V)(0.3)), ((V)(0.5))), ((V)("o"))), "to", ref _mc982[140], ((V)(260D)), Lit(ref _sh[158], _ln[158], ((V)(80D)), ((V)(0.2)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "e", ref _mc982[141], ((V)("emit")), ((V)("spark")), ((V)("pawR")), ((V)(3D))), "wait", ref _mc982[142], ((V)(250D))), "to", ref _mc982[143], ((V)(300D)), Lit(ref _sh[157], _ln[157], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis991, int _argc983, V t_989, V s_990, V _a987, V _a988, V[] _rest984) => {
Call(eyeRub_28, V.Undef, t_989, s_990);
return default;
}, 2, "eye", true), Fn((V _arrowThis1000, int _argc992, V t_998, V s_999, V _a996, V _a997, V[] _rest993) => {
Call(leanIn_24, V.Undef, t_998, s_999);
return default;
}, 2, "cheek", true), Fn((V _arrowThis1009, int _argc1001, V t_1007, V s_1008, V _a1005, V _a1006, V[] _rest1002) => {
MC[] _mc1010 = _mc;
InvokeC(t_1007, "e", ref _mc1010[144], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
Call(tickle_32, V.Undef, t_1007);
return default;
}, 2, "belly", true), Fn((V _arrowThis1019, int _argc1011, V t_1017, V s_1018, V _a1015, V _a1016, V[] _rest1012) => {
MC[] _mc1021 = _mc;
IC[] _ic1022 = _ic;
V k_1020 = default;
Call(jelly_17, V.Undef, t_1017, ((V)(3D)), ((V)(2D)), ((V)(300D)), ((V)("bend")));
InvokeC(t_1017, "e", ref _mc1021[145], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
k_1020 = Call(S_9, V.Undef, s_1018);
InvokeC(Invoke(InvokeC(t_1017, "to", ref _mc1021[146], ((V)(260D)), NewObj(1).PutK(GetC(k_1020, "arm", ref _ic1022[38]), ((V)(40D))).V, ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(k_1020, "arm", ref _ic1022[36]), ((V)(20D))).V, NewObj(1).PutK(GetC(k_1020, "arm", ref _ic1022[37]), ((V)(40D))).V, ((V)("io"))), "to", ref _mc1021[147], ((V)(260D)), NewObj(1).PutK(GetC(k_1020, "arm", ref _ic1022[35]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1031, int _argc1023, V t_1029, V s_1030, V _a1027, V _a1028, V[] _rest1024) => {
Call(hop_31, V.Undef, t_1029, ((V)(5D)), Arr(Arr(((V)("emit")), ((V)("dust")), ((V)("footL")), ((V)(2D))), Arr(((V)("emit")), ((V)("dust")), ((V)("footR")), ((V)(2D)))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1040, int _argc1032, V t_1038, V s_1039, V _a1036, V _a1037, V[] _rest1033) => {
MC[] _mc1041 = _mc;
InvokeC(t_1038, "e", ref _mc1041[148], ((V)("emit")), ((V)("dust")), ((V)("body")), ((V)(2D)));
Call(lookBack_30, V.Undef, t_1038);
return default;
}, 2, "tail", true)));
TXT_36 = Lit(ref _sh[172], _ln[172], Lit(ref _sh[163], _ln[163], ((V)("Squashes like a marshmallow, rises back slowly, giggles.")), ((V)("Looks up at the dent and puffs back out.")), ((V)("Licks your finger: sweet! A heart.")), ((V)("Blinks hard and rubs the eye with a paw.")), ((V)("Leans into your finger, soft as a pillow.")), ((V)("Ticklish: giggles, wobbling all over.")), ((V)("Wobbles like jelly, looks at the spot, walks back.")), ((V)("Looks down at the foot, a tiny bounce.")), ((V)("A soft wobble, looks over the shoulder."))), Lit(ref _sh[164], _ln[164], ((V)("Steam puffs out of his knot, he giggles.")), ((V)("His pleats wiggle, a little steam.")), ((V)("Sniffs your finger, a warm steamy smile.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his doughy cheek squishing.")), ((V)("Doughy belly wobbles, he giggles, steam.")), ((V)("Wobbles like soft dough, a puff of steam.")), ((V)("A little hop, steam puffs.")), ((V)("Steam puffs, he looks back."))), Lit(ref _sh[165], _ln[165], ((V)("Sprinkles bounce off his icing, he looks up, giggles.")), Fn((V _arrowThis1049, int _argc1042, V s_1048, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
return ((V)((GtN(s_1048, 0D) ? "Ouch, his bite mark! Reaches up and rubs it, then smiles." : "Looks up at the poke and giggles.")));
}, 1, "ear", true), ((V)("Sniffs your finger and gives it a lick.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans into your finger.")), ((V)("Rocks with giggles like a rolling wheel.")), ((V)("Rolls away like a wheel, rolls back, giggles.")), ((V)("Hops, sprinkles fly.")), ((V)("Sprinkles drop off, he looks back."))), Lit(ref _sh[166], _ln[166], ((V)("His fries squash down and spring back up, salt flies.")), ((V)("The fries flick, all of them wave, he giggles.")), ((V)("Sniffs your finger, hoping for ketchup, and grins.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his fries tipping with him.")), ((V)("Giggles, his fries rustling.")), ((V)("His fries sway over and back, he looks at the spot.")), ((V)("Hops, salt sprinkles out.")), ((V)("His fries shiver, he looks back."))), Lit(ref _sh[167], _ln[167], ((V)("Top bun pressed down: a cheesy squeak, his layers pop apart and back.")), ((V)("His top bun tips and the layers fan out and settle.")), ((V)("Sniffs and licks: a little cheesy! A heart.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans into your finger.")), ((V)("Ticklish: his layers shuffle as he giggles.")), ((V)("His layers slide sideways, he pushes them back in line.")), ((V)("Hops, his layers lifting apart and back.")), ((V)("His layers lift a little, he looks back."))), Lit(ref _sh[168], _ln[168], ((V)("Snap! His segments flash, he stays firm, a giggle.")), Fn((V _arrowThis1057, int _argc1050, V s_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
return ((V)((GtN(s_1056, 0D) ? "Ouch, his bite mark! Reaches up and rubs it." : "His segments flash, he looks up.")));
}, 1, "ear", true), ((V)("Your warm finger makes him melt a little and blush, then he firms up.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in and goes a little melty.")), ((V)("Giggles and goes gooey.")), ((V)("Wobbles, then snaps back stiff.")), ((V)("A crisp little hop.")), ((V)("His wrapper crinkles, he looks back."))), Lit(ref _sh[169], _ln[169], ((V)("His cherry pops up and lands back, he giggles.")), ((V)("His cherry bobs side to side.")), ((V)("Licks your finger - brr, cold! - a shiver.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his cherry bobbing.")), ((V)("Giggles, cherry bopping.")), ((V)("Wobbles on his cone, cherry bobbing, looks.")), ((V)("A little hop, the cherry lifts.")), ((V)("Cherry bobs, he looks back."))), Lit(ref _sh[170], _ln[170], ((V)("His straw pops up and the pearls jump, he giggles.")), Fn((V _arrowThis1065, int _argc1058, V s_1064, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
return ((V)((GtN(s_1064, 0D) ? "His straw wiggles, he giggles." : "His pearls swirl round.")));
}, 1, "ear", true), ((V)("Takes a sip through his straw, gulp, pearls swirl happily.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans in, his pearls drifting over.")), ((V)("Pearls pop and swirl as he giggles.")), ((V)("The pearls slosh away and back.")), ((V)("A hop, the pearls jump.")), ((V)("Pearls swirl, he looks back."))), Lit(ref _sh[171], _ln[171], ((V)("Holds his chef hat and straightens it.")), ((V)("His hat tips, he reaches up and sets it straight.")), ((V)("Tastes your finger, thinks about it, chef's kiss.")), ((V)("Blinks and rubs his eye.")), ((V)("Leans into your finger.")), ((V)("Giggles in a puff of flour.")), ((V)("Wobbles and dusts the flour off.")), ((V)("A little hop, flour puffs.")), ((V)("A puff of flour, he looks back."))));
Call(build_26, V.Undef, RE_35, TXT_36, BODY_34);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
