// club-fx.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_club_fx_js
    {


        static readonly IC[] _ic = new IC[167];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
t_36 = GetC(job_34, "T", ref _ic[0]);
s_37 = GetC(A_35, "s", ref _ic[1]);
st_38 = (GetC(GetC(job_34, "cfg", ref _ic[2]), "style", ref _ic[3]) is var _t54 && Truthy(_t54) ? _t54 : ((V)("jet")));
q_39 = Call(pick_12, V.Undef, GetC(A_35, "pts", ref _ic[4]));
sz_40 = (ToNum(Call(R_11, V.Undef, GetIdx(GetC(t_36, "size", ref _ic[5]), 0D), GetIdx(GetC(t_36, "size", ref _ic[6]), 1D))) * ToNum(s_37));
life_41 = ((ToNum(GetC(t_36, "life", ref _ic[7])) * ToNum(Call(R_11, V.Undef, ((V)(0.8)), ((V)(1.15))))) * 1000D);
col_42 = Call(pick_12, V.Undef, GetC(GetC(job_34, "cfg", ref _ic[8]), "tint", ref _ic[9]));
op_43 = (ToNum(GetC(t_36, "op", ref _ic[10])) * ToNum(Call(R_11, V.Undef, ((V)(0.7)), ((V)(1D)))));
h_44 = (sz_40 / 2D);
el_45 = Call(mk_15, V.Undef, GetC(A_35, "el", ref _ic[11]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(sz_40)), "toFixed", ref _ic[12], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(sz_40)), "toFixed", ref _ic[13], ((V)(0D)))).S("px;border-radius:50%;background:radial-gradient(closest-side,").V(Call(hexA_13, V.Undef, col_42, ((V)(op_43)))).S(" 0%,").V(Call(hexA_13, V.Undef, col_42, ((V)((op_43 * 0.6))))).S(" 42%,").V(Call(hexA_13, V.Undef, col_42, ((V)((op_43 * 0.18))))).S(" 72%,").V(Call(hexA_13, V.Undef, col_42, ((V)(0D)))).S(" 100%);").End())));
x0_46 = (ToNum(GetC(q_39, "x", ref _ic[14])) - h_44);
y0_47 = (ToNum(GetC(q_39, "y", ref _ic[15])) - h_44);
d_48 = GetC(A_35, "dir", ref _ic[16]);
px_49 = (-ToNum(GetIdx(d_48, 1D)));
py_50 = GetIdx(d_48, 0D);
sp_51 = ((ToNum(GetC(t_36, "spd", ref _ic[17])) * ToNum(s_37)) * ToNum(GetC(t_36, "life", ref _ic[18])));
k_52 = V.Undef;
ease_53 = V.Undef;
if (SEqS(st_38, "jet")) {
V a_55 = default;
double L_56 = 0;
a_55 = Call(R_11, V.Undef, ((V)((-0.4))), ((V)(0.4)));
L_56 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.45)), ((V)(0.75)))));
k_52 = Arr(NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.22)))).Put("opacity", ((V)(0D))).V, NewObj(3).Put("transform", Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetIdx(d_48, 0D)) * L_56) * 0.5)) + (((px_49 * ToNum(a_55)) * L_56) * 0.25)))), ((V)(((y0_47 + ((ToNum(GetIdx(d_48, 1D)) * L_56) * 0.5)) + (((ToNum(py_50) * ToNum(a_55)) * L_56) * 0.25)))), ((V)(0.9)))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.16))).V, NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)(((x0_46 + (ToNum(GetIdx(d_48, 0D)) * L_56)) + (((px_49 * ToNum(a_55)) * L_56) * 0.8)))), ((V)((((y0_47 + (ToNum(GetIdx(d_48, 1D)) * L_56)) + (((ToNum(py_50) * ToNum(a_55)) * L_56) * 0.8)) - (L_56 * 0.16)))), ((V)(2.1)))).Put("opacity", ((V)(0D))).V);
} else {
if (SEqS(st_38, "haze")) {
double L_57 = 0;
double ex_58 = 0;
double ey_59 = 0;
L_57 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.35)), ((V)(0.7)))));
ex_58 = (ToNum(Call(R_11, V.Undef, ((V)((-1D))), ((V)(1D)))) * L_57);
ey_59 = ((-ToNum(Call(R_11, V.Undef, ((V)(0.05)), ((V)(0.35))))) * L_57);
k_52 = Arr(NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.3)))).Put("opacity", ((V)(0D))).V, NewObj(3).Put("transform", Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetIdx(d_48, 0D)) * L_57) * 0.4)) + (ex_58 * 0.3)))), ((V)(((y0_47 + ((ToNum(GetIdx(d_48, 1D)) * L_57) * 0.3)) + (ey_59 * 0.3)))), ((V)(1D)))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.2))).V, NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)(((x0_46 + ((ToNum(GetIdx(d_48, 0D)) * L_57) * 0.6)) + ex_58))), ((V)(((y0_47 + ((ToNum(GetIdx(d_48, 1D)) * L_57) * 0.2)) + ey_59))), ((V)(2.4)))).Put("opacity", ((V)(0D))).V);
} else {
if (SEqS(st_38, "up")) {
double H_60 = 0;
double jx_61 = 0;
H_60 = ((150D * ToNum(s_37)) * ToNum(Call(R_11, V.Undef, ((V)(0.8)), ((V)(1.2)))));
jx_61 = (ToNum(Call(R_11, V.Undef, ((V)((-8D))), ((V)(8D)))) * ToNum(s_37));
k_52 = Arr(NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)(x0_46)), ((V)(y0_47)), ((V)(0.18)))).Put("opacity", ((V)(0D))).V, NewObj(3).Put("transform", Call(tr_14, V.Undef, ((V)((x0_46 + jx_61))), ((V)((y0_47 - (H_60 * 0.55)))), ((V)(0.85)))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.14))).V, NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)((x0_46 + (jx_61 * 4D)))), ((V)((y0_47 - H_60))), ((V)(2.3)))).Put("opacity", ((V)(0D))).V);
ease_53 = ((V)("cubic-bezier(0.1,0.8,0.3,1)"));
} else {
if ((SEqS(st_38, "ring") || SEqS(st_38, "mist"))) {
V a_62 = default;
double L_63 = 0;
V up_64 = default;
V sw_65 = default;
a_62 = Call(R_11, V.Undef, ((V)(0D)), ((V)((System.Math.PI * 2D))));
L_63 = (sp_51 * ToNum(Call(R_11, V.Undef, ((V)(0.3)), ((V)(0.6)))));
up_64 = (SEqS(st_38, "mist") ? Call(R_11, V.Undef, ((V)(0.15)), ((V)(0.45))) : ((V)(0.05)));
sw_65 = Call(R_11, V.Undef, ((V)((-0.6))), ((V)(0.6)));
k_52 = Arr(NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)((x0_46 + ((FdLibm.Cos(ToNum(a_62)) * 6D) * ToNum(s_37))))), ((V)((y0_47 + ((FdLibm.Sin(ToNum(a_62)) * 2D) * ToNum(s_37))))), ((V)(0.3)))).Put("opacity", ((V)(0D))).V, NewObj(3).Put("transform", Call(tr_14, V.Undef, ((V)((x0_46 + ((FdLibm.Cos(ToNum(Add(a_62, sw_65))) * L_63) * 0.45)))), ((V)(((y0_47 + ((FdLibm.Sin(ToNum(Add(a_62, sw_65))) * L_63) * 0.16)) - ((L_63 * ToNum(up_64)) * 0.5)))), ((V)(1D)))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.2))).V, NewObj(2).Put("transform", Call(tr_14, V.Undef, ((V)((x0_46 + (FdLibm.Cos(ToNum(a_62)) * L_63)))), ((V)(((y0_47 + ((FdLibm.Sin(ToNum(a_62)) * L_63) * 0.34)) - (L_63 * ToNum(up_64))))), ((V)(2.3)))).Put("opacity", ((V)(0D))).V);
} else {
return default;
}
}
}
}
Call(run_17, V.Undef, el_45, k_52, ((V)(life_41)), ease_53);
return default;
}, 2, "puff", false);
bubble_19 = Fn((V _self66, int _argc67, V job_73, V A_74, V small_75, V _a72, V[] _rest68) => {
V s_76 = default;
V q_77 = default;
double sz_78 = 0;
double h_79 = 0;
V d_80 = default;
double px_81 = 0;
V py_82 = default;
double L_83 = 0;
double life_84 = 0;
double w_85 = 0;
V el_86 = default;
V P_87 = default;
V k_88 = default;
Tup e_89 = default;
if (_self66.IsNullish) _self66 = GlobalV;
s_76 = GetC(A_74, "s", ref _ic[19]);
q_77 = Call(pick_12, V.Undef, GetC(A_74, "pts", ref _ic[20]));
sz_78 = (ToNum(Call(R_11, V.Undef, ((V)((Truthy(small_75) ? 6D : 9D))), ((V)((Truthy(small_75) ? 12D : 20D))))) * ToNum(s_76));
h_79 = (sz_78 / 2D);
d_80 = GetC(A_74, "dir", ref _ic[21]);
px_81 = (-ToNum(GetIdx(d_80, 1D)));
py_82 = GetIdx(d_80, 0D);
L_83 = (ToNum(Call(R_11, V.Undef, ((V)(70D)), ((V)(150D)))) * ToNum(s_76));
life_84 = (ToNum(Call(R_11, V.Undef, ((V)(3.2)), ((V)(5.2)))) * 1000D);
w_85 = ((ToNum(Call(R_11, V.Undef, ((V)(4D)), ((V)(10D)))) * ToNum(s_76)) * (LtN(InvokeC(G("Math"), "random", ref _ic[22]), 0.5) ? (-1D) : 1D));
el_86 = Call(mk_15, V.Undef, GetC(A_74, "el", ref _ic[23]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(sz_78)), "toFixed", ref _ic[24], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(sz_78)), "toFixed", ref _ic[25], ((V)(0D)))).S("px;border-radius:50%;box-shadow:inset 0 0 0 ").V(InvokeC(((V)(Max(1D, (sz_78 * 0.06)))), "toFixed", ref _ic[26], ((V)(1D)))).S("px rgba(255,255,255,0.75), inset ").V(InvokeC(((V)((sz_78 * 0.12))), "toFixed", ref _ic[27], ((V)(1D)))).S("px ").V(InvokeC(((V)(((-sz_78) * 0.1))), "toFixed", ref _ic[28], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_78 * 0.2))), "toFixed", ref _ic[29], ((V)(1D)))).S("px rgba(120,220,255,0.45), inset ").V(InvokeC(((V)(((-sz_78) * 0.1))), "toFixed", ref _ic[30], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_78 * 0.12))), "toFixed", ref _ic[31], ((V)(1D)))).S("px ").V(InvokeC(((V)((sz_78 * 0.2))), "toFixed", ref _ic[32], ((V)(1D)))).S("px rgba(255,140,220,0.4);background:radial-gradient(circle at 32% 28%, rgba(255,255,255,0.95) 0 9%, rgba(255,255,255,0) 24%), radial-gradient(circle, rgba(200,240,255,0.06) 60%, rgba(255,255,255,0.18) 100%);").End())));
P_87 = FnTup((V _arrowThis97, int _argc90, V f_96, V _a93, V _a94, V _a95, V[] _rest91) => {
double ux_98 = 0;
double uy_99 = 0;
ux_98 = (((ToNum(GetIdx(d_80, 0D)) * L_83) * ToNum(f_96)) + ((px_81 * FdLibm.Sin((ToNum(f_96) * 6.3))) * w_85));
uy_99 = ((((ToNum(GetIdx(d_80, 1D)) * L_83) * ToNum(f_96)) + ((ToNum(py_82) * FdLibm.Sin((ToNum(f_96) * 6.3))) * w_85)) - ((L_83 * 0.55) * Pow(ToNum(f_96), 1.25)));
return new Tup(((V)(((ToNum(GetC(q_77, "x", ref _ic[33])) - h_79) + ux_98))), ((V)(((ToNum(GetC(q_77, "y", ref _ic[34])) - h_79) + uy_99))));
return default;
}, 1, "", true);
k_88 = InvokeC(Arr(((V)(0D)), ((V)(0.25)), ((V)(0.5)), ((V)(0.75)), ((V)(0.93))), "map", ref _ic[35], Fn((V _arrowThis108, int _argc100, V f_106, V i_107, V _a104, V _a105, V[] _rest101) => {
V x_109 = default;
V y_110 = default;
{ Tup _t111 = CallT(P_87, V.Undef, f_106).Listed();
x_109 = _t111.Get(0);
y_110 = _t111.Get(1);
}
return NewObj(3).Put("transform", Call(tr_14, V.Undef, x_109, y_110, ((V)((Truthy(i_107) ? 1D : 0.4))))).Put("opacity", ((V)((Truthy(i_107) ? 0.95 : 0D)))).Put("offset", f_106).V;
return default;
}, 2, "", true));
e_89 = CallT(P_87, V.Undef, ((V)(0.93)));
InvokeC(k_88, "push", ref _ic[36], NewObj(3).Put("transform", Call(tr_14, V.Undef, e_89.Get(0), e_89.Get(1), ((V)(1.35)))).Put("opacity", ((V)(0D))).Put("offset", ((V)(1D))).V);
Call(run_17, V.Undef, el_86, k_88, ((V)(life_84)), ((V)("linear")));
return default;
}, 3, "bubble", false);
confetti_21 = Fn((V _self112, int _argc113, V job_119, V A_120, V _a117, V _a118, V[] _rest114) => {
V c_121 = default;
V s_122 = default;
if (_self112.IsNullish) _self112 = GlobalV;
c_121 = GetC(A_120, "cf", ref _ic[37]);
if (!(Truthy(c_121))) {
return default;
}
s_122 = GetC(A_120, "s", ref _ic[38]);
{
double i_123 = 0;
i_123 = 0D;
while (true) {
if (!((i_123 < 22D))) break;
double w_125 = 0;
double hh_126 = 0;
double vx_127 = 0;
double H_128 = 0;
double life_129 = 0;
V el_130 = default;
w_125 = (ToNum(Call(R_11, V.Undef, ((V)(3D)), ((V)(6D)))) * ToNum(s_122));
hh_126 = (w_125 * ToNum(Call(R_11, V.Undef, ((V)(0.45)), ((V)(0.7)))));
vx_127 = (ToNum(Call(R_11, V.Undef, ((V)((-70D))), ((V)(70D)))) * ToNum(s_122));
H_128 = (ToNum(Call(R_11, V.Undef, ((V)(110D)), ((V)(190D)))) * ToNum(s_122));
life_129 = (ToNum(Call(R_11, V.Undef, ((V)(2.2)), ((V)(3.4)))) * 1000D);
el_130 = Call(mk_15, V.Undef, GetC(A_120, "el", ref _ic[39]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(w_125)), "toFixed", ref _ic[40], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(hh_126)), "toFixed", ref _ic[41], ((V)(0D)))).S("px;border-radius:1px;background:").V(Call(pick_12, V.Undef, CONF_20)).S(";").End())));
Call(run_17, V.Undef, el_130, Arr(NewObj(2).Put("transform", Call(tr_14, V.Undef, GetC(c_121, "x", ref _ic[42]), GetC(c_121, "y", ref _ic[43]), ((V)(0.6)), ((V)(0D)))).Put("opacity", ((V)(1D))).V, NewObj(3).Put("transform", Call(tr_14, V.Undef, Add(GetC(c_121, "x", ref _ic[44]), ((V)((vx_127 * 0.6)))), ((V)((ToNum(GetC(c_121, "y", ref _ic[45])) - H_128))), ((V)(1D)), Call(R_11, V.Undef, ((V)(200D)), ((V)(500D))))).Put("opacity", ((V)(1D))).Put("offset", ((V)(0.32))).V, NewObj(2).Put("transform", Call(tr_14, V.Undef, Add(GetC(c_121, "x", ref _ic[46]), ((V)(vx_127))), ((V)(((ToNum(GetC(c_121, "y", ref _ic[47])) - (H_128 * 0.35)) + (ToNum(Call(R_11, V.Undef, ((V)(0D)), ((V)(50D)))) * ToNum(s_122))))), ((V)(1D)), Call(R_11, V.Undef, ((V)(700D)), ((V)(1200D))))).Put("opacity", ((V)(0D))).V), ((V)(life_129)), ((V)("cubic-bezier(0.15,0.75,0.4,1)")));
i_123++;
}
}
return default;
}, 2, "confetti", false);
layers_22 = Fn((V _self131, int _argc132, V job_138, V A_139, V _a136, V _a137, V[] _rest133) => {
V t_140 = default;
V s_141 = default;
V f_142 = default;
if (_self131.IsNullish) _self131 = GlobalV;
t_140 = GetC(job_138, "T", ref _ic[48]);
s_141 = GetC(A_139, "s", ref _ic[49]);
f_142 = (GetC(A_139, "fl", ref _ic[50]) is var _t143 && Truthy(_t143) ? _t143 : GetIdx(GetC(A_139, "pts", ref _ic[51]), 0D));
if (Truthy(GetC(t_140, "dim", ref _ic[52]))) {
Set(job_138, "dim", Call(mk_15, V.Undef, GetC(A_139, "el", ref _ic[53]), ((V)(JsStrBuf.Begin().S("inset:0;width:auto;height:auto;background:radial-gradient(ellipse at ").V(InvokeC(GetC(f_142, "x", ref _ic[54]), "toFixed", ref _ic[55], ((V)(0D)))).S("px ").V(InvokeC(GetC(f_142, "y", ref _ic[56]), "toFixed", ref _ic[57], ((V)(0D)))).S("px, rgba(24,18,48,").V(InvokeC(((V)((ToNum(GetC(t_140, "dim", ref _ic[58])) * 0.55))), "toFixed", ref _ic[59], ((V)(2D)))).S("), rgba(12,10,26,").V(InvokeC(GetC(t_140, "dim", ref _ic[60]), "toFixed", ref _ic[61], ((V)(2D)))).S(") 70%);opacity:0;transition:opacity 1.6s;").End()))));
Call(G("requestAnimationFrame"), V.Undef, Fn((V _arrowThis157, int _argc151, V _a153, V _a154, V _a155, V _a156, V[] _rest152) => {
if (Truthy(GetC(job_138, "dim", ref _ic[65]))) {
Set(GetC(GetC(job_138, "dim", ref _ic[66]), "style", ref _ic[67]), "opacity", ((V)("1")));
}
return default;
}, 0, "", true));
}
if (Truthy(GetC(t_140, "bank", ref _ic[68]))) {
double w_158 = 0;
double h_159 = 0;
V col_160 = default;
w_158 = ((150D + (ToNum(GetC(GetC(job_138, "cfg", ref _ic[69]), "t", ref _ic[70])) * 40D)) * ToNum(s_141));
h_159 = (w_158 * 0.3);
col_160 = GetIdx(GetC(GetC(job_138, "cfg", ref _ic[71]), "tint", ref _ic[72]), 0D);
Set(job_138, "bank", Call(mk_15, V.Undef, GetC(A_139, "el", ref _ic[73]), ((V)(JsStrBuf.Begin().S("width:").V(InvokeC(((V)(w_158)), "toFixed", ref _ic[74], ((V)(0D)))).S("px;height:").V(InvokeC(((V)(h_159)), "toFixed", ref _ic[75], ((V)(0D)))).S("px;border-radius:50%;left:").V(InvokeC(((V)((ToNum(GetC(f_142, "x", ref _ic[76])) - (w_158 / 2D)))), "toFixed", ref _ic[77], ((V)(0D)))).S("px;top:").V(InvokeC(((V)((ToNum(GetC(f_142, "y", ref _ic[78])) - (h_159 * 0.6)))), "toFixed", ref _ic[79], ((V)(0D)))).S("px;opacity:0;transition:opacity 3s;background:radial-gradient(closest-side,").V(Call(hexA_13, V.Undef, col_160, GetC(t_140, "bank", ref _ic[80]))).S(" 0%,").V(Call(hexA_13, V.Undef, col_160, ((V)((ToNum(GetC(t_140, "bank", ref _ic[81])) * 0.7))))).S(" 45%,").V(Call(hexA_13, V.Undef, col_160, ((V)(0D)))).S(" 100%);").End()))));
InvokeC(GetC(job_138, "bank", ref _ic[82]), "animate", ref _ic[83], Arr(NewObj(1).Put("transform", ((V)("translateX(-4%) scale(1,1)"))).V, NewObj(1).Put("transform", ((V)("translateX(4%) scale(1.14,1.08)"))).V), NewObj(4).Put("duration", ((V)(5200D))).Put("direction", ((V)("alternate"))).Put("iterations", ((V)(double.PositiveInfinity))).Put("easing", ((V)("ease-in-out"))).V);
Call(G("requestAnimationFrame"), V.Undef, Fn((V _arrowThis174, int _argc168, V _a170, V _a171, V _a172, V _a173, V[] _rest169) => {
if (Truthy(GetC(job_138, "bank", ref _ic[87]))) {
Set(GetC(GetC(job_138, "bank", ref _ic[88]), "style", ref _ic[89]), "opacity", ((V)("1")));
}
return default;
}, 0, "", true));
}
return default;
}, 2, "layers", false);
fadeOut_23 = Fn((V _self175, int _argc176, V el_182, V ms_183, V _a180, V _a181, V[] _rest177) => {
if (_self175.IsNullish) _self175 = GlobalV;
if (!(Truthy(el_182))) {
return default;
}
Set(GetC(el_182, "style", ref _ic[90]), "transition", ((V)(JsStrBuf.Begin().S("opacity ").V(ms_183).S("ms ease-in").End())));
Set(GetC(el_182, "style", ref _ic[91]), "opacity", ((V)("0")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis197, int _argc191, V _a193, V _a194, V _a195, V _a196, V[] _rest192) => {
return InvokeC(el_182, "remove", ref _ic[93]);
}, 0, "", true), Add(ms_183, ((V)(80D))));
return default;
}, 2, "fadeOut", false);
start_24 = Fn((V _self198, int _argc199, V key_205, V getA_206, V cfg_207, V _a204, V[] _rest200) => {
V T_208 = default;
V job_209 = default;
V A0_210 = default;
if (_self198.IsNullish) _self198 = GlobalV;
Call(stop_25, V.Undef, key_205, (true ? V.True : V.False));
T_208 = (GetIdx(TIER_8, Max(1D, Min(5D, ((double)(ToInt32(ToNum(GetC(cfg_207, "t", ref _ic[94]))) | ToInt32(0D)))))) is var _t211 && Truthy(_t211) ? _t211 : GetIdx(TIER_8, 2D));
job_209 = NewObj(8).Put("key", key_205).Put("getA", getA_206).Put("cfg", Object_assign(NewObj(0).V, cfg_207, NewObj(2).Put("tint", (Truthy((GetC(cfg_207, "tint", ref _ic[96]) is var _t212 && !Truthy(_t212) ? _t212 : GetC(GetC(cfg_207, "tint", ref _ic[97]), "length", ref _ic[98]))) ? GetC(cfg_207, "tint", ref _ic[95]) : Arr(((V)("#f4f6fa"))))).Put("style", (GetC(cfg_207, "style", ref _ic[99]) is var _t213 && Truthy(_t213) ? _t213 : ((V)("jet")))).V)).Put("T", T_208).Put("acc", ((V)(0D))).Put("bacc", ((V)(0D))).Put("t0", InvokeC(G("performance"), "now", ref _ic[100])).Put("miss", ((V)(0D))).V;
A0_210 = Call(getA_206, V.Undef);
if (!(Truthy(A0_210))) {
return (false ? V.True : V.False);
}
Call(layers_22, V.Undef, job_209, A0_210);
Set(job_209, "iv", Call(G("setInterval"), V.Undef, Fn((V _arrowThis236, int _argc230, V _a232, V _a233, V _a234, V _a235, V[] _rest231) => {
V A_221 = default;
double el_222 = 0;
V rate_223 = default;
V now_224 = default;
double dt_225 = 0;
A_221 = Call(getA_206, V.Undef);
if ((!(Truthy(A_221)) || !(Truthy(GetC(GetC(A_221, "el", ref _ic[119]), "isConnected", ref _ic[120]))))) {
if ((IncM(job_209, "miss", 1D, true) > 4D)) {
Call(stop_25, V.Undef, key_205, (true ? V.True : V.False));
}
return default;
}
Set(job_209, "miss", ((V)(0D)));
el_222 = ((ToNum(InvokeC(G("performance"), "now", ref _ic[121])) - ToNum(GetC(job_209, "t0", ref _ic[122]))) / 1000D);
rate_223 = GetC(T_208, "rate", ref _ic[123]);
if (SEqS(GetC(GetC(job_209, "cfg", ref _ic[124]), "style", ref _ic[125]), "up")) {
double ph_226 = 0;
ph_226 = (el_222 % 2.4);
rate_223 = ((V)(((ph_226 < 0.7) ? (ToNum(GetC(T_208, "rate", ref _ic[126])) * 3.2) : (ToNum(GetC(T_208, "rate", ref _ic[127])) * 0.12))));
if (Truthy(((GetC(A_221, "cf", ref _ic[128]) is var _t237 && !Truthy(_t237) ? _t237 : ((ph_226 < 0.1) ? V.True : V.False)) is var _t238 && !Truthy(_t238) ? _t238 : (!(Truthy(GetC(job_209, "cfDone", ref _ic[129]))) ? V.True : V.False)))) {
Set(job_209, "cfDone", ((V)(1D)));
Call(confetti_21, V.Undef, job_209, A_221);
}
if ((ph_226 > 0.2)) {
Set(job_209, "cfDone", ((V)(0D)));
}
}
if (Truthy(Call(busy_16, V.Undef, GetC(A_221, "el", ref _ic[130])))) {
return default;
}
now_224 = InvokeC(G("performance"), "now", ref _ic[131]);
dt_225 = Min(0.5, ((ToNum(now_224) - ToNum((GetC(job_209, "last", ref _ic[132]) is var _t239 && Truthy(_t239) ? _t239 : ((V)((ToNum(now_224) - 100D)))))) / 1000D));
Set(job_209, "last", now_224);
OpSet(job_209, "acc", 0, ((V)((ToNum(rate_223) * dt_225))));
while (GeN(GetC(job_209, "acc", ref _ic[133]), 1D)) {
OpSet(job_209, "acc", 1, ((V)(1D)));
Call(puff_18, V.Undef, job_209, A_221);
}
OpSet(job_209, "bacc", 0, ((V)((ToNum(GetC(T_208, "bub", ref _ic[134])) * dt_225))));
while (GeN(GetC(job_209, "bacc", ref _ic[135]), 1D)) {
OpSet(job_209, "bacc", 1, ((V)(1D)));
Call(bubble_19, V.Undef, job_209, A_221, (GtN(GetC(cfg_207, "t", ref _ic[136]), 1D) ? V.True : V.False));
}
return default;
}, 0, "", true), ((V)(100D))));
InvokeC(ON_9, "set", ref _ic[137], key_205, job_209);
return (true ? V.True : V.False);
return default;
}, 3, "start", false);
stop_25 = Fn((V _self240, int _argc241, V key_247, V quick_248, V _a245, V _a246, V[] _rest242) => {
V job_249 = default;
double ms_250 = 0;
if (_self240.IsNullish) _self240 = GlobalV;
job_249 = InvokeC(ON_9, "get", ref _ic[138], key_247);
if (!(Truthy(job_249))) {
return default;
}
Call(G("clearInterval"), V.Undef, GetC(job_249, "iv", ref _ic[140]));
InvokeC(ON_9, "delete", ref _ic[141], key_247);
ms_250 = (Truthy(quick_248) ? 300D : Round((ToNum(GetC(GetC(job_249, "T", ref _ic[142]), "linger", ref _ic[143])) * 1000D)));
Call(fadeOut_23, V.Undef, GetC(job_249, "bank", ref _ic[144]), ((V)(ms_250)));
Call(fadeOut_23, V.Undef, GetC(job_249, "dim", ref _ic[145]), ((V)(Max(600D, (ms_250 * 0.7)))));
return default;
}, 2, "stop", false);
toggle_26 = Fn((V _self251, int _argc252, V key_258, V getA_259, V cfg_260, V _a257, V[] _rest253) => {
if (_self251.IsNullish) _self251 = GlobalV;
if (Truthy(InvokeC(ON_9, "has", ref _ic[146], key_258))) {
Call(stop_25, V.Undef, key_258);
return (false ? V.True : V.False);
}
return Call(start_24, V.Undef, key_258, getA_259, cfg_260);
return default;
}, 3, "toggle", false);
if (Truthy(GetC(G("window"), "ClubFog", ref _ic[147]))) {
return default;
}
TIER_8 = NewObj(5).Put("1", NewObj(9).Put("rate", ((V)(0D))).Put("size", Arr(((V)(0D)), ((V)(0D)))).Put("life", ((V)(4.6))).Put("op", ((V)(0D))).Put("spd", ((V)(0D))).Put("bank", ((V)(0D))).Put("linger", ((V)(0.4))).Put("dim", ((V)(0D))).Put("bub", ((V)(6D))).V).Put("2", NewObj(9).Put("rate", ((V)(4D))).Put("size", Arr(((V)(24D)), ((V)(42D)))).Put("life", ((V)(3.6))).Put("op", ((V)(0.5))).Put("spd", ((V)(70D))).Put("bank", ((V)(0D))).Put("linger", ((V)(1.2))).Put("dim", ((V)(0.1))).Put("bub", ((V)(0D))).V).Put("3", NewObj(9).Put("rate", ((V)(7D))).Put("size", Arr(((V)(34D)), ((V)(62D)))).Put("life", ((V)(6D))).Put("op", ((V)(0.56))).Put("spd", ((V)(52D))).Put("bank", ((V)(0.32))).Put("linger", ((V)(6D))).Put("dim", ((V)(0.18))).Put("bub", ((V)(0D))).V).Put("4", NewObj(9).Put("rate", ((V)(10D))).Put("size", Arr(((V)(42D)), ((V)(80D)))).Put("life", ((V)(7.6))).Put("op", ((V)(0.62))).Put("spd", ((V)(48D))).Put("bank", ((V)(0.44))).Put("linger", ((V)(9D))).Put("dim", ((V)(0.24))).Put("bub", ((V)(0D))).V).Put("5", NewObj(9).Put("rate", ((V)(14D))).Put("size", Arr(((V)(56D)), ((V)(104D)))).Put("life", ((V)(10.5))).Put("op", ((V)(0.7))).Put("spd", ((V)(38D))).Put("bank", ((V)(0.56))).Put("linger", ((V)(14D))).Put("dim", ((V)(0.3))).Put("bub", ((V)(3D))).V).V;
ON_9 = New(G("Map"));
CAP_10 = 170D;
R_11 = Fn((V _arrowThis269, int _argc261, V a_267, V b_268, V _a265, V _a266, V[] _rest262) => {
return Add(a_267, ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[148])) * (ToNum(b_268) - ToNum(a_267))))));
}, 2, "", true);
pick_12 = Fn((V _arrowThis277, int _argc270, V a_276, V _a273, V _a274, V _a275, V[] _rest271) => {
return GetIdx(a_276, System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[149])) * ToNum(GetC(a_276, "length", ref _ic[150])))));
}, 1, "", true);
hexA_13 = Fn((V _arrowThis286, int _argc278, V h_284, V a_285, V _a282, V _a283, V[] _rest279) => {
double n_287 = 0;
n_287 = ParseInt(InvokeC(h_284, "slice", ref _ic[151], ((V)(1D))), ((V)(16D)));
return ((V)(JsStrBuf.Begin().S("rgba(").N(((double)(ToInt32(((double)(ToInt32(n_287) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D)))).S(",").N(((double)(ToInt32(((double)(ToInt32(n_287) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D)))).S(",").N(((double)(ToInt32(n_287) & ToInt32(255D)))).S(",").V(InvokeC(a_285, "toFixed", ref _ic[152], ((V)(3D)))).S(")").End()));
return default;
}, 2, "", true);
tr_14 = Fn((V _arrowThis298, int _argc288, V x_294, V y_295, V s_296, V r_297, V[] _rest289) => {
return ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_294, "toFixed", ref _ic[153], ((V)(1D)))).S("px,").V(InvokeC(y_295, "toFixed", ref _ic[154], ((V)(1D)))).S("px) scale(").V(InvokeC(s_296, "toFixed", ref _ic[155], ((V)(3D)))).S(")").S((Truthy(r_297) ? JsStrBuf.Begin().S(" rotate(").V(InvokeC(r_297, "toFixed", ref _ic[156], ((V)(0D)))).S("deg)").End() : "")).End()));
}, 4, "", true);
mk_15 = Fn((V _arrowThis307, int _argc299, V box_305, V css_306, V _a303, V _a304, V[] _rest300) => {
V d_308 = default;
d_308 = InvokeC(G("document"), "createElement", ref _ic[157], ((V)("div")));
Set(d_308, "className", ((V)("cfog")));
Set(GetC(d_308, "style", ref _ic[158]), "cssText", ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;pointer-events:none;will-change:transform,opacity;").V(css_306).End())));
InvokeC(box_305, "appendChild", ref _ic[159], d_308);
return d_308;
return default;
}, 2, "", true);
busy_16 = Fn((V _arrowThis316, int _argc309, V box_315, V _a312, V _a313, V _a314, V[] _rest310) => {
return (GtN(GetC(box_315, "childElementCount", ref _ic[160]), CAP_10) ? V.True : V.False);
}, 1, "", true);
run_17 = Fn((V _arrowThis327, int _argc317, V el_323, V k_324, V ms_325, V ease_326, V[] _rest318) => {
V a_328 = default;
a_328 = InvokeC(el_323, "animate", ref _ic[161], k_324, NewObj(3).Put("duration", ms_325).Put("easing", (ease_326 is var _t329 && Truthy(_t329) ? _t329 : ((V)("cubic-bezier(0.22,0.6,0.35,1)")))).Put("fill", ((V)("forwards"))).V);
Set(a_328, "onfinish", Fn((V _arrowThis336, int _argc330, V _a332, V _a333, V _a334, V _a335, V[] _rest331) => {
return InvokeC(el_323, "remove", ref _ic[162]);
}, 0, "", true));
return a_328;
return default;
}, 4, "", true);
CONF_20 = Arr(((V)("#ff4f6a")), ((V)("#ffd84f")), ((V)("#3ff0ff")), ((V)("#7dff6a")), ((V)("#b04bff")), ((V)("#ffffff")), ((V)("#ff9d3c")));
Set(G("window"), "ClubFog", NewObj(6).Put("toggle", toggle_26).Put("start", start_24).Put("stop", stop_25).Put("isOn", Fn((V _arrowThis344, int _argc337, V k_343, V _a340, V _a341, V _a342, V[] _rest338) => {
return InvokeC(ON_9, "has", ref _ic[163], k_343);
}, 1, "isOn", true)).Put("stopAll", Fn((V _arrowThis352, int _argc345, V pre_351, V _a348, V _a349, V _a350, V[] _rest346) => {
return InvokeC(new ArrBuilder().Spread(InvokeC(ON_9, "keys", ref _ic[165])).V, "forEach", ref _ic[166], Fn((V _arrowThis360, int _argc353, V k_359, V _a356, V _a357, V _a358, V[] _rest354) => {
if (Truthy(((!(Truthy(pre_351)) ? V.True : V.False) is var _t361 && Truthy(_t361) ? _t361 : InvokeC(k_359, "startsWith", ref _ic[164], pre_351)))) {
Call(stop_25, V.Undef, k_359, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
}, 1, "stopAll", true)).Put("TIER", TIER_8).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
