// whip-spin.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_whip_spin_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(66);
_mc = NewMC(37);
_sh = new Shape[7];
_ln = new string[][] {
new string[] { "spin" },
new string[] { "t0", "t1", "net" },
new string[] { "k" },
new string[] { "arm", "hx", "hy", "hz", "foot" },
new string[] { "arm", "hx", "hy", "hz", "foot" },
new string[] { "lift", "pitch", "bend", "twist", "ly", "winkL", "winkR", "wide", "frown", "tongue", "puff", "sit", "split", "ume", "flop" },
new string[] { "x" }
};
Call(Named(boot_297 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc367 = _mc;
IC[] _ic296 = _ic;
V R_8 = default;
V STATES_9 = default;
V REST_10 = default;
V kv_11 = default;
V PLAN_12 = default;
V rv_13 = default;
V S_14 = default;
V hand_15 = default;
V o_16 = default;
V TL_17 = default;
V whip_18 = default;
V NEUTRAL_19 = default;
V HOLD_20 = default;
V windows_21 = default;
V dirsFor_22 = default;
V splice_23 = default;
V convert_24 = default;
if (_self1.IsNullish) _self1 = GlobalV;
TL_17 = Fn((V _self25, int _argc26, V _a28, V _a29, V _a30, V _a31, V[] _rest27) => {
V k_32 = default;
V t_33 = default;
V q_34 = default;
if (_self25.IsNullish) _self25 = GlobalV;
k_32 = NewObj(0).V;
t_33 = ((V)(0D));
q_34 = NewObj(3).Getter("t", Fn((V _self35, int _argc36, V _a38, V _a39, V _a40, V _a41, V[] _rest37) => {
if (_self35.IsNullish) _self35 = GlobalV;
return t_33;
return default;
}, 0, "t", false)).Put("k", k_32).Put("to", Fn((V _self42, int _argc43, V dt_49, V v_50, V ez_51, V _a48, V[] _rest44) => {
MC[] _mc56 = _mc;
if (_self42.IsNullish) _self42 = GlobalV;
{
foreach (V _k52 in ForInKeys(v_50)) {
V p_53 = default;
p_53 = _k52;
V L_54 = default;
L_54 = (GetK(k_32, p_53) is var _t55 && Truthy(_t55) ? _t55 : SetK(k_32, p_53, Arr(Arr(((V)(0D)), Call(rv_13, V.Undef, p_53)))));
if (Lt(GetI(GetIdx(L_54, (ToNum(GetLen(L_54)) - 1D)), 0), t_33)) {
PushC(L_54, ref _mc56[0], Arr(t_33, GetI(GetIdx(L_54, (ToNum(GetLen(L_54)) - 1D)), 1), ((V)("l"))));
}
}
}
t_33 = Add(t_33, dt_49);
{
foreach (V _k57 in ForInKeys(v_50)) {
V p_58 = default;
p_58 = _k57;
PushC(GetK(k_32, p_58), ref _mc56[1], Arr(t_33, GetK(v_50, p_58), (ez_51 is var _t59 && Truthy(_t59) ? _t59 : ((V)("io")))));
}
}
return q_34;
return default;
}, 3, "to", false)).V;
return q_34;
return default;
}, 0, "TL", false);
whip_18 = Fn((V _self60, int _argc61, V t_67, V d_68, V _a65, V _a66, V[] _rest62) => {
MC[] _mc74 = _mc;
IC[] _ic73 = _ic;
double ld_69 = 0;
V A_70 = default;
V B_71 = default;
V FT_72 = default;
if (_self60.IsNullish) _self60 = GlobalV;
ld_69 = (GtN(d_68, 0D) ? 1D : (-1D));
A_70 = GetC(Call(S_14, V.Undef, ((V)(ld_69))), "arm", ref _ic73[0]);
B_71 = GetC(Call(S_14, V.Undef, ((V)((-ld_69)))), "arm", ref _ic73[1]);
FT_72 = GetC(Call(S_14, V.Undef, ((V)(ld_69))), "foot", ref _ic73[2]);
InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(InvokeC(t_67, "to", ref _mc74[2], ((V)(75D)), NewObj(9).Put("lx", ((V)((0.9 * ToNum(d_68))))).Put("htilt", ((V)((3D * ToNum(d_68))))).Put("sq", ((V)((-0.03)))).PutK(A_70, ((V)(6D))).PutK(B_71, ((V)(6D))).Put("earL", ((V)((-3D)))).Put("earR", ((V)((-3D)))).Put("hap", ((V)(0.2))).Put("open", ((V)(0D))).V, ((V)("io"))), "to", ref _mc74[3], ((V)(155D)), Call(o_16, V.Undef, NewObj(15).Put("sq", ((V)(0.14))).Put("spin", ((V)(((-32D) * ToNum(d_68))))).Put("turn", ((V)(((-0.12) * ToNum(d_68))))).Put("hyaw", ((V)((0.55 * ToNum(d_68))))).Put("tilt", ((V)(((-3D) * ToNum(d_68))))).Put("lean", ((V)(((-1D) * ToNum(d_68))))).Put("htilt", ((V)((7D * ToNum(d_68))))).Put("lx", d_68).PutK(B_71, ((V)(70D))).PutK(A_70, ((V)((-6D)))).Put("close", ((V)(0.2))).Put("earL", ((V)(10D))).Put("earR", ((V)(10D))).Put("wag", ((V)((14D * ToNum(d_68))))).Put("hap", ((V)(0.35))).V, Call(hand_15, V.Undef, ((V)(ld_69)), ((V)(7D)), ((V)((-2D))), ((V)(5D)))), ((V)("o"))), "to", ref _mc74[4], ((V)(100D)), NewObj(4).Put("sq", ((V)(0.16))).Put("spin", ((V)(((-36D) * ToNum(d_68))))).Put("htilt", ((V)((8D * ToNum(d_68))))).PutK(B_71, ((V)(76D))).V, ((V)("io"))), "to", ref _mc74[5], ((V)(50D)), Call(o_16, V.Undef, NewObj(15).Put("spin", ((V)((40D * ToNum(d_68))))).Put("sblur", ((V)(0.5))).Put("sq", ((V)((-0.1)))).Put("turn", ((V)(0D))).Put("hyaw", ((V)((0.35 * ToNum(d_68))))).Put("tilt", ((V)((4D * ToNum(d_68))))).Put("lean", ((V)((0.6 * ToNum(d_68))))).Put("htilt", ((V)((10D * ToNum(d_68))))).Put("lx", ((V)((0.6 * ToNum(d_68))))).PutK(B_71, ((V)(125D))).PutK(A_70, ((V)(30D))).Put("close", ((V)(0D))).Put("earL", ((V)((-8D)))).Put("earR", ((V)((-8D)))).PutK(FT_72, ((V)(8D))).V, Call(hand_15, V.Undef, ((V)(ld_69)), ((V)(0D)), ((V)(2D)), ((V)(3D))), Call(hand_15, V.Undef, ((V)((-ld_69))), ((V)(0D)), ((V)((-4D))), ((V)(3D)))), ((V)("l"))), "to", ref _mc74[6], ((V)(180D)), NewObj(7).Put("spin", ((V)((378D * ToNum(d_68))))).Put("sq", ((V)((-0.12)))).PutK(B_71, ((V)(128D))).PutK(A_70, ((V)(32D))).Put("earL", ((V)((-12D)))).Put("earR", ((V)((-12D)))).PutK(FT_72, ((V)(9D))).V, ((V)("l"))), "to", ref _mc74[7], ((V)(200D)), Call(o_16, V.Undef, NewObj(17).Put("spin", ((V)((360D * ToNum(d_68))))).Put("sblur", ((V)(0D))).Put("sq", ((V)(0.12))).PutK(FT_72, ((V)(0D))).Put("hyaw", ((V)(((-0.12) * ToNum(d_68))))).Put("tilt", ((V)(((-2D) * ToNum(d_68))))).Put("lean", ((V)(0D))).Put("htilt", ((V)(((-3D) * ToNum(d_68))))).Put("lx", ((V)(0D))).PutK(A_70, ((V)(115D))).PutK(B_71, ((V)(40D))).Put("earL", ((V)(12D))).Put("earR", ((V)(12D))).Put("wag", ((V)(((-18D) * ToNum(d_68))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.3))).V, Call(hand_15, V.Undef, ((V)(ld_69)), ((V)(0D)), ((V)(0D)), ((V)(0D))), Call(hand_15, V.Undef, ((V)((-ld_69))), ((V)(0D)), ((V)(0D)), ((V)(0D)))), ((V)("o"))), "to", ref _mc74[8], ((V)(1D)), Lit(ref _sh[0], _ln[0], ((V)(0D))), ((V)("l")));
return t_67;
return default;
}, 2, "whip", false);
windows_21 = Fn((V _self75, int _argc76, V K_82, V _a79, V _a80, V _a81, V[] _rest77) => {
MC[] _mc93 = _mc;
IC[] _ic91 = _ic;
V W_83 = default;
V cur_84 = default;
if (_self75.IsNullish) _self75 = GlobalV;
if ((!(Truthy(K_82)) || LtN(GetLen(K_82), 2D))) {
return Arr();
}
W_83 = Arr();
cur_84 = V.Null;
{
double i_85 = 0;
i_85 = 1D;
while (true) {
if (!(Lt(((V)(i_85)), GetLen(K_82)))) break;
V a_87 = default;
V b_88 = default;
double dv_89 = 0;
double dt_90 = 0;
a_87 = GetIdx(K_82, (i_85 - 1D));
b_88 = GetIdx(K_82, i_85);
dv_89 = (ToNum(GetI(b_88, 1)) - ToNum(GetI(a_87, 1)));
dt_90 = (ToNum(GetI(b_88, 0)) - ToNum(GetI(a_87, 0)));
if (((dt_90 <= 2D) && (System.Math.Abs(dv_89) >= 90D))) {
goto _cont86;
}
if ((System.Math.Abs(dv_89) < 0.01)) {
if (Truthy((cur_84 is var _t92 && !Truthy(_t92) ? _t92 : (((ToNum(GetI(a_87, 0)) - ToNum(GetC(cur_84, "t1", ref _ic91[3]))) > 0D) ? V.True : V.False)))) {
PushC(W_83, ref _mc93[9], cur_84);
cur_84 = V.Null;
}
goto _cont86;
}
if (Truthy((cur_84 is var _t94 && !Truthy(_t94) ? _t94 : (((ToNum(GetI(a_87, 0)) - ToNum(GetC(cur_84, "t1", ref _ic91[4]))) <= 60D) ? V.True : V.False)))) {
SetC(cur_84, "t1", GetI(b_88, 0), ref _ic91[5]);
OpSetC(cur_84, "net", 0, ((V)(dv_89)), ref _ic91[6]);
} else {
if (Truthy(cur_84)) {
PushC(W_83, ref _mc93[10], cur_84);
}
cur_84 = Lit(ref _sh[1], _ln[1], GetI(a_87, 0), GetI(b_88, 0), ((V)(dv_89)));
}
_cont86: ;
i_85++;
}
}
if (Truthy(cur_84)) {
PushC(W_83, ref _mc93[11], cur_84);
}
return InvokeC(W_83, "filter", ref _mc93[12], Fn((V _arrowThis102, int _argc95, V w_101, V _a98, V _a99, V _a100, V[] _rest96) => {
IC[] _ic103 = _ic;
return (((System.Math.Abs(ToNum(GetC(w_101, "net", ref _ic103[7]))) >= 300D) && ((ToNum(GetC(w_101, "t1", ref _ic103[8])) - ToNum(GetC(w_101, "t0", ref _ic103[9]))) <= 3000D)) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "windows", false);
dirsFor_22 = FnTup((V _self104, int _argc105, V mode_111, V i_112, V _a109, V _a110, V[] _rest106) => {
if (_self104.IsNullish) _self104 = GlobalV;
if (SEqN(mode_111, 2D)) {
return (SEqN(i_112, 0D) ? new Tup(((V)(1D)), ((V)((-1D)))) : new Tup(((V)((NumTruthy((ToNum(i_112) % 2D)) ? (-1D) : 1D)))));
}
return new Tup(((V)((LtN(mode_111, 0D) ? (-1D) : 1D))));
return default;
}, 2, "dirsFor", false);
splice_23 = Fn((V _self113, int _argc114, V st_120, V w_121, V dirs_122, V _a119, V[] _rest115) => {
MC[] _mc159 = _mc;
IC[] _ic139 = _ic;
V t0_123 = default;
V t1_124 = default;
V L_125 = default;
V sv_126 = default;
V tl_127 = default;
V Wc_128 = default;
V Wk_129 = default;
V Wt_130 = default;
double dl_131 = 0;
V M_132 = default;
V k_133 = default;
V chans_134 = default;
V @out_135 = default;
if (_self113.IsNullish) _self113 = GlobalV;
{ V _t136 = w_121;
if (_t136.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t136));
{ V _t137 = Get(_t136, "t0");
t0_123 = _t137; }
{ V _t138 = Get(_t136, "t1");
t1_124 = _t138; } }
L_125 = (GetC(st_120, "loop", ref _ic139[10]) is var _t140 && Truthy(_t140) ? _t140 : GetC(st_120, "dur", ref _ic139[11]));
sv_126 = Fn((V _arrowThis149, int _argc141, V c_147, V t_148, V _a145, V _a146, V[] _rest142) => {
IC[] _ic150 = _ic;
return (Truthy(GetK(GetC(st_120, "k", ref _ic150[13]), c_147)) ? Call(kv_11, V.Undef, GetK(GetC(st_120, "k", ref _ic150[12]), c_147), t_148) : Call(rv_13, V.Undef, c_147));
}, 2, "", true);
tl_127 = Call(TL_17, V.Undef);
InvokeC(dirs_122, "forEach", ref _mc159[13], Fn((V _arrowThis158, int _argc151, V d_157, V _a154, V _a155, V _a156, V[] _rest152) => {
return Call(whip_18, V.Undef, tl_127, d_157);
}, 1, "", true));
Wc_128 = GetC(tl_127, "t", ref _ic139[14]);
Wk_129 = GetC(tl_127, "k", ref _ic139[15]);
Wt_130 = Add(Wc_128, ((V)(300D)));
{
double dl_160 = 0;
dl_160 = (ToNum(Wt_130) - (ToNum(t1_124) - ToNum(t0_123)));
Wt_130 = Add(Wt_130, ((V)(((System.Math.Ceiling((dl_160 / 250D)) * 250D) - dl_160))));
}
dl_131 = (ToNum(Wt_130) - (ToNum(t1_124) - ToNum(t0_123)));
M_132 = Fn((V _arrowThis168, int _argc161, V t_167, V _a164, V _a165, V _a166, V[] _rest162) => {
return (Lt(t_167, t0_123) ? t_167 : (Le(t_167, t1_124) ? Add(t0_123, ((V)((((ToNum(t_167) - ToNum(t0_123)) * ToNum(Wt_130)) / Max(1D, (ToNum(t1_124) - ToNum(t0_123))))))) : Add(t_167, ((V)(dl_131)))));
}, 1, "", true);
k_133 = NewObj(0).V;
chans_134 = New(GV("Set", ref _ic139[18]), new ArrBuilder().Spread(Object_keys(GetC(st_120, "k", ref _ic139[16]))).Spread(Object_keys(Wk_129)).Spread(InvokeC(Object_keys(NEUTRAL_19), "filter", ref _mc159[14], Fn((V _arrowThis176, int _argc169, V c_175, V _a172, V _a173, V _a174, V[] _rest170) => {
IC[] _ic177 = _ic;
return GetK(GetC(st_120, "k", ref _ic177[17]), c_175);
}, 1, "", true))).V);
InvokeC(chans_134, "forEach", ref _mc159[30], Fn((V _arrowThis185, int _argc178, V c_184, V _a181, V _a182, V _a183, V[] _rest179) => {
MC[] _mc202 = _mc;
IC[] _ic187 = _ic;
V K_186 = default;
K_186 = GetK(GetC(st_120, "k", ref _ic187[19]), c_184);
if (Truthy(((GetK(Wk_129, c_184) is var _t188 && Truthy(_t188) ? _t188 : (!GetK(NEUTRAL_19, c_184).IsNullish ? V.True : V.False)) is var _t189 && Truthy(_t189) ? _t189 : GetK(HOLD_20, c_184)))) {
V v0_190 = default;
V v1_191 = default;
V N_192 = default;
v0_190 = Call(sv_126, V.Undef, c_184, t0_123);
v1_191 = Call(sv_126, V.Undef, c_184, t1_124);
N_192 = Arr();
if (Truthy(K_186)) {
InvokeC(K_186, "forEach", ref _mc202[17], Fn((V _arrowThis200, int _argc193, V q_199, V _a196, V _a197, V _a198, V[] _rest194) => {
MC[] _mc201 = _mc;
if (Lt(GetI(q_199, 0), t0_123)) {
PushC(N_192, ref _mc201[16], InvokeC(q_199, "slice", ref _mc201[15]));
}
return default;
}, 1, "", true));
} else {
PushC(N_192, ref _mc202[18], Arr(((V)(0D)), Call(rv_13, V.Undef, c_184)));
}
PushC(N_192, ref _mc202[19], Arr(t0_123, v0_190, ((V)("l"))));
if (Truthy(GetK(Wk_129, c_184))) {
V off_203 = default;
off_203 = (SEqS(c_184, "spin") ? v0_190 : ((V)(0D)));
InvokeC(GetK(Wk_129, c_184), "forEach", ref _mc202[21], Fn((V _arrowThis211, int _argc204, V q_210, V _a207, V _a208, V _a209, V[] _rest205) => {
MC[] _mc212 = _mc;
if (GtN(GetI(q_210, 0), 0D)) {
PushC(N_192, ref _mc212[20], Arr(Add(t0_123, GetI(q_210, 0)), Add(GetI(q_210, 1), off_203), GetI(q_210, 2)));
}
return default;
}, 1, "", true));
if (SEqS(c_184, "spin")) {
PushC(N_192, ref _mc202[22], Arr(Add(Add(t0_123, Wc_128), ((V)(1D))), Add(v0_190, ((V)((360D * Round(((ToNum(v1_191) - ToNum(v0_190)) / 360D)))))), ((V)("l"))));
}
} else {
if (!GetK(NEUTRAL_19, c_184).IsNullish) {
InvokeC(N_192, "push", ref _mc202[23], Arr(Add(t0_123, ((V)(230D))), GetK(NEUTRAL_19, c_184), ((V)("io"))), Arr(Add(t0_123, Wc_128), GetK(NEUTRAL_19, c_184), ((V)("l"))));
} else {
PushC(N_192, ref _mc202[24], Arr(Add(t0_123, Wc_128), v0_190, ((V)("l"))));
}
}
PushC(N_192, ref _mc202[25], Arr(Add(t0_123, Wt_130), v1_191, ((V)("io"))));
if (Truthy(K_186)) {
InvokeC(K_186, "forEach", ref _mc202[27], Fn((V _arrowThis220, int _argc213, V q_219, V _a216, V _a217, V _a218, V[] _rest214) => {
MC[] _mc221 = _mc;
if (Gt(GetI(q_219, 0), t1_124)) {
PushC(N_192, ref _mc221[26], Arr(Add(GetI(q_219, 0), ((V)(dl_131))), GetI(q_219, 1), GetI(q_219, 2)));
}
return default;
}, 1, "", true));
} else {
PushC(N_192, ref _mc202[28], Arr(Add(L_125, ((V)(dl_131))), Call(rv_13, V.Undef, c_184), ((V)("l"))));
}
SetK(k_133, c_184, N_192);
} else {
SetK(k_133, c_184, InvokeC(K_186, "map", ref _mc202[29], FnTup((V _arrowThis229, int _argc222, V q_228, V _a225, V _a226, V _a227, V[] _rest223) => {
return new Tup(Call(M_132, V.Undef, GetI(q_228, 0)), GetI(q_228, 1), GetI(q_228, 2));
}, 1, "", true)));
}
return default;
}, 1, "", true));
@out_135 = Object_assign(NewObj(0).V, st_120, Lit(ref _sh[2], _ln[2], k_133));
if (Truthy(GetC(st_120, "loop", ref _ic139[20]))) {
SetC(@out_135, "loop", Add(GetC(st_120, "loop", ref _ic139[21]), ((V)(dl_131))), ref _ic139[22]);
} else {
SetC(@out_135, "dur", Add(GetC(st_120, "dur", ref _ic139[23]), ((V)(dl_131))), ref _ic139[24]);
}
if (Truthy(GetC(st_120, "ev", ref _ic139[25]))) {
SetC(@out_135, "ev", InvokeC(GetC(st_120, "ev", ref _ic139[26]), "map", ref _mc159[32], Fn((V _arrowThis237, int _argc230, V e_236, V _a233, V _a234, V _a235, V[] _rest231) => {
MC[] _mc238 = _mc;
return new ArrBuilder().Add(Call(M_132, V.Undef, GetI(e_236, 0))).Spread(InvokeC(e_236, "slice", ref _mc238[31], ((V)(1D)))).V;
}, 1, "", true)), ref _ic139[27]);
}
if (Truthy(GetC(st_120, "emit", ref _ic139[28]))) {
SetC(@out_135, "emit", InvokeC(GetC(st_120, "emit", ref _ic139[29]), "map", ref _mc159[34], Fn((V _arrowThis246, int _argc239, V e_245, V _a242, V _a243, V _a244, V[] _rest240) => {
MC[] _mc247 = _mc;
return new ArrBuilder().Add(Call(M_132, V.Undef, GetI(e_245, 0))).Add((GeN(GetI(e_245, 1), 100000000D) ? GetI(e_245, 1) : Call(M_132, V.Undef, GetI(e_245, 1)))).Spread(InvokeC(e_245, "slice", ref _mc247[33], ((V)(2D)))).V;
}, 1, "", true)), ref _ic139[30]);
}
if (Truthy(GetC(st_120, "fx", ref _ic139[31]))) {
V f_248 = default;
V Mi_249 = default;
f_248 = GetC(st_120, "fx", ref _ic139[32]);
Mi_249 = Fn((V _arrowThis257, int _argc250, V t_256, V _a253, V _a254, V _a255, V[] _rest251) => {
return (Lt(t_256, t0_123) ? t_256 : (Le(t_256, Add(t0_123, Wt_130)) ? Add(t0_123, ((V)((((ToNum(t_256) - ToNum(t0_123)) * (ToNum(t1_124) - ToNum(t0_123))) / ToNum(Wt_130))))) : ((V)((ToNum(t_256) - dl_131)))));
}, 1, "", true);
SetC(@out_135, "fx", Fn((V _arrowThis266, int _argc258, V I_264, V tt_265, V _a262, V _a263, V[] _rest259) => {
return Call(f_248, V.Undef, I_264, Call(Mi_249, V.Undef, tt_265));
}, 2, "", true), ref _ic139[33]);
}
return @out_135;
return default;
}, 3, "splice", false);
convert_24 = Fn((V _self267, int _argc268, V st_274, V key_275, V _a272, V _a273, V[] _rest269) => {
MC[] _mc295 = _mc;
IC[] _ic279 = _ic;
V mode_276 = default;
V W_277 = default;
V @out_278 = default;
if (_self267.IsNullish) _self267 = GlobalV;
if (Truthy(((((!(Truthy(st_274)) ? V.True : V.False) is var _t280 && Truthy(_t280) ? _t280 : GetC(st_274, "__whip", ref _ic279[34])) is var _t281 && Truthy(_t281) ? _t281 : (!(Truthy(GetC(st_274, "k", ref _ic279[35]))) ? V.True : V.False)) is var _t283 && Truthy(_t283) ? _t283 : (!(Truthy((GetC(st_274, "loop", ref _ic279[36]) is var _t282 && Truthy(_t282) ? _t282 : GetC(st_274, "dur", ref _ic279[37])))) ? V.True : V.False)))) {
return st_274;
}
mode_276 = GetK(PLAN_12, key_275);
if (!(Truthy(mode_276))) {
return st_274;
}
W_277 = Call(windows_21, V.Undef, GetC(GetC(st_274, "k", ref _ic279[38]), "spin", ref _ic279[39]));
if (!(Truthy(GetLen(W_277)))) {
return st_274;
}
@out_278 = st_274;
{
double i_284 = 0;
i_284 = (ToNum(GetLen(W_277)) - 1D);
while (true) {
if (!((i_284 >= 0D))) break;
@out_278 = Call(splice_23, V.Undef, @out_278, GetIdx(W_277, i_284), Call(dirsFor_22, V.Undef, mode_276, ((V)(i_284))));
i_284--;
}
}
SetC(@out_278, "__whip", GetLen(W_277), ref _ic279[40]);
SetC(@out_278, "whip", ((V)(1D)), ref _ic279[41]);
SetC(@out_278, "whipDirs", InvokeC(W_277, "map", ref _mc295[35], FnTup((V _arrowThis294, int _argc286, V __292, V i_293, V _a290, V _a291, V[] _rest287) => {
return CallT(dirsFor_22, V.Undef, mode_276, i_293);
}, 2, "", true)), ref _ic279[42]);
return @out_278;
return default;
}, 2, "convert", false);
R_8 = GetC(GV("window", ref _ic296[43]), "RiveRig", ref _ic296[44]);
if (((((!(Truthy(R_8)) || !(Truthy(GetC(R_8, "STATES", ref _ic296[45])))) || !(Truthy(GetC(GetC(R_8, "STATES", ref _ic296[46]), "dance", ref _ic296[47])))) || !(Truthy(GetC(R_8, "REST", ref _ic296[48])))) || !(Truthy(GetC(R_8, "kv", ref _ic296[49]))))) {
Call(GV("setTimeout", ref _ic296[50]), V.Undef, boot_297.v, ((V)(25D)));
return default;
}
if (Truthy(GetC(R_8, "whipV", ref _ic296[51]))) {
return default;
}
SetC(R_8, "whipV", ((V)(1D)), ref _ic296[52]);
STATES_9 = GetC(R_8, "STATES", ref _ic296[53]);
REST_10 = GetC(R_8, "REST", ref _ic296[54]);
kv_11 = GetC(R_8, "kv", ref _ic296[55]);
PLAN_12 = NewObj(45).Put("bean", ((V)(1D))).Put("clover", ((V)((-1D)))).Put("duchess", ((V)(2D))).Put("mimi", ((V)(2D))).Put("mittens", ((V)(1D))).Put("nibbles", ((V)(1D))).Put("pico", ((V)(2D))).Put("poppy", ((V)(2D))).Put("puddles", ((V)(1D))).Put("quill", ((V)((-1D)))).Put("ribbit", ((V)(2D))).Put("tilly", ((V)((-1D)))).Put("waffles", ((V)((-1D)))).Put("zippy", ((V)(2D))).Put("boba", ((V)(1D))).Put("bunbun", ((V)(2D))).Put("chefbun", ((V)(2D))).Put("choco", ((V)(1D))).Put("churro", ((V)(2D))).Put("corny", ((V)(1D))).Put("dunkie", ((V)(1D))).Put("flossie", ((V)((-1D)))).Put("frankie", ((V)(2D))).Put("khinki", ((V)((-1D)))).Put("maki", ((V)(2D))).Put("mallow", ((V)((-1D)))).Put("noodle", ((V)(1D))).Put("nori", ((V)((-1D)))).Put("peppi", ((V)(2D))).Put("scoop", ((V)(2D))).Put("toco", ((V)((-1D)))).Put("appy", ((V)(2D))).Put("avo", ((V)(2D))).Put("berri", ((V)(2D))).Put("bing", ((V)(2D))).Put("clemmy", ((V)(1D))).Put("grana", ((V)(2D))).Put("lemmy", ((V)(1D))).Put("mangie", ((V)((-1D)))).Put("nana", ((V)((-1D)))).Put("perry", ((V)(1D))).Put("pitaya", ((V)(1D))).Put("plummy", ((V)(2D))).Put("razzy", ((V)((-1D)))).Put("tutti", ((V)((-1D)))).V;
SetC(R_8, "WHIP_PLAN", PLAN_12, ref _ic296[56]);
rv_13 = Fn((V _arrowThis305, int _argc298, V c_304, V _a301, V _a302, V _a303, V[] _rest299) => {
return (!GetK(REST_10, c_304).IsNullish ? GetK(REST_10, c_304) : ((V)(0D)));
}, 1, "", true);
S_14 = Fn((V _arrowThis313, int _argc306, V s_312, V _a309, V _a310, V _a311, V[] _rest307) => {
return (LtN(s_312, 0D) ? Lit(ref _sh[3], _ln[3], ((V)("armL")), ((V)("hLx")), ((V)("hLy")), ((V)("hLz")), ((V)("footL"))) : Lit(ref _sh[4], _ln[4], ((V)("armR")), ((V)("hRx")), ((V)("hRy")), ((V)("hRz")), ((V)("footR"))));
}, 1, "", true);
hand_15 = Fn((V _arrowThis324, int _argc314, V s_320, V inX_321, V y_322, V z_323, V[] _rest315) => {
IC[] _ic326 = _ic;
V k_325 = default;
k_325 = Call(S_14, V.Undef, s_320);
return NewObj(3).PutK(GetC(k_325, "hx", ref _ic326[57]), (LtN(s_320, 0D) ? inX_321 : ((V)((-ToNum(inX_321)))))).PutK(GetC(k_325, "hy", ref _ic326[58]), y_322).PutK(GetC(k_325, "hz", ref _ic326[59]), z_323).V;
return default;
}, 4, "", true);
o_16 = Fn((V _arrowThis334, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic335 = _ic;
V a_333 = default;
a_333 = RestArgs(0, _argc327, _a329, _a330, _a331, _a332, _rest328);
return InvokeSpread(GV("Object", ref _ic335[60]), "assign", new ArrBuilder().Add(NewObj(0).V).Spread(a_333).V);
}, 1, "", true);
NEUTRAL_19 = Lit(ref _sh[5], _ln[5], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
HOLD_20 = Lit(ref _sh[6], _ln[6], ((V)(1D)));
SetC(R_8, "whipConvert", convert_24, ref _ic296[61]);
InvokeC(Object_keys(PLAN_12), "forEach", ref _mc367[36], Fn((V _arrowThis343, int _argc336, V key_342, V _a339, V _a340, V _a341, V[] _rest337) => {
IC[] _ic347 = _ic;
V nm_344 = default;
V val_345 = default;
V D_346 = default;
nm_344 = ((V)(JsStrBuf.Begin().S("dance@").V(key_342).End()));
val_345 = (Call(convert_24, V.Undef, (GetK(STATES_9, nm_344) is var _t348 && Truthy(_t348) ? _t348 : (SEqS(key_342, "mittens") ? GetC(STATES_9, "dance", ref _ic347[62]) : V.Null)), key_342) is var _t349 && Truthy(_t349) ? _t349 : V.Undef);
D_346 = NewObj(3).Put("configurable", (true ? V.True : V.False)).Put("get", Fn((V _self350, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
if (_self350.IsNullish) _self350 = GlobalV;
return val_345;
return default;
}, 0, "get", false)).Put("set", Fn((V _self357, int _argc358, V v_364, V _a361, V _a362, V _a363, V[] _rest359) => {
IC[] _ic365 = _ic;
if (_self357.IsNullish) _self357 = GlobalV;
val_345 = Call(convert_24, V.Undef, v_364, key_342);
if (Truthy(((!(Truthy(GetC(D_346, "enumerable", ref _ic365[63]))) ? V.True : V.False) is var _t366 && !Truthy(_t366) ? _t366 : val_345))) {
SetC(D_346, "enumerable", (true ? V.True : V.False), ref _ic365[64]);
Object_defineProperty(STATES_9, nm_344, D_346);
}
return default;
}, 1, "set", false)).V;
SetC(D_346, "enumerable", (!(!(Truthy(val_345))) ? V.True : V.False), ref _ic347[65]);
Object_defineProperty(STATES_9, nm_344, D_346);
return default;
}, 1, "", true));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
