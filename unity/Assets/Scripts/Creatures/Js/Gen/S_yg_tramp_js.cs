// yg-tramp.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_tramp_js
    {


        static double BOOST_ = 1D, VCAP_ = 24D;   // (Unity, 2026-12-13) the trampoline's boost and top speed (set at start)
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(76);
_mc = NewMC(66);
_sh = new Shape[39];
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
new string[] { "opacity" },
new string[] { "cx", "cy", "r", "fill" },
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
MC[] _mc348 = _mc;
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
InvokeC(YG_16, "add", ref _mc348[65], NewObj(13).Put("id", ((V)("tramp"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Up"))).Put("item", ((V)("Trampolines"))).Put("color", ((V)("#7d8cff"))).Put("icon", ICON_22).Put("dur", ((V)(40D))).Put("stars", Arr(((V)(200D)), ((V)(450D)), ((V)(800D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Tap as you land = higher \u00b7 tap in the air = twirl"))).Put("how", Arr(((V)("Tap just as your creature lands on the mat to bounce higher.")), ((V)("No tap and the bounces get smaller.")), ((V)("Tap in the air to twirl for points; finish it before you land!")))).Put("options", Arr(Lit(ref _sh[0], _ln[0], ((V)("sport")), ((V)("Sport Trampoline"))), Lit(ref _sh[1], _ln[1], ((V)("old")), ((V)("Old Trampoline"))))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc170 = _mc;
IC[] _ic169 = _ic;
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
V matF_60 = default;
V matB_61 = default;
V pad_62 = default;
V legs_63 = default;
V drawTramp_64 = default;
V padF2_65 = default;
V padF_66 = default;
V stars_67 = default;
V seedStars_68 = default;
V best0_69 = default;
V recLine_70 = default;
V me_71 = default;
double cy_72 = 0;
double vy_73 = 0;
double cam_74 = 0;
V contact_75 = default;
double vin_76 = 0;
double sag_77 = 0;
V tapAt_78 = default;
V tw_79 = default;
double twirls_80 = 0;
double combo_81 = 0;
double maxH_82 = 0;
double lastMeter_83 = 0;
V tNow_84 = default;
double perfect_85 = 0;
double wob_86 = 0;
V started_87 = default;
double gotStars_88 = 0;
V lastJ_89 = default;
V tToMat_90 = default;
V tap_91 = default;
V api_92 = default;
if (_self30.IsNullish) _self30 = GlobalV;
drawTramp_64 = Fn((V _self93, int _argc94, V sag_100, V cam_101, V _a98, V _a99, V[] _rest95) => {
MC[] _mc121 = _mc;
IC[] _ic109 = _ic;
V L_102 = default;
double R_103 = 0;
V y0_104 = default;
double x0_105 = 0;
double rx_106 = 0;
double ry_107 = 0;
double sg_108 = 0;
if (_self93.IsNullish) _self93 = GlobalV;
L_102 = (SEqS(look_59, "sport") ? Lit(ref _sh[2], _ln[2], ((V)("#c9ced6")), ((V)("#9aa3b2")), ((V)("#2f3340")), ((V)("#2c2f38"))) : Lit(ref _sh[3], _ln[3], ((V)("#a7c79a")), ((V)("#7c9a70")), ((V)("#3a3a3a")), ((V)("#7a6a58"))));
R_103 = 1.45;
y0_104 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), cam_101).Get(1);
x0_105 = (ToNum(W_40) / 2D);
rx_106 = (R_103 * K_42);
ry_107 = (0.17 * K_42);
SetC(legs_63, "innerHTML", ((V)("")), ref _ic109[4]);
SetC(pad_62, "innerHTML", ((V)("")), ref _ic109[5]);
InvokeC(Arr(((V)((-1.25))), ((V)(0D)), ((V)(1.25))), "forEach", ref _mc121[0], Fn((V _arrowThis117, int _argc110, V x_116, V _a113, V _a114, V _a115, V[] _rest111) => {
IC[] _ic120 = _ic;
Tup a_118 = default;
Tup b_119 = default;
a_118 = CallT(PX_46, V.Undef, ((V)((ToNum(x_116) * 0.95))), ((V)((MY_44 - 0.02))), cam_101);
b_119 = CallT(PX_46, V.Undef, ((V)(((ToNum(x_116) * 1.05) + (Truthy(x_116) ? (Sign(ToNum(x_116)) * 0.12) : 0D)))), ((V)(0D)), cam_101);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[4], _ln[4], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_118.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_118.Get(1))).S("L").V(Call(r2_20, V.Undef, b_119.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_119.Get(1))).End())), GetC(L_102, "leg", ref _ic120[6]), ((V)(5D)), ((V)("round"))), legs_63);
return default;
}, 1, "", true));
{
Tup a_122 = default;
Tup b_123 = default;
a_122 = CallT(PX_46, V.Undef, ((V)((-1.4))), ((V)(0.02)), cam_101);
b_123 = CallT(PX_46, V.Undef, ((V)(1.4)), ((V)(0.02)), cam_101);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_122.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_122.Get(1))).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_105)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(a_122.Get(1)) - 6D))))).S(" ").V(Call(r2_20, V.Undef, b_123.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_123.Get(1))).End())), GetC(L_102, "leg", ref _ic109[7]), ((V)(4D)), ((V)("none")), ((V)(0.8))), legs_63);
Invoke(YG_16, "shadow", legs_63, ((V)(x0_105)), Add(a_122.Get(1), ((V)(2D))), ((V)((rx_106 * 0.95))), ((V)(0.18)));
}
sg_108 = (ToNum(sag_100) * K_42);
InvokeC(matB_61, "setAttribute", ref _mc121[1], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_105 - (rx_106 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_105)))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(y0_104) - (ry_107 * 1.5)) + (sg_108 * 0.6)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_105 + (rx_106 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).End())));
InvokeC(matB_61, "setAttribute", ref _mc121[2], ((V)("fill")), GetC(L_102, "mat", ref _ic109[8]));
InvokeC(matB_61, "setAttribute", ref _mc121[3], ((V)("stroke")), ((V)("none")));
InvokeC(matF_60, "setAttribute", ref _mc121[4], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_105 - (rx_106 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_105)))).S(" ").V(Call(r2_20, V.Undef, Add(Add(y0_104, ((V)((ry_107 * 1.4)))), ((V)((sg_108 * 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_105 + (rx_106 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).S("Z").End())));
InvokeC(matF_60, "setAttribute", ref _mc121[5], ((V)("fill")), GetC(L_102, "mat", ref _ic109[9]));
{
double i_124 = 0;
i_124 = 0D;
while (true) {
if (!((i_124 <= 14D))) break;
double u_126 = 0;
double x_127 = 0;
V y_128 = default;
u_126 = (i_124 / 14D);
x_127 = ((x0_105 - (rx_106 * 0.92)) + ((u_126 * rx_106) * 1.84));
y_128 = Add(y0_104, ((V)(((FdLibm.Sin((u_126 * System.Math.PI)) * ry_107) * 0.85))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x_127)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_128) - 3D))))).S("l2 1.5l-4 1.5l4 1.5l-2 1.5").End())), ((V)("#b8bcc6")), ((V)(1D)), ((V)("none"))), pad_62);
i_124++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_105 - rx_106))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_106)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_107)))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)((x0_105 + rx_106))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).End())), GetC(L_102, "padD", ref _ic109[10]), ((V)(9D)), ((V)("none"))), pad_62);
InvokeC(padF_66, "setAttribute", ref _mc121[6], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_105 - rx_106))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_106)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_107)))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((x0_105 + rx_106))))).S(" ").V(Call(r2_20, V.Undef, y0_104)).End())));
InvokeC(padF_66, "setAttribute", ref _mc121[7], ((V)("stroke")), GetC(L_102, "pad", ref _ic109[11]));
InvokeC(padF2_65, "setAttribute", ref _mc121[9], ((V)("d")), InvokeC(padF_66, "getAttribute", ref _mc121[8], ((V)("d"))));
InvokeC(padF2_65, "setAttribute", ref _mc121[10], ((V)("stroke")), GetC(L_102, "padD", ref _ic109[12]));
return default;
}, 2, "drawTramp", false);
seedStars_68 = Fn((V _self129, int _argc130, V _a132, V _a133, V _a134, V _a135, V[] _rest131) => {
MC[] _mc141 = _mc;
IC[] _ic136 = _ic;
if (_self129.IsNullish) _self129 = GlobalV;
SetC(starsG_54, "innerHTML", ((V)("")), ref _ic136[13]);
stars_67 = Arr();
{
double y_137 = 0;
y_137 = 3.2;
while (true) {
if (!((y_137 < 60D))) break;
V gold_139 = default;
V g_140 = default;
gold_139 = (LtN(InvokeC(GV("Math", ref _ic136[14]), "random", ref _mc141[11]), 0.18) ? V.True : V.False);
g_140 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, starsG_54);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], ((V)(14D)), ((V)("url(#ygGlow)")), ((V)(0.8))), g_140);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)("M0-11L3.2-3.4L11-2.4L5 3L6.8 11L0 6.8L-6.8 11L-5 3L-11-2.4L-3.2-3.4Z")), ((V)((Truthy(gold_139) ? "#ffcf3a" : "#ffffff"))), ((V)((Truthy(gold_139) ? "#e09a14" : "#ffd84a"))), ((V)(1.5)), ((V)("round"))), g_140);
PushC(stars_67, ref _mc141[13], Lit(ref _sh[10], _ln[10], g_140, ((V)(((ToNum(InvokeC(GV("Math", ref _ic136[15]), "random", ref _mc141[12])) - 0.5) * 0.5))), ((V)(y_137)), gold_139, ((V)(0D))));
y_137 = (y_137 + (1.6 + (ToNum(InvokeC(GV("Math", ref _ic136[16]), "random", ref _mc141[14])) * 1.4)));
}
}
return default;
}, 0, "seedStars", false);
tap_91 = Fn((V _self142, int _argc143, V _a145, V _a146, V _a147, V _a148, V[] _rest144) => {
MC[] _mc151 = _mc;
IC[] _ic150 = _ic;
V ttm_149 = default;
if (_self142.IsNullish) _self142 = GlobalV;
if (!(Truthy(GetC(ctx_37, "playing", ref _ic150[17])))) {
return default;
}
ttm_149 = (LtN(contact_75, 0D) ? Call(tToMat_90, V.Undef) : ((V)(0D)));
if ((GeN(contact_75, 0D) || LtN(ttm_149, 0.22))) {
tapAt_78 = tNow_84;
return default;
}
if (!(Truthy(tw_79))) {
tw_79 = Lit(ref _sh[11], _ln[11], tNow_84, ((V)(520D)));
InvokeC(SFX_21, "whoosh", ref _mc151[15]);
} else {
if (!(Truthy(GetC(tw_79, "q", ref _ic150[18])))) {
SetC(tw_79, "q", ((V)(1D)), ref _ic150[19]);
}
}
return default;
}, 0, "tap", false);
{ V _t152 = ctx_37;
if (_t152.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t152));
{ V _t153 = Get(_t152, "bg");
bg_38 = _t153; }
{ V _t154 = Get(_t152, "fg");
fg_39 = _t154; }
{ V _t155 = Get(_t152, "W");
W_40 = _t155; }
{ V _t156 = Get(_t152, "H");
H_41 = _t156; } }
K_42 = 80D;
BASE_43 = (ToNum(H_41) - 20D);
MY_44 = 0.78;
G_45 = (9.8 * 0.72);
PX_46 = FnTup((V _arrowThis166, int _argc157, V x_163, V y_164, V cam_165, V _a162, V[] _rest158) => {
return new Tup(((V)(((ToNum(W_40) / 2D) + (ToNum(x_163) * K_42)))), ((V)((BASE_43 - ((ToNum(y_164) - ToNum(cam_165)) * K_42)))));
}, 3, "", true);
sky_47 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("#9fd6ff"))), bg_38);
skyG_48 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("url(#ygSky)")), ((V)(1D))), bg_38);
space_49 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[14], _ln[14], ((V)(0D))), bg_38);
{
double i_167 = 0;
i_167 = 0D;
while (true) {
if (!((i_167 < 40D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[15], _ln[15], Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic169[20]), "random", ref _mc170[16])) * ToNum(W_40))))), Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic169[21]), "random", ref _mc170[17])) * ToNum(H_41))))), Call(r2_20, V.Undef, ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic169[22]), "random", ref _mc170[18])) * 1.3))))), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((0.4 + (ToNum(InvokeC(GV("Math", ref _ic169[23]), "random", ref _mc170[19])) * 0.6)))))), space_49);
i_167++;
}
}
world_50 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
ground_51 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
deco_52 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
ruler_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
starsG_54 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
tramp_55 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
{
V g_171 = default;
g_171 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[16], _ln[16], ((V)(JsStrBuf.Begin().S("translate(0 ").N((BASE_43 - 250D)).S(")").End()))), ground_51);
InvokeC(YG_16, "yard", ref _mc170[20], g_171, Lit(ref _sh[17], _ln[17], ((V)(196D)), (false ? V.True : V.False), (false ? V.True : V.False)));
}
clouds_56 = Arr();
{
double i_172 = 0;
i_172 = 0D;
while (true) {
if (!((i_172 < 22D))) break;
double y_174 = 0;
double x_175 = 0;
double k_176 = 0;
V g_177 = default;
y_174 = ((4D + (i_172 * 2.2)) + (ToNum(InvokeC(GV("Math", ref _ic169[24]), "random", ref _mc170[21])) * 1.2));
x_175 = ((((ToNum(InvokeC(GV("Math", ref _ic169[25]), "random", ref _mc170[22])) - 0.5) * ToNum(W_40)) / K_42) * 0.92);
k_176 = (0.5 + (ToNum(InvokeC(GV("Math", ref _ic169[26]), "random", ref _mc170[23])) * 0.7));
g_177 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[18], _ln[18], ((V)(0.85))), deco_52);
InvokeC(Arr(Arr(((V)((-22D))), ((V)(4D)), ((V)(15D))), Arr(((V)(0D)), ((V)((-5D))), ((V)(20D))), Arr(((V)(22D)), ((V)(4D)), ((V)(15D))), Arr(((V)(8D)), ((V)(7D)), ((V)(14D)))), "forEach", ref _mc170[24], Fn((V _arrowThis191, int _argc178, V _a180, V _a181, V _a182, V _a183, V[] _rest179) => {
V a_186 = default;
V b_188 = default;
V r_190 = default;
{ V _t184 = ListOf(_a180);
{ V _t185 = GetIdx(_t184, 0D);
a_186 = _t185; }
{ V _t187 = GetIdx(_t184, 1D);
b_188 = _t187; }
{ V _t189 = GetIdx(_t184, 2D);
r_190 = _t189; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], a_186, b_188, r_190, ((V)("#ffffff"))), g_177);
}, 1, "", true));
PushC(clouds_56, ref _mc170[26], Lit(ref _sh[20], _ln[20], g_177, ((V)(x_175)), ((V)(y_174)), ((V)(k_176)), ((V)(((ToNum(InvokeC(GV("Math", ref _ic169[27]), "random", ref _mc170[25])) - 0.5) * 0.25)))));
i_172++;
}
}
birds_57 = InvokeC(Arr(((V)(7D)), ((V)(12D)), ((V)(18D))), "map", ref _mc170[27], Fn((V _arrowThis200, int _argc192, V y_198, V i_199, V _a196, V _a197, V[] _rest193) => {
V g_201 = default;
g_201 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[21], _ln[21], ((V)("M-7 0Q-3.5 -5 0 0Q3.5 -5 7 0")), ((V)("none")), ((V)("#3a2a55")), ((V)(2D)), ((V)("round"))), deco_52);
return Lit(ref _sh[22], _ln[22], g_201, y_198, Add(((V)((-2D))), i_199), ((V)((0.6 + (ToNum(i_199) * 0.2)))));
return default;
}, 2, "", true));
bal_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, deco_52);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[23], _ln[23], ((V)("M0 14Q3 26 -2 40")), ((V)("#ffffff")), ((V)(1.2)), ((V)("none"))), bal_58);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)(14D)), ((V)("#ff7fbf"))), bal_58);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[25], _ln[25], ((V)((-4D))), ((V)((-5D))), ((V)(3D)), ((V)(4.5)), ((V)("#ffffff")), ((V)(0.5))), bal_58);
look_59 = ((V)("sport"));
matF_60 = Call(S_17, V.Undef, ((V)("path")), NewObj(0).V, tramp_55);
matB_61 = Call(S_17, V.Undef, ((V)("path")), NewObj(0).V, tramp_55);
pad_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tramp_55);
legs_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tramp_55);
padF2_65 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[26], _ln[26], ((V)("none")), ((V)(13D)), ((V)("round"))), fg_39);
padF_66 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[27], _ln[27], ((V)("none")), ((V)(9D)), ((V)("round"))), fg_39);
stars_67 = Arr();
best0_69 = (GetC(YG_16, "_trampBest", ref _ic169[28]) is var _t202 && Truthy(_t202) ? _t202 : ((V)(0D)));
recLine_70 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
me_71 = InvokeC(ctx_37, "creature", ref _mc170[28], GetC(ctx_37, "playerKey", ref _ic169[29]), Lit(ref _sh[28], _ln[28], ((V)(0D))));
InvokeC(me_71, "depth", ref _mc170[29], ((V)(2D)));
cy_72 = MY_44;
vy_73 = 0D;
cam_74 = 0D;
contact_75 = ((V)((-1D)));
vin_76 = 0D;
sag_77 = 0D;
tapAt_78 = ((V)((-9D)));
tw_79 = V.Null;
twirls_80 = 0D;
combo_81 = 0D;
maxH_82 = 0D;
lastMeter_83 = 0D;
tNow_84 = ((V)(0D));
perfect_85 = 0D;
wob_86 = 0D;
started_87 = (false ? V.True : V.False);
gotStars_88 = 0D;
lastJ_89 = ((V)(""));
tToMat_90 = Fn((V _arrowThis209, int _argc203, V _a205, V _a206, V _a207, V _a208, V[] _rest204) => {
double a_210 = 0;
double b_211 = 0;
double c_212 = 0;
double disc_213 = 0;
double t1_214 = 0;
a_210 = ((-G_45) / 2D);
b_211 = vy_73;
c_212 = (cy_72 - MY_44);
disc_213 = ((b_211 * b_211) - ((4D * a_210) * c_212));
if ((disc_213 < 0D)) {
return ((V)(9D));
}
t1_214 = (((-b_211) - System.Math.Sqrt(disc_213)) / (2D * a_210));
return ((V)(((t1_214 > 0D) ? t1_214 : 9D)));
return default;
}, 0, "", true);
api_92 = NewObj(9).Put("option", Fn((V _self215, int _argc216, V id_222, V _a219, V _a220, V _a221, V[] _rest217) => {
if (_self215.IsNullish) _self215 = GlobalV;
look_59 = id_222;
Call(drawTramp_64, V.Undef, ((V)(0D)), ((V)(cam_74)));
return default;
}, 1, "option", false)).Put("start", Fn((V _self223, int _argc224, V _a226, V _a227, V _a228, V _a229, V[] _rest225) => {
MC[] _mc232 = _mc;
IC[] _ic230 = _ic;
if (_self223.IsNullish) _self223 = GlobalV;
cy_72 = 2D;
vy_73 = 0D;
cam_74 = 0D;
contact_75 = ((V)((-1D)));
twirls_80 = 0D;
combo_81 = 0D;
maxH_82 = 0D;
lastMeter_83 = 0D;
perfect_85 = 0D;
tw_79 = V.Null;
gotStars_88 = 0D;
Call(seedStars_68, V.Undef);
started_87 = (true ? V.True : V.False);
look_59 = (GetC(GetC(ctx_37, "G", ref _ic230[30]), "_opt", ref _ic230[31]) is var _t231 && Truthy(_t231) ? _t231 : ((V)("sport")));
// (Unity, 2026-12-13, the user: "the old one will have regular high boost added and the sports one will give us a major
// boost in the jumps"; hand-edited, as the zip's yg-tramp.js isn't in the repo: UNITY_LEFT.md) a timed tap's boost by the
// trampoline: the Old one x1.25, the Sport one x2 and a higher top speed (30, was 24)
{ bool sp_ = SEqS(look_59, "sport"); BOOST_ = sp_ ? 2D : 1.25; VCAP_ = sp_ ? 30D : 24D; }
InvokeC(me_71, "play", ref _mc232[30], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self233, int _argc234, V p_240, V _a237, V _a238, V _a239, V[] _rest235) => {
if (_self233.IsNullish) _self233 = GlobalV;
Call(tap_91, V.Undef);
return default;
}, 1, "down", false)).Put("key", Fn((V _self241, int _argc242, V k_248, V dn_249, V _a246, V _a247, V[] _rest243) => {
if (_self241.IsNullish) _self241 = GlobalV;
if (Truthy((dn_249 is var _t250 && !Truthy(_t250) ? _t250 : (((SEqS(k_248, " ") || SEqS(k_248, "ArrowUp")) || SEqS(k_248, "Enter")) ? V.True : V.False)))) {
Call(tap_91, V.Undef);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_tap", tap_91).Put("_state", Fn((V _arrowThis257, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
MC[] _mc258 = _mc;
return Lit(ref _sh[29], _ln[29], ((V)(ToNum(InvokeC(((V)(cy_72)), "toFixed", ref _mc258[31], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(vy_73)), "toFixed", ref _mc258[32], ((V)(2D)))))), contact_75, ((V)(ToNum(InvokeC(Call(tToMat_90, V.Undef), "toFixed", ref _mc258[33], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(maxH_82)), "toFixed", ref _mc258[34], ((V)(1D)))))), ((V)(twirls_80)), lastJ_89);
}, 0, "_state", true)).Put("timeUp", Fn((V _self259, int _argc260, V _a262, V _a263, V _a264, V _a265, V[] _rest261) => {
MC[] _mc266 = _mc;
if (_self259.IsNullish) _self259 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc266[36], Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("Highest ").V(InvokeC(((V)(maxH_82)), "toFixed", ref _mc266[35], ((V)(1D)))).S(" m \u00b7 ").N(gotStars_88).S(" stars \u00b7 ").N(twirls_80).S(" twirls").End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self267, int _argc268, V st_274, V _a271, V _a272, V _a273, V[] _rest269) => {
MC[] _mc275 = _mc;
if (_self267.IsNullish) _self267 = GlobalV;
InvokeC(me_71, "play", ref _mc275[37], ((V)((GeN(st_274, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self276, int _argc277, V dt_283, V t_284, V _a281, V _a282, V[] _rest278) => {
MC[] _mc291 = _mc;
IC[] _ic292 = _ic;
V E_285 = default;
V up_286 = default;
double tc_287 = 0;
Tup p_288 = default;
V hk_289 = default;
if (_self276.IsNullish) _self276 = GlobalV;
tNow_84 = t_284;
E_285 = NewObj(0).V;
if (Truthy(started_87)) {
double hgt_290 = 0;
if (LtN(contact_75, 0D)) {
vy_73 = (vy_73 - (G_45 * ToNum(dt_283)));
cy_72 = (cy_72 + (vy_73 * ToNum(dt_283)));
if (((cy_72 <= MY_44) && (vy_73 < 0D))) {
contact_75 = ((V)(0D));
vin_76 = (-vy_73);
cy_72 = MY_44;
InvokeC(SFX_21, "boing", ref _mc291[38]);
if (Truthy(tw_79)) {
tw_79 = V.Null;
wob_86 = 1D;
combo_81 = 0D;
InvokeC(ctx_37, "toast", ref _mc291[39], ((V)("Wobble!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ff7a8a")));
SetC(E_285, "spin", ((V)(0D)), ref _ic292[32]);
}
}
}
if (GeN(contact_75, 0D)) {
double CT_293 = 0;
double u_294 = 0;
contact_75 = Add(contact_75, dt_283);
CT_293 = 0.22;
u_294 = (ToNum(contact_75) / CT_293);
sag_77 = (FdLibm.Sin((Min(1D, u_294) * System.Math.PI)) * Min(0.42, (0.08 + (vin_76 * 0.035))));
cy_72 = (MY_44 - sag_77);
if ((u_294 >= 1D)) {
double mid_295 = 0;
double d_296 = 0;
double e_297 = 0;
double boost_298 = 0;
JsStrBuf j_299 = null;
mid_295 = (ToNum(t_284) - (CT_293 * 500D));
d_296 = System.Math.Abs((ToNum(tapAt_78) - mid_295));
e_297 = 0.84;
boost_298 = 0D;
j_299 = JsStrBuf.Local("");
if (NumTruthy(wob_86)) {
e_297 = 0.62;
wob_86 = 0D;
j_299.Set("wobble");
} else {
if ((d_296 < 110D)) {
e_297 = 1D;
boost_298 = 1.55 * BOOST_;
j_299.Set("Perfect!");
perfect_85++;
combo_81++;
} else {
if ((d_296 < 210D)) {
e_297 = 1D;
boost_298 = 0.6 * BOOST_;
j_299.Set("Good");
combo_81++;
} else {
combo_81 = 0D;
}
}
}
if (Truthy((((V)(j_299.Str)) is var _t300 && !Truthy(_t300) ? _t300 : (!string.Equals(j_299.Str, "wobble") ? V.True : V.False)))) {
Tup p_301 = default;
p_301 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(cam_74)));
InvokeC(ctx_37, "toast", ref _mc291[40], ((V)(string.Concat(j_299.Str, ((combo_81 >= 3D) ? JsStrBuf.Begin().S(" x").N(combo_81).End() : "")))), Add(p_301.Get(0), ((V)(70D))), ((V)((ToNum(p_301.Get(1)) - 30D))), ((V)((string.Equals(j_299.Str, "Perfect!") ? "#ffe36e" : "#8fe0ff"))));
InvokeC(SFX_21, "pop", ref _mc291[41]);
}
lastJ_89 = (((V)(j_299.Str)) is var _t302 && Truthy(_t302) ? _t302 : ((V)("none")));
vy_73 = Min(VCAP_, Max(4.3, ((vin_76 * e_297) + boost_298)));
contact_75 = ((V)((-1D)));
sag_77 = 0D;
tapAt_78 = ((V)((-9D)));
}
}
hgt_290 = (cy_72 - MY_44);
if ((hgt_290 > maxH_82)) {
double m_303 = 0;
maxH_82 = hgt_290;
m_303 = System.Math.Floor(maxH_82);
if ((m_303 > lastMeter_83)) {
InvokeC(ctx_37, "add", ref _mc291[42], ((V)((5D * (m_303 - lastMeter_83)))));
lastMeter_83 = m_303;
if (((m_303 % 5D) == 0D)) {
InvokeC(ctx_37, "toast", ref _mc291[43], ((V)(JsStrBuf.Begin().N(m_303).S(" m!").End())), ((V)(((ToNum(W_40) / 2D) + 120D))), ((V)((ToNum(H_41) * 0.36))), ((V)("#ffffff")));
InvokeC(SFX_21, "score", ref _mc291[44]);
}
}
}
{
foreach (V _k304 in new JsIter(stars_67)) {
V s_305 = default;
s_305 = _k304;
if ((!(Truthy(GetC(s_305, "taken", ref _ic292[33]))) && (System.Math.Abs((ToNum(GetC(s_305, "y", ref _ic292[34])) - (cy_72 + 0.45))) < 0.45))) {
Tup p_306 = default;
SetC(s_305, "taken", ((V)(1D)), ref _ic292[35]);
gotStars_88++;
p_306 = CallT(PX_46, V.Undef, GetC(s_305, "x", ref _ic292[36]), GetC(s_305, "y", ref _ic292[37]), ((V)(cam_74)));
Invoke(ctx_37, "add", ((V)((Truthy(GetC(s_305, "gold", ref _ic292[38])) ? 30D : 10D))), Add(p_306.Get(0), ((V)(40D))), p_306.Get(1), ((V)((Truthy(GetC(s_305, "gold", ref _ic292[39])) ? "+30" : "+10"))), ((V)((Truthy(GetC(s_305, "gold", ref _ic292[40])) ? "#ffcf3a" : "#ffffff"))));
Invoke(ctx_37, "burst", p_306.Get(0), p_306.Get(1), ((V)("star")), ((V)(8D)), Lit(ref _sh[31], _ln[31], ((V)(110D)), ((V)(0.6)), ((V)(0D))));
InvokeC(SFX_21, "pop", ref _mc291[45]);
InvokeC(GetC(s_305, "g", ref _ic292[41]), "setAttribute", ref _mc291[46], ((V)("opacity")), ((V)(0D)));
}
}
}
if (Truthy(tw_79)) {
double u_307 = 0;
u_307 = ((ToNum(t_284) - ToNum(GetC(tw_79, "t0", ref _ic292[42]))) / ToNum(GetC(tw_79, "d", ref _ic292[43])));
SetC(E_285, "spin", ((V)((360D * ToNum(InvokeC(YG_16, "SM", ref _mc291[47], ((V)(Min(1D, u_307)))))))), ref _ic292[44]);
if ((u_307 >= 1D)) {
double pts_308 = 0;
Tup p_309 = default;
twirls_80++;
pts_308 = (15D + Min(30D, (combo_81 * 3D)));
p_309 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((cy_72 + 0.6))), ((V)(cam_74)));
Invoke(ctx_37, "add", ((V)(pts_308)), ((V)((ToNum(p_309.Get(0)) - 80D))), p_309.Get(1), ((V)(JsStrBuf.Begin().S("Twirl! +").N(pts_308).End())), ((V)("#ff8fc8")));
if (Truthy(GetC(tw_79, "q", ref _ic292[45]))) {
tw_79 = Lit(ref _sh[32], _ln[32], t_284, ((V)(520D)));
} else {
tw_79 = V.Null;
}
}
}
}
up_286 = Call(cl_18, V.Undef, ((V)((vy_73 / 10D))), ((V)((-1D))), ((V)(1D)));
if (GeN(contact_75, 0D)) {
Object_assign(E_285, Lit(ref _sh[33], _ln[33], ((V)((sag_77 * 0.9))), ((V)(10D)), ((V)(10D)), ((V)(0.3))));
} else {
Object_assign(E_285, Lit(ref _sh[34], _ln[34], Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_286, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_286, 0D) ? (40D * (-ToNum(up_286))) : 0D)))), Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_286, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_286, 0D) ? (40D * (-ToNum(up_286))) : 0D)))), ((V)(((-0.05) * System.Math.Abs(ToNum(up_286))))), ((V)(0.6)), ((V)(((System.Math.Abs(ToNum(up_286)) < 0.3) ? 0.8 : 0.3))), ((V)((ToNum(Call(cl_18, V.Undef, up_286, ((V)(0D)), ((V)(1D)))) * 0.4))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_286)))), ((V)(0D)), ((V)(1D))))))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_286)))), ((V)(0D)), ((V)(1D)))))))));
}
InvokeC(me_71, "pose", ref _mc291[48], E_285);
tc_287 = Max(0D, (cy_72 - 2.6));
cam_74 = (cam_74 + ((tc_287 - cam_74) * (1D - FdLibm.Exp(((-ToNum(dt_283)) * 7D)))));
InvokeC(world_50, "setAttribute", ref _mc291[49], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_74 * K_42))))).S(")").End())));
p_288 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(cy_72)), ((V)(cam_74)));
InvokeC(me_71, "set", ref _mc291[50], p_288.Get(0), Add(p_288.Get(1), ((V)((K_42 * 0.02)))), ((V)((1.02 * K_42))));
Call(drawTramp_64, V.Undef, ((V)(sag_77)), ((V)(0D)));
InvokeC(padF_66, "setAttribute", ref _mc291[51], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_74 * K_42))))).S(")").End())));
InvokeC(padF2_65, "setAttribute", ref _mc291[52], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_74 * K_42))))).S(")").End())));
hk_289 = Call(cl_18, V.Undef, ((V)((cam_74 / 35D))), ((V)(0D)), ((V)(1D)));
InvokeC(skyG_48, "setAttribute", ref _mc291[53], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(hk_289))))));
InvokeC(sky_47, "setAttribute", ref _mc291[54], ((V)("fill")), ((V)((LtN(hk_289, 0.5) ? "#8fb4ff" : "#4a3a9a"))));
InvokeC(space_49, "setAttribute", ref _mc291[55], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((cam_74 - 18D) / 15D))), ((V)(0D)), ((V)(1D)))));
InvokeC(clouds_56, "forEach", ref _mc291[57], Fn((V _arrowThis317, int _argc310, V c_316, V _a313, V _a314, V _a315, V[] _rest311) => {
MC[] _mc320 = _mc;
IC[] _ic319 = _ic;
Tup q_318 = default;
OpSetC(c_316, "x", 0, ((V)((ToNum(GetC(c_316, "v", ref _ic319[46])) * ToNum(dt_283)))), ref _ic319[47]);
if (GtN(GetC(c_316, "x", ref _ic319[48]), 2.4)) {
SetC(c_316, "x", ((V)((-2.4))), ref _ic319[49]);
}
if (LtN(GetC(c_316, "x", ref _ic319[50]), (-2.4))) {
SetC(c_316, "x", ((V)(2.4)), ref _ic319[51]);
}
q_318 = CallT(PX_46, V.Undef, GetC(c_316, "x", ref _ic319[52]), GetC(c_316, "y", ref _ic319[53]), ((V)(0D)));
InvokeC(GetC(c_316, "g", ref _ic319[55]), "setAttribute", ref _mc320[56], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_318.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_318.Get(1))).S(") scale(").V(GetC(c_316, "k", ref _ic319[54])).S(")").End())));
return default;
}, 1, "", true));
InvokeC(birds_57, "forEach", ref _mc291[59], Fn((V _arrowThis328, int _argc321, V b_327, V _a324, V _a325, V _a326, V[] _rest322) => {
MC[] _mc331 = _mc;
IC[] _ic330 = _ic;
Tup q_329 = default;
OpSetC(b_327, "x", 0, ((V)((ToNum(GetC(b_327, "v", ref _ic330[56])) * ToNum(dt_283)))), ref _ic330[57]);
if (GtN(GetC(b_327, "x", ref _ic330[58]), 2.2)) {
SetC(b_327, "x", ((V)((-2.2))), ref _ic330[59]);
}
q_329 = CallT(PX_46, V.Undef, GetC(b_327, "x", ref _ic330[60]), GetC(b_327, "y", ref _ic330[61]), ((V)(0D)));
InvokeC(GetC(b_327, "g", ref _ic330[64]), "setAttribute", ref _mc331[58], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_329.Get(0))).S(" ").V(Call(r2_20, V.Undef, Add(q_329.Get(1), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_284) / 200D))), GetC(b_327, "y", ref _ic330[62])))) * 3D)))))).S(") scale(1 ").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_284) / 120D))), GetC(b_327, "y", ref _ic330[63]))))))))))).S(")").End())));
return default;
}, 1, "", true));
{
Tup q_332 = default;
q_332 = CallT(PX_46, V.Undef, ((V)(((-1.2) + (FdLibm.Sin((ToNum(t_284) / 3000D)) * 0.3)))), ((V)((24D + (FdLibm.Sin((ToNum(t_284) / 1700D)) * 0.4)))), ((V)(0D)));
InvokeC(bal_58, "setAttribute", ref _mc291[60], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_332.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_332.Get(1))).S(")").End())));
}
InvokeC(stars_67, "forEach", ref _mc291[62], Fn((V _arrowThis340, int _argc333, V s_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc343 = _mc;
IC[] _ic341 = _ic;
if (!(Truthy(GetC(s_339, "taken", ref _ic341[65])))) {
Tup q_342 = default;
q_342 = CallT(PX_46, V.Undef, GetC(s_339, "x", ref _ic341[66]), GetC(s_339, "y", ref _ic341[67]), ((V)(0D)));
InvokeC(GetC(s_339, "g", ref _ic341[70]), "setAttribute", ref _mc343[61], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_342.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_342.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_284) / 400D))), GetC(s_339, "y", ref _ic341[68])))) * 12D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_284) / 250D))), GetC(s_339, "y", ref _ic341[69])))))))))).S(")").End())));
}
return default;
}, 1, "", true));
if (!(Truthy(GetC(api_92, "_ru", ref _ic292[71])))) {
SetC(api_92, "_ru", ((V)(1D)), ref _ic292[72]);
{
double m_344 = 0;
m_344 = 1D;
while (true) {
if (!((m_344 <= 60D))) break;
Tup q_346 = default;
q_346 = CallT(PX_46, V.Undef, ((V)(1.5)), ((V)((MY_44 + m_344))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(W_40) - (NumTruthy((m_344 % 5D)) ? 10D : 18D)))))).S(" ").V(Call(r2_20, V.Undef, q_346.Get(1))).S("H").V(W_40).End())), ((V)("#ffffff")), ((V)((NumTruthy((m_344 % 5D)) ? 1.5 : 2.5))), ((V)(0.8))), ruler_53);
if (((m_344 % 5D) == 0D)) {
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[36], _ln[36], ((V)((ToNum(W_40) - 22D))), Call(r2_20, V.Undef, Add(q_346.Get(1), ((V)(4D)))), ((V)("end")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), ruler_53), "textContent", ((V)(JsStrBuf.Begin().N(m_344).S(" m").End())), ref _ic292[73]);
}
m_344++;
}
}
}
SetC(recLine_70, "innerHTML", ((V)("")), ref _ic292[74]);
if ((maxH_82 > 1D)) {
Tup q_347 = default;
q_347 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((MY_44 + maxH_82))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[37], _ln[37], ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, q_347.Get(1))).S("H").V(W_40).End())), ((V)("#ffcf3a")), ((V)(2D)), ((V)("6 6")), ((V)(0.8))), recLine_70);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[38], _ln[38], ((V)(8D)), Call(r2_20, V.Undef, ((V)((ToNum(q_347.Get(1)) - 5D)))), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffcf3a"))), recLine_70), "textContent", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(maxH_82)), "toFixed", ref _mc291[63], ((V)(1D)))).S(" m").End())), ref _ic292[75]);
}
return default;
}, 2, "update", false)).V;
Call(drawTramp_64, V.Undef, ((V)(0D)), ((V)(0D)));
InvokeC(me_71, "set", ref _mc170[64], ((V)((ToNum(W_40) / 2D))), CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(0D))).Get(1), ((V)((1.02 * K_42))));
Call(seedStars_68, V.Undef);
return api_92;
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
