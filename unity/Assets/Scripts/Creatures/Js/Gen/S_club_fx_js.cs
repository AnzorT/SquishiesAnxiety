// club-fx.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_club_fx_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(159);
_mc = NewMC(52);
_sh = new Shape[29];
_ln = new string[][] {
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform", "opacity", "offset" },
new string[] { "transform", "opacity" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "duration", "direction", "iterations", "easing" },
new string[] { "tint", "style" },
new string[] { "key", "getA", "cfg", "T", "acc", "bacc", "t0", "miss" },
new string[] { "rate", "size", "life", "op", "spd", "bank", "linger", "dim", "bub" },
new string[] { "rate", "size", "life", "op", "spd", "bank", "linger", "dim", "bub" },
new string[] { "rate", "size", "life", "op", "spd", "bank", "linger", "dim", "bub" },
new string[] { "rate", "size", "life", "op", "spd", "bank", "linger", "dim", "bub" },
new string[] { "rate", "size", "life", "op", "spd", "bank", "linger", "dim", "bub" },
new string[] { "duration", "easing", "fill" },
new string[] { "toggle", "start", "stop", "isOn", "stopAll", "TIER" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic286 = _ic;
V TIER_8 = default;
V ON_9 = default;
double CAP_10 = 0;
V R_11 = default;
V pick_12 = default;
V hexA_13 = default;
V tr_14 = default;
V mk_15 = default;
V busy_16 = default;
V run_17 = default;
V puff_18 = default;
V bubble_19 = default;
V CONF_20 = default;
V confetti_21 = default;
V layers_22 = default;
V fadeOut_23 = default;
V start_24 = default;
V stop_25 = default;
V toggle_26 = default;
if (_self1.IsNullish) _self1 = GlobalV;
puff_18 = Fn((V _self27, int _argc28, V job_34, V A_35, V _a32, V _a33, V[] _rest29) => {
MC[] _mc56 = _mc;
IC[] _ic54 = _ic;
V t_36 = default;
V s_37 = default;
V st_38 = default;
V q_39 = default;
double sz_40 = 0;
double life_41 = 0;
V col_42 = default;
double op_43 = 0;
double h_44 = 0;
V el_45 = default;
double x0_46 = 0;
double y0_47 = 0;
V d_48 = default;
double px_49 = 0;
V py_50 = default;
double sp_51 = 0;
V k_52 = default;
V ease_53 = default;
if (_self27.IsNullish) _self27 = GlobalV;
t_36 = GetC(job_34, "T", ref _ic54[0]);
s_37 = GetC(A_35, "s", ref _ic54[1]);
st_38 = (GetC(GetC(job_34, "cfg", ref _ic54[2]), "style", ref _ic54[3]) is var _t55 && Truthy(_t55) ? _t55 : ((V)("jet")));
q_39 = Call(pick_12, V.Undef, GetC(A_35, "pts", ref _ic54[4]));
sz_40 = (ToNum(Call(R_11, V.Undef, GetI(GetC(t_36, "size", ref _ic54[5]), 0), GetI(GetC(t_36, "size", ref _ic54[6]), 1))) * ToNum(s_37));
life_41 = ((ToNum(GetC(t_36, "life", ref _ic54[7])) * ToNum(Call(R_11, V.Undef, ((V)(0.8)), ((V)(1.15))))) * 1000D);
col_42 = Call(pick_12, V.Undef, GetC(GetC(job_34, "cfg", ref _ic54[8]), "tint", ref _ic54[9]));
op_43 = (ToNum(GetC(t_36, "op", ref _ic54[10])) * ToNum(Call(R_11, V.Undef, ((V)(0.7)), ((V)(1D)))));
h_44 = (sz_40 / 2D);
el_45 = Call(mk_15, V.Undef, GetC(A_35, "el", ref _ic54[11]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(sz_40)), "toFixed", ref _mc56[0], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(sz_40)), "toFixed", ref _mc56[1], ((V)(0D)))).S("px;border-radius:50%;background:radial-gradient(closest-side,").V(Call(hexA_13, V.Undef, col_42, ((V)(op_43)))).S(" 0%,").V(Call(hexA_13, V.Undef, col_42, ((V)((op_43 * 0.6))))).S(" 42%,").V(Call(hexA_13, V.Undef, col_42, ((V)((op_43 * 0.18))))).S(" 72%,").V(Call(hexA_13, V.Undef, col_42, ((V)(0D)))).S(" 100%);").End())));
x0_46 = (ToNum(GetC(q_39, "x", ref _ic54[12])) - h_44);
y0_47 = (ToNum(GetC(q_39, "y", ref _ic54[13])) - h_44);
d_48 = GetC(A_35, "dir", ref _ic54[14]);
px_49 = (-ToNum(GetI(d_48, 1)));
py_50 = GetI(d_48, 0);
sp_51 = ((ToNum(GetC(t_36, "spd", ref _ic54[15])) * ToNum(s_37)) * ToNum(GetC(t_36, "life", ref _ic54[16])));
k_52 = V.Undef;
ease_53 = V.Undef;
if (SEqS(st_38, "jet")) {
V a_57 = default;
double L_58 = 0;
a_57 = Call(R_11, V.Undef, ((V)((-0.4))), ((V)(0.4)));
L_58 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.45)), ((V)(0.75)))));
k_52 = Arr(Lit(ref _sh[0], _ln[0], Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.22))), ((V)(0D))), Lit(ref _sh[1], _ln[1], Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetI(d_48, 0)) * L_58) * 0.5)) + (((px_49 * ToNum(a_57)) * L_58) * 0.25)))), ((V)(((y0_47 + ((ToNum(GetI(d_48, 1)) * L_58) * 0.5)) + (((ToNum(py_50) * ToNum(a_57)) * L_58) * 0.25)))), ((V)(0.9))), ((V)(1D)), ((V)(0.16))), Lit(ref _sh[2], _ln[2], Call(tr_14, V.Undef, ((V)(((x0_46 + (ToNum(GetI(d_48, 0)) * L_58)) + (((px_49 * ToNum(a_57)) * L_58) * 0.8)))), ((V)((((y0_47 + (ToNum(GetI(d_48, 1)) * L_58)) + (((ToNum(py_50) * ToNum(a_57)) * L_58) * 0.8)) - (L_58 * 0.16)))), ((V)(2.1))), ((V)(0D))));
} else {
if (SEqS(st_38, "haze")) {
double L_59 = 0;
double ex_60 = 0;
double ey_61 = 0;
L_59 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.35)), ((V)(0.7)))));
ex_60 = (ToNum(Call(R_11, V.Undef, ((V)((-1D))), ((V)(1D)))) * L_59);
ey_61 = ((-ToNum(Call(R_11, V.Undef, ((V)(0.05)), ((V)(0.35))))) * L_59);
k_52 = Arr(Lit(ref _sh[3], _ln[3], Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.3))), ((V)(0D))), Lit(ref _sh[4], _ln[4], Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetI(d_48, 0)) * L_59) * 0.4)) + (ex_60 * 0.3)))), ((V)(((y0_47 + ((ToNum(GetI(d_48, 1)) * L_59) * 0.3)) + (ey_61 * 0.3)))), ((V)(1D))), ((V)(1D)), ((V)(0.2))), Lit(ref _sh[5], _ln[5], Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetI(d_48, 0)) * L_59) * 0.6)) + ex_60))), ((V)(((y0_47 + ((ToNum(GetI(d_48, 1)) * L_59) * 0.2)) + ey_61))), ((V)(2.4))), ((V)(0D))));
} else {
if (SEqS(st_38, "up")) {
double H_62 = 0;
double jx_63 = 0;
H_62 = ((150D * ToNum(s_37)) * ToNum(Call(R_11, V.Undef, ((V)(0.8)), ((V)(1.2)))));
jx_63 = (ToNum(Call(R_11, V.Undef, ((V)((-8D))), ((V)(8D)))) * ToNum(s_37));
k_52 = Arr(Lit(ref _sh[6], _ln[6], Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.18))), ((V)(0D))), Lit(ref _sh[7], _ln[7], Call(tr_14, V.Undef, ((V)((x0_46 + jx_63))), ((V)((y0_47 - (H_62 * 0.55)))), ((V)(0.85))), ((V)(1D)), ((V)(0.14))), Lit(ref _sh[8], _ln[8], Call(tr_14, V.Undef, ((V)((x0_46 + (jx_63 * 4D)))), ((V)((y0_47 - H_62))), ((V)(2.3))), ((V)(0D))));
ease_53 = ((V)("cubic-bezier(0.1,0.8,0.3,1)"));
} else {
if ((SEqS(st_38, "ring") || SEqS(st_38, "mist"))) {
V a_64 = default;
double L_65 = 0;
V up_66 = default;
V sw_67 = default;
a_64 = Call(R_11, V.Undef, ((V)(0D)), ((V)((System.Math.PI * 2D))));
L_65 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.3)), ((V)(0.6)))));
up_66 = (SEqS(st_38, "mist") ? Call(R_11, V.Undef, ((V)(0.15)), ((V)(0.45))) : ((V)(0.05)));
sw_67 = Call(R_11, V.Undef, ((V)((-0.6))), ((V)(0.6)));
k_52 = Arr(Lit(ref _sh[9], _ln[9], Call(tr_14, V.Undef, ((V)((x0_46 + ((FdLibm.Cos(ToNum(a_64)) * 6D) * ToNum(s_37))))), ((V)((y0_47 + ((FdLibm.Sin(ToNum(a_64)) * 2D) * ToNum(s_37))))), ((V)(0.3))), ((V)(0D))), Lit(ref _sh[10], _ln[10], Call(tr_14, V.Undef, ((V)((x0_46 + ((FdLibm.Cos(ToNum(Add(a_64, sw_67))) * L_65) * 0.45)))), ((V)(((y0_47 + ((FdLibm.Sin(ToNum(Add(a_64, sw_67))) * L_65) * 0.16)) - ((L_65 * ToNum(up_66)) * 0.5)))), ((V)(1D))), ((V)(1D)), ((V)(0.2))), Lit(ref _sh[11], _ln[11], Call(tr_14, V.Undef, ((V)((x0_46 + (FdLibm.Cos(ToNum(a_64)) * L_65)))), ((V)(((y0_47 + ((FdLibm.Sin(ToNum(a_64)) * L_65) * 0.34)) - (L_65 * ToNum(up_66))))), ((V)(2.3))), ((V)(0D))));
} else {
return default;
}
}
}
}
Call(run_17, V.Undef, el_45, k_52, ((V)(life_41)), ease_53);
return default;
}, 2, "puff", false);
bubble_19 = Fn((V _self68, int _argc69, V job_75, V A_76, V small_77, V _a74, V[] _rest70) => {
MC[] _mc93 = _mc;
IC[] _ic92 = _ic;
V s_78 = default;
V q_79 = default;
double sz_80 = 0;
double h_81 = 0;
V d_82 = default;
double px_83 = 0;
V py_84 = default;
double L_85 = 0;
double life_86 = 0;
double w_87 = 0;
V el_88 = default;
V P_89 = default;
V k_90 = default;
Tup e_91 = default;
if (_self68.IsNullish) _self68 = GlobalV;
s_78 = GetC(A_76, "s", ref _ic92[17]);
q_79 = Call(pick_12, V.Undef, GetC(A_76, "pts", ref _ic92[18]));
sz_80 = (ToNum(Call(R_11, V.Undef, ((V)((Truthy(small_77) ? 6D : 9D))), ((V)((Truthy(small_77) ? 12D : 20D))))) * ToNum(s_78));
h_81 = (sz_80 / 2D);
d_82 = GetC(A_76, "dir", ref _ic92[19]);
px_83 = (-ToNum(GetI(d_82, 1)));
py_84 = GetI(d_82, 0);
L_85 = (ToNum(Call(R_11, V.Undef, ((V)(70D)), ((V)(150D)))) * ToNum(s_78));
life_86 = (ToNum(Call(R_11, V.Undef, ((V)(3.2)), ((V)(5.2)))) * 1000D);
w_87 = ((ToNum(Call(R_11, V.Undef, ((V)(4D)), ((V)(10D)))) * ToNum(s_78)) * (LtN(InvokeC(GV("Math", ref _ic92[20]), "random", ref _mc93[2]), 0.5) ? (-1D) : 1D));
el_88 = Call(mk_15, V.Undef, GetC(A_76, "el", ref _ic92[21]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(sz_80)), "toFixed", ref _mc93[3], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(sz_80)), "toFixed", ref _mc93[4], ((V)(0D)))).S("px;border-radius:50%;box-shadow:inset 0 0 0 ").V(InvokeC(((V)(Max(1D, (sz_80 * 0.06)))), "toFixed", ref _mc93[5], ((V)(1D)))).S("px rgba(255,255,255,0.75), inset ").V(InvokeC(((V)((sz_80 * 0.12))), "toFixed", ref _mc93[6], ((V)(1D)))).S("px ").V(InvokeC(((V)(((-sz_80) * 0.1))), "toFixed", ref _mc93[7], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_80 * 0.2))), "toFixed", ref _mc93[8], ((V)(1D)))).S("px rgba(120,220,255,0.45), inset ").V(InvokeC(((V)(((-sz_80) * 0.1))), "toFixed", ref _mc93[9], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_80 * 0.12))), "toFixed", ref _mc93[10], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_80 * 0.2))), "toFixed", ref _mc93[11], ((V)(1D)))).S("px rgba(255,140,220,0.4);background:radial-gradient(circle at 32% 28%, rgba(255,255,255,0.95) 0 9%, rgba(255,255,255,0) 24%), radial-gradient(circle, rgba(200,240,255,0.06) 60%, rgba(255,255,255,0.18) 100%);").End())));
P_89 = FnTup((V _arrowThis101, int _argc94, V f_100, V _a97, V _a98, V _a99, V[] _rest95) => {
IC[] _ic104 = _ic;
double ux_102 = 0;
double uy_103 = 0;
ux_102 = (((ToNum(GetI(d_82, 0)) * L_85) * ToNum(f_100)) + ((px_83 * FdLibm.Sin((ToNum(f_100) * 6.3))) * w_87));
uy_103 = ((((ToNum(GetI(d_82, 1)) * L_85) * ToNum(f_100)) + ((ToNum(py_84) * FdLibm.Sin((ToNum(f_100) * 6.3))) * w_87)) - ((L_85 * 0.55) * Pow(ToNum(f_100), 1.25)));
return new Tup(((V)(((ToNum(GetC(q_79, "x", ref _ic104[22])) - h_81) + ux_102))), ((V)(((ToNum(GetC(q_79, "y", ref _ic104[23])) - h_81) + uy_103))));
return default;
}, 1, "", true);
k_90 = InvokeC(Arr(((V)(0D)), ((V)(0.25)), ((V)(0.5)), ((V)(0.75)), ((V)(0.93))), "map", ref _mc93[12], Fn((V _arrowThis113, int _argc105, V f_111, V i_112, V _a109, V _a110, V[] _rest106) => {
V x_114 = default;
V y_115 = default;
{ Tup _t116 = CallT(P_89, V.Undef, f_111).Listed();
x_114 = _t116.Get(0);
y_115 = _t116.Get(1);
}
return Lit(ref _sh[12], _ln[12], Call(tr_14, V.Undef, x_114, y_115, ((V)((Truthy(i_112) ? 1D : 0.4)))), ((V)((Truthy(i_112) ? 0.95 : 0D))), f_111);
return default;
}, 2, "", true));
e_91 = CallT(P_89, V.Undef, ((V)(0.93)));
PushC(k_90, ref _mc93[13], Lit(ref _sh[13], _ln[13], Call(tr_14, V.Undef, e_91.Get(0), e_91.Get(1), ((V)(1.35))), ((V)(0D)), ((V)(1D))));
Call(run_17, V.Undef, el_88, k_90, ((V)(life_86)), ((V)("linear")));
return default;
}, 3, "bubble", false);
confetti_21 = Fn((V _self117, int _argc118, V job_124, V A_125, V _a122, V _a123, V[] _rest119) => {
MC[] _mc137 = _mc;
IC[] _ic128 = _ic;
V c_126 = default;
V s_127 = default;
if (_self117.IsNullish) _self117 = GlobalV;
c_126 = GetC(A_125, "cf", ref _ic128[24]);
if (!(Truthy(c_126))) {
return default;
}
s_127 = GetC(A_125, "s", ref _ic128[25]);
{
double i_129 = 0;
i_129 = 0D;
while (true) {
if (!((i_129 < 22D))) break;
double w_131 = 0;
double hh_132 = 0;
double vx_133 = 0;
double H_134 = 0;
double life_135 = 0;
V el_136 = default;
w_131 = (ToNum(Call(R_11, V.Undef, ((V)(3D)), ((V)(6D)))) * ToNum(s_127));
hh_132 = (w_131 * ToNum(Call(R_11, V.Undef, ((V)(0.45)), ((V)(0.7)))));
vx_133 = (ToNum(Call(R_11, V.Undef, ((V)((-70D))), ((V)(70D)))) * ToNum(s_127));
H_134 = (ToNum(Call(R_11, V.Undef, ((V)(110D)), ((V)(190D)))) * ToNum(s_127));
life_135 = (ToNum(Call(R_11, V.Undef, ((V)(2.2)), ((V)(3.4)))) * 1000D);
el_136 = Call(mk_15, V.Undef, GetC(A_125, "el", ref _ic128[26]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(w_131)), "toFixed", ref _mc137[14], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(hh_132)), "toFixed", ref _mc137[15], ((V)(0D)))).S("px;border-radius:1px;background:").V(Call(pick_12, V.Undef, CONF_20)).S(";").End())));
Call(run_17, V.Undef, el_136, Arr(Lit(ref _sh[14], _ln[14], Call(tr_14, V.Undef, GetC(c_126, "x", ref _ic128[27]), GetC(c_126, "y", ref _ic128[28]), ((V)(0.6)), ((V)(0D))), ((V)(1D))), Lit(ref _sh[15], _ln[15], Call(tr_14, V.Undef, Add(GetC(c_126, "x", ref _ic128[29]), ((V)((vx_133 * 0.6)))), ((V)((ToNum(GetC(c_126, "y", ref _ic128[30])) - H_134))), ((V)(1D)), Call(R_11, V.Undef, ((V)(200D)), ((V)(500D)))), ((V)(1D)), ((V)(0.32))), Lit(ref _sh[16], _ln[16], Call(tr_14, V.Undef, Add(GetC(c_126, "x", ref _ic128[31]), ((V)(vx_133))), ((V)(((ToNum(GetC(c_126, "y", ref _ic128[32])) - (H_134 * 0.35)) + (ToNum(Call(R_11, V.Undef, ((V)(0D)), ((V)(50D)))) * ToNum(s_127))))), ((V)(1D)), Call(R_11, V.Undef, ((V)(700D)), ((V)(1200D)))), ((V)(0D)))), ((V)(life_135)), ((V)("cubic-bezier(0.15,0.75,0.4,1)")));
i_129++;
}
}
return default;
}, 2, "confetti", false);
layers_22 = Fn((V _self138, int _argc139, V job_145, V A_146, V _a143, V _a144, V[] _rest140) => {
MC[] _mc152 = _mc;
IC[] _ic150 = _ic;
V t_147 = default;
V s_148 = default;
V f_149 = default;
if (_self138.IsNullish) _self138 = GlobalV;
t_147 = GetC(job_145, "T", ref _ic150[33]);
s_148 = GetC(A_146, "s", ref _ic150[34]);
f_149 = (GetC(A_146, "fl", ref _ic150[35]) is var _t151 && Truthy(_t151) ? _t151 : GetI(GetC(A_146, "pts", ref _ic150[36]), 0));
if (Truthy(GetC(t_147, "dim", ref _ic150[37]))) {
SetC(job_145, "dim", Call(mk_15, V.Undef, GetC(A_146, "el", ref _ic150[38]), ((V)(JsStrBuf.Begin().S("inset:0;width:auto;height:auto;background:radial-gradient(ellipse at ").V(InvokeC(GetC(f_149, "x", ref _ic150[39]), "toFixed", ref _mc152[16], ((V)(0D)))).S("px ").V(InvokeC(GetC(f_149, "y", ref _ic150[40]), "toFixed", ref _mc152[17], ((V)(0D)))).S("px, rgba(24,18,48,").V(InvokeC(((V)((ToNum(GetC(t_147, "dim", ref _ic150[41])) * 0.55))), "toFixed", ref _mc152[18], ((V)(2D)))).S("), rgba(12,10,26,").V(InvokeC(GetC(t_147, "dim", ref _ic150[42]), "toFixed", ref _mc152[19], ((V)(2D)))).S(") 70%);opacity:0;transition:opacity 1.6s;").End()))), ref _ic150[43]);
Call(GV("requestAnimationFrame", ref _ic150[52]), V.Undef, Fn((V _arrowThis167, int _argc161, V _a163, V _a164, V _a165, V _a166, V[] _rest162) => {
IC[] _ic168 = _ic;
if (Truthy(GetC(job_145, "dim", ref _ic168[48]))) {
SetC(GetC(GetC(job_145, "dim", ref _ic168[49]), "style", ref _ic168[50]), "opacity", ((V)("1")), ref _ic168[51]);
}
return default;
}, 0, "", true));
}
if (Truthy(GetC(t_147, "bank", ref _ic150[53]))) {
double w_169 = 0;
double h_170 = 0;
V col_171 = default;
w_169 = ((150D + (ToNum(GetC(GetC(job_145, "cfg", ref _ic150[54]), "t", ref _ic150[55])) * 40D)) * ToNum(s_148));
h_170 = (w_169 * 0.3);
col_171 = GetI(GetC(GetC(job_145, "cfg", ref _ic150[56]), "tint", ref _ic150[57]), 0);
SetC(job_145, "bank", Call(mk_15, V.Undef, GetC(A_146, "el", ref _ic150[58]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(w_169)), "toFixed", ref _mc152[20], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(h_170)), "toFixed", ref _mc152[21], ((V)(0D)))).S("px;border-radius:50%;left:").V(InvokeC(((V)((ToNum(GetC(f_149, "x", ref _ic150[59])) - (w_169 / 2D)))), "toFixed", ref _mc152[22], ((V)(0D)))).S("px;top:").V(InvokeC(((V)((ToNum(GetC(f_149, "y", ref _ic150[60])) - (h_170 * 0.6)))), "toFixed", ref _mc152[23], ((V)(0D)))).S("px;opacity:0;transition:opacity 3s;background:radial-gradient(closest-side,").V(Call(hexA_13, V.Undef, col_171, GetC(t_147, "bank", ref _ic150[61]))).S(" 0%,").V(Call(hexA_13, V.Undef, col_171, ((V)((ToNum(GetC(t_147, "bank", ref _ic150[62])) * 0.7))))).S(" 45%,").V(Call(hexA_13, V.Undef, col_171, ((V)(0D)))).S(" 100%);").End()))), ref _ic150[63]);
InvokeC(GetC(job_145, "bank", ref _ic150[64]), "animate", ref _mc152[24], Arr(Lit(ref _sh[17], _ln[17], ((V)("translateX(-4%) scale(1,1)"))), Lit(ref _sh[18], _ln[18], ((V)("translateX(4%) scale(1.14,1.08)")))), Lit(ref _sh[19], _ln[19], ((V)(5200D)), ((V)("alternate")), ((V)(double.PositiveInfinity)), ((V)("ease-in-out"))));
Call(GV("requestAnimationFrame", ref _ic150[73]), V.Undef, Fn((V _arrowThis186, int _argc180, V _a182, V _a183, V _a184, V _a185, V[] _rest181) => {
IC[] _ic187 = _ic;
if (Truthy(GetC(job_145, "bank", ref _ic187[69]))) {
SetC(GetC(GetC(job_145, "bank", ref _ic187[70]), "style", ref _ic187[71]), "opacity", ((V)("1")), ref _ic187[72]);
}
return default;
}, 0, "", true));
}
return default;
}, 2, "layers", false);
fadeOut_23 = Fn((V _self188, int _argc189, V el_195, V ms_196, V _a193, V _a194, V[] _rest190) => {
IC[] _ic197 = _ic;
if (_self188.IsNullish) _self188 = GlobalV;
if (!(Truthy(el_195))) {
return default;
}
SetC(GetC(el_195, "style", ref _ic197[74]), "transition", ((V)(JsStrBuf.Begin().S("opacity ").V(ms_196).S("ms ease-in").End())), ref _ic197[75]);
SetC(GetC(el_195, "style", ref _ic197[76]), "opacity", ((V)("0")), ref _ic197[77]);
Call(GV("setTimeout", ref _ic197[78]), V.Undef, Fn((V _arrowThis212, int _argc206, V _a208, V _a209, V _a210, V _a211, V[] _rest207) => {
MC[] _mc213 = _mc;
return InvokeC(el_195, "remove", ref _mc213[26]);
}, 0, "", true), Add(ms_196, ((V)(80D))));
return default;
}, 2, "fadeOut", false);
start_24 = Fn((V _self214, int _argc215, V key_221, V getA_222, V cfg_223, V _a220, V[] _rest216) => {
MC[] _mc231 = _mc;
IC[] _ic227 = _ic;
V T_224 = default;
V job_225 = default;
V A0_226 = default;
if (_self214.IsNullish) _self214 = GlobalV;
Call(stop_25, V.Undef, key_221, (true ? V.True : V.False));
T_224 = (GetIdx(TIER_8, Max(1D, Min(5D, ((double)(ToInt32(ToNum(GetC(cfg_223, "t", ref _ic227[79]))) | ToInt32(0D)))))) is var _t228 && Truthy(_t228) ? _t228 : GetI(TIER_8, 2));
job_225 = Lit(ref _sh[21], _ln[21], key_221, getA_222, Object_assign(NewObj(0).V, cfg_223, Lit(ref _sh[20], _ln[20], (Truthy((GetC(cfg_223, "tint", ref _ic227[81]) is var _t229 && !Truthy(_t229) ? _t229 : GetLen(GetC(cfg_223, "tint", ref _ic227[82])))) ? GetC(cfg_223, "tint", ref _ic227[80]) : Arr(((V)("#f4f6fa")))), (GetC(cfg_223, "style", ref _ic227[83]) is var _t230 && Truthy(_t230) ? _t230 : ((V)("jet"))))), T_224, ((V)(0D)), ((V)(0D)), InvokeC(GV("performance", ref _ic227[84]), "now", ref _mc231[27]), ((V)(0D)));
A0_226 = Call(getA_222, V.Undef);
if (!(Truthy(A0_226))) {
return (false ? V.True : V.False);
}
Call(layers_22, V.Undef, job_225, A0_226);
SetC(job_225, "iv", Call(GV("setInterval", ref _ic227[137]), V.Undef, Fn((V _arrowThis256, int _argc250, V _a252, V _a253, V _a254, V _a255, V[] _rest251) => {
MC[] _mc258 = _mc;
IC[] _ic257 = _ic;
V A_239 = default;
double el_240 = 0;
V rate_241 = default;
V now_242 = default;
double dt_243 = 0;
A_239 = Call(getA_222, V.Undef);
if ((!(Truthy(A_239)) || !(Truthy(GetC(GetC(A_239, "el", ref _ic257[111]), "isConnected", ref _ic257[112]))))) {
if ((IncM(job_225, "miss", 1D, true) > 4D)) {
Call(stop_25, V.Undef, key_221, (true ? V.True : V.False));
}
return default;
}
SetC(job_225, "miss", ((V)(0D)), ref _ic257[113]);
el_240 = ((ToNum(InvokeC(GV("performance", ref _ic257[114]), "now", ref _mc258[30])) - ToNum(GetC(job_225, "t0", ref _ic257[115]))) / 1000D);
rate_241 = GetC(T_224, "rate", ref _ic257[116]);
if (SEqS(GetC(GetC(job_225, "cfg", ref _ic257[117]), "style", ref _ic257[118]), "up")) {
double ph_246 = 0;
ph_246 = (el_240 % 2.4);
rate_241 = ((V)(((ph_246 < 0.7) ? (ToNum(GetC(T_224, "rate", ref _ic257[119])) * 3.2) : (ToNum(GetC(T_224, "rate", ref _ic257[120])) * 0.12))));
if (Truthy(((GetC(A_239, "cf", ref _ic257[121]) is var _t259 && !Truthy(_t259) ? _t259 : ((ph_246 < 0.1) ? V.True : V.False)) is var _t260 && !Truthy(_t260) ? _t260 : (!(Truthy(GetC(job_225, "cfDone", ref _ic257[122]))) ? V.True : V.False)))) {
SetC(job_225, "cfDone", ((V)(1D)), ref _ic257[123]);
Call(confetti_21, V.Undef, job_225, A_239);
}
if ((ph_246 > 0.2)) {
SetC(job_225, "cfDone", ((V)(0D)), ref _ic257[124]);
}
}
if (Truthy(Call(busy_16, V.Undef, GetC(A_239, "el", ref _ic257[125])))) {
return default;
}
now_242 = InvokeC(GV("performance", ref _ic257[126]), "now", ref _mc258[31]);
dt_243 = Min(0.5, ((ToNum(now_242) - ToNum((GetC(job_225, "last", ref _ic257[127]) is var _t261 && Truthy(_t261) ? _t261 : ((V)((ToNum(now_242) - 100D)))))) / 1000D));
SetC(job_225, "last", now_242, ref _ic257[128]);
OpSetC(job_225, "acc", 0, ((V)((ToNum(rate_241) * dt_243))), ref _ic257[129]);
while (GeN(GetC(job_225, "acc", ref _ic257[130]), 1D)) {
OpSetC(job_225, "acc", 1, ((V)(1D)), ref _ic257[131]);
Call(puff_18, V.Undef, job_225, A_239);
}
OpSetC(job_225, "bacc", 0, ((V)((ToNum(GetC(T_224, "bub", ref _ic257[132])) * dt_243))), ref _ic257[133]);
while (GeN(GetC(job_225, "bacc", ref _ic257[134]), 1D)) {
OpSetC(job_225, "bacc", 1, ((V)(1D)), ref _ic257[135]);
Call(bubble_19, V.Undef, job_225, A_239, (GtN(GetC(cfg_223, "t", ref _ic257[136]), 1D) ? V.True : V.False));
}
return default;
}, 0, "", true), ((V)(100D))), ref _ic227[138]);
InvokeC(ON_9, "set", ref _mc231[32], key_221, job_225);
return (true ? V.True : V.False);
return default;
}, 3, "start", false);
stop_25 = Fn((V _self262, int _argc263, V key_269, V quick_270, V _a267, V _a268, V[] _rest264) => {
MC[] _mc273 = _mc;
IC[] _ic274 = _ic;
V job_271 = default;
double ms_272 = 0;
if (_self262.IsNullish) _self262 = GlobalV;
job_271 = InvokeC(ON_9, "get", ref _mc273[33], key_269);
if (!(Truthy(job_271))) {
return default;
}
Call(GV("clearInterval", ref _ic274[141]), V.Undef, GetC(job_271, "iv", ref _ic274[140]));
InvokeC(ON_9, "delete", ref _mc273[34], key_269);
ms_272 = (Truthy(quick_270) ? 300D : Round((ToNum(GetC(GetC(job_271, "T", ref _ic274[142]), "linger", ref _ic274[143])) * 1000D)));
Call(fadeOut_23, V.Undef, GetC(job_271, "bank", ref _ic274[144]), ((V)(ms_272)));
Call(fadeOut_23, V.Undef, GetC(job_271, "dim", ref _ic274[145]), ((V)(Max(600D, (ms_272 * 0.7)))));
return default;
}, 2, "stop", false);
toggle_26 = Fn((V _self275, int _argc276, V key_282, V getA_283, V cfg_284, V _a281, V[] _rest277) => {
MC[] _mc285 = _mc;
if (_self275.IsNullish) _self275 = GlobalV;
if (Truthy(InvokeC(ON_9, "has", ref _mc285[35], key_282))) {
Call(stop_25, V.Undef, key_282);
return (false ? V.True : V.False);
}
return Call(start_24, V.Undef, key_282, getA_283, cfg_284);
return default;
}, 3, "toggle", false);
if (Truthy(GetC(GV("window", ref _ic286[146]), "ClubFog", ref _ic286[147]))) {
return default;
}
TIER_8 = NewObj(5).Put("1", Lit(ref _sh[22], _ln[22], ((V)(0D)), Arr(((V)(0D)), ((V)(0D))), ((V)(4.6)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0.4)), ((V)(0D)), ((V)(6D)))).Put("2", Lit(ref _sh[23], _ln[23], ((V)(4D)), Arr(((V)(24D)), ((V)(42D))), ((V)(3.6)), ((V)(0.5)), ((V)(70D)), ((V)(0D)), ((V)(1.2)), ((V)(0.1)), ((V)(0D)))).Put("3", Lit(ref _sh[24], _ln[24], ((V)(7D)), Arr(((V)(34D)), ((V)(62D))), ((V)(6D)), ((V)(0.56)), ((V)(52D)), ((V)(0.32)), ((V)(6D)), ((V)(0.18)), ((V)(0D)))).Put("4", Lit(ref _sh[25], _ln[25], ((V)(10D)), Arr(((V)(42D)), ((V)(80D))), ((V)(7.6)), ((V)(0.62)), ((V)(48D)), ((V)(0.44)), ((V)(9D)), ((V)(0.24)), ((V)(0D)))).Put("5", Lit(ref _sh[26], _ln[26], ((V)(14D)), Arr(((V)(56D)), ((V)(104D))), ((V)(10.5)), ((V)(0.7)), ((V)(38D)), ((V)(0.56)), ((V)(14D)), ((V)(0.3)), ((V)(3D)))).V;
ON_9 = New(GV("Map", ref _ic286[148]));
CAP_10 = 170D;
R_11 = Fn((V _arrowThis295, int _argc287, V a_293, V b_294, V _a291, V _a292, V[] _rest288) => {
MC[] _mc297 = _mc;
IC[] _ic296 = _ic;
return Add(a_293, ((V)((ToNum(InvokeC(GV("Math", ref _ic296[149]), "random", ref _mc297[36])) * (ToNum(b_294) - ToNum(a_293))))));
}, 2, "", true);
pick_12 = Fn((V _arrowThis305, int _argc298, V a_304, V _a301, V _a302, V _a303, V[] _rest299) => {
MC[] _mc307 = _mc;
IC[] _ic306 = _ic;
return GetIdx(a_304, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic306[150]), "random", ref _mc307[37])) * ToNum(GetLen(a_304)))));
}, 1, "", true);
hexA_13 = Fn((V _arrowThis316, int _argc308, V h_314, V a_315, V _a312, V _a313, V[] _rest309) => {
MC[] _mc318 = _mc;
double n_317 = 0;
n_317 = ParseInt(InvokeC(h_314, "slice", ref _mc318[38], ((V)(1D))), ((V)(16D)));
return ((V)(JsStrBuf.Begin().S("rgba(").N(((double)(ToInt32(((double)(ToInt32(n_317) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D)))).S(",").N(((double)(ToInt32(((double)(ToInt32(n_317) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D)))).S(",").N(((double)(ToInt32(n_317) & ToInt32(255D)))).S(",").V(InvokeC(a_315, "toFixed", ref _mc318[39], ((V)(3D)))).S(")").End()));
return default;
}, 2, "", true);
tr_14 = Fn((V _arrowThis329, int _argc319, V x_325, V y_326, V s_327, V r_328, V[] _rest320) => {
MC[] _mc330 = _mc;
return ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_325, "toFixed", ref _mc330[40], ((V)(1D)))).S("px,").V(InvokeC(y_326, "toFixed", ref _mc330[41], ((V)(1D)))).S("px) scale(").V(InvokeC(s_327, "toFixed", ref _mc330[42], ((V)(3D)))).S(")").S((Truthy(r_328) ? JsStrBuf.Begin().S(" rotate(").V(InvokeC(r_328, "toFixed", ref _mc330[43], ((V)(0D)))).S("deg)").End() : "")).End()));
}, 4, "", true);
mk_15 = Fn((V _arrowThis339, int _argc331, V box_337, V css_338, V _a335, V _a336, V[] _rest332) => {
MC[] _mc342 = _mc;
IC[] _ic341 = _ic;
V d_340 = default;
d_340 = InvokeC(GV("document", ref _ic341[151]), "createElement", ref _mc342[44], ((V)("div")));
SetC(d_340, "className", ((V)("cfog")), ref _ic341[152]);
SetC(GetC(d_340, "style", ref _ic341[153]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;pointer-events:none;will-change:transform,opacity;").V(css_338).End())), ref _ic341[154]);
InvokeC(box_337, "appendChild", ref _mc342[45], d_340);
return d_340;
return default;
}, 2, "", true);
busy_16 = Fn((V _arrowThis350, int _argc343, V box_349, V _a346, V _a347, V _a348, V[] _rest344) => {
IC[] _ic351 = _ic;
return (GtN(GetC(box_349, "childElementCount", ref _ic351[155]), CAP_10) ? V.True : V.False);
}, 1, "", true);
run_17 = Fn((V _arrowThis362, int _argc352, V el_358, V k_359, V ms_360, V ease_361, V[] _rest353) => {
MC[] _mc365 = _mc;
IC[] _ic374 = _ic;
V a_363 = default;
a_363 = InvokeC(el_358, "animate", ref _mc365[46], k_359, Lit(ref _sh[27], _ln[27], ms_360, (ease_361 is var _t364 && Truthy(_t364) ? _t364 : ((V)("cubic-bezier(0.22,0.6,0.35,1)"))), ((V)("forwards"))));
SetC(a_363, "onfinish", Fn((V _arrowThis372, int _argc366, V _a368, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc373 = _mc;
return InvokeC(el_358, "remove", ref _mc373[47]);
}, 0, "", true), ref _ic374[156]);
return a_363;
return default;
}, 4, "", true);
CONF_20 = Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a")), ((V)("#b04bff")), ((V)("#ffffff")), ((V)("#ff9d3c")));
SetC(GV("window", ref _ic286[157]), "ClubFog", Lit(ref _sh[28], _ln[28], toggle_26, start_24, stop_25, Fn((V _arrowThis382, int _argc375, V k_381, V _a378, V _a379, V _a380, V[] _rest376) => {
MC[] _mc383 = _mc;
return InvokeC(ON_9, "has", ref _mc383[48], k_381);
}, 1, "isOn", true), Fn((V _arrowThis391, int _argc384, V pre_390, V _a387, V _a388, V _a389, V[] _rest385) => {
MC[] _mc402 = _mc;
return InvokeC(new ArrBuilder().Spread(InvokeC(ON_9, "keys", ref _mc402[50])).V, "forEach", ref _mc402[51], Fn((V _arrowThis399, int _argc392, V k_398, V _a395, V _a396, V _a397, V[] _rest393) => {
MC[] _mc400 = _mc;
if (Truthy(((!(Truthy(pre_390)) ? V.True : V.False) is var _t401 && Truthy(_t401) ? _t401 : InvokeC(k_398, "startsWith", ref _mc400[49], pre_390)))) {
Call(stop_25, V.Undef, k_398, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
}, 1, "stopAll", true), TIER_8), ref _ic286[158]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
