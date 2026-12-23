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
_ic = NewIC(80);
_mc = NewMC(74);
_sh = new Shape[38];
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
new string[] { "sub", "delay" },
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
MC[] _mc341 = _mc;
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
InvokeC(YG_16, "add", ref _mc341[73], NewObj(13).Put("id", ((V)("tramp"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Bounce Up"))).Put("item", ((V)("Trampolines"))).Put("color", ((V)("#7d8cff"))).Put("icon", ICON_22).Put("stars", Arr(((V)(200D)), ((V)(450D)), ((V)(800D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Tap as you land = higher \u00b7 tap in the air = twirl"))).Put("how", Arr(((V)("Tap just as your creature lands on the mat to bounce higher.")), ((V)("No tap and the bounces get smaller.")), ((V)("Tap in the air to twirl for coins; finish it before you land!")), ((V)("You have 3 hearts: a landing with no tap, or a wobble, costs one.")))).Put("options", Arr(Lit(ref _sh[0], _ln[0], ((V)("sport")), ((V)("Sport Trampoline"))), Lit(ref _sh[1], _ln[1], ((V)("old")), ((V)("Old Trampoline"))))).Put("make", Fn((V _self30, int _argc31, V ctx_37, V _a34, V _a35, V _a36, V[] _rest32) => {
MC[] _mc173 = _mc;
IC[] _ic172 = _ic;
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
double bounces_92 = 0;
V tToMat_93 = default;
V tap_94 = default;
V api_95 = default;
if (_self30.IsNullish) _self30 = GlobalV;
drawTramp_66 = Fn((V _self96, int _argc97, V sag_103, V cam_104, V _a101, V _a102, V[] _rest98) => {
MC[] _mc124 = _mc;
IC[] _ic112 = _ic;
V L_105 = default;
double R_106 = 0;
V y0_107 = default;
double x0_108 = 0;
double rx_109 = 0;
double ry_110 = 0;
double sg_111 = 0;
if (_self96.IsNullish) _self96 = GlobalV;
L_105 = (SEqS(look_59, "sport") ? Lit(ref _sh[2], _ln[2], ((V)("#c9ced6")), ((V)("#9aa3b2")), ((V)("#2f3340")), ((V)("#2c2f38"))) : Lit(ref _sh[3], _ln[3], ((V)("#a7c79a")), ((V)("#7c9a70")), ((V)("#3a3a3a")), ((V)("#7a6a58"))));
R_106 = 1.45;
y0_107 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), cam_104).Get(1);
x0_108 = (ToNum(W_40) / 2D);
rx_109 = (R_106 * K_42);
ry_110 = (0.17 * K_42);
SetC(legs_65, "innerHTML", ((V)("")), ref _ic112[4]);
SetC(pad_64, "innerHTML", ((V)("")), ref _ic112[5]);
InvokeC(Arr(((V)((-1.25))), ((V)(0D)), ((V)(1.25))), "forEach", ref _mc124[0], Fn((V _arrowThis120, int _argc113, V x_119, V _a116, V _a117, V _a118, V[] _rest114) => {
IC[] _ic123 = _ic;
Tup a_121 = default;
Tup b_122 = default;
a_121 = CallT(PX_46, V.Undef, ((V)((ToNum(x_119) * 0.95))), ((V)((MY_44 - 0.02))), cam_104);
b_122 = CallT(PX_46, V.Undef, ((V)(((ToNum(x_119) * 1.05) + (Truthy(x_119) ? (Sign(ToNum(x_119)) * 0.12) : 0D)))), ((V)(0D)), cam_104);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[4], _ln[4], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_121.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_121.Get(1))).S("L").V(Call(r2_20, V.Undef, b_122.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_122.Get(1))).End())), GetC(L_105, "leg", ref _ic123[6]), ((V)(5D)), ((V)("round"))), legs_65);
return default;
}, 1, "", true));
{
Tup a_125 = default;
Tup b_126 = default;
a_125 = CallT(PX_46, V.Undef, ((V)((-1.4))), ((V)(0.02)), cam_104);
b_126 = CallT(PX_46, V.Undef, ((V)(1.4)), ((V)(0.02)), cam_104);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, a_125.Get(0))).S(" ").V(Call(r2_20, V.Undef, a_125.Get(1))).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_108)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(a_125.Get(1)) - 6D))))).S(" ").V(Call(r2_20, V.Undef, b_126.Get(0))).S(" ").V(Call(r2_20, V.Undef, b_126.Get(1))).End())), GetC(L_105, "leg", ref _ic112[7]), ((V)(4D)), ((V)("none")), ((V)(0.8))), legs_65);
Invoke(YG_16, "shadow", legs_65, ((V)(x0_108)), Add(a_125.Get(1), ((V)(2D))), ((V)((rx_109 * 0.95))), ((V)(0.18)));
}
sg_111 = (ToNum(sag_103) * K_42);
InvokeC(matB_63, "setAttribute", ref _mc124[1], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_108 - (rx_109 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_108)))).S(" ").V(Call(r2_20, V.Undef, ((V)(((ToNum(y0_107) - (ry_110 * 1.5)) + (sg_111 * 0.6)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_108 + (rx_109 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).End())));
InvokeC(matB_63, "setAttribute", ref _mc124[2], ((V)("fill")), GetC(L_105, "mat", ref _ic112[8]));
InvokeC(matB_63, "setAttribute", ref _mc124[3], ((V)("stroke")), ((V)("none")));
InvokeC(matF_62, "setAttribute", ref _mc124[4], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_108 - (rx_109 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).S("Q").V(Call(r2_20, V.Undef, ((V)(x0_108)))).S(" ").V(Call(r2_20, V.Undef, Add(Add(y0_107, ((V)((ry_110 * 1.4)))), ((V)((sg_111 * 2D)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x0_108 + (rx_109 * 0.86)))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).S("Z").End())));
InvokeC(matF_62, "setAttribute", ref _mc124[5], ((V)("fill")), GetC(L_105, "mat", ref _ic112[9]));
{
double i_127 = 0;
i_127 = 0D;
while (true) {
if (!((i_127 <= 14D))) break;
double u_129 = 0;
double x_130 = 0;
V y_131 = default;
u_129 = (i_127 / 14D);
x_130 = ((x0_108 - (rx_109 * 0.92)) + ((u_129 * rx_109) * 1.84));
y_131 = Add(y0_107, ((V)(((FdLibm.Sin((u_129 * System.Math.PI)) * ry_110) * 0.85))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)(x_130)))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(y_131) - 3D))))).S("l2 1.5l-4 1.5l4 1.5l-2 1.5").End())), ((V)("#b8bcc6")), ((V)(1D)), ((V)("none"))), pad_64);
i_127++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_108 - rx_109))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_109)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_110)))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)((x0_108 + rx_109))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).End())), GetC(L_105, "padD", ref _ic112[10]), ((V)(9D)), ((V)("none"))), pad_64);
InvokeC(padF_68, "setAttribute", ref _mc124[6], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x0_108 - rx_109))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).S("A").V(Call(r2_20, V.Undef, ((V)(rx_109)))).S(" ").V(Call(r2_20, V.Undef, ((V)(ry_110)))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((x0_108 + rx_109))))).S(" ").V(Call(r2_20, V.Undef, y0_107)).End())));
InvokeC(padF_68, "setAttribute", ref _mc124[7], ((V)("stroke")), GetC(L_105, "pad", ref _ic112[11]));
InvokeC(padF2_67, "setAttribute", ref _mc124[9], ((V)("d")), InvokeC(padF_68, "getAttribute", ref _mc124[8], ((V)("d"))));
InvokeC(padF2_67, "setAttribute", ref _mc124[10], ((V)("stroke")), GetC(L_105, "padD", ref _ic112[12]));
return default;
}, 2, "drawTramp", false);
seedStars_70 = Fn((V _self132, int _argc133, V _a135, V _a136, V _a137, V _a138, V[] _rest134) => {
MC[] _mc144 = _mc;
IC[] _ic139 = _ic;
if (_self132.IsNullish) _self132 = GlobalV;
SetC(starsG_54, "innerHTML", ((V)("")), ref _ic139[13]);
stars_69 = Arr();
{
double y_140 = 0;
y_140 = 3.2;
while (true) {
if (!((y_140 < 60D))) break;
V gold_142 = default;
V g_143 = default;
gold_142 = (LtN(InvokeC(GV("Math", ref _ic139[14]), "random", ref _mc144[11]), 0.18) ? V.True : V.False);
g_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, starsG_54);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[8], _ln[8], ((V)(14D)), ((V)("url(#ygGlow)")), ((V)(0.8))), g_143);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], ((V)("M0-11L3.2-3.4L11-2.4L5 3L6.8 11L0 6.8L-6.8 11L-5 3L-11-2.4L-3.2-3.4Z")), ((V)((Truthy(gold_142) ? "#ffcf3a" : "#ffffff"))), ((V)((Truthy(gold_142) ? "#e09a14" : "#ffd84a"))), ((V)(1.5)), ((V)("round"))), g_143);
PushC(stars_69, ref _mc144[13], Lit(ref _sh[10], _ln[10], g_143, ((V)(((ToNum(InvokeC(GV("Math", ref _ic139[15]), "random", ref _mc144[12])) - 0.5) * 0.5))), ((V)(y_140)), gold_142, ((V)(0D))));
y_140 = (y_140 + (1.6 + (ToNum(InvokeC(GV("Math", ref _ic139[16]), "random", ref _mc144[14])) * 1.4)));
}
}
return default;
}, 0, "seedStars", false);
tap_94 = Fn((V _self145, int _argc146, V _a148, V _a149, V _a150, V _a151, V[] _rest147) => {
MC[] _mc154 = _mc;
IC[] _ic153 = _ic;
V ttm_152 = default;
if (_self145.IsNullish) _self145 = GlobalV;
if (!(Truthy(GetC(ctx_37, "playing", ref _ic153[17])))) {
return default;
}
ttm_152 = (LtN(contact_77, 0D) ? Call(tToMat_93, V.Undef) : ((V)(0D)));
if ((GeN(contact_77, 0D) || LtN(ttm_152, 0.22))) {
tapAt_80 = tNow_86;
return default;
}
if (!(Truthy(tw_81))) {
tw_81 = Lit(ref _sh[11], _ln[11], tNow_86, ((V)(520D)));
InvokeC(SFX_21, "whoosh", ref _mc154[15]);
} else {
if (!(Truthy(GetC(tw_81, "q", ref _ic153[18])))) {
SetC(tw_81, "q", ((V)(1D)), ref _ic153[19]);
}
}
return default;
}, 0, "tap", false);
{ V _t155 = ctx_37;
if (_t155.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t155));
{ V _t156 = Get(_t155, "bg");
bg_38 = _t156; }
{ V _t157 = Get(_t155, "fg");
fg_39 = _t157; }
{ V _t158 = Get(_t155, "W");
W_40 = _t158; }
{ V _t159 = Get(_t155, "H");
H_41 = _t159; } }
K_42 = 80D;
BASE_43 = (ToNum(H_41) - 20D);
MY_44 = 0.78;
G_45 = (9.8 * 0.72);
PX_46 = FnTup((V _arrowThis169, int _argc160, V x_166, V y_167, V cam_168, V _a165, V[] _rest161) => {
return new Tup(((V)(((ToNum(W_40) / 2D) + (ToNum(x_166) * K_42)))), ((V)((BASE_43 - ((ToNum(y_167) - ToNum(cam_168)) * K_42)))));
}, 3, "", true);
sky_47 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("#9fd6ff"))), bg_38);
skyG_48 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[13], _ln[13], ((V)((-20D))), ((V)((-20D))), Add(W_40, ((V)(40D))), Add(H_41, ((V)(40D))), ((V)("url(#ygSkyS)")), ((V)(1D))), bg_38);
space_49 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[14], _ln[14], ((V)(0D))), bg_38);
{
double i_170 = 0;
i_170 = 0D;
while (true) {
if (!((i_170 < 40D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[15], _ln[15], Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic172[20]), "random", ref _mc173[16])) * ToNum(W_40))))), Call(r2_20, V.Undef, ((V)((ToNum(InvokeC(GV("Math", ref _ic172[21]), "random", ref _mc173[17])) * ToNum(H_41))))), Call(r2_20, V.Undef, ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic172[22]), "random", ref _mc173[18])) * 1.3))))), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((0.4 + (ToNum(InvokeC(GV("Math", ref _ic172[23]), "random", ref _mc173[19])) * 0.6)))))), space_49);
i_170++;
}
}
world_50 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_38);
ground_51 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
deco_52 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
ruler_53 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
starsG_54 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
tramp_55 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
{
V g_174 = default;
g_174 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[16], _ln[16], ((V)(JsStrBuf.Begin().S("translate(0 ").N((BASE_43 - 250D)).S(")").End()))), ground_51);
InvokeC(YG_16, "yard", ref _mc173[20], g_174, Lit(ref _sh[17], _ln[17], ((V)(196D)), (false ? V.True : V.False), (false ? V.True : V.False)));
}
clouds_56 = Arr();
{
double i_175 = 0;
i_175 = 0D;
while (true) {
if (!((i_175 < 22D))) break;
double y_177 = 0;
double x_178 = 0;
double k_179 = 0;
V g_180 = default;
y_177 = ((4D + (i_175 * 2.2)) + (ToNum(InvokeC(GV("Math", ref _ic172[24]), "random", ref _mc173[21])) * 1.2));
x_178 = ((((ToNum(InvokeC(GV("Math", ref _ic172[25]), "random", ref _mc173[22])) - 0.5) * ToNum(W_40)) / K_42) * 0.92);
k_179 = (0.5 + (ToNum(InvokeC(GV("Math", ref _ic172[26]), "random", ref _mc173[23])) * 0.7));
g_180 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, deco_52);
InvokeC(GetC(YG_16, "ST", ref _ic172[27]), "cloud", ref _mc173[24], g_180, ((V)(0D)), ((V)(0D)), ((V)(0.78)));
PushC(clouds_56, ref _mc173[26], Lit(ref _sh[18], _ln[18], g_180, ((V)(x_178)), ((V)(y_177)), ((V)(k_179)), ((V)(((ToNum(InvokeC(GV("Math", ref _ic172[28]), "random", ref _mc173[25])) - 0.5) * 0.25)))));
i_175++;
}
}
birds_57 = InvokeC(Arr(((V)(7D)), ((V)(12D)), ((V)(18D))), "map", ref _mc173[27], Fn((V _arrowThis189, int _argc181, V y_187, V i_188, V _a185, V _a186, V[] _rest182) => {
V g_190 = default;
g_190 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[19], _ln[19], ((V)("M-7 0Q-3.5 -5 0 0Q3.5 -5 7 0")), ((V)("none")), ((V)("#3a2a55")), ((V)(2D)), ((V)("round"))), deco_52);
return Lit(ref _sh[20], _ln[20], g_190, y_187, Add(((V)((-2D))), i_188), ((V)((0.6 + (ToNum(i_188) * 0.2)))));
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
best0_71 = (GetC(YG_16, "_trampBest", ref _ic172[29]) is var _t191 && Truthy(_t191) ? _t191 : ((V)(0D)));
recLine_72 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, world_50);
me_73 = InvokeC(ctx_37, "creature", ref _mc173[28], GetC(ctx_37, "playerKey", ref _ic172[30]), Lit(ref _sh[26], _ln[26], ((V)(0D))));
InvokeC(me_73, "depth", ref _mc173[29], ((V)(2D)));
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
bounces_92 = 0D;
tToMat_93 = Fn((V _arrowThis198, int _argc192, V _a194, V _a195, V _a196, V _a197, V[] _rest193) => {
double a_199 = 0;
double b_200 = 0;
double c_201 = 0;
double disc_202 = 0;
double t1_203 = 0;
a_199 = ((-G_45) / 2D);
b_200 = vy_75;
c_201 = (cy_74 - MY_44);
disc_202 = ((b_200 * b_200) - ((4D * a_199) * c_201));
if ((disc_202 < 0D)) {
return ((V)(9D));
}
t1_203 = (((-b_200) - System.Math.Sqrt(disc_202)) / (2D * a_199));
return ((V)(((t1_203 > 0D) ? t1_203 : 9D)));
return default;
}, 0, "", true);
api_95 = NewObj(9).Put("option", Fn((V _self204, int _argc205, V id_211, V _a208, V _a209, V _a210, V[] _rest206) => {
if (_self204.IsNullish) _self204 = GlobalV;
look_59 = id_211;
Call(drawTramp_66, V.Undef, ((V)(0D)), ((V)(cam_76)));
return default;
}, 1, "option", false)).Put("start", Fn((V _self212, int _argc213, V _a215, V _a216, V _a217, V _a218, V[] _rest214) => {
MC[] _mc219 = _mc;
IC[] _ic220 = _ic;
if (_self212.IsNullish) _self212 = GlobalV;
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
bounces_92 = 0D;
InvokeC(ctx_37, "hearts", ref _mc219[30], ((V)(3D)));
InvokeC(ctx_37, "timer", ref _mc219[31], ((V)("0")), ((V)("bounce")));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "start", ctx_37, Arr(Arr(((V)("good bounce")), ((V)("good bounces")), ((V)(2D))), Arr(((V)("twirl")), ((V)("twirls")), ((V)(4D))), Arr(((V)("star")), ((V)("stars")), ((V)(2D)))));
if (Truthy(Get(YG_16, "combo"))) Invoke(Get(YG_16, "combo"), "start", ctx_37, Arr(Arr(((V)(3D)), ((V)(2D))), Arr(((V)(6D)), ((V)(4D))), Arr(((V)(10D)), ((V)(8D)))));
Call(seedStars_70, V.Undef);
started_89 = (true ? V.True : V.False);
look_59 = (GetC(GetC(ctx_37, "G", ref _ic220[31]), "_opt", ref _ic220[32]) is var _t221 && Truthy(_t221) ? _t221 : ((V)("sport")));
BOOST_60 = (SEqS(look_59, "sport") ? 2D : 1.25);
VCAP_61 = (SEqS(look_59, "sport") ? 30D : 24D);
InvokeC(me_73, "play", ref _mc219[32], ((V)("idle")));
return default;
}, 0, "start", false)).Put("down", Fn((V _self222, int _argc223, V p_229, V _a226, V _a227, V _a228, V[] _rest224) => {
if (_self222.IsNullish) _self222 = GlobalV;
Call(tap_94, V.Undef);
return default;
}, 1, "down", false)).Put("key", Fn((V _self230, int _argc231, V k_237, V dn_238, V _a235, V _a236, V[] _rest232) => {
if (_self230.IsNullish) _self230 = GlobalV;
if (Truthy((dn_238 is var _t239 && !Truthy(_t239) ? _t239 : (((SEqS(k_237, " ") || SEqS(k_237, "ArrowUp")) || SEqS(k_237, "Enter")) ? V.True : V.False)))) {
Call(tap_94, V.Undef);
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_tap", tap_94).Put("_state", Fn((V _arrowThis246, int _argc240, V _a242, V _a243, V _a244, V _a245, V[] _rest241) => {
MC[] _mc247 = _mc;
return Lit(ref _sh[27], _ln[27], ((V)(ToNum(InvokeC(((V)(cy_74)), "toFixed", ref _mc247[33], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(vy_75)), "toFixed", ref _mc247[34], ((V)(2D)))))), contact_77, ((V)(ToNum(InvokeC(Call(tToMat_93, V.Undef), "toFixed", ref _mc247[35], ((V)(2D)))))), ((V)(ToNum(InvokeC(((V)(maxH_84)), "toFixed", ref _mc247[36], ((V)(1D)))))), ((V)(twirls_82)), lastJ_91);
}, 0, "_state", true)).Put("timeUp", Fn((V _self248, int _argc249, V _a251, V _a252, V _a253, V _a254, V[] _rest250) => {
MC[] _mc255 = _mc;
if (_self248.IsNullish) _self248 = GlobalV;
InvokeC(ctx_37, "finish", ref _mc255[38], Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("Highest ").V(InvokeC(((V)(maxH_84)), "toFixed", ref _mc255[37], ((V)(1D)))).S(" m \u00b7 ").N(gotStars_90).S(" stars \u00b7 ").N(twirls_82).S(" twirls").End()))));
return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self256, int _argc257, V st_263, V _a260, V _a261, V _a262, V[] _rest258) => {
MC[] _mc264 = _mc;
if (_self256.IsNullish) _self256 = GlobalV;
InvokeC(me_73, "play", ref _mc264[39], ((V)((GeN(st_263, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self265, int _argc266, V dt_272, V t_273, V _a270, V _a271, V[] _rest267) => {
MC[] _mc280 = _mc;
IC[] _ic281 = _ic;
V E_274 = default;
V up_275 = default;
double tc_276 = 0;
Tup p_277 = default;
V hk_278 = default;
if (_self265.IsNullish) _self265 = GlobalV;
tNow_86 = t_273;
E_274 = NewObj(0).V;
if (Truthy(started_89)) {
double hgt_279 = 0;
if (LtN(contact_77, 0D)) {
vy_75 = (vy_75 - (G_45 * ToNum(dt_272)));
cy_74 = (cy_74 + (vy_75 * ToNum(dt_272)));
if (((cy_74 <= MY_44) && (vy_75 < 0D))) {
contact_77 = ((V)(0D));
vin_78 = (-vy_75);
cy_74 = MY_44;
InvokeC(SFX_21, "boing", ref _mc280[40]);
if (Truthy(tw_81)) {
tw_81 = V.Null;
wob_88 = 1D;
combo_83 = 0D;
InvokeC(ctx_37, "toast", ref _mc280[41], ((V)("Wobble!")), ((V)((ToNum(W_40) / 2D))), ((V)((ToNum(H_41) * 0.6))), ((V)("#ff7a8a")));
SetC(E_274, "spin", ((V)(0D)), ref _ic281[33]);
}
}
}
if (GeN(contact_77, 0D)) {
double CT_282 = 0;
double u_283 = 0;
contact_77 = Add(contact_77, dt_272);
CT_282 = 0.22;
u_283 = (ToNum(contact_77) / CT_282);
sag_79 = (FdLibm.Sin((Min(1D, u_283) * System.Math.PI)) * Min(0.42, (0.08 + (vin_78 * 0.035))));
cy_74 = (MY_44 - sag_79);
if ((u_283 >= 1D)) {
double mid_284 = 0;
double d_285 = 0;
double e_286 = 0;
double boost_287 = 0;
JsStrBuf j_288 = null;
mid_284 = (ToNum(t_273) - (CT_282 * 500D));
d_285 = System.Math.Abs((ToNum(tapAt_80) - mid_284));
e_286 = 0.84;
boost_287 = 0D;
j_288 = JsStrBuf.Local("");
if (NumTruthy(wob_88)) {
e_286 = 0.62;
wob_88 = 0D;
j_288.Set("wobble");
} else {
if ((d_285 < 110D)) {
e_286 = 1D;
boost_287 = (1.55 * BOOST_60);
j_288.Set("Perfect!");
perfect_87++;
combo_83++;
} else {
if ((d_285 < 210D)) {
e_286 = 1D;
boost_287 = (0.6 * BOOST_60);
j_288.Set("Good");
combo_83++;
} else {
combo_83 = 0D;
}
}
}
if (Truthy((((V)(j_288.Str)) is var _t289 && !Truthy(_t289) ? _t289 : (!string.Equals(j_288.Str, "wobble") ? V.True : V.False)))) {
Tup p_290 = default;
p_290 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(cam_76)));
InvokeC(ctx_37, "toast", ref _mc280[42], ((V)(j_288.Str)), Add(p_290.Get(0), ((V)(70D))), ((V)((ToNum(p_290.Get(1)) - 30D))), ((V)((string.Equals(j_288.Str, "Perfect!") ? "#ffe36e" : "#8fe0ff"))));
InvokeC(SFX_21, "pop", ref _mc280[43]);
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "hit", ((V)(0D)), Add(p_290.Get(0), ((V)(70D))), ((V)((ToNum(p_290.Get(1)) - 6D))));   // (2026-12-23, the user: 2 coins each, a special one 4)
if (Truthy(Get(YG_16, "combo"))) {
// (2026-12-23, the user: as Hoop Shot) the well-timed landings in a row are the combo (yard-host.js YardGames.combo): its counter, its coins
Tup p_c = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(cam_76)));
V won_c = Invoke(Get(YG_16, "combo"), "hit", p_c.Get(0), p_c.Get(1));
if (Truthy(won_c)) {
Invoke(ctx_37, "toast", ((V)(JsStrBuf.Begin().S("Combo! +").V(won_c).End())), ((V)((ToNum(W_40) * 0.8))), ((V)((ToNum(H_41) * 0.27))), ((V)("#ffd84a")));
Invoke(SFX_21, "win");
}
}
}
if (combo_83 == 0D && Truthy(Get(YG_16, "combo"))) Invoke(Get(YG_16, "combo"), "miss");
lastJ_91 = (((V)(j_288.Str)) is var _t291 && Truthy(_t291) ? _t291 : ((V)("none")));
vy_75 = Min(VCAP_61, Max(4.3, ((vin_78 * e_286) + boost_287)));
contact_77 = ((V)((-1D)));
sag_79 = 0D;
tapAt_80 = ((V)((-9D)));
bounces_92++;
InvokeC(ctx_37, "timer", ref _mc280[44], ((V)(ToStrS(((V)(bounces_92))))), ((V)("bounce")));
if (Truthy(((((bounces_92 > 1D) ? V.True : V.False) is var _t292 && !Truthy(_t292) ? _t292 : GetC(ctx_37, "playing", ref _ic281[34])) is var _t293 && !Truthy(_t293) ? _t293 : ((!(((j_288.Str).Length != 0)) || string.Equals(j_288.Str, "wobble")) ? V.True : V.False)))) {
double h_294 = 0;
h_294 = Max(0D, (ToNum((GetC(ctx_37, "heartsLeft", ref _ic281[36]).IsNullish ? ((V)(3D)) : GetC(ctx_37, "heartsLeft", ref _ic281[35]))) - 1D));
InvokeC(ctx_37, "hearts", ref _mc280[45], ((V)(h_294)));
InvokeC(SFX_21, "miss", ref _mc280[46]);
if (!(((j_288.Str).Length != 0))) {
Tup p_295 = default;
p_295 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(cam_76)));
InvokeC(ctx_37, "toast", ref _mc280[47], ((V)("Missed!")), Add(p_295.Get(0), ((V)(70D))), ((V)((ToNum(p_295.Get(1)) - 30D))), ((V)("#ff7a8a")));
}
if ((h_294 <= 0D)) {
InvokeC(ctx_37, "finish", ref _mc280[49], Lit(ref _sh[29], _ln[29], ((V)(JsStrBuf.Begin().S("Highest ").V(InvokeC(((V)(maxH_84)), "toFixed", ref _mc280[48], ((V)(1D)))).S(" m \u00b7 ").N(bounces_92).S(" bounces \u00b7 ").N(twirls_82).S(" twirls").End())), ((V)(900D))));
}
}
}
}
hgt_279 = (cy_74 - MY_44);
if ((hgt_279 > maxH_84)) {
double m_296 = 0;
maxH_84 = hgt_279;
m_296 = System.Math.Floor(maxH_84);
if ((m_296 > lastMeter_85)) {
InvokeC(ctx_37, "add", ref _mc280[50], ((V)((5D * (m_296 - lastMeter_85)))));
lastMeter_85 = m_296;
if (((m_296 % 5D) == 0D)) {
InvokeC(ctx_37, "toast", ref _mc280[51], ((V)(JsStrBuf.Begin().N(m_296).S(" m!").End())), ((V)(((ToNum(W_40) / 2D) + 120D))), ((V)((ToNum(H_41) * 0.36))), ((V)("#ffffff")));
InvokeC(SFX_21, "score", ref _mc280[52]);
}
}
}
{
foreach (V _k297 in new JsIter(stars_69)) {
V s_298 = default;
s_298 = _k297;
if ((!(Truthy(GetC(s_298, "taken", ref _ic281[37]))) && (System.Math.Abs((ToNum(GetC(s_298, "y", ref _ic281[38])) - (cy_74 + 0.45))) < 0.45))) {
Tup p_299 = default;
SetC(s_298, "taken", ((V)(1D)), ref _ic281[39]);
gotStars_90++;
p_299 = CallT(PX_46, V.Undef, GetC(s_298, "x", ref _ic281[40]), GetC(s_298, "y", ref _ic281[41]), ((V)(cam_76)));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "hit", ((V)(2D)), Add(p_299.Get(0), ((V)(40D))), p_299.Get(1));
Invoke(ctx_37, "add", ((V)((Truthy(GetC(s_298, "gold", ref _ic281[42])) ? 30D : 10D))), Add(p_299.Get(0), ((V)(40D))), p_299.Get(1), V.Null, ((V)((Truthy(GetC(s_298, "gold", ref _ic281[44])) ? "#ffcf3a" : "#ffffff"))));
Invoke(ctx_37, "burst", p_299.Get(0), p_299.Get(1), ((V)("star")), ((V)(8D)), Lit(ref _sh[30], _ln[30], ((V)(110D)), ((V)(0.6)), ((V)(0D))));
InvokeC(SFX_21, "pop", ref _mc280[53]);
InvokeC(GetC(s_298, "g", ref _ic281[45]), "setAttribute", ref _mc280[54], ((V)("opacity")), ((V)(0D)));
}
}
}
if (Truthy(tw_81)) {
double u_300 = 0;
u_300 = ((ToNum(t_273) - ToNum(GetC(tw_81, "t0", ref _ic281[46]))) / ToNum(GetC(tw_81, "d", ref _ic281[47])));
SetC(E_274, "spin", ((V)((360D * ToNum(InvokeC(YG_16, "SM", ref _mc280[55], ((V)(Min(1D, u_300)))))))), ref _ic281[48]);
if ((u_300 >= 1D)) {
double pts_301 = 0;
Tup p_302 = default;
twirls_82++;
pts_301 = (15D + Min(30D, (combo_83 * 3D)));
p_302 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((cy_74 + 0.6))), ((V)(cam_76)));
Invoke(ctx_37, "add", ((V)(pts_301)), ((V)((ToNum(p_302.Get(0)) - 80D))), p_302.Get(1), ((V)("Twirl!")), ((V)("#ff8fc8")));
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "hit", ((V)(1D)), ((V)((ToNum(p_302.Get(0)) - 80D))), ((V)((ToNum(p_302.Get(1)) + 24D))));
if (Truthy(GetC(tw_81, "q", ref _ic281[49]))) {
tw_81 = Lit(ref _sh[31], _ln[31], t_273, ((V)(520D)));
} else {
tw_81 = V.Null;
}
}
}
}
up_275 = Call(cl_18, V.Undef, ((V)((vy_75 / 10D))), ((V)((-1D))), ((V)(1D)));
if (GeN(contact_77, 0D)) {
Object_assign(E_274, Lit(ref _sh[32], _ln[32], ((V)((sag_79 * 0.9))), ((V)(10D)), ((V)(10D)), ((V)(0.3))));
} else {
Object_assign(E_274, Lit(ref _sh[33], _ln[33], Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_275, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_275, 0D) ? (40D * (-ToNum(up_275))) : 0D)))), Add(Call(lerp_19, V.Undef, ((V)(50D)), ((V)(150D)), Call(cl_18, V.Undef, up_275, ((V)(0D)), ((V)(1D)))), ((V)((LtN(up_275, 0D) ? (40D * (-ToNum(up_275))) : 0D)))), ((V)(((-0.05) * System.Math.Abs(ToNum(up_275))))), ((V)(0.6)), ((V)(((System.Math.Abs(ToNum(up_275)) < 0.3) ? 0.8 : 0.3))), ((V)((ToNum(Call(cl_18, V.Undef, up_275, ((V)(0D)), ((V)(1D)))) * 0.4))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_275)))), ((V)(0D)), ((V)(1D))))))), ((V)((2D * ToNum(Call(cl_18, V.Undef, ((V)((-ToNum(up_275)))), ((V)(0D)), ((V)(1D)))))))));
}
InvokeC(me_73, "pose", ref _mc280[56], E_274);
tc_276 = Max(0D, (cy_74 - 2.6));
cam_76 = (cam_76 + ((tc_276 - cam_76) * (1D - FdLibm.Exp(((-ToNum(dt_272)) * 7D)))));
InvokeC(world_50, "setAttribute", ref _mc280[57], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
p_277 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)(cy_74)), ((V)(cam_76)));
InvokeC(me_73, "set", ref _mc280[58], p_277.Get(0), Add(p_277.Get(1), ((V)((K_42 * 0.02)))), ((V)((1.02 * K_42))));
Call(drawTramp_66, V.Undef, ((V)(sag_79)), ((V)(0D)));
InvokeC(padF_68, "setAttribute", ref _mc280[59], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
InvokeC(padF2_67, "setAttribute", ref _mc280[60], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((cam_76 * K_42))))).S(")").End())));
hk_278 = Call(cl_18, V.Undef, ((V)((cam_76 / 35D))), ((V)(0D)), ((V)(1D)));
InvokeC(skyG_48, "setAttribute", ref _mc280[61], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(hk_278))))));
InvokeC(sky_47, "setAttribute", ref _mc280[62], ((V)("fill")), ((V)((LtN(hk_278, 0.5) ? "#8fb4ff" : "#4a3a9a"))));
InvokeC(space_49, "setAttribute", ref _mc280[63], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((cam_76 - 18D) / 15D))), ((V)(0D)), ((V)(1D)))));
InvokeC(clouds_56, "forEach", ref _mc280[65], Fn((V _arrowThis310, int _argc303, V c_309, V _a306, V _a307, V _a308, V[] _rest304) => {
MC[] _mc313 = _mc;
IC[] _ic312 = _ic;
Tup q_311 = default;
OpSetC(c_309, "x", 0, ((V)((ToNum(GetC(c_309, "v", ref _ic312[50])) * ToNum(dt_272)))), ref _ic312[51]);
if (GtN(GetC(c_309, "x", ref _ic312[52]), 2.4)) {
SetC(c_309, "x", ((V)((-2.4))), ref _ic312[53]);
}
if (LtN(GetC(c_309, "x", ref _ic312[54]), (-2.4))) {
SetC(c_309, "x", ((V)(2.4)), ref _ic312[55]);
}
q_311 = CallT(PX_46, V.Undef, GetC(c_309, "x", ref _ic312[56]), GetC(c_309, "y", ref _ic312[57]), ((V)(0D)));
InvokeC(GetC(c_309, "g", ref _ic312[59]), "setAttribute", ref _mc313[64], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_311.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_311.Get(1))).S(") scale(").V(GetC(c_309, "k", ref _ic312[58])).S(")").End())));
return default;
}, 1, "", true));
InvokeC(birds_57, "forEach", ref _mc280[67], Fn((V _arrowThis321, int _argc314, V b_320, V _a317, V _a318, V _a319, V[] _rest315) => {
MC[] _mc324 = _mc;
IC[] _ic323 = _ic;
Tup q_322 = default;
OpSetC(b_320, "x", 0, ((V)((ToNum(GetC(b_320, "v", ref _ic323[60])) * ToNum(dt_272)))), ref _ic323[61]);
if (GtN(GetC(b_320, "x", ref _ic323[62]), 2.2)) {
SetC(b_320, "x", ((V)((-2.2))), ref _ic323[63]);
}
q_322 = CallT(PX_46, V.Undef, GetC(b_320, "x", ref _ic323[64]), GetC(b_320, "y", ref _ic323[65]), ((V)(0D)));
InvokeC(GetC(b_320, "g", ref _ic323[68]), "setAttribute", ref _mc324[66], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_322.Get(0))).S(" ").V(Call(r2_20, V.Undef, Add(q_322.Get(1), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_273) / 200D))), GetC(b_320, "y", ref _ic323[66])))) * 3D)))))).S(") scale(1 ").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ToNum(t_273) / 120D))), GetC(b_320, "y", ref _ic323[67]))))))))))).S(")").End())));
return default;
}, 1, "", true));
{
Tup q_325 = default;
q_325 = CallT(PX_46, V.Undef, ((V)(((-1.2) + (FdLibm.Sin((ToNum(t_273) / 3000D)) * 0.3)))), ((V)((24D + (FdLibm.Sin((ToNum(t_273) / 1700D)) * 0.4)))), ((V)(0D)));
InvokeC(bal_58, "setAttribute", ref _mc280[68], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_325.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_325.Get(1))).S(")").End())));
}
InvokeC(stars_69, "forEach", ref _mc280[70], Fn((V _arrowThis333, int _argc326, V s_332, V _a329, V _a330, V _a331, V[] _rest327) => {
MC[] _mc336 = _mc;
IC[] _ic334 = _ic;
if (!(Truthy(GetC(s_332, "taken", ref _ic334[69])))) {
Tup q_335 = default;
q_335 = CallT(PX_46, V.Undef, GetC(s_332, "x", ref _ic334[70]), GetC(s_332, "y", ref _ic334[71]), ((V)(0D)));
InvokeC(GetC(s_332, "g", ref _ic334[74]), "setAttribute", ref _mc336[69], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, q_335.Get(0))).S(" ").V(Call(r2_20, V.Undef, q_335.Get(1))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(t_273) / 400D))), GetC(s_332, "y", ref _ic334[72])))) * 12D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ToNum(t_273) / 250D))), GetC(s_332, "y", ref _ic334[73])))))))))).S(")").End())));
}
return default;
}, 1, "", true));
if (!(Truthy(GetC(api_95, "_ru", ref _ic281[75])))) {
SetC(api_95, "_ru", ((V)(1D)), ref _ic281[76]);
{
double m_337 = 0;
m_337 = 1D;
while (true) {
if (!((m_337 <= 60D))) break;
Tup q_339 = default;
q_339 = CallT(PX_46, V.Undef, ((V)(1.5)), ((V)((MY_44 + m_337))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((ToNum(W_40) - (NumTruthy((m_337 % 5D)) ? 10D : 18D)))))).S(" ").V(Call(r2_20, V.Undef, q_339.Get(1))).S("H").V(W_40).End())), ((V)("#ffffff")), ((V)((NumTruthy((m_337 % 5D)) ? 1.5 : 2.5))), ((V)(0.8))), ruler_53);
if (((m_337 % 5D) == 0D)) {
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[35], _ln[35], ((V)((ToNum(W_40) - 22D))), Call(r2_20, V.Undef, Add(q_339.Get(1), ((V)(4D)))), ((V)("end")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffffff"))), ruler_53), "textContent", ((V)(JsStrBuf.Begin().N(m_337).S(" m").End())), ref _ic281[77]);
}
m_337++;
}
}
}
SetC(recLine_72, "innerHTML", ((V)("")), ref _ic281[78]);
if ((maxH_84 > 1D)) {
Tup q_340 = default;
q_340 = CallT(PX_46, V.Undef, ((V)(0D)), ((V)((MY_44 + maxH_84))), ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[36], _ln[36], ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, q_340.Get(1))).S("H").V(W_40).End())), ((V)("#ffcf3a")), ((V)(2D)), ((V)("6 6")), ((V)(0.8))), recLine_72);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[37], _ln[37], ((V)(8D)), Call(r2_20, V.Undef, ((V)((ToNum(q_340.Get(1)) - 5D)))), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#ffcf3a"))), recLine_72), "textContent", ((V)(JsStrBuf.Begin().V(InvokeC(((V)(maxH_84)), "toFixed", ref _mc280[71], ((V)(1D)))).S(" m").End())), ref _ic281[79]);
}
return default;
}, 2, "update", false)).V;
Call(drawTramp_66, V.Undef, ((V)(0D)), ((V)(0D)));
InvokeC(me_73, "set", ref _mc173[72], ((V)((ToNum(W_40) / 2D))), CallT(PX_46, V.Undef, ((V)(0D)), ((V)(MY_44)), ((V)(0D))).Get(1), ((V)((1.02 * K_42))));
Call(seedStars_70, V.Undef);
return api_95;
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
