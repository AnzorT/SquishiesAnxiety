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
_ic = NewIC(215);
_mc = NewMC(81);
_sh = new Shape[49];
_ln = new string[][] {
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "pitch", "ly", "lx", "open", "smile", "hap", "noArm" },
new string[] { "x", "y", "width", "height", "rx", "fill", "fill-opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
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
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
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
MC[] _mc747 = _mc;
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
InvokeC(YG_16, "add", ref _mc747[76], NewObj(10).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc531 = _mc;
IC[] _ic513 = _ic;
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
double BW_144 = 0;
double BX0_145 = 0;
double BX1_146 = 0;
V FH_147 = default;
double NF_148 = 0;
V tower_149 = default;
V yard_150 = default;
V onTower_151 = default;
V hoopsB_152 = default;
V tgt_153 = default;
V shK_154 = default;
V slotA_155 = default;
V hoopsF_156 = default;
V slotB_157 = default;
V coinsL_158 = default;
V tSh_159 = default;
V tRed_160 = default;
V tGold_161 = default;
V ballB_162 = default;
V ballS_163 = default;
double R0_164 = 0;
V ballIn_165 = default;
V me_166 = default;
double KXc_167 = 0;
double KSZ_168 = 0;
V hoops_169 = default;
V made_170 = default;
V cur_171 = default;
V coins_172 = default;
V fly_173 = default;
V climbed_174 = default;
V swishes_175 = default;
V dead_176 = default;
V touched_177 = default;
V t_178 = default;
V cheerT_179 = default;
V launched_180 = default;
V acc_181 = default;
V b_182 = default;
V mk_183 = default;
V settled_184 = default;
V fly2_185 = default;
V live_186 = default;
V netD_187 = default;
V HI_188 = default;
V GT_189 = default;
V drawHoop_190 = default;
V mkHoop_191 = default;
V dropHoop_192 = default;
V addHoops_193 = default;
V next_194 = default;
V range_195 = default;
V speed_196 = default;
V newMarker_197 = default;
V pill_198 = default;
V pillXY_199 = default;
V down_200 = default;
V step_201 = default;
V land_202 = default;
V spawnCoins_203 = default;
V die_204 = default;
V view_205 = default;
V reset_206 = default;
V api_207 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_187 = Fn((V _self208, int _argc209, V o_215, V _a212, V _a213, V _a214, V[] _rest210) => {
IC[] _ic221 = _ic;
double R_216 = 0;
V sw_217 = default;
double d_218 = 0;
double bw_219 = 0;
JsStrBuf p_220 = null;
if (_self208.IsNullish) _self208 = GlobalV;
R_216 = RR_27;
sw_217 = GetC(o_215, "sway", ref _ic221[12]);
d_218 = ((R_216 * 1.15) * (1D + (ToNum(sw_217) * 0.25)));
bw_219 = ((R_216 * 0.58) * (1D - (ToNum(sw_217) * 0.15)));
p_220 = JsStrBuf.Local("");
{
double i_222 = 0;
i_222 = 0D;
while (true) {
if (!((i_222 <= 6D))) break;
double u_224 = 0;
u_224 = (i_222 / 6D);
p_220.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_216) + ((2D * R_216) * u_224)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_219) + ((2D * bw_219) * u_224)) + ((ToNum(sw_217) * R_216) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_218))));
i_222++;
}
}
{
double j_225 = 0;
j_225 = 1D;
while (true) {
if (!((j_225 <= 2D))) break;
double f_227 = 0;
V w_228 = default;
f_227 = (j_225 / 3D);
w_228 = Call(lerp_19, V.Undef, ((V)(R_216)), ((V)(bw_219)), ((V)(f_227)));
p_220.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_228)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_218 * f_227))))).S("L").V(Call(r2_21, V.Undef, w_228)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_218 * f_227)))));
j_225++;
}
}
return ((V)(p_220.Str));
return default;
}, 1, "netD", false);
drawHoop_190 = Fn((V _self229, int _argc230, V o_236, V _a233, V _a234, V _a235, V[] _rest231) => {
IC[] _ic242 = _ic;
V g_237 = default;
V ry_238 = default;
V rb_239 = default;
V rf_240 = default;
V f_241 = default;
if (_self229.IsNullish) _self229 = GlobalV;
g_237 = SetC(o_236, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_152), ref _ic242[13]);
ry_238 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
rb_239 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_238).S(" 0 0 1 ").N(RR_27).S(" 0").End()));
rf_240 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_238).S(" 0 0 0 ").N(RR_27).S(" 0").End()));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-61D))), ((V)((-66D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), HI_188, ((V)(0.2))), g_237);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("#fffdf5")), HI_188, ((V)(5D))), g_237);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("none")), GT_189, ((V)(2.6))), g_237);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], ((V)((-20D))), ((V)((-42D))), ((V)(40D)), ((V)(29D)), ((V)("none")), GT_189, ((V)(2.2))), g_237);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], ((V)((-5D))), ((V)((-13D))), ((V)(10D)), ((V)(13D)), GT_189, HI_188, ((V)(1.2))), g_237);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], rb_239, ((V)("none")), HI_188, ((V)(7.2)), ((V)("round"))), g_237);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], rb_239, ((V)("none")), ((V)("#c98f14")), ((V)(4.8)), ((V)("round"))), g_237);
f_241 = SetC(o_236, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_156), ref _ic242[14]);
SetC(o_236, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], Call(netD_187, V.Undef, o_236), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_241), ref _ic242[15]);
SetC(o_236, "netSw", ((V)(0D)), ref _ic242[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], rf_240, ((V)("none")), HI_188, ((V)(7.8)), ((V)("round"))), f_241);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], rf_240, ((V)("none")), ((V)("#ffcf33")), ((V)(5.4)), ((V)("round"))), f_241);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], rf_240, ((V)("none")), ((V)("#fff3b0")), ((V)(1.6)), ((V)("round")), ((V)("translate(0 -1.2)"))), f_241);
return default;
}, 1, "drawHoop", false);
addHoops_193 = Fn((V _self243, int _argc244, V _a246, V _a247, V _a248, V _a249, V[] _rest245) => {
MC[] _mc259 = _mc;
IC[] _ic265 = _ic;
if (_self243.IsNullish) _self243 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_169, "filter", ref _mc259[2], Fn((V _arrowThis257, int _argc250, V h_256, V _a253, V _a254, V _a255, V[] _rest251) => {
IC[] _ic258 = _ic;
return (Lt(GetC(h_256, "y", ref _ic258[17]), GetC(cur_171, "y", ref _ic258[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_260 = default;
double n_261 = 0;
double c_262 = 0;
V x_263 = default;
double vx_264 = 0;
p_260 = GetIdx(hoops_169, (ToNum(GetLen(hoops_169)) - 1D));
n_261 = PostInc(ref made_170, 1D);
c_262 = (LW_136 / 2D);
x_263 = Call(cl_18, V.Undef, (LtN(GetC(p_260, "x", ref _ic265[19]), c_262) ? Add(((V)(c_262)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_262 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_264 = ((n_261 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic265[20]), "random", ref _mc259[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_261 - SLIDE_33)))))))) : 0D);
PushC(hoops_169, ref _mc259[4], Call(mkHoop_191, V.Undef, x_263, ((V)((ToNum(GetC(p_260, "y", ref _ic265[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_264))));
}
return default;
}, 0, "addHoops", false);
newMarker_197 = Fn((V _self266, int _argc267, V _a269, V _a270, V _a271, V _a272, V[] _rest268) => {
IC[] _ic278 = _ic;
V lo_273 = default;
V hi_274 = default;
V o_275 = default;
V right_276 = default;
if (_self266.IsNullish) _self266 = GlobalV;
{ Tup _t277 = CallT(range_195, V.Undef).Listed();
lo_273 = _t277.Get(0);
hi_274 = _t277.Get(1);
}
o_275 = Call(next_194, V.Undef);
right_276 = ((!(Truthy(o_275)) || GeN(GetC(o_275, "x", ref _ic278[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_183 = Lit(ref _sh[13], _ln[13], (Truthy(right_276) ? hi_274 : lo_273), ((V)((Truthy(right_276) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_198 = Fn((V _self279, int _argc280, V _a282, V _a283, V _a284, V _a285, V[] _rest281) => {
MC[] _mc286 = _mc;
if (_self279.IsNullish) _self279 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc286[5], ((V)(JsStrBuf.Begin().S("Hoops ").V(climbed_174).End())));
return default;
}, 0, "pill", false);
pillXY_199 = FnTup((V _self287, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
MC[] _mc299 = _mc;
IC[] _ic298 = _ic;
if (_self287.IsNullish) _self287 = GlobalV;
try {
V st_294 = default;
V p_295 = default;
V r_296 = default;
V R_297 = default;
st_294 = GetC(fg_132, "parentNode", ref _ic298[23]);
p_295 = InvokeC(st_294, "querySelector", ref _mc299[6], ((V)(".yg-score")));
r_296 = (p_295 is var _t300 && !Truthy(_t300) ? _t300 : InvokeC(p_295, "getBoundingClientRect", ref _mc299[7]));
R_297 = InvokeC(st_294, "getBoundingClientRect", ref _mc299[8]);
if (Truthy(((r_296 is var _t301 && !Truthy(_t301) ? _t301 : (GtN(GetC(r_296, "width", ref _ic298[24]), 0D) ? V.True : V.False)) is var _t302 && !Truthy(_t302) ? _t302 : (GtN(GetC(R_297, "width", ref _ic298[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_296, "left", ref _ic298[26]), ((V)((ToNum(GetC(r_296, "width", ref _ic298[27])) / 2D))))) - ToNum(GetC(R_297, "left", ref _ic298[28]))) / ToNum(GetC(R_297, "width", ref _ic298[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_296, "top", ref _ic298[30]), ((V)((ToNum(GetC(r_296, "height", ref _ic298[31])) / 2D))))) - ToNum(GetC(R_297, "top", ref _ic298[32]))) / ToNum(GetC(R_297, "height", ref _ic298[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex303) {
V e_304 = default;
e_304 = Caught(_ex303);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_200 = Fn((V _self305, int _argc306, V _a308, V _a309, V _a310, V _a311, V[] _rest307) => {
MC[] _mc322 = _mc;
IC[] _ic318 = _ic;
V o_312 = default;
V tx_313 = default;
V ty_314 = default;
double top_315 = 0;
double vy_316 = 0;
double T_317 = 0;
if (_self305.IsNullish) _self305 = GlobalV;
o_312 = Call(next_194, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic318[34]))) ? V.True : V.False) is var _t319 && Truthy(_t319) ? _t319 : fly_173) is var _t320 && Truthy(_t320) ? _t320 : dead_176) is var _t321 && Truthy(_t321) ? _t321 : (!(Truthy(o_312)) ? V.True : V.False)))) {
return default;
}
tx_313 = GetC(mk_183, "x", ref _ic318[35]);
ty_314 = GetC(o_312, "y", ref _ic318[36]);
top_315 = (Min(ToNum(GetC(b_182, "y", ref _ic318[37])), ToNum(ty_314)) - APEX_30);
vy_316 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic318[38])) - top_315))));
T_317 = (((-vy_316) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_314) - top_315)) / G_28)));
Object_assign(b_182, Lit(ref _sh[15], _ln[15], ((V)((((ToNum(tx_313) - ToNum(GetC(b_182, "x", ref _ic318[39]))) / T_317) * (1D + EASE_32)))), ((V)(vy_316)), Lit(ref _sh[14], _ln[14], GetC(b_182, "x", ref _ic318[40]), ((V)((ToNum(tx_313) - ToNum(GetC(b_182, "x", ref _ic318[41]))))), ((V)(T_317)), ((V)(0D)))));
Object_assign(mk_183, Lit(ref _sh[16], _ln[16], (true ? V.True : V.False), ty_314, ((V)(0D))));
fly_173 = (true ? V.True : V.False);
touched_177 = (false ? V.True : V.False);
if (!(Truthy(launched_180))) {
InvokeC(ctx_130, "hint", ref _mc322[9], ((V)("")));
}
launched_180 = (true ? V.True : V.False);
acc_181 = ((V)(0D));
InvokeC(SFX_22, "tap", ref _mc322[10]);
return default;
}, 0, "down", false);
step_201 = Fn((V _self323, int _argc324, V h_330, V _a327, V _a328, V _a329, V[] _rest325) => {
MC[] _mc337 = _mc;
IC[] _ic334 = _ic;
double r_331 = 0;
V py_332 = default;
V k_333 = default;
if (_self323.IsNullish) _self323 = GlobalV;
r_331 = RB_26;
py_332 = GetC(b_182, "y", ref _ic334[42]);
k_333 = GetC(b_182, "k", ref _ic334[43]);
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(h_330)))), ref _ic334[44]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic334[45])) * ToNum(h_330)))), ref _ic334[46]);
if (Truthy((k_333 is var _t335 && !Truthy(_t335) ? _t335 : (Lt(OpSetC(k_333, "t", 0, h_330, ref _ic334[47]), GetC(k_333, "T", ref _ic334[48])) ? V.True : V.False)))) {
double u_336 = 0;
u_336 = (ToNum(GetC(k_333, "t", ref _ic334[49])) / ToNum(GetC(k_333, "T", ref _ic334[50])));
SetC(b_182, "x", Add(GetC(k_333, "x0", ref _ic334[51]), ((V)((ToNum(GetC(k_333, "D", ref _ic334[52])) * (((1D - EASE_32) * u_336) + (EASE_32 * (1D - ((1D - u_336) * (1D - u_336))))))))), ref _ic334[53]);
SetC(b_182, "vx", ((V)(((ToNum(GetC(k_333, "D", ref _ic334[54])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_336)))) / ToNum(GetC(k_333, "T", ref _ic334[55]))))), ref _ic334[56]);
} else {
SetC(b_182, "k", V.Null, ref _ic334[57]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic334[58])) * ToNum(h_330)))), ref _ic334[59]);
}
OpSetC(b_182, "rot", 0, ((V)(((ToNum(GetC(b_182, "vx", ref _ic334[60])) * ToNum(h_330)) / r_331))), ref _ic334[61]);
if (LtN(GetC(b_182, "x", ref _ic334[62]), r_331)) {
SetC(b_182, "k", V.Null, ref _ic334[63]);
SetC(b_182, "x", ((V)(r_331)), ref _ic334[64]);
SetC(b_182, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic334[65]))) * 0.75))), ref _ic334[66]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc337[11]);
}
if (GtN(GetC(b_182, "x", ref _ic334[67]), (LW_136 - r_331))) {
SetC(b_182, "k", V.Null, ref _ic334[68]);
SetC(b_182, "x", ((V)((LW_136 - r_331))), ref _ic334[69]);
SetC(b_182, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic334[70])))) * 0.75))), ref _ic334[71]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc337[12]);
}
{
foreach (V _k338 in new JsIter(hoops_169)) {
V o_339 = default;
o_339 = _k338;
if ((System.Math.Abs((ToNum(GetC(o_339, "y", ref _ic334[72])) - ToNum(GetC(b_182, "y", ref _ic334[73])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_182, "k", ref _ic334[74]) is var _t340 && !Truthy(_t340) ? _t340 : (LtN(GetC(b_182, "vy", ref _ic334[75]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k341 in new JsIter(Arr(((V)((ToNum(GetC(o_339, "x", ref _ic334[76])) - RR_27))), Add(GetC(o_339, "x", ref _ic334[77]), ((V)(RR_27)))))) {
V ex_342 = default;
ex_342 = _k341;
double nx_343 = 0;
double ny_344 = 0;
double d_345 = 0;
double m_346 = 0;
nx_343 = (ToNum(GetC(b_182, "x", ref _ic334[78])) - ToNum(ex_342));
ny_344 = (ToNum(GetC(b_182, "y", ref _ic334[79])) - ToNum(GetC(o_339, "y", ref _ic334[80])));
d_345 = Hypot(nx_343, ny_344);
m_346 = (r_331 + 3D);
if (((d_345 < m_346) && (d_345 > 0.000001))) {
double vn_347 = 0;
nx_343 = (nx_343 / d_345);
ny_344 = (ny_344 / d_345);
SetC(b_182, "k", V.Null, ref _ic334[81]);
OpSetC(b_182, "x", 0, ((V)((nx_343 * (m_346 - d_345)))), ref _ic334[82]);
OpSetC(b_182, "y", 0, ((V)((ny_344 * (m_346 - d_345)))), ref _ic334[83]);
vn_347 = ((ToNum(GetC(b_182, "vx", ref _ic334[84])) * nx_343) + (ToNum(GetC(b_182, "vy", ref _ic334[85])) * ny_344));
if ((vn_347 < 0D)) {
OpSetC(b_182, "vx", 1, ((V)(((1.55 * vn_347) * nx_343))), ref _ic334[86]);
OpSetC(b_182, "vy", 1, ((V)(((1.55 * vn_347) * ny_344))), ref _ic334[87]);
touched_177 = (true ? V.True : V.False);
if (((-vn_347) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc337[13]);
}
}
}
}
}
if ((((Lt(py_332, GetC(o_339, "y", ref _ic334[88])) && Ge(GetC(b_182, "y", ref _ic334[89]), GetC(o_339, "y", ref _ic334[90]))) && GtN(GetC(b_182, "vy", ref _ic334[91]), 0D)) && (System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic334[92])) - ToNum(GetC(o_339, "x", ref _ic334[93])))) < (RR_27 - 3D)))) {
Call(land_202, V.Undef, o_339);
return default;
}
}
}
if (GtN(GetC(b_182, "y", ref _ic334[94]), ((cam_139 + VH_137) + 60D))) {
Call(die_204, V.Undef);
}
return default;
}, 1, "step", false);
land_202 = Fn((V _self348, int _argc349, V o_355, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc361 = _mc;
IC[] _ic360 = _ic;
V swish_356 = default;
V sx_357 = default;
V sy_358 = default;
V keep_359 = default;
if (_self348.IsNullish) _self348 = GlobalV;
fly_173 = (false ? V.True : V.False);
SetC(o_355, "sway", ((V)(1D)), ref _ic360[95]);
if ((SEq(o_355, cur_171) || Gt(GetC(o_355, "y", ref _ic360[96]), GetC(cur_171, "y", ref _ic360[97])))) {
cur_171 = o_355;
Call(newMarker_197, V.Undef);
return default;
}
swish_356 = (!(Truthy(touched_177)) ? V.True : V.False);
sx_357 = Call(X_138, V.Undef, GetC(o_355, "x", ref _ic360[98]));
sy_358 = Call(Yy_140, V.Undef, GetC(o_355, "y", ref _ic360[99]));
coins_172 = Add(coins_172, ((V)(COIN_34)));
PostInc(ref climbed_174, 1D);
cur_171 = o_355;
cheerT_179 = t_178;
if (Truthy(swish_356)) {
PostInc(ref swishes_175, 1D);
}
InvokeC(ctx_130, "toast", ref _mc361[14], ((V)((Truthy(swish_356) ? "Swish!" : "Nice!"))), sx_357, ((V)((ToNum(sy_358) - 34D))), ((V)((Truthy(swish_356) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_203, V.Undef, sx_357, sy_358, ((V)(COIN_34)));
if (Truthy(swish_356)) {
Invoke(ctx_130, "burst", sx_357, sy_358, ((V)("star")), ((V)(8D)), Lit(ref _sh[17], _ln[17], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
}
InvokeC(SFX_22, "swish", ref _mc361[15]);
Call(GV("setTimeout", ref _ic360[102]), V.Undef, GetC(SFX_22, "score", ref _ic360[101]), ((V)(80D)));
keep_359 = InvokeC(hoops_169, "filter", ref _mc361[16], Fn((V _arrowThis369, int _argc362, V h_368, V _a365, V _a366, V _a367, V[] _rest363) => {
IC[] _ic370 = _ic;
return (Le(GetC(h_368, "y", ref _ic370[103]), Add(GetC(o_355, "y", ref _ic370[104]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_169, "filter", ref _mc361[18], Fn((V _arrowThis378, int _argc371, V h_377, V _a374, V _a375, V _a376, V[] _rest372) => {
MC[] _mc379 = _mc;
return (!(Truthy(InvokeC(keep_359, "includes", ref _mc379[17], h_377))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc361[19], dropHoop_192);
hoops_169 = keep_359;
Call(addHoops_193, V.Undef);
Call(newMarker_197, V.Undef);
Call(pill_198, V.Undef);
if (SEqN(climbed_174, 10D)) {
Call(GV("setTimeout", ref _ic360[105]), V.Undef, Fn((V _arrowThis393, int _argc387, V _a389, V _a390, V _a391, V _a392, V[] _rest388) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_203 = Fn((V _self394, int _argc395, V sx_401, V sy_402, V n_403, V _a400, V[] _rest396) => {
MC[] _mc410 = _mc;
V tx_404 = default;
V ty_405 = default;
if (_self394.IsNullish) _self394 = GlobalV;
{ Tup _t406 = CallT(pillXY_199, V.Undef).Listed();
tx_404 = _t406.Get(0);
ty_405 = _t406.Get(1);
}
{
double i_407 = 0;
i_407 = 0D;
while (true) {
if (!(Lt(((V)(i_407)), n_403))) break;
V g_409 = default;
g_409 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[18], _ln[18], ((V)("hidden"))), coinsL_158);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_409);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[20], _ln[20], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_409);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[21], _ln[21], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_409);
PushC(fly2_185, ref _mc410[20], Lit(ref _sh[22], _ln[22], g_409, Add(sx_401, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_402, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_404, ty_405, ((V)(((-i_407) * 0.1))), ((V)(0.6))));
i_407++;
}
}
return default;
}, 3, "spawnCoins", false);
die_204 = Fn((V _self411, int _argc412, V _a414, V _a415, V _a416, V _a417, V[] _rest413) => {
MC[] _mc418 = _mc;
if (_self411.IsNullish) _self411 = GlobalV;
if (Truthy(dead_176)) {
return default;
}
dead_176 = (true ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc418[21]);
settled_184 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc418[22], coins_172);
InvokeC(ctx_130, "hint", ref _mc418[23], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc418[24], Lit(ref _sh[23], _ln[23], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_174).S((SEqN(climbed_174, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_175).S((SEqN(swishes_175, 1D) ? " swish" : " swishes")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_205 = Fn((V _self419, int _argc420, V dt_426, V _a423, V _a424, V _a425, V[] _rest421) => {
MC[] _mc434 = _mc;
IC[] _ic438 = _ic;
V gy_427 = default;
V seen_428 = default;
V o_429 = default;
V inside_430 = default;
V slot_431 = default;
V bx_432 = default;
V by_433 = default;
if (_self419.IsNullish) _self419 = GlobalV;
InvokeC(YG_16, "set", ref _mc434[25], clouds_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_142) + CT_142) % CT_142) - CT_142))))).S(")").End())));
gy_427 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_428 = (Lt(gy_427, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc434[26], yard_150, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_427)).S(")").End())));
InvokeC(YG_16, "set", ref _mc434[27], tower_149, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, (Lt(gy_427, Add(H_134, FH_147)) ? gy_427 : ((V)((ToNum(gy_427) - (System.Math.Floor(((ToNum(gy_427) - ToNum(H_134)) / ToNum(FH_147))) * ToNum(FH_147)))))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc434[28], yard_150, ((V)("visibility")), ((V)((Lt(gy_427, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k435 in new JsIter(hoops_169)) {
V o_436 = default;
o_436 = _k435;
V tr_437 = default;
tr_437 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_436, "x", ref _ic438[106])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_436, "y", ref _ic438[107])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc434[29], GetC(o_436, "gB", ref _ic438[108]), ((V)("transform")), tr_437);
InvokeC(YG_16, "set", ref _mc434[30], GetC(o_436, "gF", ref _ic438[109]), ((V)("transform")), tr_437);
if (!SEq(GetC(o_436, "sway", ref _ic438[110]), GetC(o_436, "netSw", ref _ic438[111]))) {
SetC(o_436, "netSw", GetC(o_436, "sway", ref _ic438[112]), ref _ic438[113]);
InvokeC(GetC(o_436, "net", ref _ic438[114]), "setAttribute", ref _mc434[31], ((V)("d")), Call(netD_187, V.Undef, o_436));
}
}
}
o_429 = Call(next_194, V.Undef);
if (Truthy(((o_429 is var _t439 && !Truthy(_t439) ? _t439 : (!(Truthy(dead_176)) ? V.True : V.False)) is var _t441 && !Truthy(_t441) ? _t441 : ((!(Truthy(GetC(mk_183, "stop", ref _ic438[115]))) ? V.True : V.False) is var _t440 && Truthy(_t440) ? _t440 : fly_173)))) {
double r_442 = 0;
double pop_443 = 0;
r_442 = ((RB_26 * 1.3) * s_135);
pop_443 = (Truthy(GetC(mk_183, "stop", ref _ic438[117])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_183, "t", ref _ic438[116])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc434[32], tgt_153, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc434[33], tgt_153, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_183, "x", ref _ic438[118])))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(Call(Yy_140, V.Undef, (Truthy(GetC(mk_183, "stop", ref _ic438[121])) ? GetC(mk_183, "y", ref _ic438[119]) : GetC(o_429, "y", ref _ic438[120])))) - r_442) - (2D * s_135)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_442 * pop_443))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc434[34], tRed_160, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic438[122])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc434[35], tGold_161, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic438[123])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc434[36], tgt_153, ((V)("visibility")), ((V)("hidden")));
}
inside_430 = InvokeC(hoops_169, "some", ref _mc434[37], Fn((V _arrowThis451, int _argc444, V q_450, V _a447, V _a448, V _a449, V[] _rest445) => {
IC[] _ic452 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic452[124])) - ToNum(GetC(q_450, "x", ref _ic452[125])))) < RR_27) && GtN(GetC(b_182, "y", ref _ic452[126]), (ToNum(GetC(q_450, "y", ref _ic452[127])) - RB_26))) && Lt(GetC(b_182, "y", ref _ic452[128]), Add(GetC(q_450, "y", ref _ic452[129]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_431 = (Truthy(inside_430) ? slotA_155 : slotB_157);
if (!SEq(ballIn_165, slot_431)) {
ballIn_165 = slot_431;
InvokeC(slot_431, "appendChild", ref _mc434[38], ballB_162);
InvokeC(slot_431, "appendChild", ref _mc434[39], ballS_163);
}
bx_432 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_182, "x", ref _ic438[130])));
by_433 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic438[131])));
InvokeC(YG_16, "set", ref _mc434[40], ballB_162, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_432).S(" ").V(by_433).S(")").End())));
InvokeC(YG_16, "set", ref _mc434[41], ballS_163, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_432).S(" ").V(by_433).S(") rotate(").N(Round(((ToNum(GetC(b_182, "rot", ref _ic438[132])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_166, "hide", ref _mc434[42], (!(Truthy(seen_428)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc434[43], shK_154, ((V)("visibility")), ((V)((Truthy(seen_428) ? "visible" : "hidden"))));
if (Truthy(seen_428)) {
V kx_453 = default;
V cheer_454 = default;
double hop_455 = 0;
double ky_456 = 0;
double dx_457 = 0;
double dy_458 = 0;
double el_459 = 0;
V E_460 = default;
kx_453 = Call(X_138, V.Undef, ((V)(KXc_167)));
cheer_454 = ((((ToNum(t_178) - ToNum(cheerT_179)) < 1D) || !(Truthy(launched_180))) ? V.True : V.False);
hop_455 = (Truthy((cheer_454 is var _t461 && !Truthy(_t461) ? _t461 : launched_180)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_178) * 8D))) * 6D) : 0D);
ky_456 = (ToNum(Add(gy_427, ((V)((40D * s_135))))) - hop_455);
InvokeC(me_166, "set", ref _mc434[44], kx_453, ((V)(ky_456)), ((V)(KSZ_168)));
InvokeC(YG_16, "set", ref _mc434[45], shK_154, ((V)("cx")), Call(r2_21, V.Undef, kx_453));
InvokeC(YG_16, "set", ref _mc434[46], shK_154, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_427, ((V)((40D * s_135)))), ((V)(2D)))));
dx_457 = (ToNum(Call(X_138, V.Undef, GetC(b_182, "x", ref _ic438[133]))) - ToNum(kx_453));
dy_458 = ((ky_456 - (KSZ_168 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic438[134]))));
el_459 = FdLibm.Atan2(dy_458, Max(30D, System.Math.Abs(dx_457)));
E_460 = Lit(ref _sh[24], _ln[24], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_459 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_459 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_457 / 120D))), ((V)((-1D))), ((V)(1D))));
if (Truthy(dead_176)) {
Object_assign(E_460, Lit(ref _sh[25], _ln[25], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_454 is var _t462 && !Truthy(_t462) ? _t462 : launched_180))) {
double wv_463 = 0;
wv_463 = (FdLibm.Sin((ToNum(t_178) * 20D)) * 14D);
Object_assign(E_460, Lit(ref _sh[26], _ln[26], ((V)((150D + wv_463))), ((V)((150D - wv_463))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_455))));
} else {
if (!(Truthy(launched_180))) {
Object_assign(E_460, Lit(ref _sh[27], _ln[27], ((V)((60D + (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
InvokeC(me_166, "pose", ref _mc434[47], E_460);
InvokeC(me_166, "yaw", ref _mc434[48], (Truthy(dead_176) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_457 / 6D))), ((V)((-35D))), ((V)(35D)))));
}
{
double i_464 = 0;
i_464 = (ToNum(GetLen(fly2_185)) - 1D);
while (true) {
if (!((i_464 >= 0D))) break;
V p_466 = default;
V q_467 = default;
V x_468 = default;
double y_469 = 0;
double k_470 = 0;
double w_471 = 0;
p_466 = GetIdx(fly2_185, i_464);
OpSetC(p_466, "t", 0, dt_426, ref _ic438[135]);
if (LtN(GetC(p_466, "t", ref _ic438[136]), 0D)) {
goto _cont465;
}
if (Ge(GetC(p_466, "t", ref _ic438[137]), GetC(p_466, "d", ref _ic438[138]))) {
InvokeC(GetC(p_466, "g", ref _ic438[139]), "remove", ref _mc434[49]);
InvokeC(fly2_185, "splice", ref _mc434[50], ((V)(i_464)), ((V)(1D)));
if (!(Truthy(settled_184))) {
InvokeC(ctx_130, "add", ref _mc434[51], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc434[52]);
goto _cont465;
}
q_467 = InvokeC(GetC(YG_16, "ease", ref _ic438[142]), "io", ref _mc434[53], ((V)((ToNum(GetC(p_466, "t", ref _ic438[140])) / ToNum(GetC(p_466, "d", ref _ic438[141]))))));
x_468 = Call(lerp_19, V.Undef, GetC(p_466, "sx", ref _ic438[143]), GetC(p_466, "tx", ref _ic438[144]), q_467);
y_469 = (ToNum(Call(lerp_19, V.Undef, GetC(p_466, "sy", ref _ic438[145]), GetC(p_466, "ty", ref _ic438[146]), q_467)) - (FdLibm.Sin((System.Math.PI * ToNum(q_467))) * 50D));
k_470 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_467)))));
w_471 = FdLibm.Cos((ToNum(GetC(p_466, "t", ref _ic438[147])) * 14D));
InvokeC(GetC(p_466, "g", ref _ic438[148]), "setAttribute", ref _mc434[54], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_466, "g", ref _ic438[149]), "setAttribute", ref _mc434[55], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_468)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_469)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_470 * Max(0.15, System.Math.Abs(w_471))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_470)))).S(")").End())));
_cont465: ;
i_464--;
}
}
return default;
}, 1, "view", false);
reset_206 = Fn((V _self472, int _argc473, V _a475, V _a476, V _a477, V _a478, V[] _rest474) => {
MC[] _mc480 = _mc;
IC[] _ic491 = _ic;
V h0_479 = default;
if (_self472.IsNullish) _self472 = GlobalV;
if (Truthy(hoops_169)) {
InvokeC(hoops_169, "forEach", ref _mc480[56], dropHoop_192);
}
InvokeC(fly2_185, "forEach", ref _mc480[58], Fn((V _arrowThis488, int _argc481, V p_487, V _a484, V _a485, V _a486, V[] _rest482) => {
MC[] _mc490 = _mc;
IC[] _ic489 = _ic;
return InvokeC(GetC(p_487, "g", ref _ic489[150]), "remove", ref _mc490[57]);
}, 1, "", true));
fly2_185 = Arr();
h0_479 = Call(mkHoop_191, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_169 = Arr(h0_479);
made_170 = ((V)(1D));
cur_171 = h0_479;
coins_172 = ((V)(0D));
climbed_174 = ((V)(0D));
swishes_175 = ((V)(0D));
dead_176 = (false ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
touched_177 = (false ? V.True : V.False);
t_178 = ((V)(0D));
cheerT_179 = ((V)((-9D)));
launched_180 = (false ? V.True : V.False);
acc_181 = ((V)(0D));
settled_184 = (false ? V.True : V.False);
b_182 = Lit(ref _sh[28], _ln[28], GetC(h0_479, "x", ref _ic491[151]), Add(GetC(h0_479, "y", ref _ic491[152]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_193, V.Undef);
cam_139 = (ToNum(GetC(h0_479, "y", ref _ic491[153])) - (VH_137 * AT_25));
Call(newMarker_197, V.Undef);
Call(view_205, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t492 = ctx_130;
if (_t492.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t492));
{ V _t493 = Get(_t492, "bg");
bg_131 = _t493; }
{ V _t494 = Get(_t492, "fg");
fg_132 = _t494; }
{ V _t495 = Get(_t492, "W");
W_133 = _t495; }
{ V _t496 = Get(_t492, "H");
H_134 = _t496; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis504, int _argc497, V x_503, V _a500, V _a501, V _a502, V[] _rest498) => {
return ((V)((ToNum(x_503) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis512, int _argc505, V y_511, V _a508, V _a509, V _a510, V[] _rest506) => {
return ((V)(((ToNum(y_511) - cam_139) * s_135)));
}, 1, "", true);
ST_141 = GetC(YG_16, "ST", ref _ic513[154]);
Invoke(ST_141, "sky", bg_131, ((V)((-20D))), Add(H_134, ((V)(20D))), ((V)((ToNum(W_133) * 0.93))), ((V)((ToNum(H_134) * 0.16))), ((V)(1D)));
CT_142 = 720D;
clouds_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k514 in new JsIter(Arr(((V)(0D)), ((V)(CT_142))))) {
V y0_515 = default;
y0_515 = _k514;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc531[60], Fn((V _arrowThis529, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
MC[] _mc530 = _mc;
V x_524 = default;
V y_526 = default;
V k_528 = default;
{ V _t522 = ListOf(_a518);
{ V _t523 = GetIdx(_t522, 0D);
x_524 = _t523; }
{ V _t525 = GetIdx(_t522, 1D);
y_526 = _t525; }
{ V _t527 = GetIdx(_t522, 2D);
k_528 = _t527; }
}
return InvokeC(ST_141, "cloud", ref _mc530[59], clouds_143, Call(r2_21, V.Undef, ((V)((ToNum(x_524) * ToNum(W_133))))), Add(y0_515, y_526), k_528);
}, 1, "", true));
}
}
BW_144 = (300D * s_135);
BX0_145 = ((ToNum(W_133) / 2D) - BW_144);
BX1_146 = ((ToNum(W_133) / 2D) + BW_144);
FH_147 = Call(r2_21, V.Undef, ((V)((88D * s_135))));
NF_148 = (System.Math.Ceiling((ToNum(H_134) / ToNum(FH_147))) + 2D);
tower_149 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
V Rc_532 = default;
double top_533 = 0;
V INK_534 = default;
double pw_535 = 0;
JsStrBuf sd_536 = null;
JsStrBuf band_537 = null;
Rc_532 = Fn((V _arrowThis548, int _argc538, V x_544, V y_545, V w_546, V h_547, V[] _rest539) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, x_544)).S(" ").V(Call(r2_21, V.Undef, y_545)).S("h").V(Call(r2_21, V.Undef, w_546)).S("v").V(Call(r2_21, V.Undef, h_547)).S("h").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_546)))))).S("Z").End()));
}, 4, "", true);
top_533 = ((-NF_148) * ToNum(FH_147));
INK_534 = GetC(ST_141, "INK", ref _ic513[155]);
pw_535 = (16D * s_135);
sd_536 = JsStrBuf.Local("");
band_537 = JsStrBuf.Local("");
{
double i_549 = 0;
i_549 = 0D;
while (true) {
if (!((i_549 < NF_148))) break;
double yb_551 = 0;
double yt_552 = 0;
yb_551 = ((-i_549) * ToNum(FH_147));
yt_552 = (yb_551 - ToNum(FH_147));
{
double yy_553 = 0;
yy_553 = (yt_552 + (10D * s_135));
while (true) {
if (!((yy_553 < (yb_551 - (7D * s_135))))) break;
sd_536.S("M").V(Call(r2_21, V.Undef, ((V)((BX0_145 + pw_535))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_553)))).S("H").V(Call(r2_21, V.Undef, ((V)((BX1_146 - pw_535)))));
yy_553 = (yy_553 + (10D * s_135));
}
}
band_537.V(Call(Rc_532, V.Undef, ((V)((BX0_145 - 5D))), ((V)((yb_551 - (7D * s_135)))), ((V)(((2D * BW_144) + 10D))), ((V)((7D * s_135)))));
i_549++;
}
}
InvokeC(ST_141, "P", ref _mc531[61], tower_149, Call(Rc_532, V.Undef, ((V)(BX0_145)), ((V)(top_533)), ((V)((2D * BW_144))), ((V)(((-top_533) + 4D)))), ((V)("#f2cfae")), Lit(ref _sh[29], _ln[29], INK_534, ((V)(2.4))));
InvokeC(ST_141, "P", ref _mc531[62], tower_149, ((V)(sd_536.Str)), ((V)("none")), Lit(ref _sh[30], _ln[30], ((V)("#e6bb94")), ((V)(1.3))));
InvokeC(ST_141, "P", ref _mc531[63], tower_149, Add(Call(Rc_532, V.Undef, ((V)(BX0_145)), ((V)(top_533)), ((V)(pw_535)), ((V)(((-top_533) + 4D)))), Call(Rc_532, V.Undef, ((V)((BX1_146 - pw_535))), ((V)(top_533)), ((V)(pw_535)), ((V)(((-top_533) + 4D))))), ((V)("#e2ad85")), Lit(ref _sh[31], _ln[31], INK_534, ((V)(1.6))));
InvokeC(ST_141, "P", ref _mc531[64], tower_149, ((V)(band_537.Str)), ((V)("#fff3df")), Lit(ref _sh[32], _ln[32], INK_534, ((V)(1.4))));
}
yard_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
onTower_151 = Fn((V _arrowThis562, int _argc555, V x_561, V _a558, V _a559, V _a560, V[] _rest556) => {
return ((GtN(x_561, (BX0_145 - 40D)) && LtN(x_561, (BX1_146 + 40D))) ? V.True : V.False);
}, 1, "", true);
InvokeC(ST_141, "P", ref _mc531[65], yard_150, ((V)(JsStrBuf.Begin().S("M-10 0V-16Q").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.25))))).S(" -28 ").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.5))))).S(" -17T").V(Call(r2_21, V.Undef, Add(W_133, ((V)(10D))))).S(" -16V0Z").End())), ((V)("#cfe7bf")));
Invoke(ST_141, "trees", yard_150, ((V)(40D)), Add(W_133, ((V)(30D))), ((V)((-12D))), ((V)(115D)), ((V)(0.5)), GetC(ST_141, "PALE", ref _ic513[156]), ((V)(11D)), onTower_151);
Invoke(ST_141, "trees", yard_150, ((V)(30D)), Add(W_133, ((V)(40D))), ((V)(2D)), ((V)(150D)), ((V)(1D)), GetC(ST_141, "LIVE", ref _ic513[157]), ((V)(5D)), onTower_151);
Invoke(ST_141, "fence", yard_150, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)((-38D))), ((V)(40D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], ((V)((-20D))), ((V)(0D)), Add(W_133, ((V)(40D))), ((V)(260D)), ((V)("url(#ygGrassS)"))), yard_150);
Invoke(ST_141, "lawn", yard_150, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)(0D)), ((V)(92D)), Lit(ref _sh[34], _ln[34], ((V)(50D))));
hoopsB_152 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
tgt_153 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
shK_154 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[35], _ln[35], ((V)(26D)), ((V)(5D)), ((V)("#3a2a55")), ((V)(0.18))), bg_131);
slotA_155 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
hoopsF_156 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
slotB_157 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
coinsL_158 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
tSh_159 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[36], _ln[36], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgt_153);
tRed_160 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgt_153);
tGold_161 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[37], _ln[37], ((V)("hidden"))), tgt_153);
InvokeC(Arr(Arr(tRed_160, ((V)("#e8332e"))), Arr(tGold_161, ((V)("#ffb800")))), "forEach", ref _mc531[67], Fn((V _arrowThis574, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc587 = _mc;
V g_571 = default;
V red_573 = default;
{ V _t569 = ListOf(_a565);
{ V _t570 = GetIdx(_t569, 0D);
g_571 = _t570; }
{ V _t572 = GetIdx(_t569, 1D);
red_573 = _t572; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], ((V)(1D)), red_573, ((V)("#3d1268")), ((V)(0.14))), g_571);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_573), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_573)), "forEach", ref _mc587[66], Fn((V _arrowThis586, int _argc575, V _a577, V _a578, V _a579, V _a580, V[] _rest576) => {
V q_583 = default;
V c_585 = default;
{ V _t581 = ListOf(_a577);
{ V _t582 = GetIdx(_t581, 0D);
q_583 = _t582; }
{ V _t584 = GetIdx(_t581, 1D);
c_585 = _t584; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], q_583, c_585), g_571);
}, 1, "", true));
return default;
}, 1, "", true));
ballB_162 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_157);
ballS_163 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_157);
R0_164 = (RB_26 * s_135);
ballIn_165 = slotB_157;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[40], _ln[40], Call(r2_21, V.Undef, ((V)(R0_164))), ((V)("url(#ygBall)"))), ballB_162);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[41], _ln[41], Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_164 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_164 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_162);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_164))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_164)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_164))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_164)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_163);
me_166 = InvokeC(ctx_130, "creature", ref _mc531[68], GetC(ctx_130, "playerKey", ref _ic513[158]), Lit(ref _sh[43], _ln[43], ((V)(0D))));
KXc_167 = ((LW_136 / 2D) + 150D);
KSZ_168 = 118D;
hoops_169 = V.Undef;
made_170 = V.Undef;
cur_171 = V.Undef;
coins_172 = V.Undef;
fly_173 = V.Undef;
climbed_174 = V.Undef;
swishes_175 = V.Undef;
dead_176 = V.Undef;
touched_177 = V.Undef;
t_178 = V.Undef;
cheerT_179 = V.Undef;
launched_180 = V.Undef;
acc_181 = V.Undef;
b_182 = V.Undef;
mk_183 = V.Undef;
settled_184 = V.Undef;
fly2_185 = Arr();
live_186 = (false ? V.True : V.False);
HI_188 = ((V)("#4b3b22"));
GT_189 = ((V)("#e0a21c"));
mkHoop_191 = Fn((V _arrowThis597, int _argc588, V x_594, V y_595, V vx_596, V _a593, V[] _rest589) => {
V o_598 = default;
o_598 = Lit(ref _sh[44], _ln[44], x_594, y_595, vx_596, ((V)(0D)));
Call(drawHoop_190, V.Undef, o_598);
return o_598;
return default;
}, 3, "", true);
dropHoop_192 = Fn((V _arrowThis606, int _argc599, V o_605, V _a602, V _a603, V _a604, V[] _rest600) => {
MC[] _mc608 = _mc;
IC[] _ic607 = _ic;
InvokeC(GetC(o_605, "gB", ref _ic607[159]), "remove", ref _mc608[69]);
InvokeC(GetC(o_605, "gF", ref _ic607[160]), "remove", ref _mc608[70]);
return default;
}, 1, "", true);
next_194 = Fn((V _arrowThis615, int _argc609, V _a611, V _a612, V _a613, V _a614, V[] _rest610) => {
MC[] _mc635 = _mc;
return InvokeC(InvokeC(hoops_169, "filter", ref _mc635[71], Fn((V _arrowThis633, int _argc626, V o_632, V _a629, V _a630, V _a631, V[] _rest627) => {
IC[] _ic634 = _ic;
return (LtN(GetC(o_632, "y", ref _ic634[163]), (ToNum(GetC(cur_171, "y", ref _ic634[164])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc635[72], Fn((V _arrowThis624, int _argc616, V a_622, V o_623, V _a620, V _a621, V[] _rest617) => {
IC[] _ic625 = _ic;
return ((!(Truthy(a_622)) || Gt(GetC(o_623, "y", ref _ic625[161]), GetC(a_622, "y", ref _ic625[162]))) ? o_623 : a_622);
}, 2, "", true), V.Null);
}, 0, "", true);
range_195 = FnTup((V _arrowThis642, int _argc636, V _a638, V _a639, V _a640, V _a641, V[] _rest637) => {
double c_643 = 0;
c_643 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_643 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_643 + 250D)))));
return default;
}, 0, "", true);
speed_196 = Fn((V _arrowThis650, int _argc644, V _a646, V _a647, V _a648, V _a649, V[] _rest645) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_174))))));
}, 0, "", true);
api_207 = NewObj(10).Put("start", Fn((V _self651, int _argc652, V _a654, V _a655, V _a656, V _a657, V[] _rest653) => {
MC[] _mc658 = _mc;
if (_self651.IsNullish) _self651 = GlobalV;
live_186 = (true ? V.True : V.False);
Call(reset_206, V.Undef);
Call(pill_198, V.Undef);
InvokeC(ctx_130, "hint", ref _mc658[73], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self659, int _argc660, V dt_666, V _a663, V _a664, V _a665, V[] _rest661) => {
IC[] _ic667 = _ic;
if (_self659.IsNullish) _self659 = GlobalV;
t_178 = Add(t_178, dt_666);
if (Truthy(live_186)) {
OpSetC(mk_183, "t", 0, dt_666, ref _ic667[165]);
{
foreach (V _k668 in new JsIter(hoops_169)) {
V o_669 = default;
o_669 = _k668;
SetC(o_669, "sway", ((V)(Max(0D, (ToNum(GetC(o_669, "sway", ref _ic667[166])) - (ToNum(dt_666) * 2D))))), ref _ic667[167]);
if (Truthy(GetC(o_669, "vx", ref _ic667[168]))) {
V lo_670 = default;
V hi_671 = default;
OpSetC(o_669, "x", 0, ((V)((ToNum(GetC(o_669, "vx", ref _ic667[169])) * ToNum(dt_666)))), ref _ic667[170]);
{ Tup _t672 = CallT(range_195, V.Undef).Listed();
lo_670 = _t672.Get(0);
hi_671 = _t672.Get(1);
}
if (Lt(GetC(o_669, "x", ref _ic667[171]), lo_670)) {
SetC(o_669, "x", lo_670, ref _ic667[172]);
SetC(o_669, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_669, "vx", ref _ic667[173]))))), ref _ic667[174]);
}
if (Gt(GetC(o_669, "x", ref _ic667[175]), hi_671)) {
SetC(o_669, "x", hi_671, ref _ic667[176]);
SetC(o_669, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_669, "vx", ref _ic667[177])))))), ref _ic667[178]);
}
}
}
}
if ((!(Truthy(GetC(mk_183, "stop", ref _ic667[179]))) && !(Truthy(dead_176)))) {
V lo_673 = default;
V hi_674 = default;
{ Tup _t675 = CallT(range_195, V.Undef).Listed();
lo_673 = _t675.Get(0);
hi_674 = _t675.Get(1);
}
OpSetC(mk_183, "x", 0, ((V)(((ToNum(GetC(mk_183, "dir", ref _ic667[180])) * ToNum(Call(speed_196, V.Undef))) * ToNum(dt_666)))), ref _ic667[181]);
if (Lt(GetC(mk_183, "x", ref _ic667[182]), lo_673)) {
SetC(mk_183, "x", lo_673, ref _ic667[183]);
SetC(mk_183, "dir", ((V)(1D)), ref _ic667[184]);
}
if (Gt(GetC(mk_183, "x", ref _ic667[185]), hi_674)) {
SetC(mk_183, "x", hi_674, ref _ic667[186]);
SetC(mk_183, "dir", ((V)((-1D))), ref _ic667[187]);
}
}
if (Truthy(fly_173)) {
acc_181 = Add(acc_181, dt_666);
while (Truthy((((GeN(acc_181, (1D / 240D)) ? V.True : V.False) is var _t676 && !Truthy(_t676) ? _t676 : fly_173) is var _t677 && !Truthy(_t677) ? _t677 : (!(Truthy(dead_176)) ? V.True : V.False)))) {
acc_181 = ((V)((ToNum(acc_181) - (1D / 240D))));
Call(step_201, V.Undef, ((V)((1D / 240D))));
}
} else {
if (!(Truthy(dead_176))) {
SetC(b_182, "x", GetC(cur_171, "x", ref _ic667[188]), ref _ic667[189]);
SetC(b_182, "y", Add(GetC(cur_171, "y", ref _ic667[190]), ((V)(9D))), ref _ic667[191]);
}
}
if (!(Truthy(dead_176))) {
cam_139 = (cam_139 + (((ToNum(GetC(cur_171, "y", ref _ic667[192])) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_666) * 3.5))));
} else {
if (LtN(GetC(b_182, "y", ref _ic667[193]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(dt_666)))), ref _ic667[194]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic667[195])) * ToNum(dt_666)))), ref _ic667[196]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic667[197])) * ToNum(dt_666)))), ref _ic667[198]);
}
}
}
Call(view_205, V.Undef, dt_666);
return default;
}, 1, "update", false)).Put("down", down_200).Put("key", Fn((V _self678, int _argc679, V k_685, V dn_686, V _a683, V _a684, V[] _rest680) => {
if (_self678.IsNullish) _self678 = GlobalV;
if ((SEqS(k_685, " ") || SEqS(k_685, "Enter"))) {
if (Truthy(dn_686)) {
Call(down_200, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self687, int _argc688, V _a690, V _a691, V _a692, V _a693, V[] _rest689) => {
if (_self687.IsNullish) _self687 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self694, int _argc695, V _a697, V _a698, V _a699, V _a700, V[] _rest696) => {
if (_self694.IsNullish) _self694 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self701, int _argc702, V _a704, V _a705, V _a706, V _a707, V[] _rest703) => {
MC[] _mc718 = _mc;
if (_self701.IsNullish) _self701 = GlobalV;
InvokeC(fly2_185, "forEach", ref _mc718[75], Fn((V _arrowThis715, int _argc708, V p_714, V _a711, V _a712, V _a713, V[] _rest709) => {
MC[] _mc717 = _mc;
IC[] _ic716 = _ic;
return InvokeC(GetC(p_714, "g", ref _ic716[199]), "remove", ref _mc717[74]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis725, int _argc719, V _a721, V _a722, V _a723, V _a724, V[] _rest720) => {
IC[] _ic727 = _ic;
V o_726 = default;
o_726 = Call(next_194, V.Undef);
return Lit(ref _sh[48], _ln[48], climbed_174, coins_172, swishes_175, dead_176, fly_173, Lit(ref _sh[45], _ln[45], GetC(mk_183, "x", ref _ic727[200]), GetC(mk_183, "dir", ref _ic727[201]), GetC(mk_183, "stop", ref _ic727[202])), Call(speed_196, V.Undef), Call(range_195, V.Undef), (Truthy(o_726) ? Lit(ref _sh[46], _ln[46], GetC(o_726, "x", ref _ic727[203]), GetC(o_726, "y", ref _ic727[204]), GetC(o_726, "vx", ref _ic727[205])) : V.Null), Lit(ref _sh[47], _ln[47], GetC(b_182, "x", ref _ic727[206]), GetC(b_182, "y", ref _ic727[207])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis735, int _argc728, V tx_734, V _a731, V _a732, V _a733, V[] _rest729) => {
IC[] _ic739 = _ic;
V o_736 = default;
double top_737 = 0;
double vy_738 = 0;
o_736 = Call(next_194, V.Undef);
if (!(Truthy(o_736))) {
return ((V)(0D));
}
top_737 = (Min(ToNum(GetC(b_182, "y", ref _ic739[208])), ToNum(GetC(o_736, "y", ref _ic739[209]))) - APEX_30);
vy_738 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic739[210])) - top_737))));
return ((V)((((-vy_738) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_736, "y", ref _ic739[211])) - top_737)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis746, int _argc740, V _a742, V _a743, V _a744, V _a745, V[] _rest741) => {
return Call(down_200, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_206, V.Undef);
return api_207;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[212]);
at_38 = InvokeC(L_37, "findIndex", ref _mc747[77], Fn((V _arrowThis755, int _argc748, V x_754, V _a751, V _a752, V _a753, V[] _rest749) => {
IC[] _ic756 = _ic;
return (SEqS(GetC(x_754, "id", ref _ic756[213]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc747[78], Fn((V _arrowThis764, int _argc757, V x_763, V _a760, V _a761, V _a762, V[] _rest758) => {
IC[] _ic765 = _ic;
return (SEqS(GetC(x_763, "id", ref _ic765[214]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc747[80], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc747[79], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
