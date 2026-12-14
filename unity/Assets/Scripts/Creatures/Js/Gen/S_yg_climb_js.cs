// yg-climb.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_climb_js
    {


        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(216);
_mc = NewMC(78);
_sh = new Shape[44];
_ln = new string[][] {
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "pitch", "ly", "lx", "open", "smile", "hap", "noArm" },
new string[] { "x", "y", "width", "height", "rx", "fill", "fill-opacity", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-opacity", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "transform" },
new string[] { "x", "dir", "stop", "t" },
new string[] { "x0", "D", "T", "t" },
new string[] { "vx", "vy", "k" },
new string[] { "stop", "y", "t" },
new string[] { "v", "life", "g" },
new string[] { "visibility" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "g", "sx", "sy", "tx", "ty", "t", "d" },
new string[] { "title", "sub", "delay" },
new string[] { "armL", "armR", "pitch", "ly", "lx" },
new string[] { "sq", "pitch", "ly", "lx", "frown", "teary", "armL", "armR" },
new string[] { "armL", "armR", "hap", "smile", "open", "lift" },
new string[] { "armL", "armR", "smile" },
new string[] { "x", "y", "vx", "vy", "rot" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "blades" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "cy", "rx", "ry", "fill", "opacity" },
new string[] { "visibility" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "r", "fill" },
new string[] { "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "yaw" },
new string[] { "x", "y", "vx", "sway" },
new string[] { "x", "dir", "stop" },
new string[] { "x", "y", "vx" },
new string[] { "x", "y" },
new string[] { "climbed", "coins", "swishes", "dead", "fly", "mk", "speed", "range", "o", "b", "cam" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc746 = _mc;
IC[] _ic40 = _ic;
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
YG_16 = GetC(GV("window", ref _ic40[0]), "YardGames", ref _ic40[1]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic40[2]))))) {
return Call(GV("setTimeout", ref _ic40[3]), V.Undef, go_8, ((V)(30D)));
}
{ V _t41 = YG_16;
if (_t41.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t41));
{ V _t42 = Get(_t41, "S");
S_17 = _t42; }
{ V _t43 = Get(_t41, "cl");
cl_18 = _t43; }
{ V _t44 = Get(_t41, "lerp");
lerp_19 = _t44; }
{ V _t45 = Get(_t41, "SM");
SM_20 = _t45; }
{ V _t46 = Get(_t41, "r2");
r2_21 = _t46; }
{ V _t47 = Get(_t41, "SFX");
SFX_22 = _t47; } }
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
rand_35 = Fn((V _arrowThis56, int _argc48, V a_54, V b_55, V _a52, V _a53, V[] _rest49) => {
MC[] _mc58 = _mc;
IC[] _ic57 = _ic;
return Add(a_54, ((V)((ToNum(InvokeC(GV("Math", ref _ic57[4]), "random", ref _mc58[0])) * (ToNum(b_55) - ToNum(a_54))))));
}, 2, "", true);
K_36 = GetC(YG_16, "POSTER_KIT", ref _ic40[5]);
if (Truthy(K_36)) {
SetC(SetC(YG_16, "POSTER", (GetC(YG_16, "POSTER", ref _ic40[9]) is var _t122 && Truthy(_t122) ? _t122 : NewObj(0).V), ref _ic40[10]), "climb", Fn((V _arrowThis67, int _argc59, V u_65, V c_66, V _a63, V _a64, V[] _rest60) => {
MC[] _mc121 = _mc;
IC[] _ic91 = _ic;
V f_68 = default;
V lg_69 = default;
V rg_70 = default;
V spark_71 = default;
V cloud_72 = default;
V logo_73 = default;
V stk_74 = default;
V wrapL_75 = default;
V backdrop_76 = default;
V L_77 = default;
V defs_78 = default;
V hoop_79 = default;
JsStrBuf b_80 = null;
{ V _t81 = K_36;
if (_t81.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t81));
{ V _t82 = Get(_t81, "f");
f_68 = _t82; }
{ V _t83 = Get(_t81, "lg");
lg_69 = _t83; }
{ V _t84 = Get(_t81, "rg");
rg_70 = _t84; }
{ V _t85 = Get(_t81, "spark");
spark_71 = _t85; }
{ V _t86 = Get(_t81, "cloud");
cloud_72 = _t86; }
{ V _t87 = Get(_t81, "logo");
logo_73 = _t87; }
{ V _t88 = Get(_t81, "stk");
stk_74 = _t88; }
{ V _t89 = Get(_t81, "wrapL");
wrapL_75 = _t89; }
{ V _t90 = Get(_t81, "backdrop");
backdrop_76 = _t90; } }
L_77 = Call(logo_73, V.Undef, u_65, Arr(((V)("HOOP CLIMB"))), ((V)(200D)), ((V)(62D)), Lit(ref _sh[0], _ln[0], ((V)(50D)), ((V)("#ffffff")), ((V)("#9fe0ff")), ((V)("#ffffff")), ((V)("#123a7a")), ((V)("#0a2050")), ((V)((-4D)))));
defs_78 = Add(Add(Add(GetC(L_77, "defs", ref _ic91[6]), Call(lg_69, V.Undef, ((V)(JsStrBuf.Begin().V(u_65).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#3aa4f4"))), Arr(((V)(0.6)), ((V)("#a6dcff"))), Arr(((V)(1D)), ((V)("#e8f7ff")))))), Call(lg_69, V.Undef, ((V)(JsStrBuf.Begin().V(u_65).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(rg_70, V.Undef, ((V)(JsStrBuf.Begin().V(u_65).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f"))))));
hoop_79 = Fn((V _arrowThis101, int _argc92, V x_98, V y_99, V k_100, V _a97, V[] _rest93) => {
JsStrBuf net_102 = null;
double R_103 = 0;
net_102 = JsStrBuf.Local("");
R_103 = (30D * ToNum(k_100));
{
double i_104 = 0;
i_104 = 0D;
while (true) {
if (!((i_104 <= 6D))) break;
double t_106 = 0;
t_106 = (i_104 / 6D);
net_102.S("M").V(Call(f_68, V.Undef, ((V)(((ToNum(x_98) - R_103) + ((2D * R_103) * t_106)))))).S(" ").V(Call(f_68, V.Undef, y_99)).S("L").V(Call(f_68, V.Undef, ((V)(((ToNum(x_98) - (R_103 * 0.58)) + (((2D * R_103) * 0.58) * t_106)))))).S(" ").V(Call(f_68, V.Undef, Add(y_99, ((V)((R_103 * 1.15))))));
i_104++;
}
}
net_102.S("M").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - (R_103 * 0.86)))))).S(" ").V(Call(f_68, V.Undef, Add(y_99, ((V)((R_103 * 0.38)))))).S("H").V(Call(f_68, V.Undef, Add(x_98, ((V)((R_103 * 0.86)))))).S("M").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - (R_103 * 0.72)))))).S(" ").V(Call(f_68, V.Undef, Add(y_99, ((V)((R_103 * 0.77)))))).S("H").V(Call(f_68, V.Undef, Add(x_98, ((V)((R_103 * 0.72))))));
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - (48D * ToNum(k_100))))))).S("\" y=\"").V(Call(f_68, V.Undef, ((V)((ToNum(y_99) - (46D * ToNum(k_100))))))).S("\" width=\"").V(Call(f_68, V.Undef, ((V)((96D * ToNum(k_100)))))).S("\" height=\"").V(Call(f_68, V.Undef, ((V)((56D * ToNum(k_100)))))).S("\" rx=\"").V(Call(f_68, V.Undef, ((V)((4D * ToNum(k_100)))))).S("\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"").V(Call(f_68, V.Undef, ((V)((3D * ToNum(k_100)))))).S("\"/><rect x=\"").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - (15D * ToNum(k_100))))))).S("\" y=\"").V(Call(f_68, V.Undef, ((V)((ToNum(y_99) - (26D * ToNum(k_100))))))).S("\" width=\"").V(Call(f_68, V.Undef, ((V)((30D * ToNum(k_100)))))).S("\" height=\"").V(Call(f_68, V.Undef, ((V)((22D * ToNum(k_100)))))).S("\" fill=\"none\" stroke=\"#e8473a\" stroke-width=\"").V(Call(f_68, V.Undef, ((V)((2.4 * ToNum(k_100)))))).S("\"/>").S("<path d=\"M").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - R_103))))).S(" ").V(Call(f_68, V.Undef, y_99)).S("A").V(Call(f_68, V.Undef, ((V)(R_103)))).S(" ").V(Call(f_68, V.Undef, ((V)((R_103 * 0.24))))).S(" 0 0 1 ").V(Call(f_68, V.Undef, Add(x_98, ((V)(R_103))))).S(" ").V(Call(f_68, V.Undef, y_99)).S("\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"").V(Call(f_68, V.Undef, ((V)((5D * ToNum(k_100)))))).S("\"/><path d=\"").S(net_102.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f_68, V.Undef, ((V)((2D * ToNum(k_100)))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(f_68, V.Undef, ((V)((ToNum(x_98) - R_103))))).S(" ").V(Call(f_68, V.Undef, y_99)).S("A").V(Call(f_68, V.Undef, ((V)(R_103)))).S(" ").V(Call(f_68, V.Undef, ((V)((R_103 * 0.24))))).S(" 0 0 0 ").V(Call(f_68, V.Undef, Add(x_98, ((V)(R_103))))).S(" ").V(Call(f_68, V.Undef, y_99)).S("\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"").V(Call(f_68, V.Undef, ((V)((6D * ToNum(k_100)))))).S("\" stroke-linecap=\"round\"/>").End()));
return default;
}, 3, "", true);
b_80 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_65).S("sk)\"/>").V(Call(cloud_72, V.Undef, ((V)(70D)), ((V)(150D)), ((V)(0.8)), ((V)(0.8)))).V(Call(cloud_72, V.Undef, ((V)(330D)), ((V)(210D)), ((V)(0.6)), ((V)(0.7)))).V(Call(cloud_72, V.Undef, ((V)(620D)), ((V)(90D)), ((V)(0.9)), ((V)(0.8)))).V(Call(cloud_72, V.Undef, ((V)(250D)), ((V)(40D)), ((V)(0.5)), ((V)(0.6)))).End());
b_80.V(Call(backdrop_76, V.Undef, ((V)(318D)), Arr(((V)("#57a854")), ((V)("#7cc46a"))), ((V)(1D)))).S("<rect y=\"318\" width=\"780\" height=\"42\" fill=\"url(#").V(u_65).S("gr)\"/>");
b_80.V(Add(Add(Call(hoop_79, V.Undef, ((V)(300D)), ((V)(262D)), ((V)(1.1))), Call(hoop_79, V.Undef, ((V)(120D)), ((V)(170D)), ((V)(1D)))), Call(hoop_79, V.Undef, ((V)(372D)), ((V)(112D)), ((V)(0.92)))));
b_80.S("<path d=\"M300 250Q306 40 374 90\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
b_80.S("<g transform=\"translate(374 92)\"><circle r=\"16\" fill=\"#e8332e\" stroke=\"#3d1268\" stroke-width=\"3\"/><circle r=\"11.8\" fill=\"#ffffff\"/><circle r=\"7.7\" fill=\"#e8332e\"/><circle r=\"3.5\" fill=\"#ffffff\"/><circle r=\"1.6\" fill=\"#e8332e\"/></g>");
b_80.S("<g transform=\"translate(352 66) rotate(-20)\"><circle r=\"17\" fill=\"url(#").V(u_65).S("bl)\"/><path d=\"M-17 0H17M0 -17V17M-12 -12Q0 0 -12 12M12 -12Q0 0 12 12\" stroke=\"#6e2c0c\" stroke-width=\"2\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-6\" cy=\"-7\" rx=\"6\" ry=\"3.6\" fill=\"#ffffff\" opacity=\"0.35\"/></g>");
InvokeC(Arr(Arr(((V)(160D)), ((V)(128D)), ((V)(11D))), Arr(((V)(186D)), ((V)(112D)), ((V)(9D))), Arr(((V)(92D)), ((V)(120D)), ((V)(8D)))), "forEach", ref _mc121[1], Fn((V _arrowThis120, int _argc107, V _a109, V _a110, V _a111, V _a112, V[] _rest108) => {
V x_115 = default;
V y_117 = default;
V r_119 = default;
{ V _t113 = ListOf(_a109);
{ V _t114 = GetIdx(_t113, 0D);
x_115 = _t114; }
{ V _t116 = GetIdx(_t113, 1D);
y_117 = _t116; }
{ V _t118 = GetIdx(_t113, 2D);
r_119 = _t118; }
}
b_80.S("<g transform=\"translate(").V(x_115).S(" ").V(y_117).S(")\"><circle r=\"").V(r_119).S("\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"2.4\"/><circle r=\"").V(Call(f_68, V.Undef, ((V)((ToNum(r_119) * 0.6))))).S("\" fill=\"none\" stroke=\"#f2b42a\" stroke-width=\"1.8\"/></g>");
return default;
}, 1, "", true));
b_80.S("<ellipse cx=\"96\" cy=\"340\" rx=\"50\" ry=\"9\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_74, V.Undef, u_65, GetC(c_66, "src", ref _ic91[7]), ((V)(96D)), ((V)(344D)), ((V)(136D)), ((V)(2D)), (false ? V.True : V.False), Lit(ref _sh[1], _ln[1], ((V)(150D)), ((V)(60D)), ((V)(1.3)), ((V)((-1D))), ((V)(0.8)), ((V)(0.5)), ((V)(0.5)), ((V)(1D)), ((V)(1D)))));
b_80.V(Add(Add(Call(spark_71, V.Undef, ((V)(404D)), ((V)(56D)), ((V)(7D)), ((V)("#fff6c8"))), Call(spark_71, V.Undef, ((V)(208D)), ((V)(150D)), ((V)(6D)), ((V)("#ffffff")))), Call(spark_71, V.Undef, ((V)(270D)), ((V)(120D)), ((V)(5D)), ((V)("#ffffff")))));
return Call(wrapL_75, V.Undef, u_65, defs_78, ((V)(JsStrBuf.Begin().S(b_80.Str).V(GetC(L_77, "body", ref _ic91[8])).End())));
return default;
}, 2, "", true), ref _ic40[11]);
}
InvokeC(YG_16, "add", ref _mc746[73], NewObj(10).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc526 = _mc;
IC[] _ic508 = _ic;
V bg_131 = default;
V fg_132 = default;
V W_133 = default;
V H_134 = default;
double s_135 = 0;
double LW_136 = 0;
double VH_137 = 0;
V X_138 = default;
double cam_139 = 0;
V Yy_140 = default;
V ST_141 = default;
double CT_142 = 0;
V clouds_143 = default;
V yard_144 = default;
V HS_145 = default;
V inHouse_146 = default;
V hoopsB_147 = default;
V tgt_148 = default;
V shK_149 = default;
V slotA_150 = default;
V hoopsF_151 = default;
V slotB_152 = default;
V coinsL_153 = default;
V tSh_154 = default;
V tRed_155 = default;
V tGold_156 = default;
V ballB_157 = default;
V ballS_158 = default;
double R0_159 = 0;
V ballIn_160 = default;
V me_161 = default;
double KXc_162 = 0;
double KSZ_163 = 0;
V hoops_164 = default;
V made_165 = default;
V cur_166 = default;
V coins_167 = default;
V fly_168 = default;
V climbed_169 = default;
V swishes_170 = default;
V dead_171 = default;
V touched_172 = default;
V t_173 = default;
V cheerT_174 = default;
V launched_175 = default;
V acc_176 = default;
V b_177 = default;
V mk_178 = default;
V settled_179 = default;
V fly2_180 = default;
V live_181 = default;
V netD_182 = default;
V HI_183 = default;
V GT_184 = default;
V drawHoop_185 = default;
V mkHoop_186 = default;
V dropHoop_187 = default;
V addHoops_188 = default;
V next_189 = default;
V range_190 = default;
V speed_191 = default;
V newMarker_192 = default;
V pill_193 = default;
V pillXY_194 = default;
V down_195 = default;
V step_196 = default;
V land_197 = default;
V spawnCoins_198 = default;
V die_199 = default;
V view_200 = default;
V reset_201 = default;
V api_202 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_182 = Fn((V _self203, int _argc204, V o_210, V _a207, V _a208, V _a209, V[] _rest205) => {
IC[] _ic216 = _ic;
double R_211 = 0;
V sw_212 = default;
double d_213 = 0;
double bw_214 = 0;
JsStrBuf p_215 = null;
if (_self203.IsNullish) _self203 = GlobalV;
R_211 = RR_27;
sw_212 = GetC(o_210, "sway", ref _ic216[12]);
d_213 = ((R_211 * 1.15) * (1D + (ToNum(sw_212) * 0.25)));
bw_214 = ((R_211 * 0.58) * (1D - (ToNum(sw_212) * 0.15)));
p_215 = JsStrBuf.Local("");
{
double i_217 = 0;
i_217 = 0D;
while (true) {
if (!((i_217 <= 6D))) break;
double u_219 = 0;
u_219 = (i_217 / 6D);
p_215.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_211) + ((2D * R_211) * u_219)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_214) + ((2D * bw_214) * u_219)) + ((ToNum(sw_212) * R_211) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_213))));
i_217++;
}
}
{
double j_220 = 0;
j_220 = 1D;
while (true) {
if (!((j_220 <= 2D))) break;
double f_222 = 0;
V w_223 = default;
f_222 = (j_220 / 3D);
w_223 = Call(lerp_19, V.Undef, ((V)(R_211)), ((V)(bw_214)), ((V)(f_222)));
p_215.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_223)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_213 * f_222))))).S("L").V(Call(r2_21, V.Undef, w_223)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_213 * f_222)))));
j_220++;
}
}
return ((V)(p_215.Str));
return default;
}, 1, "netD", false);
drawHoop_185 = Fn((V _self224, int _argc225, V o_231, V _a228, V _a229, V _a230, V[] _rest226) => {
IC[] _ic237 = _ic;
V g_232 = default;
V ry_233 = default;
V rb_234 = default;
V rf_235 = default;
V f_236 = default;
if (_self224.IsNullish) _self224 = GlobalV;
g_232 = SetC(o_231, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_147), ref _ic237[13]);
ry_233 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
rb_234 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_233).S(" 0 0 1 ").N(RR_27).S(" 0").End()));
rf_235 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_233).S(" 0 0 0 ").N(RR_27).S(" 0").End()));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-48D))), ((V)((-46D))), ((V)(96D)), ((V)(56D)), ((V)(4D)), ((V)("#fffdf5")), ((V)(0.96)), HI_183, ((V)(5D))), g_232);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-48D))), ((V)((-46D))), ((V)(96D)), ((V)(56D)), ((V)(4D)), ((V)("none")), GT_184, ((V)(2.6))), g_232);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-15D))), ((V)((-27D))), ((V)(30D)), ((V)(22D)), ((V)("none")), GT_184, ((V)(2D))), g_232);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], ((V)((-6D))), ((V)((-5D))), ((V)(12D)), ((V)(5D)), GT_184, HI_183, ((V)(1.2))), g_232);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], rb_234, ((V)("none")), HI_183, ((V)(7.2)), ((V)("round"))), g_232);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], rb_234, ((V)("none")), ((V)("#c98f14")), ((V)(4.8)), ((V)("round"))), g_232);
f_236 = SetC(o_231, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_151), ref _ic237[14]);
SetC(o_231, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], Call(netD_182, V.Undef, o_231), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_236), ref _ic237[15]);
SetC(o_231, "netSw", ((V)(0D)), ref _ic237[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], rf_235, ((V)("none")), HI_183, ((V)(7.8)), ((V)("round"))), f_236);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], rf_235, ((V)("none")), ((V)("#ffcf33")), ((V)(5.4)), ((V)("round"))), f_236);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], rf_235, ((V)("none")), ((V)("#fff3b0")), ((V)(1.6)), ((V)("round")), ((V)("translate(0 -1.2)"))), f_236);
return default;
}, 1, "drawHoop", false);
addHoops_188 = Fn((V _self238, int _argc239, V _a241, V _a242, V _a243, V _a244, V[] _rest240) => {
MC[] _mc254 = _mc;
IC[] _ic260 = _ic;
if (_self238.IsNullish) _self238 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_164, "filter", ref _mc254[2], Fn((V _arrowThis252, int _argc245, V h_251, V _a248, V _a249, V _a250, V[] _rest246) => {
IC[] _ic253 = _ic;
return (Lt(GetC(h_251, "y", ref _ic253[17]), GetC(cur_166, "y", ref _ic253[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_255 = default;
double n_256 = 0;
double c_257 = 0;
V x_258 = default;
double vx_259 = 0;
p_255 = GetIdx(hoops_164, (ToNum(GetLen(hoops_164)) - 1D));
n_256 = PostInc(ref made_165, 1D);
c_257 = (LW_136 / 2D);
x_258 = Call(cl_18, V.Undef, (LtN(GetC(p_255, "x", ref _ic260[19]), c_257) ? Add(((V)(c_257)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_257 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_259 = ((n_256 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic260[20]), "random", ref _mc254[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_256 - SLIDE_33)))))))) : 0D);
PushC(hoops_164, ref _mc254[4], Call(mkHoop_186, V.Undef, x_258, ((V)((ToNum(GetC(p_255, "y", ref _ic260[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_259))));
}
return default;
}, 0, "addHoops", false);
newMarker_192 = Fn((V _self261, int _argc262, V _a264, V _a265, V _a266, V _a267, V[] _rest263) => {
IC[] _ic273 = _ic;
V lo_268 = default;
V hi_269 = default;
V o_270 = default;
V right_271 = default;
if (_self261.IsNullish) _self261 = GlobalV;
{ Tup _t272 = CallT(range_190, V.Undef).Listed();
lo_268 = _t272.Get(0);
hi_269 = _t272.Get(1);
}
o_270 = Call(next_189, V.Undef);
right_271 = ((!(Truthy(o_270)) || GeN(GetC(o_270, "x", ref _ic273[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_178 = Lit(ref _sh[12], _ln[12], (Truthy(right_271) ? hi_269 : lo_268), ((V)((Truthy(right_271) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_193 = Fn((V _self274, int _argc275, V _a277, V _a278, V _a279, V _a280, V[] _rest276) => {
MC[] _mc281 = _mc;
if (_self274.IsNullish) _self274 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc281[5], ((V)(JsStrBuf.Begin().S("Hoops ").V(climbed_169).End())));
return default;
}, 0, "pill", false);
pillXY_194 = FnTup((V _self282, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc294 = _mc;
IC[] _ic293 = _ic;
if (_self282.IsNullish) _self282 = GlobalV;
try {
V st_289 = default;
V p_290 = default;
V r_291 = default;
V R_292 = default;
st_289 = GetC(fg_132, "parentNode", ref _ic293[23]);
p_290 = InvokeC(st_289, "querySelector", ref _mc294[6], ((V)(".yg-score")));
r_291 = (p_290 is var _t295 && !Truthy(_t295) ? _t295 : InvokeC(p_290, "getBoundingClientRect", ref _mc294[7]));
R_292 = InvokeC(st_289, "getBoundingClientRect", ref _mc294[8]);
if (Truthy(((r_291 is var _t296 && !Truthy(_t296) ? _t296 : (GtN(GetC(r_291, "width", ref _ic293[24]), 0D) ? V.True : V.False)) is var _t297 && !Truthy(_t297) ? _t297 : (GtN(GetC(R_292, "width", ref _ic293[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_291, "left", ref _ic293[26]), ((V)((ToNum(GetC(r_291, "width", ref _ic293[27])) / 2D))))) - ToNum(GetC(R_292, "left", ref _ic293[28]))) / ToNum(GetC(R_292, "width", ref _ic293[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_291, "top", ref _ic293[30]), ((V)((ToNum(GetC(r_291, "height", ref _ic293[31])) / 2D))))) - ToNum(GetC(R_292, "top", ref _ic293[32]))) / ToNum(GetC(R_292, "height", ref _ic293[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex298) {
V e_299 = default;
e_299 = Caught(_ex298);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_195 = Fn((V _self300, int _argc301, V _a303, V _a304, V _a305, V _a306, V[] _rest302) => {
MC[] _mc317 = _mc;
IC[] _ic313 = _ic;
V o_307 = default;
V tx_308 = default;
V ty_309 = default;
double top_310 = 0;
double vy_311 = 0;
double T_312 = 0;
if (_self300.IsNullish) _self300 = GlobalV;
o_307 = Call(next_189, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic313[34]))) ? V.True : V.False) is var _t314 && Truthy(_t314) ? _t314 : fly_168) is var _t315 && Truthy(_t315) ? _t315 : dead_171) is var _t316 && Truthy(_t316) ? _t316 : (!(Truthy(o_307)) ? V.True : V.False)))) {
return default;
}
tx_308 = GetC(mk_178, "x", ref _ic313[35]);
ty_309 = GetC(o_307, "y", ref _ic313[36]);
top_310 = (Min(ToNum(GetC(b_177, "y", ref _ic313[37])), ToNum(ty_309)) - APEX_30);
vy_311 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_177, "y", ref _ic313[38])) - top_310))));
T_312 = (((-vy_311) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_309) - top_310)) / G_28)));
Object_assign(b_177, Lit(ref _sh[14], _ln[14], ((V)((((ToNum(tx_308) - ToNum(GetC(b_177, "x", ref _ic313[39]))) / T_312) * (1D + EASE_32)))), ((V)(vy_311)), Lit(ref _sh[13], _ln[13], GetC(b_177, "x", ref _ic313[40]), ((V)((ToNum(tx_308) - ToNum(GetC(b_177, "x", ref _ic313[41]))))), ((V)(T_312)), ((V)(0D)))));
Object_assign(mk_178, Lit(ref _sh[15], _ln[15], (true ? V.True : V.False), ty_309, ((V)(0D))));
fly_168 = (true ? V.True : V.False);
touched_172 = (false ? V.True : V.False);
if (!(Truthy(launched_175))) {
InvokeC(ctx_130, "hint", ref _mc317[9], ((V)("")));
}
launched_175 = (true ? V.True : V.False);
acc_176 = ((V)(0D));
InvokeC(SFX_22, "tap", ref _mc317[10]);
return default;
}, 0, "down", false);
step_196 = Fn((V _self318, int _argc319, V h_325, V _a322, V _a323, V _a324, V[] _rest320) => {
MC[] _mc332 = _mc;
IC[] _ic329 = _ic;
double r_326 = 0;
V py_327 = default;
V k_328 = default;
if (_self318.IsNullish) _self318 = GlobalV;
r_326 = RB_26;
py_327 = GetC(b_177, "y", ref _ic329[42]);
k_328 = GetC(b_177, "k", ref _ic329[43]);
OpSetC(b_177, "vy", 0, ((V)((G_28 * ToNum(h_325)))), ref _ic329[44]);
OpSetC(b_177, "y", 0, ((V)((ToNum(GetC(b_177, "vy", ref _ic329[45])) * ToNum(h_325)))), ref _ic329[46]);
if (Truthy((k_328 is var _t330 && !Truthy(_t330) ? _t330 : (Lt(OpSetC(k_328, "t", 0, h_325, ref _ic329[47]), GetC(k_328, "T", ref _ic329[48])) ? V.True : V.False)))) {
double u_331 = 0;
u_331 = (ToNum(GetC(k_328, "t", ref _ic329[49])) / ToNum(GetC(k_328, "T", ref _ic329[50])));
SetC(b_177, "x", Add(GetC(k_328, "x0", ref _ic329[51]), ((V)((ToNum(GetC(k_328, "D", ref _ic329[52])) * (((1D - EASE_32) * u_331) + (EASE_32 * (1D - ((1D - u_331) * (1D - u_331))))))))), ref _ic329[53]);
SetC(b_177, "vx", ((V)(((ToNum(GetC(k_328, "D", ref _ic329[54])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_331)))) / ToNum(GetC(k_328, "T", ref _ic329[55]))))), ref _ic329[56]);
} else {
SetC(b_177, "k", V.Null, ref _ic329[57]);
OpSetC(b_177, "x", 0, ((V)((ToNum(GetC(b_177, "vx", ref _ic329[58])) * ToNum(h_325)))), ref _ic329[59]);
}
OpSetC(b_177, "rot", 0, ((V)(((ToNum(GetC(b_177, "vx", ref _ic329[60])) * ToNum(h_325)) / r_326))), ref _ic329[61]);
if (LtN(GetC(b_177, "x", ref _ic329[62]), r_326)) {
SetC(b_177, "k", V.Null, ref _ic329[63]);
SetC(b_177, "x", ((V)(r_326)), ref _ic329[64]);
SetC(b_177, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_177, "vx", ref _ic329[65]))) * 0.75))), ref _ic329[66]);
touched_172 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc332[11]);
}
if (GtN(GetC(b_177, "x", ref _ic329[67]), (LW_136 - r_326))) {
SetC(b_177, "k", V.Null, ref _ic329[68]);
SetC(b_177, "x", ((V)((LW_136 - r_326))), ref _ic329[69]);
SetC(b_177, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_177, "vx", ref _ic329[70])))) * 0.75))), ref _ic329[71]);
touched_172 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc332[12]);
}
{
foreach (V _k333 in new JsIter(hoops_164)) {
V o_334 = default;
o_334 = _k333;
if ((System.Math.Abs((ToNum(GetC(o_334, "y", ref _ic329[72])) - ToNum(GetC(b_177, "y", ref _ic329[73])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_177, "k", ref _ic329[74]) is var _t335 && !Truthy(_t335) ? _t335 : (LtN(GetC(b_177, "vy", ref _ic329[75]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k336 in new JsIter(Arr(((V)((ToNum(GetC(o_334, "x", ref _ic329[76])) - RR_27))), Add(GetC(o_334, "x", ref _ic329[77]), ((V)(RR_27)))))) {
V ex_337 = default;
ex_337 = _k336;
double nx_338 = 0;
double ny_339 = 0;
double d_340 = 0;
double m_341 = 0;
nx_338 = (ToNum(GetC(b_177, "x", ref _ic329[78])) - ToNum(ex_337));
ny_339 = (ToNum(GetC(b_177, "y", ref _ic329[79])) - ToNum(GetC(o_334, "y", ref _ic329[80])));
d_340 = Hypot(nx_338, ny_339);
m_341 = (r_326 + 3D);
if (((d_340 < m_341) && (d_340 > 0.000001))) {
double vn_342 = 0;
nx_338 = (nx_338 / d_340);
ny_339 = (ny_339 / d_340);
SetC(b_177, "k", V.Null, ref _ic329[81]);
OpSetC(b_177, "x", 0, ((V)((nx_338 * (m_341 - d_340)))), ref _ic329[82]);
OpSetC(b_177, "y", 0, ((V)((ny_339 * (m_341 - d_340)))), ref _ic329[83]);
vn_342 = ((ToNum(GetC(b_177, "vx", ref _ic329[84])) * nx_338) + (ToNum(GetC(b_177, "vy", ref _ic329[85])) * ny_339));
if ((vn_342 < 0D)) {
OpSetC(b_177, "vx", 1, ((V)(((1.55 * vn_342) * nx_338))), ref _ic329[86]);
OpSetC(b_177, "vy", 1, ((V)(((1.55 * vn_342) * ny_339))), ref _ic329[87]);
touched_172 = (true ? V.True : V.False);
if (((-vn_342) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc332[13]);
}
}
}
}
}
if ((((Lt(py_327, GetC(o_334, "y", ref _ic329[88])) && Ge(GetC(b_177, "y", ref _ic329[89]), GetC(o_334, "y", ref _ic329[90]))) && GtN(GetC(b_177, "vy", ref _ic329[91]), 0D)) && (System.Math.Abs((ToNum(GetC(b_177, "x", ref _ic329[92])) - ToNum(GetC(o_334, "x", ref _ic329[93])))) < (RR_27 - 3D)))) {
Call(land_197, V.Undef, o_334);
return default;
}
}
}
if (GtN(GetC(b_177, "y", ref _ic329[94]), ((cam_139 + VH_137) + 60D))) {
Call(die_199, V.Undef);
}
return default;
}, 1, "step", false);
land_197 = Fn((V _self343, int _argc344, V o_350, V _a347, V _a348, V _a349, V[] _rest345) => {
MC[] _mc356 = _mc;
IC[] _ic355 = _ic;
V swish_351 = default;
V sx_352 = default;
V sy_353 = default;
V keep_354 = default;
if (_self343.IsNullish) _self343 = GlobalV;
fly_168 = (false ? V.True : V.False);
SetC(o_350, "sway", ((V)(1D)), ref _ic355[95]);
if ((SEq(o_350, cur_166) || Gt(GetC(o_350, "y", ref _ic355[96]), GetC(cur_166, "y", ref _ic355[97])))) {
cur_166 = o_350;
Call(newMarker_192, V.Undef);
return default;
}
swish_351 = (!(Truthy(touched_172)) ? V.True : V.False);
sx_352 = Call(X_138, V.Undef, GetC(o_350, "x", ref _ic355[98]));
sy_353 = Call(Yy_140, V.Undef, GetC(o_350, "y", ref _ic355[99]));
coins_167 = Add(coins_167, ((V)(COIN_34)));
PostInc(ref climbed_169, 1D);
cur_166 = o_350;
cheerT_174 = t_173;
if (Truthy(swish_351)) {
PostInc(ref swishes_170, 1D);
}
InvokeC(ctx_130, "toast", ref _mc356[14], ((V)((Truthy(swish_351) ? "Swish!" : "Nice!"))), sx_352, ((V)((ToNum(sy_353) - 34D))), ((V)((Truthy(swish_351) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_198, V.Undef, sx_352, sy_353, ((V)(COIN_34)));
if (Truthy(swish_351)) {
Invoke(ctx_130, "burst", sx_352, sy_353, ((V)("star")), ((V)(8D)), Lit(ref _sh[16], _ln[16], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
}
InvokeC(SFX_22, "swish", ref _mc356[15]);
Call(GV("setTimeout", ref _ic355[102]), V.Undef, GetC(SFX_22, "score", ref _ic355[101]), ((V)(80D)));
keep_354 = InvokeC(hoops_164, "filter", ref _mc356[16], Fn((V _arrowThis364, int _argc357, V h_363, V _a360, V _a361, V _a362, V[] _rest358) => {
IC[] _ic365 = _ic;
return (Le(GetC(h_363, "y", ref _ic365[103]), Add(GetC(o_350, "y", ref _ic365[104]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_164, "filter", ref _mc356[18], Fn((V _arrowThis373, int _argc366, V h_372, V _a369, V _a370, V _a371, V[] _rest367) => {
MC[] _mc374 = _mc;
return (!(Truthy(InvokeC(keep_354, "includes", ref _mc374[17], h_372))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc356[19], dropHoop_187);
hoops_164 = keep_354;
Call(addHoops_188, V.Undef);
Call(newMarker_192, V.Undef);
Call(pill_193, V.Undef);
if (SEqN(climbed_169, 10D)) {
Call(GV("setTimeout", ref _ic355[105]), V.Undef, Fn((V _arrowThis388, int _argc382, V _a384, V _a385, V _a386, V _a387, V[] _rest383) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_198 = Fn((V _self389, int _argc390, V sx_396, V sy_397, V n_398, V _a395, V[] _rest391) => {
MC[] _mc405 = _mc;
V tx_399 = default;
V ty_400 = default;
if (_self389.IsNullish) _self389 = GlobalV;
{ Tup _t401 = CallT(pillXY_194, V.Undef).Listed();
tx_399 = _t401.Get(0);
ty_400 = _t401.Get(1);
}
{
double i_402 = 0;
i_402 = 0D;
while (true) {
if (!(Lt(((V)(i_402)), n_398))) break;
V g_404 = default;
g_404 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[17], _ln[17], ((V)("hidden"))), coinsL_153);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[18], _ln[18], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_404);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_404);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[20], _ln[20], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_404);
PushC(fly2_180, ref _mc405[20], Lit(ref _sh[21], _ln[21], g_404, Add(sx_396, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_397, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_399, ty_400, ((V)(((-i_402) * 0.1))), ((V)(0.6))));
i_402++;
}
}
return default;
}, 3, "spawnCoins", false);
die_199 = Fn((V _self406, int _argc407, V _a409, V _a410, V _a411, V _a412, V[] _rest408) => {
MC[] _mc413 = _mc;
if (_self406.IsNullish) _self406 = GlobalV;
if (Truthy(dead_171)) {
return default;
}
dead_171 = (true ? V.True : V.False);
fly_168 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc413[21]);
settled_179 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc413[22], coins_167);
InvokeC(ctx_130, "hint", ref _mc413[23], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc413[24], Lit(ref _sh[22], _ln[22], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_169).S((SEqN(climbed_169, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_170).S((SEqN(swishes_170, 1D) ? " swish" : " swishes")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_200 = Fn((V _self414, int _argc415, V dt_421, V _a418, V _a419, V _a420, V[] _rest416) => {
MC[] _mc429 = _mc;
IC[] _ic433 = _ic;
V gy_422 = default;
V seen_423 = default;
V o_424 = default;
V inside_425 = default;
V slot_426 = default;
V bx_427 = default;
V by_428 = default;
if (_self414.IsNullish) _self414 = GlobalV;
InvokeC(YG_16, "set", ref _mc429[25], clouds_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_142) + CT_142) % CT_142) - CT_142))))).S(")").End())));
gy_422 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_423 = (Lt(gy_422, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc429[26], yard_144, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_422)).S(")").End())));
InvokeC(YG_16, "set", ref _mc429[27], yard_144, ((V)("visibility")), ((V)((Lt(gy_422, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k430 in new JsIter(hoops_164)) {
V o_431 = default;
o_431 = _k430;
V tr_432 = default;
tr_432 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_431, "x", ref _ic433[106])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_431, "y", ref _ic433[107])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc429[28], GetC(o_431, "gB", ref _ic433[108]), ((V)("transform")), tr_432);
InvokeC(YG_16, "set", ref _mc429[29], GetC(o_431, "gF", ref _ic433[109]), ((V)("transform")), tr_432);
if (!SEq(GetC(o_431, "sway", ref _ic433[110]), GetC(o_431, "netSw", ref _ic433[111]))) {
SetC(o_431, "netSw", GetC(o_431, "sway", ref _ic433[112]), ref _ic433[113]);
InvokeC(GetC(o_431, "net", ref _ic433[114]), "setAttribute", ref _mc429[30], ((V)("d")), Call(netD_182, V.Undef, o_431));
}
}
}
o_424 = Call(next_189, V.Undef);
if (Truthy(((o_424 is var _t434 && !Truthy(_t434) ? _t434 : (!(Truthy(dead_171)) ? V.True : V.False)) is var _t436 && !Truthy(_t436) ? _t436 : ((!(Truthy(GetC(mk_178, "stop", ref _ic433[115]))) ? V.True : V.False) is var _t435 && Truthy(_t435) ? _t435 : fly_168)))) {
double r_437 = 0;
double pop_438 = 0;
r_437 = ((RB_26 * 1.3) * s_135);
pop_438 = (Truthy(GetC(mk_178, "stop", ref _ic433[117])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_178, "t", ref _ic433[116])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc429[31], tgt_148, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc429[32], tgt_148, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_178, "x", ref _ic433[118])))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(Call(Yy_140, V.Undef, (Truthy(GetC(mk_178, "stop", ref _ic433[121])) ? GetC(mk_178, "y", ref _ic433[119]) : GetC(o_424, "y", ref _ic433[120])))) - r_437) - (2D * s_135)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_437 * pop_438))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc429[33], tRed_155, ((V)("visibility")), ((V)((Truthy(GetC(mk_178, "stop", ref _ic433[122])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc429[34], tGold_156, ((V)("visibility")), ((V)((Truthy(GetC(mk_178, "stop", ref _ic433[123])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc429[35], tgt_148, ((V)("visibility")), ((V)("hidden")));
}
inside_425 = InvokeC(hoops_164, "some", ref _mc429[36], Fn((V _arrowThis446, int _argc439, V q_445, V _a442, V _a443, V _a444, V[] _rest440) => {
IC[] _ic447 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_177, "x", ref _ic447[124])) - ToNum(GetC(q_445, "x", ref _ic447[125])))) < RR_27) && GtN(GetC(b_177, "y", ref _ic447[126]), (ToNum(GetC(q_445, "y", ref _ic447[127])) - RB_26))) && Lt(GetC(b_177, "y", ref _ic447[128]), Add(GetC(q_445, "y", ref _ic447[129]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_426 = (Truthy(inside_425) ? slotA_150 : slotB_152);
if (!SEq(ballIn_160, slot_426)) {
ballIn_160 = slot_426;
InvokeC(slot_426, "appendChild", ref _mc429[37], ballB_157);
InvokeC(slot_426, "appendChild", ref _mc429[38], ballS_158);
}
bx_427 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_177, "x", ref _ic433[130])));
by_428 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_177, "y", ref _ic433[131])));
InvokeC(YG_16, "set", ref _mc429[39], ballB_157, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_427).S(" ").V(by_428).S(")").End())));
InvokeC(YG_16, "set", ref _mc429[40], ballS_158, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_427).S(" ").V(by_428).S(") rotate(").N(Round(((ToNum(GetC(b_177, "rot", ref _ic433[132])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_161, "hide", ref _mc429[41], (!(Truthy(seen_423)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc429[42], shK_149, ((V)("visibility")), ((V)((Truthy(seen_423) ? "visible" : "hidden"))));
if (Truthy(seen_423)) {
V kx_448 = default;
V cheer_449 = default;
double hop_450 = 0;
double ky_451 = 0;
double dx_452 = 0;
double dy_453 = 0;
double el_454 = 0;
V E_455 = default;
kx_448 = Call(X_138, V.Undef, ((V)(KXc_162)));
cheer_449 = ((((ToNum(t_173) - ToNum(cheerT_174)) < 1D) || !(Truthy(launched_175))) ? V.True : V.False);
hop_450 = (Truthy((cheer_449 is var _t456 && !Truthy(_t456) ? _t456 : launched_175)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_173) * 8D))) * 6D) : 0D);
ky_451 = (ToNum(Add(gy_422, ((V)((40D * s_135))))) - hop_450);
InvokeC(me_161, "set", ref _mc429[43], kx_448, ((V)(ky_451)), ((V)(KSZ_163)));
InvokeC(YG_16, "set", ref _mc429[44], shK_149, ((V)("cx")), Call(r2_21, V.Undef, kx_448));
InvokeC(YG_16, "set", ref _mc429[45], shK_149, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_422, ((V)((40D * s_135)))), ((V)(2D)))));
dx_452 = (ToNum(Call(X_138, V.Undef, GetC(b_177, "x", ref _ic433[133]))) - ToNum(kx_448));
dy_453 = ((ky_451 - (KSZ_163 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_177, "y", ref _ic433[134]))));
el_454 = FdLibm.Atan2(dy_453, Max(30D, System.Math.Abs(dx_452)));
E_455 = Lit(ref _sh[23], _ln[23], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_454 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_454 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_452 / 120D))), ((V)((-1D))), ((V)(1D))));
if (Truthy(dead_171)) {
Object_assign(E_455, Lit(ref _sh[24], _ln[24], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_449 is var _t457 && !Truthy(_t457) ? _t457 : launched_175))) {
double wv_458 = 0;
wv_458 = (FdLibm.Sin((ToNum(t_173) * 20D)) * 14D);
Object_assign(E_455, Lit(ref _sh[25], _ln[25], ((V)((150D + wv_458))), ((V)((150D - wv_458))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_450))));
} else {
if (!(Truthy(launched_175))) {
Object_assign(E_455, Lit(ref _sh[26], _ln[26], ((V)((60D + (FdLibm.Sin((ToNum(t_173) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_173) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
InvokeC(me_161, "pose", ref _mc429[46], E_455);
InvokeC(me_161, "yaw", ref _mc429[47], (Truthy(dead_171) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_452 / 6D))), ((V)((-35D))), ((V)(35D)))));
}
{
double i_459 = 0;
i_459 = (ToNum(GetLen(fly2_180)) - 1D);
while (true) {
if (!((i_459 >= 0D))) break;
V p_461 = default;
V q_462 = default;
V x_463 = default;
double y_464 = 0;
double k_465 = 0;
double w_466 = 0;
p_461 = GetIdx(fly2_180, i_459);
OpSetC(p_461, "t", 0, dt_421, ref _ic433[135]);
if (LtN(GetC(p_461, "t", ref _ic433[136]), 0D)) {
goto _cont460;
}
if (Ge(GetC(p_461, "t", ref _ic433[137]), GetC(p_461, "d", ref _ic433[138]))) {
InvokeC(GetC(p_461, "g", ref _ic433[139]), "remove", ref _mc429[48]);
InvokeC(fly2_180, "splice", ref _mc429[49], ((V)(i_459)), ((V)(1D)));
if (!(Truthy(settled_179))) {
InvokeC(ctx_130, "add", ref _mc429[50], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc429[51]);
goto _cont460;
}
q_462 = InvokeC(GetC(YG_16, "ease", ref _ic433[142]), "io", ref _mc429[52], ((V)((ToNum(GetC(p_461, "t", ref _ic433[140])) / ToNum(GetC(p_461, "d", ref _ic433[141]))))));
x_463 = Call(lerp_19, V.Undef, GetC(p_461, "sx", ref _ic433[143]), GetC(p_461, "tx", ref _ic433[144]), q_462);
y_464 = (ToNum(Call(lerp_19, V.Undef, GetC(p_461, "sy", ref _ic433[145]), GetC(p_461, "ty", ref _ic433[146]), q_462)) - (FdLibm.Sin((System.Math.PI * ToNum(q_462))) * 50D));
k_465 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_462)))));
w_466 = FdLibm.Cos((ToNum(GetC(p_461, "t", ref _ic433[147])) * 14D));
InvokeC(GetC(p_461, "g", ref _ic433[148]), "setAttribute", ref _mc429[53], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_461, "g", ref _ic433[149]), "setAttribute", ref _mc429[54], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_463)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_464)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_465 * Max(0.15, System.Math.Abs(w_466))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_465)))).S(")").End())));
_cont460: ;
i_459--;
}
}
return default;
}, 1, "view", false);
reset_201 = Fn((V _self467, int _argc468, V _a470, V _a471, V _a472, V _a473, V[] _rest469) => {
MC[] _mc475 = _mc;
IC[] _ic486 = _ic;
V h0_474 = default;
if (_self467.IsNullish) _self467 = GlobalV;
if (Truthy(hoops_164)) {
InvokeC(hoops_164, "forEach", ref _mc475[55], dropHoop_187);
}
InvokeC(fly2_180, "forEach", ref _mc475[57], Fn((V _arrowThis483, int _argc476, V p_482, V _a479, V _a480, V _a481, V[] _rest477) => {
MC[] _mc485 = _mc;
IC[] _ic484 = _ic;
return InvokeC(GetC(p_482, "g", ref _ic484[150]), "remove", ref _mc485[56]);
}, 1, "", true));
fly2_180 = Arr();
h0_474 = Call(mkHoop_186, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_164 = Arr(h0_474);
made_165 = ((V)(1D));
cur_166 = h0_474;
coins_167 = ((V)(0D));
climbed_169 = ((V)(0D));
swishes_170 = ((V)(0D));
dead_171 = (false ? V.True : V.False);
fly_168 = (false ? V.True : V.False);
touched_172 = (false ? V.True : V.False);
t_173 = ((V)(0D));
cheerT_174 = ((V)((-9D)));
launched_175 = (false ? V.True : V.False);
acc_176 = ((V)(0D));
settled_179 = (false ? V.True : V.False);
b_177 = Lit(ref _sh[27], _ln[27], GetC(h0_474, "x", ref _ic486[151]), Add(GetC(h0_474, "y", ref _ic486[152]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_188, V.Undef);
cam_139 = (ToNum(GetC(h0_474, "y", ref _ic486[153])) - (VH_137 * AT_25));
Call(newMarker_192, V.Undef);
Call(view_200, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t487 = ctx_130;
if (_t487.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t487));
{ V _t488 = Get(_t487, "bg");
bg_131 = _t488; }
{ V _t489 = Get(_t487, "fg");
fg_132 = _t489; }
{ V _t490 = Get(_t487, "W");
W_133 = _t490; }
{ V _t491 = Get(_t487, "H");
H_134 = _t491; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis499, int _argc492, V x_498, V _a495, V _a496, V _a497, V[] _rest493) => {
return ((V)((ToNum(x_498) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis507, int _argc500, V y_506, V _a503, V _a504, V _a505, V[] _rest501) => {
return ((V)(((ToNum(y_506) - cam_139) * s_135)));
}, 1, "", true);
ST_141 = GetC(YG_16, "ST", ref _ic508[154]);
Invoke(ST_141, "sky", bg_131, ((V)((-20D))), Add(H_134, ((V)(20D))), ((V)((ToNum(W_133) * 0.62))), ((V)((ToNum(H_134) * 0.2))), ((V)(1D)));
CT_142 = 720D;
clouds_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k509 in new JsIter(Arr(((V)(0D)), ((V)(CT_142))))) {
V y0_510 = default;
y0_510 = _k509;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc526[59], Fn((V _arrowThis524, int _argc511, V _a513, V _a514, V _a515, V _a516, V[] _rest512) => {
MC[] _mc525 = _mc;
V x_519 = default;
V y_521 = default;
V k_523 = default;
{ V _t517 = ListOf(_a513);
{ V _t518 = GetIdx(_t517, 0D);
x_519 = _t518; }
{ V _t520 = GetIdx(_t517, 1D);
y_521 = _t520; }
{ V _t522 = GetIdx(_t517, 2D);
k_523 = _t522; }
}
return InvokeC(ST_141, "cloud", ref _mc525[58], clouds_143, Call(r2_21, V.Undef, ((V)((ToNum(x_519) * ToNum(W_133))))), Add(y0_510, y_521), k_523);
}, 1, "", true));
}
}
yard_144 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
HS_145 = Arr(Arr(((V)((ToNum(W_133) * 0.22))), ((V)(1D))), Arr(((V)((ToNum(W_133) * 0.78))), ((V)(0.85))));
inHouse_146 = Fn((V _arrowThis534, int _argc527, V x_533, V _a530, V _a531, V _a532, V[] _rest528) => {
MC[] _mc547 = _mc;
return InvokeC(HS_145, "some", ref _mc547[60], Fn((V _arrowThis546, int _argc535, V _a537, V _a538, V _a539, V _a540, V[] _rest536) => {
V hx_543 = default;
V k_545 = default;
{ V _t541 = ListOf(_a537);
{ V _t542 = GetIdx(_t541, 0D);
hx_543 = _t542; }
{ V _t544 = GetIdx(_t541, 1D);
k_545 = _t544; }
}
return ((System.Math.Abs((ToNum(x_533) - ToNum(hx_543))) < ((75D * ToNum(k_545)) - 10D)) ? V.True : V.False);
}, 1, "", true));
}, 1, "", true);
InvokeC(ST_141, "P", ref _mc526[61], yard_144, ((V)(JsStrBuf.Begin().S("M-10 0V-16Q").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.25))))).S(" -28 ").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.5))))).S(" -17T").V(Call(r2_21, V.Undef, Add(W_133, ((V)(10D))))).S(" -16V0Z").End())), ((V)("#cfe7bf")));
Invoke(ST_141, "trees", yard_144, ((V)(18D)), Add(W_133, ((V)(30D))), ((V)((-12D))), ((V)(50D)), ((V)(0.5)), GetC(ST_141, "PALE", ref _ic508[155]), ((V)(11D)));
Invoke(ST_141, "trees", yard_144, ((V)(30D)), Add(W_133, ((V)(40D))), ((V)((-6D))), ((V)(62D)), ((V)(0.72)), GetC(ST_141, "MID", ref _ic508[156]), ((V)(3D)));
Invoke(ST_141, "trees", yard_144, ((V)(20D)), Add(W_133, ((V)(40D))), ((V)(2D)), ((V)(72D)), ((V)(1D)), GetC(ST_141, "LIVE", ref _ic508[157]), ((V)(5D)), inHouse_146);
InvokeC(HS_145, "forEach", ref _mc526[62], Fn((V _arrowThis560, int _argc548, V _a550, V i_554, V _a552, V _a553, V[] _rest549) => {
IC[] _ic561 = _ic;
V x_557 = default;
V k_559 = default;
{ V _t555 = ListOf(_a550);
{ V _t556 = GetIdx(_t555, 0D);
x_557 = _t556; }
{ V _t558 = GetIdx(_t555, 1D);
k_559 = _t558; }
}
return Invoke(ST_141, "house", yard_144, x_557, ((V)((-30D))), k_559, GetK(GetC(ST_141, "HOUSES", ref _ic561[158]), i_554));
}, 2, "", true));
Invoke(ST_141, "fence", yard_144, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)((-38D))), ((V)(40D)), inHouse_146);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[28], _ln[28], ((V)((-20D))), ((V)(0D)), Add(W_133, ((V)(40D))), ((V)(260D)), ((V)("url(#ygGrassS)"))), yard_144);
Invoke(ST_141, "lawn", yard_144, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)(0D)), ((V)(92D)), Lit(ref _sh[29], _ln[29], ((V)(50D))));
hoopsB_147 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
tgt_148 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
shK_149 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[30], _ln[30], ((V)(26D)), ((V)(5D)), ((V)("#3a2a55")), ((V)(0.18))), bg_131);
slotA_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
hoopsF_151 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
slotB_152 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
coinsL_153 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
tSh_154 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[31], _ln[31], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgt_148);
tRed_155 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgt_148);
tGold_156 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[32], _ln[32], ((V)("hidden"))), tgt_148);
InvokeC(Arr(Arr(tRed_155, ((V)("#e8332e"))), Arr(tGold_156, ((V)("#ffb800")))), "forEach", ref _mc526[64], Fn((V _arrowThis573, int _argc562, V _a564, V _a565, V _a566, V _a567, V[] _rest563) => {
MC[] _mc586 = _mc;
V g_570 = default;
V red_572 = default;
{ V _t568 = ListOf(_a564);
{ V _t569 = GetIdx(_t568, 0D);
g_570 = _t569; }
{ V _t571 = GetIdx(_t568, 1D);
red_572 = _t571; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[33], _ln[33], ((V)(1D)), red_572, ((V)("#3d1268")), ((V)(0.14))), g_570);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_572), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_572)), "forEach", ref _mc586[63], Fn((V _arrowThis585, int _argc574, V _a576, V _a577, V _a578, V _a579, V[] _rest575) => {
V q_582 = default;
V c_584 = default;
{ V _t580 = ListOf(_a576);
{ V _t581 = GetIdx(_t580, 0D);
q_582 = _t581; }
{ V _t583 = GetIdx(_t580, 1D);
c_584 = _t583; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], q_582, c_584), g_570);
}, 1, "", true));
return default;
}, 1, "", true));
ballB_157 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_152);
ballS_158 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_152);
R0_159 = (RB_26 * s_135);
ballIn_160 = slotB_152;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[35], _ln[35], Call(r2_21, V.Undef, ((V)(R0_159))), ((V)("url(#ygBall)"))), ballB_157);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[36], _ln[36], Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_159 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_159 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_157);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[37], _ln[37], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_159))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_159)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_159))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_159)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_159) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_159 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_158);
me_161 = InvokeC(ctx_130, "creature", ref _mc526[65], GetC(ctx_130, "playerKey", ref _ic508[159]), Lit(ref _sh[38], _ln[38], ((V)(0D))));
KXc_162 = ((LW_136 / 2D) + 150D);
KSZ_163 = 118D;
hoops_164 = V.Undef;
made_165 = V.Undef;
cur_166 = V.Undef;
coins_167 = V.Undef;
fly_168 = V.Undef;
climbed_169 = V.Undef;
swishes_170 = V.Undef;
dead_171 = V.Undef;
touched_172 = V.Undef;
t_173 = V.Undef;
cheerT_174 = V.Undef;
launched_175 = V.Undef;
acc_176 = V.Undef;
b_177 = V.Undef;
mk_178 = V.Undef;
settled_179 = V.Undef;
fly2_180 = Arr();
live_181 = (false ? V.True : V.False);
HI_183 = ((V)("#4b3b22"));
GT_184 = ((V)("#e0a21c"));
mkHoop_186 = Fn((V _arrowThis596, int _argc587, V x_593, V y_594, V vx_595, V _a592, V[] _rest588) => {
V o_597 = default;
o_597 = Lit(ref _sh[39], _ln[39], x_593, y_594, vx_595, ((V)(0D)));
Call(drawHoop_185, V.Undef, o_597);
return o_597;
return default;
}, 3, "", true);
dropHoop_187 = Fn((V _arrowThis605, int _argc598, V o_604, V _a601, V _a602, V _a603, V[] _rest599) => {
MC[] _mc607 = _mc;
IC[] _ic606 = _ic;
InvokeC(GetC(o_604, "gB", ref _ic606[160]), "remove", ref _mc607[66]);
InvokeC(GetC(o_604, "gF", ref _ic606[161]), "remove", ref _mc607[67]);
return default;
}, 1, "", true);
next_189 = Fn((V _arrowThis614, int _argc608, V _a610, V _a611, V _a612, V _a613, V[] _rest609) => {
MC[] _mc634 = _mc;
return InvokeC(InvokeC(hoops_164, "filter", ref _mc634[68], Fn((V _arrowThis632, int _argc625, V o_631, V _a628, V _a629, V _a630, V[] _rest626) => {
IC[] _ic633 = _ic;
return (LtN(GetC(o_631, "y", ref _ic633[164]), (ToNum(GetC(cur_166, "y", ref _ic633[165])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc634[69], Fn((V _arrowThis623, int _argc615, V a_621, V o_622, V _a619, V _a620, V[] _rest616) => {
IC[] _ic624 = _ic;
return ((!(Truthy(a_621)) || Gt(GetC(o_622, "y", ref _ic624[162]), GetC(a_621, "y", ref _ic624[163]))) ? o_622 : a_621);
}, 2, "", true), V.Null);
}, 0, "", true);
range_190 = FnTup((V _arrowThis641, int _argc635, V _a637, V _a638, V _a639, V _a640, V[] _rest636) => {
double c_642 = 0;
c_642 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_642 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_642 + 250D)))));
return default;
}, 0, "", true);
speed_191 = Fn((V _arrowThis649, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_169))))));
}, 0, "", true);
api_202 = NewObj(10).Put("start", Fn((V _self650, int _argc651, V _a653, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc657 = _mc;
if (_self650.IsNullish) _self650 = GlobalV;
live_181 = (true ? V.True : V.False);
Call(reset_201, V.Undef);
Call(pill_193, V.Undef);
InvokeC(ctx_130, "hint", ref _mc657[70], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self658, int _argc659, V dt_665, V _a662, V _a663, V _a664, V[] _rest660) => {
IC[] _ic666 = _ic;
if (_self658.IsNullish) _self658 = GlobalV;
t_173 = Add(t_173, dt_665);
if (Truthy(live_181)) {
OpSetC(mk_178, "t", 0, dt_665, ref _ic666[166]);
{
foreach (V _k667 in new JsIter(hoops_164)) {
V o_668 = default;
o_668 = _k667;
SetC(o_668, "sway", ((V)(Max(0D, (ToNum(GetC(o_668, "sway", ref _ic666[167])) - (ToNum(dt_665) * 2D))))), ref _ic666[168]);
if (Truthy(GetC(o_668, "vx", ref _ic666[169]))) {
V lo_669 = default;
V hi_670 = default;
OpSetC(o_668, "x", 0, ((V)((ToNum(GetC(o_668, "vx", ref _ic666[170])) * ToNum(dt_665)))), ref _ic666[171]);
{ Tup _t671 = CallT(range_190, V.Undef).Listed();
lo_669 = _t671.Get(0);
hi_670 = _t671.Get(1);
}
if (Lt(GetC(o_668, "x", ref _ic666[172]), lo_669)) {
SetC(o_668, "x", lo_669, ref _ic666[173]);
SetC(o_668, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_668, "vx", ref _ic666[174]))))), ref _ic666[175]);
}
if (Gt(GetC(o_668, "x", ref _ic666[176]), hi_670)) {
SetC(o_668, "x", hi_670, ref _ic666[177]);
SetC(o_668, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_668, "vx", ref _ic666[178])))))), ref _ic666[179]);
}
}
}
}
if ((!(Truthy(GetC(mk_178, "stop", ref _ic666[180]))) && !(Truthy(dead_171)))) {
V lo_672 = default;
V hi_673 = default;
{ Tup _t674 = CallT(range_190, V.Undef).Listed();
lo_672 = _t674.Get(0);
hi_673 = _t674.Get(1);
}
OpSetC(mk_178, "x", 0, ((V)(((ToNum(GetC(mk_178, "dir", ref _ic666[181])) * ToNum(Call(speed_191, V.Undef))) * ToNum(dt_665)))), ref _ic666[182]);
if (Lt(GetC(mk_178, "x", ref _ic666[183]), lo_672)) {
SetC(mk_178, "x", lo_672, ref _ic666[184]);
SetC(mk_178, "dir", ((V)(1D)), ref _ic666[185]);
}
if (Gt(GetC(mk_178, "x", ref _ic666[186]), hi_673)) {
SetC(mk_178, "x", hi_673, ref _ic666[187]);
SetC(mk_178, "dir", ((V)((-1D))), ref _ic666[188]);
}
}
if (Truthy(fly_168)) {
acc_176 = Add(acc_176, dt_665);
while (Truthy((((GeN(acc_176, (1D / 240D)) ? V.True : V.False) is var _t675 && !Truthy(_t675) ? _t675 : fly_168) is var _t676 && !Truthy(_t676) ? _t676 : (!(Truthy(dead_171)) ? V.True : V.False)))) {
acc_176 = ((V)((ToNum(acc_176) - (1D / 240D))));
Call(step_196, V.Undef, ((V)((1D / 240D))));
}
} else {
if (!(Truthy(dead_171))) {
SetC(b_177, "x", GetC(cur_166, "x", ref _ic666[189]), ref _ic666[190]);
SetC(b_177, "y", Add(GetC(cur_166, "y", ref _ic666[191]), ((V)(9D))), ref _ic666[192]);
}
}
if (!(Truthy(dead_171))) {
cam_139 = (cam_139 + (((ToNum(GetC(cur_166, "y", ref _ic666[193])) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_665) * 3.5))));
} else {
if (LtN(GetC(b_177, "y", ref _ic666[194]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_177, "vy", 0, ((V)((G_28 * ToNum(dt_665)))), ref _ic666[195]);
OpSetC(b_177, "y", 0, ((V)((ToNum(GetC(b_177, "vy", ref _ic666[196])) * ToNum(dt_665)))), ref _ic666[197]);
OpSetC(b_177, "x", 0, ((V)((ToNum(GetC(b_177, "vx", ref _ic666[198])) * ToNum(dt_665)))), ref _ic666[199]);
}
}
}
Call(view_200, V.Undef, dt_665);
return default;
}, 1, "update", false)).Put("down", down_195).Put("key", Fn((V _self677, int _argc678, V k_684, V dn_685, V _a682, V _a683, V[] _rest679) => {
if (_self677.IsNullish) _self677 = GlobalV;
if ((SEqS(k_684, " ") || SEqS(k_684, "Enter"))) {
if (Truthy(dn_685)) {
Call(down_195, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self686, int _argc687, V _a689, V _a690, V _a691, V _a692, V[] _rest688) => {
if (_self686.IsNullish) _self686 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self693, int _argc694, V _a696, V _a697, V _a698, V _a699, V[] _rest695) => {
if (_self693.IsNullish) _self693 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self700, int _argc701, V _a703, V _a704, V _a705, V _a706, V[] _rest702) => {
MC[] _mc717 = _mc;
if (_self700.IsNullish) _self700 = GlobalV;
InvokeC(fly2_180, "forEach", ref _mc717[72], Fn((V _arrowThis714, int _argc707, V p_713, V _a710, V _a711, V _a712, V[] _rest708) => {
MC[] _mc716 = _mc;
IC[] _ic715 = _ic;
return InvokeC(GetC(p_713, "g", ref _ic715[200]), "remove", ref _mc716[71]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis724, int _argc718, V _a720, V _a721, V _a722, V _a723, V[] _rest719) => {
IC[] _ic726 = _ic;
V o_725 = default;
o_725 = Call(next_189, V.Undef);
return Lit(ref _sh[43], _ln[43], climbed_169, coins_167, swishes_170, dead_171, fly_168, Lit(ref _sh[40], _ln[40], GetC(mk_178, "x", ref _ic726[201]), GetC(mk_178, "dir", ref _ic726[202]), GetC(mk_178, "stop", ref _ic726[203])), Call(speed_191, V.Undef), Call(range_190, V.Undef), (Truthy(o_725) ? Lit(ref _sh[41], _ln[41], GetC(o_725, "x", ref _ic726[204]), GetC(o_725, "y", ref _ic726[205]), GetC(o_725, "vx", ref _ic726[206])) : V.Null), Lit(ref _sh[42], _ln[42], GetC(b_177, "x", ref _ic726[207]), GetC(b_177, "y", ref _ic726[208])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis734, int _argc727, V tx_733, V _a730, V _a731, V _a732, V[] _rest728) => {
IC[] _ic738 = _ic;
V o_735 = default;
double top_736 = 0;
double vy_737 = 0;
o_735 = Call(next_189, V.Undef);
if (!(Truthy(o_735))) {
return ((V)(0D));
}
top_736 = (Min(ToNum(GetC(b_177, "y", ref _ic738[209])), ToNum(GetC(o_735, "y", ref _ic738[210]))) - APEX_30);
vy_737 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_177, "y", ref _ic738[211])) - top_736))));
return ((V)((((-vy_737) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_735, "y", ref _ic738[212])) - top_736)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis745, int _argc739, V _a741, V _a742, V _a743, V _a744, V[] _rest740) => {
return Call(down_195, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_201, V.Undef);
return api_202;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[213]);
at_38 = InvokeC(L_37, "findIndex", ref _mc746[74], Fn((V _arrowThis754, int _argc747, V x_753, V _a750, V _a751, V _a752, V[] _rest748) => {
IC[] _ic755 = _ic;
return (SEqS(GetC(x_753, "id", ref _ic755[214]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc746[75], Fn((V _arrowThis763, int _argc756, V x_762, V _a759, V _a760, V _a761, V[] _rest757) => {
IC[] _ic764 = _ic;
return (SEqS(GetC(x_762, "id", ref _ic764[215]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc746[77], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc746[76], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
