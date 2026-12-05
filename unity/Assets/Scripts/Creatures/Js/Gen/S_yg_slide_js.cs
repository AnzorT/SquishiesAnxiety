// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H107(double d_105) { return ((d_105 * System.Math.PI) / 180D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(750);
_mc = NewMC(280);
_sh = new Shape[116];
_ln = new string[][] {
new string[] { "kx", "ky", "rot" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k" },
new string[] { "hs", "hw", "hh", "k", "flat" },
new string[] { "hs", "hw", "hh", "k", "flat" },
new string[] { "hs", "hw", "hh", "k", "flat" },
new string[] { "hs", "hw", "hh", "k", "flat" },
new string[] { "rock", "gnome", "hay", "log", "bucket", "sand", "leaves", "mud", "slick", "gold", "ramp" },
new string[] { "bands", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "bands", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "planks", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "rainbow", "gold", "wood" },
new string[] { "rock", "gnome", "hay", "log", "bucket", "sand", "leaves", "mud", "slick", "gold", "ramp" },
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "transform" },
new string[] { "el", "d", "fr" },
new string[] { "g", "gn", "st" },
new string[] { "t", "s", "l", "hit" },
new string[] { "transform" },
new string[] { "c", "f", "g", "src" },
new string[] { "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "lc", "sc", "stun", "boostT", "punch", "mud", "boosts", "bonks", "shake", "toldPool", "k" },
new string[] { "v", "spread" },
new string[] { "col", "v" },
new string[] { "v", "col" },
new string[] { "v" },
new string[] { "yaw" },
new string[] { "c", "key" },
new string[] { "v", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "col", "k" },
new string[] { "v", "dir", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "col", "k" },
new string[] { "v", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "col", "k" },
new string[] { "cx", "cy", "r", "fill", "opacity", "stroke", "stroke-width" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "id" },
new string[] { "x", "y", "width", "height" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity", "class" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in" },
new string[] { "size", "wet", "hitAt", "knock", "rot", "dx", "dy", "dripT" },
new string[] { "ring", "drop", "sheets", "spills" },
new string[] { "d", "fill", "opacity", "transform" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform" },
new string[] { "e", "hj", "dl" },
new string[] { "opacity", "transform" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity", "stroke-dasharray" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity", "stroke-dasharray" },
new string[] { "e", "len", "fr" },
new string[] { "e", "len", "fr" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform", "transform-origin" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "e", "pd", "dl" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform" },
new string[] { "sit", "armL", "armR", "sq", "close", "open", "hap" },
new string[] { "armL", "armR", "open", "hap", "footL", "footR" },
new string[] { "sit", "armL", "armR", "hap", "smile", "open" },
new string[] { "ly", "lx", "open", "armR", "armL", "smile" },
new string[] { "ly", "lx", "open", "armL", "armR", "sq", "sit" },
new string[] { "armL", "armR", "hap", "smile", "open", "sit" },
new string[] { "tilt", "sq", "armL", "armR", "open", "hap", "smile", "close", "sit" },
new string[] { "v", "spread", "life", "g" },
new string[] { "v", "dir", "spread", "life", "g", "k" },
new string[] { "sub", "delay" },
new string[] { "v", "dir", "spread", "life", "g", "col" },
new string[] { "v", "dir", "spread", "life", "g" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "style" },
new string[] { "style" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "opacity", "stroke", "stroke-width" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-dasharray" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill", "letter-spacing" },
new string[] { "transform" },
new string[] { "x", "y", "width", "height", "rx", "fill", "stroke", "stroke-width" },
new string[] { "y", "text-anchor", "font-family", "font-weight", "font-size", "fill" },
new string[] { "transform" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "d", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "d", "stroke", "stroke-width", "fill", "stroke-linejoin" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width" },
new string[] { "d", "stroke", "stroke-width", "fill", "stroke-linecap" },
new string[] { "r", "fill", "stroke", "stroke-width" },
new string[] { "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "e", "x", "y", "n", "near" },
new string[] { "x", "y", "width", "height", "fill", "opacity", "pointer-events" },
new string[] { "yaw" },
new string[] { "off", "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "z", "lc", "sc", "cx", "cy", "stun", "boostT", "punch", "mud", "key", "t0", "yaw", "boosts", "bonks", "shake", "toldPool", "lipV", "k", "trail", "bot", "botT", "sparkT" },
new string[] { "x", "y", "l" },
new string[] { "phase", "s", "l", "v", "h", "top", "boosts", "bonks", "t", "k", "lip", "z" },
new string[] { "sit", "armL", "armR", "lean", "smile" },
new string[] { "col", "v" },
new string[] { "sit", "armL", "armR", "lean", "smile", "sq" },
new string[] { "sit", "armL", "armR", "lean", "smile", "open", "close", "tilt", "ly", "lx" },
new string[] { "armL", "armR", "lean", "smile", "sq" },
new string[] { "armL", "armR", "hap", "open", "smile", "close" },
new string[] { "tilt", "sq", "armL", "armR", "open", "hap", "smile", "close" },
new string[] { "armL", "armR", "smile", "open" },
new string[] { "sit", "armL", "armR", "open", "hap", "smile", "sq", "close" },
new string[] { "sit", "armL", "armR", "open", "hap", "smile", "lean", "footL", "footR" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc2099 = _mc;
IC[] _ic91 = _ic;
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
MC[] _mc90 = _mc;
IC[] _ic89 = _ic;
V st_88 = default;
if (_self81.IsNullish) _self81 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic89[0]), "getElementById", ref _mc90[0], ((V)("ygs-css"))))) {
return default;
}
st_88 = InvokeC(GV("document", ref _ic89[1]), "createElement", ref _mc90[1], ((V)("style")));
SetC(st_88, "id", ((V)("ygs-css")), ref _ic89[2]);
SetC(st_88, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic89[3]);
InvokeC(GetC(GV("document", ref _ic89[4]), "head", ref _ic89[5]), "appendChild", ref _mc90[2], st_88);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic91[6]), "YardGames", ref _ic91[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic91[8]))))) {
return Call(GV("setTimeout", ref _ic91[9]), V.Undef, go_8, ((V)(30D)));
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
FA_24 = H107(32D);
LA_25 = H107((-24D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 52D;
Wp_29 = FnTup((V _arrowThis117, int _argc108, V s_114, V l_115, V h_116, V _a113, V[] _rest109) => {
return new Tup(((V)(((ToNum(s_114) * ToNum(F_26.Get(0))) + ((ToNum(l_115) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_114) * ToNum(F_26.Get(1))) + ((ToNum(l_115) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_116 is var _t118 && Truthy(_t118) ? _t118 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis126, int _argc119, V p_125, V _a122, V _a123, V _a124, V[] _rest120) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_125, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_125, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis136, int _argc127, V ds_133, V lp_134, V h_135, V _a132, V[] _rest128) => {
return new Tup(((V)(((ToNum(ds_133) * ToNum(F_26.Get(0))) + (ToNum(lp_134) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_133) * ToNum(F_26.Get(1))) + (ToNum(lp_134) * ToNum(LV_27.Get(1)))) - ToNum((h_135 is var _t137 && Truthy(_t137) ? _t137 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis145, int _argc138, V pts_144, V _a141, V _a142, V _a143, V[] _rest139) => {
MC[] _mc146 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_144, "map", ref _mc146[3], P2_30), "join", ref _mc146[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis159, int _argc147, V s0_153, V s1_154, V l0_155, V l1_156, V[] _rest148) => {
V h0_157 = default;
V h1_158 = default;
h0_157 = (_argc147 > 4 ? _rest148[0] : V.Undef);
h1_158 = (_argc147 > 5 ? _rest148[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_153, l0_155, h0_157), Call(Wp_29, V.Undef, s1_154, l0_155, (h1_158.IsNullish ? h0_157 : h1_158)), Call(Wp_29, V.Undef, s1_154, l1_156, (h1_158.IsNullish ? h0_157 : h1_158)), Call(Wp_29, V.Undef, s0_153, l1_156, h0_157)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis166, int _argc160, V _a162, V _a163, V _a164, V _a165, V[] _rest161) => {
double a_167 = 0;
double b_168 = 0;
double c_169 = 0;
double m_170 = 0;
double d_171 = 0;
a_167 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_168 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_169 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_170 = ((a_167 + c_169) / 2D);
d_171 = System.Math.Sqrt(((((a_167 - c_169) * (a_167 - c_169)) / 4D) + (b_168 * b_168)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_170 + d_171)))), ((V)(System.Math.Sqrt((m_170 - d_171)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_168), (a_167 - c_169)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis182, int _argc172, V x_178, V y_179, V r_180, V a_181, V[] _rest173) => {
IC[] _ic183 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_178)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_179)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_180) * ToNum(GetC(EL_34, "kx", ref _ic183[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_180) * ToNum(GetC(EL_34, "ky", ref _ic183[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic183[12])).S(" ").V(Call(r2_20, V.Undef, x_178)).S(" ").V(Call(r2_20, V.Undef, y_179)).S(")\" ").V((a_181 is var _t184 && Truthy(_t184) ? _t184 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis195, int _argc185, V hs_191, V wp_192, V wob_193, V sd_194, V[] _rest186) => {
MC[] _mc202 = _mc;
V pts_196 = default;
JsStrBuf d_197 = null;
pts_196 = Arr();
{
double i_198 = 0;
i_198 = 0D;
while (true) {
if (!((i_198 < 18D))) break;
double t_200 = 0;
double k_201 = 0;
t_200 = ((i_198 / 18D) * ToNum(TAU_22));
k_201 = ((1D + ((ToNum(wob_193) * FdLibm.Sin(ToNum(Add(((V)((t_200 * 3D))), sd_194)))) * 0.6)) + ((ToNum(wob_193) * FdLibm.Sin(((t_200 * 5D) + (ToNum(sd_194) * 2D)))) * 0.4));
PushC(pts_196, ref _mc202[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_200) * ToNum(hs_191)) * k_201))), ((V)(((FdLibm.Sin(t_200) * ToNum(wp_192)) * k_201))), ((V)(0D))));
i_198++;
}
}
d_197 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_196, 0))).End());
{
double i_203 = 0;
i_203 = 0D;
while (true) {
if (!(Lt(((V)(i_203)), GetLen(pts_196)))) break;
V a_205 = default;
V b_206 = default;
V m_207 = default;
a_205 = GetIdx(pts_196, i_203);
b_206 = GetIdx(pts_196, ((i_203 + 1D) % ToNum(GetLen(pts_196))));
m_207 = Arr(((V)((ToNum(Add(GetI(a_205, 0), GetI(b_206, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_205, 1), GetI(b_206, 1))) / 2D))));
d_197.S("Q").V(Call(P2_30, V.Undef, a_205)).S(" ").V(Call(P2_30, V.Undef, m_207));
i_203++;
}
}
return ((V)(string.Concat(d_197.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis215, int _argc208, V sd_214, V _a211, V _a212, V _a213, V[] _rest209) => {
return Fn((V _arrowThis222, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
return ((V)((ToNum((sd_214 = ((V)((((ToNum(sd_214) * 9301D) + 49297D) % 233280D))))) / 233280D)));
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
secAt_57 = Fn((V _arrowThis230, int _argc223, V s_229, V _a226, V _a227, V _a228, V[] _rest224) => {
V n_231 = default;
n_231 = ((V)("meadow"));
{
foreach (V _k232 in new JsIter(SECT_56)) {
V a_233 = default;
V b_234 = default;
{ V _t235 = ListOf(_k232);
{ V _t236 = GetIdx(_t235, 0D);
a_233 = _t236; }
{ V _t237 = GetIdx(_t235, 1D);
b_234 = _t237; }
}
if (Ge(s_229, a_233)) {
n_231 = b_234;
}
}
}
return n_231;
return default;
}, 1, "", true);
HS_58 = Fn((V _arrowThis245, int _argc238, V s_244, V _a241, V _a242, V _a243, V[] _rest239) => {
return ((V)((LeN(s_244, RS_46) ? SH_48 : (SH_48 + (RH_47 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_244) - RS_46) / (LEN_45 - RS_46)))), ((V)(0D)), ((V)(1D)))), 2D))))));
}, 1, "", true);
TIERS_59 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_60 = Fn((V _arrowThis253, int _argc246, V v_252, V _a249, V _a250, V _a251, V[] _rest247) => {
V t_254 = default;
t_254 = GetI(TIERS_59, 0);
{
foreach (V _k255 in new JsIter(TIERS_59)) {
V q_256 = default;
q_256 = _k255;
if (Ge(v_252, GetI(q_256, 0))) {
t_254 = q_256;
}
}
}
return t_254;
return default;
}, 1, "", true);
DEF_61 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.34)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.38)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(12D)), ((V)(0.75)), ((V)(18D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.32)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.34)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.44)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.42)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.4)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(26D)), ((V)(0.95)), ((V)(18D)), ((V)("ramp")), ((V)(1D))));
LOOK_62 = Lit(ref _sh[16], _ln[16], Lit(ref _sh[13], _ln[13], Arr(((V)("#ff7a8a")), ((V)("#ffa95a")), ((V)("#ffdc5a")), ((V)("#7fd870")), ((V)("#5cb8ff")), ((V)("#a98bff"))), ((V)("#ffffff")), ((V)("#e6e0f6")), ((V)("#cfc6ec")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#c9b8f2")), ((V)("#ffffff")), ((V)("#a89ad0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[14], _ln[14], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[15], _ln[15], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_63 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
ART_64 = Lit(ref _sh[17], _ln[17], Fn((V _arrowThis263, int _argc257, V _a259, V _a260, V _a261, V _a262, V[] _rest258) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis270, int _argc264, V _a266, V _a267, V _a268, V _a269, V[] _rest265) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis277, int _argc271, V _a273, V _a274, V _a275, V _a276, V[] _rest272) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis284, int _argc278, V _a280, V _a281, V _a282, V _a283, V[] _rest279) => {
MC[] _mc287 = _mc;
V a_285 = default;
V b_286 = default;
a_285 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((-38D))), ((V)(9D)));
b_286 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(38D)), ((V)(9D)));
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(30D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M").V(Call(P2_30, V.Undef, a_285)).S("L").V(Call(P2_30, V.Undef, b_286)).S("\" stroke=\"#7a4a26\" stroke-width=\"20\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, a_285)).S("L").V(Call(P2_30, V.Undef, b_286)).S("\" stroke=\"#a46c3a\" stroke-width=\"15\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetI(a_285, 0), ((V)(8D))), ((V)((ToNum(GetI(a_285, 1)) - 7D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_286, 0)) - 4D))), ((V)((ToNum(GetI(b_286, 1)) - 6D)))))).S("\" stroke=\"#c48a52\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetI(a_285, 0), ((V)(12D))), Add(GetI(a_285, 1), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_286, 0)) - 10D))), Add(GetI(b_286, 1), ((V)(3D)))))).S("\" stroke=\"#7a4a26\" stroke-width=\"1.8\" stroke-linecap=\"round\" opacity=\"0.7\"/>").S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_285, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_285, 1))).S("\" rx=\"7\" ry=\"9.5\" transform=\"rotate(-24 ").V(InvokeC(Call(P2_30, V.Undef, a_285), "replace", ref _mc287[6], ((V)(" ")), ((V)(" ")))).S(")\" fill=\"#f0c98e\" stroke=\"#7a4a26\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_285, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_285, 1))).S("\" rx=\"3.4\" ry=\"5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_285)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.4\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_286, 0)) - 14D))), ((V)((ToNum(GetI(b_286, 1)) - 9D)))))).S("q3 -9 9 -8\" stroke=\"#6fbf55\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_286, 0)) - 5D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_286, 1)) - 17D))))).S("\" rx=\"4\" ry=\"2.4\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis294, int _argc288, V _a290, V _a291, V _a292, V _a293, V[] _rest289) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(13D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<g class=\"ygs-tip\">").V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(9D)), ((V)("fill=\"#f1d48a\"")))).S("<path d=\"M-10 -20L10 -20L8 0L-8 0Z\" fill=\"#4fc6c0\" stroke=\"#24877f\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><ellipse cy=\"-20\" rx=\"10\" ry=\"3.4\" fill=\"#2e9e96\" stroke=\"#24877f\" stroke-width=\"1.6\"/><path d=\"M-10 -20Q0 -34 10 -20\" stroke=\"#ff7a8a\" stroke-width=\"2.2\" fill=\"none\"/><path d=\"M-9 -12H9\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.7\"/></g>").End()));
}, 0, "bucket", true), Fn((V _arrowThis301, int _argc295, V _a297, V _a298, V _a299, V _a300, V[] _rest296) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 2C-20 -8 -8 -13 0 -13C10 -13 20 -8 24 2Z\" fill=\"#f1d48a\" stroke=\"#c9a456\" stroke-width=\"1.8\"/><path d=\"M-10 -6h3M2 -9h3M10 -3h3M-3 -2h3\" stroke=\"#c9a456\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M6 -10L14 -26\" stroke=\"#ff7a8a\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M12 -30L18 -26L14 -20L9 -24Z\" fill=\"#ffb84a\" stroke=\"#d07a20\" stroke-width=\"1.2\"/></g>").End()));
}, 0, "sand", true), Fn((V _arrowThis308, int _argc302, V _a304, V _a305, V _a306, V _a307, V[] _rest303) => {
MC[] _mc326 = _mc;
JsStrBuf s_309 = null;
s_309 = new JsStrBuf(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.15\"")))).S("<g class=\"ygs-pop\">").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-2D))), ((V)("#ff9a3a")), ((V)(20D))), Arr(((V)((-2D))), ((V)((-6D))), ((V)("#ffcf3a")), ((V)((-30D)))), Arr(((V)(10D)), ((V)((-1D))), ((V)("#e8623a")), ((V)(60D))), Arr(((V)((-6D))), ((V)(2D)), ((V)("#ffb84a")), ((V)(100D))), Arr(((V)(4D)), ((V)((-10D))), ((V)("#d9482a")), ((V)((-70D)))), Arr(((V)(16D)), ((V)((-6D))), ((V)("#ffd84a")), ((V)(10D))), Arr(((V)((-18D))), ((V)((-8D))), ((V)("#e8623a")), ((V)(140D)))), "forEach", ref _mc326[7], Fn((V _arrowThis325, int _argc310, V _a312, V _a313, V _a314, V _a315, V[] _rest311) => {
V x_318 = default;
V y_320 = default;
V c_322 = default;
V r_324 = default;
{ V _t316 = ListOf(_a312);
{ V _t317 = GetIdx(_t316, 0D);
x_318 = _t317; }
{ V _t319 = GetIdx(_t316, 1D);
y_320 = _t319; }
{ V _t321 = GetIdx(_t316, 2D);
c_322 = _t321; }
{ V _t323 = GetIdx(_t316, 3D);
r_324 = _t323; }
}
s_309.S("<path transform=\"translate(").V(x_318).S(" ").V(y_320).S(") rotate(").V(r_324).S(")\" d=\"M-8 0Q-3 -6 4 -5Q9 -2 8 0Q4 5 -3 4Q-7 3 -8 0Z\" fill=\"").V(c_322).S("\" stroke=\"#9a3a1a\" stroke-width=\"1\"/>");
return default;
}, 1, "", true));
return ((V)(string.Concat(s_309.Str, "</g>")));
return default;
}, 0, "leaves", true), Fn((V _arrowThis334, int _argc327, V it_333, V _a330, V _a331, V _a332, V[] _rest328) => {
IC[] _ic335 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_61, "mud", ref _ic335[13]), "hs", ref _ic335[14]), ((V)((ToNum(GetC(GetC(DEF_61, "mud", ref _ic335[15]), "hw", ref _ic335[16])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_333, "s", ref _ic335[17])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_61, "mud", ref _ic335[18]), "hs", ref _ic335[19])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_61, "mud", ref _ic335[20]), "hw", ref _ic335[21])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_333, "s", ref _ic335[22])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis343, int _argc336, V it_342, V _a339, V _a340, V _a341, V[] _rest337) => {
IC[] _ic344 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_61, "slick", ref _ic344[23]), "hs", ref _ic344[24]), ((V)((ToNum(GetC(GetC(DEF_61, "slick", ref _ic344[25]), "hw", ref _ic344[26])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_342, "s", ref _ic344[27])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis351, int _argc345, V _a347, V _a348, V _a349, V _a350, V[] _rest346) => {
MC[] _mc361 = _mc;
JsStrBuf s_352 = null;
s_352 = new JsStrBuf(JsStrBuf.Begin().S("<path class=\"ygs-glow\" d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-34D))), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)(24D))), Call(G3_31, V.Undef, ((V)((-34D))), ((V)(24D)))))).S("\" fill=\"#ffe36e\" stroke=\"#d79a22\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>").End());
InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "forEach", ref _mc361[8], Fn((V _arrowThis360, int _argc353, V d_359, V _a356, V _a357, V _a358, V[] _rest354) => {
s_352.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_359) - 9D))), ((V)((-14D)))), Call(G3_31, V.Undef, Add(d_359, ((V)(5D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_359) - 9D))), ((V)(14D))), Call(G3_31, V.Undef, ((V)((ToNum(d_359) - 3D))), ((V)(14D))), Call(G3_31, V.Undef, Add(d_359, ((V)(11D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_359) - 3D))), ((V)((-14D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
return ((V)(s_352.Str));
return default;
}, 0, "gold", true), Fn((V _arrowThis368, int _argc362, V _a364, V _a365, V _a366, V _a367, V[] _rest363) => {
double w_369 = 0;
V top_370 = default;
JsStrBuf s_371 = null;
w_369 = (0.95 * HW_28);
top_370 = Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_369))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_369))), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_369)), ((V)(18D))), Call(G3_31, V.Undef, ((V)((-30D))), ((V)(w_369)), ((V)(0D))));
s_371 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_369))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_369))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_369))), ((V)(18D)))))).S("\" fill=\"#9a6232\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>").S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_369))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_369)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_369)), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_369))), ((V)(18D)))))).S("\" fill=\"#b47740\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"").V(Call(poly_32, V.Undef, top_370)).S("\" fill=\"#e2ad74\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>").End());
{
double i_372 = 0;
i_372 = 1D;
while (true) {
if (!((i_372 < 4D))) break;
double ds_374 = 0;
ds_374 = ((-30D) + (i_372 * 15D));
s_371.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_374)), ((V)((-w_369))), ((V)(((ds_374 + 30D) * 0.3)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_374)), ((V)(w_369)), ((V)(((ds_374 + 30D) * 0.3)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>");
i_372++;
}
}
return ((V)(JsStrBuf.Begin().S(s_371.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-8D))), ((V)((-10D))), ((V)(6.6))), Call(G3_31, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(11.4))), Call(G3_31, V.Undef, ((V)((-8D))), ((V)(10D)), ((V)(6.6)))))).S("\" fill=\"#ffd84a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>").End()));
return default;
}, 0, "ramp", true));
tree_65 = Fn((V _arrowThis384, int _argc375, V k_381, V c1_382, V c2_383, V _a380, V[] _rest376) => {
MC[] _mc399 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_381)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_381)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_381)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_381)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_381)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc399[9], Fn((V _arrowThis398, int _argc385, V _a387, V _a388, V _a389, V _a390, V[] _rest386) => {
V x_393 = default;
V y_395 = default;
V r_397 = default;
{ V _t391 = ListOf(_a387);
{ V _t392 = GetIdx(_t391, 0D);
x_393 = _t392; }
{ V _t394 = GetIdx(_t391, 1D);
y_395 = _t394; }
{ V _t396 = GetIdx(_t391, 2D);
r_397 = _t396; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_393) * ToNum(k_381)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_395) * ToNum(k_381)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_397) * ToNum(k_381)))))).S("\" fill=\"").V(c1_382).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc399[10], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_381)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_381)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_381)))))).S("\" fill=\"").V(c2_383).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_381)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_381)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_381)))))).S("\" fill=\"").V(c2_383).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_66 = Fn((V _arrowThis408, int _argc400, V k_406, V c_407, V _a404, V _a405, V[] _rest401) => {
MC[] _mc423 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_406)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc423[11], Fn((V _arrowThis422, int _argc409, V _a411, V _a412, V _a413, V _a414, V[] _rest410) => {
V x_417 = default;
V y_419 = default;
V r_421 = default;
{ V _t415 = ListOf(_a411);
{ V _t416 = GetIdx(_t415, 0D);
x_417 = _t416; }
{ V _t418 = GetIdx(_t415, 1D);
y_419 = _t418; }
{ V _t420 = GetIdx(_t415, 2D);
r_421 = _t420; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_417) * ToNum(k_406)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_419) * ToNum(k_406)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_421) * ToNum(k_406)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc423[12], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_406)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_406)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_406)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_407) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc423[13], Fn((V _arrowThis435, int _argc424, V _a426, V _a427, V _a428, V _a429, V[] _rest425) => {
V x_432 = default;
V y_434 = default;
{ V _t430 = ListOf(_a426);
{ V _t431 = GetIdx(_t430, 0D);
x_432 = _t431; }
{ V _t433 = GetIdx(_t430, 1D);
y_434 = _t433; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_432) * ToNum(k_406)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_434) * ToNum(k_406)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_406)))))).S("\" fill=\"").V(c_407).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc423[14], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_67 = Fn((V _arrowThis443, int _argc436, V sd_442, V _a439, V _a440, V _a441, V[] _rest437) => {
V R_444 = default;
JsStrBuf s_445 = null;
R_444 = Call(rnd_37, V.Undef, sd_442);
s_445 = JsStrBuf.Local("");
{
double i_446 = 0;
i_446 = 0D;
while (true) {
if (!((i_446 < 5D))) break;
double x_448 = 0;
double y_449 = 0;
double h_450 = 0;
V c_451 = default;
x_448 = ((ToNum(Call(R_444, V.Undef)) - 0.5) * 30D);
y_449 = ((ToNum(Call(R_444, V.Undef)) - 0.5) * 10D);
h_450 = (8D + (ToNum(Call(R_444, V.Undef)) * 8D));
c_451 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_446 % 5D));
s_445.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_448)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_449)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_449 - h_450))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_452 = 0;
j_452 = 0D;
while (true) {
if (!((j_452 < 5D))) break;
s_445.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_448 + (FdLibm.Cos((j_452 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_449 - h_450) + (FdLibm.Sin((j_452 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_451).S("\"/>");
j_452++;
}
}
s_445.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_448)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_449 - h_450))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_446++;
}
}
return ((V)(s_445.Str));
return default;
}, 1, "", true);
pinwheel_68 = Fn((V _arrowThis461, int _argc454, V c_460, V _a457, V _a458, V _a459, V[] _rest455) => {
MC[] _mc471 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc471[15], Fn((V _arrowThis470, int _argc462, V a_468, V i_469, V _a466, V _a467, V[] _rest463) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_468).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_460, ((V)("#ffffff")), c_460, ((V)("#ffd84a"))), i_469)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc471[16], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_69 = Fn((V _arrowThis478, int _argc472, V _a474, V _a475, V _a476, V _a477, V[] _rest473) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_70 = Fn((V _arrowThis485, int _argc479, V _a481, V _a482, V _a483, V _a484, V[] _rest480) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_71 = Fn((V _arrowThis492, int _argc486, V _a488, V _a489, V _a490, V _a491, V[] _rest487) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_72 = Fn((V _arrowThis499, int _argc493, V _a495, V _a496, V _a497, V _a498, V[] _rest494) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_73 = Fn((V _arrowThis506, int _argc500, V _a502, V _a503, V _a504, V _a505, V[] _rest501) => {
MC[] _mc517 = _mc;
IC[] _ic516 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic516[28]), V.Undef, ((V)(10D)))).V, "map", ref _mc517[17], Fn((V _arrowThis515, int _argc507, V __513, V i_514, V _a511, V _a512, V[] _rest508) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_514) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc517[18], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_74 = Fn((V _arrowThis524, int _argc518, V _a520, V _a521, V _a522, V _a523, V[] _rest519) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_75 = Fn((V _arrowThis531, int _argc525, V _a527, V _a528, V _a529, V _a530, V[] _rest526) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_76 = Fn((V _arrowThis538, int _argc532, V _a534, V _a535, V _a536, V _a537, V[] _rest533) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_77 = Fn((V _arrowThis545, int _argc539, V _a541, V _a542, V _a543, V _a544, V[] _rest540) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_78 = Fn((V _arrowThis553, int _argc546, V len_552, V _a549, V _a550, V _a551, V[] _rest547) => {
V s_554 = default;
V a_555 = default;
V b_556 = default;
V a2_557 = default;
V b2_558 = default;
s_554 = Call(gEl_35, V.Undef, ((V)((ToNum(len_552) / 2D))), ((V)(3D)), ((V)((ToNum(len_552) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_555 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_556 = Call(G3_31, V.Undef, len_552, ((V)(0D)), ((V)(9D)));
a2_557 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_558 = Call(G3_31, V.Undef, len_552, ((V)(0D)), ((V)(18D)));
s_554 = ((V)(JsStrBuf.Begin().V(s_554).S("<path d=\"M").V(Call(P2_30, V.Undef, a_555)).S("L").V(Call(P2_30, V.Undef, b_556)).S("M").V(Call(P2_30, V.Undef, a2_557)).S("L").V(Call(P2_30, V.Undef, b2_558)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_559 = 0;
d_559 = 0D;
while (true) {
if (!(Le(((V)(d_559)), len_552))) break;
Tup q_561 = default;
q_561 = CallT(G3_31, V.Undef, ((V)(d_559)), ((V)(0D)), ((V)(0D)));
s_554 = ((V)(JsStrBuf.Begin().V(s_554).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_561.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_561.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_561.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_561.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_561.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_561.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_561.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_561.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_559 = (d_559 + 14D);
}
}
return s_554;
return default;
}, 1, "", true);
bed_79 = Fn((V _arrowThis569, int _argc562, V sd_568, V _a565, V _a566, V _a567, V[] _rest563) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_568)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_67, V.Undef, sd_568)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc2099[279], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_63).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: drag up or down (or use the arrow keys) to switch sides.")), ((V)("Splash slicks and gold arrows speed you up. Rocks, gnomes, hay, mud and sand slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[18], _ln[18], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[19], _ln[19], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[20], _ln[20], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self570, int _argc571, V ctx_577, V _a574, V _a575, V _a576, V[] _rest572) => {
MC[] _mc1895 = _mc;
IC[] _ic1856 = _ic;
V bg_578 = default;
V fg_579 = default;
V W_580 = default;
V H_581 = default;
V look_582 = default;
V slideBg_583 = default;
V wB_584 = default;
V gStart_585 = default;
V gGround_586 = default;
V gEnd_587 = default;
V gDecal_588 = default;
V gShadow_589 = default;
V gBack_590 = default;
V scB_591 = default;
V wF_592 = default;
V gStartF_593 = default;
V gNear_594 = default;
V gEndF_595 = default;
V gFront_596 = default;
V scF_597 = default;
V speedL_598 = default;
V hud_599 = default;
V meSh_600 = default;
V stands_601 = default;
V riderD_602 = default;
V sortIn_603 = default;
V addStand_604 = default;
V dropStand_605 = default;
V chunks_606 = default;
V Lp_607 = default;
V post_608 = default;
V surface_609 = default;
V farSide_610 = default;
V farWall_611 = default;
V nearSide_612 = default;
V buildChunk_613 = default;
V dropChunk_614 = default;
V ensure_615 = default;
V buildStatic_616 = default;
V items_617 = default;
double nextI_618 = 0;
V alive_619 = default;
V gen_620 = default;
V spawn_621 = default;
V despawn_622 = default;
V feed_623 = default;
V sp_624 = default;
V ARC_625 = default;
double arcL_626 = 0;
V spArc_627 = default;
V spTx_628 = default;
V tierG_629 = default;
V tierR_630 = default;
V tierTx_631 = default;
V pg_632 = default;
V pgF_633 = default;
V pgD_634 = default;
V lines_635 = default;
V flash_636 = default;
V AU_637 = default;
V windOn_638 = default;
V windSet_639 = default;
V windOff_640 = default;
V me_641 = default;
Tup C0_642 = default;
Tup C1_643 = default;
double Z0_644 = 0;
V tNow_645 = default;
V friends_646 = default;
V pool_647 = default;
V st_648 = default;
V scr_649 = default;
V reset_650 = default;
V drag_651 = default;
V api_652 = default;
V botSteer_653 = default;
V hits_654 = default;
V launch_655 = default;
V transition_656 = default;
V poolScene_657 = default;
V camera_658 = default;
V place_659 = default;
V hud__660 = default;
if (_self570.IsNullish) _self570 = GlobalV;
sortIn_603 = Fn((V _self661, int _argc662, V o_668, V fr_669, V _a666, V _a667, V[] _rest663) => {
MC[] _mc675 = _mc;
IC[] _ic673 = _ic;
V par_670 = default;
V @ref_671 = default;
if (_self661.IsNullish) _self661 = GlobalV;
par_670 = (Truthy(fr_669) ? gFront_596 : gBack_590);
@ref_671 = V.Null;
{
V c_672 = default;
c_672 = GetC(par_670, "firstChild", ref _ic673[29]);
while (true) {
if (!(Truthy(c_672))) break;
if (Gt(GetC(c_672, "_d", ref _ic673[30]), GetC(o_668, "d", ref _ic673[31]))) {
@ref_671 = c_672;
break;
}
c_672 = GetC(c_672, "nextSibling", ref _ic673[32]);
}
}
SetC(GetC(o_668, "el", ref _ic673[34]), "_d", GetC(o_668, "d", ref _ic673[33]), ref _ic673[35]);
InvokeC(par_670, "insertBefore", ref _mc675[19], GetC(o_668, "el", ref _ic673[36]), @ref_671);
SetC(o_668, "fr", fr_669, ref _ic673[37]);
return default;
}, 2, "sortIn", false);
addStand_604 = Fn((V _self676, int _argc677, V html_683, V s_684, V l_685, V h_686, V[] _rest678) => {
MC[] _mc691 = _mc;
IC[] _ic690 = _ic;
V el_687 = default;
V o_688 = default;
if (_self676.IsNullish) _self676 = GlobalV;
el_687 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[21], _ln[21], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_684, l_685, (h_686 is var _t689 && Truthy(_t689) ? _t689 : ((V)(0D)))))).S(")").End()))));
SetC(el_687, "innerHTML", html_683, ref _ic690[38]);
o_688 = Lit(ref _sh[22], _ln[22], el_687, CallT(Wp_29, V.Undef, s_684, l_685, ((V)(0D))).Get(1), V.Null);
PushC(stands_601, ref _mc691[20], o_688);
Call(sortIn_603, V.Undef, o_688, (Gt(GetC(o_688, "d", ref _ic690[39]), riderD_602) ? V.True : V.False));
return o_688;
return default;
}, 4, "addStand", false);
dropStand_605 = Fn((V _self692, int _argc693, V o_699, V _a696, V _a697, V _a698, V[] _rest694) => {
MC[] _mc702 = _mc;
IC[] _ic701 = _ic;
V i_700 = default;
if (_self692.IsNullish) _self692 = GlobalV;
InvokeC(GetC(o_699, "el", ref _ic701[40]), "remove", ref _mc702[21]);
i_700 = InvokeC(stands_601, "indexOf", ref _mc702[22], o_699);
if (GeN(i_700, 0D)) {
InvokeC(stands_601, "splice", ref _mc702[23], i_700, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_609 = Fn((V _self703, int _argc704, V a_710, V b_711, V _a708, V _a709, V[] _rest705) => {
MC[] _mc726 = _mc;
IC[] _ic715 = _ic;
V L_712 = default;
JsStrBuf d_713 = null;
V R_714 = default;
if (_self703.IsNullish) _self703 = GlobalV;
L_712 = GetK(LOOK_62, look_582);
d_713 = new JsStrBuf("");
if (Le(b_711, a_710)) {
return ((V)(d_713.Str));
}
if (Truthy(GetC(L_712, "bands", ref _ic715[41]))) {
V n_716 = default;
n_716 = GetLen(GetC(L_712, "bands", ref _ic715[42]));
InvokeC(GetC(L_712, "bands", ref _ic715[43]), "forEach", ref _mc726[24], Fn((V _arrowThis725, int _argc717, V c_723, V i_724, V _a721, V _a722, V[] _rest718) => {
d_713.S("<path d=\"").V(Call(quad_33, V.Undef, a_710, b_711, ((V)(((-1D) + ((2D * ToNum(i_724)) / ToNum(n_716))))), ((V)(((-1D) + ((2D * ToNum(Add(i_724, ((V)(1D))))) / ToNum(n_716))))), ((V)(SH_48)))).S("\" fill=\"").V(c_723).S("\" stroke=\"").V(c_723).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_727 = 0;
s_727 = (System.Math.Floor((ToNum(a_710) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_727)), b_711))) break;
double x0_729 = 0;
double x1_730 = 0;
x0_729 = Max(s_727, ToNum(a_710));
x1_730 = Min((s_727 + 36D), ToNum(b_711));
d_713.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_729)), ((V)(x1_730)), ((V)((-1D))), ((V)(1D)), ((V)(SH_48)))).S("\" fill=\"").V(GetIdx(GetC(L_712, "planks", ref _ic715[44]), ((double)(ToInt32(Round((s_727 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_712, "seam", ref _ic715[45])).S("\" stroke-width=\"1\"/>");
s_727 = (s_727 + 36D);
}
}
}
{
double s_731 = 0;
s_731 = (System.Math.Ceiling((ToNum(a_710) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_731)), b_711))) break;
V seam_733 = default;
seam_733 = (((s_731 % 150D) == 0D) ? V.True : V.False);
d_713.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_731)), ((V)((-1D))), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_731)), ((V)(1D)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_712, "seam", ref _ic715[46])).S("\" stroke-width=\"").N((Truthy(seam_733) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_733) ? 0.6 : 0.35)).S("\"/>");
s_731 = (s_731 + 50D);
}
}
R_714 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_710)) + 7D))));
{
double k_734 = 0;
k_734 = 0D;
while (true) {
if (!((k_734 < 4D))) break;
V s_736 = default;
double l_737 = 0;
s_736 = Add(a_710, ((V)((ToNum(Call(R_714, V.Undef)) * (ToNum(b_711) - ToNum(a_710))))));
l_737 = ((-0.8) + (ToNum(Call(R_714, V.Undef)) * 1.6));
if (Lt(Add(s_736, ((V)(40D))), b_711)) {
d_713.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_736, ((V)(l_737)), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, Add(Add(s_736, ((V)(26D))), ((V)((ToNum(Call(R_714, V.Undef)) * 20D)))), ((V)(l_737)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_712, "shine", ref _ic715[47])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_734++;
}
}
return ((V)(d_713.Str));
return default;
}, 2, "surface", false);
farSide_610 = Fn((V _self738, int _argc739, V a_745, V b_746, V _a743, V _a744, V[] _rest740) => {
IC[] _ic751 = _ic;
V L_747 = default;
JsStrBuf d_748 = null;
if (_self738.IsNullish) _self738 = GlobalV;
L_747 = GetK(LOOK_62, look_582);
d_748 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_745, b_746, ((V)((-1.1))), ((V)(1.1)), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.14\"/>").End());
{
double x_749 = 0;
x_749 = (System.Math.Ceiling((ToNum(a_745) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(x_749)), b_746))) break;
d_748.V(Call(post_608, V.Undef, L_747, ((V)(x_749)), ((V)(1.06)), ((V)(0D)), ((V)((SH_48 - 6D))), ((V)(5D))));
if (((((x_749 / 70D) % 2D) == 0D) && ((x_749 + 70D) <= RS_46))) {
d_748.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(x_749)), ((V)(1.06)), ((V)(6D))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)((x_749 + 70D))), ((V)(1.06)), ((V)((SH_48 - 12D)))))).S("\" stroke=\"").V(GetC(L_747, "postD", ref _ic751[48])).S("\" stroke-width=\"2.6\" opacity=\"0.7\"/>");
}
x_749 = (x_749 + 70D);
}
}
return ((V)(d_748.Str));
return default;
}, 2, "farSide", false);
nearSide_612 = Fn((V _self752, int _argc753, V a_759, V b_760, V _a757, V _a758, V[] _rest754) => {
IC[] _ic765 = _ic;
V L_761 = default;
JsStrBuf d_762 = null;
if (_self752.IsNullish) _self752 = GlobalV;
L_761 = GetK(LOOK_62, look_582);
d_762 = JsStrBuf.Local("");
{
double x_763 = 0;
x_763 = (System.Math.Ceiling((ToNum(a_759) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(x_763)), b_760))) break;
d_762.V(Call(post_608, V.Undef, L_761, ((V)(x_763)), ((V)((-1.06))), ((V)(0D)), ((V)((SH_48 - 6D))), ((V)(5D))));
x_763 = (x_763 + 70D);
}
}
return ((V)(JsStrBuf.Begin().S(d_762.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, a_759, ((V)((-1.12))), ((V)((SH_48 - 9D)))), Call(Wp_29, V.Undef, b_760, ((V)((-1.12))), ((V)((SH_48 - 9D)))), Call(Wp_29, V.Undef, b_760, ((V)((-1.12))), ((V)((SH_48 + WH_49)))), Call(Wp_29, V.Undef, a_759, ((V)((-1.12))), ((V)((SH_48 + WH_49))))))).S("\" fill=\"").V(GetC(L_761, "side", ref _ic765[49])).S("\"/><path d=\"").V(Call(quad_33, V.Undef, a_759, b_760, ((V)((-1.12))), ((V)((-1D))), ((V)((SH_48 + WH_49))))).S("\" fill=\"").V(GetC(L_761, "top", ref _ic765[50])).S("\" stroke=\"").V(GetC(L_761, "side", ref _ic765[51])).S("\" stroke-width=\"1\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_759, ((V)((-1.12))), ((V)((SH_48 - 9D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, b_760, ((V)((-1.12))), ((V)((SH_48 - 9D)))))).S("\" stroke=\"#000\" stroke-opacity=\"0.15\" stroke-width=\"2\"/>").End()));
return default;
}, 2, "nearSide", false);
buildChunk_613 = Fn((V _self766, int _argc767, V i_773, V _a770, V _a771, V _a772, V[] _rest768) => {
MC[] _mc822 = _mc;
IC[] _ic819 = _ic;
double s0_774 = 0;
double s1_775 = 0;
V R_776 = default;
V sec_777 = default;
JsStrBuf d_778 = null;
JsStrBuf dn_779 = null;
V clear_780 = default;
V g_781 = default;
V @ref_782 = default;
V gn_783 = default;
V st_784 = default;
double n_785 = 0;
if (_self766.IsNullish) _self766 = GlobalV;
s0_774 = (ToNum(i_773) * CS_44);
s1_775 = (s0_774 + CS_44);
R_776 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_773) * 37D)))));
sec_777 = Call(secAt_57, V.Undef, ((V)(s0_774)));
d_778 = JsStrBuf.Local("");
dn_779 = JsStrBuf.Local("");
clear_780 = Fn((V _arrowThis794, int _argc786, V s_792, V lp_793, V _a790, V _a791, V[] _rest787) => {
return ((((LtN(s_792, 60D) && GtN(s_792, (T0_53 - 170D))) && GtN(lp_793, (-170D))) && LtN(lp_793, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_795 = 0;
k_795 = 0D;
while (true) {
if (!((k_795 < 4D))) break;
double s_797 = 0;
double lp_798 = 0;
s_797 = (s0_774 + (ToNum(Call(R_776, V.Undef)) * CS_44));
lp_798 = ((k_795 > 1D) ? ((-90D) - (ToNum(Call(R_776, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_776, V.Undef)) * 380D)));
if (Truthy(Call(clear_780, V.Undef, ((V)(s_797)), ((V)(lp_798))))) {
goto _cont796;
}
d_778.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_776, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_776, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_795)), i_773))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_797)), Call(Lp_607, V.Undef, ((V)(lp_798))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_795) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont796: ;
k_795++;
}
}
{
double k_799 = 0;
k_799 = 0D;
while (true) {
if (!((k_799 < 26D))) break;
double s_801 = 0;
double lp_802 = 0;
Tup p_803 = default;
double q_804 = 0;
s_801 = (s0_774 + (ToNum(Call(R_776, V.Undef)) * CS_44));
lp_802 = ((k_799 < 11D) ? ((-75D) - (ToNum(Call(R_776, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_776, V.Undef)) * 420D)));
p_803 = CallT(Wp_29, V.Undef, ((V)(s_801)), Call(Lp_607, V.Undef, ((V)(lp_802))), ((V)(0D)));
q_804 = (0.8 + (ToNum(Call(R_776, V.Undef)) * 0.5));
if (Truthy(Call(clear_780, V.Undef, ((V)(s_801)), ((V)(lp_802))))) {
goto _cont800;
}
d_778.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_803.Get(0)) - (4D * q_804)))))).S(" ").V(Call(r2_20, V.Undef, p_803.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_804))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_804))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_804))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_804))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_804))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_804))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_804))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_804))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont800: ;
k_799++;
}
}
{
double k_805 = 0;
k_805 = 0D;
while (true) {
if (!((k_805 < 8D))) break;
double s_807 = 0;
double lp_808 = 0;
Tup p_809 = default;
V c_810 = default;
s_807 = (s0_774 + (ToNum(Call(R_776, V.Undef)) * CS_44));
lp_808 = (LtN(Call(R_776, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_776, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_776, V.Undef)) * 380D)));
p_809 = CallT(Wp_29, V.Undef, ((V)(s_807)), Call(Lp_607, V.Undef, ((V)(lp_808))), ((V)(0D)));
c_810 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_805 % 4D));
if (Truthy(Call(clear_780, V.Undef, ((V)(s_807)), ((V)(lp_808))))) {
goto _cont806;
}
{
double j_811 = 0;
j_811 = 0D;
while (true) {
if (!((j_811 < 5D))) break;
d_778.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_809.Get(0), ((V)((FdLibm.Cos((j_811 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_809.Get(1), ((V)((FdLibm.Sin((j_811 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_810).S("\"/>");
j_811++;
}
}
_cont806: ;
k_805++;
}
}
if (SEqS(sec_777, "farm")) {
{
double k_813 = 0;
k_813 = 0D;
while (true) {
if (!((k_813 < 2D))) break;
double s_815 = 0;
double lp_816 = 0;
s_815 = (s0_774 + (ToNum(Call(R_776, V.Undef)) * CS_44));
lp_816 = (120D + (ToNum(Call(R_776, V.Undef)) * 200D));
d_778.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_813)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_815)), Call(Lp_607, V.Undef, ((V)(lp_816))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_813++;
}
}
}
if (((s0_774 < RS_46) && (s1_775 > SD0_54))) {
double a_817 = 0;
double b_818 = 0;
a_817 = Max(s0_774, SD0_54);
b_818 = Min(s1_775, RS_46);
d_778.V(Add(Add(Call(farSide_610, V.Undef, ((V)(a_817)), ((V)(b_818))), Call(surface_609, V.Undef, ((V)(a_817)), ((V)(b_818)))), Call(farWall_611, V.Undef, ((V)(a_817)), ((V)(b_818)))));
dn_779.V(Call(nearSide_612, V.Undef, ((V)(a_817)), ((V)(b_818))));
}
g_781 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(g_781, "innerHTML", ((V)(d_778.Str)), ref _ic819[52]);
SetC(g_781, "_i", i_773, ref _ic819[53]);
@ref_782 = V.Null;
{
V c_820 = default;
c_820 = GetC(gGround_586, "firstChild", ref _ic819[54]);
while (true) {
if (!(Truthy(c_820))) break;
if (Gt(GetC(c_820, "_i", ref _ic819[55]), i_773)) {
@ref_782 = c_820;
break;
}
c_820 = GetC(c_820, "nextSibling", ref _ic819[56]);
}
}
InvokeC(gGround_586, "insertBefore", ref _mc822[25], g_781, @ref_782);
gn_783 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(gn_783, "innerHTML", ((V)(dn_779.Str)), ref _ic819[57]);
SetC(gn_783, "_i", i_773, ref _ic819[58]);
@ref_782 = V.Null;
{
V c_823 = default;
c_823 = GetC(gNear_594, "firstChild", ref _ic819[59]);
while (true) {
if (!(Truthy(c_823))) break;
if (Gt(GetC(c_823, "_i", ref _ic819[60]), i_773)) {
@ref_782 = c_823;
break;
}
c_823 = GetC(c_823, "nextSibling", ref _ic819[61]);
}
}
InvokeC(gNear_594, "insertBefore", ref _mc822[26], gn_783, @ref_782);
st_784 = Arr();
n_785 = (8D + System.Math.Floor((ToNum(Call(R_776, V.Undef)) * 4D)));
{
double k_825 = 0;
k_825 = 0D;
while (true) {
if (!((k_825 < n_785))) break;
double s_827 = 0;
V far_828 = default;
V r_829 = default;
V html_830 = default;
V lp_831 = default;
s_827 = (s0_774 + (ToNum(Call(R_776, V.Undef)) * CS_44));
far_828 = (LtN(Call(R_776, V.Undef), 0.62) ? V.True : V.False);
r_829 = Call(R_776, V.Undef);
html_830 = V.Undef;
lp_831 = V.Undef;
if (Truthy(far_828)) {
lp_831 = ((V)((95D + (ToNum(Call(R_776, V.Undef)) * 380D))));
html_830 = (SEqS(sec_777, "farm") ? (LtN(r_829, 0.4) ? Call(haystack_72, V.Undef) : (LtN(r_829, 0.75) ? Call(sunflower_73, V.Undef) : Call(tree_65, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a"))))) : (SEqS(sec_777, "sprinkle") ? (LtN(r_829, 0.45) ? Call(sprinkler_69, V.Undef) : (LtN(r_829, 0.7) ? Call(pinwheel_68, V.Undef, ((V)("#5cb8ff"))) : Call(tree_65, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_777, "garden") ? (LtN(r_829, 0.3) ? Call(birdhouse_70, V.Undef) : (LtN(r_829, 0.55) ? Call(bush_66, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_829, 0.65) && GtN(lp_831, 200D)) ? Call(shed_71, V.Undef) : Call(tree_65, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_829, 0.5) ? Call(tree_65, V.Undef, ((V)((0.8 + (ToNum(Call(R_776, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_829, 0.75) ? Call(bush_66, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_68, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_831 = ((V)(((-85D) - (ToNum(Call(R_776, V.Undef)) * 30D))));
html_830 = (LtN(r_829, 0.45) ? Call(flowers_67, V.Undef, ((V)(((ToNum(i_773) * 7D) + k_825)))) : (LtN(r_829, 0.55) ? ((V)(JsStrBuf.Begin().S("<g transform=\"scale(0.55)\">").V(InvokeC(ART_64, "rock", ref _mc822[27])).S("</g>").End())) : (LtN(r_829, 0.65) ? Call(pinwheel_68, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_825 % 3D))) : ((V)("")))));
if (GeN(r_829, 0.65)) {
lp_831 = ((V)(((-140D) - (ToNum(Call(R_776, V.Undef)) * 180D))));
html_830 = (GtN(r_829, 0.9) ? Call(tree_65, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_829, 0.8) ? Call(bush_66, V.Undef, ((V)(1D)), ((V)((SEqS(sec_777, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_829, 0.72) ? Call(fence_78, V.Undef, ((V)((84D + (Round((ToNum(Call(R_776, V.Undef)) * 3D)) * 14D))))) : Call(bed_79, V.Undef, ((V)(((ToNum(i_773) * 5D) + k_825)))))));
}
}
if (Truthy((html_830 is var _t832 && !Truthy(_t832) ? _t832 : (!(Truthy(Call(clear_780, V.Undef, ((V)(s_827)), lp_831))) ? V.True : V.False)))) {
PushC(st_784, ref _mc822[28], Call(addStand_604, V.Undef, html_830, ((V)(s_827)), Call(Lp_607, V.Undef, lp_831)));
}
k_825++;
}
}
InvokeC(chunks_606, "set", ref _mc822[29], i_773, Lit(ref _sh[23], _ln[23], g_781, gn_783, st_784));
return default;
}, 1, "buildChunk", false);
dropChunk_614 = Fn((V _self833, int _argc834, V i_840, V _a837, V _a838, V _a839, V[] _rest835) => {
MC[] _mc842 = _mc;
IC[] _ic843 = _ic;
V c_841 = default;
if (_self833.IsNullish) _self833 = GlobalV;
c_841 = InvokeC(chunks_606, "get", ref _mc842[30], i_840);
if (!(Truthy(c_841))) {
return default;
}
InvokeC(GetC(c_841, "g", ref _ic843[62]), "remove", ref _mc842[31]);
InvokeC(GetC(c_841, "gn", ref _ic843[63]), "remove", ref _mc842[32]);
InvokeC(GetC(c_841, "st", ref _ic843[64]), "forEach", ref _mc842[33], dropStand_605);
InvokeC(chunks_606, "delete", ref _mc842[34], i_840);
return default;
}, 1, "dropChunk", false);
ensure_615 = Fn((V _self844, int _argc845, V sc_851, V z_852, V _a849, V _a850, V[] _rest846) => {
MC[] _mc856 = _mc;
double a_853 = 0;
double b_854 = 0;
if (_self844.IsNullish) _self844 = GlobalV;
a_853 = System.Math.Floor(((ToNum(sc_851) - (700D / ToNum(z_852))) / CS_44));
b_854 = System.Math.Floor((ToNum(Add(sc_851, ((V)((1300D / ToNum(z_852)))))) / CS_44));
{
foreach (V _k855 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_606, "keys", ref _mc856[35])).V)) {
V i_857 = default;
i_857 = _k855;
if ((LtN(i_857, a_853) || GtN(i_857, b_854))) {
Call(dropChunk_614, V.Undef, i_857);
}
}
}
{
double i_858 = 0;
i_858 = a_853;
while (true) {
if (!((i_858 <= b_854))) break;
if (!(Truthy(InvokeC(chunks_606, "has", ref _mc856[36], ((V)(i_858)))))) {
Call(buildChunk_613, V.Undef, ((V)(i_858)));
}
i_858++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_616 = Fn((V _self860, int _argc861, V _a863, V _a864, V _a865, V _a866, V[] _rest862) => {
MC[] _mc907 = _mc;
IC[] _ic896 = _ic;
V L_867 = default;
JsStrBuf b_868 = null;
JsStrBuf f_869 = null;
double a_870 = 0;
double z_871 = 0;
double lN_872 = 0;
double lF_873 = 0;
double RT_874 = 0;
V bar_875 = default;
V fp_876 = default;
double N_877 = 0;
V sAt_878 = default;
JsStrBuf lip_879 = null;
V edge_880 = default;
V rev_881 = default;
JsStrBuf lipB_882 = null;
V lipF_883 = default;
V lad_884 = default;
if (_self860.IsNullish) _self860 = GlobalV;
L_867 = GetK(LOOK_62, look_582);
b_868 = new JsStrBuf("");
f_869 = JsStrBuf.Local("");
a_870 = T0_53;
z_871 = SD0_54;
lN_872 = (-1.15);
lF_873 = 1.15;
RT_874 = (SH_48 + 56D);
bar_875 = Fn((V _arrowThis893, int _argc885, V pts_891, V w_892, V _a889, V _a890, V[] _rest886) => {
MC[] _mc894 = _mc;
IC[] _ic895 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_891, "map", ref _mc894[37], P2_30), "join", ref _mc894[38], ((V)("L")))).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic895[65])).S("\" stroke-width=\"").V(Add(w_892, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_891, "map", ref _mc894[39], P2_30), "join", ref _mc894[40], ((V)("L")))).S("\" stroke=\"").V(GetC(L_867, "post", ref _ic895[66])).S("\" stroke-width=\"").V(w_892).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_868.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_870 - 14D))), ((V)((z_871 + 20D))), ((V)((lN_872 - 0.15))), ((V)((lF_873 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_608, V.Undef, L_867, ((V)(a_870)), ((V)(lF_873)), ((V)(0D)), ((V)(RT_874)), ((V)(7D)))).V(Call(post_608, V.Undef, L_867, ((V)(a_870)), ((V)(lN_872)), ((V)(0D)), ((V)(RT_874)), ((V)(7D)))).V(Call(post_608, V.Undef, L_867, ((V)(z_871)), ((V)(lF_873)), ((V)(0D)), ((V)(RT_874)), ((V)(7D))));
b_868.V(Add(Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lF_873)), ((V)(10D))), Call(Wp_29, V.Undef, ((V)(z_871)), ((V)(lF_873)), ((V)((SH_48 - 14D))))), ((V)(3.6))), Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lN_872)), ((V)(10D))), Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lF_873)), ((V)((SH_48 - 14D))))), ((V)(3.6)))));
b_868.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_870)), ((V)(z_871)), ((V)(lN_872)), ((V)(lF_873)), ((V)(SH_48)))).S("\" fill=\"").V(GetC(L_867, "deck", ref _ic896[67])).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic896[68])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_897 = 0;
s_897 = (a_870 + 22D);
while (true) {
if (!((s_897 < (z_871 - 5D)))) break;
b_868.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_897)), ((V)(lN_872)), ((V)(SH_48))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_897)), ((V)(lF_873)), ((V)(SH_48))))).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic896[69])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_897 = (s_897 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc907[41], Fn((V _arrowThis906, int _argc899, V h_905, V _a902, V _a903, V _a904, V[] _rest900) => {
b_868.V(Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lN_872)), Add(((V)(SH_48)), h_905)), Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lF_873)), Add(((V)(SH_48)), h_905)), Call(Wp_29, V.Undef, ((V)(z_871)), ((V)(lF_873)), Add(((V)(SH_48)), h_905))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_908 = 0;
l_908 = (lN_872 + 0.38);
while (true) {
if (!((l_908 < (lF_873 - 0.1)))) break;
b_868.V(Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(l_908)), ((V)(SH_48))), Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(l_908)), ((V)((SH_48 + 54D))))), ((V)(2.8))));
l_908 = (l_908 + 0.38);
}
}
{
double s_910 = 0;
s_910 = (a_870 + 30D);
while (true) {
if (!((s_910 < (z_871 - 8D)))) break;
b_868.V(Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_910)), ((V)(lF_873)), ((V)(SH_48))), Call(Wp_29, V.Undef, ((V)(s_910)), ((V)(lF_873)), ((V)((SH_48 + 54D))))), ((V)(2.8))));
s_910 = (s_910 + 30D);
}
}
b_868.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_871)), ((V)(lF_873)), ((V)((RT_874 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_871)), ((V)(lF_873)), ((V)((RT_874 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_867, "bands", ref _ic896[71])) ? GetI(GetC(L_867, "bands", ref _ic896[70]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic896[72])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_870)), ((V)(lF_873)), ((V)((RT_874 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_870)), ((V)(lF_873)), ((V)((RT_874 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_867, "bands", ref _ic896[74])) ? GetI(GetC(L_867, "bands", ref _ic896[73]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic896[75])).S("\" stroke-width=\"1.5\"/>");
fp_876 = Call(Wp_29, V.Undef, ((V)(a_870)), ((V)(lN_872)), ((V)(RT_874)));
b_868.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_876)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_876, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_867, "postD", ref _ic896[76])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_876, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_876, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_877 = 12D;
sAt_878 = Fn((V _arrowThis919, int _argc912, V j_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return ((V)((RS_46 + (((LEN_45 - RS_46) * ToNum(j_918)) / N_877))));
}, 1, "", true);
lip_879 = new JsStrBuf("");
{
double j_920 = 0;
j_920 = 0D;
while (true) {
if (!((j_920 < N_877))) break;
V s0_922 = default;
V s1_923 = default;
V h0_924 = default;
V h1_925 = default;
s0_922 = Call(sAt_878, V.Undef, ((V)(j_920)));
s1_923 = Call(sAt_878, V.Undef, ((V)((j_920 + 1D))));
h0_924 = Call(HS_58, V.Undef, s0_922);
h1_925 = Call(HS_58, V.Undef, s1_923);
if (Truthy(GetC(L_867, "bands", ref _ic896[77]))) {
InvokeC(GetC(L_867, "bands", ref _ic896[79]), "forEach", ref _mc907[42], Fn((V _arrowThis934, int _argc926, V c_932, V i_933, V _a930, V _a931, V[] _rest927) => {
IC[] _ic936 = _ic;
V n_935 = default;
n_935 = GetLen(GetC(L_867, "bands", ref _ic936[78]));
lip_879.S("<path d=\"").V(Call(quad_33, V.Undef, s0_922, s1_923, ((V)(((-1D) + ((2D * ToNum(i_933)) / ToNum(n_935))))), ((V)(((-1D) + ((2D * ToNum(Add(i_933, ((V)(1D))))) / ToNum(n_935))))), h0_924, h1_925)).S("\" fill=\"").V(c_932).S("\" stroke=\"").V(c_932).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_879.S("<path d=\"").V(Call(quad_33, V.Undef, s0_922, s1_923, ((V)((-1D))), ((V)(1D)), h0_924, h1_925)).S("\" fill=\"").V(GetIdx(GetC(L_867, "planks", ref _ic896[80]), ((double)(ToInt32(j_920) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_867, "seam", ref _ic896[81])).S("\" stroke-width=\"1\"/>");
}
lip_879.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_922, ((V)((-1D))), h0_924))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_922, ((V)(1D)), h0_924))).S("\" stroke=\"").V(GetC(L_867, "seam", ref _ic896[82])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_920++;
}
}
edge_880 = Fn((V _arrowThis945, int _argc937, V l_943, V dh_944, V _a941, V _a942, V[] _rest938) => {
MC[] _mc949 = _mc;
V o_946 = default;
o_946 = Arr();
{
double j_947 = 0;
j_947 = 0D;
while (true) {
if (!((j_947 <= N_877))) break;
PushC(o_946, ref _mc949[43], Call(Wp_29, V.Undef, Call(sAt_878, V.Undef, ((V)(j_947))), l_943, Add(Call(HS_58, V.Undef, Call(sAt_878, V.Undef, ((V)(j_947)))), dh_944)));
j_947++;
}
}
return o_946;
return default;
}, 2, "", true);
rev_881 = Fn((V _arrowThis957, int _argc950, V q_956, V _a953, V _a954, V _a955, V[] _rest951) => {
MC[] _mc958 = _mc;
return InvokeC(InvokeC(q_956, "slice", ref _mc958[44]), "reverse", ref _mc958[45]);
}, 1, "", true);
lipB_882 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(RS_46)), ((V)((LEN_45 + 10D))), ((V)((-1.1))), ((V)(1.1)), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.14\"/>").V(Call(post_608, V.Undef, L_867, ((V)((RS_46 + 90D))), ((V)(1.06)), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((RS_46 + 90D))))) - 6D))), ((V)(5D)))).V(Call(post_608, V.Undef, L_867, ((V)((LEN_45 - 8D))), ((V)(1.06)), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((LEN_45 - 8D))))) - 6D))), ((V)(6D)))).End());
lipB_882.S(lip_879.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_880, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc907[46], Call(rev_881, V.Undef, Call(edge_880, V.Undef, ((V)(1D)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_867, "face", ref _ic896[83])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_880, V.Undef, ((V)(1D)), ((V)(WH_49))), "concat", ref _mc907[47], Call(rev_881, V.Undef, Call(edge_880, V.Undef, ((V)(1.12)), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_867, "top", ref _ic896[84])).S("\" stroke=\"").V(GetC(L_867, "side", ref _ic896[85])).S("\" stroke-width=\"1\"/>");
lipF_883 = Add(Call(post_608, V.Undef, L_867, ((V)((RS_46 + 90D))), ((V)((-1.06))), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((RS_46 + 90D))))) - 6D))), ((V)(5D))), Call(post_608, V.Undef, L_867, ((V)((LEN_45 - 8D))), ((V)((-1.06))), ((V)(0D)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)((LEN_45 - 8D))))) - 6D))), ((V)(6D))));
lipF_883 = ((V)(JsStrBuf.Begin().V(lipF_883).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_880, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc907[48], Call(rev_881, V.Undef, Call(edge_880, V.Undef, ((V)((-1.12))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_867, "side", ref _ic896[86])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_880, V.Undef, ((V)((-1.12))), ((V)(WH_49))), "concat", ref _mc907[49], Call(rev_881, V.Undef, Call(edge_880, V.Undef, ((V)((-1D))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_867, "top", ref _ic896[87])).S("\" stroke=\"").V(GetC(L_867, "side", ref _ic896[88])).S("\" stroke-width=\"1\"/>").End()));
lipF_883 = ((V)(JsStrBuf.Begin().V(lipF_883).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1.12))), ((V)((ToNum(Call(HS_58, V.Undef, ((V)(LEN_45)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1.12)), ((V)((ToNum(Call(HS_58, V.Undef, ((V)(LEN_45)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1.12)), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(WH_49)))), Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1.12))), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(WH_49))))))).S("\" fill=\"").V(GetC(L_867, "side", ref _ic896[89])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)((-1D))), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_45)), ((V)(1D)), Add(Call(HS_58, V.Undef, ((V)(LEN_45))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>").End()));
SetC(gStart_585, "innerHTML", ((V)(b_868.Str)), ref _ic896[90]);
SetC(gEnd_587, "innerHTML", ((V)(lipB_882.Str)), ref _ic896[91]);
SetC(gEndF_595, "innerHTML", lipF_883, ref _ic896[92]);
f_869.V(Add(Call(post_608, V.Undef, L_867, ((V)(a_870)), ((V)(lN_872)), ((V)(0D)), ((V)(RT_874)), ((V)(7D))), Call(post_608, V.Undef, L_867, ((V)(z_871)), ((V)(lN_872)), ((V)(0D)), ((V)(RT_874)), ((V)(7D)))));
lad_884 = FnTup((V _arrowThis966, int _argc959, V s_965, V _a962, V _a963, V _a964, V[] _rest960) => {
return new Tup(Call(Wp_29, V.Undef, s_965, ((V)((lN_872 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_965, ((V)(lN_872)), ((V)((SH_48 + 18D)))));
}, 1, "", true);
f_869.V(Add(Call(bar_875, V.Undef, Call(lad_884, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_875, V.Undef, Call(lad_884, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double k_967 = 0;
k_967 = 1D;
while (true) {
if (!((k_967 <= 4D))) break;
double h_969 = 0;
double l_970 = 0;
h_969 = ((k_967 * SH_48) / 5D);
l_970 = ((lN_872 - 1D) + ((1D * h_969) / (SH_48 + 18D)));
f_869.V(Call(bar_875, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_970)), ((V)(h_969))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_970)), ((V)(h_969)))), ((V)(3D))));
k_967++;
}
}
SetC(gStartF_593, "innerHTML", ((V)(f_869.Str)), ref _ic896[93]);
return default;
}, 0, "buildStatic", false);
gen_620 = Fn((V _self971, int _argc972, V seed_978, V _a975, V _a976, V _a977, V[] _rest973) => {
MC[] _mc1017 = _mc;
V R_979 = default;
V @out_980 = default;
V add_981 = default;
V LN_982 = default;
double s_983 = 0;
if (_self971.IsNullish) _self971 = GlobalV;
R_979 = Call(rnd_37, V.Undef, seed_978);
@out_980 = Arr();
add_981 = Fn((V _arrowThis993, int _argc984, V t_990, V s_991, V l_992, V _a989, V[] _rest985) => {
MC[] _mc994 = _mc;
return PushC(@out_980, ref _mc994[50], Object_assign(Lit(ref _sh[24], _ln[24], t_990, s_991, l_992, ((V)(0D))), GetK(DEF_61, t_990)));
}, 3, "", true);
LN_982 = Arr(((V)((-0.5))), ((V)(0.5)));
s_983 = 520D;
while ((s_983 < (RS_46 - 600D))) {
V sec_995 = default;
V r_996 = default;
V A_997 = default;
double B_998 = 0;
V soft_999 = default;
sec_995 = Call(secAt_57, V.Undef, ((V)(s_983)));
r_996 = Call(R_979, V.Undef);
A_997 = GetIdx(LN_982, (LtN(Call(R_979, V.Undef), 0.5) ? 0D : 1D));
B_998 = (-ToNum(A_997));
soft_999 = Fn((V _arrowThis1006, int _argc1000, V _a1002, V _a1003, V _a1004, V _a1005, V[] _rest1001) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_979, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_995, "meadow")) {
if (LtN(r_996, 0.34)) {
Call(add_981, V.Undef, Call(soft_999, V.Undef), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.6)) {
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.85)) {
Call(add_981, V.Undef, Call(soft_999, V.Undef), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("slick")), ((V)((s_983 + 20D))), ((V)(B_998)));
} else {
Call(add_981, V.Undef, ((V)("ramp")), ((V)(s_983)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_995, "garden")) {
if (LtN(r_996, 0.25)) {
Call(add_981, V.Undef, ((V)("gnome")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.45)) {
Call(add_981, V.Undef, ((V)("gnome")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("bucket")), ((V)((s_983 + 200D))), ((V)(B_998)));
} else {
if (LtN(r_996, 0.6)) {
Call(add_981, V.Undef, ((V)("mud")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.82)) {
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("gnome")), ((V)((s_983 + 190D))), A_997);
} else {
Call(add_981, V.Undef, ((V)("gold")), ((V)(s_983)), A_997);
}
}
}
}
} else {
if (SEqS(sec_995, "farm")) {
if (LtN(r_996, 0.25)) {
Call(add_981, V.Undef, ((V)("hay")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.45)) {
Call(add_981, V.Undef, ((V)("hay")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("hay")), ((V)((s_983 + 210D))), ((V)(B_998)));
} else {
if (LtN(r_996, 0.62)) {
Call(add_981, V.Undef, ((V)("ramp")), ((V)(s_983)), ((V)(0D)));
Call(add_981, V.Undef, ((V)("log")), ((V)((s_983 + 100D))), ((V)(0D)));
} else {
if (LtN(r_996, 0.78)) {
Call(add_981, V.Undef, ((V)("mud")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.92)) {
Call(add_981, V.Undef, ((V)("hay")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), ((V)(B_998)));
} else {
Call(add_981, V.Undef, ((V)("hay")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("gold")), ((V)((s_983 + 160D))), ((V)(B_998)));
}
}
}
}
}
} else {
if (SEqS(sec_995, "sprinkle")) {
if (LtN(r_996, 0.28)) {
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("slick")), ((V)((s_983 + 200D))), ((V)(B_998)));
} else {
if (LtN(r_996, 0.45)) {
Call(add_981, V.Undef, ((V)("rock")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), ((V)(B_998)));
} else {
if (LtN(r_996, 0.62)) {
Call(add_981, V.Undef, ((V)("rock")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("rock")), ((V)((s_983 + 210D))), ((V)(B_998)));
} else {
if (LtN(r_996, 0.74)) {
Call(add_981, V.Undef, ((V)("mud")), ((V)(s_983)), A_997);
} else {
if (LtN(r_996, 0.86)) {
Call(add_981, V.Undef, ((V)("gold")), ((V)(s_983)), A_997);
} else {
Call(add_981, V.Undef, ((V)("ramp")), ((V)(s_983)), ((V)(0D)));
Call(add_981, V.Undef, ((V)("log")), ((V)((s_983 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_996, 0.3)) {
Call(add_981, V.Undef, ((V)("rock")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("gnome")), ((V)((s_983 + 210D))), ((V)(B_998)));
} else {
if (LtN(r_996, 0.55)) {
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("rock")), ((V)((s_983 + 200D))), A_997);
} else {
if (LtN(r_996, 0.75)) {
Call(add_981, V.Undef, ((V)("hay")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("slick")), ((V)(s_983)), ((V)(B_998)));
} else {
if (LtN(r_996, 0.88)) {
Call(add_981, V.Undef, ((V)("mud")), ((V)(s_983)), A_997);
} else {
Call(add_981, V.Undef, ((V)("rock")), ((V)(s_983)), A_997);
Call(add_981, V.Undef, ((V)("gold")), ((V)((s_983 + 170D))), ((V)(B_998)));
}
}
}
}
}
}
}
}
s_983 = (s_983 + (ToNum(Call(lerp_19, V.Undef, ((V)(420D)), ((V)(330D)), ((V)((s_983 / LEN_45))))) * (0.88 + (ToNum(Call(R_979, V.Undef)) * 0.3))));
}
return InvokeC(@out_980, "sort", ref _mc1017[51], Fn((V _arrowThis1015, int _argc1007, V a_1013, V b_1014, V _a1011, V _a1012, V[] _rest1008) => {
IC[] _ic1016 = _ic;
return ((V)((ToNum(GetC(a_1013, "s", ref _ic1016[94])) - ToNum(GetC(b_1014, "s", ref _ic1016[95])))));
}, 2, "", true));
return default;
}, 1, "gen", false);
spawn_621 = Fn((V _self1018, int _argc1019, V it_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
MC[] _mc1028 = _mc;
IC[] _ic1027 = _ic;
V html_1026 = default;
if (_self1018.IsNullish) _self1018 = GlobalV;
html_1026 = InvokeK(ART_64, GetC(it_1025, "t", ref _ic1027[96]), it_1025);
if (Truthy(GetC(it_1025, "flat", ref _ic1027[97]))) {
SetC(it_1025, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1025, "s", ref _ic1027[98]), GetC(it_1025, "l", ref _ic1027[99]), ((V)(SH_48))))).S(")").End()))), gDecal_588), ref _ic1027[100]);
SetC(GetC(it_1025, "el", ref _ic1027[101]), "innerHTML", html_1026, ref _ic1027[102]);
} else {
SetC(it_1025, "o", Call(addStand_604, V.Undef, html_1026, GetC(it_1025, "s", ref _ic1027[103]), GetC(it_1025, "l", ref _ic1027[104]), ((V)(SH_48))), ref _ic1027[105]);
SetC(it_1025, "el", GetC(GetC(it_1025, "o", ref _ic1027[106]), "el", ref _ic1027[107]), ref _ic1027[108]);
}
PushC(alive_619, ref _mc1028[52], it_1025);
return default;
}, 1, "spawn", false);
despawn_622 = Fn((V _self1029, int _argc1030, V it_1036, V _a1033, V _a1034, V _a1035, V[] _rest1031) => {
MC[] _mc1038 = _mc;
IC[] _ic1037 = _ic;
if (_self1029.IsNullish) _self1029 = GlobalV;
if (Truthy(GetC(it_1036, "o", ref _ic1037[109]))) {
Call(dropStand_605, V.Undef, GetC(it_1036, "o", ref _ic1037[110]));
} else {
if (Truthy(GetC(it_1036, "el", ref _ic1037[111]))) {
InvokeC(GetC(it_1036, "el", ref _ic1037[112]), "remove", ref _mc1038[53]);
}
}
SetC(it_1036, "el", SetC(it_1036, "o", V.Null, ref _ic1037[113]), ref _ic1037[114]);
return default;
}, 1, "despawn", false);
feed_623 = Fn((V _self1039, int _argc1040, V sc_1046, V z_1047, V _a1044, V _a1045, V[] _rest1041) => {
MC[] _mc1053 = _mc;
IC[] _ic1050 = _ic;
double lo_1048 = 0;
V hi_1049 = default;
if (_self1039.IsNullish) _self1039 = GlobalV;
lo_1048 = (ToNum(sc_1046) - (700D / ToNum(z_1047)));
hi_1049 = Add(sc_1046, ((V)((1300D / ToNum(z_1047)))));
while ((Lt(((V)(nextI_618)), GetLen(items_617)) && Lt(GetC(GetIdx(items_617, nextI_618), "s", ref _ic1050[115]), hi_1049))) {
if (GtN(GetC(GetIdx(items_617, nextI_618), "s", ref _ic1050[116]), lo_1048)) {
Call(spawn_621, V.Undef, GetIdx(items_617, nextI_618));
}
nextI_618++;
}
{
double i_1051 = 0;
i_1051 = (ToNum(GetLen(alive_619)) - 1D);
while (true) {
if (!((i_1051 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_619, i_1051), "s", ref _ic1050[117]), lo_1048)) {
Call(despawn_622, V.Undef, GetIdx(alive_619, i_1051));
InvokeC(alive_619, "splice", ref _mc1053[54], ((V)(i_1051)), ((V)(1D)));
}
i_1051--;
}
}
return default;
}, 2, "feed", false);
windOn_638 = Fn((V _self1054, int _argc1055, V _a1057, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
MC[] _mc1062 = _mc;
IC[] _ic1061 = _ic;
if (_self1054.IsNullish) _self1054 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1061[118]), "getItem", ref _mc1062[55], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1063) {
V e_1064 = default;
e_1064 = Caught(_ex1063);

}
if (Truthy(AU_637)) {
return default;
}
try {
V AC_1065 = default;
V c_1066 = default;
double n_1067 = 0;
V b_1068 = default;
V d_1069 = default;
V src_1070 = default;
V f_1071 = default;
V g_1072 = default;
AC_1065 = (GetC(GV("window", ref _ic1061[119]), "AudioContext", ref _ic1061[120]) is var _t1073 && Truthy(_t1073) ? _t1073 : GetC(GV("window", ref _ic1061[121]), "webkitAudioContext", ref _ic1061[122]));
c_1066 = New(AC_1065);
n_1067 = (ToNum(GetC(c_1066, "sampleRate", ref _ic1061[123])) * 2D);
b_1068 = InvokeC(c_1066, "createBuffer", ref _mc1062[56], ((V)(1D)), ((V)(n_1067)), GetC(c_1066, "sampleRate", ref _ic1061[124]));
d_1069 = InvokeC(b_1068, "getChannelData", ref _mc1062[57], ((V)(0D)));
{
double i_1074 = 0;
i_1074 = 0D;
while (true) {
if (!((i_1074 < n_1067))) break;
SetIdx(d_1069, i_1074, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1061[125]), "random", ref _mc1062[58])) * 2D) - 1D))));
i_1074++;
}
}
src_1070 = InvokeC(c_1066, "createBufferSource", ref _mc1062[59]);
SetC(src_1070, "buffer", b_1068, ref _ic1061[126]);
SetC(src_1070, "loop", (true ? V.True : V.False), ref _ic1061[127]);
f_1071 = InvokeC(c_1066, "createBiquadFilter", ref _mc1062[60]);
SetC(f_1071, "type", ((V)("bandpass")), ref _ic1061[128]);
SetC(GetC(f_1071, "Q", ref _ic1061[129]), "value", ((V)(0.9)), ref _ic1061[130]);
g_1072 = InvokeC(c_1066, "createGain", ref _mc1062[61]);
SetC(GetC(g_1072, "gain", ref _ic1061[131]), "value", ((V)(0D)), ref _ic1061[132]);
InvokeC(src_1070, "connect", ref _mc1062[62], f_1071);
InvokeC(f_1071, "connect", ref _mc1062[63], g_1072);
InvokeC(g_1072, "connect", ref _mc1062[64], GetC(c_1066, "destination", ref _ic1061[133]));
InvokeC(src_1070, "start", ref _mc1062[65]);
AU_637 = Lit(ref _sh[26], _ln[26], c_1066, f_1071, g_1072, src_1070);
} catch (System.Exception _ex1076) {
V e_1077 = default;
e_1077 = Caught(_ex1076);
AU_637 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_639 = Fn((V _self1078, int _argc1079, V v_1085, V on_1086, V _a1083, V _a1084, V[] _rest1080) => {
MC[] _mc1089 = _mc;
IC[] _ic1088 = _ic;
V t_1087 = default;
if (_self1078.IsNullish) _self1078 = GlobalV;
if (!(Truthy(AU_637))) {
return default;
}
t_1087 = GetC(GetC(AU_637, "c", ref _ic1088[134]), "currentTime", ref _ic1088[135]);
InvokeC(GetC(GetC(AU_637, "f", ref _ic1088[136]), "frequency", ref _ic1088[137]), "setTargetAtTime", ref _mc1089[66], ((V)((260D + (ToNum(v_1085) * 13D)))), t_1087, ((V)(0.12)));
InvokeC(GetC(GetC(AU_637, "g", ref _ic1088[138]), "gain", ref _ic1088[139]), "setTargetAtTime", ref _mc1089[67], (Truthy(on_1086) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1085) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1087, ((V)((Truthy(on_1086) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_640 = Fn((V _self1090, int _argc1091, V _a1093, V _a1094, V _a1095, V _a1096, V[] _rest1092) => {
MC[] _mc1099 = _mc;
IC[] _ic1098 = _ic;
V a_1097 = default;
if (_self1090.IsNullish) _self1090 = GlobalV;
if (!(Truthy(AU_637))) {
return default;
}
a_1097 = AU_637;
AU_637 = V.Null;
try {
InvokeC(GetC(GetC(a_1097, "g", ref _ic1098[142]), "gain", ref _ic1098[143]), "setTargetAtTime", ref _mc1099[68], ((V)(0D)), GetC(GetC(a_1097, "c", ref _ic1098[140]), "currentTime", ref _ic1098[141]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1098[148]), V.Undef, Fn((V _arrowThis1117, int _argc1111, V _a1113, V _a1114, V _a1115, V _a1116, V[] _rest1112) => {
MC[] _mc1119 = _mc;
IC[] _ic1118 = _ic;
try {
InvokeC(GetC(a_1097, "src", ref _ic1118[146]), "stop", ref _mc1119[71]);
InvokeC(GetC(a_1097, "c", ref _ic1118[147]), "close", ref _mc1119[72]);
} catch (System.Exception _ex1120) {
V e_1110 = default;
e_1110 = Caught(_ex1120);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1121) {
V e_1122 = default;
e_1122 = Caught(_ex1121);

}
return default;
}, 0, "windOff", false);
reset_650 = Fn((V _self1123, int _argc1124, V _a1126, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
MC[] _mc1130 = _mc;
IC[] _ic1131 = _ic;
if (_self1123.IsNullish) _self1123 = GlobalV;
Object_assign(st_648, Lit(ref _sh[27], _ln[27], ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(SH_48)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_619, "forEach", ref _mc1130[73], despawn_622);
alive_619 = Arr();
items_617 = Call(gen_620, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1131[149]), "random", ref _mc1130[74])) * 9000D))))));
nextI_618 = 0D;
{
foreach (V _k1132 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_606, "keys", ref _mc1130[75])).V)) {
V i_1133 = default;
i_1133 = _k1132;
Call(dropChunk_614, V.Undef, i_1133);
}
}
Call(buildStatic_616, V.Undef);
InvokeC(me_641, "hide", ref _mc1130[76], (false ? V.True : V.False));
InvokeC(me_641, "play", ref _mc1130[77], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_653 = Fn((V _self1134, int _argc1135, V t_1141, V _a1138, V _a1139, V _a1140, V[] _rest1136) => {
MC[] _mc1156 = _mc;
IC[] _ic1146 = _ic;
V sk_1142 = default;
double ahead_1143 = 0;
V best_1144 = default;
double bs_1145 = 0;
if (_self1134.IsNullish) _self1134 = GlobalV;
if (((ToNum(t_1141) - ToNum(GetC(st_648, "botT", ref _ic1146[150]))) < (120D - (ToNum(GetC(st_648, "bot", ref _ic1146[151])) * 60D)))) {
return default;
}
SetC(st_648, "botT", t_1141, ref _ic1146[152]);
sk_1142 = GetC(st_648, "bot", ref _ic1146[153]);
ahead_1143 = (200D + (ToNum(sk_1142) * 260D));
best_1144 = GetC(st_648, "tgt", ref _ic1146[154]);
bs_1145 = (-1000000000D);
{
double c_1147 = 0;
c_1147 = (-LMAX_42);
while (true) {
if (!((c_1147 <= (LMAX_42 + 0.000001)))) break;
double sc_1149 = 0;
sc_1149 = ((-System.Math.Abs((c_1147 - ToNum(GetC(st_648, "l", ref _ic1146[155]))))) * 0.6);
{
foreach (V _k1150 in new JsIter(alive_619)) {
V q_1151 = default;
q_1151 = _k1150;
double ds_1152 = 0;
V near_1153 = default;
double w_1154 = 0;
ds_1152 = (ToNum(GetC(q_1151, "s", ref _ic1146[156])) - ToNum(GetC(st_648, "s", ref _ic1146[157])));
if (Truthy(((((ds_1152 < (-10D)) || (ds_1152 > ahead_1143)) ? V.True : V.False) is var _t1155 && Truthy(_t1155) ? _t1155 : GetC(q_1151, "hit", ref _ic1146[158])))) {
continue;
}
near_1153 = (Lt(((V)(System.Math.Abs((c_1147 - ToNum(GetC(q_1151, "l", ref _ic1146[159])))))), Add(Add(GetC(q_1151, "hw", ref _ic1146[160]), ((V)(RW_43))), ((V)(0.03)))) ? V.True : V.False);
w_1154 = (1D - ((ds_1152 / ahead_1143) * 0.5));
if (Truthy(near_1153)) {
sc_1149 = (sc_1149 + ((SEqS(GetC(q_1151, "k", ref _ic1146[165]), "hard") ? (-10D) : (SEqS(GetC(q_1151, "k", ref _ic1146[164]), "soft") ? (-6D) : (SEqS(GetC(q_1151, "k", ref _ic1146[163]), "mud") ? (-7D) : (SEqS(GetC(q_1151, "k", ref _ic1146[162]), "gold") ? 9D : (SEqS(GetC(q_1151, "k", ref _ic1146[161]), "boost") ? 7D : 0D))))) * w_1154));
}
}
}
if ((sc_1149 > bs_1145)) {
bs_1145 = sc_1149;
best_1144 = ((V)(c_1147));
}
c_1147 = (c_1147 + 0.11);
}
}
SetC(st_648, "tgt", (Lt(InvokeC(GV("Math", ref _ic1146[168]), "random", ref _mc1156[79]), sk_1142) ? best_1144 : Call(cl_18, V.Undef, Add(GetC(st_648, "tgt", ref _ic1146[166]), ((V)(((ToNum(InvokeC(GV("Math", ref _ic1146[167]), "random", ref _mc1156[78])) - 0.5) * 0.5)))), ((V)((-LMAX_42))), ((V)(LMAX_42)))), ref _ic1146[169]);
return default;
}, 1, "botSteer", false);
hits_654 = Fn((V _self1157, int _argc1158, V _a1160, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
MC[] _mc1173 = _mc;
IC[] _ic1170 = _ic;
V L_1164 = default;
if (_self1157.IsNullish) _self1157 = GlobalV;
L_1164 = GetK(LOOK_62, look_582);
{
foreach (V _k1165 in new JsIter(alive_619)) {
V q_1166 = default;
q_1166 = _k1165;
Tup p_1167 = default;
V hard_1168 = default;
double dv_1169 = 0;
if (Truthy(((GetC(q_1166, "hit", ref _ic1170[170]) is var _t1171 && Truthy(_t1171) ? _t1171 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1166, "s", ref _ic1170[171])) - ToNum(GetC(st_648, "s", ref _ic1170[172])))))), Add(GetC(q_1166, "hs", ref _ic1170[173]), ((V)(10D)))) ? V.True : V.False)) is var _t1172 && Truthy(_t1172) ? _t1172 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1166, "l", ref _ic1170[174])) - ToNum(GetC(st_648, "l", ref _ic1170[175])))))), Add(GetC(q_1166, "hw", ref _ic1170[176]), ((V)(RW_43)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_648, "ha", ref _ic1170[177]), (ToNum(GetC(q_1166, "hh", ref _ic1170[178])) - 2D)) && !SEqS(GetC(q_1166, "k", ref _ic1170[179]), "ramp"))) {
continue;
}
p_1167 = CallT(scr_649, V.Undef, GetC(st_648, "s", ref _ic1170[180]), GetC(st_648, "l", ref _ic1170[181]), GetC(st_648, "h", ref _ic1170[182]));
if (SEqS(GetC(q_1166, "k", ref _ic1170[183]), "ramp")) {
if (LtN(GetC(st_648, "ha", ref _ic1170[184]), 8D)) {
SetC(q_1166, "hit", ((V)(1D)), ref _ic1170[185]);
SetC(st_648, "vh", ((V)(370D)), ref _ic1170[186]);
SetC(st_648, "ha", ((V)(Max(ToNum(GetC(st_648, "ha", ref _ic1170[187])), 1D))), ref _ic1170[188]);
InvokeC(SFX_21, "boing", ref _mc1173[80]);
InvokeC(ctx_577, "toast", ref _mc1173[81], ((V)("Hop!")), p_1167.Get(0), ((V)((ToNum(p_1167.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1166, "hit", ((V)(1D)), ref _ic1170[189]);
if ((SEqS(GetC(q_1166, "k", ref _ic1170[190]), "boost") || SEqS(GetC(q_1166, "k", ref _ic1170[191]), "gold"))) {
double dv_1174 = 0;
dv_1174 = (((SEqS(GetC(q_1166, "k", ref _ic1170[192]), "gold") ? 13D : 8D) * ToNum(GetC(L_1164, "boost", ref _ic1170[193]))) * (1D - (ToNum(GetC(st_648, "v", ref _ic1170[194])) / 160D)));
OpSetC(st_648, "v", 0, ((V)(dv_1174)), ref _ic1170[195]);
SetC(st_648, "boostT", ((V)(0.7)), ref _ic1170[196]);
SetC(st_648, "punch", ((V)(1D)), ref _ic1170[197]);
IncM(st_648, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1173[82]);
if (SEqS(GetC(q_1166, "k", ref _ic1170[198]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1173[83]);
}
InvokeC(ctx_577, "toast", ref _mc1173[84], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1166, "k", ref _ic1170[199]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1174)).End())), Add(p_1167.Get(0), ((V)(20D))), ((V)((ToNum(p_1167.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1166, "k", ref _ic1170[200]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_577, "burst", p_1167.Get(0), ((V)((ToNum(p_1167.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1166, "k", ref _ic1170[201]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[28], _ln[28], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1166, "el", ref _ic1170[202]))) {
SetC(GetC(GetC(q_1166, "el", ref _ic1170[203]), "style", ref _ic1170[204]), "opacity", ((V)(0.45)), ref _ic1170[205]);
}
continue;
}
if (SEqS(GetC(q_1166, "k", ref _ic1170[206]), "mud")) {
SetC(st_648, "mud", ((V)(0.55)), ref _ic1170[207]);
IncM(st_648, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1173[85]);
InvokeC(ctx_577, "toast", ref _mc1173[86], ((V)("Mud!")), Add(p_1167.Get(0), ((V)(20D))), ((V)((ToNum(p_1167.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_577, "burst", p_1167.Get(0), ((V)((ToNum(p_1167.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[29], _ln[29], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1168 = (SEqS(GetC(q_1166, "k", ref _ic1170[208]), "hard") ? V.True : V.False);
dv_1169 = ((Truthy(hard_1168) ? (9D + (0.25 * (ToNum(GetC(st_648, "v", ref _ic1170[209])) - VB_39))) : (5D + (0.12 * (ToNum(GetC(st_648, "v", ref _ic1170[210])) - VB_39)))) * ToNum(GetC(L_1164, "hit", ref _ic1170[211])));
SetC(st_648, "v", ((V)(Max((VB_39 * (Truthy(hard_1168) ? 0.7 : 0.85)), (ToNum(GetC(st_648, "v", ref _ic1170[212])) - dv_1169)))), ref _ic1170[213]);
SetC(st_648, "stun", ((V)((Truthy(hard_1168) ? 0.6 : 0.35))), ref _ic1170[214]);
IncM(st_648, "bonks", 1D, false);
SetC(st_648, "shake", ((V)((Truthy(hard_1168) ? 7D : 3.5))), ref _ic1170[215]);
SetC(st_648, "l", Call(cl_18, V.Undef, Add(GetC(st_648, "l", ref _ic1170[216]), ((V)((Gt(GetC(st_648, "l", ref _ic1170[217]), GetC(q_1166, "l", ref _ic1170[218])) ? 0.12 : (-0.12))))), ((V)((-LMAX_42))), ((V)(LMAX_42))), ref _ic1170[219]);
if (Truthy(hard_1168)) {
InvokeC(SFX_21, "thud", ref _mc1173[87]);
InvokeC(me_641, "play", ref _mc1173[88], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1170[222]), V.Undef, Fn((V _arrowThis1191, int _argc1185, V _a1187, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
MC[] _mc1193 = _mc;
IC[] _ic1192 = _ic;
return ((SEqS(GetC(st_648, "phase", ref _ic1192[221]), "ride") ? V.True : V.False) is var _t1194 && !Truthy(_t1194) ? _t1194 : InvokeC(me_641, "play", ref _mc1193[90], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1173[91]);
}
InvokeC(ctx_577, "toast", ref _mc1173[92], ((V)(JsStrBuf.Begin().S((Truthy(hard_1168) ? "Bonk! -" : "Oof! -")).N(Round(dv_1169)).End())), Add(p_1167.Get(0), ((V)(20D))), ((V)((ToNum(p_1167.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_577, "burst", p_1167.Get(0), ((V)((ToNum(p_1167.Get(1)) - 30D))), ((V)((Truthy(hard_1168) ? "star" : "dust"))), ((V)((Truthy(hard_1168) ? 8D : 9D))), Lit(ref _sh[30], _ln[30], ((V)(110D)), (SEqS(GetC(q_1166, "t", ref _ic1170[225]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1166, "t", ref _ic1170[224]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1166, "t", ref _ic1170[223]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1166, "el", ref _ic1170[226]) is var _t1195 && !Truthy(_t1195) ? _t1195 : (!SEqS(GetC(q_1166, "t", ref _ic1170[227]), "rock") ? V.True : V.False)) is var _t1196 && !Truthy(_t1196) ? _t1196 : (!SEqS(GetC(q_1166, "t", ref _ic1170[228]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1166, "el", ref _ic1170[229]), "classList", ref _ic1170[230]), "add", ref _mc1173[93], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_655 = Fn((V _self1197, int _argc1198, V _a1200, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
MC[] _mc1208 = _mc;
IC[] _ic1207 = _ic;
double vs_1204 = 0;
Tup p_1205 = default;
Tup tr_1206 = default;
if (_self1197.IsNullish) _self1197 = GlobalV;
SetC(st_648, "phase", ((V)("fly")), ref _ic1207[231]);
SetC(st_648, "lipV", GetC(st_648, "v", ref _ic1207[232]), ref _ic1207[233]);
SetC(st_648, "tf", tNow_645, ref _ic1207[234]);
vs_1204 = (ToNum(GetC(st_648, "v", ref _ic1207[235])) * KV_38);
SetC(st_648, "vs", ((V)((vs_1204 * 0.45))), ref _ic1207[236]);
SetC(st_648, "vh", ((V)((360D + (0.35 * vs_1204)))), ref _ic1207[237]);
SetC(st_648, "h", Call(HS_58, V.Undef, ((V)(LEN_45))), ref _ic1207[238]);
InvokeC(SFX_21, "boing", ref _mc1208[94]);
InvokeC(SFX_21, "whoosh", ref _mc1208[95]);
p_1205 = CallT(scr_649, V.Undef, GetC(st_648, "s", ref _ic1207[239]), GetC(st_648, "l", ref _ic1207[240]), GetC(st_648, "h", ref _ic1207[241]));
Invoke(ctx_577, "burst", p_1205.Get(0), p_1205.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[31], _ln[31], ((V)(170D))));
tr_1206 = CallT(tierOf_60, V.Undef, GetC(st_648, "v", ref _ic1207[242]));
Invoke(ctx_577, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_648, "v", ref _ic1207[243])))).S(" km/h!").End())), ((V)((ToNum(W_580) / 2D))), ((V)(96D)), tr_1206.Get(2), (true ? V.True : V.False));
if (GeN(GetC(st_648, "v", ref _ic1207[244]), 75D)) {
Call(GV("setTimeout", ref _ic1207[247]), V.Undef, Fn((V _arrowThis1225, int _argc1219, V _a1221, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
MC[] _mc1227 = _mc;
IC[] _ic1226 = _ic;
return ((SEqS(GetC(st_648, "phase", ref _ic1226[246]), "fly") ? V.True : V.False) is var _t1228 && !Truthy(_t1228) ? _t1228 : InvokeC(ctx_577, "toast", ref _mc1227[97], ((V)("Cannonball!")), ((V)((ToNum(W_580) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_646 = InvokeC(InvokeC(ctx_577, "opponent", ref _mc1208[100], ((V)(3D))), "map", ref _mc1208[101], Fn((V _arrowThis1237, int _argc1229, V key_1235, V i_1236, V _a1233, V _a1234, V[] _rest1230) => {
MC[] _mc1239 = _mc;
V c_1238 = default;
c_1238 = InvokeC(ctx_577, "creature", ref _mc1239[98], key_1235, Lit(ref _sh[32], _ln[32], ((V)((SEqN(i_1236, 1D) ? (-20D) : (SEqN(i_1236, 2D) ? 20D : 0D))))));
InvokeC(c_1238, "hide", ref _mc1239[99], (true ? V.True : V.False));
return Lit(ref _sh[33], _ln[33], c_1238, key_1235);
return default;
}, 2, "", true));
Call(windSet_639, V.Undef, GetC(st_648, "v", ref _ic1207[248]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_656 = Fn((V _self1240, int _argc1241, V _a1243, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
MC[] _mc1250 = _mc;
IC[] _ic1249 = _ic;
V t0_1247 = default;
V fade_1248 = default;
if (_self1240.IsNullish) _self1240 = GlobalV;
SetC(st_648, "tr", ((V)(1D)), ref _ic1249[249]);
t0_1247 = InvokeC(GV("performance", ref _ic1249[250]), "now", ref _mc1250[102]);
InvokeC(SFX_21, "whoosh", ref _mc1250[103]);
fade_1248 = Fn((V _arrowThis1257, int _argc1251, V _a1253, V _a1254, V _a1255, V _a1256, V[] _rest1252) => {
MC[] _mc1262 = _mc;
IC[] _ic1261 = _ic;
double u_1258 = 0;
V t1_1259 = default;
V @out_1260 = default;
u_1258 = ((ToNum(InvokeC(GV("performance", ref _ic1261[251]), "now", ref _mc1262[104])) - ToNum(t0_1247)) / 160D);
InvokeC(flash_636, "setAttribute", ref _mc1262[105], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1258)))));
if ((u_1258 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1261[252]), V.Undef, fade_1248);
}
InvokeC(Arr(slideBg_583, wB_584, wF_592, speedL_598), "forEach", ref _mc1262[106], Fn((V _arrowThis1270, int _argc1263, V e_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
IC[] _ic1271 = _ic;
return SetC(GetC(e_1269, "style", ref _ic1271[253]), "display", ((V)("none")), ref _ic1271[254]);
}, 1, "", true));
SetC(GetC(pg_632, "style", ref _ic1261[255]), "display", ((V)("none")), ref _ic1261[256]);
SetC(GetC(sp_624, "style", ref _ic1261[257]), "display", ((V)("none")), ref _ic1261[258]);
SetC(stands_601, "length", ((V)(0D)), ref _ic1261[259]);
SetC(GetC(scB_591, "style", ref _ic1261[260]), "display", ((V)("")), ref _ic1261[261]);
SetC(GetC(scF_597, "style", ref _ic1261[262]), "display", ((V)("")), ref _ic1261[263]);
pool_647 = Call(poolScene_657, V.Undef);
SetC(st_648, "phase", ((V)("pool")), ref _ic1261[264]);
Call(windOff_640, V.Undef);
t1_1259 = InvokeC(GV("performance", ref _ic1261[265]), "now", ref _mc1262[107]);
@out_1260 = Fn((V _arrowThis1278, int _argc1272, V _a1274, V _a1275, V _a1276, V _a1277, V[] _rest1273) => {
MC[] _mc1281 = _mc;
IC[] _ic1280 = _ic;
double v_1279 = 0;
v_1279 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1280[266]), "now", ref _mc1281[108])) - ToNum(t1_1259)) / 320D));
InvokeC(flash_636, "setAttribute", ref _mc1281[109], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1279)))));
if ((v_1279 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1280[267]), V.Undef, @out_1260);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1261[268]), V.Undef, @out_1260);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1249[269]), V.Undef, fade_1248);
return default;
}, 0, "transition", false);
poolScene_657 = Fn((V _self1282, int _argc1283, V _a1285, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
MC[] _mc1476 = _mc;
IC[] _ic1449 = _ic;
V k_1289 = default;
V v_1290 = default;
Tup tr_1291 = default;
double pts_1292 = 0;
double PX_1293 = 0;
double PY_1294 = 0;
double RX_1295 = 0;
double RY_1296 = 0;
double TB_1297 = 0;
double IR_1298 = 0;
double WY_1299 = 0;
double LX_1300 = 0;
V ell_1301 = default;
JsStrBuf b_1302 = null;
V R_1303 = default;
V water_1304 = default;
V duck_1305 = default;
V ballS_1306 = default;
V duckG_1307 = default;
V ballG_1308 = default;
double YW_1309 = 0;
V splG_1310 = default;
V wc_1311 = default;
V waterF_1312 = default;
V ringG_1313 = default;
V rings_1314 = default;
V front_1315 = default;
V spillG_1316 = default;
JsStrBuf f_1317 = null;
V spots_1318 = default;
V T0p_1319 = default;
V fallAt_1320 = default;
V hitAt_1321 = default;
V fx_1322 = default;
V hit_1323 = default;
V col_1324 = default;
V jets_1325 = default;
double nj_1326 = 0;
V crown_1327 = default;
V shakeG_1328 = default;
V boom_1329 = default;
if (_self1282.IsNullish) _self1282 = GlobalV;
boom_1329 = Fn((V _self1330, int _argc1331, V t_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
MC[] _mc1338 = _mc;
IC[] _ic1339 = _ic;
if (_self1330.IsNullish) _self1330 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc1338[110]);
if (GtN(k_1289, 0.5)) {
Call(GV("setTimeout", ref _ic1339[272]), V.Undef, GetC(SFX_21, "splash", ref _ic1339[271]), ((V)(120D)));
}
if (GtN(k_1289, 0.85)) {
Call(GV("setTimeout", ref _ic1339[275]), V.Undef, GetC(SFX_21, "splash", ref _ic1339[274]), ((V)(260D)));
}
SetC(st_648, "shake", ((V)((2D + (12D * ToNum(k_1289))))), ref _ic1339[276]);
Invoke(ctx_577, "burst", ((V)(LX_1300)), ((V)((WY_1299 - 6D))), ((V)("drop")), ((V)(Round((24D + (110D * ToNum(k_1289)))))), Lit(ref _sh[34], _ln[34], ((V)((170D + (340D * ToNum(k_1289))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1289))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1289)))))));
Invoke(ctx_577, "burst", ((V)(LX_1300)), ((V)(WY_1299)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1289)))))), Lit(ref _sh[35], _ln[35], ((V)((100D + (150D * ToNum(k_1289))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_646, "forEach", ref _mc1338[121], Fn((V _arrowThis1348, int _argc1340, V fr_1346, V i_1347, V _a1344, V _a1345, V[] _rest1341) => {
IC[] _ic1353 = _ic;
double tx_1349 = 0;
double ty_1350 = 0;
V reach_1351 = default;
double T_1352 = 0;
tx_1349 = (ToNum(GetC(fr_1346, "x", ref _ic1353[277])) - LX_1300);
ty_1350 = ((ToNum(GetC(fr_1346, "y", ref _ic1353[278])) - 60D) - WY_1299);
reach_1351 = (Truthy(GetC(fr_1346, "in", ref _ic1353[279])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1289) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_1352 = (0.42 + (System.Math.Abs(tx_1349) / 1400D));
if (GtN(reach_1351, 0D)) {
double vx_1354 = 0;
double vy_1355 = 0;
vx_1354 = (tx_1349 / T_1352);
vy_1355 = ((ty_1350 - (((0.5 * 520D) * T_1352) * T_1352)) / T_1352);
Invoke(ctx_577, "burst", ((V)((LX_1300 + (Sign(tx_1349) * 14D)))), ((V)((WY_1299 - 8D))), ((V)("drop")), ((V)(Round((6D + (26D * ToNum(reach_1351)))))), Lit(ref _sh[36], _ln[36], ((V)(Hypot(vx_1354, vy_1355))), ((V)(FdLibm.Atan2(vy_1355, vx_1354))), ((V)(0.22)), ((V)((T_1352 * 1.25))), ((V)(520D)), ((V)((1D + (0.5 * ToNum(k_1289)))))));
}
SetC(fr_1346, "hitAt", Add(t_1337, ((V)((Truthy(GetC(fr_1346, "in", ref _ic1353[280])) ? 120D : (T_1352 * 1000D))))), ref _ic1353[281]);
SetC(fr_1346, "knock", ((Truthy(GetC(fr_1346, "in", ref _ic1353[282])) ? GeN(k_1289, 0.6) : GeN(k_1289, 0.85)) ? V.True : V.False), ref _ic1353[283]);
Call(GV("setTimeout", ref _ic1353[322]), V.Undef, Fn((V _arrowThis1391, int _argc1385, V _a1387, V _a1388, V _a1389, V _a1390, V[] _rest1386) => {
MC[] _mc1394 = _mc;
IC[] _ic1392 = _ic;
if (Truthy(((GeN(k_1289, 0.3) ? V.True : V.False) is var _t1393 && Truthy(_t1393) ? _t1393 : GetC(fr_1346, "in", ref _ic1392[303])))) {
SetC(fr_1346, "wet", ((V)(1D)), ref _ic1392[304]);
SetC(GetC(GetC(GetC(fr_1346, "c", ref _ic1392[305]), "host", ref _ic1392[306]), "style", ref _ic1392[307]), "filter", ((V)("saturate(1.35) brightness(0.88) contrast(1.05)")), ref _ic1392[308]);
InvokeC(GetC(fr_1346, "c", ref _ic1392[310]), "play", ref _mc1394[116], ((V)((Truthy(GetC(fr_1346, "knock", ref _ic1392[309])) ? "surprised" : (GeN(k_1289, 0.3) ? "surprised" : "happy")))));
Call(GV("setTimeout", ref _ic1392[313]), V.Undef, Fn((V _arrowThis1410, int _argc1404, V _a1406, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
MC[] _mc1412 = _mc;
IC[] _ic1411 = _ic;
return InvokeC(GetC(fr_1346, "c", ref _ic1411[312]), "play", ref _mc1412[118], ((V)("happy")));
}, 0, "", true), ((V)(1500D)));
Invoke(ctx_577, "burst", GetC(fr_1346, "x", ref _ic1392[314]), ((V)((ToNum(GetC(fr_1346, "y", ref _ic1392[315])) - 50D))), ((V)("drop")), ((V)(Round((14D + (30D * ToNum(k_1289)))))), Lit(ref _sh[39], _ln[39], ((V)((160D + (80D * ToNum(k_1289))))), TAU_22, ((V)(0.7)), ((V)(400D)), ((V)(1.4))));
Invoke(ctx_577, "burst", GetC(fr_1346, "x", ref _ic1392[316]), ((V)((ToNum(GetC(fr_1346, "y", ref _ic1392[317])) - 50D))), ((V)("drop")), ((V)(8D)), Lit(ref _sh[40], _ln[40], ((V)(90D)), TAU_22, ((V)(0.6)), ((V)(300D)), ((V)("#ffffff")), ((V)(1.6))));
if (Truthy((GetC(fr_1346, "knock", ref _ic1392[318]) is var _t1413 && !Truthy(_t1413) ? _t1413 : (!(Truthy(GetC(fr_1346, "in", ref _ic1392[319]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc1394[119]);
}
} else {
InvokeC(GetC(fr_1346, "c", ref _ic1392[320]), "play", ref _mc1394[120], ((V)("happy")));
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_1346, "hitAt", ref _ic1353[321])) - ToNum(t_1337))))));
return default;
}, 2, "", true));
if (GtN(k_1289, 0.6)) {
{
double i_1414 = 0;
i_1414 = 0D;
while (true) {
if (!((i_1414 < Round((4D + ((8D * (ToNum(k_1289) - 0.6)) * 2D)))))) break;
V e_1416 = default;
e_1416 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[41], _ln[41], Call(r2_20, V.Undef, ((V)((40D + (ToNum(InvokeC(GV("Math", ref _ic1339[323]), "random", ref _mc1338[122])) * (ToNum(W_580) - 80D)))))), Call(r2_20, V.Undef, ((V)((40D + (ToNum(InvokeC(GV("Math", ref _ic1339[324]), "random", ref _mc1338[123])) * (ToNum(H_581) - 100D)))))), Call(r2_20, V.Undef, ((V)((8D + (ToNum(InvokeC(GV("Math", ref _ic1339[325]), "random", ref _mc1338[124])) * 18D))))), ((V)("#dff6ff")), ((V)(0.5)), ((V)("#ffffff")), ((V)(2D))), hud_599);
Call(GV("setTimeout", ref _ic1339[328]), V.Undef, Fn((V _arrowThis1431, int _argc1425, V _a1427, V _a1428, V _a1429, V _a1430, V[] _rest1426) => {
MC[] _mc1432 = _mc;
return InvokeC(e_1416, "remove", ref _mc1432[127]);
}, 0, "", true), ((V)((1600D + (ToNum(InvokeC(GV("Math", ref _ic1339[327]), "random", ref _mc1338[128])) * 800D)))));
i_1414++;
}
}
}
Call(GV("setTimeout", ref _ic1339[329]), V.Undef, Fn((V _arrowThis1447, int _argc1441, V _a1443, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1448 = _mc;
Invoke(ctx_577, "toast", tr_1291.Get(1), ((V)((ToNum(W_580) / 2D))), ((V)(70D)), tr_1291.Get(2), (true ? V.True : V.False));
Invoke(ctx_577, "add", ((V)(pts_1292)), ((V)((ToNum(W_580) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1292).End())), tr_1291.Get(2));
if (GtN(k_1289, 0.55)) {
InvokeC(SFX_21, "score", ref _mc1448[130]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1289 = SetC(st_648, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_648, "lipV", ref _ic1449[330])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic1449[331]);
v_1290 = GetC(st_648, "lipV", ref _ic1449[332]);
tr_1291 = CallT(tierOf_60, V.Undef, v_1290);
pts_1292 = (Round(ToNum(v_1290)) * 10D);
PX_1293 = 390D;
PY_1294 = 244D;
RX_1295 = 186D;
RY_1296 = 44D;
TB_1297 = 19D;
IR_1298 = 24D;
WY_1299 = (PY_1294 + 9D);
LX_1300 = 370D;
ell_1301 = Fn((V _arrowThis1461, int _argc1450, V cx_1456, V cy_1457, V rx_1458, V ry_1459, V[] _rest1451) => {
V a_1460 = default;
a_1460 = (_argc1450 > 4 ? _rest1451[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_1456)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_1457)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_1458)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_1459)).S("\" ").V(a_1460).S("/>").End()));
}, 5, "", true);
b_1302 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1302.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_580, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc1476[131], Fn((V _arrowThis1475, int _argc1462, V _a1464, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
V x_1470 = default;
V y_1472 = default;
V s_1474 = default;
{ V _t1468 = ListOf(_a1464);
{ V _t1469 = GetIdx(_t1468, 0D);
x_1470 = _t1469; }
{ V _t1471 = GetIdx(_t1468, 1D);
y_1472 = _t1471; }
{ V _t1473 = GetIdx(_t1468, 2D);
s_1474 = _t1473; }
}
b_1302.S("<g transform=\"translate(").V(x_1470).S(" ").V(y_1472).S(") scale(").V(s_1474).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc1476[132], Fn((V _arrowThis1488, int _argc1477, V _a1479, V _a1480, V _a1481, V _a1482, V[] _rest1478) => {
V x_1485 = default;
V s_1487 = default;
{ V _t1483 = ListOf(_a1479);
{ V _t1484 = GetIdx(_t1483, 0D);
x_1485 = _t1484; }
{ V _t1486 = GetIdx(_t1483, 1D);
s_1487 = _t1486; }
}
b_1302.S("<g transform=\"translate(").V(x_1485).S(" 196) scale(").V(s_1487).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1302.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_580, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_580, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_1489 = 0;
x_1489 = (-10D);
while (true) {
if (!(Lt(((V)(x_1489)), Add(W_580, ((V)(20D)))))) break;
b_1302.S("<path d=\"M").N(x_1489).S(" 210V164L").N((x_1489 + 7D)).S(" 156L").N((x_1489 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_1489 = (x_1489 + 20D);
}
}
b_1302.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_580, ((V)(40D)))).S("\" height=\"").N((ToNum(H_581) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_1491 = 0;
i_1491 = 0D;
while (true) {
if (!((i_1491 < 9D))) break;
b_1302.S("<path d=\"M").N(((i_1491 * 100D) - 60D)).S(" ").V(Add(H_581, ((V)(10D)))).S("L").N(((i_1491 * 100D) + 10D)).S(" 206H").N(((i_1491 * 100D) + 50D)).S("L").N(((i_1491 * 100D) - 10D)).S(" ").V(Add(H_581, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_1491++;
}
}
R_1303 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_1493 = 0;
i_1493 = 0D;
while (true) {
if (!((i_1493 < 70D))) break;
double x_1495 = 0;
double y_1496 = 0;
double q_1497 = 0;
x_1495 = (ToNum(Call(R_1303, V.Undef)) * ToNum(W_580));
y_1496 = (212D + (ToNum(Call(R_1303, V.Undef)) * (ToNum(H_581) - 212D)));
q_1497 = (0.7 + ((y_1496 - 206D) / 150D));
b_1302.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_1495 - (3D * q_1497)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1496)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1497))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_1497))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1497))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_1497))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1497))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_1497))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_1497))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_1497))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_1493++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc1476[133], Fn((V _arrowThis1510, int _argc1498, V _a1500, V i_1504, V _a1502, V _a1503, V[] _rest1499) => {
V x_1507 = default;
V y_1509 = default;
{ V _t1505 = ListOf(_a1500);
{ V _t1506 = GetIdx(_t1505, 0D);
x_1507 = _t1506; }
{ V _t1508 = GetIdx(_t1505, 1D);
y_1509 = _t1508; }
}
{
double j_1511 = 0;
j_1511 = 0D;
while (true) {
if (!((j_1511 < 6D))) break;
double fx_1513 = 0;
double fy_1514 = 0;
fx_1513 = (ToNum(Add(x_1507, ((V)((j_1511 * 9D))))) - 22D);
fy_1514 = ((ToNum(y_1509) - 6D) - ((j_1511 % 2D) * 5D));
b_1302.S("<path d=\"M").N(fx_1513).S(" ").V(Add(y_1509, ((V)(2D)))).S("V").N(fy_1514).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_1513).S("\" cy=\"").N(fy_1514).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_1504, ((V)(j_1511)))) % 5D))).S("\"/>");
j_1511++;
}
}
return default;
}, 2, "", true));
b_1302.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1302.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1302.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1302.V(Call(ell_1301, V.Undef, ((V)((PX_1293 + 6D))), ((V)(((PY_1294 + (3D * TB_1297)) + 6D))), ((V)((RX_1295 + 18D))), ((V)((RY_1296 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1302.S("<path d=\"M").N((PX_1293 - RX_1295)).S(" ").N(PY_1294).S("A").N(RX_1295).S(" ").N(RY_1296).S(" 0 1 1 ").N((PX_1293 + RX_1295)).S(" ").N(PY_1294).S("A").N(RX_1295).S(" ").N(RY_1296).S(" 0 1 1 ").N((PX_1293 - RX_1295)).S(" ").N(PY_1294).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1301, V.Undef, ((V)(PX_1293)), ((V)((PY_1294 - 3D))), ((V)((RX_1295 - 9D))), ((V)((RY_1296 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1302.V(Call(ell_1301, V.Undef, ((V)(PX_1293)), ((V)((PY_1294 + 2D))), ((V)((RX_1295 - IR_1298))), ((V)((RY_1296 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1304 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1304, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1301, V.Undef, ((V)(PX_1293)), ((V)(WY_1299)), ((V)(((RX_1295 - IR_1298) - 3D))), ((V)((RY_1296 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc1476[134], Fn((V _arrowThis1527, int _argc1515, V _a1517, V i_1521, V _a1519, V _a1520, V[] _rest1516) => {
V x_1524 = default;
V y_1526 = default;
{ V _t1522 = ListOf(_a1517);
{ V _t1523 = GetIdx(_t1522, 0D);
x_1524 = _t1523; }
{ V _t1525 = GetIdx(_t1522, 1D);
y_1526 = _t1525; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1293)), x_1524)) - 16D)).S(" ").V(Add(((V)(WY_1299)), y_1526)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_1521) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc1476[135], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1293 + 60D)).S(" ").N((WY_1299 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1293 - 90D)).S(" ").N((WY_1299 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic1449[333]);
duck_1305 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1306 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1307 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1293 - 112D)).S(" ").N((WY_1299 + 2D)).S(")").End()))));
ballG_1308 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1293 + 122D)).S(" ").N((WY_1299 + 2D)).S(")").End()))));
SetC(duckG_1307, "innerHTML", duck_1305, ref _ic1449[334]);
SetC(ballG_1308, "innerHTML", ballS_1306, ref _ic1449[335]);
SetC(scB_591, "innerHTML", ((V)(b_1302.Str)), ref _ic1449[336]);
InvokeC(scB_591, "appendChild", ref _mc1476[136], water_1304);
YW_1309 = (WY_1299 + 2D);
splG_1310 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_597);
wc_1311 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[44], _ln[44], ((V)("ygpWc"))), scF_597);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[45], _ln[45], ((V)((-20D))), ((V)(YW_1309)), Add(W_580, ((V)(40D))), H_581), wc_1311);
waterF_1312 = InvokeC(water_1304, "cloneNode", ref _mc1476[137], (true ? V.True : V.False));
InvokeC(waterF_1312, "setAttribute", ref _mc1476[138], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_597, "appendChild", ref _mc1476[139], waterF_1312);
ringG_1313 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_597);
rings_1314 = InvokeC(Arr(((V)(LX_1300)), ((V)(506D))), "map", ref _mc1476[140], Fn((V _arrowThis1535, int _argc1528, V x_1534, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], x_1534, ((V)((YW_1309 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1313);
}, 1, "", true));
InvokeC(scF_597, "appendChild", ref _mc1476[141], duckG_1307);
InvokeC(scF_597, "appendChild", ref _mc1476[142], ballG_1308);
front_1315 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_597);
spillG_1316 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_597);
f_1317 = new JsStrBuf("");
f_1317.S("<path d=\"M").N((PX_1293 - RX_1295)).S(" ").N(PY_1294).S("A").N(RX_1295).S(" ").N(RY_1296).S(" 0 0 0 ").N((PX_1293 + RX_1295)).S(" ").N(PY_1294).S("L").N(((PX_1293 + RX_1295) - IR_1298)).S(" ").N((PY_1294 + 2D)).S("A").N((RX_1295 - IR_1298)).S(" ").N((RY_1296 - 7D)).S(" 0 0 1 ").N(((PX_1293 - RX_1295) + IR_1298)).S(" ").N((PY_1294 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1317.S("<path d=\"M").N(((PX_1293 - RX_1295) + 8D)).S(" ").N((PY_1294 + 6D)).S("A").N((RX_1295 - 8D)).S(" ").N((RY_1296 - 2D)).S(" 0 0 0 ").N(((PX_1293 + RX_1295) - 8D)).S(" ").N((PY_1294 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc1476[143], Fn((V _arrowThis1547, int _argc1536, V _a1538, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
double yt_1548 = 0;
double yb_1549 = 0;
V c_1544 = default;
V j_1546 = default;
{ V _t1542 = ListOf(_a1538);
{ V _t1543 = GetIdx(_t1542, 0D);
c_1544 = _t1543; }
{ V _t1545 = GetIdx(_t1542, 1D);
j_1546 = _t1545; }
}
yt_1548 = ((PY_1294 + 4D) + (ToNum(j_1546) * TB_1297));
yb_1549 = (yt_1548 + TB_1297);
f_1317.S("<path d=\"M").N((PX_1293 - RX_1295)).S(" ").N(yt_1548).S("A").N(RX_1295).S(" ").N(RY_1296).S(" 0 0 0 ").N((PX_1293 + RX_1295)).S(" ").N(yt_1548).S("L").N((PX_1293 + RX_1295)).S(" ").N(yb_1549).S("A").N(RX_1295).S(" ").N(RY_1296).S(" 0 0 1 ").N((PX_1293 - RX_1295)).S(" ").N(yb_1549).S("Z\" fill=\"").V(c_1544).S("\" stroke=\"").S((SEqN(j_1546, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1293 - RX_1295)).S("\" cy=\"").N((yt_1548 + (TB_1297 / 2D))).S("\" r=\"").N((TB_1297 / 2D)).S("\" fill=\"").V(c_1544).S("\"/><circle cx=\"").N((PX_1293 + RX_1295)).S("\" cy=\"").N((yt_1548 + (TB_1297 / 2D))).S("\" r=\"").N((TB_1297 / 2D)).S("\" fill=\"").V(c_1544).S("\"/>").S("<path d=\"M").N(((PX_1293 - RX_1295) + 12D)).S(" ").N((yt_1548 + 5D)).S("A").N((RX_1295 - 12D)).S(" ").N(RY_1296).S(" 0 0 0 ").N(((PX_1293 + RX_1295) - 12D)).S(" ").N((yt_1548 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_1546, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc1476[144], Fn((V _arrowThis1558, int _argc1550, V u_1556, V i_1557, V _a1554, V _a1555, V[] _rest1551) => {
double x_1559 = 0;
double y_1560 = 0;
double sc_1561 = 0;
x_1559 = (PX_1293 + ((ToNum(u_1556) * RX_1295) * 0.92));
y_1560 = (((PY_1294 + 4D) + (TB_1297 * 1.5)) + ((RY_1296 * System.Math.Sqrt((1D - ((ToNum(u_1556) * ToNum(u_1556)) * 0.85)))) * 0.98));
sc_1561 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_1556) * ToNum(u_1556)) * 0.7))));
f_1317.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_1559)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1560)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1561)))).S(")\">").S((NumTruthy((ToNum(i_1557) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1317.S("<circle cx=\"").N((PX_1293 + (RX_1295 * 0.7))).S("\" cy=\"").N((((PY_1294 + 4D) + (TB_1297 * 0.5)) + (RY_1296 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1315, "innerHTML", ((V)(f_1317.Str)), ref _ic1449[337]);
spots_1318 = Arr(Lit(ref _sh[47], _ln[47], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[48], _ln[48], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[49], _ln[49], ((V)(506D)), ((V)((WY_1299 + 36D))), ((V)(1D)), ((V)(1D))));
InvokeC(friends_646, "forEach", ref _mc1476[145], Fn((V _arrowThis1570, int _argc1562, V fr_1568, V i_1569, V _a1566, V _a1567, V[] _rest1563) => {
return Object_assign(fr_1568, GetK(spots_1318, i_1569), Lit(ref _sh[50], _ln[50], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_646, "forEach", ref _mc1476[151], Fn((V _arrowThis1578, int _argc1571, V fr_1577, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
MC[] _mc1580 = _mc;
IC[] _ic1579 = _ic;
InvokeC(GetC(fr_1577, "c", ref _ic1579[338]), "hide", ref _mc1580[146], (false ? V.True : V.False));
InvokeC(GetC(fr_1577, "c", ref _ic1579[341]), "yaw", ref _mc1580[147], ((V)((Truthy(GetC(fr_1577, "in", ref _ic1579[340])) ? 0D : (LtN(GetC(fr_1577, "side", ref _ic1579[339]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_1577, "c", ref _ic1579[345]), "set", ref _mc1580[148], GetC(fr_1577, "x", ref _ic1579[342]), GetC(fr_1577, "y", ref _ic1579[343]), GetC(fr_1577, "size", ref _ic1579[344]));
InvokeC(GetC(fr_1577, "c", ref _ic1579[346]), "depth", ref _mc1580[149], ((V)(0D)));
InvokeC(GetC(fr_1577, "c", ref _ic1579[347]), "play", ref _mc1580[150], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_641, "yaw", ref _mc1476[152], ((V)(0D)));
InvokeC(me_641, "rot", ref _mc1476[153], ((V)(0D)));
InvokeC(me_641, "depth", ref _mc1476[154], ((V)(0D)));
InvokeC(me_641, "hide", ref _mc1476[155], (false ? V.True : V.False));
InvokeC(me_641, "play", ref _mc1476[156], ((V)("idle")));
InvokeC(GetI(rings_1314, 1), "setAttribute", ref _mc1476[157], ((V)("opacity")), ((V)(0.85)));
T0p_1319 = tNow_645;
fallAt_1320 = Add(T0p_1319, ((V)(380D)));
hitAt_1321 = Add(fallAt_1320, ((V)(560D)));
fx_1322 = Lit(ref _sh[51], _ln[51], Arr(), Arr(), Arr(), Arr());
hit_1323 = (false ? V.True : V.False);
col_1324 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().S("M-").V(Call(r2_20, V.Undef, ((V)((16D + (14D * ToNum(k_1289))))))).S(" 0C-").V(Call(r2_20, V.Undef, ((V)((18D + (16D * ToNum(k_1289))))))).S(" -55 -9 -96 0 -100C9 -96 ").V(Call(r2_20, V.Undef, ((V)((18D + (16D * ToNum(k_1289))))))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)((16D + (14D * ToNum(k_1289))))))).S(" 0Z").End())), ((V)("#ffffff")), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(")").End()))), splG_1310);
jets_1325 = Arr();
nj_1326 = (2D + Round((6D * ToNum(k_1289))));
{
double j_1581 = 0;
j_1581 = 0D;
while (true) {
if (!((j_1581 < nj_1326))) break;
double a_1583 = 0;
double w_1584 = 0;
double lx_1585 = 0;
double hj_1586 = 0;
a_1583 = (((j_1581 / ToNum((((V)((nj_1326 - 1D))) is var _t1587 && Truthy(_t1587) ? _t1587 : ((V)(1D))))) - 0.5) * 2D);
w_1584 = (5D + (5D * ToNum(k_1289)));
lx_1585 = (a_1583 * (50D + (120D * ToNum(k_1289))));
hj_1586 = (((40D + (190D * ToNum(k_1289))) * (0.6 + (0.4 * System.Math.Abs(FdLibm.Sin(((j_1581 * 1.9) + 0.5)))))) / 100D);
PushC(jets_1325, ref _mc1476[158], Lit(ref _sh[54], _ln[54], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((-w_1584))))).S(" 0C").V(Call(r2_20, V.Undef, ((V)((-w_1584))))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)((lx_1585 - 5D))))).S(" -94 ").V(Call(r2_20, V.Undef, ((V)(lx_1585)))).S(" -100C").V(Call(r2_20, V.Undef, ((V)((lx_1585 + 5D))))).S(" -94 ").V(Call(r2_20, V.Undef, ((V)(w_1584)))).S(" -55 ").V(Call(r2_20, V.Undef, ((V)(w_1584)))).S(" 0Z").End())), ((V)("#e6f8ff")), ((V)("#a8e0ff")), ((V)(1.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(")").End()))), splG_1310), ((V)(hj_1586)), ((V)((0.03 + (System.Math.Abs(a_1583) * 0.07))))));
j_1581++;
}
}
crown_1327 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[55], _ln[55], ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(")").End()))), splG_1310);
{
JsStrBuf cd_1588 = null;
double n_1589 = 0;
double cr_1590 = 0;
cd_1588 = JsStrBuf.Local("");
n_1589 = Round((12D + (10D * ToNum(k_1289))));
cr_1590 = (26D + (34D * ToNum(k_1289)));
{
double i_1591 = 0;
i_1591 = 0D;
while (true) {
if (!((i_1591 < n_1589))) break;
double a_1593 = 0;
double x_1594 = 0;
double y_1595 = 0;
double hh_1596 = 0;
double lean_1597 = 0;
a_1593 = ((i_1591 / n_1589) * ToNum(TAU_22));
x_1594 = (FdLibm.Cos(a_1593) * cr_1590);
y_1595 = ((FdLibm.Sin(a_1593) * cr_1590) * 0.22);
hh_1596 = ((24D + (80D * ToNum(k_1289))) * (0.6 + (0.4 * FdLibm.Sin(((i_1591 * 2.3) + 1D)))));
lean_1597 = (FdLibm.Cos(a_1593) * (10D + (30D * ToNum(k_1289))));
if ((FdLibm.Sin(a_1593) < (-0.3))) {
goto _cont1592;
}
cd_1588.S("M").V(Call(r2_20, V.Undef, ((V)((x_1594 - 6D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1595)))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1594 + (lean_1597 * 0.4)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1595 - (hh_1596 * 0.6)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1594 + lean_1597))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1595 - hh_1596))))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_1594 + (lean_1597 * 0.5)) + 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y_1595 - (hh_1596 * 0.5)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1594 + 6D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1595)))).S("Z");
_cont1592: ;
i_1591++;
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[56], _ln[56], ((V)(cd_1588.Str)), ((V)("#e6f8ff")), ((V)("#8fd6ff")), ((V)(1.5)), ((V)("round"))), crown_1327);
}
{
double i_1598 = 0;
i_1598 = 0D;
while (true) {
if (!((i_1598 < 4D))) break;
PushC(GetC(fx_1322, "ring", ref _ic1449[348]), ref _mc1476[159], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[57], _ln[57], ((V)(LX_1300)), ((V)(WY_1299)), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)((3D - (i_1598 * 0.5)))), ((V)(0D))), splG_1310));
i_1598++;
}
}
InvokeC(InvokeC(friends_646, "filter", ref _mc1476[164], Fn((V _arrowThis1625, int _argc1618, V fr_1624, V _a1621, V _a1622, V _a1623, V[] _rest1619) => {
IC[] _ic1626 = _ic;
return (!(Truthy(GetC(fr_1624, "in", ref _ic1626[354]))) ? V.True : V.False);
}, 1, "", true)), "forEach", ref _mc1476[165], Fn((V _arrowThis1607, int _argc1600, V fr_1606, V _a1603, V _a1604, V _a1605, V[] _rest1601) => {
MC[] _mc1617 = _mc;
IC[] _ic1616 = _ic;
V e0_1608 = default;
V e_1609 = default;
V x1_1610 = default;
double y1_1611 = 0;
double mx_1612 = 0;
double my_1613 = 0;
V dd_1614 = default;
V len_1615 = default;
if (LtN(k_1289, 0.3)) {
return default;
}
e0_1608 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[58], _ln[58], ((V)("none")), ((V)("#ffffff")), Call(r2_20, V.Undef, ((V)((10D + (16D * ToNum(k_1289)))))), ((V)("round")), ((V)(0D)), ((V)("1 999"))), splG_1310);
e_1609 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[59], _ln[59], ((V)("none")), ((V)("#8fd8ff")), Call(r2_20, V.Undef, ((V)((6D + (12D * ToNum(k_1289)))))), ((V)("round")), ((V)(0D)), ((V)("1 999"))), splG_1310);
x1_1610 = Add(GetC(fr_1606, "x", ref _ic1616[349]), ((V)((ToNum(GetC(fr_1606, "side", ref _ic1616[350])) * 10D))));
y1_1611 = (ToNum(GetC(fr_1606, "y", ref _ic1616[351])) - 50D);
mx_1612 = (ToNum(Add(((V)(LX_1300)), x1_1610)) / 2D);
my_1613 = ((Min(WY_1299, y1_1611) - 60D) - (80D * ToNum(k_1289)));
dd_1614 = ((V)(JsStrBuf.Begin().S("M").N(LX_1300).S(" ").N(WY_1299).S("Q").V(Call(r2_20, V.Undef, ((V)(mx_1612)))).S(" ").V(Call(r2_20, V.Undef, ((V)(my_1613)))).S(" ").V(Call(r2_20, V.Undef, x1_1610)).S(" ").V(Call(r2_20, V.Undef, ((V)(y1_1611)))).End()));
InvokeC(e_1609, "setAttribute", ref _mc1617[160], ((V)("d")), dd_1614);
InvokeC(e0_1608, "setAttribute", ref _mc1617[161], ((V)("d")), dd_1614);
len_1615 = (Truthy(GetC(e_1609, "getTotalLength", ref _ic1616[352])) ? InvokeC(e_1609, "getTotalLength", ref _mc1617[162]) : ((V)(400D)));
InvokeC(GetC(fx_1322, "sheets", ref _ic1616[353]), "push", ref _mc1617[163], Lit(ref _sh[60], _ln[60], e_1609, len_1615, fr_1606), Lit(ref _sh[61], _ln[61], e0_1608, len_1615, fr_1606));
return default;
}, 1, "", true));
if (GeN(k_1289, 0.5)) {
InvokeC(InvokeC(Arr(((V)((-0.62))), ((V)((-0.2))), ((V)(0.3)), ((V)(0.7))), "slice", ref _mc1476[167], ((V)(0D)), ((V)((GtN(k_1289, 0.85) ? 4D : 2D)))), "forEach", ref _mc1476[168], Fn((V _arrowThis1635, int _argc1627, V u_1633, V i_1634, V _a1631, V _a1632, V[] _rest1628) => {
MC[] _mc1641 = _mc;
IC[] _ic1640 = _ic;
double x_1636 = 0;
double y0_1637 = 0;
V e_1638 = default;
V pd_1639 = default;
x_1636 = (PX_1293 + (ToNum(u_1633) * RX_1295));
y0_1637 = ((PY_1294 + 4D) + ((RY_1296 * System.Math.Sqrt((1D - (ToNum(u_1633) * ToNum(u_1633))))) * 0.95));
e_1638 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_1636 - 9D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_1637)))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1636 - 12D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1637 + 26D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1636 - 7D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1637 + 46D))))).S("H").V(Call(r2_20, V.Undef, ((V)((x_1636 + 7D))))).S("Q").V(Call(r2_20, V.Undef, ((V)((x_1636 + 12D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_1637 + 26D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((x_1636 + 9D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_1637)))).S("Z").End())), ((V)("#9fe0ff")), ((V)("#ffffff")), ((V)(1.4)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_1636)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_1637)))).S("px").End()))), spillG_1316);
pd_1639 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[63], _ln[63], Call(r2_20, V.Undef, ((V)(x_1636))), Call(r2_20, V.Undef, ((V)((y0_1637 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1316);
PushC(GetC(fx_1322, "spills", ref _ic1640[355]), ref _mc1641[166], Lit(ref _sh[64], _ln[64], e_1638, pd_1639, ((V)((0.12 + (ToNum(i_1634) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_646, "forEach", ref _mc1476[170], Fn((V _arrowThis1649, int _argc1642, V fr_1648, V _a1645, V _a1646, V _a1647, V[] _rest1643) => {
MC[] _mc1651 = _mc;
IC[] _ic1650 = _ic;
SetC(fr_1648, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[65], _ln[65], GetC(fr_1648, "x", ref _ic1650[356]), (Truthy(GetC(fr_1648, "in", ref _ic1650[358])) ? ((V)((-99D))) : Add(GetC(fr_1648, "y", ref _ic1650[357]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic1650[359]);
InvokeC(scB_591, "insertBefore", ref _mc1651[169], GetC(fr_1648, "pud", ref _ic1650[360]), water_1304);
SetC(fr_1648, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#bfeaff")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_1648, "x", ref _ic1650[361])).S(" ").N((ToNum(GetC(fr_1648, "y", ref _ic1650[362])) - 40D)).S(")").End()))), scF_597), ref _ic1650[363]);
return default;
}, 1, "", true));
shakeG_1328 = Arr(scB_591, scF_597);
return NewObj(1).Put("update", Fn((V _self1652, int _argc1653, V dt_1659, V t_1660, V _a1657, V _a1658, V[] _rest1654) => {
MC[] _mc1664 = _mc;
IC[] _ic1699 = _ic;
double ts_1661 = 0;
if (_self1652.IsNullish) _self1652 = GlobalV;
ts_1661 = ((ToNum(t_1660) - ToNum(T0p_1319)) / 1000D);
if (!(Truthy(hit_1323))) {
V u_1662 = default;
V y_1663 = default;
u_1662 = Call(cl_18, V.Undef, ((V)(((ToNum(t_1660) - ToNum(fallAt_1320)) / (ToNum(hitAt_1321) - ToNum(fallAt_1320))))), ((V)(0D)), ((V)(1D)));
y_1663 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1299 + 48D))), ((V)((ToNum(u_1662) * ToNum(u_1662)))));
InvokeC(me_641, "set", ref _mc1664[171], ((V)(LX_1300)), y_1663, ((V)(128D)));
InvokeC(me_641, "rot", ref _mc1664[172], ((V)((GeN(v_1290, 75D) ? (ToNum(u_1662) * 540D) : 0D))), ((V)(50D)), ((V)(62D)));
InvokeC(me_641, "pose", ref _mc1664[173], (GeN(v_1290, 75D) ? Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(12D)), ((V)(12D)), ((V)(0.08)), ((V)(0.4)), ((V)(0.6)), ((V)(1D))) : Lit(ref _sh[68], _ln[68], ((V)(165D)), ((V)(165D)), ((V)(0.9)), ((V)(1D)), ((V)(2D)), ((V)(2D)))));
InvokeC(me_641, "hide", ref _mc1664[174], (Lt(t_1660, fallAt_1320) ? V.True : V.False));
if (Ge(t_1660, hitAt_1321)) {
hit_1323 = (true ? V.True : V.False);
Call(boom_1329, V.Undef, t_1660);
}
} else {
double u_1665 = 0;
u_1665 = ((ToNum(t_1660) - ToNum(hitAt_1321)) / 1000D);
InvokeC(me_641, "rot", ref _mc1664[175], ((V)(0D)));
InvokeC(GetI(rings_1314, 0), "setAttribute", ref _mc1664[176], ((V)("opacity")), ((V)(((u_1665 < 0.38) ? 0D : 0.85))));
if ((u_1665 < 0.38)) {
InvokeC(me_641, "hide", ref _mc1664[177], (true ? V.True : V.False));
} else {
InvokeC(me_641, "hide", ref _mc1664[178], (false ? V.True : V.False));
InvokeC(me_641, "set", ref _mc1664[179], ((V)(LX_1300)), ((V)((((WY_1299 + 36D) + (FdLibm.Sin((u_1665 * 3D)) * 2D)) + ((u_1665 < 0.6) ? ((0.6 - u_1665) * 60D) : 0D)))), ((V)(128D)));
InvokeC(me_641, "pose", ref _mc1664[180], Lit(ref _sh[69], _ln[69], ((V)(1D)), ((V)((130D + (30D * FdLibm.Sin((u_1665 * 7D)))))), ((V)((130D - (30D * FdLibm.Sin((u_1665 * 7D)))))), ((V)(1D)), ((V)(1D)), ((V)(0.5))));
}
}
if (Truthy(hit_1323)) {
double u_1666 = 0;
double ch_1667 = 0;
double hc_1668 = 0;
V cu_1669 = default;
V cf_1670 = default;
V wy_1671 = default;
double sh_1672 = 0;
double sx_1673 = 0;
double sy_1674 = 0;
u_1666 = ((ToNum(t_1660) - ToNum(hitAt_1321)) / 1000D);
ch_1667 = ((u_1666 < 0.28) ? FdLibm.Sin((((u_1666 / 0.28) * System.Math.PI) / 2D)) : Max(0D, (1D - ((u_1666 - 0.28) / (0.6 + (0.5 * ToNum(k_1289)))))));
hc_1668 = ((60D + (270D * ToNum(k_1289))) / 100D);
InvokeC(col_1324, "setAttribute", ref _mc1664[181], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + ((0.4 * ToNum(k_1289)) * (1D - ch_1667))))))).S(" ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (ch_1667 * hc_1668)))))).S(")").End())));
InvokeC(col_1324, "setAttribute", ref _mc1664[182], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.95 * Min(1D, (ch_1667 * 2.5)))))));
InvokeC(jets_1325, "forEach", ref _mc1664[185], Fn((V _arrowThis1682, int _argc1675, V j_1681, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
MC[] _mc1686 = _mc;
IC[] _ic1685 = _ic;
double w_1683 = 0;
double c2_1684 = 0;
w_1683 = (u_1666 - ToNum(GetC(j_1681, "dl", ref _ic1685[364])));
c2_1684 = ((w_1683 < 0D) ? 0D : ((w_1683 < 0.3) ? FdLibm.Sin((((w_1683 / 0.3) * System.Math.PI) / 2D)) : Max(0D, (1D - ((w_1683 - 0.3) / (0.55 + (0.45 * ToNum(k_1289))))))));
InvokeC(GetC(j_1681, "e", ref _ic1685[366]), "setAttribute", ref _mc1686[183], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(") scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (c2_1684 * ToNum(GetC(j_1681, "hj", ref _ic1685[365])))))))).S(")").End())));
InvokeC(GetC(j_1681, "e", ref _ic1685[367]), "setAttribute", ref _mc1686[184], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.88 * Min(1D, (c2_1684 * 2.5)))))));
return default;
}, 1, "", true));
cu_1669 = Call(cl_18, V.Undef, ((V)((u_1666 / 0.2))), ((V)(0D)), ((V)(1D)));
cf_1670 = ((u_1666 < 0.5) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)((1D - ((u_1666 - 0.5) / 0.45)))), ((V)(0D)), ((V)(1D))));
InvokeC(crown_1327, "setAttribute", ref _mc1664[186], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1300).S(" ").N(WY_1299).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.5 * ToNum(cu_1669))))))).S(" ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, (ToNum(cu_1669) * ToNum(cf_1670))))))).S(")").End())));
InvokeC(crown_1327, "setAttribute", ref _mc1664[187], ((V)("opacity")), Call(r2_20, V.Undef, cf_1670));
InvokeC(GetC(fx_1322, "ring", ref _ic1699[368]), "forEach", ref _mc1664[191], Fn((V _arrowThis1695, int _argc1687, V e_1693, V i_1694, V _a1691, V _a1692, V[] _rest1688) => {
MC[] _mc1698 = _mc;
double w_1696 = 0;
double r_1697 = 0;
w_1696 = (u_1666 - (ToNum(i_1694) * 0.15));
if ((w_1696 < 0D)) {
return default;
}
r_1697 = (14D + (((RX_1295 - IR_1298) - 20D) * (1D - FdLibm.Exp(((-w_1696) * 2.4)))));
InvokeC(e_1693, "setAttribute", ref _mc1698[188], ((V)("rx")), Call(r2_20, V.Undef, ((V)(r_1697))));
InvokeC(e_1693, "setAttribute", ref _mc1698[189], ((V)("ry")), Call(r2_20, V.Undef, ((V)((r_1697 * 0.2)))));
InvokeC(e_1693, "setAttribute", ref _mc1698[190], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(Call(cl_18, V.Undef, ((V)((1D - (w_1696 / 1.4)))), ((V)(0D)), ((V)(1D)))) * 0.85)))));
return default;
}, 2, "", true));
InvokeC(GetC(fx_1322, "sheets", ref _ic1699[372]), "forEach", ref _mc1664[194], Fn((V _arrowThis1707, int _argc1700, V q_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
MC[] _mc1711 = _mc;
IC[] _ic1710 = _ic;
V w_1708 = default;
V fade_1709 = default;
w_1708 = Call(cl_18, V.Undef, ((V)(((u_1666 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_1709 = Call(cl_18, V.Undef, ((V)((1D - ((u_1666 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_1706, "e", ref _ic1710[370]), "setAttribute", ref _mc1711[192], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1706, "len", ref _ic1710[369])) * ToNum(w_1708)))))).S(" 999").End())));
InvokeC(GetC(q_1706, "e", ref _ic1710[371]), "setAttribute", ref _mc1711[193], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_1709))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1322, "spills", ref _ic1699[378]), "forEach", ref _mc1664[199], Fn((V _arrowThis1719, int _argc1712, V q_1718, V _a1715, V _a1716, V _a1717, V[] _rest1713) => {
MC[] _mc1723 = _mc;
IC[] _ic1722 = _ic;
V w_1720 = default;
V fade_1721 = default;
w_1720 = Call(cl_18, V.Undef, ((V)(((u_1666 - ToNum(GetC(q_1718, "dl", ref _ic1722[373]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_1721 = Call(cl_18, V.Undef, ((V)((1D - ((u_1666 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_1718, "e", ref _ic1722[374]), "setAttribute", ref _mc1723[195], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_1720)))))).S(")").End())));
InvokeC(GetC(q_1718, "e", ref _ic1722[375]), "setAttribute", ref _mc1723[196], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_1721))))));
InvokeC(GetC(q_1718, "pd", ref _ic1722[376]), "setAttribute", ref _mc1723[197], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_1720)) * ToNum(Add(((V)(0.5)), k_1289))))))));
InvokeC(GetC(q_1718, "pd", ref _ic1722[377]), "setAttribute", ref _mc1723[198], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_1720)) * ToNum(Add(((V)(0.5)), k_1289))))))));
return default;
}, 1, "", true));
wy_1671 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)((((FdLibm.Sin((u_1666 * 12D)) * ToNum(k_1289)) * 5D) * FdLibm.Exp(((-u_1666) * 1.6))))))).S(")").End()));
InvokeC(water_1304, "setAttribute", ref _mc1664[200], ((V)("transform")), wy_1671);
InvokeC(waterF_1312, "setAttribute", ref _mc1664[201], ((V)("transform")), wy_1671);
InvokeC(Arr(duckG_1307, ballG_1308), "forEach", ref _mc1664[203], Fn((V _arrowThis1732, int _argc1724, V g_1730, V i_1731, V _a1728, V _a1729, V[] _rest1725) => {
MC[] _mc1735 = _mc;
double bx_1733 = 0;
double by_1734 = 0;
bx_1733 = ((((Truthy(i_1731) ? 1D : (-1D)) * 18D) * ToNum(k_1289)) * Min(1D, (u_1666 * 3D)));
by_1734 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_1666 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1289)))) * (GtN(k_1289, 0.4) ? 1D : 0.3));
InvokeC(g_1730, "setAttribute", ref _mc1735[202], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_1731) ? (PX_1293 + 122D) : (PX_1293 - 112D)) + bx_1733))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1299 + 2D) + by_1734))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_1734 * (Truthy(i_1731) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_1672 = (ToNum(GetC(st_648, "shake", ref _ic1699[379])) * FdLibm.Exp(((-u_1666) * 4D)));
sx_1673 = ((ToNum(InvokeC(GV("Math", ref _ic1699[380]), "random", ref _mc1664[204])) - 0.5) * sh_1672);
sy_1674 = ((ToNum(InvokeC(GV("Math", ref _ic1699[381]), "random", ref _mc1664[205])) - 0.5) * sh_1672);
InvokeC(shakeG_1328, "forEach", ref _mc1664[207], Fn((V _arrowThis1743, int _argc1736, V g_1742, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
MC[] _mc1744 = _mc;
return InvokeC(g_1742, "setAttribute", ref _mc1744[206], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_1673)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_1674)))).S(")").End())));
}, 1, "", true));
}
InvokeC(friends_646, "forEach", ref _mc1664[222], Fn((V _arrowThis1753, int _argc1745, V fr_1751, V i_1752, V _a1749, V _a1750, V[] _rest1746) => {
MC[] _mc1760 = _mc;
IC[] _ic1756 = _ic;
V c_1754 = default;
V E_1755 = default;
c_1754 = GetC(fr_1751, "c", ref _ic1756[382]);
E_1755 = Lit(ref _sh[70], _ln[70], ((V)((-0.8))), ((V)(((LX_1300 - ToNum(GetC(fr_1751, "x", ref _ic1756[383]))) / 400D))), ((V)(0.4)), ((V)(110D)), ((V)(40D)), ((V)(0.6)));
if (Truthy(GetC(fr_1751, "in", ref _ic1756[384]))) {
SetC(E_1755, "sit", ((V)(1D)), ref _ic1756[385]);
}
if (Truthy(hit_1323)) {
double u_1757 = 0;
double kn_1758 = 0;
u_1757 = ((ToNum(t_1660) - ToNum(GetC(fr_1751, "hitAt", ref _ic1756[386]))) / 1000D);
if ((!(IsFiniteV(GetC(fr_1751, "hitAt", ref _ic1756[387]))) || (u_1757 < 0D))) {
E_1755 = Lit(ref _sh[71], _ln[71], ((V)((-0.3))), ((V)(((LX_1300 - ToNum(GetC(fr_1751, "x", ref _ic1756[388]))) / 300D))), ((V)(0.6)), ((V)(60D)), ((V)(60D)), ((V)(0.04)), ((V)((Truthy(GetC(fr_1751, "in", ref _ic1756[389])) ? 1D : 0D))));
} else {
if (LtN(k_1289, 0.3)) {
E_1755 = Lit(ref _sh[72], _ln[72], ((V)((150D + (20D * FdLibm.Sin((u_1757 * 14D)))))), ((V)((150D - (20D * FdLibm.Sin((u_1757 * 14D)))))), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((Truthy(GetC(fr_1751, "in", ref _ic1756[390])) ? 1D : 0D))));
} else {
double shake_1759 = 0;
shake_1759 = (((u_1757 > 1.3) && (u_1757 < 2.1)) ? ((FdLibm.Sin((u_1757 * 50D)) * 14D) * (1D - ((u_1757 - 1.3) / 0.8))) : 0D);
E_1755 = Lit(ref _sh[73], _ln[73], ((V)(shake_1759)), ((V)(((u_1757 < 0.25) ? 0.12 : 0.02))), ((V)(((u_1757 < 1.2) ? 120D : 150D))), ((V)(((u_1757 < 1.2) ? 120D : 150D))), ((V)(0.7)), ((V)(((u_1757 > 1.3) ? 1D : 0D))), ((V)(((u_1757 > 1.3) ? 1D : 0D))), ((V)(((u_1757 < 0.5) ? 0.8 : 0D))), ((V)((Truthy(GetC(fr_1751, "in", ref _ic1756[391])) ? 1D : 0D))));
if (Truthy((((V)(shake_1759)) is var _t1761 && !Truthy(_t1761) ? _t1761 : (LtN(InvokeC(GV("Math", ref _ic1756[392]), "random", ref _mc1760[208]), 0.5) ? V.True : V.False)))) {
Invoke(ctx_577, "burst", Add(Add(GetC(fr_1751, "x", ref _ic1756[393]), GetC(fr_1751, "dx", ref _ic1756[394])), ((V)(((ToNum(InvokeC(GV("Math", ref _ic1756[395]), "random", ref _mc1760[209])) - 0.5) * 40D)))), ((V)((ToNum(Add(GetC(fr_1751, "y", ref _ic1756[396]), GetC(fr_1751, "dy", ref _ic1756[397]))) - 50D))), ((V)("drop")), ((V)(2D)), Lit(ref _sh[74], _ln[74], ((V)(120D)), TAU_22, ((V)(0.5)), ((V)(300D))));
}
}
}
kn_1758 = (Truthy((GetC(fr_1751, "knock", ref _ic1756[398]) is var _t1762 && !Truthy(_t1762) ? _t1762 : ((u_1757 > 0D) ? V.True : V.False))) ? ((u_1757 < 0.25) ? (u_1757 / 0.25) : ((u_1757 < 1D) ? 1D : Max(0D, (1D - ((u_1757 - 1D) / 0.35))))) : 0D);
if (Truthy((GetC(fr_1751, "in", ref _ic1756[399]) is var _t1763 && !Truthy(_t1763) ? _t1763 : GetC(fr_1751, "knock", ref _ic1756[400])))) {
double a_1764 = 0;
a_1764 = (((u_1757 > 0D) && (u_1757 < 1D)) ? FdLibm.Sin(((u_1757 / 1D) * System.Math.PI)) : 0D);
SetC(fr_1751, "dy", ((V)(((-a_1764) * (60D + (120D * ToNum(k_1289)))))), ref _ic1756[401]);
InvokeC(c_1754, "rot", ref _mc1760[210], ((V)((((u_1757 > 0D) && (u_1757 < 1D)) ? (u_1757 * 360D) : 0D))), ((V)(50D)), ((V)(60D)));
InvokeC(GetI(rings_1314, 1), "setAttribute", ref _mc1760[211], ((V)("opacity")), ((V)(((a_1764 > 0.15) ? 0D : 0.85))));
} else {
double lb_1765 = 0;
lb_1765 = (((!(Truthy(GetC(fr_1751, "knock", ref _ic1756[402]))) && GeN(k_1289, 0.55)) && (u_1757 > 0D)) ? ((u_1757 < 0.2) ? (u_1757 / 0.2) : Max(0D, (1D - ((u_1757 - 0.5) / 0.6)))) : 0D);
SetC(fr_1751, "rot", ((V)((((kn_1758 * ToNum(GetC(fr_1751, "side", ref _ic1756[403]))) * 78D) + ((lb_1765 * ToNum(GetC(fr_1751, "side", ref _ic1756[404]))) * 16D)))), ref _ic1756[405]);
SetC(fr_1751, "dx", ((V)((((kn_1758 * ToNum(GetC(fr_1751, "side", ref _ic1756[406]))) * 26D) + ((lb_1765 * ToNum(GetC(fr_1751, "side", ref _ic1756[407]))) * 10D)))), ref _ic1756[408]);
InvokeC(c_1754, "rot", ref _mc1760[212], GetC(fr_1751, "rot", ref _ic1756[409]), ((V)(50D)), ((V)(92D)));
}
if (Truthy((((u_1757 > 0D) ? V.True : V.False) is var _t1766 && !Truthy(_t1766) ? _t1766 : GetC(fr_1751, "wet", ref _ic1756[410])))) {
V w_1767 = default;
w_1767 = Call(cl_18, V.Undef, ((V)((u_1757 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_1751, "slap", ref _ic1756[411]), "setAttribute", ref _mc1760[213], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w_1767))) * ((u_1757 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_1751, "slap", ref _ic1756[416]), "setAttribute", ref _mc1760[214], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_1751, "x", ref _ic1756[412]), GetC(fr_1751, "dx", ref _ic1756[413])))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_1751, "y", ref _ic1756[414]), GetC(fr_1751, "dy", ref _ic1756[415]))) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w_1767))))))).S(")").End())));
if (!(Truthy(GetC(fr_1751, "in", ref _ic1756[417])))) {
double pw_1768 = 0;
pw_1768 = (ToNum(Call(cl_18, V.Undef, ((V)((u_1757 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1289))));
InvokeC(GetC(fr_1751, "pud", ref _ic1756[418]), "setAttribute", ref _mc1760[215], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_1768))))));
InvokeC(GetC(fr_1751, "pud", ref _ic1756[419]), "setAttribute", ref _mc1760[216], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_1768))))));
InvokeC(GetC(fr_1751, "pud", ref _ic1756[422]), "setAttribute", ref _mc1760[217], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_1751, "x", ref _ic1756[420]), ((V)((ToNum(GetC(fr_1751, "dx", ref _ic1756[421])) * 0.5))))));
}
}
InvokeC(c_1754, "set", ref _mc1760[218], Add(GetC(fr_1751, "x", ref _ic1756[423]), GetC(fr_1751, "dx", ref _ic1756[424])), Add(GetC(fr_1751, "y", ref _ic1756[425]), GetC(fr_1751, "dy", ref _ic1756[426])), GetC(fr_1751, "size", ref _ic1756[427]));
if (GtN(GetC(fr_1751, "wet", ref _ic1756[428]), 0D)) {
OpSetC(fr_1751, "dripT", 1, dt_1659, ref _ic1756[429]);
if (LeN(GetC(fr_1751, "dripT", ref _ic1756[430]), 0D)) {
SetC(fr_1751, "dripT", ((V)(0.07)), ref _ic1756[431]);
Invoke(ctx_577, "burst", Add(Add(GetC(fr_1751, "x", ref _ic1756[432]), GetC(fr_1751, "dx", ref _ic1756[433])), ((V)(((ToNum(InvokeC(GV("Math", ref _ic1756[434]), "random", ref _mc1760[219])) - 0.5) * 46D)))), ((V)(((ToNum(Add(GetC(fr_1751, "y", ref _ic1756[435]), GetC(fr_1751, "dy", ref _ic1756[436]))) - 20D) - (ToNum(InvokeC(GV("Math", ref _ic1756[437]), "random", ref _mc1760[220])) * 60D)))), ((V)("drop")), ((V)(2D)), Lit(ref _sh[75], _ln[75], ((V)(30D)), ((V)((System.Math.PI / 2D))), ((V)(0.5)), ((V)(0.7)), ((V)(420D)), ((V)(1.3))));
}
SetC(fr_1751, "wet", ((V)(Max(0D, (ToNum(GetC(fr_1751, "wet", ref _ic1756[438])) - (ToNum(dt_1659) * 0.2))))), ref _ic1756[439]);
}
}
InvokeC(c_1754, "pose", ref _mc1760[221], E_1755);
return default;
}, 2, "", true));
if (Truthy(((hit_1323 is var _t1769 && !Truthy(_t1769) ? _t1769 : (((ToNum(t_1660) - ToNum(hitAt_1321)) > 3300D) ? V.True : V.False)) is var _t1770 && !Truthy(_t1770) ? _t1770 : (!(Truthy(GetC(st_648, "done", ref _ic1699[440]))) ? V.True : V.False)))) {
SetC(st_648, "done", ((V)(1D)), ref _ic1699[441]);
InvokeC(ctx_577, "finish", ref _mc1664[223], Lit(ref _sh[76], _ln[76], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1290))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_648, "top", ref _ic1699[442])))).S(" \u00b7 ").V(GetC(st_648, "boosts", ref _ic1699[443])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__660, V.Undef, dt_1659, t_1660);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_658 = Fn((V _self1771, int _argc1772, V dt_1778, V t_1779, V _a1776, V _a1777, V[] _rest1773) => {
MC[] _mc1789 = _mc;
IC[] _ic1788 = _ic;
V fly_1780 = default;
V fk_1781 = default;
Tup ct_1782 = default;
double sx_1783 = 0;
double sy_1784 = 0;
Tup cam_1785 = default;
V zz_1786 = default;
V tr_1787 = default;
if (_self1771.IsNullish) _self1771 = GlobalV;
fly_1780 = (SEqS(GetC(st_648, "phase", ref _ic1788[444]), "fly") ? V.True : V.False);
fk_1781 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_648, "v", ref _ic1788[445])) - VB_39) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_648, "z", Call(lerp_19, V.Undef, GetC(st_648, "z", ref _ic1788[446]), ((V)((Z0_644 * (1D + (0.07 * ToNum(GetC(st_648, "punch", ref _ic1788[447]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1778)) * 6D)))))), ref _ic1788[448]);
SetC(st_648, "lc", Call(lerp_19, V.Undef, GetC(st_648, "lc", ref _ic1788[449]), (Truthy(fly_1780) ? GetC(st_648, "lc", ref _ic1788[450]) : ((V)((0.5 * ToNum(GetC(st_648, "l", ref _ic1788[451])))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1778)) * 5D)))))), ref _ic1788[452]);
if (!(Truthy(fly_1780))) {
SetC(st_648, "sc", GetC(st_648, "s", ref _ic1788[453]), ref _ic1788[454]);
} else {
SetC(st_648, "sc", Call(lerp_19, V.Undef, GetC(st_648, "sc", ref _ic1788[455]), ((V)((LEN_45 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1778)) * 3D)))))), ref _ic1788[456]);
}
ct_1782 = new Tup(Call(lerp_19, V.Undef, C0_642.Get(0), C1_643.Get(0), fk_1781), Call(lerp_19, V.Undef, C0_642.Get(1), C1_643.Get(1), fk_1781));
SetC(st_648, "cx", Call(lerp_19, V.Undef, GetC(st_648, "cx", ref _ic1788[457]), ct_1782.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1778)) * 2.5)))))), ref _ic1788[458]);
SetC(st_648, "cy", Call(lerp_19, V.Undef, GetC(st_648, "cy", ref _ic1788[459]), ct_1782.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_1778)) * 2.5)))))), ref _ic1788[460]);
sx_1783 = 0D;
sy_1784 = 0D;
if (GtN(GetC(st_648, "shake", ref _ic1788[461]), 0.2)) {
sx_1783 = (((ToNum(InvokeC(GV("Math", ref _ic1788[462]), "random", ref _mc1789[224])) - 0.5) * 2D) * ToNum(GetC(st_648, "shake", ref _ic1788[463])));
sy_1784 = (((ToNum(InvokeC(GV("Math", ref _ic1788[464]), "random", ref _mc1789[225])) - 0.5) * 2D) * ToNum(GetC(st_648, "shake", ref _ic1788[465])));
OpSetC(st_648, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_1778)) * 7D)))), ref _ic1788[466]);
}
if (((SEqS(GetC(st_648, "phase", ref _ic1788[467]), "ride") || SEqS(GetC(st_648, "phase", ref _ic1788[468]), "ramp")) && GtN(GetC(st_648, "v", ref _ic1788[469]), 62D))) {
double a_1790 = 0;
a_1790 = (((ToNum(GetC(st_648, "v", ref _ic1788[470])) - 62D) / 45D) * 1.4);
sx_1783 = (sx_1783 + ((ToNum(InvokeC(GV("Math", ref _ic1788[471]), "random", ref _mc1789[226])) - 0.5) * a_1790));
sy_1784 = (sy_1784 + ((ToNum(InvokeC(GV("Math", ref _ic1788[472]), "random", ref _mc1789[227])) - 0.5) * a_1790));
}
cam_1785 = CallT(Wp_29, V.Undef, GetC(st_648, "sc", ref _ic1788[473]), GetC(st_648, "lc", ref _ic1788[474]), ((V)((SH_48 * 0.85))));
SetC(st_648, "tx", ((V)((ToNum(Add(GetC(st_648, "cx", ref _ic1788[475]), ((V)(sx_1783)))) - (ToNum(GetC(st_648, "z", ref _ic1788[476])) * ToNum(cam_1785.Get(0)))))), ref _ic1788[477]);
SetC(st_648, "ty", ((V)((ToNum(Add(GetC(st_648, "cy", ref _ic1788[478]), ((V)(sy_1784)))) - (ToNum(GetC(st_648, "z", ref _ic1788[479])) * ToNum(cam_1785.Get(1)))))), ref _ic1788[480]);
zz_1786 = InvokeC(GetC(st_648, "z", ref _ic1788[481]), "toFixed", ref _mc1789[228], ((V)(5D)));
tr_1787 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_1786).S(" 0 0 ").V(zz_1786).S(" ").V(Call(r2_20, V.Undef, GetC(st_648, "tx", ref _ic1788[482]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_648, "ty", ref _ic1788[483]))).S(")").End()));
InvokeC(wB_584, "setAttribute", ref _mc1789[229], ((V)("transform")), tr_1787);
InvokeC(wF_592, "setAttribute", ref _mc1789[230], ((V)("transform")), tr_1787);
Call(ensure_615, V.Undef, GetC(st_648, "sc", ref _ic1788[484]), GetC(st_648, "z", ref _ic1788[485]));
Call(feed_623, V.Undef, GetC(st_648, "sc", ref _ic1788[486]), GetC(st_648, "z", ref _ic1788[487]));
return default;
}, 2, "camera", false);
place_659 = Fn((V _self1791, int _argc1792, V t_1798, V dt_1799, V _a1796, V _a1797, V[] _rest1793) => {
MC[] _mc1807 = _mc;
IC[] _ic1806 = _ic;
V gh_1800 = default;
V gp_1801 = default;
double air_1802 = 0;
V ride_1803 = default;
double bob_1804 = 0;
Tup p_1805 = default;
if (_self1791.IsNullish) _self1791 = GlobalV;
gh_1800 = (SEqS(GetC(st_648, "phase", ref _ic1806[491]), "fly") ? (LtN(GetC(st_648, "s", ref _ic1806[489]), LEN_45) ? Call(HS_58, V.Undef, GetC(st_648, "s", ref _ic1806[488])) : ((V)(0D))) : Call(HS_58, V.Undef, GetC(st_648, "s", ref _ic1806[490])));
gp_1801 = Call(Wp_29, V.Undef, GetC(st_648, "s", ref _ic1806[492]), GetC(st_648, "l", ref _ic1806[493]), gh_1800);
air_1802 = (ToNum(GetC(st_648, "h", ref _ic1806[494])) - ToNum(gh_1800));
InvokeC(meSh_600, "setAttribute", ref _mc1807[231], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_1801)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic1806[495])).S(")").End())));
InvokeC(meSh_600, "setAttribute", ref _mc1807[232], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_1802 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_600, "setAttribute", ref _mc1807[233], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic1806[496]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_1802 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_602 = Add(CallT(Wp_29, V.Undef, GetC(st_648, "s", ref _ic1806[497]), GetC(st_648, "l", ref _ic1806[498]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k1808 in new JsIter(stands_601)) {
V o_1809 = default;
o_1809 = _k1808;
V fr_1810 = default;
fr_1810 = (Gt(GetC(o_1809, "d", ref _ic1806[499]), riderD_602) ? V.True : V.False);
if (!SEq(fr_1810, GetC(o_1809, "fr", ref _ic1806[500]))) {
Call(sortIn_603, V.Undef, o_1809, fr_1810);
}
}
}
ride_1803 = ((SEqS(GetC(st_648, "phase", ref _ic1806[501]), "ride") || SEqS(GetC(st_648, "phase", ref _ic1806[502]), "ramp")) ? V.True : V.False);
bob_1804 = (Truthy((ride_1803 is var _t1811 && !Truthy(_t1811) ? _t1811 : (LeN(GetC(st_648, "ha", ref _ic1806[504]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_1798) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_648, "v", ref _ic1806[503])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_1805 = CallT(scr_649, V.Undef, GetC(st_648, "s", ref _ic1806[505]), GetC(st_648, "l", ref _ic1806[506]), GetC(st_648, "h", ref _ic1806[507]));
InvokeC(me_641, "set", ref _mc1807[234], p_1805.Get(0), Add(p_1805.Get(1), ((V)(((5D + bob_1804) * ToNum(GetC(st_648, "z", ref _ic1806[508])))))), ((V)((K_52 * ToNum(GetC(st_648, "z", ref _ic1806[509]))))));
InvokeC(me_641, "rot", ref _mc1807[235], (SEqS(GetC(st_648, "phase", ref _ic1806[515]), "fly") ? (GeN(GetC(st_648, "lipV", ref _ic1806[512]), 75D) ? ((V)(Min(360D, ((((ToNum(t_1798) - ToNum(GetC(st_648, "tf", ref _ic1806[510]))) / 1000D) * 1.6) * 360D)))) : Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_648, "vh", ref _ic1806[511]))) / 18D))), ((V)((-20D))), ((V)(24D)))) : ((V)((SEqS(GetC(st_648, "phase", ref _ic1806[514]), "ramp") ? (((-(ToNum(Call(HS_58, V.Undef, GetC(st_648, "s", ref _ic1806[513]))) - SH_48)) / RH_47) * 16D) : 0D)))), ((V)(50D)), ((V)(((SEqS(GetC(st_648, "phase", ref _ic1806[516]), "fly") && GeN(GetC(st_648, "lipV", ref _ic1806[517]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_1803 is var _t1812 && !Truthy(_t1812) ? _t1812 : (LeN(GetC(st_648, "ha", ref _ic1806[518]), 1D) ? V.True : V.False)) is var _t1813 && !Truthy(_t1813) ? _t1813 : (GtN(GetC(st_648, "v", ref _ic1806[519]), 42D) ? V.True : V.False)))) {
OpSetC(st_648, "trail", 1, dt_1799, ref _ic1806[520]);
if (LeN(GetC(st_648, "trail", ref _ic1806[521]), 0D)) {
Tup q_1814 = default;
SetC(st_648, "trail", ((V)(0.07)), ref _ic1806[522]);
q_1814 = CallT(scr_649, V.Undef, ((V)((ToNum(GetC(st_648, "s", ref _ic1806[523])) - 14D))), GetC(st_648, "l", ref _ic1806[524]), GetC(st_648, "h", ref _ic1806[525]));
Invoke(ctx_577, "burst", q_1814.Get(0), ((V)((ToNum(q_1814.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_648, "v", ref _ic1806[526]), 80D) ? 1D : 0D)))), Lit(ref _sh[77], _ln[77], ((V)((60D + (ToNum(GetC(st_648, "v", ref _ic1806[527])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
if (Truthy((ride_1803 is var _t1815 && !Truthy(_t1815) ? _t1815 : (GtN(GetC(st_648, "boostT", ref _ic1806[528]), 0D) ? V.True : V.False)))) {
OpSetC(st_648, "sparkT", 1, dt_1799, ref _ic1806[529]);
if (LeN(GetC(st_648, "sparkT", ref _ic1806[530]), 0D)) {
Tup q_1816 = default;
SetC(st_648, "sparkT", ((V)(0.05)), ref _ic1806[531]);
q_1816 = CallT(scr_649, V.Undef, ((V)((ToNum(GetC(st_648, "s", ref _ic1806[532])) - 10D))), GetC(st_648, "l", ref _ic1806[533]), Add(GetC(st_648, "h", ref _ic1806[534]), ((V)(20D))));
Invoke(ctx_577, "burst", q_1816.Get(0), q_1816.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[78], _ln[78], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__660 = Fn((V _self1817, int _argc1818, V dt_1824, V t_1825, V _a1822, V _a1823, V[] _rest1819) => {
MC[] _mc1837 = _mc;
IC[] _ic1836 = _ic;
V v_1826 = default;
Tup tr_1827 = default;
V u_1828 = default;
V vt_1829 = default;
V pr_1830 = default;
V go_1831 = default;
V sk_1832 = default;
double spd_1833 = 0;
double n_1834 = 0;
Tup me0_1835 = default;
if (_self1817.IsNullish) _self1817 = GlobalV;
v_1826 = (SEqS(GetC(st_648, "phase", ref _ic1836[537]), "pool") ? GetC(st_648, "lipV", ref _ic1836[535]) : GetC(st_648, "v", ref _ic1836[536]));
tr_1827 = CallT(tierOf_60, V.Undef, v_1826);
u_1828 = Call(cl_18, V.Undef, ((V)((ToNum(v_1826) / 110D))), ((V)(0D)), ((V)(1D)));
InvokeC(spArc_627, "setAttribute", ref _mc1837[236], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((arcL_626 * ToNum(u_1828)))))).S(" 999").End())));
InvokeC(spArc_627, "setAttribute", ref _mc1837[237], ((V)("stroke")), ((V)((LtN(v_1826, 42D) ? "#5cc87a" : (LtN(v_1826, 60D) ? "#3fc0d8" : (LtN(v_1826, 80D) ? "#ffb020" : (LtN(v_1826, 100D) ? "#ff7a3a" : "#ff4d8a")))))));
vt_1829 = ((V)(ToStrS(((V)(Round(ToNum(v_1826)))))));
if (!SEq(GetC(spTx_628, "textContent", ref _ic1836[538]), vt_1829)) {
SetC(spTx_628, "textContent", vt_1829, ref _ic1836[539]);
}
if (!SEq(GetC(tierTx_631, "textContent", ref _ic1836[540]), tr_1827.Get(1))) {
SetC(tierTx_631, "textContent", tr_1827.Get(1), ref _ic1836[541]);
InvokeC(tierR_630, "setAttribute", ref _mc1837[238], ((V)("fill")), tr_1827.Get(2));
}
pr_1830 = Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_648, "s", ref _ic1836[542])) / LEN_45))), ((V)(0D)), ((V)(1D)));
InvokeC(pgF_633, "setAttribute", ref _mc1837[239], ((V)("d")), ((V)(JsStrBuf.Begin().S("M40 0H").V(Call(r2_20, V.Undef, ((V)((40D + (274D * ToNum(pr_1830))))))).End())));
InvokeC(pgD_634, "setAttribute", ref _mc1837[240], ((V)("cx")), Call(r2_20, V.Undef, ((V)((40D + (274D * ToNum(pr_1830)))))));
SetC(GetC(hud_599, "style", ref _ic1836[544]), "opacity", ((V)((SEqS(GetC(st_648, "phase", ref _ic1836[543]), "ready") ? 0D : 1D))), ref _ic1836[545]);
if ((SEqS(GetC(st_648, "phase", ref _ic1836[546]), "ride") || SEqS(GetC(st_648, "phase", ref _ic1836[547]), "ramp"))) {
InvokeC(ctx_577, "timer", ref _mc1837[241], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_45 - ToNum(GetC(st_648, "s", ref _ic1836[548]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_648, "phase", ref _ic1836[549]), "ready") || SEqS(GetC(st_648, "phase", ref _ic1836[550]), "pool"))) {
InvokeC(ctx_577, "timer", ref _mc1837[242], ((V)("")));
}
}
if (SEqS(GetC(st_648, "phase", ref _ic1836[551]), "pool")) {
return default;
}
go_1831 = (((SEqS(GetC(st_648, "phase", ref _ic1836[552]), "ride") || SEqS(GetC(st_648, "phase", ref _ic1836[553]), "ramp")) || SEqS(GetC(st_648, "phase", ref _ic1836[554]), "fly")) ? V.True : V.False);
sk_1832 = (Truthy(go_1831) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1826) - 42D) / 55D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_1833 = (((ToNum(v_1826) * KV_38) * ToNum(GetC(st_648, "z", ref _ic1836[555]))) * 1.7);
n_1834 = Round((6D + (12D * ToNum(sk_1832))));
me0_1835 = CallT(scr_649, V.Undef, GetC(st_648, "s", ref _ic1836[556]), GetC(st_648, "l", ref _ic1836[557]), Add(GetC(st_648, "h", ref _ic1836[558]), ((V)(30D))));
InvokeC(lines_635, "forEach", ref _mc1837[250], Fn((V _arrowThis1846, int _argc1838, V q_1844, V i_1845, V _a1842, V _a1843, V[] _rest1839) => {
MC[] _mc1850 = _mc;
IC[] _ic1849 = _ic;
V on_1847 = default;
double len_1848 = 0;
on_1847 = ((LtN(i_1845, n_1834) && GtN(sk_1832, 0D)) ? V.True : V.False);
OpSetC(q_1844, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_1833) * ToNum(dt_1824)) * ToNum(GetC(q_1844, "n", ref _ic1849[559]))))), ref _ic1849[560]);
OpSetC(q_1844, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_1833) * ToNum(dt_1824)) * ToNum(GetC(q_1844, "n", ref _ic1849[561]))))), ref _ic1849[562]);
if ((((LtN(GetC(q_1844, "x", ref _ic1849[563]), (-120D)) || LtN(GetC(q_1844, "y", ref _ic1849[564]), (-120D))) || Gt(GetC(q_1844, "x", ref _ic1849[565]), Add(W_580, ((V)(200D))))) || Gt(GetC(q_1844, "y", ref _ic1849[566]), Add(H_581, ((V)(200D)))))) {
if (Truthy(GetC(q_1844, "near", ref _ic1849[567]))) {
SetC(q_1844, "x", Add(Add(me0_1835.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic1849[568]), "random", ref _mc1850[243])) * 160D)))), ref _ic1849[569]);
SetC(q_1844, "y", ((V)(((ToNum(me0_1835.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic1849[570]), "random", ref _mc1850[244])) * 80D)))), ref _ic1849[571]);
} else {
SetC(q_1844, "x", ((V)((ToNum(W_580) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic1849[572]), "random", ref _mc1850[245])) * 0.9))))), ref _ic1849[573]);
SetC(q_1844, "y", ((V)((ToNum(H_581) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic1849[574]), "random", ref _mc1850[246])) * 1.05))))), ref _ic1849[575]);
if (((Lt(GetC(q_1844, "x", ref _ic1849[576]), W_580) && Lt(GetC(q_1844, "y", ref _ic1849[577]), H_581)) && LtN(InvokeC(GV("Math", ref _ic1849[578]), "random", ref _mc1850[247]), 0.6))) {
SetC(q_1844, "x", Add(W_580, ((V)(20D))), ref _ic1849[579]);
}
}
}
len_1848 = ((24D + (120D * ToNum(sk_1832))) * ToNum(GetC(q_1844, "n", ref _ic1849[580])));
InvokeC(GetC(q_1844, "e", ref _ic1849[583]), "setAttribute", ref _mc1850[248], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_1844, "x", ref _ic1849[581]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1844, "y", ref _ic1849[582]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_1848))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_1848))))).End())));
InvokeC(GetC(q_1844, "e", ref _ic1849[585]), "setAttribute", ref _mc1850[249], ((V)("opacity")), (Truthy(on_1847) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_1844, "near", ref _ic1849[584])) ? 0.85 : 0.6) * ToNum(sk_1832))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{ V _t1851 = ctx_577;
if (_t1851.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1851));
{ V _t1852 = Get(_t1851, "bg");
bg_578 = _t1852; }
{ V _t1853 = Get(_t1851, "fg");
fg_579 = _t1853; }
{ V _t1854 = Get(_t1851, "W");
W_580 = _t1854; }
{ V _t1855 = Get(_t1851, "H");
H_581 = _t1855; } }
Call(css_80, V.Undef);
look_582 = (GetC(GetC(ctx_577, "G", ref _ic1856[586]), "_opt", ref _ic1856[587]) is var _t1857 && Truthy(_t1857) ? _t1857 : ((V)("rainbow")));
slideBg_583 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[79], _ln[79], ((V)((-20D))), ((V)((-20D))), Add(W_580, ((V)(40D))), Add(H_581, ((V)(40D))), ((V)("#79c25c"))), bg_578);
wB_584 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_578);
gStart_585 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
gGround_586 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
gEnd_587 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
gDecal_588 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
gShadow_589 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
gBack_590 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_584);
scB_591 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[80], _ln[80], ((V)("display:none"))), bg_578);
wF_592 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_579);
gStartF_593 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_592);
gNear_594 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_592);
gEndF_595 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_592);
gFront_596 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_592);
scF_597 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[81], _ln[81], ((V)("display:none"))), fg_579);
speedL_598 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_579);
hud_599 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_579);
meSh_600 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[82], _ln[82], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic1856[588])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic1856[589])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_589);
stands_601 = Arr();
riderD_602 = ((V)(0D));
chunks_606 = New(GV("Map", ref _ic1856[590]));
Lp_607 = Fn((V _arrowThis1865, int _argc1858, V px_1864, V _a1861, V _a1862, V _a1863, V[] _rest1859) => {
return ((V)((ToNum(px_1864) / HW_28)));
}, 1, "", true);
post_608 = Fn((V _arrowThis1878, int _argc1866, V L_1872, V s_1873, V l_1874, V h0_1875, V[] _rest1867) => {
IC[] _ic1879 = _ic;
V h1_1876 = default;
V w_1877 = default;
h1_1876 = (_argc1866 > 4 ? _rest1867[0] : V.Undef);
w_1877 = (_argc1866 > 5 ? _rest1867[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1873, l_1874, h0_1875))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1873, l_1874, h1_1876))).S("\" stroke=\"").V(GetC(L_1872, "postD", ref _ic1879[591])).S("\" stroke-width=\"").V(Add((w_1877 is var _t1880 && Truthy(_t1880) ? _t1880 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1873, l_1874, h0_1875))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_1873, l_1874, h1_1876))).S("\" stroke=\"").V(GetC(L_1872, "post", ref _ic1879[592])).S("\" stroke-width=\"").V((w_1877 is var _t1881 && Truthy(_t1881) ? _t1881 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
farWall_611 = Fn((V _arrowThis1890, int _argc1882, V a_1888, V b_1889, V _a1886, V _a1887, V[] _rest1883) => {
IC[] _ic1892 = _ic;
V L_1891 = default;
L_1891 = GetK(LOOK_62, look_582);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, a_1888, ((V)(1D)), ((V)(SH_48))), Call(Wp_29, V.Undef, b_1889, ((V)(1D)), ((V)(SH_48))), Call(Wp_29, V.Undef, b_1889, ((V)(1D)), ((V)((SH_48 + WH_49)))), Call(Wp_29, V.Undef, a_1888, ((V)(1D)), ((V)((SH_48 + WH_49))))))).S("\" fill=\"").V(GetC(L_1891, "face", ref _ic1892[593])).S("\"/><path d=\"").V(Call(quad_33, V.Undef, a_1888, b_1889, ((V)(1D)), ((V)(1.12)), ((V)((SH_48 + WH_49))))).S("\" fill=\"").V(GetC(L_1891, "top", ref _ic1892[594])).S("\" stroke=\"").V(GetC(L_1891, "side", ref _ic1892[595])).S("\" stroke-width=\"1\"/>").End()));
return default;
}, 2, "", true);
items_617 = Arr();
nextI_618 = 0D;
alive_619 = Arr();
sp_624 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[83], _ln[83], ((V)(JsStrBuf.Begin().S("translate(66 ").N((ToNum(H_581) - 54D)).S(")").End()))), hud_599);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[84], _ln[84], ((V)((-52D))), ((V)((-50D))), ((V)(104D)), ((V)(72D)), ((V)(24D)), ((V)("#ffffff")), ((V)(0.94)), ((V)("#4a1a73")), ((V)(2.5))), sp_624);
ARC_625 = ((V)("M-36 4A36 36 0 0 1 36 4"));
arcL_626 = (System.Math.PI * 36D);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ARC_625, ((V)("none")), ((V)("#ece6fa")), ((V)(9D)), ((V)("round"))), sp_624);
spArc_627 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ARC_625, ((V)("none")), ((V)("#5cc87a")), ((V)(9D)), ((V)("round")), ((V)("0 999"))), sp_624);
spTx_628 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[87], _ln[87], ((V)(0D)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(25D)), ((V)("#4a1a73"))), sp_624);
SetC(spTx_628, "textContent", ((V)("0")), ref _ic1856[596]);
SetC(Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[88], _ln[88], ((V)(15D)), ((V)("middle")), ((V)("Nunito, sans-serif")), ((V)(800D)), ((V)(9.5)), ((V)("#8a6ab0")), ((V)(1D))), sp_624), "textContent", ((V)("KM/H")), ref _ic1856[597]);
tierG_629 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[89], _ln[89], ((V)("translate(0 36)"))), sp_624);
tierR_630 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[90], _ln[90], ((V)((-48D))), ((V)((-10D))), ((V)(96D)), ((V)(20D)), ((V)(10D)), ((V)("#bfe8ff")), ((V)("#4a1a73")), ((V)(2D))), tierG_629);
tierTx_631 = Call(S_17, V.Undef, ((V)("text")), Lit(ref _sh[91], _ln[91], ((V)(4.5)), ((V)("middle")), ((V)("Fredoka, sans-serif")), ((V)(700D)), ((V)(12D)), ((V)("#4a1a73"))), tierG_629);
pg_632 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[92], _ln[92], ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((ToNum(W_580) / 2D) - 177D))))).S(" ").N((ToNum(H_581) - 20D)).S(")").End()))), hud_599);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], ((V)("M40 0H314")), ((V)("#ffffff")), ((V)(7D)), ((V)("round")), ((V)(0.85))), pg_632);
pgF_633 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], ((V)("M40 0H40")), ((V)("#ff8fc8")), ((V)(7D)), ((V)("round"))), pg_632);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)("M24 6V-12M24 -12H36L32 -7L36 -2H24")), ((V)("#4a1a73")), ((V)(2D)), ((V)("#ffd84a")), ((V)("round"))), pg_632);
Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[96], _ln[96], ((V)(330D)), ((V)(1D)), ((V)(13D)), ((V)(6D)), ((V)("#5cc2ff")), ((V)("#ffffff")), ((V)(2D))), pg_632);
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)("M324 -1q3 -9 6 0M330 -1q3 -12 6 0")), ((V)("#ffffff")), ((V)(2D)), ((V)("none")), ((V)("round"))), pg_632);
pgD_634 = Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[98], _ln[98], ((V)(7D)), ((V)("#ffffff")), ((V)("#4a1a73")), ((V)(2.4))), pg_632);
lines_635 = Arr();
{
double i_1893 = 0;
i_1893 = 0D;
while (true) {
if (!((i_1893 < 18D))) break;
PushC(lines_635, ref _mc1895[254], Lit(ref _sh[100], _ln[100], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], ((V)("#ffffff")), ((V)((NumTruthy((i_1893 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_598), ((V)((ToNum(InvokeC(GV("Math", ref _ic1856[598]), "random", ref _mc1895[251])) * ToNum(W_580)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic1856[599]), "random", ref _mc1895[252])) * ToNum(H_581)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic1856[600]), "random", ref _mc1895[253])) * 0.8)))), ((i_1893 < 6D) ? V.True : V.False)));
i_1893++;
}
}
flash_636 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[101], _ln[101], ((V)((-10D))), ((V)((-10D))), Add(W_580, ((V)(20D))), Add(H_581, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_579);
AU_637 = V.Null;
me_641 = InvokeC(ctx_577, "creature", ref _mc1895[255], GetC(ctx_577, "playerKey", ref _ic1856[601]), Lit(ref _sh[102], _ln[102], ((V)(58D))));
InvokeC(me_641, "depth", ref _mc1895[256], ((V)(0D)));
C0_642 = new Tup(((V)(186D)), ((V)(142D)));
C1_643 = new Tup(((V)(150D)), ((V)(128D)));
Z0_644 = 1.08;
tNow_645 = ((V)(0D));
friends_646 = V.Null;
pool_647 = V.Null;
st_648 = Lit(ref _sh[103], _ln[103], ((V)(0D)), ((V)("ready")), ((V)(ST0_55)), ((V)(0D)), ((V)(0D)), ((V)(SH_48)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_644)), ((V)(0D)), ((V)(ST0_55)), C0_642.Get(0), C0_642.Get(1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_649 = FnTup((V _arrowThis1905, int _argc1896, V s_1902, V l_1903, V h_1904, V _a1901, V[] _rest1897) => {
IC[] _ic1907 = _ic;
Tup p_1906 = default;
p_1906 = CallT(Wp_29, V.Undef, s_1902, l_1903, h_1904);
return new Tup(Add(GetC(st_648, "tx", ref _ic1907[602]), ((V)((ToNum(GetC(st_648, "z", ref _ic1907[603])) * ToNum(p_1906.Get(0)))))), Add(GetC(st_648, "ty", ref _ic1907[604]), ((V)((ToNum(GetC(st_648, "z", ref _ic1907[605])) * ToNum(p_1906.Get(1)))))));
return default;
}, 3, "", true);
drag_651 = V.Null;
api_652 = NewObj(15).Put("option", Fn((V _self1908, int _argc1909, V id_1915, V _a1912, V _a1913, V _a1914, V[] _rest1910) => {
MC[] _mc1917 = _mc;
if (_self1908.IsNullish) _self1908 = GlobalV;
look_582 = id_1915;
{
foreach (V _k1916 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_606, "keys", ref _mc1917[257])).V)) {
V i_1918 = default;
i_1918 = _k1916;
Call(dropChunk_614, V.Undef, i_1918);
}
}
Call(buildStatic_616, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self1919, int _argc1920, V _a1922, V _a1923, V _a1924, V _a1925, V[] _rest1921) => {
MC[] _mc1928 = _mc;
IC[] _ic1926 = _ic;
if (_self1919.IsNullish) _self1919 = GlobalV;
look_582 = (GetC(GetC(ctx_577, "G", ref _ic1926[606]), "_opt", ref _ic1926[607]) is var _t1927 && Truthy(_t1927) ? _t1927 : look_582);
Call(reset_650, V.Undef);
SetC(st_648, "phase", ((V)("ride")), ref _ic1926[608]);
SetC(st_648, "t0", tNow_645, ref _ic1926[609]);
InvokeC(ctx_577, "hint", ref _mc1928[258], ((V)("")));
InvokeC(SFX_21, "whoosh", ref _mc1928[259]);
Call(windOn_638, V.Undef);
Call(GV("setTimeout", ref _ic1926[612]), V.Undef, Fn((V _arrowThis1945, int _argc1939, V _a1941, V _a1942, V _a1943, V _a1944, V[] _rest1940) => {
MC[] _mc1947 = _mc;
IC[] _ic1946 = _ic;
return ((SEqS(GetC(st_648, "phase", ref _ic1946[611]), "ride") ? V.True : V.False) is var _t1948 && !Truthy(_t1948) ? _t1948 : InvokeC(ctx_577, "toast", ref _mc1947[261], ((V)("Drag up / down to switch sides")), ((V)((ToNum(W_580) / 2D))), ((V)((ToNum(H_581) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self1949, int _argc1950, V p_1956, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
IC[] _ic1957 = _ic;
if (_self1949.IsNullish) _self1949 = GlobalV;
drag_651 = Lit(ref _sh[104], _ln[104], GetC(p_1956, "x", ref _ic1957[613]), GetC(p_1956, "y", ref _ic1957[614]), GetC(st_648, "tgt", ref _ic1957[615]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self1958, int _argc1959, V p_1965, V _a1962, V _a1963, V _a1964, V[] _rest1960) => {
IC[] _ic1966 = _ic;
if (_self1958.IsNullish) _self1958 = GlobalV;
if (!(Truthy(drag_651))) {
return default;
}
SetC(st_648, "tgt", Call(cl_18, V.Undef, Add(GetC(drag_651, "l", ref _ic1966[616]), ((V)((((ToNum(GetC(p_1965, "x", ref _ic1966[617])) - ToNum(GetC(drag_651, "x", ref _ic1966[618]))) - (ToNum(GetC(p_1965, "y", ref _ic1966[619])) - ToNum(GetC(drag_651, "y", ref _ic1966[620])))) * 0.011)))), ((V)((-LMAX_42))), ((V)(LMAX_42))), ref _ic1966[621]);
return default;
}, 1, "move", false)).Put("up", Fn((V _self1967, int _argc1968, V _a1970, V _a1971, V _a1972, V _a1973, V[] _rest1969) => {
if (_self1967.IsNullish) _self1967 = GlobalV;
drag_651 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self1974, int _argc1975, V k_1981, V dn_1982, V _a1979, V _a1980, V[] _rest1976) => {
IC[] _ic1984 = _ic;
double d_1983 = 0;
if (_self1974.IsNullish) _self1974 = GlobalV;
d_1983 = ((((SEqS(k_1981, "ArrowUp") || SEqS(k_1981, "ArrowRight")) || SEqS(k_1981, "w")) || SEqS(k_1981, "d")) ? 1D : ((((SEqS(k_1981, "ArrowDown") || SEqS(k_1981, "ArrowLeft")) || SEqS(k_1981, "s")) || SEqS(k_1981, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_1983))) {
return default;
}
SetC(st_648, "key", (Truthy(dn_1982) ? ((V)(d_1983)) : (SEqN(GetC(st_648, "key", ref _ic1984[623]), d_1983) ? ((V)(0D)) : GetC(st_648, "key", ref _ic1984[622]))), ref _ic1984[624]);
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis1991, int _argc1985, V _a1987, V _a1988, V _a1989, V _a1990, V[] _rest1986) => {
MC[] _mc1993 = _mc;
IC[] _ic1992 = _ic;
return Lit(ref _sh[105], _ln[105], GetC(st_648, "phase", ref _ic1992[625]), ((V)(Round(ToNum(GetC(st_648, "s", ref _ic1992[626]))))), ((V)(ToNum(InvokeC(GetC(st_648, "l", ref _ic1992[627]), "toFixed", ref _mc1993[262], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_648, "v", ref _ic1992[628]), "toFixed", ref _mc1993[263], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_648, "h", ref _ic1992[629]))))), ((V)(Round(ToNum(GetC(st_648, "top", ref _ic1992[630]))))), GetC(st_648, "boosts", ref _ic1992[631]), GetC(st_648, "bonks", ref _ic1992[632]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_645) - ToNum(GetC(st_648, "t0", ref _ic1992[633]))) / 1000D))), "toFixed", ref _mc1993[264], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_648, "k", ref _ic1992[634]), "toFixed", ref _mc1993[265], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_648, "lipV", ref _ic1992[635]))))), ((V)(ToNum(InvokeC(GetC(st_648, "z", ref _ic1992[636]), "toFixed", ref _mc1993[266], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self1994, int _argc1995, V k_2001, V _a1998, V _a1999, V _a2000, V[] _rest1996) => {
IC[] _ic2002 = _ic;
if (_self1994.IsNullish) _self1994 = GlobalV;
SetC(st_648, "bot", k_2001, ref _ic2002[637]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self2003, int _argc2004, V v_2010, V _a2007, V _a2008, V _a2009, V[] _rest2005) => {
IC[] _ic2011 = _ic;
if (_self2003.IsNullish) _self2003 = GlobalV;
SetC(st_648, "v", v_2010, ref _ic2011[638]);
SetC(st_648, "top", ((V)(Max(ToNum(GetC(st_648, "top", ref _ic2011[639])), ToNum(v_2010)))), ref _ic2011[640]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis2018, int _argc2012, V _a2014, V _a2015, V _a2016, V _a2017, V[] _rest2013) => {
MC[] _mc2029 = _mc;
return InvokeC(items_617, "map", ref _mc2029[268], FnTup((V _arrowThis2026, int _argc2019, V q_2025, V _a2022, V _a2023, V _a2024, V[] _rest2020) => {
MC[] _mc2028 = _mc;
IC[] _ic2027 = _ic;
return new Tup(GetC(q_2025, "t", ref _ic2027[641]), ((V)(Round(ToNum(GetC(q_2025, "s", ref _ic2027[642]))))), ((V)(ToNum(InvokeC(GetC(q_2025, "l", ref _ic2027[643]), "toFixed", ref _mc2028[267], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis2036, int _argc2030, V _a2032, V _a2033, V _a2034, V _a2035, V[] _rest2031) => {
return look_582;
}, 0, "_look", true)).Put("_ff", Fn((V _self2037, int _argc2038, V sec_2044, V _a2041, V _a2042, V _a2043, V[] _rest2039) => {
MC[] _mc2050 = _mc;
IC[] _ic2047 = _ic;
double n_2045 = 0;
double tr_2046 = 0;
if (_self2037.IsNullish) _self2037 = GlobalV;
n_2045 = Round((ToNum(sec_2044) * 60D));
tr_2046 = (ToNum(tNow_645) - ToNum(GetC(st_648, "off", ref _ic2047[644])));
{
double i_2048 = 0;
i_2048 = 0D;
while (true) {
if (!((i_2048 < n_2045))) break;
OpSetC(st_648, "off", 0, ((V)((1000D / 60D))), ref _ic2047[645]);
InvokeC(api_652, "update", ref _mc2050[269], ((V)((1D / 60D))), ((V)(tr_2046)));
i_2048++;
}
}
return InvokeC(api_652, "_state", ref _mc2050[270]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self2051, int _argc2052, V s_2058, V _a2055, V _a2056, V _a2057, V[] _rest2053) => {
MC[] _mc2059 = _mc;
if (_self2051.IsNullish) _self2051 = GlobalV;
InvokeC(me_641, "play", ref _mc2059[271], ((V)((GeN(s_2058, 2D) ? "happy" : "idle"))));
if (Truthy(friends_646)) {
InvokeC(friends_646, "forEach", ref _mc2059[273], Fn((V _arrowThis2067, int _argc2060, V f_2066, V _a2063, V _a2064, V _a2065, V[] _rest2061) => {
MC[] _mc2069 = _mc;
IC[] _ic2068 = _ic;
return InvokeC(GetC(f_2066, "c", ref _ic2068[646]), "play", ref _mc2069[272], ((V)((GeN(s_2058, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self2070, int _argc2071, V _a2073, V _a2074, V _a2075, V _a2076, V[] _rest2072) => {
if (_self2070.IsNullish) _self2070 = GlobalV;
Call(windOff_640, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self2077, int _argc2078, V dt_2084, V t_2085, V _a2082, V _a2083, V[] _rest2079) => {
MC[] _mc2093 = _mc;
IC[] _ic2089 = _ic;
V L_2086 = default;
V E_2087 = default;
V fast_2088 = default;
if (_self2077.IsNullish) _self2077 = GlobalV;
t_2085 = Add(t_2085, GetC(st_648, "off", ref _ic2089[647]));
tNow_645 = t_2085;
L_2086 = GetK(LOOK_62, look_582);
E_2087 = Lit(ref _sh[106], _ln[106], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_648, "phase", ref _ic2089[648]), "ride") || SEqS(GetC(st_648, "phase", ref _ic2089[649]), "ramp"))) {
double ls_2090 = 0;
V dl_2091 = default;
if (Truthy(GetC(st_648, "bot", ref _ic2089[650]))) {
Call(botSteer_653, V.Undef, t_2085);
}
if (Truthy(GetC(st_648, "key", ref _ic2089[651]))) {
SetC(st_648, "tgt", Call(cl_18, V.Undef, Add(GetC(st_648, "tgt", ref _ic2089[652]), ((V)(((ToNum(GetC(st_648, "key", ref _ic2089[653])) * 2.4) * ToNum(dt_2084))))), ((V)((-LMAX_42))), ((V)(LMAX_42))), ref _ic2089[654]);
}
ls_2090 = ((GtN(GetC(st_648, "stun", ref _ic2089[655]), 0D) ? 1.3 : 3.2) * ToNum(GetC(L_2086, "steer", ref _ic2089[656])));
dl_2091 = Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_648, "tgt", ref _ic2089[657])) - ToNum(GetC(st_648, "l", ref _ic2089[658]))))), ((V)(((-ls_2090) * ToNum(dt_2084)))), ((V)((ls_2090 * ToNum(dt_2084)))));
OpSetC(st_648, "l", 0, dl_2091, ref _ic2089[659]);
SetC(st_648, "steer", Call(lerp_19, V.Undef, (GetC(st_648, "steer", ref _ic2089[660]) is var _t2092 && Truthy(_t2092) ? _t2092 : ((V)(0D))), ((V)(((ToNum(dl_2091) / Max(ToNum(dt_2084), 0.001)) / ls_2090))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2084)) * 8D)))))), ref _ic2089[661]);
if (LtN(GetC(st_648, "s", ref _ic2089[662]), SD0_54)) {
SetC(st_648, "v", ((V)(Min(14D, ToNum(Add(GetC(st_648, "v", ref _ic2089[663]), ((V)((30D * ToNum(dt_2084))))))))), ref _ic2089[664]);
} else {
if ((LtN(GetC(st_648, "v", ref _ic2089[665]), (VB_39 + 8D)) && LtN(GetC(st_648, "s", ref _ic2089[666]), 700D))) {
SetC(st_648, "v", ((V)(Min((VB_39 + 8D), ToNum(Add(GetC(st_648, "v", ref _ic2089[667]), ((V)((34D * ToNum(dt_2084))))))))), ref _ic2089[668]);
} else {
if (LtN(GetC(st_648, "v", ref _ic2089[669]), VB_39)) {
SetC(st_648, "v", ((V)(Min(VB_39, ToNum(Add(GetC(st_648, "v", ref _ic2089[670]), ((V)((14D * ToNum(dt_2084))))))))), ref _ic2089[671]);
} else {
SetC(st_648, "v", ((V)(Max(VB_39, (ToNum(GetC(st_648, "v", ref _ic2089[672])) - (DEC_41 * ToNum(dt_2084)))))), ref _ic2089[673]);
}
}
}
if (GtN(GetC(st_648, "mud", ref _ic2089[674]), 0D)) {
SetC(st_648, "v", ((V)(Max((VB_39 * 0.8), (ToNum(GetC(st_648, "v", ref _ic2089[675])) - (24D * ToNum(dt_2084)))))), ref _ic2089[676]);
OpSetC(st_648, "mud", 1, dt_2084, ref _ic2089[677]);
}
SetC(st_648, "v", ((V)(Min(VMAX_40, ToNum(GetC(st_648, "v", ref _ic2089[678]))))), ref _ic2089[679]);
SetC(st_648, "top", ((V)(Max(ToNum(GetC(st_648, "top", ref _ic2089[680])), ToNum(GetC(st_648, "v", ref _ic2089[681]))))), ref _ic2089[682]);
OpSetC(st_648, "s", 0, ((V)(((ToNum(GetC(st_648, "v", ref _ic2089[683])) * KV_38) * ToNum(dt_2084)))), ref _ic2089[684]);
SetC(st_648, "stun", ((V)(Max(0D, (ToNum(GetC(st_648, "stun", ref _ic2089[685])) - ToNum(dt_2084))))), ref _ic2089[686]);
SetC(st_648, "boostT", ((V)(Max(0D, (ToNum(GetC(st_648, "boostT", ref _ic2089[687])) - ToNum(dt_2084))))), ref _ic2089[688]);
SetC(st_648, "punch", ((V)(Max(0D, (ToNum(GetC(st_648, "punch", ref _ic2089[689])) - (ToNum(dt_2084) * 2.5))))), ref _ic2089[690]);
if ((SEqS(GetC(st_648, "phase", ref _ic2089[691]), "ride") && (GtN(GetC(st_648, "ha", ref _ic2089[692]), 0D) || GtN(GetC(st_648, "vh", ref _ic2089[693]), 0D)))) {
OpSetC(st_648, "vh", 1, ((V)((GA_50 * ToNum(dt_2084)))), ref _ic2089[694]);
OpSetC(st_648, "ha", 0, ((V)((ToNum(GetC(st_648, "vh", ref _ic2089[695])) * ToNum(dt_2084)))), ref _ic2089[696]);
if (LeN(GetC(st_648, "ha", ref _ic2089[697]), 0D)) {
SetC(st_648, "ha", ((V)(0D)), ref _ic2089[698]);
SetC(st_648, "vh", ((V)(0D)), ref _ic2089[699]);
OpSetC(st_648, "v", 0, ((V)(2D)), ref _ic2089[700]);
InvokeSpread(ctx_577, "burst", new ArrBuilder().Spread(Call(scr_649, V.Undef, GetC(st_648, "s", ref _ic2089[701]), GetC(st_648, "l", ref _ic2089[702]), Call(HS_58, V.Undef, GetC(st_648, "s", ref _ic2089[703])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[107], _ln[107], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc2093[274]);
}
}
if ((GeN(GetC(st_648, "s", ref _ic2089[704]), RS_46) && SEqS(GetC(st_648, "phase", ref _ic2089[705]), "ride"))) {
SetC(st_648, "phase", ((V)("ramp")), ref _ic2089[706]);
SetC(st_648, "ha", ((V)(0D)), ref _ic2089[707]);
SetC(st_648, "vh", ((V)(0D)), ref _ic2089[708]);
}
SetC(st_648, "h", Add(Call(HS_58, V.Undef, GetC(st_648, "s", ref _ic2089[709])), GetC(st_648, "ha", ref _ic2089[710])), ref _ic2089[711]);
if ((!(Truthy(GetC(st_648, "toldPool", ref _ic2089[712]))) && GtN(GetC(st_648, "s", ref _ic2089[713]), (RS_46 - 1500D)))) {
SetC(st_648, "toldPool", ((V)(1D)), ref _ic2089[714]);
InvokeC(ctx_577, "toast", ref _mc2093[275], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_580) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_654, V.Undef);
if (GeN(GetC(st_648, "s", ref _ic2089[715]), LEN_45)) {
Call(launch_655, V.Undef);
}
}
if (SEqS(GetC(st_648, "phase", ref _ic2089[716]), "fly")) {
Tup p_2094 = default;
OpSetC(st_648, "s", 0, ((V)((ToNum(GetC(st_648, "vs", ref _ic2089[717])) * ToNum(dt_2084)))), ref _ic2089[718]);
OpSetC(st_648, "vh", 1, ((V)((GF_51 * ToNum(dt_2084)))), ref _ic2089[719]);
OpSetC(st_648, "h", 0, ((V)((ToNum(GetC(st_648, "vh", ref _ic2089[720])) * ToNum(dt_2084)))), ref _ic2089[721]);
p_2094 = CallT(scr_649, V.Undef, GetC(st_648, "s", ref _ic2089[722]), GetC(st_648, "l", ref _ic2089[723]), GetC(st_648, "h", ref _ic2089[724]));
if (((LtN(p_2094.Get(1), (-90D)) || ((ToNum(t_2085) - ToNum(GetC(st_648, "tf", ref _ic2089[725]))) > 1300D)) && !(Truthy(GetC(st_648, "tr", ref _ic2089[726]))))) {
Call(transition_656, V.Undef);
}
}
fast_2088 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_648, "v", ref _ic2089[727])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_648, "phase", ref _ic2089[728]), "ready")) {
E_2087 = Lit(ref _sh[108], _ln[108], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_2085) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_2085) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_2085) / 180D))))));
} else {
if ((SEqS(GetC(st_648, "phase", ref _ic2089[729]), "ride") || SEqS(GetC(st_648, "phase", ref _ic2089[730]), "ramp"))) {
V sw_2095 = default;
sw_2095 = (GetC(st_648, "steer", ref _ic2089[731]) is var _t2096 && Truthy(_t2096) ? _t2096 : ((V)(0D)));
E_2087 = Lit(ref _sh[109], _ln[109], ((V)(1D)), ((V)(((60D + (ToNum(sw_2095) * 25D)) + (ToNum(fast_2088) * 70D)))), ((V)(((60D - (ToNum(sw_2095) * 25D)) + (ToNum(fast_2088) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_648, "v", ref _ic2089[732])) - VB_39) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_2088) * 0.5)))), ((V)((ToNum(fast_2088) * 0.35))), ((V)((((-ToNum(sw_2095)) * 9D) + ((FdLibm.Sin((ToNum(t_2085) / 37D)) * ToNum(fast_2088)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_648, "s", ref _ic2089[733]), SD0_54)) {
Object_assign(E_2087, Lit(ref _sh[110], _ln[110], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_2085) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_2085) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_2085) / 90D)))))));
}
if ((GtN(GetC(st_648, "boostT", ref _ic2089[734]), 0D) || GtN(GetC(st_648, "ha", ref _ic2089[735]), 4D))) {
Object_assign(E_2087, Lit(ref _sh[111], _ln[111], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_648, "stun", ref _ic2089[736]), 0D)) {
double u_2097 = 0;
u_2097 = (ToNum(GetC(st_648, "stun", ref _ic2089[737])) / 0.6);
Object_assign(E_2087, Lit(ref _sh[112], _ln[112], ((V)(((FdLibm.Sin((ToNum(t_2085) / 40D)) * 12D) * u_2097))), ((V)((0.1 * u_2097))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_648, "mud", ref _ic2089[738]), 0D)) {
Object_assign(E_2087, Lit(ref _sh[113], _ln[113], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_648, "phase", ref _ic2089[739]), "fly")) {
E_2087 = (GeN(GetC(st_648, "lipV", ref _ic2089[740]), 75D) ? Lit(ref _sh[114], _ln[114], ((V)(1D)), ((V)(12D)), ((V)(12D)), ((V)(0.6)), ((V)(1D)), ((V)(1D)), ((V)(0.08)), ((V)(0.4))) : Lit(ref _sh[115], _ln[115], ((V)(0.6)), ((V)(165D)), ((V)(165D)), ((V)(0.9)), ((V)(1D)), ((V)(1D)), ((V)((-0.5))), ((V)(2D)), ((V)(2D))));
}
}
}
if (SEqS(GetC(st_648, "phase", ref _ic2089[741]), "pool")) {
InvokeC(pool_647, "update", ref _mc2093[276], dt_2084, t_2085);
return default;
}
InvokeC(me_641, "pose", ref _mc2093[277], E_2087);
SetC(st_648, "yaw", Call(lerp_19, V.Undef, GetC(st_648, "yaw", ref _ic2089[742]), ((V)((58D + (SEqS(GetC(st_648, "phase", ref _ic2089[744]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_648, "steer", ref _ic2089[743]) is var _t2098 && Truthy(_t2098) ? _t2098 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 16D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_2084)) * 6D)))))), ref _ic2089[745]);
InvokeC(me_641, "yaw", ref _mc2093[278], GetC(st_648, "yaw", ref _ic2089[746]));
Call(camera_658, V.Undef, dt_2084, t_2085);
Call(place_659, V.Undef, t_2085, dt_2084);
Call(hud__660, V.Undef, dt_2084, t_2085);
Call(windSet_639, V.Undef, GetC(st_648, "v", ref _ic2089[747]), ((SEqS(GetC(st_648, "phase", ref _ic2089[748]), "ride") || SEqS(GetC(st_648, "phase", ref _ic2089[749]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
Call(reset_650, V.Undef);
Call(camera_658, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_659, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__660, V.Undef, ((V)(0D)), ((V)(0D)));
return api_652;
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
