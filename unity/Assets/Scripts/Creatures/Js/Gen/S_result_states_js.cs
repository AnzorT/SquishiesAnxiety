// result-states.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_result_states_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^sob(@.+)?$", "");
_ic = NewIC(25);
_mc = NewMC(13);
_sh = new Shape[14];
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
new string[] { "resWait", "resWow", "resHappy", "resMiss", "resSad" },
new string[] { "k", "dur", "next", "ev", "emit" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc32 = _mc;
IC[] _ic15 = _ic;
V AR_8 = default;
V ER_9 = default;
V RR_10 = default;
V ST_11 = default;
V held_12 = default;
V derive_13 = default;
V add_14 = default;
if (_self1.IsNullish) _self1 = GlobalV;
if (Truthy(GetC(GV("window", ref _ic15[0]), "__resStates", ref _ic15[1]))) {
return default;
}
SetC(GV("window", ref _ic15[2]), "__resStates", (true ? V.True : V.False), ref _ic15[3]);
AR_8 = Fn((V _arrowThis23, int _argc16, V K_22, V _a19, V _a20, V _a21, V[] _rest17) => {
return Lit(ref _sh[0], _ln[0], K_22, K_22);
}, 1, "", true);
ER_9 = Fn((V _arrowThis31, int _argc24, V K_30, V _a27, V _a28, V _a29, V[] _rest25) => {
return Lit(ref _sh[1], _ln[1], K_30, K_30);
}, 1, "", true);
Object_assign(GetC(GetC(GV("window", ref _ic15[4]), "RiveRig", ref _ic15[5]), "PRE", ref _ic15[6]), Lit(ref _sh[6], _ln[6], Lit(ref _sh[2], _ln[2], ((V)(8D)), ((V)(36D)), ((V)((-14D))), ((V)(0D)), ((V)(780D)), Arr(((V)(3.4)), ((V)(5.6))), Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5"))), ((V)("star"))), Lit(ref _sh[3], _ln[3], ((V)(7D)), ((V)(26D)), ((V)((-5D))), ((V)(10D)), ((V)(620D)), Arr(((V)(2D)), ((V)(3.6))), Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4"))), ((V)("dot"))), Lit(ref _sh[4], _ln[4], ((V)(1D)), ((V)(9D)), ((V)((-16D))), ((V)((-3D))), ((V)(1300D)), Arr(((V)(1.8)), ((V)(2.2))), ((V)("heart"))), Lit(ref _sh[5], _ln[5], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(18D)), ((V)(1100D)), Arr(((V)(2.2)), ((V)(2.5))), Arr(((V)("#b9c4cc"))), ((V)("drop")))));
InvokeC(GetC(GV("window", ref _ic15[7]), "RiveRig", ref _ic15[8]), "add", ref _mc32[0], Lit(ref _sh[12], _ln[12], Lit(ref _sh[7], _ln[7], ((V)(2000D)), ((V)(160D)), NewObj(4).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.2))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.12))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.35)))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D))))))).V), Lit(ref _sh[8], _ln[8], ((V)(700D)), ((V)(70D)), ((V)("resHappy")), NewObj(6).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(1D)), ((V)("o"))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(700D)), ((V)(0.2)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(520D)), ((V)(0.7))), Arr(((V)(700D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(160D)), ((V)(1D)), ((V)("o"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.7)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D)))), Arr(((V)(120D)), ((V)(16D)), ((V)("o"))), Arr(((V)(700D)), ((V)(10D)), ((V)("io")))))).V), Lit(ref _sh[9], _ln[9], ((V)(1800D)), ((V)(160D)), NewObj(6).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(450D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(1350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0.35)), ((V)("io"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(12D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(900D)), ((V)(14D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(10D)), ((V)("io")))))).V), Lit(ref _sh[10], _ln[10], ((V)(760D)), ((V)(120D)), ((V)("resSad")), NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(520D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.1)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(600D)), ((V)((-0.45))), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.8)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(520D)), ((V)(0.2)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-14D))), ((V)("io")))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-12D))), ((V)("io")))))).V), Lit(ref _sh[11], _ln[11], ((V)(2600D)), ((V)(220D)), (true ? V.True : V.False), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.1))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.45)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.45))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.8))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-14D))))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)((-12D))))))).V)));
RR_10 = GetC(GV("window", ref _ic15[9]), "RiveRig", ref _ic15[10]);
ST_11 = GetC(RR_10, "STATES", ref _ic15[11]);
held_12 = Fn((V _arrowThis40, int _argc33, V S_39, V _a36, V _a37, V _a38, V[] _rest34) => {
MC[] _mc54 = _mc;
IC[] _ic43 = _ic;
double cut_41 = 0;
V k_42 = default;
if (Truthy((((((!(Truthy(S_39)) || !(Truthy(GetC(S_39, "k", ref _ic43[12])))) || !(Truthy(GetC(S_39, "dur", ref _ic43[13])))) ? V.True : V.False) is var _t44 && Truthy(_t44) ? _t44 : GetC(S_39, "loop", ref _ic43[14])) is var _t45 && Truthy(_t45) ? _t45 : GetC(S_39, "seq", ref _ic43[15])))) {
return V.Null;
}
cut_41 = 0D;
{
foreach (V _k46 in ForInKeys(GetC(S_39, "k", ref _ic43[16]))) {
V p_47 = default;
p_47 = _k46;
V L_48 = default;
L_48 = GetK(GetC(S_39, "k", ref _ic43[17]), p_47);
if (GtN(GetLen(L_48), 1D)) {
cut_41 = Max(cut_41, ToNum(GetI(GetIdx(L_48, (ToNum(GetLen(L_48)) - 2D)), 0)));
}
}
}
if (!(((cut_41 > 0D) && Lt(((V)(cut_41)), GetC(S_39, "dur", ref _ic43[18]))))) {
return V.Null;
}
k_42 = NewObj(0).V;
{
foreach (V _k49 in ForInKeys(GetC(S_39, "k", ref _ic43[19]))) {
V p_50 = default;
p_50 = _k49;
V L_51 = default;
V end_52 = default;
V @out_53 = default;
L_51 = GetK(GetC(S_39, "k", ref _ic43[20]), p_50);
end_52 = InvokeC(RR_10, "kv", ref _mc54[1], L_51, ((V)(cut_41)));
@out_53 = InvokeC(InvokeC(L_51, "filter", ref _mc54[3], Fn((V _arrowThis71, int _argc64, V q_70, V _a67, V _a68, V _a69, V[] _rest65) => {
return (LeN(GetI(q_70, 0), cut_41) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc54[4], Fn((V _arrowThis62, int _argc55, V q_61, V _a58, V _a59, V _a60, V[] _rest56) => {
MC[] _mc63 = _mc;
return InvokeC(q_61, "slice", ref _mc63[2]);
}, 1, "", true));
if (Truthy((GetLen(@out_53) is var _t72 && !Truthy(_t72) ? _t72 : (SEqN(GetI(GetI(@out_53, 0), 0), 0D) ? V.True : V.False)))) {
SetIdx(GetI(@out_53, 0), 1D, end_52);
}
SetK(k_42, p_50, @out_53);
}
}
return Object_assign(NewObj(0).V, S_39, Lit(ref _sh[13], _ln[13], k_42, ((V)(cut_41)), ((V)("resSob")), InvokeC((GetC(S_39, "ev", ref _ic43[21]) is var _t81 && Truthy(_t81) ? _t81 : Arr()), "filter", ref _mc54[5], Fn((V _arrowThis80, int _argc73, V e_79, V _a76, V _a77, V _a78, V[] _rest74) => {
return (LtN(GetI(e_79, 0), cut_41) ? V.True : V.False);
}, 1, "", true)), InvokeC(InvokeC((GetC(S_39, "emit", ref _ic43[22]) is var _t99 && Truthy(_t99) ? _t99 : Arr()), "filter", ref _mc54[8], Fn((V _arrowThis98, int _argc91, V m_97, V _a94, V _a95, V _a96, V[] _rest92) => {
return (LtN(GetI(m_97, 0), cut_41) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc54[9], Fn((V _arrowThis89, int _argc82, V m_88, V _a85, V _a86, V _a87, V[] _rest83) => {
MC[] _mc90 = _mc;
return InvokeC(Arr(GetI(m_88, 0), ((V)(Min(ToNum(GetI(m_88, 1)), cut_41)))), "concat", ref _mc90[7], InvokeC(m_88, "slice", ref _mc90[6], ((V)(2D))));
}, 1, "", true))));
return default;
}, 1, "", true);
derive_13 = Fn((V _arrowThis107, int _argc100, V name_106, V _a103, V _a104, V _a105, V[] _rest101) => {
MC[] _mc110 = _mc;
V m_108 = default;
V h_109 = default;
m_108 = InvokeC(NewRegExp(RX0, "^sob(@.+)?$", ""), "exec", ref _mc110[10], name_106);
if (!(Truthy(m_108))) {
return default;
}
h_109 = Call(held_12, V.Undef, GetK(ST_11, name_106));
if (Truthy(h_109)) {
SetK(ST_11, ((V)(JsStrBuf.Begin().S("resSob").V((GetI(m_108, 1) is var _t111 && Truthy(_t111) ? _t111 : ((V)("")))).End())), h_109);
}
return default;
}, 1, "", true);
InvokeC(Object_keys(ST_11), "forEach", ref _mc32[11], derive_13);
add_14 = GetC(RR_10, "add", ref _ic15[23]);
SetC(RR_10, "add", Fn((V _arrowThis119, int _argc112, V o_118, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc121 = _mc;
V r_120 = default;
r_120 = Call(add_14, V.Undef, o_118);
if (Truthy(o_118)) {
InvokeC(Object_keys(o_118), "forEach", ref _mc121[12], derive_13);
}
return r_120;
return default;
}, 1, "", true), ref _ic15[24]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
