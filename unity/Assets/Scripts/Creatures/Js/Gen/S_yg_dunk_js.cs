// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:169), called directly
        static double H563(double n_564) { return ((n_564 < 3D) ? 1D : 2D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(465);
_mc = NewMC(124);
_sh = new Shape[100];
_ln = new string[][] {
new string[] { "size", "top", "bot", "hi", "ink", "shade", "rot" },
new string[] { "armL", "armR", "lift", "sq", "pitch", "ly", "lx", "open", "smile", "hap", "noArm" },
new string[] { "i", "k", "x", "y", "RR", "front", "gold", "face", "T", "top", "bot", "pole", "scored", "touched", "sway" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "font-family", "font-weight", "font-size", "text-anchor", "fill" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "font-family", "font-weight", "font-size", "text-anchor", "fill" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "x", "y", "width", "height", "fill", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r", "fill", "stroke", "stroke-width" },
new string[] { "d", "transform", "fill" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-opacity", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "transform" },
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
MC[] _mc1633 = _mc;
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
InvokeC(YG_16, "add", ref _mc1633[119], NewObj(10).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self139, int _argc140, V ctx_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc1373 = _mc;
IC[] _ic888 = _ic;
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
V HI_225 = default;
V GP_226 = default;
V GPH_227 = default;
V GB_228 = default;
V GBH_229 = default;
V GW_230 = default;
V GT_231 = default;
V OW_232 = default;
V sign_233 = default;
V @base_234 = default;
V pole_235 = default;
V drawHoop_236 = default;
V netD_237 = default;
V dropHoop_238 = default;
V pill_239 = default;
V pillXY_240 = default;
V speedFor_241 = default;
V step_242 = default;
V hit_243 = default;
V breakStreak_244 = default;
V scored_245 = default;
V spawnCoins_246 = default;
V react_247 = default;
V finish_248 = default;
V die_249 = default;
V champion_250 = default;
V rigAt_251 = default;
V dribble_252 = default;
V spotX_253 = default;
V updKid_254 = default;
V poseKid_255 = default;
V view_256 = default;
V reset_257 = default;
V down_258 = default;
V api_259 = default;
if (_self139.IsNullish) _self139 = GlobalV;
mkHoop_222 = Fn((V _self260, int _argc261, V i_267, V x_268, V y_269, V _a266, V[] _rest262) => {
IC[] _ic276 = _ic;
V k_270 = default;
double R_271 = 0;
V front_272 = default;
V face_273 = default;
double T_274 = 0;
V o_275 = default;
if (_self260.IsNullish) _self260 = GlobalV;
k_270 = Call(size_218, V.Undef, i_267);
R_271 = (RR_26 * ToNum(k_270));
front_272 = (GeN(i_267, FACE_29) ? V.True : V.False);
face_273 = Add(Add(x_268, ((V)(R_271))), ((V)(Min((7D * ToNum(k_270)), 8D))));
T_274 = (5D * ToNum(k_270));
o_275 = Lit(ref _sh[2], _ln[2], i_267, k_270, x_268, y_269, ((V)(R_271)), front_272, (SEqN(i_267, LAST_30) ? V.True : V.False), face_273, ((V)(T_274)), ((V)((ToNum(y_269) - (41D * ToNum(k_270))))), Add(y_269, ((V)((7D * ToNum(k_270))))), (Truthy(front_272) ? x_268 : Add(Add(face_273, ((V)(T_274))), ((V)((26D * ToNum(k_270)))))), (false ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)));
SetC(o_275, "end", (Truthy(front_272) ? Add(x_268, ((V)(R_271))) : Add(face_273, ((V)(T_274)))), ref _ic276[12]);
SetC(o_275, "left", ((V)((Truthy(front_272) ? (ToNum(x_268) - (41D * ToNum(k_270))) : (ToNum(x_268) - R_271)))), ref _ic276[13]);
SetC(o_275, "right", (Truthy(front_272) ? Add(x_268, ((V)((41D * ToNum(k_270))))) : Add(GetC(o_275, "pole", ref _ic276[14]), ((V)((16D * ToNum(k_270)))))), ref _ic276[15]);
Call(drawHoop_236, V.Undef, o_275);
return o_275;
return default;
}, 3, "mkHoop", false);
nextHoop_223 = Fn((V _self277, int _argc278, V p_284, V _a281, V _a282, V _a283, V[] _rest279) => {
IC[] _ic290 = _ic;
V i_285 = default;
V k_286 = default;
double f_287 = 0;
double v_288 = 0;
double x_289 = 0;
if (_self277.IsNullish) _self277 = GlobalV;
if (!(Truthy(p_284))) {
return Call(mkHoop_222, V.Undef, start0_187, Call(cl_18, V.Undef, ((V)(((LW_152 * (1D - LEAD_153)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_285 = Add(GetC(p_284, "i", ref _ic290[16]), ((V)(1D)));
k_286 = Call(size_218, V.Undef, i_285);
f_287 = Min(1D, (ToNum(i_285) / REAL_28));
v_288 = (55D + (25D * f_287));
x_289 = ((ToNum(Add(GetC(p_284, "end", ref _ic290[17]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_287)) + (RR_26 * ToNum(k_286)));
return Call(mkHoop_222, V.Undef, i_285, ((V)(x_289)), (SEqN(i_285, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_284, "y", ref _ic290[18]), Call(rand_38, V.Undef, ((V)((-v_288))), ((V)(v_288)))), ((V)(Max(84D, ((41D * ToNum(k_286)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_224 = Fn((V _self291, int _argc292, V _a294, V _a295, V _a296, V _a297, V[] _rest293) => {
MC[] _mc300 = _mc;
IC[] _ic299 = _ic;
V l_298 = default;
if (_self291.IsNullish) _self291 = GlobalV;
l_298 = GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D));
if (LtN(GetC(l_298, "i", ref _ic299[19]), LAST_30)) {
PushC(hoops_191, ref _mc300[3], Call(nextHoop_223, V.Undef, l_298));
}
return default;
}, 0, "more", false);
sign_233 = Fn((V _self301, int _argc302, V g_308, V txt_309, V x_310, V y_311, V[] _rest303) => {
IC[] _ic315 = _ic;
double w_314 = 0;
V fill_312 = default;
V ink_313 = default;
if (_self301.IsNullish) _self301 = GlobalV;
fill_312 = (_argc302 > 4 ? _rest303[0] : V.Undef);
ink_313 = (_argc302 > 5 ? _rest303[1] : V.Undef);
w_314 = ((ToNum(GetLen(txt_309)) * 6.2) + 12D);
x_310 = Add(x_310, ((V)(((w_314 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], Call(r2_21, V.Undef, ((V)((ToNum(x_310) - (w_314 / 2D))))), Call(r2_21, V.Undef, ((V)((ToNum(y_311) - 8D)))), Call(r2_21, V.Undef, ((V)(w_314))), ((V)(16D)), ((V)(8D)), fill_312, HI_225, ((V)(1.5))), g_308);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[4], _ln[4], Call(r2_21, V.Undef, x_310), Call(r2_21, V.Undef, Add(y_311, ((V)(4D)))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), ((V)(11D)), ((V)("middle")), ink_313), g_308), "textContent", txt_309, ref _ic315[20]);
return default;
}, 6, "sign", false);
@base_234 = Fn((V _self316, int _argc317, V g_323, V o_324, V b0_325, V gy_326, V[] _rest318) => {
MC[] _mc338 = _mc;
IC[] _ic339 = _ic;
double fz_329 = 0;
V bw_327 = default;
V bh_328 = default;
if (_self316.IsNullish) _self316 = GlobalV;
bw_327 = (_argc317 > 4 ? _rest318[0] : V.Undef);
bh_328 = (_argc317 > 5 ? _rest318[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, b0_325), Call(r2_21, V.Undef, ((V)((ToNum(gy_326) - ToNum(bh_328))))), Call(r2_21, V.Undef, bw_327), Call(r2_21, V.Undef, bh_328), Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_328) / 2D), 5D)))), GB_228, HI_225, Call(OW_232, V.Undef, ((V)(1D)))), g_323);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(b0_325, ((V)(2D)))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_326) - ToNum(bh_328)) + 1.5)))), Call(r2_21, V.Undef, ((V)((ToNum(bw_327) - 4D)))), Call(r2_21, V.Undef, ((V)((ToNum(bh_328) * 0.35)))), ((V)(2D)), GBH_229), g_323);
InvokeC(Arr(Add(b0_325, ((V)(7D))), ((V)((ToNum(Add(b0_325, bw_327)) - 7D)))), "forEach", ref _mc338[4], Fn((V _arrowThis337, int _argc330, V wx_336, V _a333, V _a334, V _a335, V[] _rest331) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, wx_336), Call(r2_21, V.Undef, ((V)((ToNum(gy_326) - 1.5)))), ((V)(3.2)), GW_230, HI_225, ((V)(1D))), g_323);
}, 1, "", true));
fz_329 = Min((ToNum(bh_328) * 0.78), 9D);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, Add(b0_325, ((V)((ToNum(bw_327) / 2D))))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_326) - (ToNum(bh_328) * 0.42)) + (fz_329 * 0.36))))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), Call(r2_21, V.Undef, ((V)(fz_329))), ((V)("middle")), ((V)("#4a2f00"))), g_323), "textContent", ((V)(ToStrS(Add(GetC(o_324, "i", ref _ic339[21]), ((V)(1D)))))), ref _ic339[22]);
return default;
}, 6, "base", false);
pole_235 = Fn((V _self340, int _argc341, V g_347, V x_348, V y_349, V pw_350, V[] _rest342) => {
V ph_351 = default;
V sk_352 = default;
if (_self340.IsNullish) _self340 = GlobalV;
ph_351 = (_argc341 > 4 ? _rest342[0] : V.Undef);
sk_352 = (_argc341 > 5 ? _rest342[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[9], _ln[9], Call(r2_21, V.Undef, ((V)((ToNum(x_348) - (ToNum(pw_350) / 2D))))), Call(r2_21, V.Undef, y_349), Call(r2_21, V.Undef, pw_350), Call(r2_21, V.Undef, ph_351), GP_226, HI_225, Call(OW_232, V.Undef, sk_352)), g_347);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[10], _ln[10], Call(r2_21, V.Undef, ((V)(((ToNum(x_348) - (ToNum(pw_350) / 2D)) + (ToNum(pw_350) * 0.18))))), Call(r2_21, V.Undef, Add(y_349, ((V)(1D)))), Call(r2_21, V.Undef, ((V)((ToNum(pw_350) * 0.22)))), Call(r2_21, V.Undef, ((V)((ToNum(ph_351) - 2D)))), GPH_227, ((V)(0.7))), g_347);
return default;
}, 6, "pole", false);
drawHoop_236 = Fn((V _self353, int _argc354, V o_360, V _a357, V _a358, V _a359, V[] _rest355) => {
MC[] _mc406 = _mc;
IC[] _ic373 = _ic;
V g_361 = default;
V k_362 = default;
double gy_363 = 0;
double sk_364 = 0;
V L_365 = default;
V ow_366 = default;
V ry_367 = default;
V rb_368 = default;
V rf_369 = default;
double wb_370 = 0;
double wf_371 = 0;
V f_372 = default;
if (_self353.IsNullish) _self353 = GlobalV;
g_361 = SetC(o_360, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_173), ref _ic373[23]);
k_362 = GetC(o_360, "k", ref _ic373[24]);
gy_363 = GROUND_24;
sk_364 = System.Math.Sqrt(ToNum(k_362));
L_365 = Fn((V _arrowThis381, int _argc374, V x_380, V _a377, V _a378, V _a379, V[] _rest375) => {
IC[] _ic382 = _ic;
return ((V)((ToNum(x_380) - ToNum(GetC(o_360, "x", ref _ic382[25])))));
}, 1, "", true);
ow_366 = Call(OW_232, V.Undef, ((V)(sk_364)));
if (!(Truthy(GetC(o_360, "front", ref _ic373[26])))) {
V px_383 = default;
double pw_384 = 0;
double armY_385 = 0;
V bx_386 = default;
double bw_387 = 0;
double bh_388 = 0;
double b0_389 = 0;
double ph_390 = 0;
V brace_391 = default;
double aw_392 = 0;
JsStrBuf arms_393 = null;
V x0_394 = default;
V w_395 = default;
V y0_396 = default;
double h_397 = 0;
px_383 = Call(L_365, V.Undef, GetC(o_360, "pole", ref _ic373[27]));
pw_384 = (3D + (1.6 * ToNum(k_362)));
armY_385 = (ToNum(GetC(o_360, "y", ref _ic373[28])) - (19D * ToNum(k_362)));
bx_386 = Call(L_365, V.Undef, Add(GetC(o_360, "face", ref _ic373[29]), GetC(o_360, "T", ref _ic373[30])));
bw_387 = (40D * ToNum(k_362));
bh_388 = (11D * sk_364);
b0_389 = (ToNum(px_383) - (bw_387 * 0.62));
ph_390 = (((gy_363 - armY_385) + (10D * ToNum(k_362))) - (bh_388 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[11], _ln[11], Call(r2_21, V.Undef, ((V)((ToNum(px_383) - (bw_387 * 0.12))))), ((V)((gy_363 + 3D))), Call(r2_21, V.Undef, ((V)((bw_387 * 0.6)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_361);
brace_391 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_383)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_363 - bh_388) - (34D * ToNum(k_362))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_389 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_363 - (bh_388 * 0.6)))))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], brace_391, HI_225, Call(r2_21, V.Undef, ((V)(((pw_384 * 0.55) + (2D * ToNum(ow_366)))))), ((V)("round"))), g_361);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], brace_391, GT_231, Call(r2_21, V.Undef, ((V)((pw_384 * 0.55)))), ((V)("round"))), g_361);
Call(pole_235, V.Undef, g_361, px_383, ((V)((armY_385 - (10D * ToNum(k_362))))), ((V)(pw_384)), ((V)(ph_390)), ((V)(sk_364)));
aw_392 = Max((1.5 / s_151), (2.2 * sk_364));
arms_393 = new JsStrBuf("");
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _mc406[5], Fn((V _arrowThis405, int _argc398, V dy_404, V _a401, V _a402, V _a403, V[] _rest399) => {
arms_393.S("M").V(Call(r2_21, V.Undef, bx_386)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_385 + (ToNum(dy_404) * ToNum(k_362))))))).S("L").V(Call(r2_21, V.Undef, px_383)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_385 + ((ToNum(dy_404) - 3D) * ToNum(k_362)))))));
return default;
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[14], _ln[14], ((V)(arms_393.Str)), HI_225, Call(r2_21, V.Undef, ((V)((aw_392 + (2D * ToNum(ow_366)))))), ((V)("round"))), g_361);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[15], _ln[15], ((V)(arms_393.Str)), GT_231, Call(r2_21, V.Undef, ((V)(aw_392))), ((V)("round"))), g_361);
Call(@base_234, V.Undef, g_361, o_360, ((V)(b0_389)), ((V)(gy_363)), ((V)(bw_387)), ((V)(bh_388)));
if (SEqN(GetC(o_360, "i", ref _ic373[31]), REAL_28)) {
Call(sign_233, V.Undef, g_361, ((V)("Real size!")), px_383, ((V)(((gy_363 - bh_388) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_394 = Call(L_365, V.Undef, GetC(o_360, "face", ref _ic373[32]));
w_395 = GetC(o_360, "T", ref _ic373[33]);
y0_396 = GetC(o_360, "top", ref _ic373[34]);
h_397 = (ToNum(GetC(o_360, "bot", ref _ic373[35])) - ToNum(GetC(o_360, "top", ref _ic373[36])));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[16], _ln[16], Call(r2_21, V.Undef, GetC(o_360, "RR", ref _ic373[37])), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "y", ref _ic373[38])) - (1.5 * ToNum(k_362)))))), Call(r2_21, V.Undef, ((V)(((ToNum(x0_394) - ToNum(GetC(o_360, "RR", ref _ic373[39]))) + (1D / s_151))))), Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_362))))), GT_231, HI_225, ow_366), g_361);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[17], _ln[17], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "RR", ref _ic373[40])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_360, "y", ref _ic373[41]))).S("L").V(Call(r2_21, V.Undef, Add(x0_394, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_360, "y", ref _ic373[42]), ((V)((6D * ToNum(k_362))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_394, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_360, "y", ref _ic373[43]), ((V)((3D * ToNum(k_362))))))).S("Z").End())), GT_231, HI_225, ow_366, ((V)("round"))), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[18], _ln[18], Call(r2_21, V.Undef, x0_394), Call(r2_21, V.Undef, y0_396), Call(r2_21, V.Undef, w_395), Call(r2_21, V.Undef, ((V)(h_397))), Call(r2_21, V.Undef, ((V)(Min((ToNum(w_395) / 2D), 2.5)))), ((V)((Truthy(GetC(o_360, "gold", ref _ic373[44])) ? "url(#dkGold)" : "#fffdf5"))), HI_225, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.4 * sk_364)))))), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, x0_394), Call(r2_21, V.Undef, Add(y0_396, ((V)((h_397 * 0.52))))), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(w_395) * 0.35))))), Call(r2_21, V.Undef, ((V)((h_397 * 0.3)))), GT_231), g_361);
} else {
double pw_407 = 0;
double bw_408 = 0;
double bh_409 = 0;
V py_410 = default;
double ph_411 = 0;
V lw_412 = default;
pw_407 = (3D + (1.6 * ToNum(k_362)));
bw_408 = (34D * ToNum(k_362));
bh_409 = (11D * sk_364);
py_410 = Add(GetC(o_360, "top", ref _ic373[45]), ((V)((20D * ToNum(k_362)))));
ph_411 = ((gy_363 - ToNum(py_410)) - (bh_409 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((gy_363 + 3D))), Call(r2_21, V.Undef, ((V)((bw_408 * 0.75)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_361);
Call(pole_235, V.Undef, g_361, ((V)(0D)), py_410, ((V)(pw_407)), ((V)(ph_411)), ((V)(sk_364)));
Call(@base_234, V.Undef, g_361, o_360, ((V)(((-bw_408) / 2D))), ((V)(gy_363)), ((V)(bw_408)), ((V)(bh_409)));
if (SEqN(GetC(o_360, "i", ref _ic373[46]), FACE_29)) {
Call(sign_233, V.Undef, g_361, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_363 - bh_409) - 18D))), ((V)("#ff8fb8")), ((V)("#4b1a3a")));
}
if (Truthy(GetC(o_360, "gold", ref _ic373[47]))) {
Call(sign_233, V.Undef, g_361, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_363 - bh_409) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_412 = Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (2.2 * sk_364)))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_362))))), Call(r2_21, V.Undef, GetC(o_360, "top", ref _ic373[48])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "bot", ref _ic373[49])) - ToNum(GetC(o_360, "top", ref _ic373[50])))))), ((V)(3D)), ((V)((Truthy(GetC(o_360, "gold", ref _ic373[51])) ? "url(#dkGold)" : "#fffdf5"))), HI_225, Call(r2_21, V.Undef, Add(lw_412, ((V)((2D * ToNum(ow_366))))))), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_362))))), Call(r2_21, V.Undef, GetC(o_360, "top", ref _ic373[52])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "bot", ref _ic373[53])) - ToNum(GetC(o_360, "top", ref _ic373[54])))))), ((V)(3D)), ((V)("none")), GT_231, lw_412), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "y", ref _ic373[55])) - (20D * ToNum(k_362)))))), Call(r2_21, V.Undef, ((V)((26D * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((19D * ToNum(k_362))))), ((V)("none")), GT_231, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.6 * sk_364)))))), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "y", ref _ic373[56])) - (4D * ToNum(k_362)))))), Call(r2_21, V.Undef, ((V)((10D * ToNum(k_362))))), Call(r2_21, V.Undef, ((V)((4D * ToNum(k_362))))), GT_231, HI_225, ow_366), g_361);
if (Truthy(GetC(o_360, "gold", ref _ic373[57]))) {
V y_413 = default;
V tr_414 = default;
y_413 = GetC(o_360, "top", ref _ic373[58]);
tr_414 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_413)).S(")").End()))), g_361);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], ((V)((-9D))), ((V)((-5D))), ((V)(18D)), ((V)(5D)), ((V)(1.5)), ((V)("#ffd84a")), HI_225, ((V)(1.4))), tr_414);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[27], _ln[27], ((V)((-2D))), ((V)((-11D))), ((V)(4D)), ((V)(6D)), ((V)("#ffd84a")), HI_225, ((V)(1D))), tr_414);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z")), ((V)("#ffd84a")), HI_225, ((V)(1.4))), tr_414);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc406[6], Fn((V _arrowThis422, int _argc415, V sd_421, V _a418, V _a419, V _a420, V[] _rest416) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[29], _ln[29], ((V)((ToNum(sd_421) * 12D))), ((V)((-21D))), ((V)(4D)), ((V)("none")), HI_225, ((V)(1.4))), tr_414);
}, 1, "", true));
{
double i_423 = 0;
i_423 = 0D;
while (true) {
if (!((i_423 < 5D))) break;
double a_425 = 0;
double x_426 = 0;
double yy_427 = 0;
a_425 = (i_423 * 1.26);
x_426 = (FdLibm.Cos(a_425) * 48D);
yy_427 = (10D + (FdLibm.Sin(a_425) * 30D));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_426)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_427)))).S(")").End())), ((V)("#fff6a8"))), tr_414);
i_423++;
}
}
}
}
ry_367 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_360, "RR", ref _ic373[59])) * 0.24))));
rb_368 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_360, "RR", ref _ic373[60]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_360, "y", ref _ic373[61]))).S("A").V(Call(r2_21, V.Undef, GetC(o_360, "RR", ref _ic373[62]))).S(" ").V(ry_367).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_360, "RR", ref _ic373[63]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_360, "y", ref _ic373[64]))).End()));
rf_369 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_360, "RR", ref _ic373[65]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_360, "y", ref _ic373[66]))).S("A").V(Call(r2_21, V.Undef, GetC(o_360, "RR", ref _ic373[67]))).S(" ").V(ry_367).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_360, "RR", ref _ic373[68]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_360, "y", ref _ic373[69]))).End()));
wb_370 = Max((2D / s_151), (ToNum(GetC(o_360, "RR", ref _ic373[70])) * 0.16));
wf_371 = Max((2.5 / s_151), (ToNum(GetC(o_360, "RR", ref _ic373[71])) * 0.18));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], rb_368, ((V)("none")), HI_225, Call(r2_21, V.Undef, ((V)((wb_370 + (2D * ToNum(ow_366)))))), ((V)("round"))), g_361);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[32], _ln[32], rb_368, ((V)("none")), ((V)("#c98f14")), Call(r2_21, V.Undef, ((V)(wb_370))), ((V)("round"))), g_361);
f_372 = SetC(o_360, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_179), ref _ic373[72]);
SetC(o_360, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[33], _ln[33], Call(netD_237, V.Undef, o_360), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(GetC(o_360, "RR", ref _ic373[73])) * 0.06))))), ((V)("round"))), f_372), ref _ic373[74]);
SetC(o_360, "netSw", ((V)(0D)), ref _ic373[75]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], rf_369, ((V)("none")), HI_225, Call(r2_21, V.Undef, ((V)((wf_371 + (2D * ToNum(ow_366)))))), ((V)("round"))), f_372);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], rf_369, ((V)("none")), ((V)("#ffcf33")), Call(r2_21, V.Undef, ((V)(wf_371))), ((V)("round"))), f_372);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[36], _ln[36], rf_369, ((V)("none")), ((V)("#fff3b0")), Call(r2_21, V.Undef, ((V)((wf_371 * 0.3)))), ((V)("round")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(((-wf_371) * 0.22))))).S(")").End()))), f_372);
return default;
}, 1, "drawHoop", false);
netD_237 = Fn((V _self428, int _argc429, V o_435, V _a432, V _a433, V _a434, V[] _rest430) => {
IC[] _ic442 = _ic;
V R_436 = default;
V y_437 = default;
V sw_438 = default;
double d_439 = 0;
double bw_440 = 0;
JsStrBuf p_441 = null;
if (_self428.IsNullish) _self428 = GlobalV;
R_436 = GetC(o_435, "RR", ref _ic442[76]);
y_437 = GetC(o_435, "y", ref _ic442[77]);
sw_438 = GetC(o_435, "sway", ref _ic442[78]);
d_439 = ((ToNum(R_436) * 1.15) * (1D + (ToNum(sw_438) * 0.25)));
bw_440 = ((ToNum(R_436) * 0.58) * (1D - (ToNum(sw_438) * 0.15)));
p_441 = JsStrBuf.Local("");
{
double i_443 = 0;
i_443 = 0D;
while (true) {
if (!((i_443 <= 6D))) break;
double u_445 = 0;
u_445 = (i_443 / 6D);
p_441.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_436)) + ((2D * ToNum(R_436)) * u_445)))))).S(" ").V(Call(r2_21, V.Undef, y_437)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_440) + ((2D * bw_440) * u_445)) + ((ToNum(sw_438) * ToNum(R_436)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_437, ((V)(d_439)))));
i_443++;
}
}
{
double j_446 = 0;
j_446 = 1D;
while (true) {
if (!((j_446 <= 2D))) break;
double f_448 = 0;
V w_449 = default;
f_448 = (j_446 / 3D);
w_449 = Call(lerp_19, V.Undef, R_436, ((V)(bw_440)), ((V)(f_448)));
p_441.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_449)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_437, ((V)((d_439 * f_448)))))).S("L").V(Call(r2_21, V.Undef, w_449)).S(" ").V(Call(r2_21, V.Undef, Add(y_437, ((V)((d_439 * f_448))))));
j_446++;
}
}
return ((V)(p_441.Str));
return default;
}, 1, "netD", false);
dropHoop_238 = Fn((V _self450, int _argc451, V o_457, V _a454, V _a455, V _a456, V[] _rest452) => {
MC[] _mc459 = _mc;
IC[] _ic458 = _ic;
if (_self450.IsNullish) _self450 = GlobalV;
InvokeC(GetC(o_457, "gB", ref _ic458[79]), "remove", ref _mc459[7]);
InvokeC(GetC(o_457, "gF", ref _ic458[80]), "remove", ref _mc459[8]);
return default;
}, 1, "dropHoop", false);
pill_239 = Fn((V _self460, int _argc461, V _a463, V _a464, V _a465, V _a466, V[] _rest462) => {
MC[] _mc469 = _mc;
IC[] _ic468 = _ic;
V o_467 = default;
if (_self460.IsNullish) _self460 = GlobalV;
o_467 = Call(target_220, V.Undef);
InvokeC(ctx_146, "timer", ref _mc469[9], ((V)(JsStrBuf.Begin().S((GtN(mult_194, 1D) ? "\u00d72 \u00b7 " : "")).S("Hoop ").V((Truthy(o_467) ? Add(GetC(o_467, "i", ref _ic468[81]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())));
return default;
}, 0, "pill", false);
pillXY_240 = FnTup((V _self470, int _argc471, V _a473, V _a474, V _a475, V _a476, V[] _rest472) => {
MC[] _mc482 = _mc;
IC[] _ic481 = _ic;
if (_self470.IsNullish) _self470 = GlobalV;
try {
V st_477 = default;
V p_478 = default;
V r_479 = default;
V R_480 = default;
st_477 = GetC(fg_148, "parentNode", ref _ic481[82]);
p_478 = InvokeC(st_477, "querySelector", ref _mc482[10], ((V)(".yg-score")));
r_479 = (p_478 is var _t483 && !Truthy(_t483) ? _t483 : InvokeC(p_478, "getBoundingClientRect", ref _mc482[11]));
R_480 = InvokeC(st_477, "getBoundingClientRect", ref _mc482[12]);
if (Truthy(((r_479 is var _t484 && !Truthy(_t484) ? _t484 : (GtN(GetC(r_479, "width", ref _ic481[83]), 0D) ? V.True : V.False)) is var _t485 && !Truthy(_t485) ? _t485 : (GtN(GetC(R_480, "width", ref _ic481[84]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_479, "left", ref _ic481[85]), ((V)((ToNum(GetC(r_479, "width", ref _ic481[86])) / 2D))))) - ToNum(GetC(R_480, "left", ref _ic481[87]))) / ToNum(GetC(R_480, "width", ref _ic481[88]))) * ToNum(W_149)))), ((V)((((ToNum(Add(GetC(r_479, "top", ref _ic481[89]), ((V)((ToNum(GetC(r_479, "height", ref _ic481[90])) / 2D))))) - ToNum(GetC(R_480, "top", ref _ic481[91]))) / ToNum(GetC(R_480, "height", ref _ic481[92]))) * ToNum(H_150)))));
}
} catch (System.Exception _ex486) {
V e_487 = default;
e_487 = Caught(_ex486);

}
return new Tup(((V)((ToNum(W_149) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_242 = Fn((V _self488, int _argc489, V b_495, V hs_496, V h_497, V @base_498, V[] _rest490) => {
MC[] _mc505 = _mc;
IC[] _ic503 = _ic;
double r_500 = 0;
V py_501 = default;
double res_502 = 0;
V lv_499 = default;
if (_self488.IsNullish) _self488 = GlobalV;
lv_499 = (_argc489 > 4 ? _rest490[0] : V.Undef);
r_500 = RB_25;
py_501 = GetC(b_495, "y", ref _ic503[93]);
if (GtN(GetC(b_495, "free", ref _ic503[94]), 0D)) {
OpSetC(b_495, "free", 1, h_497, ref _ic503[95]);
if (LeN(GetC(b_495, "free", ref _ic503[96]), 0D)) {
SetC(b_495, "kx", ((V)((ToNum(GetC(b_495, "vx", ref _ic503[97])) - ToNum(@base_498)))), ref _ic503[98]);
}
} else {
OpSetC(b_495, "kx", 2, ((V)(Pow(0.1, ToNum(h_497)))), ref _ic503[99]);
SetC(b_495, "vx", (Truthy(GetC(b_495, "dead", ref _ic503[102])) ? ((V)((ToNum(GetC(b_495, "vx", ref _ic503[100])) * 0.995))) : Add(@base_498, GetC(b_495, "kx", ref _ic503[101]))), ref _ic503[103]);
}
SetC(b_495, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_495, "vy", ref _ic503[104]), ((V)((GRAV_31 * ToNum(h_497))))))))), ref _ic503[105]);
OpSetC(b_495, "x", 0, ((V)((ToNum(GetC(b_495, "vx", ref _ic503[106])) * ToNum(h_497)))), ref _ic503[107]);
OpSetC(b_495, "y", 0, ((V)((ToNum(GetC(b_495, "vy", ref _ic503[108])) * ToNum(h_497)))), ref _ic503[109]);
OpSetC(b_495, "rot", 0, ((V)(((ToNum(GetC(b_495, "vx", ref _ic503[110])) * ToNum(h_497)) / r_500))), ref _ic503[111]);
if (GtN(GetC(b_495, "y", ref _ic503[112]), (GROUND_24 - r_500))) {
SetC(b_495, "y", ((V)((GROUND_24 - r_500))), ref _ic503[113]);
if (GtN(GetC(b_495, "vy", ref _ic503[114]), 0D)) {
if (Truthy((lv_499 is var _t504 && !Truthy(_t504) ? _t504 : (GtN(GetC(b_495, "vy", ref _ic503[115]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _mc505[13]);
}
SetC(b_495, "vy", ((V)(((-ToNum(GetC(b_495, "vy", ref _ic503[116]))) * 0.5))), ref _ic503[117]);
}
}
if (LtN(GetC(b_495, "y", ref _ic503[118]), r_500)) {
SetC(b_495, "y", ((V)(r_500)), ref _ic503[119]);
SetC(b_495, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_495, "vy", ref _ic503[120]))) * 0.3))), ref _ic503[121]);
}
if ((GeN(GetC(b_495, "lock", ref _ic503[122]), 0D) && GtN(OpSetC(b_495, "lockT", 0, h_497, ref _ic503[123]), 3D))) {
SetC(b_495, "lock", ((V)((-1D))), ref _ic503[124]);
}
res_502 = 0D;
{
foreach (V _k506 in new JsIter(hs_496)) {
V o_507 = default;
o_507 = _k506;
JsStrBuf why_508 = null;
if ((GtN(Add(GetC(b_495, "x", ref _ic503[125]), ((V)(r_500))), ((ToNum(GetC(o_507, "x", ref _ic503[126])) - ToNum(GetC(o_507, "RR", ref _ic503[127]))) - 8D)) && Lt(((V)((ToNum(GetC(b_495, "x", ref _ic503[128])) - r_500))), Add(GetC(o_507, "end", ref _ic503[129]), ((V)(8D)))))) {
double rt_509 = 0;
rt_509 = (ToNum(GetC(o_507, "RR", ref _ic503[130])) * 0.09);
Call(hit_243, V.Undef, b_495, ((V)((ToNum(GetC(o_507, "x", ref _ic503[131])) - ToNum(GetC(o_507, "RR", ref _ic503[132]))))), GetC(o_507, "y", ref _ic503[133]), ((V)((ToNum(GetC(o_507, "x", ref _ic503[134])) - ToNum(GetC(o_507, "RR", ref _ic503[135]))))), GetC(o_507, "y", ref _ic503[136]), ((V)((r_500 + rt_509))), ((V)(0.55)), o_507, @base_498, lv_499, (false ? V.True : V.False));
Call(hit_243, V.Undef, b_495, Add(GetC(o_507, "x", ref _ic503[137]), GetC(o_507, "RR", ref _ic503[138])), GetC(o_507, "y", ref _ic503[139]), Add(GetC(o_507, "x", ref _ic503[140]), GetC(o_507, "RR", ref _ic503[141])), GetC(o_507, "y", ref _ic503[142]), ((V)((r_500 + rt_509))), ((V)(0.55)), o_507, @base_498, lv_499, (false ? V.True : V.False));
if (!(Truthy(GetC(o_507, "front", ref _ic503[143])))) {
Call(hit_243, V.Undef, b_495, GetC(o_507, "face", ref _ic503[144]), GetC(o_507, "top", ref _ic503[145]), Add(GetC(o_507, "face", ref _ic503[146]), GetC(o_507, "T", ref _ic503[147])), GetC(o_507, "bot", ref _ic503[148]), ((V)(r_500)), ((V)(0.5)), o_507, @base_498, lv_499, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_507, "scored", ref _ic503[149]) is var _t510 && Truthy(_t510) ? _t510 : GetC(b_495, "dead", ref _ic503[150])) is var _t511 && Truthy(_t511) ? _t511 : ((V)(res_502))))) {
continue;
}
if ((((Lt(py_501, GetC(o_507, "y", ref _ic503[151])) && Ge(GetC(b_495, "y", ref _ic503[152]), GetC(o_507, "y", ref _ic503[153]))) && GtN(GetC(b_495, "vy", ref _ic503[154]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_495, "x", ref _ic503[155])) - ToNum(GetC(o_507, "x", ref _ic503[156])))))), GetC(o_507, "RR", ref _ic503[157])))) {
SetC(o_507, "scored", (true ? V.True : V.False), ref _ic503[158]);
res_502 = 1D;
if (SEq(GetC(b_495, "lock", ref _ic503[159]), GetC(o_507, "i", ref _ic503[160]))) {
SetC(b_495, "lock", ((V)((-1D))), ref _ic503[161]);
}
if (Truthy(lv_499)) {
Call(scored_245, V.Undef, o_507);
}
continue;
}
why_508 = JsStrBuf.Local("");
if ((SEq(GetC(b_495, "lock", ref _ic503[162]), GetC(o_507, "i", ref _ic503[163])) && Gt(GetC(b_495, "y", ref _ic503[164]), Add(GetC(o_507, "y", ref _ic503[165]), ((V)(r_500)))))) {
why_508.Set((Truthy(GetC(o_507, "rim", ref _ic503[166])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_495, "y", ref _ic503[167])) - r_500))), GetC(o_507, "y", ref _ic503[168])) && GtN(GetC(b_495, "x", ref _ic503[169]), (ToNum(GetC(o_507, "x", ref _ic503[170])) - ToNum(GetC(o_507, "RR", ref _ic503[171])))))) {
why_508.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_495, "x", ref _ic503[172])) - r_500))), Add(GetC(o_507, "end", ref _ic503[173]), ((V)(2D))))) {
why_508.Set((Truthy(GetC(o_507, "front", ref _ic503[176])) ? "Too far!" : (Lt(GetC(b_495, "y", ref _ic503[174]), GetC(o_507, "top", ref _ic503[175])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_508.Str).Length != 0)) {
res_502 = (-1D);
if (Truthy(lv_499)) {
Call(die_249, V.Undef, o_507, ((V)(why_508.Str)));
}
}
}
}
return ((V)(res_502));
return default;
}, 5, "step", false);
hit_243 = Fn((V _self512, int _argc513, V b_519, V x0_520, V y0_521, V x1_522, V[] _rest514) => {
MC[] _mc540 = _mc;
IC[] _ic536 = _ic;
V cx_530 = default;
V cy_531 = default;
double nx_532 = 0;
double ny_533 = 0;
double d_534 = 0;
double vn_535 = 0;
V y1_523 = default;
V m_524 = default;
V e_525 = default;
V o_526 = default;
V @base_527 = default;
V lv_528 = default;
V board_529 = default;
if (_self512.IsNullish) _self512 = GlobalV;
y1_523 = (_argc513 > 4 ? _rest514[0] : V.Undef);
m_524 = (_argc513 > 5 ? _rest514[1] : V.Undef);
e_525 = (_argc513 > 6 ? _rest514[2] : V.Undef);
o_526 = (_argc513 > 7 ? _rest514[3] : V.Undef);
@base_527 = (_argc513 > 8 ? _rest514[4] : V.Undef);
lv_528 = (_argc513 > 9 ? _rest514[5] : V.Undef);
board_529 = (_argc513 > 10 ? _rest514[6] : V.Undef);
cx_530 = Call(cl_18, V.Undef, GetC(b_519, "x", ref _ic536[177]), x0_520, x1_522);
cy_531 = Call(cl_18, V.Undef, GetC(b_519, "y", ref _ic536[178]), y0_521, y1_523);
nx_532 = (ToNum(GetC(b_519, "x", ref _ic536[179])) - ToNum(cx_530));
ny_533 = (ToNum(GetC(b_519, "y", ref _ic536[180])) - ToNum(cy_531));
d_534 = Hypot(nx_532, ny_533);
if (Ge(((V)(d_534)), m_524)) {
return default;
}
if ((d_534 < 0.000001)) {
nx_532 = (-1D);
ny_533 = 0D;
SetC(b_519, "x", ((V)((ToNum(x0_520) - ToNum(m_524)))), ref _ic536[181]);
} else {
nx_532 = (nx_532 / d_534);
ny_533 = (ny_533 / d_534);
OpSetC(b_519, "x", 0, ((V)((nx_532 * (ToNum(m_524) - d_534)))), ref _ic536[182]);
OpSetC(b_519, "y", 0, ((V)((ny_533 * (ToNum(m_524) - d_534)))), ref _ic536[183]);
}
vn_535 = ((ToNum(GetC(b_519, "vx", ref _ic536[184])) * nx_532) + (ToNum(GetC(b_519, "vy", ref _ic536[185])) * ny_533));
if ((vn_535 >= 0D)) {
return default;
}
OpSetC(b_519, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_525)) * vn_535) * nx_532))), ref _ic536[186]);
OpSetC(b_519, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_525)) * vn_535) * ny_533))), ref _ic536[187]);
if (Truthy((board_529 is var _t537 && !Truthy(_t537) ? _t537 : ((nx_532 < (-0.7)) ? V.True : V.False)))) {
SetC(b_519, "free", ((V)(0.55)), ref _ic536[188]);
SetC(b_519, "vx", ((V)(Max(ToNum(GetC(b_519, "vx", ref _ic536[189])), (-75D)))), ref _ic536[190]);
}
if (GtN(GetC(b_519, "free", ref _ic536[191]), 0D)) {
SetC(b_519, "kx", ((V)(0D)), ref _ic536[192]);
} else {
SetC(b_519, "kx", ((V)((ToNum(GetC(b_519, "vx", ref _ic536[193])) - ToNum(@base_527)))), ref _ic536[194]);
}
SetC(o_526, "touched", (true ? V.True : V.False), ref _ic536[195]);
if (Truthy(board_529)) {
SetC(o_526, "board", (true ? V.True : V.False), ref _ic536[196]);
} else {
SetC(o_526, "rim", (true ? V.True : V.False), ref _ic536[197]);
}
if (!(Truthy(GetC(o_526, "scored", ref _ic536[198])))) {
if (!SEq(GetC(b_519, "lock", ref _ic536[199]), GetC(o_526, "i", ref _ic536[200]))) {
SetC(b_519, "lock", GetC(o_526, "i", ref _ic536[201]), ref _ic536[202]);
SetC(b_519, "lockT", ((V)(0D)), ref _ic536[203]);
}
if (Truthy((lv_528 is var _t538 && !Truthy(_t538) ? _t538 : (!(Truthy(GetC(o_526, "broke", ref _ic536[204]))) ? V.True : V.False)))) {
SetC(o_526, "broke", (true ? V.True : V.False), ref _ic536[205]);
Call(breakStreak_244, V.Undef);
}
}
if (Truthy((lv_528 is var _t539 && !Truthy(_t539) ? _t539 : (((-vn_535) > 50D) ? V.True : V.False)))) {
if (Truthy(board_529)) {
InvokeC(SFX_22, "thud", ref _mc540[14]);
} else {
InvokeC(SFX_22, "clang", ref _mc540[15]);
}
}
return default;
}, 11, "hit", false);
breakStreak_244 = Fn((V _self541, int _argc542, V _a544, V _a545, V _a546, V _a547, V[] _rest543) => {
MC[] _mc548 = _mc;
if (_self541.IsNullish) _self541 = GlobalV;
if ((!(Truthy(smooth_193)) && SEqN(mult_194, 1D))) {
return default;
}
if (GtN(mult_194, 1D)) {
InvokeC(SFX_22, "miss", ref _mc548[16]);
InvokeC(ctx_146, "toast", ref _mc548[17], ((V)("Double lost")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffb3c0")));
}
smooth_193 = ((V)(0D));
mult_194 = ((V)(1D));
Call(pill_239, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_245 = Fn((V _self549, int _argc550, V o_556, V _a553, V _a554, V _a555, V[] _rest551) => {
MC[] _mc579 = _mc;
IC[] _ic561 = _ic;
V smoothNow_557 = default;
V sx_558 = default;
double sy_559 = 0;
double got_560 = 0;
if (_self549.IsNullish) _self549 = GlobalV;
SetC(o_556, "sway", ((V)(1D)), ref _ic561[206]);
PostInc(ref made_195, 1D);
smoothNow_557 = (!(Truthy(GetC(o_556, "touched", ref _ic561[207]))) ? V.True : V.False);
sx_558 = Call(X_221, V.Undef, GetC(o_556, "x", ref _ic561[208]));
sy_559 = (ToNum(GetC(o_556, "y", ref _ic561[209])) * s_151);
if (Truthy(smoothNow_557)) {
double m_562 = 0;
PostInc(ref smooth_193, 1D);
m_562 = H563(ToNum(smooth_193));
if (Gt(((V)(m_562)), mult_194)) {
mult_194 = ((V)(m_562));
Call(GV("setTimeout", ref _ic561[210]), V.Undef, Fn((V _arrowThis578, int _argc572, V _a574, V _a575, V _a576, V _a577, V[] _rest573) => {
return Invoke(ctx_146, "toast", ((V)("Double coins!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_146, "toast", ref _mc579[18], ((V)((GtN(mult_194, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_193).S("/3").End()))), sx_558, ((V)((sy_559 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_146, "burst", sx_558, ((V)(sy_559)), ((V)("star")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)(110D)), ((V)(0.6)), ((V)(160D))));
}
got_560 = (COIN_36 * ToNum(mult_194));
coins_192 = Add(coins_192, ((V)(got_560)));
Call(spawnCoins_246, V.Undef, sx_558, ((V)(sy_559)), ((V)(got_560)));
InvokeC(SFX_22, "swish", ref _mc579[19]);
Call(GV("setTimeout", ref _ic561[213]), V.Undef, GetC(SFX_22, "score", ref _ic561[212]), ((V)(80D)));
Call(react_247, V.Undef, ((V)("cheer")), smoothNow_557);
if ((SEqN(GetC(o_556, "k", ref _ic561[214]), 1D) && !(Truthy(real_196)))) {
real_196 = ((V)(1D));
Call(GV("setTimeout", ref _ic561[215]), V.Undef, Fn((V _arrowThis594, int _argc588, V _a590, V _a591, V _a592, V _a593, V[] _rest589) => {
MC[] _mc595 = _mc;
return InvokeC(ctx_146, "toast", ref _mc595[21], ((V)("Real-size hoops now!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_195, bestRun_213)) {
bestRun_213 = made_195;
try {
InvokeC(GV("localStorage", ref _ic561[216]), "setItem", ref _mc579[22], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_195))));
} catch (System.Exception _ex596) {
V e_597 = default;
e_597 = Caught(_ex596);

}
}
if (Truthy(GetC(o_556, "gold", ref _ic561[217]))) {
Call(champion_250, V.Undef, o_556);
}
Call(pill_239, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_246 = Fn((V _self598, int _argc599, V sx_605, V sy_606, V val_607, V _a604, V[] _rest600) => {
MC[] _mc617 = _mc;
V tx_608 = default;
V ty_609 = default;
double n_610 = 0;
V left_611 = default;
if (_self598.IsNullish) _self598 = GlobalV;
{ Tup _t612 = CallT(pillXY_240, V.Undef).Listed();
tx_608 = _t612.Get(0);
ty_609 = _t612.Get(1);
}
n_610 = (GeN(val_607, 4D) ? 3D : 2D);
left_611 = val_607;
{
double i_613 = 0;
i_613 = 0D;
while (true) {
if (!((i_613 < n_610))) break;
V v_615 = default;
V g_616 = default;
v_615 = ((i_613 == (n_610 - 1D)) ? left_611 : ((V)(System.Math.Floor((ToNum(val_607) / n_610)))));
left_611 = ((V)((ToNum(left_611) - ToNum(v_615))));
g_616 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_182);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_616);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_616);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[40], _ln[40], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_616);
PushC(fly_217, ref _mc617[23], Lit(ref _sh[41], _ln[41], g_616, Add(sx_605, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_606, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_608, ty_609, ((V)(((-i_613) * 0.08))), ((V)(0.62)), v_615));
i_613++;
}
}
return default;
}, 3, "spawnCoins", false);
react_247 = Fn((V _self618, int _argc619, V st_625, V big_626, V _a623, V _a624, V[] _rest620) => {
IC[] _ic627 = _ic;
if (_self618.IsNullish) _self618 = GlobalV;
SetC(kid_207, "st", st_625, ref _ic627[218]);
SetC(kid_207, "t", ((V)(0D)), ref _ic627[219]);
SetC(kid_207, "big", (!(!(Truthy(big_626))) ? V.True : V.False), ref _ic627[220]);
return default;
}, 2, "react", false);
finish_248 = Fn((V _self628, int _argc629, V title_635, V sub_636, V delay_637, V _a634, V[] _rest630) => {
MC[] _mc638 = _mc;
if (_self628.IsNullish) _self628 = GlobalV;
settled_216 = (true ? V.True : V.False);
InvokeC(ctx_146, "setScore", ref _mc638[24], coins_192);
InvokeC(ctx_146, "finish", ref _mc638[25], Lit(ref _sh[42], _ln[42], title_635, sub_636, delay_637));
return default;
}, 3, "finish", false);
die_249 = Fn((V _self639, int _argc640, V o_646, V why_647, V _a644, V _a645, V[] _rest641) => {
MC[] _mc649 = _mc;
IC[] _ic648 = _ic;
if (_self639.IsNullish) _self639 = GlobalV;
if (Truthy(dead_198)) {
return default;
}
dead_198 = SetC(b_188, "dead", (true ? V.True : V.False), ref _ic648[221]);
phase_189 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _mc649[26]);
Invoke(ctx_146, "toast", why_647, ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_247, V.Undef, ((V)("sad")));
InvokeC(ctx_146, "hint", ref _mc649[27], ((V)("")));
Call(finish_248, V.Undef, why_647, ((V)(JsStrBuf.Begin().V(made_195).S((SEqN(made_195, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_213).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_250 = Fn((V _self650, int _argc651, V o_657, V _a654, V _a655, V _a656, V[] _rest652) => {
MC[] _mc659 = _mc;
IC[] _ic658 = _ic;
if (_self650.IsNullish) _self650 = GlobalV;
won_199 = (true ? V.True : V.False);
SetC(b_188, "dead", (true ? V.True : V.False), ref _ic658[222]);
phase_189 = ((V)("over"));
crown_212 = (true ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic658[223]), "setItem", ref _mc659[28], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex660) {
V e_661 = default;
e_661 = Caught(_ex660);

}
coins_192 = Add(coins_192, ((V)(999D)));
Call(spawnCoins_246, V.Undef, Call(X_221, V.Undef, GetC(o_657, "x", ref _ic658[224])), ((V)((ToNum(GetC(o_657, "y", ref _ic658[225])) * s_151))), ((V)(999D)));
{
double i_662 = 0;
i_662 = 0D;
while (true) {
if (!((i_662 < 5D))) break;
Call(GV("setTimeout", ref _ic658[226]), V.Undef, Fn((V _arrowThis677, int _argc671, V _a673, V _a674, V _a675, V _a676, V[] _rest672) => {
return Invoke(ctx_146, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_149)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_150)))), ((V)("confetti")), ((V)(30D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(1.4))));
}, 0, "", true), ((V)((300D + (i_662 * 320D)))));
i_662++;
}
}
Call(react_247, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _mc659[29]);
Call(GV("setTimeout", ref _ic658[229]), V.Undef, GetC(SFX_22, "win", ref _ic658[228]), ((V)(700D)));
Call(GV("setTimeout", ref _ic658[230]), V.Undef, Fn((V _arrowThis691, int _argc685, V _a687, V _a688, V _a689, V _a690, V[] _rest686) => {
return Invoke(ctx_146, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_248, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_252 = Fn((V _self692, int _argc693, V dt_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc711 = _mc;
IC[] _ic712 = _ic;
V w_700 = default;
V T1_701 = default;
V T2_702 = default;
V T3_703 = default;
Tup chest_704 = default;
Tup up_705 = default;
if (_self692.IsNullish) _self692 = GlobalV;
if (SEqS(phase_189, "dribble")) {
V top_706 = default;
double bot_707 = 0;
double u_708 = 0;
double d_709 = 0;
top_706 = CallT(rigAt_251, V.Undef, ((V)(0D)), ((V)(60D))).Get(1);
bot_707 = (GROUND_24 - RB_25);
u_708 = ((ToNum(t_201) % 0.5) / 0.5);
d_709 = System.Math.Abs(((2D * u_708) - 1D));
if (Truthy((((LtN(dribU_210, 0.5) && (u_708 >= 0.5)) ? V.True : V.False) is var _t710 && !Truthy(_t710) ? _t710 : live_211))) {
InvokeC(SFX_22, "thud", ref _mc711[30]);
}
dribU_210 = ((V)(u_708));
SetC(b_188, "y", ((V)((bot_707 - (((bot_707 - ToNum(top_706)) * d_709) * (2D - d_709))))), ref _ic712[231]);
SetC(b_188, "x", CallT(rigAt_251, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic712[232]);
OpSetC(b_188, "rot", 0, ((V)((ToNum(dt_699) * 2D))), ref _ic712[233]);
return default;
}
w_700 = wind_208;
{ V _t713 = WIND_37;
{ V _t714 = ListOf(_t713);
{ V _t715 = GetIdx(_t714, 0D);
T1_701 = _t715; }
{ V _t716 = GetIdx(_t714, 1D);
T2_702 = _t716; }
{ V _t717 = GetIdx(_t714, 2D);
T3_703 = _t717; }
} }
chest_704 = CallT(rigAt_251, V.Undef, ((V)(50D)), ((V)(70D)));
up_705 = CallT(rigAt_251, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_700, "t", 0, dt_699, ref _ic712[234]);
if (Lt(GetC(w_700, "t", ref _ic712[235]), T1_701)) {
V p_718 = default;
p_718 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_700, "t", ref _ic712[236])) / ToNum(T1_701)))));
SetC(b_188, "x", Call(lerp_19, V.Undef, GetC(w_700, "x", ref _ic712[237]), chest_704.Get(0), p_718), ref _ic712[238]);
SetC(b_188, "y", Call(lerp_19, V.Undef, GetC(w_700, "y", ref _ic712[239]), chest_704.Get(1), p_718), ref _ic712[240]);
} else {
if (Lt(GetC(w_700, "t", ref _ic712[241]), T2_702)) {
SetC(b_188, "x", chest_704.Get(0), ref _ic712[242]);
SetC(b_188, "y", Add(chest_704.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_700, "t", ref _ic712[243])) - ToNum(T1_701)) / (ToNum(T2_702) - ToNum(T1_701))))))))))), ref _ic712[244]);
} else {
double p_719 = 0;
p_719 = Pow(Min(1D, ((ToNum(GetC(w_700, "t", ref _ic712[245])) - ToNum(T2_702)) / (ToNum(T3_703) - ToNum(T2_702)))), 1.6);
SetC(b_188, "x", Add(chest_704.Get(0), ((V)((14D * p_719)))), ref _ic712[246]);
SetC(b_188, "y", Call(lerp_19, V.Undef, Add(chest_704.Get(1), ((V)(2D))), up_705.Get(1), ((V)(p_719))), ref _ic712[247]);
}
}
OpSetC(b_188, "rot", 0, ((V)((ToNum(dt_699) * 1.5))), ref _ic712[248]);
if (Ge(GetC(w_700, "t", ref _ic712[249]), T3_703)) {
SetC(b_188, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_188, "y", ref _ic712[250])) - 150D))))))), ref _ic712[251]);
SetC(b_188, "kx", ((V)(0D)), ref _ic712[252]);
SetC(b_188, "vx", spd_209, ref _ic712[253]);
phase_189 = ((V)("throw"));
SetC(kid_207, "st", ((V)("throw")), ref _ic712[254]);
SetC(kid_207, "t", ((V)(0D)), ref _ic712[255]);
InvokeC(SFX_22, "whoosh", ref _mc711[31]);
InvokeC(ctx_146, "hint", ref _mc711[32], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_254 = Fn((V _self720, int _argc721, V dt_727, V _a724, V _a725, V _a726, V[] _rest722) => {
IC[] _ic730 = _ic;
V k_728 = default;
V o_729 = default;
if (_self720.IsNullish) _self720 = GlobalV;
k_728 = kid_207;
OpSetC(k_728, "t", 0, dt_727, ref _ic730[256]);
o_729 = Call(target_220, V.Undef);
if ((SEqS(GetC(k_728, "st", ref _ic730[257]), "throw") && GtN(GetC(k_728, "t", ref _ic730[258]), 0.45))) {
SetC(k_728, "st", ((V)("run")), ref _ic730[259]);
SetC(k_728, "t", ((V)(0D)), ref _ic730[260]);
}
if ((SEqS(GetC(k_728, "st", ref _ic730[261]), "cheer") && GtN(GetC(k_728, "t", ref _ic730[262]), 0.75))) {
SetC(k_728, "st", ((V)("run")), ref _ic730[263]);
SetC(k_728, "t", ((V)(0D)), ref _ic730[264]);
}
SetC(k_728, "run", ((V)(0D)), ref _ic730[265]);
if (Truthy((((SEqS(GetC(k_728, "st", ref _ic730[266]), "run") || SEqS(GetC(k_728, "st", ref _ic730[267]), "watch")) ? V.True : V.False) is var _t731 && !Truthy(_t731) ? _t731 : o_729))) {
double dx_732 = 0;
dx_732 = (ToNum(Call(spotX_253, V.Undef, o_729)) - ToNum(GetC(k_728, "x", ref _ic730[268])));
if ((System.Math.Abs(dx_732) > 3D)) {
double v_733 = 0;
if (SEqS(GetC(k_728, "st", ref _ic730[269]), "watch")) {
SetC(k_728, "st", ((V)("run")), ref _ic730[270]);
SetC(k_728, "t", ((V)(0D)), ref _ic730[271]);
}
v_733 = Min(330D, (60D + (System.Math.Abs(dx_732) * 4D)));
OpSetC(k_728, "x", 0, ((V)((Sign(dx_732) * Min(System.Math.Abs(dx_732), (v_733 * ToNum(dt_727)))))), ref _ic730[272]);
SetC(k_728, "dir", ((V)(Sign(dx_732))), ref _ic730[273]);
OpSetC(k_728, "ph", 0, ((V)((ToNum(dt_727) * 15D))), ref _ic730[274]);
SetC(k_728, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_728, "ph", ref _ic730[275])))) * 7D))), ref _ic730[276]);
SetC(k_728, "run", ((V)(Min(1D, (v_733 / 200D)))), ref _ic730[277]);
} else {
SetC(k_728, "st", ((V)("watch")), ref _ic730[278]);
SetC(k_728, "hop", ((V)(Max(0D, (ToNum(GetC(k_728, "hop", ref _ic730[279])) - (ToNum(dt_727) * 60D))))), ref _ic730[280]);
}
}
if (SEqS(GetC(k_728, "st", ref _ic730[281]), "cheer")) {
SetC(k_728, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_728, "t", ref _ic730[282])) / 0.45))))) * (Truthy(GetC(k_728, "big", ref _ic730[283])) ? 22D : 13D)))), ref _ic730[284]);
}
if (SEqS(GetC(k_728, "st", ref _ic730[285]), "champ")) {
SetC(k_728, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_728, "t", ref _ic730[286])) * 6D))) * 12D))), ref _ic730[287]);
}
if ((((SEqS(GetC(k_728, "st", ref _ic730[288]), "sad") || SEqS(GetC(k_728, "st", ref _ic730[289]), "dribble")) || SEqS(GetC(k_728, "st", ref _ic730[290]), "windup")) || SEqS(GetC(k_728, "st", ref _ic730[291]), "throw"))) {
SetC(k_728, "hop", ((V)(Max(0D, (ToNum(GetC(k_728, "hop", ref _ic730[292])) - (ToNum(dt_727) * 60D))))), ref _ic730[293]);
}
return default;
}, 1, "updKid", false);
poseKid_255 = Fn((V _self734, int _argc735, V dt_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc776 = _mc;
IC[] _ic753 = _ic;
V k_742 = default;
V st_743 = default;
V tt_744 = default;
V T1_745 = default;
V T2_746 = default;
V T3_747 = default;
V E_748 = default;
double dx_749 = 0;
double dy_750 = 0;
double el_751 = 0;
V yaw_752 = default;
if (_self734.IsNullish) _self734 = GlobalV;
k_742 = kid_207;
st_743 = GetC(k_742, "st", ref _ic753[294]);
tt_744 = GetC(k_742, "t", ref _ic753[295]);
{ V _t754 = WIND_37;
{ V _t755 = ListOf(_t754);
{ V _t756 = GetIdx(_t755, 0D);
T1_745 = _t756; }
{ V _t757 = GetIdx(_t755, 1D);
T2_746 = _t757; }
{ V _t758 = GetIdx(_t755, 2D);
T3_747 = _t758; }
} }
E_748 = Lit(ref _sh[45], _ln[45], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_749 = (ToNum(GetC(b_188, "x", ref _ic753[296])) - ToNum(GetC(k_742, "x", ref _ic753[297])));
dy_750 = (((GROUND_24 - ToNum(GetC(k_742, "hop", ref _ic753[298]))) - (46D * RU_34)) - ToNum(GetC(b_188, "y", ref _ic753[299])));
el_751 = FdLibm.Atan2(dy_750, Max(24D, System.Math.Abs(dx_749)));
SetC(E_748, "pitch", Call(cl_18, V.Undef, ((V)((el_751 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ref _ic753[300]);
SetC(E_748, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_751 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), ref _ic753[301]);
SetC(E_748, "lx", Call(cl_18, V.Undef, ((V)((dx_749 / 90D))), ((V)((-1D))), ((V)(1D))), ref _ic753[302]);
yaw_752 = Call(cl_18, V.Undef, ((V)((10D + (dx_749 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_743, "dribble")) {
double u_759 = 0;
double d_760 = 0;
u_759 = ((ToNum(t_201) % 0.5) / 0.5);
d_760 = System.Math.Abs(((2D * u_759) - 1D));
SetC(E_748, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_760 * d_760)))), ref _ic753[303]);
SetC(E_748, "armL", ((V)(32D)), ref _ic753[304]);
SetC(E_748, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_201) * System.Math.PI) * 4D))))), ref _ic753[305]);
SetC(E_748, "pitch", ((V)((-0.3))), ref _ic753[306]);
SetC(E_748, "ly", ((V)(0.5)), ref _ic753[307]);
yaw_752 = ((V)(16D));
} else {
if (SEqS(st_743, "windup")) {
V wt_761 = default;
wt_761 = (Truthy(wind_208) ? GetC(wind_208, "t", ref _ic753[308]) : ((V)(0D)));
yaw_752 = ((V)(6D));
if (Lt(wt_761, T1_745)) {
V a_762 = default;
a_762 = Call(SM_20, V.Undef, ((V)((ToNum(wt_761) / ToNum(T1_745)))));
SetC(E_748, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_762), ref _ic753[309]);
SetC(E_748, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_762), ref _ic753[310]);
SetC(E_748, "sq", ((V)((0.08 * ToNum(a_762)))), ref _ic753[311]);
} else {
if (Lt(wt_761, T2_746)) {
SetC(E_748, "armL", SetC(E_748, "armR", ((V)(112D)), ref _ic753[312]), ref _ic753[313]);
SetC(E_748, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_761) - ToNum(T1_745)) / (ToNum(T2_746) - ToNum(T1_745))))))))))), ref _ic753[314]);
SetC(E_748, "pitch", ((V)((-0.2))), ref _ic753[315]);
SetC(E_748, "ly", ((V)(0.4)), ref _ic753[316]);
} else {
double c_763 = 0;
c_763 = Min(1D, ((ToNum(wt_761) - ToNum(T2_746)) / (ToNum(T3_747) - ToNum(T2_746))));
SetC(E_748, "armL", SetC(E_748, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_763))), ref _ic753[317]), ref _ic753[318]);
SetC(E_748, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_763))), ref _ic753[319]);
SetC(E_748, "lean", ((V)((6D * c_763))), ref _ic753[320]);
SetC(E_748, "lift", ((V)((4D * c_763))), ref _ic753[321]);
SetC(E_748, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_763))), ref _ic753[322]);
SetC(E_748, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_763))), ref _ic753[323]);
}
}
} else {
if (SEqS(st_743, "throw")) {
V a_764 = default;
V d_765 = default;
a_764 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_744) / 0.12)))));
d_765 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_744) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
SetC(E_748, "armL", SetC(E_748, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_764), ((V)(40D)), d_765), ref _ic753[324]), ref _ic753[325]);
SetC(E_748, "sq", ((V)((((-0.12) * (1D - (ToNum(a_764) * 0.6))) * (1D - ToNum(d_765))))), ref _ic753[326]);
yaw_752 = ((V)(6D));
} else {
if (SEqS(st_743, "run")) {
yaw_752 = ((V)((72D * ToNum(GetC(k_742, "dir", ref _ic753[327])))));
SetC(E_748, "sq", ((V)((LtN(GetC(k_742, "hop", ref _ic753[328]), 1.5) ? 0.06 : (-0.03)))), ref _ic753[329]);
SetC(E_748, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_742, "ph", ref _ic753[330]))) * 30D)))), ref _ic753[331]);
SetC(E_748, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_742, "ph", ref _ic753[332]))) * 30D)))), ref _ic753[333]);
} else {
if (SEqS(st_743, "watch")) {
V o_766 = default;
V near_767 = default;
o_766 = Call(target_220, V.Undef);
near_767 = (((o_766 is var _t768 && !Truthy(_t768) ? _t768 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_188, "x", ref _ic753[334])) - ToNum(GetC(o_766, "x", ref _ic753[335])))))), Add(GetC(o_766, "RR", ref _ic753[336]), ((V)(40D)))) ? V.True : V.False)) is var _t769 && !Truthy(_t769) ? _t769 : (GtN(GetC(b_188, "y", ref _ic753[337]), (ToNum(GetC(o_766, "y", ref _ic753[338])) - 60D)) ? V.True : V.False)) is var _t770 && !Truthy(_t770) ? _t770 : (Lt(GetC(b_188, "y", ref _ic753[339]), Add(GetC(o_766, "y", ref _ic753[340]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_767 is var _t771 && !Truthy(_t771) ? _t771 : (!(Truthy(dead_198)) ? V.True : V.False)))) {
Object_assign(E_748, Lit(ref _sh[46], _ln[46], ((V)(118D)), ((V)(118D)), ((V)(1D)), ((V)(0.35))));
}
} else {
if ((SEqS(st_743, "cheer") || SEqS(st_743, "champ"))) {
double wv_772 = 0;
wv_772 = (FdLibm.Sin((ToNum(t_201) * 20D)) * 14D);
Object_assign(E_748, Lit(ref _sh[47], _ln[47], ((V)((150D + wv_772))), ((V)((150D - wv_772))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(0D))));
yaw_752 = ((V)(0D));
if (Truthy(((SEqS(st_743, "cheer") ? V.True : V.False) is var _t773 && !Truthy(_t773) ? _t773 : GetC(k_742, "big", ref _ic753[341])))) {
yaw_752 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_744) / 0.5)))))))));
}
if (SEqS(st_743, "champ")) {
double f_774 = 0;
f_774 = ((ToNum(tt_744) % 1.2) / 0.6);
yaw_752 = ((V)(((f_774 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_774))))) : 0D)));
}
} else {
if (SEqS(st_743, "sad")) {
double w_775 = 0;
w_775 = FdLibm.Sin((((ToNum(tt_744) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_748, Lit(ref _sh[48], _ln[48], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)((-18D))), ((V)((-18D))), ((V)(12D)), ((V)(12D)), ((V)((2.4 * w_775))), ((V)((3D * w_775)))));
yaw_752 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_186, "pose", ref _mc776[33], E_748);
if (Truthy(GetC(k_742, "run", ref _ic753[342]))) {
InvokeC(me_186, "walk", ref _mc776[34], ((V)((ToNum(dt_741) * 1000D))), GetC(k_742, "run", ref _ic753[343]), ((V)(0D)));
}
InvokeC(me_186, "yaw", ref _mc776[35], yaw_752);
return default;
}, 1, "poseKid", false);
view_256 = Fn((V _self777, int _argc778, V dt_784, V _a781, V _a782, V _a783, V[] _rest779) => {
MC[] _mc800 = _mc;
IC[] _ic799 = _ic;
V lo_785 = default;
V inside_786 = default;
V slot_787 = default;
V kq_788 = default;
double sq_789 = 0;
V bx_790 = default;
V by_791 = default;
V sc_792 = default;
V hg_793 = default;
JsStrBuf d_794 = null;
V kx_795 = default;
double ky_796 = 0;
if (_self777.IsNullish) _self777 = GlobalV;
{
foreach (V _k797 in new JsIter(rows_157)) {
V w_798 = default;
w_798 = _k797;
InvokeC(YG_16, "set", ref _mc800[36], GetC(w_798, "g", ref _ic799[344]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_190) * s_151) * ToNum(GetC(w_798, "k", ref _ic799[345]))) % ToNum(GetC(w_798, "tw", ref _ic799[346]))))), GetC(w_798, "tw", ref _ic799[347])))) % ToNum(GetC(w_798, "tw", ref _ic799[348]))))))).S(" 0)").End())));
}
}
{
foreach (V _k801 in new JsIter(hoops_191)) {
V o_802 = default;
o_802 = _k801;
V tr_803 = default;
tr_803 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(o_802, "x", ref _ic799[349])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_151)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc800[37], GetC(o_802, "gB", ref _ic799[350]), ((V)("transform")), tr_803);
InvokeC(YG_16, "set", ref _mc800[38], GetC(o_802, "gF", ref _ic799[351]), ((V)("transform")), tr_803);
if (!SEq(GetC(o_802, "sway", ref _ic799[352]), GetC(o_802, "netSw", ref _ic799[353]))) {
SetC(o_802, "netSw", GetC(o_802, "sway", ref _ic799[354]), ref _ic799[355]);
InvokeC(GetC(o_802, "net", ref _ic799[356]), "setAttribute", ref _mc800[39], ((V)("d")), Call(netD_237, V.Undef, o_802));
}
}
}
lo_785 = (((GeN(GetC(b_188, "lock", ref _ic799[357]), 0D) && !(Truthy(dead_198))) ? V.True : V.False) is var _t813 && !Truthy(_t813) ? _t813 : InvokeC(hoops_191, "find", ref _mc800[40], Fn((V _arrowThis811, int _argc804, V o_810, V _a807, V _a808, V _a809, V[] _rest805) => {
IC[] _ic812 = _ic;
return (SEq(GetC(o_810, "i", ref _ic812[358]), GetC(b_188, "lock", ref _ic812[359])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_785)) {
InvokeC(YG_16, "set", ref _mc800[41], glow_174, ((V)("cx")), Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(lo_785, "x", ref _ic799[360]))));
InvokeC(YG_16, "set", ref _mc800[42], glow_174, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_785, "y", ref _ic799[361])) * s_151)))));
InvokeC(YG_16, "set", ref _mc800[43], glow_174, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_785, "RR", ref _ic799[362])) * s_151)))));
InvokeC(YG_16, "set", ref _mc800[44], glow_174, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_785, "RR", ref _ic799[363])) * s_151) * 0.24)))));
InvokeC(YG_16, "set", ref _mc800[45], glow_174, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_785, "RR", ref _ic799[364])) * s_151) * 0.34)))));
InvokeC(YG_16, "set", ref _mc800[46], glow_174, ((V)("stroke")), ((V)((((ToNum(t_201) - ToNum(denyT_205)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _mc800[47], glow_174, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _mc800[48], glow_174, ((V)("opacity")), ((V)(0D)));
}
inside_786 = InvokeC(hoops_191, "some", ref _mc800[49], Fn((V _arrowThis821, int _argc814, V o_820, V _a817, V _a818, V _a819, V[] _rest815) => {
IC[] _ic822 = _ic;
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_188, "x", ref _ic822[365])) - ToNum(GetC(o_820, "x", ref _ic822[366])))))), GetC(o_820, "RR", ref _ic822[367])) && GtN(GetC(b_188, "y", ref _ic822[368]), (ToNum(GetC(o_820, "y", ref _ic822[369])) - RB_25))) && Lt(GetC(b_188, "y", ref _ic822[370]), Add(GetC(o_820, "y", ref _ic822[371]), ((V)((ToNum(GetC(o_820, "RR", ref _ic822[372])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_787 = (Truthy(inside_786) ? slotA_178 : slotB_180);
if (!SEq(ballIn_214, slot_787)) {
ballIn_214 = slot_787;
InvokeC(slot_787, "appendChild", ref _mc800[50], ballB_183);
InvokeC(slot_787, "appendChild", ref _mc800[51], ballS_184);
}
kq_788 = Call(cl_18, V.Undef, ((V)(((ToNum(t_201) - ToNum(flapT_204)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_789 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_788) * System.Math.PI))));
bx_790 = Call(r2_21, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic799[373])));
by_791 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_188, "y", ref _ic799[374])) * s_151))));
sc_792 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((1D / System.Math.Sqrt(sq_789)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(sq_789)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc800[52], ballB_183, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_790).S(" ").V(by_791).S(")").V(sc_792).End())));
InvokeC(YG_16, "set", ref _mc800[53], ballS_184, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_790).S(" ").V(by_791).S(")").V(sc_792).S(" rotate(").N(Round(((ToNum(GetC(b_188, "rot", ref _ic799[375])) * 57.3) % 360D))).S(")").End())));
hg_793 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_188, "y", ref _ic799[376]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _mc800[54], shB_176, ((V)("cx")), bx_790);
InvokeC(YG_16, "set", ref _mc800[55], shB_176, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 2D)))));
InvokeC(YG_16, "set", ref _mc800[56], shB_176, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((RB_25 * s_151) * ToNum(hg_793))))));
InvokeC(YG_16, "set", ref _mc800[57], shB_176, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_793))))));
d_794 = new JsStrBuf("");
if (((SEqS(phase_189, "play") || SEqS(phase_189, "throw")) || SEqS(phase_189, "over"))) {
InvokeC(trail_202, "forEach", ref _mc800[58], Fn((V _arrowThis835, int _argc823, V _a825, V i_829, V _a827, V _a828, V[] _rest824) => {
V r_836 = default;
V x_832 = default;
V y_834 = default;
{ V _t830 = ListOf(_a825);
{ V _t831 = GetIdx(_t830, 0D);
x_832 = _t831; }
{ V _t833 = GetIdx(_t830, 1D);
y_834 = _t833; }
}
r_836 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_829)) / ToNum(GetLen(trail_202)))))));
d_794.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_221, V.Undef, x_832)) - ToNum(r_836)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_834) * s_151))))).S("a").V(r_836).S(" ").V(r_836).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_836)))))).S(" 0a").V(r_836).S(" ").V(r_836).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_836)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _mc800[59], trailP_177, ((V)("d")), (((V)(d_794.Str)) is var _t837 && Truthy(_t837) ? _t837 : ((V)("M0 0"))));
kx_795 = Call(X_221, V.Undef, GetC(kid_207, "x", ref _ic799[377]));
ky_796 = ((GROUND_24 - ToNum(GetC(kid_207, "hop", ref _ic799[378]))) * s_151);
InvokeC(me_186, "set", ref _mc800[60], kx_795, ((V)(ky_796)), ((V)(((100D * RU_34) * s_151))));
Call(poseKid_255, V.Undef, dt_784);
InvokeC(YG_16, "set", ref _mc800[61], shK_175, ((V)("cx")), Call(r2_21, V.Undef, kx_795));
InvokeC(YG_16, "set", ref _mc800[62], shK_175, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 1D)))));
InvokeC(YG_16, "set", ref _mc800[63], shK_175, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_151) * (1D - (ToNum(GetC(kid_207, "hop", ref _ic799[379])) / 60D)))))));
if (Truthy((crown_212 is var _t838 && Truthy(_t838) ? _t838 : (SEqS(GetC(kid_207, "st", ref _ic799[380]), "champ") ? V.True : V.False)))) {
V tw_839 = default;
double sz_840 = 0;
V cx_841 = default;
double cy_842 = 0;
tw_839 = (GetC(me_186, "I", ref _ic799[381]) is var _t843 && !Truthy(_t843) ? _t843 : GetC(GetC(me_186, "I", ref _ic799[382]), "topW", ref _ic799[383]));
sz_840 = ((100D * RU_34) * s_151);
cx_841 = (Truthy(tw_839) ? ((V)(((ToNum(kx_795) - (sz_840 / 2D)) + ((ToNum(GetI(tw_839, 0)) / 100D) * sz_840)))) : kx_795);
cy_842 = (Truthy(tw_839) ? ((ky_796 - (sz_840 * 0.93)) + ((ToNum(GetI(tw_839, 1)) / 100D) * sz_840)) : (ky_796 - (sz_840 * 0.62)));
InvokeC(YG_16, "set", ref _mc800[64], crownG_181, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc800[65], crownG_181, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_841)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_842 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_151 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _mc800[66], crownG_181, ((V)("visibility")), ((V)("hidden")));
}
{
double i_844 = 0;
i_844 = (ToNum(GetLen(fly_217)) - 1D);
while (true) {
if (!((i_844 >= 0D))) break;
V p_846 = default;
V q_847 = default;
V x_848 = default;
double y_849 = 0;
double k_850 = 0;
double w_851 = 0;
p_846 = GetIdx(fly_217, i_844);
OpSetC(p_846, "t", 0, dt_784, ref _ic799[384]);
if (LtN(GetC(p_846, "t", ref _ic799[385]), 0D)) {
InvokeC(GetC(p_846, "g", ref _ic799[386]), "setAttribute", ref _mc800[67], ((V)("visibility")), ((V)("hidden")));
goto _cont845;
}
if (Ge(GetC(p_846, "t", ref _ic799[387]), GetC(p_846, "d", ref _ic799[388]))) {
InvokeC(GetC(p_846, "g", ref _ic799[389]), "remove", ref _mc800[68]);
InvokeC(fly_217, "splice", ref _mc800[69], ((V)(i_844)), ((V)(1D)));
if (!(Truthy(settled_216))) {
InvokeC(ctx_146, "add", ref _mc800[70], GetC(p_846, "v", ref _ic799[390]));
}
InvokeC(SFX_22, "pop", ref _mc800[71]);
goto _cont845;
}
q_847 = InvokeC(GetC(YG_16, "ease", ref _ic799[393]), "io", ref _mc800[72], ((V)((ToNum(GetC(p_846, "t", ref _ic799[391])) / ToNum(GetC(p_846, "d", ref _ic799[392]))))));
x_848 = Call(lerp_19, V.Undef, GetC(p_846, "sx", ref _ic799[394]), GetC(p_846, "tx", ref _ic799[395]), q_847);
y_849 = (ToNum(Call(lerp_19, V.Undef, GetC(p_846, "sy", ref _ic799[396]), GetC(p_846, "ty", ref _ic799[397]), q_847)) - (FdLibm.Sin((System.Math.PI * ToNum(q_847))) * 70D));
k_850 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_847)))));
w_851 = FdLibm.Cos((ToNum(GetC(p_846, "t", ref _ic799[398])) * 14D));
InvokeC(GetC(p_846, "g", ref _ic799[399]), "setAttribute", ref _mc800[73], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_846, "g", ref _ic799[400]), "setAttribute", ref _mc800[74], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_848)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_849)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_850 * Max(0.15, System.Math.Abs(w_851))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_850)))).S(")").End())));
_cont845: ;
i_844--;
}
}
return default;
}, 1, "view", false);
reset_257 = Fn((V _self852, int _argc853, V _a855, V _a856, V _a857, V _a858, V[] _rest854) => {
MC[] _mc859 = _mc;
if (_self852.IsNullish) _self852 = GlobalV;
if (Truthy(hoops_191)) {
InvokeC(hoops_191, "forEach", ref _mc859[75], dropHoop_238);
}
InvokeC(fly_217, "forEach", ref _mc859[77], Fn((V _arrowThis867, int _argc860, V p_866, V _a863, V _a864, V _a865, V[] _rest861) => {
MC[] _mc869 = _mc;
IC[] _ic868 = _ic;
return InvokeC(GetC(p_866, "g", ref _ic868[401]), "remove", ref _mc869[76]);
}, 1, "", true));
fly_217 = Arr();
b_188 = Lit(ref _sh[49], _ln[49], ((V)((KX_33 + 36D))), ((V)((GROUND_24 - 32D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), (false ? V.True : V.False));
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
kid_207 = Lit(ref _sh[50], _ln[50], ((V)(KX_33)), ((V)(0D)), ((V)("dribble")), ((V)(0D)), ((V)(0D)), (false ? V.True : V.False), ((V)(1D)), ((V)(0D)));
PushC(hoops_191, ref _mc859[78], Call(nextHoop_223, V.Undef, V.Null));
{
double i_870 = 0;
i_870 = 0D;
while (true) {
if (!((i_870 < 3D))) break;
Call(more_224, V.Undef);
i_870++;
}
}
spd_209 = Call(speedFor_241, V.Undef, GetI(hoops_191, 0));
cam_190 = ((V)(((KX_33 + 14D) - (LW_152 * LEAD_153))));
ballIn_214 = V.Null;
Call(view_256, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_258 = Fn((V _self872, int _argc873, V _a875, V _a876, V _a877, V _a878, V[] _rest874) => {
MC[] _mc882 = _mc;
IC[] _ic879 = _ic;
if (_self872.IsNullish) _self872 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_146, "playing", ref _ic879[402]))) ? V.True : V.False) is var _t880 && Truthy(_t880) ? _t880 : dead_198) is var _t881 && Truthy(_t881) ? _t881 : won_199))) {
return default;
}
if (SEqS(phase_189, "dribble")) {
phase_189 = ((V)("windup"));
SetC(kid_207, "st", ((V)("windup")), ref _ic879[403]);
SetC(kid_207, "t", ((V)(0D)), ref _ic879[404]);
wind_208 = Lit(ref _sh[51], _ln[51], GetC(b_188, "x", ref _ic879[405]), GetC(b_188, "y", ref _ic879[406]), ((V)(0D)));
return default;
}
if (!SEqS(phase_189, "play")) {
return default;
}
if (GeN(GetC(b_188, "lock", ref _ic879[407]), 0D)) {
denyT_205 = t_201;
if (!SEq(told_206, GetC(b_188, "lock", ref _ic879[408]))) {
told_206 = GetC(b_188, "lock", ref _ic879[409]);
InvokeC(ctx_146, "toast", ref _mc882[79], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic879[410])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_188, "y", ref _ic879[411])) - 40D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_200))) {
InvokeC(ctx_146, "hint", ref _mc882[80], ((V)("")));
}
tapped_200 = (true ? V.True : V.False);
SetC(b_188, "vy", ((V)((-KICK_32))), ref _ic879[412]);
flapT_204 = t_201;
InvokeC(SFX_22, "tap", ref _mc882[81]);
return default;
}, 0, "down", false);
{ V _t883 = ctx_146;
if (_t883.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t883));
{ V _t884 = Get(_t883, "bg");
bg_147 = _t884; }
{ V _t885 = Get(_t883, "fg");
fg_148 = _t885; }
{ V _t886 = Get(_t883, "W");
W_149 = _t886; }
{ V _t887 = Get(_t883, "H");
H_150 = _t887; } }
s_151 = (ToNum(H_150) / 300D);
LW_152 = (ToNum(W_149) / s_151);
LEAD_153 = 0.24;
HZ_154 = 236D;
CY_155 = 312D;
df_156 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_147);
SetC(df_156, "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>").S("<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>").S("<linearGradient id=\"dkSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"dkSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"dkPane\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>").S("<linearGradient id=\"dkGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").End())), ref _ic888[413]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[52], _ln[52], ((V)((-20D))), ((V)((-20D))), Add(W_149, ((V)(40D))), ((V)((HZ_154 + 40D))), ((V)("url(#dkSky)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[53], _ln[53], ((V)(470D)), ((V)(64D)), ((V)(130D)), ((V)("url(#dkSun)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[54], _ln[54], ((V)(470D)), ((V)(64D)), ((V)(24D)), ((V)("#fbefbd"))), bg_147);
rows_157 = Arr();
row_158 = Fn((V _arrowThis898, int _argc889, V k_895, V tw_896, V draw_897, V _a894, V[] _rest890) => {
MC[] _mc900 = _mc;
V g_899 = default;
g_899 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
Call(draw_897, V.Undef, g_899, ((V)(0D)));
Call(draw_897, V.Undef, g_899, tw_896);
PushC(rows_157, ref _mc900[82], Lit(ref _sh[55], _ln[55], g_899, k_895, tw_896));
return g_899;
return default;
}, 3, "", true);
C_159 = Fn((V _arrowThis910, int _argc901, V x_907, V y_908, V r_909, V _a906, V[] _rest902) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_907) - ToNum(r_909)))))).S(" ").V(Call(r2_21, V.Undef, y_908)).S("a").V(Call(r2_21, V.Undef, r_909)).S(" ").V(Call(r2_21, V.Undef, r_909)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_909)))))).S(" 0a").V(Call(r2_21, V.Undef, r_909)).S(" ").V(Call(r2_21, V.Undef, r_909)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_909)))))).S(" 0").End()));
}, 3, "", true);
P_160 = Fn((V _arrowThis921, int _argc911, V g_917, V d_918, V fill_919, V more_920, V[] _rest912) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[56], _ln[56], d_918, fill_919), (more_920 is var _t922 && Truthy(_t922) ? _t922 : NewObj(0).V)), g_917);
}, 4, "", true);
cloud_161 = Fn((V _arrowThis933, int _argc923, V g_929, V x_930, V y_931, V k_932, V[] _rest924) => {
V p_934 = default;
p_934 = Fn((V _arrowThis944, int _argc935, V a_941, V b_942, V r_943, V _a940, V[] _rest936) => {
return Call(C_159, V.Undef, Add(x_930, ((V)((ToNum(a_941) * ToNum(k_932))))), Add(y_931, ((V)((ToNum(b_942) * ToNum(k_932))))), ((V)((ToNum(r_943) * ToNum(k_932)))));
}, 3, "", true);
Call(P_160, V.Undef, g_929, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_930) - (50D * ToNum(k_932))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_931, ((V)((12D * ToNum(k_932))))))).S("a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_932)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_932)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((100D * ToNum(k_932)))))).S(" 0a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_932)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_932)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-100D) * ToNum(k_932)))))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_160, V.Undef, g_929, Add(Add(Add(Add(Call(p_934, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_934, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_934, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_934, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_934, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_160, V.Undef, g_929, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_930) - (42D * ToNum(k_932))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_931, ((V)((4D * ToNum(k_932))))))).S("H").V(Call(r2_21, V.Undef, Add(x_930, ((V)((42D * ToNum(k_932))))))).S("V").V(Call(r2_21, V.Undef, Add(y_931, ((V)((14D * ToNum(k_932))))))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(x_930) - (42D * ToNum(k_932))))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true);
Call(row_158, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis953, int _argc945, V g_951, V x0_952, V _a949, V _a950, V[] _rest946) => {
MC[] _mc968 = _mc;
return InvokeC(Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))), "forEach", ref _mc968[83], Fn((V _arrowThis967, int _argc954, V _a956, V _a957, V _a958, V _a959, V[] _rest955) => {
V x_962 = default;
V y_964 = default;
V k_966 = default;
{ V _t960 = ListOf(_a956);
{ V _t961 = GetIdx(_t960, 0D);
x_962 = _t961; }
{ V _t963 = GetIdx(_t960, 1D);
y_964 = _t963; }
{ V _t965 = GetIdx(_t960, 2D);
k_966 = _t965; }
}
return Call(cloud_161, V.Undef, g_951, Add(x0_952, x_962), y_964, k_966);
}, 1, "", true));
}, 2, "", true));
BL_162 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
tree_163 = Fn((V _arrowThis982, int _argc969, V g_975, V x_976, V y_977, V k_978, V[] _rest970) => {
MC[] _mc1032 = _mc;
V sd_983 = default;
V rnd_984 = default;
V q_985 = default;
V cs_986 = default;
V ink_987 = default;
V trunk_988 = default;
V dk_989 = default;
V mid_990 = default;
V lt_991 = default;
double lw_992 = 0;
V ax_993 = default;
V ay_994 = default;
V bx_995 = default;
V by_996 = default;
V cx_997 = default;
V cy_998 = default;
V ex_999 = default;
V ey_1000 = default;
JsStrBuf lf_1001 = null;
V pal_979 = default;
V seed_980 = default;
V dots_981 = default;
pal_979 = (_argc969 > 4 ? _rest970[0] : V.Undef);
seed_980 = (_argc969 > 5 ? _rest970[1] : V.Undef);
dots_981 = (_argc969 > 6 ? _rest970[2] : V.Undef);
sd_983 = seed_980;
rnd_984 = Fn((V _arrowThis1008, int _argc1002, V _a1004, V _a1005, V _a1006, V _a1007, V[] _rest1003) => {
return ((V)((ToNum((sd_983 = ((V)((((ToNum(sd_983) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
q_985 = FnTup((V _arrowThis1017, int _argc1009, V a_1015, V b_1016, V _a1013, V _a1014, V[] _rest1010) => {
return new Tup(Add(x_976, ((V)((ToNum(a_1015) * ToNum(k_978))))), Add(y_977, ((V)((ToNum(b_1016) * ToNum(k_978))))));
}, 2, "", true);
cs_986 = InvokeC(BL_162, "map", ref _mc1032[84], FnTup((V _arrowThis1031, int _argc1018, V _a1020, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
V a_1026 = default;
V b_1028 = default;
V r_1030 = default;
{ V _t1024 = ListOf(_a1020);
{ V _t1025 = GetIdx(_t1024, 0D);
a_1026 = _t1025; }
{ V _t1027 = GetIdx(_t1024, 1D);
b_1028 = _t1027; }
{ V _t1029 = GetIdx(_t1024, 2D);
r_1030 = _t1029; }
}
return new Tup(Add(a_1026, ((V)(((ToNum(Call(rnd_984, V.Undef)) - 0.5) * 6D)))), Add(b_1028, ((V)(((ToNum(Call(rnd_984, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1030) * (0.9 + (ToNum(Call(rnd_984, V.Undef)) * 0.2))))));
}, 1, "", true));
{ V _t1033 = pal_979;
{ V _t1034 = ListOf(_t1033);
{ V _t1035 = GetIdx(_t1034, 0D);
ink_987 = _t1035; }
{ V _t1036 = GetIdx(_t1034, 1D);
trunk_988 = _t1036; }
{ V _t1037 = GetIdx(_t1034, 2D);
dk_989 = _t1037; }
{ V _t1038 = GetIdx(_t1034, 3D);
mid_990 = _t1038; }
{ V _t1039 = GetIdx(_t1034, 4D);
lt_991 = _t1039; }
} }
lw_992 = ((2.2 * ToNum(k_978)) + 0.6);
{ Tup _t1040 = CallT(q_985, V.Undef, ((V)((-6D))), ((V)(0D))).Listed();
ax_993 = _t1040.Get(0);
ay_994 = _t1040.Get(1);
}
{ Tup _t1041 = CallT(q_985, V.Undef, ((V)((-4D))), ((V)((-66D)))).Listed();
bx_995 = _t1041.Get(0);
by_996 = _t1041.Get(1);
}
{ Tup _t1042 = CallT(q_985, V.Undef, ((V)(4D)), ((V)((-66D)))).Listed();
cx_997 = _t1042.Get(0);
cy_998 = _t1042.Get(1);
}
{ Tup _t1043 = CallT(q_985, V.Undef, ((V)(6D)), ((V)(0D))).Listed();
ex_999 = _t1043.Get(0);
ey_1000 = _t1043.Get(1);
}
Call(P_160, V.Undef, g_975, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(ax_993) - (3D * ToNum(k_978))))))).S(" ").V(Call(r2_21, V.Undef, ay_994)).S("Q").V(Call(r2_21, V.Undef, ax_993)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ay_994) - (6D * ToNum(k_978))))))).S(" ").V(Call(r2_21, V.Undef, bx_995)).S(" ").V(Call(r2_21, V.Undef, by_996)).S("L").V(Call(r2_21, V.Undef, cx_997)).S(" ").V(Call(r2_21, V.Undef, cy_998)).S("Q").V(Call(r2_21, V.Undef, ex_999)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ey_1000) - (6D * ToNum(k_978))))))).S(" ").V(Call(r2_21, V.Undef, Add(ex_999, ((V)((3D * ToNum(k_978))))))).S(" ").V(Call(r2_21, V.Undef, ey_1000)).S("Z").End())), trunk_988, (Truthy(ink_987) ? Lit(ref _sh[57], _ln[57], ink_987, Call(r2_21, V.Undef, ((V)(lw_992))), ((V)("round"))) : V.Null));
if (Truthy(ink_987)) {
Call(P_160, V.Undef, g_975, InvokeC(InvokeC(cs_986, "map", ref _mc1032[85], Fn((V _arrowThis1057, int _argc1044, V _a1046, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
V a_1052 = default;
V b_1054 = default;
V r_1056 = default;
{ V _t1050 = ListOf(_a1046);
{ V _t1051 = GetIdx(_t1050, 0D);
a_1052 = _t1051; }
{ V _t1053 = GetIdx(_t1050, 1D);
b_1054 = _t1053; }
{ V _t1055 = GetIdx(_t1050, 2D);
r_1056 = _t1055; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_985, V.Undef, a_1052, b_1054)).Add(((V)(((ToNum(Add(r_1056, ((V)(2.4)))) * ToNum(k_978)) + 0.6)))).V);
}, 1, "", true)), "join", ref _mc1032[86], ((V)(""))), ink_987);
}
Call(P_160, V.Undef, g_975, InvokeC(InvokeC(cs_986, "map", ref _mc1032[87], Fn((V _arrowThis1071, int _argc1058, V _a1060, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
V a_1066 = default;
V b_1068 = default;
V r_1070 = default;
{ V _t1064 = ListOf(_a1060);
{ V _t1065 = GetIdx(_t1064, 0D);
a_1066 = _t1065; }
{ V _t1067 = GetIdx(_t1064, 1D);
b_1068 = _t1067; }
{ V _t1069 = GetIdx(_t1064, 2D);
r_1070 = _t1069; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_985, V.Undef, a_1066, b_1068)).Add(((V)((ToNum(r_1070) * ToNum(k_978))))).V);
}, 1, "", true)), "join", ref _mc1032[88], ((V)(""))), dk_989);
Call(P_160, V.Undef, g_975, InvokeC(InvokeC(cs_986, "map", ref _mc1032[89], Fn((V _arrowThis1085, int _argc1072, V _a1074, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
V a_1080 = default;
V b_1082 = default;
V r_1084 = default;
{ V _t1078 = ListOf(_a1074);
{ V _t1079 = GetIdx(_t1078, 0D);
a_1080 = _t1079; }
{ V _t1081 = GetIdx(_t1078, 1D);
b_1082 = _t1081; }
{ V _t1083 = GetIdx(_t1078, 2D);
r_1084 = _t1083; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_985, V.Undef, ((V)((ToNum(a_1080) - (ToNum(r_1084) * 0.14)))), ((V)((ToNum(b_1082) - (ToNum(r_1084) * 0.16)))))).Add(((V)(((ToNum(r_1084) * ToNum(k_978)) * 0.78)))).V);
}, 1, "", true)), "join", ref _mc1032[90], ((V)(""))), mid_990);
Call(P_160, V.Undef, g_975, InvokeC(InvokeC(InvokeC(cs_986, "filter", ref _mc1032[91], Fn((V _arrowThis1108, int _argc1100, V c_1106, V i_1107, V _a1104, V _a1105, V[] _rest1101) => {
return (((ToNum(i_1107) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc1032[92], Fn((V _arrowThis1099, int _argc1086, V _a1088, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
V a_1094 = default;
V b_1096 = default;
V r_1098 = default;
{ V _t1092 = ListOf(_a1088);
{ V _t1093 = GetIdx(_t1092, 0D);
a_1094 = _t1093; }
{ V _t1095 = GetIdx(_t1092, 1D);
b_1096 = _t1095; }
{ V _t1097 = GetIdx(_t1092, 2D);
r_1098 = _t1097; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_985, V.Undef, ((V)((ToNum(a_1094) - (ToNum(r_1098) * 0.3)))), ((V)((ToNum(b_1096) - (ToNum(r_1098) * 0.34)))))).Add(((V)(((ToNum(r_1098) * ToNum(k_978)) * 0.36)))).V);
}, 1, "", true)), "join", ref _mc1032[93], ((V)(""))), lt_991);
if (!(Truthy(ink_987))) {
return default;
}
lf_1001 = JsStrBuf.Local("");
{
double i_1109 = 0;
i_1109 = 0D;
while (true) {
if (!((i_1109 < 7D))) break;
V a_1111 = default;
V b_1112 = default;
V r_1113 = default;
V lx_1114 = default;
V ly_1115 = default;
double w_1116 = 0;
double h_1117 = 0;
{ V _t1118 = GetIdx(cs_986, (i_1109 % 6D));
{ V _t1119 = ListOf(_t1118);
{ V _t1120 = GetIdx(_t1119, 0D);
a_1111 = _t1120; }
{ V _t1121 = GetIdx(_t1119, 1D);
b_1112 = _t1121; }
{ V _t1122 = GetIdx(_t1119, 2D);
r_1113 = _t1122; }
} }
{ Tup _t1123 = CallT(q_985, V.Undef, Add(a_1111, ((V)(((ToNum(Call(rnd_984, V.Undef)) - 0.5) * ToNum(r_1113))))), Add(b_1112, ((V)((((ToNum(Call(rnd_984, V.Undef)) - 0.3) * ToNum(r_1113)) * 0.8))))).Listed();
lx_1114 = _t1123.Get(0);
ly_1115 = _t1123.Get(1);
}
w_1116 = (2.4 * ToNum(k_978));
h_1117 = (1.2 * ToNum(k_978));
lf_1001.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1114) - w_1116))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1115, ((V)(h_1117))))).S("Q").V(Call(r2_21, V.Undef, lx_1114)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1115) - (2D * h_1117)))))).S(" ").V(Call(r2_21, V.Undef, Add(lx_1114, ((V)(w_1116))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1115) - h_1117))))).S("Q").V(Call(r2_21, V.Undef, lx_1114)).S(" ").V(Call(r2_21, V.Undef, Add(ly_1115, ((V)((2D * h_1117)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1114) - w_1116))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1115, ((V)(h_1117))))).S("Z");
i_1109++;
}
}
Call(P_160, V.Undef, g_975, ((V)(lf_1001.Str)), dk_989);
if (Truthy(dots_981)) {
JsStrBuf d_1124 = null;
double n_1125 = 0;
d_1124 = JsStrBuf.Local("");
n_1125 = (SEqS(dots_981, "apple") ? 6D : 9D);
{
double i_1126 = 0;
i_1126 = 0D;
while (true) {
if (!((i_1126 < n_1125))) break;
V a_1128 = default;
V b_1129 = default;
V r_1130 = default;
V px_1131 = default;
V py_1132 = default;
{ V _t1133 = GetIdx(cs_986, (i_1126 % 6D));
{ V _t1134 = ListOf(_t1133);
{ V _t1135 = GetIdx(_t1134, 0D);
a_1128 = _t1135; }
{ V _t1136 = GetIdx(_t1134, 1D);
b_1129 = _t1136; }
{ V _t1137 = GetIdx(_t1134, 2D);
r_1130 = _t1137; }
} }
{ Tup _t1138 = CallT(q_985, V.Undef, Add(a_1128, ((V)((((ToNum(Call(rnd_984, V.Undef)) - 0.5) * ToNum(r_1130)) * 1.3)))), Add(b_1129, ((V)((((ToNum(Call(rnd_984, V.Undef)) - 0.5) * ToNum(r_1130)) * 1.2))))).Listed();
px_1131 = _t1138.Get(0);
py_1132 = _t1138.Get(1);
}
d_1124.V(Call(C_159, V.Undef, px_1131, py_1132, ((V)((((SEqS(dots_981, "apple") ? 2.7 : 1.5) * ToNum(k_978)) + 0.3)))));
i_1126++;
}
}
Call(P_160, V.Undef, g_975, ((V)(d_1124.Str)), ((V)((SEqS(dots_981, "apple") ? "#e8392f" : (SEqS(dots_981, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_981, "apple") ? Lit(ref _sh[58], _ln[58], ((V)("#8f1f18")), Call(r2_21, V.Undef, ((V)(((0.8 * ToNum(k_978)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true);
LIVE_164 = Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c")));
MIDP_165 = Arr(((V)("#6a5a40")), ((V)("#8f7256")), ((V)("#63ad55")), ((V)("#8fcc73")), ((V)("#bfe6a2")));
PALE_166 = Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc")));
DOTS_167 = Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink")));
Call(row_158, V.Undef, ((V)(0.22)), ((V)(700D)), Fn((V _arrowThis1147, int _argc1139, V g_1145, V x0_1146, V _a1143, V _a1144, V[] _rest1140) => {
Call(P_160, V.Undef, g_1145, ((V)(JsStrBuf.Begin().S("M").V(x0_1146).S(" ").N(HZ_154).S("V").N((HZ_154 - 16D)).S("Q").V(Add(x0_1146, ((V)(175D)))).S(" ").N((HZ_154 - 28D)).S(" ").V(Add(x0_1146, ((V)(350D)))).S(" ").N((HZ_154 - 17D)).S("T").V(Add(x0_1146, ((V)(700D)))).S(" ").N((HZ_154 - 16D)).S("V").N(HZ_154).S("Z").End())), ((V)("#cfe7bf")));
{
double i_1148 = 0;
i_1148 = 0D;
while (true) {
if (!((i_1148 < 14D))) break;
Call(tree_163, V.Undef, g_1145, Add(Add(x0_1146, ((V)(18D))), ((V)((i_1148 * 50D)))), ((V)((HZ_154 - 14D))), ((V)((0.44 + (((i_1148 * 37D) % 10D) / 70D)))), PALE_166, ((V)((11D + (i_1148 * 7D)))));
i_1148++;
}
}
return default;
}, 2, "", true));
Call(row_158, V.Undef, ((V)(0.32)), ((V)(744D)), Fn((V _arrowThis1158, int _argc1150, V g_1156, V x0_1157, V _a1154, V _a1155, V[] _rest1151) => {
{
double i_1159 = 0;
i_1159 = 0D;
while (true) {
if (!((i_1159 < 12D))) break;
Call(tree_163, V.Undef, g_1156, Add(Add(x0_1157, ((V)(30D))), ((V)((i_1159 * 62D)))), ((V)((HZ_154 - 6D))), ((V)((0.68 + (((i_1159 * 53D) % 10D) / 60D)))), MIDP_165, ((V)((3D + (i_1159 * 17D)))), ((V)((NumTruthy((i_1159 % 3D)) ? "white" : "pink"))));
i_1159++;
}
}
return default;
}, 2, "", true));
INK_168 = ((V)("#4b3b22"));
house_169 = Fn((V _arrowThis1174, int _argc1161, V g_1167, V x_1168, V k_1169, V wall_1170, V[] _rest1162) => {
MC[] _mc1202 = _mc;
double w_1175 = 0;
double h_1176 = 0;
double rh_1177 = 0;
double y_1178 = 0;
double L_1179 = 0;
double T_1180 = 0;
V ol_1181 = default;
JsStrBuf d_1182 = null;
double ox_1183 = 0;
V board_1171 = default;
V roof_1172 = default;
V roofHi_1173 = default;
board_1171 = (_argc1161 > 4 ? _rest1162[0] : V.Undef);
roof_1172 = (_argc1161 > 5 ? _rest1162[1] : V.Undef);
roofHi_1173 = (_argc1161 > 6 ? _rest1162[2] : V.Undef);
w_1175 = (150D * ToNum(k_1169));
h_1176 = (62D * ToNum(k_1169));
rh_1177 = (44D * ToNum(k_1169));
y_1178 = (HZ_154 - 30D);
L_1179 = (ToNum(x_1168) - (w_1175 / 2D));
T_1180 = (y_1178 - h_1176);
ol_1181 = Lit(ref _sh[59], _ln[59], INK_168, ((V)(2D)), ((V)("round")));
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(L_1179)))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1180)))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1179 + w_1175))))).S("V").N((y_1178 + 30D)).S("H").V(Call(r2_21, V.Undef, ((V)(L_1179)))).S("Z").End())), wall_1170, ol_1181);
d_1182 = JsStrBuf.Local("");
{
double yy_1184 = 0;
yy_1184 = (T_1180 + (7D * ToNum(k_1169)));
while (true) {
if (!((yy_1184 < (y_1178 + 30D)))) break;
d_1182.S("M").V(Call(r2_21, V.Undef, ((V)((L_1179 + 1D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1184)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1179 + w_1175) - 1D)))));
yy_1184 = (yy_1184 + (7D * ToNum(k_1169)));
}
}
Call(P_160, V.Undef, g_1167, ((V)(d_1182.Str)), ((V)("none")), Lit(ref _sh[60], _ln[60], board_1171, ((V)(1.2))));
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1179 - 2D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1180)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1179 + w_1175) + 2D))))).S("V").V(Call(r2_21, V.Undef, ((V)((T_1180 + (5D * ToNum(k_1169))))))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1179 - 2D))))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[61], _ln[61], INK_168, ((V)(1.4))));
ox_1183 = (10D * ToNum(k_1169));
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1179 - ox_1183))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1180 + 1D))))).S("L").V(Call(r2_21, V.Undef, x_1168)).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1180 - rh_1177))))).S("L").V(Call(r2_21, V.Undef, ((V)(((L_1179 + w_1175) + ox_1183))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1180 + 1D))))).S("Z").End())), roof_1172, ol_1181);
d_1182.Set("");
{
double j_1186 = 0;
j_1186 = 1D;
while (true) {
if (!((j_1186 <= 3D))) break;
double f_1188 = 0;
double yy_1189 = 0;
f_1188 = (j_1186 / 4D);
yy_1189 = ((T_1180 - rh_1177) + (rh_1177 * f_1188));
d_1182.S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_1168) - (((w_1175 / 2D) + ox_1183) * f_1188)) + 3D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1189)))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(Add(x_1168, ((V)((((w_1175 / 2D) + ox_1183) * f_1188))))) - 3D)))));
j_1186++;
}
}
Call(P_160, V.Undef, g_1167, ((V)(d_1182.Str)), ((V)("none")), Lit(ref _sh[62], _ln[62], roofHi_1173, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1202[94], Fn((V _arrowThis1197, int _argc1190, V u_1196, V _a1193, V _a1194, V _a1195, V[] _rest1191) => {
V cx_1198 = default;
double ww_1199 = 0;
double hh_1200 = 0;
double wy_1201 = 0;
cx_1198 = Add(x_1168, ((V)((ToNum(u_1196) * w_1175))));
ww_1199 = (22D * ToNum(k_1169));
hh_1200 = (20D * ToNum(k_1169));
wy_1201 = (T_1180 + (14D * ToNum(k_1169)));
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(cx_1198) - (ww_1199 / 2D)) - (8D * ToNum(k_1169))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1169)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1169)))))).S("ZM").V(Call(r2_21, V.Undef, Add(Add(cx_1198, ((V)((ww_1199 / 2D)))), k_1169))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1169)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1169)))))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[63], _ln[63], INK_168, ((V)(1.2))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[64], _ln[64], Call(r2_21, V.Undef, ((V)((ToNum(cx_1198) - (ww_1199 / 2D))))), Call(r2_21, V.Undef, ((V)(wy_1201))), Call(r2_21, V.Undef, ((V)(ww_1199))), Call(r2_21, V.Undef, ((V)(hh_1200))), ((V)(2D)), ((V)("url(#dkPane)")), ((V)("#ffffff")), ((V)(2.6))), g_1167);
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, cx_1198)).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(cx_1198) - (ww_1199 / 2D)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((wy_1201 + (hh_1200 / 2D)))))).S("h").V(Call(r2_21, V.Undef, ((V)(ww_1199)))).End())), ((V)("none")), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.8))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[66], _ln[66], Call(r2_21, V.Undef, ((V)(((ToNum(cx_1198) - (ww_1199 / 2D)) - 1.3)))), Call(r2_21, V.Undef, ((V)((wy_1201 - 1.3)))), Call(r2_21, V.Undef, ((V)((ww_1199 + 2.6)))), Call(r2_21, V.Undef, ((V)((hh_1200 + 2.6)))), ((V)(3D)), ((V)("none")), INK_168, ((V)(1D))), g_1167);
return default;
}, 1, "", true));
return default;
}, 7, "", true);
FT_170 = 792D;
HS_171 = Arr(Arr(((V)(150D)), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)(560D)), ((V)(0.85)), ((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc"))));
Call(row_158, V.Undef, ((V)(0.45)), ((V)(FT_170)), Fn((V _arrowThis1211, int _argc1203, V g_1209, V x0_1210, V _a1207, V _a1208, V[] _rest1204) => {
MC[] _mc1264 = _mc;
V inHouse_1212 = default;
double fy_1213 = 0;
JsStrBuf bo_1214 = null;
JsStrBuf bd_1215 = null;
JsStrBuf bm_1216 = null;
JsStrBuf bl_1217 = null;
JsStrBuf d_1218 = null;
JsStrBuf gr_1219 = null;
inHouse_1212 = Fn((V _arrowThis1227, int _argc1220, V x_1226, V _a1223, V _a1224, V _a1225, V[] _rest1221) => {
MC[] _mc1240 = _mc;
return InvokeC(HS_171, "some", ref _mc1240[95], Fn((V _arrowThis1239, int _argc1228, V _a1230, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
V hx_1236 = default;
V k_1238 = default;
{ V _t1234 = ListOf(_a1230);
{ V _t1235 = GetIdx(_t1234, 0D);
hx_1236 = _t1235; }
{ V _t1237 = GetIdx(_t1234, 1D);
k_1238 = _t1237; }
}
return ((System.Math.Abs((ToNum(x_1226) - ToNum(hx_1236))) < ((75D * ToNum(k_1238)) - 10D)) ? V.True : V.False);
}, 1, "", true));
}, 1, "", true);
{
double i_1241 = 0;
i_1241 = 0D;
while (true) {
if (!((i_1241 < 11D))) break;
double x_1243 = 0;
x_1243 = (20D + (i_1241 * 72D));
if (!(Truthy(Call(inHouse_1212, V.Undef, ((V)(x_1243)))))) {
Call(tree_163, V.Undef, g_1209, Add(x0_1210, ((V)(x_1243))), ((V)((HZ_154 + 2D))), ((V)((0.94 + (((i_1241 * 71D) % 10D) / 45D)))), LIVE_164, ((V)((5D + (i_1241 * 13D)))), GetIdx(DOTS_167, (i_1241 % 8D)));
}
i_1241++;
}
}
InvokeC(HS_171, "forEach", ref _mc1264[96], Fn((V _arrowThis1263, int _argc1244, V _a1246, V _a1247, V _a1248, V _a1249, V[] _rest1245) => {
V x_1252 = default;
V k_1254 = default;
V wall_1256 = default;
V board_1258 = default;
V roof_1260 = default;
V hi_1262 = default;
{ V _t1250 = ListOf(_a1246);
{ V _t1251 = GetIdx(_t1250, 0D);
x_1252 = _t1251; }
{ V _t1253 = GetIdx(_t1250, 1D);
k_1254 = _t1253; }
{ V _t1255 = GetIdx(_t1250, 2D);
wall_1256 = _t1255; }
{ V _t1257 = GetIdx(_t1250, 3D);
board_1258 = _t1257; }
{ V _t1259 = GetIdx(_t1250, 4D);
roof_1260 = _t1259; }
{ V _t1261 = GetIdx(_t1250, 5D);
hi_1262 = _t1261; }
}
return Call(house_169, V.Undef, g_1209, Add(x0_1210, x_1252), k_1254, wall_1256, board_1258, roof_1260, hi_1262);
}, 1, "", true));
fy_1213 = (HZ_154 - 38D);
bo_1214 = JsStrBuf.Local("");
bd_1215 = JsStrBuf.Local("");
bm_1216 = JsStrBuf.Local("");
bl_1217 = JsStrBuf.Local("");
{
double x_1265 = 0;
x_1265 = 8D;
while (true) {
if (!((x_1265 < FT_170))) break;
double r_1267 = 0;
V cx_1268 = default;
double cy_1269 = 0;
if (Truthy(Call(inHouse_1212, V.Undef, ((V)(x_1265))))) {
goto _cont1266;
}
r_1267 = (11D + ((x_1265 * 7D) % 5D));
cx_1268 = Add(x0_1210, ((V)(x_1265)));
cy_1269 = (fy_1213 + 2D);
bo_1214.V(Call(C_159, V.Undef, cx_1268, ((V)(cy_1269)), ((V)((r_1267 + 2.2)))));
bd_1215.V(Call(C_159, V.Undef, cx_1268, ((V)(cy_1269)), ((V)(r_1267))));
bm_1216.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1268) - (r_1267 * 0.18)))), ((V)((cy_1269 - (r_1267 * 0.2)))), ((V)((r_1267 * 0.74)))));
bl_1217.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1268) - (r_1267 * 0.36)))), ((V)((cy_1269 - (r_1267 * 0.4)))), ((V)((r_1267 * 0.3)))));
_cont1266: ;
x_1265 = (x_1265 + 30D);
}
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[67], _ln[67], x0_1210, ((V)((fy_1213 + 4D))), ((V)(FT_170)), ((V)(((HZ_154 - fy_1213) - 2D))), ((V)("#5daa45"))), g_1209);
Call(P_160, V.Undef, g_1209, ((V)(bo_1214.Str)), INK_168);
Call(P_160, V.Undef, g_1209, ((V)(bd_1215.Str)), ((V)("#3f9e37")));
Call(P_160, V.Undef, g_1209, ((V)(bm_1216.Str)), ((V)("#6cc24f")));
Call(P_160, V.Undef, g_1209, ((V)(bl_1217.Str)), ((V)("#aee87c")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], x0_1210, ((V)((fy_1213 + 10D))), ((V)(FT_170)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1209);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[69], _ln[69], x0_1210, ((V)((fy_1213 + 26D))), ((V)(FT_170)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1209);
d_1218 = JsStrBuf.Local("");
gr_1219 = JsStrBuf.Local("");
{
V x_1270 = default;
x_1270 = x0_1210;
while (true) {
if (!(Lt(x_1270, Add(x0_1210, ((V)(FT_170)))))) break;
d_1218.S("M").V(x_1270).S(" ").N((fy_1213 + 40D)).S("V").N((fy_1213 + 6D)).S("L").V(Add(x_1270, ((V)(6D)))).S(" ").N(fy_1213).S("L").V(Add(x_1270, ((V)(12D)))).S(" ").N((fy_1213 + 6D)).S("V").N((fy_1213 + 40D)).S("Z");
if (((ToNum(x_1270) % 36D) == 0D)) {
gr_1219.S("M").V(Add(x_1270, ((V)(5D)))).S(" ").N((fy_1213 + 14D)).S("v").N((10D + (ToNum(x_1270) % 7D)));
}
x_1270 = Add(x_1270, ((V)(18D)));
}
}
Call(P_160, V.Undef, g_1209, ((V)(d_1218.Str)), ((V)("#ecdcbc")), Lit(ref _sh[70], _ln[70], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_160, V.Undef, g_1209, ((V)(gr_1219.Str)), ((V)("none")), Lit(ref _sh[71], _ln[71], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)((-20D))), ((V)(HZ_154)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - HZ_154) + 20D))), ((V)("url(#dkGrass)"))), bg_147);
Call(row_158, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis1280, int _argc1272, V g_1278, V x0_1279, V _a1276, V _a1277, V[] _rest1273) => {
MC[] _mc1320 = _mc;
double sd_1281 = 0;
V rnd_1282 = default;
JsStrBuf d_1283 = null;
sd_1281 = 7D;
rnd_1282 = Fn((V _arrowThis1290, int _argc1284, V _a1286, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
return ((V)(((sd_1281 = (((sd_1281 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_1283 = JsStrBuf.Local("");
{
double i_1291 = 0;
i_1291 = 0D;
while (true) {
if (!((i_1291 < 60D))) break;
V x_1293 = default;
double y_1294 = 0;
double k_1295 = 0;
x_1293 = Add(x0_1279, ((V)((ToNum(Call(rnd_1282, V.Undef)) * 780D))));
y_1294 = ((HZ_154 + 6D) + (ToNum(Call(rnd_1282, V.Undef)) * ((CY_155 - HZ_154) - 6D)));
k_1295 = (0.6 + (((y_1294 - HZ_154) / (CY_155 - HZ_154)) * 0.8));
d_1283.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1293) - (3D * k_1295)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1294 - (6D * k_1295)))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1293) - (1D * k_1295)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1294)))).S("M").V(Call(r2_21, V.Undef, Add(x_1293, ((V)((0.4 * k_1295)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1294 - (8D * k_1295)))))).S("L").V(Call(r2_21, V.Undef, x_1293)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1294)))).S("M").V(Call(r2_21, V.Undef, Add(x_1293, ((V)((3.2 * k_1295)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1294 - (5.5 * k_1295)))))).S("L").V(Call(r2_21, V.Undef, Add(x_1293, ((V)((1D * k_1295)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1294))));
i_1291++;
}
}
Call(P_160, V.Undef, g_1278, ((V)(d_1283.Str)), ((V)("none")), Lit(ref _sh[73], _ln[73], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
sd_1281 = 99D;
{
double i_1296 = 0;
i_1296 = 0D;
while (true) {
if (!((i_1296 < 14D))) break;
V x_1298 = default;
double y_1299 = 0;
double k_1300 = 0;
V c_1301 = default;
JsStrBuf f_1302 = null;
x_1298 = Add(x0_1279, ((V)((ToNum(Call(rnd_1282, V.Undef)) * 780D))));
y_1299 = ((HZ_154 + 12D) + (ToNum(Call(rnd_1282, V.Undef)) * ((CY_155 - HZ_154) - 24D)));
k_1300 = (0.7 + (((y_1299 - HZ_154) / (CY_155 - HZ_154)) * 0.6));
c_1301 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1296 % 4D));
f_1302 = JsStrBuf.Local("");
{
double j_1303 = 0;
j_1303 = 0D;
while (true) {
if (!((j_1303 < 5D))) break;
f_1302.V(Call(C_159, V.Undef, Add(x_1298, ((V)(((FdLibm.Cos((j_1303 * 1.2566)) * 2.6) * k_1300)))), ((V)((y_1299 + ((FdLibm.Sin((j_1303 * 1.2566)) * 2.6) * k_1300)))), ((V)((1.9 * k_1300)))));
j_1303++;
}
}
Call(P_160, V.Undef, g_1278, ((V)(f_1302.Str)), c_1301);
Call(P_160, V.Undef, g_1278, Call(C_159, V.Undef, x_1298, ((V)(y_1299)), ((V)((1.3 * k_1300)))), ((V)("#ffb84a")));
i_1296++;
}
}
InvokeC(Arr(Arr(((V)(120D)), ((V)(0.4))), Arr(((V)(470D)), ((V)(0.75))), Arr(((V)(690D)), ((V)(0.3))), Arr(((V)(330D)), ((V)(0.15)))), "forEach", ref _mc1320[97], Fn((V _arrowThis1316, int _argc1305, V _a1307, V _a1308, V _a1309, V _a1310, V[] _rest1306) => {
double y_1317 = 0;
double k_1318 = 0;
V mx_1319 = default;
V x_1313 = default;
V u_1315 = default;
{ V _t1311 = ListOf(_a1307);
{ V _t1312 = GetIdx(_t1311, 0D);
x_1313 = _t1312; }
{ V _t1314 = GetIdx(_t1311, 1D);
u_1315 = _t1314; }
}
y_1317 = ((HZ_154 + 10D) + (ToNum(u_1315) * ((CY_155 - HZ_154) - 18D)));
k_1318 = (1.6 + (ToNum(u_1315) * 1.1));
mx_1319 = Add(x0_1279, x_1313);
Call(P_160, V.Undef, g_1278, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(mx_1319) - (1.6 * k_1318)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1317)))).S("V").V(Call(r2_21, V.Undef, ((V)((y_1317 - (4D * k_1318)))))).S("H").V(Call(r2_21, V.Undef, Add(mx_1319, ((V)((1.6 * k_1318)))))).S("V").V(Call(r2_21, V.Undef, ((V)(y_1317)))).S("Z").End())), ((V)("#f6ecdc")), Lit(ref _sh[74], _ln[74], ((V)("#8a6a4a")), ((V)(0.7))));
Call(P_160, V.Undef, g_1278, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(mx_1319) - (5D * k_1318)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1317 - (3.6 * k_1318)))))).S("Q").V(Call(r2_21, V.Undef, mx_1319)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1317 - (10D * k_1318)))))).S(" ").V(Call(r2_21, V.Undef, Add(mx_1319, ((V)((5D * k_1318)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1317 - (3.6 * k_1318)))))).S("Z").End())), ((V)("#d9824e")), Lit(ref _sh[75], _ln[75], ((V)("#7a4428")), ((V)(0.8)), ((V)("round"))));
Call(P_160, V.Undef, g_1278, Add(Call(C_159, V.Undef, ((V)((ToNum(mx_1319) - (1.6 * k_1318)))), ((V)((y_1317 - (5.6 * k_1318)))), ((V)((0.8 * k_1318)))), Call(C_159, V.Undef, Add(mx_1319, ((V)((1.8 * k_1318)))), ((V)((y_1317 - (4.9 * k_1318)))), ((V)((0.6 * k_1318))))), ((V)("#fff4e6")));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(230D)), ((V)(0.55)), ((V)(1.9))), Arr(((V)(560D)), ((V)(0.35)), ((V)(1.5))), Arr(((V)(760D)), ((V)(0.7)), ((V)(2.3))), Arr(((V)(380D)), ((V)(0.9)), ((V)(1.7)))), "forEach", ref _mc1320[98], Fn((V _arrowThis1334, int _argc1321, V _a1323, V _a1324, V _a1325, V _a1326, V[] _rest1322) => {
double y_1335 = 0;
V sx_1336 = default;
V x_1329 = default;
V u_1331 = default;
V k_1333 = default;
{ V _t1327 = ListOf(_a1323);
{ V _t1328 = GetIdx(_t1327, 0D);
x_1329 = _t1328; }
{ V _t1330 = GetIdx(_t1327, 1D);
u_1331 = _t1330; }
{ V _t1332 = GetIdx(_t1327, 2D);
k_1333 = _t1332; }
}
y_1335 = ((HZ_154 + 10D) + (ToNum(u_1331) * ((CY_155 - HZ_154) - 18D)));
sx_1336 = Add(x0_1279, x_1329);
Call(P_160, V.Undef, g_1278, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1336) - (7D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1335)))).S("Q").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1336) - (6D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (6D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, sx_1336)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (6D * ToNum(k_1333))))))).S("Q").V(Call(r2_21, V.Undef, Add(sx_1336, ((V)((7D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (6D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1336, ((V)((7D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1335)))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[76], _ln[76], ((V)("#6f757d")), ((V)(0.8))));
Call(P_160, V.Undef, g_1278, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1336) - (4D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (3.6 * ToNum(k_1333))))))).S("Q").V(Call(r2_21, V.Undef, sx_1336)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (5.6 * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1336, ((V)((3D * ToNum(k_1333))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1335 - (4.4 * ToNum(k_1333))))))).End())), ((V)("none")), Lit(ref _sh[77], _ln[77], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - CY_155) + 20D))), ((V)("url(#dkCourt)"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(6D)), ((V)("#f8f4ec"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[80], _ln[80], ((V)((-20D))), ((V)((CY_155 + 6D))), Add(W_149, ((V)(40D))), ((V)(2D)), ((V)("#c3b8a5"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[81], _ln[81], ((V)((-20D))), ((V)((CY_155 - 0.8))), Add(W_149, ((V)(40D))), ((V)(1.8)), ((V)("#7d7262"))), bg_147);
JT_172 = 936D;
Call(row_158, V.Undef, ((V)(1D)), ((V)(JT_172)), Fn((V _arrowThis1345, int _argc1337, V g_1343, V x0_1344, V _a1341, V _a1342, V[] _rest1338) => {
double sd_1346 = 0;
V rnd_1347 = default;
JsStrBuf j_1348 = null;
JsStrBuf jh_1349 = null;
JsStrBuf d_1350 = null;
JsStrBuf e_1351 = null;
JsStrBuf b_1352 = null;
JsStrBuf ck_1353 = null;
sd_1346 = 31D;
rnd_1347 = Fn((V _arrowThis1360, int _argc1354, V _a1356, V _a1357, V _a1358, V _a1359, V[] _rest1355) => {
return ((V)(((sd_1346 = (((sd_1346 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
j_1348 = JsStrBuf.Local("");
jh_1349 = JsStrBuf.Local("");
d_1350 = JsStrBuf.Local("");
e_1351 = JsStrBuf.Local("");
b_1352 = JsStrBuf.Local("");
ck_1353 = JsStrBuf.Local("");
{
V x_1361 = default;
x_1361 = x0_1344;
while (true) {
if (!(Lt(x_1361, Add(x0_1344, ((V)(JT_172)))))) break;
j_1348.S("M").V(x_1361).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1361) - 14D)).S(" ").V(H_150);
jh_1349.S("M").V(Add(x_1361, ((V)(2D)))).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1361) - 12D)).S(" ").V(H_150);
j_1348.S("M").V(Add(x_1361, ((V)(2D)))).S(" ").N(CY_155).S("V").N((CY_155 + 6D));
x_1361 = Add(x_1361, ((V)(156D)));
}
}
{
double i_1363 = 0;
i_1363 = 0D;
while (true) {
if (!((i_1363 < 60D))) break;
V x_1365 = default;
double y_1366 = 0;
x_1365 = Add(x0_1344, ((V)((ToNum(Call(rnd_1347, V.Undef)) * JT_172))));
y_1366 = ((CY_155 + 11D) + (ToNum(Call(rnd_1347, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
d_1350.V(Call(C_159, V.Undef, x_1365, ((V)(y_1366)), ((V)((0.8 + (ToNum(Call(rnd_1347, V.Undef)) * 0.7))))));
i_1363++;
}
}
{
double i_1367 = 0;
i_1367 = 0D;
while (true) {
if (!((i_1367 < 30D))) break;
V x_1369 = default;
double y_1370 = 0;
x_1369 = Add(x0_1344, ((V)((ToNum(Call(rnd_1347, V.Undef)) * JT_172))));
y_1370 = ((CY_155 + 11D) + (ToNum(Call(rnd_1347, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
e_1351.V(Call(C_159, V.Undef, x_1369, ((V)(y_1370)), ((V)((0.7 + (ToNum(Call(rnd_1347, V.Undef)) * 0.5))))));
i_1367++;
}
}
{
V x_1371 = default;
x_1371 = Add(x0_1344, ((V)(6D)));
while (true) {
if (!(Lt(x_1371, Add(x0_1344, ((V)(JT_172)))))) break;
b_1352.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1371) - 3D))))).S(" ").N((CY_155 - 5D)).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1371) - 1D))))).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1371, ((V)(0.5))))).S(" ").N((CY_155 - 7D)).S("L").V(Call(r2_21, V.Undef, x_1371)).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1371, ((V)(3.4))))).S(" ").N((CY_155 - 4.5)).S("L").V(Call(r2_21, V.Undef, Add(x_1371, ((V)(1D))))).S(" ").N((CY_155 + 1D));
x_1371 = Add(x_1371, ((V)((22D + (ToNum(Call(rnd_1347, V.Undef)) * 26D)))));
}
}
ck_1353.Set(JsStrBuf.Begin().S("M").V(Add(x0_1344, ((V)(40D)))).S(" ").N((CY_155 + 24D)).S("l14 -2l12 4l10 -3M").V(Add(x0_1344, ((V)(520D)))).S(" ").N((CY_155 + 36D)).S("l18 4l9 -2l11 1M").V(Add(x0_1344, ((V)(790D)))).S(" ").N((CY_155 + 18D)).S("l10 5l12 -1").End());
Call(P_160, V.Undef, g_1343, ((V)(jh_1349.Str)), ((V)("none")), Lit(ref _sh[82], _ln[82], ((V)("#faf6ef")), ((V)(1.4))));
Call(P_160, V.Undef, g_1343, ((V)(j_1348.Str)), ((V)("none")), Lit(ref _sh[83], _ln[83], ((V)("#9f9483")), ((V)(1.8))));
Call(P_160, V.Undef, g_1343, ((V)(d_1350.Str)), ((V)("#c9bfae")));
Call(P_160, V.Undef, g_1343, ((V)(e_1351.Str)), ((V)("#fbf8f2")));
Call(P_160, V.Undef, g_1343, ((V)(ck_1353.Str)), ((V)("none")), Lit(ref _sh[84], _ln[84], ((V)("#aca18f")), ((V)(1.1)), ((V)("round")), ((V)("round"))));
Call(P_160, V.Undef, g_1343, ((V)(b_1352.Str)), ((V)("none")), Lit(ref _sh[85], _ln[85], ((V)("#5fae46")), ((V)(1.2)), ((V)("round"))));
return default;
}, 2, "", true));
hoopsB_173 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
glow_174 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[86], _ln[86], ((V)("none")), ((V)(0D)), ((V)(0D))), bg_147);
shK_175 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], ((V)((21D * s_151))), ((V)((3D * s_151))), ((V)("#3a2a55")), ((V)(0.16))), bg_147);
shB_176 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[88], _ln[88], ((V)((RB_25 * s_151))), ((V)((2.6 * s_151))), ((V)("#3a2a55")), ((V)(0.18))), bg_147);
trailP_177 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], ((V)("#ffffff")), ((V)(0.55))), fg_148);
slotA_178 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
hoopsF_179 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
slotB_180 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
crownG_181 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[90], _ln[90], ((V)("hidden"))), fg_148);
coinsL_182 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], ((V)("M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4)), ((V)("round"))), crownG_181);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[92], _ln[92], ((V)((-4.5))), ((V)(2D)), ((V)("#ff6f91"))), crownG_181);
ballB_183 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_178);
ballS_184 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_178);
R0_185 = (RB_25 * s_151);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[93], _ln[93], Call(r2_21, V.Undef, ((V)(R0_185))), ((V)("url(#ygBall)"))), ballB_183);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[94], _ln[94], Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_185 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_185 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_183);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_185))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_185)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_185))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_185)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_185) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_185 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_184);
me_186 = InvokeC(ctx_146, "creature", ref _mc1373[99], GetC(ctx_146, "playerKey", ref _ic888[414]), Lit(ref _sh[96], _ln[96], ((V)(14D))));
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
crown_212 = (SEqS(InvokeC(GV("localStorage", ref _ic888[415]), "getItem", ref _mc1373[100], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_213 = (((V)(ToNum(InvokeC(GV("localStorage", ref _ic888[416]), "getItem", ref _mc1373[101], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t1374 && Truthy(_t1374) ? _t1374 : ((V)(0D)));
} catch (System.Exception _ex1375) {
V e_1376 = default;
e_1376 = Caught(_ex1375);

}
size_218 = Fn((V _arrowThis1384, int _argc1377, V i_1383, V _a1380, V _a1381, V _a1382, V[] _rest1378) => {
return ((V)((GeN(i_1383, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_1383) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_219 = Fn((V _arrowThis1391, int _argc1385, V n_564, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
return ((V)((LtN(n_564, 3D) ? 1D : 2D)));
}, 1, "", true);
target_220 = Fn((V _arrowThis1398, int _argc1392, V _a1394, V _a1395, V _a1396, V _a1397, V[] _rest1393) => {
MC[] _mc1408 = _mc;
return InvokeC(hoops_191, "find", ref _mc1408[102], Fn((V _arrowThis1406, int _argc1399, V o_1405, V _a1402, V _a1403, V _a1404, V[] _rest1400) => {
IC[] _ic1407 = _ic;
return (!(Truthy(GetC(o_1405, "scored", ref _ic1407[417]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_221 = Fn((V _arrowThis1416, int _argc1409, V x_1415, V _a1412, V _a1413, V _a1414, V[] _rest1410) => {
return ((V)(((ToNum(x_1415) - ToNum(cam_190)) * s_151)));
}, 1, "", true);
HI_225 = ((V)("#4b3b22"));
GP_226 = ((V)("#e9b23a"));
GPH_227 = ((V)("#fff0a8"));
GB_228 = ((V)("#d99a1c"));
GBH_229 = ((V)("#ffd84a"));
GW_230 = ((V)("#5a3b12"));
GT_231 = ((V)("#e0a21c"));
OW_232 = Fn((V _arrowThis1424, int _argc1417, V sk_1423, V _a1420, V _a1421, V _a1422, V[] _rest1418) => {
return Call(r2_21, V.Undef, ((V)(Max((1.2 / s_151), (1.1 * ToNum(sk_1423))))));
}, 1, "", true);
speedFor_241 = Fn((V _arrowThis1432, int _argc1425, V o_1431, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
IC[] _ic1433 = _ic;
return ((V)((Truthy((o_1431 is var _t1434 && !Truthy(_t1434) ? _t1434 : GetC(o_1431, "front", ref _ic1433[419]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1431, "i", ref _ic1433[418])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_195) * 1.4))))));
}, 1, "", true);
rigAt_251 = FnTup((V _arrowThis1443, int _argc1435, V rx_1441, V ry_1442, V _a1439, V _a1440, V[] _rest1436) => {
IC[] _ic1444 = _ic;
return new Tup(Add(GetC(kid_207, "x", ref _ic1444[420]), ((V)(((ToNum(rx_1441) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_207, "hop", ref _ic1444[421]))) + ((ToNum(ry_1442) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_253 = Fn((V _arrowThis1452, int _argc1445, V o_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
IC[] _ic1453 = _ic;
return ((V)(((ToNum(GetC(o_1451, "x", ref _ic1453[422])) - ToNum(GetC(o_1451, "RR", ref _ic1453[423]))) - 16D)));
}, 1, "", true);
api_259 = NewObj(11).Put("start", Fn((V _self1454, int _argc1455, V _a1457, V _a1458, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1461 = _mc;
if (_self1454.IsNullish) _self1454 = GlobalV;
live_211 = (true ? V.True : V.False);
Call(reset_257, V.Undef);
Call(pill_239, V.Undef);
InvokeC(ctx_146, "hint", ref _mc1461[103], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1462, int _argc1463, V dt_1469, V _a1466, V _a1467, V _a1468, V[] _rest1464) => {
MC[] _mc1477 = _mc;
IC[] _ic1476 = _ic;
V keep_1470 = default;
V f_1471 = default;
if (_self1462.IsNullish) _self1462 = GlobalV;
if (!(Truthy(live_211))) {
t_201 = Add(t_201, dt_1469);
if (SEqS(phase_189, "dribble")) {
Call(dribble_252, V.Undef, dt_1469);
}
Call(view_256, V.Undef, dt_1469);
return default;
}
t_201 = Add(t_201, dt_1469);
spd_209 = Add(spd_209, ((V)(((ToNum(Call(speedFor_241, V.Undef, Call(target_220, V.Undef))) - ToNum(spd_209)) * Min(1D, (ToNum(dt_1469) * 1.5))))));
if ((SEqS(phase_189, "dribble") || SEqS(phase_189, "windup"))) {
Call(dribble_252, V.Undef, dt_1469);
} else {
double n_1472 = 0;
double h_1473 = 0;
n_1472 = Max(1D, System.Math.Ceiling((ToNum(dt_1469) * 240D)));
h_1473 = (ToNum(dt_1469) / n_1472);
{
double i_1474 = 0;
i_1474 = 0D;
while (true) {
if (!((i_1474 < n_1472))) break;
Call(step_242, V.Undef, b_188, hoops_191, ((V)(h_1473)), spd_209, (true ? V.True : V.False));
i_1474++;
}
}
if ((SEqS(phase_189, "throw") && GeN(GetC(b_188, "vy", ref _ic1476[424]), 0D))) {
phase_189 = ((V)("play"));
if (!(Truthy(tapped_200))) {
InvokeC(ctx_146, "toast", ref _mc1477[104], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_221, V.Undef, GetC(b_188, "x", ref _ic1476[425])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_188, "y", ref _ic1476[426])) - 36D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_203 = Add(trailT_203, dt_1469)), 0.045)) {
trailT_203 = ((V)(0D));
PushC(trail_202, ref _mc1477[105], Arr(GetC(b_188, "x", ref _ic1476[427]), GetC(b_188, "y", ref _ic1476[428])));
if (GtN(GetLen(trail_202), 10D)) {
InvokeC(trail_202, "shift", ref _mc1477[106]);
}
}
}
cam_190 = ((V)((ToNum(((SEqS(phase_189, "dribble") || SEqS(phase_189, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_188, "x", ref _ic1476[429]))) - (LW_152 * LEAD_153))));
{
foreach (V _k1478 in new JsIter(hoops_191)) {
V o_1479 = default;
o_1479 = _k1478;
SetC(o_1479, "sway", ((V)(Max(0D, (ToNum(GetC(o_1479, "sway", ref _ic1476[430])) - (ToNum(dt_1469) * 2D))))), ref _ic1476[431]);
}
}
keep_1470 = InvokeC(hoops_191, "filter", ref _mc1477[107], Fn((V _arrowThis1487, int _argc1480, V o_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
IC[] _ic1488 = _ic;
return ((GtN(GetC(o_1486, "right", ref _ic1488[432]), (ToNum(cam_190) - 60D)) || SEq(o_1486, GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_191, "filter", ref _mc1477[109], Fn((V _arrowThis1496, int _argc1489, V o_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
MC[] _mc1497 = _mc;
return (!(Truthy(InvokeC(keep_1470, "includes", ref _mc1497[108], o_1495))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1477[110], dropHoop_238);
hoops_191 = keep_1470;
while ((LtN(GetC(GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)), "i", ref _ic1476[433]), LAST_30) && Lt(GetC(GetIdx(hoops_191, (ToNum(GetLen(hoops_191)) - 1D)), "x", ref _ic1476[434]), Add(Add(cam_190, ((V)(LW_152))), ((V)(320D)))))) {
Call(more_224, V.Undef);
}
f_1471 = ((!(Truthy(facing_197)) ? V.True : V.False) is var _t1508 && !Truthy(_t1508) ? _t1508 : InvokeC(hoops_191, "find", ref _mc1477[111], Fn((V _arrowThis1505, int _argc1498, V o_1504, V _a1501, V _a1502, V _a1503, V[] _rest1499) => {
IC[] _ic1506 = _ic;
return (GetC(o_1504, "front", ref _ic1506[435]) is var _t1507 && !Truthy(_t1507) ? _t1507 : (((ToNum(GetC(o_1504, "left", ref _ic1506[436])) - ToNum(cam_190)) < (LW_152 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1471)) {
facing_197 = ((V)(1D));
InvokeC(ctx_146, "toast", ref _mc1477[112], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_254, V.Undef, dt_1469);
Call(view_256, V.Undef, dt_1469);
return default;
}, 1, "update", false)).Put("down", down_258).Put("key", Fn((V _self1509, int _argc1510, V k_1516, V dn_1517, V _a1514, V _a1515, V[] _rest1511) => {
if (_self1509.IsNullish) _self1509 = GlobalV;
if (((SEqS(k_1516, " ") || SEqS(k_1516, "ArrowUp")) || SEqS(k_1516, "Enter"))) {
if (Truthy(dn_1517)) {
Call(down_258, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1518, int _argc1519, V _a1521, V _a1522, V _a1523, V _a1524, V[] _rest1520) => {
if (_self1518.IsNullish) _self1518 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1525, int _argc1526, V _a1528, V _a1529, V _a1530, V _a1531, V[] _rest1527) => {
if (_self1525.IsNullish) _self1525 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1532, int _argc1533, V _a1535, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
MC[] _mc1549 = _mc;
if (_self1532.IsNullish) _self1532 = GlobalV;
InvokeC(fly_217, "forEach", ref _mc1549[114], Fn((V _arrowThis1546, int _argc1539, V p_1545, V _a1542, V _a1543, V _a1544, V[] _rest1540) => {
MC[] _mc1548 = _mc;
IC[] _ic1547 = _ic;
return InvokeC(GetC(p_1545, "g", ref _ic1547[437]), "remove", ref _mc1548[113]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1556, int _argc1550, V _a1552, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
MC[] _mc1568 = _mc;
IC[] _ic1581 = _ic;
V o_1557 = default;
V under_1558 = default;
o_1557 = InvokeC(hoops_191, "find", ref _mc1568[115], Fn((V _arrowThis1566, int _argc1559, V q_1565, V _a1562, V _a1563, V _a1564, V[] _rest1560) => {
IC[] _ic1567 = _ic;
return ((!(Truthy(GetC(q_1565, "scored", ref _ic1567[438]))) && Le(((V)((ToNum(GetC(b_188, "x", ref _ic1567[439])) - RB_25))), Add(GetC(q_1565, "end", ref _ic1567[440]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1558 = InvokeC(hoops_191, "some", ref _mc1568[116], Fn((V _arrowThis1576, int _argc1569, V q_1575, V _a1572, V _a1573, V _a1574, V[] _rest1570) => {
IC[] _ic1577 = _ic;
return (((GetC(q_1575, "scored", ref _ic1577[441]) is var _t1578 && !Truthy(_t1578) ? _t1578 : (GtN(Add(GetC(b_188, "x", ref _ic1577[442]), ((V)(RB_25))), (ToNum(GetC(q_1575, "x", ref _ic1577[443])) - ToNum(GetC(q_1575, "RR", ref _ic1577[444])))) ? V.True : V.False)) is var _t1579 && !Truthy(_t1579) ? _t1579 : (Lt(((V)((ToNum(GetC(b_188, "x", ref _ic1577[445])) - RB_25))), GetC(q_1575, "end", ref _ic1577[446])) ? V.True : V.False)) is var _t1580 && !Truthy(_t1580) ? _t1580 : (GtN(GetC(b_188, "y", ref _ic1577[447]), (ToNum(GetC(q_1575, "y", ref _ic1577[448])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return Lit(ref _sh[99], _ln[99], phase_189, made_195, coins_192, mult_194, smooth_193, dead_198, won_199, (Truthy(Call(target_220, V.Undef)) ? GetC(Call(target_220, V.Undef), "i", ref _ic1581[449]) : V.Null), Lit(ref _sh[97], _ln[97], GetC(b_188, "x", ref _ic1581[450]), GetC(b_188, "y", ref _ic1581[451]), GetC(b_188, "vx", ref _ic1581[452]), GetC(b_188, "vy", ref _ic1581[453]), GetC(b_188, "lock", ref _ic1581[454])), (Truthy(o_1557) ? Lit(ref _sh[98], _ln[98], GetC(o_1557, "y", ref _ic1581[455]), GetC(o_1557, "k", ref _ic1581[456])) : V.Null), under_1558, GetC(kid_207, "st", ref _ic1581[457]), cam_190);
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1589, int _argc1582, V i_1588, V _a1585, V _a1586, V _a1587, V[] _rest1583) => {
start0_187 = i_1588;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1596, int _argc1590, V _a1592, V _a1593, V _a1594, V _a1595, V[] _rest1591) => {
return Call(down_258, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1597, int _argc1598, V taps_1604, V T_1605, V _a1602, V _a1603, V[] _rest1599) => {
MC[] _mc1619 = _mc;
IC[] _ic1632 = _ic;
V c_1606 = default;
V hs_1607 = default;
double hh_1608 = 0;
V ti_1609 = default;
double k_1610 = 0;
if (_self1597.IsNullish) _self1597 = GlobalV;
c_1606 = Object_assign(NewObj(0).V, b_188);
hs_1607 = InvokeC(hoops_191, "map", ref _mc1619[117], Fn((V _arrowThis1618, int _argc1611, V o_1617, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
return Object_assign(NewObj(0).V, o_1617);
}, 1, "", true));
hh_1608 = (1D / 120D);
ti_1609 = InvokeC(hs_1607, "findIndex", ref _mc1619[118], Fn((V _arrowThis1627, int _argc1620, V q_1626, V _a1623, V _a1624, V _a1625, V[] _rest1621) => {
IC[] _ic1628 = _ic;
return (!(Truthy(GetC(q_1626, "scored", ref _ic1628[458]))) ? V.True : V.False);
}, 1, "", true));
k_1610 = 0D;
{
double tt_1629 = 0;
tt_1629 = 0D;
while (true) {
if (!(Lt(((V)(tt_1629)), T_1605))) break;
V r_1631 = default;
while ((Lt(((V)(k_1610)), GetLen(taps_1604)) && (tt_1629 >= (ToNum(GetIdx(taps_1604, k_1610)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1606, "lock", ref _ic1632[459]), 0D))) {
SetC(c_1606, "vy", ((V)((-KICK_32))), ref _ic1632[460]);
}
k_1610++;
}
r_1631 = Call(step_242, V.Undef, c_1606, hs_1607, ((V)(hh_1608)), spd_209, (false ? V.True : V.False));
if (Truthy(r_1631)) {
return ((SEqN(r_1631, 1D) && !(Truthy(GetC(GetK(hs_1607, ti_1609), "touched", ref _ic1632[461])))) ? ((V)(2D)) : r_1631);
}
tt_1629 = (tt_1629 + hh_1608);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_257, V.Undef);
return api_259;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic44[462]);
at_42 = InvokeC(L_41, "findIndex", ref _mc1633[120], Fn((V _arrowThis1641, int _argc1634, V x_1640, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
IC[] _ic1642 = _ic;
return (SEqS(GetC(x_1640, "id", ref _ic1642[463]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _mc1633[121], Fn((V _arrowThis1650, int _argc1643, V x_1649, V _a1646, V _a1647, V _a1648, V[] _rest1644) => {
IC[] _ic1651 = _ic;
return (SEqS(GetC(x_1649, "id", ref _ic1651[464]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _mc1633[123], Add(af_43, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_41, "splice", ref _mc1633[122], at_42, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
