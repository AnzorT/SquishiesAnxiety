// house-play-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_play_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(85);
_mc = NewMC(175);
_sh = new Shape[281];
_ln = new string[][] {
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "armR", "close" },
new string[] { "open" },
new string[] { "open" },
new string[] { "puff" },
new string[] { "armR" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "curl", "sqz", "hap", "smile" },
new string[] { "sn", "p", "k" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "hap", "smile", "open", "tongue" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "puff", "htilt" },
new string[] { "puff", "htilt" },
new string[] { "pitch", "ly", "wide" },
new string[] { "sn", "p", "k" },
new string[] { "curl", "sq", "close" },
new string[] { "curl", "wide" },
new string[] { "curl", "sq", "close" },
new string[] { "wide", "open" },
new string[] { "sn", "p", "k" },
new string[] { "sqz", "hap", "smile", "wag" },
new string[] { "sn", "p", "k" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "sn", "p" },
new string[] { "puff", "hap", "smile" },
new string[] { "sn", "p", "k" },
new string[] { "blush", "sqz", "htilt", "smile" },
new string[] { "blush", "close", "smile", "htilt" },
new string[] { "sn", "p", "k" },
new string[] { "ear" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "sn", "sy", "p", "k" },
new string[] { "htilt", "close", "pitch", "smile" },
new string[] { "sqz" },
new string[] { "armR", "close" },
new string[] { "sn", "p", "k" },
new string[] { "armL", "armR", "close", "smile" },
new string[] { "sn", "p" },
new string[] { "sq", "puff" },
new string[] { "sq", "puff" },
new string[] { "sqz", "smile" },
new string[] { "wide", "open" },
new string[] { "sn", "p", "k" },
new string[] { "hap", "smile", "ly" },
new string[] { "sn", "p" },
new string[] { "puff", "open" },
new string[] { "puff", "sq" },
new string[] { "sn", "sp", "p" },
new string[] { "glow", "wide", "hap" },
new string[] { "sn", "sp", "p" },
new string[] { "zap", "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "wide" },
new string[] { "zap", "x", "sqz" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "wide", "open" },
new string[] { "sn", "p", "k" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sn", "p" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "sqz", "smile" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "armR" },
new string[] { "sn", "p", "k" },
new string[] { "sn", "p" },
new string[] { "spout", "glow" },
new string[] { "spout" },
new string[] { "sn", "sp", "p" },
new string[] { "sq", "close", "smile" },
new string[] { "sq", "blush", "smile", "close" },
new string[] { "sn", "p", "k" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sn", "p" },
new string[] { "tilt", "turn" },
new string[] { "tilt", "turn" },
new string[] { "sn", "p" },
new string[] { "fw", "smile", "hap" },
new string[] { "fw" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "fw", "hap" },
new string[] { "sn", "p", "k" },
new string[] { "split", "shuf", "hap" },
new string[] { "sn", "p" },
new string[] { "melt", "close", "smile" },
new string[] { "melt", "wide", "open" },
new string[] { "sn", "p", "k" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chb", "frown", "smile" },
new string[] { "wide", "open", "frown" },
new string[] { "sn", "p", "k" },
new string[] { "slurp", "sqz" },
new string[] { "slurp", "sqz" },
new string[] { "sn", "p" },
new string[] { "armR", "smile" },
new string[] { "armR" },
new string[] { "armR", "hRx", "hRy", "puff", "sqz", "hap" },
new string[] { "armR", "puff" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "armL", "close", "smile" },
new string[] { "sn", "cOrd", "p", "k" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sn", "p" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "sn", "sp", "p" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sn", "sp", "p" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "open" },
new string[] { "open" },
new string[] { "sn", "sp", "p" },
new string[] { "blo", "puff" },
new string[] { "blo", "puff" },
new string[] { "sn", "p" },
new string[] { "nk", "wide", "hap" },
new string[] { "sn", "sp", "p" },
new string[] { "ow", "osp", "hap" },
new string[] { "ow", "hap", "smile" },
new string[] { "sn", "p", "k" },
new string[] { "tsw" },
new string[] { "tlf", "tsw" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "tlf" },
new string[] { "sn", "sy", "p" },
new string[] { "glow", "hsw" },
new string[] { "sn", "p" },
new string[] { "crw" },
new string[] { "crs" },
new string[] { "crs" },
new string[] { "crw" },
new string[] { "sn", "p" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "sn", "p" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "sn", "p" },
new string[] { "sqz", "mw" },
new string[] { "frown", "wide", "sqz", "open" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sqz", "mw", "frown", "wide" },
new string[] { "armR" },
new string[] { "sn", "p", "k" },
new string[] { "fzz", "sqz" },
new string[] { "sn", "p" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sn", "p" },
new string[] { "blush", "lfl", "smile" },
new string[] { "sn", "p" },
new string[] { "wfl", "wsp", "brf" },
new string[] { "sn", "p" },
new string[] { "wfl" },
new string[] { "sn", "p" },
new string[] { "sn", "p" },
new string[] { "armL", "armR", "smile", "blush" },
new string[] { "sn", "p", "k" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "wfl", "armL", "armR" },
new string[] { "sn", "sp", "p" },
new string[] { "tsw" },
new string[] { "mfl", "open" },
new string[] { "mfl", "open" },
new string[] { "sn", "sy", "p" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "sn", "p", "k" },
new string[] { "tsw" },
new string[] { "tfl", "tsw" },
new string[] { "sn", "sy", "p", "k" },
new string[] { "ear" },
new string[] { "sn", "sy", "p" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "sn", "p" },
new string[] { "blm", "lfl" },
new string[] { "sn", "p" },
new string[] { "flL", "flR" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "flL", "flR" },
new string[] { "sn", "p" },
new string[] { "gho", "flr" },
new string[] { "sn", "p" },
new string[] { "wfl", "wsp" },
new string[] { "sn", "p" },
new string[] { "fzz" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz" },
new string[] { "sn", "p" },
new string[] { "sn", "p" },
new string[] { "jig", "hap" },
new string[] { "sn", "p" },
new string[] { "cfl" },
new string[] { "cfl", "open", "hap" },
new string[] { "cfl", "sqz", "smile" },
new string[] { "cfl", "wide", "open" },
new string[] { "sn", "p", "k" },
new string[] { "tsw" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "sn", "sy", "p" },
new string[] { "glo", "gwh" },
new string[] { "sn", "p" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sn", "p" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sn", "p" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "sn", "p" },
new string[] { "lean", "tilt", "smile" },
new string[] { "sn", "p" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sn", "p" },
new string[] { "sq", "x" },
new string[] { "sq", "x" },
new string[] { "sn", "p" },
new string[] { "sq", "smile", "close" },
new string[] { "sn", "p" },
new string[] { "open", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "sn", "p" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "smile" },
new string[] { "sn", "p" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "sn", "p" },
new string[] { "armL", "armR", "hLx", "hRx" },
new string[] { "sn", "sp", "p" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sn", "p" },
new string[] { "curl" },
new string[] { "sn", "p" },
new string[] { "armL", "armR", "hLy", "hRy", "open" },
new string[] { "sn", "p" },
new string[] { "sn", "p" },
new string[] { "armL", "close", "smile" },
new string[] { "sn", "p" },
new string[] { "armL", "armR", "hLy", "hRy", "hLx", "hRx" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[84]), ref _mc[174], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc104 = _mc;
V playBuild_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V PROF_14 = default;
V sp_15 = default;
V bk_16 = default;
V ears_17 = default;
V lick_18 = default;
V nib_19 = default;
V LAPS_20 = default;
V RND_21 = default;
V C_22 = default;
if (_self2.IsNullish) _self2 = GlobalV;
{ V _t23 = H_9;
if (_t23.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t23));
{ V _t24 = Get(_t23, "playBuild");
playBuild_10 = _t24; }
{ V _t25 = Get(_t23, "hand");
hand_11 = _t25; }
{ V _t26 = Get(_t23, "both");
both_12 = _t26; }
{ V _t27 = Get(_t23, "o");
o_13 = _t27; }
{ V _t28 = Get(_t23, "PROF");
PROF_14 = _t28; } }
sp_15 = Fn((V _arrowThis39, int _argc29, V t_35, V v_36, V d_37, V hold_38, V[] _rest30) => {
MC[] _mc50 = _mc;
V b_40 = default;
b_40 = NewObj(0).V;
InvokeC(Object_keys(v_36), "forEach", ref _mc50[0], Fn((V _arrowThis48, int _argc41, V k_47, V _a44, V _a45, V _a46, V[] _rest42) => {
IC[] _ic49 = _ic;
return SetK(b_40, k_47, (!GetK(GetC(t_35, "B", ref _ic49[3]), k_47).IsNullish ? GetK(GetC(t_35, "B", ref _ic49[2]), k_47) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_35, "to", ref _mc50[1], ((V)((ToNum((d_37 is var _t53 && Truthy(_t53) ? _t53 : ((V)(700D)))) * 0.4))), v_36, ((V)("o"))), "wait", ref _mc50[2], (hold_38 is var _t52 && Truthy(_t52) ? _t52 : ((V)(300D)))), "to", ref _mc50[3], ((V)((ToNum((d_37 is var _t51 && Truthy(_t51) ? _t51 : ((V)(700D)))) * 0.6))), b_40, ((V)("io")));
return t_35;
return default;
}, 4, "", true);
bk_16 = Fn((V _arrowThis62, int _argc54, V t_60, V d_61, V _a58, V _a59, V[] _rest55) => {
MC[] _mc64 = _mc;
return InvokeC(t_60, "back", ref _mc64[4], (d_61 is var _t63 && Truthy(_t63) ? _t63 : ((V)(420D))));
}, 2, "", true);
ears_17 = Fn((V _arrowThis73, int _argc65, V t_71, V n_72, V _a69, V _a70, V[] _rest66) => {
MC[] _mc77 = _mc;
{
double i_74 = 0;
i_74 = 0D;
while (true) {
if (!(Lt(((V)(i_74)), (n_72 is var _t76 && Truthy(_t76) ? _t76 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_71, "to", ref _mc77[5], ((V)(110D)), Lit(ref _sh[1], _ln[1], ((V)((-14D))), ((V)(14D))), ((V)("o"))), "to", ref _mc77[6], ((V)(130D)), Lit(ref _sh[0], _ln[0], ((V)(10D)), ((V)((-10D)))));
i_74++;
}
}
return InvokeC(t_71, "to", ref _mc77[7], ((V)(140D)), Lit(ref _sh[2], _ln[2], ((V)(0D)), ((V)(0D))));
return default;
}, 2, "", true);
lick_18 = Fn((V _arrowThis85, int _argc78, V t_84, V _a81, V _a82, V _a83, V[] _rest79) => {
MC[] _mc86 = _mc;
InvokeC(Invoke(InvokeC(t_84, "to", ref _mc86[8], ((V)(380D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Lit(ref _sh[6], _ln[6], ((V)(34D)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1300D)), ((V)(5D)), Lit(ref _sh[4], _ln[4], ((V)(0.6))), Lit(ref _sh[5], _ln[5], ((V)(0.1))), ((V)("s"))), "to", ref _mc86[9], ((V)(200D)), Lit(ref _sh[3], _ln[3], ((V)(0D))));
return Call(bk_16, V.Undef, t_84);
return default;
}, 1, "", true);
nib_19 = Fn((V _arrowThis94, int _argc87, V t_93, V _a90, V _a91, V _a92, V[] _rest88) => {
MC[] _mc95 = _mc;
InvokeC(Invoke(InvokeC(InvokeC(t_93, "to", ref _mc95[10], ((V)(320D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-12D)))), Lit(ref _sh[10], _ln[10], ((V)(32D)))), ((V)("io"))), "to", ref _mc95[11], ((V)(260D)), Lit(ref _sh[9], _ln[9], ((V)(1D)))), "osc", ((V)(900D)), ((V)(5D)), Lit(ref _sh[7], _ln[7], ((V)(0.2))), Lit(ref _sh[8], _ln[8], ((V)(0D))), ((V)("l"))), "fx", ref _mc95[12], ((V)("crumb")), ((V)("mouth")));
return Call(bk_16, V.Undef, t_93);
return default;
}, 1, "", true);
LAPS_20 = Lit(ref _sh[11], _ln[11], ((V)(64D)), ((V)(64D)), ((V)(2D)), ((V)((-2D))), ((V)(0D)), ((V)(0D)));
RND_21 = Object_fromEntries(InvokeC(InvokeC(((V)("lumi plip mallow bao dunkie frybo bunbun choco scoop boba chefbun pina avo berri lemmy kiwi peachy melo pitaya tutti floof ember cuppy chip twisty crois maca puddi mochi cakey")), "split", ref _mc104[13], ((V)(" "))), "map", ref _mc104[14], FnTup((V _arrowThis103, int _argc96, V k_102, V _a99, V _a100, V _a101, V[] _rest97) => {
return new Tup(k_102, ((V)(1D)));
}, 1, "", true)));
C_22 = NewObj(80).Put("mittens", Lit(ref _sh[13], _ln[13], ((V)("fish")), Fn((V _arrowThis112, int _argc105, V t_111, V _a108, V _a109, V _a110, V[] _rest106) => {
return Call(sp_15, V.Undef, t_111, Lit(ref _sh[12], _ln[12], ((V)(0.9)), ((V)(0.6)), ((V)(1D)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true), lick_18)).Put("biscuit", Lit(ref _sh[22], _ln[22], ((V)("bone")), Fn((V _arrowThis120, int _argc113, V t_119, V _a116, V _a117, V _a118, V[] _rest114) => {
MC[] _mc121 = _mc;
Invoke(InvokeC(t_119, "to", ref _mc121[15], ((V)(200D)), Lit(ref _sh[16], _ln[16], ((V)(1D)), ((V)(1D)), ((V)(0.5)), ((V)(0.5)))), "osc", ((V)(1500D)), ((V)(8D)), Lit(ref _sh[14], _ln[14], ((V)(28D))), Lit(ref _sh[15], _ln[15], ((V)((-28D)))), ((V)("o")));
Call(bk_16, V.Undef, t_119);
return default;
}, 1, "p", true), Fn((V _arrowThis129, int _argc122, V t_128, V _a125, V _a126, V _a127, V[] _rest123) => {
MC[] _mc131 = _mc;
IC[] _ic130 = _ic;
Invoke(Invoke(InvokeC(t_128, "to", ref _mc131[16], ((V)(300D)), Lit(ref _sh[21], _ln[21], ((V)((ToNum(GetC(GetC(t_128, "B", ref _ic130[4]), "pitch", ref _ic130[5])) - 0.16))), ((V)(0.8)), ((V)(0.6)))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[19], _ln[19], ((V)(0.4)), ((V)(3D))), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((-3D)))), ((V)("l"))), "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[17], _ln[17], ((V)(26D))), Lit(ref _sh[18], _ln[18], ((V)((-26D)))), ((V)("o")));
Call(bk_16, V.Undef, t_128);
return default;
}, 1, "k", true))).Put("prickle", Lit(ref _sh[27], _ln[27], ((V)("berry")), Fn((V _arrowThis139, int _argc132, V t_138, V _a135, V _a136, V _a137, V[] _rest133) => {
IC[] _ic140 = _ic;
return Call(sp_15, V.Undef, t_138, Lit(ref _sh[23], _ln[23], ((V)(1D)), Add(GetC(GetC(t_138, "B", ref _ic140[6]), "sq", ref _ic140[7]), ((V)(0.12))), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true), Fn((V _arrowThis148, int _argc141, V t_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc150 = _mc;
IC[] _ic149 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_147, "to", ref _mc150[17], ((V)(300D)), Lit(ref _sh[26], _ln[26], ((V)(0.8)), ((V)(0.3)))), "fx", ref _mc150[18], ((V)("steam")), ((V)("head"))), "to", ref _mc150[19], ((V)(300D)), Lit(ref _sh[25], _ln[25], ((V)(0.8)), Add(GetC(GetC(t_147, "B", ref _ic149[8]), "sq", ref _ic149[9]), ((V)(0.1))), ((V)(1D)))), "wait", ref _mc150[20], ((V)(500D))), "to", ref _mc150[21], ((V)(200D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0.5))), ((V)("o")));
Call(bk_16, V.Undef, t_147);
return default;
}, 1, "k", true))).Put("truffle", Lit(ref _sh[29], _ln[29], ((V)("apple")), Fn((V _arrowThis158, int _argc151, V t_157, V _a154, V _a155, V _a156, V[] _rest152) => {
return Call(sp_15, V.Undef, t_157, Lit(ref _sh[28], _ln[28], ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(20D))), ((V)(1300D)), ((V)(900D)));
}, 1, "p", true), nib_19)).Put("ribbit", Lit(ref _sh[32], _ln[32], ((V)("berry")), Fn((V _arrowThis166, int _argc159, V t_165, V _a162, V _a163, V _a164, V[] _rest160) => {
MC[] _mc174 = _mc;
IC[] _ic169 = _ic;
{
double i_167 = 0;
i_167 = 0D;
while (true) {
if (!((i_167 < 2D))) break;
InvokeC(InvokeC(t_165, "to", ref _mc174[22], ((V)(120D)), Lit(ref _sh[31], _ln[31], Add((GetC(GetC(t_165, "B", ref _ic169[14]), "lift", ref _ic169[15]) is var _t172 && Truthy(_t172) ? _t172 : ((V)(0D))), ((V)(3D))), ((V)((ToNum((GetC(GetC(t_165, "B", ref _ic169[16]), "sq", ref _ic169[17]) is var _t173 && Truthy(_t173) ? _t173 : ((V)(0D)))) - 0.06))), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc174[23], ((V)(160D)), Lit(ref _sh[30], _ln[30], (GetC(GetC(t_165, "B", ref _ic169[10]), "lift", ref _ic169[11]) is var _t170 && Truthy(_t170) ? _t170 : ((V)(0D))), Add((GetC(GetC(t_165, "B", ref _ic169[12]), "sq", ref _ic169[13]) is var _t171 && Truthy(_t171) ? _t171 : ((V)(0D))), ((V)(0.04)))), ((V)("i")));
i_167++;
}
}
Call(bk_16, V.Undef, t_165);
return default;
}, 1, "p", true))).Put("nibbles", Lit(ref _sh[34], _ln[34], ((V)("nut")), Fn((V _arrowThis182, int _argc175, V t_181, V _a178, V _a179, V _a180, V[] _rest176) => {
return Call(sp_15, V.Undef, t_181, Lit(ref _sh[33], _ln[33], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)(1200D)), ((V)(800D)));
}, 1, "p", true), nib_19)).Put("quill", Lit(ref _sh[37], _ln[37], ((V)("berry")), Fn((V _arrowThis190, int _argc183, V t_189, V _a186, V _a187, V _a188, V[] _rest184) => {
return Call(sp_15, V.Undef, t_189, Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(0.6)), ((V)(7D)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true), Fn((V _arrowThis198, int _argc191, V t_197, V _a194, V _a195, V _a196, V[] _rest192) => {
MC[] _mc199 = _mc;
Call(sp_15, V.Undef, t_197, Lit(ref _sh[36], _ln[36], ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)((-6D)))), ((V)(1200D)), ((V)(800D)));
InvokeC(t_197, "fx", ref _mc199[24], ((V)("heart")), ((V)("head")));
return default;
}, 1, "k", true))).Put("poppy", Lit(ref _sh[43], _ln[43], ((V)("carrot")), Lit(ref _sh[38], _ln[38], ((V)(22D))), Fn((V _arrowThis207, int _argc200, V t_206, V _a203, V _a204, V _a205, V[] _rest201) => {
Invoke(t_206, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[39], _ln[39], ((V)((-18D))), ((V)(16D))), Lit(ref _sh[40], _ln[40], ((V)(16D)), ((V)((-18D)))), ((V)("s")));
Call(bk_16, V.Undef, t_206);
return default;
}, 1, "p", true), Fn((V _arrowThis215, int _argc208, V t_214, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc223 = _mc;
IC[] _ic218 = _ic;
{
double i_216 = 0;
i_216 = 0D;
while (true) {
if (!((i_216 < 2D))) break;
InvokeC(InvokeC(t_214, "to", ref _mc223[25], ((V)(120D)), Lit(ref _sh[42], _ln[42], Add((GetC(GetC(t_214, "B", ref _ic218[22]), "lift", ref _ic218[23]) is var _t221 && Truthy(_t221) ? _t221 : ((V)(0D))), ((V)(3D))), ((V)((ToNum((GetC(GetC(t_214, "B", ref _ic218[24]), "sq", ref _ic218[25]) is var _t222 && Truthy(_t222) ? _t222 : ((V)(0D)))) - 0.06))), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc223[26], ((V)(160D)), Lit(ref _sh[41], _ln[41], (GetC(GetC(t_214, "B", ref _ic218[18]), "lift", ref _ic218[19]) is var _t219 && Truthy(_t219) ? _t219 : ((V)(0D))), Add((GetC(GetC(t_214, "B", ref _ic218[20]), "sq", ref _ic218[21]) is var _t220 && Truthy(_t220) ? _t220 : ((V)(0D))), ((V)(0.04)))), ((V)("i")));
i_216++;
}
}
Call(bk_16, V.Undef, t_214);
return default;
}, 1, "k", true))).Put("duchess", Lit(ref _sh[47], _ln[47], ((V)("fish")), Fn((V _arrowThis231, int _argc224, V t_230, V _a227, V _a228, V _a229, V[] _rest225) => {
IC[] _ic232 = _ic;
return Call(sp_15, V.Undef, t_230, Lit(ref _sh[44], _ln[44], ((V)(9D)), ((V)(0.6)), Add(GetC(GetC(t_230, "B", ref _ic232[26]), "pitch", ref _ic232[27]), ((V)(0.14))), ((V)(0.6))), ((V)(1400D)), ((V)(1000D)));
}, 1, "p", true), Fn((V _arrowThis240, int _argc233, V t_239, V _a236, V _a237, V _a238, V[] _rest234) => {
MC[] _mc241 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_239, "to", ref _mc241[27], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[46], _ln[46], ((V)(34D)), ((V)(0.7))))), "wait", ref _mc241[28], ((V)(600D))), "to", ref _mc241[29], ((V)(260D)), Lit(ref _sh[45], _ln[45], ((V)(0.5)))), "fx", ref _mc241[30], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_239);
return default;
}, 1, "k", true))).Put("mamapaws", Lit(ref _sh[49], _ln[49], ((V)("bone")), Fn((V _arrowThis249, int _argc242, V t_248, V _a245, V _a246, V _a247, V[] _rest243) => {
MC[] _mc250 = _mc;
Call(sp_15, V.Undef, t_248, Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(12D)), ((V)(1D))), Lit(ref _sh[48], _ln[48], ((V)(18D)), ((V)(18D)), ((V)(0.6)), ((V)(1D)))), ((V)(1400D)), ((V)(1000D)));
InvokeC(t_248, "fx", ref _mc250[31], ((V)("heart")), ((V)("head")));
return default;
}, 1, "p", true))).Put("nimbo", Lit(ref _sh[54], _ln[54], ((V)("candy")), Fn((V _arrowThis258, int _argc251, V t_257, V _a254, V _a255, V _a256, V[] _rest252) => {
MC[] _mc260 = _mc;
IC[] _ic259 = _ic;
InvokeC(Invoke(InvokeC(t_257, "fx", ref _mc260[32], ((V)("drop")), ((V)("body")), ((V)(4D))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[50], _ln[50], Add(GetC(GetC(t_257, "B", ref _ic259[28]), "sq", ref _ic259[29]), ((V)(0.06))), ((V)(0.4))), Lit(ref _sh[51], _ln[51], GetC(GetC(t_257, "B", ref _ic259[30]), "sq", ref _ic259[31]), ((V)(0D))), ((V)("s"))), "fx", ref _mc260[33], ((V)("drop")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_257);
return default;
}, 1, "p", true), Fn((V _arrowThis268, int _argc261, V t_267, V _a264, V _a265, V _a266, V[] _rest262) => {
MC[] _mc269 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_267, "fx", ref _mc269[34], ((V)("drop")), ((V)("body")), ((V)(3D))), "to", ref _mc269[35], ((V)(300D)), Lit(ref _sh[53], _ln[53], ((V)(0.7)), ((V)(0.3)))), "fx", ref _mc269[36], ((V)("steam")), ((V)("head"))), "wait", ref _mc269[37], ((V)(400D))), "to", ref _mc269[38], ((V)(260D)), Lit(ref _sh[52], _ln[52], ((V)(0.6)), ((V)(1D))));
Call(bk_16, V.Undef, t_267);
return default;
}, 1, "k", true))).Put("lumi", Lit(ref _sh[56], _ln[56], ((V)("honey")), Fn((V _arrowThis277, int _argc270, V t_276, V _a273, V _a274, V _a275, V[] _rest271) => {
MC[] _mc278 = _mc;
InvokeC(InvokeC(InvokeC(t_276, "fx", ref _mc278[39], ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc278[40], ((V)(400D)), Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(1D)), ((V)((-0.6))))), "wait", ref _mc278[41], ((V)(600D)));
Call(bk_16, V.Undef, t_276);
return default;
}, 1, "p", true))).Put("bubbly", Lit(ref _sh[59], _ln[59], ((V)("candy")), LAPS_20, Fn((V _arrowThis286, int _argc279, V t_285, V _a282, V _a283, V _a284, V[] _rest280) => {
MC[] _mc290 = _mc;
IC[] _ic289 = _ic;
{
double i_287 = 0;
i_287 = 0D;
while (true) {
if (!((i_287 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_285, "to", ref _mc290[42], ((V)(300D)), Lit(ref _sh[58], _ln[58], ((V)(0.6)), Add(GetC(GetC(t_285, "B", ref _ic289[32]), "sq", ref _ic289[33]), ((V)(0.05))))), "to", ref _mc290[43], ((V)(200D)), Lit(ref _sh[57], _ln[57], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc290[44], ((V)((NumTruthy(i_287) ? "bigbubble" : "bubble"))), ((V)("mouth")), ((V)(2D)));
i_287++;
}
}
Call(bk_16, V.Undef, t_285);
return default;
}, 1, "p", true))).Put("twinkle", Lit(ref _sh[61], _ln[61], ((V)("star")), LAPS_20, Fn((V _arrowThis298, int _argc291, V t_297, V _a294, V _a295, V _a296, V[] _rest292) => {
MC[] _mc299 = _mc;
Call(sp_15, V.Undef, t_297, Lit(ref _sh[60], _ln[60], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1200D)), ((V)(800D)));
InvokeC(t_297, "fx", ref _mc299[45], ((V)("spark")), ((V)("body")), ((V)(5D)));
return default;
}, 1, "p", true))).Put("zappi", Lit(ref _sh[70], _ln[70], ((V)("bolt")), Fn((V _arrowThis307, int _argc300, V t_306, V _a303, V _a304, V _a305, V[] _rest301) => {
MC[] _mc308 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_306, "to", ref _mc308[46], ((V)(80D)), Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)(1D))), ((V)("o"))), "osc", ((V)(420D)), ((V)(4D)), Lit(ref _sh[63], _ln[63], ((V)((-0.5)))), Lit(ref _sh[64], _ln[64], ((V)(0.5))), ((V)("l"))), "fx", ref _mc308[47], ((V)("spark")), ((V)("body")), ((V)(5D))), "to", ref _mc308[48], ((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_306);
return default;
}, 1, "p", true), Fn((V _arrowThis316, int _argc309, V t_315, V _a312, V _a313, V _a314, V[] _rest310) => {
MC[] _mc317 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(InvokeC(t_315, "to", ref _mc317[49], ((V)(80D)), Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc317[50], ((V)("spark")), ((V)("pawR")), ((V)(5D))), "osc", ((V)(420D)), ((V)(4D)), Lit(ref _sh[67], _ln[67], ((V)((-0.5)))), Lit(ref _sh[68], _ln[68], ((V)(0.5))), ((V)("l"))), "fx", ref _mc317[51], ((V)("steam")), ((V)("pawR"))), "to", ref _mc317[52], ((V)(300D)), Lit(ref _sh[66], _ln[66], ((V)(0D)), ((V)(0D)), ((V)(0.6))));
Call(bk_16, V.Undef, t_315);
return default;
}, 1, "k", true))).Put("plip", Lit(ref _sh[73], _ln[73], ((V)("berry")), Fn((V _arrowThis325, int _argc318, V t_324, V _a321, V _a322, V _a323, V[] _rest319) => {
MC[] _mc327 = _mc;
IC[] _ic326 = _ic;
InvokeC(Invoke(t_324, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[71], _ln[71], Add(GetC(GetC(t_324, "B", ref _ic326[34]), "sq", ref _ic326[35]), ((V)(0.08)))), Lit(ref _sh[72], _ln[72], ((V)((ToNum(GetC(GetC(t_324, "B", ref _ic326[36]), "sq", ref _ic326[37])) - 0.03)))), ((V)("o"))), "fx", ref _mc327[53], ((V)("drop")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_324);
return default;
}, 1, "p", true))).Put("breeze", Lit(ref _sh[80], _ln[80], ((V)("apple")), Fn((V _arrowThis335, int _argc328, V t_334, V _a331, V _a332, V _a333, V[] _rest329) => {
MC[] _mc336 = _mc;
InvokeC(InvokeC(InvokeC(t_334, "to", ref _mc336[54], ((V)(400D)), Lit(ref _sh[75], _ln[75], ((V)(0.8)))), "to", ref _mc336[55], ((V)(300D)), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(0.35))), ((V)("o"))), "fx", ref _mc336[56], ((V)("gust")), ((V)("head")));
Call(bk_16, V.Undef, t_334);
return default;
}, 1, "p", true), Fn((V _arrowThis344, int _argc337, V t_343, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc345 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_343, "to", ref _mc345[57], ((V)(380D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-12D)))), Lit(ref _sh[79], _ln[79], ((V)(34D)))), ((V)("io"))), "to", ref _mc345[58], ((V)(400D)), Lit(ref _sh[78], _ln[78], ((V)(0.9)))), "to", ref _mc345[59], ((V)(400D)), Lit(ref _sh[77], _ln[77], ((V)(0D)), ((V)(0.4)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc345[60], ((V)("gust")), ((V)("mouth"))), "fx", ref _mc345[61], ((V)("steam")), ((V)("pawR"))), "wait", ref _mc345[62], ((V)(300D))), "to", ref _mc345[63], ((V)(200D)), Lit(ref _sh[76], _ln[76], ((V)(0.6)), ((V)(1D))));
Call(bk_16, V.Undef, t_343);
return default;
}, 1, "k", true))).Put("dusty", Lit(ref _sh[81], _ln[81], ((V)("flower")), Fn((V _arrowThis353, int _argc346, V t_352, V _a349, V _a350, V _a351, V[] _rest347) => {
MC[] _mc354 = _mc;
InvokeC(Call(ears_17, V.Undef, t_352, ((V)(3D))), "fx", ref _mc354[64], ((V)("dust")), ((V)("body")), ((V)(4D)));
Call(bk_16, V.Undef, t_352);
return default;
}, 1, "p", true))).Put("aurora", Lit(ref _sh[84], _ln[84], ((V)("fish")), LAPS_20, Fn((V _arrowThis362, int _argc355, V t_361, V _a358, V _a359, V _a360, V[] _rest356) => {
MC[] _mc363 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_361, "to", ref _mc363[65], ((V)(300D)), Lit(ref _sh[83], _ln[83], ((V)(1D))), ((V)("o"))), "fx", ref _mc363[66], ((V)("gush")), ((V)("head")), ((V)(3D))), "wait", ref _mc363[67], ((V)(500D))), "to", ref _mc363[68], ((V)(400D)), Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0.8)))), "wait", ref _mc363[69], ((V)(400D)));
Call(bk_16, V.Undef, t_361, ((V)(600D)));
return default;
}, 1, "p", true))).Put("mallow", Lit(ref _sh[87], _ln[87], ((V)("candy")), Fn((V _arrowThis371, int _argc364, V t_370, V _a367, V _a368, V _a369, V[] _rest365) => {
IC[] _ic372 = _ic;
return Call(sp_15, V.Undef, t_370, Lit(ref _sh[85], _ln[85], Add(GetC(GetC(t_370, "B", ref _ic372[38]), "sq", ref _ic372[39]), ((V)(0.18))), ((V)(0.8)), ((V)(1D))), ((V)(1400D)), ((V)(1000D)));
}, 1, "p", true), Fn((V _arrowThis380, int _argc373, V t_379, V _a376, V _a377, V _a378, V[] _rest374) => {
MC[] _mc382 = _mc;
IC[] _ic381 = _ic;
Call(sp_15, V.Undef, t_379, Lit(ref _sh[86], _ln[86], Add(GetC(GetC(t_379, "B", ref _ic381[40]), "sq", ref _ic381[41]), ((V)(0.14))), ((V)(1D)), ((V)(1D)), ((V)(0.6))), ((V)(1400D)), ((V)(900D)));
InvokeC(t_379, "fx", ref _mc382[70], ((V)("steam")), ((V)("head")));
return default;
}, 1, "k", true))).Put("bao", Lit(ref _sh[90], _ln[90], ((V)("cup")), Fn((V _arrowThis390, int _argc383, V t_389, V _a386, V _a387, V _a388, V[] _rest384) => {
MC[] _mc392 = _mc;
IC[] _ic391 = _ic;
InvokeC(Invoke(InvokeC(t_389, "fx", ref _mc392[71], ((V)("steam")), ((V)("head"))), "osc", ((V)(1200D)), ((V)(2D)), Lit(ref _sh[88], _ln[88], Add(GetC(GetC(t_389, "B", ref _ic391[42]), "sq", ref _ic391[43]), ((V)(0.06)))), Lit(ref _sh[89], _ln[89], GetC(GetC(t_389, "B", ref _ic391[44]), "sq", ref _ic391[45])), ((V)("s"))), "fx", ref _mc392[72], ((V)("steam")), ((V)("head")));
Call(bk_16, V.Undef, t_389);
return default;
}, 1, "p", true))).Put("dunkie", Lit(ref _sh[93], _ln[93], ((V)("cup")), Fn((V _arrowThis400, int _argc393, V t_399, V _a396, V _a397, V _a398, V[] _rest394) => {
MC[] _mc401 = _mc;
InvokeC(Invoke(t_399, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[91], _ln[91], ((V)(5D)), ((V)(0.3))), Lit(ref _sh[92], _ln[92], ((V)((-5D))), ((V)((-0.3)))), ((V)("s"))), "fx", ref _mc401[73], ((V)("sprinkle")), ((V)("head")));
Call(bk_16, V.Undef, t_399);
return default;
}, 1, "p", true))).Put("frybo", Lit(ref _sh[99], _ln[99], ((V)("ketchup")), Fn((V _arrowThis409, int _argc402, V t_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc410 = _mc;
Call(sp_15, V.Undef, t_408, Lit(ref _sh[94], _ln[94], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)(1200D)), ((V)(800D)));
InvokeC(t_408, "fx", ref _mc410[74], ((V)("salt")), ((V)("head")));
return default;
}, 1, "p", true), Fn((V _arrowThis418, int _argc411, V t_417, V _a414, V _a415, V _a416, V[] _rest412) => {
MC[] _mc419 = _mc;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_417, "to", ref _mc419[75], ((V)(300D)), Lit(ref _sh[98], _ln[98], ((V)(0.8)), ((V)(1D))), ((V)("o"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[96], _ln[96], ((V)(3D))), Lit(ref _sh[97], _ln[97], ((V)((-3D)))), ((V)("l"))), "fx", ref _mc419[76], ((V)("salt")), ((V)("head")), ((V)(4D))), "fx", ref _mc419[77], ((V)("salt")), ((V)("pawR")), ((V)(3D))), "to", ref _mc419[78], ((V)(300D)), Lit(ref _sh[95], _ln[95], ((V)(0D))));
Call(bk_16, V.Undef, t_417);
return default;
}, 1, "k", true))).Put("bunbun", Lit(ref _sh[101], _ln[101], ((V)("cheese")), Fn((V _arrowThis427, int _argc420, V t_426, V _a423, V _a424, V _a425, V[] _rest421) => {
return Call(sp_15, V.Undef, t_426, Lit(ref _sh[100], _ln[100], ((V)(0.5)), ((V)(0.3)), ((V)(1D))), ((V)(1300D)), ((V)(800D)));
}, 1, "p", true))).Put("choco", Lit(ref _sh[104], _ln[104], ((V)("nut")), Fn((V _arrowThis435, int _argc428, V t_434, V _a431, V _a432, V _a433, V[] _rest429) => {
return Call(sp_15, V.Undef, t_434, Lit(ref _sh[102], _ln[102], ((V)(0.5)), ((V)(0.8)), ((V)(1D))), ((V)(1500D)), ((V)(1000D)));
}, 1, "p", true), Fn((V _arrowThis443, int _argc436, V t_442, V _a439, V _a440, V _a441, V[] _rest437) => {
MC[] _mc444 = _mc;
Call(sp_15, V.Undef, t_442, Lit(ref _sh[103], _ln[103], ((V)(0.7)), ((V)(0.6)), ((V)(0.3))), ((V)(1400D)), ((V)(800D)));
InvokeC(InvokeC(t_442, "fx", ref _mc444[79], ((V)("steam")), ((V)("head"))), "fx", ref _mc444[80], ((V)("sweat")), ((V)("head")));
return default;
}, 1, "k", true))).Put("scoop", Lit(ref _sh[110], _ln[110], ((V)("cherry")), Fn((V _arrowThis452, int _argc445, V t_451, V _a448, V _a449, V _a450, V[] _rest446) => {
Invoke(t_451, "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[105], _ln[105], ((V)(0.9))), Lit(ref _sh[106], _ln[106], ((V)(0D))), ((V)("o")));
Call(bk_16, V.Undef, t_451);
return default;
}, 1, "p", true), Fn((V _arrowThis460, int _argc453, V t_459, V _a456, V _a457, V _a458, V[] _rest454) => {
MC[] _mc461 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_459, "fx", ref _mc461[81], ((V)("sweat")), ((V)("head"))), "to", ref _mc461[82], ((V)(300D)), Lit(ref _sh[109], _ln[109], ((V)(0.7)), ((V)(0.3)), ((V)(0.3)))), "fx", ref _mc461[83], ((V)("drop")), ((V)("head")), ((V)(2D))), "wait", ref _mc461[84], ((V)(500D))), "to", ref _mc461[85], ((V)(300D)), Lit(ref _sh[108], _ln[108], ((V)(0.9)), ((V)(0D)), ((V)(1D)))), "to", ref _mc461[86], ((V)(300D)), Lit(ref _sh[107], _ln[107], ((V)(0D))));
Call(bk_16, V.Undef, t_459);
return default;
}, 1, "k", true))).Put("boba", Lit(ref _sh[113], _ln[113], ((V)("cup")), Fn((V _arrowThis469, int _argc462, V t_468, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc470 = _mc;
InvokeC(Invoke(t_468, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[111], _ln[111], ((V)(0.6)), ((V)(0.4))), Lit(ref _sh[112], _ln[112], ((V)(0D)), ((V)(0D))), ((V)("s"))), "fx", ref _mc470[87], ((V)("bubble")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_468);
return default;
}, 1, "p", true))).Put("chefbun", Lit(ref _sh[121], _ln[121], ((V)("cake")), Arr(((V)("stir")), ((V)("season")), ((V)("shake")), ((V)("flip")), ((V)("sig")), ((V)("flip")), ((V)("taste")), ((V)("kiss"))), Fn((V _arrowThis478, int _argc471, V t_477, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc479 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_477, "to", ref _mc479[88], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-13D)))), Lit(ref _sh[115], _ln[115], ((V)(34D))))), "wait", ref _mc479[89], ((V)(300D))), "to", ref _mc479[90], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-14D)))), Lit(ref _sh[114], _ln[114], ((V)(60D)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc479[91], ((V)("heart")), ((V)("head"))), "wait", ref _mc479[92], ((V)(400D)));
Call(bk_16, V.Undef, t_477, ((V)(500D)));
return default;
}, 1, "p", true), Fn((V _arrowThis487, int _argc480, V t_486, V _a483, V _a484, V _a485, V[] _rest481) => {
MC[] _mc488 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_486, "to", ref _mc488[93], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)(8D)), ((V)((-16D)))), Lit(ref _sh[120], _ln[120], ((V)(70D)), ((V)(0.6)), ((V)(1D)))), ((V)("io"))), "osc", ((V)(800D)), ((V)(2D)), Lit(ref _sh[118], _ln[118], ((V)(6D))), Lit(ref _sh[119], _ln[119], ((V)((-2D)))), ((V)("s"))), "to", ref _mc488[94], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(7D)), ((V)((-14D)))), Lit(ref _sh[117], _ln[117], ((V)(38D)), ((V)(0.3))))), "to", ref _mc488[95], ((V)(200D)), Lit(ref _sh[116], _ln[116], ((V)(120D)), ((V)(4D)), ((V)((-6D))), ((V)(0D)), ((V)(0.8)), ((V)(1D))), ((V)("o"))), "fx", ref _mc488[96], ((V)("heart")), ((V)("head")), ((V)(2D))), "fx", ref _mc488[97], ((V)("spark")), ((V)("head")), ((V)(4D))), "wait", ref _mc488[98], ((V)(500D)));
Call(bk_16, V.Undef, t_486, ((V)(500D)));
return default;
}, 1, "k", true))).Put("pip", Lit(ref _sh[124], _ln[124], ((V)("fish")), Fn((V _arrowThis496, int _argc489, V t_495, V _a492, V _a493, V _a494, V[] _rest490) => {
Invoke(t_495, "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[122], _ln[122], ((V)(60D)), ((V)(60D))), Lit(ref _sh[123], _ln[123], ((V)(20D)), ((V)(20D))), ((V)("o")));
Call(bk_16, V.Undef, t_495);
return default;
}, 1, "p", true))).Put("jelli", Lit(ref _sh[128], _ln[128], ((V)("candy")), LAPS_20, Fn((V _arrowThis504, int _argc497, V t_503, V _a500, V _a501, V _a502, V[] _rest498) => {
MC[] _mc508 = _mc;
IC[] _ic507 = _ic;
{
double i_505 = 0;
i_505 = 0D;
while (true) {
if (!((i_505 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_503, "to", ref _mc508[99], ((V)(350D)), Lit(ref _sh[127], _ln[127], Add(GetC(GetC(t_503, "B", ref _ic507[54]), "sq", ref _ic507[55]), ((V)(0.1)))), ((V)("i"))), "to", ref _mc508[100], ((V)(450D)), Lit(ref _sh[126], _ln[126], ((V)((ToNum(GetC(GetC(t_503, "B", ref _ic507[50]), "sq", ref _ic507[51])) - 0.05))), Add(GetC(GetC(t_503, "B", ref _ic507[52]), "lift", ref _ic507[53]), ((V)(1.2)))), ((V)("o"))), "fx", ref _mc508[101], ((V)("bubble")), ((V)("body")), ((V)(2D))), "to", ref _mc508[102], ((V)(400D)), Lit(ref _sh[125], _ln[125], GetC(GetC(t_503, "B", ref _ic507[46]), "sq", ref _ic507[47]), GetC(GetC(t_503, "B", ref _ic507[48]), "lift", ref _ic507[49])), ((V)("s")));
i_505++;
}
}
Call(bk_16, V.Undef, t_503, ((V)(300D)));
return default;
}, 1, "p", true))).Put("finn", Lit(ref _sh[131], _ln[131], ((V)("fish")), LAPS_20, Fn((V _arrowThis516, int _argc509, V t_515, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc517 = _mc;
InvokeC(Invoke(t_515, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[129], _ln[129], ((V)(26D))), Lit(ref _sh[130], _ln[130], ((V)((-26D)))), ((V)("s"))), "fx", ref _mc517[103], ((V)("drop")), ((V)("tail")), ((V)(3D)));
Call(bk_16, V.Undef, t_515);
return default;
}, 1, "p", true))).Put("sealy", Lit(ref _sh[136], _ln[136], ((V)("fish")), LAPS_20, Fn((V _arrowThis525, int _argc518, V t_524, V _a521, V _a522, V _a523, V[] _rest519) => {
Invoke(Invoke(t_524, "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[134], _ln[134], ((V)(0.4))), Lit(ref _sh[135], _ln[135], ((V)(0.05))), ((V)("o"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[132], _ln[132], ((V)(2D)), ((V)((-2D))), ((V)(30D)), ((V)(30D))), Lit(ref _sh[133], _ln[133], ((V)(7D)), ((V)((-7D))), ((V)(14D)), ((V)(14D))), ((V)("o")));
Call(bk_16, V.Undef, t_524, ((V)(500D)));
return default;
}, 1, "p", true))).Put("puff", Lit(ref _sh[139], _ln[139], ((V)("berry")), Fn((V _arrowThis533, int _argc526, V t_532, V _a529, V _a530, V _a531, V[] _rest527) => {
MC[] _mc534 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_532, "to", ref _mc534[104], ((V)(700D)), Lit(ref _sh[138], _ln[138], ((V)(0.8)), ((V)(0.8))), ((V)("s"))), "wait", ref _mc534[105], ((V)(500D))), "to", ref _mc534[106], ((V)(500D)), Lit(ref _sh[137], _ln[137], ((V)(0D)), ((V)(0D)))), "fx", ref _mc534[107], ((V)("bubble")), ((V)("mouth")), ((V)(3D)));
Call(bk_16, V.Undef, t_532);
return default;
}, 1, "p", true))).Put("shelly", Lit(ref _sh[141], _ln[141], ((V)("leaf")), LAPS_20, Fn((V _arrowThis542, int _argc535, V t_541, V _a538, V _a539, V _a540, V[] _rest536) => {
return Call(sp_15, V.Undef, t_541, Lit(ref _sh[140], _ln[140], ((V)(1D)), ((V)(0.5)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true))).Put("octo", Lit(ref _sh[144], _ln[144], ((V)("fish")), Fn((V _arrowThis550, int _argc543, V t_549, V _a546, V _a547, V _a548, V[] _rest544) => {
return Call(sp_15, V.Undef, t_549, Lit(ref _sh[142], _ln[142], ((V)(1D)), ((V)(0.8)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true), Fn((V _arrowThis558, int _argc551, V t_557, V _a554, V _a555, V _a556, V[] _rest552) => {
MC[] _mc559 = _mc;
Call(sp_15, V.Undef, t_557, Lit(ref _sh[143], _ln[143], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)(1600D)), ((V)(1000D)));
InvokeC(InvokeC(t_557, "fx", ref _mc559[108], ((V)("steam")), ((V)("pawR"))), "fx", ref _mc559[109], ((V)("salt")), ((V)("pawL")), ((V)(3D)));
return default;
}, 1, "k", true))).Put("marina", Lit(ref _sh[150], _ln[150], ((V)("shell")), Lit(ref _sh[145], _ln[145], ((V)(0.5))), Fn((V _arrowThis567, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
MC[] _mc568 = _mc;
InvokeC(Invoke(InvokeC(t_566, "to", ref _mc568[110], ((V)(400D)), Lit(ref _sh[149], _ln[149], ((V)(0.8))), ((V)("o"))), "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[147], _ln[147], ((V)(0.6))), Lit(ref _sh[148], _ln[148], ((V)((-0.6)))), ((V)("s"))), "to", ref _mc568[111], ((V)(400D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_566);
return default;
}, 1, "p", true))).Put("pearl", Lit(ref _sh[152], _ln[152], ((V)("fish")), Fn((V _arrowThis576, int _argc569, V t_575, V _a572, V _a573, V _a574, V[] _rest570) => {
MC[] _mc577 = _mc;
Call(sp_15, V.Undef, t_575, Lit(ref _sh[151], _ln[151], ((V)(1D)), ((V)(0.6))), ((V)(1400D)), ((V)(900D)));
InvokeC(t_575, "fx", ref _mc577[112], ((V)("spark")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "p", true))).Put("pina", Lit(ref _sh[157], _ln[157], ((V)("cake")), Fn((V _arrowThis585, int _argc578, V t_584, V _a581, V _a582, V _a583, V[] _rest579) => {
MC[] _mc586 = _mc;
InvokeC(Invoke(InvokeC(t_584, "to", ref _mc586[113], ((V)(300D)), Lit(ref _sh[156], _ln[156], ((V)(0.8))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[154], _ln[154], ((V)(0.4))), Lit(ref _sh[155], _ln[155], ((V)(0D))), ((V)("s"))), "to", ref _mc586[114], ((V)(300D)), Lit(ref _sh[153], _ln[153], ((V)(0D))));
Call(bk_16, V.Undef, t_584);
return default;
}, 1, "p", true))).Put("avo", Lit(ref _sh[160], _ln[160], ((V)("cookie")), Fn((V _arrowThis594, int _argc587, V t_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc595[115], ((V)(300D)), Lit(ref _sh[159], _ln[159], ((V)(0.9)))), "wait", ref _mc595[116], ((V)(900D))), "to", ref _mc595[117], ((V)(300D)), Lit(ref _sh[158], _ln[158], ((V)(0D))));
Call(bk_16, V.Undef, t_593);
return default;
}, 1, "p", true))).Put("berri", Lit(ref _sh[163], _ln[163], ((V)("cake")), Fn((V _arrowThis603, int _argc596, V t_602, V _a599, V _a600, V _a601, V[] _rest597) => {
MC[] _mc604 = _mc;
InvokeC(InvokeC(t_602, "to", ref _mc604[118], ((V)(120D)), Lit(ref _sh[162], _ln[162], ((V)(1D))), ((V)("o"))), "to", ref _mc604[119], ((V)(800D)), Lit(ref _sh[161], _ln[161], ((V)(0D))));
Call(bk_16, V.Undef, t_602);
return default;
}, 1, "p", true))).Put("lemmy", Lit(ref _sh[170], _ln[170], ((V)("candy")), Fn((V _arrowThis612, int _argc605, V t_611, V _a608, V _a609, V _a610, V[] _rest606) => {
return Call(sp_15, V.Undef, t_611, Lit(ref _sh[164], _ln[164], ((V)(0.9)), ((V)(0.5))), ((V)(900D)), ((V)(700D)));
}, 1, "p", true), Fn((V _arrowThis620, int _argc613, V t_619, V _a616, V _a617, V _a618, V[] _rest614) => {
MC[] _mc621 = _mc;
InvokeC(Invoke(InvokeC(InvokeC(t_619, "to", ref _mc621[120], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Lit(ref _sh[169], _ln[169], ((V)(36D)))), ((V)("io"))), "to", ref _mc621[121], ((V)(160D)), Lit(ref _sh[168], _ln[168], ((V)(1D)), ((V)(0.4)), ((V)(0.3)), ((V)(0D))), ((V)("o"))), "osc", ((V)(600D)), ((V)(6D)), Lit(ref _sh[166], _ln[166], ((V)(0.5))), Lit(ref _sh[167], _ln[167], ((V)((-0.5)))), ((V)("l"))), "to", ref _mc621[122], ((V)(200D)), Lit(ref _sh[165], _ln[165], ((V)(0D)), ((V)(0.8)), ((V)(0D)), ((V)(0.4))), ((V)("o")));
Call(bk_16, V.Undef, t_619);
return default;
}, 1, "k", true))).Put("kiwi", Lit(ref _sh[172], _ln[172], ((V)("berry")), Fn((V _arrowThis629, int _argc622, V t_628, V _a625, V _a626, V _a627, V[] _rest623) => {
return Call(sp_15, V.Undef, t_628, Lit(ref _sh[171], _ln[171], ((V)(0.8)), ((V)(0.5))), ((V)(1200D)), ((V)(800D)));
}, 1, "p", true))).Put("melo", Lit(ref _sh[175], _ln[175], ((V)("cookie")), Fn((V _arrowThis637, int _argc630, V t_636, V _a633, V _a634, V _a635, V[] _rest631) => {
Invoke(t_636, "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[173], _ln[173], ((V)(1D))), Lit(ref _sh[174], _ln[174], ((V)(0D))), ((V)("o")));
Call(bk_16, V.Undef, t_636);
return default;
}, 1, "p", true))).Put("peachy", Lit(ref _sh[177], _ln[177], ((V)("honey")), Fn((V _arrowThis645, int _argc638, V t_644, V _a641, V _a642, V _a643, V[] _rest639) => {
return Call(sp_15, V.Undef, t_644, Lit(ref _sh[176], _ln[176], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true))).Put("pitaya", Lit(ref _sh[179], _ln[179], ((V)("berry")), Fn((V _arrowThis653, int _argc646, V t_652, V _a649, V _a650, V _a651, V[] _rest647) => {
return Call(sp_15, V.Undef, t_652, Lit(ref _sh[178], _ln[178], ((V)(1D)), ((V)(0.6)), ((V)(0.5))), ((V)(1200D)), ((V)(800D)));
}, 1, "p", true))).Put("tutti", Lit(ref _sh[181], _ln[181], ((V)("cherry")), Fn((V _arrowThis661, int _argc654, V t_660, V _a657, V _a658, V _a659, V[] _rest655) => {
MC[] _mc662 = _mc;
Call(sp_15, V.Undef, t_660, Lit(ref _sh[180], _ln[180], ((V)(0.8))), ((V)(1200D)), ((V)(800D)));
InvokeC(t_660, "fx", ref _mc662[123], ((V)("dust")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "p", true))).Put("kiko", Lit(ref _sh[182], _ln[182], ((V)("nut")), Fn((V _arrowThis670, int _argc663, V t_669, V _a666, V _a667, V _a668, V[] _rest664) => {
MC[] _mc671 = _mc;
InvokeC(Call(ears_17, V.Undef, t_669, ((V)(2D))), "fx", ref _mc671[124], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_669);
return default;
}, 1, "p", true))).Put("teddy", Lit(ref _sh[184], _ln[184], ((V)("honey")), Fn((V _arrowThis679, int _argc672, V t_678, V _a675, V _a676, V _a677, V[] _rest673) => {
return Call(sp_15, V.Undef, t_678, Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(14D)), ((V)((-4D)))), Lit(ref _sh[183], _ln[183], ((V)(26D)), ((V)(26D)), ((V)(1D)), ((V)(0.5)))), ((V)(1300D)), ((V)(900D)));
}, 1, "p", true), lick_18)).Put("hoot", Lit(ref _sh[188], _ln[188], ((V)("nut")), LAPS_20, Fn((V _arrowThis687, int _argc680, V t_686, V _a683, V _a684, V _a685, V[] _rest681) => {
MC[] _mc688 = _mc;
Invoke(InvokeC(t_686, "to", ref _mc688[125], ((V)(300D)), Lit(ref _sh[187], _ln[187], ((V)(1D)), ((V)(70D)), ((V)(70D))), ((V)("o"))), "osc", ((V)(800D)), ((V)(6D)), Lit(ref _sh[185], _ln[185], ((V)(80D)), ((V)(80D))), Lit(ref _sh[186], _ln[186], ((V)(40D)), ((V)(40D))), ((V)("l")));
Call(bk_16, V.Undef, t_686);
return default;
}, 1, "p", true))).Put("leo", Lit(ref _sh[192], _ln[192], ((V)("cookie")), Lit(ref _sh[189], _ln[189], ((V)(0.4))), Fn((V _arrowThis696, int _argc689, V t_695, V _a692, V _a693, V _a694, V[] _rest690) => {
MC[] _mc697 = _mc;
InvokeC(InvokeC(InvokeC(t_695, "to", ref _mc697[126], ((V)(400D)), Lit(ref _sh[191], _ln[191], ((V)(0.8)), ((V)(0.5))), ((V)("o"))), "wait", ref _mc697[127], ((V)(500D))), "to", ref _mc697[128], ((V)(500D)), Lit(ref _sh[190], _ln[190], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_695);
return default;
}, 1, "p", true))).Put("panko", Lit(ref _sh[195], _ln[195], ((V)("bamboo")), Fn((V _arrowThis705, int _argc698, V t_704, V _a701, V _a702, V _a703, V[] _rest699) => {
Invoke(t_704, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[193], _ln[193], ((V)(5D)), ((V)(1D))), Lit(ref _sh[194], _ln[194], ((V)((-5D))), ((V)((-1D)))), ((V)("s")));
Call(bk_16, V.Undef, t_704);
return default;
}, 1, "p", true), nib_19)).Put("acorn", Lit(ref _sh[198], _ln[198], ((V)("acorn")), Lit(ref _sh[196], _ln[196], ((V)(0.4))), Fn((V _arrowThis713, int _argc706, V t_712, V _a709, V _a710, V _a711, V[] _rest707) => {
return Call(sp_15, V.Undef, t_712, Lit(ref _sh[197], _ln[197], ((V)(1D)), ((V)(0.6))), ((V)(1300D)), ((V)(900D)));
}, 1, "p", true), nib_19)).Put("fawn", Lit(ref _sh[200], _ln[200], ((V)("apple")), Lit(ref _sh[199], _ln[199], ((V)(20D))), Fn((V _arrowThis721, int _argc714, V t_720, V _a717, V _a718, V _a719, V[] _rest715) => {
Call(ears_17, V.Undef, t_720, ((V)(3D)));
Call(bk_16, V.Undef, t_720);
return default;
}, 1, "p", true))).Put("moss", Lit(ref _sh[203], _ln[203], ((V)("berry")), Fn((V _arrowThis729, int _argc722, V t_728, V _a725, V _a726, V _a727, V[] _rest723) => {
Invoke(t_728, "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[201], _ln[201], ((V)(0.9))), Lit(ref _sh[202], _ln[202], ((V)(0D))), ((V)("o")));
Call(bk_16, V.Undef, t_728);
return default;
}, 1, "p", true))).Put("sprout", Lit(ref _sh[205], _ln[205], ((V)("drop")), Fn((V _arrowThis737, int _argc730, V t_736, V _a733, V _a734, V _a735, V[] _rest731) => {
return Call(sp_15, V.Undef, t_736, Lit(ref _sh[204], _ln[204], ((V)(1D)), ((V)(0.6))), ((V)(1600D)), ((V)(1200D)));
}, 1, "p", true))).Put("hana", Lit(ref _sh[210], _ln[210], ((V)("carrot")), Fn((V _arrowThis745, int _argc738, V t_744, V _a741, V _a742, V _a743, V[] _rest739) => {
MC[] _mc746 = _mc;
InvokeC(Invoke(InvokeC(t_744, "to", ref _mc746[129], ((V)(400D)), Lit(ref _sh[209], _ln[209], ((V)(0.9)), ((V)(0.9)))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[207], _ln[207], ((V)(1D))), Lit(ref _sh[208], _ln[208], ((V)((-1D)))), ((V)("s"))), "to", ref _mc746[130], ((V)(400D)), Lit(ref _sh[206], _ln[206], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_744);
return default;
}, 1, "p", true))).Put("boo", Lit(ref _sh[212], _ln[212], ((V)("candy")), Fn((V _arrowThis754, int _argc747, V t_753, V _a750, V _a751, V _a752, V[] _rest748) => {
return Call(sp_15, V.Undef, t_753, Lit(ref _sh[211], _ln[211], ((V)(0.5)), ((V)(0.6))), ((V)(1500D)), ((V)(900D)));
}, 1, "p", true))).Put("pixie", Lit(ref _sh[214], _ln[214], ((V)("honey")), Fn((V _arrowThis762, int _argc755, V t_761, V _a758, V _a759, V _a760, V[] _rest756) => {
MC[] _mc763 = _mc;
Call(sp_15, V.Undef, t_761, Lit(ref _sh[213], _ln[213], ((V)(1D)), ((V)(0.5))), ((V)(1200D)), ((V)(800D)));
InvokeC(t_761, "fx", ref _mc763[131], ((V)("dust")), ((V)("body")), ((V)(4D)));
return default;
}, 1, "p", true))).Put("floof", Lit(ref _sh[219], _ln[219], ((V)("berry")), Fn((V _arrowThis771, int _argc764, V t_770, V _a767, V _a768, V _a769, V[] _rest765) => {
MC[] _mc772 = _mc;
InvokeC(Invoke(InvokeC(t_770, "to", ref _mc772[132], ((V)(200D)), Lit(ref _sh[218], _ln[218], ((V)(0.9))), ((V)("o"))), "osc", ((V)(700D)), ((V)(6D)), Lit(ref _sh[216], _ln[216], ((V)(0.6))), Lit(ref _sh[217], _ln[217], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc772[133], ((V)(400D)), Lit(ref _sh[215], _ln[215], ((V)(0D))));
Call(bk_16, V.Undef, t_770);
return default;
}, 1, "p", true))).Put("unibun", Lit(ref _sh[220], _ln[220], ((V)("carrot")), Fn((V _arrowThis780, int _argc773, V t_779, V _a776, V _a777, V _a778, V[] _rest774) => {
MC[] _mc781 = _mc;
InvokeC(t_779, "fx", ref _mc781[134], ((V)("spark")), ((V)("head")), ((V)(5D)));
Call(ears_17, V.Undef, t_779, ((V)(2D)));
Call(bk_16, V.Undef, t_779);
return default;
}, 1, "p", true))).Put("gumdrop", Lit(ref _sh[222], _ln[222], ((V)("candy")), Fn((V _arrowThis789, int _argc782, V t_788, V _a785, V _a786, V _a787, V[] _rest783) => {
return Call(sp_15, V.Undef, t_788, Lit(ref _sh[221], _ln[221], ((V)(1D)), ((V)(1D))), ((V)(1200D)), ((V)(900D)));
}, 1, "p", true))).Put("ember", Lit(ref _sh[227], _ln[227], ((V)("berry")), Fn((V _arrowThis797, int _argc790, V t_796, V _a793, V _a794, V _a795, V[] _rest791) => {
MC[] _mc798 = _mc;
InvokeC(InvokeC(InvokeC(t_796, "to", ref _mc798[135], ((V)(300D)), Lit(ref _sh[224], _ln[224], ((V)(1D)), ((V)(0.4)), ((V)(1D))), ((V)("o"))), "wait", ref _mc798[136], ((V)(700D))), "to", ref _mc798[137], ((V)(400D)), Lit(ref _sh[223], _ln[223], ((V)(0D))));
Call(bk_16, V.Undef, t_796);
return default;
}, 1, "p", true), Fn((V _arrowThis806, int _argc799, V t_805, V _a802, V _a803, V _a804, V[] _rest800) => {
MC[] _mc807 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_805, "to", ref _mc807[138], ((V)(300D)), Lit(ref _sh[226], _ln[226], ((V)(1D)), ((V)(0.6)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc807[139], ((V)("spark")), ((V)("pawR")), ((V)(4D))), "fx", ref _mc807[140], ((V)("steam")), ((V)("pawR"))), "wait", ref _mc807[141], ((V)(600D))), "to", ref _mc807[142], ((V)(400D)), Lit(ref _sh[225], _ln[225], ((V)(0D)), ((V)(0.6)), ((V)(1D))));
Call(bk_16, V.Undef, t_805);
return default;
}, 1, "k", true))).Put("drako", Lit(ref _sh[233], _ln[233], ((V)("apple")), Lit(ref _sh[228], _ln[228], ((V)(0.5))), Fn((V _arrowThis815, int _argc808, V t_814, V _a811, V _a812, V _a813, V[] _rest809) => {
MC[] _mc816 = _mc;
InvokeC(InvokeC(InvokeC(Invoke(t_814, "osc", ((V)(1400D)), ((V)(2D)), Lit(ref _sh[231], _ln[231], ((V)(0.7))), Lit(ref _sh[232], _ln[232], ((V)((-0.7)))), ((V)("s"))), "to", ref _mc816[143], ((V)(300D)), Lit(ref _sh[230], _ln[230], ((V)(0.6)))), "to", ref _mc816[144], ((V)(200D)), Lit(ref _sh[229], _ln[229], ((V)(0D)))), "fx", ref _mc816[145], ((V)("steam")), ((V)("head")));
Call(bk_16, V.Undef, t_814);
return default;
}, 1, "p", true))).Put("jinni", Lit(ref _sh[235], _ln[235], ((V)("cup")), Fn((V _arrowThis824, int _argc817, V t_823, V _a820, V _a821, V _a822, V[] _rest818) => {
MC[] _mc825 = _mc;
Call(sp_15, V.Undef, t_823, Lit(ref _sh[234], _ln[234], ((V)(0.8)), ((V)(0.6))), ((V)(1400D)), ((V)(900D)));
InvokeC(t_823, "fx", ref _mc825[146], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "p", true))).Put("cuppy", Lit(ref _sh[238], _ln[238], ((V)("cherry")), Fn((V _arrowThis833, int _argc826, V t_832, V _a829, V _a830, V _a831, V[] _rest827) => {
MC[] _mc835 = _mc;
IC[] _ic834 = _ic;
Invoke(InvokeC(t_832, "fx", ref _mc835[147], ((V)("sprinkle")), ((V)("head"))), "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[236], _ln[236], Add(GetC(GetC(t_832, "B", ref _ic834[56]), "sq", ref _ic834[57]), ((V)(0.05)))), Lit(ref _sh[237], _ln[237], GetC(GetC(t_832, "B", ref _ic834[58]), "sq", ref _ic834[59])), ((V)("o")));
Call(bk_16, V.Undef, t_832);
return default;
}, 1, "p", true))).Put("chip", Lit(ref _sh[241], _ln[241], ((V)("cup")), Fn((V _arrowThis843, int _argc836, V t_842, V _a839, V _a840, V _a841, V[] _rest837) => {
MC[] _mc844 = _mc;
InvokeC(Invoke(t_842, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[239], _ln[239], ((V)(0.5))), Lit(ref _sh[240], _ln[240], ((V)((-0.5)))), ((V)("l"))), "fx", ref _mc844[148], ((V)("crumb")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_842, ((V)(300D)));
return default;
}, 1, "p", true))).Put("twisty", Lit(ref _sh[244], _ln[244], ((V)("cheese")), Fn((V _arrowThis852, int _argc845, V t_851, V _a848, V _a849, V _a850, V[] _rest846) => {
MC[] _mc853 = _mc;
InvokeC(Invoke(t_851, "osc", ((V)(1800D)), ((V)(2D)), Lit(ref _sh[242], _ln[242], ((V)(5D))), Lit(ref _sh[243], _ln[243], ((V)((-5D)))), ((V)("s"))), "fx", ref _mc853[149], ((V)("salt")), ((V)("head")));
Call(bk_16, V.Undef, t_851);
return default;
}, 1, "p", true))).Put("crois", Lit(ref _sh[246], _ln[246], ((V)("cup")), Fn((V _arrowThis861, int _argc854, V t_860, V _a857, V _a858, V _a859, V[] _rest855) => {
return Call(sp_15, V.Undef, t_860, Lit(ref _sh[245], _ln[245], ((V)(1.2)), ((V)(3D)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "p", true))).Put("maca", Lit(ref _sh[251], _ln[251], ((V)("berry")), Fn((V _arrowThis869, int _argc862, V t_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc871 = _mc;
IC[] _ic870 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_868, "to", ref _mc871[150], ((V)(100D)), Lit(ref _sh[250], _ln[250], Add(GetC(GetC(t_868, "B", ref _ic870[66]), "sq", ref _ic870[67]), ((V)(0.1)))), ((V)("o"))), "to", ref _mc871[151], ((V)(200D)), Lit(ref _sh[249], _ln[249], GetC(GetC(t_868, "B", ref _ic870[64]), "sq", ref _ic870[65]))), "wait", ref _mc871[152], ((V)(250D))), "to", ref _mc871[153], ((V)(100D)), Lit(ref _sh[248], _ln[248], Add(GetC(GetC(t_868, "B", ref _ic870[62]), "sq", ref _ic870[63]), ((V)(0.08)))), ((V)("o"))), "to", ref _mc871[154], ((V)(200D)), Lit(ref _sh[247], _ln[247], GetC(GetC(t_868, "B", ref _ic870[60]), "sq", ref _ic870[61])));
Call(bk_16, V.Undef, t_868, ((V)(300D)));
return default;
}, 1, "p", true))).Put("puddi", Lit(ref _sh[254], _ln[254], ((V)("cherry")), Fn((V _arrowThis879, int _argc872, V t_878, V _a875, V _a876, V _a877, V[] _rest873) => {
IC[] _ic880 = _ic;
Invoke(t_878, "osc", ((V)(1400D)), ((V)(6D)), Lit(ref _sh[252], _ln[252], Add(GetC(GetC(t_878, "B", ref _ic880[68]), "sq", ref _ic880[69]), ((V)(0.06))), ((V)(0.3))), Lit(ref _sh[253], _ln[253], ((V)((ToNum(GetC(GetC(t_878, "B", ref _ic880[70]), "sq", ref _ic880[71])) - 0.02))), ((V)((-0.3)))), ((V)("l")));
Call(bk_16, V.Undef, t_878);
return default;
}, 1, "p", true))).Put("mochi", Lit(ref _sh[256], _ln[256], ((V)("berry")), Fn((V _arrowThis888, int _argc881, V t_887, V _a884, V _a885, V _a886, V[] _rest882) => {
IC[] _ic889 = _ic;
return Call(sp_15, V.Undef, t_887, Lit(ref _sh[255], _ln[255], Add(GetC(GetC(t_887, "B", ref _ic889[72]), "sq", ref _ic889[73]), ((V)(0.16))), ((V)(1D)), ((V)(0.6))), ((V)(1400D)), ((V)(1000D)));
}, 1, "p", true))).Put("cakey", Lit(ref _sh[260], _ln[260], ((V)("cup")), Fn((V _arrowThis897, int _argc890, V t_896, V _a893, V _a894, V _a895, V[] _rest891) => {
MC[] _mc898 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_896, "to", ref _mc898[155], ((V)(400D)), Lit(ref _sh[259], _ln[259], ((V)(0.7)))), "to", ref _mc898[156], ((V)(500D)), Lit(ref _sh[258], _ln[258], ((V)(0D)), ((V)(0.2)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc898[157], ((V)("gust")), ((V)("head"))), "to", ref _mc898[158], ((V)(300D)), Lit(ref _sh[257], _ln[257], ((V)(0D)), ((V)(1D))));
Call(bk_16, V.Undef, t_896);
return default;
}, 1, "p", true))).Put("sugarplum", Lit(ref _sh[264], _ln[264], ((V)("cake")), Fn((V _arrowThis906, int _argc899, V t_905, V _a902, V _a903, V _a904, V[] _rest900) => {
MC[] _mc907 = _mc;
InvokeC(Invoke(InvokeC(t_905, "to", ref _mc907[159], ((V)(400D)), Lit(ref _sh[263], _ln[263], ((V)(70D)), ((V)((-2D))), ((V)(0.9))), ((V)("o"))), "osc", ((V)(1300D)), ((V)(3D)), Lit(ref _sh[261], _ln[261], ((V)((-3D)))), Lit(ref _sh[262], _ln[262], ((V)(3D))), ((V)("s"))), "fx", ref _mc907[160], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_905, ((V)(500D)));
return default;
}, 1, "p", true))).Put("gourdy", Lit(ref _sh[267], _ln[267], ((V)("candy")), Fn((V _arrowThis915, int _argc908, V t_914, V _a911, V _a912, V _a913, V[] _rest909) => {
Invoke(t_914, "osc", ((V)(2000D)), ((V)(2D)), Lit(ref _sh[265], _ln[265], ((V)(6D)), ((V)(1D))), Lit(ref _sh[266], _ln[266], ((V)((-6D))), ((V)((-1D)))), ((V)("s")));
Call(bk_16, V.Undef, t_914);
return default;
}, 1, "p", true))).Put("batty", Lit(ref _sh[269], _ln[269], ((V)("berry")), LAPS_20, Fn((V _arrowThis923, int _argc916, V t_922, V _a919, V _a920, V _a921, V[] _rest917) => {
return Call(sp_15, V.Undef, t_922, Lit(ref _sh[268], _ln[268], ((V)(80D)), ((V)(80D)), ((V)(12D)), ((V)((-12D)))), ((V)(1000D)), ((V)(900D)));
}, 1, "p", true))).Put("kernel", Lit(ref _sh[272], _ln[272], ((V)("candy")), Fn((V _arrowThis931, int _argc924, V t_930, V _a927, V _a928, V _a929, V[] _rest925) => {
MC[] _mc933 = _mc;
IC[] _ic932 = _ic;
InvokeC(InvokeC(InvokeC(t_930, "to", ref _mc933[161], ((V)(120D)), Lit(ref _sh[271], _ln[271], Add(GetC(GetC(t_930, "B", ref _ic932[78]), "lift", ref _ic932[79]), ((V)(3D))), ((V)((ToNum(GetC(GetC(t_930, "B", ref _ic932[80]), "sq", ref _ic932[81])) - 0.06)))), ((V)("o"))), "to", ref _mc933[162], ((V)(240D)), Lit(ref _sh[270], _ln[270], GetC(GetC(t_930, "B", ref _ic932[74]), "lift", ref _ic932[75]), Add(GetC(GetC(t_930, "B", ref _ic932[76]), "sq", ref _ic932[77]), ((V)(0.04)))), ((V)("i"))), "fx", ref _mc933[163], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_930);
return default;
}, 1, "p", true))).Put("hexie", Lit(ref _sh[274], _ln[274], ((V)("fish")), Fn((V _arrowThis941, int _argc934, V t_940, V _a937, V _a938, V _a939, V[] _rest935) => {
MC[] _mc942 = _mc;
Call(sp_15, V.Undef, t_940, Lit(ref _sh[273], _ln[273], ((V)(0.7))), ((V)(1200D)), ((V)(900D)));
InvokeC(t_940, "fx", ref _mc942[164], ((V)("spark")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "p", true))).Put("mumbles", Lit(ref _sh[276], _ln[276], ((V)("candy")), Fn((V _arrowThis950, int _argc943, V t_949, V _a946, V _a947, V _a948, V[] _rest944) => {
MC[] _mc951 = _mc;
InvokeC(InvokeC(t_949, "to", ref _mc951[165], ((V)(800D)), Lit(ref _sh[275], _ln[275], ((V)(88D)), ((V)(88D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc951[166], ((V)(700D)));
Call(bk_16, V.Undef, t_949, ((V)(700D)));
return default;
}, 1, "p", true))).Put("hocus", Lit(ref _sh[277], _ln[277], ((V)("candy")), Fn((V _arrowThis959, int _argc952, V t_958, V _a955, V _a956, V _a957, V[] _rest953) => {
MC[] _mc960 = _mc;
InvokeC(InvokeC(InvokeC(t_958, "fx", ref _mc960[167], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc960[168], ((V)(700D))), "fx", ref _mc960[169], ((V)("spark")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_958, ((V)(300D)));
return default;
}, 1, "p", true))).Put("countsquishula", Lit(ref _sh[279], _ln[279], ((V)("cherry")), Fn((V _arrowThis968, int _argc961, V t_967, V _a964, V _a965, V _a966, V[] _rest962) => {
MC[] _mc969 = _mc;
InvokeC(InvokeC(InvokeC(t_967, "to", ref _mc969[170], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[278], _ln[278], ((V)(60D)), ((V)(0.4)), ((V)(0.6))))), "wait", ref _mc969[171], ((V)(800D))), "fx", ref _mc969[172], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_967, ((V)(500D)));
return default;
}, 1, "p", true))).V;
InvokeC(Object_keys(PROF_14), "forEach", ref _mc104[173], Fn((V _arrowThis977, int _argc970, V k_976, V _a973, V _a974, V _a975, V[] _rest971) => {
IC[] _ic980 = _ic;
V X_978 = default;
X_978 = (GetK(C_22, k_976) is var _t979 && Truthy(_t979) ? _t979 : NewObj(0).V);
if (Truthy((GetK(RND_21, k_976) is var _t981 && !Truthy(_t981) ? _t981 : (!(Truthy(GetC(X_978, "sp", ref _ic980[82]))) ? V.True : V.False)))) {
SetC(X_978, "sp", Lit(ref _sh[280], _ln[280], ((V)(42D)), ((V)(42D)), ((V)((-7D))), ((V)((-7D))), ((V)(1D)), ((V)((-1D)))), ref _ic980[83]);
}
Call(playBuild_10, V.Undef, k_976, X_978);
return default;
}, 1, "", true));
return default;
}, 1, "", false));
        }
    }
}
