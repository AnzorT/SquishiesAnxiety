// movies-kit.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_movies_kit_js
    {

        // mtof (movies-kit.js:82), called directly
        static double H400(double m_401) { return (440D * Pow(2D, ((m_401 - 69D) / 12D))); }
        static readonly IC[] _ic = new IC[187];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V n_46 = default;
if (_self35.IsNullish) _self35 = GlobalV;
n_46 = InvokeC(G("document"), "createElement", ref _ic[0], tag_42);
if (Truthy(css_43)) {
Set(GetC(n_46, "style", ref _ic[1]), "cssText", css_43);
}
if (!html_45.IsNullish) {
Set(n_46, "innerHTML", html_45);
}
if (Truthy(p_44)) {
InvokeC(p_44, "appendChild", ref _ic[2], n_46);
}
return n_46;
return default;
}, 4, "el", false);
actor_21 = Fn((V _self47, int _argc48, V p_54, V k_55, V _a52, V _a53, V[] _rest49) => {
V sd_58 = default;
V n_59 = default;
V w_57 = default;
if (_self47.IsNullish) _self47 = GlobalV;
{ V _t56 = _a52; if (_t56.IsUndef) _t56 = ((V)(58D));
w_57 = _t56; }
sd_58 = Call(D_15, V.Undef, p_54, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((ToNum(w_57) * 0.72)).S("px;height:").N((ToNum(w_57) * 0.12)).S("px;border-radius:50%;background:rgba(10,8,30,0.3);display:none;").End())));
n_59 = Call(el_14, V.Undef, ((V)("img")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:").V(w_57).S("px;height:").V(w_57).S("px;transform-origin:50% 94%;display:none;").End())), p_54);
Set(n_59, "alt", ((V)("")));
Set(n_59, "draggable", (false ? V.True : V.False));
Set(n_59, "_k", k_55);
Set(n_59, "_w", w_57);
Set(n_59, "_v", ((V)("")));
Set(n_59, "_sd", sd_58);
InvokeC(SPIN_20, "forEach", ref _ic[3], Fn((V _arrowThis67, int _argc60, V v_66, V _a63, V _a64, V _a65, V[] _rest61) => {
V i_68 = default;
i_68 = New(G("Image"));
Set(i_68, "src", Call(art_19, V.Undef, k_55, v_66));
return default;
}, 1, "", true));
return n_59;
return default;
}, 3, "actor", false);
pose_22 = Fn((V _self69, int _argc70, V n_76, V s_77, V _a74, V _a75, V[] _rest71) => {
V v_78 = default;
V w_79 = default;
V k_80 = default;
double ra_81 = 0;
double ly_82 = 0;
V gy_83 = default;
double q_84 = 0;
if (_self69.IsNullish) _self69 = GlobalV;
if (!(Truthy(s_77))) {
Call(show_16, V.Undef, n_76, (false ? V.True : V.False));
Call(show_16, V.Undef, GetC(n_76, "_sd", ref _ic[4]), (false ? V.True : V.False));
return default;
}
v_78 = (GetC(s_77, "v", ref _ic[5]) is var _t85 && Truthy(_t85) ? _t85 : ((V)("front")));
if (!SEq(GetC(n_76, "_v", ref _ic[6]), v_78)) {
Set(n_76, "_v", v_78);
Set(n_76, "src", Call(art_19, V.Undef, GetC(n_76, "_k", ref _ic[7]), v_78));
}
w_79 = GetC(n_76, "_w", ref _ic[8]);
k_80 = (GetC(s_77, "k", ref _ic[9]) is var _t86 && Truthy(_t86) ? _t86 : ((V)(1D)));
ra_81 = ((Min(90D, System.Math.Abs(ToNum((GetC(s_77, "r", ref _ic[10]) is var _t87 && Truthy(_t87) ? _t87 : ((V)(0D)))))) * System.Math.PI) / 180D);
ly_82 = (((Pow(FdLibm.Sin(ra_81), 2D) * ToNum(w_79)) * 0.4) * ToNum(k_80));
Call(show_16, V.Undef, n_76, (true ? V.True : V.False));
Set(GetC(n_76, "style", ref _ic[14]), "opacity", (GetC(s_77, "o", ref _ic[13]).IsNullish ? ((V)("1")) : InvokeC(GetC(s_77, "o", ref _ic[11]), "toFixed", ref _ic[12], ((V)(3D)))));
Set(GetC(n_76, "style", ref _ic[16]), "filter", (GetC(s_77, "f", ref _ic[15]) is var _t88 && Truthy(_t88) ? _t88 : ((V)(""))));
Set(GetC(n_76, "style", ref _ic[27]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(GetC(s_77, "x", ref _ic[17])) - (ToNum(w_79) / 2D)))), "toFixed", ref _ic[18], ((V)(2D)))).S("px,").V(InvokeC(((V)(((ToNum(GetC(s_77, "y", ref _ic[19])) - ly_82) - (ToNum(w_79) * 0.94)))), "toFixed", ref _ic[20], ((V)(2D)))).S("px) rotate(").V(InvokeC((GetC(s_77, "r", ref _ic[21]) is var _t89 && Truthy(_t89) ? _t89 : ((V)(0D))), "toFixed", ref _ic[22], ((V)(2D)))).S("deg) scale(").V(InvokeC(((V)((ToNum((GetC(s_77, "sx", ref _ic[23]) is var _t90 && Truthy(_t90) ? _t90 : ((V)(1D)))) * ToNum(k_80)))), "toFixed", ref _ic[24], ((V)(3D)))).S(",").V(InvokeC(((V)((ToNum((GetC(s_77, "sy", ref _ic[25]) is var _t91 && Truthy(_t91) ? _t91 : ((V)(1D)))) * ToNum(k_80)))), "toFixed", ref _ic[26], ((V)(3D)))).S(")").End())));
if (SEq(GetC(s_77, "sh", ref _ic[28]), (false ? V.True : V.False))) {
Call(show_16, V.Undef, GetC(n_76, "_sd", ref _ic[29]), (false ? V.True : V.False));
return default;
}
gy_83 = (GetC(s_77, "gy", ref _ic[32]).IsNullish ? GetC(s_77, "y", ref _ic[30]) : GetC(s_77, "gy", ref _ic[31]));
q_84 = (1D - (ToNum(Call(cl_8, V.Undef, ((V)(((ToNum(gy_83) - ToNum(GetC(s_77, "y", ref _ic[33]))) / 50D))))) * 0.6));
Call(put_17, V.Undef, GetC(n_76, "_sd", ref _ic[34]), GetC(s_77, "x", ref _ic[35]), Add(gy_83, ((V)(1D))), ((V)((ToNum(k_80) * q_84))), ((V)(0D)), ((V)(((ToNum((GetC(s_77, "o", ref _ic[37]).IsNullish ? ((V)(1D)) : GetC(s_77, "o", ref _ic[36]))) * 0.9) * q_84))));
return default;
}, 2, "pose", false);
go_23 = Fn((V _self92, int _argc93, V t_99, V K_100, V _a97, V _a98, V[] _rest94) => {
double i_103 = 0;
V A_104 = default;
V B_105 = default;
V o_106 = default;
V u_107 = default;
V m_108 = default;
V ya_109 = default;
V yb_110 = default;
V mv_111 = default;
double dir_112 = 0;
V e_113 = default;
V x_114 = default;
V y_115 = default;
V r_116 = default;
double sx_117 = 0;
double sy_118 = 0;
V v_119 = default;
V ph_120 = default;
V O_102 = default;
if (_self92.IsNullish) _self92 = GlobalV;
{ V _t101 = _a97; if (_t101.IsUndef) _t101 = NewObj(0).V;
O_102 = _t101; }
if ((Lt(t_99, GetIdx(GetIdx(K_100, 0D), 0D)) || (!GetC(O_102, "gone", ref _ic[38]).IsNullish && Ge(t_99, GetC(O_102, "gone", ref _ic[39]))))) {
return V.Null;
}
i_103 = 0D;
while (((i_103 < (ToNum(GetC(K_100, "length", ref _ic[40])) - 1D)) && Ge(t_99, GetIdx(GetIdx(K_100, (i_103 + 1D)), 0D)))) {
i_103++;
}
A_104 = GetIdx(K_100, i_103);
B_105 = (GetIdx(K_100, (i_103 + 1D)) is var _t121 && Truthy(_t121) ? _t121 : A_104);
o_106 = Object_assign(NewObj(0).V, O_102, (GetIdx(A_104, 3D) is var _t122 && Truthy(_t122) ? _t122 : NewObj(0).V));
u_107 = (SEq(B_105, A_104) ? ((V)(1D)) : Call(cl_8, V.Undef, ((V)(((ToNum(t_99) - ToNum(GetIdx(A_104, 0D))) / (ToNum(GetIdx(B_105, 0D)) - ToNum(GetIdx(A_104, 0D))))))));
m_108 = (GetC(o_106, "m", ref _ic[41]) is var _t123 && Truthy(_t123) ? _t123 : ((V)("walk")));
ya_109 = (GetIdx(A_104, 2D).IsNullish ? (GetC(O_102, "y", ref _ic[42]) is var _t124 && !_t124.IsNullish ? _t124 : ((V)(150D))) : GetIdx(A_104, 2D));
yb_110 = (GetIdx(B_105, 2D).IsNullish ? (GetC(O_102, "y", ref _ic[43]) is var _t125 && !_t125.IsNullish ? _t125 : ((V)(150D))) : GetIdx(B_105, 2D));
mv_111 = (((System.Math.Abs((ToNum(GetIdx(B_105, 1D)) - ToNum(GetIdx(A_104, 1D)))) > 1D) && LtN(u_107, 1D)) ? V.True : V.False);
dir_112 = (Gt(GetIdx(B_105, 1D), GetIdx(A_104, 1D)) ? 1D : (-1D));
e_113 = ((SEqS(m_108, "walk") || SEqS(m_108, "run")) ? u_107 : InvokeC(E_10, "io", ref _ic[44], u_107));
x_114 = Call(lerp_9, V.Undef, GetIdx(A_104, 1D), GetIdx(B_105, 1D), e_113);
y_115 = Call(lerp_9, V.Undef, ya_109, yb_110, e_113);
r_116 = (GetC(o_106, "r", ref _ic[45]) is var _t126 && Truthy(_t126) ? _t126 : ((V)(0D)));
sx_117 = 1D;
sy_118 = 1D;
v_119 = (GetC(o_106, "v", ref _ic[46]) is var _t129 && Truthy(_t129) ? _t129 : (Truthy((mv_111 is var _t128 && !Truthy(_t128) ? _t128 : (!SEqS(m_108, "still") ? V.True : V.False))) ? ((V)(((dir_112 > 0D) ? "right" : "left"))) : (GetC(O_102, "f", ref _ic[47]) is var _t127 && Truthy(_t127) ? _t127 : ((V)("front")))));
ph_120 = Add(((V)((ToNum(t_99) * (SEqS(m_108, "run") ? 19D : 10D)))), (GetC(O_102, "ph", ref _ic[48]) is var _t130 && Truthy(_t130) ? _t130 : ((V)(0D))));
if (Truthy((mv_111 is var _t131 && !Truthy(_t131) ? _t131 : (SEqS(m_108, "walk") ? V.True : V.False)))) {
y_115 = ((V)((ToNum(y_115) - (System.Math.Abs(FdLibm.Sin(ToNum(ph_120))) * 2.4))));
r_116 = Add(r_116, ((V)((FdLibm.Sin(ToNum(ph_120)) * 3D))));
} else {
if (Truthy((mv_111 is var _t132 && !Truthy(_t132) ? _t132 : (SEqS(m_108, "run") ? V.True : V.False)))) {
y_115 = ((V)((ToNum(y_115) - (System.Math.Abs(FdLibm.Sin(ToNum(ph_120))) * 5D))));
r_116 = Add(r_116, ((V)(((dir_112 * 8D) + (FdLibm.Sin(ToNum(ph_120)) * 2D)))));
} else {
if ((SEqS(m_108, "hop") && !SEq(B_105, A_104))) {
V h_133 = default;
double q_134 = 0;
h_133 = (GetC(o_106, "h", ref _ic[49]) is var _t135 && Truthy(_t135) ? _t135 : ((V)(14D)));
y_115 = ((V)((ToNum(y_115) - (FdLibm.Sin((System.Math.PI * ToNum(u_107))) * ToNum(h_133)))));
q_134 = (LtN(u_107, 0.12) ? (1D - (ToNum(u_107) / 0.12)) : (GtN(u_107, 0.88) ? ((ToNum(u_107) - 0.88) / 0.12) : 0D));
sx_117 = (1D + (0.08 * q_134));
sy_118 = (1D - (0.1 * q_134));
}
}
}
if (SEqS(m_108, "float")) {
y_115 = Add(y_115, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_99) * 2.4))), (GetC(O_102, "ph", ref _ic[50]) is var _t136 && Truthy(_t136) ? _t136 : ((V)(0D)))))) * 3D))));
r_116 = Add(r_116, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_99) * 1.7))), (GetC(O_102, "ph", ref _ic[51]) is var _t137 && Truthy(_t137) ? _t137 : ((V)(0D)))))) * 3D) + (Truthy(mv_111) ? (dir_112 * 6D) : 0D)))));
} else {
if (!(Truthy(mv_111))) {
double b_138 = 0;
b_138 = FdLibm.Sin(ToNum(Add(((V)((ToNum(t_99) * 3D))), (GetC(O_102, "ph", ref _ic[52]) is var _t139 && Truthy(_t139) ? _t139 : ((V)(0D))))));
sy_118 = (sy_118 * (1D + (0.014 * b_138)));
sx_117 = (sx_117 * (1D - (0.01 * b_138)));
}
}
return NewObj(9).Put("x", x_114).Put("y", y_115).Put("v", v_119).Put("r", r_116).Put("sx", ((V)(sx_117))).Put("sy", ((V)(sy_118))).Put("k", GetC(o_106, "k", ref _ic[53])).Put("o", GetC(o_106, "o", ref _ic[54])).Put("gy", ((SEqS(m_108, "float") || SEqS(m_108, "hop")) ? (GetC(o_106, "gy", ref _ic[55]) is var _t141 && !_t141.IsNullish ? _t141 : (GetC(O_102, "gy", ref _ic[56]) is var _t140 && !_t140.IsNullish ? _t140 : ((V)(Max(ToNum(ya_109), ToNum(yb_110)))))) : V.Undef)).V;
return default;
}, 3, "go", false);
dance_24 = Fn((V _self142, int _argc143, V t_149, V x_150, V y_151, V st_152, V[] _rest144) => {
V b_157 = default;
double n_158 = 0;
double f_159 = 0;
double hp_160 = 0;
double sq_161 = 0;
double s_162 = 0;
V B_154 = default;
V ph_156 = default;
if (_self142.IsNullish) _self142 = GlobalV;
{ V _t153 = (_argc143 > 4 ? _rest144[0] : V.Undef); if (_t153.IsUndef) _t153 = ((V)(0.5));
B_154 = _t153; }
{ V _t155 = (_argc143 > 5 ? _rest144[1] : V.Undef); if (_t155.IsUndef) _t155 = ((V)(0D));
ph_156 = _t155; }
b_157 = Add(((V)((ToNum(t_149) / ToNum(B_154)))), ph_156);
n_158 = System.Math.Floor(ToNum(b_157));
f_159 = (ToNum(b_157) - n_158);
hp_160 = FdLibm.Sin((System.Math.PI * f_159));
sq_161 = FdLibm.Exp(((-f_159) * 8D));
s_162 = (NumTruthy((n_158 % 2D)) ? 1D : (-1D));
{
V _sw163 = st_152; int _c164 = -1;
if (SEq(_sw163, ((V)("sway")))) _c164 = 0;
else if (SEq(_sw163, ((V)("spin")))) _c164 = 1;
else if (SEq(_sw163, ((V)("shuffle")))) _c164 = 2;
else if (SEq(_sw163, ((V)("twirl")))) _c164 = 3;
else if (SEq(_sw163, ((V)("jump")))) _c164 = 4;
else if (SEq(_sw163, ((V)("wave")))) _c164 = 5;
if (_c164 < 0) _c164 = 6;
switch (_c164) {
case 0: {

return NewObj(6).Put("x", Add(x_150, ((V)((FdLibm.Sin(((ToNum(b_157) * System.Math.PI) / 2D)) * 6D))))).Put("y", ((V)((ToNum(y_151) - (hp_160 * 2D))))).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin(((ToNum(b_157) * System.Math.PI) / 2D)) * 10D)))).Put("sx", ((V)((1D + (0.05 * sq_161))))).Put("sy", ((V)((1D - (0.05 * sq_161))))).V;
}
goto case 1;
case 1: {

return NewObj(6).Put("x", x_150).Put("y", ((V)((ToNum(y_151) - (hp_160 * 10D))))).Put("v", GetIdx(SPIN_20, (n_158 % 4D))).Put("r", ((V)(0D))).Put("sx", ((V)((1D + (0.06 * sq_161))))).Put("sy", ((V)((1D - (0.07 * sq_161))))).V;
}
goto case 2;
case 2: {

{
double q_165 = 0;
q_165 = (NumTruthy((System.Math.Floor((n_158 / 2D)) % 2D)) ? 1D : (-1D));
return NewObj(4).Put("x", Add(x_150, ((V)(((q_165 * 10D) * FdLibm.Sin((System.Math.PI * ((ToNum(b_157) / 2D) % 1D)))))))).Put("y", ((V)((ToNum(y_151) - (hp_160 * 3D))))).Put("v", ((V)(((q_165 > 0D) ? "right" : "left")))).Put("r", ((V)((q_165 * 5D)))).V;
}
}
goto case 3;
case 3: {

return NewObj(4).Put("x", x_150).Put("y", ((V)((ToNum(y_151) - (hp_160 * 4D))))).Put("v", GetIdx(SPIN_20, (System.Math.Floor((ToNum(b_157) * 2D)) % 4D))).Put("r", ((V)((FdLibm.Sin((ToNum(b_157) * System.Math.PI)) * 6D)))).V;
}
goto case 4;
case 4: {

return NewObj(6).Put("x", x_150).Put("y", ((V)((ToNum(y_151) - (NumTruthy((n_158 % 2D)) ? (hp_160 * 20D) : (hp_160 * 4D)))))).Put("v", ((V)("front"))).Put("r", ((V)((NumTruthy((n_158 % 2D)) ? ((s_162 * 10D) * hp_160) : 0D)))).Put("sx", ((V)((1D + (0.1 * sq_161))))).Put("sy", ((V)((1D - (0.12 * sq_161))))).V;
}
goto case 5;
case 5: {

return NewObj(4).Put("x", Add(x_150, ((V)((FdLibm.Sin((ToNum(b_157) * System.Math.PI)) * 3D))))).Put("y", ((V)((ToNum(y_151) - (System.Math.Abs(FdLibm.Sin((ToNum(b_157) * System.Math.PI))) * 6D))))).Put("v", ((V)("front"))).Put("r", ((V)((FdLibm.Sin((ToNum(b_157) * System.Math.PI)) * 14D)))).V;
}
goto case 6;
case 6: {

return NewObj(6).Put("x", x_150).Put("y", ((V)((ToNum(y_151) - (hp_160 * 8D))))).Put("v", ((V)("front"))).Put("r", ((V)(((s_162 * 4D) * hp_160)))).Put("sx", ((V)((1D + (0.08 * sq_161))))).Put("sy", ((V)((1D - (0.09 * sq_161))))).V;
}
break;
}
}
return default;
}, 6, "dance", false);
bub_25 = Fn((V _self166, int _argc167, V p_173, V _a170, V _a171, V _a172, V[] _rest168) => {
V b_176 = default;
V tl_177 = default;
V cur_178 = default;
V z_175 = default;
if (_self166.IsNullish) _self166 = GlobalV;
{ V _t174 = _a170; if (_t174.IsUndef) _t174 = ((V)(30D));
z_175 = _t174; }
b_176 = Call(D_15, V.Undef, p_173, ((V)(JsStrBuf.Begin().S("left:0;top:0;display:none;max-width:168px;padding:4px 8px;border-radius:10px;background:#fffdf6;border:1.5px solid #2a1d3a;font-family:'Fredoka',sans-serif;font-weight:600;font-size:9.5px;line-height:1.2;color:#2a1d3a;text-align:center;white-space:nowrap;z-index:").V(z_175).S(";transform-origin:50% 100%;").End())));
tl_177 = Call(D_15, V.Undef, b_176, ((V)("left:50%;bottom:-6px;width:8px;height:8px;margin-left:-4px;background:#fffdf6;border-right:1.5px solid #2a1d3a;border-bottom:1.5px solid #2a1d3a;transform:rotate(45deg);")));
cur_178 = V.Null;
return Fn((V _arrowThis190, int _argc179, V tx_185, V x_186, V y_187, V _a184, V[] _rest180) => {
V w_191 = default;
V h_192 = default;
V xx_193 = default;
V o_189 = default;
{ V _t188 = _a184; if (_t188.IsUndef) _t188 = ((V)(1D));
o_189 = _t188; }
if ((!(Truthy(tx_185)) || LeN(o_189, 0.01))) {
Call(show_16, V.Undef, b_176, (false ? V.True : V.False));
return default;
}
if (!SEq(cur_178, tx_185)) {
cur_178 = tx_185;
Set(GetC(b_176, "style", ref _ic[58]), "whiteSpace", ((V)((GtN(GetC(tx_185, "length", ref _ic[57]), 30D) ? "normal" : "nowrap"))));
Set(GetC(b_176, "style", ref _ic[60]), "width", ((V)((GtN(GetC(tx_185, "length", ref _ic[59]), 30D) ? "150px" : ""))));
if (SEqN(GetC(GetC(b_176, "firstChild", ref _ic[61]), "nodeType", ref _ic[62]), 3D)) {
Set(GetC(b_176, "firstChild", ref _ic[63]), "nodeValue", tx_185);
} else {
InvokeC(b_176, "insertBefore", ref _ic[65], InvokeC(G("document"), "createTextNode", ref _ic[64], tx_185), tl_177);
}
}
Call(show_16, V.Undef, b_176, (true ? V.True : V.False));
w_191 = (GetC(b_176, "offsetWidth", ref _ic[66]) is var _t194 && Truthy(_t194) ? _t194 : ((V)(60D)));
h_192 = (GetC(b_176, "offsetHeight", ref _ic[67]) is var _t195 && Truthy(_t195) ? _t195 : ((V)(18D)));
xx_193 = Call(cl_8, V.Undef, x_186, ((V)(((ToNum(w_191) / 2D) + 4D))), ((V)((316D - (ToNum(w_191) / 2D)))));
Set(GetC(tl_177, "style", ref _ic[68]), "left", ((V)(JsStrBuf.Begin().N((50D + (((ToNum(x_186) - ToNum(xx_193)) / ToNum(w_191)) * 100D))).S("%").End())));
Set(GetC(b_176, "style", ref _ic[70]), "opacity", InvokeC(o_189, "toFixed", ref _ic[69], ((V)(3D))));
Set(GetC(b_176, "style", ref _ic[74]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(((V)((ToNum(xx_193) - (ToNum(w_191) / 2D)))), "toFixed", ref _ic[71], ((V)(1D)))).S("px,").V(InvokeC(((V)(((ToNum(y_187) - ToNum(h_192)) - 7D))), "toFixed", ref _ic[72], ((V)(1D)))).S("px) scale(").V(InvokeC(((V)((0.6 + (0.4 * Min(1D, (ToNum(o_189) * 1.6)))))), "toFixed", ref _ic[73], ((V)(3D)))).S(")").End())));
return default;
}, 4, "", true);
return default;
}, 2, "bub", false);
parts_27 = Fn((V _self196, int _argc197, V p_203, V n_204, V css_205, V html_206, V[] _rest198) => {
V N_208 = default;
V f_207 = default;
if (_self196.IsNullish) _self196 = GlobalV;
f_207 = (_argc197 > 4 ? _rest198[0] : V.Undef);
N_208 = Array_from(NewObj(1).Put("length", n_204).V, Fn((V _arrowThis215, int _argc209, V _a211, V _a212, V _a213, V _a214, V[] _rest210) => {
return Call(D_15, V.Undef, p_203, ((V)(JsStrBuf.Begin().S("left:0;top:0;display:none;").V(css_205).End())), html_206);
}, 0, "", true));
return Fn((V _arrowThis223, int _argc216, V t_222, V _a219, V _a220, V _a221, V[] _rest217) => {
return InvokeC(N_208, "forEach", ref _ic[81], Fn((V _arrowThis232, int _argc224, V m_230, V i_231, V _a228, V _a229, V[] _rest225) => {
V s_233 = default;
s_233 = Call(f_207, V.Undef, i_231, t_222);
if (!(Truthy(s_233))) {
Call(show_16, V.Undef, m_230, (false ? V.True : V.False));
} else {
Call(put_17, V.Undef, m_230, GetC(s_233, "x", ref _ic[75]), GetC(s_233, "y", ref _ic[76]), (GetC(s_233, "k", ref _ic[77]) is var _t234 && Truthy(_t234) ? _t234 : ((V)(1D))), (GetC(s_233, "r", ref _ic[78]) is var _t235 && Truthy(_t235) ? _t235 : ((V)(0D))), (GetC(s_233, "o", ref _ic[80]).IsNullish ? ((V)(1D)) : GetC(s_233, "o", ref _ic[79])));
}
return default;
}, 2, "", true));
}, 1, "", true);
return default;
}, 5, "parts", false);
stars_28 = Fn((V _self236, int _argc237, V p_243, V n_244, V w_245, V h_246, V[] _rest238) => {
V r_252 = default;
V sh_253 = default;
V seed_247 = default;
V col_249 = default;
V sz_251 = default;
if (_self236.IsNullish) _self236 = GlobalV;
seed_247 = (_argc237 > 4 ? _rest238[0] : V.Undef);
{ V _t248 = (_argc237 > 5 ? _rest238[1] : V.Undef); if (_t248.IsUndef) _t248 = ((V)("#ffffff"));
col_249 = _t248; }
{ V _t250 = (_argc237 > 6 ? _rest238[2] : V.Undef); if (_t250.IsUndef) _t250 = ((V)(1.2));
sz_251 = _t250; }
r_252 = Call(rnd_18, V.Undef, seed_247);
sh_253 = InvokeC(Array_from(NewObj(1).Put("length", n_244).V, Fn((V _arrowThis260, int _argc254, V _a256, V _a257, V _a258, V _a259, V[] _rest255) => {
return ((V)(JsStrBuf.Begin().V(InvokeC(((V)((ToNum(Call(r_252, V.Undef)) * ToNum(w_245)))), "toFixed", ref _ic[82], ((V)(0D)))).S("px ").V(InvokeC(((V)((ToNum(Call(r_252, V.Undef)) * ToNum(h_246)))), "toFixed", ref _ic[83], ((V)(0D)))).S("px 0 ").V(InvokeC(((V)((LtN(Call(r_252, V.Undef), 0.15) ? (ToNum(sz_251) * 0.6) : 0D))), "toFixed", ref _ic[84], ((V)(1D)))).S("px ").V(col_249).End()));
}, 0, "", true)), "join", ref _ic[85], ((V)(",")));
return Call(D_15, V.Undef, p_243, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").V(sz_251).S("px;height:").V(sz_251).S("px;border-radius:50%;box-shadow:").V(sh_253).S(";").End())));
return default;
}, 7, "stars", false);
rain_29 = Fn((V _self261, int _argc262, V p_268, V n_269, V seed_270, V _a267, V[] _rest263) => {
V r_273 = default;
V q_274 = default;
V col_272 = default;
if (_self261.IsNullish) _self261 = GlobalV;
{ V _t271 = _a267; if (_t271.IsUndef) _t271 = ((V)("rgba(200,220,255,0.5)"));
col_272 = _t271; }
r_273 = Call(rnd_18, V.Undef, seed_270);
q_274 = Array_from(NewObj(1).Put("length", n_269).V, FnTup((V _arrowThis281, int _argc275, V _a277, V _a278, V _a279, V _a280, V[] _rest276) => {
return new Tup(((V)((ToNum(Call(r_273, V.Undef)) * 360D))), Call(r_273, V.Undef), ((V)((0.7 + (ToNum(Call(r_273, V.Undef)) * 0.6)))));
}, 0, "", true));
return Call(parts_27, V.Undef, p_268, n_269, ((V)(JsStrBuf.Begin().S("width:1px;height:10px;background:").V(col_272).S(";").End())), V.Null, Fn((V _arrowThis290, int _argc282, V i_288, V t_289, V _a286, V _a287, V[] _rest283) => {
V x_291 = default;
V o_292 = default;
V s_293 = default;
double y_294 = 0;
{ V _t295 = GetK(q_274, i_288);
{ V _t296 = ListOf(_t295);
{ V _t297 = GetIdx(_t296, 0D);
x_291 = _t297; }
{ V _t298 = GetIdx(_t296, 1D);
o_292 = _t298; }
{ V _t299 = GetIdx(_t296, 2D);
s_293 = _t299; }
} }
y_294 = (((((ToNum(t_289) * 260D) * ToNum(s_293)) + (ToNum(o_292) * 220D)) % 220D) - 20D);
return NewObj(3).Put("x", ((V)(((ToNum(x_291) - (y_294 * 0.25)) % 330D)))).Put("y", ((V)(y_294))).Put("r", ((V)(14D))).V;
return default;
}, 2, "", true));
return default;
}, 4, "rain", false);
film_32 = Fn((V _self300, int _argc301, V S_307, V _a304, V _a305, V _a306, V[] _rest302) => {
V root_310 = default;
V blk_311 = default;
V upd_312 = default;
V o_309 = default;
if (_self300.IsNullish) _self300 = GlobalV;
{ V _t308 = _a304; if (_t308.IsUndef) _t308 = NewObj(0).V;
o_309 = _t308; }
upd_312 = Fn((V _self313, int _argc314, V t_320, V _a317, V _a318, V _a319, V[] _rest315) => {
V act_321 = default;
V r_322 = default;
if (_self313.IsNullish) _self313 = GlobalV;
act_321 = V.Null;
InvokeC(S_307, "forEach", ref _ic[93], Fn((V _arrowThis330, int _argc323, V s_329, V _a326, V _a327, V _a328, V[] _rest324) => {
V on_331 = default;
on_331 = ((Ge(t_320, GetC(s_329, "a", ref _ic[86])) && Lt(t_320, GetC(s_329, "b", ref _ic[87]))) ? V.True : V.False);
if (Truthy((on_331 is var _t332 && !Truthy(_t332) ? _t332 : (!(Truthy(GetC(s_329, "L", ref _ic[88]))) ? V.True : V.False)))) {
Set(s_329, "L", Call(D_15, V.Undef, root_310, ((V)("inset:0;overflow:hidden;"))));
Set(s_329, "u", (InvokeC(s_329, "mk", ref _ic[90], GetC(s_329, "L", ref _ic[89])) is var _t340 && Truthy(_t340) ? _t340 : Fn((V _arrowThis339, int _argc333, V _a335, V _a336, V _a337, V _a338, V[] _rest334) => {

return default;
}, 0, "", true)));
}
if (Truthy(GetC(s_329, "L", ref _ic[91]))) {
Call(show_16, V.Undef, GetC(s_329, "L", ref _ic[92]), on_331);
}
if (Truthy(on_331)) {
act_321 = s_329;
}
return default;
}, 1, "", true));
if (Truthy(act_321)) {
V f_341 = default;
double d_342 = 0;
InvokeC(act_321, "u", ref _ic[95], ((V)((ToNum(t_320) - ToNum(GetC(act_321, "a", ref _ic[94]))))), t_320);
f_341 = (GetC(act_321, "fade", ref _ic[96]) is var _t343 && !_t343.IsNullish ? _t343 : ((V)(0.4)));
d_342 = Min(((ToNum(t_320) - ToNum(GetC(act_321, "a", ref _ic[97]))) + (SEq(GetC(act_321, "inF", ref _ic[98]), (false ? V.True : V.False)) ? 9D : 0D)), ((ToNum(GetC(act_321, "b", ref _ic[99])) - ToNum(t_320)) + (SEq(GetC(act_321, "outF", ref _ic[100]), (false ? V.True : V.False)) ? 9D : 0D)));
Set(GetC(blk_311, "style", ref _ic[102]), "opacity", InvokeC(((V)((GtN(f_341, 0D) ? (1D - ToNum(Call(cl_8, V.Undef, ((V)((d_342 / ToNum(f_341))))))) : 0D))), "toFixed", ref _ic[101], ((V)(3D))));
} else {
Set(GetC(blk_311, "style", ref _ic[103]), "opacity", ((V)("1")));
}
r_322 = (Truthy((act_321 is var _t344 && !Truthy(_t344) ? _t344 : GetC(act_321, "lit", ref _ic[106]))) ? InvokeC(act_321, "lit", ref _ic[105], ((V)((ToNum(t_320) - ToNum(GetC(act_321, "a", ref _ic[104])))))) : V.Null);
return NewObj(2).Put("rgb", (((act_321 is var _t345 && !Truthy(_t345) ? _t345 : GetC(act_321, "rgb", ref _ic[107])) is var _t346 && Truthy(_t346) ? _t346 : GetC(o_309, "rgb", ref _ic[108])) is var _t347 && Truthy(_t347) ? _t347 : ((V)("200,210,255")))).Put("lit", ((V)((ToNum((r_322.IsNullish ? ((V)(0.8)) : r_322)) * (1D - ToNum(GetC(GetC(blk_311, "style", ref _ic[109]), "opacity", ref _ic[110]))))))).V;
return default;
}, 1, "upd", false);
root_310 = Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;left:0;top:0;width:320px;height:180px;overflow:hidden;background:").V((GetC(o_309, "bg", ref _ic[111]) is var _t348 && Truthy(_t348) ? _t348 : ((V)("#000")))).S(";font-family:'Fredoka',sans-serif;font-weight:600;").End())));
blk_311 = Call(D_15, V.Undef, root_310, ((V)("inset:0;background:#000;opacity:0;z-index:90;pointer-events:none;")));
InvokeC(S_307, "forEach", ref _ic[112], Fn((V _arrowThis356, int _argc349, V s_355, V _a352, V _a353, V _a354, V[] _rest350) => {
Set(s_355, "L", V.Null);
Set(s_355, "u", V.Null);
return default;
}, 1, "", true));
return NewObj(2).Put("root", root_310).Put("upd", upd_312).V;
return default;
}, 2, "film", false);
snd_34 = Fn((V _self357, int _argc358, V Q_364, V _a361, V _a362, V _a363, V[] _rest359) => {
V I_365 = default;
if (_self357.IsNullish) _self357 = GlobalV;
I_365 = NewObj(36).Put("tone", Fn((V _arrowThis376, int _argc366, V t_372, V f_373, V d_374, V o_375, V[] _rest367) => {
return InvokeC(Q_364, "tone", ref _ic[113], t_372, f_373, d_374, o_375);
}, 4, "tone", true)).Put("noise", Fn((V _arrowThis386, int _argc377, V t_383, V d_384, V o_385, V _a382, V[] _rest378) => {
return InvokeC(Q_364, "noise", ref _ic[114], t_383, d_384, o_385);
}, 3, "noise", true)).Put("pluck", Fn((V _arrowThis399, int _argc387, V t_393, V m_394, V _a391, V _a392, V[] _rest388) => {
V d_396 = default;
V v_398 = default;
{ V _t395 = _a391; if (_t395.IsUndef) _t395 = ((V)(0.25));
d_396 = _t395; }
{ V _t397 = _a392; if (_t397.IsUndef) _t397 = ((V)(0.08));
v_398 = _t397; }
InvokeC(Q_364, "tone", ref _ic[115], t_393, ((V)(H400(ToNum(m_394)))), d_396, NewObj(3).Put("type", ((V)("triangle"))).Put("vol", v_398).Put("at", ((V)(0.003))).V);
InvokeC(Q_364, "tone", ref _ic[116], t_393, ((V)((H400(ToNum(m_394)) * 2D))), ((V)((ToNum(d_396) * 0.4))), NewObj(2).Put("vol", ((V)((ToNum(v_398) * 0.2)))).Put("at", ((V)(0.002))).V);
return default;
}, 4, "pluck", true)).Put("piano", Fn((V _arrowThis414, int _argc402, V t_408, V m_409, V _a406, V _a407, V[] _rest403) => {
V d_411 = default;
V v_413 = default;
{ V _t410 = _a406; if (_t410.IsUndef) _t410 = ((V)(0.5));
d_411 = _t410; }
{ V _t412 = _a407; if (_t412.IsUndef) _t412 = ((V)(0.08));
v_413 = _t412; }
InvokeC(Q_364, "tone", ref _ic[117], t_408, ((V)(H400(ToNum(m_409)))), d_411, NewObj(3).Put("type", ((V)("triangle"))).Put("vol", v_413).Put("at", ((V)(0.003))).V);
InvokeC(Q_364, "tone", ref _ic[118], t_408, ((V)((H400(ToNum(m_409)) * 1.003))), ((V)((ToNum(d_411) * 0.8))), NewObj(2).Put("vol", ((V)((ToNum(v_413) * 0.5)))).Put("at", ((V)(0.003))).V);
return default;
}, 4, "piano", true)).Put("pad", Fn((V _arrowThis430, int _argc415, V t_421, V ms_422, V d_423, V _a420, V[] _rest416) => {
V v_425 = default;
V ty_427 = default;
V lp_429 = default;
{ V _t424 = _a420; if (_t424.IsUndef) _t424 = ((V)(0.03));
v_425 = _t424; }
{ V _t426 = (_argc415 > 4 ? _rest416[0] : V.Undef); if (_t426.IsUndef) _t426 = ((V)("sawtooth"));
ty_427 = _t426; }
{ V _t428 = (_argc415 > 5 ? _rest416[1] : V.Undef); if (_t428.IsUndef) _t428 = ((V)(900D));
lp_429 = _t428; }
return InvokeC(ms_422, "forEach", ref _ic[120], Fn((V _arrowThis439, int _argc431, V m_437, V i_438, V _a435, V _a436, V[] _rest432) => {
return InvokeC(Q_364, "tone", ref _ic[119], t_421, ((V)((H400(ToNum(m_437)) * (1D + (NumTruthy((ToNum(i_438) % 2D)) ? 0.003 : (-0.003)))))), d_423, NewObj(6).Put("type", ty_427).Put("lp", lp_429).Put("vol", v_425).Put("at", ((V)(Min(0.6, (ToNum(d_423) * 0.3))))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(4.5)), ((V)(1.5)))).V);
}, 2, "", true));
}, 6, "pad", true)).Put("str", Fn((V _arrowThis451, int _argc440, V t_446, V m_447, V d_448, V _a445, V[] _rest441) => {
V v_450 = default;
{ V _t449 = _a445; if (_t449.IsUndef) _t449 = ((V)(0.05));
v_450 = _t449; }
return InvokeC(Q_364, "tone", ref _ic[121], t_446, ((V)(H400(ToNum(m_447)))), d_448, NewObj(6).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(1700D))).Put("vol", v_450).Put("at", ((V)(Min(0.25, (ToNum(d_448) * 0.3))))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(5.5)), ((V)((H400(ToNum(m_447)) * 0.006))))).V);
}, 4, "str", true)).Put("brass", Fn((V _arrowThis463, int _argc452, V t_458, V m_459, V d_460, V _a457, V[] _rest453) => {
V v_462 = default;
{ V _t461 = _a457; if (_t461.IsUndef) _t461 = ((V)(0.06));
v_462 = _t461; }
return InvokeC(Q_364, "tone", ref _ic[122], t_458, ((V)(H400(ToNum(m_459)))), d_460, NewObj(6).Put("type", ((V)("square"))).Put("lp", ((V)(1300D))).Put("vol", v_462).Put("at", ((V)(0.04))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(5D)), ((V)((H400(ToNum(m_459)) * 0.004))))).V);
}, 4, "brass", true)).Put("lead", Fn((V _arrowThis475, int _argc464, V t_470, V m_471, V d_472, V _a469, V[] _rest465) => {
V v_474 = default;
{ V _t473 = _a469; if (_t473.IsUndef) _t473 = ((V)(0.07));
v_474 = _t473; }
InvokeC(Q_364, "tone", ref _ic[123], t_470, ((V)(H400(ToNum(m_471)))), d_472, NewObj(6).Put("type", ((V)("square"))).Put("lp", ((V)(2400D))).Put("vol", v_474).Put("at", ((V)(0.01))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(5.5)), ((V)((H400(ToNum(m_471)) * 0.005))))).V);
InvokeC(Q_364, "tone", ref _ic[124], t_470, ((V)(H400(ToNum(Add(m_471, ((V)(12D))))))), ((V)((ToNum(d_472) * 0.8))), NewObj(3).Put("type", ((V)("triangle"))).Put("vol", ((V)((ToNum(v_474) * 0.3)))).Put("at", ((V)(0.01))).V);
return default;
}, 4, "lead", true)).Put("voice", Fn((V _arrowThis487, int _argc476, V t_482, V m_483, V d_484, V _a481, V[] _rest477) => {
V v_486 = default;
{ V _t485 = _a481; if (_t485.IsUndef) _t485 = ((V)(0.07));
v_486 = _t485; }
InvokeC(Q_364, "tone", ref _ic[125], t_482, ((V)(H400(ToNum(m_483)))), d_484, NewObj(6).Put("type", ((V)("triangle"))).Put("lp", ((V)(2000D))).Put("vol", v_486).Put("at", ((V)(0.04))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(5.8)), ((V)((H400(ToNum(m_483)) * 0.012))))).V);
InvokeC(Q_364, "tone", ref _ic[126], t_482, ((V)((H400(ToNum(m_483)) * 2.01))), d_484, NewObj(3).Put("vol", ((V)((ToNum(v_486) * 0.25)))).Put("at", ((V)(0.05))).Put("sus", ((V)(1D))).V);
return default;
}, 4, "voice", true)).Put("theremin", Fn((V _arrowThis500, int _argc488, V t_494, V f0_495, V f1_496, V d_497, V[] _rest489) => {
V v_499 = default;
{ V _t498 = (_argc488 > 4 ? _rest489[0] : V.Undef); if (_t498.IsUndef) _t498 = ((V)(0.06));
v_499 = _t498; }
return InvokeC(Q_364, "tone", ref _ic[127], t_494, f0_495, d_497, NewObj(6).Put("to", f1_496).Put("slide", d_497).Put("vol", v_499).Put("at", ((V)(0.15))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(6D)), ((V)((ToNum(f0_495) * 0.02))))).V);
}, 5, "theremin", true)).Put("bell", Fn((V _arrowThis513, int _argc501, V t_507, V m_508, V _a505, V _a506, V[] _rest502) => {
V d_510 = default;
V v_512 = default;
{ V _t509 = _a505; if (_t509.IsUndef) _t509 = ((V)(0.8));
d_510 = _t509; }
{ V _t511 = _a506; if (_t511.IsUndef) _t511 = ((V)(0.07));
v_512 = _t511; }
InvokeC(Q_364, "tone", ref _ic[128], t_507, ((V)(H400(ToNum(m_508)))), d_510, NewObj(1).Put("vol", v_512).V);
InvokeC(Q_364, "tone", ref _ic[129], t_507, ((V)((H400(ToNum(m_508)) * 2.76))), ((V)((ToNum(d_510) * 0.4))), NewObj(1).Put("vol", ((V)((ToNum(v_512) * 0.25)))).V);
return default;
}, 4, "bell", true)).Put("bass", Fn((V _arrowThis526, int _argc514, V t_520, V m_521, V _a518, V _a519, V[] _rest515) => {
V d_523 = default;
V v_525 = default;
{ V _t522 = _a518; if (_t522.IsUndef) _t522 = ((V)(0.25));
d_523 = _t522; }
{ V _t524 = _a519; if (_t524.IsUndef) _t524 = ((V)(0.16));
v_525 = _t524; }
return InvokeC(Q_364, "tone", ref _ic[130], t_520, ((V)(H400(ToNum(m_521)))), d_523, NewObj(4).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(480D))).Put("vol", v_525).Put("at", ((V)(0.008))).V);
}, 4, "bass", true)).Put("sub", Fn((V _arrowThis539, int _argc527, V t_533, V m_534, V _a531, V _a532, V[] _rest528) => {
V d_536 = default;
V v_538 = default;
{ V _t535 = _a531; if (_t535.IsUndef) _t535 = ((V)(0.5));
d_536 = _t535; }
{ V _t537 = _a532; if (_t537.IsUndef) _t537 = ((V)(0.2));
v_538 = _t537; }
return InvokeC(Q_364, "tone", ref _ic[131], t_533, ((V)(H400(ToNum(m_534)))), d_536, NewObj(2).Put("vol", v_538).Put("at", ((V)(0.01))).V);
}, 4, "sub", true)).Put("kick", Fn((V _arrowThis549, int _argc540, V t_546, V _a543, V _a544, V _a545, V[] _rest541) => {
V v_548 = default;
{ V _t547 = _a543; if (_t547.IsUndef) _t547 = ((V)(0.7));
v_548 = _t547; }
return InvokeC(Q_364, "tone", ref _ic[132], t_546, ((V)(150D)), ((V)(0.3)), NewObj(4).Put("to", ((V)(42D))).Put("slide", ((V)(0.12))).Put("vol", v_548).Put("at", ((V)(0.002))).V);
}, 2, "kick", true)).Put("snare", Fn((V _arrowThis559, int _argc550, V t_556, V _a553, V _a554, V _a555, V[] _rest551) => {
V v_558 = default;
{ V _t557 = _a553; if (_t557.IsUndef) _t557 = ((V)(0.25));
v_558 = _t557; }
InvokeC(Q_364, "noise", ref _ic[133], t_556, ((V)(0.15)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(1800D))).Put("q", ((V)(0.8))).Put("vol", v_558).V);
InvokeC(Q_364, "tone", ref _ic[134], t_556, ((V)(220D)), ((V)(0.08)), NewObj(3).Put("to", ((V)(160D))).Put("vol", ((V)((ToNum(v_558) * 0.5)))).Put("type", ((V)("triangle"))).V);
return default;
}, 2, "snare", true)).Put("hat", Fn((V _arrowThis569, int _argc560, V t_566, V _a563, V _a564, V _a565, V[] _rest561) => {
V v_568 = default;
{ V _t567 = _a563; if (_t567.IsUndef) _t567 = ((V)(0.05));
v_568 = _t567; }
return InvokeC(Q_364, "noise", ref _ic[135], t_566, ((V)(0.04)), NewObj(2).Put("f", ((V)(7500D))).Put("vol", v_568).V);
}, 2, "hat", true)).Put("clap", Fn((V _arrowThis579, int _argc570, V t_576, V _a573, V _a574, V _a575, V[] _rest571) => {
V v_578 = default;
{ V _t577 = _a573; if (_t577.IsUndef) _t577 = ((V)(0.2));
v_578 = _t577; }
return InvokeC(Arr(((V)(0D)), ((V)(0.012)), ((V)(0.024))), "forEach", ref _ic[137], Fn((V _arrowThis587, int _argc580, V d_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return InvokeC(Q_364, "noise", ref _ic[136], Add(t_576, d_586), ((V)(0.06)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(1400D))).Put("q", ((V)(1.2))).Put("vol", v_578).V);
}, 1, "", true));
}, 2, "clap", true)).Put("crash", Fn((V _arrowThis597, int _argc588, V t_594, V _a591, V _a592, V _a593, V[] _rest589) => {
V v_596 = default;
{ V _t595 = _a591; if (_t595.IsUndef) _t595 = ((V)(0.13));
v_596 = _t595; }
return InvokeC(Q_364, "noise", ref _ic[138], t_594, ((V)(1.4)), NewObj(2).Put("f", ((V)(4200D))).Put("vol", v_596).V);
}, 2, "crash", true)).Put("timp", Fn((V _arrowThis607, int _argc598, V t_604, V _a601, V _a602, V _a603, V[] _rest599) => {
V v_606 = default;
{ V _t605 = _a601; if (_t605.IsUndef) _t605 = ((V)(0.4));
v_606 = _t605; }
return InvokeC(Q_364, "tone", ref _ic[139], t_604, ((V)(90D)), ((V)(0.9)), NewObj(4).Put("to", ((V)(70D))).Put("slide", ((V)(0.6))).Put("vol", v_606).Put("at", ((V)(0.004))).V);
}, 2, "timp", true)).Put("boom", Fn((V _arrowThis617, int _argc608, V t_614, V _a611, V _a612, V _a613, V[] _rest609) => {
V v_616 = default;
{ V _t615 = _a611; if (_t615.IsUndef) _t615 = ((V)(0.5));
v_616 = _t615; }
InvokeC(Q_364, "tone", ref _ic[140], t_614, ((V)(70D)), ((V)(1.2)), NewObj(4).Put("to", ((V)(30D))).Put("slide", ((V)(1D))).Put("vol", v_616).Put("at", ((V)(0.01))).V);
InvokeC(Q_364, "noise", ref _ic[141], t_614, ((V)(1D)), NewObj(4).Put("ft", ((V)("lowpass"))).Put("f", ((V)(600D))).Put("fTo", ((V)(80D))).Put("vol", ((V)((ToNum(v_616) * 0.5)))).V);
return default;
}, 2, "boom", true)).Put("thunder", Fn((V _arrowThis627, int _argc618, V t_624, V _a621, V _a622, V _a623, V[] _rest619) => {
V v_626 = default;
{ V _t625 = _a621; if (_t625.IsUndef) _t625 = ((V)(0.35));
v_626 = _t625; }
InvokeC(Q_364, "noise", ref _ic[142], t_624, ((V)(2.2)), NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(900D))).Put("fTo", ((V)(90D))).Put("vol", v_626).Put("at", ((V)(0.02))).V);
InvokeC(Q_364, "noise", ref _ic[143], Add(t_624, ((V)(0.05))), ((V)(0.25)), NewObj(3).Put("ft", ((V)("bandpass"))).Put("f", ((V)(2400D))).Put("vol", ((V)((ToNum(v_626) * 0.5)))).V);
return default;
}, 2, "thunder", true)).Put("whoosh", Fn((V _arrowThis639, int _argc628, V t_634, V _a631, V _a632, V _a633, V[] _rest629) => {
V d_636 = default;
V v_638 = default;
{ V _t635 = _a631; if (_t635.IsUndef) _t635 = ((V)(0.5));
d_636 = _t635; }
{ V _t637 = _a632; if (_t637.IsUndef) _t637 = ((V)(0.08));
v_638 = _t637; }
return InvokeC(Q_364, "noise", ref _ic[144], t_634, d_636, NewObj(6).Put("ft", ((V)("bandpass"))).Put("f", ((V)(600D))).Put("fTo", ((V)(3000D))).Put("q", ((V)(1.1))).Put("vol", v_638).Put("at", ((V)((ToNum(d_636) * 0.45)))).V);
}, 3, "whoosh", true)).Put("poof", Fn((V _arrowThis649, int _argc640, V t_646, V _a643, V _a644, V _a645, V[] _rest641) => {
V v_648 = default;
{ V _t647 = _a643; if (_t647.IsUndef) _t647 = ((V)(0.2));
v_648 = _t647; }
InvokeC(Q_364, "noise", ref _ic[145], t_646, ((V)(0.5)), NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(3000D))).Put("fTo", ((V)(300D))).Put("vol", v_648).Put("at", ((V)(0.01))).V);
InvokeC(Q_364, "tone", ref _ic[146], t_646, ((V)(300D)), ((V)(0.3)), NewObj(4).Put("to", ((V)(900D))).Put("slide", ((V)(0.2))).Put("vol", ((V)((ToNum(v_648) * 0.3)))).Put("type", ((V)("triangle"))).V);
return default;
}, 2, "poof", true)).Put("sparkle", Fn((V _arrowThis661, int _argc650, V t_656, V _a653, V _a654, V _a655, V[] _rest651) => {
V m_658 = default;
V v_660 = default;
{ V _t657 = _a653; if (_t657.IsUndef) _t657 = ((V)(84D));
m_658 = _t657; }
{ V _t659 = _a654; if (_t659.IsUndef) _t659 = ((V)(0.04));
v_660 = _t659; }
return InvokeC(Arr(((V)(0D)), ((V)(4D)), ((V)(7D)), ((V)(12D)), ((V)(16D))), "forEach", ref _ic[148], Fn((V _arrowThis670, int _argc662, V d_668, V i_669, V _a666, V _a667, V[] _rest663) => {
return InvokeC(I_365, "bell", ref _ic[147], Add(t_656, ((V)((ToNum(i_669) * 0.05)))), Add(m_658, d_668), ((V)(0.5)), v_660);
}, 2, "", true));
}, 3, "sparkle", true)).Put("zap", Fn((V _arrowThis680, int _argc671, V t_677, V _a674, V _a675, V _a676, V[] _rest672) => {
V v_679 = default;
{ V _t678 = _a674; if (_t678.IsUndef) _t678 = ((V)(0.08));
v_679 = _t678; }
return InvokeC(Q_364, "tone", ref _ic[149], t_677, ((V)(1800D)), ((V)(0.18)), NewObj(6).Put("to", ((V)(220D))).Put("slide", ((V)(0.16))).Put("type", ((V)("square"))).Put("lp", ((V)(3000D))).Put("vol", v_679).Put("at", ((V)(0.002))).V);
}, 2, "zap", true)).Put("boing", Fn((V _arrowThis690, int _argc681, V t_687, V _a684, V _a685, V _a686, V[] _rest682) => {
V v_689 = default;
{ V _t688 = _a684; if (_t688.IsUndef) _t688 = ((V)(0.1));
v_689 = _t688; }
return InvokeC(Q_364, "tone", ref _ic[150], t_687, ((V)(180D)), ((V)(0.4)), NewObj(5).Put("to", ((V)(520D))).Put("slide", ((V)(0.12))).Put("type", ((V)("triangle"))).Put("vol", v_689).Put("vib", Arr(((V)(14D)), ((V)(40D)))).V);
}, 2, "boing", true)).Put("pop", Fn((V _arrowThis700, int _argc691, V t_697, V _a694, V _a695, V _a696, V[] _rest692) => {
V v_699 = default;
{ V _t698 = _a694; if (_t698.IsUndef) _t698 = ((V)(0.12));
v_699 = _t698; }
return InvokeC(Q_364, "tone", ref _ic[151], t_697, ((V)(600D)), ((V)(0.08)), NewObj(4).Put("to", ((V)(1400D))).Put("slide", ((V)(0.05))).Put("vol", v_699).Put("at", ((V)(0.002))).V);
}, 2, "pop", true)).Put("splash", Fn((V _arrowThis710, int _argc701, V t_707, V _a704, V _a705, V _a706, V[] _rest702) => {
V v_709 = default;
{ V _t708 = _a704; if (_t708.IsUndef) _t708 = ((V)(0.2));
v_709 = _t708; }
InvokeC(Q_364, "noise", ref _ic[152], t_707, ((V)(0.6)), NewObj(6).Put("ft", ((V)("bandpass"))).Put("f", ((V)(1200D))).Put("fTo", ((V)(400D))).Put("q", ((V)(0.7))).Put("vol", v_709).Put("at", ((V)(0.01))).V);
{
double k_711 = 0;
k_711 = 0D;
while (true) {
if (!((k_711 < 4D))) break;
InvokeC(Q_364, "tone", ref _ic[153], Add(Add(t_707, ((V)(0.1))), ((V)((k_711 * 0.07)))), ((V)((900D + (k_711 * 260D)))), ((V)(0.06)), NewObj(3).Put("to", ((V)((1400D + (k_711 * 200D))))).Put("slide", ((V)(0.05))).Put("vol", ((V)(0.04))).V);
k_711++;
}
}
return default;
}, 2, "splash", true)).Put("hoot", Fn((V _arrowThis722, int _argc713, V t_719, V _a716, V _a717, V _a718, V[] _rest714) => {
V v_721 = default;
{ V _t720 = _a716; if (_t720.IsUndef) _t720 = ((V)(0.08));
v_721 = _t720; }
InvokeC(Q_364, "tone", ref _ic[154], t_719, ((V)(380D)), ((V)(0.3)), NewObj(4).Put("to", ((V)(330D))).Put("slide", ((V)(0.3))).Put("vol", v_721).Put("at", ((V)(0.04))).V);
InvokeC(Q_364, "tone", ref _ic[155], Add(t_719, ((V)(0.38))), ((V)(360D)), ((V)(0.45)), NewObj(4).Put("to", ((V)(300D))).Put("slide", ((V)(0.4))).Put("vol", v_721).Put("at", ((V)(0.04))).V);
return default;
}, 2, "hoot", true)).Put("rumble", Fn((V _arrowThis733, int _argc723, V t_729, V d_730, V _a727, V _a728, V[] _rest724) => {
V v_732 = default;
{ V _t731 = _a727; if (_t731.IsUndef) _t731 = ((V)(0.1));
v_732 = _t731; }
return InvokeC(Q_364, "noise", ref _ic[156], t_729, d_730, NewObj(5).Put("ft", ((V)("lowpass"))).Put("f", ((V)(220D))).Put("vol", v_732).Put("at", ((V)((ToNum(d_730) * 0.3)))).Put("sus", ((V)(1D))).V);
}, 3, "rumble", true)).Put("steam", Fn((V _arrowThis745, int _argc734, V t_740, V _a737, V _a738, V _a739, V[] _rest735) => {
V d_742 = default;
V v_744 = default;
{ V _t741 = _a737; if (_t741.IsUndef) _t741 = ((V)(0.8));
d_742 = _t741; }
{ V _t743 = _a738; if (_t743.IsUndef) _t743 = ((V)(0.08));
v_744 = _t743; }
return InvokeC(Q_364, "noise", ref _ic[157], t_740, d_742, NewObj(3).Put("f", ((V)(3500D))).Put("vol", v_744).Put("at", ((V)(0.02))).V);
}, 3, "steam", true)).Put("alarm", Fn((V _arrowThis757, int _argc746, V t_752, V _a749, V _a750, V _a751, V[] _rest747) => {
V n_754 = default;
V v_756 = default;
{ V _t753 = _a749; if (_t753.IsUndef) _t753 = ((V)(4D));
n_754 = _t753; }
{ V _t755 = _a750; if (_t755.IsUndef) _t755 = ((V)(0.05));
v_756 = _t755; }
{
double k_758 = 0;
k_758 = 0D;
while (true) {
if (!(Lt(((V)(k_758)), n_754))) break;
InvokeC(Q_364, "tone", ref _ic[158], Add(t_752, ((V)((k_758 * 0.5)))), ((V)(880D)), ((V)(0.45)), NewObj(5).Put("to", ((V)(620D))).Put("slide", ((V)(0.45))).Put("type", ((V)("square"))).Put("lp", ((V)(1800D))).Put("vol", v_756).V);
k_758++;
}
}
return default;
}, 3, "alarm", true)).Put("chirp", Fn((V _arrowThis769, int _argc760, V t_766, V _a763, V _a764, V _a765, V[] _rest761) => {
V v_768 = default;
{ V _t767 = _a763; if (_t767.IsUndef) _t767 = ((V)(0.04));
v_768 = _t767; }
return InvokeC(Q_364, "tone", ref _ic[159], t_766, ((V)(2400D)), ((V)(0.08)), NewObj(3).Put("to", ((V)(3400D))).Put("slide", ((V)(0.06))).Put("vol", v_768).V);
}, 2, "chirp", true)).Put("bee", Fn((V _arrowThis780, int _argc770, V t_776, V d_777, V _a774, V _a775, V[] _rest771) => {
V v_779 = default;
{ V _t778 = _a774; if (_t778.IsUndef) _t778 = ((V)(0.025));
v_779 = _t778; }
return InvokeC(Q_364, "tone", ref _ic[160], t_776, ((V)(220D)), d_777, NewObj(6).Put("type", ((V)("sawtooth"))).Put("lp", ((V)(900D))).Put("vol", v_779).Put("at", ((V)(0.05))).Put("sus", ((V)(1D))).Put("vib", Arr(((V)(22D)), ((V)(18D)))).V);
}, 3, "bee", true)).Put("sneeze", Fn((V _arrowThis788, int _argc781, V t_787, V _a784, V _a785, V _a786, V[] _rest782) => {
InvokeC(Q_364, "tone", ref _ic[161], t_787, ((V)(500D)), ((V)(0.3)), NewObj(5).Put("to", ((V)(800D))).Put("slide", ((V)(0.3))).Put("type", ((V)("triangle"))).Put("vol", ((V)(0.05))).Put("at", ((V)(0.1))).V);
InvokeC(Q_364, "noise", ref _ic[162], Add(t_787, ((V)(0.55))), ((V)(0.3)), NewObj(4).Put("ft", ((V)("bandpass"))).Put("f", ((V)(2500D))).Put("fTo", ((V)(900D))).Put("vol", ((V)(0.3))).V);
return default;
}, 1, "sneeze", true)).Put("beat", Fn((V _arrowThis799, int _argc789, V t0_795, V t1_796, V B_797, V fn_798, V[] _rest790) => {
{
double i_800 = 0;
V t_801 = default;
i_800 = 0D;
t_801 = t0_795;
while (true) {
if (!(LtN(t_801, (ToNum(t1_796) - 0.001)))) break;
Call(fn_798, V.Undef, t_801, ((V)(i_800)));
i_800++;
t_801 = Add(t_801, B_797);
}
}
return default;
}, 4, "beat", true)).V;
return I_365;
return default;
}, 1, "snd", false);
if (Truthy(GetC(G("window"), "MK", ref _ic[163]))) {
return default;
}
if (!(Truthy(InvokeC(G("document"), "querySelector", ref _ic[164], ((V)("link[data-mk-font]")))))) {
V l_803 = default;
l_803 = InvokeC(G("document"), "createElement", ref _ic[165], ((V)("link")));
Set(l_803, "rel", ((V)("stylesheet")));
Set(l_803, "href", ((V)("vendor/css/g-4725e77b0cee.css")));
InvokeC(l_803, "setAttribute", ref _ic[166], ((V)("data-mk-font")), ((V)("1")));
InvokeC(GetC(G("document"), "head", ref _ic[167]), "appendChild", ref _ic[168], l_803);
}
cl_8 = Fn((V _arrowThis815, int _argc804, V v_810, V _a807, V _a808, V _a809, V[] _rest805) => {
V a_812 = default;
V b_814 = default;
{ V _t811 = _a807; if (_t811.IsUndef) _t811 = ((V)(0D));
a_812 = _t811; }
{ V _t813 = _a808; if (_t813.IsUndef) _t813 = ((V)(1D));
b_814 = _t813; }
return ((V)(Max(ToNum(a_812), Min(ToNum(b_814), ToNum(v_810)))));
}, 3, "", true);
lerp_9 = Fn((V _arrowThis825, int _argc816, V a_822, V b_823, V u_824, V _a821, V[] _rest817) => {
return Add(a_822, ((V)(((ToNum(b_823) - ToNum(a_822)) * ToNum(u_824)))));
}, 3, "", true);
E_10 = NewObj(5).Put("lin", Fn((V _arrowThis833, int _argc826, V x_832, V _a829, V _a830, V _a831, V[] _rest827) => {
return x_832;
}, 1, "lin", true)).Put("in", Fn((V _arrowThis841, int _argc834, V x_840, V _a837, V _a838, V _a839, V[] _rest835) => {
return ((V)((ToNum(x_840) * ToNum(x_840))));
}, 1, "in", true)).Put("out", Fn((V _arrowThis849, int _argc842, V x_848, V _a845, V _a846, V _a847, V[] _rest843) => {
return ((V)((1D - Pow((1D - ToNum(x_848)), 3D))));
}, 1, "out", true)).Put("io", Fn((V _arrowThis857, int _argc850, V x_856, V _a853, V _a854, V _a855, V[] _rest851) => {
return ((V)((LtN(x_856, 0.5) ? (((4D * ToNum(x_856)) * ToNum(x_856)) * ToNum(x_856)) : (1D - (Pow((((-2D) * ToNum(x_856)) + 2D), 3D) / 2D)))));
}, 1, "io", true)).Put("back", Fn((V _arrowThis865, int _argc858, V x_864, V _a861, V _a862, V _a863, V[] _rest859) => {
double c1_866 = 0;
double c3_867 = 0;
c1_866 = 1.70158;
c3_867 = (c1_866 + 1D);
return ((V)(((1D + (c3_867 * Pow((ToNum(x_864) - 1D), 3D))) + (c1_866 * Pow((ToNum(x_864) - 1D), 2D)))));
return default;
}, 1, "back", true)).V;
P_11 = Fn((V _arrowThis879, int _argc868, V t_874, V a_875, V b_876, V _a873, V[] _rest869) => {
V e_878 = default;
{ V _t877 = _a873; if (_t877.IsUndef) _t877 = GetC(E_10, "out", ref _ic[169]);
e_878 = _t877; }
return Call(e_878, V.Undef, Call(cl_8, V.Undef, ((V)(((ToNum(t_874) - ToNum(a_875)) / (ToNum(b_876) - ToNum(a_875)))))));
}, 4, "", true);
kf_12 = Fn((V _arrowThis890, int _argc880, V t_886, V K_887, V _a884, V _a885, V[] _rest881) => {
V e_889 = default;
{ V _t888 = _a884; if (_t888.IsUndef) _t888 = GetC(E_10, "io", ref _ic[170]);
e_889 = _t888; }
if (Le(t_886, GetIdx(GetIdx(K_887, 0D), 0D))) {
return GetIdx(GetIdx(K_887, 0D), 1D);
}
{
double i_891 = 0;
i_891 = 1D;
while (true) {
if (!(Lt(((V)(i_891)), GetC(K_887, "length", ref _ic[171])))) break;
if (Le(t_886, GetIdx(GetIdx(K_887, i_891), 0D))) {
V a_893 = default;
V b_894 = default;
a_893 = GetIdx(K_887, (i_891 - 1D));
b_894 = GetIdx(K_887, i_891);
return Call(lerp_9, V.Undef, GetIdx(a_893, 1D), GetIdx(b_894, 1D), Call(e_889, V.Undef, ((V)(((ToNum(t_886) - ToNum(GetIdx(a_893, 0D))) / ToNum((((V)((ToNum(GetIdx(b_894, 0D)) - ToNum(GetIdx(a_893, 0D))))) is var _t896 && Truthy(_t896) ? _t896 : ((V)(1D)))))))));
}
i_891++;
}
}
return GetIdx(GetIdx(K_887, (ToNum(GetC(K_887, "length", ref _ic[172])) - 1D)), 1D);
return default;
}, 3, "", true);
win_13 = Fn((V _arrowThis908, int _argc897, V t_903, V a_904, V b_905, V _a902, V[] _rest898) => {
V f_907 = default;
{ V _t906 = _a902; if (_t906.IsUndef) _t906 = ((V)(0.3));
f_907 = _t906; }
return Call(cl_8, V.Undef, ((V)(Min(((ToNum(t_903) - ToNum(a_904)) / ToNum(f_907)), ((ToNum(b_905) - ToNum(t_903)) / ToNum(f_907))))));
}, 4, "", true);
D_15 = Fn((V _arrowThis918, int _argc909, V p_915, V css_916, V html_917, V _a914, V[] _rest910) => {
return Call(el_14, V.Undef, ((V)("div")), ((V)(JsStrBuf.Begin().S("position:absolute;").V(css_916).End())), p_915, html_917);
}, 3, "", true);
show_16 = Fn((V _arrowThis927, int _argc919, V n_925, V on_926, V _a923, V _a924, V[] _rest920) => {
V d_928 = default;
d_928 = ((V)((Truthy(on_926) ? "block" : "none")));
if (!SEq(GetC(GetC(n_925, "style", ref _ic[173]), "display", ref _ic[174]), d_928)) {
Set(GetC(n_925, "style", ref _ic[175]), "display", d_928);
}
return default;
}, 2, "", true);
put_17 = Fn((V _arrowThis944, int _argc929, V n_935, V x_936, V y_937, V _a934, V[] _rest930) => {
V k_939 = default;
V r_941 = default;
V o_943 = default;
{ V _t938 = _a934; if (_t938.IsUndef) _t938 = ((V)(1D));
k_939 = _t938; }
{ V _t940 = (_argc929 > 4 ? _rest930[0] : V.Undef); if (_t940.IsUndef) _t940 = ((V)(0D));
r_941 = _t940; }
{ V _t942 = (_argc929 > 5 ? _rest930[1] : V.Undef); if (_t942.IsUndef) _t942 = ((V)(1D));
o_943 = _t942; }
if (LeN(o_943, 0.002)) {
Call(show_16, V.Undef, n_935, (false ? V.True : V.False));
return default;
}
Call(show_16, V.Undef, n_935, (true ? V.True : V.False));
Set(GetC(n_935, "style", ref _ic[177]), "opacity", InvokeC(o_943, "toFixed", ref _ic[176], ((V)(3D))));
Set(GetC(n_935, "style", ref _ic[182]), "transform", ((V)(JsStrBuf.Begin().S("translate(").V(InvokeC(x_936, "toFixed", ref _ic[178], ((V)(2D)))).S("px,").V(InvokeC(y_937, "toFixed", ref _ic[179], ((V)(2D)))).S("px) translate(-50%,-50%) rotate(").V(InvokeC(r_941, "toFixed", ref _ic[180], ((V)(2D)))).S("deg) scale(").V(InvokeC(k_939, "toFixed", ref _ic[181], ((V)(3D)))).S(")").End())));
return default;
}, 6, "", true);
rnd_18 = Fn((V _arrowThis952, int _argc945, V s_951, V _a948, V _a949, V _a950, V[] _rest946) => {
return Fn((V _arrowThis959, int _argc953, V _a955, V _a956, V _a957, V _a958, V[] _rest954) => {
V x_960 = default;
s_951 = ((V)(((double)(ToInt32(ToNum(s_951)) | ToInt32(0D)))));
s_951 = ((V)(((double)(ToInt32(ToNum(Add(s_951, ((V)(1831565813D))))) | ToInt32(0D)))));
x_960 = InvokeC(G("Math"), "imul", ref _ic[183], ((V)(((double)(ToInt32(ToNum(s_951)) ^ ToInt32(((double)(ToUint32(ToNum(s_951)) >> (int)(ToUint32(15D) & 31)))))))), ((V)(((double)(ToInt32(1D) | ToInt32(ToNum(s_951)))))));
x_960 = ((V)(((double)(ToInt32(ToNum(Add(x_960, InvokeC(G("Math"), "imul", ref _ic[184], ((V)(((double)(ToInt32(ToNum(x_960)) ^ ToInt32(((double)(ToUint32(ToNum(x_960)) >> (int)(ToUint32(7D) & 31)))))))), ((V)(((double)(ToInt32(61D) | ToInt32(ToNum(x_960)))))))))) ^ ToInt32(ToNum(x_960))))));
return ((V)((((double)(ToUint32(((double)(ToInt32(ToNum(x_960)) ^ ToInt32(((double)(ToUint32(ToNum(x_960)) >> (int)(ToUint32(14D) & 31))))))) >> (int)(ToUint32(0D) & 31))) / 4294967296D)));
return default;
}, 0, "", true);
}, 1, "", true);
art_19 = Fn((V _arrowThis969, int _argc961, V k_967, V v_968, V _a965, V _a966, V[] _rest962) => {
return ((V)(JsStrBuf.Begin().S("export/tripo/").V(k_967).S("/").V(k_967).S("-").V(v_968).S(".svg").End()));
}, 2, "", true);
SPIN_20 = Arr(((V)("front")), ((V)("right")), ((V)("back")), ((V)("left")));
lines_26 = Fn((V _arrowThis980, int _argc970, V fn_976, V t_977, V L_978, V at_979, V[] _rest971) => {
V q_981 = default;
V p_982 = default;
q_981 = InvokeC(L_978, "find", ref _ic[185], Fn((V _arrowThis990, int _argc983, V l_989, V _a986, V _a987, V _a988, V[] _rest984) => {
return ((Ge(t_977, GetIdx(l_989, 0D)) && Lt(t_977, GetIdx(l_989, 1D))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_981))) {
Call(fn_976, V.Undef, V.Null);
return default;
}
p_982 = (GetK(at_979, GetIdx(q_981, 3D)) is var _t991 && Truthy(_t991) ? _t991 : Arr(((V)(160D)), ((V)(60D))));
Call(fn_976, V.Undef, GetIdx(q_981, 2D), GetIdx(p_982, 0D), GetIdx(p_982, 1D), Call(win_13, V.Undef, t_977, GetIdx(q_981, 0D), GetIdx(q_981, 1D), ((V)(0.18))));
return default;
}, 4, "", true);
lightning_30 = Fn((V _arrowThis1000, int _argc992, V t_998, V T_999, V _a996, V _a997, V[] _rest993) => {
double v_1001 = 0;
v_1001 = 0D;
InvokeC(T_999, "forEach", ref _ic[186], Fn((V _arrowThis1009, int _argc1002, V a_1008, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
double d_1010 = 0;
d_1010 = (ToNum(t_998) - ToNum(a_1008));
if (((d_1010 >= 0D) && (d_1010 < 0.6))) {
v_1001 = Max(v_1001, (((d_1010 < 0.06) ? 1D : ((d_1010 < 0.12) ? 0.2 : ((d_1010 < 0.18) ? 0.9 : 0D))) + (Max(0D, (0.5 - d_1010)) * 0.6)));
}
return default;
}, 1, "", true));
return ((V)(v_1001));
return default;
}, 2, "", true);
glow_31 = Fn((V _arrowThis1022, int _argc1011, V p_1017, V c_1018, V r_1019, V _a1016, V[] _rest1012) => {
V css_1021 = default;
{ V _t1020 = _a1016; if (_t1020.IsUndef) _t1020 = ((V)(""));
css_1021 = _t1020; }
return Call(D_15, V.Undef, p_1017, ((V)(JsStrBuf.Begin().S("left:0;top:0;width:").N((2D * ToNum(r_1019))).S("px;height:").N((2D * ToNum(r_1019))).S("px;border-radius:50%;background:radial-gradient(circle,").V(c_1018).S(" 0%,rgba(0,0,0,0) 68%);display:none;pointer-events:none;").V(css_1021).End())));
}, 4, "", true);
mtof_33 = Fn((V _arrowThis1029, int _argc1023, V m_401, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
return ((V)((440D * Pow(2D, ((ToNum(m_401) - 69D) / 12D)))));
}, 1, "", true);
Set(G("window"), "MK", NewObj(27).Put("cl", cl_8).Put("lerp", lerp_9).Put("E", E_10).Put("P", P_11).Put("kf", kf_12).Put("win", win_13).Put("el", el_14).Put("D", D_15).Put("show", show_16).Put("put", put_17).Put("rnd", rnd_18).Put("art", art_19).Put("SPIN", SPIN_20).Put("actor", actor_21).Put("pose", pose_22).Put("go", go_23).Put("dance", dance_24).Put("bub", bub_25).Put("lines", lines_26).Put("parts", parts_27).Put("stars", stars_28).Put("rain", rain_29).Put("lightning", lightning_30).Put("glow", glow_31).Put("film", film_32).Put("snd", snd_34).Put("mtof", mtof_33).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
