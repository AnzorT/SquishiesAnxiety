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
MC[] _mc748 = _mc;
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
InvokeC(YG_16, "add", ref _mc748[76], NewObj(10).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc532 = _mc;
IC[] _ic514 = _ic;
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
double SQ_190 = 0;
V drawHoop_191 = default;
V mkHoop_192 = default;
V dropHoop_193 = default;
V addHoops_194 = default;
V next_195 = default;
V range_196 = default;
V speed_197 = default;
V newMarker_198 = default;
V pill_199 = default;
V pillXY_200 = default;
V down_201 = default;
V step_202 = default;
V land_203 = default;
V spawnCoins_204 = default;
V die_205 = default;
V view_206 = default;
V reset_207 = default;
V api_208 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_187 = Fn((V _self209, int _argc210, V o_216, V _a213, V _a214, V _a215, V[] _rest211) => {
IC[] _ic222 = _ic;
double R_217 = 0;
V sw_218 = default;
double d_219 = 0;
double bw_220 = 0;
JsStrBuf p_221 = null;
if (_self209.IsNullish) _self209 = GlobalV;
R_217 = RR_27;
sw_218 = GetC(o_216, "sway", ref _ic222[12]);
d_219 = ((R_217 * 1.15) * (1D + (ToNum(sw_218) * 0.25)));
bw_220 = ((R_217 * 0.58) * (1D - (ToNum(sw_218) * 0.15)));
p_221 = JsStrBuf.Local("");
{
double i_223 = 0;
i_223 = 0D;
while (true) {
if (!((i_223 <= 6D))) break;
double u_225 = 0;
u_225 = (i_223 / 6D);
p_221.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_217) + ((2D * R_217) * u_225)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_220) + ((2D * bw_220) * u_225)) + ((ToNum(sw_218) * R_217) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_219))));
i_223++;
}
}
{
double j_226 = 0;
j_226 = 1D;
while (true) {
if (!((j_226 <= 2D))) break;
double f_228 = 0;
V w_229 = default;
f_228 = (j_226 / 3D);
w_229 = Call(lerp_19, V.Undef, ((V)(R_217)), ((V)(bw_220)), ((V)(f_228)));
p_221.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_229)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_219 * f_228))))).S("L").V(Call(r2_21, V.Undef, w_229)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_219 * f_228)))));
j_226++;
}
}
return ((V)(p_221.Str));
return default;
}, 1, "netD", false);
drawHoop_191 = Fn((V _self230, int _argc231, V o_237, V _a234, V _a235, V _a236, V[] _rest232) => {
IC[] _ic243 = _ic;
V g_238 = default;
V ry_239 = default;
V rb_240 = default;
V rf_241 = default;
V f_242 = default;
if (_self230.IsNullish) _self230 = GlobalV;
g_238 = SetC(o_237, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_152), ref _ic243[13]);
ry_239 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
rb_240 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_239).S(" 0 0 1 ").N(RR_27).S(" 0").End()));
rf_241 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_239).S(" 0 0 0 ").N(RR_27).S(" 0").End()));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-61D))), ((V)((-66D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), HI_188, ((V)(0.2))), g_238);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("#fffdf5")), HI_188, ((V)(5D))), g_238);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("none")), GT_189, ((V)(2.6))), g_238);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], ((V)((-20D))), ((V)((-42D))), ((V)(40D)), ((V)(29D)), ((V)("none")), GT_189, ((V)(2.2))), g_238);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], ((V)((-5D))), ((V)((-13D))), ((V)(10D)), ((V)(13D)), GT_189, HI_188, ((V)(1.2))), g_238);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], rb_240, ((V)("none")), HI_188, ((V)(7.2)), ((V)("round"))), g_238);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], rb_240, ((V)("none")), ((V)("#c98f14")), ((V)(4.8)), ((V)("round"))), g_238);
f_242 = SetC(o_237, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_156), ref _ic243[14]);
SetC(o_237, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], Call(netD_187, V.Undef, o_237), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_242), ref _ic243[15]);
SetC(o_237, "netSw", ((V)(0D)), ref _ic243[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], rf_241, ((V)("none")), HI_188, ((V)(7.8)), ((V)("round"))), f_242);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], rf_241, ((V)("none")), ((V)("#ffcf33")), ((V)(5.4)), ((V)("round"))), f_242);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], rf_241, ((V)("none")), ((V)("#fff3b0")), ((V)(1.6)), ((V)("round")), ((V)("translate(0 -1.2)"))), f_242);
return default;
}, 1, "drawHoop", false);
addHoops_194 = Fn((V _self244, int _argc245, V _a247, V _a248, V _a249, V _a250, V[] _rest246) => {
MC[] _mc260 = _mc;
IC[] _ic266 = _ic;
if (_self244.IsNullish) _self244 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_169, "filter", ref _mc260[2], Fn((V _arrowThis258, int _argc251, V h_257, V _a254, V _a255, V _a256, V[] _rest252) => {
IC[] _ic259 = _ic;
return (Lt(GetC(h_257, "y", ref _ic259[17]), GetC(cur_171, "y", ref _ic259[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_261 = default;
double n_262 = 0;
double c_263 = 0;
V x_264 = default;
double vx_265 = 0;
p_261 = GetIdx(hoops_169, (ToNum(GetLen(hoops_169)) - 1D));
n_262 = PostInc(ref made_170, 1D);
c_263 = (LW_136 / 2D);
x_264 = Call(cl_18, V.Undef, (LtN(GetC(p_261, "x", ref _ic266[19]), c_263) ? Add(((V)(c_263)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_263 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_265 = ((n_262 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic266[20]), "random", ref _mc260[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_262 - SLIDE_33)))))))) : 0D);
PushC(hoops_169, ref _mc260[4], Call(mkHoop_192, V.Undef, x_264, ((V)((ToNum(GetC(p_261, "y", ref _ic266[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_265))));
}
return default;
}, 0, "addHoops", false);
newMarker_198 = Fn((V _self267, int _argc268, V _a270, V _a271, V _a272, V _a273, V[] _rest269) => {
IC[] _ic279 = _ic;
V lo_274 = default;
V hi_275 = default;
V o_276 = default;
V right_277 = default;
if (_self267.IsNullish) _self267 = GlobalV;
{ Tup _t278 = CallT(range_196, V.Undef).Listed();
lo_274 = _t278.Get(0);
hi_275 = _t278.Get(1);
}
o_276 = Call(next_195, V.Undef);
right_277 = ((!(Truthy(o_276)) || GeN(GetC(o_276, "x", ref _ic279[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_183 = Lit(ref _sh[13], _ln[13], (Truthy(right_277) ? hi_275 : lo_274), ((V)((Truthy(right_277) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_199 = Fn((V _self280, int _argc281, V _a283, V _a284, V _a285, V _a286, V[] _rest282) => {
MC[] _mc287 = _mc;
if (_self280.IsNullish) _self280 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc287[5], ((V)(JsStrBuf.Begin().S("Hoops ").V(climbed_174).End())));
return default;
}, 0, "pill", false);
pillXY_200 = FnTup((V _self288, int _argc289, V _a291, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc300 = _mc;
IC[] _ic299 = _ic;
if (_self288.IsNullish) _self288 = GlobalV;
try {
V st_295 = default;
V p_296 = default;
V r_297 = default;
V R_298 = default;
st_295 = GetC(fg_132, "parentNode", ref _ic299[23]);
p_296 = InvokeC(st_295, "querySelector", ref _mc300[6], ((V)(".yg-score")));
r_297 = (p_296 is var _t301 && !Truthy(_t301) ? _t301 : InvokeC(p_296, "getBoundingClientRect", ref _mc300[7]));
R_298 = InvokeC(st_295, "getBoundingClientRect", ref _mc300[8]);
if (Truthy(((r_297 is var _t302 && !Truthy(_t302) ? _t302 : (GtN(GetC(r_297, "width", ref _ic299[24]), 0D) ? V.True : V.False)) is var _t303 && !Truthy(_t303) ? _t303 : (GtN(GetC(R_298, "width", ref _ic299[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_297, "left", ref _ic299[26]), ((V)((ToNum(GetC(r_297, "width", ref _ic299[27])) / 2D))))) - ToNum(GetC(R_298, "left", ref _ic299[28]))) / ToNum(GetC(R_298, "width", ref _ic299[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_297, "top", ref _ic299[30]), ((V)((ToNum(GetC(r_297, "height", ref _ic299[31])) / 2D))))) - ToNum(GetC(R_298, "top", ref _ic299[32]))) / ToNum(GetC(R_298, "height", ref _ic299[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex304) {
V e_305 = default;
e_305 = Caught(_ex304);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_201 = Fn((V _self306, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {
MC[] _mc323 = _mc;
IC[] _ic319 = _ic;
V o_313 = default;
V tx_314 = default;
V ty_315 = default;
double top_316 = 0;
double vy_317 = 0;
double T_318 = 0;
if (_self306.IsNullish) _self306 = GlobalV;
o_313 = Call(next_195, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic319[34]))) ? V.True : V.False) is var _t320 && Truthy(_t320) ? _t320 : fly_173) is var _t321 && Truthy(_t321) ? _t321 : dead_176) is var _t322 && Truthy(_t322) ? _t322 : (!(Truthy(o_313)) ? V.True : V.False)))) {
return default;
}
tx_314 = GetC(mk_183, "x", ref _ic319[35]);
ty_315 = GetC(o_313, "y", ref _ic319[36]);
top_316 = (Min(ToNum(GetC(b_182, "y", ref _ic319[37])), ToNum(ty_315)) - APEX_30);
vy_317 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic319[38])) - top_316))));
T_318 = (((-vy_317) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_315) - top_316)) / G_28)));
Object_assign(b_182, Lit(ref _sh[15], _ln[15], ((V)((((ToNum(tx_314) - ToNum(GetC(b_182, "x", ref _ic319[39]))) / T_318) * (1D + EASE_32)))), ((V)(vy_317)), Lit(ref _sh[14], _ln[14], GetC(b_182, "x", ref _ic319[40]), ((V)((ToNum(tx_314) - ToNum(GetC(b_182, "x", ref _ic319[41]))))), ((V)(T_318)), ((V)(0D)))));
Object_assign(mk_183, Lit(ref _sh[16], _ln[16], (true ? V.True : V.False), ty_315, ((V)(0D))));
fly_173 = (true ? V.True : V.False);
touched_177 = (false ? V.True : V.False);
if (!(Truthy(launched_180))) {
InvokeC(ctx_130, "hint", ref _mc323[9], ((V)("")));
}
launched_180 = (true ? V.True : V.False);
acc_181 = ((V)(0D));
InvokeC(SFX_22, "tap", ref _mc323[10]);
return default;
}, 0, "down", false);
step_202 = Fn((V _self324, int _argc325, V h_331, V _a328, V _a329, V _a330, V[] _rest326) => {
MC[] _mc338 = _mc;
IC[] _ic335 = _ic;
double r_332 = 0;
V py_333 = default;
V k_334 = default;
if (_self324.IsNullish) _self324 = GlobalV;
r_332 = RB_26;
py_333 = GetC(b_182, "y", ref _ic335[42]);
k_334 = GetC(b_182, "k", ref _ic335[43]);
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(h_331)))), ref _ic335[44]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic335[45])) * ToNum(h_331)))), ref _ic335[46]);
if (Truthy((k_334 is var _t336 && !Truthy(_t336) ? _t336 : (Lt(OpSetC(k_334, "t", 0, h_331, ref _ic335[47]), GetC(k_334, "T", ref _ic335[48])) ? V.True : V.False)))) {
double u_337 = 0;
u_337 = (ToNum(GetC(k_334, "t", ref _ic335[49])) / ToNum(GetC(k_334, "T", ref _ic335[50])));
SetC(b_182, "x", Add(GetC(k_334, "x0", ref _ic335[51]), ((V)((ToNum(GetC(k_334, "D", ref _ic335[52])) * (((1D - EASE_32) * u_337) + (EASE_32 * (1D - ((1D - u_337) * (1D - u_337))))))))), ref _ic335[53]);
SetC(b_182, "vx", ((V)(((ToNum(GetC(k_334, "D", ref _ic335[54])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_337)))) / ToNum(GetC(k_334, "T", ref _ic335[55]))))), ref _ic335[56]);
} else {
SetC(b_182, "k", V.Null, ref _ic335[57]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic335[58])) * ToNum(h_331)))), ref _ic335[59]);
}
OpSetC(b_182, "rot", 0, ((V)(((ToNum(GetC(b_182, "vx", ref _ic335[60])) * ToNum(h_331)) / r_332))), ref _ic335[61]);
if (LtN(GetC(b_182, "x", ref _ic335[62]), r_332)) {
SetC(b_182, "k", V.Null, ref _ic335[63]);
SetC(b_182, "x", ((V)(r_332)), ref _ic335[64]);
SetC(b_182, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic335[65]))) * 0.75))), ref _ic335[66]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc338[11]);
}
if (GtN(GetC(b_182, "x", ref _ic335[67]), (LW_136 - r_332))) {
SetC(b_182, "k", V.Null, ref _ic335[68]);
SetC(b_182, "x", ((V)((LW_136 - r_332))), ref _ic335[69]);
SetC(b_182, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic335[70])))) * 0.75))), ref _ic335[71]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc338[12]);
}
{
foreach (V _k339 in new JsIter(hoops_169)) {
V o_340 = default;
o_340 = _k339;
if ((System.Math.Abs((ToNum(GetC(o_340, "y", ref _ic335[72])) - ToNum(GetC(b_182, "y", ref _ic335[73])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_182, "k", ref _ic335[74]) is var _t341 && !Truthy(_t341) ? _t341 : (LtN(GetC(b_182, "vy", ref _ic335[75]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k342 in new JsIter(Arr(((V)((ToNum(GetC(o_340, "x", ref _ic335[76])) - RR_27))), Add(GetC(o_340, "x", ref _ic335[77]), ((V)(RR_27)))))) {
V ex_343 = default;
ex_343 = _k342;
double nx_344 = 0;
double ny_345 = 0;
double d_346 = 0;
double m_347 = 0;
nx_344 = (ToNum(GetC(b_182, "x", ref _ic335[78])) - ToNum(ex_343));
ny_345 = (ToNum(GetC(b_182, "y", ref _ic335[79])) - ToNum(GetC(o_340, "y", ref _ic335[80])));
d_346 = Hypot(nx_344, ny_345);
m_347 = (r_332 + 3D);
if (((d_346 < m_347) && (d_346 > 0.000001))) {
double vn_348 = 0;
nx_344 = (nx_344 / d_346);
ny_345 = (ny_345 / d_346);
SetC(b_182, "k", V.Null, ref _ic335[81]);
OpSetC(b_182, "x", 0, ((V)((nx_344 * (m_347 - d_346)))), ref _ic335[82]);
OpSetC(b_182, "y", 0, ((V)((ny_345 * (m_347 - d_346)))), ref _ic335[83]);
vn_348 = ((ToNum(GetC(b_182, "vx", ref _ic335[84])) * nx_344) + (ToNum(GetC(b_182, "vy", ref _ic335[85])) * ny_345));
if ((vn_348 < 0D)) {
OpSetC(b_182, "vx", 1, ((V)(((1.55 * vn_348) * nx_344))), ref _ic335[86]);
OpSetC(b_182, "vy", 1, ((V)(((1.55 * vn_348) * ny_345))), ref _ic335[87]);
touched_177 = (true ? V.True : V.False);
if (((-vn_348) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc338[13]);
}
}
}
}
}
if ((((Lt(py_333, GetC(o_340, "y", ref _ic335[88])) && Ge(GetC(b_182, "y", ref _ic335[89]), GetC(o_340, "y", ref _ic335[90]))) && GtN(GetC(b_182, "vy", ref _ic335[91]), 0D)) && (System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic335[92])) - ToNum(GetC(o_340, "x", ref _ic335[93])))) < (RR_27 - 3D)))) {
Call(land_203, V.Undef, o_340);
return default;
}
}
}
if (GtN(GetC(b_182, "y", ref _ic335[94]), ((cam_139 + VH_137) + 60D))) {
Call(die_205, V.Undef);
}
return default;
}, 1, "step", false);
land_203 = Fn((V _self349, int _argc350, V o_356, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc362 = _mc;
IC[] _ic361 = _ic;
V swish_357 = default;
V sx_358 = default;
V sy_359 = default;
V keep_360 = default;
if (_self349.IsNullish) _self349 = GlobalV;
fly_173 = (false ? V.True : V.False);
SetC(o_356, "sway", ((V)(1D)), ref _ic361[95]);
if ((SEq(o_356, cur_171) || Gt(GetC(o_356, "y", ref _ic361[96]), GetC(cur_171, "y", ref _ic361[97])))) {
cur_171 = o_356;
Call(newMarker_198, V.Undef);
return default;
}
swish_357 = (!(Truthy(touched_177)) ? V.True : V.False);
sx_358 = Call(X_138, V.Undef, GetC(o_356, "x", ref _ic361[98]));
sy_359 = Call(Yy_140, V.Undef, GetC(o_356, "y", ref _ic361[99]));
coins_172 = Add(coins_172, ((V)(COIN_34)));
PostInc(ref climbed_174, 1D);
cur_171 = o_356;
cheerT_179 = t_178;
if (Truthy(swish_357)) {
PostInc(ref swishes_175, 1D);
}
InvokeC(ctx_130, "toast", ref _mc362[14], ((V)((Truthy(swish_357) ? "Swish!" : "Nice!"))), sx_358, ((V)((ToNum(sy_359) - 34D))), ((V)((Truthy(swish_357) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_204, V.Undef, sx_358, sy_359, ((V)(COIN_34)));
if (Truthy(swish_357)) {
Invoke(ctx_130, "burst", sx_358, sy_359, ((V)("star")), ((V)(8D)), Lit(ref _sh[17], _ln[17], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
}
InvokeC(SFX_22, "swish", ref _mc362[15]);
Call(GV("setTimeout", ref _ic361[102]), V.Undef, GetC(SFX_22, "score", ref _ic361[101]), ((V)(80D)));
keep_360 = InvokeC(hoops_169, "filter", ref _mc362[16], Fn((V _arrowThis370, int _argc363, V h_369, V _a366, V _a367, V _a368, V[] _rest364) => {
IC[] _ic371 = _ic;
return (Le(GetC(h_369, "y", ref _ic371[103]), Add(GetC(o_356, "y", ref _ic371[104]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_169, "filter", ref _mc362[18], Fn((V _arrowThis379, int _argc372, V h_378, V _a375, V _a376, V _a377, V[] _rest373) => {
MC[] _mc380 = _mc;
return (!(Truthy(InvokeC(keep_360, "includes", ref _mc380[17], h_378))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc362[19], dropHoop_193);
hoops_169 = keep_360;
Call(addHoops_194, V.Undef);
Call(newMarker_198, V.Undef);
Call(pill_199, V.Undef);
if (SEqN(climbed_174, 10D)) {
Call(GV("setTimeout", ref _ic361[105]), V.Undef, Fn((V _arrowThis394, int _argc388, V _a390, V _a391, V _a392, V _a393, V[] _rest389) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_204 = Fn((V _self395, int _argc396, V sx_402, V sy_403, V n_404, V _a401, V[] _rest397) => {
MC[] _mc411 = _mc;
V tx_405 = default;
V ty_406 = default;
if (_self395.IsNullish) _self395 = GlobalV;
{ Tup _t407 = CallT(pillXY_200, V.Undef).Listed();
tx_405 = _t407.Get(0);
ty_406 = _t407.Get(1);
}
{
double i_408 = 0;
i_408 = 0D;
while (true) {
if (!(Lt(((V)(i_408)), n_404))) break;
V g_410 = default;
g_410 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[18], _ln[18], ((V)("hidden"))), coinsL_158);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[19], _ln[19], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_410);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[20], _ln[20], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_410);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[21], _ln[21], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_410);
PushC(fly2_185, ref _mc411[20], Lit(ref _sh[22], _ln[22], g_410, Add(sx_402, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_403, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_405, ty_406, ((V)(((-i_408) * 0.1))), ((V)(0.6))));
i_408++;
}
}
return default;
}, 3, "spawnCoins", false);
die_205 = Fn((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {
MC[] _mc419 = _mc;
if (_self412.IsNullish) _self412 = GlobalV;
if (Truthy(dead_176)) {
return default;
}
dead_176 = (true ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc419[21]);
settled_184 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc419[22], coins_172);
InvokeC(ctx_130, "hint", ref _mc419[23], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc419[24], Lit(ref _sh[23], _ln[23], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_174).S((SEqN(climbed_174, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_175).S((SEqN(swishes_175, 1D) ? " swish" : " swishes")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_206 = Fn((V _self420, int _argc421, V dt_427, V _a424, V _a425, V _a426, V[] _rest422) => {
MC[] _mc435 = _mc;
IC[] _ic439 = _ic;
V gy_428 = default;
V seen_429 = default;
V o_430 = default;
V inside_431 = default;
V slot_432 = default;
V bx_433 = default;
V by_434 = default;
if (_self420.IsNullish) _self420 = GlobalV;
InvokeC(YG_16, "set", ref _mc435[25], clouds_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_142) + CT_142) % CT_142) - CT_142))))).S(")").End())));
gy_428 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_429 = (Lt(gy_428, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc435[26], yard_150, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_428)).S(")").End())));
InvokeC(YG_16, "set", ref _mc435[27], tower_149, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, (Lt(gy_428, Add(H_134, FH_147)) ? gy_428 : ((V)((ToNum(gy_428) - (System.Math.Floor(((ToNum(gy_428) - ToNum(H_134)) / ToNum(FH_147))) * ToNum(FH_147)))))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc435[28], yard_150, ((V)("visibility")), ((V)((Lt(gy_428, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k436 in new JsIter(hoops_169)) {
V o_437 = default;
o_437 = _k436;
V tr_438 = default;
tr_438 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_437, "x", ref _ic439[106])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_437, "y", ref _ic439[107])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc435[29], GetC(o_437, "gB", ref _ic439[108]), ((V)("transform")), tr_438);
InvokeC(YG_16, "set", ref _mc435[30], GetC(o_437, "gF", ref _ic439[109]), ((V)("transform")), tr_438);
if (!SEq(GetC(o_437, "sway", ref _ic439[110]), GetC(o_437, "netSw", ref _ic439[111]))) {
SetC(o_437, "netSw", GetC(o_437, "sway", ref _ic439[112]), ref _ic439[113]);
InvokeC(GetC(o_437, "net", ref _ic439[114]), "setAttribute", ref _mc435[31], ((V)("d")), Call(netD_187, V.Undef, o_437));
}
}
}
o_430 = Call(next_195, V.Undef);
if (Truthy(((o_430 is var _t440 && !Truthy(_t440) ? _t440 : (!(Truthy(dead_176)) ? V.True : V.False)) is var _t442 && !Truthy(_t442) ? _t442 : ((!(Truthy(GetC(mk_183, "stop", ref _ic439[115]))) ? V.True : V.False) is var _t441 && Truthy(_t441) ? _t441 : fly_173)))) {
double r_443 = 0;
double pop_444 = 0;
r_443 = ((RB_26 * 1.3) * s_135);
pop_444 = (Truthy(GetC(mk_183, "stop", ref _ic439[117])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_183, "t", ref _ic439[116])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc435[32], tgt_153, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc435[33], tgt_153, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_183, "x", ref _ic439[118])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, Add((Truthy(GetC(mk_183, "stop", ref _ic439[121])) ? GetC(mk_183, "y", ref _ic439[119]) : GetC(o_430, "y", ref _ic439[120])), ((V)(SQ_190)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_443 * pop_444))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc435[34], tRed_160, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic439[122])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc435[35], tGold_161, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic439[123])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc435[36], tgt_153, ((V)("visibility")), ((V)("hidden")));
}
inside_431 = InvokeC(hoops_169, "some", ref _mc435[37], Fn((V _arrowThis452, int _argc445, V q_451, V _a448, V _a449, V _a450, V[] _rest446) => {
IC[] _ic453 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic453[124])) - ToNum(GetC(q_451, "x", ref _ic453[125])))) < RR_27) && GtN(GetC(b_182, "y", ref _ic453[126]), (ToNum(GetC(q_451, "y", ref _ic453[127])) - RB_26))) && Lt(GetC(b_182, "y", ref _ic453[128]), Add(GetC(q_451, "y", ref _ic453[129]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_432 = (Truthy(inside_431) ? slotA_155 : slotB_157);
if (!SEq(ballIn_165, slot_432)) {
ballIn_165 = slot_432;
InvokeC(slot_432, "appendChild", ref _mc435[38], ballB_162);
InvokeC(slot_432, "appendChild", ref _mc435[39], ballS_163);
}
bx_433 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_182, "x", ref _ic439[130])));
by_434 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic439[131])));
InvokeC(YG_16, "set", ref _mc435[40], ballB_162, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_433).S(" ").V(by_434).S(")").End())));
InvokeC(YG_16, "set", ref _mc435[41], ballS_163, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_433).S(" ").V(by_434).S(") rotate(").N(Round(((ToNum(GetC(b_182, "rot", ref _ic439[132])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_166, "hide", ref _mc435[42], (!(Truthy(seen_429)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc435[43], shK_154, ((V)("visibility")), ((V)((Truthy(seen_429) ? "visible" : "hidden"))));
if (Truthy(seen_429)) {
V kx_454 = default;
V cheer_455 = default;
double hop_456 = 0;
double ky_457 = 0;
double dx_458 = 0;
double dy_459 = 0;
double el_460 = 0;
V E_461 = default;
kx_454 = Call(X_138, V.Undef, ((V)(KXc_167)));
cheer_455 = ((((ToNum(t_178) - ToNum(cheerT_179)) < 1D) || !(Truthy(launched_180))) ? V.True : V.False);
hop_456 = (Truthy((cheer_455 is var _t462 && !Truthy(_t462) ? _t462 : launched_180)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_178) * 8D))) * 6D) : 0D);
ky_457 = (ToNum(Add(gy_428, ((V)((40D * s_135))))) - hop_456);
InvokeC(me_166, "set", ref _mc435[44], kx_454, ((V)(ky_457)), ((V)(KSZ_168)));
InvokeC(YG_16, "set", ref _mc435[45], shK_154, ((V)("cx")), Call(r2_21, V.Undef, kx_454));
InvokeC(YG_16, "set", ref _mc435[46], shK_154, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_428, ((V)((40D * s_135)))), ((V)(2D)))));
dx_458 = (ToNum(Call(X_138, V.Undef, GetC(b_182, "x", ref _ic439[133]))) - ToNum(kx_454));
dy_459 = ((ky_457 - (KSZ_168 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic439[134]))));
el_460 = FdLibm.Atan2(dy_459, Max(30D, System.Math.Abs(dx_458)));
E_461 = Lit(ref _sh[24], _ln[24], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_460 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_460 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_458 / 120D))), ((V)((-1D))), ((V)(1D))));
if (Truthy(dead_176)) {
Object_assign(E_461, Lit(ref _sh[25], _ln[25], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_455 is var _t463 && !Truthy(_t463) ? _t463 : launched_180))) {
double wv_464 = 0;
wv_464 = (FdLibm.Sin((ToNum(t_178) * 20D)) * 14D);
Object_assign(E_461, Lit(ref _sh[26], _ln[26], ((V)((150D + wv_464))), ((V)((150D - wv_464))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_456))));
} else {
if (!(Truthy(launched_180))) {
Object_assign(E_461, Lit(ref _sh[27], _ln[27], ((V)((60D + (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
InvokeC(me_166, "pose", ref _mc435[47], E_461);
InvokeC(me_166, "yaw", ref _mc435[48], (Truthy(dead_176) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_458 / 6D))), ((V)((-35D))), ((V)(35D)))));
}
{
double i_465 = 0;
i_465 = (ToNum(GetLen(fly2_185)) - 1D);
while (true) {
if (!((i_465 >= 0D))) break;
V p_467 = default;
V q_468 = default;
V x_469 = default;
double y_470 = 0;
double k_471 = 0;
double w_472 = 0;
p_467 = GetIdx(fly2_185, i_465);
OpSetC(p_467, "t", 0, dt_427, ref _ic439[135]);
if (LtN(GetC(p_467, "t", ref _ic439[136]), 0D)) {
goto _cont466;
}
if (Ge(GetC(p_467, "t", ref _ic439[137]), GetC(p_467, "d", ref _ic439[138]))) {
InvokeC(GetC(p_467, "g", ref _ic439[139]), "remove", ref _mc435[49]);
InvokeC(fly2_185, "splice", ref _mc435[50], ((V)(i_465)), ((V)(1D)));
if (!(Truthy(settled_184))) {
InvokeC(ctx_130, "add", ref _mc435[51], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc435[52]);
goto _cont466;
}
q_468 = InvokeC(GetC(YG_16, "ease", ref _ic439[142]), "io", ref _mc435[53], ((V)((ToNum(GetC(p_467, "t", ref _ic439[140])) / ToNum(GetC(p_467, "d", ref _ic439[141]))))));
x_469 = Call(lerp_19, V.Undef, GetC(p_467, "sx", ref _ic439[143]), GetC(p_467, "tx", ref _ic439[144]), q_468);
y_470 = (ToNum(Call(lerp_19, V.Undef, GetC(p_467, "sy", ref _ic439[145]), GetC(p_467, "ty", ref _ic439[146]), q_468)) - (FdLibm.Sin((System.Math.PI * ToNum(q_468))) * 50D));
k_471 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_468)))));
w_472 = FdLibm.Cos((ToNum(GetC(p_467, "t", ref _ic439[147])) * 14D));
InvokeC(GetC(p_467, "g", ref _ic439[148]), "setAttribute", ref _mc435[54], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_467, "g", ref _ic439[149]), "setAttribute", ref _mc435[55], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_469)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_470)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_471 * Max(0.15, System.Math.Abs(w_472))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_471)))).S(")").End())));
_cont466: ;
i_465--;
}
}
return default;
}, 1, "view", false);
reset_207 = Fn((V _self473, int _argc474, V _a476, V _a477, V _a478, V _a479, V[] _rest475) => {
MC[] _mc481 = _mc;
IC[] _ic492 = _ic;
V h0_480 = default;
if (_self473.IsNullish) _self473 = GlobalV;
if (Truthy(hoops_169)) {
InvokeC(hoops_169, "forEach", ref _mc481[56], dropHoop_193);
}
InvokeC(fly2_185, "forEach", ref _mc481[58], Fn((V _arrowThis489, int _argc482, V p_488, V _a485, V _a486, V _a487, V[] _rest483) => {
MC[] _mc491 = _mc;
IC[] _ic490 = _ic;
return InvokeC(GetC(p_488, "g", ref _ic490[150]), "remove", ref _mc491[57]);
}, 1, "", true));
fly2_185 = Arr();
h0_480 = Call(mkHoop_192, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_169 = Arr(h0_480);
made_170 = ((V)(1D));
cur_171 = h0_480;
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
b_182 = Lit(ref _sh[28], _ln[28], GetC(h0_480, "x", ref _ic492[151]), Add(GetC(h0_480, "y", ref _ic492[152]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_194, V.Undef);
cam_139 = (ToNum(GetC(h0_480, "y", ref _ic492[153])) - (VH_137 * AT_25));
Call(newMarker_198, V.Undef);
Call(view_206, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t493 = ctx_130;
if (_t493.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t493));
{ V _t494 = Get(_t493, "bg");
bg_131 = _t494; }
{ V _t495 = Get(_t493, "fg");
fg_132 = _t495; }
{ V _t496 = Get(_t493, "W");
W_133 = _t496; }
{ V _t497 = Get(_t493, "H");
H_134 = _t497; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis505, int _argc498, V x_504, V _a501, V _a502, V _a503, V[] _rest499) => {
return ((V)((ToNum(x_504) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis513, int _argc506, V y_512, V _a509, V _a510, V _a511, V[] _rest507) => {
return ((V)(((ToNum(y_512) - cam_139) * s_135)));
}, 1, "", true);
ST_141 = GetC(YG_16, "ST", ref _ic514[154]);
Invoke(ST_141, "sky", bg_131, ((V)((-20D))), Add(H_134, ((V)(20D))), ((V)((ToNum(W_133) * 0.93))), ((V)((ToNum(H_134) * 0.16))), ((V)(1D)));
CT_142 = 720D;
clouds_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k515 in new JsIter(Arr(((V)(0D)), ((V)(CT_142))))) {
V y0_516 = default;
y0_516 = _k515;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc532[60], Fn((V _arrowThis530, int _argc517, V _a519, V _a520, V _a521, V _a522, V[] _rest518) => {
MC[] _mc531 = _mc;
V x_525 = default;
V y_527 = default;
V k_529 = default;
{ V _t523 = ListOf(_a519);
{ V _t524 = GetIdx(_t523, 0D);
x_525 = _t524; }
{ V _t526 = GetIdx(_t523, 1D);
y_527 = _t526; }
{ V _t528 = GetIdx(_t523, 2D);
k_529 = _t528; }
}
return InvokeC(ST_141, "cloud", ref _mc531[59], clouds_143, Call(r2_21, V.Undef, ((V)((ToNum(x_525) * ToNum(W_133))))), Add(y0_516, y_527), k_529);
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
V Rc_533 = default;
double top_534 = 0;
V INK_535 = default;
double pw_536 = 0;
JsStrBuf sd_537 = null;
JsStrBuf band_538 = null;
Rc_533 = Fn((V _arrowThis549, int _argc539, V x_545, V y_546, V w_547, V h_548, V[] _rest540) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, x_545)).S(" ").V(Call(r2_21, V.Undef, y_546)).S("h").V(Call(r2_21, V.Undef, w_547)).S("v").V(Call(r2_21, V.Undef, h_548)).S("h").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_547)))))).S("Z").End()));
}, 4, "", true);
top_534 = ((-NF_148) * ToNum(FH_147));
INK_535 = GetC(ST_141, "INK", ref _ic514[155]);
pw_536 = (16D * s_135);
sd_537 = JsStrBuf.Local("");
band_538 = JsStrBuf.Local("");
{
double i_550 = 0;
i_550 = 0D;
while (true) {
if (!((i_550 < NF_148))) break;
double yb_552 = 0;
double yt_553 = 0;
yb_552 = ((-i_550) * ToNum(FH_147));
yt_553 = (yb_552 - ToNum(FH_147));
{
double yy_554 = 0;
yy_554 = (yt_553 + (10D * s_135));
while (true) {
if (!((yy_554 < (yb_552 - (7D * s_135))))) break;
sd_537.S("M").V(Call(r2_21, V.Undef, ((V)((BX0_145 + pw_536))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_554)))).S("H").V(Call(r2_21, V.Undef, ((V)((BX1_146 - pw_536)))));
yy_554 = (yy_554 + (10D * s_135));
}
}
band_538.V(Call(Rc_533, V.Undef, ((V)((BX0_145 - 5D))), ((V)((yb_552 - (7D * s_135)))), ((V)(((2D * BW_144) + 10D))), ((V)((7D * s_135)))));
i_550++;
}
}
InvokeC(ST_141, "P", ref _mc532[61], tower_149, Call(Rc_533, V.Undef, ((V)(BX0_145)), ((V)(top_534)), ((V)((2D * BW_144))), ((V)(((-top_534) + 4D)))), ((V)("#f2cfae")), Lit(ref _sh[29], _ln[29], INK_535, ((V)(2.4))));
InvokeC(ST_141, "P", ref _mc532[62], tower_149, ((V)(sd_537.Str)), ((V)("none")), Lit(ref _sh[30], _ln[30], ((V)("#e6bb94")), ((V)(1.3))));
InvokeC(ST_141, "P", ref _mc532[63], tower_149, Add(Call(Rc_533, V.Undef, ((V)(BX0_145)), ((V)(top_534)), ((V)(pw_536)), ((V)(((-top_534) + 4D)))), Call(Rc_533, V.Undef, ((V)((BX1_146 - pw_536))), ((V)(top_534)), ((V)(pw_536)), ((V)(((-top_534) + 4D))))), ((V)("#e2ad85")), Lit(ref _sh[31], _ln[31], INK_535, ((V)(1.6))));
InvokeC(ST_141, "P", ref _mc532[64], tower_149, ((V)(band_538.Str)), ((V)("#fff3df")), Lit(ref _sh[32], _ln[32], INK_535, ((V)(1.4))));
}
yard_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
onTower_151 = Fn((V _arrowThis563, int _argc556, V x_562, V _a559, V _a560, V _a561, V[] _rest557) => {
return ((GtN(x_562, (BX0_145 - 40D)) && LtN(x_562, (BX1_146 + 40D))) ? V.True : V.False);
}, 1, "", true);
InvokeC(ST_141, "P", ref _mc532[65], yard_150, ((V)(JsStrBuf.Begin().S("M-10 0V-16Q").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.25))))).S(" -28 ").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.5))))).S(" -17T").V(Call(r2_21, V.Undef, Add(W_133, ((V)(10D))))).S(" -16V0Z").End())), ((V)("#cfe7bf")));
Invoke(ST_141, "trees", yard_150, ((V)(40D)), Add(W_133, ((V)(30D))), ((V)((-12D))), ((V)(115D)), ((V)(0.5)), GetC(ST_141, "PALE", ref _ic514[156]), ((V)(11D)), onTower_151);
Invoke(ST_141, "trees", yard_150, ((V)(30D)), Add(W_133, ((V)(40D))), ((V)(2D)), ((V)(150D)), ((V)(1D)), GetC(ST_141, "LIVE", ref _ic514[157]), ((V)(5D)), onTower_151);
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
InvokeC(Arr(Arr(tRed_160, ((V)("#e8332e"))), Arr(tGold_161, ((V)("#ffb800")))), "forEach", ref _mc532[67], Fn((V _arrowThis575, int _argc564, V _a566, V _a567, V _a568, V _a569, V[] _rest565) => {
MC[] _mc588 = _mc;
V g_572 = default;
V red_574 = default;
{ V _t570 = ListOf(_a566);
{ V _t571 = GetIdx(_t570, 0D);
g_572 = _t571; }
{ V _t573 = GetIdx(_t570, 1D);
red_574 = _t573; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], ((V)(1D)), red_574, ((V)("#3d1268")), ((V)(0.14))), g_572);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_574), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_574)), "forEach", ref _mc588[66], Fn((V _arrowThis587, int _argc576, V _a578, V _a579, V _a580, V _a581, V[] _rest577) => {
V q_584 = default;
V c_586 = default;
{ V _t582 = ListOf(_a578);
{ V _t583 = GetIdx(_t582, 0D);
q_584 = _t583; }
{ V _t585 = GetIdx(_t582, 1D);
c_586 = _t585; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], q_584, c_586), g_572);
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
me_166 = InvokeC(ctx_130, "creature", ref _mc532[68], GetC(ctx_130, "playerKey", ref _ic514[158]), Lit(ref _sh[43], _ln[43], ((V)(0D))));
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
SQ_190 = (-27.5);
mkHoop_192 = Fn((V _arrowThis598, int _argc589, V x_595, V y_596, V vx_597, V _a594, V[] _rest590) => {
V o_599 = default;
o_599 = Lit(ref _sh[44], _ln[44], x_595, y_596, vx_597, ((V)(0D)));
Call(drawHoop_191, V.Undef, o_599);
return o_599;
return default;
}, 3, "", true);
dropHoop_193 = Fn((V _arrowThis607, int _argc600, V o_606, V _a603, V _a604, V _a605, V[] _rest601) => {
MC[] _mc609 = _mc;
IC[] _ic608 = _ic;
InvokeC(GetC(o_606, "gB", ref _ic608[159]), "remove", ref _mc609[69]);
InvokeC(GetC(o_606, "gF", ref _ic608[160]), "remove", ref _mc609[70]);
return default;
}, 1, "", true);
next_195 = Fn((V _arrowThis616, int _argc610, V _a612, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc636 = _mc;
return InvokeC(InvokeC(hoops_169, "filter", ref _mc636[71], Fn((V _arrowThis634, int _argc627, V o_633, V _a630, V _a631, V _a632, V[] _rest628) => {
IC[] _ic635 = _ic;
return (LtN(GetC(o_633, "y", ref _ic635[163]), (ToNum(GetC(cur_171, "y", ref _ic635[164])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc636[72], Fn((V _arrowThis625, int _argc617, V a_623, V o_624, V _a621, V _a622, V[] _rest618) => {
IC[] _ic626 = _ic;
return ((!(Truthy(a_623)) || Gt(GetC(o_624, "y", ref _ic626[161]), GetC(a_623, "y", ref _ic626[162]))) ? o_624 : a_623);
}, 2, "", true), V.Null);
}, 0, "", true);
range_196 = FnTup((V _arrowThis643, int _argc637, V _a639, V _a640, V _a641, V _a642, V[] _rest638) => {
double c_644 = 0;
c_644 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_644 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_644 + 250D)))));
return default;
}, 0, "", true);
speed_197 = Fn((V _arrowThis651, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_174))))));
}, 0, "", true);
api_208 = NewObj(10).Put("start", Fn((V _self652, int _argc653, V _a655, V _a656, V _a657, V _a658, V[] _rest654) => {
MC[] _mc659 = _mc;
if (_self652.IsNullish) _self652 = GlobalV;
live_186 = (true ? V.True : V.False);
Call(reset_207, V.Undef);
Call(pill_199, V.Undef);
InvokeC(ctx_130, "hint", ref _mc659[73], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self660, int _argc661, V dt_667, V _a664, V _a665, V _a666, V[] _rest662) => {
IC[] _ic668 = _ic;
if (_self660.IsNullish) _self660 = GlobalV;
t_178 = Add(t_178, dt_667);
if (Truthy(live_186)) {
OpSetC(mk_183, "t", 0, dt_667, ref _ic668[165]);
{
foreach (V _k669 in new JsIter(hoops_169)) {
V o_670 = default;
o_670 = _k669;
SetC(o_670, "sway", ((V)(Max(0D, (ToNum(GetC(o_670, "sway", ref _ic668[166])) - (ToNum(dt_667) * 2D))))), ref _ic668[167]);
if (Truthy(GetC(o_670, "vx", ref _ic668[168]))) {
V lo_671 = default;
V hi_672 = default;
OpSetC(o_670, "x", 0, ((V)((ToNum(GetC(o_670, "vx", ref _ic668[169])) * ToNum(dt_667)))), ref _ic668[170]);
{ Tup _t673 = CallT(range_196, V.Undef).Listed();
lo_671 = _t673.Get(0);
hi_672 = _t673.Get(1);
}
if (Lt(GetC(o_670, "x", ref _ic668[171]), lo_671)) {
SetC(o_670, "x", lo_671, ref _ic668[172]);
SetC(o_670, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_670, "vx", ref _ic668[173]))))), ref _ic668[174]);
}
if (Gt(GetC(o_670, "x", ref _ic668[175]), hi_672)) {
SetC(o_670, "x", hi_672, ref _ic668[176]);
SetC(o_670, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_670, "vx", ref _ic668[177])))))), ref _ic668[178]);
}
}
}
}
if ((!(Truthy(GetC(mk_183, "stop", ref _ic668[179]))) && !(Truthy(dead_176)))) {
V lo_674 = default;
V hi_675 = default;
{ Tup _t676 = CallT(range_196, V.Undef).Listed();
lo_674 = _t676.Get(0);
hi_675 = _t676.Get(1);
}
OpSetC(mk_183, "x", 0, ((V)(((ToNum(GetC(mk_183, "dir", ref _ic668[180])) * ToNum(Call(speed_197, V.Undef))) * ToNum(dt_667)))), ref _ic668[181]);
if (Lt(GetC(mk_183, "x", ref _ic668[182]), lo_674)) {
SetC(mk_183, "x", lo_674, ref _ic668[183]);
SetC(mk_183, "dir", ((V)(1D)), ref _ic668[184]);
}
if (Gt(GetC(mk_183, "x", ref _ic668[185]), hi_675)) {
SetC(mk_183, "x", hi_675, ref _ic668[186]);
SetC(mk_183, "dir", ((V)((-1D))), ref _ic668[187]);
}
}
if (Truthy(fly_173)) {
acc_181 = Add(acc_181, dt_667);
while (Truthy((((GeN(acc_181, (1D / 240D)) ? V.True : V.False) is var _t677 && !Truthy(_t677) ? _t677 : fly_173) is var _t678 && !Truthy(_t678) ? _t678 : (!(Truthy(dead_176)) ? V.True : V.False)))) {
acc_181 = ((V)((ToNum(acc_181) - (1D / 240D))));
Call(step_202, V.Undef, ((V)((1D / 240D))));
}
} else {
if (!(Truthy(dead_176))) {
SetC(b_182, "x", GetC(cur_171, "x", ref _ic668[188]), ref _ic668[189]);
SetC(b_182, "y", Add(GetC(cur_171, "y", ref _ic668[190]), ((V)(9D))), ref _ic668[191]);
}
}
if (!(Truthy(dead_176))) {
cam_139 = (cam_139 + (((ToNum(GetC(cur_171, "y", ref _ic668[192])) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_667) * 3.5))));
} else {
if (LtN(GetC(b_182, "y", ref _ic668[193]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(dt_667)))), ref _ic668[194]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic668[195])) * ToNum(dt_667)))), ref _ic668[196]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic668[197])) * ToNum(dt_667)))), ref _ic668[198]);
}
}
}
Call(view_206, V.Undef, dt_667);
return default;
}, 1, "update", false)).Put("down", down_201).Put("key", Fn((V _self679, int _argc680, V k_686, V dn_687, V _a684, V _a685, V[] _rest681) => {
if (_self679.IsNullish) _self679 = GlobalV;
if ((SEqS(k_686, " ") || SEqS(k_686, "Enter"))) {
if (Truthy(dn_687)) {
Call(down_201, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self688, int _argc689, V _a691, V _a692, V _a693, V _a694, V[] _rest690) => {
if (_self688.IsNullish) _self688 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self695, int _argc696, V _a698, V _a699, V _a700, V _a701, V[] _rest697) => {
if (_self695.IsNullish) _self695 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self702, int _argc703, V _a705, V _a706, V _a707, V _a708, V[] _rest704) => {
MC[] _mc719 = _mc;
if (_self702.IsNullish) _self702 = GlobalV;
InvokeC(fly2_185, "forEach", ref _mc719[75], Fn((V _arrowThis716, int _argc709, V p_715, V _a712, V _a713, V _a714, V[] _rest710) => {
MC[] _mc718 = _mc;
IC[] _ic717 = _ic;
return InvokeC(GetC(p_715, "g", ref _ic717[199]), "remove", ref _mc718[74]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis726, int _argc720, V _a722, V _a723, V _a724, V _a725, V[] _rest721) => {
IC[] _ic728 = _ic;
V o_727 = default;
o_727 = Call(next_195, V.Undef);
return Lit(ref _sh[48], _ln[48], climbed_174, coins_172, swishes_175, dead_176, fly_173, Lit(ref _sh[45], _ln[45], GetC(mk_183, "x", ref _ic728[200]), GetC(mk_183, "dir", ref _ic728[201]), GetC(mk_183, "stop", ref _ic728[202])), Call(speed_197, V.Undef), Call(range_196, V.Undef), (Truthy(o_727) ? Lit(ref _sh[46], _ln[46], GetC(o_727, "x", ref _ic728[203]), GetC(o_727, "y", ref _ic728[204]), GetC(o_727, "vx", ref _ic728[205])) : V.Null), Lit(ref _sh[47], _ln[47], GetC(b_182, "x", ref _ic728[206]), GetC(b_182, "y", ref _ic728[207])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis736, int _argc729, V tx_735, V _a732, V _a733, V _a734, V[] _rest730) => {
IC[] _ic740 = _ic;
V o_737 = default;
double top_738 = 0;
double vy_739 = 0;
o_737 = Call(next_195, V.Undef);
if (!(Truthy(o_737))) {
return ((V)(0D));
}
top_738 = (Min(ToNum(GetC(b_182, "y", ref _ic740[208])), ToNum(GetC(o_737, "y", ref _ic740[209]))) - APEX_30);
vy_739 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic740[210])) - top_738))));
return ((V)((((-vy_739) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_737, "y", ref _ic740[211])) - top_738)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis747, int _argc741, V _a743, V _a744, V _a745, V _a746, V[] _rest742) => {
return Call(down_201, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_207, V.Undef);
return api_208;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[212]);
at_38 = InvokeC(L_37, "findIndex", ref _mc748[77], Fn((V _arrowThis756, int _argc749, V x_755, V _a752, V _a753, V _a754, V[] _rest750) => {
IC[] _ic757 = _ic;
return (SEqS(GetC(x_755, "id", ref _ic757[213]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc748[78], Fn((V _arrowThis765, int _argc758, V x_764, V _a761, V _a762, V _a763, V[] _rest759) => {
IC[] _ic766 = _ic;
return (SEqS(GetC(x_764, "id", ref _ic766[214]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc748[80], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc748[79], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
