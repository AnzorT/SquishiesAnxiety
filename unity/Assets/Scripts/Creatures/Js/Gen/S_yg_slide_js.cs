// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H104(double d_102) { return ((d_102 * System.Math.PI) / 180D); }
        static readonly IC[] _ic = new IC[842];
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
V r2_20 = default;
V SFX_21 = default;
V TAU_22 = default;
V rad_23 = default;
double FA_24 = 0;
double LA_25 = 0;
Tup F_26 = default;
Tup LV_27 = default;
double HW_28 = 0;
V Wp_29 = default;
V P2_30 = default;
V G3_31 = default;
V poly_32 = default;
V quad_33 = default;
V EL_34 = default;
V gEl_35 = default;
V blob_36 = default;
V rnd_37 = default;
double KV_38 = 0;
double VB_39 = 0;
double VMAX_40 = 0;
double DEC_41 = 0;
double LMAX_42 = 0;
double RW_43 = 0;
double CS_44 = 0;
double LEN_45 = 0;
double RS_46 = 0;
double RH_47 = 0;
double SH_48 = 0;
double WH_49 = 0;
double GA_50 = 0;
double GF_51 = 0;
double K_52 = 0;
double T0_53 = 0;
double SD0_54 = 0;
double ST0_55 = 0;
V SECT_56 = default;
V secAt_57 = default;
V HS_58 = default;
V TIERS_59 = default;
V tierOf_60 = default;
V DEF_61 = default;
V LOOK_62 = default;
V ICON_63 = default;
V ART_64 = default;
V tree_65 = default;
V bush_66 = default;
V flowers_67 = default;
V pinwheel_68 = default;
V sprinkler_69 = default;
V birdhouse_70 = default;
V shed_71 = default;
V haystack_72 = default;
V sunflower_73 = default;
V lounger_74 = default;
V umbrella_75 = default;
V ball_76 = default;
V donut_77 = default;
V fence_78 = default;
V bed_79 = default;
V css_80 = default;
css_80 = Fn((V _self81, int _argc82, V _a84, V _a85, V _a86, V _a87, V[] _rest83) => {
V st_88 = default;
if (_self81.IsNullish) _self81 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[0], ((V)("ygs-css"))))) {
return default;
}
st_88 = InvokeC(G("document"), "createElement", ref _ic[1], ((V)("style")));
Set(st_88, "id", ((V)("ygs-css")));
Set(st_88, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())));
InvokeC(GetC(G("document"), "head", ref _ic[2]), "appendChild", ref _ic[3], st_88);
return default;
}, 0, "css", false);
YG_16 = GetC(G("window"), "YardGames", ref _ic[4]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[5]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t89 = YG_16;
if (_t89.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t89));
{ V _t90 = Get(_t89, "S");
S_17 = _t90; }
{ V _t91 = Get(_t89, "cl");
cl_18 = _t91; }
{ V _t92 = Get(_t89, "lerp");
lerp_19 = _t92; }
{ V _t93 = Get(_t89, "r2");
r2_20 = _t93; }
{ V _t94 = Get(_t89, "SFX");
SFX_21 = _t94; }
{ V _t95 = Get(_t89, "TAU");
TAU_22 = _t95; } }
rad_23 = Fn((V _arrowThis103, int _argc96, V d_102, V _a99, V _a100, V _a101, V[] _rest97) => {
return ((V)(((ToNum(d_102) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H104(32D);
LA_25 = H104((-24D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 52D;
Wp_29 = FnTup((V _arrowThis114, int _argc105, V s_111, V l_112, V h_113, V _a110, V[] _rest106) => {
return new Tup(((V)(((ToNum(s_111) * ToNum(F_26.Get(0))) + ((ToNum(l_112) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_111) * ToNum(F_26.Get(1))) + ((ToNum(l_112) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_113 is var _t115 && Truthy(_t115) ? _t115 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis123, int _argc116, V p_122, V _a119, V _a120, V _a121, V[] _rest117) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetIdx(p_122, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_122, 1D))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis133, int _argc124, V ds_130, V lp_131, V h_132, V _a129, V[] _rest125) => {
return new Tup(((V)(((ToNum(ds_130) * ToNum(F_26.Get(0))) + (ToNum(lp_131) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_130) * ToNum(F_26.Get(1))) + (ToNum(lp_131) * ToNum(LV_27.Get(1)))) - ToNum((h_132 is var _t134 && Truthy(_t134) ? _t134 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis142, int _argc135, V pts_141, V _a138, V _a139, V _a140, V[] _rest136) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_141, "map", ref _ic[6], P2_30), "join", ref _ic[7], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis155, int _argc143, V s0_149, V s1_150, V l0_151, V l1_152, V[] _rest144) => {
V h0_153 = default;
V h1_154 = default;
h0_153 = (_argc143 > 4 ? _rest144[0] : V.Undef);
h1_154 = (_argc143 > 5 ? _rest144[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_149, l0_151, h0_153), Call(Wp_29, V.Undef, s1_150, l0_151, (h1_154.IsNullish ? h0_153 : h1_154)), Call(Wp_29, V.Undef, s1_150, l1_152, (h1_154.IsNullish ? h0_153 : h1_154)), Call(Wp_29, V.Undef, s0_149, l1_152, h0_153)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis162, int _argc156, V _a158, V _a159, V _a160, V _a161, V[] _rest157) => {
double a_163 = 0;
double b_164 = 0;
double c_165 = 0;
double m_166 = 0;
double d_167 = 0;
a_163 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_164 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_165 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_166 = ((a_163 + c_165) / 2D);
d_167 = System.Math.Sqrt(((((a_163 - c_165) * (a_163 - c_165)) / 4D) + (b_164 * b_164)));
return NewObj(3).Put("kx", ((V)(System.Math.Sqrt((m_166 + d_167))))).Put("ky", ((V)(System.Math.Sqrt((m_166 - d_167))))).Put("rot", Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_164), (a_163 - c_165)) / 2D) * 180D) / System.Math.PI))))).V;
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis178, int _argc168, V x_174, V y_175, V r_176, V a_177, V[] _rest169) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_174)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_175)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_176) * ToNum(GetC(EL_34, "kx", ref _ic[8]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_176) * ToNum(GetC(EL_34, "ky", ref _ic[9]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic[10])).S(" ").V(Call(r2_20, V.Undef, x_174)).S(" ").V(Call(r2_20, V.Undef, y_175)).S(")\" ").V((a_177 is var _t179 && Truthy(_t179) ? _t179 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis190, int _argc180, V hs_186, V wp_187, V wob_188, V sd_189, V[] _rest181) => {
V pts_191 = default;
JsStrBuf d_192 = null;
pts_191 = Arr();
{
double i_193 = 0;
i_193 = 0D;
while (true) {
if (!((i_193 < 18D))) break;
double t_195 = 0;
double k_196 = 0;
t_195 = ((i_193 / 18D) * ToNum(TAU_22));
k_196 = ((1D + ((ToNum(wob_188) * FdLibm.Sin(ToNum(Add(((V)((t_195 * 3D))), sd_189)))) * 0.6)) + ((ToNum(wob_188) * FdLibm.Sin(((t_195 * 5D) + (ToNum(sd_189) * 2D)))) * 0.4));
InvokeC(pts_191, "push", ref _ic[11], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_195) * ToNum(hs_186)) * k_196))), ((V)(((FdLibm.Sin(t_195) * ToNum(wp_187)) * k_196))), ((V)(0D))));
i_193++;
}
}
d_192 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetIdx(pts_191, 0D))).End());
{
double i_197 = 0;
i_197 = 0D;
while (true) {
if (!(Lt(((V)(i_197)), GetC(pts_191, "length", ref _ic[12])))) break;
V a_199 = default;
V b_200 = default;
V m_201 = default;
a_199 = GetIdx(pts_191, i_197);
b_200 = GetIdx(pts_191, ((i_197 + 1D) % ToNum(GetC(pts_191, "length", ref _ic[13]))));
m_201 = Arr(((V)((ToNum(Add(GetIdx(a_199, 0D), GetIdx(b_200, 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(a_199, 1D), GetIdx(b_200, 1D))) / 2D))));
d_192.S("Q").V(Call(P2_30, V.Undef, a_199)).S(" ").V(Call(P2_30, V.Undef, m_201));
i_197++;
}
}
return ((V)(string.Concat(d_192.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis209, int _argc202, V sd_208, V _a205, V _a206, V _a207, V[] _rest203) => {
return Fn((V _arrowThis216, int _argc210, V _a212, V _a213, V _a214, V _a215, V[] _rest211) => {
return ((V)((ToNum((sd_208 = ((V)((((ToNum(sd_208) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
}, 1, "", true);
KV_38 = 4D;
VB_39 = 37D;
VMAX_40 = 125D;
DEC_41 = 0.1;
LMAX_42 = 0.58;
RW_43 = 0.2;
CS_44 = 480D;
LEN_45 = 16000D;
RS_46 = (LEN_45 - 260D);
RH_47 = 40D;
SH_48 = 56D;
WH_49 = 21D;
GA_50 = 900D;
GF_51 = 560D;
K_52 = 80D;
T0_53 = (-150D);
SD0_54 = (-40D);
ST0_55 = (-96D);
SECT_56 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(3200D)), ((V)("garden"))), Arr(((V)(6800D)), ((V)("farm"))), Arr(((V)(10400D)), ((V)("sprinkle"))), Arr(((V)(13800D)), ((V)("final"))));
secAt_57 = Fn((V _arrowThis224, int _argc217, V s_223, V _a220, V _a221, V _a222, V[] _rest218) => {
V n_225 = default;
n_225 = ((V)("meadow"));
{
foreach (V _k226 in new JsIter(SECT_56)) {
V a_227 = default;
V b_228 = default;
{ V _t229 = ListOf(_k226);
{ V _t230 = GetIdx(_t229, 0D);
a_227 = _t230; }
{ V _t231 = GetIdx(_t229, 1D);
b_228 = _t231; }
}
if (Ge(s_223, a_227)) {
n_225 = b_228;
}
}
}
return n_225;
return default;
}, 1, "", true);
HS_58 = Fn((V _arrowThis239, int _argc232, V s_238, V _a235, V _a236, V _a237, V[] _rest233) => {
return ((V)((LeN(s_238, RS_46) ? SH_48 : (SH_48 + (RH_47 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_238) - RS_46) / (LEN_45 - RS_46)))), ((V)(0D)), ((V)(1D)))), 2D))))));
}, 1, "", true);
TIERS_59 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_60 = Fn((V _arrowThis247, int _argc240, V v_246, V _a243, V _a244, V _a245, V[] _rest241) => {
V t_248 = default;
t_248 = GetIdx(TIERS_59, 0D);
{
foreach (V _k249 in new JsIter(TIERS_59)) {
V q_250 = default;
q_250 = _k249;
if (Ge(v_246, GetIdx(q_250, 0D))) {
t_248 = q_250;
}
}
}
return t_248;
return default;
}, 1, "", true);
DEF_61 = NewObj(11).Put("rock", NewObj(4).Put("hs", ((V)(18D))).Put("hw", ((V)(0.34))).Put("hh", ((V)(26D))).Put("k", ((V)("hard"))).V).Put("gnome", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.24))).Put("hh", ((V)(46D))).Put("k", ((V)("hard"))).V).Put("hay", NewObj(4).Put("hs", ((V)(20D))).Put("hw", ((V)(0.38))).Put("hh", ((V)(30D))).Put("k", ((V)("hard"))).V).Put("log", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.75))).Put("hh", ((V)(18D))).Put("k", ((V)("hard"))).V).Put("bucket", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.2))).Put("hh", ((V)(22D))).Put("k", ((V)("soft"))).V).Put("sand", NewObj(4).Put("hs", ((V)(18D))).Put("hw", ((V)(0.32))).Put("hh", ((V)(12D))).Put("k", ((V)("soft"))).V).Put("leaves", NewObj(4).Put("hs", ((V)(20D))).Put("hw", ((V)(0.34))).Put("hh", ((V)(10D))).Put("k", ((V)("soft"))).V).Put("mud", NewObj(5).Put("hs", ((V)(50D))).Put("hw", ((V)(0.44))).Put("hh", ((V)(3D))).Put("k", ((V)("mud"))).Put("flat", ((V)(1D))).V).Put("slick", NewObj(5).Put("hs", ((V)(50D))).Put("hw", ((V)(0.42))).Put("hh", ((V)(3D))).Put("k", ((V)("boost"))).Put("flat", ((V)(1D))).V).Put("gold", NewObj(5).Put("hs", ((V)(30D))).Put("hw", ((V)(0.4))).Put("hh", ((V)(3D))).Put("k", ((V)("gold"))).Put("flat", ((V)(1D))).V).Put("ramp", NewObj(5).Put("hs", ((V)(26D))).Put("hw", ((V)(0.95))).Put("hh", ((V)(18D))).Put("k", ((V)("ramp"))).Put("flat", ((V)(1D))).V).V;
LOOK_62 = NewObj(3).Put("rainbow", NewObj(12).Put("bands", Arr(((V)("#ff7a8a")), ((V)("#ffa95a")), ((V)("#ffdc5a")), ((V)("#7fd870")), ((V)("#5cb8ff")), ((V)("#a98bff")))).Put("top", ((V)("#ffffff"))).Put("face", ((V)("#e6e0f6"))).Put("side", ((V)("#cfc6ec"))).Put("seam", ((V)("#ffffff"))).Put("shine", ((V)("#ffffff"))).Put("deck", ((V)("#c9b8f2"))).Put("post", ((V)("#ffffff"))).Put("postD", ((V)("#a89ad0"))).Put("boost", ((V)(1D))).Put("hit", ((V)(1D))).Put("steer", ((V)(1.1))).V).Put("gold", NewObj(12).Put("bands", Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e")))).Put("top", ((V)("#fff2c0"))).Put("face", ((V)("#e8b43a"))).Put("side", ((V)("#cf9a24"))).Put("seam", ((V)("#fff6d0"))).Put("shine", ((V)("#ffffff"))).Put("deck", ((V)("#f3d27a"))).Put("post", ((V)("#f4f6fb"))).Put("postD", ((V)("#b9a060"))).Put("boost", ((V)(1.12))).Put("hit", ((V)(1D))).Put("steer", ((V)(1D))).V).Put("wood", NewObj(12).Put("planks", Arr(((V)("#d9a066")), ((V)("#cd9358")))).Put("top", ((V)("#e8b67c"))).Put("face", ((V)("#b47740"))).Put("side", ((V)("#9a6232"))).Put("seam", ((V)("#9a6232"))).Put("shine", ((V)("#fff2dc"))).Put("deck", ((V)("#e2ad74"))).Put("post", ((V)("#a46c3a"))).Put("postD", ((V)("#6b4426"))).Put("boost", ((V)(1D))).Put("hit", ((V)(0.85))).Put("steer", ((V)(1D))).V).V;
ICON_63 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
ART_64 = NewObj(11).Put("rock", Fn((V _arrowThis257, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true)).Put("gnome", Fn((V _arrowThis264, int _argc258, V _a260, V _a261, V _a262, V _a263, V[] _rest259) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true)).Put("hay", Fn((V _arrowThis271, int _argc265, V _a267, V _a268, V _a269, V _a270, V[] _rest266) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true)).Put("log", Fn((V _arrowThis278, int _argc272, V _a274, V _a275, V _a276, V _a277, V[] _rest273) => {
V a_279 = default;
V b_280 = default;
a_279 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-38D))), ((V)(9D)));
b_280 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(9D)));
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(30D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M").V(Call(P2_30, V.Undef, a_279)).S("L").V(Call(P2_30, V.Undef, b_280)).S("\" stroke=\"#7a4a26\" stroke-width=\"20\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, a_279)).S("L").V(Call(P2_30, V.Undef, b_280)).S("\" stroke=\"#a46c3a\" stroke-width=\"15\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetIdx(a_279, 0D), ((V)(8D))), ((V)((ToNum(GetIdx(a_279, 1D)) - 7D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_280, 0D)) - 4D))), ((V)((ToNum(GetIdx(b_280, 1D)) - 6D)))))).S("\" stroke=\"#c48a52\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetIdx(a_279, 0D), ((V)(12D))), Add(GetIdx(a_279, 1D), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_280, 0D)) - 10D))), Add(GetIdx(b_280, 1D), ((V)(3D)))))).S("\" stroke=\"#7a4a26\" stroke-width=\"1.8\" stroke-linecap=\"round\" opacity=\"0.7\"/>").S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetIdx(a_279, 0D))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetIdx(a_279, 1D))).S("\" rx=\"7\" ry=\"9.5\" transform=\"rotate(-24 ").V(InvokeC(Call(P2_30, V.Undef, a_279), "replace", ref _ic[14], ((V)(" ")), ((V)(" ")))).S(")\" fill=\"#f0c98e\" stroke=\"#7a4a26\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetIdx(a_279, 0D))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetIdx(a_279, 1D))).S("\" rx=\"3.4\" ry=\"5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_279)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.4\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_280, 0D)) - 14D))), ((V)((ToNum(GetIdx(b_280, 1D)) - 9D)))))).S("q3 -9 9 -8\" stroke=\"#6fbf55\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(b_280, 0D)) - 5D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(b_280, 1D)) - 17D))))).S("\" rx=\"4\" ry=\"2.4\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true)).Put("bucket", Fn((V _arrowThis287, int _argc281, V _a283, V _a284, V _a285, V _a286, V[] _rest282) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(13D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<g class=\"ygs-tip\">").V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(9D)), ((V)("fill=\"#f1d48a\"")))).S("<path d=\"M-10 -20L10 -20L8 0L-8 0Z\" fill=\"#4fc6c0\" stroke=\"#24877f\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><ellipse cy=\"-20\" rx=\"10\" ry=\"3.4\" fill=\"#2e9e96\" stroke=\"#24877f\" stroke-width=\"1.6\"/><path d=\"M-10 -20Q0 -34 10 -20\" stroke=\"#ff7a8a\" stroke-width=\"2.2\" fill=\"none\"/><path d=\"M-9 -12H9\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.7\"/></g>").End()));
}, 0, "bucket", true)).Put("sand", Fn((V _arrowThis294, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 2C-20 -8 -8 -13 0 -13C10 -13 20 -8 24 2Z\" fill=\"#f1d48a\" stroke=\"#c9a456\" stroke-width=\"1.8\"/><path d=\"M-10 -6h3M2 -9h3M10 -3h3M-3 -2h3\" stroke=\"#c9a456\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M6 -10L14 -26\" stroke=\"#ff7a8a\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M12 -30L18 -26L14 -20L9 -24Z\" fill=\"#ffb84a\" stroke=\"#d07a20\" stroke-width=\"1.2\"/></g>").End()));
}, 0, "sand", true)).Put("leaves", Fn((V _arrowThis301, int _argc295, V _a297, V _a298, V _a299, V _a300, V[] _rest296) => {
JsStrBuf s_302 = null;
s_302 = new JsStrBuf(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.15\"")))).S("<g class=\"ygs-pop\">").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-2D))), ((V)("#ff9a3a")), ((V)(20D))), Arr(((V)((-2D))), ((V)((-6D))), ((V)("#ffcf3a")), ((V)((-30D)))), Arr(((V)(10D)), ((V)((-1D))), ((V)("#e8623a")), ((V)(60D))), Arr(((V)((-6D))), ((V)(2D)), ((V)("#ffb84a")), ((V)(100D))), Arr(((V)(4D)), ((V)((-10D))), ((V)("#d9482a")), ((V)((-70D)))), Arr(((V)(16D)), ((V)((-6D))), ((V)("#ffd84a")), ((V)(10D))), Arr(((V)((-18D))), ((V)((-8D))), ((V)("#e8623a")), ((V)(140D)))), "forEach", ref _ic[15], Fn((V _arrowThis318, int _argc303, V _a305, V _a306, V _a307, V _a308, V[] _rest304) => {
V x_311 = default;
V y_313 = default;
V c_315 = default;
V r_317 = default;
{ V _t309 = ListOf(_a305);
{ V _t310 = GetIdx(_t309, 0D);
x_311 = _t310; }
{ V _t312 = GetIdx(_t309, 1D);
y_313 = _t312; }
{ V _t314 = GetIdx(_t309, 2D);
c_315 = _t314; }
{ V _t316 = GetIdx(_t309, 3D);
r_317 = _t316; }
}
s_302.S("<path transform=\"translate(").V(x_311).S(" ").V(y_313).S(") rotate(").V(r_317).S(")\" d=\"M-8 0Q-3 -6 4 -5Q9 -2 8 0Q4 5 -3 4Q-7 3 -8 0Z\" fill=\"").V(c_315).S("\" stroke=\"#9a3a1a\" stroke-width=\"1\"/>");
return default;
}, 1, "", true));
return ((V)(string.Concat(s_302.Str, "</g>")));
return default;
}, 0, "leaves", true)).Put("mud", Fn((V _arrowThis326, int _argc319, V it_325, V _a322, V _a323, V _a324, V[] _rest320) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_61, "mud", ref _ic[16]), "hs", ref _ic[17]), ((V)((ToNum(GetC(GetC(DEF_61, "mud", ref _ic[18]), "hw", ref _ic[19])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_325, "s", ref _ic[20])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_61, "mud", ref _ic[21]), "hs", ref _ic[22])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_61, "mud", ref _ic[23]), "hw", ref _ic[24])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_325, "s", ref _ic[25])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true)).Put("slick", Fn((V _arrowThis334, int _argc327, V it_333, V _a330, V _a331, V _a332, V[] _rest328) => {
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_61, "slick", ref _ic[26]), "hs", ref _ic[27]), ((V)((ToNum(GetC(GetC(DEF_61, "slick", ref _ic[28]), "hw", ref _ic[29])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_333, "s", ref _ic[30])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true)).Put("gold", Fn((V _arrowThis341, int _argc335, V _a337, V _a338, V _a339, V _a340, V[] _rest336) => {
JsStrBuf s_342 = null;
s_342 = new JsStrBuf(JsStrBuf.Begin().S("<path class=\"ygs-glow\" d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-34D))), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)(24D))), Call(G3_31, V.Undef, ((V)((-34D))), ((V)(24D)))))).S("\" fill=\"#ffe36e\" stroke=\"#d79a22\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>").End());
InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "forEach", ref _ic[31], Fn((V _arrowThis350, int _argc343, V d_349, V _a346, V _a347, V _a348, V[] _rest344) => {
s_342.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_349) - 9D))), ((V)((-14D)))), Call(G3_31, V.Undef, Add(d_349, ((V)(5D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_349) - 9D))), ((V)(14D))), Call(G3_31, V.Undef, ((V)((ToNum(d_349) - 3D))), ((V)(14D))), Call(G3_31, V.Undef, Add(d_349, ((V)(11D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_349) - 3D))), ((V)((-14D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
return ((V)(s_342.Str));
return default;
}, 0, "gold", true)).Put("ramp", Fn((V _arrowThis357, int _argc351, V _a353, V _a354, V _a355, V _a356, V[] _rest352) => {
double w_358 = 0;
V top_359 = default;
JsStrBuf s_360 = null;
w_358 = (0.95 * HW_28);
top_359 = Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_358))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_358))), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_358)), ((V)(18D))), Call(G3_31, V.Undef, ((V)((-30D))), ((V)(w_358)), ((V)(0D))));
s_360 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_358))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_358))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_358))), ((V)(18D)))))).S("\" fill=\"#9a6232\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>").S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_358))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_358)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_358)), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_358))), ((V)(18D)))))).S("\" fill=\"#b47740\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"").V(Call(poly_32, V.Undef, top_359)).S("\" fill=\"#e2ad74\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>").End());
{
double i_361 = 0;
i_361 = 1D;
while (true) {
if (!((i_361 < 4D))) break;
double ds_363 = 0;
ds_363 = ((-30D) + (i_361 * 15D));
s_360.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_363)), ((V)((-w_358))), ((V)(((ds_363 + 30D) * 0.3)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_363)), ((V)(w_358)), ((V)(((ds_363 + 30D) * 0.3)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>");
i_361++;
}
}
return ((V)(JsStrBuf.Begin().S(s_360.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-8D))), ((V)((-10D))), ((V)(6.6))), Call(G3_31, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(11.4))), Call(G3_31, V.Undef, ((V)((-8D))), ((V)(10D)), ((V)(6.6)))))).S("\" fill=\"#ffd84a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>").End()));
return default;
}, 0, "ramp", true)).V;
tree_65 = Fn((V _arrowThis373, int _argc364, V k_370, V c1_371, V c2_372, V _a369, V[] _rest365) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_370)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_370)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_370)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_370)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_370)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _ic[32], Fn((V _arrowThis387, int _argc374, V _a376, V _a377, V _a378, V _a379, V[] _rest375) => {
V x_382 = default;
V y_384 = default;
V r_386 = default;
{ V _t380 = ListOf(_a376);
{ V _t381 = GetIdx(_t380, 0D);
x_382 = _t381; }
{ V _t383 = GetIdx(_t380, 1D);
y_384 = _t383; }
{ V _t385 = GetIdx(_t380, 2D);
r_386 = _t385; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_382) * ToNum(k_370)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_384) * ToNum(k_370)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_386) * ToNum(k_370)))))).S("\" fill=\"").V(c1_371).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[33], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_370)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_370)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_370)))))).S("\" fill=\"").V(c2_372).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_370)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_370)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_370)))))).S("\" fill=\"").V(c2_372).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_66 = Fn((V _arrowThis396, int _argc388, V k_394, V c_395, V _a392, V _a393, V[] _rest389) => {
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_394)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _ic[34], Fn((V _arrowThis410, int _argc397, V _a399, V _a400, V _a401, V _a402, V[] _rest398) => {
V x_405 = default;
V y_407 = default;
V r_409 = default;
{ V _t403 = ListOf(_a399);
{ V _t404 = GetIdx(_t403, 0D);
x_405 = _t404; }
{ V _t406 = GetIdx(_t403, 1D);
y_407 = _t406; }
{ V _t408 = GetIdx(_t403, 2D);
r_409 = _t408; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_405) * ToNum(k_394)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_407) * ToNum(k_394)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_409) * ToNum(k_394)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _ic[35], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_394)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_394)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_394)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_395) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _ic[36], Fn((V _arrowThis422, int _argc411, V _a413, V _a414, V _a415, V _a416, V[] _rest412) => {
V x_419 = default;
V y_421 = default;
{ V _t417 = ListOf(_a413);
{ V _t418 = GetIdx(_t417, 0D);
x_419 = _t418; }
{ V _t420 = GetIdx(_t417, 1D);
y_421 = _t420; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_419) * ToNum(k_394)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_421) * ToNum(k_394)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_394)))))).S("\" fill=\"").V(c_395).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[37], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_67 = Fn((V _arrowThis430, int _argc423, V sd_429, V _a426, V _a427, V _a428, V[] _rest424) => {
V R_431 = default;
JsStrBuf s_432 = null;
R_431 = Call(rnd_37, V.Undef, sd_429);
s_432 = JsStrBuf.Local("");
{
double i_433 = 0;
i_433 = 0D;
while (true) {
if (!((i_433 < 5D))) break;
double x_435 = 0;
double y_436 = 0;
double h_437 = 0;
V c_438 = default;
x_435 = ((ToNum(Call(R_431, V.Undef)) - 0.5) * 30D);
y_436 = ((ToNum(Call(R_431, V.Undef)) - 0.5) * 10D);
h_437 = (8D + (ToNum(Call(R_431, V.Undef)) * 8D));
c_438 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_433 % 5D));
s_432.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_435)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_436)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_436 - h_437))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_439 = 0;
j_439 = 0D;
while (true) {
if (!((j_439 < 5D))) break;
s_432.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_435 + (FdLibm.Cos((j_439 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_436 - h_437) + (FdLibm.Sin((j_439 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_438).S("\"/>");
j_439++;
}
}
s_432.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_435)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_436 - h_437))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_433++;
}
}
return ((V)(s_432.Str));
return default;
}, 1, "", true);
pinwheel_68 = Fn((V _arrowThis448, int _argc441, V c_447, V _a444, V _a445, V _a446, V[] _rest442) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _ic[38], Fn((V _arrowThis457, int _argc449, V a_455, V i_456, V _a453, V _a454, V[] _rest450) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_455).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_447, ((V)("#ffffff")), c_447, ((V)("#ffd84a"))), i_456)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _ic[39], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_69 = Fn((V _arrowThis464, int _argc458, V _a460, V _a461, V _a462, V _a463, V[] _rest459) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_70 = Fn((V _arrowThis471, int _argc465, V _a467, V _a468, V _a469, V _a470, V[] _rest466) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_71 = Fn((V _arrowThis478, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_72 = Fn((V _arrowThis485, int _argc479, V _a481, V _a482, V _a483, V _a484, V[] _rest480) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_73 = Fn((V _arrowThis492, int _argc486, V _a488, V _a489, V _a490, V _a491, V[] _rest487) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(10D)))).V, "map", ref _ic[40], Fn((V _arrowThis501, int _argc493, V __499, V i_500, V _a497, V _a498, V[] _rest494) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_500) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _ic[41], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_74 = Fn((V _arrowThis508, int _argc502, V _a504, V _a505, V _a506, V _a507, V[] _rest503) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_75 = Fn((V _arrowThis515, int _argc509, V _a511, V _a512, V _a513, V _a514, V[] _rest510) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_76 = Fn((V _arrowThis522, int _argc516, V _a518, V _a519, V _a520, V _a521, V[] _rest517) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_77 = Fn((V _arrowThis529, int _argc523, V _a525, V _a526, V _a527, V _a528, V[] _rest524) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_78 = Fn((V _arrowThis537, int _argc530, V len_536, V _a533, V _a534, V _a535, V[] _rest531) => {
V s_538 = default;
V a_539 = default;
V b_540 = default;
V a2_541 = default;
V b2_542 = default;
s_538 = Call(gEl_35, V.Undef, ((V)((ToNum(len_536) / 2D))), ((V)(3D)), ((V)((ToNum(len_536) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_539 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_540 = Call(G3_31, V.Undef, len_536, ((V)(0D)), ((V)(9D)));
a2_541 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_542 = Call(G3_31, V.Undef, len_536, ((V)(0D)), ((V)(18D)));
s_538 = ((V)(JsStrBuf.Begin().V(s_538).S("<path d=\"M").V(Call(P2_30, V.Undef, a_539)).S("L").V(Call(P2_30, V.Undef, b_540)).S("M").V(Call(P2_30, V.Undef, a2_541)).S("L").V(Call(P2_30, V.Undef, b2_542)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_543 = 0;
d_543 = 0D;
while (true) {
if (!(Le(((V)(d_543)), len_536))) break;
Tup q_545 = default;
q_545 = CallT(G3_31, V.Undef, ((V)(d_543)), ((V)(0D)), ((V)(0D)));
s_538 = ((V)(JsStrBuf.Begin().V(s_538).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_545.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_545.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_545.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_545.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_545.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_545.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_545.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_545.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_543 = (d_543 + 14D);
}
}
return s_538;
return default;
}, 1, "", true);
bed_79 = Fn((V _arrowThis553, int _argc546, V sd_552, V _a549, V _a550, V _a551, V[] _rest547) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_552)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_67, V.Undef, sd_552)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _ic[841], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_63).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: drag up or down (or use the arrow keys) to switch sides.")), ((V)("Splash slicks and gold arrows speed you up. Rocks, gnomes, hay, mud and sand slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(NewObj(2).Put("id", ((V)("rainbow"))).Put("label", ((V)("Rainbow"))).V, NewObj(2).Put("id", ((V)("gold"))).Put("label", ((V)("Gold"))).V, NewObj(2).Put("id", ((V)("wood"))).Put("label", ((V)("Wooden"))).V)).Put("make", Fn((V _self554, int _argc555, V ctx_561, V _a558, V _a559, V _a560, V[] _rest556) => {
V bg_562 = default;
V fg_563 = default;
V W_564 = default;
V H_565 = default;
V look_566 = default;
V slideBg_567 = default;
V wB_568 = default;
V gStart_569 = default;
V gGround_570 = default;
V gEnd_571 = default;
V gDecal_572 = default;
V gShadow_573 = default;
V gBack_574 = default;
V scB_575 = default;
V wF_576 = default;
V gStartF_577 = default;
V gNear_578 = default;
V gEndF_579 = default;
V gFront_580 = default;
V scF_581 = default;
V speedL_582 = default;
V hud_583 = default;
V meSh_584 = default;
V stands_585 = default;
V riderD_586 = default;
V sortIn_587 = default;
V addStand_588 = default;
V dropStand_589 = default;
V chunks_590 = default;
V Lp_591 = default;
V post_592 = default;
V surface_593 = default;
V farSide_594 = default;
V farWall_595 = default;
V nearSide_596 = default;
V buildChunk_597 = default;
V dropChunk_598 = default;
V ensure_599 = default;
V buildStatic_600 = default;
V items_601 = default;
double nextI_602 = 0;
V alive_603 = default;
V gen_604 = default;
V spawn_605 = default;
V despawn_606 = default;
V feed_607 = default;
V sp_608 = default;
V ARC_609 = default;
double arcL_610 = 0;
V spArc_611 = default;
V spTx_612 = default;
V tierG_613 = default;
V tierR_614 = default;
V tierTx_615 = default;
V pg_616 = default;
V pgF_617 = default;
V pgD_618 = default;
V lines_619 = default;
V flash_620 = default;
V AU_621 = default;
V windOn_622 = default;
V windSet_623 = default;
V windOff_624 = default;
V me_625 = default;
Tup C0_626 = default;
Tup C1_627 = default;
double Z0_628 = 0;
V tNow_629 = default;
V friends_630 = default;
V pool_631 = default;
V st_632 = default;
V scr_633 = default;
V reset_634 = default;
V drag_635 = default;
V api_636 = default;
V botSteer_637 = default;
V hits_638 = default;
V launch_639 = default;
V transition_640 = default;
V poolScene_641 = default;
V camera_642 = default;
V place_643 = default;
V hud__644 = default;
if (_self554.IsNullish) _self554 = GlobalV;
sortIn_587 = Fn((V _self645, int _argc646, V o_652, V fr_653, V _a650, V _a651, V[] _rest647) => {
V par_654 = default;
V @ref_655 = default;
if (_self645.IsNullish) _self645 = GlobalV;
par_654 = (Truthy(fr_653) ? gFront_580 : gBack_574);
@ref_655 = V.Null;
{
V c_656 = default;
c_656 = GetC(par_654, "firstChild", ref _ic[42]);
while (true) {
if (!(Truthy(c_656))) break;
if (Gt(GetC(c_656, "_d", ref _ic[43]), GetC(o_652, "d", ref _ic[44]))) {
@ref_655 = c_656;
break;
}
c_656 = GetC(c_656, "nextSibling", ref _ic[45]);
}
}
Set(GetC(o_652, "el", ref _ic[47]), "_d", GetC(o_652, "d", ref _ic[46]));
InvokeC(par_654, "insertBefore", ref _ic[49], GetC(o_652, "el", ref _ic[48]), @ref_655);
Set(o_652, "fr", fr_653);
return default;
}, 2, "sortIn", false);
addStand_588 = Fn((V _self658, int _argc659, V html_665, V s_666, V l_667, V h_668, V[] _rest660) => {
V el_669 = default;
V o_670 = default;
if (_self658.IsNullish) _self658 = GlobalV;
el_669 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_666, l_667, (h_668 is var _t671 && Truthy(_t671) ? _t671 : ((V)(0D)))))).S(")").End()))).V);
Set(el_669, "innerHTML", html_665);
o_670 = NewObj(3).Put("el", el_669).Put("d", CallT(Wp_29, V.Undef, s_666, l_667, ((V)(0D))).Get(1)).Put("fr", V.Null).V;
InvokeC(stands_585, "push", ref _ic[50], o_670);
Call(sortIn_587, V.Undef, o_670, (Gt(GetC(o_670, "d", ref _ic[51]), riderD_586) ? V.True : V.False));
return o_670;
return default;
}, 4, "addStand", false);
dropStand_589 = Fn((V _self672, int _argc673, V o_679, V _a676, V _a677, V _a678, V[] _rest674) => {
V i_680 = default;
if (_self672.IsNullish) _self672 = GlobalV;
InvokeC(GetC(o_679, "el", ref _ic[52]), "remove", ref _ic[53]);
i_680 = InvokeC(stands_585, "indexOf", ref _ic[54], o_679);
if (GeN(i_680, 0D)) {
InvokeC(stands_585, "splice", ref _ic[55], i_680, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_593 = Fn((V _self681, int _argc682, V a_688, V b_689, V _a686, V _a687, V[] _rest683) => {
V L_690 = default;
JsStrBuf d_691 = null;
V R_692 = default;
if (_self681.IsNullish) _self681 = GlobalV;
L_690 = GetK(LOOK_62, look_566);
d_691 = new JsStrBuf("");
if (Le(b_689, a_688)) {
return ((V)(d_691.Str));
}
if (Truthy(GetC(L_690, "bands", ref _ic[56]))) {
V n_693 = default;
n_693 = GetC(GetC(L_690, "bands", ref _ic[57]), "length", ref _ic[58]);
InvokeC(GetC(L_690, "bands", ref _ic[59]), "forEach", ref _ic[60], Fn((V _arrowThis702, int _argc694, V c_700, V i_701, V _a698, V _a699, V[] _rest695) => {
d_691.S("<path d=\"").V(Call(quad_33, V.Undef, a_688, b_689, ((V)(((-1D) + ((2D * ToNum(i_701)) / ToNum(n_693))))), ((V)(((-1D) + ((2D * ToNum(Add(i_701, ((V)(1D))))) / ToNum(n_693))))), ((V)(SH_48)))).S("\" fill=\"").V(c_700).S("\" stroke=\"").V(c_700).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_703 = 0;
s_703 = (System.Math.Floor((ToNum(a_688) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_703)), b_689))) break;
double x0_705 = 0;
double x1_706 = 0;
x0_705 = Max(s_703, ToNum(a_688));
x1_706 = Min((s_703 + 36D), ToNum(b_689));
d_691.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_705)), ((V)(x1_706)), ((V)((-1D))), ((V)(1D)), ((V)(SH_48)))).S("\" fill=\"").V(GetIdx(GetC(L_690, "planks", ref _ic[61]), ((double)(ToInt32(Round((s_703 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_690, "seam", ref _ic[62])).S("\" stroke-width=\"1\"/>");
s_703 = (s_703 + 36D);
}
}
}
{
double s_707 = 0;
s_707 = (System.Math.Ceiling((ToNum(a_688) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_707)), b_689))) break;
V seam_709 = default;
seam_709 = (((s_707 % 150D) == 0D) ? V.True : V.False);
d_691.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_707)), ((V)((-1D))), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_707)), ((V)(1D)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_690, "seam", ref _ic[63])).S("\" stroke-width=\"").N((Truthy(seam_709) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_709) ? 0.6 : 0.35)).S("\"/>");
s_707 = (s_707 + 50D);
}
}
R_692 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_688)) + 7D))));
{
double k_710 = 0;
k_710 = 0D;
while (true) {
if (!((k_710 < 4D))) break;
V s_712 = default;
double l_713 = 0;
s_712 = Add(a_688, ((V)((ToNum(Call(R_692, V.Undef)) * (ToNum(b_689) - ToNum(a_688))))));
l_713 = ((-0.8) + (ToNum(Call(R_692, V.Undef)) * 1.6));
if (Lt(Add(s_712, ((V)(40D))), b_689)) {
d_691.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_712, ((V)(l_713)), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, Add(Add(s_712, ((V)(26D))), ((V)((ToNum(Call(R_692, V.Undef)) * 20D)))), ((V)(l_713)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_690, "shine", ref _ic[64])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_710++;
}
}
return ((V)(d_691.Str));
return default;
}, 2, "surface", false);
farSide_594 = Fn((V _self714, int _argc715, V a_721, V b_722, V _a719, V _a720, V[] _rest716) => {
V L_723 = default;
JsStrBuf d_724 = null;
if (_self714.IsNullish) _self714 = GlobalV;
L_723 = GetK(LOOK_62, look_566);
d_724 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_721, b_722, ((V)((-1.1))), ((V)(1.1)), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.14\"/>").End());
{
double x_725 = 0;
x_725 = (System.Math.Ceiling((ToNum(a_721) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(x_725)), b_722))) break;
d_724.V(Call(post_592, V.Undef, L_723, ((V)(x_725)), ((V)(1.06)), ((V)(0D)), ((V)((SH_48 - 6D))), ((V)(5D))));
if (((((x_725 / 70D) % 2D) == 0D) && ((x_725 + 70D) <= RS_46))) {
d_724.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(x_725)), ((V)(1.06)), ((V)(6D))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)((x_725 + 70D))), ((V)(1.06)), ((V)((SH_48 - 12D)))))).S("\" stroke=\"").V(GetC(L_723, "postD", ref _ic[65])).S("\" stroke-width=\"2.6\" opacity=\"0.7\"/>");
}
x_725 = (x_725 + 70D);
}
}
return ((V)(d_724.Str));
return default;
}, 2, "farSide", false);
nearSide_596 = Fn((V _self727, int _argc728, V a_734, V b_735, V _a732, V _a733, V[] _rest729) => {
V L_736 = default;
JsStrBuf d_737 = null;
if (_self727.IsNullish) _self727 = GlobalV;
L_736 = GetK(LOOK_62, look_566);
d_737 = JsStrBuf.Local("");
{
double x_738 = 0;
x_738 = (System.Math.Ceiling((ToNum(a_734) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(x_738)), b_735))) break;
d_737.V(Call(post_592, V.Undef, L_736, ((V)(x_738)), ((V)((-1.06))), ((V)(0D)), ((V)((SH_48 - 6D))), ((V)(5D))));
x_738 = (x_738 + 70D);
}
}
return ((V)(JsStrBuf.Begin().S(d_737.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, a_734, ((V)((-1.12))), ((V)((SH_48 - 9D)))), Call(Wp_29, V.Undef, b_735, ((V)((-1.12))), ((V)((SH_48 - 9D)))), Call(Wp_29, V.Undef, b_735, ((V)((-1.12))), ((V)((SH_48 + WH_49)))), Call(Wp_29, V.Undef, a_734, ((V)((-1.12))), ((V)((SH_48 + WH_49))))))).S("\" fill=\"").V(GetC(L_736, "side", ref _ic[66])).S("\"/><path d=\"").V(Call(quad_33, V.Undef, a_734, b_735, ((V)((-1.12))), ((V)((-1D))), ((V)((SH_48 + WH_49))))).S("\" fill=\"").V(GetC(L_736, "top", ref _ic[67])).S("\" stroke=\"").V(GetC(L_736, "side", ref _ic[68])).S("\" stroke-width=\"1\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_734, ((V)((-1.12))), ((V)((SH_48 - 9D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, b_735, ((V)((-1.12))), ((V)((SH_48 - 9D)))))).S("\" stroke=\"#000\" stroke-opacity=\"0.15\" stroke-width=\"2\"/>").End()));
return default;
}, 2, "nearSide", false);
buildChunk_597 = Fn((V _self740, int _argc741, V i_747, V _a744, V _a745, V _a746, V[] _rest742) => {
double s0_748 = 0;
double s1_749 = 0;
V R_750 = default;
V sec_751 = default;
JsStrBuf d_752 = null;
JsStrBuf dn_753 = null;
V clear_754 = default;
V g_755 = default;
V @ref_756 = default;
V gn_757 = default;
V st_758 = default;
double n_759 = 0;
if (_self740.IsNullish) _self740 = GlobalV;
s0_748 = (ToNum(i_747) * CS_44);
s1_749 = (s0_748 + CS_44);
R_750 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_747) * 37D)))));
sec_751 = Call(secAt_57, V.Undef, ((V)(s0_748)));
d_752 = JsStrBuf.Local("");
dn_753 = JsStrBuf.Local("");
clear_754 = Fn((V _arrowThis768, int _argc760, V s_766, V lp_767, V _a764, V _a765, V[] _rest761) => {
return ((((LtN(s_766, 60D) && GtN(s_766, (T0_53 - 170D))) && GtN(lp_767, (-170D))) && LtN(lp_767, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_769 = 0;
k_769 = 0D;
while (true) {
if (!((k_769 < 4D))) break;
double s_771 = 0;
double lp_772 = 0;
s_771 = (s0_748 + (ToNum(Call(R_750, V.Undef)) * CS_44));
lp_772 = ((k_769 > 1D) ? ((-90D) - (ToNum(Call(R_750, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_750, V.Undef)) * 380D)));
if (Truthy(Call(clear_754, V.Undef, ((V)(s_771)), ((V)(lp_772))))) {
goto _cont770;
}
d_752.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_750, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_750, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_769)), i_747))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_771)), Call(Lp_591, V.Undef, ((V)(lp_772))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_769) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont770: ;
k_769++;
}
}
{
double k_773 = 0;
k_773 = 0D;
while (true) {
if (!((k_773 < 26D))) break;
double s_775 = 0;
double lp_776 = 0;
Tup p_777 = default;
double q_778 = 0;
s_775 = (s0_748 + (ToNum(Call(R_750, V.Undef)) * CS_44));
lp_776 = ((k_773 < 11D) ? ((-75D) - (ToNum(Call(R_750, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_750, V.Undef)) * 420D)));
p_777 = CallT(Wp_29, V.Undef, ((V)(s_775)), Call(Lp_591, V.Undef, ((V)(lp_776))), ((V)(0D)));
q_778 = (0.8 + (ToNum(Call(R_750, V.Undef)) * 0.5));
if (Truthy(Call(clear_754, V.Undef, ((V)(s_775)), ((V)(lp_776))))) {
goto _cont774;
}
d_752.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_777.Get(0)) - (4D * q_778)))))).S(" ").V(Call(r2_20, V.Undef, p_777.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_778))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_778))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_778))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_778))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_778))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_778))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_778))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_778))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont774: ;
k_773++;
}
}
{
double k_779 = 0;
k_779 = 0D;
while (true) {
if (!((k_779 < 8D))) break;
double s_781 = 0;
double lp_782 = 0;
Tup p_783 = default;
V c_784 = default;
s_781 = (s0_748 + (ToNum(Call(R_750, V.Undef)) * CS_44));
lp_782 = (LtN(Call(R_750, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_750, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_750, V.Undef)) * 380D)));
p_783 = CallT(Wp_29, V.Undef, ((V)(s_781)), Call(Lp_591, V.Undef, ((V)(lp_782))), ((V)(0D)));
c_784 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_779 % 4D));
if (Truthy(Call(clear_754, V.Undef, ((V)(s_781)), ((V)(lp_782))))) {
goto _cont780;
}
{
double j_785 = 0;
j_785 = 0D;
while (true) {
if (!((j_785 < 5D))) break;
d_752.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_783.Get(0), ((V)((FdLibm.Cos((j_785 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_783.Get(1), ((V)((FdLibm.Sin((j_785 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_784).S("\"/>");
j_785++;
}
}
_cont780: ;
k_779++;
}
}
if (SEqS(sec_751, "farm")) {
{
double k_787 = 0;
k_787 = 0D;
while (true) {
if (!((k_787 < 2D))) break;
double s_789 = 0;
double lp_790 = 0;
s_789 = (s0_748 + (ToNum(Call(R_750, V.Undef)) * CS_44));
lp_790 = (120D + (ToNum(Call(R_750, V.Undef)) * 200D));
d_752.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_787)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_789)), Call(Lp_591, V.Undef, ((V)(lp_790))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_787++;
}
}
}
if (((s0_748 < RS_46) && (s1_749 > SD0_54))) {
double a_791 = 0;
double b_792 = 0;
a_791 = Max(s0_748, SD0_54);
b_792 = Min(s1_749, RS_46);
d_752.V(Add(Add(Call(farSide_594, V.Undef, ((V)(a_791)), ((V)(b_792))), Call(surface_593, V.Undef, ((V)(a_791)), ((V)(b_792)))), Call(farWall_595, V.Undef, ((V)(a_791)), ((V)(b_792)))));
dn_753.V(Call(nearSide_596, V.Undef, ((V)(a_791)), ((V)(b_792))));
}
g_755 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
Set(g_755, "innerHTML", ((V)(d_752.Str)));
Set(g_755, "_i", i_747);
@ref_756 = V.Null;
{
V c_793 = default;
c_793 = GetC(gGround_570, "firstChild", ref _ic[69]);
while (true) {
if (!(Truthy(c_793))) break;
if (Gt(GetC(c_793, "_i", ref _ic[70]), i_747)) {
@ref_756 = c_793;
break;
}
c_793 = GetC(c_793, "nextSibling", ref _ic[71]);
}
}
InvokeC(gGround_570, "insertBefore", ref _ic[72], g_755, @ref_756);
gn_757 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
Set(gn_757, "innerHTML", ((V)(dn_753.Str)));
Set(gn_757, "_i", i_747);
@ref_756 = V.Null;
{
V c_795 = default;
c_795 = GetC(gNear_578, "firstChild", ref _ic[73]);
while (true) {
if (!(Truthy(c_795))) break;
if (Gt(GetC(c_795, "_i", ref _ic[74]), i_747)) {
@ref_756 = c_795;
break;
}
c_795 = GetC(c_795, "nextSibling", ref _ic[75]);
}
}
InvokeC(gNear_578, "insertBefore", ref _ic[76], gn_757, @ref_756);
st_758 = Arr();
n_759 = (8D + System.Math.Floor((ToNum(Call(R_750, V.Undef)) * 4D)));
{
double k_797 = 0;
k_797 = 0D;
while (true) {
if (!((k_797 < n_759))) break;
double s_799 = 0;
V far_800 = default;
V r_801 = default;
V html_802 = default;
V lp_803 = default;
s_799 = (s0_748 + (ToNum(Call(R_750, V.Undef)) * CS_44));
far_800 = (LtN(Call(R_750, V.Undef), 0.62) ? V.True : V.False);
r_801 = Call(R_750, V.Undef);
html_802 = V.Undef;
lp_803 = V.Undef;
if (Truthy(far_800)) {
lp_803 = ((V)((95D + (ToNum(Call(R_750, V.Undef)) * 380D))));
html_802 = (SEqS(sec_751, "farm") ? (LtN(r_801, 0.4) ? Call(haystack_72, V.Undef) : (LtN(r_801, 0.75) ? Call(sunflower_73, V.Undef) : Call(tree_65, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a"))))) : (SEqS(sec_751, "sprinkle") ? (LtN(r_801, 0.45) ? Call(sprinkler_69, V.Undef) : (LtN(r_801, 0.7) ? Call(pinwheel_68, V.Undef, ((V)("#5cb8ff"))) : Call(tree_65, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_751, "garden") ? (LtN(r_801, 0.3) ? Call(birdhouse_70, V.Undef) : (LtN(r_801, 0.55) ? Call(bush_66, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_801, 0.65) && GtN(lp_803, 200D)) ? Call(shed_71, V.Undef) : Call(tree_65, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_801, 0.5) ? Call(tree_65, V.Undef, ((V)((0.8 + (ToNum(Call(R_750, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_801, 0.75) ? Call(bush_66, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_68, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_803 = ((V)(((-85D) - (ToNum(Call(R_750, V.Undef)) * 30D))));
html_802 = (LtN(r_801, 0.45) ? Call(flowers_67, V.Undef, ((V)(((ToNum(i_747) * 7D) + k_797)))) : (LtN(r_801, 0.55) ? ((V)(JsStrBuf.Begin().S("<g transform=\"scale(0.55)\">").V(InvokeC(ART_64, "rock", ref _ic[77])).S("</g>").End())) : (LtN(r_801, 0.65) ? Call(pinwheel_68, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_797 % 3D))) : ((V)("")))));
if (GeN(r_801, 0.65)) {
lp_803 = ((V)(((-140D) - (ToNum(Call(R_750, V.Undef)) * 180D))));
html_802 = (GtN(r_801, 0.9) ? Call(tree_65, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_801, 0.8) ? Call(bush_66, V.Undef, ((V)(1D)), ((V)((SEqS(sec_751, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_801, 0.72) ? Call(fence_78, V.Undef, ((V)((84D + (Round((ToNum(Call(R_750, V.Undef)) * 3D)) * 14D))))) : Call(bed_79, V.Undef, ((V)(((ToNum(i_747) * 5D) + k_797)))))));
}
}
if (Truthy((html_802 is var _t804 && !Truthy(_t804) ? _t804 : (!(Truthy(Call(clear_754, V.Undef, ((V)(s_799)), lp_803))) ? V.True : V.False)))) {
InvokeC(st_758, "push", ref _ic[78], Call(addStand_588, V.Undef, html_802, ((V)(s_799)), Call(Lp_591, V.Undef, lp_803)));
}
k_797++;
}
}
InvokeC(chunks_590, "set", ref _ic[79], i_747, NewObj(3).Put("g", g_755).Put("gn", gn_757).Put("st", st_758).V);
return default;
}, 1, "buildChunk", false);
dropChunk_598 = Fn((V _self805, int _argc806, V i_812, V _a809, V _a810, V _a811, V[] _rest807) => {
V c_813 = default;
if (_self805.IsNullish) _self805 = GlobalV;
c_813 = InvokeC(chunks_590, "get", ref _ic[80], i_812);
if (!(Truthy(c_813))) {
return default;
}
InvokeC(GetC(c_813, "g", ref _ic[81]), "remove", ref _ic[82]);
InvokeC(GetC(c_813, "gn", ref _ic[83]), "remove", ref _ic[84]);
InvokeC(GetC(c_813, "st", ref _ic[85]), "forEach", ref _ic[86], dropStand_589);
InvokeC(chunks_590, "delete", ref _ic[87], i_812);
return default;
}, 1, "dropChunk", false);
ensure_599 = Fn((V _self814, int _argc815, V sc_821, V z_822, V _a819, V _a820, V[] _rest816) => {
double a_823 = 0;
double b_824 = 0;
if (_self814.IsNullish) _self814 = GlobalV;
a_823 = System.Math.Floor(((ToNum(sc_821) - (700D / ToNum(z_822))) / CS_44));
b_824 = System.Math.Floor((ToNum(Add(sc_821, ((V)((1300D / ToNum(z_822)))))) / CS_44));
{
foreach (V _k825 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_590, "keys", ref _ic[88])).V)) {
V i_826 = default;
i_826 = _k825;
if ((LtN(i_826, a_823) || GtN(i_826, b_824))) {
Call(dropChunk_598, V.Undef, i_826);
}
}
}
{
double i_827 = 0;
i_827 = a_823;
while (true) {
if (!((i_827 <= b_824))) break;
if (!(Truthy(InvokeC(chunks_590, "has", ref _ic[89], ((V)(i_827)))))) {
Call(buildChunk_597, V.Undef, ((V)(i_827)));
}
i_827++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_600 = Fn((V _self829, int _argc830, V _a832, V _a833, V _a834, V _a835, V[] _rest831) => {
V L_836 = default;
JsStrBuf b_837 = null;
JsStrBuf f_838 = null;
double a_839 = 0;
double z_840 = 0;
double lN_841 = 0;
double lF_842 = 0;
double RT_843 = 0;
V bar_844 = default;
V fp_845 = default;
double N_846 = 0;
V sAt_847 = default;
JsStrBuf lip_848 = null;
V edge_849 = default;
V rev_850 = default;
JsStrBuf lipB_851 = null;
V lipF_852 = default;
V lad_853 = default;
if (_self829.IsNullish) _self829 = GlobalV;
L_836 = GetK(LOOK_62, look_566);
b_837 = new JsStrBuf("");
f_838 = JsStrBuf.Local("");
a_839 = T0_53;
z_840 = SD0_54;
lN_841 = (-1.15);
lF_842 = 1.15;
RT_843 = (SH_48 + 56D);
bar_844 = Fn((V _arrowThis862, int _argc854, V pts_860, V w_861, V _a858, V _a859, V[] _rest855) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_860, "map", ref _ic[90], P2_30), "join", ref _ic[91], ((V)("L")))).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[92])).S("\" stroke-width=\"").V(Add(w_861, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_860, "map", ref _ic[93], P2_30), "join", ref _ic[94], ((V)("L")))).S("\" stroke=\"").V(GetC(L_836, "post", ref _ic[95])).S("\" stroke-width=\"").V(w_861).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_837.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_839 - 14D))), ((V)((z_840 + 20D))), ((V)((lN_841 - 0.15))), ((V)((lF_842 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_592, V.Undef, L_836, ((V)(a_839)), ((V)(lF_842)), ((V)(0D)), ((V)(RT_843)), ((V)(7D)))).V(Call(post_592, V.Undef, L_836, ((V)(a_839)), ((V)(lN_841)), ((V)(0D)), ((V)(RT_843)), ((V)(7D)))).V(Call(post_592, V.Undef, L_836, ((V)(z_840)), ((V)(lF_842)), ((V)(0D)), ((V)(RT_843)), ((V)(7D))));
b_837.V(Add(Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lF_842)), ((V)(10D))), Call(Wp_29, V.Undef, ((V)(z_840)), ((V)(lF_842)), ((V)((SH_48 - 14D))))), ((V)(3.6))), Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lN_841)), ((V)(10D))), Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lF_842)), ((V)((SH_48 - 14D))))), ((V)(3.6)))));
b_837.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_839)), ((V)(z_840)), ((V)(lN_841)), ((V)(lF_842)), ((V)(SH_48)))).S("\" fill=\"").V(GetC(L_836, "deck", ref _ic[96])).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[97])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_863 = 0;
s_863 = (a_839 + 22D);
while (true) {
if (!((s_863 < (z_840 - 5D)))) break;
b_837.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_863)), ((V)(lN_841)), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_863)), ((V)(lF_842)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[98])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_863 = (s_863 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _ic[99], Fn((V _arrowThis872, int _argc865, V h_871, V _a868, V _a869, V _a870, V[] _rest866) => {
b_837.V(Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lN_841)), Add(((V)(SH_48)), h_871)), Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lF_842)), Add(((V)(SH_48)), h_871)), Call(Wp_29, V.Undef, ((V)(z_840)), ((V)(lF_842)), Add(((V)(SH_48)), h_871))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_873 = 0;
l_873 = (lN_841 + 0.38);
while (true) {
if (!((l_873 < (lF_842 - 0.1)))) break;
b_837.V(Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(l_873)), ((V)(SH_48))), Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(l_873)), ((V)((SH_48 + 54D))))), ((V)(2.8))));
l_873 = (l_873 + 0.38);
}
}
{
double s_875 = 0;
s_875 = (a_839 + 30D);
while (true) {
if (!((s_875 < (z_840 - 8D)))) break;
b_837.V(Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_875)), ((V)(lF_842)), ((V)(SH_48))), Call(Wp_29, V.Undef, ((V)(s_875)), ((V)(lF_842)), ((V)((SH_48 + 54D))))), ((V)(2.8))));
s_875 = (s_875 + 30D);
}
}
b_837.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_840)), ((V)(lF_842)), ((V)((RT_843 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_840)), ((V)(lF_842)), ((V)((RT_843 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_836, "bands", ref _ic[101])) ? GetIdx(GetC(L_836, "bands", ref _ic[100]), 0D) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[102])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_839)), ((V)(lF_842)), ((V)((RT_843 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_839)), ((V)(lF_842)), ((V)((RT_843 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_836, "bands", ref _ic[104])) ? GetIdx(GetC(L_836, "bands", ref _ic[103]), 4D) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[105])).S("\" stroke-width=\"1.5\"/>");
fp_845 = Call(Wp_29, V.Undef, ((V)(a_839)), ((V)(lN_841)), ((V)(RT_843)));
b_837.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_845)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(fp_845, 1D)) - 30D))))).S("\" stroke=\"").V(GetC(L_836, "postD", ref _ic[106])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetIdx(fp_845, 0D))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(fp_845, 1D)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_846 = 12D;
sAt_847 = Fn((V _arrowThis884, int _argc877, V j_883, V _a880, V _a881, V _a882, V[] _rest878) => {
return ((V)((RS_46 + (((LEN_45 - RS_46) * ToNum(j_883)) / N_846))));
}, 1, "", true);
lip_848 = new JsStrBuf("");
{
double j_885 = 0;
j_885 = 0D;
while (true) {
if (!((j_885 < N_846))) break;
V s0_887 = default;
V s1_888 = default;
V h0_889 = default;
V h1_890 = default;
s0_887 = Call(sAt_847, V.Undef, ((V)(j_885)));
s1_888 = Call(sAt_847, V.Undef, ((V)((j_885 + 1D))));
h0_889 = Call(HS_58, V.Undef, s0_887);
h1_890 = Call(HS_58, V.Undef, s1_888);
if (Truthy(GetC(L_836, "bands", ref _ic[107]))) {
InvokeC(GetC(L_836, "bands", ref _ic[110]), "forEach", ref _ic[111], Fn((V _arrowThis899, int _argc891, V c_897, V i_898, V _a895, V _a896, V[] _rest892) => {
V n_900 = default;
n_900 = GetC(GetC(L_836, "bands", ref _ic[108]), "length", ref _ic[109]);
lip_848.S("<path d=\"").V(Call(quad_33, V.Undef, s0_887, s1_888, ((V)(((-1D) + ((2D * ToNum(i_898)) / ToNum(n_900))))), ((V)(((-1D) + ((2D * ToNum(Add(i_898, ((V)(1D))))) / ToNum(n_900))))), h0_889, h1_890)).S("\" fill=\"").V(c_897).S("\" stroke=\"").V(c_897).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_848.S("<path d=\"").V(Call(quad_33, V.Undef, s0_887, s1_888, ((V)((-1D))), ((V)(1D)), h0_889, h1_890)).S("\" fill=\"").V(GetIdx(GetC(L_836, "planks", ref _ic[112]), ((double)(ToInt32(j_885) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_836, "seam", ref _ic[113])).S("\" stroke-width=\"1\"/>");
}
lip_848.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_887, ((V)((-1D))), h0_889))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_887, ((V)(1D)), h0_889))).S("\" stroke=\"").V(GetC(L_836, "seam", ref _ic[114])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_885++;
}
}
edge_849 = Fn((V _arrowThis909, int _argc901, V l_907, V dh_908, V _a905, V _a906, V[] _rest902) => {
V o_910 = default;
o_910 = Arr();
{
double j_911 = 0;
j_911 = 0D;
while (true) {
if (!((j_911 <= N_846))) break;
InvokeC(o_910, "push", ref _ic[115], Call(Wp_29, V.Undef, Call(sAt_847, V.Undef, ((V)(j_911))), l_907, Add(Call(HS_58, V.Undef, Call(sAt_847, V.Undef, ((V)(j_911)))), dh_908)));
j_911++;
}
}
return o_910;
return default;
}, 2, "", true);
rev_850 = Fn((V _arrowThis920, int _argc913, V q_919, V _a916, V _a917, V _a918, V[] _rest914) => {
return InvokeC(InvokeC(q_919, "slice", ref _ic[116]), "reverse", ref _ic[117]);
}, 1, "", true);
lipB_851 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(RS_46)), ((V)((LEN_45 + 10D))), ((V)((-1.1))), ((V)(1.1)), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.14\"/>").V(Call(post_592, V.Undef, L_836, ((V)((RS_46 + 90D))), ((V)(1.06)), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((RS_46 + 90D))))) - 6D))), ((V)(5D)))).V(Call(post_592, V.Undef, L_836, ((V)((LEN_45 - 8D))), ((V)(1.06)), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((LEN_45 - 8D))))) - 6D))), ((V)(6D)))).End());
lipB_851.S(lip_848.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_849, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _ic[118], Call(rev_850, V.Undef, Call(edge_849, V.Undef, ((V)(1D)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_836, "face", ref _ic[119])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_849, V.Undef, ((V)(1D)), ((V)(WH_49))), "concat", ref _ic[120], Call(rev_850, V.Undef, Call(edge_849, V.Undef, ((V)(1.12)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_836, "top", ref _ic[121])).S("\" stroke=\"").V(GetC(L_836, "side", ref _ic[122])).S("\" stroke-width=\"1\"/>");
lipF_852 = Add(Call(post_592, V.Undef, L_836, ((V)((RS_46 + 90D))), ((V)((-1.06))), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((RS_46 + 90D))))) - 6D))), ((V)(5D))), Call(post_592, V.Undef, L_836, ((V)((LEN_45 - 8D))), ((V)((-1.06))), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((LEN_45 - 8D))))) - 6D))), ((V)(6D))));
lipF_852 = ((V)(JsStrBuf.Begin().V(lipF_852).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_849, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _ic[123], Call(rev_850, V.Undef, Call(edge_849, V.Undef, ((V)((-1.12))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_836, "side", ref _ic[124])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_849, V.Undef, ((V)((-1.12))), ((V)(WH_49))), "concat", ref _ic[125], Call(rev_850, V.Undef, Call(edge_849, V.Undef, ((V)((-1D))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_836, "top", ref _ic[126])).S("\" stroke=\"").V(GetC(L_836, "side", ref _ic[127])).S("\" stroke-width=\"1\"/>").End()));
lipF_852 = ((V)(JsStrBuf.Begin().V(lipF_852).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1.12))), ((V)((ToNum(Call(HS_58, V.Undef, ((V)(LEN_45)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1.12)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)(LEN_45)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1.12)), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(WH_49)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1.12))), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_836, "side", ref _ic[128])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1D))), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1D)), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").End()));
Set(gStart_569, "innerHTML", ((V)(b_837.Str)));
Set(gEnd_571, "innerHTML", ((V)(lipB_851.Str)));
Set(gEndF_579, "innerHTML", lipF_852);
f_838.V(Add(Call(post_592, V.Undef, L_836, ((V)(a_839)), ((V)(lN_841)), ((V)(0D)), ((V)(RT_843)), ((V)(7D))), Call(post_592, V.Undef, L_836, ((V)(z_840)), ((V)(lN_841)), ((V)(0D)), ((V)(RT_843)), ((V)(7D)))));
lad_853 = FnTup((V _arrowThis928, int _argc921, V s_927, V _a924, V _a925, V _a926, V[] _rest922) => {
return new Tup(Call(Wp_29, V.Undef, s_927, ((V)((lN_841 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_927, ((V)(lN_841)), ((V)((SH_48 + 18D)))));
}, 1, "", true);
f_838.V(Add(Call(bar_844, V.Undef, Call(lad_853, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_844, V.Undef, Call(lad_853, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double k_929 = 0;
k_929 = 1D;
while (true) {
if (!((k_929 <= 4D))) break;
double h_931 = 0;
double l_932 = 0;
h_931 = ((k_929 * SH_48) / 5D);
l_932 = ((lN_841 - 1D) + ((1D * h_931) / (SH_48 + 18D)));
f_838.V(Call(bar_844, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_932)), ((V)(h_931))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_932)), ((V)(h_931)))), ((V)(3D))));
k_929++;
}
}
Set(gStartF_577, "innerHTML", ((V)(f_838.Str)));
return default;
}, 0, "buildStatic", false);
gen_604 = Fn((V _self933, int _argc934, V seed_940, V _a937, V _a938, V _a939, V[] _rest935) => {
V R_941 = default;
V @out_942 = default;
V add_943 = default;
V LN_944 = default;
double s_945 = 0;
if (_self933.IsNullish) _self933 = GlobalV;
R_941 = Call(rnd_37, V.Undef, seed_940);
@out_942 = Arr();
add_943 = Fn((V _arrowThis955, int _argc946, V t_952, V s_953, V l_954, V _a951, V[] _rest947) => {
return InvokeC(@out_942, "push", ref _ic[129], Object_assign(NewObj(4).Put("t", t_952).Put("s", s_953).Put("l", l_954).Put("hit", ((V)(0D))).V, GetK(DEF_61, t_952)));
}, 3, "", true);
LN_944 = Arr(((V)((-0.5))), ((V)(0.5)));
s_945 = 520D;
while ((s_945 < (RS_46 - 600D))) {
V sec_956 = default;
V r_957 = default;
V A_958 = default;
double B_959 = 0;
V soft_960 = default;
sec_956 = Call(secAt_57, V.Undef, ((V)(s_945)));
r_957 = Call(R_941, V.Undef);
A_958 = GetIdx(LN_944, (LtN(Call(R_941, V.Undef), 0.5) ? 0D : 1D));
B_959 = (-ToNum(A_958));
soft_960 = Fn((V _arrowThis967, int _argc961, V _a963, V _a964, V _a965, V _a966, V[] _rest962) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_941, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_956, "meadow")) {
if (LtN(r_957, 0.34)) {
Call(add_943, V.Undef, Call(soft_960, V.Undef), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.6)) {
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.85)) {
Call(add_943, V.Undef, Call(soft_960, V.Undef), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("slick")), ((V)((s_945 + 20D))), ((V)(B_959)));
} else {
Call(add_943, V.Undef, ((V)("ramp")), ((V)(s_945)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_956, "garden")) {
if (LtN(r_957, 0.25)) {
Call(add_943, V.Undef, ((V)("gnome")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.45)) {
Call(add_943, V.Undef, ((V)("gnome")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("bucket")), ((V)((s_945 + 200D))), ((V)(B_959)));
} else {
if (LtN(r_957, 0.6)) {
Call(add_943, V.Undef, ((V)("mud")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.82)) {
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("gnome")), ((V)((s_945 + 190D))), A_958);
} else {
Call(add_943, V.Undef, ((V)("gold")), ((V)(s_945)), A_958);
}
}
}
}
} else {
if (SEqS(sec_956, "farm")) {
if (LtN(r_957, 0.25)) {
Call(add_943, V.Undef, ((V)("hay")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.45)) {
Call(add_943, V.Undef, ((V)("hay")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("hay")), ((V)((s_945 + 210D))), ((V)(B_959)));
} else {
if (LtN(r_957, 0.62)) {
Call(add_943, V.Undef, ((V)("ramp")), ((V)(s_945)), ((V)(0D)));
Call(add_943, V.Undef, ((V)("log")), ((V)((s_945 + 100D))), ((V)(0D)));
} else {
if (LtN(r_957, 0.78)) {
Call(add_943, V.Undef, ((V)("mud")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.92)) {
Call(add_943, V.Undef, ((V)("hay")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), ((V)(B_959)));
} else {
Call(add_943, V.Undef, ((V)("hay")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("gold")), ((V)((s_945 + 160D))), ((V)(B_959)));
}
}
}
}
}
} else {
if (SEqS(sec_956, "sprinkle")) {
if (LtN(r_957, 0.28)) {
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("slick")), ((V)((s_945 + 200D))), ((V)(B_959)));
} else {
if (LtN(r_957, 0.45)) {
Call(add_943, V.Undef, ((V)("rock")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), ((V)(B_959)));
} else {
if (LtN(r_957, 0.62)) {
Call(add_943, V.Undef, ((V)("rock")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("rock")), ((V)((s_945 + 210D))), ((V)(B_959)));
} else {
if (LtN(r_957, 0.74)) {
Call(add_943, V.Undef, ((V)("mud")), ((V)(s_945)), A_958);
} else {
if (LtN(r_957, 0.86)) {
Call(add_943, V.Undef, ((V)("gold")), ((V)(s_945)), A_958);
} else {
Call(add_943, V.Undef, ((V)("ramp")), ((V)(s_945)), ((V)(0D)));
Call(add_943, V.Undef, ((V)("log")), ((V)((s_945 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_957, 0.3)) {
Call(add_943, V.Undef, ((V)("rock")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("gnome")), ((V)((s_945 + 210D))), ((V)(B_959)));
} else {
if (LtN(r_957, 0.55)) {
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("rock")), ((V)((s_945 + 200D))), A_958);
} else {
if (LtN(r_957, 0.75)) {
Call(add_943, V.Undef, ((V)("hay")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("slick")), ((V)(s_945)), ((V)(B_959)));
} else {
if (LtN(r_957, 0.88)) {
Call(add_943, V.Undef, ((V)("mud")), ((V)(s_945)), A_958);
} else {
Call(add_943, V.Undef, ((V)("rock")), ((V)(s_945)), A_958);
Call(add_943, V.Undef, ((V)("gold")), ((V)((s_945 + 170D))), ((V)(B_959)));
}
}
}
}
}
}
}
}
s_945 = (s_945 + (ToNum(Call(lerp_19, V.Undef, ((V)(420D)), ((V)(330D)), ((V)((s_945 / LEN_45))))) * (0.88 + (ToNum(Call(R_941, V.Undef)) * 0.3))));
}
return InvokeC(@out_942, "sort", ref _ic[132], Fn((V _arrowThis976, int _argc968, V a_974, V b_975, V _a972, V _a973, V[] _rest969) => {
return ((V)((ToNum(GetC(a_974, "s", ref _ic[130])) - ToNum(GetC(b_975, "s", ref _ic[131])))));
}, 2, "", true));
return default;
}, 1, "gen", false);
spawn_605 = Fn((V _self977, int _argc978, V it_984, V _a981, V _a982, V _a983, V[] _rest979) => {
V html_985 = default;
if (_self977.IsNullish) _self977 = GlobalV;
html_985 = InvokeK(ART_64, GetC(it_984, "t", ref _ic[133]), it_984);
if (Truthy(GetC(it_984, "flat", ref _ic[134]))) {
Set(it_984, "el", Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_984, "s", ref _ic[135]), GetC(it_984, "l", ref _ic[136]), ((V)(SH_48))))).S(")").End()))).V, gDecal_572));
Set(GetC(it_984, "el", ref _ic[137]), "innerHTML", html_985);
} else {
Set(it_984, "o", Call(addStand_588, V.Undef, html_985, GetC(it_984, "s", ref _ic[138]), GetC(it_984, "l", ref _ic[139]), ((V)(SH_48))));
Set(it_984, "el", GetC(GetC(it_984, "o", ref _ic[140]), "el", ref _ic[141]));
}
InvokeC(alive_603, "push", ref _ic[142], it_984);
return default;
}, 1, "spawn", false);
despawn_606 = Fn((V _self986, int _argc987, V it_993, V _a990, V _a991, V _a992, V[] _rest988) => {
if (_self986.IsNullish) _self986 = GlobalV;
if (Truthy(GetC(it_993, "o", ref _ic[143]))) {
Call(dropStand_589, V.Undef, GetC(it_993, "o", ref _ic[144]));
} else {
if (Truthy(GetC(it_993, "el", ref _ic[145]))) {
InvokeC(GetC(it_993, "el", ref _ic[146]), "remove", ref _ic[147]);
}
}
Set(it_993, "el", Set(it_993, "o", V.Null));
return default;
}, 1, "despawn", false);
feed_607 = Fn((V _self994, int _argc995, V sc_1001, V z_1002, V _a999, V _a1000, V[] _rest996) => {
double lo_1003 = 0;
V hi_1004 = default;
if (_self994.IsNullish) _self994 = GlobalV;
lo_1003 = (ToNum(sc_1001) - (700D / ToNum(z_1002)));
hi_1004 = Add(sc_1001, ((V)((1300D / ToNum(z_1002)))));
while ((Lt(((V)(nextI_602)), GetC(items_601, "length", ref _ic[148])) && Lt(GetC(GetIdx(items_601, nextI_602), "s", ref _ic[149]), hi_1004))) {
if (GtN(GetC(GetIdx(items_601, nextI_602), "s", ref _ic[150]), lo_1003)) {
Call(spawn_605, V.Undef, GetIdx(items_601, nextI_602));
}
nextI_602++;
}
{
double i_1005 = 0;
i_1005 = (ToNum(GetC(alive_603, "length", ref _ic[151])) - 1D);
while (true) {
if (!((i_1005 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_603, i_1005), "s", ref _ic[152]), lo_1003)) {
Call(despawn_606, V.Undef, GetIdx(alive_603, i_1005));
InvokeC(alive_603, "splice", ref _ic[153], ((V)(i_1005)), ((V)(1D)));
}
i_1005--;
}
}
return default;
}, 2, "feed", false);
windOn_622 = Fn((V _self1007, int _argc1008, V _a1010, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
if (_self1007.IsNullish) _self1007 = GlobalV;
try {
if (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[154], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1014) {
V e_1015 = default;
e_1015 = Caught(_ex1014);

}
if (Truthy(AU_621)) {
return default;
}
try {
V AC_1016 = default;
V c_1017 = default;
double n_1018 = 0;
V b_1019 = default;
V d_1020 = default;
V src_1021 = default;
V f_1022 = default;
V g_1023 = default;
AC_1016 = (GetC(G("window"), "AudioContext", ref _ic[155]) is var _t1024 && Truthy(_t1024) ? _t1024 : GetC(G("window"), "webkitAudioContext", ref _ic[156]));
c_1017 = New(AC_1016);
n_1018 = (ToNum(GetC(c_1017, "sampleRate", ref _ic[157])) * 2D);
b_1019 = InvokeC(c_1017, "createBuffer", ref _ic[159], ((V)(1D)), ((V)(n_1018)), GetC(c_1017, "sampleRate", ref _ic[158]));
d_1020 = InvokeC(b_1019, "getChannelData", ref _ic[160], ((V)(0D)));
{
double i_1025 = 0;
i_1025 = 0D;
while (true) {
if (!((i_1025 < n_1018))) break;
SetIdx(d_1020, i_1025, ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[161])) * 2D) - 1D))));
i_1025++;
}
}
src_1021 = InvokeC(c_1017, "createBufferSource", ref _ic[162]);
Set(src_1021, "buffer", b_1019);
Set(src_1021, "loop", (true ? V.True : V.False));
f_1022 = InvokeC(c_1017, "createBiquadFilter", ref _ic[163]);
Set(f_1022, "type", ((V)("bandpass")));
Set(GetC(f_1022, "Q", ref _ic[164]), "value", ((V)(0.9)));
g_1023 = InvokeC(c_1017, "createGain", ref _ic[165]);
Set(GetC(g_1023, "gain", ref _ic[166]), "value", ((V)(0D)));
InvokeC(src_1021, "connect", ref _ic[167], f_1022);
InvokeC(f_1022, "connect", ref _ic[168], g_1023);
InvokeC(g_1023, "connect", ref _ic[170], GetC(c_1017, "destination", ref _ic[169]));
InvokeC(src_1021, "start", ref _ic[171]);
AU_621 = NewObj(4).Put("c", c_1017).Put("f", f_1022).Put("g", g_1023).Put("src", src_1021).V;
} catch (System.Exception _ex1027) {
V e_1028 = default;
e_1028 = Caught(_ex1027);
AU_621 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_623 = Fn((V _self1029, int _argc1030, V v_1036, V on_1037, V _a1034, V _a1035, V[] _rest1031) => {
V t_1038 = default;
if (_self1029.IsNullish) _self1029 = GlobalV;
if (!(Truthy(AU_621))) {
return default;
}
t_1038 = GetC(GetC(AU_621, "c", ref _ic[172]), "currentTime", ref _ic[173]);
InvokeC(GetC(GetC(AU_621, "f", ref _ic[174]), "frequency", ref _ic[175]), "setTargetAtTime", ref _ic[176], ((V)((260D + (ToNum(v_1036) * 13D)))), t_1038, ((V)(0.12)));
InvokeC(GetC(GetC(AU_621, "g", ref _ic[177]), "gain", ref _ic[178]), "setTargetAtTime", ref _ic[179], (Truthy(on_1037) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1036) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1038, ((V)((Truthy(on_1037) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_624 = Fn((V _self1039, int _argc1040, V _a1042, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
V a_1046 = default;
if (_self1039.IsNullish) _self1039 = GlobalV;
if (!(Truthy(AU_621))) {
return default;
}
a_1046 = AU_621;
AU_621 = V.Null;
try {
InvokeC(GetC(GetC(a_1046, "g", ref _ic[182]), "gain", ref _ic[183]), "setTargetAtTime", ref _ic[184], ((V)(0D)), GetC(GetC(a_1046, "c", ref _ic[180]), "currentTime", ref _ic[181]), ((V)(0.1)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1062, int _argc1056, V _a1058, V _a1059, V _a1060, V _a1061, V[] _rest1057) => {
try {
InvokeC(GetC(a_1046, "src", ref _ic[189]), "stop", ref _ic[190]);
InvokeC(GetC(a_1046, "c", ref _ic[191]), "close", ref _ic[192]);
} catch (System.Exception _ex1063) {
V e_1055 = default;
e_1055 = Caught(_ex1063);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1064) {
V e_1065 = default;
e_1065 = Caught(_ex1064);

}
return default;
}, 0, "windOff", false);
reset_634 = Fn((V _self1066, int _argc1067, V _a1069, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
if (_self1066.IsNullish) _self1066 = GlobalV;
Object_assign(st_632, NewObj(20).Put("phase", ((V)("ready"))).Put("s", ((V)(ST0_55))).Put("l", ((V)(0D))).Put("tgt", ((V)(0D))).Put("h", ((V)(SH_48))).Put("ha", ((V)(0D))).Put("vh", ((V)(0D))).Put("v", ((V)(0D))).Put("top", ((V)(0D))).Put("lc", ((V)(0D))).Put("sc", ((V)(ST0_55))).Put("stun", ((V)(0D))).Put("boostT", ((V)(0D))).Put("punch", ((V)(0D))).Put("mud", ((V)(0D))).Put("boosts", ((V)(0D))).Put("bonks", ((V)(0D))).Put("shake", ((V)(0D))).Put("toldPool", ((V)(0D))).Put("k", ((V)(0D))).V);
InvokeC(alive_603, "forEach", ref _ic[193], despawn_606);
alive_603 = Arr();
items_601 = Call(gen_604, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[194])) * 9000D))))));
nextI_602 = 0D;
{
foreach (V _k1073 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_590, "keys", ref _ic[195])).V)) {
V i_1074 = default;
i_1074 = _k1073;
Call(dropChunk_598, V.Undef, i_1074);
}
}
Call(buildStatic_600, V.Undef);
InvokeC(me_625, "hide", ref _ic[196], (false ? V.True : V.False));
InvokeC(me_625, "play", ref _ic[197], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_637 = Fn((V _self1075, int _argc1076, V t_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
V sk_1083 = default;
double ahead_1084 = 0;
V best_1085 = default;
double bs_1086 = 0;
if (_self1075.IsNullish) _self1075 = GlobalV;
if (((ToNum(t_1082) - ToNum(GetC(st_632, "botT", ref _ic[198]))) < (120D - (ToNum(GetC(st_632, "bot", ref _ic[199])) * 60D)))) {
return default;
}
Set(st_632, "botT", t_1082);
sk_1083 = GetC(st_632, "bot", ref _ic[200]);
ahead_1084 = (200D + (ToNum(sk_1083) * 260D));
best_1085 = GetC(st_632, "tgt", ref _ic[201]);
bs_1086 = (-1000000000D);
{
double c_1087 = 0;
c_1087 = (-LMAX_42);
while (true) {
if (!((c_1087 <= (LMAX_42 + 0.000001)))) break;
double sc_1089 = 0;
sc_1089 = ((-System.Math.Abs((c_1087 - ToNum(GetC(st_632, "l", ref _ic[202]))))) * 0.6);
{
foreach (V _k1090 in new JsIter(alive_603)) {
V q_1091 = default;
q_1091 = _k1090;
double ds_1092 = 0;
V near_1093 = default;
double w_1094 = 0;
ds_1092 = (ToNum(GetC(q_1091, "s", ref _ic[203])) - ToNum(GetC(st_632, "s", ref _ic[204])));
if (Truthy(((((ds_1092 < (-10D)) || (ds_1092 > ahead_1084)) ? V.True : V.False) is var _t1095 && Truthy(_t1095) ? _t1095 : GetC(q_1091, "hit", ref _ic[205])))) {
continue;
}
near_1093 = (Lt(((V)(System.Math.Abs((c_1087 - ToNum(GetC(q_1091, "l", ref _ic[206])))))), Add(Add(GetC(q_1091, "hw", ref _ic[207]), ((V)(RW_43))), ((V)(0.03)))) ? V.True : V.False);
w_1094 = (1D - ((ds_1092 / ahead_1084) * 0.5));
if (Truthy(near_1093)) {
sc_1089 = (sc_1089 + ((SEqS(GetC(q_1091, "k", ref _ic[212]), "hard") ? (-10D) : (SEqS(GetC(q_1091, "k", ref _ic[211]), "soft") ? (-6D) : (SEqS(GetC(q_1091, "k", ref _ic[210]), "mud") ? (-7D) : (SEqS(GetC(q_1091, "k", ref _ic[209]), "gold") ? 9D : (SEqS(GetC(q_1091, "k", ref _ic[208]), "boost") ? 7D : 0D))))) * w_1094));
}
}
}
if ((sc_1089 > bs_1086)) {
bs_1086 = sc_1089;
best_1085 = ((V)(c_1087));
}
c_1087 = (c_1087 + 0.11);
}
}
Set(st_632, "tgt", (Lt(InvokeC(G("Math"), "random", ref _ic[215]), sk_1083) ? best_1085 : Call(cl_18, V.Undef, Add(GetC(st_632, "tgt", ref _ic[213]), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[214])) - 0.5) * 0.5)))), ((V)((-LMAX_42))), ((V)(LMAX_42)))));
return default;
}, 1, "botSteer", false);
hits_638 = Fn((V _self1096, int _argc1097, V _a1099, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
V L_1103 = default;
if (_self1096.IsNullish) _self1096 = GlobalV;
L_1103 = GetK(LOOK_62, look_566);
{
foreach (V _k1104 in new JsIter(alive_603)) {
V q_1105 = default;
q_1105 = _k1104;
Tup p_1106 = default;
V hard_1107 = default;
double dv_1108 = 0;
if (Truthy(((GetC(q_1105, "hit", ref _ic[216]) is var _t1109 && Truthy(_t1109) ? _t1109 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1105, "s", ref _ic[217])) - ToNum(GetC(st_632, "s", ref _ic[218])))))), Add(GetC(q_1105, "hs", ref _ic[219]), ((V)(10D)))) ? V.True : V.False)) is var _t1110 && Truthy(_t1110) ? _t1110 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1105, "l", ref _ic[220])) - ToNum(GetC(st_632, "l", ref _ic[221])))))), Add(GetC(q_1105, "hw", ref _ic[222]), ((V)(RW_43)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_632, "ha", ref _ic[223]), (ToNum(GetC(q_1105, "hh", ref _ic[224])) - 2D)) && !SEqS(GetC(q_1105, "k", ref _ic[225]), "ramp"))) {
continue;
}
p_1106 = CallT(scr_633, V.Undef, GetC(st_632, "s", ref _ic[226]), GetC(st_632, "l", ref _ic[227]), GetC(st_632, "h", ref _ic[228]));
if (SEqS(GetC(q_1105, "k", ref _ic[229]), "ramp")) {
if (LtN(GetC(st_632, "ha", ref _ic[230]), 8D)) {
Set(q_1105, "hit", ((V)(1D)));
Set(st_632, "vh", ((V)(370D)));
Set(st_632, "ha", ((V)(Max(ToNum(GetC(st_632, "ha", ref _ic[231])), 1D))));
InvokeC(SFX_21, "boing", ref _ic[232]);
InvokeC(ctx_561, "toast", ref _ic[233], ((V)("Hop!")), p_1106.Get(0), ((V)((ToNum(p_1106.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
Set(q_1105, "hit", ((V)(1D)));
if ((SEqS(GetC(q_1105, "k", ref _ic[234]), "boost") || SEqS(GetC(q_1105, "k", ref _ic[235]), "gold"))) {
double dv_1111 = 0;
dv_1111 = (((SEqS(GetC(q_1105, "k", ref _ic[236]), "gold") ? 13D : 8D) * ToNum(GetC(L_1103, "boost", ref _ic[237]))) * (1D - (ToNum(GetC(st_632, "v", ref _ic[238])) / 160D)));
OpSet(st_632, "v", 0, ((V)(dv_1111)));
Set(st_632, "boostT", ((V)(0.7)));
Set(st_632, "punch", ((V)(1D)));
IncM(st_632, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _ic[239]);
if (SEqS(GetC(q_1105, "k", ref _ic[240]), "gold")) {
InvokeC(SFX_21, "pop", ref _ic[241]);
}
InvokeC(ctx_561, "toast", ref _ic[244], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1105, "k", ref _ic[242]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1111)).End())), Add(p_1106.Get(0), ((V)(20D))), ((V)((ToNum(p_1106.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1105, "k", ref _ic[243]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_561, "burst", p_1106.Get(0), ((V)((ToNum(p_1106.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1105, "k", ref _ic[245]), "gold") ? "star" : "drop"))), ((V)(14D)), NewObj(2).Put("v", ((V)(160D))).Put("spread", ((V)(2.4))).V);
if (Truthy(GetC(q_1105, "el", ref _ic[246]))) {
Set(GetC(GetC(q_1105, "el", ref _ic[247]), "style", ref _ic[248]), "opacity", ((V)(0.45)));
}
continue;
}
if (SEqS(GetC(q_1105, "k", ref _ic[249]), "mud")) {
Set(st_632, "mud", ((V)(0.55)));
IncM(st_632, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _ic[250]);
InvokeC(ctx_561, "toast", ref _ic[251], ((V)("Mud!")), Add(p_1106.Get(0), ((V)(20D))), ((V)((ToNum(p_1106.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_561, "burst", p_1106.Get(0), ((V)((ToNum(p_1106.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), NewObj(2).Put("col", ((V)("#8a5a34"))).Put("v", ((V)(90D))).V);
continue;
}
hard_1107 = (SEqS(GetC(q_1105, "k", ref _ic[252]), "hard") ? V.True : V.False);
dv_1108 = ((Truthy(hard_1107) ? (9D + (0.25 * (ToNum(GetC(st_632, "v", ref _ic[253])) - VB_39))) : (5D + (0.12 * (ToNum(GetC(st_632, "v", ref _ic[254])) - VB_39)))) * ToNum(GetC(L_1103, "hit", ref _ic[255])));
Set(st_632, "v", ((V)(Max((VB_39 * (Truthy(hard_1107) ? 0.7 : 0.85)), (ToNum(GetC(st_632, "v", ref _ic[256])) - dv_1108)))));
Set(st_632, "stun", ((V)((Truthy(hard_1107) ? 0.6 : 0.35))));
IncM(st_632, "bonks", 1D, false);
Set(st_632, "shake", ((V)((Truthy(hard_1107) ? 7D : 3.5))));
Set(st_632, "l", Call(cl_18, V.Undef, Add(GetC(st_632, "l", ref _ic[257]), ((V)((Gt(GetC(st_632, "l", ref _ic[258]), GetC(q_1105, "l", ref _ic[259])) ? 0.12 : (-0.12))))), ((V)((-LMAX_42))), ((V)(LMAX_42))));
if (Truthy(hard_1107)) {
InvokeC(SFX_21, "thud", ref _ic[260]);
InvokeC(me_625, "play", ref _ic[261], ((V)("surprised")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1126, int _argc1120, V _a1122, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
return ((SEqS(GetC(st_632, "phase", ref _ic[264]), "ride") ? V.True : V.False) is var _t1127 && !Truthy(_t1127) ? _t1127 : InvokeC(me_625, "play", ref _ic[265], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _ic[266]);
}
InvokeC(ctx_561, "toast", ref _ic[267], ((V)(JsStrBuf.Begin().S((Truthy(hard_1107) ? "Bonk! -" : "Oof! -")).N(Round(dv_1108)).End())), Add(p_1106.Get(0), ((V)(20D))), ((V)((ToNum(p_1106.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_561, "burst", p_1106.Get(0), ((V)((ToNum(p_1106.Get(1)) - 30D))), ((V)((Truthy(hard_1107) ? "star" : "dust"))), ((V)((Truthy(hard_1107) ? 8D : 9D))), NewObj(2).Put("v", ((V)(110D))).Put("col", (SEqS(GetC(q_1105, "t", ref _ic[270]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1105, "t", ref _ic[269]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1105, "t", ref _ic[268]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))).V);
if (Truthy(((GetC(q_1105, "el", ref _ic[271]) is var _t1128 && !Truthy(_t1128) ? _t1128 : (!SEqS(GetC(q_1105, "t", ref _ic[272]), "rock") ? V.True : V.False)) is var _t1129 && !Truthy(_t1129) ? _t1129 : (!SEqS(GetC(q_1105, "t", ref _ic[273]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1105, "el", ref _ic[274]), "classList", ref _ic[275]), "add", ref _ic[276], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_639 = Fn((V _self1130, int _argc1131, V _a1133, V _a1134, V _a1135, V _a1136, V[] _rest1132) => {
double vs_1137 = 0;
Tup p_1138 = default;
Tup tr_1139 = default;
if (_self1130.IsNullish) _self1130 = GlobalV;
Set(st_632, "phase", ((V)("fly")));
Set(st_632, "lipV", GetC(st_632, "v", ref _ic[277]));
Set(st_632, "tf", tNow_629);
vs_1137 = (ToNum(GetC(st_632, "v", ref _ic[278])) * KV_38);
Set(st_632, "vs", ((V)((vs_1137 * 0.45))));
Set(st_632, "vh", ((V)((360D + (0.35 * vs_1137)))));
Set(st_632, "h", Call(HS_58, V.Undef, ((V)(LEN_45))));
InvokeC(SFX_21, "boing", ref _ic[279]);
InvokeC(SFX_21, "whoosh", ref _ic[280]);
p_1138 = CallT(scr_633, V.Undef, GetC(st_632, "s", ref _ic[281]), GetC(st_632, "l", ref _ic[282]), GetC(st_632, "h", ref _ic[283]));
Invoke(ctx_561, "burst", p_1138.Get(0), p_1138.Get(1), ((V)("drop")), ((V)(16D)), NewObj(1).Put("v", ((V)(170D))).V);
tr_1139 = CallT(tierOf_60, V.Undef, GetC(st_632, "v", ref _ic[284]));
Invoke(ctx_561, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_632, "v", ref _ic[285])))).S(" km/h!").End())), ((V)((ToNum(W_564) / 2D))), ((V)(96D)), tr_1139.Get(2), (true ? V.True : V.False));
if (GeN(GetC(st_632, "v", ref _ic[286]), 75D)) {
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1154, int _argc1148, V _a1150, V _a1151, V _a1152, V _a1153, V[] _rest1149) => {
return ((SEqS(GetC(st_632, "phase", ref _ic[289]), "fly") ? V.True : V.False) is var _t1155 && !Truthy(_t1155) ? _t1155 : InvokeC(ctx_561, "toast", ref _ic[290], ((V)("Cannonball!")), ((V)((ToNum(W_564) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_630 = InvokeC(InvokeC(ctx_561, "opponent", ref _ic[293], ((V)(3D))), "map", ref _ic[294], Fn((V _arrowThis1164, int _argc1156, V key_1162, V i_1163, V _a1160, V _a1161, V[] _rest1157) => {
V c_1165 = default;
c_1165 = InvokeC(ctx_561, "creature", ref _ic[291], key_1162, NewObj(1).Put("yaw", ((V)((SEqN(i_1163, 1D) ? (-20D) : (SEqN(i_1163, 2D) ? 20D : 0D))))).V);
InvokeC(c_1165, "hide", ref _ic[292], (true ? V.True : V.False));
return NewObj(2).Put("c", c_1165).Put("key", key_1162).V;
return default;
}, 2, "", true));
Call(windSet_623, V.Undef, GetC(st_632, "v", ref _ic[295]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_640 = Fn((V _self1166, int _argc1167, V _a1169, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
V t0_1173 = default;
V fade_1174 = default;
if (_self1166.IsNullish) _self1166 = GlobalV;
Set(st_632, "tr", ((V)(1D)));
t0_1173 = InvokeC(G("performance"), "now", ref _ic[296]);
InvokeC(SFX_21, "whoosh", ref _ic[297]);
fade_1174 = Fn((V _arrowThis1181, int _argc1175, V _a1177, V _a1178, V _a1179, V _a1180, V[] _rest1176) => {
double u_1182 = 0;
V t1_1183 = default;
V @out_1184 = default;
u_1182 = ((ToNum(InvokeC(G("performance"), "now", ref _ic[298])) - ToNum(t0_1173)) / 160D);
InvokeC(flash_620, "setAttribute", ref _ic[299], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1182)))));
if ((u_1182 < 1D)) {
return Call(G("requestAnimationFrame"), V.Undef, fade_1174);
}
InvokeC(Arr(slideBg_567, wB_568, wF_576, speedL_582), "forEach", ref _ic[301], Fn((V _arrowThis1192, int _argc1185, V e_1191, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
return Set(GetC(e_1191, "style", ref _ic[300]), "display", ((V)("none")));
}, 1, "", true));
Set(GetC(pg_616, "style", ref _ic[302]), "display", ((V)("none")));
Set(GetC(sp_608, "style", ref _ic[303]), "display", ((V)("none")));
Set(stands_585, "length", ((V)(0D)));
Set(GetC(scB_575, "style", ref _ic[304]), "display", ((V)("")));
Set(GetC(scF_581, "style", ref _ic[305]), "display", ((V)("")));
pool_631 = Call(poolScene_641, V.Undef);
Set(st_632, "phase", ((V)("pool")));
Call(windOff_624, V.Undef);
t1_1183 = InvokeC(G("performance"), "now", ref _ic[306]);
@out_1184 = Fn((V _arrowThis1199, int _argc1193, V _a1195, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
double v_1200 = 0;
v_1200 = (1D - ((ToNum(InvokeC(G("performance"), "now", ref _ic[307])) - ToNum(t1_1183)) / 320D));
InvokeC(flash_620, "setAttribute", ref _ic[308], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1200)))));
if ((v_1200 > 0D)) {
Call(G("requestAnimationFrame"), V.Undef, @out_1184);
}
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, @out_1184);
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, fade_1174);
return default;
}, 0, "transition", false);
poolScene_641 = Fn((V _self1201, int _argc1202, V _a1204, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
V k_1208 = default;
V v_1209 = default;
Tup tr_1210 = default;
double pts_1211 = 0;
double PX_1212 = 0;
double PY_1213 = 0;
double RX_1214 = 0;
double RY_1215 = 0;
double TB_1216 = 0;
double IR_1217 = 0;
double WY_1218 = 0;
double LX_1219 = 0;
V ell_1220 = default;
JsStrBuf b_1221 = null;
V R_1222 = default;
V water_1223 = default;
V duck_1224 = default;
V ballS_1225 = default;
V duckG_1226 = default;
V ballG_1227 = default;
double YW_1228 = 0;
V splG_1229 = default;
V wc_1230 = default;
V waterF_1231 = default;
V ringG_1232 = default;
V rings_1233 = default;
V front_1234 = default;
V spillG_1235 = default;
JsStrBuf f_1236 = null;
V spots_1237 = default;
V T0p_1238 = default;
V fallAt_1239 = default;
V hitAt_1240 = default;
V fx_1241 = default;
V hit_1242 = default;
V col_1243 = default;
V jets_1244 = default;
double nj_1245 = 0;
V crown_1246 = default;
V shakeG_1247 = default;
V boom_1248 = default;
if (_self1201.IsNullish) _self1201 = GlobalV;
boom_1248 = Fn((V _self1249, int _argc1250, V t_1256, V _a1253, V _a1254, V _a1255, V[] _rest1251) => {
if (_self1249.IsNullish) _self1249 = GlobalV;
InvokeC(SFX_21, "splash", ref _ic[309]);
if (GtN(k_1208, 0.5)) {
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "splash", ref _ic[311]), ((V)(120D)));
}
if (GtN(k_1208, 0.85)) {
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "splash", ref _ic[313]), ((V)(260D)));
}
Set(st_632, "shake", ((V)((2D + (12D * ToNum(k_1208))))));
Invoke(ctx_561, "burst", ((V)(LX_1219)), ((V)((WY_1218 - 6D))), ((V)("drop")), ((V)(Round((24D + (110D * ToNum(k_1208)))))), NewObj(5).Put("v", ((V)((170D + (340D * ToNum(k_1208)))))).Put("spread", ((V)(1.4))).Put("life", ((V)((0.9 + (0.7 * ToNum(k_1208)))))).Put("g", ((V)(520D))).Put("k", ((V)((1D + (0.6 * ToNum(k_1208)))))).V);
Invoke(ctx_561, "burst", ((V)(LX_1219)), ((V)(WY_1218)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1208)))))), NewObj(6).Put("v", ((V)((100D + (150D * ToNum(k_1208)))))).Put("spread", ((V)(3.2))).Put("life", ((V)(0.9))).Put("g", ((V)(420D))).Put("col", ((V)("#ffffff"))).Put("k", ((V)(1.2))).V);
InvokeC(friends_630, "forEach", ref _ic[361], Fn((V _arrowThis1265, int _argc1257, V fr_1263, V i_1264, V _a1261, V _a1262, V[] _rest1258) => {
double tx_1266 = 0;
double ty_1267 = 0;
V reach_1268 = default;
double T_1269 = 0;
tx_1266 = (ToNum(GetC(fr_1263, "x", ref _ic[314])) - LX_1219);
ty_1267 = ((ToNum(GetC(fr_1263, "y", ref _ic[315])) - 60D) - WY_1218);
reach_1268 = (Truthy(GetC(fr_1263, "in", ref _ic[316])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1208) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_1269 = (0.42 + (System.Math.Abs(tx_1266) / 1400D));
if (GtN(reach_1268, 0D)) {
double vx_1270 = 0;
double vy_1271 = 0;
vx_1270 = (tx_1266 / T_1269);
vy_1271 = ((ty_1267 - (((0.5 * 520D) * T_1269) * T_1269)) / T_1269);
Invoke(ctx_561, "burst", ((V)((LX_1219 + (Sign(tx_1266) * 14D)))), ((V)((WY_1218 - 8D))), ((V)("drop")), ((V)(Round((6D + (26D * ToNum(reach_1268)))))), NewObj(6).Put("v", ((V)(Hypot(vx_1270, vy_1271)))).Put("dir", ((V)(FdLibm.Atan2(vy_1271, vx_1270)))).Put("spread", ((V)(0.22))).Put("life", ((V)((T_1269 * 1.25)))).Put("g", ((V)(520D))).Put("k", ((V)((1D + (0.5 * ToNum(k_1208)))))).V);
}
Set(fr_1263, "hitAt", Add(t_1256, ((V)((Truthy(GetC(fr_1263, "in", ref _ic[317])) ? 120D : (T_1269 * 1000D))))));
Set(fr_1263, "knock", ((Truthy(GetC(fr_1263, "in", ref _ic[318])) ? GeN(k_1208, 0.6) : GeN(k_1208, 0.85)) ? V.True : V.False));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1301, int _argc1295, V _a1297, V _a1298, V _a1299, V _a1300, V[] _rest1296) => {
if (Truthy(((GeN(k_1208, 0.3) ? V.True : V.False) is var _t1302 && Truthy(_t1302) ? _t1302 : GetC(fr_1263, "in", ref _ic[340])))) {
Set(fr_1263, "wet", ((V)(1D)));
Set(GetC(GetC(GetC(fr_1263, "c", ref _ic[341]), "host", ref _ic[342]), "style", ref _ic[343]), "filter", ((V)("saturate(1.35) brightness(0.88) contrast(1.05)")));
InvokeC(GetC(fr_1263, "c", ref _ic[345]), "play", ref _ic[346], ((V)((Truthy(GetC(fr_1263, "knock", ref _ic[344])) ? "surprised" : (GeN(k_1208, 0.3) ? "surprised" : "happy")))));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1316, int _argc1310, V _a1312, V _a1313, V _a1314, V _a1315, V[] _rest1311) => {
return InvokeC(GetC(fr_1263, "c", ref _ic[349]), "play", ref _ic[350], ((V)("happy")));
}, 0, "", true), ((V)(1500D)));
Invoke(ctx_561, "burst", GetC(fr_1263, "x", ref _ic[351]), ((V)((ToNum(GetC(fr_1263, "y", ref _ic[352])) - 50D))), ((V)("drop")), ((V)(Round((14D + (30D * ToNum(k_1208)))))), NewObj(5).Put("v", ((V)((160D + (80D * ToNum(k_1208)))))).Put("spread", TAU_22).Put("life", ((V)(0.7))).Put("g", ((V)(400D))).Put("k", ((V)(1.4))).V);
Invoke(ctx_561, "burst", GetC(fr_1263, "x", ref _ic[353]), ((V)((ToNum(GetC(fr_1263, "y", ref _ic[354])) - 50D))), ((V)("drop")), ((V)(8D)), NewObj(6).Put("v", ((V)(90D))).Put("spread", TAU_22).Put("life", ((V)(0.6))).Put("g", ((V)(300D))).Put("col", ((V)("#ffffff"))).Put("k", ((V)(1.6))).V);
if (Truthy((GetC(fr_1263, "knock", ref _ic[355]) is var _t1317 && !Truthy(_t1317) ? _t1317 : (!(Truthy(GetC(fr_1263, "in", ref _ic[356]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _ic[357]);
}
} else {
InvokeC(GetC(fr_1263, "c", ref _ic[358]), "play", ref _ic[359], ((V)("happy")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_1263, "hitAt", ref _ic[360])) - ToNum(t_1256))))));
return default;
}, 2, "", true));
if (GtN(k_1208, 0.6)) {
{
double i_1318 = 0;
i_1318 = 0D;
while (true) {
if (!((i_1318 < Round((4D + ((8D * (ToNum(k_1208) - 0.6)) * 2D)))))) break;
V e_1320 = default;
e_1320 = Call(S_17, V.Undef, ((V)("circle")), NewObj(7).Put("cx", Call(r2_20, V.Undef, ((V)((40D + (ToNum(InvokeC(G("Math"), "random", ref _ic[362])) * (ToNum(W_564) - 80D))))))).Put("cy", Call(r2_20, V.Undef, ((V)((40D + (ToNum(InvokeC(G("Math"), "random", ref _ic[363])) * (ToNum(H_565) - 100D))))))).Put("r", Call(r2_20, V.Undef, ((V)((8D + (ToNum(InvokeC(G("Math"), "random", ref _ic[364])) * 18D)))))).Put("fill", ((V)("#dff6ff"))).Put("opacity", ((V)(0.5))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).V, hud_583);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1334, int _argc1328, V _a1330, V _a1331, V _a1332, V _a1333, V[] _rest1329) => {
return InvokeC(e_1320, "remove", ref _ic[367]);
}, 0, "", true), ((V)((1600D + (ToNum(InvokeC(G("Math"), "random", ref _ic[368])) * 800D)))));
i_1318++;
}
}
}
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1348, int _argc1342, V _a1344, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
Invoke(ctx_561, "toast", tr_1210.Get(1), ((V)((ToNum(W_564) / 2D))), ((V)(70D)), tr_1210.Get(2), (true ? V.True : V.False));
Invoke(ctx_561, "add", ((V)(pts_1211)), ((V)((ToNum(W_564) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1211).End())), tr_1210.Get(2));
if (GtN(k_1208, 0.55)) {
InvokeC(SFX_21, "score", ref _ic[370]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1208 = Set(st_632, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_632, "lipV", ref _ic[371])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))));
v_1209 = GetC(st_632, "lipV", ref _ic[372]);
tr_1210 = CallT(tierOf_60, V.Undef, v_1209);
pts_1211 = (Round(ToNum(v_1209)) * 10D);
PX_1212 = 390D;
PY_1213 = 244D;
RX_1214 = 186D;
RY_1215 = 44D;
TB_1216 = 19D;
IR_1217 = 24D;
WY_1218 = (PY_1213 + 9D);
LX_1219 = 370D;
ell_1220 = Fn((V _arrowThis1360, int _argc1349, V cx_1355, V cy_1356, V rx_1357, V ry_1358, V[] _rest1350) => {
V a_1359 = default;
a_1359 = (_argc1349 > 4 ? _rest1350[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_1355)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_1356)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_1357)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_1358)).S("\" ").V(a_1359).S("/>").End()));
}, 5, "", true);
b_1221 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1221.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_564, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _ic[373], Fn((V _arrowThis1374, int _argc1361, V _a1363, V _a1364, V _a1365, V _a1366, V[] _rest1362) => {
V x_1369 = default;
V y_1371 = default;
V s_1373 = default;
{ V _t1367 = ListOf(_a1363);
{ V _t1368 = GetIdx(_t1367, 0D);
x_1369 = _t1368; }
{ V _t1370 = GetIdx(_t1367, 1D);
y_1371 = _t1370; }
{ V _t1372 = GetIdx(_t1367, 2D);
s_1373 = _t1372; }
}
b_1221.S("<g transform=\"translate(").V(x_1369).S(" ").V(y_1371).S(") scale(").V(s_1373).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _ic[374], Fn((V _arrowThis1386, int _argc1375, V _a1377, V _a1378, V _a1379, V _a1380, V[] _rest1376) => {
V x_1383 = default;
V s_1385 = default;
{ V _t1381 = ListOf(_a1377);
{ V _t1382 = GetIdx(_t1381, 0D);
x_1383 = _t1382; }
{ V _t1384 = GetIdx(_t1381, 1D);
s_1385 = _t1384; }
}
b_1221.S("<g transform=\"translate(").V(x_1383).S(" 196) scale(").V(s_1385).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1221.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_564, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_564, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_1387 = 0;
x_1387 = (-10D);
while (true) {
if (!(Lt(((V)(x_1387)), Add(W_564, ((V)(20D)))))) break;
b_1221.S("<path d=\"M").N(x_1387).S(" 210V164L").N((x_1387 + 7D)).S(" 156L").N((x_1387 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_1387 = (x_1387 + 20D);
}
}
b_1221.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_564, ((V)(40D)))).S("\" height=\"").N((ToNum(H_565) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_1389 = 0;
i_1389 = 0D;
while (true) {
if (!((i_1389 < 9D))) break;
b_1221.S("<path d=\"M").N(((i_1389 * 100D) - 60D)).S(" ").V(Add(H_565, ((V)(10D)))).S("L").N(((i_1389 * 100D) + 10D)).S(" 206H").N(((i_1389 * 100D) + 50D)).S("L").N(((i_1389 * 100D) - 10D)).S(" ").V(Add(H_565, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_1389++;
}
}
R_1222 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_1391 = 0;
i_1391 = 0D;
while (true) {
if (!((i_1391 < 70D))) break;
double x_1393 = 0;
double y_1394 = 0;
double q_1395 = 0;
x_1393 = (ToNum(Call(R_1222, V.Undef)) * ToNum(W_564));
y_1394 = (212D + (ToNum(Call(R_1222, V.Undef)) * (ToNum(H_565) - 212D)));
q_1395 = (0.7 + ((y_1394 - 206D) / 150D));
b_1221.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_1393 - (3D * q_1395)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1394)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1395))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1395))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1395))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1395))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1395))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1395))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1395))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1395))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_1391++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _ic[375], Fn((V _arrowThis1408, int _argc1396, V _a1398, V i_1402, V _a1400, V _a1401, V[] _rest1397) => {
V x_1405 = default;
V y_1407 = default;
{ V _t1403 = ListOf(_a1398);
{ V _t1404 = GetIdx(_t1403, 0D);
x_1405 = _t1404; }
{ V _t1406 = GetIdx(_t1403, 1D);
y_1407 = _t1406; }
}
{
double j_1409 = 0;
j_1409 = 0D;
while (true) {
if (!((j_1409 < 6D))) break;
double fx_1411 = 0;
double fy_1412 = 0;
fx_1411 = (ToNum(Add(x_1405, ((V)((j_1409 * 9D))))) - 22D);
fy_1412 = ((ToNum(y_1407) - 6D) - ((j_1409 % 2D) * 5D));
b_1221.S("<path d=\"M").N(fx_1411).S(" ").V(Add(y_1407, ((V)(2D)))).S("V").N(fy_1412).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_1411).S("\" cy=\"").N(fy_1412).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_1402, ((V)(j_1409)))) % 5D))).S("\"/>");
j_1409++;
}
}
return default;
}, 2, "", true));
b_1221.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1221.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1221.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1221.V(Call(ell_1220, V.Undef, ((V)((PX_1212 + 6D))), ((V)(((PY_1213 + (3D * TB_1216)) + 6D))), ((V)((RX_1214 + 18D))), ((V)((RY_1215 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1221.S("<path d=\"M").N((PX_1212 - RX_1214)).S(" ").N(PY_1213).S("A").N(RX_1214).S(" ").N(RY_1215).S(" 0 1 1 ").N((PX_1212 + RX_1214)).S(" ").N(PY_1213).S("A").N(RX_1214).S(" ").N(RY_1215).S(" 0 1 1 ").N((PX_1212 - RX_1214)).S(" ").N(PY_1213).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1220, V.Undef, ((V)(PX_1212)), ((V)((PY_1213 - 3D))), ((V)((RX_1214 - 9D))), ((V)((RY_1215 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1221.V(Call(ell_1220, V.Undef, ((V)(PX_1212)), ((V)((PY_1213 + 2D))), ((V)((RX_1214 - IR_1217))), ((V)((RY_1215 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1223 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
Set(water_1223, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1220, V.Undef, ((V)(PX_1212)), ((V)(WY_1218)), ((V)(((RX_1214 - IR_1217) - 3D))), ((V)((RY_1215 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _ic[376], Fn((V _arrowThis1425, int _argc1413, V _a1415, V i_1419, V _a1417, V _a1418, V[] _rest1414) => {
V x_1422 = default;
V y_1424 = default;
{ V _t1420 = ListOf(_a1415);
{ V _t1421 = GetIdx(_t1420, 0D);
x_1422 = _t1421; }
{ V _t1423 = GetIdx(_t1420, 1D);
y_1424 = _t1423; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1212)), x_1422)) - 16D)).S(" ").V(Add(((V)(WY_1218)), y_1424)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_1419) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _ic[377], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1212 + 60D)).S(" ").N((WY_1218 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1212 - 90D)).S(" ").N((WY_1218 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())));
duck_1224 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1225 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1226 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N((PX_1212 - 112D)).S(" ").N((WY_1218 + 2D)).S(")").End()))).V);
ballG_1227 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N((PX_1212 + 122D)).S(" ").N((WY_1218 + 2D)).S(")").End()))).V);
Set(duckG_1226, "innerHTML", duck_1224);
Set(ballG_1227, "innerHTML", ballS_1225);
Set(scB_575, "innerHTML", ((V)(b_1221.Str)));
InvokeC(scB_575, "appendChild", ref _ic[378], water_1223);
YW_1228 = (WY_1218 + 2D);
splG_1229 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_581);
wc_1230 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ygpWc"))).V, scF_581);
Call(S_17, V.Undef, ((V)("rect")), NewObj(4).Put("x", ((V)((-20D)))).Put("y", ((V)(YW_1228))).Put("width", Add(W_564, ((V)(40D)))).Put("height", H_565).V, wc_1230);
waterF_1231 = InvokeC(water_1223, "cloneNode", ref _ic[379], (true ? V.True : V.False));
InvokeC(waterF_1231, "setAttribute", ref _ic[380], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_581, "appendChild", ref _ic[381], waterF_1231);
ringG_1232 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_581);
rings_1233 = InvokeC(Arr(((V)(LX_1219)), ((V)(506D))), "map", ref _ic[382], Fn((V _arrowThis1433, int _argc1426, V x_1432, V _a1429, V _a1430, V _a1431, V[] _rest1427) => {
return Call(S_17, V.Undef, ((V)("ellipse")), NewObj(9).Put("cx", x_1432).Put("cy", ((V)((YW_1228 + 1D)))).Put("rx", ((V)(32D))).Put("ry", ((V)(6.5))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0D))).Put("class", ((V)("ygs-bob"))).V, ringG_1232);
}, 1, "", true));
InvokeC(scF_581, "appendChild", ref _ic[383], duckG_1226);
InvokeC(scF_581, "appendChild", ref _ic[384], ballG_1227);
front_1234 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_581);
spillG_1235 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_581);
f_1236 = new JsStrBuf("");
f_1236.S("<path d=\"M").N((PX_1212 - RX_1214)).S(" ").N(PY_1213).S("A").N(RX_1214).S(" ").N(RY_1215).S(" 0 0 0 ").N((PX_1212 + RX_1214)).S(" ").N(PY_1213).S("L").N(((PX_1212 + RX_1214) - IR_1217)).S(" ").N((PY_1213 + 2D)).S("A").N((RX_1214 - IR_1217)).S(" ").N((RY_1215 - 7D)).S(" 0 0 1 ").N(((PX_1212 - RX_1214) + IR_1217)).S(" ").N((PY_1213 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1236.S("<path d=\"M").N(((PX_1212 - RX_1214) + 8D)).S(" ").N((PY_1213 + 6D)).S("A").N((RX_1214 - 8D)).S(" ").N((RY_1215 - 2D)).S(" 0 0 0 ").N(((PX_1212 + RX_1214) - 8D)).S(" ").N((PY_1213 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _ic[385], Fn((V _arrowThis1445, int _argc1434, V _a1436, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
double yt_1446 = 0;
double yb_1447 = 0;
V c_1442 = default;
V j_1444 = default;
{ V _t1440 = ListOf(_a1436);
{ V _t1441 = GetIdx(_t1440, 0D);
c_1442 = _t1441; }
{ V _t1443 = GetIdx(_t1440, 1D);
j_1444 = _t1443; }
}
yt_1446 = ((PY_1213 + 4D) + (ToNum(j_1444) * TB_1216));
yb_1447 = (yt_1446 + TB_1216);
f_1236.S("<path d=\"M").N((PX_1212 - RX_1214)).S(" ").N(yt_1446).S("A").N(RX_1214).S(" ").N(RY_1215).S(" 0 0 0 ").N((PX_1212 + RX_1214)).S(" ").N(yt_1446).S("L").N((PX_1212 + RX_1214)).S(" ").N(yb_1447).S("A").N(RX_1214).S(" ").N(RY_1215).S(" 0 0 1 ").N((PX_1212 - RX_1214)).S(" ").N(yb_1447).S("Z\" fill=\"").V(c_1442).S("\" stroke=\"").S((SEqN(j_1444, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1212 - RX_1214)).S("\" cy=\"").N((yt_1446 + (TB_1216 / 2D))).S("\" r=\"").N((TB_1216 / 2D)).S("\" fill=\"").V(c_1442).S("\"/><circle cx=\"").N((PX_1212 + RX_1214)).S("\" cy=\"").N((yt_1446 + (TB_1216 / 2D))).S("\" r=\"").N((TB_1216 / 2D)).S("\" fill=\"").V(c_1442).S("\"/>").S("<path d=\"M").N(((PX_1212 - RX_1214) + 12D)).S(" ").N((yt_1446 + 5D)).S("A").N((RX_1214 - 12D)).S(" ").N(RY_1215).S(" 0 0 0 ").N(((PX_1212 + RX_1214) - 12D)).S(" ").N((yt_1446 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_1444, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _ic[386], Fn((V _arrowThis1456, int _argc1448, V u_1454, V i_1455, V _a1452, V _a1453, V[] _rest1449) => {
double x_1457 = 0;
double y_1458 = 0;
double sc_1459 = 0;
x_1457 = (PX_1212 + ((ToNum(u_1454) * RX_1214) * 0.92));
y_1458 = (((PY_1213 + 4D) + (TB_1216 * 1.5)) + ((RY_1215 * System.Math.Sqrt((1D - ((ToNum(u_1454) * ToNum(u_1454)) * 0.85)))) * 0.98));
sc_1459 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_1454) * ToNum(u_1454)) * 0.7))));
f_1236.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_1457)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1458)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1459)))).S(")\">").S((NumTruthy((ToNum(i_1455) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1236.S("<circle cx=\"").N((PX_1212 + (RX_1214 * 0.7))).S("\" cy=\"").N((((PY_1213 + 4D) + (TB_1216 * 0.5)) + (RY_1215 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
Set(front_1234, "innerHTML", ((V)(f_1236.Str)));
spots_1237 = Arr(NewObj(4).Put("x", ((V)(136D))).Put("y", ((V)(342D))).Put("side", ((V)((-1D)))).Put("in", ((V)(0D))).V, NewObj(4).Put("x", ((V)(650D))).Put("y", ((V)(342D))).Put("side", ((V)(1D))).Put("in", ((V)(0D))).V, NewObj(4).Put("x", ((V)(506D))).Put("y", ((V)((WY_1218 + 36D)))).Put("side", ((V)(1D))).Put("in", ((V)(1D))).V);
InvokeC(friends_630, "forEach", ref _ic[387], Fn((V _arrowThis1468, int _argc1460, V fr_1466, V i_1467, V _a1464, V _a1465, V[] _rest1461) => {
return Object_assign(fr_1466, GetK(spots_1237, i_1467), NewObj(8).Put("size", ((V)(128D))).Put("wet", ((V)(0D))).Put("hitAt", ((V)(double.PositiveInfinity))).Put("knock", ((V)(0D))).Put("rot", ((V)(0D))).Put("dx", ((V)(0D))).Put("dy", ((V)(0D))).Put("dripT", ((V)(0D))).V);
}, 2, "", true));
InvokeC(friends_630, "forEach", ref _ic[403], Fn((V _arrowThis1476, int _argc1469, V fr_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
InvokeC(GetC(fr_1475, "c", ref _ic[388]), "hide", ref _ic[389], (false ? V.True : V.False));
InvokeC(GetC(fr_1475, "c", ref _ic[392]), "yaw", ref _ic[393], ((V)((Truthy(GetC(fr_1475, "in", ref _ic[391])) ? 0D : (LtN(GetC(fr_1475, "side", ref _ic[390]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_1475, "c", ref _ic[397]), "set", ref _ic[398], GetC(fr_1475, "x", ref _ic[394]), GetC(fr_1475, "y", ref _ic[395]), GetC(fr_1475, "size", ref _ic[396]));
InvokeC(GetC(fr_1475, "c", ref _ic[399]), "depth", ref _ic[400], ((V)(0D)));
InvokeC(GetC(fr_1475, "c", ref _ic[401]), "play", ref _ic[402], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_625, "yaw", ref _ic[404], ((V)(0D)));
InvokeC(me_625, "rot", ref _ic[405], ((V)(0D)));
InvokeC(me_625, "depth", ref _ic[406], ((V)(0D)));
InvokeC(me_625, "hide", ref _ic[407], (false ? V.True : V.False));
InvokeC(me_625, "play", ref _ic[408], ((V)("idle")));
InvokeC(GetIdx(rings_1233, 1D), "setAttribute", ref _ic[409], ((V)("opacity")), ((V)(0.85)));
T0p_1238 = tNow_629;
fallAt_1239 = Add(T0p_1238, ((V)(380D)));
hitAt_1240 = Add(fallAt_1239, ((V)(560D)));
fx_1241 = NewObj(4).Put("ring", Arr()).Put("drop", Arr()).Put("sheets", Arr()).Put("spills", Arr()).V;
hit_1242 = (false ? V.True : V.False);
col_1243 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)(JsStrBuf.Begin().S("M-").V(Call(r2_20, V.Undef, ((V)((16D + (14D * ToNum(k_1208))))))).S(" 0C-").V(Call(r2_20, V.Undef, ((V)((18D + (16D * ToNum(k_1208))))))).S(" -55 -9 -96 0 -100C9 -96 ").V(Call(r2_20, V.Undef, ((V)((18D + (16D * ToNum(k_1208))))))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)((16D + (14D * ToNum(k_1208))))))).S(" 0Z").End()))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0D))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(")").End()))).V, splG_1229);
jets_1244 = Arr();
nj_1245 = (2D + Round((6D * ToNum(k_1208))));
{
double j_1477 = 0;
j_1477 = 0D;
while (true) {
if (!((j_1477 < nj_1245))) break;
double a_1479 = 0;
double w_1480 = 0;
double lx_1481 = 0;
double hj_1482 = 0;
a_1479 = (((j_1477 / ToNum((((V)((nj_1245 - 1D))) is var _t1483 && Truthy(_t1483) ? _t1483 : ((V)(1D))))) - 0.5) * 2D);
w_1480 = (5D + (5D * ToNum(k_1208)));
lx_1481 = (a_1479 * (50D + (120D * ToNum(k_1208))));
hj_1482 = (((40D + (190D * ToNum(k_1208))) * (0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(((j_1477 * 1.9) + 0.5)))))) / 100D);
InvokeC(jets_1244, "push", ref _ic[410], NewObj(3).Put("e", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-w_1480))))).S(" 0C").V(Call(r2_20, V.Undef, ((V)((-w_1480))))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)((lx_1481 - 5D))))).S(" -94 ").V(Call(r2_20, V.Undef, ((V)(lx_1481)))).S(" -100C").V(Call(r2_20, V.Undef, ((V)((lx_1481 + 5D))))).S(" -94 ").V(Call(r2_20, V.Undef, ((V)(w_1480)))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)(w_1480)))).S(" 0Z").End()))).Put("fill", ((V)("#e6f8ff"))).Put("stroke", ((V)("#a8e0ff"))).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0D))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(")").End()))).V, splG_1229)).Put("hj", ((V)(hj_1482))).Put("dl", ((V)((0.03 + (System.Math.Abs(a_1479) * 0.07))))).V);
j_1477++;
}
}
crown_1246 = Call(S_17, V.Undef, ((V)("g")), NewObj(2).Put("opacity", ((V)(0D))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(")").End()))).V, splG_1229);
{
JsStrBuf cd_1484 = null;
double n_1485 = 0;
double cr_1486 = 0;
cd_1484 = JsStrBuf.Local("");
n_1485 = Round((12D + (10D * ToNum(k_1208))));
cr_1486 = (26D + (34D * ToNum(k_1208)));
{
double i_1487 = 0;
i_1487 = 0D;
while (true) {
if (!((i_1487 < n_1485))) break;
double a_1489 = 0;
double x_1490 = 0;
double y_1491 = 0;
double hh_1492 = 0;
double lean_1493 = 0;
a_1489 = ((i_1487 / n_1485) * ToNum(TAU_22));
x_1490 = (FdLibm.Cos(a_1489) * cr_1486);
y_1491 = ((FdLibm.Sin(a_1489) * cr_1486) * 0.22);
hh_1492 = ((24D + (80D * ToNum(k_1208))) * (0.6 + (0.4 * FdLibm.Sin(((i_1487 * 2.3) + 1D)))));
lean_1493 = (FdLibm.Cos(a_1489) * (10D + (30D * ToNum(k_1208))));
if ((FdLibm.Sin(a_1489) < (-0.3))) {
goto _cont1488;
}
cd_1484.S("M").V(Call(r2_20, V.Undef, ((V)((x_1490 - 6D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1491)))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1490 + (lean_1493 * 0.4)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1491 - (hh_1492 * 0.6)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1490 + lean_1493))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1491 - hh_1492))))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_1490 + (lean_1493 * 0.5)) + 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1491 - (hh_1492 * 0.5)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1490 + 6D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1491)))).S("Z");
_cont1488: ;
i_1487++;
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)(cd_1484.Str))).Put("fill", ((V)("#e6f8ff"))).Put("stroke", ((V)("#8fd6ff"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linejoin", ((V)("round"))).V, crown_1246);
}
{
double i_1494 = 0;
i_1494 = 0D;
while (true) {
if (!((i_1494 < 4D))) break;
InvokeC(GetC(fx_1241, "ring", ref _ic[411]), "push", ref _ic[412], Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", ((V)(LX_1219))).Put("cy", ((V)(WY_1218))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)((3D - (i_1494 * 0.5))))).Put("opacity", ((V)(0D))).V, splG_1229));
i_1494++;
}
}
InvokeC(InvokeC(friends_630, "filter", ref _ic[423], Fn((V _arrowThis1519, int _argc1512, V fr_1518, V _a1515, V _a1516, V _a1517, V[] _rest1513) => {
return (!(Truthy(GetC(fr_1518, "in", ref _ic[422]))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _ic[424], Fn((V _arrowThis1503, int _argc1496, V fr_1502, V _a1499, V _a1500, V _a1501, V[] _rest1497) => {
V e0_1504 = default;
V e_1505 = default;
V x1_1506 = default;
double y1_1507 = 0;
double mx_1508 = 0;
double my_1509 = 0;
V dd_1510 = default;
V len_1511 = default;
if (LtN(k_1208, 0.3)) {
return default;
}
e0_1504 = Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", Call(r2_20, V.Undef, ((V)((10D + (16D * ToNum(k_1208))))))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0D))).Put("stroke-dasharray", ((V)("1 999"))).V, splG_1229);
e_1505 = Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#8fd8ff"))).Put("stroke-width", Call(r2_20, V.Undef, ((V)((6D + (12D * ToNum(k_1208))))))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0D))).Put("stroke-dasharray", ((V)("1 999"))).V, splG_1229);
x1_1506 = Add(GetC(fr_1502, "x", ref _ic[413]), ((V)((ToNum(GetC(fr_1502, "side", ref _ic[414])) * 10D))));
y1_1507 = (ToNum(GetC(fr_1502, "y", ref _ic[415])) - 50D);
mx_1508 = (ToNum(Add(((V)(LX_1219)), x1_1506)) / 2D);
my_1509 = ((Min(WY_1218, y1_1507) - 60D) - (80D * ToNum(k_1208)));
dd_1510 = ((V)(JsStrBuf.Begin().S("M").N(LX_1219).S(" ").N(WY_1218).S("Q").V(Call(r2_20, V.Undef, ((V)(mx_1508)))).S(" ").V(Call(r2_20, V.Undef, ((V)(my_1509)))).S(" ").V(Call(r2_20, V.Undef, x1_1506)).S(" ").V(Call(r2_20, V.Undef, ((V)(y1_1507)))).End()));
InvokeC(e_1505, "setAttribute", ref _ic[416], ((V)("d")), dd_1510);
InvokeC(e0_1504, "setAttribute", ref _ic[417], ((V)("d")), dd_1510);
len_1511 = (Truthy(GetC(e_1505, "getTotalLength", ref _ic[419])) ? InvokeC(e_1505, "getTotalLength", ref _ic[418]) : ((V)(400D)));
InvokeC(GetC(fx_1241, "sheets", ref _ic[420]), "push", ref _ic[421], NewObj(3).Put("e", e_1505).Put("len", len_1511).Put("fr", fr_1502).V, NewObj(3).Put("e", e0_1504).Put("len", len_1511).Put("fr", fr_1502).V);
return default;
}, 1, "", true));
if (GeN(k_1208, 0.5)) {
InvokeC(InvokeC(Arr(((V)((-0.62))), ((V)((-0.2))), ((V)(0.3)), ((V)(0.7))), "slice", ref _ic[427], ((V)(0D)), ((V)((GtN(k_1208, 0.85) ? 4D : 2D)))), "forEach", ref _ic[428], Fn((V _arrowThis1528, int _argc1520, V u_1526, V i_1527, V _a1524, V _a1525, V[] _rest1521) => {
double x_1529 = 0;
double y0_1530 = 0;
V e_1531 = default;
V pd_1532 = default;
x_1529 = (PX_1212 + (ToNum(u_1526) * RX_1214));
y0_1530 = ((PY_1213 + 4D) + ((RY_1215 * System.Math.Sqrt((1D - (ToNum(u_1526) * ToNum(u_1526))))) * 0.95));
e_1531 = Call(S_17, V.Undef, ((V)("path")), NewObj(7).Put("d", ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_1529 - 9D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_1530)))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1529 - 12D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1530 + 26D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1529 - 7D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1530 + 46D))))).S("H").V(Call(r2_20, V.Undef, ((V)((x_1529 + 7D))))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1529 + 12D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1530 + 26D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1529 + 9D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_1530)))).S("Z").End()))).Put("fill", ((V)("#9fe0ff"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.4))).Put("opacity", ((V)(0D))).Put("transform", ((V)("scale(1 0.01)"))).Put("transform-origin", ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_1529)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_1530)))).S("px").End()))).V, spillG_1235);
pd_1532 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)(x_1529)))).Put("cy", Call(r2_20, V.Undef, ((V)((y0_1530 + 50D))))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#8fd6ff"))).Put("opacity", ((V)(0.7))).V, spillG_1235);
InvokeC(GetC(fx_1241, "spills", ref _ic[425]), "push", ref _ic[426], NewObj(3).Put("e", e_1531).Put("pd", pd_1532).Put("dl", ((V)((0.12 + (ToNum(i_1527) * 0.07))))).V);
return default;
}, 2, "", true));
}
InvokeC(friends_630, "forEach", ref _ic[436], Fn((V _arrowThis1540, int _argc1533, V fr_1539, V _a1536, V _a1537, V _a1538, V[] _rest1534) => {
Set(fr_1539, "pud", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", GetC(fr_1539, "x", ref _ic[429])).Put("cy", (Truthy(GetC(fr_1539, "in", ref _ic[431])) ? ((V)((-99D))) : Add(GetC(fr_1539, "y", ref _ic[430]), ((V)(2D))))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#8fd6ff"))).Put("opacity", ((V)(0.75))).V));
InvokeC(scB_575, "insertBefore", ref _ic[433], GetC(fr_1539, "pud", ref _ic[432]), water_1223);
Set(fr_1539, "slap", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z"))).Put("fill", ((V)("#bfeaff"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).Put("opacity", ((V)(0D))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_1539, "x", ref _ic[434])).S(" ").N((ToNum(GetC(fr_1539, "y", ref _ic[435])) - 40D)).S(")").End()))).V, scF_581));
return default;
}, 1, "", true));
shakeG_1247 = Arr(scB_575, scF_581);
return NewObj(1).Put("update", Fn((V _self1541, int _argc1542, V dt_1548, V t_1549, V _a1546, V _a1547, V[] _rest1543) => {
double ts_1550 = 0;
if (_self1541.IsNullish) _self1541 = GlobalV;
ts_1550 = ((ToNum(t_1549) - ToNum(T0p_1238)) / 1000D);
if (!(Truthy(hit_1242))) {
V u_1551 = default;
V y_1552 = default;
u_1551 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1549) - ToNum(fallAt_1239)) / (ToNum(hitAt_1240) - ToNum(fallAt_1239))))), ((V)(0D)), ((V)(1D)));
y_1552 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1218 + 48D))), ((V)((ToNum(u_1551) * ToNum(u_1551)))));
InvokeC(me_625, "set", ref _ic[437], ((V)(LX_1219)), y_1552, ((V)(128D)));
InvokeC(me_625, "rot", ref _ic[438], ((V)((GeN(v_1209, 75D) ? (ToNum(u_1551) * 540D) : 0D))), ((V)(50D)), ((V)(62D)));
InvokeC(me_625, "pose", ref _ic[439], (GeN(v_1209, 75D) ? NewObj(7).Put("sit", ((V)(1D))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("sq", ((V)(0.08))).Put("close", ((V)(0.4))).Put("open", ((V)(0.6))).Put("hap", ((V)(1D))).V : NewObj(6).Put("armL", ((V)(165D))).Put("armR", ((V)(165D))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V));
InvokeC(me_625, "hide", ref _ic[440], (Lt(t_1549, fallAt_1239) ? V.True : V.False));
if (Ge(t_1549, hitAt_1240)) {
hit_1242 = (true ? V.True : V.False);
Call(boom_1248, V.Undef, t_1549);
}
} else {
double u_1553 = 0;
u_1553 = ((ToNum(t_1549) - ToNum(hitAt_1240)) / 1000D);
InvokeC(me_625, "rot", ref _ic[441], ((V)(0D)));
InvokeC(GetIdx(rings_1233, 0D), "setAttribute", ref _ic[442], ((V)("opacity")), ((V)(((u_1553 < 0.38) ? 0D : 0.85))));
if ((u_1553 < 0.38)) {
InvokeC(me_625, "hide", ref _ic[443], (true ? V.True : V.False));
} else {
InvokeC(me_625, "hide", ref _ic[444], (false ? V.True : V.False));
InvokeC(me_625, "set", ref _ic[445], ((V)(LX_1219)), ((V)((((WY_1218 + 36D) + (FdLibm.Sin((u_1553 * 3D)) * 2D)) + ((u_1553 < 0.6) ? ((0.6 - u_1553) * 60D) : 0D)))), ((V)(128D)));
InvokeC(me_625, "pose", ref _ic[446], NewObj(6).Put("sit", ((V)(1D))).Put("armL", ((V)((130D + (30D * FdLibm.Sin((u_1553 * 7D))))))).Put("armR", ((V)((130D - (30D * FdLibm.Sin((u_1553 * 7D))))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.5))).V);
}
}
if (Truthy(hit_1242)) {
double u_1554 = 0;
double ch_1555 = 0;
double hc_1556 = 0;
V cu_1557 = default;
V cf_1558 = default;
V wy_1559 = default;
double sh_1560 = 0;
double sx_1561 = 0;
double sy_1562 = 0;
u_1554 = ((ToNum(t_1549) - ToNum(hitAt_1240)) / 1000D);
ch_1555 = ((u_1554 < 0.28) ? FdLibm.Sin((((u_1554 / 0.28) * System.Math.PI) / 2D)) : Max(0D, (1D - ((u_1554 - 0.28) / (0.6 + (0.5 * ToNum(k_1208)))))));
hc_1556 = ((60D + (270D * ToNum(k_1208))) / 100D);
InvokeC(col_1243, "setAttribute", ref _ic[447], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + ((0.4 * ToNum(k_1208)) * (1D - ch_1555))))))).S(" ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (ch_1555 * hc_1556)))))).S(")").End())));
InvokeC(col_1243, "setAttribute", ref _ic[448], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.95 * Min(1D, (ch_1555 * 2.5)))))));
InvokeC(jets_1244, "forEach", ref _ic[455], Fn((V _arrowThis1570, int _argc1563, V j_1569, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
double w_1571 = 0;
double c2_1572 = 0;
w_1571 = (u_1554 - ToNum(GetC(j_1569, "dl", ref _ic[449])));
c2_1572 = ((w_1571 < 0D) ? 0D : ((w_1571 < 0.3) ? FdLibm.Sin((((w_1571 / 0.3) * System.Math.PI) / 2D)) : Max(0D, (1D - ((w_1571 - 0.3) / (0.55 + (0.45 * ToNum(k_1208))))))));
InvokeC(GetC(j_1569, "e", ref _ic[451]), "setAttribute", ref _ic[452], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(") scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (c2_1572 * ToNum(GetC(j_1569, "hj", ref _ic[450])))))))).S(")").End())));
InvokeC(GetC(j_1569, "e", ref _ic[453]), "setAttribute", ref _ic[454], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.88 * Min(1D, (c2_1572 * 2.5)))))));
return default;
}, 1, "", true));
cu_1557 = Call(cl_18, V.Undef, ((V)((u_1554 / 0.2))), ((V)(0D)), ((V)(1D)));
cf_1558 = ((u_1554 < 0.5) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)((1D - ((u_1554 - 0.5) / 0.45)))), ((V)(0D)), ((V)(1D))));
InvokeC(crown_1246, "setAttribute", ref _ic[456], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1219).S(" ").N(WY_1218).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.5 * ToNum(cu_1557))))))).S(" ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (ToNum(cu_1557) * ToNum(cf_1558))))))).S(")").End())));
InvokeC(crown_1246, "setAttribute", ref _ic[457], ((V)("opacity")), Call(r2_20, V.Undef, cf_1558));
InvokeC(GetC(fx_1241, "ring", ref _ic[461]), "forEach", ref _ic[462], Fn((V _arrowThis1581, int _argc1573, V e_1579, V i_1580, V _a1577, V _a1578, V[] _rest1574) => {
double w_1582 = 0;
double r_1583 = 0;
w_1582 = (u_1554 - (ToNum(i_1580) * 0.15));
if ((w_1582 < 0D)) {
return default;
}
r_1583 = (14D + (((RX_1214 - IR_1217) - 20D) * (1D - FdLibm.Exp(((-w_1582) * 2.4)))));
InvokeC(e_1579, "setAttribute", ref _ic[458], ((V)("rx")), Call(r2_20, V.Undef, ((V)(r_1583))));
InvokeC(e_1579, "setAttribute", ref _ic[459], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1583 * 0.2)))));
InvokeC(e_1579, "setAttribute", ref _ic[460], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(Call(cl_18, V.Undef, ((V)((1D - (w_1582 / 1.4)))), ((V)(0D)), ((V)(1D)))) * 0.85)))));
return default;
}, 2, "", true));
InvokeC(GetC(fx_1241, "sheets", ref _ic[468]), "forEach", ref _ic[469], Fn((V _arrowThis1591, int _argc1584, V q_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
V w_1592 = default;
V fade_1593 = default;
w_1592 = Call(cl_18, V.Undef, ((V)(((u_1554 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_1593 = Call(cl_18, V.Undef, ((V)((1D - ((u_1554 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_1590, "e", ref _ic[464]), "setAttribute", ref _ic[465], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1590, "len", ref _ic[463])) * ToNum(w_1592)))))).S(" 999").End())));
InvokeC(GetC(q_1590, "e", ref _ic[466]), "setAttribute", ref _ic[467], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_1593))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1241, "spills", ref _ic[479]), "forEach", ref _ic[480], Fn((V _arrowThis1601, int _argc1594, V q_1600, V _a1597, V _a1598, V _a1599, V[] _rest1595) => {
V w_1602 = default;
V fade_1603 = default;
w_1602 = Call(cl_18, V.Undef, ((V)(((u_1554 - ToNum(GetC(q_1600, "dl", ref _ic[470]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_1603 = Call(cl_18, V.Undef, ((V)((1D - ((u_1554 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_1600, "e", ref _ic[471]), "setAttribute", ref _ic[472], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_1602)))))).S(")").End())));
InvokeC(GetC(q_1600, "e", ref _ic[473]), "setAttribute", ref _ic[474], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_1603))))));
InvokeC(GetC(q_1600, "pd", ref _ic[475]), "setAttribute", ref _ic[476], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_1602)) * ToNum(Add(((V)(0.5)), k_1208))))))));
InvokeC(GetC(q_1600, "pd", ref _ic[477]), "setAttribute", ref _ic[478], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_1602)) * ToNum(Add(((V)(0.5)), k_1208))))))));
return default;
}, 1, "", true));
wy_1559 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((((FdLibm.Sin((u_1554 * 12D)) * ToNum(k_1208)) * 5D) * FdLibm.Exp(((-u_1554) * 1.6))))))).S(")").End()));
InvokeC(water_1223, "setAttribute", ref _ic[481], ((V)("transform")), wy_1559);
InvokeC(waterF_1231, "setAttribute", ref _ic[482], ((V)("transform")), wy_1559);
InvokeC(Arr(duckG_1226, ballG_1227), "forEach", ref _ic[484], Fn((V _arrowThis1612, int _argc1604, V g_1610, V i_1611, V _a1608, V _a1609, V[] _rest1605) => {
double bx_1613 = 0;
double by_1614 = 0;
bx_1613 = ((((Truthy(i_1611) ? 1D : (-1D)) * 18D) * ToNum(k_1208)) * Min(1D, (u_1554 * 3D)));
by_1614 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_1554 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1208)))) * (GtN(k_1208, 0.4) ? 1D : 0.3));
InvokeC(g_1610, "setAttribute", ref _ic[483], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_1611) ? (PX_1212 + 122D) : (PX_1212 - 112D)) + bx_1613))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1218 + 2D) + by_1614))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_1614 * (Truthy(i_1611) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_1560 = (ToNum(GetC(st_632, "shake", ref _ic[485])) * FdLibm.Exp(((-u_1554) * 4D)));
sx_1561 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[486])) - 0.5) * sh_1560);
sy_1562 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[487])) - 0.5) * sh_1560);
InvokeC(shakeG_1247, "forEach", ref _ic[489], Fn((V _arrowThis1622, int _argc1615, V g_1621, V _a1618, V _a1619, V _a1620, V[] _rest1616) => {
return InvokeC(g_1621, "setAttribute", ref _ic[488], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_1561)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_1562)))).S(")").End())));
}, 1, "", true));
}
InvokeC(friends_630, "forEach", ref _ic[551], Fn((V _arrowThis1631, int _argc1623, V fr_1629, V i_1630, V _a1627, V _a1628, V[] _rest1624) => {
V c_1632 = default;
V E_1633 = default;
c_1632 = GetC(fr_1629, "c", ref _ic[490]);
E_1633 = NewObj(6).Put("ly", ((V)((-0.8)))).Put("lx", ((V)(((LX_1219 - ToNum(GetC(fr_1629, "x", ref _ic[491]))) / 400D)))).Put("open", ((V)(0.4))).Put("armR", ((V)(110D))).Put("armL", ((V)(40D))).Put("smile", ((V)(0.6))).V;
if (Truthy(GetC(fr_1629, "in", ref _ic[492]))) {
Set(E_1633, "sit", ((V)(1D)));
}
if (Truthy(hit_1242)) {
double u_1634 = 0;
double kn_1635 = 0;
u_1634 = ((ToNum(t_1549) - ToNum(GetC(fr_1629, "hitAt", ref _ic[493]))) / 1000D);
if ((!(IsFiniteV(GetC(fr_1629, "hitAt", ref _ic[494]))) || (u_1634 < 0D))) {
E_1633 = NewObj(7).Put("ly", ((V)((-0.3)))).Put("lx", ((V)(((LX_1219 - ToNum(GetC(fr_1629, "x", ref _ic[495]))) / 300D)))).Put("open", ((V)(0.6))).Put("armL", ((V)(60D))).Put("armR", ((V)(60D))).Put("sq", ((V)(0.04))).Put("sit", ((V)((Truthy(GetC(fr_1629, "in", ref _ic[496])) ? 1D : 0D)))).V;
} else {
if (LtN(k_1208, 0.3)) {
E_1633 = NewObj(6).Put("armL", ((V)((150D + (20D * FdLibm.Sin((u_1634 * 14D))))))).Put("armR", ((V)((150D - (20D * FdLibm.Sin((u_1634 * 14D))))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("sit", ((V)((Truthy(GetC(fr_1629, "in", ref _ic[497])) ? 1D : 0D)))).V;
} else {
double shake_1636 = 0;
shake_1636 = (((u_1634 > 1.3) && (u_1634 < 2.1)) ? ((FdLibm.Sin((u_1634 * 50D)) * 14D) * (1D - ((u_1634 - 1.3) / 0.8))) : 0D);
E_1633 = NewObj(9).Put("tilt", ((V)(shake_1636))).Put("sq", ((V)(((u_1634 < 0.25) ? 0.12 : 0.02)))).Put("armL", ((V)(((u_1634 < 1.2) ? 120D : 150D)))).Put("armR", ((V)(((u_1634 < 1.2) ? 120D : 150D)))).Put("open", ((V)(0.7))).Put("hap", ((V)(((u_1634 > 1.3) ? 1D : 0D)))).Put("smile", ((V)(((u_1634 > 1.3) ? 1D : 0D)))).Put("close", ((V)(((u_1634 < 0.5) ? 0.8 : 0D)))).Put("sit", ((V)((Truthy(GetC(fr_1629, "in", ref _ic[498])) ? 1D : 0D)))).V;
if (Truthy((((V)(shake_1636)) is var _t1637 && !Truthy(_t1637) ? _t1637 : (LtN(InvokeC(G("Math"), "random", ref _ic[499]), 0.5) ? V.True : V.False)))) {
Invoke(ctx_561, "burst", Add(Add(GetC(fr_1629, "x", ref _ic[500]), GetC(fr_1629, "dx", ref _ic[501])), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[502])) - 0.5) * 40D)))), ((V)((ToNum(Add(GetC(fr_1629, "y", ref _ic[503]), GetC(fr_1629, "dy", ref _ic[504]))) - 50D))), ((V)("drop")), ((V)(2D)), NewObj(4).Put("v", ((V)(120D))).Put("spread", TAU_22).Put("life", ((V)(0.5))).Put("g", ((V)(300D))).V);
}
}
}
kn_1635 = (Truthy((GetC(fr_1629, "knock", ref _ic[505]) is var _t1638 && !Truthy(_t1638) ? _t1638 : ((u_1634 > 0D) ? V.True : V.False))) ? ((u_1634 < 0.25) ? (u_1634 / 0.25) : ((u_1634 < 1D) ? 1D : Max(0D, (1D - ((u_1634 - 1D) / 0.35))))) : 0D);
if (Truthy((GetC(fr_1629, "in", ref _ic[506]) is var _t1639 && !Truthy(_t1639) ? _t1639 : GetC(fr_1629, "knock", ref _ic[507])))) {
double a_1640 = 0;
a_1640 = (((u_1634 > 0D) && (u_1634 < 1D)) ? FdLibm.Sin(((u_1634 / 1D) * System.Math.PI)) : 0D);
Set(fr_1629, "dy", ((V)(((-a_1640) * (60D + (120D * ToNum(k_1208)))))));
InvokeC(c_1632, "rot", ref _ic[508], ((V)((((u_1634 > 0D) && (u_1634 < 1D)) ? (u_1634 * 360D) : 0D))), ((V)(50D)), ((V)(60D)));
InvokeC(GetIdx(rings_1233, 1D), "setAttribute", ref _ic[509], ((V)("opacity")), ((V)(((a_1640 > 0.15) ? 0D : 0.85))));
} else {
double lb_1641 = 0;
lb_1641 = (((!(Truthy(GetC(fr_1629, "knock", ref _ic[510]))) && GeN(k_1208, 0.55)) && (u_1634 > 0D)) ? ((u_1634 < 0.2) ? (u_1634 / 0.2) : Max(0D, (1D - ((u_1634 - 0.5) / 0.6)))) : 0D);
Set(fr_1629, "rot", ((V)((((kn_1635 * ToNum(GetC(fr_1629, "side", ref _ic[511]))) * 78D) + ((lb_1641 * ToNum(GetC(fr_1629, "side", ref _ic[512]))) * 16D)))));
Set(fr_1629, "dx", ((V)((((kn_1635 * ToNum(GetC(fr_1629, "side", ref _ic[513]))) * 26D) + ((lb_1641 * ToNum(GetC(fr_1629, "side", ref _ic[514]))) * 10D)))));
InvokeC(c_1632, "rot", ref _ic[516], GetC(fr_1629, "rot", ref _ic[515]), ((V)(50D)), ((V)(92D)));
}
if (Truthy((((u_1634 > 0D) ? V.True : V.False) is var _t1642 && !Truthy(_t1642) ? _t1642 : GetC(fr_1629, "wet", ref _ic[517])))) {
V w_1643 = default;
w_1643 = Call(cl_18, V.Undef, ((V)((u_1634 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_1629, "slap", ref _ic[518]), "setAttribute", ref _ic[519], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w_1643))) * ((u_1634 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_1629, "slap", ref _ic[524]), "setAttribute", ref _ic[525], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_1629, "x", ref _ic[520]), GetC(fr_1629, "dx", ref _ic[521])))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_1629, "y", ref _ic[522]), GetC(fr_1629, "dy", ref _ic[523]))) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w_1643))))))).S(")").End())));
if (!(Truthy(GetC(fr_1629, "in", ref _ic[526])))) {
double pw_1644 = 0;
pw_1644 = (ToNum(Call(cl_18, V.Undef, ((V)((u_1634 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1208))));
InvokeC(GetC(fr_1629, "pud", ref _ic[527]), "setAttribute", ref _ic[528], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_1644))))));
InvokeC(GetC(fr_1629, "pud", ref _ic[529]), "setAttribute", ref _ic[530], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_1644))))));
InvokeC(GetC(fr_1629, "pud", ref _ic[533]), "setAttribute", ref _ic[534], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_1629, "x", ref _ic[531]), ((V)((ToNum(GetC(fr_1629, "dx", ref _ic[532])) * 0.5))))));
}
}
InvokeC(c_1632, "set", ref _ic[540], Add(GetC(fr_1629, "x", ref _ic[535]), GetC(fr_1629, "dx", ref _ic[536])), Add(GetC(fr_1629, "y", ref _ic[537]), GetC(fr_1629, "dy", ref _ic[538])), GetC(fr_1629, "size", ref _ic[539]));
if (GtN(GetC(fr_1629, "wet", ref _ic[541]), 0D)) {
OpSet(fr_1629, "dripT", 1, dt_1548);
if (LeN(GetC(fr_1629, "dripT", ref _ic[542]), 0D)) {
Set(fr_1629, "dripT", ((V)(0.07)));
Invoke(ctx_561, "burst", Add(Add(GetC(fr_1629, "x", ref _ic[543]), GetC(fr_1629, "dx", ref _ic[544])), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[545])) - 0.5) * 46D)))), ((V)(((ToNum(Add(GetC(fr_1629, "y", ref _ic[546]), GetC(fr_1629, "dy", ref _ic[547]))) - 20D) - (ToNum(InvokeC(G("Math"), "random", ref _ic[548])) * 60D)))), ((V)("drop")), ((V)(2D)), NewObj(6).Put("v", ((V)(30D))).Put("dir", ((V)((System.Math.PI / 2D)))).Put("spread", ((V)(0.5))).Put("life", ((V)(0.7))).Put("g", ((V)(420D))).Put("k", ((V)(1.3))).V);
}
Set(fr_1629, "wet", ((V)(Max(0D, (ToNum(GetC(fr_1629, "wet", ref _ic[549])) - (ToNum(dt_1548) * 0.2))))));
}
}
InvokeC(c_1632, "pose", ref _ic[550], E_1633);
return default;
}, 2, "", true));
if (Truthy(((hit_1242 is var _t1645 && !Truthy(_t1645) ? _t1645 : (((ToNum(t_1549) - ToNum(hitAt_1240)) > 3300D) ? V.True : V.False)) is var _t1646 && !Truthy(_t1646) ? _t1646 : (!(Truthy(GetC(st_632, "done", ref _ic[552]))) ? V.True : V.False)))) {
Set(st_632, "done", ((V)(1D)));
InvokeC(ctx_561, "finish", ref _ic[555], NewObj(2).Put("sub", ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1209))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_632, "top", ref _ic[553])))).S(" \u00b7 ").V(GetC(st_632, "boosts", ref _ic[554])).S(" boosts").End()))).Put("delay", ((V)(700D))).V);
}
Call(hud__644, V.Undef, dt_1548, t_1549);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_642 = Fn((V _self1647, int _argc1648, V dt_1654, V t_1655, V _a1652, V _a1653, V[] _rest1649) => {
V fly_1656 = default;
V fk_1657 = default;
Tup ct_1658 = default;
double sx_1659 = 0;
double sy_1660 = 0;
Tup cam_1661 = default;
V zz_1662 = default;
V tr_1663 = default;
if (_self1647.IsNullish) _self1647 = GlobalV;
fly_1656 = (SEqS(GetC(st_632, "phase", ref _ic[556]), "fly") ? V.True : V.False);
fk_1657 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_632, "v", ref _ic[557])) - VB_39) / 70D))), ((V)(0D)), ((V)(1D)));
Set(st_632, "z", Call(lerp_19, V.Undef, GetC(st_632, "z", ref _ic[558]), ((V)((Z0_628 * (1D + (0.07 * ToNum(GetC(st_632, "punch", ref _ic[559]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1654)) * 6D)))))));
Set(st_632, "lc", Call(lerp_19, V.Undef, GetC(st_632, "lc", ref _ic[560]), (Truthy(fly_1656) ? GetC(st_632, "lc", ref _ic[561]) : ((V)((0.5 * ToNum(GetC(st_632, "l", ref _ic[562])))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1654)) * 5D)))))));
if (!(Truthy(fly_1656))) {
Set(st_632, "sc", GetC(st_632, "s", ref _ic[563]));
} else {
Set(st_632, "sc", Call(lerp_19, V.Undef, GetC(st_632, "sc", ref _ic[564]), ((V)((LEN_45 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1654)) * 3D)))))));
}
ct_1658 = new Tup(Call(lerp_19, V.Undef, C0_626.Get(0), C1_627.Get(0), fk_1657), Call(lerp_19, V.Undef, C0_626.Get(1), C1_627.Get(1), fk_1657));
Set(st_632, "cx", Call(lerp_19, V.Undef, GetC(st_632, "cx", ref _ic[565]), ct_1658.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1654)) * 2.5)))))));
Set(st_632, "cy", Call(lerp_19, V.Undef, GetC(st_632, "cy", ref _ic[566]), ct_1658.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1654)) * 2.5)))))));
sx_1659 = 0D;
sy_1660 = 0D;
if (GtN(GetC(st_632, "shake", ref _ic[567]), 0.2)) {
sx_1659 = (((ToNum(InvokeC(G("Math"), "random", ref _ic[568])) - 0.5) * 2D) * ToNum(GetC(st_632, "shake", ref _ic[569])));
sy_1660 = (((ToNum(InvokeC(G("Math"), "random", ref _ic[570])) - 0.5) * 2D) * ToNum(GetC(st_632, "shake", ref _ic[571])));
OpSet(st_632, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_1654)) * 7D)))));
}
if (((SEqS(GetC(st_632, "phase", ref _ic[572]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[573]), "ramp")) && GtN(GetC(st_632, "v", ref _ic[574]), 62D))) {
double a_1664 = 0;
a_1664 = (((ToNum(GetC(st_632, "v", ref _ic[575])) - 62D) / 45D) * 1.4);
sx_1659 = (sx_1659 + ((ToNum(InvokeC(G("Math"), "random", ref _ic[576])) - 0.5) * a_1664));
sy_1660 = (sy_1660 + ((ToNum(InvokeC(G("Math"), "random", ref _ic[577])) - 0.5) * a_1664));
}
cam_1661 = CallT(Wp_29, V.Undef, GetC(st_632, "sc", ref _ic[578]), GetC(st_632, "lc", ref _ic[579]), ((V)((SH_48 * 0.85))));
Set(st_632, "tx", ((V)((ToNum(Add(GetC(st_632, "cx", ref _ic[580]), ((V)(sx_1659)))) - (ToNum(GetC(st_632, "z", ref _ic[581])) * ToNum(cam_1661.Get(0)))))));
Set(st_632, "ty", ((V)((ToNum(Add(GetC(st_632, "cy", ref _ic[582]), ((V)(sy_1660)))) - (ToNum(GetC(st_632, "z", ref _ic[583])) * ToNum(cam_1661.Get(1)))))));
zz_1662 = InvokeC(GetC(st_632, "z", ref _ic[584]), "toFixed", ref _ic[585], ((V)(5D)));
tr_1663 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_1662).S(" 0 0 ").V(zz_1662).S(" ").V(Call(r2_20, V.Undef, GetC(st_632, "tx", ref _ic[586]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_632, "ty", ref _ic[587]))).S(")").End()));
InvokeC(wB_568, "setAttribute", ref _ic[588], ((V)("transform")), tr_1663);
InvokeC(wF_576, "setAttribute", ref _ic[589], ((V)("transform")), tr_1663);
Call(ensure_599, V.Undef, GetC(st_632, "sc", ref _ic[590]), GetC(st_632, "z", ref _ic[591]));
Call(feed_607, V.Undef, GetC(st_632, "sc", ref _ic[592]), GetC(st_632, "z", ref _ic[593]));
return default;
}, 2, "camera", false);
place_643 = Fn((V _self1665, int _argc1666, V t_1672, V dt_1673, V _a1670, V _a1671, V[] _rest1667) => {
V gh_1674 = default;
V gp_1675 = default;
double air_1676 = 0;
V ride_1677 = default;
double bob_1678 = 0;
Tup p_1679 = default;
if (_self1665.IsNullish) _self1665 = GlobalV;
gh_1674 = (SEqS(GetC(st_632, "phase", ref _ic[597]), "fly") ? (LtN(GetC(st_632, "s", ref _ic[595]), LEN_45) ? Call(HS_58, V.Undef, GetC(st_632, "s", ref _ic[594])) : ((V)(0D))) : Call(HS_58, V.Undef, GetC(st_632, "s", ref _ic[596])));
gp_1675 = Call(Wp_29, V.Undef, GetC(st_632, "s", ref _ic[598]), GetC(st_632, "l", ref _ic[599]), gh_1674);
air_1676 = (ToNum(GetC(st_632, "h", ref _ic[600])) - ToNum(gh_1674));
InvokeC(meSh_584, "setAttribute", ref _ic[602], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_1675)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic[601])).S(")").End())));
InvokeC(meSh_584, "setAttribute", ref _ic[603], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_1676 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_584, "setAttribute", ref _ic[605], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic[604]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_1676 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_586 = Add(CallT(Wp_29, V.Undef, GetC(st_632, "s", ref _ic[606]), GetC(st_632, "l", ref _ic[607]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k1680 in new JsIter(stands_585)) {
V o_1681 = default;
o_1681 = _k1680;
V fr_1682 = default;
fr_1682 = (Gt(GetC(o_1681, "d", ref _ic[608]), riderD_586) ? V.True : V.False);
if (!SEq(fr_1682, GetC(o_1681, "fr", ref _ic[609]))) {
Call(sortIn_587, V.Undef, o_1681, fr_1682);
}
}
}
ride_1677 = ((SEqS(GetC(st_632, "phase", ref _ic[610]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[611]), "ramp")) ? V.True : V.False);
bob_1678 = (Truthy((ride_1677 is var _t1683 && !Truthy(_t1683) ? _t1683 : (LeN(GetC(st_632, "ha", ref _ic[613]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_1672) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_632, "v", ref _ic[612])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_1679 = CallT(scr_633, V.Undef, GetC(st_632, "s", ref _ic[614]), GetC(st_632, "l", ref _ic[615]), GetC(st_632, "h", ref _ic[616]));
InvokeC(me_625, "set", ref _ic[619], p_1679.Get(0), Add(p_1679.Get(1), ((V)(((5D + bob_1678) * ToNum(GetC(st_632, "z", ref _ic[617])))))), ((V)((K_52 * ToNum(GetC(st_632, "z", ref _ic[618]))))));
InvokeC(me_625, "rot", ref _ic[628], (SEqS(GetC(st_632, "phase", ref _ic[625]), "fly") ? (GeN(GetC(st_632, "lipV", ref _ic[622]), 75D) ? ((V)(Min(360D, ((((ToNum(t_1672) - ToNum(GetC(st_632, "tf", ref _ic[620]))) / 1000D) * 1.6) * 360D)))) : Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_632, "vh", ref _ic[621]))) / 18D))), ((V)((-20D))), ((V)(24D)))) : ((V)((SEqS(GetC(st_632, "phase", ref _ic[624]), "ramp") ? (((-(ToNum(Call(HS_58, V.Undef, GetC(st_632, "s", ref _ic[623]))) - SH_48)) / RH_47) * 16D) : 0D)))), ((V)(50D)), ((V)(((SEqS(GetC(st_632, "phase", ref _ic[626]), "fly") && GeN(GetC(st_632, "lipV", ref _ic[627]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_1677 is var _t1684 && !Truthy(_t1684) ? _t1684 : (LeN(GetC(st_632, "ha", ref _ic[629]), 1D) ? V.True : V.False)) is var _t1685 && !Truthy(_t1685) ? _t1685 : (GtN(GetC(st_632, "v", ref _ic[630]), 42D) ? V.True : V.False)))) {
OpSet(st_632, "trail", 1, dt_1673);
if (LeN(GetC(st_632, "trail", ref _ic[631]), 0D)) {
Tup q_1686 = default;
Set(st_632, "trail", ((V)(0.07)));
q_1686 = CallT(scr_633, V.Undef, ((V)((ToNum(GetC(st_632, "s", ref _ic[632])) - 14D))), GetC(st_632, "l", ref _ic[633]), GetC(st_632, "h", ref _ic[634]));
Invoke(ctx_561, "burst", q_1686.Get(0), ((V)((ToNum(q_1686.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_632, "v", ref _ic[635]), 80D) ? 1D : 0D)))), NewObj(6).Put("v", ((V)((60D + (ToNum(GetC(st_632, "v", ref _ic[636])) * 1.4))))).Put("dir", ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5)))).Put("spread", ((V)(0.9))).Put("life", ((V)(0.45))).Put("g", ((V)(300D))).Put("col", ((V)("#dff4ff"))).V);
}
}
if (Truthy((ride_1677 is var _t1687 && !Truthy(_t1687) ? _t1687 : (GtN(GetC(st_632, "boostT", ref _ic[637]), 0D) ? V.True : V.False)))) {
OpSet(st_632, "sparkT", 1, dt_1673);
if (LeN(GetC(st_632, "sparkT", ref _ic[638]), 0D)) {
Tup q_1688 = default;
Set(st_632, "sparkT", ((V)(0.05)));
q_1688 = CallT(scr_633, V.Undef, ((V)((ToNum(GetC(st_632, "s", ref _ic[639])) - 10D))), GetC(st_632, "l", ref _ic[640]), Add(GetC(st_632, "h", ref _ic[641]), ((V)(20D))));
Invoke(ctx_561, "burst", q_1688.Get(0), q_1688.Get(1), ((V)("star")), ((V)(1D)), NewObj(5).Put("v", ((V)(90D))).Put("dir", ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0))))))).Put("spread", ((V)(0.8))).Put("life", ((V)(0.5))).Put("g", ((V)(0D))).V);
}
}
return default;
}, 2, "place", false);
hud__644 = Fn((V _self1689, int _argc1690, V dt_1696, V t_1697, V _a1694, V _a1695, V[] _rest1691) => {
V v_1698 = default;
Tup tr_1699 = default;
V u_1700 = default;
V vt_1701 = default;
V pr_1702 = default;
V go_1703 = default;
V sk_1704 = default;
double spd_1705 = 0;
double n_1706 = 0;
Tup me0_1707 = default;
if (_self1689.IsNullish) _self1689 = GlobalV;
v_1698 = (SEqS(GetC(st_632, "phase", ref _ic[644]), "pool") ? GetC(st_632, "lipV", ref _ic[642]) : GetC(st_632, "v", ref _ic[643]));
tr_1699 = CallT(tierOf_60, V.Undef, v_1698);
u_1700 = Call(cl_18, V.Undef, ((V)((ToNum(v_1698) / 110D))), ((V)(0D)), ((V)(1D)));
InvokeC(spArc_611, "setAttribute", ref _ic[645], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((arcL_610 * ToNum(u_1700)))))).S(" 999").End())));
InvokeC(spArc_611, "setAttribute", ref _ic[646], ((V)("stroke")), ((V)((LtN(v_1698, 42D) ? "#5cc87a" : (LtN(v_1698, 60D) ? "#3fc0d8" : (LtN(v_1698, 80D) ? "#ffb020" : (LtN(v_1698, 100D) ? "#ff7a3a" : "#ff4d8a")))))));
vt_1701 = ((V)(ToStrS(((V)(Round(ToNum(v_1698)))))));
if (!SEq(GetC(spTx_612, "textContent", ref _ic[647]), vt_1701)) {
Set(spTx_612, "textContent", vt_1701);
}
if (!SEq(GetC(tierTx_615, "textContent", ref _ic[648]), tr_1699.Get(1))) {
Set(tierTx_615, "textContent", tr_1699.Get(1));
InvokeC(tierR_614, "setAttribute", ref _ic[649], ((V)("fill")), tr_1699.Get(2));
}
pr_1702 = Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_632, "s", ref _ic[650])) / LEN_45))), ((V)(0D)), ((V)(1D)));
InvokeC(pgF_617, "setAttribute", ref _ic[651], ((V)("d")), ((V)(JsStrBuf.Begin().S("M40 0H").V(Call(r2_20, V.Undef, ((V)((40D + (274D * ToNum(pr_1702))))))).End())));
InvokeC(pgD_618, "setAttribute", ref _ic[652], ((V)("cx")), Call(r2_20, V.Undef, ((V)((40D + (274D * ToNum(pr_1702)))))));
Set(GetC(hud_583, "style", ref _ic[654]), "opacity", ((V)((SEqS(GetC(st_632, "phase", ref _ic[653]), "ready") ? 0D : 1D))));
if ((SEqS(GetC(st_632, "phase", ref _ic[655]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[656]), "ramp"))) {
InvokeC(ctx_561, "timer", ref _ic[658], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_45 - ToNum(GetC(st_632, "s", ref _ic[657]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_632, "phase", ref _ic[659]), "ready") || SEqS(GetC(st_632, "phase", ref _ic[660]), "pool"))) {
InvokeC(ctx_561, "timer", ref _ic[661], ((V)("")));
}
}
if (SEqS(GetC(st_632, "phase", ref _ic[662]), "pool")) {
return default;
}
go_1703 = (((SEqS(GetC(st_632, "phase", ref _ic[663]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[664]), "ramp")) || SEqS(GetC(st_632, "phase", ref _ic[665]), "fly")) ? V.True : V.False);
sk_1704 = (Truthy(go_1703) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1698) - 42D) / 55D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_1705 = (((ToNum(v_1698) * KV_38) * ToNum(GetC(st_632, "z", ref _ic[666]))) * 1.7);
n_1706 = Round((6D + (12D * ToNum(sk_1704))));
me0_1707 = CallT(scr_633, V.Undef, GetC(st_632, "s", ref _ic[667]), GetC(st_632, "l", ref _ic[668]), Add(GetC(st_632, "h", ref _ic[669]), ((V)(30D))));
InvokeC(lines_619, "forEach", ref _ic[692], Fn((V _arrowThis1716, int _argc1708, V q_1714, V i_1715, V _a1712, V _a1713, V[] _rest1709) => {
V on_1717 = default;
double len_1718 = 0;
on_1717 = ((LtN(i_1715, n_1706) && GtN(sk_1704, 0D)) ? V.True : V.False);
OpSet(q_1714, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_1705) * ToNum(dt_1696)) * ToNum(GetC(q_1714, "n", ref _ic[670]))))));
OpSet(q_1714, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_1705) * ToNum(dt_1696)) * ToNum(GetC(q_1714, "n", ref _ic[671]))))));
if ((((LtN(GetC(q_1714, "x", ref _ic[672]), (-120D)) || LtN(GetC(q_1714, "y", ref _ic[673]), (-120D))) || Gt(GetC(q_1714, "x", ref _ic[674]), Add(W_564, ((V)(200D))))) || Gt(GetC(q_1714, "y", ref _ic[675]), Add(H_565, ((V)(200D)))))) {
if (Truthy(GetC(q_1714, "near", ref _ic[676]))) {
Set(q_1714, "x", Add(Add(me0_1707.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[677])) * 160D)))));
Set(q_1714, "y", ((V)(((ToNum(me0_1707.Get(1)) - 40D) + (ToNum(InvokeC(G("Math"), "random", ref _ic[678])) * 80D)))));
} else {
Set(q_1714, "x", ((V)((ToNum(W_564) * (0.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[679])) * 0.9))))));
Set(q_1714, "y", ((V)((ToNum(H_565) * (0.05 + (ToNum(InvokeC(G("Math"), "random", ref _ic[680])) * 1.05))))));
if (((Lt(GetC(q_1714, "x", ref _ic[681]), W_564) && Lt(GetC(q_1714, "y", ref _ic[682]), H_565)) && LtN(InvokeC(G("Math"), "random", ref _ic[683]), 0.6))) {
Set(q_1714, "x", Add(W_564, ((V)(20D))));
}
}
}
len_1718 = ((24D + (120D * ToNum(sk_1704))) * ToNum(GetC(q_1714, "n", ref _ic[684])));
InvokeC(GetC(q_1714, "e", ref _ic[687]), "setAttribute", ref _ic[688], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_1714, "x", ref _ic[685]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1714, "y", ref _ic[686]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_1718))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_1718))))).End())));
InvokeC(GetC(q_1714, "e", ref _ic[690]), "setAttribute", ref _ic[691], ((V)("opacity")), (Truthy(on_1717) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_1714, "near", ref _ic[689])) ? 0.85 : 0.6) * ToNum(sk_1704))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{ V _t1719 = ctx_561;
if (_t1719.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1719));
{ V _t1720 = Get(_t1719, "bg");
bg_562 = _t1720; }
{ V _t1721 = Get(_t1719, "fg");
fg_563 = _t1721; }
{ V _t1722 = Get(_t1719, "W");
W_564 = _t1722; }
{ V _t1723 = Get(_t1719, "H");
H_565 = _t1723; } }
Call(css_80, V.Undef);
look_566 = (GetC(GetC(ctx_561, "G", ref _ic[693]), "_opt", ref _ic[694]) is var _t1724 && Truthy(_t1724) ? _t1724 : ((V)("rainbow")));
slideBg_567 = Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_564, ((V)(40D)))).Put("height", Add(H_565, ((V)(40D)))).Put("fill", ((V)("#79c25c"))).V, bg_562);
wB_568 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_562);
gStart_569 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
gGround_570 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
gEnd_571 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
gDecal_572 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
gShadow_573 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
gBack_574 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_568);
scB_575 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, bg_562);
wF_576 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_563);
gStartF_577 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_576);
gNear_578 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_576);
gEndF_579 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_576);
gFront_580 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_576);
scF_581 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, fg_563);
speedL_582 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_563);
hud_583 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_563);
meSh_584 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic[695]))))))).Put("ry", Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic[696]))))))).Put("fill", ((V)("#2a3a20"))).Put("opacity", ((V)(0.22))).V, gShadow_573);
stands_585 = Arr();
riderD_586 = ((V)(0D));
chunks_590 = New(G("Map"));
Lp_591 = Fn((V _arrowThis1732, int _argc1725, V px_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
return ((V)((ToNum(px_1731) / HW_28)));
}, 1, "", true);
post_592 = Fn((V _arrowThis1745, int _argc1733, V L_1739, V s_1740, V l_1741, V h0_1742, V[] _rest1734) => {
V h1_1743 = default;
V w_1744 = default;
h1_1743 = (_argc1733 > 4 ? _rest1734[0] : V.Undef);
w_1744 = (_argc1733 > 5 ? _rest1734[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1740, l_1741, h0_1742))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1740, l_1741, h1_1743))).S("\" stroke=\"").V(GetC(L_1739, "postD", ref _ic[697])).S("\" stroke-width=\"").V(Add((w_1744 is var _t1746 && Truthy(_t1746) ? _t1746 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1740, l_1741, h0_1742))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1740, l_1741, h1_1743))).S("\" stroke=\"").V(GetC(L_1739, "post", ref _ic[698])).S("\" stroke-width=\"").V((w_1744 is var _t1747 && Truthy(_t1747) ? _t1747 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
farWall_595 = Fn((V _arrowThis1756, int _argc1748, V a_1754, V b_1755, V _a1752, V _a1753, V[] _rest1749) => {
V L_1757 = default;
L_1757 = GetK(LOOK_62, look_566);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, a_1754, ((V)(1D)), ((V)(SH_48))), Call(Wp_29, V.Undef, b_1755, ((V)(1D)), ((V)(SH_48))), Call(Wp_29, V.Undef, b_1755, ((V)(1D)), ((V)((SH_48 + WH_49)))), Call(Wp_29, V.Undef, a_1754, ((V)(1D)), ((V)((SH_48 + WH_49))))))).S("\" fill=\"").V(GetC(L_1757, "face", ref _ic[699])).S("\"/><path d=\"").V(Call(quad_33, V.Undef, a_1754, b_1755, ((V)(1D)), ((V)(1.12)), ((V)((SH_48 + WH_49))))).S("\" fill=\"").V(GetC(L_1757, "top", ref _ic[700])).S("\" stroke=\"").V(GetC(L_1757, "side", ref _ic[701])).S("\" stroke-width=\"1\"/>").End()));
return default;
}, 2, "", true);
items_601 = Arr();
nextI_602 = 0D;
alive_603 = Arr();
sp_608 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_565) - 54D)).S(")").End()))).V, hud_583);
Call(S_17, V.Undef, ((V)("rect")), NewObj(9).Put("x", ((V)((-52D)))).Put("y", ((V)((-50D)))).Put("width", ((V)(104D))).Put("height", ((V)(72D))).Put("rx", ((V)(24D))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.94))).Put("stroke", ((V)("#4a1a73"))).Put("stroke-width", ((V)(2.5))).V, sp_608);
ARC_609 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_610 = (System.Math.PI * 36D);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ARC_609).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ece6fa"))).Put("stroke-width", ((V)(9D))).Put("stroke-linecap", ((V)("round"))).V, sp_608);
spArc_611 = Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ARC_609).Put("fill", ((V)("none"))).Put("stroke", ((V)("#5cc87a"))).Put("stroke-width", ((V)(9D))).Put("stroke-linecap", ((V)("round"))).Put("stroke-dasharray", ((V)("0 999"))).V, sp_608);
spTx_612 = Call(S_17, V.Undef, ((V)("text")), NewObj(6).Put("y", ((V)(0D))).Put("text-anchor", ((V)("middle"))).Put("font-family", ((V)("Fredoka, sans-serif"))).Put("font-weight", ((V)(700D))).Put("font-size", ((V)(25D))).Put("fill", ((V)("#4a1a73"))).V, sp_608);
Set(spTx_612, "textContent", ((V)("0")));
Set(Call(S_17, V.Undef, ((V)("text")), NewObj(7).Put("y", ((V)(15D))).Put("text-anchor", ((V)("middle"))).Put("font-family", ((V)("Nunito, sans-serif"))).Put("font-weight", ((V)(800D))).Put("font-size", ((V)(9.5))).Put("fill", ((V)("#8a6ab0"))).Put("letter-spacing", ((V)(1D))).V, sp_608), "textContent", ((V)("KM/H")));
tierG_613 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)("translate(0 36)"))).V, sp_608);
tierR_614 = Call(S_17, V.Undef, ((V)("rect")), NewObj(8).Put("x", ((V)((-48D)))).Put("y", ((V)((-10D)))).Put("width", ((V)(96D))).Put("height", ((V)(20D))).Put("rx", ((V)(10D))).Put("fill", ((V)("#bfe8ff"))).Put("stroke", ((V)("#4a1a73"))).Put("stroke-width", ((V)(2D))).V, tierG_613);
tierTx_615 = Call(S_17, V.Undef, ((V)("text")), NewObj(6).Put("y", ((V)(4.5))).Put("text-anchor", ((V)("middle"))).Put("font-family", ((V)("Fredoka, sans-serif"))).Put("font-weight", ((V)(700D))).Put("font-size", ((V)(12D))).Put("fill", ((V)("#4a1a73"))).V, tierG_613);
pg_616 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(W_564) / 2D) - 177D))))).S(" ").N((ToNum(H_565) - 20D)).S(")").End()))).V, hud_583);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)("M40 0H314"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(7D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.85))).V, pg_616);
pgF_617 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("d", ((V)("M40 0H40"))).Put("stroke", ((V)("#ff8fc8"))).Put("stroke-width", ((V)(7D))).Put("stroke-linecap", ((V)("round"))).V, pg_616);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)("M24 6V-12M24 -12H36L32 -7L36 -2H24"))).Put("stroke", ((V)("#4a1a73"))).Put("stroke-width", ((V)(2D))).Put("fill", ((V)("#ffd84a"))).Put("stroke-linejoin", ((V)("round"))).V, pg_616);
Call(S_17, V.Undef, ((V)("ellipse")), NewObj(7).Put("cx", ((V)(330D))).Put("cy", ((V)(1D))).Put("rx", ((V)(13D))).Put("ry", ((V)(6D))).Put("fill", ((V)("#5cc2ff"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).V, pg_616);
Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)("M324 -1q3 -9 6 0M330 -1q3 -12 6 0"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).Put("fill", ((V)("none"))).Put("stroke-linecap", ((V)("round"))).V, pg_616);
pgD_618 = Call(S_17, V.Undef, ((V)("circle")), NewObj(4).Put("r", ((V)(7D))).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#4a1a73"))).Put("stroke-width", ((V)(2.4))).V, pg_616);
lines_619 = Arr();
{
double i_1758 = 0;
i_1758 = 0D;
while (true) {
if (!((i_1758 < 18D))) break;
InvokeC(lines_619, "push", ref _ic[705], NewObj(5).Put("e", Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)((NumTruthy((i_1758 % 3D)) ? 2.2 : 3.2)))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0D))).V, speedL_582)).Put("x", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[702])) * ToNum(W_564))))).Put("y", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[703])) * ToNum(H_565))))).Put("n", ((V)((0.6 + (ToNum(InvokeC(G("Math"), "random", ref _ic[704])) * 0.8))))).Put("near", ((i_1758 < 6D) ? V.True : V.False)).V);
i_1758++;
}
}
flash_620 = Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", ((V)((-10D)))).Put("y", ((V)((-10D)))).Put("width", Add(W_564, ((V)(20D)))).Put("height", Add(H_565, ((V)(20D)))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0D))).Put("pointer-events", ((V)("none"))).V, fg_563);
AU_621 = V.Null;
me_625 = InvokeC(ctx_561, "creature", ref _ic[707], GetC(ctx_561, "playerKey", ref _ic[706]), NewObj(1).Put("yaw", ((V)(58D))).V);
InvokeC(me_625, "depth", ref _ic[708], ((V)(0D)));
C0_626 = new Tup(((V)(186D)), ((V)(142D)));
C1_627 = new Tup(((V)(150D)), ((V)(128D)));
Z0_628 = 1.08;
tNow_629 = ((V)(0D));
friends_630 = V.Null;
pool_631 = V.Null;
st_632 = NewObj(32).Put("off", ((V)(0D))).Put("phase", ((V)("ready"))).Put("s", ((V)(ST0_55))).Put("l", ((V)(0D))).Put("tgt", ((V)(0D))).Put("h", ((V)(SH_48))).Put("ha", ((V)(0D))).Put("vh", ((V)(0D))).Put("v", ((V)(0D))).Put("top", ((V)(0D))).Put("z", ((V)(Z0_628))).Put("lc", ((V)(0D))).Put("sc", ((V)(ST0_55))).Put("cx", C0_626.Get(0)).Put("cy", C0_626.Get(1)).Put("stun", ((V)(0D))).Put("boostT", ((V)(0D))).Put("punch", ((V)(0D))).Put("mud", ((V)(0D))).Put("key", ((V)(0D))).Put("t0", ((V)(0D))).Put("yaw", ((V)(58D))).Put("boosts", ((V)(0D))).Put("bonks", ((V)(0D))).Put("shake", ((V)(0D))).Put("toldPool", ((V)(0D))).Put("lipV", ((V)(0D))).Put("k", ((V)(0D))).Put("trail", ((V)(0D))).Put("bot", ((V)(0D))).Put("botT", ((V)(0D))).Put("sparkT", ((V)(0D))).V;
scr_633 = FnTup((V _arrowThis1769, int _argc1760, V s_1766, V l_1767, V h_1768, V _a1765, V[] _rest1761) => {
Tup p_1770 = default;
p_1770 = CallT(Wp_29, V.Undef, s_1766, l_1767, h_1768);
return new Tup(Add(GetC(st_632, "tx", ref _ic[709]), ((V)((ToNum(GetC(st_632, "z", ref _ic[710])) * ToNum(p_1770.Get(0)))))), Add(GetC(st_632, "ty", ref _ic[711]), ((V)((ToNum(GetC(st_632, "z", ref _ic[712])) * ToNum(p_1770.Get(1)))))));
return default;
}, 3, "", true);
drag_635 = V.Null;
api_636 = NewObj(15).Put("option", Fn((V _self1771, int _argc1772, V id_1778, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
if (_self1771.IsNullish) _self1771 = GlobalV;
look_566 = id_1778;
{
foreach (V _k1779 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_590, "keys", ref _ic[713])).V)) {
V i_1780 = default;
i_1780 = _k1779;
Call(dropChunk_598, V.Undef, i_1780);
}
}
Call(buildStatic_600, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self1781, int _argc1782, V _a1784, V _a1785, V _a1786, V _a1787, V[] _rest1783) => {
if (_self1781.IsNullish) _self1781 = GlobalV;
look_566 = (GetC(GetC(ctx_561, "G", ref _ic[714]), "_opt", ref _ic[715]) is var _t1788 && Truthy(_t1788) ? _t1788 : look_566);
Call(reset_634, V.Undef);
Set(st_632, "phase", ((V)("ride")));
Set(st_632, "t0", tNow_629);
InvokeC(ctx_561, "hint", ref _ic[716], ((V)("")));
InvokeC(SFX_21, "whoosh", ref _ic[717]);
Call(windOn_622, V.Undef);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1803, int _argc1797, V _a1799, V _a1800, V _a1801, V _a1802, V[] _rest1798) => {
return ((SEqS(GetC(st_632, "phase", ref _ic[720]), "ride") ? V.True : V.False) is var _t1804 && !Truthy(_t1804) ? _t1804 : InvokeC(ctx_561, "toast", ref _ic[721], ((V)("Drag up / down to switch sides")), ((V)((ToNum(W_564) / 2D))), ((V)((ToNum(H_565) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self1805, int _argc1806, V p_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
if (_self1805.IsNullish) _self1805 = GlobalV;
drag_635 = NewObj(3).Put("x", GetC(p_1812, "x", ref _ic[722])).Put("y", GetC(p_1812, "y", ref _ic[723])).Put("l", GetC(st_632, "tgt", ref _ic[724])).V;
return default;
}, 1, "down", false)).Put("move", Fn((V _self1813, int _argc1814, V p_1820, V _a1817, V _a1818, V _a1819, V[] _rest1815) => {
if (_self1813.IsNullish) _self1813 = GlobalV;
if (!(Truthy(drag_635))) {
return default;
}
Set(st_632, "tgt", Call(cl_18, V.Undef, Add(GetC(drag_635, "l", ref _ic[725]), ((V)((((ToNum(GetC(p_1820, "x", ref _ic[726])) - ToNum(GetC(drag_635, "x", ref _ic[727]))) - (ToNum(GetC(p_1820, "y", ref _ic[728])) - ToNum(GetC(drag_635, "y", ref _ic[729])))) * 0.011)))), ((V)((-LMAX_42))), ((V)(LMAX_42))));
return default;
}, 1, "move", false)).Put("up", Fn((V _self1821, int _argc1822, V _a1824, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
if (_self1821.IsNullish) _self1821 = GlobalV;
drag_635 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self1828, int _argc1829, V k_1835, V dn_1836, V _a1833, V _a1834, V[] _rest1830) => {
double d_1837 = 0;
if (_self1828.IsNullish) _self1828 = GlobalV;
d_1837 = ((((SEqS(k_1835, "ArrowUp") || SEqS(k_1835, "ArrowRight")) || SEqS(k_1835, "w")) || SEqS(k_1835, "d")) ? 1D : ((((SEqS(k_1835, "ArrowDown") || SEqS(k_1835, "ArrowLeft")) || SEqS(k_1835, "s")) || SEqS(k_1835, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_1837))) {
return default;
}
Set(st_632, "key", (Truthy(dn_1836) ? ((V)(d_1837)) : (SEqN(GetC(st_632, "key", ref _ic[731]), d_1837) ? ((V)(0D)) : GetC(st_632, "key", ref _ic[730]))));
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis1844, int _argc1838, V _a1840, V _a1841, V _a1842, V _a1843, V[] _rest1839) => {
return NewObj(12).Put("phase", GetC(st_632, "phase", ref _ic[732])).Put("s", ((V)(Round(ToNum(GetC(st_632, "s", ref _ic[733])))))).Put("l", ((V)(ToNum(InvokeC(GetC(st_632, "l", ref _ic[734]), "toFixed", ref _ic[735], ((V)(2D))))))).Put("v", ((V)(ToNum(InvokeC(GetC(st_632, "v", ref _ic[736]), "toFixed", ref _ic[737], ((V)(1D))))))).Put("h", ((V)(Round(ToNum(GetC(st_632, "h", ref _ic[738])))))).Put("top", ((V)(Round(ToNum(GetC(st_632, "top", ref _ic[739])))))).Put("boosts", GetC(st_632, "boosts", ref _ic[740])).Put("bonks", GetC(st_632, "bonks", ref _ic[741])).Put("t", ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_629) - ToNum(GetC(st_632, "t0", ref _ic[742]))) / 1000D))), "toFixed", ref _ic[743], ((V)(1D))))))).Put("k", ((V)(ToNum(InvokeC(GetC(st_632, "k", ref _ic[744]), "toFixed", ref _ic[745], ((V)(2D))))))).Put("lip", ((V)(Round(ToNum(GetC(st_632, "lipV", ref _ic[746])))))).Put("z", ((V)(ToNum(InvokeC(GetC(st_632, "z", ref _ic[747]), "toFixed", ref _ic[748], ((V)(2D))))))).V;
}, 0, "_state", true)).Put("_bot", Fn((V _self1845, int _argc1846, V k_1852, V _a1849, V _a1850, V _a1851, V[] _rest1847) => {
if (_self1845.IsNullish) _self1845 = GlobalV;
Set(st_632, "bot", k_1852);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self1853, int _argc1854, V v_1860, V _a1857, V _a1858, V _a1859, V[] _rest1855) => {
if (_self1853.IsNullish) _self1853 = GlobalV;
Set(st_632, "v", v_1860);
Set(st_632, "top", ((V)(Max(ToNum(GetC(st_632, "top", ref _ic[749])), ToNum(v_1860)))));
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis1867, int _argc1861, V _a1863, V _a1864, V _a1865, V _a1866, V[] _rest1862) => {
return InvokeC(items_601, "map", ref _ic[754], FnTup((V _arrowThis1875, int _argc1868, V q_1874, V _a1871, V _a1872, V _a1873, V[] _rest1869) => {
return new Tup(GetC(q_1874, "t", ref _ic[750]), ((V)(Round(ToNum(GetC(q_1874, "s", ref _ic[751]))))), ((V)(ToNum(InvokeC(GetC(q_1874, "l", ref _ic[752]), "toFixed", ref _ic[753], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis1882, int _argc1876, V _a1878, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
return look_566;
}, 0, "_look", true)).Put("_ff", Fn((V _self1883, int _argc1884, V sec_1890, V _a1887, V _a1888, V _a1889, V[] _rest1885) => {
double n_1891 = 0;
double tr_1892 = 0;
if (_self1883.IsNullish) _self1883 = GlobalV;
n_1891 = Round((ToNum(sec_1890) * 60D));
tr_1892 = (ToNum(tNow_629) - ToNum(GetC(st_632, "off", ref _ic[755])));
{
double i_1893 = 0;
i_1893 = 0D;
while (true) {
if (!((i_1893 < n_1891))) break;
OpSet(st_632, "off", 0, ((V)((1000D / 60D))));
InvokeC(api_636, "update", ref _ic[756], ((V)((1D / 60D))), ((V)(tr_1892)));
i_1893++;
}
}
return InvokeC(api_636, "_state", ref _ic[757]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self1895, int _argc1896, V s_1902, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
if (_self1895.IsNullish) _self1895 = GlobalV;
InvokeC(me_625, "play", ref _ic[758], ((V)((GeN(s_1902, 2D) ? "happy" : "idle"))));
if (Truthy(friends_630)) {
InvokeC(friends_630, "forEach", ref _ic[761], Fn((V _arrowThis1910, int _argc1903, V f_1909, V _a1906, V _a1907, V _a1908, V[] _rest1904) => {
return InvokeC(GetC(f_1909, "c", ref _ic[759]), "play", ref _ic[760], ((V)((GeN(s_1902, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self1911, int _argc1912, V _a1914, V _a1915, V _a1916, V _a1917, V[] _rest1913) => {
if (_self1911.IsNullish) _self1911 = GlobalV;
Call(windOff_624, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self1918, int _argc1919, V dt_1925, V t_1926, V _a1923, V _a1924, V[] _rest1920) => {
V L_1927 = default;
V E_1928 = default;
V fast_1929 = default;
if (_self1918.IsNullish) _self1918 = GlobalV;
t_1926 = Add(t_1926, GetC(st_632, "off", ref _ic[762]));
tNow_629 = t_1926;
L_1927 = GetK(LOOK_62, look_566);
E_1928 = NewObj(5).Put("sit", ((V)(1D))).Put("armL", ((V)(64D))).Put("armR", ((V)(64D))).Put("lean", ((V)((-0.3)))).Put("smile", ((V)(0.7))).V;
if ((SEqS(GetC(st_632, "phase", ref _ic[763]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[764]), "ramp"))) {
double ls_1930 = 0;
V dl_1931 = default;
if (Truthy(GetC(st_632, "bot", ref _ic[765]))) {
Call(botSteer_637, V.Undef, t_1926);
}
if (Truthy(GetC(st_632, "key", ref _ic[766]))) {
Set(st_632, "tgt", Call(cl_18, V.Undef, Add(GetC(st_632, "tgt", ref _ic[767]), ((V)(((ToNum(GetC(st_632, "key", ref _ic[768])) * 2.4) * ToNum(dt_1925))))), ((V)((-LMAX_42))), ((V)(LMAX_42))));
}
ls_1930 = ((GtN(GetC(st_632, "stun", ref _ic[769]), 0D) ? 1.3 : 3.2) * ToNum(GetC(L_1927, "steer", ref _ic[770])));
dl_1931 = Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_632, "tgt", ref _ic[771])) - ToNum(GetC(st_632, "l", ref _ic[772]))))), ((V)(((-ls_1930) * ToNum(dt_1925)))), ((V)((ls_1930 * ToNum(dt_1925)))));
OpSet(st_632, "l", 0, dl_1931);
Set(st_632, "steer", Call(lerp_19, V.Undef, (GetC(st_632, "steer", ref _ic[773]) is var _t1932 && Truthy(_t1932) ? _t1932 : ((V)(0D))), ((V)(((ToNum(dl_1931) / Max(ToNum(dt_1925), 0.001)) / ls_1930))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1925)) * 8D)))))));
if (LtN(GetC(st_632, "s", ref _ic[774]), SD0_54)) {
Set(st_632, "v", ((V)(Min(14D, ToNum(Add(GetC(st_632, "v", ref _ic[775]), ((V)((30D * ToNum(dt_1925))))))))));
} else {
if ((LtN(GetC(st_632, "v", ref _ic[776]), (VB_39 + 8D)) && LtN(GetC(st_632, "s", ref _ic[777]), 700D))) {
Set(st_632, "v", ((V)(Min((VB_39 + 8D), ToNum(Add(GetC(st_632, "v", ref _ic[778]), ((V)((34D * ToNum(dt_1925))))))))));
} else {
if (LtN(GetC(st_632, "v", ref _ic[779]), VB_39)) {
Set(st_632, "v", ((V)(Min(VB_39, ToNum(Add(GetC(st_632, "v", ref _ic[780]), ((V)((14D * ToNum(dt_1925))))))))));
} else {
Set(st_632, "v", ((V)(Max(VB_39, (ToNum(GetC(st_632, "v", ref _ic[781])) - (DEC_41 * ToNum(dt_1925)))))));
}
}
}
if (GtN(GetC(st_632, "mud", ref _ic[782]), 0D)) {
Set(st_632, "v", ((V)(Max((VB_39 * 0.8), (ToNum(GetC(st_632, "v", ref _ic[783])) - (24D * ToNum(dt_1925)))))));
OpSet(st_632, "mud", 1, dt_1925);
}
Set(st_632, "v", ((V)(Min(VMAX_40, ToNum(GetC(st_632, "v", ref _ic[784]))))));
Set(st_632, "top", ((V)(Max(ToNum(GetC(st_632, "top", ref _ic[785])), ToNum(GetC(st_632, "v", ref _ic[786]))))));
OpSet(st_632, "s", 0, ((V)(((ToNum(GetC(st_632, "v", ref _ic[787])) * KV_38) * ToNum(dt_1925)))));
Set(st_632, "stun", ((V)(Max(0D, (ToNum(GetC(st_632, "stun", ref _ic[788])) - ToNum(dt_1925))))));
Set(st_632, "boostT", ((V)(Max(0D, (ToNum(GetC(st_632, "boostT", ref _ic[789])) - ToNum(dt_1925))))));
Set(st_632, "punch", ((V)(Max(0D, (ToNum(GetC(st_632, "punch", ref _ic[790])) - (ToNum(dt_1925) * 2.5))))));
if ((SEqS(GetC(st_632, "phase", ref _ic[791]), "ride") && (GtN(GetC(st_632, "ha", ref _ic[792]), 0D) || GtN(GetC(st_632, "vh", ref _ic[793]), 0D)))) {
OpSet(st_632, "vh", 1, ((V)((GA_50 * ToNum(dt_1925)))));
OpSet(st_632, "ha", 0, ((V)((ToNum(GetC(st_632, "vh", ref _ic[794])) * ToNum(dt_1925)))));
if (LeN(GetC(st_632, "ha", ref _ic[795]), 0D)) {
Set(st_632, "ha", ((V)(0D)));
Set(st_632, "vh", ((V)(0D)));
OpSet(st_632, "v", 0, ((V)(2D)));
InvokeSpread(ctx_561, "burst", new ArrBuilder().Spread(Call(scr_633, V.Undef, GetC(st_632, "s", ref _ic[796]), GetC(st_632, "l", ref _ic[797]), Call(HS_58, V.Undef, GetC(st_632, "s", ref _ic[798])))).Add(((V)("drop"))).Add(((V)(6D))).Add(NewObj(2).Put("col", ((V)("#ffffff"))).Put("v", ((V)(70D))).V).V);
InvokeC(SFX_21, "tap", ref _ic[799]);
}
}
if ((GeN(GetC(st_632, "s", ref _ic[800]), RS_46) && SEqS(GetC(st_632, "phase", ref _ic[801]), "ride"))) {
Set(st_632, "phase", ((V)("ramp")));
Set(st_632, "ha", ((V)(0D)));
Set(st_632, "vh", ((V)(0D)));
}
Set(st_632, "h", Add(Call(HS_58, V.Undef, GetC(st_632, "s", ref _ic[802])), GetC(st_632, "ha", ref _ic[803])));
if ((!(Truthy(GetC(st_632, "toldPool", ref _ic[804]))) && GtN(GetC(st_632, "s", ref _ic[805]), (RS_46 - 1500D)))) {
Set(st_632, "toldPool", ((V)(1D)));
InvokeC(ctx_561, "toast", ref _ic[806], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_564) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_638, V.Undef);
if (GeN(GetC(st_632, "s", ref _ic[807]), LEN_45)) {
Call(launch_639, V.Undef);
}
}
if (SEqS(GetC(st_632, "phase", ref _ic[808]), "fly")) {
Tup p_1933 = default;
OpSet(st_632, "s", 0, ((V)((ToNum(GetC(st_632, "vs", ref _ic[809])) * ToNum(dt_1925)))));
OpSet(st_632, "vh", 1, ((V)((GF_51 * ToNum(dt_1925)))));
OpSet(st_632, "h", 0, ((V)((ToNum(GetC(st_632, "vh", ref _ic[810])) * ToNum(dt_1925)))));
p_1933 = CallT(scr_633, V.Undef, GetC(st_632, "s", ref _ic[811]), GetC(st_632, "l", ref _ic[812]), GetC(st_632, "h", ref _ic[813]));
if (((LtN(p_1933.Get(1), (-90D)) || ((ToNum(t_1926) - ToNum(GetC(st_632, "tf", ref _ic[814]))) > 1300D)) && !(Truthy(GetC(st_632, "tr", ref _ic[815]))))) {
Call(transition_640, V.Undef);
}
}
fast_1929 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_632, "v", ref _ic[816])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_632, "phase", ref _ic[817]), "ready")) {
E_1928 = NewObj(6).Put("sit", ((V)(1D))).Put("armL", ((V)((50D + (20D * FdLibm.Sin((ToNum(t_1926) / 260D))))))).Put("armR", ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_1926) / 260D) + 1.4))))))).Put("lean", ((V)((-0.2)))).Put("smile", ((V)(0.8))).Put("sq", ((V)((0.03 * FdLibm.Sin((ToNum(t_1926) / 180D)))))).V;
} else {
if ((SEqS(GetC(st_632, "phase", ref _ic[818]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[819]), "ramp"))) {
V sw_1934 = default;
sw_1934 = (GetC(st_632, "steer", ref _ic[820]) is var _t1935 && Truthy(_t1935) ? _t1935 : ((V)(0D)));
E_1928 = NewObj(10).Put("sit", ((V)(1D))).Put("armL", ((V)(((60D + (ToNum(sw_1934) * 25D)) + (ToNum(fast_1929) * 70D))))).Put("armR", ((V)(((60D - (ToNum(sw_1934) * 25D)) + (ToNum(fast_1929) * 70D))))).Put("lean", ((V)(((-0.35) - ((ToNum(GetC(st_632, "v", ref _ic[821])) - VB_39) / 120D))))).Put("smile", ((V)(0.7))).Put("open", ((V)((0.25 + (ToNum(fast_1929) * 0.5))))).Put("close", ((V)((ToNum(fast_1929) * 0.35)))).Put("tilt", ((V)((((-ToNum(sw_1934)) * 9D) + ((FdLibm.Sin((ToNum(t_1926) / 37D)) * ToNum(fast_1929)) * 2.5))))).Put("ly", ((V)((-0.3)))).Put("lx", ((V)(0.6))).V;
if (LtN(GetC(st_632, "s", ref _ic[822]), SD0_54)) {
Object_assign(E_1928, NewObj(5).Put("armL", ((V)((20D + (22D * FdLibm.Sin((ToNum(t_1926) / 90D))))))).Put("armR", ((V)((20D - (22D * FdLibm.Sin((ToNum(t_1926) / 90D))))))).Put("lean", ((V)(0.3))).Put("smile", ((V)(0.9))).Put("sq", ((V)((0.04 * FdLibm.Sin((ToNum(t_1926) / 90D)))))).V);
}
if ((GtN(GetC(st_632, "boostT", ref _ic[823]), 0D) || GtN(GetC(st_632, "ha", ref _ic[824]), 4D))) {
Object_assign(E_1928, NewObj(6).Put("armL", ((V)(158D))).Put("armR", ((V)(152D))).Put("hap", ((V)(1D))).Put("open", ((V)(0.85))).Put("smile", ((V)(1D))).Put("close", ((V)(0D))).V);
}
if (GtN(GetC(st_632, "stun", ref _ic[825]), 0D)) {
double u_1936 = 0;
u_1936 = (ToNum(GetC(st_632, "stun", ref _ic[826])) / 0.6);
Object_assign(E_1928, NewObj(8).Put("tilt", ((V)(((FdLibm.Sin((ToNum(t_1926) / 40D)) * 12D) * u_1936)))).Put("sq", ((V)((0.1 * u_1936)))).Put("armL", ((V)(110D))).Put("armR", ((V)(40D))).Put("open", ((V)(0.5))).Put("hap", ((V)(0D))).Put("smile", ((V)(0D))).Put("close", ((V)(0D))).V);
}
if (GtN(GetC(st_632, "mud", ref _ic[827]), 0D)) {
Object_assign(E_1928, NewObj(4).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("smile", ((V)(0D))).Put("open", ((V)(0.2))).V);
}
} else {
if (SEqS(GetC(st_632, "phase", ref _ic[828]), "fly")) {
E_1928 = (GeN(GetC(st_632, "lipV", ref _ic[829]), 75D) ? NewObj(8).Put("sit", ((V)(1D))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("open", ((V)(0.6))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("sq", ((V)(0.08))).Put("close", ((V)(0.4))).V : NewObj(9).Put("sit", ((V)(0.6))).Put("armL", ((V)(165D))).Put("armR", ((V)(165D))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V);
}
}
}
if (SEqS(GetC(st_632, "phase", ref _ic[830]), "pool")) {
InvokeC(pool_631, "update", ref _ic[831], dt_1925, t_1926);
return default;
}
InvokeC(me_625, "pose", ref _ic[832], E_1928);
Set(st_632, "yaw", Call(lerp_19, V.Undef, GetC(st_632, "yaw", ref _ic[833]), ((V)((58D + (SEqS(GetC(st_632, "phase", ref _ic[835]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_632, "steer", ref _ic[834]) is var _t1937 && Truthy(_t1937) ? _t1937 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 16D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1925)) * 6D)))))));
InvokeC(me_625, "yaw", ref _ic[837], GetC(st_632, "yaw", ref _ic[836]));
Call(camera_642, V.Undef, dt_1925, t_1926);
Call(place_643, V.Undef, t_1926, dt_1925);
Call(hud__644, V.Undef, dt_1925, t_1926);
Call(windSet_623, V.Undef, GetC(st_632, "v", ref _ic[838]), ((SEqS(GetC(st_632, "phase", ref _ic[839]), "ride") || SEqS(GetC(st_632, "phase", ref _ic[840]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
Call(reset_634, V.Undef);
Call(camera_642, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_643, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__644, V.Undef, ((V)(0D)), ((V)(0D)));
return api_636;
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
