// result-states.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_result_states_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^sob(@.+)?$", "");

        static readonly IC[] _ic = new IC[34];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V AR_8 = default;
V ER_9 = default;
V RR_10 = default;
V ST_11 = default;
V held_12 = default;
V derive_13 = default;
V add_14 = default;
if (_self1.IsNullish) _self1 = GlobalV;
if (Truthy(GetC(G("window"), "__resStates", ref _ic[0]))) {
return default;
}
Set(G("window"), "__resStates", (true ? V.True : V.False));
AR_8 = Fn((V _arrowThis22, int _argc15, V K_21, V _a18, V _a19, V _a20, V[] _rest16) => {
return NewObj(2).Put("armL", K_21).Put("armR", K_21).V;
}, 1, "", true);
ER_9 = Fn((V _arrowThis30, int _argc23, V K_29, V _a26, V _a27, V _a28, V[] _rest24) => {
return NewObj(2).Put("earL", K_29).Put("earR", K_29).V;
}, 1, "", true);
Object_assign(GetC(GetC(G("window"), "RiveRig", ref _ic[1]), "PRE", ref _ic[2]), NewObj(4).Put("resSpark", NewObj(8).Put("n", ((V)(8D))).Put("sp", ((V)(36D))).Put("vy", ((V)((-14D)))).Put("g", ((V)(0D))).Put("life", ((V)(780D))).Put("r", Arr(((V)(3.4)), ((V)(5.6)))).Put("col", Arr(((V)("#fff3a0")), ((V)("#ffffff")), ((V)("#ffd23a")), ((V)("#ffd1f5")))).Put("kind", ((V)("star"))).V).Put("resDust", NewObj(8).Put("n", ((V)(7D))).Put("sp", ((V)(26D))).Put("vy", ((V)((-5D)))).Put("g", ((V)(10D))).Put("life", ((V)(620D))).Put("r", Arr(((V)(2D)), ((V)(3.6)))).Put("col", Arr(((V)("#ffffff")), ((V)("#fff6e6")), ((V)("#f6e2c4")))).Put("kind", ((V)("dot"))).V).Put("resHeart", NewObj(7).Put("n", ((V)(1D))).Put("sp", ((V)(9D))).Put("vy", ((V)((-16D)))).Put("g", ((V)((-3D)))).Put("life", ((V)(1300D))).Put("r", Arr(((V)(1.8)), ((V)(2.2)))).Put("kind", ((V)("heart"))).V).Put("resTear", NewObj(8).Put("n", ((V)(1D))).Put("sp", ((V)(0.6))).Put("vy", ((V)(3D))).Put("g", ((V)(18D))).Put("life", ((V)(1100D))).Put("r", Arr(((V)(2.2)), ((V)(2.5)))).Put("col", Arr(((V)("#b9c4cc")))).Put("kind", ((V)("drop"))).V).V);
InvokeC(GetC(G("window"), "RiveRig", ref _ic[3]), "add", ref _ic[4], NewObj(5).Put("resWait", NewObj(3).Put("loop", ((V)(2000D))).Put("blend", ((V)(160D))).Put("k", NewObj(4).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.2))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.12))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.35)))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D))))))).V).V).Put("resWow", NewObj(4).Put("dur", ((V)(700D))).Put("blend", ((V)(70D))).Put("next", ((V)("resHappy"))).Put("k", NewObj(6).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(1D)), ((V)("o"))), Arr(((V)(520D)), ((V)(1D))), Arr(((V)(700D)), ((V)(0.2)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(520D)), ((V)(0.7))), Arr(((V)(700D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(160D)), ((V)(1D)), ((V)("o"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.7)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-4D)))), Arr(((V)(120D)), ((V)(16D)), ((V)("o"))), Arr(((V)(700D)), ((V)(10D)), ((V)("io")))))).V).V).Put("resHappy", NewObj(3).Put("loop", ((V)(1800D))).Put("blend", ((V)(160D))).Put("k", NewObj(6).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0.6))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.35))), Arr(((V)(450D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(1350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0.35)), ((V)("io"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(12D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(10D))), Arr(((V)(900D)), ((V)(14D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(10D)), ((V)("io")))))).V).V).Put("resMiss", NewObj(4).Put("dur", ((V)(760D))).Put("blend", ((V)(120D))).Put("next", ((V)("resSad"))).Put("k", NewObj(9).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(520D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(760D)), ((V)(0.1)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(600D)), ((V)((-0.45))), ((V)("io"))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.8)), ((V)("io"))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.5)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(520D)), ((V)(0.2)), ((V)("io"))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-14D))), ((V)("io")))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)((-12D))), ((V)("io")))))).V).V).Put("resSad", NewObj(4).Put("loop", ((V)(2600D))).Put("blend", ((V)(220D))).Put("noBlink", (true ? V.True : V.False)).Put("k", NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.1))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.45)))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0.45))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.8))))).Put("teary", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_9, V.Undef, Arr(Arr(((V)(0D)), ((V)((-14D))))))).Spread(Call(AR_8, V.Undef, Arr(Arr(((V)(0D)), ((V)((-12D))))))).V).V).V);
RR_10 = GetC(G("window"), "RiveRig", ref _ic[5]);
ST_11 = GetC(RR_10, "STATES", ref _ic[6]);
held_12 = Fn((V _arrowThis38, int _argc31, V S_37, V _a34, V _a35, V _a36, V[] _rest32) => {
double cut_39 = 0;
V k_40 = default;
if (Truthy((((((!(Truthy(S_37)) || !(Truthy(GetC(S_37, "k", ref _ic[7])))) || !(Truthy(GetC(S_37, "dur", ref _ic[8])))) ? V.True : V.False) is var _t41 && Truthy(_t41) ? _t41 : GetC(S_37, "loop", ref _ic[9])) is var _t42 && Truthy(_t42) ? _t42 : GetC(S_37, "seq", ref _ic[10])))) {
return V.Null;
}
cut_39 = 0D;
{
foreach (V _k43 in ForInKeys(GetC(S_37, "k", ref _ic[11]))) {
V p_44 = default;
p_44 = _k43;
V L_45 = default;
L_45 = GetK(GetC(S_37, "k", ref _ic[12]), p_44);
if (GtN(GetC(L_45, "length", ref _ic[13]), 1D)) {
cut_39 = Max(cut_39, ToNum(GetIdx(GetIdx(L_45, (ToNum(GetC(L_45, "length", ref _ic[14])) - 2D)), 0D)));
}
}
}
if (!(((cut_39 > 0D) && Lt(((V)(cut_39)), GetC(S_37, "dur", ref _ic[15]))))) {
return V.Null;
}
k_40 = NewObj(0).V;
{
foreach (V _k46 in ForInKeys(GetC(S_37, "k", ref _ic[16]))) {
V p_47 = default;
p_47 = _k46;
V L_48 = default;
V end_49 = default;
V @out_50 = default;
L_48 = GetK(GetC(S_37, "k", ref _ic[17]), p_47);
end_49 = InvokeC(RR_10, "kv", ref _ic[18], L_48, ((V)(cut_39)));
@out_50 = InvokeC(InvokeC(L_48, "filter", ref _ic[20], Fn((V _arrowThis66, int _argc59, V q_65, V _a62, V _a63, V _a64, V[] _rest60) => {
return (LeN(GetIdx(q_65, 0D), cut_39) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[21], Fn((V _arrowThis58, int _argc51, V q_57, V _a54, V _a55, V _a56, V[] _rest52) => {
return InvokeC(q_57, "slice", ref _ic[19]);
}, 1, "", true));
if (Truthy((GetC(@out_50, "length", ref _ic[22]) is var _t67 && !Truthy(_t67) ? _t67 : (SEqN(GetIdx(GetIdx(@out_50, 0D), 0D), 0D) ? V.True : V.False)))) {
SetIdx(GetIdx(@out_50, 0D), 1D, end_49);
}
SetK(k_40, p_47, @out_50);
}
}
return Object_assign(NewObj(0).V, S_37, NewObj(5).Put("k", k_40).Put("dur", ((V)(cut_39))).Put("next", ((V)("resSob"))).Put("ev", InvokeC((GetC(S_37, "ev", ref _ic[23]) is var _t76 && Truthy(_t76) ? _t76 : Arr()), "filter", ref _ic[24], Fn((V _arrowThis75, int _argc68, V e_74, V _a71, V _a72, V _a73, V[] _rest69) => {
return (LtN(GetIdx(e_74, 0D), cut_39) ? V.True : V.False);
}, 1, "", true))).Put("emit", InvokeC(InvokeC((GetC(S_37, "emit", ref _ic[27]) is var _t93 && Truthy(_t93) ? _t93 : Arr()), "filter", ref _ic[28], Fn((V _arrowThis92, int _argc85, V m_91, V _a88, V _a89, V _a90, V[] _rest86) => {
return (LtN(GetIdx(m_91, 0D), cut_39) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[29], Fn((V _arrowThis84, int _argc77, V m_83, V _a80, V _a81, V _a82, V[] _rest78) => {
return InvokeC(Arr(GetIdx(m_83, 0D), ((V)(Min(ToNum(GetIdx(m_83, 1D)), cut_39)))), "concat", ref _ic[26], InvokeC(m_83, "slice", ref _ic[25], ((V)(2D))));
}, 1, "", true))).V);
return default;
}, 1, "", true);
derive_13 = Fn((V _arrowThis101, int _argc94, V name_100, V _a97, V _a98, V _a99, V[] _rest95) => {
V m_102 = default;
V h_103 = default;
m_102 = InvokeC(NewRegExp(RX0, "^sob(@.+)?$", ""), "exec", ref _ic[30], name_100);
if (!(Truthy(m_102))) {
return default;
}
h_103 = Call(held_12, V.Undef, GetK(ST_11, name_100));
if (Truthy(h_103)) {
SetK(ST_11, ((V)(JsStrBuf.Begin().S("resSob").V((GetIdx(m_102, 1D) is var _t104 && Truthy(_t104) ? _t104 : ((V)("")))).End())), h_103);
}
return default;
}, 1, "", true);
InvokeC(Object_keys(ST_11), "forEach", ref _ic[31], derive_13);
add_14 = GetC(RR_10, "add", ref _ic[32]);
Set(RR_10, "add", Fn((V _arrowThis112, int _argc105, V o_111, V _a108, V _a109, V _a110, V[] _rest106) => {
V r_113 = default;
r_113 = Call(add_14, V.Undef, o_111);
if (Truthy(o_111)) {
InvokeC(Object_keys(o_111), "forEach", ref _ic[33], derive_13);
}
return r_113;
return default;
}, 1, "", true));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
