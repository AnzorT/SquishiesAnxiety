// house-moves-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_moves_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(157);
_mc = NewMC(238);
_sh = new Shape[462];
_ln = new string[][] {
new string[] { "sit", "lift", "sq", "pitch" },
new string[] { "sit", "lift", "sq", "pitch" },
new string[] { "dn", "up" },
new string[] { "sit", "lift", "sq", "tilt" },
new string[] { "dn", "up", "pose", "lpose" },
new string[] { "sit" },
new string[] { "dn", "up", "pose", "lpose" },
new string[] { "pose", "lpose" },
new string[] { "armL", "armR" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "hLy", "hRy", "sq" },
new string[] { "close", "smile", "hap" },
new string[] { "curl", "wag", "close", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR" },
new string[] { "wag", "lift" },
new string[] { "wag", "lift" },
new string[] { "hap", "smile", "open" },
new string[] { "footR" },
new string[] { "footR" },
new string[] { "footR", "earR", "sqz", "tilt", "htilt", "open" },
new string[] { "armL", "armR", "hLy", "hRy", "tilt", "hap", "smile", "open", "footL", "footR" },
new string[] { "lpose", "gap", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "curl", "sq", "wide" },
new string[] { "curl", "sq", "close", "armL", "armR" },
new string[] { "curl", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR" },
new string[] { "tilt", "wag", "lift" },
new string[] { "tilt", "wag", "lift" },
new string[] { "hap", "smile", "sqz" },
new string[] { "sq", "smile", "close", "blush" },
new string[] { "lpose", "f", "lf" },
new string[] { "lift", "sq" },
new string[] { "dn", "up", "pose" },
new string[] { "armL", "armR" },
new string[] { "lift", "sq" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "sq" },
new string[] { "lpose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "open", "htilt" },
new string[] { "open", "htilt" },
new string[] { "puff", "armL", "armR" },
new string[] { "puff", "smile", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "hLx" },
new string[] { "hLx", "ly", "lx" },
new string[] { "armL", "armR", "blush", "sq" },
new string[] { "blush", "smile", "htilt" },
new string[] { "lpose", "gap", "f", "lf" },
new string[] { "lift", "sq" },
new string[] { "dn", "up", "pose" },
new string[] { "sq", "lift", "close", "smile", "footL", "footR" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "close", "open", "pitch" },
new string[] { "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "lift", "sq", "footL", "footR" },
new string[] { "lift", "sq", "hap", "open", "footL", "footR" },
new string[] { "sq" },
new string[] { "lift", "hap", "open" },
new string[] { "lpose", "gap", "f", "lf" },
new string[] { "pitch" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "tongue", "hRy" },
new string[] { "tongue", "hRy" },
new string[] { "armR", "close", "htilt" },
new string[] { "htilt", "close", "smile", "pitch" },
new string[] { "hRx", "armR" },
new string[] { "hRx", "armR" },
new string[] { "armR" },
new string[] { "pose", "lpose", "gap", "f", "lf" },
new string[] { "armL", "armR" },
new string[] { "lean", "tilt" },
new string[] { "lean", "tilt" },
new string[] { "close", "smile", "hap" },
new string[] { "close", "smile", "htilt" },
new string[] { "lpose", "f", "lf" },
new string[] { "sq", "lift" },
new string[] { "dn", "up", "pose" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "close", "smile" },
new string[] { "close" },
new string[] { "lpose", "gap", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "armR", "hap", "smile", "ly" },
new string[] { "armR", "close", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "turn", "x" },
new string[] { "turn", "x" },
new string[] { "sq", "close" },
new string[] { "gap", "f", "lf" },
new string[] { "wide", "hap", "smile" },
new string[] { "close", "open" },
new string[] { "gap", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "zap", "wide", "x" },
new string[] { "x" },
new string[] { "x" },
new string[] { "zap", "wide", "x" },
new string[] { "zap" },
new string[] { "zap" },
new string[] { "gap", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "lean", "open", "puff" },
new string[] { "open", "puff", "lean" },
new string[] { "lean", "close" },
new string[] { "f", "lf" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "f", "lf" },
new string[] { "spout" },
new string[] { "spout", "hap" },
new string[] { "glow", "close", "smile" },
new string[] { "glow", "close" },
new string[] { "gap", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq", "lift", "close", "wide" },
new string[] { "sq", "lift", "close", "smile" },
new string[] { "sq", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq", "lift", "hap", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "x", "tilt" },
new string[] { "x", "tilt" },
new string[] { "hap", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "fw", "hap", "smile" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fw", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq" },
new string[] { "split", "shuf" },
new string[] { "shuf" },
new string[] { "shuf" },
new string[] { "split", "hap", "smile" },
new string[] { "split", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "melt", "close", "smile" },
new string[] { "melt", "close", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "chb", "hap" },
new string[] { "chb", "hap" },
new string[] { "chb" },
new string[] { "chb" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sqz", "hap", "smile", "mw", "puff" },
new string[] { "x", "sq" },
new string[] { "x", "sq" },
new string[] { "sqz", "open", "mw", "puff" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "pitch" },
new string[] { "armR", "open", "hap" },
new string[] { "armR", "close", "smile" },
new string[] { "lpose", "pose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "hap", "smile" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "f", "lf" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq", "lift" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "gap", "f", "lf" },
new string[] { "open" },
new string[] { "open" },
new string[] { "hap", "smile" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "f", "lf" },
new string[] { "hLx", "hRx", "open" },
new string[] { "hLx", "hRx", "open" },
new string[] { "armL", "armR", "hap", "smile" },
new string[] { "tilt", "hap", "smile" },
new string[] { "f", "lf" },
new string[] { "dn" },
new string[] { "blo", "puff", "wide" },
new string[] { "blo", "puff", "wide" },
new string[] { "blo", "close" },
new string[] { "f", "lf" },
new string[] { "dn", "up" },
new string[] { "lx", "turn", "nk", "ly" },
new string[] { "lx", "turn" },
new string[] { "lx", "turn" },
new string[] { "nk", "ly" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "hid" },
new string[] { "gap", "f", "lf" },
new string[] { "sit" },
new string[] { "dn", "up", "pose" },
new string[] { "ow", "hap", "smile" },
new string[] { "ocl", "close" },
new string[] { "osp", "close" },
new string[] { "f", "lf" },
new string[] { "sit" },
new string[] { "dn", "up", "pose" },
new string[] { "tlf", "tsw" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "tlf", "tsw" },
new string[] { "htilt", "lean", "close", "smile" },
new string[] { "tlf", "close" },
new string[] { "f", "lf" },
new string[] { "glow", "wide", "hap" },
new string[] { "fflap", "hap", "smile" },
new string[] { "glow", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "crw" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "crw", "hap" },
new string[] { "crs", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "prw", "pp", "wide" },
new string[] { "prw", "pp", "wide" },
new string[] { "pr", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "stw" },
new string[] { "stw", "hap" },
new string[] { "lfl", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sqz", "mw", "open", "frown", "wide" },
new string[] { "x" },
new string[] { "x" },
new string[] { "sqz", "mw", "open", "frown" },
new string[] { "lfl", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "fzz", "sqz", "hap" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz", "sqz" },
new string[] { "fzz", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "open", "pitch", "hap", "smile" },
new string[] { "puff", "open", "pitch" },
new string[] { "puff", "open" },
new string[] { "sdj" },
new string[] { "sdj" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "tilt", "htilt" },
new string[] { "tilt", "htilt" },
new string[] { "armL", "armR", "blush", "close", "smile" },
new string[] { "blush", "lfl", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "wfl", "wsp", "hap", "smile" },
new string[] { "wsp", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "fR", "ly" },
new string[] { "fR", "ly" },
new string[] { "fL", "ly" },
new string[] { "fL", "ly", "hap" },
new string[] { "wfl", "hap" },
new string[] { "wfl", "close" },
new string[] { "f", "lf" },
new string[] { "htilt", "lean", "close", "smile" },
new string[] { "htilt", "lean" },
new string[] { "f", "lf" },
new string[] { "lean", "tilt" },
new string[] { "lean", "tilt" },
new string[] { "armL", "armR", "close", "smile", "hap", "blush" },
new string[] { "f", "lf" },
new string[] { "turn", "lx", "tfl" },
new string[] { "turn", "lx" },
new string[] { "turn", "lx", "tfl" },
new string[] { "wfl", "hap" },
new string[] { "tfl", "close" },
new string[] { "gap", "f", "lf" },
new string[] { "msh", "mfl" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "msh", "mfl" },
new string[] { "open", "wide", "mfl", "pitch" },
new string[] { "f", "lf" },
new string[] { "sq" },
new string[] { "open", "puff" },
new string[] { "open", "puff" },
new string[] { "armR" },
new string[] { "tilt", "hap", "smile" },
new string[] { "pose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "tfl", "tsw" },
new string[] { "tfl", "tsw" },
new string[] { "open" },
new string[] { "open" },
new string[] { "armL", "armR" },
new string[] { "tsw", "close" },
new string[] { "f", "lf" },
new string[] { "hap", "smile" },
new string[] { "ly", "sq" },
new string[] { "ly", "sq" },
new string[] { "f", "lf" },
new string[] { "cb" },
new string[] { "cb" },
new string[] { "csp", "close" },
new string[] { "f", "lf" },
new string[] { "blm", "hap", "smile" },
new string[] { "stw" },
new string[] { "stw" },
new string[] { "blm", "close" },
new string[] { "f", "lf" },
new string[] { "flR" },
new string[] { "flL", "flR" },
new string[] { "flL" },
new string[] { "tw" },
new string[] { "tw" },
new string[] { "flL", "flR", "close" },
new string[] { "f", "lf" },
new string[] { "gho" },
new string[] { "armL", "armR", "blush", "gho" },
new string[] { "flr", "hap" },
new string[] { "gho", "close" },
new string[] { "gap", "f", "lf" },
new string[] { "dn" },
new string[] { "wfl", "wsp", "hap" },
new string[] { "wfl", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq" },
new string[] { "fzz", "sqz", "hap" },
new string[] { "x" },
new string[] { "x" },
new string[] { "fzz", "sqz" },
new string[] { "lpose", "pose", "f", "lf" },
new string[] { "pitch", "close", "hap", "smile" },
new string[] { "pitch", "close" },
new string[] { "f", "lf" },
new string[] { "dn", "up" },
new string[] { "jig", "hap", "smile" },
new string[] { "jig", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "cfl", "hap", "wide" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "hap" },
new string[] { "cfl", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "tsw" },
new string[] { "tsw" },
new string[] { "open", "blush", "smile" },
new string[] { "puff", "open" },
new string[] { "puff" },
new string[] { "wfl", "wsp" },
new string[] { "tcu", "close" },
new string[] { "f", "lf" },
new string[] { "glo", "gwh", "hap", "smile" },
new string[] { "armL", "armR", "close" },
new string[] { "glo", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "htilt" },
new string[] { "htilt" },
new string[] { "hap", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "x" },
new string[] { "x" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "tilt", "lean" },
new string[] { "tilt", "lean" },
new string[] { "hap", "smile" },
new string[] { "lpose", "f", "lf" },
new string[] { "lean", "tilt", "close" },
new string[] { "lean", "tilt", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "sq", "hap" },
new string[] { "sq" },
new string[] { "lpose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "hap", "smile" },
new string[] { "sq", "x" },
new string[] { "sq", "x" },
new string[] { "sq" },
new string[] { "sq" },
new string[] { "lpose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "sq" },
new string[] { "sq", "lift", "armL", "armR", "close", "open" },
new string[] { "sq", "lift", "armL", "armR", "close", "open" },
new string[] { "sq", "close" },
new string[] { "lpose", "f", "lf" },
new string[] { "armL", "armR", "hLx", "hRx", "hLy", "hRy" },
new string[] { "open", "mw", "pitch", "hap", "smile" },
new string[] { "puff", "open", "mw", "pitch" },
new string[] { "puff", "pitch" },
new string[] { "lpose", "f", "lf" },
new string[] { "pitch" },
new string[] { "hRx" },
new string[] { "hRx" },
new string[] { "armR", "hRy", "smile", "close", "htilt" },
new string[] { "pose", "f", "lf" },
new string[] { "dn", "up" },
new string[] { "tilt", "x" },
new string[] { "tilt", "x" },
new string[] { "tilt", "close" },
new string[] { "f", "lf" },
new string[] { "armL", "armR", "close", "smile" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
new string[] { "hap" },
new string[] { "f", "lf" },
new string[] { "dn", "up" },
new string[] { "x", "footL", "footR" },
new string[] { "x", "footL", "footR" },
new string[] { "f", "lf" },
new string[] { "winkR", "smile" },
new string[] { "armR", "htilt" },
new string[] { "curl", "close" },
new string[] { "f", "lf" },
new string[] { "lean" },
new string[] { "lean" },
new string[] { "armL", "armR", "hLy", "hRy", "close", "open" },
new string[] { "f", "lf" },
new string[] { "armR", "ly", "close" },
new string[] { "f", "lf" },
new string[] { "pitch" },
new string[] { "smile", "open", "winkL" },
new string[] { "armL", "lean", "htilt" },
new string[] { "pose", "f", "lf" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[156]), ref _mc[237], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
V build_10 = default;
V hand_11 = default;
V both_12 = default;
V o_13 = default;
V sp_14 = default;
V bk_15 = default;
V FL_16 = default;
V SEA_17 = default;
V hop_18 = default;
V flt_19 = default;
V sea_20 = default;
V mk_21 = default;
if (_self2.IsNullish) _self2 = GlobalV;
{ V _t22 = H_9;
if (_t22.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t22));
{ V _t23 = Get(_t22, "build");
build_10 = _t23; }
{ V _t24 = Get(_t22, "hand");
hand_11 = _t24; }
{ V _t25 = Get(_t22, "both");
both_12 = _t25; }
{ V _t26 = Get(_t22, "o");
o_13 = _t26; } }
sp_14 = Fn((V _arrowThis37, int _argc27, V t_33, V v_34, V d_35, V hold_36, V[] _rest28) => {
MC[] _mc49 = _mc;
V ks_38 = default;
V b_39 = default;
ks_38 = Object_keys(v_34);
b_39 = NewObj(0).V;
InvokeC(ks_38, "forEach", ref _mc49[0], Fn((V _arrowThis47, int _argc40, V k_46, V _a43, V _a44, V _a45, V[] _rest41) => {
IC[] _ic48 = _ic;
return SetK(b_39, k_46, (!GetK(GetC(t_33, "B", ref _ic48[3]), k_46).IsNullish ? GetK(GetC(t_33, "B", ref _ic48[2]), k_46) : ((V)(0D))));
}, 1, "", true));
InvokeC(InvokeC(InvokeC(t_33, "to", ref _mc49[1], ((V)((ToNum((d_35 is var _t52 && Truthy(_t52) ? _t52 : ((V)(700D)))) * 0.4))), v_34, ((V)("o"))), "wait", ref _mc49[2], (hold_36 is var _t51 && Truthy(_t51) ? _t51 : ((V)(300D)))), "to", ref _mc49[3], ((V)((ToNum((d_35 is var _t50 && Truthy(_t50) ? _t50 : ((V)(700D)))) * 0.6))), b_39, ((V)("io")));
return t_33;
return default;
}, 4, "", true);
bk_15 = Fn((V _arrowThis61, int _argc53, V t_59, V d_60, V _a57, V _a58, V[] _rest54) => {
MC[] _mc63 = _mc;
return InvokeC(t_59, "back", ref _mc63[4], (d_60 is var _t62 && Truthy(_t62) ? _t62 : ((V)(420D))));
}, 2, "", true);
FL_16 = Call(o_13, V.Undef, Lit(ref _sh[0], _ln[0], ((V)(0D)), ((V)(1.4)), ((V)(0.02)), ((V)(0.04))), Call(both_12, V.Undef, ((V)(5D)), ((V)(1D))));
SEA_17 = Call(o_13, V.Undef, Lit(ref _sh[1], _ln[1], ((V)(0D)), ((V)((-1.8))), ((V)(0.13)), ((V)(0.08))), Call(both_12, V.Undef, ((V)(5D)), ((V)(2D))));
hop_18 = Lit(ref _sh[2], _ln[2], ((V)("hop")), ((V)("hop")));
flt_19 = Lit(ref _sh[4], _ln[4], ((V)("float")), ((V)("float")), FL_16, Lit(ref _sh[3], _ln[3], ((V)(0D)), ((V)(0.4)), ((V)(0.06)), ((V)((-5D)))));
sea_20 = Lit(ref _sh[6], _ln[6], ((V)("flop")), ((V)("flop")), SEA_17, Lit(ref _sh[5], _ln[5], ((V)(0D))));
mk_21 = Fn((V _arrowThis73, int _argc64, V key_70, V @base_71, V P_72, V _a69, V[] _rest65) => {
IC[] _ic74 = _ic;
return Call(build_10, V.Undef, key_70, Call(o_13, V.Undef, @base_71, P_72, Lit(ref _sh[7], _ln[7], Call(o_13, V.Undef, (GetC(@base_71, "pose", ref _ic74[4]) is var _t75 && Truthy(_t75) ? _t75 : NewObj(0).V), (GetC(P_72, "pose", ref _ic74[5]) is var _t76 && Truthy(_t76) ? _t76 : NewObj(0).V)), Call(o_13, V.Undef, (GetC(@base_71, "lpose", ref _ic74[6]) is var _t77 && Truthy(_t77) ? _t77 : NewObj(0).V), (GetC(P_72, "lpose", ref _ic74[7]) is var _t78 && Truthy(_t78) ? _t78 : NewObj(0).V)))));
}, 3, "", true);
Call(mk_21, V.Undef, ((V)("mittens")), hop_18, Lit(ref _sh[13], _ln[13], Lit(ref _sh[8], _ln[8], ((V)(68D)), ((V)(68D))), Arr(((V)("look")), Fn((V _arrowThis86, int _argc79, V t_85, V _a82, V _a83, V _a84, V[] _rest80) => {
MC[] _mc88 = _mc;
IC[] _ic87 = _ic;
Invoke(InvokeC(t_85, "to", ref _mc88[5], ((V)(320D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(5D)), ((V)(8D))), Lit(ref _sh[11], _ln[11], ((V)(0.65)), ((V)(0.9)), ((V)(0.4))))), "osc", ((V)(2600D)), ((V)(6D)), Lit(ref _sh[9], _ln[9], ((V)(11D)), ((V)(7D)), Add(GetC(GetC(t_85, "B", ref _ic87[8]), "sq", ref _ic87[9]), ((V)(0.012)))), Lit(ref _sh[10], _ln[10], ((V)(7D)), ((V)(11D)), GetC(GetC(t_85, "B", ref _ic87[10]), "sq", ref _ic87[11])), ((V)("s")));
Call(bk_15, V.Undef, t_85);
return default;
}, 1, "", true), ((V)("swing")), ((V)("ears")), ((V)("yawn"))), Arr(((V)("sigh")), Fn((V _arrowThis96, int _argc89, V t_95, V _a92, V _a93, V _a94, V[] _rest90) => {
Call(sp_14, V.Undef, t_95, Lit(ref _sh[12], _ln[12], ((V)(0.9)), ((V)(14D)), ((V)(0.9)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
return default;
}, 1, "", true), ((V)("doze")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("biscuit")), hop_18, Lit(ref _sh[22], _ln[22], Lit(ref _sh[14], _ln[14], ((V)(68D)), ((V)(68D))), Arr(((V)(1300D)), ((V)(2000D)), ((V)(1700D)), ((V)(2400D))), Arr(((V)("look")), Fn((V _arrowThis104, int _argc97, V t_103, V _a100, V _a101, V _a102, V[] _rest98) => {
MC[] _mc106 = _mc;
IC[] _ic105 = _ic;
Invoke(InvokeC(t_103, "to", ref _mc106[6], ((V)(200D)), Lit(ref _sh[17], _ln[17], ((V)(0.9)), ((V)(1D)), ((V)(0.3)))), "osc", ((V)(1600D)), ((V)(8D)), Lit(ref _sh[15], _ln[15], ((V)(26D)), Add(GetC(GetC(t_103, "B", ref _ic105[12]), "lift", ref _ic105[13]), ((V)(0.7)))), Lit(ref _sh[16], _ln[16], ((V)((-26D))), GetC(GetC(t_103, "B", ref _ic105[14]), "lift", ref _ic105[15])), ((V)("o")));
Call(bk_15, V.Undef, t_103);
return default;
}, 1, "", true), Fn((V _arrowThis114, int _argc107, V t_113, V _a110, V _a111, V _a112, V[] _rest108) => {
MC[] _mc115 = _mc;
Invoke(InvokeC(t_113, "to", ref _mc115[7], ((V)(360D)), Lit(ref _sh[20], _ln[20], ((V)(6D)), ((V)(18D)), ((V)(0.8)), ((V)((-4D))), ((V)((-8D))), ((V)(0.2))), ((V)("io"))), "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[18], _ln[18], ((V)(7.5))), Lit(ref _sh[19], _ln[19], ((V)(5.5))), ((V)("l")));
Call(bk_15, V.Undef, t_113, ((V)(360D)));
return default;
}, 1, "", true), ((V)("kick")), ((V)("pat"))), Arr(((V)("belly")), Fn((V _arrowThis123, int _argc116, V t_122, V _a119, V _a120, V _a121, V[] _rest117) => {
return Call(sp_14, V.Undef, t_122, Lit(ref _sh[21], _ln[21], ((V)(70D)), ((V)(70D)), ((V)((-2D))), ((V)((-2D))), ((V)((-8D))), ((V)(0.7)), ((V)(1D)), ((V)(0.3)), ((V)(4D)), ((V)(4D))), ((V)(1300D)), ((V)(1800D)));
}, 1, "", true), ((V)("doze")), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("prickle")), hop_18, Lit(ref _sh[27], _ln[27], Lit(ref _sh[23], _ln[23], ((V)(40D)), ((V)(40D)), ((V)(2D)), ((V)((-2D))), ((V)(2D)), ((V)(2D))), Arr(((V)("look")), Fn((V _arrowThis131, int _argc124, V t_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc133 = _mc;
IC[] _ic132 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_130, "to", ref _mc133[8], ((V)(380D)), Lit(ref _sh[25], _ln[25], ((V)(1D)), Add(GetC(GetC(t_130, "B", ref _ic132[18]), "sq", ref _ic132[19]), ((V)(0.14))), ((V)(1D)), ((V)((-10D))), ((V)((-10D)))), ((V)("io"))), "wait", ref _mc133[9], ((V)(1000D))), "to", ref _mc133[10], ((V)(180D)), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)((ToNum(GetC(GetC(t_130, "B", ref _ic132[16]), "sq", ref _ic132[17])) - 0.05))), ((V)(0.6))), ((V)("o"))), "fx", ref _mc133[11], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_15, V.Undef, t_130);
return default;
}, 1, "", true), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis141, int _argc134, V t_140, V _a137, V _a138, V _a139, V[] _rest135) => {
return Call(sp_14, V.Undef, t_140, Lit(ref _sh[26], _ln[26], ((V)(0.6)), ((V)(0.9))), ((V)(1400D)), ((V)(1200D)));
}, 1, "", true), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("truffle")), hop_18, Lit(ref _sh[33], _ln[33], Lit(ref _sh[28], _ln[28], ((V)(60D)), ((V)(60D))), Arr(((V)("look")), Fn((V _arrowThis149, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
MC[] _mc151 = _mc;
IC[] _ic150 = _ic;
Invoke(InvokeC(t_148, "to", ref _mc151[12], ((V)(260D)), Lit(ref _sh[31], _ln[31], ((V)(0.8)), ((V)(1D)), ((V)(0.4)))), "osc", ((V)(1500D)), ((V)(6D)), Lit(ref _sh[29], _ln[29], ((V)(3D)), ((V)(22D)), Add(GetC(GetC(t_148, "B", ref _ic150[20]), "lift", ref _ic150[21]), ((V)(0.5)))), Lit(ref _sh[30], _ln[30], ((V)((-3D))), ((V)((-22D))), GetC(GetC(t_148, "B", ref _ic150[22]), "lift", ref _ic150[23])), ((V)("s")));
Call(bk_15, V.Undef, t_148);
return default;
}, 1, "", true), ((V)("ears")), ((V)("giggle"))), Arr(((V)("doze")), ((V)("belly")), Fn((V _arrowThis159, int _argc152, V t_158, V _a155, V _a156, V _a157, V[] _rest153) => {
IC[] _ic160 = _ic;
return Call(sp_14, V.Undef, t_158, Lit(ref _sh[32], _ln[32], Add(GetC(GetC(t_158, "B", ref _ic160[24]), "sq", ref _ic160[25]), ((V)(0.12))), ((V)(1D)), ((V)(0.8)), ((V)(0.6))), ((V)(1500D)), ((V)(1400D)));
}, 1, "", true), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("ribbit")), Lit(ref _sh[35], _ln[35], ((V)("hop")), ((V)("hop")), Lit(ref _sh[34], _ln[34], ((V)((-1.2))), ((V)(0.08)))), Lit(ref _sh[40], _ln[40], Lit(ref _sh[36], _ln[36], ((V)(30D)), ((V)(30D))), Arr(((V)("look")), Fn((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
MC[] _mc172 = _mc;
IC[] _ic171 = _ic;
{
double i_169 = 0;
i_169 = 0D;
while (true) {
if (!((i_169 < 2D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_167, "to", ref _mc172[13], ((V)(110D)), Lit(ref _sh[39], _ln[39], Add(GetC(GetC(t_167, "B", ref _ic171[34]), "sq", ref _ic171[35]), ((V)(0.12)))), ((V)("i"))), "to", ref _mc172[14], ((V)(170D)), Lit(ref _sh[38], _ln[38], Add(GetC(GetC(t_167, "B", ref _ic171[30]), "lift", ref _ic171[31]), ((V)(5D))), ((V)((ToNum(GetC(GetC(t_167, "B", ref _ic171[32]), "sq", ref _ic171[33])) - 0.1))), ((V)(1D)), ((V)(0.4))), ((V)("o"))), "to", ref _mc172[15], ((V)(160D)), Lit(ref _sh[37], _ln[37], GetC(GetC(t_167, "B", ref _ic171[26]), "lift", ref _ic171[27]), Add(GetC(GetC(t_167, "B", ref _ic171[28]), "sq", ref _ic171[29]), ((V)(0.04)))), ((V)("i"))), "wait", ref _mc172[16], ((V)(160D)));
i_169++;
}
}
Call(bk_15, V.Undef, t_167);
return default;
}, 1, "", true), ((V)("giggle")), ((V)("swing"))), Arr(((V)("doze")), ((V)("sigh")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("nibbles")), Lit(ref _sh[41], _ln[41], ((V)("climb")), ((V)("hop"))), Lit(ref _sh[46], _ln[46], Arr(((V)("look")), Fn((V _arrowThis180, int _argc173, V t_179, V _a176, V _a177, V _a178, V[] _rest174) => {
MC[] _mc181 = _mc;
InvokeC(Invoke(InvokeC(t_179, "to", ref _mc181[17], ((V)(300D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)((-9D)))), Lit(ref _sh[44], _ln[44], ((V)(1D)), ((V)(24D)), ((V)(24D))))), "osc", ((V)(1800D)), ((V)(6D)), Lit(ref _sh[42], _ln[42], ((V)(0.25)), ((V)(3D))), Lit(ref _sh[43], _ln[43], ((V)(0D)), ((V)((-3D)))), ((V)("s"))), "fx", ref _mc181[18], ((V)("crumb")), ((V)("head")));
Call(bk_15, V.Undef, t_179);
return default;
}, 1, "", true), ((V)("kick")), ((V)("ears")), ((V)("swing"))), Arr(((V)("doze")), Fn((V _arrowThis189, int _argc182, V t_188, V _a185, V _a186, V _a187, V[] _rest183) => {
return Call(sp_14, V.Undef, t_188, Lit(ref _sh[45], _ln[45], ((V)(1D)), ((V)(1D)), ((V)(0.8))), ((V)(1200D)), ((V)(1400D)));
}, 1, "", true), ((V)("belly")), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("quill")), hop_18, Lit(ref _sh[52], _ln[52], Lit(ref _sh[47], _ln[47], ((V)(44D)), ((V)(44D)), ((V)(2D)), ((V)((-2D))), ((V)(2D)), ((V)(2D))), Arr(((V)(2200D)), ((V)(2800D)), ((V)(2000D))), Arr(((V)("look")), Fn((V _arrowThis197, int _argc190, V t_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc199 = _mc;
IC[] _ic198 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_196, "to", ref _mc199[19], ((V)(380D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[50], _ln[50], ((V)(40D)), ((V)(40D)), ((V)(0.9)), Add(GetC(GetC(t_196, "B", ref _ic198[36]), "sq", ref _ic198[37]), ((V)(0.04)))))), "wait", ref _mc199[20], ((V)(900D))), "to", ref _mc199[21], ((V)(260D)), Lit(ref _sh[49], _ln[49], ((V)(4D)), ((V)(0.4)), ((V)((-0.6))))), "wait", ref _mc199[22], ((V)(700D))), "to", ref _mc199[23], ((V)(220D)), Lit(ref _sh[48], _ln[48], ((V)(10D))));
Call(bk_15, V.Undef, t_196, ((V)(480D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), Fn((V _arrowThis207, int _argc200, V t_206, V _a203, V _a204, V _a205, V[] _rest201) => {
return Call(sp_14, V.Undef, t_206, Lit(ref _sh[51], _ln[51], ((V)(0.8)), ((V)(1D)), ((V)(7D))), ((V)(1200D)), ((V)(1000D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("waffles")), Lit(ref _sh[54], _ln[54], ((V)("flop")), ((V)("hop")), Lit(ref _sh[53], _ln[53], ((V)((-3.2))), ((V)(0.15)))), Lit(ref _sh[59], _ln[59], Arr(((V)("look")), Fn((V _arrowThis215, int _argc208, V t_214, V _a211, V _a212, V _a213, V[] _rest209) => {
MC[] _mc217 = _mc;
IC[] _ic216 = _ic;
InvokeC(InvokeC(t_214, "to", ref _mc217[24], ((V)(500D)), Lit(ref _sh[55], _ln[55], Add(GetC(GetC(t_214, "B", ref _ic216[38]), "sq", ref _ic216[39]), ((V)(0.1))), ((V)((ToNum(GetC(GetC(t_214, "B", ref _ic216[40]), "lift", ref _ic216[41])) - 1.2))), ((V)(0.75)), ((V)(0.9)), ((V)((-1D))), ((V)((-1D)))), ((V)("s"))), "wait", ref _mc217[25], ((V)(1600D)));
Call(bk_15, V.Undef, t_214, ((V)(600D)));
return default;
}, 1, "", true), ((V)("wag")), ((V)("bounce"))), Arr(((V)("doze")), Fn((V _arrowThis225, int _argc218, V t_224, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc227 = _mc;
IC[] _ic226 = _ic;
Invoke(InvokeC(t_224, "to", ref _mc227[26], ((V)(600D)), Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(0.15)), ((V)((ToNum(GetC(GetC(t_224, "B", ref _ic226[46]), "pitch", ref _ic226[47])) - 0.1))))), "osc", ((V)(3000D)), ((V)(3D)), Lit(ref _sh[56], _ln[56], Add(GetC(GetC(t_224, "B", ref _ic226[42]), "sq", ref _ic226[43]), ((V)(0.05)))), Lit(ref _sh[57], _ln[57], ((V)((ToNum(GetC(GetC(t_224, "B", ref _ic226[44]), "sq", ref _ic226[45])) - 0.02)))), ((V)("s")));
Call(bk_15, V.Undef, t_224);
return default;
}, 1, "", true), ((V)("sigh")), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("poppy")), Lit(ref _sh[60], _ln[60], ((V)("spin")), ((V)("hop"))), Lit(ref _sh[66], _ln[66], Lit(ref _sh[61], _ln[61], ((V)(24D)), ((V)(24D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)(1200D)), ((V)(2000D)), ((V)(1500D))), Arr(((V)("look")), Fn((V _arrowThis235, int _argc228, V t_234, V _a231, V _a232, V _a233, V[] _rest229) => {
MC[] _mc239 = _mc;
IC[] _ic238 = _ic;
{
double i_236 = 0;
i_236 = 0D;
while (true) {
if (!((i_236 < 3D))) break;
InvokeC(InvokeC(InvokeC(InvokeC(t_234, "to", ref _mc239[27], ((V)(110D)), Lit(ref _sh[64], _ln[64], Add(GetC(GetC(t_234, "B", ref _ic238[56]), "sq", ref _ic238[57]), ((V)(0.1)))), ((V)("i"))), "to", ref _mc239[28], ((V)(170D)), Lit(ref _sh[63], _ln[63], Add(GetC(GetC(t_234, "B", ref _ic238[52]), "lift", ref _ic238[53]), ((V)(4D))), ((V)((ToNum(GetC(GetC(t_234, "B", ref _ic238[54]), "sq", ref _ic238[55])) - 0.08))), ((V)(1D)), ((V)(0.5)), ((V)(2D)), ((V)(2D))), ((V)("o"))), "to", ref _mc239[29], ((V)(160D)), Lit(ref _sh[62], _ln[62], GetC(GetC(t_234, "B", ref _ic238[48]), "lift", ref _ic238[49]), GetC(GetC(t_234, "B", ref _ic238[50]), "sq", ref _ic238[51]), ((V)(0D)), ((V)(0D))), ((V)("i"))), "wait", ref _mc239[30], ((V)(140D)));
i_236++;
}
}
Call(bk_15, V.Undef, t_234);
return default;
}, 1, "", true), ((V)("swing")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("stretch")), Fn((V _arrowThis247, int _argc240, V t_246, V _a243, V _a244, V _a245, V[] _rest241) => {
IC[] _ic248 = _ic;
return Call(sp_14, V.Undef, t_246, Lit(ref _sh[65], _ln[65], Add(GetC(GetC(t_246, "B", ref _ic248[58]), "lift", ref _ic248[59]), ((V)(2D))), ((V)(1D)), ((V)(0.4))), ((V)(500D)), ((V)(100D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("duchess")), hop_18, Lit(ref _sh[76], _ln[76], Lit(ref _sh[67], _ln[67], ((V)(0.16))), Lit(ref _sh[68], _ln[68], ((V)(38D)), ((V)(38D)), ((V)(2D)), ((V)((-2D))), ((V)(2D)), ((V)(2D))), Arr(((V)(2400D)), ((V)(3000D)), ((V)(2600D))), Arr(((V)("look")), Fn((V _arrowThis256, int _argc249, V t_255, V _a252, V _a253, V _a254, V[] _rest250) => {
MC[] _mc257 = _mc;
Invoke(InvokeC(t_255, "to", ref _mc257[31], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(9D)), ((V)((-13D)))), Lit(ref _sh[71], _ln[71], ((V)(34D)), ((V)(0.7)), ((V)(6D))))), "osc", ((V)(1600D)), ((V)(5D)), Lit(ref _sh[69], _ln[69], ((V)(0.6)), ((V)((-15D)))), Lit(ref _sh[70], _ln[70], ((V)(0.1)), ((V)((-12D)))), ((V)("s")));
Call(bk_15, V.Undef, t_255);
return default;
}, 1, "", true), Fn((V _arrowThis265, int _argc258, V t_264, V _a261, V _a262, V _a263, V[] _rest259) => {
return Call(sp_14, V.Undef, t_264, Lit(ref _sh[72], _ln[72], ((V)(9D)), ((V)(0.55)), ((V)(0.6)), ((V)(0.28))), ((V)(1200D)), ((V)(1400D)));
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), Fn((V _arrowThis273, int _argc266, V t_272, V _a269, V _a270, V _a271, V[] _rest267) => {
MC[] _mc274 = _mc;
Invoke(InvokeC(t_272, "to", ref _mc274[32], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-6D)))), Lit(ref _sh[75], _ln[75], ((V)(46D))))), "osc", ((V)(2400D)), ((V)(4D)), Lit(ref _sh[73], _ln[73], ((V)((-2D))), ((V)(56D))), Lit(ref _sh[74], _ln[74], ((V)((-6D))), ((V)(46D))), ((V)("s")));
Call(bk_15, V.Undef, t_272);
return default;
}, 1, "", true), ((V)("doze")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("mamapaws")), hop_18, Lit(ref _sh[82], _ln[82], Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)(5D))), Lit(ref _sh[77], _ln[77], ((V)(14D)), ((V)(14D)))), Arr(((V)("look")), Fn((V _arrowThis282, int _argc275, V t_281, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc283 = _mc;
Invoke(InvokeC(InvokeC(t_281, "to", ref _mc283[33], ((V)(300D)), Lit(ref _sh[80], _ln[80], ((V)(0.6)), ((V)(1D)), ((V)(0.4)))), "fx", ref _mc283[34], ((V)("heart")), ((V)("head"))), "osc", ((V)(3200D)), ((V)(4D)), Lit(ref _sh[78], _ln[78], ((V)(1.4)), ((V)(2.4))), Lit(ref _sh[79], _ln[79], ((V)((-1.4))), ((V)((-2.4)))), ((V)("s")));
Call(bk_15, V.Undef, t_281);
return default;
}, 1, "", true), ((V)("wag")), ((V)("pat")), ((V)("yawn"))), Arr(((V)("doze")), ((V)("sigh")), ((V)("belly")), Fn((V _arrowThis291, int _argc284, V t_290, V _a287, V _a288, V _a289, V[] _rest285) => {
MC[] _mc292 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_290, Lit(ref _sh[81], _ln[81], ((V)(0.8)), ((V)(1D)), ((V)((-6D)))), ((V)(1400D)), ((V)(1400D))), "fx", ref _mc292[35], ((V)("heart")), ((V)("head")));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("nimbo")), Lit(ref _sh[84], _ln[84], ((V)("bounce")), ((V)("hop")), Lit(ref _sh[83], _ln[83], ((V)(0.15)), ((V)((-2.2))))), Lit(ref _sh[88], _ln[88], Lit(ref _sh[85], _ln[85], ((V)(32D)), ((V)(32D)), ((V)(2D)), ((V)((-2D))), ((V)(2D)), ((V)(2D))), Arr(((V)(2000D)), ((V)(2600D)), ((V)(2200D))), Arr(((V)("look")), Fn((V _arrowThis300, int _argc293, V t_299, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc301 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_299, "to", ref _mc301[36], ((V)(400D)), Lit(ref _sh[86], _ln[86], ((V)(0.6)), ((V)(0.5)))), "fx", ref _mc301[37], ((V)("drop")), ((V)("body")), ((V)(3D))), "wait", ref _mc301[38], ((V)(700D))), "fx", ref _mc301[39], ((V)("drop")), ((V)("body")), ((V)(3D))), "wait", ref _mc301[40], ((V)(700D)));
Call(bk_15, V.Undef, t_299);
return default;
}, 1, "", true), ((V)("nod")), ((V)("wiggle"))), Arr(((V)("doze")), Fn((V _arrowThis309, int _argc302, V t_308, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc310 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_308, "to", ref _mc310[41], ((V)(500D)), Lit(ref _sh[87], _ln[87], ((V)(1D)))), "fx", ref _mc310[42], ((V)("drop")), ((V)("body")), ((V)(2D))), "wait", ref _mc310[43], ((V)(900D))), "fx", ref _mc310[44], ((V)("drop")), ((V)("body")), ((V)(2D))), "wait", ref _mc310[45], ((V)(600D)));
Call(bk_15, V.Undef, t_308);
return default;
}, 1, "", true), ((V)("sigh")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("lumi")), hop_18, Lit(ref _sh[92], _ln[92], Lit(ref _sh[89], _ln[89], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis318, int _argc311, V t_317, V _a314, V _a315, V _a316, V[] _rest312) => {
MC[] _mc319 = _mc;
InvokeC(InvokeC(InvokeC(t_317, "to", ref _mc319[46], ((V)(450D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(2D)), ((V)((-10D)))), Lit(ref _sh[90], _ln[90], ((V)(80D)), ((V)(0.6)), ((V)(1D)), ((V)((-0.6))))), ((V)("io"))), "fx", ref _mc319[47], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc319[48], ((V)(1300D)));
Call(bk_15, V.Undef, t_317, ((V)(520D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("ears")), ((V)("hum"))), Arr(((V)("doze")), Fn((V _arrowThis327, int _argc320, V t_326, V _a323, V _a324, V _a325, V[] _rest321) => {
MC[] _mc328 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_326, Lit(ref _sh[91], _ln[91], ((V)(40D)), ((V)(0.8)), ((V)(1D))), ((V)(1200D)), ((V)(1400D))), "fx", ref _mc328[49], ((V)("spark")), ((V)("head")), ((V)(2D)));
}, 1, "", true), ((V)("sigh")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("bubbly")), flt_19, Lit(ref _sh[96], _ln[96], Arr(((V)(2200D)), ((V)(2600D))), Arr(((V)("look")), Fn((V _arrowThis336, int _argc329, V t_335, V _a332, V _a333, V _a334, V[] _rest330) => {
MC[] _mc337 = _mc;
InvokeC(Invoke(t_335, "osc", ((V)(3000D)), ((V)(2D)), Lit(ref _sh[93], _ln[93], ((V)(0.5)), ((V)(1D))), Lit(ref _sh[94], _ln[94], ((V)((-0.5))), ((V)((-1D)))), ((V)("s"))), "fx", ref _mc337[50], ((V)("spark")), ((V)("body")), ((V)(3D)));
Call(bk_15, V.Undef, t_335);
return default;
}, 1, "", true), ((V)("wiggle")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis345, int _argc338, V t_344, V _a341, V _a342, V _a343, V[] _rest339) => {
return Call(sp_14, V.Undef, t_344, Lit(ref _sh[95], _ln[95], ((V)(0.1)), ((V)(0.8))), ((V)(1400D)), ((V)(800D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("twinkle")), hop_18, Lit(ref _sh[99], _ln[99], Arr(((V)(1800D)), ((V)(2400D)), ((V)(2000D))), Arr(((V)("look")), ((V)("nod")), Fn((V _arrowThis353, int _argc346, V t_352, V _a349, V _a350, V _a351, V[] _rest347) => {
MC[] _mc354 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_352, "to", ref _mc354[51], ((V)(260D)), Lit(ref _sh[97], _ln[97], ((V)(0.7)), ((V)(0.8)), ((V)(1D))), ((V)("o"))), "fx", ref _mc354[52], ((V)("spark")), ((V)("body")), ((V)(5D))), "wait", ref _mc354[53], ((V)(500D))), "fx", ref _mc354[54], ((V)("spark")), ((V)("body")), ((V)(4D)));
Call(bk_15, V.Undef, t_352);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("doze")), ((V)("doze")), Fn((V _arrowThis362, int _argc355, V t_361, V _a358, V _a359, V _a360, V[] _rest356) => {
return Call(sp_14, V.Undef, t_361, Lit(ref _sh[98], _ln[98], ((V)(1D)), ((V)(0.15))), ((V)(1500D)), ((V)(2200D)));
}, 1, "", true), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("zappi")), Lit(ref _sh[100], _ln[100], ((V)("spin")), ((V)("hop"))), Lit(ref _sh[107], _ln[107], Arr(((V)(1200D)), ((V)(1800D)), ((V)(1500D))), Arr(((V)("look")), Fn((V _arrowThis370, int _argc363, V t_369, V _a366, V _a367, V _a368, V[] _rest364) => {
MC[] _mc371 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_369, "to", ref _mc371[55], ((V)(80D)), Lit(ref _sh[104], _ln[104], ((V)(1D)), ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(600D)), ((V)(6D)), Lit(ref _sh[102], _ln[102], ((V)((-0.8)))), Lit(ref _sh[103], _ln[103], ((V)(0.8))), ((V)("l"))), "fx", ref _mc371[56], ((V)("spark")), ((V)("body")), ((V)(6D))), "to", ref _mc371[57], ((V)(300D)), Lit(ref _sh[101], _ln[101], ((V)(0D)), ((V)(0D)), ((V)(0D))));
Call(bk_15, V.Undef, t_369);
return default;
}, 1, "", true), ((V)("kick")), ((V)("wiggle"))), Arr(((V)("sigh")), Fn((V _arrowThis379, int _argc372, V t_378, V _a375, V _a376, V _a377, V[] _rest373) => {
MC[] _mc380 = _mc;
InvokeC(InvokeC(InvokeC(t_378, "to", ref _mc380[58], ((V)(80D)), Lit(ref _sh[106], _ln[106], ((V)(0.6))), ((V)("o"))), "fx", ref _mc380[59], ((V)("spark")), ((V)("body")), ((V)(3D))), "to", ref _mc380[60], ((V)(400D)), Lit(ref _sh[105], _ln[105], ((V)(0D))));
return default;
}, 1, "", true), ((V)("doze")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("plip")), hop_18, Lit(ref _sh[112], _ln[112], Lit(ref _sh[108], _ln[108], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis388, int _argc381, V t_387, V _a384, V _a385, V _a386, V[] _rest382) => {
MC[] _mc390 = _mc;
IC[] _ic389 = _ic;
Invoke(InvokeC(t_387, "fx", ref _mc390[61], ((V)("drop")), ((V)("head")), ((V)(2D))), "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[109], _ln[109], Add(GetC(GetC(t_387, "B", ref _ic389[60]), "sq", ref _ic389[61]), ((V)(0.07)))), Lit(ref _sh[110], _ln[110], ((V)((ToNum(GetC(GetC(t_387, "B", ref _ic389[62]), "sq", ref _ic389[63])) - 0.03)))), ((V)("o")));
Call(bk_15, V.Undef, t_387);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis398, int _argc391, V t_397, V _a394, V _a395, V _a396, V[] _rest392) => {
MC[] _mc400 = _mc;
IC[] _ic399 = _ic;
return InvokeC(Call(sp_14, V.Undef, t_397, Lit(ref _sh[111], _ln[111], Add(GetC(GetC(t_397, "B", ref _ic399[64]), "sq", ref _ic399[65]), ((V)(0.1))), ((V)(0.9))), ((V)(1400D)), ((V)(1000D))), "fx", ref _mc400[62], ((V)("drop")), ((V)("body")), ((V)(2D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("breeze")), flt_19, Lit(ref _sh[116], _ln[116], Arr(((V)("look")), Fn((V _arrowThis408, int _argc401, V t_407, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc409 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_407, "to", ref _mc409[63], ((V)(300D)), Lit(ref _sh[114], _ln[114], ((V)(0.5)), ((V)(0.6)), ((V)((-1.4))))), "fx", ref _mc409[64], ((V)("gust")), ((V)("head"))), "to", ref _mc409[65], ((V)(500D)), Lit(ref _sh[113], _ln[113], ((V)(2D)), ((V)(0.1)), ((V)(0D))), ((V)("o"))), "wait", ref _mc409[66], ((V)(400D)));
Call(bk_15, V.Undef, t_407);
return default;
}, 1, "", true), ((V)("hum")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis417, int _argc410, V t_416, V _a413, V _a414, V _a415, V[] _rest411) => {
MC[] _mc418 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_416, Lit(ref _sh[115], _ln[115], ((V)(2.4)), ((V)(0.9))), ((V)(1600D)), ((V)(900D))), "fx", ref _mc418[67], ((V)("gust")), ((V)("head")));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("dusty")), hop_18, Lit(ref _sh[119], _ln[119], Arr(((V)("look")), ((V)("ears")), Fn((V _arrowThis426, int _argc419, V t_425, V _a422, V _a423, V _a424, V[] _rest420) => {
MC[] _mc428 = _mc;
IC[] _ic427 = _ic;
InvokeC(Invoke(InvokeC(t_425, "fx", ref _mc428[68], ((V)("dust")), ((V)("body")), ((V)(4D))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[117], _ln[117], Add(GetC(GetC(t_425, "B", ref _ic427[66]), "sq", ref _ic427[67]), ((V)(0.05)))), Lit(ref _sh[118], _ln[118], GetC(GetC(t_425, "B", ref _ic427[68]), "sq", ref _ic427[69])), ((V)("o"))), "fx", ref _mc428[69], ((V)("dust")), ((V)("body")), ((V)(3D)));
Call(bk_15, V.Undef, t_425);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("ears")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("aurora")), sea_20, Lit(ref _sh[124], _ln[124], Arr(((V)(2200D)), ((V)(2800D)), ((V)(2400D))), Arr(((V)("look")), Fn((V _arrowThis436, int _argc429, V t_435, V _a432, V _a433, V _a434, V[] _rest430) => {
MC[] _mc437 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_435, "to", ref _mc437[70], ((V)(300D)), Lit(ref _sh[121], _ln[121], ((V)(1D)), ((V)(0.6))), ((V)("o"))), "fx", ref _mc437[71], ((V)("drop")), ((V)("head")), ((V)(4D))), "wait", ref _mc437[72], ((V)(900D))), "to", ref _mc437[73], ((V)(400D)), Lit(ref _sh[120], _ln[120], ((V)(0D))));
Call(bk_15, V.Undef, t_435);
return default;
}, 1, "", true), Fn((V _arrowThis445, int _argc438, V t_444, V _a441, V _a442, V _a443, V[] _rest439) => {
return Call(sp_14, V.Undef, t_444, Lit(ref _sh[122], _ln[122], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true), ((V)("hum"))), Arr(((V)("doze")), Fn((V _arrowThis453, int _argc446, V t_452, V _a449, V _a450, V _a451, V[] _rest447) => {
return Call(sp_14, V.Undef, t_452, Lit(ref _sh[123], _ln[123], ((V)(0.8)), ((V)(1D))), ((V)(1800D)), ((V)(2000D)));
}, 1, "", true), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("mallow")), Lit(ref _sh[125], _ln[125], ((V)("bounce")), ((V)("hop"))), Lit(ref _sh[130], _ln[130], Lit(ref _sh[126], _ln[126], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis461, int _argc454, V t_460, V _a457, V _a458, V _a459, V[] _rest455) => {
MC[] _mc463 = _mc;
IC[] _ic462 = _ic;
InvokeC(InvokeC(InvokeC(t_460, "to", ref _mc463[74], ((V)(1200D)), Lit(ref _sh[128], _ln[128], Add(GetC(GetC(t_460, "B", ref _ic462[74]), "sq", ref _ic462[75]), ((V)(0.2))), ((V)((ToNum(GetC(GetC(t_460, "B", ref _ic462[76]), "lift", ref _ic462[77])) - 1.6))), ((V)(0.85)), ((V)(1D))), ((V)("s"))), "wait", ref _mc463[75], ((V)(800D))), "to", ref _mc463[76], ((V)(220D)), Lit(ref _sh[127], _ln[127], ((V)((ToNum(GetC(GetC(t_460, "B", ref _ic462[70]), "sq", ref _ic462[71])) - 0.08))), Add(GetC(GetC(t_460, "B", ref _ic462[72]), "lift", ref _ic462[73]), ((V)(1D))), ((V)(0D)), ((V)(0.4))), ((V)("o")));
Call(bk_15, V.Undef, t_460);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis471, int _argc464, V t_470, V _a467, V _a468, V _a469, V[] _rest465) => {
IC[] _ic472 = _ic;
return Call(sp_14, V.Undef, t_470, Lit(ref _sh[129], _ln[129], Add(GetC(GetC(t_470, "B", ref _ic472[78]), "sq", ref _ic472[79]), ((V)(0.14))), ((V)(1D))), ((V)(1800D)), ((V)(1200D)));
}, 1, "", true), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("bao")), hop_18, Lit(ref _sh[133], _ln[133], Lit(ref _sh[131], _ln[131], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis480, int _argc473, V t_479, V _a476, V _a477, V _a478, V[] _rest474) => {
MC[] _mc482 = _mc;
IC[] _ic481 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_479, "to", ref _mc482[77], ((V)(500D)), Lit(ref _sh[132], _ln[132], ((V)((ToNum(GetC(GetC(t_479, "B", ref _ic481[80]), "sq", ref _ic481[81])) - 0.07))), Add(GetC(GetC(t_479, "B", ref _ic481[82]), "lift", ref _ic481[83]), ((V)(1.4))), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc482[78], ((V)("steam")), ((V)("head"))), "wait", ref _mc482[79], ((V)(500D))), "fx", ref _mc482[80], ((V)("steam")), ((V)("head")));
Call(bk_15, V.Undef, t_479, ((V)(600D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("bounce"))), Arr(((V)("sigh")), Fn((V _arrowThis490, int _argc483, V t_489, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc491 = _mc;
InvokeC(InvokeC(InvokeC(t_489, "fx", ref _mc491[81], ((V)("steam")), ((V)("head"))), "wait", ref _mc491[82], ((V)(800D))), "fx", ref _mc491[83], ((V)("steam")), ((V)("head")));
return default;
}, 1, "", true), ((V)("doze")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("dunkie")), hop_18, Lit(ref _sh[138], _ln[138], Lit(ref _sh[134], _ln[134], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis499, int _argc492, V t_498, V _a495, V _a496, V _a497, V[] _rest493) => {
MC[] _mc500 = _mc;
InvokeC(Invoke(InvokeC(t_498, "to", ref _mc500[84], ((V)(200D)), Lit(ref _sh[137], _ln[137], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[135], _ln[135], ((V)(1.1)), ((V)(3D))), Lit(ref _sh[136], _ln[136], ((V)((-1.1))), ((V)((-3D)))), ((V)("s"))), "fx", ref _mc500[85], ((V)("sprinkle")), ((V)("head")));
Call(bk_15, V.Undef, t_498);
return default;
}, 1, "", true), ((V)("kick")), ((V)("yawn"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("frybo")), hop_18, Lit(ref _sh[144], _ln[144], Lit(ref _sh[139], _ln[139], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis508, int _argc501, V t_507, V _a504, V _a505, V _a506, V[] _rest502) => {
return Call(sp_14, V.Undef, t_507, Lit(ref _sh[140], _ln[140], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(900D)), ((V)(900D)));
}, 1, "", true), Fn((V _arrowThis516, int _argc509, V t_515, V _a512, V _a513, V _a514, V[] _rest510) => {
MC[] _mc517 = _mc;
InvokeC(Invoke(InvokeC(t_515, "fx", ref _mc517[86], ((V)("salt")), ((V)("head"))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[141], _ln[141], ((V)(0.8))), Lit(ref _sh[142], _ln[142], ((V)((-0.8)))), ((V)("l"))), "fx", ref _mc517[87], ((V)("salt")), ((V)("head")));
Call(bk_15, V.Undef, t_515, ((V)(300D)));
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), Fn((V _arrowThis525, int _argc518, V t_524, V _a521, V _a522, V _a523, V[] _rest519) => {
return Call(sp_14, V.Undef, t_524, Lit(ref _sh[143], _ln[143], ((V)(0.6)), ((V)(0.8))), ((V)(1400D)), ((V)(1200D)));
}, 1, "", true), ((V)("doze")), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("bunbun")), Lit(ref _sh[145], _ln[145], ((V)("spin")), ((V)("hop"))), Lit(ref _sh[153], _ln[153], Lit(ref _sh[146], _ln[146], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis533, int _argc526, V t_532, V _a529, V _a530, V _a531, V[] _rest527) => {
MC[] _mc535 = _mc;
IC[] _ic534 = _ic;
InvokeC(InvokeC(Invoke(InvokeC(t_532, "to", ref _mc535[88], ((V)(300D)), Lit(ref _sh[151], _ln[151], ((V)(0.4)), ((V)(0.8)), ((V)(1D))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[149], _ln[149], ((V)(0.6))), Lit(ref _sh[150], _ln[150], ((V)((-0.6)))), ((V)("s"))), "to", ref _mc535[89], ((V)(260D)), Lit(ref _sh[148], _ln[148], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc535[90], ((V)(160D)), Lit(ref _sh[147], _ln[147], Add(GetC(GetC(t_532, "B", ref _ic534[84]), "sq", ref _ic534[85]), ((V)(0.06)))), ((V)("o")));
Call(bk_15, V.Undef, t_532);
return default;
}, 1, "", true), ((V)("kick")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis543, int _argc536, V t_542, V _a539, V _a540, V _a541, V[] _rest537) => {
return Call(sp_14, V.Undef, t_542, Lit(ref _sh[152], _ln[152], ((V)(0.2)), ((V)(0.8))), ((V)(1200D)), ((V)(1000D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("choco")), hop_18, Lit(ref _sh[157], _ln[157], Lit(ref _sh[154], _ln[154], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis551, int _argc544, V t_550, V _a547, V _a548, V _a549, V[] _rest545) => {
return Call(sp_14, V.Undef, t_550, Lit(ref _sh[155], _ln[155], ((V)(0.3)), ((V)(0.75)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), Fn((V _arrowThis559, int _argc552, V t_558, V _a555, V _a556, V _a557, V[] _rest553) => {
return Call(sp_14, V.Undef, t_558, Lit(ref _sh[156], _ln[156], ((V)(0.45)), ((V)(1D)), ((V)(1D))), ((V)(2000D)), ((V)(1800D)));
}, 1, "", true), ((V)("doze")), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("scoop")), hop_18, Lit(ref _sh[163], _ln[163], Lit(ref _sh[158], _ln[158], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis567, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
Invoke(t_566, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[159], _ln[159], ((V)(1D)), ((V)(0.7))), Lit(ref _sh[160], _ln[160], ((V)(0D)), ((V)(0.4))), ((V)("o")));
Call(bk_15, V.Undef, t_566);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis575, int _argc568, V t_574, V _a571, V _a572, V _a573, V[] _rest569) => {
Invoke(t_574, "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[161], _ln[161], ((V)(0.6))), Lit(ref _sh[162], _ln[162], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("boba")), hop_18, Lit(ref _sh[169], _ln[169], Lit(ref _sh[164], _ln[164], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis583, int _argc576, V t_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc585 = _mc;
IC[] _ic584 = _ic;
InvokeC(InvokeC(Invoke(InvokeC(t_582, "to", ref _mc585[91], ((V)(300D)), Lit(ref _sh[168], _ln[168], ((V)(0.6)), ((V)(0.15)), ((V)(0.5)), ((V)((-0.3))))), "osc", ((V)(1200D)), ((V)(6D)), Lit(ref _sh[166], _ln[166], ((V)(0.5)), Add(GetC(GetC(t_582, "B", ref _ic584[86]), "sq", ref _ic584[87]), ((V)(0.02)))), Lit(ref _sh[167], _ln[167], ((V)((-0.5))), GetC(GetC(t_582, "B", ref _ic584[88]), "sq", ref _ic584[89])), ((V)("l"))), "to", ref _mc585[92], ((V)(200D)), Lit(ref _sh[165], _ln[165], ((V)(0D)), ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0D))), ((V)("o"))), "wait", ref _mc585[93], ((V)(400D)));
Call(bk_15, V.Undef, t_582);
return default;
}, 1, "", true), ((V)("kick")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("chefbun")), hop_18, Lit(ref _sh[174], _ln[174], Lit(ref _sh[170], _ln[170], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Lit(ref _sh[171], _ln[171], ((V)(0.1))), Arr(((V)("look")), Fn((V _arrowThis593, int _argc586, V t_592, V _a589, V _a590, V _a591, V[] _rest587) => {
MC[] _mc594 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_592, "to", ref _mc594[94], ((V)(380D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[173], _ln[173], ((V)(36D)), ((V)(0.8)), ((V)(1D))))), "wait", ref _mc594[95], ((V)(300D))), "to", ref _mc594[96], ((V)(260D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)((-6D))), ((V)((-16D)))), Lit(ref _sh[172], _ln[172], ((V)(70D)), ((V)(0.3)), ((V)(1D)))), ((V)("o"))), "fx", ref _mc594[97], ((V)("heart")), ((V)("head")));
Call(bk_15, V.Undef, t_592);
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("pip")), Lit(ref _sh[175], _ln[175], ((V)("slide")), ((V)("hop"))), Lit(ref _sh[181], _ln[181], Arr(((V)("look")), Fn((V _arrowThis602, int _argc595, V t_601, V _a598, V _a599, V _a600, V[] _rest596) => {
MC[] _mc603 = _mc;
Invoke(InvokeC(t_601, "to", ref _mc603[98], ((V)(160D)), Lit(ref _sh[178], _ln[178], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[176], _ln[176], ((V)(42D)), ((V)(42D))), Lit(ref _sh[177], _ln[177], ((V)(4D)), ((V)(4D))), ((V)("o")));
Call(bk_15, V.Undef, t_601);
return default;
}, 1, "", true), ((V)("kick")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis611, int _argc604, V t_610, V _a607, V _a608, V _a609, V[] _rest605) => {
Invoke(t_610, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[179], _ln[179], ((V)(24D)), ((V)(24D))), Lit(ref _sh[180], _ln[180], ((V)(0D)), ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("jelli")), flt_19, Lit(ref _sh[187], _ln[187], Arr(((V)(1800D)), ((V)(2400D)), ((V)(2000D))), Arr(((V)("look")), Fn((V _arrowThis619, int _argc612, V t_618, V _a615, V _a616, V _a617, V[] _rest613) => {
MC[] _mc623 = _mc;
IC[] _ic622 = _ic;
{
double i_620 = 0;
i_620 = 0D;
while (true) {
if (!((i_620 < 3D))) break;
InvokeC(InvokeC(InvokeC(t_618, "to", ref _mc623[99], ((V)(240D)), Lit(ref _sh[184], _ln[184], Add(GetC(GetC(t_618, "B", ref _ic622[98]), "sq", ref _ic622[99]), ((V)(0.1))), ((V)((ToNum(GetC(GetC(t_618, "B", ref _ic622[100]), "lift", ref _ic622[101])) - 0.4)))), ((V)("i"))), "to", ref _mc623[100], ((V)(420D)), Lit(ref _sh[183], _ln[183], ((V)((ToNum(GetC(GetC(t_618, "B", ref _ic622[94]), "sq", ref _ic622[95])) - 0.08))), Add(GetC(GetC(t_618, "B", ref _ic622[96]), "lift", ref _ic622[97]), ((V)(2D)))), ((V)("o"))), "to", ref _mc623[101], ((V)(380D)), Lit(ref _sh[182], _ln[182], GetC(GetC(t_618, "B", ref _ic622[90]), "sq", ref _ic622[91]), GetC(GetC(t_618, "B", ref _ic622[92]), "lift", ref _ic622[93])), ((V)("s")));
i_620++;
}
}
Call(bk_15, V.Undef, t_618);
return default;
}, 1, "", true), ((V)("hum")), Arr(((V)("wave")), ((V)(1D)))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis631, int _argc624, V t_630, V _a627, V _a628, V _a629, V[] _rest625) => {
IC[] _ic632 = _ic;
Invoke(t_630, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[185], _ln[185], Add(GetC(GetC(t_630, "B", ref _ic632[102]), "sq", ref _ic632[103]), ((V)(0.06)))), Lit(ref _sh[186], _ln[186], ((V)((ToNum(GetC(GetC(t_630, "B", ref _ic632[104]), "sq", ref _ic632[105])) - 0.04)))), ((V)("s")));
return default;
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("finn")), sea_20, Lit(ref _sh[195], _ln[195], Arr(((V)("look")), Fn((V _arrowThis640, int _argc633, V t_639, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc641 = _mc;
InvokeC(Invoke(InvokeC(t_639, "to", ref _mc641[102], ((V)(200D)), Lit(ref _sh[190], _ln[190], ((V)(0.8)), ((V)(1D)))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[188], _ln[188], ((V)(0.5))), Lit(ref _sh[189], _ln[189], ((V)(0.1))), ((V)("l"))), "fx", ref _mc641[103], ((V)("note")), ((V)("head")));
Call(bk_15, V.Undef, t_639);
return default;
}, 1, "", true), Fn((V _arrowThis649, int _argc642, V t_648, V _a645, V _a646, V _a647, V[] _rest643) => {
MC[] _mc650 = _mc;
InvokeC(Invoke(t_648, "osc", ((V)(1200D)), ((V)(4D)), Lit(ref _sh[191], _ln[191], ((V)(28D))), Lit(ref _sh[192], _ln[192], ((V)((-28D)))), ((V)("io"))), "fx", ref _mc650[104], ((V)("drop")), ((V)("body")), ((V)(4D)));
Call(bk_15, V.Undef, t_648);
return default;
}, 1, "", true), Arr(((V)("wave")), ((V)(1D)))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis658, int _argc651, V t_657, V _a654, V _a655, V _a656, V[] _rest652) => {
Invoke(t_657, "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[193], _ln[193], ((V)(14D))), Lit(ref _sh[194], _ln[194], ((V)((-14D)))), ((V)("s")));
return default;
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("sealy")), sea_20, Lit(ref _sh[200], _ln[200], Arr(((V)("look")), Fn((V _arrowThis666, int _argc659, V t_665, V _a662, V _a663, V _a664, V[] _rest660) => {
MC[] _mc667 = _mc;
Invoke(InvokeC(t_665, "to", ref _mc667[105], ((V)(300D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(1D)), ((V)((-4D)))), Lit(ref _sh[198], _ln[198], ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(1D))))), "osc", ((V)(1200D)), ((V)(5D)), Lit(ref _sh[196], _ln[196], ((V)(1D)), ((V)((-1D))), ((V)(0.5))), Lit(ref _sh[197], _ln[197], ((V)(6D)), ((V)((-6D))), ((V)(0.1))), ((V)("o")));
Call(bk_15, V.Undef, t_665);
return default;
}, 1, "", true), ((V)("wiggle")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), Fn((V _arrowThis675, int _argc668, V t_674, V _a671, V _a672, V _a673, V[] _rest669) => {
return Call(sp_14, V.Undef, t_674, Lit(ref _sh[199], _ln[199], ((V)((-9D))), ((V)(0.8)), ((V)(1D))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("puff")), Call(o_13, V.Undef, flt_19, Lit(ref _sh[201], _ln[201], ((V)("float")))), Lit(ref _sh[205], _ln[205], Arr(((V)("look")), Fn((V _arrowThis683, int _argc676, V t_682, V _a679, V _a680, V _a681, V[] _rest677) => {
MC[] _mc684 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_682, "to", ref _mc684[106], ((V)(500D)), Lit(ref _sh[203], _ln[203], ((V)(0.55)), ((V)(0.6)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc684[107], ((V)(700D))), "fx", ref _mc684[108], ((V)("bubble")), ((V)("head"))), "to", ref _mc684[109], ((V)(800D)), Lit(ref _sh[202], _ln[202], ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io"))), "fx", ref _mc684[110], ((V)("bubble")), ((V)("head")));
Call(bk_15, V.Undef, t_682);
return default;
}, 1, "", true), ((V)("hum")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis692, int _argc685, V t_691, V _a688, V _a689, V _a690, V[] _rest686) => {
return Call(sp_14, V.Undef, t_691, Lit(ref _sh[204], _ln[204], ((V)(0.3)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("shelly")), Lit(ref _sh[206], _ln[206], ((V)("climb")), ((V)("hop"))), Lit(ref _sh[215], _ln[215], Arr(((V)(2000D)), ((V)(2800D)), ((V)(2200D))), Arr(((V)("look")), Fn((V _arrowThis700, int _argc693, V t_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc701 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_699, "to", ref _mc701[111], ((V)(600D)), Lit(ref _sh[210], _ln[210], ((V)(1D)), ((V)((-0.3)))), ((V)("io"))), "to", ref _mc701[112], ((V)(500D)), Lit(ref _sh[209], _ln[209], ((V)((-1D))), ((V)((-0.3))))), "wait", ref _mc701[113], ((V)(500D))), "to", ref _mc701[114], ((V)(600D)), Lit(ref _sh[208], _ln[208], ((V)(1D)), ((V)(0.3)))), "wait", ref _mc701[115], ((V)(500D))), "to", ref _mc701[116], ((V)(500D)), Lit(ref _sh[207], _ln[207], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("io")));
Call(bk_15, V.Undef, t_699);
return default;
}, 1, "", true), Fn((V _arrowThis709, int _argc702, V t_708, V _a705, V _a706, V _a707, V[] _rest703) => {
MC[] _mc710 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_708, "to", ref _mc710[117], ((V)(400D)), Lit(ref _sh[212], _ln[212], ((V)(0.75))), ((V)("io"))), "wait", ref _mc710[118], ((V)(1200D))), "to", ref _mc710[119], ((V)(260D)), Lit(ref _sh[211], _ln[211], ((V)(0D))), ((V)("o"))), "fx", ref _mc710[120], ((V)("spark")), ((V)("head")), ((V)(2D)));
Call(bk_15, V.Undef, t_708);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("doze")), Fn((V _arrowThis718, int _argc711, V t_717, V _a714, V _a715, V _a716, V[] _rest712) => {
MC[] _mc719 = _mc;
InvokeC(InvokeC(InvokeC(t_717, "to", ref _mc719[121], ((V)(700D)), Lit(ref _sh[214], _ln[214], ((V)(0.5)))), "wait", ref _mc719[122], ((V)(2400D))), "to", ref _mc719[123], ((V)(400D)), Lit(ref _sh[213], _ln[213], ((V)(0D))));
return default;
}, 1, "", true), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("octo")), Lit(ref _sh[217], _ln[217], ((V)("bounce")), ((V)("hop")), Lit(ref _sh[216], _ln[216], ((V)(0D)))), Lit(ref _sh[221], _ln[221], Arr(((V)("look")), Fn((V _arrowThis727, int _argc720, V t_726, V _a723, V _a724, V _a725, V[] _rest721) => {
return Call(sp_14, V.Undef, t_726, Lit(ref _sh[218], _ln[218], ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), Fn((V _arrowThis735, int _argc728, V t_734, V _a731, V _a732, V _a733, V[] _rest729) => {
return Call(sp_14, V.Undef, t_734, Lit(ref _sh[219], _ln[219], ((V)(1D)), ((V)(0.7))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis743, int _argc736, V t_742, V _a739, V _a740, V _a741, V[] _rest737) => {
return Call(sp_14, V.Undef, t_742, Lit(ref _sh[220], _ln[220], ((V)(0.7)), ((V)(0.8))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("marina")), Lit(ref _sh[223], _ln[223], ((V)("slide")), ((V)("hop")), Lit(ref _sh[222], _ln[222], ((V)(0D)))), Lit(ref _sh[230], _ln[230], Arr(((V)("look")), Fn((V _arrowThis751, int _argc744, V t_750, V _a747, V _a748, V _a749, V[] _rest745) => {
MC[] _mc752 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_750, "to", ref _mc752[124], ((V)(400D)), Lit(ref _sh[227], _ln[227], ((V)(0.8)), ((V)(0.6))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(2D)), Lit(ref _sh[225], _ln[225], ((V)((-0.6)))), Lit(ref _sh[226], _ln[226], ((V)(0.6))), ((V)("s"))), "fx", ref _mc752[125], ((V)("drop")), ((V)("body")), ((V)(4D))), "to", ref _mc752[126], ((V)(400D)), Lit(ref _sh[224], _ln[224], ((V)(0D)), ((V)(0D))));
Call(bk_15, V.Undef, t_750);
return default;
}, 1, "", true), Fn((V _arrowThis760, int _argc753, V t_759, V _a756, V _a757, V _a758, V[] _rest754) => {
return Call(sp_14, V.Undef, t_759, Lit(ref _sh[228], _ln[228], ((V)((-10D))), ((V)((-1.4))), ((V)(0.6)), ((V)(1D))), ((V)(1000D)), ((V)(600D)));
}, 1, "", true), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis768, int _argc761, V t_767, V _a764, V _a765, V _a766, V[] _rest762) => {
return Call(sp_14, V.Undef, t_767, Lit(ref _sh[229], _ln[229], ((V)(0.5)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("pearl")), sea_20, Lit(ref _sh[234], _ln[234], Arr(((V)("look")), Fn((V _arrowThis776, int _argc769, V t_775, V _a772, V _a773, V _a774, V[] _rest770) => {
MC[] _mc777 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_775, Lit(ref _sh[231], _ln[231], ((V)(1D)), ((V)(0.3)), ((V)(0.6))), ((V)(1200D)), ((V)(1000D))), "fx", ref _mc777[127], ((V)("spark")), ((V)("head")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis785, int _argc778, V t_784, V _a781, V _a782, V _a783, V[] _rest779) => {
return Call(sp_14, V.Undef, t_784, Lit(ref _sh[232], _ln[232], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1200D)), ((V)(900D)));
}, 1, "", true), ((V)("hum"))), Arr(((V)("doze")), Fn((V _arrowThis793, int _argc786, V t_792, V _a789, V _a790, V _a791, V[] _rest787) => {
return Call(sp_14, V.Undef, t_792, Lit(ref _sh[233], _ln[233], ((V)(0.6)), ((V)(1D))), ((V)(1800D)), ((V)(1800D)));
}, 1, "", true), ((V)("sigh")))));
Call(mk_21, V.Undef, ((V)("pina")), hop_18, Lit(ref _sh[241], _ln[241], Lit(ref _sh[235], _ln[235], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis801, int _argc794, V t_800, V _a797, V _a798, V _a799, V[] _rest795) => {
MC[] _mc802 = _mc;
InvokeC(Invoke(InvokeC(t_800, "to", ref _mc802[128], ((V)(220D)), Lit(ref _sh[239], _ln[239], ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[237], _ln[237], ((V)(6D))), Lit(ref _sh[238], _ln[238], ((V)((-6D)))), ((V)("l"))), "to", ref _mc802[129], ((V)(300D)), Lit(ref _sh[236], _ln[236], ((V)(0D))));
Call(bk_15, V.Undef, t_800);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis810, int _argc803, V t_809, V _a806, V _a807, V _a808, V[] _rest804) => {
return Call(sp_14, V.Undef, t_809, Lit(ref _sh[240], _ln[240], ((V)(0.6)), ((V)(0.9))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("avo")), hop_18, Lit(ref _sh[246], _ln[246], Lit(ref _sh[242], _ln[242], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis818, int _argc811, V t_817, V _a814, V _a815, V _a816, V[] _rest812) => {
MC[] _mc819 = _mc;
InvokeC(InvokeC(InvokeC(t_817, "to", ref _mc819[130], ((V)(200D)), Lit(ref _sh[244], _ln[244], ((V)(1D)), ((V)(0.35)), ((V)(0.4))), ((V)("o"))), "wait", ref _mc819[131], ((V)(900D))), "to", ref _mc819[132], ((V)(300D)), Lit(ref _sh[243], _ln[243], ((V)(0D)), ((V)(0D)), ((V)(0D))));
Call(bk_15, V.Undef, t_817);
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("belly")), ((V)("doze")), Fn((V _arrowThis827, int _argc820, V t_826, V _a823, V _a824, V _a825, V[] _rest821) => {
return Call(sp_14, V.Undef, t_826, Lit(ref _sh[245], _ln[245], ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1000D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("berri")), hop_18, Lit(ref _sh[251], _ln[251], Lit(ref _sh[247], _ln[247], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis835, int _argc828, V t_834, V _a831, V _a832, V _a833, V[] _rest829) => {
MC[] _mc836 = _mc;
InvokeC(InvokeC(t_834, "to", ref _mc836[133], ((V)(120D)), Lit(ref _sh[249], _ln[249], ((V)(1D)), ((V)(0.7))), ((V)("o"))), "to", ref _mc836[134], ((V)(900D)), Lit(ref _sh[248], _ln[248], ((V)(0D))), ((V)("bk")));
Call(bk_15, V.Undef, t_834);
return default;
}, 1, "", true), ((V)("kick")), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis844, int _argc837, V t_843, V _a840, V _a841, V _a842, V[] _rest838) => {
return Call(sp_14, V.Undef, t_843, Lit(ref _sh[250], _ln[250], ((V)(0.6)), ((V)(0.8))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("lemmy")), hop_18, Lit(ref _sh[258], _ln[258], Lit(ref _sh[252], _ln[252], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis852, int _argc845, V t_851, V _a848, V _a849, V _a850, V[] _rest846) => {
MC[] _mc853 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_851, "to", ref _mc853[135], ((V)(200D)), Lit(ref _sh[256], _ln[256], ((V)(1D)), ((V)(0.4)), ((V)(0.12)), ((V)(0.4))), ((V)("o"))), "osc", ((V)(700D)), ((V)(7D)), Lit(ref _sh[254], _ln[254], ((V)(0.6))), Lit(ref _sh[255], _ln[255], ((V)((-0.6)))), ((V)("l"))), "to", ref _mc853[136], ((V)(200D)), Lit(ref _sh[253], _ln[253], ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0D)), ((V)(0.6))), ((V)("o"))), "wait", ref _mc853[137], ((V)(300D)));
Call(bk_15, V.Undef, t_851);
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis861, int _argc854, V t_860, V _a857, V _a858, V _a859, V[] _rest855) => {
return Call(sp_14, V.Undef, t_860, Lit(ref _sh[257], _ln[257], ((V)(0.5)), ((V)(0.9))), ((V)(1400D)), ((V)(1000D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("kiwi")), hop_18, Lit(ref _sh[265], _ln[265], Lit(ref _sh[259], _ln[259], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis869, int _argc862, V t_868, V _a865, V _a866, V _a867, V[] _rest863) => {
MC[] _mc870 = _mc;
InvokeC(Invoke(InvokeC(t_868, "to", ref _mc870[138], ((V)(220D)), Lit(ref _sh[263], _ln[263], ((V)(1D)), ((V)(0.6))), ((V)("o"))), "osc", ((V)(700D)), ((V)(6D)), Lit(ref _sh[261], _ln[261], ((V)(0.7))), Lit(ref _sh[262], _ln[262], ((V)((-0.7)))), ((V)("l"))), "to", ref _mc870[139], ((V)(400D)), Lit(ref _sh[260], _ln[260], ((V)(0D)), ((V)(0D)), ((V)(0.6))));
Call(bk_15, V.Undef, t_868);
return default;
}, 1, "", true), ((V)("kick")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis878, int _argc871, V t_877, V _a874, V _a875, V _a876, V[] _rest872) => {
return Call(sp_14, V.Undef, t_877, Lit(ref _sh[264], _ln[264], ((V)(0.4)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("melo")), hop_18, Lit(ref _sh[272], _ln[272], Lit(ref _sh[266], _ln[266], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis886, int _argc879, V t_885, V _a882, V _a883, V _a884, V[] _rest880) => {
MC[] _mc888 = _mc;
IC[] _ic887 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_885, "to", ref _mc888[140], ((V)(300D)), Lit(ref _sh[269], _ln[269], ((V)(0.7)), ((V)(0D)))), "to", ref _mc888[141], ((V)(120D)), Lit(ref _sh[268], _ln[268], ((V)(0D)), ((V)(0.4)), ((V)((ToNum(GetC(GetC(t_885, "B", ref _ic887[108]), "pitch", ref _ic887[109])) - 0.1)))), ((V)("o"))), "fx", ref _mc888[142], ((V)("seed")), ((V)("head"))), "to", ref _mc888[143], ((V)(300D)), Lit(ref _sh[267], _ln[267], ((V)(0D)), GetC(GetC(t_885, "B", ref _ic887[106]), "pitch", ref _ic887[107]), ((V)(0.8)), ((V)(1D)))), "wait", ref _mc888[144], ((V)(400D)));
Call(bk_15, V.Undef, t_885);
return default;
}, 1, "", true), ((V)("swing")), Fn((V _arrowThis896, int _argc889, V t_895, V _a892, V _a893, V _a894, V[] _rest890) => {
Invoke(t_895, "osc", ((V)(1000D)), ((V)(3D)), Lit(ref _sh[270], _ln[270], ((V)(1D))), Lit(ref _sh[271], _ln[271], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("peachy")), hop_18, Lit(ref _sh[278], _ln[278], Lit(ref _sh[273], _ln[273], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis904, int _argc897, V t_903, V _a900, V _a901, V _a902, V[] _rest898) => {
MC[] _mc905 = _mc;
Invoke(InvokeC(t_903, "to", ref _mc905[145], ((V)(400D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)((-12D)))), Lit(ref _sh[276], _ln[276], ((V)(30D)), ((V)(30D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))))), "osc", ((V)(1600D)), ((V)(2D)), Lit(ref _sh[274], _ln[274], ((V)(3D)), ((V)(6D))), Lit(ref _sh[275], _ln[275], ((V)((-3D))), ((V)((-6D)))), ((V)("s")));
Call(bk_15, V.Undef, t_903);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis913, int _argc906, V t_912, V _a909, V _a910, V _a911, V[] _rest907) => {
return Call(sp_14, V.Undef, t_912, Lit(ref _sh[277], _ln[277], ((V)(0.9)), ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("pitaya")), hop_18, Lit(ref _sh[282], _ln[282], Lit(ref _sh[279], _ln[279], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis921, int _argc914, V t_920, V _a917, V _a918, V _a919, V[] _rest915) => {
MC[] _mc922 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_920, Lit(ref _sh[280], _ln[280], ((V)(1D)), ((V)(0.6)), ((V)(0.8)), ((V)(1D))), ((V)(1400D)), ((V)(1000D))), "fx", ref _mc922[146], ((V)("spark")), ((V)("body")), ((V)(4D)));
}, 1, "", true), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis930, int _argc923, V t_929, V _a926, V _a927, V _a928, V[] _rest924) => {
return Call(sp_14, V.Undef, t_929, Lit(ref _sh[281], _ln[281], ((V)(0.8)), ((V)(0.9))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("tutti")), hop_18, Lit(ref _sh[289], _ln[289], Arr(((V)("look")), Fn((V _arrowThis938, int _argc931, V t_937, V _a934, V _a935, V _a936, V[] _rest932) => {
MC[] _mc939 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_937, "to", ref _mc939[147], ((V)(300D)), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)((-0.8))), ((V)(0.8))), ((V)("o"))), "to", ref _mc939[148], ((V)(400D)), Lit(ref _sh[285], _ln[285], ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc939[149], ((V)(300D)), Lit(ref _sh[284], _ln[284], ((V)(1D)), ((V)((-0.8)))), ((V)("o"))), "to", ref _mc939[150], ((V)(400D)), Lit(ref _sh[283], _ln[283], ((V)(0D)), ((V)(0D))), ((V)("i")));
Call(bk_15, V.Undef, t_937);
return default;
}, 1, "", true), ((V)("swing")), Fn((V _arrowThis947, int _argc940, V t_946, V _a943, V _a944, V _a945, V[] _rest941) => {
MC[] _mc948 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_946, Lit(ref _sh[287], _ln[287], ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(900D))), "fx", ref _mc948[151], ((V)("dust")), ((V)("body")), ((V)(3D)));
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis956, int _argc949, V t_955, V _a952, V _a953, V _a954, V[] _rest950) => {
return Call(sp_14, V.Undef, t_955, Lit(ref _sh[288], _ln[288], ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("kiko")), hop_18, Lit(ref _sh[292], _ln[292], Arr(((V)("look")), Fn((V _arrowThis964, int _argc957, V t_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc965 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_963, "to", ref _mc965[152], ((V)(300D)), Lit(ref _sh[291], _ln[291], ((V)((-10D))), ((V)((-1.4))))), "to", ref _mc965[153], ((V)(360D)), Lit(ref _sh[290], _ln[290], ((V)(9D)), ((V)(1.4)), ((V)(0.6)), ((V)(1D))), ((V)("o"))), "fx", ref _mc965[154], ((V)("spark")), ((V)("head")), ((V)(3D))), "wait", ref _mc965[155], ((V)(500D)));
Call(bk_15, V.Undef, t_963);
return default;
}, 1, "", true), ((V)("swing")), ((V)("ears"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("teddy")), hop_18, Lit(ref _sh[296], _ln[296], Arr(((V)("look")), Fn((V _arrowThis973, int _argc966, V t_972, V _a969, V _a970, V _a971, V[] _rest967) => {
MC[] _mc974 = _mc;
Invoke(InvokeC(InvokeC(t_972, "to", ref _mc974[156], ((V)(450D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(14D)), ((V)((-6D)))), Lit(ref _sh[295], _ln[295], ((V)(30D)), ((V)(30D)), ((V)(0.8)), ((V)(1D)), ((V)(0.6)), ((V)(0.6))))), "fx", ref _mc974[157], ((V)("heart")), ((V)("head"))), "osc", ((V)(2000D)), ((V)(2D)), Lit(ref _sh[293], _ln[293], ((V)(1.2)), ((V)(2D))), Lit(ref _sh[294], _ln[294], ((V)((-1.2))), ((V)((-2D)))), ((V)("s")));
Call(bk_15, V.Undef, t_972, ((V)(500D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("ears")), ((V)("yawn"))), Arr(((V)("belly")), ((V)("doze")), ((V)("sigh")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("hoot")), hop_18, Lit(ref _sh[302], _ln[302], Arr(((V)(1800D)), ((V)(2400D)), ((V)(2000D))), Arr(((V)("look")), Fn((V _arrowThis982, int _argc975, V t_981, V _a978, V _a979, V _a980, V[] _rest976) => {
MC[] _mc983 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_981, "to", ref _mc983[158], ((V)(600D)), Lit(ref _sh[299], _ln[299], ((V)(0.85)), ((V)(1D)), ((V)(0.6))), ((V)("io"))), "wait", ref _mc983[159], ((V)(500D))), "to", ref _mc983[160], ((V)(800D)), Lit(ref _sh[298], _ln[298], ((V)((-0.85))), ((V)((-1D)))), ((V)("io"))), "wait", ref _mc983[161], ((V)(500D))), "to", ref _mc983[162], ((V)(500D)), Lit(ref _sh[297], _ln[297], ((V)(0D)), ((V)(0D)), ((V)(0D))));
Call(bk_15, V.Undef, t_981);
return default;
}, 1, "", true), ((V)("nod")), Fn((V _arrowThis991, int _argc984, V t_990, V _a987, V _a988, V _a989, V[] _rest985) => {
return Call(sp_14, V.Undef, t_990, Lit(ref _sh[300], _ln[300], ((V)(1D)), ((V)(0.5))), ((V)(900D)), ((V)(500D)));
}, 1, "", true)), Arr(((V)("doze")), ((V)("sigh")), Fn((V _arrowThis999, int _argc992, V t_998, V _a995, V _a996, V _a997, V[] _rest993) => {
return Call(sp_14, V.Undef, t_998, Lit(ref _sh[301], _ln[301], ((V)(0.6)), ((V)(1D))), ((V)(1400D)), ((V)(1400D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("leo")), hop_18, Lit(ref _sh[308], _ln[308], Arr(((V)("look")), Fn((V _arrowThis1007, int _argc1000, V t_1006, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
MC[] _mc1008 = _mc;
InvokeC(Invoke(InvokeC(t_1006, "to", ref _mc1008[163], ((V)(200D)), Lit(ref _sh[306], _ln[306], ((V)(1D)), ((V)(0.6)))), "osc", ((V)(900D)), ((V)(4D)), Lit(ref _sh[304], _ln[304], ((V)(7D))), Lit(ref _sh[305], _ln[305], ((V)((-7D)))), ((V)("l"))), "to", ref _mc1008[164], ((V)(300D)), Lit(ref _sh[303], _ln[303], ((V)(0D)), ((V)(0D))));
Call(bk_15, V.Undef, t_1006);
return default;
}, 1, "", true), Fn((V _arrowThis1016, int _argc1009, V t_1015, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
IC[] _ic1017 = _ic;
return Call(sp_14, V.Undef, t_1015, Lit(ref _sh[307], _ln[307], ((V)(0.6)), ((V)(0.4)), ((V)(0.8)), Add(GetC(GetC(t_1015, "B", ref _ic1017[110]), "pitch", ref _ic1017[111]), ((V)(0.15)))), ((V)(700D)), ((V)(400D)));
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("panko")), hop_18, Lit(ref _sh[314], _ln[314], Lit(ref _sh[309], _ln[309], ((V)(0.13))), Arr(((V)("look")), Fn((V _arrowThis1025, int _argc1018, V t_1024, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
MC[] _mc1026 = _mc;
InvokeC(Invoke(InvokeC(t_1024, "to", ref _mc1026[165], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(11D)), ((V)((-14D)))), Lit(ref _sh[312], _ln[312], ((V)(34D))))), "osc", ((V)(2000D)), ((V)(7D)), Lit(ref _sh[310], _ln[310], ((V)(0.3)), ((V)(0.6))), Lit(ref _sh[311], _ln[311], ((V)(0.05)), ((V)(0.3))), ((V)("s"))), "fx", ref _mc1026[166], ((V)("crumb")), ((V)("head")));
Call(bk_15, V.Undef, t_1024);
return default;
}, 1, "", true), ((V)("swing")), ((V)("bounce"))), Arr(((V)("doze")), ((V)("belly")), ((V)("sigh")), Fn((V _arrowThis1034, int _argc1027, V t_1033, V _a1030, V _a1031, V _a1032, V[] _rest1028) => {
return Call(sp_14, V.Undef, t_1033, Lit(ref _sh[313], _ln[313], ((V)((-10D))), ((V)(0.6)), ((V)(1D))), ((V)(1500D)), ((V)(1200D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("acorn")), Lit(ref _sh[315], _ln[315], ((V)("climb")), ((V)("hop"))), Lit(ref _sh[322], _ln[322], Arr(((V)("look")), Fn((V _arrowThis1042, int _argc1035, V t_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
Invoke(t_1041, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[316], _ln[316], ((V)(1D)), ((V)(0.8))), Lit(ref _sh[317], _ln[317], ((V)(0.2)), ((V)((-0.8)))), ((V)("s")));
Call(bk_15, V.Undef, t_1041);
return default;
}, 1, "", true), Fn((V _arrowThis1050, int _argc1043, V t_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
MC[] _mc1051 = _mc;
InvokeC(Invoke(InvokeC(t_1049, "to", ref _mc1051[167], ((V)(300D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(9D)), ((V)((-11D)))), Lit(ref _sh[320], _ln[320], ((V)(30D)), ((V)(30D))))), "osc", ((V)(1400D)), ((V)(7D)), Lit(ref _sh[318], _ln[318], ((V)(0.25))), Lit(ref _sh[319], _ln[319], ((V)(0D))), ((V)("l"))), "fx", ref _mc1051[168], ((V)("crumb")), ((V)("head")));
Call(bk_15, V.Undef, t_1049);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1059, int _argc1052, V t_1058, V _a1055, V _a1056, V _a1057, V[] _rest1053) => {
return Call(sp_14, V.Undef, t_1058, Lit(ref _sh[321], _ln[321], ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("fawn")), hop_18, Lit(ref _sh[326], _ln[326], Arr(((V)("look")), ((V)("ears")), Fn((V _arrowThis1067, int _argc1060, V t_1066, V _a1063, V _a1064, V _a1065, V[] _rest1061) => {
MC[] _mc1069 = _mc;
IC[] _ic1068 = _ic;
InvokeC(Invoke(t_1066, "osc", ((V)(700D)), ((V)(4D)), Lit(ref _sh[324], _ln[324], ((V)((-0.2))), Add(GetC(GetC(t_1066, "B", ref _ic1068[112]), "sq", ref _ic1068[113]), ((V)(0.01)))), Lit(ref _sh[325], _ln[325], ((V)(0D)), GetC(GetC(t_1066, "B", ref _ic1068[114]), "sq", ref _ic1068[115])), ((V)("l"))), "to", ref _mc1069[169], ((V)(200D)), Lit(ref _sh[323], _ln[323], ((V)(0.5)), ((V)(1D))));
Call(bk_15, V.Undef, t_1066);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("ears")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("moss")), hop_18, Lit(ref _sh[330], _ln[330], Arr(((V)("look")), Fn((V _arrowThis1077, int _argc1070, V t_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
MC[] _mc1078 = _mc;
InvokeC(Invoke(t_1076, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[327], _ln[327], ((V)(1D))), Lit(ref _sh[328], _ln[328], ((V)(0D))), ((V)("o"))), "fx", ref _mc1078[170], ((V)("dust")), ((V)("head")), ((V)(3D)));
Call(bk_15, V.Undef, t_1076);
return default;
}, 1, "", true), ((V)("swing")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1086, int _argc1079, V t_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
return Call(sp_14, V.Undef, t_1085, Lit(ref _sh[329], _ln[329], ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1000D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("sprout")), hop_18, Lit(ref _sh[335], _ln[335], Arr(((V)("look")), Fn((V _arrowThis1094, int _argc1087, V t_1093, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
MC[] _mc1095 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_1093, Lit(ref _sh[331], _ln[331], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1600D)), ((V)(1600D))), "fx", ref _mc1095[171], ((V)("spark")), ((V)("head")), ((V)(3D)));
}, 1, "", true), ((V)("swing")), Fn((V _arrowThis1103, int _argc1096, V t_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
Invoke(t_1102, "osc", ((V)(1200D)), ((V)(3D)), Lit(ref _sh[332], _ln[332], ((V)(1D))), Lit(ref _sh[333], _ln[333], ((V)(0D))), ((V)("o")));
return default;
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1111, int _argc1104, V t_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
return Call(sp_14, V.Undef, t_1110, Lit(ref _sh[334], _ln[334], ((V)(0.7)), ((V)(1D))), ((V)(1800D)), ((V)(1600D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("hana")), hop_18, Lit(ref _sh[342], _ln[342], Arr(((V)("look")), Fn((V _arrowThis1119, int _argc1112, V t_1118, V _a1115, V _a1116, V _a1117, V[] _rest1113) => {
MC[] _mc1120 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1118, "to", ref _mc1120[172], ((V)(300D)), Lit(ref _sh[338], _ln[338], ((V)(1D))), ((V)("io"))), "wait", ref _mc1120[173], ((V)(700D))), "to", ref _mc1120[174], ((V)(300D)), Lit(ref _sh[337], _ln[337], ((V)(0D)), ((V)(1D))), ((V)("io"))), "wait", ref _mc1120[175], ((V)(700D))), "to", ref _mc1120[176], ((V)(300D)), Lit(ref _sh[336], _ln[336], ((V)(0D))));
Call(bk_15, V.Undef, t_1118);
return default;
}, 1, "", true), ((V)("kick")), Fn((V _arrowThis1128, int _argc1121, V t_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
Invoke(t_1127, "osc", ((V)(1000D)), ((V)(4D)), Lit(ref _sh[339], _ln[339], ((V)(1D))), Lit(ref _sh[340], _ln[340], ((V)((-1D)))), ((V)("s")));
Call(bk_15, V.Undef, t_1127);
return default;
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1136, int _argc1129, V t_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
return Call(sp_14, V.Undef, t_1135, Lit(ref _sh[341], _ln[341], ((V)(0.8)), ((V)(0.8)), ((V)(1D))), ((V)(1600D)), ((V)(1600D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("boo")), flt_19, Lit(ref _sh[347], _ln[347], Arr(((V)(2200D)), ((V)(2600D)), ((V)(2000D))), Arr(((V)("look")), Fn((V _arrowThis1144, int _argc1137, V t_1143, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
MC[] _mc1145 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1143, "to", ref _mc1145[177], ((V)(400D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(10D)), ((V)((-14D)))), Lit(ref _sh[344], _ln[344], ((V)(40D)), ((V)(40D)), ((V)(0.9)), ((V)(0.45))))), "wait", ref _mc1145[178], ((V)(900D))), "to", ref _mc1145[179], ((V)(400D)), Lit(ref _sh[343], _ln[343], ((V)(0D)))), "wait", ref _mc1145[180], ((V)(200D)));
Call(bk_15, V.Undef, t_1143);
return default;
}, 1, "", true), Fn((V _arrowThis1153, int _argc1146, V t_1152, V _a1149, V _a1150, V _a1151, V[] _rest1147) => {
return Call(sp_14, V.Undef, t_1152, Lit(ref _sh[345], _ln[345], ((V)(1D)), ((V)(0.6))), ((V)(1200D)), ((V)(600D)));
}, 1, "", true), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1161, int _argc1154, V t_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
return Call(sp_14, V.Undef, t_1160, Lit(ref _sh[346], _ln[346], ((V)(0.3)), ((V)(1D))), ((V)(1800D)), ((V)(1400D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("pixie")), Call(o_13, V.Undef, flt_19, Lit(ref _sh[348], _ln[348], ((V)("float")))), Lit(ref _sh[351], _ln[351], Arr(((V)("look")), Fn((V _arrowThis1169, int _argc1162, V t_1168, V _a1165, V _a1166, V _a1167, V[] _rest1163) => {
MC[] _mc1170 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_1168, Lit(ref _sh[349], _ln[349], ((V)(1D)), ((V)(0.6)), ((V)(0.8))), ((V)(1000D)), ((V)(800D))), "fx", ref _mc1170[181], ((V)("dust")), ((V)("body")), ((V)(4D)));
}, 1, "", true), ((V)("giggle")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1178, int _argc1171, V t_1177, V _a1174, V _a1175, V _a1176, V[] _rest1172) => {
return Call(sp_14, V.Undef, t_1177, Lit(ref _sh[350], _ln[350], ((V)(0.5)), ((V)(0.9))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("floof")), hop_18, Lit(ref _sh[358], _ln[358], Lit(ref _sh[352], _ln[352], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Lit(ref _sh[353], _ln[353], ((V)(0.12))), Arr(((V)("look")), Fn((V _arrowThis1186, int _argc1179, V t_1185, V _a1182, V _a1183, V _a1184, V[] _rest1180) => {
MC[] _mc1187 = _mc;
InvokeC(InvokeC(Invoke(InvokeC(t_1185, "to", ref _mc1187[182], ((V)(200D)), Lit(ref _sh[357], _ln[357], ((V)(1D)), ((V)(0.8))), ((V)("o"))), "osc", ((V)(900D)), ((V)(9D)), Lit(ref _sh[355], _ln[355], ((V)(0.8))), Lit(ref _sh[356], _ln[356], ((V)((-0.8)))), ((V)("l"))), "fx", ref _mc1187[183], ((V)("dust")), ((V)("body")), ((V)(4D))), "to", ref _mc1187[184], ((V)(400D)), Lit(ref _sh[354], _ln[354], ((V)(0D)), ((V)(0D)), ((V)(0.7))));
Call(bk_15, V.Undef, t_1185);
return default;
}, 1, "", true), ((V)("swing")), ((V)("bounce"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("unibun")), hop_18, Lit(ref _sh[361], _ln[361], Arr(((V)("look")), Fn((V _arrowThis1195, int _argc1188, V t_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
MC[] _mc1197 = _mc;
IC[] _ic1196 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(t_1194, "to", ref _mc1197[185], ((V)(300D)), Lit(ref _sh[360], _ln[360], ((V)((ToNum(GetC(GetC(t_1194, "B", ref _ic1196[118]), "pitch", ref _ic1196[119])) - 0.12))), ((V)(0.5)))), "fx", ref _mc1197[186], ((V)("spark")), ((V)("head")), ((V)(5D))), "wait", ref _mc1197[187], ((V)(500D))), "to", ref _mc1197[188], ((V)(300D)), Lit(ref _sh[359], _ln[359], GetC(GetC(t_1194, "B", ref _ic1196[116]), "pitch", ref _ic1196[117]), ((V)(0D)), ((V)(0.8)), ((V)(1D))));
Call(bk_15, V.Undef, t_1194);
return default;
}, 1, "", true), ((V)("ears")), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("ears")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("gumdrop")), Lit(ref _sh[362], _ln[362], ((V)("bounce")), ((V)("hop"))), Lit(ref _sh[365], _ln[365], Arr(((V)("look")), Fn((V _arrowThis1205, int _argc1198, V t_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
return Call(sp_14, V.Undef, t_1204, Lit(ref _sh[363], _ln[363], ((V)(1D)), ((V)(0.7)), ((V)(1D))), ((V)(1000D)), ((V)(900D)));
}, 1, "", true), ((V)("bounce")), ((V)("wiggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1213, int _argc1206, V t_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
return Call(sp_14, V.Undef, t_1212, Lit(ref _sh[364], _ln[364], ((V)(0.5)), ((V)(1D))), ((V)(1400D)), ((V)(900D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("ember")), hop_18, Lit(ref _sh[372], _ln[372], Lit(ref _sh[366], _ln[366], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1221, int _argc1214, V t_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
return Call(sp_14, V.Undef, t_1220, Lit(ref _sh[367], _ln[367], ((V)(1D)), ((V)(0.6)), ((V)(0.3))), ((V)(1000D)), ((V)(900D)));
}, 1, "", true), ((V)("swing")), Fn((V _arrowThis1229, int _argc1222, V t_1228, V _a1225, V _a1226, V _a1227, V[] _rest1223) => {
MC[] _mc1230 = _mc;
Invoke(InvokeC(t_1228, "to", ref _mc1230[189], ((V)(160D)), Lit(ref _sh[370], _ln[370], ((V)(0.8)))), "osc", ((V)(1000D)), ((V)(6D)), Lit(ref _sh[368], _ln[368], ((V)(40D)), ((V)(40D))), Lit(ref _sh[369], _ln[369], ((V)(4D)), ((V)(4D))), ((V)("o")));
Call(bk_15, V.Undef, t_1228);
return default;
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1238, int _argc1231, V t_1237, V _a1234, V _a1235, V _a1236, V[] _rest1232) => {
return Call(sp_14, V.Undef, t_1237, Lit(ref _sh[371], _ln[371], ((V)(0.4)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("drako")), hop_18, Lit(ref _sh[380], _ln[380], Arr(((V)("look")), Fn((V _arrowThis1246, int _argc1239, V t_1245, V _a1242, V _a1243, V _a1244, V[] _rest1240) => {
Invoke(t_1245, "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[373], _ln[373], ((V)(1D))), Lit(ref _sh[374], _ln[374], ((V)((-1D)))), ((V)("s")));
Call(bk_15, V.Undef, t_1245);
return default;
}, 1, "", true), Fn((V _arrowThis1254, int _argc1247, V t_1253, V _a1250, V _a1251, V _a1252, V[] _rest1248) => {
MC[] _mc1255 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1253, "to", ref _mc1255[190], ((V)(300D)), Lit(ref _sh[377], _ln[377], ((V)(0.8)))), "to", ref _mc1255[191], ((V)(150D)), Lit(ref _sh[376], _ln[376], ((V)(0D)), ((V)(0.3))), ((V)("o"))), "fx", ref _mc1255[192], ((V)("steam")), ((V)("head"))), "to", ref _mc1255[193], ((V)(300D)), Lit(ref _sh[375], _ln[375], ((V)(0D)), ((V)(0.6)), ((V)(1D)))), "wait", ref _mc1255[194], ((V)(500D)));
Call(bk_15, V.Undef, t_1253);
return default;
}, 1, "", true), ((V)("swing")), Fn((V _arrowThis1263, int _argc1256, V t_1262, V _a1259, V _a1260, V _a1261, V[] _rest1257) => {
return Call(sp_14, V.Undef, t_1262, Lit(ref _sh[378], _ln[378], ((V)(1D)), ((V)(0.5))), ((V)(900D)), ((V)(600D)));
}, 1, "", true)), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1271, int _argc1264, V t_1270, V _a1267, V _a1268, V _a1269, V[] _rest1265) => {
return Call(sp_14, V.Undef, t_1270, Lit(ref _sh[379], _ln[379], ((V)(0.5)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("jinni")), flt_19, Lit(ref _sh[384], _ln[384], Arr(((V)("look")), Fn((V _arrowThis1279, int _argc1272, V t_1278, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
MC[] _mc1280 = _mc;
return InvokeC(Call(sp_14, V.Undef, t_1278, Lit(ref _sh[381], _ln[381], ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(1D))), ((V)(1400D)), ((V)(1200D))), "fx", ref _mc1280[195], ((V)("spark")), ((V)("body")), ((V)(4D)));
}, 1, "", true), Fn((V _arrowThis1288, int _argc1281, V t_1287, V _a1284, V _a1285, V _a1286, V[] _rest1282) => {
MC[] _mc1289 = _mc;
InvokeC(InvokeC(t_1287, "to", ref _mc1289[196], ((V)(400D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(12D)), ((V)((-8D)))), Lit(ref _sh[382], _ln[382], ((V)(40D)), ((V)(40D)), ((V)(0.6))))), "wait", ref _mc1289[197], ((V)(1000D)));
Call(bk_15, V.Undef, t_1287);
return default;
}, 1, "", true), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1297, int _argc1290, V t_1296, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
return Call(sp_14, V.Undef, t_1296, Lit(ref _sh[383], _ln[383], ((V)(0.6)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("cuppy")), hop_18, Lit(ref _sh[389], _ln[389], Lit(ref _sh[385], _ln[385], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1305, int _argc1298, V t_1304, V _a1301, V _a1302, V _a1303, V[] _rest1299) => {
MC[] _mc1306 = _mc;
Invoke(InvokeC(InvokeC(t_1304, "to", ref _mc1306[198], ((V)(200D)), Lit(ref _sh[388], _ln[388], ((V)(0.8)), ((V)(1D)))), "fx", ref _mc1306[199], ((V)("sprinkle")), ((V)("head"))), "osc", ((V)(900D)), ((V)(3D)), Lit(ref _sh[386], _ln[386], ((V)(6D))), Lit(ref _sh[387], _ln[387], ((V)((-6D)))), ((V)("s")));
Call(bk_15, V.Undef, t_1304);
return default;
}, 1, "", true), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("chip")), hop_18, Lit(ref _sh[393], _ln[393], Lit(ref _sh[390], _ln[390], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1314, int _argc1307, V t_1313, V _a1310, V _a1311, V _a1312, V[] _rest1308) => {
MC[] _mc1315 = _mc;
InvokeC(Invoke(t_1313, "osc", ((V)(800D)), ((V)(5D)), Lit(ref _sh[391], _ln[391], ((V)(0.7))), Lit(ref _sh[392], _ln[392], ((V)((-0.7)))), ((V)("l"))), "fx", ref _mc1315[200], ((V)("crumb")), ((V)("body")), ((V)(4D)));
Call(bk_15, V.Undef, t_1313, ((V)(300D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("twisty")), hop_18, Lit(ref _sh[398], _ln[398], Lit(ref _sh[394], _ln[394], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1323, int _argc1316, V t_1322, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
MC[] _mc1324 = _mc;
InvokeC(Invoke(InvokeC(t_1322, "to", ref _mc1324[201], ((V)(200D)), Lit(ref _sh[397], _ln[397], ((V)(0.7)), ((V)(1D)))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[395], _ln[395], ((V)(5D)), ((V)(1.4))), Lit(ref _sh[396], _ln[396], ((V)((-5D))), ((V)((-1.4)))), ((V)("s"))), "fx", ref _mc1324[202], ((V)("salt")), ((V)("head")));
Call(bk_15, V.Undef, t_1322);
return default;
}, 1, "", true), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("crois")), hop_18, Lit(ref _sh[401], _ln[401], Arr(((V)("look")), Fn((V _arrowThis1332, int _argc1325, V t_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
Invoke(t_1331, "osc", ((V)(2600D)), ((V)(2D)), Lit(ref _sh[399], _ln[399], ((V)(1.6)), ((V)(3D)), ((V)(0.5))), Lit(ref _sh[400], _ln[400], ((V)((-1.6))), ((V)((-3D))), ((V)(0.2))), ((V)("s")));
Call(bk_15, V.Undef, t_1331);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("maca")), hop_18, Lit(ref _sh[408], _ln[408], Lit(ref _sh[402], _ln[402], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1340, int _argc1333, V t_1339, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
MC[] _mc1342 = _mc;
IC[] _ic1341 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1339, "to", ref _mc1342[203], ((V)(100D)), Lit(ref _sh[407], _ln[407], Add(GetC(GetC(t_1339, "B", ref _ic1341[128]), "sq", ref _ic1341[129]), ((V)(0.12)))), ((V)("o"))), "to", ref _mc1342[204], ((V)(140D)), Lit(ref _sh[406], _ln[406], ((V)((ToNum(GetC(GetC(t_1339, "B", ref _ic1341[126]), "sq", ref _ic1341[127])) - 0.06))), ((V)(0.8))), ((V)("o"))), "to", ref _mc1342[205], ((V)(200D)), Lit(ref _sh[405], _ln[405], GetC(GetC(t_1339, "B", ref _ic1341[124]), "sq", ref _ic1341[125]))), "wait", ref _mc1342[206], ((V)(200D))), "to", ref _mc1342[207], ((V)(100D)), Lit(ref _sh[404], _ln[404], Add(GetC(GetC(t_1339, "B", ref _ic1341[122]), "sq", ref _ic1341[123]), ((V)(0.1)))), ((V)("o"))), "to", ref _mc1342[208], ((V)(160D)), Lit(ref _sh[403], _ln[403], GetC(GetC(t_1339, "B", ref _ic1341[120]), "sq", ref _ic1341[121])));
Call(bk_15, V.Undef, t_1339);
return default;
}, 1, "", true), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("puddi")), Lit(ref _sh[409], _ln[409], ((V)("bounce")), ((V)("hop"))), Lit(ref _sh[416], _ln[416], Lit(ref _sh[410], _ln[410], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1350, int _argc1343, V t_1349, V _a1346, V _a1347, V _a1348, V[] _rest1344) => {
MC[] _mc1352 = _mc;
IC[] _ic1351 = _ic;
InvokeC(Invoke(t_1349, "osc", ((V)(1200D)), ((V)(8D)), Lit(ref _sh[412], _ln[412], Add(GetC(GetC(t_1349, "B", ref _ic1351[130]), "sq", ref _ic1351[131]), ((V)(0.06))), ((V)(0.4))), Lit(ref _sh[413], _ln[413], ((V)((ToNum(GetC(GetC(t_1349, "B", ref _ic1351[132]), "sq", ref _ic1351[133])) - 0.03))), ((V)((-0.4)))), ((V)("l"))), "to", ref _mc1352[209], ((V)(200D)), Lit(ref _sh[411], _ln[411], ((V)(0.6)), ((V)(1D))));
Call(bk_15, V.Undef, t_1349);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1360, int _argc1353, V t_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
IC[] _ic1361 = _ic;
Invoke(t_1359, "osc", ((V)(1600D)), ((V)(4D)), Lit(ref _sh[414], _ln[414], Add(GetC(GetC(t_1359, "B", ref _ic1361[134]), "sq", ref _ic1361[135]), ((V)(0.04)))), Lit(ref _sh[415], _ln[415], ((V)((ToNum(GetC(GetC(t_1359, "B", ref _ic1361[136]), "sq", ref _ic1361[137])) - 0.02)))), ((V)("s")));
return default;
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("mochi")), Lit(ref _sh[417], _ln[417], ((V)("bounce")), ((V)("hop"))), Lit(ref _sh[423], _ln[423], Lit(ref _sh[418], _ln[418], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1369, int _argc1362, V t_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
MC[] _mc1371 = _mc;
IC[] _ic1370 = _ic;
InvokeC(InvokeC(InvokeC(t_1368, "to", ref _mc1371[210], ((V)(700D)), Lit(ref _sh[421], _ln[421], ((V)((ToNum(GetC(GetC(t_1368, "B", ref _ic1370[144]), "sq", ref _ic1370[145])) - 0.16))), Add(GetC(GetC(t_1368, "B", ref _ic1370[146]), "lift", ref _ic1370[147]), ((V)(1.6))), ((V)(150D)), ((V)(150D)), ((V)(0.8)), ((V)(0.4))), ((V)("io"))), "to", ref _mc1371[211], ((V)(260D)), Lit(ref _sh[420], _ln[420], Add(GetC(GetC(t_1368, "B", ref _ic1370[140]), "sq", ref _ic1370[141]), ((V)(0.18))), ((V)((ToNum(GetC(GetC(t_1368, "B", ref _ic1370[142]), "lift", ref _ic1370[143])) - 0.6))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)("i"))), "to", ref _mc1371[212], ((V)(300D)), Lit(ref _sh[419], _ln[419], ((V)((ToNum(GetC(GetC(t_1368, "B", ref _ic1370[138]), "sq", ref _ic1370[139])) - 0.03)))), ((V)("o")));
Call(bk_15, V.Undef, t_1368);
return default;
}, 1, "", true), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1379, int _argc1372, V t_1378, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
IC[] _ic1380 = _ic;
return Call(sp_14, V.Undef, t_1378, Lit(ref _sh[422], _ln[422], Add(GetC(GetC(t_1378, "B", ref _ic1380[148]), "sq", ref _ic1380[149]), ((V)(0.12))), ((V)(1D))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("cakey")), hop_18, Lit(ref _sh[428], _ln[428], Lit(ref _sh[424], _ln[424], ((V)(12D)), ((V)(12D)), ((V)(3D)), ((V)((-3D))), ((V)(3D)), ((V)(3D))), Arr(((V)("look")), Fn((V _arrowThis1388, int _argc1381, V t_1387, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
MC[] _mc1390 = _mc;
IC[] _ic1389 = _ic;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1387, "to", ref _mc1390[213], ((V)(400D)), Lit(ref _sh[427], _ln[427], ((V)(0.9)), ((V)((ToNum(GetC(GetC(t_1387, "B", ref _ic1389[154]), "pitch", ref _ic1389[155])) - 0.1))))), "to", ref _mc1390[214], ((V)(500D)), Lit(ref _sh[426], _ln[426], ((V)(0D)), ((V)(0.25)), ((V)(0.5)), Add(GetC(GetC(t_1387, "B", ref _ic1389[152]), "pitch", ref _ic1389[153]), ((V)(0.1)))), ((V)("o"))), "fx", ref _mc1390[215], ((V)("gust")), ((V)("head"))), "to", ref _mc1390[216], ((V)(300D)), Lit(ref _sh[425], _ln[425], ((V)(0D)), ((V)(1D)), GetC(GetC(t_1387, "B", ref _ic1389[150]), "pitch", ref _ic1389[151]), ((V)(0.8)), ((V)(1D)))), "wait", ref _mc1390[217], ((V)(400D)));
Call(bk_15, V.Undef, t_1387);
return default;
}, 1, "", true), ((V)("swing")), ((V)("kick"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("sugarplum")), hop_18, Lit(ref _sh[433], _ln[433], Lit(ref _sh[429], _ln[429], ((V)(0.12))), Arr(((V)("look")), Fn((V _arrowThis1398, int _argc1391, V t_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
MC[] _mc1399 = _mc;
InvokeC(Invoke(InvokeC(t_1397, "to", ref _mc1399[218], ((V)(400D)), Lit(ref _sh[432], _ln[432], ((V)(110D)), ((V)((-2D))), ((V)(1D)), ((V)(0.4)), ((V)(5D))), ((V)("o"))), "osc", ((V)(1600D)), ((V)(3D)), Lit(ref _sh[430], _ln[430], ((V)((-3D)))), Lit(ref _sh[431], _ln[431], ((V)(3D))), ((V)("s"))), "fx", ref _mc1399[219], ((V)("spark")), ((V)("head")), ((V)(3D)));
Call(bk_15, V.Undef, t_1397);
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("gourdy")), Lit(ref _sh[434], _ln[434], ((V)("bounce")), ((V)("hop"))), Lit(ref _sh[438], _ln[438], Arr(((V)("look")), Fn((V _arrowThis1407, int _argc1400, V t_1406, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
Invoke(t_1406, "osc", ((V)(2400D)), ((V)(2D)), Lit(ref _sh[435], _ln[435], ((V)(7D)), ((V)(1.6))), Lit(ref _sh[436], _ln[436], ((V)((-7D))), ((V)((-1.6)))), ((V)("s")));
Call(bk_15, V.Undef, t_1406);
return default;
}, 1, "", true), ((V)("swing")), ((V)("hum"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), Fn((V _arrowThis1415, int _argc1408, V t_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
return Call(sp_14, V.Undef, t_1414, Lit(ref _sh[437], _ln[437], ((V)((-9D))), ((V)(1D))), ((V)(1600D)), ((V)(1200D)));
}, 1, "", true))));
Call(mk_21, V.Undef, ((V)("batty")), hop_18, Lit(ref _sh[443], _ln[443], Arr(((V)("look")), Fn((V _arrowThis1423, int _argc1416, V t_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
MC[] _mc1424 = _mc;
InvokeC(InvokeC(t_1422, "to", ref _mc1424[220], ((V)(400D)), Call(o_13, V.Undef, Call(both_12, V.Undef, ((V)(14D)), ((V)((-2D)))), Lit(ref _sh[439], _ln[439], ((V)(36D)), ((V)(36D)), ((V)(0.5)), ((V)(0.8))))), "wait", ref _mc1424[221], ((V)(1400D)));
Call(bk_15, V.Undef, t_1422, ((V)(500D)));
return default;
}, 1, "", true), Fn((V _arrowThis1432, int _argc1425, V t_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
MC[] _mc1433 = _mc;
Invoke(InvokeC(t_1431, "to", ref _mc1433[222], ((V)(160D)), Lit(ref _sh[442], _ln[442], ((V)(0.7)))), "osc", ((V)(900D)), ((V)(6D)), Lit(ref _sh[440], _ln[440], ((V)(60D)), ((V)(60D))), Lit(ref _sh[441], _ln[441], ((V)(10D)), ((V)(10D))), ((V)("o")));
Call(bk_15, V.Undef, t_1431);
return default;
}, 1, "", true), ((V)("swing"))), Arr(((V)("doze")), ((V)("sigh")), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("kernel")), Lit(ref _sh[444], _ln[444], ((V)("climb")), ((V)("hop"))), Lit(ref _sh[447], _ln[447], Arr(((V)("look")), Fn((V _arrowThis1441, int _argc1434, V t_1440, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
Invoke(t_1440, "osc", ((V)(1400D)), ((V)(4D)), Lit(ref _sh[445], _ln[445], ((V)(1D)), ((V)(2D)), ((V)(0D))), Lit(ref _sh[446], _ln[446], ((V)((-1D))), ((V)(0D)), ((V)(2D))), ((V)("s")));
Call(bk_15, V.Undef, t_1440);
return default;
}, 1, "", true), ((V)("kick")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("hexie")), hop_18, Lit(ref _sh[451], _ln[451], Arr(((V)("look")), Fn((V _arrowThis1449, int _argc1442, V t_1448, V _a1445, V _a1446, V _a1447, V[] _rest1443) => {
MC[] _mc1450 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_1448, "to", ref _mc1450[223], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(4D)), ((V)((-18D)))), Lit(ref _sh[449], _ln[449], ((V)(120D)), ((V)(8D)))), ((V)("o"))), "wait", ref _mc1450[224], ((V)(300D))), "fx", ref _mc1450[225], ((V)("spark")), ((V)("head")), ((V)(4D))), "to", ref _mc1450[226], ((V)(300D)), Lit(ref _sh[448], _ln[448], ((V)(1D)), ((V)(1D)))), "wait", ref _mc1450[227], ((V)(400D)));
Call(bk_15, V.Undef, t_1448);
return default;
}, 1, "", true), ((V)("ears")), ((V)("swing"))), Arr(((V)("sigh")), ((V)("doze")), Fn((V _arrowThis1458, int _argc1451, V t_1457, V _a1454, V _a1455, V _a1456, V[] _rest1452) => {
return Call(sp_14, V.Undef, t_1457, Lit(ref _sh[450], _ln[450], ((V)(0.7)), ((V)(1D))), ((V)(1600D)), ((V)(1400D)));
}, 1, "", true), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("mumbles")), hop_18, Lit(ref _sh[455], _ln[455], Arr(((V)("look")), Fn((V _arrowThis1466, int _argc1459, V t_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
MC[] _mc1467 = _mc;
Invoke(InvokeC(t_1465, "to", ref _mc1467[228], ((V)(600D)), Lit(ref _sh[454], _ln[454], ((V)(88D)), ((V)(88D)), ((V)((-2D))), ((V)((-2D))), ((V)(0.6)), ((V)(0.25))), ((V)("io"))), "osc", ((V)(1400D)), ((V)(2D)), Lit(ref _sh[452], _ln[452], ((V)(1.2))), Lit(ref _sh[453], _ln[453], ((V)((-1.2)))), ((V)("s")));
Call(bk_15, V.Undef, t_1465, ((V)(600D)));
return default;
}, 1, "", true), ((V)("swing")), ((V)("giggle"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
Call(mk_21, V.Undef, ((V)("hocus")), hop_18, Lit(ref _sh[457], _ln[457], Arr(((V)("look")), Fn((V _arrowThis1475, int _argc1468, V t_1474, V _a1471, V _a1472, V _a1473, V[] _rest1469) => {
MC[] _mc1476 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1474, "to", ref _mc1476[229], ((V)(400D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)(1D)), ((V)(8D)), ((V)((-4D)))), Lit(ref _sh[456], _ln[456], ((V)(50D)), ((V)(0.6)), ((V)(0.3))))), "fx", ref _mc1476[230], ((V)("spark")), ((V)("body")), ((V)(4D))), "wait", ref _mc1476[231], ((V)(800D))), "fx", ref _mc1476[232], ((V)("spark")), ((V)("body")), ((V)(3D)));
Call(bk_15, V.Undef, t_1474);
return default;
}, 1, "", true), ((V)("nod")), ((V)("swing"))), Arr(((V)("doze")), ((V)("sigh")), ((V)("belly")))));
Call(mk_21, V.Undef, ((V)("countsquishula")), hop_18, Lit(ref _sh[461], _ln[461], Lit(ref _sh[458], _ln[458], ((V)(0.12))), Arr(((V)("look")), Fn((V _arrowThis1484, int _argc1477, V t_1483, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
MC[] _mc1485 = _mc;
InvokeC(InvokeC(InvokeC(InvokeC(t_1483, "to", ref _mc1485[233], ((V)(300D)), Call(o_13, V.Undef, Call(hand_11, V.Undef, ((V)((-1D))), ((V)((-6D))), ((V)((-10D)))), Lit(ref _sh[460], _ln[460], ((V)(90D)), ((V)((-1.2))), ((V)((-5D))))), ((V)("o"))), "wait", ref _mc1485[234], ((V)(500D))), "to", ref _mc1485[235], ((V)(300D)), Lit(ref _sh[459], _ln[459], ((V)(1D)), ((V)(0.2)), ((V)(1D)))), "wait", ref _mc1485[236], ((V)(500D)));
Call(bk_15, V.Undef, t_1483);
return default;
}, 1, "", true), ((V)("swing")), ((V)("pat"))), Arr(((V)("sigh")), ((V)("doze")), ((V)("belly")), ((V)("stretch")))));
return default;
}, 1, "", false));
        }
    }
}
