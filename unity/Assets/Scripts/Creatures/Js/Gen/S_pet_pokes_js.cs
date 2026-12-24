// pet-pokes.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_pet_pokes_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[LR]$", "");
_ic = NewIC(111);
_mc = NewMC(260);
_sh = new Shape[243];
_ln = new string[][] {
new string[] { "ear", "tail" },
new string[] { "ear", "tail" },
new string[] { "ear", "tail" },
new string[] { "ear" },
new string[] { "ear" },
new string[] { "ear", "tail" },
new string[] { "ear" },
new string[] { "ear", "tail" },
new string[] { "ear" },
new string[] { "ear" },
new string[] { "ear", "noWalk", "earTap", "lbl" },
new string[] { "mittens", "biscuit", "truffle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "ribbit" },
new string[] { "sq", "pitch", "earL", "earR", "sqz" },
new string[] { "sq", "pitch", "earL", "earR" },
new string[] { "sq", "pitch", "sqz", "earL", "earR" },
new string[] { "pitch", "sq", "close", "cross", "ly", "mw" },
new string[] { "pitch", "sq", "close", "mw" },
new string[] { "pitch", "hyaw", "sq" },
new string[] { "sq", "pitch", "sqz", "ly", "armL", "armR" },
new string[] { "sq", "pitch", "sqz", "armL", "armR" },
new string[] { "bend", "sq", "armL", "armR" },
new string[] { "sq" },
new string[] { "lift", "sq", "wag", "armL", "armR" },
new string[] { "lift", "sq", "curl", "wag", "armL", "armR" },
new string[] { "curl", "wag", "sq", "wide" },
new string[] { "sq", "wide" },
new string[] { "ly", "pitch" },
new string[] { "lx", "ly", "hyaw", "htilt" },
new string[] { "lx", "ly", "hyaw" },
new string[] { "ly", "pitch" },
new string[] { "lx", "ly", "hyaw", "pitch", "twist" },
new string[] { "lx", "ly", "pitch", "hyaw" },
new string[] { "lx", "ly", "hyaw", "twist" },
new string[] { "ly", "cross" },
new string[] { "head", "ear", "cheek", "belly", "side", "foot", "tail", "nose", "eye" },
new string[] { "lx", "ly", "hyaw", "pitch", "htilt", "twist", "cross" },
new string[] { "head", "ear", "eye", "cheek", "nose", "side", "mouth" },
new string[] { "x", "lean" },
new string[] { "hap", "smile", "open", "sqz", "close" },
new string[] { "sq", "armL", "armR" },
new string[] { "sq", "armL", "armR", "htilt" },
new string[] { "open", "htilt" },
new string[] { "hyaw", "lx", "pitch", "htilt", "frown", "puff", "close" },
new string[] { "hyaw", "lx", "pitch", "htilt" },
new string[] { "frown", "puff", "close" },
new string[] { "sqz", "open" },
new string[] { "pitch", "open", "sq" },
new string[] { "pitch", "open", "sqz", "close", "sq" },
new string[] { "pitch", "open", "close", "sq" },
new string[] { "pitch", "open", "sq" },
new string[] { "pitch", "open", "close", "sq", "cross", "ly" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "tongue", "open", "pitch" },
new string[] { "tongue", "open", "pitch" },
new string[] { "tongue", "open" },
new string[] { "wag" },
new string[] { "htilt", "hyaw", "x", "close" },
new string[] { "htilt", "x" },
new string[] { "htilt", "x" },
new string[] { "htilt", "hyaw", "close", "hap", "smile", "blush", "pitch" },
new string[] { "P", "env", "head", "roll", "ear", "chest" },
new string[] { "sq", "pitch", "mw", "close" },
new string[] { "sq", "pitch", "mw", "close" },
new string[] { "sq", "open" },
new string[] { "open", "mw", "sq", "pitch", "earL", "earR" },
new string[] { "open", "mw", "sq", "pitch", "earL", "earR" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "pitch", "open" },
new string[] { "pitch", "open", "mw", "sq" },
new string[] { "lx", "wide", "sq" },
new string[] { "lx" },
new string[] { "lx" },
new string[] { "wide", "sq" },
new string[] { "sq", "pitch", "close", "armL", "armR" },
new string[] { "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sq", "pitch", "close", "armL", "armR", "blush", "smile" },
new string[] { "hyaw", "lx", "ly", "pitch" },
new string[] { "blush", "smile", "hyaw", "lx", "ly", "pitch" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "frown", "puff" },
new string[] { "frown", "puff", "smile" },
new string[] { "frown" },
new string[] { "frown" },
new string[] { "frown", "puff" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "pitch", "close", "hap", "smile", "tongue", "open" },
new string[] { "pitch", "close" },
new string[] { "htilt", "lx" },
new string[] { "hap", "smile" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile" },
new string[] { "hap", "smile", "tongue" },
new string[] { "tongue", "open" },
new string[] { "pitch", "sq", "close", "hap", "smile", "tongue", "open", "ly" },
new string[] { "pitch", "close", "sq" },
new string[] { "pitch", "sq", "armL", "armR", "hap", "smile", "open" },
new string[] { "pitch", "sq", "armL", "armR" },
new string[] { "spin" },
new string[] { "spin", "hyaw", "lx" },
new string[] { "spin", "twist", "hyaw", "tongue", "open", "hap" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile" },
new string[] { "puff", "hap", "smile" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "curl" },
new string[] { "curl" },
new string[] { "open", "mw", "curl" },
new string[] { "open", "mw" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "cross", "ly" },
new string[] { "sq", "pitch", "mw" },
new string[] { "sq", "pitch", "mw" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "close" },
new string[] { "hLy", "hRy", "pitch" },
new string[] { "hLy", "hRy", "pitch" },
new string[] { "close", "pitch", "winkL", "winkR" },
new string[] { "open", "wide" },
new string[] { "puff", "open" },
new string[] { "puff", "wide" },
new string[] { "x", "lean" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "spin" },
new string[] { "spin", "hyaw", "lx" },
new string[] { "spin", "hyaw", "lx" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "close", "ly" },
new string[] { "sq", "pitch", "close" },
new string[] { "sq", "pitch", "close", "ly", "blush", "smile" },
new string[] { "armL", "armR", "htilt", "sq" },
new string[] { "armL", "armR", "htilt", "sq" },
new string[] { "cross", "ly" },
new string[] { "mw", "sq" },
new string[] { "mw", "sq" },
new string[] { "blush" },
new string[] { "lx", "blush" },
new string[] { "lx" },
new string[] { "sq", "pitch", "close", "armL", "armR" },
new string[] { "spin" },
new string[] { "spin", "x" },
new string[] { "sq", "pitch", "close", "armL", "armR", "blush" },
new string[] { "blush" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "hap", "smile" },
new string[] { "htilt", "earL", "earR" },
new string[] { "htilt", "earL", "earR" },
new string[] { "P", "env", "head", "roll", "ear", "chest", "body", "tail" },
new string[] { "tongue", "open", "hap", "smile" },
new string[] { "cross", "ly" },
new string[] { "tongue", "open", "hap" },
new string[] { "tongue", "open" },
new string[] { "sq", "armL", "armR", "hap", "smile", "tongue", "open", "pitch" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "sq", "armL", "armR", "pitch" },
new string[] { "pitch", "sq", "armL", "armR", "hap", "smile" },
new string[] { "tilt", "wag" },
new string[] { "pitch", "sq", "armL", "armR" },
new string[] { "tilt", "x", "wag" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "cross", "ly" },
new string[] { "sq", "mw" },
new string[] { "sq", "mw" },
new string[] { "x", "winkL", "winkR" },
new string[] { "close", "hap", "smile", "htilt" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "close", "htilt" },
new string[] { "x", "lean" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "wide", "open", "mw" },
new string[] { "wide", "pitch", "open", "mw" },
new string[] { "pitch", "close" },
new string[] { "cross", "ly" },
new string[] { "close", "frown" },
new string[] { "close", "frown", "winkL", "winkR" },
new string[] { "close" },
new string[] { "pitch" },
new string[] { "wide", "frown", "ly" },
new string[] { "frown", "pitch" },
new string[] { "frown", "pitch" },
new string[] { "pitch", "close" },
new string[] { "close", "frown" },
new string[] { "wag", "curl" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "hap", "smile" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "pitch", "ly", "htilt" },
new string[] { "cross", "ly" },
new string[] { "hap", "smile" },
new string[] { "pitch", "ly", "winkL", "winkR" },
new string[] { "hap", "smile" },
new string[] { "pitch", "ly" },
new string[] { "pitch", "ly" },
new string[] { "hap", "smile" },
new string[] { "pitch", "ly" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "sq" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "cross", "ly" },
new string[] { "sq", "puff", "pitch", "hap", "smile" },
new string[] { "sq", "puff" },
new string[] { "tongue", "open", "sq", "pitch" },
new string[] { "tongue", "open", "pitch", "sq" },
new string[] { "winkL", "winkR" },
new string[] { "hap", "smile" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "h", "ant", "up", "c", "arm", "st" },
new string[] { "footR" },
new string[] { "footR" },
new string[] { "footR" },
new string[] { "h", "ant", "up", "c", "arm" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "mittens", "biscuit", "truffle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "ribbit" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "mittens", "biscuit", "truffle", "nibbles", "quill", "waffles", "poppy", "duchess", "mamapaws", "ribbit" },
new string[] { "head", "ear", "nose", "eye", "cheek", "belly", "side", "foot", "tail" },
new string[] { "h", "ant", "up", "c", "arm", "x" },
new string[] { "tap", "stretch" },
new string[] { "HIT", "SEE", "see", "unsee", "SPOT", "rub", "walkBack", "giggle", "hmph", "sneeze", "sniff", "lick", "para", "leanIn", "swat", "pawShake", "headShake", "snort", "freeze", "curl", "blushy", "happy", "pat", "smooth", "build" }
};
Call(Named(boot_58 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic57 = _ic;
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
V steps_18 = default;
V jelly_19 = default;
V popcorn_20 = default;
V croak_21 = default;
V CARD_22 = default;
V DESC_23 = default;
V BODY_24 = default;
V HIT_25 = default;
V SEE_26 = default;
V see_27 = default;
V unsee_28 = default;
V SPOT_29 = default;
V rub_30 = default;
V walkBack_31 = default;
V giggle_32 = default;
V hmph_33 = default;
V sneeze_34 = default;
V sniff_35 = default;
V lick_36 = default;
V wag_37 = default;
V para_38 = default;
V leanIn_39 = default;
V swat_40 = default;
V pawShake_41 = default;
V headShake_42 = default;
V snort_43 = default;
V boof_44 = default;
V wheek_45 = default;
V freeze_46 = default;
V curl_47 = default;
V blushy_48 = default;
V happy_49 = default;
V pat_50 = default;
V smooth_51 = default;
V RE_52 = default;
V TXT_53 = default;
V NAME_54 = default;
V SPOTS_55 = default;
V build_56 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(GV("window", ref _ic57[0]), "RiveRig", ref _ic57[1]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "PETLIB", ref _ic57[2])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic57[3]), "poke_head", ref _ic57[4]))))) {
Call(GV("setTimeout", ref _ic57[5]), V.Undef, boot_58.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "pokeV", ref _ic57[6]))) {
return default;
}
SetC(R_8, "pokeV", ((V)(1D)), ref _ic57[7]);
{ V _t59 = GetC(R_8, "PETLIB", ref _ic57[8]);
if (_t59.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t59));
{ V _t60 = Get(_t59, "TL");
TL_9 = _t60; }
{ V _t61 = Get(_t59, "S");
S_10 = _t61; }
{ V _t62 = Get(_t59, "hand");
hand_11 = _t62; }
{ V _t63 = Get(_t59, "both");
both_12 = _t63; }
{ V _t64 = Get(_t59, "o");
o_13 = _t64; }
{ V _t65 = Get(_t59, "NOHANDS");
NOHANDS_14 = _t65; }
{ V _t66 = Get(_t59, "jump");
jump_15 = _t66; }
{ V _t67 = Get(_t59, "shake");
shake_16 = _t67; }
{ V _t68 = Get(_t59, "swing");
swing_17 = _t68; }
{ V _t69 = Get(_t59, "steps");
steps_18 = _t69; }
{ V _t70 = Get(_t59, "jelly");
jelly_19 = _t70; }
{ V _t71 = Get(_t59, "popcorn");
popcorn_20 = _t71; }
{ V _t72 = Get(_t59, "croak");
croak_21 = _t72; }
{ V _t73 = Get(_t59, "CARD");
CARD_22 = _t73; }
{ V _t74 = Get(_t59, "DESC");
DESC_23 = _t74; } }
BODY_24 = Lit(ref _sh[11], _ln[11], Lit(ref _sh[0], _ln[0], ((V)(1D)), ((V)(1D))), Lit(ref _sh[1], _ln[1], ((V)(0.45)), ((V)(1D))), Lit(ref _sh[2], _ln[2], ((V)(1D)), ((V)(1D))), Lit(ref _sh[3], _ln[3], ((V)(0.8))), Lit(ref _sh[4], _ln[4], ((V)(0.6))), Lit(ref _sh[5], _ln[5], ((V)(1D)), ((V)(1D))), Lit(ref _sh[6], _ln[6], ((V)(0.8))), Lit(ref _sh[7], _ln[7], ((V)(0.9)), ((V)(1D))), Lit(ref _sh[8], _ln[8], ((V)(0.45))), Lit(ref _sh[10], _ln[10], ((V)(0D)), ((V)(1D)), Arr(((V)(33D)), ((V)(24D))), Lit(ref _sh[9], _ln[9], ((V)("eye dome")))));
HIT_25 = NewObj(9).Put("head", Fn((V _self75, int _argc76, V t_82, V s_83, V B_84, V _a81, V[] _rest77) => {
MC[] _mc87 = _mc;
IC[] _ic86 = _ic;
double e_85 = 0;
if (_self75.IsNullish) _self75 = GlobalV;
e_85 = (10D * ToNum(GetC(B_84, "ear", ref _ic86[9])));
return InvokeC(InvokeC(InvokeC(t_82, "to", ref _mc87[0], ((V)(70D)), Lit(ref _sh[14], _ln[14], ((V)(0.22)), ((V)((-0.2))), ((V)(1D)), ((V)(e_85)), ((V)(e_85))), ((V)("o"))), "to", ref _mc87[1], ((V)(150D)), Lit(ref _sh[13], _ln[13], ((V)((-0.08))), ((V)(0.08)), ((V)(((-e_85) * 0.4))), ((V)(((-e_85) * 0.4)))), ((V)("o"))), "to", ref _mc87[2], ((V)(180D)), Lit(ref _sh[12], _ln[12], ((V)(0.03)), ((V)((-0.02))), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 3, "head", false)).Put("ear", Fn((V _self88, int _argc89, V t_95, V s_96, V B_97, V _a94, V[] _rest90) => {
MC[] _mc101 = _mc;
IC[] _ic100 = _ic;
V k_98 = default;
V e_99 = default;
if (_self88.IsNullish) _self88 = GlobalV;
k_98 = Call(S_10, V.Undef, s_96);
e_99 = GetC(B_97, "ear", ref _ic100[10]);
return InvokeC(InvokeC(InvokeC(InvokeC(t_95, "to", ref _mc101[3], ((V)(60D)), NewObj(5).PutK(GetC(k_98, "ear", ref _ic100[15]), ((V)(((-22D) * ToNum(e_99))))).PutK(GetC(k_98, "wink", ref _ic100[16]), ((V)(1D))).Put("htilt", ((V)(((-ToNum(s_96)) * 7D)))).Put("hyaw", ((V)(((-ToNum(s_96)) * 0.12)))).Put("sq", ((V)(0.04))).V, ((V)("o"))), "to", ref _mc101[4], ((V)(140D)), NewObj(3).PutK(GetC(k_98, "ear", ref _ic100[14]), ((V)((12D * ToNum(e_99))))).Put("htilt", ((V)(((-ToNum(s_96)) * 4D)))).Put("sq", ((V)(0D))).V, ((V)("o"))), "to", ref _mc101[5], ((V)(160D)), NewObj(2).PutK(GetC(k_98, "ear", ref _ic100[13]), ((V)(((-5D) * ToNum(e_99))))).Put("htilt", ((V)(((-ToNum(s_96)) * 5D)))).V, ((V)("io"))), "to", ref _mc101[6], ((V)(160D)), NewObj(2).PutK(GetC(k_98, "ear", ref _ic100[11]), ((V)(0D))).PutK(GetC(k_98, "wink", ref _ic100[12]), ((V)(0D))).V, ((V)("io")));
return default;
}, 3, "ear", false)).Put("nose", Fn((V _self102, int _argc103, V t_109, V _a106, V _a107, V _a108, V[] _rest104) => {
MC[] _mc110 = _mc;
if (_self102.IsNullish) _self102 = GlobalV;
return InvokeC(InvokeC(t_109, "to", ref _mc110[7], ((V)(70D)), Lit(ref _sh[16], _ln[16], ((V)(0.2)), ((V)(0.06)), ((V)(0.7)), ((V)(0.85))), ((V)("o"))), "to", ref _mc110[8], ((V)(200D)), Lit(ref _sh[15], _ln[15], ((V)((-0.06))), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "nose", false)).Put("eye", Fn((V _self111, int _argc112, V t_118, V s_119, V _a116, V _a117, V[] _rest113) => {
MC[] _mc122 = _mc;
IC[] _ic121 = _ic;
V k_120 = default;
if (_self111.IsNullish) _self111 = GlobalV;
k_120 = Call(S_10, V.Undef, s_119);
return InvokeC(InvokeC(t_118, "to", ref _mc122[9], ((V)(55D)), NewObj(5).PutK(GetC(k_120, "wink", ref _ic121[17]), ((V)(1D))).Put("pitch", ((V)(0.12))).Put("hyaw", ((V)(((-ToNum(s_119)) * 0.15)))).Put("htilt", ((V)(((-ToNum(s_119)) * 4D)))).Put("sq", ((V)(0.06))).V, ((V)("o"))), "to", ref _mc122[10], ((V)(220D)), Lit(ref _sh[17], _ln[17], ((V)(0.04)), ((V)(((-ToNum(s_119)) * 0.08))), ((V)(0D))), ((V)("io")));
return default;
}, 2, "eye", false)).Put("cheek", Fn((V _self123, int _argc124, V t_130, V s_131, V _a128, V _a129, V[] _rest125) => {
MC[] _mc134 = _mc;
IC[] _ic133 = _ic;
V k_132 = default;
if (_self123.IsNullish) _self123 = GlobalV;
k_132 = Call(S_10, V.Undef, s_131);
return InvokeC(InvokeC(t_130, "to", ref _mc134[11], ((V)(80D)), NewObj(5).Put("htilt", ((V)(((-ToNum(s_131)) * 8D)))).Put("hyaw", ((V)(((-ToNum(s_131)) * 0.1)))).PutK(GetC(k_132, "wink", ref _ic133[19]), ((V)(0.7))).Put("sq", ((V)(0.04))).Put("puff", ((V)(0.3))).V, ((V)("o"))), "to", ref _mc134[12], ((V)(220D)), NewObj(4).Put("htilt", ((V)(((-ToNum(s_131)) * 5D)))).Put("sq", ((V)(0D))).Put("puff", ((V)(0.1))).PutK(GetC(k_132, "wink", ref _ic133[18]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "cheek", false)).Put("belly", Fn((V _self135, int _argc136, V t_142, V _a139, V _a140, V _a141, V[] _rest137) => {
MC[] _mc143 = _mc;
if (_self135.IsNullish) _self135 = GlobalV;
return InvokeC(InvokeC(t_142, "to", ref _mc143[13], ((V)(80D)), Lit(ref _sh[19], _ln[19], ((V)(0.16)), ((V)((-0.2))), ((V)(0.8)), ((V)(14D)), ((V)(14D))), ((V)("o"))), "to", ref _mc143[14], ((V)(220D)), Lit(ref _sh[18], _ln[18], ((V)(0.03)), ((V)((-0.16))), ((V)(0D)), ((V)(0.7)), ((V)(6D)), ((V)(6D))), ((V)("io")));
return default;
}, 1, "belly", false)).Put("side", Fn((V _self144, int _argc145, V t_151, V s_152, V _a149, V _a150, V[] _rest146) => {
MC[] _mc156 = _mc;
IC[] _ic155 = _ic;
double d_153 = 0;
V j_154 = default;
if (_self144.IsNullish) _self144 = GlobalV;
d_153 = (-ToNum(s_152));
j_154 = Call(S_10, V.Undef, ((V)((-ToNum(s_152)))));
return InvokeC(InvokeC(InvokeC(t_151, "to", ref _mc156[15], ((V)(80D)), NewObj(7).Put("bend", ((V)((d_153 * 6D)))).Put("x", ((V)((d_153 * 1.2)))).Put("sq", ((V)(0.05))).Put("wide", ((V)(0.6))).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).PutK(GetC(j_154, "foot", ref _ic155[21]), ((V)(2.5))).V, ((V)("o"))), "to", ref _mc156[16], ((V)(200D)), NewObj(5).Put("bend", ((V)((d_153 * 2D)))).Put("x", ((V)((d_153 * 3D)))).PutK(GetC(j_154, "foot", ref _ic155[20]), ((V)(0D))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).V, ((V)("io"))), "to", ref _mc156[17], ((V)(180D)), Lit(ref _sh[20], _ln[20], ((V)(((-d_153) * 1D))), ((V)(0.02)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", false)).Put("foot", Fn((V _self157, int _argc158, V t_164, V s_165, V _a162, V _a163, V[] _rest159) => {
MC[] _mc168 = _mc;
IC[] _ic167 = _ic;
V k_166 = default;
if (_self157.IsNullish) _self157 = GlobalV;
k_166 = Call(S_10, V.Undef, s_165);
return InvokeC(InvokeC(t_164, "to", ref _mc168[18], ((V)(70D)), NewObj(7).PutK(GetC(k_166, "foot", ref _ic167[23]), ((V)(5D))).Put("sq", ((V)((-0.04)))).Put("wide", ((V)(0.7))).Put("bend", ((V)((ToNum(s_165) * 2D)))).Put("x", ((V)(((-ToNum(s_165)) * 0.6)))).Put("armL", ((V)(22D))).Put("armR", ((V)(22D))).V, ((V)("o"))), "to", ref _mc168[19], ((V)(220D)), NewObj(5).PutK(GetC(k_166, "foot", ref _ic167[22]), ((V)(3D))).Put("sq", ((V)(0D))).Put("bend", ((V)((ToNum(s_165) * 1D)))).Put("armL", ((V)(10D))).Put("armR", ((V)(10D))).V, ((V)("io")));
return default;
}, 2, "foot", false)).Put("tail", Fn((V _self169, int _argc170, V t_176, V s_177, V B_178, V _a175, V[] _rest171) => {
MC[] _mc180 = _mc;
IC[] _ic179 = _ic;
if (_self169.IsNullish) _self169 = GlobalV;
return InvokeC(InvokeC(InvokeC(InvokeC(t_176, "to", ref _mc180[20], ((V)(70D)), (Truthy(GetC(B_178, "tail", ref _ic179[26])) ? Lit(ref _sh[24], _ln[24], ((V)(0.9)), ((V)(28D)), ((V)(0.08)), ((V)(0.8))) : Lit(ref _sh[25], _ln[25], ((V)(0.08)), ((V)(0.8)))), ((V)("o"))), "to", ref _mc180[21], ((V)(240D)), Lit(ref _sh[23], _ln[23], ((V)(5D)), ((V)((-0.08))), ((V)((Truthy(GetC(B_178, "tail", ref _ic179[24])) ? 0.5 : 0D))), ((V)((Truthy(GetC(B_178, "tail", ref _ic179[25])) ? (-12D) : 0D))), ((V)(30D)), ((V)(30D))), ((V)("o"))), "to", ref _mc180[22], ((V)(220D)), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0.08)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc180[23], ((V)(150D)), Lit(ref _sh[21], _ln[21], ((V)(0D))), ((V)("io")));
return default;
}, 3, "tail", false)).V;
SEE_26 = Lit(ref _sh[34], _ln[34], Fn((V _arrowThis187, int _argc181, V _a183, V _a184, V _a185, V _a186, V[] _rest182) => {
return Lit(ref _sh[26], _ln[26], ((V)((-0.9))), ((V)(0.1)));
}, 0, "head", true), Fn((V _arrowThis195, int _argc188, V s_194, V _a191, V _a192, V _a193, V[] _rest189) => {
return Lit(ref _sh[27], _ln[27], ((V)((ToNum(s_194) * 0.8))), ((V)((-0.7))), ((V)((ToNum(s_194) * 0.2))), ((V)((ToNum(s_194) * 4D))));
}, 1, "ear", true), Fn((V _arrowThis203, int _argc196, V s_202, V _a199, V _a200, V _a201, V[] _rest197) => {
return Lit(ref _sh[28], _ln[28], ((V)((ToNum(s_202) * 0.6))), ((V)(0.3)), ((V)((ToNum(s_202) * 0.1))));
}, 1, "cheek", true), Fn((V _arrowThis210, int _argc204, V _a206, V _a207, V _a208, V _a209, V[] _rest205) => {
return Lit(ref _sh[29], _ln[29], ((V)(0.9)), ((V)((-0.25))));
}, 0, "belly", true), Fn((V _arrowThis218, int _argc211, V s_217, V _a214, V _a215, V _a216, V[] _rest212) => {
return Lit(ref _sh[30], _ln[30], ((V)((ToNum(s_217) * 0.9))), ((V)(0.5)), ((V)((ToNum(s_217) * 0.3))), ((V)((-0.1))), ((V)((ToNum(s_217) * 0.1))));
}, 1, "side", true), Fn((V _arrowThis226, int _argc219, V s_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return Lit(ref _sh[31], _ln[31], ((V)((ToNum(s_225) * 0.5))), ((V)(1D)), ((V)((-0.3))), ((V)((ToNum(s_225) * 0.15))));
}, 1, "foot", true), Fn((V _arrowThis233, int _argc227, V _a229, V _a230, V _a231, V _a232, V[] _rest228) => {
return Lit(ref _sh[32], _ln[32], ((V)(0.9)), ((V)(0.3)), ((V)(0.6)), ((V)(0.25)));
}, 0, "tail", true), Fn((V _arrowThis240, int _argc234, V _a236, V _a237, V _a238, V _a239, V[] _rest235) => {
return Lit(ref _sh[33], _ln[33], ((V)(0.6)), ((V)(1D)));
}, 0, "nose", true), Fn((V _arrowThis247, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
return NewObj(0).V;
}, 0, "eye", true));
see_27 = Fn((V _arrowThis258, int _argc248, V t_254, V spot_255, V s_256, V hold_257, V[] _rest249) => {
MC[] _mc264 = _mc;
V v_259 = default;
V ey_260 = default;
V hd_261 = default;
v_259 = InvokeK(SEE_26, spot_255, s_256);
ey_260 = NewObj(0).V;
hd_261 = NewObj(0).V;
{
foreach (V _k262 in ForInKeys(v_259)) {
V p_263 = default;
p_263 = _k262;
SetK((((SEqS(p_263, "lx") || SEqS(p_263, "ly")) || SEqS(p_263, "cross")) ? ey_260 : hd_261), p_263, GetK(v_259, p_263));
}
}
InvokeC(InvokeC(InvokeC(t_254, "to", ref _mc264[24], ((V)(110D)), ey_260, ((V)("o"))), "e", ref _mc264[25], ((V)("blink"))), "to", ref _mc264[26], ((V)(320D)), hd_261, ((V)("io")));
return (Truthy(hold_257) ? InvokeC(t_254, "wait", ref _mc264[27], hold_257) : t_254);
return default;
}, 4, "", true);
unsee_28 = Fn((V _arrowThis273, int _argc265, V t_271, V d_272, V _a269, V _a270, V[] _rest266) => {
MC[] _mc275 = _mc;
return InvokeC(t_271, "to", ref _mc275[28], (d_272 is var _t274 && Truthy(_t274) ? _t274 : ((V)(320D))), Lit(ref _sh[35], _ln[35], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
SPOT_29 = Lit(ref _sh[36], _ln[36], Fn((V _arrowThis283, int _argc276, V s_282, V _a279, V _a280, V _a281, V[] _rest277) => {
return Call(hand_11, V.Undef, s_282, ((V)((-2D))), ((V)((-30D))));
}, 1, "head", true), Fn((V _arrowThis291, int _argc284, V s_290, V _a287, V _a288, V _a289, V[] _rest285) => {
return Call(hand_11, V.Undef, s_290, ((V)((-6D))), ((V)((-31D))));
}, 1, "ear", true), Fn((V _arrowThis299, int _argc292, V s_298, V _a295, V _a296, V _a297, V[] _rest293) => {
return Call(hand_11, V.Undef, s_298, ((V)(6D)), ((V)((-27D))));
}, 1, "eye", true), Fn((V _arrowThis307, int _argc300, V s_306, V _a303, V _a304, V _a305, V[] _rest301) => {
return Call(hand_11, V.Undef, s_306, ((V)(2D)), ((V)((-18D))));
}, 1, "cheek", true), Fn((V _arrowThis314, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
return Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))));
}, 0, "nose", true), Fn((V _arrowThis322, int _argc315, V s_321, V _a318, V _a319, V _a320, V[] _rest316) => {
return Call(hand_11, V.Undef, s_321, ((V)((-3D))), ((V)((-2D))));
}, 1, "side", true), Fn((V _arrowThis330, int _argc323, V s_329, V _a326, V _a327, V _a328, V[] _rest324) => {
return Call(hand_11, V.Undef, s_329, ((V)(13D)), ((V)((-15D))));
}, 1, "mouth", true));
rub_30 = Fn((V _arrowThis342, int _argc331, V t_337, V s_338, V where_339, V n_340, V[] _rest332) => {
MC[] _mc348 = _mc;
IC[] _ic346 = _ic;
V h_343 = default;
V k_344 = default;
V x_341 = default;
x_341 = (_argc331 > 4 ? _rest332[0] : V.Undef);
s_338 = (s_338 is var _t345 && Truthy(_t345) ? _t345 : ((V)(1D)));
h_343 = InvokeK(SPOT_29, where_339, s_338);
k_344 = Call(S_10, V.Undef, s_338);
InvokeC(t_337, "to", ref _mc348[29], ((V)(300D)), Call(o_13, V.Undef, h_343, NewObj(1).PutK(GetC(k_344, "arm", ref _ic346[27]), ((V)((SEqS(where_339, "side") ? 0D : 22D)))).V, (x_341 is var _t347 && Truthy(_t347) ? _t347 : NewObj(0).V)), ((V)("io")));
{
double i_349 = 0;
i_349 = 0D;
while (true) {
if (!(Lt(((V)(i_349)), (n_340 is var _t351 && Truthy(_t351) ? _t351 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_337, "to", ref _mc348[30], ((V)(170D)), NewObj(2).PutK(GetC(k_344, "hx", ref _ic346[33]), Add(GetK(h_343, GetC(k_344, "hx", ref _ic346[32])), ((V)((LtN(s_338, 0D) ? 3D : (-3D)))))).PutK(GetC(k_344, "hy", ref _ic346[35]), ((V)((ToNum(GetK(h_343, GetC(k_344, "hy", ref _ic346[34]))) - 1.5)))).V, ((V)("io"))), "to", ref _mc348[31], ((V)(170D)), NewObj(2).PutK(GetC(k_344, "hx", ref _ic346[29]), GetK(h_343, GetC(k_344, "hx", ref _ic346[28]))).PutK(GetC(k_344, "hy", ref _ic346[31]), GetK(h_343, GetC(k_344, "hy", ref _ic346[30]))).V, ((V)("io")));
i_349++;
}
}
return InvokeC(t_337, "to", ref _mc348[32], ((V)(280D)), NewObj(5).PutK(GetC(k_344, "hx", ref _ic346[36]), ((V)(0D))).PutK(GetC(k_344, "hy", ref _ic346[37]), ((V)(0D))).PutK(GetC(k_344, "arm", ref _ic346[38]), ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).V, ((V)("io")));
return default;
}, 5, "", true);
walkBack_31 = Fn((V _arrowThis360, int _argc352, V t_358, V dur_359, V _a356, V _a357, V[] _rest353) => {
MC[] _mc364 = _mc;
IC[] _ic362 = _ic;
V a_361 = default;
a_361 = GetC(t_358, "t", ref _ic362[39]);
InvokeC(t_358, "to", ref _mc364[33], (dur_359 is var _t363 && Truthy(_t363) ? _t363 : ((V)(450D))), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)(0D))), ((V)("io")));
return Call(para_38, V.Undef, t_358, a_361, Fn((V _arrowThis372, int _argc365, V u_371, V _a368, V _a369, V _a370, V[] _rest366) => {
return Call(steps_18, V.Undef, u_371, (dur_359 is var _t373 && Truthy(_t373) ? _t373 : ((V)(450D))), ((V)(2D)), ((V)(2.2)));
}, 1, "", true));
return default;
}, 2, "", true);
giggle_32 = Fn((V _arrowThis383, int _argc374, V t_380, V n_381, V a_382, V _a379, V[] _rest375) => {
MC[] _mc385 = _mc;
a_382 = (a_382 is var _t384 && Truthy(_t384) ? _t384 : ((V)(1D)));
InvokeC(t_380, "to", ref _mc385[34], ((V)(160D)), Lit(ref _sh[38], _ln[38], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0D)), ((V)(0D))), ((V)("o")));
{
double i_386 = 0;
i_386 = 0D;
while (true) {
if (!(Lt(((V)(i_386)), (n_381 is var _t388 && Truthy(_t388) ? _t388 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_380, "to", ref _mc385[35], ((V)(130D)), Lit(ref _sh[40], _ln[40], ((V)((0.05 * ToNum(a_382)))), ((V)((8D * ToNum(a_382)))), ((V)((8D * ToNum(a_382)))), ((V)(((NumTruthy((i_386 % 2D)) ? 2D : (-2D)) * ToNum(a_382))))), ((V)("o"))), "to", ref _mc385[36], ((V)(150D)), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
i_386++;
}
}
return InvokeC(t_380, "to", ref _mc385[37], ((V)(200D)), Lit(ref _sh[41], _ln[41], ((V)(0.1)), ((V)(0D))), ((V)("io")));
return default;
}, 3, "", true);
hmph_33 = Fn((V _arrowThis397, int _argc389, V t_395, V away_396, V _a393, V _a394, V[] _rest390) => {
MC[] _mc398 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_395, "to", ref _mc398[38], ((V)(250D)), Lit(ref _sh[44], _ln[44], ((V)(0.55)), ((V)(0.35)), ((V)(0.35))), ((V)("io"))), "to", ref _mc398[39], ((V)(380D)), Lit(ref _sh[43], _ln[43], ((V)((ToNum(away_396) * 0.38))), ((V)((ToNum(away_396) * 0.6))), ((V)(0.12)), ((V)(((-ToNum(away_396)) * 3D)))), ((V)("io"))), "wait", ref _mc398[40], ((V)(500D))), "to", ref _mc398[41], ((V)(350D)), Lit(ref _sh[42], _ln[42], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
sneeze_34 = Fn((V _arrowThis407, int _argc399, V t_405, V a_406, V _a403, V _a404, V[] _rest400) => {
MC[] _mc409 = _mc;
a_406 = (a_406 is var _t408 && Truthy(_t408) ? _t408 : ((V)(1D)));
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_405, "to", ref _mc409[42], ((V)(260D)), Lit(ref _sh[50], _ln[50], ((V)((0.3 * ToNum(a_406)))), ((V)(0.4)), ((V)(0.6)), ((V)(((-0.06) * ToNum(a_406)))), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc409[43], ((V)(150D)), Lit(ref _sh[49], _ln[49], ((V)((0.22 * ToNum(a_406)))), ((V)(0.3)), ((V)((-0.03)))), ((V)("io"))), "to", ref _mc409[44], ((V)(240D)), Lit(ref _sh[48], _ln[48], ((V)((0.4 * ToNum(a_406)))), ((V)(0.55)), ((V)(0.85)), ((V)(((-0.1) * ToNum(a_406))))), ((V)("io"))), "to", ref _mc409[45], ((V)(80D)), Lit(ref _sh[47], _ln[47], ((V)(((-0.3) * ToNum(a_406)))), ((V)((0.9 * ToNum(a_406)))), ((V)(1D)), ((V)(0D)), ((V)((0.2 * ToNum(a_406))))), ((V)("o"))), "e", ref _mc409[46], ((V)("emit")), ((V)("sneeze")), ((V)("nose")), ((V)(Round((9D * ToNum(a_406)))))), "to", ref _mc409[47], ((V)(260D)), Lit(ref _sh[46], _ln[46], ((V)((-0.02))), ((V)(0.1)), ((V)(0D))), ((V)("io"))), "to", ref _mc409[48], ((V)(220D)), Lit(ref _sh[45], _ln[45], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
sniff_35 = Fn((V _arrowThis418, int _argc410, V t_416, V n_417, V _a414, V _a415, V[] _rest411) => {
return Invoke(t_416, "osc", ((V)((ToNum((n_417 is var _t419 && Truthy(_t419) ? _t419 : ((V)(3D)))) * 240D))), (n_417 is var _t420 && Truthy(_t420) ? _t420 : ((V)(3D))), Lit(ref _sh[51], _ln[51], ((V)(0.03)), ((V)(0.05)), ((V)(0.85))), Lit(ref _sh[52], _ln[52], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o")));
}, 2, "", true);
lick_36 = Fn((V _arrowThis429, int _argc421, V t_427, V n_428, V _a425, V _a426, V[] _rest422) => {
MC[] _mc433 = _mc;
{
double i_430 = 0;
i_430 = 0D;
while (true) {
if (!(Lt(((V)(i_430)), (n_428 is var _t432 && Truthy(_t432) ? _t432 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_427, "to", ref _mc433[49], ((V)(150D)), Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)(0.3)), ((V)(0.06))), ((V)("o"))), "to", ref _mc433[50], ((V)(200D)), Lit(ref _sh[53], _ln[53], ((V)(0.15)), ((V)(0.05)), ((V)(0D))), ((V)("io")));
i_430++;
}
}
return InvokeC(t_427, "to", ref _mc433[51], ((V)(150D)), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "", true);
wag_37 = Fn((V _arrowThis444, int _argc434, V t_440, V dur_441, V a_442, V n_443, V[] _rest435) => {
IC[] _ic446 = _ic;
V e_445 = default;
e_445 = Add(GetC(t_440, "t", ref _ic446[40]), ((V)((ToNum(dur_441) * 0D))));
return Call(swing_17, V.Undef, t_440, dur_441, (n_443 is var _t447 && Truthy(_t447) ? _t447 : ((V)(Max(3D, Round((ToNum(dur_441) / 160D)))))), Lit(ref _sh[56], _ln[56], (a_442 is var _t448 && Truthy(_t448) ? _t448 : ((V)(28D)))));
return default;
}, 4, "", true);
para_38 = Fn((V _arrowThis458, int _argc449, V t_455, V from_456, V fn_457, V _a454, V[] _rest450) => {
MC[] _mc461 = _mc;
IC[] _ic460 = _ic;
V e_459 = default;
e_459 = GetC(t_455, "t", ref _ic460[41]);
InvokeC(t_455, "at", ref _mc461[52], from_456);
Call(fn_457, V.Undef, t_455);
return InvokeC(t_455, "at", ref _mc461[53], ((V)(Max(ToNum(e_459), ToNum(GetC(t_455, "t", ref _ic460[42]))))));
return default;
}, 3, "", true);
leanIn_39 = Fn((V _arrowThis471, int _argc462, V t_468, V s_469, V x_470, V _a467, V[] _rest463) => {
MC[] _mc473 = _mc;
return InvokeC(InvokeC(Invoke(InvokeC(t_468, "to", ref _mc473[54], ((V)(320D)), Call(o_13, V.Undef, Lit(ref _sh[60], _ln[60], ((V)((ToNum(s_469) * 10D))), ((V)((ToNum(s_469) * 0.12))), ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((-0.05)))), (x_470 is var _t472 && Truthy(_t472) ? _t472 : NewObj(0).V)), ((V)("io"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[58], _ln[58], ((V)((ToNum(s_469) * 12D))), ((V)((ToNum(s_469) * 0.6)))), Lit(ref _sh[59], _ln[59], ((V)((ToNum(s_469) * 7D))), ((V)((ToNum(s_469) * 0.2)))), ((V)("io"))), "e", ref _mc473[55], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), "to", ref _mc473[56], ((V)(300D)), Lit(ref _sh[57], _ln[57], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 3, "", true);
swat_40 = Fn((V _arrowThis483, int _argc474, V t_480, V s_481, V n_482, V _a479, V[] _rest475) => {
MC[] _mc489 = _mc;
IC[] _ic488 = _ic;
V k_484 = default;
k_484 = Call(S_10, V.Undef, s_481);
{
double i_485 = 0;
i_485 = 0D;
while (true) {
if (!(Lt(((V)(i_485)), (n_482 is var _t487 && Truthy(_t487) ? _t487 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_480, "to", ref _mc489[57], ((V)(90D)), NewObj(5).PutK(GetC(k_484, "arm", ref _ic488[46]), ((V)(78D))).PutK(GetC(k_484, "hx", ref _ic488[47]), ((V)((LtN(s_481, 0D) ? (-4D) : 4D)))).PutK(GetC(k_484, "hy", ref _ic488[48]), ((V)((-6D)))).Put("sq", ((V)((-0.03)))).Put("frown", ((V)(0.4))).V, ((V)("o"))), "to", ref _mc489[58], ((V)(200D)), NewObj(4).PutK(GetC(k_484, "arm", ref _ic488[43]), ((V)(10D))).PutK(GetC(k_484, "hx", ref _ic488[44]), ((V)(0D))).PutK(GetC(k_484, "hy", ref _ic488[45]), ((V)(0D))).Put("sq", ((V)(0D))).V, ((V)("io")));
i_485++;
}
}
return t_480;
return default;
}, 3, "", true);
pawShake_41 = Fn((V _arrowThis499, int _argc490, V t_496, V s_497, V a_498, V _a495, V[] _rest491) => {
MC[] _mc503 = _mc;
IC[] _ic502 = _ic;
V k_500 = default;
k_500 = Call(S_10, V.Undef, s_497);
a_498 = (a_498 is var _t501 && Truthy(_t501) ? _t501 : ((V)(1D)));
InvokeC(t_496, "to", ref _mc503[59], ((V)(160D)), NewObj(2).PutK(GetC(k_500, "foot", ref _ic502[49]), ((V)((4D * ToNum(a_498))))).Put("bend", ((V)((ToNum(s_497) * 1.5)))).V, ((V)("io")));
InvokeC(Arr(((V)(1D)), ((V)(0.75)), ((V)(0.5)), ((V)(0.25))), "forEach", ref _mc503[61], Fn((V _arrowThis512, int _argc504, V m_510, V i_511, V _a508, V _a509, V[] _rest505) => {
MC[] _mc514 = _mc;
IC[] _ic513 = _ic;
return InvokeC(t_496, "to", ref _mc514[60], ((V)(110D)), NewObj(2).PutK(GetC(k_500, "foot", ref _ic513[50]), ((V)((((NumTruthy((ToNum(i_511) % 2D)) ? 4D : 2D) * ToNum(a_498)) + (1D - ToNum(m_510)))))).Put("htilt", ((V)(((NumTruthy((ToNum(i_511) % 2D)) ? 2D : (-2D)) * ToNum(m_510))))).V, ((V)("io")));
}, 2, "", true));
return InvokeC(t_496, "to", ref _mc503[62], ((V)(220D)), NewObj(3).PutK(GetC(k_500, "foot", ref _ic502[51]), ((V)(0D))).Put("bend", ((V)(0D))).Put("htilt", ((V)(0D))).V, ((V)("i")));
return default;
}, 3, "", true);
headShake_42 = Fn((V _arrowThis524, int _argc515, V t_521, V a_522, V P_523, V _a520, V[] _rest516) => {
return Call(shake_16, V.Undef, t_521, Lit(ref _sh[61], _ln[61], (P_523 is var _t525 && Truthy(_t525) ? _t525 : ((V)(95D))), Arr(((V)(0.6)), ((V)(1D)), ((V)(0.8)), ((V)(0.5)), ((V)(0.25))), ((V)((0.32 * ToNum((a_522 is var _t526 && Truthy(_t526) ? _t526 : ((V)(1D))))))), ((V)(4D)), ((V)(12D)), ((V)(0.08))));
}, 3, "", true);
snort_43 = Fn((V _arrowThis535, int _argc527, V t_533, V n_534, V _a531, V _a532, V[] _rest528) => {
MC[] _mc539 = _mc;
{
double i_536 = 0;
i_536 = 0D;
while (true) {
if (!(Lt(((V)(i_536)), (n_534 is var _t538 && Truthy(_t538) ? _t538 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_533, "to", ref _mc539[63], ((V)(80D)), Lit(ref _sh[63], _ln[63], ((V)(0.06)), ((V)(0.1)), ((V)(0.75)), ((V)(0.5))), ((V)("o"))), "to", ref _mc539[64], ((V)(170D)), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
i_536++;
}
}
return t_533;
return default;
}, 2, "", true);
boof_44 = Fn((V _arrowThis547, int _argc540, V t_546, V _a543, V _a544, V _a545, V[] _rest541) => {
MC[] _mc548 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_546, "to", ref _mc548[65], ((V)(110D)), Lit(ref _sh[66], _ln[66], ((V)(0.85)), ((V)(0.85)), ((V)((-0.07))), ((V)(0.12)), ((V)((-6D))), ((V)((-6D)))), ((V)("o"))), "e", ref _mc548[66], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc548[67], ((V)(200D)), Lit(ref _sh[65], _ln[65], ((V)(0.15)), ((V)(1D)), ((V)(0.03)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc548[68], ((V)(120D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
wheek_45 = Fn((V _arrowThis556, int _argc549, V t_555, V _a552, V _a553, V _a554, V[] _rest550) => {
MC[] _mc557 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(t_555, "to", ref _mc557[69], ((V)(130D)), Lit(ref _sh[69], _ln[69], ((V)(0.2)), ((V)(0.65)), ((V)(0.75)), ((V)((-0.04)))), ((V)("o"))), "e", ref _mc557[70], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc557[71], ((V)(220D)), Lit(ref _sh[68], _ln[68], ((V)(0.16)), ((V)(0.45))), ((V)("io"))), "to", ref _mc557[72], ((V)(180D)), Lit(ref _sh[67], _ln[67], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
}, 1, "", true);
freeze_46 = Fn((V _arrowThis566, int _argc558, V t_564, V ms_565, V _a562, V _a563, V[] _rest559) => {
MC[] _mc568 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_564, "to", ref _mc568[73], ((V)(70D)), Lit(ref _sh[73], _ln[73], ((V)(1D)), ((V)(0.05))), ((V)("o"))), "wait", ref _mc568[74], (ms_565 is var _t567 && Truthy(_t567) ? _t567 : ((V)(500D)))), "to", ref _mc568[75], ((V)(90D)), Lit(ref _sh[72], _ln[72], ((V)((-0.7)))), ((V)("o"))), "wait", ref _mc568[76], ((V)(260D))), "to", ref _mc568[77], ((V)(90D)), Lit(ref _sh[71], _ln[71], ((V)(0.7))), ((V)("o"))), "wait", ref _mc568[78], ((V)(260D))), "to", ref _mc568[79], ((V)(120D)), Lit(ref _sh[70], _ln[70], ((V)(0D)), ((V)(0.3)), ((V)(0D))), ((V)("io")));
}, 2, "", true);
curl_47 = Fn((V _arrowThis578, int _argc569, V t_575, V hold_576, V tremble_577, V _a574, V[] _rest570) => {
MC[] _mc579 = _mc;
InvokeC(t_575, "to", ref _mc579[80], ((V)(220D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[74], _ln[74], ((V)(0.17)), ((V)((-0.6))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o")));
if (Truthy(tremble_577)) {
InvokeC(Invoke(t_575, "osc", hold_576, ((V)(Round((ToNum(hold_576) / 90D)))), Lit(ref _sh[76], _ln[76], ((V)(0.4))), Lit(ref _sh[77], _ln[77], ((V)((-0.4)))), ((V)("io"))), "to", ref _mc579[81], ((V)(60D)), Lit(ref _sh[75], _ln[75], ((V)(0D))));
} else {
InvokeC(t_575, "wait", ref _mc579[82], hold_576);
}
return InvokeC(t_575, "to", ref _mc579[83], ((V)(500D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[78], _ln[78], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.6)))), ((V)("io")));
return default;
}, 3, "", true);
blushy_48 = Fn((V _arrowThis588, int _argc580, V t_586, V away_587, V _a584, V _a585, V[] _rest581) => {
MC[] _mc589 = _mc;
return InvokeC(InvokeC(InvokeC(t_586, "to", ref _mc589[84], ((V)(350D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(2D)), ((V)((-18D)))), Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(0.6)), ((V)((ToNum(away_587) * 0.25))), ((V)((ToNum(away_587) * 0.5))), ((V)(0.5)), ((V)((-0.08))))), ((V)("io"))), "wait", ref _mc589[85], ((V)(700D))), "to", ref _mc589[86], ((V)(350D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[79], _ln[79], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
}, 2, "", true);
happy_49 = Fn((V _arrowThis598, int _argc590, V t_596, V n_597, V _a594, V _a595, V[] _rest591) => {
MC[] _mc599 = _mc;
InvokeC(t_596, "to", ref _mc599[87], ((V)(180D)), Lit(ref _sh[81], _ln[81], ((V)(1D)), ((V)(1D))), ((V)("io")));
{
double i_600 = 0;
i_600 = 0D;
while (true) {
if (!(Lt(((V)(i_600)), (n_597 is var _t602 && Truthy(_t602) ? _t602 : ((V)(2D)))))) break;
InvokeC(InvokeC(InvokeC(t_596, "to", ref _mc599[88], ((V)(150D)), Lit(ref _sh[84], _ln[84], ((V)(0.08))), ((V)("io"))), "to", ref _mc599[89], ((V)(170D)), Lit(ref _sh[83], _ln[83], ((V)((-0.04))), ((V)(1.5))), ((V)("o"))), "to", ref _mc599[90], ((V)(160D)), Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0D))), ((V)("i")));
i_600++;
}
}
return t_596;
return default;
}, 2, "", true);
pat_50 = Fn((V _arrowThis611, int _argc603, V t_609, V n_610, V _a607, V _a608, V[] _rest604) => {
MC[] _mc612 = _mc;
InvokeC(t_609, "to", ref _mc612[91], ((V)(260D)), Call(both_12, V.Undef, ((V)(9D)), ((V)(0D))), ((V)("io")));
{
double i_613 = 0;
i_613 = 0D;
while (true) {
if (!(Lt(((V)(i_613)), (n_610 is var _t615 && Truthy(_t615) ? _t615 : ((V)(3D)))))) break;
InvokeC(InvokeC(t_609, "to", ref _mc612[92], ((V)(140D)), Lit(ref _sh[86], _ln[86], ((V)(2D)), ((V)((-1D))), ((V)(0.03))), ((V)("io"))), "to", ref _mc612[93], ((V)(140D)), Lit(ref _sh[85], _ln[85], ((V)((-1D))), ((V)(2D)), ((V)(0D))), ((V)("io")));
i_613++;
}
}
return InvokeC(t_609, "to", ref _mc612[94], ((V)(260D)), NOHANDS_14, ((V)("io")));
return default;
}, 2, "", true);
smooth_51 = Fn((V _arrowThis625, int _argc616, V t_622, V s_623, V where_624, V _a621, V[] _rest617) => {
MC[] _mc629 = _mc;
IC[] _ic628 = _ic;
V h_626 = default;
V k_627 = default;
h_626 = InvokeK(SPOT_29, where_624, s_623);
k_627 = Call(S_10, V.Undef, s_623);
return InvokeC(InvokeC(InvokeC(t_622, "to", ref _mc629[95], ((V)(320D)), Call(o_13, V.Undef, h_626, NewObj(2).PutK(GetC(k_627, "arm", ref _ic628[59]), ((V)(20D))).Put("close", ((V)(0.5))).V), ((V)("io"))), "to", ref _mc629[96], ((V)(420D)), NewObj(2).PutK(GetC(k_627, "hy", ref _ic628[56]), Add(GetK(h_626, GetC(k_627, "hy", ref _ic628[55])), ((V)(9D)))).PutK(GetC(k_627, "hx", ref _ic628[58]), Add(GetK(h_626, GetC(k_627, "hx", ref _ic628[57])), ((V)((LtN(s_623, 0D) ? (-2D) : 2D))))).V, ((V)("io"))), "to", ref _mc629[97], ((V)(300D)), NewObj(4).PutK(GetC(k_627, "hx", ref _ic628[52]), ((V)(0D))).PutK(GetC(k_627, "hy", ref _ic628[53]), ((V)(0D))).PutK(GetC(k_627, "arm", ref _ic628[54]), ((V)(0D))).Put("close", ((V)(0D))).V, ((V)("io")));
return default;
}, 3, "", true);
RE_52 = Lit(ref _sh[227], _ln[227], Lit(ref _sh[92], _ln[92], Fn((V _arrowThis638, int _argc630, V t_636, V s_637, V _a634, V _a635, V[] _rest631) => {
MC[] _mc639 = _mc;
Call(see_27, V.Undef, t_636, ((V)("head")), s_637, ((V)(150D)));
Call(rub_30, V.Undef, t_636, ((V)(1D)), ((V)("head")), ((V)(3D)), Lit(ref _sh[87], _ln[87], ((V)(0.4)), ((V)(0.3))));
InvokeC(t_636, "to", ref _mc639[98], ((V)(200D)), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(0D)), ((V)(0.5))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis648, int _argc640, V t_646, V s_647, V _a644, V _a645, V[] _rest641) => {
Call(headShake_42, V.Undef, t_646);
Call(giggle_32, V.Undef, t_646, ((V)(2D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis657, int _argc649, V t_655, V s_656, V _a653, V _a654, V[] _rest650) => {
MC[] _mc658 = _mc;
InvokeC(t_655, "wait", ref _mc658[99], ((V)(350D)));
Call(sneeze_34, V.Undef, t_655);
Call(rub_30, V.Undef, t_655, ((V)(1D)), ((V)("nose")), ((V)(2D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis667, int _argc659, V t_665, V s_666, V _a663, V _a664, V[] _rest660) => {
MC[] _mc668 = _mc;
Call(rub_30, V.Undef, t_665, s_666, ((V)("eye")), ((V)(3D)));
InvokeC(InvokeC(t_665, "e", ref _mc668[100], ((V)("blink2"))), "to", ref _mc668[101], ((V)(250D)), Lit(ref _sh[89], _ln[89], ((V)(0.35))), ((V)("io")));
return default;
}, 2, "eye", true), Fn((V _arrowThis677, int _argc669, V t_675, V s_676, V _a673, V _a674, V[] _rest670) => {
Call(leanIn_39, V.Undef, t_675, s_676);
return default;
}, 2, "cheek", true), Fn((V _arrowThis686, int _argc678, V t_684, V s_685, V _a682, V _a683, V[] _rest679) => {
Call(giggle_32, V.Undef, t_684, ((V)(2D)), ((V)(1.3)));
Call(swat_40, V.Undef, t_684, ((V)((-1D))), ((V)(1D)));
Call(swat_40, V.Undef, t_684, ((V)(1D)), ((V)(1D)));
Call(giggle_32, V.Undef, t_684, ((V)(2D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis695, int _argc687, V t_693, V s_694, V _a691, V _a692, V[] _rest688) => {
Call(see_27, V.Undef, t_693, ((V)("side")), s_694, ((V)(200D)));
Call(rub_30, V.Undef, t_693, s_694, ((V)("side")), ((V)(2D)), Lit(ref _sh[90], _ln[90], ((V)(0.35))));
return default;
}, 2, "side", true), Fn((V _arrowThis704, int _argc696, V t_702, V s_703, V _a700, V _a701, V[] _rest697) => {
Call(see_27, V.Undef, t_702, ((V)("foot")), s_703);
Call(pawShake_41, V.Undef, t_702, s_703);
Call(unsee_28, V.Undef, t_702);
return default;
}, 2, "foot", true), Fn((V _arrowThis714, int _argc705, V t_711, V s_712, V B_713, V _a710, V[] _rest706) => {
MC[] _mc715 = _mc;
Call(see_27, V.Undef, t_711, ((V)("tail")), s_712, ((V)(100D)));
InvokeC(t_711, "to", ref _mc715[102], ((V)(200D)), Lit(ref _sh[91], _ln[91], ((V)(0.5)), ((V)(0.2))), ((V)("io")));
Call(wag_37, V.Undef, t_711, ((V)(900D)), ((V)(20D)), ((V)(3D)));
return default;
}, 3, "tail", true)), Lit(ref _sh[108], _ln[108], Fn((V _arrowThis724, int _argc716, V t_722, V s_723, V _a720, V _a721, V[] _rest717) => {
MC[] _mc725 = _mc;
InvokeC(t_722, "to", ref _mc725[103], ((V)(320D)), Lit(ref _sh[93], _ln[93], ((V)(0.15)), ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.3))), ((V)("io")));
Call(wag_37, V.Undef, t_722, ((V)(1100D)), ((V)(32D)), ((V)(7D)));
InvokeC(t_722, "to", ref _mc725[104], ((V)(200D)), Lit(ref _sh[94], _ln[94], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis734, int _argc726, V t_732, V s_733, V _a730, V _a731, V[] _rest727) => {
MC[] _mc735 = _mc;
InvokeC(InvokeC(t_732, "to", ref _mc735[105], ((V)(380D)), Lit(ref _sh[95], _ln[95], ((V)((ToNum(s_733) * 12D))), ((V)((ToNum(s_733) * 0.3)))), ((V)("io"))), "wait", ref _mc735[106], ((V)(250D)));
Call(headShake_42, V.Undef, t_732, ((V)(1D)), ((V)(100D)));
InvokeC(t_732, "to", ref _mc735[107], ((V)(200D)), Lit(ref _sh[96], _ln[96], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(wag_37, V.Undef, t_732, ((V)(700D)), ((V)(28D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis744, int _argc736, V t_742, V s_743, V _a740, V _a741, V[] _rest737) => {
MC[] _mc745 = _mc;
InvokeC(t_742, "to", ref _mc745[108], ((V)(150D)), Lit(ref _sh[97], _ln[97], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_35, V.Undef, t_742, ((V)(4D)));
Call(lick_36, V.Undef, t_742, ((V)(2D)));
InvokeC(t_742, "to", ref _mc745[109], ((V)(150D)), Lit(ref _sh[98], _ln[98], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(wag_37, V.Undef, t_742, ((V)(700D)), ((V)(30D)));
return default;
}, 2, "nose", true), Fn((V _arrowThis754, int _argc746, V t_752, V s_753, V _a750, V _a751, V[] _rest747) => {
MC[] _mc755 = _mc;
InvokeC(t_752, "e", ref _mc755[110], ((V)("blink2")));
Call(rub_30, V.Undef, t_752, s_753, ((V)("eye")), ((V)(2D)));
InvokeC(t_752, "to", ref _mc755[111], ((V)(160D)), Lit(ref _sh[99], _ln[99], ((V)(1D)), ((V)(1D)), ((V)(0.6))), ((V)("io")));
Call(wag_37, V.Undef, t_752, ((V)(700D)), ((V)(30D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis764, int _argc756, V t_762, V s_763, V _a760, V _a761, V[] _rest757) => {
Call(leanIn_39, V.Undef, t_762, s_763, Lit(ref _sh[100], _ln[100], ((V)(0.7)), ((V)(0.25))));
Call(wag_37, V.Undef, t_762, ((V)(600D)), ((V)(30D)));
return default;
}, 2, "cheek", true), Fn((V _arrowThis773, int _argc765, V t_771, V s_772, V _a769, V _a770, V[] _rest766) => {
MC[] _mc776 = _mc;
IC[] _ic777 = _ic;
V k_774 = default;
V a_775 = default;
k_774 = Call(S_10, V.Undef, ((V)(1D)));
InvokeC(t_771, "to", ref _mc776[112], ((V)(300D)), Lit(ref _sh[101], _ln[101], ((V)(0.2)), ((V)((-0.03))), ((V)(0.9)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.35)), ((V)(0D))), ((V)("io")));
a_775 = GetC(t_771, "t", ref _ic777[60]);
InvokeC(Invoke(t_771, "osc", ((V)(1200D)), ((V)(5D)), NewObj(1).PutK(GetC(k_774, "foot", ref _ic777[62]), ((V)(3.5))).V, NewObj(1).PutK(GetC(k_774, "foot", ref _ic777[63]), ((V)(0.5))).V, ((V)("io"))), "to", ref _mc776[113], ((V)(120D)), NewObj(1).PutK(GetC(k_774, "foot", ref _ic777[61]), ((V)(0D))).V, ((V)("i")));
Call(para_38, V.Undef, t_771, a_775, Fn((V _arrowThis785, int _argc778, V u_784, V _a781, V _a782, V _a783, V[] _rest779) => {
return Call(wag_37, V.Undef, u_784, ((V)(1320D)), ((V)(34D)), ((V)(9D)));
}, 1, "", true));
InvokeC(t_771, "to", ref _mc776[114], ((V)(250D)), Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis794, int _argc786, V t_792, V s_793, V _a790, V _a791, V[] _rest787) => {
MC[] _mc795 = _mc;
InvokeC(t_792, "to", ref _mc795[115], ((V)(300D)), Lit(ref _sh[103], _ln[103], ((V)((-0.3))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(1D)), ((V)(1D)), ((V)(0.3))), ((V)("io")));
Call(wag_37, V.Undef, t_792, ((V)(800D)), ((V)(34D)), ((V)(5D)));
Call(boof_44, V.Undef, t_792);
InvokeC(t_792, "to", ref _mc795[116], ((V)(250D)), Lit(ref _sh[104], _ln[104], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis804, int _argc796, V t_802, V s_803, V _a800, V _a801, V[] _rest797) => {
MC[] _mc807 = _mc;
IC[] _ic806 = _ic;
V k_805 = default;
k_805 = Call(S_10, V.Undef, s_803);
InvokeC(InvokeC(t_802, "to", ref _mc807[117], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, s_803, ((V)((-6D))), ((V)((-8D)))), NewObj(4).PutK(GetC(k_805, "arm", ref _ic806[64]), ((V)(55D))).PutK(GetC(k_805, "foot", ref _ic806[65]), ((V)(0D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V), ((V)("io"))), "wait", ref _mc807[118], ((V)(450D)));
Call(wag_37, V.Undef, t_802, ((V)(600D)), ((V)(30D)));
InvokeC(t_802, "to", ref _mc807[119], ((V)(260D)), NewObj(3).PutK(GetC(k_805, "arm", ref _ic806[66]), ((V)(0D))).PutK(GetC(k_805, "hx", ref _ic806[67]), ((V)(0D))).PutK(GetC(k_805, "hy", ref _ic806[68]), ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "foot", true), Fn((V _arrowThis816, int _argc808, V t_814, V s_815, V _a812, V _a813, V[] _rest809) => {
MC[] _mc817 = _mc;
Call(see_27, V.Undef, t_814, ((V)("tail")), s_815, ((V)(0D)));
InvokeC(InvokeC(InvokeC(t_814, "to", ref _mc817[120], ((V)(500D)), Lit(ref _sh[107], _ln[107], ((V)(200D)), ((V)(0D)), ((V)(0.3)), ((V)(0.7)), ((V)(0.3)), ((V)(1D))), ((V)("io"))), "to", ref _mc817[121], ((V)(450D)), Lit(ref _sh[106], _ln[106], ((V)(360D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc817[122], ((V)(1D)), Lit(ref _sh[105], _ln[105], ((V)(0D))), ((V)("l")));
Call(wag_37, V.Undef, t_814, ((V)(600D)), ((V)(30D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[118], _ln[118], Fn((V _arrowThis826, int _argc818, V t_824, V s_825, V _a822, V _a823, V[] _rest819) => {
Call(jelly_19, V.Undef, t_824, ((V)(0.1)), ((V)(4D)), ((V)(220D)));
Call(snort_43, V.Undef, t_824, ((V)(2D)));
return default;
}, 2, "head", true), Fn((V _arrowThis835, int _argc827, V t_833, V s_834, V _a831, V _a832, V[] _rest828) => {
Call(headShake_42, V.Undef, t_833, ((V)(0.9)), ((V)(105D)));
Call(snort_43, V.Undef, t_833, ((V)(1D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis844, int _argc836, V t_842, V s_843, V _a840, V _a841, V[] _rest837) => {
MC[] _mc845 = _mc;
InvokeC(t_842, "to", ref _mc845[123], ((V)(120D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(0.3))), ((V)("io")));
Call(snort_43, V.Undef, t_842, ((V)(2D)));
Call(sniff_35, V.Undef, t_842, ((V)(3D)));
InvokeC(t_842, "to", ref _mc845[124], ((V)(200D)), Lit(ref _sh[110], _ln[110], ((V)(1D)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis854, int _argc846, V t_852, V s_853, V _a850, V _a851, V[] _rest847) => {
MC[] _mc855 = _mc;
InvokeC(t_852, "e", ref _mc855[125], ((V)("blink2")));
Call(rub_30, V.Undef, t_852, s_853, ((V)("eye")), ((V)(2D)));
Call(snort_43, V.Undef, t_852, ((V)(1D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis864, int _argc856, V t_862, V s_863, V _a860, V _a861, V[] _rest857) => {
MC[] _mc865 = _mc;
InvokeC(t_862, "to", ref _mc865[126], ((V)(180D)), Lit(ref _sh[111], _ln[111], ((V)(0.6)), ((V)(1D)), ((V)(1D))), ((V)("o")));
Call(jelly_19, V.Undef, t_862, ((V)(0.3)), ((V)(3D)), ((V)(220D)), ((V)("puff")));
Call(giggle_32, V.Undef, t_862, ((V)(3D)));
return default;
}, 2, "cheek", true), Fn((V _arrowThis874, int _argc866, V t_872, V s_873, V _a870, V _a871, V[] _rest867) => {
MC[] _mc875 = _mc;
InvokeC(t_872, "to", ref _mc875[127], ((V)(160D)), Lit(ref _sh[112], _ln[112], ((V)(0.12))), ((V)("io")));
Call(jelly_19, V.Undef, t_872, ((V)(0.14)), ((V)(5D)), ((V)(240D)));
Call(giggle_32, V.Undef, t_872, ((V)(2D)));
Call(pat_50, V.Undef, t_872, ((V)(2D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis884, int _argc876, V t_882, V s_883, V _a880, V _a881, V[] _rest877) => {
Call(jelly_19, V.Undef, t_882, ((V)(4D)), ((V)(4D)), ((V)(260D)), ((V)("bend")));
Call(snort_43, V.Undef, t_882, ((V)(1D)));
return default;
}, 2, "side", true), Fn((V _arrowThis893, int _argc885, V t_891, V s_892, V _a889, V _a890, V[] _rest886) => {
MC[] _mc896 = _mc;
IC[] _ic895 = _ic;
V k_894 = default;
k_894 = Call(S_10, V.Undef, s_892);
InvokeC(InvokeC(InvokeC(InvokeC(t_891, "to", ref _mc896[128], ((V)(200D)), NewObj(2).PutK(GetC(k_894, "foot", ref _ic895[71]), ((V)(5D))).Put("frown", ((V)(0.3))).V, ((V)("io"))), "to", ref _mc896[129], ((V)(110D)), NewObj(2).PutK(GetC(k_894, "foot", ref _ic895[70]), ((V)(0D))).Put("sq", ((V)(0.1))).V, ((V)("i"))), "e", ref _mc896[130], ((V)("emit")), ((V)("dust")), GetC(k_894, "foot", ref _ic895[69]), ((V)(3D))), "to", ref _mc896[131], ((V)(200D)), Lit(ref _sh[113], _ln[113], ((V)(0D))), ((V)("io")));
Call(snort_43, V.Undef, t_891, ((V)(2D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis905, int _argc897, V t_903, V s_904, V _a901, V _a902, V[] _rest898) => {
MC[] _mc906 = _mc;
Call(see_27, V.Undef, t_903, ((V)("tail")), s_904, ((V)(100D)));
Invoke(t_903, "osc", ((V)(600D)), ((V)(3D)), Lit(ref _sh[114], _ln[114], ((V)(0.9))), Lit(ref _sh[115], _ln[115], ((V)(0.2))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_903, "to", ref _mc906[132], ((V)(160D)), Lit(ref _sh[117], _ln[117], ((V)(0.5)), ((V)(0.8))), ((V)("o"))), "e", ref _mc906[133], ((V)("emit")), ((V)("note")), ((V)("head"))), "to", ref _mc906[134], ((V)(220D)), Lit(ref _sh[116], _ln[116], ((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "tail", true)), Lit(ref _sh[136], _ln[136], Fn((V _arrowThis915, int _argc907, V t_913, V s_914, V _a911, V _a912, V[] _rest908) => {
Call(freeze_46, V.Undef, t_913, ((V)(450D)));
Call(sniff_35, V.Undef, t_913, ((V)(3D)));
return default;
}, 2, "head", true), Fn((V _arrowThis924, int _argc916, V t_922, V s_923, V _a920, V _a921, V[] _rest917) => {
MC[] _mc927 = _mc;
IC[] _ic926 = _ic;
V k_925 = default;
k_925 = Call(S_10, V.Undef, s_923);
InvokeC(Invoke(t_922, "osc", ((V)(700D)), ((V)(4D)), NewObj(1).PutK(GetC(k_925, "ear", ref _ic926[73]), ((V)((-14D)))).V, NewObj(1).PutK(GetC(k_925, "ear", ref _ic926[74]), ((V)(3D))).V, ((V)("io"))), "to", ref _mc927[135], ((V)(140D)), NewObj(1).PutK(GetC(k_925, "ear", ref _ic926[72]), ((V)(0D))).V, ((V)("io")));
Call(headShake_42, V.Undef, t_922, ((V)(0.7)), ((V)(75D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis936, int _argc928, V t_934, V s_935, V _a932, V _a933, V[] _rest929) => {
MC[] _mc937 = _mc;
InvokeC(t_934, "to", ref _mc937[136], ((V)(100D)), Lit(ref _sh[119], _ln[119], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Invoke(t_934, "osc", ((V)(900D)), ((V)(7D)), Lit(ref _sh[120], _ln[120], ((V)(0.025)), ((V)(0.05)), ((V)(0.8))), Lit(ref _sh[121], _ln[121], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("o")));
InvokeC(InvokeC(InvokeC(t_934, "to", ref _mc937[137], ((V)(200D)), Lit(ref _sh[123], _ln[123], ((V)(0.7))), ((V)("o"))), "wait", ref _mc937[138], ((V)(200D))), "to", ref _mc937[139], ((V)(250D)), Lit(ref _sh[122], _ln[122], ((V)(0D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis946, int _argc938, V t_944, V s_945, V _a942, V _a943, V[] _rest939) => {
MC[] _mc947 = _mc;
InvokeC(t_944, "to", ref _mc947[140], ((V)(260D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(4D)), ((V)((-18D)))), Lit(ref _sh[124], _ln[124], ((V)(1D)))), ((V)("io")));
Invoke(t_944, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[125], _ln[125], ((V)((-20D))), ((V)((-16D))), ((V)((-0.05)))), Lit(ref _sh[126], _ln[126], ((V)((-16D))), ((V)((-20D))), ((V)(0.03))), ((V)("io")));
InvokeC(t_944, "to", ref _mc947[141], ((V)(260D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[127], _ln[127], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("io")));
return default;
}, 2, "eye", true), Fn((V _arrowThis956, int _argc948, V t_954, V s_955, V _a952, V _a953, V[] _rest949) => {
MC[] _mc957 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_954, "to", ref _mc957[142], ((V)(200D)), Lit(ref _sh[130], _ln[130], ((V)(1D)), ((V)(0.5))), ((V)("o"))), "wait", ref _mc957[143], ((V)(200D))), "to", ref _mc957[144], ((V)(70D)), Lit(ref _sh[129], _ln[129], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "e", ref _mc957[145], ((V)("emit")), ((V)("seed")), ((V)("mouth")), ((V)(2D))), "to", ref _mc957[146], ((V)(160D)), Lit(ref _sh[128], _ln[128], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(giggle_32, V.Undef, t_954, ((V)(3D)), ((V)(0.8)));
return default;
}, 2, "cheek", true), Fn((V _arrowThis966, int _argc958, V t_964, V s_965, V _a962, V _a963, V[] _rest959) => {
MC[] _mc967 = _mc;
InvokeC(t_964, "to", ref _mc967[147], ((V)(180D)), Call(both_12, V.Undef, ((V)(6D)), ((V)((-8D)))), ((V)("io")));
Call(giggle_32, V.Undef, t_964, ((V)(4D)), ((V)(0.8)));
InvokeC(t_964, "to", ref _mc967[148], ((V)(200D)), NOHANDS_14, ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis976, int _argc968, V t_974, V s_975, V _a972, V _a973, V[] _rest969) => {
MC[] _mc977 = _mc;
InvokeC(t_974, "to", ref _mc977[149], ((V)(200D)), Lit(ref _sh[131], _ln[131], ((V)(((-ToNum(s_975)) * 5D))), ((V)(((-ToNum(s_975)) * 1.5)))), ((V)("o")));
Call(steps_18, V.Undef, t_974, ((V)(200D)), ((V)(2D)), ((V)(2.5)));
Call(freeze_46, V.Undef, t_974, ((V)(300D)));
return default;
}, 2, "side", true), Fn((V _arrowThis986, int _argc978, V t_984, V s_985, V _a982, V _a983, V[] _rest979) => {
Call(jump_15, V.Undef, t_984, Lit(ref _sh[132], _ln[132], ((V)(5D)), ((V)(80D)), ((V)(140D)), ((V)(0.1)), ((V)(20D))));
Call(steps_18, V.Undef, t_984, ((V)(700D)), ((V)(6D)), ((V)(3D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis995, int _argc987, V t_993, V s_994, V _a991, V _a992, V[] _rest988) => {
MC[] _mc996 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_993, "to", ref _mc996[150], ((V)(420D)), Lit(ref _sh[135], _ln[135], ((V)(150D)), ((V)(0.3)), ((V)(0.8))), ((V)("io"))), "wait", ref _mc996[151], ((V)(300D))), "to", ref _mc996[152], ((V)(420D)), Lit(ref _sh[134], _ln[134], ((V)(360D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "to", ref _mc996[153], ((V)(1D)), Lit(ref _sh[133], _ln[133], ((V)(0D))), ((V)("l")));
Call(sniff_35, V.Undef, t_993, ((V)(2D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[153], _ln[153], Fn((V _arrowThis1005, int _argc997, V t_1003, V s_1004, V _a1001, V _a1002, V[] _rest998) => {
MC[] _mc1006 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1003, "to", ref _mc1006[154], ((V)(180D)), Lit(ref _sh[138], _ln[138], ((V)(0.14)), ((V)((-0.35))), ((V)(1D))), ((V)("io"))), "wait", ref _mc1006[155], ((V)(350D))), "to", ref _mc1006[156], ((V)(300D)), Lit(ref _sh[137], _ln[137], ((V)(0.4)), ((V)((-0.5)))), ((V)("io"))), "wait", ref _mc1006[157], ((V)(250D)));
InvokeC(t_1003, "to", ref _mc1006[158], ((V)(400D)), Lit(ref _sh[139], _ln[139], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)), ((V)(0.5))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis1015, int _argc1007, V t_1013, V s_1014, V _a1011, V _a1012, V[] _rest1008) => {
MC[] _mc1016 = _mc;
InvokeC(t_1013, "to", ref _mc1016[159], ((V)(250D)), Lit(ref _sh[140], _ln[140], ((V)(25D)), ((V)(25D)), ((V)((ToNum(s_1014) * 5D))), ((V)(0.04))), ((V)("io")));
Call(blushy_48, V.Undef, t_1013, ((V)((-ToNum(s_1014)))));
InvokeC(t_1013, "to", ref _mc1016[160], ((V)(200D)), Lit(ref _sh[141], _ln[141], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1025, int _argc1017, V t_1023, V s_1024, V _a1021, V _a1022, V[] _rest1018) => {
MC[] _mc1026 = _mc;
InvokeC(t_1023, "to", ref _mc1026[161], ((V)(150D)), Lit(ref _sh[142], _ln[142], ((V)(0D)), ((V)(0.3))), ((V)("io")));
Invoke(t_1023, "osc", ((V)(500D)), ((V)(3D)), Lit(ref _sh[143], _ln[143], ((V)(0.8)), ((V)(0.02))), Lit(ref _sh[144], _ln[144], ((V)(1D)), ((V)(0D))), ((V)("io")));
InvokeC(InvokeC(InvokeC(t_1023, "to", ref _mc1026[162], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D)))), Call(hand_11, V.Undef, ((V)((-1D))), ((V)(13D)), ((V)((-18D)))), Lit(ref _sh[145], _ln[145], ((V)(1D)))), ((V)("io"))), "wait", ref _mc1026[163], ((V)(500D))), "to", ref _mc1026[164], ((V)(300D)), NOHANDS_14, ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1035, int _argc1027, V t_1033, V s_1034, V _a1031, V _a1032, V[] _rest1028) => {
MC[] _mc1037 = _mc;
IC[] _ic1036 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1033, "to", ref _mc1037[165], ((V)(280D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(6D)), ((V)((-27D)))), NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1034), "wink", ref _ic1036[75]), ((V)(0D))).V), ((V)("io"))), "wait", ref _mc1037[166], ((V)(400D))), "to", ref _mc1037[167], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-ToNum(s_1034)))), ((V)((-1D))), ((V)((-19D)))), Lit(ref _sh[147], _ln[147], ((V)(((-ToNum(s_1034)) * 0.4))))), ((V)("io"))), "wait", ref _mc1037[168], ((V)(400D))), "to", ref _mc1037[169], ((V)(300D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0.8)))), ((V)("io")));
return default;
}, 2, "eye", true), Fn((V _arrowThis1046, int _argc1038, V t_1044, V s_1045, V _a1042, V _a1043, V[] _rest1039) => {
Call(blushy_48, V.Undef, t_1044, ((V)((-ToNum(s_1045)))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1055, int _argc1047, V t_1053, V s_1054, V _a1051, V _a1052, V[] _rest1048) => {
Call(curl_47, V.Undef, t_1053, ((V)(700D)), (true ? V.True : V.False));
Call(giggle_32, V.Undef, t_1053, ((V)(2D)), ((V)(0.7)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1064, int _argc1056, V t_1062, V s_1063, V _a1060, V _a1061, V[] _rest1057) => {
MC[] _mc1066 = _mc;
IC[] _ic1067 = _ic;
V a_1065 = default;
InvokeC(t_1062, "to", ref _mc1066[170], ((V)(220D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(4D)), ((V)(2D))), Lit(ref _sh[148], _ln[148], ((V)(0.17)), ((V)((-0.6))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))))), ((V)("o")));
a_1065 = GetC(t_1062, "t", ref _ic1067[76]);
InvokeC(InvokeC(t_1062, "to", ref _mc1066[171], ((V)(700D)), Lit(ref _sh[150], _ln[150], ((V)(((-ToNum(s_1063)) * 360D))), ((V)(((-ToNum(s_1063)) * 3D)))), ((V)("io"))), "to", ref _mc1066[172], ((V)(1D)), Lit(ref _sh[149], _ln[149], ((V)(0D))), ((V)("l")));
InvokeC(InvokeC(t_1062, "at", ref _mc1066[173], Add(a_1065, ((V)(701D)))), "wait", ref _mc1066[174], ((V)(150D)));
InvokeC(t_1062, "to", ref _mc1066[175], ((V)(500D)), Call(o_13, V.Undef, NOHANDS_14, Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.9)))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1076, int _argc1068, V t_1074, V s_1075, V _a1072, V _a1073, V[] _rest1069) => {
MC[] _mc1078 = _mc;
IC[] _ic1077 = _ic;
Call(see_27, V.Undef, t_1074, ((V)("foot")), s_1075);
InvokeC(Invoke(t_1074, "osc", ((V)(500D)), ((V)(2D)), NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1075), "foot", ref _ic1077[78]), ((V)(2D))).V, NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1075), "foot", ref _ic1077[79]), ((V)(0.5))).V, ((V)("io"))), "to", ref _mc1078[176], ((V)(150D)), NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1075), "foot", ref _ic1077[77]), ((V)(0D))).V);
InvokeC(t_1074, "to", ref _mc1078[177], ((V)(250D)), Lit(ref _sh[152], _ln[152], ((V)(1D))), ((V)("io")));
Call(unsee_28, V.Undef, t_1074);
return default;
}, 2, "foot", true), Fn((V _arrowThis1087, int _argc1079, V t_1085, V s_1086, V _a1083, V _a1084, V[] _rest1080) => {
Call(curl_47, V.Undef, t_1085, ((V)(400D)), (false ? V.True : V.False));
Call(see_27, V.Undef, t_1085, ((V)("tail")), s_1086, ((V)(300D)));
Call(unsee_28, V.Undef, t_1085);
return default;
}, 2, "tail", true)), Lit(ref _sh[171], _ln[171], Fn((V _arrowThis1096, int _argc1088, V t_1094, V s_1095, V _a1092, V _a1093, V[] _rest1089) => {
MC[] _mc1097 = _mc;
InvokeC(t_1094, "to", ref _mc1097[178], ((V)(150D)), Lit(ref _sh[154], _ln[154], ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(boof_44, V.Undef, t_1094);
InvokeC(InvokeC(InvokeC(t_1094, "to", ref _mc1097[179], ((V)(350D)), Lit(ref _sh[156], _ln[156], ((V)(12D)), ((V)(4D)), ((V)((-6D)))), ((V)("io"))), "wait", ref _mc1097[180], ((V)(350D))), "to", ref _mc1097[181], ((V)(300D)), Lit(ref _sh[155], _ln[155], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "head", true), Fn((V _arrowThis1106, int _argc1098, V t_1104, V s_1105, V _a1102, V _a1103, V[] _rest1099) => {
MC[] _mc1107 = _mc;
Call(shake_16, V.Undef, t_1104, Lit(ref _sh[157], _ln[157], ((V)(105D)), Arr(((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.4)), ((V)(0.15))), ((V)(0.36)), ((V)(5D)), ((V)(14D)), ((V)(0.22)), ((V)(0.8)), ((V)(30D))));
InvokeC(t_1104, "to", ref _mc1107[182], ((V)(200D)), Lit(ref _sh[158], _ln[158], ((V)(0.6)), ((V)(0.3)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "ear", true), Fn((V _arrowThis1116, int _argc1108, V t_1114, V s_1115, V _a1112, V _a1113, V[] _rest1109) => {
MC[] _mc1117 = _mc;
InvokeC(t_1114, "to", ref _mc1117[183], ((V)(120D)), Lit(ref _sh[159], _ln[159], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_35, V.Undef, t_1114, ((V)(3D)));
Call(sneeze_34, V.Undef, t_1114, ((V)(0.7)));
InvokeC(t_1114, "to", ref _mc1117[184], ((V)(200D)), Lit(ref _sh[160], _ln[160], ((V)(0.6)), ((V)(0.3)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1126, int _argc1118, V t_1124, V s_1125, V _a1122, V _a1123, V[] _rest1119) => {
MC[] _mc1127 = _mc;
IC[] _ic1128 = _ic;
InvokeC(t_1124, "e", ref _mc1127[185], ((V)("blink2")));
InvokeC(InvokeC(InvokeC(t_1124, "to", ref _mc1127[186], ((V)(200D)), NewObj(5).PutK(GetC(Call(S_10, V.Undef, s_1125), "wink", ref _ic1128[81]), ((V)(0D))).PutK(GetC(Call(S_10, V.Undef, ((V)((-ToNum(s_1125))))), "wink", ref _ic1128[82]), ((V)(1D))).Put("tongue", ((V)(0.7))).Put("open", ((V)(0.3))).Put("htilt", ((V)(((-ToNum(s_1125)) * 6D)))).V, ((V)("io"))), "wait", ref _mc1127[187], ((V)(400D))), "to", ref _mc1127[188], ((V)(250D)), NewObj(2).PutK(GetC(Call(S_10, V.Undef, ((V)((-ToNum(s_1125))))), "wink", ref _ic1128[80]), ((V)(0D))).Put("htilt", ((V)(0D))).V, ((V)("io")));
return default;
}, 2, "eye", true), Fn((V _arrowThis1137, int _argc1129, V t_1135, V s_1136, V _a1133, V _a1134, V[] _rest1130) => {
Call(leanIn_39, V.Undef, t_1135, s_1136, Lit(ref _sh[161], _ln[161], ((V)(0.7)), ((V)(0.25))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1146, int _argc1138, V t_1144, V s_1145, V _a1142, V _a1143, V[] _rest1139) => {
MC[] _mc1148 = _mc;
IC[] _ic1149 = _ic;
V a_1147 = default;
InvokeC(t_1144, "to", ref _mc1148[189], ((V)(260D)), Lit(ref _sh[162], _ln[162], ((V)(0.3)), ((V)(34D)), ((V)(34D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.35)), ((V)(0.1))), ((V)("i")));
a_1147 = GetC(t_1144, "t", ref _ic1149[83]);
InvokeC(Invoke(t_1144, "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[164], _ln[164], ((V)(3D)), ((V)(0.5))), Lit(ref _sh[165], _ln[165], ((V)(0.5)), ((V)(3D))), ((V)("io"))), "to", ref _mc1148[190], ((V)(120D)), Lit(ref _sh[163], _ln[163], ((V)(0D)), ((V)(0D))));
Call(para_38, V.Undef, t_1144, a_1147, Fn((V _arrowThis1157, int _argc1150, V u_1156, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
return Call(wag_37, V.Undef, u_1156, ((V)(1020D)), ((V)(36D)), ((V)(9D)));
}, 1, "", true));
InvokeC(t_1144, "to", ref _mc1148[191], ((V)(300D)), Lit(ref _sh[166], _ln[166], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis1166, int _argc1158, V t_1164, V s_1165, V _a1162, V _a1163, V[] _rest1159) => {
MC[] _mc1167 = _mc;
InvokeC(t_1164, "to", ref _mc1167[192], ((V)(280D)), Lit(ref _sh[167], _ln[167], ((V)((-0.3))), ((V)(0.1)), ((V)((-12D))), ((V)((-12D))), ((V)(1D)), ((V)(1D))), ((V)("io")));
Call(swing_17, V.Undef, t_1164, ((V)(800D)), ((V)(5D)), Lit(ref _sh[168], _ln[168], ((V)(4D)), ((V)(36D))));
Call(boof_44, V.Undef, t_1164);
InvokeC(t_1164, "to", ref _mc1167[193], ((V)(250D)), Lit(ref _sh[169], _ln[169], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1176, int _argc1168, V t_1174, V s_1175, V _a1172, V _a1173, V[] _rest1169) => {
MC[] _mc1179 = _mc;
IC[] _ic1178 = _ic;
V k_1177 = default;
k_1177 = Call(S_10, V.Undef, s_1175);
InvokeC(t_1174, "to", ref _mc1179[194], ((V)(220D)), NewObj(2).PutK(GetC(k_1177, "foot", ref _ic1178[84]), ((V)(4D))).PutK(GetC(k_1177, "arm", ref _ic1178[85]), ((V)(30D))).V, ((V)("io")));
Invoke(t_1174, "osc", ((V)(600D)), ((V)(3D)), NewObj(1).PutK(GetC(k_1177, "foot", ref _ic1178[86]), ((V)(5.5))).V, NewObj(1).PutK(GetC(k_1177, "foot", ref _ic1178[87]), ((V)(3.5))).V, ((V)("io")));
InvokeC(t_1174, "to", ref _mc1179[195], ((V)(220D)), NewObj(4).PutK(GetC(k_1177, "foot", ref _ic1178[88]), ((V)(0D))).PutK(GetC(k_1177, "arm", ref _ic1178[89]), ((V)(0D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).V, ((V)("i")));
return default;
}, 2, "foot", true), Fn((V _arrowThis1188, int _argc1180, V t_1186, V s_1187, V _a1184, V _a1185, V[] _rest1181) => {
Call(see_27, V.Undef, t_1186, ((V)("tail")), s_1187, ((V)(0D)));
Call(swing_17, V.Undef, t_1186, ((V)(1000D)), ((V)(9D)), Lit(ref _sh[170], _ln[170], ((V)(5D)), ((V)(0.8)), ((V)(38D))));
Call(unsee_28, V.Undef, t_1186);
return default;
}, 2, "tail", true)), Lit(ref _sh[181], _ln[181], Fn((V _arrowThis1197, int _argc1189, V t_1195, V s_1196, V _a1193, V _a1194, V[] _rest1190) => {
Call(freeze_46, V.Undef, t_1195, ((V)(400D)));
Call(wheek_45, V.Undef, t_1195);
return default;
}, 2, "head", true), Fn((V _arrowThis1206, int _argc1198, V t_1204, V s_1205, V _a1202, V _a1203, V[] _rest1199) => {
Call(popcorn_20, V.Undef, t_1204, ((V)(9D)), ((V)((-ToNum(s_1205)))), ((V)(480D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1215, int _argc1207, V t_1213, V s_1214, V _a1211, V _a1212, V[] _rest1208) => {
MC[] _mc1216 = _mc;
InvokeC(t_1213, "to", ref _mc1216[196], ((V)(100D)), Lit(ref _sh[172], _ln[172], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Invoke(t_1213, "osc", ((V)(700D)), ((V)(5D)), Lit(ref _sh[173], _ln[173], ((V)(0.025)), ((V)(0.8))), Lit(ref _sh[174], _ln[174], ((V)(0D)), ((V)(1D))), ((V)("o")));
Call(wheek_45, V.Undef, t_1213);
return default;
}, 2, "nose", true), Fn((V _arrowThis1225, int _argc1217, V t_1223, V s_1224, V _a1221, V _a1222, V[] _rest1218) => {
MC[] _mc1227 = _mc;
IC[] _ic1228 = _ic;
V a_1226 = default;
InvokeC(t_1223, "e", ref _mc1227[197], ((V)("blink2")));
a_1226 = GetC(t_1223, "t", ref _ic1228[90]);
InvokeC(t_1223, "to", ref _mc1227[198], ((V)(300D)), Lit(ref _sh[175], _ln[175], ((V)(((-ToNum(s_1224)) * 4D))), ((V)(0D)), ((V)(0D))), ((V)("o")));
Call(para_38, V.Undef, t_1223, a_1226, Fn((V _arrowThis1236, int _argc1229, V u_1235, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
return Call(steps_18, V.Undef, u_1235, ((V)(300D)), ((V)(3D)), ((V)(1.8)));
}, 1, "", true));
InvokeC(t_1223, "wait", ref _mc1227[199], ((V)(300D)));
Call(walkBack_31, V.Undef, t_1223, ((V)(500D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1245, int _argc1237, V t_1243, V s_1244, V _a1241, V _a1242, V[] _rest1238) => {
MC[] _mc1246 = _mc;
InvokeC(t_1243, "to", ref _mc1246[200], ((V)(350D)), Lit(ref _sh[176], _ln[176], ((V)(0.85)), ((V)(1D)), ((V)(1D)), ((V)((ToNum(s_1244) * 6D)))), ((V)("io")));
Invoke(t_1243, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[177], _ln[177], ((V)(0.02))), Lit(ref _sh[178], _ln[178], ((V)(0D))), ((V)("io")));
InvokeC(t_1243, "to", ref _mc1246[201], ((V)(300D)), Lit(ref _sh[179], _ln[179], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1255, int _argc1247, V t_1253, V s_1254, V _a1251, V _a1252, V[] _rest1248) => {
Call(popcorn_20, V.Undef, t_1253, ((V)(12D)), ((V)(1D)), ((V)(520D)));
Call(popcorn_20, V.Undef, t_1253, ((V)(9D)), ((V)((-1D))), ((V)(460D)));
return default;
}, 2, "belly", true), Fn((V _arrowThis1264, int _argc1256, V t_1262, V s_1263, V _a1260, V _a1261, V[] _rest1257) => {
MC[] _mc1267 = _mc;
IC[] _ic1266 = _ic;
V a_1265 = default;
a_1265 = GetC(t_1262, "t", ref _ic1266[91]);
InvokeC(t_1262, "to", ref _mc1267[202], ((V)(380D)), Lit(ref _sh[180], _ln[180], ((V)(((-ToNum(s_1263)) * 6D))), ((V)(((-ToNum(s_1263)) * 2D)))), ((V)("o")));
Call(para_38, V.Undef, t_1262, a_1265, Fn((V _arrowThis1275, int _argc1268, V u_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
return Call(steps_18, V.Undef, u_1274, ((V)(380D)), ((V)(5D)), ((V)(2D)));
}, 1, "", true));
Call(wheek_45, V.Undef, t_1262);
return default;
}, 2, "side", true), Fn((V _arrowThis1284, int _argc1276, V t_1282, V s_1283, V _a1280, V _a1281, V[] _rest1277) => {
Call(steps_18, V.Undef, t_1282, ((V)(500D)), ((V)(4D)), ((V)(2D)));
Call(popcorn_20, V.Undef, t_1282, ((V)(10D)), s_1283, ((V)(500D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1293, int _argc1285, V t_1291, V s_1292, V _a1289, V _a1290, V[] _rest1286) => {
Call(popcorn_20, V.Undef, t_1291, ((V)(11D)), ((V)(1D)), ((V)(520D)));
Call(see_27, V.Undef, t_1291, ((V)("tail")), s_1292, ((V)(200D)));
Call(unsee_28, V.Undef, t_1291);
Call(wheek_45, V.Undef, t_1291);
return default;
}, 2, "tail", true)), Lit(ref _sh[196], _ln[196], Fn((V _arrowThis1302, int _argc1294, V t_1300, V s_1301, V _a1298, V _a1299, V[] _rest1295) => {
MC[] _mc1303 = _mc;
InvokeC(InvokeC(InvokeC(t_1300, "to", ref _mc1303[203], ((V)(180D)), Lit(ref _sh[183], _ln[183], ((V)(1D)), ((V)(0.12)), ((V)(0.3)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc1303[204], ((V)(400D))), "to", ref _mc1303[205], ((V)(200D)), Lit(ref _sh[182], _ln[182], ((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)("io")));
Call(smooth_51, V.Undef, t_1300, ((V)(1D)), ((V)("head")));
InvokeC(InvokeC(t_1300, "to", ref _mc1303[206], ((V)(300D)), Lit(ref _sh[184], _ln[184], ((V)(0.15)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc1303[207], ((V)(300D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1312, int _argc1304, V t_1310, V s_1311, V _a1308, V _a1309, V[] _rest1305) => {
Call(hmph_33, V.Undef, t_1310, ((V)((-ToNum(s_1311)))));
return default;
}, 2, "ear", true), Fn((V _arrowThis1321, int _argc1313, V t_1319, V s_1320, V _a1317, V _a1318, V[] _rest1314) => {
MC[] _mc1322 = _mc;
InvokeC(t_1319, "to", ref _mc1322[208], ((V)(120D)), Lit(ref _sh[185], _ln[185], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_35, V.Undef, t_1319, ((V)(2D)));
InvokeC(t_1319, "to", ref _mc1322[209], ((V)(250D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(13D)), ((V)((-18D))))), ((V)("io")));
Call(sneeze_34, V.Undef, t_1319, ((V)(0.45)));
InvokeC(t_1319, "to", ref _mc1322[210], ((V)(250D)), NOHANDS_14, ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1331, int _argc1323, V t_1329, V s_1330, V _a1327, V _a1328, V[] _rest1324) => {
MC[] _mc1332 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1329, "to", ref _mc1332[211], ((V)(500D)), Lit(ref _sh[188], _ln[188], ((V)(1D))), ((V)("io"))), "to", ref _mc1332[212], ((V)(500D)), Lit(ref _sh[187], _ln[187], ((V)(0.4)), ((V)(0.45)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1332[213], ((V)(500D))), "to", ref _mc1332[214], ((V)(300D)), Lit(ref _sh[186], _ln[186], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "eye", true), Fn((V _arrowThis1341, int _argc1333, V t_1339, V s_1340, V _a1337, V _a1338, V[] _rest1334) => {
Call(leanIn_39, V.Undef, t_1339, s_1340, Lit(ref _sh[189], _ln[189], ((V)(0.08))));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1350, int _argc1342, V t_1348, V s_1349, V _a1346, V _a1347, V[] _rest1343) => {
MC[] _mc1351 = _mc;
InvokeC(t_1348, "to", ref _mc1351[215], ((V)(150D)), Lit(ref _sh[190], _ln[190], ((V)(0.6)), ((V)(0.5)), ((V)(0.6))), ((V)("o")));
Call(swat_40, V.Undef, t_1348, ((V)(1D)), ((V)(2D)));
Call(hmph_33, V.Undef, t_1348, ((V)((-1D))));
return default;
}, 2, "belly", true), Fn((V _arrowThis1360, int _argc1352, V t_1358, V s_1359, V _a1356, V _a1357, V[] _rest1353) => {
MC[] _mc1361 = _mc;
InvokeC(t_1358, "to", ref _mc1361[216], ((V)(200D)), Lit(ref _sh[191], _ln[191], ((V)(0.4)), ((V)(0.12))), ((V)("io")));
Call(smooth_51, V.Undef, t_1358, s_1359, ((V)("side")));
InvokeC(t_1358, "to", ref _mc1361[217], ((V)(250D)), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 2, "side", true), Fn((V _arrowThis1370, int _argc1362, V t_1368, V s_1369, V _a1366, V _a1367, V[] _rest1363) => {
MC[] _mc1371 = _mc;
Call(pawShake_41, V.Undef, t_1368, s_1369, ((V)(0.6)));
InvokeC(InvokeC(t_1368, "to", ref _mc1371[218], ((V)(300D)), Lit(ref _sh[193], _ln[193], ((V)(0.15)), ((V)(0.4))), ((V)("io"))), "wait", ref _mc1371[219], ((V)(300D)));
return default;
}, 2, "foot", true), Fn((V _arrowThis1380, int _argc1372, V t_1378, V s_1379, V _a1376, V _a1377, V[] _rest1373) => {
MC[] _mc1381 = _mc;
Call(see_27, V.Undef, t_1378, ((V)("tail")), s_1379, ((V)(0D)));
InvokeC(t_1378, "to", ref _mc1381[220], ((V)(300D)), Lit(ref _sh[194], _ln[194], ((V)(0.45)), ((V)(0.5))), ((V)("io")));
Call(swing_17, V.Undef, t_1378, ((V)(1100D)), ((V)(3D)), Lit(ref _sh[195], _ln[195], ((V)(26D)), ((V)(0.3))));
Call(unsee_28, V.Undef, t_1378);
return default;
}, 2, "tail", true)), Lit(ref _sh[209], _ln[209], Fn((V _arrowThis1390, int _argc1382, V t_1388, V s_1389, V _a1386, V _a1387, V[] _rest1383) => {
MC[] _mc1391 = _mc;
InvokeC(t_1388, "to", ref _mc1391[221], ((V)(300D)), Lit(ref _sh[197], _ln[197], ((V)(1D)), ((V)(1D))), ((V)("io")));
InvokeC(Invoke(InvokeC(t_1388, "to", ref _mc1391[222], ((V)(400D)), Lit(ref _sh[200], _ln[200], ((V)((-0.28))), ((V)(0.8)), ((V)((-5D)))), ((V)("io"))), "osc", ((V)(800D)), ((V)(1D)), Lit(ref _sh[198], _ln[198], ((V)((-9D)))), Lit(ref _sh[199], _ln[199], ((V)((-5D)))), ((V)("io"))), "e", ref _mc1391[223], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
Call(unsee_28, V.Undef, t_1388, ((V)(400D)));
return default;
}, 2, "head", true), Fn((V _arrowThis1400, int _argc1392, V t_1398, V s_1399, V _a1396, V _a1397, V[] _rest1393) => {
Call(headShake_42, V.Undef, t_1398, ((V)(0.7)), ((V)(110D)));
Call(giggle_32, V.Undef, t_1398, ((V)(2D)), ((V)(0.7)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1409, int _argc1401, V t_1407, V s_1408, V _a1405, V _a1406, V[] _rest1402) => {
MC[] _mc1410 = _mc;
InvokeC(t_1407, "to", ref _mc1410[224], ((V)(120D)), Lit(ref _sh[201], _ln[201], ((V)(0D)), ((V)(0.2))), ((V)("io")));
Call(sniff_35, V.Undef, t_1407, ((V)(2D)));
Call(lick_36, V.Undef, t_1407, ((V)(1D)));
InvokeC(t_1407, "to", ref _mc1410[225], ((V)(200D)), Lit(ref _sh[202], _ln[202], ((V)(1D)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1419, int _argc1411, V t_1417, V s_1418, V _a1415, V _a1416, V[] _rest1412) => {
MC[] _mc1420 = _mc;
InvokeC(InvokeC(t_1417, "e", ref _mc1420[226], ((V)("blink2"))), "wait", ref _mc1420[227], ((V)(200D)));
InvokeC(InvokeC(t_1417, "to", ref _mc1420[228], ((V)(400D)), Lit(ref _sh[203], _ln[203], ((V)((-0.25))), ((V)(0.8)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "wait", ref _mc1420[229], ((V)(500D)));
Call(unsee_28, V.Undef, t_1417, ((V)(400D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1429, int _argc1421, V t_1427, V s_1428, V _a1425, V _a1426, V[] _rest1422) => {
MC[] _mc1430 = _mc;
Call(leanIn_39, V.Undef, t_1427, s_1428);
InvokeC(t_1427, "e", ref _mc1430[230], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1439, int _argc1431, V t_1437, V s_1438, V _a1435, V _a1436, V[] _rest1432) => {
MC[] _mc1440 = _mc;
InvokeC(t_1437, "to", ref _mc1440[231], ((V)(250D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(8D)), ((V)((-5D)))), Lit(ref _sh[204], _ln[204], ((V)(1D)), ((V)(1D)))), ((V)("io")));
Call(giggle_32, V.Undef, t_1437, ((V)(3D)), ((V)(0.8)));
InvokeC(InvokeC(t_1437, "to", ref _mc1440[232], ((V)(300D)), Lit(ref _sh[205], _ln[205], ((V)((-0.2))), ((V)(0.7))), ((V)("io"))), "e", ref _mc1440[233], ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D)));
Call(unsee_28, V.Undef, t_1437, ((V)(300D)));
InvokeC(t_1437, "to", ref _mc1440[234], ((V)(200D)), Call(both_12, V.Undef, ((V)(6D)), ((V)((-6D)))), ((V)("io")));
return default;
}, 2, "belly", true), Fn((V _arrowThis1449, int _argc1441, V t_1447, V s_1448, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1450 = _mc;
Call(jelly_19, V.Undef, t_1447, ((V)(3D)), ((V)(3D)), ((V)(300D)), ((V)("bend")));
InvokeC(InvokeC(t_1447, "to", ref _mc1450[235], ((V)(400D)), Lit(ref _sh[206], _ln[206], ((V)((-0.25))), ((V)(0.8))), ((V)("io"))), "wait", ref _mc1450[236], ((V)(300D)));
Call(unsee_28, V.Undef, t_1447, ((V)(350D)));
return default;
}, 2, "side", true), Fn((V _arrowThis1459, int _argc1451, V t_1457, V s_1458, V _a1455, V _a1456, V[] _rest1452) => {
MC[] _mc1461 = _mc;
IC[] _ic1460 = _ic;
Call(see_27, V.Undef, t_1457, ((V)("foot")), s_1458, ((V)(200D)));
InvokeC(t_1457, "to", ref _mc1461[237], ((V)(300D)), NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1458), "foot", ref _ic1460[92]), ((V)(0D))).V, ((V)("io")));
Call(unsee_28, V.Undef, t_1457);
InvokeC(t_1457, "to", ref _mc1461[238], ((V)(200D)), Lit(ref _sh[207], _ln[207], ((V)(1D)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "foot", true), Fn((V _arrowThis1470, int _argc1462, V t_1468, V s_1469, V _a1466, V _a1467, V[] _rest1463) => {
MC[] _mc1471 = _mc;
Call(see_27, V.Undef, t_1468, ((V)("tail")), s_1469, ((V)(200D)));
Call(unsee_28, V.Undef, t_1468);
InvokeC(InvokeC(t_1468, "to", ref _mc1471[239], ((V)(400D)), Lit(ref _sh[208], _ln[208], ((V)((-0.25))), ((V)(0.8))), ((V)("io"))), "wait", ref _mc1471[240], ((V)(300D)));
Call(unsee_28, V.Undef, t_1468, ((V)(300D)));
return default;
}, 2, "tail", true)), Lit(ref _sh[226], _ln[226], Fn((V _arrowThis1480, int _argc1472, V t_1478, V s_1479, V _a1476, V _a1477, V[] _rest1473) => {
MC[] _mc1481 = _mc;
InvokeC(InvokeC(t_1478, "to", ref _mc1481[241], ((V)(120D)), Lit(ref _sh[210], _ln[210], ((V)(0.3))), ((V)("io"))), "wait", ref _mc1481[242], ((V)(200D)));
Call(jump_15, V.Undef, t_1478, Lit(ref _sh[211], _ln[211], ((V)(10D)), ((V)(60D)), ((V)(220D)), ((V)(0.3)), ((V)(50D)), ((V)(1.1))));
return default;
}, 2, "head", true), Fn((V _arrowThis1490, int _argc1482, V t_1488, V s_1489, V _a1486, V _a1487, V[] _rest1483) => {
MC[] _mc1491 = _mc;
IC[] _ic1492 = _ic;
InvokeC(t_1488, "e", ref _mc1491[243], ((V)("blink")));
InvokeC(t_1488, "to", ref _mc1491[244], ((V)(300D)), NewObj(1).PutK(GetC(Call(S_10, V.Undef, s_1489), "wink", ref _ic1492[93]), ((V)(0D))).V, ((V)("io")));
Call(croak_21, V.Undef, t_1488, ((V)(1D)), ((V)(420D)));
return default;
}, 2, "ear", true), Fn((V _arrowThis1501, int _argc1493, V t_1499, V s_1500, V _a1497, V _a1498, V[] _rest1494) => {
MC[] _mc1502 = _mc;
InvokeC(t_1499, "to", ref _mc1502[245], ((V)(120D)), Lit(ref _sh[212], _ln[212], ((V)(0D)), ((V)(0.1))), ((V)("io")));
InvokeC(InvokeC(InvokeC(InvokeC(t_1499, "to", ref _mc1502[246], ((V)(80D)), Lit(ref _sh[216], _ln[216], ((V)(1D)), ((V)(0.5)), ((V)(0.12)), ((V)((-0.05)))), ((V)("o"))), "to", ref _mc1502[247], ((V)(140D)), Lit(ref _sh[215], _ln[215], ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)((-0.05)))), ((V)("io"))), "to", ref _mc1502[248], ((V)(160D)), Lit(ref _sh[214], _ln[214], ((V)(0.06)), ((V)(0.5))), ((V)("o"))), "to", ref _mc1502[249], ((V)(200D)), Lit(ref _sh[213], _ln[213], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D))), ((V)("io")));
return default;
}, 2, "nose", true), Fn((V _arrowThis1511, int _argc1503, V t_1509, V s_1510, V _a1507, V _a1508, V[] _rest1504) => {
MC[] _mc1512 = _mc;
InvokeC(InvokeC(t_1509, "e", ref _mc1512[250], ((V)("blink2"))), "to", ref _mc1512[251], ((V)(250D)), Lit(ref _sh[217], _ln[217], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(croak_21, V.Undef, t_1509, ((V)(1D)), ((V)(400D)));
return default;
}, 2, "eye", true), Fn((V _arrowThis1521, int _argc1513, V t_1519, V s_1520, V _a1517, V _a1518, V[] _rest1514) => {
Call(croak_21, V.Undef, t_1519, ((V)(2D)), ((V)(420D)));
return default;
}, 2, "cheek", true), Fn((V _arrowThis1530, int _argc1522, V t_1528, V s_1529, V _a1526, V _a1527, V[] _rest1523) => {
MC[] _mc1532 = _mc;
IC[] _ic1533 = _ic;
V a_1531 = default;
InvokeC(t_1528, "to", ref _mc1532[252], ((V)(150D)), Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(1D))), ((V)("io")));
a_1531 = GetC(t_1528, "t", ref _ic1533[94]);
Call(croak_21, V.Undef, t_1528, ((V)(3D)), ((V)(330D)));
Call(para_38, V.Undef, t_1528, a_1531, Fn((V _arrowThis1541, int _argc1534, V u_1540, V _a1537, V _a1538, V _a1539, V[] _rest1535) => {
return Call(jelly_19, V.Undef, u_1540, ((V)(0.1)), ((V)(4D)), ((V)(250D)));
}, 1, "", true));
return default;
}, 2, "belly", true), Fn((V _arrowThis1550, int _argc1542, V t_1548, V s_1549, V _a1546, V _a1547, V[] _rest1543) => {
MC[] _mc1551 = _mc;
Call(jump_15, V.Undef, t_1548, Lit(ref _sh[219], _ln[219], ((V)(9D)), ((V)(120D)), ((V)(200D)), ((V)(0.22)), ((V)(45D)), ((V)(((-ToNum(s_1549)) * 6D)))));
InvokeC(t_1548, "wait", ref _mc1551[253], ((V)(200D)));
Call(jump_15, V.Undef, t_1548, Lit(ref _sh[220], _ln[220], ((V)(8D)), ((V)(120D)), ((V)(200D)), ((V)(0.2)), ((V)(40D)), ((V)(0D))));
return default;
}, 2, "side", true), Fn((V _arrowThis1560, int _argc1552, V t_1558, V s_1559, V _a1556, V _a1557, V[] _rest1553) => {
Call(jump_15, V.Undef, t_1558, Lit(ref _sh[221], _ln[221], ((V)(14D)), ((V)(100D)), ((V)(250D)), ((V)(0.26)), ((V)(60D)), ((V)(1.1))));
return default;
}, 2, "foot", true), Fn((V _arrowThis1569, int _argc1561, V t_1567, V s_1568, V _a1565, V _a1566, V[] _rest1562) => {
MC[] _mc1572 = _mc;
IC[] _ic1571 = _ic;
V a_1570 = default;
a_1570 = GetC(t_1567, "t", ref _ic1571[95]);
InvokeC(Invoke(t_1567, "osc", ((V)(500D)), ((V)(2D)), Lit(ref _sh[223], _ln[223], ((V)(4D))), Lit(ref _sh[224], _ln[224], ((V)(0.5))), ((V)("io"))), "to", ref _mc1572[254], ((V)(100D)), Lit(ref _sh[222], _ln[222], ((V)(0D))));
Call(jump_15, V.Undef, t_1567, Lit(ref _sh[225], _ln[225], ((V)(10D)), ((V)(100D)), ((V)(220D)), ((V)(0.22)), ((V)(45D))));
return default;
}, 2, "tail", true)));
TXT_53 = Lit(ref _sh[238], _ln[238], Lit(ref _sh[228], _ln[228], ((V)("Bonk: rubs his head with a little pout.")), ((V)("Ear flicks, a quick cat head shake, giggles.")), ((V)("Cross-eyed, sneezes, rubs his nose.")), ((V)("Flinches, rubs his eye, blinks it clear.")), ((V)("Leans into your finger and rubs against it, purring.")), ((V)("Ticklish: giggles and bats at your finger.")), ((V)("Steps to catch his balance, looks, rubs the spot, walks back.")), ((V)("Shakes his paw like a cat stepping in water.")), ((V)("Tail puffs up, he hops, glares back at it, tail lashes."))), Lit(ref _sh[229], _ln[229], ((V)("Thinks it is a pat: pushes up into it, tongue out, tail wagging.")), ((V)("Ear flips, puppy head tilt, then a shake.")), ((V)("Sniffs your finger and licks it.")), ((V)("Blinks, paw rub, wags it off.")), ((V)("Leans in with his tongue out.")), ((V)("Belly-rub bliss: eyes shut, his back leg kicks, tail thumping.")), ((V)("Stumbles into a play bow and a happy boof.")), ((V)("Offers you his paw to shake.")), ((V)("Spins round after his tail."))), Lit(ref _sh[230], _ln[230], ((V)("His whole round body jiggles, two snorts.")), ((V)("A piggy head shake and a snort.")), ((V)("Snorts at your finger and sniffs it.")), ((V)("Blinks, rubs it with a hoof, snorts.")), ((V)("His cheeks wobble and he giggles.")), ((V)("Belly jiggles like jelly, he giggles and pats it.")), ((V)("Wobbles side to side like jelly.")), ((V)("Stomps his hoof, dust puffs up, snorts.")), ((V)("Curly tail springs, looks back, oinks."))), Lit(ref _sh[231], _ln[231], ((V)("The hamster freeze, eyes dart, nose twitches.")), ((V)("Quick ear twitches, little head shake.")), ((V)("Nose twitches like crazy, cheeks puff.")), ((V)("Hamster face-wash with both paws.")), ((V)("Cheek balloons and pops a seed out, giggles.")), ((V)("Quick ticklish giggles, paws clasped.")), ((V)("Zips sideways, freezes, eyes dart.")), ((V)("Tiny jump, runs on the spot.")), ((V)("Spins round to see what touched him, sniffs."))), Lit(ref _sh[232], _ln[232], ((V)("Ducks with his eyes shut, peeks up, blushes.")), ((V)("Shy shrug, hides his face, blushes.")), ((V)("Nose wiggles, covers it with both paws.")), ((V)("Covers his eyes, peeks through one side.")), ((V)("Blushes deep and looks away shyly.")), ((V)("Curls into a ball and trembles, then giggles.")), ((V)("Curls up and rolls away, uncurls blushing.")), ((V)("Wiggles his foot, looks down, blushes.")), ((V)("Curls up, then peeks back over his shoulder."))), Lit(ref _sh[233], _ln[233], ((V)("Happy boof and a head tilt.")), ((V)("A full dog shake, tongue out.")), ((V)("Sniffs, a little play-sneeze.")), ((V)("Goofy wink with his tongue out.")), ((V)("Leans in, tongue out.")), ((V)("Flops flat, legs kicking, stub tail going.")), ((V)("Play bow, butt wiggle, boof.")), ((V)("Lifts his paw and waves it.")), ((V)("Frantic butt wiggle, looks back."))), Lit(ref _sh[234], _ln[234], ((V)("Freezes, then wheeks.")), ((V)("A sudden popcorn hop.")), ((V)("Nose twitches, wheeks.")), ((V)("Blinks and scoots back on pattering feet.")), ((V)("Leans in with her eyes shut, content.")), ((V)("Two popcorn hops.")), ((V)("Zips sideways, wheeks, creeps back.")), ((V)("Pitter-pats, then pops.")), ((V)("Pops straight up, looks back, wheeks."))), Lit(ref _sh[235], _ln[235], ((V)("Appalled, then smooths her fur and lifts her chin.")), ((V)("Hmph: frowns and turns her head away.")), ((V)("Dainty sniff, a tiny sneeze behind her paw.")), ((V)("A slow blink, then a glare.")), ((V)("Leans into it, purring - she likes that one.")), ((V)("NOT the belly: swats at your finger, hmph.")), ((V)("Smooths her fur where you poked.")), ((V)("Shakes her paw daintily, chin up.")), ((V)("Tail lashes, glares back over her shoulder."))), Lit(ref _sh[236], _ln[236], ((V)("Warm smile, nuzzles her pup.")), ((V)("Gentle head shake and a soft laugh.")), ((V)("Sniffs your finger, a gentle lick.")), ((V)("Blinks, then checks her pup.")), ((V)("Leans in, hearts.")), ((V)("Hugs her pup closer, giggles.")), ((V)("Wobbles like jelly, checks her pup.")), ((V)("Looks down at her paw, smiles.")), ((V)("Looks back, then checks her pup."))), Lit(ref _sh[237], _ln[237], ((V)("Squashed flat, springs back up.")), ((V)("That eye blinks, a croak.")), ((V)("Zaps your finger with his tongue, gulps.")), ((V)("Double blink, a croak.")), ((V)("Two big throat-puffing croaks.")), ((V)("Giggly croaks, belly jiggles.")), ((V)("Hops away to the side and back.")), ((V)("Springs straight up.")), ((V)("Kicks his back leg, hops."))));
NAME_54 = Lit(ref _sh[239], _ln[239], ((V)("Top of head")), ((V)("ear")), ((V)("Nose")), ((V)("eye")), ((V)("cheek")), ((V)("Belly")), ((V)("side")), ((V)("foot")), ((V)("Tail")));
SPOTS_55 = Arr(Arr(((V)("head")), ((V)(0D))), Arr(((V)("earL")), ((V)((-1D)))), Arr(((V)("earR")), ((V)(1D))), Arr(((V)("nose")), ((V)(0D))), Arr(((V)("eyeL")), ((V)((-1D)))), Arr(((V)("eyeR")), ((V)(1D))), Arr(((V)("cheekL")), ((V)((-1D)))), Arr(((V)("cheekR")), ((V)(1D))), Arr(((V)("belly")), ((V)(0D))), Arr(((V)("sideL")), ((V)((-1D)))), Arr(((V)("sideR")), ((V)(1D))), Arr(((V)("footL")), ((V)((-1D)))), Arr(((V)("footR")), ((V)(1D))), Arr(((V)("tail")), ((V)(1D))));
build_56 = Fn((V _arrowThis1582, int _argc1573, V RE_1579, V TXT_1580, V BODY_1581, V _a1578, V[] _rest1574) => {
MC[] _mc1620 = _mc;
IC[] _ic1590 = _ic;
V ST_1583 = default;
ST_1583 = NewObj(0).V;
{
foreach (V _k1584 in ForInKeys(RE_1579)) {
V key_1585 = default;
key_1585 = _k1584;
V B_1586 = default;
V T_1587 = default;
V D_1588 = default;
B_1586 = (GetK(BODY_1581, key_1585) is var _t1589 && Truthy(_t1589) ? _t1589 : NewObj(0).V);
T_1587 = ((GetK(CARD_22, key_1585) is var _t1591 && !Truthy(_t1591) ? _t1591 : GetC(GetK(CARD_22, key_1585), "T", ref _ic1590[96])) is var _t1592 && Truthy(_t1592) ? _t1592 : ((V)(1D)));
D_1588 = SetK(DESC_23, key_1585, (GetK(DESC_23, key_1585) is var _t1593 && Truthy(_t1593) ? _t1593 : NewObj(0).V));
InvokeC(SPOTS_55, "forEach", ref _mc1620[258], Fn((V _arrowThis1605, int _argc1594, V _a1596, V _a1597, V _a1598, V _a1599, V[] _rest1595) => {
MC[] _mc1614 = _mc;
IC[] _ic1615 = _ic;
V spot_1606 = default;
V t_1607 = default;
V tap_1608 = default;
V tp_1609 = default;
V side_1610 = default;
V L_1611 = default;
V label_1612 = default;
V tx_1613 = default;
V nm_1602 = default;
V s_1604 = default;
{ V _t1600 = ListOf(_a1596);
{ V _t1601 = GetIdx(_t1600, 0D);
nm_1602 = _t1601; }
{ V _t1603 = GetIdx(_t1600, 1D);
s_1604 = _t1603; }
}
spot_1606 = InvokeC(nm_1602, "replace", ref _mc1614[255], NewRegExp(RX0, "[LR]$", ""), ((V)("")));
t_1607 = Call(TL_9, V.Undef, NewObj(0).V, T_1587);
InvokeK(HIT_25, spot_1606, t_1607, s_1604, B_1586);
InvokeK(GetK(RE_1579, key_1585), spot_1606, t_1607, s_1604, B_1586);
if ((SEqS(spot_1606, "side") && !(Truthy(GetC(B_1586, "noWalk", ref _ic1615[97]))))) {
if (Truthy(GetC(B_1586, "hopBack", ref _ic1615[98]))) {
Call(jump_15, V.Undef, t_1607, Lit(ref _sh[240], _ln[240], ((V)(4D)), ((V)(120D)), ((V)(170D)), ((V)(0.1)), ((V)(20D)), ((V)(0D))));
} else {
Call(walkBack_31, V.Undef, t_1607, ((V)(480D)));
}
}
InvokeC(t_1607, "rest", ref _mc1614[256], ((V)(420D)));
tap_1608 = GetC((GetK(GetC(R_8, "STATES", ref _ic1615[99]), ((V)(JsStrBuf.Begin().S("poke_").V(nm_1602).End()))) is var _t1616 && Truthy(_t1616) ? _t1616 : NewObj(0).V), "tap", ref _ic1615[100]);
tp_1609 = tap_1608;
if (Truthy((GetC(B_1586, "earTap", ref _ic1615[101]) is var _t1617 && !Truthy(_t1617) ? _t1617 : (SEqS(spot_1606, "ear") ? V.True : V.False)))) {
tp_1609 = Arr((LtN(s_1604, 0D) ? GetI(GetC(B_1586, "earTap", ref _ic1615[102]), 0) : ((V)((100D - ToNum(GetI(GetC(B_1586, "earTap", ref _ic1615[103]), 0)))))), GetI(GetC(B_1586, "earTap", ref _ic1615[104]), 1));
}
if ((SEqS(spot_1606, "tail") && !(Truthy(GetC(B_1586, "tail", ref _ic1615[105]))))) {
tp_1609 = (GetC(B_1586, "tailTap", ref _ic1615[106]) is var _t1618 && Truthy(_t1618) ? _t1618 : Arr(((V)(78D)), ((V)(72D))));
}
SetK(ST_1583, ((V)(JsStrBuf.Begin().S("poke_").V(nm_1602).S("@").V(key_1585).End())), InvokeC(t_1607, "done", ref _mc1614[257], Lit(ref _sh[241], _ln[241], tp_1609, ((V)(0.5)))));
side_1610 = ((V)((LtN(s_1604, 0D) ? "Left " : ((GtN(s_1604, 0D) && !SEqS(spot_1606, "tail")) ? "Right " : ""))));
L_1611 = (GetC(B_1586, "lbl", ref _ic1615[107]) is var _t1619 && !Truthy(_t1619) ? _t1619 : GetK(GetC(B_1586, "lbl", ref _ic1615[108]), spot_1606));
label_1612 = (Truthy(L_1611) ? (string.Equals(Typeof(L_1611), "function") ? Call(L_1611, V.Undef, s_1604) : Add(((((SEqS(spot_1606, "head") || SEqS(spot_1606, "nose")) || SEqS(spot_1606, "belly")) || SEqS(spot_1606, "tail")) ? ((V)("")) : side_1610), L_1611)) : (((SEqS(spot_1606, "head") || SEqS(spot_1606, "nose")) || SEqS(spot_1606, "belly")) ? GetK(NAME_54, spot_1606) : (SEqS(spot_1606, "tail") ? ((V)((Truthy(GetC(B_1586, "tail", ref _ic1615[109])) ? "Tail" : "Back end"))) : Add(side_1610, GetK(NAME_54, spot_1606)))));
tx_1613 = GetK(GetK(TXT_1580, key_1585), spot_1606);
SetK(D_1588, ((V)(JsStrBuf.Begin().S("poke_").V(nm_1602).End())), Arr(label_1612, (string.Equals(Typeof(tx_1613), "function") ? Call(tx_1613, V.Undef, s_1604) : tx_1613)));
return default;
}, 1, "", true));
}
}
InvokeC(R_8, "add", ref _mc1620[259], ST_1583);
return default;
}, 3, "", true);
SetC(R_8, "POKELIB", Lit(ref _sh[242], _ln[242], HIT_25, SEE_26, see_27, unsee_28, SPOT_29, rub_30, walkBack_31, giggle_32, hmph_33, sneeze_34, sniff_35, lick_36, para_38, leanIn_39, swat_40, pawShake_41, headShake_42, snort_43, freeze_46, curl_47, blushy_48, happy_49, pat_50, smooth_51, build_56), ref _ic57[110]);
Call(build_56, V.Undef, RE_52, TXT_53, BODY_24);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
