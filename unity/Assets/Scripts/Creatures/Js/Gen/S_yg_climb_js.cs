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
_ic = NewIC(259);
_mc = NewMC(85);
_sh = new Shape[57];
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
new string[] { "x", "y", "t" },
new string[] { "stop", "y", "t" },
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
new string[] { "armR", "armL", "sq", "pitch", "ly", "lx" },
new string[] { "armL", "armR", "sq" },
new string[] { "armL", "armR", "sq", "pitch", "ly" },
new string[] { "armL", "armR", "sq", "lift", "pitch", "ly" },
new string[] { "armL", "armR", "sq" },
new string[] { "sq", "pitch", "ly", "lx", "frown", "teary", "armL", "armR" },
new string[] { "armL", "armR", "hap", "smile", "open", "lift" },
new string[] { "armL", "armR", "smile" },
new string[] { "x", "y", "vx", "vy", "rot" },
new string[] { "x", "y" },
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
MC[] _mc833 = _mc;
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
InvokeC(YG_16, "add", ref _mc833[80], NewObj(11).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc601 = _mc;
IC[] _ic583 = _ic;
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
V phase_187 = default;
V wind_188 = default;
V kst_189 = default;
V kt_190 = default;
V dribU_191 = default;
V @base_192 = default;
V g0_193 = default;
V WIND_194 = default;
double FOOT_195 = 0;
double KY_196 = 0;
V RU_197 = default;
V rigAt_198 = default;
V netD_199 = default;
V HI_200 = default;
V GT_201 = default;
double SQ_202 = 0;
V drawHoop_203 = default;
V mkHoop_204 = default;
V dropHoop_205 = default;
V addHoops_206 = default;
V next_207 = default;
V range_208 = default;
V speed_209 = default;
V newMarker_210 = default;
V pill_211 = default;
V pillXY_212 = default;
V down_213 = default;
V throwTo_214 = default;
V dribble_215 = default;
V step_216 = default;
V land_217 = default;
V spawnCoins_218 = default;
V die_219 = default;
V view_220 = default;
V reset_221 = default;
V api_222 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_199 = Fn((V _self223, int _argc224, V o_230, V _a227, V _a228, V _a229, V[] _rest225) => {
IC[] _ic236 = _ic;
double R_231 = 0;
V sw_232 = default;
double d_233 = 0;
double bw_234 = 0;
JsStrBuf p_235 = null;
if (_self223.IsNullish) _self223 = GlobalV;
R_231 = RR_27;
sw_232 = GetC(o_230, "sway", ref _ic236[12]);
d_233 = ((R_231 * 1.15) * (1D + (ToNum(sw_232) * 0.25)));
bw_234 = ((R_231 * 0.58) * (1D - (ToNum(sw_232) * 0.15)));
p_235 = JsStrBuf.Local("");
{
double i_237 = 0;
i_237 = 0D;
while (true) {
if (!((i_237 <= 6D))) break;
double u_239 = 0;
u_239 = (i_237 / 6D);
p_235.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_231) + ((2D * R_231) * u_239)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_234) + ((2D * bw_234) * u_239)) + ((ToNum(sw_232) * R_231) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_233))));
i_237++;
}
}
{
double j_240 = 0;
j_240 = 1D;
while (true) {
if (!((j_240 <= 2D))) break;
double f_242 = 0;
V w_243 = default;
f_242 = (j_240 / 3D);
w_243 = Call(lerp_19, V.Undef, ((V)(R_231)), ((V)(bw_234)), ((V)(f_242)));
p_235.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_243)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_233 * f_242))))).S("L").V(Call(r2_21, V.Undef, w_243)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_233 * f_242)))));
j_240++;
}
}
return ((V)(p_235.Str));
return default;
}, 1, "netD", false);
drawHoop_203 = Fn((V _self244, int _argc245, V o_251, V _a248, V _a249, V _a250, V[] _rest246) => {
IC[] _ic257 = _ic;
V g_252 = default;
V ry_253 = default;
V rb_254 = default;
V rf_255 = default;
V f_256 = default;
if (_self244.IsNullish) _self244 = GlobalV;
g_252 = SetC(o_251, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_152), ref _ic257[13]);
ry_253 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
rb_254 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_253).S(" 0 0 1 ").N(RR_27).S(" 0").End()));
rf_255 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_253).S(" 0 0 0 ").N(RR_27).S(" 0").End()));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-61D))), ((V)((-66D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), HI_200, ((V)(0.2))), g_252);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("#fffdf5")), HI_200, ((V)(5D))), g_252);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("none")), GT_201, ((V)(2.6))), g_252);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], ((V)((-20D))), ((V)((-42D))), ((V)(40D)), ((V)(29D)), ((V)("none")), GT_201, ((V)(2.2))), g_252);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], ((V)((-5D))), ((V)((-13D))), ((V)(10D)), ((V)(13D)), GT_201, HI_200, ((V)(1.2))), g_252);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], rb_254, ((V)("none")), HI_200, ((V)(7.2)), ((V)("round"))), g_252);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], rb_254, ((V)("none")), ((V)("#c98f14")), ((V)(4.8)), ((V)("round"))), g_252);
f_256 = SetC(o_251, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_156), ref _ic257[14]);
SetC(o_251, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], Call(netD_199, V.Undef, o_251), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_256), ref _ic257[15]);
SetC(o_251, "netSw", ((V)(0D)), ref _ic257[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], rf_255, ((V)("none")), HI_200, ((V)(7.8)), ((V)("round"))), f_256);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], rf_255, ((V)("none")), ((V)("#ffcf33")), ((V)(5.4)), ((V)("round"))), f_256);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], rf_255, ((V)("none")), ((V)("#fff3b0")), ((V)(1.6)), ((V)("round")), ((V)("translate(0 -1.2)"))), f_256);
return default;
}, 1, "drawHoop", false);
addHoops_206 = Fn((V _self258, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
MC[] _mc274 = _mc;
IC[] _ic280 = _ic;
if (_self258.IsNullish) _self258 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_169, "filter", ref _mc274[2], Fn((V _arrowThis272, int _argc265, V h_271, V _a268, V _a269, V _a270, V[] _rest266) => {
IC[] _ic273 = _ic;
return (Lt(GetC(h_271, "y", ref _ic273[17]), GetC(cur_171, "y", ref _ic273[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_275 = default;
double n_276 = 0;
double c_277 = 0;
V x_278 = default;
double vx_279 = 0;
p_275 = GetIdx(hoops_169, (ToNum(GetLen(hoops_169)) - 1D));
n_276 = PostInc(ref made_170, 1D);
c_277 = (LW_136 / 2D);
x_278 = Call(cl_18, V.Undef, (LtN(GetC(p_275, "x", ref _ic280[19]), c_277) ? Add(((V)(c_277)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_277 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_279 = ((n_276 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic280[20]), "random", ref _mc274[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_276 - SLIDE_33)))))))) : 0D);
PushC(hoops_169, ref _mc274[4], Call(mkHoop_204, V.Undef, x_278, ((V)((ToNum(GetC(p_275, "y", ref _ic280[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_279))));
}
return default;
}, 0, "addHoops", false);
newMarker_210 = Fn((V _self281, int _argc282, V _a284, V _a285, V _a286, V _a287, V[] _rest283) => {
IC[] _ic293 = _ic;
V lo_288 = default;
V hi_289 = default;
V o_290 = default;
V right_291 = default;
if (_self281.IsNullish) _self281 = GlobalV;
{ Tup _t292 = CallT(range_208, V.Undef).Listed();
lo_288 = _t292.Get(0);
hi_289 = _t292.Get(1);
}
o_290 = Call(next_207, V.Undef);
right_291 = ((!(Truthy(o_290)) || GeN(GetC(o_290, "x", ref _ic293[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_183 = Lit(ref _sh[13], _ln[13], (Truthy(right_291) ? hi_289 : lo_288), ((V)((Truthy(right_291) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_211 = Fn((V _self294, int _argc295, V _a297, V _a298, V _a299, V _a300, V[] _rest296) => {
MC[] _mc301 = _mc;
if (_self294.IsNullish) _self294 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc301[5], ((V)(ToStrS(climbed_174))), ((V)("hoop")));
return default;
}, 0, "pill", false);
pillXY_212 = FnTup((V _self302, int _argc303, V _a305, V _a306, V _a307, V _a308, V[] _rest304) => {
MC[] _mc314 = _mc;
IC[] _ic313 = _ic;
if (_self302.IsNullish) _self302 = GlobalV;
try {
V st_309 = default;
V p_310 = default;
V r_311 = default;
V R_312 = default;
st_309 = GetC(fg_132, "parentNode", ref _ic313[23]);
p_310 = InvokeC(st_309, "querySelector", ref _mc314[6], ((V)(".yg-score")));
r_311 = (p_310 is var _t315 && !Truthy(_t315) ? _t315 : InvokeC(p_310, "getBoundingClientRect", ref _mc314[7]));
R_312 = InvokeC(st_309, "getBoundingClientRect", ref _mc314[8]);
if (Truthy(((r_311 is var _t316 && !Truthy(_t316) ? _t316 : (GtN(GetC(r_311, "width", ref _ic313[24]), 0D) ? V.True : V.False)) is var _t317 && !Truthy(_t317) ? _t317 : (GtN(GetC(R_312, "width", ref _ic313[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_311, "left", ref _ic313[26]), ((V)((ToNum(GetC(r_311, "width", ref _ic313[27])) / 2D))))) - ToNum(GetC(R_312, "left", ref _ic313[28]))) / ToNum(GetC(R_312, "width", ref _ic313[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_311, "top", ref _ic313[30]), ((V)((ToNum(GetC(r_311, "height", ref _ic313[31])) / 2D))))) - ToNum(GetC(R_312, "top", ref _ic313[32]))) / ToNum(GetC(R_312, "height", ref _ic313[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex318) {
V e_319 = default;
e_319 = Caught(_ex318);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_213 = Fn((V _self320, int _argc321, V _a323, V _a324, V _a325, V _a326, V[] _rest322) => {
MC[] _mc332 = _mc;
IC[] _ic328 = _ic;
V o_327 = default;
if (_self320.IsNullish) _self320 = GlobalV;
o_327 = Call(next_207, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic328[34]))) ? V.True : V.False) is var _t329 && Truthy(_t329) ? _t329 : fly_173) is var _t330 && Truthy(_t330) ? _t330 : dead_176) is var _t331 && Truthy(_t331) ? _t331 : (!(Truthy(o_327)) ? V.True : V.False)))) {
return default;
}
if (SEqS(phase_187, "windup")) {
return default;
}
if (SEqS(phase_187, "dribble")) {
phase_187 = ((V)("windup"));
kst_189 = ((V)("windup"));
kt_190 = ((V)(0D));
wind_188 = Lit(ref _sh[14], _ln[14], GetC(b_182, "x", ref _ic328[35]), GetC(b_182, "y", ref _ic328[36]), ((V)(0D)));
Object_assign(mk_183, Lit(ref _sh[15], _ln[15], (true ? V.True : V.False), GetC(o_327, "y", ref _ic328[37]), ((V)(0D))));
InvokeC(ctx_130, "hint", ref _mc332[9], ((V)("")));
InvokeC(SFX_22, "tap", ref _mc332[10]);
return default;
}
Call(throwTo_214, V.Undef, o_327);
InvokeC(SFX_22, "tap", ref _mc332[11]);
return default;
}, 0, "down", false);
throwTo_214 = Fn((V _self333, int _argc334, V o_340, V _a337, V _a338, V _a339, V[] _rest335) => {
MC[] _mc347 = _mc;
IC[] _ic346 = _ic;
V tx_341 = default;
V ty_342 = default;
double top_343 = 0;
double vy_344 = 0;
double T_345 = 0;
if (_self333.IsNullish) _self333 = GlobalV;
tx_341 = GetC(mk_183, "x", ref _ic346[38]);
ty_342 = GetC(o_340, "y", ref _ic346[39]);
top_343 = (Min(ToNum(GetC(b_182, "y", ref _ic346[40])), ToNum(ty_342)) - APEX_30);
vy_344 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic346[41])) - top_343))));
T_345 = (((-vy_344) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_342) - top_343)) / G_28)));
Object_assign(b_182, Lit(ref _sh[17], _ln[17], ((V)((((ToNum(tx_341) - ToNum(GetC(b_182, "x", ref _ic346[42]))) / T_345) * (1D + EASE_32)))), ((V)(vy_344)), Lit(ref _sh[16], _ln[16], GetC(b_182, "x", ref _ic346[43]), ((V)((ToNum(tx_341) - ToNum(GetC(b_182, "x", ref _ic346[44]))))), ((V)(T_345)), ((V)(0D)))));
Object_assign(mk_183, Lit(ref _sh[18], _ln[18], (true ? V.True : V.False), ty_342, ((V)(0D))));
fly_173 = (true ? V.True : V.False);
touched_177 = (false ? V.True : V.False);
if (!(Truthy(launched_180))) {
InvokeC(ctx_130, "hint", ref _mc347[12], ((V)("")));
}
launched_180 = (true ? V.True : V.False);
acc_181 = ((V)(0D));
return default;
}, 1, "throwTo", false);
dribble_215 = Fn((V _self348, int _argc349, V dt_355, V _a352, V _a353, V _a354, V[] _rest350) => {
MC[] _mc367 = _mc;
IC[] _ic368 = _ic;
V w_356 = default;
V T1_357 = default;
V T2_358 = default;
V T3_359 = default;
Tup chest_360 = default;
Tup up_361 = default;
if (_self348.IsNullish) _self348 = GlobalV;
if (SEqS(phase_187, "dribble")) {
V top_362 = default;
double bot_363 = 0;
double u_364 = 0;
double d_365 = 0;
top_362 = Add(CallT(rigAt_198, V.Undef, ((V)(0D)), ((V)(60D))).Get(1), ((V)((RB_26 * 0.7))));
bot_363 = (KY_196 - RB_26);
u_364 = ((ToNum(t_178) % 0.5) / 0.5);
d_365 = System.Math.Abs(((2D * u_364) - 1D));
if (Truthy((((LtN(dribU_191, 0.5) && (u_364 >= 0.5)) ? V.True : V.False) is var _t366 && !Truthy(_t366) ? _t366 : live_186))) {
InvokeC(SFX_22, "thud", ref _mc367[13]);
}
dribU_191 = ((V)(u_364));
SetC(b_182, "y", ((V)((bot_363 - (((bot_363 - ToNum(top_362)) * d_365) * (2D - d_365))))), ref _ic368[45]);
SetC(b_182, "x", CallT(rigAt_198, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic368[46]);
OpSetC(b_182, "rot", 0, ((V)((ToNum(dt_355) * 2D))), ref _ic368[47]);
return default;
}
w_356 = wind_188;
{ V _t369 = WIND_194;
{ V _t370 = ListOf(_t369);
{ V _t371 = GetIdx(_t370, 0D);
T1_357 = _t371; }
{ V _t372 = GetIdx(_t370, 1D);
T2_358 = _t372; }
{ V _t373 = GetIdx(_t370, 2D);
T3_359 = _t373; }
} }
chest_360 = CallT(rigAt_198, V.Undef, ((V)(50D)), ((V)(70D)));
up_361 = CallT(rigAt_198, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_356, "t", 0, dt_355, ref _ic368[48]);
if (Lt(GetC(w_356, "t", ref _ic368[49]), T1_357)) {
V p_374 = default;
p_374 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_356, "t", ref _ic368[50])) / ToNum(T1_357)))));
SetC(b_182, "x", Call(lerp_19, V.Undef, GetC(w_356, "x", ref _ic368[51]), chest_360.Get(0), p_374), ref _ic368[52]);
SetC(b_182, "y", Call(lerp_19, V.Undef, GetC(w_356, "y", ref _ic368[53]), chest_360.Get(1), p_374), ref _ic368[54]);
} else {
if (Lt(GetC(w_356, "t", ref _ic368[55]), T2_358)) {
SetC(b_182, "x", chest_360.Get(0), ref _ic368[56]);
SetC(b_182, "y", Add(chest_360.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_356, "t", ref _ic368[57])) - ToNum(T1_357)) / (ToNum(T2_358) - ToNum(T1_357))))))))))), ref _ic368[58]);
} else {
double p_375 = 0;
p_375 = Pow(Min(1D, ((ToNum(GetC(w_356, "t", ref _ic368[59])) - ToNum(T2_358)) / (ToNum(T3_359) - ToNum(T2_358)))), 1.6);
SetC(b_182, "x", ((V)((ToNum(chest_360.Get(0)) - (10D * p_375)))), ref _ic368[60]);
SetC(b_182, "y", Call(lerp_19, V.Undef, Add(chest_360.Get(1), ((V)(2D))), up_361.Get(1), ((V)(p_375))), ref _ic368[61]);
}
}
OpSetC(b_182, "rot", 0, ((V)((ToNum(dt_355) * 1.5))), ref _ic368[62]);
if (Ge(GetC(w_356, "t", ref _ic368[63]), T3_359)) {
phase_187 = ((V)("play"));
kst_189 = ((V)("throw"));
kt_190 = ((V)(0D));
Call(throwTo_214, V.Undef, @base_192);
InvokeC(SFX_22, "whoosh", ref _mc367[14]);
}
return default;
}, 1, "dribble", false);
step_216 = Fn((V _self376, int _argc377, V h_383, V _a380, V _a381, V _a382, V[] _rest378) => {
MC[] _mc390 = _mc;
IC[] _ic387 = _ic;
double r_384 = 0;
V py_385 = default;
V k_386 = default;
if (_self376.IsNullish) _self376 = GlobalV;
r_384 = RB_26;
py_385 = GetC(b_182, "y", ref _ic387[64]);
k_386 = GetC(b_182, "k", ref _ic387[65]);
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(h_383)))), ref _ic387[66]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic387[67])) * ToNum(h_383)))), ref _ic387[68]);
if (Truthy((k_386 is var _t388 && !Truthy(_t388) ? _t388 : (Lt(OpSetC(k_386, "t", 0, h_383, ref _ic387[69]), GetC(k_386, "T", ref _ic387[70])) ? V.True : V.False)))) {
double u_389 = 0;
u_389 = (ToNum(GetC(k_386, "t", ref _ic387[71])) / ToNum(GetC(k_386, "T", ref _ic387[72])));
SetC(b_182, "x", Add(GetC(k_386, "x0", ref _ic387[73]), ((V)((ToNum(GetC(k_386, "D", ref _ic387[74])) * (((1D - EASE_32) * u_389) + (EASE_32 * (1D - ((1D - u_389) * (1D - u_389))))))))), ref _ic387[75]);
SetC(b_182, "vx", ((V)(((ToNum(GetC(k_386, "D", ref _ic387[76])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_389)))) / ToNum(GetC(k_386, "T", ref _ic387[77]))))), ref _ic387[78]);
} else {
SetC(b_182, "k", V.Null, ref _ic387[79]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic387[80])) * ToNum(h_383)))), ref _ic387[81]);
}
OpSetC(b_182, "rot", 0, ((V)(((ToNum(GetC(b_182, "vx", ref _ic387[82])) * ToNum(h_383)) / r_384))), ref _ic387[83]);
if (LtN(GetC(b_182, "x", ref _ic387[84]), r_384)) {
SetC(b_182, "k", V.Null, ref _ic387[85]);
SetC(b_182, "x", ((V)(r_384)), ref _ic387[86]);
SetC(b_182, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic387[87]))) * 0.75))), ref _ic387[88]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc390[15]);
}
if (GtN(GetC(b_182, "x", ref _ic387[89]), (LW_136 - r_384))) {
SetC(b_182, "k", V.Null, ref _ic387[90]);
SetC(b_182, "x", ((V)((LW_136 - r_384))), ref _ic387[91]);
SetC(b_182, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_182, "vx", ref _ic387[92])))) * 0.75))), ref _ic387[93]);
touched_177 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc390[16]);
}
{
foreach (V _k391 in new JsIter(hoops_169)) {
V o_392 = default;
o_392 = _k391;
if ((System.Math.Abs((ToNum(GetC(o_392, "y", ref _ic387[94])) - ToNum(GetC(b_182, "y", ref _ic387[95])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_182, "k", ref _ic387[96]) is var _t393 && !Truthy(_t393) ? _t393 : (LtN(GetC(b_182, "vy", ref _ic387[97]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k394 in new JsIter(Arr(((V)((ToNum(GetC(o_392, "x", ref _ic387[98])) - RR_27))), Add(GetC(o_392, "x", ref _ic387[99]), ((V)(RR_27)))))) {
V ex_395 = default;
ex_395 = _k394;
double nx_396 = 0;
double ny_397 = 0;
double d_398 = 0;
double m_399 = 0;
nx_396 = (ToNum(GetC(b_182, "x", ref _ic387[100])) - ToNum(ex_395));
ny_397 = (ToNum(GetC(b_182, "y", ref _ic387[101])) - ToNum(GetC(o_392, "y", ref _ic387[102])));
d_398 = Hypot(nx_396, ny_397);
m_399 = (r_384 + 3D);
if (((d_398 < m_399) && (d_398 > 0.000001))) {
double vn_400 = 0;
nx_396 = (nx_396 / d_398);
ny_397 = (ny_397 / d_398);
SetC(b_182, "k", V.Null, ref _ic387[103]);
OpSetC(b_182, "x", 0, ((V)((nx_396 * (m_399 - d_398)))), ref _ic387[104]);
OpSetC(b_182, "y", 0, ((V)((ny_397 * (m_399 - d_398)))), ref _ic387[105]);
vn_400 = ((ToNum(GetC(b_182, "vx", ref _ic387[106])) * nx_396) + (ToNum(GetC(b_182, "vy", ref _ic387[107])) * ny_397));
if ((vn_400 < 0D)) {
OpSetC(b_182, "vx", 1, ((V)(((1.55 * vn_400) * nx_396))), ref _ic387[108]);
OpSetC(b_182, "vy", 1, ((V)(((1.55 * vn_400) * ny_397))), ref _ic387[109]);
touched_177 = (true ? V.True : V.False);
if (((-vn_400) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc390[17]);
}
}
}
}
}
if ((((Lt(py_385, GetC(o_392, "y", ref _ic387[110])) && Ge(GetC(b_182, "y", ref _ic387[111]), GetC(o_392, "y", ref _ic387[112]))) && GtN(GetC(b_182, "vy", ref _ic387[113]), 0D)) && (System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic387[114])) - ToNum(GetC(o_392, "x", ref _ic387[115])))) < (RR_27 - 3D)))) {
Call(land_217, V.Undef, o_392);
return default;
}
}
}
if (((SEq(cur_171, g0_193) && GtN(GetC(b_182, "vy", ref _ic387[116]), 0D)) && GeN(GetC(b_182, "y", ref _ic387[117]), (KY_196 - RB_26)))) {
SetC(b_182, "y", SetC(b_182, "floor", ((V)((KY_196 - RB_26))), ref _ic387[118]), ref _ic387[119]);
SetC(b_182, "vy", ((V)(((-ToNum(GetC(b_182, "vy", ref _ic387[120]))) * 0.4))), ref _ic387[121]);
OpSetC(b_182, "vx", 2, ((V)(0.6)), ref _ic387[122]);
Call(die_219, V.Undef);
return default;
}
if (GtN(GetC(b_182, "y", ref _ic387[123]), ((cam_139 + VH_137) + 60D))) {
Call(die_219, V.Undef);
}
return default;
}, 1, "step", false);
land_217 = Fn((V _self401, int _argc402, V o_408, V _a405, V _a406, V _a407, V[] _rest403) => {
MC[] _mc414 = _mc;
IC[] _ic413 = _ic;
V swish_409 = default;
V sx_410 = default;
V sy_411 = default;
V keep_412 = default;
if (_self401.IsNullish) _self401 = GlobalV;
fly_173 = (false ? V.True : V.False);
SetC(o_408, "sway", ((V)(1D)), ref _ic413[124]);
if ((SEq(o_408, cur_171) || Gt(GetC(o_408, "y", ref _ic413[125]), GetC(cur_171, "y", ref _ic413[126])))) {
cur_171 = o_408;
Call(newMarker_210, V.Undef);
return default;
}
swish_409 = (!(Truthy(touched_177)) ? V.True : V.False);
sx_410 = Call(X_138, V.Undef, GetC(o_408, "x", ref _ic413[127]));
sy_411 = Call(Yy_140, V.Undef, GetC(o_408, "y", ref _ic413[128]));
coins_172 = Add(coins_172, ((V)(COIN_34)));
PostInc(ref climbed_174, 1D);
cur_171 = o_408;
cheerT_179 = t_178;
if (Truthy(swish_409)) {
PostInc(ref swishes_175, 1D);
}
InvokeC(ctx_130, "toast", ref _mc414[18], ((V)((Truthy(swish_409) ? "Swish!" : "Nice!"))), sx_410, ((V)((ToNum(sy_411) - 34D))), ((V)((Truthy(swish_409) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_218, V.Undef, sx_410, sy_411, ((V)(COIN_34)));
if (Truthy(swish_409)) {
Invoke(ctx_130, "burst", sx_410, sy_411, ((V)("star")), ((V)(8D)), Lit(ref _sh[19], _ln[19], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
}
InvokeC(SFX_22, "swish", ref _mc414[19]);
Call(GV("setTimeout", ref _ic413[131]), V.Undef, GetC(SFX_22, "score", ref _ic413[130]), ((V)(80D)));
keep_412 = InvokeC(hoops_169, "filter", ref _mc414[20], Fn((V _arrowThis422, int _argc415, V h_421, V _a418, V _a419, V _a420, V[] _rest416) => {
IC[] _ic423 = _ic;
return (Le(GetC(h_421, "y", ref _ic423[132]), Add(GetC(o_408, "y", ref _ic423[133]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_169, "filter", ref _mc414[22], Fn((V _arrowThis431, int _argc424, V h_430, V _a427, V _a428, V _a429, V[] _rest425) => {
MC[] _mc432 = _mc;
return (!(Truthy(InvokeC(keep_412, "includes", ref _mc432[21], h_430))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc414[23], dropHoop_205);
hoops_169 = keep_412;
Call(addHoops_206, V.Undef);
Call(newMarker_210, V.Undef);
Call(pill_211, V.Undef);
if (SEqN(climbed_174, 10D)) {
Call(GV("setTimeout", ref _ic413[134]), V.Undef, Fn((V _arrowThis446, int _argc440, V _a442, V _a443, V _a444, V _a445, V[] _rest441) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_218 = Fn((V _self447, int _argc448, V sx_454, V sy_455, V n_456, V _a453, V[] _rest449) => {
MC[] _mc463 = _mc;
V tx_457 = default;
V ty_458 = default;
if (_self447.IsNullish) _self447 = GlobalV;
{ Tup _t459 = CallT(pillXY_212, V.Undef).Listed();
tx_457 = _t459.Get(0);
ty_458 = _t459.Get(1);
}
{
double i_460 = 0;
i_460 = 0D;
while (true) {
if (!(Lt(((V)(i_460)), n_456))) break;
V g_462 = default;
g_462 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[20], _ln[20], ((V)("hidden"))), coinsL_158);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[21], _ln[21], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_462);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[22], _ln[22], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_462);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[23], _ln[23], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_462);
PushC(fly2_185, ref _mc463[24], Lit(ref _sh[24], _ln[24], g_462, Add(sx_454, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_455, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_457, ty_458, ((V)(((-i_460) * 0.1))), ((V)(0.6))));
i_460++;
}
}
return default;
}, 3, "spawnCoins", false);
die_219 = Fn((V _self464, int _argc465, V _a467, V _a468, V _a469, V _a470, V[] _rest466) => {
MC[] _mc471 = _mc;
if (_self464.IsNullish) _self464 = GlobalV;
if (Truthy(dead_176)) {
return default;
}
dead_176 = (true ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc471[25]);
settled_184 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc471[26], coins_172);
InvokeC(ctx_130, "hint", ref _mc471[27], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc471[28], Lit(ref _sh[25], _ln[25], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_174).S((SEqN(climbed_174, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_175).S((SEqN(swishes_175, 1D) ? " swish" : " swishes")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_220 = Fn((V _self472, int _argc473, V dt_479, V _a476, V _a477, V _a478, V[] _rest474) => {
MC[] _mc487 = _mc;
IC[] _ic491 = _ic;
V gy_480 = default;
V seen_481 = default;
V o_482 = default;
V inside_483 = default;
V slot_484 = default;
V bx_485 = default;
V by_486 = default;
if (_self472.IsNullish) _self472 = GlobalV;
InvokeC(YG_16, "set", ref _mc487[29], clouds_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_142) + CT_142) % CT_142) - CT_142))))).S(")").End())));
gy_480 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_481 = (Lt(gy_480, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc487[30], yard_150, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_480)).S(")").End())));
InvokeC(YG_16, "set", ref _mc487[31], tower_149, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, (Lt(gy_480, Add(H_134, FH_147)) ? gy_480 : ((V)((ToNum(gy_480) - (System.Math.Floor(((ToNum(gy_480) - ToNum(H_134)) / ToNum(FH_147))) * ToNum(FH_147)))))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc487[32], yard_150, ((V)("visibility")), ((V)((Lt(gy_480, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k488 in new JsIter(hoops_169)) {
V o_489 = default;
o_489 = _k488;
V tr_490 = default;
tr_490 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_489, "x", ref _ic491[135])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_489, "y", ref _ic491[136])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc487[33], GetC(o_489, "gB", ref _ic491[137]), ((V)("transform")), tr_490);
InvokeC(YG_16, "set", ref _mc487[34], GetC(o_489, "gF", ref _ic491[138]), ((V)("transform")), tr_490);
if (!SEq(GetC(o_489, "sway", ref _ic491[139]), GetC(o_489, "netSw", ref _ic491[140]))) {
SetC(o_489, "netSw", GetC(o_489, "sway", ref _ic491[141]), ref _ic491[142]);
InvokeC(GetC(o_489, "net", ref _ic491[143]), "setAttribute", ref _mc487[35], ((V)("d")), Call(netD_199, V.Undef, o_489));
}
}
}
o_482 = Call(next_207, V.Undef);
if (Truthy(((o_482 is var _t492 && !Truthy(_t492) ? _t492 : (!(Truthy(dead_176)) ? V.True : V.False)) is var _t495 && !Truthy(_t495) ? _t495 : (((!(Truthy(GetC(mk_183, "stop", ref _ic491[144]))) ? V.True : V.False) is var _t493 && Truthy(_t493) ? _t493 : fly_173) is var _t494 && Truthy(_t494) ? _t494 : (SEqS(phase_187, "windup") ? V.True : V.False))))) {
double r_496 = 0;
double pop_497 = 0;
r_496 = ((RB_26 * 1.3) * s_135);
pop_497 = (Truthy(GetC(mk_183, "stop", ref _ic491[146])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_183, "t", ref _ic491[145])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc487[36], tgt_153, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc487[37], tgt_153, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_183, "x", ref _ic491[147])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, Add((Truthy(GetC(mk_183, "stop", ref _ic491[150])) ? GetC(mk_183, "y", ref _ic491[148]) : GetC(o_482, "y", ref _ic491[149])), ((V)(SQ_202)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_496 * pop_497))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc487[38], tRed_160, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic491[151])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc487[39], tGold_161, ((V)("visibility")), ((V)((Truthy(GetC(mk_183, "stop", ref _ic491[152])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc487[40], tgt_153, ((V)("visibility")), ((V)("hidden")));
}
inside_483 = InvokeC(hoops_169, "some", ref _mc487[41], Fn((V _arrowThis505, int _argc498, V q_504, V _a501, V _a502, V _a503, V[] _rest499) => {
IC[] _ic506 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_182, "x", ref _ic506[153])) - ToNum(GetC(q_504, "x", ref _ic506[154])))) < RR_27) && GtN(GetC(b_182, "y", ref _ic506[155]), (ToNum(GetC(q_504, "y", ref _ic506[156])) - RB_26))) && Lt(GetC(b_182, "y", ref _ic506[157]), Add(GetC(q_504, "y", ref _ic506[158]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_484 = (Truthy(inside_483) ? slotA_155 : slotB_157);
if (!SEq(ballIn_165, slot_484)) {
ballIn_165 = slot_484;
InvokeC(slot_484, "appendChild", ref _mc487[42], ballB_162);
InvokeC(slot_484, "appendChild", ref _mc487[43], ballS_163);
}
bx_485 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_182, "x", ref _ic491[159])));
by_486 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic491[160])));
InvokeC(YG_16, "set", ref _mc487[44], ballB_162, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_485).S(" ").V(by_486).S(")").End())));
InvokeC(YG_16, "set", ref _mc487[45], ballS_163, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_485).S(" ").V(by_486).S(") rotate(").N(Round(((ToNum(GetC(b_182, "rot", ref _ic491[161])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_166, "hide", ref _mc487[46], (!(Truthy(seen_481)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc487[47], shK_154, ((V)("visibility")), ((V)((Truthy(seen_481) ? "visible" : "hidden"))));
if (Truthy(seen_481)) {
V kx_507 = default;
V cheer_508 = default;
double hop_509 = 0;
double ky_510 = 0;
double dx_511 = 0;
double dy_512 = 0;
double el_513 = 0;
V E_514 = default;
V yw_515 = default;
kx_507 = Call(X_138, V.Undef, ((V)(KXc_167)));
cheer_508 = ((((ToNum(t_178) - ToNum(cheerT_179)) < 1D) || !(Truthy(launched_180))) ? V.True : V.False);
hop_509 = (Truthy((cheer_508 is var _t516 && !Truthy(_t516) ? _t516 : launched_180)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_178) * 8D))) * 6D) : 0D);
ky_510 = (ToNum(Add(gy_480, ((V)((40D * s_135))))) - hop_509);
InvokeC(me_166, "set", ref _mc487[48], kx_507, ((V)(ky_510)), ((V)(KSZ_168)));
InvokeC(YG_16, "set", ref _mc487[49], shK_154, ((V)("cx")), Call(r2_21, V.Undef, kx_507));
InvokeC(YG_16, "set", ref _mc487[50], shK_154, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_480, ((V)((40D * s_135)))), ((V)(2D)))));
dx_511 = (ToNum(Call(X_138, V.Undef, GetC(b_182, "x", ref _ic491[162]))) - ToNum(kx_507));
dy_512 = ((ky_510 - (KSZ_168 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_182, "y", ref _ic491[163]))));
el_513 = FdLibm.Atan2(dy_512, Max(30D, System.Math.Abs(dx_511)));
E_514 = Lit(ref _sh[26], _ln[26], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_513 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_513 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_511 / 120D))), ((V)((-1D))), ((V)(1D))));
yw_515 = (Truthy(dead_176) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_511 / 6D))), ((V)((-35D))), ((V)(35D))));
if (SEqS(kst_189, "dribble")) {
double u_517 = 0;
double d_518 = 0;
u_517 = ((ToNum(t_178) % 0.5) / 0.5);
d_518 = System.Math.Abs(((2D * u_517) - 1D));
Object_assign(E_514, Lit(ref _sh[27], _ln[27], Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_518 * d_518)))), ((V)(32D)), ((V)((0.03 * FdLibm.Sin(((ToNum(t_178) * System.Math.PI) * 4D))))), ((V)((-0.3))), ((V)(0.5)), ((V)(0.4))));
yw_515 = ((V)(16D));
} else {
if (SEqS(kst_189, "windup")) {
V T1_519 = default;
V T2_520 = default;
V T3_521 = default;
V wt_522 = default;
{ V _t523 = WIND_194;
{ V _t524 = ListOf(_t523);
{ V _t525 = GetIdx(_t524, 0D);
T1_519 = _t525; }
{ V _t526 = GetIdx(_t524, 1D);
T2_520 = _t526; }
{ V _t527 = GetIdx(_t524, 2D);
T3_521 = _t527; }
} }
wt_522 = (Truthy(wind_188) ? GetC(wind_188, "t", ref _ic491[164]) : ((V)(0D)));
yw_515 = ((V)((-6D)));
if (Lt(wt_522, T1_519)) {
V a_528 = default;
a_528 = Call(SM_20, V.Undef, ((V)((ToNum(wt_522) / ToNum(T1_519)))));
Object_assign(E_514, Lit(ref _sh[28], _ln[28], Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_528), Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_528), ((V)((0.08 * ToNum(a_528))))));
} else {
if (Lt(wt_522, T2_520)) {
Object_assign(E_514, Lit(ref _sh[29], _ln[29], ((V)(112D)), ((V)(112D)), ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_522) - ToNum(T1_519)) / (ToNum(T2_520) - ToNum(T1_519))))))))))), ((V)((-0.2))), ((V)(0.4))));
} else {
double c_529 = 0;
c_529 = Min(1D, ((ToNum(wt_522) - ToNum(T2_520)) / (ToNum(T3_521) - ToNum(T2_520))));
Object_assign(E_514, Lit(ref _sh[30], _ln[30], Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_529))), Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_529))), Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_529))), ((V)((4D * c_529))), Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_529))), Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_529)))));
}
}
} else {
if (SEqS(kst_189, "throw")) {
V a_530 = default;
V d_531 = default;
a_530 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(kt_190) / 0.12)))));
d_531 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(kt_190) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
Object_assign(E_514, Lit(ref _sh[31], _ln[31], Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_530), ((V)(40D)), d_531), Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_530), ((V)(40D)), d_531), ((V)((((-0.12) * (1D - (ToNum(a_530) * 0.6))) * (1D - ToNum(d_531)))))));
yw_515 = ((V)((-6D)));
} else {
if (Truthy(dead_176)) {
Object_assign(E_514, Lit(ref _sh[32], _ln[32], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_508 is var _t532 && !Truthy(_t532) ? _t532 : launched_180))) {
double wv_533 = 0;
wv_533 = (FdLibm.Sin((ToNum(t_178) * 20D)) * 14D);
Object_assign(E_514, Lit(ref _sh[33], _ln[33], ((V)((150D + wv_533))), ((V)((150D - wv_533))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_509))));
} else {
if (!(Truthy(launched_180))) {
Object_assign(E_514, Lit(ref _sh[34], _ln[34], ((V)((60D + (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_178) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
}
}
}
InvokeC(me_166, "pose", ref _mc487[51], E_514);
InvokeC(me_166, "yaw", ref _mc487[52], yw_515);
}
{
double i_534 = 0;
i_534 = (ToNum(GetLen(fly2_185)) - 1D);
while (true) {
if (!((i_534 >= 0D))) break;
V p_536 = default;
V q_537 = default;
V x_538 = default;
double y_539 = 0;
double k_540 = 0;
double w_541 = 0;
p_536 = GetIdx(fly2_185, i_534);
OpSetC(p_536, "t", 0, dt_479, ref _ic491[165]);
if (LtN(GetC(p_536, "t", ref _ic491[166]), 0D)) {
goto _cont535;
}
if (Ge(GetC(p_536, "t", ref _ic491[167]), GetC(p_536, "d", ref _ic491[168]))) {
InvokeC(GetC(p_536, "g", ref _ic491[169]), "remove", ref _mc487[53]);
InvokeC(fly2_185, "splice", ref _mc487[54], ((V)(i_534)), ((V)(1D)));
if (!(Truthy(settled_184))) {
InvokeC(ctx_130, "add", ref _mc487[55], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc487[56]);
goto _cont535;
}
q_537 = InvokeC(GetC(YG_16, "ease", ref _ic491[172]), "io", ref _mc487[57], ((V)((ToNum(GetC(p_536, "t", ref _ic491[170])) / ToNum(GetC(p_536, "d", ref _ic491[171]))))));
x_538 = Call(lerp_19, V.Undef, GetC(p_536, "sx", ref _ic491[173]), GetC(p_536, "tx", ref _ic491[174]), q_537);
y_539 = (ToNum(Call(lerp_19, V.Undef, GetC(p_536, "sy", ref _ic491[175]), GetC(p_536, "ty", ref _ic491[176]), q_537)) - (FdLibm.Sin((System.Math.PI * ToNum(q_537))) * 50D));
k_540 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_537)))));
w_541 = FdLibm.Cos((ToNum(GetC(p_536, "t", ref _ic491[177])) * 14D));
InvokeC(GetC(p_536, "g", ref _ic491[178]), "setAttribute", ref _mc487[58], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_536, "g", ref _ic491[179]), "setAttribute", ref _mc487[59], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_538)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_539)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_540 * Max(0.15, System.Math.Abs(w_541))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_540)))).S(")").End())));
_cont535: ;
i_534--;
}
}
return default;
}, 1, "view", false);
reset_221 = Fn((V _self542, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc550 = _mc;
IC[] _ic561 = _ic;
V h0_549 = default;
if (_self542.IsNullish) _self542 = GlobalV;
if (Truthy(hoops_169)) {
InvokeC(hoops_169, "forEach", ref _mc550[60], dropHoop_205);
}
InvokeC(fly2_185, "forEach", ref _mc550[62], Fn((V _arrowThis558, int _argc551, V p_557, V _a554, V _a555, V _a556, V[] _rest552) => {
MC[] _mc560 = _mc;
IC[] _ic559 = _ic;
return InvokeC(GetC(p_557, "g", ref _ic559[180]), "remove", ref _mc560[61]);
}, 1, "", true));
fly2_185 = Arr();
h0_549 = Call(mkHoop_204, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_169 = Arr(h0_549);
made_170 = ((V)(1D));
cur_171 = h0_549;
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
b_182 = Lit(ref _sh[35], _ln[35], GetC(h0_549, "x", ref _ic561[181]), Add(GetC(h0_549, "y", ref _ic561[182]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_206, V.Undef);
cam_139 = (ToNum(GetC(h0_549, "y", ref _ic561[183])) - (VH_137 * AT_25));
@base_192 = h0_549;
g0_193 = Lit(ref _sh[36], _ln[36], ((V)(KXc_167)), ((V)(KY_196)));
cur_171 = g0_193;
phase_187 = ((V)("dribble"));
kst_189 = ((V)("dribble"));
kt_190 = ((V)(0D));
dribU_191 = ((V)(0D));
wind_188 = V.Null;
SetC(b_182, "x", CallT(rigAt_198, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic561[184]);
SetC(b_182, "y", ((V)((KY_196 - RB_26))), ref _ic561[185]);
Call(newMarker_210, V.Undef);
Call(view_220, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t562 = ctx_130;
if (_t562.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t562));
{ V _t563 = Get(_t562, "bg");
bg_131 = _t563; }
{ V _t564 = Get(_t562, "fg");
fg_132 = _t564; }
{ V _t565 = Get(_t562, "W");
W_133 = _t565; }
{ V _t566 = Get(_t562, "H");
H_134 = _t566; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis574, int _argc567, V x_573, V _a570, V _a571, V _a572, V[] _rest568) => {
return ((V)((ToNum(x_573) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis582, int _argc575, V y_581, V _a578, V _a579, V _a580, V[] _rest576) => {
return ((V)(((ToNum(y_581) - cam_139) * s_135)));
}, 1, "", true);
ST_141 = GetC(YG_16, "ST", ref _ic583[186]);
Invoke(ST_141, "sky", bg_131, ((V)((-20D))), Add(H_134, ((V)(20D))), ((V)((ToNum(W_133) * 0.93))), ((V)((ToNum(H_134) * 0.16))), ((V)(1D)));
CT_142 = 720D;
clouds_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k584 in new JsIter(Arr(((V)(0D)), ((V)(CT_142))))) {
V y0_585 = default;
y0_585 = _k584;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc601[64], Fn((V _arrowThis599, int _argc586, V _a588, V _a589, V _a590, V _a591, V[] _rest587) => {
MC[] _mc600 = _mc;
V x_594 = default;
V y_596 = default;
V k_598 = default;
{ V _t592 = ListOf(_a588);
{ V _t593 = GetIdx(_t592, 0D);
x_594 = _t593; }
{ V _t595 = GetIdx(_t592, 1D);
y_596 = _t595; }
{ V _t597 = GetIdx(_t592, 2D);
k_598 = _t597; }
}
return InvokeC(ST_141, "cloud", ref _mc600[63], clouds_143, Call(r2_21, V.Undef, ((V)((ToNum(x_594) * ToNum(W_133))))), Add(y0_585, y_596), k_598);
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
V Rc_602 = default;
double top_603 = 0;
V INK_604 = default;
double pw_605 = 0;
JsStrBuf sd_606 = null;
JsStrBuf band_607 = null;
Rc_602 = Fn((V _arrowThis618, int _argc608, V x_614, V y_615, V w_616, V h_617, V[] _rest609) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, x_614)).S(" ").V(Call(r2_21, V.Undef, y_615)).S("h").V(Call(r2_21, V.Undef, w_616)).S("v").V(Call(r2_21, V.Undef, h_617)).S("h").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_616)))))).S("Z").End()));
}, 4, "", true);
top_603 = ((-NF_148) * ToNum(FH_147));
INK_604 = GetC(ST_141, "INK", ref _ic583[187]);
pw_605 = (16D * s_135);
sd_606 = JsStrBuf.Local("");
band_607 = JsStrBuf.Local("");
{
double i_619 = 0;
i_619 = 0D;
while (true) {
if (!((i_619 < NF_148))) break;
double yb_621 = 0;
double yt_622 = 0;
yb_621 = ((-i_619) * ToNum(FH_147));
yt_622 = (yb_621 - ToNum(FH_147));
{
double yy_623 = 0;
yy_623 = (yt_622 + (10D * s_135));
while (true) {
if (!((yy_623 < (yb_621 - (7D * s_135))))) break;
sd_606.S("M").V(Call(r2_21, V.Undef, ((V)((BX0_145 + pw_605))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_623)))).S("H").V(Call(r2_21, V.Undef, ((V)((BX1_146 - pw_605)))));
yy_623 = (yy_623 + (10D * s_135));
}
}
band_607.V(Call(Rc_602, V.Undef, ((V)((BX0_145 - 5D))), ((V)((yb_621 - (7D * s_135)))), ((V)(((2D * BW_144) + 10D))), ((V)((7D * s_135)))));
i_619++;
}
}
InvokeC(ST_141, "P", ref _mc601[65], tower_149, Call(Rc_602, V.Undef, ((V)(BX0_145)), ((V)(top_603)), ((V)((2D * BW_144))), ((V)(((-top_603) + 4D)))), ((V)("#f2cfae")), Lit(ref _sh[37], _ln[37], INK_604, ((V)(2.4))));
InvokeC(ST_141, "P", ref _mc601[66], tower_149, ((V)(sd_606.Str)), ((V)("none")), Lit(ref _sh[38], _ln[38], ((V)("#e6bb94")), ((V)(1.3))));
InvokeC(ST_141, "P", ref _mc601[67], tower_149, Add(Call(Rc_602, V.Undef, ((V)(BX0_145)), ((V)(top_603)), ((V)(pw_605)), ((V)(((-top_603) + 4D)))), Call(Rc_602, V.Undef, ((V)((BX1_146 - pw_605))), ((V)(top_603)), ((V)(pw_605)), ((V)(((-top_603) + 4D))))), ((V)("#e2ad85")), Lit(ref _sh[39], _ln[39], INK_604, ((V)(1.6))));
InvokeC(ST_141, "P", ref _mc601[68], tower_149, ((V)(band_607.Str)), ((V)("#fff3df")), Lit(ref _sh[40], _ln[40], INK_604, ((V)(1.4))));
}
yard_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
onTower_151 = Fn((V _arrowThis632, int _argc625, V x_631, V _a628, V _a629, V _a630, V[] _rest626) => {
return ((GtN(x_631, (BX0_145 - 40D)) && LtN(x_631, (BX1_146 + 40D))) ? V.True : V.False);
}, 1, "", true);
InvokeC(ST_141, "P", ref _mc601[69], yard_150, ((V)(JsStrBuf.Begin().S("M-10 0V-16Q").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.25))))).S(" -28 ").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.5))))).S(" -17T").V(Call(r2_21, V.Undef, Add(W_133, ((V)(10D))))).S(" -16V0Z").End())), ((V)("#cfe7bf")));
Invoke(ST_141, "trees", yard_150, ((V)(40D)), Add(W_133, ((V)(30D))), ((V)((-12D))), ((V)(115D)), ((V)(0.5)), GetC(ST_141, "PALE", ref _ic583[188]), ((V)(11D)), onTower_151);
Invoke(ST_141, "trees", yard_150, ((V)(30D)), Add(W_133, ((V)(40D))), ((V)(2D)), ((V)(150D)), ((V)(1D)), GetC(ST_141, "LIVE", ref _ic583[189]), ((V)(5D)), onTower_151);
Invoke(ST_141, "fence", yard_150, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)((-38D))), ((V)(40D)));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[41], _ln[41], ((V)((-20D))), ((V)(0D)), Add(W_133, ((V)(40D))), ((V)(260D)), ((V)("url(#ygGrassS)"))), yard_150);
Invoke(ST_141, "lawn", yard_150, ((V)((-10D))), Add(W_133, ((V)(10D))), ((V)(0D)), ((V)(92D)), Lit(ref _sh[42], _ln[42], ((V)(50D))));
hoopsB_152 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
tgt_153 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
shK_154 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[43], _ln[43], ((V)(26D)), ((V)(5D)), ((V)("#3a2a55")), ((V)(0.18))), bg_131);
slotA_155 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
hoopsF_156 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
slotB_157 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
coinsL_158 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
tSh_159 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[44], _ln[44], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgt_153);
tRed_160 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgt_153);
tGold_161 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[45], _ln[45], ((V)("hidden"))), tgt_153);
InvokeC(Arr(Arr(tRed_160, ((V)("#e8332e"))), Arr(tGold_161, ((V)("#ffb800")))), "forEach", ref _mc601[71], Fn((V _arrowThis644, int _argc633, V _a635, V _a636, V _a637, V _a638, V[] _rest634) => {
MC[] _mc657 = _mc;
V g_641 = default;
V red_643 = default;
{ V _t639 = ListOf(_a635);
{ V _t640 = GetIdx(_t639, 0D);
g_641 = _t640; }
{ V _t642 = GetIdx(_t639, 1D);
red_643 = _t642; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], ((V)(1D)), red_643, ((V)("#3d1268")), ((V)(0.14))), g_641);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_643), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_643)), "forEach", ref _mc657[70], Fn((V _arrowThis656, int _argc645, V _a647, V _a648, V _a649, V _a650, V[] _rest646) => {
V q_653 = default;
V c_655 = default;
{ V _t651 = ListOf(_a647);
{ V _t652 = GetIdx(_t651, 0D);
q_653 = _t652; }
{ V _t654 = GetIdx(_t651, 1D);
c_655 = _t654; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], q_653, c_655), g_641);
}, 1, "", true));
return default;
}, 1, "", true));
ballB_162 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_157);
ballS_163 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_157);
R0_164 = (RB_26 * s_135);
ballIn_165 = slotB_157;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[48], _ln[48], Call(r2_21, V.Undef, ((V)(R0_164))), ((V)("url(#ygBall)"))), ballB_162);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[49], _ln[49], Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_164 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_164 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_162);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_164))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_164)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_164))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_164)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_164) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_164 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_163);
me_166 = InvokeC(ctx_130, "creature", ref _mc601[72], GetC(ctx_130, "playerKey", ref _ic583[190]), Lit(ref _sh[51], _ln[51], ((V)(0D))));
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
phase_187 = V.Undef;
wind_188 = V.Undef;
kst_189 = V.Undef;
kt_190 = V.Undef;
dribU_191 = V.Undef;
@base_192 = V.Undef;
g0_193 = V.Undef;
WIND_194 = Arr(((V)(0.12)), ((V)(0.2)), ((V)(0.41)));
FOOT_195 = 93D;
KY_196 = (GROUND_31 + 40D);
RU_197 = Fn((V _arrowThis664, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
return ((V)(((KSZ_168 / 100D) / s_135)));
}, 0, "", true);
rigAt_198 = FnTup((V _arrowThis673, int _argc665, V rx_671, V ry_672, V _a669, V _a670, V[] _rest666) => {
return new Tup(((V)((KXc_167 + ((ToNum(rx_671) - 50D) * ToNum(Call(RU_197, V.Undef)))))), ((V)((KY_196 + ((ToNum(ry_672) - FOOT_195) * ToNum(Call(RU_197, V.Undef)))))));
}, 2, "", true);
HI_200 = ((V)("#4b3b22"));
GT_201 = ((V)("#e0a21c"));
SQ_202 = (-27.5);
mkHoop_204 = Fn((V _arrowThis683, int _argc674, V x_680, V y_681, V vx_682, V _a679, V[] _rest675) => {
V o_684 = default;
o_684 = Lit(ref _sh[52], _ln[52], x_680, y_681, vx_682, ((V)(0D)));
Call(drawHoop_203, V.Undef, o_684);
return o_684;
return default;
}, 3, "", true);
dropHoop_205 = Fn((V _arrowThis692, int _argc685, V o_691, V _a688, V _a689, V _a690, V[] _rest686) => {
MC[] _mc694 = _mc;
IC[] _ic693 = _ic;
InvokeC(GetC(o_691, "gB", ref _ic693[191]), "remove", ref _mc694[73]);
InvokeC(GetC(o_691, "gF", ref _ic693[192]), "remove", ref _mc694[74]);
return default;
}, 1, "", true);
next_207 = Fn((V _arrowThis701, int _argc695, V _a697, V _a698, V _a699, V _a700, V[] _rest696) => {
MC[] _mc721 = _mc;
return InvokeC(InvokeC(hoops_169, "filter", ref _mc721[75], Fn((V _arrowThis719, int _argc712, V o_718, V _a715, V _a716, V _a717, V[] _rest713) => {
IC[] _ic720 = _ic;
return (LtN(GetC(o_718, "y", ref _ic720[195]), (ToNum(GetC(cur_171, "y", ref _ic720[196])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc721[76], Fn((V _arrowThis710, int _argc702, V a_708, V o_709, V _a706, V _a707, V[] _rest703) => {
IC[] _ic711 = _ic;
return ((!(Truthy(a_708)) || Gt(GetC(o_709, "y", ref _ic711[193]), GetC(a_708, "y", ref _ic711[194]))) ? o_709 : a_708);
}, 2, "", true), V.Null);
}, 0, "", true);
range_208 = FnTup((V _arrowThis728, int _argc722, V _a724, V _a725, V _a726, V _a727, V[] _rest723) => {
double c_729 = 0;
c_729 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_729 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_729 + 250D)))));
return default;
}, 0, "", true);
speed_209 = Fn((V _arrowThis736, int _argc730, V _a732, V _a733, V _a734, V _a735, V[] _rest731) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_174))))));
}, 0, "", true);
api_222 = NewObj(10).Put("start", Fn((V _self737, int _argc738, V _a740, V _a741, V _a742, V _a743, V[] _rest739) => {
MC[] _mc744 = _mc;
if (_self737.IsNullish) _self737 = GlobalV;
live_186 = (true ? V.True : V.False);
Call(reset_221, V.Undef);
Call(pill_211, V.Undef);
InvokeC(ctx_130, "hint", ref _mc744[77], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self745, int _argc746, V dt_752, V _a749, V _a750, V _a751, V[] _rest747) => {
IC[] _ic753 = _ic;
if (_self745.IsNullish) _self745 = GlobalV;
t_178 = Add(t_178, dt_752);
kt_190 = Add(kt_190, dt_752);
if ((SEqS(kst_189, "throw") && GtN(kt_190, 0.45))) {
kst_189 = ((V)("watch"));
}
if ((SEqS(phase_187, "dribble") || SEqS(phase_187, "windup"))) {
Call(dribble_215, V.Undef, dt_752);
}
if (Truthy(live_186)) {
OpSetC(mk_183, "t", 0, dt_752, ref _ic753[197]);
{
foreach (V _k754 in new JsIter(hoops_169)) {
V o_755 = default;
o_755 = _k754;
SetC(o_755, "sway", ((V)(Max(0D, (ToNum(GetC(o_755, "sway", ref _ic753[198])) - (ToNum(dt_752) * 2D))))), ref _ic753[199]);
if (Truthy(GetC(o_755, "vx", ref _ic753[200]))) {
V lo_756 = default;
V hi_757 = default;
OpSetC(o_755, "x", 0, ((V)((ToNum(GetC(o_755, "vx", ref _ic753[201])) * ToNum(dt_752)))), ref _ic753[202]);
{ Tup _t758 = CallT(range_208, V.Undef).Listed();
lo_756 = _t758.Get(0);
hi_757 = _t758.Get(1);
}
if (Lt(GetC(o_755, "x", ref _ic753[203]), lo_756)) {
SetC(o_755, "x", lo_756, ref _ic753[204]);
SetC(o_755, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_755, "vx", ref _ic753[205]))))), ref _ic753[206]);
}
if (Gt(GetC(o_755, "x", ref _ic753[207]), hi_757)) {
SetC(o_755, "x", hi_757, ref _ic753[208]);
SetC(o_755, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_755, "vx", ref _ic753[209])))))), ref _ic753[210]);
}
}
}
}
if ((!(Truthy(GetC(mk_183, "stop", ref _ic753[211]))) && !(Truthy(dead_176)))) {
V lo_759 = default;
V hi_760 = default;
{ Tup _t761 = CallT(range_208, V.Undef).Listed();
lo_759 = _t761.Get(0);
hi_760 = _t761.Get(1);
}
OpSetC(mk_183, "x", 0, ((V)(((ToNum(GetC(mk_183, "dir", ref _ic753[212])) * ToNum(Call(speed_209, V.Undef))) * ToNum(dt_752)))), ref _ic753[213]);
if (Lt(GetC(mk_183, "x", ref _ic753[214]), lo_759)) {
SetC(mk_183, "x", lo_759, ref _ic753[215]);
SetC(mk_183, "dir", ((V)(1D)), ref _ic753[216]);
}
if (Gt(GetC(mk_183, "x", ref _ic753[217]), hi_760)) {
SetC(mk_183, "x", hi_760, ref _ic753[218]);
SetC(mk_183, "dir", ((V)((-1D))), ref _ic753[219]);
}
}
if (Truthy(fly_173)) {
acc_181 = Add(acc_181, dt_752);
while (Truthy((((GeN(acc_181, (1D / 240D)) ? V.True : V.False) is var _t762 && !Truthy(_t762) ? _t762 : fly_173) is var _t763 && !Truthy(_t763) ? _t763 : (!(Truthy(dead_176)) ? V.True : V.False)))) {
acc_181 = ((V)((ToNum(acc_181) - (1D / 240D))));
Call(step_216, V.Undef, ((V)((1D / 240D))));
}
} else {
if ((!(Truthy(dead_176)) && !SEq(cur_171, g0_193))) {
SetC(b_182, "x", GetC(cur_171, "x", ref _ic753[220]), ref _ic753[221]);
SetC(b_182, "y", Add(GetC(cur_171, "y", ref _ic753[222]), ((V)(9D))), ref _ic753[223]);
}
}
if (!(Truthy(dead_176))) {
cam_139 = (cam_139 + (((ToNum((SEq(cur_171, g0_193) ? GetC(@base_192, "y", ref _ic753[224]) : GetC(cur_171, "y", ref _ic753[225]))) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_752) * 3.5))));
} else {
if (LtN(GetC(b_182, "y", ref _ic753[226]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_182, "vy", 0, ((V)((G_28 * ToNum(dt_752)))), ref _ic753[227]);
OpSetC(b_182, "y", 0, ((V)((ToNum(GetC(b_182, "vy", ref _ic753[228])) * ToNum(dt_752)))), ref _ic753[229]);
OpSetC(b_182, "x", 0, ((V)((ToNum(GetC(b_182, "vx", ref _ic753[230])) * ToNum(dt_752)))), ref _ic753[231]);
OpSetC(b_182, "rot", 0, ((V)(((ToNum(GetC(b_182, "vx", ref _ic753[232])) * ToNum(dt_752)) / RB_26))), ref _ic753[233]);
if ((!GetC(b_182, "floor", ref _ic753[234]).IsNullish && Gt(GetC(b_182, "y", ref _ic753[235]), GetC(b_182, "floor", ref _ic753[236])))) {
SetC(b_182, "y", GetC(b_182, "floor", ref _ic753[237]), ref _ic753[238]);
SetC(b_182, "vy", ((V)(((System.Math.Abs(ToNum(GetC(b_182, "vy", ref _ic753[240]))) < 40D) ? 0D : ((-System.Math.Abs(ToNum(GetC(b_182, "vy", ref _ic753[239])))) * 0.45)))), ref _ic753[241]);
OpSetC(b_182, "vx", 2, ((V)(0.7)), ref _ic753[242]);
}
}
}
}
Call(view_220, V.Undef, dt_752);
return default;
}, 1, "update", false)).Put("down", down_213).Put("key", Fn((V _self764, int _argc765, V k_771, V dn_772, V _a769, V _a770, V[] _rest766) => {
if (_self764.IsNullish) _self764 = GlobalV;
if ((SEqS(k_771, " ") || SEqS(k_771, "Enter"))) {
if (Truthy(dn_772)) {
Call(down_213, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self773, int _argc774, V _a776, V _a777, V _a778, V _a779, V[] _rest775) => {
if (_self773.IsNullish) _self773 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self780, int _argc781, V _a783, V _a784, V _a785, V _a786, V[] _rest782) => {
if (_self780.IsNullish) _self780 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self787, int _argc788, V _a790, V _a791, V _a792, V _a793, V[] _rest789) => {
MC[] _mc804 = _mc;
if (_self787.IsNullish) _self787 = GlobalV;
InvokeC(fly2_185, "forEach", ref _mc804[79], Fn((V _arrowThis801, int _argc794, V p_800, V _a797, V _a798, V _a799, V[] _rest795) => {
MC[] _mc803 = _mc;
IC[] _ic802 = _ic;
return InvokeC(GetC(p_800, "g", ref _ic802[243]), "remove", ref _mc803[78]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis811, int _argc805, V _a807, V _a808, V _a809, V _a810, V[] _rest806) => {
IC[] _ic813 = _ic;
V o_812 = default;
o_812 = Call(next_207, V.Undef);
return Lit(ref _sh[56], _ln[56], climbed_174, coins_172, swishes_175, dead_176, fly_173, Lit(ref _sh[53], _ln[53], GetC(mk_183, "x", ref _ic813[244]), GetC(mk_183, "dir", ref _ic813[245]), GetC(mk_183, "stop", ref _ic813[246])), Call(speed_209, V.Undef), Call(range_208, V.Undef), (Truthy(o_812) ? Lit(ref _sh[54], _ln[54], GetC(o_812, "x", ref _ic813[247]), GetC(o_812, "y", ref _ic813[248]), GetC(o_812, "vx", ref _ic813[249])) : V.Null), Lit(ref _sh[55], _ln[55], GetC(b_182, "x", ref _ic813[250]), GetC(b_182, "y", ref _ic813[251])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis821, int _argc814, V tx_820, V _a817, V _a818, V _a819, V[] _rest815) => {
IC[] _ic825 = _ic;
V o_822 = default;
double top_823 = 0;
double vy_824 = 0;
o_822 = Call(next_207, V.Undef);
if (!(Truthy(o_822))) {
return ((V)(0D));
}
top_823 = (Min(ToNum(GetC(b_182, "y", ref _ic825[252])), ToNum(GetC(o_822, "y", ref _ic825[253]))) - APEX_30);
vy_824 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_182, "y", ref _ic825[254])) - top_823))));
return ((V)((((-vy_824) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_822, "y", ref _ic825[255])) - top_823)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis832, int _argc826, V _a828, V _a829, V _a830, V _a831, V[] _rest827) => {
return Call(down_213, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_221, V.Undef);
return api_222;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[256]);
at_38 = InvokeC(L_37, "findIndex", ref _mc833[81], Fn((V _arrowThis841, int _argc834, V x_840, V _a837, V _a838, V _a839, V[] _rest835) => {
IC[] _ic842 = _ic;
return (SEqS(GetC(x_840, "id", ref _ic842[257]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc833[82], Fn((V _arrowThis850, int _argc843, V x_849, V _a846, V _a847, V _a848, V[] _rest844) => {
IC[] _ic851 = _ic;
return (SEqS(GetC(x_849, "id", ref _ic851[258]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc833[84], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc833[83], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
