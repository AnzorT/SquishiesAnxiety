// result-states.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_result_states_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(9);
_mc = NewMC(1);
_sh = new Shape[13];
_ln = new string[][] {
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "resSpark", "resDust", "resHeart", "resTear" },
new string[] { "loop", "blend", "k" },
new string[] { "dur", "blend", "next", "k" },
new string[] { "loop", "blend", "k" },
new string[] { "dur", "blend", "next", "k" },
new string[] { "loop", "blend", "noBlink", "k" },
new string[] { "resWait", "resWow", "resHappy", "resMiss", "resSad" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc27 = _mc;
IC[] _ic10 = _ic;
V AR_8 = default;
V ER_9 = default;
if (_self1.IsNullish) _self1 = GlobalV;
if (Truthy(GetC(GV("window", ref _ic10[0]), "__resStates", ref _ic10[1]))) {
return default;
}
SetC(GV("window", ref _ic10[2]), "__resStates", (true ? V.True : V.False), ref _ic10[3]);
AR_8 = Fn((V _arrowThis18, int _argc11, V K_17, V _a14, V _a15, V _a16, V[] _rest12) => {
return Lit(ref _sh[0], _ln[0], K_17, K_17);
}, 1, "", true);
ER_9 = Fn((V _arrowThis26, int _argc19, V K_25, V _a22, V _a23, V _a24, V[] _rest20) => {
return Lit(ref _sh[1], _ln[1], K_25, K_25);
}, 1, "", true);
Object_assign(GetC(GetC(GV("window", ref _ic10[4]), "RiveRig", ref _ic10[5]), "PRE", ref _ic10[6]), Lit(ref _sh[6], _ln[6], Lit(ref _sh[2], _ln[2], ((V)(8D)), ((V)(36D)), ((V)((-14D))), ((V)(0D)), ((V)(780D)), Arr(((V)(3.4)), ((V)(5.6))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star"))), Lit(ref _sh[3], _ln[3], ((V)(7D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(620D)), Arr(((V)(2D)), ((V)(3.6))), Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4"))), ((V)("dot"))), Lit(ref _sh[4], _ln[4], ((V)(1D)), ((V)(9D)), ((V)((-16D))), ((V)((-3D))), ((V)(1300D)), Arr(((V)(1.8)), ((V)(2.2))), ((V)("heart"))), Lit(ref _sh[5], _ln[5], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(18D)), ((V)(1100D)), Arr(((V)(2.2)), ((V)(2.5))), Arr(((V)("#b9c4cc"))), ((V)("drop")))));
InvokeC(GetC(GV("window", ref _ic10[7]), "RiveRig", ref _ic10[8]), "add", ref _mc27[0], Lit(ref _sh[12], _ln[12], Lit(ref _sh[7], _ln[7], ((V)(2000D)), ((V)(160D)), NewObj(4).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.2))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.12))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.35)))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D))))))).V), Lit(ref _sh[8], _ln[8], ((V)(700D)), ((V)(70D)), ((V)("resHappy")), NewObj(6).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(1D)), ((V)("o"))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(700D)), ((V)(0.2)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(520D)), ((V)(0.7))), Arr(((V)(700D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(160D)), ((V)(1D)), ((V)("o"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.7)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D)))), Arr(((V)(120D)), ((V)(16D)), ((V)("o"))), Arr(((V)(700D)), ((V)(10D)), ((V)("io")))))).V), Lit(ref _sh[9], _ln[9], ((V)(1800D)), ((V)(160D)), NewObj(6).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(450D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(1350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0.35)), ((V)("io"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(12D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(900D)), ((V)(14D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(10D)), ((V)("io")))))).V), Lit(ref _sh[10], _ln[10], ((V)(760D)), ((V)(120D)), ((V)("resSad")), NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(520D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.1)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(600D)), ((V)((-0.45))), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.8)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(520D)), ((V)(0.2)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-14D))), ((V)("io")))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-12D))), ((V)("io")))))).V), Lit(ref _sh[11], _ln[11], ((V)(2600D)), ((V)(220D)), (true ? V.True : V.False), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.1))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.45)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.45))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.8))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-14D))))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)((-12D))))))).V)));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
