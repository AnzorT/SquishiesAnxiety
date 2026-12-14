// yg-tramp.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_tramp_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(77);
_mc = NewMC(66);
_sh = new Shape[37];
_ln = new string[][] {
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "pad", "padD", "mat", "leg" },
new string[] { "pad", "padD", "mat", "leg" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "stroke", "stroke-width", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "r", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "g", "x", "y", "gold", "taken" },
new string[] { "t0", "d" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill", "opacity" },
new string[] { "opacity" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "transform" },
new string[] { "hz", "flowers", "sky" },
new string[] { "g", "x", "y", "k", "v" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "g", "y", "x", "v" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "fill", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke-width", "stroke-linecap" },
new string[] { "yaw" },
new string[] { "cy", "vy", "contact", "ttm", "maxH", "twirls", "lastJ" },
new string[] { "sub" },
new string[] { "v", "life", "g" },
new string[] { "t0", "d" },
new string[] { "sq", "armL", "armR", "close" },
new string[] { "armL", "armR", "sq", "smile", "hap", "open", "footL", "footR" },
new string[] { "d", "stroke", "stroke-width", "opacity" },
new string[] { "x", "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "d", "stroke", "stroke-width", "stroke-dasharray", "opacity" },
new string[] { "x", "y", "font-family", "font-weight", "font-size", "fill" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc336 = _mc;
IC[] _ic23 = _ic;
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V r2_20 = default;
V SFX_21 = default;
V ICON_22 = default;
YG_16 = GetC(GV("window", ref _ic23[0]), "YardGames", ref _ic23[1]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic23[2]))))) {
return Call(GV("setTimeout", ref _ic23[3]), V.Undef, go_8, ((V)(30D)));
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
ICON_22 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"66\" width=\"120\" height=\"18\" fill=\"#9fdc6e\"/>", "<path d=\"M30 58L36 74M60 60V76M90 58L84 74\" stroke=\"#2c2f38\" stroke-width=\"3\" stroke-linecap=\"round\"/><ellipse cx=\"60\" cy=\"56\" rx=\"38\" ry=\"8\" fill=\"#9aa3b2\"/><ellipse cx=\"60\" cy=\"55\" rx=\"31\" ry=\"5.5\" fill=\"#2f3340\"/><path d=\"M29 55Q60 64 91 55\" fill=\"none\" stroke=\"#454a59\" stroke-width=\"2\"/>", "<path d=\"M55 12L57.4 18.6L64 21L57.4 23.4L55 30L52.6 23.4L46 21L52.6 18.6Z\" fill=\"#ffd84a\"/><path d=\"M76 26L77.4 29.6L81 31L77.4 32.4L76 36L74.6 32.4L71 31L74.6 29.6Z\" fill=\"#ff8fc8\"/><path d=\"M40 34Q60 26 60 44\" stroke=\"#fff\" stroke-width=\"2\" stroke-dasharray=\"2 4\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _mc336[65], NewObj(13).Put("id", ((V)("tramp"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Up"))).Put("item", ((V)("Trampolines"))).Put("color", ((V)("#7d8cff"))).Put("icon", ICON_22).Put("dur", ((V)(40D))).Put("stars", Arr(((V)(200D)), ((V)(450D)), ((V)(800D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Tap as you land = higher \u00b7 tap in the air = twirl"))).Put("how", Arr(((V)("Tap just as your creature lands on the mat to bounce higher.")), ((V)("No tap and the bounces get smaller.")), ((V)("Tap in the air to twirl for points; finish it before you land!")))).Put("options", Arr(Lit(ref _sh[0], _ln[0], ((V)("sport")), ((V)("Sport Trampoline"))), Lit(ref _sh[1], _ln[1], ((V)("old")), ((V)("Old Trampoline"))))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc172 = _mc;
IC[] _ic171 = _ic;
V bg_38 = default;
V fg_39 = default;
V W_40 = default;
V H_41 = default;
double K_42 = 0;
double BASE_43 = 0;
double MY_44 = 0;
double G_45 = 0;
V PX_46 = default;
V sky_47 = default;
V skyG_48 = default;
V space_49 = default;
V world_50 = default;
V ground_51 = default;
V deco_52 = default;
V ruler_53 = default;
V starsG_54 = default;
V tramp_55 = default;
V clouds_56 = default;
V birds_57 = default;
V bal_58 = default;
V look_59 = default;
double BOOST_60 = 0;
double VCAP_61 = 0;
V matF_62 = default;
V matB_63 = default;
V pad_64 = default;
V legs_65 = default;
V drawTramp_66 = default;
V padF2_67 = default;
V padF_68 = default;
V stars_69 = default;
V seedStars_70 = default;
V best0_71 = default;
V recLine_72 = default;
V me_73 = default;
double cy_74 = 0;
double vy_75 = 0;
double cam_76 = 0;
V contact_77 = default;
double vin_78 = 0;
double sag_79 = 0;
V tapAt_80 = default;
V tw_81 = default;
double twirls_82 = 0;
double combo_83 = 0;
double maxH_84 = 0;
double lastMeter_85 = 0;
V tNow_86 = default;
double perfect_87 = 0;
double wob_88 = 0;
V started_89 = default;
double gotStars_90 = 0;
V lastJ_91 = default;
V tToMat_92 = default;
V tap_93 = default;
V api_94 = default;
if (_self30.IsNullish) _self30 = GlobalV;
drawTramp_66 = Fn((V _self95, int _argc96, V sag_102, V cam_103, V _a100, V _a101, V[] _rest97) => {
MC[] _mc123 = _mc;
IC[] _ic111 = _ic;
V L_104 = default;
double R_105 = 0;
V y0_106 = default;
double x0_107 = 0;
double rx_108 = 0;
double ry_109 = 0;
double sg_110 = 0;
if (_self95.IsNullish) _self95 = GlobalV;
L_104 = (SEqS(look_59, "sport") ? Lit(ref _sh[2], _ln[2], ((V)("#c9ced6")), ((V)("#9aa3b2")), ((V)("#2f3340")), ((V)("#2c2f38"))) : Lit(ref _sh[3], _ln[3], ((V)("#a7c79a")), ((V)("#7c9a70")), ((V)("#3a3a3a")), ((V)("#7a6a58"))));
R_105 = 1.45;
y0_106 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), cam_103).Get(1);
x0_107 = (ToNum(W_40) / 2D);
rx_108 = (R_105 * K_42);
ry_109 = (0.17 * K_42);
SetC(legs_65, "innerHTML", ((V)("")), ref _ic111[4]);
SetC(pad_64, "innerHTML", ((V)("")), ref _ic111[5]);
InvokeC(Arr(((V)((-1.25))), ((V)(0D)), ((V)(1.25))), "forEach", ref _mc123[0], Fn((V _arrowThis119, int _argc112, V x_118, V _a115, V _a116, V _a117, V[] _rest113) => {
IC[] _ic122 = _ic;
Tup a_120 = default;
Tup b_121 = default;
a_120 = CallT(PX_46, V.Undef, ((V)((ToNum(x_118) * 0.95))), ((V)((MY_44 - 0.02))), cam_103);
b_121 = CallT(PX_46, V.Undef, ((V)(((ToNum(x_118) * 1.05) + (Truthy(x_118) ? (Sign(ToNum(x_118)) * 0.12) : 0D)))), ((V)(0D)), cam_103);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[4], _ln[4], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_120.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_120.Get(1))).S("L").V(Call(r2_20, V.Undef, b_121.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_121.Get(1))).End())), GetC(L_104, "leg", ref _ic122[6]), ((V)(5D)), ((V)("round"))), legs_65);
return default;
}, 1, "", true));
{
Tup a_124 = default;
Tup b_125 = default;
a_124 = CallT(PX_46, V.Undef, ((V)((-1.4))), ((V)(0.02)), cam_103);
b_125 = CallT(PX_46, V.Undef, ((V)(1.4)), ((V)(0.02)), cam_103);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_124.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_124.Get(1))).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_107)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(a_124.Get(1)) - 6D))))).S(" ").V(Call(r2_20, V.Undef, b_125.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_125.Get(1))).End())), GetC(L_104, "leg", ref _ic111[7]), ((V)(4D)), ((V)("none")), ((V)(0.8))), legs_65);
Invoke(YG_16, "shadow", legs_65, ((V)(x0_107)), Add(a_124.Get(1), ((V)(2D))), ((V)((rx_108 * 0.95))), ((V)(0.18)));
}
sg_110 = (ToNum(sag_102) * K_42);
InvokeC(matB_63, "setAttribute", ref _mc123[1], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_107 - (rx_108 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_107)))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(y0_106) - (ry_109 * 1.5)) + (sg_110 * 0.6)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_107 + (rx_108 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).End())));
InvokeC(matB_63, "setAttribute", ref _mc123[2], ((V)("fill")), GetC(L_104, "mat", ref _ic111[8]));
InvokeC(matB_63, "setAttribute", ref _mc123[3], ((V)("stroke")), ((V)("none")));
InvokeC(matF_62, "setAttribute", ref _mc123[4], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_107 - (rx_108 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_107)))).S(" ").V(Call(r2_20, V.Undef, Add(Add(y0_106, ((V)((ry_109 * 1.4)))), ((V)((sg_110 * 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_107 + (rx_108 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).S("Z").End())));
InvokeC(matF_62, "setAttribute", ref _mc123[5], ((V)("fill")), GetC(L_104, "mat", ref _ic111[9]));
{
double i_126 = 0;
i_126 = 0D;
while (true) {
if (!((i_126 <= 14D))) break;
double u_128 = 0;
double x_129 = 0;
V y_130 = default;
u_128 = (i_126 / 14D);
x_129 = ((x0_107 - (rx_108 * 0.92)) + ((u_128 * rx_108) * 1.84));
y_130 = Add(y0_106, ((V)(((FdLibm.Sin((u_128 * System.Math.PI)) * ry_109) * 0.85))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x_129)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_130) - 3D))))).S("l2 1.5l-4 1.5l4 1.5l-2 1.5").End())), ((V)("#b8bcc6")), ((V)(1D)), ((V)("none"))), pad_64);
i_126++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_107 - rx_108))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_108)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_109)))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)((x0_107 + rx_108))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).End())), GetC(L_104, "padD", ref _ic111[10]), ((V)(9D)), ((V)("none"))), pad_64);
InvokeC(padF_68, "setAttribute", ref _mc123[6], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_107 - rx_108))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_108)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_109)))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((x0_107 + rx_108))))).S(" ").V(Call(r2_20, V.Undef, y0_106)).End())));
InvokeC(padF_68, "setAttribute", ref _mc123[7], ((V)("stroke")), GetC(L_104, "pad", ref _ic111[11]));
InvokeC(padF2_67, "setAttribute", ref _mc123[9], ((V)("d")), InvokeC(padF_68, "getAttribute", ref _mc123[8], ((V)("d"))));
InvokeC(padF2_67, "setAttribute", ref _mc123[10], ((V)("stroke")), GetC(L_104, "padD", ref _ic111[12]));
return default;
}, 2, "drawTramp", false);
seedStars_70 = Fn((V _self131, int _argc132, V _a134, V _a135, V _a136, V _a137, V[] _rest133) => {
MC[] _mc143 = _mc;
IC[] _ic138 = _ic;
if (_self131.IsNullish) _self131 = GlobalV;
SetC(starsG_54, "innerHTML", ((V)("")), ref _ic138[13]);
stars_69 = Arr();
{
double y_139 = 0;
y_139 = 3.2;
while (true) {
if (!((y_139 < 60D))) break;
V gold_141 = default;
V g_142 = default;
gold_141 = (LtN(InvokeC(GV("Math", ref _ic138[14]), "random", ref _mc143[11]), 0.18) ? V.True : V.False);
g_142 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, starsG_54);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], ((V)(14D)), ((V)("url(#ygGlow)")), ((V)(0.8))), g_142);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)("M0-11L3.2-3.4L11-2.4L5 3L6.8 11L0 6.8L-6.8 11L-5 3L-11-2.4L-3.2-3.4Z")), ((V)((Truthy(gold_141) ? "#ffcf3a" : "#ffffff"))), ((V)((Truthy(gold_141) ? "#e09a14" : "#ffd84a"))), ((V)(1.5)), ((V)("round"))), g_142);
PushC(stars_69, ref _mc143[13], Lit(ref _sh[10], _ln[10], g_142, ((V)(((ToNum(InvokeC(GV("Math", ref _ic138[15]), "random", ref _mc143[12])) - 0.5) * 0.5))), ((V)(y_139)), gold_141, ((V)(0D))));
y_139 = (y_139 + (1.6 + (ToNum(InvokeC(GV("Math", ref _ic138[16]), "random", ref _mc143[14])) * 1.4)));
}
}
return default;
}, 0, "seedStars", false);
tap_93 = Fn((V _self144, int _argc145, V _a147, V _a148, V _a149, V _a150, V[] _rest146) => {
MC[] _mc153 = _mc;
IC[] _ic152 = _ic;
V ttm_151 = default;
if (_self144.IsNullish) _self144 = GlobalV;
if (!(Truthy(GetC(ctx_37, "playing", ref _ic152[17])))) {
return default;
}
ttm_151 = (LtN(contact_77, 0D) ? Call(tToMat_92, V.Undef) : ((V)(0D)));
if ((GeN(contact_77, 0D) || LtN(ttm_151, 0.22))) {
tapAt_80 = tNow_86;
return default;
}
if (!(Truthy(tw_81))) {
tw_81 = Lit(ref _sh[11], _ln[11], tNow_86, ((V)(520D)));
InvokeC(SFX_21, "whoosh", ref _mc153[15]);
} else {
if (!(Truthy(GetC(tw_81, "q", ref _ic152[18])))) {
SetC(tw_81, "q", ((V)(1D)), ref _ic152[19]);
}
}
return default;
}, 0, "tap", false);
{ V _t154 = ctx_37;
if (_t154.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t154));
{ V _t155 = Get(_t154, "bg");
bg_38 = _t155; }
{ V _t156 = Get(_t154, "fg");
fg_39 = _t156; }
{ V _t157 = Get(_t154, "W");
W_40 = _t157; }
{ V _t158 = Get(_t154, "H");
H_41 = _t158; } }
K_42 = 80D;
BASE_43 = (ToNum(H_41) - 20D);
MY_44 = 0.78;
G_45 = (9.8 * 0.72);
PX_46 = FnTup((V _arrowThis168, int _argc159, V x_165, V y_166, V cam_167, V _a164, V[] _rest160) => {
return new Tup(((V)(((ToNum(W_40) / 2D) + (ToNum(x_165) * K_42)))), ((V)((BASE_43 - ((ToNum(y_166) - ToNum(cam_167)) * K_42)))));
}, 3, "", true);
sky_47 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("#9fd6ff"))), bg_38);
skyG_48 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("url(#ygSkyS)")), ((V)(1D))), bg_38);
space_49 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[14], _ln[14], ((V)(0D))), bg_38);
{
double i_169 = 0;
i_169 = 0D;
while (true) {
if (!((i_169 < 40D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[15], _ln[15], Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic171[20]), "random", ref _mc172[16])) * ToNum(W_40))))), Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic171[21]), "random", ref _mc172[17])) * ToNum(H_41))))), Call(r2_20, V.Undef, ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic171[22]), "random", ref _mc172[18])) * 1.3))))), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((0.4 + (ToNum(InvokeC(GV("Math", ref _ic171[23]), "random", ref _mc172[19])) * 0.6)))))), space_49);
i_169++;
}
}
world_50 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
ground_51 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
deco_52 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
ruler_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
starsG_54 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
tramp_55 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
{
V g_173 = default;
g_173 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[16], _ln[16], ((V)(JsStrBuf.Begin().S("translate(0 ").N((BASE_43 - 250D)).S(")").End()))), ground_51);
InvokeC(YG_16, "yard", ref _mc172[20], g_173, Lit(ref _sh[17], _ln[17], ((V)(196D)), (false ? V.True : V.False), (false ? V.True : V.False)));
}
clouds_56 = Arr();
{
double i_174 = 0;
i_174 = 0D;
while (true) {
if (!((i_174 < 22D))) break;
double y_176 = 0;
double x_177 = 0;
double k_178 = 0;
V g_179 = default;
y_176 = ((4D + (i_174 * 2.2)) + (ToNum(InvokeC(GV("Math", ref _ic171[24]), "random", ref _mc172[21])) * 1.2));
x_177 = ((((ToNum(InvokeC(GV("Math", ref _ic171[25]), "random", ref _mc172[22])) - 0.5) * ToNum(W_40)) / K_42) * 0.92);
k_178 = (0.5 + (ToNum(InvokeC(GV("Math", ref _ic171[26]), "random", ref _mc172[23])) * 0.7));
g_179 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, deco_52);
InvokeC(GetC(YG_16, "ST", ref _ic171[27]), "cloud", ref _mc172[24], g_179, ((V)(0D)), ((V)(0D)), ((V)(0.78)));
PushC(clouds_56, ref _mc172[26], Lit(ref _sh[18], _ln[18], g_179, ((V)(x_177)), ((V)(y_176)), ((V)(k_178)), ((V)(((ToNum(InvokeC(GV("Math", ref _ic171[28]), "random", ref _mc172[25])) - 0.5) * 0.25)))));
i_174++;
}
}
birds_57 = InvokeC(Arr(((V)(7D)), ((V)(12D)), ((V)(18D))), "map", ref _mc172[27], Fn((V _arrowThis188, int _argc180, V y_186, V i_187, V _a184, V _a185, V[] _rest181) => {
V g_189 = default;
g_189 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)("M-7 0Q-3.5 -5 0 0Q3.5 -5 7 0")), ((V)("none")), ((V)("#3a2a55")), ((V)(2D)), ((V)("round"))), deco_52);
return Lit(ref _sh[20], _ln[20], g_189, y_186, Add(((V)((-2D))), i_187), ((V)((0.6 + (ToNum(i_187) * 0.2)))));
return default;
}, 2, "", true));
bal_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, deco_52);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)("M0 14Q3 26 -2 40")), ((V)("#ffffff")), ((V)(1.2)), ((V)("none"))), bal_58);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)(14D)), ((V)("#ff7fbf"))), bal_58);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[23], _ln[23], ((V)((-4D))), ((V)((-5D))), ((V)(3D)), ((V)(4.5)), ((V)("#ffffff")), ((V)(0.5))), bal_58);
look_59 = ((V)("sport"));
BOOST_60 = 1D;
VCAP_61 = 24D;
matF_62 = Call(S_17, V.Undef, ((V)("path")), NewObj(0).V, tramp_55);
matB_63 = Call(S_17, V.Undef, ((V)("path")), NewObj(0).V, tramp_55);
pad_64 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tramp_55);
legs_65 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tramp_55);
padF2_67 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[24], _ln[24], ((V)("none")), ((V)(13D)), ((V)("round"))), fg_39);
padF_68 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)("none")), ((V)(9D)), ((V)("round"))), fg_39);
stars_69 = Arr();
best0_71 = (GetC(YG_16, "_trampBest", ref _ic171[29]) is var _t190 && Truthy(_t190) ? _t190 : ((V)(0D)));
recLine_72 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
me_73 = InvokeC(ctx_37, "creature", ref _mc172[28], GetC(ctx_37, "playerKey", ref _ic171[30]), Lit(ref _sh[26], _ln[26], ((V)(0D))));
InvokeC(me_73, "depth", ref _mc172[29], ((V)(2D)));
cy_74 = MY_44;
vy_75 = 0D;
cam_76 = 0D;
contact_77 = ((V)((-1D)));
vin_78 = 0D;
sag_79 = 0D;
tapAt_80 = ((V)((-9D)));
tw_81 = V.Null;
twirls_82 = 0D;
combo_83 = 0D;
maxH_84 = 0D;
lastMeter_85 = 0D;
tNow_86 = ((V)(0D));
perfect_87 = 0D;
wob_88 = 0D;
started_89 = (false ? V.True : V.False);
gotStars_90 = 0D;
lastJ_91 = ((V)(""));
tToMat_92 = Fn((V _arrowThis197, int _argc191, V _a193, V _a194, V _a195, V _a196, V[] _rest192) => {
double a_198 = 0;
double b_199 = 0;
double c_200 = 0;
double disc_201 = 0;
double t1_202 = 0;
a_198 = ((-G_45) / 2D);
b_199 = vy_75;
c_200 = (cy_74 - MY_44);
disc_201 = ((b_199 * b_199) - ((4D * a_198) * c_200));
if ((disc_201 < 0D)) {
return ((V)(9D));
}
t1_202 = (((-b_199) - System.Math.Sqrt(disc_201)) / (2D * a_198));
return ((V)(((t1_202 > 0D) ? t1_202 : 9D)));
return default;
}, 0, "", true);
api_94 = NewObj(9).Put("option", Fn((V _self203, int _argc204, V id_210, V _a207, V _a208, V _a209, V[] _rest205) => {
if (_self203.IsNullish) _self203 = GlobalV;
look_59 = id_210;
Call(drawTramp_66, V.Undef, ((V)(0D)), ((V)(cam_76)));
return default;
}, 1, "option", false)).Put("start", Fn((V _self211, int _argc212, V _a214, V _a215, V _a216, V _a217, V[] _rest213) => {
MC[] _mc220 = _mc;
IC[] _ic218 = _ic;
if (_self211.IsNullish) _self211 = GlobalV;
cy_74 = 2D;
vy_75 = 0D;
cam_76 = 0D;
contact_77 = ((V)((-1D)));
twirls_82 = 0D;
combo_83 = 0D;
maxH_84 = 0D;
lastMeter_85 = 0D;
perfect_87 = 0D;
tw_81 = V.Null;
gotStars_90 = 0D;
Call(seedStars_70, V.Undef);
started_89 = (true ? V.True : V.False);
look_59 = (GetC(GetC(ctx_37, "G", ref _ic218[31]), "_opt", ref _ic218[32]) is var _t219 && Truthy(_t219) ? _t219 : ((V)("sport")));
BOOST_60 = (SEqS(look_59, "sport") ? 2D : 1.25);
VCAP_61 = (SEqS(look_59, "sport") ? 30D : 24D);
InvokeC(me_73, "play", ref _mc220[30], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self221, int _argc222, V p_228, V _a225, V _a226, V _a227, V[] _rest223) => {
if (_self221.IsNullish) _self221 = GlobalV;
Call(tap_93, V.Undef);
return default;
}, 1, "down", false)).Put("key", Fn((V _self229, int _argc230, V k_236, V dn_237, V _a234, V _a235, V[] _rest231) => {
if (_self229.IsNullish) _self229 = GlobalV;
if (Truthy((dn_237 is var _t238 && !Truthy(_t238) ? _t238 : (((SEqS(k_236, " ") || SEqS(k_236, "ArrowUp")) || SEqS(k_236, "Enter")) ? V.True : V.False)))) {
Call(tap_93, V.Undef);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_tap", tap_93).Put("_state", Fn((V _arrowThis245, int _argc239, V _a241, V _a242, V _a243, V _a244, V[] _rest240) => {
MC[] _mc246 = _mc;
return Lit(ref _sh[27], _ln[27], ((V)(ToNum(InvokeC(((V)(cy_74)), "toFixed", ref _mc246[31], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(vy_75)), "toFixed", ref _mc246[32], ((V)(2D)))))), contact_77, ((V)(ToNum(InvokeC(Call(tToMat_92, V.Undef), "toFixed", ref _mc246[33], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(maxH_84)), "toFixed", ref _mc246[34], ((V)(1D)))))), ((V)(twirls_82)), lastJ_91);
}, 0, "_state", true)).Put("timeUp", Fn((V _self247, int _argc248, V _a250, V _a251, V _a252, V _a253, V[] _rest249) => {
MC[] _mc254 = _mc;
if (_self247.IsNullish) _self247 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc254[36], Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("Highest ").V(InvokeC(((V)(maxH_84)), "toFixed", ref _mc254[35], ((V)(1D)))).S(" m \u00b7 ").N(gotStars_90).S(" stars \u00b7 ").N(twirls_82).S(" twirls").End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self255, int _argc256, V st_262, V _a259, V _a260, V _a261, V[] _rest257) => {
MC[] _mc263 = _mc;
if (_self255.IsNullish) _self255 = GlobalV;
InvokeC(me_73, "play", ref _mc263[37], ((V)((GeN(st_262, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self264, int _argc265, V dt_271, V t_272, V _a269, V _a270, V[] _rest266) => {
MC[] _mc279 = _mc;
IC[] _ic280 = _ic;
V E_273 = default;
V up_274 = default;
double tc_275 = 0;
Tup p_276 = default;
V hk_277 = default;
if (_self264.IsNullish) _self264 = GlobalV;
tNow_86 = t_272;
E_273 = NewObj(0).V;
if (Truthy(started_89)) {
double hgt_278 = 0;
if (LtN(contact_77, 0D)) {
vy_75 = (vy_75 - (G_45 * ToNum(dt_271)));
cy_74 = (cy_74 + (vy_75 * ToNum(dt_271)));
if (((cy_74 <= MY_44) && (vy_75 < 0D))) {
contact_77 = ((V)(0D));
vin_78 = (-vy_75);
cy_74 = MY_44;
InvokeC(SFX_21, "boing", ref _mc279[38]);
if (Truthy(tw_81)) {
tw_81 = V.Null;
wob_88 = 1D;
combo_83 = 0D;
InvokeC(ctx_37, "toast", ref _mc279[39], ((V)("Wobble!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ff7a8a")));
SetC(E_273, "spin", ((V)(0D)), ref _ic280[33]);
}
}
}
if (GeN(contact_77, 0D)) {
double CT_281 = 0;
double u_282 = 0;
contact_77 = Add(contact_77, dt_271);
CT_281 = 0.22;
u_282 = (ToNum(contact_77) / CT_281);
sag_79 = (FdLibm.Sin((Min(1D, u_282) * System.Math.PI)) * Min(0.42, (0.08 + (vin_78 * 0.035))));
cy_74 = (MY_44 - sag_79);
if ((u_282 >= 1D)) {
double mid_283 = 0;
double d_284 = 0;
double e_285 = 0;
double boost_286 = 0;
JsStrBuf j_287 = null;
mid_283 = (ToNum(t_272) - (CT_281 * 500D));
d_284 = System.Math.Abs((ToNum(tapAt_80) - mid_283));
e_285 = 0.84;
boost_286 = 0D;
j_287 = JsStrBuf.Local("");
if (NumTruthy(wob_88)) {
e_285 = 0.62;
wob_88 = 0D;
j_287.Set("wobble");
} else {
if ((d_284 < 110D)) {
e_285 = 1D;
boost_286 = (1.55 * BOOST_60);
j_287.Set("Perfect!");
perfect_87++;
combo_83++;
} else {
if ((d_284 < 210D)) {
e_285 = 1D;
boost_286 = (0.6 * BOOST_60);
j_287.Set("Good");
combo_83++;
} else {
combo_83 = 0D;
}
}
}
if (Truthy((((V)(j_287.Str)) is var _t288 && !Truthy(_t288) ? _t288 : (!string.Equals(j_287.Str, "wobble") ? V.True : V.False)))) {
Tup p_289 = default;
p_289 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(cam_76)));
InvokeC(ctx_37, "toast", ref _mc279[40], ((V)(string.Concat(j_287.Str, ((combo_83 >= 3D) ? JsStrBuf.Begin().S(" x").N(combo_83).End() : "")))), Add(p_289.Get(0), ((V)(70D))), ((V)((ToNum(p_289.Get(1)) - 30D))), ((V)((string.Equals(j_287.Str, "Perfect!") ? "#ffe36e" : "#8fe0ff"))));
InvokeC(SFX_21, "pop", ref _mc279[41]);
}
lastJ_91 = (((V)(j_287.Str)) is var _t290 && Truthy(_t290) ? _t290 : ((V)("none")));
vy_75 = Min(VCAP_61, Max(4.3, ((vin_78 * e_285) + boost_286)));
contact_77 = ((V)((-1D)));
sag_79 = 0D;
tapAt_80 = ((V)((-9D)));
}
}
hgt_278 = (cy_74 - MY_44);
if ((hgt_278 > maxH_84)) {
double m_291 = 0;
maxH_84 = hgt_278;
m_291 = System.Math.Floor(maxH_84);
if ((m_291 > lastMeter_85)) {
InvokeC(ctx_37, "add", ref _mc279[42], ((V)((5D * (m_291 - lastMeter_85)))));
lastMeter_85 = m_291;
if (((m_291 % 5D) == 0D)) {
InvokeC(ctx_37, "toast", ref _mc279[43], ((V)(JsStrBuf.Begin().N(m_291).S(" m!").End())), ((V)(((ToNum(W_40) / 2D) + 120D))), ((V)((ToNum(H_41) * 0.36))), ((V)("#ffffff")));
InvokeC(SFX_21, "score", ref _mc279[44]);
}
}
}
{
foreach (V _k292 in new JsIter(stars_69)) {
V s_293 = default;
s_293 = _k292;
if ((!(Truthy(GetC(s_293, "taken", ref _ic280[34]))) && (System.Math.Abs((ToNum(GetC(s_293, "y", ref _ic280[35])) - (cy_74 + 0.45))) < 0.45))) {
Tup p_294 = default;
SetC(s_293, "taken", ((V)(1D)), ref _ic280[36]);
gotStars_90++;
p_294 = CallT(PX_46, V.Undef, GetC(s_293, "x", ref _ic280[37]), GetC(s_293, "y", ref _ic280[38]), ((V)(cam_76)));
Invoke(ctx_37, "add", ((V)((Truthy(GetC(s_293, "gold", ref _ic280[39])) ? 30D : 10D))), Add(p_294.Get(0), ((V)(40D))), p_294.Get(1), ((V)((Truthy(GetC(s_293, "gold", ref _ic280[40])) ? "+30" : "+10"))), ((V)((Truthy(GetC(s_293, "gold", ref _ic280[41])) ? "#ffcf3a" : "#ffffff"))));
Invoke(ctx_37, "burst", p_294.Get(0), p_294.Get(1), ((V)("star")), ((V)(8D)), Lit(ref _sh[29], _ln[29], ((V)(110D)), ((V)(0.6)), ((V)(0D))));
InvokeC(SFX_21, "pop", ref _mc279[45]);
InvokeC(GetC(s_293, "g", ref _ic280[42]), "setAttribute", ref _mc279[46], ((V)("opacity")), ((V)(0D)));
}
}
}
if (Truthy(tw_81)) {
double u_295 = 0;
u_295 = ((ToNum(t_272) - ToNum(GetC(tw_81, "t0", ref _ic280[43]))) / ToNum(GetC(tw_81, "d", ref _ic280[44])));
SetC(E_273, "spin", ((V)((360D * ToNum(InvokeC(YG_16, "SM", ref _mc279[47], ((V)(Min(1D, u_295)))))))), ref _ic280[45]);
if ((u_295 >= 1D)) {
double pts_296 = 0;
Tup p_297 = default;
twirls_82++;
pts_296 = (15D + Min(30D, (combo_83 * 3D)));
p_297 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((cy_74 + 0.6))), ((V)(cam_76)));
Invoke(ctx_37, "add", ((V)(pts_296)), ((V)((ToNum(p_297.Get(0)) - 80D))), p_297.Get(1), ((V)(JsStrBuf.Begin().S("Twirl! +").N(pts_296).End())), ((V)("#ff8fc8")));
if (Truthy(GetC(tw_81, "q", ref _ic280[46]))) {
tw_81 = Lit(ref _sh[30], _ln[30], t_272, ((V)(520D)));
} else {
tw_81 = V.Null;
}
}
}
}
up_274 = Call(cl_18, V.Undef, ((V)((vy_75 / 10D))), ((V)((-1D))), ((V)(1D)));
if (GeN(contact_77, 0D)) {
Object_assign(E_273, Lit(ref _sh[31], _ln[31], ((V)((sag_79 * 0.9))), ((V)(10D)), ((V)(10D)), ((V)(0.3))));
} else {
Object_assign(E_273, Lit(ref _sh[32], _ln[32], Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_274, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_274, 0D) ? (40D * (-ToNum(up_274))) : 0D)))), Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_274, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_274, 0D) ? (40D * (-ToNum(up_274))) : 0D)))), ((V)(((-0.05) * System.Math.Abs(ToNum(up_274))))), ((V)(0.6)), ((V)(((System.Math.Abs(ToNum(up_274)) < 0.3) ? 0.8 : 0.3))), ((V)((ToNum(Call(cl_18, V.Undef, up_274, ((V)(0D)), ((V)(1D)))) * 0.4))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_274)))), ((V)(0D)), ((V)(1D))))))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_274)))), ((V)(0D)), ((V)(1D)))))))));
}
InvokeC(me_73, "pose", ref _mc279[48], E_273);
tc_275 = Max(0D, (cy_74 - 2.6));
cam_76 = (cam_76 + ((tc_275 - cam_76) * (1D - FdLibm.Exp(((-ToNum(dt_271)) * 7D)))));
InvokeC(world_50, "setAttribute", ref _mc279[49], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
p_276 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(cy_74)), ((V)(cam_76)));
InvokeC(me_73, "set", ref _mc279[50], p_276.Get(0), Add(p_276.Get(1), ((V)((K_42 * 0.02)))), ((V)((1.02 * K_42))));
Call(drawTramp_66, V.Undef, ((V)(sag_79)), ((V)(0D)));
InvokeC(padF_68, "setAttribute", ref _mc279[51], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
InvokeC(padF2_67, "setAttribute", ref _mc279[52], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
hk_277 = Call(cl_18, V.Undef, ((V)((cam_76 / 35D))), ((V)(0D)), ((V)(1D)));
InvokeC(skyG_48, "setAttribute", ref _mc279[53], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(hk_277))))));
InvokeC(sky_47, "setAttribute", ref _mc279[54], ((V)("fill")), ((V)((LtN(hk_277, 0.5) ? "#8fb4ff" : "#4a3a9a"))));
InvokeC(space_49, "setAttribute", ref _mc279[55], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((cam_76 - 18D) / 15D))), ((V)(0D)), ((V)(1D)))));
InvokeC(clouds_56, "forEach", ref _mc279[57], Fn((V _arrowThis305, int _argc298, V c_304, V _a301, V _a302, V _a303, V[] _rest299) => {
MC[] _mc308 = _mc;
IC[] _ic307 = _ic;
Tup q_306 = default;
OpSetC(c_304, "x", 0, ((V)((ToNum(GetC(c_304, "v", ref _ic307[47])) * ToNum(dt_271)))), ref _ic307[48]);
if (GtN(GetC(c_304, "x", ref _ic307[49]), 2.4)) {
SetC(c_304, "x", ((V)((-2.4))), ref _ic307[50]);
}
if (LtN(GetC(c_304, "x", ref _ic307[51]), (-2.4))) {
SetC(c_304, "x", ((V)(2.4)), ref _ic307[52]);
}
q_306 = CallT(PX_46, V.Undef, GetC(c_304, "x", ref _ic307[53]), GetC(c_304, "y", ref _ic307[54]), ((V)(0D)));
InvokeC(GetC(c_304, "g", ref _ic307[56]), "setAttribute", ref _mc308[56], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_306.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_306.Get(1))).S(") scale(").V(GetC(c_304, "k", ref _ic307[55])).S(")").End())));
return default;
}, 1, "", true));
InvokeC(birds_57, "forEach", ref _mc279[59], Fn((V _arrowThis316, int _argc309, V b_315, V _a312, V _a313, V _a314, V[] _rest310) => {
MC[] _mc319 = _mc;
IC[] _ic318 = _ic;
Tup q_317 = default;
OpSetC(b_315, "x", 0, ((V)((ToNum(GetC(b_315, "v", ref _ic318[57])) * ToNum(dt_271)))), ref _ic318[58]);
if (GtN(GetC(b_315, "x", ref _ic318[59]), 2.2)) {
SetC(b_315, "x", ((V)((-2.2))), ref _ic318[60]);
}
q_317 = CallT(PX_46, V.Undef, GetC(b_315, "x", ref _ic318[61]), GetC(b_315, "y", ref _ic318[62]), ((V)(0D)));
InvokeC(GetC(b_315, "g", ref _ic318[65]), "setAttribute", ref _mc319[58], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_317.Get(0))).S(" ").V(Call(r2_20, V.Undef, Add(q_317.Get(1), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_272) / 200D))), GetC(b_315, "y", ref _ic318[63])))) * 3D)))))).S(") scale(1 ").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_272) / 120D))), GetC(b_315, "y", ref _ic318[64]))))))))))).S(")").End())));
return default;
}, 1, "", true));
{
Tup q_320 = default;
q_320 = CallT(PX_46, V.Undef, ((V)(((-1.2) + (FdLibm.Sin((ToNum(t_272) / 3000D)) * 0.3)))), ((V)((24D + (FdLibm.Sin((ToNum(t_272) / 1700D)) * 0.4)))), ((V)(0D)));
InvokeC(bal_58, "setAttribute", ref _mc279[60], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_320.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_320.Get(1))).S(")").End())));
}
InvokeC(stars_69, "forEach", ref _mc279[62], Fn((V _arrowThis328, int _argc321, V s_327, V _a324, V _a325, V _a326, V[] _rest322) => {
MC[] _mc331 = _mc;
IC[] _ic329 = _ic;
if (!(Truthy(GetC(s_327, "taken", ref _ic329[66])))) {
Tup q_330 = default;
q_330 = CallT(PX_46, V.Undef, GetC(s_327, "x", ref _ic329[67]), GetC(s_327, "y", ref _ic329[68]), ((V)(0D)));
InvokeC(GetC(s_327, "g", ref _ic329[71]), "setAttribute", ref _mc331[61], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_330.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_330.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_272) / 400D))), GetC(s_327, "y", ref _ic329[69])))) * 12D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_272) / 250D))), GetC(s_327, "y", ref _ic329[70])))))))))).S(")").End())));
}
return default;
}, 1, "", true));
if (!(Truthy(GetC(api_94, "_ru", ref _ic280[72])))) {
SetC(api_94, "_ru", ((V)(1D)), ref _ic280[73]);
{
double m_332 = 0;
m_332 = 1D;
while (true) {
if (!((m_332 <= 60D))) break;
Tup q_334 = default;
q_334 = CallT(PX_46, V.Undef, ((V)(1.5)), ((V)((MY_44 + m_332))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[33], _ln[33], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(W_40) - (NumTruthy((m_332 % 5D)) ? 10D : 18D)))))).S(" ").V(Call(r2_20, V.Undef, q_334.Get(1))).S("H").V(W_40).End())), ((V)("#ffffff")), ((V)((NumTruthy((m_332 % 5D)) ? 1.5 : 2.5))), ((V)(0.8))), ruler_53);
if (((m_332 % 5D) == 0D)) {
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[34], _ln[34], ((V)((ToNum(W_40) - 22D))), Call(r2_20, V.Undef, Add(q_334.Get(1), ((V)(4D)))), ((V)("end")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), ruler_53), "textContent", ((V)(JsStrBuf.Begin().N(m_332).S(" m").End())), ref _ic280[74]);
}
m_332++;
}
}
}
SetC(recLine_72, "innerHTML", ((V)("")), ref _ic280[75]);
if ((maxH_84 > 1D)) {
Tup q_335 = default;
q_335 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((MY_44 + maxH_84))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, q_335.Get(1))).S("H").V(W_40).End())), ((V)("#ffcf3a")), ((V)(2D)), ((V)("6 6")), ((V)(0.8))), recLine_72);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[36], _ln[36], ((V)(8D)), Call(r2_20, V.Undef, ((V)((ToNum(q_335.Get(1)) - 5D)))), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffcf3a"))), recLine_72), "textContent", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(maxH_84)), "toFixed", ref _mc279[63], ((V)(1D)))).S(" m").End())), ref _ic280[76]);
}
return default;
}, 2, "update", false)).V;
Call(drawTramp_66, V.Undef, ((V)(0D)), ((V)(0D)));
InvokeC(me_73, "set", ref _mc172[64], ((V)((ToNum(W_40) / 2D))), CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(0D))).Get(1), ((V)((1.02 * K_42))));
Call(seedStars_70, V.Undef);
return api_94;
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
