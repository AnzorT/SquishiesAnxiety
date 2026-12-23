// yg-corn.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_corn_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[-\\d.]+", "g");
_ic = NewIC(192);
_mc = NewMC(56);
_sh = new Shape[25];
_ln = new string[][] {
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width", "stroke-dasharray" },
new string[] { "g", "sh", "b", "st", "x", "y", "z", "vx", "vy", "vz", "rot", "vr", "st8", "sp", "dir" },
new string[] { "st8", "vx", "vz", "vy", "vr" },
new string[] { "hz" },
new string[] { "d" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "cls", "style" },
new string[] { "yaw" },
new string[] { "x0", "y0", "x", "y" },
new string[] { "phase", "left", "score", "wind", "bags" },
new string[] { "sub" },
new string[] { "armR", "lean", "sq" },
new string[] { "armR", "lean", "sq", "lift" },
new string[] { "armR", "lean", "sq", "lift" },
new string[] { "armR", "lean", "sq", "armL" },
new string[] { "cx", "cy", "r", "fill", "opacity" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc446 = _mc;
IC[] _ic25 = _ic;
V YG_16 = default;
V S_17 = default;
V D_18 = default;
V cl_19 = default;
V lerp_20 = default;
V r2_21 = default;
V track_22 = default;
V SFX_23 = default;
V ICON_24 = default;
YG_16 = GetC(GV("window", ref _ic25[0]), "YardGames", ref _ic25[1]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic25[2])))) || !(Truthy(GetC(YG_16, "cam", ref _ic25[3]))))) {
return Call(GV("setTimeout", ref _ic25[4]), V.Undef, go_8, ((V)(30D)));
}
{ V _t26 = YG_16;
if (_t26.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t26));
{ V _t27 = Get(_t26, "S");
S_17 = _t27; }
{ V _t28 = Get(_t26, "D");
D_18 = _t28; }
{ V _t29 = Get(_t26, "cl");
cl_19 = _t29; }
{ V _t30 = Get(_t26, "lerp");
lerp_20 = _t30; }
{ V _t31 = Get(_t26, "r2");
r2_21 = _t31; }
{ V _t32 = Get(_t26, "track");
track_22 = _t32; }
{ V _t33 = Get(_t26, "SFX");
SFX_23 = _t33; } }
ICON_24 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"34\" width=\"120\" height=\"50\" fill=\"#9fdc6e\"/>", "<path d=\"M38 72L50 30H70L82 72Z\" fill=\"#3b7fe0\"/><path d=\"M38 72H82V77H38Z\" fill=\"#2a5fb0\"/><path d=\"M44 52H76\" stroke=\"#fff\" stroke-width=\"3\" opacity=\"0.8\"/><ellipse cx=\"60\" cy=\"38\" rx=\"6\" ry=\"2.6\" fill=\"#1b2a44\"/>", "<rect x=\"51\" y=\"58\" width=\"12\" height=\"9\" rx=\"3\" fill=\"#e8483c\" transform=\"rotate(-8 57 62)\"/><rect x=\"88\" y=\"16\" width=\"12\" height=\"9\" rx=\"3\" fill=\"#e8483c\" transform=\"rotate(20 94 20)\"/><path d=\"M92 28Q80 30 72 40\" stroke=\"#fff\" stroke-width=\"1.6\" stroke-dasharray=\"2 3\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _mc446[55], NewObj(11).Put("id", ((V)("corn"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Cornhole"))).Put("item", ((V)("Cornhole Boards"))).Put("color", ((V)("#4f8fff"))).Put("icon", ICON_24).Put("stars", Arr(((V)(8D)), ((V)(13D)), ((V)(18D)))).Put("coinK", ((V)(2D))).Put("hint", ((V)("Pull back and let go to toss \u00b7 mind the wind"))).Put("how", Arr(((V)("Pull back from anywhere and let go to toss your bean bag.")), ((V)("Pull further to throw farther; pull to one side to aim the other way.")), ((V)("8 bags. On the board: 2 coins, in the hole: 4 coins. Watch the wind flag!")))).Put("make", Fn((V _self34, int _argc35, V ctx_41, V _a38, V _a39, V _a40, V[] _rest36) => {
MC[] _mc160 = _mc;
IC[] _ic210 = _ic;
V bg_42 = default;
V fg_43 = default;
V W_44 = default;
V H_45 = default;
V P_46 = default;
double G_47 = 0;
double BW_48 = 0;
double ZF_49 = 0;
double ZB_50 = 0;
double YF_51 = 0;
double YB_52 = 0;
double HZ_53 = 0;
double HR_54 = 0;
double BS_55 = 0;
V yb_56 = default;
V quad_57 = default;
V boardG_58 = default;
V restG_59 = default;
V shG_60 = default;
V flyG_61 = default;
V guideG_62 = default;
V flag_63 = default;
Tup fp_64 = default;
V fp2_65 = default;
V cloth_66 = default;
V windTx_67 = default;
V me_68 = default;
double mz_69 = 0;
double mx_70 = 0;
Tup mp_71 = default;
Tup REL_72 = default;
V bags_73 = default;
double left_74 = 0;
V cur_75 = default;
V drag_76 = default;
V wind_77 = default;
V tNow_78 = default;
V throwT_79 = default;
V settleT_80 = default;
JsStrBuf phase_81 = null;
double inHole_82 = 0;
V mkBag_83 = default;
V newWind_84 = default;
V toss_85 = default;
V tally_86 = default;
V settle_87 = default;
V api_88 = default;
if (_self34.IsNullish) _self34 = GlobalV;
mkBag_83 = Fn((V _self89, int _argc90, V _a92, V _a93, V _a94, V _a95, V[] _rest91) => {
V g_96 = default;
V sh_97 = default;
V b_98 = default;
V st_99 = default;
if (_self89.IsNullish) _self89 = GlobalV;
g_96 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, flyG_61);
sh_97 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[0], _ln[0], ((V)("#3a2a55")), ((V)(0.18))), shG_60);
b_98 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[1], _ln[1], ((V)("#e8483c")), ((V)("#b5322a")), ((V)(1D))), g_96);
st_99 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[2], _ln[2], ((V)("none")), ((V)("#ffd2cc")), ((V)(0.9)), ((V)("1.6 1.6"))), g_96);
return Lit(ref _sh[3], _ln[3], g_96, sh_97, b_98, st_99, REL_72.Get(0), REL_72.Get(1), REL_72.Get(2), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)("hand")), ((V)(0D)), Arr(((V)(0D)), ((V)(1D))));
return default;
}, 0, "mkBag", false);
newWind_84 = Fn((V _self100, int _argc101, V _a103, V _a104, V _a105, V _a106, V[] _rest102) => {
MC[] _mc108 = _mc;
IC[] _ic107 = _ic;
if (_self100.IsNullish) _self100 = GlobalV;
wind_77 = ((V)((Round((((ToNum(InvokeC(GV("Math", ref _ic107[5]), "random", ref _mc108[0])) - 0.5) * 2D) * 6D)) / 10D)));
SetC(windTx_67, "textContent", ((V)((SEqN(wind_77, 0D) ? "No wind" : JsStrBuf.Begin().S("Wind ").S((LtN(wind_77, 0D) ? "\u2190 " : "\u2192 ")).V(InvokeC(((V)(System.Math.Abs(ToNum(wind_77)))), "toFixed", ref _mc108[1], ((V)(1D)))).End()))), ref _ic107[6]);
return default;
}, 0, "newWind", false);
toss_85 = Fn((V _self109, int _argc110, V px_116, V py_117, V _a114, V _a115, V[] _rest111) => {
MC[] _mc125 = _mc;
IC[] _ic124 = _ic;
double len_118 = 0;
V p_119 = default;
double a_120 = 0;
double th_121 = 0;
double v_122 = 0;
double ph_123 = 0;
if (_self109.IsNullish) _self109 = GlobalV;
if ((!(Truthy(cur_75)) || !string.Equals(phase_81.Str, "aim"))) {
return default;
}
len_118 = Hypot(ToNum(px_116), ToNum(py_117));
if ((LtN(py_117, 18D) || (len_118 < 30D))) {
SetC(cur_75, "st8", ((V)("hand")), ref _ic124[7]);
return default;
}
p_119 = Call(cl_19, V.Undef, ((V)((len_118 / 160D))), ((V)(0.05)), ((V)(1.3)));
a_120 = FdLibm.Atan2((-ToNum(px_116)), ToNum(py_117));
th_121 = ((38D * System.Math.PI) / 180D);
v_122 = (3.6 + (ToNum(p_119) * 4.2));
ph_123 = (FdLibm.Atan2((-ToNum(REL_72.Get(0))), (HZ_53 - ToNum(REL_72.Get(2)))) + (a_120 * 0.42));
Object_assign(cur_75, Lit(ref _sh[4], _ln[4], ((V)("fly")), ((V)(((FdLibm.Sin(ph_123) * v_122) * FdLibm.Cos(th_121)))), ((V)(((FdLibm.Cos(ph_123) * v_122) * FdLibm.Cos(th_121)))), ((V)((v_122 * FdLibm.Sin(th_121)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic124[8]), "random", ref _mc125[2])) - 0.5) * 700D)))));
PushC(bags_73, ref _mc125[3], cur_75);
cur_75 = V.Null;
left_74--;
phase_81.Set("fly");
throwT_79 = tNow_78;
InvokeC(SFX_23, "whoosh", ref _mc125[4]);
InvokeC(ctx_41, "timer", ref _mc125[5], ((V)(JsStrBuf.Begin().S("Bags ").N(left_74).End())));
return default;
}, 2, "toss", false);
tally_86 = Fn((V _self126, int _argc127, V _a129, V _a130, V _a131, V _a132, V[] _rest128) => {
MC[] _mc143 = _mc;
double s_133 = 0;
if (_self126.IsNullish) _self126 = GlobalV;
s_133 = 0D;
inHole_82 = 0D;
InvokeC(bags_73, "forEach", ref _mc143[6], Fn((V _arrowThis141, int _argc134, V b_140, V _a137, V _a138, V _a139, V[] _rest135) => {
IC[] _ic142 = _ic;
if (SEqS(GetC(b_140, "st8", ref _ic142[9]), "hole")) {
s_133 = (s_133 + 3D);
inHole_82++;
} else {
if (((SEqS(GetC(b_140, "st8", ref _ic142[10]), "board") || SEqS(GetC(b_140, "st8", ref _ic142[11]), "slide")) && !Call(yb_56, V.Undef, GetC(b_140, "x", ref _ic142[12]), GetC(b_140, "z", ref _ic142[13])).IsNullish)) {
s_133 = (s_133 + 1D);
}
}
return default;
}, 1, "", true));
return ((V)(s_133));
return default;
}, 0, "tally", false);
settle_87 = Fn((V _self144, int _argc145, V _a147, V _a148, V _a149, V _a150, V[] _rest146) => {
MC[] _mc154 = _mc;
IC[] _ic153 = _ic;
V before_151 = default;
V now_152 = default;
if (_self144.IsNullish) _self144 = GlobalV;
before_151 = GetC(ctx_41, "score", ref _ic153[14]);
now_152 = Call(tally_86, V.Undef);
// (2026-12-23, the user: 2 coins each, 4 a special one) the bags on the board and in the hole as they lie: yard-host.js YardGames.pay
bool moved_c = false;
if (Truthy(Get(YG_16, "pay"))) { moved_c = Truthy(Invoke(Get(YG_16, "pay"), "set", ((V)(0D)), ((V)(ToNum(now_152) - 3D * inHole_82)))); if (Truthy(Invoke(Get(YG_16, "pay"), "set", ((V)(1D)), ((V)(inHole_82))))) moved_c = true; }
if (moved_c || !SEq(now_152, before_151)) {
InvokeC(ctx_41, "setScore", ref _mc154[7], now_152);
}
return default;
}, 0, "settle", false);
{ V _t155 = ctx_41;
if (_t155.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t155));
{ V _t156 = Get(_t155, "bg");
bg_42 = _t156; }
{ V _t157 = Get(_t155, "fg");
fg_43 = _t157; }
{ V _t158 = Get(_t155, "W");
W_44 = _t158; }
{ V _t159 = Get(_t155, "H");
H_45 = _t159; } }
P_46 = InvokeC(YG_16, "cam", ref _mc160[8], ((V)(2.4)), ((V)(1.45)), ((V)(116D)), ((V)(206D)));
G_47 = 9.8;
BW_48 = 0.86;
ZF_49 = 3D;
ZB_50 = 4.6;
YF_51 = 0.08;
YB_52 = 0.34;
HZ_53 = 4.3;
HR_54 = 0.115;
BS_55 = 0.075;
InvokeC(YG_16, "yard", ref _mc160[9], bg_42, Lit(ref _sh[5], _ln[5], ((V)(116D))));
yb_56 = Fn((V _arrowThis169, int _argc161, V x_167, V z_168, V _a165, V _a166, V[] _rest162) => {
return ((((System.Math.Abs(ToNum(x_167)) <= (BW_48 / 2D)) && GeN(z_168, ZF_49)) && LeN(z_168, ZB_50)) ? Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)(((ToNum(z_168) - ZF_49) / (ZB_50 - ZF_49))))) : V.Null);
}, 2, "", true);
quad_57 = Fn((V _arrowThis179, int _argc170, V pts_176, V a_177, V p_178, V _a175, V[] _rest171) => {
MC[] _mc189 = _mc;
return Call(S_17, V.Undef, ((V)("path")), Object_assign(Lit(ref _sh[6], _ln[6], ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_176, "map", ref _mc189[10], Fn((V _arrowThis187, int _argc180, V q_186, V _a183, V _a184, V _a185, V[] _rest181) => {
Tup s_188 = default;
s_188 = CallT(P_46, V.Undef, GetI(q_186, 0), GetI(q_186, 1), GetI(q_186, 2));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_188.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_188.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _mc189[11], ((V)("L")))).S("Z").End()))), a_177), (p_178 is var _t190 && Truthy(_t190) ? _t190 : bg_42));
}, 3, "", true);
boardG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_42);
{
Tup g0_191 = default;
double zm_192 = 0;
JsStrBuf d_193 = null;
g0_191 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((ZF_49 + ZB_50) / 2D))));
Invoke(YG_16, "shadow", boardG_58, g0_191.Get(0), Add(g0_191.Get(1), ((V)(6D))), ((V)((0.62 * ToNum(g0_191.Get(2))))), ((V)(0.2)));
InvokeC(Arr(Arr(((V)((((-BW_48) / 2D) + 0.06)))), Arr(((V)(((BW_48 / 2D) - 0.06))))), "forEach", ref _mc160[12], Fn((V _arrowThis203, int _argc194, V _a196, V _a197, V _a198, V _a199, V[] _rest195) => {
V x_202 = default;
{ V _t200 = ListOf(_a196);
{ V _t201 = GetIdx(_t200, 0D);
x_202 = _t201; }
}
return Call(quad_57, V.Undef, Arr(Arr(((V)((ToNum(x_202) - 0.025))), ((V)(0D)), ((V)((ZB_50 - 0.05)))), Arr(Add(x_202, ((V)(0.025))), ((V)(0D)), ((V)((ZB_50 - 0.05)))), Arr(Add(x_202, ((V)(0.025))), ((V)(YB_52)), ((V)((ZB_50 - 0.05)))), Arr(((V)((ToNum(x_202) - 0.025))), ((V)(YB_52)), ((V)((ZB_50 - 0.05))))), Lit(ref _sh[7], _ln[7], ((V)("#1d4fa0"))), boardG_58);
}, 1, "", true));
Call(quad_57, V.Undef, Arr(Arr(((V)(((-BW_48) / 2D))), ((V)((YF_51 - 0.06))), ((V)(ZF_49))), Arr(((V)((BW_48 / 2D))), ((V)((YF_51 - 0.06))), ((V)(ZF_49))), Arr(((V)((BW_48 / 2D))), ((V)(YF_51)), ((V)(ZF_49))), Arr(((V)(((-BW_48) / 2D))), ((V)(YF_51)), ((V)(ZF_49)))), Lit(ref _sh[8], _ln[8], ((V)("#2a5fb0"))), boardG_58);
Call(quad_57, V.Undef, Arr(Arr(((V)(((-BW_48) / 2D))), ((V)(YF_51)), ((V)(ZF_49))), Arr(((V)((BW_48 / 2D))), ((V)(YF_51)), ((V)(ZF_49))), Arr(((V)((BW_48 / 2D))), ((V)(YB_52)), ((V)(ZB_50))), Arr(((V)(((-BW_48) / 2D))), ((V)(YB_52)), ((V)(ZB_50)))), Lit(ref _sh[9], _ln[9], ((V)("#3b7fe0"))), boardG_58);
Call(quad_57, V.Undef, Arr(Arr(((V)((((-BW_48) / 2D) + 0.04))), ((V)((YF_51 + 0.003))), ((V)((ZF_49 + 0.04)))), Arr(((V)(((BW_48 / 2D) - 0.04))), ((V)((YF_51 + 0.003))), ((V)((ZF_49 + 0.04)))), Arr(((V)(((BW_48 / 2D) - 0.04))), ((V)((YB_52 + 0.003))), ((V)((ZB_50 - 0.04)))), Arr(((V)((((-BW_48) / 2D) + 0.04))), ((V)((YB_52 + 0.003))), ((V)((ZB_50 - 0.04))))), Lit(ref _sh[10], _ln[10], ((V)("none")), ((V)("#ffffff")), ((V)(1.6)), ((V)(0.55))), boardG_58);
zm_192 = (ZF_49 + 0.55);
Call(quad_57, V.Undef, Arr(Arr(((V)(((-BW_48) / 2D))), Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)(((zm_192 - ZF_49) / 1.6)))), ((V)(zm_192))), Arr(((V)((BW_48 / 2D))), Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)(((zm_192 - ZF_49) / 1.6)))), ((V)(zm_192))), Arr(((V)((BW_48 / 2D))), Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)((((zm_192 + 0.08) - ZF_49) / 1.6)))), ((V)((zm_192 + 0.08)))), Arr(((V)(((-BW_48) / 2D))), Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)((((zm_192 + 0.08) - ZF_49) / 1.6)))), ((V)((zm_192 + 0.08))))), Lit(ref _sh[11], _ln[11], ((V)("#ffffff")), ((V)(0.8))), boardG_58);
d_193 = JsStrBuf.Local("");
{
double i_204 = 0;
i_204 = 0D;
while (true) {
if (!((i_204 <= 24D))) break;
double a_206 = 0;
double x_207 = 0;
double z_208 = 0;
Tup s_209 = default;
a_206 = (((i_204 / 24D) * System.Math.PI) * 2D);
x_207 = (FdLibm.Cos(a_206) * HR_54);
z_208 = (HZ_53 + (FdLibm.Sin(a_206) * HR_54));
s_209 = CallT(P_46, V.Undef, ((V)(x_207)), Add(Call(lerp_20, V.Undef, ((V)(YF_51)), ((V)(YB_52)), ((V)(((z_208 - ZF_49) / 1.6)))), ((V)(0.002))), ((V)(z_208)));
d_193.S((NumTruthy(i_204) ? "L" : "M")).V(Call(r2_21, V.Undef, s_209.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_209.Get(1)));
i_204++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[12], _ln[12], ((V)(string.Concat(d_193.Str, "Z"))), ((V)("#14213a")), ((V)("#2a5fb0")), ((V)(1.5))), boardG_58);
}
restG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_42);
shG_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_42);
flyG_61 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
guideG_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_43);
flag_63 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_42);
fp_64 = CallT(P_46, V.Undef, ((V)(((BW_48 / 2D) + 0.45))), ((V)(0D)), ((V)((ZB_50 - 0.1))));
fp2_65 = Call(P_46, V.Undef, ((V)(((BW_48 / 2D) + 0.45))), ((V)(1.25)), ((V)((ZB_50 - 0.1))));
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[13], _ln[13], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, fp_64.Get(0))).S(" ").V(Call(r2_21, V.Undef, fp_64.Get(1))).S("L").V(Call(r2_21, V.Undef, GetI(fp2_65, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(fp2_65, 1))).End())), ((V)("#ffffff")), ((V)(2.4))), flag_63);
cloth_66 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[14], _ln[14], ((V)("#ffcf3a")), ((V)("#e09a14")), ((V)(1D))), flag_63);
windTx_67 = Call(D_18, V.Undef, ((V)("div")), Lit(ref _sh[15], _ln[15], ((V)("yg-pill")), ((V)("position:absolute;right:3%;top:12.5%;font-size:13px;padding:5px 9px;"))), InvokeC(GetC(GetC(ctx_41, "crl", ref _ic210[15]), "parentNode", ref _ic210[16]), "querySelector", ref _mc160[13], ((V)(".yg-hud"))));
me_68 = InvokeC(ctx_41, "creature", ref _mc160[14], GetC(ctx_41, "playerKey", ref _ic210[17]), Lit(ref _sh[16], _ln[16], ((V)(198D))));
mz_69 = 0.42;
mx_70 = (-0.42);
mp_71 = CallT(P_46, V.Undef, ((V)(mx_70)), ((V)(0D)), ((V)(mz_69)));
InvokeC(me_68, "set", ref _mc160[15], mp_71.Get(0), mp_71.Get(1), ((V)((0.78 * ToNum(mp_71.Get(2))))));
Invoke(YG_16, "shadow", shG_60, mp_71.Get(0), ((V)((ToNum(mp_71.Get(1)) - 2D))), ((V)((0.3 * ToNum(mp_71.Get(2))))), ((V)(0.2)));
REL_72 = new Tup(((V)((mx_70 + 0.2))), ((V)(0.72)), ((V)((mz_69 + 0.18))));
bags_73 = Arr();
left_74 = 8D;
cur_75 = V.Null;
drag_76 = V.Null;
wind_77 = ((V)(0D));
tNow_78 = ((V)(0D));
throwT_79 = ((V)((-9D)));
settleT_80 = ((V)(0D));
phase_81 = new JsStrBuf("aim");
inHole_82 = 0D;
api_88 = NewObj(10).Put("start", Fn((V _self211, int _argc212, V _a214, V _a215, V _a216, V _a217, V[] _rest213) => {
MC[] _mc228 = _mc;
if (_self211.IsNullish) _self211 = GlobalV;
InvokeC(bags_73, "forEach", ref _mc228[18], Fn((V _arrowThis225, int _argc218, V b_224, V _a221, V _a222, V _a223, V[] _rest219) => {
MC[] _mc227 = _mc;
IC[] _ic226 = _ic;
InvokeC(GetC(b_224, "g", ref _ic226[18]), "remove", ref _mc227[16]);
InvokeC(GetC(b_224, "sh", ref _ic226[19]), "remove", ref _mc227[17]);
return default;
}, 1, "", true));
bags_73 = Arr();
left_74 = 8D;
cur_75 = Call(mkBag_83, V.Undef);
phase_81.Set("aim");
if (Truthy(Get(YG_16, "pay"))) Invoke(Get(YG_16, "pay"), "start", ctx_41, Arr(Arr(((V)("on the board")), ((V)("on the board")), ((V)(2D))), Arr(((V)("in the hole")), ((V)("in the hole")), ((V)(4D)))));
InvokeC(ctx_41, "setScore", ref _mc228[19], ((V)(0D)));
InvokeC(ctx_41, "timer", ref _mc228[20], ((V)("Bags 8")));
Call(newWind_84, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self229, int _argc230, V p_236, V _a233, V _a234, V _a235, V[] _rest231) => {
IC[] _ic238 = _ic;
if (_self229.IsNullish) _self229 = GlobalV;
if (Truthy(((string.Equals(phase_81.Str, "aim") ? V.True : V.False) is var _t237 && !Truthy(_t237) ? _t237 : cur_75))) {
drag_76 = Lit(ref _sh[17], _ln[17], GetC(p_236, "x", ref _ic238[20]), GetC(p_236, "y", ref _ic238[21]), GetC(p_236, "x", ref _ic238[22]), GetC(p_236, "y", ref _ic238[23]));
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self239, int _argc240, V p_246, V _a243, V _a244, V _a245, V[] _rest241) => {
IC[] _ic247 = _ic;
if (_self239.IsNullish) _self239 = GlobalV;
if (Truthy(drag_76)) {
SetC(drag_76, "x", GetC(p_246, "x", ref _ic247[24]), ref _ic247[25]);
SetC(drag_76, "y", GetC(p_246, "y", ref _ic247[26]), ref _ic247[27]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self248, int _argc249, V p_255, V _a252, V _a253, V _a254, V[] _rest250) => {
IC[] _ic257 = _ic;
V d_256 = default;
if (_self248.IsNullish) _self248 = GlobalV;
if (!(Truthy(drag_76))) {
return default;
}
d_256 = drag_76;
drag_76 = V.Null;
Call(toss_85, V.Undef, ((V)((ToNum(GetC(p_255, "x", ref _ic257[28])) - ToNum(GetC(d_256, "x0", ref _ic257[29]))))), ((V)((ToNum(GetC(p_255, "y", ref _ic257[30])) - ToNum(GetC(d_256, "y0", ref _ic257[31]))))));
return default;
}, 1, "up", false)).Put("key", Fn((V _self258, int _argc259, V k_265, V dn_266, V _a263, V _a264, V[] _rest260) => {
if (_self258.IsNullish) _self258 = GlobalV;
if (Truthy((dn_266 is var _t267 && !Truthy(_t267) ? _t267 : ((SEqS(k_265, " ") || SEqS(k_265, "ArrowUp")) ? V.True : V.False)))) {
Call(toss_85, V.Undef, ((V)(0D)), ((V)(112D)));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_toss", Fn((V _arrowThis276, int _argc268, V px_274, V py_275, V _a272, V _a273, V[] _rest269) => {
return Call(toss_85, V.Undef, px_274, py_275);
}, 2, "_toss", true)).Put("_state", Fn((V _arrowThis283, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
MC[] _mc294 = _mc;
return Lit(ref _sh[18], _ln[18], ((V)(phase_81.Str)), ((V)(left_74)), Call(tally_86, V.Undef), wind_77, InvokeC(bags_73, "map", ref _mc294[23], Fn((V _arrowThis291, int _argc284, V b_290, V _a287, V _a288, V _a289, V[] _rest285) => {
MC[] _mc293 = _mc;
IC[] _ic292 = _ic;
return ((V)(JsStrBuf.Begin().V(GetC(b_290, "st8", ref _ic292[32])).S("@").V(InvokeC(GetC(b_290, "x", ref _ic292[33]), "toFixed", ref _mc293[21], ((V)(2D)))).S(",").V(InvokeC(GetC(b_290, "z", ref _ic292[34]), "toFixed", ref _mc293[22], ((V)(2D)))).End()));
}, 1, "", true)));
}, 0, "_state", true)).Put("_wind", Fn((V _arrowThis302, int _argc295, V w_301, V _a298, V _a299, V _a300, V[] _rest296) => {
wind_77 = w_301;
return default;
}, 1, "_wind", true)).Put("celebrate", Fn((V _self303, int _argc304, V st_310, V _a307, V _a308, V _a309, V[] _rest305) => {
MC[] _mc311 = _mc;
if (_self303.IsNullish) _self303 = GlobalV;
InvokeC(me_68, "yaw", ref _mc311[24], ((V)(0D)));
InvokeC(me_68, "play", ref _mc311[25], ((V)((GeN(st_310, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self312, int _argc313, V dt_319, V t_320, V _a317, V _a318, V[] _rest314) => {
MC[] _mc333 = _mc;
IC[] _ic330 = _ic;
V pull_321 = default;
double ts_322 = 0;
V E_323 = default;
if (_self312.IsNullish) _self312 = GlobalV;
tNow_78 = t_320;
{
foreach (V _k324 in new JsIter(bags_73)) {
V b_325 = default;
b_325 = _k324;
double n_326 = 0;
n_326 = 4D;
{
double i_327 = 0;
i_327 = 0D;
while (true) {
if (!((i_327 < n_326))) break;
double h_329 = 0;
h_329 = (ToNum(dt_319) / n_326);
if (SEqS(GetC(b_325, "st8", ref _ic330[35]), "fly")) {
V y0_331 = default;
OpSetC(b_325, "vy", 1, ((V)((G_47 * h_329))), ref _ic330[36]);
OpSetC(b_325, "vx", 0, ((V)((ToNum(wind_77) * h_329))), ref _ic330[37]);
OpSetC(b_325, "x", 0, ((V)((ToNum(GetC(b_325, "vx", ref _ic330[38])) * h_329))), ref _ic330[39]);
OpSetC(b_325, "y", 0, ((V)((ToNum(GetC(b_325, "vy", ref _ic330[40])) * h_329))), ref _ic330[41]);
OpSetC(b_325, "z", 0, ((V)((ToNum(GetC(b_325, "vz", ref _ic330[42])) * h_329))), ref _ic330[43]);
OpSetC(b_325, "rot", 0, ((V)((ToNum(GetC(b_325, "vr", ref _ic330[44])) * h_329))), ref _ic330[45]);
y0_331 = Call(yb_56, V.Undef, GetC(b_325, "x", ref _ic330[46]), GetC(b_325, "z", ref _ic330[47]));
if ((!y0_331.IsNullish && Le(GetC(b_325, "y", ref _ic330[48]), Add(y0_331, ((V)(0.02)))))) {
if ((Hypot(ToNum(GetC(b_325, "x", ref _ic330[49])), (ToNum(GetC(b_325, "z", ref _ic330[50])) - HZ_53)) < (HR_54 - 0.02))) {
Tup s_332 = default;
SetC(b_325, "st8", ((V)("hole")), ref _ic330[51]);
SetC(b_325, "ht", t_320, ref _ic330[52]);
InvokeC(SFX_23, "swish", ref _mc333[26]);
Call(GV("setTimeout", ref _ic330[55]), V.Undef, GetC(SFX_23, "score", ref _ic330[54]), ((V)(60D)));
s_332 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(YB_52)), ((V)(HZ_53)));
InvokeC(ctx_41, "toast", ref _mc333[27], ((V)("Airmail!")), s_332.Get(0), ((V)((ToNum(s_332.Get(1)) - 40D))), ((V)("#ffe36e")));
Invoke(ctx_41, "toast", ((V)("+4 coins")), s_332.Get(0), ((V)((ToNum(s_332.Get(1)) - 14D))), ((V)("#ffd84a")));
InvokeC(ctx_41, "burst", ref _mc333[28], s_332.Get(0), s_332.Get(1), ((V)("confetti")), ((V)(14D)));
} else {
double hs_334 = 0;
SetC(b_325, "st8", ((V)("slide")), ref _ic330[56]);
SetC(b_325, "y", Add(y0_331, ((V)(0.02))), ref _ic330[57]);
hs_334 = (Hypot(ToNum(GetC(b_325, "vx", ref _ic330[58])), ToNum(GetC(b_325, "vz", ref _ic330[59]))) * 0.5);
SetC(b_325, "sp", ((V)(hs_334)), ref _ic330[60]);
SetC(b_325, "dir", Arr(((V)((ToNum(GetC(b_325, "vx", ref _ic330[61])) / ToNum((((V)(Hypot(ToNum(GetC(b_325, "vx", ref _ic330[62])), ToNum(GetC(b_325, "vz", ref _ic330[63]))))) is var _t335 && Truthy(_t335) ? _t335 : ((V)(1D))))))), ((V)((ToNum(GetC(b_325, "vz", ref _ic330[64])) / ToNum((((V)(Hypot(ToNum(GetC(b_325, "vx", ref _ic330[65])), ToNum(GetC(b_325, "vz", ref _ic330[66]))))) is var _t336 && Truthy(_t336) ? _t336 : ((V)(1D)))))))), ref _ic330[67]);
OpSetC(b_325, "vr", 2, ((V)(0.2)), ref _ic330[68]);
InvokeC(SFX_23, "thud", ref _mc333[29]);
}
} else {
if (LeN(GetC(b_325, "y", ref _ic330[69]), 0.03)) {
SetC(b_325, "st8", ((V)("grass")), ref _ic330[70]);
SetC(b_325, "y", ((V)(0.03)), ref _ic330[71]);
InvokeC(SFX_23, "thud", ref _mc333[30]);
}
}
} else {
if (SEqS(GetC(b_325, "st8", ref _ic330[72]), "slide")) {
V y0_337 = default;
SetC(b_325, "sp", ((V)(Max(0D, (ToNum(GetC(b_325, "sp", ref _ic330[73])) - (3.2 * h_329))))), ref _ic330[74]);
OpSetC(b_325, "x", 0, ((V)(((ToNum(GetI(GetC(b_325, "dir", ref _ic330[75]), 0)) * ToNum(GetC(b_325, "sp", ref _ic330[76]))) * h_329))), ref _ic330[77]);
OpSetC(b_325, "z", 0, ((V)(((ToNum(GetI(GetC(b_325, "dir", ref _ic330[78]), 1)) * ToNum(GetC(b_325, "sp", ref _ic330[79]))) * h_329))), ref _ic330[80]);
OpSetC(b_325, "rot", 0, ((V)(((ToNum(GetC(b_325, "vr", ref _ic330[81])) * h_329) * 0.2))), ref _ic330[82]);
y0_337 = Call(yb_56, V.Undef, GetC(b_325, "x", ref _ic330[83]), GetC(b_325, "z", ref _ic330[84]));
if (y0_337.IsNullish) {
SetC(b_325, "st8", ((V)("fall")), ref _ic330[85]);
SetC(b_325, "vy", ((V)(0D)), ref _ic330[86]);
SetC(b_325, "vx", ((V)((ToNum(GetI(GetC(b_325, "dir", ref _ic330[87]), 0)) * ToNum(GetC(b_325, "sp", ref _ic330[88]))))), ref _ic330[89]);
SetC(b_325, "vz", ((V)((ToNum(GetI(GetC(b_325, "dir", ref _ic330[90]), 1)) * ToNum(GetC(b_325, "sp", ref _ic330[91]))))), ref _ic330[92]);
} else {
SetC(b_325, "y", Add(y0_337, ((V)(0.02))), ref _ic330[93]);
if ((Hypot(ToNum(GetC(b_325, "x", ref _ic330[94])), (ToNum(GetC(b_325, "z", ref _ic330[95])) - HZ_53)) < (HR_54 - 0.035))) {
Tup s_338 = default;
SetC(b_325, "st8", ((V)("hole")), ref _ic330[96]);
SetC(b_325, "ht", t_320, ref _ic330[97]);
InvokeC(SFX_23, "swish", ref _mc333[31]);
Call(GV("setTimeout", ref _ic330[100]), V.Undef, GetC(SFX_23, "score", ref _ic330[99]), ((V)(60D)));
s_338 = CallT(P_46, V.Undef, ((V)(0D)), ((V)(YB_52)), ((V)(HZ_53)));
InvokeC(ctx_41, "toast", ref _mc333[32], ((V)("In the hole!")), s_338.Get(0), ((V)((ToNum(s_338.Get(1)) - 40D))), ((V)("#ffe36e")));
Invoke(ctx_41, "toast", ((V)("+4 coins")), s_338.Get(0), ((V)((ToNum(s_338.Get(1)) - 14D))), ((V)("#ffd84a")));
InvokeC(ctx_41, "burst", ref _mc333[33], s_338.Get(0), s_338.Get(1), ((V)("confetti")), ((V)(12D)));
}
{
foreach (V _k339 in new JsIter(bags_73)) {
V o_340 = default;
o_340 = _k339;
if (((!SEq(o_340, b_325) && (SEqS(GetC(o_340, "st8", ref _ic330[101]), "board") || SEqS(GetC(o_340, "st8", ref _ic330[102]), "slide"))) && (Hypot((ToNum(GetC(o_340, "x", ref _ic330[103])) - ToNum(GetC(b_325, "x", ref _ic330[104]))), (ToNum(GetC(o_340, "z", ref _ic330[105])) - ToNum(GetC(b_325, "z", ref _ic330[106])))) < (BS_55 * 2D)))) {
double nx_341 = 0;
double nz_342 = 0;
V nl_343 = default;
nx_341 = (ToNum(GetC(o_340, "x", ref _ic330[107])) - ToNum(GetC(b_325, "x", ref _ic330[108])));
nz_342 = (ToNum(GetC(o_340, "z", ref _ic330[109])) - ToNum(GetC(b_325, "z", ref _ic330[110])));
nl_343 = (((V)(Hypot(nx_341, nz_342))) is var _t344 && Truthy(_t344) ? _t344 : ((V)(1D)));
SetC(o_340, "st8", ((V)("slide")), ref _ic330[111]);
SetC(o_340, "dir", Arr(((V)((nx_341 / ToNum(nl_343)))), ((V)((nz_342 / ToNum(nl_343))))), ref _ic330[112]);
SetC(o_340, "sp", ((V)(Max(ToNum((GetC(o_340, "sp", ref _ic330[113]) is var _t345 && Truthy(_t345) ? _t345 : ((V)(0D)))), (ToNum(GetC(b_325, "sp", ref _ic330[114])) * 0.75)))), ref _ic330[115]);
OpSetC(b_325, "sp", 2, ((V)(0.3)), ref _ic330[116]);
SetC(o_340, "x", Add(GetC(b_325, "x", ref _ic330[117]), ((V)(((ToNum(GetI(GetC(o_340, "dir", ref _ic330[118]), 0)) * BS_55) * 2.02)))), ref _ic330[119]);
SetC(o_340, "z", Add(GetC(b_325, "z", ref _ic330[120]), ((V)(((ToNum(GetI(GetC(o_340, "dir", ref _ic330[121]), 1)) * BS_55) * 2.02)))), ref _ic330[122]);
InvokeC(SFX_23, "tap", ref _mc333[34]);
}
}
}
if (LeN(GetC(b_325, "sp", ref _ic330[123]), 0D)) {
SetC(b_325, "st8", ((V)("board")), ref _ic330[124]);
}
}
} else {
if (SEqS(GetC(b_325, "st8", ref _ic330[125]), "fall")) {
OpSetC(b_325, "vy", 1, ((V)((G_47 * h_329))), ref _ic330[126]);
OpSetC(b_325, "x", 0, ((V)((ToNum(GetC(b_325, "vx", ref _ic330[127])) * h_329))), ref _ic330[128]);
OpSetC(b_325, "z", 0, ((V)((ToNum(GetC(b_325, "vz", ref _ic330[129])) * h_329))), ref _ic330[130]);
OpSetC(b_325, "y", 0, ((V)((ToNum(GetC(b_325, "vy", ref _ic330[131])) * h_329))), ref _ic330[132]);
if (LeN(GetC(b_325, "y", ref _ic330[133]), 0.03)) {
SetC(b_325, "y", ((V)(0.03)), ref _ic330[134]);
SetC(b_325, "st8", ((V)("grass")), ref _ic330[135]);
}
}
}
}
i_327++;
}
}
}
}
if (((string.Equals(phase_81.Str, "fly") && !(Truthy(InvokeC(bags_73, "some", ref _mc333[35], Fn((V _arrowThis353, int _argc346, V b_352, V _a349, V _a350, V _a351, V[] _rest347) => {
IC[] _ic354 = _ic;
return (((SEqS(GetC(b_352, "st8", ref _ic354[136]), "fly") || SEqS(GetC(b_352, "st8", ref _ic354[137]), "slide")) || SEqS(GetC(b_352, "st8", ref _ic354[138]), "fall")) ? V.True : V.False);
}, 1, "", true))))) && ((ToNum(t_320) - ToNum(throwT_79)) > 500D))) {
V last_355 = default;
Call(settle_87, V.Undef);
phase_81.Set("wait");
settleT_80 = t_320;
last_355 = GetIdx(bags_73, (ToNum(GetLen(bags_73)) - 1D));
if (SEqS(GetC(last_355, "st8", ref _ic330[139]), "board")) {
InvokeC(ctx_41, "toast", ref _mc333[36], ((V)("On the board!")), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.36))), ((V)("#ffffff")));
Invoke(ctx_41, "toast", ((V)("+2 coins")), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.36 + 26D))), ((V)("#ffd84a")));
} else {
if (SEqS(GetC(last_355, "st8", ref _ic330[140]), "grass")) {
InvokeC(ctx_41, "toast", ref _mc333[37], ((V)((LtN(GetC(last_355, "z", ref _ic330[141]), ZF_49) ? "Short" : "Missed"))), ((V)((ToNum(W_44) / 2D))), ((V)((ToNum(H_45) * 0.36))), ((V)("#ffffff")));
}
}
}
if ((string.Equals(phase_81.Str, "wait") && ((ToNum(t_320) - ToNum(settleT_80)) > 650D))) {
if ((left_74 > 0D)) {
cur_75 = Call(mkBag_83, V.Undef);
phase_81.Set("aim");
Call(newWind_84, V.Undef);
} else {
phase_81.Set("done");
Call(settle_87, V.Undef);
InvokeC(ctx_41, "finish", ref _mc333[39], Lit(ref _sh[19], _ln[19], ((V)(JsStrBuf.Begin().N(inHole_82).S(" in the hole \u00b7 ").V(GetLen(InvokeC(bags_73, "filter", ref _mc333[38], Fn((V _arrowThis363, int _argc356, V b_362, V _a359, V _a360, V _a361, V[] _rest357) => {
IC[] _ic364 = _ic;
return (SEqS(GetC(b_362, "st8", ref _ic364[142]), "board") ? V.True : V.False);
}, 1, "", true)))).S(" on the board").End()))));
}
}
pull_321 = (Truthy(drag_76) ? Call(cl_19, V.Undef, ((V)((Hypot((ToNum(GetC(drag_76, "x", ref _ic330[143])) - ToNum(GetC(drag_76, "x0", ref _ic330[144]))), (ToNum(GetC(drag_76, "y", ref _ic330[145])) - ToNum(GetC(drag_76, "y0", ref _ic330[146])))) / 200D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
ts_322 = (ToNum(t_320) - ToNum(throwT_79));
E_323 = ((ts_322 < 600D) ? Call(track_22, V.Undef, Arr(Arr(((V)(0D)), Lit(ref _sh[20], _ln[20], ((V)((-40D))), ((V)((-4D))), ((V)(0.04)))), Arr(((V)(120D)), Lit(ref _sh[21], _ln[21], ((V)(165D)), ((V)(6D)), ((V)((-0.06))), ((V)(2D)))), Arr(((V)(600D)), Lit(ref _sh[22], _ln[22], ((V)(20D)), ((V)(0D)), ((V)(0D)), ((V)(0D))))), ((V)(ts_322))) : Lit(ref _sh[23], _ln[23], Call(lerp_20, V.Undef, ((V)(30D)), ((V)((-60D))), pull_321), ((V)(((-6D) * ToNum(pull_321)))), ((V)((0.06 * ToNum(pull_321)))), ((V)((20D + (30D * ToNum(pull_321)))))));
InvokeC(me_68, "pose", ref _mc333[40], E_323);
InvokeC(me_68, "yaw", ref _mc333[41], ((V)((198D + (FdLibm.Sin((ToNum(t_320) / 1100D)) * 4D)))));
{
V k_365 = default;
V @base_366 = default;
double w_367 = 0;
double sg_368 = 0;
double wv_369 = 0;
k_365 = wind_77;
@base_366 = fp2_65;
w_367 = (22D * (SEqN(k_365, 0D) ? 0.25 : Min(1D, ((System.Math.Abs(ToNum(k_365)) / 0.6) + 0.3))));
sg_368 = (SEqN(k_365, 0D) ? 1D : Sign(ToNum(k_365)));
wv_369 = (FdLibm.Sin((ToNum(t_320) / 120D)) * 3D);
InvokeC(cloth_66, "setAttribute", ref _mc333[42], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetI(@base_366, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(@base_366, 1))).S("Q").V(Call(r2_21, V.Undef, Add(GetI(@base_366, 0), ((V)(((sg_368 * w_367) * 0.5)))))).S(" ").V(Call(r2_21, V.Undef, Add(Add(GetI(@base_366, 1), ((V)(wv_369))), ((V)((SEqN(k_365, 0D) ? 8D : 0D)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(@base_366, 0), ((V)((sg_368 * w_367)))))).S(" ").V(Call(r2_21, V.Undef, Add(Add(Add(GetI(@base_366, 1), ((V)(5D))), ((V)((wv_369 * 0.5)))), ((V)((SEqN(k_365, 0D) ? 10D : 0D)))))).S("L").V(Call(r2_21, V.Undef, GetI(@base_366, 0))).S(" ").V(Call(r2_21, V.Undef, Add(GetI(@base_366, 1), ((V)(13D))))).S("Z").End())));
}
if (Truthy(cur_75)) {
V k_370 = default;
k_370 = (Truthy(drag_76) ? Call(cl_19, V.Undef, ((V)((Hypot((ToNum(GetC(drag_76, "x", ref _ic330[147])) - ToNum(GetC(drag_76, "x0", ref _ic330[148]))), (ToNum(GetC(drag_76, "y", ref _ic330[149])) - ToNum(GetC(drag_76, "y0", ref _ic330[150])))) / 200D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
SetC(cur_75, "x", ((V)((ToNum(REL_72.Get(0)) - (0.08 * ToNum(k_370))))), ref _ic330[151]);
SetC(cur_75, "y", ((V)(((ToNum(REL_72.Get(1)) - (0.12 * ToNum(k_370))) + (FdLibm.Sin((ToNum(t_320) / 380D)) * 0.01)))), ref _ic330[152]);
SetC(cur_75, "z", ((V)((ToNum(REL_72.Get(2)) - (0.1 * ToNum(k_370))))), ref _ic330[153]);
}
{
foreach (V _k371 in new JsIter(new ArrBuilder().Add(cur_75).Spread(bags_73).V)) {
V b_372 = default;
b_372 = _k371;
V onB_373 = default;
Tup s_374 = default;
double sc_375 = 0;
double o_376 = 0;
double sq_377 = 0;
V rr_378 = default;
double c_379 = 0;
double sn_380 = 0;
V pts_381 = default;
V m_382 = default;
JsStrBuf d_383 = null;
V g0y_384 = default;
V gy_385 = default;
Tup gs_386 = default;
V hk_387 = default;
if (!(Truthy(b_372))) {
continue;
}
onB_373 = ((((SEqS(GetC(b_372, "st8", ref _ic330[154]), "board") || SEqS(GetC(b_372, "st8", ref _ic330[155]), "slide")) || SEqS(GetC(b_372, "st8", ref _ic330[156]), "grass")) || SEqS(GetC(b_372, "st8", ref _ic330[157]), "hole")) ? V.True : V.False);
if (Truthy((onB_373 is var _t388 && !Truthy(_t388) ? _t388 : (!SEq(GetC(GetC(b_372, "g", ref _ic330[158]), "parentNode", ref _ic330[159]), restG_59) ? V.True : V.False)))) {
InvokeC(restG_59, "appendChild", ref _mc333[43], GetC(b_372, "g", ref _ic330[160]));
}
s_374 = CallT(P_46, V.Undef, GetC(b_372, "x", ref _ic330[161]), GetC(b_372, "y", ref _ic330[162]), GetC(b_372, "z", ref _ic330[163]));
sc_375 = (ToNum(s_374.Get(2)) * BS_55);
o_376 = 1D;
sq_377 = (Truthy(onB_373) ? 0.42 : 0.9);
if (SEqS(GetC(b_372, "st8", ref _ic330[164]), "hole")) {
V u_389 = default;
u_389 = Call(cl_19, V.Undef, ((V)(((ToNum(t_320) - ToNum(GetC(b_372, "ht", ref _ic330[165]))) / 260D))), ((V)(0D)), ((V)(1D)));
o_376 = (1D - ToNum(u_389));
sq_377 = (0.42 * (1D - (ToNum(u_389) * 0.5)));
}
rr_378 = (GetC(b_372, "rot", ref _ic330[166]) is var _t390 && Truthy(_t390) ? _t390 : ((V)(0D)));
c_379 = FdLibm.Cos(((ToNum(rr_378) * System.Math.PI) / 180D));
sn_380 = FdLibm.Sin(((ToNum(rr_378) * System.Math.PI) / 180D));
pts_381 = InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D)))), "map", ref _mc333[44], FnTup((V _arrowThis402, int _argc391, V _a393, V _a394, V _a395, V _a396, V[] _rest392) => {
double X_403 = 0;
double Y_404 = 0;
V u_399 = default;
V v_401 = default;
{ V _t397 = ListOf(_a393);
{ V _t398 = GetIdx(_t397, 0D);
u_399 = _t398; }
{ V _t400 = GetIdx(_t397, 1D);
v_401 = _t400; }
}
X_403 = ((ToNum(u_399) * c_379) - (ToNum(v_401) * sn_380));
Y_404 = (((ToNum(u_399) * sn_380) + (ToNum(v_401) * c_379)) * sq_377);
return new Tup(Add(s_374.Get(0), ((V)((X_403 * sc_375)))), Add(s_374.Get(1), ((V)((Y_404 * sc_375)))));
return default;
}, 1, "", true));
m_382 = FnTup((V _arrowThis413, int _argc405, V a_411, V bb_412, V _a409, V _a410, V[] _rest406) => {
return new Tup(((V)((ToNum(Add(GetI(a_411, 0), GetI(bb_412, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_411, 1), GetI(bb_412, 1))) / 2D))));
}, 2, "", true);
d_383 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, CallT(m_382, V.Undef, GetI(pts_381, 3), GetI(pts_381, 0)).Get(0))).S(" ").V(Call(r2_21, V.Undef, CallT(m_382, V.Undef, GetI(pts_381, 3), GetI(pts_381, 0)).Get(1))).End());
{
double i_414 = 0;
i_414 = 0D;
while (true) {
if (!((i_414 < 4D))) break;
V a_416 = default;
V nb_417 = default;
Tup mm_418 = default;
a_416 = GetIdx(pts_381, i_414);
nb_417 = GetIdx(pts_381, ((i_414 + 1D) % 4D));
mm_418 = CallT(m_382, V.Undef, a_416, nb_417);
d_383.S("Q").V(Call(r2_21, V.Undef, GetI(a_416, 0))).S(" ").V(Call(r2_21, V.Undef, GetI(a_416, 1))).S(" ").V(Call(r2_21, V.Undef, mm_418.Get(0))).S(" ").V(Call(r2_21, V.Undef, mm_418.Get(1)));
i_414++;
}
}
InvokeC(GetC(b_372, "b", ref _ic330[167]), "setAttribute", ref _mc333[45], ((V)("d")), ((V)(string.Concat(d_383.Str, "Z"))));
InvokeC(GetC(b_372, "st", ref _ic330[168]), "setAttribute", ref _mc333[47], ((V)("d")), InvokeC(((V)(d_383.Str)), "replace", ref _mc333[46], NewRegExp(RX0, "[-\\d.]+", "g"), Fn((V _arrowThis426, int _argc419, V v_425, V _a422, V _a423, V _a424, V[] _rest420) => {
return v_425;
}, 1, "", true)));
InvokeC(GetC(b_372, "st", ref _ic330[169]), "setAttribute", ref _mc333[48], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(s_374.Get(0)) * 0.18))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(s_374.Get(1)) * 0.18))))).S(") scale(0.82)").End())));
InvokeC(GetC(b_372, "g", ref _ic330[170]), "setAttribute", ref _mc333[49], ((V)("opacity")), Call(r2_21, V.Undef, ((V)(o_376))));
g0y_384 = Call(yb_56, V.Undef, GetC(b_372, "x", ref _ic330[171]), GetC(b_372, "z", ref _ic330[172]));
gy_385 = (((!g0y_384.IsNullish && !SEqS(GetC(b_372, "st8", ref _ic330[173]), "grass")) && !SEqS(GetC(b_372, "st8", ref _ic330[174]), "fall")) ? g0y_384 : ((V)(0D)));
gs_386 = CallT(P_46, V.Undef, GetC(b_372, "x", ref _ic330[175]), gy_385, GetC(b_372, "z", ref _ic330[176]));
hk_387 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_372, "y", ref _ic330[177])) - ToNum(gy_385)) / 1.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(GetC(b_372, "sh", ref _ic330[178]), "setAttribute", ref _mc333[50], ((V)("cx")), Call(r2_21, V.Undef, gs_386.Get(0)));
InvokeC(GetC(b_372, "sh", ref _ic330[179]), "setAttribute", ref _mc333[51], ((V)("cy")), Call(r2_21, V.Undef, gs_386.Get(1)));
InvokeC(GetC(b_372, "sh", ref _ic330[180]), "setAttribute", ref _mc333[52], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((sc_375 * 1.1) * ToNum(hk_387))))));
InvokeC(GetC(b_372, "sh", ref _ic330[181]), "setAttribute", ref _mc333[53], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((sc_375 * 0.35) * ToNum(hk_387))))));
InvokeC(GetC(b_372, "sh", ref _ic330[183]), "setAttribute", ref _mc333[54], ((V)("opacity")), (SEqS(GetC(b_372, "st8", ref _ic330[182]), "hole") ? ((V)(0D)) : Call(r2_21, V.Undef, ((V)((0.22 * ToNum(hk_387)))))));
}
}
SetC(guideG_62, "innerHTML", ((V)("")), ref _ic330[184]);
if (Truthy((drag_76 is var _t427 && !Truthy(_t427) ? _t427 : cur_75))) {
double px_428 = 0;
double py_429 = 0;
double len_430 = 0;
px_428 = (ToNum(GetC(drag_76, "x", ref _ic330[185])) - ToNum(GetC(drag_76, "x0", ref _ic330[186])));
py_429 = (ToNum(GetC(drag_76, "y", ref _ic330[187])) - ToNum(GetC(drag_76, "y0", ref _ic330[188])));
len_430 = Hypot(px_428, py_429);
if ((py_429 > 18D)) {
V p_431 = default;
double a_432 = 0;
double th_433 = 0;
double v_434 = 0;
double ph_435 = 0;
V x_436 = default;
V y_437 = default;
V z_438 = default;
double vx_439 = 0;
double vz_440 = 0;
double vy_441 = 0;
p_431 = Call(cl_19, V.Undef, ((V)((len_430 / 160D))), ((V)(0.05)), ((V)(1.3)));
a_432 = FdLibm.Atan2((-px_428), py_429);
th_433 = ((38D * System.Math.PI) / 180D);
v_434 = (3.6 + (ToNum(p_431) * 4.2));
ph_435 = (FdLibm.Atan2((-ToNum(REL_72.Get(0))), (HZ_53 - ToNum(REL_72.Get(2)))) + (a_432 * 0.42));
x_436 = GetC(cur_75, "x", ref _ic330[189]);
y_437 = GetC(cur_75, "y", ref _ic330[190]);
z_438 = GetC(cur_75, "z", ref _ic330[191]);
vx_439 = ((FdLibm.Sin(ph_435) * v_434) * FdLibm.Cos(th_433));
vz_440 = ((FdLibm.Cos(ph_435) * v_434) * FdLibm.Cos(th_433));
vy_441 = (v_434 * FdLibm.Sin(th_433));
{
double i_442 = 0;
i_442 = 0D;
while (true) {
if (!((i_442 < 9D))) break;
double h_444 = 0;
Tup s_445 = default;
h_444 = 0.045;
vy_441 = (vy_441 - (G_47 * h_444));
x_436 = Add(x_436, ((V)((vx_439 * h_444))));
y_437 = Add(y_437, ((V)((vy_441 * h_444))));
z_438 = Add(z_438, ((V)((vz_440 * h_444))));
s_445 = CallT(P_46, V.Undef, x_436, y_437, z_438);
Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[24], _ln[24], Call(r2_21, V.Undef, s_445.Get(0)), Call(r2_21, V.Undef, s_445.Get(1)), Call(r2_21, V.Undef, ((V)(Max(1.5, (3.4 - (i_442 * 0.2)))))), ((V)("#ffffff")), Call(r2_21, V.Undef, ((V)((0.9 - (i_442 * 0.08)))))), guideG_62);
i_442++;
}
}
}
}
return default;
}, 2, "update", false)).V;
Call(newWind_84, V.Undef);
cur_75 = Call(mkBag_83, V.Undef);
return api_88;
return default;
}, 1, "make", false)).V);
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
