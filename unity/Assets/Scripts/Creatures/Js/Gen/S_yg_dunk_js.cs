// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:167), called directly
        static double H564(double n_565) { return ((n_565 < 3D) ? 1D : 2D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(471);
_mc = NewMC(128);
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
MC[] _mc1629 = _mc;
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
InvokeC(YG_16, "add", ref _mc1629[123], NewObj(11).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("noScore", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self139, int _argc140, V ctx_146, V _a143, V _a144, V _a145, V[] _rest141) => {
MC[] _mc1368 = _mc;
IC[] _ic891 = _ic;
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
double BK_186 = 0;
double bk_187 = 0;
V start0_188 = default;
V b_189 = default;
V phase_190 = default;
V cam_191 = default;
V hoops_192 = default;
V coins_193 = default;
V smooth_194 = default;
V mult_195 = default;
V made_196 = default;
V real_197 = default;
V facing_198 = default;
V dead_199 = default;
V won_200 = default;
V tapped_201 = default;
V t_202 = default;
V trail_203 = default;
V trailT_204 = default;
V flapT_205 = default;
V denyT_206 = default;
V told_207 = default;
V kid_208 = default;
V wind_209 = default;
V spd_210 = default;
V dribU_211 = default;
V live_212 = default;
V crown_213 = default;
V bestRun_214 = default;
V ballIn_215 = default;
double lastTm_216 = 0;
V settled_217 = default;
V fly_218 = default;
V size_219 = default;
V multOf_220 = default;
V target_221 = default;
V X_222 = default;
V mkHoop_223 = default;
V nextHoop_224 = default;
V more_225 = default;
V HI_226 = default;
V GP_227 = default;
V GPH_228 = default;
V GB_229 = default;
V GBH_230 = default;
V GW_231 = default;
V GT_232 = default;
V OW_233 = default;
V sign_234 = default;
V @base_235 = default;
V pole_236 = default;
V drawHoop_237 = default;
V netD_238 = default;
V dropHoop_239 = default;
V pill_240 = default;
V pillXY_241 = default;
V speedFor_242 = default;
V step_243 = default;
V hit_244 = default;
V breakStreak_245 = default;
V scored_246 = default;
V spawnCoins_247 = default;
V react_248 = default;
V finish_249 = default;
V die_250 = default;
V champion_251 = default;
V rigAt_252 = default;
V dribble_253 = default;
V spotX_254 = default;
V updKid_255 = default;
V poseKid_256 = default;
V view_257 = default;
V reset_258 = default;
V down_259 = default;
V api_260 = default;
if (_self139.IsNullish) _self139 = GlobalV;
mkHoop_223 = Fn((V _self261, int _argc262, V i_268, V x_269, V y_270, V _a267, V[] _rest263) => {
IC[] _ic277 = _ic;
V k_271 = default;
double R_272 = 0;
V front_273 = default;
V face_274 = default;
double T_275 = 0;
V o_276 = default;
if (_self261.IsNullish) _self261 = GlobalV;
k_271 = Call(size_219, V.Undef, i_268);
R_272 = (RR_26 * ToNum(k_271));
front_273 = (GeN(i_268, FACE_29) ? V.True : V.False);
face_274 = Add(Add(x_269, ((V)(R_272))), ((V)(Min((7D * ToNum(k_271)), 8D))));
T_275 = (5D * ToNum(k_271));
o_276 = Lit(ref _sh[2], _ln[2], i_268, k_271, x_269, y_270, ((V)(R_272)), front_273, (SEqN(i_268, LAST_30) ? V.True : V.False), face_274, ((V)(T_275)), ((V)((ToNum(y_270) - (41D * ToNum(k_271))))), Add(y_270, ((V)((7D * ToNum(k_271))))), (Truthy(front_273) ? x_269 : Add(Add(face_274, ((V)(T_275))), ((V)((26D * ToNum(k_271)))))), (false ? V.True : V.False), (false ? V.True : V.False), ((V)(0D)));
SetC(o_276, "end", (Truthy(front_273) ? Add(x_269, ((V)(R_272))) : Add(face_274, ((V)(T_275)))), ref _ic277[12]);
SetC(o_276, "left", ((V)((Truthy(front_273) ? (ToNum(x_269) - (41D * ToNum(k_271))) : (ToNum(x_269) - R_272)))), ref _ic277[13]);
SetC(o_276, "right", (Truthy(front_273) ? Add(x_269, ((V)((41D * ToNum(k_271))))) : Add(GetC(o_276, "pole", ref _ic277[14]), ((V)((16D * ToNum(k_271)))))), ref _ic277[15]);
Call(drawHoop_237, V.Undef, o_276);
return o_276;
return default;
}, 3, "mkHoop", false);
nextHoop_224 = Fn((V _self278, int _argc279, V p_285, V _a282, V _a283, V _a284, V[] _rest280) => {
IC[] _ic291 = _ic;
V i_286 = default;
V k_287 = default;
double f_288 = 0;
double v_289 = 0;
double x_290 = 0;
if (_self278.IsNullish) _self278 = GlobalV;
if (!(Truthy(p_285))) {
return Call(mkHoop_223, V.Undef, start0_188, Call(cl_18, V.Undef, ((V)(((LW_152 * (1D - LEAD_153)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_286 = Add(GetC(p_285, "i", ref _ic291[16]), ((V)(1D)));
k_287 = Call(size_219, V.Undef, i_286);
f_288 = Min(1D, (ToNum(i_286) / REAL_28));
v_289 = (55D + (25D * f_288));
x_290 = ((ToNum(Add(GetC(p_285, "end", ref _ic291[17]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_288)) + (RR_26 * ToNum(k_287)));
return Call(mkHoop_223, V.Undef, i_286, ((V)(x_290)), (SEqN(i_286, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_285, "y", ref _ic291[18]), Call(rand_38, V.Undef, ((V)((-v_289))), ((V)(v_289)))), ((V)(Max(84D, ((41D * ToNum(k_287)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_225 = Fn((V _self292, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
MC[] _mc301 = _mc;
IC[] _ic300 = _ic;
V l_299 = default;
if (_self292.IsNullish) _self292 = GlobalV;
l_299 = GetIdx(hoops_192, (ToNum(GetLen(hoops_192)) - 1D));
if (LtN(GetC(l_299, "i", ref _ic300[19]), LAST_30)) {
PushC(hoops_192, ref _mc301[3], Call(nextHoop_224, V.Undef, l_299));
}
return default;
}, 0, "more", false);
sign_234 = Fn((V _self302, int _argc303, V g_309, V txt_310, V x_311, V y_312, V[] _rest304) => {
IC[] _ic316 = _ic;
double w_315 = 0;
V fill_313 = default;
V ink_314 = default;
if (_self302.IsNullish) _self302 = GlobalV;
fill_313 = (_argc303 > 4 ? _rest304[0] : V.Undef);
ink_314 = (_argc303 > 5 ? _rest304[1] : V.Undef);
w_315 = ((ToNum(GetLen(txt_310)) * 6.2) + 12D);
x_311 = Add(x_311, ((V)(((w_315 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[3], _ln[3], Call(r2_21, V.Undef, ((V)((ToNum(x_311) - (w_315 / 2D))))), Call(r2_21, V.Undef, ((V)((ToNum(y_312) - 8D)))), Call(r2_21, V.Undef, ((V)(w_315))), ((V)(16D)), ((V)(8D)), fill_313, HI_226, ((V)(1.5))), g_309);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[4], _ln[4], Call(r2_21, V.Undef, x_311), Call(r2_21, V.Undef, Add(y_312, ((V)(4D)))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), ((V)(11D)), ((V)("middle")), ink_314), g_309), "textContent", txt_310, ref _ic316[20]);
return default;
}, 6, "sign", false);
@base_235 = Fn((V _self317, int _argc318, V g_324, V o_325, V b0_326, V gy_327, V[] _rest319) => {
MC[] _mc339 = _mc;
IC[] _ic340 = _ic;
double fz_330 = 0;
V bw_328 = default;
V bh_329 = default;
if (_self317.IsNullish) _self317 = GlobalV;
bw_328 = (_argc318 > 4 ? _rest319[0] : V.Undef);
bh_329 = (_argc318 > 5 ? _rest319[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[5], _ln[5], Call(r2_21, V.Undef, b0_326), Call(r2_21, V.Undef, ((V)((ToNum(gy_327) - ToNum(bh_329))))), Call(r2_21, V.Undef, bw_328), Call(r2_21, V.Undef, bh_329), Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_329) / 2D), 5D)))), GB_229, HI_226, Call(OW_233, V.Undef, ((V)(1D)))), g_324);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[6], _ln[6], Call(r2_21, V.Undef, Add(b0_326, ((V)(2D)))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_327) - ToNum(bh_329)) + 1.5)))), Call(r2_21, V.Undef, ((V)((ToNum(bw_328) - 4D)))), Call(r2_21, V.Undef, ((V)((ToNum(bh_329) * 0.35)))), ((V)(2D)), GBH_230), g_324);
InvokeC(Arr(Add(b0_326, ((V)(7D))), ((V)((ToNum(Add(b0_326, bw_328)) - 7D)))), "forEach", ref _mc339[4], Fn((V _arrowThis338, int _argc331, V wx_337, V _a334, V _a335, V _a336, V[] _rest332) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[7], _ln[7], Call(r2_21, V.Undef, wx_337), Call(r2_21, V.Undef, ((V)((ToNum(gy_327) - 1.5)))), ((V)(3.2)), GW_231, HI_226, ((V)(1D))), g_324);
}, 1, "", true));
fz_330 = Min((ToNum(bh_329) * 0.78), 9D);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[8], _ln[8], Call(r2_21, V.Undef, Add(b0_326, ((V)((ToNum(bw_328) / 2D))))), Call(r2_21, V.Undef, ((V)(((ToNum(gy_327) - (ToNum(bh_329) * 0.42)) + (fz_330 * 0.36))))), ((V)("Fredoka, Nunito, sans-serif")), ((V)(700D)), Call(r2_21, V.Undef, ((V)(fz_330))), ((V)("middle")), ((V)("#4a2f00"))), g_324), "textContent", ((V)(ToStrS(Add(GetC(o_325, "i", ref _ic340[21]), ((V)(1D)))))), ref _ic340[22]);
return default;
}, 6, "base", false);
pole_236 = Fn((V _self341, int _argc342, V g_348, V x_349, V y_350, V pw_351, V[] _rest343) => {
V ph_352 = default;
V sk_353 = default;
if (_self341.IsNullish) _self341 = GlobalV;
ph_352 = (_argc342 > 4 ? _rest343[0] : V.Undef);
sk_353 = (_argc342 > 5 ? _rest343[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[9], _ln[9], Call(r2_21, V.Undef, ((V)((ToNum(x_349) - (ToNum(pw_351) / 2D))))), Call(r2_21, V.Undef, y_350), Call(r2_21, V.Undef, pw_351), Call(r2_21, V.Undef, ph_352), GP_227, HI_226, Call(OW_233, V.Undef, sk_353)), g_348);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[10], _ln[10], Call(r2_21, V.Undef, ((V)(((ToNum(x_349) - (ToNum(pw_351) / 2D)) + (ToNum(pw_351) * 0.18))))), Call(r2_21, V.Undef, Add(y_350, ((V)(1D)))), Call(r2_21, V.Undef, ((V)((ToNum(pw_351) * 0.22)))), Call(r2_21, V.Undef, ((V)((ToNum(ph_352) - 2D)))), GPH_228, ((V)(0.7))), g_348);
return default;
}, 6, "pole", false);
drawHoop_237 = Fn((V _self354, int _argc355, V o_361, V _a358, V _a359, V _a360, V[] _rest356) => {
MC[] _mc407 = _mc;
IC[] _ic374 = _ic;
V g_362 = default;
V k_363 = default;
double gy_364 = 0;
double sk_365 = 0;
V L_366 = default;
V ow_367 = default;
V ry_368 = default;
V rb_369 = default;
V rf_370 = default;
double wb_371 = 0;
double wf_372 = 0;
V f_373 = default;
if (_self354.IsNullish) _self354 = GlobalV;
g_362 = SetC(o_361, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_172), ref _ic374[23]);
k_363 = GetC(o_361, "k", ref _ic374[24]);
gy_364 = GROUND_24;
sk_365 = System.Math.Sqrt(ToNum(k_363));
L_366 = Fn((V _arrowThis382, int _argc375, V x_381, V _a378, V _a379, V _a380, V[] _rest376) => {
IC[] _ic383 = _ic;
return ((V)((ToNum(x_381) - ToNum(GetC(o_361, "x", ref _ic383[25])))));
}, 1, "", true);
ow_367 = Call(OW_233, V.Undef, ((V)(sk_365)));
if (!(Truthy(GetC(o_361, "front", ref _ic374[26])))) {
V px_384 = default;
double pw_385 = 0;
double armY_386 = 0;
V bx_387 = default;
double bw_388 = 0;
double bh_389 = 0;
double b0_390 = 0;
double ph_391 = 0;
V brace_392 = default;
double aw_393 = 0;
JsStrBuf arms_394 = null;
V x0_395 = default;
V w_396 = default;
V y0_397 = default;
double h_398 = 0;
px_384 = Call(L_366, V.Undef, GetC(o_361, "pole", ref _ic374[27]));
pw_385 = (3D + (1.6 * ToNum(k_363)));
armY_386 = (ToNum(GetC(o_361, "y", ref _ic374[28])) - (19D * ToNum(k_363)));
bx_387 = Call(L_366, V.Undef, Add(GetC(o_361, "face", ref _ic374[29]), GetC(o_361, "T", ref _ic374[30])));
bw_388 = (40D * ToNum(k_363));
bh_389 = (11D * sk_365);
b0_390 = (ToNum(px_384) - (bw_388 * 0.62));
ph_391 = (((gy_364 - armY_386) + (10D * ToNum(k_363))) - (bh_389 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[11], _ln[11], Call(r2_21, V.Undef, ((V)((ToNum(px_384) - (bw_388 * 0.12))))), ((V)((gy_364 + 3D))), Call(r2_21, V.Undef, ((V)((bw_388 * 0.6)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_362);
brace_392 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_384)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_364 - bh_389) - (34D * ToNum(k_363))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_390 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_364 - (bh_389 * 0.6)))))).End()));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], brace_392, HI_226, Call(r2_21, V.Undef, ((V)(((pw_385 * 0.55) + (2D * ToNum(ow_367)))))), ((V)("round"))), g_362);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], brace_392, GT_232, Call(r2_21, V.Undef, ((V)((pw_385 * 0.55)))), ((V)("round"))), g_362);
Call(pole_236, V.Undef, g_362, px_384, ((V)((armY_386 - (10D * ToNum(k_363))))), ((V)(pw_385)), ((V)(ph_391)), ((V)(sk_365)));
aw_393 = Max((1.5 / s_151), (2.2 * sk_365));
arms_394 = new JsStrBuf("");
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _mc407[5], Fn((V _arrowThis406, int _argc399, V dy_405, V _a402, V _a403, V _a404, V[] _rest400) => {
arms_394.S("M").V(Call(r2_21, V.Undef, bx_387)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_386 + (ToNum(dy_405) * ToNum(k_363))))))).S("L").V(Call(r2_21, V.Undef, px_384)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_386 + ((ToNum(dy_405) - 3D) * ToNum(k_363)))))));
return default;
}, 1, "", true));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[14], _ln[14], ((V)(arms_394.Str)), HI_226, Call(r2_21, V.Undef, ((V)((aw_393 + (2D * ToNum(ow_367)))))), ((V)("round"))), g_362);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[15], _ln[15], ((V)(arms_394.Str)), GT_232, Call(r2_21, V.Undef, ((V)(aw_393))), ((V)("round"))), g_362);
Call(@base_235, V.Undef, g_362, o_361, ((V)(b0_390)), ((V)(gy_364)), ((V)(bw_388)), ((V)(bh_389)));
if (SEqN(GetC(o_361, "i", ref _ic374[31]), REAL_28)) {
Call(sign_234, V.Undef, g_362, ((V)("Real size!")), px_384, ((V)(((gy_364 - bh_389) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_395 = Call(L_366, V.Undef, GetC(o_361, "face", ref _ic374[32]));
w_396 = GetC(o_361, "T", ref _ic374[33]);
y0_397 = GetC(o_361, "top", ref _ic374[34]);
h_398 = (ToNum(GetC(o_361, "bot", ref _ic374[35])) - ToNum(GetC(o_361, "top", ref _ic374[36])));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[16], _ln[16], Call(r2_21, V.Undef, GetC(o_361, "RR", ref _ic374[37])), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "y", ref _ic374[38])) - (1.5 * ToNum(k_363)))))), Call(r2_21, V.Undef, ((V)(((ToNum(x0_395) - ToNum(GetC(o_361, "RR", ref _ic374[39]))) + (1D / s_151))))), Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_363))))), GT_232, HI_226, ow_367), g_362);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[17], _ln[17], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "RR", ref _ic374[40])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_361, "y", ref _ic374[41]))).S("L").V(Call(r2_21, V.Undef, Add(x0_395, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_361, "y", ref _ic374[42]), ((V)((6D * ToNum(k_363))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_395, ((V)((1D / s_151)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_361, "y", ref _ic374[43]), ((V)((3D * ToNum(k_363))))))).S("Z").End())), GT_232, HI_226, ow_367, ((V)("round"))), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[18], _ln[18], Call(r2_21, V.Undef, x0_395), Call(r2_21, V.Undef, y0_397), Call(r2_21, V.Undef, w_396), Call(r2_21, V.Undef, ((V)(h_398))), Call(r2_21, V.Undef, ((V)(Min((ToNum(w_396) / 2D), 2.5)))), ((V)((Truthy(GetC(o_361, "gold", ref _ic374[44])) ? "url(#dkGold)" : "#fffdf5"))), HI_226, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.4 * sk_365)))))), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[19], _ln[19], Call(r2_21, V.Undef, x0_395), Call(r2_21, V.Undef, Add(y0_397, ((V)((h_398 * 0.52))))), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(w_396) * 0.35))))), Call(r2_21, V.Undef, ((V)((h_398 * 0.3)))), GT_232), g_362);
} else {
double pw_408 = 0;
double bw_409 = 0;
double bh_410 = 0;
V py_411 = default;
double ph_412 = 0;
V lw_413 = default;
pw_408 = (3D + (1.6 * ToNum(k_363)));
bw_409 = (34D * ToNum(k_363));
bh_410 = (11D * sk_365);
py_411 = Add(GetC(o_361, "top", ref _ic374[45]), ((V)((20D * ToNum(k_363)))));
ph_412 = ((gy_364 - ToNum(py_411)) - (bh_410 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[20], _ln[20], ((V)(0D)), ((V)((gy_364 + 3D))), Call(r2_21, V.Undef, ((V)((bw_409 * 0.75)))), ((V)(3.5)), ((V)("#5a3a20")), ((V)(0.16))), g_362);
Call(pole_236, V.Undef, g_362, ((V)(0D)), py_411, ((V)(pw_408)), ((V)(ph_412)), ((V)(sk_365)));
Call(@base_235, V.Undef, g_362, o_361, ((V)(((-bw_409) / 2D))), ((V)(gy_364)), ((V)(bw_409)), ((V)(bh_410)));
if (SEqN(GetC(o_361, "i", ref _ic374[46]), FACE_29)) {
Call(sign_234, V.Undef, g_362, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_364 - bh_410) - 18D))), ((V)("#ff8fb8")), ((V)("#4b1a3a")));
}
if (Truthy(GetC(o_361, "gold", ref _ic374[47]))) {
Call(sign_234, V.Undef, g_362, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_364 - bh_410) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_413 = Call(r2_21, V.Undef, ((V)(Max((2D / s_151), (2.2 * sk_365)))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[21], _ln[21], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_363))))), Call(r2_21, V.Undef, GetC(o_361, "top", ref _ic374[48])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "bot", ref _ic374[49])) - ToNum(GetC(o_361, "top", ref _ic374[50])))))), ((V)(3D)), ((V)((Truthy(GetC(o_361, "gold", ref _ic374[51])) ? "url(#dkGold)" : "#fffdf5"))), HI_226, Call(r2_21, V.Undef, Add(lw_413, ((V)((2D * ToNum(ow_367))))))), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[22], _ln[22], Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_363))))), Call(r2_21, V.Undef, GetC(o_361, "top", ref _ic374[52])), Call(r2_21, V.Undef, ((V)((82D * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "bot", ref _ic374[53])) - ToNum(GetC(o_361, "top", ref _ic374[54])))))), ((V)(3D)), ((V)("none")), GT_232, lw_413), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[23], _ln[23], Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "y", ref _ic374[55])) - (20D * ToNum(k_363)))))), Call(r2_21, V.Undef, ((V)((26D * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((19D * ToNum(k_363))))), ((V)("none")), GT_232, Call(r2_21, V.Undef, ((V)(Max((1.5 / s_151), (1.6 * sk_365)))))), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "y", ref _ic374[56])) - (4D * ToNum(k_363)))))), Call(r2_21, V.Undef, ((V)((10D * ToNum(k_363))))), Call(r2_21, V.Undef, ((V)((4D * ToNum(k_363))))), GT_232, HI_226, ow_367), g_362);
if (Truthy(GetC(o_361, "gold", ref _ic374[57]))) {
V y_414 = default;
V tr_415 = default;
y_414 = GetC(o_361, "top", ref _ic374[58]);
tr_415 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_414)).S(")").End()))), g_362);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[26], _ln[26], ((V)((-9D))), ((V)((-5D))), ((V)(18D)), ((V)(5D)), ((V)(1.5)), ((V)("#ffd84a")), HI_226, ((V)(1.4))), tr_415);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[27], _ln[27], ((V)((-2D))), ((V)((-11D))), ((V)(4D)), ((V)(6D)), ((V)("#ffd84a")), HI_226, ((V)(1D))), tr_415);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[28], _ln[28], ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z")), ((V)("#ffd84a")), HI_226, ((V)(1.4))), tr_415);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc407[6], Fn((V _arrowThis423, int _argc416, V sd_422, V _a419, V _a420, V _a421, V[] _rest417) => {
return Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[29], _ln[29], ((V)((ToNum(sd_422) * 12D))), ((V)((-21D))), ((V)(4D)), ((V)("none")), HI_226, ((V)(1.4))), tr_415);
}, 1, "", true));
{
double i_424 = 0;
i_424 = 0D;
while (true) {
if (!((i_424 < 5D))) break;
double a_426 = 0;
double x_427 = 0;
double yy_428 = 0;
a_426 = (i_424 * 1.26);
x_427 = (FdLibm.Cos(a_426) * 48D);
yy_428 = (10D + (FdLibm.Sin(a_426) * 30D));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[30], _ln[30], ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_427)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_428)))).S(")").End())), ((V)("#fff6a8"))), tr_415);
i_424++;
}
}
}
}
ry_368 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_361, "RR", ref _ic374[59])) * 0.24))));
rb_369 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_361, "RR", ref _ic374[60]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_361, "y", ref _ic374[61]))).S("A").V(Call(r2_21, V.Undef, GetC(o_361, "RR", ref _ic374[62]))).S(" ").V(ry_368).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_361, "RR", ref _ic374[63]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_361, "y", ref _ic374[64]))).End()));
rf_370 = ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_361, "RR", ref _ic374[65]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_361, "y", ref _ic374[66]))).S("A").V(Call(r2_21, V.Undef, GetC(o_361, "RR", ref _ic374[67]))).S(" ").V(ry_368).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_361, "RR", ref _ic374[68]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_361, "y", ref _ic374[69]))).End()));
wb_371 = Max((2D / s_151), (ToNum(GetC(o_361, "RR", ref _ic374[70])) * 0.16));
wf_372 = Max((2.5 / s_151), (ToNum(GetC(o_361, "RR", ref _ic374[71])) * 0.18));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[31], _ln[31], rb_369, ((V)("none")), HI_226, Call(r2_21, V.Undef, ((V)((wb_371 + (2D * ToNum(ow_367)))))), ((V)("round"))), g_362);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[32], _ln[32], rb_369, ((V)("none")), ((V)("#c98f14")), Call(r2_21, V.Undef, ((V)(wb_371))), ((V)("round"))), g_362);
f_373 = SetC(o_361, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_178), ref _ic374[72]);
SetC(o_361, "net", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[33], _ln[33], Call(netD_238, V.Undef, o_361), ((V)("none")), ((V)("#ffffff")), ((V)(0.95)), Call(r2_21, V.Undef, ((V)(Max((1D / s_151), (ToNum(GetC(o_361, "RR", ref _ic374[73])) * 0.06))))), ((V)("round"))), f_373), ref _ic374[74]);
SetC(o_361, "netSw", ((V)(0D)), ref _ic374[75]);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[34], _ln[34], rf_370, ((V)("none")), HI_226, Call(r2_21, V.Undef, ((V)((wf_372 + (2D * ToNum(ow_367)))))), ((V)("round"))), f_373);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[35], _ln[35], rf_370, ((V)("none")), ((V)("#ffcf33")), Call(r2_21, V.Undef, ((V)(wf_372))), ((V)("round"))), f_373);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[36], _ln[36], rf_370, ((V)("none")), ((V)("#fff3b0")), Call(r2_21, V.Undef, ((V)((wf_372 * 0.3)))), ((V)("round")), ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, ((V)(((-wf_372) * 0.22))))).S(")").End()))), f_373);
return default;
}, 1, "drawHoop", false);
netD_238 = Fn((V _self429, int _argc430, V o_436, V _a433, V _a434, V _a435, V[] _rest431) => {
IC[] _ic443 = _ic;
V R_437 = default;
V y_438 = default;
V sw_439 = default;
double d_440 = 0;
double bw_441 = 0;
JsStrBuf p_442 = null;
if (_self429.IsNullish) _self429 = GlobalV;
R_437 = GetC(o_436, "RR", ref _ic443[76]);
y_438 = GetC(o_436, "y", ref _ic443[77]);
sw_439 = GetC(o_436, "sway", ref _ic443[78]);
d_440 = ((ToNum(R_437) * 1.15) * (1D + (ToNum(sw_439) * 0.25)));
bw_441 = ((ToNum(R_437) * 0.58) * (1D - (ToNum(sw_439) * 0.15)));
p_442 = JsStrBuf.Local("");
{
double i_444 = 0;
i_444 = 0D;
while (true) {
if (!((i_444 <= 6D))) break;
double u_446 = 0;
u_446 = (i_444 / 6D);
p_442.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_437)) + ((2D * ToNum(R_437)) * u_446)))))).S(" ").V(Call(r2_21, V.Undef, y_438)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_441) + ((2D * bw_441) * u_446)) + ((ToNum(sw_439) * ToNum(R_437)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_438, ((V)(d_440)))));
i_444++;
}
}
{
double j_447 = 0;
j_447 = 1D;
while (true) {
if (!((j_447 <= 2D))) break;
double f_449 = 0;
V w_450 = default;
f_449 = (j_447 / 3D);
w_450 = Call(lerp_19, V.Undef, R_437, ((V)(bw_441)), ((V)(f_449)));
p_442.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_450)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_438, ((V)((d_440 * f_449)))))).S("L").V(Call(r2_21, V.Undef, w_450)).S(" ").V(Call(r2_21, V.Undef, Add(y_438, ((V)((d_440 * f_449))))));
j_447++;
}
}
return ((V)(p_442.Str));
return default;
}, 1, "netD", false);
dropHoop_239 = Fn((V _self451, int _argc452, V o_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc460 = _mc;
IC[] _ic459 = _ic;
if (_self451.IsNullish) _self451 = GlobalV;
InvokeC(GetC(o_458, "gB", ref _ic459[79]), "remove", ref _mc460[7]);
InvokeC(GetC(o_458, "gF", ref _ic459[80]), "remove", ref _mc460[8]);
return default;
}, 1, "dropHoop", false);
pill_240 = Fn((V _self461, int _argc462, V _a464, V _a465, V _a466, V _a467, V[] _rest463) => {
MC[] _mc470 = _mc;
IC[] _ic469 = _ic;
V o_468 = default;
if (_self461.IsNullish) _self461 = GlobalV;
o_468 = Call(target_221, V.Undef);
InvokeC(ctx_146, "timer", ref _mc470[9], ((V)(JsStrBuf.Begin().S((GtN(mult_195, 1D) ? "\u00d72 \u00b7 " : "")).V((Truthy(o_468) ? Add(GetC(o_468, "i", ref _ic469[81]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())), ((V)("hoop")));
return default;
}, 0, "pill", false);
pillXY_241 = FnTup((V _self471, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
MC[] _mc483 = _mc;
IC[] _ic482 = _ic;
if (_self471.IsNullish) _self471 = GlobalV;
try {
V st_478 = default;
V p_479 = default;
V r_480 = default;
V R_481 = default;
st_478 = GetC(fg_148, "parentNode", ref _ic482[82]);
p_479 = InvokeC(st_478, "querySelector", ref _mc483[10], ((V)(".yg-score")));
r_480 = (p_479 is var _t484 && !Truthy(_t484) ? _t484 : InvokeC(p_479, "getBoundingClientRect", ref _mc483[11]));
R_481 = InvokeC(st_478, "getBoundingClientRect", ref _mc483[12]);
if (Truthy(((r_480 is var _t485 && !Truthy(_t485) ? _t485 : (GtN(GetC(r_480, "width", ref _ic482[83]), 0D) ? V.True : V.False)) is var _t486 && !Truthy(_t486) ? _t486 : (GtN(GetC(R_481, "width", ref _ic482[84]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_480, "left", ref _ic482[85]), ((V)((ToNum(GetC(r_480, "width", ref _ic482[86])) / 2D))))) - ToNum(GetC(R_481, "left", ref _ic482[87]))) / ToNum(GetC(R_481, "width", ref _ic482[88]))) * ToNum(W_149)))), ((V)((((ToNum(Add(GetC(r_480, "top", ref _ic482[89]), ((V)((ToNum(GetC(r_480, "height", ref _ic482[90])) / 2D))))) - ToNum(GetC(R_481, "top", ref _ic482[91]))) / ToNum(GetC(R_481, "height", ref _ic482[92]))) * ToNum(H_150)))));
}
} catch (System.Exception _ex487) {
V e_488 = default;
e_488 = Caught(_ex487);

}
return new Tup(((V)((ToNum(W_149) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_243 = Fn((V _self489, int _argc490, V b_496, V hs_497, V h_498, V @base_499, V[] _rest491) => {
MC[] _mc506 = _mc;
IC[] _ic504 = _ic;
double r_501 = 0;
V py_502 = default;
double res_503 = 0;
V lv_500 = default;
if (_self489.IsNullish) _self489 = GlobalV;
lv_500 = (_argc490 > 4 ? _rest491[0] : V.Undef);
r_501 = RB_25;
py_502 = GetC(b_496, "y", ref _ic504[93]);
if (GtN(GetC(b_496, "free", ref _ic504[94]), 0D)) {
OpSetC(b_496, "free", 1, h_498, ref _ic504[95]);
if (LeN(GetC(b_496, "free", ref _ic504[96]), 0D)) {
SetC(b_496, "kx", ((V)((ToNum(GetC(b_496, "vx", ref _ic504[97])) - ToNum(@base_499)))), ref _ic504[98]);
}
} else {
OpSetC(b_496, "kx", 2, ((V)(Pow(0.1, ToNum(h_498)))), ref _ic504[99]);
SetC(b_496, "vx", (Truthy(GetC(b_496, "dead", ref _ic504[102])) ? ((V)((ToNum(GetC(b_496, "vx", ref _ic504[100])) * 0.995))) : Add(@base_499, GetC(b_496, "kx", ref _ic504[101]))), ref _ic504[103]);
}
SetC(b_496, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_496, "vy", ref _ic504[104]), ((V)((GRAV_31 * ToNum(h_498))))))))), ref _ic504[105]);
OpSetC(b_496, "x", 0, ((V)((ToNum(GetC(b_496, "vx", ref _ic504[106])) * ToNum(h_498)))), ref _ic504[107]);
OpSetC(b_496, "y", 0, ((V)((ToNum(GetC(b_496, "vy", ref _ic504[108])) * ToNum(h_498)))), ref _ic504[109]);
OpSetC(b_496, "rot", 0, ((V)(((ToNum(GetC(b_496, "vx", ref _ic504[110])) * ToNum(h_498)) / r_501))), ref _ic504[111]);
if (GtN(GetC(b_496, "y", ref _ic504[112]), (GROUND_24 - r_501))) {
SetC(b_496, "y", ((V)((GROUND_24 - r_501))), ref _ic504[113]);
if (GtN(GetC(b_496, "vy", ref _ic504[114]), 0D)) {
if (Truthy((lv_500 is var _t505 && !Truthy(_t505) ? _t505 : (GtN(GetC(b_496, "vy", ref _ic504[115]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _mc506[13]);
}
SetC(b_496, "vy", ((V)(((-ToNum(GetC(b_496, "vy", ref _ic504[116]))) * 0.5))), ref _ic504[117]);
}
}
if (LtN(GetC(b_496, "y", ref _ic504[118]), r_501)) {
SetC(b_496, "y", ((V)(r_501)), ref _ic504[119]);
SetC(b_496, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_496, "vy", ref _ic504[120]))) * 0.3))), ref _ic504[121]);
}
if ((GeN(GetC(b_496, "lock", ref _ic504[122]), 0D) && GtN(OpSetC(b_496, "lockT", 0, h_498, ref _ic504[123]), 3D))) {
SetC(b_496, "lock", ((V)((-1D))), ref _ic504[124]);
}
res_503 = 0D;
{
foreach (V _k507 in new JsIter(hs_497)) {
V o_508 = default;
o_508 = _k507;
JsStrBuf why_509 = null;
if ((GtN(Add(GetC(b_496, "x", ref _ic504[125]), ((V)(r_501))), ((ToNum(GetC(o_508, "x", ref _ic504[126])) - ToNum(GetC(o_508, "RR", ref _ic504[127]))) - 8D)) && Lt(((V)((ToNum(GetC(b_496, "x", ref _ic504[128])) - r_501))), Add(GetC(o_508, "end", ref _ic504[129]), ((V)(8D)))))) {
double rt_510 = 0;
rt_510 = (ToNum(GetC(o_508, "RR", ref _ic504[130])) * 0.09);
Call(hit_244, V.Undef, b_496, ((V)((ToNum(GetC(o_508, "x", ref _ic504[131])) - ToNum(GetC(o_508, "RR", ref _ic504[132]))))), GetC(o_508, "y", ref _ic504[133]), ((V)((ToNum(GetC(o_508, "x", ref _ic504[134])) - ToNum(GetC(o_508, "RR", ref _ic504[135]))))), GetC(o_508, "y", ref _ic504[136]), ((V)((r_501 + rt_510))), ((V)(0.55)), o_508, @base_499, lv_500, (false ? V.True : V.False));
Call(hit_244, V.Undef, b_496, Add(GetC(o_508, "x", ref _ic504[137]), GetC(o_508, "RR", ref _ic504[138])), GetC(o_508, "y", ref _ic504[139]), Add(GetC(o_508, "x", ref _ic504[140]), GetC(o_508, "RR", ref _ic504[141])), GetC(o_508, "y", ref _ic504[142]), ((V)((r_501 + rt_510))), ((V)(0.55)), o_508, @base_499, lv_500, (false ? V.True : V.False));
if (!(Truthy(GetC(o_508, "front", ref _ic504[143])))) {
Call(hit_244, V.Undef, b_496, GetC(o_508, "face", ref _ic504[144]), GetC(o_508, "top", ref _ic504[145]), Add(GetC(o_508, "face", ref _ic504[146]), GetC(o_508, "T", ref _ic504[147])), GetC(o_508, "bot", ref _ic504[148]), ((V)(r_501)), ((V)(0.5)), o_508, @base_499, lv_500, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_508, "scored", ref _ic504[149]) is var _t511 && Truthy(_t511) ? _t511 : GetC(b_496, "dead", ref _ic504[150])) is var _t512 && Truthy(_t512) ? _t512 : ((V)(res_503))))) {
continue;
}
if ((((Lt(py_502, GetC(o_508, "y", ref _ic504[151])) && Ge(GetC(b_496, "y", ref _ic504[152]), GetC(o_508, "y", ref _ic504[153]))) && GtN(GetC(b_496, "vy", ref _ic504[154]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_496, "x", ref _ic504[155])) - ToNum(GetC(o_508, "x", ref _ic504[156])))))), GetC(o_508, "RR", ref _ic504[157])))) {
SetC(o_508, "scored", (true ? V.True : V.False), ref _ic504[158]);
res_503 = 1D;
if (SEq(GetC(b_496, "lock", ref _ic504[159]), GetC(o_508, "i", ref _ic504[160]))) {
SetC(b_496, "lock", ((V)((-1D))), ref _ic504[161]);
}
if (Truthy(lv_500)) {
Call(scored_246, V.Undef, o_508);
}
continue;
}
why_509 = JsStrBuf.Local("");
if ((SEq(GetC(b_496, "lock", ref _ic504[162]), GetC(o_508, "i", ref _ic504[163])) && Gt(GetC(b_496, "y", ref _ic504[164]), Add(GetC(o_508, "y", ref _ic504[165]), ((V)(r_501)))))) {
why_509.Set((Truthy(GetC(o_508, "rim", ref _ic504[166])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_496, "y", ref _ic504[167])) - r_501))), GetC(o_508, "y", ref _ic504[168])) && GtN(GetC(b_496, "x", ref _ic504[169]), (ToNum(GetC(o_508, "x", ref _ic504[170])) - ToNum(GetC(o_508, "RR", ref _ic504[171])))))) {
why_509.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_496, "x", ref _ic504[172])) - r_501))), Add(GetC(o_508, "end", ref _ic504[173]), ((V)(2D))))) {
why_509.Set((Truthy(GetC(o_508, "front", ref _ic504[176])) ? "Too far!" : (Lt(GetC(b_496, "y", ref _ic504[174]), GetC(o_508, "top", ref _ic504[175])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_509.Str).Length != 0)) {
res_503 = (-1D);
if (Truthy(lv_500)) {
Call(die_250, V.Undef, o_508, ((V)(why_509.Str)));
}
}
}
}
return ((V)(res_503));
return default;
}, 5, "step", false);
hit_244 = Fn((V _self513, int _argc514, V b_520, V x0_521, V y0_522, V x1_523, V[] _rest515) => {
MC[] _mc541 = _mc;
IC[] _ic537 = _ic;
V cx_531 = default;
V cy_532 = default;
double nx_533 = 0;
double ny_534 = 0;
double d_535 = 0;
double vn_536 = 0;
V y1_524 = default;
V m_525 = default;
V e_526 = default;
V o_527 = default;
V @base_528 = default;
V lv_529 = default;
V board_530 = default;
if (_self513.IsNullish) _self513 = GlobalV;
y1_524 = (_argc514 > 4 ? _rest515[0] : V.Undef);
m_525 = (_argc514 > 5 ? _rest515[1] : V.Undef);
e_526 = (_argc514 > 6 ? _rest515[2] : V.Undef);
o_527 = (_argc514 > 7 ? _rest515[3] : V.Undef);
@base_528 = (_argc514 > 8 ? _rest515[4] : V.Undef);
lv_529 = (_argc514 > 9 ? _rest515[5] : V.Undef);
board_530 = (_argc514 > 10 ? _rest515[6] : V.Undef);
cx_531 = Call(cl_18, V.Undef, GetC(b_520, "x", ref _ic537[177]), x0_521, x1_523);
cy_532 = Call(cl_18, V.Undef, GetC(b_520, "y", ref _ic537[178]), y0_522, y1_524);
nx_533 = (ToNum(GetC(b_520, "x", ref _ic537[179])) - ToNum(cx_531));
ny_534 = (ToNum(GetC(b_520, "y", ref _ic537[180])) - ToNum(cy_532));
d_535 = Hypot(nx_533, ny_534);
if (Ge(((V)(d_535)), m_525)) {
return default;
}
if ((d_535 < 0.000001)) {
nx_533 = (-1D);
ny_534 = 0D;
SetC(b_520, "x", ((V)((ToNum(x0_521) - ToNum(m_525)))), ref _ic537[181]);
} else {
nx_533 = (nx_533 / d_535);
ny_534 = (ny_534 / d_535);
OpSetC(b_520, "x", 0, ((V)((nx_533 * (ToNum(m_525) - d_535)))), ref _ic537[182]);
OpSetC(b_520, "y", 0, ((V)((ny_534 * (ToNum(m_525) - d_535)))), ref _ic537[183]);
}
vn_536 = ((ToNum(GetC(b_520, "vx", ref _ic537[184])) * nx_533) + (ToNum(GetC(b_520, "vy", ref _ic537[185])) * ny_534));
if ((vn_536 >= 0D)) {
return default;
}
OpSetC(b_520, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_526)) * vn_536) * nx_533))), ref _ic537[186]);
OpSetC(b_520, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_526)) * vn_536) * ny_534))), ref _ic537[187]);
if (Truthy((board_530 is var _t538 && !Truthy(_t538) ? _t538 : ((nx_533 < (-0.7)) ? V.True : V.False)))) {
SetC(b_520, "free", ((V)(0.55)), ref _ic537[188]);
SetC(b_520, "vx", ((V)(Max(ToNum(GetC(b_520, "vx", ref _ic537[189])), (-75D)))), ref _ic537[190]);
}
if (GtN(GetC(b_520, "free", ref _ic537[191]), 0D)) {
SetC(b_520, "kx", ((V)(0D)), ref _ic537[192]);
} else {
SetC(b_520, "kx", ((V)((ToNum(GetC(b_520, "vx", ref _ic537[193])) - ToNum(@base_528)))), ref _ic537[194]);
}
SetC(o_527, "touched", (true ? V.True : V.False), ref _ic537[195]);
if (Truthy(board_530)) {
SetC(o_527, "board", (true ? V.True : V.False), ref _ic537[196]);
} else {
SetC(o_527, "rim", (true ? V.True : V.False), ref _ic537[197]);
}
if (!(Truthy(GetC(o_527, "scored", ref _ic537[198])))) {
if (!SEq(GetC(b_520, "lock", ref _ic537[199]), GetC(o_527, "i", ref _ic537[200]))) {
SetC(b_520, "lock", GetC(o_527, "i", ref _ic537[201]), ref _ic537[202]);
SetC(b_520, "lockT", ((V)(0D)), ref _ic537[203]);
}
if (Truthy((lv_529 is var _t539 && !Truthy(_t539) ? _t539 : (!(Truthy(GetC(o_527, "broke", ref _ic537[204]))) ? V.True : V.False)))) {
SetC(o_527, "broke", (true ? V.True : V.False), ref _ic537[205]);
Call(breakStreak_245, V.Undef);
}
}
if (Truthy((lv_529 is var _t540 && !Truthy(_t540) ? _t540 : (((-vn_536) > 50D) ? V.True : V.False)))) {
if (Truthy(board_530)) {
InvokeC(SFX_22, "thud", ref _mc541[14]);
} else {
InvokeC(SFX_22, "clang", ref _mc541[15]);
}
}
return default;
}, 11, "hit", false);
breakStreak_245 = Fn((V _self542, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc549 = _mc;
if (_self542.IsNullish) _self542 = GlobalV;
if ((!(Truthy(smooth_194)) && SEqN(mult_195, 1D))) {
return default;
}
if (GtN(mult_195, 1D)) {
InvokeC(SFX_22, "miss", ref _mc549[16]);
InvokeC(ctx_146, "toast", ref _mc549[17], ((V)("Double lost")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffb3c0")));
}
smooth_194 = ((V)(0D));
mult_195 = ((V)(1D));
Call(pill_240, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_246 = Fn((V _self550, int _argc551, V o_557, V _a554, V _a555, V _a556, V[] _rest552) => {
MC[] _mc580 = _mc;
IC[] _ic562 = _ic;
V smoothNow_558 = default;
V sx_559 = default;
double sy_560 = 0;
double got_561 = 0;
if (_self550.IsNullish) _self550 = GlobalV;
SetC(o_557, "sway", ((V)(1D)), ref _ic562[206]);
PostInc(ref made_196, 1D);
smoothNow_558 = (!(Truthy(GetC(o_557, "touched", ref _ic562[207]))) ? V.True : V.False);
sx_559 = Call(X_222, V.Undef, GetC(o_557, "x", ref _ic562[208]));
sy_560 = (ToNum(GetC(o_557, "y", ref _ic562[209])) * s_151);
if (Truthy(smoothNow_558)) {
double m_563 = 0;
PostInc(ref smooth_194, 1D);
m_563 = H564(ToNum(smooth_194));
if (Gt(((V)(m_563)), mult_195)) {
mult_195 = ((V)(m_563));
Call(GV("setTimeout", ref _ic562[210]), V.Undef, Fn((V _arrowThis579, int _argc573, V _a575, V _a576, V _a577, V _a578, V[] _rest574) => {
return Invoke(ctx_146, "toast", ((V)("Double coins!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_146, "toast", ref _mc580[18], ((V)((GtN(mult_195, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_194).S("/3").End()))), sx_559, ((V)((sy_560 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_146, "burst", sx_559, ((V)(sy_560)), ((V)("star")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)(110D)), ((V)(0.6)), ((V)(160D))));
}
if (Truthy(GetC(YG_16, "pay", ref _ic562[211]))) {
InvokeC(GetC(YG_16, "pay", ref _ic562[212]), "hit", ref _mc580[19], ((V)((GtN(mult_195, 1D) ? 1D : 0D))), sx_559, ((V)((sy_560 - 68D))));
}
got_561 = (COIN_36 * ToNum(mult_195));
coins_193 = Add(coins_193, ((V)(got_561)));
Call(spawnCoins_247, V.Undef, sx_559, ((V)(sy_560)), ((V)(got_561)));
InvokeC(SFX_22, "swish", ref _mc580[20]);
Call(GV("setTimeout", ref _ic562[215]), V.Undef, GetC(SFX_22, "score", ref _ic562[214]), ((V)(80D)));
Call(react_248, V.Undef, ((V)("cheer")), smoothNow_558);
if ((SEqN(GetC(o_557, "k", ref _ic562[216]), 1D) && !(Truthy(real_197)))) {
real_197 = ((V)(1D));
Call(GV("setTimeout", ref _ic562[217]), V.Undef, Fn((V _arrowThis595, int _argc589, V _a591, V _a592, V _a593, V _a594, V[] _rest590) => {
MC[] _mc596 = _mc;
return InvokeC(ctx_146, "toast", ref _mc596[22], ((V)("Real-size hoops now!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_196, bestRun_214)) {
bestRun_214 = made_196;
try {
InvokeC(GV("localStorage", ref _ic562[218]), "setItem", ref _mc580[23], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_196))));
} catch (System.Exception _ex597) {
V e_598 = default;
e_598 = Caught(_ex597);

}
}
if (Truthy(GetC(o_557, "gold", ref _ic562[219]))) {
Call(champion_251, V.Undef, o_557);
}
Call(pill_240, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_247 = Fn((V _self599, int _argc600, V sx_606, V sy_607, V val_608, V _a605, V[] _rest601) => {
MC[] _mc618 = _mc;
V tx_609 = default;
V ty_610 = default;
double n_611 = 0;
V left_612 = default;
if (_self599.IsNullish) _self599 = GlobalV;
{ Tup _t613 = CallT(pillXY_241, V.Undef).Listed();
tx_609 = _t613.Get(0);
ty_610 = _t613.Get(1);
}
n_611 = (GeN(val_608, 4D) ? 3D : 2D);
left_612 = val_608;
{
double i_614 = 0;
i_614 = 0D;
while (true) {
if (!((i_614 < n_611))) break;
V v_616 = default;
V g_617 = default;
v_616 = ((i_614 == (n_611 - 1D)) ? left_612 : ((V)(System.Math.Floor((ToNum(val_608) / n_611)))));
left_612 = ((V)((ToNum(left_612) - ToNum(v_616))));
g_617 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_181);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[38], _ln[38], ((V)(7D)), ((V)("#ffd84a")), ((V)("#e09a14")), ((V)(1.6))), g_617);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[39], _ln[39], ((V)(4.2)), ((V)("none")), ((V)("#f2b42a")), ((V)(1.2))), g_617);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[40], _ln[40], ((V)((-2.2))), ((V)((-2.6))), ((V)(2D)), ((V)(1.2)), ((V)("#ffffff")), ((V)(0.6))), g_617);
PushC(fly_218, ref _mc618[24], Lit(ref _sh[41], _ln[41], g_617, Add(sx_606, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D)))), Add(sy_607, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D)))), tx_609, ty_610, ((V)(((-i_614) * 0.08))), ((V)(0.62)), v_616));
i_614++;
}
}
return default;
}, 3, "spawnCoins", false);
react_248 = Fn((V _self619, int _argc620, V st_626, V big_627, V _a624, V _a625, V[] _rest621) => {
IC[] _ic628 = _ic;
if (_self619.IsNullish) _self619 = GlobalV;
SetC(kid_208, "st", st_626, ref _ic628[220]);
SetC(kid_208, "t", ((V)(0D)), ref _ic628[221]);
SetC(kid_208, "big", (!(!(Truthy(big_627))) ? V.True : V.False), ref _ic628[222]);
return default;
}, 2, "react", false);
finish_249 = Fn((V _self629, int _argc630, V title_636, V sub_637, V delay_638, V _a635, V[] _rest631) => {
MC[] _mc639 = _mc;
if (_self629.IsNullish) _self629 = GlobalV;
settled_217 = (true ? V.True : V.False);
InvokeC(ctx_146, "setScore", ref _mc639[25], coins_193);
InvokeC(ctx_146, "finish", ref _mc639[26], Lit(ref _sh[42], _ln[42], title_636, sub_637, delay_638));
return default;
}, 3, "finish", false);
die_250 = Fn((V _self640, int _argc641, V o_647, V why_648, V _a645, V _a646, V[] _rest642) => {
MC[] _mc650 = _mc;
IC[] _ic649 = _ic;
if (_self640.IsNullish) _self640 = GlobalV;
if (Truthy(dead_199)) {
return default;
}
dead_199 = SetC(b_189, "dead", (true ? V.True : V.False), ref _ic649[223]);
phase_190 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _mc650[27]);
Invoke(ctx_146, "toast", why_648, ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_248, V.Undef, ((V)("sad")));
InvokeC(ctx_146, "hint", ref _mc650[28], ((V)("")));
Call(finish_249, V.Undef, why_648, ((V)(JsStrBuf.Begin().V(made_196).S((SEqN(made_196, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_214).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_251 = Fn((V _self651, int _argc652, V o_658, V _a655, V _a656, V _a657, V[] _rest653) => {
MC[] _mc660 = _mc;
IC[] _ic659 = _ic;
if (_self651.IsNullish) _self651 = GlobalV;
won_200 = (true ? V.True : V.False);
SetC(b_189, "dead", (true ? V.True : V.False), ref _ic659[224]);
phase_190 = ((V)("over"));
crown_213 = (true ? V.True : V.False);
try {
InvokeC(GV("localStorage", ref _ic659[225]), "setItem", ref _mc660[29], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex661) {
V e_662 = default;
e_662 = Caught(_ex661);

}
coins_193 = Add(coins_193, ((V)(999D)));
if (Truthy(GetC(YG_16, "pay", ref _ic659[226]))) {
InvokeC(GetC(YG_16, "pay", ref _ic659[227]), "hit", ref _mc660[30], ((V)(2D)));
}
Call(spawnCoins_247, V.Undef, Call(X_222, V.Undef, GetC(o_658, "x", ref _ic659[228])), ((V)((ToNum(GetC(o_658, "y", ref _ic659[229])) * s_151))), ((V)(999D)));
{
double i_663 = 0;
i_663 = 0D;
while (true) {
if (!((i_663 < 5D))) break;
Call(GV("setTimeout", ref _ic659[230]), V.Undef, Fn((V _arrowThis678, int _argc672, V _a674, V _a675, V _a676, V _a677, V[] _rest673) => {
return Invoke(ctx_146, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_149)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_150)))), ((V)("confetti")), ((V)(30D)), Lit(ref _sh[44], _ln[44], ((V)(160D)), ((V)(1.4))));
}, 0, "", true), ((V)((300D + (i_663 * 320D)))));
i_663++;
}
}
Call(react_248, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _mc660[31]);
Call(GV("setTimeout", ref _ic659[233]), V.Undef, GetC(SFX_22, "win", ref _ic659[232]), ((V)(700D)));
Call(GV("setTimeout", ref _ic659[234]), V.Undef, Fn((V _arrowThis692, int _argc686, V _a688, V _a689, V _a690, V _a691, V[] _rest687) => {
return Invoke(ctx_146, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_249, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_253 = Fn((V _self693, int _argc694, V dt_700, V _a697, V _a698, V _a699, V[] _rest695) => {
MC[] _mc712 = _mc;
IC[] _ic713 = _ic;
V w_701 = default;
V T1_702 = default;
V T2_703 = default;
V T3_704 = default;
Tup chest_705 = default;
Tup up_706 = default;
if (_self693.IsNullish) _self693 = GlobalV;
if (SEqS(phase_190, "dribble")) {
V top_707 = default;
double bot_708 = 0;
double u_709 = 0;
double d_710 = 0;
top_707 = Add(CallT(rigAt_252, V.Undef, ((V)(0D)), ((V)(60D))).Get(1), ((V)(((RB_25 * BK_186) * 0.7))));
bot_708 = (GROUND_24 - (RB_25 * BK_186));
u_709 = ((ToNum(t_202) % 0.5) / 0.5);
d_710 = System.Math.Abs(((2D * u_709) - 1D));
if (Truthy((((LtN(dribU_211, 0.5) && (u_709 >= 0.5)) ? V.True : V.False) is var _t711 && !Truthy(_t711) ? _t711 : live_212))) {
InvokeC(SFX_22, "thud", ref _mc712[32]);
}
dribU_211 = ((V)(u_709));
SetC(b_189, "y", ((V)((bot_708 - (((bot_708 - ToNum(top_707)) * d_710) * (2D - d_710))))), ref _ic713[235]);
SetC(b_189, "x", CallT(rigAt_252, V.Undef, ((V)(86D)), ((V)(0D))).Get(0), ref _ic713[236]);
OpSetC(b_189, "rot", 0, ((V)((ToNum(dt_700) * 2D))), ref _ic713[237]);
return default;
}
w_701 = wind_209;
{ V _t714 = WIND_37;
{ V _t715 = ListOf(_t714);
{ V _t716 = GetIdx(_t715, 0D);
T1_702 = _t716; }
{ V _t717 = GetIdx(_t715, 1D);
T2_703 = _t717; }
{ V _t718 = GetIdx(_t715, 2D);
T3_704 = _t718; }
} }
chest_705 = CallT(rigAt_252, V.Undef, ((V)(50D)), ((V)(70D)));
up_706 = CallT(rigAt_252, V.Undef, ((V)(50D)), ((V)(14D)));
OpSetC(w_701, "t", 0, dt_700, ref _ic713[238]);
if (Lt(GetC(w_701, "t", ref _ic713[239]), T1_702)) {
V p_719 = default;
p_719 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_701, "t", ref _ic713[240])) / ToNum(T1_702)))));
SetC(b_189, "x", Call(lerp_19, V.Undef, GetC(w_701, "x", ref _ic713[241]), chest_705.Get(0), p_719), ref _ic713[242]);
SetC(b_189, "y", Call(lerp_19, V.Undef, GetC(w_701, "y", ref _ic713[243]), chest_705.Get(1), p_719), ref _ic713[244]);
} else {
if (Lt(GetC(w_701, "t", ref _ic713[245]), T2_703)) {
SetC(b_189, "x", chest_705.Get(0), ref _ic713[246]);
SetC(b_189, "y", Add(chest_705.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_701, "t", ref _ic713[247])) - ToNum(T1_702)) / (ToNum(T2_703) - ToNum(T1_702))))))))))), ref _ic713[248]);
} else {
double p_720 = 0;
p_720 = Pow(Min(1D, ((ToNum(GetC(w_701, "t", ref _ic713[249])) - ToNum(T2_703)) / (ToNum(T3_704) - ToNum(T2_703)))), 1.6);
SetC(b_189, "x", Add(chest_705.Get(0), ((V)((14D * p_720)))), ref _ic713[250]);
SetC(b_189, "y", Call(lerp_19, V.Undef, Add(chest_705.Get(1), ((V)(2D))), up_706.Get(1), ((V)(p_720))), ref _ic713[251]);
}
}
OpSetC(b_189, "rot", 0, ((V)((ToNum(dt_700) * 1.5))), ref _ic713[252]);
if (Ge(GetC(w_701, "t", ref _ic713[253]), T3_704)) {
SetC(b_189, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_189, "y", ref _ic713[254])) - 150D))))))), ref _ic713[255]);
SetC(b_189, "kx", ((V)(0D)), ref _ic713[256]);
SetC(b_189, "vx", spd_210, ref _ic713[257]);
phase_190 = ((V)("throw"));
SetC(kid_208, "st", ((V)("throw")), ref _ic713[258]);
SetC(kid_208, "t", ((V)(0D)), ref _ic713[259]);
InvokeC(SFX_22, "whoosh", ref _mc712[33]);
InvokeC(ctx_146, "hint", ref _mc712[34], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_255 = Fn((V _self721, int _argc722, V dt_728, V _a725, V _a726, V _a727, V[] _rest723) => {
IC[] _ic731 = _ic;
V k_729 = default;
V o_730 = default;
if (_self721.IsNullish) _self721 = GlobalV;
k_729 = kid_208;
OpSetC(k_729, "t", 0, dt_728, ref _ic731[260]);
o_730 = Call(target_221, V.Undef);
if ((SEqS(GetC(k_729, "st", ref _ic731[261]), "throw") && GtN(GetC(k_729, "t", ref _ic731[262]), 0.45))) {
SetC(k_729, "st", ((V)("run")), ref _ic731[263]);
SetC(k_729, "t", ((V)(0D)), ref _ic731[264]);
}
if ((SEqS(GetC(k_729, "st", ref _ic731[265]), "cheer") && GtN(GetC(k_729, "t", ref _ic731[266]), 0.75))) {
SetC(k_729, "st", ((V)("run")), ref _ic731[267]);
SetC(k_729, "t", ((V)(0D)), ref _ic731[268]);
}
SetC(k_729, "run", ((V)(0D)), ref _ic731[269]);
if (Truthy((((SEqS(GetC(k_729, "st", ref _ic731[270]), "run") || SEqS(GetC(k_729, "st", ref _ic731[271]), "watch")) ? V.True : V.False) is var _t732 && !Truthy(_t732) ? _t732 : o_730))) {
double dx_733 = 0;
dx_733 = (ToNum(Call(spotX_254, V.Undef, o_730)) - ToNum(GetC(k_729, "x", ref _ic731[272])));
if ((System.Math.Abs(dx_733) > 3D)) {
double v_734 = 0;
if (SEqS(GetC(k_729, "st", ref _ic731[273]), "watch")) {
SetC(k_729, "st", ((V)("run")), ref _ic731[274]);
SetC(k_729, "t", ((V)(0D)), ref _ic731[275]);
}
v_734 = Min(330D, (60D + (System.Math.Abs(dx_733) * 4D)));
OpSetC(k_729, "x", 0, ((V)((Sign(dx_733) * Min(System.Math.Abs(dx_733), (v_734 * ToNum(dt_728)))))), ref _ic731[276]);
SetC(k_729, "dir", ((V)(Sign(dx_733))), ref _ic731[277]);
OpSetC(k_729, "ph", 0, ((V)((ToNum(dt_728) * 15D))), ref _ic731[278]);
SetC(k_729, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_729, "ph", ref _ic731[279])))) * 7D))), ref _ic731[280]);
SetC(k_729, "run", ((V)(Min(1D, (v_734 / 200D)))), ref _ic731[281]);
} else {
SetC(k_729, "st", ((V)("watch")), ref _ic731[282]);
SetC(k_729, "hop", ((V)(Max(0D, (ToNum(GetC(k_729, "hop", ref _ic731[283])) - (ToNum(dt_728) * 60D))))), ref _ic731[284]);
}
}
if (SEqS(GetC(k_729, "st", ref _ic731[285]), "cheer")) {
SetC(k_729, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_729, "t", ref _ic731[286])) / 0.45))))) * (Truthy(GetC(k_729, "big", ref _ic731[287])) ? 22D : 13D)))), ref _ic731[288]);
}
if (SEqS(GetC(k_729, "st", ref _ic731[289]), "champ")) {
SetC(k_729, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_729, "t", ref _ic731[290])) * 6D))) * 12D))), ref _ic731[291]);
}
if ((((SEqS(GetC(k_729, "st", ref _ic731[292]), "sad") || SEqS(GetC(k_729, "st", ref _ic731[293]), "dribble")) || SEqS(GetC(k_729, "st", ref _ic731[294]), "windup")) || SEqS(GetC(k_729, "st", ref _ic731[295]), "throw"))) {
SetC(k_729, "hop", ((V)(Max(0D, (ToNum(GetC(k_729, "hop", ref _ic731[296])) - (ToNum(dt_728) * 60D))))), ref _ic731[297]);
}
return default;
}, 1, "updKid", false);
poseKid_256 = Fn((V _self735, int _argc736, V dt_742, V _a739, V _a740, V _a741, V[] _rest737) => {
MC[] _mc777 = _mc;
IC[] _ic754 = _ic;
V k_743 = default;
V st_744 = default;
V tt_745 = default;
V T1_746 = default;
V T2_747 = default;
V T3_748 = default;
V E_749 = default;
double dx_750 = 0;
double dy_751 = 0;
double el_752 = 0;
V yaw_753 = default;
if (_self735.IsNullish) _self735 = GlobalV;
k_743 = kid_208;
st_744 = GetC(k_743, "st", ref _ic754[298]);
tt_745 = GetC(k_743, "t", ref _ic754[299]);
{ V _t755 = WIND_37;
{ V _t756 = ListOf(_t755);
{ V _t757 = GetIdx(_t756, 0D);
T1_746 = _t757; }
{ V _t758 = GetIdx(_t756, 1D);
T2_747 = _t758; }
{ V _t759 = GetIdx(_t756, 2D);
T3_748 = _t759; }
} }
E_749 = Lit(ref _sh[45], _ln[45], ((V)(40D)), ((V)(40D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
dx_750 = (ToNum(GetC(b_189, "x", ref _ic754[300])) - ToNum(GetC(k_743, "x", ref _ic754[301])));
dy_751 = (((GROUND_24 - ToNum(GetC(k_743, "hop", ref _ic754[302]))) - (46D * RU_34)) - ToNum(GetC(b_189, "y", ref _ic754[303])));
el_752 = FdLibm.Atan2(dy_751, Max(24D, System.Math.Abs(dx_750)));
SetC(E_749, "pitch", Call(cl_18, V.Undef, ((V)((el_752 / 0.42))), ((V)((-0.35))), ((V)(1.8))), ref _ic754[304]);
SetC(E_749, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_752 / 0.8))), ((V)((-0.7))), ((V)(1D))))))), ref _ic754[305]);
SetC(E_749, "lx", Call(cl_18, V.Undef, ((V)((dx_750 / 90D))), ((V)((-1D))), ((V)(1D))), ref _ic754[306]);
yaw_753 = Call(cl_18, V.Undef, ((V)((10D + (dx_750 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_744, "dribble")) {
double u_760 = 0;
double d_761 = 0;
u_760 = ((ToNum(t_202) % 0.5) / 0.5);
d_761 = System.Math.Abs(((2D * u_760) - 1D));
SetC(E_749, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_761 * d_761)))), ref _ic754[307]);
SetC(E_749, "armL", ((V)(32D)), ref _ic754[308]);
SetC(E_749, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_202) * System.Math.PI) * 4D))))), ref _ic754[309]);
SetC(E_749, "pitch", ((V)((-0.3))), ref _ic754[310]);
SetC(E_749, "ly", ((V)(0.5)), ref _ic754[311]);
yaw_753 = ((V)(16D));
} else {
if (SEqS(st_744, "windup")) {
V wt_762 = default;
wt_762 = (Truthy(wind_209) ? GetC(wind_209, "t", ref _ic754[312]) : ((V)(0D)));
yaw_753 = ((V)(6D));
if (Lt(wt_762, T1_746)) {
V a_763 = default;
a_763 = Call(SM_20, V.Undef, ((V)((ToNum(wt_762) / ToNum(T1_746)))));
SetC(E_749, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_763), ref _ic754[313]);
SetC(E_749, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_763), ref _ic754[314]);
SetC(E_749, "sq", ((V)((0.08 * ToNum(a_763)))), ref _ic754[315]);
} else {
if (Lt(wt_762, T2_747)) {
SetC(E_749, "armL", SetC(E_749, "armR", ((V)(112D)), ref _ic754[316]), ref _ic754[317]);
SetC(E_749, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_762) - ToNum(T1_746)) / (ToNum(T2_747) - ToNum(T1_746))))))))))), ref _ic754[318]);
SetC(E_749, "pitch", ((V)((-0.2))), ref _ic754[319]);
SetC(E_749, "ly", ((V)(0.4)), ref _ic754[320]);
} else {
double c_764 = 0;
c_764 = Min(1D, ((ToNum(wt_762) - ToNum(T2_747)) / (ToNum(T3_748) - ToNum(T2_747))));
SetC(E_749, "armL", SetC(E_749, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_764))), ref _ic754[321]), ref _ic754[322]);
SetC(E_749, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_764))), ref _ic754[323]);
SetC(E_749, "lean", ((V)((6D * c_764))), ref _ic754[324]);
SetC(E_749, "lift", ((V)((4D * c_764))), ref _ic754[325]);
SetC(E_749, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_764))), ref _ic754[326]);
SetC(E_749, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_764))), ref _ic754[327]);
}
}
} else {
if (SEqS(st_744, "throw")) {
V a_765 = default;
V d_766 = default;
a_765 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_745) / 0.12)))));
d_766 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_745) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
SetC(E_749, "armL", SetC(E_749, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_765), ((V)(40D)), d_766), ref _ic754[328]), ref _ic754[329]);
SetC(E_749, "sq", ((V)((((-0.12) * (1D - (ToNum(a_765) * 0.6))) * (1D - ToNum(d_766))))), ref _ic754[330]);
yaw_753 = ((V)(6D));
} else {
if (SEqS(st_744, "run")) {
yaw_753 = ((V)((72D * ToNum(GetC(k_743, "dir", ref _ic754[331])))));
SetC(E_749, "sq", ((V)((LtN(GetC(k_743, "hop", ref _ic754[332]), 1.5) ? 0.06 : (-0.03)))), ref _ic754[333]);
SetC(E_749, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_743, "ph", ref _ic754[334]))) * 30D)))), ref _ic754[335]);
SetC(E_749, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_743, "ph", ref _ic754[336]))) * 30D)))), ref _ic754[337]);
} else {
if (SEqS(st_744, "watch")) {
V o_767 = default;
V near_768 = default;
o_767 = Call(target_221, V.Undef);
near_768 = (((o_767 is var _t769 && !Truthy(_t769) ? _t769 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_189, "x", ref _ic754[338])) - ToNum(GetC(o_767, "x", ref _ic754[339])))))), Add(GetC(o_767, "RR", ref _ic754[340]), ((V)(40D)))) ? V.True : V.False)) is var _t770 && !Truthy(_t770) ? _t770 : (GtN(GetC(b_189, "y", ref _ic754[341]), (ToNum(GetC(o_767, "y", ref _ic754[342])) - 60D)) ? V.True : V.False)) is var _t771 && !Truthy(_t771) ? _t771 : (Lt(GetC(b_189, "y", ref _ic754[343]), Add(GetC(o_767, "y", ref _ic754[344]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_768 is var _t772 && !Truthy(_t772) ? _t772 : (!(Truthy(dead_199)) ? V.True : V.False)))) {
Object_assign(E_749, Lit(ref _sh[46], _ln[46], ((V)(118D)), ((V)(118D)), ((V)(1D)), ((V)(0.35))));
}
} else {
if ((SEqS(st_744, "cheer") || SEqS(st_744, "champ"))) {
double wv_773 = 0;
wv_773 = (FdLibm.Sin((ToNum(t_202) * 20D)) * 14D);
Object_assign(E_749, Lit(ref _sh[47], _ln[47], ((V)((150D + wv_773))), ((V)((150D - wv_773))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)(0.6)), ((V)(0.4)), ((V)(0D)), ((V)(0D))));
yaw_753 = ((V)(0D));
if (Truthy(((SEqS(st_744, "cheer") ? V.True : V.False) is var _t774 && !Truthy(_t774) ? _t774 : GetC(k_743, "big", ref _ic754[345])))) {
yaw_753 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_745) / 0.5)))))))));
}
if (SEqS(st_744, "champ")) {
double f_775 = 0;
f_775 = ((ToNum(tt_745) % 1.2) / 0.6);
yaw_753 = ((V)(((f_775 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_775))))) : 0D)));
}
} else {
if (SEqS(st_744, "sad")) {
double w_776 = 0;
w_776 = FdLibm.Sin((((ToNum(tt_745) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_749, Lit(ref _sh[48], _ln[48], ((V)(0.14)), ((V)((-0.55))), ((V)(0.55)), ((V)(0D)), ((V)(1D)), ((V)(0.7)), ((V)((-18D))), ((V)((-18D))), ((V)(12D)), ((V)(12D)), ((V)((2.4 * w_776))), ((V)((3D * w_776)))));
yaw_753 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_185, "pose", ref _mc777[35], E_749);
if (Truthy(GetC(k_743, "run", ref _ic754[346]))) {
InvokeC(me_185, "walk", ref _mc777[36], ((V)((ToNum(dt_742) * 1000D))), GetC(k_743, "run", ref _ic754[347]), ((V)(0D)));
}
InvokeC(me_185, "yaw", ref _mc777[37], yaw_753);
return default;
}, 1, "poseKid", false);
view_257 = Fn((V _self778, int _argc779, V dt_785, V _a782, V _a783, V _a784, V[] _rest780) => {
MC[] _mc803 = _mc;
IC[] _ic802 = _ic;
V lo_786 = default;
V inside_787 = default;
V slot_788 = default;
V kq_789 = default;
double sq_790 = 0;
V bx_791 = default;
V by_792 = default;
V sc_793 = default;
V hg_794 = default;
JsStrBuf d_795 = null;
V kx_796 = default;
double ky_797 = 0;
if (_self778.IsNullish) _self778 = GlobalV;
{
double want_798 = 0;
want_798 = (((SEqS(phase_190, "dribble") || SEqS(phase_190, "windup")) || !(Truthy(live_212))) ? BK_186 : 1D);
bk_187 = (bk_187 + ((want_798 - bk_187) * Min(1D, (ToNum((dt_785 is var _t799 && Truthy(_t799) ? _t799 : ((V)(0D)))) * 7D))));
}
{
foreach (V _k800 in new JsIter(rows_157)) {
V w_801 = default;
w_801 = _k800;
InvokeC(YG_16, "set", ref _mc803[38], GetC(w_801, "g", ref _ic802[348]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_191) * s_151) * ToNum(GetC(w_801, "k", ref _ic802[349]))) % ToNum(GetC(w_801, "tw", ref _ic802[350]))))), GetC(w_801, "tw", ref _ic802[351])))) % ToNum(GetC(w_801, "tw", ref _ic802[352]))))))).S(" 0)").End())));
}
}
{
foreach (V _k804 in new JsIter(hoops_192)) {
V o_805 = default;
o_805 = _k804;
V tr_806 = default;
tr_806 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_222, V.Undef, GetC(o_805, "x", ref _ic802[353])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_151)))).S(")").End()));
InvokeC(YG_16, "set", ref _mc803[39], GetC(o_805, "gB", ref _ic802[354]), ((V)("transform")), tr_806);
InvokeC(YG_16, "set", ref _mc803[40], GetC(o_805, "gF", ref _ic802[355]), ((V)("transform")), tr_806);
if (!SEq(GetC(o_805, "sway", ref _ic802[356]), GetC(o_805, "netSw", ref _ic802[357]))) {
SetC(o_805, "netSw", GetC(o_805, "sway", ref _ic802[358]), ref _ic802[359]);
InvokeC(GetC(o_805, "net", ref _ic802[360]), "setAttribute", ref _mc803[41], ((V)("d")), Call(netD_238, V.Undef, o_805));
}
}
}
lo_786 = (((GeN(GetC(b_189, "lock", ref _ic802[361]), 0D) && !(Truthy(dead_199))) ? V.True : V.False) is var _t816 && !Truthy(_t816) ? _t816 : InvokeC(hoops_192, "find", ref _mc803[42], Fn((V _arrowThis814, int _argc807, V o_813, V _a810, V _a811, V _a812, V[] _rest808) => {
IC[] _ic815 = _ic;
return (SEq(GetC(o_813, "i", ref _ic815[362]), GetC(b_189, "lock", ref _ic815[363])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_786)) {
InvokeC(YG_16, "set", ref _mc803[43], glow_173, ((V)("cx")), Call(r2_21, V.Undef, Call(X_222, V.Undef, GetC(lo_786, "x", ref _ic802[364]))));
InvokeC(YG_16, "set", ref _mc803[44], glow_173, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_786, "y", ref _ic802[365])) * s_151)))));
InvokeC(YG_16, "set", ref _mc803[45], glow_173, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_786, "RR", ref _ic802[366])) * s_151)))));
InvokeC(YG_16, "set", ref _mc803[46], glow_173, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_786, "RR", ref _ic802[367])) * s_151) * 0.24)))));
InvokeC(YG_16, "set", ref _mc803[47], glow_173, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_786, "RR", ref _ic802[368])) * s_151) * 0.34)))));
InvokeC(YG_16, "set", ref _mc803[48], glow_173, ((V)("stroke")), ((V)((((ToNum(t_202) - ToNum(denyT_206)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _mc803[49], glow_173, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _mc803[50], glow_173, ((V)("opacity")), ((V)(0D)));
}
inside_787 = InvokeC(hoops_192, "some", ref _mc803[51], Fn((V _arrowThis824, int _argc817, V o_823, V _a820, V _a821, V _a822, V[] _rest818) => {
IC[] _ic825 = _ic;
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_189, "x", ref _ic825[369])) - ToNum(GetC(o_823, "x", ref _ic825[370])))))), GetC(o_823, "RR", ref _ic825[371])) && GtN(GetC(b_189, "y", ref _ic825[372]), (ToNum(GetC(o_823, "y", ref _ic825[373])) - RB_25))) && Lt(GetC(b_189, "y", ref _ic825[374]), Add(GetC(o_823, "y", ref _ic825[375]), ((V)((ToNum(GetC(o_823, "RR", ref _ic825[376])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_788 = (Truthy(inside_787) ? slotA_177 : slotB_179);
if (!SEq(ballIn_215, slot_788)) {
ballIn_215 = slot_788;
InvokeC(slot_788, "appendChild", ref _mc803[52], ballB_182);
InvokeC(slot_788, "appendChild", ref _mc803[53], ballS_183);
}
kq_789 = Call(cl_18, V.Undef, ((V)(((ToNum(t_202) - ToNum(flapT_205)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_790 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_789) * System.Math.PI))));
bx_791 = Call(r2_21, V.Undef, Call(X_222, V.Undef, GetC(b_189, "x", ref _ic802[377])));
by_792 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_189, "y", ref _ic802[378])) * s_151))));
sc_793 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((bk_187 / System.Math.Sqrt(sq_790)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((bk_187 * sq_790))))).S(")").End()));
InvokeC(YG_16, "set", ref _mc803[54], ballB_182, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_791).S(" ").V(by_792).S(")").V(sc_793).End())));
InvokeC(YG_16, "set", ref _mc803[55], ballS_183, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_791).S(" ").V(by_792).S(")").V(sc_793).S(" rotate(").N(Round(((ToNum(GetC(b_189, "rot", ref _ic802[379])) * 57.3) % 360D))).S(")").End())));
hg_794 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_189, "y", ref _ic802[380]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _mc803[56], shB_175, ((V)("cx")), bx_791);
InvokeC(YG_16, "set", ref _mc803[57], shB_175, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 2D)))));
InvokeC(YG_16, "set", ref _mc803[58], shB_175, ((V)("rx")), Call(r2_21, V.Undef, ((V)((((RB_25 * s_151) * ToNum(hg_794)) * bk_187)))));
InvokeC(YG_16, "set", ref _mc803[59], shB_175, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_794))))));
d_795 = new JsStrBuf("");
if (((SEqS(phase_190, "play") || SEqS(phase_190, "throw")) || SEqS(phase_190, "over"))) {
InvokeC(trail_203, "forEach", ref _mc803[60], Fn((V _arrowThis838, int _argc826, V _a828, V i_832, V _a830, V _a831, V[] _rest827) => {
V r_839 = default;
V x_835 = default;
V y_837 = default;
{ V _t833 = ListOf(_a828);
{ V _t834 = GetIdx(_t833, 0D);
x_835 = _t834; }
{ V _t836 = GetIdx(_t833, 1D);
y_837 = _t836; }
}
r_839 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_832)) / ToNum(GetLen(trail_203)))))));
d_795.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_222, V.Undef, x_835)) - ToNum(r_839)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_837) * s_151))))).S("a").V(r_839).S(" ").V(r_839).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_839)))))).S(" 0a").V(r_839).S(" ").V(r_839).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_839)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _mc803[61], trailP_176, ((V)("d")), (((V)(d_795.Str)) is var _t840 && Truthy(_t840) ? _t840 : ((V)("M0 0"))));
kx_796 = Call(X_222, V.Undef, GetC(kid_208, "x", ref _ic802[381]));
ky_797 = ((GROUND_24 - ToNum(GetC(kid_208, "hop", ref _ic802[382]))) * s_151);
InvokeC(me_185, "set", ref _mc803[62], kx_796, ((V)(ky_797)), ((V)(((100D * RU_34) * s_151))));
Call(poseKid_256, V.Undef, dt_785);
InvokeC(YG_16, "set", ref _mc803[63], shK_174, ((V)("cx")), Call(r2_21, V.Undef, kx_796));
InvokeC(YG_16, "set", ref _mc803[64], shK_174, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_151) + 1D)))));
InvokeC(YG_16, "set", ref _mc803[65], shK_174, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_151) * (1D - (ToNum(GetC(kid_208, "hop", ref _ic802[383])) / 60D)))))));
if (Truthy((crown_213 is var _t841 && Truthy(_t841) ? _t841 : (SEqS(GetC(kid_208, "st", ref _ic802[384]), "champ") ? V.True : V.False)))) {
V tw_842 = default;
double sz_843 = 0;
V cx_844 = default;
double cy_845 = 0;
tw_842 = (GetC(me_185, "I", ref _ic802[385]) is var _t846 && !Truthy(_t846) ? _t846 : GetC(GetC(me_185, "I", ref _ic802[386]), "topW", ref _ic802[387]));
sz_843 = ((100D * RU_34) * s_151);
cx_844 = (Truthy(tw_842) ? ((V)(((ToNum(kx_796) - (sz_843 / 2D)) + ((ToNum(GetI(tw_842, 0)) / 100D) * sz_843)))) : kx_796);
cy_845 = (Truthy(tw_842) ? ((ky_797 - (sz_843 * 0.93)) + ((ToNum(GetI(tw_842, 1)) / 100D) * sz_843)) : (ky_797 - (sz_843 * 0.62)));
InvokeC(YG_16, "set", ref _mc803[66], crownG_180, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _mc803[67], crownG_180, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_844)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_845 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_151 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _mc803[68], crownG_180, ((V)("visibility")), ((V)("hidden")));
}
{
double i_847 = 0;
i_847 = (ToNum(GetLen(fly_218)) - 1D);
while (true) {
if (!((i_847 >= 0D))) break;
V p_849 = default;
V q_850 = default;
V x_851 = default;
double y_852 = 0;
double k_853 = 0;
double w_854 = 0;
p_849 = GetIdx(fly_218, i_847);
OpSetC(p_849, "t", 0, dt_785, ref _ic802[388]);
if (LtN(GetC(p_849, "t", ref _ic802[389]), 0D)) {
InvokeC(GetC(p_849, "g", ref _ic802[390]), "setAttribute", ref _mc803[69], ((V)("visibility")), ((V)("hidden")));
goto _cont848;
}
if (Ge(GetC(p_849, "t", ref _ic802[391]), GetC(p_849, "d", ref _ic802[392]))) {
InvokeC(GetC(p_849, "g", ref _ic802[393]), "remove", ref _mc803[70]);
InvokeC(fly_218, "splice", ref _mc803[71], ((V)(i_847)), ((V)(1D)));
if (!(Truthy(settled_217))) {
InvokeC(ctx_146, "add", ref _mc803[72], GetC(p_849, "v", ref _ic802[394]));
}
InvokeC(SFX_22, "pop", ref _mc803[73]);
goto _cont848;
}
q_850 = InvokeC(GetC(YG_16, "ease", ref _ic802[397]), "io", ref _mc803[74], ((V)((ToNum(GetC(p_849, "t", ref _ic802[395])) / ToNum(GetC(p_849, "d", ref _ic802[396]))))));
x_851 = Call(lerp_19, V.Undef, GetC(p_849, "sx", ref _ic802[398]), GetC(p_849, "tx", ref _ic802[399]), q_850);
y_852 = (ToNum(Call(lerp_19, V.Undef, GetC(p_849, "sy", ref _ic802[400]), GetC(p_849, "ty", ref _ic802[401]), q_850)) - (FdLibm.Sin((System.Math.PI * ToNum(q_850))) * 70D));
k_853 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_850)))));
w_854 = FdLibm.Cos((ToNum(GetC(p_849, "t", ref _ic802[402])) * 14D));
InvokeC(GetC(p_849, "g", ref _ic802[403]), "setAttribute", ref _mc803[75], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_849, "g", ref _ic802[404]), "setAttribute", ref _mc803[76], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_851)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_852)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_853 * Max(0.15, System.Math.Abs(w_854))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_853)))).S(")").End())));
_cont848: ;
i_847--;
}
}
return default;
}, 1, "view", false);
reset_258 = Fn((V _self855, int _argc856, V _a858, V _a859, V _a860, V _a861, V[] _rest857) => {
MC[] _mc862 = _mc;
if (_self855.IsNullish) _self855 = GlobalV;
if (Truthy(hoops_192)) {
InvokeC(hoops_192, "forEach", ref _mc862[77], dropHoop_239);
}
InvokeC(fly_218, "forEach", ref _mc862[79], Fn((V _arrowThis870, int _argc863, V p_869, V _a866, V _a867, V _a868, V[] _rest864) => {
MC[] _mc872 = _mc;
IC[] _ic871 = _ic;
return InvokeC(GetC(p_869, "g", ref _ic871[405]), "remove", ref _mc872[78]);
}, 1, "", true));
fly_218 = Arr();
b_189 = Lit(ref _sh[49], _ln[49], ((V)((KX_33 + 36D))), ((V)((GROUND_24 - 32D))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((-1D))), ((V)(0D)), (false ? V.True : V.False));
phase_190 = ((V)("dribble"));
bk_187 = BK_186;
hoops_192 = Arr();
coins_193 = ((V)(0D));
smooth_194 = ((V)(0D));
mult_195 = ((V)(1D));
made_196 = ((V)(0D));
real_197 = ((V)((GeN(start0_188, REAL_28) ? 1D : 0D)));
facing_198 = ((V)((GeN(start0_188, FACE_29) ? 1D : 0D)));
dead_199 = (false ? V.True : V.False);
won_200 = (false ? V.True : V.False);
tapped_201 = (false ? V.True : V.False);
settled_217 = (false ? V.True : V.False);
t_202 = ((V)(0D));
trail_203 = Arr();
trailT_204 = ((V)(0D));
flapT_205 = ((V)((-9D)));
denyT_206 = ((V)((-9D)));
told_207 = ((V)((-1D)));
dribU_211 = ((V)(0D));
wind_209 = V.Null;
kid_208 = Lit(ref _sh[50], _ln[50], ((V)(KX_33)), ((V)(0D)), ((V)("dribble")), ((V)(0D)), ((V)(0D)), (false ? V.True : V.False), ((V)(1D)), ((V)(0D)));
PushC(hoops_192, ref _mc862[80], Call(nextHoop_224, V.Undef, V.Null));
{
double i_873 = 0;
i_873 = 0D;
while (true) {
if (!((i_873 < 3D))) break;
Call(more_225, V.Undef);
i_873++;
}
}
spd_210 = Call(speedFor_242, V.Undef, GetI(hoops_192, 0));
cam_191 = ((V)(((KX_33 + 14D) - (LW_152 * LEAD_153))));
ballIn_215 = V.Null;
Call(view_257, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_259 = Fn((V _self875, int _argc876, V _a878, V _a879, V _a880, V _a881, V[] _rest877) => {
MC[] _mc885 = _mc;
IC[] _ic882 = _ic;
if (_self875.IsNullish) _self875 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_146, "playing", ref _ic882[406]))) ? V.True : V.False) is var _t883 && Truthy(_t883) ? _t883 : dead_199) is var _t884 && Truthy(_t884) ? _t884 : won_200))) {
return default;
}
if (SEqS(phase_190, "dribble")) {
phase_190 = ((V)("windup"));
SetC(kid_208, "st", ((V)("windup")), ref _ic882[407]);
SetC(kid_208, "t", ((V)(0D)), ref _ic882[408]);
wind_209 = Lit(ref _sh[51], _ln[51], GetC(b_189, "x", ref _ic882[409]), GetC(b_189, "y", ref _ic882[410]), ((V)(0D)));
return default;
}
if (!SEqS(phase_190, "play")) {
return default;
}
if (GeN(GetC(b_189, "lock", ref _ic882[411]), 0D)) {
denyT_206 = t_202;
if (!SEq(told_207, GetC(b_189, "lock", ref _ic882[412]))) {
told_207 = GetC(b_189, "lock", ref _ic882[413]);
InvokeC(ctx_146, "toast", ref _mc885[81], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_222, V.Undef, GetC(b_189, "x", ref _ic882[414])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_189, "y", ref _ic882[415])) - 40D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_201))) {
InvokeC(ctx_146, "hint", ref _mc885[82], ((V)("")));
}
tapped_201 = (true ? V.True : V.False);
SetC(b_189, "vy", ((V)((-KICK_32))), ref _ic882[416]);
flapT_205 = t_202;
InvokeC(SFX_22, "tap", ref _mc885[83]);
return default;
}, 0, "down", false);
{ V _t886 = ctx_146;
if (_t886.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t886));
{ V _t887 = Get(_t886, "bg");
bg_147 = _t887; }
{ V _t888 = Get(_t886, "fg");
fg_148 = _t888; }
{ V _t889 = Get(_t886, "W");
W_149 = _t889; }
{ V _t890 = Get(_t886, "H");
H_150 = _t890; } }
s_151 = (ToNum(H_150) / 300D);
LW_152 = (ToNum(W_149) / s_151);
LEAD_153 = 0.24;
HZ_154 = 236D;
CY_155 = 312D;
df_156 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_147);
SetC(df_156, "innerHTML", ((V)(JsStrBuf.Begin().S("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>").S("<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eee8dd\"/><stop offset=\"1\" stop-color=\"#dbd2c3\"/></linearGradient>").S("<linearGradient id=\"dkSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5f9fd5\"/><stop offset=\"0.6\" stop-color=\"#9dcff0\"/><stop offset=\"1\" stop-color=\"#d6edf2\"/></linearGradient>").S("<radialGradient id=\"dkSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d6\" stop-opacity=\"0.85\"/><stop offset=\"0.45\" stop-color=\"#fff2c4\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#fff2c4\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"dkPane\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8ccdf3\"/><stop offset=\"1\" stop-color=\"#d6f0ff\"/></linearGradient>").S("<linearGradient id=\"dkGrass\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#b2df8a\"/><stop offset=\"1\" stop-color=\"#8ccc66\"/></linearGradient>").End())), ref _ic891[417]);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[52], _ln[52], ((V)((-20D))), ((V)((-20D))), Add(W_149, ((V)(40D))), ((V)((HZ_154 + 40D))), ((V)("url(#dkSky)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[53], _ln[53], ((V)(470D)), ((V)(64D)), ((V)(130D)), ((V)("url(#dkSun)"))), bg_147);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[54], _ln[54], ((V)(470D)), ((V)(64D)), ((V)(24D)), ((V)("#fbefbd"))), bg_147);
rows_157 = Arr();
row_158 = Fn((V _arrowThis901, int _argc892, V k_898, V tw_899, V draw_900, V _a897, V[] _rest893) => {
MC[] _mc903 = _mc;
V g_902 = default;
g_902 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_147);
Call(draw_900, V.Undef, g_902, ((V)(0D)));
Call(draw_900, V.Undef, g_902, tw_899);
PushC(rows_157, ref _mc903[84], Lit(ref _sh[55], _ln[55], g_902, k_898, tw_899));
return g_902;
return default;
}, 3, "", true);
C_159 = Fn((V _arrowThis913, int _argc904, V x_910, V y_911, V r_912, V _a909, V[] _rest905) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_910) - ToNum(r_912)))))).S(" ").V(Call(r2_21, V.Undef, y_911)).S("a").V(Call(r2_21, V.Undef, r_912)).S(" ").V(Call(r2_21, V.Undef, r_912)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_912)))))).S(" 0a").V(Call(r2_21, V.Undef, r_912)).S(" ").V(Call(r2_21, V.Undef, r_912)).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_912)))))).S(" 0").End()));
}, 3, "", true);
P_160 = Fn((V _arrowThis924, int _argc914, V g_920, V d_921, V fill_922, V more_923, V[] _rest915) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[56], _ln[56], d_921, fill_922), (more_923 is var _t925 && Truthy(_t925) ? _t925 : NewObj(0).V)), g_920);
}, 4, "", true);
cloud_161 = Fn((V _arrowThis936, int _argc926, V g_932, V x_933, V y_934, V k_935, V[] _rest927) => {
V p_937 = default;
p_937 = Fn((V _arrowThis947, int _argc938, V a_944, V b_945, V r_946, V _a943, V[] _rest939) => {
return Call(C_159, V.Undef, Add(x_933, ((V)((ToNum(a_944) * ToNum(k_935))))), Add(y_934, ((V)((ToNum(b_945) * ToNum(k_935))))), ((V)((ToNum(r_946) * ToNum(k_935)))));
}, 3, "", true);
Call(P_160, V.Undef, g_932, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_933) - (50D * ToNum(k_935))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_934, ((V)((12D * ToNum(k_935))))))).S("a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_935)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_935)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((100D * ToNum(k_935)))))).S(" 0a").V(Call(r2_21, V.Undef, ((V)((50D * ToNum(k_935)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((9D * ToNum(k_935)))))).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-100D) * ToNum(k_935)))))).S(" 0").End())), ((V)("#d5e3ef")));
Call(P_160, V.Undef, g_932, Add(Add(Add(Add(Call(p_937, V.Undef, ((V)((-24D))), ((V)(2D)), ((V)(16D))), Call(p_937, V.Undef, ((V)(0D)), ((V)((-8D))), ((V)(22D)))), Call(p_937, V.Undef, ((V)(22D)), ((V)(0D)), ((V)(17D)))), Call(p_937, V.Undef, ((V)((-36D))), ((V)(8D)), ((V)(10D)))), Call(p_937, V.Undef, ((V)(36D)), ((V)(8D)), ((V)(10D)))), ((V)("#f5f6fa")));
Call(P_160, V.Undef, g_932, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_933) - (42D * ToNum(k_935))))))).S(" ").V(Call(r2_21, V.Undef, Add(y_934, ((V)((4D * ToNum(k_935))))))).S("H").V(Call(r2_21, V.Undef, Add(x_933, ((V)((42D * ToNum(k_935))))))).S("V").V(Call(r2_21, V.Undef, Add(y_934, ((V)((14D * ToNum(k_935))))))).S("H").V(Call(r2_21, V.Undef, ((V)((ToNum(x_933) - (42D * ToNum(k_935))))))).S("Z").End())), ((V)("#f5f6fa")));
return default;
}, 4, "", true);
Call(row_158, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis956, int _argc948, V g_954, V x0_955, V _a952, V _a953, V[] _rest949) => {
MC[] _mc971 = _mc;
return InvokeC(Arr(Arr(((V)(70D)), ((V)(46D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(30D)), ((V)(0.7))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(720D)), ((V)(88D)), ((V)(0.55)))), "forEach", ref _mc971[85], Fn((V _arrowThis970, int _argc957, V _a959, V _a960, V _a961, V _a962, V[] _rest958) => {
V x_965 = default;
V y_967 = default;
V k_969 = default;
{ V _t963 = ListOf(_a959);
{ V _t964 = GetIdx(_t963, 0D);
x_965 = _t964; }
{ V _t966 = GetIdx(_t963, 1D);
y_967 = _t966; }
{ V _t968 = GetIdx(_t963, 2D);
k_969 = _t968; }
}
return Call(cloud_161, V.Undef, g_954, Add(x0_955, x_965), y_967, k_969);
}, 1, "", true));
}, 2, "", true));
BL_162 = Arr(Arr(((V)((-22D))), ((V)((-74D))), ((V)(19D))), Arr(((V)(22D)), ((V)((-76D))), ((V)(19D))), Arr(((V)((-12D))), ((V)((-98D))), ((V)(22D))), Arr(((V)(14D)), ((V)((-100D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-82D))), ((V)(24D))), Arr(((V)(1D)), ((V)((-116D))), ((V)(17D))));
tree_163 = Fn((V _arrowThis985, int _argc972, V g_978, V x_979, V y_980, V k_981, V[] _rest973) => {
MC[] _mc1035 = _mc;
V sd_986 = default;
V rnd_987 = default;
V q_988 = default;
V cs_989 = default;
V ink_990 = default;
V trunk_991 = default;
V dk_992 = default;
V mid_993 = default;
V lt_994 = default;
double lw_995 = 0;
V ax_996 = default;
V ay_997 = default;
V bx_998 = default;
V by_999 = default;
V cx_1000 = default;
V cy_1001 = default;
V ex_1002 = default;
V ey_1003 = default;
JsStrBuf lf_1004 = null;
V pal_982 = default;
V seed_983 = default;
V dots_984 = default;
pal_982 = (_argc972 > 4 ? _rest973[0] : V.Undef);
seed_983 = (_argc972 > 5 ? _rest973[1] : V.Undef);
dots_984 = (_argc972 > 6 ? _rest973[2] : V.Undef);
sd_986 = seed_983;
rnd_987 = Fn((V _arrowThis1011, int _argc1005, V _a1007, V _a1008, V _a1009, V _a1010, V[] _rest1006) => {
return ((V)((ToNum((sd_986 = ((V)((((ToNum(sd_986) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
q_988 = FnTup((V _arrowThis1020, int _argc1012, V a_1018, V b_1019, V _a1016, V _a1017, V[] _rest1013) => {
return new Tup(Add(x_979, ((V)((ToNum(a_1018) * ToNum(k_981))))), Add(y_980, ((V)((ToNum(b_1019) * ToNum(k_981))))));
}, 2, "", true);
cs_989 = InvokeC(BL_162, "map", ref _mc1035[86], FnTup((V _arrowThis1034, int _argc1021, V _a1023, V _a1024, V _a1025, V _a1026, V[] _rest1022) => {
V a_1029 = default;
V b_1031 = default;
V r_1033 = default;
{ V _t1027 = ListOf(_a1023);
{ V _t1028 = GetIdx(_t1027, 0D);
a_1029 = _t1028; }
{ V _t1030 = GetIdx(_t1027, 1D);
b_1031 = _t1030; }
{ V _t1032 = GetIdx(_t1027, 2D);
r_1033 = _t1032; }
}
return new Tup(Add(a_1029, ((V)(((ToNum(Call(rnd_987, V.Undef)) - 0.5) * 6D)))), Add(b_1031, ((V)(((ToNum(Call(rnd_987, V.Undef)) - 0.5) * 5D)))), ((V)((ToNum(r_1033) * (0.9 + (ToNum(Call(rnd_987, V.Undef)) * 0.2))))));
}, 1, "", true));
{ V _t1036 = pal_982;
{ V _t1037 = ListOf(_t1036);
{ V _t1038 = GetIdx(_t1037, 0D);
ink_990 = _t1038; }
{ V _t1039 = GetIdx(_t1037, 1D);
trunk_991 = _t1039; }
{ V _t1040 = GetIdx(_t1037, 2D);
dk_992 = _t1040; }
{ V _t1041 = GetIdx(_t1037, 3D);
mid_993 = _t1041; }
{ V _t1042 = GetIdx(_t1037, 4D);
lt_994 = _t1042; }
} }
lw_995 = ((2.2 * ToNum(k_981)) + 0.6);
{ Tup _t1043 = CallT(q_988, V.Undef, ((V)((-6D))), ((V)(0D))).Listed();
ax_996 = _t1043.Get(0);
ay_997 = _t1043.Get(1);
}
{ Tup _t1044 = CallT(q_988, V.Undef, ((V)((-4D))), ((V)((-66D)))).Listed();
bx_998 = _t1044.Get(0);
by_999 = _t1044.Get(1);
}
{ Tup _t1045 = CallT(q_988, V.Undef, ((V)(4D)), ((V)((-66D)))).Listed();
cx_1000 = _t1045.Get(0);
cy_1001 = _t1045.Get(1);
}
{ Tup _t1046 = CallT(q_988, V.Undef, ((V)(6D)), ((V)(0D))).Listed();
ex_1002 = _t1046.Get(0);
ey_1003 = _t1046.Get(1);
}
Call(P_160, V.Undef, g_978, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(ax_996) - (3D * ToNum(k_981))))))).S(" ").V(Call(r2_21, V.Undef, ay_997)).S("Q").V(Call(r2_21, V.Undef, ax_996)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ay_997) - (6D * ToNum(k_981))))))).S(" ").V(Call(r2_21, V.Undef, bx_998)).S(" ").V(Call(r2_21, V.Undef, by_999)).S("L").V(Call(r2_21, V.Undef, cx_1000)).S(" ").V(Call(r2_21, V.Undef, cy_1001)).S("Q").V(Call(r2_21, V.Undef, ex_1002)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ey_1003) - (6D * ToNum(k_981))))))).S(" ").V(Call(r2_21, V.Undef, Add(ex_1002, ((V)((3D * ToNum(k_981))))))).S(" ").V(Call(r2_21, V.Undef, ey_1003)).S("Z").End())), trunk_991, (Truthy(ink_990) ? Lit(ref _sh[57], _ln[57], ink_990, Call(r2_21, V.Undef, ((V)(lw_995))), ((V)("round"))) : V.Null));
if (Truthy(ink_990)) {
Call(P_160, V.Undef, g_978, InvokeC(InvokeC(cs_989, "map", ref _mc1035[87], Fn((V _arrowThis1060, int _argc1047, V _a1049, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
V a_1055 = default;
V b_1057 = default;
V r_1059 = default;
{ V _t1053 = ListOf(_a1049);
{ V _t1054 = GetIdx(_t1053, 0D);
a_1055 = _t1054; }
{ V _t1056 = GetIdx(_t1053, 1D);
b_1057 = _t1056; }
{ V _t1058 = GetIdx(_t1053, 2D);
r_1059 = _t1058; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_988, V.Undef, a_1055, b_1057)).Add(((V)(((ToNum(Add(r_1059, ((V)(2.4)))) * ToNum(k_981)) + 0.6)))).V);
}, 1, "", true)), "join", ref _mc1035[88], ((V)(""))), ink_990);
}
Call(P_160, V.Undef, g_978, InvokeC(InvokeC(cs_989, "map", ref _mc1035[89], Fn((V _arrowThis1074, int _argc1061, V _a1063, V _a1064, V _a1065, V _a1066, V[] _rest1062) => {
V a_1069 = default;
V b_1071 = default;
V r_1073 = default;
{ V _t1067 = ListOf(_a1063);
{ V _t1068 = GetIdx(_t1067, 0D);
a_1069 = _t1068; }
{ V _t1070 = GetIdx(_t1067, 1D);
b_1071 = _t1070; }
{ V _t1072 = GetIdx(_t1067, 2D);
r_1073 = _t1072; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_988, V.Undef, a_1069, b_1071)).Add(((V)((ToNum(r_1073) * ToNum(k_981))))).V);
}, 1, "", true)), "join", ref _mc1035[90], ((V)(""))), dk_992);
Call(P_160, V.Undef, g_978, InvokeC(InvokeC(cs_989, "map", ref _mc1035[91], Fn((V _arrowThis1088, int _argc1075, V _a1077, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
V a_1083 = default;
V b_1085 = default;
V r_1087 = default;
{ V _t1081 = ListOf(_a1077);
{ V _t1082 = GetIdx(_t1081, 0D);
a_1083 = _t1082; }
{ V _t1084 = GetIdx(_t1081, 1D);
b_1085 = _t1084; }
{ V _t1086 = GetIdx(_t1081, 2D);
r_1087 = _t1086; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_988, V.Undef, ((V)((ToNum(a_1083) - (ToNum(r_1087) * 0.14)))), ((V)((ToNum(b_1085) - (ToNum(r_1087) * 0.16)))))).Add(((V)(((ToNum(r_1087) * ToNum(k_981)) * 0.78)))).V);
}, 1, "", true)), "join", ref _mc1035[92], ((V)(""))), mid_993);
Call(P_160, V.Undef, g_978, InvokeC(InvokeC(InvokeC(cs_989, "filter", ref _mc1035[93], Fn((V _arrowThis1111, int _argc1103, V c_1109, V i_1110, V _a1107, V _a1108, V[] _rest1104) => {
return (((ToNum(i_1110) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "map", ref _mc1035[94], Fn((V _arrowThis1102, int _argc1089, V _a1091, V _a1092, V _a1093, V _a1094, V[] _rest1090) => {
V a_1097 = default;
V b_1099 = default;
V r_1101 = default;
{ V _t1095 = ListOf(_a1091);
{ V _t1096 = GetIdx(_t1095, 0D);
a_1097 = _t1096; }
{ V _t1098 = GetIdx(_t1095, 1D);
b_1099 = _t1098; }
{ V _t1100 = GetIdx(_t1095, 2D);
r_1101 = _t1100; }
}
return CallSpread(C_159, V.Undef, new ArrBuilder().Spread(Call(q_988, V.Undef, ((V)((ToNum(a_1097) - (ToNum(r_1101) * 0.3)))), ((V)((ToNum(b_1099) - (ToNum(r_1101) * 0.34)))))).Add(((V)(((ToNum(r_1101) * ToNum(k_981)) * 0.36)))).V);
}, 1, "", true)), "join", ref _mc1035[95], ((V)(""))), lt_994);
if (!(Truthy(ink_990))) {
return default;
}
lf_1004 = JsStrBuf.Local("");
{
double i_1112 = 0;
i_1112 = 0D;
while (true) {
if (!((i_1112 < 7D))) break;
V a_1114 = default;
V b_1115 = default;
V r_1116 = default;
V lx_1117 = default;
V ly_1118 = default;
double w_1119 = 0;
double h_1120 = 0;
{ V _t1121 = GetIdx(cs_989, (i_1112 % 6D));
{ V _t1122 = ListOf(_t1121);
{ V _t1123 = GetIdx(_t1122, 0D);
a_1114 = _t1123; }
{ V _t1124 = GetIdx(_t1122, 1D);
b_1115 = _t1124; }
{ V _t1125 = GetIdx(_t1122, 2D);
r_1116 = _t1125; }
} }
{ Tup _t1126 = CallT(q_988, V.Undef, Add(a_1114, ((V)(((ToNum(Call(rnd_987, V.Undef)) - 0.5) * ToNum(r_1116))))), Add(b_1115, ((V)((((ToNum(Call(rnd_987, V.Undef)) - 0.3) * ToNum(r_1116)) * 0.8))))).Listed();
lx_1117 = _t1126.Get(0);
ly_1118 = _t1126.Get(1);
}
w_1119 = (2.4 * ToNum(k_981));
h_1120 = (1.2 * ToNum(k_981));
lf_1004.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1117) - w_1119))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1118, ((V)(h_1120))))).S("Q").V(Call(r2_21, V.Undef, lx_1117)).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1118) - (2D * h_1120)))))).S(" ").V(Call(r2_21, V.Undef, Add(lx_1117, ((V)(w_1119))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(ly_1118) - h_1120))))).S("Q").V(Call(r2_21, V.Undef, lx_1117)).S(" ").V(Call(r2_21, V.Undef, Add(ly_1118, ((V)((2D * h_1120)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(lx_1117) - w_1119))))).S(" ").V(Call(r2_21, V.Undef, Add(ly_1118, ((V)(h_1120))))).S("Z");
i_1112++;
}
}
Call(P_160, V.Undef, g_978, ((V)(lf_1004.Str)), dk_992);
if (Truthy(dots_984)) {
JsStrBuf d_1127 = null;
double n_1128 = 0;
d_1127 = JsStrBuf.Local("");
n_1128 = (SEqS(dots_984, "apple") ? 6D : 9D);
{
double i_1129 = 0;
i_1129 = 0D;
while (true) {
if (!((i_1129 < n_1128))) break;
V a_1131 = default;
V b_1132 = default;
V r_1133 = default;
V px_1134 = default;
V py_1135 = default;
{ V _t1136 = GetIdx(cs_989, (i_1129 % 6D));
{ V _t1137 = ListOf(_t1136);
{ V _t1138 = GetIdx(_t1137, 0D);
a_1131 = _t1138; }
{ V _t1139 = GetIdx(_t1137, 1D);
b_1132 = _t1139; }
{ V _t1140 = GetIdx(_t1137, 2D);
r_1133 = _t1140; }
} }
{ Tup _t1141 = CallT(q_988, V.Undef, Add(a_1131, ((V)((((ToNum(Call(rnd_987, V.Undef)) - 0.5) * ToNum(r_1133)) * 1.3)))), Add(b_1132, ((V)((((ToNum(Call(rnd_987, V.Undef)) - 0.5) * ToNum(r_1133)) * 1.2))))).Listed();
px_1134 = _t1141.Get(0);
py_1135 = _t1141.Get(1);
}
d_1127.V(Call(C_159, V.Undef, px_1134, py_1135, ((V)((((SEqS(dots_984, "apple") ? 2.7 : 1.5) * ToNum(k_981)) + 0.3)))));
i_1129++;
}
}
Call(P_160, V.Undef, g_978, ((V)(d_1127.Str)), ((V)((SEqS(dots_984, "apple") ? "#e8392f" : (SEqS(dots_984, "pink") ? "#ffd3e6" : "#ffffff")))), (SEqS(dots_984, "apple") ? Lit(ref _sh[58], _ln[58], ((V)("#8f1f18")), Call(r2_21, V.Undef, ((V)(((0.8 * ToNum(k_981)) + 0.3))))) : V.Null));
}
return default;
}, 7, "", true);
LIVE_164 = Arr(((V)("#4b3b22")), ((V)("#7c5333")), ((V)("#3f9e37")), ((V)("#6cc24f")), ((V)("#aee87c")));
PALE_165 = Arr(V.Null, ((V)("#c6c0b4")), ((V)("#c6e1b6")), ((V)("#d6ebc9")), ((V)("#e7f4dc")));
DOTS_166 = Arr(((V)("white")), ((V)("apple")), ((V)("white")), ((V)("pink")), ((V)("white")), ((V)("white")), ((V)("apple")), ((V)("pink")));
Call(row_158, V.Undef, ((V)(0.22)), ((V)(700D)), Fn((V _arrowThis1150, int _argc1142, V g_1148, V x0_1149, V _a1146, V _a1147, V[] _rest1143) => {
MC[] _mc1160 = _mc;
Call(P_160, V.Undef, g_1148, ((V)(JsStrBuf.Begin().S("M").V(x0_1149).S(" ").N(HZ_154).S("V").N((HZ_154 - 16D)).S("Q").V(Add(x0_1149, ((V)(175D)))).S(" ").N((HZ_154 - 28D)).S(" ").V(Add(x0_1149, ((V)(350D)))).S(" ").N((HZ_154 - 17D)).S("T").V(Add(x0_1149, ((V)(700D)))).S(" ").N((HZ_154 - 16D)).S("V").N(HZ_154).S("Z").End())), ((V)("#cfe7bf")));
InvokeC(Arr(((V)(40D)), ((V)(150D)), ((V)(290D)), ((V)(380D)), ((V)(520D)), ((V)(640D))), "forEach", ref _mc1160[96], Fn((V _arrowThis1159, int _argc1151, V x_1157, V i_1158, V _a1155, V _a1156, V[] _rest1152) => {
return Call(tree_163, V.Undef, g_1148, Add(x0_1149, x_1157), ((V)((HZ_154 - 14D))), ((V)((0.44 + (((ToNum(i_1158) * 37D) % 10D) / 70D)))), PALE_165, ((V)((11D + (ToNum(i_1158) * 7D)))));
}, 2, "", true));
return default;
}, 2, "", true));
INK_167 = ((V)("#4b3b22"));
house_168 = Fn((V _arrowThis1174, int _argc1161, V g_1167, V x_1168, V k_1169, V wall_1170, V[] _rest1162) => {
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
ol_1181 = Lit(ref _sh[59], _ln[59], INK_167, ((V)(2D)), ((V)("round")));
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
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((L_1179 - 2D))))).S(" ").V(Call(r2_21, V.Undef, ((V)(T_1180)))).S("H").V(Call(r2_21, V.Undef, ((V)(((L_1179 + w_1175) + 2D))))).S("V").V(Call(r2_21, V.Undef, ((V)((T_1180 + (5D * ToNum(k_1169))))))).S("H").V(Call(r2_21, V.Undef, ((V)((L_1179 - 2D))))).S("Z").End())), ((V)("#d8691f")), Lit(ref _sh[61], _ln[61], INK_167, ((V)(1.4))));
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
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _mc1202[97], Fn((V _arrowThis1197, int _argc1190, V u_1196, V _a1193, V _a1194, V _a1195, V[] _rest1191) => {
V cx_1198 = default;
double ww_1199 = 0;
double hh_1200 = 0;
double wy_1201 = 0;
cx_1198 = Add(x_1168, ((V)((ToNum(u_1196) * w_1175))));
ww_1199 = (22D * ToNum(k_1169));
hh_1200 = (20D * ToNum(k_1169));
wy_1201 = (T_1180 + (14D * ToNum(k_1169)));
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(cx_1198) - (ww_1199 / 2D)) - (8D * ToNum(k_1169))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1169)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1169)))))).S("ZM").V(Call(r2_21, V.Undef, Add(Add(cx_1198, ((V)((ww_1199 / 2D)))), k_1169))).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("h").V(Call(r2_21, V.Undef, ((V)((7D * ToNum(k_1169)))))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("h").V(Call(r2_21, V.Undef, ((V)(((-7D) * ToNum(k_1169)))))).S("Z").End())), ((V)("#7cb6d3")), Lit(ref _sh[63], _ln[63], INK_167, ((V)(1.2))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[64], _ln[64], Call(r2_21, V.Undef, ((V)((ToNum(cx_1198) - (ww_1199 / 2D))))), Call(r2_21, V.Undef, ((V)(wy_1201))), Call(r2_21, V.Undef, ((V)(ww_1199))), Call(r2_21, V.Undef, ((V)(hh_1200))), ((V)(2D)), ((V)("url(#dkPane)")), ((V)("#ffffff")), ((V)(2.6))), g_1167);
Call(P_160, V.Undef, g_1167, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, cx_1198)).S(" ").V(Call(r2_21, V.Undef, ((V)(wy_1201)))).S("v").V(Call(r2_21, V.Undef, ((V)(hh_1200)))).S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(cx_1198) - (ww_1199 / 2D)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((wy_1201 + (hh_1200 / 2D)))))).S("h").V(Call(r2_21, V.Undef, ((V)(ww_1199)))).End())), ((V)("none")), Lit(ref _sh[65], _ln[65], ((V)("#ffffff")), ((V)(1.8))));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[66], _ln[66], Call(r2_21, V.Undef, ((V)(((ToNum(cx_1198) - (ww_1199 / 2D)) - 1.3)))), Call(r2_21, V.Undef, ((V)((wy_1201 - 1.3)))), Call(r2_21, V.Undef, ((V)((ww_1199 + 2.6)))), Call(r2_21, V.Undef, ((V)((hh_1200 + 2.6)))), ((V)(3D)), ((V)("none")), INK_167, ((V)(1D))), g_1167);
return default;
}, 1, "", true));
return default;
}, 7, "", true);
FT_169 = 792D;
HS_170 = Arr(Arr(((V)(150D)), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#e2cca6")), ((V)("#d9826a")), ((V)("#e9a28c"))), Arr(((V)(560D)), ((V)(0.85)), ((V)("#ece3f4")), ((V)("#d4c7e4")), ((V)("#9a86c4")), ((V)("#b7a6dc"))));
Call(row_158, V.Undef, ((V)(0.45)), ((V)(FT_169)), Fn((V _arrowThis1211, int _argc1203, V g_1209, V x0_1210, V _a1207, V _a1208, V[] _rest1204) => {
MC[] _mc1254 = _mc;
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
return InvokeC(HS_170, "some", ref _mc1240[98], Fn((V _arrowThis1239, int _argc1228, V _a1230, V _a1231, V _a1232, V _a1233, V[] _rest1229) => {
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
InvokeC(Arr(Arr(((V)(30D)), ((V)(1D))), Arr(((V)(300D)), ((V)(1.08))), Arr(((V)(410D)), ((V)(0.92))), Arr(((V)(705D)), ((V)(1.04)))), "forEach", ref _mc1254[99], Fn((V _arrowThis1253, int _argc1241, V _a1243, V i_1247, V _a1245, V _a1246, V[] _rest1242) => {
V x_1250 = default;
V k_1252 = default;
{ V _t1248 = ListOf(_a1243);
{ V _t1249 = GetIdx(_t1248, 0D);
x_1250 = _t1249; }
{ V _t1251 = GetIdx(_t1248, 1D);
k_1252 = _t1251; }
}
return Call(tree_163, V.Undef, g_1209, Add(x0_1210, x_1250), ((V)((HZ_154 + 2D))), k_1252, LIVE_164, ((V)((5D + (ToNum(i_1247) * 13D)))), GetIdx(DOTS_166, ((ToNum(i_1247) * 3D) % 8D)));
}, 2, "", true));
InvokeC(HS_170, "forEach", ref _mc1254[100], Fn((V _arrowThis1274, int _argc1255, V _a1257, V _a1258, V _a1259, V _a1260, V[] _rest1256) => {
V x_1263 = default;
V k_1265 = default;
V wall_1267 = default;
V board_1269 = default;
V roof_1271 = default;
V hi_1273 = default;
{ V _t1261 = ListOf(_a1257);
{ V _t1262 = GetIdx(_t1261, 0D);
x_1263 = _t1262; }
{ V _t1264 = GetIdx(_t1261, 1D);
k_1265 = _t1264; }
{ V _t1266 = GetIdx(_t1261, 2D);
wall_1267 = _t1266; }
{ V _t1268 = GetIdx(_t1261, 3D);
board_1269 = _t1268; }
{ V _t1270 = GetIdx(_t1261, 4D);
roof_1271 = _t1270; }
{ V _t1272 = GetIdx(_t1261, 5D);
hi_1273 = _t1272; }
}
return Call(house_168, V.Undef, g_1209, Add(x0_1210, x_1263), k_1265, wall_1267, board_1269, roof_1271, hi_1273);
}, 1, "", true));
fy_1213 = (HZ_154 - 38D);
bo_1214 = JsStrBuf.Local("");
bd_1215 = JsStrBuf.Local("");
bm_1216 = JsStrBuf.Local("");
bl_1217 = JsStrBuf.Local("");
{
double x_1275 = 0;
x_1275 = 8D;
while (true) {
if (!((x_1275 < FT_169))) break;
double r_1277 = 0;
V cx_1278 = default;
double cy_1279 = 0;
if (Truthy(Call(inHouse_1212, V.Undef, ((V)(x_1275))))) {
goto _cont1276;
}
r_1277 = (11D + ((x_1275 * 7D) % 5D));
cx_1278 = Add(x0_1210, ((V)(x_1275)));
cy_1279 = (fy_1213 + 2D);
bo_1214.V(Call(C_159, V.Undef, cx_1278, ((V)(cy_1279)), ((V)((r_1277 + 2.2)))));
bd_1215.V(Call(C_159, V.Undef, cx_1278, ((V)(cy_1279)), ((V)(r_1277))));
bm_1216.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1278) - (r_1277 * 0.18)))), ((V)((cy_1279 - (r_1277 * 0.2)))), ((V)((r_1277 * 0.74)))));
bl_1217.V(Call(C_159, V.Undef, ((V)((ToNum(cx_1278) - (r_1277 * 0.36)))), ((V)((cy_1279 - (r_1277 * 0.4)))), ((V)((r_1277 * 0.3)))));
_cont1276: ;
x_1275 = (x_1275 + 30D);
}
}
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[67], _ln[67], x0_1210, ((V)((fy_1213 + 4D))), ((V)(FT_169)), ((V)(((HZ_154 - fy_1213) - 2D))), ((V)("#5daa45"))), g_1209);
Call(P_160, V.Undef, g_1209, ((V)(bo_1214.Str)), INK_167);
Call(P_160, V.Undef, g_1209, ((V)(bd_1215.Str)), ((V)("#3f9e37")));
Call(P_160, V.Undef, g_1209, ((V)(bm_1216.Str)), ((V)("#6cc24f")));
Call(P_160, V.Undef, g_1209, ((V)(bl_1217.Str)), ((V)("#aee87c")));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[68], _ln[68], x0_1210, ((V)((fy_1213 + 10D))), ((V)(FT_169)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1209);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[69], _ln[69], x0_1210, ((V)((fy_1213 + 26D))), ((V)(FT_169)), ((V)(6D)), ((V)("#d8bf94")), ((V)("#6e5236")), ((V)(1D))), g_1209);
d_1218 = JsStrBuf.Local("");
gr_1219 = JsStrBuf.Local("");
{
V x_1280 = default;
x_1280 = x0_1210;
while (true) {
if (!(Lt(x_1280, Add(x0_1210, ((V)(FT_169)))))) break;
d_1218.S("M").V(x_1280).S(" ").N((fy_1213 + 40D)).S("V").N((fy_1213 + 6D)).S("L").V(Add(x_1280, ((V)(6D)))).S(" ").N(fy_1213).S("L").V(Add(x_1280, ((V)(12D)))).S(" ").N((fy_1213 + 6D)).S("V").N((fy_1213 + 40D)).S("Z");
if (((ToNum(x_1280) % 36D) == 0D)) {
gr_1219.S("M").V(Add(x_1280, ((V)(5D)))).S(" ").N((fy_1213 + 14D)).S("v").N((10D + (ToNum(x_1280) % 7D)));
}
x_1280 = Add(x_1280, ((V)(18D)));
}
}
Call(P_160, V.Undef, g_1209, ((V)(d_1218.Str)), ((V)("#ecdcbc")), Lit(ref _sh[70], _ln[70], ((V)("#6e5236")), ((V)(1.2)), ((V)("round"))));
Call(P_160, V.Undef, g_1209, ((V)(gr_1219.Str)), ((V)("none")), Lit(ref _sh[71], _ln[71], ((V)("#cfb68a")), ((V)(0.9)), ((V)("round"))));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[72], _ln[72], ((V)((-20D))), ((V)(HZ_154)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - HZ_154) + 20D))), ((V)("url(#dkGrass)"))), bg_147);
Call(row_158, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis1290, int _argc1282, V g_1288, V x0_1289, V _a1286, V _a1287, V[] _rest1283) => {
MC[] _mc1331 = _mc;
double sd_1291 = 0;
V rnd_1292 = default;
JsStrBuf d_1293 = null;
sd_1291 = 7D;
rnd_1292 = Fn((V _arrowThis1300, int _argc1294, V _a1296, V _a1297, V _a1298, V _a1299, V[] _rest1295) => {
return ((V)(((sd_1291 = (((sd_1291 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_1293 = JsStrBuf.Local("");
{
double i_1301 = 0;
i_1301 = 0D;
while (true) {
if (!((i_1301 < 60D))) break;
V x_1303 = default;
double y_1304 = 0;
double k_1305 = 0;
x_1303 = Add(x0_1289, ((V)((ToNum(Call(rnd_1292, V.Undef)) * 780D))));
y_1304 = ((HZ_154 + 6D) + (ToNum(Call(rnd_1292, V.Undef)) * ((CY_155 - HZ_154) - 6D)));
k_1305 = (0.6 + (((y_1304 - HZ_154) / (CY_155 - HZ_154)) * 0.8));
d_1293.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1303) - (3D * k_1305)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1304 - (6D * k_1305)))))).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1303) - (1D * k_1305)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1304)))).S("M").V(Call(r2_21, V.Undef, Add(x_1303, ((V)((0.4 * k_1305)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1304 - (8D * k_1305)))))).S("L").V(Call(r2_21, V.Undef, x_1303)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1304)))).S("M").V(Call(r2_21, V.Undef, Add(x_1303, ((V)((3.2 * k_1305)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1304 - (5.5 * k_1305)))))).S("L").V(Call(r2_21, V.Undef, Add(x_1303, ((V)((1D * k_1305)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1304))));
i_1301++;
}
}
Call(P_160, V.Undef, g_1288, ((V)(d_1293.Str)), ((V)("none")), Lit(ref _sh[73], _ln[73], ((V)("#5fae46")), ((V)(1.1)), ((V)("round"))));
sd_1291 = 99D;
{
double i_1306 = 0;
i_1306 = 0D;
while (true) {
if (!((i_1306 < 14D))) break;
V x_1308 = default;
double y_1309 = 0;
double k_1310 = 0;
V c_1311 = default;
JsStrBuf f_1312 = null;
x_1308 = Add(x0_1289, ((V)((ToNum(Call(rnd_1292, V.Undef)) * 780D))));
y_1309 = ((HZ_154 + 12D) + (ToNum(Call(rnd_1292, V.Undef)) * ((CY_155 - HZ_154) - 24D)));
k_1310 = (0.7 + (((y_1309 - HZ_154) / (CY_155 - HZ_154)) * 0.6));
c_1311 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_1306 % 4D));
f_1312 = JsStrBuf.Local("");
{
double j_1313 = 0;
j_1313 = 0D;
while (true) {
if (!((j_1313 < 5D))) break;
f_1312.V(Call(C_159, V.Undef, Add(x_1308, ((V)(((FdLibm.Cos((j_1313 * 1.2566)) * 2.6) * k_1310)))), ((V)((y_1309 + ((FdLibm.Sin((j_1313 * 1.2566)) * 2.6) * k_1310)))), ((V)((1.9 * k_1310)))));
j_1313++;
}
}
Call(P_160, V.Undef, g_1288, ((V)(f_1312.Str)), c_1311);
Call(P_160, V.Undef, g_1288, Call(C_159, V.Undef, x_1308, ((V)(y_1309)), ((V)((1.3 * k_1310)))), ((V)("#ffb84a")));
i_1306++;
}
}
InvokeC(Arr(Arr(((V)(230D)), ((V)(0.55)), ((V)(1.9))), Arr(((V)(560D)), ((V)(0.35)), ((V)(1.5))), Arr(((V)(760D)), ((V)(0.7)), ((V)(2.3))), Arr(((V)(380D)), ((V)(0.9)), ((V)(1.7)))), "forEach", ref _mc1331[101], Fn((V _arrowThis1328, int _argc1315, V _a1317, V _a1318, V _a1319, V _a1320, V[] _rest1316) => {
double y_1329 = 0;
V sx_1330 = default;
V x_1323 = default;
V u_1325 = default;
V k_1327 = default;
{ V _t1321 = ListOf(_a1317);
{ V _t1322 = GetIdx(_t1321, 0D);
x_1323 = _t1322; }
{ V _t1324 = GetIdx(_t1321, 1D);
u_1325 = _t1324; }
{ V _t1326 = GetIdx(_t1321, 2D);
k_1327 = _t1326; }
}
y_1329 = ((HZ_154 + 10D) + (ToNum(u_1325) * ((CY_155 - HZ_154) - 18D)));
sx_1330 = Add(x0_1289, x_1323);
Call(P_160, V.Undef, g_1288, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1330) - (7D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1329)))).S("Q").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1330) - (6D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (6D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, sx_1330)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (6D * ToNum(k_1327))))))).S("Q").V(Call(r2_21, V.Undef, Add(sx_1330, ((V)((7D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (6D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1330, ((V)((7D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_1329)))).S("Z").End())), ((V)("#9ea4ab")), Lit(ref _sh[74], _ln[74], ((V)("#6f757d")), ((V)(0.8))));
Call(P_160, V.Undef, g_1288, ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(sx_1330) - (4D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (3.6 * ToNum(k_1327))))))).S("Q").V(Call(r2_21, V.Undef, sx_1330)).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (5.6 * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, Add(sx_1330, ((V)((3D * ToNum(k_1327))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_1329 - (4.4 * ToNum(k_1327))))))).End())), ((V)("none")), Lit(ref _sh[75], _ln[75], ((V)("#c8cdd2")), ((V)(1.2)), ((V)("round"))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[76], _ln[76], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(((ToNum(H_150) - CY_155) + 20D))), ((V)("url(#dkCourt)"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[77], _ln[77], ((V)((-20D))), ((V)(CY_155)), Add(W_149, ((V)(40D))), ((V)(6D)), ((V)("#f8f4ec"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)((CY_155 + 6D))), Add(W_149, ((V)(40D))), ((V)(2D)), ((V)("#c3b8a5"))), bg_147);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), ((V)((CY_155 - 0.8))), Add(W_149, ((V)(40D))), ((V)(1.8)), ((V)("#7d7262"))), bg_147);
JT_171 = 936D;
Call(row_158, V.Undef, ((V)(1D)), ((V)(JT_171)), Fn((V _arrowThis1340, int _argc1332, V g_1338, V x0_1339, V _a1336, V _a1337, V[] _rest1333) => {
double sd_1341 = 0;
V rnd_1342 = default;
JsStrBuf j_1343 = null;
JsStrBuf jh_1344 = null;
JsStrBuf d_1345 = null;
JsStrBuf e_1346 = null;
JsStrBuf b_1347 = null;
JsStrBuf ck_1348 = null;
sd_1341 = 31D;
rnd_1342 = Fn((V _arrowThis1355, int _argc1349, V _a1351, V _a1352, V _a1353, V _a1354, V[] _rest1350) => {
return ((V)(((sd_1341 = (((sd_1341 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
j_1343 = JsStrBuf.Local("");
jh_1344 = JsStrBuf.Local("");
d_1345 = JsStrBuf.Local("");
e_1346 = JsStrBuf.Local("");
b_1347 = JsStrBuf.Local("");
ck_1348 = JsStrBuf.Local("");
{
V x_1356 = default;
x_1356 = x0_1339;
while (true) {
if (!(Lt(x_1356, Add(x0_1339, ((V)(JT_171)))))) break;
j_1343.S("M").V(x_1356).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1356) - 14D)).S(" ").V(H_150);
jh_1344.S("M").V(Add(x_1356, ((V)(2D)))).S(" ").N((CY_155 + 8D)).S("L").N((ToNum(x_1356) - 12D)).S(" ").V(H_150);
j_1343.S("M").V(Add(x_1356, ((V)(2D)))).S(" ").N(CY_155).S("V").N((CY_155 + 6D));
x_1356 = Add(x_1356, ((V)(156D)));
}
}
{
double i_1358 = 0;
i_1358 = 0D;
while (true) {
if (!((i_1358 < 60D))) break;
V x_1360 = default;
double y_1361 = 0;
x_1360 = Add(x0_1339, ((V)((ToNum(Call(rnd_1342, V.Undef)) * JT_171))));
y_1361 = ((CY_155 + 11D) + (ToNum(Call(rnd_1342, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
d_1345.V(Call(C_159, V.Undef, x_1360, ((V)(y_1361)), ((V)((0.8 + (ToNum(Call(rnd_1342, V.Undef)) * 0.7))))));
i_1358++;
}
}
{
double i_1362 = 0;
i_1362 = 0D;
while (true) {
if (!((i_1362 < 30D))) break;
V x_1364 = default;
double y_1365 = 0;
x_1364 = Add(x0_1339, ((V)((ToNum(Call(rnd_1342, V.Undef)) * JT_171))));
y_1365 = ((CY_155 + 11D) + (ToNum(Call(rnd_1342, V.Undef)) * ((ToNum(H_150) - CY_155) - 12D)));
e_1346.V(Call(C_159, V.Undef, x_1364, ((V)(y_1365)), ((V)((0.7 + (ToNum(Call(rnd_1342, V.Undef)) * 0.5))))));
i_1362++;
}
}
{
V x_1366 = default;
x_1366 = Add(x0_1339, ((V)(6D)));
while (true) {
if (!(Lt(x_1366, Add(x0_1339, ((V)(JT_171)))))) break;
b_1347.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1366) - 3D))))).S(" ").N((CY_155 - 5D)).S("L").V(Call(r2_21, V.Undef, ((V)((ToNum(x_1366) - 1D))))).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1366, ((V)(0.5))))).S(" ").N((CY_155 - 7D)).S("L").V(Call(r2_21, V.Undef, x_1366)).S(" ").N((CY_155 + 1D)).S("M").V(Call(r2_21, V.Undef, Add(x_1366, ((V)(3.4))))).S(" ").N((CY_155 - 4.5)).S("L").V(Call(r2_21, V.Undef, Add(x_1366, ((V)(1D))))).S(" ").N((CY_155 + 1D));
x_1366 = Add(x_1366, ((V)((22D + (ToNum(Call(rnd_1342, V.Undef)) * 26D)))));
}
}
ck_1348.Set(JsStrBuf.Begin().S("M").V(Add(x0_1339, ((V)(40D)))).S(" ").N((CY_155 + 24D)).S("l14 -2l12 4l10 -3M").V(Add(x0_1339, ((V)(520D)))).S(" ").N((CY_155 + 36D)).S("l18 4l9 -2l11 1M").V(Add(x0_1339, ((V)(790D)))).S(" ").N((CY_155 + 18D)).S("l10 5l12 -1").End());
Call(P_160, V.Undef, g_1338, ((V)(jh_1344.Str)), ((V)("none")), Lit(ref _sh[80], _ln[80], ((V)("#faf6ef")), ((V)(1.4))));
Call(P_160, V.Undef, g_1338, ((V)(j_1343.Str)), ((V)("none")), Lit(ref _sh[81], _ln[81], ((V)("#9f9483")), ((V)(1.8))));
Call(P_160, V.Undef, g_1338, ((V)(d_1345.Str)), ((V)("#c9bfae")));
Call(P_160, V.Undef, g_1338, ((V)(e_1346.Str)), ((V)("#fbf8f2")));
Call(P_160, V.Undef, g_1338, ((V)(ck_1348.Str)), ((V)("none")), Lit(ref _sh[82], _ln[82], ((V)("#aca18f")), ((V)(1.1)), ((V)("round")), ((V)("round"))));
Call(P_160, V.Undef, g_1338, ((V)(b_1347.Str)), ((V)("none")), Lit(ref _sh[83], _ln[83], ((V)("#5fae46")), ((V)(1.2)), ((V)("round"))));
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
me_185 = InvokeC(ctx_146, "creature", ref _mc1368[102], GetC(ctx_146, "playerKey", ref _ic891[418]), Lit(ref _sh[94], _ln[94], ((V)(14D))));
BK_186 = 0.66;
bk_187 = BK_186;
start0_188 = ((V)(0D));
b_189 = V.Undef;
phase_190 = V.Undef;
cam_191 = V.Undef;
hoops_192 = V.Undef;
coins_193 = V.Undef;
smooth_194 = V.Undef;
mult_195 = V.Undef;
made_196 = V.Undef;
real_197 = V.Undef;
facing_198 = V.Undef;
dead_199 = V.Undef;
won_200 = V.Undef;
tapped_201 = V.Undef;
t_202 = V.Undef;
trail_203 = V.Undef;
trailT_204 = V.Undef;
flapT_205 = V.Undef;
denyT_206 = V.Undef;
told_207 = V.Undef;
kid_208 = V.Undef;
wind_209 = V.Undef;
spd_210 = V.Undef;
dribU_211 = V.Undef;
live_212 = (false ? V.True : V.False);
crown_213 = (false ? V.True : V.False);
bestRun_214 = ((V)(0D));
ballIn_215 = V.Null;
lastTm_216 = 0D;
settled_217 = (false ? V.True : V.False);
fly_218 = Arr();
try {
crown_213 = (SEqS(InvokeC(GV("localStorage", ref _ic891[419]), "getItem", ref _mc1368[103], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_214 = (((V)(ToNum(InvokeC(GV("localStorage", ref _ic891[420]), "getItem", ref _mc1368[104], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t1369 && Truthy(_t1369) ? _t1369 : ((V)(0D)));
} catch (System.Exception _ex1370) {
V e_1371 = default;
e_1371 = Caught(_ex1370);

}
size_219 = Fn((V _arrowThis1379, int _argc1372, V i_1378, V _a1375, V _a1376, V _a1377, V[] _rest1373) => {
return ((V)((GeN(i_1378, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_1378) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_220 = Fn((V _arrowThis1386, int _argc1380, V n_565, V _a1383, V _a1384, V _a1385, V[] _rest1381) => {
return ((V)((LtN(n_565, 3D) ? 1D : 2D)));
}, 1, "", true);
target_221 = Fn((V _arrowThis1393, int _argc1387, V _a1389, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
MC[] _mc1403 = _mc;
return InvokeC(hoops_192, "find", ref _mc1403[105], Fn((V _arrowThis1401, int _argc1394, V o_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
IC[] _ic1402 = _ic;
return (!(Truthy(GetC(o_1400, "scored", ref _ic1402[421]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_222 = Fn((V _arrowThis1411, int _argc1404, V x_1410, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
return ((V)(((ToNum(x_1410) - ToNum(cam_191)) * s_151)));
}, 1, "", true);
HI_226 = ((V)("#4b3b22"));
GP_227 = ((V)("#e9b23a"));
GPH_228 = ((V)("#fff0a8"));
GB_229 = ((V)("#d99a1c"));
GBH_230 = ((V)("#ffd84a"));
GW_231 = ((V)("#5a3b12"));
GT_232 = ((V)("#e0a21c"));
OW_233 = Fn((V _arrowThis1419, int _argc1412, V sk_1418, V _a1415, V _a1416, V _a1417, V[] _rest1413) => {
return Call(r2_21, V.Undef, ((V)(Max((1.2 / s_151), (1.1 * ToNum(sk_1418))))));
}, 1, "", true);
speedFor_242 = Fn((V _arrowThis1427, int _argc1420, V o_1426, V _a1423, V _a1424, V _a1425, V[] _rest1421) => {
IC[] _ic1428 = _ic;
return ((V)((Truthy((o_1426 is var _t1429 && !Truthy(_t1429) ? _t1429 : GetC(o_1426, "front", ref _ic1428[423]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1426, "i", ref _ic1428[422])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_196) * 1.4))))));
}, 1, "", true);
rigAt_252 = FnTup((V _arrowThis1438, int _argc1430, V rx_1436, V ry_1437, V _a1434, V _a1435, V[] _rest1431) => {
IC[] _ic1439 = _ic;
return new Tup(Add(GetC(kid_208, "x", ref _ic1439[424]), ((V)(((ToNum(rx_1436) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_208, "hop", ref _ic1439[425]))) + ((ToNum(ry_1437) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_254 = Fn((V _arrowThis1447, int _argc1440, V o_1446, V _a1443, V _a1444, V _a1445, V[] _rest1441) => {
IC[] _ic1448 = _ic;
return ((V)(((ToNum(GetC(o_1446, "x", ref _ic1448[426])) - ToNum(GetC(o_1446, "RR", ref _ic1448[427]))) - 16D)));
}, 1, "", true);
api_260 = NewObj(11).Put("start", Fn((V _self1449, int _argc1450, V _a1452, V _a1453, V _a1454, V _a1455, V[] _rest1451) => {
MC[] _mc1457 = _mc;
IC[] _ic1456 = _ic;
if (_self1449.IsNullish) _self1449 = GlobalV;
live_212 = (true ? V.True : V.False);
Call(reset_258, V.Undef);
if (Truthy(GetC(YG_16, "pay", ref _ic1456[428]))) {
InvokeC(GetC(YG_16, "pay", ref _ic1456[429]), "start", ref _mc1457[106], ctx_146, Arr(Arr(((V)("hoop")), ((V)("hoops")), ((V)(2D))), Arr(((V)("double hoop")), ((V)("double hoops")), ((V)(4D))), Arr(((V)("golden hoop")), ((V)("golden hoops")), ((V)(999D)))));
}
Call(pill_240, V.Undef);
InvokeC(ctx_146, "hint", ref _mc1457[107], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1458, int _argc1459, V dt_1465, V _a1462, V _a1463, V _a1464, V[] _rest1460) => {
MC[] _mc1473 = _mc;
IC[] _ic1472 = _ic;
V keep_1466 = default;
V f_1467 = default;
if (_self1458.IsNullish) _self1458 = GlobalV;
if (!(Truthy(live_212))) {
t_202 = Add(t_202, dt_1465);
if (SEqS(phase_190, "dribble")) {
Call(dribble_253, V.Undef, dt_1465);
}
Call(view_257, V.Undef, dt_1465);
return default;
}
t_202 = Add(t_202, dt_1465);
spd_210 = Add(spd_210, ((V)(((ToNum(Call(speedFor_242, V.Undef, Call(target_221, V.Undef))) - ToNum(spd_210)) * Min(1D, (ToNum(dt_1465) * 1.5))))));
if ((SEqS(phase_190, "dribble") || SEqS(phase_190, "windup"))) {
Call(dribble_253, V.Undef, dt_1465);
} else {
double n_1468 = 0;
double h_1469 = 0;
n_1468 = Max(1D, System.Math.Ceiling((ToNum(dt_1465) * 240D)));
h_1469 = (ToNum(dt_1465) / n_1468);
{
double i_1470 = 0;
i_1470 = 0D;
while (true) {
if (!((i_1470 < n_1468))) break;
Call(step_243, V.Undef, b_189, hoops_192, ((V)(h_1469)), spd_210, (true ? V.True : V.False));
i_1470++;
}
}
if ((SEqS(phase_190, "throw") && GeN(GetC(b_189, "vy", ref _ic1472[430]), 0D))) {
phase_190 = ((V)("play"));
if (!(Truthy(tapped_201))) {
InvokeC(ctx_146, "toast", ref _mc1473[108], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_222, V.Undef, GetC(b_189, "x", ref _ic1472[431])), ((V)(120D)), ((V)((ToNum(W_149) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_189, "y", ref _ic1472[432])) - 36D) * s_151))), ((V)(70D)), ((V)((ToNum(H_150) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_204 = Add(trailT_204, dt_1465)), 0.045)) {
trailT_204 = ((V)(0D));
PushC(trail_203, ref _mc1473[109], Arr(GetC(b_189, "x", ref _ic1472[433]), GetC(b_189, "y", ref _ic1472[434])));
if (GtN(GetLen(trail_203), 10D)) {
InvokeC(trail_203, "shift", ref _mc1473[110]);
}
}
}
cam_191 = ((V)((ToNum(((SEqS(phase_190, "dribble") || SEqS(phase_190, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_189, "x", ref _ic1472[435]))) - (LW_152 * LEAD_153))));
{
foreach (V _k1474 in new JsIter(hoops_192)) {
V o_1475 = default;
o_1475 = _k1474;
SetC(o_1475, "sway", ((V)(Max(0D, (ToNum(GetC(o_1475, "sway", ref _ic1472[436])) - (ToNum(dt_1465) * 2D))))), ref _ic1472[437]);
}
}
keep_1466 = InvokeC(hoops_192, "filter", ref _mc1473[111], Fn((V _arrowThis1483, int _argc1476, V o_1482, V _a1479, V _a1480, V _a1481, V[] _rest1477) => {
IC[] _ic1484 = _ic;
return ((GtN(GetC(o_1482, "right", ref _ic1484[438]), (ToNum(cam_191) - 60D)) || SEq(o_1482, GetIdx(hoops_192, (ToNum(GetLen(hoops_192)) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_192, "filter", ref _mc1473[113], Fn((V _arrowThis1492, int _argc1485, V o_1491, V _a1488, V _a1489, V _a1490, V[] _rest1486) => {
MC[] _mc1493 = _mc;
return (!(Truthy(InvokeC(keep_1466, "includes", ref _mc1493[112], o_1491))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1473[114], dropHoop_239);
hoops_192 = keep_1466;
while ((LtN(GetC(GetIdx(hoops_192, (ToNum(GetLen(hoops_192)) - 1D)), "i", ref _ic1472[439]), LAST_30) && Lt(GetC(GetIdx(hoops_192, (ToNum(GetLen(hoops_192)) - 1D)), "x", ref _ic1472[440]), Add(Add(cam_191, ((V)(LW_152))), ((V)(320D)))))) {
Call(more_225, V.Undef);
}
f_1467 = ((!(Truthy(facing_198)) ? V.True : V.False) is var _t1504 && !Truthy(_t1504) ? _t1504 : InvokeC(hoops_192, "find", ref _mc1473[115], Fn((V _arrowThis1501, int _argc1494, V o_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
IC[] _ic1502 = _ic;
return (GetC(o_1500, "front", ref _ic1502[441]) is var _t1503 && !Truthy(_t1503) ? _t1503 : (((ToNum(GetC(o_1500, "left", ref _ic1502[442])) - ToNum(cam_191)) < (LW_152 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1467)) {
facing_198 = ((V)(1D));
InvokeC(ctx_146, "toast", ref _mc1473[116], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_149) / 2D))), ((V)((ToNum(H_150) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_255, V.Undef, dt_1465);
Call(view_257, V.Undef, dt_1465);
return default;
}, 1, "update", false)).Put("down", down_259).Put("key", Fn((V _self1505, int _argc1506, V k_1512, V dn_1513, V _a1510, V _a1511, V[] _rest1507) => {
if (_self1505.IsNullish) _self1505 = GlobalV;
if (((SEqS(k_1512, " ") || SEqS(k_1512, "ArrowUp")) || SEqS(k_1512, "Enter"))) {
if (Truthy(dn_1513)) {
Call(down_259, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1514, int _argc1515, V _a1517, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
if (_self1514.IsNullish) _self1514 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1521, int _argc1522, V _a1524, V _a1525, V _a1526, V _a1527, V[] _rest1523) => {
if (_self1521.IsNullish) _self1521 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1528, int _argc1529, V _a1531, V _a1532, V _a1533, V _a1534, V[] _rest1530) => {
MC[] _mc1545 = _mc;
if (_self1528.IsNullish) _self1528 = GlobalV;
InvokeC(fly_218, "forEach", ref _mc1545[118], Fn((V _arrowThis1542, int _argc1535, V p_1541, V _a1538, V _a1539, V _a1540, V[] _rest1536) => {
MC[] _mc1544 = _mc;
IC[] _ic1543 = _ic;
return InvokeC(GetC(p_1541, "g", ref _ic1543[443]), "remove", ref _mc1544[117]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1552, int _argc1546, V _a1548, V _a1549, V _a1550, V _a1551, V[] _rest1547) => {
MC[] _mc1564 = _mc;
IC[] _ic1577 = _ic;
V o_1553 = default;
V under_1554 = default;
o_1553 = InvokeC(hoops_192, "find", ref _mc1564[119], Fn((V _arrowThis1562, int _argc1555, V q_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
IC[] _ic1563 = _ic;
return ((!(Truthy(GetC(q_1561, "scored", ref _ic1563[444]))) && Le(((V)((ToNum(GetC(b_189, "x", ref _ic1563[445])) - RB_25))), Add(GetC(q_1561, "end", ref _ic1563[446]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1554 = InvokeC(hoops_192, "some", ref _mc1564[120], Fn((V _arrowThis1572, int _argc1565, V q_1571, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
IC[] _ic1573 = _ic;
return (((GetC(q_1571, "scored", ref _ic1573[447]) is var _t1574 && !Truthy(_t1574) ? _t1574 : (GtN(Add(GetC(b_189, "x", ref _ic1573[448]), ((V)(RB_25))), (ToNum(GetC(q_1571, "x", ref _ic1573[449])) - ToNum(GetC(q_1571, "RR", ref _ic1573[450])))) ? V.True : V.False)) is var _t1575 && !Truthy(_t1575) ? _t1575 : (Lt(((V)((ToNum(GetC(b_189, "x", ref _ic1573[451])) - RB_25))), GetC(q_1571, "end", ref _ic1573[452])) ? V.True : V.False)) is var _t1576 && !Truthy(_t1576) ? _t1576 : (GtN(GetC(b_189, "y", ref _ic1573[453]), (ToNum(GetC(q_1571, "y", ref _ic1573[454])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return Lit(ref _sh[97], _ln[97], phase_190, made_196, coins_193, mult_195, smooth_194, dead_199, won_200, (Truthy(Call(target_221, V.Undef)) ? GetC(Call(target_221, V.Undef), "i", ref _ic1577[455]) : V.Null), Lit(ref _sh[95], _ln[95], GetC(b_189, "x", ref _ic1577[456]), GetC(b_189, "y", ref _ic1577[457]), GetC(b_189, "vx", ref _ic1577[458]), GetC(b_189, "vy", ref _ic1577[459]), GetC(b_189, "lock", ref _ic1577[460])), (Truthy(o_1553) ? Lit(ref _sh[96], _ln[96], GetC(o_1553, "y", ref _ic1577[461]), GetC(o_1553, "k", ref _ic1577[462])) : V.Null), under_1554, GetC(kid_208, "st", ref _ic1577[463]), cam_191);
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1585, int _argc1578, V i_1584, V _a1581, V _a1582, V _a1583, V[] _rest1579) => {
start0_188 = i_1584;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1592, int _argc1586, V _a1588, V _a1589, V _a1590, V _a1591, V[] _rest1587) => {
return Call(down_259, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1593, int _argc1594, V taps_1600, V T_1601, V _a1598, V _a1599, V[] _rest1595) => {
MC[] _mc1615 = _mc;
IC[] _ic1628 = _ic;
V c_1602 = default;
V hs_1603 = default;
double hh_1604 = 0;
V ti_1605 = default;
double k_1606 = 0;
if (_self1593.IsNullish) _self1593 = GlobalV;
c_1602 = Object_assign(NewObj(0).V, b_189);
hs_1603 = InvokeC(hoops_192, "map", ref _mc1615[121], Fn((V _arrowThis1614, int _argc1607, V o_1613, V _a1610, V _a1611, V _a1612, V[] _rest1608) => {
return Object_assign(NewObj(0).V, o_1613);
}, 1, "", true));
hh_1604 = (1D / 120D);
ti_1605 = InvokeC(hs_1603, "findIndex", ref _mc1615[122], Fn((V _arrowThis1623, int _argc1616, V q_1622, V _a1619, V _a1620, V _a1621, V[] _rest1617) => {
IC[] _ic1624 = _ic;
return (!(Truthy(GetC(q_1622, "scored", ref _ic1624[464]))) ? V.True : V.False);
}, 1, "", true));
k_1606 = 0D;
{
double tt_1625 = 0;
tt_1625 = 0D;
while (true) {
if (!(Lt(((V)(tt_1625)), T_1601))) break;
V r_1627 = default;
while ((Lt(((V)(k_1606)), GetLen(taps_1600)) && (tt_1625 >= (ToNum(GetIdx(taps_1600, k_1606)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1602, "lock", ref _ic1628[465]), 0D))) {
SetC(c_1602, "vy", ((V)((-KICK_32))), ref _ic1628[466]);
}
k_1606++;
}
r_1627 = Call(step_243, V.Undef, c_1602, hs_1603, ((V)(hh_1604)), spd_210, (false ? V.True : V.False));
if (Truthy(r_1627)) {
return ((SEqN(r_1627, 1D) && !(Truthy(GetC(GetK(hs_1603, ti_1605), "touched", ref _ic1628[467])))) ? ((V)(2D)) : r_1627);
}
tt_1625 = (tt_1625 + hh_1604);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_258, V.Undef);
return api_260;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic44[468]);
at_42 = InvokeC(L_41, "findIndex", ref _mc1629[124], Fn((V _arrowThis1637, int _argc1630, V x_1636, V _a1633, V _a1634, V _a1635, V[] _rest1631) => {
IC[] _ic1638 = _ic;
return (SEqS(GetC(x_1636, "id", ref _ic1638[469]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _mc1629[125], Fn((V _arrowThis1646, int _argc1639, V x_1645, V _a1642, V _a1643, V _a1644, V[] _rest1640) => {
IC[] _ic1647 = _ic;
return (SEqS(GetC(x_1645, "id", ref _ic1647[470]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _mc1629[127], Add(af_43, ((V)(1D))), ((V)(0D)), GetI(InvokeC(L_41, "splice", ref _mc1629[126], at_42, ((V)(1D))), 0));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
