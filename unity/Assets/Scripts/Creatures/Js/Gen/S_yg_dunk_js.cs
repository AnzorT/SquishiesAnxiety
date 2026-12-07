// yg-dunk.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_dunk_js
    {

        // multOf (yg-dunk.js:101), called directly
        static double H497(double n_498) { return ((n_498 < 3D) ? 1D : 2D); }
        static readonly IC[] _ic = new IC[459];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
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
YG_16 = GetC(G("window"), "YardGames", ref _ic[0]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[1]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t44 = YG_16;
if (_t44.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t44));
{ V _t45 = Get(_t44, "S");
S_17 = _t45; }
{ V _t46 = Get(_t44, "cl");
cl_18 = _t46; }
{ V _t47 = Get(_t44, "lerp");
lerp_19 = _t47; }
{ V _t48 = Get(_t44, "SM");
SM_20 = _t48; }
{ V _t49 = Get(_t44, "r2");
r2_21 = _t49; }
{ V _t50 = Get(_t44, "SFX");
SFX_22 = _t50; } }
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
rand_38 = Fn((V _arrowThis59, int _argc51, V a_57, V b_58, V _a55, V _a56, V[] _rest52) => {
return Add(a_57, ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[2])) * (ToNum(b_58) - ToNum(a_57))))));
}, 2, "", true);
LS_39 = ((V)("yardgames.dunk"));
K_40 = GetC(YG_16, "POSTER_KIT", ref _ic[3]);
if (Truthy(K_40)) {
Set(Set(YG_16, "POSTER", (GetC(YG_16, "POSTER", ref _ic[9]) is var _t133 && Truthy(_t133) ? _t133 : NewObj(0).V)), "dunk", Fn((V _arrowThis68, int _argc60, V u_66, V c_67, V _a64, V _a65, V[] _rest61) => {
V f_69 = default;
V lg_70 = default;
V rg_71 = default;
V rays_72 = default;
V spark_73 = default;
V cloud_74 = default;
V logo_75 = default;
V stk_76 = default;
V wrapL_77 = default;
V backdrop_78 = default;
V L_79 = default;
V defs_80 = default;
JsStrBuf b_81 = null;
JsStrBuf net_82 = null;
{ V _t83 = K_40;
if (_t83.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t83));
{ V _t84 = Get(_t83, "f");
f_69 = _t84; }
{ V _t85 = Get(_t83, "lg");
lg_70 = _t85; }
{ V _t86 = Get(_t83, "rg");
rg_71 = _t86; }
{ V _t87 = Get(_t83, "rays");
rays_72 = _t87; }
{ V _t88 = Get(_t83, "spark");
spark_73 = _t88; }
{ V _t89 = Get(_t83, "cloud");
cloud_74 = _t89; }
{ V _t90 = Get(_t83, "logo");
logo_75 = _t90; }
{ V _t91 = Get(_t83, "stk");
stk_76 = _t91; }
{ V _t92 = Get(_t83, "wrapL");
wrapL_77 = _t92; }
{ V _t93 = Get(_t83, "backdrop");
backdrop_78 = _t93; } }
L_79 = Call(logo_75, V.Undef, u_66, Arr(((V)("BOUNCE DUNK"))), ((V)(214D)), ((V)(66D)), NewObj(7).Put("size", ((V)(50D))).Put("top", ((V)("#ffe36e"))).Put("bot", ((V)("#ff7a2a"))).Put("hi", ((V)("#fff8d8"))).Put("ink", ((V)("#5a1e3c"))).Put("shade", ((V)("#34102a"))).Put("rot", ((V)((-4D)))).V);
defs_80 = Add(Add(Add(Add(Add(GetC(L_79, "defs", ref _ic[4]), Call(lg_70, V.Undef, ((V)(JsStrBuf.Begin().V(u_66).S("sk").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#4fb8ff"))), Arr(((V)(0.55)), ((V)("#a9e0ff"))), Arr(((V)(1D)), ((V)("#fff1d2")))))), Call(lg_70, V.Undef, ((V)(JsStrBuf.Begin().V(u_66).S("gr").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#9fdc6e"))), Arr(((V)(1D)), ((V)("#5fb04a")))))), Call(lg_70, V.Undef, ((V)(JsStrBuf.Begin().V(u_66).S("ct").End())), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(0D)), ((V)("#efe8dc"))), Arr(((V)(1D)), ((V)("#d6ccbb")))))), Call(rg_71, V.Undef, ((V)(JsStrBuf.Begin().V(u_66).S("bl").End())), ((V)("35%")), ((V)("30%")), ((V)("75%")), Arr(Arr(((V)(0D)), ((V)("#ffbb80"))), Arr(((V)(0.55)), ((V)("#f27a2c"))), Arr(((V)(1D)), ((V)("#a8400f")))))), Call(rg_71, V.Undef, ((V)(JsStrBuf.Begin().V(u_66).S("sun").End())), ((V)("50%")), ((V)("50%")), ((V)("50%")), Arr(Arr(((V)(0D)), ((V)("#fffbe0")), ((V)(0.95))), Arr(((V)(0.5)), ((V)("#fff0a0")), ((V)(0.4))), Arr(((V)(1D)), ((V)("#fff0a0")), ((V)(0D))))));
b_81 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"780\" height=\"360\" fill=\"url(#").V(u_66).S("sk)\"/>").V(Call(rays_72, V.Undef, ((V)(300D)), ((V)(96D)), ((V)(22D)), ((V)("#ffffff")), ((V)(0.12)))).S("<circle cx=\"300\" cy=\"96\" r=\"130\" fill=\"url(#").V(u_66).S("sun)\"/>").End());
b_81.V(Add(Add(Add(Call(cloud_74, V.Undef, ((V)(80D)), ((V)(128D)), ((V)(0.7)), ((V)(0.85))), Call(cloud_74, V.Undef, ((V)(420D)), ((V)(60D)), ((V)(0.6)), ((V)(0.8)))), Call(cloud_74, V.Undef, ((V)(640D)), ((V)(120D)), ((V)(0.8)), ((V)(0.85)))), Call(backdrop_78, V.Undef, ((V)(262D)), Arr(((V)("#57a854")), ((V)("#7cc46a"))), ((V)(1D)))));
b_81.S("<rect y=\"262\" width=\"780\" height=\"98\" fill=\"url(#").V(u_66).S("gr)\"/><rect y=\"314\" width=\"780\" height=\"46\" fill=\"url(#").V(u_66).S("ct)\"/><rect y=\"314\" width=\"780\" height=\"3\" fill=\"#cbbfab\"/><path d=\"M150 317L136 360M420 317L406 360M690 317L676 360\" stroke=\"#c9bda9\" stroke-width=\"2\"/>");
b_81.S("<ellipse cx=\"350\" cy=\"340\" rx=\"60\" ry=\"6\" fill=\"#5a3a20\" opacity=\"0.18\"/><path d=\"M372 214L322 322\" stroke=\"#4a4452\" stroke-width=\"7\" stroke-linecap=\"round\"/><rect x=\"364\" y=\"108\" width=\"12\" height=\"224\" fill=\"#3a3340\"/><rect x=\"366\" y=\"108\" width=\"3\" height=\"224\" fill=\"#ffffff\" opacity=\"0.2\"/>").S("<rect x=\"300\" y=\"318\" width=\"96\" height=\"22\" rx=\"8\" fill=\"#2c3e5c\"/><rect x=\"305\" y=\"321\" width=\"86\" height=\"7\" rx=\"3\" fill=\"#3f5a82\"/><circle cx=\"314\" cy=\"338\" r=\"6\" fill=\"#1d2a40\"/><circle cx=\"382\" cy=\"338\" r=\"6\" fill=\"#1d2a40\"/>").S("<text x=\"348\" y=\"336\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"14\" text-anchor=\"middle\" fill=\"#ffffff\">1</text>").S("<path d=\"M334 120L370 114M334 150L370 144\" stroke=\"#3a3340\" stroke-width=\"5\" stroke-linecap=\"round\"/><rect x=\"314\" y=\"96\" width=\"14\" height=\"104\" rx=\"6\" fill=\"#f7fbff\" stroke=\"#e8473a\" stroke-width=\"3\"/><rect x=\"314\" y=\"150\" width=\"5\" height=\"30\" fill=\"#e8473a\"/>").S("<rect x=\"300\" y=\"162\" width=\"16\" height=\"7\" fill=\"#3a3340\"/>");
b_81.S("<path d=\"M206 166A50 12 0 0 1 306 166\" fill=\"none\" stroke=\"#c85a1c\" stroke-width=\"7\" stroke-linecap=\"round\"/>");
b_81.S("<path d=\"M128 214Q140 60 172 206Q196 30 226 150Q246 56 256 120\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"5\" stroke-dasharray=\"1 12\" stroke-linecap=\"round\" opacity=\"0.95\"/>");
InvokeC(Arr(Arr(((V)(172D)), ((V)(206D))), Arr(((V)(226D)), ((V)(150D)))), "forEach", ref _ic[5], Fn((V _arrowThis105, int _argc94, V _a96, V _a97, V _a98, V _a99, V[] _rest95) => {
V x_102 = default;
V y_104 = default;
{ V _t100 = ListOf(_a96);
{ V _t101 = GetIdx(_t100, 0D);
x_102 = _t101; }
{ V _t103 = GetIdx(_t100, 1D);
y_104 = _t103; }
}
b_81.S("<path d=\"M").N((ToNum(x_102) - 12D)).S(" ").V(Add(y_104, ((V)(6D)))).S("L").N((ToNum(x_102) - 20D)).S(" ").V(Add(y_104, ((V)(12D)))).S("M").V(x_102).S(" ").V(Add(y_104, ((V)(9D)))).S("V").V(Add(y_104, ((V)(19D)))).S("M").V(Add(x_102, ((V)(12D)))).S(" ").V(Add(y_104, ((V)(6D)))).S("L").V(Add(x_102, ((V)(20D)))).S(" ").V(Add(y_104, ((V)(12D)))).S("\" stroke=\"#ffffff\" stroke-width=\"3.5\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
return default;
}, 1, "", true));
b_81.S("<path d=\"M248 92V112M262 86V110M276 92V112\" stroke=\"#ffffff\" stroke-width=\"4\" stroke-linecap=\"round\" opacity=\"0.75\"/><g transform=\"translate(260 140) rotate(18)\"><circle r=\"21\" fill=\"url(#").V(u_66).S("bl)\"/><path d=\"M-21 0H21M0 -21V21M-15 -15Q0 0 -15 15M15 -15Q0 0 15 15\" stroke=\"#6e2c0c\" stroke-width=\"2.2\" fill=\"none\" opacity=\"0.9\"/><ellipse cx=\"-7\" cy=\"-9\" rx=\"7\" ry=\"4.5\" fill=\"#ffffff\" opacity=\"0.35\" transform=\"rotate(-30 -7 -9)\"/></g>");
net_82 = JsStrBuf.Local("");
{
double i_106 = 0;
i_106 = 0D;
while (true) {
if (!((i_106 <= 8D))) break;
double a_108 = 0;
double x0_109 = 0;
double y0_110 = 0;
double x1_111 = 0;
double y1_112 = 0;
a_108 = ((System.Math.PI * i_106) / 8D);
x0_109 = (256D - (FdLibm.Cos(a_108) * 50D));
y0_110 = (166D + (FdLibm.Sin(a_108) * 12D));
x1_111 = (256D - (FdLibm.Cos(a_108) * 28D));
y1_112 = (220D + (FdLibm.Sin(a_108) * 6D));
net_82.S("M").V(Call(f_69, V.Undef, ((V)(x0_109)))).S(" ").V(Call(f_69, V.Undef, ((V)(y0_110)))).S("L").V(Call(f_69, V.Undef, ((V)(x1_111)))).S(" ").V(Call(f_69, V.Undef, ((V)(y1_112))));
i_106++;
}
}
{
double k_113 = 0;
k_113 = 1D;
while (true) {
if (!((k_113 <= 2D))) break;
double rr_115 = 0;
double yy_116 = 0;
rr_115 = (50D - (k_113 * 8D));
yy_116 = (166D + (k_113 * 18D));
net_82.S("M").V(Call(f_69, V.Undef, ((V)((256D - rr_115))))).S(" ").N(yy_116).S("Q256 ").V(Call(f_69, V.Undef, ((V)((yy_116 + 12D))))).S(" ").V(Call(f_69, V.Undef, ((V)((256D + rr_115))))).S(" ").N(yy_116);
k_113++;
}
}
b_81.S("<path d=\"").S(net_82.Str).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.95\"/><path d=\"M206 166A50 12 0 0 0 306 166\" fill=\"none\" stroke=\"#f27a2c\" stroke-width=\"8\" stroke-linecap=\"round\"/>");
InvokeC(Arr(Arr(((V)(196D)), ((V)(236D)), ((V)(13D)), ((V)((-14D)))), Arr(((V)(236D)), ((V)(262D)), ((V)(11D)), ((V)(10D))), Arr(((V)(300D)), ((V)(236D)), ((V)(12D)), ((V)(20D))), Arr(((V)(178D)), ((V)(206D)), ((V)(9D)), ((V)((-8D))))), "forEach", ref _ic[6], Fn((V _arrowThis132, int _argc117, V _a119, V _a120, V _a121, V _a122, V[] _rest118) => {
V x_125 = default;
V y_127 = default;
V r_129 = default;
V rot_131 = default;
{ V _t123 = ListOf(_a119);
{ V _t124 = GetIdx(_t123, 0D);
x_125 = _t124; }
{ V _t126 = GetIdx(_t123, 1D);
y_127 = _t126; }
{ V _t128 = GetIdx(_t123, 2D);
r_129 = _t128; }
{ V _t130 = GetIdx(_t123, 3D);
rot_131 = _t130; }
}
b_81.S("<g transform=\"translate(").V(x_125).S(" ").V(y_127).S(") rotate(").V(rot_131).S(")\"><circle r=\"").V(r_129).S("\" fill=\"#ffd84a\" stroke=\"#e09a14\" stroke-width=\"2.6\"/><circle r=\"").V(Call(f_69, V.Undef, ((V)((ToNum(r_129) * 0.6))))).S("\" fill=\"none\" stroke=\"#f2b42a\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(f_69, V.Undef, ((V)(((-ToNum(r_129)) * 0.32))))).S("\" cy=\"").V(Call(f_69, V.Undef, ((V)(((-ToNum(r_129)) * 0.36))))).S("\" rx=\"").V(Call(f_69, V.Undef, ((V)((ToNum(r_129) * 0.3))))).S("\" ry=\"").V(Call(f_69, V.Undef, ((V)((ToNum(r_129) * 0.18))))).S("\" fill=\"#ffffff\" opacity=\"0.6\"/></g>");
return default;
}, 1, "", true));
b_81.S("<text x=\"336\" y=\"262\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"22\" text-anchor=\"middle\" fill=\"#ffe36e\" stroke=\"#5a1e3c\" stroke-width=\"6\" stroke-linejoin=\"round\" paint-order=\"stroke fill\" transform=\"rotate(8 336 262)\">+2</text>");
b_81.S("<ellipse cx=\"118\" cy=\"334\" rx=\"58\" ry=\"10\" fill=\"#3a2a55\" opacity=\"0.22\"/>").V(Call(stk_76, V.Undef, u_66, GetC(c_67, "src", ref _ic[7]), ((V)(118D)), ((V)(338D)), ((V)(150D)), ((V)((-3D))), (false ? V.True : V.False), NewObj(10).Put("armL", ((V)(152D))).Put("armR", ((V)(128D))).Put("lift", ((V)(4D))).Put("sq", ((V)((-0.06)))).Put("pitch", ((V)(1.1))).Put("ly", ((V)((-0.9)))).Put("lx", ((V)(0.6))).Put("open", ((V)(0.6))).Put("smile", ((V)(0.6))).Put("hap", ((V)(1D))).V));
b_81.V(Add(Add(Call(spark_73, V.Undef, ((V)(206D)), ((V)(112D)), ((V)(8D)), ((V)("#fff6c8"))), Call(spark_73, V.Undef, ((V)(320D)), ((V)(78D)), ((V)(6D)), ((V)("#ffffff")))), Call(spark_73, V.Undef, ((V)(186D)), ((V)(160D)), ((V)(5D)), ((V)("#ffffff")))));
return Call(wrapL_77, V.Undef, u_66, defs_80, ((V)(JsStrBuf.Begin().S(b_81.Str).V(GetC(L_79, "body", ref _ic[8])).End())));
return default;
}, 2, "", true));
}
InvokeC(YG_16, "add", ref _ic[451], NewObj(10).Put("id", ((V)("dunk"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Bounce Dunk"))).Put("item", ((V)("Basketball Hoop"))).Put("color", ((V)("#ff7a59"))).Put("icon", ICON_23).Put("coinK", ((V)(1D))).Put("hint", ((V)("Tap to bounce the ball \u00b7 drop it DOWN through each hoop"))).Put("how", Arr(((V)("Tap to throw the ball up, tap to bounce it, and drop it DOWN through each hoop.")), ((V)("Every hoop is 2 coins. Three smooth hoops in a row (no rim, no board) double it: 4 coins a hoop.")), ((V)("Touch the rim or the board and your taps stop: the bounce decides. If it can't go in, the run is over.")), ((V)("The hoops start giant, shrink to real size, then turn to face you. Hoop 999 is the golden hoop!")))).Put("make", Fn((V _self134, int _argc135, V ctx_141, V _a138, V _a139, V _a140, V[] _rest136) => {
V bg_142 = default;
V fg_143 = default;
V W_144 = default;
V H_145 = default;
double s_146 = 0;
double LW_147 = 0;
double LEAD_148 = 0;
double HZ_149 = 0;
double CY_150 = 0;
V df_151 = default;
V rows_152 = default;
V row_153 = default;
V cloud_154 = default;
V house_155 = default;
V tree_156 = default;
double FT_157 = 0;
double JT_158 = 0;
V hoopsB_159 = default;
V glow_160 = default;
V shK_161 = default;
V shB_162 = default;
V trailP_163 = default;
V slotA_164 = default;
V hoopsF_165 = default;
V slotB_166 = default;
V crownG_167 = default;
V coinsL_168 = default;
V ballB_169 = default;
V ballS_170 = default;
double R0_171 = 0;
V me_172 = default;
V start0_173 = default;
V b_174 = default;
V phase_175 = default;
V cam_176 = default;
V hoops_177 = default;
V coins_178 = default;
V smooth_179 = default;
V mult_180 = default;
V made_181 = default;
V real_182 = default;
V facing_183 = default;
V dead_184 = default;
V won_185 = default;
V tapped_186 = default;
V t_187 = default;
V trail_188 = default;
V trailT_189 = default;
V flapT_190 = default;
V denyT_191 = default;
V told_192 = default;
V kid_193 = default;
V wind_194 = default;
V spd_195 = default;
V dribU_196 = default;
V live_197 = default;
V crown_198 = default;
V bestRun_199 = default;
V ballIn_200 = default;
double lastTm_201 = 0;
V settled_202 = default;
V fly_203 = default;
V size_204 = default;
V multOf_205 = default;
V target_206 = default;
V X_207 = default;
V mkHoop_208 = default;
V nextHoop_209 = default;
V more_210 = default;
V sign_211 = default;
V @base_212 = default;
V drawHoop_213 = default;
V netD_214 = default;
V dropHoop_215 = default;
V pill_216 = default;
V pillXY_217 = default;
V speedFor_218 = default;
V step_219 = default;
V hit_220 = default;
V breakStreak_221 = default;
V scored_222 = default;
V spawnCoins_223 = default;
V react_224 = default;
V finish_225 = default;
V die_226 = default;
V champion_227 = default;
V rigAt_228 = default;
V dribble_229 = default;
V spotX_230 = default;
V updKid_231 = default;
V poseKid_232 = default;
V view_233 = default;
V reset_234 = default;
V down_235 = default;
V api_236 = default;
if (_self134.IsNullish) _self134 = GlobalV;
mkHoop_208 = Fn((V _self237, int _argc238, V i_244, V x_245, V y_246, V _a243, V[] _rest239) => {
V k_247 = default;
double R_248 = 0;
V front_249 = default;
V face_250 = default;
double T_251 = 0;
V o_252 = default;
if (_self237.IsNullish) _self237 = GlobalV;
k_247 = Call(size_204, V.Undef, i_244);
R_248 = (RR_26 * ToNum(k_247));
front_249 = (GeN(i_244, FACE_29) ? V.True : V.False);
face_250 = Add(Add(x_245, ((V)(R_248))), ((V)(Min((7D * ToNum(k_247)), 8D))));
T_251 = (5D * ToNum(k_247));
o_252 = NewObj(15).Put("i", i_244).Put("k", k_247).Put("x", x_245).Put("y", y_246).Put("RR", ((V)(R_248))).Put("front", front_249).Put("gold", (SEqN(i_244, LAST_30) ? V.True : V.False)).Put("face", face_250).Put("T", ((V)(T_251))).Put("top", ((V)((ToNum(y_246) - (41D * ToNum(k_247)))))).Put("bot", Add(y_246, ((V)((7D * ToNum(k_247)))))).Put("pole", (Truthy(front_249) ? x_245 : Add(Add(face_250, ((V)(T_251))), ((V)((26D * ToNum(k_247))))))).Put("scored", (false ? V.True : V.False)).Put("touched", (false ? V.True : V.False)).Put("sway", ((V)(0D))).V;
Set(o_252, "end", (Truthy(front_249) ? Add(x_245, ((V)(R_248))) : Add(face_250, ((V)(T_251)))));
Set(o_252, "left", ((V)((Truthy(front_249) ? (ToNum(x_245) - (41D * ToNum(k_247))) : (ToNum(x_245) - R_248)))));
Set(o_252, "right", (Truthy(front_249) ? Add(x_245, ((V)((41D * ToNum(k_247))))) : Add(GetC(o_252, "pole", ref _ic[10]), ((V)((16D * ToNum(k_247)))))));
Call(drawHoop_213, V.Undef, o_252);
return o_252;
return default;
}, 3, "mkHoop", false);
nextHoop_209 = Fn((V _self253, int _argc254, V p_260, V _a257, V _a258, V _a259, V[] _rest255) => {
V i_261 = default;
V k_262 = default;
double f_263 = 0;
double v_264 = 0;
double x_265 = 0;
if (_self253.IsNullish) _self253 = GlobalV;
if (!(Truthy(p_260))) {
return Call(mkHoop_208, V.Undef, start0_173, Call(cl_18, V.Undef, ((V)(((LW_147 * (1D - LEAD_148)) - 150D))), ((V)(230D)), ((V)(340D))), ((V)(172D)));
}
i_261 = Add(GetC(p_260, "i", ref _ic[11]), ((V)(1D)));
k_262 = Call(size_204, V.Undef, i_261);
f_263 = Min(1D, (ToNum(i_261) / REAL_28));
v_264 = (55D + (25D * f_263));
x_265 = ((ToNum(Add(GetC(p_260, "end", ref _ic[12]), Call(rand_38, V.Undef, ((V)(170D)), ((V)(225D))))) - (20D * f_263)) + (RR_26 * ToNum(k_262)));
return Call(mkHoop_208, V.Undef, i_261, ((V)(x_265)), (SEqN(i_261, LAST_30) ? ((V)(150D)) : Call(cl_18, V.Undef, Add(GetC(p_260, "y", ref _ic[13]), Call(rand_38, V.Undef, ((V)((-v_264))), ((V)(v_264)))), ((V)(Max(84D, ((41D * ToNum(k_262)) + 22D)))), ((V)(204D)))));
return default;
}, 1, "nextHoop", false);
more_210 = Fn((V _self266, int _argc267, V _a269, V _a270, V _a271, V _a272, V[] _rest268) => {
V l_273 = default;
if (_self266.IsNullish) _self266 = GlobalV;
l_273 = GetIdx(hoops_177, (ToNum(GetC(hoops_177, "length", ref _ic[14])) - 1D));
if (LtN(GetC(l_273, "i", ref _ic[15]), LAST_30)) {
InvokeC(hoops_177, "push", ref _ic[16], Call(nextHoop_209, V.Undef, l_273));
}
return default;
}, 0, "more", false);
sign_211 = Fn((V _self274, int _argc275, V g_281, V txt_282, V x_283, V y_284, V[] _rest276) => {
double w_287 = 0;
V fill_285 = default;
V ink_286 = default;
if (_self274.IsNullish) _self274 = GlobalV;
fill_285 = (_argc275 > 4 ? _rest276[0] : V.Undef);
ink_286 = (_argc275 > 5 ? _rest276[1] : V.Undef);
w_287 = ((ToNum(GetC(txt_282, "length", ref _ic[17])) * 6.2) + 12D);
x_283 = Add(x_283, ((V)(((w_287 / 2D) + 5D))));
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(x_283) - (w_287 / 2D)))))).Put("y", Call(r2_21, V.Undef, ((V)((ToNum(y_284) - 8D))))).Put("width", Call(r2_21, V.Undef, ((V)(w_287)))).Put("height", ((V)(16D))).Put("rx", ((V)(8D))).Put("fill", fill_285).Put("stroke", ((V)("#3d1268"))).Put("stroke-width", ((V)(1.5))).V, g_281);
Set(Call(S_17, V.Undef, ((V)("text")), NewObj(7).Put("x", Call(r2_21, V.Undef, x_283)).Put("y", Call(r2_21, V.Undef, Add(y_284, ((V)(4D))))).Put("font-family", ((V)("Fredoka, Nunito, sans-serif"))).Put("font-weight", ((V)(700D))).Put("font-size", ((V)(11D))).Put("text-anchor", ((V)("middle"))).Put("fill", ink_286).V, g_281), "textContent", txt_282);
return default;
}, 6, "sign", false);
@base_212 = Fn((V _self288, int _argc289, V g_295, V o_296, V b0_297, V gy_298, V[] _rest290) => {
double fz_301 = 0;
V bw_299 = default;
V bh_300 = default;
if (_self288.IsNullish) _self288 = GlobalV;
bw_299 = (_argc289 > 4 ? _rest290[0] : V.Undef);
bh_300 = (_argc289 > 5 ? _rest290[1] : V.Undef);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_21, V.Undef, b0_297)).Put("y", Call(r2_21, V.Undef, ((V)((ToNum(gy_298) - ToNum(bh_300)))))).Put("width", Call(r2_21, V.Undef, bw_299)).Put("height", Call(r2_21, V.Undef, bh_300)).Put("rx", Call(r2_21, V.Undef, ((V)(Min((ToNum(bh_300) / 2D), 5D))))).Put("fill", ((V)((Truthy(GetC(o_296, "gold", ref _ic[18])) ? "#c98a00" : "#2c3e5c")))).V, g_295);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_21, V.Undef, Add(b0_297, ((V)(2D))))).Put("y", Call(r2_21, V.Undef, ((V)(((ToNum(gy_298) - ToNum(bh_300)) + 1.5))))).Put("width", Call(r2_21, V.Undef, ((V)((ToNum(bw_299) - 4D))))).Put("height", Call(r2_21, V.Undef, ((V)((ToNum(bh_300) * 0.35))))).Put("rx", ((V)(2D))).Put("fill", ((V)((Truthy(GetC(o_296, "gold", ref _ic[19])) ? "#ffd84a" : "#3f5a82")))).V, g_295);
InvokeC(Arr(Add(b0_297, ((V)(7D))), ((V)((ToNum(Add(b0_297, bw_299)) - 7D)))), "forEach", ref _ic[20], Fn((V _arrowThis309, int _argc302, V wx_308, V _a305, V _a306, V _a307, V[] _rest303) => {
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, wx_308)).Put("cy", Call(r2_21, V.Undef, ((V)((ToNum(gy_298) - 1.5))))).Put("r", ((V)(3.2))).Put("fill", ((V)("#1d2a40"))).V, g_295);
}, 1, "", true));
fz_301 = Min((ToNum(bh_300) * 0.78), 9D);
Set(Call(S_17, V.Undef, ((V)("text")), NewObj(7).Put("x", Call(r2_21, V.Undef, Add(b0_297, ((V)((ToNum(bw_299) / 2D)))))).Put("y", Call(r2_21, V.Undef, ((V)(((ToNum(gy_298) - (ToNum(bh_300) * 0.42)) + (fz_301 * 0.36)))))).Put("font-family", ((V)("Fredoka, Nunito, sans-serif"))).Put("font-weight", ((V)(700D))).Put("font-size", Call(r2_21, V.Undef, ((V)(fz_301)))).Put("text-anchor", ((V)("middle"))).Put("fill", ((V)((Truthy(GetC(o_296, "gold", ref _ic[22])) ? "#4a2f00" : "#ffffff")))).V, g_295), "textContent", ((V)(ToStrS(Add(GetC(o_296, "i", ref _ic[21]), ((V)(1D)))))));
return default;
}, 6, "base", false);
drawHoop_213 = Fn((V _self310, int _argc311, V o_317, V _a314, V _a315, V _a316, V[] _rest312) => {
V g_318 = default;
V k_319 = default;
double gy_320 = 0;
double sk_321 = 0;
V L_322 = default;
V ry_323 = default;
V f_324 = default;
if (_self310.IsNullish) _self310 = GlobalV;
g_318 = Set(o_317, "gB", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsB_159));
k_319 = GetC(o_317, "k", ref _ic[23]);
gy_320 = GROUND_24;
sk_321 = System.Math.Sqrt(ToNum(k_319));
L_322 = Fn((V _arrowThis332, int _argc325, V x_331, V _a328, V _a329, V _a330, V[] _rest326) => {
return ((V)((ToNum(x_331) - ToNum(GetC(o_317, "x", ref _ic[24])))));
}, 1, "", true);
if (!(Truthy(GetC(o_317, "front", ref _ic[25])))) {
V px_333 = default;
double pw_334 = 0;
double armY_335 = 0;
V bx_336 = default;
double bw_337 = 0;
double bh_338 = 0;
double b0_339 = 0;
double ph_340 = 0;
V x0_341 = default;
V w_342 = default;
V y0_343 = default;
double h_344 = 0;
px_333 = Call(L_322, V.Undef, GetC(o_317, "pole", ref _ic[26]));
pw_334 = (3D + (1.6 * ToNum(k_319)));
armY_335 = (ToNum(GetC(o_317, "y", ref _ic[27])) - (19D * ToNum(k_319)));
bx_336 = Call(L_322, V.Undef, Add(GetC(o_317, "face", ref _ic[28]), GetC(o_317, "T", ref _ic[29])));
bw_337 = (40D * ToNum(k_319));
bh_338 = (11D * sk_321);
b0_339 = (ToNum(px_333) - (bw_337 * 0.62));
ph_340 = (((gy_320 - armY_335) + (10D * ToNum(k_319))) - (bh_338 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)((ToNum(px_333) - (bw_337 * 0.12)))))).Put("cy", ((V)((gy_320 + 3D)))).Put("rx", Call(r2_21, V.Undef, ((V)((bw_337 * 0.6))))).Put("ry", ((V)(3.5))).Put("fill", ((V)("#5a3a20"))).Put("opacity", ((V)(0.16))).V, g_318);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, px_333)).S(" ").V(Call(r2_21, V.Undef, ((V)(((gy_320 - bh_338) - (34D * ToNum(k_319))))))).S("L").V(Call(r2_21, V.Undef, ((V)((b0_339 + 6D))))).S(" ").V(Call(r2_21, V.Undef, ((V)((gy_320 - (bh_338 * 0.6)))))).End()))).Put("stroke", ((V)("#4a4452"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)((pw_334 * 0.55))))).Put("stroke-linecap", ((V)("round"))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(px_333) - (pw_334 / 2D)))))).Put("y", Call(r2_21, V.Undef, ((V)((armY_335 - (10D * ToNum(k_319))))))).Put("width", Call(r2_21, V.Undef, ((V)(pw_334)))).Put("height", Call(r2_21, V.Undef, ((V)(ph_340)))).Put("fill", ((V)("#3a3340"))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_21, V.Undef, ((V)(((ToNum(px_333) - (pw_334 / 2D)) + (pw_334 * 0.15)))))).Put("y", Call(r2_21, V.Undef, ((V)((armY_335 - (10D * ToNum(k_319))))))).Put("width", Call(r2_21, V.Undef, ((V)((pw_334 * 0.22))))).Put("height", Call(r2_21, V.Undef, ((V)(ph_340)))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.18))).V, g_318);
InvokeC(Arr(((V)((-7D))), ((V)(7D))), "forEach", ref _ic[30], Fn((V _arrowThis352, int _argc345, V dy_351, V _a348, V _a349, V _a350, V[] _rest346) => {
return Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, bx_336)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_335 + (ToNum(dy_351) * ToNum(k_319))))))).S("L").V(Call(r2_21, V.Undef, px_333)).S(" ").V(Call(r2_21, V.Undef, ((V)((armY_335 + ((ToNum(dy_351) - 3D) * ToNum(k_319))))))).End()))).Put("stroke", ((V)("#3a3340"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((1.5 / s_146), (2.2 * sk_321)))))).Put("stroke-linecap", ((V)("round"))).V, g_318);
}, 1, "", true));
Call(@base_212, V.Undef, g_318, o_317, ((V)(b0_339)), ((V)(gy_320)), ((V)(bw_337)), ((V)(bh_338)));
if (SEqN(GetC(o_317, "i", ref _ic[31]), REAL_28)) {
Call(sign_211, V.Undef, g_318, ((V)("Real size!")), px_333, ((V)(((gy_320 - bh_338) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
x0_341 = Call(L_322, V.Undef, GetC(o_317, "face", ref _ic[32]));
w_342 = GetC(o_317, "T", ref _ic[33]);
y0_343 = GetC(o_317, "top", ref _ic[34]);
h_344 = (ToNum(GetC(o_317, "bot", ref _ic[35])) - ToNum(GetC(o_317, "top", ref _ic[36])));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, GetC(o_317, "RR", ref _ic[37]))).Put("y", Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "y", ref _ic[38])) - (1.5 * ToNum(k_319))))))).Put("width", Call(r2_21, V.Undef, ((V)(((ToNum(x0_341) - ToNum(GetC(o_317, "RR", ref _ic[39]))) + (1D / s_146)))))).Put("height", Call(r2_21, V.Undef, ((V)((3.5 * ToNum(k_319)))))).Put("fill", ((V)("#3a3340"))).V, g_318);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "RR", ref _ic[40])) * 0.7))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_317, "y", ref _ic[41]))).S("L").V(Call(r2_21, V.Undef, Add(x0_341, ((V)((1D / s_146)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_317, "y", ref _ic[42]), ((V)((6D * ToNum(k_319))))))).S("L").V(Call(r2_21, V.Undef, Add(x0_341, ((V)((1D / s_146)))))).S(" ").V(Call(r2_21, V.Undef, Add(GetC(o_317, "y", ref _ic[43]), ((V)((3D * ToNum(k_319))))))).S("Z").End()))).Put("fill", ((V)("#3a3340"))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_21, V.Undef, x0_341)).Put("y", Call(r2_21, V.Undef, y0_343)).Put("width", Call(r2_21, V.Undef, w_342)).Put("height", Call(r2_21, V.Undef, ((V)(h_344)))).Put("rx", Call(r2_21, V.Undef, ((V)(Min((ToNum(w_342) / 2D), 2.5))))).Put("fill", ((V)("#f7fbff"))).Put("stroke", ((V)("#e8473a"))).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((1.5 / s_146), (1.4 * sk_321)))))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, x0_341)).Put("y", Call(r2_21, V.Undef, Add(y0_343, ((V)((h_344 * 0.52)))))).Put("width", Call(r2_21, V.Undef, ((V)(Max((1D / s_146), (ToNum(w_342) * 0.35)))))).Put("height", Call(r2_21, V.Undef, ((V)((h_344 * 0.3))))).Put("fill", ((V)("#e8473a"))).V, g_318);
} else {
double pw_353 = 0;
double bw_354 = 0;
double bh_355 = 0;
V py_356 = default;
double ph_357 = 0;
V lw_358 = default;
V ink_359 = default;
pw_353 = (3D + (1.6 * ToNum(k_319)));
bw_354 = (34D * ToNum(k_319));
bh_355 = (11D * sk_321);
py_356 = Add(GetC(o_317, "top", ref _ic[44]), ((V)((20D * ToNum(k_319)))));
ph_357 = ((gy_320 - ToNum(py_356)) - (bh_355 * 0.5));
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", ((V)(0D))).Put("cy", ((V)((gy_320 + 3D)))).Put("rx", Call(r2_21, V.Undef, ((V)((bw_354 * 0.75))))).Put("ry", ((V)(3.5))).Put("fill", ((V)("#5a3a20"))).Put("opacity", ((V)(0.16))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, ((V)(((-pw_353) / 2D))))).Put("y", Call(r2_21, V.Undef, py_356)).Put("width", Call(r2_21, V.Undef, ((V)(pw_353)))).Put("height", Call(r2_21, V.Undef, ((V)(ph_357)))).Put("fill", ((V)((Truthy(GetC(o_317, "gold", ref _ic[45])) ? "#b98a1a" : "#3a3340")))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", Call(r2_21, V.Undef, ((V)((((-pw_353) / 2D) + (pw_353 * 0.15)))))).Put("y", Call(r2_21, V.Undef, py_356)).Put("width", Call(r2_21, V.Undef, ((V)((pw_353 * 0.22))))).Put("height", Call(r2_21, V.Undef, ((V)(ph_357)))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.18))).V, g_318);
Call(@base_212, V.Undef, g_318, o_317, ((V)(((-bw_354) / 2D))), ((V)(gy_320)), ((V)(bw_354)), ((V)(bh_355)));
if (SEqN(GetC(o_317, "i", ref _ic[46]), FACE_29)) {
Call(sign_211, V.Undef, g_318, ((V)("No bank shots!")), ((V)(0D)), ((V)(((gy_320 - bh_355) - 18D))), ((V)("#ff8fb8")), ((V)("#3d1268")));
}
if (Truthy(GetC(o_317, "gold", ref _ic[47]))) {
Call(sign_211, V.Undef, g_318, ((V)("Golden hoop!")), ((V)(0D)), ((V)(((gy_320 - bh_355) - 18D))), ((V)("#ffd84a")), ((V)("#4a2f00")));
}
lw_358 = Call(r2_21, V.Undef, ((V)(Max((2D / s_146), (2.2 * sk_321)))));
ink_359 = ((V)((Truthy(GetC(o_317, "gold", ref _ic[48])) ? "#b97a00" : "#e8473a")));
Call(S_17, V.Undef, ((V)("rect")), NewObj(9).Put("x", Call(r2_21, V.Undef, ((V)(((-41D) * ToNum(k_319)))))).Put("y", Call(r2_21, V.Undef, GetC(o_317, "top", ref _ic[49]))).Put("width", Call(r2_21, V.Undef, ((V)((82D * ToNum(k_319)))))).Put("height", Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "bot", ref _ic[50])) - ToNum(GetC(o_317, "top", ref _ic[51]))))))).Put("rx", ((V)(3D))).Put("fill", ((V)((Truthy(GetC(o_317, "gold", ref _ic[52])) ? "url(#dkGold)" : "#f7fbff")))).Put("fill-opacity", ((V)((Truthy(GetC(o_317, "gold", ref _ic[53])) ? 1D : 0.94)))).Put("stroke", ink_359).Put("stroke-width", lw_358).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", Call(r2_21, V.Undef, ((V)(((-13D) * ToNum(k_319)))))).Put("y", Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "y", ref _ic[54])) - (20D * ToNum(k_319))))))).Put("width", Call(r2_21, V.Undef, ((V)((26D * ToNum(k_319)))))).Put("height", Call(r2_21, V.Undef, ((V)((19D * ToNum(k_319)))))).Put("fill", ((V)("none"))).Put("stroke", ink_359).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((1.5 / s_146), (1.6 * sk_321)))))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, ((V)(((-5D) * ToNum(k_319)))))).Put("y", Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "y", ref _ic[55])) - (4D * ToNum(k_319))))))).Put("width", Call(r2_21, V.Undef, ((V)((10D * ToNum(k_319)))))).Put("height", Call(r2_21, V.Undef, ((V)((4D * ToNum(k_319)))))).Put("fill", ((V)("#3a3340"))).V, g_318);
if (Truthy(GetC(o_317, "gold", ref _ic[56]))) {
V y_360 = default;
V tr_361 = default;
y_360 = GetC(o_317, "top", ref _ic[57]);
tr_361 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_21, V.Undef, y_360)).S(")").End()))).V, g_318);
Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-9D)))).Put("y", ((V)((-5D)))).Put("width", ((V)(18D))).Put("height", ((V)(5D))).Put("rx", ((V)(1.5))).Put("fill", ((V)("#ffd84a"))).Put("stroke", ((V)("#b97a00"))).Put("stroke-width", ((V)(1.4))).V, tr_361);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-2D)))).Put("y", ((V)((-11D)))).Put("width", ((V)(4D))).Put("height", ((V)(6D))).Put("fill", ((V)("#ffd84a"))).V, tr_361);
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M-11 -26H11Q10 -11 0 -11Q-10 -11 -11 -26Z"))).Put("fill", ((V)("#ffd84a"))).Put("stroke", ((V)("#b97a00"))).Put("stroke-width", ((V)(1.4))).V, tr_361);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[58], Fn((V _arrowThis369, int _argc362, V sd_368, V _a365, V _a366, V _a367, V[] _rest363) => {
return Call(S_17, V.Undef, ((V)("circle")), NewObj(6).Put("cx", ((V)((ToNum(sd_368) * 12D)))).Put("cy", ((V)((-21D)))).Put("r", ((V)(4D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b97a00"))).Put("stroke-width", ((V)(1.4))).V, tr_361);
}, 1, "", true));
{
double i_370 = 0;
i_370 = 0D;
while (true) {
if (!((i_370 < 5D))) break;
double a_372 = 0;
double x_373 = 0;
double yy_374 = 0;
a_372 = (i_370 * 1.26);
x_373 = (FdLibm.Cos(a_372) * 48D);
yy_374 = (10D + (FdLibm.Sin(a_372) * 30D));
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)("M0 -5Q0 0 5 0Q0 0 0 5Q0 0 -5 0Q0 0 0 -5Z"))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(x_373)))).S(" ").V(Call(r2_21, V.Undef, ((V)(yy_374)))).S(")").End()))).Put("fill", ((V)("#fff6a8"))).V, tr_361);
i_370++;
}
}
}
}
ry_323 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(o_317, "RR", ref _ic[59])) * 0.24))));
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_317, "RR", ref _ic[60]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_317, "y", ref _ic[61]))).S("A").V(Call(r2_21, V.Undef, GetC(o_317, "RR", ref _ic[62]))).S(" ").V(ry_323).S(" 0 0 1 ").V(Call(r2_21, V.Undef, GetC(o_317, "RR", ref _ic[63]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_317, "y", ref _ic[64]))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)((Truthy(GetC(o_317, "gold", ref _ic[65])) ? "#c99512" : "#c85a1c")))).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((2D / s_146), (ToNum(GetC(o_317, "RR", ref _ic[66])) * 0.16)))))).Put("stroke-linecap", ((V)("round"))).V, g_318);
f_324 = Set(o_317, "gF", Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, hoopsF_165));
Set(o_317, "net", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", Call(netD_214, V.Undef, o_317)).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-opacity", ((V)(0.95))).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((1D / s_146), (ToNum(GetC(o_317, "RR", ref _ic[67])) * 0.06)))))).Put("stroke-linecap", ((V)("round"))).V, f_324));
Set(o_317, "netSw", ((V)(0D)));
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(GetC(o_317, "RR", ref _ic[68]))))))).S(" ").V(Call(r2_21, V.Undef, GetC(o_317, "y", ref _ic[69]))).S("A").V(Call(r2_21, V.Undef, GetC(o_317, "RR", ref _ic[70]))).S(" ").V(ry_323).S(" 0 0 0 ").V(Call(r2_21, V.Undef, GetC(o_317, "RR", ref _ic[71]))).S(" ").V(Call(r2_21, V.Undef, GetC(o_317, "y", ref _ic[72]))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)((Truthy(GetC(o_317, "gold", ref _ic[73])) ? "#ffd23a" : "#f07a2e")))).Put("stroke-width", Call(r2_21, V.Undef, ((V)(Max((2.5 / s_146), (ToNum(GetC(o_317, "RR", ref _ic[74])) * 0.18)))))).Put("stroke-linecap", ((V)("round"))).V, f_324);
return default;
}, 1, "drawHoop", false);
netD_214 = Fn((V _self375, int _argc376, V o_382, V _a379, V _a380, V _a381, V[] _rest377) => {
V R_383 = default;
V y_384 = default;
V sw_385 = default;
double d_386 = 0;
double bw_387 = 0;
JsStrBuf p_388 = null;
if (_self375.IsNullish) _self375 = GlobalV;
R_383 = GetC(o_382, "RR", ref _ic[75]);
y_384 = GetC(o_382, "y", ref _ic[76]);
sw_385 = GetC(o_382, "sway", ref _ic[77]);
d_386 = ((ToNum(R_383) * 1.15) * (1D + (ToNum(sw_385) * 0.25)));
bw_387 = ((ToNum(R_383) * 0.58) * (1D - (ToNum(sw_385) * 0.15)));
p_388 = JsStrBuf.Local("");
{
double i_389 = 0;
i_389 = 0D;
while (true) {
if (!((i_389 <= 6D))) break;
double u_391 = 0;
u_391 = (i_389 / 6D);
p_388.S("M").V(Call(r2_21, V.Undef, ((V)(((-ToNum(R_383)) + ((2D * ToNum(R_383)) * u_391)))))).S(" ").V(Call(r2_21, V.Undef, y_384)).S("L").V(Call(r2_21, V.Undef, ((V)((((-bw_387) + ((2D * bw_387) * u_391)) + ((ToNum(sw_385) * ToNum(R_383)) * 0.1)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_384, ((V)(d_386)))));
i_389++;
}
}
{
double j_392 = 0;
j_392 = 1D;
while (true) {
if (!((j_392 <= 2D))) break;
double f_394 = 0;
V w_395 = default;
f_394 = (j_392 / 3D);
w_395 = Call(lerp_19, V.Undef, R_383, ((V)(bw_387)), ((V)(f_394)));
p_388.S("M").V(Call(r2_21, V.Undef, ((V)((-ToNum(w_395)))))).S(" ").V(Call(r2_21, V.Undef, Add(y_384, ((V)((d_386 * f_394)))))).S("L").V(Call(r2_21, V.Undef, w_395)).S(" ").V(Call(r2_21, V.Undef, Add(y_384, ((V)((d_386 * f_394))))));
j_392++;
}
}
return ((V)(p_388.Str));
return default;
}, 1, "netD", false);
dropHoop_215 = Fn((V _self396, int _argc397, V o_403, V _a400, V _a401, V _a402, V[] _rest398) => {
if (_self396.IsNullish) _self396 = GlobalV;
InvokeC(GetC(o_403, "gB", ref _ic[78]), "remove", ref _ic[79]);
InvokeC(GetC(o_403, "gF", ref _ic[80]), "remove", ref _ic[81]);
return default;
}, 1, "dropHoop", false);
pill_216 = Fn((V _self404, int _argc405, V _a407, V _a408, V _a409, V _a410, V[] _rest406) => {
V o_411 = default;
if (_self404.IsNullish) _self404 = GlobalV;
o_411 = Call(target_206, V.Undef);
InvokeC(ctx_141, "timer", ref _ic[83], ((V)(JsStrBuf.Begin().S((GtN(mult_180, 1D) ? "\u00d72 \u00b7 " : "")).S("Hoop ").V((Truthy(o_411) ? Add(GetC(o_411, "i", ref _ic[82]), ((V)(1D))) : ((V)((LAST_30 + 1D))))).End())));
return default;
}, 0, "pill", false);
pillXY_217 = FnTup((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {
if (_self412.IsNullish) _self412 = GlobalV;
try {
V st_419 = default;
V p_420 = default;
V r_421 = default;
V R_422 = default;
st_419 = GetC(fg_143, "parentNode", ref _ic[84]);
p_420 = InvokeC(st_419, "querySelector", ref _ic[85], ((V)(".yg-score")));
r_421 = (p_420 is var _t423 && !Truthy(_t423) ? _t423 : InvokeC(p_420, "getBoundingClientRect", ref _ic[86]));
R_422 = InvokeC(st_419, "getBoundingClientRect", ref _ic[87]);
if (Truthy(((r_421 is var _t424 && !Truthy(_t424) ? _t424 : (GtN(GetC(r_421, "width", ref _ic[88]), 0D) ? V.True : V.False)) is var _t425 && !Truthy(_t425) ? _t425 : (GtN(GetC(R_422, "width", ref _ic[89]), 0D) ? V.True : V.False)))) {
return new Tup(((V)((((ToNum(Add(GetC(r_421, "left", ref _ic[90]), ((V)((ToNum(GetC(r_421, "width", ref _ic[91])) / 2D))))) - ToNum(GetC(R_422, "left", ref _ic[92]))) / ToNum(GetC(R_422, "width", ref _ic[93]))) * ToNum(W_144)))), ((V)((((ToNum(Add(GetC(r_421, "top", ref _ic[94]), ((V)((ToNum(GetC(r_421, "height", ref _ic[95])) / 2D))))) - ToNum(GetC(R_422, "top", ref _ic[96]))) / ToNum(GetC(R_422, "height", ref _ic[97]))) * ToNum(H_145)))));
}
} catch (System.Exception _ex426) {
V e_427 = default;
e_427 = Caught(_ex426);

}
return new Tup(((V)((ToNum(W_144) - 120D))), ((V)(30D)));
return default;
}, 0, "pillXY", false);
step_219 = Fn((V _self428, int _argc429, V b_435, V hs_436, V h_437, V @base_438, V[] _rest430) => {
double r_440 = 0;
V py_441 = default;
double res_442 = 0;
V lv_439 = default;
if (_self428.IsNullish) _self428 = GlobalV;
lv_439 = (_argc429 > 4 ? _rest430[0] : V.Undef);
r_440 = RB_25;
py_441 = GetC(b_435, "y", ref _ic[98]);
if (GtN(GetC(b_435, "free", ref _ic[99]), 0D)) {
OpSet(b_435, "free", 1, h_437);
if (LeN(GetC(b_435, "free", ref _ic[100]), 0D)) {
Set(b_435, "kx", ((V)((ToNum(GetC(b_435, "vx", ref _ic[101])) - ToNum(@base_438)))));
}
} else {
OpSet(b_435, "kx", 2, ((V)(Pow(0.1, ToNum(h_437)))));
Set(b_435, "vx", (Truthy(GetC(b_435, "dead", ref _ic[104])) ? ((V)((ToNum(GetC(b_435, "vx", ref _ic[102])) * 0.995))) : Add(@base_438, GetC(b_435, "kx", ref _ic[103]))));
}
Set(b_435, "vy", ((V)(Min(560D, ToNum(Add(GetC(b_435, "vy", ref _ic[105]), ((V)((GRAV_31 * ToNum(h_437))))))))));
OpSet(b_435, "x", 0, ((V)((ToNum(GetC(b_435, "vx", ref _ic[106])) * ToNum(h_437)))));
OpSet(b_435, "y", 0, ((V)((ToNum(GetC(b_435, "vy", ref _ic[107])) * ToNum(h_437)))));
OpSet(b_435, "rot", 0, ((V)(((ToNum(GetC(b_435, "vx", ref _ic[108])) * ToNum(h_437)) / r_440))));
if (GtN(GetC(b_435, "y", ref _ic[109]), (GROUND_24 - r_440))) {
Set(b_435, "y", ((V)((GROUND_24 - r_440))));
if (GtN(GetC(b_435, "vy", ref _ic[110]), 0D)) {
if (Truthy((lv_439 is var _t443 && !Truthy(_t443) ? _t443 : (GtN(GetC(b_435, "vy", ref _ic[111]), 140D) ? V.True : V.False)))) {
InvokeC(SFX_22, "thud", ref _ic[112]);
}
Set(b_435, "vy", ((V)(((-ToNum(GetC(b_435, "vy", ref _ic[113]))) * 0.5))));
}
}
if (LtN(GetC(b_435, "y", ref _ic[114]), r_440)) {
Set(b_435, "y", ((V)(r_440)));
Set(b_435, "vy", ((V)((System.Math.Abs(ToNum(GetC(b_435, "vy", ref _ic[115]))) * 0.3))));
}
if ((GeN(GetC(b_435, "lock", ref _ic[116]), 0D) && GtN(OpSet(b_435, "lockT", 0, h_437), 3D))) {
Set(b_435, "lock", ((V)((-1D))));
}
res_442 = 0D;
{
foreach (V _k444 in new JsIter(hs_436)) {
V o_445 = default;
o_445 = _k444;
JsStrBuf why_446 = null;
if ((GtN(Add(GetC(b_435, "x", ref _ic[117]), ((V)(r_440))), ((ToNum(GetC(o_445, "x", ref _ic[118])) - ToNum(GetC(o_445, "RR", ref _ic[119]))) - 8D)) && Lt(((V)((ToNum(GetC(b_435, "x", ref _ic[120])) - r_440))), Add(GetC(o_445, "end", ref _ic[121]), ((V)(8D)))))) {
double rt_447 = 0;
rt_447 = (ToNum(GetC(o_445, "RR", ref _ic[122])) * 0.09);
Call(hit_220, V.Undef, b_435, ((V)((ToNum(GetC(o_445, "x", ref _ic[123])) - ToNum(GetC(o_445, "RR", ref _ic[124]))))), GetC(o_445, "y", ref _ic[125]), ((V)((ToNum(GetC(o_445, "x", ref _ic[126])) - ToNum(GetC(o_445, "RR", ref _ic[127]))))), GetC(o_445, "y", ref _ic[128]), ((V)((r_440 + rt_447))), ((V)(0.55)), o_445, @base_438, lv_439, (false ? V.True : V.False));
Call(hit_220, V.Undef, b_435, Add(GetC(o_445, "x", ref _ic[129]), GetC(o_445, "RR", ref _ic[130])), GetC(o_445, "y", ref _ic[131]), Add(GetC(o_445, "x", ref _ic[132]), GetC(o_445, "RR", ref _ic[133])), GetC(o_445, "y", ref _ic[134]), ((V)((r_440 + rt_447))), ((V)(0.55)), o_445, @base_438, lv_439, (false ? V.True : V.False));
if (!(Truthy(GetC(o_445, "front", ref _ic[135])))) {
Call(hit_220, V.Undef, b_435, GetC(o_445, "face", ref _ic[136]), GetC(o_445, "top", ref _ic[137]), Add(GetC(o_445, "face", ref _ic[138]), GetC(o_445, "T", ref _ic[139])), GetC(o_445, "bot", ref _ic[140]), ((V)(r_440)), ((V)(0.5)), o_445, @base_438, lv_439, (true ? V.True : V.False));
}
}
if (Truthy(((GetC(o_445, "scored", ref _ic[141]) is var _t448 && Truthy(_t448) ? _t448 : GetC(b_435, "dead", ref _ic[142])) is var _t449 && Truthy(_t449) ? _t449 : ((V)(res_442))))) {
continue;
}
if ((((Lt(py_441, GetC(o_445, "y", ref _ic[143])) && Ge(GetC(b_435, "y", ref _ic[144]), GetC(o_445, "y", ref _ic[145]))) && GtN(GetC(b_435, "vy", ref _ic[146]), 0D)) && Lt(((V)(System.Math.Abs((ToNum(GetC(b_435, "x", ref _ic[147])) - ToNum(GetC(o_445, "x", ref _ic[148])))))), GetC(o_445, "RR", ref _ic[149])))) {
Set(o_445, "scored", (true ? V.True : V.False));
res_442 = 1D;
if (SEq(GetC(b_435, "lock", ref _ic[150]), GetC(o_445, "i", ref _ic[151]))) {
Set(b_435, "lock", ((V)((-1D))));
}
if (Truthy(lv_439)) {
Call(scored_222, V.Undef, o_445);
}
continue;
}
why_446 = JsStrBuf.Local("");
if ((SEq(GetC(b_435, "lock", ref _ic[152]), GetC(o_445, "i", ref _ic[153])) && Gt(GetC(b_435, "y", ref _ic[154]), Add(GetC(o_445, "y", ref _ic[155]), ((V)(r_440)))))) {
why_446.Set((Truthy(GetC(o_445, "rim", ref _ic[156])) ? "Rimmed out!" : "Off the backboard!"));
} else {
if ((Gt(((V)((ToNum(GetC(b_435, "y", ref _ic[157])) - r_440))), GetC(o_445, "y", ref _ic[158])) && GtN(GetC(b_435, "x", ref _ic[159]), (ToNum(GetC(o_445, "x", ref _ic[160])) - ToNum(GetC(o_445, "RR", ref _ic[161])))))) {
why_446.Set("Too low!");
} else {
if (Gt(((V)((ToNum(GetC(b_435, "x", ref _ic[162])) - r_440))), Add(GetC(o_445, "end", ref _ic[163]), ((V)(2D))))) {
why_446.Set((Truthy(GetC(o_445, "front", ref _ic[166])) ? "Too far!" : (Lt(GetC(b_435, "y", ref _ic[164]), GetC(o_445, "top", ref _ic[165])) ? "Over the backboard!" : "Missed!")));
}
}
}
if (((why_446.Str).Length != 0)) {
res_442 = (-1D);
if (Truthy(lv_439)) {
Call(die_226, V.Undef, o_445, ((V)(why_446.Str)));
}
}
}
}
return ((V)(res_442));
return default;
}, 5, "step", false);
hit_220 = Fn((V _self450, int _argc451, V b_457, V x0_458, V y0_459, V x1_460, V[] _rest452) => {
V cx_468 = default;
V cy_469 = default;
double nx_470 = 0;
double ny_471 = 0;
double d_472 = 0;
double vn_473 = 0;
V y1_461 = default;
V m_462 = default;
V e_463 = default;
V o_464 = default;
V @base_465 = default;
V lv_466 = default;
V board_467 = default;
if (_self450.IsNullish) _self450 = GlobalV;
y1_461 = (_argc451 > 4 ? _rest452[0] : V.Undef);
m_462 = (_argc451 > 5 ? _rest452[1] : V.Undef);
e_463 = (_argc451 > 6 ? _rest452[2] : V.Undef);
o_464 = (_argc451 > 7 ? _rest452[3] : V.Undef);
@base_465 = (_argc451 > 8 ? _rest452[4] : V.Undef);
lv_466 = (_argc451 > 9 ? _rest452[5] : V.Undef);
board_467 = (_argc451 > 10 ? _rest452[6] : V.Undef);
cx_468 = Call(cl_18, V.Undef, GetC(b_457, "x", ref _ic[167]), x0_458, x1_460);
cy_469 = Call(cl_18, V.Undef, GetC(b_457, "y", ref _ic[168]), y0_459, y1_461);
nx_470 = (ToNum(GetC(b_457, "x", ref _ic[169])) - ToNum(cx_468));
ny_471 = (ToNum(GetC(b_457, "y", ref _ic[170])) - ToNum(cy_469));
d_472 = Hypot(nx_470, ny_471);
if (Ge(((V)(d_472)), m_462)) {
return default;
}
if ((d_472 < 0.000001)) {
nx_470 = (-1D);
ny_471 = 0D;
Set(b_457, "x", ((V)((ToNum(x0_458) - ToNum(m_462)))));
} else {
nx_470 = (nx_470 / d_472);
ny_471 = (ny_471 / d_472);
OpSet(b_457, "x", 0, ((V)((nx_470 * (ToNum(m_462) - d_472)))));
OpSet(b_457, "y", 0, ((V)((ny_471 * (ToNum(m_462) - d_472)))));
}
vn_473 = ((ToNum(GetC(b_457, "vx", ref _ic[171])) * nx_470) + (ToNum(GetC(b_457, "vy", ref _ic[172])) * ny_471));
if ((vn_473 >= 0D)) {
return default;
}
OpSet(b_457, "vx", 1, ((V)(((ToNum(Add(((V)(1D)), e_463)) * vn_473) * nx_470))));
OpSet(b_457, "vy", 1, ((V)(((ToNum(Add(((V)(1D)), e_463)) * vn_473) * ny_471))));
if (Truthy((board_467 is var _t474 && !Truthy(_t474) ? _t474 : ((nx_470 < (-0.7)) ? V.True : V.False)))) {
Set(b_457, "free", ((V)(0.55)));
Set(b_457, "vx", ((V)(Max(ToNum(GetC(b_457, "vx", ref _ic[173])), (-75D)))));
}
if (GtN(GetC(b_457, "free", ref _ic[174]), 0D)) {
Set(b_457, "kx", ((V)(0D)));
} else {
Set(b_457, "kx", ((V)((ToNum(GetC(b_457, "vx", ref _ic[175])) - ToNum(@base_465)))));
}
Set(o_464, "touched", (true ? V.True : V.False));
if (Truthy(board_467)) {
Set(o_464, "board", (true ? V.True : V.False));
} else {
Set(o_464, "rim", (true ? V.True : V.False));
}
if (!(Truthy(GetC(o_464, "scored", ref _ic[176])))) {
if (!SEq(GetC(b_457, "lock", ref _ic[177]), GetC(o_464, "i", ref _ic[178]))) {
Set(b_457, "lock", GetC(o_464, "i", ref _ic[179]));
Set(b_457, "lockT", ((V)(0D)));
}
if (Truthy((lv_466 is var _t475 && !Truthy(_t475) ? _t475 : (!(Truthy(GetC(o_464, "broke", ref _ic[180]))) ? V.True : V.False)))) {
Set(o_464, "broke", (true ? V.True : V.False));
Call(breakStreak_221, V.Undef);
}
}
if (Truthy((lv_466 is var _t476 && !Truthy(_t476) ? _t476 : (((-vn_473) > 50D) ? V.True : V.False)))) {
if (Truthy(board_467)) {
InvokeC(SFX_22, "thud", ref _ic[181]);
} else {
InvokeC(SFX_22, "clang", ref _ic[182]);
}
}
return default;
}, 11, "hit", false);
breakStreak_221 = Fn((V _self477, int _argc478, V _a480, V _a481, V _a482, V _a483, V[] _rest479) => {
if (_self477.IsNullish) _self477 = GlobalV;
if ((!(Truthy(smooth_179)) && SEqN(mult_180, 1D))) {
return default;
}
if (GtN(mult_180, 1D)) {
InvokeC(SFX_22, "miss", ref _ic[183]);
InvokeC(ctx_141, "toast", ref _ic[184], ((V)("Double lost")), ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.24))), ((V)("#ffb3c0")));
}
smooth_179 = ((V)(0D));
mult_180 = ((V)(1D));
Call(pill_216, V.Undef);
return default;
}, 0, "breakStreak", false);
scored_222 = Fn((V _self484, int _argc485, V o_491, V _a488, V _a489, V _a490, V[] _rest486) => {
V smoothNow_492 = default;
V sx_493 = default;
double sy_494 = 0;
double got_495 = 0;
if (_self484.IsNullish) _self484 = GlobalV;
Set(o_491, "sway", ((V)(1D)));
PostInc(ref made_181, 1D);
smoothNow_492 = (!(Truthy(GetC(o_491, "touched", ref _ic[185]))) ? V.True : V.False);
sx_493 = Call(X_207, V.Undef, GetC(o_491, "x", ref _ic[186]));
sy_494 = (ToNum(GetC(o_491, "y", ref _ic[187])) * s_146);
if (Truthy(smoothNow_492)) {
double m_496 = 0;
PostInc(ref smooth_179, 1D);
m_496 = H497(ToNum(smooth_179));
if (Gt(((V)(m_496)), mult_180)) {
mult_180 = ((V)(m_496));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis512, int _argc506, V _a508, V _a509, V _a510, V _a511, V[] _rest507) => {
return Invoke(ctx_141, "toast", ((V)("Double coins!")), ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.24))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(250D)));
}
InvokeC(ctx_141, "toast", ref _ic[188], ((V)((GtN(mult_180, 1D) ? "Smooth!" : JsStrBuf.Begin().S("Smooth ").V(smooth_179).S("/3").End()))), sx_493, ((V)((sy_494 - 40D))), ((V)("#9dffb0")));
Invoke(ctx_141, "burst", sx_493, ((V)(sy_494)), ((V)("star")), ((V)(10D)), NewObj(3).Put("v", ((V)(110D))).Put("life", ((V)(0.6))).Put("g", ((V)(160D))).V);
}
got_495 = (COIN_36 * ToNum(mult_180));
coins_178 = Add(coins_178, ((V)(got_495)));
Call(spawnCoins_223, V.Undef, sx_493, ((V)(sy_494)), ((V)(got_495)));
InvokeC(SFX_22, "swish", ref _ic[189]);
Call(G("setTimeout"), V.Undef, GetC(SFX_22, "score", ref _ic[191]), ((V)(80D)));
Call(react_224, V.Undef, ((V)("cheer")), smoothNow_492);
if ((SEqN(GetC(o_491, "k", ref _ic[192]), 1D) && !(Truthy(real_182)))) {
real_182 = ((V)(1D));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis526, int _argc520, V _a522, V _a523, V _a524, V _a525, V[] _rest521) => {
return InvokeC(ctx_141, "toast", ref _ic[194], ((V)("Real-size hoops now!")), ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.4))), ((V)("#ffe36e")));
}, 0, "", true), ((V)(450D)));
}
if (Gt(made_181, bestRun_199)) {
bestRun_199 = made_181;
try {
InvokeC(G("localStorage"), "setItem", ref _ic[195], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())), ((V)(ToStrS(made_181))));
} catch (System.Exception _ex527) {
V e_528 = default;
e_528 = Caught(_ex527);

}
}
if (Truthy(GetC(o_491, "gold", ref _ic[196]))) {
Call(champion_227, V.Undef, o_491);
}
Call(pill_216, V.Undef);
return default;
}, 1, "scored", false);
spawnCoins_223 = Fn((V _self529, int _argc530, V sx_536, V sy_537, V val_538, V _a535, V[] _rest531) => {
V tx_539 = default;
V ty_540 = default;
double n_541 = 0;
V left_542 = default;
if (_self529.IsNullish) _self529 = GlobalV;
{ Tup _t543 = CallT(pillXY_217, V.Undef).Listed();
tx_539 = _t543.Get(0);
ty_540 = _t543.Get(1);
}
n_541 = (GeN(val_538, 4D) ? 3D : 2D);
left_542 = val_538;
{
double i_544 = 0;
i_544 = 0D;
while (true) {
if (!((i_544 < n_541))) break;
V v_546 = default;
V g_547 = default;
v_546 = ((i_544 == (n_541 - 1D)) ? left_542 : ((V)(System.Math.Floor((ToNum(val_538) / n_541)))));
left_542 = ((V)((ToNum(left_542) - ToNum(v_546))));
g_547 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, coinsL_168);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(7D))).Put("fill", ((V)("#ffd84a"))).Put("stroke", ((V)("#e09a14"))).Put("stroke-width", ((V)(1.6))).V, g_547);
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(4.2))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#f2b42a"))).Put("stroke-width", ((V)(1.2))).V, g_547);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", ((V)((-2.2)))).Put("cy", ((V)((-2.6)))).Put("rx", ((V)(2D))).Put("ry", ((V)(1.2))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.6))).V, g_547);
InvokeC(fly_203, "push", ref _ic[197], NewObj(8).Put("g", g_547).Put("sx", Add(sx_536, Call(rand_38, V.Undef, ((V)((-10D))), ((V)(10D))))).Put("sy", Add(sy_537, Call(rand_38, V.Undef, ((V)((-4D))), ((V)(4D))))).Put("tx", tx_539).Put("ty", ty_540).Put("t", ((V)(((-i_544) * 0.08)))).Put("d", ((V)(0.62))).Put("v", v_546).V);
i_544++;
}
}
return default;
}, 3, "spawnCoins", false);
react_224 = Fn((V _self548, int _argc549, V st_555, V big_556, V _a553, V _a554, V[] _rest550) => {
if (_self548.IsNullish) _self548 = GlobalV;
Set(kid_193, "st", st_555);
Set(kid_193, "t", ((V)(0D)));
Set(kid_193, "big", (!(!(Truthy(big_556))) ? V.True : V.False));
return default;
}, 2, "react", false);
finish_225 = Fn((V _self557, int _argc558, V title_564, V sub_565, V delay_566, V _a563, V[] _rest559) => {
if (_self557.IsNullish) _self557 = GlobalV;
settled_202 = (true ? V.True : V.False);
InvokeC(ctx_141, "setScore", ref _ic[198], coins_178);
InvokeC(ctx_141, "finish", ref _ic[199], NewObj(3).Put("title", title_564).Put("sub", sub_565).Put("delay", delay_566).V);
return default;
}, 3, "finish", false);
die_226 = Fn((V _self567, int _argc568, V o_574, V why_575, V _a572, V _a573, V[] _rest569) => {
if (_self567.IsNullish) _self567 = GlobalV;
if (Truthy(dead_184)) {
return default;
}
dead_184 = Set(b_174, "dead", (true ? V.True : V.False));
phase_175 = ((V)("over"));
InvokeC(SFX_22, "miss", ref _ic[200]);
Invoke(ctx_141, "toast", why_575, ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.32))), ((V)("#ffffff")), (true ? V.True : V.False));
Call(react_224, V.Undef, ((V)("sad")));
InvokeC(ctx_141, "hint", ref _ic[201], ((V)("")));
Call(finish_225, V.Undef, why_575, ((V)(JsStrBuf.Begin().V(made_181).S((SEqN(made_181, 1D) ? " hoop" : " hoops")).S(" \u00b7 best run ").V(bestRun_199).End())), ((V)(1900D)));
return default;
}, 2, "die", false);
champion_227 = Fn((V _self576, int _argc577, V o_583, V _a580, V _a581, V _a582, V[] _rest578) => {
if (_self576.IsNullish) _self576 = GlobalV;
won_185 = (true ? V.True : V.False);
Set(b_174, "dead", (true ? V.True : V.False));
phase_175 = ((V)("over"));
crown_198 = (true ? V.True : V.False);
try {
InvokeC(G("localStorage"), "setItem", ref _ic[202], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End())), ((V)("1")));
} catch (System.Exception _ex584) {
V e_585 = default;
e_585 = Caught(_ex584);

}
coins_178 = Add(coins_178, ((V)(999D)));
Call(spawnCoins_223, V.Undef, Call(X_207, V.Undef, GetC(o_583, "x", ref _ic[203])), ((V)((ToNum(GetC(o_583, "y", ref _ic[204])) * s_146))), ((V)(999D)));
{
double i_586 = 0;
i_586 = 0D;
while (true) {
if (!((i_586 < 5D))) break;
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis601, int _argc595, V _a597, V _a598, V _a599, V _a600, V[] _rest596) => {
return Invoke(ctx_141, "burst", ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.85)))) * ToNum(W_144)))), ((V)((ToNum(Call(rand_38, V.Undef, ((V)(0.15)), ((V)(0.45)))) * ToNum(H_145)))), ((V)("confetti")), ((V)(30D)), NewObj(2).Put("v", ((V)(160D))).Put("life", ((V)(1.4))).V);
}, 0, "", true), ((V)((300D + (i_586 * 320D)))));
i_586++;
}
}
Call(react_224, V.Undef, ((V)("champ")));
InvokeC(SFX_22, "win", ref _ic[205]);
Call(G("setTimeout"), V.Undef, GetC(SFX_22, "win", ref _ic[207]), ((V)(700D)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis615, int _argc609, V _a611, V _a612, V _a613, V _a614, V[] _rest610) => {
return Invoke(ctx_141, "toast", ((V)("THE GOLDEN HOOP!")), ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.3))), ((V)("#ffe36e")), (true ? V.True : V.False));
}, 0, "", true), ((V)(200D)));
Call(finish_225, V.Undef, ((V)("Champion!")), ((V)("All 999 hoops! +999 golden coins, and your crown stays on.")), ((V)(3400D)));
return default;
}, 1, "champion", false);
dribble_229 = Fn((V _self616, int _argc617, V dt_623, V _a620, V _a621, V _a622, V[] _rest618) => {
V w_624 = default;
V T1_625 = default;
V T2_626 = default;
V T3_627 = default;
Tup chest_628 = default;
Tup up_629 = default;
if (_self616.IsNullish) _self616 = GlobalV;
if (SEqS(phase_175, "dribble")) {
V top_630 = default;
double bot_631 = 0;
double u_632 = 0;
double d_633 = 0;
top_630 = CallT(rigAt_228, V.Undef, ((V)(0D)), ((V)(60D))).Get(1);
bot_631 = (GROUND_24 - RB_25);
u_632 = ((ToNum(t_187) % 0.5) / 0.5);
d_633 = System.Math.Abs(((2D * u_632) - 1D));
if (Truthy((((LtN(dribU_196, 0.5) && (u_632 >= 0.5)) ? V.True : V.False) is var _t634 && !Truthy(_t634) ? _t634 : live_197))) {
InvokeC(SFX_22, "thud", ref _ic[208]);
}
dribU_196 = ((V)(u_632));
Set(b_174, "y", ((V)((bot_631 - (((bot_631 - ToNum(top_630)) * d_633) * (2D - d_633))))));
Set(b_174, "x", CallT(rigAt_228, V.Undef, ((V)(86D)), ((V)(0D))).Get(0));
OpSet(b_174, "rot", 0, ((V)((ToNum(dt_623) * 2D))));
return default;
}
w_624 = wind_194;
{ V _t635 = WIND_37;
{ V _t636 = ListOf(_t635);
{ V _t637 = GetIdx(_t636, 0D);
T1_625 = _t637; }
{ V _t638 = GetIdx(_t636, 1D);
T2_626 = _t638; }
{ V _t639 = GetIdx(_t636, 2D);
T3_627 = _t639; }
} }
chest_628 = CallT(rigAt_228, V.Undef, ((V)(50D)), ((V)(70D)));
up_629 = CallT(rigAt_228, V.Undef, ((V)(50D)), ((V)(14D)));
OpSet(w_624, "t", 0, dt_623);
if (Lt(GetC(w_624, "t", ref _ic[209]), T1_625)) {
V p_640 = default;
p_640 = Call(SM_20, V.Undef, ((V)((ToNum(GetC(w_624, "t", ref _ic[210])) / ToNum(T1_625)))));
Set(b_174, "x", Call(lerp_19, V.Undef, GetC(w_624, "x", ref _ic[211]), chest_628.Get(0), p_640));
Set(b_174, "y", Call(lerp_19, V.Undef, GetC(w_624, "y", ref _ic[212]), chest_628.Get(1), p_640));
} else {
if (Lt(GetC(w_624, "t", ref _ic[213]), T2_626)) {
Set(b_174, "x", chest_628.Get(0));
Set(b_174, "y", Add(chest_628.Get(1), ((V)((2D * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(GetC(w_624, "t", ref _ic[214])) - ToNum(T1_625)) / (ToNum(T2_626) - ToNum(T1_625))))))))))));
} else {
double p_641 = 0;
p_641 = Pow(Min(1D, ((ToNum(GetC(w_624, "t", ref _ic[215])) - ToNum(T2_626)) / (ToNum(T3_627) - ToNum(T2_626)))), 1.6);
Set(b_174, "x", Add(chest_628.Get(0), ((V)((14D * p_641)))));
Set(b_174, "y", Call(lerp_19, V.Undef, Add(chest_628.Get(1), ((V)(2D))), up_629.Get(1), ((V)(p_641))));
}
}
OpSet(b_174, "rot", 0, ((V)((ToNum(dt_623) * 1.5))));
if (Ge(GetC(w_624, "t", ref _ic[216]), T3_627)) {
Set(b_174, "vy", ((V)((-System.Math.Sqrt(((2D * GRAV_31) * Max(1D, (ToNum(GetC(b_174, "y", ref _ic[217])) - 150D))))))));
Set(b_174, "kx", ((V)(0D)));
Set(b_174, "vx", spd_195);
phase_175 = ((V)("throw"));
Set(kid_193, "st", ((V)("throw")));
Set(kid_193, "t", ((V)(0D)));
InvokeC(SFX_22, "whoosh", ref _ic[218]);
InvokeC(ctx_141, "hint", ref _ic[219], ((V)("Tap to bounce it \u00b7 drop it DOWN through the hoop")));
}
return default;
}, 1, "dribble", false);
updKid_231 = Fn((V _self642, int _argc643, V dt_649, V _a646, V _a647, V _a648, V[] _rest644) => {
V k_650 = default;
V o_651 = default;
if (_self642.IsNullish) _self642 = GlobalV;
k_650 = kid_193;
OpSet(k_650, "t", 0, dt_649);
o_651 = Call(target_206, V.Undef);
if ((SEqS(GetC(k_650, "st", ref _ic[220]), "throw") && GtN(GetC(k_650, "t", ref _ic[221]), 0.45))) {
Set(k_650, "st", ((V)("run")));
Set(k_650, "t", ((V)(0D)));
}
if ((SEqS(GetC(k_650, "st", ref _ic[222]), "cheer") && GtN(GetC(k_650, "t", ref _ic[223]), 0.75))) {
Set(k_650, "st", ((V)("run")));
Set(k_650, "t", ((V)(0D)));
}
Set(k_650, "run", ((V)(0D)));
if (Truthy((((SEqS(GetC(k_650, "st", ref _ic[224]), "run") || SEqS(GetC(k_650, "st", ref _ic[225]), "watch")) ? V.True : V.False) is var _t652 && !Truthy(_t652) ? _t652 : o_651))) {
double dx_653 = 0;
dx_653 = (ToNum(Call(spotX_230, V.Undef, o_651)) - ToNum(GetC(k_650, "x", ref _ic[226])));
if ((System.Math.Abs(dx_653) > 3D)) {
double v_654 = 0;
if (SEqS(GetC(k_650, "st", ref _ic[227]), "watch")) {
Set(k_650, "st", ((V)("run")));
Set(k_650, "t", ((V)(0D)));
}
v_654 = Min(330D, (60D + (System.Math.Abs(dx_653) * 4D)));
OpSet(k_650, "x", 0, ((V)((Sign(dx_653) * Min(System.Math.Abs(dx_653), (v_654 * ToNum(dt_649)))))));
Set(k_650, "dir", ((V)(Sign(dx_653))));
OpSet(k_650, "ph", 0, ((V)((ToNum(dt_649) * 15D))));
Set(k_650, "hop", ((V)((System.Math.Abs(FdLibm.Sin(ToNum(GetC(k_650, "ph", ref _ic[228])))) * 7D))));
Set(k_650, "run", ((V)(Min(1D, (v_654 / 200D)))));
} else {
Set(k_650, "st", ((V)("watch")));
Set(k_650, "hop", ((V)(Max(0D, (ToNum(GetC(k_650, "hop", ref _ic[229])) - (ToNum(dt_649) * 60D))))));
}
}
if (SEqS(GetC(k_650, "st", ref _ic[230]), "cheer")) {
Set(k_650, "hop", ((V)((Max(0D, FdLibm.Sin((System.Math.PI * Min(1D, (ToNum(GetC(k_650, "t", ref _ic[231])) / 0.45))))) * (Truthy(GetC(k_650, "big", ref _ic[232])) ? 22D : 13D)))));
}
if (SEqS(GetC(k_650, "st", ref _ic[233]), "champ")) {
Set(k_650, "hop", ((V)((System.Math.Abs(FdLibm.Sin((ToNum(GetC(k_650, "t", ref _ic[234])) * 6D))) * 12D))));
}
if ((((SEqS(GetC(k_650, "st", ref _ic[235]), "sad") || SEqS(GetC(k_650, "st", ref _ic[236]), "dribble")) || SEqS(GetC(k_650, "st", ref _ic[237]), "windup")) || SEqS(GetC(k_650, "st", ref _ic[238]), "throw"))) {
Set(k_650, "hop", ((V)(Max(0D, (ToNum(GetC(k_650, "hop", ref _ic[239])) - (ToNum(dt_649) * 60D))))));
}
return default;
}, 1, "updKid", false);
poseKid_232 = Fn((V _self655, int _argc656, V dt_662, V _a659, V _a660, V _a661, V[] _rest657) => {
V k_663 = default;
V st_664 = default;
V tt_665 = default;
V T1_666 = default;
V T2_667 = default;
V T3_668 = default;
V E_669 = default;
double dx_670 = 0;
double dy_671 = 0;
double el_672 = 0;
V yaw_673 = default;
if (_self655.IsNullish) _self655 = GlobalV;
k_663 = kid_193;
st_664 = GetC(k_663, "st", ref _ic[240]);
tt_665 = GetC(k_663, "t", ref _ic[241]);
{ V _t674 = WIND_37;
{ V _t675 = ListOf(_t674);
{ V _t676 = GetIdx(_t675, 0D);
T1_666 = _t676; }
{ V _t677 = GetIdx(_t675, 1D);
T2_667 = _t677; }
{ V _t678 = GetIdx(_t675, 2D);
T3_668 = _t678; }
} }
E_669 = NewObj(6).Put("armL", ((V)(40D))).Put("armR", ((V)(40D))).Put("lift", ((V)(0D))).Put("sq", ((V)(0D))).Put("tilt", ((V)(0D))).Put("lean", ((V)(0D))).V;
dx_670 = (ToNum(GetC(b_174, "x", ref _ic[242])) - ToNum(GetC(k_663, "x", ref _ic[243])));
dy_671 = (((GROUND_24 - ToNum(GetC(k_663, "hop", ref _ic[244]))) - (46D * RU_34)) - ToNum(GetC(b_174, "y", ref _ic[245])));
el_672 = FdLibm.Atan2(dy_671, Max(24D, System.Math.Abs(dx_670)));
Set(E_669, "pitch", Call(cl_18, V.Undef, ((V)((el_672 / 0.42))), ((V)((-0.35))), ((V)(1.8))));
Set(E_669, "ly", ((V)((-ToNum(Call(cl_18, V.Undef, ((V)((el_672 / 0.8))), ((V)((-0.7))), ((V)(1D))))))));
Set(E_669, "lx", Call(cl_18, V.Undef, ((V)((dx_670 / 90D))), ((V)((-1D))), ((V)(1D))));
yaw_673 = Call(cl_18, V.Undef, ((V)((10D + (dx_670 / 5D)))), ((V)((-24D))), ((V)(34D)));
if (SEqS(st_664, "dribble")) {
double u_679 = 0;
double d_680 = 0;
u_679 = ((ToNum(t_187) % 0.5) / 0.5);
d_680 = System.Math.Abs(((2D * u_679) - 1D));
Set(E_669, "armR", Call(lerp_19, V.Undef, ((V)(14D)), ((V)(62D)), ((V)((d_680 * d_680)))));
Set(E_669, "armL", ((V)(32D)));
Set(E_669, "sq", ((V)((0.03 * FdLibm.Sin(((ToNum(t_187) * System.Math.PI) * 4D))))));
Set(E_669, "pitch", ((V)((-0.3))));
Set(E_669, "ly", ((V)(0.5)));
yaw_673 = ((V)(16D));
} else {
if (SEqS(st_664, "windup")) {
V wt_681 = default;
wt_681 = (Truthy(wind_194) ? GetC(wind_194, "t", ref _ic[246]) : ((V)(0D)));
yaw_673 = ((V)(6D));
if (Lt(wt_681, T1_666)) {
V a_682 = default;
a_682 = Call(SM_20, V.Undef, ((V)((ToNum(wt_681) / ToNum(T1_666)))));
Set(E_669, "armL", Call(lerp_19, V.Undef, ((V)(32D)), ((V)(112D)), a_682));
Set(E_669, "armR", Call(lerp_19, V.Undef, ((V)(40D)), ((V)(112D)), a_682));
Set(E_669, "sq", ((V)((0.08 * ToNum(a_682)))));
} else {
if (Lt(wt_681, T2_667)) {
Set(E_669, "armL", Set(E_669, "armR", ((V)(112D))));
Set(E_669, "sq", ((V)((0.08 + (0.08 * ToNum(Call(SM_20, V.Undef, ((V)(((ToNum(wt_681) - ToNum(T1_666)) / (ToNum(T2_667) - ToNum(T1_666))))))))))));
Set(E_669, "pitch", ((V)((-0.2))));
Set(E_669, "ly", ((V)(0.4)));
} else {
double c_683 = 0;
c_683 = Min(1D, ((ToNum(wt_681) - ToNum(T2_667)) / (ToNum(T3_668) - ToNum(T2_667))));
Set(E_669, "armL", Set(E_669, "armR", Call(lerp_19, V.Undef, ((V)(112D)), ((V)(172D)), ((V)(c_683)))));
Set(E_669, "sq", Call(lerp_19, V.Undef, ((V)(0.16)), ((V)((-0.12))), ((V)(c_683))));
Set(E_669, "lean", ((V)((6D * c_683))));
Set(E_669, "lift", ((V)((4D * c_683))));
Set(E_669, "pitch", Call(lerp_19, V.Undef, ((V)((-0.2))), ((V)(1.3)), ((V)(c_683))));
Set(E_669, "ly", Call(lerp_19, V.Undef, ((V)(0.4)), ((V)((-1D))), ((V)(c_683))));
}
}
} else {
if (SEqS(st_664, "throw")) {
V a_684 = default;
V d_685 = default;
a_684 = Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_665) / 0.12)))));
d_685 = Call(SM_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(tt_665) - 0.16) / 0.28))), ((V)(0D)), ((V)(1D))));
Set(E_669, "armL", Set(E_669, "armR", Call(lerp_19, V.Undef, Call(lerp_19, V.Undef, ((V)(172D)), ((V)(150D)), a_684), ((V)(40D)), d_685)));
Set(E_669, "sq", ((V)((((-0.12) * (1D - (ToNum(a_684) * 0.6))) * (1D - ToNum(d_685))))));
yaw_673 = ((V)(6D));
} else {
if (SEqS(st_664, "run")) {
yaw_673 = ((V)((72D * ToNum(GetC(k_663, "dir", ref _ic[247])))));
Set(E_669, "sq", ((V)((LtN(GetC(k_663, "hop", ref _ic[248]), 1.5) ? 0.06 : (-0.03)))));
Set(E_669, "armL", ((V)((40D + (FdLibm.Sin(ToNum(GetC(k_663, "ph", ref _ic[249]))) * 30D)))));
Set(E_669, "armR", ((V)((40D - (FdLibm.Sin(ToNum(GetC(k_663, "ph", ref _ic[250]))) * 30D)))));
} else {
if (SEqS(st_664, "watch")) {
V o_686 = default;
V near_687 = default;
o_686 = Call(target_206, V.Undef);
near_687 = (((o_686 is var _t688 && !Truthy(_t688) ? _t688 : (Lt(((V)(System.Math.Abs((ToNum(GetC(b_174, "x", ref _ic[251])) - ToNum(GetC(o_686, "x", ref _ic[252])))))), Add(GetC(o_686, "RR", ref _ic[253]), ((V)(40D)))) ? V.True : V.False)) is var _t689 && !Truthy(_t689) ? _t689 : (GtN(GetC(b_174, "y", ref _ic[254]), (ToNum(GetC(o_686, "y", ref _ic[255])) - 60D)) ? V.True : V.False)) is var _t690 && !Truthy(_t690) ? _t690 : (Lt(GetC(b_174, "y", ref _ic[256]), Add(GetC(o_686, "y", ref _ic[257]), ((V)(10D)))) ? V.True : V.False));
if (Truthy((near_687 is var _t691 && !Truthy(_t691) ? _t691 : (!(Truthy(dead_184)) ? V.True : V.False)))) {
Object_assign(E_669, NewObj(4).Put("armL", ((V)(118D))).Put("armR", ((V)(118D))).Put("wide", ((V)(1D))).Put("open", ((V)(0.35))).V);
}
} else {
if ((SEqS(st_664, "cheer") || SEqS(st_664, "champ"))) {
double wv_692 = 0;
wv_692 = (FdLibm.Sin((ToNum(t_187) * 20D)) * 14D);
Object_assign(E_669, NewObj(9).Put("armL", ((V)((150D + wv_692)))).Put("armR", ((V)((150D - wv_692)))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("blush", ((V)(0.6))).Put("pitch", ((V)(0.4))).Put("ly", ((V)(0D))).Put("lx", ((V)(0D))).V);
yaw_673 = ((V)(0D));
if (Truthy(((SEqS(st_664, "cheer") ? V.True : V.False) is var _t693 && !Truthy(_t693) ? _t693 : GetC(k_663, "big", ref _ic[258])))) {
yaw_673 = ((V)((360D * ToNum(Call(SM_20, V.Undef, ((V)(Min(1D, (ToNum(tt_665) / 0.5)))))))));
}
if (SEqS(st_664, "champ")) {
double f_694 = 0;
f_694 = ((ToNum(tt_665) % 1.2) / 0.6);
yaw_673 = ((V)(((f_694 < 1D) ? (360D * ToNum(Call(SM_20, V.Undef, ((V)(f_694))))) : 0D)));
}
} else {
if (SEqS(st_664, "sad")) {
double w_695 = 0;
w_695 = FdLibm.Sin((((ToNum(tt_665) * System.Math.PI) * 2D) / 2.4));
Object_assign(E_669, NewObj(12).Put("sq", ((V)(0.14))).Put("pitch", ((V)((-0.55)))).Put("ly", ((V)(0.55))).Put("lx", ((V)(0D))).Put("frown", ((V)(1D))).Put("teary", ((V)(0.7))).Put("earL", ((V)((-18D)))).Put("earR", ((V)((-18D)))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("lean", ((V)((2.4 * w_695)))).Put("tilt", ((V)((3D * w_695)))).V);
yaw_673 = ((V)(0D));
}
}
}
}
}
}
}
InvokeC(me_172, "pose", ref _ic[259], E_669);
if (Truthy(GetC(k_663, "run", ref _ic[260]))) {
InvokeC(me_172, "walk", ref _ic[262], ((V)((ToNum(dt_662) * 1000D))), GetC(k_663, "run", ref _ic[261]), ((V)(0D)));
}
InvokeC(me_172, "yaw", ref _ic[263], yaw_673);
return default;
}, 1, "poseKid", false);
view_233 = Fn((V _self696, int _argc697, V dt_703, V _a700, V _a701, V _a702, V[] _rest698) => {
V lo_704 = default;
V inside_705 = default;
V slot_706 = default;
V kq_707 = default;
double sq_708 = 0;
V bx_709 = default;
V by_710 = default;
V sc_711 = default;
V hg_712 = default;
JsStrBuf d_713 = null;
V kx_714 = default;
double ky_715 = 0;
if (_self696.IsNullish) _self696 = GlobalV;
{
foreach (V _k716 in new JsIter(rows_152)) {
V w_717 = default;
w_717 = _k716;
InvokeC(YG_16, "set", ref _ic[269], GetC(w_717, "g", ref _ic[264]), ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, ((V)(((-ToNum(Add(((V)((((ToNum(cam_176) * s_146) * ToNum(GetC(w_717, "k", ref _ic[265]))) % ToNum(GetC(w_717, "tw", ref _ic[266]))))), GetC(w_717, "tw", ref _ic[267])))) % ToNum(GetC(w_717, "tw", ref _ic[268]))))))).S(" 0)").End())));
}
}
{
foreach (V _k718 in new JsIter(hoops_177)) {
V o_719 = default;
o_719 = _k718;
V tr_720 = default;
tr_720 = ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, Call(X_207, V.Undef, GetC(o_719, "x", ref _ic[270])))).S(" 0) scale(").V(Call(r2_21, V.Undef, ((V)(s_146)))).S(")").End()));
InvokeC(YG_16, "set", ref _ic[272], GetC(o_719, "gB", ref _ic[271]), ((V)("transform")), tr_720);
InvokeC(YG_16, "set", ref _ic[274], GetC(o_719, "gF", ref _ic[273]), ((V)("transform")), tr_720);
if (!SEq(GetC(o_719, "sway", ref _ic[275]), GetC(o_719, "netSw", ref _ic[276]))) {
Set(o_719, "netSw", GetC(o_719, "sway", ref _ic[277]));
InvokeC(GetC(o_719, "net", ref _ic[278]), "setAttribute", ref _ic[279], ((V)("d")), Call(netD_214, V.Undef, o_719));
}
}
}
lo_704 = (((GeN(GetC(b_174, "lock", ref _ic[280]), 0D) && !(Truthy(dead_184))) ? V.True : V.False) is var _t729 && !Truthy(_t729) ? _t729 : InvokeC(hoops_177, "find", ref _ic[283], Fn((V _arrowThis728, int _argc721, V o_727, V _a724, V _a725, V _a726, V[] _rest722) => {
return (SEq(GetC(o_727, "i", ref _ic[281]), GetC(b_174, "lock", ref _ic[282])) ? V.True : V.False);
}, 1, "", true)));
if (Truthy(lo_704)) {
InvokeC(YG_16, "set", ref _ic[285], glow_160, ((V)("cx")), Call(r2_21, V.Undef, Call(X_207, V.Undef, GetC(lo_704, "x", ref _ic[284]))));
InvokeC(YG_16, "set", ref _ic[287], glow_160, ((V)("cy")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_704, "y", ref _ic[286])) * s_146)))));
InvokeC(YG_16, "set", ref _ic[289], glow_160, ((V)("rx")), Call(r2_21, V.Undef, ((V)((ToNum(GetC(lo_704, "RR", ref _ic[288])) * s_146)))));
InvokeC(YG_16, "set", ref _ic[291], glow_160, ((V)("ry")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_704, "RR", ref _ic[290])) * s_146) * 0.24)))));
InvokeC(YG_16, "set", ref _ic[293], glow_160, ((V)("stroke-width")), Call(r2_21, V.Undef, ((V)(((ToNum(GetC(lo_704, "RR", ref _ic[292])) * s_146) * 0.34)))));
InvokeC(YG_16, "set", ref _ic[294], glow_160, ((V)("stroke")), ((V)((((ToNum(t_187) - ToNum(denyT_191)) < 0.25) ? "#ff5a78" : "#ffd84a"))));
InvokeC(YG_16, "set", ref _ic[295], glow_160, ((V)("opacity")), ((V)(0.75)));
} else {
InvokeC(YG_16, "set", ref _ic[296], glow_160, ((V)("opacity")), ((V)(0D)));
}
inside_705 = InvokeC(hoops_177, "some", ref _ic[305], Fn((V _arrowThis737, int _argc730, V o_736, V _a733, V _a734, V _a735, V[] _rest731) => {
return (((Lt(((V)(System.Math.Abs((ToNum(GetC(b_174, "x", ref _ic[297])) - ToNum(GetC(o_736, "x", ref _ic[298])))))), GetC(o_736, "RR", ref _ic[299])) && GtN(GetC(b_174, "y", ref _ic[300]), (ToNum(GetC(o_736, "y", ref _ic[301])) - RB_25))) && Lt(GetC(b_174, "y", ref _ic[302]), Add(GetC(o_736, "y", ref _ic[303]), ((V)((ToNum(GetC(o_736, "RR", ref _ic[304])) * 1.2)))))) ? V.True : V.False);
}, 1, "", true));
slot_706 = (Truthy(inside_705) ? slotA_164 : slotB_166);
if (!SEq(ballIn_200, slot_706)) {
ballIn_200 = slot_706;
InvokeC(slot_706, "appendChild", ref _ic[306], ballB_169);
InvokeC(slot_706, "appendChild", ref _ic[307], ballS_170);
}
kq_707 = Call(cl_18, V.Undef, ((V)(((ToNum(t_187) - ToNum(flapT_190)) / 0.18))), ((V)(0D)), ((V)(1D)));
sq_708 = (1D + (0.16 * FdLibm.Sin((ToNum(kq_707) * System.Math.PI))));
bx_709 = Call(r2_21, V.Undef, Call(X_207, V.Undef, GetC(b_174, "x", ref _ic[308])));
by_710 = Call(r2_21, V.Undef, ((V)((ToNum(GetC(b_174, "y", ref _ic[309])) * s_146))));
sc_711 = ((V)(JsStrBuf.Begin().S(" scale(").V(Call(r2_21, V.Undef, ((V)((1D / System.Math.Sqrt(sq_708)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(sq_708)))).S(")").End()));
InvokeC(YG_16, "set", ref _ic[310], ballB_169, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_709).S(" ").V(by_710).S(")").V(sc_711).End())));
InvokeC(YG_16, "set", ref _ic[312], ballS_170, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(bx_709).S(" ").V(by_710).S(")").V(sc_711).S(" rotate(").N(Round(((ToNum(GetC(b_174, "rot", ref _ic[311])) * 57.3) % 360D))).S(")").End())));
hg_712 = Call(cl_18, V.Undef, ((V)((1D - (((GROUND_24 - RB_25) - ToNum(GetC(b_174, "y", ref _ic[313]))) / 160D)))), ((V)(0.25)), ((V)(1D)));
InvokeC(YG_16, "set", ref _ic[314], shB_162, ((V)("cx")), bx_709);
InvokeC(YG_16, "set", ref _ic[315], shB_162, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_146) + 2D)))));
InvokeC(YG_16, "set", ref _ic[316], shB_162, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((RB_25 * s_146) * ToNum(hg_712))))));
InvokeC(YG_16, "set", ref _ic[317], shB_162, ((V)("opacity")), Call(r2_21, V.Undef, ((V)((0.2 * ToNum(hg_712))))));
d_713 = new JsStrBuf("");
if (((SEqS(phase_175, "play") || SEqS(phase_175, "throw")) || SEqS(phase_175, "over"))) {
InvokeC(trail_188, "forEach", ref _ic[319], Fn((V _arrowThis750, int _argc738, V _a740, V i_744, V _a742, V _a743, V[] _rest739) => {
V r_751 = default;
V x_747 = default;
V y_749 = default;
{ V _t745 = ListOf(_a740);
{ V _t746 = GetIdx(_t745, 0D);
x_747 = _t746; }
{ V _t748 = GetIdx(_t745, 1D);
y_749 = _t748; }
}
r_751 = Call(r2_21, V.Undef, ((V)((0.8 + ((1.6 * ToNum(i_744)) / ToNum(GetC(trail_188, "length", ref _ic[318])))))));
d_713.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(Call(X_207, V.Undef, x_747)) - ToNum(r_751)))))).S(" ").V(Call(r2_21, V.Undef, ((V)((ToNum(y_749) * s_146))))).S("a").V(r_751).S(" ").V(r_751).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)((2D * ToNum(r_751)))))).S(" 0a").V(r_751).S(" ").V(r_751).S(" 0 1 0 ").V(Call(r2_21, V.Undef, ((V)(((-2D) * ToNum(r_751)))))).S(" 0");
return default;
}, 2, "", true));
}
InvokeC(YG_16, "set", ref _ic[320], trailP_163, ((V)("d")), (((V)(d_713.Str)) is var _t752 && Truthy(_t752) ? _t752 : ((V)("M0 0"))));
kx_714 = Call(X_207, V.Undef, GetC(kid_193, "x", ref _ic[321]));
ky_715 = ((GROUND_24 - ToNum(GetC(kid_193, "hop", ref _ic[322]))) * s_146);
InvokeC(me_172, "set", ref _ic[323], kx_714, ((V)(ky_715)), ((V)(((100D * RU_34) * s_146))));
Call(poseKid_232, V.Undef, dt_703);
InvokeC(YG_16, "set", ref _ic[324], shK_161, ((V)("cx")), Call(r2_21, V.Undef, kx_714));
InvokeC(YG_16, "set", ref _ic[325], shK_161, ((V)("cy")), Call(r2_21, V.Undef, ((V)(((GROUND_24 * s_146) + 1D)))));
InvokeC(YG_16, "set", ref _ic[327], shK_161, ((V)("rx")), Call(r2_21, V.Undef, ((V)(((21D * s_146) * (1D - (ToNum(GetC(kid_193, "hop", ref _ic[326])) / 60D)))))));
if (Truthy((crown_198 is var _t753 && Truthy(_t753) ? _t753 : (SEqS(GetC(kid_193, "st", ref _ic[328]), "champ") ? V.True : V.False)))) {
V tw_754 = default;
double sz_755 = 0;
V cx_756 = default;
double cy_757 = 0;
tw_754 = (GetC(me_172, "I", ref _ic[329]) is var _t758 && !Truthy(_t758) ? _t758 : GetC(GetC(me_172, "I", ref _ic[330]), "topW", ref _ic[331]));
sz_755 = ((100D * RU_34) * s_146);
cx_756 = (Truthy(tw_754) ? ((V)(((ToNum(kx_714) - (sz_755 / 2D)) + ((ToNum(GetIdx(tw_754, 0D)) / 100D) * sz_755)))) : kx_714);
cy_757 = (Truthy(tw_754) ? ((ky_715 - (sz_755 * 0.93)) + ((ToNum(GetIdx(tw_754, 1D)) / 100D) * sz_755)) : (ky_715 - (sz_755 * 0.62)));
InvokeC(YG_16, "set", ref _ic[332], crownG_167, ((V)("visibility")), ((V)("visible")));
InvokeC(YG_16, "set", ref _ic[333], crownG_167, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, cx_756)).S(" ").V(Call(r2_21, V.Undef, ((V)((cy_757 + 4D))))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((s_146 * 0.8))))).S(")").End())));
} else {
InvokeC(YG_16, "set", ref _ic[334], crownG_167, ((V)("visibility")), ((V)("hidden")));
}
{
double i_759 = 0;
i_759 = (ToNum(GetC(fly_203, "length", ref _ic[335])) - 1D);
while (true) {
if (!((i_759 >= 0D))) break;
V p_761 = default;
V q_762 = default;
V x_763 = default;
double y_764 = 0;
double k_765 = 0;
double w_766 = 0;
p_761 = GetIdx(fly_203, i_759);
OpSet(p_761, "t", 0, dt_703);
if (LtN(GetC(p_761, "t", ref _ic[336]), 0D)) {
InvokeC(GetC(p_761, "g", ref _ic[337]), "setAttribute", ref _ic[338], ((V)("visibility")), ((V)("hidden")));
goto _cont760;
}
if (Ge(GetC(p_761, "t", ref _ic[339]), GetC(p_761, "d", ref _ic[340]))) {
InvokeC(GetC(p_761, "g", ref _ic[341]), "remove", ref _ic[342]);
InvokeC(fly_203, "splice", ref _ic[343], ((V)(i_759)), ((V)(1D)));
if (!(Truthy(settled_202))) {
InvokeC(ctx_141, "add", ref _ic[345], GetC(p_761, "v", ref _ic[344]));
}
InvokeC(SFX_22, "pop", ref _ic[346]);
goto _cont760;
}
q_762 = InvokeC(GetC(YG_16, "ease", ref _ic[349]), "io", ref _ic[350], ((V)((ToNum(GetC(p_761, "t", ref _ic[347])) / ToNum(GetC(p_761, "d", ref _ic[348]))))));
x_763 = Call(lerp_19, V.Undef, GetC(p_761, "sx", ref _ic[351]), GetC(p_761, "tx", ref _ic[352]), q_762);
y_764 = (ToNum(Call(lerp_19, V.Undef, GetC(p_761, "sy", ref _ic[353]), GetC(p_761, "ty", ref _ic[354]), q_762)) - (FdLibm.Sin((System.Math.PI * ToNum(q_762))) * 70D));
k_765 = (1D + (0.25 * FdLibm.Sin((System.Math.PI * ToNum(q_762)))));
w_766 = FdLibm.Cos((ToNum(GetC(p_761, "t", ref _ic[355])) * 14D));
InvokeC(GetC(p_761, "g", ref _ic[356]), "setAttribute", ref _ic[357], ((V)("visibility")), ((V)("visible")));
InvokeC(GetC(p_761, "g", ref _ic[358]), "setAttribute", ref _ic[359], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_21, V.Undef, x_763)).S(" ").V(Call(r2_21, V.Undef, ((V)(y_764)))).S(") scale(").V(Call(r2_21, V.Undef, ((V)((k_765 * Max(0.15, System.Math.Abs(w_766))))))).S(" ").V(Call(r2_21, V.Undef, ((V)(k_765)))).S(")").End())));
_cont760: ;
i_759--;
}
}
return default;
}, 1, "view", false);
reset_234 = Fn((V _self767, int _argc768, V _a770, V _a771, V _a772, V _a773, V[] _rest769) => {
if (_self767.IsNullish) _self767 = GlobalV;
if (Truthy(hoops_177)) {
InvokeC(hoops_177, "forEach", ref _ic[360], dropHoop_215);
}
InvokeC(fly_203, "forEach", ref _ic[363], Fn((V _arrowThis781, int _argc774, V p_780, V _a777, V _a778, V _a779, V[] _rest775) => {
return InvokeC(GetC(p_780, "g", ref _ic[361]), "remove", ref _ic[362]);
}, 1, "", true));
fly_203 = Arr();
b_174 = NewObj(10).Put("x", ((V)((KX_33 + 36D)))).Put("y", ((V)((GROUND_24 - 32D)))).Put("vy", ((V)(0D))).Put("kx", ((V)(0D))).Put("vx", ((V)(0D))).Put("rot", ((V)(0D))).Put("free", ((V)(0D))).Put("lock", ((V)((-1D)))).Put("lockT", ((V)(0D))).Put("dead", (false ? V.True : V.False)).V;
phase_175 = ((V)("dribble"));
hoops_177 = Arr();
coins_178 = ((V)(0D));
smooth_179 = ((V)(0D));
mult_180 = ((V)(1D));
made_181 = ((V)(0D));
real_182 = ((V)((GeN(start0_173, REAL_28) ? 1D : 0D)));
facing_183 = ((V)((GeN(start0_173, FACE_29) ? 1D : 0D)));
dead_184 = (false ? V.True : V.False);
won_185 = (false ? V.True : V.False);
tapped_186 = (false ? V.True : V.False);
settled_202 = (false ? V.True : V.False);
t_187 = ((V)(0D));
trail_188 = Arr();
trailT_189 = ((V)(0D));
flapT_190 = ((V)((-9D)));
denyT_191 = ((V)((-9D)));
told_192 = ((V)((-1D)));
dribU_196 = ((V)(0D));
wind_194 = V.Null;
kid_193 = NewObj(8).Put("x", ((V)(KX_33))).Put("hop", ((V)(0D))).Put("st", ((V)("dribble"))).Put("t", ((V)(0D))).Put("ph", ((V)(0D))).Put("big", (false ? V.True : V.False)).Put("dir", ((V)(1D))).Put("run", ((V)(0D))).V;
InvokeC(hoops_177, "push", ref _ic[364], Call(nextHoop_209, V.Undef, V.Null));
{
double i_782 = 0;
i_782 = 0D;
while (true) {
if (!((i_782 < 3D))) break;
Call(more_210, V.Undef);
i_782++;
}
}
spd_195 = Call(speedFor_218, V.Undef, GetIdx(hoops_177, 0D));
cam_176 = ((V)(((KX_33 + 14D) - (LW_147 * LEAD_148))));
ballIn_200 = V.Null;
Call(view_233, V.Undef, ((V)(0D)));
return default;
}, 0, "reset", false);
down_235 = Fn((V _self784, int _argc785, V _a787, V _a788, V _a789, V _a790, V[] _rest786) => {
if (_self784.IsNullish) _self784 = GlobalV;
if (Truthy((((!(Truthy(GetC(ctx_141, "playing", ref _ic[365]))) ? V.True : V.False) is var _t791 && Truthy(_t791) ? _t791 : dead_184) is var _t792 && Truthy(_t792) ? _t792 : won_185))) {
return default;
}
if (SEqS(phase_175, "dribble")) {
phase_175 = ((V)("windup"));
Set(kid_193, "st", ((V)("windup")));
Set(kid_193, "t", ((V)(0D)));
wind_194 = NewObj(3).Put("x", GetC(b_174, "x", ref _ic[366])).Put("y", GetC(b_174, "y", ref _ic[367])).Put("t", ((V)(0D))).V;
return default;
}
if (!SEqS(phase_175, "play")) {
return default;
}
if (GeN(GetC(b_174, "lock", ref _ic[368]), 0D)) {
denyT_191 = t_187;
if (!SEq(told_192, GetC(b_174, "lock", ref _ic[369]))) {
told_192 = GetC(b_174, "lock", ref _ic[370]);
InvokeC(ctx_141, "toast", ref _ic[373], ((V)("It's up to the bounce!")), Call(cl_18, V.Undef, Call(X_207, V.Undef, GetC(b_174, "x", ref _ic[371])), ((V)(120D)), ((V)((ToNum(W_144) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_174, "y", ref _ic[372])) - 40D) * s_146))), ((V)(70D)), ((V)((ToNum(H_145) - 60D)))), ((V)("#ffffff")));
}
return default;
}
if (!(Truthy(tapped_186))) {
InvokeC(ctx_141, "hint", ref _ic[374], ((V)("")));
}
tapped_186 = (true ? V.True : V.False);
Set(b_174, "vy", ((V)((-KICK_32))));
flapT_190 = t_187;
InvokeC(SFX_22, "tap", ref _ic[375]);
return default;
}, 0, "down", false);
{ V _t793 = ctx_141;
if (_t793.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t793));
{ V _t794 = Get(_t793, "bg");
bg_142 = _t794; }
{ V _t795 = Get(_t793, "fg");
fg_143 = _t795; }
{ V _t796 = Get(_t793, "W");
W_144 = _t796; }
{ V _t797 = Get(_t793, "H");
H_145 = _t797; } }
s_146 = (ToNum(H_145) / 300D);
LW_147 = (ToNum(W_144) / s_146);
LEAD_148 = 0.24;
HZ_149 = 236D;
CY_150 = 312D;
df_151 = Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_142);
Set(df_151, "innerHTML", ((V)(string.Concat("<linearGradient id=\"dkGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3a6\"/><stop offset=\"1\" stop-color=\"#ffc21a\"/></linearGradient>", "<linearGradient id=\"dkCourt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#efe8dc\"/><stop offset=\"1\" stop-color=\"#d9cfbf\"/></linearGradient>"))));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_144, ((V)(40D)))).Put("height", ((V)((HZ_149 + 40D)))).Put("fill", ((V)("url(#ygSky)"))).V, bg_142);
rows_152 = Arr();
row_153 = Fn((V _arrowThis807, int _argc798, V k_804, V tw_805, V draw_806, V _a803, V[] _rest799) => {
V g_808 = default;
g_808 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_142);
Call(draw_806, V.Undef, g_808, ((V)(0D)));
Call(draw_806, V.Undef, g_808, tw_805);
InvokeC(rows_152, "push", ref _ic[376], NewObj(3).Put("g", g_808).Put("k", k_804).Put("tw", tw_805).V);
return g_808;
return default;
}, 3, "", true);
cloud_154 = Fn((V _arrowThis819, int _argc809, V g_815, V x_816, V y_817, V k_818, V[] _rest810) => {
V c_820 = default;
c_820 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_816).S(" ").V(y_817).S(") scale(").V(k_818).S(")").End()))).Put("opacity", ((V)(0.92))).V, g_815);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(4D)), ((V)(18D))), Arr(((V)(0D)), ((V)((-6D))), ((V)(24D))), Arr(((V)(26D)), ((V)(4D)), ((V)(18D))), Arr(((V)(10D)), ((V)(8D)), ((V)(18D))), Arr(((V)((-12D))), ((V)(9D)), ((V)(16D)))), "forEach", ref _ic[377], Fn((V _arrowThis834, int _argc821, V _a823, V _a824, V _a825, V _a826, V[] _rest822) => {
V a_829 = default;
V b_831 = default;
V r_833 = default;
{ V _t827 = ListOf(_a823);
{ V _t828 = GetIdx(_t827, 0D);
a_829 = _t828; }
{ V _t830 = GetIdx(_t827, 1D);
b_831 = _t830; }
{ V _t832 = GetIdx(_t827, 2D);
r_833 = _t832; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_829).Put("cy", b_831).Put("r", r_833).Put("fill", ((V)("#ffffff"))).V, c_820);
}, 1, "", true));
return default;
}, 4, "", true);
Call(row_153, V.Undef, ((V)(0.1)), ((V)(800D)), Fn((V _arrowThis843, int _argc835, V g_841, V x0_842, V _a839, V _a840, V[] _rest836) => {
return InvokeC(Arr(Arr(((V)(60D)), ((V)(50D)), ((V)(0.9))), Arr(((V)(250D)), ((V)(34D)), ((V)(0.7))), Arr(((V)(420D)), ((V)(88D)), ((V)(0.55))), Arr(((V)(560D)), ((V)(40D)), ((V)(0.85))), Arr(((V)(700D)), ((V)(96D)), ((V)(0.6)))), "forEach", ref _ic[378], Fn((V _arrowThis857, int _argc844, V _a846, V _a847, V _a848, V _a849, V[] _rest845) => {
V x_852 = default;
V y_854 = default;
V k_856 = default;
{ V _t850 = ListOf(_a846);
{ V _t851 = GetIdx(_t850, 0D);
x_852 = _t851; }
{ V _t853 = GetIdx(_t850, 1D);
y_854 = _t853; }
{ V _t855 = GetIdx(_t850, 2D);
k_856 = _t855; }
}
return Call(cloud_154, V.Undef, g_841, Add(x0_842, x_852), y_854, k_856);
}, 1, "", true));
}, 2, "", true));
house_155 = Fn((V _arrowThis869, int _argc858, V g_864, V x_865, V k_866, V wall_867, V[] _rest859) => {
double w_870 = 0;
double h_871 = 0;
double rh_872 = 0;
double y_873 = 0;
V roof_868 = default;
roof_868 = (_argc858 > 4 ? _rest859[0] : V.Undef);
w_870 = (150D * ToNum(k_866));
h_871 = (62D * ToNum(k_866));
rh_872 = (44D * ToNum(k_866));
y_873 = (HZ_149 - 30D);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(x_865) - (w_870 / 2D)))))).Put("y", Call(r2_21, V.Undef, ((V)((y_873 - h_871))))).Put("width", Call(r2_21, V.Undef, ((V)(w_870)))).Put("height", Call(r2_21, V.Undef, ((V)((h_871 + 30D))))).Put("fill", wall_867).V, g_864);
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)(((ToNum(x_865) - (w_870 / 2D)) - (10D * ToNum(k_866))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_873 - h_871))))).S("L").V(Call(r2_21, V.Undef, x_865)).S(" ").V(Call(r2_21, V.Undef, ((V)(((y_873 - h_871) - rh_872))))).S("L").V(Call(r2_21, V.Undef, Add(Add(x_865, ((V)((w_870 / 2D)))), ((V)((10D * ToNum(k_866))))))).S(" ").V(Call(r2_21, V.Undef, ((V)((y_873 - h_871))))).S("Z").End()))).Put("fill", roof_868).V, g_864);
InvokeC(Arr(((V)((-0.28))), ((V)(0.28))), "forEach", ref _ic[379], Fn((V _arrowThis881, int _argc874, V u_880, V _a877, V _a878, V _a879, V[] _rest875) => {
return Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", Call(r2_21, V.Undef, ((V)((ToNum(Add(x_865, ((V)((ToNum(u_880) * w_870))))) - (12D * ToNum(k_866))))))).Put("y", Call(r2_21, V.Undef, ((V)(((y_873 - h_871) + (16D * ToNum(k_866))))))).Put("width", Call(r2_21, V.Undef, ((V)((24D * ToNum(k_866)))))).Put("height", Call(r2_21, V.Undef, ((V)((20D * ToNum(k_866)))))).Put("rx", ((V)(2D))).Put("fill", ((V)("#cfe6f7"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).V, g_864);
}, 1, "", true));
return default;
}, 5, "", true);
tree_156 = Fn((V _arrowThis891, int _argc882, V g_888, V x_889, V k_890, V _a887, V[] _rest883) => {
V t_892 = default;
t_892 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(x_889).S(" ").N((HZ_149 - 4D)).S(") scale(").V(k_890).S(")").End()))).V, g_888);
Call(S_17, V.Undef, ((V)("rect")), NewObj(6).Put("x", ((V)((-4D)))).Put("y", ((V)((-38D)))).Put("width", ((V)(8D))).Put("height", ((V)(40D))).Put("rx", ((V)(3D))).Put("fill", ((V)("#8a5a34"))).V, t_892);
InvokeC(Arr(Arr(((V)((-15D))), ((V)((-48D))), ((V)(19D))), Arr(((V)(13D)), ((V)((-50D))), ((V)(21D))), Arr(((V)(0D)), ((V)((-68D))), ((V)(23D))), Arr(((V)((-4D))), ((V)((-44D))), ((V)(17D)))), "forEach", ref _ic[380], Fn((V _arrowThis906, int _argc893, V _a895, V _a896, V _a897, V _a898, V[] _rest894) => {
V a_901 = default;
V b_903 = default;
V r_905 = default;
{ V _t899 = ListOf(_a895);
{ V _t900 = GetIdx(_t899, 0D);
a_901 = _t900; }
{ V _t902 = GetIdx(_t899, 1D);
b_903 = _t902; }
{ V _t904 = GetIdx(_t899, 2D);
r_905 = _t904; }
}
return Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", a_901).Put("cy", b_903).Put("r", r_905).Put("fill", ((V)("#57a854"))).V, t_892);
}, 1, "", true));
Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("cx", ((V)((-7D)))).Put("cy", ((V)((-72D)))).Put("r", ((V)(9D))).Put("fill", ((V)("#7cc46a"))).Put("opacity", ((V)(0.8))).V, t_892);
return default;
}, 3, "", true);
FT_157 = 792D;
Call(row_153, V.Undef, ((V)(0.45)), ((V)(FT_157)), Fn((V _arrowThis915, int _argc907, V g_913, V x0_914, V _a911, V _a912, V[] _rest908) => {
double fy_916 = 0;
JsStrBuf d_917 = null;
Call(house_155, V.Undef, g_913, Add(x0_914, ((V)(150D))), ((V)(1D)), ((V)("#f6e7cf")), ((V)("#d9826a")));
Call(house_155, V.Undef, g_913, Add(x0_914, ((V)(560D))), ((V)(0.85)), ((V)("#e9e0f2")), ((V)("#9a86c4")));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1D))), Arr(((V)(262D)), ((V)(0.8))), Arr(((V)(372D)), ((V)(1.1))), Arr(((V)(470D)), ((V)(0.75))), Arr(((V)(690D)), ((V)(1D))), Arr(((V)(770D)), ((V)(0.85)))), "forEach", ref _ic[381], Fn((V _arrowThis929, int _argc918, V _a920, V _a921, V _a922, V _a923, V[] _rest919) => {
V x_926 = default;
V k_928 = default;
{ V _t924 = ListOf(_a920);
{ V _t925 = GetIdx(_t924, 0D);
x_926 = _t925; }
{ V _t927 = GetIdx(_t924, 1D);
k_928 = _t927; }
}
return Call(tree_156, V.Undef, g_913, Add(x0_914, x_926), k_928);
}, 1, "", true));
fy_916 = (HZ_149 - 38D);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", x0_914).Put("y", ((V)((fy_916 + 10D)))).Put("width", ((V)(FT_157))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_913);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", x0_914).Put("y", ((V)((fy_916 + 26D)))).Put("width", ((V)(FT_157))).Put("height", ((V)(6D))).Put("fill", ((V)("#f3e8da"))).V, g_913);
d_917 = JsStrBuf.Local("");
{
V x_930 = default;
x_930 = x0_914;
while (true) {
if (!(Lt(x_930, Add(x0_914, ((V)(FT_157)))))) break;
d_917.S("M").V(x_930).S(" ").N((fy_916 + 40D)).S("V").N((fy_916 + 6D)).S("L").V(Add(x_930, ((V)(6D)))).S(" ").N(fy_916).S("L").V(Add(x_930, ((V)(12D)))).S(" ").N((fy_916 + 6D)).S("V").N((fy_916 + 40D)).S("Z");
x_930 = Add(x_930, ((V)(18D)));
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(d_917.Str))).Put("fill", ((V)("#fff8ee"))).Put("stroke", ((V)("#e2cfb8"))).Put("stroke-width", ((V)(1D))).V, g_913);
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)(HZ_149))).Put("width", Add(W_144, ((V)(40D)))).Put("height", ((V)(((ToNum(H_145) - HZ_149) + 20D)))).Put("fill", ((V)("url(#ygGrass)"))).V, bg_142);
Call(row_153, V.Undef, ((V)(0.8)), ((V)(780D)), Fn((V _arrowThis940, int _argc932, V g_938, V x0_939, V _a936, V _a937, V[] _rest933) => {
double sd_941 = 0;
V rnd_942 = default;
JsStrBuf d_943 = null;
sd_941 = 7D;
rnd_942 = Fn((V _arrowThis950, int _argc944, V _a946, V _a947, V _a948, V _a949, V[] _rest945) => {
return ((V)(((sd_941 = (((sd_941 * 9301D) + 49297D) % 233280D)) / 233280D)));
}, 0, "", true);
d_943 = JsStrBuf.Local("");
{
double i_951 = 0;
i_951 = 0D;
while (true) {
if (!((i_951 < 70D))) break;
V x_953 = default;
double y_954 = 0;
double k_955 = 0;
x_953 = Add(x0_939, ((V)((ToNum(Call(rnd_942, V.Undef)) * 780D))));
y_954 = ((HZ_149 + 8D) + (ToNum(Call(rnd_942, V.Undef)) * ((CY_150 - HZ_149) - 10D)));
k_955 = (0.6 + (((y_954 - HZ_149) / (CY_150 - HZ_149)) * 0.8));
d_943.S("M").V(Call(r2_21, V.Undef, ((V)((ToNum(x_953) - (3D * k_955)))))).S(" ").V(Call(r2_21, V.Undef, ((V)(y_954)))).S("q").V(Call(r2_21, V.Undef, ((V)(k_955)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-6D) * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((2D * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-8D) * k_955))))).S("q").V(Call(r2_21, V.Undef, ((V)((0.5 * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((1.6 * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((8D * k_955))))).S("q").V(Call(r2_21, V.Undef, ((V)(k_955)))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-5D) * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((3D * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-7D) * k_955))))).S("q").V(Call(r2_21, V.Undef, ((V)(((-0.6) * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((5D * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((0.4 * k_955))))).S(" ").V(Call(r2_21, V.Undef, ((V)((7D * k_955))))).S("Z");
i_951++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(3).Put("d", ((V)(d_943.Str))).Put("fill", ((V)("#4f9a3e"))).Put("opacity", ((V)(0.55))).V, g_938);
sd_941 = 99D;
{
double i_956 = 0;
i_956 = 0D;
while (true) {
if (!((i_956 < 14D))) break;
V x_958 = default;
double y_959 = 0;
double k_960 = 0;
V c_961 = default;
x_958 = Add(x0_939, ((V)((ToNum(Call(rnd_942, V.Undef)) * 780D))));
y_959 = ((HZ_149 + 12D) + (ToNum(Call(rnd_942, V.Undef)) * ((CY_150 - HZ_149) - 24D)));
k_960 = (0.7 + (((y_959 - HZ_149) / (CY_150 - HZ_149)) * 0.6));
c_961 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (i_956 % 4D));
{
double j_962 = 0;
j_962 = 0D;
while (true) {
if (!((j_962 < 5D))) break;
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, Add(x_958, ((V)(((FdLibm.Cos((j_962 * 1.2566)) * 2.6) * k_960)))))).Put("cy", Call(r2_21, V.Undef, ((V)((y_959 + ((FdLibm.Sin((j_962 * 1.2566)) * 2.6) * k_960)))))).Put("r", Call(r2_21, V.Undef, ((V)((1.9 * k_960))))).Put("fill", c_961).V, g_938);
j_962++;
}
}
Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("cx", Call(r2_21, V.Undef, x_958)).Put("cy", Call(r2_21, V.Undef, ((V)(y_959)))).Put("r", Call(r2_21, V.Undef, ((V)((1.3 * k_960))))).Put("fill", ((V)("#ffb84a"))).V, g_938);
i_956++;
}
}
return default;
}, 2, "", true));
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)(CY_150))).Put("width", Add(W_144, ((V)(40D)))).Put("height", ((V)(((ToNum(H_145) - CY_150) + 20D)))).Put("fill", ((V)("url(#dkCourt)"))).V, bg_142);
Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)(CY_150))).Put("width", Add(W_144, ((V)(40D)))).Put("height", ((V)(3D))).Put("fill", ((V)("#cbbfab"))).V, bg_142);
JT_158 = 936D;
Call(row_153, V.Undef, ((V)(1D)), ((V)(JT_158)), Fn((V _arrowThis972, int _argc964, V g_970, V x0_971, V _a968, V _a969, V[] _rest965) => {
JsStrBuf d_973 = null;
d_973 = JsStrBuf.Local("");
{
V x_974 = default;
x_974 = x0_971;
while (true) {
if (!(Lt(x_974, Add(x0_971, ((V)(JT_158)))))) break;
d_973.S("M").V(x_974).S(" ").N((CY_150 + 3D)).S("L").N((ToNum(x_974) - 14D)).S(" ").V(H_145);
x_974 = Add(x_974, ((V)(156D)));
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(d_973.Str))).Put("stroke", ((V)("#c9bda9"))).Put("stroke-width", ((V)(2D))).Put("fill", ((V)("none"))).V, g_970);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Add(x0_971, ((V)(40D)))).S(" ").N((CY_150 + 22D)).S("l26 -3l14 5M").V(Add(x0_971, ((V)(520D)))).S(" ").N((CY_150 + 34D)).S("l18 4l20 -3").End()))).Put("stroke", ((V)("#cdbfaa"))).Put("stroke-width", ((V)(1.4))).Put("fill", ((V)("none"))).Put("stroke-linecap", ((V)("round"))).V, g_970);
return default;
}, 2, "", true));
hoopsB_159 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_142);
glow_160 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke-width", ((V)(0D))).Put("opacity", ((V)(0D))).V, bg_142);
shK_161 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", ((V)((21D * s_146)))).Put("ry", ((V)((3D * s_146)))).Put("fill", ((V)("#3a2a55"))).Put("opacity", ((V)(0.16))).V, bg_142);
shB_162 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", ((V)((RB_25 * s_146)))).Put("ry", ((V)((2.6 * s_146)))).Put("fill", ((V)("#3a2a55"))).Put("opacity", ((V)(0.18))).V, bg_142);
trailP_163 = Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.55))).V, fg_143);
slotA_164 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_143);
hoopsF_165 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_143);
slotB_166 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_143);
crownG_167 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("visibility", ((V)("hidden"))).V, fg_143);
coinsL_168 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_143);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)("M-11 0L-12 -12L-5.5 -6L0 -15L5.5 -6L12 -12L11 0Z"))).Put("fill", ((V)("#ffd84a"))).Put("stroke", ((V)("#b97a00"))).Put("stroke-width", ((V)(1.4))).Put("stroke-linejoin", ((V)("round"))).V, crownG_167);
Call(S_17, V.Undef, ((V)("circle")), NewObj(3).Put("cy", ((V)((-4.5)))).Put("r", ((V)(2D))).Put("fill", ((V)("#ff6f91"))).V, crownG_167);
ballB_169 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_164);
ballS_170 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, slotA_164);
R0_171 = (RB_25 * s_146);
Call(S_17, V.Undef, ((V)("circle")), NewObj(2).Put("r", Call(r2_21, V.Undef, ((V)(R0_171)))).Put("fill", ((V)("url(#ygBall)"))).V, ballB_169);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.35))))).Put("cy", Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.4))))).Put("rx", Call(r2_21, V.Undef, ((V)((R0_171 * 0.4))))).Put("ry", Call(r2_21, V.Undef, ((V)((R0_171 * 0.25))))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.35))).V, ballB_169);
Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_21, V.Undef, ((V)((-R0_171))))).S(" 0H").V(Call(r2_21, V.Undef, ((V)(R0_171)))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)((-R0_171))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.1))))).S(" ").V(Call(r2_21, V.Undef, ((V)(R0_171)))).S("M").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.78))))).S("Q").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.2))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.62))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.78))))).S("M").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)(((-R0_171) * 0.74))))).S("Q").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.3))))).S(" 0 ").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.66))))).S(" ").V(Call(r2_21, V.Undef, ((V)((R0_171 * 0.74))))).End()))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#7a3410"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, ballS_170);
me_172 = InvokeC(ctx_141, "creature", ref _ic[383], GetC(ctx_141, "playerKey", ref _ic[382]), NewObj(1).Put("yaw", ((V)(14D))).V);
start0_173 = ((V)(0D));
b_174 = V.Undef;
phase_175 = V.Undef;
cam_176 = V.Undef;
hoops_177 = V.Undef;
coins_178 = V.Undef;
smooth_179 = V.Undef;
mult_180 = V.Undef;
made_181 = V.Undef;
real_182 = V.Undef;
facing_183 = V.Undef;
dead_184 = V.Undef;
won_185 = V.Undef;
tapped_186 = V.Undef;
t_187 = V.Undef;
trail_188 = V.Undef;
trailT_189 = V.Undef;
flapT_190 = V.Undef;
denyT_191 = V.Undef;
told_192 = V.Undef;
kid_193 = V.Undef;
wind_194 = V.Undef;
spd_195 = V.Undef;
dribU_196 = V.Undef;
live_197 = (false ? V.True : V.False);
crown_198 = (false ? V.True : V.False);
bestRun_199 = ((V)(0D));
ballIn_200 = V.Null;
lastTm_201 = 0D;
settled_202 = (false ? V.True : V.False);
fly_203 = Arr();
try {
crown_198 = (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[384], ((V)(JsStrBuf.Begin().V(LS_39).S(".crown").End()))), "1") ? V.True : V.False);
bestRun_199 = (((V)(ToNum(InvokeC(G("localStorage"), "getItem", ref _ic[385], ((V)(JsStrBuf.Begin().V(LS_39).S(".run").End())))))) is var _t976 && Truthy(_t976) ? _t976 : ((V)(0D)));
} catch (System.Exception _ex977) {
V e_978 = default;
e_978 = Caught(_ex977);

}
size_204 = Fn((V _arrowThis986, int _argc979, V i_985, V _a982, V _a983, V _a984, V[] _rest980) => {
return ((V)((GeN(i_985, REAL_28) ? 1D : (1D + ((BIG_27 - 1D) * Pow((1D - (ToNum(i_985) / REAL_28)), 1.5))))));
}, 1, "", true);
multOf_205 = Fn((V _arrowThis993, int _argc987, V n_498, V _a990, V _a991, V _a992, V[] _rest988) => {
return ((V)((LtN(n_498, 3D) ? 1D : 2D)));
}, 1, "", true);
target_206 = Fn((V _arrowThis1000, int _argc994, V _a996, V _a997, V _a998, V _a999, V[] _rest995) => {
return InvokeC(hoops_177, "find", ref _ic[387], Fn((V _arrowThis1008, int _argc1001, V o_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return (!(Truthy(GetC(o_1007, "scored", ref _ic[386]))) ? V.True : V.False);
}, 1, "", true));
}, 0, "", true);
X_207 = Fn((V _arrowThis1016, int _argc1009, V x_1015, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
return ((V)(((ToNum(x_1015) - ToNum(cam_176)) * s_146)));
}, 1, "", true);
speedFor_218 = Fn((V _arrowThis1024, int _argc1017, V o_1023, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
return ((V)((Truthy((o_1023 is var _t1025 && !Truthy(_t1025) ? _t1025 : GetC(o_1023, "front", ref _ic[389]))) ? Min(132D, (112D + (0.5 * (ToNum(GetC(o_1023, "i", ref _ic[388])) - FACE_29)))) : (108D + Min(40D, (ToNum(made_181) * 1.4))))));
}, 1, "", true);
rigAt_228 = FnTup((V _arrowThis1034, int _argc1026, V rx_1032, V ry_1033, V _a1030, V _a1031, V[] _rest1027) => {
return new Tup(Add(GetC(kid_193, "x", ref _ic[390]), ((V)(((ToNum(rx_1032) - 50D) * RU_34)))), ((V)(((GROUND_24 - ToNum(GetC(kid_193, "hop", ref _ic[391]))) + ((ToNum(ry_1033) - FOOT_35) * RU_34)))));
}, 2, "", true);
spotX_230 = Fn((V _arrowThis1042, int _argc1035, V o_1041, V _a1038, V _a1039, V _a1040, V[] _rest1036) => {
return ((V)(((ToNum(GetC(o_1041, "x", ref _ic[392])) - ToNum(GetC(o_1041, "RR", ref _ic[393]))) - 16D)));
}, 1, "", true);
api_236 = NewObj(11).Put("start", Fn((V _self1043, int _argc1044, V _a1046, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
if (_self1043.IsNullish) _self1043 = GlobalV;
live_197 = (true ? V.True : V.False);
Call(reset_234, V.Undef);
Call(pill_216, V.Undef);
InvokeC(ctx_141, "hint", ref _ic[394], ((V)("Tap to throw!")));
return default;
}, 0, "start", false)).Put("update", Fn((V _self1050, int _argc1051, V dt_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
V keep_1058 = default;
V f_1059 = default;
if (_self1050.IsNullish) _self1050 = GlobalV;
if (!(Truthy(live_197))) {
t_187 = Add(t_187, dt_1057);
if (SEqS(phase_175, "dribble")) {
Call(dribble_229, V.Undef, dt_1057);
}
Call(view_233, V.Undef, dt_1057);
return default;
}
t_187 = Add(t_187, dt_1057);
spd_195 = Add(spd_195, ((V)(((ToNum(Call(speedFor_218, V.Undef, Call(target_206, V.Undef))) - ToNum(spd_195)) * Min(1D, (ToNum(dt_1057) * 1.5))))));
if ((SEqS(phase_175, "dribble") || SEqS(phase_175, "windup"))) {
Call(dribble_229, V.Undef, dt_1057);
} else {
double n_1060 = 0;
double h_1061 = 0;
n_1060 = Max(1D, System.Math.Ceiling((ToNum(dt_1057) * 240D)));
h_1061 = (ToNum(dt_1057) / n_1060);
{
double i_1062 = 0;
i_1062 = 0D;
while (true) {
if (!((i_1062 < n_1060))) break;
Call(step_219, V.Undef, b_174, hoops_177, ((V)(h_1061)), spd_195, (true ? V.True : V.False));
i_1062++;
}
}
if ((SEqS(phase_175, "throw") && GeN(GetC(b_174, "vy", ref _ic[395]), 0D))) {
phase_175 = ((V)("play"));
if (!(Truthy(tapped_186))) {
InvokeC(ctx_141, "toast", ref _ic[398], ((V)("Tap to bounce!")), Call(cl_18, V.Undef, Call(X_207, V.Undef, GetC(b_174, "x", ref _ic[396])), ((V)(120D)), ((V)((ToNum(W_144) - 120D)))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(b_174, "y", ref _ic[397])) - 36D) * s_146))), ((V)(70D)), ((V)((ToNum(H_145) - 60D)))), ((V)("#ffffff")));
}
}
if (GtN((trailT_189 = Add(trailT_189, dt_1057)), 0.045)) {
trailT_189 = ((V)(0D));
InvokeC(trail_188, "push", ref _ic[401], Arr(GetC(b_174, "x", ref _ic[399]), GetC(b_174, "y", ref _ic[400])));
if (GtN(GetC(trail_188, "length", ref _ic[402]), 10D)) {
InvokeC(trail_188, "shift", ref _ic[403]);
}
}
}
cam_176 = ((V)((ToNum(((SEqS(phase_175, "dribble") || SEqS(phase_175, "windup")) ? ((V)((KX_33 + 14D))) : GetC(b_174, "x", ref _ic[404]))) - (LW_147 * LEAD_148))));
{
foreach (V _k1064 in new JsIter(hoops_177)) {
V o_1065 = default;
o_1065 = _k1064;
Set(o_1065, "sway", ((V)(Max(0D, (ToNum(GetC(o_1065, "sway", ref _ic[405])) - (ToNum(dt_1057) * 2D))))));
}
}
keep_1058 = InvokeC(hoops_177, "filter", ref _ic[408], Fn((V _arrowThis1073, int _argc1066, V o_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
return ((GtN(GetC(o_1072, "right", ref _ic[406]), (ToNum(cam_176) - 60D)) || SEq(o_1072, GetIdx(hoops_177, (ToNum(GetC(hoops_177, "length", ref _ic[407])) - 1D)))) ? V.True : V.False);
}, 1, "", true));
InvokeC(InvokeC(hoops_177, "filter", ref _ic[410], Fn((V _arrowThis1081, int _argc1074, V o_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
return (!(Truthy(InvokeC(keep_1058, "includes", ref _ic[409], o_1080))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[411], dropHoop_215);
hoops_177 = keep_1058;
while ((LtN(GetC(GetIdx(hoops_177, (ToNum(GetC(hoops_177, "length", ref _ic[412])) - 1D)), "i", ref _ic[413]), LAST_30) && Lt(GetC(GetIdx(hoops_177, (ToNum(GetC(hoops_177, "length", ref _ic[414])) - 1D)), "x", ref _ic[415]), Add(Add(cam_176, ((V)(LW_147))), ((V)(320D)))))) {
Call(more_210, V.Undef);
}
f_1059 = ((!(Truthy(facing_183)) ? V.True : V.False) is var _t1091 && !Truthy(_t1091) ? _t1091 : InvokeC(hoops_177, "find", ref _ic[418], Fn((V _arrowThis1089, int _argc1082, V o_1088, V _a1085, V _a1086, V _a1087, V[] _rest1083) => {
return (GetC(o_1088, "front", ref _ic[416]) is var _t1090 && !Truthy(_t1090) ? _t1090 : (((ToNum(GetC(o_1088, "left", ref _ic[417])) - ToNum(cam_176)) < (LW_147 * 0.95)) ? V.True : V.False));
}, 1, "", true)));
if (Truthy(f_1059)) {
facing_183 = ((V)(1D));
InvokeC(ctx_141, "toast", ref _ic[419], ((V)("The hoops face you now: no bank shots!")), ((V)((ToNum(W_144) / 2D))), ((V)((ToNum(H_145) * 0.4))), ((V)("#ffb3d0")));
}
Call(updKid_231, V.Undef, dt_1057);
Call(view_233, V.Undef, dt_1057);
return default;
}, 1, "update", false)).Put("down", down_235).Put("key", Fn((V _self1092, int _argc1093, V k_1099, V dn_1100, V _a1097, V _a1098, V[] _rest1094) => {
if (_self1092.IsNullish) _self1092 = GlobalV;
if (((SEqS(k_1099, " ") || SEqS(k_1099, "ArrowUp")) || SEqS(k_1099, "Enter"))) {
if (Truthy(dn_1100)) {
Call(down_235, V.Undef);
}
return (true ? V.True : V.False);
}
return (false ? V.True : V.False);
return default;
}, 2, "key", false)).Put("timeUp", Fn((V _self1101, int _argc1102, V _a1104, V _a1105, V _a1106, V _a1107, V[] _rest1103) => {
if (_self1101.IsNullish) _self1101 = GlobalV;

return default;
}, 0, "timeUp", false)).Put("celebrate", Fn((V _self1108, int _argc1109, V _a1111, V _a1112, V _a1113, V _a1114, V[] _rest1110) => {
if (_self1108.IsNullish) _self1108 = GlobalV;

return default;
}, 0, "celebrate", false)).Put("destroy", Fn((V _self1115, int _argc1116, V _a1118, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
if (_self1115.IsNullish) _self1115 = GlobalV;
InvokeC(fly_203, "forEach", ref _ic[422], Fn((V _arrowThis1129, int _argc1122, V p_1128, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
return InvokeC(GetC(p_1128, "g", ref _ic[420]), "remove", ref _ic[421]);
}, 1, "", true));
return default;
}, 0, "destroy", false)).Put("_st", Fn((V _arrowThis1136, int _argc1130, V _a1132, V _a1133, V _a1134, V _a1135, V[] _rest1131) => {
V o_1137 = default;
V under_1138 = default;
o_1137 = InvokeC(hoops_177, "find", ref _ic[426], Fn((V _arrowThis1146, int _argc1139, V q_1145, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
return ((!(Truthy(GetC(q_1145, "scored", ref _ic[423]))) && Le(((V)((ToNum(GetC(b_174, "x", ref _ic[424])) - RB_25))), Add(GetC(q_1145, "end", ref _ic[425]), ((V)(2D))))) ? V.True : V.False);
}, 1, "", true));
under_1138 = InvokeC(hoops_177, "some", ref _ic[435], Fn((V _arrowThis1154, int _argc1147, V q_1153, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
return (((GetC(q_1153, "scored", ref _ic[427]) is var _t1155 && !Truthy(_t1155) ? _t1155 : (GtN(Add(GetC(b_174, "x", ref _ic[428]), ((V)(RB_25))), (ToNum(GetC(q_1153, "x", ref _ic[429])) - ToNum(GetC(q_1153, "RR", ref _ic[430])))) ? V.True : V.False)) is var _t1156 && !Truthy(_t1156) ? _t1156 : (Lt(((V)((ToNum(GetC(b_174, "x", ref _ic[431])) - RB_25))), GetC(q_1153, "end", ref _ic[432])) ? V.True : V.False)) is var _t1157 && !Truthy(_t1157) ? _t1157 : (GtN(GetC(b_174, "y", ref _ic[433]), (ToNum(GetC(q_1153, "y", ref _ic[434])) - RB_25)) ? V.True : V.False));
}, 1, "", true));
return NewObj(13).Put("phase", phase_175).Put("made", made_181).Put("coins", coins_178).Put("mult", mult_180).Put("smooth", smooth_179).Put("dead", dead_184).Put("won", won_185).Put("hoop", (Truthy(Call(target_206, V.Undef)) ? GetC(Call(target_206, V.Undef), "i", ref _ic[436]) : V.Null)).Put("b", NewObj(5).Put("x", GetC(b_174, "x", ref _ic[437])).Put("y", GetC(b_174, "y", ref _ic[438])).Put("vx", GetC(b_174, "vx", ref _ic[439])).Put("vy", GetC(b_174, "vy", ref _ic[440])).Put("lock", GetC(b_174, "lock", ref _ic[441])).V).Put("o", (Truthy(o_1137) ? NewObj(2).Put("y", GetC(o_1137, "y", ref _ic[442])).Put("k", GetC(o_1137, "k", ref _ic[443])).V : V.Null)).Put("under", under_1138).Put("kid", GetC(kid_193, "st", ref _ic[444])).Put("cam", cam_176).V;
return default;
}, 0, "_st", true)).Put("_start", Fn((V _arrowThis1165, int _argc1158, V i_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
start0_173 = i_1164;
return default;
}, 1, "_start", true)).Put("_tap", Fn((V _arrowThis1172, int _argc1166, V _a1168, V _a1169, V _a1170, V _a1171, V[] _rest1167) => {
return Call(down_235, V.Undef);
}, 0, "_tap", true)).Put("_plan", Fn((V _self1173, int _argc1174, V taps_1180, V T_1181, V _a1178, V _a1179, V[] _rest1175) => {
V c_1182 = default;
V hs_1183 = default;
double hh_1184 = 0;
V ti_1185 = default;
double k_1186 = 0;
if (_self1173.IsNullish) _self1173 = GlobalV;
c_1182 = Object_assign(NewObj(0).V, b_174);
hs_1183 = InvokeC(hoops_177, "map", ref _ic[445], Fn((V _arrowThis1194, int _argc1187, V o_1193, V _a1190, V _a1191, V _a1192, V[] _rest1188) => {
return Object_assign(NewObj(0).V, o_1193);
}, 1, "", true));
hh_1184 = (1D / 120D);
ti_1185 = InvokeC(hs_1183, "findIndex", ref _ic[447], Fn((V _arrowThis1202, int _argc1195, V q_1201, V _a1198, V _a1199, V _a1200, V[] _rest1196) => {
return (!(Truthy(GetC(q_1201, "scored", ref _ic[446]))) ? V.True : V.False);
}, 1, "", true));
k_1186 = 0D;
{
double tt_1203 = 0;
tt_1203 = 0D;
while (true) {
if (!(Lt(((V)(tt_1203)), T_1181))) break;
V r_1205 = default;
while ((Lt(((V)(k_1186)), GetC(taps_1180, "length", ref _ic[448])) && (tt_1203 >= (ToNum(GetIdx(taps_1180, k_1186)) - 1.0e-9)))) {
if (!(GeN(GetC(c_1182, "lock", ref _ic[449]), 0D))) {
Set(c_1182, "vy", ((V)((-KICK_32))));
}
k_1186++;
}
r_1205 = Call(step_219, V.Undef, c_1182, hs_1183, ((V)(hh_1184)), spd_195, (false ? V.True : V.False));
if (Truthy(r_1205)) {
return ((SEqN(r_1205, 1D) && !(Truthy(GetC(GetK(hs_1183, ti_1185), "touched", ref _ic[450])))) ? ((V)(2D)) : r_1205);
}
tt_1203 = (tt_1203 + hh_1184);
}
}
return ((V)(0D));
return default;
}, 2, "_plan", false)).V;
Call(reset_234, V.Undef);
return api_236;
return default;
}, 1, "make", false)).V);
L_41 = GetC(YG_16, "GAMES", ref _ic[452]);
at_42 = InvokeC(L_41, "findIndex", ref _ic[454], Fn((V _arrowThis1213, int _argc1206, V x_1212, V _a1209, V _a1210, V _a1211, V[] _rest1207) => {
return (SEqS(GetC(x_1212, "id", ref _ic[453]), "dunk") ? V.True : V.False);
}, 1, "", true));
af_43 = InvokeC(L_41, "findIndex", ref _ic[456], Fn((V _arrowThis1221, int _argc1214, V x_1220, V _a1217, V _a1218, V _a1219, V[] _rest1215) => {
return (SEqS(GetC(x_1220, "id", ref _ic[455]), "hoop") ? V.True : V.False);
}, 1, "", true));
if ((Gt(at_42, Add(af_43, ((V)(1D)))) && GeN(af_43, 0D))) {
InvokeC(L_41, "splice", ref _ic[458], Add(af_43, ((V)(1D))), ((V)(0D)), GetIdx(InvokeC(L_41, "splice", ref _ic[457], at_42, ((V)(1D))), 0D));
}
return default;
}, 0, "", true);
Call(go_8, V.Undef);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
