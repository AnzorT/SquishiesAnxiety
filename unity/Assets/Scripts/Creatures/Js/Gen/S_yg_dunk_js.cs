// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:169), called directly
        static double H534(double n_535) { return ((n_535 < 3D) ? 1D : 2D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(469);
_mc = NewMC(124);
_sh = new Shape[96];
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
new string[] { "cx", "cy", "r", "fill" },
new string[] { "cx", "cy", "r", "fill" },
new string[] { "g", "k", "tw" },
new string[] { "d", "fill" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "stroke", "stroke-width", "stroke-linecap" },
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
MC[] _mc1596 = _mc;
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
InvokeC(YG_16, "add", ref _mc1596[119], NewObj(10).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self139, int _argc140, V ctx_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc1344 = _mc;
IC[] _ic859 = _ic;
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
V C_159 = default;
V P_160 = default;
V cloud_161 = default;
V BL_162 = default;
V tree_163 = default;
V LIVE_164 = default;
V MIDP_165 = default;
V PALE_166 = default;
V DOTS_167 = default;
V INK_168 = default;
V house_169 = default;
double FT_170 = 0;
V HS_171 = default;
double JT_172 = 0;
V hoopsB_173 = default;
V glow_174 = default;
V shK_175 = default;
V shB_176 = default;
V trailP_177 = default;
V slotA_178 = default;
V hoopsF_179 = default;
V slotB_180 = default;
V crownG_181 = default;
V coinsL_182 = default;
V ballB_183 = default;
V ballS_184 = default;
double R0_185 = 0;
V me_186 = default;
V start0_187 = default;
V b_188 = default;
V phase_189 = default;
V cam_190 = default;
V hoops_191 = default;
V coins_192 = default;
V smooth_193 = default;
V mult_194 = default;
V made_195 = default;
V real_196 = default;
V facing_197 = default;
V dead_198 = default;
V won_199 = default;
V tapped_200 = default;
V t_201 = default;
V trail_202 = default;
V trailT_203 = default;
V flapT_204 = default;
V denyT_205 = default;
V told_206 = default;
V kid_207 = default;
V wind_208 = default;
V spd_209 = default;
V dribU_210 = default;
V live_211 = default;
V crown_212 = default;
V bestRun_213 = default;
V ballIn_214 = default;
double lastTm_215 = 0;
V settled_216 = default;
V fly_217 = default;
V size_218 = default;
V multOf_219 = default;
V target_220 = default;
V X_221 = default;
V mkHoop_222 = default;
V nextHoop_223 = default;
V more_224 = default;
V sign_225 = default;
V @base_226 = default;
V drawHoop_227 = default;
V netD_228 = default;
V dropHoop_229 = default;
V pill_230 = default;
V pillXY_231 = default;
V speedFor_232 = default;
V step_233 = default;
V hit_234 = default;
V breakStreak_235 = default;
V scored_236 = default;
V spawnCoins_237 = default;
V react_238 = default;
V finish_239 = default;
V die_240 = default;
V champion_241 = default;
V rigAt_242 = default;
V dribble_243 = default;
V spotX_244 = default;
V updKid_245 = default;
V poseKid_246 = default;
V view_247 = default;
V reset_248 = default;
V down_249 = default;
V api_250 = default;
if (_self139.IsNullish) _self139 = GlobalV;
mkHoop_222 = Fn((V _self251, int _argc252, V i_258, V x_259, V y_260, V _a257, V[] _rest253) => {
IC[] _ic267 = _ic;
V k_261 = default;
double R_262 = 0;
V front_263 = default;
V face_264 = default;
double T_265 = 0;
V o_266 = default;
if (_self251.IsNullish) _self251 = GlobalV;
k_261 = Call(size_218, V.Undef, i_258);
R_262 = (RR_26 * ToNum(k_261));
front_263 = (GeN(i_258, FACE_29) ? V.True : V.False);
face_264 = Add(Add(x_259, ((V)(R_262))), ((V)(Min((7D * ToNum(k_261)), 8D))));
T_265 = (5D * ToNum(k_261));
o_266 = Lit(ref _sh[2], _ln[2], i_258, k_261, x_259, y_260, ((V)(R_262)), front_263, (SEqN(i_258, LAST_30) ? V.True : V.False), face_264, ((V)(T_265)), ((V)((ToNum(y_260) - (41D * ToNum(k_261))))), Add(y_260, ((V)((7D * ToNum(k_261))))), (Truthy(front_263) ? x_259 : Add(Add(face_264, ((V)(T_265))), ((V)((26D * ToNum(k_261)))))), (false ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)));
SetC(o_266, "end", (Truthy(front_263) ? Add(x_259, ((V)(R_262))) : Add(face_264, ((V)(T_265)))), ref _ic267[12]);
SetC(o_266, "left", ((V)((Truthy(front_263) ? (ToNum(x_259) - (41D * ToNum(k_261))) : (ToNum(x_259) - R_262)))), ref _ic267[13]);
SetC(o_266, "right", (Truthy(front_263) ? Add(x_259, ((V)((41D * ToNum(k_261))))) : Add(GetC(o_266, "pole", ref _ic267[14]), ((V)((16D * ToNum(k_261)))))), ref _ic267[15]);
Call(drawHoop_227, V.Undef, o_266);
return o_266;
return default;
}, 3, "mkHoop", false);
nextHoop_223 = Fn((V _self268, int _argc269, V p_275, V _a272, V _a273, V _a274, V[] _rest270) => {
IC[] _ic281 = _ic;
V i_276 = default;
V k_277 = default;
double f_278 = 0;
double v_279 = 0;
double x_280 = 0;
if (_self268.IsNullish) _self268 = GlobalV;
if (!(Truthy(p_275))) {
return Call(mkHoop_222, V.Undef, start0_187, Call(cl_18, V.Undef, ((V)(((LW_152 * (1D - LEAD_153)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_276 = Add(GetC(p_275, "i", ref _ic281[16]), ((V)(1D)));
k_277 = Call(size_218, V.Undef, i_276);
f_278 = Min(1D, (ToNum(i_276) / REAL_28));
v_279 = (55D + (25D * f_278));
x_280 = ((ToNum(Add(GetC(p_275, "end", ref _ic281[17]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_278)) + (RR_26 * ToNum(k_277)));
return Call(mkHoop_222, V.Undef, i_276, ((V)(x_280)), (SEqN(i_276, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_275, "y", ref _ic281[18]), Call(rand_38, V.Undef, ((V)((-v_279))), ((V)(v_279)))), ((V)(Max(84D, ((41D * ToNum(k_277)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_224 = Fn((V _self282, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc291 = _mc;
IC[] _ic290 = _ic;
V l_289 = default;
if (_self282.IsNullish) _self282 = GlobalV;
l_289 = GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D));
if (LtN(GetC(l_289, "i", ref _ic290[19]), LAST_30)) {
PushC(hoops_191, ref _mc291[3], Call(nextHoop_223, V.Undef, l_289));
}
return default;
}, 0, "more", false);
sign_225 = Fn((V _self292, int _argc293, V g_299, V txt_300, V x_301, V y_302, V[] _rest294) => {
IC[] _ic306 = _ic;
double w_305 = 0;
V fill_303 = default;
V ink_304 = default;
if (_self292.IsNullish) _self292 = GlobalV;
fill_303 = (_argc293 > 4 ? _rest294[0] : V.Undef);
ink_304 = (_argc293 > 5 ? _rest294[1] : V.Undef);
w_305 = ((ToNum(GetLen(txt_300)) * 6.2) + 12D);
x_301 = Add(x_301, ((V)(((w_305 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], Call(r2_21, V.Undef, ((V)((ToNum(x_301) - (w_305 / 2D))))), Call(r2_21, V.Undef, ((V)((ToNum(y_302) - 8D)))), Call(r2_21, V.Undef, ((V)(w_305))), ((V)(16D)), ((V)(8D)), fill_303, ((V)("#3d1268")), ((V)(1.5))), g_299);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[4], _ln[4], Call(r2_21, V.Undef, x_301), Call(r2_21, V.Undef, Add(y_302, ((V)(4D)))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), ((V)(11D)), ((V)("middle")), ink_304), g_299), "textContent", txt_300, ref _ic306[20]);
return default;
}, 6, "sign", false);
@base_226 = Fn((V _self307, int _argc308, V g_314, V o_315, V b0_316, V gy_317, V[] _rest309) => {
MC[] _mc330 = _mc;
IC[] _ic321 = _ic;
double fz_320 = 0;
V bw_318 = default;
V bh_319 = default;
if (_self307.IsNullish) _self307 = GlobalV;
bw_318 = (_argc308 > 4 ? _rest309[0] : V.Undef);
bh_319 = (_argc308 > 5 ? _rest309[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, b0_316), Call(r2_21, V.Undef, ((V)((ToNum(gy_317) - ToNum(bh_319))))), Call(r2_21, V.Undef, bw_318), Call(r2_21, V.Undef, bh_319), Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_319) / 2D), 5D)))), ((V)((Truthy(GetC(o_315, "gold", ref _ic321[21])) ? "#c98a00" : "#2c3e5c")))), g_314);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(b0_316, ((V)(2D)))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_317) - ToNum(bh_319)) + 1.5)))), Call(r2_21, V.Undef, ((V)((ToNum(bw_318) - 4D)))), Call(r2_21, V.Undef, ((V)((ToNum(bh_319) * 0.35)))), ((V)(2D)), ((V)((Truthy(GetC(o_315, "gold", ref _ic321[22])) ? "#ffd84a" : "#3f5a82")))), g_314);
InvokeC(Arr(Add(b0_316, ((V)(7D))), ((V)((ToNum(Add(b0_316, bw_318)) - 7D)))), "forEach", ref _mc330[4], Fn((V _arrowThis329, int _argc322, V wx_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, wx_328), Call(r2_21, V.Undef, ((V)((ToNum(gy_317) - 1.5)))), ((V)(3.2)), ((V)("#1d2a40"))), g_314);
}, 1, "", true));
fz_320 = Min((ToNum(bh_319) * 0.78), 9D);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, Add(b0_316, ((V)((ToNum(bw_318) / 2D))))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_317) - (ToNum(bh_319) * 0.42)) + (fz_320 * 0.36))))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), Call(r2_21, V.Undef, ((V)(fz_320))), ((V)("middle")), ((V)((Truthy(GetC(o_315, "gold", ref _ic321[24])) ? "#4a2f00" : "#ffffff")))), g_314), "textContent", ((V)(ToStrS(Add(GetC(o_315, "i", ref _ic321[23]), ((V)(1D)))))), ref _ic321[25]);
return default;
}, 6, "base", false);
drawHoop_227 = Fn((V _self331, int _argc332, V o_338, V _a335, V _a336, V _a337, V[] _rest333) => {
MC[] _mc376 = _mc;
IC[] _ic346 = _ic;
V g_339 = default;
V k_340 = default;
double gy_341 = 0;
double sk_342 = 0;
V L_343 = default;
V ry_344 = default;
V f_345 = default;
if (_self331.IsNullish) _self331 = GlobalV;
g_339 = SetC(o_338, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_173), ref _ic346[26]);
k_340 = GetC(o_338, "k", ref _ic346[27]);
gy_341 = GROUND_24;
sk_342 = System.Math.Sqrt(ToNum(k_340));
L_343 = Fn((V _arrowThis354, int _argc347, V x_353, V _a350, V _a351, V _a352, V[] _rest348) => {
IC[] _ic355 = _ic;
return ((V)((ToNum(x_353) - ToNum(GetC(o_338, "x", ref _ic355[28])))));
}, 1, "", true);
if (!(Truthy(GetC(o_338, "front", ref _ic346[29])))) {
V px_356 = default;
double pw_357 = 0;
double armY_358 = 0;
V bx_359 = default;
double bw_360 = 0;
double bh_361 = 0;
double b0_362 = 0;
double ph_363 = 0;
V x0_364 = default;
V w_365 = default;
V y0_366 = default;
double h_367 = 0;
px_356 = Call(L_343, V.Undef, GetC(o_338, "pole", ref _ic346[30]));
pw_357 = (3D + (1.6 * ToNum(k_340)));
armY_358 = (ToNum(GetC(o_338, "y", ref _ic346[31])) - (19D * ToNum(k_340)));
bx_359 = Call(L_343, V.Undef, Add(GetC(o_338, "face", ref _ic346[32]), GetC(o_338, "T", ref _ic346[33])));
bw_360 = (40D * ToNum(k_340));
bh_361 = (11D * sk_342);
b0_362 = (ToNum(px_356) - (bw_360 * 0.62));
ph_363 = (((gy_341 - armY_358) + (10D * ToNum(k_340))) - (bh_361 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[9], _ln[9], Call(r2_21, V.Undef, ((V)((ToNum(px_356) - (bw_360 * 0.12))))), ((V)((gy_341 + 3D))), Call(r2_21, V.Undef, ((V)((bw_360 * 0.6)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_339);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[10], _ln[10], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_356)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_341 - bh_361) - (34D * ToNum(k_340))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_362 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_341 - (bh_361 * 0.6)))))).End())), ((V)("#4a4452")), Call(r2_21, V.Undef, ((V)((pw_357 * 0.55)))), ((V)("round"))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[11], _ln[11], Call(r2_21, V.Undef, ((V)((ToNum(px_356) - (pw_357 / 2D))))), Call(r2_21, V.Undef, ((V)((armY_358 - (10D * ToNum(k_340)))))), Call(r2_21, V.Undef, ((V)(pw_357))), Call(r2_21, V.Undef, ((V)(ph_363))), ((V)("#3a3340"))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[12], _ln[12], Call(r2_21, V.Undef, ((V)(((ToNum(px_356) - (pw_357 / 2D)) + (pw_357 * 0.15))))), Call(r2_21, V.Undef, ((V)((armY_358 - (10D * ToNum(k_340)))))), Call(r2_21, V.Undef, ((V)((pw_357 * 0.22)))), Call(r2_21, V.Undef, ((V)(ph_363))), ((V)("#ffffff")), ((V)(0.18))), g_339);
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _mc376[5], Fn((V _arrowThis375, int _argc368, V dy_374, V _a371, V _a372, V _a373, V[] _rest369) => {
return Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, bx_359)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_358 + (ToNum(dy_374) * ToNum(k_340))))))).S("L").V(Call(r2_21, V.Undef, px_356)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_358 + ((ToNum(dy_374) - 3D) * ToNum(k_340))))))).End())), ((V)("#3a3340")), Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (2.2 * sk_342))))), ((V)("round"))), g_339);
}, 1, "", true));
Call(@base_226, V.Undef, g_339, o_338, ((V)(b0_362)), ((V)(gy_341)), ((V)(bw_360)), ((V)(bh_361)));
if (SEqN(GetC(o_338, "i", ref _ic346[34]), REAL_28)) {
Call(sign_225, V.Undef, g_339, ((V)("Real size!")), px_356, ((V)(((gy_341 - bh_361) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_364 = Call(L_343, V.Undef, GetC(o_338, "face", ref _ic346[35]));
w_365 = GetC(o_338, "T", ref _ic346[36]);
y0_366 = GetC(o_338, "top", ref _ic346[37]);
h_367 = (ToNum(GetC(o_338, "bot", ref _ic346[38])) - ToNum(GetC(o_338, "top", ref _ic346[39])));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[14], _ln[14], Call(r2_21, V.Undef, GetC(o_338, "RR", ref _ic346[40])), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "y", ref _ic346[41])) - (1.5 * ToNum(k_340)))))), Call(r2_21, V.Undef, ((V)(((ToNum(x0_364) - ToNum(GetC(o_338, "RR", ref _ic346[42]))) + (1D / s_151))))), Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_340))))), ((V)("#3a3340"))), g_339);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[15], _ln[15], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "RR", ref _ic346[43])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_338, "y", ref _ic346[44]))).S("L").V(Call(r2_21, V.Undef, Add(x0_364, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_338, "y", ref _ic346[45]), ((V)((6D * ToNum(k_340))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_364, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_338, "y", ref _ic346[46]), ((V)((3D * ToNum(k_340))))))).S("Z").End())), ((V)("#3a3340"))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[16], _ln[16], Call(r2_21, V.Undef, x0_364), Call(r2_21, V.Undef, y0_366), Call(r2_21, V.Undef, w_365), Call(r2_21, V.Undef, ((V)(h_367))), Call(r2_21, V.Undef, ((V)(Min((ToNum(w_365) / 2D), 2.5)))), ((V)("#f7fbff")), ((V)("#e8473a")), Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.4 * sk_342)))))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[17], _ln[17], Call(r2_21, V.Undef, x0_364), Call(r2_21, V.Undef, Add(y0_366, ((V)((h_367 * 0.52))))), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(w_365) * 0.35))))), Call(r2_21, V.Undef, ((V)((h_367 * 0.3)))), ((V)("#e8473a"))), g_339);
} else {
double pw_377 = 0;
double bw_378 = 0;
double bh_379 = 0;
V py_380 = default;
double ph_381 = 0;
V lw_382 = default;
V ink_383 = default;
pw_377 = (3D + (1.6 * ToNum(k_340)));
bw_378 = (34D * ToNum(k_340));
bh_379 = (11D * sk_342);
py_380 = Add(GetC(o_338, "top", ref _ic346[47]), ((V)((20D * ToNum(k_340)))));
ph_381 = ((gy_341 - ToNum(py_380)) - (bh_379 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)((gy_341 + 3D))), Call(r2_21, V.Undef, ((V)((bw_378 * 0.75)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, ((V)(((-pw_377) / 2D)))), Call(r2_21, V.Undef, py_380), Call(r2_21, V.Undef, ((V)(pw_377))), Call(r2_21, V.Undef, ((V)(ph_381))), ((V)((Truthy(GetC(o_338, "gold", ref _ic346[48])) ? "#b98a1a" : "#3a3340")))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[20], _ln[20], Call(r2_21, V.Undef, ((V)((((-pw_377) / 2D) + (pw_377 * 0.15))))), Call(r2_21, V.Undef, py_380), Call(r2_21, V.Undef, ((V)((pw_377 * 0.22)))), Call(r2_21, V.Undef, ((V)(ph_381))), ((V)("#ffffff")), ((V)(0.18))), g_339);
Call(@base_226, V.Undef, g_339, o_338, ((V)(((-bw_378) / 2D))), ((V)(gy_341)), ((V)(bw_378)), ((V)(bh_379)));
if (SEqN(GetC(o_338, "i", ref _ic346[49]), FACE_29)) {
Call(sign_225, V.Undef, g_339, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_341 - bh_379) - 18D))), ((V)("#ff8fb8")), ((V)("#3d1268")));
}
if (Truthy(GetC(o_338, "gold", ref _ic346[50]))) {
Call(sign_225, V.Undef, g_339, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_341 - bh_379) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_382 = Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (2.2 * sk_342)))));
ink_383 = ((V)((Truthy(GetC(o_338, "gold", ref _ic346[51])) ? "#b97a00" : "#e8473a")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_340))))), Call(r2_21, V.Undef, GetC(o_338, "top", ref _ic346[52])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_340))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "bot", ref _ic346[53])) - ToNum(GetC(o_338, "top", ref _ic346[54])))))), ((V)(3D)), ((V)((Truthy(GetC(o_338, "gold", ref _ic346[55])) ? "url(#dkGold)" : "#f7fbff"))), ((V)((Truthy(GetC(o_338, "gold", ref _ic346[56])) ? 1D : 0.94))), ink_383, lw_382), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_340))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "y", ref _ic346[57])) - (20D * ToNum(k_340)))))), Call(r2_21, V.Undef, ((V)((26D * ToNum(k_340))))), Call(r2_21, V.Undef, ((V)((19D * ToNum(k_340))))), ((V)("none")), ink_383, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.6 * sk_342)))))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_340))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "y", ref _ic346[58])) - (4D * ToNum(k_340)))))), Call(r2_21, V.Undef, ((V)((10D * ToNum(k_340))))), Call(r2_21, V.Undef, ((V)((4D * ToNum(k_340))))), ((V)("#3a3340"))), g_339);
if (Truthy(GetC(o_338, "gold", ref _ic346[59]))) {
V y_384 = default;
V tr_385 = default;
y_384 = GetC(o_338, "top", ref _ic346[60]);
tr_385 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[24], _ln[24], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_384)).S(")").End()))), g_339);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[25], _ln[25], ((V)((-9D))), ((V)((-5D))), ((V)(18D)), ((V)(5D)), ((V)(1.5)), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4))), tr_385);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], ((V)((-2D))), ((V)((-11D))), ((V)(4D)), ((V)(6D)), ((V)("#ffd84a"))), tr_385);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[27], _ln[27], ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4))), tr_385);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc376[6], Fn((V _arrowThis393, int _argc386, V sd_392, V _a389, V _a390, V _a391, V[] _rest387) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[28], _ln[28], ((V)((ToNum(sd_392) * 12D))), ((V)((-21D))), ((V)(4D)), ((V)("none")), ((V)("#b97a00")), ((V)(1.4))), tr_385);
}, 1, "", true));
{
double i_394 = 0;
i_394 = 0D;
while (true) {
if (!((i_394 < 5D))) break;
double a_396 = 0;
double x_397 = 0;
double yy_398 = 0;
a_396 = (i_394 * 1.26);
x_397 = (FdLibm.Cos(a_396) * 48D);
yy_398 = (10D + (FdLibm.Sin(a_396) * 30D));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[29], _ln[29], ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_397)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_398)))).S(")").End())), ((V)("#fff6a8"))), tr_385);
i_394++;
}
}
}
}
ry_344 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_338, "RR", ref _ic346[61])) * 0.24))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_338, "RR", ref _ic346[62]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_338, "y", ref _ic346[63]))).S("A").V(Call(r2_21, V.Undef, GetC(o_338, "RR", ref _ic346[64]))).S(" ").V(ry_344).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_338, "RR", ref _ic346[65]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_338, "y", ref _ic346[66]))).End())), ((V)("none")), ((V)((Truthy(GetC(o_338, "gold", ref _ic346[67])) ? "#c99512" : "#c85a1c"))), Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (ToNum(GetC(o_338, "RR", ref _ic346[68])) * 0.16))))), ((V)("round"))), g_339);
f_345 = SetC(o_338, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_179), ref _ic346[69]);
SetC(o_338, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], Call(netD_228, V.Undef, o_338), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(GetC(o_338, "RR", ref _ic346[70])) * 0.06))))), ((V)("round"))), f_345), ref _ic346[71]);
SetC(o_338, "netSw", ((V)(0D)), ref _ic346[72]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[32], _ln[32], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_338, "RR", ref _ic346[73]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_338, "y", ref _ic346[74]))).S("A").V(Call(r2_21, V.Undef, GetC(o_338, "RR", ref _ic346[75]))).S(" ").V(ry_344).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_338, "RR", ref _ic346[76]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_338, "y", ref _ic346[77]))).End())), ((V)("none")), ((V)((Truthy(GetC(o_338, "gold", ref _ic346[78])) ? "#ffd23a" : "#f07a2e"))), Call(r2_21, V.Undef, ((V)(Max((2.5 / s_151), (ToNum(GetC(o_338, "RR", ref _ic346[79])) * 0.18))))), ((V)("round"))), f_345);
return default;
}, 1, "drawHoop", false);
netD_228 = Fn((V _self399, int _argc400, V o_406, V _a403, V _a404, V _a405, V[] _rest401) => {
IC[] _ic413 = _ic;
V R_407 = default;
V y_408 = default;
V sw_409 = default;
double d_410 = 0;
double bw_411 = 0;
JsStrBuf p_412 = null;
if (_self399.IsNullish) _self399 = GlobalV;
R_407 = GetC(o_406, "RR", ref _ic413[80]);
y_408 = GetC(o_406, "y", ref _ic413[81]);
sw_409 = GetC(o_406, "sway", ref _ic413[82]);
d_410 = ((ToNum(R_407) * 1.15) * (1D + (ToNum(sw_409) * 0.25)));
bw_411 = ((ToNum(R_407) * 0.58) * (1D - (ToNum(sw_409) * 0.15)));
p_412 = JsStrBuf.Local("");
{
double i_414 = 0;
i_414 = 0D;
while (true) {
if (!((i_414 <= 6D))) break;
double u_416 = 0;
u_416 = (i_414 / 6D);
p_412.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_407)) + ((2D * ToNum(R_407)) * u_416)))))).S(" ").V(Call(r2_21, V.Undef, y_408)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_411) + ((2D * bw_411) * u_416)) + ((ToNum(sw_409) * ToNum(R_407)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_408, ((V)(d_410)))));
i_414++;
}
}
{
double j_417 = 0;
j_417 = 1D;
while (true) {
if (!((j_417 <= 2D))) break;
double f_419 = 0;
V w_420 = default;
f_419 = (j_417 / 3D);
w_420 = Call(lerp_19, V.Undef, R_407, ((V)(bw_411)), ((V)(f_419)));
p_412.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_420)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_408, ((V)((d_410 * f_419)))))).S("L").V(Call(r2_21, V.Undef, w_420)).S(" ").V(Call(r2_21, V.Undef, Add(y_408, ((V)((d_410 * f_419))))));
j_417++;
}
}
return ((V)(p_412.Str));
return default;
}, 1, "netD", false);
dropHoop_229 = Fn((V _self421, int _argc422, V o_428, V _a425, V _a426, V _a427, V[] _rest423) => {
MC[] _mc430 = _mc;
IC[] _ic429 = _ic;
if (_self421.IsNullish) _self421 = GlobalV;
InvokeC(GetC(o_428, "gB", ref _ic429[83]), "remove", ref _mc430[7]);
InvokeC(GetC(o_428, "gF", ref _ic429[84]), "remove", ref _mc430[8]);
return default;
}, 1, "dropHoop", false);
pill_230 = Fn((V _self431, int _argc432, V _a434, V _a435, V _a436, V _a437, V[] _rest433) => {
MC[] _mc440 = _mc;
IC[] _ic439 = _ic;
V o_438 = default;
if (_self431.IsNullish) _self431 = GlobalV;
o_438 = Call(target_220, V.Undef);
InvokeC(ctx_146, "timer", ref _mc440[9], ((V)(JsStrBuf.Begin().S((GtN(mult_194, 1D) ? "\u00d72 \u00b7 " : "")).S("Hoop ").V((Truthy(o_438) ? Add(GetC(o_438, "i", ref _ic439[85]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())));
return default;
}, 0, "pill", false);
pillXY_231 = FnTup((V _self441, int _argc442, V _a444, V _a445, V _a446, V _a447, V[] _rest443) => {
MC[] _mc453 = _mc;
IC[] _ic452 = _ic;
if (_self441.IsNullish) _self441 = GlobalV;
try {
V st_448 = default;
V p_449 = default;
V r_450 = default;
V R_451 = default;
st_448 = GetC(fg_148, "parentNode", ref _ic452[86]);
p_449 = InvokeC(st_448, "querySelector", ref _mc453[10], ((V)(".yg-score")));
r_450 = (p_449 is var _t454 && !Truthy(_t454) ? _t454 : InvokeC(p_449, "getBoundingClientRect", ref _mc453[11]));
R_451 = InvokeC(st_448, "getBoundingClientRect", ref _mc453[12]);
if (Truthy(((r_450 is var _t455 && !Truthy(_t455) ? _t455 : (GtN(GetC(r_450, "width", ref _ic452[87]), 0D) ? V.True : V.False)) is var _t456 && !Truthy(_t456) ? _t456 : (GtN(GetC(R_451, "width", ref _ic452[88]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_450, "left", ref _ic452[89]), ((V)((ToNum(GetC(r_450, "width", ref _ic452[90])) / 2D))))) - ToNum(GetC(R_451, "left", ref _ic452[91]))) / ToNum(GetC(R_451, "width", ref _ic452[92]))) * ToNum(W_149)))), ((V)((((ToNum(Add(GetC(r_450, "top", ref _ic452[93]), ((V)((ToNum(GetC(r_450, "height", ref _ic452[94])) / 2D))))) - ToNum(GetC(R_451, "top", ref _ic452[95]))) / ToNum(GetC(R_451, "height", ref _ic452[96]))) * ToNum(H_150)))));
}
} catch (System.Exception _ex457) {
V e_458 = default;
e_458 = Caught(_ex457);

}
return new Tup(((V)((ToNum(W_149) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_233 = Fn((V _self459, int _argc460, V b_466, V hs_467, V h_468, V @base_469, V[] _rest461) => {
MC[] _mc476 = _mc;
IC[] _ic474 = _ic;
double r_471 = 0;
V py_472 = default;
double res_473 = 0;
V lv_470 = default;
if (_self459.IsNullish) _self459 = GlobalV;
lv_470 = (_argc460 > 4 ? _rest461[0] : V.Undef);
r_471 = RB_25;
py_472 = GetC(b_466, "y", ref _ic474[97]);
if (GtN(GetC(b_466, "free", ref _ic474[98]), 0D)) {
OpSetC(b_466, "free", 1, h_468, ref _ic474[99]);
if (LeN(GetC(b_466, "free", ref _ic474[100]), 0D)) {
SetC(b_466, "kx", ((V)((ToNum(GetC(b_466, "vx", ref _ic474[101])) - ToNum(@base_469)))), ref _ic474[102]);
}
} else {
OpSetC(b_466, "kx", 2, ((V)(Pow(0.1, ToNum(h_468)))), ref _ic474[103]);
SetC(b_466, "vx", (Truthy(GetC(b_466, "dead", ref _ic474[106])) ? ((V)((ToNum(GetC(b_466, "vx", ref _ic474[104])) * 0.995))) : Add(@base_469, GetC(b_466, "kx", ref _ic474[105]))), ref _ic474[107]);
}
SetC(b_466, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_466, "vy", ref _ic474[108]), ((V)((GRAV_31 * ToNum(h_468))))))))), ref _ic474[109]);
OpSetC(b_466, "x", 0, ((V)((ToNum(GetC(b_466, "vx", ref _ic474[110])) * ToNum(h_468)))), ref _ic474[111]);
OpSetC(b_466, "y", 0, ((V)((ToNum(GetC(b_466, "vy", ref _ic474[112])) * ToNum(h_468)))), ref _ic474[113]);
OpSetC(b_466, "rot", 0, ((V)(((ToNum(GetC(b_466, "vx", ref _ic474[114])) * ToNum(h_468)) / r_471))), ref _ic474[115]);
if (GtN(GetC(b_466, "y", ref _ic474[116]), (GROUND_24 - r_471))) {
SetC(b_466, "y", ((V)((GROUND_24 - r_471))), ref _ic474[117]);
if (GtN(GetC(b_466, "vy", ref _ic474[118]), 0D)) {
if (Truthy((lv_470 is var _t475 && !Truthy(_t475) ? _t475 : (GtN(GetC(b_466, "vy", ref _ic474[119]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _mc476[13]);
}
SetC(b_466, "vy", ((V)(((-ToNum(GetC(b_466, "vy", ref _ic474[120]))) * 0.5))), ref _ic474[121]);
}
}
if (LtN(GetC(b_466, "y", ref _ic474[122]), r_471)) {
SetC(b_466, "y", ((V)(r_471)), ref _ic474[123]);
SetC(b_466, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_466, "vy", ref _ic474[124]))) * 0.3))), ref _ic474[125]);
}
if ((GeN(GetC(b_466, "lock", ref _ic474[126]), 0D) && GtN(OpSetC(b_466, "lockT", 0, h_468, ref _ic474[127]), 3D))) {
SetC(b_466, "lock", ((V)((-1D))), ref _ic474[128]);
}
res_473 = 0D;
{
foreach (V _k477 in new JsIter(hs_467)) {
V o_478 = default;
o_478 = _k477;
JsStrBuf why_479 = null;
if ((GtN(Add(GetC(b_466, "x", ref _ic474[129]), ((V)(r_471))), ((ToNum(GetC(o_478, "x", ref _ic474[130])) - ToNum(GetC(o_478, "RR", ref _ic474[131]))) - 8D)) && Lt(((V)((ToNum(GetC(b_466, "x", ref _ic474[132])) - r_471))), Add(GetC(o_478, "end", ref _ic474[133]), ((V)(8D)))))) {
double rt_480 = 0;
rt_480 = (ToNum(GetC(o_478, "RR", ref _ic474[134])) * 0.09);
Call(hit_234, V.Undef, b_466, ((V)((ToNum(GetC(o_478, "x", ref _ic474[135])) - ToNum(GetC(o_478, "RR", ref _ic474[136]))))), GetC(o_478, "y", ref _ic474[137]), ((V)((ToNum(GetC(o_478, "x", ref _ic474[138])) - ToNum(GetC(o_478, "RR", ref _ic474[139]))))), GetC(o_478, "y", ref _ic474[140]), ((V)((r_471 + rt_480))), ((V)(0.55)), o_478, @base_469, lv_470, (false ? V.True : V.False));
Call(hit_234, V.Undef, b_466, Add(GetC(o_478, "x", ref _ic474[141]), GetC(o_478, "RR", ref _ic474[142])), GetC(o_478, "y", ref _ic474[143]), Add(GetC(o_478, "x", ref _ic474[144]), GetC(o_478, "RR", ref _ic474[145])), GetC(o_478, "y", ref _ic474[146]), ((V)((r_471 + rt_480))), ((V)(0.55)), o_478, @base_469, lv_470, (false ? V.True : V.False));
if (!(Truthy(GetC(o_478, "front", ref _ic474[147])))) {
Call(hit_234, V.Undef, b_466, GetC(o_478, "face", ref _ic474[148]), GetC(o_478, "top", ref _ic474[149]), Add(GetC(o_478, "face", ref _ic474[150]), GetC(o_478, "T", ref _ic474[151])), GetC(o_478, "bot", ref _ic474[152]), ((V)(r_471)), ((V)(0.5)), o_478, @base_469, lv_470, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_478, "scored", ref _ic474[153]) is var _t481 && Truthy(_t481) ? _t481 : GetC(b_466, "dead", ref _ic474[154])) is var _t482 && Truthy(_t482) ? _t482 : ((V)(res_473))))) {
continue;
}
if ((((Lt(py_472, GetC(o_478, "y", ref _ic474[155])) && Ge(GetC(b_466, "y", ref _ic474[156]), GetC(o_478, "y", ref _ic474[157]))) && GtN(GetC(b_466, "vy", ref _ic474[158]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_466, "x", ref _ic474[159])) - ToNum(GetC(o_478, "x", ref _ic474[160])))))), GetC(o_478, "RR", ref _ic474[161])))) {
SetC(o_478, "scored", (true ? V.True : V.False), ref _ic474[162]);
res_473 = 1D;
if (SEq(GetC(b_466, "lock", ref _ic474[163]), GetC(o_478, "i", ref _ic474[164]))) {
SetC(b_466, "lock", ((V)((-1D))), ref _ic474[165]);
}
if (Truthy(lv_470)) {
Call(scored_236, V.Undef, o_478);
}
continue;
}
why_479 = JsStrBuf.Local("");
if ((SEq(GetC(b_466, "lock", ref _ic474[166]), GetC(o_478, "i", ref _ic474[167])) && Gt(GetC(b_466, "y", ref _ic474[168]), Add(GetC(o_478, "y", ref _ic474[169]), ((V)(r_471)))))) {
why_479.Set((Truthy(GetC(o_478, "rim", ref _ic474[170])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_466, "y", ref _ic474[171])) - r_471))), GetC(o_478, "y", ref _ic474[172])) && GtN(GetC(b_466, "x", ref _ic474[173]), (ToNum(GetC(o_478, "x", ref _ic474[174])) - ToNum(GetC(o_478, "RR", ref _ic474[175])))))) {
why_479.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_466, "x", ref _ic474[176])) - r_471))), Add(GetC(o_478, "end", ref _ic474[177]), ((V)(2D))))) {
why_479.Set((Truthy(GetC(o_478, "front", ref _ic474[180])) ? "Too far!" : (Lt(GetC(b_466, "y", ref _ic474[178]), GetC(o_478, "top", ref _ic474[179])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_479.Str).Length != 0)) {
res_473 = (-1D);
if (Truthy(lv_470)) {
Call(die_240, V.Undef, o_478, ((V)(why_479.Str)));
}
}
}
}
return ((V)(res_473));
return default;
}, 5, "step", false);
hit_234 = Fn((V _self483, int _argc484, V b_490, V x0_491, V y0_492, V x1_493, V[] _rest485) => {
MC[] _mc511 = _mc;
IC[] _ic507 = _ic;
V cx_501 = default;
V cy_502 = default;
double nx_503 = 0;
double ny_504 = 0;
double d_505 = 0;
double vn_506 = 0;
V y1_494 = default;
V m_495 = default;
V e_496 = default;
V o_497 = default;
V @base_498 = default;
V lv_499 = default;
V board_500 = default;
if (_self483.IsNullish) _self483 = GlobalV;
y1_494 = (_argc484 > 4 ? _rest485[0] : V.Undef);
m_495 = (_argc484 > 5 ? _rest485[1] : V.Undef);
e_496 = (_argc484 > 6 ? _rest485[2] : V.Undef);
o_497 = (_argc484 > 7 ? _rest485[3] : V.Undef);
@base_498 = (_argc484 > 8 ? _rest485[4] : V.Undef);
lv_499 = (_argc484 > 9 ? _rest485[5] : V.Undef);
board_500 = (_argc484 > 10 ? _rest485[6] : V.Undef);
cx_501 = Call(cl_18, V.Undef, GetC(b_490, "x", ref _ic507[181]), x0_491, x1_493);
cy_502 = Call(cl_18, V.Undef, GetC(b_490, "y", ref _ic507[182]), y0_492, y1_494);
nx_503 = (ToNum(GetC(b_490, "x", ref _ic507[183])) - ToNum(cx_501));
ny_504 = (ToNum(GetC(b_490, "y", ref _ic507[184])) - ToNum(cy_502));
d_505 = Hypot(nx_503, ny_504);
if (Ge(((V)(d_505)), m_495)) {
return default;
}
if ((d_505 < 0.000001)) {
nx_503 = (-1D);
ny_504 = 0D;
SetC(b_490, "x", ((V)((ToNum(x0_491) - ToNum(m_495)))), ref _ic507[185]);
} else {
nx_503 = (nx_503 / d_505);
ny_504 = (ny_504 / d_505);
OpSetC(b_490, "x", 0, ((V)((nx_503 * (ToNum(m_495) - d_505)))), ref _ic507[186]);
OpSetC(b_490, "y", 0, ((V)((ny_504 * (ToNum(m_495) - d_505)))), ref _ic507[187]);
}
vn_506 = ((ToNum(GetC(b_490, "vx", ref _ic507[188])) * nx_503) + (ToNum(GetC(b_490, "vy", ref _ic507[189])) * ny_504));
if ((vn_506 >= 0D)) {
return default;
}
OpSetC(b_490, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_496)) * vn_506) * nx_503))), ref _ic507[190]);
OpSetC(b_490, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_496)) * vn_506) * ny_504))), ref _ic507[191]);
if (Truthy((board_500 is var _t508 && !Truthy(_t508) ? _t508 : ((nx_503 < (-0.7)) ? V.True : V.False)))) {
SetC(b_490, "free", ((V)(0.55)), ref _ic507[192]);
SetC(b_490, "vx", ((V)(Max(ToNum(GetC(b_490, "vx", ref _ic507[193])), (-75D)))), ref _ic507[194]);
}
if (GtN(GetC(b_490, "free", ref _ic507[195]), 0D)) {
SetC(b_490, "kx", ((V)(0D)), ref _ic507[196]);
} else {
SetC(b_490, "kx", ((V)((ToNum(GetC(b_490, "vx", ref _ic507[197])) - ToNum(@base_498)))), ref _ic507[198]);
}
SetC(o_497, "touched", (true ? V.True : V.False), ref _ic507[199]);
if (Truthy(board_500)) {
SetC(o_497, "board", (true ? V.True : V.False), ref _ic507[200]);
} else {
SetC(o_497, "rim", (true ? V.True : V.False), ref _ic507[201]);
}
if (!(Truthy(GetC(o_497, "scored", ref _ic507[202])))) {
if (!SEq(GetC(b_490, "lock", ref _ic507[203]), GetC(o_497, "i", ref _ic507[204]))) {
SetC(b_490, "lock", GetC(o_497, "i", ref _ic507[205]), ref _ic507[206]);
SetC(b_490, "lockT", ((V)(0D)), ref _ic507[207]);
}
if (Truthy((lv_499 is var _t509 && !Truthy(_t509) ? _t509 : (!(Truthy(GetC(o_497, "broke", ref _ic507[208]))) ? V.True : V.False)))) {
SetC(o_497, "broke", (true ? V.True : V.False), ref _ic507[209]);
Call(breakStreak_235, V.Undef);
}
}
if (Truthy((lv_499 is var _t510 && !Truthy(_t510) ? _t510 : (((-vn_506) > 50D) ? V.True : V.False)))) {
if (Truthy(board_500)) {
InvokeC(SFX_22, "thud", ref _mc511[14]);
} else {
InvokeC(SFX_22, "clang", ref _mc511[15]);
}
}
return default;
}, 11, "hit", false);
breakStreak_235 = Fn((V _self512, int _argc513, V _a515, V _a516, V _a517, V _a518, V[] _rest514) => {
MC[] _mc519 = _mc;
if (_self512.IsNullish) _self512 = GlobalV;
if ((!(Truthy(smooth_193)) && SEqN(mult_194, 1D))) {
return default;
}
if (GtN(mult_194, 1D)) {
InvokeC(SFX_22, "miss", ref _mc519[16]);
InvokeC(ctx_146, "toast", ref _mc519[17], ((V)("Double lost")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffb3c0")));
}
smooth_193 = ((V)(0D));
mult_194 = ((V)(1D));
Call(pill_230, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_236 = Fn((V _self520, int _argc521, V o_527, V _a524, V _a525, V _a526, V[] _rest522) => {
MC[] _mc550 = _mc;
IC[] _ic532 = _ic;
V smoothNow_528 = default;
V sx_529 = default;
double sy_530 = 0;
double got_531 = 0;
if (_self520.IsNullish) _self520 = GlobalV;
SetC(o_527, "sway", ((V)(1D)), ref _ic532[210]);
PostInc(ref made_195, 1D);
smoothNow_528 = (!(Truthy(GetC(o_527, "touched", ref _ic532[211]))) ? V.True : V.False);
sx_529 = Call(X_221, V.Undef, GetC(o_527, "x", ref _ic532[212]));
sy_530 = (ToNum(GetC(o_527, "y", ref _ic532[213])) * s_151);
if (Truthy(smoothNow_528)) {
double m_533 = 0;
PostInc(ref smooth_193, 1D);
m_533 = H534(ToNum(smooth_193));
if (Gt(((V)(m_533)), mult_194)) {
mult_194 = ((V)(m_533));
Call(GV("setTimeout", ref _ic532[214]), V.Undef, Fn((V _arrowThis549, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
return Invoke(ctx_146, "toast", ((V)("Double coins!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_146, "toast", ref _mc550[18], ((V)((GtN(mult_194, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_193).S("/3").End()))), sx_529, ((V)((sy_530 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_146, "burst", sx_529, ((V)(sy_530)), ((V)("star")), ((V)(10D)), Lit(ref _sh[33], _ln[33], ((V)(110D)), ((V)(0.6)), ((V)(160D))));
}
got_531 = (COIN_36 * ToNum(mult_194));
coins_192 = Add(coins_192, ((V)(got_531)));
Call(spawnCoins_237, V.Undef, sx_529, ((V)(sy_530)), ((V)(got_531)));
InvokeC(SFX_22, "swish", ref _mc550[19]);
Call(GV("setTimeout", ref _ic532[217]), V.Undef, GetC(SFX_22, "score", ref _ic532[216]), ((V)(80D)));
Call(react_238, V.Undef, ((V)("cheer")), smoothNow_528);
if ((SEqN(GetC(o_527, "k", ref _ic532[218]), 1D) && !(Truthy(real_196)))) {
real_196 = ((V)(1D));
Call(GV("setTimeout", ref _ic532[219]), V.Undef, Fn((V _arrowThis565, int _argc559, V _a561, V _a562, V _a563, V _a564, V[] _rest560) => {
MC[] _mc566 = _mc;
return InvokeC(ctx_146, "toast", ref _mc566[21], ((V)("Real-size hoops now!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_195, bestRun_213)) {
bestRun_213 = made_195;
try {
InvokeC(GV("localStorage", ref _ic532[220]), "setItem", ref _mc550[22], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_195))));
} catch (System.Exception _ex567) {
V e_568 = default;
e_568 = Caught(_ex567);

}
}
if (Truthy(GetC(o_527, "gold", ref _ic532[221]))) {
Call(champion_241, V.Undef, o_527);
}
Call(pill_230, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_237 = Fn((V _self569, int _argc570, V sx_576, V sy_577, V val_578, V _a575, V[] _rest571) => {
MC[] _mc588 = _mc;
V tx_579 = default;
V ty_580 = default;
double n_581 = 0;
V left_582 = default;
if (_self569.IsNullish) _self569 = GlobalV;
{ Tup _t583 = CallT(pillXY_231, V.Undef).Listed();
tx_579 = _t583.Get(0);
ty_580 = _t583.Get(1);
}
n_581 = (GeN(val_578, 4D) ? 3D : 2D);
left_582 = val_578;
{
double i_584 = 0;
i_584 = 0D;
while (true) {
if (!((i_584 < n_581))) break;
V v_586 = default;
V g_587 = default;
v_586 = ((i_584 == (n_581 - 1D)) ? left_582 : ((V)(System.Math.Floor((ToNum(val_578) / n_581)))));
left_582 = ((V)((ToNum(left_582) - ToNum(v_586))));
g_587 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_182);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[34], _ln[34], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_587);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[35], _ln[35], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_587);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[36], _ln[36], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_587);
PushC(fly_217, ref _mc588[23], Lit(ref _sh[37], _ln[37], g_587, Add(sx_576, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_577, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_579, ty_580, ((V)(((-i_584) * 0.08))), ((V)(0.62)), v_586));
i_584++;
}
}
return default;
}, 3, "spawnCoins", false);
react_238 = Fn((V _self589, int _argc590, V st_596, V big_597, V _a594, V _a595, V[] _rest591) => {
IC[] _ic598 = _ic;
if (_self589.IsNullish) _self589 = GlobalV;
SetC(kid_207, "st", st_596, ref _ic598[222]);
SetC(kid_207, "t", ((V)(0D)), ref _ic598[223]);
SetC(kid_207, "big", (!(!(Truthy(big_597))) ? V.True : V.False), ref _ic598[224]);
return default;
}, 2, "react", false);
finish_239 = Fn((V _self599, int _argc600, V title_606, V sub_607, V delay_608, V _a605, V[] _rest601) => {
MC[] _mc609 = _mc;
if (_self599.IsNullish) _self599 = GlobalV;
settled_216 = (true ? V.True : V.False);
InvokeC(ctx_146, "setScore", ref _mc609[24], coins_192);
InvokeC(ctx_146, "finish", ref _mc609[25], Lit(ref _sh[38], _ln[38], title_606, sub_607, delay_608));
return default;
}, 3, "finish", false);
die_240 = Fn((V _self610, int _argc611, V o_617, V why_618, V _a615, V _a616, V[] _rest612) => {
MC[] _mc620 = _mc;
IC[] _ic619 = _ic;
if (_self610.IsNullish) _self610 = GlobalV;
if (Truthy(dead_198)) {
return default;
}
dead_198 = SetC(b_188, "dead", (true ? V.True : V.False), ref _ic619[225]);
phase_189 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _mc620[26]);
Invoke(ctx_146, "toast", why_618, ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_238, V.Undef, ((V)("sad")));
InvokeC(ctx_146, "hint", ref _mc620[27], ((V)("")));
Call(finish_239, V.Undef, why_618, ((V)(JsStrBuf.Begin().V(made_195).S((SEqN(made_195, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_213).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_241 = Fn((V _self621, int _argc622, V o_628, V _a625, V _a626, V _a627, V[] _rest623) => {
MC[] _mc630 = _mc;
IC[] _ic629 = _ic;
if (_self621.IsNullish) _self621 = GlobalV;
won_199 = (true ? V.True : V.False);
SetC(b_188, "dead", (true ? V.True : V.False), ref _ic629[226]);
phase_189 = ((V)("over"));
crown_212 = (true ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic629[227]), "setItem", ref _mc630[28], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex631) {
V e_632 = default;
e_632 = Caught(_ex631);

}
coins_192 = Add(coins_192, ((V)(999D)));
Call(spawnCoins_237, V.Undef, Call(X_221, V.Undef, GetC(o_628, "x", ref _ic629[228])), ((V)((ToNum(GetC(o_628, "y", ref _ic629[229])) * s_151))), ((V)(999D)));
{
double i_633 = 0;
i_633 = 0D;
while (true) {
if (!((i_633 < 5D))) break;
Call(GV("setTimeout", ref _ic629[230]), V.Undef, Fn((V _arrowThis648, int _argc642, V _a644, V _a645, V _a646, V _a647, V[] _rest643) => {
return Invoke(ctx_146, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_149)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_150)))), ((V)("confetti")), ((V)(30D)), Lit(ref _sh[40], _ln[40], ((V)(160D)), ((V)(1.4))));
}, 0, "", true), ((V)((300D + (i_633 * 320D)))));
i_633++;
}
}
Call(react_238, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _mc630[29]);
Call(GV("setTimeout", ref _ic629[233]), V.Undef, GetC(SFX_22, "win", ref _ic629[232]), ((V)(700D)));
Call(GV("setTimeout", ref _ic629[234]), V.Undef, Fn((V _arrowThis662, int _argc656, V _a658, V _a659, V _a660, V _a661, V[] _rest657) => {
return Invoke(ctx_146, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_239, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_243 = Fn((V _self663, int _argc664, V dt_670, V _a667, V _a668, V _a669, V[] _rest665) => {
MC[] _mc682 = _mc;
IC[] _ic683 = _ic;
V w_671 = default;
V T1_672 = default;
V T2_673 = default;
V T3_674 = default;
Tup chest_675 = default;
Tup up_676 = default;
if (_self663.IsNullish) _self663 = GlobalV;
if (SEqS(phase_189, "dribble")) {
V top_677 = default;
double bot_678 = 0;
double u_679 = 0;
double d_680 = 0;
top_677 = CallT(rigAt_242, V.Undef, ((V)(0D)), ((V)(60D))).Get(1);
bot_678 = (GROUND_24 - RB_25);
u_679 = ((ToNum(t_201) % 0.5) / 0.5);
d_680 = System.Math.Abs(((2D * u_679) - 1D));
if (Truthy((((LtN(dribU_210, 0.5) && (u_679 >= 0.5)) ? V.True : V.False) is var _t681 && !Truthy(_t681) ? _t681 : live_211))) {
InvokeC(SFX_22, "thud", ref _mc682[30]);
}
dribU_210 = ((V)(u_679));
SetC(b_188, "y", ((V)((bot_678 - (((bot_678 - ToNum(top_677)) * d_680) * (2D - d_680))))), ref _ic683[235]);
SetC(b_188, "x", CallT(rigAt_242, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic683[236]);
OpSetC(b_188, "rot", 0, ((V)((ToNum(dt_670) * 2D))), ref _ic683[237]);
return default;
}
w_671 = wind_208;
{ V _t684 = WIND_37;
{ V _t685 = ListOf(_t684);
{ V _t686 = GetIdx(_t685, 0D);
T1_672 = _t686; }
{ V _t687 = GetIdx(_t685, 1D);
T2_673 = _t687; }
{ V _t688 = GetIdx(_t685, 2D);
T3_674 = _t688; }
} }
chest_675 = CallT(rigAt_242, V.Undef, ((V)(50D)), ((V)(70D)));
up_676 = CallT(rigAt_242, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_671, "t", 0, dt_670, ref _ic683[238]);
if (Lt(GetC(w_671, "t", ref _ic683[239]), T1_672)) {
V p_689 = default;
p_689 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_671, "t", ref _ic683[240])) / ToNum(T1_672)))));
SetC(b_188, "x", Call(lerp_19, V.Undef, GetC(w_671, "x", ref _ic683[241]), chest_675.Get(0), p_689), ref _ic683[242]);
SetC(b_188, "y", Call(lerp_19, V.Undef, GetC(w_671, "y", ref _ic683[243]), chest_675.Get(1), p_689), ref _ic683[244]);
} else {
if (Lt(GetC(w_671, "t", ref _ic683[245]), T2_673)) {
SetC(b_188, "x", chest_675.Get(0), ref _ic683[246]);
SetC(b_188, "y", Add(chest_675.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_671, "t", ref _ic683[247])) - ToNum(T1_672)) / (ToNum(T2_673) - ToNum(T1_672))))))))))), ref _ic683[248]);
} else {
double p_690 = 0;
p_690 = Pow(Min(1D, ((ToNum(GetC(w_671, "t", ref _ic683[249])) - ToNum(T2_673)) / (ToNum(T3_674) - ToNum(T2_673)))), 1.6);
SetC(b_188, "x", Add(chest_675.Get(0), ((V)((14D * p_690)))), ref _ic683[250]);
SetC(b_188, "y", Call(lerp_19, V.Undef, Add(chest_675.Get(1), ((V)(2D))), up_676.Get(1), ((V)(p_690))), ref _ic683[251]);
}
}
OpSetC(b_188, "rot", 0, ((V)((ToNum(dt_670) * 1.5))), ref _ic683[252]);
if (Ge(GetC(w_671, "t", ref _ic683[253]), T3_674)) {
SetC(b_188, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_188, "y", ref _ic683[254])) - 150D))))))), ref _ic683[255]);
SetC(b_188, "kx", ((V)(0D)), ref _ic683[256]);
SetC(b_188, "vx", spd_209, ref _ic683[257]);
phase_189 = ((V)("throw"));
SetC(kid_207, "st", ((V)("throw")), ref _ic683[258]);
SetC(kid_207, "t", ((V)(0D)), ref _ic683[259]);
InvokeC(SFX_22, "whoosh", ref _mc682[31]);
InvokeC(ctx_146, "hint", ref _mc682[32], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_245 = Fn((V _self691, int _argc692, V dt_698, V _a695, V _a696, V _a697, V[] _rest693) => {
IC[] _ic701 = _ic;
V k_699 = default;
V o_700 = default;
if (_self691.IsNullish) _self691 = GlobalV;
k_699 = kid_207;
OpSetC(k_699, "t", 0, dt_698, ref _ic701[260]);
o_700 = Call(target_220, V.Undef);
if ((SEqS(GetC(k_699, "st", ref _ic701[261]), "throw") && GtN(GetC(k_699, "t", ref _ic701[262]), 0.45))) {
SetC(k_699, "st", ((V)("run")), ref _ic701[263]);
SetC(k_699, "t", ((V)(0D)), ref _ic701[264]);
}
if ((SEqS(GetC(k_699, "st", ref _ic701[265]), "cheer") && GtN(GetC(k_699, "t", ref _ic701[266]), 0.75))) {
SetC(k_699, "st", ((V)("run")), ref _ic701[267]);
SetC(k_699, "t", ((V)(0D)), ref _ic701[268]);
}
SetC(k_699, "run", ((V)(0D)), ref _ic701[269]);
if (Truthy((((SEqS(GetC(k_699, "st", ref _ic701[270]), "run") || SEqS(GetC(k_699, "st", ref _ic701[271]), "watch")) ? V.True : V.False) is var _t702 && !Truthy(_t702) ? _t702 : o_700))) {
double dx_703 = 0;
dx_703 = (ToNum(Call(spotX_244, V.Undef, o_700)) - ToNum(GetC(k_699, "x", ref _ic701[272])));
if ((System.Math.Abs(dx_703) > 3D)) {
double v_704 = 0;
if (SEqS(GetC(k_699, "st", ref _ic701[273]), "watch")) {
SetC(k_699, "st", ((V)("run")), ref _ic701[274]);
SetC(k_699, "t", ((V)(0D)), ref _ic701[275]);
}
v_704 = Min(330D, (60D + (System.Math.Abs(dx_703) * 4D)));
OpSetC(k_699, "x", 0, ((V)((Sign(dx_703) * Min(System.Math.Abs(dx_703), (v_704 * ToNum(dt_698)))))), ref _ic701[276]);
SetC(k_699, "dir", ((V)(Sign(dx_703))), ref _ic701[277]);
OpSetC(k_699, "ph", 0, ((V)((ToNum(dt_698) * 15D))), ref _ic701[278]);
SetC(k_699, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_699, "ph", ref _ic701[279])))) * 7D))), ref _ic701[280]);
SetC(k_699, "run", ((V)(Min(1D, (v_704 / 200D)))), ref _ic701[281]);
} else {
SetC(k_699, "st", ((V)("watch")), ref _ic701[282]);
SetC(k_699, "hop", ((V)(Max(0D, (ToNum(GetC(k_699, "hop", ref _ic701[283])) - (ToNum(dt_698) * 60D))))), ref _ic701[284]);
}
}
if (SEqS(GetC(k_699, "st", ref _ic701[285]), "cheer")) {
SetC(k_699, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_699, "t", ref _ic701[286])) / 0.45))))) * (Truthy(GetC(k_699, "big", ref _ic701[287])) ? 22D : 13D)))), ref _ic701[288]);
}
if (SEqS(GetC(k_699, "st", ref _ic701[289]), "champ")) {
SetC(k_699, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_699, "t", ref _ic701[290])) * 6D))) * 12D))), ref _ic701[291]);
}
if ((((SEqS(GetC(k_699, "st", ref _ic701[292]), "sad") || SEqS(GetC(k_699, "st", ref _ic701[293]), "dribble")) || SEqS(GetC(k_699, "st", ref _ic701[294]), "windup")) || SEqS(GetC(k_699, "st", ref _ic701[295]), "throw"))) {
SetC(k_699, "hop", ((V)(Max(0D, (ToNum(GetC(k_699, "hop", ref _ic701[296])) - (ToNum(dt_698) * 60D))))), ref _ic701[297]);
}
return default;
}, 1, "updKid", false);
poseKid_246 = Fn((V _self705, int _argc706, V dt_712, V _a709, V _a710, V _a711, V[] _rest707) => {
MC[] _mc747 = _mc;
IC[] _ic724 = _ic;
V k_713 = default;
V st_714 = default;
V tt_715 = default;
V T1_716 = default;
V T2_717 = default;
V T3_718 = default;
V E_719 = default;
double dx_720 = 0;
double dy_721 = 0;
double el_722 = 0;
V yaw_723 = default;
if (_self705.IsNullish) _self705 = GlobalV;
k_713 = kid_207;
st_714 = GetC(k_713, "st", ref _ic724[298]);
tt_715 = GetC(k_713, "t", ref _ic724[299]);
{ V _t725 = WIND_37;
{ V _t726 = ListOf(_t725);
{ V _t727 = GetIdx(_t726, 0D);
T1_716 = _t727; }
{ V _t728 = GetIdx(_t726, 1D);
T2_717 = _t728; }
{ V _t729 = GetIdx(_t726, 2D);
T3_718 = _t729; }
} }
E_719 = Lit(ref _sh[41], _ln[41], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_720 = (ToNum(GetC(b_188, "x", ref _ic724[300])) - ToNum(GetC(k_713, "x", ref _ic724[301])));
dy_721 = (((GROUND_24 - ToNum(GetC(k_713, "hop", ref _ic724[302]))) - (46D * RU_34)) - ToNum(GetC(b_188, "y", ref _ic724[303])));
el_722 = FdLibm.Atan2(dy_721, Max(24D, System.Math.Abs(dx_720)));
SetC(E_719, "pitch", Call(cl_18, V.Undef, ((V)((el_722 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ref _ic724[304]);
SetC(E_719, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_722 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), ref _ic724[305]);
SetC(E_719, "lx", Call(cl_18, V.Undef, ((V)((dx_720 / 90D))), ((V)((-1D))), ((V)(1D))), ref _ic724[306]);
yaw_723 = Call(cl_18, V.Undef, ((V)((10D + (dx_720 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_714, "dribble")) {
double u_730 = 0;
double d_731 = 0;
u_730 = ((ToNum(t_201) % 0.5) / 0.5);
d_731 = System.Math.Abs(((2D * u_730) - 1D));
SetC(E_719, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_731 * d_731)))), ref _ic724[307]);
SetC(E_719, "armL", ((V)(32D)), ref _ic724[308]);
SetC(E_719, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_201) * System.Math.PI) * 4D))))), ref _ic724[309]);
SetC(E_719, "pitch", ((V)((-0.3))), ref _ic724[310]);
SetC(E_719, "ly", ((V)(0.5)), ref _ic724[311]);
yaw_723 = ((V)(16D));
} else {
if (SEqS(st_714, "windup")) {
V wt_732 = default;
wt_732 = (Truthy(wind_208) ? GetC(wind_208, "t", ref _ic724[312]) : ((V)(0D)));
yaw_723 = ((V)(6D));
if (Lt(wt_732, T1_716)) {
V a_733 = default;
a_733 = Call(SM_20, V.Undef, ((V)((ToNum(wt_732) / ToNum(T1_716)))));
SetC(E_719, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_733), ref _ic724[313]);
SetC(E_719, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_733), ref _ic724[314]);
SetC(E_719, "sq", ((V)((0.08 * ToNum(a_733)))), ref _ic724[315]);
} else {
if (Lt(wt_732, T2_717)) {
SetC(E_719, "armL", SetC(E_719, "armR", ((V)(112D)), ref _ic724[316]), ref _ic724[317]);
SetC(E_719, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_732) - ToNum(T1_716)) / (ToNum(T2_717) - ToNum(T1_716))))))))))), ref _ic724[318]);
SetC(E_719, "pitch", ((V)((-0.2))), ref _ic724[319]);
SetC(E_719, "ly", ((V)(0.4)), ref _ic724[320]);
} else {
double c_734 = 0;
c_734 = Min(1D, ((ToNum(wt_732) - ToNum(T2_717)) / (ToNum(T3_718) - ToNum(T2_717))));
SetC(E_719, "armL", SetC(E_719, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_734))), ref _ic724[321]), ref _ic724[322]);
SetC(E_719, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_734))), ref _ic724[323]);
SetC(E_719, "lean", ((V)((6D * c_734))), ref _ic724[324]);
SetC(E_719, "lift", ((V)((4D * c_734))), ref _ic724[325]);
SetC(E_719, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_734))), ref _ic724[326]);
SetC(E_719, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_734))), ref _ic724[327]);
}
}
} else {
if (SEqS(st_714, "throw")) {
V a_735 = default;
V d_736 = default;
a_735 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_715) / 0.12)))));
d_736 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_715) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
SetC(E_719, "armL", SetC(E_719, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_735), ((V)(40D)), d_736), ref _ic724[328]), ref _ic724[329]);
SetC(E_719, "sq", ((V)((((-0.12) * (1D - (ToNum(a_735) * 0.6))) * (1D - ToNum(d_736))))), ref _ic724[330]);
yaw_723 = ((V)(6D));
} else {
if (SEqS(st_714, "run")) {
yaw_723 = ((V)((72D * ToNum(GetC(k_713, "dir", ref _ic724[331])))));
SetC(E_719, "sq", ((V)((LtN(GetC(k_713, "hop", ref _ic724[332]), 1.5) ? 0.06 : (-0.03)))), ref _ic724[333]);
SetC(E_719, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_713, "ph", ref _ic724[334]))) * 30D)))), ref _ic724[335]);
SetC(E_719, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_713, "ph", ref _ic724[336]))) * 30D)))), ref _ic724[337]);
} else {
if (SEqS(st_714, "watch")) {
V o_737 = default;
V near_738 = default;
o_737 = Call(target_220, V.Undef);
near_738 = (((o_737 is var _t739 && !Truthy(_t739) ? _t739 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_188, "x", ref _ic724[338])) - ToNum(GetC(o_737, "x", ref _ic724[339])))))), Add(GetC(o_737, "RR", ref _ic724[340]), ((V)(40D)))) ? V.True : V.False)) is var _t740 && !Truthy(_t740) ? _t740 : (GtN(GetC(b_188, "y", ref _ic724[341]), (ToNum(GetC(o_737, "y", ref _ic724[342])) - 60D)) ? V.True : V.False)) is var _t741 && !Truthy(_t741) ? _t741 : (Lt(GetC(b_188, "y", ref _ic724[343]), Add(GetC(o_737, "y", ref _ic724[344]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_738 is var _t742 && !Truthy(_t742) ? _t742 : (!(Truthy(dead_198)) ? V.True : V.False)))) {
Object_assign(E_719, Lit(ref _sh[42], _ln[42], ((V)(118D)), ((V)(118D)), ((V)(1D)), ((V)(0.35))));
}
} else {
if ((SEqS(st_714, "cheer") || SEqS(st_714, "champ"))) {
double wv_743 = 0;
wv_743 = (FdLibm.Sin((ToNum(t_201) * 20D)) * 14D);
Object_assign(E_719, Lit(ref _sh[43], _ln[43], ((V)((150D + wv_743))), ((V)((150D - wv_743))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(0D))));
yaw_723 = ((V)(0D));
if (Truthy(((SEqS(st_714, "cheer") ? V.True : V.False) is var _t744 && !Truthy(_t744) ? _t744 : GetC(k_713, "big", ref _ic724[345])))) {
yaw_723 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_715) / 0.5)))))))));
}
if (SEqS(st_714, "champ")) {
double f_745 = 0;
f_745 = ((ToNum(tt_715) % 1.2) / 0.6);
yaw_723 = ((V)(((f_745 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_745))))) : 0D)));
}
} else {
if (SEqS(st_714, "sad")) {
double w_746 = 0;
w_746 = FdLibm.Sin((((ToNum(tt_715) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_719, Lit(ref _sh[44], _ln[44], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)((-18D))), ((V)((-18D))), ((V)(12D)), ((V)(12D)), ((V)((2.4 * w_746))), ((V)((3D * w_746)))));
yaw_723 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_186, "pose", ref _mc747[33], E_719);
if (Truthy(GetC(k_713, "run", ref _ic724[346]))) {
InvokeC(me_186, "walk", ref _mc747[34], ((V)((ToNum(dt_712) * 1000D))), GetC(k_713, "run", ref _ic724[347]), ((V)(0D)));
}
InvokeC(me_186, "yaw", ref _mc747[35], yaw_723);
return default;
}, 1, "poseKid", false);
view_247 = Fn((V _self748, int _argc749, V dt_755, V _a752, V _a753, V _a754, V[] _rest750) => {
MC[] _mc771 = _mc;
IC[] _ic770 = _ic;
V lo_756 = default;
V inside_757 = default;
V slot_758 = default;
V kq_759 = default;
double sq_760 = 0;
V bx_761 = default;
V by_762 = default;
V sc_763 = default;
V hg_764 = default;
JsStrBuf d_765 = null;
V kx_766 = default;
double ky_767 = 0;
if (_self748.IsNullish) _self748 = GlobalV;
{
foreach (V _k768 in new JsIter(rows_157)) {
V w_769 = default;
w_769 = _k768;
InvokeC(YG_16, "set", ref _mc771[36], GetC(w_769, "g", ref _ic770[348]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_190) * s_151) * ToNum(GetC(w_769, "k", ref _ic770[349]))) % ToNum(GetC(w_769, "tw", ref _ic770[350]))))), GetC(w_769, "tw", ref _ic770[351])))) % ToNum(GetC(w_769, "tw", ref _ic770[352]))))))).S(" 0)").End())));
}
}
{
foreach (V _k772 in new JsIter(hoops_191)) {
V o_773 = default;
o_773 = _k772;
V tr_774 = default;
tr_774 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(o_773, "x", ref _ic770[353])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_151)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc771[37], GetC(o_773, "gB", ref _ic770[354]), ((V)("transform")), tr_774);
InvokeC(YG_16, "set", ref _mc771[38], GetC(o_773, "gF", ref _ic770[355]), ((V)("transform")), tr_774);
if (!SEq(GetC(o_773, "sway", ref _ic770[356]), GetC(o_773, "netSw", ref _ic770[357]))) {
SetC(o_773, "netSw", GetC(o_773, "sway", ref _ic770[358]), ref _ic770[359]);
InvokeC(GetC(o_773, "net", ref _ic770[360]), "setAttribute", ref _mc771[39], ((V)("d")), Call(netD_228, V.Undef, o_773));
}
}
}
lo_756 = (((GeN(GetC(b_188, "lock", ref _ic770[361]), 0D) && !(Truthy(dead_198))) ? V.True : V.False) is var _t784 && !Truthy(_t784) ? _t784 : InvokeC(hoops_191, "find", ref _mc771[40], Fn((V _arrowThis782, int _argc775, V o_781, V _a778, V _a779, V _a780, V[] _rest776) => {
IC[] _ic783 = _ic;
return (SEq(GetC(o_781, "i", ref _ic783[362]), GetC(b_188, "lock", ref _ic783[363])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_756)) {
InvokeC(YG_16, "set", ref _mc771[41], glow_174, ((V)("cx")), Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(lo_756, "x", ref _ic770[364]))));
InvokeC(YG_16, "set", ref _mc771[42], glow_174, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_756, "y", ref _ic770[365])) * s_151)))));
InvokeC(YG_16, "set", ref _mc771[43], glow_174, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_756, "RR", ref _ic770[366])) * s_151)))));
InvokeC(YG_16, "set", ref _mc771[44], glow_174, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_756, "RR", ref _ic770[367])) * s_151) * 0.24)))));
InvokeC(YG_16, "set", ref _mc771[45], glow_174, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_756, "RR", ref _ic770[368])) * s_151) * 0.34)))));
InvokeC(YG_16, "set", ref _mc771[46], glow_174, ((V)("stroke")), ((V)((((ToNum(t_201) - ToNum(denyT_205)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _mc771[47], glow_174, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _mc771[48], glow_174, ((V)("opacity")), ((V)(0D)));
}
inside_757 = InvokeC(hoops_191, "some", ref _mc771[49], Fn((V _arrowThis792, int _argc785, V o_791, V _a788, V _a789, V _a790, V[] _rest786) => {
IC[] _ic793 = _ic;
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_188, "x", ref _ic793[369])) - ToNum(GetC(o_791, "x", ref _ic793[370])))))), GetC(o_791, "RR", ref _ic793[371])) && GtN(GetC(b_188, "y", ref _ic793[372]), (ToNum(GetC(o_791, "y", ref _ic793[373])) - RB_25))) && Lt(GetC(b_188, "y", ref _ic793[374]), Add(GetC(o_791, "y", ref _ic793[375]), ((V)((ToNum(GetC(o_791, "RR", ref _ic793[376])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_758 = (Truthy(inside_757) ? slotA_178 : slotB_180);
if (!SEq(ballIn_214, slot_758)) {
ballIn_214 = slot_758;
InvokeC(slot_758, "appendChild", ref _mc771[50], ballB_183);
InvokeC(slot_758, "appendChild", ref _mc771[51], ballS_184);
}
kq_759 = Call(cl_18, V.Undef, ((V)(((ToNum(t_201) - ToNum(flapT_204)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_760 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_759) * System.Math.PI))));
bx_761 = Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic770[377])));
by_762 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_188, "y", ref _ic770[378])) * s_151))));
sc_763 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((1D / System.Math.Sqrt(sq_760)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(sq_760)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc771[52], ballB_183, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_761).S(" ").V(by_762).S(")").V(sc_763).End())));
InvokeC(YG_16, "set", ref _mc771[53], ballS_184, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_761).S(" ").V(by_762).S(")").V(sc_763).S(" rotate(").N(Round(((ToNum(GetC(b_188, "rot", ref _ic770[379])) * 57.3) % 360D))).S(")").End())));
hg_764 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_188, "y", ref _ic770[380]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _mc771[54], shB_176, ((V)("cx")), bx_761);
InvokeC(YG_16, "set", ref _mc771[55], shB_176, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 2D)))));
InvokeC(YG_16, "set", ref _mc771[56], shB_176, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((RB_25 * s_151) * ToNum(hg_764))))));
InvokeC(YG_16, "set", ref _mc771[57], shB_176, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_764))))));
d_765 = new JsStrBuf("");
if (((SEqS(phase_189, "play") || SEqS(phase_189, "throw")) || SEqS(phase_189, "over"))) {
InvokeC(trail_202, "forEach", ref _mc771[58], Fn((V _arrowThis806, int _argc794, V _a796, V i_800, V _a798, V _a799, V[] _rest795) => {
V r_807 = default;
V x_803 = default;
V y_805 = default;
{ V _t801 = ListOf(_a796);
{ V _t802 = GetIdx(_t801, 0D);
x_803 = _t802; }
{ V _t804 = GetIdx(_t801, 1D);
y_805 = _t804; }
}
r_807 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_800)) / ToNum(GetLen(trail_202)))))));
d_765.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_221, V.Undef, x_803)) - ToNum(r_807)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_805) * s_151))))).S("a").V(r_807).S(" ").V(r_807).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_807)))))).S(" 0a").V(r_807).S(" ").V(r_807).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_807)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _mc771[59], trailP_177, ((V)("d")), (((V)(d_765.Str)) is var _t808 && Truthy(_t808) ? _t808 : ((V)("M0 0"))));
kx_766 = Call(X_221, V.Undef, GetC(kid_207, "x", ref _ic770[381]));
ky_767 = ((GROUND_24 - ToNum(GetC(kid_207, "hop", ref _ic770[382]))) * s_151);
InvokeC(me_186, "set", ref _mc771[60], kx_766, ((V)(ky_767)), ((V)(((100D * RU_34) * s_151))));
Call(poseKid_246, V.Undef, dt_755);
InvokeC(YG_16, "set", ref _mc771[61], shK_175, ((V)("cx")), Call(r2_21, V.Undef, kx_766));
InvokeC(YG_16, "set", ref _mc771[62], shK_175, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 1D)))));
InvokeC(YG_16, "set", ref _mc771[63], shK_175, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_151) * (1D - (ToNum(GetC(kid_207, "hop", ref _ic770[383])) / 60D)))))));
if (Truthy((crown_212 is var _t809 && Truthy(_t809) ? _t809 : (SEqS(GetC(kid_207, "st", ref _ic770[384]), "champ") ? V.True : V.False)))) {
V tw_810 = default;
double sz_811 = 0;
V cx_812 = default;
double cy_813 = 0;
tw_810 = (GetC(me_186, "I", ref _ic770[385]) is var _t814 && !Truthy(_t814) ? _t814 : GetC(GetC(me_186, "I", ref _ic770[386]), "topW", ref _ic770[387]));
sz_811 = ((100D * RU_34) * s_151);
cx_812 = (Truthy(tw_810) ? ((V)(((ToNum(kx_766) - (sz_811 / 2D)) + ((ToNum(GetI(tw_810, 0)) / 100D) * sz_811)))) : kx_766);
cy_813 = (Truthy(tw_810) ? ((ky_767 - (sz_811 * 0.93)) + ((ToNum(GetI(tw_810, 1)) / 100D) * sz_811)) : (ky_767 - (sz_811 * 0.62)));
InvokeC(YG_16, "set", ref _mc771[64], crownG_181, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc771[65], crownG_181, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_812)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_813 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_151 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _mc771[66], crownG_181, ((V)("visibility")), ((V)("hidden")));
}
{
double i_815 = 0;
i_815 = (ToNum(GetLen(fly_217)) - 1D);
while (true) {
if (!((i_815 >= 0D))) break;
V p_817 = default;
V q_818 = default;
V x_819 = default;
double y_820 = 0;
double k_821 = 0;
double w_822 = 0;
p_817 = GetIdx(fly_217, i_815);
OpSetC(p_817, "t", 0, dt_755, ref _ic770[388]);
if (LtN(GetC(p_817, "t", ref _ic770[389]), 0D)) {
InvokeC(GetC(p_817, "g", ref _ic770[390]), "setAttribute", ref _mc771[67], ((V)("visibility")), ((V)("hidden")));
goto _cont816;
}
if (Ge(GetC(p_817, "t", ref _ic770[391]), GetC(p_817, "d", ref _ic770[392]))) {
InvokeC(GetC(p_817, "g", ref _ic770[393]), "remove", ref _mc771[68]);
InvokeC(fly_217, "splice", ref _mc771[69], ((V)(i_815)), ((V)(1D)));
if (!(Truthy(settled_216))) {
InvokeC(ctx_146, "add", ref _mc771[70], GetC(p_817, "v", ref _ic770[394]));
}
InvokeC(SFX_22, "pop", ref _mc771[71]);
goto _cont816;
}
q_818 = InvokeC(GetC(YG_16, "ease", ref _ic770[397]), "io", ref _mc771[72], ((V)((ToNum(GetC(p_817, "t", ref _ic770[395])) / ToNum(GetC(p_817, "d", ref _ic770[396]))))));
x_819 = Call(lerp_19, V.Undef, GetC(p_817, "sx", ref _ic770[398]), GetC(p_817, "tx", ref _ic770[399]), q_818);
y_820 = (ToNum(Call(lerp_19, V.Undef, GetC(p_817, "sy", ref _ic770[400]), GetC(p_817, "ty", ref _ic770[401]), q_818)) - (FdLibm.Sin((System.Math.PI * ToNum(q_818))) * 70D));
k_821 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_818)))));
w_822 = FdLibm.Cos((ToNum(GetC(p_817, "t", ref _ic770[402])) * 14D));
InvokeC(GetC(p_817, "g", ref _ic770[403]), "setAttribute", ref _mc771[73], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_817, "g", ref _ic770[404]), "setAttribute", ref _mc771[74], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_819)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_820)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_821 * Max(0.15, System.Math.Abs(w_822))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_821)))).S(")").End())));
_cont816: ;
i_815--;
}
}
return default;
}, 1, "view", false);
reset_248 = Fn((V _self823, int _argc824, V _a826, V _a827, V _a828, V _a829, V[] _rest825) => {
MC[] _mc830 = _mc;
if (_self823.IsNullish) _self823 = GlobalV;
if (Truthy(hoops_191)) {
InvokeC(hoops_191, "forEach", ref _mc830[75], dropHoop_229);
}
InvokeC(fly_217, "forEach", ref _mc830[77], Fn((V _arrowThis838, int _argc831, V p_837, V _a834, V _a835, V _a836, V[] _rest832) => {
MC[] _mc840 = _mc;
IC[] _ic839 = _ic;
return InvokeC(GetC(p_837, "g", ref _ic839[405]), "remove", ref _mc840[76]);
}, 1, "", true));
fly_217 = Arr();
b_188 = Lit(ref _sh[45], _ln[45], ((V)((KX_33 + 36D))), ((V)((GROUND_24 - 32D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), (false ? V.True : V.False));
phase_189 = ((V)("dribble"));
hoops_191 = Arr();
coins_192 = ((V)(0D));
smooth_193 = ((V)(0D));
mult_194 = ((V)(1D));
made_195 = ((V)(0D));
real_196 = ((V)((GeN(start0_187, REAL_28) ? 1D : 0D)));
facing_197 = ((V)((GeN(start0_187, FACE_29) ? 1D : 0D)));
dead_198 = (false ? V.True : V.False);
won_199 = (false ? V.True : V.False);
tapped_200 = (false ? V.True : V.False);
settled_216 = (false ? V.True : V.False);
t_201 = ((V)(0D));
trail_202 = Arr();
trailT_203 = ((V)(0D));
flapT_204 = ((V)((-9D)));
denyT_205 = ((V)((-9D)));
told_206 = ((V)((-1D)));
dribU_210 = ((V)(0D));
wind_208 = V.Null;
kid_207 = Lit(ref _sh[46], _ln[46], ((V)(KX_33)), ((V)(0D)), ((V)("dribble")), ((V)(0D)), ((V)(0D)), (false ? V.True : V.False), ((V)(1D)), ((V)(0D)));
PushC(hoops_191, ref _mc830[78], Call(nextHoop_223, V.Undef, V.Null));
{
double i_841 = 0;
i_841 = 0D;
while (true) {
if (!((i_841 < 3D))) break;
Call(more_224, V.Undef);
i_841++;
}
}
spd_209 = Call(speedFor_232, V.Undef, GetI(hoops_191, 0));
cam_190 = ((V)(((KX_33 + 14D) - (LW_152 * LEAD_153))));
ballIn_214 = V.Null;
Call(view_247, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_249 = Fn((V _self843, int _argc844, V _a846, V _a847, V _a848, V _a849, V[] _rest845) => {
MC[] _mc853 = _mc;
IC[] _ic850 = _ic;
if (_self843.IsNullish) _self843 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_146, "playing", ref _ic850[406]))) ? V.True : V.False) is var _t851 && Truthy(_t851) ? _t851 : dead_198) is var _t852 && Truthy(_t852) ? _t852 : won_199))) {
return default;
}
if (SEqS(phase_189, "dribble")) {
phase_189 = ((V)("windup"));
SetC(kid_207, "st", ((V)("windup")), ref _ic850[407]);
SetC(kid_207, "t", ((V)(0D)), ref _ic850[408]);
wind_208 = Lit(ref _sh[47], _ln[47], GetC(b_188, "x", ref _ic850[409]), GetC(b_188, "y", ref _ic850[410]), ((V)(0D)));
return default;
}
if (!SEqS(phase_189, "play")) {
return default;
}
if (GeN(GetC(b_188, "lock", ref _ic850[411]), 0D)) {
denyT_205 = t_201;
if (!SEq(told_206, GetC(b_188, "lock", ref _ic850[412]))) {
told_206 = GetC(b_188, "lock", ref _ic850[413]);
InvokeC(ctx_146, "toast", ref _mc853[79], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic850[414])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_188, "y", ref _ic850[415])) - 40D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_200))) {
InvokeC(ctx_146, "hint", ref _mc853[80], ((V)("")));
}
tapped_200 = (true ? V.True : V.False);
SetC(b_188, "vy", ((V)((-KICK_32))), ref _ic850[416]);
flapT_204 = t_201;
InvokeC(SFX_22, "tap", ref _mc853[81]);
return default;
}, 0, "down", false);
{ V _t854 = ctx_146;
if (_t854.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t854));
{ V _t855 = Get(_t854, "bg");
bg_147 = _t855; }
{ V _t856 = Get(_t854, "fg");
fg_148 = _t856; }
{ V _t857 = Get(_t854, "W");
W_149 = _t857; }
{ V _t858 = Get(_t854, "H");
H_150 = _t858; } }
s_151 = (ToNum(H_150) / 300D);
LW_152 = (ToNum(W_149) / s_151);
LEAD_153 = 0.24;
HZ_154 = 236D;
CY_155 = 312D;
df_156 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_147);
SetC(df_156, "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>").S("<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>").S("<linearGradient id=\"dkSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"dkSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"dkPane\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>").S("<linearGradient id=\"dkGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").End())), ref _ic859[417]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[48], _ln[48], ((V)((-20D))), ((V)((-20D))), Add(W_149, ((V)(40D))), ((V)((HZ_154 + 40D))), ((V)("url(#dkSky)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[49], _ln[49], ((V)(470D)), ((V)(64D)), ((V)(130D)), ((V)("url(#dkSun)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[50], _ln[50], ((V)(470D)), ((V)(64D)), ((V)(24D)), ((V)("#fbefbd"))), bg_147);
rows_157 = Arr();
row_158 = Fn((V _arrowThis869, int _argc860, V k_866, V tw_867, V draw_868, V _a865, V[] _rest861) => {
MC[] _mc871 = _mc;
V g_870 = default;
g_870 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
Call(draw_868, V.Undef, g_870, ((V)(0D)));
Call(draw_868, V.Undef, g_870, tw_867);
PushC(rows_157, ref _mc871[82], Lit(ref _sh[51], _ln[51], g_870, k_866, tw_867));
return g_870;
return default;
}, 3, "", true);
C_159 = Fn((V _arrowThis881, int _argc872, V x_878, V y_879, V r_880, V _a877, V[] _rest873) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_878) - ToNum(r_880)))))).S(" ").V(Call(r2_21, V.Undef, y_879)).S("a").V(Call(r2_21, V.Undef, r_880)).S(" ").V(Call(r2_21, V.Undef, r_880)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_880)))))).S(" 0a").V(Call(r2_21, V.Undef, r_880)).S(" ").V(Call(r2_21, V.Undef, r_880)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_880)))))).S(" 0").End()));
}, 3, "", true);
P_160 = Fn((V _arrowThis892, int _argc882, V g_888, V d_889, V fill_890, V more_891, V[] _rest883) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[52], _ln[52], d_889, fill_890), (more_891 is var _t893 && Truthy(_t893) ? _t893 : NewObj(0).V)), g_888);
}, 4, "", true);
cloud_161 = Fn((V _arrowThis904, int _argc894, V g_900, V x_901, V y_902, V k_903, V[] _rest895) => {
V p_905 = default;
p_905 = Fn((V _arrowThis915, int _argc906, V a_912, V b_913, V r_914, V _a911, V[] _rest907) => {
return Call(C_159, V.Undef, Add(x_901, ((V)((ToNum(a_912) * ToNum(k_903))))), Add(y_902, ((V)((ToNum(b_913) * ToNum(k_903))))), ((V)((ToNum(r_914) * ToNum(k_903)))));
}, 3, "", true);
Call(P_160, V.Undef, g_900, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_901) - (50D * ToNum(k_903))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_902, ((V)((12D * ToNum(k_903))))))).S("a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_903)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_903)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((100D * ToNum(k_903)))))).S(" 0a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_903)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_903)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-100D) * ToNum(k_903)))))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_160, V.Undef, g_900, Add(Add(Add(Add(Call(p_905, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_905, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_905, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_905, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_905, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_160, V.Undef, g_900, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_901) - (42D * ToNum(k_903))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_902, ((V)((4D * ToNum(k_903))))))).S("H").V(Call(r2_21, V.Undef, Add(x_901, ((V)((42D * ToNum(k_903))))))).S("V").V(Call(r2_21, V.Undef, Add(y_902, ((V)((14D * ToNum(k_903))))))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(x_901) - (42D * ToNum(k_903))))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true);
Call(row_158, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis924, int _argc916, V g_922, V x0_923, V _a920, V _a921, V[] _rest917) => {
MC[] _mc939 = _mc;
return InvokeC(Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))), "forEach", ref _mc939[83], Fn((V _arrowThis938, int _argc925, V _a927, V _a928, V _a929, V _a930, V[] _rest926) => {
V x_933 = default;
V y_935 = default;
V k_937 = default;
{ V _t931 = ListOf(_a927);
{ V _t932 = GetIdx(_t931, 0D);
x_933 = _t932; }
{ V _t934 = GetIdx(_t931, 1D);
y_935 = _t934; }
{ V _t936 = GetIdx(_t931, 2D);
k_937 = _t936; }
}
return Call(cloud_161, V.Undef, g_922, Add(x0_923, x_933), y_935, k_937);
}, 1, "", true));
}, 2, "", true));
BL_162 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
tree_163 = Fn((V _arrowThis953, int _argc940, V g_946, V x_947, V y_948, V k_949, V[] _rest941) => {
MC[] _mc1003 = _mc;
V sd_954 = default;
V rnd_955 = default;
V q_956 = default;
V cs_957 = default;
V ink_958 = default;
V trunk_959 = default;
V dk_960 = default;
V mid_961 = default;
V lt_962 = default;
double lw_963 = 0;
V ax_964 = default;
V ay_965 = default;
V bx_966 = default;
V by_967 = default;
V cx_968 = default;
V cy_969 = default;
V ex_970 = default;
V ey_971 = default;
JsStrBuf lf_972 = null;
V pal_950 = default;
V seed_951 = default;
V dots_952 = default;
pal_950 = (_argc940 > 4 ? _rest941[0] : V.Undef);
seed_951 = (_argc940 > 5 ? _rest941[1] : V.Undef);
dots_952 = (_argc940 > 6 ? _rest941[2] : V.Undef);
sd_954 = seed_951;
rnd_955 = Fn((V _arrowThis979, int _argc973, V _a975, V _a976, V _a977, V _a978, V[] _rest974) => {
return ((V)((ToNum((sd_954 = ((V)((((ToNum(sd_954) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
q_956 = FnTup((V _arrowThis988, int _argc980, V a_986, V b_987, V _a984, V _a985, V[] _rest981) => {
return new Tup(Add(x_947, ((V)((ToNum(a_986) * ToNum(k_949))))), Add(y_948, ((V)((ToNum(b_987) * ToNum(k_949))))));
}, 2, "", true);
cs_957 = InvokeC(BL_162, "map", ref _mc1003[84], FnTup((V _arrowThis1002, int _argc989, V _a991, V _a992, V _a993, V _a994, V[] _rest990) => {
V a_997 = default;
V b_999 = default;
V r_1001 = default;
{ V _t995 = ListOf(_a991);
{ V _t996 = GetIdx(_t995, 0D);
a_997 = _t996; }
{ V _t998 = GetIdx(_t995, 1D);
b_999 = _t998; }
{ V _t1000 = GetIdx(_t995, 2D);
r_1001 = _t1000; }
}
return new Tup(Add(a_997, ((V)(((ToNum(Call(rnd_955, V.Undef)) - 0.5) * 6D)))), Add(b_999, ((V)(((ToNum(Call(rnd_955, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1001) * (0.9 + (ToNum(Call(rnd_955, V.Undef)) * 0.2))))));
}, 1, "", true));
{ V _t1004 = pal_950;
{ V _t1005 = ListOf(_t1004);
{ V _t1006 = GetIdx(_t1005, 0D);
ink_958 = _t1006; }
{ V _t1007 = GetIdx(_t1005, 1D);
trunk_959 = _t1007; }
{ V _t1008 = GetIdx(_t1005, 2D);
dk_960 = _t1008; }
{ V _t1009 = GetIdx(_t1005, 3D);
mid_961 = _t1009; }
{ V _t1010 = GetIdx(_t1005, 4D);
lt_962 = _t1010; }
} }
lw_963 = ((2.2 * ToNum(k_949)) + 0.6);
{ Tup _t1011 = CallT(q_956, V.Undef, ((V)((-6D))), ((V)(0D))).Listed();
ax_964 = _t1011.Get(0);
ay_965 = _t1011.Get(1);
}
{ Tup _t1012 = CallT(q_956, V.Undef, ((V)((-4D))), ((V)((-66D)))).Listed();
bx_966 = _t1012.Get(0);
by_967 = _t1012.Get(1);
}
{ Tup _t1013 = CallT(q_956, V.Undef, ((V)(4D)), ((V)((-66D)))).Listed();
cx_968 = _t1013.Get(0);
cy_969 = _t1013.Get(1);
}
{ Tup _t1014 = CallT(q_956, V.Undef, ((V)(6D)), ((V)(0D))).Listed();
ex_970 = _t1014.Get(0);
ey_971 = _t1014.Get(1);
}
Call(P_160, V.Undef, g_946, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(ax_964) - (3D * ToNum(k_949))))))).S(" ").V(Call(r2_21, V.Undef, ay_965)).S("Q").V(Call(r2_21, V.Undef, ax_964)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ay_965) - (6D * ToNum(k_949))))))).S(" ").V(Call(r2_21, V.Undef, bx_966)).S(" ").V(Call(r2_21, V.Undef, by_967)).S("L").V(Call(r2_21, V.Undef, cx_968)).S(" ").V(Call(r2_21, V.Undef, cy_969)).S("Q").V(Call(r2_21, V.Undef, ex_970)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ey_971) - (6D * ToNum(k_949))))))).S(" ").V(Call(r2_21, V.Undef, Add(ex_970, ((V)((3D * ToNum(k_949))))))).S(" ").V(Call(r2_21, V.Undef, ey_971)).S("Z").End())), trunk_959, (Truthy(ink_958) ? Lit(ref _sh[53], _ln[53], ink_958, Call(r2_21, V.Undef, ((V)(lw_963))), ((V)("round"))) : V.Null));
if (Truthy(ink_958)) {
Call(P_160, V.Undef, g_946, InvokeC(InvokeC(cs_957, "map", ref _mc1003[85], Fn((V _arrowThis1028, int _argc1015, V _a1017, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
V a_1023 = default;
V b_1025 = default;
V r_1027 = default;
{ V _t1021 = ListOf(_a1017);
{ V _t1022 = GetIdx(_t1021, 0D);
a_1023 = _t1022; }
{ V _t1024 = GetIdx(_t1021, 1D);
b_1025 = _t1024; }
{ V _t1026 = GetIdx(_t1021, 2D);
r_1027 = _t1026; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_956, V.Undef, a_1023, b_1025)).Add(((V)(((ToNum(Add(r_1027, ((V)(2.4)))) * ToNum(k_949)) + 0.6)))).V);
}, 1, "", true)), "join", ref _mc1003[86], ((V)(""))), ink_958);
}
Call(P_160, V.Undef, g_946, InvokeC(InvokeC(cs_957, "map", ref _mc1003[87], Fn((V _arrowThis1042, int _argc1029, V _a1031, V _a1032, V _a1033, V _a1034, V[] _rest1030) => {
V a_1037 = default;
V b_1039 = default;
V r_1041 = default;
{ V _t1035 = ListOf(_a1031);
{ V _t1036 = GetIdx(_t1035, 0D);
a_1037 = _t1036; }
{ V _t1038 = GetIdx(_t1035, 1D);
b_1039 = _t1038; }
{ V _t1040 = GetIdx(_t1035, 2D);
r_1041 = _t1040; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_956, V.Undef, a_1037, b_1039)).Add(((V)((ToNum(r_1041) * ToNum(k_949))))).V);
}, 1, "", true)), "join", ref _mc1003[88], ((V)(""))), dk_960);
Call(P_160, V.Undef, g_946, InvokeC(InvokeC(cs_957, "map", ref _mc1003[89], Fn((V _arrowThis1056, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
V a_1051 = default;
V b_1053 = default;
V r_1055 = default;
{ V _t1049 = ListOf(_a1045);
{ V _t1050 = GetIdx(_t1049, 0D);
a_1051 = _t1050; }
{ V _t1052 = GetIdx(_t1049, 1D);
b_1053 = _t1052; }
{ V _t1054 = GetIdx(_t1049, 2D);
r_1055 = _t1054; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_956, V.Undef, ((V)((ToNum(a_1051) - (ToNum(r_1055) * 0.14)))), ((V)((ToNum(b_1053) - (ToNum(r_1055) * 0.16)))))).Add(((V)(((ToNum(r_1055) * ToNum(k_949)) * 0.78)))).V);
}, 1, "", true)), "join", ref _mc1003[90], ((V)(""))), mid_961);
Call(P_160, V.Undef, g_946, InvokeC(InvokeC(InvokeC(cs_957, "filter", ref _mc1003[91], Fn((V _arrowThis1079, int _argc1071, V c_1077, V i_1078, V _a1075, V _a1076, V[] _rest1072) => {
return (((ToNum(i_1078) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc1003[92], Fn((V _arrowThis1070, int _argc1057, V _a1059, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
V a_1065 = default;
V b_1067 = default;
V r_1069 = default;
{ V _t1063 = ListOf(_a1059);
{ V _t1064 = GetIdx(_t1063, 0D);
a_1065 = _t1064; }
{ V _t1066 = GetIdx(_t1063, 1D);
b_1067 = _t1066; }
{ V _t1068 = GetIdx(_t1063, 2D);
r_1069 = _t1068; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_956, V.Undef, ((V)((ToNum(a_1065) - (ToNum(r_1069) * 0.3)))), ((V)((ToNum(b_1067) - (ToNum(r_1069) * 0.34)))))).Add(((V)(((ToNum(r_1069) * ToNum(k_949)) * 0.36)))).V);
}, 1, "", true)), "join", ref _mc1003[93], ((V)(""))), lt_962);
if (!(Truthy(ink_958))) {
return default;
}
lf_972 = JsStrBuf.Local("");
{
double i_1080 = 0;
i_1080 = 0D;
while (true) {
if (!((i_1080 < 7D))) break;
V a_1082 = default;
V b_1083 = default;
V r_1084 = default;
V lx_1085 = default;
V ly_1086 = default;
double w_1087 = 0;
double h_1088 = 0;
{ V _t1089 = GetIdx(cs_957, (i_1080 % 6D));
{ V _t1090 = ListOf(_t1089);
{ V _t1091 = GetIdx(_t1090, 0D);
a_1082 = _t1091; }
{ V _t1092 = GetIdx(_t1090, 1D);
b_1083 = _t1092; }
{ V _t1093 = GetIdx(_t1090, 2D);
r_1084 = _t1093; }
} }
{ Tup _t1094 = CallT(q_956, V.Undef, Add(a_1082, ((V)(((ToNum(Call(rnd_955, V.Undef)) - 0.5) * ToNum(r_1084))))), Add(b_1083, ((V)((((ToNum(Call(rnd_955, V.Undef)) - 0.3) * ToNum(r_1084)) * 0.8))))).Listed();
lx_1085 = _t1094.Get(0);
ly_1086 = _t1094.Get(1);
}
w_1087 = (2.4 * ToNum(k_949));
h_1088 = (1.2 * ToNum(k_949));
lf_972.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1085) - w_1087))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1086, ((V)(h_1088))))).S("Q").V(Call(r2_21, V.Undef, lx_1085)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1086) - (2D * h_1088)))))).S(" ").V(Call(r2_21, V.Undef, Add(lx_1085, ((V)(w_1087))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1086) - h_1088))))).S("Q").V(Call(r2_21, V.Undef, lx_1085)).S(" ").V(Call(r2_21, V.Undef, Add(ly_1086, ((V)((2D * h_1088)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1085) - w_1087))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1086, ((V)(h_1088))))).S("Z");
i_1080++;
}
}
Call(P_160, V.Undef, g_946, ((V)(lf_972.Str)), dk_960);
if (Truthy(dots_952)) {
JsStrBuf d_1095 = null;
double n_1096 = 0;
d_1095 = JsStrBuf.Local("");
n_1096 = (SEqS(dots_952, "apple") ? 6D : 9D);
{
double i_1097 = 0;
i_1097 = 0D;
while (true) {
if (!((i_1097 < n_1096))) break;
V a_1099 = default;
V b_1100 = default;
V r_1101 = default;
V px_1102 = default;
V py_1103 = default;
{ V _t1104 = GetIdx(cs_957, (i_1097 % 6D));
{ V _t1105 = ListOf(_t1104);
{ V _t1106 = GetIdx(_t1105, 0D);
a_1099 = _t1106; }
{ V _t1107 = GetIdx(_t1105, 1D);
b_1100 = _t1107; }
{ V _t1108 = GetIdx(_t1105, 2D);
r_1101 = _t1108; }
} }
{ Tup _t1109 = CallT(q_956, V.Undef, Add(a_1099, ((V)((((ToNum(Call(rnd_955, V.Undef)) - 0.5) * ToNum(r_1101)) * 1.3)))), Add(b_1100, ((V)((((ToNum(Call(rnd_955, V.Undef)) - 0.5) * ToNum(r_1101)) * 1.2))))).Listed();
px_1102 = _t1109.Get(0);
py_1103 = _t1109.Get(1);
}
d_1095.V(Call(C_159, V.Undef, px_1102, py_1103, ((V)((((SEqS(dots_952, "apple") ? 2.7 : 1.5) * ToNum(k_949)) + 0.3)))));
i_1097++;
}
}
Call(P_160, V.Undef, g_946, ((V)(d_1095.Str)), ((V)((SEqS(dots_952, "apple") ? "#e8392f" : (SEqS(dots_952, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_952, "apple") ? Lit(ref _sh[54], _ln[54], ((V)("#8f1f18")), Call(r2_21, V.Undef, ((V)(((0.8 * ToNum(k_949)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true);
LIVE_164 = Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c")));
MIDP_165 = Arr(((V)("#6a5a40")), ((V)("#8f7256")), ((V)("#63ad55")), ((V)("#8fcc73")), ((V)("#bfe6a2")));
PALE_166 = Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc")));
DOTS_167 = Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink")));
Call(row_158, V.Undef, ((V)(0.22)), ((V)(700D)), Fn((V _arrowThis1118, int _argc1110, V g_1116, V x0_1117, V _a1114, V _a1115, V[] _rest1111) => {
Call(P_160, V.Undef, g_1116, ((V)(JsStrBuf.Begin().S("M").V(x0_1117).S(" ").N(HZ_154).S("V").N((HZ_154 - 16D)).S("Q").V(Add(x0_1117, ((V)(175D)))).S(" ").N((HZ_154 - 28D)).S(" ").V(Add(x0_1117, ((V)(350D)))).S(" ").N((HZ_154 - 17D)).S("T").V(Add(x0_1117, ((V)(700D)))).S(" ").N((HZ_154 - 16D)).S("V").N(HZ_154).S("Z").End())), ((V)("#cfe7bf")));
{
double i_1119 = 0;
i_1119 = 0D;
while (true) {
if (!((i_1119 < 14D))) break;
Call(tree_163, V.Undef, g_1116, Add(Add(x0_1117, ((V)(18D))), ((V)((i_1119 * 50D)))), ((V)((HZ_154 - 14D))), ((V)((0.44 + (((i_1119 * 37D) % 10D) / 70D)))), PALE_166, ((V)((11D + (i_1119 * 7D)))));
i_1119++;
}
}
return default;
}, 2, "", true));
Call(row_158, V.Undef, ((V)(0.32)), ((V)(744D)), Fn((V _arrowThis1129, int _argc1121, V g_1127, V x0_1128, V _a1125, V _a1126, V[] _rest1122) => {
{
double i_1130 = 0;
i_1130 = 0D;
while (true) {
if (!((i_1130 < 12D))) break;
Call(tree_163, V.Undef, g_1127, Add(Add(x0_1128, ((V)(30D))), ((V)((i_1130 * 62D)))), ((V)((HZ_154 - 6D))), ((V)((0.68 + (((i_1130 * 53D) % 10D) / 60D)))), MIDP_165, ((V)((3D + (i_1130 * 17D)))), ((V)((NumTruthy((i_1130 % 3D)) ? "white" : "pink"))));
i_1130++;
}
}
return default;
}, 2, "", true));
INK_168 = ((V)("#4b3b22"));
house_169 = Fn((V _arrowThis1145, int _argc1132, V g_1138, V x_1139, V k_1140, V wall_1141, V[] _rest1133) => {
MC[] _mc1173 = _mc;
double w_1146 = 0;
double h_1147 = 0;
double rh_1148 = 0;
double y_1149 = 0;
double L_1150 = 0;
double T_1151 = 0;
V ol_1152 = default;
JsStrBuf d_1153 = null;
double ox_1154 = 0;
V board_1142 = default;
V roof_1143 = default;
V roofHi_1144 = default;
board_1142 = (_argc1132 > 4 ? _rest1133[0] : V.Undef);
roof_1143 = (_argc1132 > 5 ? _rest1133[1] : V.Undef);
roofHi_1144 = (_argc1132 > 6 ? _rest1133[2] : V.Undef);
w_1146 = (150D * ToNum(k_1140));
h_1147 = (62D * ToNum(k_1140));
rh_1148 = (44D * ToNum(k_1140));
y_1149 = (HZ_154 - 30D);
L_1150 = (ToNum(x_1139) - (w_1146 / 2D));
T_1151 = (y_1149 - h_1147);
ol_1152 = Lit(ref _sh[55], _ln[55], INK_168, ((V)(2D)), ((V)("round")));
Call(P_160, V.Undef, g_1138, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(L_1150)))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1151)))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1150 + w_1146))))).S("V").N((y_1149 + 30D)).S("H").V(Call(r2_21, V.Undef, ((V)(L_1150)))).S("Z").End())), wall_1141, ol_1152);
d_1153 = JsStrBuf.Local("");
{
double yy_1155 = 0;
yy_1155 = (T_1151 + (7D * ToNum(k_1140)));
while (true) {
if (!((yy_1155 < (y_1149 + 30D)))) break;
d_1153.S("M").V(Call(r2_21, V.Undef, ((V)((L_1150 + 1D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1155)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1150 + w_1146) - 1D)))));
yy_1155 = (yy_1155 + (7D * ToNum(k_1140)));
}
}
Call(P_160, V.Undef, g_1138, ((V)(d_1153.Str)), ((V)("none")), Lit(ref _sh[56], _ln[56], board_1142, ((V)(1.2))));
Call(P_160, V.Undef, g_1138, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1150 - 2D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1151)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1150 + w_1146) + 2D))))).S("V").V(Call(r2_21, V.Undef, ((V)((T_1151 + (5D * ToNum(k_1140))))))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1150 - 2D))))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[57], _ln[57], INK_168, ((V)(1.4))));
ox_1154 = (10D * ToNum(k_1140));
Call(P_160, V.Undef, g_1138, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1150 - ox_1154))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1151 + 1D))))).S("L").V(Call(r2_21, V.Undef, x_1139)).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1151 - rh_1148))))).S("L").V(Call(r2_21, V.Undef, ((V)(((L_1150 + w_1146) + ox_1154))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1151 + 1D))))).S("Z").End())), roof_1143, ol_1152);
d_1153.Set("");
{
double j_1157 = 0;
j_1157 = 1D;
while (true) {
if (!((j_1157 <= 3D))) break;
double f_1159 = 0;
double yy_1160 = 0;
f_1159 = (j_1157 / 4D);
yy_1160 = ((T_1151 - rh_1148) + (rh_1148 * f_1159));
d_1153.S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_1139) - (((w_1146 / 2D) + ox_1154) * f_1159)) + 3D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1160)))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(Add(x_1139, ((V)((((w_1146 / 2D) + ox_1154) * f_1159))))) - 3D)))));
j_1157++;
}
}
Call(P_160, V.Undef, g_1138, ((V)(d_1153.Str)), ((V)("none")), Lit(ref _sh[58], _ln[58], roofHi_1144, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1173[94], Fn((V _arrowThis1168, int _argc1161, V u_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
V cx_1169 = default;
double ww_1170 = 0;
double hh_1171 = 0;
double wy_1172 = 0;
cx_1169 = Add(x_1139, ((V)((ToNum(u_1167) * w_1146))));
ww_1170 = (22D * ToNum(k_1140));
hh_1171 = (20D * ToNum(k_1140));
wy_1172 = (T_1151 + (14D * ToNum(k_1140)));
Call(P_160, V.Undef, g_1138, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(cx_1169) - (ww_1170 / 2D)) - (8D * ToNum(k_1140))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1172)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1140)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1171)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1140)))))).S("ZM").V(Call(r2_21, V.Undef, Add(Add(cx_1169, ((V)((ww_1170 / 2D)))), k_1140))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1172)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1140)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1171)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1140)))))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[59], _ln[59], INK_168, ((V)(1.2))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[60], _ln[60], Call(r2_21, V.Undef, ((V)((ToNum(cx_1169) - (ww_1170 / 2D))))), Call(r2_21, V.Undef, ((V)(wy_1172))), Call(r2_21, V.Undef, ((V)(ww_1170))), Call(r2_21, V.Undef, ((V)(hh_1171))), ((V)(2D)), ((V)("url(#dkPane)")), ((V)("#ffffff")), ((V)(2.6))), g_1138);
Call(P_160, V.Undef, g_1138, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, cx_1169)).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1172)))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1171)))).S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(cx_1169) - (ww_1170 / 2D)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((wy_1172 + (hh_1171 / 2D)))))).S("h").V(Call(r2_21, V.Undef, ((V)(ww_1170)))).End())), ((V)("none")), Lit(ref _sh[61], _ln[61], ((V)("#ffffff")), ((V)(1.8))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[62], _ln[62], Call(r2_21, V.Undef, ((V)(((ToNum(cx_1169) - (ww_1170 / 2D)) - 1.3)))), Call(r2_21, V.Undef, ((V)((wy_1172 - 1.3)))), Call(r2_21, V.Undef, ((V)((ww_1170 + 2.6)))), Call(r2_21, V.Undef, ((V)((hh_1171 + 2.6)))), ((V)(3D)), ((V)("none")), INK_168, ((V)(1D))), g_1138);
return default;
}, 1, "", true));
return default;
}, 7, "", true);
FT_170 = 792D;
HS_171 = Arr(Arr(((V)(150D)), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)(560D)), ((V)(0.85)), ((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc"))));
Call(row_158, V.Undef, ((V)(0.45)), ((V)(FT_170)), Fn((V _arrowThis1182, int _argc1174, V g_1180, V x0_1181, V _a1178, V _a1179, V[] _rest1175) => {
MC[] _mc1235 = _mc;
V inHouse_1183 = default;
double fy_1184 = 0;
JsStrBuf bo_1185 = null;
JsStrBuf bd_1186 = null;
JsStrBuf bm_1187 = null;
JsStrBuf bl_1188 = null;
JsStrBuf d_1189 = null;
JsStrBuf gr_1190 = null;
inHouse_1183 = Fn((V _arrowThis1198, int _argc1191, V x_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
MC[] _mc1211 = _mc;
return InvokeC(HS_171, "some", ref _mc1211[95], Fn((V _arrowThis1210, int _argc1199, V _a1201, V _a1202, V _a1203, V _a1204, V[] _rest1200) => {
V hx_1207 = default;
V k_1209 = default;
{ V _t1205 = ListOf(_a1201);
{ V _t1206 = GetIdx(_t1205, 0D);
hx_1207 = _t1206; }
{ V _t1208 = GetIdx(_t1205, 1D);
k_1209 = _t1208; }
}
return ((System.Math.Abs((ToNum(x_1197) - ToNum(hx_1207))) < ((75D * ToNum(k_1209)) - 10D)) ? V.True : V.False);
}, 1, "", true));
}, 1, "", true);
{
double i_1212 = 0;
i_1212 = 0D;
while (true) {
if (!((i_1212 < 11D))) break;
double x_1214 = 0;
x_1214 = (20D + (i_1212 * 72D));
if (!(Truthy(Call(inHouse_1183, V.Undef, ((V)(x_1214)))))) {
Call(tree_163, V.Undef, g_1180, Add(x0_1181, ((V)(x_1214))), ((V)((HZ_154 + 2D))), ((V)((0.94 + (((i_1212 * 71D) % 10D) / 45D)))), LIVE_164, ((V)((5D + (i_1212 * 13D)))), GetIdx(DOTS_167, (i_1212 % 8D)));
}
i_1212++;
}
}
InvokeC(HS_171, "forEach", ref _mc1235[96], Fn((V _arrowThis1234, int _argc1215, V _a1217, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
V x_1223 = default;
V k_1225 = default;
V wall_1227 = default;
V board_1229 = default;
V roof_1231 = default;
V hi_1233 = default;
{ V _t1221 = ListOf(_a1217);
{ V _t1222 = GetIdx(_t1221, 0D);
x_1223 = _t1222; }
{ V _t1224 = GetIdx(_t1221, 1D);
k_1225 = _t1224; }
{ V _t1226 = GetIdx(_t1221, 2D);
wall_1227 = _t1226; }
{ V _t1228 = GetIdx(_t1221, 3D);
board_1229 = _t1228; }
{ V _t1230 = GetIdx(_t1221, 4D);
roof_1231 = _t1230; }
{ V _t1232 = GetIdx(_t1221, 5D);
hi_1233 = _t1232; }
}
return Call(house_169, V.Undef, g_1180, Add(x0_1181, x_1223), k_1225, wall_1227, board_1229, roof_1231, hi_1233);
}, 1, "", true));
fy_1184 = (HZ_154 - 38D);
bo_1185 = JsStrBuf.Local("");
bd_1186 = JsStrBuf.Local("");
bm_1187 = JsStrBuf.Local("");
bl_1188 = JsStrBuf.Local("");
{
double x_1236 = 0;
x_1236 = 8D;
while (true) {
if (!((x_1236 < FT_170))) break;
double r_1238 = 0;
V cx_1239 = default;
double cy_1240 = 0;
if (Truthy(Call(inHouse_1183, V.Undef, ((V)(x_1236))))) {
goto _cont1237;
}
r_1238 = (11D + ((x_1236 * 7D) % 5D));
cx_1239 = Add(x0_1181, ((V)(x_1236)));
cy_1240 = (fy_1184 + 2D);
bo_1185.V(Call(C_159, V.Undef, cx_1239, ((V)(cy_1240)), ((V)((r_1238 + 2.2)))));
bd_1186.V(Call(C_159, V.Undef, cx_1239, ((V)(cy_1240)), ((V)(r_1238))));
bm_1187.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1239) - (r_1238 * 0.18)))), ((V)((cy_1240 - (r_1238 * 0.2)))), ((V)((r_1238 * 0.74)))));
bl_1188.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1239) - (r_1238 * 0.36)))), ((V)((cy_1240 - (r_1238 * 0.4)))), ((V)((r_1238 * 0.3)))));
_cont1237: ;
x_1236 = (x_1236 + 30D);
}
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[63], _ln[63], x0_1181, ((V)((fy_1184 + 4D))), ((V)(FT_170)), ((V)(((HZ_154 - fy_1184) - 2D))), ((V)("#5daa45"))), g_1180);
Call(P_160, V.Undef, g_1180, ((V)(bo_1185.Str)), INK_168);
Call(P_160, V.Undef, g_1180, ((V)(bd_1186.Str)), ((V)("#3f9e37")));
Call(P_160, V.Undef, g_1180, ((V)(bm_1187.Str)), ((V)("#6cc24f")));
Call(P_160, V.Undef, g_1180, ((V)(bl_1188.Str)), ((V)("#aee87c")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[64], _ln[64], x0_1181, ((V)((fy_1184 + 10D))), ((V)(FT_170)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1180);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[65], _ln[65], x0_1181, ((V)((fy_1184 + 26D))), ((V)(FT_170)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1180);
d_1189 = JsStrBuf.Local("");
gr_1190 = JsStrBuf.Local("");
{
V x_1241 = default;
x_1241 = x0_1181;
while (true) {
if (!(Lt(x_1241, Add(x0_1181, ((V)(FT_170)))))) break;
d_1189.S("M").V(x_1241).S(" ").N((fy_1184 + 40D)).S("V").N((fy_1184 + 6D)).S("L").V(Add(x_1241, ((V)(6D)))).S(" ").N(fy_1184).S("L").V(Add(x_1241, ((V)(12D)))).S(" ").N((fy_1184 + 6D)).S("V").N((fy_1184 + 40D)).S("Z");
if (((ToNum(x_1241) % 36D) == 0D)) {
gr_1190.S("M").V(Add(x_1241, ((V)(5D)))).S(" ").N((fy_1184 + 14D)).S("v").N((10D + (ToNum(x_1241) % 7D)));
}
x_1241 = Add(x_1241, ((V)(18D)));
}
}
Call(P_160, V.Undef, g_1180, ((V)(d_1189.Str)), ((V)("#ecdcbc")), Lit(ref _sh[66], _ln[66], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_160, V.Undef, g_1180, ((V)(gr_1190.Str)), ((V)("none")), Lit(ref _sh[67], _ln[67], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], ((V)((-20D))), ((V)(HZ_154)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - HZ_154) + 20D))), ((V)("url(#dkGrass)"))), bg_147);
Call(row_158, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis1251, int _argc1243, V g_1249, V x0_1250, V _a1247, V _a1248, V[] _rest1244) => {
MC[] _mc1291 = _mc;
double sd_1252 = 0;
V rnd_1253 = default;
JsStrBuf d_1254 = null;
sd_1252 = 7D;
rnd_1253 = Fn((V _arrowThis1261, int _argc1255, V _a1257, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {
return ((V)(((sd_1252 = (((sd_1252 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_1254 = JsStrBuf.Local("");
{
double i_1262 = 0;
i_1262 = 0D;
while (true) {
if (!((i_1262 < 60D))) break;
V x_1264 = default;
double y_1265 = 0;
double k_1266 = 0;
x_1264 = Add(x0_1250, ((V)((ToNum(Call(rnd_1253, V.Undef)) * 780D))));
y_1265 = ((HZ_154 + 6D) + (ToNum(Call(rnd_1253, V.Undef)) * ((CY_155 - HZ_154) - 6D)));
k_1266 = (0.6 + (((y_1265 - HZ_154) / (CY_155 - HZ_154)) * 0.8));
d_1254.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1264) - (3D * k_1266)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1265 - (6D * k_1266)))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1264) - (1D * k_1266)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1265)))).S("M").V(Call(r2_21, V.Undef, Add(x_1264, ((V)((0.4 * k_1266)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1265 - (8D * k_1266)))))).S("L").V(Call(r2_21, V.Undef, x_1264)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1265)))).S("M").V(Call(r2_21, V.Undef, Add(x_1264, ((V)((3.2 * k_1266)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1265 - (5.5 * k_1266)))))).S("L").V(Call(r2_21, V.Undef, Add(x_1264, ((V)((1D * k_1266)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1265))));
i_1262++;
}
}
Call(P_160, V.Undef, g_1249, ((V)(d_1254.Str)), ((V)("none")), Lit(ref _sh[69], _ln[69], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
sd_1252 = 99D;
{
double i_1267 = 0;
i_1267 = 0D;
while (true) {
if (!((i_1267 < 14D))) break;
V x_1269 = default;
double y_1270 = 0;
double k_1271 = 0;
V c_1272 = default;
JsStrBuf f_1273 = null;
x_1269 = Add(x0_1250, ((V)((ToNum(Call(rnd_1253, V.Undef)) * 780D))));
y_1270 = ((HZ_154 + 12D) + (ToNum(Call(rnd_1253, V.Undef)) * ((CY_155 - HZ_154) - 24D)));
k_1271 = (0.7 + (((y_1270 - HZ_154) / (CY_155 - HZ_154)) * 0.6));
c_1272 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1267 % 4D));
f_1273 = JsStrBuf.Local("");
{
double j_1274 = 0;
j_1274 = 0D;
while (true) {
if (!((j_1274 < 5D))) break;
f_1273.V(Call(C_159, V.Undef, Add(x_1269, ((V)(((FdLibm.Cos((j_1274 * 1.2566)) * 2.6) * k_1271)))), ((V)((y_1270 + ((FdLibm.Sin((j_1274 * 1.2566)) * 2.6) * k_1271)))), ((V)((1.9 * k_1271)))));
j_1274++;
}
}
Call(P_160, V.Undef, g_1249, ((V)(f_1273.Str)), c_1272);
Call(P_160, V.Undef, g_1249, Call(C_159, V.Undef, x_1269, ((V)(y_1270)), ((V)((1.3 * k_1271)))), ((V)("#ffb84a")));
i_1267++;
}
}
InvokeC(Arr(Arr(((V)(120D)), ((V)(0.4))), Arr(((V)(470D)), ((V)(0.75))), Arr(((V)(690D)), ((V)(0.3))), Arr(((V)(330D)), ((V)(0.15)))), "forEach", ref _mc1291[97], Fn((V _arrowThis1287, int _argc1276, V _a1278, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
double y_1288 = 0;
double k_1289 = 0;
V mx_1290 = default;
V x_1284 = default;
V u_1286 = default;
{ V _t1282 = ListOf(_a1278);
{ V _t1283 = GetIdx(_t1282, 0D);
x_1284 = _t1283; }
{ V _t1285 = GetIdx(_t1282, 1D);
u_1286 = _t1285; }
}
y_1288 = ((HZ_154 + 10D) + (ToNum(u_1286) * ((CY_155 - HZ_154) - 18D)));
k_1289 = (1.6 + (ToNum(u_1286) * 1.1));
mx_1290 = Add(x0_1250, x_1284);
Call(P_160, V.Undef, g_1249, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(mx_1290) - (1.6 * k_1289)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1288)))).S("V").V(Call(r2_21, V.Undef, ((V)((y_1288 - (4D * k_1289)))))).S("H").V(Call(r2_21, V.Undef, Add(mx_1290, ((V)((1.6 * k_1289)))))).S("V").V(Call(r2_21, V.Undef, ((V)(y_1288)))).S("Z").End())), ((V)("#f6ecdc")), Lit(ref _sh[70], _ln[70], ((V)("#8a6a4a")), ((V)(0.7))));
Call(P_160, V.Undef, g_1249, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(mx_1290) - (5D * k_1289)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1288 - (3.6 * k_1289)))))).S("Q").V(Call(r2_21, V.Undef, mx_1290)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1288 - (10D * k_1289)))))).S(" ").V(Call(r2_21, V.Undef, Add(mx_1290, ((V)((5D * k_1289)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1288 - (3.6 * k_1289)))))).S("Z").End())), ((V)("#d9824e")), Lit(ref _sh[71], _ln[71], ((V)("#7a4428")), ((V)(0.8)), ((V)("round"))));
Call(P_160, V.Undef, g_1249, Add(Call(C_159, V.Undef, ((V)((ToNum(mx_1290) - (1.6 * k_1289)))), ((V)((y_1288 - (5.6 * k_1289)))), ((V)((0.8 * k_1289)))), Call(C_159, V.Undef, Add(mx_1290, ((V)((1.8 * k_1289)))), ((V)((y_1288 - (4.9 * k_1289)))), ((V)((0.6 * k_1289))))), ((V)("#fff4e6")));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(230D)), ((V)(0.55)), ((V)(1.9))), Arr(((V)(560D)), ((V)(0.35)), ((V)(1.5))), Arr(((V)(760D)), ((V)(0.7)), ((V)(2.3))), Arr(((V)(380D)), ((V)(0.9)), ((V)(1.7)))), "forEach", ref _mc1291[98], Fn((V _arrowThis1305, int _argc1292, V _a1294, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
double y_1306 = 0;
V sx_1307 = default;
V x_1300 = default;
V u_1302 = default;
V k_1304 = default;
{ V _t1298 = ListOf(_a1294);
{ V _t1299 = GetIdx(_t1298, 0D);
x_1300 = _t1299; }
{ V _t1301 = GetIdx(_t1298, 1D);
u_1302 = _t1301; }
{ V _t1303 = GetIdx(_t1298, 2D);
k_1304 = _t1303; }
}
y_1306 = ((HZ_154 + 10D) + (ToNum(u_1302) * ((CY_155 - HZ_154) - 18D)));
sx_1307 = Add(x0_1250, x_1300);
Call(P_160, V.Undef, g_1249, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1307) - (7D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1306)))).S("Q").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1307) - (6D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (6D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, sx_1307)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (6D * ToNum(k_1304))))))).S("Q").V(Call(r2_21, V.Undef, Add(sx_1307, ((V)((7D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (6D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1307, ((V)((7D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1306)))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[72], _ln[72], ((V)("#6f757d")), ((V)(0.8))));
Call(P_160, V.Undef, g_1249, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1307) - (4D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (3.6 * ToNum(k_1304))))))).S("Q").V(Call(r2_21, V.Undef, sx_1307)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (5.6 * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1307, ((V)((3D * ToNum(k_1304))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1306 - (4.4 * ToNum(k_1304))))))).End())), ((V)("none")), Lit(ref _sh[73], _ln[73], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[74], _ln[74], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - CY_155) + 20D))), ((V)("url(#dkCourt)"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[75], _ln[75], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(6D)), ((V)("#f8f4ec"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[76], _ln[76], ((V)((-20D))), ((V)((CY_155 + 6D))), Add(W_149, ((V)(40D))), ((V)(2D)), ((V)("#c3b8a5"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[77], _ln[77], ((V)((-20D))), ((V)((CY_155 - 0.8))), Add(W_149, ((V)(40D))), ((V)(1.8)), ((V)("#7d7262"))), bg_147);
JT_172 = 936D;
Call(row_158, V.Undef, ((V)(1D)), ((V)(JT_172)), Fn((V _arrowThis1316, int _argc1308, V g_1314, V x0_1315, V _a1312, V _a1313, V[] _rest1309) => {
double sd_1317 = 0;
V rnd_1318 = default;
JsStrBuf j_1319 = null;
JsStrBuf jh_1320 = null;
JsStrBuf d_1321 = null;
JsStrBuf e_1322 = null;
JsStrBuf b_1323 = null;
JsStrBuf ck_1324 = null;
sd_1317 = 31D;
rnd_1318 = Fn((V _arrowThis1331, int _argc1325, V _a1327, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
return ((V)(((sd_1317 = (((sd_1317 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
j_1319 = JsStrBuf.Local("");
jh_1320 = JsStrBuf.Local("");
d_1321 = JsStrBuf.Local("");
e_1322 = JsStrBuf.Local("");
b_1323 = JsStrBuf.Local("");
ck_1324 = JsStrBuf.Local("");
{
V x_1332 = default;
x_1332 = x0_1315;
while (true) {
if (!(Lt(x_1332, Add(x0_1315, ((V)(JT_172)))))) break;
j_1319.S("M").V(x_1332).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1332) - 14D)).S(" ").V(H_150);
jh_1320.S("M").V(Add(x_1332, ((V)(2D)))).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1332) - 12D)).S(" ").V(H_150);
j_1319.S("M").V(Add(x_1332, ((V)(2D)))).S(" ").N(CY_155).S("V").N((CY_155 + 6D));
x_1332 = Add(x_1332, ((V)(156D)));
}
}
{
double i_1334 = 0;
i_1334 = 0D;
while (true) {
if (!((i_1334 < 60D))) break;
V x_1336 = default;
double y_1337 = 0;
x_1336 = Add(x0_1315, ((V)((ToNum(Call(rnd_1318, V.Undef)) * JT_172))));
y_1337 = ((CY_155 + 11D) + (ToNum(Call(rnd_1318, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
d_1321.V(Call(C_159, V.Undef, x_1336, ((V)(y_1337)), ((V)((0.8 + (ToNum(Call(rnd_1318, V.Undef)) * 0.7))))));
i_1334++;
}
}
{
double i_1338 = 0;
i_1338 = 0D;
while (true) {
if (!((i_1338 < 30D))) break;
V x_1340 = default;
double y_1341 = 0;
x_1340 = Add(x0_1315, ((V)((ToNum(Call(rnd_1318, V.Undef)) * JT_172))));
y_1341 = ((CY_155 + 11D) + (ToNum(Call(rnd_1318, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
e_1322.V(Call(C_159, V.Undef, x_1340, ((V)(y_1341)), ((V)((0.7 + (ToNum(Call(rnd_1318, V.Undef)) * 0.5))))));
i_1338++;
}
}
{
V x_1342 = default;
x_1342 = Add(x0_1315, ((V)(6D)));
while (true) {
if (!(Lt(x_1342, Add(x0_1315, ((V)(JT_172)))))) break;
b_1323.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1342) - 3D))))).S(" ").N((CY_155 - 5D)).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1342) - 1D))))).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1342, ((V)(0.5))))).S(" ").N((CY_155 - 7D)).S("L").V(Call(r2_21, V.Undef, x_1342)).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1342, ((V)(3.4))))).S(" ").N((CY_155 - 4.5)).S("L").V(Call(r2_21, V.Undef, Add(x_1342, ((V)(1D))))).S(" ").N((CY_155 + 1D));
x_1342 = Add(x_1342, ((V)((22D + (ToNum(Call(rnd_1318, V.Undef)) * 26D)))));
}
}
ck_1324.Set(JsStrBuf.Begin().S("M").V(Add(x0_1315, ((V)(40D)))).S(" ").N((CY_155 + 24D)).S("l14 -2l12 4l10 -3M").V(Add(x0_1315, ((V)(520D)))).S(" ").N((CY_155 + 36D)).S("l18 4l9 -2l11 1M").V(Add(x0_1315, ((V)(790D)))).S(" ").N((CY_155 + 18D)).S("l10 5l12 -1").End());
Call(P_160, V.Undef, g_1314, ((V)(jh_1320.Str)), ((V)("none")), Lit(ref _sh[78], _ln[78], ((V)("#faf6ef")), ((V)(1.4))));
Call(P_160, V.Undef, g_1314, ((V)(j_1319.Str)), ((V)("none")), Lit(ref _sh[79], _ln[79], ((V)("#9f9483")), ((V)(1.8))));
Call(P_160, V.Undef, g_1314, ((V)(d_1321.Str)), ((V)("#c9bfae")));
Call(P_160, V.Undef, g_1314, ((V)(e_1322.Str)), ((V)("#fbf8f2")));
Call(P_160, V.Undef, g_1314, ((V)(ck_1324.Str)), ((V)("none")), Lit(ref _sh[80], _ln[80], ((V)("#aca18f")), ((V)(1.1)), ((V)("round")), ((V)("round"))));
Call(P_160, V.Undef, g_1314, ((V)(b_1323.Str)), ((V)("none")), Lit(ref _sh[81], _ln[81], ((V)("#5fae46")), ((V)(1.2)), ((V)("round"))));
return default;
}, 2, "", true));
hoopsB_173 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
glow_174 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], ((V)("none")), ((V)(0D)), ((V)(0D))), bg_147);
shK_175 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[83], _ln[83], ((V)((21D * s_151))), ((V)((3D * s_151))), ((V)("#3a2a55")), ((V)(0.16))), bg_147);
shB_176 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], ((V)((RB_25 * s_151))), ((V)((2.6 * s_151))), ((V)("#3a2a55")), ((V)(0.18))), bg_147);
trailP_177 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("#ffffff")), ((V)(0.55))), fg_148);
slotA_178 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
hoopsF_179 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
slotB_180 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
crownG_181 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[86], _ln[86], ((V)("hidden"))), fg_148);
coinsL_182 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4)), ((V)("round"))), crownG_181);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[88], _ln[88], ((V)((-4.5))), ((V)(2D)), ((V)("#ff6f91"))), crownG_181);
ballB_183 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_178);
ballS_184 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_178);
R0_185 = (RB_25 * s_151);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[89], _ln[89], Call(r2_21, V.Undef, ((V)(R0_185))), ((V)("url(#ygBall)"))), ballB_183);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_185 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_185 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_183);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_185))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_185)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_185))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_185)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_184);
me_186 = InvokeC(ctx_146, "creature", ref _mc1344[99], GetC(ctx_146, "playerKey", ref _ic859[418]), Lit(ref _sh[92], _ln[92], ((V)(14D))));
start0_187 = ((V)(0D));
b_188 = V.Undef;
phase_189 = V.Undef;
cam_190 = V.Undef;
hoops_191 = V.Undef;
coins_192 = V.Undef;
smooth_193 = V.Undef;
mult_194 = V.Undef;
made_195 = V.Undef;
real_196 = V.Undef;
facing_197 = V.Undef;
dead_198 = V.Undef;
won_199 = V.Undef;
tapped_200 = V.Undef;
t_201 = V.Undef;
trail_202 = V.Undef;
trailT_203 = V.Undef;
flapT_204 = V.Undef;
denyT_205 = V.Undef;
told_206 = V.Undef;
kid_207 = V.Undef;
wind_208 = V.Undef;
spd_209 = V.Undef;
dribU_210 = V.Undef;
live_211 = (false ? V.True : V.False);
crown_212 = (false ? V.True : V.False);
bestRun_213 = ((V)(0D));
ballIn_214 = V.Null;
lastTm_215 = 0D;
settled_216 = (false ? V.True : V.False);
fly_217 = Arr();
try {
crown_212 = (SEqS(InvokeC(GV("localStorage", ref _ic859[419]), "getItem", ref _mc1344[100], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_213 = (((V)(ToNum(InvokeC(GV("localStorage", ref _ic859[420]), "getItem", ref _mc1344[101], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t1345 && Truthy(_t1345) ? _t1345 : ((V)(0D)));
} catch (System.Exception _ex1346) {
V e_1347 = default;
e_1347 = Caught(_ex1346);

}
size_218 = Fn((V _arrowThis1355, int _argc1348, V i_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
return ((V)((GeN(i_1354, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_1354) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_219 = Fn((V _arrowThis1362, int _argc1356, V n_535, V _a1359, V _a1360, V _a1361, V[] _rest1357) => {
return ((V)((LtN(n_535, 3D) ? 1D : 2D)));
}, 1, "", true);
target_220 = Fn((V _arrowThis1369, int _argc1363, V _a1365, V _a1366, V _a1367, V _a1368, V[] _rest1364) => {
MC[] _mc1379 = _mc;
return InvokeC(hoops_191, "find", ref _mc1379[102], Fn((V _arrowThis1377, int _argc1370, V o_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
IC[] _ic1378 = _ic;
return (!(Truthy(GetC(o_1376, "scored", ref _ic1378[421]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_221 = Fn((V _arrowThis1387, int _argc1380, V x_1386, V _a1383, V _a1384, V _a1385, V[] _rest1381) => {
return ((V)(((ToNum(x_1386) - ToNum(cam_190)) * s_151)));
}, 1, "", true);
speedFor_232 = Fn((V _arrowThis1395, int _argc1388, V o_1394, V _a1391, V _a1392, V _a1393, V[] _rest1389) => {
IC[] _ic1396 = _ic;
return ((V)((Truthy((o_1394 is var _t1397 && !Truthy(_t1397) ? _t1397 : GetC(o_1394, "front", ref _ic1396[423]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1394, "i", ref _ic1396[422])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_195) * 1.4))))));
}, 1, "", true);
rigAt_242 = FnTup((V _arrowThis1406, int _argc1398, V rx_1404, V ry_1405, V _a1402, V _a1403, V[] _rest1399) => {
IC[] _ic1407 = _ic;
return new Tup(Add(GetC(kid_207, "x", ref _ic1407[424]), ((V)(((ToNum(rx_1404) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_207, "hop", ref _ic1407[425]))) + ((ToNum(ry_1405) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_244 = Fn((V _arrowThis1415, int _argc1408, V o_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
IC[] _ic1416 = _ic;
return ((V)(((ToNum(GetC(o_1414, "x", ref _ic1416[426])) - ToNum(GetC(o_1414, "RR", ref _ic1416[427]))) - 16D)));
}, 1, "", true);
api_250 = NewObj(11).Put("start", Fn((V _self1417, int _argc1418, V _a1420, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
MC[] _mc1424 = _mc;
if (_self1417.IsNullish) _self1417 = GlobalV;
live_211 = (true ? V.True : V.False);
Call(reset_248, V.Undef);
Call(pill_230, V.Undef);
InvokeC(ctx_146, "hint", ref _mc1424[103], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1425, int _argc1426, V dt_1432, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
MC[] _mc1440 = _mc;
IC[] _ic1439 = _ic;
V keep_1433 = default;
V f_1434 = default;
if (_self1425.IsNullish) _self1425 = GlobalV;
if (!(Truthy(live_211))) {
t_201 = Add(t_201, dt_1432);
if (SEqS(phase_189, "dribble")) {
Call(dribble_243, V.Undef, dt_1432);
}
Call(view_247, V.Undef, dt_1432);
return default;
}
t_201 = Add(t_201, dt_1432);
spd_209 = Add(spd_209, ((V)(((ToNum(Call(speedFor_232, V.Undef, Call(target_220, V.Undef))) - ToNum(spd_209)) * Min(1D, (ToNum(dt_1432) * 1.5))))));
if ((SEqS(phase_189, "dribble") || SEqS(phase_189, "windup"))) {
Call(dribble_243, V.Undef, dt_1432);
} else {
double n_1435 = 0;
double h_1436 = 0;
n_1435 = Max(1D, System.Math.Ceiling((ToNum(dt_1432) * 240D)));
h_1436 = (ToNum(dt_1432) / n_1435);
{
double i_1437 = 0;
i_1437 = 0D;
while (true) {
if (!((i_1437 < n_1435))) break;
Call(step_233, V.Undef, b_188, hoops_191, ((V)(h_1436)), spd_209, (true ? V.True : V.False));
i_1437++;
}
}
if ((SEqS(phase_189, "throw") && GeN(GetC(b_188, "vy", ref _ic1439[428]), 0D))) {
phase_189 = ((V)("play"));
if (!(Truthy(tapped_200))) {
InvokeC(ctx_146, "toast", ref _mc1440[104], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic1439[429])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_188, "y", ref _ic1439[430])) - 36D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_203 = Add(trailT_203, dt_1432)), 0.045)) {
trailT_203 = ((V)(0D));
PushC(trail_202, ref _mc1440[105], Arr(GetC(b_188, "x", ref _ic1439[431]), GetC(b_188, "y", ref _ic1439[432])));
if (GtN(GetLen(trail_202), 10D)) {
InvokeC(trail_202, "shift", ref _mc1440[106]);
}
}
}
cam_190 = ((V)((ToNum(((SEqS(phase_189, "dribble") || SEqS(phase_189, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_188, "x", ref _ic1439[433]))) - (LW_152 * LEAD_153))));
{
foreach (V _k1441 in new JsIter(hoops_191)) {
V o_1442 = default;
o_1442 = _k1441;
SetC(o_1442, "sway", ((V)(Max(0D, (ToNum(GetC(o_1442, "sway", ref _ic1439[434])) - (ToNum(dt_1432) * 2D))))), ref _ic1439[435]);
}
}
keep_1433 = InvokeC(hoops_191, "filter", ref _mc1440[107], Fn((V _arrowThis1450, int _argc1443, V o_1449, V _a1446, V _a1447, V _a1448, V[] _rest1444) => {
IC[] _ic1451 = _ic;
return ((GtN(GetC(o_1449, "right", ref _ic1451[436]), (ToNum(cam_190) - 60D)) || SEq(o_1449, GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_191, "filter", ref _mc1440[109], Fn((V _arrowThis1459, int _argc1452, V o_1458, V _a1455, V _a1456, V _a1457, V[] _rest1453) => {
MC[] _mc1460 = _mc;
return (!(Truthy(InvokeC(keep_1433, "includes", ref _mc1460[108], o_1458))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1440[110], dropHoop_229);
hoops_191 = keep_1433;
while ((LtN(GetC(GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)), "i", ref _ic1439[437]), LAST_30) && Lt(GetC(GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)), "x", ref _ic1439[438]), Add(Add(cam_190, ((V)(LW_152))), ((V)(320D)))))) {
Call(more_224, V.Undef);
}
f_1434 = ((!(Truthy(facing_197)) ? V.True : V.False) is var _t1471 && !Truthy(_t1471) ? _t1471 : InvokeC(hoops_191, "find", ref _mc1440[111], Fn((V _arrowThis1468, int _argc1461, V o_1467, V _a1464, V _a1465, V _a1466, V[] _rest1462) => {
IC[] _ic1469 = _ic;
return (GetC(o_1467, "front", ref _ic1469[439]) is var _t1470 && !Truthy(_t1470) ? _t1470 : (((ToNum(GetC(o_1467, "left", ref _ic1469[440])) - ToNum(cam_190)) < (LW_152 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1434)) {
facing_197 = ((V)(1D));
InvokeC(ctx_146, "toast", ref _mc1440[112], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_245, V.Undef, dt_1432);
Call(view_247, V.Undef, dt_1432);
return default;
}, 1, "update", false)).Put("down", down_249).Put("key", Fn((V _self1472, int _argc1473, V k_1479, V dn_1480, V _a1477, V _a1478, V[] _rest1474) => {
if (_self1472.IsNullish) _self1472 = GlobalV;
if (((SEqS(k_1479, " ") || SEqS(k_1479, "ArrowUp")) || SEqS(k_1479, "Enter"))) {
if (Truthy(dn_1480)) {
Call(down_249, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1481, int _argc1482, V _a1484, V _a1485, V _a1486, V _a1487, V[] _rest1483) => {
if (_self1481.IsNullish) _self1481 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1488, int _argc1489, V _a1491, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
if (_self1488.IsNullish) _self1488 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1495, int _argc1496, V _a1498, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
MC[] _mc1512 = _mc;
if (_self1495.IsNullish) _self1495 = GlobalV;
InvokeC(fly_217, "forEach", ref _mc1512[114], Fn((V _arrowThis1509, int _argc1502, V p_1508, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
MC[] _mc1511 = _mc;
IC[] _ic1510 = _ic;
return InvokeC(GetC(p_1508, "g", ref _ic1510[441]), "remove", ref _mc1511[113]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1519, int _argc1513, V _a1515, V _a1516, V _a1517, V _a1518, V[] _rest1514) => {
MC[] _mc1531 = _mc;
IC[] _ic1544 = _ic;
V o_1520 = default;
V under_1521 = default;
o_1520 = InvokeC(hoops_191, "find", ref _mc1531[115], Fn((V _arrowThis1529, int _argc1522, V q_1528, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
IC[] _ic1530 = _ic;
return ((!(Truthy(GetC(q_1528, "scored", ref _ic1530[442]))) && Le(((V)((ToNum(GetC(b_188, "x", ref _ic1530[443])) - RB_25))), Add(GetC(q_1528, "end", ref _ic1530[444]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1521 = InvokeC(hoops_191, "some", ref _mc1531[116], Fn((V _arrowThis1539, int _argc1532, V q_1538, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
IC[] _ic1540 = _ic;
return (((GetC(q_1538, "scored", ref _ic1540[445]) is var _t1541 && !Truthy(_t1541) ? _t1541 : (GtN(Add(GetC(b_188, "x", ref _ic1540[446]), ((V)(RB_25))), (ToNum(GetC(q_1538, "x", ref _ic1540[447])) - ToNum(GetC(q_1538, "RR", ref _ic1540[448])))) ? V.True : V.False)) is var _t1542 && !Truthy(_t1542) ? _t1542 : (Lt(((V)((ToNum(GetC(b_188, "x", ref _ic1540[449])) - RB_25))), GetC(q_1538, "end", ref _ic1540[450])) ? V.True : V.False)) is var _t1543 && !Truthy(_t1543) ? _t1543 : (GtN(GetC(b_188, "y", ref _ic1540[451]), (ToNum(GetC(q_1538, "y", ref _ic1540[452])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return Lit(ref _sh[95], _ln[95], phase_189, made_195, coins_192, mult_194, smooth_193, dead_198, won_199, (Truthy(Call(target_220, V.Undef)) ? GetC(Call(target_220, V.Undef), "i", ref _ic1544[453]) : V.Null), Lit(ref _sh[93], _ln[93], GetC(b_188, "x", ref _ic1544[454]), GetC(b_188, "y", ref _ic1544[455]), GetC(b_188, "vx", ref _ic1544[456]), GetC(b_188, "vy", ref _ic1544[457]), GetC(b_188, "lock", ref _ic1544[458])), (Truthy(o_1520) ? Lit(ref _sh[94], _ln[94], GetC(o_1520, "y", ref _ic1544[459]), GetC(o_1520, "k", ref _ic1544[460])) : V.Null), under_1521, GetC(kid_207, "st", ref _ic1544[461]), cam_190);
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1552, int _argc1545, V i_1551, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
start0_187 = i_1551;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1559, int _argc1553, V _a1555, V _a1556, V _a1557, V _a1558, V[] _rest1554) => {
return Call(down_249, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1560, int _argc1561, V taps_1567, V T_1568, V _a1565, V _a1566, V[] _rest1562) => {
MC[] _mc1582 = _mc;
IC[] _ic1595 = _ic;
V c_1569 = default;
V hs_1570 = default;
double hh_1571 = 0;
V ti_1572 = default;
double k_1573 = 0;
if (_self1560.IsNullish) _self1560 = GlobalV;
c_1569 = Object_assign(NewObj(0).V, b_188);
hs_1570 = InvokeC(hoops_191, "map", ref _mc1582[117], Fn((V _arrowThis1581, int _argc1574, V o_1580, V _a1577, V _a1578, V _a1579, V[] _rest1575) => {
return Object_assign(NewObj(0).V, o_1580);
}, 1, "", true));
hh_1571 = (1D / 120D);
ti_1572 = InvokeC(hs_1570, "findIndex", ref _mc1582[118], Fn((V _arrowThis1590, int _argc1583, V q_1589, V _a1586, V _a1587, V _a1588, V[] _rest1584) => {
IC[] _ic1591 = _ic;
return (!(Truthy(GetC(q_1589, "scored", ref _ic1591[462]))) ? V.True : V.False);
}, 1, "", true));
k_1573 = 0D;
{
double tt_1592 = 0;
tt_1592 = 0D;
while (true) {
if (!(Lt(((V)(tt_1592)), T_1568))) break;
V r_1594 = default;
while ((Lt(((V)(k_1573)), GetLen(taps_1567)) && (tt_1592 >= (ToNum(GetIdx(taps_1567, k_1573)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1569, "lock", ref _ic1595[463]), 0D))) {
SetC(c_1569, "vy", ((V)((-KICK_32))), ref _ic1595[464]);
}
k_1573++;
}
r_1594 = Call(step_233, V.Undef, c_1569, hs_1570, ((V)(hh_1571)), spd_209, (false ? V.True : V.False));
if (Truthy(r_1594)) {
return ((SEqN(r_1594, 1D) && !(Truthy(GetC(GetK(hs_1570, ti_1572), "touched", ref _ic1595[465])))) ? ((V)(2D)) : r_1594);
}
tt_1592 = (tt_1592 + hh_1571);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_248, V.Undef);
return api_250;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic44[466]);
at_42 = InvokeC(L_41, "findIndex", ref _mc1596[120], Fn((V _arrowThis1604, int _argc1597, V x_1603, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
IC[] _ic1605 = _ic;
return (SEqS(GetC(x_1603, "id", ref _ic1605[467]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _mc1596[121], Fn((V _arrowThis1613, int _argc1606, V x_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
IC[] _ic1614 = _ic;
return (SEqS(GetC(x_1612, "id", ref _ic1614[468]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _mc1596[123], Add(af_43, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_41, "splice", ref _mc1596[122], at_42, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
