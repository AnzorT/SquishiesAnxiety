// pet-eats.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet_eats_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("y$", "");
_ic = NewIC(95);
_mc = NewMC(231);
_sh = new Shape[161];
_ln = new string[][] {
new string[] { "biscuit", "mamapaws", "ribbit", "quill", "nibbles", "poppy" },
new string[] { "open", "pitch", "ly", "wide", "close" },
new string[] { "open", "sq", "pitch", "earL", "earR" },
new string[] { "sq", "earL", "earR", "pitch", "ly", "wide" },
new string[] { "open" },
new string[] { "close" },
new string[] { "open", "puff", "sq", "mw", "pitch" },
new string[] { "open", "puff", "sq", "mw", "pitch", "htilt" },
new string[] { "sq", "pitch" },
new string[] { "puff", "sq", "pitch", "open", "htilt", "close" },
new string[] { "sq", "wide", "hap" },
new string[] { "open", "mw", "puff", "sq" },
new string[] { "open", "mw", "pitch", "wide" },
new string[] { "sq", "pitch" },
new string[] { "open", "mw", "sq", "puff", "htilt", "wide" },
new string[] { "open", "mw", "pitch", "htilt", "wide", "sq" },
new string[] { "pitch", "ly" },
new string[] { "open", "sq", "puff" },
new string[] { "open", "mw", "sq" },
new string[] { "puff", "mw" },
new string[] { "hLx", "hRx", "pitch", "ly", "hyaw" },
new string[] { "open", "sq" },
new string[] { "open", "hLx", "hRx", "hyaw" },
new string[] { "wide" },
new string[] { "hLx", "hRx", "hyaw", "sq", "wide" },
new string[] { "hyaw", "puff" },
new string[] { "open", "mw", "hyaw" },
new string[] { "puff", "mw", "open", "hyaw" },
new string[] { "ly", "pitch" },
new string[] { "tongue", "pitch", "sq", "open" },
new string[] { "tongue", "pitch", "sq", "open", "close", "hyaw" },
new string[] { "tongue", "hyaw", "close", "hap", "smile" },
new string[] { "pitch", "ly", "mw", "open" },
new string[] { "sq", "open", "mw" },
new string[] { "sq", "open", "mw" },
new string[] { "open", "mw", "puff", "pitch" },
new string[] { "mw", "open", "puff", "sq", "wide" },
new string[] { "puff", "sq", "wide" },
new string[] { "puff", "sq" },
new string[] { "puff", "sq" },
new string[] { "mw", "open", "puff" },
new string[] { "pitch" },
new string[] { "wide", "smile", "sq", "earL", "earR", "pitch" },
new string[] { "pitch", "sq", "earL", "earR" },
new string[] { "ly", "wide" },
new string[] { "hap" },
new string[] { "pitch", "hap", "smile" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "pitch", "ly" },
new string[] { "tongue", "open", "hyaw", "pitch" },
new string[] { "hyaw" },
new string[] { "tongue", "open", "hyaw", "pitch" },
new string[] { "sqz", "mw", "open", "sq", "earL", "earR", "pitch", "puff" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body" },
new string[] { "sqz", "mw", "open", "sq", "earL", "earR", "pitch", "puff", "smile", "hap" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "armL", "armR", "earL", "earR" },
new string[] { "sqz", "sq", "frown" },
new string[] { "P", "env", "head", "roll", "ear", "body" },
new string[] { "sqz", "frown", "armL", "armR", "earL", "earR", "sq", "hap", "smile" },
new string[] { "wag" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "open", "mw", "pitch" },
new string[] { "open", "mw", "pitch" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "pitch", "open" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "sq", "open" },
new string[] { "open", "mw", "sq", "pitch" },
new string[] { "open", "mw", "sq", "pitch" },
new string[] { "savor", "txt", "pre", "post", "yum", "love" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "hap", "smile", "tongue", "open" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "blush" },
new string[] { "open", "crumbs", "chewN", "chewMs", "txt", "recv", "post", "yum", "love" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "hap", "smile" },
new string[] { "sq", "hap", "smile", "blush" },
new string[] { "crumbs", "puff", "open", "txt", "pre", "post", "yum", "love" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq" },
new string[] { "puff", "sq" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "puff", "hap", "smile" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "blush" },
new string[] { "chewMs", "chewN", "stash", "puff", "open", "headY", "txt", "pre", "post", "yum", "love" },
new string[] { "hyaw", "lx", "ly" },
new string[] { "hyaw", "lx" },
new string[] { "hyaw", "lx", "blush" },
new string[] { "ly", "pitch" },
new string[] { "blush", "smile", "ly", "pitch" },
new string[] { "hap", "smile", "blush" },
new string[] { "x", "bend", "htilt" },
new string[] { "hap", "blush", "smile" },
new string[] { "x", "bend" },
new string[] { "open", "chewMs", "chewN", "txt", "pre", "post", "yum", "love" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "tongue", "open", "pitch" },
new string[] { "tongue" },
new string[] { "tongue", "open", "pitch" },
new string[] { "hap", "smile", "tongue", "open" },
new string[] { "tilt", "x", "wag" },
new string[] { "open", "crumbs", "chewN", "txt", "pre", "post", "yum", "love" },
new string[] { "sq", "mw" },
new string[] { "sq", "mw" },
new string[] { "chewMs", "chewN", "open", "headY", "txt", "pre", "post", "yum", "love" },
new string[] { "htilt", "close", "ly", "pitch" },
new string[] { "pitch" },
new string[] { "htilt", "close", "pitch" },
new string[] { "pitch", "close" },
new string[] { "armR", "pitch", "close" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "armR" },
new string[] { "pitch", "close" },
new string[] { "close" },
new string[] { "pitch", "close", "smile" },
new string[] { "open", "crumbs", "savor", "chewMs", "chewN", "txt", "pre", "post", "yum", "love" },
new string[] { "hap" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "pitch", "ly", "smile" },
new string[] { "pitch", "ly", "hap" },
new string[] { "pitch", "ly" },
new string[] { "pitch", "ly", "smile" },
new string[] { "sq" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "hap", "smile" },
new string[] { "chewMs", "propZ", "txt", "share", "post", "yum", "love" },
new string[] { "ly", "pitch" },
new string[] { "tongue", "open", "sq" },
new string[] { "tongue", "open", "sq" },
new string[] { "ly", "pitch", "sq" },
new string[] { "close", "sqz", "puff", "sq", "pitch" },
new string[] { "close", "sqz", "puff", "sq", "pitch" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "tongue", "open", "puff", "sq" },
new string[] { "tongue", "open", "sq" },
new string[] { "ly", "sq" },
new string[] { "hap", "smile" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "txt", "pre", "bite", "chew", "gulp", "whole", "big", "post", "yum", "love" },
new string[] { "mittens", "biscuit", "truffle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "ribbit" },
new string[] { "wins" },
new string[] { "prop" },
new string[] { "propZ" },
new string[] { "key" },
new string[] { "EAR", "prims", "STY", "recv", "sniffF", "lipLick", "sour", "freeze", "hearts", "wagF", "para", "pat", "meal", "buildAll" }
};
Call(Named(boot_46 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic45 = _ic;
V R_8 = default;
V TL_9 = default;
V S_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V NOHANDS_14 = default;
V jump_15 = default;
V shake_16 = default;
V swing_17 = default;
V jelly_18 = default;
V popcorn_19 = default;
V croak_20 = default;
V CARD_21 = default;
V DESC_22 = default;
V FOODS_23 = default;
V foodProp_24 = default;
V HOLD_25 = default;
V REACT_26 = default;
V EAR_27 = default;
V prims_28 = default;
V STY_29 = default;
V recv_30 = default;
V sniffF_31 = default;
V lipLick_32 = default;
V sour_33 = default;
V freeze_34 = default;
V hearts_35 = default;
V wagF_36 = default;
V para_37 = default;
V pat_38 = default;
V oink_39 = default;
V wheek_40 = default;
V boof_41 = default;
V CARDS_42 = default;
V meal_43 = default;
V buildAll_44 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic45[0]), "RiveRig", ref _ic45[1]);
if ((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "PETLIB", ref _ic45[2])))) || !(Truthy(GetC(R_8, "EATLIB", ref _ic45[3])))) || !(Truthy(GetC(R_8, "pokeV", ref _ic45[4]))))) {
Call(GV("setTimeout", ref _ic45[5]), V.Undef, boot_46.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "eatV", ref _ic45[6]))) {
return default;
}
SetC(R_8, "eatV", ((V)(1D)), ref _ic45[7]);
{ V _t47 = GetC(R_8, "PETLIB", ref _ic45[8]);
if (_t47.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t47));
{ V _t48 = Get(_t47, "TL");
TL_9 = _t48; }
{ V _t49 = Get(_t47, "S");
S_10 = _t49; }
{ V _t50 = Get(_t47, "hand");
hand_11 = _t50; }
{ V _t51 = Get(_t47, "both");
both_12 = _t51; }
{ V _t52 = Get(_t47, "o");
o_13 = _t52; }
{ V _t53 = Get(_t47, "NOHANDS");
NOHANDS_14 = _t53; }
{ V _t54 = Get(_t47, "jump");
jump_15 = _t54; }
{ V _t55 = Get(_t47, "shake");
shake_16 = _t55; }
{ V _t56 = Get(_t47, "swing");
swing_17 = _t56; }
{ V _t57 = Get(_t47, "jelly");
jelly_18 = _t57; }
{ V _t58 = Get(_t47, "popcorn");
popcorn_19 = _t58; }
{ V _t59 = Get(_t47, "croak");
croak_20 = _t59; }
{ V _t60 = Get(_t47, "CARD");
CARD_21 = _t60; }
{ V _t61 = Get(_t47, "DESC");
DESC_22 = _t61; } }
{ V _t62 = GetC(R_8, "EATLIB", ref _ic45[9]);
if (_t62.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t62));
{ V _t63 = Get(_t62, "FOODS");
FOODS_23 = _t63; }
{ V _t64 = Get(_t62, "foodProp");
foodProp_24 = _t64; }
{ V _t65 = Get(_t62, "HOLD");
HOLD_25 = _t65; }
{ V _t66 = Get(_t62, "REACT");
REACT_26 = _t66; } }
EAR_27 = Lit(ref _sh[0], _ln[0], ((V)(0.45)), ((V)(0.45)), ((V)(0D)), ((V)(0.6)), ((V)(0.8)), ((V)(0.8)));
prims_28 = Fn((V _arrowThis74, int _argc67, V P_73, V _a70, V _a71, V _a72, V[] _rest68) => {
MC[] _mc195 = _mc;
IC[] _ic79 = _ic;
V E_75 = default;
V cr_76 = default;
double stash_77 = 0;
V C_78 = default;
E_75 = (GetK(EAR_27, GetC(P_73, "key", ref _ic79[11])).IsNullish ? ((V)(1D)) : GetK(EAR_27, GetC(P_73, "key", ref _ic79[10])));
cr_76 = (GetC(P_73, "crumbs", ref _ic79[12]) is var _t80 && Truthy(_t80) ? _t80 : ((V)(1D)));
stash_77 = 0D;
C_78 = NewObj(8).Put("toMouth", Fn((V _arrowThis91, int _argc81, V t_87, V H_88, V x_89, V ms_90, V[] _rest82) => {
MC[] _mc97 = _mc;
IC[] _ic92 = _ic;
return InvokeC(t_87, "to", ref _mc97[0], ((ms_90 is var _t93 && Truthy(_t93) ? _t93 : GetC(P_73, "reach", ref _ic92[13])) is var _t94 && Truthy(_t94) ? _t94 : ((V)(280D))), Call(o_13, V.Undef, GetC(H_88, "mouth", ref _ic92[14]), Lit(ref _sh[1], _ln[1], (GetC(P_73, "open", ref _ic92[15]) is var _t95 && Truthy(_t95) ? _t95 : ((V)(0.7))), ((V)((-0.12))), ((V)(0.5)), ((V)(0.1)), ((V)(0D))), (x_89 is var _t96 && Truthy(_t96) ? _t96 : NewObj(0).V)), ((V)("io")));
}, 4, "toMouth", true)).Put("snap", Fn((V _arrowThis106, int _argc98, V t_104, V n_105, V _a102, V _a103, V[] _rest99) => {
MC[] _mc108 = _mc;
return InvokeC(InvokeC(InvokeC(t_104, "to", ref _mc108[1], ((V)(85D)), Lit(ref _sh[2], _ln[2], ((V)(0D)), ((V)(0.07)), ((V)((-0.07))), ((V)((4D * ToNum(E_75)))), ((V)((4D * ToNum(E_75))))), ((V)("o"))), "e", ref _mc108[2], ((V)("bite"))), "e", ref _mc108[3], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), (n_105 is var _t107 && Truthy(_t107) ? _t107 : cr_76));
}, 2, "snap", true)).Put("back", Fn((V _arrowThis118, int _argc109, V t_115, V H_116, V x_117, V _a114, V[] _rest110) => {
MC[] _mc121 = _mc;
IC[] _ic119 = _ic;
return InvokeC(t_115, "to", ref _mc121[4], ((V)(260D)), Call(o_13, V.Undef, GetC(H_116, "chest", ref _ic119[16]), Lit(ref _sh[3], _ln[3], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.05)), ((V)(0.2)), ((V)(0D))), (x_117 is var _t120 && Truthy(_t120) ? _t120 : NewObj(0).V)), ((V)("io")));
}, 3, "back", true)).Put("bite", Fn((V _self122, int _argc123, V t_129, V H_130, V last_131, V i_132, V[] _rest124) => {
MC[] _mc134 = _mc;
V q_133 = default;
if (_self122.IsNullish) _self122 = GlobalV;
q_133 = (_argc123 > 4 ? _rest124[0] : V.Undef);
InvokeC(C_78, "toMouth", ref _mc134[5], t_129, H_130, (Truthy(q_133) ? Lit(ref _sh[4], _ln[4], ((V)(0.85))) : V.Null), (Truthy(q_133) ? ((V)(170D)) : V.Null));
InvokeC(C_78, "snap", ref _mc134[6], t_129);
if (Truthy(last_131)) {
InvokeC(t_129, "e", ref _mc134[7], ((V)("done")));
}
return InvokeC(C_78, "back", ref _mc134[8], t_129, H_130);
return default;
}, 5, "bite", false)).Put("chew", Fn((V _self135, int _argc136, V t_142, V n_143, V big_144, V _a141, V[] _rest137) => {
MC[] _mc151 = _mc;
IC[] _ic147 = _ic;
V h_145 = default;
V pf_146 = default;
if (_self135.IsNullish) _self135 = GlobalV;
n_143 = ((V)(Max(1D, Round((ToNum(n_143) * ToNum((GetC(P_73, "chewN", ref _ic147[17]) is var _t148 && Truthy(_t148) ? _t148 : ((V)(1D)))))))));
h_145 = (GetC(P_73, "chewMs", ref _ic147[18]) is var _t149 && Truthy(_t149) ? _t149 : ((V)(135D)));
pf_146 = (GetC(P_73, "puff", ref _ic147[19]) is var _t150 && Truthy(_t150) ? _t150 : ((V)(1D)));
if (Truthy(GetC(P_73, "savor", ref _ic147[20]))) {
InvokeC(t_142, "to", ref _mc151[9], ((V)(140D)), Lit(ref _sh[5], _ln[5], GetC(P_73, "savor", ref _ic147[21])), ((V)("io")));
}
{
double i_152 = 0;
i_152 = 0D;
while (true) {
if (!(Lt(((V)(i_152)), n_143))) break;
InvokeC(InvokeC(t_142, "to", ref _mc151[10], h_145, Lit(ref _sh[7], _ln[7], ((V)(0.22)), ((V)(Max(stash_77, ((Truthy(big_144) ? 1D : 0.65) * ToNum(pf_146))))), ((V)(0.025)), ((V)(0.85)), ((V)((-0.03))), ((V)((NumTruthy((i_152 % 2D)) ? 1.5 : (-1.5))))), ((V)("io"))), "to", ref _mc151[11], h_145, Lit(ref _sh[6], _ln[6], ((V)(0.02)), ((V)(Max(stash_77, ((Truthy(big_144) ? 0.85 : 0.5) * ToNum(pf_146))))), ((V)(0D)), ((V)(1D)), ((V)(0.02))), ((V)("io")));
i_152++;
}
}
return t_142;
return default;
}, 3, "chew", false)).Put("gulp", Fn((V _self154, int _argc155, V t_161, V _a158, V _a159, V _a160, V[] _rest156) => {
MC[] _mc163 = _mc;
IC[] _ic162 = _ic;
if (_self154.IsNullish) _self154 = GlobalV;
if (Truthy(GetC(P_73, "stash", ref _ic162[22]))) {
stash_77 = Min(1.15, ToNum(Add(((V)(stash_77)), GetC(P_73, "stash", ref _ic162[23]))));
}
return InvokeC(InvokeC(InvokeC(t_161, "to", ref _mc163[12], ((V)(150D)), Lit(ref _sh[9], _ln[9], ((V)(stash_77)), ((V)(0.06)), ((V)(0.16)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc163[13], ((V)("gulp"))), "to", ref _mc163[14], ((V)(220D)), Lit(ref _sh[8], _ln[8], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "gulp", false)).Put("whole", Fn((V _self164, int _argc165, V t_171, V H_172, V _a169, V _a170, V[] _rest166) => {
MC[] _mc175 = _mc;
IC[] _ic173 = _ic;
if (_self164.IsNullish) _self164 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_171, "to", ref _mc175[15], ((V)(320D)), Call(o_13, V.Undef, GetC(H_172, "mouth", ref _ic173[26]), Lit(ref _sh[12], _ln[12], ((V)(1D)), ((V)(1.1)), ((V)(0.08)), ((V)(0.3)))), ((V)("io"))), "to", ref _mc175[16], ((V)(110D)), Lit(ref _sh[11], _ln[11], ((V)(0D)), ((V)(1D)), ((V)((1.1 * ToNum((GetC(P_73, "puff", ref _ic173[25]) is var _t174 && Truthy(_t174) ? _t174 : ((V)(1D))))))), ((V)(0.08))), ((V)("o"))), "e", ref _mc175[17], ((V)("bite"))), "e", ref _mc175[18], ((V)("done"))), "to", ref _mc175[19], ((V)(300D)), Call(o_13, V.Undef, GetC(H_172, "chest", ref _ic173[24]), Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(0D)), ((V)(1D)))), ((V)("io")));
InvokeC(C_78, "chew", ref _mc175[20], t_171, ((V)(5D)), (true ? V.True : V.False));
return InvokeC(C_78, "gulp", ref _mc175[21], t_171);
return default;
}, 2, "whole", false)).Put("big", Fn((V _self176, int _argc177, V t_183, V H_184, V _a181, V _a182, V[] _rest178) => {
MC[] _mc186 = _mc;
IC[] _ic185 = _ic;
if (_self176.IsNullish) _self176 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_183, "to", ref _mc186[22], ((V)(380D)), Call(o_13, V.Undef, GetC(H_184, "mouth", ref _ic185[28]), Lit(ref _sh[15], _ln[15], ((V)(1D)), ((V)(1.45)), ((V)(0.12)), ((V)((-6D))), ((V)(0.5)), ((V)((-0.05))))), ((V)("io"))), "wait", ref _mc186[23], ((V)(150D))), "to", ref _mc186[24], ((V)(110D)), Lit(ref _sh[14], _ln[14], ((V)(0D)), ((V)(1D)), ((V)(0.1)), ((V)(1.2)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "e", ref _mc186[25], ((V)("bite"))), "e", ref _mc186[26], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(5D))), "to", ref _mc186[27], ((V)(300D)), Call(o_13, V.Undef, GetC(H_184, "chest", ref _ic185[27]), Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)(0.04)))), ((V)("io")));
InvokeC(C_78, "chew", ref _mc186[28], t_183, ((V)(6D)), (true ? V.True : V.False));
InvokeC(C_78, "gulp", ref _mc186[29], t_183);
InvokeC(C_78, "bite", ref _mc186[30], t_183, H_184, (true ? V.True : V.False));
InvokeC(C_78, "chew", ref _mc186[31], t_183, ((V)(3D)));
return InvokeC(C_78, "gulp", ref _mc186[32], t_183);
return default;
}, 2, "big", false)).V;
InvokeC(Arr(((V)("bite")), ((V)("chew")), ((V)("gulp")), ((V)("whole")), ((V)("big")), ((V)("share"))), "forEach", ref _mc195[33], Fn((V _arrowThis194, int _argc187, V k_193, V _a190, V _a191, V _a192, V[] _rest188) => {
if (Truthy(GetK(P_73, k_193))) {
SetK(C_78, k_193, InvokeK(P_73, k_193, C_78, P_73));
}
return default;
}, 1, "", true));
SetC(C_78, "end", Fn((V _arrowThis202, int _argc196, V _a198, V _a199, V _a200, V _a201, V[] _rest197) => {
double v_203 = 0;
v_203 = stash_77;
stash_77 = 0D;
return ((V)(v_203));
return default;
}, 0, "", true), ref _ic79[29]);
return C_78;
return default;
}, 1, "", true);
STY_29 = NewObj(9).Put("chomp", Fn((V _self204, int _argc205, V t_211, V H_212, V f_213, V C_214, V[] _rest206) => {
MC[] _mc221 = _mc;
IC[] _ic217 = _ic;
if (_self204.IsNullish) _self204 = GlobalV;
{
double i_215 = 0;
i_215 = 0D;
while (true) {
if (!(Lt(((V)(i_215)), GetC(f_213, "n", ref _ic217[30])))) break;
V last_218 = default;
last_218 = ((i_215 == (ToNum(GetC(f_213, "n", ref _ic217[31])) - 1D)) ? V.True : V.False);
if (Truthy(((GetC(C_214, "share", ref _ic217[32]) is var _t219 && !Truthy(_t219) ? _t219 : ((i_215 == 1D) ? V.True : V.False)) is var _t220 && !Truthy(_t220) ? _t220 : (!(Truthy(last_218)) ? V.True : V.False)))) {
InvokeC(C_214, "share", ref _mc221[34], t_211, H_212);
goto _cont216;
}
InvokeC(C_214, "bite", ref _mc221[35], t_211, H_212, last_218, ((V)(i_215)));
InvokeC(C_214, "chew", ref _mc221[36], t_211, (GetC(f_213, "chew", ref _ic217[33]) is var _t222 && Truthy(_t222) ? _t222 : ((V)(3D))));
InvokeC(C_214, "gulp", ref _mc221[37], t_211);
_cont216: ;
i_215++;
}
}
return default;
}, 4, "chomp", false)).Put("gobble", Fn((V _self223, int _argc224, V t_230, V H_231, V f_232, V C_233, V[] _rest225) => {
MC[] _mc240 = _mc;
IC[] _ic236 = _ic;
if (_self223.IsNullish) _self223 = GlobalV;
{
double i_234 = 0;
i_234 = 0D;
while (true) {
if (!(Lt(((V)(i_234)), GetC(f_232, "n", ref _ic236[34])))) break;
V last_237 = default;
last_237 = ((i_234 == (ToNum(GetC(f_232, "n", ref _ic236[35])) - 1D)) ? V.True : V.False);
if (Truthy(((GetC(C_233, "share", ref _ic236[36]) is var _t238 && !Truthy(_t238) ? _t238 : ((i_234 == 2D) ? V.True : V.False)) is var _t239 && !Truthy(_t239) ? _t239 : (!(Truthy(last_237)) ? V.True : V.False)))) {
InvokeC(C_233, "share", ref _mc240[38], t_230, H_231);
goto _cont235;
}
Invoke(C_233, "bite", t_230, H_231, last_237, ((V)(i_234)), (true ? V.True : V.False));
InvokeC(C_233, "chew", ref _mc240[39], t_230, ((V)(1D)));
_cont235: ;
i_234++;
}
}
InvokeC(C_233, "gulp", ref _mc240[40], t_230);
return default;
}, 4, "gobble", false)).Put("nibble", Fn((V _self241, int _argc242, V t_248, V H_249, V f_250, V C_251, V[] _rest243) => {
MC[] _mc253 = _mc;
IC[] _ic252 = _ic;
if (_self241.IsNullish) _self241 = GlobalV;
InvokeC(t_248, "to", ref _mc253[41], ((V)(320D)), Call(o_13, V.Undef, GetC(H_249, "mouth", ref _ic252[37]), Lit(ref _sh[16], _ln[16], ((V)((-0.08))), ((V)(0.5)))), ((V)("io")));
{
double i_254 = 0;
i_254 = 0D;
while (true) {
if (!(Lt(((V)(i_254)), GetC(f_250, "n", ref _ic252[38])))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_248, "to", ref _mc253[42], ((V)(85D)), Lit(ref _sh[18], _ln[18], ((V)(0.3)), ((V)(0.6)), ((V)(0.02))), ((V)("o"))), "to", ref _mc253[43], ((V)(85D)), Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)(0D)), ((V)(0.45))), ((V)("io"))), "e", ref _mc253[44], ((V)("bite"))), "e", ref _mc253[45], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_254++;
}
}
InvokeC(t_248, "e", ref _mc253[46], ((V)("done")));
InvokeC(C_251, "back", ref _mc253[47], t_248, H_249, Lit(ref _sh[19], _ln[19], ((V)(0.55)), ((V)(1D))));
InvokeC(C_251, "chew", ref _mc253[48], t_248, ((V)(3D)));
InvokeC(C_251, "gulp", ref _mc253[49], t_248);
return default;
}, 4, "nibble", false)).Put("typewriter", Fn((V _self256, int _argc257, V t_263, V H_264, V f_265, V C_266, V[] _rest258) => {
MC[] _mc271 = _mc;
IC[] _ic268 = _ic;
V m_267 = default;
if (_self256.IsNullish) _self256 = GlobalV;
m_267 = GetC(H_264, "mouth", ref _ic268[39]);
{
double row_269 = 0;
row_269 = 0D;
while (true) {
if (!((row_269 < 2D))) break;
InvokeC(t_263, "to", ref _mc271[50], ((V)(300D)), Call(o_13, V.Undef, m_267, Lit(ref _sh[20], _ln[20], Add(GetC(m_267, "hLx", ref _ic268[40]), ((V)(6D))), Add(GetC(m_267, "hRx", ref _ic268[41]), ((V)(6D))), ((V)((-0.08))), ((V)(0.4)), ((V)(0.15)))), ((V)("io")));
{
double i_272 = 0;
i_272 = 0D;
while (true) {
if (!(Lt(((V)(i_272)), GetC(f_265, "n", ref _ic268[42])))) break;
double p_274 = 0;
p_274 = (6D - (((i_272 + 1D) * 12D) / ToNum(GetC(f_265, "n", ref _ic268[43]))));
InvokeC(InvokeC(InvokeC(InvokeC(t_263, "to", ref _mc271[51], ((V)(110D)), Lit(ref _sh[22], _ln[22], ((V)(0.35)), Add(GetC(m_267, "hLx", ref _ic268[44]), ((V)(p_274))), Add(GetC(m_267, "hRx", ref _ic268[45]), ((V)(p_274))), ((V)(((-p_274) / 32D)))), ((V)("io"))), "to", ref _mc271[52], ((V)(90D)), Lit(ref _sh[21], _ln[21], ((V)(0D)), ((V)(0.03))), ((V)("o"))), "e", ref _mc271[53], ((V)("bite"))), "e", ref _mc271[54], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D)));
i_272++;
}
}
InvokeC(InvokeC(InvokeC(t_263, "to", ref _mc271[55], ((V)(170D)), Lit(ref _sh[24], _ln[24], Add(GetC(m_267, "hLx", ref _ic268[46]), ((V)(6D))), Add(GetC(m_267, "hRx", ref _ic268[47]), ((V)(6D))), ((V)(0.2)), ((V)(0D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc271[56], ((V)("ding"))), "to", ref _mc271[57], ((V)(120D)), Lit(ref _sh[23], _ln[23], ((V)(0D))));
row_269++;
}
}
InvokeC(t_263, "e", ref _mc271[58], ((V)("done")));
InvokeC(C_266, "back", ref _mc271[59], t_263, H_264, Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0.7))));
InvokeC(C_266, "chew", ref _mc271[60], t_263, ((V)(3D)));
if (Truthy(GetC(f_265, "seed", ref _ic268[48]))) {
InvokeC(InvokeC(InvokeC(t_263, "to", ref _mc271[61], ((V)(160D)), Lit(ref _sh[27], _ln[27], ((V)(0.3)), ((V)(0.45)), ((V)(0.2)), ((V)(0.4))), ((V)("o"))), "e", ref _mc271[62], ((V)("emit")), ((V)("seed")), ((V)("mouth"))), "to", ref _mc271[63], ((V)(220D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(1D)), ((V)(0D))));
}
InvokeC(C_266, "gulp", ref _mc271[64], t_263);
return default;
}, 4, "typewriter", false)).Put("lick", Fn((V _self275, int _argc276, V t_282, V H_283, V f_284, V C_285, V[] _rest277) => {
MC[] _mc290 = _mc;
IC[] _ic287 = _ic;
V L_286 = default;
if (_self275.IsNullish) _self275 = GlobalV;
L_286 = Call(o_13, V.Undef, GetC(H_283, "mouth", ref _ic287[49]));
{
foreach (V _k288 in ForInKeys(L_286)) {
V q_289 = default;
q_289 = _k288;
if (Truthy(InvokeC(NewRegExp(RX0, "y$", ""), "test", ref _mc290[65], q_289))) {
OpSetK(L_286, q_289, 0, ((V)(3D)));
}
}
}
InvokeC(t_282, "to", ref _mc290[66], ((V)(320D)), Call(o_13, V.Undef, L_286, Lit(ref _sh[28], _ln[28], ((V)(0.5)), ((V)((-0.05))))), ((V)("io")));
{
double i_291 = 0;
i_291 = 0D;
while (true) {
if (!(Lt(((V)(i_291)), GetC(f_284, "n", ref _ic287[50])))) break;
InvokeC(InvokeC(InvokeC(t_282, "to", ref _mc290[67], ((V)(170D)), Lit(ref _sh[30], _ln[30], ((V)(1D)), ((V)(0.18)), ((V)((-0.04))), ((V)(0.12)), ((V)(0.5)), ((V)((Truthy(GetC(f_284, "swirl", ref _ic287[51])) ? (NumTruthy((i_291 % 2D)) ? 0.22 : (-0.22)) : 0D)))), ((V)("io"))), "e", ref _mc290[68], ((V)("lick"))), "to", ref _mc290[69], ((V)(230D)), Lit(ref _sh[29], _ln[29], ((V)(0.15)), ((V)((-0.05))), ((V)(0.01)), ((V)(0D))), ((V)("io")));
i_291++;
}
}
InvokeC(t_282, "to", ref _mc290[70], ((V)(200D)), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.8))), ((V)("io")));
if (Truthy(GetC(f_284, "then", ref _ic287[52]))) {
InvokeC(C_285, "bite", ref _mc290[71], t_282, H_283, (true ? V.True : V.False));
InvokeC(C_285, "chew", ref _mc290[72], t_282, ((V)(3D)));
InvokeC(C_285, "gulp", ref _mc290[73], t_282);
} else {
InvokeC(InvokeC(t_282, "e", ref _mc290[74], ((V)("done"))), "to", ref _mc290[75], ((V)(300D)), Call(o_13, V.Undef, GetC(H_283, "chest", ref _ic287[53])), ((V)("io")));
}
return default;
}, 4, "lick", false)).Put("whole", Fn((V _self293, int _argc294, V t_300, V H_301, V f_302, V C_303, V[] _rest295) => {
MC[] _mc304 = _mc;
if (_self293.IsNullish) _self293 = GlobalV;
InvokeC(C_303, "whole", ref _mc304[76], t_300, H_301);
return default;
}, 4, "whole", false)).Put("big", Fn((V _self305, int _argc306, V t_312, V H_313, V f_314, V C_315, V[] _rest307) => {
MC[] _mc316 = _mc;
if (_self305.IsNullish) _self305 = GlobalV;
InvokeC(C_315, "big", ref _mc316[77], t_312, H_313);
return default;
}, 4, "big", false)).Put("slurp", Fn((V _self317, int _argc318, V t_324, V H_325, V f_326, V C_327, V[] _rest319) => {
MC[] _mc331 = _mc;
IC[] _ic332 = _ic;
if (_self317.IsNullish) _self317 = GlobalV;
{
double i_328 = 0;
i_328 = 0D;
while (true) {
if (!((i_328 < 3D))) break;
V a_330 = default;
InvokeC(t_324, "to", ref _mc331[78], ((V)(220D)), Lit(ref _sh[32], _ln[32], ((V)((-0.25))), ((V)(0.6)), ((V)(0.5)), ((V)(0.25))), ((V)("io")));
a_330 = GetC(t_324, "t", ref _ic332[54]);
Invoke(t_324, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[33], _ln[33], ((V)(0.04)), ((V)(0.2)), ((V)(0.42))), Lit(ref _sh[34], _ln[34], ((V)((-0.01))), ((V)(0.28)), ((V)(0.5))), ((V)("s")));
PushC(GetC(f_326, "wins", ref _ic332[56]), ref _mc331[79], Arr(a_330, GetC(t_324, "t", ref _ic332[55])));
InvokeC(t_324, "to", ref _mc331[80], ((V)(120D)), Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(0.05))), ((V)("o")));
InvokeC(C_327, "chew", ref _mc331[81], t_324, ((V)(2D)));
InvokeC(C_327, "gulp", ref _mc331[82], t_324);
i_328++;
}
}
InvokeC(t_324, "e", ref _mc331[83], ((V)("done")));
return default;
}, 4, "slurp", false)).Put("sip", Fn((V _self333, int _argc334, V t_340, V H_341, V f_342, V C_343, V[] _rest335) => {
MC[] _mc346 = _mc;
IC[] _ic344 = _ic;
if (_self333.IsNullish) _self333 = GlobalV;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(Invoke(InvokeC(InvokeC(t_340, "to", ref _mc346[84], ((V)(320D)), Call(o_13, V.Undef, (GetC(f_342, "mp", ref _ic344[58]) is var _t345 && Truthy(_t345) ? _t345 : GetC(H_341, "mouth", ref _ic344[59])), Lit(ref _sh[41], _ln[41], ((V)((-0.05))))), ((V)("io"))), "to", ref _mc346[85], ((V)(160D)), Lit(ref _sh[40], _ln[40], ((V)(0.42)), ((V)(0.1)), ((V)((-0.4)))), ((V)("o"))), "em", ((V)(1800D)), ((V)(450D)), ((V)("bubble")), ((V)("mouth")), ((V)(1D))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[38], _ln[38], ((V)((-0.5))), ((V)(0.03))), Lit(ref _sh[39], _ln[39], ((V)((-0.3))), ((V)(0D))), ((V)("s"))), "to", ref _mc346[86], ((V)(140D)), Lit(ref _sh[37], _ln[37], ((V)((-0.6))), ((V)(0.06)), ((V)(0.4))), ((V)("o"))), "e", ref _mc346[87], ((V)("crumple"))), "to", ref _mc346[88], ((V)(260D)), Call(o_13, V.Undef, GetC(H_341, "chest", ref _ic344[57]), Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io"))), "wait", ref _mc346[89], ((V)(300D))), "e", ref _mc346[90], ((V)("done")));
return default;
}, 4, "sip", false)).V;
recv_30 = Fn((V _arrowThis356, int _argc347, V t_353, V H_354, V P_355, V _a352, V[] _rest348) => {
MC[] _mc359 = _mc;
IC[] _ic358 = _ic;
V E_357 = default;
E_357 = (GetK(EAR_27, GetC(P_355, "key", ref _ic358[61])).IsNullish ? ((V)(1D)) : GetK(EAR_27, GetC(P_355, "key", ref _ic358[60])));
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_353, "e", ref _mc359[91], ((V)("food"))), "to", ref _mc359[92], ((V)(110D)), Lit(ref _sh[44], _ln[44], ((V)(0.7)), ((V)(0.5))), ((V)("o"))), "to", ref _mc359[93], ((V)(300D)), Call(o_13, V.Undef, GetC(H_354, "chest", ref _ic358[62]), Lit(ref _sh[43], _ln[43], ((V)((-0.18))), ((V)(0.05)), ((V)(((-6D) * ToNum(E_357)))), ((V)(((-6D) * ToNum(E_357)))))), ((V)("o"))), "to", ref _mc359[94], ((V)(300D)), Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)(0.8)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-0.08)))), ((V)("io"))), "wait", ref _mc359[95], ((V)(150D)));
return default;
}, 3, "", true);
sniffF_31 = Fn((V _arrowThis368, int _argc360, V t_366, V n_367, V _a364, V _a365, V[] _rest361) => {
MC[] _mc371 = _mc;
return InvokeC(InvokeC(Invoke(InvokeC(t_366, "to", ref _mc371[96], ((V)(200D)), Lit(ref _sh[49], _ln[49], ((V)((-0.18))), ((V)(0.7))), ((V)("io"))), "osc", ((V)((ToNum((n_367 is var _t369 && Truthy(_t369) ? _t369 : ((V)(2D)))) * 230D))), (n_367 is var _t370 && Truthy(_t370) ? _t370 : ((V)(2D))), Lit(ref _sh[47], _ln[47], ((V)(0.03)), ((V)((-0.13))), ((V)(0.85))), Lit(ref _sh[48], _ln[48], ((V)(0D)), ((V)((-0.18))), ((V)(1D))), ((V)("o"))), "to", ref _mc371[97], ((V)(200D)), Lit(ref _sh[46], _ln[46], ((V)((-0.05))), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc371[98], ((V)(150D)), Lit(ref _sh[45], _ln[45], ((V)(0D))), ((V)("io")));
}, 2, "", true);
lipLick_32 = Fn((V _arrowThis380, int _argc372, V t_378, V big_379, V _a376, V _a377, V[] _rest373) => {
MC[] _mc381 = _mc;
return InvokeC(InvokeC(InvokeC(t_378, "to", ref _mc381[99], ((V)(140D)), Lit(ref _sh[52], _ln[52], ((V)((Truthy(big_379) ? 1D : 0.8))), ((V)((Truthy(big_379) ? 0.3 : 0.15))), ((V)(0.12)), ((V)((Truthy(big_379) ? 0.08 : 0D)))), ((V)("o"))), "to", ref _mc381[100], ((V)(170D)), Lit(ref _sh[51], _ln[51], ((V)((-0.12)))), ((V)("io"))), "to", ref _mc381[101], ((V)(160D)), Lit(ref _sh[50], _ln[50], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
sour_33 = Fn((V _arrowThis390, int _argc382, V t_388, V P_389, V _a386, V _a387, V[] _rest383) => {
MC[] _mc391 = _mc;
InvokeC(InvokeC(t_388, "to", ref _mc391[102], ((V)(130D)), Lit(ref _sh[53], _ln[53], ((V)(1D)), ((V)(0.4)), ((V)(0.15)), ((V)(0.12)), ((V)(14D)), ((V)(14D)), ((V)((-0.15))), ((V)((-0.3)))), ((V)("o"))), "wait", ref _mc391[103], ((V)(350D)));
Call(shake_16, V.Undef, t_388, Lit(ref _sh[54], _ln[54], ((V)(85D)), Arr(((V)(0.5)), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(0.3))), ((V)(0.3)), ((V)(4D)), ((V)(10D)), ((V)(0.12)), ((V)(0.6))));
return InvokeC(InvokeC(t_388, "to", ref _mc391[104], ((V)(350D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.6)), ((V)(1D))), ((V)("io"))), "wait", ref _mc391[105], ((V)(250D)));
return default;
}, 2, "", true);
freeze_34 = Fn((V _arrowThis400, int _argc392, V t_398, V P_399, V _a396, V _a397, V[] _rest393) => {
MC[] _mc404 = _mc;
IC[] _ic402 = _ic;
V hy_401 = default;
hy_401 = (GetC(P_399, "headY", ref _ic402[63]) is var _t403 && Truthy(_t403) ? _t403 : ((V)((-22D))));
InvokeC(InvokeC(InvokeC(t_398, "to", ref _mc404[106], ((V)(150D)), Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(0.08)), ((V)(0.5))), ((V)("o"))), "to", ref _mc404[107], ((V)(300D)), (Truthy(GetC(P_399, "armsUp", ref _ic402[64])) ? Lit(ref _sh[56], _ln[56], ((V)(150D)), ((V)(150D)), ((V)(16D)), ((V)(16D))) : Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)((-1D))), hy_401), Lit(ref _sh[57], _ln[57], ((V)(30D)), ((V)(30D)), ((V)(16D)), ((V)(16D))))), ((V)("io"))), "wait", ref _mc404[108], ((V)(300D)));
Call(shake_16, V.Undef, t_398, Lit(ref _sh[59], _ln[59], ((V)(75D)), Arr(((V)(0.4)), ((V)(0.8)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)(0.16)), ((V)(3D)), ((V)(8D)), ((V)(0.5))));
return InvokeC(InvokeC(t_398, "to", ref _mc404[109], ((V)(400D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[60], _ln[60], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "wait", ref _mc404[110], ((V)(300D)));
return default;
}, 2, "", true);
hearts_35 = Fn((V _arrowThis413, int _argc405, V t_411, V n_412, V _a409, V _a410, V[] _rest406) => {
MC[] _mc415 = _mc;
return InvokeC(t_411, "e", ref _mc415[111], ((V)("emit")), ((V)("heart")), ((V)("head")), (n_412 is var _t414 && Truthy(_t414) ? _t414 : ((V)(2D))));
}, 2, "", true);
wagF_36 = Fn((V _arrowThis425, int _argc416, V t_422, V dur_423, V a_424, V _a421, V[] _rest417) => {
return Call(swing_17, V.Undef, t_422, dur_423, ((V)(Max(3D, Round((ToNum(dur_423) / 160D))))), Lit(ref _sh[61], _ln[61], (a_424 is var _t426 && Truthy(_t426) ? _t426 : ((V)(30D)))));
}, 3, "", true);
para_37 = Fn((V _arrowThis436, int _argc427, V t_433, V from_434, V fn_435, V _a432, V[] _rest428) => {
MC[] _mc439 = _mc;
IC[] _ic438 = _ic;
V e_437 = default;
e_437 = GetC(t_433, "t", ref _ic438[65]);
InvokeC(t_433, "at", ref _mc439[112], from_434);
Call(fn_435, V.Undef, t_433);
return InvokeC(t_433, "at", ref _mc439[113], ((V)(Max(ToNum(e_437), ToNum(GetC(t_433, "t", ref _ic438[66]))))));
return default;
}, 3, "", true);
pat_38 = Fn((V _arrowThis448, int _argc440, V t_446, V n_447, V _a444, V _a445, V[] _rest441) => {
MC[] _mc449 = _mc;
InvokeC(t_446, "to", ref _mc449[114], ((V)(260D)), Call(both_12, V.Undef, ((V)(9D)), ((V)(0D))), ((V)("io")));
{
double i_450 = 0;
i_450 = 0D;
while (true) {
if (!(Lt(((V)(i_450)), (n_447 is var _t452 && Truthy(_t452) ? _t452 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_446, "to", ref _mc449[115], ((V)(140D)), Lit(ref _sh[63], _ln[63], ((V)(2D)), ((V)((-1D))), ((V)(0.03))), ((V)("io"))), "to", ref _mc449[116], ((V)(140D)), Lit(ref _sh[62], _ln[62], ((V)((-1D))), ((V)(2D)), ((V)(0D))), ((V)("io")));
i_450++;
}
}
return InvokeC(t_446, "to", ref _mc449[117], ((V)(260D)), NOHANDS_14, ((V)("io")));
return default;
}, 2, "", true);
oink_39 = Fn((V _arrowThis460, int _argc453, V t_459, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc461 = _mc;
return InvokeC(InvokeC(InvokeC(t_459, "to", ref _mc461[118], ((V)(120D)), Lit(ref _sh[65], _ln[65], ((V)(0.55)), ((V)(0.8)), ((V)(0.12))), ((V)("o"))), "e", ref _mc461[119], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc461[120], ((V)(200D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
wheek_40 = Fn((V _arrowThis469, int _argc462, V t_468, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc470 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_468, "to", ref _mc470[121], ((V)(130D)), Lit(ref _sh[68], _ln[68], ((V)(0.2)), ((V)(0.65)), ((V)(0.75)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc470[122], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc470[123], ((V)(220D)), Lit(ref _sh[67], _ln[67], ((V)(0.16)), ((V)(0.45))), ((V)("io"))), "to", ref _mc470[124], ((V)(180D)), Lit(ref _sh[66], _ln[66], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
boof_41 = Fn((V _arrowThis478, int _argc471, V t_477, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc479 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_477, "to", ref _mc479[125], ((V)(110D)), Lit(ref _sh[71], _ln[71], ((V)(0.85)), ((V)(0.85)), ((V)((-0.07))), ((V)(0.12))), ((V)("o"))), "e", ref _mc479[126], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc479[127], ((V)(200D)), Lit(ref _sh[70], _ln[70], ((V)(0.15)), ((V)(1D)), ((V)(0.03)), ((V)(0D))), ((V)("io"))), "to", ref _mc479[128], ((V)(120D)), Lit(ref _sh[69], _ln[69], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
CARDS_42 = Lit(ref _sh[155], _ln[155], Lit(ref _sh[72], _ln[72], ((V)(0.5)), ((V)("Sniffs it first, neat bites, savours it, licks his lips.")), Fn((V _arrowThis487, int _argc480, V t_486, V _a483, V _a484, V _a485, V[] _rest481) => {
return Call(sniffF_31, V.Undef, t_486, ((V)(2D)));
}, 1, "pre", true), Fn((V _arrowThis495, int _argc488, V t_494, V _a491, V _a492, V _a493, V[] _rest489) => {
return Call(lipLick_32, V.Undef, t_494);
}, 1, "post", true), Fn((V _arrowThis503, int _argc496, V t_502, V _a499, V _a500, V _a501, V[] _rest497) => {
MC[] _mc504 = _mc;
return InvokeC(REACT_26, "yum", ref _mc504[129], t_502);
}, 1, "yum", true), Fn((V _arrowThis512, int _argc505, V t_511, V _a508, V _a509, V _a510, V[] _rest506) => {
MC[] _mc513 = _mc;
return InvokeC(REACT_26, "love", ref _mc513[130], t_511);
}, 1, "love", true)), Lit(ref _sh[79], _ln[79], ((V)(0.85)), ((V)(3D)), ((V)(0.6)), ((V)(115D)), ((V)("Tail going the whole time, big quick bites, crumbs fly, licks his chops and looks for more.")), Fn((V _arrowThis523, int _argc514, V t_520, V H_521, V P_522, V _a519, V[] _rest515) => {
IC[] _ic525 = _ic;
V a_524 = default;
a_524 = GetC(t_520, "t", ref _ic525[67]);
Call(recv_30, V.Undef, t_520, H_521, P_522);
Call(para_37, V.Undef, t_520, a_524, Fn((V _arrowThis533, int _argc526, V u_532, V _a529, V _a530, V _a531, V[] _rest527) => {
IC[] _ic534 = _ic;
return Call(wagF_36, V.Undef, u_532, ((V)((ToNum(GetC(t_520, "t", ref _ic534[68])) - ToNum(a_524)))), ((V)(30D)));
}, 1, "", true));
return default;
}, 3, "recv", true), Fn((V _arrowThis542, int _argc535, V t_541, V _a538, V _a539, V _a540, V[] _rest536) => {
MC[] _mc543 = _mc;
Call(lipLick_32, V.Undef, t_541, (true ? V.True : V.False));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_541, "to", ref _mc543[131], ((V)(110D)), Lit(ref _sh[75], _ln[75], ((V)((-0.8)))), ((V)("o"))), "wait", ref _mc543[132], ((V)(220D))), "to", ref _mc543[133], ((V)(110D)), Lit(ref _sh[74], _ln[74], ((V)(0.8))), ((V)("o"))), "wait", ref _mc543[134], ((V)(220D))), "to", ref _mc543[135], ((V)(110D)), Lit(ref _sh[73], _ln[73], ((V)(0D))), ((V)("o")));
return default;
}, 1, "post", true), Fn((V _arrowThis551, int _argc544, V t_550, V _a547, V _a548, V _a549, V[] _rest545) => {
MC[] _mc553 = _mc;
IC[] _ic554 = _ic;
V a_552 = default;
InvokeC(t_550, "to", ref _mc553[136], ((V)(200D)), Lit(ref _sh[76], _ln[76], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.3))), ((V)("io")));
a_552 = GetC(t_550, "t", ref _ic554[69]);
Call(jump_15, V.Undef, t_550, Lit(ref _sh[77], _ln[77], ((V)(7D)), ((V)(140D)), ((V)(200D)), ((V)(0.14)), ((V)(30D))));
Call(para_37, V.Undef, t_550, a_552, Fn((V _arrowThis562, int _argc555, V u_561, V _a558, V _a559, V _a560, V[] _rest556) => {
IC[] _ic563 = _ic;
return Call(wagF_36, V.Undef, u_561, ((V)((ToNum(GetC(t_550, "t", ref _ic563[70])) - ToNum(a_552)))), ((V)(32D)));
}, 1, "", true));
return default;
}, 1, "yum", true), Fn((V _arrowThis572, int _argc564, V t_570, V P_571, V _a568, V _a569, V[] _rest565) => {
MC[] _mc574 = _mc;
IC[] _ic573 = _ic;
InvokeC(GetC(CARDS_42, "biscuit", ref _ic573[71]), "yum", ref _mc574[137], t_570, P_571);
Call(hearts_35, V.Undef, t_570, ((V)(2D)));
InvokeC(t_570, "to", ref _mc574[138], ((V)(300D)), Lit(ref _sh[78], _ln[78], ((V)(1D))), ((V)("io")));
return default;
}, 2, "love", true)), Lit(ref _sh[84], _ln[84], ((V)(4D)), ((V)(1.15)), ((V)(0.8)), ((V)("Snorts at it, big messy chomps with crumbs everywhere, oinks, pats his belly.")), Fn((V _arrowThis582, int _argc575, V t_581, V _a578, V _a579, V _a580, V[] _rest576) => {
MC[] _mc583 = _mc;
InvokeC(InvokeC(t_581, "to", ref _mc583[139], ((V)(80D)), Lit(ref _sh[81], _ln[81], ((V)(0.06)), ((V)(0.1)), ((V)(0.75))), ((V)("o"))), "to", ref _mc583[140], ((V)(170D)), Lit(ref _sh[80], _ln[80], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
Call(sniffF_31, V.Undef, t_581, ((V)(2D)));
return default;
}, 1, "pre", true), Fn((V _arrowThis591, int _argc584, V t_590, V _a587, V _a588, V _a589, V[] _rest585) => {
Call(pat_38, V.Undef, t_590, ((V)(2D)));
return default;
}, 1, "post", true), Fn((V _arrowThis599, int _argc592, V t_598, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc600 = _mc;
Call(oink_39, V.Undef, t_598);
InvokeC(t_598, "to", ref _mc600[141], ((V)(160D)), Lit(ref _sh[82], _ln[82], ((V)(0.12)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(jelly_18, V.Undef, t_598, ((V)(0.1)), ((V)(4D)), ((V)(230D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis608, int _argc601, V t_607, V _a604, V _a605, V _a606, V[] _rest602) => {
MC[] _mc609 = _mc;
Call(oink_39, V.Undef, t_607);
Call(hearts_35, V.Undef, t_607, ((V)(2D)));
InvokeC(t_607, "to", ref _mc609[142], ((V)(160D)), Lit(ref _sh[83], _ln[83], ((V)(0.12)), ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(jelly_18, V.Undef, t_607, ((V)(0.1)), ((V)(4D)), ((V)(230D)));
return default;
}, 1, "love", true)), Lit(ref _sh[96], _ln[96], ((V)(95D)), ((V)(1.4)), ((V)(0.35)), ((V)(1.1)), ((V)(0.45)), ((V)((-16D))), ((V)("Quick nibbly bites, stuffs his cheeks (they stay puffed), pats them, then swallows.")), Fn((V _arrowThis617, int _argc610, V t_616, V _a613, V _a614, V _a615, V[] _rest611) => {
Invoke(t_616, "osc", ((V)(500D)), ((V)(4D)), Lit(ref _sh[85], _ln[85], ((V)(0.025)), ((V)((-0.06))), ((V)(0.8))), Lit(ref _sh[86], _ln[86], ((V)(0D)), ((V)((-0.1))), ((V)(1D))), ((V)("o")));
return default;
}, 1, "pre", true), Fn((V _arrowThis627, int _argc618, V t_624, V P_625, V C_626, V _a623, V[] _rest619) => {
MC[] _mc629 = _mc;
V v_628 = default;
v_628 = InvokeC(C_626, "end", ref _mc629[143]);
InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_624, "to", ref _mc629[144], ((V)(260D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(1D)), ((V)((-15D)))), Lit(ref _sh[91], _ln[91], ((V)(Max(0.9, ToNum(v_628)))), ((V)(1D)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(600D)), ((V)(2D)), Lit(ref _sh[89], _ln[89], ((V)((-16D))), ((V)((-14D)))), Lit(ref _sh[90], _ln[90], ((V)((-14D))), ((V)((-16D)))), ((V)("io"))), "to", ref _mc629[145], ((V)(220D)), Call(o_13, V.Undef, NOHANDS_14), ((V)("io"))), "to", ref _mc629[146], ((V)(800D)), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(0.03))), ((V)("io"))), "e", ref _mc629[147], ((V)("gulp"))), "to", ref _mc629[148], ((V)(200D)), Lit(ref _sh[87], _ln[87], ((V)(0D))), ((V)("io")));
return default;
}, 3, "post", true), Fn((V _arrowThis637, int _argc630, V t_636, V _a633, V _a634, V _a635, V[] _rest631) => {
MC[] _mc638 = _mc;
InvokeC(t_636, "to", ref _mc638[149], ((V)(160D)), Lit(ref _sh[92], _ln[92], ((V)(1D)), ((V)(1D))), ((V)("io")));
{
double i_639 = 0;
i_639 = 0D;
while (true) {
if (!((i_639 < 3D))) break;
InvokeC(InvokeC(t_636, "to", ref _mc638[150], ((V)(110D)), Lit(ref _sh[94], _ln[94], ((V)(0.05)), ((V)(1D))), ((V)("o"))), "to", ref _mc638[151], ((V)(130D)), Lit(ref _sh[93], _ln[93], ((V)(0D)), ((V)(0D))), ((V)("io")));
i_639++;
}
}
return default;
}, 1, "yum", true), Fn((V _arrowThis648, int _argc641, V t_647, V _a644, V _a645, V _a646, V[] _rest642) => {
MC[] _mc650 = _mc;
IC[] _ic649 = _ic;
Call(hearts_35, V.Undef, t_647, ((V)(2D)));
InvokeC(GetC(CARDS_42, "nibbles", ref _ic649[72]), "yum", ref _mc650[152], t_647);
InvokeC(t_647, "to", ref _mc650[153], ((V)(200D)), Lit(ref _sh[95], _ln[95], ((V)(1D))), ((V)("io")));
return default;
}, 1, "love", true)), Lit(ref _sh[106], _ln[106], ((V)(0.45)), ((V)(140D)), ((V)(0.9)), ((V)("Glances around shyly first, small careful bites, blushes.")), Fn((V _arrowThis658, int _argc651, V t_657, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc659 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_657, "to", ref _mc659[154], ((V)(300D)), Lit(ref _sh[99], _ln[99], ((V)((-0.25))), ((V)((-0.6))), ((V)(0.6))), ((V)("io"))), "wait", ref _mc659[155], ((V)(200D))), "to", ref _mc659[156], ((V)(400D)), Lit(ref _sh[98], _ln[98], ((V)(0.25)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc659[157], ((V)(200D))), "to", ref _mc659[158], ((V)(300D)), Lit(ref _sh[97], _ln[97], ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis667, int _argc660, V t_666, V _a663, V _a664, V _a665, V[] _rest661) => {
MC[] _mc668 = _mc;
return InvokeC(InvokeC(InvokeC(t_666, "to", ref _mc668[159], ((V)(300D)), Lit(ref _sh[101], _ln[101], ((V)(1D)), ((V)(0.6)), ((V)(0.4)), ((V)((-0.08)))), ((V)("io"))), "wait", ref _mc668[160], ((V)(300D))), "to", ref _mc668[161], ((V)(250D)), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis676, int _argc669, V t_675, V _a672, V _a673, V _a674, V[] _rest670) => {
MC[] _mc677 = _mc;
InvokeC(t_675, "to", ref _mc677[162], ((V)(200D)), Lit(ref _sh[102], _ln[102], ((V)(1D)), ((V)(0.9)), ((V)(0.8))), ((V)("io")));
Call(swing_17, V.Undef, t_675, ((V)(1200D)), ((V)(3D)), Lit(ref _sh[103], _ln[103], ((V)(1.6)), ((V)(2.5)), ((V)((-2D)))));
return default;
}, 1, "yum", true), Fn((V _arrowThis685, int _argc678, V t_684, V _a681, V _a682, V _a683, V[] _rest679) => {
MC[] _mc686 = _mc;
Call(hearts_35, V.Undef, t_684, ((V)(1D)));
InvokeC(t_684, "to", ref _mc686[163], ((V)(300D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(2D)), ((V)((-18D)))), Lit(ref _sh[104], _ln[104], ((V)(1D)), ((V)(1D)), ((V)(0.7)))), ((V)("io")));
Call(swing_17, V.Undef, t_684, ((V)(1200D)), ((V)(3D)), Lit(ref _sh[105], _ln[105], ((V)(1.4)), ((V)(2D))));
InvokeC(t_684, "to", ref _mc686[164], ((V)(250D)), NOHANDS_14, ((V)("io")));
return default;
}, 1, "love", true)), Lit(ref _sh[113], _ln[113], ((V)(0.9)), ((V)(2D)), ((V)(0.6)), ((V)("Hops with excitement, wolfs it down, licks his nose, butt wiggle.")), Fn((V _arrowThis694, int _argc687, V t_693, V _a690, V _a691, V _a692, V[] _rest688) => {
return Call(jump_15, V.Undef, t_693, Lit(ref _sh[107], _ln[107], ((V)(6D)), ((V)(120D)), ((V)(170D)), ((V)(0.12)), ((V)(25D))));
}, 1, "pre", true), Fn((V _arrowThis702, int _argc695, V t_701, V _a698, V _a699, V _a700, V[] _rest696) => {
MC[] _mc703 = _mc;
return InvokeC(InvokeC(InvokeC(t_701, "to", ref _mc703[165], ((V)(150D)), Lit(ref _sh[110], _ln[110], ((V)(1D)), ((V)(0.35)), ((V)(0.12))), ((V)("o"))), "to", ref _mc703[166], ((V)(200D)), Lit(ref _sh[109], _ln[109], ((V)(0.4))), ((V)("io"))), "to", ref _mc703[167], ((V)(150D)), Lit(ref _sh[108], _ln[108], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis711, int _argc704, V t_710, V _a707, V _a708, V _a709, V[] _rest705) => {
MC[] _mc712 = _mc;
InvokeC(t_710, "to", ref _mc712[168], ((V)(150D)), Lit(ref _sh[111], _ln[111], ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)("io")));
Call(swing_17, V.Undef, t_710, ((V)(1000D)), ((V)(9D)), Lit(ref _sh[112], _ln[112], ((V)(5D)), ((V)(0.8)), ((V)(38D))));
Call(boof_41, V.Undef, t_710);
return default;
}, 1, "yum", true), Fn((V _arrowThis720, int _argc713, V t_719, V _a716, V _a717, V _a718, V[] _rest714) => {
MC[] _mc722 = _mc;
IC[] _ic721 = _ic;
Call(hearts_35, V.Undef, t_719, ((V)(2D)));
InvokeC(GetC(CARDS_42, "waffles", ref _ic721[73]), "yum", ref _mc722[169], t_719);
return default;
}, 1, "love", true)), Lit(ref _sh[116], _ln[116], ((V)(100D)), ((V)(1.6)), ((V)(0.5)), ((V)((-16D))), ((V)("Busy munching with a twitching nose, wheeks for joy.")), Fn((V _arrowThis730, int _argc723, V t_729, V _a726, V _a727, V _a728, V[] _rest724) => {
Invoke(t_729, "osc", ((V)(560D)), ((V)(4D)), Lit(ref _sh[114], _ln[114], ((V)(0.025)), ((V)(0.8))), Lit(ref _sh[115], _ln[115], ((V)(0D)), ((V)(1D))), ((V)("o")));
return default;
}, 1, "pre", true), Fn((V _arrowThis738, int _argc731, V t_737, V _a734, V _a735, V _a736, V[] _rest732) => {
return Call(wheek_40, V.Undef, t_737);
}, 1, "post", true), Fn((V _arrowThis746, int _argc739, V t_745, V _a742, V _a743, V _a744, V[] _rest740) => {
Call(popcorn_19, V.Undef, t_745, ((V)(10D)), ((V)(1D)), ((V)(500D)));
return default;
}, 1, "yum", true), Fn((V _arrowThis754, int _argc747, V t_753, V _a750, V _a751, V _a752, V[] _rest748) => {
Call(hearts_35, V.Undef, t_753, ((V)(2D)));
Call(popcorn_19, V.Undef, t_753, ((V)(10D)), ((V)(1D)), ((V)(500D)));
Call(popcorn_19, V.Undef, t_753, ((V)(8D)), ((V)((-1D))), ((V)(440D)));
return default;
}, 1, "love", true)), Lit(ref _sh[128], _ln[128], ((V)(0.4)), ((V)(0D)), ((V)(0.85)), ((V)(145D)), ((V)(0.85)), ((V)("Inspects it first, tiny dainty bites, savours with her eyes shut, dabs her mouth, chin up.")), Fn((V _arrowThis762, int _argc755, V t_761, V _a758, V _a759, V _a760, V[] _rest756) => {
MC[] _mc763 = _mc;
InvokeC(t_761, "to", ref _mc763[170], ((V)(320D)), Lit(ref _sh[117], _ln[117], ((V)(8D)), ((V)(0.4)), ((V)(0.6)), ((V)((-0.1)))), ((V)("io")));
Call(sniffF_31, V.Undef, t_761, ((V)(1D)));
InvokeC(InvokeC(t_761, "to", ref _mc763[171], ((V)(240D)), Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)(0D)), ((V)((-0.12)))), ((V)("io"))), "to", ref _mc763[172], ((V)(200D)), Lit(ref _sh[118], _ln[118], ((V)((-0.04)))), ((V)("io")));
return default;
}, 1, "pre", true), Fn((V _arrowThis771, int _argc764, V t_770, V _a767, V _a768, V _a769, V[] _rest765) => {
MC[] _mc772 = _mc;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_770, "to", ref _mc772[173], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-15D)))), Lit(ref _sh[124], _ln[124], ((V)(18D)))), ((V)("io"))), "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[122], _ln[122], ((V)((-13D)))), Lit(ref _sh[123], _ln[123], ((V)((-16D)))), ((V)("io"))), "to", ref _mc772[174], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D))), Lit(ref _sh[121], _ln[121], ((V)(0D)), ((V)(0.15)), ((V)(0.4)))), ((V)("io"))), "wait", ref _mc772[175], ((V)(250D))), "to", ref _mc772[176], ((V)(250D)), Lit(ref _sh[120], _ln[120], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "post", true), Fn((V _arrowThis780, int _argc773, V t_779, V _a776, V _a777, V _a778, V[] _rest774) => {
MC[] _mc781 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_779, "to", ref _mc781[177], ((V)(400D)), Lit(ref _sh[127], _ln[127], ((V)(0.15)), ((V)(1D)), ((V)(0.9))), ((V)("io"))), "to", ref _mc781[178], ((V)(500D)), Lit(ref _sh[126], _ln[126], ((V)(0.35))), ((V)("io"))), "wait", ref _mc781[179], ((V)(300D))), "to", ref _mc781[180], ((V)(300D)), Lit(ref _sh[125], _ln[125], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "yum", true), Fn((V _arrowThis789, int _argc782, V t_788, V _a785, V _a786, V _a787, V[] _rest783) => {
MC[] _mc791 = _mc;
IC[] _ic790 = _ic;
Call(hearts_35, V.Undef, t_788, ((V)(1D)));
InvokeC(GetC(CARDS_42, "duchess", ref _ic790[74]), "yum", ref _mc791[181], t_788);
return default;
}, 1, "love", true)), Lit(ref _sh[140], _ln[140], ((V)(150D)), ((V)(12.5)), ((V)("Shares with her pup: the pup gets one of the bites, then hearts.")), Fn((V _arrowThis800, int _argc792, V C_798, V P_799, V _a796, V _a797, V[] _rest793) => {
return Fn((V _arrowThis809, int _argc801, V t_807, V H_808, V _a805, V _a806, V[] _rest802) => {
MC[] _mc812 = _mc;
IC[] _ic811 = _ic;
V L_810 = default;
L_810 = (SEq(H_808, GetC(HOLD_25, "two", ref _ic811[75])) ? Call(both_12, V.Undef, ((V)(7D)), ((V)(10D))) : Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)(10D))));
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_807, "to", ref _mc812[182], ((V)(380D)), Call(o_13, V.Undef, L_810, Lit(ref _sh[132], _ln[132], ((V)((-0.28))), ((V)(0.9)), ((V)(1D)))), ((V)("io"))), "wait", ref _mc812[183], ((V)(120D))), "to", ref _mc812[184], ((V)(110D)), Lit(ref _sh[131], _ln[131], ((V)(0.03))), ((V)("o"))), "e", ref _mc812[185], ((V)("bite"))), "e", ref _mc812[186], ((V)("emit")), ((V)("crumb")), Arr(((V)(50D)), ((V)(70D))), ((V)(2D))), "to", ref _mc812[187], ((V)(200D)), Lit(ref _sh[130], _ln[130], ((V)(0D))), ((V)("io"))), "to", ref _mc812[188], ((V)(300D)), Lit(ref _sh[129], _ln[129], ((V)(1D))), ((V)("io")));
Call(hearts_35, V.Undef, t_807, ((V)(1D)));
InvokeC(InvokeC(t_807, "wait", ref _mc812[189], ((V)(250D))), "to", ref _mc812[190], ((V)(320D)), Call(o_13, V.Undef, GetC(H_808, "chest", ref _ic811[76]), Lit(ref _sh[133], _ln[133], ((V)(0D)), ((V)(0.2)), ((V)(0D)))), ((V)("io")));
return default;
}, 2, "", true);
}, 2, "share", true), Fn((V _arrowThis820, int _argc813, V t_819, V _a816, V _a817, V _a818, V[] _rest814) => {
MC[] _mc821 = _mc;
return InvokeC(InvokeC(InvokeC(t_819, "to", ref _mc821[191], ((V)(350D)), Lit(ref _sh[135], _ln[135], ((V)((-0.25))), ((V)(0.8)), ((V)(1D))), ((V)("io"))), "wait", ref _mc821[192], ((V)(300D))), "to", ref _mc821[193], ((V)(300D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "post", true), Fn((V _arrowThis829, int _argc822, V t_828, V _a825, V _a826, V _a827, V[] _rest823) => {
MC[] _mc832 = _mc;
Call(hearts_35, V.Undef, t_828, ((V)(1D)));
{
double i_830 = 0;
i_830 = 0D;
while (true) {
if (!((i_830 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_828, "to", ref _mc832[194], ((V)(200D)), Lit(ref _sh[139], _ln[139], ((V)(0.1)), ((V)(1D)), ((V)(1D))), ((V)("io"))), "to", ref _mc832[195], ((V)(240D)), Lit(ref _sh[138], _ln[138], ((V)((-0.05))), ((V)(2D))), ((V)("o"))), "to", ref _mc832[196], ((V)(200D)), Lit(ref _sh[137], _ln[137], ((V)(0.03)), ((V)(0D))), ((V)("i"))), "to", ref _mc832[197], ((V)(200D)), Lit(ref _sh[136], _ln[136], ((V)(0D))), ((V)("io")));
i_830++;
}
}
return default;
}, 1, "yum", true), Fn((V _arrowThis840, int _argc833, V t_839, V _a836, V _a837, V _a838, V[] _rest834) => {
MC[] _mc842 = _mc;
IC[] _ic841 = _ic;
Call(hearts_35, V.Undef, t_839, ((V)(2D)));
InvokeC(GetC(CARDS_42, "mamapaws", ref _ic841[77]), "yum", ref _mc842[198], t_839);
return default;
}, 1, "love", true)), Lit(ref _sh[154], _ln[154], ((V)("Eats with his tongue - zap! - and swallows by squeezing his eyes shut, throat puffing.")), Fn((V _arrowThis850, int _argc843, V t_849, V _a846, V _a847, V _a848, V[] _rest844) => {
MC[] _mc851 = _mc;
InvokeC(t_849, "to", ref _mc851[199], ((V)(250D)), Lit(ref _sh[141], _ln[141], ((V)(0.7)), ((V)((-0.08)))), ((V)("io")));
Call(croak_20, V.Undef, t_849, ((V)(1D)), ((V)(380D)));
return default;
}, 1, "pre", true), Fn((V _arrowThis860, int _argc852, V C_858, V P_859, V _a856, V _a857, V[] _rest853) => {
return Fn((V _arrowThis870, int _argc861, V t_867, V H_868, V last_869, V _a866, V[] _rest862) => {
MC[] _mc872 = _mc;
IC[] _ic871 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_867, "to", ref _mc872[200], ((V)(160D)), Call(o_13, V.Undef, GetC(H_868, "chest", ref _ic871[78]), Lit(ref _sh[144], _ln[144], ((V)(0.7)), ((V)((-0.08))), ((V)(0.06)))), ((V)("io"))), "to", ref _mc872[201], ((V)(70D)), Lit(ref _sh[143], _ln[143], ((V)(1D)), ((V)(0.6)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc872[202], ((V)("bite"))), "e", ref _mc872[203], ((V)("emit")), ((V)("crumb")), ((V)("mouth")), ((V)(1D))), "to", ref _mc872[204], ((V)(110D)), Lit(ref _sh[142], _ln[142], ((V)(0D)), ((V)(0D)), ((V)(0.07))), ((V)("io")));
if (Truthy(last_869)) {
InvokeC(t_867, "e", ref _mc872[205], ((V)("done")));
}
return t_867;
return default;
}, 3, "", true);
}, 2, "bite", true), Fn((V _arrowThis881, int _argc873, V C_879, V P_880, V _a877, V _a878, V[] _rest874) => {
return Fn((V _arrowThis890, int _argc882, V t_888, V n_889, V _a886, V _a887, V[] _rest883) => {
MC[] _mc891 = _mc;
return InvokeC(InvokeC(InvokeC(t_888, "to", ref _mc891[206], ((V)(120D)), Lit(ref _sh[146], _ln[146], ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.06)), ((V)((-0.05)))), ((V)("io"))), "wait", ref _mc891[207], ((V)(Min(450D, (110D * ToNum(n_889)))))), "to", ref _mc891[208], ((V)(160D)), Lit(ref _sh[145], _ln[145], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
}, 2, "chew", true), Fn((V _arrowThis900, int _argc892, V C_898, V P_899, V _a896, V _a897, V[] _rest893) => {
return Fn((V _arrowThis908, int _argc901, V t_907, V _a904, V _a905, V _a906, V[] _rest902) => {
MC[] _mc909 = _mc;
return InvokeC(InvokeC(InvokeC(t_907, "to", ref _mc909[209], ((V)(100D)), Lit(ref _sh[148], _ln[148], ((V)(0.04))), ((V)("o"))), "e", ref _mc909[210], ((V)("gulp"))), "to", ref _mc909[211], ((V)(140D)), Lit(ref _sh[147], _ln[147], ((V)(0D))), ((V)("io")));
}, 1, "", true);
}, 2, "gulp", true), Fn((V _arrowThis918, int _argc910, V C_916, V P_917, V _a914, V _a915, V[] _rest911) => {
return Fn((V _arrowThis927, int _argc919, V t_925, V H_926, V _a923, V _a924, V[] _rest920) => {
MC[] _mc929 = _mc;
IC[] _ic928 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_925, "to", ref _mc929[212], ((V)(200D)), Call(o_13, V.Undef, GetC(H_926, "chest", ref _ic928[79]), Lit(ref _sh[151], _ln[151], ((V)(0.7)), ((V)(0.06)))), ((V)("io"))), "to", ref _mc929[213], ((V)(80D)), Lit(ref _sh[150], _ln[150], ((V)(1D)), ((V)(0.8)), ((V)((-0.05)))), ((V)("o"))), "e", ref _mc929[214], ((V)("bite"))), "e", ref _mc929[215], ((V)("done"))), "to", ref _mc929[216], ((V)(130D)), Lit(ref _sh[149], _ln[149], ((V)(0D)), ((V)(0D)), ((V)(1.1)), ((V)(0.08))), ((V)("io")));
return InvokeC(C_916, "chew", ref _mc929[217], t_925, ((V)(4D)));
return default;
}, 2, "", true);
}, 2, "whole", true), Fn((V _arrowThis938, int _argc930, V C_936, V P_937, V _a934, V _a935, V[] _rest931) => {
return Fn((V _arrowThis947, int _argc939, V t_945, V H_946, V _a943, V _a944, V[] _rest940) => {
MC[] _mc948 = _mc;
InvokeC(C_936, "bite", ref _mc948[218], t_945, H_946, (false ? V.True : V.False));
InvokeC(C_936, "chew", ref _mc948[219], t_945, ((V)(3D)));
InvokeC(C_936, "bite", ref _mc948[220], t_945, H_946, (true ? V.True : V.False));
return InvokeC(C_936, "chew", ref _mc948[221], t_945, ((V)(3D)));
return default;
}, 2, "", true);
}, 2, "big", true), Fn((V _arrowThis956, int _argc949, V t_955, V _a952, V _a953, V _a954, V[] _rest950) => {
return Call(croak_20, V.Undef, t_955, ((V)(1D)), ((V)(400D)));
}, 1, "post", true), Fn((V _arrowThis964, int _argc957, V t_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc965 = _mc;
InvokeC(t_963, "to", ref _mc965[222], ((V)(150D)), Lit(ref _sh[152], _ln[152], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(jump_15, V.Undef, t_963, Lit(ref _sh[153], _ln[153], ((V)(10D)), ((V)(130D)), ((V)(210D)), ((V)(0.22)), ((V)(45D))));
return default;
}, 1, "yum", true), Fn((V _arrowThis973, int _argc966, V t_972, V _a969, V _a970, V _a971, V[] _rest967) => {
MC[] _mc975 = _mc;
IC[] _ic974 = _ic;
Call(hearts_35, V.Undef, t_972, ((V)(2D)));
InvokeC(GetC(CARDS_42, "ribbit", ref _ic974[80]), "yum", ref _mc975[223], t_972);
return default;
}, 1, "love", true)));
meal_43 = Fn((V _arrowThis986, int _argc976, V key_982, V food_983, V f0_984, V P_985, V[] _rest977) => {
MC[] _mc996 = _mc;
IC[] _ic992 = _ic;
V f_987 = default;
V H_988 = default;
V t_989 = default;
V C_990 = default;
V r_991 = default;
f_987 = Object_assign(NewObj(0).V, f0_984, Lit(ref _sh[156], _ln[156], Arr()));
H_988 = GetK(HOLD_25, GetC(f_987, "hold", ref _ic992[81]));
t_989 = Call(TL_9, V.Undef, NewObj(0).V, ((GetK(CARD_21, key_982) is var _t993 && !Truthy(_t993) ? _t993 : GetC(GetK(CARD_21, key_982), "T", ref _ic992[82])) is var _t994 && Truthy(_t994) ? _t994 : ((V)(1D))));
C_990 = Call(prims_28, V.Undef, P_985);
Call((GetC(P_985, "recv", ref _ic992[83]) is var _t995 && Truthy(_t995) ? _t995 : recv_30), V.Undef, t_989, H_988, P_985);
if (Truthy(GetC(P_985, "pre", ref _ic992[84]))) {
InvokeC(P_985, "pre", ref _mc996[224], t_989, H_988, P_985, C_990);
}
if (Truthy(GetC(f_987, "pre", ref _ic992[85]))) {
InvokeC(f_987, "pre", ref _mc996[225], t_989, H_988);
}
InvokeK(STY_29, GetC(f_987, "style", ref _ic992[86]), t_989, H_988, f_987, C_990);
if (Truthy(GetC(P_985, "post", ref _ic992[87]))) {
InvokeC(P_985, "post", ref _mc996[226], t_989, P_985, C_990);
}
r_991 = GetC(f_987, "react", ref _ic992[88]);
if ((SEqS(r_991, "yum") || SEqS(r_991, "love"))) {
InvokeK(P_985, r_991, t_989, P_985);
} else {
if (SEqS(r_991, "sour")) {
Call(sour_33, V.Undef, t_989, P_985);
} else {
if (SEqS(r_991, "freeze")) {
Call(freeze_34, V.Undef, t_989, P_985);
} else {
InvokeK(REACT_26, r_991, t_989);
}
}
}
InvokeC(t_989, "rest", ref _mc996[227], ((V)(450D)));
return InvokeC(t_989, "done", ref _mc996[228], Object_assign(Lit(ref _sh[157], _ln[157], Call(foodProp_24, V.Undef, f_987, food_983)), (!GetC(P_985, "propZ", ref _ic992[90]).IsNullish ? Lit(ref _sh[158], _ln[158], GetC(P_985, "propZ", ref _ic992[89])) : NewObj(0).V)));
return default;
}, 4, "", true);
buildAll_44 = Fn((V _arrowThis1004, int _argc997, V CARDS_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
MC[] _mc1021 = _mc;
V ST_1005 = default;
ST_1005 = NewObj(0).V;
{
foreach (V _k1006 in ForInKeys(CARDS_1003)) {
V key_1007 = default;
key_1007 = _k1006;
V P_1008 = default;
V D_1009 = default;
P_1008 = Object_assign(Lit(ref _sh[159], _ln[159], key_1007), GetK(CARDS_1003, key_1007));
D_1009 = SetK(DESC_22, key_1007, (GetK(DESC_22, key_1007) is var _t1010 && Truthy(_t1010) ? _t1010 : NewObj(0).V));
InvokeC(Object_keys(FOODS_23), "forEach", ref _mc1021[229], Fn((V _arrowThis1018, int _argc1011, V food_1017, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
IC[] _ic1020 = _ic;
V f_1019 = default;
f_1019 = GetK(FOODS_23, food_1017);
SetK(ST_1005, ((V)(JsStrBuf.Begin().S("eat_").V(food_1017).S("@").V(key_1007).End())), Call(meal_43, V.Undef, key_1007, food_1017, f_1019, P_1008));
SetK(D_1009, ((V)(JsStrBuf.Begin().S("eat_").V(food_1017).End())), Arr(GetC(f_1019, "label", ref _ic1020[91]), ((V)(JsStrBuf.Begin().V(GetC(P_1008, "txt", ref _ic1020[92])).S(" ").V(GetC(f_1019, "d", ref _ic1020[93])).End()))));
return default;
}, 1, "", true));
}
}
InvokeC(R_8, "add", ref _mc1021[230], ST_1005);
return default;
}, 1, "", true);
SetC(R_8, "EATKIT", Lit(ref _sh[160], _ln[160], EAR_27, prims_28, STY_29, recv_30, sniffF_31, lipLick_32, sour_33, freeze_34, hearts_35, wagF_36, para_37, pat_38, meal_43, buildAll_44), ref _ic45[94]);
Call(buildAll_44, V.Undef, CARDS_42);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
