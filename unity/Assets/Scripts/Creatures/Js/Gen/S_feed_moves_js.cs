// feed-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_feed_moves_js
    {


        static readonly IC[] _ic = new IC[69];
        public static void Run()
        {
Call(Named(boot_18 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V R_8 = default;
V FOODS_9 = default;
V loop_10 = default;
V once_11 = default;
V flat_12 = default;
V ST_13 = default;
V DRAMA_14 = default;
double EASE_15 = 0;
V own_16 = default;
V cut_17 = default;
if (_self1.IsNullish) _self1 = GlobalV;
R_8 = GetC(G("window"), "RiveRig", ref _ic[0]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "add", ref _ic[1])))) || !(Truthy(GetC(R_8, "EATLIB", ref _ic[2]))))) {
Call(G("setTimeout"), V.Undef, boot_18.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "feedV", ref _ic[3]))) {
return default;
}
Set(R_8, "feedV", ((V)(1D)));
FOODS_9 = Object_keys(GetC(GetC(R_8, "EATLIB", ref _ic[4]), "FOODS", ref _ic[5]));
loop_10 = Fn((V _arrowThis28, int _argc19, V L_25, V tracks_26, V more_27, V _a24, V[] _rest20) => {
V k_29 = default;
k_29 = NewObj(0).V;
{
foreach (V _k30 in ForInKeys(tracks_26)) {
V p_31 = default;
p_31 = _k30;
V T_32 = default;
T_32 = InvokeC(GetK(tracks_26, p_31), "slice", ref _ic[6]);
if (Lt(GetIdx(GetIdx(T_32, (ToNum(GetC(T_32, "length", ref _ic[7])) - 1D)), 0D), L_25)) {
InvokeC(T_32, "push", ref _ic[8], Arr(L_25, GetIdx(GetIdx(T_32, 0D), 1D), ((V)("io"))));
}
SetK(k_29, p_31, T_32);
}
}
return Object_assign(NewObj(3).Put("loop", L_25).Put("k", k_29).Put("look", (true ? V.True : V.False)).V, (more_27 is var _t33 && Truthy(_t33) ? _t33 : NewObj(0).V));
return default;
}, 3, "", true);
once_11 = Fn((V _arrowThis43, int _argc34, V D_40, V tracks_41, V more_42, V _a39, V[] _rest35) => {
V k_44 = default;
k_44 = NewObj(0).V;
{
foreach (V _k45 in ForInKeys(tracks_41)) {
V p_46 = default;
p_46 = _k45;
V T_47 = default;
T_47 = InvokeC(GetK(tracks_41, p_46), "slice", ref _ic[9]);
if (GtN(GetIdx(GetIdx(T_47, 0D), 0D), 0D)) {
InvokeC(T_47, "unshift", ref _ic[11], Arr(((V)(0D)), (GetK(GetC(R_8, "REST", ref _ic[10]), p_46) is var _t48 && Truthy(_t48) ? _t48 : ((V)(0D)))));
}
if (Lt(GetIdx(GetIdx(T_47, (ToNum(GetC(T_47, "length", ref _ic[12])) - 1D)), 0D), D_40)) {
InvokeC(T_47, "push", ref _ic[14], Arr(D_40, (GetK(GetC(R_8, "REST", ref _ic[13]), p_46) is var _t49 && Truthy(_t49) ? _t49 : ((V)(0D))), ((V)("io"))));
}
SetK(k_44, p_46, T_47);
}
}
return Object_assign(NewObj(2).Put("dur", D_40).Put("k", k_44).V, (more_42 is var _t50 && Truthy(_t50) ? _t50 : NewObj(0).V));
return default;
}, 3, "", true);
flat_12 = FnTup((V _arrowThis59, int _argc51, V L_57, V v_58, V _a55, V _a56, V[] _rest52) => {
return new Tup(Arr(((V)(0D)), v_58), Arr(L_57, v_58));
}, 2, "", true);
ST_13 = NewObj(12).Put("feed_want5", Call(loop_10, V.Undef, ((V)(900D)), NewObj(19).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(180D)), ((V)(5.5)), ((V)("o"))), Arr(((V)(380D)), ((V)(0D)), ((V)("i"))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(630D)), ((V)(4D)), ((V)("o"))), Arr(((V)(830D)), ((V)(0D)), ((V)("i"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(120D)), ((V)((-0.08))), ((V)("o"))), Arr(((V)(380D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(470D)), ((V)((-0.06))), ((V)("o"))), Arr(((V)(830D)), ((V)(0.1)), ((V)("i"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(85D))), Arr(((V)(450D)), ((V)(105D)), ((V)("s"))), Arr(((V)(900D)), ((V)(85D)), ((V)("s"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(105D))), Arr(((V)(450D)), ((V)(85D)), ((V)("s"))), Arr(((V)(900D)), ((V)(105D)), ((V)("s"))))).Put("hLy", Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D))))).Put("hRy", Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D))))).Put("hLx", Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D)))).Put("hRx", Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D)))).Put("wide", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.9)))).Put("smile", Call(flat_12, V.Undef, ((V)(900D)), ((V)(1D)))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(450D)), ((V)(0.7)), ((V)("s"))), Arr(((V)(900D)), ((V)(0.55)), ((V)("s"))))).Put("mw", Call(flat_12, V.Undef, ((V)(900D)), ((V)(1.15)))).Put("tongue", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.35)))).Put("blush", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.8)))).Put("hap", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.15)))).Put("pitch", Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.12)))).Put("earL", Arr(Arr(((V)(0D)), ((V)(8D))), Arr(((V)(450D)), ((V)(14D)), ((V)("s"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)(14D))), Arr(((V)(450D)), ((V)(8D)), ((V)("s"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(26D))), Arr(((V)(225D)), ((V)((-26D))), ((V)("s"))), Arr(((V)(450D)), ((V)(26D)), ((V)("s"))), Arr(((V)(675D)), ((V)((-26D))), ((V)("s"))))).V, NewObj(2).Put("ev", Arr(Arr(((V)(100D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), Arr(((V)(550D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))))).Put("emit", Arr(Arr(((V)(0D)), ((V)(900D)), ((V)(300D)), ((V)("drop")), ((V)("mouth")), ((V)(1D))))).V)).Put("feed_want4", Call(loop_10, V.Undef, ((V)(1300D)), NewObj(14).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(560D)), ((V)(0D)), ((V)("i"))), Arr(((V)(1300D)), ((V)(0D))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(200D)), ((V)((-0.04))), ((V)("o"))), Arr(((V)(560D)), ((V)(0.06)), ((V)("i"))), Arr(((V)(800D)), ((V)(0.03)), ((V)("io"))))).Put("armL", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D)))).Put("armR", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D)))).Put("hLy", Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D))))).Put("hRy", Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D))))).Put("smile", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(1D)))).Put("open", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.3)))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(650D)), ((V)(0.6)), ((V)("s"))))).Put("wide", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35)))).Put("blush", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35)))).Put("pitch", Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.08)))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(3D))), Arr(((V)(650D)), ((V)((-3D))), ((V)("s"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(16D))), Arr(((V)(325D)), ((V)((-16D))), ((V)("s"))), Arr(((V)(650D)), ((V)(16D)), ((V)("s"))), Arr(((V)(975D)), ((V)((-16D))), ((V)("s"))))).V, NewObj(1).Put("ev", Arr(Arr(((V)(700D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D))))).V)).Put("feed_want3", Call(loop_10, V.Undef, ((V)(2400D)), NewObj(7).Put("smile", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.55)))).Put("hap", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.1)))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(500D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(800D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.04))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(2D))), Arr(((V)(1200D)), ((V)((-2D))), ((V)("s"))))).Put("armR", Call(flat_12, V.Undef, ((V)(2400D)), ((V)(18D)))).Put("hRy", Call(flat_12, V.Undef, ((V)(2400D)), ((V)((-2D))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1200D)), ((V)(0.02)), ((V)("s"))))).V)).Put("feed_want2", Call(loop_10, V.Undef, ((V)(3000D)), NewObj(12).Put("close", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(1500D)), ((V)(0.55)), ((V)("s"))))).Put("smile", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0D)))).Put("mw", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.7)))).Put("frown", Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.15)))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.05))), Arr(((V)(700D)), ((V)(0.05))), Arr(((V)(1300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1900D)), ((V)(0.09)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.05)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.08)))), Arr(((V)(1300D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(1900D)), ((V)((-0.14))), ((V)("io"))), Arr(((V)(2400D)), ((V)((-0.08))), ((V)("io"))))).Put("earL", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D))))).Put("earR", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D))))).Put("armL", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D))))).Put("armR", Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(1500D)), ((V)((-0.8))), ((V)("s"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)((-3D)))), Arr(((V)(1500D)), ((V)((-5D))), ((V)("s"))))).V)).Put("feed_want1", Call(loop_10, V.Undef, ((V)(2000D)), NewObj(15).Put("frown", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.85)))).Put("sqz", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.35)))).Put("mw", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.55)))).Put("green", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.12)))).Put("pitch", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.18)))).Put("sq", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-0.05))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)((-0.45))), ((V)("io"))), Arr(((V)(450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(650D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))))).Put("armR", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(40D)))).Put("hRx", Call(flat_12, V.Undef, ((V)(2000D)), ((V)(9D)))).Put("hRy", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-10D))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(30D))), Arr(((V)(1000D)), ((V)(40D)), ((V)("s"))))).Put("hLx", Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)((-11D))), ((V)("s"))))).Put("hLy", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-4D))))).Put("earL", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D))))).Put("earR", Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D))))).V)).Put("feed_meh", Call(once_11, V.Undef, ((V)(2300D)), NewObj(13).Put("puff", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(250D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(750D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1900D)), ((V)(0.6))), Arr(((V)(2200D)), ((V)(1D)), ((V)("io"))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(1900D)), ((V)(0.45))), Arr(((V)(2200D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.02))), Arr(((V)(1150D)), ((V)(0.02))), Arr(((V)(1250D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.05)))), Arr(((V)(1250D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("hLx", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("hRx", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("earL", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1600D)), ((V)(5D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.25)), ((V)("io"))))).V, NewObj(1).Put("blend", ((V)(420D))).V)).Put("feed_yuck", Call(once_11, V.Undef, ((V)(3100D)), NewObj(15).Put("puff", Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(400D)), ((V)(0.55)), ((V)("io"))), Arr(((V)(600D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(950D)), ((V)(0D)), ((V)("io"))))).Put("sqz", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(950D)), ((V)(0.8))), Arr(((V)(1150D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(2700D)), ((V)(0.2))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.9))), Arr(((V)(2600D)), ((V)(0.8))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("green", Arr(Arr(((V)(0D)), ((V)(0.25))), Arr(((V)(1100D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.35))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(950D)), ((V)(0.04))), Arr(((V)(1050D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1200D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(950D)), ((V)(0D))), Arr(((V)(1050D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("x", Arr(Arr(((V)(1250D)), ((V)(0D))), Arr(((V)(1300D)), ((V)(0.8))), Arr(((V)(1350D)), ((V)((-0.8)))), Arr(((V)(1400D)), ((V)(0.8))), Arr(((V)(1450D)), ((V)((-0.8)))), Arr(((V)(1500D)), ((V)(0.7))), Arr(((V)(1550D)), ((V)((-0.6)))), Arr(((V)(1600D)), ((V)(0.4))), Arr(((V)(1650D)), ((V)(0D))))).Put("earL", Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io"))))).Put("tongue", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.55)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.5))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.2)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.2))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(50D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(50D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("hRx", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(12D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(12D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).Put("hRy", Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(2050D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2200D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2350D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2500D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))).V, NewObj(2).Put("blend", ((V)(420D))).Put("ev", Arr(Arr(((V)(1150D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D))), Arr(((V)(1900D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D))))).V)).Put("feed_joy", Call(once_11, V.Undef, ((V)(2100D)), NewObj(11).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(300D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1650D)), ((V)(1D))), Arr(((V)(2050D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2050D)), ((V)(0.2)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2050D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(430D)), ((V)(5D)), ((V)("o"))), Arr(((V)(650D)), ((V)(0D)), ((V)("i"))), Arr(((V)(880D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("i"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(430D)), ((V)((-0.06))), ((V)("o"))), Arr(((V)(650D)), ((V)(0.1)), ((V)("i"))), Arr(((V)(770D)), ((V)((-0.04))), ((V)("o"))), Arr(((V)(1080D)), ((V)(0.06)), ((V)("i"))), Arr(((V)(1320D)), ((V)(0D)), ((V)("io"))))).Put("armL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(70D)), ((V)("o"))), Arr(((V)(1350D)), ((V)(70D))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io"))))).Put("armR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(70D)), ((V)("o"))), Arr(((V)(1350D)), ((V)(70D))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io"))))).Put("hLy", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1350D)), ((V)((-4D)))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io"))))).Put("hRy", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1350D)), ((V)((-4D)))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io"))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(20D)), ((V)("io"))), Arr(((V)(500D)), ((V)((-20D))), ((V)("io"))), Arr(((V)(750D)), ((V)(20D)), ((V)("io"))), Arr(((V)(1000D)), ((V)((-20D))), ((V)("io"))), Arr(((V)(1250D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1500D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).V, NewObj(2).Put("blend", ((V)(420D))).Put("ev", Arr(Arr(((V)(350D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), Arr(((V)(950D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))))).V)).Put("feed_content", Call(once_11, V.Undef, ((V)(1500D)), NewObj(7).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1150D)), ((V)(0.9))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(300D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.7))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io"))))).Put("tongue", Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0.4)), ((V)("o"))), Arr(((V)(600D)), ((V)(0.35))), Arr(((V)(760D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0.15)), ((V)("o"))), Arr(((V)(600D)), ((V)(0.12))), Arr(((V)(760D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1350D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.03))), Arr(((V)(400D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(800D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(1150D)), ((V)(0.3))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io"))))).V, NewObj(1).Put("blend", ((V)(420D))).V)).Put("feed_hot", Call(once_11, V.Undef, ((V)(1900D)), NewObj(7).Put("red", Arr(Arr(((V)(0D)), ((V)(0.15))), Arr(((V)(450D)), ((V)(0.85)), ((V)("io"))), Arr(((V)(1250D)), ((V)(0.85))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(400D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1500D)), ((V)(0.9))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1850D)), ((V)(0.3)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(450D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(1350D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("earL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(6D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(6D))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(6D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(6D))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io"))))).V, NewObj(2).Put("blend", ((V)(420D))).Put("ev", Arr(Arr(((V)(600D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D))))).V)).Put("feed_tart", Call(once_11, V.Undef, ((V)(1500D)), NewObj(7).Put("sqz", Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(140D)), ((V)(0.75)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.75))), Arr(((V)(680D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(0.9))), Arr(((V)(140D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.5))), Arr(((V)(680D)), ((V)(1D)), ((V)("io"))))).Put("earL", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(10D)), ((V)("o"))), Arr(((V)(460D)), ((V)(10D))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(10D)), ((V)("o"))), Arr(((V)(460D)), ((V)(10D))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.06))), Arr(((V)(700D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(600D)), ((V)(0D))), Arr(((V)(850D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1250D)), ((V)(0.9))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(600D)), ((V)(0D))), Arr(((V)(850D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1250D)), ((V)(1D))), Arr(((V)(1480D)), ((V)(0.3)), ((V)("io"))))).V, NewObj(1).Put("blend", ((V)(420D))).V)).Put("feed_settle", Call(once_11, V.Undef, ((V)(1100D)), NewObj(6).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.05))), Arr(((V)(450D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(950D)), ((V)(0D)), ((V)("io"))))).Put("frown", Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(500D)), ((V)(0.35))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("earL", Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("earR", Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).V, NewObj(1).Put("blend", ((V)(420D))).V)).V;
InvokeC(R_8, "add", ref _ic[15], ST_13);
DRAMA_14 = NewObj(2).Put("spicy", ((V)("feed_hot"))).Put("sour", ((V)("feed_tart"))).V;
EASE_15 = 380D;
own_16 = Fn((V _arrowThis67, int _argc60, V I_66, V _a63, V _a64, V _a65, V[] _rest61) => {
return ((GetC(I_66, "key", ref _ic[16]) is var _t68 && !Truthy(_t68) ? _t68 : GetK(GetC(R_8, "STATES", ref _ic[17]), ((V)(JsStrBuf.Begin().V(GetC(GetC(I_66, "cur", ref _ic[18]), "name", ref _ic[19])).S("@").V(GetC(I_66, "key", ref _ic[20])).End())))) is var _t69 && Truthy(_t69) ? _t69 : GetK(GetC(R_8, "STATES", ref _ic[21]), GetC(GetC(I_66, "cur", ref _ic[22]), "name", ref _ic[23])));
}, 1, "", true);
cut_17 = Fn((V _arrowThis80, int _argc70, V I_76, V moves_77, V name_78, V t0_79, V[] _rest71) => {
return Call(G("setTimeout"), V.Undef, Fn((V _self94, int _argc95, V _a97, V _a98, V _a99, V _a100, V[] _rest96) => {
if (_self94.IsNullish) _self94 = GlobalV;
if ((!SEq(GetC(GetC(I_76, "cur", ref _ic[39]), "name", ref _ic[40]), name_78) || !SEq(GetC(GetC(I_76, "cur", ref _ic[41]), "t0", ref _ic[42]), t0_79))) {
return default;
}
{
foreach (V _k101 in ForInKeys(GetC(I_76, "ext", ref _ic[43]))) {
V k_89 = default;
k_89 = _k101;
SetK(GetC(I_76, "ext", ref _ic[44]), k_89, ((V)(0D)));
}
}
{
double i_90 = 0;
i_90 = (ToNum(GetC(moves_77, "length", ref _ic[45])) - 1D);
while (true) {
if (!((i_90 >= 0D))) break;
InvokeC(GetC(I_76, "queue", ref _ic[46]), "unshift", ref _ic[47], GetIdx(moves_77, i_90));
i_90--;
}
}
if (Truthy(((!(Truthy(GetC(I_76, "prev", ref _ic[48]))) ? V.True : V.False) is var _t103 && !Truthy(_t103) ? _t103 : GetC(I_76, "lastP", ref _ic[49])))) {
Set(I_76, "prev", NewObj(1).Put("frozen", GetC(I_76, "lastP", ref _ic[50])).V);
}
Set(GetC(I_76, "cur", ref _ic[53]), "t0", ((V)(((ToNum(InvokeC(G("performance"), "now", ref _ic[51])) - ToNum((GetC(Call(own_16, V.Undef, I_76), "dur", ref _ic[52]) is var _t104 && Truthy(_t104) ? _t104 : ((V)(0D))))) - 1D))));
return default;
}, 0, "", false), ((V)(0D)));
}, 4, "", true);
{
foreach (V _k105 in new JsIter(FOODS_9)) {
V f_106 = default;
f_106 = _k105;
V st_107 = default;
V on_108 = default;
V was_109 = default;
V drama_110 = default;
st_107 = GetK(GetC(R_8, "STATES", ref _ic[54]), ((V)(JsStrBuf.Begin().S("eat_").V(f_106).End())));
if (!(Truthy(st_107))) {
continue;
}
on_108 = (GetC(st_107, "on", ref _ic[55]) is var _t111 && Truthy(_t111) ? _t111 : Set(st_107, "on", NewObj(0).V));
was_109 = GetC(on_108, "done", ref _ic[56]);
drama_110 = GetK(DRAMA_14, GetC(GetK(GetC(GetC(R_8, "EATLIB", ref _ic[57]), "FOODS", ref _ic[58]), f_106), "react", ref _ic[59]));
Set(on_108, "done", Fn((V _self112, int _argc113, V I_119, V e_120, V now_121, V _a118, V[] _rest114) => {
V lv_122 = default;
V likes_123 = default;
V after_124 = default;
V name_125 = default;
V t0_126 = default;
double left_127 = 0;
if (_self112.IsNullish) _self112 = GlobalV;
if (Truthy(was_109)) {
Call(was_109, V.Undef, I_119, e_120, now_121);
}
lv_122 = (GetC(I_119, "ext", ref _ic[60]) is var _t128 && !Truthy(_t128) ? _t128 : GetC(GetC(I_119, "ext", ref _ic[61]), "feedAfter", ref _ic[62]));
if (!(Truthy(lv_122))) {
return default;
}
likes_123 = (GeN(lv_122, 3D) ? V.True : V.False);
after_124 = ((V)((GeN(lv_122, 5D) ? "feed_joy" : (Truthy(likes_123) ? "feed_content" : (SEqN(lv_122, 2D) ? "feed_meh" : "feed_yuck")))));
name_125 = GetC(GetC(I_119, "cur", ref _ic[63]), "name", ref _ic[64]);
t0_126 = GetC(GetC(I_119, "cur", ref _ic[65]), "t0", ref _ic[66]);
Set(GetC(I_119, "ext", ref _ic[67]), "feedAfter", ((V)(0D)));
if (Truthy((drama_110 is var _t129 && !Truthy(_t129) ? _t129 : likes_123))) {
Call(cut_17, V.Undef, I_119, (GeN(lv_122, 5D) ? Arr(drama_110, ((V)("feed_joy"))) : Arr(drama_110)), name_125, t0_126);
return default;
}
if ((!(Truthy(drama_110)) && !(Truthy(likes_123)))) {
Call(cut_17, V.Undef, I_119, Arr(after_124), name_125, t0_126);
return default;
}
left_127 = ((ToNum((GetC(Call(own_16, V.Undef, I_119), "dur", ref _ic[68]) is var _t130 && Truthy(_t130) ? _t130 : ((V)(0D)))) - (ToNum(now_121) - ToNum(t0_126))) - EASE_15);
Call(G("setTimeout"), V.Undef, Fn((V _self138, int _argc139, V _a141, V _a142, V _a143, V _a144, V[] _rest140) => {
if (_self138.IsNullish) _self138 = GlobalV;
Call(cut_17, V.Undef, I_119, Arr((Truthy(drama_110) ? ((V)("feed_settle")) : after_124)), name_125, t0_126);
return default;
}, 0, "", false), ((V)(Max(0D, left_127))));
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
