// yg-corn.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_corn_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("[-\\d.]+", "g");

        static readonly IC[] _ic = new IC[197];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
V YG_16 = default;
V S_17 = default;
V D_18 = default;
V cl_19 = default;
V lerp_20 = default;
V r2_21 = default;
V track_22 = default;
V SFX_23 = default;
V ICON_24 = default;
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if (((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1])))) || !(Truthy(GetC(YG_16, "cam", ref _ic[2]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t25 = YG_16;
if (_t25.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t25));
{ V _t26 = Get(_t25, "S");
S_17 = _t26; }
{ V _t27 = Get(_t25, "D");
D_18 = _t27; }
{ V _t28 = Get(_t25, "cl");
cl_19 = _t28; }
{ V _t29 = Get(_t25, "lerp");
lerp_20 = _t29; }
{ V _t30 = Get(_t25, "r2");
r2_21 = _t30; }
{ V _t31 = Get(_t25, "track");
track_22 = _t31; }
{ V _t32 = Get(_t25, "SFX");
SFX_23 = _t32; } }
ICON_24 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#cfeaff\"/><rect y=\"34\" width=\"120\" height=\"50\" fill=\"#9fdc6e\"/>", "<path d=\"M38 72L50 30H70L82 72Z\" fill=\"#3b7fe0\"/><path d=\"M38 72H82V77H38Z\" fill=\"#2a5fb0\"/><path d=\"M44 52H76\" stroke=\"#fff\" stroke-width=\"3\" opacity=\"0.8\"/><ellipse cx=\"60\" cy=\"38\" rx=\"6\" ry=\"2.6\" fill=\"#1b2a44\"/>", "<rect x=\"51\" y=\"58\" width=\"12\" height=\"9\" rx=\"3\" fill=\"#e8483c\" transform=\"rotate(-8 57 62)\"/><rect x=\"88\" y=\"16\" width=\"12\" height=\"9\" rx=\"3\" fill=\"#e8483c\" transform=\"rotate(20 94 20)\"/><path d=\"M92 28Q80 30 72 40\" stroke=\"#fff\" stroke-width=\"1.6\" stroke-dasharray=\"2 3\" fill=\"none\"/></svg>")));
InvokeC(YG_16, "add", ref _ic[196], NewObj(11).Put("id", ((V)("corn"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Cornhole"))).Put("item", ((V)("Cornhole Boards"))).Put("color", ((V)("#4f8fff"))).Put("icon", ICON_24).Put("stars", Arr(((V)(8D)), ((V)(13D)), ((V)(18D)))).Put("coinK", ((V)(2D))).Put("hint", ((V)("Pull back and let go to toss \u00b7 mind the wind"))).Put("how", Arr(((V)("Pull back from anywhere and let go to toss your bean bag.")), ((V)("Pull further to throw farther; pull to one side to aim the other way.")), ((V)("8 bags. On the board = 1, in the hole = 3. Watch the wind flag!")))).Put("make", Fn((V _self33, int _argc34, V ctx_40, V _a37, V _a38, V _a39, V[] _rest35) => {
V bg_41 = default;
V fg_42 = default;
V W_43 = default;
V H_44 = default;
V P_45 = default;
double G_46 = 0;
double BW_47 = 0;
double ZF_48 = 0;
double ZB_49 = 0;
double YF_50 = 0;
double YB_51 = 0;
double HZ_52 = 0;
double HR_53 = 0;
double BS_54 = 0;
V yb_55 = default;
V quad_56 = default;
V boardG_57 = default;
V restG_58 = default;
V shG_59 = default;
V flyG_60 = default;
V guideG_61 = default;
V flag_62 = default;
Tup fp_63 = default;
V fp2_64 = default;
V cloth_65 = default;
V windTx_66 = default;
V me_67 = default;
double mz_68 = 0;
double mx_69 = 0;
Tup mp_70 = default;
Tup REL_71 = default;
V bags_72 = default;
double left_73 = 0;
V cur_74 = default;
V drag_75 = default;
V wind_76 = default;
V tNow_77 = default;
V throwT_78 = default;
V settleT_79 = default;
JsStrBuf phase_80 = null;
double inHole_81 = 0;
V mkBag_82 = default;
V newWind_83 = default;
V toss_84 = default;
V tally_85 = default;
V settle_86 = default;
V api_87 = default;
if (_self33.IsNullish) _self33 = GlobalV;
mkBag_82 = Fn((V _self88, int _argc89, V _a91, V _a92, V _a93, V _a94, V[] _rest90) => {
V g_95 = default;
V sh_96 = default;
V b_97 = default;
V st_98 = default;
if (_self88.IsNullish) _self88 = GlobalV;
g_95 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, flyG_60);
sh_96 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(2).Put("fill", ((V)("#3a2a55"))).Put("opacity", ((V)(0.18))).V, shG_59);
b_97 = Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#e8483c"))).Put("stroke", ((V)("#b5322a"))).Put("stroke-width", ((V)(1D))).V, g_95);
st_98 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd2cc"))).Put("stroke-width", ((V)(0.9))).Put("stroke-dasharray", ((V)("1.6 1.6"))).V, g_95);
return NewObj(15).Put("g", g_95).Put("sh", sh_96).Put("b", b_97).Put("st", st_98).Put("x", REL_71.Get(0)).Put("y", REL_71.Get(1)).Put("z", REL_71.Get(2)).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("vz", ((V)(0D))).Put("rot", ((V)(0D))).Put("vr", ((V)(0D))).Put("st8", ((V)("hand"))).Put("sp", ((V)(0D))).Put("dir", Arr(((V)(0D)), ((V)(1D)))).V;
return default;
}, 0, "mkBag", false);
newWind_83 = Fn((V _self99, int _argc100, V _a102, V _a103, V _a104, V _a105, V[] _rest101) => {
if (_self99.IsNullish) _self99 = GlobalV;
wind_76 = ((V)((Round((((ToNum(InvokeC(G("Math"), "random", ref _ic[3])) - 0.5) * 2D) * 6D)) / 10D)));
Set(windTx_66, "textContent", ((V)((SEqN(wind_76, 0D) ? "No wind" : JsStrBuf.Begin().S("Wind ").S((LtN(wind_76, 0D) ? "\u2190 " : "\u2192 ")).V(InvokeC(((V)(System.Math.Abs(ToNum(wind_76)))), "toFixed", ref _ic[4], ((V)(1D)))).End()))));
return default;
}, 0, "newWind", false);
toss_84 = Fn((V _self106, int _argc107, V px_113, V py_114, V _a111, V _a112, V[] _rest108) => {
double len_115 = 0;
V p_116 = default;
double a_117 = 0;
double th_118 = 0;
double v_119 = 0;
double ph_120 = 0;
if (_self106.IsNullish) _self106 = GlobalV;
if ((!(Truthy(cur_74)) || !string.Equals(phase_80.Str, "aim"))) {
return default;
}
len_115 = Hypot(ToNum(px_113), ToNum(py_114));
if ((LtN(py_114, 18D) || (len_115 < 30D))) {
Set(cur_74, "st8", ((V)("hand")));
return default;
}
p_116 = Call(cl_19, V.Undef, ((V)((len_115 / 160D))), ((V)(0.05)), ((V)(1.3)));
a_117 = FdLibm.Atan2((-ToNum(px_113)), ToNum(py_114));
th_118 = ((38D * System.Math.PI) / 180D);
v_119 = (3.6 + (ToNum(p_116) * 4.2));
ph_120 = (FdLibm.Atan2((-ToNum(REL_71.Get(0))), (HZ_52 - ToNum(REL_71.Get(2)))) + (a_117 * 0.42));
Object_assign(cur_74, NewObj(5).Put("st8", ((V)("fly"))).Put("vx", ((V)(((FdLibm.Sin(ph_120) * v_119) * FdLibm.Cos(th_118))))).Put("vz", ((V)(((FdLibm.Cos(ph_120) * v_119) * FdLibm.Cos(th_118))))).Put("vy", ((V)((v_119 * FdLibm.Sin(th_118))))).Put("vr", ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[5])) - 0.5) * 700D)))).V);
InvokeC(bags_72, "push", ref _ic[6], cur_74);
cur_74 = V.Null;
left_73--;
phase_80.Set("fly");
throwT_78 = tNow_77;
InvokeC(SFX_23, "whoosh", ref _ic[7]);
InvokeC(ctx_40, "timer", ref _ic[8], ((V)(JsStrBuf.Begin().S("Bags ").N(left_73).End())));
return default;
}, 2, "toss", false);
tally_85 = Fn((V _self121, int _argc122, V _a124, V _a125, V _a126, V _a127, V[] _rest123) => {
double s_128 = 0;
if (_self121.IsNullish) _self121 = GlobalV;
s_128 = 0D;
inHole_81 = 0D;
InvokeC(bags_72, "forEach", ref _ic[14], Fn((V _arrowThis136, int _argc129, V b_135, V _a132, V _a133, V _a134, V[] _rest130) => {
if (SEqS(GetC(b_135, "st8", ref _ic[9]), "hole")) {
s_128 = (s_128 + 3D);
inHole_81++;
} else {
if (((SEqS(GetC(b_135, "st8", ref _ic[10]), "board") || SEqS(GetC(b_135, "st8", ref _ic[11]), "slide")) && !Call(yb_55, V.Undef, GetC(b_135, "x", ref _ic[12]), GetC(b_135, "z", ref _ic[13])).IsNullish)) {
s_128 = (s_128 + 1D);
}
}
return default;
}, 1, "", true));
return ((V)(s_128));
return default;
}, 0, "tally", false);
settle_86 = Fn((V _self137, int _argc138, V _a140, V _a141, V _a142, V _a143, V[] _rest139) => {
V before_144 = default;
V now_145 = default;
if (_self137.IsNullish) _self137 = GlobalV;
before_144 = GetC(ctx_40, "score", ref _ic[15]);
now_145 = Call(tally_85, V.Undef);
if (!SEq(now_145, before_144)) {
InvokeC(ctx_40, "setScore", ref _ic[16], now_145);
}
return default;
}, 0, "settle", false);
{ V _t146 = ctx_40;
if (_t146.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t146));
{ V _t147 = Get(_t146, "bg");
bg_41 = _t147; }
{ V _t148 = Get(_t146, "fg");
fg_42 = _t148; }
{ V _t149 = Get(_t146, "W");
W_43 = _t149; }
{ V _t150 = Get(_t146, "H");
H_44 = _t150; } }
P_45 = InvokeC(YG_16, "cam", ref _ic[17], ((V)(2.4)), ((V)(1.45)), ((V)(116D)), ((V)(206D)));
G_46 = 9.8;
BW_47 = 0.86;
ZF_48 = 3D;
ZB_49 = 4.6;
YF_50 = 0.08;
YB_51 = 0.34;
HZ_52 = 4.3;
HR_53 = 0.115;
BS_54 = 0.075;
InvokeC(YG_16, "yard", ref _ic[18], bg_41, NewObj(1).Put("hz", ((V)(116D))).V);
yb_55 = Fn((V _arrowThis159, int _argc151, V x_157, V z_158, V _a155, V _a156, V[] _rest152) => {
return ((((System.Math.Abs(ToNum(x_157)) <= (BW_47 / 2D)) && GeN(z_158, ZF_48)) && LeN(z_158, ZB_49)) ? Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)(((ToNum(z_158) - ZF_48) / (ZB_49 - ZF_48))))) : V.Null);
}, 2, "", true);
quad_56 = Fn((V _arrowThis169, int _argc160, V pts_166, V a_167, V p_168, V _a165, V[] _rest161) => {
return Call(S_17, V.Undef, ((V)("path")), Object_assign(NewObj(1).Put("d", ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_166, "map", ref _ic[19], Fn((V _arrowThis177, int _argc170, V q_176, V _a173, V _a174, V _a175, V[] _rest171) => {
Tup s_178 = default;
s_178 = CallT(P_45, V.Undef, GetIdx(q_176, 0D), GetIdx(q_176, 1D), GetIdx(q_176, 2D));
return ((V)(JsStrBuf.Begin().V(Call(r2_21, V.Undef, s_178.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_178.Get(1))).End()));
return default;
}, 1, "", true)), "join", ref _ic[20], ((V)("L")))).S("Z").End()))).V, a_167), (p_168 is var _t179 && Truthy(_t179) ? _t179 : bg_41));
}, 3, "", true);
boardG_57 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_41);
{
Tup g0_180 = default;
double zm_181 = 0;
JsStrBuf d_182 = null;
g0_180 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(((ZF_48 + ZB_49) / 2D))));
Invoke(YG_16, "shadow", boardG_57, g0_180.Get(0), Add(g0_180.Get(1), ((V)(6D))), ((V)((0.62 * ToNum(g0_180.Get(2))))), ((V)(0.2)));
InvokeC(Arr(Arr(((V)((((-BW_47) / 2D) + 0.06)))), Arr(((V)(((BW_47 / 2D) - 0.06))))), "forEach", ref _ic[21], Fn((V _arrowThis192, int _argc183, V _a185, V _a186, V _a187, V _a188, V[] _rest184) => {
V x_191 = default;
{ V _t189 = ListOf(_a185);
{ V _t190 = GetIdx(_t189, 0D);
x_191 = _t190; }
}
return Call(quad_56, V.Undef, Arr(Arr(((V)((ToNum(x_191) - 0.025))), ((V)(0D)), ((V)((ZB_49 - 0.05)))), Arr(Add(x_191, ((V)(0.025))), ((V)(0D)), ((V)((ZB_49 - 0.05)))), Arr(Add(x_191, ((V)(0.025))), ((V)(YB_51)), ((V)((ZB_49 - 0.05)))), Arr(((V)((ToNum(x_191) - 0.025))), ((V)(YB_51)), ((V)((ZB_49 - 0.05))))), NewObj(1).Put("fill", ((V)("#1d4fa0"))).V, boardG_57);
}, 1, "", true));
Call(quad_56, V.Undef, Arr(Arr(((V)(((-BW_47) / 2D))), ((V)((YF_50 - 0.06))), ((V)(ZF_48))), Arr(((V)((BW_47 / 2D))), ((V)((YF_50 - 0.06))), ((V)(ZF_48))), Arr(((V)((BW_47 / 2D))), ((V)(YF_50)), ((V)(ZF_48))), Arr(((V)(((-BW_47) / 2D))), ((V)(YF_50)), ((V)(ZF_48)))), NewObj(1).Put("fill", ((V)("#2a5fb0"))).V, boardG_57);
Call(quad_56, V.Undef, Arr(Arr(((V)(((-BW_47) / 2D))), ((V)(YF_50)), ((V)(ZF_48))), Arr(((V)((BW_47 / 2D))), ((V)(YF_50)), ((V)(ZF_48))), Arr(((V)((BW_47 / 2D))), ((V)(YB_51)), ((V)(ZB_49))), Arr(((V)(((-BW_47) / 2D))), ((V)(YB_51)), ((V)(ZB_49)))), NewObj(1).Put("fill", ((V)("#3b7fe0"))).V, boardG_57);
Call(quad_56, V.Undef, Arr(Arr(((V)((((-BW_47) / 2D) + 0.04))), ((V)((YF_50 + 0.003))), ((V)((ZF_48 + 0.04)))), Arr(((V)(((BW_47 / 2D) - 0.04))), ((V)((YF_50 + 0.003))), ((V)((ZF_48 + 0.04)))), Arr(((V)(((BW_47 / 2D) - 0.04))), ((V)((YB_51 + 0.003))), ((V)((ZB_49 - 0.04)))), Arr(((V)((((-BW_47) / 2D) + 0.04))), ((V)((YB_51 + 0.003))), ((V)((ZB_49 - 0.04))))), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).Put("opacity", ((V)(0.55))).V, boardG_57);
zm_181 = (ZF_48 + 0.55);
Call(quad_56, V.Undef, Arr(Arr(((V)(((-BW_47) / 2D))), Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)(((zm_181 - ZF_48) / 1.6)))), ((V)(zm_181))), Arr(((V)((BW_47 / 2D))), Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)(((zm_181 - ZF_48) / 1.6)))), ((V)(zm_181))), Arr(((V)((BW_47 / 2D))), Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)((((zm_181 + 0.08) - ZF_48) / 1.6)))), ((V)((zm_181 + 0.08)))), Arr(((V)(((-BW_47) / 2D))), Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)((((zm_181 + 0.08) - ZF_48) / 1.6)))), ((V)((zm_181 + 0.08))))), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.8))).V, boardG_57);
d_182 = JsStrBuf.Local("");
{
double i_193 = 0;
i_193 = 0D;
while (true) {
if (!((i_193 <= 24D))) break;
double a_195 = 0;
double x_196 = 0;
double z_197 = 0;
Tup s_198 = default;
a_195 = (((i_193 / 24D) * System.Math.PI) * 2D);
x_196 = (FdLibm.Cos(a_195) * HR_53);
z_197 = (HZ_52 + (FdLibm.Sin(a_195) * HR_53));
s_198 = CallT(P_45, V.Undef, ((V)(x_196)), Add(Call(lerp_20, V.Undef, ((V)(YF_50)), ((V)(YB_51)), ((V)(((z_197 - ZF_48) / 1.6)))), ((V)(0.002))), ((V)(z_197)));
d_182.S((NumTruthy(i_193) ? "L" : "M")).V(Call(r2_21, V.Undef, s_198.Get(0))).S(" ").V(Call(r2_21, V.Undef, s_198.Get(1)));
i_193++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(string.Concat(d_182.Str, "Z")))).Put("fill", ((V)("#14213a"))).Put("stroke", ((V)("#2a5fb0"))).Put("stroke-width", ((V)(1.5))).V, boardG_57);
}
restG_58 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_41);
shG_59 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_41);
flyG_60 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
guideG_61 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_42);
flag_62 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_41);
fp_63 = CallT(P_45, V.Undef, ((V)(((BW_47 / 2D) + 0.45))), ((V)(0D)), ((V)((ZB_49 - 0.1))));
fp2_64 = Call(P_45, V.Undef, ((V)(((BW_47 / 2D) + 0.45))), ((V)(1.25)), ((V)((ZB_49 - 0.1))));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, fp_63.Get(0))).S(" ").V(Call(r2_21, V.Undef, fp_63.Get(1))).S("L").V(Call(r2_21, V.Undef, GetIdx(fp2_64, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(fp2_64, 1D))).End()))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).V, flag_62);
cloth_65 = Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#ffcf3a"))).Put("stroke", ((V)("#e09a14"))).Put("stroke-width", ((V)(1D))).V, flag_62);
windTx_66 = Call(D_18, V.Undef, ((V)("div")), NewObj(2).Put("cls", ((V)("yg-pill"))).Put("style", ((V)("position:absolute;right:3%;top:12.5%;font-size:13px;padding:5px 9px;"))).V, InvokeC(GetC(GetC(ctx_40, "crl", ref _ic[22]), "parentNode", ref _ic[23]), "querySelector", ref _ic[24], ((V)(".yg-hud"))));
me_67 = InvokeC(ctx_40, "creature", ref _ic[26], GetC(ctx_40, "playerKey", ref _ic[25]), NewObj(1).Put("yaw", ((V)(198D))).V);
mz_68 = 0.42;
mx_69 = (-0.42);
mp_70 = CallT(P_45, V.Undef, ((V)(mx_69)), ((V)(0D)), ((V)(mz_68)));
InvokeC(me_67, "set", ref _ic[27], mp_70.Get(0), mp_70.Get(1), ((V)((0.78 * ToNum(mp_70.Get(2))))));
Invoke(YG_16, "shadow", shG_59, mp_70.Get(0), ((V)((ToNum(mp_70.Get(1)) - 2D))), ((V)((0.3 * ToNum(mp_70.Get(2))))), ((V)(0.2)));
REL_71 = new Tup(((V)((mx_69 + 0.2))), ((V)(0.72)), ((V)((mz_68 + 0.18))));
bags_72 = Arr();
left_73 = 8D;
cur_74 = V.Null;
drag_75 = V.Null;
wind_76 = ((V)(0D));
tNow_77 = ((V)(0D));
throwT_78 = ((V)((-9D)));
settleT_79 = ((V)(0D));
phase_80 = new JsStrBuf("aim");
inHole_81 = 0D;
api_87 = NewObj(10).Put("start", Fn((V _self199, int _argc200, V _a202, V _a203, V _a204, V _a205, V[] _rest201) => {
if (_self199.IsNullish) _self199 = GlobalV;
InvokeC(bags_72, "forEach", ref _ic[32], Fn((V _arrowThis213, int _argc206, V b_212, V _a209, V _a210, V _a211, V[] _rest207) => {
InvokeC(GetC(b_212, "g", ref _ic[28]), "remove", ref _ic[29]);
InvokeC(GetC(b_212, "sh", ref _ic[30]), "remove", ref _ic[31]);
return default;
}, 1, "", true));
bags_72 = Arr();
left_73 = 8D;
cur_74 = Call(mkBag_82, V.Undef);
phase_80.Set("aim");
InvokeC(ctx_40, "setScore", ref _ic[33], ((V)(0D)));
InvokeC(ctx_40, "timer", ref _ic[34], ((V)("Bags 8")));
Call(newWind_83, V.Undef);
return default;
}, 0, "start", false)).Put("down", Fn((V _self214, int _argc215, V p_221, V _a218, V _a219, V _a220, V[] _rest216) => {
if (_self214.IsNullish) _self214 = GlobalV;
if (Truthy(((string.Equals(phase_80.Str, "aim") ? V.True : V.False) is var _t222 && !Truthy(_t222) ? _t222 : cur_74))) {
drag_75 = NewObj(4).Put("x0", GetC(p_221, "x", ref _ic[35])).Put("y0", GetC(p_221, "y", ref _ic[36])).Put("x", GetC(p_221, "x", ref _ic[37])).Put("y", GetC(p_221, "y", ref _ic[38])).V;
}
return default;
}, 1, "down", false)).Put("move", Fn((V _self223, int _argc224, V p_230, V _a227, V _a228, V _a229, V[] _rest225) => {
if (_self223.IsNullish) _self223 = GlobalV;
if (Truthy(drag_75)) {
Set(drag_75, "x", GetC(p_230, "x", ref _ic[39]));
Set(drag_75, "y", GetC(p_230, "y", ref _ic[40]));
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self231, int _argc232, V p_238, V _a235, V _a236, V _a237, V[] _rest233) => {
V d_239 = default;
if (_self231.IsNullish) _self231 = GlobalV;
if (!(Truthy(drag_75))) {
return default;
}
d_239 = drag_75;
drag_75 = V.Null;
Call(toss_84, V.Undef, ((V)((ToNum(GetC(p_238, "x", ref _ic[41])) - ToNum(GetC(d_239, "x0", ref _ic[42]))))), ((V)((ToNum(GetC(p_238, "y", ref _ic[43])) - ToNum(GetC(d_239, "y0", ref _ic[44]))))));
return default;
}, 1, "up", false)).Put("key", Fn((V _self240, int _argc241, V k_247, V dn_248, V _a245, V _a246, V[] _rest242) => {
if (_self240.IsNullish) _self240 = GlobalV;
if (Truthy((dn_248 is var _t249 && !Truthy(_t249) ? _t249 : ((SEqS(k_247, " ") || SEqS(k_247, "ArrowUp")) ? V.True : V.False)))) {
Call(toss_84, V.Undef, ((V)(0D)), ((V)(112D)));
return (true ? V.True : V.False);
}
return default;
}, 2, "key", false)).Put("_toss", Fn((V _arrowThis258, int _argc250, V px_256, V py_257, V _a254, V _a255, V[] _rest251) => {
return Call(toss_84, V.Undef, px_256, py_257);
}, 2, "_toss", true)).Put("_state", Fn((V _arrowThis265, int _argc259, V _a261, V _a262, V _a263, V _a264, V[] _rest260) => {
return NewObj(5).Put("phase", ((V)(phase_80.Str))).Put("left", ((V)(left_73))).Put("score", Call(tally_85, V.Undef)).Put("wind", wind_76).Put("bags", InvokeC(bags_72, "map", ref _ic[50], Fn((V _arrowThis273, int _argc266, V b_272, V _a269, V _a270, V _a271, V[] _rest267) => {
return ((V)(JsStrBuf.Begin().V(GetC(b_272, "st8", ref _ic[45])).S("@").V(InvokeC(GetC(b_272, "x", ref _ic[46]), "toFixed", ref _ic[47], ((V)(2D)))).S(",").V(InvokeC(GetC(b_272, "z", ref _ic[48]), "toFixed", ref _ic[49], ((V)(2D)))).End()));
}, 1, "", true))).V;
}, 0, "_state", true)).Put("_wind", Fn((V _arrowThis281, int _argc274, V w_280, V _a277, V _a278, V _a279, V[] _rest275) => {
wind_76 = w_280;
return default;
}, 1, "_wind", true)).Put("celebrate", Fn((V _self282, int _argc283, V st_289, V _a286, V _a287, V _a288, V[] _rest284) => {
if (_self282.IsNullish) _self282 = GlobalV;
InvokeC(me_67, "yaw", ref _ic[51], ((V)(0D)));
InvokeC(me_67, "play", ref _ic[52], ((V)((GeN(st_289, 2D) ? "happy" : "idle"))));
return default;
}, 1, "celebrate", false)).Put("update", Fn((V _self290, int _argc291, V dt_297, V t_298, V _a295, V _a296, V[] _rest292) => {
V pull_299 = default;
double ts_300 = 0;
V E_301 = default;
if (_self290.IsNullish) _self290 = GlobalV;
tNow_77 = t_298;
{
foreach (V _k302 in new JsIter(bags_72)) {
V b_303 = default;
b_303 = _k302;
double n_304 = 0;
n_304 = 4D;
{
double i_305 = 0;
i_305 = 0D;
while (true) {
if (!((i_305 < n_304))) break;
double h_307 = 0;
h_307 = (ToNum(dt_297) / n_304);
if (SEqS(GetC(b_303, "st8", ref _ic[53]), "fly")) {
V y0_308 = default;
OpSet(b_303, "vy", 1, ((V)((G_46 * h_307))));
OpSet(b_303, "vx", 0, ((V)((ToNum(wind_76) * h_307))));
OpSet(b_303, "x", 0, ((V)((ToNum(GetC(b_303, "vx", ref _ic[54])) * h_307))));
OpSet(b_303, "y", 0, ((V)((ToNum(GetC(b_303, "vy", ref _ic[55])) * h_307))));
OpSet(b_303, "z", 0, ((V)((ToNum(GetC(b_303, "vz", ref _ic[56])) * h_307))));
OpSet(b_303, "rot", 0, ((V)((ToNum(GetC(b_303, "vr", ref _ic[57])) * h_307))));
y0_308 = Call(yb_55, V.Undef, GetC(b_303, "x", ref _ic[58]), GetC(b_303, "z", ref _ic[59]));
if ((!y0_308.IsNullish && Le(GetC(b_303, "y", ref _ic[60]), Add(y0_308, ((V)(0.02)))))) {
if ((Hypot(ToNum(GetC(b_303, "x", ref _ic[61])), (ToNum(GetC(b_303, "z", ref _ic[62])) - HZ_52)) < (HR_53 - 0.02))) {
Tup s_309 = default;
Set(b_303, "st8", ((V)("hole")));
Set(b_303, "ht", t_298);
InvokeC(SFX_23, "swish", ref _ic[63]);
Call(G("setTimeout"), V.Undef, GetC(SFX_23, "score", ref _ic[65]), ((V)(60D)));
s_309 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(YB_51)), ((V)(HZ_52)));
InvokeC(ctx_40, "toast", ref _ic[66], ((V)("Airmail! +3")), s_309.Get(0), ((V)((ToNum(s_309.Get(1)) - 40D))), ((V)("#ffe36e")));
InvokeC(ctx_40, "burst", ref _ic[67], s_309.Get(0), s_309.Get(1), ((V)("confetti")), ((V)(14D)));
} else {
double hs_310 = 0;
Set(b_303, "st8", ((V)("slide")));
Set(b_303, "y", Add(y0_308, ((V)(0.02))));
hs_310 = (Hypot(ToNum(GetC(b_303, "vx", ref _ic[68])), ToNum(GetC(b_303, "vz", ref _ic[69]))) * 0.5);
Set(b_303, "sp", ((V)(hs_310)));
Set(b_303, "dir", Arr(((V)((ToNum(GetC(b_303, "vx", ref _ic[70])) / ToNum((((V)(Hypot(ToNum(GetC(b_303, "vx", ref _ic[71])), ToNum(GetC(b_303, "vz", ref _ic[72]))))) is var _t311 && Truthy(_t311) ? _t311 : ((V)(1D))))))), ((V)((ToNum(GetC(b_303, "vz", ref _ic[73])) / ToNum((((V)(Hypot(ToNum(GetC(b_303, "vx", ref _ic[74])), ToNum(GetC(b_303, "vz", ref _ic[75]))))) is var _t312 && Truthy(_t312) ? _t312 : ((V)(1D)))))))));
OpSet(b_303, "vr", 2, ((V)(0.2)));
InvokeC(SFX_23, "thud", ref _ic[76]);
}
} else {
if (LeN(GetC(b_303, "y", ref _ic[77]), 0.03)) {
Set(b_303, "st8", ((V)("grass")));
Set(b_303, "y", ((V)(0.03)));
InvokeC(SFX_23, "thud", ref _ic[78]);
}
}
} else {
if (SEqS(GetC(b_303, "st8", ref _ic[79]), "slide")) {
V y0_313 = default;
Set(b_303, "sp", ((V)(Max(0D, (ToNum(GetC(b_303, "sp", ref _ic[80])) - (3.2 * h_307))))));
OpSet(b_303, "x", 0, ((V)(((ToNum(GetIdx(GetC(b_303, "dir", ref _ic[81]), 0D)) * ToNum(GetC(b_303, "sp", ref _ic[82]))) * h_307))));
OpSet(b_303, "z", 0, ((V)(((ToNum(GetIdx(GetC(b_303, "dir", ref _ic[83]), 1D)) * ToNum(GetC(b_303, "sp", ref _ic[84]))) * h_307))));
OpSet(b_303, "rot", 0, ((V)(((ToNum(GetC(b_303, "vr", ref _ic[85])) * h_307) * 0.2))));
y0_313 = Call(yb_55, V.Undef, GetC(b_303, "x", ref _ic[86]), GetC(b_303, "z", ref _ic[87]));
if (y0_313.IsNullish) {
Set(b_303, "st8", ((V)("fall")));
Set(b_303, "vy", ((V)(0D)));
Set(b_303, "vx", ((V)((ToNum(GetIdx(GetC(b_303, "dir", ref _ic[88]), 0D)) * ToNum(GetC(b_303, "sp", ref _ic[89]))))));
Set(b_303, "vz", ((V)((ToNum(GetIdx(GetC(b_303, "dir", ref _ic[90]), 1D)) * ToNum(GetC(b_303, "sp", ref _ic[91]))))));
} else {
Set(b_303, "y", Add(y0_313, ((V)(0.02))));
if ((Hypot(ToNum(GetC(b_303, "x", ref _ic[92])), (ToNum(GetC(b_303, "z", ref _ic[93])) - HZ_52)) < (HR_53 - 0.035))) {
Tup s_314 = default;
Set(b_303, "st8", ((V)("hole")));
Set(b_303, "ht", t_298);
InvokeC(SFX_23, "swish", ref _ic[94]);
Call(G("setTimeout"), V.Undef, GetC(SFX_23, "score", ref _ic[96]), ((V)(60D)));
s_314 = CallT(P_45, V.Undef, ((V)(0D)), ((V)(YB_51)), ((V)(HZ_52)));
InvokeC(ctx_40, "toast", ref _ic[97], ((V)("In the hole! +3")), s_314.Get(0), ((V)((ToNum(s_314.Get(1)) - 40D))), ((V)("#ffe36e")));
InvokeC(ctx_40, "burst", ref _ic[98], s_314.Get(0), s_314.Get(1), ((V)("confetti")), ((V)(12D)));
}
{
foreach (V _k315 in new JsIter(bags_72)) {
V o_316 = default;
o_316 = _k315;
if (((!SEq(o_316, b_303) && (SEqS(GetC(o_316, "st8", ref _ic[99]), "board") || SEqS(GetC(o_316, "st8", ref _ic[100]), "slide"))) && (Hypot((ToNum(GetC(o_316, "x", ref _ic[101])) - ToNum(GetC(b_303, "x", ref _ic[102]))), (ToNum(GetC(o_316, "z", ref _ic[103])) - ToNum(GetC(b_303, "z", ref _ic[104])))) < (BS_54 * 2D)))) {
double nx_317 = 0;
double nz_318 = 0;
V nl_319 = default;
nx_317 = (ToNum(GetC(o_316, "x", ref _ic[105])) - ToNum(GetC(b_303, "x", ref _ic[106])));
nz_318 = (ToNum(GetC(o_316, "z", ref _ic[107])) - ToNum(GetC(b_303, "z", ref _ic[108])));
nl_319 = (((V)(Hypot(nx_317, nz_318))) is var _t320 && Truthy(_t320) ? _t320 : ((V)(1D)));
Set(o_316, "st8", ((V)("slide")));
Set(o_316, "dir", Arr(((V)((nx_317 / ToNum(nl_319)))), ((V)((nz_318 / ToNum(nl_319))))));
Set(o_316, "sp", ((V)(Max(ToNum((GetC(o_316, "sp", ref _ic[109]) is var _t321 && Truthy(_t321) ? _t321 : ((V)(0D)))), (ToNum(GetC(b_303, "sp", ref _ic[110])) * 0.75)))));
OpSet(b_303, "sp", 2, ((V)(0.3)));
Set(o_316, "x", Add(GetC(b_303, "x", ref _ic[111]), ((V)(((ToNum(GetIdx(GetC(o_316, "dir", ref _ic[112]), 0D)) * BS_54) * 2.02)))));
Set(o_316, "z", Add(GetC(b_303, "z", ref _ic[113]), ((V)(((ToNum(GetIdx(GetC(o_316, "dir", ref _ic[114]), 1D)) * BS_54) * 2.02)))));
InvokeC(SFX_23, "tap", ref _ic[115]);
}
}
}
if (LeN(GetC(b_303, "sp", ref _ic[116]), 0D)) {
Set(b_303, "st8", ((V)("board")));
}
}
} else {
if (SEqS(GetC(b_303, "st8", ref _ic[117]), "fall")) {
OpSet(b_303, "vy", 1, ((V)((G_46 * h_307))));
OpSet(b_303, "x", 0, ((V)((ToNum(GetC(b_303, "vx", ref _ic[118])) * h_307))));
OpSet(b_303, "z", 0, ((V)((ToNum(GetC(b_303, "vz", ref _ic[119])) * h_307))));
OpSet(b_303, "y", 0, ((V)((ToNum(GetC(b_303, "vy", ref _ic[120])) * h_307))));
if (LeN(GetC(b_303, "y", ref _ic[121]), 0.03)) {
Set(b_303, "y", ((V)(0.03)));
Set(b_303, "st8", ((V)("grass")));
}
}
}
}
i_305++;
}
}
}
}
if (((string.Equals(phase_80.Str, "fly") && !(Truthy(InvokeC(bags_72, "some", ref _ic[125], Fn((V _arrowThis329, int _argc322, V b_328, V _a325, V _a326, V _a327, V[] _rest323) => {
return (((SEqS(GetC(b_328, "st8", ref _ic[122]), "fly") || SEqS(GetC(b_328, "st8", ref _ic[123]), "slide")) || SEqS(GetC(b_328, "st8", ref _ic[124]), "fall")) ? V.True : V.False);
}, 1, "", true))))) && ((ToNum(t_298) - ToNum(throwT_78)) > 500D))) {
V last_330 = default;
Call(settle_86, V.Undef);
phase_80.Set("wait");
settleT_79 = t_298;
last_330 = GetIdx(bags_72, (ToNum(GetC(bags_72, "length", ref _ic[126])) - 1D));
if (SEqS(GetC(last_330, "st8", ref _ic[127]), "board")) {
InvokeC(ctx_40, "toast", ref _ic[128], ((V)("On the board +1")), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.36))), ((V)("#ffffff")));
} else {
if (SEqS(GetC(last_330, "st8", ref _ic[129]), "grass")) {
InvokeC(ctx_40, "toast", ref _ic[131], ((V)((LtN(GetC(last_330, "z", ref _ic[130]), ZF_48) ? "Short" : "Missed"))), ((V)((ToNum(W_43) / 2D))), ((V)((ToNum(H_44) * 0.36))), ((V)("#ffffff")));
}
}
}
if ((string.Equals(phase_80.Str, "wait") && ((ToNum(t_298) - ToNum(settleT_79)) > 650D))) {
if ((left_73 > 0D)) {
cur_74 = Call(mkBag_82, V.Undef);
phase_80.Set("aim");
Call(newWind_83, V.Undef);
} else {
phase_80.Set("done");
Call(settle_86, V.Undef);
InvokeC(ctx_40, "finish", ref _ic[135], NewObj(1).Put("sub", ((V)(JsStrBuf.Begin().N(inHole_81).S(" in the hole \u00b7 ").V(GetC(InvokeC(bags_72, "filter", ref _ic[133], Fn((V _arrowThis338, int _argc331, V b_337, V _a334, V _a335, V _a336, V[] _rest332) => {
return (SEqS(GetC(b_337, "st8", ref _ic[132]), "board") ? V.True : V.False);
}, 1, "", true)), "length", ref _ic[134])).S(" on the board").End()))).V);
}
}
pull_299 = (Truthy(drag_75) ? Call(cl_19, V.Undef, ((V)((Hypot((ToNum(GetC(drag_75, "x", ref _ic[136])) - ToNum(GetC(drag_75, "x0", ref _ic[137]))), (ToNum(GetC(drag_75, "y", ref _ic[138])) - ToNum(GetC(drag_75, "y0", ref _ic[139])))) / 200D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
ts_300 = (ToNum(t_298) - ToNum(throwT_78));
E_301 = ((ts_300 < 600D) ? Call(track_22, V.Undef, Arr(Arr(((V)(0D)), NewObj(3).Put("armR", ((V)((-40D)))).Put("lean", ((V)((-4D)))).Put("sq", ((V)(0.04))).V), Arr(((V)(120D)), NewObj(4).Put("armR", ((V)(165D))).Put("lean", ((V)(6D))).Put("sq", ((V)((-0.06)))).Put("lift", ((V)(2D))).V), Arr(((V)(600D)), NewObj(4).Put("armR", ((V)(20D))).Put("lean", ((V)(0D))).Put("sq", ((V)(0D))).Put("lift", ((V)(0D))).V)), ((V)(ts_300))) : NewObj(4).Put("armR", Call(lerp_20, V.Undef, ((V)(30D)), ((V)((-60D))), pull_299)).Put("lean", ((V)(((-6D) * ToNum(pull_299))))).Put("sq", ((V)((0.06 * ToNum(pull_299))))).Put("armL", ((V)((20D + (30D * ToNum(pull_299)))))).V);
InvokeC(me_67, "pose", ref _ic[140], E_301);
InvokeC(me_67, "yaw", ref _ic[141], ((V)((198D + (FdLibm.Sin((ToNum(t_298) / 1100D)) * 4D)))));
{
V k_339 = default;
V @base_340 = default;
double w_341 = 0;
double sg_342 = 0;
double wv_343 = 0;
k_339 = wind_76;
@base_340 = fp2_64;
w_341 = (22D * (SEqN(k_339, 0D) ? 0.25 : Min(1D, ((System.Math.Abs(ToNum(k_339)) / 0.6) + 0.3))));
sg_342 = (SEqN(k_339, 0D) ? 1D : Sign(ToNum(k_339)));
wv_343 = (FdLibm.Sin((ToNum(t_298) / 120D)) * 3D);
InvokeC(cloth_65, "setAttribute", ref _ic[142], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, GetIdx(@base_340, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(@base_340, 1D))).S("Q").V(Call(r2_21, V.Undef, Add(GetIdx(@base_340, 0D), ((V)(((sg_342 * w_341) * 0.5)))))).S(" ").V(Call(r2_21, V.Undef, Add(Add(GetIdx(@base_340, 1D), ((V)(wv_343))), ((V)((SEqN(k_339, 0D) ? 8D : 0D)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(@base_340, 0D), ((V)((sg_342 * w_341)))))).S(" ").V(Call(r2_21, V.Undef, Add(Add(Add(GetIdx(@base_340, 1D), ((V)(5D))), ((V)((wv_343 * 0.5)))), ((V)((SEqN(k_339, 0D) ? 10D : 0D)))))).S("L").V(Call(r2_21, V.Undef, GetIdx(@base_340, 0D))).S(" ").V(Call(r2_21, V.Undef, Add(GetIdx(@base_340, 1D), ((V)(13D))))).S("Z").End())));
}
if (Truthy(cur_74)) {
V k_344 = default;
k_344 = (Truthy(drag_75) ? Call(cl_19, V.Undef, ((V)((Hypot((ToNum(GetC(drag_75, "x", ref _ic[143])) - ToNum(GetC(drag_75, "x0", ref _ic[144]))), (ToNum(GetC(drag_75, "y", ref _ic[145])) - ToNum(GetC(drag_75, "y0", ref _ic[146])))) / 200D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
Set(cur_74, "x", ((V)((ToNum(REL_71.Get(0)) - (0.08 * ToNum(k_344))))));
Set(cur_74, "y", ((V)(((ToNum(REL_71.Get(1)) - (0.12 * ToNum(k_344))) + (FdLibm.Sin((ToNum(t_298) / 380D)) * 0.01)))));
Set(cur_74, "z", ((V)((ToNum(REL_71.Get(2)) - (0.1 * ToNum(k_344))))));
}
{
foreach (V _k345 in new JsIter(new ArrBuilder().Add(cur_74).Spread(bags_72).V)) {
V b_346 = default;
b_346 = _k345;
V onB_347 = default;
Tup s_348 = default;
double sc_349 = 0;
double o_350 = 0;
double sq_351 = 0;
V rr_352 = default;
double c_353 = 0;
double sn_354 = 0;
V pts_355 = default;
V m_356 = default;
JsStrBuf d_357 = null;
V g0y_358 = default;
V gy_359 = default;
Tup gs_360 = default;
V hk_361 = default;
if (!(Truthy(b_346))) {
continue;
}
onB_347 = ((((SEqS(GetC(b_346, "st8", ref _ic[147]), "board") || SEqS(GetC(b_346, "st8", ref _ic[148]), "slide")) || SEqS(GetC(b_346, "st8", ref _ic[149]), "grass")) || SEqS(GetC(b_346, "st8", ref _ic[150]), "hole")) ? V.True : V.False);
if (Truthy((onB_347 is var _t362 && !Truthy(_t362) ? _t362 : (!SEq(GetC(GetC(b_346, "g", ref _ic[151]), "parentNode", ref _ic[152]), restG_58) ? V.True : V.False)))) {
InvokeC(restG_58, "appendChild", ref _ic[154], GetC(b_346, "g", ref _ic[153]));
}
s_348 = CallT(P_45, V.Undef, GetC(b_346, "x", ref _ic[155]), GetC(b_346, "y", ref _ic[156]), GetC(b_346, "z", ref _ic[157]));
sc_349 = (ToNum(s_348.Get(2)) * BS_54);
o_350 = 1D;
sq_351 = (Truthy(onB_347) ? 0.42 : 0.9);
if (SEqS(GetC(b_346, "st8", ref _ic[158]), "hole")) {
V u_363 = default;
u_363 = Call(cl_19, V.Undef, ((V)(((ToNum(t_298) - ToNum(GetC(b_346, "ht", ref _ic[159]))) / 260D))), ((V)(0D)), ((V)(1D)));
o_350 = (1D - ToNum(u_363));
sq_351 = (0.42 * (1D - (ToNum(u_363) * 0.5)));
}
rr_352 = (GetC(b_346, "rot", ref _ic[160]) is var _t364 && Truthy(_t364) ? _t364 : ((V)(0D)));
c_353 = FdLibm.Cos(((ToNum(rr_352) * System.Math.PI) / 180D));
sn_354 = FdLibm.Sin(((ToNum(rr_352) * System.Math.PI) / 180D));
pts_355 = InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)(1D)), ((V)(1D))), Arr(((V)((-1D))), ((V)(1D)))), "map", ref _ic[161], FnTup((V _arrowThis376, int _argc365, V _a367, V _a368, V _a369, V _a370, V[] _rest366) => {
double X_377 = 0;
double Y_378 = 0;
V u_373 = default;
V v_375 = default;
{ V _t371 = ListOf(_a367);
{ V _t372 = GetIdx(_t371, 0D);
u_373 = _t372; }
{ V _t374 = GetIdx(_t371, 1D);
v_375 = _t374; }
}
X_377 = ((ToNum(u_373) * c_353) - (ToNum(v_375) * sn_354));
Y_378 = (((ToNum(u_373) * sn_354) + (ToNum(v_375) * c_353)) * sq_351);
return new Tup(Add(s_348.Get(0), ((V)((X_377 * sc_349)))), Add(s_348.Get(1), ((V)((Y_378 * sc_349)))));
return default;
}, 1, "", true));
m_356 = FnTup((V _arrowThis387, int _argc379, V a_385, V bb_386, V _a383, V _a384, V[] _rest380) => {
return new Tup(((V)((ToNum(Add(GetIdx(a_385, 0D), GetIdx(bb_386, 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(a_385, 1D), GetIdx(bb_386, 1D))) / 2D))));
}, 2, "", true);
d_357 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, CallT(m_356, V.Undef, GetIdx(pts_355, 3D), GetIdx(pts_355, 0D)).Get(0))).S(" ").V(Call(r2_21, V.Undef, CallT(m_356, V.Undef, GetIdx(pts_355, 3D), GetIdx(pts_355, 0D)).Get(1))).End());
{
double i_388 = 0;
i_388 = 0D;
while (true) {
if (!((i_388 < 4D))) break;
V a_390 = default;
V nb_391 = default;
Tup mm_392 = default;
a_390 = GetIdx(pts_355, i_388);
nb_391 = GetIdx(pts_355, ((i_388 + 1D) % 4D));
mm_392 = CallT(m_356, V.Undef, a_390, nb_391);
d_357.S("Q").V(Call(r2_21, V.Undef, GetIdx(a_390, 0D))).S(" ").V(Call(r2_21, V.Undef, GetIdx(a_390, 1D))).S(" ").V(Call(r2_21, V.Undef, mm_392.Get(0))).S(" ").V(Call(r2_21, V.Undef, mm_392.Get(1)));
i_388++;
}
}
InvokeC(GetC(b_346, "b", ref _ic[162]), "setAttribute", ref _ic[163], ((V)("d")), ((V)(string.Concat(d_357.Str, "Z"))));
InvokeC(GetC(b_346, "st", ref _ic[165]), "setAttribute", ref _ic[166], ((V)("d")), InvokeC(((V)(d_357.Str)), "replace", ref _ic[164], NewRegExp(RX0, "[-\\d.]+", "g"), Fn((V _arrowThis400, int _argc393, V v_399, V _a396, V _a397, V _a398, V[] _rest394) => {
return v_399;
}, 1, "", true)));
InvokeC(GetC(b_346, "st", ref _ic[167]), "setAttribute", ref _ic[168], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)((ToNum(s_348.Get(0)) * 0.18))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(s_348.Get(1)) * 0.18))))).S(") scale(0.82)").End())));
InvokeC(GetC(b_346, "g", ref _ic[169]), "setAttribute", ref _ic[170], ((V)("opacity")), Call(r2_21, V.Undef, ((V)(o_350))));
g0y_358 = Call(yb_55, V.Undef, GetC(b_346, "x", ref _ic[171]), GetC(b_346, "z", ref _ic[172]));
gy_359 = (((!g0y_358.IsNullish && !SEqS(GetC(b_346, "st8", ref _ic[173]), "grass")) && !SEqS(GetC(b_346, "st8", ref _ic[174]), "fall")) ? g0y_358 : ((V)(0D)));
gs_360 = CallT(P_45, V.Undef, GetC(b_346, "x", ref _ic[175]), gy_359, GetC(b_346, "z", ref _ic[176]));
hk_361 = Call(cl_19, V.Undef, ((V)((1D - ((ToNum(GetC(b_346, "y", ref _ic[177])) - ToNum(gy_359)) / 1.5)))), ((V)(0.3)), ((V)(1D)));
InvokeC(GetC(b_346, "sh", ref _ic[178]), "setAttribute", ref _ic[179], ((V)("cx")), Call(r2_21, V.Undef, gs_360.Get(0)));
InvokeC(GetC(b_346, "sh", ref _ic[180]), "setAttribute", ref _ic[181], ((V)("cy")), Call(r2_21, V.Undef, gs_360.Get(1)));
InvokeC(GetC(b_346, "sh", ref _ic[182]), "setAttribute", ref _ic[183], ((V)("rx")), Call(r2_21, V.Undef, ((V)(((sc_349 * 1.1) * ToNum(hk_361))))));
InvokeC(GetC(b_346, "sh", ref _ic[184]), "setAttribute", ref _ic[185], ((V)("ry")), Call(r2_21, V.Undef, ((V)(((sc_349 * 0.35) * ToNum(hk_361))))));
InvokeC(GetC(b_346, "sh", ref _ic[187]), "setAttribute", ref _ic[188], ((V)("opacity")), (SEqS(GetC(b_346, "st8", ref _ic[186]), "hole") ? ((V)(0D)) : Call(r2_21, V.Undef, ((V)((0.22 * ToNum(hk_361)))))));
}
}
Set(guideG_61, "innerHTML", ((V)("")));
if (Truthy((drag_75 is var _t401 && !Truthy(_t401) ? _t401 : cur_74))) {
double px_402 = 0;
double py_403 = 0;
double len_404 = 0;
px_402 = (ToNum(GetC(drag_75, "x", ref _ic[189])) - ToNum(GetC(drag_75, "x0", ref _ic[190])));
py_403 = (ToNum(GetC(drag_75, "y", ref _ic[191])) - ToNum(GetC(drag_75, "y0", ref _ic[192])));
len_404 = Hypot(px_402, py_403);
if ((py_403 > 18D)) {
V p_405 = default;
double a_406 = 0;
double th_407 = 0;
double v_408 = 0;
double ph_409 = 0;
V x_410 = default;
V y_411 = default;
V z_412 = default;
double vx_413 = 0;
double vz_414 = 0;
double vy_415 = 0;
p_405 = Call(cl_19, V.Undef, ((V)((len_404 / 160D))), ((V)(0.05)), ((V)(1.3)));
a_406 = FdLibm.Atan2((-px_402), py_403);
th_407 = ((38D * System.Math.PI) / 180D);
v_408 = (3.6 + (ToNum(p_405) * 4.2));
ph_409 = (FdLibm.Atan2((-ToNum(REL_71.Get(0))), (HZ_52 - ToNum(REL_71.Get(2)))) + (a_406 * 0.42));
x_410 = GetC(cur_74, "x", ref _ic[193]);
y_411 = GetC(cur_74, "y", ref _ic[194]);
z_412 = GetC(cur_74, "z", ref _ic[195]);
vx_413 = ((FdLibm.Sin(ph_409) * v_408) * FdLibm.Cos(th_407));
vz_414 = ((FdLibm.Cos(ph_409) * v_408) * FdLibm.Cos(th_407));
vy_415 = (v_408 * FdLibm.Sin(th_407));
{
double i_416 = 0;
i_416 = 0D;
while (true) {
if (!((i_416 < 9D))) break;
double h_418 = 0;
Tup s_419 = default;
h_418 = 0.045;
vy_415 = (vy_415 - (G_46 * h_418));
x_410 = Add(x_410, ((V)((vx_413 * h_418))));
y_411 = Add(y_411, ((V)((vy_415 * h_418))));
z_412 = Add(z_412, ((V)((vz_414 * h_418))));
s_419 = CallT(P_45, V.Undef, x_410, y_411, z_412);
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", Call(r2_21, V.Undef, s_419.Get(0))).Put("cy", Call(r2_21, V.Undef, s_419.Get(1))).Put("r", Call(r2_21, V.Undef, ((V)(Max(1.5, (3.4 - (i_416 * 0.2))))))).Put("fill", ((V)("#ffffff"))).Put("opacity", Call(r2_21, V.Undef, ((V)((0.9 - (i_416 * 0.08)))))).V, guideG_61);
i_416++;
}
}
}
}
return default;
}, 2, "update", false)).V;
Call(newWind_83, V.Undef);
cur_74 = Call(mkBag_82, V.Undef);
return api_87;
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
