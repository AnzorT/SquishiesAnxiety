// movies-kit.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movies_kit_js
    {

        // mtof (movies-kit.js:82), called directly
        static double H424(double m_425) { return (440D * Pow(2D, ((m_425 - 69D) / 12D))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(134);
_mc = NewMC(90);
_sh = new Shape[60];
_ln = new string[][] {
new string[] { "x", "y", "v", "r", "sx", "sy", "k", "o", "gy" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "x", "y", "v", "r" },
new string[] { "x", "y", "v", "r", "sx", "sy" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "x", "y", "r" },
new string[] { "rgb", "lit" },
new string[] { "root", "upd" },
new string[] { "type", "vol", "at" },
new string[] { "vol", "at" },
new string[] { "type", "vol", "at" },
new string[] { "vol", "at" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "type", "vol", "at" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "vol", "at", "sus" },
new string[] { "to", "slide", "vol", "at", "sus", "vib" },
new string[] { "vol" },
new string[] { "vol" },
new string[] { "type", "lp", "vol", "at" },
new string[] { "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "to", "vol", "type" },
new string[] { "f", "vol" },
new string[] { "ft", "f", "q", "vol" },
new string[] { "f", "vol" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "fTo", "vol" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "ft", "f", "vol" },
new string[] { "ft", "f", "fTo", "q", "vol", "at" },
new string[] { "ft", "f", "fTo", "vol", "at" },
new string[] { "to", "slide", "vol", "type" },
new string[] { "to", "slide", "type", "lp", "vol", "at" },
new string[] { "to", "slide", "type", "vol", "vib" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "fTo", "q", "vol", "at" },
new string[] { "to", "slide", "vol" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "to", "slide", "vol", "at" },
new string[] { "ft", "f", "vol", "at", "sus" },
new string[] { "f", "vol", "at" },
new string[] { "to", "slide", "type", "lp", "vol" },
new string[] { "to", "slide", "vol" },
new string[] { "type", "lp", "vol", "at", "sus", "vib" },
new string[] { "to", "slide", "type", "vol", "at" },
new string[] { "ft", "f", "fTo", "vol" },
new string[] { "lin", "in", "out", "io", "back" },
new string[] { "cl", "lerp", "E", "P", "kf", "win", "el", "D", "show", "put", "rnd", "art", "SPIN", "actor", "pose", "go", "dance", "bub", "lines", "parts", "stars", "rain", "lightning", "glow", "film", "snd", "mtof" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
MC[] _mc864 = _mc;
IC[] _ic863 = _ic;
V cl_8 = default;
V lerp_9 = default;
V E_10 = default;
V P_11 = default;
V kf_12 = default;
V win_13 = default;
V el_14 = default;
V D_15 = default;
V show_16 = default;
V put_17 = default;
V rnd_18 = default;
V art_19 = default;
V SPIN_20 = default;
V actor_21 = default;
V pose_22 = default;
V go_23 = default;
V dance_24 = default;
V bub_25 = default;
V lines_26 = default;
V parts_27 = default;
V stars_28 = default;
V rain_29 = default;
V lightning_30 = default;
V glow_31 = default;
V film_32 = default;
V mtof_33 = default;
V snd_34 = default;
if (_self1.IsNullish) _self1 = GlobalV;
el_14 = Fn((V _self35, int _argc36, V tag_42, V css_43, V p_44, V html_45, V[] _rest37) => {
MC[] _mc48 = _mc;
IC[] _ic47 = _ic;
V n_46 = default;
if (_self35.IsNullish) _self35 = GlobalV;
n_46 = InvokeC(GV("document", ref _ic47[0]), "createElement", ref _mc48[0], tag_42);
if (Truthy(css_43)) {
SetC(GetC(n_46, "style", ref _ic47[1]), "cssText", css_43, ref _ic47[2]);
}
if (!html_45.IsNullish) {
SetC(n_46, "innerHTML", html_45, ref _ic47[3]);
}
if (Truthy(p_44)) {
InvokeC(p_44, "appendChild", ref _mc48[1], n_46);
}
return n_46;
return default;
}, 4, "el", false);
actor_21 = Fn((V _self49, int _argc50, V p_56, V k_57, V _a54, V _a55, V[] _rest51) => {
MC[] _mc73 = _mc;
IC[] _ic62 = _ic;
V sd_60 = default;
V n_61 = default;
V w_59 = default;
if (_self49.IsNullish) _self49 = GlobalV;
{ V _t58 = _a54; if (_t58.IsUndef) _t58 = ((V)(58D));
w_59 = _t58; }
sd_60 = Call(D_15, V.Undef, p_56, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((ToNum(w_59) * 0.72)).S("px;height:").N((ToNum(w_59) * 0.12)).S("px;border-radius:50%;background:rgba(10,8,30,0.3);display:none;").End())));
n_61 = Call(el_14, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_59).S("px;height:").V(w_59).S("px;transform-origin:50% 94%;display:none;").End())), p_56);
SetC(n_61, "alt", ((V)("")), ref _ic62[4]);
SetC(n_61, "draggable", (false ? V.True : V.False), ref _ic62[5]);
SetC(n_61, "_k", k_57, ref _ic62[6]);
SetC(n_61, "_w", w_59, ref _ic62[7]);
SetC(n_61, "_v", ((V)("")), ref _ic62[8]);
SetC(n_61, "_sd", sd_60, ref _ic62[9]);
InvokeC(SPIN_20, "forEach", ref _mc73[2], Fn((V _arrowThis70, int _argc63, V v_69, V _a66, V _a67, V _a68, V[] _rest64) => {
IC[] _ic72 = _ic;
V i_71 = default;
i_71 = New(GV("Image", ref _ic72[10]));
SetC(i_71, "src", Call(art_19, V.Undef, k_57, v_69), ref _ic72[11]);
return default;
}, 1, "", true));
return n_61;
return default;
}, 3, "actor", false);
pose_22 = Fn((V _self74, int _argc75, V n_81, V s_82, V _a79, V _a80, V[] _rest76) => {
MC[] _mc94 = _mc;
IC[] _ic90 = _ic;
V v_83 = default;
V w_84 = default;
V k_85 = default;
double ra_86 = 0;
double ly_87 = 0;
V gy_88 = default;
double q_89 = 0;
if (_self74.IsNullish) _self74 = GlobalV;
if (!(Truthy(s_82))) {
Call(show_16, V.Undef, n_81, (false ? V.True : V.False));
Call(show_16, V.Undef, GetC(n_81, "_sd", ref _ic90[12]), (false ? V.True : V.False));
return default;
}
v_83 = (GetC(s_82, "v", ref _ic90[13]) is var _t91 && Truthy(_t91) ? _t91 : ((V)("front")));
if (!SEq(GetC(n_81, "_v", ref _ic90[14]), v_83)) {
SetC(n_81, "_v", v_83, ref _ic90[15]);
SetC(n_81, "src", Call(art_19, V.Undef, GetC(n_81, "_k", ref _ic90[16]), v_83), ref _ic90[17]);
}
w_84 = GetC(n_81, "_w", ref _ic90[18]);
k_85 = (GetC(s_82, "k", ref _ic90[19]) is var _t92 && Truthy(_t92) ? _t92 : ((V)(1D)));
ra_86 = ((Min(90D, System.Math.Abs(ToNum((GetC(s_82, "r", ref _ic90[20]) is var _t93 && Truthy(_t93) ? _t93 : ((V)(0D)))))) * System.Math.PI) / 180D);
ly_87 = (((Pow(FdLibm.Sin(ra_86), 2D) * ToNum(w_84)) * 0.4) * ToNum(k_85));
Call(show_16, V.Undef, n_81, (true ? V.True : V.False));
SetC(GetC(n_81, "style", ref _ic90[23]), "opacity", (GetC(s_82, "o", ref _ic90[22]).IsNullish ? ((V)("1")) : InvokeC(GetC(s_82, "o", ref _ic90[21]), "toFixed", ref _mc94[3], ((V)(3D)))), ref _ic90[24]);
SetC(GetC(n_81, "style", ref _ic90[26]), "filter", (GetC(s_82, "f", ref _ic90[25]) is var _t95 && Truthy(_t95) ? _t95 : ((V)(""))), ref _ic90[27]);
SetC(GetC(n_81, "style", ref _ic90[33]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(s_82, "x", ref _ic90[28])) - (ToNum(w_84) / 2D)))), "toFixed", ref _mc94[4], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(s_82, "y", ref _ic90[29])) - ly_87) - (ToNum(w_84) * 0.94)))), "toFixed", ref _mc94[5], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(s_82, "r", ref _ic90[30]) is var _t96 && Truthy(_t96) ? _t96 : ((V)(0D))), "toFixed", ref _mc94[6], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)((ToNum((GetC(s_82, "sx", ref _ic90[31]) is var _t97 && Truthy(_t97) ? _t97 : ((V)(1D)))) * ToNum(k_85)))), "toFixed", ref _mc94[7], ((V)(3D)))).S(",").V(InvokeC(((V)((ToNum((GetC(s_82, "sy", ref _ic90[32]) is var _t98 && Truthy(_t98) ? _t98 : ((V)(1D)))) * ToNum(k_85)))), "toFixed", ref _mc94[8], ((V)(3D)))).S(")").End())), ref _ic90[34]);
if (SEq(GetC(s_82, "sh", ref _ic90[35]), (false ? V.True : V.False))) {
Call(show_16, V.Undef, GetC(n_81, "_sd", ref _ic90[36]), (false ? V.True : V.False));
return default;
}
gy_88 = (GetC(s_82, "gy", ref _ic90[39]).IsNullish ? GetC(s_82, "y", ref _ic90[37]) : GetC(s_82, "gy", ref _ic90[38]));
q_89 = (1D - (ToNum(Call(cl_8, V.Undef, ((V)(((ToNum(gy_88) - ToNum(GetC(s_82, "y", ref _ic90[40]))) / 50D))))) * 0.6));
Call(put_17, V.Undef, GetC(n_81, "_sd", ref _ic90[41]), GetC(s_82, "x", ref _ic90[42]), Add(gy_88, ((V)(1D))), ((V)((ToNum(k_85) * q_89))), ((V)(0D)), ((V)(((ToNum((GetC(s_82, "o", ref _ic90[44]).IsNullish ? ((V)(1D)) : GetC(s_82, "o", ref _ic90[43]))) * 0.9) * q_89))));
return default;
}, 2, "pose", false);
go_23 = Fn((V _self99, int _argc100, V t_106, V K_107, V _a104, V _a105, V[] _rest101) => {
MC[] _mc134 = _mc;
IC[] _ic128 = _ic;
double i_110 = 0;
V A_111 = default;
V B_112 = default;
V o_113 = default;
V u_114 = default;
V m_115 = default;
V ya_116 = default;
V yb_117 = default;
V mv_118 = default;
double dir_119 = 0;
V e_120 = default;
V x_121 = default;
V y_122 = default;
V r_123 = default;
double sx_124 = 0;
double sy_125 = 0;
V v_126 = default;
V ph_127 = default;
V O_109 = default;
if (_self99.IsNullish) _self99 = GlobalV;
{ V _t108 = _a104; if (_t108.IsUndef) _t108 = NewObj(0).V;
O_109 = _t108; }
if ((Lt(t_106, GetI(GetI(K_107, 0), 0)) || (!GetC(O_109, "gone", ref _ic128[45]).IsNullish && Ge(t_106, GetC(O_109, "gone", ref _ic128[46]))))) {
return V.Null;
}
i_110 = 0D;
while (((i_110 < (ToNum(GetLen(K_107)) - 1D)) && Ge(t_106, GetI(GetIdx(K_107, (i_110 + 1D)), 0)))) {
i_110++;
}
A_111 = GetIdx(K_107, i_110);
B_112 = (GetIdx(K_107, (i_110 + 1D)) is var _t129 && Truthy(_t129) ? _t129 : A_111);
o_113 = Object_assign(NewObj(0).V, O_109, (GetI(A_111, 3) is var _t130 && Truthy(_t130) ? _t130 : NewObj(0).V));
u_114 = (SEq(B_112, A_111) ? ((V)(1D)) : Call(cl_8, V.Undef, ((V)(((ToNum(t_106) - ToNum(GetI(A_111, 0))) / (ToNum(GetI(B_112, 0)) - ToNum(GetI(A_111, 0))))))));
m_115 = (GetC(o_113, "m", ref _ic128[47]) is var _t131 && Truthy(_t131) ? _t131 : ((V)("walk")));
ya_116 = (GetI(A_111, 2).IsNullish ? (GetC(O_109, "y", ref _ic128[48]) is var _t132 && !_t132.IsNullish ? _t132 : ((V)(150D))) : GetI(A_111, 2));
yb_117 = (GetI(B_112, 2).IsNullish ? (GetC(O_109, "y", ref _ic128[49]) is var _t133 && !_t133.IsNullish ? _t133 : ((V)(150D))) : GetI(B_112, 2));
mv_118 = (((System.Math.Abs((ToNum(GetI(B_112, 1)) - ToNum(GetI(A_111, 1)))) > 1D) && LtN(u_114, 1D)) ? V.True : V.False);
dir_119 = (Gt(GetI(B_112, 1), GetI(A_111, 1)) ? 1D : (-1D));
e_120 = ((SEqS(m_115, "walk") || SEqS(m_115, "run")) ? u_114 : InvokeC(E_10, "io", ref _mc134[9], u_114));
x_121 = Call(lerp_9, V.Undef, GetI(A_111, 1), GetI(B_112, 1), e_120);
y_122 = Call(lerp_9, V.Undef, ya_116, yb_117, e_120);
r_123 = (GetC(o_113, "r", ref _ic128[50]) is var _t135 && Truthy(_t135) ? _t135 : ((V)(0D)));
sx_124 = 1D;
sy_125 = 1D;
v_126 = (GetC(o_113, "v", ref _ic128[51]) is var _t138 && Truthy(_t138) ? _t138 : (Truthy((mv_118 is var _t137 && !Truthy(_t137) ? _t137 : (!SEqS(m_115, "still") ? V.True : V.False))) ? ((V)(((dir_119 > 0D) ? "right" : "left"))) : (GetC(O_109, "f", ref _ic128[52]) is var _t136 && Truthy(_t136) ? _t136 : ((V)("front")))));
ph_127 = Add(((V)((ToNum(t_106) * (SEqS(m_115, "run") ? 19D : 10D)))), (GetC(O_109, "ph", ref _ic128[53]) is var _t139 && Truthy(_t139) ? _t139 : ((V)(0D))));
if (Truthy((mv_118 is var _t140 && !Truthy(_t140) ? _t140 : (SEqS(m_115, "walk") ? V.True : V.False)))) {
y_122 = ((V)((ToNum(y_122) - (System.Math.Abs(FdLibm.Sin(ToNum(ph_127))) * 2.4))));
r_123 = Add(r_123, ((V)((FdLibm.Sin(ToNum(ph_127)) * 3D))));
} else {
if (Truthy((mv_118 is var _t141 && !Truthy(_t141) ? _t141 : (SEqS(m_115, "run") ? V.True : V.False)))) {
y_122 = ((V)((ToNum(y_122) - (System.Math.Abs(FdLibm.Sin(ToNum(ph_127))) * 5D))));
r_123 = Add(r_123, ((V)(((dir_119 * 8D) + (FdLibm.Sin(ToNum(ph_127)) * 2D)))));
} else {
if ((SEqS(m_115, "hop") && !SEq(B_112, A_111))) {
V h_142 = default;
double q_143 = 0;
h_142 = (GetC(o_113, "h", ref _ic128[54]) is var _t144 && Truthy(_t144) ? _t144 : ((V)(14D)));
y_122 = ((V)((ToNum(y_122) - (FdLibm.Sin((System.Math.PI * ToNum(u_114))) * ToNum(h_142)))));
q_143 = (LtN(u_114, 0.12) ? (1D - (ToNum(u_114) / 0.12)) : (GtN(u_114, 0.88) ? ((ToNum(u_114) - 0.88) / 0.12) : 0D));
sx_124 = (1D + (0.08 * q_143));
sy_125 = (1D - (0.1 * q_143));
}
}
}
if (SEqS(m_115, "float")) {
y_122 = Add(y_122, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_106) * 2.4))), (GetC(O_109, "ph", ref _ic128[55]) is var _t145 && Truthy(_t145) ? _t145 : ((V)(0D)))))) * 3D))));
r_123 = Add(r_123, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_106) * 1.7))), (GetC(O_109, "ph", ref _ic128[56]) is var _t146 && Truthy(_t146) ? _t146 : ((V)(0D)))))) * 3D) + (Truthy(mv_118) ? (dir_119 * 6D) : 0D)))));
} else {
if (!(Truthy(mv_118))) {
double b_147 = 0;
b_147 = FdLibm.Sin(ToNum(Add(((V)((ToNum(t_106) * 3D))), (GetC(O_109, "ph", ref _ic128[57]) is var _t148 && Truthy(_t148) ? _t148 : ((V)(0D))))));
sy_125 = (sy_125 * (1D + (0.014 * b_147)));
sx_124 = (sx_124 * (1D - (0.01 * b_147)));
}
}
return Lit(ref _sh[0], _ln[0], x_121, y_122, v_126, r_123, ((V)(sx_124)), ((V)(sy_125)), GetC(o_113, "k", ref _ic128[58]), GetC(o_113, "o", ref _ic128[59]), ((SEqS(m_115, "float") || SEqS(m_115, "hop")) ? (GetC(o_113, "gy", ref _ic128[60]) is var _t150 && !_t150.IsNullish ? _t150 : (GetC(O_109, "gy", ref _ic128[61]) is var _t149 && !_t149.IsNullish ? _t149 : ((V)(Max(ToNum(ya_116), ToNum(yb_117)))))) : V.Undef));
return default;
}, 3, "go", false);
dance_24 = Fn((V _self151, int _argc152, V t_158, V x_159, V y_160, V st_161, V[] _rest153) => {
V b_166 = default;
double n_167 = 0;
double f_168 = 0;
double hp_169 = 0;
double sq_170 = 0;
double s_171 = 0;
V B_163 = default;
V ph_165 = default;
if (_self151.IsNullish) _self151 = GlobalV;
{ V _t162 = (_argc152 > 4 ? _rest153[0] : V.Undef); if (_t162.IsUndef) _t162 = ((V)(0.5));
B_163 = _t162; }
{ V _t164 = (_argc152 > 5 ? _rest153[1] : V.Undef); if (_t164.IsUndef) _t164 = ((V)(0D));
ph_165 = _t164; }
b_166 = Add(((V)((ToNum(t_158) / ToNum(B_163)))), ph_165);
n_167 = System.Math.Floor(ToNum(b_166));
f_168 = (ToNum(b_166) - n_167);
hp_169 = FdLibm.Sin((System.Math.PI * f_168));
sq_170 = FdLibm.Exp(((-f_168) * 8D));
s_171 = (NumTruthy((n_167 % 2D)) ? 1D : (-1D));
{
V _sw172 = st_161; int _c173 = -1;
if (SEq(_sw172, ((V)("sway")))) _c173 = 0;
else if (SEq(_sw172, ((V)("spin")))) _c173 = 1;
else if (SEq(_sw172, ((V)("shuffle")))) _c173 = 2;
else if (SEq(_sw172, ((V)("twirl")))) _c173 = 3;
else if (SEq(_sw172, ((V)("jump")))) _c173 = 4;
else if (SEq(_sw172, ((V)("wave")))) _c173 = 5;
if (_c173 < 0) _c173 = 6;
switch (_c173) {
case 0: {

return Lit(ref _sh[1], _ln[1], Add(x_159, ((V)((FdLibm.Sin(((ToNum(b_166) * System.Math.PI) / 2D)) * 6D)))), ((V)((ToNum(y_160) - (hp_169 * 2D)))), ((V)("front")), ((V)((FdLibm.Sin(((ToNum(b_166) * System.Math.PI) / 2D)) * 10D))), ((V)((1D + (0.05 * sq_170)))), ((V)((1D - (0.05 * sq_170)))));
}
goto case 1;
case 1: {

return Lit(ref _sh[2], _ln[2], x_159, ((V)((ToNum(y_160) - (hp_169 * 10D)))), GetIdx(SPIN_20, (n_167 % 4D)), ((V)(0D)), ((V)((1D + (0.06 * sq_170)))), ((V)((1D - (0.07 * sq_170)))));
}
goto case 2;
case 2: {

{
double q_174 = 0;
q_174 = (NumTruthy((System.Math.Floor((n_167 / 2D)) % 2D)) ? 1D : (-1D));
return Lit(ref _sh[3], _ln[3], Add(x_159, ((V)(((q_174 * 10D) * FdLibm.Sin((System.Math.PI * ((ToNum(b_166) / 2D) % 1D))))))), ((V)((ToNum(y_160) - (hp_169 * 3D)))), ((V)(((q_174 > 0D) ? "right" : "left"))), ((V)((q_174 * 5D))));
}
}
goto case 3;
case 3: {

return Lit(ref _sh[4], _ln[4], x_159, ((V)((ToNum(y_160) - (hp_169 * 4D)))), GetIdx(SPIN_20, (System.Math.Floor((ToNum(b_166) * 2D)) % 4D)), ((V)((FdLibm.Sin((ToNum(b_166) * System.Math.PI)) * 6D))));
}
goto case 4;
case 4: {

return Lit(ref _sh[5], _ln[5], x_159, ((V)((ToNum(y_160) - (NumTruthy((n_167 % 2D)) ? (hp_169 * 20D) : (hp_169 * 4D))))), ((V)("front")), ((V)((NumTruthy((n_167 % 2D)) ? ((s_171 * 10D) * hp_169) : 0D))), ((V)((1D + (0.1 * sq_170)))), ((V)((1D - (0.12 * sq_170)))));
}
goto case 5;
case 5: {

return Lit(ref _sh[6], _ln[6], Add(x_159, ((V)((FdLibm.Sin((ToNum(b_166) * System.Math.PI)) * 3D)))), ((V)((ToNum(y_160) - (System.Math.Abs(FdLibm.Sin((ToNum(b_166) * System.Math.PI))) * 6D)))), ((V)("front")), ((V)((FdLibm.Sin((ToNum(b_166) * System.Math.PI)) * 14D))));
}
goto case 6;
case 6: {

return Lit(ref _sh[7], _ln[7], x_159, ((V)((ToNum(y_160) - (hp_169 * 8D)))), ((V)("front")), ((V)(((s_171 * 4D) * hp_169))), ((V)((1D + (0.08 * sq_170)))), ((V)((1D - (0.09 * sq_170)))));
}
break;
}
}
return default;
}, 6, "dance", false);
bub_25 = Fn((V _self175, int _argc176, V p_182, V _a179, V _a180, V _a181, V[] _rest177) => {
V b_185 = default;
V tl_186 = default;
V cur_187 = default;
V z_184 = default;
if (_self175.IsNullish) _self175 = GlobalV;
{ V _t183 = _a179; if (_t183.IsUndef) _t183 = ((V)(30D));
z_184 = _t183; }
b_185 = Call(D_15, V.Undef, p_182, ((V)(JsStrBuf.Begin().S("left:0;top:0;display:none;max-width:168px;padding:4px 8px;border-radius:10px;background:#fffdf6;border:1.5px solid #2a1d3a;font-family:'Fredoka',sans-serif;font-weight:600;font-size:9.5px;line-height:1.2;color:#2a1d3a;text-align:center;white-space:nowrap;z-index:").V(z_184).S(";transform-origin:50% 100%;").End())));
tl_186 = Call(D_15, V.Undef, b_185, ((V)("left:50%;bottom:-6px;width:8px;height:8px;margin-left:-4px;background:#fffdf6;border-right:1.5px solid #2a1d3a;border-bottom:1.5px solid #2a1d3a;transform:rotate(45deg);")));
cur_187 = V.Null;
return Fn((V _arrowThis199, int _argc188, V tx_194, V x_195, V y_196, V _a193, V[] _rest189) => {
MC[] _mc204 = _mc;
IC[] _ic203 = _ic;
V w_200 = default;
V h_201 = default;
V xx_202 = default;
V o_198 = default;
{ V _t197 = _a193; if (_t197.IsUndef) _t197 = ((V)(1D));
o_198 = _t197; }
if ((!(Truthy(tx_194)) || LeN(o_198, 0.01))) {
Call(show_16, V.Undef, b_185, (false ? V.True : V.False));
return default;
}
if (!SEq(cur_187, tx_194)) {
cur_187 = tx_194;
SetC(GetC(b_185, "style", ref _ic203[62]), "whiteSpace", ((V)((GtN(GetLen(tx_194), 30D) ? "normal" : "nowrap"))), ref _ic203[63]);
SetC(GetC(b_185, "style", ref _ic203[64]), "width", ((V)((GtN(GetLen(tx_194), 30D) ? "150px" : ""))), ref _ic203[65]);
if (SEqN(GetC(GetC(b_185, "firstChild", ref _ic203[66]), "nodeType", ref _ic203[67]), 3D)) {
SetC(GetC(b_185, "firstChild", ref _ic203[68]), "nodeValue", tx_194, ref _ic203[69]);
} else {
InvokeC(b_185, "insertBefore", ref _mc204[11], InvokeC(GV("document", ref _ic203[70]), "createTextNode", ref _mc204[10], tx_194), tl_186);
}
}
Call(show_16, V.Undef, b_185, (true ? V.True : V.False));
w_200 = (GetC(b_185, "offsetWidth", ref _ic203[71]) is var _t205 && Truthy(_t205) ? _t205 : ((V)(60D)));
h_201 = (GetC(b_185, "offsetHeight", ref _ic203[72]) is var _t206 && Truthy(_t206) ? _t206 : ((V)(18D)));
xx_202 = Call(cl_8, V.Undef, x_195, ((V)(((ToNum(w_200) / 2D) + 4D))), ((V)((316D - (ToNum(w_200) / 2D)))));
SetC(GetC(tl_186, "style", ref _ic203[73]), "left", ((V)(JsStrBuf.Begin().N((50D + (((ToNum(x_195) - ToNum(xx_202)) / ToNum(w_200)) * 100D))).S("%").End())), ref _ic203[74]);
SetC(GetC(b_185, "style", ref _ic203[75]), "opacity", InvokeC(o_198, "toFixed", ref _mc204[12], ((V)(3D))), ref _ic203[76]);
SetC(GetC(b_185, "style", ref _ic203[77]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(xx_202) - (ToNum(w_200) / 2D)))), "toFixed", ref _mc204[13], ((V)(1D)))).S("px,").V(InvokeC(((V)(((ToNum(y_196) - ToNum(h_201)) - 7D))), "toFixed", ref _mc204[14], ((V)(1D)))).S("px) scale(").V(InvokeC(((V)((0.6 + (0.4 * Min(1D, (ToNum(o_198) * 1.6)))))), "toFixed", ref _mc204[15], ((V)(3D)))).S(")").End())), ref _ic203[78]);
return default;
}, 4, "", true);
return default;
}, 2, "bub", false);
parts_27 = Fn((V _self207, int _argc208, V p_214, V n_215, V css_216, V html_217, V[] _rest209) => {
V N_219 = default;
V f_218 = default;
if (_self207.IsNullish) _self207 = GlobalV;
f_218 = (_argc208 > 4 ? _rest209[0] : V.Undef);
N_219 = Array_from(Lit(ref _sh[8], _ln[8], n_215), Fn((V _arrowThis226, int _argc220, V _a222, V _a223, V _a224, V _a225, V[] _rest221) => {
return Call(D_15, V.Undef, p_214, ((V)(JsStrBuf.Begin().S("left:0;top:0;display:none;").V(css_216).End())), html_217);
}, 0, "", true));
return Fn((V _arrowThis234, int _argc227, V t_233, V _a230, V _a231, V _a232, V[] _rest228) => {
MC[] _mc248 = _mc;
return InvokeC(N_219, "forEach", ref _mc248[16], Fn((V _arrowThis243, int _argc235, V m_241, V i_242, V _a239, V _a240, V[] _rest236) => {
IC[] _ic245 = _ic;
V s_244 = default;
s_244 = Call(f_218, V.Undef, i_242, t_233);
if (!(Truthy(s_244))) {
Call(show_16, V.Undef, m_241, (false ? V.True : V.False));
} else {
Call(put_17, V.Undef, m_241, GetC(s_244, "x", ref _ic245[79]), GetC(s_244, "y", ref _ic245[80]), (GetC(s_244, "k", ref _ic245[81]) is var _t246 && Truthy(_t246) ? _t246 : ((V)(1D))), (GetC(s_244, "r", ref _ic245[82]) is var _t247 && Truthy(_t247) ? _t247 : ((V)(0D))), (GetC(s_244, "o", ref _ic245[84]).IsNullish ? ((V)(1D)) : GetC(s_244, "o", ref _ic245[83])));
}
return default;
}, 2, "", true));
}, 1, "", true);
return default;
}, 5, "parts", false);
stars_28 = Fn((V _self249, int _argc250, V p_256, V n_257, V w_258, V h_259, V[] _rest251) => {
MC[] _mc275 = _mc;
V r_265 = default;
V sh_266 = default;
V seed_260 = default;
V col_262 = default;
V sz_264 = default;
if (_self249.IsNullish) _self249 = GlobalV;
seed_260 = (_argc250 > 4 ? _rest251[0] : V.Undef);
{ V _t261 = (_argc250 > 5 ? _rest251[1] : V.Undef); if (_t261.IsUndef) _t261 = ((V)("#ffffff"));
col_262 = _t261; }
{ V _t263 = (_argc250 > 6 ? _rest251[2] : V.Undef); if (_t263.IsUndef) _t263 = ((V)(1.2));
sz_264 = _t263; }
r_265 = Call(rnd_18, V.Undef, seed_260);
sh_266 = InvokeC(Array_from(Lit(ref _sh[9], _ln[9], n_257), Fn((V _arrowThis273, int _argc267, V _a269, V _a270, V _a271, V _a272, V[] _rest268) => {
MC[] _mc274 = _mc;
return ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Call(r_265, V.Undef)) * ToNum(w_258)))), "toFixed", ref _mc274[17], ((V)(0D)))).S("px ").V(InvokeC(((V)((ToNum(Call(r_265, V.Undef)) * ToNum(h_259)))), "toFixed", ref _mc274[18], ((V)(0D)))).S("px 0 ").V(InvokeC(((V)((LtN(Call(r_265, V.Undef), 0.15) ? (ToNum(sz_264) * 0.6) : 0D))), "toFixed", ref _mc274[19], ((V)(1D)))).S("px ").V(col_262).End()));
}, 0, "", true)), "join", ref _mc275[20], ((V)(",")));
return Call(D_15, V.Undef, p_256, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(sz_264).S("px;height:").V(sz_264).S("px;border-radius:50%;box-shadow:").V(sh_266).S(";").End())));
return default;
}, 7, "stars", false);
rain_29 = Fn((V _self276, int _argc277, V p_283, V n_284, V seed_285, V _a282, V[] _rest278) => {
V r_288 = default;
V q_289 = default;
V col_287 = default;
if (_self276.IsNullish) _self276 = GlobalV;
{ V _t286 = _a282; if (_t286.IsUndef) _t286 = ((V)("rgba(200,220,255,0.5)"));
col_287 = _t286; }
r_288 = Call(rnd_18, V.Undef, seed_285);
q_289 = Array_from(Lit(ref _sh[10], _ln[10], n_284), FnTup((V _arrowThis296, int _argc290, V _a292, V _a293, V _a294, V _a295, V[] _rest291) => {
return new Tup(((V)((ToNum(Call(r_288, V.Undef)) * 360D))), Call(r_288, V.Undef), ((V)((0.7 + (ToNum(Call(r_288, V.Undef)) * 0.6)))));
}, 0, "", true));
return Call(parts_27, V.Undef, p_283, n_284, ((V)(JsStrBuf.Begin().S("width:1px;height:10px;background:").V(col_287).S(";").End())), V.Null, Fn((V _arrowThis305, int _argc297, V i_303, V t_304, V _a301, V _a302, V[] _rest298) => {
V x_306 = default;
V o_307 = default;
V s_308 = default;
double y_309 = 0;
{ V _t310 = GetK(q_289, i_303);
{ V _t311 = ListOf(_t310);
{ V _t312 = GetIdx(_t311, 0D);
x_306 = _t312; }
{ V _t313 = GetIdx(_t311, 1D);
o_307 = _t313; }
{ V _t314 = GetIdx(_t311, 2D);
s_308 = _t314; }
} }
y_309 = (((((ToNum(t_304) * 260D) * ToNum(s_308)) + (ToNum(o_307) * 220D)) % 220D) - 20D);
return Lit(ref _sh[11], _ln[11], ((V)(((ToNum(x_306) - (y_309 * 0.25)) % 330D))), ((V)(y_309)), ((V)(14D)));
return default;
}, 2, "", true));
return default;
}, 4, "rain", false);
film_32 = Fn((V _self315, int _argc316, V S_322, V _a319, V _a320, V _a321, V[] _rest317) => {
MC[] _mc378 = _mc;
IC[] _ic367 = _ic;
V root_325 = default;
V blk_326 = default;
V upd_327 = default;
V o_324 = default;
if (_self315.IsNullish) _self315 = GlobalV;
{ V _t323 = _a319; if (_t323.IsUndef) _t323 = NewObj(0).V;
o_324 = _t323; }
upd_327 = Fn((V _self328, int _argc329, V t_335, V _a332, V _a333, V _a334, V[] _rest330) => {
MC[] _mc358 = _mc;
IC[] _ic361 = _ic;
V act_336 = default;
V r_337 = default;
if (_self328.IsNullish) _self328 = GlobalV;
act_336 = V.Null;
InvokeC(S_322, "forEach", ref _mc358[22], Fn((V _arrowThis345, int _argc338, V s_344, V _a341, V _a342, V _a343, V[] _rest339) => {
MC[] _mc349 = _mc;
IC[] _ic347 = _ic;
V on_346 = default;
on_346 = ((Ge(t_335, GetC(s_344, "a", ref _ic347[85])) && Lt(t_335, GetC(s_344, "b", ref _ic347[86]))) ? V.True : V.False);
if (Truthy((on_346 is var _t348 && !Truthy(_t348) ? _t348 : (!(Truthy(GetC(s_344, "L", ref _ic347[87]))) ? V.True : V.False)))) {
SetC(s_344, "L", Call(D_15, V.Undef, root_325, ((V)("inset:0;overflow:hidden;"))), ref _ic347[88]);
SetC(s_344, "u", (InvokeC(s_344, "mk", ref _mc349[21], GetC(s_344, "L", ref _ic347[89])) is var _t357 && Truthy(_t357) ? _t357 : Fn((V _arrowThis356, int _argc350, V _a352, V _a353, V _a354, V _a355, V[] _rest351) => {

return default;
}, 0, "", true)), ref _ic347[90]);
}
if (Truthy(GetC(s_344, "L", ref _ic347[91]))) {
Call(show_16, V.Undef, GetC(s_344, "L", ref _ic347[92]), on_346);
}
if (Truthy(on_346)) {
act_336 = s_344;
}
return default;
}, 1, "", true));
if (Truthy(act_336)) {
V f_359 = default;
double d_360 = 0;
InvokeC(act_336, "u", ref _mc358[23], ((V)((ToNum(t_335) - ToNum(GetC(act_336, "a", ref _ic361[93]))))), t_335);
f_359 = (GetC(act_336, "fade", ref _ic361[94]) is var _t362 && !_t362.IsNullish ? _t362 : ((V)(0.4)));
d_360 = Min(((ToNum(t_335) - ToNum(GetC(act_336, "a", ref _ic361[95]))) + (SEq(GetC(act_336, "inF", ref _ic361[96]), (false ? V.True : V.False)) ? 9D : 0D)), ((ToNum(GetC(act_336, "b", ref _ic361[97])) - ToNum(t_335)) + (SEq(GetC(act_336, "outF", ref _ic361[98]), (false ? V.True : V.False)) ? 9D : 0D)));
SetC(GetC(blk_326, "style", ref _ic361[99]), "opacity", InvokeC(((V)((GtN(f_359, 0D) ? (1D - ToNum(Call(cl_8, V.Undef, ((V)((d_360 / ToNum(f_359))))))) : 0D))), "toFixed", ref _mc358[24], ((V)(3D))), ref _ic361[100]);
} else {
SetC(GetC(blk_326, "style", ref _ic361[101]), "opacity", ((V)("1")), ref _ic361[102]);
}
r_337 = (Truthy((act_336 is var _t363 && !Truthy(_t363) ? _t363 : GetC(act_336, "lit", ref _ic361[104]))) ? InvokeC(act_336, "lit", ref _mc358[25], ((V)((ToNum(t_335) - ToNum(GetC(act_336, "a", ref _ic361[103])))))) : V.Null);
return Lit(ref _sh[12], _ln[12], (((act_336 is var _t364 && !Truthy(_t364) ? _t364 : GetC(act_336, "rgb", ref _ic361[105])) is var _t365 && Truthy(_t365) ? _t365 : GetC(o_324, "rgb", ref _ic361[106])) is var _t366 && Truthy(_t366) ? _t366 : ((V)("200,210,255"))), ((V)((ToNum((r_337.IsNullish ? ((V)(0.8)) : r_337)) * (1D - ToNum(GetC(GetC(blk_326, "style", ref _ic361[107]), "opacity", ref _ic361[108])))))));
return default;
}, 1, "upd", false);
root_325 = Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:320px;height:180px;overflow:hidden;background:").V((GetC(o_324, "bg", ref _ic367[109]) is var _t368 && Truthy(_t368) ? _t368 : ((V)("#000")))).S(";font-family:'Fredoka',sans-serif;font-weight:600;").End())));
blk_326 = Call(D_15, V.Undef, root_325, ((V)("inset:0;background:#000;opacity:0;z-index:90;pointer-events:none;")));
InvokeC(S_322, "forEach", ref _mc378[26], Fn((V _arrowThis376, int _argc369, V s_375, V _a372, V _a373, V _a374, V[] _rest370) => {
IC[] _ic377 = _ic;
SetC(s_375, "L", V.Null, ref _ic377[110]);
SetC(s_375, "u", V.Null, ref _ic377[111]);
return default;
}, 1, "", true));
return Lit(ref _sh[13], _ln[13], root_325, upd_327);
return default;
}, 2, "film", false);
snd_34 = Fn((V _self379, int _argc380, V Q_386, V _a383, V _a384, V _a385, V[] _rest381) => {
V I_387 = default;
if (_self379.IsNullish) _self379 = GlobalV;
I_387 = NewObj(36).Put("tone", Fn((V _arrowThis398, int _argc388, V t_394, V f_395, V d_396, V o_397, V[] _rest389) => {
MC[] _mc399 = _mc;
return InvokeC(Q_386, "tone", ref _mc399[27], t_394, f_395, d_396, o_397);
}, 4, "tone", true)).Put("noise", Fn((V _arrowThis409, int _argc400, V t_406, V d_407, V o_408, V _a405, V[] _rest401) => {
MC[] _mc410 = _mc;
return InvokeC(Q_386, "noise", ref _mc410[28], t_406, d_407, o_408);
}, 3, "noise", true)).Put("pluck", Fn((V _arrowThis423, int _argc411, V t_417, V m_418, V _a415, V _a416, V[] _rest412) => {
MC[] _mc426 = _mc;
V d_420 = default;
V v_422 = default;
{ V _t419 = _a415; if (_t419.IsUndef) _t419 = ((V)(0.25));
d_420 = _t419; }
{ V _t421 = _a416; if (_t421.IsUndef) _t421 = ((V)(0.08));
v_422 = _t421; }
InvokeC(Q_386, "tone", ref _mc426[29], t_417, ((V)(H424(ToNum(m_418)))), d_420, Lit(ref _sh[14], _ln[14], ((V)("triangle")), v_422, ((V)(0.003))));
InvokeC(Q_386, "tone", ref _mc426[30], t_417, ((V)((H424(ToNum(m_418)) * 2D))), ((V)((ToNum(d_420) * 0.4))), Lit(ref _sh[15], _ln[15], ((V)((ToNum(v_422) * 0.2))), ((V)(0.002))));
return default;
}, 4, "pluck", true)).Put("piano", Fn((V _arrowThis439, int _argc427, V t_433, V m_434, V _a431, V _a432, V[] _rest428) => {
MC[] _mc440 = _mc;
V d_436 = default;
V v_438 = default;
{ V _t435 = _a431; if (_t435.IsUndef) _t435 = ((V)(0.5));
d_436 = _t435; }
{ V _t437 = _a432; if (_t437.IsUndef) _t437 = ((V)(0.08));
v_438 = _t437; }
InvokeC(Q_386, "tone", ref _mc440[31], t_433, ((V)(H424(ToNum(m_434)))), d_436, Lit(ref _sh[16], _ln[16], ((V)("triangle")), v_438, ((V)(0.003))));
InvokeC(Q_386, "tone", ref _mc440[32], t_433, ((V)((H424(ToNum(m_434)) * 1.003))), ((V)((ToNum(d_436) * 0.8))), Lit(ref _sh[17], _ln[17], ((V)((ToNum(v_438) * 0.5))), ((V)(0.003))));
return default;
}, 4, "piano", true)).Put("pad", Fn((V _arrowThis456, int _argc441, V t_447, V ms_448, V d_449, V _a446, V[] _rest442) => {
MC[] _mc467 = _mc;
V v_451 = default;
V ty_453 = default;
V lp_455 = default;
{ V _t450 = _a446; if (_t450.IsUndef) _t450 = ((V)(0.03));
v_451 = _t450; }
{ V _t452 = (_argc441 > 4 ? _rest442[0] : V.Undef); if (_t452.IsUndef) _t452 = ((V)("sawtooth"));
ty_453 = _t452; }
{ V _t454 = (_argc441 > 5 ? _rest442[1] : V.Undef); if (_t454.IsUndef) _t454 = ((V)(900D));
lp_455 = _t454; }
return InvokeC(ms_448, "forEach", ref _mc467[34], Fn((V _arrowThis465, int _argc457, V m_463, V i_464, V _a461, V _a462, V[] _rest458) => {
MC[] _mc466 = _mc;
return InvokeC(Q_386, "tone", ref _mc466[33], t_447, ((V)((H424(ToNum(m_463)) * (1D + (NumTruthy((ToNum(i_464) % 2D)) ? 0.003 : (-0.003)))))), d_449, Lit(ref _sh[18], _ln[18], ty_453, lp_455, v_451, ((V)(Min(0.6, (ToNum(d_449) * 0.3)))), ((V)(1D)), Arr(((V)(4.5)), ((V)(1.5)))));
}, 2, "", true));
}, 6, "pad", true)).Put("str", Fn((V _arrowThis479, int _argc468, V t_474, V m_475, V d_476, V _a473, V[] _rest469) => {
MC[] _mc480 = _mc;
V v_478 = default;
{ V _t477 = _a473; if (_t477.IsUndef) _t477 = ((V)(0.05));
v_478 = _t477; }
return InvokeC(Q_386, "tone", ref _mc480[35], t_474, ((V)(H424(ToNum(m_475)))), d_476, Lit(ref _sh[19], _ln[19], ((V)("sawtooth")), ((V)(1700D)), v_478, ((V)(Min(0.25, (ToNum(d_476) * 0.3)))), ((V)(1D)), Arr(((V)(5.5)), ((V)((H424(ToNum(m_475)) * 0.006))))));
}, 4, "str", true)).Put("brass", Fn((V _arrowThis492, int _argc481, V t_487, V m_488, V d_489, V _a486, V[] _rest482) => {
MC[] _mc493 = _mc;
V v_491 = default;
{ V _t490 = _a486; if (_t490.IsUndef) _t490 = ((V)(0.06));
v_491 = _t490; }
return InvokeC(Q_386, "tone", ref _mc493[36], t_487, ((V)(H424(ToNum(m_488)))), d_489, Lit(ref _sh[20], _ln[20], ((V)("square")), ((V)(1300D)), v_491, ((V)(0.04)), ((V)(1D)), Arr(((V)(5D)), ((V)((H424(ToNum(m_488)) * 0.004))))));
}, 4, "brass", true)).Put("lead", Fn((V _arrowThis505, int _argc494, V t_500, V m_501, V d_502, V _a499, V[] _rest495) => {
MC[] _mc506 = _mc;
V v_504 = default;
{ V _t503 = _a499; if (_t503.IsUndef) _t503 = ((V)(0.07));
v_504 = _t503; }
InvokeC(Q_386, "tone", ref _mc506[37], t_500, ((V)(H424(ToNum(m_501)))), d_502, Lit(ref _sh[21], _ln[21], ((V)("square")), ((V)(2400D)), v_504, ((V)(0.01)), ((V)(1D)), Arr(((V)(5.5)), ((V)((H424(ToNum(m_501)) * 0.005))))));
InvokeC(Q_386, "tone", ref _mc506[38], t_500, ((V)(H424(ToNum(Add(m_501, ((V)(12D))))))), ((V)((ToNum(d_502) * 0.8))), Lit(ref _sh[22], _ln[22], ((V)("triangle")), ((V)((ToNum(v_504) * 0.3))), ((V)(0.01))));
return default;
}, 4, "lead", true)).Put("voice", Fn((V _arrowThis518, int _argc507, V t_513, V m_514, V d_515, V _a512, V[] _rest508) => {
MC[] _mc519 = _mc;
V v_517 = default;
{ V _t516 = _a512; if (_t516.IsUndef) _t516 = ((V)(0.07));
v_517 = _t516; }
InvokeC(Q_386, "tone", ref _mc519[39], t_513, ((V)(H424(ToNum(m_514)))), d_515, Lit(ref _sh[23], _ln[23], ((V)("triangle")), ((V)(2000D)), v_517, ((V)(0.04)), ((V)(1D)), Arr(((V)(5.8)), ((V)((H424(ToNum(m_514)) * 0.012))))));
InvokeC(Q_386, "tone", ref _mc519[40], t_513, ((V)((H424(ToNum(m_514)) * 2.01))), d_515, Lit(ref _sh[24], _ln[24], ((V)((ToNum(v_517) * 0.25))), ((V)(0.05)), ((V)(1D))));
return default;
}, 4, "voice", true)).Put("theremin", Fn((V _arrowThis532, int _argc520, V t_526, V f0_527, V f1_528, V d_529, V[] _rest521) => {
MC[] _mc533 = _mc;
V v_531 = default;
{ V _t530 = (_argc520 > 4 ? _rest521[0] : V.Undef); if (_t530.IsUndef) _t530 = ((V)(0.06));
v_531 = _t530; }
return InvokeC(Q_386, "tone", ref _mc533[41], t_526, f0_527, d_529, Lit(ref _sh[25], _ln[25], f1_528, d_529, v_531, ((V)(0.15)), ((V)(1D)), Arr(((V)(6D)), ((V)((ToNum(f0_527) * 0.02))))));
}, 5, "theremin", true)).Put("bell", Fn((V _arrowThis546, int _argc534, V t_540, V m_541, V _a538, V _a539, V[] _rest535) => {
MC[] _mc547 = _mc;
V d_543 = default;
V v_545 = default;
{ V _t542 = _a538; if (_t542.IsUndef) _t542 = ((V)(0.8));
d_543 = _t542; }
{ V _t544 = _a539; if (_t544.IsUndef) _t544 = ((V)(0.07));
v_545 = _t544; }
InvokeC(Q_386, "tone", ref _mc547[42], t_540, ((V)(H424(ToNum(m_541)))), d_543, Lit(ref _sh[26], _ln[26], v_545));
InvokeC(Q_386, "tone", ref _mc547[43], t_540, ((V)((H424(ToNum(m_541)) * 2.76))), ((V)((ToNum(d_543) * 0.4))), Lit(ref _sh[27], _ln[27], ((V)((ToNum(v_545) * 0.25)))));
return default;
}, 4, "bell", true)).Put("bass", Fn((V _arrowThis560, int _argc548, V t_554, V m_555, V _a552, V _a553, V[] _rest549) => {
MC[] _mc561 = _mc;
V d_557 = default;
V v_559 = default;
{ V _t556 = _a552; if (_t556.IsUndef) _t556 = ((V)(0.25));
d_557 = _t556; }
{ V _t558 = _a553; if (_t558.IsUndef) _t558 = ((V)(0.16));
v_559 = _t558; }
return InvokeC(Q_386, "tone", ref _mc561[44], t_554, ((V)(H424(ToNum(m_555)))), d_557, Lit(ref _sh[28], _ln[28], ((V)("sawtooth")), ((V)(480D)), v_559, ((V)(0.008))));
}, 4, "bass", true)).Put("sub", Fn((V _arrowThis574, int _argc562, V t_568, V m_569, V _a566, V _a567, V[] _rest563) => {
MC[] _mc575 = _mc;
V d_571 = default;
V v_573 = default;
{ V _t570 = _a566; if (_t570.IsUndef) _t570 = ((V)(0.5));
d_571 = _t570; }
{ V _t572 = _a567; if (_t572.IsUndef) _t572 = ((V)(0.2));
v_573 = _t572; }
return InvokeC(Q_386, "tone", ref _mc575[45], t_568, ((V)(H424(ToNum(m_569)))), d_571, Lit(ref _sh[29], _ln[29], v_573, ((V)(0.01))));
}, 4, "sub", true)).Put("kick", Fn((V _arrowThis585, int _argc576, V t_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc586 = _mc;
V v_584 = default;
{ V _t583 = _a579; if (_t583.IsUndef) _t583 = ((V)(0.7));
v_584 = _t583; }
return InvokeC(Q_386, "tone", ref _mc586[46], t_582, ((V)(150D)), ((V)(0.3)), Lit(ref _sh[30], _ln[30], ((V)(42D)), ((V)(0.12)), v_584, ((V)(0.002))));
}, 2, "kick", true)).Put("snare", Fn((V _arrowThis596, int _argc587, V t_593, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc597 = _mc;
V v_595 = default;
{ V _t594 = _a590; if (_t594.IsUndef) _t594 = ((V)(0.25));
v_595 = _t594; }
InvokeC(Q_386, "noise", ref _mc597[47], t_593, ((V)(0.15)), Lit(ref _sh[31], _ln[31], ((V)("bandpass")), ((V)(1800D)), ((V)(0.8)), v_595));
InvokeC(Q_386, "tone", ref _mc597[48], t_593, ((V)(220D)), ((V)(0.08)), Lit(ref _sh[32], _ln[32], ((V)(160D)), ((V)((ToNum(v_595) * 0.5))), ((V)("triangle"))));
return default;
}, 2, "snare", true)).Put("hat", Fn((V _arrowThis607, int _argc598, V t_604, V _a601, V _a602, V _a603, V[] _rest599) => {
MC[] _mc608 = _mc;
V v_606 = default;
{ V _t605 = _a601; if (_t605.IsUndef) _t605 = ((V)(0.05));
v_606 = _t605; }
return InvokeC(Q_386, "noise", ref _mc608[49], t_604, ((V)(0.04)), Lit(ref _sh[33], _ln[33], ((V)(7500D)), v_606));
}, 2, "hat", true)).Put("clap", Fn((V _arrowThis618, int _argc609, V t_615, V _a612, V _a613, V _a614, V[] _rest610) => {
MC[] _mc628 = _mc;
V v_617 = default;
{ V _t616 = _a612; if (_t616.IsUndef) _t616 = ((V)(0.2));
v_617 = _t616; }
return InvokeC(Arr(((V)(0D)), ((V)(0.012)), ((V)(0.024))), "forEach", ref _mc628[51], Fn((V _arrowThis626, int _argc619, V d_625, V _a622, V _a623, V _a624, V[] _rest620) => {
MC[] _mc627 = _mc;
return InvokeC(Q_386, "noise", ref _mc627[50], Add(t_615, d_625), ((V)(0.06)), Lit(ref _sh[34], _ln[34], ((V)("bandpass")), ((V)(1400D)), ((V)(1.2)), v_617));
}, 1, "", true));
}, 2, "clap", true)).Put("crash", Fn((V _arrowThis638, int _argc629, V t_635, V _a632, V _a633, V _a634, V[] _rest630) => {
MC[] _mc639 = _mc;
V v_637 = default;
{ V _t636 = _a632; if (_t636.IsUndef) _t636 = ((V)(0.13));
v_637 = _t636; }
return InvokeC(Q_386, "noise", ref _mc639[52], t_635, ((V)(1.4)), Lit(ref _sh[35], _ln[35], ((V)(4200D)), v_637));
}, 2, "crash", true)).Put("timp", Fn((V _arrowThis649, int _argc640, V t_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc650 = _mc;
V v_648 = default;
{ V _t647 = _a643; if (_t647.IsUndef) _t647 = ((V)(0.4));
v_648 = _t647; }
return InvokeC(Q_386, "tone", ref _mc650[53], t_646, ((V)(90D)), ((V)(0.9)), Lit(ref _sh[36], _ln[36], ((V)(70D)), ((V)(0.6)), v_648, ((V)(0.004))));
}, 2, "timp", true)).Put("boom", Fn((V _arrowThis660, int _argc651, V t_657, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc661 = _mc;
V v_659 = default;
{ V _t658 = _a654; if (_t658.IsUndef) _t658 = ((V)(0.5));
v_659 = _t658; }
InvokeC(Q_386, "tone", ref _mc661[54], t_657, ((V)(70D)), ((V)(1.2)), Lit(ref _sh[37], _ln[37], ((V)(30D)), ((V)(1D)), v_659, ((V)(0.01))));
InvokeC(Q_386, "noise", ref _mc661[55], t_657, ((V)(1D)), Lit(ref _sh[38], _ln[38], ((V)("lowpass")), ((V)(600D)), ((V)(80D)), ((V)((ToNum(v_659) * 0.5)))));
return default;
}, 2, "boom", true)).Put("thunder", Fn((V _arrowThis671, int _argc662, V t_668, V _a665, V _a666, V _a667, V[] _rest663) => {
MC[] _mc672 = _mc;
V v_670 = default;
{ V _t669 = _a665; if (_t669.IsUndef) _t669 = ((V)(0.35));
v_670 = _t669; }
InvokeC(Q_386, "noise", ref _mc672[56], t_668, ((V)(2.2)), Lit(ref _sh[39], _ln[39], ((V)("lowpass")), ((V)(900D)), ((V)(90D)), v_670, ((V)(0.02))));
InvokeC(Q_386, "noise", ref _mc672[57], Add(t_668, ((V)(0.05))), ((V)(0.25)), Lit(ref _sh[40], _ln[40], ((V)("bandpass")), ((V)(2400D)), ((V)((ToNum(v_670) * 0.5)))));
return default;
}, 2, "thunder", true)).Put("whoosh", Fn((V _arrowThis684, int _argc673, V t_679, V _a676, V _a677, V _a678, V[] _rest674) => {
MC[] _mc685 = _mc;
V d_681 = default;
V v_683 = default;
{ V _t680 = _a676; if (_t680.IsUndef) _t680 = ((V)(0.5));
d_681 = _t680; }
{ V _t682 = _a677; if (_t682.IsUndef) _t682 = ((V)(0.08));
v_683 = _t682; }
return InvokeC(Q_386, "noise", ref _mc685[58], t_679, d_681, Lit(ref _sh[41], _ln[41], ((V)("bandpass")), ((V)(600D)), ((V)(3000D)), ((V)(1.1)), v_683, ((V)((ToNum(d_681) * 0.45)))));
}, 3, "whoosh", true)).Put("poof", Fn((V _arrowThis695, int _argc686, V t_692, V _a689, V _a690, V _a691, V[] _rest687) => {
MC[] _mc696 = _mc;
V v_694 = default;
{ V _t693 = _a689; if (_t693.IsUndef) _t693 = ((V)(0.2));
v_694 = _t693; }
InvokeC(Q_386, "noise", ref _mc696[59], t_692, ((V)(0.5)), Lit(ref _sh[42], _ln[42], ((V)("lowpass")), ((V)(3000D)), ((V)(300D)), v_694, ((V)(0.01))));
InvokeC(Q_386, "tone", ref _mc696[60], t_692, ((V)(300D)), ((V)(0.3)), Lit(ref _sh[43], _ln[43], ((V)(900D)), ((V)(0.2)), ((V)((ToNum(v_694) * 0.3))), ((V)("triangle"))));
return default;
}, 2, "poof", true)).Put("sparkle", Fn((V _arrowThis708, int _argc697, V t_703, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc719 = _mc;
V m_705 = default;
V v_707 = default;
{ V _t704 = _a700; if (_t704.IsUndef) _t704 = ((V)(84D));
m_705 = _t704; }
{ V _t706 = _a701; if (_t706.IsUndef) _t706 = ((V)(0.04));
v_707 = _t706; }
return InvokeC(Arr(((V)(0D)), ((V)(4D)), ((V)(7D)), ((V)(12D)), ((V)(16D))), "forEach", ref _mc719[62], Fn((V _arrowThis717, int _argc709, V d_715, V i_716, V _a713, V _a714, V[] _rest710) => {
MC[] _mc718 = _mc;
return InvokeC(I_387, "bell", ref _mc718[61], Add(t_703, ((V)((ToNum(i_716) * 0.05)))), Add(m_705, d_715), ((V)(0.5)), v_707);
}, 2, "", true));
}, 3, "sparkle", true)).Put("zap", Fn((V _arrowThis729, int _argc720, V t_726, V _a723, V _a724, V _a725, V[] _rest721) => {
MC[] _mc730 = _mc;
V v_728 = default;
{ V _t727 = _a723; if (_t727.IsUndef) _t727 = ((V)(0.08));
v_728 = _t727; }
return InvokeC(Q_386, "tone", ref _mc730[63], t_726, ((V)(1800D)), ((V)(0.18)), Lit(ref _sh[44], _ln[44], ((V)(220D)), ((V)(0.16)), ((V)("square")), ((V)(3000D)), v_728, ((V)(0.002))));
}, 2, "zap", true)).Put("boing", Fn((V _arrowThis740, int _argc731, V t_737, V _a734, V _a735, V _a736, V[] _rest732) => {
MC[] _mc741 = _mc;
V v_739 = default;
{ V _t738 = _a734; if (_t738.IsUndef) _t738 = ((V)(0.1));
v_739 = _t738; }
return InvokeC(Q_386, "tone", ref _mc741[64], t_737, ((V)(180D)), ((V)(0.4)), Lit(ref _sh[45], _ln[45], ((V)(520D)), ((V)(0.12)), ((V)("triangle")), v_739, Arr(((V)(14D)), ((V)(40D)))));
}, 2, "boing", true)).Put("pop", Fn((V _arrowThis751, int _argc742, V t_748, V _a745, V _a746, V _a747, V[] _rest743) => {
MC[] _mc752 = _mc;
V v_750 = default;
{ V _t749 = _a745; if (_t749.IsUndef) _t749 = ((V)(0.12));
v_750 = _t749; }
return InvokeC(Q_386, "tone", ref _mc752[65], t_748, ((V)(600D)), ((V)(0.08)), Lit(ref _sh[46], _ln[46], ((V)(1400D)), ((V)(0.05)), v_750, ((V)(0.002))));
}, 2, "pop", true)).Put("splash", Fn((V _arrowThis762, int _argc753, V t_759, V _a756, V _a757, V _a758, V[] _rest754) => {
MC[] _mc763 = _mc;
V v_761 = default;
{ V _t760 = _a756; if (_t760.IsUndef) _t760 = ((V)(0.2));
v_761 = _t760; }
InvokeC(Q_386, "noise", ref _mc763[66], t_759, ((V)(0.6)), Lit(ref _sh[47], _ln[47], ((V)("bandpass")), ((V)(1200D)), ((V)(400D)), ((V)(0.7)), v_761, ((V)(0.01))));
{
double k_764 = 0;
k_764 = 0D;
while (true) {
if (!((k_764 < 4D))) break;
InvokeC(Q_386, "tone", ref _mc763[67], Add(Add(t_759, ((V)(0.1))), ((V)((k_764 * 0.07)))), ((V)((900D + (k_764 * 260D)))), ((V)(0.06)), Lit(ref _sh[48], _ln[48], ((V)((1400D + (k_764 * 200D)))), ((V)(0.05)), ((V)(0.04))));
k_764++;
}
}
return default;
}, 2, "splash", true)).Put("hoot", Fn((V _arrowThis775, int _argc766, V t_772, V _a769, V _a770, V _a771, V[] _rest767) => {
MC[] _mc776 = _mc;
V v_774 = default;
{ V _t773 = _a769; if (_t773.IsUndef) _t773 = ((V)(0.08));
v_774 = _t773; }
InvokeC(Q_386, "tone", ref _mc776[68], t_772, ((V)(380D)), ((V)(0.3)), Lit(ref _sh[49], _ln[49], ((V)(330D)), ((V)(0.3)), v_774, ((V)(0.04))));
InvokeC(Q_386, "tone", ref _mc776[69], Add(t_772, ((V)(0.38))), ((V)(360D)), ((V)(0.45)), Lit(ref _sh[50], _ln[50], ((V)(300D)), ((V)(0.4)), v_774, ((V)(0.04))));
return default;
}, 2, "hoot", true)).Put("rumble", Fn((V _arrowThis787, int _argc777, V t_783, V d_784, V _a781, V _a782, V[] _rest778) => {
MC[] _mc788 = _mc;
V v_786 = default;
{ V _t785 = _a781; if (_t785.IsUndef) _t785 = ((V)(0.1));
v_786 = _t785; }
return InvokeC(Q_386, "noise", ref _mc788[70], t_783, d_784, Lit(ref _sh[51], _ln[51], ((V)("lowpass")), ((V)(220D)), v_786, ((V)((ToNum(d_784) * 0.3))), ((V)(1D))));
}, 3, "rumble", true)).Put("steam", Fn((V _arrowThis800, int _argc789, V t_795, V _a792, V _a793, V _a794, V[] _rest790) => {
MC[] _mc801 = _mc;
V d_797 = default;
V v_799 = default;
{ V _t796 = _a792; if (_t796.IsUndef) _t796 = ((V)(0.8));
d_797 = _t796; }
{ V _t798 = _a793; if (_t798.IsUndef) _t798 = ((V)(0.08));
v_799 = _t798; }
return InvokeC(Q_386, "noise", ref _mc801[71], t_795, d_797, Lit(ref _sh[52], _ln[52], ((V)(3500D)), v_799, ((V)(0.02))));
}, 3, "steam", true)).Put("alarm", Fn((V _arrowThis813, int _argc802, V t_808, V _a805, V _a806, V _a807, V[] _rest803) => {
MC[] _mc816 = _mc;
V n_810 = default;
V v_812 = default;
{ V _t809 = _a805; if (_t809.IsUndef) _t809 = ((V)(4D));
n_810 = _t809; }
{ V _t811 = _a806; if (_t811.IsUndef) _t811 = ((V)(0.05));
v_812 = _t811; }
{
double k_814 = 0;
k_814 = 0D;
while (true) {
if (!(Lt(((V)(k_814)), n_810))) break;
InvokeC(Q_386, "tone", ref _mc816[72], Add(t_808, ((V)((k_814 * 0.5)))), ((V)(880D)), ((V)(0.45)), Lit(ref _sh[53], _ln[53], ((V)(620D)), ((V)(0.45)), ((V)("square")), ((V)(1800D)), v_812));
k_814++;
}
}
return default;
}, 3, "alarm", true)).Put("chirp", Fn((V _arrowThis826, int _argc817, V t_823, V _a820, V _a821, V _a822, V[] _rest818) => {
MC[] _mc827 = _mc;
V v_825 = default;
{ V _t824 = _a820; if (_t824.IsUndef) _t824 = ((V)(0.04));
v_825 = _t824; }
return InvokeC(Q_386, "tone", ref _mc827[73], t_823, ((V)(2400D)), ((V)(0.08)), Lit(ref _sh[54], _ln[54], ((V)(3400D)), ((V)(0.06)), v_825));
}, 2, "chirp", true)).Put("bee", Fn((V _arrowThis838, int _argc828, V t_834, V d_835, V _a832, V _a833, V[] _rest829) => {
MC[] _mc839 = _mc;
V v_837 = default;
{ V _t836 = _a832; if (_t836.IsUndef) _t836 = ((V)(0.025));
v_837 = _t836; }
return InvokeC(Q_386, "tone", ref _mc839[74], t_834, ((V)(220D)), d_835, Lit(ref _sh[55], _ln[55], ((V)("sawtooth")), ((V)(900D)), v_837, ((V)(0.05)), ((V)(1D)), Arr(((V)(22D)), ((V)(18D)))));
}, 3, "bee", true)).Put("sneeze", Fn((V _arrowThis847, int _argc840, V t_846, V _a843, V _a844, V _a845, V[] _rest841) => {
MC[] _mc848 = _mc;
InvokeC(Q_386, "tone", ref _mc848[75], t_846, ((V)(500D)), ((V)(0.3)), Lit(ref _sh[56], _ln[56], ((V)(800D)), ((V)(0.3)), ((V)("triangle")), ((V)(0.05)), ((V)(0.1))));
InvokeC(Q_386, "noise", ref _mc848[76], Add(t_846, ((V)(0.55))), ((V)(0.3)), Lit(ref _sh[57], _ln[57], ((V)("bandpass")), ((V)(2500D)), ((V)(900D)), ((V)(0.3))));
return default;
}, 1, "sneeze", true)).Put("beat", Fn((V _arrowThis859, int _argc849, V t0_855, V t1_856, V B_857, V fn_858, V[] _rest850) => {
{
double i_860 = 0;
V t_861 = default;
i_860 = 0D;
t_861 = t0_855;
while (true) {
if (!(LtN(t_861, (ToNum(t1_856) - 0.001)))) break;
Call(fn_858, V.Undef, t_861, ((V)(i_860)));
i_860++;
t_861 = Add(t_861, B_857);
}
}
return default;
}, 4, "beat", true)).V;
return I_387;
return default;
}, 1, "snd", false);
if (Truthy(GetC(GV("window", ref _ic863[112]), "MK", ref _ic863[113]))) {
return default;
}
if (!(Truthy(InvokeC(GV("document", ref _ic863[114]), "querySelector", ref _mc864[77], ((V)("link[data-mk-font]")))))) {
V l_865 = default;
l_865 = InvokeC(GV("document", ref _ic863[115]), "createElement", ref _mc864[78], ((V)("link")));
SetC(l_865, "rel", ((V)("stylesheet")), ref _ic863[116]);
SetC(l_865, "href", ((V)("vendor/css/g-4725e77b0cee.css")), ref _ic863[117]);
InvokeC(l_865, "setAttribute", ref _mc864[79], ((V)("data-mk-font")), ((V)("1")));
InvokeC(GetC(GV("document", ref _ic863[118]), "head", ref _ic863[119]), "appendChild", ref _mc864[80], l_865);
}
cl_8 = Fn((V _arrowThis877, int _argc866, V v_872, V _a869, V _a870, V _a871, V[] _rest867) => {
V a_874 = default;
V b_876 = default;
{ V _t873 = _a869; if (_t873.IsUndef) _t873 = ((V)(0D));
a_874 = _t873; }
{ V _t875 = _a870; if (_t875.IsUndef) _t875 = ((V)(1D));
b_876 = _t875; }
return ((V)(Max(ToNum(a_874), Min(ToNum(b_876), ToNum(v_872)))));
}, 3, "", true);
lerp_9 = Fn((V _arrowThis887, int _argc878, V a_884, V b_885, V u_886, V _a883, V[] _rest879) => {
return Add(a_884, ((V)(((ToNum(b_885) - ToNum(a_884)) * ToNum(u_886)))));
}, 3, "", true);
E_10 = Lit(ref _sh[58], _ln[58], Fn((V _arrowThis895, int _argc888, V x_894, V _a891, V _a892, V _a893, V[] _rest889) => {
return x_894;
}, 1, "lin", true), Fn((V _arrowThis903, int _argc896, V x_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return ((V)((ToNum(x_902) * ToNum(x_902))));
}, 1, "in", true), Fn((V _arrowThis911, int _argc904, V x_910, V _a907, V _a908, V _a909, V[] _rest905) => {
return ((V)((1D - Pow((1D - ToNum(x_910)), 3D))));
}, 1, "out", true), Fn((V _arrowThis919, int _argc912, V x_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return ((V)((LtN(x_918, 0.5) ? (((4D * ToNum(x_918)) * ToNum(x_918)) * ToNum(x_918)) : (1D - (Pow((((-2D) * ToNum(x_918)) + 2D), 3D) / 2D)))));
}, 1, "io", true), Fn((V _arrowThis927, int _argc920, V x_926, V _a923, V _a924, V _a925, V[] _rest921) => {
double c1_928 = 0;
double c3_929 = 0;
c1_928 = 1.70158;
c3_929 = (c1_928 + 1D);
return ((V)(((1D + (c3_929 * Pow((ToNum(x_926) - 1D), 3D))) + (c1_928 * Pow((ToNum(x_926) - 1D), 2D)))));
return default;
}, 1, "back", true));
P_11 = Fn((V _arrowThis942, int _argc930, V t_936, V a_937, V b_938, V _a935, V[] _rest931) => {
IC[] _ic940 = _ic;
V e_941 = default;
{ V _t939 = _a935; if (_t939.IsUndef) _t939 = GetC(E_10, "out", ref _ic940[120]);
e_941 = _t939; }
return Call(e_941, V.Undef, Call(cl_8, V.Undef, ((V)(((ToNum(t_936) - ToNum(a_937)) / (ToNum(b_938) - ToNum(a_937)))))));
}, 4, "", true);
kf_12 = Fn((V _arrowThis954, int _argc943, V t_949, V K_950, V _a947, V _a948, V[] _rest944) => {
IC[] _ic952 = _ic;
V e_953 = default;
{ V _t951 = _a947; if (_t951.IsUndef) _t951 = GetC(E_10, "io", ref _ic952[121]);
e_953 = _t951; }
if (Le(t_949, GetI(GetI(K_950, 0), 0))) {
return GetI(GetI(K_950, 0), 1);
}
{
double i_955 = 0;
i_955 = 1D;
while (true) {
if (!(Lt(((V)(i_955)), GetLen(K_950)))) break;
if (Le(t_949, GetI(GetIdx(K_950, i_955), 0))) {
V a_957 = default;
V b_958 = default;
a_957 = GetIdx(K_950, (i_955 - 1D));
b_958 = GetIdx(K_950, i_955);
return Call(lerp_9, V.Undef, GetI(a_957, 1), GetI(b_958, 1), Call(e_953, V.Undef, ((V)(((ToNum(t_949) - ToNum(GetI(a_957, 0))) / ToNum((((V)((ToNum(GetI(b_958, 0)) - ToNum(GetI(a_957, 0))))) is var _t960 && Truthy(_t960) ? _t960 : ((V)(1D)))))))));
}
i_955++;
}
}
return GetI(GetIdx(K_950, (ToNum(GetLen(K_950)) - 1D)), 1);
return default;
}, 3, "", true);
win_13 = Fn((V _arrowThis972, int _argc961, V t_967, V a_968, V b_969, V _a966, V[] _rest962) => {
V f_971 = default;
{ V _t970 = _a966; if (_t970.IsUndef) _t970 = ((V)(0.3));
f_971 = _t970; }
return Call(cl_8, V.Undef, ((V)(Min(((ToNum(t_967) - ToNum(a_968)) / ToNum(f_971)), ((ToNum(b_969) - ToNum(t_967)) / ToNum(f_971))))));
}, 4, "", true);
D_15 = Fn((V _arrowThis982, int _argc973, V p_979, V css_980, V html_981, V _a978, V[] _rest974) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;").V(css_980).End())), p_979, html_981);
}, 3, "", true);
show_16 = Fn((V _arrowThis991, int _argc983, V n_989, V on_990, V _a987, V _a988, V[] _rest984) => {
IC[] _ic993 = _ic;
V d_992 = default;
d_992 = ((V)((Truthy(on_990) ? "block" : "none")));
if (!SEq(GetC(GetC(n_989, "style", ref _ic993[122]), "display", ref _ic993[123]), d_992)) {
SetC(GetC(n_989, "style", ref _ic993[124]), "display", d_992, ref _ic993[125]);
}
return default;
}, 2, "", true);
put_17 = Fn((V _arrowThis1009, int _argc994, V n_1000, V x_1001, V y_1002, V _a999, V[] _rest995) => {
MC[] _mc1010 = _mc;
IC[] _ic1011 = _ic;
V k_1004 = default;
V r_1006 = default;
V o_1008 = default;
{ V _t1003 = _a999; if (_t1003.IsUndef) _t1003 = ((V)(1D));
k_1004 = _t1003; }
{ V _t1005 = (_argc994 > 4 ? _rest995[0] : V.Undef); if (_t1005.IsUndef) _t1005 = ((V)(0D));
r_1006 = _t1005; }
{ V _t1007 = (_argc994 > 5 ? _rest995[1] : V.Undef); if (_t1007.IsUndef) _t1007 = ((V)(1D));
o_1008 = _t1007; }
if (LeN(o_1008, 0.002)) {
Call(show_16, V.Undef, n_1000, (false ? V.True : V.False));
return default;
}
Call(show_16, V.Undef, n_1000, (true ? V.True : V.False));
SetC(GetC(n_1000, "style", ref _ic1011[126]), "opacity", InvokeC(o_1008, "toFixed", ref _mc1010[81], ((V)(3D))), ref _ic1011[127]);
SetC(GetC(n_1000, "style", ref _ic1011[128]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_1001, "toFixed", ref _mc1010[82], ((V)(2D)))).S("px,").V(InvokeC(y_1002, "toFixed", ref _mc1010[83], ((V)(2D)))).S("px) translate(-50%,-50%) rotate(").V(InvokeC(r_1006, "toFixed", ref _mc1010[84], ((V)(2D)))).S("deg) scale(").V(InvokeC(k_1004, "toFixed", ref _mc1010[85], ((V)(3D)))).S(")").End())), ref _ic1011[129]);
return default;
}, 6, "", true);
rnd_18 = Fn((V _arrowThis1019, int _argc1012, V s_1018, V _a1015, V _a1016, V _a1017, V[] _rest1013) => {
return Fn((V _arrowThis1026, int _argc1020, V _a1022, V _a1023, V _a1024, V _a1025, V[] _rest1021) => {
MC[] _mc1029 = _mc;
IC[] _ic1028 = _ic;
V x_1027 = default;
s_1018 = ((V)(((double)(ToInt32(ToNum(s_1018)) | ToInt32(0D)))));
s_1018 = ((V)(((double)(ToInt32(ToNum(Add(s_1018, ((V)(1831565813D))))) | ToInt32(0D)))));
x_1027 = InvokeC(GV("Math", ref _ic1028[130]), "imul", ref _mc1029[86], ((V)(((double)(ToInt32(ToNum(s_1018)) ^ ToInt32(((double)(ToUint32(ToNum(s_1018)) >> (int)(ToUint32(15D) & 31)))))))), ((V)(((double)(ToInt32(1D) | ToInt32(ToNum(s_1018)))))));
x_1027 = ((V)(((double)(ToInt32(ToNum(Add(x_1027, InvokeC(GV("Math", ref _ic1028[131]), "imul", ref _mc1029[87], ((V)(((double)(ToInt32(ToNum(x_1027)) ^ ToInt32(((double)(ToUint32(ToNum(x_1027)) >> (int)(ToUint32(7D) & 31)))))))), ((V)(((double)(ToInt32(61D) | ToInt32(ToNum(x_1027)))))))))) ^ ToInt32(ToNum(x_1027))))));
return ((V)((((double)(ToUint32(((double)(ToInt32(ToNum(x_1027)) ^ ToInt32(((double)(ToUint32(ToNum(x_1027)) >> (int)(ToUint32(14D) & 31))))))) >> (int)(ToUint32(0D) & 31))) / 4294967296D)));
return default;
}, 0, "", true);
}, 1, "", true);
art_19 = Fn((V _arrowThis1038, int _argc1030, V k_1036, V v_1037, V _a1034, V _a1035, V[] _rest1031) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_1036).S("/").V(k_1036).S("-").V(v_1037).S(".svg").End()));
}, 2, "", true);
SPIN_20 = Arr(((V)("front")), ((V)("right")), ((V)("back")), ((V)("left")));
lines_26 = Fn((V _arrowThis1049, int _argc1039, V fn_1045, V t_1046, V L_1047, V at_1048, V[] _rest1040) => {
MC[] _mc1060 = _mc;
V q_1050 = default;
V p_1051 = default;
q_1050 = InvokeC(L_1047, "find", ref _mc1060[88], Fn((V _arrowThis1059, int _argc1052, V l_1058, V _a1055, V _a1056, V _a1057, V[] _rest1053) => {
return ((Ge(t_1046, GetI(l_1058, 0)) && Lt(t_1046, GetI(l_1058, 1))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_1050))) {
Call(fn_1045, V.Undef, V.Null);
return default;
}
p_1051 = (GetK(at_1048, GetI(q_1050, 3)) is var _t1061 && Truthy(_t1061) ? _t1061 : Arr(((V)(160D)), ((V)(60D))));
Call(fn_1045, V.Undef, GetI(q_1050, 2), GetI(p_1051, 0), GetI(p_1051, 1), Call(win_13, V.Undef, t_1046, GetI(q_1050, 0), GetI(q_1050, 1), ((V)(0.18))));
return default;
}, 4, "", true);
lightning_30 = Fn((V _arrowThis1070, int _argc1062, V t_1068, V T_1069, V _a1066, V _a1067, V[] _rest1063) => {
MC[] _mc1081 = _mc;
double v_1071 = 0;
v_1071 = 0D;
InvokeC(T_1069, "forEach", ref _mc1081[89], Fn((V _arrowThis1079, int _argc1072, V a_1078, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
double d_1080 = 0;
d_1080 = (ToNum(t_1068) - ToNum(a_1078));
if (((d_1080 >= 0D) && (d_1080 < 0.6))) {
v_1071 = Max(v_1071, (((d_1080 < 0.06) ? 1D : ((d_1080 < 0.12) ? 0.2 : ((d_1080 < 0.18) ? 0.9 : 0D))) + (Max(0D, (0.5 - d_1080)) * 0.6)));
}
return default;
}, 1, "", true));
return ((V)(v_1071));
return default;
}, 2, "", true);
glow_31 = Fn((V _arrowThis1093, int _argc1082, V p_1088, V c_1089, V r_1090, V _a1087, V[] _rest1083) => {
V css_1092 = default;
{ V _t1091 = _a1087; if (_t1091.IsUndef) _t1091 = ((V)(""));
css_1092 = _t1091; }
return Call(D_15, V.Undef, p_1088, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((2D * ToNum(r_1090))).S("px;height:").N((2D * ToNum(r_1090))).S("px;border-radius:50%;background:radial-gradient(circle,").V(c_1089).S(" 0%,rgba(0,0,0,0) 68%);display:none;pointer-events:none;").V(css_1092).End())));
}, 4, "", true);
mtof_33 = Fn((V _arrowThis1100, int _argc1094, V m_425, V _a1097, V _a1098, V _a1099, V[] _rest1095) => {
return ((V)((440D * Pow(2D, ((ToNum(m_425) - 69D) / 12D)))));
}, 1, "", true);
SetC(GV("window", ref _ic863[132]), "MK", Lit(ref _sh[59], _ln[59], cl_8, lerp_9, E_10, P_11, kf_12, win_13, el_14, D_15, show_16, put_17, rnd_18, art_19, SPIN_20, actor_21, pose_22, go_23, dance_24, bub_25, lines_26, parts_27, stars_28, rain_29, lightning_30, glow_31, film_32, snd_34, mtof_33), ref _ic863[133]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
