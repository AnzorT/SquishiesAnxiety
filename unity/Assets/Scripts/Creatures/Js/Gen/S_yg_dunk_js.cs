// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:101), called directly
        static double H525(double n_526) { return ((n_526 < 3D) ? 1D : 2D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(469);
_mc = NewMC(113);
_sh = new Shape[84];
_ln = new string[][] {
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "lift", "sq", "pitch", "ly", "lx", "open", "smile", "hap", "noArm" },
new string[] { "i", "k", "x", "y", "RR", "front", "gold", "face", "T", "top", "bot", "pole", "scored", "touched", "sway" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "font-family", "font-weight", "font-size", "text-anchor", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "font-family", "font-weight", "font-size", "text-anchor", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "fill-opacity", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width" },
new string[] { "d", "transform", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-opacity", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "v", "life", "g" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "g", "sx", "sy", "tx", "ty", "t", "d", "v" },
new string[] { "title", "sub", "delay" },
new string[] { "v", "life" },
new string[] { "v", "life" },
new string[] { "armL", "armR", "lift", "sq", "tilt", "lean" },
new string[] { "armL", "armR", "wide", "open" },
new string[] { "armL", "armR", "hap", "smile", "open", "blush", "pitch", "ly", "lx" },
new string[] { "sq", "pitch", "ly", "lx", "frown", "teary", "earL", "earR", "armL", "armR", "lean", "tilt" },
new string[] { "x", "y", "vy", "kx", "vx", "rot", "free", "lock", "lockT", "dead" },
new string[] { "x", "hop", "st", "t", "ph", "big", "dir", "run" },
new string[] { "x", "y", "t" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "g", "k", "tw" },
new string[] { "transform", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill", "opacity" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "stroke", "stroke-width", "fill" },
new string[] { "d", "stroke", "stroke-width", "fill", "stroke-linecap" },
new string[] { "fill", "stroke-width", "opacity" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "visibility" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "cy", "r", "fill" },
new string[] { "r", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "yaw" },
new string[] { "x", "y", "vx", "vy", "lock" },
new string[] { "y", "k" },
new string[] { "phase", "made", "coins", "mult", "smooth", "dead", "won", "hoop", "b", "o", "under", "kid", "cam" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc1287 = _mc;
IC[] _ic44 = _ic;
V YG_16 = default;
V S_17 = default;
V cl_18 = default;
V lerp_19 = default;
V SM_20 = default;
V r2_21 = default;
V SFX_22 = default;
V ICON_23 = default;
double GROUND_24 = 0;
double RB_25 = 0;
double RR_26 = 0;
double BIG_27 = 0;
double REAL_28 = 0;
double FACE_29 = 0;
double LAST_30 = 0;
double GRAV_31 = 0;
double KICK_32 = 0;
double KX_33 = 0;
double RU_34 = 0;
double FOOT_35 = 0;
double COIN_36 = 0;
V WIND_37 = default;
V rand_38 = default;
V LS_39 = default;
V K_40 = default;
V L_41 = default;
V at_42 = default;
V af_43 = default;
YG_16 = GetC(GV("window", ref _ic44[0]), "YardGames", ref _ic44[1]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic44[2]))))) {
return Call(GV("setTimeout", ref _ic44[3]), V.Undef, go_8, ((V)(30D)));
}
{ V _t45 = YG_16;
if (_t45.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t45));
{ V _t46 = Get(_t45, "S");
S_17 = _t46; }
{ V _t47 = Get(_t45, "cl");
cl_18 = _t47; }
{ V _t48 = Get(_t45, "lerp");
lerp_19 = _t48; }
{ V _t49 = Get(_t45, "SM");
SM_20 = _t49; }
{ V _t50 = Get(_t45, "r2");
r2_21 = _t50; }
{ V _t51 = Get(_t45, "SFX");
SFX_22 = _t51; } }
ICON_23 = ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"62\" width=\"120\" height=\"22\" fill=\"#9fdc6e\"/><rect y=\"70\" width=\"120\" height=\"14\" fill=\"#e7dfd2\"/>").S("<path d=\"M86 74V30\" stroke=\"#3a3340\" stroke-width=\"4\"/><rect x=\"74\" y=\"70\" width=\"22\" height=\"7\" rx=\"3\" fill=\"#2c3e5c\"/><path d=\"M72 36L86 34M72 46L86 44\" stroke=\"#3a3340\" stroke-width=\"2\"/><rect x=\"69\" y=\"22\" width=\"4\" height=\"30\" rx=\"2\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"1.5\"/>").S("<path d=\"M50 38A13 3 0 0 1 68 38\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"2.4\"/><path d=\"M50 38L54 50M56 38L57 50M62 38L61 50M68 38L64 50M53 44H65\" stroke=\"#ffffff\" stroke-width=\"1.2\"/><path d=\"M50 38A13 3 0 0 0 68 38\" fill=\"none\" stroke=\"#f07a2e\" stroke-width=\"2.8\"/>").S("<path d=\"M14 60Q20 24 28 56Q34 30 42 50Q48 18 58 30\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"1 5\" stroke-linecap=\"round\"/><circle cx=\"59\" cy=\"29\" r=\"6\" fill=\"#f07a2e\"/><path d=\"M53 29H65M59 23V35\" stroke=\"#7a3410\" stroke-width=\"1\"/>").S("<circle cx=\"20\" cy=\"16\" r=\"5\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"1.4\"/><circle cx=\"31\" cy=\"11\" r=\"4\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"1.2\"/></svg>").End()));
GROUND_24 = 278D;
RB_25 = 11D;
RR_26 = 21D;
BIG_27 = 2.3;
REAL_28 = 14D;
FACE_29 = 20D;
LAST_30 = 998D;
GRAV_31 = 690D;
KICK_32 = 255D;
KX_33 = (-68D);
RU_34 = 0.74;
FOOT_35 = 93D;
COIN_36 = 2D;
WIND_37 = Arr(((V)(0.12)), ((V)(0.2)), ((V)(0.41)));
rand_38 = Fn((V _arrowThis60, int _argc52, V a_58, V b_59, V _a56, V _a57, V[] _rest53) => {
MC[] _mc62 = _mc;
IC[] _ic61 = _ic;
return Add(a_58, ((V)((ToNum(InvokeC(GV("Math", ref _ic61[4]), "random", ref _mc62[0])) * (ToNum(b_59) - ToNum(a_58))))));
}, 2, "", true);
LS_39 = ((V)("yardgames.dunk"));
K_40 = GetC(YG_16, "POSTER_KIT", ref _ic44[5]);
if (Truthy(K_40)) {
SetC(SetC(YG_16, "POSTER", (GetC(YG_16, "POSTER", ref _ic44[9]) is var _t138 && Truthy(_t138) ? _t138 : NewObj(0).V), ref _ic44[10]), "dunk", Fn((V _arrowThis71, int _argc63, V u_69, V c_70, V _a67, V _a68, V[] _rest64) => {
MC[] _mc110 = _mc;
IC[] _ic97 = _ic;
V f_72 = default;
V lg_73 = default;
V rg_74 = default;
V rays_75 = default;
V spark_76 = default;
V cloud_77 = default;
V logo_78 = default;
V stk_79 = default;
V wrapL_80 = default;
V backdrop_81 = default;
V L_82 = default;
V defs_83 = default;
JsStrBuf b_84 = null;
JsStrBuf net_85 = null;
{ V _t86 = K_40;
if (_t86.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t86));
{ V _t87 = Get(_t86, "f");
f_72 = _t87; }
{ V _t88 = Get(_t86, "lg");
lg_73 = _t88; }
{ V _t89 = Get(_t86, "rg");
rg_74 = _t89; }
{ V _t90 = Get(_t86, "rays");
rays_75 = _t90; }
{ V _t91 = Get(_t86, "spark");
spark_76 = _t91; }
{ V _t92 = Get(_t86, "cloud");
cloud_77 = _t92; }
{ V _t93 = Get(_t86, "logo");
logo_78 = _t93; }
{ V _t94 = Get(_t86, "stk");
stk_79 = _t94; }
{ V _t95 = Get(_t86, "wrapL");
wrapL_80 = _t95; }
{ V _t96 = Get(_t86, "backdrop");
backdrop_81 = _t96; } }
L_82 = Call(logo_78, V.Undef, u_69, Arr(((V)("BOUNCE DUNK"))), ((V)(214D)), ((V)(66D)), Lit(ref _sh[0], _ln[0], ((V)(50D)), ((V)("#ffe36e")), ((V)("#ff7a2a")), ((V)("#fff8d8")), ((V)("#5a1e3c")), ((V)("#34102a")), ((V)((-4D)))));
defs_83 = Add(Add(Add(Add(Add(GetC(L_82, "defs", ref _ic97[6]), Call(lg_73, V.Undef, ((V)(JsStrBuf.Begin().V(u_69).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#4fb8ff"))), Arr(((V)(0.55)), ((V)("#a9e0ff"))), Arr(((V)(1D)), ((V)("#fff1d2")))))), Call(lg_73, V.Undef, ((V)(JsStrBuf.Begin().V(u_69).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(lg_73, V.Undef, ((V)(JsStrBuf.Begin().V(u_69).S("ct").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#efe8dc"))), Arr(((V)(1D)), ((V)("#d6ccbb")))))), Call(rg_74, V.Undef, ((V)(JsStrBuf.Begin().V(u_69).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f")))))), Call(rg_74, V.Undef, ((V)(JsStrBuf.Begin().V(u_69).S("sun").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fffbe0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#fff0a0")), ((V)(0.4))), Arr(((V)(1D)), ((V)("#fff0a0")), ((V)(0D))))));
b_84 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_69).S("sk)\"/>").V(Call(rays_75, V.Undef, ((V)(300D)), ((V)(96D)), ((V)(22D)), ((V)("#ffffff")), ((V)(0.12)))).S("<circle cx=\"300\" cy=\"96\" r=\"130\" fill=\"url(#").V(u_69).S("sun)\"/>").End());
b_84.V(Add(Add(Add(Call(cloud_77, V.Undef, ((V)(80D)), ((V)(128D)), ((V)(0.7)), ((V)(0.85))), Call(cloud_77, V.Undef, ((V)(420D)), ((V)(60D)), ((V)(0.6)), ((V)(0.8)))), Call(cloud_77, V.Undef, ((V)(640D)), ((V)(120D)), ((V)(0.8)), ((V)(0.85)))), Call(backdrop_81, V.Undef, ((V)(262D)), Arr(((V)("#57a854")), ((V)("#7cc46a"))), ((V)(1D)))));
b_84.S("<rect y=\"262\" width=\"780\" height=\"98\" fill=\"url(#").V(u_69).S("gr)\"/><rect y=\"314\" width=\"780\" height=\"46\" fill=\"url(#").V(u_69).S("ct)\"/><rect y=\"314\" width=\"780\" height=\"3\" fill=\"#cbbfab\"/><path d=\"M150 317L136 360M420 317L406 360M690 317L676 360\" stroke=\"#c9bda9\" stroke-width=\"2\"/>");
b_84.S("<ellipse cx=\"350\" cy=\"340\" rx=\"60\" ry=\"6\" fill=\"#5a3a20\" opacity=\"0.18\"/><path d=\"M372 214L322 322\" stroke=\"#4a4452\" stroke-width=\"7\" stroke-linecap=\"round\"/><rect x=\"364\" y=\"108\" width=\"12\" height=\"224\" fill=\"#3a3340\"/><rect x=\"366\" y=\"108\" width=\"3\" height=\"224\" fill=\"#ffffff\" opacity=\"0.2\"/>").S("<rect x=\"300\" y=\"318\" width=\"96\" height=\"22\" rx=\"8\" fill=\"#2c3e5c\"/><rect x=\"305\" y=\"321\" width=\"86\" height=\"7\" rx=\"3\" fill=\"#3f5a82\"/><circle cx=\"314\" cy=\"338\" r=\"6\" fill=\"#1d2a40\"/><circle cx=\"382\" cy=\"338\" r=\"6\" fill=\"#1d2a40\"/>").S("<text x=\"348\" y=\"336\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"14\" text-anchor=\"middle\" fill=\"#ffffff\">1</text>").S("<path d=\"M334 120L370 114M334 150L370 144\" stroke=\"#3a3340\" stroke-width=\"5\" stroke-linecap=\"round\"/><rect x=\"314\" y=\"96\" width=\"14\" height=\"104\" rx=\"6\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"3\"/><rect x=\"314\" y=\"150\" width=\"5\" height=\"30\" fill=\"#e8473a\"/>").S("<rect x=\"300\" y=\"162\" width=\"16\" height=\"7\" fill=\"#3a3340\"/>");
b_84.S("<path d=\"M206 166A50 12 0 0 1 306 166\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_84.S("<path d=\"M128 214Q140 60 172 206Q196 30 226 150Q246 56 256 120\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
InvokeC(Arr(Arr(((V)(172D)), ((V)(206D))), Arr(((V)(226D)), ((V)(150D)))), "forEach", ref _mc110[1], Fn((V _arrowThis109, int _argc98, V _a100, V _a101, V _a102, V _a103, V[] _rest99) => {
V x_106 = default;
V y_108 = default;
{ V _t104 = ListOf(_a100);
{ V _t105 = GetIdx(_t104, 0D);
x_106 = _t105; }
{ V _t107 = GetIdx(_t104, 1D);
y_108 = _t107; }
}
b_84.S("<path d=\"M").N((ToNum(x_106) - 12D)).S(" ").V(Add(y_108, ((V)(6D)))).S("L").N((ToNum(x_106) - 20D)).S(" ").V(Add(y_108, ((V)(12D)))).S("M").V(x_106).S(" ").V(Add(y_108, ((V)(9D)))).S("V").V(Add(y_108, ((V)(19D)))).S("M").V(Add(x_106, ((V)(12D)))).S(" ").V(Add(y_108, ((V)(6D)))).S("L").V(Add(x_106, ((V)(20D)))).S(" ").V(Add(y_108, ((V)(12D)))).S("\" stroke=\"#ffffff\" stroke-width=\"3.5\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
return default;
}, 1, "", true));
b_84.S("<path d=\"M248 92V112M262 86V110M276 92V112\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\" opacity=\"0.75\"/><g transform=\"translate(260 140) rotate(18)\"><circle r=\"21\" fill=\"url(#").V(u_69).S("bl)\"/><path d=\"M-21 0H21M0 -21V21M-15 -15Q0 0 -15 15M15 -15Q0 0 15 15\" stroke=\"#6e2c0c\" stroke-width=\"2.2\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-7\" cy=\"-9\" rx=\"7\" ry=\"4.5\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30 -7 -9)\"/></g>");
net_85 = JsStrBuf.Local("");
{
double i_111 = 0;
i_111 = 0D;
while (true) {
if (!((i_111 <= 8D))) break;
double a_113 = 0;
double x0_114 = 0;
double y0_115 = 0;
double x1_116 = 0;
double y1_117 = 0;
a_113 = ((System.Math.PI * i_111) / 8D);
x0_114 = (256D - (FdLibm.Cos(a_113) * 50D));
y0_115 = (166D + (FdLibm.Sin(a_113) * 12D));
x1_116 = (256D - (FdLibm.Cos(a_113) * 28D));
y1_117 = (220D + (FdLibm.Sin(a_113) * 6D));
net_85.S("M").V(Call(f_72, V.Undef, ((V)(x0_114)))).S(" ").V(Call(f_72, V.Undef, ((V)(y0_115)))).S("L").V(Call(f_72, V.Undef, ((V)(x1_116)))).S(" ").V(Call(f_72, V.Undef, ((V)(y1_117))));
i_111++;
}
}
{
double k_118 = 0;
k_118 = 1D;
while (true) {
if (!((k_118 <= 2D))) break;
double rr_120 = 0;
double yy_121 = 0;
rr_120 = (50D - (k_118 * 8D));
yy_121 = (166D + (k_118 * 18D));
net_85.S("M").V(Call(f_72, V.Undef, ((V)((256D - rr_120))))).S(" ").N(yy_121).S("Q256 ").V(Call(f_72, V.Undef, ((V)((yy_121 + 12D))))).S(" ").V(Call(f_72, V.Undef, ((V)((256D + rr_120))))).S(" ").N(yy_121);
k_118++;
}
}
b_84.S("<path d=\"").S(net_85.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.95\"/><path d=\"M206 166A50 12 0 0 0 306 166\" fill=\"none\" stroke=\"#f27a2c\" stroke-width=\"8\" stroke-linecap=\"round\"/>");
InvokeC(Arr(Arr(((V)(196D)), ((V)(236D)), ((V)(13D)), ((V)((-14D)))), Arr(((V)(236D)), ((V)(262D)), ((V)(11D)), ((V)(10D))), Arr(((V)(300D)), ((V)(236D)), ((V)(12D)), ((V)(20D))), Arr(((V)(178D)), ((V)(206D)), ((V)(9D)), ((V)((-8D))))), "forEach", ref _mc110[2], Fn((V _arrowThis137, int _argc122, V _a124, V _a125, V _a126, V _a127, V[] _rest123) => {
V x_130 = default;
V y_132 = default;
V r_134 = default;
V rot_136 = default;
{ V _t128 = ListOf(_a124);
{ V _t129 = GetIdx(_t128, 0D);
x_130 = _t129; }
{ V _t131 = GetIdx(_t128, 1D);
y_132 = _t131; }
{ V _t133 = GetIdx(_t128, 2D);
r_134 = _t133; }
{ V _t135 = GetIdx(_t128, 3D);
rot_136 = _t135; }
}
b_84.S("<g transform=\"translate(").V(x_130).S(" ").V(y_132).S(") rotate(").V(rot_136).S(")\"><circle r=\"").V(r_134).S("\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"2.6\"/><circle r=\"").V(Call(f_72, V.Undef, ((V)((ToNum(r_134) * 0.6))))).S("\" fill=\"none\" stroke=\"#f2b42a\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(f_72, V.Undef, ((V)(((-ToNum(r_134)) * 0.32))))).S("\" cy=\"").V(Call(f_72, V.Undef, ((V)(((-ToNum(r_134)) * 0.36))))).S("\" rx=\"").V(Call(f_72, V.Undef, ((V)((ToNum(r_134) * 0.3))))).S("\" ry=\"").V(Call(f_72, V.Undef, ((V)((ToNum(r_134) * 0.18))))).S("\" fill=\"#ffffff\" opacity=\"0.6\"/></g>");
return default;
}, 1, "", true));
b_84.S("<text x=\"336\" y=\"262\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"22\" text-anchor=\"middle\" fill=\"#ffe36e\" stroke=\"#5a1e3c\" stroke-width=\"6\" stroke-linejoin=\"round\" paint-order=\"stroke fill\" transform=\"rotate(8 336 262)\">+2</text>");
b_84.S("<ellipse cx=\"118\" cy=\"334\" rx=\"58\" ry=\"10\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_79, V.Undef, u_69, GetC(c_70, "src", ref _ic97[7]), ((V)(118D)), ((V)(338D)), ((V)(150D)), ((V)((-3D))), (false ? V.True : V.False), Lit(ref _sh[1], _ln[1], ((V)(152D)), ((V)(128D)), ((V)(4D)), ((V)((-0.06))), ((V)(1.1)), ((V)((-0.9))), ((V)(0.6)), ((V)(0.6)), ((V)(0.6)), ((V)(1D)), ((V)(1D)))));
b_84.V(Add(Add(Call(spark_76, V.Undef, ((V)(206D)), ((V)(112D)), ((V)(8D)), ((V)("#fff6c8"))), Call(spark_76, V.Undef, ((V)(320D)), ((V)(78D)), ((V)(6D)), ((V)("#ffffff")))), Call(spark_76, V.Undef, ((V)(186D)), ((V)(160D)), ((V)(5D)), ((V)("#ffffff")))));
return Call(wrapL_80, V.Undef, u_69, defs_83, ((V)(JsStrBuf.Begin().S(b_84.Str).V(GetC(L_82, "body", ref _ic97[8])).End())));
return default;
}, 2, "", true), ref _ic44[11]);
}
InvokeC(YG_16, "add", ref _mc1287[108], NewObj(10).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self139, int _argc140, V ctx_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc1035 = _mc;
IC[] _ic850 = _ic;
V bg_147 = default;
V fg_148 = default;
V W_149 = default;
V H_150 = default;
double s_151 = 0;
double LW_152 = 0;
double LEAD_153 = 0;
double HZ_154 = 0;
double CY_155 = 0;
V df_156 = default;
V rows_157 = default;
V row_158 = default;
V cloud_159 = default;
V house_160 = default;
V tree_161 = default;
double FT_162 = 0;
double JT_163 = 0;
V hoopsB_164 = default;
V glow_165 = default;
V shK_166 = default;
V shB_167 = default;
V trailP_168 = default;
V slotA_169 = default;
V hoopsF_170 = default;
V slotB_171 = default;
V crownG_172 = default;
V coinsL_173 = default;
V ballB_174 = default;
V ballS_175 = default;
double R0_176 = 0;
V me_177 = default;
V start0_178 = default;
V b_179 = default;
V phase_180 = default;
V cam_181 = default;
V hoops_182 = default;
V coins_183 = default;
V smooth_184 = default;
V mult_185 = default;
V made_186 = default;
V real_187 = default;
V facing_188 = default;
V dead_189 = default;
V won_190 = default;
V tapped_191 = default;
V t_192 = default;
V trail_193 = default;
V trailT_194 = default;
V flapT_195 = default;
V denyT_196 = default;
V told_197 = default;
V kid_198 = default;
V wind_199 = default;
V spd_200 = default;
V dribU_201 = default;
V live_202 = default;
V crown_203 = default;
V bestRun_204 = default;
V ballIn_205 = default;
double lastTm_206 = 0;
V settled_207 = default;
V fly_208 = default;
V size_209 = default;
V multOf_210 = default;
V target_211 = default;
V X_212 = default;
V mkHoop_213 = default;
V nextHoop_214 = default;
V more_215 = default;
V sign_216 = default;
V @base_217 = default;
V drawHoop_218 = default;
V netD_219 = default;
V dropHoop_220 = default;
V pill_221 = default;
V pillXY_222 = default;
V speedFor_223 = default;
V step_224 = default;
V hit_225 = default;
V breakStreak_226 = default;
V scored_227 = default;
V spawnCoins_228 = default;
V react_229 = default;
V finish_230 = default;
V die_231 = default;
V champion_232 = default;
V rigAt_233 = default;
V dribble_234 = default;
V spotX_235 = default;
V updKid_236 = default;
V poseKid_237 = default;
V view_238 = default;
V reset_239 = default;
V down_240 = default;
V api_241 = default;
if (_self139.IsNullish) _self139 = GlobalV;
mkHoop_213 = Fn((V _self242, int _argc243, V i_249, V x_250, V y_251, V _a248, V[] _rest244) => {
IC[] _ic258 = _ic;
V k_252 = default;
double R_253 = 0;
V front_254 = default;
V face_255 = default;
double T_256 = 0;
V o_257 = default;
if (_self242.IsNullish) _self242 = GlobalV;
k_252 = Call(size_209, V.Undef, i_249);
R_253 = (RR_26 * ToNum(k_252));
front_254 = (GeN(i_249, FACE_29) ? V.True : V.False);
face_255 = Add(Add(x_250, ((V)(R_253))), ((V)(Min((7D * ToNum(k_252)), 8D))));
T_256 = (5D * ToNum(k_252));
o_257 = Lit(ref _sh[2], _ln[2], i_249, k_252, x_250, y_251, ((V)(R_253)), front_254, (SEqN(i_249, LAST_30) ? V.True : V.False), face_255, ((V)(T_256)), ((V)((ToNum(y_251) - (41D * ToNum(k_252))))), Add(y_251, ((V)((7D * ToNum(k_252))))), (Truthy(front_254) ? x_250 : Add(Add(face_255, ((V)(T_256))), ((V)((26D * ToNum(k_252)))))), (false ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)));
SetC(o_257, "end", (Truthy(front_254) ? Add(x_250, ((V)(R_253))) : Add(face_255, ((V)(T_256)))), ref _ic258[12]);
SetC(o_257, "left", ((V)((Truthy(front_254) ? (ToNum(x_250) - (41D * ToNum(k_252))) : (ToNum(x_250) - R_253)))), ref _ic258[13]);
SetC(o_257, "right", (Truthy(front_254) ? Add(x_250, ((V)((41D * ToNum(k_252))))) : Add(GetC(o_257, "pole", ref _ic258[14]), ((V)((16D * ToNum(k_252)))))), ref _ic258[15]);
Call(drawHoop_218, V.Undef, o_257);
return o_257;
return default;
}, 3, "mkHoop", false);
nextHoop_214 = Fn((V _self259, int _argc260, V p_266, V _a263, V _a264, V _a265, V[] _rest261) => {
IC[] _ic272 = _ic;
V i_267 = default;
V k_268 = default;
double f_269 = 0;
double v_270 = 0;
double x_271 = 0;
if (_self259.IsNullish) _self259 = GlobalV;
if (!(Truthy(p_266))) {
return Call(mkHoop_213, V.Undef, start0_178, Call(cl_18, V.Undef, ((V)(((LW_152 * (1D - LEAD_153)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_267 = Add(GetC(p_266, "i", ref _ic272[16]), ((V)(1D)));
k_268 = Call(size_209, V.Undef, i_267);
f_269 = Min(1D, (ToNum(i_267) / REAL_28));
v_270 = (55D + (25D * f_269));
x_271 = ((ToNum(Add(GetC(p_266, "end", ref _ic272[17]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_269)) + (RR_26 * ToNum(k_268)));
return Call(mkHoop_213, V.Undef, i_267, ((V)(x_271)), (SEqN(i_267, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_266, "y", ref _ic272[18]), Call(rand_38, V.Undef, ((V)((-v_270))), ((V)(v_270)))), ((V)(Max(84D, ((41D * ToNum(k_268)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_215 = Fn((V _self273, int _argc274, V _a276, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc282 = _mc;
IC[] _ic281 = _ic;
V l_280 = default;
if (_self273.IsNullish) _self273 = GlobalV;
l_280 = GetIdx(hoops_182, (ToNum(GetLen(hoops_182)) - 1D));
if (LtN(GetC(l_280, "i", ref _ic281[19]), LAST_30)) {
PushC(hoops_182, ref _mc282[3], Call(nextHoop_214, V.Undef, l_280));
}
return default;
}, 0, "more", false);
sign_216 = Fn((V _self283, int _argc284, V g_290, V txt_291, V x_292, V y_293, V[] _rest285) => {
IC[] _ic297 = _ic;
double w_296 = 0;
V fill_294 = default;
V ink_295 = default;
if (_self283.IsNullish) _self283 = GlobalV;
fill_294 = (_argc284 > 4 ? _rest285[0] : V.Undef);
ink_295 = (_argc284 > 5 ? _rest285[1] : V.Undef);
w_296 = ((ToNum(GetLen(txt_291)) * 6.2) + 12D);
x_292 = Add(x_292, ((V)(((w_296 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], Call(r2_21, V.Undef, ((V)((ToNum(x_292) - (w_296 / 2D))))), Call(r2_21, V.Undef, ((V)((ToNum(y_293) - 8D)))), Call(r2_21, V.Undef, ((V)(w_296))), ((V)(16D)), ((V)(8D)), fill_294, ((V)("#3d1268")), ((V)(1.5))), g_290);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[4], _ln[4], Call(r2_21, V.Undef, x_292), Call(r2_21, V.Undef, Add(y_293, ((V)(4D)))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), ((V)(11D)), ((V)("middle")), ink_295), g_290), "textContent", txt_291, ref _ic297[20]);
return default;
}, 6, "sign", false);
@base_217 = Fn((V _self298, int _argc299, V g_305, V o_306, V b0_307, V gy_308, V[] _rest300) => {
MC[] _mc321 = _mc;
IC[] _ic312 = _ic;
double fz_311 = 0;
V bw_309 = default;
V bh_310 = default;
if (_self298.IsNullish) _self298 = GlobalV;
bw_309 = (_argc299 > 4 ? _rest300[0] : V.Undef);
bh_310 = (_argc299 > 5 ? _rest300[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, b0_307), Call(r2_21, V.Undef, ((V)((ToNum(gy_308) - ToNum(bh_310))))), Call(r2_21, V.Undef, bw_309), Call(r2_21, V.Undef, bh_310), Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_310) / 2D), 5D)))), ((V)((Truthy(GetC(o_306, "gold", ref _ic312[21])) ? "#c98a00" : "#2c3e5c")))), g_305);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(b0_307, ((V)(2D)))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_308) - ToNum(bh_310)) + 1.5)))), Call(r2_21, V.Undef, ((V)((ToNum(bw_309) - 4D)))), Call(r2_21, V.Undef, ((V)((ToNum(bh_310) * 0.35)))), ((V)(2D)), ((V)((Truthy(GetC(o_306, "gold", ref _ic312[22])) ? "#ffd84a" : "#3f5a82")))), g_305);
InvokeC(Arr(Add(b0_307, ((V)(7D))), ((V)((ToNum(Add(b0_307, bw_309)) - 7D)))), "forEach", ref _mc321[4], Fn((V _arrowThis320, int _argc313, V wx_319, V _a316, V _a317, V _a318, V[] _rest314) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, wx_319), Call(r2_21, V.Undef, ((V)((ToNum(gy_308) - 1.5)))), ((V)(3.2)), ((V)("#1d2a40"))), g_305);
}, 1, "", true));
fz_311 = Min((ToNum(bh_310) * 0.78), 9D);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, Add(b0_307, ((V)((ToNum(bw_309) / 2D))))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_308) - (ToNum(bh_310) * 0.42)) + (fz_311 * 0.36))))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), Call(r2_21, V.Undef, ((V)(fz_311))), ((V)("middle")), ((V)((Truthy(GetC(o_306, "gold", ref _ic312[24])) ? "#4a2f00" : "#ffffff")))), g_305), "textContent", ((V)(ToStrS(Add(GetC(o_306, "i", ref _ic312[23]), ((V)(1D)))))), ref _ic312[25]);
return default;
}, 6, "base", false);
drawHoop_218 = Fn((V _self322, int _argc323, V o_329, V _a326, V _a327, V _a328, V[] _rest324) => {
MC[] _mc367 = _mc;
IC[] _ic337 = _ic;
V g_330 = default;
V k_331 = default;
double gy_332 = 0;
double sk_333 = 0;
V L_334 = default;
V ry_335 = default;
V f_336 = default;
if (_self322.IsNullish) _self322 = GlobalV;
g_330 = SetC(o_329, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_164), ref _ic337[26]);
k_331 = GetC(o_329, "k", ref _ic337[27]);
gy_332 = GROUND_24;
sk_333 = System.Math.Sqrt(ToNum(k_331));
L_334 = Fn((V _arrowThis345, int _argc338, V x_344, V _a341, V _a342, V _a343, V[] _rest339) => {
IC[] _ic346 = _ic;
return ((V)((ToNum(x_344) - ToNum(GetC(o_329, "x", ref _ic346[28])))));
}, 1, "", true);
if (!(Truthy(GetC(o_329, "front", ref _ic337[29])))) {
V px_347 = default;
double pw_348 = 0;
double armY_349 = 0;
V bx_350 = default;
double bw_351 = 0;
double bh_352 = 0;
double b0_353 = 0;
double ph_354 = 0;
V x0_355 = default;
V w_356 = default;
V y0_357 = default;
double h_358 = 0;
px_347 = Call(L_334, V.Undef, GetC(o_329, "pole", ref _ic337[30]));
pw_348 = (3D + (1.6 * ToNum(k_331)));
armY_349 = (ToNum(GetC(o_329, "y", ref _ic337[31])) - (19D * ToNum(k_331)));
bx_350 = Call(L_334, V.Undef, Add(GetC(o_329, "face", ref _ic337[32]), GetC(o_329, "T", ref _ic337[33])));
bw_351 = (40D * ToNum(k_331));
bh_352 = (11D * sk_333);
b0_353 = (ToNum(px_347) - (bw_351 * 0.62));
ph_354 = (((gy_332 - armY_349) + (10D * ToNum(k_331))) - (bh_352 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[9], _ln[9], Call(r2_21, V.Undef, ((V)((ToNum(px_347) - (bw_351 * 0.12))))), ((V)((gy_332 + 3D))), Call(r2_21, V.Undef, ((V)((bw_351 * 0.6)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_330);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_347)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_332 - bh_352) - (34D * ToNum(k_331))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_353 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_332 - (bh_352 * 0.6)))))).End())), ((V)("#4a4452")), Call(r2_21, V.Undef, ((V)((pw_348 * 0.55)))), ((V)("round"))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[11], _ln[11], Call(r2_21, V.Undef, ((V)((ToNum(px_347) - (pw_348 / 2D))))), Call(r2_21, V.Undef, ((V)((armY_349 - (10D * ToNum(k_331)))))), Call(r2_21, V.Undef, ((V)(pw_348))), Call(r2_21, V.Undef, ((V)(ph_354))), ((V)("#3a3340"))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], Call(r2_21, V.Undef, ((V)(((ToNum(px_347) - (pw_348 / 2D)) + (pw_348 * 0.15))))), Call(r2_21, V.Undef, ((V)((armY_349 - (10D * ToNum(k_331)))))), Call(r2_21, V.Undef, ((V)((pw_348 * 0.22)))), Call(r2_21, V.Undef, ((V)(ph_354))), ((V)("#ffffff")), ((V)(0.18))), g_330);
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _mc367[5], Fn((V _arrowThis366, int _argc359, V dy_365, V _a362, V _a363, V _a364, V[] _rest360) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, bx_350)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_349 + (ToNum(dy_365) * ToNum(k_331))))))).S("L").V(Call(r2_21, V.Undef, px_347)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_349 + ((ToNum(dy_365) - 3D) * ToNum(k_331))))))).End())), ((V)("#3a3340")), Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (2.2 * sk_333))))), ((V)("round"))), g_330);
}, 1, "", true));
Call(@base_217, V.Undef, g_330, o_329, ((V)(b0_353)), ((V)(gy_332)), ((V)(bw_351)), ((V)(bh_352)));
if (SEqN(GetC(o_329, "i", ref _ic337[34]), REAL_28)) {
Call(sign_216, V.Undef, g_330, ((V)("Real size!")), px_347, ((V)(((gy_332 - bh_352) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_355 = Call(L_334, V.Undef, GetC(o_329, "face", ref _ic337[35]));
w_356 = GetC(o_329, "T", ref _ic337[36]);
y0_357 = GetC(o_329, "top", ref _ic337[37]);
h_358 = (ToNum(GetC(o_329, "bot", ref _ic337[38])) - ToNum(GetC(o_329, "top", ref _ic337[39])));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[14], _ln[14], Call(r2_21, V.Undef, GetC(o_329, "RR", ref _ic337[40])), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "y", ref _ic337[41])) - (1.5 * ToNum(k_331)))))), Call(r2_21, V.Undef, ((V)(((ToNum(x0_355) - ToNum(GetC(o_329, "RR", ref _ic337[42]))) + (1D / s_151))))), Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_331))))), ((V)("#3a3340"))), g_330);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[15], _ln[15], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "RR", ref _ic337[43])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_329, "y", ref _ic337[44]))).S("L").V(Call(r2_21, V.Undef, Add(x0_355, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_329, "y", ref _ic337[45]), ((V)((6D * ToNum(k_331))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_355, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_329, "y", ref _ic337[46]), ((V)((3D * ToNum(k_331))))))).S("Z").End())), ((V)("#3a3340"))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[16], _ln[16], Call(r2_21, V.Undef, x0_355), Call(r2_21, V.Undef, y0_357), Call(r2_21, V.Undef, w_356), Call(r2_21, V.Undef, ((V)(h_358))), Call(r2_21, V.Undef, ((V)(Min((ToNum(w_356) / 2D), 2.5)))), ((V)("#f7fbff")), ((V)("#e8473a")), Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.4 * sk_333)))))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], Call(r2_21, V.Undef, x0_355), Call(r2_21, V.Undef, Add(y0_357, ((V)((h_358 * 0.52))))), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(w_356) * 0.35))))), Call(r2_21, V.Undef, ((V)((h_358 * 0.3)))), ((V)("#e8473a"))), g_330);
} else {
double pw_368 = 0;
double bw_369 = 0;
double bh_370 = 0;
V py_371 = default;
double ph_372 = 0;
V lw_373 = default;
V ink_374 = default;
pw_368 = (3D + (1.6 * ToNum(k_331)));
bw_369 = (34D * ToNum(k_331));
bh_370 = (11D * sk_333);
py_371 = Add(GetC(o_329, "top", ref _ic337[47]), ((V)((20D * ToNum(k_331)))));
ph_372 = ((gy_332 - ToNum(py_371)) - (bh_370 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)((gy_332 + 3D))), Call(r2_21, V.Undef, ((V)((bw_369 * 0.75)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, ((V)(((-pw_368) / 2D)))), Call(r2_21, V.Undef, py_371), Call(r2_21, V.Undef, ((V)(pw_368))), Call(r2_21, V.Undef, ((V)(ph_372))), ((V)((Truthy(GetC(o_329, "gold", ref _ic337[48])) ? "#b98a1a" : "#3a3340")))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[20], _ln[20], Call(r2_21, V.Undef, ((V)((((-pw_368) / 2D) + (pw_368 * 0.15))))), Call(r2_21, V.Undef, py_371), Call(r2_21, V.Undef, ((V)((pw_368 * 0.22)))), Call(r2_21, V.Undef, ((V)(ph_372))), ((V)("#ffffff")), ((V)(0.18))), g_330);
Call(@base_217, V.Undef, g_330, o_329, ((V)(((-bw_369) / 2D))), ((V)(gy_332)), ((V)(bw_369)), ((V)(bh_370)));
if (SEqN(GetC(o_329, "i", ref _ic337[49]), FACE_29)) {
Call(sign_216, V.Undef, g_330, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_332 - bh_370) - 18D))), ((V)("#ff8fb8")), ((V)("#3d1268")));
}
if (Truthy(GetC(o_329, "gold", ref _ic337[50]))) {
Call(sign_216, V.Undef, g_330, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_332 - bh_370) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_373 = Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (2.2 * sk_333)))));
ink_374 = ((V)((Truthy(GetC(o_329, "gold", ref _ic337[51])) ? "#b97a00" : "#e8473a")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_331))))), Call(r2_21, V.Undef, GetC(o_329, "top", ref _ic337[52])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_331))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "bot", ref _ic337[53])) - ToNum(GetC(o_329, "top", ref _ic337[54])))))), ((V)(3D)), ((V)((Truthy(GetC(o_329, "gold", ref _ic337[55])) ? "url(#dkGold)" : "#f7fbff"))), ((V)((Truthy(GetC(o_329, "gold", ref _ic337[56])) ? 1D : 0.94))), ink_374, lw_373), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_331))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "y", ref _ic337[57])) - (20D * ToNum(k_331)))))), Call(r2_21, V.Undef, ((V)((26D * ToNum(k_331))))), Call(r2_21, V.Undef, ((V)((19D * ToNum(k_331))))), ((V)("none")), ink_374, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.6 * sk_333)))))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_331))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "y", ref _ic337[58])) - (4D * ToNum(k_331)))))), Call(r2_21, V.Undef, ((V)((10D * ToNum(k_331))))), Call(r2_21, V.Undef, ((V)((4D * ToNum(k_331))))), ((V)("#3a3340"))), g_330);
if (Truthy(GetC(o_329, "gold", ref _ic337[59]))) {
V y_375 = default;
V tr_376 = default;
y_375 = GetC(o_329, "top", ref _ic337[60]);
tr_376 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[24], _ln[24], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_375)).S(")").End()))), g_330);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], ((V)((-9D))), ((V)((-5D))), ((V)(18D)), ((V)(5D)), ((V)(1.5)), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4))), tr_376);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], ((V)((-2D))), ((V)((-11D))), ((V)(4D)), ((V)(6D)), ((V)("#ffd84a"))), tr_376);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[27], _ln[27], ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4))), tr_376);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc367[6], Fn((V _arrowThis384, int _argc377, V sd_383, V _a380, V _a381, V _a382, V[] _rest378) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[28], _ln[28], ((V)((ToNum(sd_383) * 12D))), ((V)((-21D))), ((V)(4D)), ((V)("none")), ((V)("#b97a00")), ((V)(1.4))), tr_376);
}, 1, "", true));
{
double i_385 = 0;
i_385 = 0D;
while (true) {
if (!((i_385 < 5D))) break;
double a_387 = 0;
double x_388 = 0;
double yy_389 = 0;
a_387 = (i_385 * 1.26);
x_388 = (FdLibm.Cos(a_387) * 48D);
yy_389 = (10D + (FdLibm.Sin(a_387) * 30D));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_388)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_389)))).S(")").End())), ((V)("#fff6a8"))), tr_376);
i_385++;
}
}
}
}
ry_335 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_329, "RR", ref _ic337[61])) * 0.24))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_329, "RR", ref _ic337[62]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_329, "y", ref _ic337[63]))).S("A").V(Call(r2_21, V.Undef, GetC(o_329, "RR", ref _ic337[64]))).S(" ").V(ry_335).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_329, "RR", ref _ic337[65]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_329, "y", ref _ic337[66]))).End())), ((V)("none")), ((V)((Truthy(GetC(o_329, "gold", ref _ic337[67])) ? "#c99512" : "#c85a1c"))), Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (ToNum(GetC(o_329, "RR", ref _ic337[68])) * 0.16))))), ((V)("round"))), g_330);
f_336 = SetC(o_329, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_170), ref _ic337[69]);
SetC(o_329, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], Call(netD_219, V.Undef, o_329), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(GetC(o_329, "RR", ref _ic337[70])) * 0.06))))), ((V)("round"))), f_336), ref _ic337[71]);
SetC(o_329, "netSw", ((V)(0D)), ref _ic337[72]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_329, "RR", ref _ic337[73]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_329, "y", ref _ic337[74]))).S("A").V(Call(r2_21, V.Undef, GetC(o_329, "RR", ref _ic337[75]))).S(" ").V(ry_335).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_329, "RR", ref _ic337[76]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_329, "y", ref _ic337[77]))).End())), ((V)("none")), ((V)((Truthy(GetC(o_329, "gold", ref _ic337[78])) ? "#ffd23a" : "#f07a2e"))), Call(r2_21, V.Undef, ((V)(Max((2.5 / s_151), (ToNum(GetC(o_329, "RR", ref _ic337[79])) * 0.18))))), ((V)("round"))), f_336);
return default;
}, 1, "drawHoop", false);
netD_219 = Fn((V _self390, int _argc391, V o_397, V _a394, V _a395, V _a396, V[] _rest392) => {
IC[] _ic404 = _ic;
V R_398 = default;
V y_399 = default;
V sw_400 = default;
double d_401 = 0;
double bw_402 = 0;
JsStrBuf p_403 = null;
if (_self390.IsNullish) _self390 = GlobalV;
R_398 = GetC(o_397, "RR", ref _ic404[80]);
y_399 = GetC(o_397, "y", ref _ic404[81]);
sw_400 = GetC(o_397, "sway", ref _ic404[82]);
d_401 = ((ToNum(R_398) * 1.15) * (1D + (ToNum(sw_400) * 0.25)));
bw_402 = ((ToNum(R_398) * 0.58) * (1D - (ToNum(sw_400) * 0.15)));
p_403 = JsStrBuf.Local("");
{
double i_405 = 0;
i_405 = 0D;
while (true) {
if (!((i_405 <= 6D))) break;
double u_407 = 0;
u_407 = (i_405 / 6D);
p_403.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_398)) + ((2D * ToNum(R_398)) * u_407)))))).S(" ").V(Call(r2_21, V.Undef, y_399)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_402) + ((2D * bw_402) * u_407)) + ((ToNum(sw_400) * ToNum(R_398)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_399, ((V)(d_401)))));
i_405++;
}
}
{
double j_408 = 0;
j_408 = 1D;
while (true) {
if (!((j_408 <= 2D))) break;
double f_410 = 0;
V w_411 = default;
f_410 = (j_408 / 3D);
w_411 = Call(lerp_19, V.Undef, R_398, ((V)(bw_402)), ((V)(f_410)));
p_403.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_411)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_399, ((V)((d_401 * f_410)))))).S("L").V(Call(r2_21, V.Undef, w_411)).S(" ").V(Call(r2_21, V.Undef, Add(y_399, ((V)((d_401 * f_410))))));
j_408++;
}
}
return ((V)(p_403.Str));
return default;
}, 1, "netD", false);
dropHoop_220 = Fn((V _self412, int _argc413, V o_419, V _a416, V _a417, V _a418, V[] _rest414) => {
MC[] _mc421 = _mc;
IC[] _ic420 = _ic;
if (_self412.IsNullish) _self412 = GlobalV;
InvokeC(GetC(o_419, "gB", ref _ic420[83]), "remove", ref _mc421[7]);
InvokeC(GetC(o_419, "gF", ref _ic420[84]), "remove", ref _mc421[8]);
return default;
}, 1, "dropHoop", false);
pill_221 = Fn((V _self422, int _argc423, V _a425, V _a426, V _a427, V _a428, V[] _rest424) => {
MC[] _mc431 = _mc;
IC[] _ic430 = _ic;
V o_429 = default;
if (_self422.IsNullish) _self422 = GlobalV;
o_429 = Call(target_211, V.Undef);
InvokeC(ctx_146, "timer", ref _mc431[9], ((V)(JsStrBuf.Begin().S((GtN(mult_185, 1D) ? "\u00d72 \u00b7 " : "")).S("Hoop ").V((Truthy(o_429) ? Add(GetC(o_429, "i", ref _ic430[85]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())));
return default;
}, 0, "pill", false);
pillXY_222 = FnTup((V _self432, int _argc433, V _a435, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc444 = _mc;
IC[] _ic443 = _ic;
if (_self432.IsNullish) _self432 = GlobalV;
try {
V st_439 = default;
V p_440 = default;
V r_441 = default;
V R_442 = default;
st_439 = GetC(fg_148, "parentNode", ref _ic443[86]);
p_440 = InvokeC(st_439, "querySelector", ref _mc444[10], ((V)(".yg-score")));
r_441 = (p_440 is var _t445 && !Truthy(_t445) ? _t445 : InvokeC(p_440, "getBoundingClientRect", ref _mc444[11]));
R_442 = InvokeC(st_439, "getBoundingClientRect", ref _mc444[12]);
if (Truthy(((r_441 is var _t446 && !Truthy(_t446) ? _t446 : (GtN(GetC(r_441, "width", ref _ic443[87]), 0D) ? V.True : V.False)) is var _t447 && !Truthy(_t447) ? _t447 : (GtN(GetC(R_442, "width", ref _ic443[88]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_441, "left", ref _ic443[89]), ((V)((ToNum(GetC(r_441, "width", ref _ic443[90])) / 2D))))) - ToNum(GetC(R_442, "left", ref _ic443[91]))) / ToNum(GetC(R_442, "width", ref _ic443[92]))) * ToNum(W_149)))), ((V)((((ToNum(Add(GetC(r_441, "top", ref _ic443[93]), ((V)((ToNum(GetC(r_441, "height", ref _ic443[94])) / 2D))))) - ToNum(GetC(R_442, "top", ref _ic443[95]))) / ToNum(GetC(R_442, "height", ref _ic443[96]))) * ToNum(H_150)))));
}
} catch (System.Exception _ex448) {
V e_449 = default;
e_449 = Caught(_ex448);

}
return new Tup(((V)((ToNum(W_149) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_224 = Fn((V _self450, int _argc451, V b_457, V hs_458, V h_459, V @base_460, V[] _rest452) => {
MC[] _mc467 = _mc;
IC[] _ic465 = _ic;
double r_462 = 0;
V py_463 = default;
double res_464 = 0;
V lv_461 = default;
if (_self450.IsNullish) _self450 = GlobalV;
lv_461 = (_argc451 > 4 ? _rest452[0] : V.Undef);
r_462 = RB_25;
py_463 = GetC(b_457, "y", ref _ic465[97]);
if (GtN(GetC(b_457, "free", ref _ic465[98]), 0D)) {
OpSetC(b_457, "free", 1, h_459, ref _ic465[99]);
if (LeN(GetC(b_457, "free", ref _ic465[100]), 0D)) {
SetC(b_457, "kx", ((V)((ToNum(GetC(b_457, "vx", ref _ic465[101])) - ToNum(@base_460)))), ref _ic465[102]);
}
} else {
OpSetC(b_457, "kx", 2, ((V)(Pow(0.1, ToNum(h_459)))), ref _ic465[103]);
SetC(b_457, "vx", (Truthy(GetC(b_457, "dead", ref _ic465[106])) ? ((V)((ToNum(GetC(b_457, "vx", ref _ic465[104])) * 0.995))) : Add(@base_460, GetC(b_457, "kx", ref _ic465[105]))), ref _ic465[107]);
}
SetC(b_457, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_457, "vy", ref _ic465[108]), ((V)((GRAV_31 * ToNum(h_459))))))))), ref _ic465[109]);
OpSetC(b_457, "x", 0, ((V)((ToNum(GetC(b_457, "vx", ref _ic465[110])) * ToNum(h_459)))), ref _ic465[111]);
OpSetC(b_457, "y", 0, ((V)((ToNum(GetC(b_457, "vy", ref _ic465[112])) * ToNum(h_459)))), ref _ic465[113]);
OpSetC(b_457, "rot", 0, ((V)(((ToNum(GetC(b_457, "vx", ref _ic465[114])) * ToNum(h_459)) / r_462))), ref _ic465[115]);
if (GtN(GetC(b_457, "y", ref _ic465[116]), (GROUND_24 - r_462))) {
SetC(b_457, "y", ((V)((GROUND_24 - r_462))), ref _ic465[117]);
if (GtN(GetC(b_457, "vy", ref _ic465[118]), 0D)) {
if (Truthy((lv_461 is var _t466 && !Truthy(_t466) ? _t466 : (GtN(GetC(b_457, "vy", ref _ic465[119]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _mc467[13]);
}
SetC(b_457, "vy", ((V)(((-ToNum(GetC(b_457, "vy", ref _ic465[120]))) * 0.5))), ref _ic465[121]);
}
}
if (LtN(GetC(b_457, "y", ref _ic465[122]), r_462)) {
SetC(b_457, "y", ((V)(r_462)), ref _ic465[123]);
SetC(b_457, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_457, "vy", ref _ic465[124]))) * 0.3))), ref _ic465[125]);
}
if ((GeN(GetC(b_457, "lock", ref _ic465[126]), 0D) && GtN(OpSetC(b_457, "lockT", 0, h_459, ref _ic465[127]), 3D))) {
SetC(b_457, "lock", ((V)((-1D))), ref _ic465[128]);
}
res_464 = 0D;
{
foreach (V _k468 in new JsIter(hs_458)) {
V o_469 = default;
o_469 = _k468;
JsStrBuf why_470 = null;
if ((GtN(Add(GetC(b_457, "x", ref _ic465[129]), ((V)(r_462))), ((ToNum(GetC(o_469, "x", ref _ic465[130])) - ToNum(GetC(o_469, "RR", ref _ic465[131]))) - 8D)) && Lt(((V)((ToNum(GetC(b_457, "x", ref _ic465[132])) - r_462))), Add(GetC(o_469, "end", ref _ic465[133]), ((V)(8D)))))) {
double rt_471 = 0;
rt_471 = (ToNum(GetC(o_469, "RR", ref _ic465[134])) * 0.09);
Call(hit_225, V.Undef, b_457, ((V)((ToNum(GetC(o_469, "x", ref _ic465[135])) - ToNum(GetC(o_469, "RR", ref _ic465[136]))))), GetC(o_469, "y", ref _ic465[137]), ((V)((ToNum(GetC(o_469, "x", ref _ic465[138])) - ToNum(GetC(o_469, "RR", ref _ic465[139]))))), GetC(o_469, "y", ref _ic465[140]), ((V)((r_462 + rt_471))), ((V)(0.55)), o_469, @base_460, lv_461, (false ? V.True : V.False));
Call(hit_225, V.Undef, b_457, Add(GetC(o_469, "x", ref _ic465[141]), GetC(o_469, "RR", ref _ic465[142])), GetC(o_469, "y", ref _ic465[143]), Add(GetC(o_469, "x", ref _ic465[144]), GetC(o_469, "RR", ref _ic465[145])), GetC(o_469, "y", ref _ic465[146]), ((V)((r_462 + rt_471))), ((V)(0.55)), o_469, @base_460, lv_461, (false ? V.True : V.False));
if (!(Truthy(GetC(o_469, "front", ref _ic465[147])))) {
Call(hit_225, V.Undef, b_457, GetC(o_469, "face", ref _ic465[148]), GetC(o_469, "top", ref _ic465[149]), Add(GetC(o_469, "face", ref _ic465[150]), GetC(o_469, "T", ref _ic465[151])), GetC(o_469, "bot", ref _ic465[152]), ((V)(r_462)), ((V)(0.5)), o_469, @base_460, lv_461, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_469, "scored", ref _ic465[153]) is var _t472 && Truthy(_t472) ? _t472 : GetC(b_457, "dead", ref _ic465[154])) is var _t473 && Truthy(_t473) ? _t473 : ((V)(res_464))))) {
continue;
}
if ((((Lt(py_463, GetC(o_469, "y", ref _ic465[155])) && Ge(GetC(b_457, "y", ref _ic465[156]), GetC(o_469, "y", ref _ic465[157]))) && GtN(GetC(b_457, "vy", ref _ic465[158]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_457, "x", ref _ic465[159])) - ToNum(GetC(o_469, "x", ref _ic465[160])))))), GetC(o_469, "RR", ref _ic465[161])))) {
SetC(o_469, "scored", (true ? V.True : V.False), ref _ic465[162]);
res_464 = 1D;
if (SEq(GetC(b_457, "lock", ref _ic465[163]), GetC(o_469, "i", ref _ic465[164]))) {
SetC(b_457, "lock", ((V)((-1D))), ref _ic465[165]);
}
if (Truthy(lv_461)) {
Call(scored_227, V.Undef, o_469);
}
continue;
}
why_470 = JsStrBuf.Local("");
if ((SEq(GetC(b_457, "lock", ref _ic465[166]), GetC(o_469, "i", ref _ic465[167])) && Gt(GetC(b_457, "y", ref _ic465[168]), Add(GetC(o_469, "y", ref _ic465[169]), ((V)(r_462)))))) {
why_470.Set((Truthy(GetC(o_469, "rim", ref _ic465[170])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_457, "y", ref _ic465[171])) - r_462))), GetC(o_469, "y", ref _ic465[172])) && GtN(GetC(b_457, "x", ref _ic465[173]), (ToNum(GetC(o_469, "x", ref _ic465[174])) - ToNum(GetC(o_469, "RR", ref _ic465[175])))))) {
why_470.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_457, "x", ref _ic465[176])) - r_462))), Add(GetC(o_469, "end", ref _ic465[177]), ((V)(2D))))) {
why_470.Set((Truthy(GetC(o_469, "front", ref _ic465[180])) ? "Too far!" : (Lt(GetC(b_457, "y", ref _ic465[178]), GetC(o_469, "top", ref _ic465[179])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_470.Str).Length != 0)) {
res_464 = (-1D);
if (Truthy(lv_461)) {
Call(die_231, V.Undef, o_469, ((V)(why_470.Str)));
}
}
}
}
return ((V)(res_464));
return default;
}, 5, "step", false);
hit_225 = Fn((V _self474, int _argc475, V b_481, V x0_482, V y0_483, V x1_484, V[] _rest476) => {
MC[] _mc502 = _mc;
IC[] _ic498 = _ic;
V cx_492 = default;
V cy_493 = default;
double nx_494 = 0;
double ny_495 = 0;
double d_496 = 0;
double vn_497 = 0;
V y1_485 = default;
V m_486 = default;
V e_487 = default;
V o_488 = default;
V @base_489 = default;
V lv_490 = default;
V board_491 = default;
if (_self474.IsNullish) _self474 = GlobalV;
y1_485 = (_argc475 > 4 ? _rest476[0] : V.Undef);
m_486 = (_argc475 > 5 ? _rest476[1] : V.Undef);
e_487 = (_argc475 > 6 ? _rest476[2] : V.Undef);
o_488 = (_argc475 > 7 ? _rest476[3] : V.Undef);
@base_489 = (_argc475 > 8 ? _rest476[4] : V.Undef);
lv_490 = (_argc475 > 9 ? _rest476[5] : V.Undef);
board_491 = (_argc475 > 10 ? _rest476[6] : V.Undef);
cx_492 = Call(cl_18, V.Undef, GetC(b_481, "x", ref _ic498[181]), x0_482, x1_484);
cy_493 = Call(cl_18, V.Undef, GetC(b_481, "y", ref _ic498[182]), y0_483, y1_485);
nx_494 = (ToNum(GetC(b_481, "x", ref _ic498[183])) - ToNum(cx_492));
ny_495 = (ToNum(GetC(b_481, "y", ref _ic498[184])) - ToNum(cy_493));
d_496 = Hypot(nx_494, ny_495);
if (Ge(((V)(d_496)), m_486)) {
return default;
}
if ((d_496 < 0.000001)) {
nx_494 = (-1D);
ny_495 = 0D;
SetC(b_481, "x", ((V)((ToNum(x0_482) - ToNum(m_486)))), ref _ic498[185]);
} else {
nx_494 = (nx_494 / d_496);
ny_495 = (ny_495 / d_496);
OpSetC(b_481, "x", 0, ((V)((nx_494 * (ToNum(m_486) - d_496)))), ref _ic498[186]);
OpSetC(b_481, "y", 0, ((V)((ny_495 * (ToNum(m_486) - d_496)))), ref _ic498[187]);
}
vn_497 = ((ToNum(GetC(b_481, "vx", ref _ic498[188])) * nx_494) + (ToNum(GetC(b_481, "vy", ref _ic498[189])) * ny_495));
if ((vn_497 >= 0D)) {
return default;
}
OpSetC(b_481, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_487)) * vn_497) * nx_494))), ref _ic498[190]);
OpSetC(b_481, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_487)) * vn_497) * ny_495))), ref _ic498[191]);
if (Truthy((board_491 is var _t499 && !Truthy(_t499) ? _t499 : ((nx_494 < (-0.7)) ? V.True : V.False)))) {
SetC(b_481, "free", ((V)(0.55)), ref _ic498[192]);
SetC(b_481, "vx", ((V)(Max(ToNum(GetC(b_481, "vx", ref _ic498[193])), (-75D)))), ref _ic498[194]);
}
if (GtN(GetC(b_481, "free", ref _ic498[195]), 0D)) {
SetC(b_481, "kx", ((V)(0D)), ref _ic498[196]);
} else {
SetC(b_481, "kx", ((V)((ToNum(GetC(b_481, "vx", ref _ic498[197])) - ToNum(@base_489)))), ref _ic498[198]);
}
SetC(o_488, "touched", (true ? V.True : V.False), ref _ic498[199]);
if (Truthy(board_491)) {
SetC(o_488, "board", (true ? V.True : V.False), ref _ic498[200]);
} else {
SetC(o_488, "rim", (true ? V.True : V.False), ref _ic498[201]);
}
if (!(Truthy(GetC(o_488, "scored", ref _ic498[202])))) {
if (!SEq(GetC(b_481, "lock", ref _ic498[203]), GetC(o_488, "i", ref _ic498[204]))) {
SetC(b_481, "lock", GetC(o_488, "i", ref _ic498[205]), ref _ic498[206]);
SetC(b_481, "lockT", ((V)(0D)), ref _ic498[207]);
}
if (Truthy((lv_490 is var _t500 && !Truthy(_t500) ? _t500 : (!(Truthy(GetC(o_488, "broke", ref _ic498[208]))) ? V.True : V.False)))) {
SetC(o_488, "broke", (true ? V.True : V.False), ref _ic498[209]);
Call(breakStreak_226, V.Undef);
}
}
if (Truthy((lv_490 is var _t501 && !Truthy(_t501) ? _t501 : (((-vn_497) > 50D) ? V.True : V.False)))) {
if (Truthy(board_491)) {
InvokeC(SFX_22, "thud", ref _mc502[14]);
} else {
InvokeC(SFX_22, "clang", ref _mc502[15]);
}
}
return default;
}, 11, "hit", false);
breakStreak_226 = Fn((V _self503, int _argc504, V _a506, V _a507, V _a508, V _a509, V[] _rest505) => {
MC[] _mc510 = _mc;
if (_self503.IsNullish) _self503 = GlobalV;
if ((!(Truthy(smooth_184)) && SEqN(mult_185, 1D))) {
return default;
}
if (GtN(mult_185, 1D)) {
InvokeC(SFX_22, "miss", ref _mc510[16]);
InvokeC(ctx_146, "toast", ref _mc510[17], ((V)("Double lost")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffb3c0")));
}
smooth_184 = ((V)(0D));
mult_185 = ((V)(1D));
Call(pill_221, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_227 = Fn((V _self511, int _argc512, V o_518, V _a515, V _a516, V _a517, V[] _rest513) => {
MC[] _mc541 = _mc;
IC[] _ic523 = _ic;
V smoothNow_519 = default;
V sx_520 = default;
double sy_521 = 0;
double got_522 = 0;
if (_self511.IsNullish) _self511 = GlobalV;
SetC(o_518, "sway", ((V)(1D)), ref _ic523[210]);
PostInc(ref made_186, 1D);
smoothNow_519 = (!(Truthy(GetC(o_518, "touched", ref _ic523[211]))) ? V.True : V.False);
sx_520 = Call(X_212, V.Undef, GetC(o_518, "x", ref _ic523[212]));
sy_521 = (ToNum(GetC(o_518, "y", ref _ic523[213])) * s_151);
if (Truthy(smoothNow_519)) {
double m_524 = 0;
PostInc(ref smooth_184, 1D);
m_524 = H525(ToNum(smooth_184));
if (Gt(((V)(m_524)), mult_185)) {
mult_185 = ((V)(m_524));
Call(GV("setTimeout", ref _ic523[214]), V.Undef, Fn((V _arrowThis540, int _argc534, V _a536, V _a537, V _a538, V _a539, V[] _rest535) => {
return Invoke(ctx_146, "toast", ((V)("Double coins!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_146, "toast", ref _mc541[18], ((V)((GtN(mult_185, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_184).S("/3").End()))), sx_520, ((V)((sy_521 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_146, "burst", sx_520, ((V)(sy_521)), ((V)("star")), ((V)(10D)), Lit(ref _sh[33], _ln[33], ((V)(110D)), ((V)(0.6)), ((V)(160D))));
}
got_522 = (COIN_36 * ToNum(mult_185));
coins_183 = Add(coins_183, ((V)(got_522)));
Call(spawnCoins_228, V.Undef, sx_520, ((V)(sy_521)), ((V)(got_522)));
InvokeC(SFX_22, "swish", ref _mc541[19]);
Call(GV("setTimeout", ref _ic523[217]), V.Undef, GetC(SFX_22, "score", ref _ic523[216]), ((V)(80D)));
Call(react_229, V.Undef, ((V)("cheer")), smoothNow_519);
if ((SEqN(GetC(o_518, "k", ref _ic523[218]), 1D) && !(Truthy(real_187)))) {
real_187 = ((V)(1D));
Call(GV("setTimeout", ref _ic523[219]), V.Undef, Fn((V _arrowThis556, int _argc550, V _a552, V _a553, V _a554, V _a555, V[] _rest551) => {
MC[] _mc557 = _mc;
return InvokeC(ctx_146, "toast", ref _mc557[21], ((V)("Real-size hoops now!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_186, bestRun_204)) {
bestRun_204 = made_186;
try {
InvokeC(GV("localStorage", ref _ic523[220]), "setItem", ref _mc541[22], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_186))));
} catch (System.Exception _ex558) {
V e_559 = default;
e_559 = Caught(_ex558);

}
}
if (Truthy(GetC(o_518, "gold", ref _ic523[221]))) {
Call(champion_232, V.Undef, o_518);
}
Call(pill_221, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_228 = Fn((V _self560, int _argc561, V sx_567, V sy_568, V val_569, V _a566, V[] _rest562) => {
MC[] _mc579 = _mc;
V tx_570 = default;
V ty_571 = default;
double n_572 = 0;
V left_573 = default;
if (_self560.IsNullish) _self560 = GlobalV;
{ Tup _t574 = CallT(pillXY_222, V.Undef).Listed();
tx_570 = _t574.Get(0);
ty_571 = _t574.Get(1);
}
n_572 = (GeN(val_569, 4D) ? 3D : 2D);
left_573 = val_569;
{
double i_575 = 0;
i_575 = 0D;
while (true) {
if (!((i_575 < n_572))) break;
V v_577 = default;
V g_578 = default;
v_577 = ((i_575 == (n_572 - 1D)) ? left_573 : ((V)(System.Math.Floor((ToNum(val_569) / n_572)))));
left_573 = ((V)((ToNum(left_573) - ToNum(v_577))));
g_578 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_173);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_578);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[35], _ln[35], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_578);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[36], _ln[36], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_578);
PushC(fly_208, ref _mc579[23], Lit(ref _sh[37], _ln[37], g_578, Add(sx_567, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_568, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_570, ty_571, ((V)(((-i_575) * 0.08))), ((V)(0.62)), v_577));
i_575++;
}
}
return default;
}, 3, "spawnCoins", false);
react_229 = Fn((V _self580, int _argc581, V st_587, V big_588, V _a585, V _a586, V[] _rest582) => {
IC[] _ic589 = _ic;
if (_self580.IsNullish) _self580 = GlobalV;
SetC(kid_198, "st", st_587, ref _ic589[222]);
SetC(kid_198, "t", ((V)(0D)), ref _ic589[223]);
SetC(kid_198, "big", (!(!(Truthy(big_588))) ? V.True : V.False), ref _ic589[224]);
return default;
}, 2, "react", false);
finish_230 = Fn((V _self590, int _argc591, V title_597, V sub_598, V delay_599, V _a596, V[] _rest592) => {
MC[] _mc600 = _mc;
if (_self590.IsNullish) _self590 = GlobalV;
settled_207 = (true ? V.True : V.False);
InvokeC(ctx_146, "setScore", ref _mc600[24], coins_183);
InvokeC(ctx_146, "finish", ref _mc600[25], Lit(ref _sh[38], _ln[38], title_597, sub_598, delay_599));
return default;
}, 3, "finish", false);
die_231 = Fn((V _self601, int _argc602, V o_608, V why_609, V _a606, V _a607, V[] _rest603) => {
MC[] _mc611 = _mc;
IC[] _ic610 = _ic;
if (_self601.IsNullish) _self601 = GlobalV;
if (Truthy(dead_189)) {
return default;
}
dead_189 = SetC(b_179, "dead", (true ? V.True : V.False), ref _ic610[225]);
phase_180 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _mc611[26]);
Invoke(ctx_146, "toast", why_609, ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_229, V.Undef, ((V)("sad")));
InvokeC(ctx_146, "hint", ref _mc611[27], ((V)("")));
Call(finish_230, V.Undef, why_609, ((V)(JsStrBuf.Begin().V(made_186).S((SEqN(made_186, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_204).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_232 = Fn((V _self612, int _argc613, V o_619, V _a616, V _a617, V _a618, V[] _rest614) => {
MC[] _mc621 = _mc;
IC[] _ic620 = _ic;
if (_self612.IsNullish) _self612 = GlobalV;
won_190 = (true ? V.True : V.False);
SetC(b_179, "dead", (true ? V.True : V.False), ref _ic620[226]);
phase_180 = ((V)("over"));
crown_203 = (true ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic620[227]), "setItem", ref _mc621[28], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex622) {
V e_623 = default;
e_623 = Caught(_ex622);

}
coins_183 = Add(coins_183, ((V)(999D)));
Call(spawnCoins_228, V.Undef, Call(X_212, V.Undef, GetC(o_619, "x", ref _ic620[228])), ((V)((ToNum(GetC(o_619, "y", ref _ic620[229])) * s_151))), ((V)(999D)));
{
double i_624 = 0;
i_624 = 0D;
while (true) {
if (!((i_624 < 5D))) break;
Call(GV("setTimeout", ref _ic620[230]), V.Undef, Fn((V _arrowThis639, int _argc633, V _a635, V _a636, V _a637, V _a638, V[] _rest634) => {
return Invoke(ctx_146, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_149)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_150)))), ((V)("confetti")), ((V)(30D)), Lit(ref _sh[40], _ln[40], ((V)(160D)), ((V)(1.4))));
}, 0, "", true), ((V)((300D + (i_624 * 320D)))));
i_624++;
}
}
Call(react_229, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _mc621[29]);
Call(GV("setTimeout", ref _ic620[233]), V.Undef, GetC(SFX_22, "win", ref _ic620[232]), ((V)(700D)));
Call(GV("setTimeout", ref _ic620[234]), V.Undef, Fn((V _arrowThis653, int _argc647, V _a649, V _a650, V _a651, V _a652, V[] _rest648) => {
return Invoke(ctx_146, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_230, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_234 = Fn((V _self654, int _argc655, V dt_661, V _a658, V _a659, V _a660, V[] _rest656) => {
MC[] _mc673 = _mc;
IC[] _ic674 = _ic;
V w_662 = default;
V T1_663 = default;
V T2_664 = default;
V T3_665 = default;
Tup chest_666 = default;
Tup up_667 = default;
if (_self654.IsNullish) _self654 = GlobalV;
if (SEqS(phase_180, "dribble")) {
V top_668 = default;
double bot_669 = 0;
double u_670 = 0;
double d_671 = 0;
top_668 = CallT(rigAt_233, V.Undef, ((V)(0D)), ((V)(60D))).Get(1);
bot_669 = (GROUND_24 - RB_25);
u_670 = ((ToNum(t_192) % 0.5) / 0.5);
d_671 = System.Math.Abs(((2D * u_670) - 1D));
if (Truthy((((LtN(dribU_201, 0.5) && (u_670 >= 0.5)) ? V.True : V.False) is var _t672 && !Truthy(_t672) ? _t672 : live_202))) {
InvokeC(SFX_22, "thud", ref _mc673[30]);
}
dribU_201 = ((V)(u_670));
SetC(b_179, "y", ((V)((bot_669 - (((bot_669 - ToNum(top_668)) * d_671) * (2D - d_671))))), ref _ic674[235]);
SetC(b_179, "x", CallT(rigAt_233, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic674[236]);
OpSetC(b_179, "rot", 0, ((V)((ToNum(dt_661) * 2D))), ref _ic674[237]);
return default;
}
w_662 = wind_199;
{ V _t675 = WIND_37;
{ V _t676 = ListOf(_t675);
{ V _t677 = GetIdx(_t676, 0D);
T1_663 = _t677; }
{ V _t678 = GetIdx(_t676, 1D);
T2_664 = _t678; }
{ V _t679 = GetIdx(_t676, 2D);
T3_665 = _t679; }
} }
chest_666 = CallT(rigAt_233, V.Undef, ((V)(50D)), ((V)(70D)));
up_667 = CallT(rigAt_233, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_662, "t", 0, dt_661, ref _ic674[238]);
if (Lt(GetC(w_662, "t", ref _ic674[239]), T1_663)) {
V p_680 = default;
p_680 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_662, "t", ref _ic674[240])) / ToNum(T1_663)))));
SetC(b_179, "x", Call(lerp_19, V.Undef, GetC(w_662, "x", ref _ic674[241]), chest_666.Get(0), p_680), ref _ic674[242]);
SetC(b_179, "y", Call(lerp_19, V.Undef, GetC(w_662, "y", ref _ic674[243]), chest_666.Get(1), p_680), ref _ic674[244]);
} else {
if (Lt(GetC(w_662, "t", ref _ic674[245]), T2_664)) {
SetC(b_179, "x", chest_666.Get(0), ref _ic674[246]);
SetC(b_179, "y", Add(chest_666.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_662, "t", ref _ic674[247])) - ToNum(T1_663)) / (ToNum(T2_664) - ToNum(T1_663))))))))))), ref _ic674[248]);
} else {
double p_681 = 0;
p_681 = Pow(Min(1D, ((ToNum(GetC(w_662, "t", ref _ic674[249])) - ToNum(T2_664)) / (ToNum(T3_665) - ToNum(T2_664)))), 1.6);
SetC(b_179, "x", Add(chest_666.Get(0), ((V)((14D * p_681)))), ref _ic674[250]);
SetC(b_179, "y", Call(lerp_19, V.Undef, Add(chest_666.Get(1), ((V)(2D))), up_667.Get(1), ((V)(p_681))), ref _ic674[251]);
}
}
OpSetC(b_179, "rot", 0, ((V)((ToNum(dt_661) * 1.5))), ref _ic674[252]);
if (Ge(GetC(w_662, "t", ref _ic674[253]), T3_665)) {
SetC(b_179, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_179, "y", ref _ic674[254])) - 150D))))))), ref _ic674[255]);
SetC(b_179, "kx", ((V)(0D)), ref _ic674[256]);
SetC(b_179, "vx", spd_200, ref _ic674[257]);
phase_180 = ((V)("throw"));
SetC(kid_198, "st", ((V)("throw")), ref _ic674[258]);
SetC(kid_198, "t", ((V)(0D)), ref _ic674[259]);
InvokeC(SFX_22, "whoosh", ref _mc673[31]);
InvokeC(ctx_146, "hint", ref _mc673[32], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_236 = Fn((V _self682, int _argc683, V dt_689, V _a686, V _a687, V _a688, V[] _rest684) => {
IC[] _ic692 = _ic;
V k_690 = default;
V o_691 = default;
if (_self682.IsNullish) _self682 = GlobalV;
k_690 = kid_198;
OpSetC(k_690, "t", 0, dt_689, ref _ic692[260]);
o_691 = Call(target_211, V.Undef);
if ((SEqS(GetC(k_690, "st", ref _ic692[261]), "throw") && GtN(GetC(k_690, "t", ref _ic692[262]), 0.45))) {
SetC(k_690, "st", ((V)("run")), ref _ic692[263]);
SetC(k_690, "t", ((V)(0D)), ref _ic692[264]);
}
if ((SEqS(GetC(k_690, "st", ref _ic692[265]), "cheer") && GtN(GetC(k_690, "t", ref _ic692[266]), 0.75))) {
SetC(k_690, "st", ((V)("run")), ref _ic692[267]);
SetC(k_690, "t", ((V)(0D)), ref _ic692[268]);
}
SetC(k_690, "run", ((V)(0D)), ref _ic692[269]);
if (Truthy((((SEqS(GetC(k_690, "st", ref _ic692[270]), "run") || SEqS(GetC(k_690, "st", ref _ic692[271]), "watch")) ? V.True : V.False) is var _t693 && !Truthy(_t693) ? _t693 : o_691))) {
double dx_694 = 0;
dx_694 = (ToNum(Call(spotX_235, V.Undef, o_691)) - ToNum(GetC(k_690, "x", ref _ic692[272])));
if ((System.Math.Abs(dx_694) > 3D)) {
double v_695 = 0;
if (SEqS(GetC(k_690, "st", ref _ic692[273]), "watch")) {
SetC(k_690, "st", ((V)("run")), ref _ic692[274]);
SetC(k_690, "t", ((V)(0D)), ref _ic692[275]);
}
v_695 = Min(330D, (60D + (System.Math.Abs(dx_694) * 4D)));
OpSetC(k_690, "x", 0, ((V)((Sign(dx_694) * Min(System.Math.Abs(dx_694), (v_695 * ToNum(dt_689)))))), ref _ic692[276]);
SetC(k_690, "dir", ((V)(Sign(dx_694))), ref _ic692[277]);
OpSetC(k_690, "ph", 0, ((V)((ToNum(dt_689) * 15D))), ref _ic692[278]);
SetC(k_690, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_690, "ph", ref _ic692[279])))) * 7D))), ref _ic692[280]);
SetC(k_690, "run", ((V)(Min(1D, (v_695 / 200D)))), ref _ic692[281]);
} else {
SetC(k_690, "st", ((V)("watch")), ref _ic692[282]);
SetC(k_690, "hop", ((V)(Max(0D, (ToNum(GetC(k_690, "hop", ref _ic692[283])) - (ToNum(dt_689) * 60D))))), ref _ic692[284]);
}
}
if (SEqS(GetC(k_690, "st", ref _ic692[285]), "cheer")) {
SetC(k_690, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_690, "t", ref _ic692[286])) / 0.45))))) * (Truthy(GetC(k_690, "big", ref _ic692[287])) ? 22D : 13D)))), ref _ic692[288]);
}
if (SEqS(GetC(k_690, "st", ref _ic692[289]), "champ")) {
SetC(k_690, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_690, "t", ref _ic692[290])) * 6D))) * 12D))), ref _ic692[291]);
}
if ((((SEqS(GetC(k_690, "st", ref _ic692[292]), "sad") || SEqS(GetC(k_690, "st", ref _ic692[293]), "dribble")) || SEqS(GetC(k_690, "st", ref _ic692[294]), "windup")) || SEqS(GetC(k_690, "st", ref _ic692[295]), "throw"))) {
SetC(k_690, "hop", ((V)(Max(0D, (ToNum(GetC(k_690, "hop", ref _ic692[296])) - (ToNum(dt_689) * 60D))))), ref _ic692[297]);
}
return default;
}, 1, "updKid", false);
poseKid_237 = Fn((V _self696, int _argc697, V dt_703, V _a700, V _a701, V _a702, V[] _rest698) => {
MC[] _mc738 = _mc;
IC[] _ic715 = _ic;
V k_704 = default;
V st_705 = default;
V tt_706 = default;
V T1_707 = default;
V T2_708 = default;
V T3_709 = default;
V E_710 = default;
double dx_711 = 0;
double dy_712 = 0;
double el_713 = 0;
V yaw_714 = default;
if (_self696.IsNullish) _self696 = GlobalV;
k_704 = kid_198;
st_705 = GetC(k_704, "st", ref _ic715[298]);
tt_706 = GetC(k_704, "t", ref _ic715[299]);
{ V _t716 = WIND_37;
{ V _t717 = ListOf(_t716);
{ V _t718 = GetIdx(_t717, 0D);
T1_707 = _t718; }
{ V _t719 = GetIdx(_t717, 1D);
T2_708 = _t719; }
{ V _t720 = GetIdx(_t717, 2D);
T3_709 = _t720; }
} }
E_710 = Lit(ref _sh[41], _ln[41], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_711 = (ToNum(GetC(b_179, "x", ref _ic715[300])) - ToNum(GetC(k_704, "x", ref _ic715[301])));
dy_712 = (((GROUND_24 - ToNum(GetC(k_704, "hop", ref _ic715[302]))) - (46D * RU_34)) - ToNum(GetC(b_179, "y", ref _ic715[303])));
el_713 = FdLibm.Atan2(dy_712, Max(24D, System.Math.Abs(dx_711)));
SetC(E_710, "pitch", Call(cl_18, V.Undef, ((V)((el_713 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ref _ic715[304]);
SetC(E_710, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_713 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), ref _ic715[305]);
SetC(E_710, "lx", Call(cl_18, V.Undef, ((V)((dx_711 / 90D))), ((V)((-1D))), ((V)(1D))), ref _ic715[306]);
yaw_714 = Call(cl_18, V.Undef, ((V)((10D + (dx_711 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_705, "dribble")) {
double u_721 = 0;
double d_722 = 0;
u_721 = ((ToNum(t_192) % 0.5) / 0.5);
d_722 = System.Math.Abs(((2D * u_721) - 1D));
SetC(E_710, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_722 * d_722)))), ref _ic715[307]);
SetC(E_710, "armL", ((V)(32D)), ref _ic715[308]);
SetC(E_710, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_192) * System.Math.PI) * 4D))))), ref _ic715[309]);
SetC(E_710, "pitch", ((V)((-0.3))), ref _ic715[310]);
SetC(E_710, "ly", ((V)(0.5)), ref _ic715[311]);
yaw_714 = ((V)(16D));
} else {
if (SEqS(st_705, "windup")) {
V wt_723 = default;
wt_723 = (Truthy(wind_199) ? GetC(wind_199, "t", ref _ic715[312]) : ((V)(0D)));
yaw_714 = ((V)(6D));
if (Lt(wt_723, T1_707)) {
V a_724 = default;
a_724 = Call(SM_20, V.Undef, ((V)((ToNum(wt_723) / ToNum(T1_707)))));
SetC(E_710, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_724), ref _ic715[313]);
SetC(E_710, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_724), ref _ic715[314]);
SetC(E_710, "sq", ((V)((0.08 * ToNum(a_724)))), ref _ic715[315]);
} else {
if (Lt(wt_723, T2_708)) {
SetC(E_710, "armL", SetC(E_710, "armR", ((V)(112D)), ref _ic715[316]), ref _ic715[317]);
SetC(E_710, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_723) - ToNum(T1_707)) / (ToNum(T2_708) - ToNum(T1_707))))))))))), ref _ic715[318]);
SetC(E_710, "pitch", ((V)((-0.2))), ref _ic715[319]);
SetC(E_710, "ly", ((V)(0.4)), ref _ic715[320]);
} else {
double c_725 = 0;
c_725 = Min(1D, ((ToNum(wt_723) - ToNum(T2_708)) / (ToNum(T3_709) - ToNum(T2_708))));
SetC(E_710, "armL", SetC(E_710, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_725))), ref _ic715[321]), ref _ic715[322]);
SetC(E_710, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_725))), ref _ic715[323]);
SetC(E_710, "lean", ((V)((6D * c_725))), ref _ic715[324]);
SetC(E_710, "lift", ((V)((4D * c_725))), ref _ic715[325]);
SetC(E_710, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_725))), ref _ic715[326]);
SetC(E_710, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_725))), ref _ic715[327]);
}
}
} else {
if (SEqS(st_705, "throw")) {
V a_726 = default;
V d_727 = default;
a_726 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_706) / 0.12)))));
d_727 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_706) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
SetC(E_710, "armL", SetC(E_710, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_726), ((V)(40D)), d_727), ref _ic715[328]), ref _ic715[329]);
SetC(E_710, "sq", ((V)((((-0.12) * (1D - (ToNum(a_726) * 0.6))) * (1D - ToNum(d_727))))), ref _ic715[330]);
yaw_714 = ((V)(6D));
} else {
if (SEqS(st_705, "run")) {
yaw_714 = ((V)((72D * ToNum(GetC(k_704, "dir", ref _ic715[331])))));
SetC(E_710, "sq", ((V)((LtN(GetC(k_704, "hop", ref _ic715[332]), 1.5) ? 0.06 : (-0.03)))), ref _ic715[333]);
SetC(E_710, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_704, "ph", ref _ic715[334]))) * 30D)))), ref _ic715[335]);
SetC(E_710, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_704, "ph", ref _ic715[336]))) * 30D)))), ref _ic715[337]);
} else {
if (SEqS(st_705, "watch")) {
V o_728 = default;
V near_729 = default;
o_728 = Call(target_211, V.Undef);
near_729 = (((o_728 is var _t730 && !Truthy(_t730) ? _t730 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_179, "x", ref _ic715[338])) - ToNum(GetC(o_728, "x", ref _ic715[339])))))), Add(GetC(o_728, "RR", ref _ic715[340]), ((V)(40D)))) ? V.True : V.False)) is var _t731 && !Truthy(_t731) ? _t731 : (GtN(GetC(b_179, "y", ref _ic715[341]), (ToNum(GetC(o_728, "y", ref _ic715[342])) - 60D)) ? V.True : V.False)) is var _t732 && !Truthy(_t732) ? _t732 : (Lt(GetC(b_179, "y", ref _ic715[343]), Add(GetC(o_728, "y", ref _ic715[344]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_729 is var _t733 && !Truthy(_t733) ? _t733 : (!(Truthy(dead_189)) ? V.True : V.False)))) {
Object_assign(E_710, Lit(ref _sh[42], _ln[42], ((V)(118D)), ((V)(118D)), ((V)(1D)), ((V)(0.35))));
}
} else {
if ((SEqS(st_705, "cheer") || SEqS(st_705, "champ"))) {
double wv_734 = 0;
wv_734 = (FdLibm.Sin((ToNum(t_192) * 20D)) * 14D);
Object_assign(E_710, Lit(ref _sh[43], _ln[43], ((V)((150D + wv_734))), ((V)((150D - wv_734))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(0D))));
yaw_714 = ((V)(0D));
if (Truthy(((SEqS(st_705, "cheer") ? V.True : V.False) is var _t735 && !Truthy(_t735) ? _t735 : GetC(k_704, "big", ref _ic715[345])))) {
yaw_714 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_706) / 0.5)))))))));
}
if (SEqS(st_705, "champ")) {
double f_736 = 0;
f_736 = ((ToNum(tt_706) % 1.2) / 0.6);
yaw_714 = ((V)(((f_736 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_736))))) : 0D)));
}
} else {
if (SEqS(st_705, "sad")) {
double w_737 = 0;
w_737 = FdLibm.Sin((((ToNum(tt_706) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_710, Lit(ref _sh[44], _ln[44], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)((-18D))), ((V)((-18D))), ((V)(12D)), ((V)(12D)), ((V)((2.4 * w_737))), ((V)((3D * w_737)))));
yaw_714 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_177, "pose", ref _mc738[33], E_710);
if (Truthy(GetC(k_704, "run", ref _ic715[346]))) {
InvokeC(me_177, "walk", ref _mc738[34], ((V)((ToNum(dt_703) * 1000D))), GetC(k_704, "run", ref _ic715[347]), ((V)(0D)));
}
InvokeC(me_177, "yaw", ref _mc738[35], yaw_714);
return default;
}, 1, "poseKid", false);
view_238 = Fn((V _self739, int _argc740, V dt_746, V _a743, V _a744, V _a745, V[] _rest741) => {
MC[] _mc762 = _mc;
IC[] _ic761 = _ic;
V lo_747 = default;
V inside_748 = default;
V slot_749 = default;
V kq_750 = default;
double sq_751 = 0;
V bx_752 = default;
V by_753 = default;
V sc_754 = default;
V hg_755 = default;
JsStrBuf d_756 = null;
V kx_757 = default;
double ky_758 = 0;
if (_self739.IsNullish) _self739 = GlobalV;
{
foreach (V _k759 in new JsIter(rows_157)) {
V w_760 = default;
w_760 = _k759;
InvokeC(YG_16, "set", ref _mc762[36], GetC(w_760, "g", ref _ic761[348]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_181) * s_151) * ToNum(GetC(w_760, "k", ref _ic761[349]))) % ToNum(GetC(w_760, "tw", ref _ic761[350]))))), GetC(w_760, "tw", ref _ic761[351])))) % ToNum(GetC(w_760, "tw", ref _ic761[352]))))))).S(" 0)").End())));
}
}
{
foreach (V _k763 in new JsIter(hoops_182)) {
V o_764 = default;
o_764 = _k763;
V tr_765 = default;
tr_765 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_212, V.Undef, GetC(o_764, "x", ref _ic761[353])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_151)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc762[37], GetC(o_764, "gB", ref _ic761[354]), ((V)("transform")), tr_765);
InvokeC(YG_16, "set", ref _mc762[38], GetC(o_764, "gF", ref _ic761[355]), ((V)("transform")), tr_765);
if (!SEq(GetC(o_764, "sway", ref _ic761[356]), GetC(o_764, "netSw", ref _ic761[357]))) {
SetC(o_764, "netSw", GetC(o_764, "sway", ref _ic761[358]), ref _ic761[359]);
InvokeC(GetC(o_764, "net", ref _ic761[360]), "setAttribute", ref _mc762[39], ((V)("d")), Call(netD_219, V.Undef, o_764));
}
}
}
lo_747 = (((GeN(GetC(b_179, "lock", ref _ic761[361]), 0D) && !(Truthy(dead_189))) ? V.True : V.False) is var _t775 && !Truthy(_t775) ? _t775 : InvokeC(hoops_182, "find", ref _mc762[40], Fn((V _arrowThis773, int _argc766, V o_772, V _a769, V _a770, V _a771, V[] _rest767) => {
IC[] _ic774 = _ic;
return (SEq(GetC(o_772, "i", ref _ic774[362]), GetC(b_179, "lock", ref _ic774[363])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_747)) {
InvokeC(YG_16, "set", ref _mc762[41], glow_165, ((V)("cx")), Call(r2_21, V.Undef, Call(X_212, V.Undef, GetC(lo_747, "x", ref _ic761[364]))));
InvokeC(YG_16, "set", ref _mc762[42], glow_165, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_747, "y", ref _ic761[365])) * s_151)))));
InvokeC(YG_16, "set", ref _mc762[43], glow_165, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_747, "RR", ref _ic761[366])) * s_151)))));
InvokeC(YG_16, "set", ref _mc762[44], glow_165, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_747, "RR", ref _ic761[367])) * s_151) * 0.24)))));
InvokeC(YG_16, "set", ref _mc762[45], glow_165, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_747, "RR", ref _ic761[368])) * s_151) * 0.34)))));
InvokeC(YG_16, "set", ref _mc762[46], glow_165, ((V)("stroke")), ((V)((((ToNum(t_192) - ToNum(denyT_196)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _mc762[47], glow_165, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _mc762[48], glow_165, ((V)("opacity")), ((V)(0D)));
}
inside_748 = InvokeC(hoops_182, "some", ref _mc762[49], Fn((V _arrowThis783, int _argc776, V o_782, V _a779, V _a780, V _a781, V[] _rest777) => {
IC[] _ic784 = _ic;
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_179, "x", ref _ic784[369])) - ToNum(GetC(o_782, "x", ref _ic784[370])))))), GetC(o_782, "RR", ref _ic784[371])) && GtN(GetC(b_179, "y", ref _ic784[372]), (ToNum(GetC(o_782, "y", ref _ic784[373])) - RB_25))) && Lt(GetC(b_179, "y", ref _ic784[374]), Add(GetC(o_782, "y", ref _ic784[375]), ((V)((ToNum(GetC(o_782, "RR", ref _ic784[376])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_749 = (Truthy(inside_748) ? slotA_169 : slotB_171);
if (!SEq(ballIn_205, slot_749)) {
ballIn_205 = slot_749;
InvokeC(slot_749, "appendChild", ref _mc762[50], ballB_174);
InvokeC(slot_749, "appendChild", ref _mc762[51], ballS_175);
}
kq_750 = Call(cl_18, V.Undef, ((V)(((ToNum(t_192) - ToNum(flapT_195)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_751 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_750) * System.Math.PI))));
bx_752 = Call(r2_21, V.Undef, Call(X_212, V.Undef, GetC(b_179, "x", ref _ic761[377])));
by_753 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_179, "y", ref _ic761[378])) * s_151))));
sc_754 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((1D / System.Math.Sqrt(sq_751)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(sq_751)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc762[52], ballB_174, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_752).S(" ").V(by_753).S(")").V(sc_754).End())));
InvokeC(YG_16, "set", ref _mc762[53], ballS_175, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_752).S(" ").V(by_753).S(")").V(sc_754).S(" rotate(").N(Round(((ToNum(GetC(b_179, "rot", ref _ic761[379])) * 57.3) % 360D))).S(")").End())));
hg_755 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_179, "y", ref _ic761[380]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _mc762[54], shB_167, ((V)("cx")), bx_752);
InvokeC(YG_16, "set", ref _mc762[55], shB_167, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 2D)))));
InvokeC(YG_16, "set", ref _mc762[56], shB_167, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((RB_25 * s_151) * ToNum(hg_755))))));
InvokeC(YG_16, "set", ref _mc762[57], shB_167, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_755))))));
d_756 = new JsStrBuf("");
if (((SEqS(phase_180, "play") || SEqS(phase_180, "throw")) || SEqS(phase_180, "over"))) {
InvokeC(trail_193, "forEach", ref _mc762[58], Fn((V _arrowThis797, int _argc785, V _a787, V i_791, V _a789, V _a790, V[] _rest786) => {
V r_798 = default;
V x_794 = default;
V y_796 = default;
{ V _t792 = ListOf(_a787);
{ V _t793 = GetIdx(_t792, 0D);
x_794 = _t793; }
{ V _t795 = GetIdx(_t792, 1D);
y_796 = _t795; }
}
r_798 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_791)) / ToNum(GetLen(trail_193)))))));
d_756.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_212, V.Undef, x_794)) - ToNum(r_798)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_796) * s_151))))).S("a").V(r_798).S(" ").V(r_798).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_798)))))).S(" 0a").V(r_798).S(" ").V(r_798).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_798)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _mc762[59], trailP_168, ((V)("d")), (((V)(d_756.Str)) is var _t799 && Truthy(_t799) ? _t799 : ((V)("M0 0"))));
kx_757 = Call(X_212, V.Undef, GetC(kid_198, "x", ref _ic761[381]));
ky_758 = ((GROUND_24 - ToNum(GetC(kid_198, "hop", ref _ic761[382]))) * s_151);
InvokeC(me_177, "set", ref _mc762[60], kx_757, ((V)(ky_758)), ((V)(((100D * RU_34) * s_151))));
Call(poseKid_237, V.Undef, dt_746);
InvokeC(YG_16, "set", ref _mc762[61], shK_166, ((V)("cx")), Call(r2_21, V.Undef, kx_757));
InvokeC(YG_16, "set", ref _mc762[62], shK_166, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 1D)))));
InvokeC(YG_16, "set", ref _mc762[63], shK_166, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_151) * (1D - (ToNum(GetC(kid_198, "hop", ref _ic761[383])) / 60D)))))));
if (Truthy((crown_203 is var _t800 && Truthy(_t800) ? _t800 : (SEqS(GetC(kid_198, "st", ref _ic761[384]), "champ") ? V.True : V.False)))) {
V tw_801 = default;
double sz_802 = 0;
V cx_803 = default;
double cy_804 = 0;
tw_801 = (GetC(me_177, "I", ref _ic761[385]) is var _t805 && !Truthy(_t805) ? _t805 : GetC(GetC(me_177, "I", ref _ic761[386]), "topW", ref _ic761[387]));
sz_802 = ((100D * RU_34) * s_151);
cx_803 = (Truthy(tw_801) ? ((V)(((ToNum(kx_757) - (sz_802 / 2D)) + ((ToNum(GetI(tw_801, 0)) / 100D) * sz_802)))) : kx_757);
cy_804 = (Truthy(tw_801) ? ((ky_758 - (sz_802 * 0.93)) + ((ToNum(GetI(tw_801, 1)) / 100D) * sz_802)) : (ky_758 - (sz_802 * 0.62)));
InvokeC(YG_16, "set", ref _mc762[64], crownG_172, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc762[65], crownG_172, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_803)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_804 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_151 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _mc762[66], crownG_172, ((V)("visibility")), ((V)("hidden")));
}
{
double i_806 = 0;
i_806 = (ToNum(GetLen(fly_208)) - 1D);
while (true) {
if (!((i_806 >= 0D))) break;
V p_808 = default;
V q_809 = default;
V x_810 = default;
double y_811 = 0;
double k_812 = 0;
double w_813 = 0;
p_808 = GetIdx(fly_208, i_806);
OpSetC(p_808, "t", 0, dt_746, ref _ic761[388]);
if (LtN(GetC(p_808, "t", ref _ic761[389]), 0D)) {
InvokeC(GetC(p_808, "g", ref _ic761[390]), "setAttribute", ref _mc762[67], ((V)("visibility")), ((V)("hidden")));
goto _cont807;
}
if (Ge(GetC(p_808, "t", ref _ic761[391]), GetC(p_808, "d", ref _ic761[392]))) {
InvokeC(GetC(p_808, "g", ref _ic761[393]), "remove", ref _mc762[68]);
InvokeC(fly_208, "splice", ref _mc762[69], ((V)(i_806)), ((V)(1D)));
if (!(Truthy(settled_207))) {
InvokeC(ctx_146, "add", ref _mc762[70], GetC(p_808, "v", ref _ic761[394]));
}
InvokeC(SFX_22, "pop", ref _mc762[71]);
goto _cont807;
}
q_809 = InvokeC(GetC(YG_16, "ease", ref _ic761[397]), "io", ref _mc762[72], ((V)((ToNum(GetC(p_808, "t", ref _ic761[395])) / ToNum(GetC(p_808, "d", ref _ic761[396]))))));
x_810 = Call(lerp_19, V.Undef, GetC(p_808, "sx", ref _ic761[398]), GetC(p_808, "tx", ref _ic761[399]), q_809);
y_811 = (ToNum(Call(lerp_19, V.Undef, GetC(p_808, "sy", ref _ic761[400]), GetC(p_808, "ty", ref _ic761[401]), q_809)) - (FdLibm.Sin((System.Math.PI * ToNum(q_809))) * 70D));
k_812 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_809)))));
w_813 = FdLibm.Cos((ToNum(GetC(p_808, "t", ref _ic761[402])) * 14D));
InvokeC(GetC(p_808, "g", ref _ic761[403]), "setAttribute", ref _mc762[73], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_808, "g", ref _ic761[404]), "setAttribute", ref _mc762[74], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_810)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_811)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_812 * Max(0.15, System.Math.Abs(w_813))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_812)))).S(")").End())));
_cont807: ;
i_806--;
}
}
return default;
}, 1, "view", false);
reset_239 = Fn((V _self814, int _argc815, V _a817, V _a818, V _a819, V _a820, V[] _rest816) => {
MC[] _mc821 = _mc;
if (_self814.IsNullish) _self814 = GlobalV;
if (Truthy(hoops_182)) {
InvokeC(hoops_182, "forEach", ref _mc821[75], dropHoop_220);
}
InvokeC(fly_208, "forEach", ref _mc821[77], Fn((V _arrowThis829, int _argc822, V p_828, V _a825, V _a826, V _a827, V[] _rest823) => {
MC[] _mc831 = _mc;
IC[] _ic830 = _ic;
return InvokeC(GetC(p_828, "g", ref _ic830[405]), "remove", ref _mc831[76]);
}, 1, "", true));
fly_208 = Arr();
b_179 = Lit(ref _sh[45], _ln[45], ((V)((KX_33 + 36D))), ((V)((GROUND_24 - 32D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), (false ? V.True : V.False));
phase_180 = ((V)("dribble"));
hoops_182 = Arr();
coins_183 = ((V)(0D));
smooth_184 = ((V)(0D));
mult_185 = ((V)(1D));
made_186 = ((V)(0D));
real_187 = ((V)((GeN(start0_178, REAL_28) ? 1D : 0D)));
facing_188 = ((V)((GeN(start0_178, FACE_29) ? 1D : 0D)));
dead_189 = (false ? V.True : V.False);
won_190 = (false ? V.True : V.False);
tapped_191 = (false ? V.True : V.False);
settled_207 = (false ? V.True : V.False);
t_192 = ((V)(0D));
trail_193 = Arr();
trailT_194 = ((V)(0D));
flapT_195 = ((V)((-9D)));
denyT_196 = ((V)((-9D)));
told_197 = ((V)((-1D)));
dribU_201 = ((V)(0D));
wind_199 = V.Null;
kid_198 = Lit(ref _sh[46], _ln[46], ((V)(KX_33)), ((V)(0D)), ((V)("dribble")), ((V)(0D)), ((V)(0D)), (false ? V.True : V.False), ((V)(1D)), ((V)(0D)));
PushC(hoops_182, ref _mc821[78], Call(nextHoop_214, V.Undef, V.Null));
{
double i_832 = 0;
i_832 = 0D;
while (true) {
if (!((i_832 < 3D))) break;
Call(more_215, V.Undef);
i_832++;
}
}
spd_200 = Call(speedFor_223, V.Undef, GetI(hoops_182, 0));
cam_181 = ((V)(((KX_33 + 14D) - (LW_152 * LEAD_153))));
ballIn_205 = V.Null;
Call(view_238, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_240 = Fn((V _self834, int _argc835, V _a837, V _a838, V _a839, V _a840, V[] _rest836) => {
MC[] _mc844 = _mc;
IC[] _ic841 = _ic;
if (_self834.IsNullish) _self834 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_146, "playing", ref _ic841[406]))) ? V.True : V.False) is var _t842 && Truthy(_t842) ? _t842 : dead_189) is var _t843 && Truthy(_t843) ? _t843 : won_190))) {
return default;
}
if (SEqS(phase_180, "dribble")) {
phase_180 = ((V)("windup"));
SetC(kid_198, "st", ((V)("windup")), ref _ic841[407]);
SetC(kid_198, "t", ((V)(0D)), ref _ic841[408]);
wind_199 = Lit(ref _sh[47], _ln[47], GetC(b_179, "x", ref _ic841[409]), GetC(b_179, "y", ref _ic841[410]), ((V)(0D)));
return default;
}
if (!SEqS(phase_180, "play")) {
return default;
}
if (GeN(GetC(b_179, "lock", ref _ic841[411]), 0D)) {
denyT_196 = t_192;
if (!SEq(told_197, GetC(b_179, "lock", ref _ic841[412]))) {
told_197 = GetC(b_179, "lock", ref _ic841[413]);
InvokeC(ctx_146, "toast", ref _mc844[79], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_212, V.Undef, GetC(b_179, "x", ref _ic841[414])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_179, "y", ref _ic841[415])) - 40D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_191))) {
InvokeC(ctx_146, "hint", ref _mc844[80], ((V)("")));
}
tapped_191 = (true ? V.True : V.False);
SetC(b_179, "vy", ((V)((-KICK_32))), ref _ic841[416]);
flapT_195 = t_192;
InvokeC(SFX_22, "tap", ref _mc844[81]);
return default;
}, 0, "down", false);
{ V _t845 = ctx_146;
if (_t845.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t845));
{ V _t846 = Get(_t845, "bg");
bg_147 = _t846; }
{ V _t847 = Get(_t845, "fg");
fg_148 = _t847; }
{ V _t848 = Get(_t845, "W");
W_149 = _t848; }
{ V _t849 = Get(_t845, "H");
H_150 = _t849; } }
s_151 = (ToNum(H_150) / 300D);
LW_152 = (ToNum(W_149) / s_151);
LEAD_153 = 0.24;
HZ_154 = 236D;
CY_155 = 312D;
df_156 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_147);
SetC(df_156, "innerHTML", ((V)(string.Concat("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>", "<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#efe8dc\"/><stop offset=\"1\" stop-color=\"#d9cfbf\"/></linearGradient>"))), ref _ic850[417]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[48], _ln[48], ((V)((-20D))), ((V)((-20D))), Add(W_149, ((V)(40D))), ((V)((HZ_154 + 40D))), ((V)("url(#ygSky)"))), bg_147);
rows_157 = Arr();
row_158 = Fn((V _arrowThis860, int _argc851, V k_857, V tw_858, V draw_859, V _a856, V[] _rest852) => {
MC[] _mc862 = _mc;
V g_861 = default;
g_861 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
Call(draw_859, V.Undef, g_861, ((V)(0D)));
Call(draw_859, V.Undef, g_861, tw_858);
PushC(rows_157, ref _mc862[82], Lit(ref _sh[49], _ln[49], g_861, k_857, tw_858));
return g_861;
return default;
}, 3, "", true);
cloud_159 = Fn((V _arrowThis873, int _argc863, V g_869, V x_870, V y_871, V k_872, V[] _rest864) => {
MC[] _mc889 = _mc;
V c_874 = default;
c_874 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("translate(").V(x_870).S(" ").V(y_871).S(") scale(").V(k_872).S(")").End())), ((V)(0.92))), g_869);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _mc889[83], Fn((V _arrowThis888, int _argc875, V _a877, V _a878, V _a879, V _a880, V[] _rest876) => {
V a_883 = default;
V b_885 = default;
V r_887 = default;
{ V _t881 = ListOf(_a877);
{ V _t882 = GetIdx(_t881, 0D);
a_883 = _t882; }
{ V _t884 = GetIdx(_t881, 1D);
b_885 = _t884; }
{ V _t886 = GetIdx(_t881, 2D);
r_887 = _t886; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[51], _ln[51], a_883, b_885, r_887, ((V)("#ffffff"))), c_874);
}, 1, "", true));
return default;
}, 4, "", true);
Call(row_158, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis898, int _argc890, V g_896, V x0_897, V _a894, V _a895, V[] _rest891) => {
MC[] _mc913 = _mc;
return InvokeC(Arr(Arr(((V)(60D)), ((V)(50D)), ((V)(0.9))), Arr(((V)(250D)), ((V)(34D)), ((V)(0.7))), Arr(((V)(420D)), ((V)(88D)), ((V)(0.55))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(700D)), ((V)(96D)), ((V)(0.6)))), "forEach", ref _mc913[84], Fn((V _arrowThis912, int _argc899, V _a901, V _a902, V _a903, V _a904, V[] _rest900) => {
V x_907 = default;
V y_909 = default;
V k_911 = default;
{ V _t905 = ListOf(_a901);
{ V _t906 = GetIdx(_t905, 0D);
x_907 = _t906; }
{ V _t908 = GetIdx(_t905, 1D);
y_909 = _t908; }
{ V _t910 = GetIdx(_t905, 2D);
k_911 = _t910; }
}
return Call(cloud_159, V.Undef, g_896, Add(x0_897, x_907), y_909, k_911);
}, 1, "", true));
}, 2, "", true));
house_160 = Fn((V _arrowThis925, int _argc914, V g_920, V x_921, V k_922, V wall_923, V[] _rest915) => {
MC[] _mc938 = _mc;
double w_926 = 0;
double h_927 = 0;
double rh_928 = 0;
double y_929 = 0;
V roof_924 = default;
roof_924 = (_argc914 > 4 ? _rest915[0] : V.Undef);
w_926 = (150D * ToNum(k_922));
h_927 = (62D * ToNum(k_922));
rh_928 = (44D * ToNum(k_922));
y_929 = (HZ_154 - 30D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[52], _ln[52], Call(r2_21, V.Undef, ((V)((ToNum(x_921) - (w_926 / 2D))))), Call(r2_21, V.Undef, ((V)((y_929 - h_927)))), Call(r2_21, V.Undef, ((V)(w_926))), Call(r2_21, V.Undef, ((V)((h_927 + 30D)))), wall_923), g_920);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_921) - (w_926 / 2D)) - (10D * ToNum(k_922))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_929 - h_927))))).S("L").V(Call(r2_21, V.Undef, x_921)).S(" ").V(Call(r2_21, V.Undef, ((V)(((y_929 - h_927) - rh_928))))).S("L").V(Call(r2_21, V.Undef, Add(Add(x_921, ((V)((w_926 / 2D)))), ((V)((10D * ToNum(k_922))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_929 - h_927))))).S("Z").End())), roof_924), g_920);
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc938[85], Fn((V _arrowThis937, int _argc930, V u_936, V _a933, V _a934, V _a935, V[] _rest931) => {
return Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[54], _ln[54], Call(r2_21, V.Undef, ((V)((ToNum(Add(x_921, ((V)((ToNum(u_936) * w_926))))) - (12D * ToNum(k_922)))))), Call(r2_21, V.Undef, ((V)(((y_929 - h_927) + (16D * ToNum(k_922)))))), Call(r2_21, V.Undef, ((V)((24D * ToNum(k_922))))), Call(r2_21, V.Undef, ((V)((20D * ToNum(k_922))))), ((V)(2D)), ((V)("#cfe6f7")), ((V)("#ffffff")), ((V)(2D))), g_920);
}, 1, "", true));
return default;
}, 5, "", true);
tree_161 = Fn((V _arrowThis948, int _argc939, V g_945, V x_946, V k_947, V _a944, V[] _rest940) => {
MC[] _mc964 = _mc;
V t_949 = default;
t_949 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[55], _ln[55], ((V)(JsStrBuf.Begin().S("translate(").V(x_946).S(" ").N((HZ_154 - 4D)).S(") scale(").V(k_947).S(")").End()))), g_945);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[56], _ln[56], ((V)((-4D))), ((V)((-38D))), ((V)(8D)), ((V)(40D)), ((V)(3D)), ((V)("#8a5a34"))), t_949);
InvokeC(Arr(Arr(((V)((-15D))), ((V)((-48D))), ((V)(19D))), Arr(((V)(13D)), ((V)((-50D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-68D))), ((V)(23D))), Arr(((V)((-4D))), ((V)((-44D))), ((V)(17D)))), "forEach", ref _mc964[86], Fn((V _arrowThis963, int _argc950, V _a952, V _a953, V _a954, V _a955, V[] _rest951) => {
V a_958 = default;
V b_960 = default;
V r_962 = default;
{ V _t956 = ListOf(_a952);
{ V _t957 = GetIdx(_t956, 0D);
a_958 = _t957; }
{ V _t959 = GetIdx(_t956, 1D);
b_960 = _t959; }
{ V _t961 = GetIdx(_t956, 2D);
r_962 = _t961; }
}
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[57], _ln[57], a_958, b_960, r_962, ((V)("#57a854"))), t_949);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[58], _ln[58], ((V)((-7D))), ((V)((-72D))), ((V)(9D)), ((V)("#7cc46a")), ((V)(0.8))), t_949);
return default;
}, 3, "", true);
FT_162 = 792D;
Call(row_158, V.Undef, ((V)(0.45)), ((V)(FT_162)), Fn((V _arrowThis973, int _argc965, V g_971, V x0_972, V _a969, V _a970, V[] _rest966) => {
MC[] _mc988 = _mc;
double fy_974 = 0;
JsStrBuf d_975 = null;
Call(house_160, V.Undef, g_971, Add(x0_972, ((V)(150D))), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#d9826a")));
Call(house_160, V.Undef, g_971, Add(x0_972, ((V)(560D))), ((V)(0.85)), ((V)("#e9e0f2")), ((V)("#9a86c4")));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1D))), Arr(((V)(262D)), ((V)(0.8))), Arr(((V)(372D)), ((V)(1.1))), Arr(((V)(470D)), ((V)(0.75))), Arr(((V)(690D)), ((V)(1D))), Arr(((V)(770D)), ((V)(0.85)))), "forEach", ref _mc988[87], Fn((V _arrowThis987, int _argc976, V _a978, V _a979, V _a980, V _a981, V[] _rest977) => {
V x_984 = default;
V k_986 = default;
{ V _t982 = ListOf(_a978);
{ V _t983 = GetIdx(_t982, 0D);
x_984 = _t983; }
{ V _t985 = GetIdx(_t982, 1D);
k_986 = _t985; }
}
return Call(tree_161, V.Undef, g_971, Add(x0_972, x_984), k_986);
}, 1, "", true));
fy_974 = (HZ_154 - 38D);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[59], _ln[59], x0_972, ((V)((fy_974 + 10D))), ((V)(FT_162)), ((V)(6D)), ((V)("#f3e8da"))), g_971);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[60], _ln[60], x0_972, ((V)((fy_974 + 26D))), ((V)(FT_162)), ((V)(6D)), ((V)("#f3e8da"))), g_971);
d_975 = JsStrBuf.Local("");
{
V x_989 = default;
x_989 = x0_972;
while (true) {
if (!(Lt(x_989, Add(x0_972, ((V)(FT_162)))))) break;
d_975.S("M").V(x_989).S(" ").N((fy_974 + 40D)).S("V").N((fy_974 + 6D)).S("L").V(Add(x_989, ((V)(6D)))).S(" ").N(fy_974).S("L").V(Add(x_989, ((V)(12D)))).S(" ").N((fy_974 + 6D)).S("V").N((fy_974 + 40D)).S("Z");
x_989 = Add(x_989, ((V)(18D)));
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[61], _ln[61], ((V)(d_975.Str)), ((V)("#fff8ee")), ((V)("#e2cfb8")), ((V)(1D))), g_971);
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[62], _ln[62], ((V)((-20D))), ((V)(HZ_154)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - HZ_154) + 20D))), ((V)("url(#ygGrass)"))), bg_147);
Call(row_158, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis999, int _argc991, V g_997, V x0_998, V _a995, V _a996, V[] _rest992) => {
double sd_1000 = 0;
V rnd_1001 = default;
JsStrBuf d_1002 = null;
sd_1000 = 7D;
rnd_1001 = Fn((V _arrowThis1009, int _argc1003, V _a1005, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
return ((V)(((sd_1000 = (((sd_1000 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_1002 = JsStrBuf.Local("");
{
double i_1010 = 0;
i_1010 = 0D;
while (true) {
if (!((i_1010 < 70D))) break;
V x_1012 = default;
double y_1013 = 0;
double k_1014 = 0;
x_1012 = Add(x0_998, ((V)((ToNum(Call(rnd_1001, V.Undef)) * 780D))));
y_1013 = ((HZ_154 + 8D) + (ToNum(Call(rnd_1001, V.Undef)) * ((CY_155 - HZ_154) - 10D)));
k_1014 = (0.6 + (((y_1013 - HZ_154) / (CY_155 - HZ_154)) * 0.8));
d_1002.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1012) - (3D * k_1014)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1013)))).S("q").V(Call(r2_21, V.Undef, ((V)(k_1014)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_1014))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_1014))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_1014)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_1014))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_1014))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_1014))))).S("Z");
i_1010++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[63], _ln[63], ((V)(d_1002.Str)), ((V)("#4f9a3e")), ((V)(0.55))), g_997);
sd_1000 = 99D;
{
double i_1015 = 0;
i_1015 = 0D;
while (true) {
if (!((i_1015 < 14D))) break;
V x_1017 = default;
double y_1018 = 0;
double k_1019 = 0;
V c_1020 = default;
x_1017 = Add(x0_998, ((V)((ToNum(Call(rnd_1001, V.Undef)) * 780D))));
y_1018 = ((HZ_154 + 12D) + (ToNum(Call(rnd_1001, V.Undef)) * ((CY_155 - HZ_154) - 24D)));
k_1019 = (0.7 + (((y_1018 - HZ_154) / (CY_155 - HZ_154)) * 0.6));
c_1020 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1015 % 4D));
{
double j_1021 = 0;
j_1021 = 0D;
while (true) {
if (!((j_1021 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[64], _ln[64], Call(r2_21, V.Undef, Add(x_1017, ((V)(((FdLibm.Cos((j_1021 * 1.2566)) * 2.6) * k_1019))))), Call(r2_21, V.Undef, ((V)((y_1018 + ((FdLibm.Sin((j_1021 * 1.2566)) * 2.6) * k_1019))))), Call(r2_21, V.Undef, ((V)((1.9 * k_1019)))), c_1020), g_997);
j_1021++;
}
}
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[65], _ln[65], Call(r2_21, V.Undef, x_1017), Call(r2_21, V.Undef, ((V)(y_1018))), Call(r2_21, V.Undef, ((V)((1.3 * k_1019)))), ((V)("#ffb84a"))), g_997);
i_1015++;
}
}
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[66], _ln[66], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - CY_155) + 20D))), ((V)("url(#dkCourt)"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[67], _ln[67], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(3D)), ((V)("#cbbfab"))), bg_147);
JT_163 = 936D;
Call(row_158, V.Undef, ((V)(1D)), ((V)(JT_163)), Fn((V _arrowThis1031, int _argc1023, V g_1029, V x0_1030, V _a1027, V _a1028, V[] _rest1024) => {
JsStrBuf d_1032 = null;
d_1032 = JsStrBuf.Local("");
{
V x_1033 = default;
x_1033 = x0_1030;
while (true) {
if (!(Lt(x_1033, Add(x0_1030, ((V)(JT_163)))))) break;
d_1032.S("M").V(x_1033).S(" ").N((CY_155 + 3D)).S("L").N((ToNum(x_1033) - 14D)).S(" ").V(H_150);
x_1033 = Add(x_1033, ((V)(156D)));
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(d_1032.Str)), ((V)("#c9bda9")), ((V)(2D)), ((V)("none"))), g_1029);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("M").V(Add(x0_1030, ((V)(40D)))).S(" ").N((CY_155 + 22D)).S("l26 -3l14 5M").V(Add(x0_1030, ((V)(520D)))).S(" ").N((CY_155 + 34D)).S("l18 4l20 -3").End())), ((V)("#cdbfaa")), ((V)(1.4)), ((V)("none")), ((V)("round"))), g_1029);
return default;
}, 2, "", true));
hoopsB_164 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
glow_165 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[70], _ln[70], ((V)("none")), ((V)(0D)), ((V)(0D))), bg_147);
shK_166 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[71], _ln[71], ((V)((21D * s_151))), ((V)((3D * s_151))), ((V)("#3a2a55")), ((V)(0.16))), bg_147);
shB_167 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[72], _ln[72], ((V)((RB_25 * s_151))), ((V)((2.6 * s_151))), ((V)("#3a2a55")), ((V)(0.18))), bg_147);
trailP_168 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)("#ffffff")), ((V)(0.55))), fg_148);
slotA_169 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
hoopsF_170 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
slotB_171 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
crownG_172 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[74], _ln[74], ((V)("hidden"))), fg_148);
coinsL_173 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[75], _ln[75], ((V)("M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4)), ((V)("round"))), crownG_172);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[76], _ln[76], ((V)((-4.5))), ((V)(2D)), ((V)("#ff6f91"))), crownG_172);
ballB_174 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_169);
ballS_175 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_169);
R0_176 = (RB_25 * s_151);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[77], _ln[77], Call(r2_21, V.Undef, ((V)(R0_176))), ((V)("url(#ygBall)"))), ballB_174);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[78], _ln[78], Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_176 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_176 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_174);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_176))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_176)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_176))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_176)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_176) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_176 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_175);
me_177 = InvokeC(ctx_146, "creature", ref _mc1035[88], GetC(ctx_146, "playerKey", ref _ic850[418]), Lit(ref _sh[80], _ln[80], ((V)(14D))));
start0_178 = ((V)(0D));
b_179 = V.Undef;
phase_180 = V.Undef;
cam_181 = V.Undef;
hoops_182 = V.Undef;
coins_183 = V.Undef;
smooth_184 = V.Undef;
mult_185 = V.Undef;
made_186 = V.Undef;
real_187 = V.Undef;
facing_188 = V.Undef;
dead_189 = V.Undef;
won_190 = V.Undef;
tapped_191 = V.Undef;
t_192 = V.Undef;
trail_193 = V.Undef;
trailT_194 = V.Undef;
flapT_195 = V.Undef;
denyT_196 = V.Undef;
told_197 = V.Undef;
kid_198 = V.Undef;
wind_199 = V.Undef;
spd_200 = V.Undef;
dribU_201 = V.Undef;
live_202 = (false ? V.True : V.False);
crown_203 = (false ? V.True : V.False);
bestRun_204 = ((V)(0D));
ballIn_205 = V.Null;
lastTm_206 = 0D;
settled_207 = (false ? V.True : V.False);
fly_208 = Arr();
try {
crown_203 = (SEqS(InvokeC(GV("localStorage", ref _ic850[419]), "getItem", ref _mc1035[89], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_204 = (((V)(ToNum(InvokeC(GV("localStorage", ref _ic850[420]), "getItem", ref _mc1035[90], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t1036 && Truthy(_t1036) ? _t1036 : ((V)(0D)));
} catch (System.Exception _ex1037) {
V e_1038 = default;
e_1038 = Caught(_ex1037);

}
size_209 = Fn((V _arrowThis1046, int _argc1039, V i_1045, V _a1042, V _a1043, V _a1044, V[] _rest1040) => {
return ((V)((GeN(i_1045, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_1045) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_210 = Fn((V _arrowThis1053, int _argc1047, V n_526, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
return ((V)((LtN(n_526, 3D) ? 1D : 2D)));
}, 1, "", true);
target_211 = Fn((V _arrowThis1060, int _argc1054, V _a1056, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
MC[] _mc1070 = _mc;
return InvokeC(hoops_182, "find", ref _mc1070[91], Fn((V _arrowThis1068, int _argc1061, V o_1067, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
IC[] _ic1069 = _ic;
return (!(Truthy(GetC(o_1067, "scored", ref _ic1069[421]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_212 = Fn((V _arrowThis1078, int _argc1071, V x_1077, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
return ((V)(((ToNum(x_1077) - ToNum(cam_181)) * s_151)));
}, 1, "", true);
speedFor_223 = Fn((V _arrowThis1086, int _argc1079, V o_1085, V _a1082, V _a1083, V _a1084, V[] _rest1080) => {
IC[] _ic1087 = _ic;
return ((V)((Truthy((o_1085 is var _t1088 && !Truthy(_t1088) ? _t1088 : GetC(o_1085, "front", ref _ic1087[423]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1085, "i", ref _ic1087[422])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_186) * 1.4))))));
}, 1, "", true);
rigAt_233 = FnTup((V _arrowThis1097, int _argc1089, V rx_1095, V ry_1096, V _a1093, V _a1094, V[] _rest1090) => {
IC[] _ic1098 = _ic;
return new Tup(Add(GetC(kid_198, "x", ref _ic1098[424]), ((V)(((ToNum(rx_1095) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_198, "hop", ref _ic1098[425]))) + ((ToNum(ry_1096) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_235 = Fn((V _arrowThis1106, int _argc1099, V o_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
IC[] _ic1107 = _ic;
return ((V)(((ToNum(GetC(o_1105, "x", ref _ic1107[426])) - ToNum(GetC(o_1105, "RR", ref _ic1107[427]))) - 16D)));
}, 1, "", true);
api_241 = NewObj(11).Put("start", Fn((V _self1108, int _argc1109, V _a1111, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
MC[] _mc1115 = _mc;
if (_self1108.IsNullish) _self1108 = GlobalV;
live_202 = (true ? V.True : V.False);
Call(reset_239, V.Undef);
Call(pill_221, V.Undef);
InvokeC(ctx_146, "hint", ref _mc1115[92], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1116, int _argc1117, V dt_1123, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
MC[] _mc1131 = _mc;
IC[] _ic1130 = _ic;
V keep_1124 = default;
V f_1125 = default;
if (_self1116.IsNullish) _self1116 = GlobalV;
if (!(Truthy(live_202))) {
t_192 = Add(t_192, dt_1123);
if (SEqS(phase_180, "dribble")) {
Call(dribble_234, V.Undef, dt_1123);
}
Call(view_238, V.Undef, dt_1123);
return default;
}
t_192 = Add(t_192, dt_1123);
spd_200 = Add(spd_200, ((V)(((ToNum(Call(speedFor_223, V.Undef, Call(target_211, V.Undef))) - ToNum(spd_200)) * Min(1D, (ToNum(dt_1123) * 1.5))))));
if ((SEqS(phase_180, "dribble") || SEqS(phase_180, "windup"))) {
Call(dribble_234, V.Undef, dt_1123);
} else {
double n_1126 = 0;
double h_1127 = 0;
n_1126 = Max(1D, System.Math.Ceiling((ToNum(dt_1123) * 240D)));
h_1127 = (ToNum(dt_1123) / n_1126);
{
double i_1128 = 0;
i_1128 = 0D;
while (true) {
if (!((i_1128 < n_1126))) break;
Call(step_224, V.Undef, b_179, hoops_182, ((V)(h_1127)), spd_200, (true ? V.True : V.False));
i_1128++;
}
}
if ((SEqS(phase_180, "throw") && GeN(GetC(b_179, "vy", ref _ic1130[428]), 0D))) {
phase_180 = ((V)("play"));
if (!(Truthy(tapped_191))) {
InvokeC(ctx_146, "toast", ref _mc1131[93], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_212, V.Undef, GetC(b_179, "x", ref _ic1130[429])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_179, "y", ref _ic1130[430])) - 36D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_194 = Add(trailT_194, dt_1123)), 0.045)) {
trailT_194 = ((V)(0D));
PushC(trail_193, ref _mc1131[94], Arr(GetC(b_179, "x", ref _ic1130[431]), GetC(b_179, "y", ref _ic1130[432])));
if (GtN(GetLen(trail_193), 10D)) {
InvokeC(trail_193, "shift", ref _mc1131[95]);
}
}
}
cam_181 = ((V)((ToNum(((SEqS(phase_180, "dribble") || SEqS(phase_180, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_179, "x", ref _ic1130[433]))) - (LW_152 * LEAD_153))));
{
foreach (V _k1132 in new JsIter(hoops_182)) {
V o_1133 = default;
o_1133 = _k1132;
SetC(o_1133, "sway", ((V)(Max(0D, (ToNum(GetC(o_1133, "sway", ref _ic1130[434])) - (ToNum(dt_1123) * 2D))))), ref _ic1130[435]);
}
}
keep_1124 = InvokeC(hoops_182, "filter", ref _mc1131[96], Fn((V _arrowThis1141, int _argc1134, V o_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
IC[] _ic1142 = _ic;
return ((GtN(GetC(o_1140, "right", ref _ic1142[436]), (ToNum(cam_181) - 60D)) || SEq(o_1140, GetIdx(hoops_182, (ToNum(GetLen(hoops_182)) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_182, "filter", ref _mc1131[98], Fn((V _arrowThis1150, int _argc1143, V o_1149, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
MC[] _mc1151 = _mc;
return (!(Truthy(InvokeC(keep_1124, "includes", ref _mc1151[97], o_1149))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1131[99], dropHoop_220);
hoops_182 = keep_1124;
while ((LtN(GetC(GetIdx(hoops_182, (ToNum(GetLen(hoops_182)) - 1D)), "i", ref _ic1130[437]), LAST_30) && Lt(GetC(GetIdx(hoops_182, (ToNum(GetLen(hoops_182)) - 1D)), "x", ref _ic1130[438]), Add(Add(cam_181, ((V)(LW_152))), ((V)(320D)))))) {
Call(more_215, V.Undef);
}
f_1125 = ((!(Truthy(facing_188)) ? V.True : V.False) is var _t1162 && !Truthy(_t1162) ? _t1162 : InvokeC(hoops_182, "find", ref _mc1131[100], Fn((V _arrowThis1159, int _argc1152, V o_1158, V _a1155, V _a1156, V _a1157, V[] _rest1153) => {
IC[] _ic1160 = _ic;
return (GetC(o_1158, "front", ref _ic1160[439]) is var _t1161 && !Truthy(_t1161) ? _t1161 : (((ToNum(GetC(o_1158, "left", ref _ic1160[440])) - ToNum(cam_181)) < (LW_152 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1125)) {
facing_188 = ((V)(1D));
InvokeC(ctx_146, "toast", ref _mc1131[101], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_236, V.Undef, dt_1123);
Call(view_238, V.Undef, dt_1123);
return default;
}, 1, "update", false)).Put("down", down_240).Put("key", Fn((V _self1163, int _argc1164, V k_1170, V dn_1171, V _a1168, V _a1169, V[] _rest1165) => {
if (_self1163.IsNullish) _self1163 = GlobalV;
if (((SEqS(k_1170, " ") || SEqS(k_1170, "ArrowUp")) || SEqS(k_1170, "Enter"))) {
if (Truthy(dn_1171)) {
Call(down_240, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1172, int _argc1173, V _a1175, V _a1176, V _a1177, V _a1178, V[] _rest1174) => {
if (_self1172.IsNullish) _self1172 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1179, int _argc1180, V _a1182, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
if (_self1179.IsNullish) _self1179 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1186, int _argc1187, V _a1189, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
MC[] _mc1203 = _mc;
if (_self1186.IsNullish) _self1186 = GlobalV;
InvokeC(fly_208, "forEach", ref _mc1203[103], Fn((V _arrowThis1200, int _argc1193, V p_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
MC[] _mc1202 = _mc;
IC[] _ic1201 = _ic;
return InvokeC(GetC(p_1199, "g", ref _ic1201[441]), "remove", ref _mc1202[102]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1210, int _argc1204, V _a1206, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
MC[] _mc1222 = _mc;
IC[] _ic1235 = _ic;
V o_1211 = default;
V under_1212 = default;
o_1211 = InvokeC(hoops_182, "find", ref _mc1222[104], Fn((V _arrowThis1220, int _argc1213, V q_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
IC[] _ic1221 = _ic;
return ((!(Truthy(GetC(q_1219, "scored", ref _ic1221[442]))) && Le(((V)((ToNum(GetC(b_179, "x", ref _ic1221[443])) - RB_25))), Add(GetC(q_1219, "end", ref _ic1221[444]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1212 = InvokeC(hoops_182, "some", ref _mc1222[105], Fn((V _arrowThis1230, int _argc1223, V q_1229, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
IC[] _ic1231 = _ic;
return (((GetC(q_1229, "scored", ref _ic1231[445]) is var _t1232 && !Truthy(_t1232) ? _t1232 : (GtN(Add(GetC(b_179, "x", ref _ic1231[446]), ((V)(RB_25))), (ToNum(GetC(q_1229, "x", ref _ic1231[447])) - ToNum(GetC(q_1229, "RR", ref _ic1231[448])))) ? V.True : V.False)) is var _t1233 && !Truthy(_t1233) ? _t1233 : (Lt(((V)((ToNum(GetC(b_179, "x", ref _ic1231[449])) - RB_25))), GetC(q_1229, "end", ref _ic1231[450])) ? V.True : V.False)) is var _t1234 && !Truthy(_t1234) ? _t1234 : (GtN(GetC(b_179, "y", ref _ic1231[451]), (ToNum(GetC(q_1229, "y", ref _ic1231[452])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return Lit(ref _sh[83], _ln[83], phase_180, made_186, coins_183, mult_185, smooth_184, dead_189, won_190, (Truthy(Call(target_211, V.Undef)) ? GetC(Call(target_211, V.Undef), "i", ref _ic1235[453]) : V.Null), Lit(ref _sh[81], _ln[81], GetC(b_179, "x", ref _ic1235[454]), GetC(b_179, "y", ref _ic1235[455]), GetC(b_179, "vx", ref _ic1235[456]), GetC(b_179, "vy", ref _ic1235[457]), GetC(b_179, "lock", ref _ic1235[458])), (Truthy(o_1211) ? Lit(ref _sh[82], _ln[82], GetC(o_1211, "y", ref _ic1235[459]), GetC(o_1211, "k", ref _ic1235[460])) : V.Null), under_1212, GetC(kid_198, "st", ref _ic1235[461]), cam_181);
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1243, int _argc1236, V i_1242, V _a1239, V _a1240, V _a1241, V[] _rest1237) => {
start0_178 = i_1242;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1250, int _argc1244, V _a1246, V _a1247, V _a1248, V _a1249, V[] _rest1245) => {
return Call(down_240, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1251, int _argc1252, V taps_1258, V T_1259, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1273 = _mc;
IC[] _ic1286 = _ic;
V c_1260 = default;
V hs_1261 = default;
double hh_1262 = 0;
V ti_1263 = default;
double k_1264 = 0;
if (_self1251.IsNullish) _self1251 = GlobalV;
c_1260 = Object_assign(NewObj(0).V, b_179);
hs_1261 = InvokeC(hoops_182, "map", ref _mc1273[106], Fn((V _arrowThis1272, int _argc1265, V o_1271, V _a1268, V _a1269, V _a1270, V[] _rest1266) => {
return Object_assign(NewObj(0).V, o_1271);
}, 1, "", true));
hh_1262 = (1D / 120D);
ti_1263 = InvokeC(hs_1261, "findIndex", ref _mc1273[107], Fn((V _arrowThis1281, int _argc1274, V q_1280, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
IC[] _ic1282 = _ic;
return (!(Truthy(GetC(q_1280, "scored", ref _ic1282[462]))) ? V.True : V.False);
}, 1, "", true));
k_1264 = 0D;
{
double tt_1283 = 0;
tt_1283 = 0D;
while (true) {
if (!(Lt(((V)(tt_1283)), T_1259))) break;
V r_1285 = default;
while ((Lt(((V)(k_1264)), GetLen(taps_1258)) && (tt_1283 >= (ToNum(GetIdx(taps_1258, k_1264)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1260, "lock", ref _ic1286[463]), 0D))) {
SetC(c_1260, "vy", ((V)((-KICK_32))), ref _ic1286[464]);
}
k_1264++;
}
r_1285 = Call(step_224, V.Undef, c_1260, hs_1261, ((V)(hh_1262)), spd_200, (false ? V.True : V.False));
if (Truthy(r_1285)) {
return ((SEqN(r_1285, 1D) && !(Truthy(GetC(GetK(hs_1261, ti_1263), "touched", ref _ic1286[465])))) ? ((V)(2D)) : r_1285);
}
tt_1283 = (tt_1283 + hh_1262);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_239, V.Undef);
return api_241;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic44[466]);
at_42 = InvokeC(L_41, "findIndex", ref _mc1287[109], Fn((V _arrowThis1295, int _argc1288, V x_1294, V _a1291, V _a1292, V _a1293, V[] _rest1289) => {
IC[] _ic1296 = _ic;
return (SEqS(GetC(x_1294, "id", ref _ic1296[467]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _mc1287[110], Fn((V _arrowThis1304, int _argc1297, V x_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
IC[] _ic1305 = _ic;
return (SEqS(GetC(x_1303, "id", ref _ic1305[468]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _mc1287[112], Add(af_43, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_41, "splice", ref _mc1287[111], at_42, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
