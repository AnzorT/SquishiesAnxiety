// house-cx-c.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house_cx_c_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(9);
_mc = NewMC(8);
_sh = new Shape[48];
_ln = new string[][] {
new string[] { "pet", "sky", "snack", "ocean", "fruit", "forest", "dream", "bakery", "spooky" },
new string[] { "head", "tail", "flip", "body" },
new string[] { "fc2" },
new string[] { "fc2" },
new string[] { "fc2" },
new string[] { "fc2" },
new string[] { "fc2" },
new string[] { "fc2" },
new string[] { "pc" },
new string[] { "mc" },
new string[] { "mc" },
new string[] { "mc" },
new string[] { "mc", "hc" },
new string[] { "mc", "hc" },
new string[] { "mittens", "biscuit", "mamapaws", "poppy", "zappi", "lumi", "frybo", "scoop", "chefbun", "sugarplum", "jinni", "countsquishula" },
new string[] { "wag", "tongue" },
new string[] { "wag", "tongue" },
new string[] { "curl" },
new string[] { "earL", "earR" },
new string[] { "tsw", "mfl" },
new string[] { "tfl" },
new string[] { "tfl" },
new string[] { "wfl", "tsw" },
new string[] { "wfl" },
new string[] { "cfl", "wfl" },
new string[] { "wfl", "tfl" },
new string[] { "wfl" },
new string[] { "wfl" },
new string[] { "earL", "earR" },
new string[] { "fzz" },
new string[] { "fzz" },
new string[] { "stw" },
new string[] { "fw" },
new string[] { "sq" },
new string[] { "hsw" },
new string[] { "gwh" },
new string[] { "flr" },
new string[] { "flL", "flR" },
new string[] { "puff" },
new string[] { "zap" },
new string[] { "wfl" },
new string[] { "armL", "armR" },
new string[] { "tsw" },
new string[] { "wag" },
new string[] { "wag" },
new string[] { "glow" },
new string[] { "biscuit", "mamapaws", "mittens", "poppy", "leo", "acorn", "kiko", "drako", "pixie", "ember", "hoot", "pitaya", "tutti", "unibun", "floof", "kiwi", "berri", "frybo", "jelli", "pearl", "jinni", "boo", "hana", "nimbo", "zappi", "dusty", "batty", "marina", "finn", "sealy", "aurora" },
new string[] { "ks", "pc", "hc", "mc" }
};
SetC(G("window"), "HouseCreatures", (GetC(G("window"), "HouseCreatures", ref _ic[0]) is var _t1 && Truthy(_t1) ? _t1 : Arr()), ref _ic[1]);
PushC(GetC(G("window"), "HouseCreatures", ref _ic[8]), ref _mc[7], Fn((V _self2, int _argc3, V H_9, V _a6, V _a7, V _a8, V[] _rest4) => {
MC[] _mc43 = _mc;
IC[] _ic18 = _ic;
V cBuild_10 = default;
V PROF_11 = default;
V GRP_12 = default;
V OF_13 = default;
V KS_14 = default;
V ks_15 = default;
V C_16 = default;
V RUN_17 = default;
if (_self2.IsNullish) _self2 = GlobalV;
if (!(Truthy(GetC(H_9, "cBuild", ref _ic18[2])))) {
return default;
}
{ V _t19 = H_9;
if (_t19.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t19));
{ V _t20 = Get(_t19, "cBuild");
cBuild_10 = _t20; }
{ V _t21 = Get(_t19, "PROF");
PROF_11 = _t21; } }
GRP_12 = Lit(ref _sh[0], _ln[0], Arr(((V)("#e8483c")), ((V)("#45189a"))), Arr(((V)("#5ab4f0")), ((V)("#2e86c8"))), Arr(((V)("#ffb84a")), ((V)("#d95a2a"))), Arr(((V)("#2ea3dc")), ((V)("#1e6aa8"))), Arr(((V)("#7cc35a")), ((V)("#4f8f3a"))), Arr(((V)("#b07a42")), ((V)("#5a7a2a"))), Arr(((V)("#b98ae8")), ((V)("#7a3df0"))), Arr(((V)("#ff8a4a")), ((V)("#c96a2a"))), Arr(((V)("#ff8a2a")), ((V)("#5a2a8a"))));
OF_13 = NewObj(0).V;
InvokeC(Arr(Arr(((V)("pet")), ((V)("mittens biscuit prickle nibbles quill poppy duchess mamapaws truffle ribbit shelly"))), Arr(((V)("sky")), ((V)("nimbo lumi bubbly twinkle zappi plip breeze dusty aurora"))), Arr(((V)("snack")), ((V)("mallow bao dunkie frybo bunbun choco scoop boba chefbun"))), Arr(((V)("ocean")), ((V)("pip jelli finn sealy puff seaturtle octo marina pearl"))), Arr(((V)("fruit")), ((V)("pina avo berri lemmy kiwi melo peachy pitaya tutti"))), Arr(((V)("forest")), ((V)("kiko teddy hoot leo panko acorn fawn moss sprout"))), Arr(((V)("dream")), ((V)("hana boo pixie floof unibun gumdrop ember drako jinni"))), Arr(((V)("bakery")), ((V)("cuppy chip twisty crois maca puddi mochi cakey sugarplum"))), Arr(((V)("spooky")), ((V)("gourdy batty kernel hexie mumbles hocus countsquishula")))), "forEach", ref _mc43[2], Fn((V _arrowThis33, int _argc22, V _a24, V _a25, V _a26, V _a27, V[] _rest23) => {
MC[] _mc42 = _mc;
V g_30 = default;
V s_32 = default;
{ V _t28 = ListOf(_a24);
{ V _t29 = GetIdx(_t28, 0D);
g_30 = _t29; }
{ V _t31 = GetIdx(_t28, 1D);
s_32 = _t31; }
}
return InvokeC(InvokeC(s_32, "split", ref _mc42[0], ((V)(" "))), "forEach", ref _mc42[1], Fn((V _arrowThis41, int _argc34, V k_40, V _a37, V _a38, V _a39, V[] _rest35) => {
return SetK(OF_13, k_40, g_30);
}, 1, "", true));
}, 1, "", true));
KS_14 = Lit(ref _sh[1], _ln[1], ((V)("nimbo lumi bubbly twinkle plip breeze zappi dusty jelli boo pixie jinni batty hocus")), ((V)("finn sealy pearl marina aurora")), ((V)("pip octo puff seaturtle")), ((V)("dunkie chip twisty mochi puddi maca cakey kernel gourdy melo choco")));
ks_15 = NewObj(0).V;
InvokeC(Object_keys(KS_14), "forEach", ref _mc43[5], Fn((V _arrowThis51, int _argc44, V s_50, V _a47, V _a48, V _a49, V[] _rest45) => {
MC[] _mc60 = _mc;
return InvokeC(InvokeC(GetK(KS_14, s_50), "split", ref _mc60[3], ((V)(" "))), "forEach", ref _mc60[4], Fn((V _arrowThis59, int _argc52, V k_58, V _a55, V _a56, V _a57, V[] _rest53) => {
return SetK(ks_15, k_58, s_50);
}, 1, "", true));
}, 1, "", true));
C_16 = Lit(ref _sh[14], _ln[14], Lit(ref _sh[2], _ln[2], ((V)("#ffcc3a"))), Lit(ref _sh[3], _ln[3], ((V)("#e8483c"))), Lit(ref _sh[4], _ln[4], ((V)("#5ab4f0"))), Lit(ref _sh[5], _ln[5], ((V)("#ff8a4a"))), Lit(ref _sh[6], _ln[6], ((V)("#ffd24a"))), Lit(ref _sh[7], _ln[7], ((V)("#ffd24a"))), Lit(ref _sh[8], _ln[8], ((V)("#e8483c"))), Lit(ref _sh[9], _ln[9], ((V)("#ff8fa8"))), Lit(ref _sh[10], _ln[10], ((V)("#ffffff"))), Lit(ref _sh[11], _ln[11], ((V)("#ffd24a"))), Lit(ref _sh[12], _ln[12], ((V)("#ffd24a")), ((V)("#ffd24a"))), Lit(ref _sh[13], _ln[13], ((V)("#7a1e2a")), ((V)("#c0392b"))));
RUN_17 = Lit(ref _sh[46], _ln[46], Lit(ref _sh[15], _ln[15], ((V)(22D)), ((V)(0.5))), Lit(ref _sh[16], _ln[16], ((V)(18D)), ((V)(0.4))), Lit(ref _sh[17], _ln[17], ((V)(0.3))), Lit(ref _sh[18], _ln[18], ((V)((-8D))), ((V)(8D))), Lit(ref _sh[19], _ln[19], ((V)(0.6)), ((V)(0.4))), Lit(ref _sh[20], _ln[20], ((V)(0.5))), Lit(ref _sh[21], _ln[21], ((V)(0.4))), Lit(ref _sh[22], _ln[22], ((V)(0.6)), ((V)(0.4))), Lit(ref _sh[23], _ln[23], ((V)(1D))), Lit(ref _sh[24], _ln[24], ((V)(0.5)), ((V)(0.6))), Lit(ref _sh[25], _ln[25], ((V)(0.6)), ((V)(0.4))), Lit(ref _sh[26], _ln[26], ((V)(0.6))), Lit(ref _sh[27], _ln[27], ((V)(0.8))), Lit(ref _sh[28], _ln[28], ((V)(6D)), ((V)((-6D)))), Lit(ref _sh[29], _ln[29], ((V)(0.6))), Lit(ref _sh[30], _ln[30], ((V)(0.6))), Lit(ref _sh[31], _ln[31], ((V)(0.6))), Lit(ref _sh[32], _ln[32], ((V)(0.5))), Lit(ref _sh[33], _ln[33], ((V)((-0.05)))), Lit(ref _sh[34], _ln[34], ((V)(0.5))), Lit(ref _sh[35], _ln[35], ((V)(0.5))), Lit(ref _sh[36], _ln[36], ((V)(0.6))), Lit(ref _sh[37], _ln[37], ((V)(0.3)), ((V)(0.3))), Lit(ref _sh[38], _ln[38], ((V)(0.3))), Lit(ref _sh[39], _ln[39], ((V)(0.6))), Lit(ref _sh[40], _ln[40], ((V)(0.8))), Lit(ref _sh[41], _ln[41], ((V)(30D)), ((V)(30D))), Lit(ref _sh[42], _ln[42], ((V)(0.5))), Lit(ref _sh[43], _ln[43], ((V)(16D))), Lit(ref _sh[44], _ln[44], ((V)(14D))), Lit(ref _sh[45], _ln[45], ((V)(0.4))));
SetC(GV("window", ref _ic18[5]), "HouseWalkRUN", Object_assign((GetC(GV("window", ref _ic18[3]), "HouseWalkRUN", ref _ic18[4]) is var _t61 && Truthy(_t61) ? _t61 : NewObj(0).V), RUN_17), ref _ic18[6]);
InvokeC(Object_keys(PROF_11), "forEach", ref _mc43[6], Fn((V _arrowThis69, int _argc62, V k_68, V _a65, V _a66, V _a67, V[] _rest63) => {
IC[] _ic71 = _ic;
V g_70 = default;
g_70 = (GetK(GRP_12, GetK(OF_13, k_68)) is var _t72 && Truthy(_t72) ? _t72 : GetC(GRP_12, "pet", ref _ic71[7]));
Call(cBuild_10, V.Undef, k_68, Object_assign(Lit(ref _sh[47], _ln[47], (GetK(ks_15, k_68) is var _t73 && Truthy(_t73) ? _t73 : ((V)("foot"))), GetI(g_70, 0), GetI(g_70, 0), ((V)("#3b3b4a"))), (GetK(C_16, k_68) is var _t74 && Truthy(_t74) ? _t74 : NewObj(0).V)));
return default;
}, 1, "", true));
return default;
}, 1, "", false));
        }
    }
}
