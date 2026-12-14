// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:164), called directly
        static double H562(double n_563) { return ((n_563 < 3D) ? 1D : 2D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(465);
_mc = NewMC(125);
_sh = new Shape[98];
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
MC[] _mc1624 = _mc;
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
InvokeC(YG_16, "add", ref _mc1624[120], NewObj(10).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self139, int _argc140, V ctx_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc1364 = _mc;
IC[] _ic887 = _ic;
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
V PALE_165 = default;
V DOTS_166 = default;
V INK_167 = default;
V house_168 = default;
double FT_169 = 0;
V HS_170 = default;
double JT_171 = 0;
V hoopsB_172 = default;
V glow_173 = default;
V shK_174 = default;
V shB_175 = default;
V trailP_176 = default;
V slotA_177 = default;
V hoopsF_178 = default;
V slotB_179 = default;
V crownG_180 = default;
V coinsL_181 = default;
V ballB_182 = default;
V ballS_183 = default;
double R0_184 = 0;
V me_185 = default;
V start0_186 = default;
V b_187 = default;
V phase_188 = default;
V cam_189 = default;
V hoops_190 = default;
V coins_191 = default;
V smooth_192 = default;
V mult_193 = default;
V made_194 = default;
V real_195 = default;
V facing_196 = default;
V dead_197 = default;
V won_198 = default;
V tapped_199 = default;
V t_200 = default;
V trail_201 = default;
V trailT_202 = default;
V flapT_203 = default;
V denyT_204 = default;
V told_205 = default;
V kid_206 = default;
V wind_207 = default;
V spd_208 = default;
V dribU_209 = default;
V live_210 = default;
V crown_211 = default;
V bestRun_212 = default;
V ballIn_213 = default;
double lastTm_214 = 0;
V settled_215 = default;
V fly_216 = default;
V size_217 = default;
V multOf_218 = default;
V target_219 = default;
V X_220 = default;
V mkHoop_221 = default;
V nextHoop_222 = default;
V more_223 = default;
V HI_224 = default;
V GP_225 = default;
V GPH_226 = default;
V GB_227 = default;
V GBH_228 = default;
V GW_229 = default;
V GT_230 = default;
V OW_231 = default;
V sign_232 = default;
V @base_233 = default;
V pole_234 = default;
V drawHoop_235 = default;
V netD_236 = default;
V dropHoop_237 = default;
V pill_238 = default;
V pillXY_239 = default;
V speedFor_240 = default;
V step_241 = default;
V hit_242 = default;
V breakStreak_243 = default;
V scored_244 = default;
V spawnCoins_245 = default;
V react_246 = default;
V finish_247 = default;
V die_248 = default;
V champion_249 = default;
V rigAt_250 = default;
V dribble_251 = default;
V spotX_252 = default;
V updKid_253 = default;
V poseKid_254 = default;
V view_255 = default;
V reset_256 = default;
V down_257 = default;
V api_258 = default;
if (_self139.IsNullish) _self139 = GlobalV;
mkHoop_221 = Fn((V _self259, int _argc260, V i_266, V x_267, V y_268, V _a265, V[] _rest261) => {
IC[] _ic275 = _ic;
V k_269 = default;
double R_270 = 0;
V front_271 = default;
V face_272 = default;
double T_273 = 0;
V o_274 = default;
if (_self259.IsNullish) _self259 = GlobalV;
k_269 = Call(size_217, V.Undef, i_266);
R_270 = (RR_26 * ToNum(k_269));
front_271 = (GeN(i_266, FACE_29) ? V.True : V.False);
face_272 = Add(Add(x_267, ((V)(R_270))), ((V)(Min((7D * ToNum(k_269)), 8D))));
T_273 = (5D * ToNum(k_269));
o_274 = Lit(ref _sh[2], _ln[2], i_266, k_269, x_267, y_268, ((V)(R_270)), front_271, (SEqN(i_266, LAST_30) ? V.True : V.False), face_272, ((V)(T_273)), ((V)((ToNum(y_268) - (41D * ToNum(k_269))))), Add(y_268, ((V)((7D * ToNum(k_269))))), (Truthy(front_271) ? x_267 : Add(Add(face_272, ((V)(T_273))), ((V)((26D * ToNum(k_269)))))), (false ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)));
SetC(o_274, "end", (Truthy(front_271) ? Add(x_267, ((V)(R_270))) : Add(face_272, ((V)(T_273)))), ref _ic275[12]);
SetC(o_274, "left", ((V)((Truthy(front_271) ? (ToNum(x_267) - (41D * ToNum(k_269))) : (ToNum(x_267) - R_270)))), ref _ic275[13]);
SetC(o_274, "right", (Truthy(front_271) ? Add(x_267, ((V)((41D * ToNum(k_269))))) : Add(GetC(o_274, "pole", ref _ic275[14]), ((V)((16D * ToNum(k_269)))))), ref _ic275[15]);
Call(drawHoop_235, V.Undef, o_274);
return o_274;
return default;
}, 3, "mkHoop", false);
nextHoop_222 = Fn((V _self276, int _argc277, V p_283, V _a280, V _a281, V _a282, V[] _rest278) => {
IC[] _ic289 = _ic;
V i_284 = default;
V k_285 = default;
double f_286 = 0;
double v_287 = 0;
double x_288 = 0;
if (_self276.IsNullish) _self276 = GlobalV;
if (!(Truthy(p_283))) {
return Call(mkHoop_221, V.Undef, start0_186, Call(cl_18, V.Undef, ((V)(((LW_152 * (1D - LEAD_153)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_284 = Add(GetC(p_283, "i", ref _ic289[16]), ((V)(1D)));
k_285 = Call(size_217, V.Undef, i_284);
f_286 = Min(1D, (ToNum(i_284) / REAL_28));
v_287 = (55D + (25D * f_286));
x_288 = ((ToNum(Add(GetC(p_283, "end", ref _ic289[17]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_286)) + (RR_26 * ToNum(k_285)));
return Call(mkHoop_221, V.Undef, i_284, ((V)(x_288)), (SEqN(i_284, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_283, "y", ref _ic289[18]), Call(rand_38, V.Undef, ((V)((-v_287))), ((V)(v_287)))), ((V)(Max(84D, ((41D * ToNum(k_285)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_223 = Fn((V _self290, int _argc291, V _a293, V _a294, V _a295, V _a296, V[] _rest292) => {
MC[] _mc299 = _mc;
IC[] _ic298 = _ic;
V l_297 = default;
if (_self290.IsNullish) _self290 = GlobalV;
l_297 = GetIdx(hoops_190, (ToNum(GetLen(hoops_190)) - 1D));
if (LtN(GetC(l_297, "i", ref _ic298[19]), LAST_30)) {
PushC(hoops_190, ref _mc299[3], Call(nextHoop_222, V.Undef, l_297));
}
return default;
}, 0, "more", false);
sign_232 = Fn((V _self300, int _argc301, V g_307, V txt_308, V x_309, V y_310, V[] _rest302) => {
IC[] _ic314 = _ic;
double w_313 = 0;
V fill_311 = default;
V ink_312 = default;
if (_self300.IsNullish) _self300 = GlobalV;
fill_311 = (_argc301 > 4 ? _rest302[0] : V.Undef);
ink_312 = (_argc301 > 5 ? _rest302[1] : V.Undef);
w_313 = ((ToNum(GetLen(txt_308)) * 6.2) + 12D);
x_309 = Add(x_309, ((V)(((w_313 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], Call(r2_21, V.Undef, ((V)((ToNum(x_309) - (w_313 / 2D))))), Call(r2_21, V.Undef, ((V)((ToNum(y_310) - 8D)))), Call(r2_21, V.Undef, ((V)(w_313))), ((V)(16D)), ((V)(8D)), fill_311, HI_224, ((V)(1.5))), g_307);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[4], _ln[4], Call(r2_21, V.Undef, x_309), Call(r2_21, V.Undef, Add(y_310, ((V)(4D)))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), ((V)(11D)), ((V)("middle")), ink_312), g_307), "textContent", txt_308, ref _ic314[20]);
return default;
}, 6, "sign", false);
@base_233 = Fn((V _self315, int _argc316, V g_322, V o_323, V b0_324, V gy_325, V[] _rest317) => {
MC[] _mc337 = _mc;
IC[] _ic338 = _ic;
double fz_328 = 0;
V bw_326 = default;
V bh_327 = default;
if (_self315.IsNullish) _self315 = GlobalV;
bw_326 = (_argc316 > 4 ? _rest317[0] : V.Undef);
bh_327 = (_argc316 > 5 ? _rest317[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, b0_324), Call(r2_21, V.Undef, ((V)((ToNum(gy_325) - ToNum(bh_327))))), Call(r2_21, V.Undef, bw_326), Call(r2_21, V.Undef, bh_327), Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_327) / 2D), 5D)))), GB_227, HI_224, Call(OW_231, V.Undef, ((V)(1D)))), g_322);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(b0_324, ((V)(2D)))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_325) - ToNum(bh_327)) + 1.5)))), Call(r2_21, V.Undef, ((V)((ToNum(bw_326) - 4D)))), Call(r2_21, V.Undef, ((V)((ToNum(bh_327) * 0.35)))), ((V)(2D)), GBH_228), g_322);
InvokeC(Arr(Add(b0_324, ((V)(7D))), ((V)((ToNum(Add(b0_324, bw_326)) - 7D)))), "forEach", ref _mc337[4], Fn((V _arrowThis336, int _argc329, V wx_335, V _a332, V _a333, V _a334, V[] _rest330) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, wx_335), Call(r2_21, V.Undef, ((V)((ToNum(gy_325) - 1.5)))), ((V)(3.2)), GW_229, HI_224, ((V)(1D))), g_322);
}, 1, "", true));
fz_328 = Min((ToNum(bh_327) * 0.78), 9D);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, Add(b0_324, ((V)((ToNum(bw_326) / 2D))))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_325) - (ToNum(bh_327) * 0.42)) + (fz_328 * 0.36))))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), Call(r2_21, V.Undef, ((V)(fz_328))), ((V)("middle")), ((V)("#4a2f00"))), g_322), "textContent", ((V)(ToStrS(Add(GetC(o_323, "i", ref _ic338[21]), ((V)(1D)))))), ref _ic338[22]);
return default;
}, 6, "base", false);
pole_234 = Fn((V _self339, int _argc340, V g_346, V x_347, V y_348, V pw_349, V[] _rest341) => {
V ph_350 = default;
V sk_351 = default;
if (_self339.IsNullish) _self339 = GlobalV;
ph_350 = (_argc340 > 4 ? _rest341[0] : V.Undef);
sk_351 = (_argc340 > 5 ? _rest341[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[9], _ln[9], Call(r2_21, V.Undef, ((V)((ToNum(x_347) - (ToNum(pw_349) / 2D))))), Call(r2_21, V.Undef, y_348), Call(r2_21, V.Undef, pw_349), Call(r2_21, V.Undef, ph_350), GP_225, HI_224, Call(OW_231, V.Undef, sk_351)), g_346);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[10], _ln[10], Call(r2_21, V.Undef, ((V)(((ToNum(x_347) - (ToNum(pw_349) / 2D)) + (ToNum(pw_349) * 0.18))))), Call(r2_21, V.Undef, Add(y_348, ((V)(1D)))), Call(r2_21, V.Undef, ((V)((ToNum(pw_349) * 0.22)))), Call(r2_21, V.Undef, ((V)((ToNum(ph_350) - 2D)))), GPH_226, ((V)(0.7))), g_346);
return default;
}, 6, "pole", false);
drawHoop_235 = Fn((V _self352, int _argc353, V o_359, V _a356, V _a357, V _a358, V[] _rest354) => {
MC[] _mc405 = _mc;
IC[] _ic372 = _ic;
V g_360 = default;
V k_361 = default;
double gy_362 = 0;
double sk_363 = 0;
V L_364 = default;
V ow_365 = default;
V ry_366 = default;
V rb_367 = default;
V rf_368 = default;
double wb_369 = 0;
double wf_370 = 0;
V f_371 = default;
if (_self352.IsNullish) _self352 = GlobalV;
g_360 = SetC(o_359, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_172), ref _ic372[23]);
k_361 = GetC(o_359, "k", ref _ic372[24]);
gy_362 = GROUND_24;
sk_363 = System.Math.Sqrt(ToNum(k_361));
L_364 = Fn((V _arrowThis380, int _argc373, V x_379, V _a376, V _a377, V _a378, V[] _rest374) => {
IC[] _ic381 = _ic;
return ((V)((ToNum(x_379) - ToNum(GetC(o_359, "x", ref _ic381[25])))));
}, 1, "", true);
ow_365 = Call(OW_231, V.Undef, ((V)(sk_363)));
if (!(Truthy(GetC(o_359, "front", ref _ic372[26])))) {
V px_382 = default;
double pw_383 = 0;
double armY_384 = 0;
V bx_385 = default;
double bw_386 = 0;
double bh_387 = 0;
double b0_388 = 0;
double ph_389 = 0;
V brace_390 = default;
double aw_391 = 0;
JsStrBuf arms_392 = null;
V x0_393 = default;
V w_394 = default;
V y0_395 = default;
double h_396 = 0;
px_382 = Call(L_364, V.Undef, GetC(o_359, "pole", ref _ic372[27]));
pw_383 = (3D + (1.6 * ToNum(k_361)));
armY_384 = (ToNum(GetC(o_359, "y", ref _ic372[28])) - (19D * ToNum(k_361)));
bx_385 = Call(L_364, V.Undef, Add(GetC(o_359, "face", ref _ic372[29]), GetC(o_359, "T", ref _ic372[30])));
bw_386 = (40D * ToNum(k_361));
bh_387 = (11D * sk_363);
b0_388 = (ToNum(px_382) - (bw_386 * 0.62));
ph_389 = (((gy_362 - armY_384) + (10D * ToNum(k_361))) - (bh_387 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[11], _ln[11], Call(r2_21, V.Undef, ((V)((ToNum(px_382) - (bw_386 * 0.12))))), ((V)((gy_362 + 3D))), Call(r2_21, V.Undef, ((V)((bw_386 * 0.6)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_360);
brace_390 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_382)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_362 - bh_387) - (34D * ToNum(k_361))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_388 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_362 - (bh_387 * 0.6)))))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], brace_390, HI_224, Call(r2_21, V.Undef, ((V)(((pw_383 * 0.55) + (2D * ToNum(ow_365)))))), ((V)("round"))), g_360);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], brace_390, GT_230, Call(r2_21, V.Undef, ((V)((pw_383 * 0.55)))), ((V)("round"))), g_360);
Call(pole_234, V.Undef, g_360, px_382, ((V)((armY_384 - (10D * ToNum(k_361))))), ((V)(pw_383)), ((V)(ph_389)), ((V)(sk_363)));
aw_391 = Max((1.5 / s_151), (2.2 * sk_363));
arms_392 = new JsStrBuf("");
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _mc405[5], Fn((V _arrowThis404, int _argc397, V dy_403, V _a400, V _a401, V _a402, V[] _rest398) => {
arms_392.S("M").V(Call(r2_21, V.Undef, bx_385)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_384 + (ToNum(dy_403) * ToNum(k_361))))))).S("L").V(Call(r2_21, V.Undef, px_382)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_384 + ((ToNum(dy_403) - 3D) * ToNum(k_361)))))));
return default;
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[14], _ln[14], ((V)(arms_392.Str)), HI_224, Call(r2_21, V.Undef, ((V)((aw_391 + (2D * ToNum(ow_365)))))), ((V)("round"))), g_360);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[15], _ln[15], ((V)(arms_392.Str)), GT_230, Call(r2_21, V.Undef, ((V)(aw_391))), ((V)("round"))), g_360);
Call(@base_233, V.Undef, g_360, o_359, ((V)(b0_388)), ((V)(gy_362)), ((V)(bw_386)), ((V)(bh_387)));
if (SEqN(GetC(o_359, "i", ref _ic372[31]), REAL_28)) {
Call(sign_232, V.Undef, g_360, ((V)("Real size!")), px_382, ((V)(((gy_362 - bh_387) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_393 = Call(L_364, V.Undef, GetC(o_359, "face", ref _ic372[32]));
w_394 = GetC(o_359, "T", ref _ic372[33]);
y0_395 = GetC(o_359, "top", ref _ic372[34]);
h_396 = (ToNum(GetC(o_359, "bot", ref _ic372[35])) - ToNum(GetC(o_359, "top", ref _ic372[36])));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[16], _ln[16], Call(r2_21, V.Undef, GetC(o_359, "RR", ref _ic372[37])), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "y", ref _ic372[38])) - (1.5 * ToNum(k_361)))))), Call(r2_21, V.Undef, ((V)(((ToNum(x0_393) - ToNum(GetC(o_359, "RR", ref _ic372[39]))) + (1D / s_151))))), Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_361))))), GT_230, HI_224, ow_365), g_360);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[17], _ln[17], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "RR", ref _ic372[40])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_359, "y", ref _ic372[41]))).S("L").V(Call(r2_21, V.Undef, Add(x0_393, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_359, "y", ref _ic372[42]), ((V)((6D * ToNum(k_361))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_393, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_359, "y", ref _ic372[43]), ((V)((3D * ToNum(k_361))))))).S("Z").End())), GT_230, HI_224, ow_365, ((V)("round"))), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[18], _ln[18], Call(r2_21, V.Undef, x0_393), Call(r2_21, V.Undef, y0_395), Call(r2_21, V.Undef, w_394), Call(r2_21, V.Undef, ((V)(h_396))), Call(r2_21, V.Undef, ((V)(Min((ToNum(w_394) / 2D), 2.5)))), ((V)((Truthy(GetC(o_359, "gold", ref _ic372[44])) ? "url(#dkGold)" : "#fffdf5"))), HI_224, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.4 * sk_363)))))), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, x0_393), Call(r2_21, V.Undef, Add(y0_395, ((V)((h_396 * 0.52))))), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(w_394) * 0.35))))), Call(r2_21, V.Undef, ((V)((h_396 * 0.3)))), GT_230), g_360);
} else {
double pw_406 = 0;
double bw_407 = 0;
double bh_408 = 0;
V py_409 = default;
double ph_410 = 0;
V lw_411 = default;
pw_406 = (3D + (1.6 * ToNum(k_361)));
bw_407 = (34D * ToNum(k_361));
bh_408 = (11D * sk_363);
py_409 = Add(GetC(o_359, "top", ref _ic372[45]), ((V)((20D * ToNum(k_361)))));
ph_410 = ((gy_362 - ToNum(py_409)) - (bh_408 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((gy_362 + 3D))), Call(r2_21, V.Undef, ((V)((bw_407 * 0.75)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_360);
Call(pole_234, V.Undef, g_360, ((V)(0D)), py_409, ((V)(pw_406)), ((V)(ph_410)), ((V)(sk_363)));
Call(@base_233, V.Undef, g_360, o_359, ((V)(((-bw_407) / 2D))), ((V)(gy_362)), ((V)(bw_407)), ((V)(bh_408)));
if (SEqN(GetC(o_359, "i", ref _ic372[46]), FACE_29)) {
Call(sign_232, V.Undef, g_360, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_362 - bh_408) - 18D))), ((V)("#ff8fb8")), ((V)("#4b1a3a")));
}
if (Truthy(GetC(o_359, "gold", ref _ic372[47]))) {
Call(sign_232, V.Undef, g_360, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_362 - bh_408) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_411 = Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (2.2 * sk_363)))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_361))))), Call(r2_21, V.Undef, GetC(o_359, "top", ref _ic372[48])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "bot", ref _ic372[49])) - ToNum(GetC(o_359, "top", ref _ic372[50])))))), ((V)(3D)), ((V)((Truthy(GetC(o_359, "gold", ref _ic372[51])) ? "url(#dkGold)" : "#fffdf5"))), HI_224, Call(r2_21, V.Undef, Add(lw_411, ((V)((2D * ToNum(ow_365))))))), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_361))))), Call(r2_21, V.Undef, GetC(o_359, "top", ref _ic372[52])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "bot", ref _ic372[53])) - ToNum(GetC(o_359, "top", ref _ic372[54])))))), ((V)(3D)), ((V)("none")), GT_230, lw_411), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "y", ref _ic372[55])) - (20D * ToNum(k_361)))))), Call(r2_21, V.Undef, ((V)((26D * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((19D * ToNum(k_361))))), ((V)("none")), GT_230, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.6 * sk_363)))))), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "y", ref _ic372[56])) - (4D * ToNum(k_361)))))), Call(r2_21, V.Undef, ((V)((10D * ToNum(k_361))))), Call(r2_21, V.Undef, ((V)((4D * ToNum(k_361))))), GT_230, HI_224, ow_365), g_360);
if (Truthy(GetC(o_359, "gold", ref _ic372[57]))) {
V y_412 = default;
V tr_413 = default;
y_412 = GetC(o_359, "top", ref _ic372[58]);
tr_413 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_412)).S(")").End()))), g_360);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], ((V)((-9D))), ((V)((-5D))), ((V)(18D)), ((V)(5D)), ((V)(1.5)), ((V)("#ffd84a")), HI_224, ((V)(1.4))), tr_413);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[27], _ln[27], ((V)((-2D))), ((V)((-11D))), ((V)(4D)), ((V)(6D)), ((V)("#ffd84a")), HI_224, ((V)(1D))), tr_413);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z")), ((V)("#ffd84a")), HI_224, ((V)(1.4))), tr_413);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc405[6], Fn((V _arrowThis421, int _argc414, V sd_420, V _a417, V _a418, V _a419, V[] _rest415) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[29], _ln[29], ((V)((ToNum(sd_420) * 12D))), ((V)((-21D))), ((V)(4D)), ((V)("none")), HI_224, ((V)(1.4))), tr_413);
}, 1, "", true));
{
double i_422 = 0;
i_422 = 0D;
while (true) {
if (!((i_422 < 5D))) break;
double a_424 = 0;
double x_425 = 0;
double yy_426 = 0;
a_424 = (i_422 * 1.26);
x_425 = (FdLibm.Cos(a_424) * 48D);
yy_426 = (10D + (FdLibm.Sin(a_424) * 30D));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_425)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_426)))).S(")").End())), ((V)("#fff6a8"))), tr_413);
i_422++;
}
}
}
}
ry_366 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_359, "RR", ref _ic372[59])) * 0.24))));
rb_367 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_359, "RR", ref _ic372[60]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_359, "y", ref _ic372[61]))).S("A").V(Call(r2_21, V.Undef, GetC(o_359, "RR", ref _ic372[62]))).S(" ").V(ry_366).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_359, "RR", ref _ic372[63]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_359, "y", ref _ic372[64]))).End()));
rf_368 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_359, "RR", ref _ic372[65]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_359, "y", ref _ic372[66]))).S("A").V(Call(r2_21, V.Undef, GetC(o_359, "RR", ref _ic372[67]))).S(" ").V(ry_366).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_359, "RR", ref _ic372[68]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_359, "y", ref _ic372[69]))).End()));
wb_369 = Max((2D / s_151), (ToNum(GetC(o_359, "RR", ref _ic372[70])) * 0.16));
wf_370 = Max((2.5 / s_151), (ToNum(GetC(o_359, "RR", ref _ic372[71])) * 0.18));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], rb_367, ((V)("none")), HI_224, Call(r2_21, V.Undef, ((V)((wb_369 + (2D * ToNum(ow_365)))))), ((V)("round"))), g_360);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[32], _ln[32], rb_367, ((V)("none")), ((V)("#c98f14")), Call(r2_21, V.Undef, ((V)(wb_369))), ((V)("round"))), g_360);
f_371 = SetC(o_359, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_178), ref _ic372[72]);
SetC(o_359, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[33], _ln[33], Call(netD_236, V.Undef, o_359), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(GetC(o_359, "RR", ref _ic372[73])) * 0.06))))), ((V)("round"))), f_371), ref _ic372[74]);
SetC(o_359, "netSw", ((V)(0D)), ref _ic372[75]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], rf_368, ((V)("none")), HI_224, Call(r2_21, V.Undef, ((V)((wf_370 + (2D * ToNum(ow_365)))))), ((V)("round"))), f_371);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], rf_368, ((V)("none")), ((V)("#ffcf33")), Call(r2_21, V.Undef, ((V)(wf_370))), ((V)("round"))), f_371);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[36], _ln[36], rf_368, ((V)("none")), ((V)("#fff3b0")), Call(r2_21, V.Undef, ((V)((wf_370 * 0.3)))), ((V)("round")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(((-wf_370) * 0.22))))).S(")").End()))), f_371);
return default;
}, 1, "drawHoop", false);
netD_236 = Fn((V _self427, int _argc428, V o_434, V _a431, V _a432, V _a433, V[] _rest429) => {
IC[] _ic441 = _ic;
V R_435 = default;
V y_436 = default;
V sw_437 = default;
double d_438 = 0;
double bw_439 = 0;
JsStrBuf p_440 = null;
if (_self427.IsNullish) _self427 = GlobalV;
R_435 = GetC(o_434, "RR", ref _ic441[76]);
y_436 = GetC(o_434, "y", ref _ic441[77]);
sw_437 = GetC(o_434, "sway", ref _ic441[78]);
d_438 = ((ToNum(R_435) * 1.15) * (1D + (ToNum(sw_437) * 0.25)));
bw_439 = ((ToNum(R_435) * 0.58) * (1D - (ToNum(sw_437) * 0.15)));
p_440 = JsStrBuf.Local("");
{
double i_442 = 0;
i_442 = 0D;
while (true) {
if (!((i_442 <= 6D))) break;
double u_444 = 0;
u_444 = (i_442 / 6D);
p_440.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_435)) + ((2D * ToNum(R_435)) * u_444)))))).S(" ").V(Call(r2_21, V.Undef, y_436)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_439) + ((2D * bw_439) * u_444)) + ((ToNum(sw_437) * ToNum(R_435)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_436, ((V)(d_438)))));
i_442++;
}
}
{
double j_445 = 0;
j_445 = 1D;
while (true) {
if (!((j_445 <= 2D))) break;
double f_447 = 0;
V w_448 = default;
f_447 = (j_445 / 3D);
w_448 = Call(lerp_19, V.Undef, R_435, ((V)(bw_439)), ((V)(f_447)));
p_440.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_448)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_436, ((V)((d_438 * f_447)))))).S("L").V(Call(r2_21, V.Undef, w_448)).S(" ").V(Call(r2_21, V.Undef, Add(y_436, ((V)((d_438 * f_447))))));
j_445++;
}
}
return ((V)(p_440.Str));
return default;
}, 1, "netD", false);
dropHoop_237 = Fn((V _self449, int _argc450, V o_456, V _a453, V _a454, V _a455, V[] _rest451) => {
MC[] _mc458 = _mc;
IC[] _ic457 = _ic;
if (_self449.IsNullish) _self449 = GlobalV;
InvokeC(GetC(o_456, "gB", ref _ic457[79]), "remove", ref _mc458[7]);
InvokeC(GetC(o_456, "gF", ref _ic457[80]), "remove", ref _mc458[8]);
return default;
}, 1, "dropHoop", false);
pill_238 = Fn((V _self459, int _argc460, V _a462, V _a463, V _a464, V _a465, V[] _rest461) => {
MC[] _mc468 = _mc;
IC[] _ic467 = _ic;
V o_466 = default;
if (_self459.IsNullish) _self459 = GlobalV;
o_466 = Call(target_219, V.Undef);
InvokeC(ctx_146, "timer", ref _mc468[9], ((V)(JsStrBuf.Begin().S((GtN(mult_193, 1D) ? "\u00d72 \u00b7 " : "")).S("Hoop ").V((Truthy(o_466) ? Add(GetC(o_466, "i", ref _ic467[81]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())));
return default;
}, 0, "pill", false);
pillXY_239 = FnTup((V _self469, int _argc470, V _a472, V _a473, V _a474, V _a475, V[] _rest471) => {
MC[] _mc481 = _mc;
IC[] _ic480 = _ic;
if (_self469.IsNullish) _self469 = GlobalV;
try {
V st_476 = default;
V p_477 = default;
V r_478 = default;
V R_479 = default;
st_476 = GetC(fg_148, "parentNode", ref _ic480[82]);
p_477 = InvokeC(st_476, "querySelector", ref _mc481[10], ((V)(".yg-score")));
r_478 = (p_477 is var _t482 && !Truthy(_t482) ? _t482 : InvokeC(p_477, "getBoundingClientRect", ref _mc481[11]));
R_479 = InvokeC(st_476, "getBoundingClientRect", ref _mc481[12]);
if (Truthy(((r_478 is var _t483 && !Truthy(_t483) ? _t483 : (GtN(GetC(r_478, "width", ref _ic480[83]), 0D) ? V.True : V.False)) is var _t484 && !Truthy(_t484) ? _t484 : (GtN(GetC(R_479, "width", ref _ic480[84]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_478, "left", ref _ic480[85]), ((V)((ToNum(GetC(r_478, "width", ref _ic480[86])) / 2D))))) - ToNum(GetC(R_479, "left", ref _ic480[87]))) / ToNum(GetC(R_479, "width", ref _ic480[88]))) * ToNum(W_149)))), ((V)((((ToNum(Add(GetC(r_478, "top", ref _ic480[89]), ((V)((ToNum(GetC(r_478, "height", ref _ic480[90])) / 2D))))) - ToNum(GetC(R_479, "top", ref _ic480[91]))) / ToNum(GetC(R_479, "height", ref _ic480[92]))) * ToNum(H_150)))));
}
} catch (System.Exception _ex485) {
V e_486 = default;
e_486 = Caught(_ex485);

}
return new Tup(((V)((ToNum(W_149) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_241 = Fn((V _self487, int _argc488, V b_494, V hs_495, V h_496, V @base_497, V[] _rest489) => {
MC[] _mc504 = _mc;
IC[] _ic502 = _ic;
double r_499 = 0;
V py_500 = default;
double res_501 = 0;
V lv_498 = default;
if (_self487.IsNullish) _self487 = GlobalV;
lv_498 = (_argc488 > 4 ? _rest489[0] : V.Undef);
r_499 = RB_25;
py_500 = GetC(b_494, "y", ref _ic502[93]);
if (GtN(GetC(b_494, "free", ref _ic502[94]), 0D)) {
OpSetC(b_494, "free", 1, h_496, ref _ic502[95]);
if (LeN(GetC(b_494, "free", ref _ic502[96]), 0D)) {
SetC(b_494, "kx", ((V)((ToNum(GetC(b_494, "vx", ref _ic502[97])) - ToNum(@base_497)))), ref _ic502[98]);
}
} else {
OpSetC(b_494, "kx", 2, ((V)(Pow(0.1, ToNum(h_496)))), ref _ic502[99]);
SetC(b_494, "vx", (Truthy(GetC(b_494, "dead", ref _ic502[102])) ? ((V)((ToNum(GetC(b_494, "vx", ref _ic502[100])) * 0.995))) : Add(@base_497, GetC(b_494, "kx", ref _ic502[101]))), ref _ic502[103]);
}
SetC(b_494, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_494, "vy", ref _ic502[104]), ((V)((GRAV_31 * ToNum(h_496))))))))), ref _ic502[105]);
OpSetC(b_494, "x", 0, ((V)((ToNum(GetC(b_494, "vx", ref _ic502[106])) * ToNum(h_496)))), ref _ic502[107]);
OpSetC(b_494, "y", 0, ((V)((ToNum(GetC(b_494, "vy", ref _ic502[108])) * ToNum(h_496)))), ref _ic502[109]);
OpSetC(b_494, "rot", 0, ((V)(((ToNum(GetC(b_494, "vx", ref _ic502[110])) * ToNum(h_496)) / r_499))), ref _ic502[111]);
if (GtN(GetC(b_494, "y", ref _ic502[112]), (GROUND_24 - r_499))) {
SetC(b_494, "y", ((V)((GROUND_24 - r_499))), ref _ic502[113]);
if (GtN(GetC(b_494, "vy", ref _ic502[114]), 0D)) {
if (Truthy((lv_498 is var _t503 && !Truthy(_t503) ? _t503 : (GtN(GetC(b_494, "vy", ref _ic502[115]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _mc504[13]);
}
SetC(b_494, "vy", ((V)(((-ToNum(GetC(b_494, "vy", ref _ic502[116]))) * 0.5))), ref _ic502[117]);
}
}
if (LtN(GetC(b_494, "y", ref _ic502[118]), r_499)) {
SetC(b_494, "y", ((V)(r_499)), ref _ic502[119]);
SetC(b_494, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_494, "vy", ref _ic502[120]))) * 0.3))), ref _ic502[121]);
}
if ((GeN(GetC(b_494, "lock", ref _ic502[122]), 0D) && GtN(OpSetC(b_494, "lockT", 0, h_496, ref _ic502[123]), 3D))) {
SetC(b_494, "lock", ((V)((-1D))), ref _ic502[124]);
}
res_501 = 0D;
{
foreach (V _k505 in new JsIter(hs_495)) {
V o_506 = default;
o_506 = _k505;
JsStrBuf why_507 = null;
if ((GtN(Add(GetC(b_494, "x", ref _ic502[125]), ((V)(r_499))), ((ToNum(GetC(o_506, "x", ref _ic502[126])) - ToNum(GetC(o_506, "RR", ref _ic502[127]))) - 8D)) && Lt(((V)((ToNum(GetC(b_494, "x", ref _ic502[128])) - r_499))), Add(GetC(o_506, "end", ref _ic502[129]), ((V)(8D)))))) {
double rt_508 = 0;
rt_508 = (ToNum(GetC(o_506, "RR", ref _ic502[130])) * 0.09);
Call(hit_242, V.Undef, b_494, ((V)((ToNum(GetC(o_506, "x", ref _ic502[131])) - ToNum(GetC(o_506, "RR", ref _ic502[132]))))), GetC(o_506, "y", ref _ic502[133]), ((V)((ToNum(GetC(o_506, "x", ref _ic502[134])) - ToNum(GetC(o_506, "RR", ref _ic502[135]))))), GetC(o_506, "y", ref _ic502[136]), ((V)((r_499 + rt_508))), ((V)(0.55)), o_506, @base_497, lv_498, (false ? V.True : V.False));
Call(hit_242, V.Undef, b_494, Add(GetC(o_506, "x", ref _ic502[137]), GetC(o_506, "RR", ref _ic502[138])), GetC(o_506, "y", ref _ic502[139]), Add(GetC(o_506, "x", ref _ic502[140]), GetC(o_506, "RR", ref _ic502[141])), GetC(o_506, "y", ref _ic502[142]), ((V)((r_499 + rt_508))), ((V)(0.55)), o_506, @base_497, lv_498, (false ? V.True : V.False));
if (!(Truthy(GetC(o_506, "front", ref _ic502[143])))) {
Call(hit_242, V.Undef, b_494, GetC(o_506, "face", ref _ic502[144]), GetC(o_506, "top", ref _ic502[145]), Add(GetC(o_506, "face", ref _ic502[146]), GetC(o_506, "T", ref _ic502[147])), GetC(o_506, "bot", ref _ic502[148]), ((V)(r_499)), ((V)(0.5)), o_506, @base_497, lv_498, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_506, "scored", ref _ic502[149]) is var _t509 && Truthy(_t509) ? _t509 : GetC(b_494, "dead", ref _ic502[150])) is var _t510 && Truthy(_t510) ? _t510 : ((V)(res_501))))) {
continue;
}
if ((((Lt(py_500, GetC(o_506, "y", ref _ic502[151])) && Ge(GetC(b_494, "y", ref _ic502[152]), GetC(o_506, "y", ref _ic502[153]))) && GtN(GetC(b_494, "vy", ref _ic502[154]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_494, "x", ref _ic502[155])) - ToNum(GetC(o_506, "x", ref _ic502[156])))))), GetC(o_506, "RR", ref _ic502[157])))) {
SetC(o_506, "scored", (true ? V.True : V.False), ref _ic502[158]);
res_501 = 1D;
if (SEq(GetC(b_494, "lock", ref _ic502[159]), GetC(o_506, "i", ref _ic502[160]))) {
SetC(b_494, "lock", ((V)((-1D))), ref _ic502[161]);
}
if (Truthy(lv_498)) {
Call(scored_244, V.Undef, o_506);
}
continue;
}
why_507 = JsStrBuf.Local("");
if ((SEq(GetC(b_494, "lock", ref _ic502[162]), GetC(o_506, "i", ref _ic502[163])) && Gt(GetC(b_494, "y", ref _ic502[164]), Add(GetC(o_506, "y", ref _ic502[165]), ((V)(r_499)))))) {
why_507.Set((Truthy(GetC(o_506, "rim", ref _ic502[166])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_494, "y", ref _ic502[167])) - r_499))), GetC(o_506, "y", ref _ic502[168])) && GtN(GetC(b_494, "x", ref _ic502[169]), (ToNum(GetC(o_506, "x", ref _ic502[170])) - ToNum(GetC(o_506, "RR", ref _ic502[171])))))) {
why_507.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_494, "x", ref _ic502[172])) - r_499))), Add(GetC(o_506, "end", ref _ic502[173]), ((V)(2D))))) {
why_507.Set((Truthy(GetC(o_506, "front", ref _ic502[176])) ? "Too far!" : (Lt(GetC(b_494, "y", ref _ic502[174]), GetC(o_506, "top", ref _ic502[175])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_507.Str).Length != 0)) {
res_501 = (-1D);
if (Truthy(lv_498)) {
Call(die_248, V.Undef, o_506, ((V)(why_507.Str)));
}
}
}
}
return ((V)(res_501));
return default;
}, 5, "step", false);
hit_242 = Fn((V _self511, int _argc512, V b_518, V x0_519, V y0_520, V x1_521, V[] _rest513) => {
MC[] _mc539 = _mc;
IC[] _ic535 = _ic;
V cx_529 = default;
V cy_530 = default;
double nx_531 = 0;
double ny_532 = 0;
double d_533 = 0;
double vn_534 = 0;
V y1_522 = default;
V m_523 = default;
V e_524 = default;
V o_525 = default;
V @base_526 = default;
V lv_527 = default;
V board_528 = default;
if (_self511.IsNullish) _self511 = GlobalV;
y1_522 = (_argc512 > 4 ? _rest513[0] : V.Undef);
m_523 = (_argc512 > 5 ? _rest513[1] : V.Undef);
e_524 = (_argc512 > 6 ? _rest513[2] : V.Undef);
o_525 = (_argc512 > 7 ? _rest513[3] : V.Undef);
@base_526 = (_argc512 > 8 ? _rest513[4] : V.Undef);
lv_527 = (_argc512 > 9 ? _rest513[5] : V.Undef);
board_528 = (_argc512 > 10 ? _rest513[6] : V.Undef);
cx_529 = Call(cl_18, V.Undef, GetC(b_518, "x", ref _ic535[177]), x0_519, x1_521);
cy_530 = Call(cl_18, V.Undef, GetC(b_518, "y", ref _ic535[178]), y0_520, y1_522);
nx_531 = (ToNum(GetC(b_518, "x", ref _ic535[179])) - ToNum(cx_529));
ny_532 = (ToNum(GetC(b_518, "y", ref _ic535[180])) - ToNum(cy_530));
d_533 = Hypot(nx_531, ny_532);
if (Ge(((V)(d_533)), m_523)) {
return default;
}
if ((d_533 < 0.000001)) {
nx_531 = (-1D);
ny_532 = 0D;
SetC(b_518, "x", ((V)((ToNum(x0_519) - ToNum(m_523)))), ref _ic535[181]);
} else {
nx_531 = (nx_531 / d_533);
ny_532 = (ny_532 / d_533);
OpSetC(b_518, "x", 0, ((V)((nx_531 * (ToNum(m_523) - d_533)))), ref _ic535[182]);
OpSetC(b_518, "y", 0, ((V)((ny_532 * (ToNum(m_523) - d_533)))), ref _ic535[183]);
}
vn_534 = ((ToNum(GetC(b_518, "vx", ref _ic535[184])) * nx_531) + (ToNum(GetC(b_518, "vy", ref _ic535[185])) * ny_532));
if ((vn_534 >= 0D)) {
return default;
}
OpSetC(b_518, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_524)) * vn_534) * nx_531))), ref _ic535[186]);
OpSetC(b_518, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_524)) * vn_534) * ny_532))), ref _ic535[187]);
if (Truthy((board_528 is var _t536 && !Truthy(_t536) ? _t536 : ((nx_531 < (-0.7)) ? V.True : V.False)))) {
SetC(b_518, "free", ((V)(0.55)), ref _ic535[188]);
SetC(b_518, "vx", ((V)(Max(ToNum(GetC(b_518, "vx", ref _ic535[189])), (-75D)))), ref _ic535[190]);
}
if (GtN(GetC(b_518, "free", ref _ic535[191]), 0D)) {
SetC(b_518, "kx", ((V)(0D)), ref _ic535[192]);
} else {
SetC(b_518, "kx", ((V)((ToNum(GetC(b_518, "vx", ref _ic535[193])) - ToNum(@base_526)))), ref _ic535[194]);
}
SetC(o_525, "touched", (true ? V.True : V.False), ref _ic535[195]);
if (Truthy(board_528)) {
SetC(o_525, "board", (true ? V.True : V.False), ref _ic535[196]);
} else {
SetC(o_525, "rim", (true ? V.True : V.False), ref _ic535[197]);
}
if (!(Truthy(GetC(o_525, "scored", ref _ic535[198])))) {
if (!SEq(GetC(b_518, "lock", ref _ic535[199]), GetC(o_525, "i", ref _ic535[200]))) {
SetC(b_518, "lock", GetC(o_525, "i", ref _ic535[201]), ref _ic535[202]);
SetC(b_518, "lockT", ((V)(0D)), ref _ic535[203]);
}
if (Truthy((lv_527 is var _t537 && !Truthy(_t537) ? _t537 : (!(Truthy(GetC(o_525, "broke", ref _ic535[204]))) ? V.True : V.False)))) {
SetC(o_525, "broke", (true ? V.True : V.False), ref _ic535[205]);
Call(breakStreak_243, V.Undef);
}
}
if (Truthy((lv_527 is var _t538 && !Truthy(_t538) ? _t538 : (((-vn_534) > 50D) ? V.True : V.False)))) {
if (Truthy(board_528)) {
InvokeC(SFX_22, "thud", ref _mc539[14]);
} else {
InvokeC(SFX_22, "clang", ref _mc539[15]);
}
}
return default;
}, 11, "hit", false);
breakStreak_243 = Fn((V _self540, int _argc541, V _a543, V _a544, V _a545, V _a546, V[] _rest542) => {
MC[] _mc547 = _mc;
if (_self540.IsNullish) _self540 = GlobalV;
if ((!(Truthy(smooth_192)) && SEqN(mult_193, 1D))) {
return default;
}
if (GtN(mult_193, 1D)) {
InvokeC(SFX_22, "miss", ref _mc547[16]);
InvokeC(ctx_146, "toast", ref _mc547[17], ((V)("Double lost")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffb3c0")));
}
smooth_192 = ((V)(0D));
mult_193 = ((V)(1D));
Call(pill_238, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_244 = Fn((V _self548, int _argc549, V o_555, V _a552, V _a553, V _a554, V[] _rest550) => {
MC[] _mc578 = _mc;
IC[] _ic560 = _ic;
V smoothNow_556 = default;
V sx_557 = default;
double sy_558 = 0;
double got_559 = 0;
if (_self548.IsNullish) _self548 = GlobalV;
SetC(o_555, "sway", ((V)(1D)), ref _ic560[206]);
PostInc(ref made_194, 1D);
smoothNow_556 = (!(Truthy(GetC(o_555, "touched", ref _ic560[207]))) ? V.True : V.False);
sx_557 = Call(X_220, V.Undef, GetC(o_555, "x", ref _ic560[208]));
sy_558 = (ToNum(GetC(o_555, "y", ref _ic560[209])) * s_151);
if (Truthy(smoothNow_556)) {
double m_561 = 0;
PostInc(ref smooth_192, 1D);
m_561 = H562(ToNum(smooth_192));
if (Gt(((V)(m_561)), mult_193)) {
mult_193 = ((V)(m_561));
Call(GV("setTimeout", ref _ic560[210]), V.Undef, Fn((V _arrowThis577, int _argc571, V _a573, V _a574, V _a575, V _a576, V[] _rest572) => {
return Invoke(ctx_146, "toast", ((V)("Double coins!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_146, "toast", ref _mc578[18], ((V)((GtN(mult_193, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_192).S("/3").End()))), sx_557, ((V)((sy_558 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_146, "burst", sx_557, ((V)(sy_558)), ((V)("star")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)(110D)), ((V)(0.6)), ((V)(160D))));
}
got_559 = (COIN_36 * ToNum(mult_193));
coins_191 = Add(coins_191, ((V)(got_559)));
Call(spawnCoins_245, V.Undef, sx_557, ((V)(sy_558)), ((V)(got_559)));
InvokeC(SFX_22, "swish", ref _mc578[19]);
Call(GV("setTimeout", ref _ic560[213]), V.Undef, GetC(SFX_22, "score", ref _ic560[212]), ((V)(80D)));
Call(react_246, V.Undef, ((V)("cheer")), smoothNow_556);
if ((SEqN(GetC(o_555, "k", ref _ic560[214]), 1D) && !(Truthy(real_195)))) {
real_195 = ((V)(1D));
Call(GV("setTimeout", ref _ic560[215]), V.Undef, Fn((V _arrowThis593, int _argc587, V _a589, V _a590, V _a591, V _a592, V[] _rest588) => {
MC[] _mc594 = _mc;
return InvokeC(ctx_146, "toast", ref _mc594[21], ((V)("Real-size hoops now!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_194, bestRun_212)) {
bestRun_212 = made_194;
try {
InvokeC(GV("localStorage", ref _ic560[216]), "setItem", ref _mc578[22], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_194))));
} catch (System.Exception _ex595) {
V e_596 = default;
e_596 = Caught(_ex595);

}
}
if (Truthy(GetC(o_555, "gold", ref _ic560[217]))) {
Call(champion_249, V.Undef, o_555);
}
Call(pill_238, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_245 = Fn((V _self597, int _argc598, V sx_604, V sy_605, V val_606, V _a603, V[] _rest599) => {
MC[] _mc616 = _mc;
V tx_607 = default;
V ty_608 = default;
double n_609 = 0;
V left_610 = default;
if (_self597.IsNullish) _self597 = GlobalV;
{ Tup _t611 = CallT(pillXY_239, V.Undef).Listed();
tx_607 = _t611.Get(0);
ty_608 = _t611.Get(1);
}
n_609 = (GeN(val_606, 4D) ? 3D : 2D);
left_610 = val_606;
{
double i_612 = 0;
i_612 = 0D;
while (true) {
if (!((i_612 < n_609))) break;
V v_614 = default;
V g_615 = default;
v_614 = ((i_612 == (n_609 - 1D)) ? left_610 : ((V)(System.Math.Floor((ToNum(val_606) / n_609)))));
left_610 = ((V)((ToNum(left_610) - ToNum(v_614))));
g_615 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_181);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_615);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_615);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[40], _ln[40], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_615);
PushC(fly_216, ref _mc616[23], Lit(ref _sh[41], _ln[41], g_615, Add(sx_604, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_605, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_607, ty_608, ((V)(((-i_612) * 0.08))), ((V)(0.62)), v_614));
i_612++;
}
}
return default;
}, 3, "spawnCoins", false);
react_246 = Fn((V _self617, int _argc618, V st_624, V big_625, V _a622, V _a623, V[] _rest619) => {
IC[] _ic626 = _ic;
if (_self617.IsNullish) _self617 = GlobalV;
SetC(kid_206, "st", st_624, ref _ic626[218]);
SetC(kid_206, "t", ((V)(0D)), ref _ic626[219]);
SetC(kid_206, "big", (!(!(Truthy(big_625))) ? V.True : V.False), ref _ic626[220]);
return default;
}, 2, "react", false);
finish_247 = Fn((V _self627, int _argc628, V title_634, V sub_635, V delay_636, V _a633, V[] _rest629) => {
MC[] _mc637 = _mc;
if (_self627.IsNullish) _self627 = GlobalV;
settled_215 = (true ? V.True : V.False);
InvokeC(ctx_146, "setScore", ref _mc637[24], coins_191);
InvokeC(ctx_146, "finish", ref _mc637[25], Lit(ref _sh[42], _ln[42], title_634, sub_635, delay_636));
return default;
}, 3, "finish", false);
die_248 = Fn((V _self638, int _argc639, V o_645, V why_646, V _a643, V _a644, V[] _rest640) => {
MC[] _mc648 = _mc;
IC[] _ic647 = _ic;
if (_self638.IsNullish) _self638 = GlobalV;
if (Truthy(dead_197)) {
return default;
}
dead_197 = SetC(b_187, "dead", (true ? V.True : V.False), ref _ic647[221]);
phase_188 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _mc648[26]);
Invoke(ctx_146, "toast", why_646, ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_246, V.Undef, ((V)("sad")));
InvokeC(ctx_146, "hint", ref _mc648[27], ((V)("")));
Call(finish_247, V.Undef, why_646, ((V)(JsStrBuf.Begin().V(made_194).S((SEqN(made_194, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_212).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_249 = Fn((V _self649, int _argc650, V o_656, V _a653, V _a654, V _a655, V[] _rest651) => {
MC[] _mc658 = _mc;
IC[] _ic657 = _ic;
if (_self649.IsNullish) _self649 = GlobalV;
won_198 = (true ? V.True : V.False);
SetC(b_187, "dead", (true ? V.True : V.False), ref _ic657[222]);
phase_188 = ((V)("over"));
crown_211 = (true ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic657[223]), "setItem", ref _mc658[28], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex659) {
V e_660 = default;
e_660 = Caught(_ex659);

}
coins_191 = Add(coins_191, ((V)(999D)));
Call(spawnCoins_245, V.Undef, Call(X_220, V.Undef, GetC(o_656, "x", ref _ic657[224])), ((V)((ToNum(GetC(o_656, "y", ref _ic657[225])) * s_151))), ((V)(999D)));
{
double i_661 = 0;
i_661 = 0D;
while (true) {
if (!((i_661 < 5D))) break;
Call(GV("setTimeout", ref _ic657[226]), V.Undef, Fn((V _arrowThis676, int _argc670, V _a672, V _a673, V _a674, V _a675, V[] _rest671) => {
return Invoke(ctx_146, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_149)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_150)))), ((V)("confetti")), ((V)(30D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(1.4))));
}, 0, "", true), ((V)((300D + (i_661 * 320D)))));
i_661++;
}
}
Call(react_246, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _mc658[29]);
Call(GV("setTimeout", ref _ic657[229]), V.Undef, GetC(SFX_22, "win", ref _ic657[228]), ((V)(700D)));
Call(GV("setTimeout", ref _ic657[230]), V.Undef, Fn((V _arrowThis690, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
return Invoke(ctx_146, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_247, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_251 = Fn((V _self691, int _argc692, V dt_698, V _a695, V _a696, V _a697, V[] _rest693) => {
MC[] _mc710 = _mc;
IC[] _ic711 = _ic;
V w_699 = default;
V T1_700 = default;
V T2_701 = default;
V T3_702 = default;
Tup chest_703 = default;
Tup up_704 = default;
if (_self691.IsNullish) _self691 = GlobalV;
if (SEqS(phase_188, "dribble")) {
V top_705 = default;
double bot_706 = 0;
double u_707 = 0;
double d_708 = 0;
top_705 = CallT(rigAt_250, V.Undef, ((V)(0D)), ((V)(60D))).Get(1);
bot_706 = (GROUND_24 - RB_25);
u_707 = ((ToNum(t_200) % 0.5) / 0.5);
d_708 = System.Math.Abs(((2D * u_707) - 1D));
if (Truthy((((LtN(dribU_209, 0.5) && (u_707 >= 0.5)) ? V.True : V.False) is var _t709 && !Truthy(_t709) ? _t709 : live_210))) {
InvokeC(SFX_22, "thud", ref _mc710[30]);
}
dribU_209 = ((V)(u_707));
SetC(b_187, "y", ((V)((bot_706 - (((bot_706 - ToNum(top_705)) * d_708) * (2D - d_708))))), ref _ic711[231]);
SetC(b_187, "x", CallT(rigAt_250, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic711[232]);
OpSetC(b_187, "rot", 0, ((V)((ToNum(dt_698) * 2D))), ref _ic711[233]);
return default;
}
w_699 = wind_207;
{ V _t712 = WIND_37;
{ V _t713 = ListOf(_t712);
{ V _t714 = GetIdx(_t713, 0D);
T1_700 = _t714; }
{ V _t715 = GetIdx(_t713, 1D);
T2_701 = _t715; }
{ V _t716 = GetIdx(_t713, 2D);
T3_702 = _t716; }
} }
chest_703 = CallT(rigAt_250, V.Undef, ((V)(50D)), ((V)(70D)));
up_704 = CallT(rigAt_250, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_699, "t", 0, dt_698, ref _ic711[234]);
if (Lt(GetC(w_699, "t", ref _ic711[235]), T1_700)) {
V p_717 = default;
p_717 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_699, "t", ref _ic711[236])) / ToNum(T1_700)))));
SetC(b_187, "x", Call(lerp_19, V.Undef, GetC(w_699, "x", ref _ic711[237]), chest_703.Get(0), p_717), ref _ic711[238]);
SetC(b_187, "y", Call(lerp_19, V.Undef, GetC(w_699, "y", ref _ic711[239]), chest_703.Get(1), p_717), ref _ic711[240]);
} else {
if (Lt(GetC(w_699, "t", ref _ic711[241]), T2_701)) {
SetC(b_187, "x", chest_703.Get(0), ref _ic711[242]);
SetC(b_187, "y", Add(chest_703.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_699, "t", ref _ic711[243])) - ToNum(T1_700)) / (ToNum(T2_701) - ToNum(T1_700))))))))))), ref _ic711[244]);
} else {
double p_718 = 0;
p_718 = Pow(Min(1D, ((ToNum(GetC(w_699, "t", ref _ic711[245])) - ToNum(T2_701)) / (ToNum(T3_702) - ToNum(T2_701)))), 1.6);
SetC(b_187, "x", Add(chest_703.Get(0), ((V)((14D * p_718)))), ref _ic711[246]);
SetC(b_187, "y", Call(lerp_19, V.Undef, Add(chest_703.Get(1), ((V)(2D))), up_704.Get(1), ((V)(p_718))), ref _ic711[247]);
}
}
OpSetC(b_187, "rot", 0, ((V)((ToNum(dt_698) * 1.5))), ref _ic711[248]);
if (Ge(GetC(w_699, "t", ref _ic711[249]), T3_702)) {
SetC(b_187, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_187, "y", ref _ic711[250])) - 150D))))))), ref _ic711[251]);
SetC(b_187, "kx", ((V)(0D)), ref _ic711[252]);
SetC(b_187, "vx", spd_208, ref _ic711[253]);
phase_188 = ((V)("throw"));
SetC(kid_206, "st", ((V)("throw")), ref _ic711[254]);
SetC(kid_206, "t", ((V)(0D)), ref _ic711[255]);
InvokeC(SFX_22, "whoosh", ref _mc710[31]);
InvokeC(ctx_146, "hint", ref _mc710[32], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_253 = Fn((V _self719, int _argc720, V dt_726, V _a723, V _a724, V _a725, V[] _rest721) => {
IC[] _ic729 = _ic;
V k_727 = default;
V o_728 = default;
if (_self719.IsNullish) _self719 = GlobalV;
k_727 = kid_206;
OpSetC(k_727, "t", 0, dt_726, ref _ic729[256]);
o_728 = Call(target_219, V.Undef);
if ((SEqS(GetC(k_727, "st", ref _ic729[257]), "throw") && GtN(GetC(k_727, "t", ref _ic729[258]), 0.45))) {
SetC(k_727, "st", ((V)("run")), ref _ic729[259]);
SetC(k_727, "t", ((V)(0D)), ref _ic729[260]);
}
if ((SEqS(GetC(k_727, "st", ref _ic729[261]), "cheer") && GtN(GetC(k_727, "t", ref _ic729[262]), 0.75))) {
SetC(k_727, "st", ((V)("run")), ref _ic729[263]);
SetC(k_727, "t", ((V)(0D)), ref _ic729[264]);
}
SetC(k_727, "run", ((V)(0D)), ref _ic729[265]);
if (Truthy((((SEqS(GetC(k_727, "st", ref _ic729[266]), "run") || SEqS(GetC(k_727, "st", ref _ic729[267]), "watch")) ? V.True : V.False) is var _t730 && !Truthy(_t730) ? _t730 : o_728))) {
double dx_731 = 0;
dx_731 = (ToNum(Call(spotX_252, V.Undef, o_728)) - ToNum(GetC(k_727, "x", ref _ic729[268])));
if ((System.Math.Abs(dx_731) > 3D)) {
double v_732 = 0;
if (SEqS(GetC(k_727, "st", ref _ic729[269]), "watch")) {
SetC(k_727, "st", ((V)("run")), ref _ic729[270]);
SetC(k_727, "t", ((V)(0D)), ref _ic729[271]);
}
v_732 = Min(330D, (60D + (System.Math.Abs(dx_731) * 4D)));
OpSetC(k_727, "x", 0, ((V)((Sign(dx_731) * Min(System.Math.Abs(dx_731), (v_732 * ToNum(dt_726)))))), ref _ic729[272]);
SetC(k_727, "dir", ((V)(Sign(dx_731))), ref _ic729[273]);
OpSetC(k_727, "ph", 0, ((V)((ToNum(dt_726) * 15D))), ref _ic729[274]);
SetC(k_727, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_727, "ph", ref _ic729[275])))) * 7D))), ref _ic729[276]);
SetC(k_727, "run", ((V)(Min(1D, (v_732 / 200D)))), ref _ic729[277]);
} else {
SetC(k_727, "st", ((V)("watch")), ref _ic729[278]);
SetC(k_727, "hop", ((V)(Max(0D, (ToNum(GetC(k_727, "hop", ref _ic729[279])) - (ToNum(dt_726) * 60D))))), ref _ic729[280]);
}
}
if (SEqS(GetC(k_727, "st", ref _ic729[281]), "cheer")) {
SetC(k_727, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_727, "t", ref _ic729[282])) / 0.45))))) * (Truthy(GetC(k_727, "big", ref _ic729[283])) ? 22D : 13D)))), ref _ic729[284]);
}
if (SEqS(GetC(k_727, "st", ref _ic729[285]), "champ")) {
SetC(k_727, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_727, "t", ref _ic729[286])) * 6D))) * 12D))), ref _ic729[287]);
}
if ((((SEqS(GetC(k_727, "st", ref _ic729[288]), "sad") || SEqS(GetC(k_727, "st", ref _ic729[289]), "dribble")) || SEqS(GetC(k_727, "st", ref _ic729[290]), "windup")) || SEqS(GetC(k_727, "st", ref _ic729[291]), "throw"))) {
SetC(k_727, "hop", ((V)(Max(0D, (ToNum(GetC(k_727, "hop", ref _ic729[292])) - (ToNum(dt_726) * 60D))))), ref _ic729[293]);
}
return default;
}, 1, "updKid", false);
poseKid_254 = Fn((V _self733, int _argc734, V dt_740, V _a737, V _a738, V _a739, V[] _rest735) => {
MC[] _mc775 = _mc;
IC[] _ic752 = _ic;
V k_741 = default;
V st_742 = default;
V tt_743 = default;
V T1_744 = default;
V T2_745 = default;
V T3_746 = default;
V E_747 = default;
double dx_748 = 0;
double dy_749 = 0;
double el_750 = 0;
V yaw_751 = default;
if (_self733.IsNullish) _self733 = GlobalV;
k_741 = kid_206;
st_742 = GetC(k_741, "st", ref _ic752[294]);
tt_743 = GetC(k_741, "t", ref _ic752[295]);
{ V _t753 = WIND_37;
{ V _t754 = ListOf(_t753);
{ V _t755 = GetIdx(_t754, 0D);
T1_744 = _t755; }
{ V _t756 = GetIdx(_t754, 1D);
T2_745 = _t756; }
{ V _t757 = GetIdx(_t754, 2D);
T3_746 = _t757; }
} }
E_747 = Lit(ref _sh[45], _ln[45], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_748 = (ToNum(GetC(b_187, "x", ref _ic752[296])) - ToNum(GetC(k_741, "x", ref _ic752[297])));
dy_749 = (((GROUND_24 - ToNum(GetC(k_741, "hop", ref _ic752[298]))) - (46D * RU_34)) - ToNum(GetC(b_187, "y", ref _ic752[299])));
el_750 = FdLibm.Atan2(dy_749, Max(24D, System.Math.Abs(dx_748)));
SetC(E_747, "pitch", Call(cl_18, V.Undef, ((V)((el_750 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ref _ic752[300]);
SetC(E_747, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_750 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), ref _ic752[301]);
SetC(E_747, "lx", Call(cl_18, V.Undef, ((V)((dx_748 / 90D))), ((V)((-1D))), ((V)(1D))), ref _ic752[302]);
yaw_751 = Call(cl_18, V.Undef, ((V)((10D + (dx_748 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_742, "dribble")) {
double u_758 = 0;
double d_759 = 0;
u_758 = ((ToNum(t_200) % 0.5) / 0.5);
d_759 = System.Math.Abs(((2D * u_758) - 1D));
SetC(E_747, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_759 * d_759)))), ref _ic752[303]);
SetC(E_747, "armL", ((V)(32D)), ref _ic752[304]);
SetC(E_747, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_200) * System.Math.PI) * 4D))))), ref _ic752[305]);
SetC(E_747, "pitch", ((V)((-0.3))), ref _ic752[306]);
SetC(E_747, "ly", ((V)(0.5)), ref _ic752[307]);
yaw_751 = ((V)(16D));
} else {
if (SEqS(st_742, "windup")) {
V wt_760 = default;
wt_760 = (Truthy(wind_207) ? GetC(wind_207, "t", ref _ic752[308]) : ((V)(0D)));
yaw_751 = ((V)(6D));
if (Lt(wt_760, T1_744)) {
V a_761 = default;
a_761 = Call(SM_20, V.Undef, ((V)((ToNum(wt_760) / ToNum(T1_744)))));
SetC(E_747, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_761), ref _ic752[309]);
SetC(E_747, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_761), ref _ic752[310]);
SetC(E_747, "sq", ((V)((0.08 * ToNum(a_761)))), ref _ic752[311]);
} else {
if (Lt(wt_760, T2_745)) {
SetC(E_747, "armL", SetC(E_747, "armR", ((V)(112D)), ref _ic752[312]), ref _ic752[313]);
SetC(E_747, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_760) - ToNum(T1_744)) / (ToNum(T2_745) - ToNum(T1_744))))))))))), ref _ic752[314]);
SetC(E_747, "pitch", ((V)((-0.2))), ref _ic752[315]);
SetC(E_747, "ly", ((V)(0.4)), ref _ic752[316]);
} else {
double c_762 = 0;
c_762 = Min(1D, ((ToNum(wt_760) - ToNum(T2_745)) / (ToNum(T3_746) - ToNum(T2_745))));
SetC(E_747, "armL", SetC(E_747, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_762))), ref _ic752[317]), ref _ic752[318]);
SetC(E_747, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_762))), ref _ic752[319]);
SetC(E_747, "lean", ((V)((6D * c_762))), ref _ic752[320]);
SetC(E_747, "lift", ((V)((4D * c_762))), ref _ic752[321]);
SetC(E_747, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_762))), ref _ic752[322]);
SetC(E_747, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_762))), ref _ic752[323]);
}
}
} else {
if (SEqS(st_742, "throw")) {
V a_763 = default;
V d_764 = default;
a_763 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_743) / 0.12)))));
d_764 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_743) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
SetC(E_747, "armL", SetC(E_747, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_763), ((V)(40D)), d_764), ref _ic752[324]), ref _ic752[325]);
SetC(E_747, "sq", ((V)((((-0.12) * (1D - (ToNum(a_763) * 0.6))) * (1D - ToNum(d_764))))), ref _ic752[326]);
yaw_751 = ((V)(6D));
} else {
if (SEqS(st_742, "run")) {
yaw_751 = ((V)((72D * ToNum(GetC(k_741, "dir", ref _ic752[327])))));
SetC(E_747, "sq", ((V)((LtN(GetC(k_741, "hop", ref _ic752[328]), 1.5) ? 0.06 : (-0.03)))), ref _ic752[329]);
SetC(E_747, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_741, "ph", ref _ic752[330]))) * 30D)))), ref _ic752[331]);
SetC(E_747, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_741, "ph", ref _ic752[332]))) * 30D)))), ref _ic752[333]);
} else {
if (SEqS(st_742, "watch")) {
V o_765 = default;
V near_766 = default;
o_765 = Call(target_219, V.Undef);
near_766 = (((o_765 is var _t767 && !Truthy(_t767) ? _t767 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_187, "x", ref _ic752[334])) - ToNum(GetC(o_765, "x", ref _ic752[335])))))), Add(GetC(o_765, "RR", ref _ic752[336]), ((V)(40D)))) ? V.True : V.False)) is var _t768 && !Truthy(_t768) ? _t768 : (GtN(GetC(b_187, "y", ref _ic752[337]), (ToNum(GetC(o_765, "y", ref _ic752[338])) - 60D)) ? V.True : V.False)) is var _t769 && !Truthy(_t769) ? _t769 : (Lt(GetC(b_187, "y", ref _ic752[339]), Add(GetC(o_765, "y", ref _ic752[340]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_766 is var _t770 && !Truthy(_t770) ? _t770 : (!(Truthy(dead_197)) ? V.True : V.False)))) {
Object_assign(E_747, Lit(ref _sh[46], _ln[46], ((V)(118D)), ((V)(118D)), ((V)(1D)), ((V)(0.35))));
}
} else {
if ((SEqS(st_742, "cheer") || SEqS(st_742, "champ"))) {
double wv_771 = 0;
wv_771 = (FdLibm.Sin((ToNum(t_200) * 20D)) * 14D);
Object_assign(E_747, Lit(ref _sh[47], _ln[47], ((V)((150D + wv_771))), ((V)((150D - wv_771))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(0D))));
yaw_751 = ((V)(0D));
if (Truthy(((SEqS(st_742, "cheer") ? V.True : V.False) is var _t772 && !Truthy(_t772) ? _t772 : GetC(k_741, "big", ref _ic752[341])))) {
yaw_751 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_743) / 0.5)))))))));
}
if (SEqS(st_742, "champ")) {
double f_773 = 0;
f_773 = ((ToNum(tt_743) % 1.2) / 0.6);
yaw_751 = ((V)(((f_773 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_773))))) : 0D)));
}
} else {
if (SEqS(st_742, "sad")) {
double w_774 = 0;
w_774 = FdLibm.Sin((((ToNum(tt_743) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_747, Lit(ref _sh[48], _ln[48], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)((-18D))), ((V)((-18D))), ((V)(12D)), ((V)(12D)), ((V)((2.4 * w_774))), ((V)((3D * w_774)))));
yaw_751 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_185, "pose", ref _mc775[33], E_747);
if (Truthy(GetC(k_741, "run", ref _ic752[342]))) {
InvokeC(me_185, "walk", ref _mc775[34], ((V)((ToNum(dt_740) * 1000D))), GetC(k_741, "run", ref _ic752[343]), ((V)(0D)));
}
InvokeC(me_185, "yaw", ref _mc775[35], yaw_751);
return default;
}, 1, "poseKid", false);
view_255 = Fn((V _self776, int _argc777, V dt_783, V _a780, V _a781, V _a782, V[] _rest778) => {
MC[] _mc799 = _mc;
IC[] _ic798 = _ic;
V lo_784 = default;
V inside_785 = default;
V slot_786 = default;
V kq_787 = default;
double sq_788 = 0;
V bx_789 = default;
V by_790 = default;
V sc_791 = default;
V hg_792 = default;
JsStrBuf d_793 = null;
V kx_794 = default;
double ky_795 = 0;
if (_self776.IsNullish) _self776 = GlobalV;
{
foreach (V _k796 in new JsIter(rows_157)) {
V w_797 = default;
w_797 = _k796;
InvokeC(YG_16, "set", ref _mc799[36], GetC(w_797, "g", ref _ic798[344]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_189) * s_151) * ToNum(GetC(w_797, "k", ref _ic798[345]))) % ToNum(GetC(w_797, "tw", ref _ic798[346]))))), GetC(w_797, "tw", ref _ic798[347])))) % ToNum(GetC(w_797, "tw", ref _ic798[348]))))))).S(" 0)").End())));
}
}
{
foreach (V _k800 in new JsIter(hoops_190)) {
V o_801 = default;
o_801 = _k800;
V tr_802 = default;
tr_802 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_220, V.Undef, GetC(o_801, "x", ref _ic798[349])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_151)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc799[37], GetC(o_801, "gB", ref _ic798[350]), ((V)("transform")), tr_802);
InvokeC(YG_16, "set", ref _mc799[38], GetC(o_801, "gF", ref _ic798[351]), ((V)("transform")), tr_802);
if (!SEq(GetC(o_801, "sway", ref _ic798[352]), GetC(o_801, "netSw", ref _ic798[353]))) {
SetC(o_801, "netSw", GetC(o_801, "sway", ref _ic798[354]), ref _ic798[355]);
InvokeC(GetC(o_801, "net", ref _ic798[356]), "setAttribute", ref _mc799[39], ((V)("d")), Call(netD_236, V.Undef, o_801));
}
}
}
lo_784 = (((GeN(GetC(b_187, "lock", ref _ic798[357]), 0D) && !(Truthy(dead_197))) ? V.True : V.False) is var _t812 && !Truthy(_t812) ? _t812 : InvokeC(hoops_190, "find", ref _mc799[40], Fn((V _arrowThis810, int _argc803, V o_809, V _a806, V _a807, V _a808, V[] _rest804) => {
IC[] _ic811 = _ic;
return (SEq(GetC(o_809, "i", ref _ic811[358]), GetC(b_187, "lock", ref _ic811[359])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_784)) {
InvokeC(YG_16, "set", ref _mc799[41], glow_173, ((V)("cx")), Call(r2_21, V.Undef, Call(X_220, V.Undef, GetC(lo_784, "x", ref _ic798[360]))));
InvokeC(YG_16, "set", ref _mc799[42], glow_173, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_784, "y", ref _ic798[361])) * s_151)))));
InvokeC(YG_16, "set", ref _mc799[43], glow_173, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_784, "RR", ref _ic798[362])) * s_151)))));
InvokeC(YG_16, "set", ref _mc799[44], glow_173, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_784, "RR", ref _ic798[363])) * s_151) * 0.24)))));
InvokeC(YG_16, "set", ref _mc799[45], glow_173, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_784, "RR", ref _ic798[364])) * s_151) * 0.34)))));
InvokeC(YG_16, "set", ref _mc799[46], glow_173, ((V)("stroke")), ((V)((((ToNum(t_200) - ToNum(denyT_204)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _mc799[47], glow_173, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _mc799[48], glow_173, ((V)("opacity")), ((V)(0D)));
}
inside_785 = InvokeC(hoops_190, "some", ref _mc799[49], Fn((V _arrowThis820, int _argc813, V o_819, V _a816, V _a817, V _a818, V[] _rest814) => {
IC[] _ic821 = _ic;
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_187, "x", ref _ic821[365])) - ToNum(GetC(o_819, "x", ref _ic821[366])))))), GetC(o_819, "RR", ref _ic821[367])) && GtN(GetC(b_187, "y", ref _ic821[368]), (ToNum(GetC(o_819, "y", ref _ic821[369])) - RB_25))) && Lt(GetC(b_187, "y", ref _ic821[370]), Add(GetC(o_819, "y", ref _ic821[371]), ((V)((ToNum(GetC(o_819, "RR", ref _ic821[372])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_786 = (Truthy(inside_785) ? slotA_177 : slotB_179);
if (!SEq(ballIn_213, slot_786)) {
ballIn_213 = slot_786;
InvokeC(slot_786, "appendChild", ref _mc799[50], ballB_182);
InvokeC(slot_786, "appendChild", ref _mc799[51], ballS_183);
}
kq_787 = Call(cl_18, V.Undef, ((V)(((ToNum(t_200) - ToNum(flapT_203)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_788 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_787) * System.Math.PI))));
bx_789 = Call(r2_21, V.Undef, Call(X_220, V.Undef, GetC(b_187, "x", ref _ic798[373])));
by_790 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_187, "y", ref _ic798[374])) * s_151))));
sc_791 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((1D / System.Math.Sqrt(sq_788)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(sq_788)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc799[52], ballB_182, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_789).S(" ").V(by_790).S(")").V(sc_791).End())));
InvokeC(YG_16, "set", ref _mc799[53], ballS_183, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_789).S(" ").V(by_790).S(")").V(sc_791).S(" rotate(").N(Round(((ToNum(GetC(b_187, "rot", ref _ic798[375])) * 57.3) % 360D))).S(")").End())));
hg_792 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_187, "y", ref _ic798[376]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _mc799[54], shB_175, ((V)("cx")), bx_789);
InvokeC(YG_16, "set", ref _mc799[55], shB_175, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 2D)))));
InvokeC(YG_16, "set", ref _mc799[56], shB_175, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((RB_25 * s_151) * ToNum(hg_792))))));
InvokeC(YG_16, "set", ref _mc799[57], shB_175, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_792))))));
d_793 = new JsStrBuf("");
if (((SEqS(phase_188, "play") || SEqS(phase_188, "throw")) || SEqS(phase_188, "over"))) {
InvokeC(trail_201, "forEach", ref _mc799[58], Fn((V _arrowThis834, int _argc822, V _a824, V i_828, V _a826, V _a827, V[] _rest823) => {
V r_835 = default;
V x_831 = default;
V y_833 = default;
{ V _t829 = ListOf(_a824);
{ V _t830 = GetIdx(_t829, 0D);
x_831 = _t830; }
{ V _t832 = GetIdx(_t829, 1D);
y_833 = _t832; }
}
r_835 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_828)) / ToNum(GetLen(trail_201)))))));
d_793.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_220, V.Undef, x_831)) - ToNum(r_835)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_833) * s_151))))).S("a").V(r_835).S(" ").V(r_835).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_835)))))).S(" 0a").V(r_835).S(" ").V(r_835).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_835)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _mc799[59], trailP_176, ((V)("d")), (((V)(d_793.Str)) is var _t836 && Truthy(_t836) ? _t836 : ((V)("M0 0"))));
kx_794 = Call(X_220, V.Undef, GetC(kid_206, "x", ref _ic798[377]));
ky_795 = ((GROUND_24 - ToNum(GetC(kid_206, "hop", ref _ic798[378]))) * s_151);
InvokeC(me_185, "set", ref _mc799[60], kx_794, ((V)(ky_795)), ((V)(((100D * RU_34) * s_151))));
Call(poseKid_254, V.Undef, dt_783);
InvokeC(YG_16, "set", ref _mc799[61], shK_174, ((V)("cx")), Call(r2_21, V.Undef, kx_794));
InvokeC(YG_16, "set", ref _mc799[62], shK_174, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 1D)))));
InvokeC(YG_16, "set", ref _mc799[63], shK_174, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_151) * (1D - (ToNum(GetC(kid_206, "hop", ref _ic798[379])) / 60D)))))));
if (Truthy((crown_211 is var _t837 && Truthy(_t837) ? _t837 : (SEqS(GetC(kid_206, "st", ref _ic798[380]), "champ") ? V.True : V.False)))) {
V tw_838 = default;
double sz_839 = 0;
V cx_840 = default;
double cy_841 = 0;
tw_838 = (GetC(me_185, "I", ref _ic798[381]) is var _t842 && !Truthy(_t842) ? _t842 : GetC(GetC(me_185, "I", ref _ic798[382]), "topW", ref _ic798[383]));
sz_839 = ((100D * RU_34) * s_151);
cx_840 = (Truthy(tw_838) ? ((V)(((ToNum(kx_794) - (sz_839 / 2D)) + ((ToNum(GetI(tw_838, 0)) / 100D) * sz_839)))) : kx_794);
cy_841 = (Truthy(tw_838) ? ((ky_795 - (sz_839 * 0.93)) + ((ToNum(GetI(tw_838, 1)) / 100D) * sz_839)) : (ky_795 - (sz_839 * 0.62)));
InvokeC(YG_16, "set", ref _mc799[64], crownG_180, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc799[65], crownG_180, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_840)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_841 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_151 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _mc799[66], crownG_180, ((V)("visibility")), ((V)("hidden")));
}
{
double i_843 = 0;
i_843 = (ToNum(GetLen(fly_216)) - 1D);
while (true) {
if (!((i_843 >= 0D))) break;
V p_845 = default;
V q_846 = default;
V x_847 = default;
double y_848 = 0;
double k_849 = 0;
double w_850 = 0;
p_845 = GetIdx(fly_216, i_843);
OpSetC(p_845, "t", 0, dt_783, ref _ic798[384]);
if (LtN(GetC(p_845, "t", ref _ic798[385]), 0D)) {
InvokeC(GetC(p_845, "g", ref _ic798[386]), "setAttribute", ref _mc799[67], ((V)("visibility")), ((V)("hidden")));
goto _cont844;
}
if (Ge(GetC(p_845, "t", ref _ic798[387]), GetC(p_845, "d", ref _ic798[388]))) {
InvokeC(GetC(p_845, "g", ref _ic798[389]), "remove", ref _mc799[68]);
InvokeC(fly_216, "splice", ref _mc799[69], ((V)(i_843)), ((V)(1D)));
if (!(Truthy(settled_215))) {
InvokeC(ctx_146, "add", ref _mc799[70], GetC(p_845, "v", ref _ic798[390]));
}
InvokeC(SFX_22, "pop", ref _mc799[71]);
goto _cont844;
}
q_846 = InvokeC(GetC(YG_16, "ease", ref _ic798[393]), "io", ref _mc799[72], ((V)((ToNum(GetC(p_845, "t", ref _ic798[391])) / ToNum(GetC(p_845, "d", ref _ic798[392]))))));
x_847 = Call(lerp_19, V.Undef, GetC(p_845, "sx", ref _ic798[394]), GetC(p_845, "tx", ref _ic798[395]), q_846);
y_848 = (ToNum(Call(lerp_19, V.Undef, GetC(p_845, "sy", ref _ic798[396]), GetC(p_845, "ty", ref _ic798[397]), q_846)) - (FdLibm.Sin((System.Math.PI * ToNum(q_846))) * 70D));
k_849 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_846)))));
w_850 = FdLibm.Cos((ToNum(GetC(p_845, "t", ref _ic798[398])) * 14D));
InvokeC(GetC(p_845, "g", ref _ic798[399]), "setAttribute", ref _mc799[73], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_845, "g", ref _ic798[400]), "setAttribute", ref _mc799[74], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_847)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_848)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_849 * Max(0.15, System.Math.Abs(w_850))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_849)))).S(")").End())));
_cont844: ;
i_843--;
}
}
return default;
}, 1, "view", false);
reset_256 = Fn((V _self851, int _argc852, V _a854, V _a855, V _a856, V _a857, V[] _rest853) => {
MC[] _mc858 = _mc;
if (_self851.IsNullish) _self851 = GlobalV;
if (Truthy(hoops_190)) {
InvokeC(hoops_190, "forEach", ref _mc858[75], dropHoop_237);
}
InvokeC(fly_216, "forEach", ref _mc858[77], Fn((V _arrowThis866, int _argc859, V p_865, V _a862, V _a863, V _a864, V[] _rest860) => {
MC[] _mc868 = _mc;
IC[] _ic867 = _ic;
return InvokeC(GetC(p_865, "g", ref _ic867[401]), "remove", ref _mc868[76]);
}, 1, "", true));
fly_216 = Arr();
b_187 = Lit(ref _sh[49], _ln[49], ((V)((KX_33 + 36D))), ((V)((GROUND_24 - 32D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), (false ? V.True : V.False));
phase_188 = ((V)("dribble"));
hoops_190 = Arr();
coins_191 = ((V)(0D));
smooth_192 = ((V)(0D));
mult_193 = ((V)(1D));
made_194 = ((V)(0D));
real_195 = ((V)((GeN(start0_186, REAL_28) ? 1D : 0D)));
facing_196 = ((V)((GeN(start0_186, FACE_29) ? 1D : 0D)));
dead_197 = (false ? V.True : V.False);
won_198 = (false ? V.True : V.False);
tapped_199 = (false ? V.True : V.False);
settled_215 = (false ? V.True : V.False);
t_200 = ((V)(0D));
trail_201 = Arr();
trailT_202 = ((V)(0D));
flapT_203 = ((V)((-9D)));
denyT_204 = ((V)((-9D)));
told_205 = ((V)((-1D)));
dribU_209 = ((V)(0D));
wind_207 = V.Null;
kid_206 = Lit(ref _sh[50], _ln[50], ((V)(KX_33)), ((V)(0D)), ((V)("dribble")), ((V)(0D)), ((V)(0D)), (false ? V.True : V.False), ((V)(1D)), ((V)(0D)));
PushC(hoops_190, ref _mc858[78], Call(nextHoop_222, V.Undef, V.Null));
{
double i_869 = 0;
i_869 = 0D;
while (true) {
if (!((i_869 < 3D))) break;
Call(more_223, V.Undef);
i_869++;
}
}
spd_208 = Call(speedFor_240, V.Undef, GetI(hoops_190, 0));
cam_189 = ((V)(((KX_33 + 14D) - (LW_152 * LEAD_153))));
ballIn_213 = V.Null;
Call(view_255, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_257 = Fn((V _self871, int _argc872, V _a874, V _a875, V _a876, V _a877, V[] _rest873) => {
MC[] _mc881 = _mc;
IC[] _ic878 = _ic;
if (_self871.IsNullish) _self871 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_146, "playing", ref _ic878[402]))) ? V.True : V.False) is var _t879 && Truthy(_t879) ? _t879 : dead_197) is var _t880 && Truthy(_t880) ? _t880 : won_198))) {
return default;
}
if (SEqS(phase_188, "dribble")) {
phase_188 = ((V)("windup"));
SetC(kid_206, "st", ((V)("windup")), ref _ic878[403]);
SetC(kid_206, "t", ((V)(0D)), ref _ic878[404]);
wind_207 = Lit(ref _sh[51], _ln[51], GetC(b_187, "x", ref _ic878[405]), GetC(b_187, "y", ref _ic878[406]), ((V)(0D)));
return default;
}
if (!SEqS(phase_188, "play")) {
return default;
}
if (GeN(GetC(b_187, "lock", ref _ic878[407]), 0D)) {
denyT_204 = t_200;
if (!SEq(told_205, GetC(b_187, "lock", ref _ic878[408]))) {
told_205 = GetC(b_187, "lock", ref _ic878[409]);
InvokeC(ctx_146, "toast", ref _mc881[79], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_220, V.Undef, GetC(b_187, "x", ref _ic878[410])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_187, "y", ref _ic878[411])) - 40D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_199))) {
InvokeC(ctx_146, "hint", ref _mc881[80], ((V)("")));
}
tapped_199 = (true ? V.True : V.False);
SetC(b_187, "vy", ((V)((-KICK_32))), ref _ic878[412]);
flapT_203 = t_200;
InvokeC(SFX_22, "tap", ref _mc881[81]);
return default;
}, 0, "down", false);
{ V _t882 = ctx_146;
if (_t882.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t882));
{ V _t883 = Get(_t882, "bg");
bg_147 = _t883; }
{ V _t884 = Get(_t882, "fg");
fg_148 = _t884; }
{ V _t885 = Get(_t882, "W");
W_149 = _t885; }
{ V _t886 = Get(_t882, "H");
H_150 = _t886; } }
s_151 = (ToNum(H_150) / 300D);
LW_152 = (ToNum(W_149) / s_151);
LEAD_153 = 0.24;
HZ_154 = 236D;
CY_155 = 312D;
df_156 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_147);
SetC(df_156, "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>").S("<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>").S("<linearGradient id=\"dkSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"dkSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"dkPane\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>").S("<linearGradient id=\"dkGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").End())), ref _ic887[413]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[52], _ln[52], ((V)((-20D))), ((V)((-20D))), Add(W_149, ((V)(40D))), ((V)((HZ_154 + 40D))), ((V)("url(#dkSky)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[53], _ln[53], ((V)(470D)), ((V)(64D)), ((V)(130D)), ((V)("url(#dkSun)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[54], _ln[54], ((V)(470D)), ((V)(64D)), ((V)(24D)), ((V)("#fbefbd"))), bg_147);
rows_157 = Arr();
row_158 = Fn((V _arrowThis897, int _argc888, V k_894, V tw_895, V draw_896, V _a893, V[] _rest889) => {
MC[] _mc899 = _mc;
V g_898 = default;
g_898 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
Call(draw_896, V.Undef, g_898, ((V)(0D)));
Call(draw_896, V.Undef, g_898, tw_895);
PushC(rows_157, ref _mc899[82], Lit(ref _sh[55], _ln[55], g_898, k_894, tw_895));
return g_898;
return default;
}, 3, "", true);
C_159 = Fn((V _arrowThis909, int _argc900, V x_906, V y_907, V r_908, V _a905, V[] _rest901) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_906) - ToNum(r_908)))))).S(" ").V(Call(r2_21, V.Undef, y_907)).S("a").V(Call(r2_21, V.Undef, r_908)).S(" ").V(Call(r2_21, V.Undef, r_908)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_908)))))).S(" 0a").V(Call(r2_21, V.Undef, r_908)).S(" ").V(Call(r2_21, V.Undef, r_908)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_908)))))).S(" 0").End()));
}, 3, "", true);
P_160 = Fn((V _arrowThis920, int _argc910, V g_916, V d_917, V fill_918, V more_919, V[] _rest911) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[56], _ln[56], d_917, fill_918), (more_919 is var _t921 && Truthy(_t921) ? _t921 : NewObj(0).V)), g_916);
}, 4, "", true);
cloud_161 = Fn((V _arrowThis932, int _argc922, V g_928, V x_929, V y_930, V k_931, V[] _rest923) => {
V p_933 = default;
p_933 = Fn((V _arrowThis943, int _argc934, V a_940, V b_941, V r_942, V _a939, V[] _rest935) => {
return Call(C_159, V.Undef, Add(x_929, ((V)((ToNum(a_940) * ToNum(k_931))))), Add(y_930, ((V)((ToNum(b_941) * ToNum(k_931))))), ((V)((ToNum(r_942) * ToNum(k_931)))));
}, 3, "", true);
Call(P_160, V.Undef, g_928, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_929) - (50D * ToNum(k_931))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_930, ((V)((12D * ToNum(k_931))))))).S("a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_931)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_931)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((100D * ToNum(k_931)))))).S(" 0a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_931)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_931)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-100D) * ToNum(k_931)))))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_160, V.Undef, g_928, Add(Add(Add(Add(Call(p_933, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_933, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_933, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_933, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_933, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_160, V.Undef, g_928, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_929) - (42D * ToNum(k_931))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_930, ((V)((4D * ToNum(k_931))))))).S("H").V(Call(r2_21, V.Undef, Add(x_929, ((V)((42D * ToNum(k_931))))))).S("V").V(Call(r2_21, V.Undef, Add(y_930, ((V)((14D * ToNum(k_931))))))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(x_929) - (42D * ToNum(k_931))))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true);
Call(row_158, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis952, int _argc944, V g_950, V x0_951, V _a948, V _a949, V[] _rest945) => {
MC[] _mc967 = _mc;
return InvokeC(Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))), "forEach", ref _mc967[83], Fn((V _arrowThis966, int _argc953, V _a955, V _a956, V _a957, V _a958, V[] _rest954) => {
V x_961 = default;
V y_963 = default;
V k_965 = default;
{ V _t959 = ListOf(_a955);
{ V _t960 = GetIdx(_t959, 0D);
x_961 = _t960; }
{ V _t962 = GetIdx(_t959, 1D);
y_963 = _t962; }
{ V _t964 = GetIdx(_t959, 2D);
k_965 = _t964; }
}
return Call(cloud_161, V.Undef, g_950, Add(x0_951, x_961), y_963, k_965);
}, 1, "", true));
}, 2, "", true));
BL_162 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
tree_163 = Fn((V _arrowThis981, int _argc968, V g_974, V x_975, V y_976, V k_977, V[] _rest969) => {
MC[] _mc1031 = _mc;
V sd_982 = default;
V rnd_983 = default;
V q_984 = default;
V cs_985 = default;
V ink_986 = default;
V trunk_987 = default;
V dk_988 = default;
V mid_989 = default;
V lt_990 = default;
double lw_991 = 0;
V ax_992 = default;
V ay_993 = default;
V bx_994 = default;
V by_995 = default;
V cx_996 = default;
V cy_997 = default;
V ex_998 = default;
V ey_999 = default;
JsStrBuf lf_1000 = null;
V pal_978 = default;
V seed_979 = default;
V dots_980 = default;
pal_978 = (_argc968 > 4 ? _rest969[0] : V.Undef);
seed_979 = (_argc968 > 5 ? _rest969[1] : V.Undef);
dots_980 = (_argc968 > 6 ? _rest969[2] : V.Undef);
sd_982 = seed_979;
rnd_983 = Fn((V _arrowThis1007, int _argc1001, V _a1003, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return ((V)((ToNum((sd_982 = ((V)((((ToNum(sd_982) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
q_984 = FnTup((V _arrowThis1016, int _argc1008, V a_1014, V b_1015, V _a1012, V _a1013, V[] _rest1009) => {
return new Tup(Add(x_975, ((V)((ToNum(a_1014) * ToNum(k_977))))), Add(y_976, ((V)((ToNum(b_1015) * ToNum(k_977))))));
}, 2, "", true);
cs_985 = InvokeC(BL_162, "map", ref _mc1031[84], FnTup((V _arrowThis1030, int _argc1017, V _a1019, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
V a_1025 = default;
V b_1027 = default;
V r_1029 = default;
{ V _t1023 = ListOf(_a1019);
{ V _t1024 = GetIdx(_t1023, 0D);
a_1025 = _t1024; }
{ V _t1026 = GetIdx(_t1023, 1D);
b_1027 = _t1026; }
{ V _t1028 = GetIdx(_t1023, 2D);
r_1029 = _t1028; }
}
return new Tup(Add(a_1025, ((V)(((ToNum(Call(rnd_983, V.Undef)) - 0.5) * 6D)))), Add(b_1027, ((V)(((ToNum(Call(rnd_983, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1029) * (0.9 + (ToNum(Call(rnd_983, V.Undef)) * 0.2))))));
}, 1, "", true));
{ V _t1032 = pal_978;
{ V _t1033 = ListOf(_t1032);
{ V _t1034 = GetIdx(_t1033, 0D);
ink_986 = _t1034; }
{ V _t1035 = GetIdx(_t1033, 1D);
trunk_987 = _t1035; }
{ V _t1036 = GetIdx(_t1033, 2D);
dk_988 = _t1036; }
{ V _t1037 = GetIdx(_t1033, 3D);
mid_989 = _t1037; }
{ V _t1038 = GetIdx(_t1033, 4D);
lt_990 = _t1038; }
} }
lw_991 = ((2.2 * ToNum(k_977)) + 0.6);
{ Tup _t1039 = CallT(q_984, V.Undef, ((V)((-6D))), ((V)(0D))).Listed();
ax_992 = _t1039.Get(0);
ay_993 = _t1039.Get(1);
}
{ Tup _t1040 = CallT(q_984, V.Undef, ((V)((-4D))), ((V)((-66D)))).Listed();
bx_994 = _t1040.Get(0);
by_995 = _t1040.Get(1);
}
{ Tup _t1041 = CallT(q_984, V.Undef, ((V)(4D)), ((V)((-66D)))).Listed();
cx_996 = _t1041.Get(0);
cy_997 = _t1041.Get(1);
}
{ Tup _t1042 = CallT(q_984, V.Undef, ((V)(6D)), ((V)(0D))).Listed();
ex_998 = _t1042.Get(0);
ey_999 = _t1042.Get(1);
}
Call(P_160, V.Undef, g_974, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(ax_992) - (3D * ToNum(k_977))))))).S(" ").V(Call(r2_21, V.Undef, ay_993)).S("Q").V(Call(r2_21, V.Undef, ax_992)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ay_993) - (6D * ToNum(k_977))))))).S(" ").V(Call(r2_21, V.Undef, bx_994)).S(" ").V(Call(r2_21, V.Undef, by_995)).S("L").V(Call(r2_21, V.Undef, cx_996)).S(" ").V(Call(r2_21, V.Undef, cy_997)).S("Q").V(Call(r2_21, V.Undef, ex_998)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ey_999) - (6D * ToNum(k_977))))))).S(" ").V(Call(r2_21, V.Undef, Add(ex_998, ((V)((3D * ToNum(k_977))))))).S(" ").V(Call(r2_21, V.Undef, ey_999)).S("Z").End())), trunk_987, (Truthy(ink_986) ? Lit(ref _sh[57], _ln[57], ink_986, Call(r2_21, V.Undef, ((V)(lw_991))), ((V)("round"))) : V.Null));
if (Truthy(ink_986)) {
Call(P_160, V.Undef, g_974, InvokeC(InvokeC(cs_985, "map", ref _mc1031[85], Fn((V _arrowThis1056, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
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
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_984, V.Undef, a_1051, b_1053)).Add(((V)(((ToNum(Add(r_1055, ((V)(2.4)))) * ToNum(k_977)) + 0.6)))).V);
}, 1, "", true)), "join", ref _mc1031[86], ((V)(""))), ink_986);
}
Call(P_160, V.Undef, g_974, InvokeC(InvokeC(cs_985, "map", ref _mc1031[87], Fn((V _arrowThis1070, int _argc1057, V _a1059, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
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
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_984, V.Undef, a_1065, b_1067)).Add(((V)((ToNum(r_1069) * ToNum(k_977))))).V);
}, 1, "", true)), "join", ref _mc1031[88], ((V)(""))), dk_988);
Call(P_160, V.Undef, g_974, InvokeC(InvokeC(cs_985, "map", ref _mc1031[89], Fn((V _arrowThis1084, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
V a_1079 = default;
V b_1081 = default;
V r_1083 = default;
{ V _t1077 = ListOf(_a1073);
{ V _t1078 = GetIdx(_t1077, 0D);
a_1079 = _t1078; }
{ V _t1080 = GetIdx(_t1077, 1D);
b_1081 = _t1080; }
{ V _t1082 = GetIdx(_t1077, 2D);
r_1083 = _t1082; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_984, V.Undef, ((V)((ToNum(a_1079) - (ToNum(r_1083) * 0.14)))), ((V)((ToNum(b_1081) - (ToNum(r_1083) * 0.16)))))).Add(((V)(((ToNum(r_1083) * ToNum(k_977)) * 0.78)))).V);
}, 1, "", true)), "join", ref _mc1031[90], ((V)(""))), mid_989);
Call(P_160, V.Undef, g_974, InvokeC(InvokeC(InvokeC(cs_985, "filter", ref _mc1031[91], Fn((V _arrowThis1107, int _argc1099, V c_1105, V i_1106, V _a1103, V _a1104, V[] _rest1100) => {
return (((ToNum(i_1106) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc1031[92], Fn((V _arrowThis1098, int _argc1085, V _a1087, V _a1088, V _a1089, V _a1090, V[] _rest1086) => {
V a_1093 = default;
V b_1095 = default;
V r_1097 = default;
{ V _t1091 = ListOf(_a1087);
{ V _t1092 = GetIdx(_t1091, 0D);
a_1093 = _t1092; }
{ V _t1094 = GetIdx(_t1091, 1D);
b_1095 = _t1094; }
{ V _t1096 = GetIdx(_t1091, 2D);
r_1097 = _t1096; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_984, V.Undef, ((V)((ToNum(a_1093) - (ToNum(r_1097) * 0.3)))), ((V)((ToNum(b_1095) - (ToNum(r_1097) * 0.34)))))).Add(((V)(((ToNum(r_1097) * ToNum(k_977)) * 0.36)))).V);
}, 1, "", true)), "join", ref _mc1031[93], ((V)(""))), lt_990);
if (!(Truthy(ink_986))) {
return default;
}
lf_1000 = JsStrBuf.Local("");
{
double i_1108 = 0;
i_1108 = 0D;
while (true) {
if (!((i_1108 < 7D))) break;
V a_1110 = default;
V b_1111 = default;
V r_1112 = default;
V lx_1113 = default;
V ly_1114 = default;
double w_1115 = 0;
double h_1116 = 0;
{ V _t1117 = GetIdx(cs_985, (i_1108 % 6D));
{ V _t1118 = ListOf(_t1117);
{ V _t1119 = GetIdx(_t1118, 0D);
a_1110 = _t1119; }
{ V _t1120 = GetIdx(_t1118, 1D);
b_1111 = _t1120; }
{ V _t1121 = GetIdx(_t1118, 2D);
r_1112 = _t1121; }
} }
{ Tup _t1122 = CallT(q_984, V.Undef, Add(a_1110, ((V)(((ToNum(Call(rnd_983, V.Undef)) - 0.5) * ToNum(r_1112))))), Add(b_1111, ((V)((((ToNum(Call(rnd_983, V.Undef)) - 0.3) * ToNum(r_1112)) * 0.8))))).Listed();
lx_1113 = _t1122.Get(0);
ly_1114 = _t1122.Get(1);
}
w_1115 = (2.4 * ToNum(k_977));
h_1116 = (1.2 * ToNum(k_977));
lf_1000.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1113) - w_1115))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1114, ((V)(h_1116))))).S("Q").V(Call(r2_21, V.Undef, lx_1113)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1114) - (2D * h_1116)))))).S(" ").V(Call(r2_21, V.Undef, Add(lx_1113, ((V)(w_1115))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1114) - h_1116))))).S("Q").V(Call(r2_21, V.Undef, lx_1113)).S(" ").V(Call(r2_21, V.Undef, Add(ly_1114, ((V)((2D * h_1116)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1113) - w_1115))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1114, ((V)(h_1116))))).S("Z");
i_1108++;
}
}
Call(P_160, V.Undef, g_974, ((V)(lf_1000.Str)), dk_988);
if (Truthy(dots_980)) {
JsStrBuf d_1123 = null;
double n_1124 = 0;
d_1123 = JsStrBuf.Local("");
n_1124 = (SEqS(dots_980, "apple") ? 6D : 9D);
{
double i_1125 = 0;
i_1125 = 0D;
while (true) {
if (!((i_1125 < n_1124))) break;
V a_1127 = default;
V b_1128 = default;
V r_1129 = default;
V px_1130 = default;
V py_1131 = default;
{ V _t1132 = GetIdx(cs_985, (i_1125 % 6D));
{ V _t1133 = ListOf(_t1132);
{ V _t1134 = GetIdx(_t1133, 0D);
a_1127 = _t1134; }
{ V _t1135 = GetIdx(_t1133, 1D);
b_1128 = _t1135; }
{ V _t1136 = GetIdx(_t1133, 2D);
r_1129 = _t1136; }
} }
{ Tup _t1137 = CallT(q_984, V.Undef, Add(a_1127, ((V)((((ToNum(Call(rnd_983, V.Undef)) - 0.5) * ToNum(r_1129)) * 1.3)))), Add(b_1128, ((V)((((ToNum(Call(rnd_983, V.Undef)) - 0.5) * ToNum(r_1129)) * 1.2))))).Listed();
px_1130 = _t1137.Get(0);
py_1131 = _t1137.Get(1);
}
d_1123.V(Call(C_159, V.Undef, px_1130, py_1131, ((V)((((SEqS(dots_980, "apple") ? 2.7 : 1.5) * ToNum(k_977)) + 0.3)))));
i_1125++;
}
}
Call(P_160, V.Undef, g_974, ((V)(d_1123.Str)), ((V)((SEqS(dots_980, "apple") ? "#e8392f" : (SEqS(dots_980, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_980, "apple") ? Lit(ref _sh[58], _ln[58], ((V)("#8f1f18")), Call(r2_21, V.Undef, ((V)(((0.8 * ToNum(k_977)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true);
LIVE_164 = Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c")));
PALE_165 = Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc")));
DOTS_166 = Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink")));
Call(row_158, V.Undef, ((V)(0.22)), ((V)(700D)), Fn((V _arrowThis1146, int _argc1138, V g_1144, V x0_1145, V _a1142, V _a1143, V[] _rest1139) => {
MC[] _mc1156 = _mc;
Call(P_160, V.Undef, g_1144, ((V)(JsStrBuf.Begin().S("M").V(x0_1145).S(" ").N(HZ_154).S("V").N((HZ_154 - 16D)).S("Q").V(Add(x0_1145, ((V)(175D)))).S(" ").N((HZ_154 - 28D)).S(" ").V(Add(x0_1145, ((V)(350D)))).S(" ").N((HZ_154 - 17D)).S("T").V(Add(x0_1145, ((V)(700D)))).S(" ").N((HZ_154 - 16D)).S("V").N(HZ_154).S("Z").End())), ((V)("#cfe7bf")));
InvokeC(Arr(((V)(40D)), ((V)(150D)), ((V)(290D)), ((V)(380D)), ((V)(520D)), ((V)(640D))), "forEach", ref _mc1156[94], Fn((V _arrowThis1155, int _argc1147, V x_1153, V i_1154, V _a1151, V _a1152, V[] _rest1148) => {
return Call(tree_163, V.Undef, g_1144, Add(x0_1145, x_1153), ((V)((HZ_154 - 14D))), ((V)((0.44 + (((ToNum(i_1154) * 37D) % 10D) / 70D)))), PALE_165, ((V)((11D + (ToNum(i_1154) * 7D)))));
}, 2, "", true));
return default;
}, 2, "", true));
INK_167 = ((V)("#4b3b22"));
house_168 = Fn((V _arrowThis1170, int _argc1157, V g_1163, V x_1164, V k_1165, V wall_1166, V[] _rest1158) => {
MC[] _mc1198 = _mc;
double w_1171 = 0;
double h_1172 = 0;
double rh_1173 = 0;
double y_1174 = 0;
double L_1175 = 0;
double T_1176 = 0;
V ol_1177 = default;
JsStrBuf d_1178 = null;
double ox_1179 = 0;
V board_1167 = default;
V roof_1168 = default;
V roofHi_1169 = default;
board_1167 = (_argc1157 > 4 ? _rest1158[0] : V.Undef);
roof_1168 = (_argc1157 > 5 ? _rest1158[1] : V.Undef);
roofHi_1169 = (_argc1157 > 6 ? _rest1158[2] : V.Undef);
w_1171 = (150D * ToNum(k_1165));
h_1172 = (62D * ToNum(k_1165));
rh_1173 = (44D * ToNum(k_1165));
y_1174 = (HZ_154 - 30D);
L_1175 = (ToNum(x_1164) - (w_1171 / 2D));
T_1176 = (y_1174 - h_1172);
ol_1177 = Lit(ref _sh[59], _ln[59], INK_167, ((V)(2D)), ((V)("round")));
Call(P_160, V.Undef, g_1163, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(L_1175)))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1176)))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1175 + w_1171))))).S("V").N((y_1174 + 30D)).S("H").V(Call(r2_21, V.Undef, ((V)(L_1175)))).S("Z").End())), wall_1166, ol_1177);
d_1178 = JsStrBuf.Local("");
{
double yy_1180 = 0;
yy_1180 = (T_1176 + (7D * ToNum(k_1165)));
while (true) {
if (!((yy_1180 < (y_1174 + 30D)))) break;
d_1178.S("M").V(Call(r2_21, V.Undef, ((V)((L_1175 + 1D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1180)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1175 + w_1171) - 1D)))));
yy_1180 = (yy_1180 + (7D * ToNum(k_1165)));
}
}
Call(P_160, V.Undef, g_1163, ((V)(d_1178.Str)), ((V)("none")), Lit(ref _sh[60], _ln[60], board_1167, ((V)(1.2))));
Call(P_160, V.Undef, g_1163, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1175 - 2D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1176)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1175 + w_1171) + 2D))))).S("V").V(Call(r2_21, V.Undef, ((V)((T_1176 + (5D * ToNum(k_1165))))))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1175 - 2D))))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[61], _ln[61], INK_167, ((V)(1.4))));
ox_1179 = (10D * ToNum(k_1165));
Call(P_160, V.Undef, g_1163, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1175 - ox_1179))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1176 + 1D))))).S("L").V(Call(r2_21, V.Undef, x_1164)).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1176 - rh_1173))))).S("L").V(Call(r2_21, V.Undef, ((V)(((L_1175 + w_1171) + ox_1179))))).S(" ").V(Call(r2_21, V.Undef, ((V)((T_1176 + 1D))))).S("Z").End())), roof_1168, ol_1177);
d_1178.Set("");
{
double j_1182 = 0;
j_1182 = 1D;
while (true) {
if (!((j_1182 <= 3D))) break;
double f_1184 = 0;
double yy_1185 = 0;
f_1184 = (j_1182 / 4D);
yy_1185 = ((T_1176 - rh_1173) + (rh_1173 * f_1184));
d_1178.S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_1164) - (((w_1171 / 2D) + ox_1179) * f_1184)) + 3D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_1185)))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(Add(x_1164, ((V)((((w_1171 / 2D) + ox_1179) * f_1184))))) - 3D)))));
j_1182++;
}
}
Call(P_160, V.Undef, g_1163, ((V)(d_1178.Str)), ((V)("none")), Lit(ref _sh[62], _ln[62], roofHi_1169, ((V)(1.4)), ((V)("round"))));
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1198[95], Fn((V _arrowThis1193, int _argc1186, V u_1192, V _a1189, V _a1190, V _a1191, V[] _rest1187) => {
V cx_1194 = default;
double ww_1195 = 0;
double hh_1196 = 0;
double wy_1197 = 0;
cx_1194 = Add(x_1164, ((V)((ToNum(u_1192) * w_1171))));
ww_1195 = (22D * ToNum(k_1165));
hh_1196 = (20D * ToNum(k_1165));
wy_1197 = (T_1176 + (14D * ToNum(k_1165)));
Call(P_160, V.Undef, g_1163, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(cx_1194) - (ww_1195 / 2D)) - (8D * ToNum(k_1165))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1197)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1165)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1196)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1165)))))).S("ZM").V(Call(r2_21, V.Undef, Add(Add(cx_1194, ((V)((ww_1195 / 2D)))), k_1165))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1197)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1165)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1196)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1165)))))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[63], _ln[63], INK_167, ((V)(1.2))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[64], _ln[64], Call(r2_21, V.Undef, ((V)((ToNum(cx_1194) - (ww_1195 / 2D))))), Call(r2_21, V.Undef, ((V)(wy_1197))), Call(r2_21, V.Undef, ((V)(ww_1195))), Call(r2_21, V.Undef, ((V)(hh_1196))), ((V)(2D)), ((V)("url(#dkPane)")), ((V)("#ffffff")), ((V)(2.6))), g_1163);
Call(P_160, V.Undef, g_1163, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, cx_1194)).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1197)))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1196)))).S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(cx_1194) - (ww_1195 / 2D)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((wy_1197 + (hh_1196 / 2D)))))).S("h").V(Call(r2_21, V.Undef, ((V)(ww_1195)))).End())), ((V)("none")), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.8))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[66], _ln[66], Call(r2_21, V.Undef, ((V)(((ToNum(cx_1194) - (ww_1195 / 2D)) - 1.3)))), Call(r2_21, V.Undef, ((V)((wy_1197 - 1.3)))), Call(r2_21, V.Undef, ((V)((ww_1195 + 2.6)))), Call(r2_21, V.Undef, ((V)((hh_1196 + 2.6)))), ((V)(3D)), ((V)("none")), INK_167, ((V)(1D))), g_1163);
return default;
}, 1, "", true));
return default;
}, 7, "", true);
FT_169 = 792D;
HS_170 = Arr(Arr(((V)(150D)), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)(560D)), ((V)(0.85)), ((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc"))));
Call(row_158, V.Undef, ((V)(0.45)), ((V)(FT_169)), Fn((V _arrowThis1207, int _argc1199, V g_1205, V x0_1206, V _a1203, V _a1204, V[] _rest1200) => {
MC[] _mc1250 = _mc;
V inHouse_1208 = default;
double fy_1209 = 0;
JsStrBuf bo_1210 = null;
JsStrBuf bd_1211 = null;
JsStrBuf bm_1212 = null;
JsStrBuf bl_1213 = null;
JsStrBuf d_1214 = null;
JsStrBuf gr_1215 = null;
inHouse_1208 = Fn((V _arrowThis1223, int _argc1216, V x_1222, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
MC[] _mc1236 = _mc;
return InvokeC(HS_170, "some", ref _mc1236[96], Fn((V _arrowThis1235, int _argc1224, V _a1226, V _a1227, V _a1228, V _a1229, V[] _rest1225) => {
V hx_1232 = default;
V k_1234 = default;
{ V _t1230 = ListOf(_a1226);
{ V _t1231 = GetIdx(_t1230, 0D);
hx_1232 = _t1231; }
{ V _t1233 = GetIdx(_t1230, 1D);
k_1234 = _t1233; }
}
return ((System.Math.Abs((ToNum(x_1222) - ToNum(hx_1232))) < ((75D * ToNum(k_1234)) - 10D)) ? V.True : V.False);
}, 1, "", true));
}, 1, "", true);
InvokeC(Arr(Arr(((V)(30D)), ((V)(1D))), Arr(((V)(300D)), ((V)(1.08))), Arr(((V)(410D)), ((V)(0.92))), Arr(((V)(705D)), ((V)(1.04)))), "forEach", ref _mc1250[97], Fn((V _arrowThis1249, int _argc1237, V _a1239, V i_1243, V _a1241, V _a1242, V[] _rest1238) => {
V x_1246 = default;
V k_1248 = default;
{ V _t1244 = ListOf(_a1239);
{ V _t1245 = GetIdx(_t1244, 0D);
x_1246 = _t1245; }
{ V _t1247 = GetIdx(_t1244, 1D);
k_1248 = _t1247; }
}
return Call(tree_163, V.Undef, g_1205, Add(x0_1206, x_1246), ((V)((HZ_154 + 2D))), k_1248, LIVE_164, ((V)((5D + (ToNum(i_1243) * 13D)))), GetIdx(DOTS_166, ((ToNum(i_1243) * 3D) % 8D)));
}, 2, "", true));
InvokeC(HS_170, "forEach", ref _mc1250[98], Fn((V _arrowThis1270, int _argc1251, V _a1253, V _a1254, V _a1255, V _a1256, V[] _rest1252) => {
V x_1259 = default;
V k_1261 = default;
V wall_1263 = default;
V board_1265 = default;
V roof_1267 = default;
V hi_1269 = default;
{ V _t1257 = ListOf(_a1253);
{ V _t1258 = GetIdx(_t1257, 0D);
x_1259 = _t1258; }
{ V _t1260 = GetIdx(_t1257, 1D);
k_1261 = _t1260; }
{ V _t1262 = GetIdx(_t1257, 2D);
wall_1263 = _t1262; }
{ V _t1264 = GetIdx(_t1257, 3D);
board_1265 = _t1264; }
{ V _t1266 = GetIdx(_t1257, 4D);
roof_1267 = _t1266; }
{ V _t1268 = GetIdx(_t1257, 5D);
hi_1269 = _t1268; }
}
return Call(house_168, V.Undef, g_1205, Add(x0_1206, x_1259), k_1261, wall_1263, board_1265, roof_1267, hi_1269);
}, 1, "", true));
fy_1209 = (HZ_154 - 38D);
bo_1210 = JsStrBuf.Local("");
bd_1211 = JsStrBuf.Local("");
bm_1212 = JsStrBuf.Local("");
bl_1213 = JsStrBuf.Local("");
{
double x_1271 = 0;
x_1271 = 8D;
while (true) {
if (!((x_1271 < FT_169))) break;
double r_1273 = 0;
V cx_1274 = default;
double cy_1275 = 0;
if (Truthy(Call(inHouse_1208, V.Undef, ((V)(x_1271))))) {
goto _cont1272;
}
r_1273 = (11D + ((x_1271 * 7D) % 5D));
cx_1274 = Add(x0_1206, ((V)(x_1271)));
cy_1275 = (fy_1209 + 2D);
bo_1210.V(Call(C_159, V.Undef, cx_1274, ((V)(cy_1275)), ((V)((r_1273 + 2.2)))));
bd_1211.V(Call(C_159, V.Undef, cx_1274, ((V)(cy_1275)), ((V)(r_1273))));
bm_1212.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1274) - (r_1273 * 0.18)))), ((V)((cy_1275 - (r_1273 * 0.2)))), ((V)((r_1273 * 0.74)))));
bl_1213.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1274) - (r_1273 * 0.36)))), ((V)((cy_1275 - (r_1273 * 0.4)))), ((V)((r_1273 * 0.3)))));
_cont1272: ;
x_1271 = (x_1271 + 30D);
}
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[67], _ln[67], x0_1206, ((V)((fy_1209 + 4D))), ((V)(FT_169)), ((V)(((HZ_154 - fy_1209) - 2D))), ((V)("#5daa45"))), g_1205);
Call(P_160, V.Undef, g_1205, ((V)(bo_1210.Str)), INK_167);
Call(P_160, V.Undef, g_1205, ((V)(bd_1211.Str)), ((V)("#3f9e37")));
Call(P_160, V.Undef, g_1205, ((V)(bm_1212.Str)), ((V)("#6cc24f")));
Call(P_160, V.Undef, g_1205, ((V)(bl_1213.Str)), ((V)("#aee87c")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], x0_1206, ((V)((fy_1209 + 10D))), ((V)(FT_169)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1205);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[69], _ln[69], x0_1206, ((V)((fy_1209 + 26D))), ((V)(FT_169)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1205);
d_1214 = JsStrBuf.Local("");
gr_1215 = JsStrBuf.Local("");
{
V x_1276 = default;
x_1276 = x0_1206;
while (true) {
if (!(Lt(x_1276, Add(x0_1206, ((V)(FT_169)))))) break;
d_1214.S("M").V(x_1276).S(" ").N((fy_1209 + 40D)).S("V").N((fy_1209 + 6D)).S("L").V(Add(x_1276, ((V)(6D)))).S(" ").N(fy_1209).S("L").V(Add(x_1276, ((V)(12D)))).S(" ").N((fy_1209 + 6D)).S("V").N((fy_1209 + 40D)).S("Z");
if (((ToNum(x_1276) % 36D) == 0D)) {
gr_1215.S("M").V(Add(x_1276, ((V)(5D)))).S(" ").N((fy_1209 + 14D)).S("v").N((10D + (ToNum(x_1276) % 7D)));
}
x_1276 = Add(x_1276, ((V)(18D)));
}
}
Call(P_160, V.Undef, g_1205, ((V)(d_1214.Str)), ((V)("#ecdcbc")), Lit(ref _sh[70], _ln[70], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_160, V.Undef, g_1205, ((V)(gr_1215.Str)), ((V)("none")), Lit(ref _sh[71], _ln[71], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)((-20D))), ((V)(HZ_154)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - HZ_154) + 20D))), ((V)("url(#dkGrass)"))), bg_147);
Call(row_158, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis1286, int _argc1278, V g_1284, V x0_1285, V _a1282, V _a1283, V[] _rest1279) => {
MC[] _mc1327 = _mc;
double sd_1287 = 0;
V rnd_1288 = default;
JsStrBuf d_1289 = null;
sd_1287 = 7D;
rnd_1288 = Fn((V _arrowThis1296, int _argc1290, V _a1292, V _a1293, V _a1294, V _a1295, V[] _rest1291) => {
return ((V)(((sd_1287 = (((sd_1287 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_1289 = JsStrBuf.Local("");
{
double i_1297 = 0;
i_1297 = 0D;
while (true) {
if (!((i_1297 < 60D))) break;
V x_1299 = default;
double y_1300 = 0;
double k_1301 = 0;
x_1299 = Add(x0_1285, ((V)((ToNum(Call(rnd_1288, V.Undef)) * 780D))));
y_1300 = ((HZ_154 + 6D) + (ToNum(Call(rnd_1288, V.Undef)) * ((CY_155 - HZ_154) - 6D)));
k_1301 = (0.6 + (((y_1300 - HZ_154) / (CY_155 - HZ_154)) * 0.8));
d_1289.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1299) - (3D * k_1301)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1300 - (6D * k_1301)))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1299) - (1D * k_1301)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1300)))).S("M").V(Call(r2_21, V.Undef, Add(x_1299, ((V)((0.4 * k_1301)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1300 - (8D * k_1301)))))).S("L").V(Call(r2_21, V.Undef, x_1299)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1300)))).S("M").V(Call(r2_21, V.Undef, Add(x_1299, ((V)((3.2 * k_1301)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1300 - (5.5 * k_1301)))))).S("L").V(Call(r2_21, V.Undef, Add(x_1299, ((V)((1D * k_1301)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1300))));
i_1297++;
}
}
Call(P_160, V.Undef, g_1284, ((V)(d_1289.Str)), ((V)("none")), Lit(ref _sh[73], _ln[73], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
sd_1287 = 99D;
{
double i_1302 = 0;
i_1302 = 0D;
while (true) {
if (!((i_1302 < 14D))) break;
V x_1304 = default;
double y_1305 = 0;
double k_1306 = 0;
V c_1307 = default;
JsStrBuf f_1308 = null;
x_1304 = Add(x0_1285, ((V)((ToNum(Call(rnd_1288, V.Undef)) * 780D))));
y_1305 = ((HZ_154 + 12D) + (ToNum(Call(rnd_1288, V.Undef)) * ((CY_155 - HZ_154) - 24D)));
k_1306 = (0.7 + (((y_1305 - HZ_154) / (CY_155 - HZ_154)) * 0.6));
c_1307 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1302 % 4D));
f_1308 = JsStrBuf.Local("");
{
double j_1309 = 0;
j_1309 = 0D;
while (true) {
if (!((j_1309 < 5D))) break;
f_1308.V(Call(C_159, V.Undef, Add(x_1304, ((V)(((FdLibm.Cos((j_1309 * 1.2566)) * 2.6) * k_1306)))), ((V)((y_1305 + ((FdLibm.Sin((j_1309 * 1.2566)) * 2.6) * k_1306)))), ((V)((1.9 * k_1306)))));
j_1309++;
}
}
Call(P_160, V.Undef, g_1284, ((V)(f_1308.Str)), c_1307);
Call(P_160, V.Undef, g_1284, Call(C_159, V.Undef, x_1304, ((V)(y_1305)), ((V)((1.3 * k_1306)))), ((V)("#ffb84a")));
i_1302++;
}
}
InvokeC(Arr(Arr(((V)(230D)), ((V)(0.55)), ((V)(1.9))), Arr(((V)(560D)), ((V)(0.35)), ((V)(1.5))), Arr(((V)(760D)), ((V)(0.7)), ((V)(2.3))), Arr(((V)(380D)), ((V)(0.9)), ((V)(1.7)))), "forEach", ref _mc1327[99], Fn((V _arrowThis1324, int _argc1311, V _a1313, V _a1314, V _a1315, V _a1316, V[] _rest1312) => {
double y_1325 = 0;
V sx_1326 = default;
V x_1319 = default;
V u_1321 = default;
V k_1323 = default;
{ V _t1317 = ListOf(_a1313);
{ V _t1318 = GetIdx(_t1317, 0D);
x_1319 = _t1318; }
{ V _t1320 = GetIdx(_t1317, 1D);
u_1321 = _t1320; }
{ V _t1322 = GetIdx(_t1317, 2D);
k_1323 = _t1322; }
}
y_1325 = ((HZ_154 + 10D) + (ToNum(u_1321) * ((CY_155 - HZ_154) - 18D)));
sx_1326 = Add(x0_1285, x_1319);
Call(P_160, V.Undef, g_1284, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1326) - (7D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1325)))).S("Q").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1326) - (6D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (6D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, sx_1326)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (6D * ToNum(k_1323))))))).S("Q").V(Call(r2_21, V.Undef, Add(sx_1326, ((V)((7D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (6D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1326, ((V)((7D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1325)))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[74], _ln[74], ((V)("#6f757d")), ((V)(0.8))));
Call(P_160, V.Undef, g_1284, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1326) - (4D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (3.6 * ToNum(k_1323))))))).S("Q").V(Call(r2_21, V.Undef, sx_1326)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (5.6 * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1326, ((V)((3D * ToNum(k_1323))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1325 - (4.4 * ToNum(k_1323))))))).End())), ((V)("none")), Lit(ref _sh[75], _ln[75], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[76], _ln[76], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - CY_155) + 20D))), ((V)("url(#dkCourt)"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[77], _ln[77], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(6D)), ((V)("#f8f4ec"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)((CY_155 + 6D))), Add(W_149, ((V)(40D))), ((V)(2D)), ((V)("#c3b8a5"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), ((V)((CY_155 - 0.8))), Add(W_149, ((V)(40D))), ((V)(1.8)), ((V)("#7d7262"))), bg_147);
JT_171 = 936D;
Call(row_158, V.Undef, ((V)(1D)), ((V)(JT_171)), Fn((V _arrowThis1336, int _argc1328, V g_1334, V x0_1335, V _a1332, V _a1333, V[] _rest1329) => {
double sd_1337 = 0;
V rnd_1338 = default;
JsStrBuf j_1339 = null;
JsStrBuf jh_1340 = null;
JsStrBuf d_1341 = null;
JsStrBuf e_1342 = null;
JsStrBuf b_1343 = null;
JsStrBuf ck_1344 = null;
sd_1337 = 31D;
rnd_1338 = Fn((V _arrowThis1351, int _argc1345, V _a1347, V _a1348, V _a1349, V _a1350, V[] _rest1346) => {
return ((V)(((sd_1337 = (((sd_1337 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
j_1339 = JsStrBuf.Local("");
jh_1340 = JsStrBuf.Local("");
d_1341 = JsStrBuf.Local("");
e_1342 = JsStrBuf.Local("");
b_1343 = JsStrBuf.Local("");
ck_1344 = JsStrBuf.Local("");
{
V x_1352 = default;
x_1352 = x0_1335;
while (true) {
if (!(Lt(x_1352, Add(x0_1335, ((V)(JT_171)))))) break;
j_1339.S("M").V(x_1352).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1352) - 14D)).S(" ").V(H_150);
jh_1340.S("M").V(Add(x_1352, ((V)(2D)))).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1352) - 12D)).S(" ").V(H_150);
j_1339.S("M").V(Add(x_1352, ((V)(2D)))).S(" ").N(CY_155).S("V").N((CY_155 + 6D));
x_1352 = Add(x_1352, ((V)(156D)));
}
}
{
double i_1354 = 0;
i_1354 = 0D;
while (true) {
if (!((i_1354 < 60D))) break;
V x_1356 = default;
double y_1357 = 0;
x_1356 = Add(x0_1335, ((V)((ToNum(Call(rnd_1338, V.Undef)) * JT_171))));
y_1357 = ((CY_155 + 11D) + (ToNum(Call(rnd_1338, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
d_1341.V(Call(C_159, V.Undef, x_1356, ((V)(y_1357)), ((V)((0.8 + (ToNum(Call(rnd_1338, V.Undef)) * 0.7))))));
i_1354++;
}
}
{
double i_1358 = 0;
i_1358 = 0D;
while (true) {
if (!((i_1358 < 30D))) break;
V x_1360 = default;
double y_1361 = 0;
x_1360 = Add(x0_1335, ((V)((ToNum(Call(rnd_1338, V.Undef)) * JT_171))));
y_1361 = ((CY_155 + 11D) + (ToNum(Call(rnd_1338, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
e_1342.V(Call(C_159, V.Undef, x_1360, ((V)(y_1361)), ((V)((0.7 + (ToNum(Call(rnd_1338, V.Undef)) * 0.5))))));
i_1358++;
}
}
{
V x_1362 = default;
x_1362 = Add(x0_1335, ((V)(6D)));
while (true) {
if (!(Lt(x_1362, Add(x0_1335, ((V)(JT_171)))))) break;
b_1343.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1362) - 3D))))).S(" ").N((CY_155 - 5D)).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1362) - 1D))))).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1362, ((V)(0.5))))).S(" ").N((CY_155 - 7D)).S("L").V(Call(r2_21, V.Undef, x_1362)).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1362, ((V)(3.4))))).S(" ").N((CY_155 - 4.5)).S("L").V(Call(r2_21, V.Undef, Add(x_1362, ((V)(1D))))).S(" ").N((CY_155 + 1D));
x_1362 = Add(x_1362, ((V)((22D + (ToNum(Call(rnd_1338, V.Undef)) * 26D)))));
}
}
ck_1344.Set(JsStrBuf.Begin().S("M").V(Add(x0_1335, ((V)(40D)))).S(" ").N((CY_155 + 24D)).S("l14 -2l12 4l10 -3M").V(Add(x0_1335, ((V)(520D)))).S(" ").N((CY_155 + 36D)).S("l18 4l9 -2l11 1M").V(Add(x0_1335, ((V)(790D)))).S(" ").N((CY_155 + 18D)).S("l10 5l12 -1").End());
Call(P_160, V.Undef, g_1334, ((V)(jh_1340.Str)), ((V)("none")), Lit(ref _sh[80], _ln[80], ((V)("#faf6ef")), ((V)(1.4))));
Call(P_160, V.Undef, g_1334, ((V)(j_1339.Str)), ((V)("none")), Lit(ref _sh[81], _ln[81], ((V)("#9f9483")), ((V)(1.8))));
Call(P_160, V.Undef, g_1334, ((V)(d_1341.Str)), ((V)("#c9bfae")));
Call(P_160, V.Undef, g_1334, ((V)(e_1342.Str)), ((V)("#fbf8f2")));
Call(P_160, V.Undef, g_1334, ((V)(ck_1344.Str)), ((V)("none")), Lit(ref _sh[82], _ln[82], ((V)("#aca18f")), ((V)(1.1)), ((V)("round")), ((V)("round"))));
Call(P_160, V.Undef, g_1334, ((V)(b_1343.Str)), ((V)("none")), Lit(ref _sh[83], _ln[83], ((V)("#5fae46")), ((V)(1.2)), ((V)("round"))));
return default;
}, 2, "", true));
hoopsB_172 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
glow_173 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], ((V)("none")), ((V)(0D)), ((V)(0D))), bg_147);
shK_174 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[85], _ln[85], ((V)((21D * s_151))), ((V)((3D * s_151))), ((V)("#3a2a55")), ((V)(0.16))), bg_147);
shB_175 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[86], _ln[86], ((V)((RB_25 * s_151))), ((V)((2.6 * s_151))), ((V)("#3a2a55")), ((V)(0.18))), bg_147);
trailP_176 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("#ffffff")), ((V)(0.55))), fg_148);
slotA_177 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
hoopsF_178 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
slotB_179 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
crownG_180 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[88], _ln[88], ((V)("hidden"))), fg_148);
coinsL_181 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_148);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], ((V)("M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z")), ((V)("#ffd84a")), ((V)("#b97a00")), ((V)(1.4)), ((V)("round"))), crownG_180);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[90], _ln[90], ((V)((-4.5))), ((V)(2D)), ((V)("#ff6f91"))), crownG_180);
ballB_182 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_177);
ballS_183 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_177);
R0_184 = (RB_25 * s_151);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[91], _ln[91], Call(r2_21, V.Undef, ((V)(R0_184))), ((V)("url(#ygBall)"))), ballB_182);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.35)))), Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_184 * 0.4)))), Call(r2_21, V.Undef, ((V)((R0_184 * 0.25)))), ((V)("#ffffff")), ((V)(0.35))), ballB_182);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_184))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_184)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_184))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_184)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_184) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_184 * 0.74))))).End())), ((V)("none")), ((V)("#7a3410")), ((V)(1.3)), ((V)("round")), ((V)(0.85))), ballS_183);
me_185 = InvokeC(ctx_146, "creature", ref _mc1364[100], GetC(ctx_146, "playerKey", ref _ic887[414]), Lit(ref _sh[94], _ln[94], ((V)(14D))));
start0_186 = ((V)(0D));
b_187 = V.Undef;
phase_188 = V.Undef;
cam_189 = V.Undef;
hoops_190 = V.Undef;
coins_191 = V.Undef;
smooth_192 = V.Undef;
mult_193 = V.Undef;
made_194 = V.Undef;
real_195 = V.Undef;
facing_196 = V.Undef;
dead_197 = V.Undef;
won_198 = V.Undef;
tapped_199 = V.Undef;
t_200 = V.Undef;
trail_201 = V.Undef;
trailT_202 = V.Undef;
flapT_203 = V.Undef;
denyT_204 = V.Undef;
told_205 = V.Undef;
kid_206 = V.Undef;
wind_207 = V.Undef;
spd_208 = V.Undef;
dribU_209 = V.Undef;
live_210 = (false ? V.True : V.False);
crown_211 = (false ? V.True : V.False);
bestRun_212 = ((V)(0D));
ballIn_213 = V.Null;
lastTm_214 = 0D;
settled_215 = (false ? V.True : V.False);
fly_216 = Arr();
try {
crown_211 = (SEqS(InvokeC(GV("localStorage", ref _ic887[415]), "getItem", ref _mc1364[101], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_212 = (((V)(ToNum(InvokeC(GV("localStorage", ref _ic887[416]), "getItem", ref _mc1364[102], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t1365 && Truthy(_t1365) ? _t1365 : ((V)(0D)));
} catch (System.Exception _ex1366) {
V e_1367 = default;
e_1367 = Caught(_ex1366);

}
size_217 = Fn((V _arrowThis1375, int _argc1368, V i_1374, V _a1371, V _a1372, V _a1373, V[] _rest1369) => {
return ((V)((GeN(i_1374, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_1374) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_218 = Fn((V _arrowThis1382, int _argc1376, V n_563, V _a1379, V _a1380, V _a1381, V[] _rest1377) => {
return ((V)((LtN(n_563, 3D) ? 1D : 2D)));
}, 1, "", true);
target_219 = Fn((V _arrowThis1389, int _argc1383, V _a1385, V _a1386, V _a1387, V _a1388, V[] _rest1384) => {
MC[] _mc1399 = _mc;
return InvokeC(hoops_190, "find", ref _mc1399[103], Fn((V _arrowThis1397, int _argc1390, V o_1396, V _a1393, V _a1394, V _a1395, V[] _rest1391) => {
IC[] _ic1398 = _ic;
return (!(Truthy(GetC(o_1396, "scored", ref _ic1398[417]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_220 = Fn((V _arrowThis1407, int _argc1400, V x_1406, V _a1403, V _a1404, V _a1405, V[] _rest1401) => {
return ((V)(((ToNum(x_1406) - ToNum(cam_189)) * s_151)));
}, 1, "", true);
HI_224 = ((V)("#4b3b22"));
GP_225 = ((V)("#e9b23a"));
GPH_226 = ((V)("#fff0a8"));
GB_227 = ((V)("#d99a1c"));
GBH_228 = ((V)("#ffd84a"));
GW_229 = ((V)("#5a3b12"));
GT_230 = ((V)("#e0a21c"));
OW_231 = Fn((V _arrowThis1415, int _argc1408, V sk_1414, V _a1411, V _a1412, V _a1413, V[] _rest1409) => {
return Call(r2_21, V.Undef, ((V)(Max((1.2 / s_151), (1.1 * ToNum(sk_1414))))));
}, 1, "", true);
speedFor_240 = Fn((V _arrowThis1423, int _argc1416, V o_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
IC[] _ic1424 = _ic;
return ((V)((Truthy((o_1422 is var _t1425 && !Truthy(_t1425) ? _t1425 : GetC(o_1422, "front", ref _ic1424[419]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1422, "i", ref _ic1424[418])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_194) * 1.4))))));
}, 1, "", true);
rigAt_250 = FnTup((V _arrowThis1434, int _argc1426, V rx_1432, V ry_1433, V _a1430, V _a1431, V[] _rest1427) => {
IC[] _ic1435 = _ic;
return new Tup(Add(GetC(kid_206, "x", ref _ic1435[420]), ((V)(((ToNum(rx_1432) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_206, "hop", ref _ic1435[421]))) + ((ToNum(ry_1433) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_252 = Fn((V _arrowThis1443, int _argc1436, V o_1442, V _a1439, V _a1440, V _a1441, V[] _rest1437) => {
IC[] _ic1444 = _ic;
return ((V)(((ToNum(GetC(o_1442, "x", ref _ic1444[422])) - ToNum(GetC(o_1442, "RR", ref _ic1444[423]))) - 16D)));
}, 1, "", true);
api_258 = NewObj(11).Put("start", Fn((V _self1445, int _argc1446, V _a1448, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
MC[] _mc1452 = _mc;
if (_self1445.IsNullish) _self1445 = GlobalV;
live_210 = (true ? V.True : V.False);
Call(reset_256, V.Undef);
Call(pill_238, V.Undef);
InvokeC(ctx_146, "hint", ref _mc1452[104], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1453, int _argc1454, V dt_1460, V _a1457, V _a1458, V _a1459, V[] _rest1455) => {
MC[] _mc1468 = _mc;
IC[] _ic1467 = _ic;
V keep_1461 = default;
V f_1462 = default;
if (_self1453.IsNullish) _self1453 = GlobalV;
if (!(Truthy(live_210))) {
t_200 = Add(t_200, dt_1460);
if (SEqS(phase_188, "dribble")) {
Call(dribble_251, V.Undef, dt_1460);
}
Call(view_255, V.Undef, dt_1460);
return default;
}
t_200 = Add(t_200, dt_1460);
spd_208 = Add(spd_208, ((V)(((ToNum(Call(speedFor_240, V.Undef, Call(target_219, V.Undef))) - ToNum(spd_208)) * Min(1D, (ToNum(dt_1460) * 1.5))))));
if ((SEqS(phase_188, "dribble") || SEqS(phase_188, "windup"))) {
Call(dribble_251, V.Undef, dt_1460);
} else {
double n_1463 = 0;
double h_1464 = 0;
n_1463 = Max(1D, System.Math.Ceiling((ToNum(dt_1460) * 240D)));
h_1464 = (ToNum(dt_1460) / n_1463);
{
double i_1465 = 0;
i_1465 = 0D;
while (true) {
if (!((i_1465 < n_1463))) break;
Call(step_241, V.Undef, b_187, hoops_190, ((V)(h_1464)), spd_208, (true ? V.True : V.False));
i_1465++;
}
}
if ((SEqS(phase_188, "throw") && GeN(GetC(b_187, "vy", ref _ic1467[424]), 0D))) {
phase_188 = ((V)("play"));
if (!(Truthy(tapped_199))) {
InvokeC(ctx_146, "toast", ref _mc1468[105], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_220, V.Undef, GetC(b_187, "x", ref _ic1467[425])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_187, "y", ref _ic1467[426])) - 36D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_202 = Add(trailT_202, dt_1460)), 0.045)) {
trailT_202 = ((V)(0D));
PushC(trail_201, ref _mc1468[106], Arr(GetC(b_187, "x", ref _ic1467[427]), GetC(b_187, "y", ref _ic1467[428])));
if (GtN(GetLen(trail_201), 10D)) {
InvokeC(trail_201, "shift", ref _mc1468[107]);
}
}
}
cam_189 = ((V)((ToNum(((SEqS(phase_188, "dribble") || SEqS(phase_188, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_187, "x", ref _ic1467[429]))) - (LW_152 * LEAD_153))));
{
foreach (V _k1469 in new JsIter(hoops_190)) {
V o_1470 = default;
o_1470 = _k1469;
SetC(o_1470, "sway", ((V)(Max(0D, (ToNum(GetC(o_1470, "sway", ref _ic1467[430])) - (ToNum(dt_1460) * 2D))))), ref _ic1467[431]);
}
}
keep_1461 = InvokeC(hoops_190, "filter", ref _mc1468[108], Fn((V _arrowThis1478, int _argc1471, V o_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
IC[] _ic1479 = _ic;
return ((GtN(GetC(o_1477, "right", ref _ic1479[432]), (ToNum(cam_189) - 60D)) || SEq(o_1477, GetIdx(hoops_190, (ToNum(GetLen(hoops_190)) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_190, "filter", ref _mc1468[110], Fn((V _arrowThis1487, int _argc1480, V o_1486, V _a1483, V _a1484, V _a1485, V[] _rest1481) => {
MC[] _mc1488 = _mc;
return (!(Truthy(InvokeC(keep_1461, "includes", ref _mc1488[109], o_1486))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1468[111], dropHoop_237);
hoops_190 = keep_1461;
while ((LtN(GetC(GetIdx(hoops_190, (ToNum(GetLen(hoops_190)) - 1D)), "i", ref _ic1467[433]), LAST_30) && Lt(GetC(GetIdx(hoops_190, (ToNum(GetLen(hoops_190)) - 1D)), "x", ref _ic1467[434]), Add(Add(cam_189, ((V)(LW_152))), ((V)(320D)))))) {
Call(more_223, V.Undef);
}
f_1462 = ((!(Truthy(facing_196)) ? V.True : V.False) is var _t1499 && !Truthy(_t1499) ? _t1499 : InvokeC(hoops_190, "find", ref _mc1468[112], Fn((V _arrowThis1496, int _argc1489, V o_1495, V _a1492, V _a1493, V _a1494, V[] _rest1490) => {
IC[] _ic1497 = _ic;
return (GetC(o_1495, "front", ref _ic1497[435]) is var _t1498 && !Truthy(_t1498) ? _t1498 : (((ToNum(GetC(o_1495, "left", ref _ic1497[436])) - ToNum(cam_189)) < (LW_152 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1462)) {
facing_196 = ((V)(1D));
InvokeC(ctx_146, "toast", ref _mc1468[113], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_253, V.Undef, dt_1460);
Call(view_255, V.Undef, dt_1460);
return default;
}, 1, "update", false)).Put("down", down_257).Put("key", Fn((V _self1500, int _argc1501, V k_1507, V dn_1508, V _a1505, V _a1506, V[] _rest1502) => {
if (_self1500.IsNullish) _self1500 = GlobalV;
if (((SEqS(k_1507, " ") || SEqS(k_1507, "ArrowUp")) || SEqS(k_1507, "Enter"))) {
if (Truthy(dn_1508)) {
Call(down_257, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1509, int _argc1510, V _a1512, V _a1513, V _a1514, V _a1515, V[] _rest1511) => {
if (_self1509.IsNullish) _self1509 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1516, int _argc1517, V _a1519, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
if (_self1516.IsNullish) _self1516 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1523, int _argc1524, V _a1526, V _a1527, V _a1528, V _a1529, V[] _rest1525) => {
MC[] _mc1540 = _mc;
if (_self1523.IsNullish) _self1523 = GlobalV;
InvokeC(fly_216, "forEach", ref _mc1540[115], Fn((V _arrowThis1537, int _argc1530, V p_1536, V _a1533, V _a1534, V _a1535, V[] _rest1531) => {
MC[] _mc1539 = _mc;
IC[] _ic1538 = _ic;
return InvokeC(GetC(p_1536, "g", ref _ic1538[437]), "remove", ref _mc1539[114]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1547, int _argc1541, V _a1543, V _a1544, V _a1545, V _a1546, V[] _rest1542) => {
MC[] _mc1559 = _mc;
IC[] _ic1572 = _ic;
V o_1548 = default;
V under_1549 = default;
o_1548 = InvokeC(hoops_190, "find", ref _mc1559[116], Fn((V _arrowThis1557, int _argc1550, V q_1556, V _a1553, V _a1554, V _a1555, V[] _rest1551) => {
IC[] _ic1558 = _ic;
return ((!(Truthy(GetC(q_1556, "scored", ref _ic1558[438]))) && Le(((V)((ToNum(GetC(b_187, "x", ref _ic1558[439])) - RB_25))), Add(GetC(q_1556, "end", ref _ic1558[440]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1549 = InvokeC(hoops_190, "some", ref _mc1559[117], Fn((V _arrowThis1567, int _argc1560, V q_1566, V _a1563, V _a1564, V _a1565, V[] _rest1561) => {
IC[] _ic1568 = _ic;
return (((GetC(q_1566, "scored", ref _ic1568[441]) is var _t1569 && !Truthy(_t1569) ? _t1569 : (GtN(Add(GetC(b_187, "x", ref _ic1568[442]), ((V)(RB_25))), (ToNum(GetC(q_1566, "x", ref _ic1568[443])) - ToNum(GetC(q_1566, "RR", ref _ic1568[444])))) ? V.True : V.False)) is var _t1570 && !Truthy(_t1570) ? _t1570 : (Lt(((V)((ToNum(GetC(b_187, "x", ref _ic1568[445])) - RB_25))), GetC(q_1566, "end", ref _ic1568[446])) ? V.True : V.False)) is var _t1571 && !Truthy(_t1571) ? _t1571 : (GtN(GetC(b_187, "y", ref _ic1568[447]), (ToNum(GetC(q_1566, "y", ref _ic1568[448])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return Lit(ref _sh[97], _ln[97], phase_188, made_194, coins_191, mult_193, smooth_192, dead_197, won_198, (Truthy(Call(target_219, V.Undef)) ? GetC(Call(target_219, V.Undef), "i", ref _ic1572[449]) : V.Null), Lit(ref _sh[95], _ln[95], GetC(b_187, "x", ref _ic1572[450]), GetC(b_187, "y", ref _ic1572[451]), GetC(b_187, "vx", ref _ic1572[452]), GetC(b_187, "vy", ref _ic1572[453]), GetC(b_187, "lock", ref _ic1572[454])), (Truthy(o_1548) ? Lit(ref _sh[96], _ln[96], GetC(o_1548, "y", ref _ic1572[455]), GetC(o_1548, "k", ref _ic1572[456])) : V.Null), under_1549, GetC(kid_206, "st", ref _ic1572[457]), cam_189);
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1580, int _argc1573, V i_1579, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
start0_186 = i_1579;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1587, int _argc1581, V _a1583, V _a1584, V _a1585, V _a1586, V[] _rest1582) => {
return Call(down_257, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1588, int _argc1589, V taps_1595, V T_1596, V _a1593, V _a1594, V[] _rest1590) => {
MC[] _mc1610 = _mc;
IC[] _ic1623 = _ic;
V c_1597 = default;
V hs_1598 = default;
double hh_1599 = 0;
V ti_1600 = default;
double k_1601 = 0;
if (_self1588.IsNullish) _self1588 = GlobalV;
c_1597 = Object_assign(NewObj(0).V, b_187);
hs_1598 = InvokeC(hoops_190, "map", ref _mc1610[118], Fn((V _arrowThis1609, int _argc1602, V o_1608, V _a1605, V _a1606, V _a1607, V[] _rest1603) => {
return Object_assign(NewObj(0).V, o_1608);
}, 1, "", true));
hh_1599 = (1D / 120D);
ti_1600 = InvokeC(hs_1598, "findIndex", ref _mc1610[119], Fn((V _arrowThis1618, int _argc1611, V q_1617, V _a1614, V _a1615, V _a1616, V[] _rest1612) => {
IC[] _ic1619 = _ic;
return (!(Truthy(GetC(q_1617, "scored", ref _ic1619[458]))) ? V.True : V.False);
}, 1, "", true));
k_1601 = 0D;
{
double tt_1620 = 0;
tt_1620 = 0D;
while (true) {
if (!(Lt(((V)(tt_1620)), T_1596))) break;
V r_1622 = default;
while ((Lt(((V)(k_1601)), GetLen(taps_1595)) && (tt_1620 >= (ToNum(GetIdx(taps_1595, k_1601)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1597, "lock", ref _ic1623[459]), 0D))) {
SetC(c_1597, "vy", ((V)((-KICK_32))), ref _ic1623[460]);
}
k_1601++;
}
r_1622 = Call(step_241, V.Undef, c_1597, hs_1598, ((V)(hh_1599)), spd_208, (false ? V.True : V.False));
if (Truthy(r_1622)) {
return ((SEqN(r_1622, 1D) && !(Truthy(GetC(GetK(hs_1598, ti_1600), "touched", ref _ic1623[461])))) ? ((V)(2D)) : r_1622);
}
tt_1620 = (tt_1620 + hh_1599);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_256, V.Undef);
return api_258;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic44[462]);
at_42 = InvokeC(L_41, "findIndex", ref _mc1624[121], Fn((V _arrowThis1632, int _argc1625, V x_1631, V _a1628, V _a1629, V _a1630, V[] _rest1626) => {
IC[] _ic1633 = _ic;
return (SEqS(GetC(x_1631, "id", ref _ic1633[463]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _mc1624[122], Fn((V _arrowThis1641, int _argc1634, V x_1640, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
IC[] _ic1642 = _ic;
return (SEqS(GetC(x_1640, "id", ref _ic1642[464]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _mc1624[124], Add(af_43, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_41, "splice", ref _mc1624[123], at_42, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
