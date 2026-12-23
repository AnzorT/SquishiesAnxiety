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
_ic = NewIC(263);
_mc = NewMC(86);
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
new string[] { "climbed", "coins", "dead", "fly", "mk", "speed", "range", "o", "b", "cam" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc832 = _mc;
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
InvokeC(YG_16, "add", ref _mc832[81], NewObj(11).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it goes in; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc599 = _mc;
IC[] _ic581 = _ic;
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
V dead_175 = default;
V touched_176 = default;
V t_177 = default;
V cheerT_178 = default;
V launched_179 = default;
V acc_180 = default;
V b_181 = default;
V mk_182 = default;
V settled_183 = default;
V fly2_184 = default;
V live_185 = default;
V phase_186 = default;
V wind_187 = default;
V kst_188 = default;
V kt_189 = default;
V dribU_190 = default;
V @base_191 = default;
V g0_192 = default;
V WIND_193 = default;
double FOOT_194 = 0;
double KY_195 = 0;
V RU_196 = default;
V rigAt_197 = default;
V netD_198 = default;
V HI_199 = default;
V GT_200 = default;
double SQ_201 = 0;
V drawHoop_202 = default;
V mkHoop_203 = default;
V dropHoop_204 = default;
V addHoops_205 = default;
V next_206 = default;
V range_207 = default;
V speed_208 = default;
V newMarker_209 = default;
V pill_210 = default;
V pillXY_211 = default;
V down_212 = default;
V throwTo_213 = default;
V dribble_214 = default;
V step_215 = default;
V land_216 = default;
V spawnCoins_217 = default;
V die_218 = default;
V view_219 = default;
V reset_220 = default;
V api_221 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_198 = Fn((V _self222, int _argc223, V o_229, V _a226, V _a227, V _a228, V[] _rest224) => {
IC[] _ic235 = _ic;
double R_230 = 0;
V sw_231 = default;
double d_232 = 0;
double bw_233 = 0;
JsStrBuf p_234 = null;
if (_self222.IsNullish) _self222 = GlobalV;
R_230 = RR_27;
sw_231 = GetC(o_229, "sway", ref _ic235[12]);
d_232 = ((R_230 * 1.15) * (1D + (ToNum(sw_231) * 0.25)));
bw_233 = ((R_230 * 0.58) * (1D - (ToNum(sw_231) * 0.15)));
p_234 = JsStrBuf.Local("");
{
double i_236 = 0;
i_236 = 0D;
while (true) {
if (!((i_236 <= 6D))) break;
double u_238 = 0;
u_238 = (i_236 / 6D);
p_234.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_230) + ((2D * R_230) * u_238)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_233) + ((2D * bw_233) * u_238)) + ((ToNum(sw_231) * R_230) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_232))));
i_236++;
}
}
{
double j_239 = 0;
j_239 = 1D;
while (true) {
if (!((j_239 <= 2D))) break;
double f_241 = 0;
V w_242 = default;
f_241 = (j_239 / 3D);
w_242 = Call(lerp_19, V.Undef, ((V)(R_230)), ((V)(bw_233)), ((V)(f_241)));
p_234.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_242)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_232 * f_241))))).S("L").V(Call(r2_21, V.Undef, w_242)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_232 * f_241)))));
j_239++;
}
}
return ((V)(p_234.Str));
return default;
}, 1, "netD", false);
drawHoop_202 = Fn((V _self243, int _argc244, V o_250, V _a247, V _a248, V _a249, V[] _rest245) => {
IC[] _ic256 = _ic;
V g_251 = default;
V ry_252 = default;
V rb_253 = default;
V rf_254 = default;
V f_255 = default;
if (_self243.IsNullish) _self243 = GlobalV;
g_251 = SetC(o_250, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_152), ref _ic256[13]);
ry_252 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
rb_253 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_252).S(" 0 0 1 ").N(RR_27).S(" 0").End()));
rf_254 = ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_252).S(" 0 0 0 ").N(RR_27).S(" 0").End()));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-61D))), ((V)((-66D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), HI_199, ((V)(0.2))), g_251);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("#fffdf5")), HI_199, ((V)(5D))), g_251);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-65D))), ((V)((-70D))), ((V)(130D)), ((V)(76D)), ((V)(5D)), ((V)("none")), GT_200, ((V)(2.6))), g_251);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], ((V)((-20D))), ((V)((-42D))), ((V)(40D)), ((V)(29D)), ((V)("none")), GT_200, ((V)(2.2))), g_251);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], ((V)((-5D))), ((V)((-13D))), ((V)(10D)), ((V)(13D)), GT_200, HI_199, ((V)(1.2))), g_251);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], rb_253, ((V)("none")), HI_199, ((V)(7.2)), ((V)("round"))), g_251);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[8], _ln[8], rb_253, ((V)("none")), ((V)("#c98f14")), ((V)(4.8)), ((V)("round"))), g_251);
f_255 = SetC(o_250, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_156), ref _ic256[14]);
SetC(o_250, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[9], _ln[9], Call(netD_198, V.Undef, o_250), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_255), ref _ic256[15]);
SetC(o_250, "netSw", ((V)(0D)), ref _ic256[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], rf_254, ((V)("none")), HI_199, ((V)(7.8)), ((V)("round"))), f_255);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], rf_254, ((V)("none")), ((V)("#ffcf33")), ((V)(5.4)), ((V)("round"))), f_255);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], rf_254, ((V)("none")), ((V)("#fff3b0")), ((V)(1.6)), ((V)("round")), ((V)("translate(0 -1.2)"))), f_255);
return default;
}, 1, "drawHoop", false);
addHoops_205 = Fn((V _self257, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
MC[] _mc273 = _mc;
IC[] _ic279 = _ic;
if (_self257.IsNullish) _self257 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_169, "filter", ref _mc273[2], Fn((V _arrowThis271, int _argc264, V h_270, V _a267, V _a268, V _a269, V[] _rest265) => {
IC[] _ic272 = _ic;
return (Lt(GetC(h_270, "y", ref _ic272[17]), GetC(cur_171, "y", ref _ic272[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_274 = default;
double n_275 = 0;
double c_276 = 0;
V x_277 = default;
double vx_278 = 0;
p_274 = GetIdx(hoops_169, (ToNum(GetLen(hoops_169)) - 1D));
n_275 = PostInc(ref made_170, 1D);
c_276 = (LW_136 / 2D);
x_277 = Call(cl_18, V.Undef, (LtN(GetC(p_274, "x", ref _ic279[19]), c_276) ? Add(((V)(c_276)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_276 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_278 = ((n_275 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic279[20]), "random", ref _mc273[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_275 - SLIDE_33)))))))) : 0D);
PushC(hoops_169, ref _mc273[4], Call(mkHoop_203, V.Undef, x_277, ((V)((ToNum(GetC(p_274, "y", ref _ic279[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_278))));
}
return default;
}, 0, "addHoops", false);
newMarker_209 = Fn((V _self280, int _argc281, V _a283, V _a284, V _a285, V _a286, V[] _rest282) => {
IC[] _ic292 = _ic;
V lo_287 = default;
V hi_288 = default;
V o_289 = default;
V right_290 = default;
if (_self280.IsNullish) _self280 = GlobalV;
{ Tup _t291 = CallT(range_207, V.Undef).Listed();
lo_287 = _t291.Get(0);
hi_288 = _t291.Get(1);
}
o_289 = Call(next_206, V.Undef);
right_290 = ((!(Truthy(o_289)) || GeN(GetC(o_289, "x", ref _ic292[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_182 = Lit(ref _sh[13], _ln[13], (Truthy(right_290) ? hi_288 : lo_287), ((V)((Truthy(right_290) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_210 = Fn((V _self293, int _argc294, V _a296, V _a297, V _a298, V _a299, V[] _rest295) => {
MC[] _mc300 = _mc;
if (_self293.IsNullish) _self293 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc300[5], ((V)(ToStrS(climbed_174))), ((V)("hoop")));
return default;
}, 0, "pill", false);
pillXY_211 = FnTup((V _self301, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc313 = _mc;
IC[] _ic312 = _ic;
if (_self301.IsNullish) _self301 = GlobalV;
try {
V st_308 = default;
V p_309 = default;
V r_310 = default;
V R_311 = default;
st_308 = GetC(fg_132, "parentNode", ref _ic312[23]);
p_309 = InvokeC(st_308, "querySelector", ref _mc313[6], ((V)(".yg-score")));
r_310 = (p_309 is var _t314 && !Truthy(_t314) ? _t314 : InvokeC(p_309, "getBoundingClientRect", ref _mc313[7]));
R_311 = InvokeC(st_308, "getBoundingClientRect", ref _mc313[8]);
if (Truthy(((r_310 is var _t315 && !Truthy(_t315) ? _t315 : (GtN(GetC(r_310, "width", ref _ic312[24]), 0D) ? V.True : V.False)) is var _t316 && !Truthy(_t316) ? _t316 : (GtN(GetC(R_311, "width", ref _ic312[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_310, "left", ref _ic312[26]), ((V)((ToNum(GetC(r_310, "width", ref _ic312[27])) / 2D))))) - ToNum(GetC(R_311, "left", ref _ic312[28]))) / ToNum(GetC(R_311, "width", ref _ic312[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_310, "top", ref _ic312[30]), ((V)((ToNum(GetC(r_310, "height", ref _ic312[31])) / 2D))))) - ToNum(GetC(R_311, "top", ref _ic312[32]))) / ToNum(GetC(R_311, "height", ref _ic312[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex317) {
V e_318 = default;
e_318 = Caught(_ex317);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_212 = Fn((V _self319, int _argc320, V _a322, V _a323, V _a324, V _a325, V[] _rest321) => {
MC[] _mc331 = _mc;
IC[] _ic327 = _ic;
V o_326 = default;
if (_self319.IsNullish) _self319 = GlobalV;
o_326 = Call(next_206, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic327[34]))) ? V.True : V.False) is var _t328 && Truthy(_t328) ? _t328 : fly_173) is var _t329 && Truthy(_t329) ? _t329 : dead_175) is var _t330 && Truthy(_t330) ? _t330 : (!(Truthy(o_326)) ? V.True : V.False)))) {
return default;
}
if (SEqS(phase_186, "windup")) {
return default;
}
if (SEqS(phase_186, "dribble")) {
phase_186 = ((V)("windup"));
kst_188 = ((V)("windup"));
kt_189 = ((V)(0D));
wind_187 = Lit(ref _sh[14], _ln[14], GetC(b_181, "x", ref _ic327[35]), GetC(b_181, "y", ref _ic327[36]), ((V)(0D)));
Object_assign(mk_182, Lit(ref _sh[15], _ln[15], (true ? V.True : V.False), GetC(o_326, "y", ref _ic327[37]), ((V)(0D))));
InvokeC(ctx_130, "hint", ref _mc331[9], ((V)("")));
InvokeC(SFX_22, "tap", ref _mc331[10]);
return default;
}
Call(throwTo_213, V.Undef, o_326);
InvokeC(SFX_22, "tap", ref _mc331[11]);
return default;
}, 0, "down", false);
throwTo_213 = Fn((V _self332, int _argc333, V o_339, V _a336, V _a337, V _a338, V[] _rest334) => {
MC[] _mc346 = _mc;
IC[] _ic345 = _ic;
V tx_340 = default;
V ty_341 = default;
double top_342 = 0;
double vy_343 = 0;
double T_344 = 0;
if (_self332.IsNullish) _self332 = GlobalV;
tx_340 = GetC(mk_182, "x", ref _ic345[38]);
ty_341 = GetC(o_339, "y", ref _ic345[39]);
top_342 = (Min(ToNum(GetC(b_181, "y", ref _ic345[40])), ToNum(ty_341)) - APEX_30);
vy_343 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_181, "y", ref _ic345[41])) - top_342))));
T_344 = (((-vy_343) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_341) - top_342)) / G_28)));
Object_assign(b_181, Lit(ref _sh[17], _ln[17], ((V)((((ToNum(tx_340) - ToNum(GetC(b_181, "x", ref _ic345[42]))) / T_344) * (1D + EASE_32)))), ((V)(vy_343)), Lit(ref _sh[16], _ln[16], GetC(b_181, "x", ref _ic345[43]), ((V)((ToNum(tx_340) - ToNum(GetC(b_181, "x", ref _ic345[44]))))), ((V)(T_344)), ((V)(0D)))));
Object_assign(mk_182, Lit(ref _sh[18], _ln[18], (true ? V.True : V.False), ty_341, ((V)(0D))));
fly_173 = (true ? V.True : V.False);
touched_176 = (false ? V.True : V.False);
if (!(Truthy(launched_179))) {
InvokeC(ctx_130, "hint", ref _mc346[12], ((V)("")));
}
launched_179 = (true ? V.True : V.False);
acc_180 = ((V)(0D));
return default;
}, 1, "throwTo", false);
dribble_214 = Fn((V _self347, int _argc348, V dt_354, V _a351, V _a352, V _a353, V[] _rest349) => {
MC[] _mc366 = _mc;
IC[] _ic367 = _ic;
V w_355 = default;
V T1_356 = default;
V T2_357 = default;
V T3_358 = default;
Tup chest_359 = default;
Tup up_360 = default;
if (_self347.IsNullish) _self347 = GlobalV;
if (SEqS(phase_186, "dribble")) {
V top_361 = default;
double bot_362 = 0;
double u_363 = 0;
double d_364 = 0;
top_361 = Add(CallT(rigAt_197, V.Undef, ((V)(0D)), ((V)(60D))).Get(1), ((V)((RB_26 * 0.7))));
bot_362 = (KY_195 - RB_26);
u_363 = ((ToNum(t_177) % 0.5) / 0.5);
d_364 = System.Math.Abs(((2D * u_363) - 1D));
if (Truthy((((LtN(dribU_190, 0.5) && (u_363 >= 0.5)) ? V.True : V.False) is var _t365 && !Truthy(_t365) ? _t365 : live_185))) {
InvokeC(SFX_22, "thud", ref _mc366[13]);
}
dribU_190 = ((V)(u_363));
SetC(b_181, "y", ((V)((bot_362 - (((bot_362 - ToNum(top_361)) * d_364) * (2D - d_364))))), ref _ic367[45]);
SetC(b_181, "x", CallT(rigAt_197, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic367[46]);
OpSetC(b_181, "rot", 0, ((V)((ToNum(dt_354) * 2D))), ref _ic367[47]);
return default;
}
w_355 = wind_187;
{ V _t368 = WIND_193;
{ V _t369 = ListOf(_t368);
{ V _t370 = GetIdx(_t369, 0D);
T1_356 = _t370; }
{ V _t371 = GetIdx(_t369, 1D);
T2_357 = _t371; }
{ V _t372 = GetIdx(_t369, 2D);
T3_358 = _t372; }
} }
chest_359 = CallT(rigAt_197, V.Undef, ((V)(50D)), ((V)(70D)));
up_360 = CallT(rigAt_197, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_355, "t", 0, dt_354, ref _ic367[48]);
if (Lt(GetC(w_355, "t", ref _ic367[49]), T1_356)) {
V p_373 = default;
p_373 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_355, "t", ref _ic367[50])) / ToNum(T1_356)))));
SetC(b_181, "x", Call(lerp_19, V.Undef, GetC(w_355, "x", ref _ic367[51]), chest_359.Get(0), p_373), ref _ic367[52]);
SetC(b_181, "y", Call(lerp_19, V.Undef, GetC(w_355, "y", ref _ic367[53]), chest_359.Get(1), p_373), ref _ic367[54]);
} else {
if (Lt(GetC(w_355, "t", ref _ic367[55]), T2_357)) {
SetC(b_181, "x", chest_359.Get(0), ref _ic367[56]);
SetC(b_181, "y", Add(chest_359.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_355, "t", ref _ic367[57])) - ToNum(T1_356)) / (ToNum(T2_357) - ToNum(T1_356))))))))))), ref _ic367[58]);
} else {
double p_374 = 0;
p_374 = Pow(Min(1D, ((ToNum(GetC(w_355, "t", ref _ic367[59])) - ToNum(T2_357)) / (ToNum(T3_358) - ToNum(T2_357)))), 1.6);
SetC(b_181, "x", ((V)((ToNum(chest_359.Get(0)) - (10D * p_374)))), ref _ic367[60]);
SetC(b_181, "y", Call(lerp_19, V.Undef, Add(chest_359.Get(1), ((V)(2D))), up_360.Get(1), ((V)(p_374))), ref _ic367[61]);
}
}
OpSetC(b_181, "rot", 0, ((V)((ToNum(dt_354) * 1.5))), ref _ic367[62]);
if (Ge(GetC(w_355, "t", ref _ic367[63]), T3_358)) {
phase_186 = ((V)("play"));
kst_188 = ((V)("throw"));
kt_189 = ((V)(0D));
Call(throwTo_213, V.Undef, @base_191);
InvokeC(SFX_22, "whoosh", ref _mc366[14]);
}
return default;
}, 1, "dribble", false);
step_215 = Fn((V _self375, int _argc376, V h_382, V _a379, V _a380, V _a381, V[] _rest377) => {
MC[] _mc389 = _mc;
IC[] _ic386 = _ic;
double r_383 = 0;
V py_384 = default;
V k_385 = default;
if (_self375.IsNullish) _self375 = GlobalV;
r_383 = RB_26;
py_384 = GetC(b_181, "y", ref _ic386[64]);
k_385 = GetC(b_181, "k", ref _ic386[65]);
OpSetC(b_181, "vy", 0, ((V)((G_28 * ToNum(h_382)))), ref _ic386[66]);
OpSetC(b_181, "y", 0, ((V)((ToNum(GetC(b_181, "vy", ref _ic386[67])) * ToNum(h_382)))), ref _ic386[68]);
if (Truthy((k_385 is var _t387 && !Truthy(_t387) ? _t387 : (Lt(OpSetC(k_385, "t", 0, h_382, ref _ic386[69]), GetC(k_385, "T", ref _ic386[70])) ? V.True : V.False)))) {
double u_388 = 0;
u_388 = (ToNum(GetC(k_385, "t", ref _ic386[71])) / ToNum(GetC(k_385, "T", ref _ic386[72])));
SetC(b_181, "x", Add(GetC(k_385, "x0", ref _ic386[73]), ((V)((ToNum(GetC(k_385, "D", ref _ic386[74])) * (((1D - EASE_32) * u_388) + (EASE_32 * (1D - ((1D - u_388) * (1D - u_388))))))))), ref _ic386[75]);
SetC(b_181, "vx", ((V)(((ToNum(GetC(k_385, "D", ref _ic386[76])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_388)))) / ToNum(GetC(k_385, "T", ref _ic386[77]))))), ref _ic386[78]);
} else {
SetC(b_181, "k", V.Null, ref _ic386[79]);
OpSetC(b_181, "x", 0, ((V)((ToNum(GetC(b_181, "vx", ref _ic386[80])) * ToNum(h_382)))), ref _ic386[81]);
}
OpSetC(b_181, "rot", 0, ((V)(((ToNum(GetC(b_181, "vx", ref _ic386[82])) * ToNum(h_382)) / r_383))), ref _ic386[83]);
if (LtN(GetC(b_181, "x", ref _ic386[84]), r_383)) {
SetC(b_181, "k", V.Null, ref _ic386[85]);
SetC(b_181, "x", ((V)(r_383)), ref _ic386[86]);
SetC(b_181, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_181, "vx", ref _ic386[87]))) * 0.75))), ref _ic386[88]);
touched_176 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc389[15]);
}
if (GtN(GetC(b_181, "x", ref _ic386[89]), (LW_136 - r_383))) {
SetC(b_181, "k", V.Null, ref _ic386[90]);
SetC(b_181, "x", ((V)((LW_136 - r_383))), ref _ic386[91]);
SetC(b_181, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_181, "vx", ref _ic386[92])))) * 0.75))), ref _ic386[93]);
touched_176 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc389[16]);
}
{
foreach (V _k390 in new JsIter(hoops_169)) {
V o_391 = default;
o_391 = _k390;
if ((System.Math.Abs((ToNum(GetC(o_391, "y", ref _ic386[94])) - ToNum(GetC(b_181, "y", ref _ic386[95])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_181, "k", ref _ic386[96]) is var _t392 && !Truthy(_t392) ? _t392 : (LtN(GetC(b_181, "vy", ref _ic386[97]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k393 in new JsIter(Arr(((V)((ToNum(GetC(o_391, "x", ref _ic386[98])) - RR_27))), Add(GetC(o_391, "x", ref _ic386[99]), ((V)(RR_27)))))) {
V ex_394 = default;
ex_394 = _k393;
double nx_395 = 0;
double ny_396 = 0;
double d_397 = 0;
double m_398 = 0;
nx_395 = (ToNum(GetC(b_181, "x", ref _ic386[100])) - ToNum(ex_394));
ny_396 = (ToNum(GetC(b_181, "y", ref _ic386[101])) - ToNum(GetC(o_391, "y", ref _ic386[102])));
d_397 = Hypot(nx_395, ny_396);
m_398 = (r_383 + 3D);
if (((d_397 < m_398) && (d_397 > 0.000001))) {
double vn_399 = 0;
nx_395 = (nx_395 / d_397);
ny_396 = (ny_396 / d_397);
SetC(b_181, "k", V.Null, ref _ic386[103]);
OpSetC(b_181, "x", 0, ((V)((nx_395 * (m_398 - d_397)))), ref _ic386[104]);
OpSetC(b_181, "y", 0, ((V)((ny_396 * (m_398 - d_397)))), ref _ic386[105]);
vn_399 = ((ToNum(GetC(b_181, "vx", ref _ic386[106])) * nx_395) + (ToNum(GetC(b_181, "vy", ref _ic386[107])) * ny_396));
if ((vn_399 < 0D)) {
OpSetC(b_181, "vx", 1, ((V)(((1.55 * vn_399) * nx_395))), ref _ic386[108]);
OpSetC(b_181, "vy", 1, ((V)(((1.55 * vn_399) * ny_396))), ref _ic386[109]);
touched_176 = (true ? V.True : V.False);
if (((-vn_399) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc389[17]);
}
}
}
}
}
if ((((Lt(py_384, GetC(o_391, "y", ref _ic386[110])) && Ge(GetC(b_181, "y", ref _ic386[111]), GetC(o_391, "y", ref _ic386[112]))) && GtN(GetC(b_181, "vy", ref _ic386[113]), 0D)) && (System.Math.Abs((ToNum(GetC(b_181, "x", ref _ic386[114])) - ToNum(GetC(o_391, "x", ref _ic386[115])))) < (RR_27 - 3D)))) {
Call(land_216, V.Undef, o_391);
return default;
}
}
}
if (((SEq(cur_171, g0_192) && GtN(GetC(b_181, "vy", ref _ic386[116]), 0D)) && GeN(GetC(b_181, "y", ref _ic386[117]), (KY_195 - RB_26)))) {
SetC(b_181, "y", SetC(b_181, "floor", ((V)((KY_195 - RB_26))), ref _ic386[118]), ref _ic386[119]);
SetC(b_181, "vy", ((V)(((-ToNum(GetC(b_181, "vy", ref _ic386[120]))) * 0.4))), ref _ic386[121]);
OpSetC(b_181, "vx", 2, ((V)(0.6)), ref _ic386[122]);
Call(die_218, V.Undef);
return default;
}
if (GtN(GetC(b_181, "y", ref _ic386[123]), ((cam_139 + VH_137) + 60D))) {
Call(die_218, V.Undef);
}
return default;
}, 1, "step", false);
land_216 = Fn((V _self400, int _argc401, V o_407, V _a404, V _a405, V _a406, V[] _rest402) => {
MC[] _mc412 = _mc;
IC[] _ic411 = _ic;
V sx_408 = default;
V sy_409 = default;
V keep_410 = default;
if (_self400.IsNullish) _self400 = GlobalV;
fly_173 = (false ? V.True : V.False);
SetC(o_407, "sway", ((V)(1D)), ref _ic411[124]);
if ((SEq(o_407, cur_171) || Gt(GetC(o_407, "y", ref _ic411[125]), GetC(cur_171, "y", ref _ic411[126])))) {
cur_171 = o_407;
Call(newMarker_209, V.Undef);
return default;
}
sx_408 = Call(X_138, V.Undef, GetC(o_407, "x", ref _ic411[127]));
sy_409 = Call(Yy_140, V.Undef, GetC(o_407, "y", ref _ic411[128]));
coins_172 = Add(coins_172, ((V)(COIN_34)));
PostInc(ref climbed_174, 1D);
if (Truthy(GetC(YG_16, "pay", ref _ic411[129]))) {
InvokeC(GetC(YG_16, "pay", ref _ic411[130]), "hit", ref _mc412[18], ((V)(0D)), sx_408, ((V)((ToNum(sy_409) - 34D))));
}
cur_171 = o_407;
cheerT_178 = t_177;
Invoke(ctx_130, "burst", sx_408, sy_409, ((V)("star")), ((V)(8D)), Lit(ref _sh[19], _ln[19], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
Call(spawnCoins_217, V.Undef, sx_408, sy_409, ((V)(COIN_34)));
InvokeC(SFX_22, "swish", ref _mc412[19]);
Call(GV("setTimeout", ref _ic411[133]), V.Undef, GetC(SFX_22, "score", ref _ic411[132]), ((V)(80D)));
keep_410 = InvokeC(hoops_169, "filter", ref _mc412[20], Fn((V _arrowThis420, int _argc413, V h_419, V _a416, V _a417, V _a418, V[] _rest414) => {
IC[] _ic421 = _ic;
return (Le(GetC(h_419, "y", ref _ic421[134]), Add(GetC(o_407, "y", ref _ic421[135]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_169, "filter", ref _mc412[22], Fn((V _arrowThis429, int _argc422, V h_428, V _a425, V _a426, V _a427, V[] _rest423) => {
MC[] _mc430 = _mc;
return (!(Truthy(InvokeC(keep_410, "includes", ref _mc430[21], h_428))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc412[23], dropHoop_204);
hoops_169 = keep_410;
Call(addHoops_205, V.Undef);
Call(newMarker_209, V.Undef);
Call(pill_210, V.Undef);
if (SEqN(climbed_174, 10D)) {
Call(GV("setTimeout", ref _ic411[136]), V.Undef, Fn((V _arrowThis444, int _argc438, V _a440, V _a441, V _a442, V _a443, V[] _rest439) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_217 = Fn((V _self445, int _argc446, V sx_452, V sy_453, V n_454, V _a451, V[] _rest447) => {
MC[] _mc461 = _mc;
V tx_455 = default;
V ty_456 = default;
if (_self445.IsNullish) _self445 = GlobalV;
{ Tup _t457 = CallT(pillXY_211, V.Undef).Listed();
tx_455 = _t457.Get(0);
ty_456 = _t457.Get(1);
}
{
double i_458 = 0;
i_458 = 0D;
while (true) {
if (!(Lt(((V)(i_458)), n_454))) break;
V g_460 = default;
g_460 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[20], _ln[20], ((V)("hidden"))), coinsL_158);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[21], _ln[21], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_460);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[22], _ln[22], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_460);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[23], _ln[23], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_460);
PushC(fly2_184, ref _mc461[24], Lit(ref _sh[24], _ln[24], g_460, Add(sx_452, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_453, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_455, ty_456, ((V)(((-i_458) * 0.1))), ((V)(0.6))));
i_458++;
}
}
return default;
}, 3, "spawnCoins", false);
die_218 = Fn((V _self462, int _argc463, V _a465, V _a466, V _a467, V _a468, V[] _rest464) => {
MC[] _mc469 = _mc;
if (_self462.IsNullish) _self462 = GlobalV;
if (Truthy(dead_175)) {
return default;
}
dead_175 = (true ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc469[25]);
settled_183 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc469[26], coins_172);
InvokeC(ctx_130, "hint", ref _mc469[27], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc469[28], Lit(ref _sh[25], _ln[25], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_174).S((SEqN(climbed_174, 1D) ? " hoop" : " hoops")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_219 = Fn((V _self470, int _argc471, V dt_477, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc485 = _mc;
IC[] _ic489 = _ic;
V gy_478 = default;
V seen_479 = default;
V o_480 = default;
V inside_481 = default;
V slot_482 = default;
V bx_483 = default;
V by_484 = default;
if (_self470.IsNullish) _self470 = GlobalV;
InvokeC(YG_16, "set", ref _mc485[29], clouds_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_142) + CT_142) % CT_142) - CT_142))))).S(")").End())));
gy_478 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_479 = (Lt(gy_478, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc485[30], yard_150, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_478)).S(")").End())));
InvokeC(YG_16, "set", ref _mc485[31], tower_149, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, (Lt(gy_478, Add(H_134, FH_147)) ? gy_478 : ((V)((ToNum(gy_478) - (System.Math.Floor(((ToNum(gy_478) - ToNum(H_134)) / ToNum(FH_147))) * ToNum(FH_147)))))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc485[32], yard_150, ((V)("visibility")), ((V)((Lt(gy_478, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k486 in new JsIter(hoops_169)) {
V o_487 = default;
o_487 = _k486;
V tr_488 = default;
tr_488 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_487, "x", ref _ic489[137])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_487, "y", ref _ic489[138])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc485[33], GetC(o_487, "gB", ref _ic489[139]), ((V)("transform")), tr_488);
InvokeC(YG_16, "set", ref _mc485[34], GetC(o_487, "gF", ref _ic489[140]), ((V)("transform")), tr_488);
if (!SEq(GetC(o_487, "sway", ref _ic489[141]), GetC(o_487, "netSw", ref _ic489[142]))) {
SetC(o_487, "netSw", GetC(o_487, "sway", ref _ic489[143]), ref _ic489[144]);
InvokeC(GetC(o_487, "net", ref _ic489[145]), "setAttribute", ref _mc485[35], ((V)("d")), Call(netD_198, V.Undef, o_487));
}
}
}
o_480 = Call(next_206, V.Undef);
if (Truthy(((o_480 is var _t490 && !Truthy(_t490) ? _t490 : (!(Truthy(dead_175)) ? V.True : V.False)) is var _t493 && !Truthy(_t493) ? _t493 : (((!(Truthy(GetC(mk_182, "stop", ref _ic489[146]))) ? V.True : V.False) is var _t491 && Truthy(_t491) ? _t491 : fly_173) is var _t492 && Truthy(_t492) ? _t492 : (SEqS(phase_186, "windup") ? V.True : V.False))))) {
double r_494 = 0;
double pop_495 = 0;
r_494 = ((RB_26 * 1.3) * s_135);
pop_495 = (Truthy(GetC(mk_182, "stop", ref _ic489[148])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_182, "t", ref _ic489[147])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc485[36], tgt_153, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc485[37], tgt_153, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_182, "x", ref _ic489[149])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, Add((Truthy(GetC(mk_182, "stop", ref _ic489[152])) ? GetC(mk_182, "y", ref _ic489[150]) : GetC(o_480, "y", ref _ic489[151])), ((V)(SQ_201)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_494 * pop_495))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc485[38], tRed_160, ((V)("visibility")), ((V)((Truthy(GetC(mk_182, "stop", ref _ic489[153])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc485[39], tGold_161, ((V)("visibility")), ((V)((Truthy(GetC(mk_182, "stop", ref _ic489[154])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc485[40], tgt_153, ((V)("visibility")), ((V)("hidden")));
}
inside_481 = InvokeC(hoops_169, "some", ref _mc485[41], Fn((V _arrowThis503, int _argc496, V q_502, V _a499, V _a500, V _a501, V[] _rest497) => {
IC[] _ic504 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_181, "x", ref _ic504[155])) - ToNum(GetC(q_502, "x", ref _ic504[156])))) < RR_27) && GtN(GetC(b_181, "y", ref _ic504[157]), (ToNum(GetC(q_502, "y", ref _ic504[158])) - RB_26))) && Lt(GetC(b_181, "y", ref _ic504[159]), Add(GetC(q_502, "y", ref _ic504[160]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_482 = (Truthy(inside_481) ? slotA_155 : slotB_157);
if (!SEq(ballIn_165, slot_482)) {
ballIn_165 = slot_482;
InvokeC(slot_482, "appendChild", ref _mc485[42], ballB_162);
InvokeC(slot_482, "appendChild", ref _mc485[43], ballS_163);
}
bx_483 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_181, "x", ref _ic489[161])));
by_484 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_181, "y", ref _ic489[162])));
InvokeC(YG_16, "set", ref _mc485[44], ballB_162, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_483).S(" ").V(by_484).S(")").End())));
InvokeC(YG_16, "set", ref _mc485[45], ballS_163, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_483).S(" ").V(by_484).S(") rotate(").N(Round(((ToNum(GetC(b_181, "rot", ref _ic489[163])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_166, "hide", ref _mc485[46], (!(Truthy(seen_479)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc485[47], shK_154, ((V)("visibility")), ((V)((Truthy(seen_479) ? "visible" : "hidden"))));
if (Truthy(seen_479)) {
V kx_505 = default;
V cheer_506 = default;
double hop_507 = 0;
double ky_508 = 0;
double dx_509 = 0;
double dy_510 = 0;
double el_511 = 0;
V E_512 = default;
V yw_513 = default;
kx_505 = Call(X_138, V.Undef, ((V)(KXc_167)));
cheer_506 = ((((ToNum(t_177) - ToNum(cheerT_178)) < 1D) || !(Truthy(launched_179))) ? V.True : V.False);
hop_507 = (Truthy((cheer_506 is var _t514 && !Truthy(_t514) ? _t514 : launched_179)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_177) * 8D))) * 6D) : 0D);
ky_508 = (ToNum(Add(gy_478, ((V)((40D * s_135))))) - hop_507);
InvokeC(me_166, "set", ref _mc485[48], kx_505, ((V)(ky_508)), ((V)(KSZ_168)));
InvokeC(YG_16, "set", ref _mc485[49], shK_154, ((V)("cx")), Call(r2_21, V.Undef, kx_505));
InvokeC(YG_16, "set", ref _mc485[50], shK_154, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_478, ((V)((40D * s_135)))), ((V)(2D)))));
dx_509 = (ToNum(Call(X_138, V.Undef, GetC(b_181, "x", ref _ic489[164]))) - ToNum(kx_505));
dy_510 = ((ky_508 - (KSZ_168 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_181, "y", ref _ic489[165]))));
el_511 = FdLibm.Atan2(dy_510, Max(30D, System.Math.Abs(dx_509)));
E_512 = Lit(ref _sh[26], _ln[26], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_511 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_511 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_509 / 120D))), ((V)((-1D))), ((V)(1D))));
yw_513 = (Truthy(dead_175) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_509 / 6D))), ((V)((-35D))), ((V)(35D))));
if (SEqS(kst_188, "dribble")) {
double u_515 = 0;
double d_516 = 0;
u_515 = ((ToNum(t_177) % 0.5) / 0.5);
d_516 = System.Math.Abs(((2D * u_515) - 1D));
Object_assign(E_512, Lit(ref _sh[27], _ln[27], Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_516 * d_516)))), ((V)(32D)), ((V)((0.03 * FdLibm.Sin(((ToNum(t_177) * System.Math.PI) * 4D))))), ((V)((-0.3))), ((V)(0.5)), ((V)(0.4))));
yw_513 = ((V)(16D));
} else {
if (SEqS(kst_188, "windup")) {
V T1_517 = default;
V T2_518 = default;
V T3_519 = default;
V wt_520 = default;
{ V _t521 = WIND_193;
{ V _t522 = ListOf(_t521);
{ V _t523 = GetIdx(_t522, 0D);
T1_517 = _t523; }
{ V _t524 = GetIdx(_t522, 1D);
T2_518 = _t524; }
{ V _t525 = GetIdx(_t522, 2D);
T3_519 = _t525; }
} }
wt_520 = (Truthy(wind_187) ? GetC(wind_187, "t", ref _ic489[166]) : ((V)(0D)));
yw_513 = ((V)((-6D)));
if (Lt(wt_520, T1_517)) {
V a_526 = default;
a_526 = Call(SM_20, V.Undef, ((V)((ToNum(wt_520) / ToNum(T1_517)))));
Object_assign(E_512, Lit(ref _sh[28], _ln[28], Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_526), Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_526), ((V)((0.08 * ToNum(a_526))))));
} else {
if (Lt(wt_520, T2_518)) {
Object_assign(E_512, Lit(ref _sh[29], _ln[29], ((V)(112D)), ((V)(112D)), ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_520) - ToNum(T1_517)) / (ToNum(T2_518) - ToNum(T1_517))))))))))), ((V)((-0.2))), ((V)(0.4))));
} else {
double c_527 = 0;
c_527 = Min(1D, ((ToNum(wt_520) - ToNum(T2_518)) / (ToNum(T3_519) - ToNum(T2_518))));
Object_assign(E_512, Lit(ref _sh[30], _ln[30], Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_527))), Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_527))), Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_527))), ((V)((4D * c_527))), Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_527))), Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_527)))));
}
}
} else {
if (SEqS(kst_188, "throw")) {
V a_528 = default;
V d_529 = default;
a_528 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(kt_189) / 0.12)))));
d_529 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(kt_189) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
Object_assign(E_512, Lit(ref _sh[31], _ln[31], Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_528), ((V)(40D)), d_529), Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_528), ((V)(40D)), d_529), ((V)((((-0.12) * (1D - (ToNum(a_528) * 0.6))) * (1D - ToNum(d_529)))))));
yw_513 = ((V)((-6D)));
} else {
if (Truthy(dead_175)) {
Object_assign(E_512, Lit(ref _sh[32], _ln[32], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_506 is var _t530 && !Truthy(_t530) ? _t530 : launched_179))) {
double wv_531 = 0;
wv_531 = (FdLibm.Sin((ToNum(t_177) * 20D)) * 14D);
Object_assign(E_512, Lit(ref _sh[33], _ln[33], ((V)((150D + wv_531))), ((V)((150D - wv_531))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_507))));
} else {
if (!(Truthy(launched_179))) {
Object_assign(E_512, Lit(ref _sh[34], _ln[34], ((V)((60D + (FdLibm.Sin((ToNum(t_177) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_177) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
}
}
}
InvokeC(me_166, "pose", ref _mc485[51], E_512);
InvokeC(me_166, "yaw", ref _mc485[52], yw_513);
}
{
double i_532 = 0;
i_532 = (ToNum(GetLen(fly2_184)) - 1D);
while (true) {
if (!((i_532 >= 0D))) break;
V p_534 = default;
V q_535 = default;
V x_536 = default;
double y_537 = 0;
double k_538 = 0;
double w_539 = 0;
p_534 = GetIdx(fly2_184, i_532);
OpSetC(p_534, "t", 0, dt_477, ref _ic489[167]);
if (LtN(GetC(p_534, "t", ref _ic489[168]), 0D)) {
goto _cont533;
}
if (Ge(GetC(p_534, "t", ref _ic489[169]), GetC(p_534, "d", ref _ic489[170]))) {
InvokeC(GetC(p_534, "g", ref _ic489[171]), "remove", ref _mc485[53]);
InvokeC(fly2_184, "splice", ref _mc485[54], ((V)(i_532)), ((V)(1D)));
if (!(Truthy(settled_183))) {
InvokeC(ctx_130, "add", ref _mc485[55], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc485[56]);
goto _cont533;
}
q_535 = InvokeC(GetC(YG_16, "ease", ref _ic489[174]), "io", ref _mc485[57], ((V)((ToNum(GetC(p_534, "t", ref _ic489[172])) / ToNum(GetC(p_534, "d", ref _ic489[173]))))));
x_536 = Call(lerp_19, V.Undef, GetC(p_534, "sx", ref _ic489[175]), GetC(p_534, "tx", ref _ic489[176]), q_535);
y_537 = (ToNum(Call(lerp_19, V.Undef, GetC(p_534, "sy", ref _ic489[177]), GetC(p_534, "ty", ref _ic489[178]), q_535)) - (FdLibm.Sin((System.Math.PI * ToNum(q_535))) * 50D));
k_538 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_535)))));
w_539 = FdLibm.Cos((ToNum(GetC(p_534, "t", ref _ic489[179])) * 14D));
InvokeC(GetC(p_534, "g", ref _ic489[180]), "setAttribute", ref _mc485[58], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_534, "g", ref _ic489[181]), "setAttribute", ref _mc485[59], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_536)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_537)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_538 * Max(0.15, System.Math.Abs(w_539))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_538)))).S(")").End())));
_cont533: ;
i_532--;
}
}
return default;
}, 1, "view", false);
reset_220 = Fn((V _self540, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc548 = _mc;
IC[] _ic559 = _ic;
V h0_547 = default;
if (_self540.IsNullish) _self540 = GlobalV;
if (Truthy(hoops_169)) {
InvokeC(hoops_169, "forEach", ref _mc548[60], dropHoop_204);
}
InvokeC(fly2_184, "forEach", ref _mc548[62], Fn((V _arrowThis556, int _argc549, V p_555, V _a552, V _a553, V _a554, V[] _rest550) => {
MC[] _mc558 = _mc;
IC[] _ic557 = _ic;
return InvokeC(GetC(p_555, "g", ref _ic557[182]), "remove", ref _mc558[61]);
}, 1, "", true));
fly2_184 = Arr();
h0_547 = Call(mkHoop_203, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_169 = Arr(h0_547);
made_170 = ((V)(1D));
cur_171 = h0_547;
coins_172 = ((V)(0D));
climbed_174 = ((V)(0D));
dead_175 = (false ? V.True : V.False);
fly_173 = (false ? V.True : V.False);
touched_176 = (false ? V.True : V.False);
t_177 = ((V)(0D));
cheerT_178 = ((V)((-9D)));
launched_179 = (false ? V.True : V.False);
acc_180 = ((V)(0D));
settled_183 = (false ? V.True : V.False);
b_181 = Lit(ref _sh[35], _ln[35], GetC(h0_547, "x", ref _ic559[183]), Add(GetC(h0_547, "y", ref _ic559[184]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_205, V.Undef);
cam_139 = (ToNum(GetC(h0_547, "y", ref _ic559[185])) - (VH_137 * AT_25));
@base_191 = h0_547;
g0_192 = Lit(ref _sh[36], _ln[36], ((V)(KXc_167)), ((V)(KY_195)));
cur_171 = g0_192;
phase_186 = ((V)("dribble"));
kst_188 = ((V)("dribble"));
kt_189 = ((V)(0D));
dribU_190 = ((V)(0D));
wind_187 = V.Null;
SetC(b_181, "x", CallT(rigAt_197, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic559[186]);
SetC(b_181, "y", ((V)((KY_195 - RB_26))), ref _ic559[187]);
Call(newMarker_209, V.Undef);
Call(view_219, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t560 = ctx_130;
if (_t560.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t560));
{ V _t561 = Get(_t560, "bg");
bg_131 = _t561; }
{ V _t562 = Get(_t560, "fg");
fg_132 = _t562; }
{ V _t563 = Get(_t560, "W");
W_133 = _t563; }
{ V _t564 = Get(_t560, "H");
H_134 = _t564; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis572, int _argc565, V x_571, V _a568, V _a569, V _a570, V[] _rest566) => {
return ((V)((ToNum(x_571) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis580, int _argc573, V y_579, V _a576, V _a577, V _a578, V[] _rest574) => {
return ((V)(((ToNum(y_579) - cam_139) * s_135)));
}, 1, "", true);
ST_141 = GetC(YG_16, "ST", ref _ic581[188]);
Invoke(ST_141, "sky", bg_131, ((V)((-20D))), Add(H_134, ((V)(20D))), ((V)((ToNum(W_133) * 0.93))), ((V)((ToNum(H_134) * 0.16))), ((V)(1D)));
CT_142 = 720D;
clouds_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k582 in new JsIter(Arr(((V)(0D)), ((V)(CT_142))))) {
V y0_583 = default;
y0_583 = _k582;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc599[64], Fn((V _arrowThis597, int _argc584, V _a586, V _a587, V _a588, V _a589, V[] _rest585) => {
MC[] _mc598 = _mc;
V x_592 = default;
V y_594 = default;
V k_596 = default;
{ V _t590 = ListOf(_a586);
{ V _t591 = GetIdx(_t590, 0D);
x_592 = _t591; }
{ V _t593 = GetIdx(_t590, 1D);
y_594 = _t593; }
{ V _t595 = GetIdx(_t590, 2D);
k_596 = _t595; }
}
return InvokeC(ST_141, "cloud", ref _mc598[63], clouds_143, Call(r2_21, V.Undef, ((V)((ToNum(x_592) * ToNum(W_133))))), Add(y0_583, y_594), k_596);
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
V Rc_600 = default;
double top_601 = 0;
V INK_602 = default;
double pw_603 = 0;
JsStrBuf sd_604 = null;
JsStrBuf band_605 = null;
Rc_600 = Fn((V _arrowThis616, int _argc606, V x_612, V y_613, V w_614, V h_615, V[] _rest607) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, x_612)).S(" ").V(Call(r2_21, V.Undef, y_613)).S("h").V(Call(r2_21, V.Undef, w_614)).S("v").V(Call(r2_21, V.Undef, h_615)).S("h").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_614)))))).S("Z").End()));
}, 4, "", true);
top_601 = ((-NF_148) * ToNum(FH_147));
INK_602 = GetC(ST_141, "INK", ref _ic581[189]);
pw_603 = (16D * s_135);
sd_604 = JsStrBuf.Local("");
band_605 = JsStrBuf.Local("");
{
double i_617 = 0;
i_617 = 0D;
while (true) {
if (!((i_617 < NF_148))) break;
double yb_619 = 0;
double yt_620 = 0;
yb_619 = ((-i_617) * ToNum(FH_147));
yt_620 = (yb_619 - ToNum(FH_147));
{
double yy_621 = 0;
yy_621 = (yt_620 + (10D * s_135));
while (true) {
if (!((yy_621 < (yb_619 - (7D * s_135))))) break;
sd_604.S("M").V(Call(r2_21, V.Undef, ((V)((BX0_145 + pw_603))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_621)))).S("H").V(Call(r2_21, V.Undef, ((V)((BX1_146 - pw_603)))));
yy_621 = (yy_621 + (10D * s_135));
}
}
band_605.V(Call(Rc_600, V.Undef, ((V)((BX0_145 - 5D))), ((V)((yb_619 - (7D * s_135)))), ((V)(((2D * BW_144) + 10D))), ((V)((7D * s_135)))));
i_617++;
}
}
InvokeC(ST_141, "P", ref _mc599[65], tower_149, Call(Rc_600, V.Undef, ((V)(BX0_145)), ((V)(top_601)), ((V)((2D * BW_144))), ((V)(((-top_601) + 4D)))), ((V)("#f2cfae")), Lit(ref _sh[37], _ln[37], INK_602, ((V)(2.4))));
InvokeC(ST_141, "P", ref _mc599[66], tower_149, ((V)(sd_604.Str)), ((V)("none")), Lit(ref _sh[38], _ln[38], ((V)("#e6bb94")), ((V)(1.3))));
InvokeC(ST_141, "P", ref _mc599[67], tower_149, Add(Call(Rc_600, V.Undef, ((V)(BX0_145)), ((V)(top_601)), ((V)(pw_603)), ((V)(((-top_601) + 4D)))), Call(Rc_600, V.Undef, ((V)((BX1_146 - pw_603))), ((V)(top_601)), ((V)(pw_603)), ((V)(((-top_601) + 4D))))), ((V)("#e2ad85")), Lit(ref _sh[39], _ln[39], INK_602, ((V)(1.6))));
InvokeC(ST_141, "P", ref _mc599[68], tower_149, ((V)(band_605.Str)), ((V)("#fff3df")), Lit(ref _sh[40], _ln[40], INK_602, ((V)(1.4))));
}
yard_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
onTower_151 = Fn((V _arrowThis630, int _argc623, V x_629, V _a626, V _a627, V _a628, V[] _rest624) => {
return ((GtN(x_629, (BX0_145 - 40D)) && LtN(x_629, (BX1_146 + 40D))) ? V.True : V.False);
}, 1, "", true);
InvokeC(ST_141, "P", ref _mc599[69], yard_150, ((V)(JsStrBuf.Begin().S("M-10 0V-16Q").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.25))))).S(" -28 ").V(Call(r2_21, V.Undef, ((V)((ToNum(W_133) * 0.5))))).S(" -17T").V(Call(r2_21, V.Undef, Add(W_133, ((V)(10D))))).S(" -16V0Z").End())), ((V)("#cfe7bf")));
Invoke(ST_141, "trees", yard_150, ((V)(40D)), Add(W_133, ((V)(30D))), ((V)((-12D))), ((V)(115D)), ((V)(0.5)), GetC(ST_141, "PALE", ref _ic581[190]), ((V)(11D)), onTower_151);
Invoke(ST_141, "trees", yard_150, ((V)(30D)), Add(W_133, ((V)(40D))), ((V)(2D)), ((V)(150D)), ((V)(1D)), GetC(ST_141, "LIVE", ref _ic581[191]), ((V)(5D)), onTower_151);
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
InvokeC(Arr(Arr(tRed_160, ((V)("#e8332e"))), Arr(tGold_161, ((V)("#ffb800")))), "forEach", ref _mc599[71], Fn((V _arrowThis642, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
MC[] _mc655 = _mc;
V g_639 = default;
V red_641 = default;
{ V _t637 = ListOf(_a633);
{ V _t638 = GetIdx(_t637, 0D);
g_639 = _t638; }
{ V _t640 = GetIdx(_t637, 1D);
red_641 = _t640; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[46], _ln[46], ((V)(1D)), red_641, ((V)("#3d1268")), ((V)(0.14))), g_639);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_641), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_641)), "forEach", ref _mc655[70], Fn((V _arrowThis654, int _argc643, V _a645, V _a646, V _a647, V _a648, V[] _rest644) => {
V q_651 = default;
V c_653 = default;
{ V _t649 = ListOf(_a645);
{ V _t650 = GetIdx(_t649, 0D);
q_651 = _t650; }
{ V _t652 = GetIdx(_t649, 1D);
c_653 = _t652; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[47], _ln[47], q_651, c_653), g_639);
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
me_166 = InvokeC(ctx_130, "creature", ref _mc599[72], GetC(ctx_130, "playerKey", ref _ic581[192]), Lit(ref _sh[51], _ln[51], ((V)(0D))));
KXc_167 = ((LW_136 / 2D) + 150D);
KSZ_168 = 118D;
hoops_169 = V.Undef;
made_170 = V.Undef;
cur_171 = V.Undef;
coins_172 = V.Undef;
fly_173 = V.Undef;
climbed_174 = V.Undef;
dead_175 = V.Undef;
touched_176 = V.Undef;
t_177 = V.Undef;
cheerT_178 = V.Undef;
launched_179 = V.Undef;
acc_180 = V.Undef;
b_181 = V.Undef;
mk_182 = V.Undef;
settled_183 = V.Undef;
fly2_184 = Arr();
live_185 = (false ? V.True : V.False);
phase_186 = V.Undef;
wind_187 = V.Undef;
kst_188 = V.Undef;
kt_189 = V.Undef;
dribU_190 = V.Undef;
@base_191 = V.Undef;
g0_192 = V.Undef;
WIND_193 = Arr(((V)(0.12)), ((V)(0.2)), ((V)(0.41)));
FOOT_194 = 93D;
KY_195 = (GROUND_31 + 40D);
RU_196 = Fn((V _arrowThis662, int _argc656, V _a658, V _a659, V _a660, V _a661, V[] _rest657) => {
return ((V)(((KSZ_168 / 100D) / s_135)));
}, 0, "", true);
rigAt_197 = FnTup((V _arrowThis671, int _argc663, V rx_669, V ry_670, V _a667, V _a668, V[] _rest664) => {
return new Tup(((V)((KXc_167 + ((ToNum(rx_669) - 50D) * ToNum(Call(RU_196, V.Undef)))))), ((V)((KY_195 + ((ToNum(ry_670) - FOOT_194) * ToNum(Call(RU_196, V.Undef)))))));
}, 2, "", true);
HI_199 = ((V)("#4b3b22"));
GT_200 = ((V)("#e0a21c"));
SQ_201 = (-27.5);
mkHoop_203 = Fn((V _arrowThis681, int _argc672, V x_678, V y_679, V vx_680, V _a677, V[] _rest673) => {
V o_682 = default;
o_682 = Lit(ref _sh[52], _ln[52], x_678, y_679, vx_680, ((V)(0D)));
Call(drawHoop_202, V.Undef, o_682);
return o_682;
return default;
}, 3, "", true);
dropHoop_204 = Fn((V _arrowThis690, int _argc683, V o_689, V _a686, V _a687, V _a688, V[] _rest684) => {
MC[] _mc692 = _mc;
IC[] _ic691 = _ic;
InvokeC(GetC(o_689, "gB", ref _ic691[193]), "remove", ref _mc692[73]);
InvokeC(GetC(o_689, "gF", ref _ic691[194]), "remove", ref _mc692[74]);
return default;
}, 1, "", true);
next_206 = Fn((V _arrowThis699, int _argc693, V _a695, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc719 = _mc;
return InvokeC(InvokeC(hoops_169, "filter", ref _mc719[75], Fn((V _arrowThis717, int _argc710, V o_716, V _a713, V _a714, V _a715, V[] _rest711) => {
IC[] _ic718 = _ic;
return (LtN(GetC(o_716, "y", ref _ic718[197]), (ToNum(GetC(cur_171, "y", ref _ic718[198])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc719[76], Fn((V _arrowThis708, int _argc700, V a_706, V o_707, V _a704, V _a705, V[] _rest701) => {
IC[] _ic709 = _ic;
return ((!(Truthy(a_706)) || Gt(GetC(o_707, "y", ref _ic709[195]), GetC(a_706, "y", ref _ic709[196]))) ? o_707 : a_706);
}, 2, "", true), V.Null);
}, 0, "", true);
range_207 = FnTup((V _arrowThis726, int _argc720, V _a722, V _a723, V _a724, V _a725, V[] _rest721) => {
double c_727 = 0;
c_727 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_727 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_727 + 250D)))));
return default;
}, 0, "", true);
speed_208 = Fn((V _arrowThis734, int _argc728, V _a730, V _a731, V _a732, V _a733, V[] _rest729) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_174))))));
}, 0, "", true);
api_221 = NewObj(10).Put("start", Fn((V _self735, int _argc736, V _a738, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc743 = _mc;
IC[] _ic742 = _ic;
if (_self735.IsNullish) _self735 = GlobalV;
live_185 = (true ? V.True : V.False);
Call(reset_220, V.Undef);
if (Truthy(GetC(YG_16, "pay", ref _ic742[199]))) {
InvokeC(GetC(YG_16, "pay", ref _ic742[200]), "start", ref _mc743[77], ctx_130, Arr(Arr(((V)("hoop")), ((V)("hoops")), ((V)(2D)))));
}
Call(pill_210, V.Undef);
InvokeC(ctx_130, "hint", ref _mc743[78], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self744, int _argc745, V dt_751, V _a748, V _a749, V _a750, V[] _rest746) => {
IC[] _ic752 = _ic;
if (_self744.IsNullish) _self744 = GlobalV;
t_177 = Add(t_177, dt_751);
kt_189 = Add(kt_189, dt_751);
if ((SEqS(kst_188, "throw") && GtN(kt_189, 0.45))) {
kst_188 = ((V)("watch"));
}
if ((SEqS(phase_186, "dribble") || SEqS(phase_186, "windup"))) {
Call(dribble_214, V.Undef, dt_751);
}
if (Truthy(live_185)) {
OpSetC(mk_182, "t", 0, dt_751, ref _ic752[201]);
{
foreach (V _k753 in new JsIter(hoops_169)) {
V o_754 = default;
o_754 = _k753;
SetC(o_754, "sway", ((V)(Max(0D, (ToNum(GetC(o_754, "sway", ref _ic752[202])) - (ToNum(dt_751) * 2D))))), ref _ic752[203]);
if (Truthy(GetC(o_754, "vx", ref _ic752[204]))) {
V lo_755 = default;
V hi_756 = default;
OpSetC(o_754, "x", 0, ((V)((ToNum(GetC(o_754, "vx", ref _ic752[205])) * ToNum(dt_751)))), ref _ic752[206]);
{ Tup _t757 = CallT(range_207, V.Undef).Listed();
lo_755 = _t757.Get(0);
hi_756 = _t757.Get(1);
}
if (Lt(GetC(o_754, "x", ref _ic752[207]), lo_755)) {
SetC(o_754, "x", lo_755, ref _ic752[208]);
SetC(o_754, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_754, "vx", ref _ic752[209]))))), ref _ic752[210]);
}
if (Gt(GetC(o_754, "x", ref _ic752[211]), hi_756)) {
SetC(o_754, "x", hi_756, ref _ic752[212]);
SetC(o_754, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_754, "vx", ref _ic752[213])))))), ref _ic752[214]);
}
}
}
}
if ((!(Truthy(GetC(mk_182, "stop", ref _ic752[215]))) && !(Truthy(dead_175)))) {
V lo_758 = default;
V hi_759 = default;
{ Tup _t760 = CallT(range_207, V.Undef).Listed();
lo_758 = _t760.Get(0);
hi_759 = _t760.Get(1);
}
OpSetC(mk_182, "x", 0, ((V)(((ToNum(GetC(mk_182, "dir", ref _ic752[216])) * ToNum(Call(speed_208, V.Undef))) * ToNum(dt_751)))), ref _ic752[217]);
if (Lt(GetC(mk_182, "x", ref _ic752[218]), lo_758)) {
SetC(mk_182, "x", lo_758, ref _ic752[219]);
SetC(mk_182, "dir", ((V)(1D)), ref _ic752[220]);
}
if (Gt(GetC(mk_182, "x", ref _ic752[221]), hi_759)) {
SetC(mk_182, "x", hi_759, ref _ic752[222]);
SetC(mk_182, "dir", ((V)((-1D))), ref _ic752[223]);
}
}
if (Truthy(fly_173)) {
acc_180 = Add(acc_180, dt_751);
while (Truthy((((GeN(acc_180, (1D / 240D)) ? V.True : V.False) is var _t761 && !Truthy(_t761) ? _t761 : fly_173) is var _t762 && !Truthy(_t762) ? _t762 : (!(Truthy(dead_175)) ? V.True : V.False)))) {
acc_180 = ((V)((ToNum(acc_180) - (1D / 240D))));
Call(step_215, V.Undef, ((V)((1D / 240D))));
}
} else {
if ((!(Truthy(dead_175)) && !SEq(cur_171, g0_192))) {
SetC(b_181, "x", GetC(cur_171, "x", ref _ic752[224]), ref _ic752[225]);
SetC(b_181, "y", Add(GetC(cur_171, "y", ref _ic752[226]), ((V)(9D))), ref _ic752[227]);
}
}
if (!(Truthy(dead_175))) {
cam_139 = (cam_139 + (((ToNum((SEq(cur_171, g0_192) ? GetC(@base_191, "y", ref _ic752[228]) : GetC(cur_171, "y", ref _ic752[229]))) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_751) * 3.5))));
} else {
if (LtN(GetC(b_181, "y", ref _ic752[230]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_181, "vy", 0, ((V)((G_28 * ToNum(dt_751)))), ref _ic752[231]);
OpSetC(b_181, "y", 0, ((V)((ToNum(GetC(b_181, "vy", ref _ic752[232])) * ToNum(dt_751)))), ref _ic752[233]);
OpSetC(b_181, "x", 0, ((V)((ToNum(GetC(b_181, "vx", ref _ic752[234])) * ToNum(dt_751)))), ref _ic752[235]);
OpSetC(b_181, "rot", 0, ((V)(((ToNum(GetC(b_181, "vx", ref _ic752[236])) * ToNum(dt_751)) / RB_26))), ref _ic752[237]);
if ((!GetC(b_181, "floor", ref _ic752[238]).IsNullish && Gt(GetC(b_181, "y", ref _ic752[239]), GetC(b_181, "floor", ref _ic752[240])))) {
SetC(b_181, "y", GetC(b_181, "floor", ref _ic752[241]), ref _ic752[242]);
SetC(b_181, "vy", ((V)(((System.Math.Abs(ToNum(GetC(b_181, "vy", ref _ic752[244]))) < 40D) ? 0D : ((-System.Math.Abs(ToNum(GetC(b_181, "vy", ref _ic752[243])))) * 0.45)))), ref _ic752[245]);
OpSetC(b_181, "vx", 2, ((V)(0.7)), ref _ic752[246]);
}
}
}
}
Call(view_219, V.Undef, dt_751);
return default;
}, 1, "update", false)).Put("down", down_212).Put("key", Fn((V _self763, int _argc764, V k_770, V dn_771, V _a768, V _a769, V[] _rest765) => {
if (_self763.IsNullish) _self763 = GlobalV;
if ((SEqS(k_770, " ") || SEqS(k_770, "Enter"))) {
if (Truthy(dn_771)) {
Call(down_212, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self772, int _argc773, V _a775, V _a776, V _a777, V _a778, V[] _rest774) => {
if (_self772.IsNullish) _self772 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self779, int _argc780, V _a782, V _a783, V _a784, V _a785, V[] _rest781) => {
if (_self779.IsNullish) _self779 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self786, int _argc787, V _a789, V _a790, V _a791, V _a792, V[] _rest788) => {
MC[] _mc803 = _mc;
if (_self786.IsNullish) _self786 = GlobalV;
InvokeC(fly2_184, "forEach", ref _mc803[80], Fn((V _arrowThis800, int _argc793, V p_799, V _a796, V _a797, V _a798, V[] _rest794) => {
MC[] _mc802 = _mc;
IC[] _ic801 = _ic;
return InvokeC(GetC(p_799, "g", ref _ic801[247]), "remove", ref _mc802[79]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis810, int _argc804, V _a806, V _a807, V _a808, V _a809, V[] _rest805) => {
IC[] _ic812 = _ic;
V o_811 = default;
o_811 = Call(next_206, V.Undef);
return Lit(ref _sh[56], _ln[56], climbed_174, coins_172, dead_175, fly_173, Lit(ref _sh[53], _ln[53], GetC(mk_182, "x", ref _ic812[248]), GetC(mk_182, "dir", ref _ic812[249]), GetC(mk_182, "stop", ref _ic812[250])), Call(speed_208, V.Undef), Call(range_207, V.Undef), (Truthy(o_811) ? Lit(ref _sh[54], _ln[54], GetC(o_811, "x", ref _ic812[251]), GetC(o_811, "y", ref _ic812[252]), GetC(o_811, "vx", ref _ic812[253])) : V.Null), Lit(ref _sh[55], _ln[55], GetC(b_181, "x", ref _ic812[254]), GetC(b_181, "y", ref _ic812[255])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis820, int _argc813, V tx_819, V _a816, V _a817, V _a818, V[] _rest814) => {
IC[] _ic824 = _ic;
V o_821 = default;
double top_822 = 0;
double vy_823 = 0;
o_821 = Call(next_206, V.Undef);
if (!(Truthy(o_821))) {
return ((V)(0D));
}
top_822 = (Min(ToNum(GetC(b_181, "y", ref _ic824[256])), ToNum(GetC(o_821, "y", ref _ic824[257]))) - APEX_30);
vy_823 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_181, "y", ref _ic824[258])) - top_822))));
return ((V)((((-vy_823) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_821, "y", ref _ic824[259])) - top_822)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis831, int _argc825, V _a827, V _a828, V _a829, V _a830, V[] _rest826) => {
return Call(down_212, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_220, V.Undef);
return api_221;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[260]);
at_38 = InvokeC(L_37, "findIndex", ref _mc832[82], Fn((V _arrowThis840, int _argc833, V x_839, V _a836, V _a837, V _a838, V[] _rest834) => {
IC[] _ic841 = _ic;
return (SEqS(GetC(x_839, "id", ref _ic841[261]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc832[83], Fn((V _arrowThis849, int _argc842, V x_848, V _a845, V _a846, V _a847, V[] _rest843) => {
IC[] _ic850 = _ic;
return (SEqS(GetC(x_848, "id", ref _ic850[262]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc832[85], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc832[84], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
