// house-water-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_water_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(109);
_mc = NewMC(170);
_sh = new Shape[355];
_ln = new string[][] {
new string[] { "wag" },
new string[] { "wag" },
new string[] { "a", "b", "f" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "curl" },
new string[] { "curl" },
new string[] { "curl" },
new string[] { "a", "b", "f" },
new string[] { "tongue" },
new string[] { "tongue", "hRy" },
new string[] { "tongue", "hRy" },
new string[] { "armR", "close" },
new string[] { "k", "s" },
new string[] { "earL", "earR" },
new string[] { "wag", "lift" },
new string[] { "wag", "lift" },
new string[] { "hap", "smile", "open" },
new string[] { "k", "s" },
new string[] { "curl" },
new string[] { "f" },
new string[] { "curl", "sq", "close", "armL", "armR", "lift" },
new string[] { "k", "s" },
new string[] { "tilt", "wag" },
new string[] { "tilt", "wag" },
new string[] { "hap", "smile", "open" },
new string[] { "k", "s" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "sw", "s" },
new string[] { "puff" },
new string[] { "f" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "k", "s" },
new string[] { "blush" },
new string[] { "f" },
new string[] { "armL", "armR", "blush", "sq", "close" },
new string[] { "k", "s" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "sk", "close", "smile", "sq" },
new string[] { "k", "s" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "a", "b" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "k", "s" },
new string[] { "htilt" },
new string[] { "f" },
new string[] { "sqz" },
new string[] { "armR", "close", "htilt", "pitch" },
new string[] { "k", "s" },
new string[] { "x" },
new string[] { "x" },
new string[] { "armL", "armR", "smile", "close" },
new string[] { "k", "s" },
new string[] { "sq", "puff" },
new string[] { "sq", "puff" },
new string[] { "sw", "s" },
new string[] { "armR", "hap", "smile", "ly" },
new string[] { "s" },
new string[] { "puff", "open" },
new string[] { "puff", "sq" },
new string[] { "sw", "s" },
new string[] { "glow" },
new string[] { "glow", "wide", "hap" },
new string[] { "sw", "s" },
new string[] { "zap" },
new string[] { "zap" },
new string[] { "a", "b" },
new string[] { "sqz" },
new string[] { "zap", "x", "sqz" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "x", "wide" },
new string[] { "k", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sw", "s" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "sw", "s" },
new string[] { "s" },
new string[] { "spout" },
new string[] { "a" },
new string[] { "spout", "glow" },
new string[] { "spout" },
new string[] { "sw", "k", "s" },
new string[] { "sq", "sk", "close", "smile" },
new string[] { "sw", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sw", "s" },
new string[] { "tilt", "turn" },
new string[] { "tilt", "turn" },
new string[] { "sw", "s" },
new string[] { "fw" },
new string[] { "fw" },
new string[] { "a", "b" },
new string[] { "fw", "smile", "hap" },
new string[] { "sw", "k", "s" },
new string[] { "split" },
new string[] { "split" },
new string[] { "a", "b" },
new string[] { "split", "shuf", "hap" },
new string[] { "sw", "k", "s" },
new string[] { "melt", "close", "smile" },
new string[] { "sw", "s" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "a", "b" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "sw", "k", "s" },
new string[] { "slurp" },
new string[] { "a" },
new string[] { "slurp", "sqz" },
new string[] { "slurp", "sqz" },
new string[] { "sw", "k", "s" },
new string[] { "armR", "smile" },
new string[] { "armR" },
new string[] { "sw", "s" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "a", "b" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "sw", "k", "s" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "sw", "s" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "hap", "smile", "sqz" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "sw", "k", "s", "ws" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "open" },
new string[] { "open" },
new string[] { "sw", "s" },
new string[] { "blo" },
new string[] { "f" },
new string[] { "blo", "puff" },
new string[] { "blo", "puff", "lift" },
new string[] { "sw", "k", "s" },
new string[] { "hid", "nk" },
new string[] { "hid" },
new string[] { "sw", "s" },
new string[] { "osp" },
new string[] { "osp" },
new string[] { "a", "b" },
new string[] { "ow", "osp", "hap" },
new string[] { "ojt", "ink", "sq" },
new string[] { "ink" },
new string[] { "ojt", "sq" },
new string[] { "sw", "k", "s", "ws" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "a", "b" },
new string[] { "tlf", "tsw" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "tlf" },
new string[] { "sw", "k", "s" },
new string[] { "glow", "hsw" },
new string[] { "glow" },
new string[] { "glow" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "sw", "s", "ws" },
new string[] { "crw" },
new string[] { "crw" },
new string[] { "a", "b" },
new string[] { "crw" },
new string[] { "crs" },
new string[] { "crs" },
new string[] { "crw" },
new string[] { "sw", "k", "s" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "sw", "s" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "a", "b" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "sw", "k", "s" },
new string[] { "sqz", "mw", "frown" },
new string[] { "sw", "s" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "a", "b", "f" },
new string[] { "fzz", "sqz" },
new string[] { "sw", "k", "s" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "a", "b" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sw", "k", "s" },
new string[] { "blush", "lfl", "smile" },
new string[] { "sw", "s" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "a", "b" },
new string[] { "wfl", "wsp", "brf" },
new string[] { "sw", "k", "s" },
new string[] { "wfl" },
new string[] { "a" },
new string[] { "wfl" },
new string[] { "sw", "k", "s" },
new string[] { "s" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "armL", "armR", "smile", "blush" },
new string[] { "s" },
new string[] { "tfl", "wfl" },
new string[] { "tfl" },
new string[] { "tfl" },
new string[] { "a", "b", "f" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "wfl", "armL", "armR" },
new string[] { "k", "s" },
new string[] { "msh", "mfl" },
new string[] { "msh" },
new string[] { "mfl" },
new string[] { "a", "b", "f" },
new string[] { "mfl", "open", "puff" },
new string[] { "mfl", "open", "puff" },
new string[] { "k", "s" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "sk", "close" },
new string[] { "s" },
new string[] { "tfl" },
new string[] { "tfl" },
new string[] { "tfl" },
new string[] { "a", "b", "f" },
new string[] { "tfl", "tsw" },
new string[] { "k", "s" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "a", "b" },
new string[] { "k", "s" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "a", "b" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "sw", "k", "s" },
new string[] { "blm" },
new string[] { "f" },
new string[] { "blm", "lfl" },
new string[] { "k", "s" },
new string[] { "flL", "tw" },
new string[] { "flR", "tw" },
new string[] { "a", "b" },
new string[] { "flL", "flR" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "flL", "flR" },
new string[] { "k", "s" },
new string[] { "gho", "flr" },
new string[] { "sw", "s" },
new string[] { "wfl" },
new string[] { "a" },
new string[] { "wfl", "wsp", "lift" },
new string[] { "sw", "k", "s" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "a", "b", "f" },
new string[] { "fzz" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz" },
new string[] { "k", "s" },
new string[] { "s" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "a", "b" },
new string[] { "jig", "hap" },
new string[] { "sw", "k", "s" },
new string[] { "cfl" },
new string[] { "cfl" },
new string[] { "a", "f" },
new string[] { "cfl", "sqz", "smile" },
new string[] { "cfl", "wide", "open" },
new string[] { "k", "s" },
new string[] { "wsp", "tsw" },
new string[] { "tsw" },
new string[] { "a", "b" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "k", "s" },
new string[] { "glo", "gwh" },
new string[] { "sw", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sw", "s" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sw", "s" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "sw", "s" },
new string[] { "lean", "tilt", "smile" },
new string[] { "sw", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sw", "s" },
new string[] { "sq", "x" },
new string[] { "sq", "x" },
new string[] { "sw", "s" },
new string[] { "sq", "smile", "close" },
new string[] { "sw", "s" },
new string[] { "open", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "sw", "s" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "smile" },
new string[] { "s" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "sw", "s" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "a", "b" },
new string[] { "armL", "armR", "hLx", "hRx" },
new string[] { "k", "s" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "sw", "s" },
new string[] { "curl" },
new string[] { "s" },
new string[] { "armL", "armR", "hLy", "hRy", "open" },
new string[] { "armL", "armR", "hLy", "hRy", "open" },
new string[] { "s" },
new string[] { "s" },
new string[] { "armL", "close", "smile" },
new string[] { "s" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[108]), ref _mc[169], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc873 = _mc;
V waterBuild_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V PROF_14 = default;
V sp_15 = default;
V bk_16 = default;
V W_17 = default;
V ears_18 = default;
V spray_19 = default;
V C_20 = default;
if (_self2.IsNullish) _self2 = GlobalV;
{ V _t21 = H_9;
if (_t21.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t21));
{ V _t22 = Get(_t21, "waterBuild");
waterBuild_10 = _t22; }
{ V _t23 = Get(_t21, "hand");
hand_11 = _t23; }
{ V _t24 = Get(_t21, "both");
both_12 = _t24; }
{ V _t25 = Get(_t21, "o");
o_13 = _t25; }
{ V _t26 = Get(_t21, "PROF");
PROF_14 = _t26; } }
sp_15 = Fn((V _arrowThis37, int _argc27, V t_33, V v_34, V d_35, V hold_36, V[] _rest28) => {
MC[] _mc48 = _mc;
V b_38 = default;
b_38 = NewObj(0).V;
InvokeC(Object_keys(v_34), "forEach", ref _mc48[0], Fn((V _arrowThis46, int _argc39, V k_45, V _a42, V _a43, V _a44, V[] _rest40) => {
IC[] _ic47 = _ic;
return SetK(b_38, k_45, (!GetK(GetC(t_33, "B", ref _ic47[3]), k_45).IsNullish ? GetK(GetC(t_33, "B", ref _ic47[2]), k_45) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_33, "to", ref _mc48[1], ((V)((ToNum((d_35 is var _t51 && Truthy(_t51) ? _t51 : ((V)(700D)))) * 0.4))), v_34, ((V)("o"))), "wait", ref _mc48[2], (hold_36 is var _t50 && Truthy(_t50) ? _t50 : ((V)(300D)))), "to", ref _mc48[3], ((V)((ToNum((d_35 is var _t49 && Truthy(_t49) ? _t49 : ((V)(700D)))) * 0.6))), b_38, ((V)("io")));
return t_33;
return default;
}, 4, "", true);
bk_16 = Fn((V _arrowThis60, int _argc52, V t_58, V d_59, V _a56, V _a57, V[] _rest53) => {
MC[] _mc62 = _mc;
return InvokeC(t_58, "back", ref _mc62[4], (d_59 is var _t61 && Truthy(_t61) ? _t61 : ((V)(420D))));
}, 2, "", true);
W_17 = Fn((V _arrowThis71, int _argc63, V a_69, V b_70, V _a67, V _a68, V[] _rest64) => {
return Lit(ref _sh[2], _ln[2], Lit(ref _sh[0], _ln[0], a_69), Lit(ref _sh[1], _ln[1], ((V)((-ToNum(a_69))))), (b_70 is var _t72 && Truthy(_t72) ? _t72 : NewObj(0).V));
}, 2, "", true);
ears_18 = Fn((V _arrowThis81, int _argc73, V t_79, V n_80, V _a77, V _a78, V[] _rest74) => {
MC[] _mc85 = _mc;
{
double i_82 = 0;
i_82 = 0D;
while (true) {
if (!(Lt(((V)(i_82)), (n_80 is var _t84 && Truthy(_t84) ? _t84 : ((V)(2D)))))) break;
InvokeC(InvokeC(t_79, "to", ref _mc85[5], ((V)(110D)), Lit(ref _sh[4], _ln[4], ((V)((-14D))), ((V)(14D))), ((V)("o"))), "to", ref _mc85[6], ((V)(130D)), Lit(ref _sh[3], _ln[3], ((V)(10D)), ((V)((-10D)))));
i_82++;
}
}
return InvokeC(t_79, "to", ref _mc85[7], ((V)(140D)), Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)(0D))));
return default;
}, 2, "", true);
spray_19 = Fn((V _arrowThis95, int _argc86, V t_92, V w_93, V n_94, V _a91, V[] _rest87) => {
MC[] _mc98 = _mc;
return InvokeC(t_92, "fx", ref _mc98[8], ((V)("splash")), (w_93 is var _t96 && Truthy(_t96) ? _t96 : ((V)("body"))), (n_94 is var _t97 && Truthy(_t97) ? _t97 : ((V)(6D))));
}, 3, "", true);
C_20 = NewObj(81).Put("mittens", Lit(ref _sh[14], _ln[14], Lit(ref _sh[9], _ln[9], Lit(ref _sh[6], _ln[6], ((V)(0.6))), Lit(ref _sh[7], _ln[7], ((V)(0.2))), Lit(ref _sh[8], _ln[8], ((V)(0.9)))), Fn((V _arrowThis106, int _argc99, V t_105, V _a102, V _a103, V _a104, V[] _rest100) => {
MC[] _mc107 = _mc;
InvokeC(Invoke(InvokeC(t_105, "to", ref _mc107[9], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-13D)))), Lit(ref _sh[13], _ln[13], ((V)(32D)), ((V)(0.7))))), "osc", ((V)(1600D)), ((V)(5D)), Lit(ref _sh[11], _ln[11], ((V)(0.6)), ((V)((-15D)))), Lit(ref _sh[12], _ln[12], ((V)(0.1)), ((V)((-12D)))), ((V)("s"))), "to", ref _mc107[10], ((V)(300D)), Lit(ref _sh[10], _ln[10], ((V)(0D))));
Call(bk_16, V.Undef, t_105);
return default;
}, 1, "s", true))).Put("biscuit", Lit(ref _sh[19], _ln[19], Call(W_17, V.Undef, ((V)(28D)), Lit(ref _sh[15], _ln[15], ((V)((-10D))), ((V)((-10D))))), Fn((V _arrowThis115, int _argc108, V t_114, V _a111, V _a112, V _a113, V[] _rest109) => {
MC[] _mc117 = _mc;
IC[] _ic116 = _ic;
Invoke(InvokeC(t_114, "to", ref _mc117[11], ((V)(200D)), Lit(ref _sh[18], _ln[18], ((V)(1D)), ((V)(1D)), ((V)(0.4)))), "osc", ((V)(1500D)), ((V)(8D)), Lit(ref _sh[16], _ln[16], ((V)(28D)), Add(GetC(GetC(t_114, "B", ref _ic116[4]), "lift", ref _ic116[5]), ((V)(0.6)))), Lit(ref _sh[17], _ln[17], ((V)((-28D))), GetC(GetC(t_114, "B", ref _ic116[6]), "lift", ref _ic116[7])), ((V)("o")));
Call(spray_19, V.Undef, t_114, ((V)("sideR")), ((V)(8D)));
Call(bk_16, V.Undef, t_114);
return default;
}, 1, "s", true))).Put("prickle", Lit(ref _sh[23], _ln[23], Lit(ref _sh[21], _ln[21], Lit(ref _sh[20], _ln[20], ((V)(0.3)))), Fn((V _arrowThis125, int _argc118, V t_124, V _a121, V _a122, V _a123, V[] _rest119) => {
MC[] _mc127 = _mc;
IC[] _ic126 = _ic;
Call(sp_15, V.Undef, t_124, Lit(ref _sh[22], _ln[22], ((V)(1D)), Add(GetC(GetC(t_124, "B", ref _ic126[8]), "sq", ref _ic126[9]), ((V)(0.14))), ((V)(1D)), ((V)((-10D))), ((V)((-10D))), Add(GetC(GetC(t_124, "B", ref _ic126[10]), "lift", ref _ic126[11]), ((V)(2D)))), ((V)(1600D)), ((V)(1600D)));
InvokeC(t_124, "fx", ref _mc127[12], ((V)("bubble")), ((V)("head")), ((V)(2D)));
return default;
}, 1, "s", true))).Put("truffle", Lit(ref _sh[27], _ln[27], Call(W_17, V.Undef, ((V)(20D))), Fn((V _arrowThis135, int _argc128, V t_134, V _a131, V _a132, V _a133, V[] _rest129) => {
MC[] _mc136 = _mc;
Invoke(InvokeC(t_134, "to", ref _mc136[13], ((V)(300D)), Lit(ref _sh[26], _ln[26], ((V)(1D)), ((V)(1D)), ((V)(0.4)))), "osc", ((V)(1400D)), ((V)(6D)), Lit(ref _sh[24], _ln[24], ((V)(4D)), ((V)(22D))), Lit(ref _sh[25], _ln[25], ((V)((-4D))), ((V)((-22D)))), ((V)("s")));
Call(spray_19, V.Undef, t_134, ((V)("body")), ((V)(6D)));
Call(bk_16, V.Undef, t_134);
return default;
}, 1, "s", true))).Put("ribbit", Lit(ref _sh[30], _ln[30], ((V)("glide")), Fn((V _arrowThis144, int _argc137, V t_143, V _a140, V _a141, V _a142, V[] _rest138) => {
MC[] _mc148 = _mc;
IC[] _ic147 = _ic;
{
double i_145 = 0;
i_145 = 0D;
while (true) {
if (!((i_145 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_143, "to", ref _mc148[14], ((V)(120D)), Lit(ref _sh[29], _ln[29], Add(GetC(GetC(t_143, "B", ref _ic147[16]), "lift", ref _ic147[17]), ((V)(3D))), ((V)((ToNum(GetC(GetC(t_143, "B", ref _ic147[18]), "sq", ref _ic147[19])) - 0.06))), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc148[15], ((V)(160D)), Lit(ref _sh[28], _ln[28], GetC(GetC(t_143, "B", ref _ic147[12]), "lift", ref _ic147[13]), Add(GetC(GetC(t_143, "B", ref _ic147[14]), "sq", ref _ic147[15]), ((V)(0.04)))), ((V)("i"))), "fx", ref _mc148[16], ((V)("splash")), ((V)("body")), ((V)(4D)));
i_145++;
}
}
Call(bk_16, V.Undef, t_143);
return default;
}, 1, "s", true))).Put("nibbles", Lit(ref _sh[35], _ln[35], Lit(ref _sh[32], _ln[32], Lit(ref _sh[31], _ln[31], ((V)(0.7)))), Fn((V _arrowThis156, int _argc149, V t_155, V _a152, V _a153, V _a154, V[] _rest150) => {
MC[] _mc157 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_155, "to", ref _mc157[17], ((V)(400D)), Lit(ref _sh[34], _ln[34], ((V)(1D)))), "wait", ref _mc157[18], ((V)(400D))), "to", ref _mc157[19], ((V)(200D)), Lit(ref _sh[33], _ln[33], ((V)(0D)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc157[20], ((V)("gush")), ((V)("mouth")), ((V)(3D))), "fx", ref _mc157[21], ((V)("bubble")), ((V)("mouth")), ((V)(2D)));
Call(bk_16, V.Undef, t_155);
return default;
}, 1, "s", true))).Put("quill", Lit(ref _sh[39], _ln[39], Lit(ref _sh[37], _ln[37], Lit(ref _sh[36], _ln[36], ((V)(0.7)))), Fn((V _arrowThis165, int _argc158, V t_164, V _a161, V _a162, V _a163, V[] _rest159) => {
IC[] _ic166 = _ic;
return Call(sp_15, V.Undef, t_164, Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[38], _ln[38], ((V)(40D)), ((V)(40D)), ((V)(1D)), Add(GetC(GetC(t_164, "B", ref _ic166[20]), "sq", ref _ic166[21]), ((V)(0.04))), ((V)(0.6)))), ((V)(1400D)), ((V)(1200D)));
}, 1, "s", true))).Put("waffles", Lit(ref _sh[43], _ln[43], Call(W_17, V.Undef, ((V)(22D))), Fn((V _arrowThis174, int _argc167, V t_173, V _a170, V _a171, V _a172, V[] _rest168) => {
MC[] _mc176 = _mc;
IC[] _ic175 = _ic;
Invoke(InvokeC(t_173, "to", ref _mc176[22], ((V)(700D)), Lit(ref _sh[42], _ln[42], Add(GetC(GetC(t_173, "B", ref _ic175[22]), "sk", ref _ic175[23]), ((V)(3D))), ((V)(0.9)), ((V)(1D)), Add(GetC(GetC(t_173, "B", ref _ic175[24]), "sq", ref _ic175[25]), ((V)(0.08)))), ((V)("s"))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[40], _ln[40], ((V)(16D))), Lit(ref _sh[41], _ln[41], ((V)((-16D)))), ((V)("s")));
Call(bk_16, V.Undef, t_173, ((V)(600D)));
return default;
}, 1, "s", true))).Put("poppy", Lit(ref _sh[49], _ln[49], Lit(ref _sh[46], _ln[46], Lit(ref _sh[44], _ln[44], ((V)((-18D))), ((V)(16D))), Lit(ref _sh[45], _ln[45], ((V)(16D)), ((V)((-18D))))), Fn((V _arrowThis184, int _argc177, V t_183, V _a180, V _a181, V _a182, V[] _rest178) => {
MC[] _mc188 = _mc;
IC[] _ic187 = _ic;
{
double i_185 = 0;
i_185 = 0D;
while (true) {
if (!((i_185 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_183, "to", ref _mc188[23], ((V)(140D)), Lit(ref _sh[48], _ln[48], Add(GetC(GetC(t_183, "B", ref _ic187[30]), "lift", ref _ic187[31]), ((V)(3D))), ((V)((ToNum(GetC(GetC(t_183, "B", ref _ic187[32]), "sq", ref _ic187[33])) - 0.06))), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc188[24], ((V)(160D)), Lit(ref _sh[47], _ln[47], GetC(GetC(t_183, "B", ref _ic187[26]), "lift", ref _ic187[27]), Add(GetC(GetC(t_183, "B", ref _ic187[28]), "sq", ref _ic187[29]), ((V)(0.04)))), ((V)("i"))), "fx", ref _mc188[25], ((V)("splash")), ((V)("body")), ((V)(4D)));
i_185++;
}
}
Call(bk_16, V.Undef, t_183);
return default;
}, 1, "s", true))).Put("duchess", Lit(ref _sh[54], _ln[54], Lit(ref _sh[51], _ln[51], Lit(ref _sh[50], _ln[50], ((V)(8D)))), Fn((V _arrowThis196, int _argc189, V t_195, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc198 = _mc;
IC[] _ic197 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_195, "to", ref _mc198[26], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[53], _ln[53], ((V)(34D)), ((V)(0.7)), ((V)(8D)), Add(GetC(GetC(t_195, "B", ref _ic197[34]), "pitch", ref _ic197[35]), ((V)(0.12)))))), "wait", ref _mc198[27], ((V)(1200D))), "to", ref _mc198[28], ((V)(300D)), Lit(ref _sh[52], _ln[52], ((V)(0.5)))), "fx", ref _mc198[29], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_195);
return default;
}, 1, "s", true))).Put("mamapaws", Lit(ref _sh[58], _ln[58], Call(W_17, V.Undef, ((V)(14D))), Fn((V _arrowThis206, int _argc199, V t_205, V _a202, V _a203, V _a204, V[] _rest200) => {
MC[] _mc207 = _mc;
Invoke(InvokeC(InvokeC(t_205, "to", ref _mc207[30], ((V)(600D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(12D)), ((V)(1D))), Lit(ref _sh[57], _ln[57], ((V)(18D)), ((V)(18D)), ((V)(1D)), ((V)(0.6))))), "fx", ref _mc207[31], ((V)("heart")), ((V)("head"))), "osc", ((V)(1400D)), ((V)(2D)), Lit(ref _sh[55], _ln[55], ((V)(0.8))), Lit(ref _sh[56], _ln[56], ((V)((-0.8)))), ((V)("s")));
Call(bk_16, V.Undef, t_205, ((V)(600D)));
return default;
}, 1, "s", true))).Put("nimbo", Lit(ref _sh[61], _ln[61], ((V)("float")), Fn((V _arrowThis215, int _argc208, V t_214, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc217 = _mc;
IC[] _ic216 = _ic;
InvokeC(InvokeC(Invoke(InvokeC(t_214, "fx", ref _mc217[32], ((V)("drop")), ((V)("body")), ((V)(4D))), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[59], _ln[59], Add(GetC(GetC(t_214, "B", ref _ic216[36]), "sq", ref _ic216[37]), ((V)(0.06))), ((V)(0.4))), Lit(ref _sh[60], _ln[60], GetC(GetC(t_214, "B", ref _ic216[38]), "sq", ref _ic216[39]), ((V)(0D))), ((V)("s"))), "fx", ref _mc217[33], ((V)("drop")), ((V)("body")), ((V)(4D))), "fx", ref _mc217[34], ((V)("drop")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_214);
return default;
}, 1, "s", true))).Put("lumi", Lit(ref _sh[63], _ln[63], Fn((V _arrowThis225, int _argc218, V t_224, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc226 = _mc;
InvokeC(InvokeC(InvokeC(t_224, "to", ref _mc226[35], ((V)(500D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-10D)))), Lit(ref _sh[62], _ln[62], ((V)(80D)), ((V)(0.6)), ((V)(1D)), ((V)((-0.6))))), ((V)("io"))), "fx", ref _mc226[36], ((V)("spark")), ((V)("head")), ((V)(4D))), "wait", ref _mc226[37], ((V)(1200D)));
Call(bk_16, V.Undef, t_224, ((V)(500D)));
return default;
}, 1, "s", true))).Put("bubbly", Lit(ref _sh[66], _ln[66], ((V)("float")), Fn((V _arrowThis234, int _argc227, V t_233, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc238 = _mc;
IC[] _ic237 = _ic;
{
double i_235 = 0;
i_235 = 0D;
while (true) {
if (!((i_235 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_233, "to", ref _mc238[38], ((V)(300D)), Lit(ref _sh[65], _ln[65], ((V)(0.6)), Add(GetC(GetC(t_233, "B", ref _ic237[40]), "sq", ref _ic237[41]), ((V)(0.05))))), "to", ref _mc238[39], ((V)(200D)), Lit(ref _sh[64], _ln[64], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc238[40], ((V)(((i_235 == 2D) ? "bigbubble" : "bubble"))), ((V)("mouth")), ((V)(2D)));
i_235++;
}
}
Call(bk_16, V.Undef, t_233);
return default;
}, 1, "s", true))).Put("twinkle", Lit(ref _sh[69], _ln[69], ((V)("float")), Fn((V _arrowThis246, int _argc239, V t_245, V _a242, V _a243, V _a244, V[] _rest240) => {
MC[] _mc247 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_245, "to", ref _mc247[41], ((V)(300D)), Lit(ref _sh[68], _ln[68], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc247[42], ((V)("spark")), ((V)("body")), ((V)(6D))), "wait", ref _mc247[43], ((V)(900D))), "to", ref _mc247[44], ((V)(500D)), Lit(ref _sh[67], _ln[67], ((V)(0D))));
Call(bk_16, V.Undef, t_245);
return default;
}, 1, "s", true))).Put("zappi", Lit(ref _sh[78], _ln[78], Lit(ref _sh[72], _ln[72], Lit(ref _sh[70], _ln[70], ((V)(0.8))), Lit(ref _sh[71], _ln[71], ((V)(0.3)))), Fn((V _arrowThis255, int _argc248, V t_254, V _a251, V _a252, V _a253, V[] _rest249) => {
MC[] _mc256 = _mc;
InvokeC(InvokeC(InvokeC(Invoke(InvokeC(t_254, "to", ref _mc256[45], ((V)(80D)), Lit(ref _sh[77], _ln[77], ((V)(1D)), ((V)(0.5)), ((V)(1D))), ((V)("o"))), "osc", ((V)(420D)), ((V)(4D)), Lit(ref _sh[75], _ln[75], ((V)((-0.5)))), Lit(ref _sh[76], _ln[76], ((V)(0.5))), ((V)("l"))), "fx", ref _mc256[46], ((V)("spark")), ((V)("body")), ((V)(6D))), "to", ref _mc256[47], ((V)(300D)), Lit(ref _sh[74], _ln[74], ((V)(0D)), ((V)(0D)), ((V)(0.6)))), "to", ref _mc256[48], ((V)(300D)), Lit(ref _sh[73], _ln[73], ((V)(0D))));
Call(bk_16, V.Undef, t_254);
return default;
}, 1, "s", true))).Put("plip", Lit(ref _sh[81], _ln[81], ((V)("bob")), Fn((V _arrowThis264, int _argc257, V t_263, V _a260, V _a261, V _a262, V[] _rest258) => {
MC[] _mc266 = _mc;
IC[] _ic265 = _ic;
InvokeC(Invoke(t_263, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[79], _ln[79], Add(GetC(GetC(t_263, "B", ref _ic265[42]), "sq", ref _ic265[43]), ((V)(0.08)))), Lit(ref _sh[80], _ln[80], ((V)((ToNum(GetC(GetC(t_263, "B", ref _ic265[44]), "sq", ref _ic265[45])) - 0.03)))), ((V)("o"))), "fx", ref _mc266[49], ((V)("drop")), ((V)("head")), ((V)(4D)));
Call(bk_16, V.Undef, t_263);
return default;
}, 1, "s", true))).Put("breeze", Lit(ref _sh[84], _ln[84], ((V)("float")), Fn((V _arrowThis274, int _argc267, V t_273, V _a270, V _a271, V _a272, V[] _rest268) => {
MC[] _mc275 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_273, "to", ref _mc275[50], ((V)(500D)), Lit(ref _sh[83], _ln[83], ((V)(0.8)), ((V)(0D)))), "to", ref _mc275[51], ((V)(500D)), Lit(ref _sh[82], _ln[82], ((V)(0D)), ((V)(0.35))), ((V)("o"))), "fx", ref _mc275[52], ((V)("gust")), ((V)("head"))), "fx", ref _mc275[53], ((V)("splash")), ((V)("mouth")), ((V)(6D)));
Call(bk_16, V.Undef, t_273);
return default;
}, 1, "s", true))).Put("dusty", Lit(ref _sh[85], _ln[85], Fn((V _arrowThis283, int _argc276, V t_282, V _a279, V _a280, V _a281, V[] _rest277) => {
MC[] _mc284 = _mc;
InvokeC(Call(ears_18, V.Undef, t_282, ((V)(3D))), "fx", ref _mc284[54], ((V)("dust")), ((V)("body")), ((V)(4D)));
Call(bk_16, V.Undef, t_282);
return default;
}, 1, "s", true))).Put("aurora", Lit(ref _sh[90], _ln[90], ((V)("glide")), Lit(ref _sh[87], _ln[87], Lit(ref _sh[86], _ln[86], ((V)(0.6)))), Fn((V _arrowThis292, int _argc285, V t_291, V _a288, V _a289, V _a290, V[] _rest286) => {
MC[] _mc293 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_291, "to", ref _mc293[55], ((V)(300D)), Lit(ref _sh[89], _ln[89], ((V)(1D))), ((V)("o"))), "fx", ref _mc293[56], ((V)("gush")), ((V)("head")), ((V)(4D))), "fx", ref _mc293[57], ((V)("splash")), ((V)("head")), ((V)(6D))), "wait", ref _mc293[58], ((V)(600D))), "to", ref _mc293[59], ((V)(500D)), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(0.8)))), "wait", ref _mc293[60], ((V)(700D)));
Call(bk_16, V.Undef, t_291, ((V)(600D)));
return default;
}, 1, "s", true))).Put("mallow", Lit(ref _sh[92], _ln[92], ((V)("bob")), Fn((V _arrowThis301, int _argc294, V t_300, V _a297, V _a298, V _a299, V[] _rest295) => {
IC[] _ic302 = _ic;
return Call(sp_15, V.Undef, t_300, Lit(ref _sh[91], _ln[91], Add(GetC(GetC(t_300, "B", ref _ic302[46]), "sq", ref _ic302[47]), ((V)(0.2))), Add(GetC(GetC(t_300, "B", ref _ic302[48]), "sk", ref _ic302[49]), ((V)(2D))), ((V)(0.8)), ((V)(1D))), ((V)(1800D)), ((V)(1400D)));
}, 1, "s", true))).Put("bao", Lit(ref _sh[95], _ln[95], ((V)("bob")), Fn((V _arrowThis310, int _argc303, V t_309, V _a306, V _a307, V _a308, V[] _rest304) => {
MC[] _mc312 = _mc;
IC[] _ic311 = _ic;
InvokeC(Invoke(InvokeC(t_309, "fx", ref _mc312[61], ((V)("steam")), ((V)("head"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[93], _ln[93], Add(GetC(GetC(t_309, "B", ref _ic311[50]), "sq", ref _ic311[51]), ((V)(0.06)))), Lit(ref _sh[94], _ln[94], GetC(GetC(t_309, "B", ref _ic311[52]), "sq", ref _ic311[53])), ((V)("s"))), "fx", ref _mc312[62], ((V)("steam")), ((V)("head")));
Call(bk_16, V.Undef, t_309);
return default;
}, 1, "s", true))).Put("dunkie", Lit(ref _sh[98], _ln[98], ((V)("bob")), Fn((V _arrowThis320, int _argc313, V t_319, V _a316, V _a317, V _a318, V[] _rest314) => {
MC[] _mc321 = _mc;
InvokeC(Invoke(t_319, "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[96], _ln[96], ((V)(5D)), ((V)(0.3))), Lit(ref _sh[97], _ln[97], ((V)((-5D))), ((V)((-0.3)))), ((V)("s"))), "fx", ref _mc321[63], ((V)("sprinkle")), ((V)("head")));
Call(bk_16, V.Undef, t_319);
return default;
}, 1, "s", true))).Put("frybo", Lit(ref _sh[103], _ln[103], ((V)("bob")), Lit(ref _sh[101], _ln[101], Lit(ref _sh[99], _ln[99], ((V)(1D))), Lit(ref _sh[100], _ln[100], ((V)(0.3)))), Fn((V _arrowThis329, int _argc322, V t_328, V _a325, V _a326, V _a327, V[] _rest323) => {
MC[] _mc330 = _mc;
Call(sp_15, V.Undef, t_328, Lit(ref _sh[102], _ln[102], ((V)(1D)), ((V)(1D)), ((V)(1D))), ((V)(1200D)), ((V)(900D)));
InvokeC(t_328, "fx", ref _mc330[64], ((V)("salt")), ((V)("head")));
return default;
}, 1, "s", true))).Put("bunbun", Lit(ref _sh[108], _ln[108], ((V)("bob")), Lit(ref _sh[106], _ln[106], Lit(ref _sh[104], _ln[104], ((V)(0.4))), Lit(ref _sh[105], _ln[105], ((V)(0.1)))), Fn((V _arrowThis338, int _argc331, V t_337, V _a334, V _a335, V _a336, V[] _rest332) => {
return Call(sp_15, V.Undef, t_337, Lit(ref _sh[107], _ln[107], ((V)(0.5)), ((V)(0.4)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "s", true))).Put("choco", Lit(ref _sh[110], _ln[110], ((V)("bob")), Fn((V _arrowThis346, int _argc339, V t_345, V _a342, V _a343, V _a344, V[] _rest340) => {
return Call(sp_15, V.Undef, t_345, Lit(ref _sh[109], _ln[109], ((V)(0.5)), ((V)(0.8)), ((V)(1D))), ((V)(1800D)), ((V)(1600D)));
}, 1, "s", true))).Put("scoop", Lit(ref _sh[116], _ln[116], ((V)("bob")), Lit(ref _sh[113], _ln[113], Lit(ref _sh[111], _ln[111], ((V)(1D))), Lit(ref _sh[112], _ln[112], ((V)(0D)))), Fn((V _arrowThis354, int _argc347, V t_353, V _a350, V _a351, V _a352, V[] _rest348) => {
MC[] _mc355 = _mc;
InvokeC(Invoke(t_353, "osc", ((V)(1500D)), ((V)(3D)), Lit(ref _sh[114], _ln[114], ((V)(0.9))), Lit(ref _sh[115], _ln[115], ((V)(0D))), ((V)("o"))), "fx", ref _mc355[65], ((V)("drop")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_353);
return default;
}, 1, "s", true))).Put("boba", Lit(ref _sh[121], _ln[121], ((V)("bob")), Lit(ref _sh[118], _ln[118], Lit(ref _sh[117], _ln[117], ((V)(0.5)))), Fn((V _arrowThis363, int _argc356, V t_362, V _a359, V _a360, V _a361, V[] _rest357) => {
MC[] _mc364 = _mc;
InvokeC(Invoke(t_362, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[119], _ln[119], ((V)(0.6)), ((V)(0.4))), Lit(ref _sh[120], _ln[120], ((V)(0D)), ((V)(0D))), ((V)("s"))), "fx", ref _mc364[66], ((V)("bubble")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_362);
return default;
}, 1, "s", true))).Put("chefbun", Lit(ref _sh[124], _ln[124], ((V)("bob")), Fn((V _arrowThis372, int _argc365, V t_371, V _a368, V _a369, V _a370, V[] _rest366) => {
MC[] _mc373 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_371, "to", ref _mc373[67], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-13D)))), Lit(ref _sh[123], _ln[123], ((V)(34D))))), "wait", ref _mc373[68], ((V)(300D))), "to", ref _mc373[69], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-14D)))), Lit(ref _sh[122], _ln[122], ((V)(60D)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc373[70], ((V)("heart")), ((V)("head"))), "wait", ref _mc373[71], ((V)(500D)));
Call(bk_16, V.Undef, t_371, ((V)(600D)));
return default;
}, 1, "s", true))).Put("pip", Lit(ref _sh[130], _ln[130], ((V)("glide")), Lit(ref _sh[127], _ln[127], Lit(ref _sh[125], _ln[125], ((V)(60D)), ((V)(20D))), Lit(ref _sh[126], _ln[126], ((V)(20D)), ((V)(60D)))), Fn((V _arrowThis381, int _argc374, V t_380, V _a377, V _a378, V _a379, V[] _rest375) => {
Invoke(t_380, "osc", ((V)(1400D)), ((V)(6D)), Lit(ref _sh[128], _ln[128], ((V)(60D)), ((V)(60D))), Lit(ref _sh[129], _ln[129], ((V)(20D)), ((V)(20D))), ((V)("o")));
Call(spray_19, V.Undef, t_380, ((V)("body")), ((V)(8D)));
Call(bk_16, V.Undef, t_380);
return default;
}, 1, "s", true))).Put("jelli", Lit(ref _sh[134], _ln[134], ((V)("float")), Fn((V _arrowThis389, int _argc382, V t_388, V _a385, V _a386, V _a387, V[] _rest383) => {
MC[] _mc393 = _mc;
IC[] _ic392 = _ic;
{
double i_390 = 0;
i_390 = 0D;
while (true) {
if (!((i_390 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_388, "to", ref _mc393[72], ((V)(400D)), Lit(ref _sh[133], _ln[133], Add(GetC(GetC(t_388, "B", ref _ic392[62]), "sq", ref _ic392[63]), ((V)(0.1)))), ((V)("i"))), "to", ref _mc393[73], ((V)(500D)), Lit(ref _sh[132], _ln[132], ((V)((ToNum(GetC(GetC(t_388, "B", ref _ic392[58]), "sq", ref _ic392[59])) - 0.05))), Add(GetC(GetC(t_388, "B", ref _ic392[60]), "lift", ref _ic392[61]), ((V)(1.4)))), ((V)("o"))), "fx", ref _mc393[74], ((V)("bubble")), ((V)("body")), ((V)(2D))), "to", ref _mc393[75], ((V)(500D)), Lit(ref _sh[131], _ln[131], GetC(GetC(t_388, "B", ref _ic392[54]), "sq", ref _ic392[55]), GetC(GetC(t_388, "B", ref _ic392[56]), "lift", ref _ic392[57])), ((V)("s")));
i_390++;
}
}
Call(bk_16, V.Undef, t_388, ((V)(300D)));
return default;
}, 1, "s", true))).Put("finn", Lit(ref _sh[140], _ln[140], ((V)("glide")), Call(W_17, V.Undef, ((V)(26D))), Fn((V _arrowThis401, int _argc394, V t_400, V _a397, V _a398, V _a399, V[] _rest395) => {
Invoke(t_400, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[135], _ln[135], ((V)(26D))), Lit(ref _sh[136], _ln[136], ((V)((-26D)))), ((V)("s")));
Call(spray_19, V.Undef, t_400, ((V)("tail")), ((V)(8D)));
Call(bk_16, V.Undef, t_400);
return default;
}, 1, "s", true), Fn((V _arrowThis409, int _argc402, V t_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc410 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_408, "to", ref _mc410[76], ((V)(300D)), Lit(ref _sh[139], _ln[139], ((V)(0.6)))), "to", ref _mc410[77], ((V)(160D)), Lit(ref _sh[138], _ln[138], ((V)(0D)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc410[78], ((V)("gush")), ((V)("blow")), ((V)(5D))), "fx", ref _mc410[79], ((V)("splash")), ((V)("blow")), ((V)(6D))), "wait", ref _mc410[80], ((V)(400D))), "to", ref _mc410[81], ((V)(200D)), Lit(ref _sh[137], _ln[137], ((V)(1D)), ((V)(1D)), ((V)(0.6))));
Call(bk_16, V.Undef, t_408);
return default;
}, 1, "ws", true))).Put("sealy", Lit(ref _sh[145], _ln[145], ((V)("glide")), Fn((V _arrowThis418, int _argc411, V t_417, V _a414, V _a415, V _a416, V[] _rest412) => {
Invoke(Invoke(t_417, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[143], _ln[143], ((V)(0.4))), Lit(ref _sh[144], _ln[144], ((V)(0.05))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[141], _ln[141], ((V)(2D)), ((V)((-2D))), ((V)(30D)), ((V)(30D))), Lit(ref _sh[142], _ln[142], ((V)(7D)), ((V)((-7D))), ((V)(14D)), ((V)(14D))), ((V)("o")));
Call(spray_19, V.Undef, t_417, ((V)("body")), ((V)(6D)));
Call(bk_16, V.Undef, t_417, ((V)(500D)));
return default;
}, 1, "s", true))).Put("puff", Lit(ref _sh[150], _ln[150], ((V)("glide")), Lit(ref _sh[147], _ln[147], Lit(ref _sh[146], _ln[146], ((V)(0.4)))), Fn((V _arrowThis426, int _argc419, V t_425, V _a422, V _a423, V _a424, V[] _rest420) => {
MC[] _mc428 = _mc;
IC[] _ic427 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_425, "to", ref _mc428[82], ((V)(900D)), Lit(ref _sh[149], _ln[149], ((V)(0.9)), ((V)(0.8)), Add(GetC(GetC(t_425, "B", ref _ic427[64]), "lift", ref _ic427[65]), ((V)(2D)))), ((V)("s"))), "wait", ref _mc428[83], ((V)(700D))), "to", ref _mc428[84], ((V)(500D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc428[85], ((V)("bubble")), ((V)("mouth")), ((V)(4D)));
Call(bk_16, V.Undef, t_425);
return default;
}, 1, "s", true))).Put("shelly", Lit(ref _sh[153], _ln[153], ((V)("glide")), Fn((V _arrowThis436, int _argc429, V t_435, V _a432, V _a433, V _a434, V[] _rest430) => {
MC[] _mc437 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_435, "to", ref _mc437[86], ((V)(600D)), Lit(ref _sh[152], _ln[152], ((V)(0.8))), ((V)("io"))), "fx", ref _mc437[87], ((V)("bubble")), ((V)("head")), ((V)(2D))), "wait", ref _mc437[88], ((V)(1400D))), "to", ref _mc437[89], ((V)(400D)), Lit(ref _sh[151], _ln[151], ((V)(0D)), ((V)(0.8))), ((V)("o"))), "wait", ref _mc437[90], ((V)(500D)));
Call(bk_16, V.Undef, t_435);
return default;
}, 1, "s", true))).Put("octo", Lit(ref _sh[161], _ln[161], ((V)("glide")), Lit(ref _sh[156], _ln[156], Lit(ref _sh[154], _ln[154], ((V)(1D))), Lit(ref _sh[155], _ln[155], ((V)(0.3)))), Fn((V _arrowThis445, int _argc438, V t_444, V _a441, V _a442, V _a443, V[] _rest439) => {
return Call(sp_15, V.Undef, t_444, Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)(0.8)), ((V)(1D))), ((V)(1600D)), ((V)(1200D)));
}, 1, "s", true), Fn((V _arrowThis453, int _argc446, V t_452, V _a449, V _a450, V _a451, V[] _rest447) => {
MC[] _mc455 = _mc;
IC[] _ic454 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_452, "to", ref _mc455[91], ((V)(300D)), Lit(ref _sh[160], _ln[160], ((V)(1D)), ((V)((ToNum(GetC(GetC(t_452, "B", ref _ic454[68]), "sq", ref _ic454[69])) - 0.12)))), ((V)("o"))), "to", ref _mc455[92], ((V)(260D)), Lit(ref _sh[159], _ln[159], ((V)(1D))), ((V)("l"))), "fx", ref _mc455[93], ((V)("bubble")), ((V)("body")), ((V)(3D))), "to", ref _mc455[94], ((V)(400D)), Lit(ref _sh[158], _ln[158], ((V)(0D)), ((V)(0D)), GetC(GetC(t_452, "B", ref _ic454[66]), "sq", ref _ic454[67])));
Call(bk_16, V.Undef, t_452);
return default;
}, 1, "ws", true))).Put("marina", Lit(ref _sh[169], _ln[169], ((V)("glide")), Lit(ref _sh[164], _ln[164], Lit(ref _sh[162], _ln[162], ((V)(0.8))), Lit(ref _sh[163], _ln[163], ((V)((-0.8))))), Fn((V _arrowThis463, int _argc456, V t_462, V _a459, V _a460, V _a461, V[] _rest457) => {
MC[] _mc464 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_462, "to", ref _mc464[95], ((V)(500D)), Lit(ref _sh[168], _ln[168], ((V)(0.8))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[166], _ln[166], ((V)(0.6))), Lit(ref _sh[167], _ln[167], ((V)((-0.6)))), ((V)("s"))), "fx", ref _mc464[96], ((V)("splash")), ((V)("tail")), ((V)(7D))), "to", ref _mc464[97], ((V)(500D)), Lit(ref _sh[165], _ln[165], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_462);
return default;
}, 1, "s", true))).Put("pearl", Lit(ref _sh[175], _ln[175], ((V)("glide")), Fn((V _arrowThis472, int _argc465, V t_471, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc473 = _mc;
Call(sp_15, V.Undef, t_471, Lit(ref _sh[170], _ln[170], ((V)(1D)), ((V)(0.6))), ((V)(1600D)), ((V)(1200D)));
InvokeC(t_471, "fx", ref _mc473[98], ((V)("spark")), ((V)("head")), ((V)(4D)));
return default;
}, 1, "s", true), Fn((V _arrowThis481, int _argc474, V t_480, V _a477, V _a478, V _a479, V[] _rest475) => {
MC[] _mc482 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_480, "to", ref _mc482[99], ((V)(300D)), Lit(ref _sh[174], _ln[174], ((V)(0.6)))), "to", ref _mc482[100], ((V)(160D)), Lit(ref _sh[173], _ln[173], ((V)(0D)), ((V)(0.4))), ((V)("o"))), "fx", ref _mc482[101], ((V)("gush")), ((V)("head")), ((V)(4D))), "fx", ref _mc482[102], ((V)("splash")), ((V)("head")), ((V)(6D))), "to", ref _mc482[103], ((V)(400D)), Lit(ref _sh[172], _ln[172], ((V)(1D)))), "wait", ref _mc482[104], ((V)(400D))), "to", ref _mc482[105], ((V)(400D)), Lit(ref _sh[171], _ln[171], ((V)(0D))));
Call(bk_16, V.Undef, t_480);
return default;
}, 1, "ws", true))).Put("pina", Lit(ref _sh[183], _ln[183], ((V)("bob")), Lit(ref _sh[178], _ln[178], Lit(ref _sh[176], _ln[176], ((V)(1D))), Lit(ref _sh[177], _ln[177], ((V)(0.3)))), Fn((V _arrowThis490, int _argc483, V t_489, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc491 = _mc;
InvokeC(Invoke(InvokeC(t_489, "to", ref _mc491[106], ((V)(300D)), Lit(ref _sh[182], _ln[182], ((V)(0.8))), ((V)("o"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[180], _ln[180], ((V)(0.4))), Lit(ref _sh[181], _ln[181], ((V)(0D))), ((V)("s"))), "to", ref _mc491[107], ((V)(400D)), Lit(ref _sh[179], _ln[179], ((V)(0D))));
Call(bk_16, V.Undef, t_489);
return default;
}, 1, "s", true))).Put("avo", Lit(ref _sh[186], _ln[186], ((V)("bob")), Fn((V _arrowThis499, int _argc492, V t_498, V _a495, V _a496, V _a497, V[] _rest493) => {
MC[] _mc500 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_498, "to", ref _mc500[108], ((V)(300D)), Lit(ref _sh[185], _ln[185], ((V)(0.9)))), "wait", ref _mc500[109], ((V)(1000D))), "to", ref _mc500[110], ((V)(400D)), Lit(ref _sh[184], _ln[184], ((V)(0D)))), "fx", ref _mc500[111], ((V)("bubble")), ((V)("belly")), ((V)(2D)));
Call(bk_16, V.Undef, t_498);
return default;
}, 1, "s", true))).Put("berri", Lit(ref _sh[192], _ln[192], ((V)("bob")), Lit(ref _sh[189], _ln[189], Lit(ref _sh[187], _ln[187], ((V)(1D))), Lit(ref _sh[188], _ln[188], ((V)(0D)))), Fn((V _arrowThis508, int _argc501, V t_507, V _a504, V _a505, V _a506, V[] _rest502) => {
MC[] _mc509 = _mc;
InvokeC(InvokeC(InvokeC(t_507, "to", ref _mc509[112], ((V)(120D)), Lit(ref _sh[191], _ln[191], ((V)(1D))), ((V)("o"))), "to", ref _mc509[113], ((V)(900D)), Lit(ref _sh[190], _ln[190], ((V)(0D)))), "fx", ref _mc509[114], ((V)("juice")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_507);
return default;
}, 1, "s", true))).Put("lemmy", Lit(ref _sh[194], _ln[194], ((V)("bob")), Fn((V _arrowThis517, int _argc510, V t_516, V _a513, V _a514, V _a515, V[] _rest511) => {
return Call(sp_15, V.Undef, t_516, Lit(ref _sh[193], _ln[193], ((V)(0.9)), ((V)(0.5)), ((V)(0.2))), ((V)(1000D)), ((V)(900D)));
}, 1, "s", true))).Put("kiwi", Lit(ref _sh[200], _ln[200], ((V)("bob")), Lit(ref _sh[198], _ln[198], Lit(ref _sh[195], _ln[195], ((V)(1D))), Lit(ref _sh[196], _ln[196], ((V)(0.6))), Lit(ref _sh[197], _ln[197], ((V)(1D)))), Fn((V _arrowThis525, int _argc518, V t_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return Call(sp_15, V.Undef, t_524, Lit(ref _sh[199], _ln[199], ((V)(0.8)), ((V)(0.5))), ((V)(1400D)), ((V)(1000D)));
}, 1, "s", true))).Put("melo", Lit(ref _sh[206], _ln[206], ((V)("bob")), Lit(ref _sh[203], _ln[203], Lit(ref _sh[201], _ln[201], ((V)(1D))), Lit(ref _sh[202], _ln[202], ((V)(0D)))), Fn((V _arrowThis533, int _argc526, V t_532, V _a529, V _a530, V _a531, V[] _rest527) => {
MC[] _mc534 = _mc;
InvokeC(Invoke(t_532, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[204], _ln[204], ((V)(1D))), Lit(ref _sh[205], _ln[205], ((V)(0D))), ((V)("o"))), "fx", ref _mc534[115], ((V)("meloseed")), ((V)("mouth")), ((V)(2D)));
Call(bk_16, V.Undef, t_532);
return default;
}, 1, "s", true))).Put("peachy", Lit(ref _sh[208], _ln[208], ((V)("bob")), Fn((V _arrowThis542, int _argc535, V t_541, V _a538, V _a539, V _a540, V[] _rest536) => {
return Call(sp_15, V.Undef, t_541, Lit(ref _sh[207], _ln[207], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1200D)));
}, 1, "s", true))).Put("pitaya", Lit(ref _sh[213], _ln[213], ((V)("bob")), Lit(ref _sh[211], _ln[211], Lit(ref _sh[209], _ln[209], ((V)(1D))), Lit(ref _sh[210], _ln[210], ((V)(0.4)))), Fn((V _arrowThis550, int _argc543, V t_549, V _a546, V _a547, V _a548, V[] _rest544) => {
Call(sp_15, V.Undef, t_549, Lit(ref _sh[212], _ln[212], ((V)(1D)), ((V)(0.6)), ((V)(0.5))), ((V)(1400D)), ((V)(1000D)));
Call(spray_19, V.Undef, t_549, ((V)("body")), ((V)(5D)));
return default;
}, 1, "s", true))).Put("tutti", Lit(ref _sh[217], _ln[217], ((V)("bob")), Lit(ref _sh[215], _ln[215], Lit(ref _sh[214], _ln[214], ((V)(1D)))), Fn((V _arrowThis558, int _argc551, V t_557, V _a554, V _a555, V _a556, V[] _rest552) => {
MC[] _mc559 = _mc;
Call(sp_15, V.Undef, t_557, Lit(ref _sh[216], _ln[216], ((V)(0.8))), ((V)(1400D)), ((V)(1000D)));
InvokeC(t_557, "fx", ref _mc559[116], ((V)("dust")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("kiko", Lit(ref _sh[218], _ln[218], Fn((V _arrowThis567, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
MC[] _mc568 = _mc;
InvokeC(Call(ears_18, V.Undef, t_566, ((V)(2D))), "fx", ref _mc568[117], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_566);
return default;
}, 1, "s", true))).Put("teddy", Lit(ref _sh[222], _ln[222], Fn((V _arrowThis576, int _argc569, V t_575, V _a572, V _a573, V _a574, V[] _rest570) => {
MC[] _mc577 = _mc;
Invoke(InvokeC(t_575, "to", ref _mc577[118], ((V)(500D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(14D)), ((V)((-4D)))), Lit(ref _sh[221], _ln[221], ((V)(26D)), ((V)(26D)), ((V)(1D)), ((V)(0.5))))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[219], _ln[219], ((V)(0.4))), Lit(ref _sh[220], _ln[220], ((V)(0D))), ((V)("s")));
Call(bk_16, V.Undef, t_575, ((V)(500D)));
return default;
}, 1, "s", true))).Put("hoot", Lit(ref _sh[230], _ln[230], Lit(ref _sh[226], _ln[226], Lit(ref _sh[223], _ln[223], ((V)(1D)), ((V)(1D))), Lit(ref _sh[224], _ln[224], ((V)(0.4))), Lit(ref _sh[225], _ln[225], ((V)(1D)))), Fn((V _arrowThis585, int _argc578, V t_584, V _a581, V _a582, V _a583, V[] _rest579) => {
MC[] _mc586 = _mc;
Invoke(InvokeC(t_584, "to", ref _mc586[119], ((V)(300D)), Lit(ref _sh[229], _ln[229], ((V)(1D)), ((V)(70D)), ((V)(70D))), ((V)("o"))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[227], _ln[227], ((V)(80D)), ((V)(80D))), Lit(ref _sh[228], _ln[228], ((V)(40D)), ((V)(40D))), ((V)("l")));
Call(spray_19, V.Undef, t_584, ((V)("sideL")), ((V)(5D)));
Call(spray_19, V.Undef, t_584, ((V)("sideR")), ((V)(5D)));
Call(bk_16, V.Undef, t_584);
return default;
}, 1, "s", true))).Put("leo", Lit(ref _sh[237], _ln[237], Lit(ref _sh[234], _ln[234], Lit(ref _sh[231], _ln[231], ((V)(1D)), ((V)(1D))), Lit(ref _sh[232], _ln[232], ((V)(0.4))), Lit(ref _sh[233], _ln[233], ((V)(1D)))), Fn((V _arrowThis594, int _argc587, V t_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc595 = _mc;
InvokeC(InvokeC(InvokeC(t_593, "to", ref _mc595[120], ((V)(400D)), Lit(ref _sh[236], _ln[236], ((V)(0.8)), ((V)(0.4)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc595[121], ((V)(500D))), "to", ref _mc595[122], ((V)(500D)), Lit(ref _sh[235], _ln[235], ((V)(0D)), ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_593);
return default;
}, 1, "s", true))).Put("panko", Lit(ref _sh[241], _ln[241], Fn((V _arrowThis603, int _argc596, V t_602, V _a599, V _a600, V _a601, V[] _rest597) => {
MC[] _mc605 = _mc;
IC[] _ic604 = _ic;
Invoke(InvokeC(t_602, "to", ref _mc605[123], ((V)(500D)), Lit(ref _sh[240], _ln[240], Add(GetC(GetC(t_602, "B", ref _ic604[70]), "sk", ref _ic604[71]), ((V)(3D))), ((V)(0.9))), ((V)("s"))), "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[238], _ln[238], ((V)(5D)), ((V)(1D))), Lit(ref _sh[239], _ln[239], ((V)((-5D))), ((V)((-1D)))), ((V)("s")));
Call(bk_16, V.Undef, t_602);
return default;
}, 1, "s", true))).Put("acorn", Lit(ref _sh[247], _ln[247], Lit(ref _sh[245], _ln[245], Lit(ref _sh[242], _ln[242], ((V)(1D))), Lit(ref _sh[243], _ln[243], ((V)(0.5))), Lit(ref _sh[244], _ln[244], ((V)(1D)))), Fn((V _arrowThis613, int _argc606, V t_612, V _a609, V _a610, V _a611, V[] _rest607) => {
return Call(sp_15, V.Undef, t_612, Lit(ref _sh[246], _ln[246], ((V)(1D)), ((V)(0.6))), ((V)(1400D)), ((V)(1000D)));
}, 1, "s", true))).Put("fawn", Lit(ref _sh[251], _ln[251], Lit(ref _sh[250], _ln[250], Lit(ref _sh[248], _ln[248], ((V)((-18D))), ((V)(18D))), Lit(ref _sh[249], _ln[249], ((V)(18D)), ((V)((-18D))))), Fn((V _arrowThis621, int _argc614, V t_620, V _a617, V _a618, V _a619, V[] _rest615) => {
Call(ears_18, V.Undef, t_620, ((V)(3D)));
Call(bk_16, V.Undef, t_620);
return default;
}, 1, "s", true))).Put("moss", Lit(ref _sh[257], _ln[257], ((V)("bob")), Lit(ref _sh[254], _ln[254], Lit(ref _sh[252], _ln[252], ((V)(1D))), Lit(ref _sh[253], _ln[253], ((V)(0D)))), Fn((V _arrowThis629, int _argc622, V t_628, V _a625, V _a626, V _a627, V[] _rest623) => {
MC[] _mc630 = _mc;
InvokeC(Invoke(t_628, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[255], _ln[255], ((V)(0.9))), Lit(ref _sh[256], _ln[256], ((V)(0D))), ((V)("o"))), "fx", ref _mc630[124], ((V)("spore")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_628);
return default;
}, 1, "s", true))).Put("sprout", Lit(ref _sh[261], _ln[261], Lit(ref _sh[259], _ln[259], Lit(ref _sh[258], _ln[258], ((V)(1D)))), Fn((V _arrowThis638, int _argc631, V t_637, V _a634, V _a635, V _a636, V[] _rest632) => {
return Call(sp_15, V.Undef, t_637, Lit(ref _sh[260], _ln[260], ((V)(1D)), ((V)(0.6))), ((V)(1800D)), ((V)(1600D)));
}, 1, "s", true))).Put("hana", Lit(ref _sh[269], _ln[269], Lit(ref _sh[264], _ln[264], Lit(ref _sh[262], _ln[262], ((V)(0.6)), ((V)(1D))), Lit(ref _sh[263], _ln[263], ((V)(0.6)), ((V)((-1D))))), Fn((V _arrowThis646, int _argc639, V t_645, V _a642, V _a643, V _a644, V[] _rest640) => {
MC[] _mc647 = _mc;
InvokeC(Invoke(InvokeC(t_645, "to", ref _mc647[125], ((V)(400D)), Lit(ref _sh[268], _ln[268], ((V)(0.9)), ((V)(0.9)))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[266], _ln[266], ((V)(1D))), Lit(ref _sh[267], _ln[267], ((V)((-1D)))), ((V)("s"))), "to", ref _mc647[126], ((V)(400D)), Lit(ref _sh[265], _ln[265], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_645);
return default;
}, 1, "s", true))).Put("boo", Lit(ref _sh[271], _ln[271], ((V)("float")), Fn((V _arrowThis655, int _argc648, V t_654, V _a651, V _a652, V _a653, V[] _rest649) => {
return Call(sp_15, V.Undef, t_654, Lit(ref _sh[270], _ln[270], ((V)(0.5)), ((V)(0.6))), ((V)(1800D)), ((V)(1200D)));
}, 1, "s", true))).Put("pixie", Lit(ref _sh[275], _ln[275], ((V)("float")), Lit(ref _sh[273], _ln[273], Lit(ref _sh[272], _ln[272], ((V)(1D)))), Fn((V _arrowThis663, int _argc656, V t_662, V _a659, V _a660, V _a661, V[] _rest657) => {
MC[] _mc665 = _mc;
IC[] _ic664 = _ic;
Call(sp_15, V.Undef, t_662, Lit(ref _sh[274], _ln[274], ((V)(1D)), ((V)(0.5)), Add(GetC(GetC(t_662, "B", ref _ic664[72]), "lift", ref _ic664[73]), ((V)(2D)))), ((V)(1400D)), ((V)(1000D)));
InvokeC(t_662, "fx", ref _mc665[127], ((V)("dust")), ((V)("body")), ((V)(4D)));
return default;
}, 1, "s", true))).Put("floof", Lit(ref _sh[284], _ln[284], Lit(ref _sh[279], _ln[279], Lit(ref _sh[276], _ln[276], ((V)(1D))), Lit(ref _sh[277], _ln[277], ((V)(0.7))), Lit(ref _sh[278], _ln[278], ((V)(1D)))), Fn((V _arrowThis673, int _argc666, V t_672, V _a669, V _a670, V _a671, V[] _rest667) => {
MC[] _mc674 = _mc;
InvokeC(Invoke(InvokeC(t_672, "to", ref _mc674[128], ((V)(200D)), Lit(ref _sh[283], _ln[283], ((V)(0.9))), ((V)("o"))), "osc", ((V)(700D)), ((V)(6D)), Lit(ref _sh[281], _ln[281], ((V)(0.6))), Lit(ref _sh[282], _ln[282], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc674[129], ((V)(400D)), Lit(ref _sh[280], _ln[280], ((V)(0D))));
Call(bk_16, V.Undef, t_672);
return default;
}, 1, "s", true))).Put("unibun", Lit(ref _sh[285], _ln[285], Fn((V _arrowThis682, int _argc675, V t_681, V _a678, V _a679, V _a680, V[] _rest676) => {
MC[] _mc683 = _mc;
InvokeC(t_681, "fx", ref _mc683[130], ((V)("spark")), ((V)("head")), ((V)(5D)));
Call(ears_18, V.Undef, t_681, ((V)(2D)));
Call(bk_16, V.Undef, t_681);
return default;
}, 1, "s", true))).Put("gumdrop", Lit(ref _sh[290], _ln[290], ((V)("bob")), Lit(ref _sh[288], _ln[288], Lit(ref _sh[286], _ln[286], ((V)(1D))), Lit(ref _sh[287], _ln[287], ((V)(0.4)))), Fn((V _arrowThis691, int _argc684, V t_690, V _a687, V _a688, V _a689, V[] _rest685) => {
return Call(sp_15, V.Undef, t_690, Lit(ref _sh[289], _ln[289], ((V)(1D)), ((V)(1D))), ((V)(1200D)), ((V)(1000D)));
}, 1, "s", true))).Put("ember", Lit(ref _sh[296], _ln[296], Lit(ref _sh[293], _ln[293], Lit(ref _sh[291], _ln[291], ((V)(0.6))), Lit(ref _sh[292], _ln[292], ((V)(1D)))), Fn((V _arrowThis699, int _argc692, V t_698, V _a695, V _a696, V _a697, V[] _rest693) => {
MC[] _mc700 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_698, "to", ref _mc700[131], ((V)(300D)), Lit(ref _sh[295], _ln[295], ((V)(0D)), ((V)(0.8)), ((V)(0.3))), ((V)("o"))), "fx", ref _mc700[132], ((V)("steam")), ((V)("head"))), "fx", ref _mc700[133], ((V)("steam")), ((V)("body"))), "wait", ref _mc700[134], ((V)(500D))), "to", ref _mc700[135], ((V)(400D)), Lit(ref _sh[294], _ln[294], ((V)(0.8)), ((V)(0.6)), ((V)(1D)))), "fx", ref _mc700[136], ((V)("steam")), ((V)("head")));
Call(bk_16, V.Undef, t_698);
return default;
}, 1, "s", true))).Put("drako", Lit(ref _sh[304], _ln[304], Lit(ref _sh[299], _ln[299], Lit(ref _sh[297], _ln[297], ((V)(1D)), ((V)(0.8))), Lit(ref _sh[298], _ln[298], ((V)((-0.8))))), Fn((V _arrowThis708, int _argc701, V t_707, V _a704, V _a705, V _a706, V[] _rest702) => {
MC[] _mc709 = _mc;
Invoke(InvokeC(InvokeC(InvokeC(t_707, "to", ref _mc709[137], ((V)(400D)), Lit(ref _sh[303], _ln[303], ((V)(0.6)))), "to", ref _mc709[138], ((V)(200D)), Lit(ref _sh[302], _ln[302], ((V)(0D)))), "fx", ref _mc709[139], ((V)("steam")), ((V)("head"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[300], _ln[300], ((V)(0.7))), Lit(ref _sh[301], _ln[301], ((V)((-0.7)))), ((V)("s")));
Call(spray_19, V.Undef, t_707, ((V)("tail")), ((V)(6D)));
Call(bk_16, V.Undef, t_707);
return default;
}, 1, "s", true))).Put("jinni", Lit(ref _sh[306], _ln[306], ((V)("float")), Fn((V _arrowThis717, int _argc710, V t_716, V _a713, V _a714, V _a715, V[] _rest711) => {
MC[] _mc718 = _mc;
Call(sp_15, V.Undef, t_716, Lit(ref _sh[305], _ln[305], ((V)(0.8)), ((V)(0.6))), ((V)(1600D)), ((V)(1200D)));
InvokeC(t_716, "fx", ref _mc718[140], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("cuppy", Lit(ref _sh[309], _ln[309], ((V)("bob")), Fn((V _arrowThis726, int _argc719, V t_725, V _a722, V _a723, V _a724, V[] _rest720) => {
MC[] _mc728 = _mc;
IC[] _ic727 = _ic;
Invoke(InvokeC(t_725, "fx", ref _mc728[141], ((V)("sprinkle")), ((V)("head"))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[307], _ln[307], Add(GetC(GetC(t_725, "B", ref _ic727[74]), "sq", ref _ic727[75]), ((V)(0.05)))), Lit(ref _sh[308], _ln[308], GetC(GetC(t_725, "B", ref _ic727[76]), "sq", ref _ic727[77])), ((V)("o")));
Call(bk_16, V.Undef, t_725);
return default;
}, 1, "s", true))).Put("chip", Lit(ref _sh[312], _ln[312], ((V)("bob")), Fn((V _arrowThis736, int _argc729, V t_735, V _a732, V _a733, V _a734, V[] _rest730) => {
MC[] _mc737 = _mc;
InvokeC(Invoke(t_735, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[310], _ln[310], ((V)(0.5))), Lit(ref _sh[311], _ln[311], ((V)((-0.5)))), ((V)("l"))), "fx", ref _mc737[142], ((V)("crumb")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_735, ((V)(300D)));
return default;
}, 1, "s", true))).Put("twisty", Lit(ref _sh[315], _ln[315], ((V)("bob")), Fn((V _arrowThis745, int _argc738, V t_744, V _a741, V _a742, V _a743, V[] _rest739) => {
MC[] _mc746 = _mc;
InvokeC(Invoke(t_744, "osc", ((V)(2000D)), ((V)(2D)), Lit(ref _sh[313], _ln[313], ((V)(5D))), Lit(ref _sh[314], _ln[314], ((V)((-5D)))), ((V)("s"))), "fx", ref _mc746[143], ((V)("salt")), ((V)("head")));
Call(bk_16, V.Undef, t_744);
return default;
}, 1, "s", true))).Put("crois", Lit(ref _sh[317], _ln[317], ((V)("bob")), Fn((V _arrowThis754, int _argc747, V t_753, V _a750, V _a751, V _a752, V[] _rest748) => {
return Call(sp_15, V.Undef, t_753, Lit(ref _sh[316], _ln[316], ((V)(1.4)), ((V)(3D)), ((V)(1D))), ((V)(1800D)), ((V)(1200D)));
}, 1, "s", true))).Put("maca", Lit(ref _sh[322], _ln[322], ((V)("bob")), Fn((V _arrowThis762, int _argc755, V t_761, V _a758, V _a759, V _a760, V[] _rest756) => {
MC[] _mc764 = _mc;
IC[] _ic763 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_761, "to", ref _mc764[144], ((V)(100D)), Lit(ref _sh[321], _ln[321], Add(GetC(GetC(t_761, "B", ref _ic763[84]), "sq", ref _ic763[85]), ((V)(0.1)))), ((V)("o"))), "to", ref _mc764[145], ((V)(200D)), Lit(ref _sh[320], _ln[320], GetC(GetC(t_761, "B", ref _ic763[82]), "sq", ref _ic763[83]))), "wait", ref _mc764[146], ((V)(300D))), "to", ref _mc764[147], ((V)(100D)), Lit(ref _sh[319], _ln[319], Add(GetC(GetC(t_761, "B", ref _ic763[80]), "sq", ref _ic763[81]), ((V)(0.08)))), ((V)("o"))), "to", ref _mc764[148], ((V)(200D)), Lit(ref _sh[318], _ln[318], GetC(GetC(t_761, "B", ref _ic763[78]), "sq", ref _ic763[79])));
Call(bk_16, V.Undef, t_761, ((V)(300D)));
return default;
}, 1, "s", true))).Put("puddi", Lit(ref _sh[325], _ln[325], ((V)("bob")), Fn((V _arrowThis772, int _argc765, V t_771, V _a768, V _a769, V _a770, V[] _rest766) => {
IC[] _ic773 = _ic;
Invoke(t_771, "osc", ((V)(1600D)), ((V)(6D)), Lit(ref _sh[323], _ln[323], Add(GetC(GetC(t_771, "B", ref _ic773[86]), "sq", ref _ic773[87]), ((V)(0.06))), ((V)(0.3))), Lit(ref _sh[324], _ln[324], ((V)((ToNum(GetC(GetC(t_771, "B", ref _ic773[88]), "sq", ref _ic773[89])) - 0.02))), ((V)((-0.3)))), ((V)("l")));
Call(bk_16, V.Undef, t_771);
return default;
}, 1, "s", true))).Put("mochi", Lit(ref _sh[327], _ln[327], ((V)("bob")), Fn((V _arrowThis781, int _argc774, V t_780, V _a777, V _a778, V _a779, V[] _rest775) => {
IC[] _ic782 = _ic;
return Call(sp_15, V.Undef, t_780, Lit(ref _sh[326], _ln[326], Add(GetC(GetC(t_780, "B", ref _ic782[90]), "sq", ref _ic782[91]), ((V)(0.16))), ((V)(1D)), ((V)(0.6))), ((V)(1800D)), ((V)(1400D)));
}, 1, "s", true))).Put("cakey", Lit(ref _sh[331], _ln[331], ((V)("bob")), Fn((V _arrowThis790, int _argc783, V t_789, V _a786, V _a787, V _a788, V[] _rest784) => {
MC[] _mc791 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_789, "to", ref _mc791[149], ((V)(500D)), Lit(ref _sh[330], _ln[330], ((V)(0.7)))), "to", ref _mc791[150], ((V)(600D)), Lit(ref _sh[329], _ln[329], ((V)(0D)), ((V)(0.2)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc791[151], ((V)("gust")), ((V)("head"))), "to", ref _mc791[152], ((V)(300D)), Lit(ref _sh[328], _ln[328], ((V)(0D)), ((V)(1D))));
Call(bk_16, V.Undef, t_789);
return default;
}, 1, "s", true))).Put("sugarplum", Lit(ref _sh[335], _ln[335], Fn((V _arrowThis799, int _argc792, V t_798, V _a795, V _a796, V _a797, V[] _rest793) => {
MC[] _mc800 = _mc;
InvokeC(Invoke(InvokeC(t_798, "to", ref _mc800[153], ((V)(400D)), Lit(ref _sh[334], _ln[334], ((V)(70D)), ((V)((-2D))), ((V)(0.9))), ((V)("o"))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[332], _ln[332], ((V)((-3D)))), Lit(ref _sh[333], _ln[333], ((V)(3D))), ((V)("s"))), "fx", ref _mc800[154], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_798, ((V)(500D)));
return default;
}, 1, "s", true))).Put("gourdy", Lit(ref _sh[338], _ln[338], ((V)("bob")), Fn((V _arrowThis808, int _argc801, V t_807, V _a804, V _a805, V _a806, V[] _rest802) => {
Invoke(t_807, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[336], _ln[336], ((V)(6D)), ((V)(1D))), Lit(ref _sh[337], _ln[337], ((V)((-6D))), ((V)((-1D)))), ((V)("s")));
Call(bk_16, V.Undef, t_807);
return default;
}, 1, "s", true))).Put("batty", Lit(ref _sh[343], _ln[343], Lit(ref _sh[341], _ln[341], Lit(ref _sh[339], _ln[339], ((V)(80D)), ((V)(40D))), Lit(ref _sh[340], _ln[340], ((V)(40D)), ((V)(80D)))), Fn((V _arrowThis816, int _argc809, V t_815, V _a812, V _a813, V _a814, V[] _rest810) => {
return Call(sp_15, V.Undef, t_815, Lit(ref _sh[342], _ln[342], ((V)(80D)), ((V)(80D)), ((V)(12D)), ((V)((-12D)))), ((V)(1200D)), ((V)(1200D)));
}, 1, "s", true))).Put("kernel", Lit(ref _sh[346], _ln[346], ((V)("bob")), Fn((V _arrowThis824, int _argc817, V t_823, V _a820, V _a821, V _a822, V[] _rest818) => {
MC[] _mc826 = _mc;
IC[] _ic825 = _ic;
InvokeC(InvokeC(InvokeC(t_823, "to", ref _mc826[155], ((V)(120D)), Lit(ref _sh[345], _ln[345], Add(GetC(GetC(t_823, "B", ref _ic825[96]), "lift", ref _ic825[97]), ((V)(3D))), ((V)((ToNum(GetC(GetC(t_823, "B", ref _ic825[98]), "sq", ref _ic825[99])) - 0.06)))), ((V)("o"))), "to", ref _mc826[156], ((V)(240D)), Lit(ref _sh[344], _ln[344], GetC(GetC(t_823, "B", ref _ic825[92]), "lift", ref _ic825[93]), Add(GetC(GetC(t_823, "B", ref _ic825[94]), "sq", ref _ic825[95]), ((V)(0.04)))), ((V)("i"))), "fx", ref _mc826[157], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(spray_19, V.Undef, t_823, ((V)("body")), ((V)(5D)));
Call(bk_16, V.Undef, t_823);
return default;
}, 1, "s", true))).Put("hexie", Lit(ref _sh[348], _ln[348], Fn((V _arrowThis834, int _argc827, V t_833, V _a830, V _a831, V _a832, V[] _rest828) => {
MC[] _mc835 = _mc;
Call(sp_15, V.Undef, t_833, Lit(ref _sh[347], _ln[347], ((V)(0.7))), ((V)(1400D)), ((V)(1200D)));
InvokeC(t_833, "fx", ref _mc835[158], ((V)("spark")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("mumbles", Lit(ref _sh[351], _ln[351], Fn((V _arrowThis843, int _argc836, V t_842, V _a839, V _a840, V _a841, V[] _rest837) => {
MC[] _mc845 = _mc;
IC[] _ic844 = _ic;
InvokeC(InvokeC(InvokeC(t_842, "to", ref _mc845[159], ((V)(900D)), Lit(ref _sh[350], _ln[350], ((V)(88D)), ((V)(88D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc845[160], ((V)(1000D))), "to", ref _mc845[161], ((V)(900D)), Lit(ref _sh[349], _ln[349], GetC(GetC(t_842, "B", ref _ic844[100]), "armL", ref _ic844[101]), GetC(GetC(t_842, "B", ref _ic844[102]), "armR", ref _ic844[103]), GetC(GetC(t_842, "B", ref _ic844[104]), "hLy", ref _ic844[105]), GetC(GetC(t_842, "B", ref _ic844[106]), "hRy", ref _ic844[107]), ((V)(0D))), ((V)("io")));
Call(bk_16, V.Undef, t_842, ((V)(300D)));
return default;
}, 1, "s", true))).Put("hocus", Lit(ref _sh[352], _ln[352], Fn((V _arrowThis853, int _argc846, V t_852, V _a849, V _a850, V _a851, V[] _rest847) => {
MC[] _mc854 = _mc;
InvokeC(InvokeC(InvokeC(t_852, "fx", ref _mc854[162], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc854[163], ((V)(800D))), "fx", ref _mc854[164], ((V)("spark")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_852, ((V)(300D)));
return default;
}, 1, "s", true))).Put("countsquishula", Lit(ref _sh[354], _ln[354], Fn((V _arrowThis862, int _argc855, V t_861, V _a858, V _a859, V _a860, V[] _rest856) => {
MC[] _mc863 = _mc;
InvokeC(InvokeC(InvokeC(t_861, "to", ref _mc863[165], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[353], _ln[353], ((V)(60D)), ((V)(0.4)), ((V)(0.6))))), "wait", ref _mc863[166], ((V)(1000D))), "fx", ref _mc863[167], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_861, ((V)(500D)));
return default;
}, 1, "s", true))).V;
InvokeC(Object_keys(PROF_14), "forEach", ref _mc873[168], Fn((V _arrowThis871, int _argc864, V k_870, V _a867, V _a868, V _a869, V[] _rest865) => {
return Call(waterBuild_10, V.Undef, k_870, (GetK(C_20, k_870) is var _t872 && Truthy(_t872) ? _t872 : NewObj(0).V));
}, 1, "", true));
return default;
}, 1, "", false));
        }
    }
}
