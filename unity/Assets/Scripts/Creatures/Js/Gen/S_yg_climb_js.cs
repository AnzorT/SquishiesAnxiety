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
_ic = NewIC(211);
_mc = NewMC(79);
_sh = new Shape[53];
_ln = new string[][] {
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "pitch", "ly", "lx", "open", "smile", "hap", "noArm" },
new string[] { "x", "y", "width", "height", "rx", "fill", "fill-opacity", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-opacity", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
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
new string[] { "transform", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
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
MC[] _mc795 = _mc;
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
InvokeC(YG_16, "add", ref _mc795[74], NewObj(10).Put("id", ((V)("climb"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Hoop Climb"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#46b4ff"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap anywhere to stop the target in the hoop"))).Put("how", Arr(((V)("A target sweeps left and right at the height of the next hoop up.")), ((V)("Tap anywhere to stop it: the ball is thrown to come down right where it stopped.")), ((V)("Every hoop you make is 2 coins. In the middle it swishes; near the rim the ball hits it, and the bounce decides.")), ((V)("The target speeds up as you climb. From 10 hoops the hoops slide: the ball still goes where you stopped the target, so stop it where the hoop will be!")))).Put("make", Fn((V _self123, int _argc124, V ctx_130, V _a127, V _a128, V _a129, V[] _rest125) => {
MC[] _mc533 = _mc;
IC[] _ic635 = _ic;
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
double CT_141 = 0;
V clouds_142 = default;
V yard_143 = default;
V hoopsB_144 = default;
V tgt_145 = default;
V shK_146 = default;
V slotA_147 = default;
V hoopsF_148 = default;
V slotB_149 = default;
V coinsL_150 = default;
V tSh_151 = default;
V tRed_152 = default;
V tGold_153 = default;
V ballB_154 = default;
V ballS_155 = default;
double R0_156 = 0;
V ballIn_157 = default;
V me_158 = default;
double KXc_159 = 0;
double KSZ_160 = 0;
V hoops_161 = default;
V made_162 = default;
V cur_163 = default;
V coins_164 = default;
V fly_165 = default;
V climbed_166 = default;
V swishes_167 = default;
V dead_168 = default;
V touched_169 = default;
V t_170 = default;
V cheerT_171 = default;
V launched_172 = default;
V acc_173 = default;
V b_174 = default;
V mk_175 = default;
V settled_176 = default;
V fly2_177 = default;
V live_178 = default;
V netD_179 = default;
V drawHoop_180 = default;
V mkHoop_181 = default;
V dropHoop_182 = default;
V addHoops_183 = default;
V next_184 = default;
V range_185 = default;
V speed_186 = default;
V newMarker_187 = default;
V pill_188 = default;
V pillXY_189 = default;
V down_190 = default;
V step_191 = default;
V land_192 = default;
V spawnCoins_193 = default;
V die_194 = default;
V view_195 = default;
V reset_196 = default;
V api_197 = default;
if (_self123.IsNullish) _self123 = GlobalV;
netD_179 = Fn((V _self198, int _argc199, V o_205, V _a202, V _a203, V _a204, V[] _rest200) => {
IC[] _ic211 = _ic;
double R_206 = 0;
V sw_207 = default;
double d_208 = 0;
double bw_209 = 0;
JsStrBuf p_210 = null;
if (_self198.IsNullish) _self198 = GlobalV;
R_206 = RR_27;
sw_207 = GetC(o_205, "sway", ref _ic211[12]);
d_208 = ((R_206 * 1.15) * (1D + (ToNum(sw_207) * 0.25)));
bw_209 = ((R_206 * 0.58) * (1D - (ToNum(sw_207) * 0.15)));
p_210 = JsStrBuf.Local("");
{
double i_212 = 0;
i_212 = 0D;
while (true) {
if (!((i_212 <= 6D))) break;
double u_214 = 0;
u_214 = (i_212 / 6D);
p_210.S("M").V(Call(r2_21, V.Undef, ((V)(((-R_206) + ((2D * R_206) * u_214)))))).S(" 0L").V(Call(r2_21, V.Undef, ((V)((((-bw_209) + ((2D * bw_209) * u_214)) + ((ToNum(sw_207) * R_206) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(d_208))));
i_212++;
}
}
{
double j_215 = 0;
j_215 = 1D;
while (true) {
if (!((j_215 <= 2D))) break;
double f_217 = 0;
V w_218 = default;
f_217 = (j_215 / 3D);
w_218 = Call(lerp_19, V.Undef, ((V)(R_206)), ((V)(bw_209)), ((V)(f_217)));
p_210.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_218)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((d_208 * f_217))))).S("L").V(Call(r2_21, V.Undef, w_218)).S(" ").V(Call(r2_21, V.Undef, ((V)((d_208 * f_217)))));
j_215++;
}
}
return ((V)(p_210.Str));
return default;
}, 1, "netD", false);
drawHoop_180 = Fn((V _self219, int _argc220, V o_226, V _a223, V _a224, V _a225, V[] _rest221) => {
IC[] _ic230 = _ic;
V g_227 = default;
V ry_228 = default;
V f_229 = default;
if (_self219.IsNullish) _self219 = GlobalV;
g_227 = SetC(o_226, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_144), ref _ic230[13]);
ry_228 = Call(r2_21, V.Undef, ((V)((RR_27 * 0.24))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[2], _ln[2], ((V)((-48D))), ((V)((-46D))), ((V)(96D)), ((V)(56D)), ((V)(4D)), ((V)("#f7fbff")), ((V)(0.94)), ((V)("#e8473a")), ((V)(2.6))), g_227);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], ((V)((-15D))), ((V)((-27D))), ((V)(30D)), ((V)(22D)), ((V)("none")), ((V)("#e8473a")), ((V)(2D))), g_227);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[4], _ln[4], ((V)((-6D))), ((V)((-5D))), ((V)(12D)), ((V)(5D)), ((V)("#3a3340"))), g_227);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[5], _ln[5], ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_228).S(" 0 0 1 ").N(RR_27).S(" 0").End())), ((V)("none")), ((V)("#c85a1c")), ((V)(4.8)), ((V)("round"))), g_227);
f_229 = SetC(o_226, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_148), ref _ic230[14]);
SetC(o_226, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[6], _ln[6], Call(netD_179, V.Undef, o_226), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), ((V)(1.8)), ((V)("round"))), f_229), ref _ic230[15]);
SetC(o_226, "netSw", ((V)(0D)), ref _ic230[16]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("M").N((-RR_27)).S(" 0A").N(RR_27).S(" ").V(ry_228).S(" 0 0 0 ").N(RR_27).S(" 0").End())), ((V)("none")), ((V)("#f07a2e")), ((V)(5.4)), ((V)("round"))), f_229);
return default;
}, 1, "drawHoop", false);
addHoops_183 = Fn((V _self231, int _argc232, V _a234, V _a235, V _a236, V _a237, V[] _rest233) => {
MC[] _mc247 = _mc;
IC[] _ic253 = _ic;
if (_self231.IsNullish) _self231 = GlobalV;
while (LtN(GetLen(InvokeC(hoops_161, "filter", ref _mc247[2], Fn((V _arrowThis245, int _argc238, V h_244, V _a241, V _a242, V _a243, V[] _rest239) => {
IC[] _ic246 = _ic;
return (Lt(GetC(h_244, "y", ref _ic246[17]), GetC(cur_163, "y", ref _ic246[18])) ? V.True : V.False);
}, 1, "", true))), 2D)) {
V p_248 = default;
double n_249 = 0;
double c_250 = 0;
V x_251 = default;
double vx_252 = 0;
p_248 = GetIdx(hoops_161, (ToNum(GetLen(hoops_161)) - 1D));
n_249 = PostInc(ref made_162, 1D);
c_250 = (LW_136 / 2D);
x_251 = Call(cl_18, V.Undef, (LtN(GetC(p_248, "x", ref _ic253[19]), c_250) ? Add(((V)(c_250)), Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))) : ((V)((c_250 - ToNum(Call(rand_35, V.Undef, ((V)(95D)), ((V)(200D)))))))), ((V)((RR_27 + 20D))), ((V)(((LW_136 - RR_27) - 20D))));
vx_252 = ((n_249 >= SLIDE_33) ? ((LtN(InvokeC(GV("Math", ref _ic253[20]), "random", ref _mc247[3]), 0.5) ? (-1D) : 1D) * ToNum(Call(rand_35, V.Undef, ((V)(24D)), ((V)((36D + Min(36D, (n_249 - SLIDE_33)))))))) : 0D);
PushC(hoops_161, ref _mc247[4], Call(mkHoop_181, V.Undef, x_251, ((V)((ToNum(GetC(p_248, "y", ref _ic253[21])) - ToNum(Call(rand_35, V.Undef, GAP_29.Get(0), GAP_29.Get(1)))))), ((V)(vx_252))));
}
return default;
}, 0, "addHoops", false);
newMarker_187 = Fn((V _self254, int _argc255, V _a257, V _a258, V _a259, V _a260, V[] _rest256) => {
IC[] _ic266 = _ic;
V lo_261 = default;
V hi_262 = default;
V o_263 = default;
V right_264 = default;
if (_self254.IsNullish) _self254 = GlobalV;
{ Tup _t265 = CallT(range_185, V.Undef).Listed();
lo_261 = _t265.Get(0);
hi_262 = _t265.Get(1);
}
o_263 = Call(next_184, V.Undef);
right_264 = ((!(Truthy(o_263)) || GeN(GetC(o_263, "x", ref _ic266[22]), (LW_136 / 2D))) ? V.True : V.False);
mk_175 = Lit(ref _sh[8], _ln[8], (Truthy(right_264) ? hi_262 : lo_261), ((V)((Truthy(right_264) ? (-1D) : 1D))), (false ? V.True : V.False), ((V)(0D)));
return default;
}, 0, "newMarker", false);
pill_188 = Fn((V _self267, int _argc268, V _a270, V _a271, V _a272, V _a273, V[] _rest269) => {
MC[] _mc274 = _mc;
if (_self267.IsNullish) _self267 = GlobalV;
InvokeC(ctx_130, "timer", ref _mc274[5], ((V)(JsStrBuf.Begin().S("Hoops ").V(climbed_166).End())));
return default;
}, 0, "pill", false);
pillXY_189 = FnTup((V _self275, int _argc276, V _a278, V _a279, V _a280, V _a281, V[] _rest277) => {
MC[] _mc287 = _mc;
IC[] _ic286 = _ic;
if (_self275.IsNullish) _self275 = GlobalV;
try {
V st_282 = default;
V p_283 = default;
V r_284 = default;
V R_285 = default;
st_282 = GetC(fg_132, "parentNode", ref _ic286[23]);
p_283 = InvokeC(st_282, "querySelector", ref _mc287[6], ((V)(".yg-score")));
r_284 = (p_283 is var _t288 && !Truthy(_t288) ? _t288 : InvokeC(p_283, "getBoundingClientRect", ref _mc287[7]));
R_285 = InvokeC(st_282, "getBoundingClientRect", ref _mc287[8]);
if (Truthy(((r_284 is var _t289 && !Truthy(_t289) ? _t289 : (GtN(GetC(r_284, "width", ref _ic286[24]), 0D) ? V.True : V.False)) is var _t290 && !Truthy(_t290) ? _t290 : (GtN(GetC(R_285, "width", ref _ic286[25]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_284, "left", ref _ic286[26]), ((V)((ToNum(GetC(r_284, "width", ref _ic286[27])) / 2D))))) - ToNum(GetC(R_285, "left", ref _ic286[28]))) / ToNum(GetC(R_285, "width", ref _ic286[29]))) * ToNum(W_133)))), ((V)((((ToNum(Add(GetC(r_284, "top", ref _ic286[30]), ((V)((ToNum(GetC(r_284, "height", ref _ic286[31])) / 2D))))) - ToNum(GetC(R_285, "top", ref _ic286[32]))) / ToNum(GetC(R_285, "height", ref _ic286[33]))) * ToNum(H_134)))));
}
} catch (System.Exception _ex291) {
V e_292 = default;
e_292 = Caught(_ex291);

}
return new Tup(((V)((ToNum(W_133) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
down_190 = Fn((V _self293, int _argc294, V _a296, V _a297, V _a298, V _a299, V[] _rest295) => {
MC[] _mc310 = _mc;
IC[] _ic306 = _ic;
V o_300 = default;
V tx_301 = default;
V ty_302 = default;
double top_303 = 0;
double vy_304 = 0;
double T_305 = 0;
if (_self293.IsNullish) _self293 = GlobalV;
o_300 = Call(next_184, V.Undef);
if (Truthy(((((!(Truthy(GetC(ctx_130, "playing", ref _ic306[34]))) ? V.True : V.False) is var _t307 && Truthy(_t307) ? _t307 : fly_165) is var _t308 && Truthy(_t308) ? _t308 : dead_168) is var _t309 && Truthy(_t309) ? _t309 : (!(Truthy(o_300)) ? V.True : V.False)))) {
return default;
}
tx_301 = GetC(mk_175, "x", ref _ic306[35]);
ty_302 = GetC(o_300, "y", ref _ic306[36]);
top_303 = (Min(ToNum(GetC(b_174, "y", ref _ic306[37])), ToNum(ty_302)) - APEX_30);
vy_304 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_174, "y", ref _ic306[38])) - top_303))));
T_305 = (((-vy_304) / G_28) + System.Math.Sqrt(((2D * (ToNum(ty_302) - top_303)) / G_28)));
Object_assign(b_174, Lit(ref _sh[10], _ln[10], ((V)((((ToNum(tx_301) - ToNum(GetC(b_174, "x", ref _ic306[39]))) / T_305) * (1D + EASE_32)))), ((V)(vy_304)), Lit(ref _sh[9], _ln[9], GetC(b_174, "x", ref _ic306[40]), ((V)((ToNum(tx_301) - ToNum(GetC(b_174, "x", ref _ic306[41]))))), ((V)(T_305)), ((V)(0D)))));
Object_assign(mk_175, Lit(ref _sh[11], _ln[11], (true ? V.True : V.False), ty_302, ((V)(0D))));
fly_165 = (true ? V.True : V.False);
touched_169 = (false ? V.True : V.False);
if (!(Truthy(launched_172))) {
InvokeC(ctx_130, "hint", ref _mc310[9], ((V)("")));
}
launched_172 = (true ? V.True : V.False);
acc_173 = ((V)(0D));
InvokeC(SFX_22, "tap", ref _mc310[10]);
return default;
}, 0, "down", false);
step_191 = Fn((V _self311, int _argc312, V h_318, V _a315, V _a316, V _a317, V[] _rest313) => {
MC[] _mc325 = _mc;
IC[] _ic322 = _ic;
double r_319 = 0;
V py_320 = default;
V k_321 = default;
if (_self311.IsNullish) _self311 = GlobalV;
r_319 = RB_26;
py_320 = GetC(b_174, "y", ref _ic322[42]);
k_321 = GetC(b_174, "k", ref _ic322[43]);
OpSetC(b_174, "vy", 0, ((V)((G_28 * ToNum(h_318)))), ref _ic322[44]);
OpSetC(b_174, "y", 0, ((V)((ToNum(GetC(b_174, "vy", ref _ic322[45])) * ToNum(h_318)))), ref _ic322[46]);
if (Truthy((k_321 is var _t323 && !Truthy(_t323) ? _t323 : (Lt(OpSetC(k_321, "t", 0, h_318, ref _ic322[47]), GetC(k_321, "T", ref _ic322[48])) ? V.True : V.False)))) {
double u_324 = 0;
u_324 = (ToNum(GetC(k_321, "t", ref _ic322[49])) / ToNum(GetC(k_321, "T", ref _ic322[50])));
SetC(b_174, "x", Add(GetC(k_321, "x0", ref _ic322[51]), ((V)((ToNum(GetC(k_321, "D", ref _ic322[52])) * (((1D - EASE_32) * u_324) + (EASE_32 * (1D - ((1D - u_324) * (1D - u_324))))))))), ref _ic322[53]);
SetC(b_174, "vx", ((V)(((ToNum(GetC(k_321, "D", ref _ic322[54])) * ((1D - EASE_32) + ((2D * EASE_32) * (1D - u_324)))) / ToNum(GetC(k_321, "T", ref _ic322[55]))))), ref _ic322[56]);
} else {
SetC(b_174, "k", V.Null, ref _ic322[57]);
OpSetC(b_174, "x", 0, ((V)((ToNum(GetC(b_174, "vx", ref _ic322[58])) * ToNum(h_318)))), ref _ic322[59]);
}
OpSetC(b_174, "rot", 0, ((V)(((ToNum(GetC(b_174, "vx", ref _ic322[60])) * ToNum(h_318)) / r_319))), ref _ic322[61]);
if (LtN(GetC(b_174, "x", ref _ic322[62]), r_319)) {
SetC(b_174, "k", V.Null, ref _ic322[63]);
SetC(b_174, "x", ((V)(r_319)), ref _ic322[64]);
SetC(b_174, "vx", ((V)((System.Math.Abs(ToNum(GetC(b_174, "vx", ref _ic322[65]))) * 0.75))), ref _ic322[66]);
touched_169 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc325[11]);
}
if (GtN(GetC(b_174, "x", ref _ic322[67]), (LW_136 - r_319))) {
SetC(b_174, "k", V.Null, ref _ic322[68]);
SetC(b_174, "x", ((V)((LW_136 - r_319))), ref _ic322[69]);
SetC(b_174, "vx", ((V)(((-System.Math.Abs(ToNum(GetC(b_174, "vx", ref _ic322[70])))) * 0.75))), ref _ic322[71]);
touched_169 = (true ? V.True : V.False);
InvokeC(SFX_22, "thud", ref _mc325[12]);
}
{
foreach (V _k326 in new JsIter(hoops_161)) {
V o_327 = default;
o_327 = _k326;
if ((System.Math.Abs((ToNum(GetC(o_327, "y", ref _ic322[72])) - ToNum(GetC(b_174, "y", ref _ic322[73])))) > 60D)) {
continue;
}
if (Truthy((GetC(b_174, "k", ref _ic322[74]) is var _t328 && !Truthy(_t328) ? _t328 : (LtN(GetC(b_174, "vy", ref _ic322[75]), 0D) ? V.True : V.False)))) {
continue;
}
{
foreach (V _k329 in new JsIter(Arr(((V)((ToNum(GetC(o_327, "x", ref _ic322[76])) - RR_27))), Add(GetC(o_327, "x", ref _ic322[77]), ((V)(RR_27)))))) {
V ex_330 = default;
ex_330 = _k329;
double nx_331 = 0;
double ny_332 = 0;
double d_333 = 0;
double m_334 = 0;
nx_331 = (ToNum(GetC(b_174, "x", ref _ic322[78])) - ToNum(ex_330));
ny_332 = (ToNum(GetC(b_174, "y", ref _ic322[79])) - ToNum(GetC(o_327, "y", ref _ic322[80])));
d_333 = Hypot(nx_331, ny_332);
m_334 = (r_319 + 3D);
if (((d_333 < m_334) && (d_333 > 0.000001))) {
double vn_335 = 0;
nx_331 = (nx_331 / d_333);
ny_332 = (ny_332 / d_333);
SetC(b_174, "k", V.Null, ref _ic322[81]);
OpSetC(b_174, "x", 0, ((V)((nx_331 * (m_334 - d_333)))), ref _ic322[82]);
OpSetC(b_174, "y", 0, ((V)((ny_332 * (m_334 - d_333)))), ref _ic322[83]);
vn_335 = ((ToNum(GetC(b_174, "vx", ref _ic322[84])) * nx_331) + (ToNum(GetC(b_174, "vy", ref _ic322[85])) * ny_332));
if ((vn_335 < 0D)) {
OpSetC(b_174, "vx", 1, ((V)(((1.55 * vn_335) * nx_331))), ref _ic322[86]);
OpSetC(b_174, "vy", 1, ((V)(((1.55 * vn_335) * ny_332))), ref _ic322[87]);
touched_169 = (true ? V.True : V.False);
if (((-vn_335) > 80D)) {
InvokeC(SFX_22, "clang", ref _mc325[13]);
}
}
}
}
}
if ((((Lt(py_320, GetC(o_327, "y", ref _ic322[88])) && Ge(GetC(b_174, "y", ref _ic322[89]), GetC(o_327, "y", ref _ic322[90]))) && GtN(GetC(b_174, "vy", ref _ic322[91]), 0D)) && (System.Math.Abs((ToNum(GetC(b_174, "x", ref _ic322[92])) - ToNum(GetC(o_327, "x", ref _ic322[93])))) < (RR_27 - 3D)))) {
Call(land_192, V.Undef, o_327);
return default;
}
}
}
if (GtN(GetC(b_174, "y", ref _ic322[94]), ((cam_139 + VH_137) + 60D))) {
Call(die_194, V.Undef);
}
return default;
}, 1, "step", false);
land_192 = Fn((V _self336, int _argc337, V o_343, V _a340, V _a341, V _a342, V[] _rest338) => {
MC[] _mc349 = _mc;
IC[] _ic348 = _ic;
V swish_344 = default;
V sx_345 = default;
V sy_346 = default;
V keep_347 = default;
if (_self336.IsNullish) _self336 = GlobalV;
fly_165 = (false ? V.True : V.False);
SetC(o_343, "sway", ((V)(1D)), ref _ic348[95]);
if ((SEq(o_343, cur_163) || Gt(GetC(o_343, "y", ref _ic348[96]), GetC(cur_163, "y", ref _ic348[97])))) {
cur_163 = o_343;
Call(newMarker_187, V.Undef);
return default;
}
swish_344 = (!(Truthy(touched_169)) ? V.True : V.False);
sx_345 = Call(X_138, V.Undef, GetC(o_343, "x", ref _ic348[98]));
sy_346 = Call(Yy_140, V.Undef, GetC(o_343, "y", ref _ic348[99]));
coins_164 = Add(coins_164, ((V)(COIN_34)));
PostInc(ref climbed_166, 1D);
cur_163 = o_343;
cheerT_171 = t_170;
if (Truthy(swish_344)) {
PostInc(ref swishes_167, 1D);
}
InvokeC(ctx_130, "toast", ref _mc349[14], ((V)((Truthy(swish_344) ? "Swish!" : "Nice!"))), sx_345, ((V)((ToNum(sy_346) - 34D))), ((V)((Truthy(swish_344) ? "#8fe0ff" : "#ffffff"))));
Call(spawnCoins_193, V.Undef, sx_345, sy_346, ((V)(COIN_34)));
if (Truthy(swish_344)) {
Invoke(ctx_130, "burst", sx_345, sy_346, ((V)("star")), ((V)(8D)), Lit(ref _sh[12], _ln[12], ((V)(100D)), ((V)(0.5)), ((V)(160D))));
}
InvokeC(SFX_22, "swish", ref _mc349[15]);
Call(GV("setTimeout", ref _ic348[102]), V.Undef, GetC(SFX_22, "score", ref _ic348[101]), ((V)(80D)));
keep_347 = InvokeC(hoops_161, "filter", ref _mc349[16], Fn((V _arrowThis357, int _argc350, V h_356, V _a353, V _a354, V _a355, V[] _rest351) => {
IC[] _ic358 = _ic;
return (Le(GetC(h_356, "y", ref _ic358[103]), Add(GetC(o_343, "y", ref _ic358[104]), ((V)(40D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_161, "filter", ref _mc349[18], Fn((V _arrowThis366, int _argc359, V h_365, V _a362, V _a363, V _a364, V[] _rest360) => {
MC[] _mc367 = _mc;
return (!(Truthy(InvokeC(keep_347, "includes", ref _mc367[17], h_365))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc349[19], dropHoop_182);
hoops_161 = keep_347;
Call(addHoops_183, V.Undef);
Call(newMarker_187, V.Undef);
Call(pill_188, V.Undef);
if (SEqN(climbed_166, 10D)) {
Call(GV("setTimeout", ref _ic348[105]), V.Undef, Fn((V _arrowThis381, int _argc375, V _a377, V _a378, V _a379, V _a380, V[] _rest376) => {
return Invoke(ctx_130, "toast", ((V)("The hoops start to slide!")), ((V)((ToNum(W_133) / 2D))), ((V)((ToNum(H_134) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(400D)));
}
return default;
}, 1, "land", false);
spawnCoins_193 = Fn((V _self382, int _argc383, V sx_389, V sy_390, V n_391, V _a388, V[] _rest384) => {
MC[] _mc398 = _mc;
V tx_392 = default;
V ty_393 = default;
if (_self382.IsNullish) _self382 = GlobalV;
{ Tup _t394 = CallT(pillXY_189, V.Undef).Listed();
tx_392 = _t394.Get(0);
ty_393 = _t394.Get(1);
}
{
double i_395 = 0;
i_395 = 0D;
while (true) {
if (!(Lt(((V)(i_395)), n_391))) break;
V g_397 = default;
g_397 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[13], _ln[13], ((V)("hidden"))), coinsL_150);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[14], _ln[14], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_397);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[15], _ln[15], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_397);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[16], _ln[16], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_397);
PushC(fly2_177, ref _mc398[20], Lit(ref _sh[17], _ln[17], g_397, Add(sx_389, Call(rand_35, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_390, Call(rand_35, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_392, ty_393, ((V)(((-i_395) * 0.1))), ((V)(0.6))));
i_395++;
}
}
return default;
}, 3, "spawnCoins", false);
die_194 = Fn((V _self399, int _argc400, V _a402, V _a403, V _a404, V _a405, V[] _rest401) => {
MC[] _mc406 = _mc;
if (_self399.IsNullish) _self399 = GlobalV;
if (Truthy(dead_168)) {
return default;
}
dead_168 = (true ? V.True : V.False);
fly_165 = (false ? V.True : V.False);
InvokeC(SFX_22, "miss", ref _mc406[21]);
settled_176 = (true ? V.True : V.False);
InvokeC(ctx_130, "setScore", ref _mc406[22], coins_164);
InvokeC(ctx_130, "hint", ref _mc406[23], ((V)("")));
InvokeC(ctx_130, "finish", ref _mc406[24], Lit(ref _sh[18], _ln[18], ((V)("Missed!")), ((V)(JsStrBuf.Begin().V(climbed_166).S((SEqN(climbed_166, 1D) ? " hoop \u00b7 " : " hoops \u00b7 ")).V(swishes_167).S((SEqN(swishes_167, 1D) ? " swish" : " swishes")).End())), ((V)(800D))));
return default;
}, 0, "die", false);
view_195 = Fn((V _self407, int _argc408, V dt_414, V _a411, V _a412, V _a413, V[] _rest409) => {
MC[] _mc422 = _mc;
IC[] _ic426 = _ic;
V gy_415 = default;
V seen_416 = default;
V o_417 = default;
V inside_418 = default;
V slot_419 = default;
V bx_420 = default;
V by_421 = default;
if (_self407.IsNullish) _self407 = GlobalV;
InvokeC(YG_16, "set", ref _mc422[25], clouds_142, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)((((((((-cam_139) * 0.6) * s_135) % CT_141) + CT_141) % CT_141) - CT_141))))).S(")").End())));
gy_415 = Call(Yy_140, V.Undef, ((V)(GROUND_31)));
seen_416 = (Lt(gy_415, Add(H_134, ((V)(130D)))) ? V.True : V.False);
InvokeC(YG_16, "set", ref _mc422[26], yard_143, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, gy_415)).S(")").End())));
InvokeC(YG_16, "set", ref _mc422[27], yard_143, ((V)("visibility")), ((V)((Lt(gy_415, Add(H_134, ((V)(60D)))) ? "visible" : "hidden"))));
{
foreach (V _k423 in new JsIter(hoops_161)) {
V o_424 = default;
o_424 = _k423;
V tr_425 = default;
tr_425 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(o_424, "x", ref _ic426[106])))).S(" ").V(Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(o_424, "y", ref _ic426[107])))).S(") scale(").V(Call(r2_21, V.Undef, ((V)(s_135)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc422[28], GetC(o_424, "gB", ref _ic426[108]), ((V)("transform")), tr_425);
InvokeC(YG_16, "set", ref _mc422[29], GetC(o_424, "gF", ref _ic426[109]), ((V)("transform")), tr_425);
if (!SEq(GetC(o_424, "sway", ref _ic426[110]), GetC(o_424, "netSw", ref _ic426[111]))) {
SetC(o_424, "netSw", GetC(o_424, "sway", ref _ic426[112]), ref _ic426[113]);
InvokeC(GetC(o_424, "net", ref _ic426[114]), "setAttribute", ref _mc422[30], ((V)("d")), Call(netD_179, V.Undef, o_424));
}
}
}
o_417 = Call(next_184, V.Undef);
if (Truthy(((o_417 is var _t427 && !Truthy(_t427) ? _t427 : (!(Truthy(dead_168)) ? V.True : V.False)) is var _t429 && !Truthy(_t429) ? _t429 : ((!(Truthy(GetC(mk_175, "stop", ref _ic426[115]))) ? V.True : V.False) is var _t428 && Truthy(_t428) ? _t428 : fly_165)))) {
double r_430 = 0;
double pop_431 = 0;
r_430 = ((RB_26 * 1.3) * s_135);
pop_431 = (Truthy(GetC(mk_175, "stop", ref _ic426[117])) ? (1D + (0.4 * Max(0D, (1D - (ToNum(GetC(mk_175, "t", ref _ic426[116])) * 6D))))) : 1D);
InvokeC(YG_16, "set", ref _mc422[31], tgt_145, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc422[32], tgt_145, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(mk_175, "x", ref _ic426[118])))).S(" ").V(Call(r2_21, V.Undef, ((V)(((ToNum(Call(Yy_140, V.Undef, (Truthy(GetC(mk_175, "stop", ref _ic426[121])) ? GetC(mk_175, "y", ref _ic426[119]) : GetC(o_417, "y", ref _ic426[120])))) - r_430) - (2D * s_135)))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((r_430 * pop_431))))).S(")").End())));
InvokeC(YG_16, "set", ref _mc422[33], tRed_152, ((V)("visibility")), ((V)((Truthy(GetC(mk_175, "stop", ref _ic426[122])) ? "hidden" : "visible"))));
InvokeC(YG_16, "set", ref _mc422[34], tGold_153, ((V)("visibility")), ((V)((Truthy(GetC(mk_175, "stop", ref _ic426[123])) ? "visible" : "hidden"))));
} else {
InvokeC(YG_16, "set", ref _mc422[35], tgt_145, ((V)("visibility")), ((V)("hidden")));
}
inside_418 = InvokeC(hoops_161, "some", ref _mc422[36], Fn((V _arrowThis439, int _argc432, V q_438, V _a435, V _a436, V _a437, V[] _rest433) => {
IC[] _ic440 = _ic;
return ((((System.Math.Abs((ToNum(GetC(b_174, "x", ref _ic440[124])) - ToNum(GetC(q_438, "x", ref _ic440[125])))) < RR_27) && GtN(GetC(b_174, "y", ref _ic440[126]), (ToNum(GetC(q_438, "y", ref _ic440[127])) - RB_26))) && Lt(GetC(b_174, "y", ref _ic440[128]), Add(GetC(q_438, "y", ref _ic440[129]), ((V)((RR_27 * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_419 = (Truthy(inside_418) ? slotA_147 : slotB_149);
if (!SEq(ballIn_157, slot_419)) {
ballIn_157 = slot_419;
InvokeC(slot_419, "appendChild", ref _mc422[37], ballB_154);
InvokeC(slot_419, "appendChild", ref _mc422[38], ballS_155);
}
bx_420 = Call(r2_21, V.Undef, Call(X_138, V.Undef, GetC(b_174, "x", ref _ic426[130])));
by_421 = Call(r2_21, V.Undef, Call(Yy_140, V.Undef, GetC(b_174, "y", ref _ic426[131])));
InvokeC(YG_16, "set", ref _mc422[39], ballB_154, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_420).S(" ").V(by_421).S(")").End())));
InvokeC(YG_16, "set", ref _mc422[40], ballS_155, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_420).S(" ").V(by_421).S(") rotate(").N(Round(((ToNum(GetC(b_174, "rot", ref _ic426[132])) * 57.3) % 360D))).S(")").End())));
InvokeC(me_158, "hide", ref _mc422[41], (!(Truthy(seen_416)) ? V.True : V.False));
InvokeC(YG_16, "set", ref _mc422[42], shK_146, ((V)("visibility")), ((V)((Truthy(seen_416) ? "visible" : "hidden"))));
if (Truthy(seen_416)) {
V kx_441 = default;
V cheer_442 = default;
double hop_443 = 0;
double ky_444 = 0;
double dx_445 = 0;
double dy_446 = 0;
double el_447 = 0;
V E_448 = default;
kx_441 = Call(X_138, V.Undef, ((V)(KXc_159)));
cheer_442 = ((((ToNum(t_170) - ToNum(cheerT_171)) < 1D) || !(Truthy(launched_172))) ? V.True : V.False);
hop_443 = (Truthy((cheer_442 is var _t449 && !Truthy(_t449) ? _t449 : launched_172)) ? (System.Math.Abs(FdLibm.Sin((ToNum(t_170) * 8D))) * 6D) : 0D);
ky_444 = (ToNum(Add(gy_415, ((V)((40D * s_135))))) - hop_443);
InvokeC(me_158, "set", ref _mc422[43], kx_441, ((V)(ky_444)), ((V)(KSZ_160)));
InvokeC(YG_16, "set", ref _mc422[44], shK_146, ((V)("cx")), Call(r2_21, V.Undef, kx_441));
InvokeC(YG_16, "set", ref _mc422[45], shK_146, ((V)("cy")), Call(r2_21, V.Undef, Add(Add(gy_415, ((V)((40D * s_135)))), ((V)(2D)))));
dx_445 = (ToNum(Call(X_138, V.Undef, GetC(b_174, "x", ref _ic426[133]))) - ToNum(kx_441));
dy_446 = ((ky_444 - (KSZ_160 * 0.55)) - ToNum(Call(Yy_140, V.Undef, GetC(b_174, "y", ref _ic426[134]))));
el_447 = FdLibm.Atan2(dy_446, Max(30D, System.Math.Abs(dx_445)));
E_448 = Lit(ref _sh[19], _ln[19], ((V)(40D)), ((V)(40D)), Call(cl_18, V.Undef, ((V)((el_447 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_447 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), Call(cl_18, V.Undef, ((V)((dx_445 / 120D))), ((V)((-1D))), ((V)(1D))));
if (Truthy(dead_168)) {
Object_assign(E_448, Lit(ref _sh[20], _ln[20], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)(12D)), ((V)(12D))));
} else {
if (Truthy((cheer_442 is var _t450 && !Truthy(_t450) ? _t450 : launched_172))) {
double wv_451 = 0;
wv_451 = (FdLibm.Sin((ToNum(t_170) * 20D)) * 14D);
Object_assign(E_448, Lit(ref _sh[21], _ln[21], ((V)((150D + wv_451))), ((V)((150D - wv_451))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(hop_443))));
} else {
if (!(Truthy(launched_172))) {
Object_assign(E_448, Lit(ref _sh[22], _ln[22], ((V)((60D + (FdLibm.Sin((ToNum(t_170) * 3D)) * 10D)))), ((V)((60D - (FdLibm.Sin((ToNum(t_170) * 3D)) * 10D)))), ((V)(0.5))));
}
}
}
InvokeC(me_158, "pose", ref _mc422[46], E_448);
InvokeC(me_158, "yaw", ref _mc422[47], (Truthy(dead_168) ? ((V)(0D)) : Call(cl_18, V.Undef, ((V)((dx_445 / 6D))), ((V)((-35D))), ((V)(35D)))));
}
{
double i_452 = 0;
i_452 = (ToNum(GetLen(fly2_177)) - 1D);
while (true) {
if (!((i_452 >= 0D))) break;
V p_454 = default;
V q_455 = default;
V x_456 = default;
double y_457 = 0;
double k_458 = 0;
double w_459 = 0;
p_454 = GetIdx(fly2_177, i_452);
OpSetC(p_454, "t", 0, dt_414, ref _ic426[135]);
if (LtN(GetC(p_454, "t", ref _ic426[136]), 0D)) {
goto _cont453;
}
if (Ge(GetC(p_454, "t", ref _ic426[137]), GetC(p_454, "d", ref _ic426[138]))) {
InvokeC(GetC(p_454, "g", ref _ic426[139]), "remove", ref _mc422[48]);
InvokeC(fly2_177, "splice", ref _mc422[49], ((V)(i_452)), ((V)(1D)));
if (!(Truthy(settled_176))) {
InvokeC(ctx_130, "add", ref _mc422[50], ((V)(1D)));
}
InvokeC(SFX_22, "pop", ref _mc422[51]);
goto _cont453;
}
q_455 = InvokeC(GetC(YG_16, "ease", ref _ic426[142]), "io", ref _mc422[52], ((V)((ToNum(GetC(p_454, "t", ref _ic426[140])) / ToNum(GetC(p_454, "d", ref _ic426[141]))))));
x_456 = Call(lerp_19, V.Undef, GetC(p_454, "sx", ref _ic426[143]), GetC(p_454, "tx", ref _ic426[144]), q_455);
y_457 = (ToNum(Call(lerp_19, V.Undef, GetC(p_454, "sy", ref _ic426[145]), GetC(p_454, "ty", ref _ic426[146]), q_455)) - (FdLibm.Sin((System.Math.PI * ToNum(q_455))) * 50D));
k_458 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_455)))));
w_459 = FdLibm.Cos((ToNum(GetC(p_454, "t", ref _ic426[147])) * 14D));
InvokeC(GetC(p_454, "g", ref _ic426[148]), "setAttribute", ref _mc422[53], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_454, "g", ref _ic426[149]), "setAttribute", ref _mc422[54], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_456)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_457)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_458 * Max(0.15, System.Math.Abs(w_459))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_458)))).S(")").End())));
_cont453: ;
i_452--;
}
}
return default;
}, 1, "view", false);
reset_196 = Fn((V _self460, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc468 = _mc;
IC[] _ic479 = _ic;
V h0_467 = default;
if (_self460.IsNullish) _self460 = GlobalV;
if (Truthy(hoops_161)) {
InvokeC(hoops_161, "forEach", ref _mc468[55], dropHoop_182);
}
InvokeC(fly2_177, "forEach", ref _mc468[57], Fn((V _arrowThis476, int _argc469, V p_475, V _a472, V _a473, V _a474, V[] _rest470) => {
MC[] _mc478 = _mc;
IC[] _ic477 = _ic;
return InvokeC(GetC(p_475, "g", ref _ic477[150]), "remove", ref _mc478[56]);
}, 1, "", true));
fly2_177 = Arr();
h0_467 = Call(mkHoop_181, V.Undef, ((V)(((LW_136 / 2D) - 150D))), ((V)(380D)), ((V)(0D)));
hoops_161 = Arr(h0_467);
made_162 = ((V)(1D));
cur_163 = h0_467;
coins_164 = ((V)(0D));
climbed_166 = ((V)(0D));
swishes_167 = ((V)(0D));
dead_168 = (false ? V.True : V.False);
fly_165 = (false ? V.True : V.False);
touched_169 = (false ? V.True : V.False);
t_170 = ((V)(0D));
cheerT_171 = ((V)((-9D)));
launched_172 = (false ? V.True : V.False);
acc_173 = ((V)(0D));
settled_176 = (false ? V.True : V.False);
b_174 = Lit(ref _sh[23], _ln[23], GetC(h0_467, "x", ref _ic479[151]), Add(GetC(h0_467, "y", ref _ic479[152]), ((V)(9D))), ((V)(0D)), ((V)(0D)), ((V)(0D)));
Call(addHoops_183, V.Undef);
cam_139 = (ToNum(GetC(h0_467, "y", ref _ic479[153])) - (VH_137 * AT_25));
Call(newMarker_187, V.Undef);
Call(view_195, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
{ V _t480 = ctx_130;
if (_t480.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t480));
{ V _t481 = Get(_t480, "bg");
bg_131 = _t481; }
{ V _t482 = Get(_t480, "fg");
fg_132 = _t482; }
{ V _t483 = Get(_t480, "W");
W_133 = _t483; }
{ V _t484 = Get(_t480, "H");
H_134 = _t484; } }
s_135 = Min((ToNum(H_134) / VIEW_24), (ToNum(W_133) / 400D));
LW_136 = (ToNum(W_133) / s_135);
VH_137 = (ToNum(H_134) / s_135);
X_138 = Fn((V _arrowThis492, int _argc485, V x_491, V _a488, V _a489, V _a490, V[] _rest486) => {
return ((V)((ToNum(x_491) * s_135)));
}, 1, "", true);
cam_139 = 0D;
Yy_140 = Fn((V _arrowThis500, int _argc493, V y_499, V _a496, V _a497, V _a498, V[] _rest494) => {
return ((V)(((ToNum(y_499) - cam_139) * s_135)));
}, 1, "", true);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], ((V)((-20D))), ((V)((-20D))), Add(W_133, ((V)(40D))), Add(H_134, ((V)(40D))), ((V)("url(#ygSky)"))), bg_131);
CT_141 = 720D;
clouds_142 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
{
foreach (V _k501 in new JsIter(Arr(((V)(0D)), ((V)(CT_141))))) {
V y0_502 = default;
y0_502 = _k501;
InvokeC(Arr(Arr(((V)(0.14)), ((V)(40D)), ((V)(0.9))), Arr(((V)(0.72)), ((V)(150D)), ((V)(0.7))), Arr(((V)(0.4)), ((V)(300D)), ((V)(0.8))), Arr(((V)(0.86)), ((V)(420D)), ((V)(0.6))), Arr(((V)(0.22)), ((V)(540D)), ((V)(0.75))), Arr(((V)(0.6)), ((V)(640D)), ((V)(0.55)))), "forEach", ref _mc533[59], Fn((V _arrowThis516, int _argc503, V _a505, V _a506, V _a507, V _a508, V[] _rest504) => {
MC[] _mc532 = _mc;
V c_517 = default;
V x_511 = default;
V y_513 = default;
V k_515 = default;
{ V _t509 = ListOf(_a505);
{ V _t510 = GetIdx(_t509, 0D);
x_511 = _t510; }
{ V _t512 = GetIdx(_t509, 1D);
y_513 = _t512; }
{ V _t514 = GetIdx(_t509, 2D);
k_515 = _t514; }
}
c_517 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(x_511) * ToNum(W_133)))))).S(" ").V(Add(y0_502, y_513)).S(") scale(").V(k_515).S(")").End())), ((V)(0.85))), clouds_142);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _mc532[58], Fn((V _arrowThis531, int _argc518, V _a520, V _a521, V _a522, V _a523, V[] _rest519) => {
V a_526 = default;
V bb_528 = default;
V r_530 = default;
{ V _t524 = ListOf(_a520);
{ V _t525 = GetIdx(_t524, 0D);
a_526 = _t525; }
{ V _t527 = GetIdx(_t524, 1D);
bb_528 = _t527; }
{ V _t529 = GetIdx(_t524, 2D);
r_530 = _t529; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[26], _ln[26], a_526, bb_528, r_530, ((V)("#ffffff"))), c_517);
}, 1, "", true));
return default;
}, 1, "", true));
}
}
yard_143 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
InvokeC(Arr(Arr(((V)((ToNum(W_133) * 0.22))), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#d9826a"))), Arr(((V)((ToNum(W_133) * 0.78))), ((V)(0.85)), ((V)("#e9e0f2")), ((V)("#9a86c4")))), "forEach", ref _mc533[61], Fn((V _arrowThis549, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
MC[] _mc562 = _mc;
double w_550 = 0;
double h_551 = 0;
double rh_552 = 0;
double y_553 = 0;
V x_542 = default;
V k_544 = default;
V wall_546 = default;
V roof_548 = default;
{ V _t540 = ListOf(_a536);
{ V _t541 = GetIdx(_t540, 0D);
x_542 = _t541; }
{ V _t543 = GetIdx(_t540, 1D);
k_544 = _t543; }
{ V _t545 = GetIdx(_t540, 2D);
wall_546 = _t545; }
{ V _t547 = GetIdx(_t540, 3D);
roof_548 = _t547; }
}
w_550 = (150D * ToNum(k_544));
h_551 = (62D * ToNum(k_544));
rh_552 = (44D * ToNum(k_544));
y_553 = (-30D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[27], _ln[27], Call(r2_21, V.Undef, ((V)((ToNum(x_542) - (w_550 / 2D))))), Call(r2_21, V.Undef, ((V)((y_553 - h_551)))), Call(r2_21, V.Undef, ((V)(w_550))), Call(r2_21, V.Undef, ((V)((h_551 + 30D)))), wall_546), yard_143);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_542) - (w_550 / 2D)) - (10D * ToNum(k_544))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_553 - h_551))))).S("L").V(Call(r2_21, V.Undef, x_542)).S(" ").V(Call(r2_21, V.Undef, ((V)(((y_553 - h_551) - rh_552))))).S("L").V(Call(r2_21, V.Undef, Add(Add(x_542, ((V)((w_550 / 2D)))), ((V)((10D * ToNum(k_544))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_553 - h_551))))).S("Z").End())), roof_548), yard_143);
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc562[60], Fn((V _arrowThis561, int _argc554, V q_560, V _a557, V _a558, V _a559, V[] _rest555) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[29], _ln[29], Call(r2_21, V.Undef, ((V)((ToNum(Add(x_542, ((V)((ToNum(q_560) * w_550))))) - (12D * ToNum(k_544)))))), Call(r2_21, V.Undef, ((V)(((y_553 - h_551) + (16D * ToNum(k_544)))))), Call(r2_21, V.Undef, ((V)((24D * ToNum(k_544))))), Call(r2_21, V.Undef, ((V)((20D * ToNum(k_544))))), ((V)(2D)), ((V)("#cfe6f7")), ((V)("#ffffff")), ((V)(2D))), yard_143);
}, 1, "", true));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.04)), ((V)(1D))), Arr(((V)(0.36)), ((V)(0.8))), Arr(((V)(0.5)), ((V)(1.1))), Arr(((V)(0.62)), ((V)(0.75))), Arr(((V)(0.96)), ((V)(1D)))), "forEach", ref _mc533[63], Fn((V _arrowThis574, int _argc563, V _a565, V _a566, V _a567, V _a568, V[] _rest564) => {
MC[] _mc590 = _mc;
V t_575 = default;
V x_571 = default;
V k_573 = default;
{ V _t569 = ListOf(_a565);
{ V _t570 = GetIdx(_t569, 0D);
x_571 = _t570; }
{ V _t572 = GetIdx(_t569, 1D);
k_573 = _t572; }
}
t_575 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(x_571) * ToNum(W_133)))))).S(" -4) scale(").V(k_573).S(")").End()))), yard_143);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[31], _ln[31], ((V)((-4D))), ((V)((-38D))), ((V)(8D)), ((V)(40D)), ((V)(3D)), ((V)("#8a5a34"))), t_575);
InvokeC(Arr(Arr(((V)((-15D))), ((V)((-48D))), ((V)(19D))), Arr(((V)(13D)), ((V)((-50D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-68D))), ((V)(23D))), Arr(((V)((-4D))), ((V)((-44D))), ((V)(17D)))), "forEach", ref _mc590[62], Fn((V _arrowThis589, int _argc576, V _a578, V _a579, V _a580, V _a581, V[] _rest577) => {
V a_584 = default;
V bb_586 = default;
V r_588 = default;
{ V _t582 = ListOf(_a578);
{ V _t583 = GetIdx(_t582, 0D);
a_584 = _t583; }
{ V _t585 = GetIdx(_t582, 1D);
bb_586 = _t585; }
{ V _t587 = GetIdx(_t582, 2D);
r_588 = _t587; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[32], _ln[32], a_584, bb_586, r_588, ((V)("#57a854"))), t_575);
}, 1, "", true));
return default;
}, 1, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[33], _ln[33], ((V)((-10D))), ((V)((-28D))), Add(W_133, ((V)(20D))), ((V)(6D)), ((V)("#f3e8da"))), yard_143);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[34], _ln[34], ((V)((-10D))), ((V)((-12D))), Add(W_133, ((V)(20D))), ((V)(6D)), ((V)("#f3e8da"))), yard_143);
{
JsStrBuf d_591 = null;
d_591 = JsStrBuf.Local("");
{
double x_592 = 0;
x_592 = (-6D);
while (true) {
if (!(Lt(((V)(x_592)), Add(W_133, ((V)(10D)))))) break;
d_591.S("M").N(x_592).S(" 2V-32L").N((x_592 + 6D)).S(" -38L").N((x_592 + 12D)).S(" -32V2Z");
x_592 = (x_592 + 18D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], ((V)(d_591.Str)), ((V)("#fff8ee")), ((V)("#e2cfb8")), ((V)(1D))), yard_143);
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[36], _ln[36], ((V)((-20D))), ((V)(0D)), Add(W_133, ((V)(40D))), ((V)(260D)), ((V)("url(#ygGrass)"))), yard_143);
{
double sd_594 = 0;
V rnd_595 = default;
sd_594 = 7D;
rnd_595 = Fn((V _arrowThis602, int _argc596, V _a598, V _a599, V _a600, V _a601, V[] _rest597) => {
return ((V)(((sd_594 = (((sd_594 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
{
double i_603 = 0;
i_603 = 0D;
while (true) {
if (!((i_603 < 16D))) break;
double x_605 = 0;
double y_606 = 0;
V c_607 = default;
x_605 = (ToNum(Call(rnd_595, V.Undef)) * ToNum(W_133));
y_606 = (14D + (ToNum(Call(rnd_595, V.Undef)) * 70D));
c_607 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_603 % 4D));
{
double j_608 = 0;
j_608 = 0D;
while (true) {
if (!((j_608 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[37], _ln[37], Call(r2_21, V.Undef, ((V)((x_605 + (FdLibm.Cos((j_608 * 1.2566)) * 2.8))))), Call(r2_21, V.Undef, ((V)((y_606 + (FdLibm.Sin((j_608 * 1.2566)) * 2.8))))), ((V)(2D)), c_607), yard_143);
j_608++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], Call(r2_21, V.Undef, ((V)(x_605))), Call(r2_21, V.Undef, ((V)(y_606))), ((V)(1.4)), ((V)("#ffb84a"))), yard_143);
i_603++;
}
}
}
hoopsB_144 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
tgt_145 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_131);
shK_146 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[39], _ln[39], ((V)(26D)), ((V)(5D)), ((V)("#3a2a55")), ((V)(0.18))), bg_131);
slotA_147 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
hoopsF_148 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
slotB_149 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
coinsL_150 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_132);
tSh_151 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[40], _ln[40], ((V)(1.3)), ((V)(0.7)), ((V)(0.13)), ((V)("#3d1268")), ((V)(0.18))), tgt_145);
tRed_152 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, tgt_145);
tGold_153 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[41], _ln[41], ((V)("hidden"))), tgt_145);
InvokeC(Arr(Arr(tRed_152, ((V)("#e8332e"))), Arr(tGold_153, ((V)("#ffb800")))), "forEach", ref _mc533[65], Fn((V _arrowThis621, int _argc610, V _a612, V _a613, V _a614, V _a615, V[] _rest611) => {
MC[] _mc634 = _mc;
V g_618 = default;
V red_620 = default;
{ V _t616 = ListOf(_a612);
{ V _t617 = GetIdx(_t616, 0D);
g_618 = _t617; }
{ V _t619 = GetIdx(_t616, 1D);
red_620 = _t619; }
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[42], _ln[42], ((V)(1D)), red_620, ((V)("#3d1268")), ((V)(0.14))), g_618);
InvokeC(Arr(Arr(((V)(0.74)), ((V)("#ffffff"))), Arr(((V)(0.48)), red_620), Arr(((V)(0.22)), ((V)("#ffffff"))), Arr(((V)(0.1)), red_620)), "forEach", ref _mc634[64], Fn((V _arrowThis633, int _argc622, V _a624, V _a625, V _a626, V _a627, V[] _rest623) => {
V q_630 = default;
V c_632 = default;
{ V _t628 = ListOf(_a624);
{ V _t629 = GetIdx(_t628, 0D);
q_630 = _t629; }
{ V _t631 = GetIdx(_t628, 1D);
c_632 = _t631; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[43], _ln[43], q_630, c_632), g_618);
}, 1, "", true));
return default;
}, 1, "", true));
ballB_154 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_149);
ballS_155 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotB_149);
R0_156 = (RB_26 * s_135);
ballIn_157 = slotB_149;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[44], _ln[44], Call(r2_21, V.Undef, ((V)(R0_156))), ((V)("url(#ygBall)"))), ballB_154);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[45], _ln[45], Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_156 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_156 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_154);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_156))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_156)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_156))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_156)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_156) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_156 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_155);
me_158 = InvokeC(ctx_130, "creature", ref _mc533[66], GetC(ctx_130, "playerKey", ref _ic635[154]), Lit(ref _sh[47], _ln[47], ((V)(0D))));
KXc_159 = ((LW_136 / 2D) + 150D);
KSZ_160 = 118D;
hoops_161 = V.Undef;
made_162 = V.Undef;
cur_163 = V.Undef;
coins_164 = V.Undef;
fly_165 = V.Undef;
climbed_166 = V.Undef;
swishes_167 = V.Undef;
dead_168 = V.Undef;
touched_169 = V.Undef;
t_170 = V.Undef;
cheerT_171 = V.Undef;
launched_172 = V.Undef;
acc_173 = V.Undef;
b_174 = V.Undef;
mk_175 = V.Undef;
settled_176 = V.Undef;
fly2_177 = Arr();
live_178 = (false ? V.True : V.False);
mkHoop_181 = Fn((V _arrowThis645, int _argc636, V x_642, V y_643, V vx_644, V _a641, V[] _rest637) => {
V o_646 = default;
o_646 = Lit(ref _sh[48], _ln[48], x_642, y_643, vx_644, ((V)(0D)));
Call(drawHoop_180, V.Undef, o_646);
return o_646;
return default;
}, 3, "", true);
dropHoop_182 = Fn((V _arrowThis654, int _argc647, V o_653, V _a650, V _a651, V _a652, V[] _rest648) => {
MC[] _mc656 = _mc;
IC[] _ic655 = _ic;
InvokeC(GetC(o_653, "gB", ref _ic655[155]), "remove", ref _mc656[67]);
InvokeC(GetC(o_653, "gF", ref _ic655[156]), "remove", ref _mc656[68]);
return default;
}, 1, "", true);
next_184 = Fn((V _arrowThis663, int _argc657, V _a659, V _a660, V _a661, V _a662, V[] _rest658) => {
MC[] _mc683 = _mc;
return InvokeC(InvokeC(hoops_161, "filter", ref _mc683[69], Fn((V _arrowThis681, int _argc674, V o_680, V _a677, V _a678, V _a679, V[] _rest675) => {
IC[] _ic682 = _ic;
return (LtN(GetC(o_680, "y", ref _ic682[159]), (ToNum(GetC(cur_163, "y", ref _ic682[160])) - 5D)) ? V.True : V.False);
}, 1, "", true)), "reduce", ref _mc683[70], Fn((V _arrowThis672, int _argc664, V a_670, V o_671, V _a668, V _a669, V[] _rest665) => {
IC[] _ic673 = _ic;
return ((!(Truthy(a_670)) || Gt(GetC(o_671, "y", ref _ic673[157]), GetC(a_670, "y", ref _ic673[158]))) ? o_671 : a_670);
}, 2, "", true), V.Null);
}, 0, "", true);
range_185 = FnTup((V _arrowThis690, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
double c_691 = 0;
c_691 = (LW_136 / 2D);
return new Tup(((V)(Max((RR_27 + 14D), (c_691 - 250D)))), ((V)(Min(((LW_136 - RR_27) - 14D), (c_691 + 250D)))));
return default;
}, 0, "", true);
speed_186 = Fn((V _arrowThis698, int _argc692, V _a694, V _a695, V _a696, V _a697, V[] _rest693) => {
return ((V)(Min(420D, (190D + (9D * ToNum(climbed_166))))));
}, 0, "", true);
api_197 = NewObj(10).Put("start", Fn((V _self699, int _argc700, V _a702, V _a703, V _a704, V _a705, V[] _rest701) => {
MC[] _mc706 = _mc;
if (_self699.IsNullish) _self699 = GlobalV;
live_178 = (true ? V.True : V.False);
Call(reset_196, V.Undef);
Call(pill_188, V.Undef);
InvokeC(ctx_130, "hint", ref _mc706[71], ((V)("Tap anywhere to stop the target in the hoop!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self707, int _argc708, V dt_714, V _a711, V _a712, V _a713, V[] _rest709) => {
IC[] _ic715 = _ic;
if (_self707.IsNullish) _self707 = GlobalV;
t_170 = Add(t_170, dt_714);
if (Truthy(live_178)) {
OpSetC(mk_175, "t", 0, dt_714, ref _ic715[161]);
{
foreach (V _k716 in new JsIter(hoops_161)) {
V o_717 = default;
o_717 = _k716;
SetC(o_717, "sway", ((V)(Max(0D, (ToNum(GetC(o_717, "sway", ref _ic715[162])) - (ToNum(dt_714) * 2D))))), ref _ic715[163]);
if (Truthy(GetC(o_717, "vx", ref _ic715[164]))) {
V lo_718 = default;
V hi_719 = default;
OpSetC(o_717, "x", 0, ((V)((ToNum(GetC(o_717, "vx", ref _ic715[165])) * ToNum(dt_714)))), ref _ic715[166]);
{ Tup _t720 = CallT(range_185, V.Undef).Listed();
lo_718 = _t720.Get(0);
hi_719 = _t720.Get(1);
}
if (Lt(GetC(o_717, "x", ref _ic715[167]), lo_718)) {
SetC(o_717, "x", lo_718, ref _ic715[168]);
SetC(o_717, "vx", ((V)(System.Math.Abs(ToNum(GetC(o_717, "vx", ref _ic715[169]))))), ref _ic715[170]);
}
if (Gt(GetC(o_717, "x", ref _ic715[171]), hi_719)) {
SetC(o_717, "x", hi_719, ref _ic715[172]);
SetC(o_717, "vx", ((V)((-System.Math.Abs(ToNum(GetC(o_717, "vx", ref _ic715[173])))))), ref _ic715[174]);
}
}
}
}
if ((!(Truthy(GetC(mk_175, "stop", ref _ic715[175]))) && !(Truthy(dead_168)))) {
V lo_721 = default;
V hi_722 = default;
{ Tup _t723 = CallT(range_185, V.Undef).Listed();
lo_721 = _t723.Get(0);
hi_722 = _t723.Get(1);
}
OpSetC(mk_175, "x", 0, ((V)(((ToNum(GetC(mk_175, "dir", ref _ic715[176])) * ToNum(Call(speed_186, V.Undef))) * ToNum(dt_714)))), ref _ic715[177]);
if (Lt(GetC(mk_175, "x", ref _ic715[178]), lo_721)) {
SetC(mk_175, "x", lo_721, ref _ic715[179]);
SetC(mk_175, "dir", ((V)(1D)), ref _ic715[180]);
}
if (Gt(GetC(mk_175, "x", ref _ic715[181]), hi_722)) {
SetC(mk_175, "x", hi_722, ref _ic715[182]);
SetC(mk_175, "dir", ((V)((-1D))), ref _ic715[183]);
}
}
if (Truthy(fly_165)) {
acc_173 = Add(acc_173, dt_714);
while (Truthy((((GeN(acc_173, (1D / 240D)) ? V.True : V.False) is var _t724 && !Truthy(_t724) ? _t724 : fly_165) is var _t725 && !Truthy(_t725) ? _t725 : (!(Truthy(dead_168)) ? V.True : V.False)))) {
acc_173 = ((V)((ToNum(acc_173) - (1D / 240D))));
Call(step_191, V.Undef, ((V)((1D / 240D))));
}
} else {
if (!(Truthy(dead_168))) {
SetC(b_174, "x", GetC(cur_163, "x", ref _ic715[184]), ref _ic715[185]);
SetC(b_174, "y", Add(GetC(cur_163, "y", ref _ic715[186]), ((V)(9D))), ref _ic715[187]);
}
}
if (!(Truthy(dead_168))) {
cam_139 = (cam_139 + (((ToNum(GetC(cur_163, "y", ref _ic715[188])) - (VH_137 * AT_25)) - cam_139) * Min(1D, (ToNum(dt_714) * 3.5))));
} else {
if (LtN(GetC(b_174, "y", ref _ic715[189]), ((cam_139 + VH_137) + 200D))) {
OpSetC(b_174, "vy", 0, ((V)((G_28 * ToNum(dt_714)))), ref _ic715[190]);
OpSetC(b_174, "y", 0, ((V)((ToNum(GetC(b_174, "vy", ref _ic715[191])) * ToNum(dt_714)))), ref _ic715[192]);
OpSetC(b_174, "x", 0, ((V)((ToNum(GetC(b_174, "vx", ref _ic715[193])) * ToNum(dt_714)))), ref _ic715[194]);
}
}
}
Call(view_195, V.Undef, dt_714);
return default;
}, 1, "update", false)).Put("down", down_190).Put("key", Fn((V _self726, int _argc727, V k_733, V dn_734, V _a731, V _a732, V[] _rest728) => {
if (_self726.IsNullish) _self726 = GlobalV;
if ((SEqS(k_733, " ") || SEqS(k_733, "Enter"))) {
if (Truthy(dn_734)) {
Call(down_190, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self735, int _argc736, V _a738, V _a739, V _a740, V _a741, V[] _rest737) => {
if (_self735.IsNullish) _self735 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self742, int _argc743, V _a745, V _a746, V _a747, V _a748, V[] _rest744) => {
if (_self742.IsNullish) _self742 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self749, int _argc750, V _a752, V _a753, V _a754, V _a755, V[] _rest751) => {
MC[] _mc766 = _mc;
if (_self749.IsNullish) _self749 = GlobalV;
InvokeC(fly2_177, "forEach", ref _mc766[73], Fn((V _arrowThis763, int _argc756, V p_762, V _a759, V _a760, V _a761, V[] _rest757) => {
MC[] _mc765 = _mc;
IC[] _ic764 = _ic;
return InvokeC(GetC(p_762, "g", ref _ic764[195]), "remove", ref _mc765[72]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis773, int _argc767, V _a769, V _a770, V _a771, V _a772, V[] _rest768) => {
IC[] _ic775 = _ic;
V o_774 = default;
o_774 = Call(next_184, V.Undef);
return Lit(ref _sh[52], _ln[52], climbed_166, coins_164, swishes_167, dead_168, fly_165, Lit(ref _sh[49], _ln[49], GetC(mk_175, "x", ref _ic775[196]), GetC(mk_175, "dir", ref _ic775[197]), GetC(mk_175, "stop", ref _ic775[198])), Call(speed_186, V.Undef), Call(range_185, V.Undef), (Truthy(o_774) ? Lit(ref _sh[50], _ln[50], GetC(o_774, "x", ref _ic775[199]), GetC(o_774, "y", ref _ic775[200]), GetC(o_774, "vx", ref _ic775[201])) : V.Null), Lit(ref _sh[51], _ln[51], GetC(b_174, "x", ref _ic775[202]), GetC(b_174, "y", ref _ic775[203])), ((V)(cam_139)));
return default;
}, 0, "_st", true)).Put("_T", Fn((V _arrowThis783, int _argc776, V tx_782, V _a779, V _a780, V _a781, V[] _rest777) => {
IC[] _ic787 = _ic;
V o_784 = default;
double top_785 = 0;
double vy_786 = 0;
o_784 = Call(next_184, V.Undef);
if (!(Truthy(o_784))) {
return ((V)(0D));
}
top_785 = (Min(ToNum(GetC(b_174, "y", ref _ic787[204])), ToNum(GetC(o_784, "y", ref _ic787[205]))) - APEX_30);
vy_786 = (-System.Math.Sqrt(((2D * G_28) * (ToNum(GetC(b_174, "y", ref _ic787[206])) - top_785))));
return ((V)((((-vy_786) / G_28) + System.Math.Sqrt(((2D * (ToNum(GetC(o_784, "y", ref _ic787[207])) - top_785)) / G_28)))));
return default;
}, 1, "_T", true)).Put("_tap", Fn((V _arrowThis794, int _argc788, V _a790, V _a791, V _a792, V _a793, V[] _rest789) => {
return Call(down_190, V.Undef);
}, 0, "_tap", true)).V;
Call(reset_196, V.Undef);
return api_197;
return default;
}, 1, "make", false)).V);
L_37 = GetC(YG_16, "GAMES", ref _ic40[208]);
at_38 = InvokeC(L_37, "findIndex", ref _mc795[75], Fn((V _arrowThis803, int _argc796, V x_802, V _a799, V _a800, V _a801, V[] _rest797) => {
IC[] _ic804 = _ic;
return (SEqS(GetC(x_802, "id", ref _ic804[209]), "climb") ? V.True : V.False);
}, 1, "", true));
af_39 = InvokeC(L_37, "findIndex", ref _mc795[76], Fn((V _arrowThis812, int _argc805, V x_811, V _a808, V _a809, V _a810, V[] _rest806) => {
IC[] _ic813 = _ic;
return (SEqS(GetC(x_811, "id", ref _ic813[210]), "dunk") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_38, Add(af_39, ((V)(1D)))) && GeN(af_39, 0D))) {
InvokeC(L_37, "splice", ref _mc795[78], Add(af_39, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_37, "splice", ref _mc795[77], at_38, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
