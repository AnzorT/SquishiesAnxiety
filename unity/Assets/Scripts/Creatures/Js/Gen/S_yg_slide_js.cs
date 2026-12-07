// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H107(double d_105) { return ((d_105 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:144), called directly
        static double H802(double px_803) { return (px_803 / 52D); }
        // eo (yg-slide.js:663), called directly
        static double H2078(double x_2016) { return (1D - ((1D - x_2016) * (1D - x_2016))); }
        // SMf (yg-slide.js:117), called directly
        static double H3022(double x_2967) { x_2967 = Max(0D, Min(1D, x_2967)); return ((x_2967 * x_2967) * (3D - (2D * x_2967))); }
        static readonly IC[] _ic = new IC[1489];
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
double VB_38 = 0;
V LANES_39 = default;
double KV_40 = 0;
double VMAX_41 = 0;
double DEC_42 = 0;
double LMAX_43 = 0;
double RW_44 = 0;
double CS_45 = 0;
double LEN_46 = 0;
double RS_47 = 0;
double RH_48 = 0;
double SH_49 = 0;
double WH_50 = 0;
double GA_51 = 0;
double GF_52 = 0;
double K_53 = 0;
double T0_54 = 0;
double SD0_55 = 0;
double ST0_56 = 0;
V SECT_57 = default;
V secAt_58 = default;
double HT_59 = 0;
double DS1_60 = 0;
V HS_61 = default;
V TIERS_62 = default;
V tierOf_63 = default;
V DEF_64 = default;
V LOOK_65 = default;
V ICON_66 = default;
V ART_67 = default;
V tree_68 = default;
V bush_69 = default;
V flowers_70 = default;
V pinwheel_71 = default;
V sprinkler_72 = default;
V birdhouse_73 = default;
V shed_74 = default;
V haystack_75 = default;
V sunflower_76 = default;
V lounger_77 = default;
V umbrella_78 = default;
V ball_79 = default;
V donut_80 = default;
V fence_81 = default;
V bed_82 = default;
V css_83 = default;
css_83 = Fn((V _self84, int _argc85, V _a87, V _a88, V _a89, V _a90, V[] _rest86) => {
V st_91 = default;
if (_self84.IsNullish) _self84 = GlobalV;
if (Truthy(InvokeC(G("document"), "getElementById", ref _ic[0], ((V)("ygs-css"))))) {
return default;
}
st_91 = InvokeC(G("document"), "createElement", ref _ic[1], ((V)("style")));
Set(st_91, "id", ((V)("ygs-css")));
Set(st_91, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())));
InvokeC(GetC(G("document"), "head", ref _ic[2]), "appendChild", ref _ic[3], st_91);
return default;
}, 0, "css", false);
YG_16 = GetC(G("window"), "YardGames", ref _ic[4]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic[5]))))) {
return Call(G("setTimeout"), V.Undef, go_8, ((V)(30D)));
}
{ V _t92 = YG_16;
if (_t92.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t92));
{ V _t93 = Get(_t92, "S");
S_17 = _t93; }
{ V _t94 = Get(_t92, "cl");
cl_18 = _t94; }
{ V _t95 = Get(_t92, "lerp");
lerp_19 = _t95; }
{ V _t96 = Get(_t92, "r2");
r2_20 = _t96; }
{ V _t97 = Get(_t92, "SFX");
SFX_21 = _t97; }
{ V _t98 = Get(_t92, "TAU");
TAU_22 = _t98; } }
rad_23 = Fn((V _arrowThis106, int _argc99, V d_105, V _a102, V _a103, V _a104, V[] _rest100) => {
return ((V)(((ToNum(d_105) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H107(17D);
LA_25 = H107((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 108D;
Wp_29 = FnTup((V _arrowThis117, int _argc108, V s_114, V l_115, V h_116, V _a113, V[] _rest109) => {
return new Tup(((V)(((ToNum(s_114) * ToNum(F_26.Get(0))) + ((ToNum(l_115) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_114) * ToNum(F_26.Get(1))) + ((ToNum(l_115) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_116 is var _t118 && Truthy(_t118) ? _t118 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis126, int _argc119, V p_125, V _a122, V _a123, V _a124, V[] _rest120) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetIdx(p_125, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_125, 1D))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis136, int _argc127, V ds_133, V lp_134, V h_135, V _a132, V[] _rest128) => {
return new Tup(((V)(((ToNum(ds_133) * ToNum(F_26.Get(0))) + (ToNum(lp_134) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_133) * ToNum(F_26.Get(1))) + (ToNum(lp_134) * ToNum(LV_27.Get(1)))) - ToNum((h_135 is var _t137 && Truthy(_t137) ? _t137 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis145, int _argc138, V pts_144, V _a141, V _a142, V _a143, V[] _rest139) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_144, "map", ref _ic[6], P2_30), "join", ref _ic[7], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis158, int _argc146, V s0_152, V s1_153, V l0_154, V l1_155, V[] _rest147) => {
V h0_156 = default;
V h1_157 = default;
h0_156 = (_argc146 > 4 ? _rest147[0] : V.Undef);
h1_157 = (_argc146 > 5 ? _rest147[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_152, l0_154, h0_156), Call(Wp_29, V.Undef, s1_153, l0_154, (h1_157.IsNullish ? h0_156 : h1_157)), Call(Wp_29, V.Undef, s1_153, l1_155, (h1_157.IsNullish ? h0_156 : h1_157)), Call(Wp_29, V.Undef, s0_152, l1_155, h0_156)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis165, int _argc159, V _a161, V _a162, V _a163, V _a164, V[] _rest160) => {
double a_166 = 0;
double b_167 = 0;
double c_168 = 0;
double m_169 = 0;
double d_170 = 0;
a_166 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_167 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_168 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_169 = ((a_166 + c_168) / 2D);
d_170 = System.Math.Sqrt(((((a_166 - c_168) * (a_166 - c_168)) / 4D) + (b_167 * b_167)));
return NewObj(3).Put("kx", ((V)(System.Math.Sqrt((m_169 + d_170))))).Put("ky", ((V)(System.Math.Sqrt((m_169 - d_170))))).Put("rot", Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_167), (a_166 - c_168)) / 2D) * 180D) / System.Math.PI))))).V;
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis181, int _argc171, V x_177, V y_178, V r_179, V a_180, V[] _rest172) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_177)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_178)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_179) * ToNum(GetC(EL_34, "kx", ref _ic[8]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_179) * ToNum(GetC(EL_34, "ky", ref _ic[9]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic[10])).S(" ").V(Call(r2_20, V.Undef, x_177)).S(" ").V(Call(r2_20, V.Undef, y_178)).S(")\" ").V((a_180 is var _t182 && Truthy(_t182) ? _t182 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis193, int _argc183, V hs_189, V wp_190, V wob_191, V sd_192, V[] _rest184) => {
V pts_194 = default;
JsStrBuf d_195 = null;
pts_194 = Arr();
{
double i_196 = 0;
i_196 = 0D;
while (true) {
if (!((i_196 < 18D))) break;
double t_198 = 0;
double k_199 = 0;
t_198 = ((i_196 / 18D) * ToNum(TAU_22));
k_199 = ((1D + ((ToNum(wob_191) * FdLibm.Sin(ToNum(Add(((V)((t_198 * 3D))), sd_192)))) * 0.6)) + ((ToNum(wob_191) * FdLibm.Sin(((t_198 * 5D) + (ToNum(sd_192) * 2D)))) * 0.4));
InvokeC(pts_194, "push", ref _ic[11], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_198) * ToNum(hs_189)) * k_199))), ((V)(((FdLibm.Sin(t_198) * ToNum(wp_190)) * k_199))), ((V)(0D))));
i_196++;
}
}
d_195 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetIdx(pts_194, 0D))).End());
{
double i_200 = 0;
i_200 = 0D;
while (true) {
if (!(Lt(((V)(i_200)), GetC(pts_194, "length", ref _ic[12])))) break;
V a_202 = default;
V b_203 = default;
V m_204 = default;
a_202 = GetIdx(pts_194, i_200);
b_203 = GetIdx(pts_194, ((i_200 + 1D) % ToNum(GetC(pts_194, "length", ref _ic[13]))));
m_204 = Arr(((V)((ToNum(Add(GetIdx(a_202, 0D), GetIdx(b_203, 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(a_202, 1D), GetIdx(b_203, 1D))) / 2D))));
d_195.S("Q").V(Call(P2_30, V.Undef, a_202)).S(" ").V(Call(P2_30, V.Undef, m_204));
i_200++;
}
}
return ((V)(string.Concat(d_195.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis212, int _argc205, V sd_211, V _a208, V _a209, V _a210, V[] _rest206) => {
return Fn((V _arrowThis219, int _argc213, V _a215, V _a216, V _a217, V _a218, V[] _rest214) => {
return ((V)((ToNum((sd_211 = ((V)((((ToNum(sd_211) * 9301D) + 49297D) % 233280D))))) / 233280D)));
}, 0, "", true);
}, 1, "", true);
VB_38 = 40D;
LANES_39 = Arr(((V)((-0.667))), ((V)(0D)), ((V)(0.667)));
KV_40 = 10D;
VMAX_41 = 135D;
DEC_42 = 5D;
LMAX_43 = 0.667;
RW_44 = ((0.2 * 80D) / HW_28);
CS_45 = 480D;
LEN_46 = 22800D;
RS_47 = (LEN_46 - 370D);
RH_48 = 40D;
SH_49 = 56D;
WH_50 = 30D;
GA_51 = 900D;
GF_52 = 560D;
K_53 = 80D;
T0_54 = (-150D);
SD0_55 = (-40D);
ST0_56 = (-96D);
SECT_57 = Arr(Arr(((V)(0D)), ((V)("meadow"))), Arr(((V)(4560D)), ((V)("garden"))), Arr(((V)(9690D)), ((V)("farm"))), Arr(((V)(14820D)), ((V)("sprinkle"))), Arr(((V)(19660D)), ((V)("final"))));
secAt_58 = Fn((V _arrowThis227, int _argc220, V s_226, V _a223, V _a224, V _a225, V[] _rest221) => {
V n_228 = default;
n_228 = ((V)("meadow"));
{
foreach (V _k229 in new JsIter(SECT_57)) {
V a_230 = default;
V b_231 = default;
{ V _t232 = ListOf(_k229);
{ V _t233 = GetIdx(_t232, 0D);
a_230 = _t233; }
{ V _t234 = GetIdx(_t232, 1D);
b_231 = _t234; }
}
if (Ge(s_226, a_230)) {
n_228 = b_231;
}
}
}
return n_228;
return default;
}, 1, "", true);
HT_59 = 700D;
DS1_60 = 8840D;
HS_61 = Fn((V _arrowThis242, int _argc235, V s_241, V _a238, V _a239, V _a240, V[] _rest236) => {
return ((V)((GtN(s_241, RS_47) ? (SH_49 + (RH_48 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_241) - RS_47) / (LEN_46 - RS_47)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_241, SD0_55) ? HT_59 : (GeN(s_241, DS1_60) ? SH_49 : (SH_49 + ((HT_59 - SH_49) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_241) - SD0_55)) / (DS1_60 - SD0_55))))))))))));
}, 1, "", true);
TIERS_62 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_63 = Fn((V _arrowThis250, int _argc243, V v_249, V _a246, V _a247, V _a248, V[] _rest244) => {
V t_251 = default;
v_249 = ((V)(Round(ToNum(v_249))));
t_251 = GetIdx(TIERS_62, 0D);
{
foreach (V _k252 in new JsIter(TIERS_62)) {
V q_253 = default;
q_253 = _k252;
if (Ge(v_249, GetIdx(q_253, 0D))) {
t_251 = q_253;
}
}
}
return t_251;
return default;
}, 1, "", true);
DEF_64 = NewObj(11).Put("rock", NewObj(4).Put("hs", ((V)(18D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(26D))).Put("k", ((V)("hard"))).V).Put("gnome", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.24))).Put("hh", ((V)(46D))).Put("k", ((V)("hard"))).V).Put("hay", NewObj(4).Put("hs", ((V)(20D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(30D))).Put("k", ((V)("hard"))).V).Put("log", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.95))).Put("hh", ((V)(18D))).Put("k", ((V)("hard"))).V).Put("bucket", NewObj(4).Put("hs", ((V)(12D))).Put("hw", ((V)(0.2))).Put("hh", ((V)(22D))).Put("k", ((V)("soft"))).V).Put("sand", NewObj(4).Put("hs", ((V)(18D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(12D))).Put("k", ((V)("soft"))).V).Put("leaves", NewObj(4).Put("hs", ((V)(20D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(10D))).Put("k", ((V)("soft"))).V).Put("mud", NewObj(5).Put("hs", ((V)(50D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(3D))).Put("k", ((V)("mud"))).Put("flat", ((V)(1D))).V).Put("slick", NewObj(5).Put("hs", ((V)(50D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(3D))).Put("k", ((V)("boost"))).Put("flat", ((V)(1D))).V).Put("gold", NewObj(5).Put("hs", ((V)(30D))).Put("hw", ((V)(0.3))).Put("hh", ((V)(3D))).Put("k", ((V)("gold"))).Put("flat", ((V)(1D))).V).Put("ramp", NewObj(5).Put("hs", ((V)(26D))).Put("hw", ((V)(0.95))).Put("hh", ((V)(18D))).Put("k", ((V)("ramp"))).Put("flat", ((V)(1D))).V).V;
{
foreach (V _k254 in ForInKeys(DEF_64)) {
V k_255 = default;
k_255 = _k254;
if (LtN(GetC(GetK(DEF_64, k_255), "hw", ref _ic[14]), 0.9)) {
OpSet(GetK(DEF_64, k_255), "hw", 2, ((V)((80D / HW_28))));
}
}
}
LOOK_65 = NewObj(4).Put("orange", NewObj(17).Put("bands", Arr(((V)("#f2783f")), ((V)("#fb8650")), ((V)("#ff935f")), ((V)("#ff9a68")), ((V)("#ff935f")), ((V)("#f9844d")))).Put("top", ((V)("#ffcf55"))).Put("face", ((V)("#e0612f"))).Put("side", ((V)("#df6232"))).Put("under", ((V)("#b04e27"))).Put("ol", ((V)("#8a4424"))).Put("rim", ((V)("#fff2c4"))).Put("seam", ((V)("#e66a35"))).Put("shine", ((V)("#fff1e6"))).Put("deck", ((V)("#ffc94a"))).Put("post", ((V)("#d5dade"))).Put("postD", ((V)("#7d8690"))).Put("lane", ((V)(0.8))).Put("arrow", ((V)(0.45))).Put("boost", ((V)(1D))).Put("hit", ((V)(1D))).Put("steer", ((V)(1.05))).V).Put("rainbow", NewObj(15).Put("bands", Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6")))).Put("top", ((V)("#fffaf1"))).Put("face", ((V)("#ece6f4"))).Put("side", ((V)("#dad2ea"))).Put("under", ((V)("#b8afd2"))).Put("ol", ((V)("#7a6a9a"))).Put("rim", ((V)("#ffffff"))).Put("seam", ((V)("#ffffff"))).Put("shine", ((V)("#ffffff"))).Put("deck", ((V)("#ffc94a"))).Put("post", ((V)("#f4efe6"))).Put("postD", ((V)("#9a92b0"))).Put("boost", ((V)(1D))).Put("hit", ((V)(1D))).Put("steer", ((V)(1.1))).V).Put("gold", NewObj(12).Put("bands", Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e")))).Put("top", ((V)("#fff2c0"))).Put("face", ((V)("#e8b43a"))).Put("side", ((V)("#cf9a24"))).Put("seam", ((V)("#fff6d0"))).Put("shine", ((V)("#ffffff"))).Put("deck", ((V)("#f3d27a"))).Put("post", ((V)("#f4f6fb"))).Put("postD", ((V)("#b9a060"))).Put("boost", ((V)(1.12))).Put("hit", ((V)(1D))).Put("steer", ((V)(1D))).V).Put("wood", NewObj(12).Put("planks", Arr(((V)("#d9a066")), ((V)("#cd9358")))).Put("top", ((V)("#e8b67c"))).Put("face", ((V)("#b47740"))).Put("side", ((V)("#9a6232"))).Put("seam", ((V)("#9a6232"))).Put("shine", ((V)("#fff2dc"))).Put("deck", ((V)("#e2ad74"))).Put("post", ((V)("#a46c3a"))).Put("postD", ((V)("#6b4426"))).Put("boost", ((V)(1D))).Put("hit", ((V)(0.85))).Put("steer", ((V)(1D))).V).V;
ICON_66 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
ART_67 = NewObj(11).Put("rock", Fn((V _arrowThis262, int _argc256, V _a258, V _a259, V _a260, V _a261, V[] _rest257) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true)).Put("gnome", Fn((V _arrowThis269, int _argc263, V _a265, V _a266, V _a267, V _a268, V[] _rest264) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true)).Put("hay", Fn((V _arrowThis276, int _argc270, V _a272, V _a273, V _a274, V _a275, V[] _rest271) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true)).Put("log", Fn((V _arrowThis283, int _argc277, V _a279, V _a280, V _a281, V _a282, V[] _rest278) => {
V a_284 = default;
V b_285 = default;
a_284 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(((-HW_28) * 0.95))), ((V)(9D)));
b_285 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((HW_28 * 0.95))), ((V)(9D)));
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(30D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M").V(Call(P2_30, V.Undef, a_284)).S("L").V(Call(P2_30, V.Undef, b_285)).S("\" stroke=\"#7a4a26\" stroke-width=\"20\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, a_284)).S("L").V(Call(P2_30, V.Undef, b_285)).S("\" stroke=\"#a46c3a\" stroke-width=\"15\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetIdx(a_284, 0D), ((V)(8D))), ((V)((ToNum(GetIdx(a_284, 1D)) - 7D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_285, 0D)) - 4D))), ((V)((ToNum(GetIdx(b_285, 1D)) - 6D)))))).S("\" stroke=\"#c48a52\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetIdx(a_284, 0D), ((V)(12D))), Add(GetIdx(a_284, 1D), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_285, 0D)) - 10D))), Add(GetIdx(b_285, 1D), ((V)(3D)))))).S("\" stroke=\"#7a4a26\" stroke-width=\"1.8\" stroke-linecap=\"round\" opacity=\"0.7\"/>").S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetIdx(a_284, 0D))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetIdx(a_284, 1D))).S("\" rx=\"7\" ry=\"9.5\" transform=\"rotate(-24 ").V(InvokeC(Call(P2_30, V.Undef, a_284), "replace", ref _ic[15], ((V)(" ")), ((V)(" ")))).S(")\" fill=\"#f0c98e\" stroke=\"#7a4a26\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetIdx(a_284, 0D))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetIdx(a_284, 1D))).S("\" rx=\"3.4\" ry=\"5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_284)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.4\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetIdx(b_285, 0D)) - 14D))), ((V)((ToNum(GetIdx(b_285, 1D)) - 9D)))))).S("q3 -9 9 -8\" stroke=\"#6fbf55\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(b_285, 0D)) - 5D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(b_285, 1D)) - 17D))))).S("\" rx=\"4\" ry=\"2.4\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true)).Put("bucket", Fn((V _arrowThis292, int _argc286, V _a288, V _a289, V _a290, V _a291, V[] _rest287) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(13D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<g class=\"ygs-tip\">").V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(9D)), ((V)("fill=\"#f1d48a\"")))).S("<path d=\"M-10 -20L10 -20L8 0L-8 0Z\" fill=\"#4fc6c0\" stroke=\"#24877f\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><ellipse cy=\"-20\" rx=\"10\" ry=\"3.4\" fill=\"#2e9e96\" stroke=\"#24877f\" stroke-width=\"1.6\"/><path d=\"M-10 -20Q0 -34 10 -20\" stroke=\"#ff7a8a\" stroke-width=\"2.2\" fill=\"none\"/><path d=\"M-9 -12H9\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.7\"/></g>").End()));
}, 0, "bucket", true)).Put("sand", Fn((V _arrowThis299, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 2C-20 -8 -8 -13 0 -13C10 -13 20 -8 24 2Z\" fill=\"#f1d48a\" stroke=\"#c9a456\" stroke-width=\"1.8\"/><path d=\"M-10 -6h3M2 -9h3M10 -3h3M-3 -2h3\" stroke=\"#c9a456\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M6 -10L14 -26\" stroke=\"#ff7a8a\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M12 -30L18 -26L14 -20L9 -24Z\" fill=\"#ffb84a\" stroke=\"#d07a20\" stroke-width=\"1.2\"/></g>").End()));
}, 0, "sand", true)).Put("leaves", Fn((V _arrowThis306, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
JsStrBuf s_307 = null;
s_307 = new JsStrBuf(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.15\"")))).S("<g class=\"ygs-pop\">").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-2D))), ((V)("#ff9a3a")), ((V)(20D))), Arr(((V)((-2D))), ((V)((-6D))), ((V)("#ffcf3a")), ((V)((-30D)))), Arr(((V)(10D)), ((V)((-1D))), ((V)("#e8623a")), ((V)(60D))), Arr(((V)((-6D))), ((V)(2D)), ((V)("#ffb84a")), ((V)(100D))), Arr(((V)(4D)), ((V)((-10D))), ((V)("#d9482a")), ((V)((-70D)))), Arr(((V)(16D)), ((V)((-6D))), ((V)("#ffd84a")), ((V)(10D))), Arr(((V)((-18D))), ((V)((-8D))), ((V)("#e8623a")), ((V)(140D)))), "forEach", ref _ic[16], Fn((V _arrowThis323, int _argc308, V _a310, V _a311, V _a312, V _a313, V[] _rest309) => {
V x_316 = default;
V y_318 = default;
V c_320 = default;
V r_322 = default;
{ V _t314 = ListOf(_a310);
{ V _t315 = GetIdx(_t314, 0D);
x_316 = _t315; }
{ V _t317 = GetIdx(_t314, 1D);
y_318 = _t317; }
{ V _t319 = GetIdx(_t314, 2D);
c_320 = _t319; }
{ V _t321 = GetIdx(_t314, 3D);
r_322 = _t321; }
}
s_307.S("<path transform=\"translate(").V(x_316).S(" ").V(y_318).S(") rotate(").V(r_322).S(")\" d=\"M-8 0Q-3 -6 4 -5Q9 -2 8 0Q4 5 -3 4Q-7 3 -8 0Z\" fill=\"").V(c_320).S("\" stroke=\"#9a3a1a\" stroke-width=\"1\"/>");
return default;
}, 1, "", true));
return ((V)(string.Concat(s_307.Str, "</g>")));
return default;
}, 0, "leaves", true)).Put("mud", Fn((V _arrowThis331, int _argc324, V it_330, V _a327, V _a328, V _a329, V[] _rest325) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "mud", ref _ic[17]), "hs", ref _ic[18]), ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic[19]), "hw", ref _ic[20])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_330, "s", ref _ic[21])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic[22]), "hs", ref _ic[23])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_64, "mud", ref _ic[24]), "hw", ref _ic[25])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_330, "s", ref _ic[26])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true)).Put("slick", Fn((V _arrowThis339, int _argc332, V it_338, V _a335, V _a336, V _a337, V[] _rest333) => {
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "slick", ref _ic[27]), "hs", ref _ic[28]), ((V)((ToNum(GetC(GetC(DEF_64, "slick", ref _ic[29]), "hw", ref _ic[30])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_338, "s", ref _ic[31])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true)).Put("gold", Fn((V _arrowThis346, int _argc340, V _a342, V _a343, V _a344, V _a345, V[] _rest341) => {
JsStrBuf s_347 = null;
s_347 = new JsStrBuf(JsStrBuf.Begin().S("<path class=\"ygs-glow\" d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-34D))), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)(24D))), Call(G3_31, V.Undef, ((V)((-34D))), ((V)(24D)))))).S("\" fill=\"#ffe36e\" stroke=\"#d79a22\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>").End());
InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "forEach", ref _ic[32], Fn((V _arrowThis355, int _argc348, V d_354, V _a351, V _a352, V _a353, V[] _rest349) => {
s_347.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_354) - 9D))), ((V)((-14D)))), Call(G3_31, V.Undef, Add(d_354, ((V)(5D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_354) - 9D))), ((V)(14D))), Call(G3_31, V.Undef, ((V)((ToNum(d_354) - 3D))), ((V)(14D))), Call(G3_31, V.Undef, Add(d_354, ((V)(11D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_354) - 3D))), ((V)((-14D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
return ((V)(s_347.Str));
return default;
}, 0, "gold", true)).Put("ramp", Fn((V _arrowThis362, int _argc356, V _a358, V _a359, V _a360, V _a361, V[] _rest357) => {
double w_363 = 0;
V top_364 = default;
JsStrBuf s_365 = null;
w_363 = (0.95 * HW_28);
top_364 = Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_363))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_363))), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_363)), ((V)(18D))), Call(G3_31, V.Undef, ((V)((-30D))), ((V)(w_363)), ((V)(0D))));
s_365 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_363))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_363))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_363))), ((V)(18D)))))).S("\" fill=\"#9a6232\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>").S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_363))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_363)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_363)), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_363))), ((V)(18D)))))).S("\" fill=\"#b47740\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"").V(Call(poly_32, V.Undef, top_364)).S("\" fill=\"#e2ad74\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>").End());
{
double i_366 = 0;
i_366 = 1D;
while (true) {
if (!((i_366 < 4D))) break;
double ds_368 = 0;
ds_368 = ((-30D) + (i_366 * 15D));
s_365.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_368)), ((V)((-w_363))), ((V)(((ds_368 + 30D) * 0.3)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_368)), ((V)(w_363)), ((V)(((ds_368 + 30D) * 0.3)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>");
i_366++;
}
}
return ((V)(JsStrBuf.Begin().S(s_365.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-8D))), ((V)((-10D))), ((V)(6.6))), Call(G3_31, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(11.4))), Call(G3_31, V.Undef, ((V)((-8D))), ((V)(10D)), ((V)(6.6)))))).S("\" fill=\"#ffd84a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>").End()));
return default;
}, 0, "ramp", true)).V;
tree_68 = Fn((V _arrowThis378, int _argc369, V k_375, V c1_376, V c2_377, V _a374, V[] _rest370) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_375)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_375)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_375)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_375)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_375)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _ic[33], Fn((V _arrowThis392, int _argc379, V _a381, V _a382, V _a383, V _a384, V[] _rest380) => {
V x_387 = default;
V y_389 = default;
V r_391 = default;
{ V _t385 = ListOf(_a381);
{ V _t386 = GetIdx(_t385, 0D);
x_387 = _t386; }
{ V _t388 = GetIdx(_t385, 1D);
y_389 = _t388; }
{ V _t390 = GetIdx(_t385, 2D);
r_391 = _t390; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_387) * ToNum(k_375)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_389) * ToNum(k_375)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_391) * ToNum(k_375)))))).S("\" fill=\"").V(c1_376).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[34], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_375)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_375)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_375)))))).S("\" fill=\"").V(c2_377).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_375)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_375)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_375)))))).S("\" fill=\"").V(c2_377).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_69 = Fn((V _arrowThis401, int _argc393, V k_399, V c_400, V _a397, V _a398, V[] _rest394) => {
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_399)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _ic[35], Fn((V _arrowThis415, int _argc402, V _a404, V _a405, V _a406, V _a407, V[] _rest403) => {
V x_410 = default;
V y_412 = default;
V r_414 = default;
{ V _t408 = ListOf(_a404);
{ V _t409 = GetIdx(_t408, 0D);
x_410 = _t409; }
{ V _t411 = GetIdx(_t408, 1D);
y_412 = _t411; }
{ V _t413 = GetIdx(_t408, 2D);
r_414 = _t413; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_410) * ToNum(k_399)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_412) * ToNum(k_399)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_414) * ToNum(k_399)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _ic[36], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_399)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_399)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_399)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_400) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _ic[37], Fn((V _arrowThis427, int _argc416, V _a418, V _a419, V _a420, V _a421, V[] _rest417) => {
V x_424 = default;
V y_426 = default;
{ V _t422 = ListOf(_a418);
{ V _t423 = GetIdx(_t422, 0D);
x_424 = _t423; }
{ V _t425 = GetIdx(_t422, 1D);
y_426 = _t425; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_424) * ToNum(k_399)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_426) * ToNum(k_399)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_399)))))).S("\" fill=\"").V(c_400).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[38], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_70 = Fn((V _arrowThis435, int _argc428, V sd_434, V _a431, V _a432, V _a433, V[] _rest429) => {
V R_436 = default;
JsStrBuf s_437 = null;
R_436 = Call(rnd_37, V.Undef, sd_434);
s_437 = JsStrBuf.Local("");
{
double i_438 = 0;
i_438 = 0D;
while (true) {
if (!((i_438 < 5D))) break;
double x_440 = 0;
double y_441 = 0;
double h_442 = 0;
V c_443 = default;
x_440 = ((ToNum(Call(R_436, V.Undef)) - 0.5) * 30D);
y_441 = ((ToNum(Call(R_436, V.Undef)) - 0.5) * 10D);
h_442 = (8D + (ToNum(Call(R_436, V.Undef)) * 8D));
c_443 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_438 % 5D));
s_437.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_440)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_441)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_441 - h_442))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_444 = 0;
j_444 = 0D;
while (true) {
if (!((j_444 < 5D))) break;
s_437.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_440 + (FdLibm.Cos((j_444 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_441 - h_442) + (FdLibm.Sin((j_444 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_443).S("\"/>");
j_444++;
}
}
s_437.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_440)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_441 - h_442))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_438++;
}
}
return ((V)(s_437.Str));
return default;
}, 1, "", true);
pinwheel_71 = Fn((V _arrowThis453, int _argc446, V c_452, V _a449, V _a450, V _a451, V[] _rest447) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _ic[39], Fn((V _arrowThis462, int _argc454, V a_460, V i_461, V _a458, V _a459, V[] _rest455) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_460).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_452, ((V)("#ffffff")), c_452, ((V)("#ffd84a"))), i_461)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _ic[40], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_72 = Fn((V _arrowThis469, int _argc463, V _a465, V _a466, V _a467, V _a468, V[] _rest464) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_73 = Fn((V _arrowThis476, int _argc470, V _a472, V _a473, V _a474, V _a475, V[] _rest471) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_74 = Fn((V _arrowThis483, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_75 = Fn((V _arrowThis490, int _argc484, V _a486, V _a487, V _a488, V _a489, V[] _rest485) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_76 = Fn((V _arrowThis497, int _argc491, V _a493, V _a494, V _a495, V _a496, V[] _rest492) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(10D)))).V, "map", ref _ic[41], Fn((V _arrowThis506, int _argc498, V __504, V i_505, V _a502, V _a503, V[] _rest499) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_505) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _ic[42], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_77 = Fn((V _arrowThis513, int _argc507, V _a509, V _a510, V _a511, V _a512, V[] _rest508) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_78 = Fn((V _arrowThis520, int _argc514, V _a516, V _a517, V _a518, V _a519, V[] _rest515) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_79 = Fn((V _arrowThis527, int _argc521, V _a523, V _a524, V _a525, V _a526, V[] _rest522) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_80 = Fn((V _arrowThis534, int _argc528, V _a530, V _a531, V _a532, V _a533, V[] _rest529) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_81 = Fn((V _arrowThis542, int _argc535, V len_541, V _a538, V _a539, V _a540, V[] _rest536) => {
V s_543 = default;
V a_544 = default;
V b_545 = default;
V a2_546 = default;
V b2_547 = default;
s_543 = Call(gEl_35, V.Undef, ((V)((ToNum(len_541) / 2D))), ((V)(3D)), ((V)((ToNum(len_541) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_544 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_545 = Call(G3_31, V.Undef, len_541, ((V)(0D)), ((V)(9D)));
a2_546 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_547 = Call(G3_31, V.Undef, len_541, ((V)(0D)), ((V)(18D)));
s_543 = ((V)(JsStrBuf.Begin().V(s_543).S("<path d=\"M").V(Call(P2_30, V.Undef, a_544)).S("L").V(Call(P2_30, V.Undef, b_545)).S("M").V(Call(P2_30, V.Undef, a2_546)).S("L").V(Call(P2_30, V.Undef, b2_547)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_548 = 0;
d_548 = 0D;
while (true) {
if (!(Le(((V)(d_548)), len_541))) break;
Tup q_550 = default;
q_550 = CallT(G3_31, V.Undef, ((V)(d_548)), ((V)(0D)), ((V)(0D)));
s_543 = ((V)(JsStrBuf.Begin().V(s_543).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_550.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_550.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_550.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_550.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_550.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_550.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_550.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_550.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_548 = (d_548 + 14D);
}
}
return s_543;
return default;
}, 1, "", true);
bed_82 = Fn((V _arrowThis558, int _argc551, V sd_557, V _a554, V _a555, V _a556, V[] _rest552) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_557)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_70, V.Undef, sd_557)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _ic[1488], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_66).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(NewObj(2).Put("id", ((V)("orange"))).Put("label", ((V)("Orange"))).V, NewObj(2).Put("id", ((V)("rainbow"))).Put("label", ((V)("Rainbow"))).V, NewObj(2).Put("id", ((V)("gold"))).Put("label", ((V)("Gold"))).V, NewObj(2).Put("id", ((V)("wood"))).Put("label", ((V)("Wooden"))).V)).Put("make", Fn((V _self559, int _argc560, V ctx_566, V _a563, V _a564, V _a565, V[] _rest561) => {
V bg_567 = default;
V fg_568 = default;
V W_569 = default;
V H_570 = default;
V look_571 = default;
V slideBg_572 = default;
V wL_573 = default;
V gMow_574 = default;
V gLawn_575 = default;
V gLawnFar_576 = default;
V skyR_577 = default;
V wB_578 = default;
V gCloud_579 = default;
V gStart_580 = default;
V gGround_581 = default;
V gEnd_582 = default;
V gDecal_583 = default;
V gShadow_584 = default;
V gBack_585 = default;
V scB_586 = default;
V wF_587 = default;
V gStartF_588 = default;
V gNear_589 = default;
V gEndF_590 = default;
V gFront_591 = default;
V gLawnNear_592 = default;
V gCloudF_593 = default;
V scF_594 = default;
V speedL_595 = default;
V hud_596 = default;
V meSh_597 = default;
V stands_598 = default;
V riderD_599 = default;
V sortIn_600 = default;
V addStand_601 = default;
V dropStand_602 = default;
V chunks_603 = default;
V Lp_604 = default;
V post_605 = default;
V spans_606 = default;
V qh_607 = default;
V strip_608 = default;
V surface_609 = default;
Tup SHL_610 = default;
V edge2_611 = default;
V shadow_612 = default;
V farWall_613 = default;
V nearSide_614 = default;
V addGround_615 = default;
V ins_616 = default;
V cloud_617 = default;
V buildChunk_618 = default;
V dropChunk_619 = default;
V ensure_620 = default;
V buildStatic_621 = default;
V items_622 = default;
double nextI_623 = 0;
V alive_624 = default;
V gen_625 = default;
V spawn_626 = default;
V despawn_627 = default;
V feed_628 = default;
double NLINES_629 = 0;
V lines_630 = default;
V flash_631 = default;
V AU_632 = default;
V windOn_633 = default;
V windSet_634 = default;
V windOff_635 = default;
V me_636 = default;
Tup C0_637 = default;
Tup C1_638 = default;
double Z0_639 = 0;
V tNow_640 = default;
V friends_641 = default;
V pool_642 = default;
V dive_643 = default;
V WINGED_644 = default;
V HUP_645 = default;
V st_646 = default;
V scr_647 = default;
V pad_648 = default;
V padOn_649 = default;
V lane_650 = default;
V reset_651 = default;
V drag_652 = default;
V api_653 = default;
V botSteer_654 = default;
V hits_655 = default;
V launch_656 = default;
V transition_657 = default;
V AC2_658 = default;
V NOAC_659 = default;
V snd_660 = default;
V beep_661 = default;
V diveScene_662 = default;
V poolScene_663 = default;
V camera_664 = default;
V place_665 = default;
V hud__666 = default;
if (_self559.IsNullish) _self559 = GlobalV;
sortIn_600 = Fn((V _self667, int _argc668, V o_674, V fr_675, V _a672, V _a673, V[] _rest669) => {
V par_676 = default;
V @ref_677 = default;
if (_self667.IsNullish) _self667 = GlobalV;
par_676 = (Truthy(fr_675) ? gFront_591 : gBack_585);
@ref_677 = V.Null;
{
V c_678 = default;
c_678 = GetC(par_676, "firstChild", ref _ic[43]);
while (true) {
if (!(Truthy(c_678))) break;
if (Gt(GetC(c_678, "_d", ref _ic[44]), GetC(o_674, "d", ref _ic[45]))) {
@ref_677 = c_678;
break;
}
c_678 = GetC(c_678, "nextSibling", ref _ic[46]);
}
}
Set(GetC(o_674, "el", ref _ic[48]), "_d", GetC(o_674, "d", ref _ic[47]));
InvokeC(par_676, "insertBefore", ref _ic[50], GetC(o_674, "el", ref _ic[49]), @ref_677);
Set(o_674, "fr", fr_675);
return default;
}, 2, "sortIn", false);
addStand_601 = Fn((V _self680, int _argc681, V html_687, V s_688, V l_689, V h_690, V[] _rest682) => {
V el_691 = default;
V o_692 = default;
if (_self680.IsNullish) _self680 = GlobalV;
el_691 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_688, l_689, (h_690 is var _t693 && Truthy(_t693) ? _t693 : ((V)(0D)))))).S(")").End()))).V);
Set(el_691, "innerHTML", html_687);
o_692 = NewObj(3).Put("el", el_691).Put("d", CallT(Wp_29, V.Undef, s_688, l_689, ((V)(0D))).Get(1)).Put("fr", V.Null).V;
InvokeC(stands_598, "push", ref _ic[51], o_692);
Call(sortIn_600, V.Undef, o_692, (Gt(GetC(o_692, "d", ref _ic[52]), riderD_599) ? V.True : V.False));
return o_692;
return default;
}, 4, "addStand", false);
dropStand_602 = Fn((V _self694, int _argc695, V o_701, V _a698, V _a699, V _a700, V[] _rest696) => {
V i_702 = default;
if (_self694.IsNullish) _self694 = GlobalV;
InvokeC(GetC(o_701, "el", ref _ic[53]), "remove", ref _ic[54]);
i_702 = InvokeC(stands_598, "indexOf", ref _ic[55], o_701);
if (GeN(i_702, 0D)) {
InvokeC(stands_598, "splice", ref _ic[56], i_702, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_609 = Fn((V _self703, int _argc704, V a_710, V b_711, V _a708, V _a709, V[] _rest705) => {
V L_712 = default;
JsStrBuf d_713 = null;
V R_714 = default;
if (_self703.IsNullish) _self703 = GlobalV;
L_712 = GetK(LOOK_65, look_571);
d_713 = new JsStrBuf("");
if (Le(b_711, a_710)) {
return ((V)(d_713.Str));
}
if (Truthy(GetC(L_712, "bands", ref _ic[57]))) {
V n_715 = default;
n_715 = GetC(GetC(L_712, "bands", ref _ic[58]), "length", ref _ic[59]);
InvokeC(GetC(L_712, "bands", ref _ic[60]), "forEach", ref _ic[61], Fn((V _arrowThis724, int _argc716, V c_722, V i_723, V _a720, V _a721, V[] _rest717) => {
d_713.S("<path d=\"").V(Call(qh_607, V.Undef, a_710, b_711, ((V)(((-1D) + ((2D * ToNum(i_723)) / ToNum(n_715))))), ((V)(((-1D) + ((2D * ToNum(Add(i_723, ((V)(1D))))) / ToNum(n_715))))), ((V)(0D)))).S("\" fill=\"").V(c_722).S("\" stroke=\"").V(c_722).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_725 = 0;
s_725 = (System.Math.Floor((ToNum(a_710) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_725)), b_711))) break;
double x0_727 = 0;
double x1_728 = 0;
x0_727 = Max(s_725, ToNum(a_710));
x1_728 = Min((s_725 + 36D), ToNum(b_711));
d_713.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_727)), ((V)(x1_728)), ((V)((-1D))), ((V)(1D)), Call(HS_61, V.Undef, ((V)(x0_727))), Call(HS_61, V.Undef, ((V)(x1_728))))).S("\" fill=\"").V(GetIdx(GetC(L_712, "planks", ref _ic[62]), ((double)(ToInt32(Round((s_725 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_712, "seam", ref _ic[63])).S("\" stroke-width=\"1\"/>");
s_725 = (s_725 + 36D);
}
}
}
{
foreach (V _k729 in new JsIter(Arr(((V)(((-1D) / 3D))), ((V)((1D / 3D)))))) {
V lb_730 = default;
lb_730 = _k729;
{
double s_731 = 0;
s_731 = (System.Math.Floor((ToNum(a_710) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_731)), b_711))) break;
double x0_733 = 0;
double x1_734 = 0;
x0_733 = Max(s_731, ToNum(a_710));
x1_734 = Min((s_731 + 42D), ToNum(b_711));
if ((x1_734 > x0_733)) {
d_713.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_733)), ((V)(x1_734)), ((V)((ToNum(lb_730) - 0.04))), Add(lb_730, ((V)(0.04))), Call(HS_61, V.Undef, ((V)(x0_733))), Call(HS_61, V.Undef, ((V)(x1_734))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_712, "lane", ref _ic[64]) is var _t735 && Truthy(_t735) ? _t735 : ((V)(1D)))).S("\"/>");
}
s_731 = (s_731 + 70D);
}
}
}
}
{
foreach (V _k736 in new JsIter(LANES_39)) {
V lc_737 = default;
lc_737 = _k736;
{
double s_738 = 0;
s_738 = ((System.Math.Ceiling((ToNum(a_710) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_738 + 30D))), b_711))) break;
d_713.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_738)), ((V)((ToNum(lc_737) - 0.22))), Call(HS_61, V.Undef, ((V)(s_738)))), Call(Wp_29, V.Undef, ((V)((s_738 + 22D))), lc_737, Call(HS_61, V.Undef, ((V)((s_738 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_738)), Add(lc_737, ((V)(0.22))), Call(HS_61, V.Undef, ((V)(s_738)))), Call(Wp_29, V.Undef, ((V)((s_738 - 12D))), Add(lc_737, ((V)(0.22))), Call(HS_61, V.Undef, ((V)((s_738 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_738 + 10D))), lc_737, Call(HS_61, V.Undef, ((V)((s_738 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_738 - 12D))), ((V)((ToNum(lc_737) - 0.22))), Call(HS_61, V.Undef, ((V)((s_738 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_712, "arrow", ref _ic[65]) is var _t740 && Truthy(_t740) ? _t740 : ((V)(0.55)))).S("\"/>");
s_738 = (s_738 + 210D);
}
}
}
}
{
double s_741 = 0;
s_741 = (System.Math.Ceiling((ToNum(a_710) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_741)), b_711))) break;
V seam_743 = default;
seam_743 = (((s_741 % 150D) == 0D) ? V.True : V.False);
d_713.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_741)), ((V)((-1D))), Call(HS_61, V.Undef, ((V)(s_741)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_741)), ((V)(1D)), Call(HS_61, V.Undef, ((V)(s_741)))))).S("\" stroke=\"").V(GetC(L_712, "seam", ref _ic[66])).S("\" stroke-width=\"").N((Truthy(seam_743) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_743) ? 0.75 : 0.45)).S("\"/>");
s_741 = (s_741 + 50D);
}
}
R_714 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_710)) + 7D))));
{
double k_744 = 0;
k_744 = 0D;
while (true) {
if (!((k_744 < 4D))) break;
V s_746 = default;
double l_747 = 0;
V e_748 = default;
s_746 = Add(a_710, ((V)((ToNum(Call(R_714, V.Undef)) * (ToNum(b_711) - ToNum(a_710))))));
l_747 = ((-0.8) + (ToNum(Call(R_714, V.Undef)) * 1.6));
e_748 = Add(Add(s_746, ((V)(26D))), ((V)((ToNum(Call(R_714, V.Undef)) * 20D))));
if (Lt(Add(s_746, ((V)(40D))), b_711)) {
d_713.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_746, ((V)(l_747)), Call(HS_61, V.Undef, s_746)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_748, ((V)(l_747)), Call(HS_61, V.Undef, e_748)))).S("\" stroke=\"").V(GetC(L_712, "shine", ref _ic[67])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_744++;
}
}
return ((V)(d_713.Str));
return default;
}, 2, "surface", false);
addGround_615 = Fn((V _self749, int _argc750, V html_756, V s_757, V l_758, V _a755, V[] _rest751) => {
V par_759 = default;
V d_760 = default;
V el_761 = default;
V @ref_762 = default;
if (_self749.IsNullish) _self749 = GlobalV;
par_759 = (GtN(l_758, 0D) ? gLawnFar_576 : gLawnNear_592);
d_760 = CallT(Wp_29, V.Undef, s_757, l_758, ((V)(0D))).Get(1);
el_761 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_757, l_758, ((V)(0D))))).S(")").End()))).V);
Set(el_761, "innerHTML", html_756);
Set(el_761, "_d", d_760);
@ref_762 = V.Null;
{
V c_763 = default;
c_763 = GetC(par_759, "firstChild", ref _ic[68]);
while (true) {
if (!(Truthy(c_763))) break;
if (Gt(GetC(c_763, "_d", ref _ic[69]), d_760)) {
@ref_762 = c_763;
break;
}
c_763 = GetC(c_763, "nextSibling", ref _ic[70]);
}
}
InvokeC(par_759, "insertBefore", ref _ic[71], el_761, @ref_762);
return NewObj(1).Put("el", el_761).V;
return default;
}, 3, "addGround", false);
buildChunk_618 = Fn((V _self765, int _argc766, V i_772, V _a769, V _a770, V _a771, V[] _rest767) => {
double s0_773 = 0;
double s1_774 = 0;
V R_775 = default;
V sec_776 = default;
JsStrBuf d_777 = null;
JsStrBuf dn_778 = null;
JsStrBuf dc_779 = null;
V dcf_780 = default;
V clear_781 = default;
V gl_782 = default;
V g_783 = default;
V gn_784 = default;
V gc_785 = default;
V gcf_786 = default;
V st_787 = default;
double n_788 = 0;
if (_self765.IsNullish) _self765 = GlobalV;
s0_773 = (ToNum(i_772) * CS_45);
s1_774 = (s0_773 + CS_45);
R_775 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_772) * 37D)))));
sec_776 = Call(secAt_58, V.Undef, ((V)(s0_773)));
d_777 = JsStrBuf.Local("");
dn_778 = JsStrBuf.Local("");
dc_779 = JsStrBuf.Local("");
dcf_780 = ((V)(""));
clear_781 = Fn((V _arrowThis797, int _argc789, V s_795, V lp_796, V _a793, V _a794, V[] _rest790) => {
return ((((LtN(s_795, 60D) && GtN(s_795, (T0_54 - 170D))) && GtN(lp_796, (-170D))) && LtN(lp_796, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_798 = 0;
k_798 = 0D;
while (true) {
if (!((k_798 < 4D))) break;
double s_800 = 0;
double lp_801 = 0;
s_800 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
lp_801 = ((k_798 > 1D) ? ((-90D) - (ToNum(Call(R_775, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_775, V.Undef)) * 380D)));
if (Truthy(Call(clear_781, V.Undef, ((V)(s_800)), ((V)(lp_801))))) {
goto _cont799;
}
d_777.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_775, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_775, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_798)), i_772))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_800)), ((V)(H802(lp_801))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_798) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont799: ;
k_798++;
}
}
{
double k_804 = 0;
k_804 = 0D;
while (true) {
if (!((k_804 < 26D))) break;
double s_806 = 0;
double lp_807 = 0;
Tup p_808 = default;
double q_809 = 0;
s_806 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
lp_807 = ((k_804 < 11D) ? ((-75D) - (ToNum(Call(R_775, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_775, V.Undef)) * 420D)));
p_808 = CallT(Wp_29, V.Undef, ((V)(s_806)), ((V)(H802(lp_807))), ((V)(0D)));
q_809 = (0.8 + (ToNum(Call(R_775, V.Undef)) * 0.5));
if (Truthy(Call(clear_781, V.Undef, ((V)(s_806)), ((V)(lp_807))))) {
goto _cont805;
}
d_777.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_808.Get(0)) - (4D * q_809)))))).S(" ").V(Call(r2_20, V.Undef, p_808.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_809))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_809))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_809))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_809))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_809))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_809))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_809))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_809))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont805: ;
k_804++;
}
}
{
double k_810 = 0;
k_810 = 0D;
while (true) {
if (!((k_810 < 8D))) break;
double s_812 = 0;
double lp_813 = 0;
Tup p_814 = default;
V c_815 = default;
s_812 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
lp_813 = (LtN(Call(R_775, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_775, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_775, V.Undef)) * 380D)));
p_814 = CallT(Wp_29, V.Undef, ((V)(s_812)), ((V)(H802(lp_813))), ((V)(0D)));
c_815 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_810 % 4D));
if (Truthy(Call(clear_781, V.Undef, ((V)(s_812)), ((V)(lp_813))))) {
goto _cont811;
}
{
double j_816 = 0;
j_816 = 0D;
while (true) {
if (!((j_816 < 5D))) break;
d_777.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_814.Get(0), ((V)((FdLibm.Cos((j_816 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_814.Get(1), ((V)((FdLibm.Sin((j_816 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_815).S("\"/>");
j_816++;
}
}
_cont811: ;
k_810++;
}
}
if (SEqS(sec_776, "farm")) {
{
double k_818 = 0;
k_818 = 0D;
while (true) {
if (!((k_818 < 2D))) break;
double s_820 = 0;
double lp_821 = 0;
s_820 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
lp_821 = (120D + (ToNum(Call(R_775, V.Undef)) * 200D));
d_777.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_818)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_820)), ((V)(H802(lp_821))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_818++;
}
}
}
if (((s0_773 < RS_47) && (s1_774 > SD0_55))) {
d_777.V(Call(shadow_612, V.Undef, ((V)(Max(s0_773, SD0_55))), ((V)(Min(s1_774, RS_47)))));
}
gl_782 = Call(ins_616, V.Undef, gLawn_575, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_772);
Set(gl_782, "innerHTML", ((V)(d_777.Str)));
d_777.Set("");
if (((s0_773 < RS_47) && (s1_774 > SD0_55))) {
double a_822 = 0;
double b_823 = 0;
a_822 = Max(s0_773, SD0_55);
b_823 = Min(s1_774, RS_47);
d_777.V(Add(Call(surface_609, V.Undef, ((V)(a_822)), ((V)(b_823))), Call(farWall_613, V.Undef, ((V)(a_822)), ((V)(b_823)))));
dn_778.V(Call(nearSide_614, V.Undef, ((V)(a_822)), ((V)(b_823))));
}
g_783 = Call(ins_616, V.Undef, gGround_581, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_772);
Set(g_783, "innerHTML", ((V)(d_777.Str)));
gn_784 = Call(ins_616, V.Undef, gNear_589, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_772);
Set(gn_784, "innerHTML", ((V)(dn_778.Str)));
{
double k_824 = 0;
k_824 = 0D;
while (true) {
if (!((k_824 < 5D))) break;
double s_826 = 0;
V hs_827 = default;
V far_828 = default;
double l_829 = 0;
double h_830 = 0;
double q_831 = 0;
s_826 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
hs_827 = Call(HS_61, V.Undef, ((V)(s_826)));
far_828 = (LtN(Call(R_775, V.Undef), 0.55) ? V.True : V.False);
l_829 = (Truthy(far_828) ? (1.7 + (ToNum(Call(R_775, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_775, V.Undef)) * 2.8)));
h_830 = ((ToNum(hs_827) - 70D) - (ToNum(Call(R_775, V.Undef)) * 200D));
q_831 = (0.7 + (ToNum(Call(R_775, V.Undef)) * 0.8));
if ((GtN(hs_827, 240D) && (h_830 > 60D))) {
dc_779.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_826)), ((V)(l_829)), ((V)(h_830))))).S(")\">").V(Call(cloud_617, V.Undef, ((V)(q_831)), ((V)("#d6eaf6")))).S("</g>");
}
k_824++;
}
}
Call(R_775, V.Undef);
Call(R_775, V.Undef);
Call(R_775, V.Undef);
Call(R_775, V.Undef);
Call(R_775, V.Undef);
gc_785 = Call(ins_616, V.Undef, gCloud_579, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_772);
Set(gc_785, "innerHTML", ((V)(dc_779.Str)));
gcf_786 = Call(ins_616, V.Undef, gCloudF_593, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_772);
Set(gcf_786, "innerHTML", dcf_780);
st_787 = Arr();
n_788 = (8D + System.Math.Floor((ToNum(Call(R_775, V.Undef)) * 4D)));
{
double k_832 = 0;
k_832 = 0D;
while (true) {
if (!((k_832 < n_788))) break;
double s_834 = 0;
V far_835 = default;
V r_836 = default;
V html_837 = default;
V lp_838 = default;
s_834 = (s0_773 + (ToNum(Call(R_775, V.Undef)) * CS_45));
far_835 = (LtN(Call(R_775, V.Undef), 0.62) ? V.True : V.False);
r_836 = Call(R_775, V.Undef);
html_837 = V.Undef;
lp_838 = V.Undef;
if (Truthy(far_835)) {
lp_838 = ((V)((95D + (ToNum(Call(R_775, V.Undef)) * 380D))));
html_837 = (SEqS(sec_776, "farm") ? (LtN(r_836, 0.6) ? Call(sunflower_76, V.Undef) : Call(tree_68, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_776, "sprinkle") ? (LtN(r_836, 0.45) ? Call(sprinkler_72, V.Undef) : (LtN(r_836, 0.7) ? Call(pinwheel_71, V.Undef, ((V)("#5cb8ff"))) : Call(tree_68, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_776, "garden") ? (LtN(r_836, 0.3) ? Call(birdhouse_73, V.Undef) : (LtN(r_836, 0.55) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_836, 0.65) && GtN(lp_838, 200D)) ? Call(shed_74, V.Undef) : Call(tree_68, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_836, 0.5) ? Call(tree_68, V.Undef, ((V)((0.8 + (ToNum(Call(R_775, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_836, 0.75) ? Call(bush_69, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_71, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_838 = ((V)(((-85D) - (ToNum(Call(R_775, V.Undef)) * 30D))));
html_837 = (LtN(r_836, 0.45) ? Call(flowers_70, V.Undef, ((V)(((ToNum(i_772) * 7D) + k_832)))) : (LtN(r_836, 0.55) ? Call(flowers_70, V.Undef, ((V)((((ToNum(i_772) * 7D) + k_832) + 3D)))) : (LtN(r_836, 0.65) ? Call(pinwheel_71, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_832 % 3D))) : ((V)("")))));
if (GeN(r_836, 0.65)) {
lp_838 = ((V)(((-140D) - (ToNum(Call(R_775, V.Undef)) * 180D))));
html_837 = (GtN(r_836, 0.9) ? Call(tree_68, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_836, 0.8) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)((SEqS(sec_776, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_836, 0.72) ? Call(fence_81, V.Undef, ((V)((84D + (Round((ToNum(Call(R_775, V.Undef)) * 3D)) * 14D))))) : Call(bed_82, V.Undef, ((V)(((ToNum(i_772) * 5D) + k_832)))))));
}
}
if (Truthy((html_837 is var _t839 && !Truthy(_t839) ? _t839 : (!(Truthy(Call(clear_781, V.Undef, ((V)(s_834)), lp_838))) ? V.True : V.False)))) {
InvokeC(st_787, "push", ref _ic[72], Call(addGround_615, V.Undef, html_837, ((V)(s_834)), ((V)(H802(ToNum(lp_838))))));
}
k_832++;
}
}
InvokeC(chunks_603, "set", ref _ic[73], i_772, NewObj(6).Put("g", g_783).Put("gn", gn_784).Put("gl", gl_782).Put("gc", gc_785).Put("gcf", gcf_786).Put("st", st_787).V);
return default;
}, 1, "buildChunk", false);
dropChunk_619 = Fn((V _self840, int _argc841, V i_847, V _a844, V _a845, V _a846, V[] _rest842) => {
V c_848 = default;
if (_self840.IsNullish) _self840 = GlobalV;
c_848 = InvokeC(chunks_603, "get", ref _ic[74], i_847);
if (!(Truthy(c_848))) {
return default;
}
InvokeC(GetC(c_848, "g", ref _ic[75]), "remove", ref _ic[76]);
InvokeC(GetC(c_848, "gn", ref _ic[77]), "remove", ref _ic[78]);
InvokeC(GetC(c_848, "gl", ref _ic[79]), "remove", ref _ic[80]);
InvokeC(GetC(c_848, "gc", ref _ic[81]), "remove", ref _ic[82]);
InvokeC(GetC(c_848, "gcf", ref _ic[83]), "remove", ref _ic[84]);
InvokeC(GetC(c_848, "st", ref _ic[85]), "forEach", ref _ic[86], dropStand_602);
InvokeC(chunks_603, "delete", ref _ic[87], i_847);
return default;
}, 1, "dropChunk", false);
ensure_620 = Fn((V _self849, int _argc850, V sc_856, V z_857, V _a854, V _a855, V[] _rest851) => {
double a_858 = 0;
double b_859 = 0;
if (_self849.IsNullish) _self849 = GlobalV;
a_858 = System.Math.Floor(((ToNum(sc_856) - (700D / ToNum(z_857))) / CS_45));
b_859 = System.Math.Floor((ToNum(Add(sc_856, ((V)((1300D / ToNum(z_857)))))) / CS_45));
{
foreach (V _k860 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_603, "keys", ref _ic[88])).V)) {
V i_861 = default;
i_861 = _k860;
if ((LtN(i_861, a_858) || GtN(i_861, b_859))) {
Call(dropChunk_619, V.Undef, i_861);
}
}
}
{
double i_862 = 0;
i_862 = a_858;
while (true) {
if (!((i_862 <= b_859))) break;
if (!(Truthy(InvokeC(chunks_603, "has", ref _ic[89], ((V)(i_862)))))) {
Call(buildChunk_618, V.Undef, ((V)(i_862)));
}
i_862++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_621 = Fn((V _self864, int _argc865, V _a867, V _a868, V _a869, V _a870, V[] _rest866) => {
V L_871 = default;
JsStrBuf b_872 = null;
JsStrBuf f_873 = null;
double a_874 = 0;
double z_875 = 0;
double lN_876 = 0;
double lF_877 = 0;
double RT_878 = 0;
V bar_879 = default;
V fp_880 = default;
double N_881 = 0;
V sAt_882 = default;
JsStrBuf lip_883 = null;
V edge_884 = default;
V rev_885 = default;
V lipB_886 = default;
JsStrBuf lipF_887 = null;
V lad_888 = default;
if (_self864.IsNullish) _self864 = GlobalV;
L_871 = GetK(LOOK_65, look_571);
b_872 = new JsStrBuf("");
f_873 = JsStrBuf.Local("");
a_874 = T0_54;
z_875 = SD0_55;
lN_876 = (-1.15);
lF_877 = 1.15;
RT_878 = (HT_59 + 56D);
bar_879 = Fn((V _arrowThis897, int _argc889, V pts_895, V w_896, V _a893, V _a894, V[] _rest890) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_895, "map", ref _ic[90], P2_30), "join", ref _ic[91], ((V)("L")))).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[92])).S("\" stroke-width=\"").V(Add(w_896, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_895, "map", ref _ic[93], P2_30), "join", ref _ic[94], ((V)("L")))).S("\" stroke=\"").V(GetC(L_871, "post", ref _ic[95])).S("\" stroke-width=\"").V(w_896).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_872.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_874 - 14D))), ((V)((z_875 + 20D))), ((V)((lN_876 - 0.15))), ((V)((lF_877 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_605, V.Undef, L_871, ((V)(a_874)), ((V)(lF_877)), ((V)(0D)), ((V)(RT_878)), ((V)(7D)))).V(Call(post_605, V.Undef, L_871, ((V)(a_874)), ((V)(lN_876)), ((V)(0D)), ((V)(RT_878)), ((V)(7D)))).V(Call(post_605, V.Undef, L_871, ((V)(z_875)), ((V)(lF_877)), ((V)(0D)), ((V)(RT_878)), ((V)(7D))));
{
double h_898 = 0;
h_898 = 6D;
while (true) {
if (!(((h_898 + 80D) < HT_59))) break;
b_872.V(Add(Add(Add(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)(h_898))), Call(Wp_29, V.Undef, ((V)(z_875)), ((V)(lF_877)), ((V)((h_898 + 80D))))), ((V)(3D))), Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_875)), ((V)(lF_877)), ((V)(h_898))), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)((h_898 + 80D))))), ((V)(3D)))), Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), ((V)(h_898))), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)((h_898 + 80D))))), ((V)(3D)))), Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)(h_898))), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), ((V)((h_898 + 80D))))), ((V)(3D)))));
h_898 = (h_898 + 92D);
}
}
b_872.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_874)), ((V)(z_875)), ((V)(lN_876)), ((V)(lF_877)), ((V)(HT_59)))).S("\" fill=\"").V(GetC(L_871, "deck", ref _ic[96])).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[97])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_900 = 0;
s_900 = (a_874 + 22D);
while (true) {
if (!((s_900 < (z_875 - 5D)))) break;
b_872.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_900)), ((V)(lN_876)), ((V)(HT_59))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_900)), ((V)(lF_877)), ((V)(HT_59))))).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[98])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_900 = (s_900 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _ic[99], Fn((V _arrowThis909, int _argc902, V h_908, V _a905, V _a906, V _a907, V[] _rest903) => {
b_872.V(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), Add(((V)(HT_59)), h_908)), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), Add(((V)(HT_59)), h_908)), Call(Wp_29, V.Undef, ((V)(z_875)), ((V)(lF_877)), Add(((V)(HT_59)), h_908))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_910 = 0;
l_910 = (lN_876 + 0.38);
while (true) {
if (!((l_910 < (lF_877 - 0.1)))) break;
b_872.V(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(l_910)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(l_910)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
l_910 = (l_910 + 0.38);
}
}
{
double s_912 = 0;
s_912 = (a_874 + 30D);
while (true) {
if (!((s_912 < (z_875 - 8D)))) break;
b_872.V(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_912)), ((V)(lF_877)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(s_912)), ((V)(lF_877)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
s_912 = (s_912 + 30D);
}
}
b_872.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_875)), ((V)(lF_877)), ((V)((RT_878 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_875)), ((V)(lF_877)), ((V)((RT_878 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_871, "bands", ref _ic[101])) ? GetIdx(GetC(L_871, "bands", ref _ic[100]), 0D) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[102])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)((RT_878 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_874)), ((V)(lF_877)), ((V)((RT_878 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_871, "bands", ref _ic[104])) ? GetIdx(GetC(L_871, "bands", ref _ic[103]), 4D) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[105])).S("\" stroke-width=\"1.5\"/>");
fp_880 = Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), ((V)(RT_878)));
b_872.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_880)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(fp_880, 1D)) - 30D))))).S("\" stroke=\"").V(GetC(L_871, "postD", ref _ic[106])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetIdx(fp_880, 0D))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(fp_880, 1D)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_881 = 12D;
sAt_882 = Fn((V _arrowThis921, int _argc914, V j_920, V _a917, V _a918, V _a919, V[] _rest915) => {
return ((V)((RS_47 + (((LEN_46 - RS_47) * ToNum(j_920)) / N_881))));
}, 1, "", true);
lip_883 = new JsStrBuf("");
{
double j_922 = 0;
j_922 = 0D;
while (true) {
if (!((j_922 < N_881))) break;
V s0_924 = default;
V s1_925 = default;
V h0_926 = default;
V h1_927 = default;
s0_924 = Call(sAt_882, V.Undef, ((V)(j_922)));
s1_925 = Call(sAt_882, V.Undef, ((V)((j_922 + 1D))));
h0_926 = Call(HS_61, V.Undef, s0_924);
h1_927 = Call(HS_61, V.Undef, s1_925);
if (Truthy(GetC(L_871, "bands", ref _ic[107]))) {
InvokeC(GetC(L_871, "bands", ref _ic[110]), "forEach", ref _ic[111], Fn((V _arrowThis936, int _argc928, V c_934, V i_935, V _a932, V _a933, V[] _rest929) => {
V n_937 = default;
n_937 = GetC(GetC(L_871, "bands", ref _ic[108]), "length", ref _ic[109]);
lip_883.S("<path d=\"").V(Call(quad_33, V.Undef, s0_924, s1_925, ((V)(((-1D) + ((2D * ToNum(i_935)) / ToNum(n_937))))), ((V)(((-1D) + ((2D * ToNum(Add(i_935, ((V)(1D))))) / ToNum(n_937))))), h0_926, h1_927)).S("\" fill=\"").V(c_934).S("\" stroke=\"").V(c_934).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_883.S("<path d=\"").V(Call(quad_33, V.Undef, s0_924, s1_925, ((V)((-1D))), ((V)(1D)), h0_926, h1_927)).S("\" fill=\"").V(GetIdx(GetC(L_871, "planks", ref _ic[112]), ((double)(ToInt32(j_922) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_871, "seam", ref _ic[113])).S("\" stroke-width=\"1\"/>");
}
lip_883.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_924, ((V)((-1D))), h0_926))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_924, ((V)(1D)), h0_926))).S("\" stroke=\"").V(GetC(L_871, "seam", ref _ic[114])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_922++;
}
}
edge_884 = Fn((V _arrowThis946, int _argc938, V l_944, V dh_945, V _a942, V _a943, V[] _rest939) => {
V o_947 = default;
o_947 = Arr();
{
double j_948 = 0;
j_948 = 0D;
while (true) {
if (!((j_948 <= N_881))) break;
InvokeC(o_947, "push", ref _ic[115], Call(Wp_29, V.Undef, Call(sAt_882, V.Undef, ((V)(j_948))), l_944, Add(Call(HS_61, V.Undef, Call(sAt_882, V.Undef, ((V)(j_948)))), dh_945)));
j_948++;
}
}
return o_947;
return default;
}, 2, "", true);
rev_885 = Fn((V _arrowThis957, int _argc950, V q_956, V _a953, V _a954, V _a955, V[] _rest951) => {
return InvokeC(InvokeC(q_956, "slice", ref _ic[116]), "reverse", ref _ic[117]);
}, 1, "", true);
lipB_886 = Call(shadow_612, V.Undef, ((V)(RS_47)), ((V)((LEN_46 + 10D))));
lipB_886 = ((V)(JsStrBuf.Begin().V(lipB_886).S(lip_883.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_884, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _ic[118], Call(rev_885, V.Undef, Call(edge_884, V.Undef, ((V)(1D)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_871, "face", ref _ic[119])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_884, V.Undef, ((V)(1D)), ((V)(WH_50))), "concat", ref _ic[120], Call(rev_885, V.Undef, Call(edge_884, V.Undef, ((V)(1.12)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_871, "top", ref _ic[121])).S("\" stroke=\"").V(GetC(L_871, "side", ref _ic[122])).S("\" stroke-width=\"1\"/>").End()));
lipF_887 = JsStrBuf.Local("");
lipF_887.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_884, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _ic[123], Call(rev_885, V.Undef, Call(edge_884, V.Undef, ((V)((-1.12))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_871, "side", ref _ic[124])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_884, V.Undef, ((V)((-1.12))), ((V)(WH_50))), "concat", ref _ic[125], Call(rev_885, V.Undef, Call(edge_884, V.Undef, ((V)((-1D))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_871, "top", ref _ic[126])).S("\" stroke=\"").V(GetC(L_871, "side", ref _ic[127])).S("\" stroke-width=\"1\"/>");
lipF_887.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_871, "side", ref _ic[128])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1D))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1D)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
Set(gStart_580, "innerHTML", ((V)(b_872.Str)));
Set(gEnd_582, "innerHTML", lipB_886);
Set(gEndF_590, "innerHTML", ((V)(lipF_887.Str)));
f_873.V(Add(Call(post_605, V.Undef, L_871, ((V)(a_874)), ((V)(lN_876)), ((V)(0D)), ((V)(RT_878)), ((V)(7D))), Call(post_605, V.Undef, L_871, ((V)(z_875)), ((V)(lN_876)), ((V)(0D)), ((V)(RT_878)), ((V)(7D)))));
lad_888 = FnTup((V _arrowThis965, int _argc958, V s_964, V _a961, V _a962, V _a963, V[] _rest959) => {
return new Tup(Call(Wp_29, V.Undef, s_964, ((V)((lN_876 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_964, ((V)(lN_876)), ((V)((HT_59 + 18D)))));
}, 1, "", true);
f_873.V(Add(Call(bar_879, V.Undef, Call(lad_888, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_879, V.Undef, Call(lad_888, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_966 = 0;
h_966 = 6D;
while (true) {
if (!(((h_966 + 80D) < HT_59))) break;
f_873.V(Add(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), ((V)(h_966))), Call(Wp_29, V.Undef, ((V)(z_875)), ((V)(lN_876)), ((V)((h_966 + 80D))))), ((V)(3D))), Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_875)), ((V)(lN_876)), ((V)(h_966))), Call(Wp_29, V.Undef, ((V)(a_874)), ((V)(lN_876)), ((V)((h_966 + 80D))))), ((V)(3D)))));
h_966 = (h_966 + 92D);
}
}
{
double k_968 = 0;
k_968 = 1D;
while (true) {
if (!((k_968 <= 38D))) break;
double h_970 = 0;
double l_971 = 0;
h_970 = ((k_968 * HT_59) / 39D);
l_971 = ((lN_876 - 1D) + ((1D * h_970) / (HT_59 + 18D)));
f_873.V(Call(bar_879, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_971)), ((V)(h_970))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_971)), ((V)(h_970)))), ((V)(3D))));
k_968++;
}
}
Set(gStartF_588, "innerHTML", ((V)(f_873.Str)));
return default;
}, 0, "buildStatic", false);
gen_625 = Fn((V _self972, int _argc973, V seed_979, V _a976, V _a977, V _a978, V[] _rest974) => {
V R_980 = default;
V @out_981 = default;
V SW_982 = default;
V OUT_983 = default;
double sw_984 = 0;
V add_985 = default;
V LN_986 = default;
double s_987 = 0;
double GAP_988 = 0;
V res_989 = default;
V rowS_990 = default;
double sh_991 = 0;
if (_self972.IsNullish) _self972 = GlobalV;
R_980 = Call(rnd_37, V.Undef, seed_979);
@out_981 = Arr();
SW_982 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_983 = NewObj(3).Put("rock", ((V)(1D))).Put("gnome", ((V)(1D))).Put("hay", ((V)(1D))).V;
sw_984 = 0D;
add_985 = Fn((V _arrowThis1001, int _argc992, V t_998, V s_999, V l_1000, V _a997, V[] _rest993) => {
if (Truthy(GetK(OUT_983, t_998))) {
t_998 = GetIdx(SW_982, (sw_984++ % 3D));
}
InvokeC(@out_981, "push", ref _ic[129], Object_assign(NewObj(4).Put("t", t_998).Put("s", s_999).Put("l", l_1000).Put("hit", ((V)(0D))).V, GetK(DEF_64, t_998)));
return default;
}, 3, "", true);
LN_986 = LANES_39;
s_987 = 740D;
while ((s_987 < (RS_47 - 600D))) {
V sec_1002 = default;
V r_1003 = default;
double ai_1004 = 0;
V A_1005 = default;
V B_1006 = default;
V soft_1007 = default;
sec_1002 = Call(secAt_58, V.Undef, ((V)(s_987)));
r_1003 = Call(R_980, V.Undef);
ai_1004 = System.Math.Floor((ToNum(Call(R_980, V.Undef)) * 3D));
A_1005 = GetIdx(LN_986, ai_1004);
B_1006 = GetIdx(LN_986, (((ai_1004 + 1D) + System.Math.Floor((ToNum(Call(R_980, V.Undef)) * 2D))) % 3D));
soft_1007 = Fn((V _arrowThis1014, int _argc1008, V _a1010, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_980, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1002, "meadow")) {
if (LtN(r_1003, 0.34)) {
Call(add_985, V.Undef, Call(soft_1007, V.Undef), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.6)) {
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.85)) {
Call(add_985, V.Undef, Call(soft_1007, V.Undef), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("slick")), ((V)((s_987 + 20D))), B_1006);
} else {
Call(add_985, V.Undef, ((V)("ramp")), ((V)(s_987)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_1002, "garden")) {
if (LtN(r_1003, 0.25)) {
Call(add_985, V.Undef, ((V)("gnome")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.45)) {
Call(add_985, V.Undef, ((V)("gnome")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("bucket")), ((V)((s_987 + 200D))), B_1006);
} else {
if (LtN(r_1003, 0.6)) {
Call(add_985, V.Undef, ((V)("mud")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.82)) {
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("gnome")), ((V)((s_987 + 190D))), A_1005);
} else {
Call(add_985, V.Undef, ((V)("gold")), ((V)(s_987)), A_1005);
}
}
}
}
} else {
if (SEqS(sec_1002, "farm")) {
if (LtN(r_1003, 0.25)) {
Call(add_985, V.Undef, ((V)("hay")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.45)) {
Call(add_985, V.Undef, ((V)("hay")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("hay")), ((V)((s_987 + 210D))), B_1006);
} else {
if (LtN(r_1003, 0.62)) {
Call(add_985, V.Undef, ((V)("ramp")), ((V)(s_987)), ((V)(0D)));
Call(add_985, V.Undef, ((V)("log")), ((V)((s_987 + 100D))), ((V)(0D)));
} else {
if (LtN(r_1003, 0.78)) {
Call(add_985, V.Undef, ((V)("mud")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.92)) {
Call(add_985, V.Undef, ((V)("hay")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), B_1006);
} else {
Call(add_985, V.Undef, ((V)("hay")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("gold")), ((V)((s_987 + 160D))), B_1006);
}
}
}
}
}
} else {
if (SEqS(sec_1002, "sprinkle")) {
if (LtN(r_1003, 0.28)) {
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("slick")), ((V)((s_987 + 200D))), B_1006);
} else {
if (LtN(r_1003, 0.45)) {
Call(add_985, V.Undef, ((V)("rock")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), B_1006);
} else {
if (LtN(r_1003, 0.62)) {
Call(add_985, V.Undef, ((V)("rock")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("rock")), ((V)((s_987 + 210D))), B_1006);
} else {
if (LtN(r_1003, 0.74)) {
Call(add_985, V.Undef, ((V)("mud")), ((V)(s_987)), A_1005);
} else {
if (LtN(r_1003, 0.86)) {
Call(add_985, V.Undef, ((V)("gold")), ((V)(s_987)), A_1005);
} else {
Call(add_985, V.Undef, ((V)("ramp")), ((V)(s_987)), ((V)(0D)));
Call(add_985, V.Undef, ((V)("log")), ((V)((s_987 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_1003, 0.3)) {
Call(add_985, V.Undef, ((V)("rock")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("gnome")), ((V)((s_987 + 210D))), B_1006);
} else {
if (LtN(r_1003, 0.55)) {
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("rock")), ((V)((s_987 + 200D))), A_1005);
} else {
if (LtN(r_1003, 0.75)) {
Call(add_985, V.Undef, ((V)("hay")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("slick")), ((V)(s_987)), B_1006);
} else {
if (LtN(r_1003, 0.88)) {
Call(add_985, V.Undef, ((V)("mud")), ((V)(s_987)), A_1005);
} else {
Call(add_985, V.Undef, ((V)("rock")), ((V)(s_987)), A_1005);
Call(add_985, V.Undef, ((V)("gold")), ((V)((s_987 + 170D))), B_1006);
}
}
}
}
}
}
}
}
s_987 = (s_987 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_987 / LEN_46))))) * (0.88 + (ToNum(Call(R_980, V.Undef)) * 0.3))));
}
GAP_988 = 460D;
res_989 = Arr();
rowS_990 = ((V)((-1000000000D)));
sh_991 = 0D;
InvokeC(InvokeC(@out_981, "sort", ref _ic[138], Fn((V _arrowThis1032, int _argc1024, V a_1030, V b_1031, V _a1028, V _a1029, V[] _rest1025) => {
return ((V)((ToNum(GetC(a_1030, "s", ref _ic[136])) - ToNum(GetC(b_1031, "s", ref _ic[137])))));
}, 2, "", true)), "forEach", ref _ic[139], Fn((V _arrowThis1022, int _argc1015, V q_1021, V _a1018, V _a1019, V _a1020, V[] _rest1016) => {
double g_1023 = 0;
OpSet(q_1021, "s", 0, ((V)(sh_991)));
g_1023 = (ToNum(GetC(q_1021, "s", ref _ic[130])) - ToNum(rowS_990));
if (SEqS(GetC(q_1021, "t", ref _ic[131]), "log")) {
rowS_990 = GetC(q_1021, "s", ref _ic[132]);
InvokeC(res_989, "push", ref _ic[133], q_1021);
return default;
}
if (((g_1023 >= 40D) && (g_1023 < GAP_988))) {
sh_991 = (sh_991 + (GAP_988 - g_1023));
OpSet(q_1021, "s", 0, ((V)((GAP_988 - g_1023))));
}
if ((g_1023 >= 40D)) {
rowS_990 = GetC(q_1021, "s", ref _ic[134]);
}
InvokeC(res_989, "push", ref _ic[135], q_1021);
return default;
}, 1, "", true));
return InvokeC(res_989, "filter", ref _ic[141], Fn((V _arrowThis1040, int _argc1033, V q_1039, V _a1036, V _a1037, V _a1038, V[] _rest1034) => {
return (LtN(GetC(q_1039, "s", ref _ic[140]), (RS_47 - 600D)) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_626 = Fn((V _self1041, int _argc1042, V it_1048, V _a1045, V _a1046, V _a1047, V[] _rest1043) => {
V html_1049 = default;
if (_self1041.IsNullish) _self1041 = GlobalV;
html_1049 = InvokeK(ART_67, GetC(it_1048, "t", ref _ic[142]), it_1048);
if (Truthy(GetC(it_1048, "flat", ref _ic[143]))) {
Set(it_1048, "el", Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1048, "s", ref _ic[144]), GetC(it_1048, "l", ref _ic[145]), Call(HS_61, V.Undef, GetC(it_1048, "s", ref _ic[146]))))).S(")").End()))).V, gDecal_583));
Set(GetC(it_1048, "el", ref _ic[147]), "innerHTML", html_1049);
} else {
Set(it_1048, "o", Call(addStand_601, V.Undef, html_1049, GetC(it_1048, "s", ref _ic[148]), GetC(it_1048, "l", ref _ic[149]), Call(HS_61, V.Undef, GetC(it_1048, "s", ref _ic[150]))));
Set(it_1048, "el", GetC(GetC(it_1048, "o", ref _ic[151]), "el", ref _ic[152]));
}
InvokeC(alive_624, "push", ref _ic[153], it_1048);
return default;
}, 1, "spawn", false);
despawn_627 = Fn((V _self1050, int _argc1051, V it_1057, V _a1054, V _a1055, V _a1056, V[] _rest1052) => {
if (_self1050.IsNullish) _self1050 = GlobalV;
if (Truthy(GetC(it_1057, "o", ref _ic[154]))) {
Call(dropStand_602, V.Undef, GetC(it_1057, "o", ref _ic[155]));
} else {
if (Truthy(GetC(it_1057, "el", ref _ic[156]))) {
InvokeC(GetC(it_1057, "el", ref _ic[157]), "remove", ref _ic[158]);
}
}
Set(it_1057, "el", Set(it_1057, "o", V.Null));
return default;
}, 1, "despawn", false);
feed_628 = Fn((V _self1058, int _argc1059, V sc_1065, V z_1066, V _a1063, V _a1064, V[] _rest1060) => {
double lo_1067 = 0;
V hi_1068 = default;
if (_self1058.IsNullish) _self1058 = GlobalV;
lo_1067 = (ToNum(sc_1065) - (700D / ToNum(z_1066)));
hi_1068 = Add(sc_1065, ((V)((1300D / ToNum(z_1066)))));
while ((Lt(((V)(nextI_623)), GetC(items_622, "length", ref _ic[159])) && Lt(GetC(GetIdx(items_622, nextI_623), "s", ref _ic[160]), hi_1068))) {
if (GtN(GetC(GetIdx(items_622, nextI_623), "s", ref _ic[161]), lo_1067)) {
Call(spawn_626, V.Undef, GetIdx(items_622, nextI_623));
}
nextI_623++;
}
{
double i_1069 = 0;
i_1069 = (ToNum(GetC(alive_624, "length", ref _ic[162])) - 1D);
while (true) {
if (!((i_1069 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_624, i_1069), "s", ref _ic[163]), lo_1067)) {
Call(despawn_627, V.Undef, GetIdx(alive_624, i_1069));
InvokeC(alive_624, "splice", ref _ic[164], ((V)(i_1069)), ((V)(1D)));
}
i_1069--;
}
}
return default;
}, 2, "feed", false);
windOn_633 = Fn((V _self1071, int _argc1072, V _a1074, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
if (_self1071.IsNullish) _self1071 = GlobalV;
try {
if (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[165], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1078) {
V e_1079 = default;
e_1079 = Caught(_ex1078);

}
if (Truthy(AU_632)) {
return default;
}
try {
V AC_1080 = default;
V c_1081 = default;
double n_1082 = 0;
V b_1083 = default;
V d_1084 = default;
V src_1085 = default;
V f_1086 = default;
V g_1087 = default;
AC_1080 = (GetC(G("window"), "AudioContext", ref _ic[166]) is var _t1088 && Truthy(_t1088) ? _t1088 : GetC(G("window"), "webkitAudioContext", ref _ic[167]));
c_1081 = New(AC_1080);
n_1082 = (ToNum(GetC(c_1081, "sampleRate", ref _ic[168])) * 2D);
b_1083 = InvokeC(c_1081, "createBuffer", ref _ic[170], ((V)(1D)), ((V)(n_1082)), GetC(c_1081, "sampleRate", ref _ic[169]));
d_1084 = InvokeC(b_1083, "getChannelData", ref _ic[171], ((V)(0D)));
{
double i_1089 = 0;
i_1089 = 0D;
while (true) {
if (!((i_1089 < n_1082))) break;
SetIdx(d_1084, i_1089, ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[172])) * 2D) - 1D))));
i_1089++;
}
}
src_1085 = InvokeC(c_1081, "createBufferSource", ref _ic[173]);
Set(src_1085, "buffer", b_1083);
Set(src_1085, "loop", (true ? V.True : V.False));
f_1086 = InvokeC(c_1081, "createBiquadFilter", ref _ic[174]);
Set(f_1086, "type", ((V)("bandpass")));
Set(GetC(f_1086, "Q", ref _ic[175]), "value", ((V)(0.9)));
g_1087 = InvokeC(c_1081, "createGain", ref _ic[176]);
Set(GetC(g_1087, "gain", ref _ic[177]), "value", ((V)(0D)));
InvokeC(src_1085, "connect", ref _ic[178], f_1086);
InvokeC(f_1086, "connect", ref _ic[179], g_1087);
InvokeC(g_1087, "connect", ref _ic[181], GetC(c_1081, "destination", ref _ic[180]));
InvokeC(src_1085, "start", ref _ic[182]);
AU_632 = NewObj(4).Put("c", c_1081).Put("f", f_1086).Put("g", g_1087).Put("src", src_1085).V;
} catch (System.Exception _ex1091) {
V e_1092 = default;
e_1092 = Caught(_ex1091);
AU_632 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_634 = Fn((V _self1093, int _argc1094, V v_1100, V on_1101, V _a1098, V _a1099, V[] _rest1095) => {
V t_1102 = default;
if (_self1093.IsNullish) _self1093 = GlobalV;
if (!(Truthy(AU_632))) {
return default;
}
t_1102 = GetC(GetC(AU_632, "c", ref _ic[183]), "currentTime", ref _ic[184]);
InvokeC(GetC(GetC(AU_632, "f", ref _ic[185]), "frequency", ref _ic[186]), "setTargetAtTime", ref _ic[187], ((V)((260D + (ToNum(v_1100) * 13D)))), t_1102, ((V)(0.12)));
InvokeC(GetC(GetC(AU_632, "g", ref _ic[188]), "gain", ref _ic[189]), "setTargetAtTime", ref _ic[190], (Truthy(on_1101) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1100) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1102, ((V)((Truthy(on_1101) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_635 = Fn((V _self1103, int _argc1104, V _a1106, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
V a_1110 = default;
if (_self1103.IsNullish) _self1103 = GlobalV;
if (!(Truthy(AU_632))) {
return default;
}
a_1110 = AU_632;
AU_632 = V.Null;
try {
InvokeC(GetC(GetC(a_1110, "g", ref _ic[193]), "gain", ref _ic[194]), "setTargetAtTime", ref _ic[195], ((V)(0D)), GetC(GetC(a_1110, "c", ref _ic[191]), "currentTime", ref _ic[192]), ((V)(0.1)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1126, int _argc1120, V _a1122, V _a1123, V _a1124, V _a1125, V[] _rest1121) => {
try {
InvokeC(GetC(a_1110, "src", ref _ic[200]), "stop", ref _ic[201]);
InvokeC(GetC(a_1110, "c", ref _ic[202]), "close", ref _ic[203]);
} catch (System.Exception _ex1127) {
V e_1119 = default;
e_1119 = Caught(_ex1127);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1128) {
V e_1129 = default;
e_1129 = Caught(_ex1128);

}
return default;
}, 0, "windOff", false);
padOn_649 = Fn((V _self1130, int _argc1131, V on_1137, V _a1134, V _a1135, V _a1136, V[] _rest1132) => {
if (_self1130.IsNullish) _self1130 = GlobalV;
if (Truthy((on_1137 is var _t1138 && !Truthy(_t1138) ? _t1138 : (!(Truthy(pad_648)) ? V.True : V.False)))) {
pad_648 = InvokeC(ctx_566, "D", ref _ic[206], ((V)("div")), NewObj(2).Put("cls", ((V)("ygs-pad"))).Put("style", ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))).V, GetC(GetC(ctx_566, "crl", ref _ic[204]), "parentNode", ref _ic[205]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _ic[218], Fn((V _arrowThis1152, int _argc1139, V _a1141, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
V b_1153 = default;
V d_1147 = default;
V side_1149 = default;
V path_1151 = default;
{ V _t1145 = ListOf(_a1141);
{ V _t1146 = GetIdx(_t1145, 0D);
d_1147 = _t1146; }
{ V _t1148 = GetIdx(_t1145, 1D);
side_1149 = _t1148; }
{ V _t1150 = GetIdx(_t1145, 2D);
path_1151 = _t1150; }
}
b_1153 = InvokeC(ctx_566, "D", ref _ic[207], ((V)("div")), NewObj(2).Put("cls", ((V)("ygs-btn"))).Put("style", ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1149).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))).V, pad_648);
Set(b_1153, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1151).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())));
InvokeC(b_1153, "addEventListener", ref _ic[214], ((V)("pointerdown")), Fn((V _arrowThis1161, int _argc1154, V e_1160, V _a1157, V _a1158, V _a1159, V[] _rest1155) => {
InvokeC(e_1160, "preventDefault", ref _ic[208]);
InvokeC(e_1160, "stopPropagation", ref _ic[209]);
if (!SEqS(GetC(st_646, "phase", ref _ic[210]), "ride")) {
return default;
}
Call(lane_650, V.Undef, d_1147);
Set(GetC(b_1153, "style", ref _ic[211]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1175, int _argc1169, V _a1171, V _a1172, V _a1173, V _a1174, V[] _rest1170) => {
Set(GetC(b_1153, "style", ref _ic[213]), "transform", ((V)("")));
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _ic[217], Fn((V _arrowThis1183, int _argc1176, V ev_1182, V _a1179, V _a1180, V _a1181, V[] _rest1177) => {
return InvokeC(b_1153, "addEventListener", ref _ic[216], ev_1182, Fn((V _arrowThis1191, int _argc1184, V e_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
return InvokeC(e_1190, "stopPropagation", ref _ic[215]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_648)) {
Set(GetC(pad_648, "style", ref _ic[219]), "display", ((V)((Truthy(on_1137) ? "" : "none"))));
}
return default;
}, 1, "padOn", false);
lane_650 = Fn((V _self1192, int _argc1193, V d_1199, V _a1196, V _a1197, V _a1198, V[] _rest1194) => {
V o_1200 = default;
if (_self1192.IsNullish) _self1192 = GlobalV;
o_1200 = GetC(st_646, "lane", ref _ic[220]);
Set(st_646, "lane", Call(cl_18, V.Undef, Add(GetC(st_646, "lane", ref _ic[221]), d_1199), ((V)(0D)), ((V)(2D))));
Set(st_646, "tgt", GetK(LANES_39, GetC(st_646, "lane", ref _ic[222])));
if ((!SEq(GetC(st_646, "lane", ref _ic[223]), o_1200) && SEqS(GetC(st_646, "phase", ref _ic[224]), "ride"))) {
Tup p_1201 = default;
p_1201 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[225]), GetC(st_646, "l", ref _ic[226]), GetC(st_646, "h", ref _ic[227]));
Invoke(ctx_566, "burst", ((V)((ToNum(p_1201.Get(0)) - 14D))), Add(p_1201.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), NewObj(2).Put("col", ((V)("#ffffff"))).Put("v", ((V)(90D))).V);
}
return default;
}, 1, "lane", false);
reset_651 = Fn((V _self1202, int _argc1203, V _a1205, V _a1206, V _a1207, V _a1208, V[] _rest1204) => {
if (_self1202.IsNullish) _self1202 = GlobalV;
Object_assign(st_646, NewObj(23).Put("lane", ((V)(1D))).Put("lv", ((V)(0D))).Put("phase", ((V)("ready"))).Put("s", ((V)(ST0_56))).Put("l", ((V)(0D))).Put("tgt", ((V)(0D))).Put("h", Call(HS_61, V.Undef, ((V)(ST0_56)))).Put("ha", ((V)(0D))).Put("vh", ((V)(0D))).Put("v", ((V)(0D))).Put("top", ((V)(0D))).Put("lc", ((V)(0D))).Put("sc", ((V)(ST0_56))).Put("stun", ((V)(0D))).Put("boostT", ((V)(0D))).Put("punch", ((V)(0D))).Put("mud", ((V)(0D))).Put("boosts", ((V)(0D))).Put("bonks", ((V)(0D))).Put("shake", ((V)(0D))).Put("toldPool", ((V)(0D))).Put("k", ((V)(0D))).Put("fan", ((V)(0D))).V);
InvokeC(alive_624, "forEach", ref _ic[228], despawn_627);
alive_624 = Arr();
items_622 = Call(gen_625, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[229])) * 9000D))))));
nextI_623 = 0D;
{
foreach (V _k1209 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_603, "keys", ref _ic[230])).V)) {
V i_1210 = default;
i_1210 = _k1209;
Call(dropChunk_619, V.Undef, i_1210);
}
}
Call(buildStatic_621, V.Undef);
InvokeC(me_636, "hide", ref _ic[231], (false ? V.True : V.False));
InvokeC(me_636, "play", ref _ic[232], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_654 = Fn((V _self1211, int _argc1212, V t_1218, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
V sk_1219 = default;
double ahead_1220 = 0;
V best_1221 = default;
double bs_1222 = 0;
if (_self1211.IsNullish) _self1211 = GlobalV;
if (((ToNum(t_1218) - ToNum(GetC(st_646, "botT", ref _ic[233]))) < (120D - (ToNum(GetC(st_646, "bot", ref _ic[234])) * 60D)))) {
return default;
}
Set(st_646, "botT", t_1218);
sk_1219 = GetC(st_646, "bot", ref _ic[235]);
ahead_1220 = (290D + (ToNum(sk_1219) * 370D));
best_1221 = GetC(st_646, "tgt", ref _ic[236]);
bs_1222 = (-1000000000D);
{
foreach (V _k1223 in new JsIter(LANES_39)) {
V c_1224 = default;
c_1224 = _k1223;
double sc_1225 = 0;
sc_1225 = ((-System.Math.Abs((ToNum(c_1224) - ToNum(GetC(st_646, "l", ref _ic[237]))))) * 0.6);
{
foreach (V _k1226 in new JsIter(alive_624)) {
V q_1227 = default;
q_1227 = _k1226;
double ds_1228 = 0;
V near_1229 = default;
double w_1230 = 0;
ds_1228 = (ToNum(GetC(q_1227, "s", ref _ic[238])) - ToNum(GetC(st_646, "s", ref _ic[239])));
if (Truthy(((((ds_1228 < (-10D)) || (ds_1228 > ahead_1220)) ? V.True : V.False) is var _t1231 && Truthy(_t1231) ? _t1231 : GetC(q_1227, "hit", ref _ic[240])))) {
continue;
}
near_1229 = (Lt(((V)(System.Math.Abs((ToNum(c_1224) - ToNum(GetC(q_1227, "l", ref _ic[241])))))), Add(Add(GetC(q_1227, "hw", ref _ic[242]), ((V)(RW_44))), ((V)(0.03)))) ? V.True : V.False);
w_1230 = (1D - ((ds_1228 / ahead_1220) * 0.5));
if (Truthy(near_1229)) {
sc_1225 = (sc_1225 + ((SEqS(GetC(q_1227, "k", ref _ic[247]), "hard") ? (-10D) : (SEqS(GetC(q_1227, "k", ref _ic[246]), "soft") ? (-6D) : (SEqS(GetC(q_1227, "k", ref _ic[245]), "mud") ? (-7D) : (SEqS(GetC(q_1227, "k", ref _ic[244]), "gold") ? 9D : (SEqS(GetC(q_1227, "k", ref _ic[243]), "boost") ? 7D : 0D))))) * w_1230));
}
}
}
if ((sc_1225 > bs_1222)) {
bs_1222 = sc_1225;
best_1221 = c_1224;
}
}
}
if (Lt(InvokeC(G("Math"), "random", ref _ic[248]), sk_1219)) {
Set(st_646, "tgt", best_1221);
Set(st_646, "lane", InvokeC(LANES_39, "indexOf", ref _ic[249], best_1221));
}
return default;
}, 1, "botSteer", false);
hits_655 = Fn((V _self1232, int _argc1233, V _a1235, V _a1236, V _a1237, V _a1238, V[] _rest1234) => {
V L_1239 = default;
if (_self1232.IsNullish) _self1232 = GlobalV;
L_1239 = GetK(LOOK_65, look_571);
{
foreach (V _k1240 in new JsIter(alive_624)) {
V q_1241 = default;
q_1241 = _k1240;
Tup p_1242 = default;
V hard_1243 = default;
double dv_1244 = 0;
if (Truthy(((GetC(q_1241, "hit", ref _ic[250]) is var _t1245 && Truthy(_t1245) ? _t1245 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1241, "s", ref _ic[251])) - ToNum(GetC(st_646, "s", ref _ic[252])))))), Add(GetC(q_1241, "hs", ref _ic[253]), ((V)(10D)))) ? V.True : V.False)) is var _t1246 && Truthy(_t1246) ? _t1246 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1241, "l", ref _ic[254])) - ToNum(GetC(st_646, "l", ref _ic[255])))))), Add(GetC(q_1241, "hw", ref _ic[256]), ((V)(RW_44)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_646, "ha", ref _ic[257]), (ToNum(GetC(q_1241, "hh", ref _ic[258])) - 2D)) && !SEqS(GetC(q_1241, "k", ref _ic[259]), "ramp"))) {
continue;
}
p_1242 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[260]), GetC(st_646, "l", ref _ic[261]), GetC(st_646, "h", ref _ic[262]));
if (SEqS(GetC(q_1241, "k", ref _ic[263]), "ramp")) {
if (LtN(GetC(st_646, "ha", ref _ic[264]), 8D)) {
Set(q_1241, "hit", ((V)(1D)));
Set(st_646, "vh", ((V)(370D)));
Set(st_646, "ha", ((V)(Max(ToNum(GetC(st_646, "ha", ref _ic[265])), 1D))));
InvokeC(SFX_21, "boing", ref _ic[266]);
InvokeC(ctx_566, "toast", ref _ic[267], ((V)("Hop!")), p_1242.Get(0), ((V)((ToNum(p_1242.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
Set(q_1241, "hit", ((V)(1D)));
if ((SEqS(GetC(q_1241, "k", ref _ic[268]), "boost") || SEqS(GetC(q_1241, "k", ref _ic[269]), "gold"))) {
double dv_1247 = 0;
dv_1247 = (((SEqS(GetC(q_1241, "k", ref _ic[270]), "gold") ? 26D : 15D) * ToNum(GetC(L_1239, "boost", ref _ic[271]))) * (1D - (ToNum(GetC(st_646, "v", ref _ic[272])) / 240D)));
OpSet(st_646, "v", 0, ((V)(dv_1247)));
Set(st_646, "boostT", ((V)(0.7)));
Set(st_646, "punch", ((V)(1D)));
IncM(st_646, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _ic[273]);
if (SEqS(GetC(q_1241, "k", ref _ic[274]), "gold")) {
InvokeC(SFX_21, "pop", ref _ic[275]);
}
InvokeC(ctx_566, "toast", ref _ic[278], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1241, "k", ref _ic[276]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1247)).End())), Add(p_1242.Get(0), ((V)(20D))), ((V)((ToNum(p_1242.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1241, "k", ref _ic[277]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_566, "burst", p_1242.Get(0), ((V)((ToNum(p_1242.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1241, "k", ref _ic[279]), "gold") ? "star" : "drop"))), ((V)(14D)), NewObj(2).Put("v", ((V)(160D))).Put("spread", ((V)(2.4))).V);
if (Truthy(GetC(q_1241, "el", ref _ic[280]))) {
Set(GetC(GetC(q_1241, "el", ref _ic[281]), "style", ref _ic[282]), "opacity", ((V)(0.45)));
}
continue;
}
if (SEqS(GetC(q_1241, "k", ref _ic[283]), "mud")) {
Set(st_646, "mud", ((V)(0.55)));
IncM(st_646, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _ic[284]);
InvokeC(ctx_566, "toast", ref _ic[285], ((V)("Mud!")), Add(p_1242.Get(0), ((V)(20D))), ((V)((ToNum(p_1242.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_566, "burst", p_1242.Get(0), ((V)((ToNum(p_1242.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), NewObj(2).Put("col", ((V)("#8a5a34"))).Put("v", ((V)(90D))).V);
continue;
}
hard_1243 = (SEqS(GetC(q_1241, "k", ref _ic[286]), "hard") ? V.True : V.False);
dv_1244 = ((Truthy(hard_1243) ? (9D + (0.25 * (ToNum(GetC(st_646, "v", ref _ic[287])) - VB_38))) : (5D + (0.12 * (ToNum(GetC(st_646, "v", ref _ic[288])) - VB_38)))) * ToNum(GetC(L_1239, "hit", ref _ic[289])));
Set(st_646, "v", ((V)(Max((VB_38 * (Truthy(hard_1243) ? 0.7 : 0.85)), (ToNum(GetC(st_646, "v", ref _ic[290])) - dv_1244)))));
Set(st_646, "stun", ((V)((Truthy(hard_1243) ? 0.6 : 0.35))));
IncM(st_646, "bonks", 1D, false);
Set(st_646, "shake", ((V)((Truthy(hard_1243) ? 7D : 3.5))));
Set(st_646, "lv", Add((GetC(st_646, "lv", ref _ic[291]) is var _t1248 && Truthy(_t1248) ? _t1248 : ((V)(0D))), ((V)((Gt(GetC(st_646, "l", ref _ic[292]), GetC(q_1241, "l", ref _ic[293])) ? 2.4 : (-2.4))))));
if (Truthy(hard_1243)) {
InvokeC(SFX_21, "thud", ref _ic[294]);
InvokeC(me_636, "play", ref _ic[295], ((V)("surprised")));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1263, int _argc1257, V _a1259, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
return ((SEqS(GetC(st_646, "phase", ref _ic[298]), "ride") ? V.True : V.False) is var _t1264 && !Truthy(_t1264) ? _t1264 : InvokeC(me_636, "play", ref _ic[299], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _ic[300]);
}
InvokeC(ctx_566, "toast", ref _ic[301], ((V)(JsStrBuf.Begin().S((Truthy(hard_1243) ? "Bonk! -" : "Oof! -")).N(Round(dv_1244)).End())), Add(p_1242.Get(0), ((V)(20D))), ((V)((ToNum(p_1242.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_566, "burst", p_1242.Get(0), ((V)((ToNum(p_1242.Get(1)) - 30D))), ((V)((Truthy(hard_1243) ? "star" : "dust"))), ((V)((Truthy(hard_1243) ? 8D : 9D))), NewObj(2).Put("v", ((V)(110D))).Put("col", (SEqS(GetC(q_1241, "t", ref _ic[304]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1241, "t", ref _ic[303]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1241, "t", ref _ic[302]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))).V);
if (Truthy(((GetC(q_1241, "el", ref _ic[305]) is var _t1265 && !Truthy(_t1265) ? _t1265 : (!SEqS(GetC(q_1241, "t", ref _ic[306]), "rock") ? V.True : V.False)) is var _t1266 && !Truthy(_t1266) ? _t1266 : (!SEqS(GetC(q_1241, "t", ref _ic[307]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1241, "el", ref _ic[308]), "classList", ref _ic[309]), "add", ref _ic[310], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_656 = Fn((V _self1267, int _argc1268, V _a1270, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
double vs_1274 = 0;
Tup p_1275 = default;
Tup tr_1276 = default;
if (_self1267.IsNullish) _self1267 = GlobalV;
Set(st_646, "phase", ((V)("fly")));
Set(st_646, "lipV", GetC(st_646, "v", ref _ic[311]));
Set(st_646, "tf", tNow_640);
vs_1274 = (ToNum(GetC(st_646, "v", ref _ic[312])) * KV_40);
Set(st_646, "vs", ((V)((vs_1274 * 0.45))));
Set(st_646, "vh", ((V)((360D + (0.35 * vs_1274)))));
Set(st_646, "h", Call(HS_61, V.Undef, ((V)(LEN_46))));
InvokeC(SFX_21, "boing", ref _ic[313]);
InvokeC(SFX_21, "whoosh", ref _ic[314]);
p_1275 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[315]), GetC(st_646, "l", ref _ic[316]), GetC(st_646, "h", ref _ic[317]));
Invoke(ctx_566, "burst", p_1275.Get(0), p_1275.Get(1), ((V)("drop")), ((V)(16D)), NewObj(1).Put("v", ((V)(170D))).V);
tr_1276 = CallT(tierOf_63, V.Undef, GetC(st_646, "v", ref _ic[318]));
Invoke(ctx_566, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_646, "v", ref _ic[319])))).S(" km/h!").End())), ((V)((ToNum(W_569) / 2D))), ((V)(96D)), tr_1276.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_646, "v", ref _ic[320]))) >= 75D)) {
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis1291, int _argc1285, V _a1287, V _a1288, V _a1289, V _a1290, V[] _rest1286) => {
return ((SEqS(GetC(st_646, "phase", ref _ic[323]), "fly") ? V.True : V.False) is var _t1292 && !Truthy(_t1292) ? _t1292 : InvokeC(ctx_566, "toast", ref _ic[324], ((V)("Wheee!")), ((V)((ToNum(W_569) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_641 = InvokeC(InvokeC(ctx_566, "opponent", ref _ic[327], ((V)(4D))), "map", ref _ic[328], Fn((V _arrowThis1301, int _argc1293, V key_1299, V i_1300, V _a1297, V _a1298, V[] _rest1294) => {
V c_1302 = default;
c_1302 = InvokeC(ctx_566, "creature", ref _ic[325], key_1299, NewObj(1).Put("yaw", ((V)((SEqN(i_1300, 1D) ? (-20D) : (SEqN(i_1300, 2D) ? 20D : 0D))))).V);
InvokeC(c_1302, "hide", ref _ic[326], (true ? V.True : V.False));
return NewObj(2).Put("c", c_1302).Put("key", key_1299).V;
return default;
}, 2, "", true));
Call(windSet_634, V.Undef, GetC(st_646, "v", ref _ic[329]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_657 = Fn((V _self1303, int _argc1304, V _a1306, V _a1307, V _a1308, V _a1309, V[] _rest1305) => {
V t0_1310 = default;
V fade_1311 = default;
if (_self1303.IsNullish) _self1303 = GlobalV;
Set(st_646, "tr", ((V)(1D)));
t0_1310 = InvokeC(G("performance"), "now", ref _ic[330]);
InvokeC(SFX_21, "whoosh", ref _ic[331]);
fade_1311 = Fn((V _arrowThis1318, int _argc1312, V _a1314, V _a1315, V _a1316, V _a1317, V[] _rest1313) => {
double u_1319 = 0;
V t1_1320 = default;
V @out_1321 = default;
u_1319 = ((ToNum(InvokeC(G("performance"), "now", ref _ic[332])) - ToNum(t0_1310)) / 160D);
InvokeC(flash_631, "setAttribute", ref _ic[333], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1319)))));
if ((u_1319 < 1D)) {
return Call(G("requestAnimationFrame"), V.Undef, fade_1311);
}
InvokeC(Arr(slideBg_572, wL_573, skyR_577, wB_578, wF_587, speedL_595), "forEach", ref _ic[335], Fn((V _arrowThis1329, int _argc1322, V e_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
return Set(GetC(e_1328, "style", ref _ic[334]), "display", ((V)("none")));
}, 1, "", true));
Set(stands_598, "length", ((V)(0D)));
Set(GetC(scB_586, "style", ref _ic[336]), "display", ((V)("")));
Set(GetC(scF_594, "style", ref _ic[337]), "display", ((V)("")));
Call(windOff_635, V.Undef);
if ((Round(ToNum(GetC(st_646, "lipV", ref _ic[338]))) >= 90D)) {
dive_643 = Call(diveScene_662, V.Undef);
Set(st_646, "phase", ((V)("dive")));
} else {
pool_642 = Call(poolScene_663, V.Undef);
Set(st_646, "phase", ((V)("pool")));
}
t1_1320 = InvokeC(G("performance"), "now", ref _ic[339]);
@out_1321 = Fn((V _arrowThis1336, int _argc1330, V _a1332, V _a1333, V _a1334, V _a1335, V[] _rest1331) => {
double v_1337 = 0;
v_1337 = (1D - ((ToNum(InvokeC(G("performance"), "now", ref _ic[340])) - ToNum(t1_1320)) / 320D));
InvokeC(flash_631, "setAttribute", ref _ic[341], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1337)))));
if ((v_1337 > 0D)) {
Call(G("requestAnimationFrame"), V.Undef, @out_1321);
}
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, @out_1321);
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, fade_1311);
return default;
}, 0, "transition", false);
beep_661 = Fn((V _self1338, int _argc1339, V f0_1345, V f1_1346, V dur_1347, V vol_1348, V[] _rest1340) => {
V a_1352 = default;
V t_1353 = default;
V o_1354 = default;
V g_1355 = default;
V type_1349 = default;
V delay_1350 = default;
V nm_1351 = default;
if (_self1338.IsNullish) _self1338 = GlobalV;
type_1349 = (_argc1339 > 4 ? _rest1340[0] : V.Undef);
delay_1350 = (_argc1339 > 5 ? _rest1340[1] : V.Undef);
nm_1351 = (_argc1339 > 6 ? _rest1340[2] : V.Undef);
if (Truthy(NOAC_659)) {
if (Truthy((nm_1351 is var _t1356 && !Truthy(_t1356) ? _t1356 : GetK(SFX_21, nm_1351)))) {
InvokeK(SFX_21, nm_1351);
}
return default;
}
a_1352 = Call(snd_660, V.Undef);
if (!(Truthy(a_1352))) {
return default;
}
t_1353 = Add(GetC(a_1352, "currentTime", ref _ic[342]), (delay_1350 is var _t1357 && Truthy(_t1357) ? _t1357 : ((V)(0D))));
o_1354 = InvokeC(a_1352, "createOscillator", ref _ic[343]);
g_1355 = InvokeC(a_1352, "createGain", ref _ic[344]);
Set(o_1354, "type", (type_1349 is var _t1358 && Truthy(_t1358) ? _t1358 : ((V)("sine"))));
InvokeC(GetC(o_1354, "frequency", ref _ic[345]), "setValueAtTime", ref _ic[346], f0_1345, t_1353);
InvokeC(GetC(o_1354, "frequency", ref _ic[347]), "exponentialRampToValueAtTime", ref _ic[348], f1_1346, Add(t_1353, dur_1347));
InvokeC(GetC(g_1355, "gain", ref _ic[349]), "setValueAtTime", ref _ic[350], ((V)(0.0001)), t_1353);
InvokeC(GetC(g_1355, "gain", ref _ic[351]), "exponentialRampToValueAtTime", ref _ic[352], vol_1348, Add(t_1353, ((V)(Min(0.06, (ToNum(dur_1347) / 4D))))));
InvokeC(GetC(g_1355, "gain", ref _ic[353]), "setValueAtTime", ref _ic[354], vol_1348, Add(t_1353, ((V)((ToNum(dur_1347) * 0.8)))));
InvokeC(GetC(g_1355, "gain", ref _ic[355]), "exponentialRampToValueAtTime", ref _ic[356], ((V)(0.0001)), Add(t_1353, dur_1347));
InvokeC(o_1354, "connect", ref _ic[357], g_1355);
InvokeC(g_1355, "connect", ref _ic[359], GetC(a_1352, "destination", ref _ic[358]));
InvokeC(o_1354, "start", ref _ic[360], t_1353);
InvokeC(o_1354, "stop", ref _ic[361], Add(Add(t_1353, dur_1347), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_662 = Fn((V _self1359, int _argc1360, V _a1362, V _a1363, V _a1364, V _a1365, V[] _rest1361) => {
V T0_1366 = default;
double DUR_1367 = 0;
V R_1368 = default;
V gB_1369 = default;
V gF_1370 = default;
V done_1371 = default;
V cloud_1372 = default;
V layer_1373 = default;
V far_1374 = default;
V mid_1375 = default;
V near_1376 = default;
if (_self1359.IsNullish) _self1359 = GlobalV;
T0_1366 = tNow_640;
DUR_1367 = 1500D;
R_1368 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1369 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_586);
gF_1370 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
done_1371 = (false ? V.True : V.False);
Set(GetC(scB_586, "style", ref _ic[362]), "display", ((V)("")));
Set(GetC(scF_594, "style", ref _ic[363]), "display", ((V)("")));
Set(gB_1369, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_569, ((V)(40D)))).S("\" height=\"").V(Add(H_570, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())));
cloud_1372 = Fn((V _arrowThis1385, int _argc1377, V s_1383, V o_1384, V _a1381, V _a1382, V[] _rest1378) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1383)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1384).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1373 = Fn((V _arrowThis1398, int _argc1386, V n_1392, V par_1393, V s0_1394, V s1_1395, V[] _rest1387) => {
V L_1399 = default;
V o_1396 = default;
V spd_1397 = default;
o_1396 = (_argc1386 > 4 ? _rest1387[0] : V.Undef);
spd_1397 = (_argc1386 > 5 ? _rest1387[1] : V.Undef);
L_1399 = Arr();
{
double j_1400 = 0;
j_1400 = 0D;
while (true) {
if (!(Lt(((V)(j_1400)), n_1392))) break;
V e_1402 = default;
e_1402 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1393);
Set(e_1402, "innerHTML", Call(cloud_1372, V.Undef, Add(s0_1394, ((V)((ToNum(Call(R_1368, V.Undef)) * (ToNum(s1_1395) - ToNum(s0_1394)))))), o_1396));
InvokeC(L_1399, "push", ref _ic[364], NewObj(4).Put("e", e_1402).Put("x", ((V)(((ToNum(Add(((V)(j_1400)), Call(R_1368, V.Undef))) / ToNum(n_1392)) * ToNum(W_569))))).Put("y", ((V)(((ToNum(Call(R_1368, V.Undef)) * ToNum(Add(H_570, ((V)(300D))))) - 150D)))).Put("spd", ((V)((ToNum(spd_1397) * (0.8 + (ToNum(Call(R_1368, V.Undef)) * 0.4)))))).V);
j_1400++;
}
}
return L_1399;
return default;
}, 6, "", true);
far_1374 = Call(layer_1373, V.Undef, ((V)(9D)), gB_1369, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1375 = Call(layer_1373, V.Undef, ((V)(5D)), gB_1369, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1376 = Call(layer_1373, V.Undef, ((V)(3D)), gF_1370, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_636, "hide", ref _ic[365], (false ? V.True : V.False));
InvokeC(me_636, "yaw", ref _ic[366], ((V)(0D)));
InvokeC(me_636, "depth", ref _ic[367], ((V)(0D)));
InvokeC(me_636, "play", ref _ic[368], ((V)("idle")));
InvokeC(ctx_566, "timer", ref _ic[369], ((V)("")));
Call(beep_661, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1403, int _argc1404, V dt_1410, V t_1411, V _a1408, V _a1409, V[] _rest1405) => {
double u_1412 = 0;
double q_1413 = 0;
double acc_1414 = 0;
V y_1415 = default;
if (_self1403.IsNullish) _self1403 = GlobalV;
u_1412 = ((ToNum(t_1411) - ToNum(T0_1366)) / DUR_1367);
q_1413 = ((ToNum(t_1411) - ToNum(T0_1366)) / 1000D);
acc_1414 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1412 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1374, mid_1375, near_1376), "forEach", ref _ic[377], Fn((V _arrowThis1423, int _argc1416, V L_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
return InvokeC(L_1422, "forEach", ref _ic[376], Fn((V _arrowThis1431, int _argc1424, V c_1430, V _a1427, V _a1428, V _a1429, V[] _rest1425) => {
OpSet(c_1430, "y", 1, ((V)(((ToNum(GetC(c_1430, "spd", ref _ic[370])) * acc_1414) * ToNum(dt_1410)))));
if (LtN(GetC(c_1430, "y", ref _ic[371]), (-220D))) {
Set(c_1430, "y", Add(Add(H_570, ((V)(160D))), ((V)((ToNum(Call(R_1368, V.Undef)) * 120D)))));
Set(c_1430, "x", ((V)((ToNum(Call(R_1368, V.Undef)) * ToNum(W_569)))));
}
InvokeC(GetC(c_1430, "e", ref _ic[374]), "setAttribute", ref _ic[375], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1430, "x", ref _ic[372]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1430, "y", ref _ic[373]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1415 = ((u_1412 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_570) * 0.56))), ((V)((1D - Pow((1D - (u_1412 / 0.18)), 2D))))) : ((V)(((u_1412 > 0.8) ? ((ToNum(H_570) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1412 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_570) * 0.6) + 170D))) : ((ToNum(H_570) * 0.56) + (6D * FdLibm.Sin((q_1413 * 9D))))))));
InvokeC(me_636, "set", ref _ic[380], ((V)((((ToNum(W_569) / 2D) + (10D * FdLibm.Sin((q_1413 * 3D)))) + ((ToNum(InvokeC(G("Math"), "random", ref _ic[378])) - 0.5) * 3D)))), Add(y_1415, ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[379])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_636, "rot", ref _ic[381], ((V)((5D * FdLibm.Sin((q_1413 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_636, "pose", ref _ic[382], NewObj(9).Spread(Call(HUP_645, V.Undef, ((V)(q_1413)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1413 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1413 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1413 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1413 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1412 >= 1D) && !(Truthy(done_1371)))) {
V t0_1432 = default;
V fade_1433 = default;
done_1371 = (true ? V.True : V.False);
t0_1432 = InvokeC(G("performance"), "now", ref _ic[383]);
fade_1433 = Fn((V _arrowThis1440, int _argc1434, V _a1436, V _a1437, V _a1438, V _a1439, V[] _rest1435) => {
double w_1441 = 0;
V t1_1442 = default;
V @out_1443 = default;
w_1441 = ((ToNum(InvokeC(G("performance"), "now", ref _ic[384])) - ToNum(t0_1432)) / 110D);
InvokeC(flash_631, "setAttribute", ref _ic[385], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1441)))));
if ((w_1441 < 1D)) {
return Call(G("requestAnimationFrame"), V.Undef, fade_1433);
}
InvokeC(gB_1369, "remove", ref _ic[386]);
InvokeC(gF_1370, "remove", ref _ic[387]);
InvokeC(me_636, "rot", ref _ic[388], ((V)(0D)));
dive_643 = V.Null;
pool_642 = Call(poolScene_663, V.Undef);
Set(st_646, "phase", ((V)("pool")));
t1_1442 = InvokeC(G("performance"), "now", ref _ic[389]);
@out_1443 = Fn((V _arrowThis1450, int _argc1444, V _a1446, V _a1447, V _a1448, V _a1449, V[] _rest1445) => {
double v_1451 = 0;
v_1451 = (1D - ((ToNum(InvokeC(G("performance"), "now", ref _ic[390])) - ToNum(t1_1442)) / 280D));
InvokeC(flash_631, "setAttribute", ref _ic[391], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1451)))));
if ((v_1451 > 0D)) {
Call(G("requestAnimationFrame"), V.Undef, @out_1443);
}
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, @out_1443);
return default;
}, 0, "", true);
Call(G("requestAnimationFrame"), V.Undef, fade_1433);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_663 = Fn((V _self1452, int _argc1453, V _a1455, V _a1456, V _a1457, V _a1458, V[] _rest1454) => {
V k_1459 = default;
V v_1460 = default;
Tup tr_1461 = default;
double pts_1462 = 0;
double PX_1463 = 0;
double PY_1464 = 0;
double RX_1465 = 0;
double RY_1466 = 0;
double TB_1467 = 0;
double IR_1468 = 0;
double WY_1469 = 0;
double LX_1470 = 0;
V ell_1471 = default;
JsStrBuf b_1472 = null;
V R_1473 = default;
V water_1474 = default;
V duck_1475 = default;
V ballS_1476 = default;
V duckG_1477 = default;
V ballG_1478 = default;
V flood_1479 = default;
double YW_1480 = 0;
V splG_1481 = default;
V wc_1482 = default;
V waterF_1483 = default;
V ringG_1484 = default;
V rings_1485 = default;
V front_1486 = default;
V spillG_1487 = default;
JsStrBuf f_1488 = null;
V spots_1489 = default;
double vr_1490 = 0;
double LV_1491 = 0;
V BIG_1492 = default;
double PLAY_1493 = 0;
V T0p_1494 = default;
V noticeAt_1495 = default;
V fallAt_1496 = default;
V hitAt_1497 = default;
V fx_1498 = default;
V pre_1499 = default;
V BIGs_1500 = default;
V hit_1501 = default;
V WO_1502 = default;
V WB_1503 = default;
V WL_1504 = default;
double km_1505 = 0;
double HSTOP_1506 = 0;
double H1_1507 = 0;
double R1_1508 = 0;
double H2_1509 = 0;
double WC_1510 = 0;
double CV_1511 = 0;
V LENS_1512 = default;
double T2_1513 = 0;
double HOLD_1514 = 0;
double T3_1515 = 0;
double POP_1516 = 0;
V Rq_1517 = default;
V ringL_1518 = default;
V backG_1519 = default;
V colG_1520 = default;
V frontG_1521 = default;
V dropG_1522 = default;
V foam_1523 = default;
V foamPatch_1524 = default;
V srings_1525 = default;
V minis_1526 = default;
V splats_1527 = default;
V drops_1528 = default;
V spawn_1529 = default;
V inPool_1530 = default;
V su_1531 = default;
V land_1532 = default;
V crowns_1533 = default;
V crownUpd_1534 = default;
V colE_1535 = default;
V colC_1536 = default;
V colH_1537 = default;
double headOut_1538 = 0;
V colD_1539 = default;
V colUpd_1540 = default;
V bow_1541 = default;
V splashUpd_1542 = default;
double U0_1543 = 0;
double F0_1544 = 0;
double F1_1545 = 0;
double CR0_1546 = 0;
double CR1_1547 = 0;
double CBR_1548 = 0;
double CH_1549 = 0;
double CD_1550 = 0;
double CTOP_1551 = 0;
V cvId_1552 = default;
V cvG_1553 = default;
V lensG_1554 = default;
V cvClip_1555 = default;
V cvBody_1556 = default;
V cvIn_1557 = default;
V cvLight_1558 = default;
V cvFoam_1559 = default;
V cvEdge_1560 = default;
V cvRim_1561 = default;
V caus_1562 = default;
V bubs_1563 = default;
V strk_1564 = default;
double nB_1565 = 0;
V blg_1566 = default;
V fng_1567 = default;
V hmp_1568 = default;
V fdr_1569 = default;
V cspr_1570 = default;
double nL_1571 = 0;
V eTop_1572 = default;
V lens_1573 = default;
double cvSfx_1574 = 0;
double cvHit_1575 = 0;
V cvB_1576 = default;
V cvUpd_1577 = default;
V plumeP_1578 = default;
V fallP_1579 = default;
V shakeOff_1580 = default;
V laugh_1581 = default;
V shakeG_1582 = default;
V preScene_1583 = default;
V bigScene_1584 = default;
V boom_1585 = default;
if (_self1452.IsNullish) _self1452 = GlobalV;
crownUpd_1534 = Fn((V _self1586, int _argc1587, V c_1593, V w_1594, V _a1591, V _a1592, V[] _rest1588) => {
double up_1595 = 0;
V fall_1596 = default;
double hk_1597 = 0;
double rr_1598 = 0;
double ry_1599 = 0;
double tr_1600 = 0;
V P_1601 = default;
V half_1602 = default;
Tup fr_1603 = default;
if (_self1586.IsNullish) _self1586 = GlobalV;
if ((!(Truthy(GetC(c_1593, "on", ref _ic[392]))) || LtN(w_1594, 0D))) {
InvokeC(GetC(c_1593, "b", ref _ic[393]), "setAttribute", ref _ic[394], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1593, "f", ref _ic[395]), "setAttribute", ref _ic[396], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1593, "hl", ref _ic[397]), "setAttribute", ref _ic[398], ((V)("d")), ((V)("")));
return default;
}
up_1595 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1594) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1596 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1594) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1597 = (up_1595 * (1D - (ToNum(fall_1596) * ToNum(fall_1596))));
rr_1598 = (ToNum(GetC(c_1593, "R", ref _ic[399])) * ((0.45 + (0.55 * up_1595)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1594) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1599 = (rr_1598 * 0.24);
tr_1600 = (2.5 + (3D * km_1505));
P_1601 = FnTup((V _arrowThis1612, int _argc1604, V a_1610, V h_1611, V _a1608, V _a1609, V[] _rest1605) => {
double x_1613 = 0;
double y_1614 = 0;
double f_1615 = 0;
x_1613 = (FdLibm.Cos(ToNum(a_1610)) * rr_1598);
y_1614 = (FdLibm.Sin(ToNum(a_1610)) * ry_1599);
f_1615 = (1D + ((0.2 * ToNum(h_1611)) / Max(1D, ToNum(GetC(c_1593, "H", ref _ic[400])))));
return new Tup(((V)((LX_1470 + (x_1613 * f_1615)))), ((V)(((WY_1469 + (y_1614 * f_1615)) - ToNum(h_1611)))));
return default;
}, 2, "", true);
if ((GeN(w_1594, 0.42) && !(Truthy(GetC(c_1593, "out", ref _ic[401]))))) {
Set(c_1593, "out", ((V)(1D)));
{
double i_1616 = 0;
i_1616 = 0D;
while (true) {
if (!((i_1616 < (2D * ToNum(GetC(c_1593, "n", ref _ic[402])))))) break;
double a_1618 = 0;
Tup p_1619 = default;
a_1618 = ((i_1616 / (2D * ToNum(GetC(c_1593, "n", ref _ic[403])))) * ToNum(TAU_22));
p_1619 = CallT(P_1601, V.Undef, ((V)(a_1618)), ((V)((ToNum(GetC(c_1593, "H", ref _ic[404])) * 0.9))));
Call(spawn_1529, V.Undef, p_1619.Get(0), p_1619.Get(1), ((V)(((FdLibm.Cos(a_1618) * (50D + (140D * km_1505))) * (0.6 + (ToNum(Call(Rq_1517, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1505))) * (0.5 + (ToNum(Call(Rq_1517, V.Undef)) * 0.6))))), ((V)((tr_1600 * 1.1))), ((V)(((WY_1469 + ((FdLibm.Sin(a_1618) * ry_1599) * 1.4)) + 6D))));
i_1616 = (i_1616 + 2D);
}
}
}
if ((hk_1597 < 0.02)) {
InvokeC(GetC(c_1593, "b", ref _ic[405]), "setAttribute", ref _ic[406], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1593, "f", ref _ic[407]), "setAttribute", ref _ic[408], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1593, "hl", ref _ic[409]), "setAttribute", ref _ic[410], ((V)("d")), ((V)("")));
return default;
}
half_1602 = FnTup((V _arrowThis1629, int _argc1620, V a0_1626, V a1_1627, V tips_1628, V _a1625, V[] _rest1621) => {
V N_1630 = default;
V @base_1631 = default;
V top_1632 = default;
JsStrBuf tipd_1633 = null;
JsStrBuf d_1634 = null;
N_1630 = GetC(c_1593, "n", ref _ic[411]);
@base_1631 = Arr();
top_1632 = Arr();
tipd_1633 = JsStrBuf.Local("");
{
double i_1635 = 0;
i_1635 = 0D;
while (true) {
if (!(Le(((V)(i_1635)), N_1630))) break;
V a_1637 = default;
V spike_1638 = default;
double h_1639 = 0;
V p_1640 = default;
a_1637 = Add(a0_1626, ((V)((((ToNum(a1_1627) - ToNum(a0_1626)) * i_1635) / ToNum(N_1630)))));
spike_1638 = (((i_1635 % 2D) == 0D) ? V.True : V.False);
h_1639 = ((ToNum(GetC(c_1593, "H", ref _ic[412])) * hk_1597) * (Truthy(spike_1638) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_1635 * 2.7))), GetC(c_1593, "R", ref _ic[413]))))))) : 0.5));
InvokeC(@base_1631, "push", ref _ic[414], Call(P_1601, V.Undef, a_1637, ((V)(0D))));
p_1640 = Call(P_1601, V.Undef, a_1637, ((V)(h_1639)));
InvokeC(top_1632, "push", ref _ic[415], p_1640);
if (Truthy((spike_1638 is var _t1641 && !Truthy(_t1641) ? _t1641 : tips_1628))) {
tipd_1633.S("M").V(Call(r2_20, V.Undef, Add(GetIdx(p_1640, 0D), ((V)(tr_1600))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetIdx(p_1640, 1D)) - (tr_1600 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1600)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1600)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1600))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1600)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1600)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1600))))).S(" 0");
}
i_1635++;
}
}
d_1634 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_1631, "map", ref _ic[416], Fn((V _arrowThis1649, int _argc1642, V p_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetIdx(p_1648, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_1648, 1D))).End()));
}, 1, "", true)), "join", ref _ic[417], ((V)("L")))).End());
{
V i_1650 = default;
i_1650 = N_1630;
while (true) {
if (!(GeN(i_1650, 0D))) break;
V p_1652 = default;
p_1652 = GetK(top_1632, i_1650);
if (SEq(i_1650, N_1630)) {
d_1634.S("L").V(Call(r2_20, V.Undef, GetIdx(p_1652, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_1652, 1D)));
} else {
V q_1653 = default;
q_1653 = GetK(top_1632, Add(i_1650, ((V)(1D))));
d_1634.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetIdx(p_1652, 0D), GetIdx(q_1653, 0D))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetIdx(p_1652, 1D)), ToNum(GetIdx(q_1653, 1D))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_1652, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_1652, 1D)));
}
PostInc(ref i_1650, -1D);
}
}
return new Tup(((V)(string.Concat(d_1634.Str, "Z", tipd_1633.Str))), top_1632);
return default;
}, 3, "", true);
InvokeC(GetC(c_1593, "b", ref _ic[418]), "setAttribute", ref _ic[419], ((V)("d")), CallT(half_1602, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1597 > 0.5) ? V.True : V.False)).Get(0));
fr_1603 = CallT(half_1602, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1597 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1593, "f", ref _ic[420]), "setAttribute", ref _ic[421], ((V)("d")), fr_1603.Get(0));
InvokeC(GetC(c_1593, "hl", ref _ic[426]), "setAttribute", ref _ic[427], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1603.Get(1), "slice", ref _ic[423], ((V)(2D)), ((V)((-2D)))), "map", ref _ic[424], Fn((V _arrowThis1661, int _argc1654, V p_1660, V _a1657, V _a1658, V _a1659, V[] _rest1655) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetIdx(p_1660, 0D))).S(" ").V(Call(r2_20, V.Undef, Add(GetIdx(p_1660, 1D), ((V)(((ToNum(GetC(c_1593, "H", ref _ic[422])) * hk_1597) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _ic[425], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1540 = Fn((V _self1662, int _argc1663, V w_1669, V _a1666, V _a1667, V _a1668, V[] _rest1664) => {
double up_1670 = 0;
V fall_1671 = default;
double wob_1672 = 0;
double h_1673 = 0;
double wb_1674 = 0;
double wn_1675 = 0;
double rh_1676 = 0;
if (_self1662.IsNullish) _self1662 = GlobalV;
if (((H2_1509 <= 0D) || LtN(w_1669, 0D))) {
return default;
}
up_1670 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1669) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1671 = Call(cl_18, V.Undef, ((V)((((ToNum(w_1669) - HOLD_1514) + T2_1513) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_1672 = ((GtN(w_1669, 0.42) && LtN(w_1669, (HOLD_1514 - T2_1513))) ? (FdLibm.Sin((ToNum(w_1669) * 34D)) * 3D) : 0D);
h_1673 = (((H2_1509 * up_1670) * (1D - (ToNum(fall_1671) * ToNum(fall_1671)))) + wob_1672);
if ((GeN(w_1669, (HOLD_1514 - T2_1513)) && !(NumTruthy(headOut_1538)))) {
double rh_1677 = 0;
headOut_1538 = 1D;
rh_1677 = (WC_1510 * 0.7);
Call(spawn_1529, V.Undef, ((V)(LX_1470)), ((V)(((WY_1469 - H2_1509) + rh_1677))), ((V)(((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1505)))), ((V)(rh_1677)), ((V)((WY_1469 + 4D))));
{
double i_1678 = 0;
i_1678 = 0D;
while (true) {
if (!((i_1678 < (6D + (8D * km_1505))))) break;
Call(spawn_1529, V.Undef, ((V)((LX_1470 + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * WC_1510)))), ((V)(((WY_1469 - H2_1509) + rh_1677))), ((V)(((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * (160D + (200D * km_1505))))), ((V)((-(60D + (ToNum(Call(Rq_1517, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1517, V.Undef)) * 3.5)))), ((V)(((WY_1469 - 10D) + (ToNum(Call(Rq_1517, V.Undef)) * 40D)))));
i_1678++;
}
}
}
if ((h_1673 < 4D)) {
InvokeC(colE_1535, "setAttribute", ref _ic[428], ((V)("d")), ((V)("")));
InvokeC(colC_1536, "setAttribute", ref _ic[429], ((V)("d")), ((V)("")));
InvokeC(colH_1537, "setAttribute", ref _ic[430], ((V)("d")), ((V)("")));
return default;
}
wb_1674 = (WC_1510 * (1.1 + (0.7 * ToNum(fall_1671))));
wn_1675 = ((WC_1510 * 0.56) * (1D - (0.25 * ToNum(fall_1671))));
rh_1676 = (NumTruthy(headOut_1538) ? (wn_1675 * 0.95) : (WC_1510 * 0.7));
InvokeC(colE_1535, "setAttribute", ref _ic[431], ((V)("d")), Call(colD_1539, V.Undef, ((V)(h_1673)), ((V)(wb_1674)), ((V)(wn_1675)), ((V)(rh_1676)), ((V)(0D))));
InvokeC(colC_1536, "setAttribute", ref _ic[432], ((V)("d")), Call(colD_1539, V.Undef, ((V)((h_1673 * 0.92))), ((V)((wb_1674 * 0.4))), ((V)((wn_1675 * 0.38))), ((V)((rh_1676 * 0.42))), ((V)(((-wn_1675) * 0.2)))));
InvokeC(colH_1537, "setAttribute", ref _ic[433], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1470 - (wn_1675 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1469 - (h_1673 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1470 - (wn_1675 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1469 - h_1673) + (rh_1676 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1542 = Fn((V _self1680, int _argc1681, V u_1687, V dt_1688, V _a1685, V _a1686, V[] _rest1682) => {
double w_1689 = 0;
V fo_1690 = default;
double fs_1691 = 0;
if (_self1680.IsNullish) _self1680 = GlobalV;
w_1689 = (ToNum(u_1687) - HSTOP_1506);
su_1531 = u_1687;
fo_1690 = (LtN(u_1687, HSTOP_1506) ? Call(cl_18, V.Undef, ((V)((ToNum(u_1687) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_1691 = (((0.35 + (0.65 * ToNum(fo_1690))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_1689 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1505)));
InvokeC(foam_1523, "setAttribute", ref _ic[434], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1470).S(" ").N((WY_1469 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_1691)))).S(")").End())));
InvokeC(foam_1523, "setAttribute", ref _ic[435], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_1690) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1689 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1524, "setAttribute", ref _ic[436], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1505)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1689 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1524, "setAttribute", ref _ic[437], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1505)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1689 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1524, "setAttribute", ref _ic[438], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1689 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_1689 > 0D) ? 1D : 0D))))));
if ((w_1689 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_646, "fan", ref _ic[439])))) {
double n_1692 = 0;
Set(st_646, "fan", ((V)(1D)));
n_1692 = Round((10D + (40D * km_1505)));
{
double i_1693 = 0;
i_1693 = 0D;
while (true) {
if (!((i_1693 < n_1692))) break;
double a_1695 = 0;
double sp_1696 = 0;
a_1695 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 2.3));
sp_1696 = ((150D + (380D * km_1505)) * (0.4 + (ToNum(Call(Rq_1517, V.Undef)) * 0.8)));
Call(spawn_1529, V.Undef, ((V)((LX_1470 + (FdLibm.Cos(a_1695) * 12D)))), ((V)((WY_1469 - 6D))), ((V)((FdLibm.Cos(a_1695) * sp_1696))), ((V)((FdLibm.Sin(a_1695) * sp_1696))), ((V)((2.5 + (ToNum(Call(Rq_1517, V.Undef)) * (3D + (4D * km_1505)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_1695) * sp_1696)) > 220D) ? ((WY_1469 + 50D) + (ToNum(Call(Rq_1517, V.Undef)) * 90D)) : ((WY_1469 - 12D) + (ToNum(Call(Rq_1517, V.Undef)) * 36D))))));
i_1693++;
}
}
}
InvokeC(crowns_1533, "forEach", ref _ic[442], Fn((V _arrowThis1704, int _argc1697, V c_1703, V _a1700, V _a1701, V _a1702, V[] _rest1698) => {
return Call(crownUpd_1534, V.Undef, c_1703, ((V)(((w_1689 - ToNum(GetC(c_1703, "t0", ref _ic[440]))) * ToNum((GetC(c_1703, "sp", ref _ic[441]) is var _t1705 && Truthy(_t1705) ? _t1705 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1540, V.Undef, ((V)((w_1689 - T2_1513))));
InvokeC(srings_1525, "forEach", ref _ic[454], Fn((V _arrowThis1713, int _argc1706, V r_1712, V _a1709, V _a1710, V _a1711, V[] _rest1707) => {
double q_1714 = 0;
double rr_1715 = 0;
q_1714 = (w_1689 - ToNum(GetC(r_1712, "d0", ref _ic[443])));
if (((q_1714 < 0D) || (GtN(GetC(r_1712, "d0", ref _ic[444]), 0.5) && (H2_1509 <= 0D)))) {
return default;
}
rr_1715 = (14D + ((((RX_1465 - IR_1468) - 24D) * (1D - FdLibm.Exp(((-q_1714) * 2.2)))) * (GtN(GetC(r_1712, "d0", ref _ic[445]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_1712, "e", ref _ic[446]), "setAttribute", ref _ic[447], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_1715))));
InvokeC(GetC(r_1712, "e", ref _ic[448]), "setAttribute", ref _ic[449], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_1715 * 0.2)))));
InvokeC(GetC(r_1712, "e", ref _ic[450]), "setAttribute", ref _ic[451], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_1714 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_1712, "e", ref _ic[452]), "setAttribute", ref _ic[453], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_1714 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k1716 in new JsIter(drops_1528)) {
V q_1717 = default;
q_1717 = _k1716;
double sp_1718 = 0;
double sx_1719 = 0;
if (!(Truthy(GetC(q_1717, "on", ref _ic[455])))) {
continue;
}
OpSet(q_1717, "vy", 0, ((V)((900D * ToNum(dt_1688)))));
OpSet(q_1717, "x", 0, ((V)((ToNum(GetC(q_1717, "vx", ref _ic[456])) * ToNum(dt_1688)))));
OpSet(q_1717, "y", 0, ((V)((ToNum(GetC(q_1717, "vy", ref _ic[457])) * ToNum(dt_1688)))));
if ((GtN(GetC(q_1717, "vy", ref _ic[458]), 0D) && Ge(GetC(q_1717, "y", ref _ic[459]), GetC(q_1717, "ly", ref _ic[460])))) {
Set(q_1717, "on", ((V)(0D)));
Set(GetC(GetC(q_1717, "g", ref _ic[461]), "style", ref _ic[462]), "display", ((V)("none")));
if (!(Truthy(GetC(q_1717, "ns", ref _ic[463])))) {
Call(land_1532, V.Undef, GetC(q_1717, "x", ref _ic[464]), GetC(q_1717, "ly", ref _ic[465]));
}
continue;
}
sp_1718 = Hypot(ToNum(GetC(q_1717, "vx", ref _ic[466])), ToNum(GetC(q_1717, "vy", ref _ic[467])));
sx_1719 = (1D + Min(0.7, (sp_1718 / 1000D)));
InvokeC(GetC(q_1717, "g", ref _ic[472]), "setAttribute", ref _ic[473], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1717, "x", ref _ic[468]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1717, "y", ref _ic[469]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_1717, "vy", ref _ic[470])), ToNum(GetC(q_1717, "vx", ref _ic[471]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_1719)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_1719))))).S(")").End())));
}
}
InvokeC(minis_1526, "forEach", ref _ic[489], Fn((V _arrowThis1727, int _argc1720, V o_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
double q_1728 = 0;
q_1728 = (ToNum(su_1531) - ToNum(GetC(o_1726, "t0", ref _ic[474])));
if ((q_1728 > 0.6)) {
if ((q_1728 < 0.7)) {
InvokeC(GetC(o_1726, "e", ref _ic[475]), "setAttribute", ref _ic[476], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_1726, "e", ref _ic[478]), "setAttribute", ref _ic[479], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1726, "x", ref _ic[477])));
InvokeC(GetC(o_1726, "e", ref _ic[481]), "setAttribute", ref _ic[482], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1726, "y", ref _ic[480])));
InvokeC(GetC(o_1726, "e", ref _ic[483]), "setAttribute", ref _ic[484], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_1728) / 0.6))))));
InvokeC(GetC(o_1726, "e", ref _ic[485]), "setAttribute", ref _ic[486], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_1728) / 0.6)) * 0.28)))));
InvokeC(GetC(o_1726, "e", ref _ic[487]), "setAttribute", ref _ic[488], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_1728 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1527, "forEach", ref _ic[505], Fn((V _arrowThis1736, int _argc1729, V o_1735, V _a1732, V _a1733, V _a1734, V[] _rest1730) => {
double q_1737 = 0;
V g_1738 = default;
q_1737 = (ToNum(su_1531) - ToNum(GetC(o_1735, "t0", ref _ic[490])));
if ((q_1737 > 1.2)) {
if ((q_1737 < 1.3)) {
InvokeC(GetC(o_1735, "e", ref _ic[491]), "setAttribute", ref _ic[492], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_1738 = Call(cl_18, V.Undef, ((V)((q_1737 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_1735, "e", ref _ic[494]), "setAttribute", ref _ic[495], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1735, "x", ref _ic[493])));
InvokeC(GetC(o_1735, "e", ref _ic[497]), "setAttribute", ref _ic[498], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1735, "y", ref _ic[496])));
InvokeC(GetC(o_1735, "e", ref _ic[499]), "setAttribute", ref _ic[500], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_1738))))));
InvokeC(GetC(o_1735, "e", ref _ic[501]), "setAttribute", ref _ic[502], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_1738))))));
InvokeC(GetC(o_1735, "e", ref _ic[503]), "setAttribute", ref _ic[504], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_1737 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1577, V.Undef, ((V)(w_1689)), dt_1688);
if (Truthy(bow_1541)) {
InvokeC(bow_1541, "setAttribute", ref _ic[506], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_1689 - ((CV_1511 >= 1D) ? CD_1550 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1577 = Fn((V _self1739, int _argc1740, V w_1746, V dt_1747, V _a1744, V _a1745, V[] _rest1741) => {
double tau_1748 = 0;
V body_1749 = default;
V edge_1750 = default;
V rim_1751 = default;
if (_self1739.IsNullish) _self1739 = GlobalV;
{
foreach (V _k1752 in new JsIter(lens_1573)) {
V q_1753 = default;
q_1753 = _k1752;
double tau_1754 = 0;
double s_1755 = 0;
double sc_1756 = 0;
tau_1754 = (ToNum(w_1746) - ToNum(GetC(q_1753, "ta", ref _ic[507])));
if ((tau_1754 < 0D)) {
continue;
}
if (Gt(((V)(tau_1754)), GetC(q_1753, "life", ref _ic[508]))) {
if (!(Truthy(GetC(q_1753, "gone", ref _ic[509])))) {
Set(q_1753, "gone", ((V)(1D)));
InvokeC(GetC(q_1753, "g", ref _ic[510]), "setAttribute", ref _ic[511], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_1755 = ((ToNum(GetC(q_1753, "v0", ref _ic[512])) * tau_1754) + (((0.5 * ToNum(GetC(q_1753, "a", ref _ic[513]))) * tau_1754) * tau_1754));
sc_1756 = ((tau_1754 < 0.08) ? (1.25 - ((0.25 * tau_1754) / 0.08)) : 1D);
InvokeC(GetC(q_1753, "g", ref _ic[517]), "setAttribute", ref _ic[518], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_1753, "x", ref _ic[514]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_1754 * 5D))), GetC(q_1753, "ph", ref _ic[515])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_1753, "y0", ref _ic[516]), ((V)(s_1755))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1756)))).S(")").End())));
InvokeC(GetC(q_1753, "g", ref _ic[520]), "setAttribute", ref _ic[521], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_1753, "life", ref _ic[519])) - tau_1754) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_1753, "tr", ref _ic[522]), "setAttribute", ref _ic[523], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_1755, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1511 <= 0D)) {
return default;
}
if ((LtN(w_1746, CR0_1546) || GtN(w_1746, (CD_1550 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1553, "style", ref _ic[524]), "display", ref _ic[525]), "none")) {
Set(GetC(cvG_1553, "style", ref _ic[526]), "display", ((V)("none")));
}
return default;
}
Set(GetC(cvG_1553, "style", ref _ic[527]), "display", ((V)("")));
if (!(NumTruthy(cvSfx_1574))) {
cvSfx_1574 = 1D;
InvokeC(SFX_21, "splash", ref _ic[528]);
}
if (((!(NumTruthy(cvHit_1575)) && GeN(w_1746, CR1_1547)) && (CV_1511 > 0D))) {
cvHit_1575 = 1D;
InvokeC(SFX_21, "splash", ref _ic[529]);
}
tau_1748 = (ToNum(w_1746) - U0_1543);
body_1749 = ((V)(""));
edge_1750 = ((V)(""));
rim_1751 = ((V)(""));
if (LtN(w_1746, F0_1544)) {
V xt_1757 = default;
V xb_1758 = default;
double yT_1759 = 0;
double yB_1760 = 0;
double wb0_1761 = 0;
double wb_1762 = 0;
double wt_1763 = 0;
xt_1757 = Call(cl_18, V.Undef, ((V)((tau_1748 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_1758 = Call(cl_18, V.Undef, ((V)(((tau_1748 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_1759 = (WY_1469 - (((WY_1469 + (0.6 * ToNum(H_570))) * ToNum(xt_1757)) * (1.6 - (0.6 * ToNum(xt_1757)))));
yB_1760 = (WY_1469 - (((WY_1469 + (0.25 * ToNum(H_570))) * ToNum(xb_1758)) * (1.4 - (0.4 * ToNum(xb_1758)))));
wb0_1761 = (((CV_1511 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_1748 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_1762 = (wb0_1761 * (1D - (0.55 * ToNum(xb_1758))));
wt_1763 = (wb0_1761 * (1.15 + (((CV_1511 >= 1D) ? 1.9 : 0.8) * ToNum(xt_1757))));
if ((((yB_1760 + 50D) > 0D) && ((yB_1760 - yT_1759) > 2D))) {
V P_1764 = default;
P_1764 = Call(plumeP_1578, V.Undef, ((V)(yT_1759)), ((V)(yB_1760)), ((V)(wb_1762)), ((V)(wt_1763)), w_1746, (LeN(xb_1758, 0D) ? V.True : V.False));
body_1749 = (edge_1750 = GetIdx(P_1764, 0D));
InvokeC(cvFoam_1559, "setAttribute", ref _ic[530], ((V)("d")), GetIdx(P_1764, 1D));
InvokeC(cvLight_1558, "setAttribute", ref _ic[531], ((V)("d")), GetIdx(Call(plumeP_1578, V.Undef, ((V)((yT_1759 + (0.14 * (yB_1760 - yT_1759))))), ((V)(yB_1760)), ((V)((wb_1762 * 0.5))), ((V)((wt_1763 * 0.58))), Add(w_1746, ((V)(1.7))), (LeN(xb_1758, 0D) ? V.True : V.False)), 0D));
Object_assign(cvB_1576, NewObj(2).Put("bw", ((V)(wt_1763))).Put("top", ((V)(yT_1759))).V);
} else {
InvokeC(cvFoam_1559, "setAttribute", ref _ic[532], ((V)("d")), ((V)("")));
InvokeC(cvLight_1558, "setAttribute", ref _ic[533], ((V)("d")), ((V)("")));
Set(cvB_1576, "top", ((V)((-999D))));
}
} else {
V full_1765 = default;
V q_1766 = default;
V qd_1767 = default;
V yT_1768 = default;
V yB_1769 = default;
V F_1770 = default;
InvokeC(cvFoam_1559, "setAttribute", ref _ic[534], ((V)("d")), ((V)("")));
InvokeC(cvLight_1558, "setAttribute", ref _ic[535], ((V)("d")), ((V)("")));
Set(cvB_1576, "top", ((V)((-999D))));
full_1765 = ((CV_1511 >= 1D) ? V.True : V.False);
q_1766 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1746) - F0_1544) / (F1_1545 - F0_1544)))), ((V)(0D)), ((V)(1D)));
qd_1767 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1746) - CH_1549) / (CD_1550 - CH_1549)))), ((V)(0D)), ((V)(1D)));
yT_1768 = V.Undef;
yB_1769 = V.Undef;
if (Truthy(full_1765)) {
yB_1769 = (LtN(w_1746, F1_1545) ? ((V)(((-70D) + (ToNum(Add(H_570, ((V)(140D)))) * ((0.35 * ToNum(q_1766)) + ((0.65 * ToNum(q_1766)) * ToNum(q_1766))))))) : Add(H_570, ((V)(200D))));
yT_1768 = (LtN(w_1746, CH_1549) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1551)), Add(H_570, ((V)(110D))), ((V)((ToNum(qd_1767) * ToNum(qd_1767))))));
} else {
double hb_1771 = 0;
double ys_1772 = 0;
hb_1771 = (0.75 * ToNum(H_570));
ys_1772 = (0.52 * ToNum(H_570));
yB_1769 = ((V)((LtN(w_1746, CH_1549) ? (((-70D) + ((ys_1772 + 70D) * ((0.35 * ToNum(q_1766)) + ((0.65 * ToNum(q_1766)) * ToNum(q_1766))))) + (GtN(w_1746, F1_1545) ? ((8D * FdLibm.Sin(((ToNum(w_1746) - F1_1545) * 30D))) * FdLibm.Exp(((-(ToNum(w_1746) - F1_1545)) * 12D))) : 0D)) : (ys_1772 + (((((ToNum(H_570) - ys_1772) + hb_1771) + 110D) * ToNum(qd_1767)) * ToNum(qd_1767))))));
yT_1768 = ((V)((ToNum(yB_1769) - hb_1771)));
}
F_1770 = Call(fallP_1579, V.Undef, ((V)((-40D))), Add(W_569, ((V)(40D))), yT_1768, yB_1769, w_1746);
body_1749 = GetC(F_1770, "body", ref _ic[536]);
edge_1750 = Add(GetC(F_1770, "bot", ref _ic[537]), GetC(F_1770, "top", ref _ic[538]));
rim_1751 = Add(GetC(F_1770, "botIn", ref _ic[539]), GetC(F_1770, "topIn", ref _ic[540]));
}
InvokeC(fdr_1569, "forEach", ref _ic[552], Fn((V _arrowThis1780, int _argc1773, V q_1779, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
double ta_1781 = 0;
double y_1782 = 0;
ta_1781 = (ToNum(w_1746) - ToNum(GetC(q_1779, "t0", ref _ic[541])));
if (((ta_1781 < 0D) || GtN(w_1746, (F1_1545 + 0.02)))) {
if (Truthy(GetC(q_1779, "on", ref _ic[542]))) {
Set(q_1779, "on", ((V)(0D)));
Set(GetC(GetC(q_1779, "g", ref _ic[543]), "style", ref _ic[544]), "display", ((V)("none")));
}
return default;
}
y_1782 = (((-20D) + (ToNum(GetC(q_1779, "v", ref _ic[545])) * ta_1781)) + ((700D * ta_1781) * ta_1781));
if (Gt(((V)(y_1782)), Add(H_570, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_1779, "on", ref _ic[546])))) {
Set(q_1779, "on", ((V)(1D)));
Set(GetC(GetC(q_1779, "g", ref _ic[547]), "style", ref _ic[548]), "display", ((V)("")));
}
InvokeC(GetC(q_1779, "g", ref _ic[550]), "setAttribute", ref _ic[551], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1779, "x", ref _ic[549]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1782)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_1781 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1556, "setAttribute", ref _ic[553], ((V)("d")), body_1749);
InvokeC(cvClip_1555, "setAttribute", ref _ic[554], ((V)("d")), body_1749);
InvokeC(cvEdge_1560, "setAttribute", ref _ic[555], ((V)("d")), edge_1750);
InvokeC(cvRim_1561, "setAttribute", ref _ic[556], ((V)("d")), rim_1751);
InvokeC(caus_1562, "forEach", ref _ic[567], Fn((V _arrowThis1790, int _argc1783, V c_1789, V _a1786, V _a1787, V _a1788, V[] _rest1784) => {
OpSet(c_1789, "x", 0, ((V)((ToNum(GetC(c_1789, "vx", ref _ic[557])) * ToNum(dt_1747)))));
if (LtN(GetC(c_1789, "x", ref _ic[558]), (-120D))) {
OpSet(c_1789, "x", 0, Add(W_569, ((V)(240D))));
}
if (Gt(GetC(c_1789, "x", ref _ic[559]), Add(W_569, ((V)(120D))))) {
OpSet(c_1789, "x", 1, Add(W_569, ((V)(240D))));
}
InvokeC(GetC(c_1789, "e", ref _ic[561]), "setAttribute", ref _ic[562], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_1789, "x", ref _ic[560])));
InvokeC(GetC(c_1789, "e", ref _ic[565]), "setAttribute", ref _ic[566], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_1789, "y", ref _ic[563]), ((V)((6D * FdLibm.Sin(((ToNum(w_1746) * 3D) + (ToNum(GetC(c_1789, "x", ref _ic[564])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1563, "forEach", ref _ic[578], Fn((V _arrowThis1798, int _argc1791, V b_1797, V _a1794, V _a1795, V _a1796, V[] _rest1792) => {
OpSet(b_1797, "y", 0, ((V)((ToNum((LtN(w_1746, F1_1545) ? ((V)(700D)) : GetC(b_1797, "vy", ref _ic[568]))) * ToNum(dt_1747)))));
if (LtN(GetC(b_1797, "y", ref _ic[569]), (-20D))) {
OpSet(b_1797, "y", 0, Add(H_570, ((V)(60D))));
}
if (Gt(GetC(b_1797, "y", ref _ic[570]), Add(H_570, ((V)(40D))))) {
OpSet(b_1797, "y", 1, Add(H_570, ((V)(60D))));
}
InvokeC(GetC(b_1797, "e", ref _ic[573]), "setAttribute", ref _ic[574], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_1797, "x", ref _ic[571]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_1746) * 7D))), GetC(b_1797, "ph", ref _ic[572]))))))))));
InvokeC(GetC(b_1797, "e", ref _ic[576]), "setAttribute", ref _ic[577], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_1797, "y", ref _ic[575])));
return default;
}, 1, "", true));
InvokeC(strk_1564, "forEach", ref _ic[591], Fn((V _arrowThis1806, int _argc1799, V s_1805, V _a1802, V _a1803, V _a1804, V[] _rest1800) => {
V fl_1807 = default;
V L_1808 = default;
fl_1807 = (LtN(w_1746, (F1_1545 + 0.08)) ? V.True : V.False);
L_1808 = (Truthy(fl_1807) ? ((V)((ToNum(GetC(s_1805, "l", ref _ic[579])) * 1.8))) : GetC(s_1805, "l", ref _ic[580]));
OpSet(s_1805, "y", 0, ((V)(((Truthy(fl_1807) ? 1100D : (-90D)) * ToNum(dt_1747)))));
if (LtN(GetC(s_1805, "y", ref _ic[581]), ((-ToNum(GetC(s_1805, "l", ref _ic[582]))) * 2D))) {
OpSet(s_1805, "y", 0, Add(H_570, ((V)((ToNum(GetC(s_1805, "l", ref _ic[583])) * 4D)))));
}
if (Gt(GetC(s_1805, "y", ref _ic[584]), Add(H_570, GetC(s_1805, "l", ref _ic[585])))) {
OpSet(s_1805, "y", 1, Add(H_570, ((V)((ToNum(GetC(s_1805, "l", ref _ic[586])) * 4D)))));
}
InvokeC(GetC(s_1805, "e", ref _ic[589]), "setAttribute", ref _ic[590], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_1805, "x", ref _ic[587]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_1805, "y", ref _ic[588]))).S("q").N((Truthy(fl_1807) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_1808) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_1808)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1570, "forEach", ref _ic[615], Fn((V _arrowThis1817, int _argc1809, V q_1815, V i_1816, V _a1813, V _a1814, V[] _rest1810) => {
double tl_1818 = 0;
tl_1818 = ((U0_1543 + 0.03) + ((0.2 * ToNum(i_1816)) / ToNum(GetC(cspr_1570, "length", ref _ic[592]))));
if ((((!(Truthy(GetC(q_1815, "on", ref _ic[593]))) && LtN(w_1746, F0_1544)) && GtN(GetC(cvB_1576, "top", ref _ic[594]), (-10D))) && GeN(w_1746, tl_1818))) {
double x_1819 = 0;
x_1819 = (PX_1463 + ((((ToNum(Call(Rq_1517, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1576, "bw", ref _ic[595]))) * 0.9));
Object_assign(q_1815, NewObj(6).Put("on", ((V)(1D))).Put("t0", w_1746).Put("x", ((V)(x_1819))).Put("y", ((V)((ToNum(GetC(cvB_1576, "top", ref _ic[596])) - 6D)))).Put("vx", ((V)((((x_1819 - PX_1463) * 1.4) + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 90D))))).Put("vy", ((V)((-(200D + (ToNum(Call(Rq_1517, V.Undef)) * 300D)))))).V);
}
if (SEqN(GetC(q_1815, "on", ref _ic[597]), 1D)) {
double g_1820 = 0;
OpSet(q_1815, "vy", 0, ((V)((900D * ToNum(dt_1747)))));
OpSet(q_1815, "x", 0, ((V)((ToNum(GetC(q_1815, "vx", ref _ic[598])) * ToNum(dt_1747)))));
OpSet(q_1815, "y", 0, ((V)((ToNum(GetC(q_1815, "vy", ref _ic[599])) * ToNum(dt_1747)))));
g_1820 = (1D + ((ToNum(w_1746) - ToNum(GetC(q_1815, "t0", ref _ic[600]))) * 2D));
if ((((ToNum(w_1746) - ToNum(GetC(q_1815, "t0", ref _ic[601]))) > 0.7) || Gt(GetC(q_1815, "y", ref _ic[602]), Add(H_570, ((V)(30D)))))) {
Set(q_1815, "on", ((V)(2D)));
InvokeC(GetC(q_1815, "e", ref _ic[603]), "setAttribute", ref _ic[604], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_1815, "e", ref _ic[606]), "setAttribute", ref _ic[607], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_1815, "x", ref _ic[605])));
InvokeC(GetC(q_1815, "e", ref _ic[609]), "setAttribute", ref _ic[610], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_1815, "y", ref _ic[608])));
InvokeC(GetC(q_1815, "e", ref _ic[613]), "setAttribute", ref _ic[614], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1815, "x", ref _ic[611])) * (1D - g_1820)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1815, "y", ref _ic[612])) * (1D - g_1820)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_1820)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1578 = FnTup((V _self1821, int _argc1822, V yT_1828, V yB_1829, V wb_1830, V wt_1831, V[] _rest1823) => {
V P_1834 = default;
V C_1835 = default;
double hg_1836 = 0;
V hw_1837 = default;
V mid_1838 = default;
V N_1839 = default;
JsStrBuf d_1840 = null;
JsStrBuf f_1841 = null;
V w_1832 = default;
V att_1833 = default;
if (_self1821.IsNullish) _self1821 = GlobalV;
w_1832 = (_argc1822 > 4 ? _rest1823[0] : V.Undef);
att_1833 = (_argc1822 > 5 ? _rest1823[1] : V.Undef);
P_1834 = Arr();
C_1835 = Arr();
hg_1836 = Max(1D, (ToNum(yB_1829) - ToNum(yT_1828)));
hw_1837 = Fn((V _arrowThis1849, int _argc1842, V s_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
return Add(Add(wb_1830, ((V)(((ToNum(wt_1831) - ToNum(wb_1830)) * Pow(ToNum(s_1848), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_1848) * 8D) + (ToNum(w_1832) * 13D)))))));
}, 1, "", true);
{
double i_1850 = 0;
i_1850 = 0D;
while (true) {
if (!((i_1850 <= 12D))) break;
double a_1852 = 0;
a_1852 = ((i_1850 / 12D) * System.Math.PI);
InvokeC(P_1834, "push", ref _ic[616], Arr(((V)((PX_1463 + (FdLibm.Cos(a_1852) * ToNum(wb_1830))))), Add(yB_1829, ((V)((FdLibm.Sin(a_1852) * (Truthy(att_1833) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_1850 * 1.7) + (ToNum(w_1832) * 6D)))))))))))));
i_1850++;
}
}
{
double i_1853 = 0;
i_1853 = 1D;
while (true) {
if (!((i_1853 <= 8D))) break;
InvokeC(P_1834, "push", ref _ic[617], Arr(((V)((PX_1463 - ToNum(Call(hw_1837, V.Undef, ((V)((i_1853 / 8D)))))))), ((V)((ToNum(yB_1829) - ((hg_1836 * i_1853) / 8D))))));
i_1853++;
}
}
{
double i_1855 = 0;
i_1855 = 0D;
while (true) {
if (!((i_1855 <= 30D))) break;
double u_1857 = 0;
double lump_1858 = 0;
double pt_1859 = 0;
V p_1860 = default;
u_1857 = (i_1855 / 30D);
lump_1858 = System.Math.Abs(FdLibm.Sin((((u_1857 * System.Math.PI) * 4.5) + (ToNum(w_1832) * 2.2))));
pt_1859 = Pow((1D - lump_1858), 10D);
p_1860 = Arr(((V)((PX_1463 + ((((u_1857 * 2D) - 1D) * ToNum(Call(hw_1837, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_1828) - (12D * FdLibm.Sin((u_1857 * System.Math.PI)))) - (20D * lump_1858)) - (26D * pt_1859)))));
InvokeC(P_1834, "push", ref _ic[618], p_1860);
InvokeC(C_1835, "push", ref _ic[619], p_1860);
i_1855++;
}
}
{
double i_1861 = 0;
i_1861 = 8D;
while (true) {
if (!((i_1861 >= 1D))) break;
InvokeC(P_1834, "push", ref _ic[620], Arr(Add(((V)(PX_1463)), Call(hw_1837, V.Undef, ((V)((i_1861 / 8D))))), ((V)((ToNum(yB_1829) - ((hg_1836 * i_1861) / 8D))))));
i_1861--;
}
}
mid_1838 = Fn((V _arrowThis1871, int _argc1863, V p_1869, V q_1870, V _a1867, V _a1868, V[] _rest1864) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetIdx(p_1869, 0D), GetIdx(q_1870, 0D))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetIdx(p_1869, 1D), GetIdx(q_1870, 1D))) / 2D))))).End()));
}, 2, "", true);
N_1839 = GetC(P_1834, "length", ref _ic[621]);
d_1840 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_1838, V.Undef, GetIdx(P_1834, 0D), GetIdx(P_1834, 1D))).End());
{
double i_1872 = 0;
i_1872 = 1D;
while (true) {
if (!(Le(((V)(i_1872)), N_1839))) break;
V p_1874 = default;
p_1874 = GetIdx(P_1834, (i_1872 % ToNum(N_1839)));
d_1840.S("Q").V(Call(r2_20, V.Undef, GetIdx(p_1874, 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(p_1874, 1D))).S(" ").V(Call(mid_1838, V.Undef, p_1874, GetIdx(P_1834, ((i_1872 + 1D) % ToNum(N_1839)))));
i_1872++;
}
}
f_1841 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetIdx(GetIdx(C_1835, 0D), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(C_1835, 0D), 1D))).End());
{
double i_1875 = 0;
i_1875 = 1D;
while (true) {
if (!((i_1875 < (ToNum(GetC(C_1835, "length", ref _ic[622])) - 1D)))) break;
f_1841.S("Q").V(Call(r2_20, V.Undef, GetIdx(GetIdx(C_1835, i_1875), 0D))).S(" ").V(Call(r2_20, V.Undef, GetIdx(GetIdx(C_1835, i_1875), 1D))).S(" ").V(Call(mid_1838, V.Undef, GetIdx(C_1835, i_1875), GetIdx(C_1835, (i_1875 + 1D))));
i_1875++;
}
}
return new Tup(((V)(string.Concat(d_1840.Str, "Z"))), ((V)(f_1841.Str)));
return default;
}, 6, "plumeP", false);
fallP_1579 = Fn((V _self1877, int _argc1878, V xL_1884, V xR_1885, V yT_1886, V yB_1887, V[] _rest1879) => {
double wd_1889 = 0;
double N_1890 = 0;
V bt_1891 = default;
V tp_1892 = default;
V pl_1893 = default;
V on_1894 = default;
V bo_1895 = default;
V w_1888 = default;
if (_self1877.IsNullish) _self1877 = GlobalV;
w_1888 = (_argc1878 > 4 ? _rest1879[0] : V.Undef);
wd_1889 = (ToNum(xR_1885) - ToNum(xL_1884));
N_1890 = Round((wd_1889 / 3.5));
bt_1891 = Arr();
tp_1892 = Arr();
{
double i_1896 = 0;
i_1896 = 0D;
while (true) {
if (!((i_1896 <= N_1890))) break;
double u_1898 = 0;
V x_1899 = default;
double b_1900 = 0;
double f_1901 = 0;
double hu_1902 = 0;
u_1898 = (i_1896 / N_1890);
x_1899 = Add(xL_1884, ((V)((wd_1889 * u_1898))));
b_1900 = 0D;
f_1901 = 0D;
hu_1902 = 0D;
{
foreach (V _k1903 in new JsIter(blg_1566)) {
V q_1904 = default;
q_1904 = _k1903;
double d_1905 = 0;
d_1905 = ((u_1898 - ToNum(GetC(q_1904, "u", ref _ic[623]))) / ToNum(GetC(q_1904, "r", ref _ic[624])));
if (((d_1905 * d_1905) < 1D)) {
b_1900 = Max(b_1900, (ToNum(GetC(q_1904, "A", ref _ic[625])) * System.Math.Sqrt((1D - (d_1905 * d_1905)))));
}
}
}
{
foreach (V _k1906 in new JsIter(fng_1567)) {
V q_1907 = default;
q_1907 = _k1906;
double d_1908 = 0;
d_1908 = (((u_1898 - ToNum(GetC(q_1907, "u", ref _ic[626]))) * wd_1889) / ToNum(GetC(q_1907, "w", ref _ic[627])));
if (((d_1908 * d_1908) < 1D)) {
f_1901 = Max(f_1901, ((ToNum(GetC(q_1907, "L", ref _ic[628])) - ToNum(GetC(q_1907, "w", ref _ic[629]))) + (ToNum(GetC(q_1907, "w", ref _ic[630])) * System.Math.Sqrt((1D - (d_1908 * d_1908))))));
}
}
}
{
foreach (V _k1909 in new JsIter(hmp_1568)) {
V q_1910 = default;
q_1910 = _k1909;
double d_1911 = 0;
d_1911 = ((u_1898 - ToNum(GetC(q_1910, "u", ref _ic[631]))) / ToNum(GetC(q_1910, "r", ref _ic[632])));
if (((d_1911 * d_1911) < 1D)) {
hu_1902 = Max(hu_1902, (ToNum(GetC(q_1910, "A", ref _ic[633])) * System.Math.Sqrt((1D - (d_1911 * d_1911)))));
}
}
}
InvokeC(bt_1891, "push", ref _ic[634], Arr(x_1899, Add(Add(yB_1887, ((V)(Max(b_1900, f_1901)))), ((V)((3D * FdLibm.Sin(((u_1898 * 23D) + (ToNum(w_1888) * 9D)))))))));
InvokeC(tp_1892, "push", ref _ic[635], Arr(x_1899, ((V)(((ToNum(yT_1886) - hu_1902) + (3D * FdLibm.Sin(((u_1898 * 17D) - (ToNum(w_1888) * 6D)))))))));
i_1896++;
}
}
pl_1893 = Fn((V _arrowThis1920, int _argc1912, V a_1918, V dy_1919, V _a1916, V _a1917, V[] _rest1913) => {
return InvokeC(InvokeC(a_1918, "map", ref _ic[636], Fn((V _arrowThis1929, int _argc1921, V p_1927, V i_1928, V _a1925, V _a1926, V[] _rest1922) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_1928) ? "L" : "M")).V(Call(r2_20, V.Undef, GetIdx(p_1927, 0D))).S(" ").V(Call(r2_20, V.Undef, Add(GetIdx(p_1927, 1D), dy_1919))).End()));
}, 2, "", true)), "join", ref _ic[637], ((V)("")));
}, 2, "", true);
on_1894 = (GtN(yT_1886, (-60D)) ? V.True : V.False);
bo_1895 = (Lt(yB_1887, Add(H_570, ((V)(120D)))) ? V.True : V.False);
return NewObj(5).Put("body", ((V)(JsStrBuf.Begin().V(Add(Call(pl_1893, V.Undef, bt_1891, ((V)(0D))), InvokeC(Call(pl_1893, V.Undef, InvokeC(InvokeC(tp_1892, "slice", ref _ic[638]), "reverse", ref _ic[639]), ((V)(0D))), "replace", ref _ic[640], ((V)("M")), ((V)("L"))))).S("Z").End()))).Put("bot", (Truthy(bo_1895) ? Call(pl_1893, V.Undef, bt_1891, ((V)(0D))) : ((V)("")))).Put("top", (Truthy(on_1894) ? Call(pl_1893, V.Undef, tp_1892, ((V)(0D))) : ((V)("")))).Put("botIn", (Truthy(bo_1895) ? Call(pl_1893, V.Undef, bt_1891, ((V)((-9D)))) : ((V)("")))).Put("topIn", (Truthy(on_1894) ? Call(pl_1893, V.Undef, tp_1892, ((V)(9D))) : ((V)("")))).V;
return default;
}, 5, "fallP", false);
preScene_1583 = Fn((V _self1930, int _argc1931, V LV_1937, V _a1934, V _a1935, V _a1936, V[] _rest1932) => {
V G_1938 = default;
V BG_1939 = default;
V shad_1940 = default;
V fl_1941 = default;
V fr2_1942 = default;
V pins_1943 = default;
V bEl_1944 = default;
V bR_1945 = default;
V hand_1946 = default;
V ball_1947 = default;
double tossN_1948 = 0;
double s1_1949 = 0;
V committed_1950 = default;
V mk_1951 = default;
V notes_1952 = default;
double noteN_1953 = 0;
double noteT_1954 = 0;
double splT_1955 = 0;
V eo_1956 = default;
if (_self1930.IsNullish) _self1930 = GlobalV;
G_1938 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
BG_1939 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_594, "insertBefore", ref _ic[642], BG_1939, GetC(scF_594, "firstChild", ref _ic[641]));
shad_1940 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", ((V)(LX_1470))).Put("cy", ((V)((WY_1469 - 7D)))).Put("rx", ((V)(2D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#0b3a78"))).Put("opacity", ((V)(0D))).V, scB_586);
fl_1941 = InvokeC(friends_641, "find", ref _ic[645], Fn((V _arrowThis1964, int _argc1957, V f_1963, V _a1960, V _a1961, V _a1962, V[] _rest1958) => {
return ((!(Truthy(GetC(f_1963, "in", ref _ic[643]))) && LtN(GetC(f_1963, "side", ref _ic[644]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_1942 = InvokeC(friends_641, "find", ref _ic[648], Fn((V _arrowThis1972, int _argc1965, V f_1971, V _a1968, V _a1969, V _a1970, V[] _rest1966) => {
return ((!(Truthy(GetC(f_1971, "in", ref _ic[646]))) && GtN(GetC(f_1971, "side", ref _ic[647]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_1943 = InvokeC(friends_641, "filter", ref _ic[650], Fn((V _arrowThis1980, int _argc1973, V f_1979, V _a1976, V _a1977, V _a1978, V[] _rest1974) => {
return GetC(f_1979, "in", ref _ic[649]);
}, 1, "", true));
bEl_1944 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_1939);
Set(bEl_1944, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")));
bR_1945 = InvokeC(bEl_1944, "querySelector", ref _ic[651], ((V)(".ygsBr")));
hand_1946 = FnTup((V _arrowThis1988, int _argc1981, V f_1987, V _a1984, V _a1985, V _a1986, V[] _rest1982) => {
return new Tup(((V)((ToNum(Add(GetC(f_1987, "x", ref _ic[652]), (GetC(f_1987, "rdx", ref _ic[653]) is var _t1989 && Truthy(_t1989) ? _t1989 : ((V)(0D))))) - (4D * ToNum(GetC(f_1987, "side", ref _ic[654])))))), ((V)((ToNum(GetC(f_1987, "y", ref _ic[655])) - 116D))));
}, 1, "", true);
ball_1947 = NewObj(10).Put("st", ((V)("held"))).Put("by", fl_1941).Put("t0", ((V)(0D))).Put("from", fl_1941).Put("to", fr2_1942).Put("x", ((V)(0D))).Put("y", ((V)(0D))).Put("vx", ((V)(0D))).Put("vy", ((V)(0D))).Put("gy", ((V)(0D))).V;
tossN_1948 = 0D;
s1_1949 = 0D;
committed_1950 = (false ? V.True : V.False);
mk_1951 = Fn((V _arrowThis1998, int _argc1990, V txt_1996, V col_1997, V _a1994, V _a1995, V[] _rest1991) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_1997).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_1996).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_641, "forEach", ref _ic[659], Fn((V _arrowThis2006, int _argc1999, V fr_2005, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
Set(fr_2005, "rdx", ((V)(0D)));
Set(fr_2005, "yw", ((V)((Truthy(GetC(fr_2005, "in", ref _ic[657])) ? 0D : (LtN(GetC(fr_2005, "side", ref _ic[656]), 0D) ? 22D : (-22D))))));
Set(fr_2005, "mk", Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0D))).V, G_1938));
Set(GetC(fr_2005, "mk", ref _ic[658]), "innerHTML", (SEqN(LV_1937, 2D) ? Call(mk_1951, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_1937, 1D) ? Call(mk_1951, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))));
Set(fr_2005, "sw", Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("d", ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z"))).Put("fill", ((V)("#bfe8ff"))).Put("stroke", ((V)("#2a86e6"))).Put("stroke-width", ((V)(1.4))).Put("opacity", ((V)(0D))).V, G_1938));
return default;
}, 1, "", true));
notes_1952 = Arr();
{
double j_2007 = 0;
j_2007 = 0D;
while (true) {
if (!((j_2007 < 4D))) break;
V e_2009 = default;
e_2009 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0D))).V, G_1938);
Set(e_2009, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")));
InvokeC(notes_1952, "push", ref _ic[660], NewObj(4).Put("e", e_2009).Put("t0", ((V)((-9D)))).Put("x", ((V)(0D))).Put("y", ((V)(0D))).V);
j_2007++;
}
}
noteN_1953 = 0D;
noteT_1954 = 0D;
splT_1955 = 0D;
eo_1956 = Fn((V _arrowThis2017, int _argc2010, V x_2016, V _a2013, V _a2014, V _a2015, V[] _rest2011) => {
return ((V)((1D - ((1D - ToNum(x_2016)) * (1D - ToNum(x_2016))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2018, int _argc2019, V t_2025, V dt_2026, V hit_2027, V _a2024, V[] _rest2020) => {
double ts_2028 = 0;
double tn_2029 = 0;
double fs_2030 = 0;
if (_self2018.IsNullish) _self2018 = GlobalV;
ts_2028 = ((ToNum(t_2025) - ToNum(T0p_1494)) / 1000D);
tn_2029 = ((ToNum(t_2025) - ToNum(noticeAt_1495)) / 1000D);
if (SEqS(GetC(ball_1947, "st", ref _ic[661]), "held")) {
Tup h_2031 = default;
h_2031 = CallT(hand_1946, V.Undef, GetC(ball_1947, "by", ref _ic[662]));
Set(ball_1947, "x", h_2031.Get(0));
Set(ball_1947, "y", Add(h_2031.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2028 * 8D)))))));
if ((((ts_2028 >= (0.2 + (tossN_1948 * 0.95))) && Lt(t_2025, noticeAt_1495)) && !(Truthy(hit_2027)))) {
Set(ball_1947, "st", ((V)("fly")));
Set(ball_1947, "t0", t_2025);
Set(ball_1947, "from", GetC(ball_1947, "by", ref _ic[663]));
Set(ball_1947, "to", (SEq(GetC(ball_1947, "by", ref _ic[664]), fl_1941) ? fr2_1942 : fl_1941));
tossN_1948++;
InvokeC(SFX_21, "tap", ref _ic[665]);
}
if (Truthy((hit_2027 is var _t2032 && Truthy(_t2032) ? _t2032 : ((GtN(LV_1937, 0D) && (tn_2029 > 0.05)) ? V.True : V.False)))) {
Set(ball_1947, "st", ((V)("fall")));
Set(ball_1947, "vx", ((V)(((-ToNum(GetC(GetC(ball_1947, "by", ref _ic[666]), "side", ref _ic[667]))) * 70D))));
Set(ball_1947, "vy", ((V)((-120D))));
Set(ball_1947, "gy", Add(GetC(GetC(ball_1947, "by", ref _ic[668]), "y", ref _ic[669]), ((V)(6D))));
}
} else {
if (SEqS(GetC(ball_1947, "st", ref _ic[670]), "fly")) {
double a_2033 = 0;
Tup A_2034 = default;
Tup B_2035 = default;
a_2033 = ((ToNum(t_2025) - ToNum(GetC(ball_1947, "t0", ref _ic[671]))) / 800D);
A_2034 = CallT(hand_1946, V.Undef, GetC(ball_1947, "from", ref _ic[672]));
B_2035 = CallT(hand_1946, V.Undef, GetC(ball_1947, "to", ref _ic[673]));
if ((a_2033 < 1D)) {
Set(ball_1947, "x", Call(lerp_19, V.Undef, A_2034.Get(0), B_2035.Get(0), ((V)(a_2033))));
Set(ball_1947, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2034.Get(1), B_2035.Get(1), ((V)(a_2033)))) - ((500D * a_2033) * (1D - a_2033))))));
} else {
if ((Lt(t_2025, Add(noticeAt_1495, ((V)(150D)))) || SEqN(LV_1937, 0D))) {
Set(ball_1947, "st", ((V)("held")));
Set(ball_1947, "by", GetC(ball_1947, "to", ref _ic[674]));
InvokeC(SFX_21, "tap", ref _ic[675]);
} else {
Set(ball_1947, "st", ((V)("fall")));
Set(ball_1947, "x", B_2035.Get(0));
Set(ball_1947, "y", B_2035.Get(1));
Set(ball_1947, "vx", ((V)((((ToNum(B_2035.Get(0)) - ToNum(A_2034.Get(0))) / 0.8) * 0.45))));
Set(ball_1947, "vy", ((V)(620D)));
Set(ball_1947, "gy", Add(GetC(GetC(ball_1947, "to", ref _ic[676]), "y", ref _ic[677]), ((V)(6D))));
}
}
} else {
if (SEqS(GetC(ball_1947, "st", ref _ic[678]), "fall")) {
OpSet(ball_1947, "vy", 0, ((V)((900D * ToNum(dt_2026)))));
OpSet(ball_1947, "x", 0, ((V)((ToNum(GetC(ball_1947, "vx", ref _ic[679])) * ToNum(dt_2026)))));
OpSet(ball_1947, "y", 0, ((V)((ToNum(GetC(ball_1947, "vy", ref _ic[680])) * ToNum(dt_2026)))));
if (Gt(GetC(ball_1947, "y", ref _ic[681]), GetC(ball_1947, "gy", ref _ic[682]))) {
Set(ball_1947, "y", GetC(ball_1947, "gy", ref _ic[683]));
if (GtN(GetC(ball_1947, "vy", ref _ic[684]), 140D)) {
OpSet(ball_1947, "vy", 2, ((V)((-0.42))));
OpSet(ball_1947, "vx", 2, ((V)(0.7)));
InvokeC(SFX_21, "tap", ref _ic[685]);
} else {
Set(ball_1947, "vy", ((V)(0D)));
OpSet(ball_1947, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2026)) * 3D)))));
}
}
}
}
}
InvokeC(bEl_1944, "setAttribute", ref _ic[688], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_1947, "x", ref _ic[686]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_1947, "y", ref _ic[687]))).S(")").End())));
InvokeC(bR_1945, "setAttribute", ref _ic[691], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_1947, "st", ref _ic[690]), "held") ? 0D : ((ts_2028 * 400D) + (ToNum(GetC(ball_1947, "x", ref _ic[689])) * 0.8))))))).S(")").End())));
noteT_1954 = (noteT_1954 - ToNum(dt_2026));
if (((!(Truthy(hit_2027)) && ((tn_2029 < 0D) || SEqN(LV_1937, 0D))) && (noteT_1954 <= 0D))) {
V f_2036 = default;
V n_2037 = default;
noteT_1954 = 0.42;
f_2036 = GetIdx(friends_641, (noteN_1953 % ToNum(GetC(friends_641, "length", ref _ic[692]))));
n_2037 = GetIdx(notes_1952, (noteN_1953 % 4D));
noteN_1953++;
Object_assign(n_2037, NewObj(3).Put("t0", ((V)(ts_2028))).Put("x", Add(Add(GetC(f_2036, "x", ref _ic[693]), (GetC(f_2036, "rdx", ref _ic[694]) is var _t2038 && Truthy(_t2038) ? _t2038 : ((V)(0D)))), ((V)(((ToNum(InvokeC(G("Math"), "random", ref _ic[695])) - 0.5) * 50D))))).Put("y", ((V)((ToNum(GetC(f_2036, "y", ref _ic[696])) - (Truthy(GetC(f_2036, "in", ref _ic[697])) ? 100D : 140D))))).V);
}
InvokeC(notes_1952, "forEach", ref _ic[707], Fn((V _arrowThis2046, int _argc2039, V n_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
double a_2047 = 0;
a_2047 = ((ts_2028 - ToNum(GetC(n_2045, "t0", ref _ic[698]))) / 1D);
if (Truthy(((((a_2047 < 0D) || (a_2047 > 1D)) ? V.True : V.False) is var _t2048 && Truthy(_t2048) ? _t2048 : hit_2027))) {
InvokeC(GetC(n_2045, "e", ref _ic[699]), "setAttribute", ref _ic[700], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2045, "e", ref _ic[701]), "setAttribute", ref _ic[702], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2047 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2045, "e", ref _ic[705]), "setAttribute", ref _ic[706], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2045, "x", ref _ic[703]), ((V)((8D * FdLibm.Sin((a_2047 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2045, "y", ref _ic[704])) - (40D * a_2047)))))).S(")").End())));
return default;
}, 1, "", true));
splT_1955 = (splT_1955 - ToNum(dt_2026));
if ((!(Truthy(hit_2027)) && (splT_1955 <= 0D))) {
splT_1955 = (((tn_2029 > 0D) && SEqN(LV_1937, 2D)) ? 0.12 : 0.28);
Invoke(ctx_566, "burst", Add(GetC(GetIdx(pins_1943, System.Math.Floor((ToNum(InvokeC(G("Math"), "random", ref _ic[708])) * ToNum(GetC(pins_1943, "length", ref _ic[709]))))), "x", ref _ic[710]), ((V)((LtN(InvokeC(G("Math"), "random", ref _ic[711]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1469 - 2D))), ((V)("drop")), ((V)((((tn_2029 > 0D) && SEqN(LV_1937, 2D)) ? 3D : 2D))), NewObj(4).Put("v", ((V)((((tn_2029 > 0D) && SEqN(LV_1937, 2D)) ? 200D : 120D)))).Put("spread", ((V)(1.1))).Put("life", ((V)(0.6))).Put("g", ((V)(500D))).V);
}
if ((!(NumTruthy(s1_1949)) && Ge(t_2025, noticeAt_1495))) {
double d_2049 = 0;
s1_1949 = 1D;
d_2049 = ((ToNum(hitAt_1497) - ToNum(noticeAt_1495)) / 1000D);
if (SEqN(LV_1937, 0D)) {
Call(beep_661, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2049)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_661, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_1937, 1D)) {
Call(beep_661, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2049)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_661, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_661, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_661, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2049)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _ic[712], Fn((V _arrowThis2057, int _argc2050, V j_2056, V _a2053, V _a2054, V _a2055, V[] _rest2051) => {
Call(beep_661, V.Undef, ((V)((520D + (ToNum(j_2056) * 60D)))), ((V)((1150D + (ToNum(j_2056) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2056) * 0.11)))));
Call(beep_661, V.Undef, ((V)((560D + (ToNum(j_2056) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2056) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2030 = (Truthy(hit_2027) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2025) - ToNum(noticeAt_1495)) / (ToNum(hitAt_1497) - ToNum(noticeAt_1495))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_1940, "setAttribute", ref _ic[713], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2030))))));
InvokeC(shad_1940, "setAttribute", ref _ic[714], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2030))))));
InvokeC(shad_1940, "setAttribute", ref _ic[715], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2030)))));
InvokeC(friends_641, "forEach", ref _ic[733], Fn((V _arrowThis2066, int _argc2058, V fr_2064, V i_2065, V _a2062, V _a2063, V[] _rest2059) => {
V show_2067 = default;
V x_2068 = default;
double top_2069 = 0;
show_2067 = (((!(Truthy(hit_2027)) && (tn_2029 > 0.08)) && GtN(LV_1937, 0D)) ? V.True : V.False);
x_2068 = Add(GetC(fr_2064, "x", ref _ic[716]), (GetC(fr_2064, "rdx", ref _ic[717]) is var _t2070 && Truthy(_t2070) ? _t2070 : ((V)(0D))));
top_2069 = (ToNum(GetC(fr_2064, "y", ref _ic[718])) - (Truthy(GetC(fr_2064, "in", ref _ic[719])) ? 112D : 150D));
if (Truthy(show_2067)) {
V a_2071 = default;
double sc_2072 = 0;
double jx_2073 = 0;
double P_2074 = 0;
double ph_2075 = 0;
double sx_2076 = 0;
double @out_2077 = 0;
a_2071 = Call(cl_18, V.Undef, ((V)(((tn_2029 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2072 = ((LtN(a_2071, 1D) ? (0.4 + (0.9 * H2078(ToNum(a_2071)))) : 1D) * (SEqN(LV_1937, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2028 * 30D))), i_2065))))) : 1D));
jx_2073 = (SEqN(LV_1937, 2D) ? (3D * FdLibm.Sin(((ts_2028 * 41D) + (ToNum(i_2065) * 2D)))) : 0D);
InvokeC(GetC(fr_2064, "mk", ref _ic[720]), "setAttribute", ref _ic[721], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2064, "mk", ref _ic[722]), "setAttribute", ref _ic[723], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2068, ((V)(jx_2073))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2069 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2028 * 6D))), i_2065)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2072)))).S(")").End())));
P_2074 = (SEqN(LV_1937, 2D) ? 0.42 : 0.9);
ph_2075 = (((ts_2028 + (ToNum(i_2065) * 0.31)) % P_2074) / P_2074);
sx_2076 = ((Truthy(GetC(fr_2064, "in", ref _ic[724])) ? 26D : 34D) * (NumTruthy((ToNum(i_2065) % 2D)) ? 1D : (-1D)));
@out_2077 = (SEqN(LV_1937, 2D) ? (26D * ph_2075) : (4D * ph_2075));
InvokeC(GetC(fr_2064, "sw", ref _ic[725]), "setAttribute", ref _ic[726], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2075 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2064, "sw", ref _ic[727]), "setAttribute", ref _ic[728], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2068, ((V)(sx_2076))), ((V)((Sign(sx_2076) * @out_2077)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2069 + 48D) + (SEqN(LV_1937, 2D) ? (((-10D) * FdLibm.Sin((ph_2075 * System.Math.PI))) + (18D * ph_2075)) : (16D * ph_2075))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_1937, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2064, "mk", ref _ic[729]), "setAttribute", ref _ic[730], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2064, "sw", ref _ic[731]), "setAttribute", ref _ic[732], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2079, int _argc2080, V _a2082, V _a2083, V _a2084, V _a2085, V[] _rest2081) => {
if (_self2079.IsNullish) _self2079 = GlobalV;
committed_1950 = (true ? V.True : V.False);
InvokeC(friends_641, "forEach", ref _ic[740], Fn((V _arrowThis2093, int _argc2086, V fr_2092, V _a2089, V _a2090, V _a2091, V[] _rest2087) => {
if (!(Truthy(GetC(fr_2092, "in", ref _ic[734])))) {
OpSet(fr_2092, "x", 0, (GetC(fr_2092, "rdx", ref _ic[735]) is var _t2094 && Truthy(_t2094) ? _t2094 : ((V)(0D))));
}
Set(fr_2092, "rdx", ((V)(0D)));
InvokeC(GetC(fr_2092, "c", ref _ic[738]), "yaw", ref _ic[739], ((V)((Truthy(GetC(fr_2092, "in", ref _ic[737])) ? 0D : (LtN(GetC(fr_2092, "side", ref _ic[736]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2095, int _argc2096, V fr_2102, V i_2103, V t_2104, V dt_2105, V[] _rest2097) => {
V w_2106 = default;
double ts_2107 = 0;
double ph_2108 = 0;
V sd_2109 = default;
double tn_2110 = 0;
V nw_2111 = default;
V falling_2112 = default;
V meYn_2113 = default;
V lookX_2114 = default;
V lookY_2115 = default;
Tup bl_2116 = default;
V holds_2117 = default;
V catching_2118 = default;
V Ep_2119 = default;
V Er_2120 = default;
double dx_2121 = 0;
double dy_2122 = 0;
double rot_2123 = 0;
V E_2124 = default;
if (_self2095.IsNullish) _self2095 = GlobalV;
w_2106 = (LtN(k_1459, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2104) - (ToNum(hitAt_1497) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2104) - ToNum(hitAt_1497)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2106, 1D)) {
return V.Null;
}
ts_2107 = ((ToNum(t_2104) - ToNum(T0p_1494)) / 1000D);
ph_2108 = (ToNum(i_2103) * 1.7);
sd_2109 = GetC(fr_2102, "side", ref _ic[741]);
tn_2110 = ((ToNum(t_2104) - ToNum(noticeAt_1495)) / 1000D);
nw_2111 = Call(cl_18, V.Undef, ((V)((tn_2110 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2112 = (Ge(t_2104, fallAt_1496) ? V.True : V.False);
meYn_2113 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1469 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2104) - ToNum(fallAt_1496)) / (ToNum(hitAt_1497) - ToNum(fallAt_1496))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2114 = Call(cl_18, V.Undef, ((V)(((LX_1470 - ToNum(GetC(fr_2102, "x", ref _ic[742]))) / 260D))), ((V)((-1D))), ((V)(1D)));
lookY_2115 = (Truthy(falling_2112) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2113) - (ToNum(GetC(fr_2102, "y", ref _ic[743])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
bl_2116 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_1947, "x", ref _ic[744])) - ToNum(GetC(fr_2102, "x", ref _ic[745]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_1947, "y", ref _ic[746])) - (ToNum(GetC(fr_2102, "y", ref _ic[747])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2117 = ((SEqS(GetC(ball_1947, "st", ref _ic[748]), "held") && SEq(GetC(ball_1947, "by", ref _ic[749]), fr_2102)) ? V.True : V.False);
catching_2118 = (((SEqS(GetC(ball_1947, "st", ref _ic[750]), "fly") && SEq(GetC(ball_1947, "to", ref _ic[751]), fr_2102)) && ((ToNum(t_2104) - ToNum(GetC(ball_1947, "t0", ref _ic[752]))) > 480D)) ? V.True : V.False);
Ep_2119 = V.Undef;
Er_2120 = V.Undef;
dx_2121 = 0D;
dy_2122 = 0D;
rot_2123 = 0D;
if (Truthy(GetC(fr_2102, "in", ref _ic[753]))) {
Ep_2119 = NewObj(10).Put("sit", ((V)(1D))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.6))).Put("armL", ((V)((95D + (55D * FdLibm.Sin(((ts_2107 * 9D) + ph_2108))))))).Put("armR", ((V)((95D - (55D * FdLibm.Sin(((ts_2107 * 9D) + ph_2108))))))).Put("lean", ((V)((5D * FdLibm.Sin(((ts_2107 * 5D) + ph_2108)))))).Put("sq", ((V)((0.05 * FdLibm.Sin((ts_2107 * 9D)))))).Put("lx", bl_2116.Get(0)).Put("ly", bl_2116.Get(1)).V;
} else {
V up_2125 = default;
double hp_2126 = 0;
up_2125 = (holds_2117 is var _t2127 && Truthy(_t2127) ? _t2127 : catching_2118);
hp_2126 = System.Math.Abs(FdLibm.Sin(((ts_2107 * 6D) + ph_2108)));
Ep_2119 = NewObj(9).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.45))).Put("lift", ((V)((5D * hp_2126)))).Put("sq", ((V)(((-0.04) * hp_2126)))).Put("armL", ((V)((Truthy(up_2125) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2107 * 5D) + ph_2108)))))))).Put("armR", ((V)((Truthy(up_2125) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2107 * 5D) + ph_2108)))))))).Put("lx", bl_2116.Get(0)).Put("ly", bl_2116.Get(1)).V;
}
if (SEqN(LV_1937, 0D)) {
Er_2120 = NewObj(10).Put("hap", ((V)(0.8))).Put("smile", ((V)(1D))).Put("open", ((V)(0.35))).Put("blush", ((V)(0.4))).Put("lx", lookX_2114).Put("ly", lookY_2115).Put("sit", ((V)((Truthy(GetC(fr_2102, "in", ref _ic[754])) ? 1D : 0D)))).Put("lift", ((V)((Truthy(GetC(fr_2102, "in", ref _ic[755])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2107 * 7D) + ph_2108)))))))).Put("armL", ((V)((Truthy(holds_2117) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2107 * 13D) + ph_2108)))))))).Put("armR", ((V)((Truthy(holds_2117) ? 172D : (Truthy(GetC(fr_2102, "in", ref _ic[756])) ? (165D - (22D * FdLibm.Sin(((ts_2107 * 13D) + ph_2108)))) : 118D))))).V;
} else {
if (SEqN(LV_1937, 1D)) {
double tr_2128 = 0;
tr_2128 = FdLibm.Sin(((ts_2107 * 46D) + ph_2108));
Er_2120 = NewObj(11).Put("wide", ((V)(0.75))).Put("open", ((V)(0.55))).Put("frown", ((V)(0.7))).Put("lx", lookX_2114).Put("ly", lookY_2115).Put("sit", ((V)((Truthy(GetC(fr_2102, "in", ref _ic[757])) ? 1D : 0D)))).Put("armL", ((V)(150D))).Put("armR", ((V)(150D))).Put("sq", ((V)(0.1))).Put("htilt", ((V)((3.5 * tr_2128)))).Put("lean", ((V)(((Truthy(GetC(fr_2102, "in", ref _ic[758])) ? 0D : (7D * ToNum(sd_2109))) + (1.5 * tr_2128))))).V;
if (!(Truthy(GetC(fr_2102, "in", ref _ic[759])))) {
dx_2121 = ((ToNum(sd_2109) * 20D) * H2078(ToNum(Call(cl_18, V.Undef, ((V)((tn_2110 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2122 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2110 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2129 = 0;
double jp_2130 = 0;
V go_2131 = default;
fa_2129 = FdLibm.Sin(((ts_2107 * 24D) + ph_2108));
jp_2130 = System.Math.Abs(FdLibm.Sin(((ts_2107 * 10.5) + ph_2108)));
go_2131 = Call(cl_18, V.Undef, ((V)((tn_2110 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2120 = NewObj(15).Put("wide", ((V)(1D))).Put("open", ((V)(1D))).Put("frown", ((V)(0.35))).Put("teary", ((V)(0.7))).Put("bristle", ((V)(1D))).Put("lx", Add(lookX_2114, ((V)((0.3 * FdLibm.Sin(((ts_2107 * 7D) + ph_2108))))))).Put("ly", lookY_2115).Put("sit", ((V)((Truthy(GetC(fr_2102, "in", ref _ic[760])) ? 1D : 0D)))).Put("armL", ((V)((165D + (50D * fa_2129))))).Put("armR", ((V)((165D - (50D * fa_2129))))).Put("lift", ((V)(((Truthy(GetC(fr_2102, "in", ref _ic[761])) ? 14D : 24D) * jp_2130)))).Put("sq", ((V)(((jp_2130 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2130)))))).Put("htilt", ((V)((9D * FdLibm.Sin(((ts_2107 * 17D) + ph_2108)))))).Put("earL", ((V)((16D * fa_2129)))).Put("earR", ((V)(((-16D) * fa_2129)))).V;
rot_2123 = ((6D * FdLibm.Sin(((ts_2107 * 12D) + ph_2108))) * ToNum(go_2131));
if (!(Truthy(GetC(fr_2102, "in", ref _ic[762])))) {
double yt_2132 = 0;
dx_2121 = (ToNum(sd_2109) * ((26D * H2078(ToNum(go_2131))) + ((22D * FdLibm.Sin(((ts_2107 * 6.5) + ph_2108))) * ToNum(go_2131))));
yt_2132 = (((tn_2110 > 0.1) && !(Truthy(committed_1950))) ? (((FdLibm.Cos(((ts_2107 * 6.5) + ph_2108)) * ToNum(sd_2109)) > 0D) ? 55D : (-55D)) : (LtN(sd_2109, 0D) ? 22D : (-22D)));
OpSet(fr_2102, "yw", 0, ((V)(((yt_2132 - ToNum(GetC(fr_2102, "yw", ref _ic[763]))) * (1D - FdLibm.Exp(((-ToNum(dt_2105)) * 10D)))))));
InvokeC(GetC(fr_2102, "c", ref _ic[765]), "yaw", ref _ic[766], GetC(fr_2102, "yw", ref _ic[764]));
}
}
}
E_2124 = ((tn_2110 < 0D) ? Ep_2119 : Call(Fn((V _arrowThis2139, int _argc2133, V _a2135, V _a2136, V _a2137, V _a2138, V[] _rest2134) => {
V M_2140 = default;
M_2140 = NewObj(0).V;
{
foreach (V _k2141 in ForInKeys(Ep_2119)) {
V kk_2142 = default;
kk_2142 = _k2141;
SetK(M_2140, kk_2142, ((V)((ToNum(GetK(Ep_2119, kk_2142)) * (1D - ToNum(nw_2111))))));
}
}
{
foreach (V _k2143 in ForInKeys(Er_2120)) {
V kk_2144 = default;
kk_2144 = _k2143;
SetK(M_2140, kk_2144, Add((GetK(M_2140, kk_2144) is var _t2145 && Truthy(_t2145) ? _t2145 : ((V)(0D))), ((V)((ToNum(GetK(Er_2120, kk_2144)) * ToNum(nw_2111))))));
}
}
return M_2140;
return default;
}, 0, "", true), V.Undef));
dx_2121 = (dx_2121 * ToNum(nw_2111));
dy_2122 = (dy_2122 * ToNum(nw_2111));
rot_2123 = (rot_2123 * ToNum(nw_2111));
if (!(Truthy(committed_1950))) {
Set(fr_2102, "rdx", ((V)(dx_2121)));
} else {
dx_2121 = 0D;
}
return NewObj(5).Put("E", E_2124).Put("dx", ((V)(dx_2121))).Put("dy", ((V)(dy_2122))).Put("rot", ((V)(rot_2123))).Put("w", w_2106).V;
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1584 = Fn((V _self2146, int _argc2147, V _a2149, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
V stg_2153 = default;
V hudEl_2154 = default;
V LS_2155 = default;
V FL_2156 = default;
V FS_2157 = default;
V LAUNCH_2158 = default;
V pinL_2159 = default;
V pinR_2160 = default;
Tup A_2161 = default;
V bubbles_2162 = default;
V bubble_2163 = default;
V fly_2164 = default;
if (_self2146.IsNullish) _self2146 = GlobalV;
bubble_2163 = Fn((V _self2165, int _argc2166, V x_2172, V y_2173, V txt_2174, V _a2171, V[] _rest2167) => {
V g_2175 = default;
double w_2176 = 0;
V b_2177 = default;
if (_self2165.IsNullish) _self2165 = GlobalV;
g_2175 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0D))).V, FS_2157);
w_2176 = (26D + (14D * ToNum(GetC(txt_2174, "length", ref _ic[767]))));
Set(g_2175, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2176) / 2D)).S("\" y=\"-46\" width=\"").N(w_2176).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2174).S("</text>").End())));
b_2177 = NewObj(4).Put("g", g_2175).Put("x", x_2172).Put("y", y_2173).Put("t0", tNow_640).V;
InvokeC(bubbles_2162, "push", ref _ic[768], b_2177);
Call(beep_661, V.Undef, ((V)((700D + (120D * ToNum(GetC(bubbles_2162, "length", ref _ic[769])))))), ((V)((1100D + (120D * ToNum(GetC(bubbles_2162, "length", ref _ic[770])))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2177;
return default;
}, 3, "bubble", false);
fly_2164 = Fn((V _self2178, int _argc2179, V a_2185, V t_2186, V _a2183, V _a2184, V[] _rest2180) => {
double w_2187 = 0;
V c_2188 = default;
double EN_2189 = 0;
V kick_2190 = default;
V x_2191 = default;
V y_2192 = default;
V s_2193 = default;
double r_2194 = 0;
V E_2195 = default;
if (_self2178.IsNullish) _self2178 = GlobalV;
w_2187 = (((ToNum(t_2186) - ToNum(hitAt_1497)) / 1000D) - HSTOP_1506);
c_2188 = GetC(a_2185, "c", ref _ic[771]);
if ((w_2187 < U0_1543)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2185, "on", ref _ic[772])))) {
Set(a_2185, "on", ((V)(1D)));
InvokeC(FL_2156, "appendChild", ref _ic[774], GetC(c_2188, "host", ref _ic[773]));
InvokeC(c_2188, "hide", ref _ic[775], (false ? V.True : V.False));
InvokeC(c_2188, "yaw", ref _ic[776], ((V)(0D)));
InvokeC(c_2188, "depth", ref _ic[778], ((V)((LtN(GetC(a_2185, "sd", ref _ic[777]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1485, GetC(GetC(a_2185, "fr", ref _ic[779]), "ri", ref _ic[780])), "setAttribute", ref _ic[781], ((V)("opacity")), ((V)(0D)));
}
EN_2189 = (CD_1550 + 0.3);
kick_2190 = NewObj(2).Put("footL", ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2187 * 19D))), GetC(a_2185, "sd", ref _ic[782]))))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2187 * 19D))), GetC(a_2185, "sd", ref _ic[783]))))))))).V;
x_2191 = V.Undef;
y_2192 = V.Undef;
s_2193 = V.Undef;
r_2194 = 0D;
E_2195 = V.Undef;
if ((w_2187 < F0_1544)) {
double p_2196 = 0;
double e_2197 = 0;
p_2196 = ((w_2187 - U0_1543) / (F0_1544 - U0_1543));
e_2197 = (1D - Pow((1D - p_2196), 1.6));
x_2191 = Add(GetC(a_2185, "x0", ref _ic[784]), ((V)(((ToNum(GetC(a_2185, "sd", ref _ic[785])) * 50D) * p_2196))));
y_2192 = Call(lerp_19, V.Undef, GetC(a_2185, "y0", ref _ic[786]), ((V)((-300D))), ((V)(e_2197)));
s_2193 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2196)));
r_2194 = ((ToNum(GetC(a_2185, "sd", ref _ic[787])) * 10D) * FdLibm.Sin((p_2196 * System.Math.PI)));
E_2195 = Object_assign(NewObj(5).Put("wet", ((V)(1D))).Put("wide", ((V)(1D))).Put("open", ((V)(1D))).Put("armL", ((V)((166D + (22D * FdLibm.Sin((w_2187 * 16D))))))).Put("armR", ((V)((166D - (22D * FdLibm.Sin((w_2187 * 16D))))))).V, kick_2190);
} else {
if ((w_2187 < F1_1545)) {
double p_2198 = 0;
p_2198 = ((w_2187 - F0_1544) / (F1_1545 - F0_1544));
x_2191 = Call(lerp_19, V.Undef, Add(GetC(a_2185, "x0", ref _ic[788]), ((V)((ToNum(GetC(a_2185, "sd", ref _ic[789])) * 50D)))), Add(GetC(a_2185, "xE", ref _ic[790]), ((V)((ToNum(GetC(a_2185, "sd", ref _ic[791])) * 10D)))), ((V)(p_2198)));
y_2192 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_570, ((V)(20D))), ((V)(Pow(p_2198, 1.25))));
s_2193 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2198, 1.4))));
r_2194 = (((-ToNum(GetC(a_2185, "sd", ref _ic[792]))) * 6D) * p_2198);
E_2195 = Object_assign(NewObj(5).Put("wet", ((V)(1D))).Put("wide", ((V)(1D))).Put("open", ((V)(1D))).Put("armL", ((V)(105D))).Put("armR", ((V)(105D))).V, kick_2190);
} else {
if ((w_2187 < CH_1549)) {
double d_2199 = 0;
double im_2200 = 0;
d_2199 = (w_2187 - F1_1545);
im_2200 = (FdLibm.Exp(((-d_2199) * 12D)) * FdLibm.Cos((d_2199 * 38D)));
x_2191 = Add(GetC(a_2185, "xE", ref _ic[793]), ((V)((ToNum(GetC(a_2185, "sd", ref _ic[794])) * 10D))));
y_2192 = Add(Add(H_570, ((V)(20D))), ((V)((10D * d_2199))));
s_2193 = ((V)((430D + (14D * im_2200))));
r_2194 = ((-ToNum(GetC(a_2185, "sd", ref _ic[795]))) * 6D);
E_2195 = NewObj(9).Put("wet", ((V)(1D))).Put("sq", ((V)((0.26 + (0.12 * im_2200))))).Put("puff", ((V)(1D))).Put("sqz", ((V)(1D))).Put("open", ((V)(0.25))).Put("armL", ((V)(100D))).Put("armR", ((V)(100D))).Put("footL", ((V)(2D))).Put("footR", ((V)(2D))).V;
} else {
if ((w_2187 < (CD_1550 + 0.1))) {
double p_2201 = 0;
p_2201 = ((w_2187 - CH_1549) / (CD_1550 - CH_1549));
x_2191 = Add(GetC(a_2185, "xE", ref _ic[796]), ((V)((ToNum(GetC(a_2185, "sd", ref _ic[797])) * 10D))));
y_2192 = Add(Add(H_570, ((V)(24D))), ((V)((ToNum(Add(H_570, ((V)(480D)))) * Pow(p_2201, 1.8)))));
s_2193 = ((V)(430D));
r_2194 = (ToNum(GetC(a_2185, "sd", ref _ic[798])) * ((-6D) + (14D * p_2201)));
E_2195 = NewObj(7).Put("wet", ((V)(1D))).Put("sq", ((V)((0.24 - (0.1 * p_2201))))).Put("puff", ((V)(1D))).Put("sqz", ((V)(1D))).Put("open", ((V)(0.25))).Put("armL", ((V)((100D + (40D * p_2201))))).Put("armR", ((V)((100D + (40D * p_2201))))).V;
} else {
if ((w_2187 < EN_2189)) {
InvokeC(c_2188, "hide", ref _ic[799], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2202 = 0;
V b_2203 = default;
V yE_2204 = default;
e_2202 = (w_2187 - EN_2189);
b_2203 = Call(cl_18, V.Undef, ((V)((e_2202 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2204 = Add(H_570, ((V)(46D)));
InvokeC(c_2188, "hide", ref _ic[800], (false ? V.True : V.False));
x_2191 = GetC(a_2185, "xE", ref _ic[801]);
s_2193 = ((V)(236D));
if (LtN(b_2203, 1D)) {
y_2192 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_570, ((V)(300D))), yE_2204, ((V)((1D - Pow((1D - ToNum(b_2203)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2203) * System.Math.PI))))));
E_2195 = NewObj(7).Put("wet", ((V)(1D))).Put("sq", ((V)(((-0.15) * (1D - ToNum(b_2203)))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.9))).Put("armL", ((V)(170D))).Put("armR", ((V)(170D))).V;
} else {
double h_2205 = 0;
double hp_2206 = 0;
h_2205 = (e_2202 - 0.42);
hp_2206 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2205 * 7D))), GetC(a_2185, "sd", ref _ic[802])))));
y_2192 = ((V)((ToNum(yE_2204) - (16D * hp_2206))));
E_2195 = NewObj(8).Put("wet", ((V)(Max(0D, (1D - (h_2205 * 0.4)))))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("open", ((V)(0.85))).Put("blush", ((V)(0.5))).Put("sq", ((V)(((hp_2206 < 0.2) ? 0.1 : ((-0.06) * hp_2206))))).Put("armL", ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2205 * 12D))), GetC(a_2185, "sd", ref _ic[803]))))))))).Put("armR", ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2205 * 12D))), GetC(a_2185, "sd", ref _ic[804]))))))))).V;
}
if ((!(Truthy(GetC(a_2185, "b", ref _ic[805]))) && Ge(((V)(e_2202)), GetC(a_2185, "sayAt", ref _ic[806])))) {
Set(a_2185, "b", Call(bubble_2163, V.Undef, x_2191, ((V)(((ToNum(yE_2204) - (236D * 0.93)) - 8D))), GetC(a_2185, "say", ref _ic[807])));
}
}
}
}
}
}
InvokeC(c_2188, "pose", ref _ic[808], E_2195);
InvokeC(c_2188, "rot", ref _ic[809], ((V)(r_2194)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2188, "set", ref _ic[810], x_2191, y_2192, s_2193);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
stg_2153 = GetC(GetC(ctx_566, "crl", ref _ic[811]), "parentNode", ref _ic[812]);
hudEl_2154 = InvokeC(stg_2153, "querySelector", ref _ic[813], ((V)(".yg-hud")));
LS_2155 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2156 = InvokeC(G("document"), "createElement", ref _ic[814], ((V)("div")));
Set(FL_2156, "className", ((V)("yg-layer yg-crl")));
Set(GetC(FL_2156, "style", ref _ic[815]), "cssText", LS_2155);
InvokeC(stg_2153, "insertBefore", ref _ic[816], FL_2156, hudEl_2154);
FS_2157 = Call(S_17, V.Undef, ((V)("svg")), NewObj(3).Put("viewBox", ((V)(JsStrBuf.Begin().S("0 0 ").V(W_569).S(" ").V(H_570).End()))).Put("preserveAspectRatio", ((V)("none"))).Put("style", LS_2155).V);
InvokeC(stg_2153, "insertBefore", ref _ic[817], FS_2157, hudEl_2154);
LAUNCH_2158 = ((vr_1490 >= 100D) ? V.True : V.False);
pinL_2159 = InvokeC(friends_641, "find", ref _ic[820], Fn((V _arrowThis2214, int _argc2207, V f_2213, V _a2210, V _a2211, V _a2212, V[] _rest2208) => {
return (GetC(f_2213, "in", ref _ic[818]) is var _t2215 && !Truthy(_t2215) ? _t2215 : (LtN(GetC(f_2213, "side", ref _ic[819]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2160 = InvokeC(friends_641, "find", ref _ic[823], Fn((V _arrowThis2223, int _argc2216, V f_2222, V _a2219, V _a2220, V _a2221, V[] _rest2217) => {
return (GetC(f_2222, "in", ref _ic[821]) is var _t2224 && !Truthy(_t2224) ? _t2224 : (GtN(GetC(f_2222, "side", ref _ic[822]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2161 = new Tup(NewObj(8).Put("c", GetC(pinL_2159, "c", ref _ic[824])).Put("fr", pinL_2159).Put("x0", GetC(pinL_2159, "x", ref _ic[825])).Put("y0", GetC(pinL_2159, "y", ref _ic[826])).Put("xE", ((V)((ToNum(W_569) * 0.24)))).Put("sd", ((V)((-1D)))).Put("say", ((V)("YAY!"))).Put("sayAt", ((V)(0.3))).V, NewObj(8).Put("c", GetC(pinR_2160, "c", ref _ic[827])).Put("fr", pinR_2160).Put("x0", GetC(pinR_2160, "x", ref _ic[828])).Put("y0", GetC(pinR_2160, "y", ref _ic[829])).Put("xE", ((V)((ToNum(W_569) * 0.76)))).Put("sd", ((V)(1D))).Put("say", ((V)("Woohoo!"))).Put("sayAt", ((V)(0.5))).V);
bubbles_2162 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2233, int _argc2225, V fr_2231, V t_2232, V _a2229, V _a2230, V[] _rest2226) => {
return (LAUNCH_2158 is var _t2234 && !Truthy(_t2234) ? _t2234 : (SEq(fr_2231, pinL_2159) ? Call(fly_2164, V.Undef, A_2161.Get(0), t_2232) : (SEq(fr_2231, pinR_2160) ? Call(fly_2164, V.Undef, A_2161.Get(1), t_2232) : (false ? V.True : V.False))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2235, int _argc2236, V _a2238, V _a2239, V _a2240, V _a2241, V[] _rest2237) => {
if (_self2235.IsNullish) _self2235 = GlobalV;
if (Truthy(LAUNCH_2158)) {
Set(pinL_2159, "knock", ((V)(0D)));
Set(pinR_2160, "knock", ((V)(0D)));
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2251, int _argc2242, V x_2248, V y_2249, V txt_2250, V _a2247, V[] _rest2243) => {
return Call(bubble_2163, V.Undef, x_2248, y_2249, txt_2250);
}, 3, "say", true)).Put("frame", Fn((V _self2252, int _argc2253, V t_2259, V dt_2260, V _a2257, V _a2258, V[] _rest2254) => {
if (_self2252.IsNullish) _self2252 = GlobalV;
Set(GetC(FL_2156, "style", ref _ic[834]), "transform", Set(GetC(FS_2157, "style", ref _ic[833]), "transform", GetC(GetC(GetC(ctx_566, "crl", ref _ic[830]), "style", ref _ic[831]), "transform", ref _ic[832])));
InvokeC(bubbles_2162, "forEach", ref _ic[842], Fn((V _arrowThis2269, int _argc2261, V b_2267, V j_2268, V _a2265, V _a2266, V[] _rest2262) => {
double a_2270 = 0;
V p_2271 = default;
double sc_2272 = 0;
a_2270 = ((ToNum(t_2259) - ToNum(GetC(b_2267, "t0", ref _ic[835]))) / 1000D);
p_2271 = Call(cl_18, V.Undef, ((V)((a_2270 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2272 = (LtN(p_2271, 1D) ? ((0.3 + (0.7 * ToNum(p_2271))) + (0.25 * FdLibm.Sin((ToNum(p_2271) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2267, "g", ref _ic[836]), "setAttribute", ref _ic[837], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2270 / 0.08))))));
InvokeC(GetC(b_2267, "g", ref _ic[840]), "setAttribute", ref _ic[841], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2267, "x", ref _ic[838]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2267, "y", ref _ic[839])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2270 * 4D))), j_2268))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2272)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1585 = Fn((V _self2273, int _argc2274, V t_2280, V _a2277, V _a2278, V _a2279, V[] _rest2275) => {
if (_self2273.IsNullish) _self2273 = GlobalV;
InvokeC(SFX_21, "splash", ref _ic[843]);
if (GtN(k_1459, 0.5)) {
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "splash", ref _ic[845]), ((V)(120D)));
}
if (GtN(k_1459, 0.85)) {
Call(G("setTimeout"), V.Undef, GetC(SFX_21, "splash", ref _ic[847]), ((V)(260D)));
}
Set(st_646, "shake", ((V)((3D + (26D * ToNum(k_1459))))));
Invoke(ctx_566, "burst", ((V)(LX_1470)), ((V)((WY_1469 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1459)))))), NewObj(5).Put("v", ((V)((200D + (520D * ToNum(k_1459)))))).Put("spread", ((V)(1.4))).Put("life", ((V)((0.9 + (0.7 * ToNum(k_1459)))))).Put("g", ((V)(520D))).Put("k", ((V)((1D + (0.6 * ToNum(k_1459)))))).V);
Invoke(ctx_566, "burst", ((V)(LX_1470)), ((V)(WY_1469)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1459)))))), NewObj(6).Put("v", ((V)((100D + (150D * ToNum(k_1459)))))).Put("spread", ((V)(3.2))).Put("life", ((V)(0.9))).Put("g", ((V)(420D))).Put("col", ((V)("#ffffff"))).Put("k", ((V)(1.2))).V);
InvokeC(friends_641, "forEach", ref _ic[864], Fn((V _arrowThis2289, int _argc2281, V fr_2287, V i_2288, V _a2285, V _a2286, V[] _rest2282) => {
double tx_2290 = 0;
double ty_2291 = 0;
V reach_2292 = default;
double T_2293 = 0;
tx_2290 = (ToNum(GetC(fr_2287, "x", ref _ic[848])) - LX_1470);
ty_2291 = ((ToNum(GetC(fr_2287, "y", ref _ic[849])) - 60D) - WY_1469);
reach_2292 = (Truthy(GetC(fr_2287, "in", ref _ic[850])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1459) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2293 = (0.42 + (System.Math.Abs(tx_2290) / 1400D));
if ((GtN(reach_2292, 0D) && (CV_1511 < 1D))) {
{
double j_2294 = 0;
double n_2295 = 0;
j_2294 = 0D;
n_2295 = Round((5D + (16D * ToNum(reach_2292))));
while (true) {
if (!((j_2294 < n_2295))) break;
double Tj_2297 = 0;
double ex_2298 = 0;
double ey_2299 = 0;
double vx_2300 = 0;
double vy_2301 = 0;
Tj_2297 = (T_2293 * (0.92 + (ToNum(Call(Rq_1517, V.Undef)) * 0.16)));
ex_2298 = (tx_2290 + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 50D));
ey_2299 = (ty_2291 + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 50D));
vx_2300 = (ex_2298 / Tj_2297);
vy_2301 = ((ey_2299 - (((0.5 * 900D) * Tj_2297) * Tj_2297)) / Tj_2297);
Call(spawn_1529, V.Undef, ((V)((LX_1470 + (Sign(tx_2290) * 14D)))), ((V)((WY_1469 - 8D))), ((V)(vx_2300)), ((V)(vy_2301)), ((V)((3D + (ToNum(Call(Rq_1517, V.Undef)) * (2D + (4D * ToNum(k_1459))))))), ((V)(((WY_1469 + ey_2299) + 4D))), ((V)(1D)));
j_2294++;
}
}
}
Set(fr_2287, "hitAt", Add(Add(t_2280, ((V)((HSTOP_1506 * 1000D)))), ((V)((Truthy(GetC(fr_2287, "in", ref _ic[851])) ? 120D : ((CV_1511 >= 1D) ? ((CR1_1547 - 0.06) * 1000D) : (T_2293 * 1000D)))))));
Set(fr_2287, "knock", ((Truthy(GetC(fr_2287, "in", ref _ic[852])) ? GeN(k_1459, 0.5) : GeN(k_1459, 0.7)) ? V.True : V.False));
Set(fr_2287, "wetOn", (GetC(fr_2287, "in", ref _ic[853]) is var _t2302 && Truthy(_t2302) ? _t2302 : (GeN(k_1459, 0.3) ? V.True : V.False)));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis2318, int _argc2312, V _a2314, V _a2315, V _a2316, V _a2317, V[] _rest2313) => {
if (Truthy(((GetC(fr_2287, "wetOn", ref _ic[859]) is var _t2319 && !Truthy(_t2319) ? _t2319 : GetC(fr_2287, "knock", ref _ic[860])) is var _t2320 && !Truthy(_t2320) ? _t2320 : (!(Truthy(GetC(fr_2287, "in", ref _ic[861]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _ic[862]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2287, "hitAt", ref _ic[863])) - ToNum(t_2280))))));
return default;
}, 2, "", true));
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis2334, int _argc2328, V _a2330, V _a2331, V _a2332, V _a2333, V[] _rest2329) => {
Invoke(ctx_566, "toast", tr_1461.Get(1), ((V)((ToNum(W_569) / 2D))), ((V)(70D)), tr_1461.Get(2), (true ? V.True : V.False));
Invoke(ctx_566, "add", ((V)(pts_1462)), ((V)((ToNum(W_569) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1462).End())), tr_1461.Get(2));
if (GtN(k_1459, 0.55)) {
InvokeC(SFX_21, "score", ref _ic[866]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1459 = Set(st_646, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_646, "lipV", ref _ic[867])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))));
v_1460 = GetC(st_646, "lipV", ref _ic[868]);
tr_1461 = CallT(tierOf_63, V.Undef, v_1460);
pts_1462 = (Round(ToNum(v_1460)) * 10D);
PX_1463 = 390D;
PY_1464 = 244D;
RX_1465 = 186D;
RY_1466 = 44D;
TB_1467 = 19D;
IR_1468 = 24D;
WY_1469 = (PY_1464 + 9D);
LX_1470 = 370D;
ell_1471 = Fn((V _arrowThis2346, int _argc2335, V cx_2341, V cy_2342, V rx_2343, V ry_2344, V[] _rest2336) => {
V a_2345 = default;
a_2345 = (_argc2335 > 4 ? _rest2336[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2341)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2342)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2343)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2344)).S("\" ").V(a_2345).S("/>").End()));
}, 5, "", true);
b_1472 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1472.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_569, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _ic[869], Fn((V _arrowThis2360, int _argc2347, V _a2349, V _a2350, V _a2351, V _a2352, V[] _rest2348) => {
V x_2355 = default;
V y_2357 = default;
V s_2359 = default;
{ V _t2353 = ListOf(_a2349);
{ V _t2354 = GetIdx(_t2353, 0D);
x_2355 = _t2354; }
{ V _t2356 = GetIdx(_t2353, 1D);
y_2357 = _t2356; }
{ V _t2358 = GetIdx(_t2353, 2D);
s_2359 = _t2358; }
}
b_1472.S("<g transform=\"translate(").V(x_2355).S(" ").V(y_2357).S(") scale(").V(s_2359).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _ic[870], Fn((V _arrowThis2372, int _argc2361, V _a2363, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
V x_2369 = default;
V s_2371 = default;
{ V _t2367 = ListOf(_a2363);
{ V _t2368 = GetIdx(_t2367, 0D);
x_2369 = _t2368; }
{ V _t2370 = GetIdx(_t2367, 1D);
s_2371 = _t2370; }
}
b_1472.S("<g transform=\"translate(").V(x_2369).S(" 196) scale(").V(s_2371).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1472.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_569, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_569, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2373 = 0;
x_2373 = (-10D);
while (true) {
if (!(Lt(((V)(x_2373)), Add(W_569, ((V)(20D)))))) break;
b_1472.S("<path d=\"M").N(x_2373).S(" 210V164L").N((x_2373 + 7D)).S(" 156L").N((x_2373 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2373 = (x_2373 + 20D);
}
}
b_1472.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_569, ((V)(40D)))).S("\" height=\"").N((ToNum(H_570) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2375 = 0;
i_2375 = 0D;
while (true) {
if (!((i_2375 < 9D))) break;
b_1472.S("<path d=\"M").N(((i_2375 * 100D) - 60D)).S(" ").V(Add(H_570, ((V)(10D)))).S("L").N(((i_2375 * 100D) + 10D)).S(" 206H").N(((i_2375 * 100D) + 50D)).S("L").N(((i_2375 * 100D) - 10D)).S(" ").V(Add(H_570, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2375++;
}
}
R_1473 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2377 = 0;
i_2377 = 0D;
while (true) {
if (!((i_2377 < 70D))) break;
double x_2379 = 0;
double y_2380 = 0;
double q_2381 = 0;
x_2379 = (ToNum(Call(R_1473, V.Undef)) * ToNum(W_569));
y_2380 = (212D + (ToNum(Call(R_1473, V.Undef)) * (ToNum(H_570) - 212D)));
q_2381 = (0.7 + ((y_2380 - 206D) / 150D));
b_1472.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2379 - (3D * q_2381)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2380)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2381))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2381))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2381))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2381))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2381))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2381))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2381))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2381))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2377++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _ic[871], Fn((V _arrowThis2394, int _argc2382, V _a2384, V i_2388, V _a2386, V _a2387, V[] _rest2383) => {
V x_2391 = default;
V y_2393 = default;
{ V _t2389 = ListOf(_a2384);
{ V _t2390 = GetIdx(_t2389, 0D);
x_2391 = _t2390; }
{ V _t2392 = GetIdx(_t2389, 1D);
y_2393 = _t2392; }
}
{
double j_2395 = 0;
j_2395 = 0D;
while (true) {
if (!((j_2395 < 6D))) break;
double fx_2397 = 0;
double fy_2398 = 0;
fx_2397 = (ToNum(Add(x_2391, ((V)((j_2395 * 9D))))) - 22D);
fy_2398 = ((ToNum(y_2393) - 6D) - ((j_2395 % 2D) * 5D));
b_1472.S("<path d=\"M").N(fx_2397).S(" ").V(Add(y_2393, ((V)(2D)))).S("V").N(fy_2398).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2397).S("\" cy=\"").N(fy_2398).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2388, ((V)(j_2395)))) % 5D))).S("\"/>");
j_2395++;
}
}
return default;
}, 2, "", true));
b_1472.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1472.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1472.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1472.S("<g id=\"ygpFlood\"></g>");
b_1472.V(Call(ell_1471, V.Undef, ((V)((PX_1463 + 6D))), ((V)(((PY_1464 + (3D * TB_1467)) + 6D))), ((V)((RX_1465 + 18D))), ((V)((RY_1466 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1472.S("<path d=\"M").N((PX_1463 - RX_1465)).S(" ").N(PY_1464).S("A").N(RX_1465).S(" ").N(RY_1466).S(" 0 1 1 ").N((PX_1463 + RX_1465)).S(" ").N(PY_1464).S("A").N(RX_1465).S(" ").N(RY_1466).S(" 0 1 1 ").N((PX_1463 - RX_1465)).S(" ").N(PY_1464).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1471, V.Undef, ((V)(PX_1463)), ((V)((PY_1464 - 3D))), ((V)((RX_1465 - 9D))), ((V)((RY_1466 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1472.V(Call(ell_1471, V.Undef, ((V)(PX_1463)), ((V)((PY_1464 + 2D))), ((V)((RX_1465 - IR_1468))), ((V)((RY_1466 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1474 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
Set(water_1474, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1471, V.Undef, ((V)(PX_1463)), ((V)(WY_1469)), ((V)(((RX_1465 - IR_1468) - 3D))), ((V)((RY_1466 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _ic[872], Fn((V _arrowThis2411, int _argc2399, V _a2401, V i_2405, V _a2403, V _a2404, V[] _rest2400) => {
V x_2408 = default;
V y_2410 = default;
{ V _t2406 = ListOf(_a2401);
{ V _t2407 = GetIdx(_t2406, 0D);
x_2408 = _t2407; }
{ V _t2409 = GetIdx(_t2406, 1D);
y_2410 = _t2409; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1463)), x_2408)) - 16D)).S(" ").V(Add(((V)(WY_1469)), y_2410)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2405) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _ic[873], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1463 + 60D)).S(" ").N((WY_1469 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1463 - 90D)).S(" ").N((WY_1469 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())));
duck_1475 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1476 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1477 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N((PX_1463 - 112D)).S(" ").N((WY_1469 + 2D)).S(")").End()))).V);
ballG_1478 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").N((PX_1463 + 122D)).S(" ").N((WY_1469 + 2D)).S(")").End()))).V);
Set(duckG_1477, "innerHTML", duck_1475);
Set(ballG_1478, "innerHTML", ballS_1476);
Set(scB_586, "innerHTML", ((V)(b_1472.Str)));
InvokeC(scB_586, "appendChild", ref _ic[874], water_1474);
flood_1479 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", ((V)(PX_1463))).Put("cy", ((V)(((PY_1464 + (3D * TB_1467)) + 16D)))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#8fd6ff"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("opacity", ((V)(0D))).V, InvokeC(scB_586, "querySelector", ref _ic[875], ((V)("#ygpFlood"))));
YW_1480 = (WY_1469 + 2D);
splG_1481 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
wc_1482 = Call(S_17, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", ((V)("ygpWc"))).V, scF_594);
Call(S_17, V.Undef, ((V)("rect")), NewObj(4).Put("x", ((V)((-20D)))).Put("y", ((V)(YW_1480))).Put("width", Add(W_569, ((V)(40D)))).Put("height", H_570).V, wc_1482);
waterF_1483 = InvokeC(water_1474, "cloneNode", ref _ic[876], (true ? V.True : V.False));
InvokeC(waterF_1483, "setAttribute", ref _ic[877], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_594, "appendChild", ref _ic[878], waterF_1483);
ringG_1484 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
rings_1485 = InvokeC(Arr(((V)(LX_1470)), ((V)(506D)), ((V)(274D))), "map", ref _ic[879], Fn((V _arrowThis2419, int _argc2412, V x_2418, V _a2415, V _a2416, V _a2417, V[] _rest2413) => {
return Call(S_17, V.Undef, ((V)("ellipse")), NewObj(9).Put("cx", x_2418).Put("cy", ((V)((YW_1480 + 1D)))).Put("rx", ((V)(32D))).Put("ry", ((V)(6.5))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.4))).Put("opacity", ((V)(0D))).Put("class", ((V)("ygs-bob"))).V, ringG_1484);
}, 1, "", true));
InvokeC(scF_594, "appendChild", ref _ic[880], duckG_1477);
InvokeC(scF_594, "appendChild", ref _ic[881], ballG_1478);
front_1486 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
spillG_1487 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
f_1488 = new JsStrBuf("");
f_1488.S("<path d=\"M").N((PX_1463 - RX_1465)).S(" ").N(PY_1464).S("A").N(RX_1465).S(" ").N(RY_1466).S(" 0 0 0 ").N((PX_1463 + RX_1465)).S(" ").N(PY_1464).S("L").N(((PX_1463 + RX_1465) - IR_1468)).S(" ").N((PY_1464 + 2D)).S("A").N((RX_1465 - IR_1468)).S(" ").N((RY_1466 - 7D)).S(" 0 0 1 ").N(((PX_1463 - RX_1465) + IR_1468)).S(" ").N((PY_1464 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1488.S("<path d=\"M").N(((PX_1463 - RX_1465) + 8D)).S(" ").N((PY_1464 + 6D)).S("A").N((RX_1465 - 8D)).S(" ").N((RY_1466 - 2D)).S(" 0 0 0 ").N(((PX_1463 + RX_1465) - 8D)).S(" ").N((PY_1464 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _ic[882], Fn((V _arrowThis2431, int _argc2420, V _a2422, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
double yt_2432 = 0;
double yb_2433 = 0;
V c_2428 = default;
V j_2430 = default;
{ V _t2426 = ListOf(_a2422);
{ V _t2427 = GetIdx(_t2426, 0D);
c_2428 = _t2427; }
{ V _t2429 = GetIdx(_t2426, 1D);
j_2430 = _t2429; }
}
yt_2432 = ((PY_1464 + 4D) + (ToNum(j_2430) * TB_1467));
yb_2433 = (yt_2432 + TB_1467);
f_1488.S("<path d=\"M").N((PX_1463 - RX_1465)).S(" ").N(yt_2432).S("A").N(RX_1465).S(" ").N(RY_1466).S(" 0 0 0 ").N((PX_1463 + RX_1465)).S(" ").N(yt_2432).S("L").N((PX_1463 + RX_1465)).S(" ").N(yb_2433).S("A").N(RX_1465).S(" ").N(RY_1466).S(" 0 0 1 ").N((PX_1463 - RX_1465)).S(" ").N(yb_2433).S("Z\" fill=\"").V(c_2428).S("\" stroke=\"").S((SEqN(j_2430, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1463 - RX_1465)).S("\" cy=\"").N((yt_2432 + (TB_1467 / 2D))).S("\" r=\"").N((TB_1467 / 2D)).S("\" fill=\"").V(c_2428).S("\"/><circle cx=\"").N((PX_1463 + RX_1465)).S("\" cy=\"").N((yt_2432 + (TB_1467 / 2D))).S("\" r=\"").N((TB_1467 / 2D)).S("\" fill=\"").V(c_2428).S("\"/>").S("<path d=\"M").N(((PX_1463 - RX_1465) + 12D)).S(" ").N((yt_2432 + 5D)).S("A").N((RX_1465 - 12D)).S(" ").N(RY_1466).S(" 0 0 0 ").N(((PX_1463 + RX_1465) - 12D)).S(" ").N((yt_2432 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2430, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _ic[883], Fn((V _arrowThis2442, int _argc2434, V u_2440, V i_2441, V _a2438, V _a2439, V[] _rest2435) => {
double x_2443 = 0;
double y_2444 = 0;
double sc_2445 = 0;
x_2443 = (PX_1463 + ((ToNum(u_2440) * RX_1465) * 0.92));
y_2444 = (((PY_1464 + 4D) + (TB_1467 * 1.5)) + ((RY_1466 * System.Math.Sqrt((1D - ((ToNum(u_2440) * ToNum(u_2440)) * 0.85)))) * 0.98));
sc_2445 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2440) * ToNum(u_2440)) * 0.7))));
f_1488.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2443)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2444)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2445)))).S(")\">").S((NumTruthy((ToNum(i_2441) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1488.S("<circle cx=\"").N((PX_1463 + (RX_1465 * 0.7))).S("\" cy=\"").N((((PY_1464 + 4D) + (TB_1467 * 0.5)) + (RY_1466 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
Set(front_1486, "innerHTML", ((V)(f_1488.Str)));
spots_1489 = Arr(NewObj(4).Put("x", ((V)(136D))).Put("y", ((V)(342D))).Put("side", ((V)((-1D)))).Put("in", ((V)(0D))).V, NewObj(4).Put("x", ((V)(650D))).Put("y", ((V)(342D))).Put("side", ((V)(1D))).Put("in", ((V)(0D))).V, NewObj(5).Put("x", ((V)(506D))).Put("y", ((V)((WY_1469 + 36D)))).Put("side", ((V)(1D))).Put("in", ((V)(1D))).Put("ri", ((V)(1D))).V, NewObj(5).Put("x", ((V)(274D))).Put("y", ((V)((WY_1469 + 36D)))).Put("side", ((V)((-1D)))).Put("in", ((V)(1D))).Put("ri", ((V)(2D))).V);
InvokeC(friends_641, "forEach", ref _ic[884], Fn((V _arrowThis2454, int _argc2446, V fr_2452, V i_2453, V _a2450, V _a2451, V[] _rest2447) => {
return Object_assign(fr_2452, GetK(spots_1489, i_2453), NewObj(8).Put("size", ((V)(128D))).Put("wet", ((V)(0D))).Put("hitAt", ((V)(double.PositiveInfinity))).Put("knock", ((V)(0D))).Put("rot", ((V)(0D))).Put("dx", ((V)(0D))).Put("dy", ((V)(0D))).Put("dripT", ((V)(0D))).V);
}, 2, "", true));
InvokeC(friends_641, "forEach", ref _ic[900], Fn((V _arrowThis2462, int _argc2455, V fr_2461, V _a2458, V _a2459, V _a2460, V[] _rest2456) => {
InvokeC(GetC(fr_2461, "c", ref _ic[885]), "hide", ref _ic[886], (false ? V.True : V.False));
InvokeC(GetC(fr_2461, "c", ref _ic[889]), "yaw", ref _ic[890], ((V)((Truthy(GetC(fr_2461, "in", ref _ic[888])) ? 0D : (LtN(GetC(fr_2461, "side", ref _ic[887]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2461, "c", ref _ic[894]), "set", ref _ic[895], GetC(fr_2461, "x", ref _ic[891]), GetC(fr_2461, "y", ref _ic[892]), GetC(fr_2461, "size", ref _ic[893]));
InvokeC(GetC(fr_2461, "c", ref _ic[896]), "depth", ref _ic[897], ((V)(0D)));
InvokeC(GetC(fr_2461, "c", ref _ic[898]), "play", ref _ic[899], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_636, "yaw", ref _ic[901], ((V)(0D)));
InvokeC(me_636, "rot", ref _ic[902], ((V)(0D)));
InvokeC(me_636, "depth", ref _ic[903], ((V)(0D)));
InvokeC(me_636, "hide", ref _ic[904], (false ? V.True : V.False));
InvokeC(me_636, "play", ref _ic[905], ((V)("idle")));
InvokeC(GetIdx(rings_1485, 1D), "setAttribute", ref _ic[906], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetIdx(rings_1485, 2D), "setAttribute", ref _ic[907], ((V)("opacity")), ((V)(0.85)));
vr_1490 = Round(ToNum(v_1460));
LV_1491 = ((vr_1490 >= 100D) ? 2D : ((vr_1490 >= 80D) ? 1D : 0D));
BIG_1492 = ((vr_1490 >= 90D) ? V.True : V.False);
PLAY_1493 = 1300D;
T0p_1494 = tNow_640;
noticeAt_1495 = Add(T0p_1494, ((V)(PLAY_1493)));
fallAt_1496 = Add(noticeAt_1495, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1491));
hitAt_1497 = Add(fallAt_1496, ((V)(560D)));
fx_1498 = NewObj(4).Put("ring", Arr()).Put("drop", Arr()).Put("sheets", Arr()).Put("spills", Arr()).V;
pre_1499 = Call(preScene_1583, V.Undef, ((V)(LV_1491)));
BIGs_1500 = (Truthy(BIG_1492) ? Call(bigScene_1584, V.Undef) : V.Null);
hit_1501 = (false ? V.True : V.False);
WO_1502 = ((V)("#1a5fb0"));
WB_1503 = ((V)("#46aef0"));
WL_1504 = ((V)("#a6e3ff"));
km_1505 = Min(ToNum(k_1459), 1.1);
HSTOP_1506 = (0.06 + (0.06 * km_1505));
H1_1507 = (26D + (130D * km_1505));
R1_1508 = (30D + (92D * Min(ToNum(k_1459), 1.05)));
H2_1509 = (LtN(k_1459, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1459), 1.15))));
WC_1510 = (20D + (34D * km_1505));
CV_1511 = ((Round(ToNum(v_1460)) >= 90D) ? 1D : 0D);
LENS_1512 = (((CV_1511 <= 0D) && (Round(ToNum(v_1460)) >= 80D)) ? V.True : V.False);
T2_1513 = 0.16;
HOLD_1514 = (((T2_1513 + 0.42) + 0.16) + ((CV_1511 >= 1D) ? (0.78 + (0.08 * km_1505)) : ((CV_1511 > 0D) ? 0.25 : 0D)));
T3_1515 = (HOLD_1514 + ((CV_1511 >= 1D) ? 0.22 : 0.3));
POP_1516 = (((H2_1509 > 0D) ? (T3_1515 + 0.52) : 0.45) + HSTOP_1506);
Rq_1517 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1518 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1481);
backG_1519 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1481);
colG_1520 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1481);
frontG_1521 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1481);
dropG_1522 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
foam_1523 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("#ffffff"))).Put("stroke", WL_1504).Put("stroke-width", ((V)(1.5))).Put("opacity", ((V)(0D))).V, ringL_1518);
foamPatch_1524 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", ((V)(LX_1470))).Put("cy", ((V)((WY_1469 + 2D)))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0D))).V, ringL_1518);
{
JsStrBuf d_2463 = null;
d_2463 = JsStrBuf.Local("");
{
double i_2464 = 0;
i_2464 = 0D;
while (true) {
if (!((i_2464 < 16D))) break;
double a_2466 = 0;
double r_2467 = 0;
a_2466 = ((i_2464 / 16D) * ToNum(TAU_22));
r_2467 = (NumTruthy((i_2464 % 2D)) ? 0.62 : 1D);
d_2463.S((NumTruthy(i_2464) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2466) * r_2467) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2466) * r_2467) * 26D)))));
i_2464++;
}
}
InvokeC(foam_1523, "setAttribute", ref _ic[908], ((V)("d")), ((V)(string.Concat(d_2463.Str, "Z"))));
}
srings_1525 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _ic[909], Fn((V _arrowThis2475, int _argc2468, V d0_2474, V _a2471, V _a2472, V _a2473, V[] _rest2469) => {
return NewObj(2).Put("d0", d0_2474).Put("e", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(8).Put("cx", ((V)(LX_1470))).Put("cy", ((V)((WY_1469 + 2D)))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("opacity", ((V)(0D))).V, ringL_1518)).V;
}, 1, "", true));
minis_1526 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(12D)))).V, "map", ref _ic[910], Fn((V _arrowThis2482, int _argc2476, V _a2478, V _a2479, V _a2480, V _a2481, V[] _rest2477) => {
return NewObj(2).Put("e", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2D))).Put("opacity", ((V)(0D))).V, ringL_1518)).Put("t0", ((V)((-9D)))).V;
}, 0, "", true));
splats_1527 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(12D)))).V, "map", ref _ic[911], Fn((V _arrowThis2489, int _argc2483, V _a2485, V _a2486, V _a2487, V _a2488, V[] _rest2484) => {
return NewObj(2).Put("e", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", WL_1504).Put("stroke", WB_1503).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0D))).V, ringL_1518)).Put("t0", ((V)((-9D)))).V;
}, 0, "", true));
drops_1528 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(Round((30D + (110D * km_1505))))))).V, "map", ref _ic[912], Fn((V _arrowThis2496, int _argc2490, V _a2492, V _a2493, V _a2494, V _a2495, V[] _rest2491) => {
V g_2497 = default;
g_2497 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, dropG_1522);
Set(g_2497, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1503).S("\" stroke=\"").V(WO_1502).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())));
return NewObj(2).Put("g", g_2497).Put("on", ((V)(0D))).V;
return default;
}, 0, "", true));
spawn_1529 = Fn((V _arrowThis2511, int _argc2498, V x_2504, V y_2505, V vx_2506, V vy_2507, V[] _rest2499) => {
V q_2512 = default;
V h_2513 = default;
V r_2508 = default;
V ly_2509 = default;
V ns_2510 = default;
r_2508 = (_argc2498 > 4 ? _rest2499[0] : V.Undef);
ly_2509 = (_argc2498 > 5 ? _rest2499[1] : V.Undef);
ns_2510 = (_argc2498 > 6 ? _rest2499[2] : V.Undef);
q_2512 = InvokeC(drops_1528, "find", ref _ic[914], Fn((V _arrowThis2521, int _argc2514, V d_2520, V _a2517, V _a2518, V _a2519, V[] _rest2515) => {
return (!(Truthy(GetC(d_2520, "on", ref _ic[913]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_2512))) {
return default;
}
Object_assign(q_2512, NewObj(7).Put("on", ((V)(1D))).Put("x", x_2504).Put("y", y_2505).Put("vx", vx_2506).Put("vy", vy_2507).Put("ly", ly_2509).Put("ns", ns_2510).V);
Set(GetC(GetC(q_2512, "g", ref _ic[915]), "style", ref _ic[916]), "display", ((V)("")));
InvokeC(GetC(GetC(q_2512, "g", ref _ic[917]), "firstChild", ref _ic[918]), "setAttribute", ref _ic[919], ((V)("r")), Call(r2_20, V.Undef, r_2508));
h_2513 = GetC(GetC(q_2512, "g", ref _ic[920]), "lastChild", ref _ic[921]);
InvokeC(h_2513, "setAttribute", ref _ic[922], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_2508) * 0.32)))));
InvokeC(h_2513, "setAttribute", ref _ic[923], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2508)) * 0.35)))));
InvokeC(h_2513, "setAttribute", ref _ic[924], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2508)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1530 = Fn((V _arrowThis2530, int _argc2522, V x_2528, V y_2529, V _a2526, V _a2527, V[] _rest2523) => {
return (((System.Math.Abs((ToNum(x_2528) - PX_1463)) < ((RX_1465 - IR_1468) - 8D)) && LtN(y_2529, (WY_1469 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1531 = ((V)(0D));
land_1532 = Fn((V _arrowThis2539, int _argc2531, V x_2537, V y_2538, V _a2535, V _a2536, V[] _rest2532) => {
V L2_2540 = default;
V q_2541 = default;
L2_2540 = (Truthy(Call(inPool_1530, V.Undef, x_2537, y_2538)) ? minis_1526 : splats_1527);
q_2541 = (InvokeC(L2_2540, "find", ref _ic[926], Fn((V _arrowThis2549, int _argc2542, V o_2548, V _a2545, V _a2546, V _a2547, V[] _rest2543) => {
return (((ToNum(su_1531) - ToNum(GetC(o_2548, "t0", ref _ic[925]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t2550 && Truthy(_t2550) ? _t2550 : GetIdx(L2_2540, 0D));
Object_assign(q_2541, NewObj(3).Put("t0", su_1531).Put("x", x_2537).Put("y", y_2538).V);
return default;
}, 2, "", true);
crowns_1533 = InvokeC(Arr(NewObj(6).Put("t0", ((V)(0D))).Put("H", ((V)((H1_1507 * ((CV_1511 >= 1D) ? 0.7 : 1D))))).Put("R", ((V)(R1_1508))).Put("n", ((V)(11D))).Put("out", ((V)(0D))).Put("on", ((V)(1D))).V, NewObj(7).Put("t0", ((V)(T3_1515))).Put("H", ((V)((H1_1507 * 0.45)))).Put("R", ((V)((R1_1508 * 0.72)))).Put("n", ((V)(8D))).Put("out", ((V)(0D))).Put("on", ((H2_1509 > 0D) ? V.True : V.False)).Put("sp", ((V)(1.4))).V), "map", ref _ic[927], Fn((V _arrowThis2558, int _argc2551, V c_2557, V _a2554, V _a2555, V _a2556, V[] _rest2552) => {
return Object_assign(c_2557, NewObj(3).Put("b", Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", WL_1504).Put("stroke", WO_1502).Put("stroke-width", ((V)(2.2))).Put("stroke-linejoin", ((V)("round"))).V, backG_1519)).Put("f", Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", WB_1503).Put("stroke", WO_1502).Put("stroke-width", ((V)(2.2))).Put("stroke-linejoin", ((V)("round"))).V, frontG_1521)).Put("hl", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(2.6))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.9))).V, frontG_1521)).V);
}, 1, "", true));
colE_1535 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", WB_1503).Put("stroke", WO_1502).Put("stroke-width", ((V)(2.4))).Put("stroke-linejoin", ((V)("round"))).V, colG_1520);
colC_1536 = Call(S_17, V.Undef, ((V)("path")), NewObj(1).Put("fill", WL_1504).V, colG_1520);
colH_1537 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.9))).V, colG_1520);
headOut_1538 = 0D;
colD_1539 = Fn((V _arrowThis2570, int _argc2559, V h_2565, V wb_2566, V wn_2567, V rh_2568, V[] _rest2560) => {
V yc_2571 = default;
V yn_2572 = default;
V X_2573 = default;
V Y_2574 = default;
V dx_2569 = default;
dx_2569 = (_argc2559 > 4 ? _rest2560[0] : V.Undef);
rh_2568 = ((V)(Min(ToNum(rh_2568), (ToNum(h_2565) / 2.6))));
yc_2571 = Add(((V)((-ToNum(h_2565)))), rh_2568);
yn_2572 = Add(yc_2571, ((V)((ToNum(rh_2568) * 0.7))));
X_2573 = Fn((V _arrowThis2582, int _argc2575, V x_2581, V _a2578, V _a2579, V _a2580, V[] _rest2576) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1470)), dx_2569), x_2581));
}, 1, "", true);
Y_2574 = Fn((V _arrowThis2590, int _argc2583, V y_2589, V _a2586, V _a2587, V _a2588, V[] _rest2584) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1469)), y_2589));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_2573, V.Undef, ((V)((-ToNum(wb_2566)))))).S(" ").V(Call(Y_2574, V.Undef, ((V)(0D)))).S("C").V(Call(X_2573, V.Undef, ((V)(((-ToNum(wb_2566)) * 0.55))))).S(" ").V(Call(Y_2574, V.Undef, ((V)(((-ToNum(h_2565)) * 0.15))))).S(" ").V(Call(X_2573, V.Undef, ((V)((-ToNum(wn_2567)))))).S(" ").V(Call(Y_2574, V.Undef, ((V)(((-ToNum(h_2565)) * 0.42))))).S(" ").V(Call(X_2573, V.Undef, ((V)((-ToNum(wn_2567)))))).S(" ").V(Call(Y_2574, V.Undef, yn_2572)).S("C").V(Call(X_2573, V.Undef, ((V)((-ToNum(wn_2567)))))).S(" ").V(Call(Y_2574, V.Undef, ((V)((ToNum(yn_2572) - (ToNum(rh_2568) * 0.3)))))).S(" ").V(Call(X_2573, V.Undef, ((V)((-ToNum(rh_2568)))))).S(" ").V(Call(Y_2574, V.Undef, Add(yc_2571, ((V)((ToNum(rh_2568) * 0.3)))))).S(" ").V(Call(X_2573, V.Undef, ((V)((-ToNum(rh_2568)))))).S(" ").V(Call(Y_2574, V.Undef, yc_2571)).S("A").V(Call(r2_20, V.Undef, rh_2568)).S(" ").V(Call(r2_20, V.Undef, rh_2568)).S(" 0 0 1 ").V(Call(X_2573, V.Undef, rh_2568)).S(" ").V(Call(Y_2574, V.Undef, yc_2571)).S("C").V(Call(X_2573, V.Undef, rh_2568)).S(" ").V(Call(Y_2574, V.Undef, Add(yc_2571, ((V)((ToNum(rh_2568) * 0.3)))))).S(" ").V(Call(X_2573, V.Undef, wn_2567)).S(" ").V(Call(Y_2574, V.Undef, ((V)((ToNum(yn_2572) - (ToNum(rh_2568) * 0.3)))))).S(" ").V(Call(X_2573, V.Undef, wn_2567)).S(" ").V(Call(Y_2574, V.Undef, yn_2572)).S("C").V(Call(X_2573, V.Undef, wn_2567)).S(" ").V(Call(Y_2574, V.Undef, ((V)(((-ToNum(h_2565)) * 0.42))))).S(" ").V(Call(X_2573, V.Undef, ((V)((ToNum(wb_2566) * 0.55))))).S(" ").V(Call(Y_2574, V.Undef, ((V)(((-ToNum(h_2565)) * 0.15))))).S(" ").V(Call(X_2573, V.Undef, wb_2566)).S(" ").V(Call(Y_2574, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1541 = (GeN(k_1459, 0.88) ? Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0D))).V, scB_586) : V.Null);
if (Truthy(bow_1541)) {
Set(bow_1541, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _ic[928], Fn((V _arrowThis2599, int _argc2591, V c_2597, V i_2598, V _a2595, V _a2596, V[] _rest2592) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1470 - 300D) + (ToNum(i_2598) * 9D))).S(" ").N((WY_1469 - 10D)).S("A").N((300D - (ToNum(i_2598) * 9D))).S(" ").N((210D - (ToNum(i_2598) * 7D))).S(" 0 0 1 ").N(((LX_1470 + 300D) - (ToNum(i_2598) * 9D))).S(" ").N((WY_1469 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_2597).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _ic[929], ((V)(""))));
}
if (Truthy(bow_1541)) {
InvokeC(scB_586, "insertBefore", ref _ic[930], bow_1541, water_1474);
}
if (GeN(k_1459, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _ic[933], ((V)(0D)), ((V)((GtN(k_1459, 0.7) ? 7D : 4D)))), "forEach", ref _ic[934], Fn((V _arrowThis2608, int _argc2600, V u_2606, V i_2607, V _a2604, V _a2605, V[] _rest2601) => {
double x_2609 = 0;
double y0_2610 = 0;
V e_2611 = default;
V pd_2612 = default;
x_2609 = (PX_1463 + (ToNum(u_2606) * RX_1465));
y0_2610 = ((PY_1464 + 4D) + ((RY_1466 * System.Math.Sqrt((1D - (ToNum(u_2606) * ToNum(u_2606))))) * 0.95));
e_2611 = Call(S_17, V.Undef, ((V)("path")), NewObj(7).Put("d", Call(Fn((V _arrowThis2620, int _argc2613, V hw_2619, V _a2616, V _a2617, V _a2618, V[] _rest2614) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_2609 - ToNum(hw_2619)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2610)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_2609 - ToNum(hw_2619)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2610 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_2609 - ToNum(hw_2619)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2610 + 40D))), hw_2619))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_2609)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2610 + 50D))), hw_2619))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_2609)), hw_2619)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2610 + 40D))), hw_2619))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_2609)), hw_2619), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2610 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_2609)), hw_2619))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2610)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_2607) * 5D) % 7D)))))).Put("fill", ((V)("#a6e3ff"))).Put("stroke", ((V)("#46aef0"))).Put("stroke-width", ((V)(1.8))).Put("opacity", ((V)(0D))).Put("transform", ((V)("scale(1 0.01)"))).Put("transform-origin", ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_2609)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_2610)))).S("px").End()))).V, spillG_1487);
pd_2612 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", Call(r2_20, V.Undef, ((V)(x_2609)))).Put("cy", Call(r2_20, V.Undef, ((V)((y0_2610 + 50D))))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#8fd6ff"))).Put("opacity", ((V)(0.7))).V, spillG_1487);
InvokeC(GetC(fx_1498, "spills", ref _ic[931]), "push", ref _ic[932], NewObj(3).Put("e", e_2611).Put("pd", pd_2612).Put("dl", ((V)((0.12 + (ToNum(i_2607) * 0.07))))).V);
return default;
}, 2, "", true));
}
InvokeC(friends_641, "forEach", ref _ic[942], Fn((V _arrowThis2628, int _argc2621, V fr_2627, V _a2624, V _a2625, V _a2626, V[] _rest2622) => {
Set(fr_2627, "pud", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(6).Put("cx", GetC(fr_2627, "x", ref _ic[935])).Put("cy", (Truthy(GetC(fr_2627, "in", ref _ic[937])) ? ((V)((-99D))) : Add(GetC(fr_2627, "y", ref _ic[936]), ((V)(2D))))).Put("rx", ((V)(1D))).Put("ry", ((V)(1D))).Put("fill", ((V)("#8fd6ff"))).Put("opacity", ((V)(0.75))).V));
InvokeC(scB_586, "insertBefore", ref _ic[939], GetC(fr_2627, "pud", ref _ic[938]), water_1474);
Set(fr_2627, "slap", Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("d", ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z"))).Put("fill", ((V)("#a6e3ff"))).Put("stroke", ((V)("#1a5fb0"))).Put("stroke-width", ((V)(2.2))).Put("opacity", ((V)(0D))).Put("transform", ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_2627, "x", ref _ic[940])).S(" ").N((ToNum(GetC(fr_2627, "y", ref _ic[941])) - 40D)).S(")").End()))).V, scF_594));
return default;
}, 1, "", true));
U0_1543 = 0.04;
F0_1544 = ((CV_1511 >= 1D) ? 0.72 : 0.66);
F1_1545 = (F0_1544 + ((CV_1511 >= 1D) ? 0.26 : 0.24));
CR0_1546 = U0_1543;
CR1_1547 = F1_1545;
CBR_1548 = (F0_1544 - 0.12);
CH_1549 = (CR1_1547 + ((CV_1511 >= 1D) ? (0.12 + (0.08 * km_1505)) : 0.1));
CD_1550 = (CH_1549 + ((CV_1511 >= 1D) ? 0.55 : 0.5));
CTOP_1551 = (-30D);
cvId_1552 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1517, V.Undef)) * 1000000D))).End()));
cvG_1553 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, scF_594);
lensG_1554 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_594);
Set(cvG_1553, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1552).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1552).S("c\"><path/></clipPath></defs>").End())));
cvClip_1555 = InvokeC(cvG_1553, "querySelector", ref _ic[943], ((V)("clipPath path")));
cvBody_1556 = Call(S_17, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1552).S("g)").End()))).V, cvG_1553);
cvIn_1557 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("clip-path", ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1552).S("c)").End()))).V, cvG_1553);
cvLight_1558 = Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#a6e3ff"))).Put("opacity", ((V)(0.35))).V, cvIn_1557);
cvFoam_1559 = Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(9D))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, cvG_1553);
cvEdge_1560 = Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", WO_1502).Put("stroke-width", ((V)(3D))).Put("stroke-linejoin", ((V)("round"))).V, cvG_1553);
cvRim_1561 = Call(S_17, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(5D))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.7))).V, cvIn_1557);
caus_1562 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(((CV_1511 > 0D) ? 7D : 0D))))).V, "map", ref _ic[944], Fn((V _arrowThis2635, int _argc2629, V _a2631, V _a2632, V _a2633, V _a2634, V[] _rest2630) => {
return NewObj(4).Put("e", Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1517, V.Undef)) * 70D)))))).Put("ry", Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1517, V.Undef)) * 18D)))))).Put("fill", ((V)("#a6e3ff"))).Put("opacity", ((V)(0.3))).V, cvIn_1557)).Put("x", ((V)((ToNum(Call(Rq_1517, V.Undef)) * ToNum(W_569))))).Put("y", ((V)((30D + (ToNum(Call(Rq_1517, V.Undef)) * (ToNum(H_570) - 60D)))))).Put("vx", ((V)(((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 70D)))).V;
}, 0, "", true));
bubs_1563 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(((CV_1511 > 0D) ? 16D : 0D))))).V, "map", ref _ic[945], Fn((V _arrowThis2642, int _argc2636, V _a2638, V _a2639, V _a2640, V _a2641, V[] _rest2637) => {
return NewObj(5).Put("e", Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("r", Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1517, V.Undef)) * 6D)))))).Put("fill", ((V)("#ffffff"))).Put("fill-opacity", ((V)(0.25))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.6))).V, cvIn_1557)).Put("x", ((V)((ToNum(Call(Rq_1517, V.Undef)) * ToNum(W_569))))).Put("y", ((V)((ToNum(H_570) * (0.3 + (ToNum(Call(Rq_1517, V.Undef)) * 0.9)))))).Put("vy", ((V)((-(70D + (ToNum(Call(Rq_1517, V.Undef)) * 150D)))))).Put("ph", ((V)((ToNum(Call(Rq_1517, V.Undef)) * 6D)))).V;
}, 0, "", true));
strk_1564 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(((CV_1511 > 0D) ? 6D : 0D))))).V, "map", ref _ic[946], Fn((V _arrowThis2649, int _argc2643, V _a2645, V _a2646, V _a2647, V _a2648, V[] _rest2644) => {
return NewObj(4).Put("e", Call(S_17, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(3D))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.45))).V, cvIn_1557)).Put("x", ((V)((ToNum(Call(Rq_1517, V.Undef)) * ToNum(W_569))))).Put("y", ((V)((ToNum(H_570) * ToNum(Call(Rq_1517, V.Undef)))))).Put("l", ((V)((40D + (ToNum(Call(Rq_1517, V.Undef)) * 70D))))).V;
}, 0, "", true));
nB_1565 = 7D;
blg_1566 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(nB_1565)))).V, "map", ref _ic[947], Fn((V _arrowThis2658, int _argc2650, V __2656, V i_2657, V _a2654, V _a2655, V[] _rest2651) => {
return NewObj(3).Put("u", ((V)((ToNum(Add(Add(i_2657, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 0.3))))) / nB_1565)))).Put("r", ((V)(((0.56 + (ToNum(Call(Rq_1517, V.Undef)) * 0.12)) / nB_1565)))).Put("A", ((V)((28D + (ToNum(Call(Rq_1517, V.Undef)) * 22D))))).V;
}, 2, "", true));
fng_1567 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(3D)))).V, "map", ref _ic[949], Fn((V _arrowThis2668, int _argc2659, V __2665, V i_2666, V a_2667, V _a2664, V[] _rest2660) => {
return NewObj(3).Put("u", ((V)((ToNum(Add(Add(i_2666, ((V)(0.3))), ((V)((ToNum(Call(Rq_1517, V.Undef)) * 0.4))))) / ToNum(GetC(a_2667, "length", ref _ic[948])))))).Put("w", ((V)((11D + (ToNum(Call(Rq_1517, V.Undef)) * 5D))))).Put("L", ((V)((62D + (ToNum(Call(Rq_1517, V.Undef)) * 30D))))).V;
}, 3, "", true));
hmp_1568 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(9D)))).V, "map", ref _ic[950], Fn((V _arrowThis2677, int _argc2669, V __2675, V i_2676, V _a2673, V _a2674, V[] _rest2670) => {
return NewObj(3).Put("u", ((V)((ToNum(Add(Add(i_2676, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 0.3))))) / 9D)))).Put("r", ((V)(((0.56 + (ToNum(Call(Rq_1517, V.Undef)) * 0.1)) / 9D)))).Put("A", ((V)((9D + (ToNum(Call(Rq_1517, V.Undef)) * 9D))))).V;
}, 2, "", true));
fdr_1569 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(((CV_1511 >= 1D) ? 14D : ((CV_1511 > 0D) ? 7D : 0D)))))).V, "map", ref _ic[952], Fn((V _arrowThis2684, int _argc2678, V _a2680, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
V g_2685 = default;
double r_2686 = 0;
g_2685 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, cvG_1553);
r_2686 = (5D + (ToNum(Call(Rq_1517, V.Undef)) * 9D));
InvokeC(cvG_1553, "insertBefore", ref _ic[951], g_2685, cvBody_1556);
Set(g_2685, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2686)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2686 * 1.25))))).S("\" fill=\"").V(WB_1503).S("\" stroke=\"").V(WO_1502).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2686 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2686) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2686) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())));
return NewObj(5).Put("g", g_2685).Put("x", ((V)(((CV_1511 >= 1D) ? (20D + (ToNum(Call(Rq_1517, V.Undef)) * (ToNum(W_569) - 40D))) : (PX_1463 + (((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 0.6) * ToNum(W_569))))))).Put("t0", ((V)(((F0_1544 - 0.14) + (ToNum(Call(Rq_1517, V.Undef)) * 0.14))))).Put("v", ((V)((700D + (ToNum(Call(Rq_1517, V.Undef)) * 300D))))).Put("on", ((V)(0D))).V;
return default;
}, 0, "", true));
cspr_1570 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(((CV_1511 >= 1D) ? 26D : ((CV_1511 > 0D) ? 12D : 0D)))))).V, "map", ref _ic[953], Fn((V _arrowThis2693, int _argc2687, V _a2689, V _a2690, V _a2691, V _a2692, V[] _rest2688) => {
return NewObj(2).Put("e", Call(S_17, V.Undef, ((V)("circle")), NewObj(5).Put("r", Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1517, V.Undef)) * 6D)))))).Put("cy", ((V)((-99D)))).Put("fill", WB_1503).Put("stroke", WO_1502).Put("stroke-width", ((V)(2D))).V, cvG_1553)).Put("on", ((V)(0D))).V;
}, 0, "", true));
nL_1571 = ((CV_1511 >= 1D) ? Round((6D + (4D * km_1505))) : ((CV_1511 > 0D) ? 4D : (Truthy(LENS_1512) ? 11D : 0D)));
eTop_1572 = Fn((V _arrowThis2701, int _argc2694, V y0_2700, V _a2697, V _a2698, V _a2699, V[] _rest2695) => {
return ((V)((CH_1549 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_2700) - CTOP_1551) / (ToNum(Add(H_570, ((V)(110D)))) - CTOP_1551)))), ((V)(0D)), ((V)(1D))))) * (CD_1550 - CH_1549)))));
}, 1, "", true);
lens_1573 = InvokeC(new ArrBuilder().Spread(Call(G("Array"), V.Undef, ((V)(nL_1571)))).V, "map", ref _ic[955], Fn((V _arrowThis2710, int _argc2702, V __2708, V i_2709, V _a2706, V _a2707, V[] _rest2703) => {
double r_2711 = 0;
V g_2712 = default;
double y0_2713 = 0;
r_2711 = (Truthy(LENS_1512) ? (15D + (ToNum(Call(Rq_1517, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1517, V.Undef)) * 12D)));
g_2712 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("opacity", ((V)(0D))).V, lensG_1554);
y0_2713 = ((CV_1511 >= 1D) ? (16D + (ToNum(Call(Rq_1517, V.Undef)) * (ToNum(H_570) - 66D))) : ((CV_1511 > 0D) ? ((ToNum(H_570) * 0.22) + ((ToNum(Call(Rq_1517, V.Undef)) * ToNum(H_570)) * 0.5)) : ((ToNum(H_570) * 0.1) + (ToNum(Call(Rq_1517, V.Undef)) * ((ToNum(H_570) * 0.8) - 50D)))));
Set(g_2712, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2711)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_2711)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2711 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_2711 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2711) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())));
return NewObj(10).Put("g", g_2712).Put("tr", GetC(g_2712, "firstChild", ref _ic[954])).Put("r", ((V)(r_2711))).Put("x", ((V)((((CV_1511 > 0D) && (CV_1511 < 1D)) ? (PX_1463 + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1517, V.Undef)) * (ToNum(W_569) - 60D))))))).Put("y0", ((V)(y0_2713))).Put("ta", ((CV_1511 >= 1D) ? Call(eTop_1572, V.Undef, ((V)(y0_2713))) : ((V)(((CV_1511 > 0D) ? ((CH_1549 + 0.06) + (ToNum(Call(Rq_1517, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1517, V.Undef)) * 0.32))))))).Put("v0", ((V)((8D + (ToNum(Call(Rq_1517, V.Undef)) * 14D))))).Put("a", ((V)((40D + (ToNum(Call(Rq_1517, V.Undef)) * 110D))))).Put("ph", ((V)((ToNum(Call(Rq_1517, V.Undef)) * 6D)))).Put("life", ((V)((1D + (ToNum(Call(Rq_1517, V.Undef)) * 0.8))))).V;
return default;
}, 2, "", true));
cvSfx_1574 = 0D;
cvHit_1575 = 0D;
cvB_1576 = NewObj(4).Put("x", ((V)(PX_1463))).Put("y", ((V)(WY_1469))).Put("bw", ((V)(150D))).Put("top", ((V)(WY_1469))).V;
shakeOff_1580 = Fn((V _arrowThis2723, int _argc2714, V fr_2720, V q_2721, V E_2722, V _a2719, V[] _rest2715) => {
double s_2724 = 0;
double dec_2725 = 0;
s_2724 = (ToNum(q_2721) / 0.55);
dec_2725 = (1D - s_2724);
Set(E_2722, "spin", Add((GetC(E_2722, "spin", ref _ic[956]) is var _t2726 && Truthy(_t2726) ? _t2726 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_2721) * ToNum(TAU_22)) * 6.5))) * dec_2725)))));
Set(E_2722, "sq", Add((GetC(E_2722, "sq", ref _ic[957]) is var _t2727 && Truthy(_t2727) ? _t2727 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_2721) * ToNum(TAU_22)) * 13D))) * dec_2725)))));
Set(E_2722, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_2721) * ToNum(TAU_22)) * 6.5))))));
Set(E_2722, "earR", ((V)((-ToNum(GetC(E_2722, "earL", ref _ic[958]))))));
Set(E_2722, "close", ((V)(1D)));
Set(E_2722, "open", ((V)(0.3)));
Set(fr_2720, "flT", ((V)((ToNum((GetC(fr_2720, "flT", ref _ic[959]) is var _t2728 && Truthy(_t2728) ? _t2728 : ((V)(0D)))) - (1D / 60D)))));
if ((LeN(GetC(fr_2720, "flT", ref _ic[960]), 0D) && (s_2724 < 0.85))) {
double dir_2729 = 0;
Set(fr_2720, "flT", ((V)(0.03)));
dir_2729 = (LtN(Call(Rq_1517, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1529, V.Undef, Add(Add(GetC(fr_2720, "x", ref _ic[961]), (GetC(fr_2720, "dx", ref _ic[962]) is var _t2730 && Truthy(_t2730) ? _t2730 : ((V)(0D)))), ((V)((dir_2729 * 16D)))), ((V)(((Truthy(GetC(fr_2720, "in", ref _ic[964])) ? (WY_1469 - 24D) : (ToNum(GetC(fr_2720, "y", ref _ic[963])) - 44D)) + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 30D)))), ((V)((dir_2729 * (120D + (ToNum(Call(Rq_1517, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1517, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1517, V.Undef)) * 3D)))), (Truthy(GetC(fr_2720, "in", ref _ic[966])) ? ((V)((WY_1469 + 4D))) : Add(GetC(fr_2720, "y", ref _ic[965]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1581 = Fn((V _arrowThis2741, int _argc2731, V fr_2737, V q_2738, V E_2739, V i_2740, V[] _rest2732) => {
double hp_2742 = 0;
double dn_2743 = 0;
hp_2742 = (Truthy(GetC(fr_2737, "in", ref _ic[967])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2738) * ToNum(TAU_22)) / 0.5))), i_2740)))));
dn_2743 = (Truthy(GetC(fr_2737, "in", ref _ic[968])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2738) * ToNum(TAU_22)) / 0.5))), i_2740))))));
Object_assign(E_2739, NewObj(11).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("close", ((V)(1D))).Put("open", ((V)(0.8))).Put("blush", ((V)(0.6))).Put("lift", ((V)((12D * hp_2742)))).Put("sq", ((V)((((-0.12) * hp_2742) + (0.13 * dn_2743))))).Put("lean", ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2738) * 9D))), i_2740))))))).Put("armL", ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2738) * 14D))), i_2740)))))))).Put("armR", ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2738) * 14D))), i_2740)))))))).Put("lx", ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1470 - ToNum(GetC(fr_2737, "x", ref _ic[969]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))).V);
return default;
}, 4, "", true);
shakeG_1582 = Arr(scB_586, scF_594);
return NewObj(1).Put("update", Fn((V _self2744, int _argc2745, V dt_2751, V t_2752, V _a2749, V _a2750, V[] _rest2746) => {
double ts_2753 = 0;
V meY_2754 = default;
if (_self2744.IsNullish) _self2744 = GlobalV;
ts_2753 = ((ToNum(t_2752) - ToNum(T0p_1494)) / 1000D);
InvokeC(pre_1499, "update", ref _ic[970], t_2752, dt_2751, hit_1501);
if (Truthy(BIGs_1500)) {
InvokeC(BIGs_1500, "frame", ref _ic[971], t_2752, dt_2751);
}
if (!(Truthy(hit_1501))) {
V u_2755 = default;
V y_2756 = default;
u_2755 = Call(cl_18, V.Undef, ((V)(((ToNum(t_2752) - ToNum(fallAt_1496)) / (ToNum(hitAt_1497) - ToNum(fallAt_1496))))), ((V)(0D)), ((V)(1D)));
y_2756 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1469 + 48D))), ((V)((ToNum(u_2755) * ToNum(u_2755)))));
InvokeC(me_636, "set", ref _ic[972], ((V)(LX_1470)), y_2756, ((V)(128D)));
InvokeC(me_636, "rot", ref _ic[973], ((V)((4D * FdLibm.Sin((ts_2753 * 9D))))), ((V)(50D)), ((V)(62D)));
InvokeC(me_636, "pose", ref _ic[974], NewObj(6).Spread(Call(HUP_645, V.Undef, ((V)(ts_2753)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1490 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1490 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_2753 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_2753 * 19D))))))).V);
InvokeC(me_636, "hide", ref _ic[975], (Lt(t_2752, fallAt_1496) ? V.True : V.False));
if (Ge(t_2752, hitAt_1497)) {
hit_1501 = (true ? V.True : V.False);
InvokeC(pre_1499, "commit", ref _ic[976]);
Call(boom_1585, V.Undef, t_2752);
if (Truthy(BIGs_1500)) {
InvokeC(BIGs_1500, "afterBoom", ref _ic[977]);
}
}
} else {
double u_2757 = 0;
u_2757 = ((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D);
InvokeC(me_636, "rot", ref _ic[978], ((V)(0D)));
InvokeC(GetIdx(rings_1485, 0D), "setAttribute", ref _ic[979], ((V)("opacity")), ((V)(((u_2757 < POP_1516) ? 0D : 0.85))));
if ((u_2757 < HSTOP_1506)) {
InvokeC(me_636, "hide", ref _ic[980], (false ? V.True : V.False));
InvokeC(me_636, "set", ref _ic[981], ((V)(LX_1470)), ((V)((WY_1469 + 30D))), ((V)(128D)));
InvokeC(me_636, "pose", ref _ic[982], NewObj(6).Put("sit", ((V)(1D))).Put("sq", ((V)(0.22))).Put("armL", ((V)(12D))).Put("armR", ((V)(12D))).Put("close", ((V)(0.8))).Put("hap", ((V)(1D))).V);
} else {
if ((u_2757 < POP_1516)) {
InvokeC(me_636, "hide", ref _ic[983], (true ? V.True : V.False));
} else {
double q_2758 = 0;
V E_2759 = default;
q_2758 = (u_2757 - POP_1516);
E_2759 = NewObj(2).Put("sit", ((V)(1D))).Put("wet", ((V)(1D))).V;
InvokeC(me_636, "hide", ref _ic[984], (false ? V.True : V.False));
InvokeC(me_636, "set", ref _ic[985], ((V)(LX_1470)), ((V)((((WY_1469 + 36D) + (FdLibm.Sin((u_2757 * 3D)) * 2D)) + ((q_2758 < 0.22) ? ((0.22 - q_2758) * 60D) : 0D)))), ((V)(128D)));
if ((q_2758 < 0.22)) {
Object_assign(E_2759, NewObj(6).Put("sq", ((V)((-0.22)))).Put("hap", ((V)(1D))).Put("open", ((V)(0.9))).Put("close", ((V)(0.6))).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).V);
} else {
if ((q_2758 < 0.34)) {
Object_assign(E_2759, NewObj(2).Put("sq", ((V)(((0.2 * (0.34 - q_2758)) / 0.12)))).Put("open", ((V)(0.8))).V);
} else {
if ((q_2758 < 0.89)) {
Call(shakeOff_1580, V.Undef, (GetC(me_636, "fr", ref _ic[986]) is var _t2760 && Truthy(_t2760) ? _t2760 : Set(me_636, "fr", NewObj(2).Put("x", ((V)(LX_1470))).Put("in", ((V)(1D))).V)), ((V)((q_2758 - 0.34))), E_2759);
} else {
Call(laugh_1581, V.Undef, NewObj(2).Put("x", ((V)((LX_1470 - 1D)))).Put("in", ((V)(1D))).V, ((V)((q_2758 - 0.89))), E_2759, ((V)(0D)));
}
}
}
InvokeC(me_636, "pose", ref _ic[987], E_2759);
}
}
}
if (Truthy(hit_1501)) {
double u_2761 = 0;
V wy_2762 = default;
V sh_2763 = default;
double sx_2764 = 0;
double sy_2765 = 0;
u_2761 = ((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D);
Call(splashUpd_1542, V.Undef, ((V)(u_2761)), dt_2751);
InvokeC(GetC(fx_1498, "sheets", ref _ic[993]), "forEach", ref _ic[994], Fn((V _arrowThis2773, int _argc2766, V q_2772, V _a2769, V _a2770, V _a2771, V[] _rest2767) => {
V w_2774 = default;
V fade_2775 = default;
w_2774 = Call(cl_18, V.Undef, ((V)(((u_2761 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_2775 = Call(cl_18, V.Undef, ((V)((1D - ((u_2761 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2772, "e", ref _ic[989]), "setAttribute", ref _ic[990], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2772, "len", ref _ic[988])) * ToNum(w_2774)))))).S(" 999").End())));
InvokeC(GetC(q_2772, "e", ref _ic[991]), "setAttribute", ref _ic[992], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2775))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1498, "spills", ref _ic[1004]), "forEach", ref _ic[1005], Fn((V _arrowThis2783, int _argc2776, V q_2782, V _a2779, V _a2780, V _a2781, V[] _rest2777) => {
V w_2784 = default;
V fade_2785 = default;
w_2784 = Call(cl_18, V.Undef, ((V)(((u_2761 - ToNum(GetC(q_2782, "dl", ref _ic[995]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_2785 = Call(cl_18, V.Undef, ((V)((1D - ((u_2761 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2782, "e", ref _ic[996]), "setAttribute", ref _ic[997], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_2784)))))).S(")").End())));
InvokeC(GetC(q_2782, "e", ref _ic[998]), "setAttribute", ref _ic[999], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2785))))));
InvokeC(GetC(q_2782, "pd", ref _ic[1000]), "setAttribute", ref _ic[1001], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_2784)) * ToNum(Add(((V)(0.5)), k_1459))))))));
InvokeC(GetC(q_2782, "pd", ref _ic[1002]), "setAttribute", ref _ic[1003], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_2784)) * ToNum(Add(((V)(0.5)), k_1459))))))));
return default;
}, 1, "", true));
if (GtN(k_1459, 0.45)) {
V fw_2786 = default;
double fe_2787 = 0;
fw_2786 = Call(cl_18, V.Undef, ((V)(((u_2761 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_2787 = (1D - Pow((1D - ToNum(fw_2786)), 3D));
InvokeC(flood_1479, "setAttribute", ref _ic[1006], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1465 + 10D) + ((120D + (320D * (ToNum(k_1459) - 0.45))) * fe_2787))))));
InvokeC(flood_1479, "setAttribute", ref _ic[1007], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1466 * 0.8) + ((14D + (40D * (ToNum(k_1459) - 0.45))) * fe_2787))))));
InvokeC(flood_1479, "setAttribute", ref _ic[1008], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_2786) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_2761 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1459, 0.5) && (u_2761 > 0.55)) && (u_2761 < 2.2))) {
Set(st_646, "rainT", ((V)((ToNum((GetC(st_646, "rainT", ref _ic[1009]) is var _t2788 && Truthy(_t2788) ? _t2788 : ((V)(0D)))) - ToNum(dt_2751)))));
if (LeN(GetC(st_646, "rainT", ref _ic[1010]), 0D)) {
Set(st_646, "rainT", ((V)(0.03)));
Invoke(ctx_566, "burst", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[1011])) * ToNum(W_569)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1459)))))), NewObj(6).Put("v", ((V)(80D))).Put("dir", ((V)((System.Math.PI / 2D)))).Put("spread", ((V)(0.3))).Put("life", ((V)(1.4))).Put("g", ((V)(600D))).Put("k", Add(((V)(1.2)), k_1459)).V);
}
}
wy_2762 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_2761 * 12D)) * ToNum(k_1459)) * 5D) * FdLibm.Exp(((-u_2761) * 1.6))) + ((Max(0D, (ToNum(k_1459) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_2761 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1474, "setAttribute", ref _ic[1012], ((V)("transform")), wy_2762);
InvokeC(waterF_1483, "setAttribute", ref _ic[1013], ((V)("transform")), wy_2762);
InvokeC(Arr(duckG_1477, ballG_1478), "forEach", ref _ic[1015], Fn((V _arrowThis2797, int _argc2789, V g_2795, V i_2796, V _a2793, V _a2794, V[] _rest2790) => {
double bx_2798 = 0;
double by_2799 = 0;
bx_2798 = ((((Truthy(i_2796) ? 1D : (-1D)) * 18D) * ToNum(k_1459)) * Min(1D, (u_2761 * 3D)));
by_2799 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_2761 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1459)))) * (GtN(k_1459, 0.4) ? 1D : 0.3));
InvokeC(g_2795, "setAttribute", ref _ic[1014], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_2796) ? (PX_1463 + 122D) : (PX_1463 - 112D)) + bx_2798))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1469 + 2D) + by_2799))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_2799 * (Truthy(i_2796) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_2763 = Add(((u_2761 < HSTOP_1506) ? GetC(st_646, "shake", ref _ic[1016]) : ((V)((ToNum(GetC(st_646, "shake", ref _ic[1017])) * FdLibm.Exp(((-(u_2761 - HSTOP_1506)) * 5D)))))), ((V)((((CV_1511 > 0D) && ((u_2761 - HSTOP_1506) > CR1_1547)) ? (((CV_1511 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_2761 - HSTOP_1506) - CR1_1547)) * 8D))) : 0D))));
sx_2764 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[1018])) - 0.5) * ToNum(sh_2763));
sy_2765 = ((ToNum(InvokeC(G("Math"), "random", ref _ic[1019])) - 0.5) * ToNum(sh_2763));
InvokeC(shakeG_1582, "forEach", ref _ic[1021], Fn((V _arrowThis2807, int _argc2800, V g_2806, V _a2803, V _a2804, V _a2805, V[] _rest2801) => {
return InvokeC(g_2806, "setAttribute", ref _ic[1020], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_2764)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_2765)))).S(")").End())));
}, 1, "", true));
Set(GetC(GetC(ctx_566, "crl", ref _ic[1022]), "style", ref _ic[1023]), "transform", ((V)((GtN(sh_2763, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_2764 / ToNum(W_569)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_2765 / ToNum(H_570)) * 100D))))).S("%)").End() : ""))));
}
meY_2754 = (!(Truthy(hit_1501)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1469 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2752) - ToNum(fallAt_1496)) / (ToNum(hitAt_1497) - ToNum(fallAt_1496))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1469)));
InvokeC(friends_641, "forEach", ref _ic[1083], Fn((V _arrowThis2816, int _argc2808, V fr_2814, V i_2815, V _a2812, V _a2813, V[] _rest2809) => {
V c_2817 = default;
V sd_2818 = default;
double ph_2819 = 0;
V wetK_2820 = default;
V E_2821 = default;
V dx_2822 = default;
V dy_2823 = default;
V rot_2824 = default;
double u_2825 = 0;
double qh_2826 = 0;
c_2817 = GetC(fr_2814, "c", ref _ic[1024]);
sd_2818 = GetC(fr_2814, "side", ref _ic[1025]);
ph_2819 = (ToNum(i_2815) * 1.7);
wetK_2820 = (GetC(fr_2814, "in", ref _ic[1026]) is var _t2827 && Truthy(_t2827) ? _t2827 : (GeN(k_1459, 0.3) ? V.True : V.False));
E_2821 = V.Undef;
dx_2822 = ((V)(0D));
dy_2823 = ((V)(0D));
rot_2824 = ((V)(0D));
u_2825 = (Truthy((hit_1501 is var _t2828 && !Truthy(_t2828) ? _t2828 : (IsFiniteV(GetC(fr_2814, "hitAt", ref _ic[1028])) ? V.True : V.False))) ? ((ToNum(t_2752) - ToNum(GetC(fr_2814, "hitAt", ref _ic[1027]))) / 1000D) : (-1D));
qh_2826 = (Truthy(hit_1501) ? ((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D) : (-1D));
if (((!(Truthy(hit_1501)) || (u_2825 < 0D)) || !(Truthy(GetC(fr_2814, "wetOn", ref _ic[1029]))))) {
if (Truthy((hit_1501 is var _t2829 && !Truthy(_t2829) ? _t2829 : (!(Truthy(wetK_2820)) ? V.True : V.False)))) {
Call(laugh_1581, V.Undef, fr_2814, ((V)(qh_2826)), (E_2821 = NewObj(0).V), i_2815);
if ((qh_2826 < POP_1516)) {
Object_assign(E_2821, NewObj(4).Put("close", ((V)(0D))).Put("open", ((V)(0.9))).Put("ly", ((V)((-0.2)))).Put("lx", Call(cl_18, V.Undef, ((V)(((LX_1470 - ToNum(GetC(fr_2814, "x", ref _ic[1030]))) / 260D))), ((V)((-1D))), ((V)(1D)))).V);
}
} else {
V brace_2830 = default;
double hp_2831 = 0;
V lu_2832 = default;
brace_2830 = (Truthy(wetK_2820) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1501) ? (((CV_1511 >= 1D) && !(Truthy(GetC(fr_2814, "in", ref _ic[1032])))) ? ((((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D) - HSTOP_1506) - CBR_1548) : (0.3 + ((ToNum(t_2752) - ToNum(GetC(fr_2814, "hitAt", ref _ic[1031]))) / 1000D))) : (((CV_1511 >= 1D) && !(Truthy(GetC(fr_2814, "in", ref _ic[1033])))) ? (-1D) : (((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_2831 = Max(0D, FdLibm.Sin(((ts_2753 * 10D) + ph_2819)));
lu_2832 = (Truthy(((hit_1501 is var _t2833 && !Truthy(_t2833) ? _t2833 : ((CV_1511 > 0D) ? V.True : V.False)) is var _t2834 && !Truthy(_t2834) ? _t2834 : (!(Truthy(GetC(fr_2814, "in", ref _ic[1034]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_2752) - ToNum(hitAt_1497)) / 1000D) - HSTOP_1506) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_2821 = NewObj(12).Put("lx", Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1470 - ToNum(GetC(fr_2814, "x", ref _ic[1035]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1463 - ToNum(GetC(fr_2814, "x", ref _ic[1036]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_2832)).Put("ly", ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_2754) - (ToNum(GetC(fr_2814, "y", ref _ic[1037])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_2832)) * (1D - ToNum(brace_2830)))))).Put("hap", ((V)(((1D - ToNum(brace_2830)) * (1D - ToNum(lu_2832)))))).Put("smile", ((V)(((1D - ToNum(brace_2830)) * (1D - ToNum(lu_2832)))))).Put("open", ((V)((((0.6 + (0.4 * ToNum(lu_2832))) * (1D - ToNum(brace_2830))) + (0.35 * ToNum(brace_2830)))))).Put("close", ((V)((0.95 * ToNum(brace_2830))))).Put("sit", ((V)((Truthy(GetC(fr_2814, "in", ref _ic[1038])) ? 1D : 0D)))).Put("armL", ((V)((150D + (25D * FdLibm.Sin(((ts_2753 * 10D) + ph_2819))))))).Put("armR", ((V)((150D - (25D * FdLibm.Sin(((ts_2753 * 10D) + ph_2819))))))).Put("lift", ((V)((Truthy(GetC(fr_2814, "in", ref _ic[1039])) ? 0D : (((9D * hp_2831) * (1D - ToNum(brace_2830))) * (1D - (0.7 * ToNum(lu_2832)))))))).Put("sq", ((V)((((Truthy(GetC(fr_2814, "in", ref _ic[1040])) ? (0.04 * FdLibm.Sin(((ts_2753 * 9D) + ph_2819))) : ((hp_2831 > 0.15) ? ((-0.08) * hp_2831) : ((0.12 * (0.15 - hp_2831)) / 0.15))) * (1D - ToNum(brace_2830))) + (0.2 * ToNum(brace_2830)))))).Put("lean", ((V)((((Truthy(GetC(fr_2814, "in", ref _ic[1041])) ? (6D * FdLibm.Sin(((ts_2753 * 7D) + ph_2819))) : 0D) * (1D - ToNum(brace_2830))) + ((9D * ToNum(sd_2818)) * ToNum(brace_2830)))))).V;
}
} else {
if (Truthy(GetC(fr_2814, "in", ref _ic[1042]))) {
E_2821 = NewObj(2).Put("sit", ((V)(1D))).Put("wet", ((V)(1D))).V;
if (Truthy(GetC(fr_2814, "knock", ref _ic[1043]))) {
double F_2835 = 0;
double Hf_2836 = 0;
F_2835 = (0.55 + (0.45 * Min(1D, ToNum(k_1459))));
Hf_2836 = (80D + (220D * ToNum(k_1459)));
if ((u_2825 < F_2835)) {
double a_2837 = 0;
a_2837 = (u_2825 / F_2835);
dy_2823 = ((V)(((((-Hf_2836) * 4D) * a_2837) * (1D - a_2837))));
rot_2824 = ((V)(((16D * ToNum(sd_2818)) * FdLibm.Sin((a_2837 * System.Math.PI)))));
Object_assign(E_2821, NewObj(8).Put("sq", ((V)(((a_2837 < 0.5) ? ((-0.24) * (1D - (2D * a_2837))) : ((-0.14) * ((2D * a_2837) - 1D)))))).Put("spin", ((V)(((720D * a_2837) * ToNum(sd_2818))))).Put("open", ((V)(1D))).Put("close", ((V)(0D))).Put("hap", ((V)((((a_2837 > 0.25) && (a_2837 < 0.75)) ? 1D : 0D)))).Put("armL", ((V)((160D + (40D * FdLibm.Sin((u_2825 * 30D))))))).Put("armR", ((V)((160D - (40D * FdLibm.Sin((u_2825 * 30D))))))).Put("ly", ((V)(((a_2837 < 0.5) ? (-0.6) : 0.4)))).V);
} else {
double q_2838 = 0;
q_2838 = (u_2825 - F_2835);
if (!(Truthy(GetC(fr_2814, "dunk", ref _ic[1044])))) {
Set(fr_2814, "dunk", ((V)(1D)));
Call(land_1532, V.Undef, GetC(fr_2814, "x", ref _ic[1045]), ((V)((WY_1469 + 2D))));
Call(land_1532, V.Undef, ((V)((ToNum(GetC(fr_2814, "x", ref _ic[1046])) - 20D))), ((V)((WY_1469 + 4D))));
{
double j_2839 = 0;
j_2839 = 0D;
while (true) {
if (!((j_2839 < 10D))) break;
double a2_2841 = 0;
double sp_2842 = 0;
a2_2841 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1517, V.Undef)) - 0.5) * 2.2));
sp_2842 = (140D + (ToNum(Call(Rq_1517, V.Undef)) * 160D));
Call(spawn_1529, V.Undef, Add(GetC(fr_2814, "x", ref _ic[1047]), ((V)((FdLibm.Cos(a2_2841) * 10D)))), ((V)((WY_1469 - 4D))), ((V)((FdLibm.Cos(a2_2841) * sp_2842))), ((V)((FdLibm.Sin(a2_2841) * sp_2842))), ((V)((2.5 + (ToNum(Call(Rq_1517, V.Undef)) * 3D)))), ((V)(((WY_1469 - 6D) + (ToNum(Call(Rq_1517, V.Undef)) * 20D)))));
j_2839++;
}
}
}
dy_2823 = ((V)(((q_2838 < 0.14) ? ((34D * q_2838) / 0.14) : (34D * Max(0D, (1D - ((q_2838 - 0.14) / 0.22)))))));
if ((q_2838 < 0.36)) {
Object_assign(E_2821, NewObj(3).Put("sq", ((V)(((q_2838 < 0.14) ? 0.25 : (-0.22))))).Put("close", ((V)(1D))).Put("open", ((V)(0.6))).V);
} else {
if ((q_2838 < 0.5)) {
Object_assign(E_2821, NewObj(2).Put("sq", ((V)(((0.15 * (0.5 - q_2838)) / 0.14)))).Put("open", ((V)(0.9))).V);
} else {
if ((q_2838 < 1.05)) {
Call(shakeOff_1580, V.Undef, fr_2814, ((V)((q_2838 - 0.5))), E_2821);
} else {
Call(laugh_1581, V.Undef, fr_2814, ((V)((q_2838 - 1.05))), E_2821, i_2815);
}
}
}
}
} else {
if ((u_2825 < 0.12)) {
Object_assign(E_2821, NewObj(4).Put("sq", ((V)(0.28))).Put("close", ((V)(1D))).Put("open", ((V)(0.8))).Put("lean", ((V)((8D * ToNum(sd_2818))))).V);
} else {
if ((u_2825 < 0.6)) {
Object_assign(E_2821, NewObj(5).Put("sq", ((V)((0.28 * Max(0D, (1D - ((u_2825 - 0.12) / 0.2))))))).Put("close", ((V)(1D))).Put("open", ((V)(0.5))).Put("lean", ((V)(((8D * ToNum(sd_2818)) * (1D - ((u_2825 - 0.12) / 0.48)))))).Put("htilt", ((V)((8D * FdLibm.Sin((u_2825 * 20D)))))).V);
} else {
if ((u_2825 < 1.15)) {
Call(shakeOff_1580, V.Undef, fr_2814, ((V)((u_2825 - 0.6))), E_2821);
} else {
Call(laugh_1581, V.Undef, fr_2814, ((V)((u_2825 - 1.15))), E_2821, i_2815);
}
}
}
}
InvokeC(GetK(rings_1485, (GetC(fr_2814, "ri", ref _ic[1048]) is var _t2843 && Truthy(_t2843) ? _t2843 : ((V)(1D)))), "setAttribute", ref _ic[1049], ((V)("opacity")), ((V)((LtN(dy_2823, (-12D)) ? 0D : 0.85))));
} else {
double pw_2844 = 0;
E_2821 = NewObj(1).Put("wet", ((V)(Max(0D, (1D - (Max(0D, (u_2825 - 2D)) * 0.3)))))).V;
if (Truthy(BIG_1492)) {
double D2_2845 = 0;
double GU_2846 = 0;
D2_2845 = (ToNum(sd_2818) * 34D);
GU_2846 = Max(1.2, (((CD_1550 - CR1_1547) + 0.06) + 0.45));
if ((u_2825 < 0.35)) {
double a_2847 = 0;
double e_2848 = 0;
a_2847 = (u_2825 / 0.35);
e_2848 = (1D - ((1D - a_2847) * (1D - a_2847)));
dx_2822 = ((V)((D2_2845 * e_2848)));
dy_2823 = ((V)(((-26D) * FdLibm.Sin((a_2847 * System.Math.PI)))));
rot_2824 = ((V)(((ToNum(sd_2818) * 86D) * e_2848)));
Object_assign(E_2821, NewObj(8).Put("open", ((V)(1D))).Put("wide", ((V)(1D))).Put("close", ((V)(0D))).Put("armL", ((V)((170D + (25D * FdLibm.Sin((u_2825 * 40D))))))).Put("armR", ((V)((170D - (25D * FdLibm.Sin((u_2825 * 40D))))))).Put("footL", ((V)(5D))).Put("footR", ((V)(5D))).Put("sq", ((V)((-0.12)))).V);
} else {
if ((u_2825 < GU_2846)) {
double q_2849 = 0;
q_2849 = (u_2825 - 0.35);
dx_2822 = ((V)(D2_2845));
rot_2824 = ((V)((ToNum(sd_2818) * (86D + ((7D * FdLibm.Exp(((-q_2849) * 9D))) * FdLibm.Cos((q_2849 * 30D)))))));
Object_assign(E_2821, NewObj(7).Put("close", ((V)(((q_2849 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_2849 * 5D)))))))).Put("open", ((V)(0.3))).Put("cross", ((V)(0.6))).Put("armL", ((V)((105D + (8D * FdLibm.Sin((q_2849 * 4D))))))).Put("armR", ((V)(105D))).Put("footL", ((V)((2D * FdLibm.Sin((q_2849 * 3D)))))).Put("sq", ((V)(0.05))).V);
} else {
if ((u_2825 < (GU_2846 + 0.35))) {
double a_2850 = 0;
double e_2851 = 0;
a_2850 = ((u_2825 - GU_2846) / 0.35);
e_2851 = ((a_2850 * a_2850) * (3D - (2D * a_2850)));
dx_2822 = ((V)(D2_2845));
rot_2824 = ((V)(((ToNum(sd_2818) * 86D) * (1D - e_2851))));
dy_2823 = ((V)(((-20D) * FdLibm.Sin((a_2850 * System.Math.PI)))));
Object_assign(E_2821, NewObj(4).Put("open", ((V)(0.5))).Put("armL", ((V)((120D + (50D * a_2850))))).Put("armR", ((V)((120D + (50D * a_2850))))).Put("sq", ((V)(((a_2850 < 0.5) ? (-0.1) : (0.12 * (1D - a_2850)))))).V);
} else {
if ((u_2825 < (GU_2846 + 0.9))) {
dx_2822 = ((V)(D2_2845));
Call(shakeOff_1580, V.Undef, fr_2814, ((V)(((u_2825 - GU_2846) - 0.35))), E_2821);
} else {
dx_2822 = ((V)(D2_2845));
Call(laugh_1581, V.Undef, fr_2814, ((V)(((u_2825 - GU_2846) - 0.9))), E_2821, i_2815);
if (!(Truthy(GetC(fr_2814, "said", ref _ic[1050])))) {
Set(fr_2814, "said", ((V)(1D)));
InvokeC(BIGs_1500, "say", ref _ic[1053], Add(GetC(fr_2814, "x", ref _ic[1051]), ((V)(D2_2845))), ((V)((ToNum(GetC(fr_2814, "y", ref _ic[1052])) - 150D))), ((V)((Truthy(i_2815) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_2814, "knock", ref _ic[1054]))) {
double F_2852 = 0;
double D2_2853 = 0;
F_2852 = 0.5;
D2_2853 = (ToNum(sd_2818) * (20D + (40D * ToNum(k_1459))));
if ((u_2825 < F_2852)) {
double a_2854 = 0;
a_2854 = (u_2825 / F_2852);
dx_2822 = ((V)((D2_2853 * (1D - ((1D - a_2854) * (1D - a_2854))))));
dy_2823 = ((V)(((((-(30D + (30D * ToNum(k_1459)))) * 4D) * a_2854) * (1D - a_2854))));
rot_2824 = ((V)(((ToNum(sd_2818) * 22D) * FdLibm.Sin((a_2854 * System.Math.PI)))));
Object_assign(E_2821, NewObj(7).Put("sq", ((V)((-0.18)))).Put("open", ((V)(1D))).Put("close", ((V)(0.3))).Put("armL", ((V)((170D + (30D * FdLibm.Sin((u_2825 * 35D))))))).Put("armR", ((V)((170D - (30D * FdLibm.Sin((u_2825 * 35D))))))).Put("spin", ((V)(((ToNum(sd_2818) * 260D) * a_2854)))).Put("ly", ((V)((-0.3)))).V);
} else {
double q_2855 = 0;
q_2855 = (u_2825 - F_2852);
dx_2822 = ((V)(D2_2853));
if ((q_2855 < 0.45)) {
Object_assign(E_2821, NewObj(6).Put("sit", ((V)(1D))).Put("sq", ((V)((((0.35 * FdLibm.Exp(((-q_2855) * 9D))) * FdLibm.Cos((q_2855 * 30D))) + 0.04)))).Put("spin", ((V)(((ToNum(sd_2818) * 260D) * Max(0D, (1D - (q_2855 / 0.3))))))).Put("htilt", ((V)((14D * FdLibm.Sin((q_2855 * 9D)))))).Put("close", ((V)(0.5))).Put("open", ((V)(0.35))).V);
} else {
if ((q_2855 < 1D)) {
double g_2856 = 0;
g_2856 = (q_2855 - 0.45);
Object_assign(E_2821, ((g_2856 < 0.15) ? NewObj(3).Put("sit", ((V)((1D - (g_2856 / 0.15))))).Put("sq", ((V)(0.2))).Put("close", ((V)(0.7))).V : ((g_2856 < 0.42) ? NewObj(4).Put("lift", ((V)((20D * FdLibm.Sin((((g_2856 - 0.15) / 0.27) * System.Math.PI)))))).Put("sq", ((V)((-0.1)))).Put("hap", ((V)(1D))).Put("open", ((V)(0.5))).V : NewObj(3).Put("sq", ((V)((0.18 * (1D - ((g_2856 - 0.42) / 0.13)))))).Put("hap", ((V)(1D))).Put("open", ((V)(0.4))).V)));
} else {
if ((q_2855 < 1.55)) {
Call(shakeOff_1580, V.Undef, fr_2814, ((V)((q_2855 - 1D))), E_2821);
} else {
Call(laugh_1581, V.Undef, fr_2814, ((V)((q_2855 - 1.55))), E_2821, i_2815);
}
}
}
}
} else {
double D2_2857 = 0;
D2_2857 = (ToNum(sd_2818) * (10D + (14D * ToNum(k_1459))));
if ((u_2825 < 0.1)) {
dx_2822 = ((V)((((D2_2857 * 0.4) * u_2825) / 0.1)));
Object_assign(E_2821, NewObj(4).Put("sq", ((V)(0.3))).Put("close", ((V)(1D))).Put("open", ((V)(0.9))).Put("lean", ((V)((12D * ToNum(sd_2818))))).V);
} else {
if ((u_2825 < 0.6)) {
double a_2858 = 0;
a_2858 = ((u_2825 - 0.1) / 0.5);
dx_2822 = ((V)((D2_2857 * (0.4 + (0.6 * (1D - ((1D - a_2858) * (1D - a_2858))))))));
Object_assign(E_2821, NewObj(7).Put("lift", ((V)((8D * FdLibm.Sin((Min(1D, (a_2858 * 1.6)) * System.Math.PI)))))).Put("sq", ((V)(((a_2858 < 0.3) ? (-0.12) : (0.1 * (1D - a_2858)))))).Put("close", ((V)(1D))).Put("open", ((V)(0.6))).Put("lean", ((V)(((12D * ToNum(sd_2818)) * (1D - a_2858))))).Put("armL", ((V)(160D))).Put("armR", ((V)(160D))).V);
} else {
if ((u_2825 < 1.15)) {
dx_2822 = ((V)(D2_2857));
Call(shakeOff_1580, V.Undef, fr_2814, ((V)((u_2825 - 0.6))), E_2821);
} else {
dx_2822 = ((V)(D2_2857));
Call(laugh_1581, V.Undef, fr_2814, ((V)((u_2825 - 1.15))), E_2821, i_2815);
}
}
}
}
}
pw_2844 = (ToNum(Call(cl_18, V.Undef, ((V)((u_2825 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1459))));
InvokeC(GetC(fr_2814, "pud", ref _ic[1055]), "setAttribute", ref _ic[1056], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_2844))))));
InvokeC(GetC(fr_2814, "pud", ref _ic[1057]), "setAttribute", ref _ic[1058], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_2844))))));
InvokeC(GetC(fr_2814, "pud", ref _ic[1060]), "setAttribute", ref _ic[1061], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_2814, "x", ref _ic[1059]), ((V)((ToNum(dx_2822) * 0.5))))));
}
}
if (Truthy(((GetC(fr_2814, "wetOn", ref _ic[1062]) is var _t2859 && !Truthy(_t2859) ? _t2859 : ((u_2825 >= 0D) ? V.True : V.False)) is var _t2860 && !Truthy(_t2860) ? _t2860 : ((CV_1511 < 1D) ? V.True : V.False)))) {
V w2_2861 = default;
w2_2861 = Call(cl_18, V.Undef, ((V)((u_2825 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_2814, "slap", ref _ic[1063]), "setAttribute", ref _ic[1064], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_2861))) * ((u_2825 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_2814, "slap", ref _ic[1067]), "setAttribute", ref _ic[1068], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_2814, "x", ref _ic[1065]), dx_2822))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_2814, "y", ref _ic[1066]), dy_2823)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_2861))))))).S(")").End())));
}
{
V PR_2862 = default;
PR_2862 = InvokeC(pre_1499, "friend", ref _ic[1069], fr_2814, i_2815, t_2752, dt_2751);
if (Truthy(PR_2862)) {
V w_2863 = default;
V M_2864 = default;
w_2863 = GetC(PR_2862, "w", ref _ic[1070]);
M_2864 = NewObj(0).V;
{
foreach (V _k2865 in ForInKeys(GetC(PR_2862, "E", ref _ic[1071]))) {
V kk_2866 = default;
kk_2866 = _k2865;
SetK(M_2864, kk_2866, ((V)((ToNum(GetK(GetC(PR_2862, "E", ref _ic[1072]), kk_2866)) * (1D - ToNum(w_2863))))));
}
}
{
foreach (V _k2867 in ForInKeys(E_2821)) {
V kk_2868 = default;
kk_2868 = _k2867;
SetK(M_2864, kk_2868, Add((GetK(M_2864, kk_2868) is var _t2869 && Truthy(_t2869) ? _t2869 : ((V)(0D))), ((V)((ToNum(GetK(E_2821, kk_2868)) * ToNum(w_2863))))));
}
}
E_2821 = M_2864;
dx_2822 = Call(lerp_19, V.Undef, GetC(PR_2862, "dx", ref _ic[1073]), dx_2822, w_2863);
dy_2823 = Call(lerp_19, V.Undef, GetC(PR_2862, "dy", ref _ic[1074]), dy_2823, w_2863);
rot_2824 = Call(lerp_19, V.Undef, GetC(PR_2862, "rot", ref _ic[1075]), rot_2824, w_2863);
}
}
if (Truthy((BIGs_1500 is var _t2870 && !Truthy(_t2870) ? _t2870 : InvokeC(BIGs_1500, "own", ref _ic[1076], fr_2814, t_2752)))) {
return default;
}
Set(fr_2814, "dx", dx_2822);
InvokeC(c_2817, "pose", ref _ic[1077], E_2821);
InvokeC(c_2817, "rot", ref _ic[1078], rot_2824, ((V)(50D)), ((V)(92D)));
InvokeC(c_2817, "set", ref _ic[1082], Add(GetC(fr_2814, "x", ref _ic[1079]), dx_2822), Add(GetC(fr_2814, "y", ref _ic[1080]), dy_2823), GetC(fr_2814, "size", ref _ic[1081]));
return default;
}, 2, "", true));
if (Truthy(((hit_1501 is var _t2871 && !Truthy(_t2871) ? _t2871 : (((ToNum(t_2752) - ToNum(hitAt_1497)) > Max(3300D, ((POP_1516 + ((CV_1511 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t2872 && !Truthy(_t2872) ? _t2872 : (!(Truthy(GetC(st_646, "done", ref _ic[1084]))) ? V.True : V.False)))) {
Set(st_646, "done", ((V)(1D)));
InvokeC(ctx_566, "finish", ref _ic[1087], NewObj(2).Put("sub", ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1460))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_646, "top", ref _ic[1085])))).S(" \u00b7 ").V(GetC(st_646, "boosts", ref _ic[1086])).S(" boosts").End()))).Put("delay", ((V)(700D))).V);
}
Call(hud__666, V.Undef, dt_2751, t_2752);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_664 = Fn((V _self2873, int _argc2874, V dt_2880, V t_2881, V _a2878, V _a2879, V[] _rest2875) => {
V fly_2882 = default;
V fk_2883 = default;
Tup ct_2884 = default;
double sx_2885 = 0;
double sy_2886 = 0;
Tup cam_2887 = default;
V zz_2888 = default;
V tr_2889 = default;
V gv_2890 = default;
if (_self2873.IsNullish) _self2873 = GlobalV;
fly_2882 = (SEqS(GetC(st_646, "phase", ref _ic[1088]), "fly") ? V.True : V.False);
fk_2883 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_646, "v", ref _ic[1089])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
Set(st_646, "z", Call(lerp_19, V.Undef, GetC(st_646, "z", ref _ic[1090]), ((V)(((Z0_639 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_646, "v", ref _ic[1091])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D + (0.07 * ToNum(GetC(st_646, "punch", ref _ic[1092]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2880)) * 6D)))))));
Set(st_646, "lc", (Truthy(fly_2882) ? GetC(st_646, "lc", ref _ic[1093]) : ((V)((0.6 * ToNum(GetC(st_646, "l", ref _ic[1094])))))));
if (!(Truthy(fly_2882))) {
Set(st_646, "sc", GetC(st_646, "s", ref _ic[1095]));
} else {
Set(st_646, "sc", Call(lerp_19, V.Undef, GetC(st_646, "sc", ref _ic[1096]), ((V)((LEN_46 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2880)) * 3D)))))));
}
ct_2884 = new Tup(Call(lerp_19, V.Undef, C0_637.Get(0), C1_638.Get(0), fk_2883), Call(lerp_19, V.Undef, C0_637.Get(1), C1_638.Get(1), fk_2883));
Set(st_646, "cx", Call(lerp_19, V.Undef, GetC(st_646, "cx", ref _ic[1097]), ct_2884.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2880)) * 2.5)))))));
Set(st_646, "cy", Call(lerp_19, V.Undef, GetC(st_646, "cy", ref _ic[1098]), ct_2884.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2880)) * 2.5)))))));
sx_2885 = 0D;
sy_2886 = 0D;
if (GtN(GetC(st_646, "shake", ref _ic[1099]), 0.2)) {
sx_2885 = (((ToNum(InvokeC(G("Math"), "random", ref _ic[1100])) - 0.5) * 2D) * ToNum(GetC(st_646, "shake", ref _ic[1101])));
sy_2886 = (((ToNum(InvokeC(G("Math"), "random", ref _ic[1102])) - 0.5) * 2D) * ToNum(GetC(st_646, "shake", ref _ic[1103])));
OpSet(st_646, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2880)) * 7D)))));
}
if (((SEqS(GetC(st_646, "phase", ref _ic[1104]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1105]), "ramp")) && GtN(GetC(st_646, "v", ref _ic[1106]), 62D))) {
double a_2891 = 0;
a_2891 = (((ToNum(GetC(st_646, "v", ref _ic[1107])) - 62D) / 45D) * 1.4);
sx_2885 = (sx_2885 + ((ToNum(InvokeC(G("Math"), "random", ref _ic[1108])) - 0.5) * a_2891));
sy_2886 = (sy_2886 + ((ToNum(InvokeC(G("Math"), "random", ref _ic[1109])) - 0.5) * a_2891));
}
Set(st_646, "hc", Call(lerp_19, V.Undef, (GetC(st_646, "hc", ref _ic[1110]) is var _t2892 && Truthy(_t2892) ? _t2892 : ((V)(0D))), ((V)((SEqS(GetC(st_646, "phase", ref _ic[1112]), "ride") ? (0.7 * ToNum(GetC(st_646, "ha", ref _ic[1111]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2880)) * 12D)))))));
cam_2887 = CallT(Wp_29, V.Undef, GetC(st_646, "sc", ref _ic[1113]), GetC(st_646, "lc", ref _ic[1114]), Add(((V)((ToNum(Call(HS_61, V.Undef, GetC(st_646, "sc", ref _ic[1115]))) - (0.15 * SH_49)))), GetC(st_646, "hc", ref _ic[1116])));
Set(st_646, "tx", ((V)((ToNum(Add(GetC(st_646, "cx", ref _ic[1117]), ((V)(sx_2885)))) - (ToNum(GetC(st_646, "z", ref _ic[1118])) * ToNum(cam_2887.Get(0)))))));
Set(st_646, "ty", ((V)((ToNum(Add(GetC(st_646, "cy", ref _ic[1119]), ((V)(sy_2886)))) - (ToNum(GetC(st_646, "z", ref _ic[1120])) * ToNum(cam_2887.Get(1)))))));
zz_2888 = InvokeC(GetC(st_646, "z", ref _ic[1121]), "toFixed", ref _ic[1122], ((V)(5D)));
tr_2889 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_2888).S(" 0 0 ").V(zz_2888).S(" ").V(Call(r2_20, V.Undef, GetC(st_646, "tx", ref _ic[1123]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_646, "ty", ref _ic[1124]))).S(")").End()));
InvokeC(wB_578, "setAttribute", ref _ic[1125], ((V)("transform")), tr_2889);
InvokeC(wF_587, "setAttribute", ref _ic[1126], ((V)("transform")), tr_2889);
InvokeC(wL_573, "setAttribute", ref _ic[1127], ((V)("transform")), tr_2889);
gv_2890 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_61, V.Undef, GetC(st_646, "sc", ref _ic[1128]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_2890, GetC(st_646, "gv", ref _ic[1129]))) {
Set(st_646, "gv", gv_2890);
Set(GetC(skyR_577, "style", ref _ic[1130]), "display", ((V)((GeN(gv_2890, 1D) ? "none" : ""))));
InvokeC(skyR_577, "setAttribute", ref _ic[1131], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_2890))))));
Set(GetC(wL_573, "style", ref _ic[1132]), "display", ((V)((LeN(gv_2890, 0D) ? "none" : ""))));
Set(GetC(gLawnNear_592, "style", ref _ic[1133]), "display", ((V)((LeN(gv_2890, 0D) ? "none" : ""))));
InvokeC(gLawnNear_592, "setAttribute", ref _ic[1134], ((V)("opacity")), gv_2890);
}
Call(ensure_620, V.Undef, GetC(st_646, "sc", ref _ic[1135]), GetC(st_646, "z", ref _ic[1136]));
Call(feed_628, V.Undef, GetC(st_646, "sc", ref _ic[1137]), GetC(st_646, "z", ref _ic[1138]));
return default;
}, 2, "camera", false);
place_665 = Fn((V _self2893, int _argc2894, V t_2900, V dt_2901, V _a2898, V _a2899, V[] _rest2895) => {
V gh_2902 = default;
V gp_2903 = default;
double air_2904 = 0;
V ride_2905 = default;
double bob_2906 = 0;
Tup p_2907 = default;
if (_self2893.IsNullish) _self2893 = GlobalV;
gh_2902 = (SEqS(GetC(st_646, "phase", ref _ic[1142]), "fly") ? (LtN(GetC(st_646, "s", ref _ic[1140]), LEN_46) ? Call(HS_61, V.Undef, GetC(st_646, "s", ref _ic[1139])) : ((V)(0D))) : Call(HS_61, V.Undef, GetC(st_646, "s", ref _ic[1141])));
gp_2903 = Call(Wp_29, V.Undef, GetC(st_646, "s", ref _ic[1143]), GetC(st_646, "l", ref _ic[1144]), gh_2902);
air_2904 = (ToNum(GetC(st_646, "h", ref _ic[1145])) - ToNum(gh_2902));
InvokeC(meSh_597, "setAttribute", ref _ic[1147], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_2903)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic[1146])).S(")").End())));
InvokeC(meSh_597, "setAttribute", ref _ic[1148], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_2904 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_597, "setAttribute", ref _ic[1150], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic[1149]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_2904 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_599 = Add(CallT(Wp_29, V.Undef, GetC(st_646, "s", ref _ic[1151]), GetC(st_646, "l", ref _ic[1152]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k2908 in new JsIter(stands_598)) {
V o_2909 = default;
o_2909 = _k2908;
V fr_2910 = default;
fr_2910 = (Gt(GetC(o_2909, "d", ref _ic[1153]), riderD_599) ? V.True : V.False);
if (!SEq(fr_2910, GetC(o_2909, "fr", ref _ic[1154]))) {
Call(sortIn_600, V.Undef, o_2909, fr_2910);
}
}
}
ride_2905 = ((SEqS(GetC(st_646, "phase", ref _ic[1155]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1156]), "ramp")) ? V.True : V.False);
bob_2906 = (Truthy((ride_2905 is var _t2911 && !Truthy(_t2911) ? _t2911 : (LeN(GetC(st_646, "ha", ref _ic[1158]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_2900) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_646, "v", ref _ic[1157])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_2907 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[1159]), GetC(st_646, "l", ref _ic[1160]), GetC(st_646, "h", ref _ic[1161]));
InvokeC(me_636, "set", ref _ic[1164], p_2907.Get(0), Add(p_2907.Get(1), ((V)(((5D + bob_2906) * ToNum(GetC(st_646, "z", ref _ic[1162])))))), ((V)((K_53 * ToNum(GetC(st_646, "z", ref _ic[1163]))))));
InvokeC(me_636, "rot", ref _ic[1175], (SEqS(GetC(st_646, "phase", ref _ic[1172]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_646, "vh", ref _ic[1165]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_646, "phase", ref _ic[1171]), "ramp") ? (((-(ToNum(Call(HS_61, V.Undef, GetC(st_646, "s", ref _ic[1166]))) - SH_49)) / RH_48) * 16D) : (((SEqS(GetC(st_646, "phase", ref _ic[1168]), "ride") && GtN(GetC(st_646, "s", ref _ic[1169]), SD0_55)) && LtN(GetC(st_646, "s", ref _ic[1170]), DS1_60)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_646, "s", ref _ic[1167])) - SD0_55)) / (DS1_60 - SD0_55)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_646, "phase", ref _ic[1173]), "fly") && GeN(GetC(st_646, "lipV", ref _ic[1174]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_2905 is var _t2912 && !Truthy(_t2912) ? _t2912 : (LeN(GetC(st_646, "ha", ref _ic[1176]), 1D) ? V.True : V.False)) is var _t2913 && !Truthy(_t2913) ? _t2913 : (GtN(GetC(st_646, "v", ref _ic[1177]), 42D) ? V.True : V.False)))) {
OpSet(st_646, "trail", 1, dt_2901);
if (LeN(GetC(st_646, "trail", ref _ic[1178]), 0D)) {
Tup q_2914 = default;
Set(st_646, "trail", ((V)(0.07)));
q_2914 = CallT(scr_647, V.Undef, ((V)((ToNum(GetC(st_646, "s", ref _ic[1179])) - 14D))), GetC(st_646, "l", ref _ic[1180]), GetC(st_646, "h", ref _ic[1181]));
Invoke(ctx_566, "burst", q_2914.Get(0), ((V)((ToNum(q_2914.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_646, "v", ref _ic[1182]), 80D) ? 1D : 0D)))), NewObj(6).Put("v", ((V)((60D + (ToNum(GetC(st_646, "v", ref _ic[1183])) * 1.4))))).Put("dir", ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5)))).Put("spread", ((V)(0.9))).Put("life", ((V)(0.45))).Put("g", ((V)(300D))).Put("col", ((V)("#dff4ff"))).V);
}
}
if (Truthy((ride_2905 is var _t2915 && !Truthy(_t2915) ? _t2915 : (GtN(GetC(st_646, "boostT", ref _ic[1184]), 0D) ? V.True : V.False)))) {
OpSet(st_646, "sparkT", 1, dt_2901);
if (LeN(GetC(st_646, "sparkT", ref _ic[1185]), 0D)) {
Tup q_2916 = default;
Set(st_646, "sparkT", ((V)(0.05)));
q_2916 = CallT(scr_647, V.Undef, ((V)((ToNum(GetC(st_646, "s", ref _ic[1186])) - 10D))), GetC(st_646, "l", ref _ic[1187]), Add(GetC(st_646, "h", ref _ic[1188]), ((V)(20D))));
Invoke(ctx_566, "burst", q_2916.Get(0), q_2916.Get(1), ((V)("star")), ((V)(1D)), NewObj(5).Put("v", ((V)(90D))).Put("dir", ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0))))))).Put("spread", ((V)(0.8))).Put("life", ((V)(0.5))).Put("g", ((V)(0D))).V);
}
}
return default;
}, 2, "place", false);
hud__666 = Fn((V _self2917, int _argc2918, V dt_2924, V t_2925, V _a2922, V _a2923, V[] _rest2919) => {
V v_2926 = default;
V go_2927 = default;
V sk_2928 = default;
double spd_2929 = 0;
double n_2930 = 0;
Tup me0_2931 = default;
if (_self2917.IsNullish) _self2917 = GlobalV;
v_2926 = GetC(st_646, "v", ref _ic[1189]);
Set(GetC(hud_596, "style", ref _ic[1191]), "opacity", ((V)((SEqS(GetC(st_646, "phase", ref _ic[1190]), "ready") ? 0D : 1D))));
if ((SEqS(GetC(st_646, "phase", ref _ic[1192]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1193]), "ramp"))) {
InvokeC(ctx_566, "timer", ref _ic[1195], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_46 - ToNum(GetC(st_646, "s", ref _ic[1194]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_646, "phase", ref _ic[1196]), "ready") || SEqS(GetC(st_646, "phase", ref _ic[1197]), "pool"))) {
InvokeC(ctx_566, "timer", ref _ic[1198], ((V)("")));
}
}
if (SEqS(GetC(st_646, "phase", ref _ic[1199]), "pool")) {
return default;
}
go_2927 = (((SEqS(GetC(st_646, "phase", ref _ic[1200]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1201]), "ramp")) || SEqS(GetC(st_646, "phase", ref _ic[1202]), "fly")) ? V.True : V.False);
sk_2928 = (Truthy(go_2927) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_2926) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_2929 = (((ToNum(v_2926) * KV_40) * ToNum(GetC(st_646, "z", ref _ic[1203]))) * 1.7);
n_2930 = Round((6D + (12D * ToNum(sk_2928))));
me0_2931 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[1204]), GetC(st_646, "l", ref _ic[1205]), Add(GetC(st_646, "h", ref _ic[1206]), ((V)(30D))));
InvokeC(lines_630, "forEach", ref _ic[1229], Fn((V _arrowThis2940, int _argc2932, V q_2938, V i_2939, V _a2936, V _a2937, V[] _rest2933) => {
V on_2941 = default;
double len_2942 = 0;
on_2941 = ((LtN(i_2939, n_2930) && GtN(sk_2928, 0D)) ? V.True : V.False);
OpSet(q_2938, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_2929) * ToNum(dt_2924)) * ToNum(GetC(q_2938, "n", ref _ic[1207]))))));
OpSet(q_2938, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_2929) * ToNum(dt_2924)) * ToNum(GetC(q_2938, "n", ref _ic[1208]))))));
if ((((LtN(GetC(q_2938, "x", ref _ic[1209]), (-120D)) || LtN(GetC(q_2938, "y", ref _ic[1210]), (-120D))) || Gt(GetC(q_2938, "x", ref _ic[1211]), Add(W_569, ((V)(200D))))) || Gt(GetC(q_2938, "y", ref _ic[1212]), Add(H_570, ((V)(200D)))))) {
if (Truthy(GetC(q_2938, "near", ref _ic[1213]))) {
Set(q_2938, "x", Add(Add(me0_2931.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[1214])) * 160D)))));
Set(q_2938, "y", ((V)(((ToNum(me0_2931.Get(1)) - 40D) + (ToNum(InvokeC(G("Math"), "random", ref _ic[1215])) * 80D)))));
} else {
Set(q_2938, "x", ((V)((ToNum(W_569) * (0.25 + (ToNum(InvokeC(G("Math"), "random", ref _ic[1216])) * 0.9))))));
Set(q_2938, "y", ((V)((ToNum(H_570) * (0.05 + (ToNum(InvokeC(G("Math"), "random", ref _ic[1217])) * 1.05))))));
if (((Lt(GetC(q_2938, "x", ref _ic[1218]), W_569) && Lt(GetC(q_2938, "y", ref _ic[1219]), H_570)) && LtN(InvokeC(G("Math"), "random", ref _ic[1220]), 0.6))) {
Set(q_2938, "x", Add(W_569, ((V)(20D))));
}
}
}
len_2942 = ((24D + (120D * ToNum(sk_2928))) * ToNum(GetC(q_2938, "n", ref _ic[1221])));
InvokeC(GetC(q_2938, "e", ref _ic[1224]), "setAttribute", ref _ic[1225], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_2938, "x", ref _ic[1222]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_2938, "y", ref _ic[1223]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_2942))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_2942))))).End())));
InvokeC(GetC(q_2938, "e", ref _ic[1227]), "setAttribute", ref _ic[1228], ((V)("opacity")), (Truthy(on_2941) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_2938, "near", ref _ic[1226])) ? 0.85 : 0.6) * ToNum(sk_2928))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_2943 = default;
V NOTUBE_2944 = default;
mk0_2943 = GetC(ctx_566, "creature", ref _ic[1230]);
NOTUBE_2944 = Fn((V _arrowThis2952, int _argc2945, V I_2951, V _a2948, V _a2949, V _a2950, V[] _rest2946) => {
V D_2953 = default;
V SMf_2954 = default;
double RT_2955 = 0;
V kx_2956 = default;
double pawY_2957 = 0;
V last_2958 = default;
D_2953 = (I_2951 is var _t2959 && !Truthy(_t2959) ? _t2959 : GetC(I_2951, "D", ref _ic[1231]));
if (Truthy((((!(Truthy(D_2953)) || !(Truthy(GetC(D_2953, "arms", ref _ic[1232])))) ? V.True : V.False) is var _t2960 && Truthy(_t2960) ? _t2960 : GetC(D_2953, "wing", ref _ic[1233])))) {
return V.Null;
}
SMf_2954 = Fn((V _arrowThis2968, int _argc2961, V x_2967, V _a2964, V _a2965, V _a2966, V[] _rest2962) => {
x_2967 = ((V)(Max(0D, Min(1D, ToNum(x_2967)))));
return ((V)(((ToNum(x_2967) * ToNum(x_2967)) * (3D - (2D * ToNum(x_2967))))));
return default;
}, 1, "", true);
RT_2955 = 7.2;
kx_2956 = (Truthy(GetC(I_2951, "mapHand", ref _ic[1237])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetIdx(GetC(GetIdx(GetC(D_2953, "arms", ref _ic[1234]), 0D), "e", ref _ic[1235]), 0D)))) / 18D)))) : (GetC(I_2951, "hkx", ref _ic[1236]) is var _t2969 && Truthy(_t2969) ? _t2969 : ((V)(1D))));
pawY_2957 = (ToNum(Add(GetIdx(GetC(GetIdx(GetC(D_2953, "arms", ref _ic[1238]), 0D), "e", ref _ic[1239]), 1D), GetIdx(GetC(GetIdx(GetC(D_2953, "arms", ref _ic[1240]), 1D), "e", ref _ic[1241]), 1D))) / 2D);
last_2958 = NewObj(0).V;
return Fn((V _arrowThis2977, int _argc2970, V p_2976, V _a2973, V _a2974, V _a2975, V[] _rest2971) => {
V LP_2978 = default;
if (Truthy((GetC(I_2951, "E", ref _ic[1242]) is var _t2979 && !Truthy(_t2979) ? _t2979 : GetC(GetC(I_2951, "E", ref _ic[1243]), "armT", ref _ic[1244])))) {
InvokeC(GetC(GetC(I_2951, "E", ref _ic[1248]), "armT", ref _ic[1249]), "forEach", ref _ic[1250], Fn((V _arrowThis2987, int _argc2980, V e_2986, V _a2983, V _a2984, V _a2985, V[] _rest2981) => {
if (!SEqS(GetC(GetC(e_2986, "style", ref _ic[1245]), "display", ref _ic[1246]), "none")) {
Set(GetC(e_2986, "style", ref _ic[1247]), "display", ((V)("none")));
}
return default;
}, 1, "", true));
}
p_2976 = Object_assign(NewObj(0).V, (p_2976 is var _t2988 && Truthy(_t2988) ? _t2988 : NewObj(0).V));
LP_2978 = (GetC(I_2951, "lastP", ref _ic[1251]) is var _t2989 && Truthy(_t2989) ? _t2989 : NewObj(0).V);
InvokeC(GetC(D_2953, "arms", ref _ic[1265]), "forEach", ref _ic[1266], Fn((V _arrowThis2997, int _argc2990, V a_2996, V _a2993, V _a2994, V _a2995, V[] _rest2991) => {
V Lf_2998 = default;
V kA_2999 = default;
V kX_3000 = default;
V kY_3001 = default;
double av_3002 = 0;
double wr_3003 = 0;
double ang_3004 = 0;
double cs_3005 = 0;
double sn_3006 = 0;
V px_3007 = default;
V py_3008 = default;
double vx_3009 = 0;
double vy_3010 = 0;
double cx_3011 = 0;
V cy_3012 = default;
double sx_3013 = 0;
V sy_3014 = default;
double dx_3015 = 0;
double dy_3016 = 0;
double L_3017 = 0;
Lf_2998 = (LtN(GetC(a_2996, "side", ref _ic[1252]), 0D) ? V.True : V.False);
kA_2999 = ((V)((Truthy(Lf_2998) ? "armL" : "armR")));
kX_3000 = ((V)((Truthy(Lf_2998) ? "hLx" : "hRx")));
kY_3001 = ((V)((Truthy(Lf_2998) ? "hLy" : "hRy")));
if (Truthy((GetK(p_2976, kX_3000) is var _t3018 && Truthy(_t3018) ? _t3018 : GetK(p_2976, kY_3001)))) {
return default;
}
av_3002 = (ToNum(Add((GetK(p_2976, kA_2999) is var _t3019 && Truthy(_t3019) ? _t3019 : ((V)(0D))), (GetK(LP_2978, kA_2999) is var _t3020 && Truthy(_t3020) ? _t3020 : ((V)(0D))))) - ToNum((GetK(last_2958, kA_2999) is var _t3021 && Truthy(_t3021) ? _t3021 : ((V)(0D)))));
wr_3003 = H3022((System.Math.Abs(av_3002) / 45D));
ang_3004 = ((((Truthy(Lf_2998) ? av_3002 : (-av_3002)) + (((Truthy(Lf_2998) ? 20D : (-20D)) - ToNum(GetIdx(GetC(a_2996, "e", ref _ic[1253]), 4D))) * wr_3003)) * System.Math.PI) / 180D);
cs_3005 = FdLibm.Cos(ang_3004);
sn_3006 = FdLibm.Sin(ang_3004);
px_3007 = GetIdx(GetC(a_2996, "pivot", ref _ic[1254]), 0D);
py_3008 = GetIdx(GetC(a_2996, "pivot", ref _ic[1255]), 1D);
vx_3009 = (ToNum(GetIdx(GetC(a_2996, "e", ref _ic[1256]), 0D)) - ToNum(px_3007));
vy_3010 = (ToNum(GetIdx(GetC(a_2996, "e", ref _ic[1257]), 1D)) - ToNum(py_3008));
cx_3011 = (((ToNum(Add(px_3007, ((V)((vx_3009 * cs_3005))))) - (vy_3010 * sn_3006)) + (ToNum((GetC(I_2951, "ed", ref _ic[1258]) is var _t3023 && Truthy(_t3023) ? _t3023 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_2951, "mapHand", ref _ic[1260])) ? ((ToNum(GetC(a_2996, "side", ref _ic[1259])) * 7D) * wr_3003) : 0D));
cy_3012 = Add(Add(py_3008, ((V)((vx_3009 * sn_3006)))), ((V)((vy_3010 * cs_3005))));
sx_3013 = (ToNum(px_3007) - (ToNum(GetC(a_2996, "side", ref _ic[1261])) * 1.2));
sy_3014 = Add(py_3008, ((V)(1.5)));
dx_3015 = (cx_3011 - sx_3013);
dy_3016 = (ToNum(cy_3012) - ToNum(sy_3014));
L_3017 = Hypot(dx_3015, dy_3016);
if ((L_3017 > RT_2955)) {
double f_3024 = 0;
double ox_3025 = 0;
double oy_3026 = 0;
f_3024 = (RT_2955 / L_3017);
ox_3025 = ((sx_3013 + (dx_3015 * f_3024)) - cx_3011);
oy_3026 = (ToNum(Add(sy_3014, ((V)((dy_3016 * f_3024))))) - ToNum(cy_3012));
SetK(p_2976, kX_3000, ((V)((ox_3025 / ToNum(kx_2956)))));
SetK(p_2976, kY_3001, ((V)((Truthy((GetC(I_2951, "mapHand", ref _ic[1263]) is var _t3027 && !Truthy(_t3027) ? _t3027 : GetC(I_2951, "toM", ref _ic[1264]))) ? (ToNum(GetIdx(InvokeC(I_2951, "toM", ref _ic[1262], ((V)(0D)), ((V)((pawY_2957 + oy_3026)))), 1D)) - 76D) : oy_3026))));
}
return default;
}, 1, "", true));
last_2958 = NewObj(2).Put("armL", (GetC(p_2976, "armL", ref _ic[1267]) is var _t3028 && Truthy(_t3028) ? _t3028 : ((V)(0D)))).Put("armR", (GetC(p_2976, "armR", ref _ic[1268]) is var _t3029 && Truthy(_t3029) ? _t3029 : ((V)(0D)))).V;
return p_2976;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
Set(ctx_566, "creature", Fn((V _arrowThis3038, int _argc3030, V k_3036, V o_3037, V _a3034, V _a3035, V[] _rest3031) => {
V c_3039 = default;
c_3039 = InvokeC(mk0_2943, "call", ref _ic[1269], ctx_566, k_3036, o_3037);
if (Truthy(((GetC(c_3039, "I", ref _ic[1270]) is var _t3040 && !Truthy(_t3040) ? _t3040 : GetC(GetC(c_3039, "I", ref _ic[1271]), "D", ref _ic[1272])) is var _t3041 && !Truthy(_t3041) ? _t3041 : GetC(GetC(GetC(c_3039, "I", ref _ic[1273]), "D", ref _ic[1274]), "wing", ref _ic[1275])))) {
V p0_3042 = default;
double ph_3043 = 0;
p0_3042 = InvokeC(GetC(c_3039, "pose", ref _ic[1276]), "bind", ref _ic[1277], c_3039);
ph_3043 = (ToNum(InvokeC(G("Math"), "random", ref _ic[1278])) * 6D);
Set(c_3039, "pose", Fn((V _arrowThis3051, int _argc3044, V p_3050, V _a3047, V _a3048, V _a3049, V[] _rest3045) => {
if (Truthy((p_3050 is var _t3052 && !Truthy(_t3052) ? _t3052 : ((GtN(GetC(p_3050, "armL", ref _ic[1279]), 115D) || GtN(GetC(p_3050, "armR", ref _ic[1280]), 115D)) ? V.True : V.False)))) {
double f_3053 = 0;
f_3053 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(G("performance"), "now", ref _ic[1281])) / 1000D) * 26D) + ph_3043))));
p_3050 = Object_assign(NewObj(0).V, p_3050);
if (GtN(GetC(p_3050, "armL", ref _ic[1282]), 115D)) {
Set(p_3050, "armL", ((V)(f_3053)));
}
if (GtN(GetC(p_3050, "armR", ref _ic[1283]), 115D)) {
Set(p_3050, "armR", ((V)(f_3053)));
}
}
return Call(p0_3042, V.Undef, p_3050);
return default;
}, 1, "", true));
} else {
V NT_3054 = default;
NT_3054 = (Truthy(GetC(c_3039, "I", ref _ic[1285])) ? Call(NOTUBE_2944, V.Undef, GetC(c_3039, "I", ref _ic[1284])) : V.Null);
if (Truthy(NT_3054)) {
V p0_3055 = default;
p0_3055 = InvokeC(GetC(c_3039, "pose", ref _ic[1286]), "bind", ref _ic[1287], c_3039);
Set(c_3039, "pose", Fn((V _arrowThis3063, int _argc3056, V p_3062, V _a3059, V _a3060, V _a3061, V[] _rest3057) => {
return Call(p0_3055, V.Undef, Call(NT_3054, V.Undef, p_3062));
}, 1, "", true));
if (Truthy((GetC(GetC(c_3039, "I", ref _ic[1288]), "E", ref _ic[1289]) is var _t3064 && !Truthy(_t3064) ? _t3064 : GetC(GetC(GetC(c_3039, "I", ref _ic[1290]), "E", ref _ic[1291]), "armT", ref _ic[1292])))) {
InvokeC(GetC(GetC(GetC(c_3039, "I", ref _ic[1294]), "E", ref _ic[1295]), "armT", ref _ic[1296]), "forEach", ref _ic[1297], Fn((V _arrowThis3072, int _argc3065, V e_3071, V _a3068, V _a3069, V _a3070, V[] _rest3066) => {
return Set(GetC(e_3071, "style", ref _ic[1293]), "display", ((V)("none")));
}, 1, "", true));
}
}
}
return c_3039;
return default;
}, 2, "", true));
}
{ V _t3073 = ctx_566;
if (_t3073.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3073));
{ V _t3074 = Get(_t3073, "bg");
bg_567 = _t3074; }
{ V _t3075 = Get(_t3073, "fg");
fg_568 = _t3075; }
{ V _t3076 = Get(_t3073, "W");
W_569 = _t3076; }
{ V _t3077 = Get(_t3073, "H");
H_570 = _t3077; } }
Call(css_83, V.Undef);
look_571 = (GetC(GetC(ctx_566, "G", ref _ic[1298]), "_opt", ref _ic[1299]) is var _t3078 && Truthy(_t3078) ? _t3078 : ((V)("orange")));
slideBg_572 = Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_569, ((V)(40D)))).Put("height", Add(H_570, ((V)(40D)))).Put("fill", ((V)("#84c35b"))).V, bg_567);
wL_573 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_567);
gMow_574 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_573);
gLawn_575 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_573);
gLawnFar_576 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_573);
Set(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_567), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")));
{
JsStrBuf m_3079 = null;
m_3079 = JsStrBuf.Local("");
{
double s_3080 = 0;
s_3080 = (-3000D);
while (true) {
if (!((s_3080 < (LEN_46 + 3000D)))) break;
m_3079.V(Call(quad_33, V.Undef, ((V)(s_3080)), ((V)((s_3080 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3080 = (s_3080 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), NewObj(2).Put("d", ((V)(m_3079.Str))).Put("fill", ((V)("#8ec866"))).V, gMow_574);
}
skyR_577 = Call(S_17, V.Undef, ((V)("rect")), NewObj(5).Put("x", ((V)((-20D)))).Put("y", ((V)((-20D)))).Put("width", Add(W_569, ((V)(40D)))).Put("height", Add(H_570, ((V)(40D)))).Put("fill", ((V)("url(#ygsSky)"))).V, bg_567);
wB_578 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_567);
gCloud_579 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gStart_580 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gGround_581 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gEnd_582 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gDecal_583 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gShadow_584 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
gBack_585 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_578);
scB_586 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, bg_567);
wF_587 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_568);
gStartF_588 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
gNear_589 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
gEndF_590 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
gFront_591 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
gLawnNear_592 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
gCloudF_593 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_587);
scF_594 = Call(S_17, V.Undef, ((V)("g")), NewObj(1).Put("style", ((V)("display:none"))).V, fg_568);
speedL_595 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_568);
hud_596 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_568);
meSh_597 = Call(S_17, V.Undef, ((V)("ellipse")), NewObj(4).Put("rx", Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic[1300]))))))).Put("ry", Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic[1301]))))))).Put("fill", ((V)("#2a3a20"))).Put("opacity", ((V)(0.22))).V, gShadow_584);
stands_598 = Arr();
riderD_599 = ((V)(0D));
chunks_603 = New(G("Map"));
Lp_604 = Fn((V _arrowThis3088, int _argc3082, V px_803, V _a3085, V _a3086, V _a3087, V[] _rest3083) => {
return ((V)((ToNum(px_803) / 52D)));
}, 1, "", true);
post_605 = Fn((V _arrowThis3101, int _argc3089, V L_3095, V s_3096, V l_3097, V h0_3098, V[] _rest3090) => {
V h1_3099 = default;
V w_3100 = default;
h1_3099 = (_argc3089 > 4 ? _rest3090[0] : V.Undef);
w_3100 = (_argc3089 > 5 ? _rest3090[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3096, l_3097, h0_3098))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3096, l_3097, h1_3099))).S("\" stroke=\"").V(GetC(L_3095, "postD", ref _ic[1302])).S("\" stroke-width=\"").V(Add((w_3100 is var _t3102 && Truthy(_t3102) ? _t3102 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3096, l_3097, h0_3098))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3096, l_3097, h1_3099))).S("\" stroke=\"").V(GetC(L_3095, "post", ref _ic[1303])).S("\" stroke-width=\"").V((w_3100 is var _t3103 && Truthy(_t3103) ? _t3103 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_606 = Fn((V _arrowThis3112, int _argc3104, V a_3110, V b_3111, V _a3108, V _a3109, V[] _rest3105) => {
V o_3113 = default;
V s_3114 = default;
o_3113 = Arr();
s_3114 = a_3110;
while (Lt(s_3114, b_3111)) {
double e_3115 = 0;
e_3115 = Min(ToNum(b_3111), ToNum(((LtN(s_3114, (DS1_60 + 20D)) || GtN(s_3114, (RS_47 - 20D))) ? Add(s_3114, ((V)(24D))) : b_3111)));
InvokeC(o_3113, "push", ref _ic[1304], Arr(s_3114, ((V)(e_3115))));
s_3114 = ((V)(e_3115));
}
return o_3113;
return default;
}, 2, "", true);
qh_607 = Fn((V _arrowThis3127, int _argc3116, V a_3122, V b_3123, V l0_3124, V l1_3125, V[] _rest3117) => {
V dh_3126 = default;
dh_3126 = (_argc3116 > 4 ? _rest3117[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_606, V.Undef, a_3122, b_3123), "map", ref _ic[1305], Fn((V _arrowThis3139, int _argc3128, V _a3130, V _a3131, V _a3132, V _a3133, V[] _rest3129) => {
V x_3136 = default;
V y_3138 = default;
{ V _t3134 = ListOf(_a3130);
{ V _t3135 = GetIdx(_t3134, 0D);
x_3136 = _t3135; }
{ V _t3137 = GetIdx(_t3134, 1D);
y_3138 = _t3137; }
}
return Call(quad_33, V.Undef, x_3136, y_3138, l0_3124, l1_3125, Add(Call(HS_61, V.Undef, x_3136), dh_3126), Add(Call(HS_61, V.Undef, y_3138), dh_3126));
}, 1, "", true)), "join", ref _ic[1306], ((V)("")));
}, 5, "", true);
strip_608 = Fn((V _arrowThis3151, int _argc3140, V a_3146, V b_3147, V l_3148, V h0_3149, V[] _rest3141) => {
V h1_3150 = default;
h1_3150 = (_argc3140 > 4 ? _rest3141[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_606, V.Undef, a_3146, b_3147), "map", ref _ic[1307], Fn((V _arrowThis3163, int _argc3152, V _a3154, V _a3155, V _a3156, V _a3157, V[] _rest3153) => {
V x_3160 = default;
V y_3162 = default;
{ V _t3158 = ListOf(_a3154);
{ V _t3159 = GetIdx(_t3158, 0D);
x_3160 = _t3159; }
{ V _t3161 = GetIdx(_t3158, 1D);
y_3162 = _t3161; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3160, l_3148, Add(Call(HS_61, V.Undef, x_3160), h0_3149)), Call(Wp_29, V.Undef, y_3162, l_3148, Add(Call(HS_61, V.Undef, y_3162), h0_3149)), Call(Wp_29, V.Undef, y_3162, l_3148, Add(Call(HS_61, V.Undef, y_3162), h1_3150)), Call(Wp_29, V.Undef, x_3160, l_3148, Add(Call(HS_61, V.Undef, x_3160), h1_3150))));
}, 1, "", true)), "join", ref _ic[1308], ((V)("")));
}, 5, "", true);
SHL_610 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_611 = Fn((V _arrowThis3174, int _argc3164, V a_3170, V b_3171, V l_3172, V dh_3173, V[] _rest3165) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3170, l_3172, Add(Call(HS_61, V.Undef, a_3170), dh_3173)))).V(InvokeC(InvokeC(Call(spans_606, V.Undef, a_3170, b_3171), "map", ref _ic[1309], Fn((V _arrowThis3186, int _argc3175, V _a3177, V _a3178, V _a3179, V _a3180, V[] _rest3176) => {
V x_3183 = default;
V y_3185 = default;
{ V _t3181 = ListOf(_a3177);
{ V _t3182 = GetIdx(_t3181, 0D);
x_3183 = _t3182; }
{ V _t3184 = GetIdx(_t3181, 1D);
y_3185 = _t3184; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3185, l_3172, Add(Call(HS_61, V.Undef, y_3185), dh_3173)))).End()));
}, 1, "", true)), "join", ref _ic[1310], ((V)("")))).End()));
}, 4, "", true);
shadow_612 = Fn((V _arrowThis3195, int _argc3187, V a_3193, V b_3194, V _a3191, V _a3192, V[] _rest3188) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3193, b_3194, ((V)((ToNum(SHL_610.Get(0)) - 0.12))), Add(SHL_610.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3193, b_3194, SHL_610.Get(0), SHL_610.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_613 = Fn((V _arrowThis3204, int _argc3196, V a_3202, V b_3203, V _a3200, V _a3201, V[] _rest3197) => {
V L_3205 = default;
L_3205 = GetK(LOOK_65, look_571);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_608, V.Undef, a_3202, b_3203, ((V)(1D)), ((V)(0D)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3205, "face", ref _ic[1311])).S("\"/><path d=\"").V(Call(qh_607, V.Undef, a_3202, b_3203, ((V)(1D)), ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3205, "top", ref _ic[1312])).S("\" stroke=\"").V(GetC(L_3205, "side", ref _ic[1313])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3205, "ol", ref _ic[1316])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_611, V.Undef, a_3202, b_3203, ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3205, "ol", ref _ic[1314])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_611, V.Undef, a_3202, b_3203, ((V)(1D)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3205, "rim", ref _ic[1315])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_614 = Fn((V _arrowThis3214, int _argc3206, V a_3212, V b_3213, V _a3210, V _a3211, V[] _rest3207) => {
V L_3215 = default;
L_3215 = GetK(LOOK_65, look_571);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_608, V.Undef, a_3212, b_3213, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3215, "side", ref _ic[1317])).S("\"/><path d=\"").V(Call(strip_608, V.Undef, a_3212, b_3213, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3215, "under", ref _ic[1318]) is var _t3216 && Truthy(_t3216) ? _t3216 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3215, "under", ref _ic[1319])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_607, V.Undef, a_3212, b_3213, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3215, "top", ref _ic[1320])).S("\" stroke=\"").V(GetC(L_3215, "side", ref _ic[1321])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3215, "ol", ref _ic[1324])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_611, V.Undef, a_3212, b_3213, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_611, V.Undef, a_3212, b_3213, ((V)((-1.12))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3215, "ol", ref _ic[1322])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_611, V.Undef, a_3212, b_3213, ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3215, "rim", ref _ic[1323])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_616 = Fn((V _arrowThis3226, int _argc3217, V par_3223, V el_3224, V i_3225, V _a3222, V[] _rest3218) => {
V @ref_3227 = default;
Set(el_3224, "_i", i_3225);
@ref_3227 = V.Null;
{
V c_3228 = default;
c_3228 = GetC(par_3223, "firstChild", ref _ic[1325]);
while (true) {
if (!(Truthy(c_3228))) break;
if (Gt(GetC(c_3228, "_i", ref _ic[1326]), i_3225)) {
@ref_3227 = c_3228;
break;
}
c_3228 = GetC(c_3228, "nextSibling", ref _ic[1327]);
}
}
InvokeC(par_3223, "insertBefore", ref _ic[1328], el_3224, @ref_3227);
return el_3224;
return default;
}, 3, "", true);
cloud_617 = Fn((V _arrowThis3238, int _argc3230, V k_3236, V @base_3237, V _a3234, V _a3235, V[] _rest3231) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3236)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3237).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _ic[1329], Fn((V _arrowThis3252, int _argc3239, V _a3241, V _a3242, V _a3243, V _a3244, V[] _rest3240) => {
V x_3247 = default;
V y_3249 = default;
V r_3251 = default;
{ V _t3245 = ListOf(_a3241);
{ V _t3246 = GetIdx(_t3245, 0D);
x_3247 = _t3246; }
{ V _t3248 = GetIdx(_t3245, 1D);
y_3249 = _t3248; }
{ V _t3250 = GetIdx(_t3245, 2D);
r_3251 = _t3250; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3247).S("\" cy=\"").V(y_3249).S("\" r=\"").V(r_3251).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _ic[1330], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_622 = Arr();
nextI_623 = 0D;
alive_624 = Arr();
NLINES_629 = 0D;
lines_630 = Arr();
{
double i_3253 = 0;
i_3253 = 0D;
while (true) {
if (!((i_3253 < NLINES_629))) break;
InvokeC(lines_630, "push", ref _ic[1334], NewObj(5).Put("e", Call(S_17, V.Undef, ((V)("path")), NewObj(4).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)((NumTruthy((i_3253 % 3D)) ? 2.2 : 3.2)))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0D))).V, speedL_595)).Put("x", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[1331])) * ToNum(W_569))))).Put("y", ((V)((ToNum(InvokeC(G("Math"), "random", ref _ic[1332])) * ToNum(H_570))))).Put("n", ((V)((0.6 + (ToNum(InvokeC(G("Math"), "random", ref _ic[1333])) * 0.8))))).Put("near", ((i_3253 < 6D) ? V.True : V.False)).V);
i_3253++;
}
}
flash_631 = Call(S_17, V.Undef, ((V)("rect")), NewObj(7).Put("x", ((V)((-10D)))).Put("y", ((V)((-10D)))).Put("width", Add(W_569, ((V)(20D)))).Put("height", Add(H_570, ((V)(20D)))).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0D))).Put("pointer-events", ((V)("none"))).V, fg_568);
AU_632 = V.Null;
me_636 = InvokeC(ctx_566, "creature", ref _ic[1336], GetC(ctx_566, "playerKey", ref _ic[1335]), NewObj(1).Put("yaw", ((V)(58D))).V);
InvokeC(me_636, "depth", ref _ic[1337], ((V)(0D)));
C0_637 = new Tup(((V)(165D)), ((V)(135D)));
C1_638 = new Tup(((V)(140D)), ((V)(132D)));
Z0_639 = 0.9;
tNow_640 = ((V)(0D));
friends_641 = V.Null;
pool_642 = V.Null;
dive_643 = V.Null;
WINGED_644 = (!(!(Truthy(((GetC(me_636, "I", ref _ic[1338]) is var _t3255 && !Truthy(_t3255) ? _t3255 : GetC(GetC(me_636, "I", ref _ic[1339]), "D", ref _ic[1340])) is var _t3256 && !Truthy(_t3256) ? _t3256 : GetC(GetC(GetC(me_636, "I", ref _ic[1341]), "D", ref _ic[1342]), "wing", ref _ic[1343]))))) ? V.True : V.False);
HUP_645 = Fn((V _arrowThis3264, int _argc3257, V q_3263, V _a3260, V _a3261, V _a3262, V[] _rest3258) => {
return (Truthy(WINGED_644) ? NewObj(2).Put("armL", ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3263) * 26D))))))).Put("armR", ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3263) * 26D))))))).V : NewObj(2).Put("armL", ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3263) * 13D))))))).Put("armR", ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3263) * 13D) + 0.6))))))).V);
}, 1, "", true);
st_646 = NewObj(32).Put("off", ((V)(0D))).Put("phase", ((V)("ready"))).Put("s", ((V)(ST0_56))).Put("l", ((V)(0D))).Put("tgt", ((V)(0D))).Put("h", Call(HS_61, V.Undef, ((V)(ST0_56)))).Put("ha", ((V)(0D))).Put("vh", ((V)(0D))).Put("v", ((V)(0D))).Put("top", ((V)(0D))).Put("z", ((V)(Z0_639))).Put("lc", ((V)(0D))).Put("sc", ((V)(ST0_56))).Put("cx", C0_637.Get(0)).Put("cy", C0_637.Get(1)).Put("stun", ((V)(0D))).Put("boostT", ((V)(0D))).Put("punch", ((V)(0D))).Put("mud", ((V)(0D))).Put("key", ((V)(0D))).Put("t0", ((V)(0D))).Put("yaw", ((V)(58D))).Put("boosts", ((V)(0D))).Put("bonks", ((V)(0D))).Put("shake", ((V)(0D))).Put("toldPool", ((V)(0D))).Put("lipV", ((V)(0D))).Put("k", ((V)(0D))).Put("trail", ((V)(0D))).Put("bot", ((V)(0D))).Put("botT", ((V)(0D))).Put("sparkT", ((V)(0D))).V;
scr_647 = FnTup((V _arrowThis3274, int _argc3265, V s_3271, V l_3272, V h_3273, V _a3270, V[] _rest3266) => {
Tup p_3275 = default;
p_3275 = CallT(Wp_29, V.Undef, s_3271, l_3272, h_3273);
return new Tup(Add(GetC(st_646, "tx", ref _ic[1344]), ((V)((ToNum(GetC(st_646, "z", ref _ic[1345])) * ToNum(p_3275.Get(0)))))), Add(GetC(st_646, "ty", ref _ic[1346]), ((V)((ToNum(GetC(st_646, "z", ref _ic[1347])) * ToNum(p_3275.Get(1)))))));
return default;
}, 3, "", true);
pad_648 = V.Null;
drag_652 = V.Null;
api_653 = NewObj(15).Put("option", Fn((V _self3276, int _argc3277, V id_3283, V _a3280, V _a3281, V _a3282, V[] _rest3278) => {
if (_self3276.IsNullish) _self3276 = GlobalV;
look_571 = id_3283;
{
foreach (V _k3284 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_603, "keys", ref _ic[1348])).V)) {
V i_3285 = default;
i_3285 = _k3284;
Call(dropChunk_619, V.Undef, i_3285);
}
}
Call(buildStatic_621, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3286, int _argc3287, V _a3289, V _a3290, V _a3291, V _a3292, V[] _rest3288) => {
if (_self3286.IsNullish) _self3286 = GlobalV;
look_571 = (GetC(GetC(ctx_566, "G", ref _ic[1349]), "_opt", ref _ic[1350]) is var _t3293 && Truthy(_t3293) ? _t3293 : look_571);
Call(reset_651, V.Undef);
Set(st_646, "phase", ((V)("ride")));
Set(st_646, "t0", tNow_640);
InvokeC(ctx_566, "hint", ref _ic[1351], ((V)("")));
Call(padOn_649, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _ic[1352]);
Call(windOn_633, V.Undef);
Call(G("setTimeout"), V.Undef, Fn((V _arrowThis3308, int _argc3302, V _a3304, V _a3305, V _a3306, V _a3307, V[] _rest3303) => {
return ((SEqS(GetC(st_646, "phase", ref _ic[1355]), "ride") ? V.True : V.False) is var _t3309 && !Truthy(_t3309) ? _t3309 : InvokeC(ctx_566, "toast", ref _ic[1356], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_569) / 2D))), ((V)((ToNum(H_570) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3310, int _argc3311, V p_3317, V _a3314, V _a3315, V _a3316, V[] _rest3312) => {
if (_self3310.IsNullish) _self3310 = GlobalV;
drag_652 = NewObj(3).Put("x", GetC(p_3317, "x", ref _ic[1357])).Put("y", GetC(p_3317, "y", ref _ic[1358])).Put("l", GetC(st_646, "tgt", ref _ic[1359])).V;
return default;
}, 1, "down", false)).Put("move", Fn((V _self3318, int _argc3319, V p_3325, V _a3322, V _a3323, V _a3324, V[] _rest3320) => {
double d_3326 = 0;
if (_self3318.IsNullish) _self3318 = GlobalV;
if (!(Truthy(drag_652))) {
return default;
}
d_3326 = ((ToNum(GetC(p_3325, "x", ref _ic[1360])) - ToNum(GetC(drag_652, "x", ref _ic[1361]))) - (ToNum(GetC(p_3325, "y", ref _ic[1362])) - ToNum(GetC(drag_652, "y", ref _ic[1363]))));
if ((System.Math.Abs(d_3326) > 26D)) {
Call(lane_650, V.Undef, ((V)(((d_3326 > 0D) ? 1D : (-1D)))));
Set(drag_652, "x", GetC(p_3325, "x", ref _ic[1364]));
Set(drag_652, "y", GetC(p_3325, "y", ref _ic[1365]));
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3327, int _argc3328, V _a3330, V _a3331, V _a3332, V _a3333, V[] _rest3329) => {
if (_self3327.IsNullish) _self3327 = GlobalV;
drag_652 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3334, int _argc3335, V k_3341, V dn_3342, V _a3339, V _a3340, V[] _rest3336) => {
double d_3343 = 0;
if (_self3334.IsNullish) _self3334 = GlobalV;
d_3343 = ((((SEqS(k_3341, "ArrowUp") || SEqS(k_3341, "ArrowRight")) || SEqS(k_3341, "w")) || SEqS(k_3341, "d")) ? 1D : ((((SEqS(k_3341, "ArrowDown") || SEqS(k_3341, "ArrowLeft")) || SEqS(k_3341, "s")) || SEqS(k_3341, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3343))) {
return default;
}
if (Truthy(dn_3342)) {
Call(lane_650, V.Undef, ((V)(d_3343)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3350, int _argc3344, V _a3346, V _a3347, V _a3348, V _a3349, V[] _rest3345) => {
return NewObj(12).Put("phase", GetC(st_646, "phase", ref _ic[1366])).Put("s", ((V)(Round(ToNum(GetC(st_646, "s", ref _ic[1367])))))).Put("l", ((V)(ToNum(InvokeC(GetC(st_646, "l", ref _ic[1368]), "toFixed", ref _ic[1369], ((V)(2D))))))).Put("v", ((V)(ToNum(InvokeC(GetC(st_646, "v", ref _ic[1370]), "toFixed", ref _ic[1371], ((V)(1D))))))).Put("h", ((V)(Round(ToNum(GetC(st_646, "h", ref _ic[1372])))))).Put("top", ((V)(Round(ToNum(GetC(st_646, "top", ref _ic[1373])))))).Put("boosts", GetC(st_646, "boosts", ref _ic[1374])).Put("bonks", GetC(st_646, "bonks", ref _ic[1375])).Put("t", ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_640) - ToNum(GetC(st_646, "t0", ref _ic[1376]))) / 1000D))), "toFixed", ref _ic[1377], ((V)(1D))))))).Put("k", ((V)(ToNum(InvokeC(GetC(st_646, "k", ref _ic[1378]), "toFixed", ref _ic[1379], ((V)(2D))))))).Put("lip", ((V)(Round(ToNum(GetC(st_646, "lipV", ref _ic[1380])))))).Put("z", ((V)(ToNum(InvokeC(GetC(st_646, "z", ref _ic[1381]), "toFixed", ref _ic[1382], ((V)(2D))))))).V;
}, 0, "_state", true)).Put("_bot", Fn((V _self3351, int _argc3352, V k_3358, V _a3355, V _a3356, V _a3357, V[] _rest3353) => {
if (_self3351.IsNullish) _self3351 = GlobalV;
Set(st_646, "bot", k_3358);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3359, int _argc3360, V v_3366, V _a3363, V _a3364, V _a3365, V[] _rest3361) => {
if (_self3359.IsNullish) _self3359 = GlobalV;
Set(st_646, "v", v_3366);
Set(st_646, "top", ((V)(Max(ToNum(GetC(st_646, "top", ref _ic[1383])), ToNum(v_3366)))));
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3373, int _argc3367, V _a3369, V _a3370, V _a3371, V _a3372, V[] _rest3368) => {
return InvokeC(items_622, "map", ref _ic[1388], FnTup((V _arrowThis3381, int _argc3374, V q_3380, V _a3377, V _a3378, V _a3379, V[] _rest3375) => {
return new Tup(GetC(q_3380, "t", ref _ic[1384]), ((V)(Round(ToNum(GetC(q_3380, "s", ref _ic[1385]))))), ((V)(ToNum(InvokeC(GetC(q_3380, "l", ref _ic[1386]), "toFixed", ref _ic[1387], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3388, int _argc3382, V _a3384, V _a3385, V _a3386, V _a3387, V[] _rest3383) => {
return look_571;
}, 0, "_look", true)).Put("_ff", Fn((V _self3389, int _argc3390, V sec_3396, V _a3393, V _a3394, V _a3395, V[] _rest3391) => {
double n_3397 = 0;
double tr_3398 = 0;
if (_self3389.IsNullish) _self3389 = GlobalV;
n_3397 = Round((ToNum(sec_3396) * 60D));
tr_3398 = (ToNum(tNow_640) - ToNum(GetC(st_646, "off", ref _ic[1389])));
{
double i_3399 = 0;
i_3399 = 0D;
while (true) {
if (!((i_3399 < n_3397))) break;
OpSet(st_646, "off", 0, ((V)((1000D / 60D))));
InvokeC(api_653, "update", ref _ic[1390], ((V)((1D / 60D))), ((V)(tr_3398)));
i_3399++;
}
}
return InvokeC(api_653, "_state", ref _ic[1391]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self3401, int _argc3402, V s_3408, V _a3405, V _a3406, V _a3407, V[] _rest3403) => {
if (_self3401.IsNullish) _self3401 = GlobalV;
InvokeC(me_636, "play", ref _ic[1392], ((V)((GeN(s_3408, 2D) ? "happy" : "idle"))));
if (Truthy(friends_641)) {
InvokeC(friends_641, "forEach", ref _ic[1395], Fn((V _arrowThis3416, int _argc3409, V f_3415, V _a3412, V _a3413, V _a3414, V[] _rest3410) => {
return InvokeC(GetC(f_3415, "c", ref _ic[1393]), "play", ref _ic[1394], ((V)((GeN(s_3408, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self3417, int _argc3418, V _a3420, V _a3421, V _a3422, V _a3423, V[] _rest3419) => {
if (_self3417.IsNullish) _self3417 = GlobalV;
Call(windOff_635, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self3424, int _argc3425, V dt_3431, V t_3432, V _a3429, V _a3430, V[] _rest3426) => {
V L_3433 = default;
V E_3434 = default;
V fast_3435 = default;
if (_self3424.IsNullish) _self3424 = GlobalV;
t_3432 = Add(t_3432, GetC(st_646, "off", ref _ic[1396]));
tNow_640 = t_3432;
L_3433 = GetK(LOOK_65, look_571);
E_3434 = NewObj(5).Put("sit", ((V)(1D))).Put("armL", ((V)(64D))).Put("armR", ((V)(64D))).Put("lean", ((V)((-0.3)))).Put("smile", ((V)(0.7))).V;
if ((SEqS(GetC(st_646, "phase", ref _ic[1397]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1398]), "ramp"))) {
double w_3436 = 0;
double nn_3437 = 0;
double hh_3438 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_646, "s", ref _ic[1399])) / LEN_46))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_646, "bot", ref _ic[1400]))) {
Call(botSteer_654, V.Undef, t_3432);
}
if (Truthy(GetC(st_646, "key", ref _ic[1401]))) {
Set(st_646, "tgt", Call(cl_18, V.Undef, Add(GetC(st_646, "tgt", ref _ic[1402]), ((V)(((ToNum(GetC(st_646, "key", ref _ic[1403])) * 2.4) * ToNum(dt_3431))))), ((V)((-LMAX_43))), ((V)(LMAX_43))));
}
w_3436 = ((GtN(GetC(st_646, "stun", ref _ic[1404]), 0D) ? 9D : 17D) * ToNum(GetC(L_3433, "steer", ref _ic[1405])));
nn_3437 = Max(1D, System.Math.Ceiling((ToNum(dt_3431) / 0.008)));
hh_3438 = (ToNum(dt_3431) / nn_3437);
{
double i_3439 = 0;
i_3439 = 0D;
while (true) {
if (!((i_3439 < nn_3437))) break;
Set(st_646, "lv", Add((GetC(st_646, "lv", ref _ic[1406]) is var _t3441 && Truthy(_t3441) ? _t3441 : ((V)(0D))), ((V)(((((w_3436 * w_3436) * (ToNum(GetC(st_646, "tgt", ref _ic[1407])) - ToNum(GetC(st_646, "l", ref _ic[1408])))) - ((2D * w_3436) * ToNum((GetC(st_646, "lv", ref _ic[1409]) is var _t3442 && Truthy(_t3442) ? _t3442 : ((V)(0D)))))) * hh_3438)))));
OpSet(st_646, "l", 0, ((V)((ToNum(GetC(st_646, "lv", ref _ic[1410])) * hh_3438))));
i_3439++;
}
}
Set(st_646, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_646, "lv", ref _ic[1411])) / 4.2))), ((V)((-1D))), ((V)(1D))));
if (LtN(GetC(st_646, "s", ref _ic[1412]), SD0_55)) {
Set(st_646, "v", ((V)(Min(14D, ToNum(Add(GetC(st_646, "v", ref _ic[1413]), ((V)((30D * ToNum(dt_3431))))))))));
} else {
if ((LtN(GetC(st_646, "v", ref _ic[1414]), (VB_38 + 8D)) && LtN(GetC(st_646, "s", ref _ic[1415]), 1000D))) {
Set(st_646, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_646, "v", ref _ic[1416]), ((V)((34D * ToNum(dt_3431))))))))));
} else {
if (LtN(GetC(st_646, "v", ref _ic[1417]), VB_38)) {
Set(st_646, "v", ((V)(Min(VB_38, ToNum(Add(GetC(st_646, "v", ref _ic[1418]), ((V)((14D * ToNum(dt_3431))))))))));
} else {
Set(st_646, "v", ((V)(Max(VB_38, (ToNum(GetC(st_646, "v", ref _ic[1419])) - (DEC_42 * ToNum(dt_3431)))))));
}
}
}
if (GtN(GetC(st_646, "mud", ref _ic[1420]), 0D)) {
Set(st_646, "v", ((V)(Max((VB_38 * 0.8), (ToNum(GetC(st_646, "v", ref _ic[1421])) - (24D * ToNum(dt_3431)))))));
OpSet(st_646, "mud", 1, dt_3431);
}
Set(st_646, "v", ((V)(Min(VMAX_41, ToNum(GetC(st_646, "v", ref _ic[1422]))))));
Set(st_646, "top", ((V)(Max(ToNum(GetC(st_646, "top", ref _ic[1423])), ToNum(GetC(st_646, "v", ref _ic[1424]))))));
OpSet(st_646, "s", 0, ((V)(((ToNum(GetC(st_646, "v", ref _ic[1425])) * KV_40) * ToNum(dt_3431)))));
Set(st_646, "stun", ((V)(Max(0D, (ToNum(GetC(st_646, "stun", ref _ic[1426])) - ToNum(dt_3431))))));
Set(st_646, "boostT", ((V)(Max(0D, (ToNum(GetC(st_646, "boostT", ref _ic[1427])) - ToNum(dt_3431))))));
Set(st_646, "punch", ((V)(Max(0D, (ToNum(GetC(st_646, "punch", ref _ic[1428])) - (ToNum(dt_3431) * 2.5))))));
if ((SEqS(GetC(st_646, "phase", ref _ic[1429]), "ride") && (GtN(GetC(st_646, "ha", ref _ic[1430]), 0D) || GtN(GetC(st_646, "vh", ref _ic[1431]), 0D)))) {
OpSet(st_646, "vh", 1, ((V)((GA_51 * ToNum(dt_3431)))));
OpSet(st_646, "ha", 0, ((V)((ToNum(GetC(st_646, "vh", ref _ic[1432])) * ToNum(dt_3431)))));
if (LeN(GetC(st_646, "ha", ref _ic[1433]), 0D)) {
Set(st_646, "ha", ((V)(0D)));
Set(st_646, "vh", ((V)(0D)));
OpSet(st_646, "v", 0, ((V)(2D)));
InvokeSpread(ctx_566, "burst", new ArrBuilder().Spread(Call(scr_647, V.Undef, GetC(st_646, "s", ref _ic[1434]), GetC(st_646, "l", ref _ic[1435]), Call(HS_61, V.Undef, GetC(st_646, "s", ref _ic[1436])))).Add(((V)("drop"))).Add(((V)(6D))).Add(NewObj(2).Put("col", ((V)("#ffffff"))).Put("v", ((V)(70D))).V).V);
InvokeC(SFX_21, "tap", ref _ic[1437]);
}
}
if ((GeN(GetC(st_646, "s", ref _ic[1438]), RS_47) && SEqS(GetC(st_646, "phase", ref _ic[1439]), "ride"))) {
Call(padOn_649, V.Undef, ((V)(0D)));
Set(st_646, "phase", ((V)("ramp")));
Set(st_646, "ha", ((V)(0D)));
Set(st_646, "vh", ((V)(0D)));
}
Set(st_646, "h", Add(Call(HS_61, V.Undef, GetC(st_646, "s", ref _ic[1440])), GetC(st_646, "ha", ref _ic[1441])));
if ((!(Truthy(GetC(st_646, "toldPool", ref _ic[1442]))) && GtN(GetC(st_646, "s", ref _ic[1443]), (RS_47 - 2140D)))) {
Set(st_646, "toldPool", ((V)(1D)));
InvokeC(ctx_566, "toast", ref _ic[1444], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_569) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_655, V.Undef);
if (GeN(GetC(st_646, "s", ref _ic[1445]), LEN_46)) {
Call(launch_656, V.Undef);
}
}
if (SEqS(GetC(st_646, "phase", ref _ic[1446]), "fly")) {
Tup p_3443 = default;
OpSet(st_646, "s", 0, ((V)((ToNum(GetC(st_646, "vs", ref _ic[1447])) * ToNum(dt_3431)))));
OpSet(st_646, "vh", 1, ((V)((GF_52 * ToNum(dt_3431)))));
OpSet(st_646, "h", 0, ((V)((ToNum(GetC(st_646, "vh", ref _ic[1448])) * ToNum(dt_3431)))));
p_3443 = CallT(scr_647, V.Undef, GetC(st_646, "s", ref _ic[1449]), GetC(st_646, "l", ref _ic[1450]), GetC(st_646, "h", ref _ic[1451]));
if (((LtN(p_3443.Get(1), (-90D)) || ((ToNum(t_3432) - ToNum(GetC(st_646, "tf", ref _ic[1452]))) > 1300D)) && !(Truthy(GetC(st_646, "tr", ref _ic[1453]))))) {
Call(transition_657, V.Undef);
}
}
fast_3435 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_646, "v", ref _ic[1454])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_646, "phase", ref _ic[1455]), "ready")) {
E_3434 = NewObj(6).Put("sit", ((V)(1D))).Put("armL", ((V)((50D + (20D * FdLibm.Sin((ToNum(t_3432) / 260D))))))).Put("armR", ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_3432) / 260D) + 1.4))))))).Put("lean", ((V)((-0.2)))).Put("smile", ((V)(0.8))).Put("sq", ((V)((0.03 * FdLibm.Sin((ToNum(t_3432) / 180D)))))).V;
} else {
if ((SEqS(GetC(st_646, "phase", ref _ic[1456]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1457]), "ramp"))) {
V sw_3444 = default;
sw_3444 = (GetC(st_646, "steer", ref _ic[1458]) is var _t3445 && Truthy(_t3445) ? _t3445 : ((V)(0D)));
E_3434 = NewObj(10).Put("sit", ((V)(1D))).Put("armL", ((V)(((60D + (ToNum(sw_3444) * 25D)) + (ToNum(fast_3435) * 70D))))).Put("armR", ((V)(((60D - (ToNum(sw_3444) * 25D)) + (ToNum(fast_3435) * 70D))))).Put("lean", ((V)(((-0.35) - ((ToNum(GetC(st_646, "v", ref _ic[1459])) - VB_38) / 120D))))).Put("smile", ((V)(0.7))).Put("open", ((V)((0.25 + (ToNum(fast_3435) * 0.5))))).Put("close", ((V)((ToNum(fast_3435) * 0.35)))).Put("tilt", ((V)((((-ToNum(sw_3444)) * 13D) + ((FdLibm.Sin((ToNum(t_3432) / 37D)) * ToNum(fast_3435)) * 2.5))))).Put("ly", ((V)((-0.3)))).Put("lx", ((V)(0.6))).V;
if (LtN(GetC(st_646, "s", ref _ic[1460]), SD0_55)) {
Object_assign(E_3434, NewObj(5).Put("armL", ((V)((20D + (22D * FdLibm.Sin((ToNum(t_3432) / 90D))))))).Put("armR", ((V)((20D - (22D * FdLibm.Sin((ToNum(t_3432) / 90D))))))).Put("lean", ((V)(0.3))).Put("smile", ((V)(0.9))).Put("sq", ((V)((0.04 * FdLibm.Sin((ToNum(t_3432) / 90D)))))).V);
}
if ((GtN(GetC(st_646, "boostT", ref _ic[1461]), 0D) || GtN(GetC(st_646, "ha", ref _ic[1462]), 4D))) {
Object_assign(E_3434, NewObj(6).Put("armL", ((V)(158D))).Put("armR", ((V)(152D))).Put("hap", ((V)(1D))).Put("open", ((V)(0.85))).Put("smile", ((V)(1D))).Put("close", ((V)(0D))).V);
}
if (GtN(GetC(st_646, "stun", ref _ic[1463]), 0D)) {
double u_3446 = 0;
u_3446 = (ToNum(GetC(st_646, "stun", ref _ic[1464])) / 0.6);
Object_assign(E_3434, NewObj(8).Put("tilt", ((V)(((FdLibm.Sin((ToNum(t_3432) / 40D)) * 12D) * u_3446)))).Put("sq", ((V)((0.1 * u_3446)))).Put("armL", ((V)(110D))).Put("armR", ((V)(40D))).Put("open", ((V)(0.5))).Put("hap", ((V)(0D))).Put("smile", ((V)(0D))).Put("close", ((V)(0D))).V);
}
if (GtN(GetC(st_646, "mud", ref _ic[1465]), 0D)) {
Object_assign(E_3434, NewObj(4).Put("armL", ((V)(30D))).Put("armR", ((V)(30D))).Put("smile", ((V)(0D))).Put("open", ((V)(0.2))).V);
}
} else {
if (SEqS(GetC(st_646, "phase", ref _ic[1466]), "fly")) {
double q_3447 = 0;
q_3447 = ((ToNum(t_3432) - ToNum(GetC(st_646, "tf", ref _ic[1467]))) / 1000D);
E_3434 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_645, V.Undef, ((V)(q_3447)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_3447 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_3447 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_646, "phase", ref _ic[1468]), "dive")) {
if (Truthy(dive_643)) {
InvokeC(dive_643, "update", ref _ic[1469], dt_3431, t_3432);
}
return default;
}
if (SEqS(GetC(st_646, "phase", ref _ic[1470]), "pool")) {
InvokeC(pool_642, "update", ref _ic[1471], dt_3431, t_3432);
return default;
}
InvokeC(me_636, "pose", ref _ic[1472], E_3434);
Set(st_646, "yaw", Call(lerp_19, V.Undef, GetC(st_646, "yaw", ref _ic[1473]), ((V)((58D + (SEqS(GetC(st_646, "phase", ref _ic[1475]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_646, "steer", ref _ic[1474]) is var _t3448 && Truthy(_t3448) ? _t3448 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3431)) * 6D)))))));
InvokeC(me_636, "yaw", ref _ic[1477], GetC(st_646, "yaw", ref _ic[1476]));
Call(camera_664, V.Undef, dt_3431, t_3432);
Call(place_665, V.Undef, t_3432, dt_3431);
Call(hud__666, V.Undef, dt_3431, t_3432);
Call(windSet_634, V.Undef, GetC(st_646, "v", ref _ic[1478]), ((SEqS(GetC(st_646, "phase", ref _ic[1479]), "ride") || SEqS(GetC(st_646, "phase", ref _ic[1480]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_658 = V.Null;
NOAC_659 = (!(Truthy((GetC(G("window"), "AudioContext", ref _ic[1481]) is var _t3449 && Truthy(_t3449) ? _t3449 : GetC(G("window"), "webkitAudioContext", ref _ic[1482])))) ? V.True : V.False);
snd_660 = Fn((V _arrowThis3456, int _argc3450, V _a3452, V _a3453, V _a3454, V _a3455, V[] _rest3451) => {
try {
if (SEqS(InvokeC(G("localStorage"), "getItem", ref _ic[1483], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex3457) {
V e_3458 = default;
e_3458 = Caught(_ex3457);

}
try {
if (!(Truthy(AC2_658))) {
AC2_658 = New((GetC(G("window"), "AudioContext", ref _ic[1484]) is var _t3459 && Truthy(_t3459) ? _t3459 : GetC(G("window"), "webkitAudioContext", ref _ic[1485])));
}
if (SEqS(GetC(AC2_658, "state", ref _ic[1486]), "suspended")) {
InvokeC(AC2_658, "resume", ref _ic[1487]);
}
} catch (System.Exception _ex3460) {
V e_3461 = default;
e_3461 = Caught(_ex3460);
return V.Null;
}
return AC2_658;
return default;
}, 0, "", true);
Call(reset_651, V.Undef);
Call(camera_664, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_665, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__666, V.Undef, ((V)(0D)), ((V)(0D)));
return api_653;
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
