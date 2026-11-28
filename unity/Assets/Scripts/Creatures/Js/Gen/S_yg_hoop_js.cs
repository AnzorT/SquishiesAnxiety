// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // eo (yg-hoop.js:30), called directly
        static double H857(double u_858) { return (1D - ((1D - u_858) * (1D - u_858))); }
        // ei (yg-hoop.js:30), called directly
        static double H1099(double u_909) { return (u_909 * u_909); }
        static readonly IC[] _ic = new IC[336];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V SFX_21 = default;
V ICON_22 = default;
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1])))) || !(Truthy(GetC(YG_16, "cam", ref _ic[2]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t23 = YG_16;
if (_t23.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t23));
{ V _t24 = Get(_t23, "S");
S_17 = _t24; }
{ V _t25 = Get(_t23, "cl");
cl_18 = _t25; }
{ V _t26 = Get(_t23, "lerp");
lerp_19 = _t26; }
{ V _t27 = Get(_t23, "r2");
r2_20 = _t27; }
{ V _t28 = Get(_t23, "SFX");
SFX_21 = _t28; } }
ICON_22 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"58\" width=\"120\" height=\"26\" fill=\"#9fdc6e\"/><path d=\"M14 84L36 58H84L106 84Z\" fill=\"#d9d4cc\"/>", "<rect x=\"57\" y=\"22\" width=\"5\" height=\"40\" rx=\"2\" fill=\"#3a3a44\"/><rect x=\"38\" y=\"8\" width=\"44\" height=\"28\" rx=\"3\" fill=\"#fff\" stroke=\"#e8483c\" stroke-width=\"2.5\"/><rect x=\"51\" y=\"18\" width=\"18\" height=\"12\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"2\"/>", "<ellipse cx=\"60\" cy=\"34\" rx=\"10\" ry=\"3\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/><path d=\"M51 35L54 46H66L69 35M55 35L57 46M65 35L63 46M60 35V46\" stroke=\"#fff\" stroke-width=\"1.2\" fill=\"none\"/>", "<circle cx=\"34\" cy=\"40\" r=\"9\" fill=\"#f07a2e\"/><path d=\"M25 40H43M34 31V49M27.5 33.5Q34 40 27.5 46.5M40.5 33.5Q34 40 40.5 46.5\" stroke=\"#7a3410\" stroke-width=\"1.2\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _ic[335], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire. At 20 points the hoop starts to move.")))).Put("make", Fn((V _self29, int _argc30, V ctx_36, V _a33, V _a34, V _a35, V[] _rest31) => {
V bg_37 = default;
V fg_38 = default;
V W_39 = default;
V H_40 = default;
V P_41 = default;
double G_42 = 0;
double BR_43 = 0;
double RR_44 = 0;
double RT_45 = 0;
double RY_46 = 0;
double RZ_47 = 0;
double BZ_48 = 0;
double PZ_49 = 0;
double GZ_50 = 0;
double DW_51 = 0;
double FZ_52 = 0;
double PX_53 = 0;
double TH_54 = 0;
Tup HOLD_55 = default;
Tup REL_56 = default;
double THROW_57 = 0;
double PULL_58 = 0;
double DT_59 = 0;
double LIFE_60 = 0;
V SM_61 = default;
V eo_62 = default;
V ei_63 = default;
double L0_64 = 0;
double PH0_65 = 0;
V vMid_66 = default;
V vOf_67 = default;
double AMP_68 = 0;
double W1_69 = 0;
double W2_70 = 0;
V M_71 = default;
V hxAt_72 = default;
V court_73 = default;
V drawCourt_74 = default;
V shG_75 = default;
V hoopG_76 = default;
V backG_77 = default;
V slotB_78 = default;
V frontG_79 = default;
V pathG_80 = default;
V slotH_81 = default;
V bandG_82 = default;
V hx_83 = default;
double netSw_84 = 0;
V netAt_85 = default;
V lastHx_86 = default;
V drawHoop_87 = default;
V stepB_88 = default;
V sim_89 = default;
V posAt_90 = default;
V me_91 = default;
Tup f0_92 = default;
V meSh_93 = default;
V balls_94 = default;
V held_95 = default;
V nextAt_96 = default;
double streak_97 = 0;
double fire_98 = 0;
V cheerT_99 = default;
V missT_100 = default;
double made_101 = 0;
V tNow_102 = default;
V aim_103 = default;
V thr_104 = default;
V lastThrow_105 = default;
V clangAt_106 = default;
V mkBall_107 = default;
V drawBall_108 = default;
V pullOf_109 = default;
V drawPath_110 = default;
V release_111 = default;
V launch_112 = default;
V basket_113 = default;
V missed_114 = default;
V schedule_115 = default;
V poseMe_116 = default;
V pawsAt_117 = default;
V api_118 = default;
if (_self29.IsNullish) _self29 = GlobalV;
drawCourt_74 = Fn((V _self119, int _argc120, V sv_126, V _a123, V _a124, V _a125, V[] _rest121) => {
V q_127 = default;
V ln_128 = default;
V wp_129 = default;
V wr_130 = default;
V k0_131 = default;
V yAt_132 = default;
V yF_133 = default;
V yT_134 = default;
V pa_135 = default;
if (_self119.IsNullish) _self119 = GlobalV;
q_127 = Fn((V _arrowThis145, int _argc136, V pts_142, V a_143, V p_144, V _a141, V[] _rest137) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_142, "map", ref _ic[3], Fn((V _arrowThis159, int _argc146, V _a148, V _a149, V _a150, V _a151, V[] _rest147) => {
Tup s_160 = default;
V x_154 = default;
V z_156 = default;
V y_158 = default;
{ V _t152 = ListOf(_a148);
{ V _t153 = GetIdx(_t152, 0D);
x_154 = _t153; }
{ V _t155 = GetIdx(_t152, 1D);
z_156 = _t155; }
{ V _t157 = GetIdx(_t152, 2D);
y_158 = _t157; }
}
s_160 = CallT(P_41, V.Undef, x_154, (y_158 is var _t161 && Truthy(_t161) ? _t161 : ((V)(0D))), z_156);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_160.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_160.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[4], ((V)("L")))).S("Z").End()))).V, a_143), (p_144 is var _t162 && Truthy(_t162) ? _t162 : sv_126));
}, 3, "", true);
ln_128 = Fn((V _arrowThis172, int _argc163, V pts_169, V a_170, V p_171, V _a168, V[] _rest164) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_169, "map", ref _ic[5], Fn((V _arrowThis186, int _argc173, V _a175, V _a176, V _a177, V _a178, V[] _rest174) => {
Tup s_187 = default;
V x_181 = default;
V z_183 = default;
V y_185 = default;
{ V _t179 = ListOf(_a175);
{ V _t180 = GetIdx(_t179, 0D);
x_181 = _t180; }
{ V _t182 = GetIdx(_t179, 1D);
z_183 = _t182; }
{ V _t184 = GetIdx(_t179, 2D);
y_185 = _t184; }
}
s_187 = CallT(P_41, V.Undef, x_181, (y_185 is var _t188 && Truthy(_t188) ? _t188 : ((V)(0D))), z_183);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_187.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_187.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[6], ((V)("L")))).End()))).Put("fill", ((V)("none"))).V, a_170), (p_171 is var _t189 && Truthy(_t189) ? _t189 : sv_126));
}, 3, "", true);
wp_129 = Fn((V _arrowThis198, int _argc190, V x_196, V y_197, V _a194, V _a195, V[] _rest191) => {
return Call(P_41, V.Undef, x_196, y_197, ((V)(GZ_50)));
}, 2, "", true);
wr_130 = Fn((V _arrowThis211, int _argc199, V x0_205, V y0_206, V x1_207, V y1_208, V[] _rest200) => {
Tup A_212 = default;
Tup B_213 = default;
V a_209 = default;
V p_210 = default;
a_209 = (_argc199 > 4 ? _rest200[0] : V.Undef);
p_210 = (_argc199 > 5 ? _rest200[1] : V.Undef);
A_212 = CallT(wp_129, V.Undef, x0_205, y1_208);
B_213 = CallT(wp_129, V.Undef, x1_207, y0_206);
return Call(S_17, V.Undef, ((V)("rect")), Object_assign(NewObj(4).Put("x", Call(r2_20, V.Undef, A_212.Get(0))).Put("y", Call(r2_20, V.Undef, A_212.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)((ToNum(B_213.Get(0)) - ToNum(A_212.Get(0))))))).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(B_213.Get(1)) - ToNum(A_212.Get(1))))))).V, a_209), (p_210 is var _t214 && Truthy(_t214) ? _t214 : sv_126));
return default;
}, 6, "", true);
k0_131 = CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(2);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_126), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S("<clipPath id=\"hcDrive\"><path d=\"M").V(InvokeC(InvokeC(Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), "map", ref _ic[7], Fn((V _arrowThis226, int _argc215, V _a217, V _a218, V _a219, V _a220, V[] _rest216) => {
Tup s_227 = default;
V x_223 = default;
V z_225 = default;
{ V _t221 = ListOf(_a217);
{ V _t222 = GetIdx(_t221, 0D);
x_223 = _t222; }
{ V _t224 = GetIdx(_t221, 1D);
z_225 = _t224; }
}
s_227 = CallT(P_41, V.Undef, x_223, ((V)(0D)), z_225);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_227.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_227.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[8], ((V)("L")))).S("Z\"/></clipPath>").End())));
yAt_132 = Fn((V _arrowThis235, int _argc228, V z_234, V _a231, V _a232, V _a233, V[] _rest229) => {
return CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), z_234).Get(1);
}, 1, "", true);
yF_133 = Call(yAt_132, V.Undef, ((V)(26D)));
yT_134 = Call(yAt_132, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_39, ((V)(40D)))).Put("height", Add(yT_134, ((V)(40D)))).Put("fill", ((V)("url(#hcSky)"))).V, sv_126);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", ((V)(90D))).Put("cy", ((V)(40D))).Put("r", ((V)(130D))).Put("fill", ((V)("url(#hcSun)"))).V, sv_126);
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _ic[10], Fn((V _arrowThis249, int _argc236, V _a238, V _a239, V _a240, V _a241, V[] _rest237) => {
V g_250 = default;
V x_244 = default;
V y_246 = default;
V k_248 = default;
{ V _t242 = ListOf(_a238);
{ V _t243 = GetIdx(_t242, 0D);
x_244 = _t243; }
{ V _t245 = GetIdx(_t242, 1D);
y_246 = _t245; }
{ V _t247 = GetIdx(_t242, 2D);
k_248 = _t247; }
}
g_250 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_244).S(" ").V(y_246).S(") scale(").V(k_248).S(")").End()))).Put("opacity", ((V)(0.9))).V, sv_126);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _ic[9], Fn((V _arrowThis264, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
V a_259 = default;
V b_261 = default;
V r_263 = default;
{ V _t257 = ListOf(_a253);
{ V _t258 = GetIdx(_t257, 0D);
a_259 = _t258; }
{ V _t260 = GetIdx(_t257, 1D);
b_261 = _t260; }
{ V _t262 = GetIdx(_t257, 2D);
r_263 = _t262; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_259).Put("cy", b_261).Put("r", r_263).Put("fill", ((V)("#ffffff"))).V, g_250);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M-44 18H52"))).Put("stroke", ((V)("#dcefff"))).Put("stroke-width", ((V)(6D))).Put("stroke-linecap", ((V)("round"))).V, g_250);
return default;
}, 1, "", true));
{
JsStrBuf d_265 = null;
d_265 = JsStrBuf.Local(JsStrBuf.Begin().S("M-20 ").V(Call(r2_20, V.Undef, Add(yF_133, ((V)(6D))))).End());
{
double x_266 = 0;
x_266 = (-20D);
while (true) {
if (!(Le(((V)(x_266)), Add(W_39, ((V)(20D)))))) break;
d_265.S("Q").N((x_266 + 7D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yF_133) - 22D) - ((x_266 * 37D) % 23D)))))).S(" ").N((x_266 + 14D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yF_133) - 12D) - ((x_266 * 53D) % 11D))))));
x_266 = (x_266 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S(d_265.Str).S("V").V(Call(r2_20, V.Undef, Add(yT_134, ((V)(10D))))).S("H-20Z").End()))).Put("fill", ((V)("#8fbf9a"))).Put("opacity", ((V)(0.75))).V, sv_126);
}
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _ic[11], Fn((V _arrowThis279, int _argc268, V _a270, V _a271, V _a272, V _a273, V[] _rest269) => {
V y_280 = default;
V x_276 = default;
V k_278 = default;
{ V _t274 = ListOf(_a270);
{ V _t275 = GetIdx(_t274, 0D);
x_276 = _t275; }
{ V _t277 = GetIdx(_t274, 1D);
k_278 = _t277; }
}
y_280 = Add(yF_133, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_276) - (34D * ToNum(k_278)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (22D * ToNum(k_278))))))).S("L").V(x_276).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (44D * ToNum(k_278))))))).S("L").V(Add(x_276, ((V)((34D * ToNum(k_278)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (22D * ToNum(k_278))))))).S("V").V(Call(r2_20, V.Undef, y_280)).S("H").N((ToNum(x_276) - (34D * ToNum(k_278)))).S("Z").End()))).Put("fill", ((V)("#c9a596"))).Put("opacity", ((V)(0.8))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_276) - (40D * ToNum(k_278)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (18D * ToNum(k_278))))))).S("L").V(x_276).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (48D * ToNum(k_278))))))).S("L").V(Add(x_276, ((V)((40D * ToNum(k_278)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_280) - (18D * ToNum(k_278))))))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#a87a6a"))).Put("stroke-width", ((V)(3D))).Put("opacity", ((V)(0.8))).V, sv_126);
return default;
}, 1, "", true));
{
JsStrBuf d_281 = null;
d_281 = JsStrBuf.Local(JsStrBuf.Begin().S("M-20 ").V(Call(r2_20, V.Undef, Add(yT_134, ((V)(8D))))).End());
{
double x_282 = 0;
x_282 = (-20D);
while (true) {
if (!(Le(((V)(x_282)), Add(W_39, ((V)(20D)))))) break;
d_281.S("Q").N((x_282 + 9D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yT_134) - 18D) - ((x_282 * 29D) % 19D)))))).S(" ").N((x_282 + 18D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yT_134) - 6D) - ((x_282 * 41D) % 9D))))));
x_282 = (x_282 + 18D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S(d_281.Str).S("V").V(Call(r2_20, V.Undef, Add(yT_134, ((V)(26D))))).S("H-20Z").End()))).Put("fill", ((V)("#5f9e5a"))).V, sv_126);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", Call(r2_20, V.Undef, yT_134)).Put("width", Add(W_39, ((V)(40D)))).Put("height", H_40).Put("fill", ((V)("url(#hcLawn)"))).V, sv_126);
{
double i_284 = 0;
i_284 = (-18D);
while (true) {
if (!((i_284 <= 18D))) break;
double x0_286 = 0;
x0_286 = (i_284 * 0.9);
Call(q_127, V.Undef, Arr(Arr(((V)(x0_286)), ((V)((-1D)))), Arr(((V)((x0_286 + 0.45))), ((V)((-1D)))), Arr(((V)((x0_286 + 0.45))), ((V)(GZ_50))), Arr(((V)(x0_286)), ((V)(GZ_50)))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.06))).V);
i_284++;
}
}
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_50 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_50 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_50 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_50 + 1.6))), ((V)(0.95)))), "forEach", ref _ic[13], Fn((V _arrowThis300, int _argc287, V _a289, V _a290, V _a291, V _a292, V[] _rest288) => {
Tup p_301 = default;
double k_302 = 0;
V x_295 = default;
V z_297 = default;
V kk_299 = default;
{ V _t293 = ListOf(_a289);
{ V _t294 = GetIdx(_t293, 0D);
x_295 = _t294; }
{ V _t296 = GetIdx(_t293, 1D);
z_297 = _t296; }
{ V _t298 = GetIdx(_t293, 2D);
kk_299 = _t298; }
}
p_301 = CallT(P_41, V.Undef, x_295, ((V)(0D)), z_297);
k_302 = (ToNum(p_301.Get(2)) * ToNum(kk_299));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_301.Get(0)) - (0.12 * k_302)))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_301.Get(1)) - (2.2 * k_302)))))).Put("width", Call(r2_20, V.Undef, ((V)((0.24 * k_302))))).Put("height", Call(r2_20, V.Undef, ((V)((2.2 * k_302))))).Put("fill", ((V)("#7a5034"))).V, sv_126);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _ic[12], Fn((V _arrowThis318, int _argc303, V _a305, V _a306, V _a307, V _a308, V[] _rest304) => {
V a_311 = default;
V b_313 = default;
V r_315 = default;
V c_317 = default;
{ V _t309 = ListOf(_a305);
{ V _t310 = GetIdx(_t309, 0D);
a_311 = _t310; }
{ V _t312 = GetIdx(_t309, 1D);
b_313 = _t312; }
{ V _t314 = GetIdx(_t309, 2D);
r_315 = _t314; }
{ V _t316 = GetIdx(_t309, 3D);
c_317 = _t316; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_301.Get(0), ((V)((ToNum(a_311) * k_302)))))).Put("cy", Call(r2_20, V.Undef, Add(p_301.Get(1), ((V)((ToNum(b_313) * k_302)))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_315) * k_302))))).Put("fill", c_317).V, sv_126);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-7D)))), Arr(((V)(3.5)), ((V)(17D)))), "forEach", ref _ic[14], Fn((V _arrowThis330, int _argc319, V _a321, V _a322, V _a323, V _a324, V[] _rest320) => {
V x0_327 = default;
V x1_329 = default;
{ V _t325 = ListOf(_a321);
{ V _t326 = GetIdx(_t325, 0D);
x0_327 = _t326; }
{ V _t328 = GetIdx(_t325, 1D);
x1_329 = _t328; }
}
Call(q_127, V.Undef, Arr(Arr(x0_327, ((V)((GZ_50 + 0.4))), ((V)(0D))), Arr(x1_329, ((V)((GZ_50 + 0.4))), ((V)(0D))), Arr(x1_329, ((V)((GZ_50 + 0.4))), ((V)(1.7))), Arr(x0_327, ((V)((GZ_50 + 0.4))), ((V)(1.7)))), NewObj(1).Put("fill", ((V)("#e9d8bd"))).V);
{
V x_331 = default;
x_331 = x0_327;
while (true) {
if (!(Le(x_331, x1_329))) break;
Call(ln_128, V.Undef, Arr(Arr(x_331, ((V)((GZ_50 + 0.4))), ((V)(0D))), Arr(x_331, ((V)((GZ_50 + 0.4))), ((V)(1.72)))), NewObj(2).Put("stroke", ((V)("#cdb796"))).Put("stroke-width", ((V)(1D))).V);
x_331 = Add(x_331, ((V)(0.36)));
}
}
Call(ln_128, V.Undef, Arr(Arr(x0_327, ((V)((GZ_50 + 0.4))), ((V)(1.3))), Arr(x1_329, ((V)((GZ_50 + 0.4))), ((V)(1.3)))), NewObj(2).Put("stroke", ((V)("#cdb796"))).Put("stroke-width", ((V)(1.6))).V);
Call(ln_128, V.Undef, Arr(Arr(x0_327, ((V)((GZ_50 + 0.4))), ((V)(1.7))), Arr(x1_329, ((V)((GZ_50 + 0.4))), ((V)(1.7)))), NewObj(2).Put("stroke", ((V)("#fff4e0"))).Put("stroke-width", ((V)(2D))).V);
return default;
}, 1, "", true));
Call(q_127, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(2.75)))), NewObj(1).Put("fill", ((V)("url(#hcWall)"))).V);
{
V g_333 = default;
g_333 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#dccdb3"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.9))).V, sv_126);
{
double y_334 = 0;
y_334 = 0.25;
while (true) {
if (!((y_334 < 2.7))) break;
Call(ln_128, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(y_334))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(y_334)))), NewObj(0).V, g_333);
y_334 = (y_334 + 0.24);
}
}
}
Call(q_127, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_50)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_50)), ((V)(0.16)))), NewObj(1).Put("fill", ((V)("#bdb3a6"))).V);
Call(q_127, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.72))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.72))), Arr(((V)(3.4)), ((V)(GZ_50)), ((V)(3.5))), Arr(((V)((-6.9))), ((V)(GZ_50)), ((V)(3.5)))), NewObj(1).Put("fill", ((V)("url(#hcRoof)"))).V);
{
V g_336 = default;
g_336 = Call(S_17, V.Undef, ((V)("g")), NewObj(3).Put("stroke", ((V)("#8a4434"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.55))).V, sv_126);
{
double y_337 = 0;
y_337 = 2.9;
while (true) {
if (!((y_337 < 3.5))) break;
Call(ln_128, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(GZ_50)), ((V)(y_337))), Arr(((V)(3.6)), ((V)(GZ_50)), ((V)(y_337)))), NewObj(0).V, g_336);
y_337 = (y_337 + 0.17);
}
}
}
Call(q_127, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_50)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_50)), ((V)(4.05)))), NewObj(3).Put("fill", ((V)("#f6eedf"))).Put("stroke", ((V)("#dccdb3"))).Put("stroke-width", ((V)(1D))).V);
{
Tup a_339 = default;
Tup b_340 = default;
Tup c_341 = default;
a_339 = CallT(wp_129, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_340 = CallT(wp_129, V.Undef, ((V)(0D)), ((V)(4.2)));
c_341 = CallT(wp_129, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_339.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_339.Get(1))).S("L").V(Call(r2_20, V.Undef, b_340.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_340.Get(1))).S("L").V(Call(r2_20, V.Undef, c_341.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_341.Get(1))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a4e3e"))).Put("stroke-width", ((V)(4.5))).Put("stroke-linejoin", ((V)("round"))).V, sv_126);
}
{
Tup v_342 = default;
v_342 = CallT(wp_129, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(6).Put("cx", Call(r2_20, V.Undef, v_342.Get(0))).Put("cy", Call(r2_20, V.Undef, v_342.Get(1))).Put("r", Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_131)))))).Put("fill", ((V)("#e4d6bf"))).Put("stroke", ((V)("#c9b89c"))).Put("stroke-width", ((V)(1D))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_342.Get(0)) - (0.16 * ToNum(k0_131))))))).S(" ").V(Call(r2_20, V.Undef, v_342.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_342.Get(0), ((V)((0.16 * ToNum(k0_131))))))).S("M").V(Call(r2_20, V.Undef, v_342.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_342.Get(1)) - (0.16 * ToNum(k0_131))))))).S("V").V(Call(r2_20, V.Undef, Add(v_342.Get(1), ((V)((0.16 * ToNum(k0_131))))))).End()))).Put("stroke", ((V)("#c9b89c"))).Put("stroke-width", ((V)(1D))).V, sv_126);
}
Call(q_127, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_50)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_50)), ((V)(2.76)))), NewObj(1).Put("fill", ((V)("#e7e2d8"))).V);
Call(wr_130, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), NewObj(2).Put("fill", ((V)("#3a2a3a"))).Put("opacity", ((V)(0.08))).V);
Call(wr_130, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), NewObj(3).Put("fill", ((V)("#e2ddd2"))).Put("stroke", ((V)("#c9c2b4"))).Put("stroke-width", ((V)(0.6))).V);
Call(wr_130, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), NewObj(1).Put("fill", ((V)("#e6dccb"))).V);
Call(wr_130, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), NewObj(1).Put("fill", ((V)("url(#hcDoor)"))).V);
{
double r_343 = 0;
r_343 = 0D;
while (true) {
if (!((r_343 < 4D))) break;
double y0_345 = 0;
double y1_346 = 0;
y0_345 = (r_343 * 0.53);
y1_346 = (y0_345 + 0.53);
Call(ln_128, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_50)), ((V)(y1_346))), Arr(((V)(1.25)), ((V)(GZ_50)), ((V)(y1_346)))), NewObj(2).Put("stroke", ((V)("#d3c8b4"))).Put("stroke-width", ((V)(1.2))).V);
{
double c_347 = 0;
c_347 = 0D;
while (true) {
if (!((c_347 < 4D))) break;
double x0_349 = 0;
x0_349 = ((-1.18) + (c_347 * 0.6));
if ((r_343 == 3D)) {
Call(wr_130, V.Undef, ((V)((x0_349 + 0.05))), ((V)((y0_345 + 0.14))), ((V)((x0_349 + 0.5))), ((V)((y0_345 + 0.42))), NewObj(3).Put("fill", ((V)("url(#hcGlass)"))).Put("stroke", ((V)("#cfc4b0"))).Put("stroke-width", ((V)(1D))).V);
} else {
Call(wr_130, V.Undef, ((V)((x0_349 + 0.05))), ((V)((y0_345 + 0.1))), ((V)((x0_349 + 0.5))), ((V)((y0_345 + 0.42))), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#d8cdb9"))).Put("stroke-width", ((V)(1D))).V);
}
c_347++;
}
}
r_343++;
}
}
Call(wr_130, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), NewObj(2).Put("fill", ((V)("#9a9488"))).Put("rx", ((V)(1D))).V);
Call(wr_130, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), NewObj(1).Put("fill", ((V)("#7fa3c4"))).V);
Call(wr_130, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), NewObj(1).Put("fill", ((V)("#8fb2d2"))).V);
Call(wr_130, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), NewObj(1).Put("fill", ((V)("url(#hcGlass)"))).V);
{
Tup k_350 = default;
k_350 = CallT(wp_129, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, k_350.Get(0))).Put("cy", Call(r2_20, V.Undef, k_350.Get(1))).Put("r", ((V)(1.6))).Put("fill", ((V)("#e6c060"))).V, sv_126);
}
Call(wr_130, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#ffffff"))).V);
Call(wr_130, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), NewObj(1).Put("fill", ((V)("url(#hcGlass)"))).V);
Call(ln_128, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_50)), ((V)(1.98)))), NewObj(2).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).V);
Call(ln_128, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_50)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_50)), ((V)(1.5)))), NewObj(2).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).V);
Call(wr_130, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#6f8fb0"))).V);
Call(wr_130, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), NewObj(1).Put("fill", ((V)("#6f8fb0"))).V);
Call(wr_130, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), NewObj(1).Put("fill", ((V)("#a8764a"))).V);
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _ic[15], Fn((V _arrowThis362, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
Tup p_363 = default;
V x_359 = default;
V col_361 = default;
{ V _t357 = ListOf(_a353);
{ V _t358 = GetIdx(_t357, 0D);
x_359 = _t358; }
{ V _t360 = GetIdx(_t357, 1D);
col_361 = _t360; }
}
p_363 = CallT(wp_129, V.Undef, x_359, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, p_363.Get(0))).Put("cy", Call(r2_20, V.Undef, p_363.Get(1))).Put("r", ((V)(2.4))).Put("fill", ((V)("#5fa84c"))).V, sv_126);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, p_363.Get(0))).Put("cy", Call(r2_20, V.Undef, ((V)((ToNum(p_363.Get(1)) - 1.5))))).Put("r", ((V)(1.7))).Put("fill", col_361).V, sv_126);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _ic[16], Fn((V _arrowThis371, int _argc364, V x_370, V _a367, V _a368, V _a369, V[] _rest365) => {
Tup p_372 = default;
p_372 = CallT(wp_129, V.Undef, x_370, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_372.Get(0)) - 2.2))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_372.Get(1)) - 4D))))).Put("width", ((V)(4.4))).Put("height", ((V)(7D))).Put("rx", ((V)(1.4))).Put("fill", ((V)("#3a3a44"))).V, sv_126);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(p_372.Get(0)) - 1.4))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_372.Get(1)) - 3D))))).Put("width", ((V)(2.8))).Put("height", ((V)(4.6))).Put("rx", ((V)(0.8))).Put("fill", ((V)("#fff2c4"))).V, sv_126);
return default;
}, 1, "", true));
Call(q_127, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)(GZ_50))), Arr(((V)(3.5)), ((V)((GZ_50 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_50 - 0.5))))), NewObj(1).Put("fill", ((V)("url(#hcAO)"))).V);
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _ic[19], Fn((V _arrowThis380, int _argc373, V x_379, V _a376, V _a377, V _a378, V[] _rest374) => {
Tup p_381 = default;
V k_382 = default;
p_381 = CallT(P_41, V.Undef, x_379, ((V)(0D)), ((V)((GZ_50 - 0.25))));
k_382 = p_381.Get(2);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_381.Get(0)) - (0.16 * ToNum(k_382))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_381.Get(1)) - (0.3 * ToNum(k_382))))))).S("L").V(Call(r2_20, V.Undef, Add(p_381.Get(0), ((V)((0.16 * ToNum(k_382))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_381.Get(1)) - (0.3 * ToNum(k_382))))))).S("L").V(Call(r2_20, V.Undef, Add(p_381.Get(0), ((V)((0.12 * ToNum(k_382))))))).S(" ").V(Call(r2_20, V.Undef, p_381.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_381.Get(0)) - (0.12 * ToNum(k_382))))))).S(" ").V(Call(r2_20, V.Undef, p_381.Get(1))).S("Z").End()))).Put("fill", ((V)("#c96a44"))).V, sv_126);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _ic[17], Fn((V _arrowThis396, int _argc383, V _a385, V _a386, V _a387, V _a388, V[] _rest384) => {
V a_391 = default;
V b_393 = default;
V r_395 = default;
{ V _t389 = ListOf(_a385);
{ V _t390 = GetIdx(_t389, 0D);
a_391 = _t390; }
{ V _t392 = GetIdx(_t389, 1D);
b_393 = _t392; }
{ V _t394 = GetIdx(_t389, 2D);
r_395 = _t394; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_381.Get(0), ((V)((ToNum(a_391) * ToNum(k_382))))))).Put("cy", Call(r2_20, V.Undef, Add(p_381.Get(1), ((V)((ToNum(b_393) * ToNum(k_382))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_395) * ToNum(k_382)))))).Put("fill", ((V)("#58a64a"))).V, sv_126);
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _ic[18], Fn((V _arrowThis409, int _argc397, V _a399, V i_403, V _a401, V _a402, V[] _rest398) => {
V a_406 = default;
V b_408 = default;
{ V _t404 = ListOf(_a399);
{ V _t405 = GetIdx(_t404, 0D);
a_406 = _t405; }
{ V _t407 = GetIdx(_t404, 1D);
b_408 = _t407; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_381.Get(0), ((V)((ToNum(a_406) * ToNum(k_382))))))).Put("cy", Call(r2_20, V.Undef, Add(p_381.Get(1), ((V)((ToNum(b_408) * ToNum(k_382))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_382)))))).Put("fill", GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_403)).V, sv_126);
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-2.1))), ((V)((-16D)))), Arr(((V)(2.05)), ((V)(16D)))), "forEach", ref _ic[21], Fn((V _arrowThis421, int _argc410, V _a412, V _a413, V _a414, V _a415, V[] _rest411) => {
V x0_418 = default;
V x1_420 = default;
{ V _t416 = ListOf(_a412);
{ V _t417 = GetIdx(_t416, 0D);
x0_418 = _t417; }
{ V _t419 = GetIdx(_t416, 1D);
x1_420 = _t419; }
}
{
double x_422 = 0;
x_422 = Min(ToNum(x0_418), ToNum(x1_420));
while (true) {
if (!((x_422 < Max(ToNum(x0_418), ToNum(x1_420))))) break;
Tup p_424 = default;
V k_425 = default;
V g_426 = default;
p_424 = CallT(P_41, V.Undef, ((V)((x_422 + 0.2))), ((V)(0D)), ((V)((GZ_50 - 0.35))));
k_425 = p_424.Get(2);
g_426 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_126);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _ic[20], Fn((V _arrowThis441, int _argc427, V _a429, V i_433, V _a431, V _a432, V[] _rest428) => {
V a_436 = default;
V b_438 = default;
V r_440 = default;
{ V _t434 = ListOf(_a429);
{ V _t435 = GetIdx(_t434, 0D);
a_436 = _t435; }
{ V _t437 = GetIdx(_t434, 1D);
b_438 = _t437; }
{ V _t439 = GetIdx(_t434, 2D);
r_440 = _t439; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_424.Get(0), ((V)((ToNum(a_436) * ToNum(k_425))))))).Put("cy", Call(r2_20, V.Undef, Add(p_424.Get(1), ((V)((ToNum(b_438) * ToNum(k_425))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_440) * ToNum(k_425)))))).Put("fill", ((V)((SEqN(i_433, 1D) ? "#5aa24c" : "#4c9140")))).V, g_426);
}, 2, "", true));
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_424.Get(0)) - (0.05 * ToNum(k_425))))))).Put("cy", Call(r2_20, V.Undef, ((V)((ToNum(p_424.Get(1)) - (0.6 * ToNum(k_425))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_425)))))).Put("fill", ((V)("#7cc46a"))).Put("opacity", ((V)(0.7))).V, g_426);
x_422 = (x_422 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(3D)), ((V)(6.4))), Arr(((V)((-5.2))), ((V)(5.6)))), "forEach", ref _ic[23], Fn((V _arrowThis453, int _argc442, V _a444, V _a445, V _a446, V _a447, V[] _rest443) => {
Tup p_454 = default;
V k_455 = default;
V tx_450 = default;
V tz_452 = default;
{ V _t448 = ListOf(_a444);
{ V _t449 = GetIdx(_t448, 0D);
tx_450 = _t449; }
{ V _t451 = GetIdx(_t448, 1D);
tz_452 = _t451; }
}
p_454 = CallT(P_41, V.Undef, tx_450, ((V)(0D)), tz_452);
k_455 = p_454.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_454.Get(0)) - (0.4 * ToNum(k_455))))))).Put("cy", Call(r2_20, V.Undef, Add(p_454.Get(1), ((V)((0.05 * ToNum(k_455))))))).Put("rx", Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_455)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_455)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.25))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_454.Get(0)) - (0.1 * ToNum(k_455))))))).S(" ").V(Call(r2_20, V.Undef, p_454.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_454.Get(0)) - (0.06 * ToNum(k_455))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_454.Get(1)) - (2D * ToNum(k_455))))))).S("L").V(Call(r2_20, V.Undef, Add(p_454.Get(0), ((V)((0.06 * ToNum(k_455))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_454.Get(1)) - (2D * ToNum(k_455))))))).S("L").V(Call(r2_20, V.Undef, Add(p_454.Get(0), ((V)((0.12 * ToNum(k_455))))))).S(" ").V(Call(r2_20, V.Undef, p_454.Get(1))).S("Z").End()))).Put("fill", ((V)("#7a5034"))).V, sv_126);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _ic[22], Fn((V _arrowThis471, int _argc456, V _a458, V _a459, V _a460, V _a461, V[] _rest457) => {
V a_464 = default;
V b_466 = default;
V r_468 = default;
V c_470 = default;
{ V _t462 = ListOf(_a458);
{ V _t463 = GetIdx(_t462, 0D);
a_464 = _t463; }
{ V _t465 = GetIdx(_t462, 1D);
b_466 = _t465; }
{ V _t467 = GetIdx(_t462, 2D);
r_468 = _t467; }
{ V _t469 = GetIdx(_t462, 3D);
c_470 = _t469; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_454.Get(0), ((V)((ToNum(a_464) * ToNum(k_455))))))).Put("cy", Call(r2_20, V.Undef, Add(p_454.Get(1), ((V)((ToNum(b_466) * ToNum(k_455))))))).Put("r", Call(r2_20, V.Undef, ((V)((ToNum(r_468) * ToNum(k_455)))))).Put("fill", c_470).V, sv_126);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-3.6))), ((V)(2.2))), Arr(((V)(3.3)), ((V)(1.6))), Arr(((V)((-6.4))), ((V)(3.2))), Arr(((V)(5.6)), ((V)(3.4)))), "forEach", ref _ic[24], Fn((V _arrowThis484, int _argc472, V _a474, V i_478, V _a476, V _a477, V[] _rest473) => {
Tup p_485 = default;
V k_486 = default;
V x_481 = default;
V z_483 = default;
{ V _t479 = ListOf(_a474);
{ V _t480 = GetIdx(_t479, 0D);
x_481 = _t480; }
{ V _t482 = GetIdx(_t479, 1D);
z_483 = _t482; }
}
p_485 = CallT(P_41, V.Undef, x_481, ((V)(0D)), z_483);
k_486 = p_485.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, p_485.Get(0))).Put("cy", Call(r2_20, V.Undef, p_485.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_486)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_486)))))).Put("fill", ((V)("#8a5a34"))).Put("opacity", ((V)(0.85))).V, sv_126);
{
double j_487 = 0;
j_487 = 0D;
while (true) {
if (!((j_487 < 7D))) break;
double a_489 = 0;
V c_490 = default;
a_489 = ((-0.55) + (j_487 * 0.18));
c_490 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_478, ((V)(j_487)))) % 4D));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_485.Get(0), ((V)((a_489 * ToNum(k_486))))))).Put("cy", Call(r2_20, V.Undef, ((V)(((ToNum(p_485.Get(1)) - (0.12 * ToNum(k_486))) - ((System.Math.Abs(FdLibm.Sin((j_487 * 1.7))) * 0.1) * ToNum(k_486))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_486)))))).Put("fill", ((V)("#58a64a"))).V, sv_126);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, Add(p_485.Get(0), ((V)((a_489 * ToNum(k_486))))))).Put("cy", Call(r2_20, V.Undef, ((V)(((ToNum(p_485.Get(1)) - (0.2 * ToNum(k_486))) - ((System.Math.Abs(FdLibm.Sin((j_487 * 1.7))) * 0.1) * ToNum(k_486))))))).Put("r", Call(r2_20, V.Undef, ((V)((0.055 * ToNum(k_486)))))).Put("fill", c_490).V, sv_126);
j_487++;
}
}
return default;
}, 2, "", true));
Call(q_127, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("url(#hcCon)"))).V);
{
double y0_491 = 0;
y0_491 = (ToNum(CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_50))).Get(1)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)(0D))).Put("y", Call(r2_20, V.Undef, ((V)(y0_491)))).Put("width", W_39).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(H_40) - y0_491))))).Put("fill", ((V)("#ffffff"))).Put("filter", ((V)("url(#hcGrain)"))).Put("clip-path", ((V)("url(#hcDrive)"))).Put("opacity", ((V)(0.9))).V, sv_126);
}
Call(q_127, V.Undef, Arr(Arr(((V)((-DW_51))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_51) + 0.06))), ((V)(GZ_50))), Arr(((V)((-DW_51))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("#b8b0a2"))).V);
Call(q_127, V.Undef, Arr(Arr(((V)((DW_51 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)((-1D)))), Arr(((V)(DW_51)), ((V)(GZ_50))), Arr(((V)((DW_51 - 0.06))), ((V)(GZ_50)))), NewObj(1).Put("fill", ((V)("#b8b0a2"))).V);
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _ic[25], Fn((V _arrowThis499, int _argc492, V z_498, V _a495, V _a496, V _a497, V[] _rest493) => {
Call(ln_128, V.Undef, Arr(Arr(((V)((-DW_51))), z_498), Arr(((V)(DW_51)), z_498)), NewObj(2).Put("stroke", ((V)("#a89e90"))).Put("stroke-width", Call(r2_20, V.Undef, ((V)(((1.6 * ToNum(CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), z_498).Get(2))) / 100D))))).V);
Call(ln_128, V.Undef, Arr(Arr(((V)((-DW_51))), Add(z_498, ((V)(0.03)))), Arr(((V)(DW_51)), Add(z_498, ((V)(0.03))))), NewObj(3).Put("stroke", ((V)("#f4f0ea"))).Put("stroke-width", Call(r2_20, V.Undef, ((V)(((1.2 * ToNum(CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), z_498).Get(2))) / 100D))))).Put("opacity", ((V)(0.8))).V);
return default;
}, 1, "", true));
Call(ln_128, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_50)))), NewObj(3).Put("stroke", ((V)("#b5ab9c"))).Put("stroke-width", ((V)(1D))).Put("opacity", ((V)(0.6))).V);
Call(ln_128, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), NewObj(3).Put("stroke", ((V)("#8f8578"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.7))).V);
Call(ln_128, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), NewObj(3).Put("stroke", ((V)("#8f8578"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.6))).V);
{
Tup p_500 = default;
V k_501 = default;
p_500 = CallT(P_41, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_501 = p_500.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", Call(r2_20, V.Undef, p_500.Get(0))).Put("cy", Call(r2_20, V.Undef, p_500.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_501)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_501)))))).Put("fill", ((V)("#5a5450"))).Put("opacity", ((V)(0.22))).Put("filter", ((V)("url(#hcBlur)"))).V, sv_126);
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _ic[26], Fn((V _arrowThis517, int _argc502, V _a504, V _a505, V _a506, V _a507, V[] _rest503) => {
Tup p_518 = default;
double k_519 = 0;
V x_510 = default;
V z_512 = default;
V c_514 = default;
V r_516 = default;
{ V _t508 = ListOf(_a504);
{ V _t509 = GetIdx(_t508, 0D);
x_510 = _t509; }
{ V _t511 = GetIdx(_t508, 1D);
z_512 = _t511; }
{ V _t513 = GetIdx(_t508, 2D);
c_514 = _t513; }
{ V _t515 = GetIdx(_t508, 3D);
r_516 = _t515; }
}
p_518 = CallT(P_41, V.Undef, x_510, ((V)(0D)), z_512);
k_519 = (ToNum(p_518.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z"))).Put("fill", c_514).Put("opacity", ((V)(0.85))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_518.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_518.Get(1))).S(") rotate(").V(r_516).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_519 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_519 * 0.7))))).S(")").End()))).V, sv_126);
return default;
}, 1, "", true));
pa_135 = NewObj(4).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.82))).Put("stroke-linejoin", ((V)("round"))).V;
Call(ln_128, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_48 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_48 - 0.02))))), pa_135);
Call(ln_128, V.Undef, Arr(Arr(((V)(((-DW_51) + 0.08))), ((V)(BZ_48))), Arr(((V)((DW_51 - 0.08))), ((V)(BZ_48)))), pa_135);
{
V pts_520 = default;
V p2_521 = default;
pts_520 = Arr();
{
double i_522 = 0;
i_522 = 0D;
while (true) {
if (!((i_522 <= 24D))) break;
double a_524 = 0;
a_524 = ((System.Math.PI * i_522) / 24D);
InvokeC(pts_520, "push", ref _ic[27], Arr(((V)((FdLibm.Cos(a_524) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_524) * 0.9))))));
i_522++;
}
}
Call(ln_128, V.Undef, pts_520, pa_135);
p2_521 = Arr();
{
double i_525 = 0;
i_525 = 0D;
while (true) {
if (!((i_525 <= 24D))) break;
double a_527 = 0;
a_527 = ((System.Math.PI * i_525) / 24D);
InvokeC(p2_521, "push", ref _ic[28], Arr(((V)((FdLibm.Cos(a_527) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_527) * 0.9))))));
i_525++;
}
}
Call(ln_128, V.Undef, p2_521, Object_assign(NewObj(0).V, pa_135, NewObj(2).Put("stroke-dasharray", ((V)("5 6"))).Put("opacity", ((V)(0.6))).V));
}
{
V pts_528 = default;
double R_529 = 0;
pts_528 = Arr();
R_529 = 3.6;
{
double i_530 = 0;
i_530 = 0D;
while (true) {
if (!((i_530 <= 40D))) break;
double a_532 = 0;
double x_533 = 0;
double z_534 = 0;
a_532 = ((-1.05) + ((2.1 * i_530) / 40D));
x_533 = (FdLibm.Sin(a_532) * R_529);
z_534 = (RZ_47 - (FdLibm.Cos(a_532) * R_529));
if ((System.Math.Abs(x_533) <= (DW_51 - 0.1))) {
InvokeC(pts_528, "push", ref _ic[29], Arr(((V)(x_533)), ((V)(z_534))));
}
i_530++;
}
}
Call(ln_128, V.Undef, pts_528, pa_135);
}
{
Tup p_535 = default;
V k_536 = default;
V b_537 = default;
p_535 = CallT(P_41, V.Undef, ((V)(2.25)), ((V)(0D)), ((V)(4.4)));
k_536 = p_535.Get(2);
b_537 = Fn((V _arrowThis546, int _argc538, V dx_544, V dy_545, V _a542, V _a543, V[] _rest539) => {
V cx_547 = default;
V cy_548 = default;
double r_549 = 0;
cx_547 = Add(p_535.Get(0), ((V)((ToNum(dx_544) * ToNum(k_536)))));
cy_548 = Add(p_535.Get(1), ((V)((ToNum(dy_545) * ToNum(k_536)))));
r_549 = (0.12 * ToNum(k_536));
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, cx_547)).Put("cy", Call(r2_20, V.Undef, cy_548)).Put("r", Call(r2_20, V.Undef, ((V)(r_549)))).Put("fill", ((V)("url(#hcBall)"))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_547) - r_549))))).S(" ").V(Call(r2_20, V.Undef, cy_548)).S("H").V(Call(r2_20, V.Undef, Add(cx_547, ((V)(r_549))))).S("M").V(Call(r2_20, V.Undef, cx_547)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_548) - r_549))))).S("V").V(Call(r2_20, V.Undef, Add(cy_548, ((V)(r_549))))).End()))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(0.7))).Put("opacity", ((V)(0.8))).V, sv_126);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(0)) - (0.1 * ToNum(k_536))))))).Put("cy", Call(r2_20, V.Undef, p_535.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_536)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_536)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.25))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(0)) - (0.3 * ToNum(k_536))))))).S(" ").V(Call(r2_20, V.Undef, p_535.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(1)) - (0.55 * ToNum(k_536))))))).S("M").V(Call(r2_20, V.Undef, Add(p_535.Get(0), ((V)((0.3 * ToNum(k_536))))))).S(" ").V(Call(r2_20, V.Undef, p_535.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(1)) - (0.55 * ToNum(k_536))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(0)) - (0.32 * ToNum(k_536))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(1)) - (0.3 * ToNum(k_536))))))).S("H").V(Call(r2_20, V.Undef, Add(p_535.Get(0), ((V)((0.32 * ToNum(k_536))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(0)) - (0.32 * ToNum(k_536))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_535.Get(1)) - (0.55 * ToNum(k_536))))))).S("H").V(Call(r2_20, V.Undef, Add(p_535.Get(0), ((V)((0.32 * ToNum(k_536))))))).End()))).Put("stroke", ((V)("#4a4a56"))).Put("stroke-width", ((V)(1.4))).Put("stroke-linecap", ((V)("round"))).V, sv_126);
Call(b_537, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_537, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_537, V.Undef, ((V)(0.02)), ((V)((-0.15))));
}
{
Tup p_550 = default;
V k_551 = default;
p_550 = CallT(P_41, V.Undef, ((V)((-2.05))), ((V)(0D)), ((V)(3.7)));
k_551 = p_550.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, p_550.Get(0))).Put("cy", Call(r2_20, V.Undef, p_550.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_551)))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_551)))))).Put("fill", ((V)("#2a4a20"))).Put("opacity", ((V)(0.22))).V, sv_126);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(0)) - (0.28 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(1)) - (0.02 * ToNum(k_551))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(0)) - (0.1 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(1)) - (0.1 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_550.Get(0), ((V)((0.02 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(1)) - (0.04 * ToNum(k_551))))))).S("L").V(Call(r2_20, V.Undef, Add(p_550.Get(0), ((V)((0.06 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_550.Get(1), ((V)((0.02 * ToNum(k_551))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(0)) - (0.3 * ToNum(k_551))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_550.Get(1), ((V)((0.04 * ToNum(k_551))))))).S("Z").End()))).Put("fill", ((V)("#ff8fb8"))).Put("stroke", ((V)("#e0608e"))).Put("stroke-width", ((V)(0.8))).V, sv_126);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_20, V.Undef, Add(p_550.Get(0), ((V)((0.1 * ToNum(k_551))))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(1)) - (0.24 * ToNum(k_551))))))).Put("width", Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_551)))))).Put("height", Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_551)))))).Put("rx", ((V)(1.2))).Put("fill", ((V)("#5cc2ff"))).Put("stroke", ((V)("#2f86c8"))).Put("stroke-width", ((V)(0.7))).V, sv_126);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, Add(p_550.Get(0), ((V)((0.11 * ToNum(k_551))))))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(p_550.Get(1)) - (0.29 * ToNum(k_551))))))).Put("width", Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_551)))))).Put("height", Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_551)))))).Put("rx", ((V)(0.8))).Put("fill", ((V)("#f0f4f8"))).V, sv_126);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_39, ((V)(40D)))).Put("height", Add(H_40, ((V)(40D)))).Put("fill", ((V)("url(#hcSun)"))).Put("opacity", ((V)(0.25))).Put("transform", ((V)("translate(-180 -300) scale(2.2)"))).V, sv_126);
return default;
}, 1, "drawCourt", false);
drawHoop_87 = Fn((V _self552, int _argc553, V t_559, V _a556, V _a557, V _a558, V[] _rest554) => {
V moving_560 = default;
V swaying_561 = default;
V sun_562 = default;
V gq_563 = default;
Tup pb_564 = default;
Tup pt_565 = default;
double pw_566 = 0;
Tup pd_567 = default;
Tup a1_568 = default;
Tup a2_569 = default;
Tup a3_570 = default;
Tup a4_571 = default;
Tup b1_572 = default;
Tup b2_573 = default;
double bw_574 = 0;
double bh_575 = 0;
Tup s1_576 = default;
Tup s2_577 = default;
Tup br_578 = default;
Tup c_579 = default;
V arc_580 = default;
double sw_581 = 0;
JsStrBuf nd_582 = null;
V ring_583 = default;
V r0_584 = default;
V r1_585 = default;
V r2b_586 = default;
if (_self552.IsNullish) _self552 = GlobalV;
moving_560 = ((System.Math.Abs((ToNum(hx_83) - ToNum((lastHx_86.IsNullish ? ((V)(1000000000D)) : lastHx_86)))) > 0.0001) ? V.True : V.False);
swaying_561 = (((ToNum(t_559) - ToNum(netAt_85)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_560)) && !(Truthy(swaying_561))) && !lastHx_86.IsNullish)) {
return default;
}
lastHx_86 = hx_83;
Set(backG_77, "innerHTML", ((V)("")));
Set(frontG_79, "innerHTML", ((V)("")));
InvokeC(InvokeC(shG_75, "querySelectorAll", ref _ic[31], ((V)(".hs"))), "forEach", ref _ic[32], Fn((V _arrowThis594, int _argc587, V e_593, V _a590, V _a591, V _a592, V[] _rest588) => {
return InvokeC(e_593, "remove", ref _ic[30]);
}, 1, "", true));
sun_562 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("class", ((V)("hs"))).Put("opacity", ((V)(0.2))).V, shG_75);
InvokeC(shG_75, "insertBefore", ref _ic[34], sun_562, GetC(shG_75, "firstChild", ref _ic[33]));
gq_563 = Fn((V _arrowThis602, int _argc595, V pts_601, V _a598, V _a599, V _a600, V[] _rest596) => {
return Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_601, "map", ref _ic[35], Fn((V _arrowThis614, int _argc603, V _a605, V _a606, V _a607, V _a608, V[] _rest604) => {
Tup s_615 = default;
V x_611 = default;
V z_613 = default;
{ V _t609 = ListOf(_a605);
{ V _t610 = GetIdx(_t609, 0D);
x_611 = _t610; }
{ V _t612 = GetIdx(_t609, 1D);
z_613 = _t612; }
}
s_615 = CallT(P_41, V.Undef, x_611, ((V)(0D)), z_613);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_615.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_615.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[36], ((V)("L")))).S("Z").End()))).Put("fill", ((V)("#2a2034"))).V, sun_562);
}, 1, "", true);
Call(gq_563, V.Undef, Arr(Arr(((V)((ToNum(hx_83) - 0.06))), ((V)(PZ_49))), Arr(Add(hx_83, ((V)(0.06))), ((V)(PZ_49))), Arr(Add(hx_83, ((V)(1.05))), ((V)((PZ_49 - 3.2)))), Arr(Add(hx_83, ((V)(0.93))), ((V)((PZ_49 - 3.2))))));
Call(gq_563, V.Undef, Arr(Arr(Add(hx_83, ((V)(0.95))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_83, ((V)(2.55))), ((V)((PZ_49 - 2.95)))), Arr(Add(hx_83, ((V)(2.75))), ((V)((PZ_49 - 4.05)))), Arr(Add(hx_83, ((V)(1.15))), ((V)((PZ_49 - 4.05))))));
pb_564 = CallT(P_41, V.Undef, hx_83, ((V)(0D)), ((V)(PZ_49)));
pt_565 = CallT(P_41, V.Undef, hx_83, ((V)(3.6)), ((V)(PZ_49)));
pw_566 = (0.11 * ToNum(pb_564.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, pb_564.Get(0))).Put("cy", Call(r2_20, V.Undef, pb_564.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_564.Get(2))))))).Put("ry", Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_564.Get(2))))))).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.28))).V, backG_77);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(0)) - (0.42 * ToNum(pb_564.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_564.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(0)) - (0.36 * ToNum(pb_564.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(1)) - (0.22 * ToNum(pb_564.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_564.Get(0), ((V)((0.36 * ToNum(pb_564.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_564.Get(0), ((V)((0.42 * ToNum(pb_564.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_564.Get(1))).S("Z").End()))).Put("fill", ((V)("#3a3a46"))).V, backG_77);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(0)) - (pw_566 / 2D)))))).Put("y", Call(r2_20, V.Undef, pt_565.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)(pw_566)))).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(1)) - ToNum(pt_565.Get(1))))))).Put("fill", ((V)("url(#hcPole)"))).V, backG_77);
pd_567 = CallT(P_41, V.Undef, hx_83, ((V)(1.5)), ((V)(PZ_49)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_20, V.Undef, ((V)((ToNum(pb_564.Get(0)) - (pw_566 * 0.9)))))).Put("y", Call(r2_20, V.Undef, pd_567.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)((pw_566 * 1.8))))).Put("height", Call(r2_20, V.Undef, ((V)(((ToNum(pb_564.Get(1)) - (0.22 * ToNum(pb_564.Get(2)))) - ToNum(pd_567.Get(1))))))).Put("rx", ((V)(3D))).Put("fill", ((V)("url(#hcPad)"))).V, backG_77);
a1_568 = CallT(P_41, V.Undef, hx_83, ((V)(3.5)), ((V)(PZ_49)));
a2_569 = CallT(P_41, V.Undef, hx_83, ((V)(3.42)), ((V)((BZ_48 + 0.05))));
a3_570 = CallT(P_41, V.Undef, hx_83, ((V)(3.1)), ((V)(PZ_49)));
a4_571 = CallT(P_41, V.Undef, hx_83, ((V)(3D)), ((V)((BZ_48 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_568.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_568.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_569.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_569.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_570.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_570.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_571.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_571.Get(1))).End()))).Put("stroke", ((V)("#3a3a46"))).Put("stroke-width", ((V)(4D))).Put("stroke-linecap", ((V)("round"))).V, backG_77);
b1_572 = CallT(P_41, V.Undef, ((V)((ToNum(hx_83) - 0.9))), ((V)(3.85)), ((V)(BZ_48)));
b2_573 = CallT(P_41, V.Undef, Add(hx_83, ((V)(0.9))), ((V)(2.78)), ((V)(BZ_48)));
bw_574 = (ToNum(b2_573.Get(0)) - ToNum(b1_572.Get(0)));
bh_575 = (ToNum(b2_573.Get(1)) - ToNum(b1_572.Get(1)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)(2D))))).Put("y", Call(r2_20, V.Undef, Add(b1_572.Get(1), ((V)(3D))))).Put("width", Call(r2_20, V.Undef, ((V)(bw_574)))).Put("height", Call(r2_20, V.Undef, ((V)(bh_575)))).Put("rx", ((V)(4D))).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.25))).V, backG_77);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_20, V.Undef, b1_572.Get(0))).Put("y", Call(r2_20, V.Undef, b1_572.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)(bw_574)))).Put("height", Call(r2_20, V.Undef, ((V)(bh_575)))).Put("rx", ((V)(4D))).Put("fill", ((V)("url(#hcBoard)"))).Put("stroke", ((V)("#f4f6fa"))).Put("stroke-width", ((V)(4D))).V, backG_77);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_20, V.Undef, b1_572.Get(0))).Put("y", Call(r2_20, V.Undef, b1_572.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)(bw_574)))).Put("height", Call(r2_20, V.Undef, ((V)(bh_575)))).Put("rx", ((V)(4D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9aa4b4"))).Put("stroke-width", ((V)(1D))).V, backG_77);
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)((bw_574 * 0.12)))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_572.Get(1), ((V)(3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)((bw_574 * 0.3)))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_572.Get(1), ((V)(3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)((bw_574 * 0.12)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(b2_573.Get(1)) - 3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(b2_573.Get(1)) - 3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_572.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_572.Get(1), ((V)((bh_575 * 0.4)))))).S("Z").End()))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.6))).V, backG_77);
s1_576 = CallT(P_41, V.Undef, ((V)((ToNum(hx_83) - 0.3))), ((V)(3.5)), ((V)(BZ_48)));
s2_577 = CallT(P_41, V.Undef, Add(hx_83, ((V)(0.3))), ((V)(3.08)), ((V)(BZ_48)));
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(r2_20, V.Undef, s1_576.Get(0))).Put("y", Call(r2_20, V.Undef, s1_576.Get(1))).Put("width", Call(r2_20, V.Undef, ((V)((ToNum(s2_577.Get(0)) - ToNum(s1_576.Get(0))))))).Put("height", Call(r2_20, V.Undef, ((V)((ToNum(s2_577.Get(1)) - ToNum(s1_576.Get(1))))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e8483c"))).Put("stroke-width", ((V)(2.4))).V, backG_77);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_20, V.Undef, b1_572.Get(0))).Put("y", Call(r2_20, V.Undef, ((V)((ToNum(b2_573.Get(1)) - 2.6))))).Put("width", Call(r2_20, V.Undef, ((V)(bw_574)))).Put("height", ((V)(2.6))).Put("fill", ((V)("#e8483c"))).V, backG_77);
br_578 = CallT(P_41, V.Undef, hx_83, ((V)((RY_46 - 0.02))), ((V)((BZ_48 - 0.01))));
c_579 = CallT(P_41, V.Undef, hx_83, ((V)(RY_46)), ((V)(RZ_47)));
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_578.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_578.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_578.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_578.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_579.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_579.Get(1)) - 1D) - ((RR_44 * ToNum(c_579.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_579.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_579.Get(1)) - 1D) - ((RR_44 * ToNum(c_579.Get(2))) * 0.3)))))).S("Z").End()))).Put("fill", ((V)("#c8501e"))).V, backG_77);
arc_580 = Fn((V _arrowThis627, int _argc616, V a0_622, V a1_623, V w_624, V col_625, V[] _rest617) => {
JsStrBuf d_628 = null;
V g_626 = default;
g_626 = (_argc616 > 4 ? _rest617[0] : V.Undef);
d_628 = JsStrBuf.Local("");
{
double i_629 = 0;
i_629 = 0D;
while (true) {
if (!((i_629 <= 16D))) break;
V a_631 = default;
Tup s_632 = default;
a_631 = Add(a0_622, ((V)((((ToNum(a1_623) - ToNum(a0_622)) * i_629) / 16D))));
s_632 = CallT(P_41, V.Undef, Add(hx_83, ((V)((FdLibm.Cos(ToNum(a_631)) * RR_44)))), ((V)(RY_46)), ((V)((RZ_47 + (FdLibm.Sin(ToNum(a_631)) * RR_44)))));
d_628.S((NumTruthy(i_629) ? "L" : "M")).V(Call(r2_20, V.Undef, s_632.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_632.Get(1)));
i_629++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(d_628.Str))).Put("fill", ((V)("none"))).Put("stroke", col_625).Put("stroke-width", w_624).Put("stroke-linecap", ((V)("round"))).V, g_626);
return default;
}, 5, "", true);
Call(arc_580, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((V)(2.6)), ((V)("#c8501e")), backG_77);
sw_581 = ((netSw_84 * FdLibm.Sin(((ToNum(t_559) - ToNum(netAt_85)) / 70D))) * FdLibm.Exp(((-(ToNum(t_559) - ToNum(netAt_85))) / 500D)));
nd_582 = JsStrBuf.Local("");
ring_583 = Fn((V _arrowThis642, int _argc633, V yy_639, V rr_640, V k_641, V _a638, V[] _rest634) => {
return InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(12D)))).V, "map", ref _ic[37], Fn((V _arrowThis651, int _argc643, V __649, V i_650, V _a647, V _a648, V[] _rest644) => {
double a_652 = 0;
a_652 = (((ToNum(i_650) / 12D) * System.Math.PI) * 2D);
return Call(P_41, V.Undef, Add(Add(hx_83, ((V)((FdLibm.Cos(a_652) * ToNum(rr_640))))), ((V)(((sw_581 * 0.05) * ToNum(k_641))))), yy_639, ((V)((RZ_47 + (FdLibm.Sin(a_652) * ToNum(rr_640))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_584 = Call(ring_583, V.Undef, ((V)(RY_46)), ((V)(RR_44)), ((V)(0D)));
r1_585 = Call(ring_583, V.Undef, ((V)((RY_46 - 0.22))), ((V)((RR_44 * 0.82))), ((V)(1D)));
r2b_586 = Call(ring_583, V.Undef, ((V)((RY_46 - 0.42))), ((V)((RR_44 * 0.6))), ((V)(2D)));
{
double i_653 = 0;
i_653 = 0D;
while (true) {
if (!((i_653 < 12D))) break;
double j_655 = 0;
j_655 = ((i_653 + 1D) % 12D);
nd_582.S("M").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_584, i_653), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_584, i_653), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_585, j_655), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_585, j_655), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_586, i_653), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_586, i_653), 1D)));
nd_582.S("M").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_584, j_655), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r0_584, j_655), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_585, i_653), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r1_585, i_653), 1D))).S("L").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_586, j_655), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(r2b_586, j_655), 1D)));
i_653++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(nd_582.Str))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.95))).V, frontG_79);
Call(arc_580, V.Undef, ((V)(System.Math.PI)), ((V)((System.Math.PI * 2D))), ((V)(3D)), ((V)("#f07a2e")), frontG_79);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", Call(r2_20, V.Undef, c_579.Get(0))).Put("cy", Call(r2_20, V.Undef, c_579.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)((RR_44 * ToNum(c_579.Get(2))))))).Put("ry", Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_579.Get(2))) * 0.3))))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffb070"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.6))).V, frontG_79);
return default;
}, 1, "drawHoop", false);
stepB_88 = Fn((V _self656, int _argc657, V b_663, V dt_664, V h_665, V t_666, V[] _rest658) => {
V py_668 = default;
double ins0_669 = 0;
double rx_670 = 0;
double rz_671 = 0;
V d_672 = default;
V qx_673 = default;
double qz_674 = 0;
double ex_675 = 0;
double ey_676 = 0;
double ez_677 = 0;
double dist_678 = 0;
double din_679 = 0;
V @out_667 = default;
if (_self656.IsNullish) _self656 = GlobalV;
@out_667 = (_argc657 > 4 ? _rest658[0] : V.Undef);
py_668 = GetC(b_663, "y", ref _ic[38]);
ins0_669 = Hypot((ToNum(GetC(b_663, "x", ref _ic[39])) - ToNum(h_665)), (ToNum(GetC(b_663, "z", ref _ic[40])) - RZ_47));
OpSet(b_663, "vy", 1, ((V)((G_42 * ToNum(dt_664)))));
OpSet(b_663, "x", 0, ((V)((ToNum(GetC(b_663, "vx", ref _ic[41])) * ToNum(dt_664)))));
OpSet(b_663, "y", 0, ((V)((ToNum(GetC(b_663, "vy", ref _ic[42])) * ToNum(dt_664)))));
OpSet(b_663, "z", 0, ((V)((ToNum(GetC(b_663, "vz", ref _ic[43])) * ToNum(dt_664)))));
rx_670 = (ToNum(GetC(b_663, "x", ref _ic[44])) - ToNum(h_665));
rz_671 = (ToNum(GetC(b_663, "z", ref _ic[45])) - RZ_47);
d_672 = (((V)(Hypot(rx_670, rz_671))) is var _t680 && Truthy(_t680) ? _t680 : ((V)(0.000001)));
qx_673 = Add(h_665, ((V)(((RR_44 * rx_670) / ToNum(d_672)))));
qz_674 = (RZ_47 + ((RR_44 * rz_671) / ToNum(d_672)));
ex_675 = (ToNum(GetC(b_663, "x", ref _ic[46])) - ToNum(qx_673));
ey_676 = (ToNum(GetC(b_663, "y", ref _ic[47])) - RY_46);
ez_677 = (ToNum(GetC(b_663, "z", ref _ic[48])) - qz_674);
dist_678 = Hypot(ex_675, ey_676, ez_677);
if ((dist_678 < (BR_43 + RT_45))) {
double nx_681 = 0;
double ny_682 = 0;
double nz_683 = 0;
double vn_684 = 0;
nx_681 = (ex_675 / dist_678);
ny_682 = (ey_676 / dist_678);
nz_683 = (ez_677 / dist_678);
vn_684 = (((ToNum(GetC(b_663, "vx", ref _ic[49])) * nx_681) + (ToNum(GetC(b_663, "vy", ref _ic[50])) * ny_682)) + (ToNum(GetC(b_663, "vz", ref _ic[51])) * nz_683));
if ((vn_684 < 0D)) {
OpSet(b_663, "vx", 1, ((V)(((1.55 * vn_684) * nx_681))));
OpSet(b_663, "vy", 1, ((V)(((1.55 * vn_684) * ny_682))));
OpSet(b_663, "vz", 1, ((V)(((1.55 * vn_684) * nz_683))));
OpSet(b_663, "vx", 2, ((V)(0.92)));
OpSet(b_663, "vz", 2, ((V)(0.92)));
IncM(b_663, "rim", 1D, false);
InvokeC(GetC(@out_667, "ev", ref _ic[52]), "push", ref _ic[53], Arr(t_666, ((V)("rim"))));
}
Set(b_663, "x", Add(qx_673, ((V)((nx_681 * (BR_43 + RT_45))))));
Set(b_663, "y", ((V)((RY_46 + (ny_682 * (BR_43 + RT_45))))));
Set(b_663, "z", ((V)((qz_674 + (nz_683 * (BR_43 + RT_45))))));
}
if ((((((GtN(GetC(b_663, "vz", ref _ic[54]), 0D) && GtN(Add(GetC(b_663, "z", ref _ic[55]), ((V)(BR_43))), BZ_48)) && LtN(GetC(b_663, "z", ref _ic[56]), (BZ_48 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_663, "x", ref _ic[57])) - ToNum(h_665))) < (0.9 + (BR_43 * 0.5)))) && GtN(GetC(b_663, "y", ref _ic[58]), (2.78 - (BR_43 * 0.5)))) && LtN(GetC(b_663, "y", ref _ic[59]), (3.85 + (BR_43 * 0.5))))) {
Set(b_663, "vz", ((V)(((-ToNum(GetC(b_663, "vz", ref _ic[60]))) * 0.6))));
OpSet(b_663, "vx", 2, ((V)(0.9)));
Set(b_663, "z", ((V)((BZ_48 - BR_43))));
IncM(b_663, "board", 1D, false);
InvokeC(GetC(@out_667, "ev", ref _ic[61]), "push", ref _ic[62], Arr(t_666, ((V)("board"))));
}
din_679 = Hypot((ToNum(GetC(b_663, "x", ref _ic[63])) - ToNum(h_665)), (ToNum(GetC(b_663, "z", ref _ic[64])) - RZ_47));
if ((((LtN(GetC(b_663, "y", ref _ic[65]), RY_46) && GtN(GetC(b_663, "y", ref _ic[66]), (RY_46 - 0.45))) && (ins0_669 < RR_44)) && GeN(py_668, (RY_46 - 0.45)))) {
if ((din_679 > ((RR_44 * 0.78) - (BR_43 * 0.4)))) {
double k_685 = 0;
k_685 = (((RR_44 * 0.78) - (BR_43 * 0.4)) / din_679);
Set(b_663, "x", Add(h_665, ((V)(((ToNum(GetC(b_663, "x", ref _ic[67])) - ToNum(h_665)) * k_685)))));
Set(b_663, "z", ((V)((RZ_47 + ((ToNum(GetC(b_663, "z", ref _ic[68])) - RZ_47) * k_685)))));
}
OpSet(b_663, "vx", 2, ((V)(0.9)));
OpSet(b_663, "vz", 2, ((V)(0.9)));
OpSet(b_663, "vy", 2, ((V)(0.97)));
}
if (((((!(Truthy(GetC(b_663, "scored", ref _ic[69]))) && GeN(py_668, RY_46)) && LtN(GetC(b_663, "y", ref _ic[70]), RY_46)) && LtN(GetC(b_663, "vy", ref _ic[71]), 0D)) && (Hypot((ToNum(GetC(b_663, "x", ref _ic[72])) - ToNum(h_665)), (ToNum(GetC(b_663, "z", ref _ic[73])) - RZ_47)) < (RR_44 - 0.02)))) {
Set(b_663, "scored", ((V)(1D)));
Set(@out_667, "scored", ((V)(1D)));
Set(@out_667, "swish", ((V)(((!(Truthy(GetC(b_663, "rim", ref _ic[74]))) && !(Truthy(GetC(b_663, "board", ref _ic[75])))) ? 1D : 0D))));
Set(@out_667, "tScore", t_666);
InvokeC(GetC(@out_667, "ev", ref _ic[76]), "push", ref _ic[77], Arr(t_666, ((V)("basket"))));
}
if (LtN(GetC(b_663, "y", ref _ic[78]), BR_43)) {
Set(b_663, "y", ((V)(BR_43)));
if ((System.Math.Abs(ToNum(GetC(b_663, "vy", ref _ic[79]))) > 1.2)) {
IncM(b_663, "bounces", 1D, false);
InvokeC(GetC(@out_667, "ev", ref _ic[80]), "push", ref _ic[81], Arr(t_666, ((V)("ground"))));
if (LtN(GetC(@out_667, "tGround", ref _ic[82]), 0D)) {
Set(@out_667, "tGround", t_666);
}
}
Set(b_663, "vy", ((V)(((-ToNum(GetC(b_663, "vy", ref _ic[83]))) * 0.55))));
OpSet(b_663, "vx", 2, ((V)(0.8)));
OpSet(b_663, "vz", 2, ((V)(0.8)));
if ((System.Math.Abs(ToNum(GetC(b_663, "vy", ref _ic[84]))) < 0.6)) {
Set(b_663, "vy", ((V)(0D)));
}
}
return default;
}, 5, "stepB", false);
sim_89 = Fn((V _self686, int _argc687, V k_693, V a_694, V tL_695, V _a692, V[] _rest688) => {
V v_696 = default;
double ph_697 = 0;
double ct_698 = 0;
V b_699 = default;
V @out_700 = default;
double n_701 = 0;
if (_self686.IsNullish) _self686 = GlobalV;
v_696 = Call(vOf_67, V.Undef, k_693);
ph_697 = (PH0_65 + ((Sign(ToNum(a_694)) * Pow(System.Math.Abs(ToNum(a_694)), 1.8)) * 0.16));
ct_698 = FdLibm.Cos(TH_54);
b_699 = NewObj(10).Put("x", REL_56.Get(0)).Put("y", REL_56.Get(1)).Put("z", REL_56.Get(2)).Put("vx", ((V)(((FdLibm.Sin(ph_697) * ToNum(v_696)) * ct_698)))).Put("vz", ((V)(((FdLibm.Cos(ph_697) * ToNum(v_696)) * ct_698)))).Put("vy", ((V)((ToNum(v_696) * FdLibm.Sin(TH_54))))).Put("rim", ((V)(0D))).Put("board", ((V)(0D))).Put("scored", ((V)(0D))).Put("bounces", ((V)(0D))).V;
@out_700 = NewObj(9).Put("pos", Arr()).Put("ev", Arr()).Put("scored", ((V)(0D))).Put("swish", ((V)(0D))).Put("tScore", ((V)((-1D)))).Put("tGround", ((V)((-1D)))).Put("k", k_693).Put("a", a_694).Put("tL", tL_695).V;
n_701 = Round((LIFE_60 / DT_59));
{
double i_702 = 0;
i_702 = 0D;
while (true) {
if (!((i_702 <= n_701))) break;
double t_704 = 0;
t_704 = (i_702 * DT_59);
InvokeC(GetC(@out_700, "pos", ref _ic[88]), "push", ref _ic[89], Arr(GetC(b_699, "x", ref _ic[85]), GetC(b_699, "y", ref _ic[86]), GetC(b_699, "z", ref _ic[87])));
Call(stepB_88, V.Undef, b_699, ((V)(DT_59)), Call(hxAt_72, V.Undef, Add(tL_695, ((V)((t_704 * 1000D))))), ((V)(t_704)), @out_700);
i_702++;
}
}
return @out_700;
return default;
}, 3, "sim", false);
mkBall_107 = Fn((V _self705, int _argc706, V layer_712, V _a709, V _a710, V _a711, V[] _rest707) => {
V g_713 = default;
V sh_714 = default;
V b_715 = default;
V sm_716 = default;
V hl_717 = default;
V fl_718 = default;
if (_self705.IsNullish) _self705 = GlobalV;
g_713 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_712 is var _t719 && Truthy(_t719) ? _t719 : slotH_81));
sh_714 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#2a2034"))).Put("opacity", ((V)(0.18))).V, shG_75);
b_715 = Call(S_17, V.Undef, ((V)("circle")), NewObj(2).Put("r", ((V)(10D))).Put("fill", ((V)("url(#ygBall)"))).V, g_713);
sm_716 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(1.4))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, g_713);
hl_717 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.35))).V, g_713);
fl_718 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd84a"))).Put("stroke-width", ((V)(2D))).Put("opacity", ((V)(0D))).V, g_713);
return NewObj(12).Put("g", g_713).Put("sh", sh_714).Put("b", b_715).Put("sm", sm_716).Put("hl", hl_717).Put("fl", fl_718).Put("x", HOLD_55.Get(0)).Put("y", HOLD_55.Get(1)).Put("z", HOLD_55.Get(2)).Put("spin", ((V)(0D))).Put("born", tNow_102).Put("fire", ((V)(0D))).V;
return default;
}, 1, "mkBall", false);
drawBall_108 = Fn((V _self720, int _argc721, V o_727, V t_728, V _a725, V _a726, V[] _rest722) => {
Tup s_729 = default;
double r_730 = 0;
V sp_731 = default;
double c_732 = 0;
double sn_733 = 0;
Tup g0_734 = default;
V hgt_735 = default;
if (_self720.IsNullish) _self720 = GlobalV;
s_729 = CallT(P_41, V.Undef, GetC(o_727, "x", ref _ic[90]), GetC(o_727, "y", ref _ic[91]), GetC(o_727, "z", ref _ic[92]));
r_730 = ((BR_43 * ToNum(s_729.Get(2))) * ToNum((GetC(o_727, "pop", ref _ic[94]).IsNullish ? ((V)(1D)) : GetC(o_727, "pop", ref _ic[93]))));
InvokeC(GetC(o_727, "b", ref _ic[95]), "setAttribute", ref _ic[96], ((V)("cx")), Call(r2_20, V.Undef, s_729.Get(0)));
InvokeC(GetC(o_727, "b", ref _ic[97]), "setAttribute", ref _ic[98], ((V)("cy")), Call(r2_20, V.Undef, s_729.Get(1)));
InvokeC(GetC(o_727, "b", ref _ic[99]), "setAttribute", ref _ic[100], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_730))));
sp_731 = GetC(o_727, "spin", ref _ic[101]);
c_732 = FdLibm.Cos(ToNum(sp_731));
sn_733 = FdLibm.Sin(ToNum(sp_731));
InvokeC(GetC(o_727, "sm", ref _ic[102]), "setAttribute", ref _ic[103], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(0)) - (r_730 * c_732)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(1)) - (r_730 * sn_733)))))).S("L").V(Call(r2_20, V.Undef, Add(s_729.Get(0), ((V)((r_730 * c_732)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_729.Get(1), ((V)((r_730 * sn_733)))))).S("M").V(Call(r2_20, V.Undef, Add(s_729.Get(0), ((V)((r_730 * sn_733)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(1)) - (r_730 * c_732)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(0)) - ((r_730 * 0.25) * c_732)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(1)) - ((r_730 * 0.25) * sn_733)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(0)) - (r_730 * sn_733)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_729.Get(1), ((V)((r_730 * c_732)))))).End())));
InvokeC(GetC(o_727, "hl", ref _ic[104]), "setAttribute", ref _ic[105], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(0)) - (r_730 * 0.35))))));
InvokeC(GetC(o_727, "hl", ref _ic[106]), "setAttribute", ref _ic[107], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_729.Get(1)) - (r_730 * 0.4))))));
InvokeC(GetC(o_727, "hl", ref _ic[108]), "setAttribute", ref _ic[109], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_730 * 0.4)))));
InvokeC(GetC(o_727, "hl", ref _ic[110]), "setAttribute", ref _ic[111], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_730 * 0.25)))));
InvokeC(GetC(o_727, "fl", ref _ic[112]), "setAttribute", ref _ic[113], ((V)("cx")), Call(r2_20, V.Undef, s_729.Get(0)));
InvokeC(GetC(o_727, "fl", ref _ic[114]), "setAttribute", ref _ic[115], ((V)("cy")), Call(r2_20, V.Undef, s_729.Get(1)));
InvokeC(GetC(o_727, "fl", ref _ic[116]), "setAttribute", ref _ic[117], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_730 + 2D)))));
InvokeC(GetC(o_727, "fl", ref _ic[119]), "setAttribute", ref _ic[120], ((V)("opacity")), ((V)((Truthy(GetC(o_727, "fire", ref _ic[118])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_728) / 60D)))) : 0D))));
g0_734 = CallT(P_41, V.Undef, GetC(o_727, "x", ref _ic[121]), ((V)(0D)), GetC(o_727, "z", ref _ic[122]));
hgt_735 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_727, "y", ref _ic[123])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_727, "sh", ref _ic[125]), "setAttribute", ref _ic[126], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_734.Get(0), ((V)((ToNum(GetC(o_727, "y", ref _ic[124])) * 3D))))));
InvokeC(GetC(o_727, "sh", ref _ic[127]), "setAttribute", ref _ic[128], ((V)("cy")), Call(r2_20, V.Undef, g0_734.Get(1)));
InvokeC(GetC(o_727, "sh", ref _ic[129]), "setAttribute", ref _ic[130], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_734.Get(2))) * 1.1) * ToNum(hgt_735))))));
InvokeC(GetC(o_727, "sh", ref _ic[131]), "setAttribute", ref _ic[132], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_43 * ToNum(g0_734.Get(2))) * 0.3) * ToNum(hgt_735))))));
InvokeC(GetC(o_727, "sh", ref _ic[133]), "setAttribute", ref _ic[134], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_735))))));
return default;
}, 2, "drawBall", false);
pullOf_109 = Fn((V _self736, int _argc737, V d_743, V _a740, V _a741, V _a742, V[] _rest738) => {
double len_744 = 0;
if (_self736.IsNullish) _self736 = GlobalV;
len_744 = Hypot(ToNum(GetC(d_743, "x", ref _ic[135])), ToNum(GetC(d_743, "y", ref _ic[136])));
if ((LtN(GetC(d_743, "y", ref _ic[137]), 6D) || (len_744 < 16D))) {
return V.Null;
}
return NewObj(2).Put("k", Call(cl_18, V.Undef, ((V)(((len_744 - 16D) / PULL_58))), ((V)(0D)), ((V)(1D)))).Put("a", Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_743, "x", ref _ic[138]))) / Max(60D, ToNum(GetC(d_743, "y", ref _ic[139])))) * 0.9))), ((V)((-1.2))), ((V)(1.2)))).V;
return default;
}, 1, "pullOf", false);
drawPath_110 = Fn((V _self745, int _argc746, V S1_752, V _a749, V _a750, V _a751, V[] _rest747) => {
V ok_753 = default;
V col_754 = default;
V end_755 = default;
Tup c_756 = default;
if (_self745.IsNullish) _self745 = GlobalV;
Set(pathG_80, "innerHTML", ((V)("")));
Set(bandG_82, "innerHTML", ((V)("")));
if ((!(Truthy(S1_752)) || !(Truthy(aim_103)))) {
return default;
}
ok_753 = GetC(S1_752, "scored", ref _ic[140]);
col_754 = ((V)((Truthy(ok_753) ? "#38d96a" : "#ff4d5e")));
end_755 = (Truthy(ok_753) ? Add(GetC(S1_752, "tScore", ref _ic[141]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_752, "tGround", ref _ic[143]), 0D) ? GetC(S1_752, "tGround", ref _ic[142]) : ((V)(1.7)))), ToNum(Add(GetIdx((InvokeC(GetC(S1_752, "ev", ref _ic[144]), "find", ref _ic[145], Fn((V _arrowThis764, int _argc757, V e_763, V _a760, V _a761, V _a762, V[] _rest758) => {
return ((SEqS(GetIdx(e_763, 1D), "rim") || SEqS(GetIdx(e_763, 1D), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t765 && Truthy(_t765) ? _t765 : Arr(((V)(9D)))), 0D), ((V)(0.35))))))));
{
double t_766 = 0;
double i_767 = 0;
t_766 = 0.03;
i_767 = 0D;
while (true) {
if (!(Le(((V)(t_766)), end_755))) break;
Tup p_769 = default;
Tup s_770 = default;
V r_771 = default;
p_769 = CallT(posAt_90, V.Undef, S1_752, ((V)(t_766)));
s_770 = CallT(P_41, V.Undef, p_769.Get(0), p_769.Get(1), p_769.Get(2));
r_771 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_770.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", Call(r2_20, V.Undef, s_770.Get(0))).Put("cy", Call(r2_20, V.Undef, s_770.Get(1))).Put("r", Call(r2_20, V.Undef, Add(r_771, ((V)(1.1))))).Put("fill", ((V)("#1e1430"))).Put("opacity", ((V)(0.32))).V, pathG_80);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_20, V.Undef, s_770.Get(0))).Put("cy", Call(r2_20, V.Undef, s_770.Get(1))).Put("r", Call(r2_20, V.Undef, r_771)).Put("fill", col_754).V, pathG_80);
t_766 = (t_766 + (1D / 30D));
i_767++;
}
}
c_756 = CallT(P_41, V.Undef, Call(hxAt_72, V.Undef, Add(GetC(S1_752, "tL", ref _ic[146]), ((V)((ToNum(GetC(S1_752, "tScore", ref _ic[147])) * 1000D))))), ((V)(RY_46)), ((V)(RZ_47)));
if (Truthy(ok_753)) {
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", Call(r2_20, V.Undef, c_756.Get(0))).Put("cy", Call(r2_20, V.Undef, c_756.Get(1))).Put("rx", Call(r2_20, V.Undef, ((V)(((RR_44 * ToNum(c_756.Get(2))) + 4D))))).Put("ry", Call(r2_20, V.Undef, ((V)((((RR_44 * ToNum(c_756.Get(2))) * 0.3) + 3D))))).Put("fill", ((V)("none"))).Put("stroke", col_754).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.9))).V, pathG_80);
}
Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_103, "x0", ref _ic[148]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_103, "y0", ref _ic[149]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_103, "x", ref _ic[150]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_103, "y", ref _ic[151]))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-dasharray", ((V)("2 6"))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V, bandG_82);
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_103, "x0", ref _ic[152]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_103, "y0", ref _ic[153]))).Put("r", ((V)(6D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.85))).V, bandG_82);
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_103, "x", ref _ic[154]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_103, "y", ref _ic[155]))).Put("r", ((V)(9D))).Put("fill", col_754).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.95))).V, bandG_82);
return default;
}, 1, "drawPath", false);
release_111 = Fn((V _self772, int _argc773, V k_779, V a_780, V S0_781, V _a778, V[] _rest774) => {
V tL_782 = default;
V S1_783 = default;
if (_self772.IsNullish) _self772 = GlobalV;
if (Truthy(((!(Truthy(held_95)) ? V.True : V.False) is var _t784 && Truthy(_t784) ? _t784 : thr_104))) {
return default;
}
tL_782 = (Truthy(S0_781) ? GetC(S0_781, "tL", ref _ic[156]) : Add(tNow_102, ((V)(THROW_57))));
S1_783 = (Truthy((S0_781 is var _t785 && !Truthy(_t785) ? _t785 : ((System.Math.Abs((ToNum(GetC(S0_781, "tL", ref _ic[157])) - ToNum(tL_782))) < 1D) ? V.True : V.False))) ? S0_781 : Call(sim_89, V.Undef, k_779, a_780, tL_782));
thr_104 = NewObj(6).Put("t0", tNow_102).Put("tL", tL_782).Put("k", k_779).Put("a", a_780).Put("S", S1_783).Put("from", Arr(GetC(held_95, "x", ref _ic[158]), GetC(held_95, "y", ref _ic[159]), GetC(held_95, "z", ref _ic[160]))).V;
aim_103 = V.Null;
Call(drawPath_110, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _ic[161]);
return default;
}, 3, "release", false);
launch_112 = Fn((V _self786, int _argc787, V _a789, V _a790, V _a791, V _a792, V[] _rest788) => {
V b_793 = default;
if (_self786.IsNullish) _self786 = GlobalV;
b_793 = held_95;
held_95 = V.Null;
Set(b_793, "S", GetC(thr_104, "S", ref _ic[162]));
Set(b_793, "tl", GetC(thr_104, "tL", ref _ic[163]));
Set(b_793, "fired", ((V)(0D)));
Set(b_793, "fire", ((V)(((fire_98 > 0D) ? 1D : 0D))));
Set(b_793, "missed", ((V)(0D)));
InvokeC(balls_94, "push", ref _ic[164], b_793);
lastThrow_105 = NewObj(2).Put("tL", GetC(thr_104, "tL", ref _ic[165])).Put("k", GetC(thr_104, "k", ref _ic[166])).V;
thr_104 = V.Null;
nextAt_96 = Add(tNow_102, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_113 = Fn((V _self794, int _argc795, V b_801, V _a798, V _a799, V _a800, V[] _rest796) => {
V sw_802 = default;
double pts_803 = 0;
Tup c_804 = default;
if (_self794.IsNullish) _self794 = GlobalV;
made_101++;
sw_802 = GetC(GetC(b_801, "S", ref _ic[167]), "swish", ref _ic[168]);
streak_97++;
if (((streak_97 >= 3D) && !(NumTruthy(fire_98)))) {
fire_98 = 1D;
Invoke(ctx_36, "toast", ((V)("On fire!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _ic[169]);
}
pts_803 = ((Truthy(sw_802) ? 3D : 2D) * (NumTruthy(fire_98) ? 2D : 1D));
c_804 = CallT(P_41, V.Undef, hx_83, ((V)(RY_46)), ((V)(RZ_47)));
Invoke(ctx_36, "add", ((V)(pts_803)), c_804.Get(0), ((V)((ToNum(c_804.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_802) ? "Swish! +" : "+")).N(pts_803).End())), ((V)((Truthy(sw_802) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_36, "burst", c_804.Get(0), Add(c_804.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), NewObj(2).Put("v", ((V)(120D))).Put("life", ((V)(0.9))).V);
netSw_84 = 1D;
netAt_85 = tNow_102;
cheerT_99 = tNow_102;
InvokeC(SFX_21, "swish", ref _ic[170]);
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "score", ref _ic[172]), ((V)(80D)));
if (Truthy((GetC(ctx_36, "addTime", ref _ic[173]) is var _t805 && !Truthy(_t805) ? _t805 : GetC(ctx_36, "playing", ref _ic[174])))) {
InvokeC(ctx_36, "addTime", ref _ic[175], ((V)(10D)));
InvokeC(ctx_36, "toast", ref _ic[176], ((V)("+10s")), ((V)((ToNum(W_39) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_114 = Fn((V _self806, int _argc807, V _a809, V _a810, V _a811, V _a812, V[] _rest808) => {
if (_self806.IsNullish) _self806 = GlobalV;
missT_100 = tNow_102;
if (NumTruthy(streak_97)) {
streak_97 = 0D;
if (NumTruthy(fire_98)) {
fire_98 = 0D;
InvokeC(ctx_36, "toast", ref _ic[177], ((V)("Fire out")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_115 = Fn((V _self813, int _argc814, V _a816, V _a817, V _a818, V _a819, V[] _rest815) => {
V busyTo_820 = default;
if (_self813.IsNullish) _self813 = GlobalV;
busyTo_820 = Add(InvokeSpread(G("Math"), "max", new ArrBuilder().Add(tNow_102).Spread(InvokeC(balls_94, "map", ref _ic[179], Fn((V _arrowThis828, int _argc821, V b_827, V _a824, V _a825, V _a826, V[] _rest822) => {
return Add(GetC(b_827, "tl", ref _ic[178]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_104) ? Add(GetC(thr_104, "tL", ref _ic[180]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_103) ? Add(Add(tNow_102, ((V)(THROW_57))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_36, "score", ref _ic[181]), 20D) && SEqN(GetC(M_71, "t1", ref _ic[182]), double.PositiveInfinity)) && !(Truthy(GetC(api_118, "_still", ref _ic[183]))))) {
Set(M_71, "t1", busyTo_820);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis842, int _argc836, V _a838, V _a839, V _a840, V _a841, V[] _rest837) => {
if (Truthy(GetC(ctx_36, "playing", ref _ic[187]))) {
InvokeC(ctx_36, "toast", ref _ic[188], ((V)("The hoop moves!")), ((V)((ToNum(W_39) / 2D))), ((V)((ToNum(H_40) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_71, "t1", ref _ic[189])) - ToNum(tNow_102))))));
}
if (((GeN(GetC(ctx_36, "score", ref _ic[190]), 50D) && LtN(GetC(M_71, "t1", ref _ic[191]), double.PositiveInfinity)) && SEqN(GetC(M_71, "t2", ref _ic[192]), double.PositiveInfinity))) {
Set(M_71, "t2", ((V)(Max(ToNum(busyTo_820), ToNum(Add(GetC(M_71, "t1", ref _ic[193]), ((V)(1500D))))))));
}
return default;
}, 0, "schedule", false);
poseMe_116 = Fn((V _self843, int _argc844, V t_850, V _a847, V _a848, V _a849, V[] _rest845) => {
V E_851 = default;
double tc_852 = 0;
double tm_853 = 0;
if (_self843.IsNullish) _self843 = GlobalV;
E_851 = NewObj(6).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0D))).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).V;
if (Truthy(thr_104)) {
V u_854 = default;
V k_855 = default;
V w_856 = default;
u_854 = Call(cl_18, V.Undef, ((V)(((ToNum(t_850) - ToNum(GetC(thr_104, "t0", ref _ic[194]))) / Max(1D, (ToNum(GetC(thr_104, "tL", ref _ic[195])) - ToNum(GetC(thr_104, "t0", ref _ic[196]))))))), ((V)(0D)), ((V)(1D)));
k_855 = GetC(thr_104, "k", ref _ic[197]);
w_856 = NewObj(4).Put("armL", ((V)((128D - (34D * ToNum(k_855)))))).Put("armR", ((V)((128D - (34D * ToNum(k_855)))))).Put("lift", ((V)(((-1.6) * ToNum(k_855))))).Put("sq", ((V)((0.12 * ToNum(k_855))))).V;
E_851 = NewObj(6).Put("armL", Call(lerp_19, V.Undef, GetC(w_856, "armL", ref _ic[198]), ((V)(172D)), ((V)(H857(ToNum(u_854)))))).Put("armR", Call(lerp_19, V.Undef, GetC(w_856, "armR", ref _ic[199]), ((V)(172D)), ((V)(H857(ToNum(u_854)))))).Put("lift", Call(lerp_19, V.Undef, GetC(w_856, "lift", ref _ic[200]), ((V)(7D)), ((V)(H857(ToNum(u_854)))))).Put("sq", Call(lerp_19, V.Undef, GetC(w_856, "sq", ref _ic[201]), ((V)((-0.1))), ((V)(H857(ToNum(u_854)))))).Put("tilt", ((V)(((ToNum(GetC(thr_104, "a", ref _ic[202])) * 6D) * (1D - ToNum(u_854)))))).Put("lean", ((V)(0D))).V;
} else {
if (Truthy((lastThrow_105 is var _t859 && !Truthy(_t859) ? _t859 : (((ToNum(t_850) - ToNum(GetC(lastThrow_105, "tL", ref _ic[203]))) < 900D) ? V.True : V.False)))) {
double tt_860 = 0;
double up_861 = 0;
tt_860 = (ToNum(t_850) - ToNum(GetC(lastThrow_105, "tL", ref _ic[204])));
up_861 = ((tt_860 < 360D) ? 1D : (1D - ToNum(Call(SM_61, V.Undef, ((V)(((tt_860 - 360D) / 360D)))))));
Set(E_851, "armL", Set(E_851, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_861)))));
Set(E_851, "lift", ((V)(((tt_860 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_860 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_61, V.Undef, ((V)((tt_860 / 380D))))))) : 0D))));
Set(E_851, "sq", ((V)(((tt_860 < 380D) ? ((-0.1) * (1D - (tt_860 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_860 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))));
}
}
if (Truthy((held_95 is var _t862 && !Truthy(_t862) ? _t862 : (!(Truthy(thr_104)) ? V.True : V.False)))) {
V k_863 = default;
V kk_864 = default;
V born_865 = default;
k_863 = (Truthy((aim_103 is var _t866 && !Truthy(_t866) ? _t866 : GetC(aim_103, "p", ref _ic[207]))) ? GetC(GetC(aim_103, "p", ref _ic[205]), "k", ref _ic[206]) : ((V)(0D)));
kk_864 = Set(held_95, "kk", Call(lerp_19, V.Undef, (GetC(held_95, "kk", ref _ic[208]) is var _t867 && Truthy(_t867) ? _t867 : ((V)(0D))), k_863, ((V)(0.35))));
born_865 = Call(cl_18, V.Undef, ((V)(((ToNum(t_850) - ToNum(GetC(held_95, "born", ref _ic[209]))) / 260D))), ((V)(0D)), ((V)(1D)));
Set(E_851, "armL", Call(lerp_19, V.Undef, GetC(E_851, "armL", ref _ic[210]), ((V)((128D - (34D * ToNum(kk_864))))), born_865));
Set(E_851, "armR", Call(lerp_19, V.Undef, GetC(E_851, "armR", ref _ic[211]), ((V)((128D - (34D * ToNum(kk_864))))), born_865));
OpSet(E_851, "sq", 0, ((V)((0.12 * ToNum(kk_864)))));
OpSet(E_851, "lift", 0, ((V)(((-1.6) * ToNum(kk_864)))));
OpSet(E_851, "tilt", 0, ((V)((Truthy((aim_103 is var _t868 && !Truthy(_t868) ? _t868 : GetC(aim_103, "p", ref _ic[214]))) ? ((ToNum(GetC(GetC(aim_103, "p", ref _ic[212]), "a", ref _ic[213])) * 6D) * ToNum(kk_864)) : 0D))));
}
tc_852 = (ToNum(t_850) - ToNum(cheerT_99));
if ((tc_852 < 700D)) {
double u_869 = 0;
double s_870 = 0;
u_869 = (tc_852 / 700D);
s_870 = FdLibm.Sin((u_869 * System.Math.PI));
OpSet(E_851, "lift", 0, ((V)((s_870 * 9D))));
Set(E_851, "armL", Call(lerp_19, V.Undef, GetC(E_851, "armL", ref _ic[215]), ((V)((150D + (20D * FdLibm.Sin((tc_852 / 60D)))))), ((V)(s_870))));
Set(E_851, "armR", Call(lerp_19, V.Undef, GetC(E_851, "armR", ref _ic[216]), ((V)((150D - (20D * FdLibm.Sin((tc_852 / 60D)))))), ((V)(s_870))));
Set(E_851, "smile", ((V)(s_870)));
}
tm_853 = (ToNum(t_850) - ToNum(missT_100));
if (((tm_853 < 600D) && (tc_852 > 700D))) {
double s_871 = 0;
s_871 = FdLibm.Sin(((tm_853 / 600D) * System.Math.PI));
OpSet(E_851, "sq", 0, ((V)((0.05 * s_871))));
OpSet(E_851, "armL", 1, ((V)((14D * s_871))));
OpSet(E_851, "armR", 1, ((V)((14D * s_871))));
}
InvokeC(me_91, "pose", ref _ic[217], E_851);
InvokeC(me_91, "yaw", ref _ic[219], ((V)((((180D - ((PH0_65 * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_850) / 900D)) * 4D)) + (ToNum(GetC(E_851, "tilt", ref _ic[218])) * 0.6)))));
return default;
}, 1, "poseMe", false);
pawsAt_117 = FnTup((V _self872, int _argc873, V _a875, V _a876, V _a877, V _a878, V[] _rest874) => {
V I_879 = default;
V L_880 = default;
V R_881 = default;
V sz_882 = default;
double sx_883 = 0;
double sy_884 = 0;
V z_885 = default;
Tup p0_886 = default;
if (_self872.IsNullish) _self872 = GlobalV;
I_879 = GetC(me_91, "I", ref _ic[220]);
L_880 = ((I_879 is var _t887 && !Truthy(_t887) ? _t887 : GetC(I_879, "W", ref _ic[221])) is var _t888 && !Truthy(_t888) ? _t888 : GetC(GetC(I_879, "W", ref _ic[222]), "pawL", ref _ic[223]));
R_881 = ((I_879 is var _t889 && !Truthy(_t889) ? _t889 : GetC(I_879, "W", ref _ic[224])) is var _t890 && !Truthy(_t890) ? _t890 : GetC(GetC(I_879, "W", ref _ic[225]), "pawR", ref _ic[226]));
if (((!(Truthy(L_880)) || !(Truthy(R_881))) || !(IsFiniteV(Add(Add(Add(GetIdx(L_880, 0D), GetIdx(L_880, 1D)), GetIdx(R_881, 0D)), GetIdx(R_881, 1D)))))) {
return Tup.Of(V.Null);
}
sz_882 = GetC(me_91, "size", ref _ic[227]);
sx_883 = ((ToNum(GetC(me_91, "x", ref _ic[228])) - (ToNum(sz_882) / 2D)) + ((ToNum(Add(GetIdx(L_880, 0D), GetIdx(R_881, 0D))) / 200D) * ToNum(sz_882)));
sy_884 = ((ToNum(GetC(me_91, "y", ref _ic[229])) - (ToNum(sz_882) * 0.93)) + ((ToNum(Add(GetIdx(L_880, 1D), GetIdx(R_881, 1D))) / 200D) * ToNum(sz_882)));
z_885 = HOLD_55.Get(2);
p0_886 = CallT(P_41, V.Undef, ((V)(0D)), ((V)(0D)), z_885);
return new Tup(((V)(((sx_883 - ToNum(p0_886.Get(0))) / ToNum(p0_886.Get(2))))), ((V)((((ToNum(p0_886.Get(1)) - sy_884) / ToNum(p0_886.Get(2))) + (BR_43 * 0.3)))), z_885);
return default;
}, 0, "pawsAt", false);
{ V _t891 = ctx_36;
if (_t891.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t891));
{ V _t892 = Get(_t891, "bg");
bg_37 = _t892; }
{ V _t893 = Get(_t891, "fg");
fg_38 = _t893; }
{ V _t894 = Get(_t891, "W");
W_39 = _t894; }
{ V _t895 = Get(_t891, "H");
H_40 = _t895; } }
P_41 = InvokeC(YG_16, "cam", ref _ic[230], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
G_42 = 9.8;
BR_43 = 0.12;
RR_44 = 0.23;
RT_45 = 0.018;
RY_46 = 3.05;
RZ_47 = 5D;
BZ_48 = 5.38;
PZ_49 = 5.72;
GZ_50 = 7.6;
DW_51 = 1.8;
FZ_52 = 0.95;
PX_53 = 0D;
TH_54 = ((62D * System.Math.PI) / 180D);
HOLD_55 = new Tup(((V)(PX_53)), ((V)(1D)), ((V)((0.36 + FZ_52))));
REL_56 = new Tup(((V)(PX_53)), ((V)(1.34)), ((V)((0.44 + FZ_52))));
THROW_57 = 120D;
PULL_58 = 95D;
DT_59 = (1D / 240D);
LIFE_60 = 3.2;
SM_61 = GetC(YG_16, "SM", ref _ic[231]);
eo_62 = Fn((V _arrowThis902, int _argc896, V u_858, V _a899, V _a900, V _a901, V[] _rest897) => {
return ((V)((1D - ((1D - ToNum(u_858)) * (1D - ToNum(u_858))))));
}, 1, "", true);
ei_63 = Fn((V _arrowThis910, int _argc903, V u_909, V _a906, V _a907, V _a908, V[] _rest904) => {
return ((V)((ToNum(u_909) * ToNum(u_909))));
}, 1, "", true);
L0_64 = Hypot((0D - ToNum(REL_56.Get(0))), ((RZ_47 + 0.03) - ToNum(REL_56.Get(2))));
PH0_65 = FdLibm.Atan2((0D - ToNum(REL_56.Get(0))), ((RZ_47 + 0.03) - ToNum(REL_56.Get(2))));
vMid_66 = Call(Fn((V _arrowThis917, int _argc911, V _a913, V _a914, V _a915, V _a916, V[] _rest912) => {
double dz_918 = 0;
double dy_919 = 0;
double ct_920 = 0;
dz_918 = L0_64;
dy_919 = (RY_46 - ToNum(REL_56.Get(1)));
ct_920 = FdLibm.Cos(TH_54);
return ((V)(System.Math.Sqrt((((G_42 * dz_918) * dz_918) / (((2D * ct_920) * ct_920) * ((dz_918 * FdLibm.Tan(TH_54)) - dy_919))))));
return default;
}, 0, "", true), V.Undef);
vOf_67 = Fn((V _arrowThis928, int _argc921, V k_927, V _a924, V _a925, V _a926, V[] _rest922) => {
return ((V)((ToNum(vMid_66) * (0.94 + (0.12 * ToNum(k_927))))));
}, 1, "", true);
AMP_68 = 0.75;
W1_69 = 0.9;
W2_70 = 1.35;
M_71 = NewObj(2).Put("t1", ((V)(double.PositiveInfinity))).Put("t2", ((V)(double.PositiveInfinity))).V;
hxAt_72 = Fn((V _arrowThis936, int _argc929, V t_935, V _a932, V _a933, V _a934, V[] _rest930) => {
double a_937 = 0;
double ph_938 = 0;
if (Truthy((GetC(api_118, "_still", ref _ic[232]) is var _t939 && Truthy(_t939) ? _t939 : (Le(t_935, GetC(M_71, "t1", ref _ic[233])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_937 = (AMP_68 * Min(1D, ((ToNum(t_935) - ToNum(GetC(M_71, "t1", ref _ic[234]))) / 1500D)));
ph_938 = (Le(t_935, GetC(M_71, "t2", ref _ic[239])) ? (((ToNum(t_935) - ToNum(GetC(M_71, "t1", ref _ic[235]))) / 1000D) * W1_69) : ((((ToNum(GetC(M_71, "t2", ref _ic[236])) - ToNum(GetC(M_71, "t1", ref _ic[237]))) / 1000D) * W1_69) + (((ToNum(t_935) - ToNum(GetC(M_71, "t2", ref _ic[238]))) / 1000D) * W2_70)));
return ((V)((FdLibm.Sin(ph_938) * a_937)));
return default;
}, 1, "", true);
court_73 = Call(S_17, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").V(W_39).S(" ").V(H_40).End()))).Put("class", ((V)("yg-layer"))).Put("preserveAspectRatio", ((V)("none"))).V);
InvokeC(GetC(bg_37, "parentNode", ref _ic[240]), "insertBefore", ref _ic[241], court_73, bg_37);
Call(drawCourt_74, V.Undef, court_73);
shG_75 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
hoopG_76 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
backG_77 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_76);
slotB_78 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_76);
frontG_79 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_76);
pathG_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
slotH_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_37);
bandG_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_38);
{
V d_940 = default;
d_940 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_37);
Set(d_940, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))));
}
hx_83 = ((V)(0D));
netSw_84 = 0D;
netAt_85 = ((V)((-9D)));
lastHx_86 = V.Null;
posAt_90 = FnTup((V _arrowThis949, int _argc941, V S1_947, V t_948, V _a945, V _a946, V[] _rest942) => {
V f_950 = default;
double i_951 = 0;
double u_952 = 0;
V A_953 = default;
V B_954 = default;
f_950 = Call(cl_18, V.Undef, ((V)((ToNum(t_948) / DT_59))), ((V)(0D)), ((V)((ToNum(GetC(GetC(S1_947, "pos", ref _ic[242]), "length", ref _ic[243])) - 1.001))));
i_951 = System.Math.Floor(ToNum(f_950));
u_952 = (ToNum(f_950) - i_951);
A_953 = GetIdx(GetC(S1_947, "pos", ref _ic[244]), i_951);
B_954 = GetIdx(GetC(S1_947, "pos", ref _ic[245]), (i_951 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetIdx(A_953, 0D), GetIdx(B_954, 0D), ((V)(u_952))), Call(lerp_19, V.Undef, GetIdx(A_953, 1D), GetIdx(B_954, 1D), ((V)(u_952))), Call(lerp_19, V.Undef, GetIdx(A_953, 2D), GetIdx(B_954, 2D), ((V)(u_952))));
return default;
}, 2, "", true);
me_91 = InvokeC(ctx_36, "creature", ref _ic[247], GetC(ctx_36, "playerKey", ref _ic[246]), NewObj(1).Put("yaw", ((V)(180D))).V);
f0_92 = CallT(P_41, V.Undef, ((V)(PX_53)), ((V)(0D)), ((V)((0.25 + FZ_52))));
InvokeC(me_91, "set", ref _ic[248], f0_92.Get(0), f0_92.Get(1), ((V)((1.12 * ToNum(f0_92.Get(2))))));
meSh_93 = Invoke(YG_16, "shadow", shG_75, Add(f0_92.Get(0), ((V)(((10D * ToNum(f0_92.Get(2))) / 101.4)))), ((V)((ToNum(f0_92.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_92.Get(2))) / 101.4))), ((V)(0.2)));
balls_94 = Arr();
held_95 = V.Null;
nextAt_96 = ((V)(0D));
streak_97 = 0D;
fire_98 = 0D;
cheerT_99 = ((V)((-9D)));
missT_100 = ((V)((-9D)));
made_101 = 0D;
tNow_102 = ((V)(0D));
aim_103 = V.Null;
thr_104 = V.Null;
lastThrow_105 = V.Null;
clangAt_106 = ((V)(0D));
api_118 = NewObj(16).Put("start", Fn((V _self955, int _argc956, V _a958, V _a959, V _a960, V _a961, V[] _rest957) => {
if (_self955.IsNullish) _self955 = GlobalV;
if (!(Truthy(held_95))) {
held_95 = Call(mkBall_107, V.Undef);
}
InvokeC(balls_94, "forEach", ref _ic[253], Fn((V _arrowThis969, int _argc962, V b_968, V _a965, V _a966, V _a967, V[] _rest963) => {
InvokeC(GetC(b_968, "g", ref _ic[249]), "remove", ref _ic[250]);
InvokeC(GetC(b_968, "sh", ref _ic[251]), "remove", ref _ic[252]);
return default;
}, 1, "", true));
balls_94 = Arr();
streak_97 = 0D;
fire_98 = 0D;
made_101 = 0D;
Set(M_71, "t1", Set(M_71, "t2", ((V)(double.PositiveInfinity))));
hx_83 = ((V)(0D));
lastHx_86 = V.Null;
aim_103 = V.Null;
thr_104 = V.Null;
Call(drawPath_110, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self970, int _argc971, V p_977, V _a974, V _a975, V _a976, V[] _rest972) => {
if (_self970.IsNullish) _self970 = GlobalV;
aim_103 = NewObj(6).Put("x0", GetC(p_977, "x", ref _ic[254])).Put("y0", GetC(p_977, "y", ref _ic[255])).Put("x", GetC(p_977, "x", ref _ic[256])).Put("y", GetC(p_977, "y", ref _ic[257])).Put("p", V.Null).Put("S", V.Null).V;
return default;
}, 1, "down", false)).Put("move", Fn((V _self978, int _argc979, V p_985, V _a982, V _a983, V _a984, V[] _rest980) => {
if (_self978.IsNullish) _self978 = GlobalV;
if (!(Truthy(aim_103))) {
return default;
}
Set(aim_103, "x", GetC(p_985, "x", ref _ic[258]));
Set(aim_103, "y", GetC(p_985, "y", ref _ic[259]));
return default;
}, 1, "move", false)).Put("up", Fn((V _self986, int _argc987, V p_993, V _a990, V _a991, V _a992, V[] _rest988) => {
V pp_994 = default;
V S0_995 = default;
if (_self986.IsNullish) _self986 = GlobalV;
if (!(Truthy(aim_103))) {
return default;
}
if (Truthy(p_993)) {
Set(aim_103, "x", GetC(p_993, "x", ref _ic[260]));
Set(aim_103, "y", GetC(p_993, "y", ref _ic[261]));
}
if (Truthy(((!(Truthy(held_95)) ? V.True : V.False) is var _t996 && Truthy(_t996) ? _t996 : thr_104))) {
aim_103 = V.Null;
Call(drawPath_110, V.Undef, V.Null);
return default;
}
pp_994 = Call(pullOf_109, V.Undef, NewObj(2).Put("x", ((V)((ToNum(GetC(aim_103, "x", ref _ic[262])) - ToNum(GetC(aim_103, "x0", ref _ic[263])))))).Put("y", ((V)((ToNum(GetC(aim_103, "y", ref _ic[264])) - ToNum(GetC(aim_103, "y0", ref _ic[265])))))).V);
S0_995 = GetC(aim_103, "S", ref _ic[266]);
if (!(Truthy(pp_994))) {
aim_103 = V.Null;
Call(drawPath_110, V.Undef, V.Null);
return default;
}
Call(release_111, V.Undef, GetC(pp_994, "k", ref _ic[267]), GetC(pp_994, "a", ref _ic[268]), S0_995);
return default;
}, 1, "up", false)).Put("key", Fn((V _self997, int _argc998, V k_1004, V dn_1005, V _a1002, V _a1003, V[] _rest999) => {
if (_self997.IsNullish) _self997 = GlobalV;
if (Truthy((dn_1005 is var _t1006 && !Truthy(_t1006) ? _t1006 : ((SEqS(k_1004, " ") || SEqS(k_1004, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_95 is var _t1007 && !Truthy(_t1007) ? _t1007 : (!(Truthy(thr_104)) ? V.True : V.False)))) {
Call(release_111, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1016, int _argc1008, V k_1014, V a_1015, V _a1012, V _a1013, V[] _rest1009) => {
aim_103 = NewObj(6).Put("x0", ((V)((ToNum(W_39) / 2D)))).Put("y0", ((V)((ToNum(H_40) * 0.45)))).Put("x", ((V)(((ToNum(W_39) / 2D) - (ToNum(a_1015) * 60D))))).Put("y", ((V)((((ToNum(H_40) * 0.45) + 16D) + (ToNum(k_1014) * PULL_58))))).Put("p", NewObj(2).Put("k", k_1014).Put("a", a_1015).V).Put("S", V.Null).V;
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1025, int _argc1017, V k_1023, V a_1024, V _a1021, V _a1022, V[] _rest1018) => {
if (Truthy((held_95 is var _t1026 && !Truthy(_t1026) ? _t1026 : (!(Truthy(thr_104)) ? V.True : V.False)))) {
Call(release_111, V.Undef, k_1023, (a_1024.IsNullish ? ((V)(0D)) : a_1024));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1036, int _argc1027, V k_1033, V a_1034, V tL_1035, V _a1032, V[] _rest1028) => {
V S1_1037 = default;
S1_1037 = Call(sim_89, V.Undef, k_1033, a_1034, (tL_1035.IsNullish ? tNow_102 : tL_1035));
return NewObj(2).Put("scored", GetC(S1_1037, "scored", ref _ic[269])).Put("swish", GetC(S1_1037, "swish", ref _ic[270])).V;
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1044, int _argc1038, V _a1040, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
return InvokeC(balls_94, "map", ref _ic[274], FnTup((V _arrowThis1052, int _argc1045, V b_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
return new Tup(GetC(GetC(b_1051, "S", ref _ic[271]), "scored", ref _ic[272]), GetC(b_1051, "fired", ref _ic[273]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_71).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1059, int _argc1053, V _a1055, V _a1056, V _a1057, V _a1058, V[] _rest1054) => {
return (((!(!(Truthy(held_95))) && !(Truthy(thr_104))) && !(Truthy(aim_103))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1060, int _argc1061, V _a1063, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
if (_self1060.IsNullish) _self1060 = GlobalV;
aim_103 = V.Null;
Call(drawPath_110, V.Undef, V.Null);
InvokeC(ctx_36, "finish", ref _ic[275], NewObj(1).Put("sub", ((V)(JsStrBuf.Begin().N(made_101).S(" basket").S(((made_101 == 1D) ? "" : "s")).End()))).V);
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1067, int _argc1068, V st_1074, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
if (_self1067.IsNullish) _self1067 = GlobalV;
if (GeN(st_1074, 2D)) {
cheerT_99 = tNow_102;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1075, int _argc1076, V _a1078, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
if (_self1075.IsNullish) _self1075 = GlobalV;
InvokeC(court_73, "remove", ref _ic[276]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self1082, int _argc1083, V dt_1089, V t_1090, V _a1087, V _a1088, V[] _rest1084) => {
if (_self1082.IsNullish) _self1082 = GlobalV;
tNow_102 = t_1090;
hx_83 = Call(hxAt_72, V.Undef, t_1090);
Call(schedule_115, V.Undef);
if (Truthy(((((!(Truthy(held_95)) && !(Truthy(thr_104))) && Gt(t_1090, nextAt_96)) ? V.True : V.False) is var _t1091 && !Truthy(_t1091) ? _t1091 : GetC(ctx_36, "playing", ref _ic[277])))) {
held_95 = Call(mkBall_107, V.Undef);
Set(held_95, "pop", ((V)(0D)));
}
if (Truthy((held_95 is var _t1092 && !Truthy(_t1092) ? _t1092 : (!GetC(held_95, "pop", ref _ic[278]).IsNullish ? V.True : V.False)))) {
Set(held_95, "pop", ((V)(Min(1D, ((ToNum(t_1090) - ToNum(GetC(held_95, "born", ref _ic[279]))) / 220D)))));
if (GeN(GetC(held_95, "pop", ref _ic[280]), 1D)) {
Set(held_95, "pop", V.Null);
}
}
if (Truthy(((aim_103 is var _t1093 && !Truthy(_t1093) ? _t1093 : held_95) is var _t1094 && !Truthy(_t1094) ? _t1094 : (!(Truthy(thr_104)) ? V.True : V.False)))) {
V pp_1095 = default;
pp_1095 = Call(pullOf_109, V.Undef, NewObj(2).Put("x", ((V)((ToNum(GetC(aim_103, "x", ref _ic[281])) - ToNum(GetC(aim_103, "x0", ref _ic[282])))))).Put("y", ((V)((ToNum(GetC(aim_103, "y", ref _ic[283])) - ToNum(GetC(aim_103, "y0", ref _ic[284])))))).V);
Set(aim_103, "p", pp_1095);
if (Truthy(pp_1095)) {
Set(aim_103, "S", Call(sim_89, V.Undef, GetC(pp_1095, "k", ref _ic[285]), GetC(pp_1095, "a", ref _ic[286]), Add(t_1090, ((V)(THROW_57)))));
Call(drawPath_110, V.Undef, GetC(aim_103, "S", ref _ic[287]));
} else {
Set(aim_103, "S", V.Null);
Set(pathG_80, "innerHTML", ((V)("")));
Set(bandG_82, "innerHTML", ((V)("")));
Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, GetC(aim_103, "x0", ref _ic[288]))).Put("cy", Call(r2_20, V.Undef, GetC(aim_103, "y0", ref _ic[289]))).Put("r", ((V)(6D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0.6))).V, bandG_82);
}
}
if (Truthy((thr_104 is var _t1096 && !Truthy(_t1096) ? _t1096 : (Ge(t_1090, GetC(thr_104, "tL", ref _ic[290])) ? V.True : V.False)))) {
Call(launch_112, V.Undef);
}
if (Truthy(held_95)) {
if (Truthy(thr_104)) {
V u_1097 = default;
double e_1098 = 0;
u_1097 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1090) - ToNum(GetC(thr_104, "t0", ref _ic[291]))) / Max(1D, (ToNum(GetC(thr_104, "tL", ref _ic[292])) - ToNum(GetC(thr_104, "t0", ref _ic[293]))))))), ((V)(0D)), ((V)(1D)));
e_1098 = H1099(ToNum(u_1097));
Set(held_95, "x", Call(lerp_19, V.Undef, GetIdx(GetC(thr_104, "from", ref _ic[294]), 0D), REL_56.Get(0), ((V)(e_1098))));
Set(held_95, "y", Call(lerp_19, V.Undef, GetIdx(GetC(thr_104, "from", ref _ic[295]), 1D), REL_56.Get(1), ((V)(e_1098))));
Set(held_95, "z", Call(lerp_19, V.Undef, GetIdx(GetC(thr_104, "from", ref _ic[296]), 2D), REL_56.Get(2), ((V)(e_1098))));
} else {
V kk_1100 = default;
V pw_1101 = default;
kk_1100 = (GetC(held_95, "kk", ref _ic[297]) is var _t1102 && Truthy(_t1102) ? _t1102 : ((V)(0D)));
pw_1101 = Call(pawsAt_117, V.Undef);
if (Truthy(pw_1101)) {
Set(held_95, "x", GetIdx(pw_1101, 0D));
Set(held_95, "y", GetIdx(pw_1101, 1D));
Set(held_95, "z", GetIdx(pw_1101, 2D));
} else {
Set(held_95, "x", HOLD_55.Get(0));
Set(held_95, "y", ((V)(((ToNum(HOLD_55.Get(1)) - (0.22 * ToNum(kk_1100))) + ((FdLibm.Sin((ToNum(t_1090) / 400D)) * 0.012) * (1D - ToNum(kk_1100)))))));
Set(held_95, "z", ((V)((ToNum(HOLD_55.Get(2)) - (0.05 * ToNum(kk_1100))))));
}
Set(held_95, "fire", ((V)(((fire_98 > 0D) ? 1D : 0D))));
}
}
{
foreach (V _k1103 in new JsIter(balls_94)) {
V b_1104 = default;
b_1104 = _k1103;
double tt_1105 = 0;
Tup p_1106 = default;
V behind_1107 = default;
V lay_1108 = default;
tt_1105 = ((ToNum(t_1090) - ToNum(GetC(b_1104, "tl", ref _ic[298]))) / 1000D);
p_1106 = CallT(posAt_90, V.Undef, GetC(b_1104, "S", ref _ic[299]), ((V)(tt_1105)));
Set(b_1104, "x", p_1106.Get(0));
Set(b_1104, "y", p_1106.Get(1));
Set(b_1104, "z", p_1106.Get(2));
Set(b_1104, "spin", ((V)((tt_1105 * 9D))));
while ((Lt(GetC(b_1104, "fired", ref _ic[300]), GetC(GetC(GetC(b_1104, "S", ref _ic[301]), "ev", ref _ic[302]), "length", ref _ic[303])) && LeN(GetIdx(GetK(GetC(GetC(b_1104, "S", ref _ic[304]), "ev", ref _ic[305]), GetC(b_1104, "fired", ref _ic[306])), 0D), tt_1105))) {
V e_1109 = default;
e_1109 = GetIdx(GetIdx(GetC(GetC(b_1104, "S", ref _ic[307]), "ev", ref _ic[308]), IncM(b_1104, "fired", 1D, false)), 1D);
if (SEqS(e_1109, "rim")) {
if (((ToNum(t_1090) - ToNum(clangAt_106)) > 120D)) {
InvokeC(SFX_21, "clang", ref _ic[309]);
clangAt_106 = t_1090;
}
} else {
if ((SEqS(e_1109, "board") || SEqS(e_1109, "ground"))) {
InvokeC(SFX_21, "thud", ref _ic[310]);
} else {
if (SEqS(e_1109, "basket")) {
Call(basket_113, V.Undef, b_1104);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1104, "S", ref _ic[311]), "scored", ref _ic[312]))) && !(Truthy(GetC(b_1104, "missed", ref _ic[313])))) && ((tt_1105 >= 2.2) || (GeN(GetC(GetC(b_1104, "S", ref _ic[314]), "tGround", ref _ic[315]), 0D) && Ge(((V)(tt_1105)), GetC(GetC(b_1104, "S", ref _ic[316]), "tGround", ref _ic[317])))))) {
Set(b_1104, "missed", ((V)(1D)));
Call(missed_114, V.Undef);
}
behind_1107 = ((GtN(GetC(b_1104, "z", ref _ic[318]), (RZ_47 - 0.3)) && LtN(GetC(b_1104, "y", ref _ic[319]), (RY_46 + 0.9))) ? V.True : V.False);
lay_1108 = (Truthy(behind_1107) ? slotB_78 : slotH_81);
if (!SEq(GetC(GetC(b_1104, "g", ref _ic[320]), "parentNode", ref _ic[321]), lay_1108)) {
InvokeC(lay_1108, "appendChild", ref _ic[323], GetC(b_1104, "g", ref _ic[322]));
}
if (Truthy(((GetC(b_1104, "fire", ref _ic[324]) is var _t1110 && !Truthy(_t1110) ? _t1110 : (LtN(InvokeC(G("Math"), "random", ref _ic[325]), 0.5) ? V.True : V.False)) is var _t1111 && !Truthy(_t1111) ? _t1111 : ((tt_1105 < 1.2) ? V.True : V.False)))) {
Tup s_1112 = default;
s_1112 = CallT(P_41, V.Undef, GetC(b_1104, "x", ref _ic[326]), GetC(b_1104, "y", ref _ic[327]), GetC(b_1104, "z", ref _ic[328]));
Invoke(ctx_36, "burst", s_1112.Get(0), s_1112.Get(1), ((V)("spark")), ((V)(1D)), NewObj(4).Put("v", ((V)(30D))).Put("life", ((V)(0.4))).Put("g", ((V)((-40D)))).Put("col", ((V)("#ffb03a"))).V);
}
}
}
balls_94 = InvokeC(balls_94, "filter", ref _ic[334], Fn((V _arrowThis1120, int _argc1113, V b_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
if ((((ToNum(t_1090) - ToNum(GetC(b_1119, "tl", ref _ic[329]))) / 1000D) > LIFE_60)) {
InvokeC(GetC(b_1119, "g", ref _ic[330]), "remove", ref _ic[331]);
InvokeC(GetC(b_1119, "sh", ref _ic[332]), "remove", ref _ic[333]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_116, V.Undef, t_1090);
Call(drawHoop_87, V.Undef, t_1090);
{
foreach (V _k1121 in new JsIter(new ArrBuilder().Add(held_95).Spread(balls_94).V)) {
V b_1122 = default;
b_1122 = _k1121;
if (Truthy(b_1122)) {
Call(drawBall_108, V.Undef, b_1122, t_1090);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_87, V.Undef, ((V)(0D)));
held_95 = Call(mkBall_107, V.Undef);
return api_118;
return default;
}, 1, "make", false)).V);
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
