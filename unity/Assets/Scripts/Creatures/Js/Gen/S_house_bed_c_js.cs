// house-bed-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_bed_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(131);
_mc = NewMC(127);
_sh = new Shape[289];
_ln = new string[][] {
new string[] { "curl", "earL", "earR" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "curl", "smile" },
new string[] { "dr", "wk", "s" },
new string[] { "wag", "earL", "earR" },
new string[] { "open" },
new string[] { "open" },
new string[] { "footL", "footR", "wag" },
new string[] { "footL", "footR", "wag" },
new string[] { "open" },
new string[] { "dr", "wk", "s" },
new string[] { "curl", "sq" },
new string[] { "curl", "sq", "armL", "armR" },
new string[] { "dr", "wfx", "bp", "s" },
new string[] { "wag" },
new string[] { "sq", "smile", "blush" },
new string[] { "dr", "wk", "s" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "dr", "s" },
new string[] { "puff" },
new string[] { "open", "htilt" },
new string[] { "open", "htilt" },
new string[] { "puff" },
new string[] { "dr", "wk", "s" },
new string[] { "blush" },
new string[] { "blush", "smile", "htilt" },
new string[] { "dr", "wk", "s" },
new string[] { "wag" },
new string[] { "footL" },
new string[] { "footL" },
new string[] { "sq", "lift" },
new string[] { "dr", "wk", "s" },
new string[] { "earL", "earR" },
new string[] { "sqz", "ly" },
new string[] { "sqz", "ly" },
new string[] { "dr", "wk", "s" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "armR" },
new string[] { "dr", "lp", "wk", "s" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "curl" },
new string[] { "wag" },
new string[] { "armL", "armR", "smile" },
new string[] { "dr", "lp", "bp", "wk", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "dr", "wfx", "s" },
new string[] { "armR" },
new string[] { "dr", "wfx", "s" },
new string[] { "turn", "x" },
new string[] { "turn", "x" },
new string[] { "dr", "wfx", "s" },
new string[] { "glow" },
new string[] { "glow" },
new string[] { "dr", "zc", "wfx", "s" },
new string[] { "zap" },
new string[] { "zap", "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "x" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "dr", "wfx", "s" },
new string[] { "puff", "open" },
new string[] { "puff", "open" },
new string[] { "dr", "wfx", "s" },
new string[] { "dr", "wfx", "s" },
new string[] { "spout" },
new string[] { "spout", "glow" },
new string[] { "spout" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "sq", "lift", "smile" },
new string[] { "dr", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "dr", "wfx", "s" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "dr", "wfx", "s" },
new string[] { "fw" },
new string[] { "fw", "smile" },
new string[] { "dr", "wk", "s" },
new string[] { "split" },
new string[] { "split", "shuf" },
new string[] { "dr", "wk", "s" },
new string[] { "melt", "smile" },
new string[] { "dr", "s" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "dr", "wk", "s" },
new string[] { "slurp" },
new string[] { "slurp", "sqz" },
new string[] { "slurp", "sqz" },
new string[] { "dr", "wk", "s" },
new string[] { "armR", "smile" },
new string[] { "armR" },
new string[] { "dr", "s" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "dr", "wk", "s" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "dr", "wfx", "s" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "hLx", "hRx", "armL", "armR" },
new string[] { "open" },
new string[] { "open" },
new string[] { "dr", "s" },
new string[] { "blo", "puff" },
new string[] { "blo", "puff" },
new string[] { "dr", "wfx", "s" },
new string[] { "nk" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "dr", "wk", "bp", "s" },
new string[] { "osp" },
new string[] { "ocl", "ow" },
new string[] { "dr", "wk", "s" },
new string[] { "tlf" },
new string[] { "tlf", "tsw" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "tlf" },
new string[] { "dr", "wk", "s" },
new string[] { "glow" },
new string[] { "glow" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "crw" },
new string[] { "crw" },
new string[] { "crs" },
new string[] { "crs" },
new string[] { "crw" },
new string[] { "dr", "wk", "s" },
new string[] { "pp" },
new string[] { "prw" },
new string[] { "prw" },
new string[] { "dr", "wk", "s" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "dr", "wk", "s" },
new string[] { "sqz" },
new string[] { "sqz", "mw", "frown" },
new string[] { "dr", "wk", "s" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "dr", "wk", "s" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "dr", "wk", "s" },
new string[] { "blush" },
new string[] { "blush", "lfl", "smile" },
new string[] { "dr", "wk", "s" },
new string[] { "wsp", "wfl" },
new string[] { "wfl", "wsp" },
new string[] { "dr", "wk", "s" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "earL", "earR" },
new string[] { "earL", "earR" },
new string[] { "dr", "wfx", "s" },
new string[] { "tongue" },
new string[] { "tongue" },
new string[] { "armL", "armR", "smile", "blush" },
new string[] { "dr", "s" },
new string[] { "tfl", "wfl" },
new string[] { "zz" },
new string[] { "close", "winkL", "tfl", "lx" },
new string[] { "close", "winkL", "tfl", "lx", "zz" },
new string[] { "dr", "wk", "s" },
new string[] { "mfl", "msh" },
new string[] { "mfl", "open", "puff" },
new string[] { "mfl", "open", "puff" },
new string[] { "dr", "wk", "s" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "dr", "s" },
new string[] { "tfl" },
new string[] { "tfl", "tsw" },
new string[] { "dr", "wk", "s" },
new string[] { "earL", "earR" },
new string[] { "dr", "wk", "s" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "dr", "wk", "s" },
new string[] { "blm" },
new string[] { "blm" },
new string[] { "dr", "wk", "s" },
new string[] { "tw" },
new string[] { "flL" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "flL" },
new string[] { "dr", "wk", "s" },
new string[] { "gho" },
new string[] { "dr", "s" },
new string[] { "wfl", "wsp" },
new string[] { "wfl", "wsp" },
new string[] { "dr", "wk", "wfx", "s" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz" },
new string[] { "dr", "wk", "s" },
new string[] { "dr", "wfx", "s" },
new string[] { "jig" },
new string[] { "jig" },
new string[] { "dr", "wk", "s" },
new string[] { "cfl" },
new string[] { "cfl" },
new string[] { "dr", "zc", "wk", "s" },
new string[] { "wsp", "wfl" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "puff" },
new string[] { "puff" },
new string[] { "dr", "wk", "s" },
new string[] { "glo", "gwh" },
new string[] { "glo", "gwh" },
new string[] { "dr", "wk", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "dr", "wfx", "s" },
new string[] { "x" },
new string[] { "x" },
new string[] { "dr", "wfx", "s" },
new string[] { "tilt" },
new string[] { "tilt" },
new string[] { "dr", "wfx", "s" },
new string[] { "lean", "tilt", "smile" },
new string[] { "dr", "s" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "dr", "s" },
new string[] { "sq", "x" },
new string[] { "sq", "x" },
new string[] { "dr", "s" },
new string[] { "sq", "smile" },
new string[] { "dr", "s" },
new string[] { "open", "mw" },
new string[] { "puff", "open", "mw" },
new string[] { "puff" },
new string[] { "dr", "s" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "smile" },
new string[] { "dr", "wfx", "s" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "dr", "zc", "s" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR", "hLx", "hRx" },
new string[] { "dr", "lp", "wk", "s" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq" },
new string[] { "dr", "s" },
new string[] { "curl" },
new string[] { "dr", "wfx", "s" },
new string[] { "armL", "armR", "hLy", "hRy", "open" },
new string[] { "armL", "armR", "hLy", "hRy", "open" },
new string[] { "dr", "s" },
new string[] { "dr", "wfx", "s" },
new string[] { "armL", "armR", "htilt", "tilt" },
new string[] { "zz" },
new string[] { "close", "winkL" },
new string[] { "close", "winkL", "smile", "zz" },
new string[] { "dr", "lp", "s" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[130]), ref _mc[126], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc814 = _mc;
V bedBuild_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V PROF_14 = default;
V sp_15 = default;
V bk_16 = default;
V ear_17 = default;
V B_18 = default;
if (_self2.IsNullish) _self2 = GlobalV;
{ V _t19 = H_9;
if (_t19.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t19));
{ V _t20 = Get(_t19, "bedBuild");
bedBuild_10 = _t20; }
{ V _t21 = Get(_t19, "hand");
hand_11 = _t21; }
{ V _t22 = Get(_t19, "both");
both_12 = _t22; }
{ V _t23 = Get(_t19, "o");
o_13 = _t23; }
{ V _t24 = Get(_t19, "PROF");
PROF_14 = _t24; } }
sp_15 = Fn((V _arrowThis35, int _argc25, V t_31, V v_32, V d_33, V hold_34, V[] _rest26) => {
MC[] _mc46 = _mc;
V b_36 = default;
b_36 = NewObj(0).V;
InvokeC(Object_keys(v_32), "forEach", ref _mc46[0], Fn((V _arrowThis44, int _argc37, V k_43, V _a40, V _a41, V _a42, V[] _rest38) => {
IC[] _ic45 = _ic;
return SetK(b_36, k_43, (!GetK(GetC(t_31, "B", ref _ic45[3]), k_43).IsNullish ? GetK(GetC(t_31, "B", ref _ic45[2]), k_43) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_31, "to", ref _mc46[1], ((V)((ToNum((d_33 is var _t49 && Truthy(_t49) ? _t49 : ((V)(700D)))) * 0.4))), v_32, ((V)("o"))), "wait", ref _mc46[2], (hold_34 is var _t48 && Truthy(_t48) ? _t48 : ((V)(300D)))), "to", ref _mc46[3], ((V)((ToNum((d_33 is var _t47 && Truthy(_t47) ? _t47 : ((V)(700D)))) * 0.6))), b_36, ((V)("io")));
return t_31;
return default;
}, 4, "", true);
bk_16 = Fn((V _arrowThis58, int _argc50, V t_56, V d_57, V _a54, V _a55, V[] _rest51) => {
MC[] _mc60 = _mc;
return InvokeC(t_56, "back", ref _mc60[4], (d_57 is var _t59 && Truthy(_t59) ? _t59 : ((V)(420D))));
}, 2, "", true);
ear_17 = Fn((V _arrowThis70, int _argc61, V t_67, V s_68, V a_69, V _a66, V[] _rest62) => {
MC[] _mc73 = _mc;
V e_71 = default;
e_71 = ((V)((LtN(s_68, 0D) ? "earL" : "earR")));
InvokeC(InvokeC(InvokeC(t_67, "to", ref _mc73[5], ((V)(90D)), NewObj(1).PutK(e_71, ((V)((-ToNum((a_69 is var _t72 && Truthy(_t72) ? _t72 : ((V)(10D)))))))).V, ((V)("o"))), "to", ref _mc73[6], ((V)(180D)), NewObj(1).PutK(e_71, ((V)(3D))).V), "to", ref _mc73[7], ((V)(150D)), NewObj(1).PutK(e_71, ((V)(0D))).V);
return t_67;
return default;
}, 3, "", true);
B_18 = NewObj(81).Put("mittens", Lit(ref _sh[4], _ln[4], ((V)("fish")), Lit(ref _sh[0], _ln[0], ((V)(0.6)), ((V)((-8D))), ((V)((-8D)))), Fn((V _arrowThis81, int _argc74, V t_80, V _a77, V _a78, V _a79, V[] _rest75) => {
MC[] _mc83 = _mc;
IC[] _ic82 = _ic;
Invoke(InvokeC(t_80, "to", ref _mc83[8], ((V)(400D)), Lit(ref _sh[3], _ln[3], ((V)(0.8)), ((V)(0.7)))), "osc", ((V)(2600D)), ((V)(6D)), Lit(ref _sh[1], _ln[1], Add(GetC(GetC(t_80, "B", ref _ic82[4]), "hLy", ref _ic82[5]), ((V)(3D))), GetC(GetC(t_80, "B", ref _ic82[6]), "hRy", ref _ic82[7]), Add(GetC(GetC(t_80, "B", ref _ic82[8]), "sq", ref _ic82[9]), ((V)(0.012)))), Lit(ref _sh[2], _ln[2], GetC(GetC(t_80, "B", ref _ic82[10]), "hLy", ref _ic82[11]), Add(GetC(GetC(t_80, "B", ref _ic82[12]), "hRy", ref _ic82[13]), ((V)(3D))), GetC(GetC(t_80, "B", ref _ic82[14]), "sq", ref _ic82[15])), ((V)("s")));
Call(bk_16, V.Undef, t_80, ((V)(500D)));
return default;
}, 1, "s", true))).Put("biscuit", Lit(ref _sh[11], _ln[11], ((V)("bone")), Lit(ref _sh[5], _ln[5], ((V)(24D)), ((V)((-10D))), ((V)((-10D)))), Fn((V _arrowThis91, int _argc84, V t_90, V _a87, V _a88, V _a89, V[] _rest85) => {
MC[] _mc93 = _mc;
IC[] _ic92 = _ic;
Invoke(Invoke(InvokeC(t_90, "to", ref _mc93[9], ((V)(200D)), Lit(ref _sh[10], _ln[10], ((V)(0.12)))), "osc", ((V)(2000D)), ((V)(10D)), Lit(ref _sh[8], _ln[8], Add(GetC(GetC(t_90, "B", ref _ic92[16]), "footL", ref _ic92[17]), ((V)(2.4))), GetC(GetC(t_90, "B", ref _ic92[18]), "footR", ref _ic92[19]), ((V)(16D))), Lit(ref _sh[9], _ln[9], GetC(GetC(t_90, "B", ref _ic92[20]), "footL", ref _ic92[21]), Add(GetC(GetC(t_90, "B", ref _ic92[22]), "footR", ref _ic92[23]), ((V)(2.4))), ((V)((-16D)))), ((V)("l"))), "osc", ((V)(800D)), ((V)(3D)), Lit(ref _sh[6], _ln[6], ((V)(0.3))), Lit(ref _sh[7], _ln[7], ((V)(0.05))), ((V)("o")));
Call(bk_16, V.Undef, t_90, ((V)(500D)));
return default;
}, 1, "s", true))).Put("prickle", Lit(ref _sh[14], _ln[14], ((V)("apple")), Arr(((V)("spark")), ((V)("head")), ((V)(2D))), Lit(ref _sh[12], _ln[12], ((V)(1D)), ((V)(0.3))), Fn((V _arrowThis101, int _argc94, V t_100, V _a97, V _a98, V _a99, V[] _rest95) => {
IC[] _ic102 = _ic;
return Call(sp_15, V.Undef, t_100, Lit(ref _sh[13], _ln[13], ((V)(1D)), Add(GetC(GetC(t_100, "B", ref _ic102[24]), "sq", ref _ic102[25]), ((V)(0.12))), ((V)((-10D))), ((V)((-10D)))), ((V)(1400D)), ((V)(2200D)));
}, 1, "s", true))).Put("truffle", Lit(ref _sh[17], _ln[17], ((V)("apple")), Lit(ref _sh[15], _ln[15], ((V)(18D))), Fn((V _arrowThis110, int _argc103, V t_109, V _a106, V _a107, V _a108, V[] _rest104) => {
IC[] _ic111 = _ic;
return Call(sp_15, V.Undef, t_109, Lit(ref _sh[16], _ln[16], Add(GetC(GetC(t_109, "B", ref _ic111[26]), "sq", ref _ic111[27]), ((V)(0.12))), ((V)(0.9)), ((V)(0.6))), ((V)(1600D)), ((V)(1400D)));
}, 1, "s", true))).Put("ribbit", Lit(ref _sh[21], _ln[21], ((V)("leaf")), Fn((V _arrowThis119, int _argc112, V t_118, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc123 = _mc;
IC[] _ic122 = _ic;
{
double i_120 = 0;
i_120 = 0D;
while (true) {
if (!((i_120 < 2D))) break;
InvokeC(InvokeC(InvokeC(t_118, "to", ref _mc123[10], ((V)(300D)), Lit(ref _sh[20], _ln[20], Add(GetC(GetC(t_118, "B", ref _ic122[36]), "sq", ref _ic122[37]), ((V)(0.06)))), ((V)("i"))), "to", ref _mc123[11], ((V)(500D)), Lit(ref _sh[19], _ln[19], ((V)((ToNum(GetC(GetC(t_118, "B", ref _ic122[32]), "sq", ref _ic122[33])) - 0.03))), Add(GetC(GetC(t_118, "B", ref _ic122[34]), "lift", ref _ic122[35]), ((V)(0.8)))), ((V)("o"))), "to", ref _mc123[12], ((V)(400D)), Lit(ref _sh[18], _ln[18], GetC(GetC(t_118, "B", ref _ic122[28]), "sq", ref _ic122[29]), GetC(GetC(t_118, "B", ref _ic122[30]), "lift", ref _ic122[31])), ((V)("s")));
i_120++;
}
}
Call(bk_16, V.Undef, t_118, ((V)(300D)));
return default;
}, 1, "s", true))).Put("nibbles", Lit(ref _sh[26], _ln[26], ((V)("nut")), Lit(ref _sh[22], _ln[22], ((V)(0.6))), Fn((V _arrowThis131, int _argc124, V t_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc133 = _mc;
IC[] _ic132 = _ic;
InvokeC(Invoke(InvokeC(t_130, "to", ref _mc133[13], ((V)(300D)), Lit(ref _sh[25], _ln[25], ((V)(0.9)))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[23], _ln[23], ((V)(0.15)), Add(GetC(GetC(t_130, "B", ref _ic132[38]), "htilt", ref _ic132[39]), ((V)(2D)))), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)((ToNum(GetC(GetC(t_130, "B", ref _ic132[40]), "htilt", ref _ic132[41])) - 2D)))), ((V)("s"))), "fx", ref _mc133[14], ((V)("crumb")), ((V)("head")));
Call(bk_16, V.Undef, t_130, ((V)(500D)));
return default;
}, 1, "s", true))).Put("quill", Lit(ref _sh[29], _ln[29], ((V)("flower")), Lit(ref _sh[27], _ln[27], ((V)(0.6))), Fn((V _arrowThis141, int _argc134, V t_140, V _a137, V _a138, V _a139, V[] _rest135) => {
IC[] _ic142 = _ic;
return Call(sp_15, V.Undef, t_140, Lit(ref _sh[28], _ln[28], ((V)(0.9)), ((V)(0.9)), Add(GetC(GetC(t_140, "B", ref _ic142[42]), "htilt", ref _ic142[43]), ((V)(5D)))), ((V)(1400D)), ((V)(1600D)));
}, 1, "s", true))).Put("waffles", Lit(ref _sh[34], _ln[34], ((V)("cookie")), Lit(ref _sh[30], _ln[30], ((V)(18D))), Fn((V _arrowThis150, int _argc143, V t_149, V _a146, V _a147, V _a148, V[] _rest144) => {
MC[] _mc152 = _mc;
IC[] _ic151 = _ic;
Invoke(InvokeC(t_149, "to", ref _mc152[15], ((V)(800D)), Lit(ref _sh[33], _ln[33], Add(GetC(GetC(t_149, "B", ref _ic151[48]), "sq", ref _ic151[49]), ((V)(0.1))), ((V)((ToNum(GetC(GetC(t_149, "B", ref _ic151[50]), "lift", ref _ic151[51])) - 1D)))), ((V)("s"))), "osc", ((V)(1600D)), ((V)(5D)), Lit(ref _sh[31], _ln[31], Add(GetC(GetC(t_149, "B", ref _ic151[44]), "footL", ref _ic151[45]), ((V)(2D)))), Lit(ref _sh[32], _ln[32], GetC(GetC(t_149, "B", ref _ic151[46]), "footL", ref _ic151[47])), ((V)("l")));
Call(bk_16, V.Undef, t_149, ((V)(600D)));
return default;
}, 1, "s", true))).Put("poppy", Lit(ref _sh[38], _ln[38], ((V)("carrot")), Lit(ref _sh[35], _ln[35], ((V)((-16D))), ((V)((-16D)))), Fn((V _arrowThis160, int _argc153, V t_159, V _a156, V _a157, V _a158, V[] _rest154) => {
Invoke(t_159, "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[36], _ln[36], ((V)(0.4)), ((V)((-0.1)))), Lit(ref _sh[37], _ln[37], ((V)(0D)), ((V)(0D))), ((V)("l")));
Call(ear_17, V.Undef, t_159, ((V)((-1D))), ((V)(10D)));
Call(bk_16, V.Undef, t_159, ((V)(400D)));
return default;
}, 1, "s", true))).Put("duchess", Lit(ref _sh[44], _ln[44], ((V)("fish")), Lit(ref _sh[39], _ln[39], ((V)(9D))), Lit(ref _sh[40], _ln[40], ((V)(8D))), Fn((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
MC[] _mc169 = _mc;
Invoke(InvokeC(t_167, "to", ref _mc169[16], ((V)(500D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[43], _ln[43], ((V)(30D))))), "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[41], _ln[41], ((V)(0.5))), Lit(ref _sh[42], _ln[42], ((V)(0.1))), ((V)("s")));
Call(bk_16, V.Undef, t_167, ((V)(500D)));
return default;
}, 1, "s", true))).Put("mamapaws", Lit(ref _sh[49], _ln[49], ((V)("heart")), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(3D))), Lit(ref _sh[45], _ln[45], ((V)(14D)), ((V)(14D)))), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(3D))), Lit(ref _sh[46], _ln[46], ((V)(10D)), ((V)(10D)), ((V)(0.6)))), Lit(ref _sh[47], _ln[47], ((V)(12D))), Fn((V _arrowThis177, int _argc170, V t_176, V _a173, V _a174, V _a175, V[] _rest171) => {
MC[] _mc178 = _mc;
InvokeC(InvokeC(InvokeC(t_176, "to", ref _mc178[17], ((V)(600D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(12D)), ((V)(1D))), Lit(ref _sh[48], _ln[48], ((V)(18D)), ((V)(18D)), ((V)(0.9))))), "fx", ref _mc178[18], ((V)("heart")), ((V)("head"))), "wait", ref _mc178[19], ((V)(1400D)));
Call(bk_16, V.Undef, t_176, ((V)(600D)));
return default;
}, 1, "s", true))).Put("nimbo", Lit(ref _sh[52], _ln[52], ((V)("sun")), Arr(((V)("drop")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis186, int _argc179, V t_185, V _a182, V _a183, V _a184, V[] _rest180) => {
MC[] _mc188 = _mc;
IC[] _ic187 = _ic;
InvokeC(Invoke(InvokeC(t_185, "fx", ref _mc188[20], ((V)("drop")), ((V)("body")), ((V)(3D))), "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[50], _ln[50], Add(GetC(GetC(t_185, "B", ref _ic187[52]), "sq", ref _ic187[53]), ((V)(0.06)))), Lit(ref _sh[51], _ln[51], GetC(GetC(t_185, "B", ref _ic187[54]), "sq", ref _ic187[55])), ((V)("s"))), "fx", ref _mc188[21], ((V)("drop")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_185, ((V)(400D)));
return default;
}, 1, "s", true))).Put("lumi", Lit(ref _sh[54], _ln[54], ((V)("star")), Arr(((V)("spark")), ((V)("head")), ((V)(4D))), Fn((V _arrowThis196, int _argc189, V t_195, V _a192, V _a193, V _a194, V[] _rest190) => {
MC[] _mc197 = _mc;
InvokeC(InvokeC(InvokeC(t_195, "to", ref _mc197[22], ((V)(600D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-8D)))), Lit(ref _sh[53], _ln[53], ((V)(40D))))), "fx", ref _mc197[23], ((V)("spark")), ((V)("head")), ((V)(2D))), "wait", ref _mc197[24], ((V)(1600D)));
Call(bk_16, V.Undef, t_195, ((V)(600D)));
return default;
}, 1, "s", true))).Put("bubbly", Lit(ref _sh[57], _ln[57], ((V)("bubble")), Arr(((V)("bubble")), ((V)("head"))), Fn((V _arrowThis205, int _argc198, V t_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc206 = _mc;
InvokeC(Invoke(t_204, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[55], _ln[55], ((V)(0.3)), ((V)(0.8))), Lit(ref _sh[56], _ln[56], ((V)((-0.3))), ((V)((-0.8)))), ((V)("s"))), "fx", ref _mc206[25], ((V)("bubble")), ((V)("head")));
Call(bk_16, V.Undef, t_204, ((V)(500D)));
return default;
}, 1, "s", true))).Put("twinkle", Lit(ref _sh[60], _ln[60], ((V)("moon")), ((V)("#c9962a")), Arr(((V)("spark")), ((V)("body")), ((V)(6D))), Fn((V _arrowThis214, int _argc207, V t_213, V _a210, V _a211, V _a212, V[] _rest208) => {
MC[] _mc215 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_213, "to", ref _mc215[26], ((V)(400D)), Lit(ref _sh[59], _ln[59], ((V)(1D)))), "fx", ref _mc215[27], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc215[28], ((V)(1200D))), "to", ref _mc215[29], ((V)(600D)), Lit(ref _sh[58], _ln[58], ((V)(0D))));
Call(bk_16, V.Undef, t_213, ((V)(400D)));
return default;
}, 1, "s", true))).Put("zappi", Lit(ref _sh[66], _ln[66], ((V)("bolt")), Lit(ref _sh[61], _ln[61], ((V)(1D))), Arr(((V)("spark")), ((V)("body")), ((V)(6D))), Fn((V _arrowThis223, int _argc216, V t_222, V _a219, V _a220, V _a221, V[] _rest217) => {
MC[] _mc224 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_222, "to", ref _mc224[30], ((V)(80D)), Lit(ref _sh[65], _ln[65], ((V)(0.7)), ((V)(0.5))), ((V)("o"))), "osc", ((V)(400D)), ((V)(4D)), Lit(ref _sh[63], _ln[63], ((V)((-0.5)))), Lit(ref _sh[64], _ln[64], ((V)(0.5))), ((V)("l"))), "fx", ref _mc224[31], ((V)("spark")), ((V)("body")), ((V)(3D))), "to", ref _mc224[32], ((V)(300D)), Lit(ref _sh[62], _ln[62], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_222, ((V)(400D)));
return default;
}, 1, "s", true))).Put("plip", Lit(ref _sh[69], _ln[69], ((V)("rainbow")), Arr(((V)("drop")), ((V)("head")), ((V)(3D))), Fn((V _arrowThis232, int _argc225, V t_231, V _a228, V _a229, V _a230, V[] _rest226) => {
MC[] _mc234 = _mc;
IC[] _ic233 = _ic;
Invoke(InvokeC(t_231, "fx", ref _mc234[33], ((V)("drop")), ((V)("head")), ((V)(2D))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[67], _ln[67], Add(GetC(GetC(t_231, "B", ref _ic233[56]), "sq", ref _ic233[57]), ((V)(0.06)))), Lit(ref _sh[68], _ln[68], ((V)((ToNum(GetC(GetC(t_231, "B", ref _ic233[58]), "sq", ref _ic233[59])) - 0.02)))), ((V)("o")));
Call(bk_16, V.Undef, t_231, ((V)(400D)));
return default;
}, 1, "s", true))).Put("breeze", Lit(ref _sh[72], _ln[72], ((V)("cloud")), Arr(((V)("gust")), ((V)("head"))), Fn((V _arrowThis242, int _argc235, V t_241, V _a238, V _a239, V _a240, V[] _rest236) => {
MC[] _mc243 = _mc;
InvokeC(InvokeC(InvokeC(t_241, "to", ref _mc243[34], ((V)(500D)), Lit(ref _sh[71], _ln[71], ((V)(0.6)), ((V)(0.2)))), "fx", ref _mc243[35], ((V)("gust")), ((V)("head"))), "to", ref _mc243[36], ((V)(700D)), Lit(ref _sh[70], _ln[70], ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(bk_16, V.Undef, t_241, ((V)(400D)));
return default;
}, 1, "s", true))).Put("dusty", Lit(ref _sh[73], _ln[73], ((V)("star")), Arr(((V)("dust")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis251, int _argc244, V t_250, V _a247, V _a248, V _a249, V[] _rest245) => {
MC[] _mc252 = _mc;
InvokeC(t_250, "fx", ref _mc252[37], ((V)("dust")), ((V)("body")), ((V)(3D)));
Call(ear_17, V.Undef, t_250, ((V)(1D)), ((V)(10D)));
Call(ear_17, V.Undef, t_250, ((V)((-1D))), ((V)(8D)));
Call(bk_16, V.Undef, t_250, ((V)(400D)));
return default;
}, 1, "s", true))).Put("aurora", Lit(ref _sh[77], _ln[77], ((V)("rainbow")), Lit(ref _sh[74], _ln[74], ((V)(1D))), Arr(((V)("drop")), ((V)("head")), ((V)(4D))), Fn((V _arrowThis260, int _argc253, V t_259, V _a256, V _a257, V _a258, V[] _rest254) => {
MC[] _mc261 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_259, "to", ref _mc261[38], ((V)(400D)), Lit(ref _sh[76], _ln[76], ((V)(1D))), ((V)("o"))), "fx", ref _mc261[39], ((V)("drop")), ((V)("head")), ((V)(4D))), "wait", ref _mc261[40], ((V)(800D))), "to", ref _mc261[41], ((V)(500D)), Lit(ref _sh[75], _ln[75], ((V)(0D)), ((V)(0.8)))), "wait", ref _mc261[42], ((V)(800D)));
Call(bk_16, V.Undef, t_259, ((V)(600D)));
return default;
}, 1, "s", true))).Put("mallow", Lit(ref _sh[79], _ln[79], ((V)("cup")), Fn((V _arrowThis269, int _argc262, V t_268, V _a265, V _a266, V _a267, V[] _rest263) => {
IC[] _ic270 = _ic;
return Call(sp_15, V.Undef, t_268, Lit(ref _sh[78], _ln[78], Add(GetC(GetC(t_268, "B", ref _ic270[60]), "sq", ref _ic270[61]), ((V)(0.18))), ((V)((ToNum(GetC(GetC(t_268, "B", ref _ic270[62]), "lift", ref _ic270[63])) - 1.4))), ((V)(0.9))), ((V)(2000D)), ((V)(1600D)));
}, 1, "s", true))).Put("bao", Lit(ref _sh[82], _ln[82], ((V)("star")), Arr(((V)("steam")), ((V)("head"))), Fn((V _arrowThis278, int _argc271, V t_277, V _a274, V _a275, V _a276, V[] _rest272) => {
MC[] _mc280 = _mc;
IC[] _ic279 = _ic;
InvokeC(Invoke(InvokeC(t_277, "fx", ref _mc280[43], ((V)("steam")), ((V)("head"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[80], _ln[80], Add(GetC(GetC(t_277, "B", ref _ic279[64]), "sq", ref _ic279[65]), ((V)(0.05)))), Lit(ref _sh[81], _ln[81], GetC(GetC(t_277, "B", ref _ic279[66]), "sq", ref _ic279[67])), ((V)("s"))), "fx", ref _mc280[44], ((V)("steam")), ((V)("head")));
Call(bk_16, V.Undef, t_277, ((V)(400D)));
return default;
}, 1, "s", true))).Put("dunkie", Lit(ref _sh[85], _ln[85], ((V)("cup")), Arr(((V)("sprinkle")), ((V)("head"))), Fn((V _arrowThis288, int _argc281, V t_287, V _a284, V _a285, V _a286, V[] _rest282) => {
MC[] _mc290 = _mc;
IC[] _ic289 = _ic;
InvokeC(Invoke(t_287, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[83], _ln[83], Add(GetC(GetC(t_287, "B", ref _ic289[68]), "tilt", ref _ic289[69]), ((V)(3D))), ((V)(0.6))), Lit(ref _sh[84], _ln[84], ((V)((ToNum(GetC(GetC(t_287, "B", ref _ic289[70]), "tilt", ref _ic289[71])) - 3D))), ((V)((-0.6)))), ((V)("s"))), "fx", ref _mc290[45], ((V)("sprinkle")), ((V)("head")));
Call(bk_16, V.Undef, t_287, ((V)(500D)));
return default;
}, 1, "s", true))).Put("frybo", Lit(ref _sh[88], _ln[88], ((V)("ketchup")), Lit(ref _sh[86], _ln[86], ((V)(1D))), Fn((V _arrowThis298, int _argc291, V t_297, V _a294, V _a295, V _a296, V[] _rest292) => {
MC[] _mc299 = _mc;
Call(sp_15, V.Undef, t_297, Lit(ref _sh[87], _ln[87], ((V)(0.8)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
InvokeC(t_297, "fx", ref _mc299[46], ((V)("salt")), ((V)("head")));
return default;
}, 1, "s", true))).Put("bunbun", Lit(ref _sh[91], _ln[91], ((V)("cheese")), Lit(ref _sh[89], _ln[89], ((V)(0.4))), Fn((V _arrowThis307, int _argc300, V t_306, V _a303, V _a304, V _a305, V[] _rest301) => {
return Call(sp_15, V.Undef, t_306, Lit(ref _sh[90], _ln[90], ((V)(0.3)), ((V)(0.3))), ((V)(1400D)), ((V)(1000D)));
}, 1, "s", true))).Put("choco", Lit(ref _sh[93], _ln[93], ((V)("heart")), Fn((V _arrowThis315, int _argc308, V t_314, V _a311, V _a312, V _a313, V[] _rest309) => {
return Call(sp_15, V.Undef, t_314, Lit(ref _sh[92], _ln[92], ((V)(0.45)), ((V)(1D))), ((V)(2000D)), ((V)(1800D)));
}, 1, "s", true))).Put("scoop", Lit(ref _sh[97], _ln[97], ((V)("cherry")), Lit(ref _sh[94], _ln[94], ((V)(1D))), Fn((V _arrowThis323, int _argc316, V t_322, V _a319, V _a320, V _a321, V[] _rest317) => {
Invoke(t_322, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[95], _ln[95], ((V)(0.8))), Lit(ref _sh[96], _ln[96], ((V)(0D))), ((V)("o")));
Call(bk_16, V.Undef, t_322, ((V)(400D)));
return default;
}, 1, "s", true))).Put("boba", Lit(ref _sh[101], _ln[101], ((V)("pearl")), Lit(ref _sh[98], _ln[98], ((V)(0.6))), Fn((V _arrowThis331, int _argc324, V t_330, V _a327, V _a328, V _a329, V[] _rest325) => {
Invoke(t_330, "osc", ((V)(1800D)), ((V)(3D)), Lit(ref _sh[99], _ln[99], ((V)(0.5)), ((V)(0.3))), Lit(ref _sh[100], _ln[100], ((V)(0D)), ((V)(0D))), ((V)("s")));
Call(bk_16, V.Undef, t_330, ((V)(400D)));
return default;
}, 1, "s", true))).Put("chefbun", Lit(ref _sh[104], _ln[104], ((V)("cake")), Fn((V _arrowThis339, int _argc332, V t_338, V _a335, V _a336, V _a337, V[] _rest333) => {
MC[] _mc340 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_338, "to", ref _mc340[47], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-13D)))), Lit(ref _sh[103], _ln[103], ((V)(34D))))), "wait", ref _mc340[48], ((V)(300D))), "to", ref _mc340[49], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-4D))), ((V)((-14D)))), Lit(ref _sh[102], _ln[102], ((V)(60D)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc340[50], ((V)("heart")), ((V)("head"))), "wait", ref _mc340[51], ((V)(500D)));
Call(bk_16, V.Undef, t_338, ((V)(600D)));
return default;
}, 1, "s", true))).Put("pip", Lit(ref _sh[108], _ln[108], ((V)("fish")), Lit(ref _sh[105], _ln[105], ((V)(120D)), ((V)(120D))), Fn((V _arrowThis348, int _argc341, V t_347, V _a344, V _a345, V _a346, V[] _rest342) => {
Invoke(t_347, "osc", ((V)(1400D)), ((V)(6D)), Lit(ref _sh[106], _ln[106], ((V)(26D)), ((V)(26D))), Lit(ref _sh[107], _ln[107], ((V)(4D)), ((V)(4D))), ((V)("o")));
Call(bk_16, V.Undef, t_347, ((V)(400D)));
return default;
}, 1, "s", true))).Put("jelli", Lit(ref _sh[112], _ln[112], ((V)("bubble")), Arr(((V)("bubble")), ((V)("head"))), Fn((V _arrowThis356, int _argc349, V t_355, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc360 = _mc;
IC[] _ic359 = _ic;
{
double i_357 = 0;
i_357 = 0D;
while (true) {
if (!((i_357 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_355, "to", ref _mc360[52], ((V)(400D)), Lit(ref _sh[111], _ln[111], Add(GetC(GetC(t_355, "B", ref _ic359[80]), "sq", ref _ic359[81]), ((V)(0.08)))), ((V)("i"))), "to", ref _mc360[53], ((V)(600D)), Lit(ref _sh[110], _ln[110], ((V)((ToNum(GetC(GetC(t_355, "B", ref _ic359[76]), "sq", ref _ic359[77])) - 0.04))), Add(GetC(GetC(t_355, "B", ref _ic359[78]), "lift", ref _ic359[79]), ((V)(0.8)))), ((V)("o"))), "to", ref _mc360[54], ((V)(500D)), Lit(ref _sh[109], _ln[109], GetC(GetC(t_355, "B", ref _ic359[72]), "sq", ref _ic359[73]), GetC(GetC(t_355, "B", ref _ic359[74]), "lift", ref _ic359[75])), ((V)("s")));
i_357++;
}
}
Call(bk_16, V.Undef, t_355, ((V)(300D)));
return default;
}, 1, "s", true))).Put("finn", Lit(ref _sh[116], _ln[116], ((V)("shell")), Lit(ref _sh[113], _ln[113], ((V)(24D))), Arr(((V)("drop")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis368, int _argc361, V t_367, V _a364, V _a365, V _a366, V[] _rest362) => {
MC[] _mc369 = _mc;
InvokeC(Invoke(t_367, "osc", ((V)(2000D)), ((V)(4D)), Lit(ref _sh[114], _ln[114], ((V)(20D))), Lit(ref _sh[115], _ln[115], ((V)((-20D)))), ((V)("s"))), "fx", ref _mc369[55], ((V)("drop")), ((V)("body")), ((V)(2D)));
Call(bk_16, V.Undef, t_367, ((V)(400D)));
return default;
}, 1, "s", true))).Put("sealy", Lit(ref _sh[121], _ln[121], ((V)("fish")), Fn((V _arrowThis377, int _argc370, V t_376, V _a373, V _a374, V _a375, V[] _rest371) => {
Invoke(Invoke(t_376, "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[119], _ln[119], ((V)(0.35))), Lit(ref _sh[120], _ln[120], ((V)(0.05))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[117], _ln[117], ((V)(2D)), ((V)((-2D))), ((V)(22D)), ((V)(22D))), Lit(ref _sh[118], _ln[118], ((V)(6D)), ((V)((-6D))), ((V)(12D)), ((V)(12D))), ((V)("o")));
Call(bk_16, V.Undef, t_376, ((V)(500D)));
return default;
}, 1, "s", true))).Put("puff", Lit(ref _sh[124], _ln[124], ((V)("bubble")), Arr(((V)("bubble")), ((V)("head"))), Fn((V _arrowThis385, int _argc378, V t_384, V _a381, V _a382, V _a383, V[] _rest379) => {
MC[] _mc386 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_384, "to", ref _mc386[56], ((V)(1200D)), Lit(ref _sh[123], _ln[123], ((V)(0.5)), ((V)(0.5))), ((V)("s"))), "fx", ref _mc386[57], ((V)("bubble")), ((V)("head"))), "wait", ref _mc386[58], ((V)(800D))), "to", ref _mc386[59], ((V)(1400D)), Lit(ref _sh[122], _ln[122], ((V)(0D)), ((V)(0D))), ((V)("s")));
Call(bk_16, V.Undef, t_384, ((V)(400D)));
return default;
}, 1, "s", true))).Put("shelly", Lit(ref _sh[129], _ln[129], ((V)("leaf")), Lit(ref _sh[125], _ln[125], ((V)(1D))), Lit(ref _sh[126], _ln[126], ((V)(0.35))), Fn((V _arrowThis394, int _argc387, V t_393, V _a390, V _a391, V _a392, V[] _rest388) => {
MC[] _mc397 = _mc;
IC[] _ic395 = _ic;
InvokeC(InvokeC(InvokeC(t_393, "to", ref _mc397[60], ((V)(700D)), Lit(ref _sh[128], _ln[128], ((V)(0.6))), ((V)("io"))), "wait", ref _mc397[61], ((V)(2000D))), "to", ref _mc397[62], ((V)(500D)), Lit(ref _sh[127], _ln[127], (GetC(GetC(t_393, "B", ref _ic395[82]), "hid", ref _ic395[83]) is var _t396 && Truthy(_t396) ? _t396 : ((V)(0D)))), ((V)("io")));
Call(bk_16, V.Undef, t_393, ((V)(400D)));
return default;
}, 1, "s", true))).Put("octo", Lit(ref _sh[132], _ln[132], ((V)("shell")), Lit(ref _sh[130], _ln[130], ((V)(1D))), Fn((V _arrowThis405, int _argc398, V t_404, V _a401, V _a402, V _a403, V[] _rest399) => {
return Call(sp_15, V.Undef, t_404, Lit(ref _sh[131], _ln[131], ((V)(0.8)), ((V)(0.6))), ((V)(1800D)), ((V)(1600D)));
}, 1, "s", true))).Put("marina", Lit(ref _sh[138], _ln[138], ((V)("pearl")), Lit(ref _sh[133], _ln[133], ((V)(0.6))), Fn((V _arrowThis413, int _argc406, V t_412, V _a409, V _a410, V _a411, V[] _rest407) => {
MC[] _mc414 = _mc;
InvokeC(Invoke(InvokeC(t_412, "to", ref _mc414[63], ((V)(500D)), Lit(ref _sh[137], _ln[137], ((V)(0.6))), ((V)("o"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[135], _ln[135], ((V)(0.5))), Lit(ref _sh[136], _ln[136], ((V)((-0.5)))), ((V)("s"))), "to", ref _mc414[64], ((V)(500D)), Lit(ref _sh[134], _ln[134], ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_412, ((V)(400D)));
return default;
}, 1, "s", true))).Put("pearl", Lit(ref _sh[141], _ln[141], ((V)("star")), Lit(ref _sh[139], _ln[139], ((V)(1D))), Arr(((V)("spark")), ((V)("head")), ((V)(4D))), Fn((V _arrowThis422, int _argc415, V t_421, V _a418, V _a419, V _a420, V[] _rest416) => {
MC[] _mc423 = _mc;
Call(sp_15, V.Undef, t_421, Lit(ref _sh[140], _ln[140], ((V)(1D))), ((V)(1800D)), ((V)(1400D)));
InvokeC(t_421, "fx", ref _mc423[65], ((V)("spark")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("pina", Lit(ref _sh[147], _ln[147], ((V)("sun")), Lit(ref _sh[142], _ln[142], ((V)(1D))), Fn((V _arrowThis431, int _argc424, V t_430, V _a427, V _a428, V _a429, V[] _rest425) => {
MC[] _mc432 = _mc;
InvokeC(Invoke(InvokeC(t_430, "to", ref _mc432[66], ((V)(300D)), Lit(ref _sh[146], _ln[146], ((V)(0.7))), ((V)("o"))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[144], _ln[144], ((V)(0.3))), Lit(ref _sh[145], _ln[145], ((V)(0D))), ((V)("s"))), "to", ref _mc432[67], ((V)(400D)), Lit(ref _sh[143], _ln[143], ((V)(0D))));
Call(bk_16, V.Undef, t_430, ((V)(400D)));
return default;
}, 1, "s", true))).Put("avo", Lit(ref _sh[151], _ln[151], ((V)("leaf")), Lit(ref _sh[148], _ln[148], ((V)(0.3))), Fn((V _arrowThis440, int _argc433, V t_439, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc441 = _mc;
InvokeC(InvokeC(InvokeC(t_439, "to", ref _mc441[68], ((V)(300D)), Lit(ref _sh[150], _ln[150], ((V)(0.8)))), "wait", ref _mc441[69], ((V)(1200D))), "to", ref _mc441[70], ((V)(400D)), Lit(ref _sh[149], _ln[149], ((V)(0D))));
Call(bk_16, V.Undef, t_439, ((V)(400D)));
return default;
}, 1, "s", true))).Put("berri", Lit(ref _sh[155], _ln[155], ((V)("cake")), Lit(ref _sh[152], _ln[152], ((V)(1D))), Fn((V _arrowThis449, int _argc442, V t_448, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc450 = _mc;
InvokeC(InvokeC(t_448, "to", ref _mc450[71], ((V)(120D)), Lit(ref _sh[154], _ln[154], ((V)(1D))), ((V)("o"))), "to", ref _mc450[72], ((V)(1000D)), Lit(ref _sh[153], _ln[153], ((V)(0D))));
Call(bk_16, V.Undef, t_448, ((V)(400D)));
return default;
}, 1, "s", true))).Put("lemmy", Lit(ref _sh[158], _ln[158], ((V)("cup")), Lit(ref _sh[156], _ln[156], ((V)(0.6))), Fn((V _arrowThis458, int _argc451, V t_457, V _a454, V _a455, V _a456, V[] _rest452) => {
return Call(sp_15, V.Undef, t_457, Lit(ref _sh[157], _ln[157], ((V)(0.8)), ((V)(0.5)), ((V)(0.2))), ((V)(1000D)), ((V)(900D)));
}, 1, "s", true))).Put("kiwi", Lit(ref _sh[161], _ln[161], ((V)("flower")), Lit(ref _sh[159], _ln[159], ((V)(1D))), Fn((V _arrowThis466, int _argc459, V t_465, V _a462, V _a463, V _a464, V[] _rest460) => {
return Call(sp_15, V.Undef, t_465, Lit(ref _sh[160], _ln[160], ((V)(0.6))), ((V)(1400D)), ((V)(1200D)));
}, 1, "s", true))).Put("melo", Lit(ref _sh[165], _ln[165], ((V)("sun")), Lit(ref _sh[162], _ln[162], ((V)(1D))), Fn((V _arrowThis474, int _argc467, V t_473, V _a470, V _a471, V _a472, V[] _rest468) => {
Invoke(t_473, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[163], _ln[163], ((V)(1D))), Lit(ref _sh[164], _ln[164], ((V)(0D))), ((V)("o")));
Call(bk_16, V.Undef, t_473, ((V)(400D)));
return default;
}, 1, "s", true))).Put("peachy", Lit(ref _sh[168], _ln[168], ((V)("flower")), Lit(ref _sh[166], _ln[166], ((V)(0.8))), Fn((V _arrowThis482, int _argc475, V t_481, V _a478, V _a479, V _a480, V[] _rest476) => {
return Call(sp_15, V.Undef, t_481, Lit(ref _sh[167], _ln[167], ((V)(1D)), ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1400D)));
}, 1, "s", true))).Put("pitaya", Lit(ref _sh[171], _ln[171], ((V)("moon")), Lit(ref _sh[169], _ln[169], ((V)(1D)), ((V)(1D))), Fn((V _arrowThis490, int _argc483, V t_489, V _a486, V _a487, V _a488, V[] _rest484) => {
return Call(sp_15, V.Undef, t_489, Lit(ref _sh[170], _ln[170], ((V)(0.7)), ((V)(0.5))), ((V)(1400D)), ((V)(1200D)));
}, 1, "s", true))).Put("tutti", Lit(ref _sh[174], _ln[174], ((V)("cherry")), Lit(ref _sh[172], _ln[172], ((V)(1D))), Arr(((V)("dust")), ((V)("body")), ((V)(3D))), Fn((V _arrowThis498, int _argc491, V t_497, V _a494, V _a495, V _a496, V[] _rest492) => {
MC[] _mc499 = _mc;
Call(sp_15, V.Undef, t_497, Lit(ref _sh[173], _ln[173], ((V)(0.6))), ((V)(1400D)), ((V)(1000D)));
InvokeC(t_497, "fx", ref _mc499[73], ((V)("dust")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("kiko", Lit(ref _sh[177], _ln[177], ((V)("leaf")), Arr(((V)("spark")), ((V)("head")), ((V)(3D))), Fn((V _arrowThis507, int _argc500, V t_506, V _a503, V _a504, V _a505, V[] _rest501) => {
MC[] _mc508 = _mc;
InvokeC(InvokeC(InvokeC(t_506, "to", ref _mc508[74], ((V)(90D)), Lit(ref _sh[176], _ln[176], ((V)((-10D))), ((V)((-10D)))), ((V)("o"))), "to", ref _mc508[75], ((V)(200D)), Lit(ref _sh[175], _ln[175], ((V)(3D)), ((V)(3D)))), "fx", ref _mc508[76], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_506, ((V)(400D)));
return default;
}, 1, "s", true))).Put("teddy", Lit(ref _sh[181], _ln[181], ((V)("honey")), Fn((V _arrowThis516, int _argc509, V t_515, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc517 = _mc;
Invoke(InvokeC(t_515, "to", ref _mc517[77], ((V)(500D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(14D)), ((V)((-4D)))), Lit(ref _sh[180], _ln[180], ((V)(26D)), ((V)(26D)), ((V)(1D)), ((V)(0.5))))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[178], _ln[178], ((V)(0.4))), Lit(ref _sh[179], _ln[179], ((V)(0D))), ((V)("s")));
Call(bk_16, V.Undef, t_515, ((V)(500D)));
return default;
}, 1, "s", true))).Put("hoot", Lit(ref _sh[186], _ln[186], ((V)("moon")), Lit(ref _sh[182], _ln[182], ((V)(1D)), ((V)(1D))), Fn((V _arrowThis525, int _argc518, V t_524, V _a521, V _a522, V _a523, V[] _rest519) => {
MC[] _mc526 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_524, "to", ref _mc526[78], ((V)(300D)), Lit(ref _sh[185], _ln[185], ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0D))), ((V)("o"))), "wait", ref _mc526[79], ((V)(1400D))), "to", ref _mc526[80], ((V)(400D)), Lit(ref _sh[184], _ln[184], ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0D)))), "to", ref _mc526[81], ((V)(400D)), Lit(ref _sh[183], _ln[183], ((V)(1D))));
Call(bk_16, V.Undef, t_524, ((V)(400D)));
return default;
}, 1, "s", true))).Put("leo", Lit(ref _sh[190], _ln[190], ((V)("crown")), Lit(ref _sh[187], _ln[187], ((V)(1D)), ((V)(1D))), Fn((V _arrowThis534, int _argc527, V t_533, V _a530, V _a531, V _a532, V[] _rest528) => {
MC[] _mc535 = _mc;
InvokeC(InvokeC(InvokeC(t_533, "to", ref _mc535[82], ((V)(400D)), Lit(ref _sh[189], _ln[189], ((V)(0.7)), ((V)(0.35)), ((V)(0.3))), ((V)("o"))), "wait", ref _mc535[83], ((V)(600D))), "to", ref _mc535[84], ((V)(600D)), Lit(ref _sh[188], _ln[188], ((V)(0D)), ((V)(0D)), ((V)(0D))));
Call(bk_16, V.Undef, t_533, ((V)(400D)));
return default;
}, 1, "s", true))).Put("panko", Lit(ref _sh[193], _ln[193], ((V)("bamboo")), Fn((V _arrowThis543, int _argc536, V t_542, V _a539, V _a540, V _a541, V[] _rest537) => {
Invoke(t_542, "osc", ((V)(2000D)), ((V)(6D)), Lit(ref _sh[191], _ln[191], ((V)(0.2)), ((V)(0.5))), Lit(ref _sh[192], _ln[192], ((V)(0D)), ((V)(0.2))), ((V)("s")));
Call(bk_16, V.Undef, t_542, ((V)(400D)));
return default;
}, 1, "s", true))).Put("acorn", Lit(ref _sh[196], _ln[196], ((V)("acorn")), Lit(ref _sh[194], _ln[194], ((V)(1D))), Fn((V _arrowThis551, int _argc544, V t_550, V _a547, V _a548, V _a549, V[] _rest545) => {
return Call(sp_15, V.Undef, t_550, Lit(ref _sh[195], _ln[195], ((V)(1D)), ((V)(0.5))), ((V)(1400D)), ((V)(1200D)));
}, 1, "s", true))).Put("fawn", Lit(ref _sh[198], _ln[198], ((V)("flower")), Lit(ref _sh[197], _ln[197], ((V)((-14D))), ((V)((-14D)))), Fn((V _arrowThis559, int _argc552, V t_558, V _a555, V _a556, V _a557, V[] _rest553) => {
MC[] _mc560 = _mc;
InvokeC(Call(ear_17, V.Undef, t_558, ((V)((-1D))), ((V)(12D))), "wait", ref _mc560[85], ((V)(500D)));
Call(ear_17, V.Undef, t_558, ((V)(1D)), ((V)(12D)));
Call(bk_16, V.Undef, t_558, ((V)(400D)));
return default;
}, 1, "s", true))).Put("moss", Lit(ref _sh[202], _ln[202], ((V)("drop")), Lit(ref _sh[199], _ln[199], ((V)(1D))), Fn((V _arrowThis568, int _argc561, V t_567, V _a564, V _a565, V _a566, V[] _rest562) => {
MC[] _mc569 = _mc;
InvokeC(Invoke(t_567, "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[200], _ln[200], ((V)(0.8))), Lit(ref _sh[201], _ln[201], ((V)(0D))), ((V)("o"))), "fx", ref _mc569[86], ((V)("dust")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_567, ((V)(400D)));
return default;
}, 1, "s", true))).Put("sprout", Lit(ref _sh[205], _ln[205], ((V)("sun")), Lit(ref _sh[203], _ln[203], ((V)(1D))), Fn((V _arrowThis577, int _argc570, V t_576, V _a573, V _a574, V _a575, V[] _rest571) => {
return Call(sp_15, V.Undef, t_576, Lit(ref _sh[204], _ln[204], ((V)(0.8))), ((V)(1800D)), ((V)(1800D)));
}, 1, "s", true))).Put("hana", Lit(ref _sh[211], _ln[211], ((V)("carrot")), Lit(ref _sh[206], _ln[206], ((V)(1D))), Fn((V _arrowThis585, int _argc578, V t_584, V _a581, V _a582, V _a583, V[] _rest579) => {
MC[] _mc586 = _mc;
InvokeC(Invoke(InvokeC(t_584, "to", ref _mc586[87], ((V)(400D)), Lit(ref _sh[210], _ln[210], ((V)(0.8)))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[208], _ln[208], ((V)(1D))), Lit(ref _sh[209], _ln[209], ((V)((-1D)))), ((V)("s"))), "to", ref _mc586[88], ((V)(400D)), Lit(ref _sh[207], _ln[207], ((V)(0D))));
Call(bk_16, V.Undef, t_584, ((V)(400D)));
return default;
}, 1, "s", true))).Put("boo", Lit(ref _sh[213], _ln[213], ((V)("heart")), Fn((V _arrowThis594, int _argc587, V t_593, V _a590, V _a591, V _a592, V[] _rest588) => {
return Call(sp_15, V.Undef, t_593, Lit(ref _sh[212], _ln[212], ((V)(0.45))), ((V)(1800D)), ((V)(1400D)));
}, 1, "s", true))).Put("pixie", Lit(ref _sh[216], _ln[216], ((V)("star")), Lit(ref _sh[214], _ln[214], ((V)(1D)), ((V)(0.6))), Arr(((V)("dust")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis602, int _argc595, V t_601, V _a598, V _a599, V _a600, V[] _rest596) => {
MC[] _mc603 = _mc;
Call(sp_15, V.Undef, t_601, Lit(ref _sh[215], _ln[215], ((V)(0.7)), ((V)(0.4))), ((V)(1400D)), ((V)(1000D)));
InvokeC(t_601, "fx", ref _mc603[89], ((V)("dust")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("floof", Lit(ref _sh[222], _ln[222], ((V)("snow")), Lit(ref _sh[217], _ln[217], ((V)(1D))), Fn((V _arrowThis611, int _argc604, V t_610, V _a607, V _a608, V _a609, V[] _rest605) => {
MC[] _mc612 = _mc;
InvokeC(Invoke(InvokeC(t_610, "to", ref _mc612[90], ((V)(200D)), Lit(ref _sh[221], _ln[221], ((V)(0.8))), ((V)("o"))), "osc", ((V)(700D)), ((V)(6D)), Lit(ref _sh[219], _ln[219], ((V)(0.5))), Lit(ref _sh[220], _ln[220], ((V)((-0.5)))), ((V)("l"))), "to", ref _mc612[91], ((V)(400D)), Lit(ref _sh[218], _ln[218], ((V)(0D))));
Call(bk_16, V.Undef, t_610, ((V)(400D)));
return default;
}, 1, "s", true))).Put("unibun", Lit(ref _sh[223], _ln[223], ((V)("rainbow")), Arr(((V)("spark")), ((V)("head")), ((V)(5D))), Fn((V _arrowThis620, int _argc613, V t_619, V _a616, V _a617, V _a618, V[] _rest614) => {
MC[] _mc621 = _mc;
InvokeC(t_619, "fx", ref _mc621[92], ((V)("spark")), ((V)("head")), ((V)(4D)));
Call(ear_17, V.Undef, t_619, ((V)((-1D))), ((V)(10D)));
Call(bk_16, V.Undef, t_619, ((V)(400D)));
return default;
}, 1, "s", true))).Put("gumdrop", Lit(ref _sh[226], _ln[226], ((V)("candy")), Lit(ref _sh[224], _ln[224], ((V)(1D))), Fn((V _arrowThis629, int _argc622, V t_628, V _a625, V _a626, V _a627, V[] _rest623) => {
return Call(sp_15, V.Undef, t_628, Lit(ref _sh[225], _ln[225], ((V)(0.8))), ((V)(1200D)), ((V)(1000D)));
}, 1, "s", true))).Put("ember", Lit(ref _sh[229], _ln[229], ((V)("fire")), ((V)("#e2621e")), Lit(ref _sh[227], _ln[227], ((V)(1D))), Fn((V _arrowThis637, int _argc630, V t_636, V _a633, V _a634, V _a635, V[] _rest631) => {
return Call(sp_15, V.Undef, t_636, Lit(ref _sh[228], _ln[228], ((V)(0.6))), ((V)(1600D)), ((V)(1400D)));
}, 1, "s", true))).Put("drako", Lit(ref _sh[235], _ln[235], ((V)("fire")), Lit(ref _sh[230], _ln[230], ((V)(1D)), ((V)(1D))), Fn((V _arrowThis645, int _argc638, V t_644, V _a641, V _a642, V _a643, V[] _rest639) => {
MC[] _mc646 = _mc;
Invoke(InvokeC(InvokeC(InvokeC(t_644, "to", ref _mc646[93], ((V)(400D)), Lit(ref _sh[234], _ln[234], ((V)(0.6)))), "to", ref _mc646[94], ((V)(200D)), Lit(ref _sh[233], _ln[233], ((V)(0D)))), "fx", ref _mc646[95], ((V)("steam")), ((V)("head"))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[231], _ln[231], ((V)(0.6))), Lit(ref _sh[232], _ln[232], ((V)((-0.6)))), ((V)("s")));
Call(bk_16, V.Undef, t_644, ((V)(400D)));
return default;
}, 1, "s", true))).Put("jinni", Lit(ref _sh[238], _ln[238], ((V)("star")), Lit(ref _sh[236], _ln[236], ((V)(1D)), ((V)(1D))), Fn((V _arrowThis654, int _argc647, V t_653, V _a650, V _a651, V _a652, V[] _rest648) => {
MC[] _mc655 = _mc;
Call(sp_15, V.Undef, t_653, Lit(ref _sh[237], _ln[237], ((V)(0.8)), ((V)(0.6))), ((V)(1600D)), ((V)(1400D)));
InvokeC(t_653, "fx", ref _mc655[96], ((V)("spark")), ((V)("body")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("cuppy", Lit(ref _sh[241], _ln[241], ((V)("cherry")), Arr(((V)("sprinkle")), ((V)("head"))), Fn((V _arrowThis663, int _argc656, V t_662, V _a659, V _a660, V _a661, V[] _rest657) => {
MC[] _mc665 = _mc;
IC[] _ic664 = _ic;
Invoke(InvokeC(t_662, "fx", ref _mc665[97], ((V)("sprinkle")), ((V)("head"))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[239], _ln[239], Add(GetC(GetC(t_662, "B", ref _ic664[84]), "sq", ref _ic664[85]), ((V)(0.04)))), Lit(ref _sh[240], _ln[240], GetC(GetC(t_662, "B", ref _ic664[86]), "sq", ref _ic664[87])), ((V)("o")));
Call(bk_16, V.Undef, t_662, ((V)(400D)));
return default;
}, 1, "s", true))).Put("chip", Lit(ref _sh[244], _ln[244], ((V)("cup")), Arr(((V)("crumb")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis673, int _argc666, V t_672, V _a669, V _a670, V _a671, V[] _rest667) => {
MC[] _mc674 = _mc;
InvokeC(Invoke(t_672, "osc", ((V)(800D)), ((V)(4D)), Lit(ref _sh[242], _ln[242], ((V)(0.5))), Lit(ref _sh[243], _ln[243], ((V)((-0.5)))), ((V)("l"))), "fx", ref _mc674[98], ((V)("crumb")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_672, ((V)(300D)));
return default;
}, 1, "s", true))).Put("twisty", Lit(ref _sh[247], _ln[247], ((V)("heart")), Arr(((V)("salt")), ((V)("head"))), Fn((V _arrowThis682, int _argc675, V t_681, V _a678, V _a679, V _a680, V[] _rest676) => {
MC[] _mc684 = _mc;
IC[] _ic683 = _ic;
InvokeC(Invoke(t_681, "osc", ((V)(2000D)), ((V)(2D)), Lit(ref _sh[245], _ln[245], Add(GetC(GetC(t_681, "B", ref _ic683[88]), "tilt", ref _ic683[89]), ((V)(4D)))), Lit(ref _sh[246], _ln[246], ((V)((ToNum(GetC(GetC(t_681, "B", ref _ic683[90]), "tilt", ref _ic683[91])) - 4D)))), ((V)("s"))), "fx", ref _mc684[99], ((V)("salt")), ((V)("head")));
Call(bk_16, V.Undef, t_681, ((V)(400D)));
return default;
}, 1, "s", true))).Put("crois", Lit(ref _sh[249], _ln[249], ((V)("cup")), Fn((V _arrowThis692, int _argc685, V t_691, V _a688, V _a689, V _a690, V[] _rest686) => {
IC[] _ic693 = _ic;
return Call(sp_15, V.Undef, t_691, Lit(ref _sh[248], _ln[248], ((V)(1.4)), Add(GetC(GetC(t_691, "B", ref _ic693[92]), "tilt", ref _ic693[93]), ((V)(3D))), ((V)(0.9))), ((V)(1800D)), ((V)(1200D)));
}, 1, "s", true))).Put("maca", Lit(ref _sh[254], _ln[254], ((V)("flower")), Fn((V _arrowThis701, int _argc694, V t_700, V _a697, V _a698, V _a699, V[] _rest695) => {
MC[] _mc703 = _mc;
IC[] _ic702 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_700, "to", ref _mc703[100], ((V)(100D)), Lit(ref _sh[253], _ln[253], Add(GetC(GetC(t_700, "B", ref _ic702[100]), "sq", ref _ic702[101]), ((V)(0.1)))), ((V)("o"))), "to", ref _mc703[101], ((V)(200D)), Lit(ref _sh[252], _ln[252], GetC(GetC(t_700, "B", ref _ic702[98]), "sq", ref _ic702[99]))), "wait", ref _mc703[102], ((V)(300D))), "to", ref _mc703[103], ((V)(100D)), Lit(ref _sh[251], _ln[251], Add(GetC(GetC(t_700, "B", ref _ic702[96]), "sq", ref _ic702[97]), ((V)(0.08)))), ((V)("o"))), "to", ref _mc703[104], ((V)(200D)), Lit(ref _sh[250], _ln[250], GetC(GetC(t_700, "B", ref _ic702[94]), "sq", ref _ic702[95])));
Call(bk_16, V.Undef, t_700, ((V)(300D)));
return default;
}, 1, "s", true))).Put("puddi", Lit(ref _sh[257], _ln[257], ((V)("cherry")), Fn((V _arrowThis711, int _argc704, V t_710, V _a707, V _a708, V _a709, V[] _rest705) => {
IC[] _ic712 = _ic;
Invoke(t_710, "osc", ((V)(1600D)), ((V)(6D)), Lit(ref _sh[255], _ln[255], Add(GetC(GetC(t_710, "B", ref _ic712[102]), "sq", ref _ic712[103]), ((V)(0.05))), ((V)(0.3))), Lit(ref _sh[256], _ln[256], ((V)((ToNum(GetC(GetC(t_710, "B", ref _ic712[104]), "sq", ref _ic712[105])) - 0.02))), ((V)((-0.3)))), ((V)("l")));
Call(bk_16, V.Undef, t_710, ((V)(400D)));
return default;
}, 1, "s", true))).Put("mochi", Lit(ref _sh[259], _ln[259], ((V)("berry")), Fn((V _arrowThis720, int _argc713, V t_719, V _a716, V _a717, V _a718, V[] _rest714) => {
IC[] _ic721 = _ic;
return Call(sp_15, V.Undef, t_719, Lit(ref _sh[258], _ln[258], Add(GetC(GetC(t_719, "B", ref _ic721[106]), "sq", ref _ic721[107]), ((V)(0.14))), ((V)(0.9))), ((V)(1800D)), ((V)(1400D)));
}, 1, "s", true))).Put("cakey", Lit(ref _sh[263], _ln[263], ((V)("star")), Fn((V _arrowThis729, int _argc722, V t_728, V _a725, V _a726, V _a727, V[] _rest723) => {
MC[] _mc731 = _mc;
IC[] _ic730 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_728, "to", ref _mc731[105], ((V)(500D)), Lit(ref _sh[262], _ln[262], ((V)(0.7)))), "to", ref _mc731[106], ((V)(600D)), Lit(ref _sh[261], _ln[261], ((V)(0D)), ((V)(0.2)), ((V)(0.5))), ((V)("o"))), "fx", ref _mc731[107], ((V)("gust")), ((V)("head"))), "to", ref _mc731[108], ((V)(300D)), Lit(ref _sh[260], _ln[260], ((V)(0D)), GetC(GetC(t_728, "B", ref _ic730[108]), "mw", ref _ic730[109])));
Call(bk_16, V.Undef, t_728, ((V)(400D)));
return default;
}, 1, "s", true))).Put("sugarplum", Lit(ref _sh[267], _ln[267], ((V)("candy")), Arr(((V)("spark")), ((V)("head")), ((V)(4D))), Fn((V _arrowThis739, int _argc732, V t_738, V _a735, V _a736, V _a737, V[] _rest733) => {
MC[] _mc740 = _mc;
InvokeC(Invoke(InvokeC(t_738, "to", ref _mc740[109], ((V)(400D)), Lit(ref _sh[266], _ln[266], ((V)(70D)), ((V)((-2D))), ((V)(0.9))), ((V)("o"))), "osc", ((V)(1400D)), ((V)(3D)), Lit(ref _sh[264], _ln[264], ((V)((-3D)))), Lit(ref _sh[265], _ln[265], ((V)(3D))), ((V)("s"))), "fx", ref _mc740[110], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_16, V.Undef, t_738, ((V)(500D)));
return default;
}, 1, "s", true))).Put("gourdy", Lit(ref _sh[270], _ln[270], ((V)("moon")), ((V)("#e2621e")), Fn((V _arrowThis748, int _argc741, V t_747, V _a744, V _a745, V _a746, V[] _rest742) => {
IC[] _ic749 = _ic;
Invoke(t_747, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[268], _ln[268], Add(GetC(GetC(t_747, "B", ref _ic749[110]), "tilt", ref _ic749[111]), ((V)(5D))), ((V)(1D))), Lit(ref _sh[269], _ln[269], ((V)((ToNum(GetC(GetC(t_747, "B", ref _ic749[112]), "tilt", ref _ic749[113])) - 5D))), ((V)((-1D)))), ((V)("s")));
Call(bk_16, V.Undef, t_747, ((V)(400D)));
return default;
}, 1, "s", true))).Put("batty", Lit(ref _sh[274], _ln[274], ((V)("moon")), Lit(ref _sh[271], _ln[271], ((V)(30D)), ((V)(30D))), Lit(ref _sh[272], _ln[272], ((V)(172D)), ((V)(172D))), Fn((V _arrowThis757, int _argc750, V t_756, V _a753, V _a754, V _a755, V[] _rest751) => {
return Call(sp_15, V.Undef, t_756, Lit(ref _sh[273], _ln[273], ((V)(70D)), ((V)(70D)), ((V)(12D)), ((V)((-12D)))), ((V)(1400D)), ((V)(1800D)));
}, 1, "s", true))).Put("kernel", Lit(ref _sh[277], _ln[277], ((V)("star")), Fn((V _arrowThis765, int _argc758, V t_764, V _a761, V _a762, V _a763, V[] _rest759) => {
MC[] _mc767 = _mc;
IC[] _ic766 = _ic;
InvokeC(InvokeC(InvokeC(t_764, "to", ref _mc767[111], ((V)(120D)), Lit(ref _sh[276], _ln[276], Add(GetC(GetC(t_764, "B", ref _ic766[118]), "lift", ref _ic766[119]), ((V)(2.4))), ((V)((ToNum(GetC(GetC(t_764, "B", ref _ic766[120]), "sq", ref _ic766[121])) - 0.06)))), ((V)("o"))), "to", ref _mc767[112], ((V)(240D)), Lit(ref _sh[275], _ln[275], GetC(GetC(t_764, "B", ref _ic766[114]), "lift", ref _ic766[115]), Add(GetC(GetC(t_764, "B", ref _ic766[116]), "sq", ref _ic766[117]), ((V)(0.04)))), ((V)("i"))), "fx", ref _mc767[113], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_16, V.Undef, t_764, ((V)(400D)));
return default;
}, 1, "s", true))).Put("hexie", Lit(ref _sh[279], _ln[279], ((V)("moon")), Arr(((V)("spark")), ((V)("head")), ((V)(4D))), Fn((V _arrowThis775, int _argc768, V t_774, V _a771, V _a772, V _a773, V[] _rest769) => {
MC[] _mc776 = _mc;
Call(sp_15, V.Undef, t_774, Lit(ref _sh[278], _ln[278], ((V)(0.7))), ((V)(1400D)), ((V)(1200D)));
InvokeC(t_774, "fx", ref _mc776[114], ((V)("spark")), ((V)("head")), ((V)(3D)));
return default;
}, 1, "s", true))).Put("mumbles", Lit(ref _sh[282], _ln[282], ((V)("candy")), Fn((V _arrowThis784, int _argc777, V t_783, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc786 = _mc;
IC[] _ic785 = _ic;
InvokeC(InvokeC(InvokeC(t_783, "to", ref _mc786[115], ((V)(900D)), Lit(ref _sh[281], _ln[281], ((V)(88D)), ((V)(88D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.2))), ((V)("io"))), "wait", ref _mc786[116], ((V)(1200D))), "to", ref _mc786[117], ((V)(900D)), Lit(ref _sh[280], _ln[280], GetC(GetC(t_783, "B", ref _ic785[122]), "armL", ref _ic785[123]), GetC(GetC(t_783, "B", ref _ic785[124]), "armR", ref _ic785[125]), GetC(GetC(t_783, "B", ref _ic785[126]), "hLy", ref _ic785[127]), GetC(GetC(t_783, "B", ref _ic785[128]), "hRy", ref _ic785[129]), ((V)(0D))), ((V)("io")));
Call(bk_16, V.Undef, t_783, ((V)(300D)));
return default;
}, 1, "s", true))).Put("hocus", Lit(ref _sh[283], _ln[283], ((V)("star")), Arr(((V)("spark")), ((V)("body")), ((V)(4D))), Fn((V _arrowThis794, int _argc787, V t_793, V _a790, V _a791, V _a792, V[] _rest788) => {
MC[] _mc795 = _mc;
InvokeC(InvokeC(InvokeC(t_793, "fx", ref _mc795[118], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc795[119], ((V)(800D))), "fx", ref _mc795[120], ((V)("spark")), ((V)("body")), ((V)(3D)));
Call(bk_16, V.Undef, t_793, ((V)(300D)));
return default;
}, 1, "s", true))).Put("countsquishula", Lit(ref _sh[288], _ln[288], ((V)("moon")), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(12D)), ((V)((-4D)))), Lit(ref _sh[284], _ln[284], ((V)(26D)), ((V)(26D)), ((V)(0D)), ((V)(0D)))), Fn((V _arrowThis803, int _argc796, V t_802, V _a799, V _a800, V _a801, V[] _rest797) => {
MC[] _mc804 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_802, "to", ref _mc804[121], ((V)(300D)), Lit(ref _sh[287], _ln[287], ((V)(0D)), ((V)(1D)), ((V)(0.6)), ((V)(0D))), ((V)("o"))), "wait", ref _mc804[122], ((V)(1200D))), "to", ref _mc804[123], ((V)(400D)), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(0D)))), "to", ref _mc804[124], ((V)(400D)), Lit(ref _sh[285], _ln[285], ((V)(1D))));
Call(bk_16, V.Undef, t_802, ((V)(400D)));
return default;
}, 1, "s", true))).V;
InvokeC(Object_keys(PROF_14), "forEach", ref _mc814[125], Fn((V _arrowThis812, int _argc805, V k_811, V _a808, V _a809, V _a810, V[] _rest806) => {
return Call(bedBuild_10, V.Undef, k_811, (GetK(B_18, k_811) is var _t813 && Truthy(_t813) ? _t813 : NewObj(0).V));
}, 1, "", true));
return default;
}, 1, "", false));
        }
    }
}
