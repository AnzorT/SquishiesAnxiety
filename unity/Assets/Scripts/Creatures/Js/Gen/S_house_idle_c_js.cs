// house-idle-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_idle_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(6);
_mc = NewMC(296);
_sh = new Shape[338];
_ln = new string[][] {
new string[] { "pitch", "lean", "armL", "armR", "sq", "lift", "wag", "open" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "pitch", "lean", "armL", "armR", "sq", "lift", "wag", "curl", "close" },
new string[] { "wag", "lift", "tilt" },
new string[] { "wag", "lift", "tilt" },
new string[] { "hap", "smile", "open", "tongue" },
new string[] { "hap", "smile", "open", "tongue", "wag" },
new string[] { "spin" },
new string[] { "spin", "lift", "wag" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "lift", "sqz", "htilt", "wag" },
new string[] { "curl", "sq", "wide" },
new string[] { "curl", "sq", "close", "armL", "armR" },
new string[] { "puff", "hap", "smile" },
new string[] { "open", "htilt" },
new string[] { "open", "htilt" },
new string[] { "armL", "armR", "puff" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "close" },
new string[] { "lift", "sq", "lx" },
new string[] { "mw" },
new string[] { "mw" },
new string[] { "lift", "sq", "ly", "lx", "armL", "armR" },
new string[] { "tilt", "wag", "sqz", "hap" },
new string[] { "tilt", "wag", "lift" },
new string[] { "tilt", "wag", "lift" },
new string[] { "hap", "smile", "sqz" },
new string[] { "open", "hap" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "pitch", "ly", "hap" },
new string[] { "mw", "earL", "earR" },
new string[] { "mw", "earL", "earR" },
new string[] { "pitch", "ly" },
new string[] { "sq", "earL", "earR", "htilt" },
new string[] { "footR", "sq" },
new string[] { "footR" },
new string[] { "footR", "sq" },
new string[] { "footR", "sq" },
new string[] { "htilt", "close", "smile", "pitch", "lean", "wag" },
new string[] { "hRy" },
new string[] { "hRy" },
new string[] { "armR", "close" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "lean", "tilt", "htilt" },
new string[] { "lean", "tilt", "htilt" },
new string[] { "close", "smile", "hap" },
new string[] { "puff", "sq", "frown" },
new string[] { "puff", "sq", "frown", "hap", "smile" },
new string[] { "sqz", "open", "blush" },
new string[] { "pitch", "open", "sq" },
new string[] { "pitch", "open", "sqz", "close", "sq" },
new string[] { "pitch", "open", "close", "sq" },
new string[] { "hRx", "htilt" },
new string[] { "hRx", "htilt" },
new string[] { "armR", "hap", "smile", "ly" },
new string[] { "turn", "x" },
new string[] { "turn", "x" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "mw" },
new string[] { "open", "mw", "hap", "smile" },
new string[] { "wide", "hap", "smile" },
new string[] { "zap", "wide", "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "wide", "x" },
new string[] { "footL", "footR" },
new string[] { "footL", "footR" },
new string[] { "hap", "smile" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lean", "open", "puff" },
new string[] { "open", "puff", "lean" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "spout" },
new string[] { "spout", "hap" },
new string[] { "glow", "close", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sq", "lift", "close", "wide" },
new string[] { "sq", "lift", "close", "smile" },
new string[] { "blush", "close", "smile" },
new string[] { "sq", "lift", "hap", "smile" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt" },
new string[] { "hap", "smile" },
new string[] { "fw", "hap", "smile" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sq" },
new string[] { "split", "shuf" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "split", "hap", "smile" },
new string[] { "melt", "close", "smile" },
new string[] { "sq", "hap", "smile" },
new string[] { "sq" },
new string[] { "sq", "wide" },
new string[] { "chb", "hap" },
new string[] { "chb", "hap" },
new string[] { "tongue", "open", "hap", "smile" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "pitch", "tongue", "open", "close" },
new string[] { "sqz", "hap", "smile", "mw", "puff" },
new string[] { "x", "sq" },
new string[] { "x", "sq" },
new string[] { "sqz", "open", "mw", "puff" },
new string[] { "armR", "open", "hap" },
new string[] { "armR", "close", "smile" },
new string[] { "tilt", "x", "footL", "footR" },
new string[] { "tilt", "x", "footL", "footR" },
new string[] { "hap", "smile" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "open" },
new string[] { "open" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "hLx", "hRx", "open" },
new string[] { "hLx", "hRx", "open" },
new string[] { "armL", "armR", "hap", "smile" },
new string[] { "tilt", "hap", "smile", "close" },
new string[] { "blo", "puff", "wide" },
new string[] { "blo", "puff", "wide" },
new string[] { "puff", "open", "mw" },
new string[] { "puff", "mw" },
new string[] { "open", "mw", "hap" },
new string[] { "lx", "turn", "nk", "ly" },
new string[] { "lx", "turn" },
new string[] { "lx", "turn" },
new string[] { "nk", "ly" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "ow", "hap", "smile" },
new string[] { "ocl", "close" },
new string[] { "lift", "osp", "sq" },
new string[] { "ojt", "lift", "sq", "osp" },
new string[] { "ojt", "sq" },
new string[] { "tlf", "tsw" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "tlf", "tsw" },
new string[] { "htilt", "lean", "close", "smile" },
new string[] { "skip" },
new string[] { "glow", "wide", "hap", "hsw" },
new string[] { "fflap", "hap", "smile" },
new string[] { "crw" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "crw", "hap" },
new string[] { "x", "tilt", "armL", "armR" },
new string[] { "x", "tilt", "armL", "armR" },
new string[] { "hap", "smile", "close" },
new string[] { "crs", "hap" },
new string[] { "prw", "pp", "wide" },
new string[] { "prw", "pp", "wide" },
new string[] { "lfl", "hap", "smile" },
new string[] { "stw" },
new string[] { "stw", "hap" },
new string[] { "lsp", "hap", "smile" },
new string[] { "sqz", "mw", "open", "frown", "wide" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sqz", "mw", "open", "frown" },
new string[] { "lfl", "hap" },
new string[] { "fzz", "sqz", "hap" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz", "sqz" },
new string[] { "pitch", "lean", "ly" },
new string[] { "pitch", "lean", "ly" },
new string[] { "pitch", "footL", "footR" },
new string[] { "pitch", "footL", "footR" },
new string[] { "open", "pitch", "hap", "smile" },
new string[] { "puff", "open", "pitch" },
new string[] { "puff", "open" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "tilt", "htilt" },
new string[] { "tilt", "htilt" },
new string[] { "armL", "armR", "blush", "close", "smile" },
new string[] { "lsp", "hap" },
new string[] { "wfl", "wsp", "hap", "smile" },
new string[] { "brf", "crw", "open", "wide", "pitch", "armL", "armR", "hRx", "hLx", "hap", "smile" },
new string[] { "brf", "crw", "open", "wide", "pitch", "armL", "armR", "hRx", "hLx" },
new string[] { "sq", "pitch" },
new string[] { "fR", "ly" },
new string[] { "fR", "ly" },
new string[] { "fL", "ly" },
new string[] { "fL", "ly", "hap" },
new string[] { "wfl", "hap", "lift" },
new string[] { "htilt", "lean", "close", "smile" },
new string[] { "htilt", "lean" },
new string[] { "lean", "tilt" },
new string[] { "lean", "tilt" },
new string[] { "armL", "armR", "close", "smile", "hap", "blush" },
new string[] { "hLy", "hRy" },
new string[] { "hLy", "hRy" },
new string[] { "armL", "armR", "hap", "smile", "open" },
new string[] { "tongue", "hap", "smile" },
new string[] { "tongue", "hRy" },
new string[] { "tongue", "hRy" },
new string[] { "armR", "close", "tongue" },
new string[] { "turn", "lx", "tfl" },
new string[] { "turn", "lx" },
new string[] { "turn", "lx", "tfl" },
new string[] { "wfl", "fzz" },
new string[] { "x", "sq" },
new string[] { "x", "sq" },
new string[] { "wfl", "fzz" },
new string[] { "skip" },
new string[] { "msh", "mfl" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "msh", "mfl" },
new string[] { "open", "wide", "mfl", "pitch", "armL", "armR" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "armR" },
new string[] { "hap", "smile" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "tfl", "tsw" },
new string[] { "tfl", "tsw" },
new string[] { "open" },
new string[] { "open" },
new string[] { "armL", "armR" },
new string[] { "ctp", "hap", "smile", "htilt" },
new string[] { "footL", "footR", "lift", "pitch" },
new string[] { "footL", "footR", "lift", "pitch" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "csp", "hap", "smile" },
new string[] { "blm", "hap", "smile" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "lfl", "hap" },
new string[] { "flR" },
new string[] { "flL", "flR" },
new string[] { "flL" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "sq" },
new string[] { "footR", "sq" },
new string[] { "footR" },
new string[] { "footR", "sq" },
new string[] { "footR", "sq" },
new string[] { "gho" },
new string[] { "armL", "armR", "blush", "gho" },
new string[] { "flr", "hap" },
new string[] { "wide", "open", "hap", "smile", "sqz" },
new string[] { "gho", "armL", "armR", "wide", "open", "lift", "sq" },
new string[] { "gho" },
new string[] { "skip" },
new string[] { "wfl", "wsp", "hap", "lift" },
new string[] { "fzz", "sqz", "hap" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz", "sqz" },
new string[] { "open", "wide", "armL", "armR", "pitch", "fzz" },
new string[] { "pitch", "close", "hap", "smile" },
new string[] { "pitch", "close" },
new string[] { "footL", "footR", "lift", "pitch" },
new string[] { "footL", "footR", "lift", "pitch" },
new string[] { "jig", "hap", "smile" },
new string[] { "cfl", "hap", "wide" },
new string[] { "armL", "armR", "wfl" },
new string[] { "armL", "armR", "wfl" },
new string[] { "hap" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "open", "blush", "smile" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "wfl", "wsp", "armL", "armR", "hap" },
new string[] { "glo", "gwh", "hap", "smile" },
new string[] { "armL", "armR", "close" },
new string[] { "hap", "smile" },
new string[] { "gin" },
new string[] { "gin" },
new string[] { "skip" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "hap", "smile" },
new string[] { "x" },
new string[] { "x" },
new string[] { "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "hap", "smile" },
new string[] { "lean", "tilt", "close" },
new string[] { "lean", "tilt", "close" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "hap" },
new string[] { "sq" },
new string[] { "hap", "smile" },
new string[] { "sq", "x" },
new string[] { "sq", "x" },
new string[] { "sq" },
new string[] { "sq", "lift", "armL", "armR", "close", "open" },
new string[] { "sq", "lift", "armL", "armR", "close", "open" },
new string[] { "open", "mw", "pitch", "hap", "smile" },
new string[] { "puff", "open", "mw", "pitch" },
new string[] { "puff", "pitch" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "smile", "close", "htilt" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "armL", "armR", "close", "smile" },
new string[] { "sq", "hap", "smile", "sqz" },
new string[] { "lift", "sq", "armL", "armR", "wide", "open" },
new string[] { "sq", "lift", "wide", "open", "armL", "armR" },
new string[] { "sq", "wide" },
new string[] { "x", "footL", "footR" },
new string[] { "x", "footL", "footR" },
new string[] { "winkR", "smile" },
new string[] { "armR", "htilt" },
new string[] { "lean" },
new string[] { "lean" },
new string[] { "armL", "armR", "hLy", "hRy", "close", "open" },
new string[] { "armR", "ly", "close" },
new string[] { "smile", "open", "winkL" },
new string[] { "armL", "lean", "htilt" },
new string[] { "sq", "open" },
new string[] { "sq", "open" },
new string[] { "armL", "armR", "hap", "smile", "open", "pitch" }
};
PushC(SetC(G("window"), "HouseIdleC", (GetC(G("window"), "HouseIdleC", ref _ic[4]) is var _t1243 && Truthy(_t1243) ? _t1243 : Arr()), ref _ic[5]), ref _mc[295], Fn((V _self1, int _argc2, V W_8, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic16 = _ic;
V hand_9 = default;
V both_10 = default;
V o_11 = default;
V sp_12 = default;
V d_13 = default;
V fxs_14 = default;
if (_self1.IsNullish) _self1 = GlobalV;
{ V _t15 = GetC(GetC(GV("window", ref _ic16[0]), "RiveRig", ref _ic16[1]), "HOUSE", ref _ic16[2]);
if (_t15.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t15));
{ V _t17 = Get(_t15, "hand");
hand_9 = _t17; }
{ V _t18 = Get(_t15, "both");
both_10 = _t18; }
{ V _t19 = Get(_t15, "o");
o_11 = _t19; } }
sp_12 = GetC(W_8, "sp", ref _ic16[3]);
d_13 = Fn((V _arrowThis29, int _argc20, V k_26, V L_27, V X_28, V _a25, V[] _rest21) => {
MC[] _mc30 = _mc;
return InvokeC(W_8, "build", ref _mc30[0], k_26, L_27, X_28);
}, 3, "", true);
fxs_14 = Fn((V _arrowThis43, int _argc31, V t_37, V n_38, V w_39, V c_40, V[] _rest32) => {
MC[] _mc46 = _mc;
V k_41 = default;
V gap_42 = default;
k_41 = (_argc31 > 4 ? _rest32[0] : V.Undef);
gap_42 = (_argc31 > 5 ? _rest32[1] : V.Undef);
{
double i_44 = 0;
i_44 = 0D;
while (true) {
if (!(Lt(((V)(i_44)), k_41))) break;
InvokeC(InvokeC(t_37, "fx", ref _mc46[1], n_38, w_39, c_40), "wait", ref _mc46[2], gap_42);
i_44++;
}
}
return t_37;
return default;
}, 6, "", true);
Call(d_13, V.Undef, ((V)("mittens")), Arr(((V)("groom")), Arr(((V)("scratch")), ((V)(1D))), Fn((V _arrowThis54, int _argc47, V t_53, V _a50, V _a51, V _a52, V[] _rest48) => {
MC[] _mc55 = _mc;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_53, "to", ref _mc55[3], ((V)(600D)), Lit(ref _sh[3], _ln[3], ((V)((-0.3))), ((V)(1.2)), ((V)(70D)), ((V)(70D)), ((V)(0.08)), ((V)((-1D))), ((V)(18D)), ((V)(0.4)), ((V)(0.8))), ((V)("io"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[1], _ln[1], ((V)(2D)), ((V)((-1D)))), Lit(ref _sh[2], _ln[2], ((V)((-1D))), ((V)(2D))), ((V)("s"))), "wait", ref _mc55[4], ((V)(300D))), "to", ref _mc55[5], ((V)(500D)), Lit(ref _sh[0], _ln[0], ((V)(0.2)), ((V)((-0.6))), ((V)(0D)), ((V)(0D)), ((V)((-0.06))), ((V)(0.6)), ((V)((-12D))), ((V)(0.4))), ((V)("io"))), "wait", ref _mc55[6], ((V)(300D)));
return default;
}, 1, "", true), ((V)("wag"))));
Call(d_13, V.Undef, ((V)("biscuit")), Arr(Fn((V _arrowThis63, int _argc56, V t_62, V _a59, V _a60, V _a61, V[] _rest57) => {
MC[] _mc64 = _mc;
Invoke(InvokeC(t_62, "to", ref _mc64[7], ((V)(200D)), Lit(ref _sh[6], _ln[6], ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0.5)))), "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[4], _ln[4], ((V)(30D)), ((V)(0.8)), ((V)(1.5))), Lit(ref _sh[5], _ln[5], ((V)((-30D))), ((V)(0D)), ((V)((-1.5)))), ((V)("o")));
return default;
}, 1, "", true), ((V)("sniff")), ((V)("shake")), Fn((V _arrowThis72, int _argc65, V t_71, V _a68, V _a69, V _a70, V[] _rest66) => {
MC[] _mc73 = _mc;
InvokeC(t_71, "to", ref _mc73[8], ((V)(160D)), Lit(ref _sh[7], _ln[7], ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0.5)), ((V)(30D))));
{
double i_74 = 0;
i_74 = 0D;
while (true) {
if (!((i_74 < 2D))) break;
InvokeC(InvokeC(t_71, "to", ref _mc73[9], ((V)(700D)), Lit(ref _sh[9], _ln[9], ((V)(360D)), ((V)(1.6)), ((V)((-30D)))), ((V)("l"))), "to", ref _mc73[10], ((V)(1D)), Lit(ref _sh[8], _ln[8], ((V)(0D))), ((V)("l")));
i_74++;
}
}
Invoke(InvokeC(t_71, "to", ref _mc73[11], ((V)(400D)), Lit(ref _sh[12], _ln[12], ((V)(0D)), ((V)(0.6)), ((V)(8D)), ((V)(0D))), ((V)("o"))), "osc", ((V)(600D)), ((V)(2D)), Lit(ref _sh[10], _ln[10], ((V)(3D))), Lit(ref _sh[11], _ln[11], ((V)((-3D)))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("prickle")), Arr(Fn((V _arrowThis83, int _argc76, V t_82, V _a79, V _a80, V _a81, V[] _rest77) => {
MC[] _mc84 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_82, "to", ref _mc84[12], ((V)(380D)), Lit(ref _sh[14], _ln[14], ((V)(1D)), ((V)(0.14)), ((V)(1D)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "wait", ref _mc84[13], ((V)(1100D))), "to", ref _mc84[14], ((V)(180D)), Lit(ref _sh[13], _ln[13], ((V)(0D)), ((V)((-0.05))), ((V)(0.6))), ((V)("o"))), "fx", ref _mc84[15], ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc84[16], ((V)(300D)));
return default;
}, 1, "", true), ((V)("sniff")), Arr(((V)("scratch")), ((V)((-1D))))));
Call(d_13, V.Undef, ((V)("nibbles")), Arr(Fn((V _arrowThis92, int _argc85, V t_91, V _a88, V _a89, V _a90, V[] _rest86) => {
MC[] _mc93 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_91, "to", ref _mc93[17], ((V)(300D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(9D)), ((V)((-9D)))), Lit(ref _sh[18], _ln[18], ((V)(24D)), ((V)(24D)), ((V)(1D))))), "osc", ((V)(1800D)), ((V)(8D)), Lit(ref _sh[16], _ln[16], ((V)(0.25)), ((V)(3D))), Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)((-3D)))), ((V)("l"))), "fx", ref _mc93[18], ((V)("crumb")), ((V)("head")), ((V)(3D))), "to", ref _mc93[19], ((V)(300D)), Lit(ref _sh[15], _ln[15], ((V)(0.4)), ((V)(0.7)), ((V)(1D))));
return default;
}, 1, "", true), Fn((V _arrowThis101, int _argc94, V t_100, V _a97, V _a98, V _a99, V[] _rest95) => {
MC[] _mc102 = _mc;
Invoke(InvokeC(t_100, "to", ref _mc102[20], ((V)(380D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(6D)), ((V)((-22D)))), Lit(ref _sh[21], _ln[21], ((V)(30D)), ((V)(30D)), ((V)(0.9)))), ((V)("io"))), "osc", ((V)(1300D)), ((V)(5D)), Lit(ref _sh[19], _ln[19], ((V)((-26D))), ((V)((-18D)))), Lit(ref _sh[20], _ln[20], ((V)((-18D))), ((V)((-26D)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis110, int _argc103, V t_109, V _a106, V _a107, V _a108, V[] _rest104) => {
MC[] _mc111 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_109, "to", ref _mc111[21], ((V)(400D)), Lit(ref _sh[25], _ln[25], ((V)(2D)), ((V)((-0.08))), ((V)((-0.8))), ((V)(0.6)), ((V)(16D)), ((V)(16D))), ((V)("io"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[23], _ln[23], ((V)(0.55))), Lit(ref _sh[24], _ln[24], ((V)(1D))), ((V)("l"))), "to", ref _mc111[22], ((V)(300D)), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), ((V)((-0.6)))), ((V)("io"))), "wait", ref _mc111[23], ((V)(500D)));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("quill")), Arr(((V)("shy")), Arr(((V)("scratch")), ((V)(1D))), ((V)("nod")), ((V)("ponder"))));
Call(d_13, V.Undef, ((V)("truffle")), Arr(Fn((V _arrowThis119, int _argc112, V t_118, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc120 = _mc;
InvokeC(Invoke(InvokeC(t_118, "to", ref _mc120[24], ((V)(260D)), Lit(ref _sh[29], _ln[29], ((V)(0.8)), ((V)(1D)), ((V)(0.4)))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[27], _ln[27], ((V)(3D)), ((V)(22D)), ((V)(0.5))), Lit(ref _sh[28], _ln[28], ((V)((-3D))), ((V)((-22D))), ((V)(0D))), ((V)("s"))), "to", ref _mc120[25], ((V)(260D)), Lit(ref _sh[26], _ln[26], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), ((V)("sniff")), Arr(((V)("scratch")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("ribbit")), Arr(Arr(((V)("hops")), ((V)(3D))), Fn((V _arrowThis128, int _argc121, V t_127, V _a124, V _a125, V _a126, V[] _rest122) => {
MC[] _mc129 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_127, "to", ref _mc129[26], ((V)(200D)), Lit(ref _sh[32], _ln[32], ((V)(0.9)), ((V)(0D)))), "wait", ref _mc129[27], ((V)(400D))), "to", ref _mc129[28], ((V)(160D)), Lit(ref _sh[31], _ln[31], ((V)(0D)), ((V)(0.5))), ((V)("o"))), "wait", ref _mc129[29], ((V)(200D))), "to", ref _mc129[30], ((V)(200D)), Lit(ref _sh[30], _ln[30], ((V)(0D)), ((V)(0.6))));
return default;
}, 1, "", true), ((V)("nod"))));
Call(d_13, V.Undef, ((V)("poppy")), Arr(Arr(((V)("hops")), ((V)(3D))), ((V)("ears")), Fn((V _arrowThis137, int _argc130, V t_136, V _a133, V _a134, V _a135, V[] _rest131) => {
MC[] _mc138 = _mc;
InvokeC(Invoke(InvokeC(t_136, "to", ref _mc138[31], ((V)(300D)), Lit(ref _sh[36], _ln[36], ((V)((-0.12))), ((V)(0.4)))), "osc", ((V)(1200D)), ((V)(9D)), Lit(ref _sh[34], _ln[34], ((V)(0.5)), ((V)((-4D))), ((V)(4D))), Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(0D)), ((V)(0D))), ((V)("l"))), "to", ref _mc138[32], ((V)(200D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0D)), ((V)(0.6))));
return default;
}, 1, "", true), Fn((V _arrowThis146, int _argc139, V t_145, V _a142, V _a143, V _a144, V[] _rest140) => {
MC[] _mc147 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_145, "to", ref _mc147[33], ((V)(130D)), Lit(ref _sh[41], _ln[41], ((V)(3.2)), ((V)(0.03))), ((V)("o"))), "to", ref _mc147[34], ((V)(110D)), Lit(ref _sh[40], _ln[40], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "fx", ref _mc147[35], ((V)("dust")), ((V)("footR")), ((V)(3D))), "wait", ref _mc147[36], ((V)(300D))), "to", ref _mc147[37], ((V)(130D)), Lit(ref _sh[39], _ln[39], ((V)(3.2))), ((V)("o"))), "to", ref _mc147[38], ((V)(110D)), Lit(ref _sh[38], _ln[38], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "fx", ref _mc147[39], ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _mc147[40], ((V)(220D)), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)((-6D))), ((V)((-6D))), ((V)(5D))));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("duchess")), Arr(((V)("groom")), Fn((V _arrowThis155, int _argc148, V t_154, V _a151, V _a152, V _a153, V[] _rest149) => {
return Call(sp_12, V.Undef, t_154, Lit(ref _sh[42], _ln[42], ((V)(9D)), ((V)(0.7)), ((V)(0.6)), ((V)(0.3)), ((V)((-0.6))), ((V)(14D))), ((V)(1300D)), ((V)(1400D)));
}, 1, "", true), Fn((V _arrowThis163, int _argc156, V t_162, V _a159, V _a160, V _a161, V[] _rest157) => {
MC[] _mc164 = _mc;
Invoke(InvokeC(Invoke(t_162, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[46], _ln[46], ((V)(22D))), Lit(ref _sh[47], _ln[47], ((V)((-6D)))), ((V)("io"))), "to", ref _mc164[41], ((V)(260D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-18D)))), Lit(ref _sh[45], _ln[45], ((V)(60D)), ((V)(0.5)))), ((V)("io"))), "osc", ((V)(900D)), ((V)(2D)), Lit(ref _sh[43], _ln[43], ((V)((-20D)))), Lit(ref _sh[44], _ln[44], ((V)((-16D)))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("mamapaws")), Arr(Fn((V _arrowThis172, int _argc165, V t_171, V _a168, V _a169, V _a170, V[] _rest166) => {
MC[] _mc173 = _mc;
Invoke(InvokeC(InvokeC(t_171, "to", ref _mc173[42], ((V)(300D)), Lit(ref _sh[50], _ln[50], ((V)(0.6)), ((V)(1D)), ((V)(0.4)))), "fx", ref _mc173[43], ((V)("heart")), ((V)("head"))), "osc", ((V)(3200D)), ((V)(4D)), Lit(ref _sh[48], _ln[48], ((V)(1.4)), ((V)(2.4)), ((V)(4D))), Lit(ref _sh[49], _ln[49], ((V)((-1.4))), ((V)((-2.4))), ((V)((-4D)))), ((V)("s")));
return default;
}, 1, "", true), ((V)("sniff")), ((V)("wag")), ((V)("belly"))));
Call(d_13, V.Undef, ((V)("nimbo")), Arr(Fn((V _arrowThis181, int _argc174, V t_180, V _a177, V _a178, V _a179, V[] _rest175) => {
MC[] _mc182 = _mc;
InvokeC(t_180, "to", ref _mc182[44], ((V)(400D)), Lit(ref _sh[51], _ln[51], ((V)(0.8)), ((V)((-0.06))), ((V)(0.3))), ((V)("io")));
InvokeC(Call(fxs_14, V.Undef, t_180, ((V)("drop")), ((V)("body")), ((V)(3D)), ((V)(5D)), ((V)(220D))), "to", ref _mc182[45], ((V)(300D)), Lit(ref _sh[52], _ln[52], ((V)(0D)), ((V)(0.04)), ((V)(0D)), ((V)(0.6)), ((V)(0.8))));
return default;
}, 1, "", true), Fn((V _arrowThis190, int _argc183, V t_189, V _a186, V _a187, V _a188, V[] _rest184) => {
MC[] _mc191 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_189, "to", ref _mc191[46], ((V)(500D)), Lit(ref _sh[56], _ln[56], ((V)(0.35)), ((V)(0.45)), ((V)(0.7)), ((V)((-0.08)))), ((V)("io"))), "to", ref _mc191[47], ((V)(90D)), Lit(ref _sh[55], _ln[55], ((V)((-0.4))), ((V)(0.9)), ((V)(1D)), ((V)(0D)), ((V)(0.2))), ((V)("o"))), "fx", ref _mc191[48], ((V)("drop")), ((V)("nose")), ((V)(8D))), "fx", ref _mc191[49], ((V)("sneeze")), ((V)("nose"))), "to", ref _mc191[50], ((V)(260D)), Lit(ref _sh[54], _ln[54], ((V)(0D)), ((V)(0.1)), ((V)(0D)))), "to", ref _mc191[51], ((V)(260D)), Lit(ref _sh[53], _ln[53], ((V)(0D)), ((V)(0D)), ((V)(0.7)))), "wait", ref _mc191[52], ((V)(400D)));
return default;
}, 1, "", true), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("lumi")), Arr(Fn((V _arrowThis199, int _argc192, V t_198, V _a195, V _a196, V _a197, V[] _rest193) => {
MC[] _mc200 = _mc;
InvokeC(Invoke(InvokeC(InvokeC(t_198, "to", ref _mc200[53], ((V)(450D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-10D)))), Lit(ref _sh[59], _ln[59], ((V)(90D)), ((V)(0.6)), ((V)(1D)), ((V)((-0.7))))), ((V)("io"))), "fx", ref _mc200[54], ((V)("spark")), ((V)("pawR")), ((V)(3D))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[57], _ln[57], ((V)((-3D))), ((V)(4D))), Lit(ref _sh[58], _ln[58], ((V)(3D)), ((V)((-4D)))), ((V)("s"))), "fx", ref _mc200[55], ((V)("spark")), ((V)("pawR")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("hum")), Arr(((V)("twirl")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("bubbly")), Arr(Fn((V _arrowThis208, int _argc201, V t_207, V _a204, V _a205, V _a206, V[] _rest202) => {
MC[] _mc209 = _mc;
InvokeC(Invoke(t_207, "osc", ((V)(3000D)), ((V)(2D)), Lit(ref _sh[60], _ln[60], ((V)(0.5)), ((V)(1D))), Lit(ref _sh[61], _ln[61], ((V)((-0.5))), ((V)((-1D)))), ((V)("s"))), "fx", ref _mc209[56], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "", true), Fn((V _arrowThis217, int _argc210, V t_216, V _a213, V _a214, V _a215, V[] _rest211) => {
MC[] _mc218 = _mc;
InvokeC(InvokeC(t_216, "to", ref _mc218[57], ((V)(300D)), Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(0.4)))), "to", ref _mc218[58], ((V)(400D)), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(0.25)), ((V)(0.35))), ((V)("o")));
InvokeC(Call(fxs_14, V.Undef, t_216, ((V)("bigbubble")), ((V)("mouth")), ((V)(1D)), ((V)(3D)), ((V)(300D))), "to", ref _mc218[59], ((V)(200D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(1D)), ((V)(0.8)), ((V)(1D))));
return default;
}, 1, "", true), ((V)("wiggle"))));
Call(d_13, V.Undef, ((V)("twinkle")), Arr(Fn((V _arrowThis226, int _argc219, V t_225, V _a222, V _a223, V _a224, V[] _rest220) => {
MC[] _mc227 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_225, "to", ref _mc227[60], ((V)(260D)), Lit(ref _sh[65], _ln[65], ((V)(0.7)), ((V)(0.8)), ((V)(1D))), ((V)("o"))), "fx", ref _mc227[61], ((V)("spark")), ((V)("body")), ((V)(5D))), "wait", ref _mc227[62], ((V)(500D))), "fx", ref _mc227[63], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc227[64], ((V)(300D)));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)((-1D)))), ((V)("nod"))));
Call(d_13, V.Undef, ((V)("zappi")), Arr(Fn((V _arrowThis235, int _argc228, V t_234, V _a231, V _a232, V _a233, V[] _rest229) => {
MC[] _mc236 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_234, "to", ref _mc236[65], ((V)(80D)), Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[67], _ln[67], ((V)((-0.8)))), Lit(ref _sh[68], _ln[68], ((V)(0.8))), ((V)("l"))), "fx", ref _mc236[66], ((V)("spark")), ((V)("body")), ((V)(6D))), "to", ref _mc236[67], ((V)(300D)), Lit(ref _sh[66], _ln[66], ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis244, int _argc237, V t_243, V _a240, V _a241, V _a242, V[] _rest238) => {
MC[] _mc245 = _mc;
InvokeC(Invoke(InvokeC(t_243, "to", ref _mc245[68], ((V)(200D)), Lit(ref _sh[72], _ln[72], ((V)(0.9)), ((V)(1D)))), "osc", ((V)(800D)), ((V)(8D)), Lit(ref _sh[70], _ln[70], ((V)(1.6)), ((V)(0D))), Lit(ref _sh[71], _ln[71], ((V)(0D)), ((V)(1.6))), ((V)("l"))), "fx", ref _mc245[69], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D)))));
Call(d_13, V.Undef, ((V)("plip")), Arr(Fn((V _arrowThis253, int _argc246, V t_252, V _a249, V _a250, V _a251, V[] _rest247) => {
MC[] _mc254 = _mc;
InvokeC(Invoke(InvokeC(t_252, "fx", ref _mc254[70], ((V)("drop")), ((V)("head")), ((V)(2D))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[73], _ln[73], ((V)(0.08))), Lit(ref _sh[74], _ln[74], ((V)((-0.03)))), ((V)("o"))), "fx", ref _mc254[71], ((V)("drop")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("hum")), Arr(((V)("hops")), ((V)(2D)))));
Call(d_13, V.Undef, ((V)("breeze")), Arr(Fn((V _arrowThis262, int _argc255, V t_261, V _a258, V _a259, V _a260, V[] _rest256) => {
MC[] _mc263 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_261, "to", ref _mc263[72], ((V)(300D)), Lit(ref _sh[76], _ln[76], ((V)(0.5)), ((V)(0.6)), ((V)((-1.4))))), "fx", ref _mc263[73], ((V)("gust")), ((V)("head"))), "to", ref _mc263[74], ((V)(500D)), Lit(ref _sh[75], _ln[75], ((V)(2D)), ((V)(0.1)), ((V)(0D))), ((V)("o"))), "wait", ref _mc263[75], ((V)(400D)));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("dusty")), Arr(Fn((V _arrowThis271, int _argc264, V t_270, V _a267, V _a268, V _a269, V[] _rest265) => {
MC[] _mc272 = _mc;
InvokeC(Invoke(InvokeC(t_270, "fx", ref _mc272[76], ((V)("dust")), ((V)("body")), ((V)(4D))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[77], _ln[77], ((V)(0.05))), Lit(ref _sh[78], _ln[78], ((V)(0D))), ((V)("o"))), "fx", ref _mc272[77], ((V)("dust")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("sneeze")), ((V)("ears")), ((V)("flap"))));
Call(d_13, V.Undef, ((V)("aurora")), Arr(Fn((V _arrowThis280, int _argc273, V t_279, V _a276, V _a277, V _a278, V[] _rest274) => {
MC[] _mc281 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_279, "to", ref _mc281[78], ((V)(300D)), Lit(ref _sh[80], _ln[80], ((V)(1D)), ((V)(0.6))), ((V)("o"))), "fx", ref _mc281[79], ((V)("drop")), ((V)("head")), ((V)(4D))), "wait", ref _mc281[80], ((V)(900D))), "to", ref _mc281[81], ((V)(400D)), Lit(ref _sh[79], _ln[79], ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis289, int _argc282, V t_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return Call(sp_12, V.Undef, t_288, Lit(ref _sh[81], _ln[81], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true), Fn((V _arrowThis297, int _argc290, V t_296, V _a293, V _a294, V _a295, V[] _rest291) => {
Invoke(t_296, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[82], _ln[82], ((V)(26D))), Lit(ref _sh[83], _ln[83], ((V)((-26D)))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("mallow")), Arr(Fn((V _arrowThis305, int _argc298, V t_304, V _a301, V _a302, V _a303, V[] _rest299) => {
MC[] _mc306 = _mc;
InvokeC(InvokeC(InvokeC(t_304, "to", ref _mc306[82], ((V)(1200D)), Lit(ref _sh[85], _ln[85], ((V)(0.2)), ((V)((-1.6))), ((V)(0.85)), ((V)(1D))), ((V)("s"))), "wait", ref _mc306[83], ((V)(800D))), "to", ref _mc306[84], ((V)(220D)), Lit(ref _sh[84], _ln[84], ((V)((-0.08))), ((V)(1D)), ((V)(0D)), ((V)(0.4))), ((V)("o")));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D))), Fn((V _arrowThis314, int _argc307, V t_313, V _a310, V _a311, V _a312, V[] _rest308) => {
MC[] _mc315 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_313, Lit(ref _sh[86], _ln[86], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1200D)), ((V)(1200D))), "fx", ref _mc315[85], ((V)("steam")), ((V)("head")));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("bao")), Arr(Fn((V _arrowThis323, int _argc316, V t_322, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc324 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_322, "to", ref _mc324[86], ((V)(500D)), Lit(ref _sh[87], _ln[87], ((V)((-0.07))), ((V)(1.4)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc324[87], ((V)("steam")), ((V)("head"))), "wait", ref _mc324[88], ((V)(500D))), "fx", ref _mc324[89], ((V)("steam")), ((V)("head")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("belly"))));
Call(d_13, V.Undef, ((V)("dunkie")), Arr(Fn((V _arrowThis332, int _argc325, V t_331, V _a328, V _a329, V _a330, V[] _rest326) => {
MC[] _mc333 = _mc;
InvokeC(Invoke(InvokeC(t_331, "to", ref _mc333[90], ((V)(200D)), Lit(ref _sh[90], _ln[90], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[88], _ln[88], ((V)(1.1)), ((V)(3D))), Lit(ref _sh[89], _ln[89], ((V)((-1.1))), ((V)((-3D)))), ((V)("s"))), "fx", ref _mc333[91], ((V)("sprinkle")), ((V)("head")));
return default;
}, 1, "", true), ((V)("belly")), Arr(((V)("hops")), ((V)(2D)))));
Call(d_13, V.Undef, ((V)("frybo")), Arr(Fn((V _arrowThis341, int _argc334, V t_340, V _a337, V _a338, V _a339, V[] _rest335) => {
return Call(sp_12, V.Undef, t_340, Lit(ref _sh[91], _ln[91], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(900D)), ((V)(900D)));
}, 1, "", true), Fn((V _arrowThis349, int _argc342, V t_348, V _a345, V _a346, V _a347, V[] _rest343) => {
MC[] _mc350 = _mc;
InvokeC(Invoke(InvokeC(t_348, "fx", ref _mc350[92], ((V)("salt")), ((V)("head"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[92], _ln[92], ((V)(0.8))), Lit(ref _sh[93], _ln[93], ((V)((-0.8)))), ((V)("l"))), "fx", ref _mc350[93], ((V)("salt")), ((V)("head")));
return default;
}, 1, "", true), ((V)("clap"))));
Call(d_13, V.Undef, ((V)("bunbun")), Arr(Fn((V _arrowThis358, int _argc351, V t_357, V _a354, V _a355, V _a356, V[] _rest352) => {
MC[] _mc359 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_357, "to", ref _mc359[94], ((V)(300D)), Lit(ref _sh[98], _ln[98], ((V)(0.4)), ((V)(0.8)), ((V)(1D))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[96], _ln[96], ((V)(0.6))), Lit(ref _sh[97], _ln[97], ((V)((-0.6)))), ((V)("s"))), "to", ref _mc359[95], ((V)(260D)), Lit(ref _sh[95], _ln[95], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc359[96], ((V)(160D)), Lit(ref _sh[94], _ln[94], ((V)(0.06))), ((V)("o")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("giggle"))));
Call(d_13, V.Undef, ((V)("choco")), Arr(Fn((V _arrowThis367, int _argc360, V t_366, V _a363, V _a364, V _a365, V[] _rest361) => {
return Call(sp_12, V.Undef, t_366, Lit(ref _sh[99], _ln[99], ((V)(0.35)), ((V)(0.75)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true), Fn((V _arrowThis375, int _argc368, V t_374, V _a371, V _a372, V _a373, V[] _rest369) => {
MC[] _mc376 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_374, "to", ref _mc376[97], ((V)(160D)), Lit(ref _sh[102], _ln[102], ((V)(0.08)), ((V)(0.6))), ((V)("o"))), "to", ref _mc376[98], ((V)(160D)), Lit(ref _sh[101], _ln[101], ((V)((-0.04)))), ((V)("o"))), "fx", ref _mc376[99], ((V)("crumb")), ((V)("body")), ((V)(3D))), "to", ref _mc376[100], ((V)(200D)), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(0.8)), ((V)(1D))));
return default;
}, 1, "", true), ((V)("belly"))));
Call(d_13, V.Undef, ((V)("scoop")), Arr(Fn((V _arrowThis384, int _argc377, V t_383, V _a380, V _a381, V _a382, V[] _rest378) => {
Invoke(t_383, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[103], _ln[103], ((V)(1D)), ((V)(0.7))), Lit(ref _sh[104], _ln[104], ((V)(0D)), ((V)(0.4))), ((V)("o")));
return default;
}, 1, "", true), Fn((V _arrowThis392, int _argc385, V t_391, V _a388, V _a389, V _a390, V[] _rest386) => {
MC[] _mc393 = _mc;
InvokeC(Invoke(InvokeC(t_391, "to", ref _mc393[101], ((V)(300D)), Lit(ref _sh[108], _ln[108], ((V)((-0.12))), ((V)(0.8)), ((V)(0.3)), ((V)(0.6)))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[106], _ln[106], ((V)(6D))), Lit(ref _sh[107], _ln[107], ((V)((-6D)))), ((V)("s"))), "to", ref _mc393[102], ((V)(200D)), Lit(ref _sh[105], _ln[105], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(1D))));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("boba")), Arr(Fn((V _arrowThis401, int _argc394, V t_400, V _a397, V _a398, V _a399, V[] _rest395) => {
MC[] _mc402 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_400, "to", ref _mc402[103], ((V)(300D)), Lit(ref _sh[112], _ln[112], ((V)(0.6)), ((V)(0.15)), ((V)(0.5)), ((V)((-0.3))))), "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[110], _ln[110], ((V)(0.5)), ((V)(0.02))), Lit(ref _sh[111], _ln[111], ((V)((-0.5))), ((V)(0D))), ((V)("l"))), "to", ref _mc402[104], ((V)(200D)), Lit(ref _sh[109], _ln[109], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc402[105], ((V)(400D)));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("wiggle"))));
Call(d_13, V.Undef, ((V)("chefbun")), Arr(Fn((V _arrowThis410, int _argc403, V t_409, V _a406, V _a407, V _a408, V[] _rest404) => {
MC[] _mc411 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_409, "to", ref _mc411[106], ((V)(380D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[114], _ln[114], ((V)(36D)), ((V)(0.8)), ((V)(1D))))), "wait", ref _mc411[107], ((V)(300D))), "to", ref _mc411[108], ((V)(260D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-16D)))), Lit(ref _sh[113], _ln[113], ((V)(70D)), ((V)(0.3)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc411[109], ((V)("heart")), ((V)("head")));
return default;
}, 1, "", true), ((V)("ponder")), ((V)("clap"))));
Call(d_13, V.Undef, ((V)("pip")), Arr(((V)("flap")), Fn((V _arrowThis419, int _argc412, V t_418, V _a415, V _a416, V _a417, V[] _rest413) => {
MC[] _mc420 = _mc;
Invoke(InvokeC(t_418, "to", ref _mc420[110], ((V)(200D)), Lit(ref _sh[117], _ln[117], ((V)(0.6)), ((V)(1D)))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[115], _ln[115], ((V)(7D)), ((V)(1.2)), ((V)(1.4)), ((V)(0D))), Lit(ref _sh[116], _ln[116], ((V)((-7D))), ((V)((-1.2))), ((V)(0D)), ((V)(1.4))), ((V)("s")));
return default;
}, 1, "", true), ((V)("shake"))));
Call(d_13, V.Undef, ((V)("jelli")), Arr(Fn((V _arrowThis428, int _argc421, V t_427, V _a424, V _a425, V _a426, V[] _rest422) => {
MC[] _mc431 = _mc;
{
double i_429 = 0;
i_429 = 0D;
while (true) {
if (!((i_429 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_427, "to", ref _mc431[111], ((V)(240D)), Lit(ref _sh[120], _ln[120], ((V)(0.1)), ((V)((-0.4)))), ((V)("i"))), "to", ref _mc431[112], ((V)(420D)), Lit(ref _sh[119], _ln[119], ((V)((-0.08))), ((V)(2.4))), ((V)("o"))), "to", ref _mc431[113], ((V)(380D)), Lit(ref _sh[118], _ln[118], ((V)(0D)), ((V)(0D))), ((V)("s")));
i_429++;
}
}
return default;
}, 1, "", true), ((V)("hum")), Arr(((V)("wave")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("finn")), Arr(Fn((V _arrowThis439, int _argc432, V t_438, V _a435, V _a436, V _a437, V[] _rest433) => {
MC[] _mc440 = _mc;
InvokeC(Invoke(InvokeC(t_438, "to", ref _mc440[114], ((V)(200D)), Lit(ref _sh[123], _ln[123], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[121], _ln[121], ((V)(0.5))), Lit(ref _sh[122], _ln[122], ((V)(0.1))), ((V)("l"))), "fx", ref _mc440[115], ((V)("note")), ((V)("head")));
return default;
}, 1, "", true), Fn((V _arrowThis448, int _argc441, V t_447, V _a444, V _a445, V _a446, V[] _rest442) => {
MC[] _mc449 = _mc;
InvokeC(Invoke(t_447, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[124], _ln[124], ((V)(28D))), Lit(ref _sh[125], _ln[125], ((V)((-28D)))), ((V)("io"))), "fx", ref _mc449[116], ((V)("drop")), ((V)("body")), ((V)(4D)));
return default;
}, 1, "", true), ((V)("clap"))));
Call(d_13, V.Undef, ((V)("sealy")), Arr(Fn((V _arrowThis457, int _argc450, V t_456, V _a453, V _a454, V _a455, V[] _rest451) => {
MC[] _mc458 = _mc;
Invoke(InvokeC(t_456, "to", ref _mc458[117], ((V)(300D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(1D)), ((V)((-4D)))), Lit(ref _sh[128], _ln[128], ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(1D))))), "osc", ((V)(1200D)), ((V)(5D)), Lit(ref _sh[126], _ln[126], ((V)(1D)), ((V)((-1D))), ((V)(0.5))), Lit(ref _sh[127], _ln[127], ((V)(6D)), ((V)((-6D))), ((V)(0.1))), ((V)("o")));
return default;
}, 1, "", true), ((V)("wiggle")), Fn((V _arrowThis466, int _argc459, V t_465, V _a462, V _a463, V _a464, V[] _rest460) => {
return Call(sp_12, V.Undef, t_465, Lit(ref _sh[129], _ln[129], ((V)((-9D))), ((V)(0.8)), ((V)(1D)), ((V)(0.5))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("puff")), Arr(Fn((V _arrowThis474, int _argc467, V t_473, V _a470, V _a471, V _a472, V[] _rest468) => {
MC[] _mc475 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_473, "to", ref _mc475[118], ((V)(500D)), Lit(ref _sh[131], _ln[131], ((V)(0.6)), ((V)(0.6)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc475[119], ((V)(700D))), "fx", ref _mc475[120], ((V)("bubble")), ((V)("head"))), "to", ref _mc475[121], ((V)(800D)), Lit(ref _sh[130], _ln[130], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc475[122], ((V)("bubble")), ((V)("head")));
return default;
}, 1, "", true), Fn((V _arrowThis483, int _argc476, V t_482, V _a479, V _a480, V _a481, V[] _rest477) => {
MC[] _mc484 = _mc;
InvokeC(InvokeC(t_482, "to", ref _mc484[123], ((V)(300D)), Lit(ref _sh[133], _ln[133], ((V)(1D)), ((V)(0.4)))), "to", ref _mc484[124], ((V)(400D)), Lit(ref _sh[132], _ln[132], ((V)(0D)), ((V)(0.25)), ((V)(0.35))), ((V)("o")));
InvokeC(Call(fxs_14, V.Undef, t_482, ((V)("bubble")), ((V)("mouth")), ((V)(2D)), ((V)(3D)), ((V)(280D))), "to", ref _mc484[125], ((V)(200D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(1D)), ((V)(0.8))));
return default;
}, 1, "", true), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("shelly")), Arr(Fn((V _arrowThis492, int _argc485, V t_491, V _a488, V _a489, V _a490, V[] _rest486) => {
MC[] _mc493 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_491, "to", ref _mc493[126], ((V)(600D)), Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)((-0.3)))), ((V)("io"))), "to", ref _mc493[127], ((V)(500D)), Lit(ref _sh[137], _ln[137], ((V)((-1D))), ((V)((-0.3))))), "wait", ref _mc493[128], ((V)(500D))), "to", ref _mc493[129], ((V)(600D)), Lit(ref _sh[136], _ln[136], ((V)(1D)), ((V)(0.3)))), "wait", ref _mc493[130], ((V)(500D))), "to", ref _mc493[131], ((V)(500D)), Lit(ref _sh[135], _ln[135], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
return default;
}, 1, "", true), Fn((V _arrowThis501, int _argc494, V t_500, V _a497, V _a498, V _a499, V[] _rest495) => {
MC[] _mc502 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_500, "to", ref _mc502[132], ((V)(400D)), Lit(ref _sh[140], _ln[140], ((V)(0.8))), ((V)("io"))), "wait", ref _mc502[133], ((V)(1300D))), "to", ref _mc502[134], ((V)(260D)), Lit(ref _sh[139], _ln[139], ((V)(0D))), ((V)("o"))), "fx", ref _mc502[135], ((V)("spark")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true), ((V)("nod"))));
Call(d_13, V.Undef, ((V)("octo")), Arr(Fn((V _arrowThis510, int _argc503, V t_509, V _a506, V _a507, V _a508, V[] _rest504) => {
return Call(sp_12, V.Undef, t_509, Lit(ref _sh[141], _ln[141], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), Fn((V _arrowThis518, int _argc511, V t_517, V _a514, V _a515, V _a516, V[] _rest512) => {
return Call(sp_12, V.Undef, t_517, Lit(ref _sh[142], _ln[142], ((V)(1D)), ((V)(0.7))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true), Fn((V _arrowThis526, int _argc519, V t_525, V _a522, V _a523, V _a524, V[] _rest520) => {
MC[] _mc527 = _mc;
InvokeC(InvokeC(InvokeC(t_525, "to", ref _mc527[136], ((V)(300D)), Lit(ref _sh[145], _ln[145], ((V)(0.8)), ((V)(0.08))), ((V)("io"))), "to", ref _mc527[137], ((V)(260D)), Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(4D)), ((V)((-0.06))), ((V)(0.6))), ((V)("o"))), "to", ref _mc527[138], ((V)(600D)), Lit(ref _sh[143], _ln[143], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("marina")), Arr(Fn((V _arrowThis535, int _argc528, V t_534, V _a531, V _a532, V _a533, V[] _rest529) => {
MC[] _mc536 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_534, "to", ref _mc536[139], ((V)(400D)), Lit(ref _sh[149], _ln[149], ((V)(0.8)), ((V)(0.6))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[147], _ln[147], ((V)((-0.6)))), Lit(ref _sh[148], _ln[148], ((V)(0.6))), ((V)("s"))), "fx", ref _mc536[140], ((V)("drop")), ((V)("body")), ((V)(4D))), "to", ref _mc536[141], ((V)(400D)), Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis544, int _argc537, V t_543, V _a540, V _a541, V _a542, V[] _rest538) => {
return Call(sp_12, V.Undef, t_543, Lit(ref _sh[150], _ln[150], ((V)((-10D))), ((V)((-1.4))), ((V)(0.6)), ((V)(1D))), ((V)(1000D)), ((V)(600D)));
}, 1, "", true), ((V)("hum"))), Lit(ref _sh[151], _ln[151], Arr(((V)("idle_yawn")))));
Call(d_13, V.Undef, ((V)("pearl")), Arr(Fn((V _arrowThis552, int _argc545, V t_551, V _a548, V _a549, V _a550, V[] _rest546) => {
MC[] _mc553 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_551, Lit(ref _sh[152], _ln[152], ((V)(1D)), ((V)(0.3)), ((V)(0.6)), ((V)(0.6))), ((V)(1200D)), ((V)(1000D))), "fx", ref _mc553[142], ((V)("spark")), ((V)("head")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis561, int _argc554, V t_560, V _a557, V _a558, V _a559, V[] _rest555) => {
return Call(sp_12, V.Undef, t_560, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1200D)), ((V)(900D)));
}, 1, "", true), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("pina")), Arr(Fn((V _arrowThis569, int _argc562, V t_568, V _a565, V _a566, V _a567, V[] _rest563) => {
MC[] _mc570 = _mc;
InvokeC(Invoke(InvokeC(t_568, "to", ref _mc570[143], ((V)(220D)), Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[155], _ln[155], ((V)(6D))), Lit(ref _sh[156], _ln[156], ((V)((-6D)))), ((V)("l"))), "to", ref _mc570[144], ((V)(300D)), Lit(ref _sh[154], _ln[154], ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis578, int _argc571, V t_577, V _a574, V _a575, V _a576, V[] _rest572) => {
MC[] _mc579 = _mc;
Invoke(InvokeC(t_577, "to", ref _mc579[145], ((V)(200D)), Lit(ref _sh[160], _ln[160], ((V)(0.8)), ((V)(1D)), ((V)(0.4)))), "osc", ((V)(2000D)), ((V)(3D)), Lit(ref _sh[158], _ln[158], ((V)(1.4)), ((V)(5D)), ((V)(50D)), ((V)(30D))), Lit(ref _sh[159], _ln[159], ((V)((-1.4))), ((V)((-5D))), ((V)(30D)), ((V)(50D))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis587, int _argc580, V t_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return Call(sp_12, V.Undef, t_586, Lit(ref _sh[161], _ln[161], ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(800D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("avo")), Arr(Fn((V _arrowThis595, int _argc588, V t_594, V _a591, V _a592, V _a593, V[] _rest589) => {
MC[] _mc596 = _mc;
InvokeC(InvokeC(InvokeC(t_594, "to", ref _mc596[146], ((V)(200D)), Lit(ref _sh[163], _ln[163], ((V)(1D)), ((V)(0.35)), ((V)(0.4))), ((V)("o"))), "wait", ref _mc596[147], ((V)(900D))), "to", ref _mc596[148], ((V)(300D)), Lit(ref _sh[162], _ln[162], ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis604, int _argc597, V t_603, V _a600, V _a601, V _a602, V[] _rest598) => {
return Call(sp_12, V.Undef, t_603, Lit(ref _sh[164], _ln[164], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1000D)), ((V)(800D)));
}, 1, "", true), ((V)("belly"))));
Call(d_13, V.Undef, ((V)("berri")), Arr(Fn((V _arrowThis612, int _argc605, V t_611, V _a608, V _a609, V _a610, V[] _rest606) => {
MC[] _mc613 = _mc;
InvokeC(InvokeC(t_611, "to", ref _mc613[149], ((V)(120D)), Lit(ref _sh[166], _ln[166], ((V)(1D)), ((V)(0.7))), ((V)("o"))), "to", ref _mc613[150], ((V)(900D)), Lit(ref _sh[165], _ln[165], ((V)(0D))), ((V)("bk")));
return default;
}, 1, "", true), Fn((V _arrowThis621, int _argc614, V t_620, V _a617, V _a618, V _a619, V[] _rest615) => {
return Call(sp_12, V.Undef, t_620, Lit(ref _sh[167], _ln[167], ((V)(1D)), ((V)(0.8)), ((V)(1D))), ((V)(1200D)), ((V)(700D)));
}, 1, "", true), ((V)("curtsy"))));
Call(d_13, V.Undef, ((V)("lemmy")), Arr(Fn((V _arrowThis629, int _argc622, V t_628, V _a625, V _a626, V _a627, V[] _rest623) => {
MC[] _mc630 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_628, "to", ref _mc630[151], ((V)(200D)), Lit(ref _sh[171], _ln[171], ((V)(1D)), ((V)(0.4)), ((V)(0.12)), ((V)(0.4))), ((V)("o"))), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[169], _ln[169], ((V)(0.6))), Lit(ref _sh[170], _ln[170], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc630[152], ((V)(200D)), Lit(ref _sh[168], _ln[168], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc630[153], ((V)(300D)));
return default;
}, 1, "", true), Fn((V _arrowThis638, int _argc631, V t_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return Call(sp_12, V.Undef, t_637, Lit(ref _sh[172], _ln[172], ((V)(1D)), ((V)(0.5))), ((V)(900D)), ((V)(600D)));
}, 1, "", true), ((V)("wiggle"))));
Call(d_13, V.Undef, ((V)("kiwi")), Arr(Fn((V _arrowThis646, int _argc639, V t_645, V _a642, V _a643, V _a644, V[] _rest640) => {
MC[] _mc647 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_645, "to", ref _mc647[154], ((V)(220D)), Lit(ref _sh[176], _ln[176], ((V)(1D)), ((V)(0.6))), ((V)("o"))), "osc", ((V)(700D)), ((V)(6D)), Lit(ref _sh[174], _ln[174], ((V)(0.7))), Lit(ref _sh[175], _ln[175], ((V)((-0.7)))), ((V)("l"))), "fx", ref _mc647[155], ((V)("kiwifuzz")), ((V)("body")), ((V)(3D))), "to", ref _mc647[156], ((V)(400D)), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(0D)), ((V)(0.6))));
return default;
}, 1, "", true), Fn((V _arrowThis655, int _argc648, V t_654, V _a651, V _a652, V _a653, V[] _rest649) => {
MC[] _mc658 = _mc;
{
double i_656 = 0;
i_656 = 0D;
while (true) {
if (!((i_656 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_654, "to", ref _mc658[157], ((V)(160D)), Lit(ref _sh[178], _ln[178], ((V)((-0.35))), ((V)(1D)), ((V)(0.8))), ((V)("i"))), "to", ref _mc658[158], ((V)(200D)), Lit(ref _sh[177], _ln[177], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc658[159], ((V)(160D)));
i_656++;
}
}
return default;
}, 1, "", true), Fn((V _arrowThis666, int _argc659, V t_665, V _a662, V _a663, V _a664, V[] _rest660) => {
Invoke(t_665, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[179], _ln[179], ((V)(0.1)), ((V)(2D)), ((V)(0D))), Lit(ref _sh[180], _ln[180], ((V)(0D)), ((V)(0D)), ((V)(2D))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("melo")), Arr(Fn((V _arrowThis674, int _argc667, V t_673, V _a670, V _a671, V _a672, V[] _rest668) => {
MC[] _mc675 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_673, "to", ref _mc675[160], ((V)(300D)), Lit(ref _sh[183], _ln[183], ((V)(0.7)), ((V)(0D)))), "to", ref _mc675[161], ((V)(120D)), Lit(ref _sh[182], _ln[182], ((V)(0D)), ((V)(0.4)), ((V)((-0.1)))), ((V)("o"))), "fx", ref _mc675[162], ((V)("meloseed")), ((V)("mouth"))), "to", ref _mc675[163], ((V)(300D)), Lit(ref _sh[181], _ln[181], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(1D)))), "wait", ref _mc675[164], ((V)(400D)));
return default;
}, 1, "", true), Fn((V _arrowThis683, int _argc676, V t_682, V _a679, V _a680, V _a681, V[] _rest677) => {
Invoke(t_682, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[184], _ln[184], ((V)(1D))), Lit(ref _sh[185], _ln[185], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true), Arr(((V)("hops")), ((V)(2D)))));
Call(d_13, V.Undef, ((V)("peachy")), Arr(Fn((V _arrowThis691, int _argc684, V t_690, V _a687, V _a688, V _a689, V[] _rest685) => {
MC[] _mc692 = _mc;
Invoke(InvokeC(t_690, "to", ref _mc692[165], ((V)(400D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[188], _ln[188], ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[186], _ln[186], ((V)(3D)), ((V)(6D))), Lit(ref _sh[187], _ln[187], ((V)((-3D))), ((V)((-6D)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis700, int _argc693, V t_699, V _a696, V _a697, V _a698, V[] _rest694) => {
return Call(sp_12, V.Undef, t_699, Lit(ref _sh[189], _ln[189], ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(800D)));
}, 1, "", true), ((V)("curtsy"))));
Call(d_13, V.Undef, ((V)("pitaya")), Arr(Fn((V _arrowThis708, int _argc701, V t_707, V _a704, V _a705, V _a706, V[] _rest702) => {
MC[] _mc709 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_707, Lit(ref _sh[190], _ln[190], ((V)(1D)), ((V)(0.7)), ((V)(0.8)), ((V)(1D))), ((V)(1400D)), ((V)(1000D))), "fx", ref _mc709[166], ((V)("spark")), ((V)("body")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis717, int _argc710, V t_716, V _a713, V _a714, V _a715, V[] _rest711) => {
MC[] _mc718 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_716, "to", ref _mc718[167], ((V)(300D)), Lit(ref _sh[193], _ln[193], ((V)(0.06)), ((V)((-0.1))))), "to", ref _mc718[168], ((V)(220D)), Lit(ref _sh[192], _ln[192], ((V)(1D)), ((V)(1D)), ((V)(0.7)), ((V)(0.6)), ((V)(0.15)), ((V)(60D)), ((V)(60D)), ((V)(3D)), ((V)((-3D)))), ((V)("o"))), "fx", ref _mc718[169], ((V)("pitseed")), ((V)("mouth")), ((V)(3D))), "wait", ref _mc718[170], ((V)(500D))), "to", ref _mc718[171], ((V)(400D)), Lit(ref _sh[191], _ln[191], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(1D))), ((V)("io")));
return default;
}, 1, "", true), ((V)("stomp"))));
Call(d_13, V.Undef, ((V)("tutti")), Arr(Fn((V _arrowThis726, int _argc719, V t_725, V _a722, V _a723, V _a724, V[] _rest720) => {
MC[] _mc727 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_725, "to", ref _mc727[172], ((V)(300D)), Lit(ref _sh[197], _ln[197], ((V)(1D)), ((V)((-0.8))), ((V)(0.8))), ((V)("o"))), "to", ref _mc727[173], ((V)(400D)), Lit(ref _sh[196], _ln[196], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc727[174], ((V)(300D)), Lit(ref _sh[195], _ln[195], ((V)(1D)), ((V)((-0.8)))), ((V)("o"))), "to", ref _mc727[175], ((V)(400D)), Lit(ref _sh[194], _ln[194], ((V)(0D)), ((V)(0D))), ((V)("i")));
return default;
}, 1, "", true), Fn((V _arrowThis735, int _argc728, V t_734, V _a731, V _a732, V _a733, V[] _rest729) => {
MC[] _mc736 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_734, Lit(ref _sh[198], _ln[198], ((V)(1D)), ((V)(0.6)), ((V)(2D))), ((V)(1200D)), ((V)(900D))), "fx", ref _mc736[176], ((V)("fairydust")), ((V)("body")), ((V)(4D)));
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("kiko")), Arr(Fn((V _arrowThis744, int _argc737, V t_743, V _a740, V _a741, V _a742, V[] _rest738) => {
MC[] _mc745 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_743, "to", ref _mc745[177], ((V)(300D)), Lit(ref _sh[200], _ln[200], ((V)((-10D))), ((V)((-1.4))))), "to", ref _mc745[178], ((V)(360D)), Lit(ref _sh[199], _ln[199], ((V)(9D)), ((V)(1.4)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc745[179], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc745[180], ((V)(500D)));
return default;
}, 1, "", true), ((V)("sniff")), Arr(((V)("scratch")), ((V)((-1D))))));
Call(d_13, V.Undef, ((V)("teddy")), Arr(Fn((V _arrowThis753, int _argc746, V t_752, V _a749, V _a750, V _a751, V[] _rest747) => {
MC[] _mc754 = _mc;
Invoke(InvokeC(InvokeC(t_752, "to", ref _mc754[181], ((V)(450D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(14D)), ((V)((-6D)))), Lit(ref _sh[203], _ln[203], ((V)(30D)), ((V)(30D)), ((V)(0.8)), ((V)(1D)), ((V)(0.6)), ((V)(0.6))))), "fx", ref _mc754[182], ((V)("heart")), ((V)("head"))), "osc", ((V)(2000D)), ((V)(2D)), Lit(ref _sh[201], _ln[201], ((V)(1.2)), ((V)(2D))), Lit(ref _sh[202], _ln[202], ((V)((-1.2))), ((V)((-2D)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis762, int _argc755, V t_761, V _a758, V _a759, V _a760, V[] _rest756) => {
MC[] _mc763 = _mc;
Invoke(InvokeC(t_761, "to", ref _mc763[183], ((V)(300D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(6D)), ((V)(4D))), Lit(ref _sh[206], _ln[206], ((V)(14D)), ((V)(14D)), ((V)(1D)), ((V)(1D)), ((V)(0.3)))), ((V)("io"))), "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[204], _ln[204], ((V)(8D)), ((V)(2D))), Lit(ref _sh[205], _ln[205], ((V)(2D)), ((V)(8D))), ((V)("o")));
return default;
}, 1, "", true), Fn((V _arrowThis771, int _argc764, V t_770, V _a767, V _a768, V _a769, V[] _rest765) => {
MC[] _mc772 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_770, "to", ref _mc772[184], ((V)(380D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(12D)), ((V)((-14D)))), Lit(ref _sh[210], _ln[210], ((V)(32D)), ((V)(0.7)), ((V)(0.6)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[208], _ln[208], ((V)(0.9)), ((V)((-16D)))), Lit(ref _sh[209], _ln[209], ((V)(0.3)), ((V)((-13D)))), ((V)("l"))), "fx", ref _mc772[185], ((V)("honey")), ((V)("pawR")), ((V)(2D))), "to", ref _mc772[186], ((V)(200D)), Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)(1D)), ((V)(1D))));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("hoot")), Arr(Fn((V _arrowThis780, int _argc773, V t_779, V _a776, V _a777, V _a778, V[] _rest774) => {
MC[] _mc781 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_779, "to", ref _mc781[187], ((V)(600D)), Lit(ref _sh[213], _ln[213], ((V)(0.85)), ((V)(1D)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc781[188], ((V)(500D))), "to", ref _mc781[189], ((V)(800D)), Lit(ref _sh[212], _ln[212], ((V)((-0.85))), ((V)((-1D)))), ((V)("io"))), "wait", ref _mc781[190], ((V)(500D))), "to", ref _mc781[191], ((V)(500D)), Lit(ref _sh[211], _ln[211], ((V)(0D)), ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis789, int _argc782, V t_788, V _a785, V _a786, V _a787, V[] _rest783) => {
MC[] _mc790 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_788, "to", ref _mc790[192], ((V)(200D)), Lit(ref _sh[217], _ln[217], ((V)(1D)), ((V)(1D))), ((V)("o"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[215], _ln[215], ((V)(0.7)), ((V)(0.03))), Lit(ref _sh[216], _ln[216], ((V)((-0.7))), ((V)(0D))), ((V)("l"))), "fx", ref _mc790[193], ((V)("feather")), ((V)("body")), ((V)(3D))), "to", ref _mc790[194], ((V)(300D)), Lit(ref _sh[214], _ln[214], ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), ((V)("nod"))), Lit(ref _sh[218], _ln[218], Arr(((V)("idle_waveR")))));
Call(d_13, V.Undef, ((V)("leo")), Arr(Fn((V _arrowThis798, int _argc791, V t_797, V _a794, V _a795, V _a796, V[] _rest792) => {
MC[] _mc799 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_797, "to", ref _mc799[195], ((V)(200D)), Lit(ref _sh[222], _ln[222], ((V)(1D)), ((V)(0.6)))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[220], _ln[220], ((V)(7D))), Lit(ref _sh[221], _ln[221], ((V)((-7D)))), ((V)("l"))), "fx", ref _mc799[196], ((V)("manefur")), ((V)("head")), ((V)(3D))), "to", ref _mc799[197], ((V)(300D)), Lit(ref _sh[219], _ln[219], ((V)(0D)), ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis807, int _argc800, V t_806, V _a803, V _a804, V _a805, V[] _rest801) => {
return Call(sp_12, V.Undef, t_806, Lit(ref _sh[223], _ln[223], ((V)(0.7)), ((V)(0.4)), ((V)(1D)), ((V)(0.15)), ((V)(50D)), ((V)(50D))), ((V)(800D)), ((V)(500D)));
}, 1, "", true), Fn((V _arrowThis815, int _argc808, V t_814, V _a811, V _a812, V _a813, V[] _rest809) => {
Invoke(t_814, "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[224], _ln[224], ((V)(1D))), Lit(ref _sh[225], _ln[225], ((V)((-1D)))), ((V)("s")));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("panko")), Arr(Fn((V _arrowThis823, int _argc816, V t_822, V _a819, V _a820, V _a821, V[] _rest817) => {
MC[] _mc824 = _mc;
InvokeC(Invoke(InvokeC(t_822, "to", ref _mc824[198], ((V)(400D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[228], _ln[228], ((V)(34D))))), "osc", ((V)(2000D)), ((V)(7D)), Lit(ref _sh[226], _ln[226], ((V)(0.3)), ((V)(0.6))), Lit(ref _sh[227], _ln[227], ((V)(0.05)), ((V)(0.3))), ((V)("s"))), "fx", ref _mc824[199], ((V)("bamboo")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true), Fn((V _arrowThis832, int _argc825, V t_831, V _a828, V _a829, V _a830, V[] _rest826) => {
MC[] _mc833 = _mc;
InvokeC(Invoke(t_831, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[230], _ln[230], ((V)(9D)), ((V)(1.4))), Lit(ref _sh[231], _ln[231], ((V)((-9D))), ((V)((-1.4)))), ((V)("s"))), "to", ref _mc833[200], ((V)(200D)), Lit(ref _sh[229], _ln[229], ((V)(0.7)), ((V)(1D))));
return default;
}, 1, "", true), ((V)("belly"))));
Call(d_13, V.Undef, ((V)("acorn")), Arr(Fn((V _arrowThis841, int _argc834, V t_840, V _a837, V _a838, V _a839, V[] _rest835) => {
Invoke(t_840, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[232], _ln[232], ((V)(1D)), ((V)(0.8))), Lit(ref _sh[233], _ln[233], ((V)(0.2)), ((V)((-0.8)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis849, int _argc842, V t_848, V _a845, V _a846, V _a847, V[] _rest843) => {
MC[] _mc850 = _mc;
InvokeC(Invoke(InvokeC(t_848, "to", ref _mc850[201], ((V)(300D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(9D)), ((V)((-11D)))), Lit(ref _sh[236], _ln[236], ((V)(30D)), ((V)(30D))))), "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[234], _ln[234], ((V)(0.25))), Lit(ref _sh[235], _ln[235], ((V)(0D))), ((V)("l"))), "fx", ref _mc850[202], ((V)("nutbit")), ((V)("mouth")), ((V)(3D)));
return default;
}, 1, "", true), Fn((V _arrowThis858, int _argc851, V t_857, V _a854, V _a855, V _a856, V[] _rest852) => {
return Call(sp_12, V.Undef, t_857, Lit(ref _sh[237], _ln[237], ((V)(1D)), ((V)(0.7)), ((V)(1D)), ((V)(6D))), ((V)(1000D)), ((V)(700D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("fawn")), Arr(((V)("ears")), Fn((V _arrowThis866, int _argc859, V t_865, V _a862, V _a863, V _a864, V[] _rest860) => {
MC[] _mc867 = _mc;
InvokeC(Invoke(t_865, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[238], _ln[238], ((V)(2.6)), ((V)(0D)), ((V)(0.8)), ((V)((-0.04)))), Lit(ref _sh[239], _ln[239], ((V)(0D)), ((V)(2.6)), ((V)(0D)), ((V)(0D))), ((V)("s"))), "fx", ref _mc867[203], ((V)("fawnleaf")), ((V)("body")), ((V)(2D)));
return default;
}, 1, "", true), ((V)("sniff"))));
Call(d_13, V.Undef, ((V)("moss")), Arr(Fn((V _arrowThis875, int _argc868, V t_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc876 = _mc;
InvokeC(Invoke(t_874, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[240], _ln[240], ((V)(1D))), Lit(ref _sh[241], _ln[241], ((V)(0D))), ((V)("o"))), "fx", ref _mc876[204], ((V)("spore")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "", true), Fn((V _arrowThis884, int _argc877, V t_883, V _a880, V _a881, V _a882, V[] _rest878) => {
return Call(sp_12, V.Undef, t_883, Lit(ref _sh[242], _ln[242], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1400D)), ((V)(700D)));
}, 1, "", true), ((V)("wiggle"))));
Call(d_13, V.Undef, ((V)("sprout")), Arr(Fn((V _arrowThis892, int _argc885, V t_891, V _a888, V _a889, V _a890, V[] _rest886) => {
MC[] _mc893 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_891, Lit(ref _sh[243], _ln[243], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1600D)), ((V)(1600D))), "fx", ref _mc893[205], ((V)("petal")), ((V)("head")), ((V)(3D)));
}, 1, "", true), Fn((V _arrowThis901, int _argc894, V t_900, V _a897, V _a898, V _a899, V[] _rest895) => {
Invoke(t_900, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[244], _ln[244], ((V)(1D))), Lit(ref _sh[245], _ln[245], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true), Fn((V _arrowThis909, int _argc902, V t_908, V _a905, V _a906, V _a907, V[] _rest903) => {
return Call(sp_12, V.Undef, t_908, Lit(ref _sh[246], _ln[246], ((V)(1D)), ((V)(0.5))), ((V)(1000D)), ((V)(700D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("hana")), Arr(Fn((V _arrowThis917, int _argc910, V t_916, V _a913, V _a914, V _a915, V[] _rest911) => {
MC[] _mc918 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_916, "to", ref _mc918[206], ((V)(300D)), Lit(ref _sh[249], _ln[249], ((V)(1D))), ((V)("io"))), "wait", ref _mc918[207], ((V)(700D))), "to", ref _mc918[208], ((V)(300D)), Lit(ref _sh[248], _ln[248], ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc918[209], ((V)(700D))), "to", ref _mc918[210], ((V)(300D)), Lit(ref _sh[247], _ln[247], ((V)(0D))));
return default;
}, 1, "", true), Fn((V _arrowThis926, int _argc919, V t_925, V _a922, V _a923, V _a924, V[] _rest920) => {
Invoke(t_925, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[250], _ln[250], ((V)(1D))), Lit(ref _sh[251], _ln[251], ((V)((-1D)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis934, int _argc927, V t_933, V _a930, V _a931, V _a932, V[] _rest928) => {
MC[] _mc935 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_933, "to", ref _mc935[211], ((V)(130D)), Lit(ref _sh[256], _ln[256], ((V)(3.2)), ((V)(0.03))), ((V)("o"))), "to", ref _mc935[212], ((V)(110D)), Lit(ref _sh[255], _ln[255], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "fx", ref _mc935[213], ((V)("dust")), ((V)("footR")), ((V)(3D))), "wait", ref _mc935[214], ((V)(250D))), "to", ref _mc935[215], ((V)(130D)), Lit(ref _sh[254], _ln[254], ((V)(3.2))), ((V)("o"))), "to", ref _mc935[216], ((V)(110D)), Lit(ref _sh[253], _ln[253], ((V)(0D)), ((V)(0.08))), ((V)("i"))), "fx", ref _mc935[217], ((V)("dust")), ((V)("footR")), ((V)(3D))), "to", ref _mc935[218], ((V)(220D)), Lit(ref _sh[252], _ln[252], ((V)(0D))));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("boo")), Arr(Fn((V _arrowThis943, int _argc936, V t_942, V _a939, V _a940, V _a941, V[] _rest937) => {
MC[] _mc944 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_942, "to", ref _mc944[219], ((V)(400D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[258], _ln[258], ((V)(40D)), ((V)(40D)), ((V)(0.9)), ((V)(0.45))))), "wait", ref _mc944[220], ((V)(900D))), "to", ref _mc944[221], ((V)(400D)), Lit(ref _sh[257], _ln[257], ((V)(0D)))), "wait", ref _mc944[222], ((V)(200D)));
return default;
}, 1, "", true), Fn((V _arrowThis952, int _argc945, V t_951, V _a948, V _a949, V _a950, V[] _rest946) => {
return Call(sp_12, V.Undef, t_951, Lit(ref _sh[259], _ln[259], ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(600D)));
}, 1, "", true), Fn((V _arrowThis960, int _argc953, V t_959, V _a956, V _a957, V _a958, V[] _rest954) => {
MC[] _mc961 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_959, "to", ref _mc961[223], ((V)(300D)), Lit(ref _sh[262], _ln[262], ((V)(0.7))), ((V)("io"))), "wait", ref _mc961[224], ((V)(300D))), "to", ref _mc961[225], ((V)(140D)), Lit(ref _sh[261], _ln[261], ((V)(0D)), ((V)(120D)), ((V)(120D)), ((V)(1D)), ((V)(0.7)), ((V)(3D)), ((V)((-0.08)))), ((V)("o"))), "wait", ref _mc961[226], ((V)(500D))), "to", ref _mc961[227], ((V)(300D)), Lit(ref _sh[260], _ln[260], ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.6))));
return default;
}, 1, "", true)), Lit(ref _sh[263], _ln[263], Arr(((V)("idle_yawn")))));
Call(d_13, V.Undef, ((V)("pixie")), Arr(Fn((V _arrowThis969, int _argc962, V t_968, V _a965, V _a966, V _a967, V[] _rest963) => {
MC[] _mc970 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_968, Lit(ref _sh[264], _ln[264], ((V)(1D)), ((V)(0.6)), ((V)(0.8)), ((V)(2D))), ((V)(1000D)), ((V)(800D))), "fx", ref _mc970[228], ((V)("pixdust")), ((V)("body")), ((V)(4D)));
}, 1, "", true), ((V)("giggle")), Arr(((V)("twirl")), ((V)((-1D))))));
Call(d_13, V.Undef, ((V)("floof")), Arr(Fn((V _arrowThis978, int _argc971, V t_977, V _a974, V _a975, V _a976, V[] _rest972) => {
MC[] _mc979 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_977, "to", ref _mc979[229], ((V)(200D)), Lit(ref _sh[268], _ln[268], ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(900D)), ((V)(9D)), Lit(ref _sh[266], _ln[266], ((V)(0.8))), Lit(ref _sh[267], _ln[267], ((V)((-0.8)))), ((V)("l"))), "fx", ref _mc979[230], ((V)("snow")), ((V)("body")), ((V)(4D))), "to", ref _mc979[231], ((V)(400D)), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(0D)), ((V)(0.7))));
return default;
}, 1, "", true), ((V)("stomp")), Fn((V _arrowThis987, int _argc980, V t_986, V _a983, V _a984, V _a985, V[] _rest981) => {
return Call(sp_12, V.Undef, t_986, Lit(ref _sh[269], _ln[269], ((V)(0.8)), ((V)(0.4)), ((V)(90D)), ((V)(90D)), ((V)(0.2)), ((V)(0.6))), ((V)(900D)), ((V)(500D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("unibun")), Arr(Fn((V _arrowThis995, int _argc988, V t_994, V _a991, V _a992, V _a993, V[] _rest989) => {
MC[] _mc996 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_994, "to", ref _mc996[232], ((V)(300D)), Lit(ref _sh[271], _ln[271], ((V)((-0.12))), ((V)(0.5)))), "fx", ref _mc996[233], ((V)("rainbow")), ((V)("head")), ((V)(5D))), "wait", ref _mc996[234], ((V)(500D))), "to", ref _mc996[235], ((V)(300D)), Lit(ref _sh[270], _ln[270], ((V)(0D)), ((V)(0D)), ((V)(0.8)), ((V)(1D))));
return default;
}, 1, "", true), ((V)("ears")), Fn((V _arrowThis1004, int _argc997, V t_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
MC[] _mc1005 = _mc;
InvokeC(Invoke(t_1003, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[272], _ln[272], ((V)(2.8)), ((V)(0D)), ((V)(1D)), ((V)((-0.05)))), Lit(ref _sh[273], _ln[273], ((V)(0D)), ((V)(2.8)), ((V)(0D)), ((V)(0D))), ((V)("s"))), "fx", ref _mc1005[236], ((V)("spark")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("gumdrop")), Arr(Fn((V _arrowThis1013, int _argc1006, V t_1012, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
return Call(sp_12, V.Undef, t_1012, Lit(ref _sh[274], _ln[274], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1000D)), ((V)(900D)));
}, 1, "", true), ((V)("bounce")), ((V)("wiggle"))));
Call(d_13, V.Undef, ((V)("ember")), Arr(Fn((V _arrowThis1021, int _argc1014, V t_1020, V _a1017, V _a1018, V _a1019, V[] _rest1015) => {
MC[] _mc1022 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_1020, Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)(1000D)), ((V)(900D))), "fx", ref _mc1022[237], ((V)("ember")), ((V)("head")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis1030, int _argc1023, V t_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
MC[] _mc1031 = _mc;
Invoke(InvokeC(t_1029, "to", ref _mc1031[238], ((V)(160D)), Lit(ref _sh[278], _ln[278], ((V)(0.8)))), "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[276], _ln[276], ((V)(40D)), ((V)(40D)), ((V)(1D))), Lit(ref _sh[277], _ln[277], ((V)(4D)), ((V)(4D)), ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true), ((V)("shake"))));
Call(d_13, V.Undef, ((V)("drako")), Arr(Fn((V _arrowThis1039, int _argc1032, V t_1038, V _a1035, V _a1036, V _a1037, V[] _rest1033) => {
Invoke(t_1038, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[279], _ln[279], ((V)(1D))), Lit(ref _sh[280], _ln[280], ((V)((-1D)))), ((V)("s")));
return default;
}, 1, "", true), Fn((V _arrowThis1047, int _argc1040, V t_1046, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
MC[] _mc1048 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1046, "to", ref _mc1048[239], ((V)(300D)), Lit(ref _sh[283], _ln[283], ((V)(0.8)))), "to", ref _mc1048[240], ((V)(150D)), Lit(ref _sh[282], _ln[282], ((V)(0D)), ((V)(0.3))), ((V)("o"))), "fx", ref _mc1048[241], ((V)("dsmoke")), ((V)("nose")), ((V)(3D))), "to", ref _mc1048[242], ((V)(300D)), Lit(ref _sh[281], _ln[281], ((V)(0D)), ((V)(0.6)), ((V)(1D)))), "wait", ref _mc1048[243], ((V)(500D)));
return default;
}, 1, "", true), Fn((V _arrowThis1056, int _argc1049, V t_1055, V _a1052, V _a1053, V _a1054, V[] _rest1050) => {
return Call(sp_12, V.Undef, t_1055, Lit(ref _sh[284], _ln[284], ((V)(1D)), ((V)(0.8)), ((V)(40D)), ((V)(40D)), ((V)(0.6))), ((V)(1000D)), ((V)(700D)));
}, 1, "", true)));
Call(d_13, V.Undef, ((V)("jinni")), Arr(Fn((V _arrowThis1064, int _argc1057, V t_1063, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
MC[] _mc1065 = _mc;
return InvokeC(Call(sp_12, V.Undef, t_1063, Lit(ref _sh[285], _ln[285], ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1400D)), ((V)(1200D))), "fx", ref _mc1065[244], ((V)("jinni")), ((V)("body")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis1073, int _argc1066, V t_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
MC[] _mc1074 = _mc;
InvokeC(InvokeC(t_1072, "to", ref _mc1074[245], ((V)(400D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(12D)), ((V)((-8D)))), Lit(ref _sh[286], _ln[286], ((V)(40D)), ((V)(40D)), ((V)(0.6))))), "wait", ref _mc1074[246], ((V)(1000D)));
return default;
}, 1, "", true), Fn((V _arrowThis1082, int _argc1075, V t_1081, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
MC[] _mc1083 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1081, "to", ref _mc1083[247], ((V)(700D)), Lit(ref _sh[289], _ln[289], ((V)(1D))), ((V)("io"))), "wait", ref _mc1083[248], ((V)(500D))), "to", ref _mc1083[249], ((V)(500D)), Lit(ref _sh[288], _ln[288], ((V)(0D))), ((V)("o"))), "fx", ref _mc1083[250], ((V)("jinni")), ((V)("body")), ((V)(5D))), "to", ref _mc1083[251], ((V)(200D)), Lit(ref _sh[287], _ln[287], ((V)(1D)), ((V)(1D))));
return default;
}, 1, "", true)), Lit(ref _sh[290], _ln[290], Arr(((V)("idle_yawn")))));
Call(d_13, V.Undef, ((V)("cuppy")), Arr(Fn((V _arrowThis1091, int _argc1084, V t_1090, V _a1087, V _a1088, V _a1089, V[] _rest1085) => {
MC[] _mc1092 = _mc;
Invoke(InvokeC(InvokeC(t_1090, "to", ref _mc1092[252], ((V)(200D)), Lit(ref _sh[293], _ln[293], ((V)(0.8)), ((V)(1D)))), "fx", ref _mc1092[253], ((V)("sprinkle")), ((V)("head"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[291], _ln[291], ((V)(6D))), Lit(ref _sh[292], _ln[292], ((V)((-6D)))), ((V)("s")));
return default;
}, 1, "", true), ((V)("wiggle")), Arr(((V)("hops")), ((V)(2D)))));
Call(d_13, V.Undef, ((V)("chip")), Arr(Fn((V _arrowThis1100, int _argc1093, V t_1099, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
MC[] _mc1101 = _mc;
InvokeC(Invoke(t_1099, "osc", ((V)(800D)), ((V)(5D)), Lit(ref _sh[294], _ln[294], ((V)(0.7))), Lit(ref _sh[295], _ln[295], ((V)((-0.7)))), ((V)("l"))), "fx", ref _mc1101[254], ((V)("crumb")), ((V)("body")), ((V)(4D)));
return default;
}, 1, "", true), ((V)("belly")), ((V)("rock"))));
Call(d_13, V.Undef, ((V)("twisty")), Arr(Fn((V _arrowThis1109, int _argc1102, V t_1108, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
MC[] _mc1110 = _mc;
InvokeC(Invoke(InvokeC(t_1108, "to", ref _mc1110[255], ((V)(200D)), Lit(ref _sh[298], _ln[298], ((V)(0.7)), ((V)(1D)))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[296], _ln[296], ((V)(5D)), ((V)(1.4))), Lit(ref _sh[297], _ln[297], ((V)((-5D))), ((V)((-1.4)))), ((V)("s"))), "fx", ref _mc1110[256], ((V)("salt")), ((V)("head")));
return default;
}, 1, "", true), ((V)("giggle")), ((V)("clap"))));
Call(d_13, V.Undef, ((V)("crois")), Arr(Fn((V _arrowThis1118, int _argc1111, V t_1117, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
Invoke(t_1117, "osc", ((V)(2600D)), ((V)(2D)), Lit(ref _sh[299], _ln[299], ((V)(1.6)), ((V)(3D)), ((V)(0.5))), Lit(ref _sh[300], _ln[300], ((V)((-1.6))), ((V)((-3D))), ((V)(0.2))), ((V)("s")));
return default;
}, 1, "", true), ((V)("stretch")), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("maca")), Arr(Fn((V _arrowThis1126, int _argc1119, V t_1125, V _a1122, V _a1123, V _a1124, V[] _rest1120) => {
MC[] _mc1127 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1125, "to", ref _mc1127[257], ((V)(100D)), Lit(ref _sh[305], _ln[305], ((V)(0.12))), ((V)("o"))), "to", ref _mc1127[258], ((V)(140D)), Lit(ref _sh[304], _ln[304], ((V)((-0.06))), ((V)(0.8))), ((V)("o"))), "to", ref _mc1127[259], ((V)(200D)), Lit(ref _sh[303], _ln[303], ((V)(0D)))), "wait", ref _mc1127[260], ((V)(200D))), "to", ref _mc1127[261], ((V)(100D)), Lit(ref _sh[302], _ln[302], ((V)(0.1))), ((V)("o"))), "to", ref _mc1127[262], ((V)(160D)), Lit(ref _sh[301], _ln[301], ((V)(0D))));
return default;
}, 1, "", true), ((V)("wiggle")), ((V)("giggle"))));
Call(d_13, V.Undef, ((V)("puddi")), Arr(Fn((V _arrowThis1135, int _argc1128, V t_1134, V _a1131, V _a1132, V _a1133, V[] _rest1129) => {
MC[] _mc1136 = _mc;
InvokeC(Invoke(t_1134, "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[307], _ln[307], ((V)(0.06)), ((V)(0.4))), Lit(ref _sh[308], _ln[308], ((V)((-0.03))), ((V)((-0.4)))), ((V)("l"))), "to", ref _mc1136[263], ((V)(200D)), Lit(ref _sh[306], _ln[306], ((V)(0.6)), ((V)(1D))));
return default;
}, 1, "", true), ((V)("hum")), ((V)("bounce"))));
Call(d_13, V.Undef, ((V)("mochi")), Arr(Fn((V _arrowThis1144, int _argc1137, V t_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
MC[] _mc1145 = _mc;
InvokeC(InvokeC(InvokeC(t_1143, "to", ref _mc1145[264], ((V)(700D)), Lit(ref _sh[311], _ln[311], ((V)((-0.16))), ((V)(1.6)), ((V)(150D)), ((V)(150D)), ((V)(0.8)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1145[265], ((V)(260D)), Lit(ref _sh[310], _ln[310], ((V)(0.18)), ((V)((-0.6))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc1145[266], ((V)(300D)), Lit(ref _sh[309], _ln[309], ((V)((-0.03)))), ((V)("o")));
return default;
}, 1, "", true), ((V)("bounce")), ((V)("giggle"))));
Call(d_13, V.Undef, ((V)("cakey")), Arr(Fn((V _arrowThis1153, int _argc1146, V t_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1154 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1152, "to", ref _mc1154[267], ((V)(400D)), Lit(ref _sh[314], _ln[314], ((V)(0.9)), ((V)((-0.1))))), "to", ref _mc1154[268], ((V)(500D)), Lit(ref _sh[313], _ln[313], ((V)(0D)), ((V)(0.25)), ((V)(0.5)), ((V)(0.1))), ((V)("o"))), "to", ref _mc1154[269], ((V)(300D)), Lit(ref _sh[312], _ln[312], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0.8)), ((V)(1D)))), "wait", ref _mc1154[270], ((V)(400D)));
return default;
}, 1, "", true), Arr(((V)("twirl")), ((V)(1D))), ((V)("hum"))));
Call(d_13, V.Undef, ((V)("sugarplum")), Arr(Fn((V _arrowThis1162, int _argc1155, V t_1161, V _a1158, V _a1159, V _a1160, V[] _rest1156) => {
MC[] _mc1163 = _mc;
InvokeC(Invoke(InvokeC(t_1161, "to", ref _mc1163[271], ((V)(400D)), Lit(ref _sh[317], _ln[317], ((V)(110D)), ((V)((-2D))), ((V)(1D)), ((V)(0.4)), ((V)(5D))), ((V)("o"))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[315], _ln[315], ((V)((-3D)))), Lit(ref _sh[316], _ln[316], ((V)(3D))), ((V)("s"))), "fx", ref _mc1163[272], ((V)("spark")), ((V)("pawR")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("curtsy")), Arr(((V)("twirl")), ((V)((-1D))))));
Call(d_13, V.Undef, ((V)("gourdy")), Arr(Fn((V _arrowThis1171, int _argc1164, V t_1170, V _a1167, V _a1168, V _a1169, V[] _rest1165) => {
Invoke(t_1170, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[318], _ln[318], ((V)(7D)), ((V)(1.6))), Lit(ref _sh[319], _ln[319], ((V)((-7D))), ((V)((-1.6)))), ((V)("s")));
return default;
}, 1, "", true), ((V)("hum")), ((V)("bounce"))));
Call(d_13, V.Undef, ((V)("batty")), Arr(Fn((V _arrowThis1179, int _argc1172, V t_1178, V _a1175, V _a1176, V _a1177, V[] _rest1173) => {
MC[] _mc1180 = _mc;
InvokeC(InvokeC(t_1178, "to", ref _mc1180[273], ((V)(400D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(14D)), ((V)((-2D)))), Lit(ref _sh[320], _ln[320], ((V)(36D)), ((V)(36D)), ((V)(0.5)), ((V)(0.8))))), "wait", ref _mc1180[274], ((V)(1400D)));
return default;
}, 1, "", true), ((V)("flap")), ((V)("ears"))));
Call(d_13, V.Undef, ((V)("kernel")), Arr(Fn((V _arrowThis1188, int _argc1181, V t_1187, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
MC[] _mc1189 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1187, "to", ref _mc1189[275], ((V)(300D)), Lit(ref _sh[324], _ln[324], ((V)(0.12)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1189[276], ((V)(140D)), Lit(ref _sh[323], _ln[323], ((V)((-0.12))), ((V)(9D)), ((V)(1D)), ((V)(0.6)), ((V)(120D)), ((V)(120D))), ((V)("o"))), "fx", ref _mc1189[277], ((V)("crumb")), ((V)("head")), ((V)(4D))), "to", ref _mc1189[278], ((V)(260D)), Lit(ref _sh[322], _ln[322], ((V)(0D)), ((V)(0.08)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc1189[279], ((V)(300D)), Lit(ref _sh[321], _ln[321], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(0.6))));
return default;
}, 1, "", true), Fn((V _arrowThis1197, int _argc1190, V t_1196, V _a1193, V _a1194, V _a1195, V[] _rest1191) => {
Invoke(t_1196, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[325], _ln[325], ((V)(1D)), ((V)(2D)), ((V)(0D))), Lit(ref _sh[326], _ln[326], ((V)((-1D))), ((V)(0D)), ((V)(2D))), ((V)("s")));
return default;
}, 1, "", true), ((V)("giggle"))));
Call(d_13, V.Undef, ((V)("hexie")), Arr(Fn((V _arrowThis1205, int _argc1198, V t_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1206 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1204, "to", ref _mc1206[280], ((V)(300D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-18D)))), Lit(ref _sh[328], _ln[328], ((V)(120D)), ((V)(8D)))), ((V)("o"))), "wait", ref _mc1206[281], ((V)(300D))), "fx", ref _mc1206[282], ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc1206[283], ((V)(300D)), Lit(ref _sh[327], _ln[327], ((V)(1D)), ((V)(1D)))), "wait", ref _mc1206[284], ((V)(400D)));
return default;
}, 1, "", true), Arr(((V)("scratch")), ((V)(1D))), Arr(((V)("twirl")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("mumbles")), Arr(Fn((V _arrowThis1214, int _argc1207, V t_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
MC[] _mc1215 = _mc;
Invoke(InvokeC(t_1213, "to", ref _mc1215[285], ((V)(600D)), Lit(ref _sh[331], _ln[331], ((V)(88D)), ((V)(88D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.6)), ((V)(0.25))), ((V)("io"))), "osc", ((V)(1400D)), ((V)(2D)), Lit(ref _sh[329], _ln[329], ((V)(1.2))), Lit(ref _sh[330], _ln[330], ((V)((-1.2)))), ((V)("s")));
return default;
}, 1, "", true), ((V)("stretch")), ((V)("giggle"))));
Call(d_13, V.Undef, ((V)("hocus")), Arr(Fn((V _arrowThis1223, int _argc1216, V t_1222, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
MC[] _mc1224 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1222, "to", ref _mc1224[286], ((V)(400D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-4D)))), Lit(ref _sh[332], _ln[332], ((V)(50D)), ((V)(0.6)), ((V)(0.3))))), "fx", ref _mc1224[287], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc1224[288], ((V)(800D))), "fx", ref _mc1224[289], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "", true), ((V)("bow")), Arr(((V)("twirl")), ((V)(1D)))));
Call(d_13, V.Undef, ((V)("countsquishula")), Arr(Fn((V _arrowThis1232, int _argc1225, V t_1231, V _a1228, V _a1229, V _a1230, V[] _rest1226) => {
MC[] _mc1233 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1231, "to", ref _mc1233[290], ((V)(300D)), Call(o_11, V.Undef, Call(hand_9, V.Undef, ((V)((-1D))), ((V)((-6D))), ((V)((-10D)))), Lit(ref _sh[334], _ln[334], ((V)(90D)), ((V)((-1.2))), ((V)((-5D))))), ((V)("o"))), "wait", ref _mc1233[291], ((V)(500D))), "to", ref _mc1233[292], ((V)(300D)), Lit(ref _sh[333], _ln[333], ((V)(1D)), ((V)(0.2)), ((V)(1D)))), "wait", ref _mc1233[293], ((V)(500D)));
return default;
}, 1, "", true), ((V)("bow")), Fn((V _arrowThis1241, int _argc1234, V t_1240, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {
MC[] _mc1242 = _mc;
Invoke(InvokeC(t_1240, "to", ref _mc1242[294], ((V)(300D)), Call(o_11, V.Undef, Call(both_10, V.Undef, ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[337], _ln[337], ((V)(40D)), ((V)(40D)), ((V)(1D)), ((V)(1D)), ((V)(0.4)), ((V)(0.12)))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[335], _ln[335], ((V)(0.03)), ((V)(0.6))), Lit(ref _sh[336], _ln[336], ((V)(0D)), ((V)(0.3))), ((V)("o")));
return default;
}, 1, "", true)));
return default;
}, 1, "", false));
        }
    }
}
