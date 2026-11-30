// feed-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_feed_moves_js
    {


        static readonly IC[] _ic = new IC[36];
        public static void Run()
        {
Call(Named(boot_14 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V R_8 = default;
V FOODS_9 = default;
V loop_10 = default;
V once_11 = default;
V flat_12 = default;
V ST_13 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(G("window"), "RiveRig", ref _ic[0]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "add", ref _ic[1])))) || !(Truthy(GetC(R_8, "EATLIB", ref _ic[2]))))) {
Call(G("setTimeout"), V.Undef, boot_14.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "feedV", ref _ic[3]))) {
return default;
}
Set(R_8, "feedV", ((V)(1D)));
FOODS_9 = Object_keys(GetC(GetC(R_8, "EATLIB", ref _ic[4]), "FOODS", ref _ic[5]));
loop_10 = Fn((V _arrowThis24, int _argc15, V L_21, V tracks_22, V more_23, V _a20, V[] _rest16) => {
V k_25 = default;
k_25 = NewObj(0).V;
{
foreach (V _k26 in ForInKeys(tracks_22)) {
V p_27 = default;
p_27 = _k26;
V T_28 = default;
T_28 = InvokeC(GetK(tracks_22, p_27), "slice", ref _ic[6]);
if (Lt(GetIdx(GetIdx(T_28, (ToNum(GetC(T_28, "length", ref _ic[7])) - 1D)), 0D), L_21)) {
InvokeC(T_28, "push", ref _ic[8], Arr(L_21, GetIdx(GetIdx(T_28, 0D), 1D), ((V)("io"))));
}
SetK(k_25, p_27, T_28);
}
}
return Object_assign(NewObj(3).Put("loop", L_21).Put("k", k_25).Put("look", (true ? V.True : V.False)).V, (more_23 is var _t29 && Truthy(_t29) ? _t29 : NewObj(0).V));
return default;
}, 3, "", true);
once_11 = Fn((V _arrowThis39, int _argc30, V D_36, V tracks_37, V more_38, V _a35, V[] _rest31) => {
V k_40 = default;
k_40 = NewObj(0).V;
{
foreach (V _k41 in ForInKeys(tracks_37)) {
V p_42 = default;
p_42 = _k41;
V T_43 = default;
T_43 = InvokeC(GetK(tracks_37, p_42), "slice", ref _ic[9]);
if (GtN(GetIdx(GetIdx(T_43, 0D), 0D), 0D)) {
InvokeC(T_43, "unshift", ref _ic[11], Arr(((V)(0D)), (GetK(GetC(R_8, "REST", ref _ic[10]), p_42) is var _t44 && Truthy(_t44) ? _t44 : ((V)(0D)))));
}
if (Lt(GetIdx(GetIdx(T_43, (ToNum(GetC(T_43, "length", ref _ic[12])) - 1D)), 0D), D_36)) {
InvokeC(T_43, "push", ref _ic[14], Arr(D_36, (GetK(GetC(R_8, "REST", ref _ic[13]), p_42) is var _t45 && Truthy(_t45) ? _t45 : ((V)(0D))), ((V)("io"))));
}
SetK(k_40, p_42, T_43);
}
}
return Object_assign(NewObj(2).Put("dur", D_36).Put("k", k_40).V, (more_38 is var _t46 && Truthy(_t46) ? _t46 : NewObj(0).V));
return default;
}, 3, "", true);
flat_12 = FnTup((V _arrowThis55, int _argc47, V L_53, V v_54, V _a51, V _a52, V[] _rest48) => {
return new Tup(Arr(((V)(0D)), v_54), Arr(L_53, v_54));
}, 2, "", true);
ST_13 = NewObj(7).Put("feed_want5", Call(loop_10, V.Undef, ((V)(900D)), NewObj(19).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(180D)), ((V)(5.5)), ((V)("o"))), Arr(((V)(380D)), ((V)(0D)), ((V)("i"))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(630D)), ((V)(4D)), ((V)("o"))), Arr(((V)(830D)), ((V)(0D)), ((V)("i"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(120D)), ((V)((-0.08))), ((V)("o"))), Arr(((V)(380D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(470D)), ((V)((-0.06))), ((V)("o"))), Arr(((V)(830D)), ((V)(0.1)), ((V)("i"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(85D))), Arr(((V)(450D)), ((V)(105D)), ((V)("s"))), Arr(((V)(900D)), ((V)(85D)), ((V)("s"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(105D))), Arr(((V)(450D)), ((V)(85D)), ((V)("s"))), Arr(((V)(900D)), ((V)(105D)), ((V)("s"))))).Put("hLy", Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D))))).Put("hRy", Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D))))).Put("hLx", Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D)))).Put("hRx", Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D)))).Put("wide", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.9)))).Put("smile", Call(flat_12, V.Undef, ((V)(900D)), ((V)(1D)))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(450D)), ((V)(0.7)), ((V)("s"))), Arr(((V)(900D)), ((V)(0.55)), ((V)("s"))))).Put("mw", Call(flat_12, V.Undef, ((V)(900D)), ((V)(1.15)))).Put("tongue", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.35)))).Put("blush", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.8)))).Put("hap", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.15)))).Put("pitch", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.12)))).Put("earL", Arr(Arr(((V)(0D)), ((V)(8D))), Arr(((V)(450D)), ((V)(14D)), ((V)("s"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)(14D))), Arr(((V)(450D)), ((V)(8D)), ((V)("s"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(26D))), Arr(((V)(225D)), ((V)((-26D))), ((V)("s"))), Arr(((V)(450D)), ((V)(26D)), ((V)("s"))), Arr(((V)(675D)), ((V)((-26D))), ((V)("s"))))).V, NewObj(2).Put("ev", Arr(Arr(((V)(100D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), Arr(((V)(550D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))))).Put("emit", Arr(Arr(((V)(0D)), ((V)(900D)), ((V)(300D)), ((V)("drop")), ((V)("mouth")), ((V)(1D))))).V)).Put("feed_want4", Call(loop_10, V.Undef, ((V)(1300D)), NewObj(14).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(560D)), ((V)(0D)), ((V)("i"))), Arr(((V)(1300D)), ((V)(0D))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(200D)), ((V)((-0.04))), ((V)("o"))), Arr(((V)(560D)), ((V)(0.06)), ((V)("i"))), Arr(((V)(800D)), ((V)(0.03)), ((V)("io"))))).Put("armL", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D)))).Put("armR", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D)))).Put("hLy", Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D))))).Put("hRy", Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D))))).Put("smile", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(1D)))).Put("open", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.3)))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(650D)), ((V)(0.6)), ((V)("s"))))).Put("wide", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35)))).Put("blush", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35)))).Put("pitch", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.08)))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(3D))), Arr(((V)(650D)), ((V)((-3D))), ((V)("s"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(16D))), Arr(((V)(325D)), ((V)((-16D))), ((V)("s"))), Arr(((V)(650D)), ((V)(16D)), ((V)("s"))), Arr(((V)(975D)), ((V)((-16D))), ((V)("s"))))).V, NewObj(1).Put("ev", Arr(Arr(((V)(700D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D))))).V)).Put("feed_want3", Call(loop_10, V.Undef, ((V)(2400D)), NewObj(7).Put("smile", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.55)))).Put("hap", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.1)))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(500D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(800D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.04))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(2D))), Arr(((V)(1200D)), ((V)((-2D))), ((V)("s"))))).Put("armR", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(18D)))).Put("hRy", Call(flat_12, V.Undef, ((V)(2400D)), ((V)((-2D))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1200D)), ((V)(0.02)), ((V)("s"))))).V)).Put("feed_want2", Call(loop_10, V.Undef, ((V)(3000D)), NewObj(12).Put("close", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(1500D)), ((V)(0.55)), ((V)("s"))))).Put("smile", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0D)))).Put("mw", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.7)))).Put("frown", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.15)))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.05))), Arr(((V)(700D)), ((V)(0.05))), Arr(((V)(1300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1900D)), ((V)(0.09)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.05)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.08)))), Arr(((V)(1300D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(1900D)), ((V)((-0.14))), ((V)("io"))), Arr(((V)(2400D)), ((V)((-0.08))), ((V)("io"))))).Put("earL", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D))))).Put("earR", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D))))).Put("armL", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D))))).Put("armR", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(1500D)), ((V)((-0.8))), ((V)("s"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)((-3D)))), Arr(((V)(1500D)), ((V)((-5D))), ((V)("s"))))).V)).Put("feed_want1", Call(loop_10, V.Undef, ((V)(2000D)), NewObj(15).Put("frown", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.85)))).Put("sqz", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.35)))).Put("mw", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.55)))).Put("green", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.12)))).Put("pitch", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.18)))).Put("sq", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-0.05))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)((-0.45))), ((V)("io"))), Arr(((V)(450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(650D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))))).Put("armR", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(40D)))).Put("hRx", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(9D)))).Put("hRy", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-10D))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(30D))), Arr(((V)(1000D)), ((V)(40D)), ((V)("s"))))).Put("hLx", Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)((-11D))), ((V)("s"))))).Put("hLy", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-4D))))).Put("earL", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D))))).Put("earR", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D))))).V)).Put("feed_meh", Call(once_11, V.Undef, ((V)(2300D)), NewObj(13).Put("puff", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(250D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(750D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1900D)), ((V)(0.6))), Arr(((V)(2200D)), ((V)(1D)), ((V)("io"))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(1900D)), ((V)(0.45))), Arr(((V)(2200D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.02))), Arr(((V)(1150D)), ((V)(0.02))), Arr(((V)(1250D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.05)))), Arr(((V)(1250D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("hLx", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("hRx", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("earL", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1600D)), ((V)(5D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.25)), ((V)("io"))))).V, NewObj(1).Put("blend", ((V)(160D))).V)).Put("feed_yuck", Call(once_11, V.Undef, ((V)(3100D)), NewObj(15).Put("puff", Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(400D)), ((V)(0.55)), ((V)("io"))), Arr(((V)(600D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(950D)), ((V)(0D)), ((V)("io"))))).Put("sqz", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(950D)), ((V)(0.8))), Arr(((V)(1150D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(2700D)), ((V)(0.2))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.9))), Arr(((V)(2600D)), ((V)(0.8))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("green", Arr(Arr(((V)(0D)), ((V)(0.25))), Arr(((V)(1100D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.35))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(950D)), ((V)(0.04))), Arr(((V)(1050D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1200D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(950D)), ((V)(0D))), Arr(((V)(1050D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("x", Arr(Arr(((V)(1250D)), ((V)(0D))), Arr(((V)(1300D)), ((V)(0.8))), Arr(((V)(1350D)), ((V)((-0.8)))), Arr(((V)(1400D)), ((V)(0.8))), Arr(((V)(1450D)), ((V)((-0.8)))), Arr(((V)(1500D)), ((V)(0.7))), Arr(((V)(1550D)), ((V)((-0.6)))), Arr(((V)(1600D)), ((V)(0.4))), Arr(((V)(1650D)), ((V)(0D))))).Put("earL", Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io"))))).Put("tongue", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.55)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.5))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.2)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.2))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(50D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(50D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("hRx", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(12D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(12D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("hRy", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(2050D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2200D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2350D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2500D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).V, NewObj(2).Put("blend", ((V)(160D))).Put("ev", Arr(Arr(((V)(1150D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D))), Arr(((V)(1900D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D))))).V)).V;
{
foreach (V _k56 in new JsIter(FOODS_9)) {
V f_57 = default;
f_57 = _k56;
SetK(ST_13, ((V)(JsStrBuf.Begin().S("feed_love_").V(f_57).End())), NewObj(1).Put("seq", Arr(((V)(JsStrBuf.Begin().S("eat_").V(f_57).End())), ((V)("happy")))).V);
}
}
InvokeC(R_8, "add", ref _ic[15], ST_13);
{
foreach (V _k58 in new JsIter(FOODS_9)) {
V f_59 = default;
f_59 = _k58;
V st_60 = default;
V on_61 = default;
V was_62 = default;
st_60 = GetK(GetC(R_8, "STATES", ref _ic[16]), ((V)(JsStrBuf.Begin().S("eat_").V(f_59).End())));
if (!(Truthy(st_60))) {
continue;
}
on_61 = (GetC(st_60, "on", ref _ic[17]) is var _t63 && Truthy(_t63) ? _t63 : Set(st_60, "on", NewObj(0).V));
was_62 = GetC(on_61, "done", ref _ic[18]);
Set(on_61, "done", Fn((V _self64, int _argc65, V I_71, V e_72, V now_73, V _a70, V[] _rest66) => {
V a_74 = default;
V sv_75 = default;
if (_self64.IsNullish) _self64 = GlobalV;
if (Truthy(was_62)) {
Call(was_62, V.Undef, I_71, e_72, now_73);
}
a_74 = (GetC(I_71, "ext", ref _ic[19]) is var _t76 && !Truthy(_t76) ? _t76 : GetC(GetC(I_71, "ext", ref _ic[20]), "feedAfter", ref _ic[21]));
if (!(Truthy(a_74))) {
return default;
}
{
foreach (V _k77 in ForInKeys(GetC(I_71, "ext", ref _ic[22]))) {
V k_78 = default;
k_78 = _k77;
SetK(GetC(I_71, "ext", ref _ic[23]), k_78, ((V)(0D)));
}
}
sv_75 = ((GetC(I_71, "key", ref _ic[24]) is var _t79 && !Truthy(_t79) ? _t79 : GetK(GetC(R_8, "STATES", ref _ic[25]), ((V)(JsStrBuf.Begin().V(GetC(GetC(I_71, "cur", ref _ic[26]), "name", ref _ic[27])).S("@").V(GetC(I_71, "key", ref _ic[28])).End())))) is var _t80 && Truthy(_t80) ? _t80 : GetK(GetC(R_8, "STATES", ref _ic[29]), GetC(GetC(I_71, "cur", ref _ic[30]), "name", ref _ic[31])));
InvokeC(GetC(I_71, "queue", ref _ic[32]), "unshift", ref _ic[33], ((V)((GeN(a_74, 2D) ? "feed_meh" : "feed_yuck"))));
Set(GetC(I_71, "cur", ref _ic[35]), "t0", ((V)(((ToNum(now_73) - ToNum((GetC(sv_75, "dur", ref _ic[34]) is var _t81 && Truthy(_t81) ? _t81 : ((V)(0D))))) - 1D))));
return default;
}, 3, "", false));
}
}
Set(R_8, "FEED", NewObj(2).Put("FOODS", FOODS_9).Put("moves", Object_keys(ST_13)).V);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
