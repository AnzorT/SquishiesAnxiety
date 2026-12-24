// feed-moves.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_feed_moves_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(70);
_mc = NewMC(10);
_sh = new Shape[28];
_ln = new string[][] {
new string[] { "loop", "k", "look" },
new string[] { "dur", "k" },
new string[] { "lift", "sq", "armL", "armR", "hLy", "hRy", "hLx", "hRx", "wide", "smile", "open", "mw", "tongue", "blush", "hap", "pitch", "earL", "earR", "wag" },
new string[] { "ev", "emit" },
new string[] { "lift", "sq", "armL", "armR", "hLy", "hRy", "smile", "open", "hap", "wide", "blush", "pitch", "htilt", "wag" },
new string[] { "ev" },
new string[] { "smile", "hap", "pitch", "htilt", "armR", "hRy", "sq" },
new string[] { "close", "smile", "mw", "frown", "sq", "pitch", "earL", "earR", "armL", "armR", "lean", "htilt" },
new string[] { "frown", "sqz", "mw", "green", "pitch", "sq", "turn", "armR", "hRx", "hRy", "armL", "hLx", "hLy", "earL", "earR" },
new string[] { "puff", "mw", "close", "sq", "pitch", "armL", "armR", "hLx", "hRx", "earL", "earR", "htilt", "smile" },
new string[] { "blend" },
new string[] { "puff", "sqz", "frown", "green", "sq", "wide", "x", "earL", "earR", "tongue", "open", "pitch", "armR", "hRx", "hRy" },
new string[] { "blend", "ev" },
new string[] { "hap", "smile", "blush", "lift", "sq", "armL", "armR", "hLy", "hRy", "wag", "htilt" },
new string[] { "blend", "ev" },
new string[] { "smile", "hap", "tongue", "open", "pitch", "sq", "blush" },
new string[] { "blend" },
new string[] { "red", "hap", "smile", "sq", "htilt", "earL", "earR" },
new string[] { "blend", "ev" },
new string[] { "sqz", "mw", "earL", "earR", "sq", "hap", "smile" },
new string[] { "blend" },
new string[] { "sq", "pitch", "frown", "close", "earL", "earR" },
new string[] { "blend" },
new string[] { "feed_want5", "feed_want4", "feed_want3", "feed_want2", "feed_want1", "feed_meh", "feed_yuck", "feed_joy", "feed_content", "feed_hot", "feed_tart", "feed_settle" },
new string[] { "spicy", "sour" },
new string[] { "frozen" },
new string[] { "frozen" },
new string[] { "FOODS", "moves" }
};
Call(Named(boot_19 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc64 = _mc;
IC[] _ic18 = _ic;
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
R_8 = GetC(GV("window", ref _ic18[0]), "RiveRig", ref _ic18[1]);
if (((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "add", ref _ic18[2])))) || !(Truthy(GetC(R_8, "EATLIB", ref _ic18[3]))))) {
Call(GV("setTimeout", ref _ic18[4]), V.Undef, boot_19.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "feedV", ref _ic18[5]))) {
return default;
}
SetC(R_8, "feedV", ((V)(1D)), ref _ic18[6]);
FOODS_9 = Object_keys(GetC(GetC(R_8, "EATLIB", ref _ic18[7]), "FOODS", ref _ic18[8]));
loop_10 = Fn((V _arrowThis29, int _argc20, V L_26, V tracks_27, V more_28, V _a25, V[] _rest21) => {
MC[] _mc34 = _mc;
V k_30 = default;
k_30 = NewObj(0).V;
{
foreach (V _k31 in ForInKeys(tracks_27)) {
V p_32 = default;
p_32 = _k31;
V T_33 = default;
T_33 = InvokeC(GetK(tracks_27, p_32), "slice", ref _mc34[0]);
if (Lt(GetI(GetIdx(T_33, (ToNum(GetLen(T_33)) - 1D)), 0), L_26)) {
PushC(T_33, ref _mc34[1], Arr(L_26, GetI(GetI(T_33, 0), 1), ((V)("io"))));
}
SetK(k_30, p_32, T_33);
}
}
return Object_assign(Lit(ref _sh[0], _ln[0], L_26, k_30, (true ? V.True : V.False)), (more_28 is var _t35 && Truthy(_t35) ? _t35 : NewObj(0).V));
return default;
}, 3, "", true);
once_11 = Fn((V _arrowThis45, int _argc36, V D_42, V tracks_43, V more_44, V _a41, V[] _rest37) => {
MC[] _mc50 = _mc;
IC[] _ic51 = _ic;
V k_46 = default;
k_46 = NewObj(0).V;
{
foreach (V _k47 in ForInKeys(tracks_43)) {
V p_48 = default;
p_48 = _k47;
V T_49 = default;
T_49 = InvokeC(GetK(tracks_43, p_48), "slice", ref _mc50[2]);
if (GtN(GetI(GetI(T_49, 0), 0), 0D)) {
InvokeC(T_49, "unshift", ref _mc50[3], Arr(((V)(0D)), (GetK(GetC(R_8, "REST", ref _ic51[9]), p_48) is var _t52 && Truthy(_t52) ? _t52 : ((V)(0D)))));
}
if (Lt(GetI(GetIdx(T_49, (ToNum(GetLen(T_49)) - 1D)), 0), D_42)) {
PushC(T_49, ref _mc50[4], Arr(D_42, (GetK(GetC(R_8, "REST", ref _ic51[10]), p_48) is var _t53 && Truthy(_t53) ? _t53 : ((V)(0D))), ((V)("io"))));
}
SetK(k_46, p_48, T_49);
}
}
return Object_assign(Lit(ref _sh[1], _ln[1], D_42, k_46), (more_44 is var _t54 && Truthy(_t54) ? _t54 : NewObj(0).V));
return default;
}, 3, "", true);
flat_12 = FnTup((V _arrowThis63, int _argc55, V L_61, V v_62, V _a59, V _a60, V[] _rest56) => {
return new Tup(Arr(((V)(0D)), v_62), Arr(L_61, v_62));
}, 2, "", true);
ST_13 = Lit(ref _sh[23], _ln[23], Call(loop_10, V.Undef, ((V)(900D)), Lit(ref _sh[2], _ln[2], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(180D)), ((V)(5.5)), ((V)("o"))), Arr(((V)(380D)), ((V)(0D)), ((V)("i"))), Arr(((V)(450D)), ((V)(0D))), Arr(((V)(630D)), ((V)(4D)), ((V)("o"))), Arr(((V)(830D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(120D)), ((V)((-0.08))), ((V)("o"))), Arr(((V)(380D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(470D)), ((V)((-0.06))), ((V)("o"))), Arr(((V)(830D)), ((V)(0.1)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(85D))), Arr(((V)(450D)), ((V)(105D)), ((V)("s"))), Arr(((V)(900D)), ((V)(85D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(105D))), Arr(((V)(450D)), ((V)(85D)), ((V)("s"))), Arr(((V)(900D)), ((V)(105D)), ((V)("s")))), Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D)))), Call(flat_12, V.Undef, ((V)(900D)), ((V)((-6D)))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(3D))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.9))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(1D))), Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(450D)), ((V)(0.7)), ((V)("s"))), Arr(((V)(900D)), ((V)(0.55)), ((V)("s")))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(1.15))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.35))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.8))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.15))), Call(flat_12, V.Undef, ((V)(900D)), ((V)(0.12))), Arr(Arr(((V)(0D)), ((V)(8D))), Arr(((V)(450D)), ((V)(14D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(14D))), Arr(((V)(450D)), ((V)(8D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(26D))), Arr(((V)(225D)), ((V)((-26D))), ((V)("s"))), Arr(((V)(450D)), ((V)(26D)), ((V)("s"))), Arr(((V)(675D)), ((V)((-26D))), ((V)("s"))))), Lit(ref _sh[3], _ln[3], Arr(Arr(((V)(100D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(1D))), Arr(((V)(550D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D)))), Arr(Arr(((V)(0D)), ((V)(900D)), ((V)(300D)), ((V)("drop")), ((V)("mouth")), ((V)(1D)))))), Call(loop_10, V.Undef, ((V)(1300D)), Lit(ref _sh[4], _ln[4], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(260D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(560D)), ((V)(0D)), ((V)("i"))), Arr(((V)(1300D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(200D)), ((V)((-0.04))), ((V)("o"))), Arr(((V)(560D)), ((V)(0.06)), ((V)("i"))), Arr(((V)(800D)), ((V)(0.03)), ((V)("io")))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(48D))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D)))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)((-3D)))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(1D))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.3))), Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(650D)), ((V)(0.6)), ((V)("s")))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.35))), Call(flat_12, V.Undef, ((V)(1300D)), ((V)(0.08))), Arr(Arr(((V)(0D)), ((V)(3D))), Arr(((V)(650D)), ((V)((-3D))), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(16D))), Arr(((V)(325D)), ((V)((-16D))), ((V)("s"))), Arr(((V)(650D)), ((V)(16D)), ((V)("s"))), Arr(((V)(975D)), ((V)((-16D))), ((V)("s"))))), Lit(ref _sh[5], _ln[5], Arr(Arr(((V)(700D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(1D)))))), Call(loop_10, V.Undef, ((V)(2400D)), Lit(ref _sh[6], _ln[6], Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.55))), Call(flat_12, V.Undef, ((V)(2400D)), ((V)(0.1))), Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(500D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(800D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.04)))), Arr(Arr(((V)(0D)), ((V)(2D))), Arr(((V)(1200D)), ((V)((-2D))), ((V)("s")))), Call(flat_12, V.Undef, ((V)(2400D)), ((V)(18D))), Call(flat_12, V.Undef, ((V)(2400D)), ((V)((-2D)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1200D)), ((V)(0.02)), ((V)("s")))))), Call(loop_10, V.Undef, ((V)(3000D)), Lit(ref _sh[7], _ln[7], Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(1500D)), ((V)(0.55)), ((V)("s")))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0D))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.7))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)(0.15))), Arr(Arr(((V)(0D)), ((V)(0.05))), Arr(((V)(700D)), ((V)(0.05))), Arr(((V)(1300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1900D)), ((V)(0.09)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.05)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-0.08)))), Arr(((V)(1300D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(1900D)), ((V)((-0.14))), ((V)("io"))), Arr(((V)(2400D)), ((V)((-0.08))), ((V)("io")))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D)))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-8D)))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D)))), Call(flat_12, V.Undef, ((V)(3000D)), ((V)((-6D)))), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(1500D)), ((V)((-0.8))), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)((-3D)))), Arr(((V)(1500D)), ((V)((-5D))), ((V)("s")))))), Call(loop_10, V.Undef, ((V)(2000D)), Lit(ref _sh[8], _ln[8], Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.85))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.35))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.55))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.12))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(0.18))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-0.05)))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)((-0.45))), ((V)("io"))), Arr(((V)(450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(650D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(850D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(40D))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)(9D))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-10D)))), Arr(Arr(((V)(0D)), ((V)(30D))), Arr(((V)(1000D)), ((V)(40D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)((-11D))), ((V)("s")))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-4D)))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D)))), Call(flat_12, V.Undef, ((V)(2000D)), ((V)((-12D)))))), Call(once_11, V.Undef, ((V)(2300D)), Lit(ref _sh[9], _ln[9], Arr(Arr(((V)(0D)), ((V)(0.45))), Arr(((V)(250D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(750D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(1900D)), ((V)(0.6))), Arr(((V)(2200D)), ((V)(1D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(1000D)), ((V)(0.4))), Arr(((V)(1250D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.02))), Arr(((V)(1150D)), ((V)(0.02))), Arr(((V)(1250D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-0.05)))), Arr(((V)(1250D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(30D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(30D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1850D)), ((V)((-6D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1550D)), ((V)(8D)), ((V)("o"))), Arr(((V)(1850D)), ((V)(8D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1300D)), ((V)(0D))), Arr(((V)(1600D)), ((V)(5D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.25)), ((V)("io"))))), Lit(ref _sh[10], _ln[10], ((V)(420D)))), Call(once_11, V.Undef, ((V)(3100D)), Lit(ref _sh[11], _ln[11], Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(400D)), ((V)(0.55)), ((V)("io"))), Arr(((V)(600D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(800D)), ((V)(0.5)), ((V)("io"))), Arr(((V)(950D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(900D)), ((V)(0.8))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.9))), Arr(((V)(2600D)), ((V)(0.8))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.25))), Arr(((V)(1100D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0.35))), Arr(((V)(3000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(950D)), ((V)(0.04))), Arr(((V)(1050D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1200D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(950D)), ((V)(0D))), Arr(((V)(1050D)), ((V)(0.9)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1250D)), ((V)(0D))), Arr(((V)(1300D)), ((V)(0.8))), Arr(((V)(1350D)), ((V)((-0.8)))), Arr(((V)(1400D)), ((V)(0.8))), Arr(((V)(1450D)), ((V)((-0.8)))), Arr(((V)(1500D)), ((V)(0.7))), Arr(((V)(1550D)), ((V)((-0.6)))), Arr(((V)(1600D)), ((V)(0.4))), Arr(((V)(1650D)), ((V)(0D)))), Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-10D)))), Arr(((V)(1100D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1700D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.55)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.5))), Arr(((V)(2700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1650D)), ((V)(0D))), Arr(((V)(1800D)), ((V)(0.2)), ((V)("o"))), Arr(((V)(2500D)), ((V)(0.2))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(50D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(50D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)(12D)), ((V)("o"))), Arr(((V)(2500D)), ((V)(12D))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(1700D)), ((V)(0D))), Arr(((V)(1900D)), ((V)((-14D))), ((V)("o"))), Arr(((V)(2050D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2200D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2350D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(2500D)), ((V)((-14D))), ((V)("io"))), Arr(((V)(2800D)), ((V)(0D)), ((V)("io"))))), Lit(ref _sh[12], _ln[12], ((V)(420D)), Arr(Arr(((V)(1150D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D))), Arr(((V)(1900D)), ((V)("emit")), ((V)("stink")), ((V)("head")), ((V)(1D)))))), Call(once_11, V.Undef, ((V)(2100D)), Lit(ref _sh[13], _ln[13], Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(300D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1650D)), ((V)(1D))), Arr(((V)(2050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2050D)), ((V)(0.2)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(430D)), ((V)(5D)), ((V)("o"))), Arr(((V)(650D)), ((V)(0D)), ((V)("i"))), Arr(((V)(880D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("i")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.07)), ((V)("io"))), Arr(((V)(430D)), ((V)((-0.06))), ((V)("o"))), Arr(((V)(650D)), ((V)(0.1)), ((V)("i"))), Arr(((V)(770D)), ((V)((-0.04))), ((V)("o"))), Arr(((V)(1080D)), ((V)(0.06)), ((V)("i"))), Arr(((V)(1320D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(70D)), ((V)("o"))), Arr(((V)(1350D)), ((V)(70D))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(70D)), ((V)("o"))), Arr(((V)(1350D)), ((V)(70D))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1350D)), ((V)((-4D)))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1350D)), ((V)((-4D)))), Arr(((V)(1750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(20D)), ((V)("io"))), Arr(((V)(500D)), ((V)((-20D))), ((V)("io"))), Arr(((V)(750D)), ((V)(20D)), ((V)("io"))), Arr(((V)(1000D)), ((V)((-20D))), ((V)("io"))), Arr(((V)(1250D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1500D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))), Lit(ref _sh[14], _ln[14], ((V)(420D)), Arr(Arr(((V)(350D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D))), Arr(((V)(950D)), ((V)("emit")), ((V)("heart")), ((V)("head")), ((V)(2D)))))), Call(once_11, V.Undef, ((V)(1500D)), Lit(ref _sh[15], _ln[15], Arr(Arr(((V)(0D)), ((V)(0.6))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1150D)), ((V)(0.9))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(300D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.7))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0.4)), ((V)("o"))), Arr(((V)(600D)), ((V)(0.35))), Arr(((V)(760D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0.15)), ((V)("o"))), Arr(((V)(600D)), ((V)(0.12))), Arr(((V)(760D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1350D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.03))), Arr(((V)(400D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(800D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(400D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(1150D)), ((V)(0.3))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io"))))), Lit(ref _sh[16], _ln[16], ((V)(420D)))), Call(once_11, V.Undef, ((V)(1900D)), Lit(ref _sh[17], _ln[17], Arr(Arr(((V)(0D)), ((V)(0.15))), Arr(((V)(450D)), ((V)(0.85)), ((V)("io"))), Arr(((V)(1250D)), ((V)(0.85))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.3))), Arr(((V)(400D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1500D)), ((V)(0.9))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1850D)), ((V)(0.3)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.04))), Arr(((V)(450D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(1350D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(6D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(6D))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(6D)), ((V)("io"))), Arr(((V)(1500D)), ((V)(6D))), Arr(((V)(1850D)), ((V)(0D)), ((V)("io"))))), Lit(ref _sh[18], _ln[18], ((V)(420D)), Arr(Arr(((V)(600D)), ((V)("emit")), ((V)("spark")), ((V)("head")), ((V)(2D)))))), Call(once_11, V.Undef, ((V)(1500D)), Lit(ref _sh[19], _ln[19], Arr(Arr(((V)(0D)), ((V)(0.1))), Arr(((V)(140D)), ((V)(0.75)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.75))), Arr(((V)(680D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.9))), Arr(((V)(140D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.5))), Arr(((V)(680D)), ((V)(1D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(10D)), ((V)("o"))), Arr(((V)(460D)), ((V)(10D))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(10D)), ((V)("o"))), Arr(((V)(460D)), ((V)(10D))), Arr(((V)(700D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(140D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(460D)), ((V)(0.06))), Arr(((V)(700D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(600D)), ((V)(0D))), Arr(((V)(850D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1250D)), ((V)(0.9))), Arr(((V)(1480D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(600D)), ((V)(0D))), Arr(((V)(850D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1250D)), ((V)(1D))), Arr(((V)(1480D)), ((V)(0.3)), ((V)("io"))))), Lit(ref _sh[20], _ln[20], ((V)(420D)))), Call(once_11, V.Undef, ((V)(1100D)), Lit(ref _sh[21], _ln[21], Arr(Arr(((V)(0D)), ((V)(0.05))), Arr(((V)(450D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(950D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.55))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0.4))), Arr(((V)(350D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)((-8D)))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))), Lit(ref _sh[22], _ln[22], ((V)(420D)))));
InvokeC(R_8, "add", ref _mc64[5], ST_13);
DRAMA_14 = Lit(ref _sh[24], _ln[24], ((V)("feed_hot")), ((V)("feed_tart")));
EASE_15 = 380D;
own_16 = Fn((V _arrowThis72, int _argc65, V I_71, V _a68, V _a69, V _a70, V[] _rest66) => {
IC[] _ic73 = _ic;
return ((GetC(I_71, "key", ref _ic73[11]) is var _t74 && !Truthy(_t74) ? _t74 : GetK(GetC(R_8, "STATES", ref _ic73[12]), ((V)(JsStrBuf.Begin().V(GetC(GetC(I_71, "cur", ref _ic73[13]), "name", ref _ic73[14])).S("@").V(GetC(I_71, "key", ref _ic73[15])).End())))) is var _t75 && Truthy(_t75) ? _t75 : GetK(GetC(R_8, "STATES", ref _ic73[16]), GetC(GetC(I_71, "cur", ref _ic73[17]), "name", ref _ic73[18])));
}, 1, "", true);
cut_17 = Fn((V _arrowThis86, int _argc76, V I_82, V moves_83, V name_84, V t0_85, V[] _rest77) => {
IC[] _ic115 = _ic;
return Call(GV("setTimeout", ref _ic115[49]), V.Undef, Fn((V _self102, int _argc103, V _a105, V _a106, V _a107, V _a108, V[] _rest104) => {
MC[] _mc112 = _mc;
IC[] _ic109 = _ic;
if (_self102.IsNullish) _self102 = GlobalV;
if ((!SEq(GetC(GetC(I_82, "cur", ref _ic109[34]), "name", ref _ic109[35]), name_84) || !SEq(GetC(GetC(I_82, "cur", ref _ic109[36]), "t0", ref _ic109[37]), t0_85))) {
return default;
}
{
foreach (V _k110 in ForInKeys(GetC(I_82, "ext", ref _ic109[38]))) {
V k_96 = default;
k_96 = _k110;
SetK(GetC(I_82, "ext", ref _ic109[39]), k_96, ((V)(0D)));
}
}
{
double i_97 = 0;
i_97 = (ToNum(GetLen(moves_83)) - 1D);
while (true) {
if (!((i_97 >= 0D))) break;
InvokeC(GetC(I_82, "queue", ref _ic109[40]), "unshift", ref _mc112[8], GetIdx(moves_83, i_97));
i_97--;
}
}
if (Truthy(((!(Truthy(GetC(I_82, "prev", ref _ic109[41]))) ? V.True : V.False) is var _t113 && !Truthy(_t113) ? _t113 : GetC(I_82, "lastP", ref _ic109[42])))) {
SetC(I_82, "prev", Lit(ref _sh[26], _ln[26], GetC(I_82, "lastP", ref _ic109[43])), ref _ic109[44]);
}
SetC(GetC(I_82, "cur", ref _ic109[47]), "t0", ((V)(((ToNum(InvokeC(GV("performance", ref _ic109[45]), "now", ref _mc112[9])) - ToNum((GetC(Call(own_16, V.Undef, I_82), "dur", ref _ic109[46]) is var _t114 && Truthy(_t114) ? _t114 : ((V)(0D))))) - 1D))), ref _ic109[48]);
return default;
}, 0, "", false), ((V)(0D)));
}, 4, "", true);
{
foreach (V _k116 in new JsIter(FOODS_9)) {
V f_117 = default;
f_117 = _k116;
V st_118 = default;
V on_119 = default;
V was_120 = default;
V drama_121 = default;
st_118 = GetK(GetC(R_8, "STATES", ref _ic18[50]), ((V)(JsStrBuf.Begin().S("eat_").V(f_117).End())));
if (!(Truthy(st_118))) {
continue;
}
on_119 = (GetC(st_118, "on", ref _ic18[51]) is var _t122 && Truthy(_t122) ? _t122 : SetC(st_118, "on", NewObj(0).V, ref _ic18[52]));
was_120 = GetC(on_119, "done", ref _ic18[53]);
drama_121 = GetK(DRAMA_14, GetC(GetK(GetC(GetC(R_8, "EATLIB", ref _ic18[54]), "FOODS", ref _ic18[55]), f_117), "react", ref _ic18[56]));
SetC(on_119, "done", Fn((V _self123, int _argc124, V I_130, V e_131, V now_132, V _a129, V[] _rest125) => {
IC[] _ic139 = _ic;
V lv_133 = default;
V likes_134 = default;
V after_135 = default;
V name_136 = default;
V t0_137 = default;
double left_138 = 0;
if (_self123.IsNullish) _self123 = GlobalV;
if (Truthy(was_120)) {
Call(was_120, V.Undef, I_130, e_131, now_132);
}
lv_133 = (GetC(I_130, "ext", ref _ic139[57]) is var _t140 && !Truthy(_t140) ? _t140 : GetC(GetC(I_130, "ext", ref _ic139[58]), "feedAfter", ref _ic139[59]));
if (!(Truthy(lv_133))) {
return default;
}
likes_134 = (GeN(lv_133, 3D) ? V.True : V.False);
after_135 = ((V)((GeN(lv_133, 5D) ? "feed_joy" : (Truthy(likes_134) ? "feed_content" : (SEqN(lv_133, 2D) ? "feed_meh" : "feed_yuck")))));
name_136 = GetC(GetC(I_130, "cur", ref _ic139[60]), "name", ref _ic139[61]);
t0_137 = GetC(GetC(I_130, "cur", ref _ic139[62]), "t0", ref _ic139[63]);
SetC(GetC(I_130, "ext", ref _ic139[64]), "feedAfter", ((V)(0D)), ref _ic139[65]);
if (Truthy((drama_121 is var _t141 && !Truthy(_t141) ? _t141 : likes_134))) {
Call(cut_17, V.Undef, I_130, (GeN(lv_133, 5D) ? Arr(drama_121, ((V)("feed_joy"))) : Arr(drama_121)), name_136, t0_137);
return default;
}
if ((!(Truthy(drama_121)) && !(Truthy(likes_134)))) {
Call(cut_17, V.Undef, I_130, Arr(after_135), name_136, t0_137);
return default;
}
left_138 = ((ToNum((GetC(Call(own_16, V.Undef, I_130), "dur", ref _ic139[66]) is var _t142 && Truthy(_t142) ? _t142 : ((V)(0D)))) - (ToNum(now_132) - ToNum(t0_137))) - EASE_15);
Call(GV("setTimeout", ref _ic139[67]), V.Undef, Fn((V _self150, int _argc151, V _a153, V _a154, V _a155, V _a156, V[] _rest152) => {
if (_self150.IsNullish) _self150 = GlobalV;
Call(cut_17, V.Undef, I_130, Arr((Truthy(drama_121) ? ((V)("feed_settle")) : after_135)), name_136, t0_137);
return default;
}, 0, "", false), ((V)(Max(0D, left_138))));
return default;
}, 3, "", false), ref _ic18[68]);
}
}
SetC(R_8, "FEED", Lit(ref _sh[27], _ln[27], FOODS_9, Object_keys(ST_13)), ref _ic18[69]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
