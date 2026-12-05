// yg-hoop.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_hoop_js
    {

        // eo (yg-hoop.js:30), called directly
        static double H897(double u_898) { return (1D - ((1D - u_898) * (1D - u_898))); }
        // ei (yg-hoop.js:30), called directly
        static double H1158(double u_953) { return (u_953 * u_953); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(343);
_mc = NewMC(87);
_sh = new Shape[137];
_ln = new string[][] {
new string[] { "d" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "transform", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "fill", "opacity" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "rx" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "fill" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "fill" },
new string[] { "x", "y", "width", "height", "fill", "filter", "clip-path", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity", "filter" },
new string[] { "d", "fill", "opacity", "transform" },
new string[] { "stroke", "stroke-width", "opacity", "stroke-linejoin" },
new string[] { "stroke-dasharray", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "d", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "x", "y", "width", "height", "fill", "opacity", "transform" },
new string[] { "class", "opacity" },
new string[] { "d", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "rx", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "x", "y", "z", "vx", "vz", "vy", "rim", "board", "scored", "bounces" },
new string[] { "pos", "ev", "scored", "swish", "tScore", "tGround", "k", "a", "tL" },
new string[] { "fill", "opacity" },
new string[] { "r", "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "g", "sh", "b", "sm", "hl", "fl", "x", "y", "z", "spin", "born", "fire" },
new string[] { "k", "a" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-dasharray", "stroke-linecap", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "t0", "tL", "k", "a", "S", "from" },
new string[] { "tL", "k" },
new string[] { "v", "life" },
new string[] { "armL", "armR", "lift", "sq", "tilt", "lean" },
new string[] { "armL", "armR", "lift", "sq" },
new string[] { "armL", "armR", "lift", "sq", "tilt", "lean" },
new string[] { "t1", "t2" },
new string[] { "viewBox", "class", "preserveAspectRatio" },
new string[] { "yaw" },
new string[] { "x0", "y0", "x", "y", "p", "S" },
new string[] { "x", "y" },
new string[] { "k", "a" },
new string[] { "x0", "y0", "x", "y", "p", "S" },
new string[] { "scored", "swish" },
new string[] { "sub" },
new string[] { "x", "y" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "v", "life", "g", "col" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1185 = _mc;
IC[] _ic23 = _ic;
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V SFX_21 = default;
V ICON_22 = default;
YG_16 = GetC(GV("window", ref _ic23[0]), "YardGames", ref _ic23[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic23[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic23[3]))))) {
return Call(GV("setTimeout", ref _ic23[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t24 = YG_16;
if (_t24.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t24));
{ V _t25 = Get(_t24, "S");
S_17 = _t25; }
{ V _t26 = Get(_t24, "cl");
cl_18 = _t26; }
{ V _t27 = Get(_t24, "lerp");
lerp_19 = _t27; }
{ V _t28 = Get(_t24, "r2");
r2_20 = _t28; }
{ V _t29 = Get(_t24, "SFX");
SFX_21 = _t29; } }
ICON_22 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"58\" width=\"120\" height=\"26\" fill=\"#9fdc6e\"/><path d=\"M14 84L36 58H84L106 84Z\" fill=\"#d9d4cc\"/>", "<rect x=\"57\" y=\"22\" width=\"5\" height=\"40\" rx=\"2\" fill=\"#3a3a44\"/><rect x=\"38\" y=\"8\" width=\"44\" height=\"28\" rx=\"3\" fill=\"#fff\" stroke=\"#e8483c\" stroke-width=\"2.5\"/><rect x=\"51\" y=\"18\" width=\"18\" height=\"12\" fill=\"none\" stroke=\"#e8483c\" stroke-width=\"2\"/>", "<ellipse cx=\"60\" cy=\"34\" rx=\"10\" ry=\"3\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/><path d=\"M51 35L54 46H66L69 35M55 35L57 46M65 35L63 46M60 35V46\" stroke=\"#fff\" stroke-width=\"1.2\" fill=\"none\"/>", "<circle cx=\"34\" cy=\"40\" r=\"9\" fill=\"#f07a2e\"/><path d=\"M25 40H43M34 31V49M27.5 33.5Q34 40 27.5 46.5M40.5 33.5Q34 40 40.5 46.5\" stroke=\"#7a3410\" stroke-width=\"1.2\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _mc1185[86], NewObj(12).Put("id", ((V)("hoop"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Shot"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff9a4a"))).Put("icon", ICON_22).Put("dur", ((V)(45D))).Put("stars", Arr(((V)(30D)), ((V)(60D)), ((V)(100D)))).Put("coinK", ((V)(0.35))).Put("hint", ((V)("Pull back to aim \u00b7 green = it goes in \u00b7 let go to throw"))).Put("how", Arr(((V)("Pull back from anywhere, like a slingshot. Farther = harder; to the side = aim the other way.")), ((V)("GREEN path = it goes in, RED = it misses. Let go to throw!")), ((V)("Swish 3, rim or bank 2. Every basket adds 10 seconds! Three in a row = on fire. At 20 points the hoop starts to move.")))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc938 = _mc;
IC[] _ic939 = _ic;
V bg_38 = default;
V fg_39 = default;
V W_40 = default;
V H_41 = default;
V P_42 = default;
double G_43 = 0;
double BR_44 = 0;
double RR_45 = 0;
double RT_46 = 0;
double RY_47 = 0;
double RZ_48 = 0;
double BZ_49 = 0;
double PZ_50 = 0;
double GZ_51 = 0;
double DW_52 = 0;
double FZ_53 = 0;
double PX_54 = 0;
double TH_55 = 0;
Tup HOLD_56 = default;
Tup REL_57 = default;
double THROW_58 = 0;
double PULL_59 = 0;
double DT_60 = 0;
double LIFE_61 = 0;
V SM_62 = default;
V eo_63 = default;
V ei_64 = default;
double L0_65 = 0;
double PH0_66 = 0;
V vMid_67 = default;
V vOf_68 = default;
double AMP_69 = 0;
double W1_70 = 0;
double W2_71 = 0;
V M_72 = default;
V hxAt_73 = default;
V court_74 = default;
V drawCourt_75 = default;
V shG_76 = default;
V hoopG_77 = default;
V backG_78 = default;
V slotB_79 = default;
V frontG_80 = default;
V pathG_81 = default;
V slotH_82 = default;
V bandG_83 = default;
V hx_84 = default;
double netSw_85 = 0;
V netAt_86 = default;
V lastHx_87 = default;
V drawHoop_88 = default;
V stepB_89 = default;
V sim_90 = default;
V posAt_91 = default;
V me_92 = default;
Tup f0_93 = default;
V meSh_94 = default;
V balls_95 = default;
V held_96 = default;
V nextAt_97 = default;
double streak_98 = 0;
double fire_99 = 0;
V cheerT_100 = default;
V missT_101 = default;
double made_102 = 0;
V tNow_103 = default;
V aim_104 = default;
V thr_105 = default;
V lastThrow_106 = default;
V clangAt_107 = default;
V mkBall_108 = default;
V drawBall_109 = default;
V pullOf_110 = default;
V drawPath_111 = default;
V release_112 = default;
V launch_113 = default;
V basket_114 = default;
V missed_115 = default;
V schedule_116 = default;
V poseMe_117 = default;
V pawsAt_118 = default;
V api_119 = default;
if (_self30.IsNullish) _self30 = GlobalV;
drawCourt_75 = Fn((V _self120, int _argc121, V sv_127, V _a124, V _a125, V _a126, V[] _rest122) => {
MC[] _mc231 = _mc;
IC[] _ic232 = _ic;
V q_128 = default;
V ln_129 = default;
V wp_130 = default;
V wr_131 = default;
V k0_132 = default;
V yAt_133 = default;
V yF_134 = default;
V yT_135 = default;
V pa_136 = default;
if (_self120.IsNullish) _self120 = GlobalV;
q_128 = Fn((V _arrowThis146, int _argc137, V pts_143, V a_144, V p_145, V _a142, V[] _rest138) => {
MC[] _mc163 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[0], _ln[0], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_143, "map", ref _mc163[0], Fn((V _arrowThis160, int _argc147, V _a149, V _a150, V _a151, V _a152, V[] _rest148) => {
Tup s_161 = default;
V x_155 = default;
V z_157 = default;
V y_159 = default;
{ V _t153 = ListOf(_a149);
{ V _t154 = GetIdx(_t153, 0D);
x_155 = _t154; }
{ V _t156 = GetIdx(_t153, 1D);
z_157 = _t156; }
{ V _t158 = GetIdx(_t153, 2D);
y_159 = _t158; }
}
s_161 = CallT(P_42, V.Undef, x_155, (y_159 is var _t162 && Truthy(_t162) ? _t162 : ((V)(0D))), z_157);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_161.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_161.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc163[1], ((V)("L")))).S("Z").End()))), a_144), (p_145 is var _t164 && Truthy(_t164) ? _t164 : sv_127));
}, 3, "", true);
ln_129 = Fn((V _arrowThis174, int _argc165, V pts_171, V a_172, V p_173, V _a170, V[] _rest166) => {
MC[] _mc191 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[1], _ln[1], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_171, "map", ref _mc191[2], Fn((V _arrowThis188, int _argc175, V _a177, V _a178, V _a179, V _a180, V[] _rest176) => {
Tup s_189 = default;
V x_183 = default;
V z_185 = default;
V y_187 = default;
{ V _t181 = ListOf(_a177);
{ V _t182 = GetIdx(_t181, 0D);
x_183 = _t182; }
{ V _t184 = GetIdx(_t181, 1D);
z_185 = _t184; }
{ V _t186 = GetIdx(_t181, 2D);
y_187 = _t186; }
}
s_189 = CallT(P_42, V.Undef, x_183, (y_187 is var _t190 && Truthy(_t190) ? _t190 : ((V)(0D))), z_185);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_189.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_189.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc191[3], ((V)("L")))).End())), ((V)("none"))), a_172), (p_173 is var _t192 && Truthy(_t192) ? _t192 : sv_127));
}, 3, "", true);
wp_130 = Fn((V _arrowThis201, int _argc193, V x_199, V y_200, V _a197, V _a198, V[] _rest194) => {
return Call(P_42, V.Undef, x_199, y_200, ((V)(GZ_51)));
}, 2, "", true);
wr_131 = Fn((V _arrowThis214, int _argc202, V x0_208, V y0_209, V x1_210, V y1_211, V[] _rest203) => {
Tup A_215 = default;
Tup B_216 = default;
V a_212 = default;
V p_213 = default;
a_212 = (_argc202 > 4 ? _rest203[0] : V.Undef);
p_213 = (_argc202 > 5 ? _rest203[1] : V.Undef);
A_215 = CallT(wp_130, V.Undef, x0_208, y1_211);
B_216 = CallT(wp_130, V.Undef, x1_210, y0_209);
return Call(S_17, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[2], _ln[2], Call(r2_20, V.Undef, A_215.Get(0)), Call(r2_20, V.Undef, A_215.Get(1)), Call(r2_20, V.Undef, ((V)((ToNum(B_216.Get(0)) - ToNum(A_215.Get(0)))))), Call(r2_20, V.Undef, ((V)((ToNum(B_216.Get(1)) - ToNum(A_215.Get(1))))))), a_212), (p_213 is var _t217 && Truthy(_t217) ? _t217 : sv_127));
return default;
}, 6, "", true);
k0_132 = CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_51))).Get(2);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, sv_127), "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"hcSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fbaf2\"/><stop offset=\"0.6\" stop-color=\"#b6e0fb\"/><stop offset=\"1\" stop-color=\"#e8f6ff\"/></linearGradient>").S("<radialGradient id=\"hcSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe6\" stop-opacity=\"0.95\"/><stop offset=\"0.35\" stop-color=\"#fff2b8\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffe9a0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"hcCon\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e9e4dc\"/><stop offset=\"1\" stop-color=\"#cdc5b8\"/></linearGradient>").S("<linearGradient id=\"hcLawn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8fcf62\"/><stop offset=\"1\" stop-color=\"#4f9a3c\"/></linearGradient>").S("<linearGradient id=\"hcWall\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedf\"/><stop offset=\"1\" stop-color=\"#e9dcc6\"/></linearGradient>").S("<linearGradient id=\"hcDoor\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fdfaf3\"/><stop offset=\"1\" stop-color=\"#e8e0d0\"/></linearGradient>").S("<linearGradient id=\"hcRoof\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9a4e3e\"/><stop offset=\"1\" stop-color=\"#c0664e\"/></linearGradient>").S("<linearGradient id=\"hcGlass\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9d6f2\"/><stop offset=\"0.5\" stop-color=\"#6aa8d8\"/><stop offset=\"1\" stop-color=\"#3f7fb8\"/></linearGradient>").S("<linearGradient id=\"hcAO\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2a3a\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#3a2a3a\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"hcBall\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffb070\"/><stop offset=\"0.55\" stop-color=\"#f07a2e\"/><stop offset=\"1\" stop-color=\"#b44a14\"/></radialGradient>").S("<filter id=\"hcGrain\" x=\"0\" y=\"0\" width=\"100%\" height=\"100%\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.85\" numOctaves=\"3\" seed=\"11\"/><feColorMatrix values=\"0 0 0 0 0.35  0 0 0 0 0.32  0 0 0 0 0.3  0 0 0 0.55 -0.12\"/><feComposite in2=\"SourceGraphic\" operator=\"in\"/></filter>").S("<filter id=\"hcBlur\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"2\"/></filter>").S("<clipPath id=\"hcDrive\"><path d=\"M").V(InvokeC(InvokeC(Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), "map", ref _mc231[4], Fn((V _arrowThis229, int _argc218, V _a220, V _a221, V _a222, V _a223, V[] _rest219) => {
Tup s_230 = default;
V x_226 = default;
V z_228 = default;
{ V _t224 = ListOf(_a220);
{ V _t225 = GetIdx(_t224, 0D);
x_226 = _t225; }
{ V _t227 = GetIdx(_t224, 1D);
z_228 = _t227; }
}
s_230 = CallT(P_42, V.Undef, x_226, ((V)(0D)), z_228);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_230.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_230.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc231[5], ((V)("L")))).S("Z\"/></clipPath>").End())), ref _ic232[5]);
yAt_133 = Fn((V _arrowThis240, int _argc233, V z_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), z_239).Get(1);
}, 1, "", true);
yF_134 = Call(yAt_133, V.Undef, ((V)(26D)));
yT_135 = Call(yAt_133, V.Undef, ((V)(14D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(yT_135, ((V)(40D))), ((V)("url(#hcSky)"))), sv_127);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[4], _ln[4], ((V)(90D)), ((V)(40D)), ((V)(130D)), ((V)("url(#hcSun)"))), sv_127);
InvokeC(Arr(Arr(((V)(110D)), ((V)(52D)), ((V)(0.8))), Arr(((V)(300D)), ((V)(34D)), ((V)(0.6))), Arr(((V)(560D)), ((V)(50D)), ((V)(0.75))), Arr(((V)(700D)), ((V)(24D)), ((V)(0.5))), Arr(((V)(450D)), ((V)(92D)), ((V)(0.42))), Arr(((V)(190D)), ((V)(104D)), ((V)(0.4)))), "forEach", ref _mc231[7], Fn((V _arrowThis254, int _argc241, V _a243, V _a244, V _a245, V _a246, V[] _rest242) => {
MC[] _mc270 = _mc;
V g_255 = default;
V x_249 = default;
V y_251 = default;
V k_253 = default;
{ V _t247 = ListOf(_a243);
{ V _t248 = GetIdx(_t247, 0D);
x_249 = _t248; }
{ V _t250 = GetIdx(_t247, 1D);
y_251 = _t250; }
{ V _t252 = GetIdx(_t247, 2D);
k_253 = _t252; }
}
g_255 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("translate(").V(x_249).S(" ").V(y_251).S(") scale(").V(k_253).S(")").End())), ((V)(0.9))), sv_127);
InvokeC(Arr(Arr(((V)((-28D))), ((V)(6D)), ((V)(17D))), Arr(((V)((-6D))), ((V)((-6D))), ((V)(24D))), Arr(((V)(20D)), ((V)(0D)), ((V)(20D))), Arr(((V)(38D)), ((V)(8D)), ((V)(13D))), Arr(((V)(4D)), ((V)(10D)), ((V)(18D))), Arr(((V)((-18D))), ((V)(12D)), ((V)(14D)))), "forEach", ref _mc270[6], Fn((V _arrowThis269, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
V a_264 = default;
V b_266 = default;
V r_268 = default;
{ V _t262 = ListOf(_a258);
{ V _t263 = GetIdx(_t262, 0D);
a_264 = _t263; }
{ V _t265 = GetIdx(_t262, 1D);
b_266 = _t265; }
{ V _t267 = GetIdx(_t262, 2D);
r_268 = _t267; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[6], _ln[6], a_264, b_266, r_268, ((V)("#ffffff"))), g_255);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)("M-44 18H52")), ((V)("#dcefff")), ((V)(6D)), ((V)("round"))), g_255);
return default;
}, 1, "", true));
{
JsStrBuf d_271 = null;
d_271 = JsStrBuf.Local(JsStrBuf.Begin().S("M-20 ").V(Call(r2_20, V.Undef, Add(yF_134, ((V)(6D))))).End());
{
double x_272 = 0;
x_272 = (-20D);
while (true) {
if (!(Le(((V)(x_272)), Add(W_40, ((V)(20D)))))) break;
d_271.S("Q").N((x_272 + 7D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yF_134) - 22D) - ((x_272 * 37D) % 23D)))))).S(" ").N((x_272 + 14D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yF_134) - 12D) - ((x_272 * 53D) % 11D))))));
x_272 = (x_272 + 14D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], ((V)(JsStrBuf.Begin().S(d_271.Str).S("V").V(Call(r2_20, V.Undef, Add(yT_135, ((V)(10D))))).S("H-20Z").End())), ((V)("#8fbf9a")), ((V)(0.75))), sv_127);
}
InvokeC(Arr(Arr(((V)(40D)), ((V)(1D))), Arr(((V)(150D)), ((V)(0.8))), Arr(((V)(640D)), ((V)(1.1))), Arr(((V)(745D)), ((V)(0.85)))), "forEach", ref _mc231[8], Fn((V _arrowThis285, int _argc274, V _a276, V _a277, V _a278, V _a279, V[] _rest275) => {
V y_286 = default;
V x_282 = default;
V k_284 = default;
{ V _t280 = ListOf(_a276);
{ V _t281 = GetIdx(_t280, 0D);
x_282 = _t281; }
{ V _t283 = GetIdx(_t280, 1D);
k_284 = _t283; }
}
y_286 = Add(yF_134, ((V)(4D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - (34D * ToNum(k_284)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (22D * ToNum(k_284))))))).S("L").V(x_282).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (44D * ToNum(k_284))))))).S("L").V(Add(x_282, ((V)((34D * ToNum(k_284)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (22D * ToNum(k_284))))))).S("V").V(Call(r2_20, V.Undef, y_286)).S("H").N((ToNum(x_282) - (34D * ToNum(k_284)))).S("Z").End())), ((V)("#c9a596")), ((V)(0.8))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").N((ToNum(x_282) - (40D * ToNum(k_284)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (18D * ToNum(k_284))))))).S("L").V(x_282).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (48D * ToNum(k_284))))))).S("L").V(Add(x_282, ((V)((40D * ToNum(k_284)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_286) - (18D * ToNum(k_284))))))).End())), ((V)("none")), ((V)("#a87a6a")), ((V)(3D)), ((V)(0.8))), sv_127);
return default;
}, 1, "", true));
{
JsStrBuf d_287 = null;
d_287 = JsStrBuf.Local(JsStrBuf.Begin().S("M-20 ").V(Call(r2_20, V.Undef, Add(yT_135, ((V)(8D))))).End());
{
double x_288 = 0;
x_288 = (-20D);
while (true) {
if (!(Le(((V)(x_288)), Add(W_40, ((V)(20D)))))) break;
d_287.S("Q").N((x_288 + 9D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yT_135) - 18D) - ((x_288 * 29D) % 19D)))))).S(" ").N((x_288 + 18D)).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(yT_135) - 6D) - ((x_288 * 41D) % 9D))))));
x_288 = (x_288 + 18D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)(JsStrBuf.Begin().S(d_287.Str).S("V").V(Call(r2_20, V.Undef, Add(yT_135, ((V)(26D))))).S("H-20Z").End())), ((V)("#5f9e5a"))), sv_127);
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], ((V)((-20D))), Call(r2_20, V.Undef, yT_135), Add(W_40, ((V)(40D))), H_41, ((V)("url(#hcLawn)"))), sv_127);
{
double i_290 = 0;
i_290 = (-18D);
while (true) {
if (!((i_290 <= 18D))) break;
double x0_292 = 0;
x0_292 = (i_290 * 0.9);
Call(q_128, V.Undef, Arr(Arr(((V)(x0_292)), ((V)((-1D)))), Arr(((V)((x0_292 + 0.45))), ((V)((-1D)))), Arr(((V)((x0_292 + 0.45))), ((V)(GZ_51))), Arr(((V)(x0_292)), ((V)(GZ_51)))), Lit(ref _sh[13], _ln[13], ((V)("#ffffff")), ((V)(0.06))));
i_290++;
}
}
InvokeC(Arr(Arr(((V)((-11.5))), ((V)((GZ_51 + 2.2))), ((V)(1.15))), Arr(((V)((-7.8))), ((V)((GZ_51 + 3.4))), ((V)(0.9))), Arr(((V)(7.2)), ((V)((GZ_51 + 2.6))), ((V)(1.2))), Arr(((V)(11.8)), ((V)((GZ_51 + 1.6))), ((V)(0.95)))), "forEach", ref _mc231[10], Fn((V _arrowThis306, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc325 = _mc;
Tup p_307 = default;
double k_308 = 0;
V x_301 = default;
V z_303 = default;
V kk_305 = default;
{ V _t299 = ListOf(_a295);
{ V _t300 = GetIdx(_t299, 0D);
x_301 = _t300; }
{ V _t302 = GetIdx(_t299, 1D);
z_303 = _t302; }
{ V _t304 = GetIdx(_t299, 2D);
kk_305 = _t304; }
}
p_307 = CallT(P_42, V.Undef, x_301, ((V)(0D)), z_303);
k_308 = (ToNum(p_307.Get(2)) * ToNum(kk_305));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[14], _ln[14], Call(r2_20, V.Undef, ((V)((ToNum(p_307.Get(0)) - (0.12 * k_308))))), Call(r2_20, V.Undef, ((V)((ToNum(p_307.Get(1)) - (2.2 * k_308))))), Call(r2_20, V.Undef, ((V)((0.24 * k_308)))), Call(r2_20, V.Undef, ((V)((2.2 * k_308)))), ((V)("#7a5034"))), sv_127);
InvokeC(Arr(Arr(((V)((-0.7))), ((V)((-2.4))), ((V)(0.75)), ((V)("#4f9a3e"))), Arr(((V)(0.6)), ((V)((-2.5))), ((V)(0.8)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-3.2))), ((V)(0.9)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.7))), ((V)(0.55)), ((V)("#66b456")))), "forEach", ref _mc325[9], Fn((V _arrowThis324, int _argc309, V _a311, V _a312, V _a313, V _a314, V[] _rest310) => {
V a_317 = default;
V b_319 = default;
V r_321 = default;
V c_323 = default;
{ V _t315 = ListOf(_a311);
{ V _t316 = GetIdx(_t315, 0D);
a_317 = _t316; }
{ V _t318 = GetIdx(_t315, 1D);
b_319 = _t318; }
{ V _t320 = GetIdx(_t315, 2D);
r_321 = _t320; }
{ V _t322 = GetIdx(_t315, 3D);
c_323 = _t322; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[15], _ln[15], Call(r2_20, V.Undef, Add(p_307.Get(0), ((V)((ToNum(a_317) * k_308))))), Call(r2_20, V.Undef, Add(p_307.Get(1), ((V)((ToNum(b_319) * k_308))))), Call(r2_20, V.Undef, ((V)((ToNum(r_321) * k_308)))), c_323), sv_127);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-7D)))), Arr(((V)(3.5)), ((V)(17D)))), "forEach", ref _mc231[11], Fn((V _arrowThis337, int _argc326, V _a328, V _a329, V _a330, V _a331, V[] _rest327) => {
V x0_334 = default;
V x1_336 = default;
{ V _t332 = ListOf(_a328);
{ V _t333 = GetIdx(_t332, 0D);
x0_334 = _t333; }
{ V _t335 = GetIdx(_t332, 1D);
x1_336 = _t335; }
}
Call(q_128, V.Undef, Arr(Arr(x0_334, ((V)((GZ_51 + 0.4))), ((V)(0D))), Arr(x1_336, ((V)((GZ_51 + 0.4))), ((V)(0D))), Arr(x1_336, ((V)((GZ_51 + 0.4))), ((V)(1.7))), Arr(x0_334, ((V)((GZ_51 + 0.4))), ((V)(1.7)))), Lit(ref _sh[16], _ln[16], ((V)("#e9d8bd"))));
{
V x_338 = default;
x_338 = x0_334;
while (true) {
if (!(Le(x_338, x1_336))) break;
Call(ln_129, V.Undef, Arr(Arr(x_338, ((V)((GZ_51 + 0.4))), ((V)(0D))), Arr(x_338, ((V)((GZ_51 + 0.4))), ((V)(1.72)))), Lit(ref _sh[17], _ln[17], ((V)("#cdb796")), ((V)(1D))));
x_338 = Add(x_338, ((V)(0.36)));
}
}
Call(ln_129, V.Undef, Arr(Arr(x0_334, ((V)((GZ_51 + 0.4))), ((V)(1.3))), Arr(x1_336, ((V)((GZ_51 + 0.4))), ((V)(1.3)))), Lit(ref _sh[18], _ln[18], ((V)("#cdb796")), ((V)(1.6))));
Call(ln_129, V.Undef, Arr(Arr(x0_334, ((V)((GZ_51 + 0.4))), ((V)(1.7))), Arr(x1_336, ((V)((GZ_51 + 0.4))), ((V)(1.7)))), Lit(ref _sh[19], _ln[19], ((V)("#fff4e0")), ((V)(2D))));
return default;
}, 1, "", true));
Call(q_128, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(2.75))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(2.75)))), Lit(ref _sh[20], _ln[20], ((V)("url(#hcWall)"))));
{
V g_340 = default;
g_340 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[21], _ln[21], ((V)("#dccdb3")), ((V)(0.8)), ((V)(0.9))), sv_127);
{
double y_341 = 0;
y_341 = 0.25;
while (true) {
if (!((y_341 < 2.7))) break;
Call(ln_129, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(y_341))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(y_341)))), NewObj(0).V, g_340);
y_341 = (y_341 + 0.24);
}
}
}
Call(q_128, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0D))), Arr(((V)(3.5)), ((V)(GZ_51)), ((V)(0.16))), Arr(((V)((-7D))), ((V)(GZ_51)), ((V)(0.16)))), Lit(ref _sh[22], _ln[22], ((V)("#bdb3a6"))));
Call(q_128, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.72))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.72))), Arr(((V)(3.4)), ((V)(GZ_51)), ((V)(3.5))), Arr(((V)((-6.9))), ((V)(GZ_51)), ((V)(3.5)))), Lit(ref _sh[23], _ln[23], ((V)("url(#hcRoof)"))));
{
V g_343 = default;
g_343 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[24], _ln[24], ((V)("#8a4434")), ((V)(0.9)), ((V)(0.55))), sv_127);
{
double y_344 = 0;
y_344 = 2.9;
while (true) {
if (!((y_344 < 3.5))) break;
Call(ln_129, V.Undef, Arr(Arr(((V)((-7.1))), ((V)(GZ_51)), ((V)(y_344))), Arr(((V)(3.6)), ((V)(GZ_51)), ((V)(y_344)))), NewObj(0).V, g_343);
y_344 = (y_344 + 0.17);
}
}
}
Call(q_128, V.Undef, Arr(Arr(((V)((-1.9))), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(1.9)), ((V)(GZ_51)), ((V)(2.7))), Arr(((V)(0D)), ((V)(GZ_51)), ((V)(4.05)))), Lit(ref _sh[25], _ln[25], ((V)("#f6eedf")), ((V)("#dccdb3")), ((V)(1D))));
{
Tup a_346 = default;
Tup b_347 = default;
Tup c_348 = default;
a_346 = CallT(wp_130, V.Undef, ((V)((-2.05))), ((V)(2.62)));
b_347 = CallT(wp_130, V.Undef, ((V)(0D)), ((V)(4.2)));
c_348 = CallT(wp_130, V.Undef, ((V)(2.05)), ((V)(2.62)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_346.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_346.Get(1))).S("L").V(Call(r2_20, V.Undef, b_347.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_347.Get(1))).S("L").V(Call(r2_20, V.Undef, c_348.Get(0))).S(" ").V(Call(r2_20, V.Undef, c_348.Get(1))).End())), ((V)("none")), ((V)("#9a4e3e")), ((V)(4.5)), ((V)("round"))), sv_127);
}
{
Tup v_349 = default;
v_349 = CallT(wp_130, V.Undef, ((V)(0D)), ((V)(3.35)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[27], _ln[27], Call(r2_20, V.Undef, v_349.Get(0)), Call(r2_20, V.Undef, v_349.Get(1)), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(k0_132))))), ((V)("#e4d6bf")), ((V)("#c9b89c")), ((V)(1D))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(v_349.Get(0)) - (0.16 * ToNum(k0_132))))))).S(" ").V(Call(r2_20, V.Undef, v_349.Get(1))).S("H").V(Call(r2_20, V.Undef, Add(v_349.Get(0), ((V)((0.16 * ToNum(k0_132))))))).S("M").V(Call(r2_20, V.Undef, v_349.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(v_349.Get(1)) - (0.16 * ToNum(k0_132))))))).S("V").V(Call(r2_20, V.Undef, Add(v_349.Get(1), ((V)((0.16 * ToNum(k0_132))))))).End())), ((V)("#c9b89c")), ((V)(1D))), sv_127);
}
Call(q_128, V.Undef, Arr(Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.68))), Arr(((V)(3.7)), ((V)(GZ_51)), ((V)(2.76))), Arr(((V)((-7.2))), ((V)(GZ_51)), ((V)(2.76)))), Lit(ref _sh[29], _ln[29], ((V)("#e7e2d8"))));
Call(wr_131, V.Undef, ((V)((-7D))), ((V)(2.5)), ((V)(3.5)), ((V)(2.68)), Lit(ref _sh[30], _ln[30], ((V)("#3a2a3a")), ((V)(0.08))));
Call(wr_131, V.Undef, ((V)(3.18)), ((V)(0.1)), ((V)(3.3)), ((V)(2.7)), Lit(ref _sh[31], _ln[31], ((V)("#e2ddd2")), ((V)("#c9c2b4")), ((V)(0.6))));
Call(wr_131, V.Undef, ((V)((-1.35))), ((V)(0D)), ((V)(1.35)), ((V)(2.22)), Lit(ref _sh[32], _ln[32], ((V)("#e6dccb"))));
Call(wr_131, V.Undef, ((V)((-1.25))), ((V)(0D)), ((V)(1.25)), ((V)(2.12)), Lit(ref _sh[33], _ln[33], ((V)("url(#hcDoor)"))));
{
double r_350 = 0;
r_350 = 0D;
while (true) {
if (!((r_350 < 4D))) break;
double y0_352 = 0;
double y1_353 = 0;
y0_352 = (r_350 * 0.53);
y1_353 = (y0_352 + 0.53);
Call(ln_129, V.Undef, Arr(Arr(((V)((-1.25))), ((V)(GZ_51)), ((V)(y1_353))), Arr(((V)(1.25)), ((V)(GZ_51)), ((V)(y1_353)))), Lit(ref _sh[34], _ln[34], ((V)("#d3c8b4")), ((V)(1.2))));
{
double c_354 = 0;
c_354 = 0D;
while (true) {
if (!((c_354 < 4D))) break;
double x0_356 = 0;
x0_356 = ((-1.18) + (c_354 * 0.6));
if ((r_350 == 3D)) {
Call(wr_131, V.Undef, ((V)((x0_356 + 0.05))), ((V)((y0_352 + 0.14))), ((V)((x0_356 + 0.5))), ((V)((y0_352 + 0.42))), Lit(ref _sh[35], _ln[35], ((V)("url(#hcGlass)")), ((V)("#cfc4b0")), ((V)(1D))));
} else {
Call(wr_131, V.Undef, ((V)((x0_356 + 0.05))), ((V)((y0_352 + 0.1))), ((V)((x0_356 + 0.5))), ((V)((y0_352 + 0.42))), Lit(ref _sh[36], _ln[36], ((V)("none")), ((V)("#d8cdb9")), ((V)(1D))));
}
c_354++;
}
}
r_350++;
}
}
Call(wr_131, V.Undef, ((V)((-0.16))), ((V)(0.5)), ((V)(0.16)), ((V)(0.55)), Lit(ref _sh[37], _ln[37], ((V)("#9a9488")), ((V)(1D))));
Call(wr_131, V.Undef, ((V)((-2.45))), ((V)(0D)), ((V)((-1.75))), ((V)(2.08)), Lit(ref _sh[38], _ln[38], ((V)("#7fa3c4"))));
Call(wr_131, V.Undef, ((V)((-2.4))), ((V)(0D)), ((V)((-1.8))), ((V)(2.03)), Lit(ref _sh[39], _ln[39], ((V)("#8fb2d2"))));
Call(wr_131, V.Undef, ((V)((-2.3))), ((V)(1.3)), ((V)((-1.9))), ((V)(1.9)), Lit(ref _sh[40], _ln[40], ((V)("url(#hcGlass)"))));
{
Tup k_357 = default;
k_357 = CallT(wp_130, V.Undef, ((V)((-1.88))), ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[41], _ln[41], Call(r2_20, V.Undef, k_357.Get(0)), Call(r2_20, V.Undef, k_357.Get(1)), ((V)(1.6)), ((V)("#e6c060"))), sv_127);
}
Call(wr_131, V.Undef, ((V)((-4.9))), ((V)(0.95)), ((V)((-3.5))), ((V)(2.05)), Lit(ref _sh[42], _ln[42], ((V)("#ffffff"))));
Call(wr_131, V.Undef, ((V)((-4.83))), ((V)(1.02)), ((V)((-3.57))), ((V)(1.98)), Lit(ref _sh[43], _ln[43], ((V)("url(#hcGlass)"))));
Call(ln_129, V.Undef, Arr(Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.02))), Arr(((V)((-4.2))), ((V)(GZ_51)), ((V)(1.98)))), Lit(ref _sh[44], _ln[44], ((V)("#ffffff")), ((V)(1.6))));
Call(ln_129, V.Undef, Arr(Arr(((V)((-4.83))), ((V)(GZ_51)), ((V)(1.5))), Arr(((V)((-3.57))), ((V)(GZ_51)), ((V)(1.5)))), Lit(ref _sh[45], _ln[45], ((V)("#ffffff")), ((V)(1.6))));
Call(wr_131, V.Undef, ((V)((-5.25))), ((V)(0.95)), ((V)((-4.95))), ((V)(2.05)), Lit(ref _sh[46], _ln[46], ((V)("#6f8fb0"))));
Call(wr_131, V.Undef, ((V)((-3.45))), ((V)(0.95)), ((V)((-3.15))), ((V)(2.05)), Lit(ref _sh[47], _ln[47], ((V)("#6f8fb0"))));
Call(wr_131, V.Undef, ((V)((-4.95))), ((V)(0.8)), ((V)((-3.45))), ((V)(0.95)), Lit(ref _sh[48], _ln[48], ((V)("#a8764a"))));
InvokeC(Arr(Arr(((V)((-4.8))), ((V)("#ff6f91"))), Arr(((V)((-4.55))), ((V)("#ffd84a"))), Arr(((V)((-4.3))), ((V)("#ff9fd0"))), Arr(((V)((-4.05))), ((V)("#ffffff"))), Arr(((V)((-3.8))), ((V)("#ff6f91"))), Arr(((V)((-3.6))), ((V)("#ffd84a")))), "forEach", ref _mc231[12], Fn((V _arrowThis369, int _argc358, V _a360, V _a361, V _a362, V _a363, V[] _rest359) => {
Tup p_370 = default;
V x_366 = default;
V col_368 = default;
{ V _t364 = ListOf(_a360);
{ V _t365 = GetIdx(_t364, 0D);
x_366 = _t365; }
{ V _t367 = GetIdx(_t364, 1D);
col_368 = _t367; }
}
p_370 = CallT(wp_130, V.Undef, x_366, ((V)(1D)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], Call(r2_20, V.Undef, p_370.Get(0)), Call(r2_20, V.Undef, p_370.Get(1)), ((V)(2.4)), ((V)("#5fa84c"))), sv_127);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], Call(r2_20, V.Undef, p_370.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(p_370.Get(1)) - 1.5)))), ((V)(1.7)), col_368), sv_127);
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc231[13], Fn((V _arrowThis378, int _argc371, V x_377, V _a374, V _a375, V _a376, V[] _rest372) => {
Tup p_379 = default;
p_379 = CallT(wp_130, V.Undef, x_377, ((V)(1.95)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[51], _ln[51], Call(r2_20, V.Undef, ((V)((ToNum(p_379.Get(0)) - 2.2)))), Call(r2_20, V.Undef, ((V)((ToNum(p_379.Get(1)) - 4D)))), ((V)(4.4)), ((V)(7D)), ((V)(1.4)), ((V)("#3a3a44"))), sv_127);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[52], _ln[52], Call(r2_20, V.Undef, ((V)((ToNum(p_379.Get(0)) - 1.4)))), Call(r2_20, V.Undef, ((V)((ToNum(p_379.Get(1)) - 3D)))), ((V)(2.8)), ((V)(4.6)), ((V)(0.8)), ((V)("#fff2c4"))), sv_127);
return default;
}, 1, "", true));
Call(q_128, V.Undef, Arr(Arr(((V)((-7D))), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)(GZ_51))), Arr(((V)(3.5)), ((V)((GZ_51 - 0.5)))), Arr(((V)((-7D))), ((V)((GZ_51 - 0.5))))), Lit(ref _sh[53], _ln[53], ((V)("url(#hcAO)"))));
InvokeC(Arr(((V)((-1.6))), ((V)(1.6))), "forEach", ref _mc231[16], Fn((V _arrowThis387, int _argc380, V x_386, V _a383, V _a384, V _a385, V[] _rest381) => {
MC[] _mc404 = _mc;
Tup p_388 = default;
V k_389 = default;
p_388 = CallT(P_42, V.Undef, x_386, ((V)(0D)), ((V)((GZ_51 - 0.25))));
k_389 = p_388.Get(2);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[54], _ln[54], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_388.Get(0)) - (0.16 * ToNum(k_389))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_388.Get(1)) - (0.3 * ToNum(k_389))))))).S("L").V(Call(r2_20, V.Undef, Add(p_388.Get(0), ((V)((0.16 * ToNum(k_389))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_388.Get(1)) - (0.3 * ToNum(k_389))))))).S("L").V(Call(r2_20, V.Undef, Add(p_388.Get(0), ((V)((0.12 * ToNum(k_389))))))).S(" ").V(Call(r2_20, V.Undef, p_388.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_388.Get(0)) - (0.12 * ToNum(k_389))))))).S(" ").V(Call(r2_20, V.Undef, p_388.Get(1))).S("Z").End())), ((V)("#c96a44"))), sv_127);
InvokeC(Arr(Arr(((V)((-0.1))), ((V)((-0.42))), ((V)(0.14))), Arr(((V)(0.08)), ((V)((-0.46))), ((V)(0.15))), Arr(((V)(0D)), ((V)((-0.55))), ((V)(0.13)))), "forEach", ref _mc404[14], Fn((V _arrowThis403, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
V a_398 = default;
V b_400 = default;
V r_402 = default;
{ V _t396 = ListOf(_a392);
{ V _t397 = GetIdx(_t396, 0D);
a_398 = _t397; }
{ V _t399 = GetIdx(_t396, 1D);
b_400 = _t399; }
{ V _t401 = GetIdx(_t396, 2D);
r_402 = _t401; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[55], _ln[55], Call(r2_20, V.Undef, Add(p_388.Get(0), ((V)((ToNum(a_398) * ToNum(k_389)))))), Call(r2_20, V.Undef, Add(p_388.Get(1), ((V)((ToNum(b_400) * ToNum(k_389)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_402) * ToNum(k_389))))), ((V)("#58a64a"))), sv_127);
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-0.08))), ((V)((-0.5)))), Arr(((V)(0.07)), ((V)((-0.56)))), Arr(((V)(0.02)), ((V)((-0.44))))), "forEach", ref _mc404[15], Fn((V _arrowThis417, int _argc405, V _a407, V i_411, V _a409, V _a410, V[] _rest406) => {
V a_414 = default;
V b_416 = default;
{ V _t412 = ListOf(_a407);
{ V _t413 = GetIdx(_t412, 0D);
a_414 = _t413; }
{ V _t415 = GetIdx(_t412, 1D);
b_416 = _t415; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[56], _ln[56], Call(r2_20, V.Undef, Add(p_388.Get(0), ((V)((ToNum(a_414) * ToNum(k_389)))))), Call(r2_20, V.Undef, Add(p_388.Get(1), ((V)((ToNum(b_416) * ToNum(k_389)))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_389))))), GetK(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff"))), i_411)), sv_127);
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-2.1))), ((V)((-16D)))), Arr(((V)(2.05)), ((V)(16D)))), "forEach", ref _mc231[18], Fn((V _arrowThis429, int _argc418, V _a420, V _a421, V _a422, V _a423, V[] _rest419) => {
MC[] _mc450 = _mc;
V x0_426 = default;
V x1_428 = default;
{ V _t424 = ListOf(_a420);
{ V _t425 = GetIdx(_t424, 0D);
x0_426 = _t425; }
{ V _t427 = GetIdx(_t424, 1D);
x1_428 = _t427; }
}
{
double x_430 = 0;
x_430 = Min(ToNum(x0_426), ToNum(x1_428));
while (true) {
if (!((x_430 < Max(ToNum(x0_426), ToNum(x1_428))))) break;
Tup p_432 = default;
V k_433 = default;
V g_434 = default;
p_432 = CallT(P_42, V.Undef, ((V)((x_430 + 0.2))), ((V)(0D)), ((V)((GZ_51 - 0.35))));
k_433 = p_432.Get(2);
g_434 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, sv_127);
InvokeC(Arr(Arr(((V)((-0.24))), ((V)((-0.34))), ((V)(0.3))), Arr(((V)(0.04)), ((V)((-0.46))), ((V)(0.34))), Arr(((V)(0.26)), ((V)((-0.32))), ((V)(0.28)))), "forEach", ref _mc450[17], Fn((V _arrowThis449, int _argc435, V _a437, V i_441, V _a439, V _a440, V[] _rest436) => {
V a_444 = default;
V b_446 = default;
V r_448 = default;
{ V _t442 = ListOf(_a437);
{ V _t443 = GetIdx(_t442, 0D);
a_444 = _t443; }
{ V _t445 = GetIdx(_t442, 1D);
b_446 = _t445; }
{ V _t447 = GetIdx(_t442, 2D);
r_448 = _t447; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[57], _ln[57], Call(r2_20, V.Undef, Add(p_432.Get(0), ((V)((ToNum(a_444) * ToNum(k_433)))))), Call(r2_20, V.Undef, Add(p_432.Get(1), ((V)((ToNum(b_446) * ToNum(k_433)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_448) * ToNum(k_433))))), ((V)((SEqN(i_441, 1D) ? "#5aa24c" : "#4c9140")))), g_434);
}, 2, "", true));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[58], _ln[58], Call(r2_20, V.Undef, ((V)((ToNum(p_432.Get(0)) - (0.05 * ToNum(k_433)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_432.Get(1)) - (0.6 * ToNum(k_433)))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_433))))), ((V)("#7cc46a")), ((V)(0.7))), g_434);
x_430 = (x_430 + 0.42);
}
}
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(3D)), ((V)(6.4))), Arr(((V)((-5.2))), ((V)(5.6)))), "forEach", ref _mc231[20], Fn((V _arrowThis462, int _argc451, V _a453, V _a454, V _a455, V _a456, V[] _rest452) => {
MC[] _mc481 = _mc;
Tup p_463 = default;
V k_464 = default;
V tx_459 = default;
V tz_461 = default;
{ V _t457 = ListOf(_a453);
{ V _t458 = GetIdx(_t457, 0D);
tx_459 = _t458; }
{ V _t460 = GetIdx(_t457, 1D);
tz_461 = _t460; }
}
p_463 = CallT(P_42, V.Undef, tx_459, ((V)(0D)), tz_461);
k_464 = p_463.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[59], _ln[59], Call(r2_20, V.Undef, ((V)((ToNum(p_463.Get(0)) - (0.4 * ToNum(k_464)))))), Call(r2_20, V.Undef, Add(p_463.Get(1), ((V)((0.05 * ToNum(k_464)))))), Call(r2_20, V.Undef, ((V)((1.1 * ToNum(k_464))))), Call(r2_20, V.Undef, ((V)((0.25 * ToNum(k_464))))), ((V)("#2a4a20")), ((V)(0.25))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[60], _ln[60], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_463.Get(0)) - (0.1 * ToNum(k_464))))))).S(" ").V(Call(r2_20, V.Undef, p_463.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_463.Get(0)) - (0.06 * ToNum(k_464))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_463.Get(1)) - (2D * ToNum(k_464))))))).S("L").V(Call(r2_20, V.Undef, Add(p_463.Get(0), ((V)((0.06 * ToNum(k_464))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_463.Get(1)) - (2D * ToNum(k_464))))))).S("L").V(Call(r2_20, V.Undef, Add(p_463.Get(0), ((V)((0.12 * ToNum(k_464))))))).S(" ").V(Call(r2_20, V.Undef, p_463.Get(1))).S("Z").End())), ((V)("#7a5034"))), sv_127);
InvokeC(Arr(Arr(((V)((-0.6))), ((V)((-2.2))), ((V)(0.62)), ((V)("#4f9a3e"))), Arr(((V)(0.55)), ((V)((-2.3))), ((V)(0.66)), ((V)("#4f9a3e"))), Arr(((V)(0D)), ((V)((-2.9))), ((V)(0.75)), ((V)("#5aa84a"))), Arr(((V)((-0.3))), ((V)((-3.3))), ((V)(0.5)), ((V)("#66b456"))), Arr(((V)(0.35)), ((V)((-3.2))), ((V)(0.48)), ((V)("#66b456"))), Arr(((V)(0.1)), ((V)((-2.5))), ((V)(0.6)), ((V)("#5aa84a")))), "forEach", ref _mc481[19], Fn((V _arrowThis480, int _argc465, V _a467, V _a468, V _a469, V _a470, V[] _rest466) => {
V a_473 = default;
V b_475 = default;
V r_477 = default;
V c_479 = default;
{ V _t471 = ListOf(_a467);
{ V _t472 = GetIdx(_t471, 0D);
a_473 = _t472; }
{ V _t474 = GetIdx(_t471, 1D);
b_475 = _t474; }
{ V _t476 = GetIdx(_t471, 2D);
r_477 = _t476; }
{ V _t478 = GetIdx(_t471, 3D);
c_479 = _t478; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[61], _ln[61], Call(r2_20, V.Undef, Add(p_463.Get(0), ((V)((ToNum(a_473) * ToNum(k_464)))))), Call(r2_20, V.Undef, Add(p_463.Get(1), ((V)((ToNum(b_475) * ToNum(k_464)))))), Call(r2_20, V.Undef, ((V)((ToNum(r_477) * ToNum(k_464))))), c_479), sv_127);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-3.6))), ((V)(2.2))), Arr(((V)(3.3)), ((V)(1.6))), Arr(((V)((-6.4))), ((V)(3.2))), Arr(((V)(5.6)), ((V)(3.4)))), "forEach", ref _mc231[21], Fn((V _arrowThis494, int _argc482, V _a484, V i_488, V _a486, V _a487, V[] _rest483) => {
Tup p_495 = default;
V k_496 = default;
V x_491 = default;
V z_493 = default;
{ V _t489 = ListOf(_a484);
{ V _t490 = GetIdx(_t489, 0D);
x_491 = _t490; }
{ V _t492 = GetIdx(_t489, 1D);
z_493 = _t492; }
}
p_495 = CallT(P_42, V.Undef, x_491, ((V)(0D)), z_493);
k_496 = p_495.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[62], _ln[62], Call(r2_20, V.Undef, p_495.Get(0)), Call(r2_20, V.Undef, p_495.Get(1)), Call(r2_20, V.Undef, ((V)((0.7 * ToNum(k_496))))), Call(r2_20, V.Undef, ((V)((0.16 * ToNum(k_496))))), ((V)("#8a5a34")), ((V)(0.85))), sv_127);
{
double j_497 = 0;
j_497 = 0D;
while (true) {
if (!((j_497 < 7D))) break;
double a_499 = 0;
V c_500 = default;
a_499 = ((-0.55) + (j_497 * 0.18));
c_500 = GetIdx(Arr(((V)("#ff6f91")), ((V)("#ffd84a")), ((V)("#ffffff")), ((V)("#ff9fd0"))), (ToNum(Add(i_488, ((V)(j_497)))) % 4D));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[63], _ln[63], Call(r2_20, V.Undef, Add(p_495.Get(0), ((V)((a_499 * ToNum(k_496)))))), Call(r2_20, V.Undef, ((V)(((ToNum(p_495.Get(1)) - (0.12 * ToNum(k_496))) - ((System.Math.Abs(FdLibm.Sin((j_497 * 1.7))) * 0.1) * ToNum(k_496)))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_496))))), ((V)("#58a64a"))), sv_127);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[64], _ln[64], Call(r2_20, V.Undef, Add(p_495.Get(0), ((V)((a_499 * ToNum(k_496)))))), Call(r2_20, V.Undef, ((V)(((ToNum(p_495.Get(1)) - (0.2 * ToNum(k_496))) - ((System.Math.Abs(FdLibm.Sin((j_497 * 1.7))) * 0.1) * ToNum(k_496)))))), Call(r2_20, V.Undef, ((V)((0.055 * ToNum(k_496))))), c_500), sv_127);
j_497++;
}
}
return default;
}, 2, "", true));
Call(q_128, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[65], _ln[65], ((V)("url(#hcCon)"))));
{
double y0_501 = 0;
y0_501 = (ToNum(CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(GZ_51))).Get(1)) - 6D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[66], _ln[66], ((V)(0D)), Call(r2_20, V.Undef, ((V)(y0_501))), W_40, Call(r2_20, V.Undef, ((V)((ToNum(H_41) - y0_501)))), ((V)("#ffffff")), ((V)("url(#hcGrain)")), ((V)("url(#hcDrive)")), ((V)(0.9))), sv_127);
}
Call(q_128, V.Undef, Arr(Arr(((V)((-DW_52))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)((-1D)))), Arr(((V)(((-DW_52) + 0.06))), ((V)(GZ_51))), Arr(((V)((-DW_52))), ((V)(GZ_51)))), Lit(ref _sh[67], _ln[67], ((V)("#b8b0a2"))));
Call(q_128, V.Undef, Arr(Arr(((V)((DW_52 - 0.06))), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)((-1D)))), Arr(((V)(DW_52)), ((V)(GZ_51))), Arr(((V)((DW_52 - 0.06))), ((V)(GZ_51)))), Lit(ref _sh[68], _ln[68], ((V)("#b8b0a2"))));
InvokeC(Arr(((V)(1.4)), ((V)(3D)), ((V)(4.6)), ((V)(6.2))), "forEach", ref _mc231[22], Fn((V _arrowThis509, int _argc502, V z_508, V _a505, V _a506, V _a507, V[] _rest503) => {
Call(ln_129, V.Undef, Arr(Arr(((V)((-DW_52))), z_508), Arr(((V)(DW_52)), z_508)), Lit(ref _sh[69], _ln[69], ((V)("#a89e90")), Call(r2_20, V.Undef, ((V)(((1.6 * ToNum(CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), z_508).Get(2))) / 100D))))));
Call(ln_129, V.Undef, Arr(Arr(((V)((-DW_52))), Add(z_508, ((V)(0.03)))), Arr(((V)(DW_52)), Add(z_508, ((V)(0.03))))), Lit(ref _sh[70], _ln[70], ((V)("#f4f0ea")), Call(r2_20, V.Undef, ((V)(((1.2 * ToNum(CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), z_508).Get(2))) / 100D)))), ((V)(0.8))));
return default;
}, 1, "", true));
Call(ln_129, V.Undef, Arr(Arr(((V)(0D)), ((V)((-1D)))), Arr(((V)(0D)), ((V)(GZ_51)))), Lit(ref _sh[71], _ln[71], ((V)("#b5ab9c")), ((V)(1D)), ((V)(0.6))));
Call(ln_129, V.Undef, Arr(Arr(((V)((-1.5))), ((V)(2.3))), Arr(((V)((-1.28))), ((V)(2.55))), Arr(((V)((-1.36))), ((V)(2.8))), Arr(((V)((-1.1))), ((V)(3D)))), Lit(ref _sh[72], _ln[72], ((V)("#8f8578")), ((V)(1.1)), ((V)(0.7))));
Call(ln_129, V.Undef, Arr(Arr(((V)(1.2)), ((V)(5.1))), Arr(((V)(1.36)), ((V)(5.4))), Arr(((V)(1.25)), ((V)(5.7)))), Lit(ref _sh[73], _ln[73], ((V)("#8f8578")), ((V)(0.9)), ((V)(0.6))));
{
Tup p_510 = default;
V k_511 = default;
p_510 = CallT(P_42, V.Undef, ((V)(0.7)), ((V)(0D)), ((V)(6.9)));
k_511 = p_510.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], Call(r2_20, V.Undef, p_510.Get(0)), Call(r2_20, V.Undef, p_510.Get(1)), Call(r2_20, V.Undef, ((V)((0.45 * ToNum(k_511))))), Call(r2_20, V.Undef, ((V)((0.12 * ToNum(k_511))))), ((V)("#5a5450")), ((V)(0.22)), ((V)("url(#hcBlur)"))), sv_127);
}
InvokeC(Arr(Arr(((V)((-1.2))), ((V)(1.9)), ((V)("#d9883a")), ((V)(20D))), Arr(((V)(1.5)), ((V)(2.4)), ((V)("#c8642e")), ((V)((-30D)))), Arr(((V)((-0.4))), ((V)(4D)), ((V)("#e0a040")), ((V)(60D))), Arr(((V)(1.1)), ((V)(0.8)), ((V)("#c8642e")), ((V)(10D))), Arr(((V)((-1.6))), ((V)(5.6)), ((V)("#d9883a")), ((V)((-50D))))), "forEach", ref _mc231[23], Fn((V _arrowThis527, int _argc512, V _a514, V _a515, V _a516, V _a517, V[] _rest513) => {
Tup p_528 = default;
double k_529 = 0;
V x_520 = default;
V z_522 = default;
V c_524 = default;
V r_526 = default;
{ V _t518 = ListOf(_a514);
{ V _t519 = GetIdx(_t518, 0D);
x_520 = _t519; }
{ V _t521 = GetIdx(_t518, 1D);
z_522 = _t521; }
{ V _t523 = GetIdx(_t518, 2D);
c_524 = _t523; }
{ V _t525 = GetIdx(_t518, 3D);
r_526 = _t525; }
}
p_528 = CallT(P_42, V.Undef, x_520, ((V)(0D)), z_522);
k_529 = (ToNum(p_528.Get(2)) / 100D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[75], _ln[75], ((V)("M0 -6Q5 -2 0 6Q-5 -2 0 -6Z")), c_524, ((V)(0.85)), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, p_528.Get(0))).S(" ").V(Call(r2_20, V.Undef, p_528.Get(1))).S(") rotate(").V(r_526).S(") scale(").V(Call(r2_20, V.Undef, ((V)((k_529 * 1.4))))).S(" ").V(Call(r2_20, V.Undef, ((V)((k_529 * 0.7))))).S(")").End()))), sv_127);
return default;
}, 1, "", true));
pa_136 = Lit(ref _sh[76], _ln[76], ((V)("#ffffff")), ((V)(2.4)), ((V)(0.82)), ((V)("round")));
Call(ln_129, V.Undef, Arr(Arr(((V)((-0.9))), ((V)((BZ_49 - 0.02)))), Arr(((V)((-0.9))), ((V)(2.3))), Arr(((V)(0.9)), ((V)(2.3))), Arr(((V)(0.9)), ((V)((BZ_49 - 0.02))))), pa_136);
Call(ln_129, V.Undef, Arr(Arr(((V)(((-DW_52) + 0.08))), ((V)(BZ_49))), Arr(((V)((DW_52 - 0.08))), ((V)(BZ_49)))), pa_136);
{
V pts_530 = default;
V p2_531 = default;
pts_530 = Arr();
{
double i_532 = 0;
i_532 = 0D;
while (true) {
if (!((i_532 <= 24D))) break;
double a_534 = 0;
a_534 = ((System.Math.PI * i_532) / 24D);
PushC(pts_530, ref _mc231[24], Arr(((V)((FdLibm.Cos(a_534) * 0.9))), ((V)((2.3 - (FdLibm.Sin(a_534) * 0.9))))));
i_532++;
}
}
Call(ln_129, V.Undef, pts_530, pa_136);
p2_531 = Arr();
{
double i_535 = 0;
i_535 = 0D;
while (true) {
if (!((i_535 <= 24D))) break;
double a_537 = 0;
a_537 = ((System.Math.PI * i_535) / 24D);
PushC(p2_531, ref _mc231[25], Arr(((V)((FdLibm.Cos(a_537) * 0.9))), ((V)((2.3 + (FdLibm.Sin(a_537) * 0.9))))));
i_535++;
}
}
Call(ln_129, V.Undef, p2_531, Object_assign(NewObj(0).V, pa_136, Lit(ref _sh[77], _ln[77], ((V)("5 6")), ((V)(0.6)))));
}
{
V pts_538 = default;
double R_539 = 0;
pts_538 = Arr();
R_539 = 3.6;
{
double i_540 = 0;
i_540 = 0D;
while (true) {
if (!((i_540 <= 40D))) break;
double a_542 = 0;
double x_543 = 0;
double z_544 = 0;
a_542 = ((-1.05) + ((2.1 * i_540) / 40D));
x_543 = (FdLibm.Sin(a_542) * R_539);
z_544 = (RZ_48 - (FdLibm.Cos(a_542) * R_539));
if ((System.Math.Abs(x_543) <= (DW_52 - 0.1))) {
PushC(pts_538, ref _mc231[26], Arr(((V)(x_543)), ((V)(z_544))));
}
i_540++;
}
}
Call(ln_129, V.Undef, pts_538, pa_136);
}
{
Tup p_545 = default;
V k_546 = default;
V b_547 = default;
p_545 = CallT(P_42, V.Undef, ((V)(2.25)), ((V)(0D)), ((V)(4.4)));
k_546 = p_545.Get(2);
b_547 = Fn((V _arrowThis556, int _argc548, V dx_554, V dy_555, V _a552, V _a553, V[] _rest549) => {
V cx_557 = default;
V cy_558 = default;
double r_559 = 0;
cx_557 = Add(p_545.Get(0), ((V)((ToNum(dx_554) * ToNum(k_546)))));
cy_558 = Add(p_545.Get(1), ((V)((ToNum(dy_555) * ToNum(k_546)))));
r_559 = (0.12 * ToNum(k_546));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[78], _ln[78], Call(r2_20, V.Undef, cx_557), Call(r2_20, V.Undef, cy_558), Call(r2_20, V.Undef, ((V)(r_559))), ((V)("url(#hcBall)"))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(cx_557) - r_559))))).S(" ").V(Call(r2_20, V.Undef, cy_558)).S("H").V(Call(r2_20, V.Undef, Add(cx_557, ((V)(r_559))))).S("M").V(Call(r2_20, V.Undef, cx_557)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(cy_558) - r_559))))).S("V").V(Call(r2_20, V.Undef, Add(cy_558, ((V)(r_559))))).End())), ((V)("#7a3410")), ((V)(0.7)), ((V)(0.8))), sv_127);
return default;
}, 2, "", true);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[80], _ln[80], Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(0)) - (0.1 * ToNum(k_546)))))), Call(r2_20, V.Undef, p_545.Get(1)), Call(r2_20, V.Undef, ((V)((0.4 * ToNum(k_546))))), Call(r2_20, V.Undef, ((V)((0.07 * ToNum(k_546))))), ((V)("#2a4a20")), ((V)(0.25))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(0)) - (0.3 * ToNum(k_546))))))).S(" ").V(Call(r2_20, V.Undef, p_545.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(1)) - (0.55 * ToNum(k_546))))))).S("M").V(Call(r2_20, V.Undef, Add(p_545.Get(0), ((V)((0.3 * ToNum(k_546))))))).S(" ").V(Call(r2_20, V.Undef, p_545.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(1)) - (0.55 * ToNum(k_546))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(0)) - (0.32 * ToNum(k_546))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(1)) - (0.3 * ToNum(k_546))))))).S("H").V(Call(r2_20, V.Undef, Add(p_545.Get(0), ((V)((0.32 * ToNum(k_546))))))).S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(0)) - (0.32 * ToNum(k_546))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_545.Get(1)) - (0.55 * ToNum(k_546))))))).S("H").V(Call(r2_20, V.Undef, Add(p_545.Get(0), ((V)((0.32 * ToNum(k_546))))))).End())), ((V)("#4a4a56")), ((V)(1.4)), ((V)("round"))), sv_127);
Call(b_547, V.Undef, ((V)((-0.14))), ((V)((-0.43))));
Call(b_547, V.Undef, ((V)(0.14)), ((V)((-0.43))));
Call(b_547, V.Undef, ((V)(0.02)), ((V)((-0.15))));
}
{
Tup p_560 = default;
V k_561 = default;
p_560 = CallT(P_42, V.Undef, ((V)((-2.05))), ((V)(0D)), ((V)(3.7)));
k_561 = p_560.Get(2);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, p_560.Get(0)), Call(r2_20, V.Undef, p_560.Get(1)), Call(r2_20, V.Undef, ((V)((0.3 * ToNum(k_561))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_561))))), ((V)("#2a4a20")), ((V)(0.22))), sv_127);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(0)) - (0.28 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(1)) - (0.02 * ToNum(k_561))))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(0)) - (0.1 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(1)) - (0.1 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_560.Get(0), ((V)((0.02 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(1)) - (0.04 * ToNum(k_561))))))).S("L").V(Call(r2_20, V.Undef, Add(p_560.Get(0), ((V)((0.06 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_560.Get(1), ((V)((0.02 * ToNum(k_561))))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(0)) - (0.3 * ToNum(k_561))))))).S(" ").V(Call(r2_20, V.Undef, Add(p_560.Get(1), ((V)((0.04 * ToNum(k_561))))))).S("Z").End())), ((V)("#ff8fb8")), ((V)("#e0608e")), ((V)(0.8))), sv_127);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[84], _ln[84], Call(r2_20, V.Undef, Add(p_560.Get(0), ((V)((0.1 * ToNum(k_561)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(1)) - (0.24 * ToNum(k_561)))))), Call(r2_20, V.Undef, ((V)((0.08 * ToNum(k_561))))), Call(r2_20, V.Undef, ((V)((0.24 * ToNum(k_561))))), ((V)(1.2)), ((V)("#5cc2ff")), ((V)("#2f86c8")), ((V)(0.7))), sv_127);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[85], _ln[85], Call(r2_20, V.Undef, Add(p_560.Get(0), ((V)((0.11 * ToNum(k_561)))))), Call(r2_20, V.Undef, ((V)((ToNum(p_560.Get(1)) - (0.29 * ToNum(k_561)))))), Call(r2_20, V.Undef, ((V)((0.06 * ToNum(k_561))))), Call(r2_20, V.Undef, ((V)((0.05 * ToNum(k_561))))), ((V)(0.8)), ((V)("#f0f4f8"))), sv_127);
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[86], _ln[86], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("url(#hcSun)")), ((V)(0.25)), ((V)("translate(-180 -300) scale(2.2)"))), sv_127);
return default;
}, 1, "drawCourt", false);
drawHoop_88 = Fn((V _self562, int _argc563, V t_569, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc607 = _mc;
IC[] _ic597 = _ic;
V moving_570 = default;
V swaying_571 = default;
V sun_572 = default;
V gq_573 = default;
Tup pb_574 = default;
Tup pt_575 = default;
double pw_576 = 0;
Tup pd_577 = default;
Tup a1_578 = default;
Tup a2_579 = default;
Tup a3_580 = default;
Tup a4_581 = default;
Tup b1_582 = default;
Tup b2_583 = default;
double bw_584 = 0;
double bh_585 = 0;
Tup s1_586 = default;
Tup s2_587 = default;
Tup br_588 = default;
Tup c_589 = default;
V arc_590 = default;
double sw_591 = 0;
JsStrBuf nd_592 = null;
V ring_593 = default;
V r0_594 = default;
V r1_595 = default;
V r2b_596 = default;
if (_self562.IsNullish) _self562 = GlobalV;
moving_570 = ((System.Math.Abs((ToNum(hx_84) - ToNum((lastHx_87.IsNullish ? ((V)(1000000000D)) : lastHx_87)))) > 0.0001) ? V.True : V.False);
swaying_571 = (((ToNum(t_569) - ToNum(netAt_86)) < 1600D) ? V.True : V.False);
if (((!(Truthy(moving_570)) && !(Truthy(swaying_571))) && !lastHx_87.IsNullish)) {
return default;
}
lastHx_87 = hx_84;
SetC(backG_78, "innerHTML", ((V)("")), ref _ic597[6]);
SetC(frontG_80, "innerHTML", ((V)("")), ref _ic597[7]);
InvokeC(InvokeC(shG_76, "querySelectorAll", ref _mc607[28], ((V)(".hs"))), "forEach", ref _mc607[29], Fn((V _arrowThis605, int _argc598, V e_604, V _a601, V _a602, V _a603, V[] _rest599) => {
MC[] _mc606 = _mc;
return InvokeC(e_604, "remove", ref _mc606[27]);
}, 1, "", true));
sun_572 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[87], _ln[87], ((V)("hs")), ((V)(0.2))), shG_76);
InvokeC(shG_76, "insertBefore", ref _mc607[30], sun_572, GetC(shG_76, "firstChild", ref _ic597[8]));
gq_573 = Fn((V _arrowThis615, int _argc608, V pts_614, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc629 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_614, "map", ref _mc629[31], Fn((V _arrowThis627, int _argc616, V _a618, V _a619, V _a620, V _a621, V[] _rest617) => {
Tup s_628 = default;
V x_624 = default;
V z_626 = default;
{ V _t622 = ListOf(_a618);
{ V _t623 = GetIdx(_t622, 0D);
x_624 = _t623; }
{ V _t625 = GetIdx(_t622, 1D);
z_626 = _t625; }
}
s_628 = CallT(P_42, V.Undef, x_624, ((V)(0D)), z_626);
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, s_628.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_628.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc629[32], ((V)("L")))).S("Z").End())), ((V)("#2a2034"))), sun_572);
}, 1, "", true);
Call(gq_573, V.Undef, Arr(Arr(((V)((ToNum(hx_84) - 0.06))), ((V)(PZ_50))), Arr(Add(hx_84, ((V)(0.06))), ((V)(PZ_50))), Arr(Add(hx_84, ((V)(1.05))), ((V)((PZ_50 - 3.2)))), Arr(Add(hx_84, ((V)(0.93))), ((V)((PZ_50 - 3.2))))));
Call(gq_573, V.Undef, Arr(Arr(Add(hx_84, ((V)(0.95))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_84, ((V)(2.55))), ((V)((PZ_50 - 2.95)))), Arr(Add(hx_84, ((V)(2.75))), ((V)((PZ_50 - 4.05)))), Arr(Add(hx_84, ((V)(1.15))), ((V)((PZ_50 - 4.05))))));
pb_574 = CallT(P_42, V.Undef, hx_84, ((V)(0D)), ((V)(PZ_50)));
pt_575 = CallT(P_42, V.Undef, hx_84, ((V)(3.6)), ((V)(PZ_50)));
pw_576 = (0.11 * ToNum(pb_574.Get(2)));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], Call(r2_20, V.Undef, pb_574.Get(0)), Call(r2_20, V.Undef, pb_574.Get(1)), Call(r2_20, V.Undef, ((V)((0.55 * ToNum(pb_574.Get(2)))))), Call(r2_20, V.Undef, ((V)((0.1 * ToNum(pb_574.Get(2)))))), ((V)("#2a2034")), ((V)(0.28))), backG_78);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(0)) - (0.42 * ToNum(pb_574.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_574.Get(1))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(0)) - (0.36 * ToNum(pb_574.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(1)) - (0.22 * ToNum(pb_574.Get(2)))))))).S("H").V(Call(r2_20, V.Undef, Add(pb_574.Get(0), ((V)((0.36 * ToNum(pb_574.Get(2)))))))).S("L").V(Call(r2_20, V.Undef, Add(pb_574.Get(0), ((V)((0.42 * ToNum(pb_574.Get(2)))))))).S(" ").V(Call(r2_20, V.Undef, pb_574.Get(1))).S("Z").End())), ((V)("#3a3a46"))), backG_78);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[91], _ln[91], Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(0)) - (pw_576 / 2D))))), Call(r2_20, V.Undef, pt_575.Get(1)), Call(r2_20, V.Undef, ((V)(pw_576))), Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(1)) - ToNum(pt_575.Get(1)))))), ((V)("url(#hcPole)"))), backG_78);
pd_577 = CallT(P_42, V.Undef, hx_84, ((V)(1.5)), ((V)(PZ_50)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[92], _ln[92], Call(r2_20, V.Undef, ((V)((ToNum(pb_574.Get(0)) - (pw_576 * 0.9))))), Call(r2_20, V.Undef, pd_577.Get(1)), Call(r2_20, V.Undef, ((V)((pw_576 * 1.8)))), Call(r2_20, V.Undef, ((V)(((ToNum(pb_574.Get(1)) - (0.22 * ToNum(pb_574.Get(2)))) - ToNum(pd_577.Get(1)))))), ((V)(3D)), ((V)("url(#hcPad)"))), backG_78);
a1_578 = CallT(P_42, V.Undef, hx_84, ((V)(3.5)), ((V)(PZ_50)));
a2_579 = CallT(P_42, V.Undef, hx_84, ((V)(3.42)), ((V)((BZ_49 + 0.05))));
a3_580 = CallT(P_42, V.Undef, hx_84, ((V)(3.1)), ((V)(PZ_50)));
a4_581 = CallT(P_42, V.Undef, hx_84, ((V)(3D)), ((V)((BZ_49 + 0.05))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a1_578.Get(0))).S(" ").V(Call(r2_20, V.Undef, a1_578.Get(1))).S("L").V(Call(r2_20, V.Undef, a2_579.Get(0))).S(" ").V(Call(r2_20, V.Undef, a2_579.Get(1))).S("M").V(Call(r2_20, V.Undef, a3_580.Get(0))).S(" ").V(Call(r2_20, V.Undef, a3_580.Get(1))).S("L").V(Call(r2_20, V.Undef, a4_581.Get(0))).S(" ").V(Call(r2_20, V.Undef, a4_581.Get(1))).End())), ((V)("#3a3a46")), ((V)(4D)), ((V)("round"))), backG_78);
b1_582 = CallT(P_42, V.Undef, ((V)((ToNum(hx_84) - 0.9))), ((V)(3.85)), ((V)(BZ_49)));
b2_583 = CallT(P_42, V.Undef, Add(hx_84, ((V)(0.9))), ((V)(2.78)), ((V)(BZ_49)));
bw_584 = (ToNum(b2_583.Get(0)) - ToNum(b1_582.Get(0)));
bh_585 = (ToNum(b2_583.Get(1)) - ToNum(b1_582.Get(1)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[94], _ln[94], Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)(2D)))), Call(r2_20, V.Undef, Add(b1_582.Get(1), ((V)(3D)))), Call(r2_20, V.Undef, ((V)(bw_584))), Call(r2_20, V.Undef, ((V)(bh_585))), ((V)(4D)), ((V)("#2a2034")), ((V)(0.25))), backG_78);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[95], _ln[95], Call(r2_20, V.Undef, b1_582.Get(0)), Call(r2_20, V.Undef, b1_582.Get(1)), Call(r2_20, V.Undef, ((V)(bw_584))), Call(r2_20, V.Undef, ((V)(bh_585))), ((V)(4D)), ((V)("url(#hcBoard)")), ((V)("#f4f6fa")), ((V)(4D))), backG_78);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[96], _ln[96], Call(r2_20, V.Undef, b1_582.Get(0)), Call(r2_20, V.Undef, b1_582.Get(1)), Call(r2_20, V.Undef, ((V)(bw_584))), Call(r2_20, V.Undef, ((V)(bh_585))), ((V)(4D)), ((V)("none")), ((V)("#9aa4b4")), ((V)(1D))), backG_78);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)((bw_584 * 0.12)))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_582.Get(1), ((V)(3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)((bw_584 * 0.3)))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_582.Get(1), ((V)(3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)((bw_584 * 0.12)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(b2_583.Get(1)) - 3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(b2_583.Get(1)) - 3D))))).S("L").V(Call(r2_20, V.Undef, Add(b1_582.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, Add(b1_582.Get(1), ((V)((bh_585 * 0.4)))))).S("Z").End())), ((V)("#ffffff")), ((V)(0.6))), backG_78);
s1_586 = CallT(P_42, V.Undef, ((V)((ToNum(hx_84) - 0.3))), ((V)(3.5)), ((V)(BZ_49)));
s2_587 = CallT(P_42, V.Undef, Add(hx_84, ((V)(0.3))), ((V)(3.08)), ((V)(BZ_49)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[98], _ln[98], Call(r2_20, V.Undef, s1_586.Get(0)), Call(r2_20, V.Undef, s1_586.Get(1)), Call(r2_20, V.Undef, ((V)((ToNum(s2_587.Get(0)) - ToNum(s1_586.Get(0)))))), Call(r2_20, V.Undef, ((V)((ToNum(s2_587.Get(1)) - ToNum(s1_586.Get(1)))))), ((V)("none")), ((V)("#e8483c")), ((V)(2.4))), backG_78);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[99], _ln[99], Call(r2_20, V.Undef, b1_582.Get(0)), Call(r2_20, V.Undef, ((V)((ToNum(b2_583.Get(1)) - 2.6)))), Call(r2_20, V.Undef, ((V)(bw_584))), ((V)(2.6)), ((V)("#e8483c"))), backG_78);
br_588 = CallT(P_42, V.Undef, hx_84, ((V)((RY_47 - 0.02))), ((V)((BZ_49 - 0.01))));
c_589 = CallT(P_42, V.Undef, hx_84, ((V)(RY_47)), ((V)(RZ_48)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(br_588.Get(0)) - 3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_588.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(br_588.Get(0), ((V)(3.5))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(br_588.Get(1)) - 2D))))).S("L").V(Call(r2_20, V.Undef, Add(c_589.Get(0), ((V)(2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_589.Get(1)) - 1D) - ((RR_45 * ToNum(c_589.Get(2))) * 0.3)))))).S("L").V(Call(r2_20, V.Undef, ((V)((ToNum(c_589.Get(0)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(c_589.Get(1)) - 1D) - ((RR_45 * ToNum(c_589.Get(2))) * 0.3)))))).S("Z").End())), ((V)("#c8501e"))), backG_78);
arc_590 = Fn((V _arrowThis641, int _argc630, V a0_636, V a1_637, V w_638, V col_639, V[] _rest631) => {
JsStrBuf d_642 = null;
V g_640 = default;
g_640 = (_argc630 > 4 ? _rest631[0] : V.Undef);
d_642 = JsStrBuf.Local("");
{
double i_643 = 0;
i_643 = 0D;
while (true) {
if (!((i_643 <= 16D))) break;
V a_645 = default;
Tup s_646 = default;
a_645 = Add(a0_636, ((V)((((ToNum(a1_637) - ToNum(a0_636)) * i_643) / 16D))));
s_646 = CallT(P_42, V.Undef, Add(hx_84, ((V)((FdLibm.Cos(ToNum(a_645)) * RR_45)))), ((V)(RY_47)), ((V)((RZ_48 + (FdLibm.Sin(ToNum(a_645)) * RR_45)))));
d_642.S((NumTruthy(i_643) ? "L" : "M")).V(Call(r2_20, V.Undef, s_646.Get(0))).S(" ").V(Call(r2_20, V.Undef, s_646.Get(1)));
i_643++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)(d_642.Str)), ((V)("none")), col_639, w_638, ((V)("round"))), g_640);
return default;
}, 5, "", true);
Call(arc_590, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((V)(2.6)), ((V)("#c8501e")), backG_78);
sw_591 = ((netSw_85 * FdLibm.Sin(((ToNum(t_569) - ToNum(netAt_86)) / 70D))) * FdLibm.Exp(((-(ToNum(t_569) - ToNum(netAt_86))) / 500D)));
nd_592 = JsStrBuf.Local("");
ring_593 = Fn((V _arrowThis656, int _argc647, V yy_653, V rr_654, V k_655, V _a652, V[] _rest648) => {
MC[] _mc668 = _mc;
IC[] _ic667 = _ic;
return InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic667[9]), V.Undef, ((V)(12D)))).V, "map", ref _mc668[33], Fn((V _arrowThis665, int _argc657, V __663, V i_664, V _a661, V _a662, V[] _rest658) => {
double a_666 = 0;
a_666 = (((ToNum(i_664) / 12D) * System.Math.PI) * 2D);
return Call(P_42, V.Undef, Add(Add(hx_84, ((V)((FdLibm.Cos(a_666) * ToNum(rr_654))))), ((V)(((sw_591 * 0.05) * ToNum(k_655))))), yy_653, ((V)((RZ_48 + (FdLibm.Sin(a_666) * ToNum(rr_654))))));
return default;
}, 2, "", true));
}, 3, "", true);
r0_594 = Call(ring_593, V.Undef, ((V)(RY_47)), ((V)(RR_45)), ((V)(0D)));
r1_595 = Call(ring_593, V.Undef, ((V)((RY_47 - 0.22))), ((V)((RR_45 * 0.82))), ((V)(1D)));
r2b_596 = Call(ring_593, V.Undef, ((V)((RY_47 - 0.42))), ((V)((RR_45 * 0.6))), ((V)(2D)));
{
double i_669 = 0;
i_669 = 0D;
while (true) {
if (!((i_669 < 12D))) break;
double j_671 = 0;
j_671 = ((i_669 + 1D) % 12D);
nd_592.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_594, i_669), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_594, i_669), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_595, j_671), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_595, j_671), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_596, i_669), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_596, i_669), 1)));
nd_592.S("M").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_594, j_671), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r0_594, j_671), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_595, i_669), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r1_595, i_669), 1))).S("L").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_596, j_671), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(r2b_596, j_671), 1)));
i_669++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], ((V)(nd_592.Str)), ((V)("none")), ((V)("#ffffff")), ((V)(0.9)), ((V)(0.95))), frontG_80);
Call(arc_590, V.Undef, ((V)(System.Math.PI)), ((V)((System.Math.PI * 2D))), ((V)(3D)), ((V)("#f07a2e")), frontG_80);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[103], _ln[103], Call(r2_20, V.Undef, c_589.Get(0)), Call(r2_20, V.Undef, c_589.Get(1)), Call(r2_20, V.Undef, ((V)((RR_45 * ToNum(c_589.Get(2)))))), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_589.Get(2))) * 0.3)))), ((V)("none")), ((V)("#ffb070")), ((V)(0.8)), ((V)(0.6))), frontG_80);
return default;
}, 1, "drawHoop", false);
stepB_89 = Fn((V _self672, int _argc673, V b_679, V dt_680, V h_681, V t_682, V[] _rest674) => {
MC[] _mc702 = _mc;
IC[] _ic696 = _ic;
V py_684 = default;
double ins0_685 = 0;
double rx_686 = 0;
double rz_687 = 0;
V d_688 = default;
V qx_689 = default;
double qz_690 = 0;
double ex_691 = 0;
double ey_692 = 0;
double ez_693 = 0;
double dist_694 = 0;
double din_695 = 0;
V @out_683 = default;
if (_self672.IsNullish) _self672 = GlobalV;
@out_683 = (_argc673 > 4 ? _rest674[0] : V.Undef);
py_684 = GetC(b_679, "y", ref _ic696[10]);
ins0_685 = Hypot((ToNum(GetC(b_679, "x", ref _ic696[11])) - ToNum(h_681)), (ToNum(GetC(b_679, "z", ref _ic696[12])) - RZ_48));
OpSetC(b_679, "vy", 1, ((V)((G_43 * ToNum(dt_680)))), ref _ic696[13]);
OpSetC(b_679, "x", 0, ((V)((ToNum(GetC(b_679, "vx", ref _ic696[14])) * ToNum(dt_680)))), ref _ic696[15]);
OpSetC(b_679, "y", 0, ((V)((ToNum(GetC(b_679, "vy", ref _ic696[16])) * ToNum(dt_680)))), ref _ic696[17]);
OpSetC(b_679, "z", 0, ((V)((ToNum(GetC(b_679, "vz", ref _ic696[18])) * ToNum(dt_680)))), ref _ic696[19]);
rx_686 = (ToNum(GetC(b_679, "x", ref _ic696[20])) - ToNum(h_681));
rz_687 = (ToNum(GetC(b_679, "z", ref _ic696[21])) - RZ_48);
d_688 = (((V)(Hypot(rx_686, rz_687))) is var _t697 && Truthy(_t697) ? _t697 : ((V)(0.000001)));
qx_689 = Add(h_681, ((V)(((RR_45 * rx_686) / ToNum(d_688)))));
qz_690 = (RZ_48 + ((RR_45 * rz_687) / ToNum(d_688)));
ex_691 = (ToNum(GetC(b_679, "x", ref _ic696[22])) - ToNum(qx_689));
ey_692 = (ToNum(GetC(b_679, "y", ref _ic696[23])) - RY_47);
ez_693 = (ToNum(GetC(b_679, "z", ref _ic696[24])) - qz_690);
dist_694 = Hypot(ex_691, ey_692, ez_693);
if ((dist_694 < (BR_44 + RT_46))) {
double nx_698 = 0;
double ny_699 = 0;
double nz_700 = 0;
double vn_701 = 0;
nx_698 = (ex_691 / dist_694);
ny_699 = (ey_692 / dist_694);
nz_700 = (ez_693 / dist_694);
vn_701 = (((ToNum(GetC(b_679, "vx", ref _ic696[25])) * nx_698) + (ToNum(GetC(b_679, "vy", ref _ic696[26])) * ny_699)) + (ToNum(GetC(b_679, "vz", ref _ic696[27])) * nz_700));
if ((vn_701 < 0D)) {
OpSetC(b_679, "vx", 1, ((V)(((1.55 * vn_701) * nx_698))), ref _ic696[28]);
OpSetC(b_679, "vy", 1, ((V)(((1.55 * vn_701) * ny_699))), ref _ic696[29]);
OpSetC(b_679, "vz", 1, ((V)(((1.55 * vn_701) * nz_700))), ref _ic696[30]);
OpSetC(b_679, "vx", 2, ((V)(0.92)), ref _ic696[31]);
OpSetC(b_679, "vz", 2, ((V)(0.92)), ref _ic696[32]);
IncM(b_679, "rim", 1D, false);
PushC(GetC(@out_683, "ev", ref _ic696[33]), ref _mc702[34], Arr(t_682, ((V)("rim"))));
}
SetC(b_679, "x", Add(qx_689, ((V)((nx_698 * (BR_44 + RT_46))))), ref _ic696[34]);
SetC(b_679, "y", ((V)((RY_47 + (ny_699 * (BR_44 + RT_46))))), ref _ic696[35]);
SetC(b_679, "z", ((V)((qz_690 + (nz_700 * (BR_44 + RT_46))))), ref _ic696[36]);
}
if ((((((GtN(GetC(b_679, "vz", ref _ic696[37]), 0D) && GtN(Add(GetC(b_679, "z", ref _ic696[38]), ((V)(BR_44))), BZ_49)) && LtN(GetC(b_679, "z", ref _ic696[39]), (BZ_49 + 0.08))) && (System.Math.Abs((ToNum(GetC(b_679, "x", ref _ic696[40])) - ToNum(h_681))) < (0.9 + (BR_44 * 0.5)))) && GtN(GetC(b_679, "y", ref _ic696[41]), (2.78 - (BR_44 * 0.5)))) && LtN(GetC(b_679, "y", ref _ic696[42]), (3.85 + (BR_44 * 0.5))))) {
SetC(b_679, "vz", ((V)(((-ToNum(GetC(b_679, "vz", ref _ic696[43]))) * 0.6))), ref _ic696[44]);
OpSetC(b_679, "vx", 2, ((V)(0.9)), ref _ic696[45]);
SetC(b_679, "z", ((V)((BZ_49 - BR_44))), ref _ic696[46]);
IncM(b_679, "board", 1D, false);
PushC(GetC(@out_683, "ev", ref _ic696[47]), ref _mc702[35], Arr(t_682, ((V)("board"))));
}
din_695 = Hypot((ToNum(GetC(b_679, "x", ref _ic696[48])) - ToNum(h_681)), (ToNum(GetC(b_679, "z", ref _ic696[49])) - RZ_48));
if ((((LtN(GetC(b_679, "y", ref _ic696[50]), RY_47) && GtN(GetC(b_679, "y", ref _ic696[51]), (RY_47 - 0.45))) && (ins0_685 < RR_45)) && GeN(py_684, (RY_47 - 0.45)))) {
if ((din_695 > ((RR_45 * 0.78) - (BR_44 * 0.4)))) {
double k_703 = 0;
k_703 = (((RR_45 * 0.78) - (BR_44 * 0.4)) / din_695);
SetC(b_679, "x", Add(h_681, ((V)(((ToNum(GetC(b_679, "x", ref _ic696[52])) - ToNum(h_681)) * k_703)))), ref _ic696[53]);
SetC(b_679, "z", ((V)((RZ_48 + ((ToNum(GetC(b_679, "z", ref _ic696[54])) - RZ_48) * k_703)))), ref _ic696[55]);
}
OpSetC(b_679, "vx", 2, ((V)(0.9)), ref _ic696[56]);
OpSetC(b_679, "vz", 2, ((V)(0.9)), ref _ic696[57]);
OpSetC(b_679, "vy", 2, ((V)(0.97)), ref _ic696[58]);
}
if (((((!(Truthy(GetC(b_679, "scored", ref _ic696[59]))) && GeN(py_684, RY_47)) && LtN(GetC(b_679, "y", ref _ic696[60]), RY_47)) && LtN(GetC(b_679, "vy", ref _ic696[61]), 0D)) && (Hypot((ToNum(GetC(b_679, "x", ref _ic696[62])) - ToNum(h_681)), (ToNum(GetC(b_679, "z", ref _ic696[63])) - RZ_48)) < (RR_45 - 0.02)))) {
SetC(b_679, "scored", ((V)(1D)), ref _ic696[64]);
SetC(@out_683, "scored", ((V)(1D)), ref _ic696[65]);
SetC(@out_683, "swish", ((V)(((!(Truthy(GetC(b_679, "rim", ref _ic696[66]))) && !(Truthy(GetC(b_679, "board", ref _ic696[67])))) ? 1D : 0D))), ref _ic696[68]);
SetC(@out_683, "tScore", t_682, ref _ic696[69]);
PushC(GetC(@out_683, "ev", ref _ic696[70]), ref _mc702[36], Arr(t_682, ((V)("basket"))));
}
if (LtN(GetC(b_679, "y", ref _ic696[71]), BR_44)) {
SetC(b_679, "y", ((V)(BR_44)), ref _ic696[72]);
if ((System.Math.Abs(ToNum(GetC(b_679, "vy", ref _ic696[73]))) > 1.2)) {
IncM(b_679, "bounces", 1D, false);
PushC(GetC(@out_683, "ev", ref _ic696[74]), ref _mc702[37], Arr(t_682, ((V)("ground"))));
if (LtN(GetC(@out_683, "tGround", ref _ic696[75]), 0D)) {
SetC(@out_683, "tGround", t_682, ref _ic696[76]);
}
}
SetC(b_679, "vy", ((V)(((-ToNum(GetC(b_679, "vy", ref _ic696[77]))) * 0.55))), ref _ic696[78]);
OpSetC(b_679, "vx", 2, ((V)(0.8)), ref _ic696[79]);
OpSetC(b_679, "vz", 2, ((V)(0.8)), ref _ic696[80]);
if ((System.Math.Abs(ToNum(GetC(b_679, "vy", ref _ic696[81]))) < 0.6)) {
SetC(b_679, "vy", ((V)(0D)), ref _ic696[82]);
}
}
return default;
}, 5, "stepB", false);
sim_90 = Fn((V _self704, int _argc705, V k_711, V a_712, V tL_713, V _a710, V[] _rest706) => {
MC[] _mc724 = _mc;
IC[] _ic723 = _ic;
V v_714 = default;
double ph_715 = 0;
double ct_716 = 0;
V b_717 = default;
V @out_718 = default;
double n_719 = 0;
if (_self704.IsNullish) _self704 = GlobalV;
v_714 = Call(vOf_68, V.Undef, k_711);
ph_715 = (PH0_66 + ((Sign(ToNum(a_712)) * Pow(System.Math.Abs(ToNum(a_712)), 1.8)) * 0.16));
ct_716 = FdLibm.Cos(TH_55);
b_717 = Lit(ref _sh[104], _ln[104], REL_57.Get(0), REL_57.Get(1), REL_57.Get(2), ((V)(((FdLibm.Sin(ph_715) * ToNum(v_714)) * ct_716))), ((V)(((FdLibm.Cos(ph_715) * ToNum(v_714)) * ct_716))), ((V)((ToNum(v_714) * FdLibm.Sin(TH_55)))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
@out_718 = Lit(ref _sh[105], _ln[105], Arr(), Arr(), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)((-1D))), k_711, a_712, tL_713);
n_719 = Round((LIFE_61 / DT_60));
{
double i_720 = 0;
i_720 = 0D;
while (true) {
if (!((i_720 <= n_719))) break;
double t_722 = 0;
t_722 = (i_720 * DT_60);
PushC(GetC(@out_718, "pos", ref _ic723[86]), ref _mc724[38], Arr(GetC(b_717, "x", ref _ic723[83]), GetC(b_717, "y", ref _ic723[84]), GetC(b_717, "z", ref _ic723[85])));
Call(stepB_89, V.Undef, b_717, ((V)(DT_60)), Call(hxAt_73, V.Undef, Add(tL_713, ((V)((t_722 * 1000D))))), ((V)(t_722)), @out_718);
i_720++;
}
}
return @out_718;
return default;
}, 3, "sim", false);
mkBall_108 = Fn((V _self725, int _argc726, V layer_732, V _a729, V _a730, V _a731, V[] _rest727) => {
V g_733 = default;
V sh_734 = default;
V b_735 = default;
V sm_736 = default;
V hl_737 = default;
V fl_738 = default;
if (_self725.IsNullish) _self725 = GlobalV;
g_733 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, (layer_732 is var _t739 && Truthy(_t739) ? _t739 : slotH_82));
sh_734 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[106], _ln[106], ((V)("#2a2034")), ((V)(0.18))), shG_76);
b_735 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[107], _ln[107], ((V)(10D)), ((V)("url(#ygBall)"))), g_733);
sm_736 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], ((V)("none")), ((V)("#7a3410")), ((V)(1.4)), ((V)("round")), ((V)(0.85))), g_733);
hl_737 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], ((V)("#ffffff")), ((V)(0.35))), g_733);
fl_738 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[110], _ln[110], ((V)("none")), ((V)("#ffd84a")), ((V)(2D)), ((V)(0D))), g_733);
return Lit(ref _sh[111], _ln[111], g_733, sh_734, b_735, sm_736, hl_737, fl_738, HOLD_56.Get(0), HOLD_56.Get(1), HOLD_56.Get(2), ((V)(0D)), tNow_103, ((V)(0D)));
return default;
}, 1, "mkBall", false);
drawBall_109 = Fn((V _self740, int _argc741, V o_747, V t_748, V _a745, V _a746, V[] _rest742) => {
MC[] _mc757 = _mc;
IC[] _ic756 = _ic;
Tup s_749 = default;
double r_750 = 0;
V sp_751 = default;
double c_752 = 0;
double sn_753 = 0;
Tup g0_754 = default;
V hgt_755 = default;
if (_self740.IsNullish) _self740 = GlobalV;
s_749 = CallT(P_42, V.Undef, GetC(o_747, "x", ref _ic756[87]), GetC(o_747, "y", ref _ic756[88]), GetC(o_747, "z", ref _ic756[89]));
r_750 = ((BR_44 * ToNum(s_749.Get(2))) * ToNum((GetC(o_747, "pop", ref _ic756[91]).IsNullish ? ((V)(1D)) : GetC(o_747, "pop", ref _ic756[90]))));
InvokeC(GetC(o_747, "b", ref _ic756[92]), "setAttribute", ref _mc757[39], ((V)("cx")), Call(r2_20, V.Undef, s_749.Get(0)));
InvokeC(GetC(o_747, "b", ref _ic756[93]), "setAttribute", ref _mc757[40], ((V)("cy")), Call(r2_20, V.Undef, s_749.Get(1)));
InvokeC(GetC(o_747, "b", ref _ic756[94]), "setAttribute", ref _mc757[41], ((V)("r")), Call(r2_20, V.Undef, ((V)(r_750))));
sp_751 = GetC(o_747, "spin", ref _ic756[95]);
c_752 = FdLibm.Cos(ToNum(sp_751));
sn_753 = FdLibm.Sin(ToNum(sp_751));
InvokeC(GetC(o_747, "sm", ref _ic756[96]), "setAttribute", ref _mc757[42], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(0)) - (r_750 * c_752)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(1)) - (r_750 * sn_753)))))).S("L").V(Call(r2_20, V.Undef, Add(s_749.Get(0), ((V)((r_750 * c_752)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_749.Get(1), ((V)((r_750 * sn_753)))))).S("M").V(Call(r2_20, V.Undef, Add(s_749.Get(0), ((V)((r_750 * sn_753)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(1)) - (r_750 * c_752)))))).S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(0)) - ((r_750 * 0.25) * c_752)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(1)) - ((r_750 * 0.25) * sn_753)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(0)) - (r_750 * sn_753)))))).S(" ").V(Call(r2_20, V.Undef, Add(s_749.Get(1), ((V)((r_750 * c_752)))))).End())));
InvokeC(GetC(o_747, "hl", ref _ic756[97]), "setAttribute", ref _mc757[43], ((V)("cx")), Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(0)) - (r_750 * 0.35))))));
InvokeC(GetC(o_747, "hl", ref _ic756[98]), "setAttribute", ref _mc757[44], ((V)("cy")), Call(r2_20, V.Undef, ((V)((ToNum(s_749.Get(1)) - (r_750 * 0.4))))));
InvokeC(GetC(o_747, "hl", ref _ic756[99]), "setAttribute", ref _mc757[45], ((V)("rx")), Call(r2_20, V.Undef, ((V)((r_750 * 0.4)))));
InvokeC(GetC(o_747, "hl", ref _ic756[100]), "setAttribute", ref _mc757[46], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_750 * 0.25)))));
InvokeC(GetC(o_747, "fl", ref _ic756[101]), "setAttribute", ref _mc757[47], ((V)("cx")), Call(r2_20, V.Undef, s_749.Get(0)));
InvokeC(GetC(o_747, "fl", ref _ic756[102]), "setAttribute", ref _mc757[48], ((V)("cy")), Call(r2_20, V.Undef, s_749.Get(1)));
InvokeC(GetC(o_747, "fl", ref _ic756[103]), "setAttribute", ref _mc757[49], ((V)("r")), Call(r2_20, V.Undef, ((V)((r_750 + 2D)))));
InvokeC(GetC(o_747, "fl", ref _ic756[105]), "setAttribute", ref _mc757[50], ((V)("opacity")), ((V)((Truthy(GetC(o_747, "fire", ref _ic756[104])) ? (0.5 + (0.4 * FdLibm.Sin((ToNum(t_748) / 60D)))) : 0D))));
g0_754 = CallT(P_42, V.Undef, GetC(o_747, "x", ref _ic756[106]), ((V)(0D)), GetC(o_747, "z", ref _ic756[107]));
hgt_755 = Call(cl_18, V.Undef, ((V)((1D - (ToNum(GetC(o_747, "y", ref _ic756[108])) / 4D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(GetC(o_747, "sh", ref _ic756[110]), "setAttribute", ref _mc757[51], ((V)("cx")), Call(r2_20, V.Undef, Add(g0_754.Get(0), ((V)((ToNum(GetC(o_747, "y", ref _ic756[109])) * 3D))))));
InvokeC(GetC(o_747, "sh", ref _ic756[111]), "setAttribute", ref _mc757[52], ((V)("cy")), Call(r2_20, V.Undef, g0_754.Get(1)));
InvokeC(GetC(o_747, "sh", ref _ic756[112]), "setAttribute", ref _mc757[53], ((V)("rx")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_754.Get(2))) * 1.1) * ToNum(hgt_755))))));
InvokeC(GetC(o_747, "sh", ref _ic756[113]), "setAttribute", ref _mc757[54], ((V)("ry")), Call(r2_20, V.Undef, ((V)((((BR_44 * ToNum(g0_754.Get(2))) * 0.3) * ToNum(hgt_755))))));
InvokeC(GetC(o_747, "sh", ref _ic756[114]), "setAttribute", ref _mc757[55], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.2 * ToNum(hgt_755))))));
return default;
}, 2, "drawBall", false);
pullOf_110 = Fn((V _self758, int _argc759, V d_765, V _a762, V _a763, V _a764, V[] _rest760) => {
IC[] _ic767 = _ic;
double len_766 = 0;
if (_self758.IsNullish) _self758 = GlobalV;
len_766 = Hypot(ToNum(GetC(d_765, "x", ref _ic767[115])), ToNum(GetC(d_765, "y", ref _ic767[116])));
if ((LtN(GetC(d_765, "y", ref _ic767[117]), 6D) || (len_766 < 16D))) {
return V.Null;
}
return Lit(ref _sh[112], _ln[112], Call(cl_18, V.Undef, ((V)(((len_766 - 16D) / PULL_59))), ((V)(0D)), ((V)(1D))), Call(cl_18, V.Undef, ((V)((((-ToNum(GetC(d_765, "x", ref _ic767[118]))) / Max(60D, ToNum(GetC(d_765, "y", ref _ic767[119])))) * 0.9))), ((V)((-1.2))), ((V)(1.2))));
return default;
}, 1, "pullOf", false);
drawPath_111 = Fn((V _self768, int _argc769, V S1_775, V _a772, V _a773, V _a774, V[] _rest770) => {
MC[] _mc789 = _mc;
IC[] _ic780 = _ic;
V ok_776 = default;
V col_777 = default;
V end_778 = default;
Tup c_779 = default;
if (_self768.IsNullish) _self768 = GlobalV;
SetC(pathG_81, "innerHTML", ((V)("")), ref _ic780[120]);
SetC(bandG_83, "innerHTML", ((V)("")), ref _ic780[121]);
if ((!(Truthy(S1_775)) || !(Truthy(aim_104)))) {
return default;
}
ok_776 = GetC(S1_775, "scored", ref _ic780[122]);
col_777 = ((V)((Truthy(ok_776) ? "#38d96a" : "#ff4d5e")));
end_778 = (Truthy(ok_776) ? Add(GetC(S1_775, "tScore", ref _ic780[123]), ((V)(0.14))) : ((V)(Min(1.7, ToNum((GtN(GetC(S1_775, "tGround", ref _ic780[125]), 0D) ? GetC(S1_775, "tGround", ref _ic780[124]) : ((V)(1.7)))), ToNum(Add(GetI((InvokeC(GetC(S1_775, "ev", ref _ic780[126]), "find", ref _mc789[56], Fn((V _arrowThis788, int _argc781, V e_787, V _a784, V _a785, V _a786, V[] _rest782) => {
return ((SEqS(GetI(e_787, 1), "rim") || SEqS(GetI(e_787, 1), "board")) ? V.True : V.False);
}, 1, "", true)) is var _t790 && Truthy(_t790) ? _t790 : Arr(((V)(9D)))), 0), ((V)(0.35))))))));
{
double t_791 = 0;
double i_792 = 0;
t_791 = 0.03;
i_792 = 0D;
while (true) {
if (!(Le(((V)(t_791)), end_778))) break;
Tup p_794 = default;
Tup s_795 = default;
V r_796 = default;
p_794 = CallT(posAt_91, V.Undef, S1_775, ((V)(t_791)));
s_795 = CallT(P_42, V.Undef, p_794.Get(0), p_794.Get(1), p_794.Get(2));
r_796 = Call(cl_18, V.Undef, ((V)(((2.9 * ToNum(s_795.Get(2))) / 170D))), ((V)(1.4)), ((V)(3.2)));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[113], _ln[113], Call(r2_20, V.Undef, s_795.Get(0)), Call(r2_20, V.Undef, s_795.Get(1)), Call(r2_20, V.Undef, Add(r_796, ((V)(1.1)))), ((V)("#1e1430")), ((V)(0.32))), pathG_81);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[114], _ln[114], Call(r2_20, V.Undef, s_795.Get(0)), Call(r2_20, V.Undef, s_795.Get(1)), Call(r2_20, V.Undef, r_796), col_777), pathG_81);
t_791 = (t_791 + (1D / 30D));
i_792++;
}
}
c_779 = CallT(P_42, V.Undef, Call(hxAt_73, V.Undef, Add(GetC(S1_775, "tL", ref _ic780[127]), ((V)((ToNum(GetC(S1_775, "tScore", ref _ic780[128])) * 1000D))))), ((V)(RY_47)), ((V)(RZ_48)));
if (Truthy(ok_776)) {
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[115], _ln[115], Call(r2_20, V.Undef, c_779.Get(0)), Call(r2_20, V.Undef, c_779.Get(1)), Call(r2_20, V.Undef, ((V)(((RR_45 * ToNum(c_779.Get(2))) + 4D)))), Call(r2_20, V.Undef, ((V)((((RR_45 * ToNum(c_779.Get(2))) * 0.3) + 3D)))), ((V)("none")), col_777, ((V)(2.4)), ((V)(0.9))), pathG_81);
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(aim_104, "x0", ref _ic780[129]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_104, "y0", ref _ic780[130]))).S("L").V(Call(r2_20, V.Undef, GetC(aim_104, "x", ref _ic780[131]))).S(" ").V(Call(r2_20, V.Undef, GetC(aim_104, "y", ref _ic780[132]))).End())), ((V)("#ffffff")), ((V)(3D)), ((V)("2 6")), ((V)("round")), ((V)(0.8))), bandG_83);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[117], _ln[117], Call(r2_20, V.Undef, GetC(aim_104, "x0", ref _ic780[133])), Call(r2_20, V.Undef, GetC(aim_104, "y0", ref _ic780[134])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.85))), bandG_83);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[118], _ln[118], Call(r2_20, V.Undef, GetC(aim_104, "x", ref _ic780[135])), Call(r2_20, V.Undef, GetC(aim_104, "y", ref _ic780[136])), ((V)(9D)), col_777, ((V)("#ffffff")), ((V)(2.4)), ((V)(0.95))), bandG_83);
return default;
}, 1, "drawPath", false);
release_112 = Fn((V _self797, int _argc798, V k_804, V a_805, V S0_806, V _a803, V[] _rest799) => {
MC[] _mc812 = _mc;
IC[] _ic810 = _ic;
V tL_807 = default;
V S1_808 = default;
if (_self797.IsNullish) _self797 = GlobalV;
if (Truthy(((!(Truthy(held_96)) ? V.True : V.False) is var _t809 && Truthy(_t809) ? _t809 : thr_105))) {
return default;
}
tL_807 = (Truthy(S0_806) ? GetC(S0_806, "tL", ref _ic810[137]) : Add(tNow_103, ((V)(THROW_58))));
S1_808 = (Truthy((S0_806 is var _t811 && !Truthy(_t811) ? _t811 : ((System.Math.Abs((ToNum(GetC(S0_806, "tL", ref _ic810[138])) - ToNum(tL_807))) < 1D) ? V.True : V.False))) ? S0_806 : Call(sim_90, V.Undef, k_804, a_805, tL_807));
thr_105 = Lit(ref _sh[119], _ln[119], tNow_103, tL_807, k_804, a_805, S1_808, Arr(GetC(held_96, "x", ref _ic810[139]), GetC(held_96, "y", ref _ic810[140]), GetC(held_96, "z", ref _ic810[141])));
aim_104 = V.Null;
Call(drawPath_111, V.Undef, V.Null);
InvokeC(SFX_21, "whoosh", ref _mc812[57]);
return default;
}, 3, "release", false);
launch_113 = Fn((V _self813, int _argc814, V _a816, V _a817, V _a818, V _a819, V[] _rest815) => {
MC[] _mc822 = _mc;
IC[] _ic821 = _ic;
V b_820 = default;
if (_self813.IsNullish) _self813 = GlobalV;
b_820 = held_96;
held_96 = V.Null;
SetC(b_820, "S", GetC(thr_105, "S", ref _ic821[142]), ref _ic821[143]);
SetC(b_820, "tl", GetC(thr_105, "tL", ref _ic821[144]), ref _ic821[145]);
SetC(b_820, "fired", ((V)(0D)), ref _ic821[146]);
SetC(b_820, "fire", ((V)(((fire_99 > 0D) ? 1D : 0D))), ref _ic821[147]);
SetC(b_820, "missed", ((V)(0D)), ref _ic821[148]);
PushC(balls_95, ref _mc822[58], b_820);
lastThrow_106 = Lit(ref _sh[120], _ln[120], GetC(thr_105, "tL", ref _ic821[149]), GetC(thr_105, "k", ref _ic821[150]));
thr_105 = V.Null;
nextAt_97 = Add(tNow_103, ((V)(640D)));
return default;
}, 0, "launch", false);
basket_114 = Fn((V _self823, int _argc824, V b_830, V _a827, V _a828, V _a829, V[] _rest825) => {
MC[] _mc835 = _mc;
IC[] _ic834 = _ic;
V sw_831 = default;
double pts_832 = 0;
Tup c_833 = default;
if (_self823.IsNullish) _self823 = GlobalV;
made_102++;
sw_831 = GetC(GetC(b_830, "S", ref _ic834[151]), "swish", ref _ic834[152]);
streak_98++;
if (((streak_98 >= 3D) && !(NumTruthy(fire_99)))) {
fire_99 = 1D;
Invoke(ctx_37, "toast", ((V)("On fire!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffb03a")), (true ? V.True : V.False));
InvokeC(SFX_21, "win", ref _mc835[59]);
}
pts_832 = ((Truthy(sw_831) ? 3D : 2D) * (NumTruthy(fire_99) ? 2D : 1D));
c_833 = CallT(P_42, V.Undef, hx_84, ((V)(RY_47)), ((V)(RZ_48)));
Invoke(ctx_37, "add", ((V)(pts_832)), c_833.Get(0), ((V)((ToNum(c_833.Get(1)) - 30D))), ((V)(JsStrBuf.Begin().S((Truthy(sw_831) ? "Swish! +" : "+")).N(pts_832).End())), ((V)((Truthy(sw_831) ? "#8fe0ff" : "#ffffff"))));
Invoke(ctx_37, "burst", c_833.Get(0), Add(c_833.Get(1), ((V)(8D))), ((V)("confetti")), ((V)(14D)), Lit(ref _sh[121], _ln[121], ((V)(120D)), ((V)(0.9))));
netSw_85 = 1D;
netAt_86 = tNow_103;
cheerT_100 = tNow_103;
InvokeC(SFX_21, "swish", ref _mc835[60]);
Call(GV("setTimeout", ref _ic834[155]), V.Undef, GetC(SFX_21, "score", ref _ic834[154]), ((V)(80D)));
if (Truthy((GetC(ctx_37, "addTime", ref _ic834[156]) is var _t836 && !Truthy(_t836) ? _t836 : GetC(ctx_37, "playing", ref _ic834[157])))) {
InvokeC(ctx_37, "addTime", ref _mc835[61], ((V)(10D)));
InvokeC(ctx_37, "toast", ref _mc835[62], ((V)("+10s")), ((V)((ToNum(W_40) - 64D))), ((V)(78D)), ((V)("#9dffb0")));
}
return default;
}, 1, "basket", false);
missed_115 = Fn((V _self837, int _argc838, V _a840, V _a841, V _a842, V _a843, V[] _rest839) => {
MC[] _mc844 = _mc;
if (_self837.IsNullish) _self837 = GlobalV;
missT_101 = tNow_103;
if (NumTruthy(streak_98)) {
streak_98 = 0D;
if (NumTruthy(fire_99)) {
fire_99 = 0D;
InvokeC(ctx_37, "toast", ref _mc844[63], ((V)("Fire out")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffffff")));
}
}
return default;
}, 0, "missed", false);
schedule_116 = Fn((V _self845, int _argc846, V _a848, V _a849, V _a850, V _a851, V[] _rest847) => {
MC[] _mc862 = _mc;
IC[] _ic863 = _ic;
V busyTo_852 = default;
if (_self845.IsNullish) _self845 = GlobalV;
busyTo_852 = Add(InvokeSpread(GV("Math", ref _ic863[160]), "max", new ArrBuilder().Add(tNow_103).Spread(InvokeC(balls_95, "map", ref _mc862[64], Fn((V _arrowThis860, int _argc853, V b_859, V _a856, V _a857, V _a858, V[] _rest854) => {
IC[] _ic861 = _ic;
return Add(GetC(b_859, "tl", ref _ic861[158]), ((V)(2400D)));
}, 1, "", true))).Add((Truthy(thr_105) ? Add(GetC(thr_105, "tL", ref _ic863[159]), ((V)(2400D))) : ((V)(0D)))).Add((Truthy(aim_104) ? Add(Add(tNow_103, ((V)(THROW_58))), ((V)(2400D))) : ((V)(0D)))).V), ((V)(300D)));
if (((GeN(GetC(ctx_37, "score", ref _ic863[161]), 20D) && SEqN(GetC(M_72, "t1", ref _ic863[162]), double.PositiveInfinity)) && !(Truthy(GetC(api_119, "_still", ref _ic863[163]))))) {
SetC(M_72, "t1", busyTo_852, ref _ic863[164]);
Call(GV("setTimeout", ref _ic863[169]), V.Undef, Fn((V _arrowThis879, int _argc873, V _a875, V _a876, V _a877, V _a878, V[] _rest874) => {
MC[] _mc881 = _mc;
IC[] _ic880 = _ic;
if (Truthy(GetC(ctx_37, "playing", ref _ic880[167]))) {
InvokeC(ctx_37, "toast", ref _mc881[66], ((V)("The hoop moves!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.34))), ((V)("#ffe36e")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(M_72, "t1", ref _ic863[168])) - ToNum(tNow_103))))));
}
if (((GeN(GetC(ctx_37, "score", ref _ic863[170]), 50D) && LtN(GetC(M_72, "t1", ref _ic863[171]), double.PositiveInfinity)) && SEqN(GetC(M_72, "t2", ref _ic863[172]), double.PositiveInfinity))) {
SetC(M_72, "t2", ((V)(Max(ToNum(busyTo_852), ToNum(Add(GetC(M_72, "t1", ref _ic863[173]), ((V)(1500D))))))), ref _ic863[174]);
}
return default;
}, 0, "schedule", false);
poseMe_117 = Fn((V _self882, int _argc883, V t_889, V _a886, V _a887, V _a888, V[] _rest884) => {
MC[] _mc912 = _mc;
IC[] _ic896 = _ic;
V E_890 = default;
double tc_891 = 0;
double tm_892 = 0;
if (_self882.IsNullish) _self882 = GlobalV;
E_890 = Lit(ref _sh[122], _ln[122], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
if (Truthy(thr_105)) {
V u_893 = default;
V k_894 = default;
V w_895 = default;
u_893 = Call(cl_18, V.Undef, ((V)(((ToNum(t_889) - ToNum(GetC(thr_105, "t0", ref _ic896[175]))) / Max(1D, (ToNum(GetC(thr_105, "tL", ref _ic896[176])) - ToNum(GetC(thr_105, "t0", ref _ic896[177]))))))), ((V)(0D)), ((V)(1D)));
k_894 = GetC(thr_105, "k", ref _ic896[178]);
w_895 = Lit(ref _sh[123], _ln[123], ((V)((128D - (34D * ToNum(k_894))))), ((V)((128D - (34D * ToNum(k_894))))), ((V)(((-1.6) * ToNum(k_894)))), ((V)((0.12 * ToNum(k_894)))));
E_890 = Lit(ref _sh[124], _ln[124], Call(lerp_19, V.Undef, GetC(w_895, "armL", ref _ic896[179]), ((V)(172D)), ((V)(H897(ToNum(u_893))))), Call(lerp_19, V.Undef, GetC(w_895, "armR", ref _ic896[180]), ((V)(172D)), ((V)(H897(ToNum(u_893))))), Call(lerp_19, V.Undef, GetC(w_895, "lift", ref _ic896[181]), ((V)(7D)), ((V)(H897(ToNum(u_893))))), Call(lerp_19, V.Undef, GetC(w_895, "sq", ref _ic896[182]), ((V)((-0.1))), ((V)(H897(ToNum(u_893))))), ((V)(((ToNum(GetC(thr_105, "a", ref _ic896[183])) * 6D) * (1D - ToNum(u_893))))), ((V)(0D)));
} else {
if (Truthy((lastThrow_106 is var _t899 && !Truthy(_t899) ? _t899 : (((ToNum(t_889) - ToNum(GetC(lastThrow_106, "tL", ref _ic896[184]))) < 900D) ? V.True : V.False)))) {
double tt_900 = 0;
double up_901 = 0;
tt_900 = (ToNum(t_889) - ToNum(GetC(lastThrow_106, "tL", ref _ic896[185])));
up_901 = ((tt_900 < 360D) ? 1D : (1D - ToNum(Call(SM_62, V.Undef, ((V)(((tt_900 - 360D) / 360D)))))));
SetC(E_890, "armL", SetC(E_890, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(172D)), ((V)(up_901))), ref _ic896[186]), ref _ic896[187]);
SetC(E_890, "lift", ((V)(((tt_900 < 380D) ? ((7D + (FdLibm.Sin((Min(1D, (tt_900 / 380D)) * System.Math.PI)) * 5D)) - (7D * ToNum(Call(SM_62, V.Undef, ((V)((tt_900 / 380D))))))) : 0D))), ref _ic896[188]);
SetC(E_890, "sq", ((V)(((tt_900 < 380D) ? ((-0.1) * (1D - (tt_900 / 380D))) : (0.08 * FdLibm.Sin((ToNum(Call(cl_18, V.Undef, ((V)(((tt_900 - 380D) / 260D))), ((V)(0D)), ((V)(1D)))) * System.Math.PI)))))), ref _ic896[189]);
}
}
if (Truthy((held_96 is var _t902 && !Truthy(_t902) ? _t902 : (!(Truthy(thr_105)) ? V.True : V.False)))) {
V k_903 = default;
V kk_904 = default;
V born_905 = default;
k_903 = (Truthy((aim_104 is var _t906 && !Truthy(_t906) ? _t906 : GetC(aim_104, "p", ref _ic896[192]))) ? GetC(GetC(aim_104, "p", ref _ic896[190]), "k", ref _ic896[191]) : ((V)(0D)));
kk_904 = SetC(held_96, "kk", Call(lerp_19, V.Undef, (GetC(held_96, "kk", ref _ic896[193]) is var _t907 && Truthy(_t907) ? _t907 : ((V)(0D))), k_903, ((V)(0.35))), ref _ic896[194]);
born_905 = Call(cl_18, V.Undef, ((V)(((ToNum(t_889) - ToNum(GetC(held_96, "born", ref _ic896[195]))) / 260D))), ((V)(0D)), ((V)(1D)));
SetC(E_890, "armL", Call(lerp_19, V.Undef, GetC(E_890, "armL", ref _ic896[196]), ((V)((128D - (34D * ToNum(kk_904))))), born_905), ref _ic896[197]);
SetC(E_890, "armR", Call(lerp_19, V.Undef, GetC(E_890, "armR", ref _ic896[198]), ((V)((128D - (34D * ToNum(kk_904))))), born_905), ref _ic896[199]);
OpSetC(E_890, "sq", 0, ((V)((0.12 * ToNum(kk_904)))), ref _ic896[200]);
OpSetC(E_890, "lift", 0, ((V)(((-1.6) * ToNum(kk_904)))), ref _ic896[201]);
OpSetC(E_890, "tilt", 0, ((V)((Truthy((aim_104 is var _t908 && !Truthy(_t908) ? _t908 : GetC(aim_104, "p", ref _ic896[204]))) ? ((ToNum(GetC(GetC(aim_104, "p", ref _ic896[202]), "a", ref _ic896[203])) * 6D) * ToNum(kk_904)) : 0D))), ref _ic896[205]);
}
tc_891 = (ToNum(t_889) - ToNum(cheerT_100));
if ((tc_891 < 700D)) {
double u_909 = 0;
double s_910 = 0;
u_909 = (tc_891 / 700D);
s_910 = FdLibm.Sin((u_909 * System.Math.PI));
OpSetC(E_890, "lift", 0, ((V)((s_910 * 9D))), ref _ic896[206]);
SetC(E_890, "armL", Call(lerp_19, V.Undef, GetC(E_890, "armL", ref _ic896[207]), ((V)((150D + (20D * FdLibm.Sin((tc_891 / 60D)))))), ((V)(s_910))), ref _ic896[208]);
SetC(E_890, "armR", Call(lerp_19, V.Undef, GetC(E_890, "armR", ref _ic896[209]), ((V)((150D - (20D * FdLibm.Sin((tc_891 / 60D)))))), ((V)(s_910))), ref _ic896[210]);
SetC(E_890, "smile", ((V)(s_910)), ref _ic896[211]);
}
tm_892 = (ToNum(t_889) - ToNum(missT_101));
if (((tm_892 < 600D) && (tc_891 > 700D))) {
double s_911 = 0;
s_911 = FdLibm.Sin(((tm_892 / 600D) * System.Math.PI));
OpSetC(E_890, "sq", 0, ((V)((0.05 * s_911))), ref _ic896[212]);
OpSetC(E_890, "armL", 1, ((V)((14D * s_911))), ref _ic896[213]);
OpSetC(E_890, "armR", 1, ((V)((14D * s_911))), ref _ic896[214]);
}
InvokeC(me_92, "pose", ref _mc912[67], E_890);
InvokeC(me_92, "yaw", ref _mc912[68], ((V)((((180D - ((PH0_66 * 57.3) * 0.8)) + (FdLibm.Sin((ToNum(t_889) / 900D)) * 4D)) + (ToNum(GetC(E_890, "tilt", ref _ic896[215])) * 0.6)))));
return default;
}, 1, "poseMe", false);
pawsAt_118 = FnTup((V _self913, int _argc914, V _a916, V _a917, V _a918, V _a919, V[] _rest915) => {
IC[] _ic928 = _ic;
V I_920 = default;
V L_921 = default;
V R_922 = default;
V sz_923 = default;
double sx_924 = 0;
double sy_925 = 0;
V z_926 = default;
Tup p0_927 = default;
if (_self913.IsNullish) _self913 = GlobalV;
I_920 = GetC(me_92, "I", ref _ic928[216]);
L_921 = ((I_920 is var _t929 && !Truthy(_t929) ? _t929 : GetC(I_920, "W", ref _ic928[217])) is var _t930 && !Truthy(_t930) ? _t930 : GetC(GetC(I_920, "W", ref _ic928[218]), "pawL", ref _ic928[219]));
R_922 = ((I_920 is var _t931 && !Truthy(_t931) ? _t931 : GetC(I_920, "W", ref _ic928[220])) is var _t932 && !Truthy(_t932) ? _t932 : GetC(GetC(I_920, "W", ref _ic928[221]), "pawR", ref _ic928[222]));
if (((!(Truthy(L_921)) || !(Truthy(R_922))) || !(IsFiniteV(Add(Add(Add(GetI(L_921, 0), GetI(L_921, 1)), GetI(R_922, 0)), GetI(R_922, 1)))))) {
return Tup.Of(V.Null);
}
sz_923 = GetC(me_92, "size", ref _ic928[223]);
sx_924 = ((ToNum(GetC(me_92, "x", ref _ic928[224])) - (ToNum(sz_923) / 2D)) + ((ToNum(Add(GetI(L_921, 0), GetI(R_922, 0))) / 200D) * ToNum(sz_923)));
sy_925 = ((ToNum(GetC(me_92, "y", ref _ic928[225])) - (ToNum(sz_923) * 0.93)) + ((ToNum(Add(GetI(L_921, 1), GetI(R_922, 1))) / 200D) * ToNum(sz_923)));
z_926 = HOLD_56.Get(2);
p0_927 = CallT(P_42, V.Undef, ((V)(0D)), ((V)(0D)), z_926);
return new Tup(((V)(((sx_924 - ToNum(p0_927.Get(0))) / ToNum(p0_927.Get(2))))), ((V)((((ToNum(p0_927.Get(1)) - sy_925) / ToNum(p0_927.Get(2))) + (BR_44 * 0.3)))), z_926);
return default;
}, 0, "pawsAt", false);
{ V _t933 = ctx_37;
if (_t933.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t933));
{ V _t934 = Get(_t933, "bg");
bg_38 = _t934; }
{ V _t935 = Get(_t933, "fg");
fg_39 = _t935; }
{ V _t936 = Get(_t933, "W");
W_40 = _t936; }
{ V _t937 = Get(_t933, "H");
H_41 = _t937; } }
P_42 = InvokeC(YG_16, "cam", ref _mc938[69], ((V)(2.4)), ((V)(1.9)), ((V)(166D)), ((V)(112D)));
G_43 = 9.8;
BR_44 = 0.12;
RR_45 = 0.23;
RT_46 = 0.018;
RY_47 = 3.05;
RZ_48 = 5D;
BZ_49 = 5.38;
PZ_50 = 5.72;
GZ_51 = 7.6;
DW_52 = 1.8;
FZ_53 = 0.95;
PX_54 = 0D;
TH_55 = ((62D * System.Math.PI) / 180D);
HOLD_56 = new Tup(((V)(PX_54)), ((V)(1D)), ((V)((0.36 + FZ_53))));
REL_57 = new Tup(((V)(PX_54)), ((V)(1.34)), ((V)((0.44 + FZ_53))));
THROW_58 = 120D;
PULL_59 = 95D;
DT_60 = (1D / 240D);
LIFE_61 = 3.2;
SM_62 = GetC(YG_16, "SM", ref _ic939[226]);
eo_63 = Fn((V _arrowThis946, int _argc940, V u_898, V _a943, V _a944, V _a945, V[] _rest941) => {
return ((V)((1D - ((1D - ToNum(u_898)) * (1D - ToNum(u_898))))));
}, 1, "", true);
ei_64 = Fn((V _arrowThis954, int _argc947, V u_953, V _a950, V _a951, V _a952, V[] _rest948) => {
return ((V)((ToNum(u_953) * ToNum(u_953))));
}, 1, "", true);
L0_65 = Hypot((0D - ToNum(REL_57.Get(0))), ((RZ_48 + 0.03) - ToNum(REL_57.Get(2))));
PH0_66 = FdLibm.Atan2((0D - ToNum(REL_57.Get(0))), ((RZ_48 + 0.03) - ToNum(REL_57.Get(2))));
vMid_67 = Call(Fn((V _arrowThis961, int _argc955, V _a957, V _a958, V _a959, V _a960, V[] _rest956) => {
double dz_962 = 0;
double dy_963 = 0;
double ct_964 = 0;
dz_962 = L0_65;
dy_963 = (RY_47 - ToNum(REL_57.Get(1)));
ct_964 = FdLibm.Cos(TH_55);
return ((V)(System.Math.Sqrt((((G_43 * dz_962) * dz_962) / (((2D * ct_964) * ct_964) * ((dz_962 * FdLibm.Tan(TH_55)) - dy_963))))));
return default;
}, 0, "", true), V.Undef);
vOf_68 = Fn((V _arrowThis972, int _argc965, V k_971, V _a968, V _a969, V _a970, V[] _rest966) => {
return ((V)((ToNum(vMid_67) * (0.94 + (0.12 * ToNum(k_971))))));
}, 1, "", true);
AMP_69 = 0.75;
W1_70 = 0.9;
W2_71 = 1.35;
M_72 = Lit(ref _sh[125], _ln[125], ((V)(double.PositiveInfinity)), ((V)(double.PositiveInfinity)));
hxAt_73 = Fn((V _arrowThis980, int _argc973, V t_979, V _a976, V _a977, V _a978, V[] _rest974) => {
IC[] _ic983 = _ic;
double a_981 = 0;
double ph_982 = 0;
if (Truthy((GetC(api_119, "_still", ref _ic983[227]) is var _t984 && Truthy(_t984) ? _t984 : (Le(t_979, GetC(M_72, "t1", ref _ic983[228])) ? V.True : V.False)))) {
return ((V)(0D));
}
a_981 = (AMP_69 * Min(1D, ((ToNum(t_979) - ToNum(GetC(M_72, "t1", ref _ic983[229]))) / 1500D)));
ph_982 = (Le(t_979, GetC(M_72, "t2", ref _ic983[234])) ? (((ToNum(t_979) - ToNum(GetC(M_72, "t1", ref _ic983[230]))) / 1000D) * W1_70) : ((((ToNum(GetC(M_72, "t2", ref _ic983[231])) - ToNum(GetC(M_72, "t1", ref _ic983[232]))) / 1000D) * W1_70) + (((ToNum(t_979) - ToNum(GetC(M_72, "t2", ref _ic983[233]))) / 1000D) * W2_71)));
return ((V)((FdLibm.Sin(ph_982) * a_981)));
return default;
}, 1, "", true);
court_74 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[126], _ln[126], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_40).S(" ").V(H_41).End())), ((V)("yg-layer")), ((V)("none"))));
InvokeC(GetC(bg_38, "parentNode", ref _ic939[235]), "insertBefore", ref _mc938[70], court_74, bg_38);
Call(drawCourt_75, V.Undef, court_74);
shG_76 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
hoopG_77 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
backG_78 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_77);
slotB_79 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_77);
frontG_80 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopG_77);
pathG_81 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
slotH_82 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
bandG_83 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_39);
{
V d_985 = default;
d_985 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_38);
SetC(d_985, "innerHTML", ((V)(string.Concat("<linearGradient id=\"hcPole\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#2c2c36\"/><stop offset=\"0.45\" stop-color=\"#6a6a7a\"/><stop offset=\"1\" stop-color=\"#2c2c36\"/></linearGradient>", "<linearGradient id=\"hcPad\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#1f4fa8\"/><stop offset=\"0.45\" stop-color=\"#3f7fe0\"/><stop offset=\"1\" stop-color=\"#1f4fa8\"/></linearGradient>", "<linearGradient id=\"hcBoard\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.92\"/><stop offset=\"1\" stop-color=\"#d9ecf8\" stop-opacity=\"0.92\"/></linearGradient>"))), ref _ic939[236]);
}
hx_84 = ((V)(0D));
netSw_85 = 0D;
netAt_86 = ((V)((-9D)));
lastHx_87 = V.Null;
posAt_91 = FnTup((V _arrowThis994, int _argc986, V S1_992, V t_993, V _a990, V _a991, V[] _rest987) => {
IC[] _ic1000 = _ic;
V f_995 = default;
double i_996 = 0;
double u_997 = 0;
V A_998 = default;
V B_999 = default;
f_995 = Call(cl_18, V.Undef, ((V)((ToNum(t_993) / DT_60))), ((V)(0D)), ((V)((ToNum(GetLen(GetC(S1_992, "pos", ref _ic1000[237]))) - 1.001))));
i_996 = System.Math.Floor(ToNum(f_995));
u_997 = (ToNum(f_995) - i_996);
A_998 = GetIdx(GetC(S1_992, "pos", ref _ic1000[238]), i_996);
B_999 = GetIdx(GetC(S1_992, "pos", ref _ic1000[239]), (i_996 + 1D));
return new Tup(Call(lerp_19, V.Undef, GetI(A_998, 0), GetI(B_999, 0), ((V)(u_997))), Call(lerp_19, V.Undef, GetI(A_998, 1), GetI(B_999, 1), ((V)(u_997))), Call(lerp_19, V.Undef, GetI(A_998, 2), GetI(B_999, 2), ((V)(u_997))));
return default;
}, 2, "", true);
me_92 = InvokeC(ctx_37, "creature", ref _mc938[71], GetC(ctx_37, "playerKey", ref _ic939[240]), Lit(ref _sh[127], _ln[127], ((V)(180D))));
f0_93 = CallT(P_42, V.Undef, ((V)(PX_54)), ((V)(0D)), ((V)((0.25 + FZ_53))));
InvokeC(me_92, "set", ref _mc938[72], f0_93.Get(0), f0_93.Get(1), ((V)((1.12 * ToNum(f0_93.Get(2))))));
meSh_94 = Invoke(YG_16, "shadow", shG_76, Add(f0_93.Get(0), ((V)(((10D * ToNum(f0_93.Get(2))) / 101.4)))), ((V)((ToNum(f0_93.Get(1)) - 2D))), ((V)(((46D * ToNum(f0_93.Get(2))) / 101.4))), ((V)(0.2)));
balls_95 = Arr();
held_96 = V.Null;
nextAt_97 = ((V)(0D));
streak_98 = 0D;
fire_99 = 0D;
cheerT_100 = ((V)((-9D)));
missT_101 = ((V)((-9D)));
made_102 = 0D;
tNow_103 = ((V)(0D));
aim_104 = V.Null;
thr_105 = V.Null;
lastThrow_106 = V.Null;
clangAt_107 = ((V)(0D));
api_119 = NewObj(16).Put("start", Fn((V _self1001, int _argc1002, V _a1004, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
MC[] _mc1018 = _mc;
IC[] _ic1019 = _ic;
if (_self1001.IsNullish) _self1001 = GlobalV;
if (!(Truthy(held_96))) {
held_96 = Call(mkBall_108, V.Undef);
}
InvokeC(balls_95, "forEach", ref _mc1018[75], Fn((V _arrowThis1015, int _argc1008, V b_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
MC[] _mc1017 = _mc;
IC[] _ic1016 = _ic;
InvokeC(GetC(b_1014, "g", ref _ic1016[241]), "remove", ref _mc1017[73]);
InvokeC(GetC(b_1014, "sh", ref _ic1016[242]), "remove", ref _mc1017[74]);
return default;
}, 1, "", true));
balls_95 = Arr();
streak_98 = 0D;
fire_99 = 0D;
made_102 = 0D;
SetC(M_72, "t1", SetC(M_72, "t2", ((V)(double.PositiveInfinity)), ref _ic1019[243]), ref _ic1019[244]);
hx_84 = ((V)(0D));
lastHx_87 = V.Null;
aim_104 = V.Null;
thr_105 = V.Null;
Call(drawPath_111, V.Undef, V.Null);
return default;
}, 0, "start", false)).Put("down", Fn((V _self1020, int _argc1021, V p_1027, V _a1024, V _a1025, V _a1026, V[] _rest1022) => {
IC[] _ic1028 = _ic;
if (_self1020.IsNullish) _self1020 = GlobalV;
aim_104 = Lit(ref _sh[128], _ln[128], GetC(p_1027, "x", ref _ic1028[245]), GetC(p_1027, "y", ref _ic1028[246]), GetC(p_1027, "x", ref _ic1028[247]), GetC(p_1027, "y", ref _ic1028[248]), V.Null, V.Null);
return default;
}, 1, "down", false)).Put("move", Fn((V _self1029, int _argc1030, V p_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
IC[] _ic1037 = _ic;
if (_self1029.IsNullish) _self1029 = GlobalV;
if (!(Truthy(aim_104))) {
return default;
}
SetC(aim_104, "x", GetC(p_1036, "x", ref _ic1037[249]), ref _ic1037[250]);
SetC(aim_104, "y", GetC(p_1036, "y", ref _ic1037[251]), ref _ic1037[252]);
return default;
}, 1, "move", false)).Put("up", Fn((V _self1038, int _argc1039, V p_1045, V _a1042, V _a1043, V _a1044, V[] _rest1040) => {
IC[] _ic1048 = _ic;
V pp_1046 = default;
V S0_1047 = default;
if (_self1038.IsNullish) _self1038 = GlobalV;
if (!(Truthy(aim_104))) {
return default;
}
if (Truthy(p_1045)) {
SetC(aim_104, "x", GetC(p_1045, "x", ref _ic1048[253]), ref _ic1048[254]);
SetC(aim_104, "y", GetC(p_1045, "y", ref _ic1048[255]), ref _ic1048[256]);
}
if (Truthy(((!(Truthy(held_96)) ? V.True : V.False) is var _t1049 && Truthy(_t1049) ? _t1049 : thr_105))) {
aim_104 = V.Null;
Call(drawPath_111, V.Undef, V.Null);
return default;
}
pp_1046 = Call(pullOf_110, V.Undef, Lit(ref _sh[129], _ln[129], ((V)((ToNum(GetC(aim_104, "x", ref _ic1048[257])) - ToNum(GetC(aim_104, "x0", ref _ic1048[258]))))), ((V)((ToNum(GetC(aim_104, "y", ref _ic1048[259])) - ToNum(GetC(aim_104, "y0", ref _ic1048[260])))))));
S0_1047 = GetC(aim_104, "S", ref _ic1048[261]);
if (!(Truthy(pp_1046))) {
aim_104 = V.Null;
Call(drawPath_111, V.Undef, V.Null);
return default;
}
Call(release_112, V.Undef, GetC(pp_1046, "k", ref _ic1048[262]), GetC(pp_1046, "a", ref _ic1048[263]), S0_1047);
return default;
}, 1, "up", false)).Put("key", Fn((V _self1050, int _argc1051, V k_1057, V dn_1058, V _a1055, V _a1056, V[] _rest1052) => {
if (_self1050.IsNullish) _self1050 = GlobalV;
if (Truthy((dn_1058 is var _t1059 && !Truthy(_t1059) ? _t1059 : ((SEqS(k_1057, " ") || SEqS(k_1057, "ArrowUp")) ? V.True : V.False)))) {
if (Truthy((held_96 is var _t1060 && !Truthy(_t1060) ? _t1060 : (!(Truthy(thr_105)) ? V.True : V.False)))) {
Call(release_112, V.Undef, ((V)(0.5)), ((V)(0D)));
}
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_aim", Fn((V _arrowThis1069, int _argc1061, V k_1067, V a_1068, V _a1065, V _a1066, V[] _rest1062) => {
aim_104 = Lit(ref _sh[131], _ln[131], ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.45))), ((V)(((ToNum(W_40) / 2D) - (ToNum(a_1068) * 60D)))), ((V)((((ToNum(H_41) * 0.45) + 16D) + (ToNum(k_1067) * PULL_59)))), Lit(ref _sh[130], _ln[130], k_1067, a_1068), V.Null);
return default;
}, 2, "_aim", true)).Put("_shoot", Fn((V _arrowThis1078, int _argc1070, V k_1076, V a_1077, V _a1074, V _a1075, V[] _rest1071) => {
if (Truthy((held_96 is var _t1079 && !Truthy(_t1079) ? _t1079 : (!(Truthy(thr_105)) ? V.True : V.False)))) {
Call(release_112, V.Undef, k_1076, (a_1077.IsNullish ? ((V)(0D)) : a_1077));
}
return default;
}, 2, "_shoot", true)).Put("_sim", Fn((V _arrowThis1089, int _argc1080, V k_1086, V a_1087, V tL_1088, V _a1085, V[] _rest1081) => {
IC[] _ic1091 = _ic;
V S1_1090 = default;
S1_1090 = Call(sim_90, V.Undef, k_1086, a_1087, (tL_1088.IsNullish ? tNow_103 : tL_1088));
return Lit(ref _sh[132], _ln[132], GetC(S1_1090, "scored", ref _ic1091[264]), GetC(S1_1090, "swish", ref _ic1091[265]));
return default;
}, 3, "_sim", true)).Put("_balls", Fn((V _arrowThis1098, int _argc1092, V _a1094, V _a1095, V _a1096, V _a1097, V[] _rest1093) => {
MC[] _mc1108 = _mc;
return InvokeC(balls_95, "map", ref _mc1108[76], FnTup((V _arrowThis1106, int _argc1099, V b_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
IC[] _ic1107 = _ic;
return new Tup(GetC(GetC(b_1105, "S", ref _ic1107[266]), "scored", ref _ic1107[267]), GetC(b_1105, "fired", ref _ic1107[268]));
}, 1, "", true));
}, 0, "_balls", true)).Put("_M", M_72).Put("_still", (false ? V.True : V.False)).Put("_ready", Fn((V _arrowThis1115, int _argc1109, V _a1111, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
return (((!(!(Truthy(held_96))) && !(Truthy(thr_105))) && !(Truthy(aim_104))) ? V.True : V.False);
}, 0, "_ready", true)).Put("timeUp", Fn((V _self1116, int _argc1117, V _a1119, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
MC[] _mc1123 = _mc;
if (_self1116.IsNullish) _self1116 = GlobalV;
aim_104 = V.Null;
Call(drawPath_111, V.Undef, V.Null);
InvokeC(ctx_37, "finish", ref _mc1123[77], Lit(ref _sh[133], _ln[133], ((V)(JsStrBuf.Begin().N(made_102).S(" basket").S(((made_102 == 1D) ? "" : "s")).End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1124, int _argc1125, V st_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
if (_self1124.IsNullish) _self1124 = GlobalV;
if (GeN(st_1131, 2D)) {
cheerT_100 = tNow_103;
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1132, int _argc1133, V _a1135, V _a1136, V _a1137, V _a1138, V[] _rest1134) => {
MC[] _mc1139 = _mc;
if (_self1132.IsNullish) _self1132 = GlobalV;
InvokeC(court_74, "remove", ref _mc1139[78]);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self1140, int _argc1141, V dt_1147, V t_1148, V _a1145, V _a1146, V[] _rest1142) => {
MC[] _mc1169 = _mc;
IC[] _ic1149 = _ic;
if (_self1140.IsNullish) _self1140 = GlobalV;
tNow_103 = t_1148;
hx_84 = Call(hxAt_73, V.Undef, t_1148);
Call(schedule_116, V.Undef);
if (Truthy(((((!(Truthy(held_96)) && !(Truthy(thr_105))) && Gt(t_1148, nextAt_97)) ? V.True : V.False) is var _t1150 && !Truthy(_t1150) ? _t1150 : GetC(ctx_37, "playing", ref _ic1149[269])))) {
held_96 = Call(mkBall_108, V.Undef);
SetC(held_96, "pop", ((V)(0D)), ref _ic1149[270]);
}
if (Truthy((held_96 is var _t1151 && !Truthy(_t1151) ? _t1151 : (!GetC(held_96, "pop", ref _ic1149[271]).IsNullish ? V.True : V.False)))) {
SetC(held_96, "pop", ((V)(Min(1D, ((ToNum(t_1148) - ToNum(GetC(held_96, "born", ref _ic1149[272]))) / 220D)))), ref _ic1149[273]);
if (GeN(GetC(held_96, "pop", ref _ic1149[274]), 1D)) {
SetC(held_96, "pop", V.Null, ref _ic1149[275]);
}
}
if (Truthy(((aim_104 is var _t1152 && !Truthy(_t1152) ? _t1152 : held_96) is var _t1153 && !Truthy(_t1153) ? _t1153 : (!(Truthy(thr_105)) ? V.True : V.False)))) {
V pp_1154 = default;
pp_1154 = Call(pullOf_110, V.Undef, Lit(ref _sh[134], _ln[134], ((V)((ToNum(GetC(aim_104, "x", ref _ic1149[276])) - ToNum(GetC(aim_104, "x0", ref _ic1149[277]))))), ((V)((ToNum(GetC(aim_104, "y", ref _ic1149[278])) - ToNum(GetC(aim_104, "y0", ref _ic1149[279])))))));
SetC(aim_104, "p", pp_1154, ref _ic1149[280]);
if (Truthy(pp_1154)) {
SetC(aim_104, "S", Call(sim_90, V.Undef, GetC(pp_1154, "k", ref _ic1149[281]), GetC(pp_1154, "a", ref _ic1149[282]), Add(t_1148, ((V)(THROW_58)))), ref _ic1149[283]);
Call(drawPath_111, V.Undef, GetC(aim_104, "S", ref _ic1149[284]));
} else {
SetC(aim_104, "S", V.Null, ref _ic1149[285]);
SetC(pathG_81, "innerHTML", ((V)("")), ref _ic1149[286]);
SetC(bandG_83, "innerHTML", ((V)("")), ref _ic1149[287]);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[135], _ln[135], Call(r2_20, V.Undef, GetC(aim_104, "x0", ref _ic1149[288])), Call(r2_20, V.Undef, GetC(aim_104, "y0", ref _ic1149[289])), ((V)(6D)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0.6))), bandG_83);
}
}
if (Truthy((thr_105 is var _t1155 && !Truthy(_t1155) ? _t1155 : (Ge(t_1148, GetC(thr_105, "tL", ref _ic1149[290])) ? V.True : V.False)))) {
Call(launch_113, V.Undef);
}
if (Truthy(held_96)) {
if (Truthy(thr_105)) {
V u_1156 = default;
double e_1157 = 0;
u_1156 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1148) - ToNum(GetC(thr_105, "t0", ref _ic1149[291]))) / Max(1D, (ToNum(GetC(thr_105, "tL", ref _ic1149[292])) - ToNum(GetC(thr_105, "t0", ref _ic1149[293]))))))), ((V)(0D)), ((V)(1D)));
e_1157 = H1158(ToNum(u_1156));
SetC(held_96, "x", Call(lerp_19, V.Undef, GetI(GetC(thr_105, "from", ref _ic1149[294]), 0), REL_57.Get(0), ((V)(e_1157))), ref _ic1149[295]);
SetC(held_96, "y", Call(lerp_19, V.Undef, GetI(GetC(thr_105, "from", ref _ic1149[296]), 1), REL_57.Get(1), ((V)(e_1157))), ref _ic1149[297]);
SetC(held_96, "z", Call(lerp_19, V.Undef, GetI(GetC(thr_105, "from", ref _ic1149[298]), 2), REL_57.Get(2), ((V)(e_1157))), ref _ic1149[299]);
} else {
V kk_1159 = default;
V pw_1160 = default;
kk_1159 = (GetC(held_96, "kk", ref _ic1149[300]) is var _t1161 && Truthy(_t1161) ? _t1161 : ((V)(0D)));
pw_1160 = Call(pawsAt_118, V.Undef);
if (Truthy(pw_1160)) {
SetC(held_96, "x", GetI(pw_1160, 0), ref _ic1149[301]);
SetC(held_96, "y", GetI(pw_1160, 1), ref _ic1149[302]);
SetC(held_96, "z", GetI(pw_1160, 2), ref _ic1149[303]);
} else {
SetC(held_96, "x", HOLD_56.Get(0), ref _ic1149[304]);
SetC(held_96, "y", ((V)(((ToNum(HOLD_56.Get(1)) - (0.22 * ToNum(kk_1159))) + ((FdLibm.Sin((ToNum(t_1148) / 400D)) * 0.012) * (1D - ToNum(kk_1159)))))), ref _ic1149[305]);
SetC(held_96, "z", ((V)((ToNum(HOLD_56.Get(2)) - (0.05 * ToNum(kk_1159))))), ref _ic1149[306]);
}
SetC(held_96, "fire", ((V)(((fire_99 > 0D) ? 1D : 0D))), ref _ic1149[307]);
}
}
{
foreach (V _k1162 in new JsIter(balls_95)) {
V b_1163 = default;
b_1163 = _k1162;
double tt_1164 = 0;
Tup p_1165 = default;
V behind_1166 = default;
V lay_1167 = default;
tt_1164 = ((ToNum(t_1148) - ToNum(GetC(b_1163, "tl", ref _ic1149[308]))) / 1000D);
p_1165 = CallT(posAt_91, V.Undef, GetC(b_1163, "S", ref _ic1149[309]), ((V)(tt_1164)));
SetC(b_1163, "x", p_1165.Get(0), ref _ic1149[310]);
SetC(b_1163, "y", p_1165.Get(1), ref _ic1149[311]);
SetC(b_1163, "z", p_1165.Get(2), ref _ic1149[312]);
SetC(b_1163, "spin", ((V)((tt_1164 * 9D))), ref _ic1149[313]);
while ((Lt(GetC(b_1163, "fired", ref _ic1149[314]), GetLen(GetC(GetC(b_1163, "S", ref _ic1149[315]), "ev", ref _ic1149[316]))) && LeN(GetI(GetK(GetC(GetC(b_1163, "S", ref _ic1149[317]), "ev", ref _ic1149[318]), GetC(b_1163, "fired", ref _ic1149[319])), 0), tt_1164))) {
V e_1168 = default;
e_1168 = GetI(GetIdx(GetC(GetC(b_1163, "S", ref _ic1149[320]), "ev", ref _ic1149[321]), IncM(b_1163, "fired", 1D, false)), 1);
if (SEqS(e_1168, "rim")) {
if (((ToNum(t_1148) - ToNum(clangAt_107)) > 120D)) {
InvokeC(SFX_21, "clang", ref _mc1169[79]);
clangAt_107 = t_1148;
}
} else {
if ((SEqS(e_1168, "board") || SEqS(e_1168, "ground"))) {
InvokeC(SFX_21, "thud", ref _mc1169[80]);
} else {
if (SEqS(e_1168, "basket")) {
Call(basket_114, V.Undef, b_1163);
}
}
}
}
if (((!(Truthy(GetC(GetC(b_1163, "S", ref _ic1149[322]), "scored", ref _ic1149[323]))) && !(Truthy(GetC(b_1163, "missed", ref _ic1149[324])))) && ((tt_1164 >= 2.2) || (GeN(GetC(GetC(b_1163, "S", ref _ic1149[325]), "tGround", ref _ic1149[326]), 0D) && Ge(((V)(tt_1164)), GetC(GetC(b_1163, "S", ref _ic1149[327]), "tGround", ref _ic1149[328])))))) {
SetC(b_1163, "missed", ((V)(1D)), ref _ic1149[329]);
Call(missed_115, V.Undef);
}
behind_1166 = ((GtN(GetC(b_1163, "z", ref _ic1149[330]), (RZ_48 - 0.3)) && LtN(GetC(b_1163, "y", ref _ic1149[331]), (RY_47 + 0.9))) ? V.True : V.False);
lay_1167 = (Truthy(behind_1166) ? slotB_79 : slotH_82);
if (!SEq(GetC(GetC(b_1163, "g", ref _ic1149[332]), "parentNode", ref _ic1149[333]), lay_1167)) {
InvokeC(lay_1167, "appendChild", ref _mc1169[81], GetC(b_1163, "g", ref _ic1149[334]));
}
if (Truthy(((GetC(b_1163, "fire", ref _ic1149[335]) is var _t1170 && !Truthy(_t1170) ? _t1170 : (LtN(InvokeC(GV("Math", ref _ic1149[336]), "random", ref _mc1169[82]), 0.5) ? V.True : V.False)) is var _t1171 && !Truthy(_t1171) ? _t1171 : ((tt_1164 < 1.2) ? V.True : V.False)))) {
Tup s_1172 = default;
s_1172 = CallT(P_42, V.Undef, GetC(b_1163, "x", ref _ic1149[337]), GetC(b_1163, "y", ref _ic1149[338]), GetC(b_1163, "z", ref _ic1149[339]));
Invoke(ctx_37, "burst", s_1172.Get(0), s_1172.Get(1), ((V)("spark")), ((V)(1D)), Lit(ref _sh[136], _ln[136], ((V)(30D)), ((V)(0.4)), ((V)((-40D))), ((V)("#ffb03a"))));
}
}
}
balls_95 = InvokeC(balls_95, "filter", ref _mc1169[85], Fn((V _arrowThis1180, int _argc1173, V b_1179, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
MC[] _mc1182 = _mc;
IC[] _ic1181 = _ic;
if ((((ToNum(t_1148) - ToNum(GetC(b_1179, "tl", ref _ic1181[340]))) / 1000D) > LIFE_61)) {
InvokeC(GetC(b_1179, "g", ref _ic1181[341]), "remove", ref _mc1182[83]);
InvokeC(GetC(b_1179, "sh", ref _ic1181[342]), "remove", ref _mc1182[84]);
return (false ? V.True : V.False);
}
return (true ? V.True : V.False);
return default;
}, 1, "", true));
Call(poseMe_117, V.Undef, t_1148);
Call(drawHoop_88, V.Undef, t_1148);
{
foreach (V _k1183 in new JsIter(new ArrBuilder().Add(held_96).Spread(balls_95).V)) {
V b_1184 = default;
b_1184 = _k1183;
if (Truthy(b_1184)) {
Call(drawBall_109, V.Undef, b_1184, t_1148);
}
}
}
return default;
}, 2, "update", false)).V;
Call(drawHoop_88, V.Undef, ((V)(0D)));
held_96 = Call(mkBall_108, V.Undef);
return api_119;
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
