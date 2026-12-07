// yg-climb.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_climb_js
    {


        static readonly IC[] _ic = new IC[242];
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
V SM_20 = default;
V r2_21 = default;
V SFX_22 = default;
V ICON_23 = default;
double VIEW_24 = 0;
double AT_25 = 0;
double RB_26 = 0;
double RR_27 = 0;
double G_28 = 0;
Tup GAP_29 = default;
double APEX_30 = 0;
double GROUND_31 = 0;
double EASE_32 = 0;
double SLIDE_33 = 0;
double COIN_34 = 0;
V rand_35 = default;
V K_36 = default;
V L_37 = default;
V at_38 = default;
V af_39 = default;
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t40 = YG_16;
if (_t40.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t40));
{ V _t41 = Get(_t40, "S");
S_17 = _t41; }
{ V _t42 = Get(_t40, "cl");
cl_18 = _t42; }
{ V _t43 = Get(_t40, "lerp");
lerp_19 = _t43; }
{ V _t44 = Get(_t40, "SM");
SM_20 = _t44; }
{ V _t45 = Get(_t40, "r2");
r2_21 = _t45; }
{ V _t46 = Get(_t40, "SFX");
SFX_22 = _t46; } }
ICON_23 = ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#bfe6ff\"/><rect y=\"74\" width=\"120\" height=\"10\" fill=\"#9fdc6e\"/>").S("<g transform=\"translate(34 58)\"><rect x=\"-17\" y=\"-16\" width=\"34\" height=\"19\" rx=\"2\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"1.6\"/><path d=\"M-11 0A11 3 0 0 1 11 0\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"2\"/><path d=\"M-11 0L-6 9M0 0V9M11 0L6 9\" stroke=\"#fff\" stroke-width=\"1\"/><path d=\"M-11 0A11 3 0 0 0 11 0\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/></g>").S("<g transform=\"translate(84 32)\"><rect x=\"-17\" y=\"-16\" width=\"34\" height=\"19\" rx=\"2\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"1.6\"/><path d=\"M-11 0A11 3 0 0 1 11 0\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"2\"/><path d=\"M-11 0L-6 9M0 0V9M11 0L6 9\" stroke=\"#fff\" stroke-width=\"1\"/><path d=\"M-11 0A11 3 0 0 0 11 0\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.4\"/></g>").S("<circle cx=\"84\" cy=\"22\" r=\"6\" fill=\"#e8332e\" stroke=\"#3d1268\" stroke-width=\"1\"/><circle cx=\"84\" cy=\"22\" r=\"4\" fill=\"#fff\"/><circle cx=\"84\" cy=\"22\" r=\"2.4\" fill=\"#e8332e\"/>").S("<path d=\"M36 52Q52 0 80 20\" fill=\"none\" stroke=\"#fff\" stroke-width=\"2\" stroke-dasharray=\"1 5\" stroke-linecap=\"round\"/><circle cx=\"36\" cy=\"54\" r=\"5.5\" fill=\"#f07a2e\"/><path d=\"M30.5 54H41.5M36 48.5V59.5\" stroke=\"#7a3410\" stroke-width=\"1\"/>").S("<circle cx=\"14\" cy=\"14\" r=\"5\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"1.4\"/><circle cx=\"25\" cy=\"10\" r=\"4\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"1.2\"/></svg>").End()));
VIEW_24 = 380D;
AT_25 = 0.62;
RB_26 = 12D;
RR_27 = 30D;
G_28 = 980D;
GAP_29 = new Tup(((V)(65D)), ((V)(95D)));
APEX_30 = 60D;
GROUND_31 = 450D;
EASE_32 = 0.8;
SLIDE_33 = 11D;
COIN_34 = 2D;
rand_35 = Fn((V _arrowThis55, int _argc47, V a_53, V b_54, V _a51, V _a52, V[] _rest48) => {
return Add(a_53, ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[2])) * (ToNum(b_54) - ToNum(a_53))))));
}, 2, "", true);
K_36 = GetC(YG_16, "POSTER_KIT", ref _ic[3]);
if (Truthy(K_36)) {
Set(Set(YG_16, "POSTER", (GetC(YG_16, "POSTER", ref _ic[8]) is var _t117 && Truthy(_t117) ? _t117 : NewObj(0).V)), "climb", Fn((V _arrowThis64, int _argc56, V u_62, V c_63, V _a60, V _a61, V[] _rest57) => {
V f_65 = default;
V lg_66 = default;
V rg_67 = default;
V spark_68 = default;
V cloud_69 = default;
V logo_70 = default;
V stk_71 = default;
V wrapL_72 = default;
V backdrop_73 = default;
V L_74 = default;
V defs_75 = default;
V hoop_76 = default;
JsStrBuf b_77 = null;
{ V _t78 = K_36;
if (_t78.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t78));
{ V _t79 = Get(_t78, "f");
f_65 = _t79; }
{ V _t80 = Get(_t78, "lg");
lg_66 = _t80; }
{ V _t81 = Get(_t78, "rg");
rg_67 = _t81; }
{ V _t82 = Get(_t78, "spark");
spark_68 = _t82; }
{ V _t83 = Get(_t78, "cloud");
cloud_69 = _t83; }
{ V _t84 = Get(_t78, "logo");
logo_70 = _t84; }
{ V _t85 = Get(_t78, "stk");
stk_71 = _t85; }
{ V _t86 = Get(_t78, "wrapL");
wrapL_72 = _t86; }
{ V _t87 = Get(_t78, "backdrop");
backdrop_73 = _t87; } }
L_74 = Call(logo_70, V.Undef, u_62, Arr(((V)("HOOP CLIMB"))), ((V)(200D)), ((V)(62D)), NewObj(7).Put("size", ((V)(50D))).Put("top", ((V)("#ffffff"))).Put("bot", ((V)("#9fe0ff"))).Put("hi", ((V)("#ffffff"))).Put("ink", ((V)("#123a7a"))).Put("shade", ((V)("#0a2050"))).Put("rot", ((V)((-4D)))).V);
defs_75 = Add(Add(Add(GetC(L_74, "defs", ref _ic[4]), Call(lg_66, V.Undef, ((V)(JsStrBuf.Begin().V(u_62).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3aa4f4"))), Arr(((V)(0.6)), ((V)("#a6dcff"))), Arr(((V)(1D)), ((V)("#e8f7ff")))))), Call(lg_66, V.Undef, ((V)(JsStrBuf.Begin().V(u_62).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(rg_67, V.Undef, ((V)(JsStrBuf.Begin().V(u_62).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f"))))));
hoop_76 = Fn((V _arrowThis97, int _argc88, V x_94, V y_95, V k_96, V _a93, V[] _rest89) => {
JsStrBuf net_98 = null;
double R_99 = 0;
net_98 = JsStrBuf.Local("");
R_99 = (30D * ToNum(k_96));
{
double i_100 = 0;
i_100 = 0D;
while (true) {
if (!((i_100 <= 6D))) break;
double t_102 = 0;
t_102 = (i_100 / 6D);
net_98.S("M").V(Call(f_65, V.Undef, ((V)(((ToNum(x_94) - R_99) + ((2D * R_99) * t_102)))))).S(" ").V(Call(f_65, V.Undef, y_95)).S("L").V(Call(f_65, V.Undef, ((V)(((ToNum(x_94) - (R_99 * 0.58)) + (((2D * R_99) * 0.58) * t_102)))))).S(" ").V(Call(f_65, V.Undef, Add(y_95, ((V)((R_99 * 1.15))))));
i_100++;
}
}
net_98.S("M").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - (R_99 * 0.86)))))).S(" ").V(Call(f_65, V.Undef, Add(y_95, ((V)((R_99 * 0.38)))))).S("H").V(Call(f_65, V.Undef, Add(x_94, ((V)((R_99 * 0.86)))))).S("M").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - (R_99 * 0.72)))))).S(" ").V(Call(f_65, V.Undef, Add(y_95, ((V)((R_99 * 0.77)))))).S("H").V(Call(f_65, V.Undef, Add(x_94, ((V)((R_99 * 0.72))))));
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - (48D * ToNum(k_96))))))).S("\" y=\"").V(Call(f_65, V.Undef, ((V)((ToNum(y_95) - (46D * ToNum(k_96))))))).S("\" width=\"").V(Call(f_65, V.Undef, ((V)((96D * ToNum(k_96)))))).S("\" height=\"").V(Call(f_65, V.Undef, ((V)((56D * ToNum(k_96)))))).S("\" rx=\"").V(Call(f_65, V.Undef, ((V)((4D * ToNum(k_96)))))).S("\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"").V(Call(f_65, V.Undef, ((V)((3D * ToNum(k_96)))))).S("\"/><rect x=\"").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - (15D * ToNum(k_96))))))).S("\" y=\"").V(Call(f_65, V.Undef, ((V)((ToNum(y_95) - (26D * ToNum(k_96))))))).S("\" width=\"").V(Call(f_65, V.Undef, ((V)((30D * ToNum(k_96)))))).S("\" height=\"").V(Call(f_65, V.Undef, ((V)((22D * ToNum(k_96)))))).S("\" fill=\"none\" stroke=\"#e8473a\" stroke-width=\"").V(Call(f_65, V.Undef, ((V)((2.4 * ToNum(k_96)))))).S("\"/>").S("<path d=\"M").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - R_99))))).S(" ").V(Call(f_65, V.Undef, y_95)).S("A").V(Call(f_65, V.Undef, ((V)(R_99)))).S(" ").V(Call(f_65, V.Undef, ((V)((R_99 * 0.24))))).S(" 0 0 1 ").V(Call(f_65, V.Undef, Add(x_94, ((V)(R_99))))).S(" ").V(Call(f_65, V.Undef, y_95)).S("\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"").V(Call(f_65, V.Undef, ((V)((5D * ToNum(k_96)))))).S("\"/><path d=\"").S(net_98.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f_65, V.Undef, ((V)((2D * ToNum(k_96)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(f_65, V.Undef, ((V)((ToNum(x_94) - R_99))))).S(" ").V(Call(f_65, V.Undef, y_95)).S("A").V(Call(f_65, V.Undef, ((V)(R_99)))).S(" ").V(Call(f_65, V.Undef, ((V)((R_99 * 0.24))))).S(" 0 0 0 ").V(Call(f_65, V.Undef, Add(x_94, ((V)(R_99))))).S(" ").V(Call(f_65, V.Undef, y_95)).S("\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"").V(Call(f_65, V.Undef, ((V)((6D * ToNum(k_96)))))).S("\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "", true);
b_77 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_62).S("sk)\"/>").V(Call(cloud_69, V.Undef, ((V)(70D)), ((V)(150D)), ((V)(0.8)), ((V)(0.8)))).V(Call(cloud_69, V.Undef, ((V)(330D)), ((V)(210D)), ((V)(0.6)), ((V)(0.7)))).V(Call(cloud_69, V.Undef, ((V)(620D)), ((V)(90D)), ((V)(0.9)), ((V)(0.8)))).V(Call(cloud_69, V.Undef, ((V)(250D)), ((V)(40D)), ((V)(0.5)), ((V)(0.6)))).End());
b_77.V(Call(backdrop_73, V.Undef, ((V)(318D)), Arr(((V)("#57a854")), ((V)("#7cc46a"))), ((V)(1D)))).S("<rect y=\"318\" width=\"780\" height=\"42\" fill=\"url(#").V(u_62).S("gr)\"/>");
b_77.V(Add(Add(Call(hoop_76, V.Undef, ((V)(300D)), ((V)(262D)), ((V)(1.1))), Call(hoop_76, V.Undef, ((V)(120D)), ((V)(170D)), ((V)(1D)))), Call(hoop_76, V.Undef, ((V)(372D)), ((V)(112D)), ((V)(0.92)))));
b_77.S("<path d=\"M300 250Q306 40 374 90\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_77.S("<g transform=\"translate(374 92)\"><circle r=\"16\" fill=\"#e8332e\" stroke=\"#3d1268\" stroke-width=\"3\"/><circle r=\"11.8\" fill=\"#ffffff\"/><circle r=\"7.7\" fill=\"#e8332e\"/><circle r=\"3.5\" fill=\"#ffffff\"/><circle r=\"1.6\" fill=\"#e8332e\"/></g>");
b_77.S("<g transform=\"translate(352 66) rotate(-20)\"><circle r=\"17\" fill=\"url(#").V(u_62).S("bl)\"/><path d=\"M-17 0H17M0 -17V17M-12 -12Q0 0 -12 12M12 -12Q0 0 12 12\" stroke=\"#6e2c0c\" stroke-width=\"2\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-6\" cy=\"-7\" rx=\"6\" ry=\"3.6\" fill=\"#ffffff\" opacity=\"0.35\"/></g>");
InvokeC(Arr(Arr(((V)(160D)), ((V)(128D)), ((V)(11D))), Arr(((V)(186D)), ((V)(112D)), ((V)(9D))), Arr(((V)(92D)), ((V)(120D)), ((V)(8D)))), "forEach", ref _ic[5], Fn((V _arrowThis116, int _argc103, V _a105, V _a106, V _a107, V _a108, V[] _rest104) => {
V x_111 = default;
V y_113 = default;
V r_115 = default;
{ V _t109 = ListOf(_a105);
{ V _t110 = GetIdx(_t109, 0D);
x_111 = _t110; }
{ V _t112 = GetIdx(_t109, 1D);
y_113 = _t112; }
{ V _t114 = GetIdx(_t109, 2D);
r_115 = _t114; }
}
b_77.S("<g transform=\"translate(").V(x_111).S(" ").V(y_113).S(")\"><circle r=\"").V(r_115).S("\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"2.4\"/><circle r=\"").V(Call(f_65, V.Undef, ((V)((ToNum(r_115) * 0.6))))).S("\" fill=\"none\" stroke=\"#f2b42a\" stroke-width=\"1.8\"/></g>");
return default;
}, 1, "", true));
b_77.S("<ellipse cx=\"96\" cy=\"340\" rx=\"50\" ry=\"9\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_71, V.Undef, u_62, GetC(c_63, "src", ref _ic[6]), ((V)(96D)), ((V)(344D)), ((V)(136D)), ((V)(2D)), (false ? V.True : V.False), NewObj(8).Put("armL", ((V)(150D))).Put("armR", ((V)(60D))).Put("pitch", ((V)(1.3))).Put("ly", ((V)((-1D)))).Put("lx", ((V)(0.8))).Put("open", ((V)(0.5))).Put("smile", ((V)(0.5))).Put("hap", ((V)(1D))).V));
b_77.V(Add(Add(Call(spark_68, V.Undef, ((V)(404D)), ((V)(56D)), ((V)(7D)), ((V)("#fff6c8"))), Call(spark_68, V.Undef, ((V)(208D)), ((V)(150D)), ((V)(6D)), ((V)("#ffffff")))), Call(spark_68, V.Undef, ((V)(270D)), ((V)(120D)), ((V)(5D)), ((V)("#ffffff")))));
return Call(wrapL_72, V.Undef, u_62, defs_75, ((V)(JsStrBuf.Begin().S(b_77.Str).V(GetC(L_74, "body", ref _ic[7])).End())));
return default;
}, 2, "", true));
}
InvokeC(YG_16, "add", ref _ic[234], NewObj(10).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self118, int _argc119, V ctx_125, V _a122, V _a123, V _a124, V[] _rest120) => {
V bg_126 = default;
V fg_127 = default;
V W_128 = default;
V H_129 = default;
double s_130 = 0;
double LW_131 = 0;
double VH_132 = 0;
V X_133 = default;
double cam_134 = 0;
V Yy_135 = default;
double CT_136 = 0;
V clouds_137 = default;
V yard_138 = default;
V hoopsB_139 = default;
V tgt_140 = default;
V shK_141 = default;
V slotA_142 = default;
V hoopsF_143 = default;
V slotB_144 = default;
V coinsL_145 = default;
V tSh_146 = default;
V tRed_147 = default;
V tGold_148 = default;
V ballB_149 = default;
V ballS_150 = default;
double R0_151 = 0;
V ballIn_152 = default;
V me_153 = default;
double KXc_154 = 0;
double KSZ_155 = 0;
V hoops_156 = default;
V made_157 = default;
V cur_158 = default;
V coins_159 = default;
V fly_160 = default;
V climbed_161 = default;
V swishes_162 = default;
V dead_163 = default;
V touched_164 = default;
V t_165 = default;
V cheerT_166 = default;
V launched_167 = default;
V acc_168 = default;
V b_169 = default;
V mk_170 = default;
V settled_171 = default;
V fly2_172 = default;
V live_173 = default;
V netD_174 = default;
V drawHoop_175 = default;
V mkHoop_176 = default;
V dropHoop_177 = default;
V addHoops_178 = default;
V next_179 = default;
V range_180 = default;
V speed_181 = default;
V newMarker_182 = default;
V pill_183 = default;
V pillXY_184 = default;
V down_185 = default;
V step_186 = default;
V land_187 = default;
V spawnCoins_188 = default;
V die_189 = default;
V view_190 = default;
V reset_191 = default;
V api_192 = default;
if (_self118.IsNullish) _self118 = GlobalV;
netD_174 = Fn((V _self193, int _argc194, V o_200, V _a197, V _a198, V _a199, V[] _rest195) => {
double R_201 = 0;
V sw_202 = default;
double d_203 = 0;
double bw_204 = 0;
JsStrBuf p_205 = null;
if (_self193.IsNullish) _self193 = GlobalV;
R_201 = RR_27;
sw_202 = GetC(o_200, "sway", ref _ic[9]);
d_203 = ((R_201 * 1.15) * (1D + (ToNum(sw_202) * 0.25)));
bw_204 = ((R_201 * 0.58) * (1D - (ToNum(sw_202) * 0.15)));
p_205 = JsStrBuf.Local("");
{
double i_206 = 0;
i_206 = 0D;
while (true) {
if (!((i_206 <= 6D))) break;
double u_208 = 0;
u_208 = (i_206 / 6D);
p_205.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_201) + ((2D * R_201) * u_208)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_204) + ((2D * bw_204) * u_208)) + ((ToNum(sw_202) * R_201) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_203))));
i_206++;
}
}
{
double j_209 = 0;
j_209 = 1D;
while (true) {
if (!((j_209 <= 2D))) break;
double f_211 = 0;
V w_212 = default;
f_211 = (j_209 / 3D);
w_212 = Call(lerp_19, V.Undef, ((V)(R_201)), ((V)(bw_204)), ((V)(f_211)));
p_205.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_212)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_203 * f_211))))).S("L").V(Call(r2_21, V.Undef, w_212)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_203 * f_211)))));
j_209++;
}
}
return ((V)(p_205.Str));
return default;
}, 1, "netD", false);
drawHoop_175 = Fn((V _self213, int _argc214, V o_220, V _a217, V _a218, V _a219, V[] _rest215) => {
V g_221 = default;
V ry_222 = default;
V f_223 = default;
if (_self213.IsNullish) _self213 = GlobalV;
g_221 = Set(o_220, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_139));
ry_222 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
Call(S_17, V.Undef, ((V)("rect")), NewObj(9).Put("x", ((V)((-48D)))).Put("y", ((V)((-46D)))).Put("width", ((V)(96D))).Put("height", ((V)(56D))).Put("rx", ((V)(4D))).Put("fill", ((V)("#f7fbff"))).Put("fill-opacity", ((V)(0.94))).Put("stroke", ((V)("#e8473a"))).Put("stroke-width", ((V)(2.6))).V, g_221);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", ((V)((-15D)))).Put("y", ((V)((-27D)))).Put("width", ((V)(30D))).Put("height", ((V)(22D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e8473a"))).Put("stroke-width", ((V)(2D))).V, g_221);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-6D)))).Put("y", ((V)((-5D)))).Put("width", ((V)(12D))).Put("height", ((V)(5D))).Put("fill", ((V)("#3a3340"))).V, g_221);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_222).S(" 0 0 1 ").N(RR_27).S(" 0").End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c85a1c"))).Put("stroke-width", ((V)(4.8))).Put("stroke-linecap", ((V)("round"))).V, g_221);
f_223 = Set(o_220, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_143));
Set(o_220, "net", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", Call(netD_174, V.Undef, o_220)).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-opacity", ((V)(0.95))).Put("stroke-width", ((V)(1.8))).Put("stroke-linecap", ((V)("round"))).V, f_223));
Set(o_220, "netSw", ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_222).S(" 0 0 0 ").N(RR_27).S(" 0").End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#f07a2e"))).Put("stroke-width", ((V)(5.4))).Put("stroke-linecap", ((V)("round"))).V, f_223);
return default;
}, 1, "drawHoop", false);
addHoops_178 = Fn((V _self224, int _argc225, V _a227, V _a228, V _a229, V _a230, V[] _rest226) => {
if (_self224.IsNullish) _self224 = GlobalV;
while (LtN(GetC(InvokeC(hoops_156, "filter", ref _ic[12], Fn((V _arrowThis238, int _argc231, V h_237, V _a234, V _a235, V _a236, V[] _rest232) => {
return (Lt(GetC(h_237, "y", ref _ic[10]), GetC(cur_158, "y", ref _ic[11])) ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[13]), 2D)) {
V p_239 = default;
double n_240 = 0;
double c_241 = 0;
V x_242 = default;
double vx_243 = 0;
p_239 = GetIdx(hoops_156, (ToNum(GetC(hoops_156, "length", ref _ic[14])) - 1D));
n_240 = PostInc(ref made_157, 1D);
c_241 = (LW_131 / 2D);
x_242 = Call(cl_18, V.Undef, (LtN(GetC(p_239, "x", ref _ic[15]), c_241) ? Add(((V)(c_241)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_241 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_131 - RR_27) - 20D))));
vx_243 = ((n_240 >= SLIDE_33) ? ((LtN(InvokeC(G("Math"), "random", ref _ic[16]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_240 - SLIDE_33)))))))) : 0D);
InvokeC(hoops_156, "push", ref _ic[18], Call(mkHoop_176, V.Undef, x_242, ((V)((ToNum(GetC(p_239, "y", ref _ic[17])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_243))));
}
return default;
}, 0, "addHoops", false);
newMarker_182 = Fn((V _self244, int _argc245, V _a247, V _a248, V _a249, V _a250, V[] _rest246) => {
V lo_251 = default;
V hi_252 = default;
V o_253 = default;
V right_254 = default;
if (_self244.IsNullish) _self244 = GlobalV;
{ Tup _t255 = CallT(range_180, V.Undef).Listed();
lo_251 = _t255.Get(0);
hi_252 = _t255.Get(1);
}
o_253 = Call(next_179, V.Undef);
right_254 = ((!(Truthy(o_253)) || GeN(GetC(o_253, "x", ref _ic[19]), (LW_131 / 2D))) ? V.True : V.False);
mk_170 = NewObj(4).Put("x", (Truthy(right_254) ? hi_252 : lo_251)).Put("dir", ((V)((Truthy(right_254) ? (-1D) : 1D)))).Put("stop", (false ? V.True : V.False)).Put("t", ((V)(0D))).V;
return default;
}, 0, "newMarker", false);
pill_183 = Fn((V _self256, int _argc257, V _a259, V _a260, V _a261, V _a262, V[] _rest258) => {
if (_self256.IsNullish) _self256 = GlobalV;
InvokeC(ctx_125, "timer", ref _ic[20], ((V)(JsStrBuf.Begin().S("Hoops ").V(climbed_161).End())));
return default;
}, 0, "pill", false);
pillXY_184 = FnTup((V _self263, int _argc264, V _a266, V _a267, V _a268, V _a269, V[] _rest265) => {
if (_self263.IsNullish) _self263 = GlobalV;
try {
V st_270 = default;
V p_271 = default;
V r_272 = default;
V R_273 = default;
st_270 = GetC(fg_127, "parentNode", ref _ic[21]);
p_271 = InvokeC(st_270, "querySelector", ref _ic[22], ((V)(".yg-score")));
r_272 = (p_271 is var _t274 && !Truthy(_t274) ? _t274 : InvokeC(p_271, "getBoundingClientRect", ref _ic[23]));
R_273 = InvokeC(st_270, "getBoundingClientRect", ref _ic[24]);
if (Truthy(((r_272 is var _t275 && !Truthy(_t275) ? _t275 : (GtN(GetC(r_272, "width", ref _ic[25]), 0D) ? V.True : V.False)) is var _t276 && !Truthy(_t276) ? _t276 : (GtN(GetC(R_273, "width", ref _ic[26]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_272, "left", ref _ic[27]), ((V)((ToNum(GetC(r_272, "width", ref _ic[28])) / 2D))))) - ToNum(GetC(R_273, "left", ref _ic[29]))) / ToNum(GetC(R_273, "width", ref _ic[30]))) * ToNum(W_128)))), ((V)((((ToNum(Add(GetC(r_272, "top", ref _ic[31]), ((V)((ToNum(GetC(r_272, "height", ref _ic[32])) / 2D))))) - ToNum(GetC(R_273, "top", ref _ic[33]))) / ToNum(GetC(R_273, "height", ref _ic[34]))) * ToNum(H_129)))));
}
} catch (System.Exception _ex277) {
V e_278 = default;
e_278 = Caught(_ex277);

}
return new Tup(((V)((ToNum(W_128) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_185 = Fn((V _self279, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
V o_286 = default;
V tx_287 = default;
V ty_288 = default;
double top_289 = 0;
double vy_290 = 0;
double T_291 = 0;
if (_self279.IsNullish) _self279 = GlobalV;
o_286 = Call(next_179, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_125, "playing", ref _ic[35]))) ? V.True : V.False) is var _t292 && Truthy(_t292) ? _t292 : fly_160) is var _t293 && Truthy(_t293) ? _t293 : dead_163) is var _t294 && Truthy(_t294) ? _t294 : (!(Truthy(o_286)) ? V.True : V.False)))) {
return default;
}
tx_287 = GetC(mk_170, "x", ref _ic[36]);
ty_288 = GetC(o_286, "y", ref _ic[37]);
top_289 = (Min(ToNum(GetC(b_169, "y", ref _ic[38])), ToNum(ty_288)) - APEX_30);
vy_290 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_169, "y", ref _ic[39])) - top_289))));
T_291 = (((-vy_290) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_288) - top_289)) / G_28)));
Object_assign(b_169, NewObj(3).Put("vx", ((V)((((ToNum(tx_287) - ToNum(GetC(b_169, "x", ref _ic[40]))) / T_291) * (1D + EASE_32))))).Put("vy", ((V)(vy_290))).Put("k", NewObj(4).Put("x0", GetC(b_169, "x", ref _ic[41])).Put("D", ((V)((ToNum(tx_287) - ToNum(GetC(b_169, "x", ref _ic[42])))))).Put("T", ((V)(T_291))).Put("t", ((V)(0D))).V).V);
Object_assign(mk_170, NewObj(3).Put("stop", (true ? V.True : V.False)).Put("y", ty_288).Put("t", ((V)(0D))).V);
fly_160 = (true ? V.True : V.False);
touched_164 = (false ? V.True : V.False);
if (!(Truthy(launched_167))) {
InvokeC(ctx_125, "hint", ref _ic[43], ((V)("")));
}
launched_167 = (true ? V.True : V.False);
acc_168 = ((V)(0D));
InvokeC(SFX_22, "tap", ref _ic[44]);
return default;
}, 0, "down", false);
step_186 = Fn((V _self295, int _argc296, V h_302, V _a299, V _a300, V _a301, V[] _rest297) => {
double r_303 = 0;
V py_304 = default;
V k_305 = default;
if (_self295.IsNullish) _self295 = GlobalV;
r_303 = RB_26;
py_304 = GetC(b_169, "y", ref _ic[45]);
k_305 = GetC(b_169, "k", ref _ic[46]);
OpSet(b_169, "vy", 0, ((V)((G_28 * ToNum(h_302)))));
OpSet(b_169, "y", 0, ((V)((ToNum(GetC(b_169, "vy", ref _ic[47])) * ToNum(h_302)))));
if (Truthy((k_305 is var _t306 && !Truthy(_t306) ? _t306 : (Lt(OpSet(k_305, "t", 0, h_302), GetC(k_305, "T", ref _ic[48])) ? V.True : V.False)))) {
double u_307 = 0;
u_307 = (ToNum(GetC(k_305, "t", ref _ic[49])) / ToNum(GetC(k_305, "T", ref _ic[50])));
Set(b_169, "x", Add(GetC(k_305, "x0", ref _ic[51]), ((V)((ToNum(GetC(k_305, "D", ref _ic[52])) * (((1D - EASE_32) * u_307) + (EASE_32 * (1D - ((1D - u_307) * (1D - u_307))))))))));
Set(b_169, "vx", ((V)(((ToNum(GetC(k_305, "D", ref _ic[53])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_307)))) / ToNum(GetC(k_305, "T", ref _ic[54]))))));
} else {
Set(b_169, "k", V.Null);
OpSet(b_169, "x", 0, ((V)((ToNum(GetC(b_169, "vx", ref _ic[55])) * ToNum(h_302)))));
}
OpSet(b_169, "rot", 0, ((V)(((ToNum(GetC(b_169, "vx", ref _ic[56])) * ToNum(h_302)) / r_303))));
if (LtN(GetC(b_169, "x", ref _ic[57]), r_303)) {
Set(b_169, "k", V.Null);
Set(b_169, "x", ((V)(r_303)));
Set(b_169, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_169, "vx", ref _ic[58]))) * 0.75))));
touched_164 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _ic[59]);
}
if (GtN(GetC(b_169, "x", ref _ic[60]), (LW_131 - r_303))) {
Set(b_169, "k", V.Null);
Set(b_169, "x", ((V)((LW_131 - r_303))));
Set(b_169, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_169, "vx", ref _ic[61])))) * 0.75))));
touched_164 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _ic[62]);
}
{
foreach (V _k308 in new JsIter(hoops_156)) {
V o_309 = default;
o_309 = _k308;
if ((System.Math.Abs((ToNum(GetC(o_309, "y", ref _ic[63])) - ToNum(GetC(b_169, "y", ref _ic[64])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_169, "k", ref _ic[65]) is var _t310 && !Truthy(_t310) ? _t310 : (LtN(GetC(b_169, "vy", ref _ic[66]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k311 in new JsIter(Arr(((V)((ToNum(GetC(o_309, "x", ref _ic[67])) - RR_27))), Add(GetC(o_309, "x", ref _ic[68]), ((V)(RR_27)))))) {
V ex_312 = default;
ex_312 = _k311;
double nx_313 = 0;
double ny_314 = 0;
double d_315 = 0;
double m_316 = 0;
nx_313 = (ToNum(GetC(b_169, "x", ref _ic[69])) - ToNum(ex_312));
ny_314 = (ToNum(GetC(b_169, "y", ref _ic[70])) - ToNum(GetC(o_309, "y", ref _ic[71])));
d_315 = Hypot(nx_313, ny_314);
m_316 = (r_303 + 3D);
if (((d_315 < m_316) && (d_315 > 0.000001))) {
double vn_317 = 0;
nx_313 = (nx_313 / d_315);
ny_314 = (ny_314 / d_315);
Set(b_169, "k", V.Null);
OpSet(b_169, "x", 0, ((V)((nx_313 * (m_316 - d_315)))));
OpSet(b_169, "y", 0, ((V)((ny_314 * (m_316 - d_315)))));
vn_317 = ((ToNum(GetC(b_169, "vx", ref _ic[72])) * nx_313) + (ToNum(GetC(b_169, "vy", ref _ic[73])) * ny_314));
if ((vn_317 < 0D)) {
OpSet(b_169, "vx", 1, ((V)(((1.55 * vn_317) * nx_313))));
OpSet(b_169, "vy", 1, ((V)(((1.55 * vn_317) * ny_314))));
touched_164 = (true ? V.True : V.False);
if (((-vn_317) > 80D)) {
InvokeC(SFX_22, "clang", ref _ic[74]);
}
}
}
}
}
if ((((Lt(py_304, GetC(o_309, "y", ref _ic[75])) && Ge(GetC(b_169, "y", ref _ic[76]), GetC(o_309, "y", ref _ic[77]))) && GtN(GetC(b_169, "vy", ref _ic[78]), 0D)) && (System.Math.Abs((ToNum(GetC(b_169, "x", ref _ic[79])) - ToNum(GetC(o_309, "x", ref _ic[80])))) < (RR_27 - 3D)))) {
Call(land_187, V.Undef, o_309);
return default;
}
}
}
if (GtN(GetC(b_169, "y", ref _ic[81]), ((cam_134 + VH_132) + 60D))) {
Call(die_189, V.Undef);
}
return default;
}, 1, "step", false);
land_187 = Fn((V _self318, int _argc319, V o_325, V _a322, V _a323, V _a324, V[] _rest320) => {
V swish_326 = default;
V sx_327 = default;
V sy_328 = default;
V keep_329 = default;
if (_self318.IsNullish) _self318 = GlobalV;
fly_160 = (false ? V.True : V.False);
Set(o_325, "sway", ((V)(1D)));
if ((SEq(o_325, cur_158) || Gt(GetC(o_325, "y", ref _ic[82]), GetC(cur_158, "y", ref _ic[83])))) {
cur_158 = o_325;
Call(newMarker_182, V.Undef);
return default;
}
swish_326 = (!(Truthy(touched_164)) ? V.True : V.False);
sx_327 = Call(X_133, V.Undef, GetC(o_325, "x", ref _ic[84]));
sy_328 = Call(Yy_135, V.Undef, GetC(o_325, "y", ref _ic[85]));
coins_159 = Add(coins_159, ((V)(COIN_34)));
PostInc(ref climbed_161, 1D);
cur_158 = o_325;
cheerT_166 = t_165;
if (Truthy(swish_326)) {
PostInc(ref swishes_162, 1D);
}
InvokeC(ctx_125, "toast", ref _ic[86], ((V)((Truthy(swish_326) ? "Swish!" : "Nice!"))), sx_327, ((V)((ToNum(sy_328) - 34D))), ((V)((Truthy(swish_326) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_188, V.Undef, sx_327, sy_328, ((V)(COIN_34)));
if (Truthy(swish_326)) {
Invoke(ctx_125, "burst", sx_327, sy_328, ((V)("star")), ((V)(8D)), NewObj(3).Put("v", ((V)(100D))).Put("life", ((V)(0.5))).Put("g", ((V)(160D))).V);
}
InvokeC(SFX_22, "swish", ref _ic[87]);
Call(G("setTimeout"), V.Undef, GetC(SFX_22, "score", ref _ic[89]), ((V)(80D)));
keep_329 = InvokeC(hoops_156, "filter", ref _ic[92], Fn((V _arrowThis337, int _argc330, V h_336, V _a333, V _a334, V _a335, V[] _rest331) => {
return (Le(GetC(h_336, "y", ref _ic[90]), Add(GetC(o_325, "y", ref _ic[91]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_156, "filter", ref _ic[94], Fn((V _arrowThis345, int _argc338, V h_344, V _a341, V _a342, V _a343, V[] _rest339) => {
return (!(Truthy(InvokeC(keep_329, "includes", ref _ic[93], h_344))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[95], dropHoop_177);
hoops_156 = keep_329;
Call(addHoops_178, V.Undef);
Call(newMarker_182, V.Undef);
Call(pill_183, V.Undef);
if (SEqN(climbed_161, 10D)) {
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis359, int _argc353, V _a355, V _a356, V _a357, V _a358, V[] _rest354) => {
return Invoke(ctx_125, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_128) / 2D))), ((V)((ToNum(H_129) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_188 = Fn((V _self360, int _argc361, V sx_367, V sy_368, V n_369, V _a366, V[] _rest362) => {
V tx_370 = default;
V ty_371 = default;
if (_self360.IsNullish) _self360 = GlobalV;
{ Tup _t372 = CallT(pillXY_184, V.Undef).Listed();
tx_370 = _t372.Get(0);
ty_371 = _t372.Get(1);
}
{
double i_373 = 0;
i_373 = 0D;
while (true) {
if (!(Lt(((V)(i_373)), n_369))) break;
V g_375 = default;
g_375 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("visibility", ((V)("hidden"))).V, coinsL_145);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(7D))).Put("fill", ((V)("#ffd84a"))).Put("stroke", ((V)("#e09a14"))).Put("stroke-width", ((V)(1.6))).V, g_375);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(4.2))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#f2b42a"))).Put("stroke-width", ((V)(1.2))).V, g_375);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", ((V)((-2.2)))).Put("cy", ((V)((-2.6)))).Put("rx", ((V)(2D))).Put("ry", ((V)(1.2))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.6))).V, g_375);
InvokeC(fly2_172, "push", ref _ic[96], NewObj(7).Put("g", g_375).Put("sx", Add(sx_367, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D))))).Put("sy", Add(sy_368, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D))))).Put("tx", tx_370).Put("ty", ty_371).Put("t", ((V)(((-i_373) * 0.1)))).Put("d", ((V)(0.6))).V);
i_373++;
}
}
return default;
}, 3, "spawnCoins", false);
die_189 = Fn((V _self376, int _argc377, V _a379, V _a380, V _a381, V _a382, V[] _rest378) => {
if (_self376.IsNullish) _self376 = GlobalV;
if (Truthy(dead_163)) {
return default;
}
dead_163 = (true ? V.True : V.False);
fly_160 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _ic[97]);
settled_171 = (true ? V.True : V.False);
InvokeC(ctx_125, "setScore", ref _ic[98], coins_159);
InvokeC(ctx_125, "hint", ref _ic[99], ((V)("")));
InvokeC(ctx_125, "finish", ref _ic[100], NewObj(3).Put("title", ((V)("Missed!"))).Put("sub", ((V)(JsStrBuf.Begin().V(climbed_161).S((SEqN(climbed_161, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_162).S((SEqN(swishes_162, 1D) ? " swish" : " swishes")).End()))).Put("delay", ((V)(800D))).V);
return default;
}, 0, "die", false);
view_190 = Fn((V _self383, int _argc384, V dt_390, V _a387, V _a388, V _a389, V[] _rest385) => {
V gy_391 = default;
V seen_392 = default;
V o_393 = default;
V inside_394 = default;
V slot_395 = default;
V bx_396 = default;
V by_397 = default;
if (_self383.IsNullish) _self383 = GlobalV;
InvokeC(YG_16, "set", ref _ic[101], clouds_137, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_134) * 0.6) * s_130) % CT_136) + CT_136) % CT_136) - CT_136))))).S(")").End())));
gy_391 = Call(Yy_135, V.Undef, ((V)(GROUND_31)));
seen_392 = (Lt(gy_391, Add(H_129, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _ic[102], yard_138, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_391)).S(")").End())));
InvokeC(YG_16, "set", ref _ic[103], yard_138, ((V)("visibility")), ((V)((Lt(gy_391, Add(H_129, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k398 in new JsIter(hoops_156)) {
V o_399 = default;
o_399 = _k398;
V tr_400 = default;
tr_400 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_133, V.Undef, GetC(o_399, "x", ref _ic[104])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_135, V.Undef, GetC(o_399, "y", ref _ic[105])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_130)))).S(")").End()));
InvokeC(YG_16, "set", ref _ic[107], GetC(o_399, "gB", ref _ic[106]), ((V)("transform")), tr_400);
InvokeC(YG_16, "set", ref _ic[109], GetC(o_399, "gF", ref _ic[108]), ((V)("transform")), tr_400);
if (!SEq(GetC(o_399, "sway", ref _ic[110]), GetC(o_399, "netSw", ref _ic[111]))) {
Set(o_399, "netSw", GetC(o_399, "sway", ref _ic[112]));
InvokeC(GetC(o_399, "net", ref _ic[113]), "setAttribute", ref _ic[114], ((V)("d")), Call(netD_174, V.Undef, o_399));
}
}
}
o_393 = Call(next_179, V.Undef);
if (Truthy(((o_393 is var _t401 && !Truthy(_t401) ? _t401 : (!(Truthy(dead_163)) ? V.True : V.False)) is var _t403 && !Truthy(_t403) ? _t403 : ((!(Truthy(GetC(mk_170, "stop", ref _ic[115]))) ? V.True : V.False) is var _t402 && Truthy(_t402) ? _t402 : fly_160)))) {
double r_404 = 0;
double pop_405 = 0;
r_404 = ((RB_26 * 1.3) * s_130);
pop_405 = (Truthy(GetC(mk_170, "stop", ref _ic[117])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_170, "t", ref _ic[116])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _ic[118], tgt_140, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _ic[123], tgt_140, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_133, V.Undef, GetC(mk_170, "x", ref _ic[119])))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(Call(Yy_135, V.Undef, (Truthy(GetC(mk_170, "stop", ref _ic[122])) ? GetC(mk_170, "y", ref _ic[120]) : GetC(o_393, "y", ref _ic[121])))) - r_404) - (2D * s_130)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_404 * pop_405))))).S(")").End())));
InvokeC(YG_16, "set", ref _ic[125], tRed_147, ((V)("visibility")), ((V)((Truthy(GetC(mk_170, "stop", ref _ic[124])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _ic[127], tGold_148, ((V)("visibility")), ((V)((Truthy(GetC(mk_170, "stop", ref _ic[126])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _ic[128], tgt_140, ((V)("visibility")), ((V)("hidden")));
}
inside_394 = InvokeC(hoops_156, "some", ref _ic[135], Fn((V _arrowThis413, int _argc406, V q_412, V _a409, V _a410, V _a411, V[] _rest407) => {
return ((((System.Math.Abs((ToNum(GetC(b_169, "x", ref _ic[129])) - ToNum(GetC(q_412, "x", ref _ic[130])))) < RR_27) && GtN(GetC(b_169, "y", ref _ic[131]), (ToNum(GetC(q_412, "y", ref _ic[132])) - RB_26))) && Lt(GetC(b_169, "y", ref _ic[133]), Add(GetC(q_412, "y", ref _ic[134]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_395 = (Truthy(inside_394) ? slotA_142 : slotB_144);
if (!SEq(ballIn_152, slot_395)) {
ballIn_152 = slot_395;
InvokeC(slot_395, "appendChild", ref _ic[136], ballB_149);
InvokeC(slot_395, "appendChild", ref _ic[137], ballS_150);
}
bx_396 = Call(r2_21, V.Undef, Call(X_133, V.Undef, GetC(b_169, "x", ref _ic[138])));
by_397 = Call(r2_21, V.Undef, Call(Yy_135, V.Undef, GetC(b_169, "y", ref _ic[139])));
InvokeC(YG_16, "set", ref _ic[140], ballB_149, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_396).S(" ").V(by_397).S(")").End())));
InvokeC(YG_16, "set", ref _ic[142], ballS_150, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_396).S(" ").V(by_397).S(") rotate(").N(Round(((ToNum(GetC(b_169, "rot", ref _ic[141])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_153, "hide", ref _ic[143], (!(Truthy(seen_392)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _ic[144], shK_141, ((V)("visibility")), ((V)((Truthy(seen_392) ? "visible" : "hidden"))));
if (Truthy(seen_392)) {
V kx_414 = default;
V cheer_415 = default;
double hop_416 = 0;
double ky_417 = 0;
double dx_418 = 0;
double dy_419 = 0;
double el_420 = 0;
V E_421 = default;
kx_414 = Call(X_133, V.Undef, ((V)(KXc_154)));
cheer_415 = ((((ToNum(t_165) - ToNum(cheerT_166)) < 1D) || !(Truthy(launched_167))) ? V.True : V.False);
hop_416 = (Truthy((cheer_415 is var _t422 && !Truthy(_t422) ? _t422 : launched_167)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_165) * 8D))) * 6D) : 0D);
ky_417 = (ToNum(Add(gy_391, ((V)((40D * s_130))))) - hop_416);
InvokeC(me_153, "set", ref _ic[145], kx_414, ((V)(ky_417)), ((V)(KSZ_155)));
InvokeC(YG_16, "set", ref _ic[146], shK_141, ((V)("cx")), Call(r2_21, V.Undef, kx_414));
InvokeC(YG_16, "set", ref _ic[147], shK_141, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_391, ((V)((40D * s_130)))), ((V)(2D)))));
dx_418 = (ToNum(Call(X_133, V.Undef, GetC(b_169, "x", ref _ic[148]))) - ToNum(kx_414));
dy_419 = ((ky_417 - (KSZ_155 * 0.55)) - ToNum(Call(Yy_135, V.Undef, GetC(b_169, "y", ref _ic[149]))));
el_420 = FdLibm.Atan2(dy_419, Max(30D, System.Math.Abs(dx_418)));
E_421 = NewObj(5).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("pitch", Call(cl_18, V.Undef, ((V)((el_420 / 0.42))), ((V)((-0.35))), ((V)(1.8)))).Put("ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_420 / 0.8))), ((V)((-0.7))), ((V)(1D)))))))).Put("lx", Call(cl_18, V.Undef, ((V)((dx_418 / 120D))), ((V)((-1D))), ((V)(1D)))).V;
if (Truthy(dead_163)) {
Object_assign(E_421, NewObj(8).Put("sq", ((V)(0.14))).Put("pitch", ((V)((-0.55)))).Put("ly", ((V)(0.55))).Put("lx", ((V)(0D))).Put("frown", ((V)(1D))).Put("teary", ((V)(0.7))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).V);
} else {
if (Truthy((cheer_415 is var _t423 && !Truthy(_t423) ? _t423 : launched_167))) {
double wv_424 = 0;
wv_424 = (FdLibm.Sin((ToNum(t_165) * 20D)) * 14D);
Object_assign(E_421, NewObj(6).Put("armL", ((V)((150D + wv_424)))).Put("armR", ((V)((150D - wv_424)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("lift", ((V)(hop_416))).V);
} else {
if (!(Truthy(launched_167))) {
Object_assign(E_421, NewObj(3).Put("armL", ((V)((60D + (FdLibm.Sin((ToNum(t_165) * 3D)) * 10D))))).Put("armR", ((V)((60D - (FdLibm.Sin((ToNum(t_165) * 3D)) * 10D))))).Put("smile", ((V)(0.5))).V);
}
}
}
InvokeC(me_153, "pose", ref _ic[150], E_421);
InvokeC(me_153, "yaw", ref _ic[151], (Truthy(dead_163) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_418 / 6D))), ((V)((-35D))), ((V)(35D)))));
}
{
double i_425 = 0;
i_425 = (ToNum(GetC(fly2_172, "length", ref _ic[152])) - 1D);
while (true) {
if (!((i_425 >= 0D))) break;
V p_427 = default;
V q_428 = default;
V x_429 = default;
double y_430 = 0;
double k_431 = 0;
double w_432 = 0;
p_427 = GetIdx(fly2_172, i_425);
OpSet(p_427, "t", 0, dt_390);
if (LtN(GetC(p_427, "t", ref _ic[153]), 0D)) {
goto _cont426;
}
if (Ge(GetC(p_427, "t", ref _ic[154]), GetC(p_427, "d", ref _ic[155]))) {
InvokeC(GetC(p_427, "g", ref _ic[156]), "remove", ref _ic[157]);
InvokeC(fly2_172, "splice", ref _ic[158], ((V)(i_425)), ((V)(1D)));
if (!(Truthy(settled_171))) {
InvokeC(ctx_125, "add", ref _ic[159], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _ic[160]);
goto _cont426;
}
q_428 = InvokeC(GetC(YG_16, "ease", ref _ic[163]), "io", ref _ic[164], ((V)((ToNum(GetC(p_427, "t", ref _ic[161])) / ToNum(GetC(p_427, "d", ref _ic[162]))))));
x_429 = Call(lerp_19, V.Undef, GetC(p_427, "sx", ref _ic[165]), GetC(p_427, "tx", ref _ic[166]), q_428);
y_430 = (ToNum(Call(lerp_19, V.Undef, GetC(p_427, "sy", ref _ic[167]), GetC(p_427, "ty", ref _ic[168]), q_428)) - (FdLibm.Sin((System.Math.PI * ToNum(q_428))) * 50D));
k_431 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_428)))));
w_432 = FdLibm.Cos((ToNum(GetC(p_427, "t", ref _ic[169])) * 14D));
InvokeC(GetC(p_427, "g", ref _ic[170]), "setAttribute", ref _ic[171], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_427, "g", ref _ic[172]), "setAttribute", ref _ic[173], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_429)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_430)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_431 * Max(0.15, System.Math.Abs(w_432))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_431)))).S(")").End())));
_cont426: ;
i_425--;
}
}
return default;
}, 1, "view", false);
reset_191 = Fn((V _self433, int _argc434, V _a436, V _a437, V _a438, V _a439, V[] _rest435) => {
V h0_440 = default;
if (_self433.IsNullish) _self433 = GlobalV;
if (Truthy(hoops_156)) {
InvokeC(hoops_156, "forEach", ref _ic[174], dropHoop_177);
}
InvokeC(fly2_172, "forEach", ref _ic[177], Fn((V _arrowThis448, int _argc441, V p_447, V _a444, V _a445, V _a446, V[] _rest442) => {
return InvokeC(GetC(p_447, "g", ref _ic[175]), "remove", ref _ic[176]);
}, 1, "", true));
fly2_172 = Arr();
h0_440 = Call(mkHoop_176, V.Undef, ((V)(((LW_131 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_156 = Arr(h0_440);
made_157 = ((V)(1D));
cur_158 = h0_440;
coins_159 = ((V)(0D));
climbed_161 = ((V)(0D));
swishes_162 = ((V)(0D));
dead_163 = (false ? V.True : V.False);
fly_160 = (false ? V.True : V.False);
touched_164 = (false ? V.True : V.False);
t_165 = ((V)(0D));
cheerT_166 = ((V)((-9D)));
launched_167 = (false ? V.True : V.False);
acc_168 = ((V)(0D));
settled_171 = (false ? V.True : V.False);
b_169 = NewObj(5).Put("x", GetC(h0_440, "x", ref _ic[178])).Put("y", Add(GetC(h0_440, "y", ref _ic[179]), ((V)(9D)))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("rot", ((V)(0D))).V;
Call(addHoops_178, V.Undef);
cam_134 = (ToNum(GetC(h0_440, "y", ref _ic[180])) - (VH_132 * AT_25));
Call(newMarker_182, V.Undef);
Call(view_190, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t449 = ctx_125;
if (_t449.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t449));
{ V _t450 = Get(_t449, "bg");
bg_126 = _t450; }
{ V _t451 = Get(_t449, "fg");
fg_127 = _t451; }
{ V _t452 = Get(_t449, "W");
W_128 = _t452; }
{ V _t453 = Get(_t449, "H");
H_129 = _t453; } }
s_130 = Min((ToNum(H_129) / VIEW_24), (ToNum(W_128) / 400D));
LW_131 = (ToNum(W_128) / s_130);
VH_132 = (ToNum(H_129) / s_130);
X_133 = Fn((V _arrowThis461, int _argc454, V x_460, V _a457, V _a458, V _a459, V[] _rest455) => {
return ((V)((ToNum(x_460) * s_130)));
}, 1, "", true);
cam_134 = 0D;
Yy_135 = Fn((V _arrowThis469, int _argc462, V y_468, V _a465, V _a466, V _a467, V[] _rest463) => {
return ((V)(((ToNum(y_468) - cam_134) * s_130)));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_128, ((V)(40D)))).Put("height", Add(H_129, ((V)(40D)))).Put("fill", ((V)("url(#ygSky)"))).V, bg_126);
CT_136 = 720D;
clouds_137 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_126);
{
foreach (V _k470 in new JsIter(Arr(((V)(0D)), ((V)(CT_136))))) {
V y0_471 = default;
y0_471 = _k470;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _ic[182], Fn((V _arrowThis485, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
V c_486 = default;
V x_480 = default;
V y_482 = default;
V k_484 = default;
{ V _t478 = ListOf(_a474);
{ V _t479 = GetIdx(_t478, 0D);
x_480 = _t479; }
{ V _t481 = GetIdx(_t478, 1D);
y_482 = _t481; }
{ V _t483 = GetIdx(_t478, 2D);
k_484 = _t483; }
}
c_486 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(x_480) * ToNum(W_128)))))).S(" ").V(Add(y0_471, y_482)).S(") scale(").V(k_484).S(")").End()))).Put("opacity", ((V)(0.85))).V, clouds_137);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _ic[181], Fn((V _arrowThis500, int _argc487, V _a489, V _a490, V _a491, V _a492, V[] _rest488) => {
V a_495 = default;
V bb_497 = default;
V r_499 = default;
{ V _t493 = ListOf(_a489);
{ V _t494 = GetIdx(_t493, 0D);
a_495 = _t494; }
{ V _t496 = GetIdx(_t493, 1D);
bb_497 = _t496; }
{ V _t498 = GetIdx(_t493, 2D);
r_499 = _t498; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_495).Put("cy", bb_497).Put("r", r_499).Put("fill", ((V)("#ffffff"))).V, c_486);
}, 1, "", true));
return default;
}, 1, "", true));
}
}
yard_138 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_126);
InvokeC(Arr(Arr(((V)((ToNum(W_128) * 0.22))), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#d9826a"))), Arr(((V)((ToNum(W_128) * 0.78))), ((V)(0.85)), ((V)("#e9e0f2")), ((V)("#9a86c4")))), "forEach", ref _ic[184], Fn((V _arrowThis516, int _argc501, V _a503, V _a504, V _a505, V _a506, V[] _rest502) => {
double w_517 = 0;
double h_518 = 0;
double rh_519 = 0;
double y_520 = 0;
V x_509 = default;
V k_511 = default;
V wall_513 = default;
V roof_515 = default;
{ V _t507 = ListOf(_a503);
{ V _t508 = GetIdx(_t507, 0D);
x_509 = _t508; }
{ V _t510 = GetIdx(_t507, 1D);
k_511 = _t510; }
{ V _t512 = GetIdx(_t507, 2D);
wall_513 = _t512; }
{ V _t514 = GetIdx(_t507, 3D);
roof_515 = _t514; }
}
w_517 = (150D * ToNum(k_511));
h_518 = (62D * ToNum(k_511));
rh_519 = (44D * ToNum(k_511));
y_520 = (-30D);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(x_509) - (w_517 / 2D)))))).Put("y", Call(r2_21, V.Undef, ((V)((y_520 - h_518))))).Put("width", Call(r2_21, V.Undef, ((V)(w_517)))).Put("height", Call(r2_21, V.Undef, ((V)((h_518 + 30D))))).Put("fill", wall_513).V, yard_138);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_509) - (w_517 / 2D)) - (10D * ToNum(k_511))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_520 - h_518))))).S("L").V(Call(r2_21, V.Undef, x_509)).S(" ").V(Call(r2_21, V.Undef, ((V)(((y_520 - h_518) - rh_519))))).S("L").V(Call(r2_21, V.Undef, Add(Add(x_509, ((V)((w_517 / 2D)))), ((V)((10D * ToNum(k_511))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_520 - h_518))))).S("Z").End()))).Put("fill", roof_515).V, yard_138);
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _ic[183], Fn((V _arrowThis528, int _argc521, V q_527, V _a524, V _a525, V _a526, V[] _rest522) => {
return Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(Add(x_509, ((V)((ToNum(q_527) * w_517))))) - (12D * ToNum(k_511))))))).Put("y", Call(r2_21, V.Undef, ((V)(((y_520 - h_518) + (16D * ToNum(k_511))))))).Put("width", Call(r2_21, V.Undef, ((V)((24D * ToNum(k_511)))))).Put("height", Call(r2_21, V.Undef, ((V)((20D * ToNum(k_511)))))).Put("rx", ((V)(2D))).Put("fill", ((V)("#cfe6f7"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).V, yard_138);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.04)), ((V)(1D))), Arr(((V)(0.36)), ((V)(0.8))), Arr(((V)(0.5)), ((V)(1.1))), Arr(((V)(0.62)), ((V)(0.75))), Arr(((V)(0.96)), ((V)(1D)))), "forEach", ref _ic[186], Fn((V _arrowThis540, int _argc529, V _a531, V _a532, V _a533, V _a534, V[] _rest530) => {
V t_541 = default;
V x_537 = default;
V k_539 = default;
{ V _t535 = ListOf(_a531);
{ V _t536 = GetIdx(_t535, 0D);
x_537 = _t536; }
{ V _t538 = GetIdx(_t535, 1D);
k_539 = _t538; }
}
t_541 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(x_537) * ToNum(W_128)))))).S(" -4) scale(").V(k_539).S(")").End()))).V, yard_138);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", ((V)((-4D)))).Put("y", ((V)((-38D)))).Put("width", ((V)(8D))).Put("height", ((V)(40D))).Put("rx", ((V)(3D))).Put("fill", ((V)("#8a5a34"))).V, t_541);
InvokeC(Arr(Arr(((V)((-15D))), ((V)((-48D))), ((V)(19D))), Arr(((V)(13D)), ((V)((-50D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-68D))), ((V)(23D))), Arr(((V)((-4D))), ((V)((-44D))), ((V)(17D)))), "forEach", ref _ic[185], Fn((V _arrowThis555, int _argc542, V _a544, V _a545, V _a546, V _a547, V[] _rest543) => {
V a_550 = default;
V bb_552 = default;
V r_554 = default;
{ V _t548 = ListOf(_a544);
{ V _t549 = GetIdx(_t548, 0D);
a_550 = _t549; }
{ V _t551 = GetIdx(_t548, 1D);
bb_552 = _t551; }
{ V _t553 = GetIdx(_t548, 2D);
r_554 = _t553; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_550).Put("cy", bb_552).Put("r", r_554).Put("fill", ((V)("#57a854"))).V, t_541);
}, 1, "", true));
return default;
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((-28D)))).Put("width", Add(W_128, ((V)(20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, yard_138);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-10D)))).Put("y", ((V)((-12D)))).Put("width", Add(W_128, ((V)(20D)))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, yard_138);
{
JsStrBuf d_556 = null;
d_556 = JsStrBuf.Local("");
{
double x_557 = 0;
x_557 = (-6D);
while (true) {
if (!(Lt(((V)(x_557)), Add(W_128, ((V)(10D)))))) break;
d_556.S("M").N(x_557).S(" 2V-32L").N((x_557 + 6D)).S(" -38L").N((x_557 + 12D)).S(" -32V2Z");
x_557 = (x_557 + 18D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(d_556.Str))).Put("fill", ((V)("#fff8ee"))).Put("stroke", ((V)("#e2cfb8"))).Put("stroke-width", ((V)(1D))).V, yard_138);
}
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)(0D))).Put("width", Add(W_128, ((V)(40D)))).Put("height", ((V)(260D))).Put("fill", ((V)("url(#ygGrass)"))).V, yard_138);
{
double sd_559 = 0;
V rnd_560 = default;
sd_559 = 7D;
rnd_560 = Fn((V _arrowThis567, int _argc561, V _a563, V _a564, V _a565, V _a566, V[] _rest562) => {
return ((V)(((sd_559 = (((sd_559 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_568 = 0;
i_568 = 0D;
while (true) {
if (!((i_568 < 16D))) break;
double x_570 = 0;
double y_571 = 0;
V c_572 = default;
x_570 = (ToNum(Call(rnd_560, V.Undef)) * ToNum(W_128));
y_571 = (14D + (ToNum(Call(rnd_560, V.Undef)) * 70D));
c_572 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_568 % 4D));
{
double j_573 = 0;
j_573 = 0D;
while (true) {
if (!((j_573 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, ((V)((x_570 + (FdLibm.Cos((j_573 * 1.2566)) * 2.8)))))).Put("cy", Call(r2_21, V.Undef, ((V)((y_571 + (FdLibm.Sin((j_573 * 1.2566)) * 2.8)))))).Put("r", ((V)(2D))).Put("fill", c_572).V, yard_138);
j_573++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, ((V)(x_570)))).Put("cy", Call(r2_21, V.Undef, ((V)(y_571)))).Put("r", ((V)(1.4))).Put("fill", ((V)("#ffb84a"))).V, yard_138);
i_568++;
}
}
}
hoopsB_139 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_126);
tgt_140 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_126);
shK_141 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", ((V)(26D))).Put("ry", ((V)(5D))).Put("fill", ((V)("#3a2a55"))).Put("opacity", ((V)(0.18))).V, bg_126);
slotA_142 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_127);
hoopsF_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_127);
slotB_144 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_127);
coinsL_145 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_127);
tSh_146 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(5).Put("cy", ((V)(1.3))).Put("rx", ((V)(0.7))).Put("ry", ((V)(0.13))).Put("fill", ((V)("#3d1268"))).Put("opacity", ((V)(0.18))).V, tgt_140);
tRed_147 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgt_140);
tGold_148 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("visibility", ((V)("hidden"))).V, tgt_140);
InvokeC(Arr(Arr(tRed_147, ((V)("#e8332e"))), Arr(tGold_148, ((V)("#ffb800")))), "forEach", ref _ic[188], Fn((V _arrowThis586, int _argc575, V _a577, V _a578, V _a579, V _a580, V[] _rest576) => {
V g_583 = default;
V red_585 = default;
{ V _t581 = ListOf(_a577);
{ V _t582 = GetIdx(_t581, 0D);
g_583 = _t582; }
{ V _t584 = GetIdx(_t581, 1D);
red_585 = _t584; }
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(1D))).Put("fill", red_585).Put("stroke", ((V)("#3d1268"))).Put("stroke-width", ((V)(0.14))).V, g_583);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_585), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_585)), "forEach", ref _ic[187], Fn((V _arrowThis598, int _argc587, V _a589, V _a590, V _a591, V _a592, V[] _rest588) => {
V q_595 = default;
V c_597 = default;
{ V _t593 = ListOf(_a589);
{ V _t594 = GetIdx(_t593, 0D);
q_595 = _t594; }
{ V _t596 = GetIdx(_t593, 1D);
c_597 = _t596; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(2).Put("r", q_595).Put("fill", c_597).V, g_583);
}, 1, "", true));
return default;
}, 1, "", true));
ballB_149 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_144);
ballS_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_144);
R0_151 = (RB_26 * s_130);
ballIn_152 = slotB_144;
Call(S_17, V.Undef, ((V)("circle")), NewObj(2).Put("r", Call(r2_21, V.Undef, ((V)(R0_151)))).Put("fill", ((V)("url(#ygBall)"))).V, ballB_149);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.35))))).Put("cy", Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.4))))).Put("rx", Call(r2_21, V.Undef, ((V)((R0_151 * 0.4))))).Put("ry", Call(r2_21, V.Undef, ((V)((R0_151 * 0.25))))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.35))).V, ballB_149);
Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_151))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_151)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_151))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_151)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_151) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_151 * 0.74))))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, ballS_150);
me_153 = InvokeC(ctx_125, "creature", ref _ic[190], GetC(ctx_125, "playerKey", ref _ic[189]), NewObj(1).Put("yaw", ((V)(0D))).V);
KXc_154 = ((LW_131 / 2D) + 150D);
KSZ_155 = 118D;
hoops_156 = V.Undef;
made_157 = V.Undef;
cur_158 = V.Undef;
coins_159 = V.Undef;
fly_160 = V.Undef;
climbed_161 = V.Undef;
swishes_162 = V.Undef;
dead_163 = V.Undef;
touched_164 = V.Undef;
t_165 = V.Undef;
cheerT_166 = V.Undef;
launched_167 = V.Undef;
acc_168 = V.Undef;
b_169 = V.Undef;
mk_170 = V.Undef;
settled_171 = V.Undef;
fly2_172 = Arr();
live_173 = (false ? V.True : V.False);
mkHoop_176 = Fn((V _arrowThis608, int _argc599, V x_605, V y_606, V vx_607, V _a604, V[] _rest600) => {
V o_609 = default;
o_609 = NewObj(4).Put("x", x_605).Put("y", y_606).Put("vx", vx_607).Put("sway", ((V)(0D))).V;
Call(drawHoop_175, V.Undef, o_609);
return o_609;
return default;
}, 3, "", true);
dropHoop_177 = Fn((V _arrowThis617, int _argc610, V o_616, V _a613, V _a614, V _a615, V[] _rest611) => {
InvokeC(GetC(o_616, "gB", ref _ic[191]), "remove", ref _ic[192]);
InvokeC(GetC(o_616, "gF", ref _ic[193]), "remove", ref _ic[194]);
return default;
}, 1, "", true);
next_179 = Fn((V _arrowThis624, int _argc618, V _a620, V _a621, V _a622, V _a623, V[] _rest619) => {
return InvokeC(InvokeC(hoops_156, "filter", ref _ic[199], Fn((V _arrowThis641, int _argc634, V o_640, V _a637, V _a638, V _a639, V[] _rest635) => {
return (LtN(GetC(o_640, "y", ref _ic[197]), (ToNum(GetC(cur_158, "y", ref _ic[198])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _ic[200], Fn((V _arrowThis633, int _argc625, V a_631, V o_632, V _a629, V _a630, V[] _rest626) => {
return ((!(Truthy(a_631)) || Gt(GetC(o_632, "y", ref _ic[195]), GetC(a_631, "y", ref _ic[196]))) ? o_632 : a_631);
}, 2, "", true), V.Null);
}, 0, "", true);
range_180 = FnTup((V _arrowThis648, int _argc642, V _a644, V _a645, V _a646, V _a647, V[] _rest643) => {
double c_649 = 0;
c_649 = (LW_131 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_649 - 250D)))), ((V)(Min(((LW_131 - RR_27) - 14D), (c_649 + 250D)))));
return default;
}, 0, "", true);
speed_181 = Fn((V _arrowThis656, int _argc650, V _a652, V _a653, V _a654, V _a655, V[] _rest651) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_161))))));
}, 0, "", true);
api_192 = NewObj(10).Put("start", Fn((V _self657, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
if (_self657.IsNullish) _self657 = GlobalV;
live_173 = (true ? V.True : V.False);
Call(reset_191, V.Undef);
Call(pill_183, V.Undef);
InvokeC(ctx_125, "hint", ref _ic[201], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self664, int _argc665, V dt_671, V _a668, V _a669, V _a670, V[] _rest666) => {
if (_self664.IsNullish) _self664 = GlobalV;
t_165 = Add(t_165, dt_671);
if (Truthy(live_173)) {
OpSet(mk_170, "t", 0, dt_671);
{
foreach (V _k672 in new JsIter(hoops_156)) {
V o_673 = default;
o_673 = _k672;
Set(o_673, "sway", ((V)(Max(0D, (ToNum(GetC(o_673, "sway", ref _ic[202])) - (ToNum(dt_671) * 2D))))));
if (Truthy(GetC(o_673, "vx", ref _ic[203]))) {
V lo_674 = default;
V hi_675 = default;
OpSet(o_673, "x", 0, ((V)((ToNum(GetC(o_673, "vx", ref _ic[204])) * ToNum(dt_671)))));
{ Tup _t676 = CallT(range_180, V.Undef).Listed();
lo_674 = _t676.Get(0);
hi_675 = _t676.Get(1);
}
if (Lt(GetC(o_673, "x", ref _ic[205]), lo_674)) {
Set(o_673, "x", lo_674);
Set(o_673, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_673, "vx", ref _ic[206]))))));
}
if (Gt(GetC(o_673, "x", ref _ic[207]), hi_675)) {
Set(o_673, "x", hi_675);
Set(o_673, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_673, "vx", ref _ic[208])))))));
}
}
}
}
if ((!(Truthy(GetC(mk_170, "stop", ref _ic[209]))) && !(Truthy(dead_163)))) {
V lo_677 = default;
V hi_678 = default;
{ Tup _t679 = CallT(range_180, V.Undef).Listed();
lo_677 = _t679.Get(0);
hi_678 = _t679.Get(1);
}
OpSet(mk_170, "x", 0, ((V)(((ToNum(GetC(mk_170, "dir", ref _ic[210])) * ToNum(Call(speed_181, V.Undef))) * ToNum(dt_671)))));
if (Lt(GetC(mk_170, "x", ref _ic[211]), lo_677)) {
Set(mk_170, "x", lo_677);
Set(mk_170, "dir", ((V)(1D)));
}
if (Gt(GetC(mk_170, "x", ref _ic[212]), hi_678)) {
Set(mk_170, "x", hi_678);
Set(mk_170, "dir", ((V)((-1D))));
}
}
if (Truthy(fly_160)) {
acc_168 = Add(acc_168, dt_671);
while (Truthy((((GeN(acc_168, (1D / 240D)) ? V.True : V.False) is var _t680 && !Truthy(_t680) ? _t680 : fly_160) is var _t681 && !Truthy(_t681) ? _t681 : (!(Truthy(dead_163)) ? V.True : V.False)))) {
acc_168 = ((V)((ToNum(acc_168) - (1D / 240D))));
Call(step_186, V.Undef, ((V)((1D / 240D))));
}
} else {
if (!(Truthy(dead_163))) {
Set(b_169, "x", GetC(cur_158, "x", ref _ic[213]));
Set(b_169, "y", Add(GetC(cur_158, "y", ref _ic[214]), ((V)(9D))));
}
}
if (!(Truthy(dead_163))) {
cam_134 = (cam_134 + (((ToNum(GetC(cur_158, "y", ref _ic[215])) - (VH_132 * AT_25)) - cam_134) * Min(1D, (ToNum(dt_671) * 3.5))));
} else {
if (LtN(GetC(b_169, "y", ref _ic[216]), ((cam_134 + VH_132) + 200D))) {
OpSet(b_169, "vy", 0, ((V)((G_28 * ToNum(dt_671)))));
OpSet(b_169, "y", 0, ((V)((ToNum(GetC(b_169, "vy", ref _ic[217])) * ToNum(dt_671)))));
OpSet(b_169, "x", 0, ((V)((ToNum(GetC(b_169, "vx", ref _ic[218])) * ToNum(dt_671)))));
}
}
}
Call(view_190, V.Undef, dt_671);
return default;
}, 1, "update", false)).Put("down", down_185).Put("key", Fn((V _self682, int _argc683, V k_689, V dn_690, V _a687, V _a688, V[] _rest684) => {
if (_self682.IsNullish) _self682 = GlobalV;
if ((SEqS(k_689, " ") || SEqS(k_689, "Enter"))) {
if (Truthy(dn_690)) {
Call(down_185, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self691, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
if (_self691.IsNullish) _self691 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self698, int _argc699, V _a701, V _a702, V _a703, V _a704, V[] _rest700) => {
if (_self698.IsNullish) _self698 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self705, int _argc706, V _a708, V _a709, V _a710, V _a711, V[] _rest707) => {
if (_self705.IsNullish) _self705 = GlobalV;
InvokeC(fly2_172, "forEach", ref _ic[221], Fn((V _arrowThis719, int _argc712, V p_718, V _a715, V _a716, V _a717, V[] _rest713) => {
return InvokeC(GetC(p_718, "g", ref _ic[219]), "remove", ref _ic[220]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis726, int _argc720, V _a722, V _a723, V _a724, V _a725, V[] _rest721) => {
V o_727 = default;
o_727 = Call(next_179, V.Undef);
return NewObj(11).Put("climbed", climbed_161).Put("coins", coins_159).Put("swishes", swishes_162).Put("dead", dead_163).Put("fly", fly_160).Put("mk", NewObj(3).Put("x", GetC(mk_170, "x", ref _ic[222])).Put("dir", GetC(mk_170, "dir", ref _ic[223])).Put("stop", GetC(mk_170, "stop", ref _ic[224])).V).Put("speed", Call(speed_181, V.Undef)).Put("range", Call(range_180, V.Undef)).Put("o", (Truthy(o_727) ? NewObj(3).Put("x", GetC(o_727, "x", ref _ic[225])).Put("y", GetC(o_727, "y", ref _ic[226])).Put("vx", GetC(o_727, "vx", ref _ic[227])).V : V.Null)).Put("b", NewObj(2).Put("x", GetC(b_169, "x", ref _ic[228])).Put("y", GetC(b_169, "y", ref _ic[229])).V).Put("cam", ((V)(cam_134))).V;
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis735, int _argc728, V tx_734, V _a731, V _a732, V _a733, V[] _rest729) => {
V o_736 = default;
double top_737 = 0;
double vy_738 = 0;
o_736 = Call(next_179, V.Undef);
if (!(Truthy(o_736))) {
return ((V)(0D));
}
top_737 = (Min(ToNum(GetC(b_169, "y", ref _ic[230])), ToNum(GetC(o_736, "y", ref _ic[231]))) - APEX_30);
vy_738 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_169, "y", ref _ic[232])) - top_737))));
return ((V)((((-vy_738) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_736, "y", ref _ic[233])) - top_737)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis745, int _argc739, V _a741, V _a742, V _a743, V _a744, V[] _rest740) => {
return Call(down_185, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_191, V.Undef);
return api_192;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic[235]);
at_38 = InvokeC(L_37, "findIndex", ref _ic[237], Fn((V _arrowThis753, int _argc746, V x_752, V _a749, V _a750, V _a751, V[] _rest747) => {
return (SEqS(GetC(x_752, "id", ref _ic[236]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _ic[239], Fn((V _arrowThis761, int _argc754, V x_760, V _a757, V _a758, V _a759, V[] _rest755) => {
return (SEqS(GetC(x_760, "id", ref _ic[238]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _ic[241], Add(af_39, ((V)(1D))), ((V)(0D)), GetIdx(InvokeC(L_37, "splice", ref _ic[240], at_38, ((V)(1D))), 0D));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
