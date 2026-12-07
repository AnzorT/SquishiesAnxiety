// yg-slide.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_yg_slide_js
    {

        // rad (yg-slide.js:27), called directly
        static double H110(double d_108) { return ((d_108 * System.Math.PI) / 180D); }
        // Lp (yg-slide.js:144), called directly
        static double H828(double px_829) { return (px_829 / 52D); }
        // eo (yg-slide.js:663), called directly
        static double H2232(double x_2165) { return (1D - ((1D - x_2165) * (1D - x_2165))); }
        // SMf (yg-slide.js:117), called directly
        static double H3247(double x_3188) { x_3188 = Max(0D, Min(1D, x_3188)); return ((x_3188 * x_3188) * (3D - (2D * x_3188))); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(1314);
_mc = NewMC(497);
_sh = new Shape[190];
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
new string[] { "bands", "top", "face", "side", "under", "ol", "rim", "seam", "shine", "deck", "post", "postD", "lane", "arrow", "boost", "hit", "steer" },
new string[] { "bands", "top", "face", "side", "under", "ol", "rim", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "bands", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "planks", "top", "face", "side", "seam", "shine", "deck", "post", "postD", "boost", "hit", "steer" },
new string[] { "orange", "rainbow", "gold", "wood" },
new string[] { "rock", "gnome", "hay", "log", "bucket", "sand", "leaves", "mud", "slick", "gold", "ramp" },
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "id", "label" },
new string[] { "transform" },
new string[] { "el", "d", "fr" },
new string[] { "transform" },
new string[] { "el" },
new string[] { "g", "gn", "gl", "gc", "gcf", "st" },
new string[] { "rock", "gnome", "hay" },
new string[] { "t", "s", "l", "hit" },
new string[] { "transform" },
new string[] { "c", "f", "g", "src" },
new string[] { "cls", "style" },
new string[] { "cls", "style" },
new string[] { "col", "v" },
new string[] { "lane", "lv", "phase", "s", "l", "tgt", "h", "ha", "vh", "v", "top", "lc", "sc", "stun", "boostT", "punch", "mud", "boosts", "bonks", "shake", "toldPool", "k", "fan" },
new string[] { "v", "spread" },
new string[] { "col", "v" },
new string[] { "v", "col" },
new string[] { "v" },
new string[] { "yaw" },
new string[] { "c", "key" },
new string[] { "e", "x", "y", "spd" },
new string[] { "bw", "top" },
new string[] { "on", "t0", "x", "y", "vx", "vy" },
new string[] { "body", "bot", "top", "botIn", "topIn" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "st", "by", "t0", "from", "to", "x", "y", "vx", "vy", "gy" },
new string[] { "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "opacity" },
new string[] { "e", "t0", "x", "y" },
new string[] { "t0", "x", "y" },
new string[] { "v", "spread", "life", "g" },
new string[] { "sit", "hap", "smile", "open", "armL", "armR", "lean", "sq", "lx", "ly" },
new string[] { "hap", "smile", "open", "lift", "sq", "armL", "armR", "lx", "ly" },
new string[] { "hap", "smile", "open", "blush", "lx", "ly", "sit", "lift", "armL", "armR" },
new string[] { "wide", "open", "frown", "lx", "ly", "sit", "armL", "armR", "sq", "htilt", "lean" },
new string[] { "wide", "open", "frown", "teary", "bristle", "lx", "ly", "sit", "armL", "armR", "lift", "sq", "htilt", "earL", "earR" },
new string[] { "E", "dx", "dy", "rot", "w" },
new string[] { "opacity" },
new string[] { "g", "x", "y", "t0" },
new string[] { "footL", "footR" },
new string[] { "wet", "wide", "open", "armL", "armR" },
new string[] { "wet", "wide", "open", "armL", "armR" },
new string[] { "wet", "sq", "puff", "sqz", "open", "armL", "armR", "footL", "footR" },
new string[] { "wet", "sq", "puff", "sqz", "open", "armL", "armR" },
new string[] { "wet", "sq", "hap", "smile", "open", "armL", "armR" },
new string[] { "wet", "hap", "smile", "open", "blush", "sq", "armL", "armR" },
new string[] { "viewBox", "preserveAspectRatio", "style" },
new string[] { "c", "fr", "x0", "y0", "xE", "sd", "say", "sayAt" },
new string[] { "c", "fr", "x0", "y0", "xE", "sd", "say", "sayAt" },
new string[] { "v", "spread", "life", "g", "k" },
new string[] { "v", "spread", "life", "g", "col", "k" },
new string[] { "transform" },
new string[] { "transform" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "id" },
new string[] { "x", "y", "width", "height" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity", "class" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in" },
new string[] { "x", "y", "side", "in", "ri" },
new string[] { "x", "y", "side", "in", "ri" },
new string[] { "size", "wet", "hitAt", "knock", "rot", "dx", "dy", "dripT" },
new string[] { "ring", "drop", "sheets", "spills" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "cx", "cy", "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "d0", "e" },
new string[] { "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "e", "t0" },
new string[] { "rx", "ry", "fill", "stroke", "stroke-width", "opacity" },
new string[] { "e", "t0" },
new string[] { "style" },
new string[] { "g", "on" },
new string[] { "on", "x", "y", "vx", "vy", "ly", "ns" },
new string[] { "t0", "x", "y" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin", "opacity" },
new string[] { "b", "f", "hl" },
new string[] { "t0", "H", "R", "n", "out", "on" },
new string[] { "t0", "H", "R", "n", "out", "on", "sp" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform", "transform-origin" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "e", "pd", "dl" },
new string[] { "cx", "cy", "rx", "ry", "fill", "opacity" },
new string[] { "d", "fill", "stroke", "stroke-width", "opacity", "transform" },
new string[] { "style" },
new string[] { "fill" },
new string[] { "clip-path" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin", "opacity" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "e", "x", "y", "vx" },
new string[] { "r", "fill", "fill-opacity", "stroke", "stroke-width" },
new string[] { "e", "x", "y", "vy", "ph" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "e", "x", "y", "l" },
new string[] { "u", "r", "A" },
new string[] { "u", "w", "L" },
new string[] { "u", "r", "A" },
new string[] { "style" },
new string[] { "g", "x", "t0", "v", "on" },
new string[] { "r", "cy", "fill", "stroke", "stroke-width" },
new string[] { "e", "on" },
new string[] { "opacity" },
new string[] { "g", "tr", "r", "x", "y0", "ta", "v0", "a", "ph", "life" },
new string[] { "x", "y", "bw", "top" },
new string[] { "hap", "smile", "close", "open", "blush", "lift", "sq", "lean", "armL", "armR", "lx" },
new string[] { "sit", "sq", "armL", "armR", "close", "hap" },
new string[] { "sit", "wet" },
new string[] { "sq", "hap", "open", "close", "armL", "armR" },
new string[] { "sq", "open" },
new string[] { "x", "in" },
new string[] { "x", "in" },
new string[] { "v", "dir", "spread", "life", "g", "k" },
new string[] { "close", "open", "ly", "lx" },
new string[] { "lx", "ly", "hap", "smile", "open", "close", "sit", "armL", "armR", "lift", "sq", "lean" },
new string[] { "sit", "wet" },
new string[] { "sq", "spin", "open", "close", "hap", "armL", "armR", "ly" },
new string[] { "sq", "close", "open" },
new string[] { "sq", "open" },
new string[] { "sq", "close", "open", "lean" },
new string[] { "sq", "close", "open", "lean", "htilt" },
new string[] { "wet" },
new string[] { "open", "wide", "close", "armL", "armR", "footL", "footR", "sq" },
new string[] { "close", "open", "cross", "armL", "armR", "footL", "sq" },
new string[] { "open", "armL", "armR", "sq" },
new string[] { "sq", "open", "close", "armL", "armR", "spin", "ly" },
new string[] { "sit", "sq", "spin", "htilt", "close", "open" },
new string[] { "sit", "sq", "close" },
new string[] { "lift", "sq", "hap", "open" },
new string[] { "sq", "hap", "open" },
new string[] { "sq", "close", "open", "lean" },
new string[] { "lift", "sq", "close", "open", "lean", "armL", "armR" },
new string[] { "sub", "delay" },
new string[] { "v", "dir", "spread", "life", "g", "col" },
new string[] { "v", "dir", "spread", "life", "g" },
new string[] { "armL", "armR" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "d", "fill" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "style" },
new string[] { "style" },
new string[] { "rx", "ry", "fill", "opacity" },
new string[] { "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "e", "x", "y", "n", "near" },
new string[] { "x", "y", "width", "height", "fill", "opacity", "pointer-events" },
new string[] { "yaw" },
new string[] { "armL", "armR" },
new string[] { "armL", "armR" },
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
new string[] { "armL", "armR", "smile", "open" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V go_8 = default;
if (_self1.IsNullish) _self1 = GlobalV;
go_8 = Fn((V _arrowThis15, int _argc9, V _a11, V _a12, V _a13, V _a14, V[] _rest10) => {
MC[] _mc3730 = _mc;
IC[] _ic94 = _ic;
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
MC[] _mc93 = _mc;
IC[] _ic92 = _ic;
V st_91 = default;
if (_self84.IsNullish) _self84 = GlobalV;
if (Truthy(InvokeC(GV("document", ref _ic92[0]), "getElementById", ref _mc93[0], ((V)("ygs-css"))))) {
return default;
}
st_91 = InvokeC(GV("document", ref _ic92[1]), "createElement", ref _mc93[1], ((V)("style")));
SetC(st_91, "id", ((V)("ygs-css")), ref _ic92[2]);
SetC(st_91, "textContent", ((V)(JsStrBuf.Begin().S(".ygs-spin{animation:ygsSpin 1.1s linear infinite;}@keyframes ygsSpin{to{transform:rotate(360deg);}}").S(".ygs-spr{animation:ygsSpr .6s linear infinite;}@keyframes ygsSpr{to{stroke-dashoffset:-30;}}").S(".ygs-bob{animation:ygsBob 1.8s ease-in-out infinite;}@keyframes ygsBob{50%{transform:translateY(-2.5px);}}").S(".ygs-glow{animation:ygsGlow .7s ease-in-out infinite alternate;}@keyframes ygsGlow{to{fill:#fff3b0;}}").S(".ygs-shim{animation:ygsShim 1.2s ease-in-out infinite alternate;}@keyframes ygsShim{to{fill:#b6ecff;}}").S(".ygs-tw{animation:ygsTw .9s ease-in-out infinite alternate;transform-box:fill-box;transform-origin:center;}@keyframes ygsTw{from{opacity:.3;}to{opacity:1;}}").S(".ygs-tip,.ygs-pop{transform-box:fill-box;transform-origin:50% 100%;transition:transform .35s cubic-bezier(.3,1.5,.5,1),opacity .4s;}").S(".ygs-hit .ygs-tip{transform:rotate(78deg) translateY(4px);}.ygs-hit .ygs-pop{transform:scale(1.25,0.35);opacity:0.6;}").End())), ref _ic92[3]);
InvokeC(GetC(GV("document", ref _ic92[4]), "head", ref _ic92[5]), "appendChild", ref _mc93[2], st_91);
return default;
}, 0, "css", false);
YG_16 = GetC(GV("window", ref _ic94[6]), "YardGames", ref _ic94[7]);
if ((!(Truthy(YG_16)) || !(Truthy(GetC(YG_16, "add", ref _ic94[8]))))) {
return Call(GV("setTimeout", ref _ic94[9]), V.Undef, go_8, ((V)(30D)));
}
{ V _t95 = YG_16;
if (_t95.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t95));
{ V _t96 = Get(_t95, "S");
S_17 = _t96; }
{ V _t97 = Get(_t95, "cl");
cl_18 = _t97; }
{ V _t98 = Get(_t95, "lerp");
lerp_19 = _t98; }
{ V _t99 = Get(_t95, "r2");
r2_20 = _t99; }
{ V _t100 = Get(_t95, "SFX");
SFX_21 = _t100; }
{ V _t101 = Get(_t95, "TAU");
TAU_22 = _t101; } }
rad_23 = Fn((V _arrowThis109, int _argc102, V d_108, V _a105, V _a106, V _a107, V[] _rest103) => {
return ((V)(((ToNum(d_108) * System.Math.PI) / 180D)));
}, 1, "", true);
FA_24 = H110(17D);
LA_25 = H110((-40D));
F_26 = new Tup(((V)(FdLibm.Cos(FA_24))), ((V)(FdLibm.Sin(FA_24))));
LV_27 = new Tup(((V)(FdLibm.Cos(LA_25))), ((V)(FdLibm.Sin(LA_25))));
HW_28 = 108D;
Wp_29 = FnTup((V _arrowThis120, int _argc111, V s_117, V l_118, V h_119, V _a116, V[] _rest112) => {
return new Tup(((V)(((ToNum(s_117) * ToNum(F_26.Get(0))) + ((ToNum(l_118) * HW_28) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(s_117) * ToNum(F_26.Get(1))) + ((ToNum(l_118) * HW_28) * ToNum(LV_27.Get(1)))) - ToNum((h_119 is var _t121 && Truthy(_t121) ? _t121 : ((V)(0D))))))));
}, 3, "", true);
P2_30 = Fn((V _arrowThis129, int _argc122, V p_128, V _a125, V _a126, V _a127, V[] _rest123) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_128, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_128, 1))).End()));
}, 1, "", true);
G3_31 = FnTup((V _arrowThis139, int _argc130, V ds_136, V lp_137, V h_138, V _a135, V[] _rest131) => {
return new Tup(((V)(((ToNum(ds_136) * ToNum(F_26.Get(0))) + (ToNum(lp_137) * ToNum(LV_27.Get(0)))))), ((V)((((ToNum(ds_136) * ToNum(F_26.Get(1))) + (ToNum(lp_137) * ToNum(LV_27.Get(1)))) - ToNum((h_138 is var _t140 && Truthy(_t140) ? _t140 : ((V)(0D))))))));
}, 3, "", true);
poly_32 = Fn((V _arrowThis148, int _argc141, V pts_147, V _a144, V _a145, V _a146, V[] _rest142) => {
MC[] _mc149 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_147, "map", ref _mc149[3], P2_30), "join", ref _mc149[4], ((V)("L")))).S("Z").End()));
}, 1, "", true);
quad_33 = Fn((V _arrowThis162, int _argc150, V s0_156, V s1_157, V l0_158, V l1_159, V[] _rest151) => {
V h0_160 = default;
V h1_161 = default;
h0_160 = (_argc150 > 4 ? _rest151[0] : V.Undef);
h1_161 = (_argc150 > 5 ? _rest151[1] : V.Undef);
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, s0_156, l0_158, h0_160), Call(Wp_29, V.Undef, s1_157, l0_158, (h1_161.IsNullish ? h0_160 : h1_161)), Call(Wp_29, V.Undef, s1_157, l1_159, (h1_161.IsNullish ? h0_160 : h1_161)), Call(Wp_29, V.Undef, s0_156, l1_159, h0_160)));
}, 6, "", true);
EL_34 = Call(Fn((V _arrowThis169, int _argc163, V _a165, V _a166, V _a167, V _a168, V[] _rest164) => {
double a_170 = 0;
double b_171 = 0;
double c_172 = 0;
double m_173 = 0;
double d_174 = 0;
a_170 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(0))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(0))));
b_171 = ((ToNum(F_26.Get(0)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(0)) * ToNum(LV_27.Get(1))));
c_172 = ((ToNum(F_26.Get(1)) * ToNum(F_26.Get(1))) + (ToNum(LV_27.Get(1)) * ToNum(LV_27.Get(1))));
m_173 = ((a_170 + c_172) / 2D);
d_174 = System.Math.Sqrt(((((a_170 - c_172) * (a_170 - c_172)) / 4D) + (b_171 * b_171)));
return Lit(ref _sh[0], _ln[0], ((V)(System.Math.Sqrt((m_173 + d_174)))), ((V)(System.Math.Sqrt((m_173 - d_174)))), Call(r2_20, V.Undef, ((V)((((FdLibm.Atan2((2D * b_171), (a_170 - c_172)) / 2D) * 180D) / System.Math.PI)))));
return default;
}, 0, "", true), V.Undef);
gEl_35 = Fn((V _arrowThis185, int _argc175, V x_181, V y_182, V r_183, V a_184, V[] _rest176) => {
IC[] _ic186 = _ic;
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, x_181)).S("\" cy=\"").V(Call(r2_20, V.Undef, y_182)).S("\" rx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_183) * ToNum(GetC(EL_34, "kx", ref _ic186[10]))))))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_183) * ToNum(GetC(EL_34, "ky", ref _ic186[11]))))))).S("\" transform=\"rotate(").V(GetC(EL_34, "rot", ref _ic186[12])).S(" ").V(Call(r2_20, V.Undef, x_181)).S(" ").V(Call(r2_20, V.Undef, y_182)).S(")\" ").V((a_184 is var _t187 && Truthy(_t187) ? _t187 : ((V)("")))).S("/>").End()));
}, 4, "", true);
blob_36 = Fn((V _arrowThis198, int _argc188, V hs_194, V wp_195, V wob_196, V sd_197, V[] _rest189) => {
MC[] _mc205 = _mc;
V pts_199 = default;
JsStrBuf d_200 = null;
pts_199 = Arr();
{
double i_201 = 0;
i_201 = 0D;
while (true) {
if (!((i_201 < 18D))) break;
double t_203 = 0;
double k_204 = 0;
t_203 = ((i_201 / 18D) * ToNum(TAU_22));
k_204 = ((1D + ((ToNum(wob_196) * FdLibm.Sin(ToNum(Add(((V)((t_203 * 3D))), sd_197)))) * 0.6)) + ((ToNum(wob_196) * FdLibm.Sin(((t_203 * 5D) + (ToNum(sd_197) * 2D)))) * 0.4));
PushC(pts_199, ref _mc205[5], Call(G3_31, V.Undef, ((V)(((FdLibm.Cos(t_203) * ToNum(hs_194)) * k_204))), ((V)(((FdLibm.Sin(t_203) * ToNum(wp_195)) * k_204))), ((V)(0D))));
i_201++;
}
}
d_200 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, GetI(pts_199, 0))).End());
{
double i_206 = 0;
i_206 = 0D;
while (true) {
if (!(Lt(((V)(i_206)), GetLen(pts_199)))) break;
V a_208 = default;
V b_209 = default;
V m_210 = default;
a_208 = GetIdx(pts_199, i_206);
b_209 = GetIdx(pts_199, ((i_206 + 1D) % ToNum(GetLen(pts_199))));
m_210 = Arr(((V)((ToNum(Add(GetI(a_208, 0), GetI(b_209, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_208, 1), GetI(b_209, 1))) / 2D))));
d_200.S("Q").V(Call(P2_30, V.Undef, a_208)).S(" ").V(Call(P2_30, V.Undef, m_210));
i_206++;
}
}
return ((V)(string.Concat(d_200.Str, "Z")));
return default;
}, 4, "", true);
rnd_37 = Fn((V _arrowThis218, int _argc211, V sd_217, V _a214, V _a215, V _a216, V[] _rest212) => {
return Fn((V _arrowThis225, int _argc219, V _a221, V _a222, V _a223, V _a224, V[] _rest220) => {
return ((V)((ToNum((sd_217 = ((V)((((ToNum(sd_217) * 9301D) + 49297D) % 233280D))))) / 233280D)));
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
secAt_58 = Fn((V _arrowThis233, int _argc226, V s_232, V _a229, V _a230, V _a231, V[] _rest227) => {
V n_234 = default;
n_234 = ((V)("meadow"));
{
foreach (V _k235 in new JsIter(SECT_57)) {
V a_236 = default;
V b_237 = default;
{ V _t238 = ListOf(_k235);
{ V _t239 = GetIdx(_t238, 0D);
a_236 = _t239; }
{ V _t240 = GetIdx(_t238, 1D);
b_237 = _t240; }
}
if (Ge(s_232, a_236)) {
n_234 = b_237;
}
}
}
return n_234;
return default;
}, 1, "", true);
HT_59 = 700D;
DS1_60 = 8840D;
HS_61 = Fn((V _arrowThis248, int _argc241, V s_247, V _a244, V _a245, V _a246, V[] _rest242) => {
return ((V)((GtN(s_247, RS_47) ? (SH_49 + (RH_48 * Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(s_247) - RS_47) / (LEN_46 - RS_47)))), ((V)(0D)), ((V)(1D)))), 2D))) : (LeN(s_247, SD0_55) ? HT_59 : (GeN(s_247, DS1_60) ? SH_49 : (SH_49 + ((HT_59 - SH_49) * (0.5 + (0.5 * FdLibm.Cos(((System.Math.PI * (ToNum(s_247) - SD0_55)) / (DS1_60 - SD0_55))))))))))));
}, 1, "", true);
TIERS_62 = Arr(Arr(((V)(0D)), ((V)("Splish!")), ((V)("#bfe8ff"))), Arr(((V)(42D)), ((V)("Splash!")), ((V)("#8fe0ff"))), Arr(((V)(60D)), ((V)("Big Splash!")), ((V)("#7ee0d6"))), Arr(((V)(80D)), ((V)("Mega Splash!")), ((V)("#ffe36e"))), Arr(((V)(100D)), ((V)("TIDAL WAVE!")), ((V)("#ff8fc8"))));
tierOf_63 = Fn((V _arrowThis256, int _argc249, V v_255, V _a252, V _a253, V _a254, V[] _rest250) => {
V t_257 = default;
v_255 = ((V)(Round(ToNum(v_255))));
t_257 = GetI(TIERS_62, 0);
{
foreach (V _k258 in new JsIter(TIERS_62)) {
V q_259 = default;
q_259 = _k258;
if (Ge(v_255, GetI(q_259, 0))) {
t_257 = q_259;
}
}
}
return t_257;
return default;
}, 1, "", true);
DEF_64 = Lit(ref _sh[12], _ln[12], Lit(ref _sh[1], _ln[1], ((V)(18D)), ((V)(0.3)), ((V)(26D)), ((V)("hard"))), Lit(ref _sh[2], _ln[2], ((V)(12D)), ((V)(0.24)), ((V)(46D)), ((V)("hard"))), Lit(ref _sh[3], _ln[3], ((V)(20D)), ((V)(0.3)), ((V)(30D)), ((V)("hard"))), Lit(ref _sh[4], _ln[4], ((V)(12D)), ((V)(0.95)), ((V)(18D)), ((V)("hard"))), Lit(ref _sh[5], _ln[5], ((V)(12D)), ((V)(0.2)), ((V)(22D)), ((V)("soft"))), Lit(ref _sh[6], _ln[6], ((V)(18D)), ((V)(0.3)), ((V)(12D)), ((V)("soft"))), Lit(ref _sh[7], _ln[7], ((V)(20D)), ((V)(0.3)), ((V)(10D)), ((V)("soft"))), Lit(ref _sh[8], _ln[8], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("mud")), ((V)(1D))), Lit(ref _sh[9], _ln[9], ((V)(50D)), ((V)(0.3)), ((V)(3D)), ((V)("boost")), ((V)(1D))), Lit(ref _sh[10], _ln[10], ((V)(30D)), ((V)(0.3)), ((V)(3D)), ((V)("gold")), ((V)(1D))), Lit(ref _sh[11], _ln[11], ((V)(26D)), ((V)(0.95)), ((V)(18D)), ((V)("ramp")), ((V)(1D))));
{
foreach (V _k260 in ForInKeys(DEF_64)) {
V k_261 = default;
k_261 = _k260;
if (LtN(GetC(GetK(DEF_64, k_261), "hw", ref _ic94[13]), 0.9)) {
OpSetC(GetK(DEF_64, k_261), "hw", 2, ((V)((80D / HW_28))), ref _ic94[14]);
}
}
}
LOOK_65 = Lit(ref _sh[17], _ln[17], Lit(ref _sh[13], _ln[13], Arr(((V)("#f2783f")), ((V)("#fb8650")), ((V)("#ff935f")), ((V)("#ff9a68")), ((V)("#ff935f")), ((V)("#f9844d"))), ((V)("#ffcf55")), ((V)("#e0612f")), ((V)("#df6232")), ((V)("#b04e27")), ((V)("#8a4424")), ((V)("#fff2c4")), ((V)("#e66a35")), ((V)("#fff1e6")), ((V)("#ffc94a")), ((V)("#d5dade")), ((V)("#7d8690")), ((V)(0.8)), ((V)(0.45)), ((V)(1D)), ((V)(1D)), ((V)(1.05))), Lit(ref _sh[14], _ln[14], Arr(((V)("#f59aa0")), ((V)("#f8b47c")), ((V)("#f6d77c")), ((V)("#a0d58c")), ((V)("#88c4ec")), ((V)("#b5a3e6"))), ((V)("#fffaf1")), ((V)("#ece6f4")), ((V)("#dad2ea")), ((V)("#b8afd2")), ((V)("#7a6a9a")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffffff")), ((V)("#ffc94a")), ((V)("#f4efe6")), ((V)("#9a92b0")), ((V)(1D)), ((V)(1D)), ((V)(1.1))), Lit(ref _sh[15], _ln[15], Arr(((V)("#f6c94a")), ((V)("#fbd96e")), ((V)("#f6c94a")), ((V)("#fbd96e"))), ((V)("#fff2c0")), ((V)("#e8b43a")), ((V)("#cf9a24")), ((V)("#fff6d0")), ((V)("#ffffff")), ((V)("#f3d27a")), ((V)("#f4f6fb")), ((V)("#b9a060")), ((V)(1.12)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[16], _ln[16], Arr(((V)("#d9a066")), ((V)("#cd9358"))), ((V)("#e8b67c")), ((V)("#b47740")), ((V)("#9a6232")), ((V)("#9a6232")), ((V)("#fff2dc")), ((V)("#e2ad74")), ((V)("#a46c3a")), ((V)("#6b4426")), ((V)(1D)), ((V)(0.85)), ((V)(1D))));
ICON_66 = ((V)(string.Concat("<svg viewBox=\"0 0 120 84\" aria-hidden=\"true\"><rect width=\"120\" height=\"84\" fill=\"#79c25c\"/><path d=\"M20 -4L44 -12L124 46L100 54Z\" fill=\"#ffffff\"/><path d=\"M26 -4L44 -10L118 44L100 50Z\" fill=\"#ff7a8a\"/><path d=\"M32 -4L44 -8L112 42L100 46Z\" fill=\"#ffdc5a\"/><path d=\"M38 -4L44 -6L106 40L100 42Z\" fill=\"#5cb8ff\"/>", "<path d=\"M40 30V54M70 52V76M100 54V80\" stroke=\"#ffffff\" stroke-width=\"3\"/><ellipse cx=\"22\" cy=\"70\" rx=\"20\" ry=\"7\" fill=\"#2a86e6\"/><ellipse cx=\"22\" cy=\"66\" rx=\"17\" ry=\"5\" fill=\"#8fe6ff\"/><path d=\"M14 64Q16 50 20 62M22 62Q25 44 28 62\" stroke=\"#ffffff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\"/>", "<circle cx=\"58\" cy=\"18\" r=\"8\" fill=\"#ffe7c8\" stroke=\"#6b4426\" stroke-width=\"2\"/><path d=\"M38 6h-10M40 14h-12M38 22h-9\" stroke=\"#ffffff\" stroke-width=\"2.4\" stroke-linecap=\"round\" opacity=\"0.9\"/></svg>")));
ART_67 = Lit(ref _sh[18], _ln[18], Fn((V _arrowThis268, int _argc262, V _a264, V _a265, V _a266, V _a267, V[] _rest263) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<path d=\"M-24 2C-26 -10 -16 -24 -2 -25C12 -26 24 -16 25 -4C26 2 20 6 0 6C-16 6 -23 5 -24 2Z\" fill=\"#a3a9b2\" stroke=\"#5c6470\" stroke-width=\"2.2\"/><path d=\"M-15 -14C-9 -21 3 -22 9 -18\" stroke=\"#d2d6dc\" stroke-width=\"4.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M5 3C14 1 20 -4 22 -9\" stroke=\"#7e8690\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-20 -2Q-16 -8 -10 -6\" stroke=\"#7fb06a\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\"/>").End()));
}, 0, "rock", true), Fn((V _arrowThis275, int _argc269, V _a271, V _a272, V _a273, V _a274, V[] _rest270) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(14D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-tip\"><ellipse cx=\"-6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><ellipse cx=\"6\" cy=\"-2\" rx=\"6.5\" ry=\"4\" fill=\"#6b4426\"/><path d=\"M-12 -4C-13 -16 -9 -22 0 -22C9 -22 13 -16 12 -4Z\" fill=\"#4f8ee8\" stroke=\"#2c5aa8\" stroke-width=\"1.6\"/><path d=\"M-11.5 -10H11.5\" stroke=\"#6b4426\" stroke-width=\"3\"/><rect x=\"-2.5\" y=\"-12\" width=\"5\" height=\"4\" rx=\"1\" fill=\"#ffd84a\"/>").S("<path d=\"M-9 -26C-13 -16 -6 -7 0 -6C6 -7 13 -16 9 -26Z\" fill=\"#ffffff\" stroke=\"#d8d2c6\" stroke-width=\"1.4\"/><ellipse cy=\"-28\" rx=\"8\" ry=\"6.2\" fill=\"#ffd2b0\"/><circle cy=\"-25.5\" r=\"2.8\" fill=\"#ff9a8a\"/><path d=\"M-4.5 -29h2.4M2.1 -29h2.4\" stroke=\"#4a3a2e\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M-10.5 -31C-9 -39 -4 -49 2 -51C3 -44 8 -37 10.5 -31Z\" fill=\"#ff5e6c\" stroke=\"#b8304a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-10 -31.5H10.5\" stroke=\"#b8304a\" stroke-width=\"2\" stroke-linecap=\"round\"/></g>").End()));
}, 0, "gnome", true), Fn((V _arrowThis282, int _argc276, V _a278, V _a279, V _a280, V _a281, V[] _rest277) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(4D)), ((V)(2D)), ((V)(28D)), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 -26L-12 -34L36 -34L24 -26Z\" fill=\"#fae39a\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M24 -26L36 -34L36 -8L24 0Z\" fill=\"#dcb24e\" stroke=\"#b88a2a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><rect x=\"-24\" y=\"-26\" width=\"48\" height=\"26\" rx=\"4\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/>").S("<path d=\"M-20 -20h12M-4 -18h14M-18 -9h9M2 -7h16M14 -21h7\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M-9 -26V0M9 -26V0M-3 -34L9 -26M15 -34L27 -26\" stroke=\"#b0453a\" stroke-width=\"2.2\"/></g>").End()));
}, 0, "hay", true), Fn((V _arrowThis289, int _argc283, V _a285, V _a286, V _a287, V _a288, V[] _rest284) => {
MC[] _mc292 = _mc;
V a_290 = default;
V b_291 = default;
a_290 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(((-HW_28) * 0.95))), ((V)(9D)));
b_291 = Call(G3_31, V.Undef, ((V)(0D)), ((V)((HW_28 * 0.95))), ((V)(9D)));
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(3D)), ((V)(30D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M").V(Call(P2_30, V.Undef, a_290)).S("L").V(Call(P2_30, V.Undef, b_291)).S("\" stroke=\"#7a4a26\" stroke-width=\"20\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, a_290)).S("L").V(Call(P2_30, V.Undef, b_291)).S("\" stroke=\"#a46c3a\" stroke-width=\"15\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetI(a_290, 0), ((V)(8D))), ((V)((ToNum(GetI(a_290, 1)) - 7D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_291, 0)) - 4D))), ((V)((ToNum(GetI(b_291, 1)) - 6D)))))).S("\" stroke=\"#c48a52\" stroke-width=\"2.4\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Arr(Add(GetI(a_290, 0), ((V)(12D))), Add(GetI(a_290, 1), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_291, 0)) - 10D))), Add(GetI(b_291, 1), ((V)(3D)))))).S("\" stroke=\"#7a4a26\" stroke-width=\"1.8\" stroke-linecap=\"round\" opacity=\"0.7\"/>").S("<ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_290, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_290, 1))).S("\" rx=\"7\" ry=\"9.5\" transform=\"rotate(-24 ").V(InvokeC(Call(P2_30, V.Undef, a_290), "replace", ref _mc292[6], ((V)(" ")), ((V)(" ")))).S(")\" fill=\"#f0c98e\" stroke=\"#7a4a26\" stroke-width=\"2\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, GetI(a_290, 0))).S("\" cy=\"").V(Call(r2_20, V.Undef, GetI(a_290, 1))).S("\" rx=\"3.4\" ry=\"5\" transform=\"rotate(-24 ").V(Call(P2_30, V.Undef, a_290)).S(")\" fill=\"none\" stroke=\"#c49058\" stroke-width=\"1.4\"/>").S("<path d=\"M").V(Call(P2_30, V.Undef, Arr(((V)((ToNum(GetI(b_291, 0)) - 14D))), ((V)((ToNum(GetI(b_291, 1)) - 9D)))))).S("q3 -9 9 -8\" stroke=\"#6fbf55\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/><ellipse cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_291, 0)) - 5D))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(b_291, 1)) - 17D))))).S("\" rx=\"4\" ry=\"2.4\" fill=\"#7fd06a\"/>").End()));
return default;
}, 0, "log", true), Fn((V _arrowThis299, int _argc293, V _a295, V _a296, V _a297, V _a298, V[] _rest294) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(13D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<g class=\"ygs-tip\">").V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(0D)), ((V)(9D)), ((V)("fill=\"#f1d48a\"")))).S("<path d=\"M-10 -20L10 -20L8 0L-8 0Z\" fill=\"#4fc6c0\" stroke=\"#24877f\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/><ellipse cy=\"-20\" rx=\"10\" ry=\"3.4\" fill=\"#2e9e96\" stroke=\"#24877f\" stroke-width=\"1.6\"/><path d=\"M-10 -20Q0 -34 10 -20\" stroke=\"#ff7a8a\" stroke-width=\"2.2\" fill=\"none\"/><path d=\"M-9 -12H9\" stroke=\"#ffffff\" stroke-width=\"2.4\" opacity=\"0.7\"/></g>").End()));
}, 0, "bucket", true), Fn((V _arrowThis306, int _argc300, V _a302, V _a303, V _a304, V _a305, V[] _rest301) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<g class=\"ygs-pop\"><path d=\"M-24 2C-20 -8 -8 -13 0 -13C10 -13 20 -8 24 2Z\" fill=\"#f1d48a\" stroke=\"#c9a456\" stroke-width=\"1.8\"/><path d=\"M-10 -6h3M2 -9h3M10 -3h3M-3 -2h3\" stroke=\"#c9a456\" stroke-width=\"1.6\" stroke-linecap=\"round\"/><path d=\"M6 -10L14 -26\" stroke=\"#ff7a8a\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><path d=\"M12 -30L18 -26L14 -20L9 -24Z\" fill=\"#ffb84a\" stroke=\"#d07a20\" stroke-width=\"1.2\"/></g>").End()));
}, 0, "sand", true), Fn((V _arrowThis313, int _argc307, V _a309, V _a310, V _a311, V _a312, V[] _rest308) => {
MC[] _mc331 = _mc;
JsStrBuf s_314 = null;
s_314 = new JsStrBuf(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(22D)), ((V)("fill=\"#2d4a22\" opacity=\"0.15\"")))).S("<g class=\"ygs-pop\">").End());
InvokeC(Arr(Arr(((V)((-14D))), ((V)((-2D))), ((V)("#ff9a3a")), ((V)(20D))), Arr(((V)((-2D))), ((V)((-6D))), ((V)("#ffcf3a")), ((V)((-30D)))), Arr(((V)(10D)), ((V)((-1D))), ((V)("#e8623a")), ((V)(60D))), Arr(((V)((-6D))), ((V)(2D)), ((V)("#ffb84a")), ((V)(100D))), Arr(((V)(4D)), ((V)((-10D))), ((V)("#d9482a")), ((V)((-70D)))), Arr(((V)(16D)), ((V)((-6D))), ((V)("#ffd84a")), ((V)(10D))), Arr(((V)((-18D))), ((V)((-8D))), ((V)("#e8623a")), ((V)(140D)))), "forEach", ref _mc331[7], Fn((V _arrowThis330, int _argc315, V _a317, V _a318, V _a319, V _a320, V[] _rest316) => {
V x_323 = default;
V y_325 = default;
V c_327 = default;
V r_329 = default;
{ V _t321 = ListOf(_a317);
{ V _t322 = GetIdx(_t321, 0D);
x_323 = _t322; }
{ V _t324 = GetIdx(_t321, 1D);
y_325 = _t324; }
{ V _t326 = GetIdx(_t321, 2D);
c_327 = _t326; }
{ V _t328 = GetIdx(_t321, 3D);
r_329 = _t328; }
}
s_314.S("<path transform=\"translate(").V(x_323).S(" ").V(y_325).S(") rotate(").V(r_329).S(")\" d=\"M-8 0Q-3 -6 4 -5Q9 -2 8 0Q4 5 -3 4Q-7 3 -8 0Z\" fill=\"").V(c_327).S("\" stroke=\"#9a3a1a\" stroke-width=\"1\"/>");
return default;
}, 1, "", true));
return ((V)(string.Concat(s_314.Str, "</g>")));
return default;
}, 0, "leaves", true), Fn((V _arrowThis339, int _argc332, V it_338, V _a335, V _a336, V _a337, V[] _rest333) => {
IC[] _ic340 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "mud", ref _ic340[15]), "hs", ref _ic340[16]), ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic340[17]), "hw", ref _ic340[18])) * HW_28))), ((V)(0.18)), ((V)((ToNum(GetC(it_338, "s", ref _ic340[19])) % 7D))))).S("\" fill=\"#8a5a34\" stroke=\"#6e4426\" stroke-width=\"2\"/><path d=\"").V(Call(blob_36, V.Undef, ((V)((ToNum(GetC(GetC(DEF_64, "mud", ref _ic340[20]), "hs", ref _ic340[21])) * 0.55))), ((V)(((ToNum(GetC(GetC(DEF_64, "mud", ref _ic340[22]), "hw", ref _ic340[23])) * HW_28) * 0.5))), ((V)(0.25)), ((V)((ToNum(GetC(it_338, "s", ref _ic340[24])) % 5D))))).S("\" fill=\"#6e4426\" transform=\"translate(-6 2)\"/>").V(Call(gEl_35, V.Undef, ((V)((-18D))), ((V)((-2D))), ((V)(4D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(14D)), ((V)(4D)), ((V)(3D)), ((V)("fill=\"#a87a4e\"")))).V(Call(gEl_35, V.Undef, ((V)(24D)), ((V)((-8D))), ((V)(2.4)), ((V)("fill=\"#c49a6a\"")))).End()));
}, 1, "mud", true), Fn((V _arrowThis348, int _argc341, V it_347, V _a344, V _a345, V _a346, V[] _rest342) => {
IC[] _ic349 = _ic;
return ((V)(JsStrBuf.Begin().S("<path class=\"ygs-shim\" d=\"").V(Call(blob_36, V.Undef, GetC(GetC(DEF_64, "slick", ref _ic349[25]), "hs", ref _ic349[26]), ((V)((ToNum(GetC(GetC(DEF_64, "slick", ref _ic349[27]), "hw", ref _ic349[28])) * HW_28))), ((V)(0.12)), ((V)((ToNum(GetC(it_347, "s", ref _ic349[29])) % 9D))))).S("\" fill=\"#8fdcff\" stroke=\"#ffffff\" stroke-width=\"2.5\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-6D)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(20D)), ((V)((-10D)))))).S("M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)((-14D))), ((V)(10D))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(30D)), ((V)(6D))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\" opacity=\"0.85\"/>").S("<path class=\"ygs-tw\" d=\"M0 -9C0.9 -3 3 -1 9 0C3 1 0.9 3 0 9C-0.9 3 -3 1 -9 0C-3 -1 -0.9 -3 0 -9Z\" fill=\"#ffffff\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(8D)), ((V)(2D)), ((V)(6D))))).S(")\"/>").End()));
}, 1, "slick", true), Fn((V _arrowThis356, int _argc350, V _a352, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc366 = _mc;
JsStrBuf s_357 = null;
s_357 = new JsStrBuf(JsStrBuf.Begin().S("<path class=\"ygs-glow\" d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-34D))), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)((-24D)))), Call(G3_31, V.Undef, ((V)(34D)), ((V)(24D))), Call(G3_31, V.Undef, ((V)((-34D))), ((V)(24D)))))).S("\" fill=\"#ffe36e\" stroke=\"#d79a22\" stroke-width=\"2.5\" stroke-linejoin=\"round\"/>").End());
InvokeC(Arr(((V)((-18D))), ((V)(0D)), ((V)(18D))), "forEach", ref _mc366[8], Fn((V _arrowThis365, int _argc358, V d_364, V _a361, V _a362, V _a363, V[] _rest359) => {
s_357.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((ToNum(d_364) - 9D))), ((V)((-14D)))), Call(G3_31, V.Undef, Add(d_364, ((V)(5D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_364) - 9D))), ((V)(14D))), Call(G3_31, V.Undef, ((V)((ToNum(d_364) - 3D))), ((V)(14D))), Call(G3_31, V.Undef, Add(d_364, ((V)(11D))), ((V)(0D))), Call(G3_31, V.Undef, ((V)((ToNum(d_364) - 3D))), ((V)((-14D))))))).S("\" fill=\"#ff8a3d\" stroke=\"#ffffff\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/>");
return default;
}, 1, "", true));
return ((V)(s_357.Str));
return default;
}, 0, "gold", true), Fn((V _arrowThis373, int _argc367, V _a369, V _a370, V _a371, V _a372, V[] _rest368) => {
double w_374 = 0;
V top_375 = default;
JsStrBuf s_376 = null;
w_374 = (0.95 * HW_28);
top_375 = Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_374))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_374))), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_374)), ((V)(18D))), Call(G3_31, V.Undef, ((V)((-30D))), ((V)(w_374)), ((V)(0D))));
s_376 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-30D))), ((V)((-w_374))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_374))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_374))), ((V)(18D)))))).S("\" fill=\"#9a6232\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/>").S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_374))), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_374)), ((V)(0D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)(w_374)), ((V)(18D))), Call(G3_31, V.Undef, ((V)(30D)), ((V)((-w_374))), ((V)(18D)))))).S("\" fill=\"#b47740\" stroke=\"#6b4426\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"").V(Call(poly_32, V.Undef, top_375)).S("\" fill=\"#e2ad74\" stroke=\"#6b4426\" stroke-width=\"1.8\" stroke-linejoin=\"round\"/>").End());
{
double i_377 = 0;
i_377 = 1D;
while (true) {
if (!((i_377 < 4D))) break;
double ds_379 = 0;
ds_379 = ((-30D) + (i_377 * 15D));
s_376.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_379)), ((V)((-w_374))), ((V)(((ds_379 + 30D) * 0.3)))))).S("L").V(Call(P2_30, V.Undef, Call(G3_31, V.Undef, ((V)(ds_379)), ((V)(w_374)), ((V)(((ds_379 + 30D) * 0.3)))))).S("\" stroke=\"#b47740\" stroke-width=\"1.4\"/>");
i_377++;
}
}
return ((V)(JsStrBuf.Begin().S(s_376.Str).S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(G3_31, V.Undef, ((V)((-8D))), ((V)((-10D))), ((V)(6.6))), Call(G3_31, V.Undef, ((V)(8D)), ((V)(0D)), ((V)(11.4))), Call(G3_31, V.Undef, ((V)((-8D))), ((V)(10D)), ((V)(6.6)))))).S("\" fill=\"#ffd84a\" stroke=\"#ffffff\" stroke-width=\"1.2\"/>").End()));
return default;
}, 0, "ramp", true));
tree_68 = Fn((V _arrowThis389, int _argc380, V k_386, V c1_387, V c2_388, V _a385, V[] _rest381) => {
MC[] _mc404 = _mc;
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((30D * ToNum(k_386)))), ((V)("fill=\"#2d4a22\" opacity=\"0.22\"")))).S("<rect x=\"").V(Call(r2_20, V.Undef, ((V)(((-5D) * ToNum(k_386)))))).S("\" y=\"").V(Call(r2_20, V.Undef, ((V)(((-38D) * ToNum(k_386)))))).S("\" width=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_386)))))).S("\" height=\"").V(Call(r2_20, V.Undef, ((V)((40D * ToNum(k_386)))))).S("\" rx=\"3\" fill=\"#8a5a34\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-17D))), ((V)((-48D))), ((V)(21D))), Arr(((V)(15D)), ((V)((-50D))), ((V)(23D))), Arr(((V)(0D)), ((V)((-70D))), ((V)(25D))), Arr(((V)((-4D))), ((V)((-46D))), ((V)(18D)))), "map", ref _mc404[9], Fn((V _arrowThis403, int _argc390, V _a392, V _a393, V _a394, V _a395, V[] _rest391) => {
V x_398 = default;
V y_400 = default;
V r_402 = default;
{ V _t396 = ListOf(_a392);
{ V _t397 = GetIdx(_t396, 0D);
x_398 = _t397; }
{ V _t399 = GetIdx(_t396, 1D);
y_400 = _t399; }
{ V _t401 = GetIdx(_t396, 2D);
r_402 = _t401; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_398) * ToNum(k_386)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_400) * ToNum(k_386)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_402) * ToNum(k_386)))))).S("\" fill=\"").V(c1_387).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc404[10], ((V)("")))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-7D) * ToNum(k_386)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-76D) * ToNum(k_386)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((10D * ToNum(k_386)))))).S("\" fill=\"").V(c2_388).S("\" opacity=\"0.9\"/><circle cx=\"").V(Call(r2_20, V.Undef, ((V)((12D * ToNum(k_386)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-56D) * ToNum(k_386)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((7D * ToNum(k_386)))))).S("\" fill=\"").V(c2_388).S("\" opacity=\"0.7\"/>").End()));
}, 3, "", true);
bush_69 = Fn((V _arrowThis413, int _argc405, V k_411, V c_412, V _a409, V _a410, V[] _rest406) => {
MC[] _mc428 = _mc;
return ((V)(JsStrBuf.Begin().V(Add(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)((20D * ToNum(k_411)))), ((V)("fill=\"#2d4a22\" opacity=\"0.2\""))), InvokeC(InvokeC(Arr(Arr(((V)((-11D))), ((V)((-9D))), ((V)(11D))), Arr(((V)(9D)), ((V)((-10D))), ((V)(12D))), Arr(((V)(0D)), ((V)((-18D))), ((V)(13D)))), "map", ref _mc428[11], Fn((V _arrowThis427, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
V x_422 = default;
V y_424 = default;
V r_426 = default;
{ V _t420 = ListOf(_a416);
{ V _t421 = GetIdx(_t420, 0D);
x_422 = _t421; }
{ V _t423 = GetIdx(_t420, 1D);
y_424 = _t423; }
{ V _t425 = GetIdx(_t420, 2D);
r_426 = _t425; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_422) * ToNum(k_411)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_424) * ToNum(k_411)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(r_426) * ToNum(k_411)))))).S("\" fill=\"#57a854\"/>").End()));
}, 1, "", true)), "join", ref _mc428[12], ((V)(""))))).S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(((-3D) * ToNum(k_411)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-22D) * ToNum(k_411)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((5D * ToNum(k_411)))))).S("\" fill=\"#7cc46a\"/>").V((Truthy(c_412) ? InvokeC(InvokeC(Arr(Arr(((V)((-8D))), ((V)((-14D)))), Arr(((V)(8D)), ((V)((-18D)))), Arr(((V)(2D)), ((V)((-8D))))), "map", ref _mc428[13], Fn((V _arrowThis440, int _argc429, V _a431, V _a432, V _a433, V _a434, V[] _rest430) => {
V x_437 = default;
V y_439 = default;
{ V _t435 = ListOf(_a431);
{ V _t436 = GetIdx(_t435, 0D);
x_437 = _t436; }
{ V _t438 = GetIdx(_t435, 1D);
y_439 = _t438; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(x_437) * ToNum(k_411)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((ToNum(y_439) * ToNum(k_411)))))).S("\" r=\"").V(Call(r2_20, V.Undef, ((V)((2.6 * ToNum(k_411)))))).S("\" fill=\"").V(c_412).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc428[14], ((V)(""))) : ((V)("")))).End()));
}, 2, "", true);
flowers_70 = Fn((V _arrowThis448, int _argc441, V sd_447, V _a444, V _a445, V _a446, V[] _rest442) => {
V R_449 = default;
JsStrBuf s_450 = null;
R_449 = Call(rnd_37, V.Undef, sd_447);
s_450 = JsStrBuf.Local("");
{
double i_451 = 0;
i_451 = 0D;
while (true) {
if (!((i_451 < 5D))) break;
double x_453 = 0;
double y_454 = 0;
double h_455 = 0;
V c_456 = default;
x_453 = ((ToNum(Call(R_449, V.Undef)) - 0.5) * 30D);
y_454 = ((ToNum(Call(R_449, V.Undef)) - 0.5) * 10D);
h_455 = (8D + (ToNum(Call(R_449, V.Undef)) * 8D));
c_456 = GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (i_451 % 5D));
s_450.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(x_453)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_454)))).S("V").V(Call(r2_20, V.Undef, ((V)((y_454 - h_455))))).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/>");
{
double j_457 = 0;
j_457 = 0D;
while (true) {
if (!((j_457 < 5D))) break;
s_450.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)((x_453 + (FdLibm.Cos((j_457 * 1.2566)) * 2.8)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((y_454 - h_455) + (FdLibm.Sin((j_457 * 1.2566)) * 2.8)))))).S("\" r=\"2.2\" fill=\"").V(c_456).S("\"/>");
j_457++;
}
}
s_450.S("<circle cx=\"").V(Call(r2_20, V.Undef, ((V)(x_453)))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)((y_454 - h_455))))).S("\" r=\"1.5\" fill=\"#ffb84a\"/>");
i_451++;
}
}
return ((V)(s_450.Str));
return default;
}, 1, "", true);
pinwheel_71 = Fn((V _arrowThis466, int _argc459, V c_465, V _a462, V _a463, V _a464, V[] _rest460) => {
MC[] _mc476 = _mc;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-40\" stroke=\"#e8e0d4\" stroke-width=\"2.6\" stroke-linecap=\"round\"/><g transform=\"translate(0 -40)\"><g class=\"ygs-spin\">").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc476[15], Fn((V _arrowThis475, int _argc467, V a_473, V i_474, V _a471, V _a472, V[] _rest468) => {
return ((V)(JsStrBuf.Begin().S("<path transform=\"rotate(").V(a_473).S(")\" d=\"M0 0L0 -12L9 -9Z\" fill=\"").V(GetK(Arr(c_465, ((V)("#ffffff")), c_465, ((V)("#ffd84a"))), i_474)).S("\" stroke=\"#4a3a2e\" stroke-width=\"0.8\"/>").End()));
}, 2, "", true)), "join", ref _mc476[16], ((V)("")))).S("</g><circle r=\"1.8\" fill=\"#ffd84a\"/></g>").End()));
}, 1, "", true);
sprinkler_72 = Fn((V _arrowThis483, int _argc477, V _a479, V _a480, V _a481, V _a482, V[] _rest478) => {
return ((V)("<ellipse cy=\"1\" rx=\"8\" ry=\"3\" fill=\"#2d4a22\" opacity=\"0.25\"/><path d=\"M-3 0V-10H3V0Z\" fill=\"#9aa0a8\"/><circle cy=\"-11\" r=\"3.4\" fill=\"#5cb8ff\"/><path class=\"ygs-spr\" d=\"M0 -12Q-26 -60 -58 -14\" stroke=\"#bfe8ff\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"6 9\"/><path class=\"ygs-spr\" d=\"M0 -12Q22 -52 50 -18\" stroke=\"#dff4ff\" stroke-width=\"2.6\" fill=\"none\" stroke-linecap=\"round\" stroke-dasharray=\"5 10\"/>"));
}, 0, "", true);
birdhouse_73 = Fn((V _arrowThis490, int _argc484, V _a486, V _a487, V _a488, V _a489, V[] _rest485) => {
return ((V)("<path d=\"M0 0V-46\" stroke=\"#a46c3a\" stroke-width=\"4\"/><path d=\"M-10 -46V-62H10V-46Z\" fill=\"#ffb0a0\" stroke=\"#b05a4a\" stroke-width=\"1.4\"/><path d=\"M-13 -60L0 -72L13 -60Z\" fill=\"#7a5ad0\" stroke=\"#4a2e8a\" stroke-width=\"1.4\" stroke-linejoin=\"round\"/><circle cy=\"-54\" r=\"3\" fill=\"#5a3a2a\"/>"));
}, 0, "", true);
shed_74 = Fn((V _arrowThis497, int _argc491, V _a493, V _a494, V _a495, V _a496, V[] _rest492) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(46D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-34 0V-38H22V0Z\" fill=\"#ffd2a0\" stroke=\"#b07a46\" stroke-width=\"2\"/><path d=\"M22 0V-38L40 -48V-10Z\" fill=\"#e8b67c\" stroke=\"#b07a46\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M-40 -36L-6 -62L28 -36Z\" fill=\"#e06a5a\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/><path d=\"M28 -36L-6 -62L12 -72L46 -46Z\" fill=\"#c85848\" stroke=\"#9a3a2e\" stroke-width=\"2\" stroke-linejoin=\"round\"/>").S("<rect x=\"-14\" y=\"-26\" width=\"14\" height=\"26\" rx=\"2\" fill=\"#a46c3a\"/><rect x=\"4\" y=\"-30\" width=\"12\" height=\"10\" rx=\"2\" fill=\"#bfe8ff\" stroke=\"#ffffff\" stroke-width=\"2\"/>").End()));
}, 0, "", true);
haystack_75 = Fn((V _arrowThis504, int _argc498, V _a500, V _a501, V _a502, V _a503, V[] _rest499) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(2D)), ((V)(26D)), ((V)("fill=\"#2d4a22\" opacity=\"0.2\"")))).S("<path d=\"M-26 0C-26 -22 -12 -40 0 -40C12 -40 26 -22 26 0Z\" fill=\"#f2cf6a\" stroke=\"#b88a2a\" stroke-width=\"1.8\"/><path d=\"M-14 -10l6 -12M2 -6l3 -16M14 -12l-4 -10M-4 -26l2 -8\" stroke=\"#c99a36\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").End()));
}, 0, "", true);
sunflower_76 = Fn((V _arrowThis511, int _argc505, V _a507, V _a508, V _a509, V _a510, V[] _rest506) => {
MC[] _mc522 = _mc;
IC[] _ic521 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-48\" stroke=\"#4f9a3e\" stroke-width=\"2.6\"/><path d=\"M0 -20Q8 -26 12 -20Q6 -16 0 -20Z\" fill=\"#57a854\"/>").V(InvokeC(InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic521[30]), V.Undef, ((V)(10D)))).V, "map", ref _mc522[17], Fn((V _arrowThis520, int _argc512, V __518, V i_519, V _a516, V _a517, V[] _rest513) => {
return ((V)(JsStrBuf.Begin().S("<ellipse transform=\"translate(0 -52) rotate(").N((ToNum(i_519) * 36D)).S(")\" cy=\"-8\" rx=\"3.4\" ry=\"6\" fill=\"#ffd84a\"/>").End()));
}, 2, "", true)), "join", ref _mc522[18], ((V)("")))).S("<circle cy=\"-52\" r=\"6\" fill=\"#8a5a34\"/>").End()));
}, 0, "", true);
lounger_77 = Fn((V _arrowThis529, int _argc523, V _a525, V _a526, V _a527, V _a528, V[] _rest524) => {
return ((V)(JsStrBuf.Begin().V(Call(gEl_35, V.Undef, ((V)(10D)), ((V)(4D)), ((V)(34D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<path d=\"M-28 0V-8M28 0V-8M-28 -8H14L30 -30\" stroke=\"#e8e0d4\" stroke-width=\"3\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-26 -12H14L28 -32\" stroke=\"#5cb8ff\" stroke-width=\"7\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-20 -12H8\" stroke=\"#ffffff\" stroke-width=\"2\" stroke-dasharray=\"4 4\"/>").End()));
}, 0, "", true);
umbrella_78 = Fn((V _arrowThis536, int _argc530, V _a532, V _a533, V _a534, V _a535, V[] _rest531) => {
return ((V)("<path d=\"M0 0V-70\" stroke=\"#e8e0d4\" stroke-width=\"3\"/><path d=\"M-40 -62Q0 -96 40 -62Q30 -66 20 -62Q10 -66 0 -62Q-10 -66 -20 -62Q-30 -66 -40 -62Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.6\" stroke-linejoin=\"round\"/><path d=\"M-20 -62Q-12 -84 0 -88M20 -62Q12 -84 0 -88\" stroke=\"#ffffff\" stroke-width=\"5\" fill=\"none\" opacity=\"0.85\"/>"));
}, 0, "", true);
ball_79 = Fn((V _arrowThis543, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(11D)), ((V)("fill=\"#2d4a22\" opacity=\"0.18\"")))).S("<circle cy=\"-11\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.4\"/><path d=\"M0 -22A11 11 0 0 1 11 -11L0 -11Z\" fill=\"#ff7a8a\"/><path d=\"M0 0A11 11 0 0 1 -11 -11L0 -11Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -11A11 11 0 0 1 0 -22L0 -11Z\" fill=\"#ffd84a\"/><circle cx=\"-4\" cy=\"-15\" r=\"3\" fill=\"#ffffff\" opacity=\"0.7\"/></g>").End()));
}, 0, "", true);
donut_80 = Fn((V _arrowThis550, int _argc544, V _a546, V _a547, V _a548, V _a549, V[] _rest545) => {
return ((V)(JsStrBuf.Begin().S("<g class=\"ygs-bob\">").V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(26D)), ((V)("fill=\"#ff8fc8\" stroke=\"#d05a98\" stroke-width=\"2\"")))).V(Call(gEl_35, V.Undef, ((V)(0D)), ((V)((-1D))), ((V)(11D)), ((V)("fill=\"#4fb4ec\"")))).V(Call(gEl_35, V.Undef, ((V)((-6D))), ((V)((-6D))), ((V)(8D)), ((V)("fill=\"#ffffff\" opacity=\"0.4\"")))).S("</g>").End()));
}, 0, "", true);
fence_81 = Fn((V _arrowThis558, int _argc551, V len_557, V _a554, V _a555, V _a556, V[] _rest552) => {
V s_559 = default;
V a_560 = default;
V b_561 = default;
V a2_562 = default;
V b2_563 = default;
s_559 = Call(gEl_35, V.Undef, ((V)((ToNum(len_557) / 2D))), ((V)(3D)), ((V)((ToNum(len_557) * 0.42))), ((V)("fill=\"#2d4a22\" opacity=\"0.12\"")));
a_560 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(9D)));
b_561 = Call(G3_31, V.Undef, len_557, ((V)(0D)), ((V)(9D)));
a2_562 = Call(G3_31, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(18D)));
b2_563 = Call(G3_31, V.Undef, len_557, ((V)(0D)), ((V)(18D)));
s_559 = ((V)(JsStrBuf.Begin().V(s_559).S("<path d=\"M").V(Call(P2_30, V.Undef, a_560)).S("L").V(Call(P2_30, V.Undef, b_561)).S("M").V(Call(P2_30, V.Undef, a2_562)).S("L").V(Call(P2_30, V.Undef, b2_563)).S("\" stroke=\"#e8dccb\" stroke-width=\"4\" stroke-linecap=\"round\"/>").End()));
{
double d_564 = 0;
d_564 = 0D;
while (true) {
if (!(Le(((V)(d_564)), len_557))) break;
Tup q_566 = default;
q_566 = CallT(G3_31, V.Undef, ((V)(d_564)), ((V)(0D)), ((V)(0D)));
s_559 = ((V)(JsStrBuf.Begin().V(s_559).S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(q_566.Get(0)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, q_566.Get(1))).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(q_566.Get(1)) - 22D))))).S("L").V(Call(r2_20, V.Undef, q_566.Get(0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_566.Get(1)) - 26D))))).S("L").V(Call(r2_20, V.Undef, Add(q_566.Get(0), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(q_566.Get(1)) - 22D))))).S("V").V(Call(r2_20, V.Undef, q_566.Get(1))).S("Z\" fill=\"#fffaf2\" stroke=\"#d8c9b0\" stroke-width=\"1\"/>").End()));
d_564 = (d_564 + 14D);
}
}
return s_559;
return default;
}, 1, "", true);
bed_82 = Fn((V _arrowThis574, int _argc567, V sd_573, V _a570, V _a571, V _a572, V[] _rest568) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(46D)), ((V)(22D)), ((V)(0.12)), sd_573)).S("\" fill=\"#a8754a\" stroke=\"#8a5a34\" stroke-width=\"2\"/>").V(Call(flowers_70, V.Undef, sd_573)).End()));
}, 1, "", true);
InvokeC(YG_16, "add", ref _mc3730[496], NewObj(12).Put("id", ((V)("slide"))).Put("land", (true ? V.True : V.False)).Put("name", ((V)("Slide & Splash"))).Put("item", ((V)("Slides"))).Put("color", ((V)("#3fd0c0"))).Put("icon", ICON_66).Put("stars", Arr(((V)(550D)), ((V)(750D)), ((V)(950D)))).Put("coinK", ((V)(0.08))).Put("hint", ((V)("Drag up or down to switch sides \u00b7 grab splash slicks + gold arrows \u00b7 dodge the rest"))).Put("how", Arr(((V)("Slide down the big backyard slide: tap the arrow buttons on the left and right (or swipe, or use the arrow keys) to change lanes.")), ((V)("Splash slicks and gold arrows speed you up. Buckets, sand, leaves and mud slow you down. Wooden bumps hop you over logs.")), ((V)("At the end you fly off into the kiddie pool: the faster you go, the bigger the splash - your friends get soaked!")))).Put("options", Arr(Lit(ref _sh[19], _ln[19], ((V)("orange")), ((V)("Orange"))), Lit(ref _sh[20], _ln[20], ((V)("rainbow")), ((V)("Rainbow"))), Lit(ref _sh[21], _ln[21], ((V)("gold")), ((V)("Gold"))), Lit(ref _sh[22], _ln[22], ((V)("wood")), ((V)("Wooden"))))).Put("make", Fn((V _self575, int _argc576, V ctx_582, V _a579, V _a580, V _a581, V[] _rest577) => {
MC[] _mc3496 = _mc;
IC[] _ic3164 = _ic;
V bg_583 = default;
V fg_584 = default;
V W_585 = default;
V H_586 = default;
V look_587 = default;
V slideBg_588 = default;
V wL_589 = default;
V gMow_590 = default;
V gLawn_591 = default;
V gLawnFar_592 = default;
V skyR_593 = default;
V wB_594 = default;
V gCloud_595 = default;
V gStart_596 = default;
V gGround_597 = default;
V gEnd_598 = default;
V gDecal_599 = default;
V gShadow_600 = default;
V gBack_601 = default;
V scB_602 = default;
V wF_603 = default;
V gStartF_604 = default;
V gNear_605 = default;
V gEndF_606 = default;
V gFront_607 = default;
V gLawnNear_608 = default;
V gCloudF_609 = default;
V scF_610 = default;
V speedL_611 = default;
V hud_612 = default;
V meSh_613 = default;
V stands_614 = default;
V riderD_615 = default;
V sortIn_616 = default;
V addStand_617 = default;
V dropStand_618 = default;
V chunks_619 = default;
V Lp_620 = default;
V post_621 = default;
V spans_622 = default;
V qh_623 = default;
V strip_624 = default;
V surface_625 = default;
Tup SHL_626 = default;
V edge2_627 = default;
V shadow_628 = default;
V farWall_629 = default;
V nearSide_630 = default;
V addGround_631 = default;
V ins_632 = default;
V cloud_633 = default;
V buildChunk_634 = default;
V dropChunk_635 = default;
V ensure_636 = default;
V buildStatic_637 = default;
V items_638 = default;
double nextI_639 = 0;
V alive_640 = default;
V gen_641 = default;
V spawn_642 = default;
V despawn_643 = default;
V feed_644 = default;
double NLINES_645 = 0;
V lines_646 = default;
V flash_647 = default;
V AU_648 = default;
V windOn_649 = default;
V windSet_650 = default;
V windOff_651 = default;
V me_652 = default;
Tup C0_653 = default;
Tup C1_654 = default;
double Z0_655 = 0;
V tNow_656 = default;
V friends_657 = default;
V pool_658 = default;
V dive_659 = default;
V WINGED_660 = default;
V HUP_661 = default;
V st_662 = default;
V scr_663 = default;
V pad_664 = default;
V padOn_665 = default;
V lane_666 = default;
V reset_667 = default;
V drag_668 = default;
V api_669 = default;
V botSteer_670 = default;
V hits_671 = default;
V launch_672 = default;
V transition_673 = default;
V AC2_674 = default;
V NOAC_675 = default;
V snd_676 = default;
V beep_677 = default;
V diveScene_678 = default;
V poolScene_679 = default;
V camera_680 = default;
V place_681 = default;
V hud__682 = default;
if (_self575.IsNullish) _self575 = GlobalV;
sortIn_616 = Fn((V _self683, int _argc684, V o_690, V fr_691, V _a688, V _a689, V[] _rest685) => {
MC[] _mc697 = _mc;
IC[] _ic695 = _ic;
V par_692 = default;
V @ref_693 = default;
if (_self683.IsNullish) _self683 = GlobalV;
par_692 = (Truthy(fr_691) ? gFront_607 : gBack_601);
@ref_693 = V.Null;
{
V c_694 = default;
c_694 = GetC(par_692, "firstChild", ref _ic695[31]);
while (true) {
if (!(Truthy(c_694))) break;
if (Gt(GetC(c_694, "_d", ref _ic695[32]), GetC(o_690, "d", ref _ic695[33]))) {
@ref_693 = c_694;
break;
}
c_694 = GetC(c_694, "nextSibling", ref _ic695[34]);
}
}
SetC(GetC(o_690, "el", ref _ic695[36]), "_d", GetC(o_690, "d", ref _ic695[35]), ref _ic695[37]);
InvokeC(par_692, "insertBefore", ref _mc697[19], GetC(o_690, "el", ref _ic695[38]), @ref_693);
SetC(o_690, "fr", fr_691, ref _ic695[39]);
return default;
}, 2, "sortIn", false);
addStand_617 = Fn((V _self698, int _argc699, V html_705, V s_706, V l_707, V h_708, V[] _rest700) => {
MC[] _mc713 = _mc;
IC[] _ic712 = _ic;
V el_709 = default;
V o_710 = default;
if (_self698.IsNullish) _self698 = GlobalV;
el_709 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[23], _ln[23], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_706, l_707, (h_708 is var _t711 && Truthy(_t711) ? _t711 : ((V)(0D)))))).S(")").End()))));
SetC(el_709, "innerHTML", html_705, ref _ic712[40]);
o_710 = Lit(ref _sh[24], _ln[24], el_709, CallT(Wp_29, V.Undef, s_706, l_707, ((V)(0D))).Get(1), V.Null);
PushC(stands_614, ref _mc713[20], o_710);
Call(sortIn_616, V.Undef, o_710, (Gt(GetC(o_710, "d", ref _ic712[41]), riderD_615) ? V.True : V.False));
return o_710;
return default;
}, 4, "addStand", false);
dropStand_618 = Fn((V _self714, int _argc715, V o_721, V _a718, V _a719, V _a720, V[] _rest716) => {
MC[] _mc724 = _mc;
IC[] _ic723 = _ic;
V i_722 = default;
if (_self714.IsNullish) _self714 = GlobalV;
InvokeC(GetC(o_721, "el", ref _ic723[42]), "remove", ref _mc724[21]);
i_722 = InvokeC(stands_614, "indexOf", ref _mc724[22], o_721);
if (GeN(i_722, 0D)) {
InvokeC(stands_614, "splice", ref _mc724[23], i_722, ((V)(1D)));
}
return default;
}, 1, "dropStand", false);
surface_625 = Fn((V _self725, int _argc726, V a_732, V b_733, V _a730, V _a731, V[] _rest727) => {
MC[] _mc748 = _mc;
IC[] _ic737 = _ic;
V L_734 = default;
JsStrBuf d_735 = null;
V R_736 = default;
if (_self725.IsNullish) _self725 = GlobalV;
L_734 = GetK(LOOK_65, look_587);
d_735 = new JsStrBuf("");
if (Le(b_733, a_732)) {
return ((V)(d_735.Str));
}
if (Truthy(GetC(L_734, "bands", ref _ic737[43]))) {
V n_738 = default;
n_738 = GetLen(GetC(L_734, "bands", ref _ic737[44]));
InvokeC(GetC(L_734, "bands", ref _ic737[45]), "forEach", ref _mc748[24], Fn((V _arrowThis747, int _argc739, V c_745, V i_746, V _a743, V _a744, V[] _rest740) => {
d_735.S("<path d=\"").V(Call(qh_623, V.Undef, a_732, b_733, ((V)(((-1D) + ((2D * ToNum(i_746)) / ToNum(n_738))))), ((V)(((-1D) + ((2D * ToNum(Add(i_746, ((V)(1D))))) / ToNum(n_738))))), ((V)(0D)))).S("\" fill=\"").V(c_745).S("\" stroke=\"").V(c_745).S("\" stroke-width=\"0.7\"/>");
return default;
}, 2, "", true));
} else {
{
double s_749 = 0;
s_749 = (System.Math.Floor((ToNum(a_732) / 36D)) * 36D);
while (true) {
if (!(Lt(((V)(s_749)), b_733))) break;
double x0_751 = 0;
double x1_752 = 0;
x0_751 = Max(s_749, ToNum(a_732));
x1_752 = Min((s_749 + 36D), ToNum(b_733));
d_735.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_751)), ((V)(x1_752)), ((V)((-1D))), ((V)(1D)), Call(HS_61, V.Undef, ((V)(x0_751))), Call(HS_61, V.Undef, ((V)(x1_752))))).S("\" fill=\"").V(GetIdx(GetC(L_734, "planks", ref _ic737[46]), ((double)(ToInt32(Round((s_749 / 36D))) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_734, "seam", ref _ic737[47])).S("\" stroke-width=\"1\"/>");
s_749 = (s_749 + 36D);
}
}
}
{
foreach (V _k753 in new JsIter(Arr(((V)(((-1D) / 3D))), ((V)((1D / 3D)))))) {
V lb_754 = default;
lb_754 = _k753;
{
double s_755 = 0;
s_755 = (System.Math.Floor((ToNum(a_732) / 70D)) * 70D);
while (true) {
if (!(Lt(((V)(s_755)), b_733))) break;
double x0_757 = 0;
double x1_758 = 0;
x0_757 = Max(s_755, ToNum(a_732));
x1_758 = Min((s_755 + 42D), ToNum(b_733));
if ((x1_758 > x0_757)) {
d_735.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(x0_757)), ((V)(x1_758)), ((V)((ToNum(lb_754) - 0.04))), Add(lb_754, ((V)(0.04))), Call(HS_61, V.Undef, ((V)(x0_757))), Call(HS_61, V.Undef, ((V)(x1_758))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_734, "lane", ref _ic737[48]) is var _t759 && Truthy(_t759) ? _t759 : ((V)(1D)))).S("\"/>");
}
s_755 = (s_755 + 70D);
}
}
}
}
{
foreach (V _k760 in new JsIter(LANES_39)) {
V lc_761 = default;
lc_761 = _k760;
{
double s_762 = 0;
s_762 = ((System.Math.Ceiling((ToNum(a_732) / 210D)) * 210D) + 100D);
while (true) {
if (!(Lt(((V)((s_762 + 30D))), b_733))) break;
d_735.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_762)), ((V)((ToNum(lc_761) - 0.22))), Call(HS_61, V.Undef, ((V)(s_762)))), Call(Wp_29, V.Undef, ((V)((s_762 + 22D))), lc_761, Call(HS_61, V.Undef, ((V)((s_762 + 22D))))), Call(Wp_29, V.Undef, ((V)(s_762)), Add(lc_761, ((V)(0.22))), Call(HS_61, V.Undef, ((V)(s_762)))), Call(Wp_29, V.Undef, ((V)((s_762 - 12D))), Add(lc_761, ((V)(0.22))), Call(HS_61, V.Undef, ((V)((s_762 - 12D))))), Call(Wp_29, V.Undef, ((V)((s_762 + 10D))), lc_761, Call(HS_61, V.Undef, ((V)((s_762 + 10D))))), Call(Wp_29, V.Undef, ((V)((s_762 - 12D))), ((V)((ToNum(lc_761) - 0.22))), Call(HS_61, V.Undef, ((V)((s_762 - 12D)))))))).S("\" fill=\"#ffffff\" opacity=\"").V((GetC(L_734, "arrow", ref _ic737[49]) is var _t764 && Truthy(_t764) ? _t764 : ((V)(0.55)))).S("\"/>");
s_762 = (s_762 + 210D);
}
}
}
}
{
double s_765 = 0;
s_765 = (System.Math.Ceiling((ToNum(a_732) / 50D)) * 50D);
while (true) {
if (!(Lt(((V)(s_765)), b_733))) break;
V seam_767 = default;
seam_767 = (((s_765 % 150D) == 0D) ? V.True : V.False);
d_735.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_765)), ((V)((-1D))), Call(HS_61, V.Undef, ((V)(s_765)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_765)), ((V)(1D)), Call(HS_61, V.Undef, ((V)(s_765)))))).S("\" stroke=\"").V(GetC(L_734, "seam", ref _ic737[50])).S("\" stroke-width=\"").N((Truthy(seam_767) ? 2.6 : 1.3)).S("\" opacity=\"").N((Truthy(seam_767) ? 0.75 : 0.45)).S("\"/>");
s_765 = (s_765 + 50D);
}
}
R_736 = Call(rnd_37, V.Undef, ((V)((Round(ToNum(a_732)) + 7D))));
{
double k_768 = 0;
k_768 = 0D;
while (true) {
if (!((k_768 < 4D))) break;
V s_770 = default;
double l_771 = 0;
V e_772 = default;
s_770 = Add(a_732, ((V)((ToNum(Call(R_736, V.Undef)) * (ToNum(b_733) - ToNum(a_732))))));
l_771 = ((-0.8) + (ToNum(Call(R_736, V.Undef)) * 1.6));
e_772 = Add(Add(s_770, ((V)(26D))), ((V)((ToNum(Call(R_736, V.Undef)) * 20D))));
if (Lt(Add(s_770, ((V)(40D))), b_733)) {
d_735.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_770, ((V)(l_771)), Call(HS_61, V.Undef, s_770)))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, e_772, ((V)(l_771)), Call(HS_61, V.Undef, e_772)))).S("\" stroke=\"").V(GetC(L_734, "shine", ref _ic737[51])).S("\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.5\"/>");
}
k_768++;
}
}
return ((V)(d_735.Str));
return default;
}, 2, "surface", false);
addGround_631 = Fn((V _self773, int _argc774, V html_780, V s_781, V l_782, V _a779, V[] _rest775) => {
MC[] _mc790 = _mc;
IC[] _ic787 = _ic;
V par_783 = default;
V d_784 = default;
V el_785 = default;
V @ref_786 = default;
if (_self773.IsNullish) _self773 = GlobalV;
par_783 = (GtN(l_782, 0D) ? gLawnFar_592 : gLawnNear_608);
d_784 = CallT(Wp_29, V.Undef, s_781, l_782, ((V)(0D))).Get(1);
el_785 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[25], _ln[25], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_781, l_782, ((V)(0D))))).S(")").End()))));
SetC(el_785, "innerHTML", html_780, ref _ic787[52]);
SetC(el_785, "_d", d_784, ref _ic787[53]);
@ref_786 = V.Null;
{
V c_788 = default;
c_788 = GetC(par_783, "firstChild", ref _ic787[54]);
while (true) {
if (!(Truthy(c_788))) break;
if (Gt(GetC(c_788, "_d", ref _ic787[55]), d_784)) {
@ref_786 = c_788;
break;
}
c_788 = GetC(c_788, "nextSibling", ref _ic787[56]);
}
}
InvokeC(par_783, "insertBefore", ref _mc790[25], el_785, @ref_786);
return Lit(ref _sh[26], _ln[26], el_785);
return default;
}, 3, "addGround", false);
buildChunk_634 = Fn((V _self791, int _argc792, V i_798, V _a795, V _a796, V _a797, V[] _rest793) => {
MC[] _mc867 = _mc;
IC[] _ic848 = _ic;
double s0_799 = 0;
double s1_800 = 0;
V R_801 = default;
V sec_802 = default;
JsStrBuf d_803 = null;
JsStrBuf dn_804 = null;
JsStrBuf dc_805 = null;
V dcf_806 = default;
V clear_807 = default;
V gl_808 = default;
V g_809 = default;
V gn_810 = default;
V gc_811 = default;
V gcf_812 = default;
V st_813 = default;
double n_814 = 0;
if (_self791.IsNullish) _self791 = GlobalV;
s0_799 = (ToNum(i_798) * CS_45);
s1_800 = (s0_799 + CS_45);
R_801 = Call(rnd_37, V.Undef, ((V)((1000D + (ToNum(i_798) * 37D)))));
sec_802 = Call(secAt_58, V.Undef, ((V)(s0_799)));
d_803 = JsStrBuf.Local("");
dn_804 = JsStrBuf.Local("");
dc_805 = JsStrBuf.Local("");
dcf_806 = ((V)(""));
clear_807 = Fn((V _arrowThis823, int _argc815, V s_821, V lp_822, V _a819, V _a820, V[] _rest816) => {
return ((((LtN(s_821, 60D) && GtN(s_821, (T0_54 - 170D))) && GtN(lp_822, (-170D))) && LtN(lp_822, 120D)) ? V.True : V.False);
}, 2, "", true);
{
double k_824 = 0;
k_824 = 0D;
while (true) {
if (!((k_824 < 4D))) break;
double s_826 = 0;
double lp_827 = 0;
s_826 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
lp_827 = ((k_824 > 1D) ? ((-90D) - (ToNum(Call(R_801, V.Undef)) * 230D)) : (90D + (ToNum(Call(R_801, V.Undef)) * 380D)));
if (Truthy(Call(clear_807, V.Undef, ((V)(s_826)), ((V)(lp_827))))) {
goto _cont825;
}
d_803.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)((60D + (ToNum(Call(R_801, V.Undef)) * 60D)))), ((V)((30D + (ToNum(Call(R_801, V.Undef)) * 30D)))), ((V)(0.15)), Add(((V)(k_824)), i_798))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_826)), ((V)(H828(lp_827))), ((V)(0D))))).S(")\" fill=\"").S((NumTruthy(((double)(ToInt32(k_824) & ToInt32(1D)))) ? "#86cc66" : "#6cb551")).S("\" opacity=\"0.55\"/>");
_cont825: ;
k_824++;
}
}
{
double k_830 = 0;
k_830 = 0D;
while (true) {
if (!((k_830 < 26D))) break;
double s_832 = 0;
double lp_833 = 0;
Tup p_834 = default;
double q_835 = 0;
s_832 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
lp_833 = ((k_830 < 11D) ? ((-75D) - (ToNum(Call(R_801, V.Undef)) * 260D)) : (75D + (ToNum(Call(R_801, V.Undef)) * 420D)));
p_834 = CallT(Wp_29, V.Undef, ((V)(s_832)), ((V)(H828(lp_833))), ((V)(0D)));
q_835 = (0.8 + (ToNum(Call(R_801, V.Undef)) * 0.5));
if (Truthy(Call(clear_807, V.Undef, ((V)(s_832)), ((V)(lp_833))))) {
goto _cont831;
}
d_803.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((ToNum(p_834.Get(0)) - (4D * q_835)))))).S(" ").V(Call(r2_20, V.Undef, p_834.Get(1))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_835))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_835))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_835))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_835))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_835))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_835))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_835))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_835))))).S("Z\" fill=\"#5aa946\" opacity=\"0.8\"/>");
_cont831: ;
k_830++;
}
}
{
double k_836 = 0;
k_836 = 0D;
while (true) {
if (!((k_836 < 8D))) break;
double s_838 = 0;
double lp_839 = 0;
Tup p_840 = default;
V c_841 = default;
s_838 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
lp_839 = (LtN(Call(R_801, V.Undef), 0.4) ? ((-80D) - (ToNum(Call(R_801, V.Undef)) * 230D)) : (80D + (ToNum(Call(R_801, V.Undef)) * 380D)));
p_840 = CallT(Wp_29, V.Undef, ((V)(s_838)), ((V)(H828(lp_839))), ((V)(0D)));
c_841 = GetIdx(Arr(((V)("#ffd1e8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff"))), (k_836 % 4D));
if (Truthy(Call(clear_807, V.Undef, ((V)(s_838)), ((V)(lp_839))))) {
goto _cont837;
}
{
double j_842 = 0;
j_842 = 0D;
while (true) {
if (!((j_842 < 5D))) break;
d_803.S("<circle cx=\"").V(Call(r2_20, V.Undef, Add(p_840.Get(0), ((V)((FdLibm.Cos((j_842 * 1.2566)) * 2.4)))))).S("\" cy=\"").V(Call(r2_20, V.Undef, Add(p_840.Get(1), ((V)((FdLibm.Sin((j_842 * 1.2566)) * 2.4)))))).S("\" r=\"1.8\" fill=\"").V(c_841).S("\"/>");
j_842++;
}
}
_cont837: ;
k_836++;
}
}
if (SEqS(sec_802, "farm")) {
{
double k_844 = 0;
k_844 = 0D;
while (true) {
if (!((k_844 < 2D))) break;
double s_846 = 0;
double lp_847 = 0;
s_846 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
lp_847 = (120D + (ToNum(Call(R_801, V.Undef)) * 200D));
d_803.S("<path d=\"").V(Call(blob_36, V.Undef, ((V)(70D)), ((V)(22D)), ((V)(0.1)), ((V)(k_844)))).S("\" transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_846)), ((V)(H828(lp_847))), ((V)(0D))))).S(")\" fill=\"#c9a456\" opacity=\"0.35\"/>");
k_844++;
}
}
}
if (((s0_799 < RS_47) && (s1_800 > SD0_55))) {
d_803.V(Call(shadow_628, V.Undef, ((V)(Max(s0_799, SD0_55))), ((V)(Min(s1_800, RS_47)))));
}
gl_808 = Call(ins_632, V.Undef, gLawn_591, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_798);
SetC(gl_808, "innerHTML", ((V)(d_803.Str)), ref _ic848[57]);
d_803.Set("");
if (((s0_799 < RS_47) && (s1_800 > SD0_55))) {
double a_849 = 0;
double b_850 = 0;
a_849 = Max(s0_799, SD0_55);
b_850 = Min(s1_800, RS_47);
d_803.V(Add(Call(surface_625, V.Undef, ((V)(a_849)), ((V)(b_850))), Call(farWall_629, V.Undef, ((V)(a_849)), ((V)(b_850)))));
dn_804.V(Call(nearSide_630, V.Undef, ((V)(a_849)), ((V)(b_850))));
}
g_809 = Call(ins_632, V.Undef, gGround_597, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_798);
SetC(g_809, "innerHTML", ((V)(d_803.Str)), ref _ic848[58]);
gn_810 = Call(ins_632, V.Undef, gNear_605, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_798);
SetC(gn_810, "innerHTML", ((V)(dn_804.Str)), ref _ic848[59]);
{
double k_851 = 0;
k_851 = 0D;
while (true) {
if (!((k_851 < 5D))) break;
double s_853 = 0;
V hs_854 = default;
V far_855 = default;
double l_856 = 0;
double h_857 = 0;
double q_858 = 0;
s_853 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
hs_854 = Call(HS_61, V.Undef, ((V)(s_853)));
far_855 = (LtN(Call(R_801, V.Undef), 0.55) ? V.True : V.False);
l_856 = (Truthy(far_855) ? (1.7 + (ToNum(Call(R_801, V.Undef)) * 3.6)) : ((-1.8) - (ToNum(Call(R_801, V.Undef)) * 2.8)));
h_857 = ((ToNum(hs_854) - 70D) - (ToNum(Call(R_801, V.Undef)) * 200D));
q_858 = (0.7 + (ToNum(Call(R_801, V.Undef)) * 0.8));
if ((GtN(hs_854, 240D) && (h_857 > 60D))) {
dc_805.S("<g transform=\"translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_853)), ((V)(l_856)), ((V)(h_857))))).S(")\">").V(Call(cloud_633, V.Undef, ((V)(q_858)), ((V)("#d6eaf6")))).S("</g>");
}
k_851++;
}
}
Call(R_801, V.Undef);
Call(R_801, V.Undef);
Call(R_801, V.Undef);
Call(R_801, V.Undef);
Call(R_801, V.Undef);
gc_811 = Call(ins_632, V.Undef, gCloud_595, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_798);
SetC(gc_811, "innerHTML", ((V)(dc_805.Str)), ref _ic848[60]);
gcf_812 = Call(ins_632, V.Undef, gCloudF_609, Call(S_17, V.Undef, ((V)("g")), NewObj(0).V), i_798);
SetC(gcf_812, "innerHTML", dcf_806, ref _ic848[61]);
st_813 = Arr();
n_814 = (8D + System.Math.Floor((ToNum(Call(R_801, V.Undef)) * 4D)));
{
double k_859 = 0;
k_859 = 0D;
while (true) {
if (!((k_859 < n_814))) break;
double s_861 = 0;
V far_862 = default;
V r_863 = default;
V html_864 = default;
V lp_865 = default;
s_861 = (s0_799 + (ToNum(Call(R_801, V.Undef)) * CS_45));
far_862 = (LtN(Call(R_801, V.Undef), 0.62) ? V.True : V.False);
r_863 = Call(R_801, V.Undef);
html_864 = V.Undef;
lp_865 = V.Undef;
if (Truthy(far_862)) {
lp_865 = ((V)((95D + (ToNum(Call(R_801, V.Undef)) * 380D))));
html_864 = (SEqS(sec_802, "farm") ? (LtN(r_863, 0.6) ? Call(sunflower_76, V.Undef) : Call(tree_68, V.Undef, ((V)(0.9)), ((V)("#57a854")), ((V)("#7cc46a")))) : (SEqS(sec_802, "sprinkle") ? (LtN(r_863, 0.45) ? Call(sprinkler_72, V.Undef) : (LtN(r_863, 0.7) ? Call(pinwheel_71, V.Undef, ((V)("#5cb8ff"))) : Call(tree_68, V.Undef, ((V)(1D)), ((V)("#4f9e45")), ((V)("#6cbb5c"))))) : (SEqS(sec_802, "garden") ? (LtN(r_863, 0.3) ? Call(birdhouse_73, V.Undef) : (LtN(r_863, 0.55) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)("#ff8fc8"))) : ((LtN(r_863, 0.65) && GtN(lp_865, 200D)) ? Call(shed_74, V.Undef) : Call(tree_68, V.Undef, ((V)(1.05)), ((V)("#57a854")), ((V)("#7cc46a")))))) : (LtN(r_863, 0.5) ? Call(tree_68, V.Undef, ((V)((0.8 + (ToNum(Call(R_801, V.Undef)) * 0.4)))), ((V)("#57a854")), ((V)("#7cc46a"))) : (LtN(r_863, 0.75) ? Call(bush_69, V.Undef, ((V)(0.9)), ((V)("#fff3a8"))) : Call(pinwheel_71, V.Undef, ((V)("#ff7a8a"))))))));
} else {
lp_865 = ((V)(((-85D) - (ToNum(Call(R_801, V.Undef)) * 30D))));
html_864 = (LtN(r_863, 0.45) ? Call(flowers_70, V.Undef, ((V)(((ToNum(i_798) * 7D) + k_859)))) : (LtN(r_863, 0.55) ? Call(flowers_70, V.Undef, ((V)((((ToNum(i_798) * 7D) + k_859) + 3D)))) : (LtN(r_863, 0.65) ? Call(pinwheel_71, V.Undef, GetIdx(Arr(((V)("#ff7a8a")), ((V)("#5cb8ff")), ((V)("#ffb84a"))), (k_859 % 3D))) : ((V)("")))));
if (GeN(r_863, 0.65)) {
lp_865 = ((V)(((-140D) - (ToNum(Call(R_801, V.Undef)) * 180D))));
html_864 = (GtN(r_863, 0.9) ? Call(tree_68, V.Undef, ((V)(0.8)), ((V)("#5fb04a")), ((V)("#7cc46a"))) : (GtN(r_863, 0.8) ? Call(bush_69, V.Undef, ((V)(1D)), ((V)((SEqS(sec_802, "garden") ? "#ff8fc8" : "#fff3a8")))) : (GtN(r_863, 0.72) ? Call(fence_81, V.Undef, ((V)((84D + (Round((ToNum(Call(R_801, V.Undef)) * 3D)) * 14D))))) : Call(bed_82, V.Undef, ((V)(((ToNum(i_798) * 5D) + k_859)))))));
}
}
if (Truthy((html_864 is var _t866 && !Truthy(_t866) ? _t866 : (!(Truthy(Call(clear_807, V.Undef, ((V)(s_861)), lp_865))) ? V.True : V.False)))) {
PushC(st_813, ref _mc867[26], Call(addGround_631, V.Undef, html_864, ((V)(s_861)), ((V)(H828(ToNum(lp_865))))));
}
k_859++;
}
}
InvokeC(chunks_619, "set", ref _mc867[27], i_798, Lit(ref _sh[27], _ln[27], g_809, gn_810, gl_808, gc_811, gcf_812, st_813));
return default;
}, 1, "buildChunk", false);
dropChunk_635 = Fn((V _self868, int _argc869, V i_875, V _a872, V _a873, V _a874, V[] _rest870) => {
MC[] _mc877 = _mc;
IC[] _ic878 = _ic;
V c_876 = default;
if (_self868.IsNullish) _self868 = GlobalV;
c_876 = InvokeC(chunks_619, "get", ref _mc877[28], i_875);
if (!(Truthy(c_876))) {
return default;
}
InvokeC(GetC(c_876, "g", ref _ic878[62]), "remove", ref _mc877[29]);
InvokeC(GetC(c_876, "gn", ref _ic878[63]), "remove", ref _mc877[30]);
InvokeC(GetC(c_876, "gl", ref _ic878[64]), "remove", ref _mc877[31]);
InvokeC(GetC(c_876, "gc", ref _ic878[65]), "remove", ref _mc877[32]);
InvokeC(GetC(c_876, "gcf", ref _ic878[66]), "remove", ref _mc877[33]);
InvokeC(GetC(c_876, "st", ref _ic878[67]), "forEach", ref _mc877[34], dropStand_618);
InvokeC(chunks_619, "delete", ref _mc877[35], i_875);
return default;
}, 1, "dropChunk", false);
ensure_636 = Fn((V _self879, int _argc880, V sc_886, V z_887, V _a884, V _a885, V[] _rest881) => {
MC[] _mc891 = _mc;
double a_888 = 0;
double b_889 = 0;
if (_self879.IsNullish) _self879 = GlobalV;
a_888 = System.Math.Floor(((ToNum(sc_886) - (700D / ToNum(z_887))) / CS_45));
b_889 = System.Math.Floor((ToNum(Add(sc_886, ((V)((1300D / ToNum(z_887)))))) / CS_45));
{
foreach (V _k890 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc891[36])).V)) {
V i_892 = default;
i_892 = _k890;
if ((LtN(i_892, a_888) || GtN(i_892, b_889))) {
Call(dropChunk_635, V.Undef, i_892);
}
}
}
{
double i_893 = 0;
i_893 = a_888;
while (true) {
if (!((i_893 <= b_889))) break;
if (!(Truthy(InvokeC(chunks_619, "has", ref _mc891[37], ((V)(i_893)))))) {
Call(buildChunk_634, V.Undef, ((V)(i_893)));
}
i_893++;
}
}
return default;
}, 2, "ensure", false);
buildStatic_637 = Fn((V _self895, int _argc896, V _a898, V _a899, V _a900, V _a901, V[] _rest897) => {
MC[] _mc944 = _mc;
IC[] _ic933 = _ic;
V L_902 = default;
JsStrBuf b_903 = null;
JsStrBuf f_904 = null;
double a_905 = 0;
double z_906 = 0;
double lN_907 = 0;
double lF_908 = 0;
double RT_909 = 0;
V bar_910 = default;
V fp_911 = default;
double N_912 = 0;
V sAt_913 = default;
JsStrBuf lip_914 = null;
V edge_915 = default;
V rev_916 = default;
V lipB_917 = default;
JsStrBuf lipF_918 = null;
V lad_919 = default;
if (_self895.IsNullish) _self895 = GlobalV;
L_902 = GetK(LOOK_65, look_587);
b_903 = new JsStrBuf("");
f_904 = JsStrBuf.Local("");
a_905 = T0_54;
z_906 = SD0_55;
lN_907 = (-1.15);
lF_908 = 1.15;
RT_909 = (HT_59 + 56D);
bar_910 = Fn((V _arrowThis928, int _argc920, V pts_926, V w_927, V _a924, V _a925, V[] _rest921) => {
MC[] _mc929 = _mc;
IC[] _ic930 = _ic;
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(pts_926, "map", ref _mc929[38], P2_30), "join", ref _mc929[39], ((V)("L")))).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic930[68])).S("\" stroke-width=\"").V(Add(w_927, ((V)(2.4)))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M").V(InvokeC(InvokeC(pts_926, "map", ref _mc929[40], P2_30), "join", ref _mc929[41], ((V)("L")))).S("\" stroke=\"").V(GetC(L_902, "post", ref _ic930[69])).S("\" stroke-width=\"").V(w_927).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>").End()));
}, 2, "", true);
b_903.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)((a_905 - 14D))), ((V)((z_906 + 20D))), ((V)((lN_907 - 0.15))), ((V)((lF_908 + 0.15))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.16\"/>").V(Call(post_621, V.Undef, L_902, ((V)(a_905)), ((V)(lF_908)), ((V)(0D)), ((V)(RT_909)), ((V)(7D)))).V(Call(post_621, V.Undef, L_902, ((V)(a_905)), ((V)(lN_907)), ((V)(0D)), ((V)(RT_909)), ((V)(7D)))).V(Call(post_621, V.Undef, L_902, ((V)(z_906)), ((V)(lF_908)), ((V)(0D)), ((V)(RT_909)), ((V)(7D))));
{
double h_931 = 0;
h_931 = 6D;
while (true) {
if (!(((h_931 + 80D) < HT_59))) break;
b_903.V(Add(Add(Add(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)(h_931))), Call(Wp_29, V.Undef, ((V)(z_906)), ((V)(lF_908)), ((V)((h_931 + 80D))))), ((V)(3D))), Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_906)), ((V)(lF_908)), ((V)(h_931))), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)((h_931 + 80D))))), ((V)(3D)))), Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), ((V)(h_931))), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)((h_931 + 80D))))), ((V)(3D)))), Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)(h_931))), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), ((V)((h_931 + 80D))))), ((V)(3D)))));
h_931 = (h_931 + 92D);
}
}
b_903.S("<path d=\"").V(Call(quad_33, V.Undef, ((V)(a_905)), ((V)(z_906)), ((V)(lN_907)), ((V)(lF_908)), ((V)(HT_59)))).S("\" fill=\"").V(GetC(L_902, "deck", ref _ic933[70])).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic933[71])).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\"/>");
{
double s_934 = 0;
s_934 = (a_905 + 22D);
while (true) {
if (!((s_934 < (z_906 - 5D)))) break;
b_903.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_934)), ((V)(lN_907)), ((V)(HT_59))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(s_934)), ((V)(lF_908)), ((V)(HT_59))))).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic933[72])).S("\" stroke-width=\"1\" opacity=\"0.45\"/>");
s_934 = (s_934 + 22D);
}
}
InvokeC(Arr(((V)(28D)), ((V)(54D))), "forEach", ref _mc944[42], Fn((V _arrowThis943, int _argc936, V h_942, V _a939, V _a940, V _a941, V[] _rest937) => {
b_903.V(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), Add(((V)(HT_59)), h_942)), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), Add(((V)(HT_59)), h_942)), Call(Wp_29, V.Undef, ((V)(z_906)), ((V)(lF_908)), Add(((V)(HT_59)), h_942))), ((V)(4.4))));
return default;
}, 1, "", true));
{
double l_945 = 0;
l_945 = (lN_907 + 0.38);
while (true) {
if (!((l_945 < (lF_908 - 0.1)))) break;
b_903.V(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(l_945)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(l_945)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
l_945 = (l_945 + 0.38);
}
}
{
double s_947 = 0;
s_947 = (a_905 + 30D);
while (true) {
if (!((s_947 < (z_906 - 8D)))) break;
b_903.V(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(s_947)), ((V)(lF_908)), ((V)(HT_59))), Call(Wp_29, V.Undef, ((V)(s_947)), ((V)(lF_908)), ((V)((HT_59 + 54D))))), ((V)(2.8))));
s_947 = (s_947 + 30D);
}
}
b_903.S("<circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_906)), ((V)(lF_908)), ((V)((RT_909 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(z_906)), ((V)(lF_908)), ((V)((RT_909 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_902, "bands", ref _ic933[74])) ? GetI(GetC(L_902, "bands", ref _ic933[73]), 0) : ((V)("#ff7a8a")))).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic933[75])).S("\" stroke-width=\"1.5\"/><circle cx=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)((RT_909 + 3D)))).Get(0))).S("\" cy=\"").V(Call(r2_20, V.Undef, CallT(Wp_29, V.Undef, ((V)(a_905)), ((V)(lF_908)), ((V)((RT_909 + 3D)))).Get(1))).S("\" r=\"5.5\" fill=\"").V((Truthy(GetC(L_902, "bands", ref _ic933[77])) ? GetI(GetC(L_902, "bands", ref _ic933[76]), 4) : ((V)("#5cb8ff")))).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic933[78])).S("\" stroke-width=\"1.5\"/>");
fp_911 = Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), ((V)(RT_909)));
b_903.S("<path d=\"M").V(Call(P2_30, V.Undef, fp_911)).S("V").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_911, 1)) - 30D))))).S("\" stroke=\"").V(GetC(L_902, "postD", ref _ic933[79])).S("\" stroke-width=\"2.2\"/><path d=\"M").V(Call(r2_20, V.Undef, GetI(fp_911, 0))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(fp_911, 1)) - 30D))))).S("l20 5.5l-20 6.5Z\" fill=\"#ff7a8a\" stroke=\"#c8485a\" stroke-width=\"1.3\" stroke-linejoin=\"round\"/>");
N_912 = 12D;
sAt_913 = Fn((V _arrowThis956, int _argc949, V j_955, V _a952, V _a953, V _a954, V[] _rest950) => {
return ((V)((RS_47 + (((LEN_46 - RS_47) * ToNum(j_955)) / N_912))));
}, 1, "", true);
lip_914 = new JsStrBuf("");
{
double j_957 = 0;
j_957 = 0D;
while (true) {
if (!((j_957 < N_912))) break;
V s0_959 = default;
V s1_960 = default;
V h0_961 = default;
V h1_962 = default;
s0_959 = Call(sAt_913, V.Undef, ((V)(j_957)));
s1_960 = Call(sAt_913, V.Undef, ((V)((j_957 + 1D))));
h0_961 = Call(HS_61, V.Undef, s0_959);
h1_962 = Call(HS_61, V.Undef, s1_960);
if (Truthy(GetC(L_902, "bands", ref _ic933[80]))) {
InvokeC(GetC(L_902, "bands", ref _ic933[82]), "forEach", ref _mc944[43], Fn((V _arrowThis971, int _argc963, V c_969, V i_970, V _a967, V _a968, V[] _rest964) => {
IC[] _ic973 = _ic;
V n_972 = default;
n_972 = GetLen(GetC(L_902, "bands", ref _ic973[81]));
lip_914.S("<path d=\"").V(Call(quad_33, V.Undef, s0_959, s1_960, ((V)(((-1D) + ((2D * ToNum(i_970)) / ToNum(n_972))))), ((V)(((-1D) + ((2D * ToNum(Add(i_970, ((V)(1D))))) / ToNum(n_972))))), h0_961, h1_962)).S("\" fill=\"").V(c_969).S("\" stroke=\"").V(c_969).S("\" stroke-width=\"0.8\"/>");
return default;
}, 2, "", true));
} else {
lip_914.S("<path d=\"").V(Call(quad_33, V.Undef, s0_959, s1_960, ((V)((-1D))), ((V)(1D)), h0_961, h1_962)).S("\" fill=\"").V(GetIdx(GetC(L_902, "planks", ref _ic933[83]), ((double)(ToInt32(j_957) & ToInt32(1D))))).S("\" stroke=\"").V(GetC(L_902, "seam", ref _ic933[84])).S("\" stroke-width=\"1\"/>");
}
lip_914.S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_959, ((V)((-1D))), h0_961))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s0_959, ((V)(1D)), h0_961))).S("\" stroke=\"").V(GetC(L_902, "seam", ref _ic933[85])).S("\" stroke-width=\"1.3\" opacity=\"0.35\"/>");
j_957++;
}
}
edge_915 = Fn((V _arrowThis982, int _argc974, V l_980, V dh_981, V _a978, V _a979, V[] _rest975) => {
MC[] _mc986 = _mc;
V o_983 = default;
o_983 = Arr();
{
double j_984 = 0;
j_984 = 0D;
while (true) {
if (!((j_984 <= N_912))) break;
PushC(o_983, ref _mc986[44], Call(Wp_29, V.Undef, Call(sAt_913, V.Undef, ((V)(j_984))), l_980, Add(Call(HS_61, V.Undef, Call(sAt_913, V.Undef, ((V)(j_984)))), dh_981)));
j_984++;
}
}
return o_983;
return default;
}, 2, "", true);
rev_916 = Fn((V _arrowThis994, int _argc987, V q_993, V _a990, V _a991, V _a992, V[] _rest988) => {
MC[] _mc995 = _mc;
return InvokeC(InvokeC(q_993, "slice", ref _mc995[45]), "reverse", ref _mc995[46]);
}, 1, "", true);
lipB_917 = Call(shadow_628, V.Undef, ((V)(RS_47)), ((V)((LEN_46 + 10D))));
lipB_917 = ((V)(JsStrBuf.Begin().V(lipB_917).S(lip_914.Str).S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_915, V.Undef, ((V)(1D)), ((V)(0D))), "concat", ref _mc944[47], Call(rev_916, V.Undef, Call(edge_915, V.Undef, ((V)(1D)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_902, "face", ref _ic933[86])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_915, V.Undef, ((V)(1D)), ((V)(WH_50))), "concat", ref _mc944[48], Call(rev_916, V.Undef, Call(edge_915, V.Undef, ((V)(1.12)), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_902, "top", ref _ic933[87])).S("\" stroke=\"").V(GetC(L_902, "side", ref _ic933[88])).S("\" stroke-width=\"1\"/>").End()));
lipF_918 = JsStrBuf.Local("");
lipF_918.S("<path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_915, V.Undef, ((V)((-1.12))), ((V)((-9D)))), "concat", ref _mc944[49], Call(rev_916, V.Undef, Call(edge_915, V.Undef, ((V)((-1.12))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_902, "side", ref _ic933[89])).S("\"/><path d=\"").V(Call(poly_32, V.Undef, InvokeC(Call(edge_915, V.Undef, ((V)((-1.12))), ((V)(WH_50))), "concat", ref _mc944[50], Call(rev_916, V.Undef, Call(edge_915, V.Undef, ((V)((-1D))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_902, "top", ref _ic933[90])).S("\" stroke=\"").V(GetC(L_902, "side", ref _ic933[91])).S("\" stroke-width=\"1\"/>");
lipF_918.S("<path d=\"").V(Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), ((V)((ToNum(Call(HS_61, V.Undef, ((V)(LEN_46)))) - 9D)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1.12)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50)))), Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1.12))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(WH_50))))))).S("\" fill=\"").V(GetC(L_902, "side", ref _ic933[92])).S("\" stroke=\"#000\" stroke-opacity=\"0.12\" stroke-width=\"1.4\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)((-1D))), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, ((V)(LEN_46)), ((V)(1D)), Add(Call(HS_61, V.Undef, ((V)(LEN_46))), ((V)(1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"3\" stroke-linecap=\"round\"/>");
SetC(gStart_596, "innerHTML", ((V)(b_903.Str)), ref _ic933[93]);
SetC(gEnd_598, "innerHTML", lipB_917, ref _ic933[94]);
SetC(gEndF_606, "innerHTML", ((V)(lipF_918.Str)), ref _ic933[95]);
f_904.V(Add(Call(post_621, V.Undef, L_902, ((V)(a_905)), ((V)(lN_907)), ((V)(0D)), ((V)(RT_909)), ((V)(7D))), Call(post_621, V.Undef, L_902, ((V)(z_906)), ((V)(lN_907)), ((V)(0D)), ((V)(RT_909)), ((V)(7D)))));
lad_919 = FnTup((V _arrowThis1003, int _argc996, V s_1002, V _a999, V _a1000, V _a1001, V[] _rest997) => {
return new Tup(Call(Wp_29, V.Undef, s_1002, ((V)((lN_907 - 1D))), ((V)(0D))), Call(Wp_29, V.Undef, s_1002, ((V)(lN_907)), ((V)((HT_59 + 18D)))));
}, 1, "", true);
f_904.V(Add(Call(bar_910, V.Undef, Call(lad_919, V.Undef, ((V)((-128D)))), ((V)(3.8))), Call(bar_910, V.Undef, Call(lad_919, V.Undef, ((V)((-84D)))), ((V)(3.8)))));
{
double h_1004 = 0;
h_1004 = 6D;
while (true) {
if (!(((h_1004 + 80D) < HT_59))) break;
f_904.V(Add(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), ((V)(h_1004))), Call(Wp_29, V.Undef, ((V)(z_906)), ((V)(lN_907)), ((V)((h_1004 + 80D))))), ((V)(3D))), Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)(z_906)), ((V)(lN_907)), ((V)(h_1004))), Call(Wp_29, V.Undef, ((V)(a_905)), ((V)(lN_907)), ((V)((h_1004 + 80D))))), ((V)(3D)))));
h_1004 = (h_1004 + 92D);
}
}
{
double k_1006 = 0;
k_1006 = 1D;
while (true) {
if (!((k_1006 <= 38D))) break;
double h_1008 = 0;
double l_1009 = 0;
h_1008 = ((k_1006 * HT_59) / 39D);
l_1009 = ((lN_907 - 1D) + ((1D * h_1008) / (HT_59 + 18D)));
f_904.V(Call(bar_910, V.Undef, Arr(Call(Wp_29, V.Undef, ((V)((-128D))), ((V)(l_1009)), ((V)(h_1008))), Call(Wp_29, V.Undef, ((V)((-84D))), ((V)(l_1009)), ((V)(h_1008)))), ((V)(3D))));
k_1006++;
}
}
SetC(gStartF_604, "innerHTML", ((V)(f_904.Str)), ref _ic933[96]);
return default;
}, 0, "buildStatic", false);
gen_641 = Fn((V _self1010, int _argc1011, V seed_1017, V _a1014, V _a1015, V _a1016, V[] _rest1012) => {
MC[] _mc1075 = _mc;
V R_1018 = default;
V @out_1019 = default;
V SW_1020 = default;
V OUT_1021 = default;
double sw_1022 = 0;
V add_1023 = default;
V LN_1024 = default;
double s_1025 = 0;
double GAP_1026 = 0;
V res_1027 = default;
V rowS_1028 = default;
double sh_1029 = 0;
if (_self1010.IsNullish) _self1010 = GlobalV;
R_1018 = Call(rnd_37, V.Undef, seed_1017);
@out_1019 = Arr();
SW_1020 = Arr(((V)("bucket")), ((V)("sand")), ((V)("leaves")));
OUT_1021 = Lit(ref _sh[28], _ln[28], ((V)(1D)), ((V)(1D)), ((V)(1D)));
sw_1022 = 0D;
add_1023 = Fn((V _arrowThis1039, int _argc1030, V t_1036, V s_1037, V l_1038, V _a1035, V[] _rest1031) => {
MC[] _mc1040 = _mc;
if (Truthy(GetK(OUT_1021, t_1036))) {
t_1036 = GetIdx(SW_1020, (sw_1022++ % 3D));
}
PushC(@out_1019, ref _mc1040[51], Object_assign(Lit(ref _sh[29], _ln[29], t_1036, s_1037, l_1038, ((V)(0D))), GetK(DEF_64, t_1036)));
return default;
}, 3, "", true);
LN_1024 = LANES_39;
s_1025 = 740D;
while ((s_1025 < (RS_47 - 600D))) {
V sec_1041 = default;
V r_1042 = default;
double ai_1043 = 0;
V A_1044 = default;
V B_1045 = default;
V soft_1046 = default;
sec_1041 = Call(secAt_58, V.Undef, ((V)(s_1025)));
r_1042 = Call(R_1018, V.Undef);
ai_1043 = System.Math.Floor((ToNum(Call(R_1018, V.Undef)) * 3D));
A_1044 = GetIdx(LN_1024, ai_1043);
B_1045 = GetIdx(LN_1024, (((ai_1043 + 1D) + System.Math.Floor((ToNum(Call(R_1018, V.Undef)) * 2D))) % 3D));
soft_1046 = Fn((V _arrowThis1053, int _argc1047, V _a1049, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
return GetIdx(Arr(((V)("sand")), ((V)("leaves")), ((V)("bucket"))), System.Math.Floor((ToNum(Call(R_1018, V.Undef)) * 3D)));
}, 0, "", true);
if (SEqS(sec_1041, "meadow")) {
if (LtN(r_1042, 0.34)) {
Call(add_1023, V.Undef, Call(soft_1046, V.Undef), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.6)) {
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.85)) {
Call(add_1023, V.Undef, Call(soft_1046, V.Undef), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("slick")), ((V)((s_1025 + 20D))), B_1045);
} else {
Call(add_1023, V.Undef, ((V)("ramp")), ((V)(s_1025)), ((V)(0D)));
}
}
}
} else {
if (SEqS(sec_1041, "garden")) {
if (LtN(r_1042, 0.25)) {
Call(add_1023, V.Undef, ((V)("gnome")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.45)) {
Call(add_1023, V.Undef, ((V)("gnome")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("bucket")), ((V)((s_1025 + 200D))), B_1045);
} else {
if (LtN(r_1042, 0.6)) {
Call(add_1023, V.Undef, ((V)("mud")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.82)) {
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("gnome")), ((V)((s_1025 + 190D))), A_1044);
} else {
Call(add_1023, V.Undef, ((V)("gold")), ((V)(s_1025)), A_1044);
}
}
}
}
} else {
if (SEqS(sec_1041, "farm")) {
if (LtN(r_1042, 0.25)) {
Call(add_1023, V.Undef, ((V)("hay")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.45)) {
Call(add_1023, V.Undef, ((V)("hay")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("hay")), ((V)((s_1025 + 210D))), B_1045);
} else {
if (LtN(r_1042, 0.62)) {
Call(add_1023, V.Undef, ((V)("ramp")), ((V)(s_1025)), ((V)(0D)));
Call(add_1023, V.Undef, ((V)("log")), ((V)((s_1025 + 100D))), ((V)(0D)));
} else {
if (LtN(r_1042, 0.78)) {
Call(add_1023, V.Undef, ((V)("mud")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.92)) {
Call(add_1023, V.Undef, ((V)("hay")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), B_1045);
} else {
Call(add_1023, V.Undef, ((V)("hay")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("gold")), ((V)((s_1025 + 160D))), B_1045);
}
}
}
}
}
} else {
if (SEqS(sec_1041, "sprinkle")) {
if (LtN(r_1042, 0.28)) {
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("slick")), ((V)((s_1025 + 200D))), B_1045);
} else {
if (LtN(r_1042, 0.45)) {
Call(add_1023, V.Undef, ((V)("rock")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), B_1045);
} else {
if (LtN(r_1042, 0.62)) {
Call(add_1023, V.Undef, ((V)("rock")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("rock")), ((V)((s_1025 + 210D))), B_1045);
} else {
if (LtN(r_1042, 0.74)) {
Call(add_1023, V.Undef, ((V)("mud")), ((V)(s_1025)), A_1044);
} else {
if (LtN(r_1042, 0.86)) {
Call(add_1023, V.Undef, ((V)("gold")), ((V)(s_1025)), A_1044);
} else {
Call(add_1023, V.Undef, ((V)("ramp")), ((V)(s_1025)), ((V)(0D)));
Call(add_1023, V.Undef, ((V)("log")), ((V)((s_1025 + 100D))), ((V)(0D)));
}
}
}
}
}
} else {
if (LtN(r_1042, 0.3)) {
Call(add_1023, V.Undef, ((V)("rock")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("gnome")), ((V)((s_1025 + 210D))), B_1045);
} else {
if (LtN(r_1042, 0.55)) {
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("rock")), ((V)((s_1025 + 200D))), A_1044);
} else {
if (LtN(r_1042, 0.75)) {
Call(add_1023, V.Undef, ((V)("hay")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("slick")), ((V)(s_1025)), B_1045);
} else {
if (LtN(r_1042, 0.88)) {
Call(add_1023, V.Undef, ((V)("mud")), ((V)(s_1025)), A_1044);
} else {
Call(add_1023, V.Undef, ((V)("rock")), ((V)(s_1025)), A_1044);
Call(add_1023, V.Undef, ((V)("gold")), ((V)((s_1025 + 170D))), B_1045);
}
}
}
}
}
}
}
}
s_1025 = (s_1025 + (ToNum(Call(lerp_19, V.Undef, ((V)(600D)), ((V)(470D)), ((V)((s_1025 / LEN_46))))) * (0.88 + (ToNum(Call(R_1018, V.Undef)) * 0.3))));
}
GAP_1026 = 460D;
res_1027 = Arr();
rowS_1028 = ((V)((-1000000000D)));
sh_1029 = 0D;
InvokeC(InvokeC(@out_1019, "sort", ref _mc1075[54], Fn((V _arrowThis1073, int _argc1065, V a_1071, V b_1072, V _a1069, V _a1070, V[] _rest1066) => {
IC[] _ic1074 = _ic;
return ((V)((ToNum(GetC(a_1071, "s", ref _ic1074[103])) - ToNum(GetC(b_1072, "s", ref _ic1074[104])))));
}, 2, "", true)), "forEach", ref _mc1075[55], Fn((V _arrowThis1061, int _argc1054, V q_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
MC[] _mc1064 = _mc;
IC[] _ic1063 = _ic;
double g_1062 = 0;
OpSetC(q_1060, "s", 0, ((V)(sh_1029)), ref _ic1063[97]);
g_1062 = (ToNum(GetC(q_1060, "s", ref _ic1063[98])) - ToNum(rowS_1028));
if (SEqS(GetC(q_1060, "t", ref _ic1063[99]), "log")) {
rowS_1028 = GetC(q_1060, "s", ref _ic1063[100]);
PushC(res_1027, ref _mc1064[52], q_1060);
return default;
}
if (((g_1062 >= 40D) && (g_1062 < GAP_1026))) {
sh_1029 = (sh_1029 + (GAP_1026 - g_1062));
OpSetC(q_1060, "s", 0, ((V)((GAP_1026 - g_1062))), ref _ic1063[101]);
}
if ((g_1062 >= 40D)) {
rowS_1028 = GetC(q_1060, "s", ref _ic1063[102]);
}
PushC(res_1027, ref _mc1064[53], q_1060);
return default;
}, 1, "", true));
return InvokeC(res_1027, "filter", ref _mc1075[56], Fn((V _arrowThis1083, int _argc1076, V q_1082, V _a1079, V _a1080, V _a1081, V[] _rest1077) => {
IC[] _ic1084 = _ic;
return (LtN(GetC(q_1082, "s", ref _ic1084[105]), (RS_47 - 600D)) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "gen", false);
spawn_642 = Fn((V _self1085, int _argc1086, V it_1092, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
MC[] _mc1095 = _mc;
IC[] _ic1094 = _ic;
V html_1093 = default;
if (_self1085.IsNullish) _self1085 = GlobalV;
html_1093 = InvokeK(ART_67, GetC(it_1092, "t", ref _ic1094[106]), it_1092);
if (Truthy(GetC(it_1092, "flat", ref _ic1094[107]))) {
SetC(it_1092, "el", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[30], _ln[30], ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, GetC(it_1092, "s", ref _ic1094[108]), GetC(it_1092, "l", ref _ic1094[109]), Call(HS_61, V.Undef, GetC(it_1092, "s", ref _ic1094[110]))))).S(")").End()))), gDecal_599), ref _ic1094[111]);
SetC(GetC(it_1092, "el", ref _ic1094[112]), "innerHTML", html_1093, ref _ic1094[113]);
} else {
SetC(it_1092, "o", Call(addStand_617, V.Undef, html_1093, GetC(it_1092, "s", ref _ic1094[114]), GetC(it_1092, "l", ref _ic1094[115]), Call(HS_61, V.Undef, GetC(it_1092, "s", ref _ic1094[116]))), ref _ic1094[117]);
SetC(it_1092, "el", GetC(GetC(it_1092, "o", ref _ic1094[118]), "el", ref _ic1094[119]), ref _ic1094[120]);
}
PushC(alive_640, ref _mc1095[57], it_1092);
return default;
}, 1, "spawn", false);
despawn_643 = Fn((V _self1096, int _argc1097, V it_1103, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
MC[] _mc1105 = _mc;
IC[] _ic1104 = _ic;
if (_self1096.IsNullish) _self1096 = GlobalV;
if (Truthy(GetC(it_1103, "o", ref _ic1104[121]))) {
Call(dropStand_618, V.Undef, GetC(it_1103, "o", ref _ic1104[122]));
} else {
if (Truthy(GetC(it_1103, "el", ref _ic1104[123]))) {
InvokeC(GetC(it_1103, "el", ref _ic1104[124]), "remove", ref _mc1105[58]);
}
}
SetC(it_1103, "el", SetC(it_1103, "o", V.Null, ref _ic1104[125]), ref _ic1104[126]);
return default;
}, 1, "despawn", false);
feed_644 = Fn((V _self1106, int _argc1107, V sc_1113, V z_1114, V _a1111, V _a1112, V[] _rest1108) => {
MC[] _mc1120 = _mc;
IC[] _ic1117 = _ic;
double lo_1115 = 0;
V hi_1116 = default;
if (_self1106.IsNullish) _self1106 = GlobalV;
lo_1115 = (ToNum(sc_1113) - (700D / ToNum(z_1114)));
hi_1116 = Add(sc_1113, ((V)((1300D / ToNum(z_1114)))));
while ((Lt(((V)(nextI_639)), GetLen(items_638)) && Lt(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1117[127]), hi_1116))) {
if (GtN(GetC(GetIdx(items_638, nextI_639), "s", ref _ic1117[128]), lo_1115)) {
Call(spawn_642, V.Undef, GetIdx(items_638, nextI_639));
}
nextI_639++;
}
{
double i_1118 = 0;
i_1118 = (ToNum(GetLen(alive_640)) - 1D);
while (true) {
if (!((i_1118 >= 0D))) break;
if (LtN(GetC(GetIdx(alive_640, i_1118), "s", ref _ic1117[129]), lo_1115)) {
Call(despawn_643, V.Undef, GetIdx(alive_640, i_1118));
InvokeC(alive_640, "splice", ref _mc1120[59], ((V)(i_1118)), ((V)(1D)));
}
i_1118--;
}
}
return default;
}, 2, "feed", false);
windOn_649 = Fn((V _self1121, int _argc1122, V _a1124, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
MC[] _mc1129 = _mc;
IC[] _ic1128 = _ic;
if (_self1121.IsNullish) _self1121 = GlobalV;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic1128[130]), "getItem", ref _mc1129[60], ((V)("yardgames.v1.mute"))), "1")) {
return default;
}
} catch (System.Exception _ex1130) {
V e_1131 = default;
e_1131 = Caught(_ex1130);

}
if (Truthy(AU_648)) {
return default;
}
try {
V AC_1132 = default;
V c_1133 = default;
double n_1134 = 0;
V b_1135 = default;
V d_1136 = default;
V src_1137 = default;
V f_1138 = default;
V g_1139 = default;
AC_1132 = (GetC(GV("window", ref _ic1128[131]), "AudioContext", ref _ic1128[132]) is var _t1140 && Truthy(_t1140) ? _t1140 : GetC(GV("window", ref _ic1128[133]), "webkitAudioContext", ref _ic1128[134]));
c_1133 = New(AC_1132);
n_1134 = (ToNum(GetC(c_1133, "sampleRate", ref _ic1128[135])) * 2D);
b_1135 = InvokeC(c_1133, "createBuffer", ref _mc1129[61], ((V)(1D)), ((V)(n_1134)), GetC(c_1133, "sampleRate", ref _ic1128[136]));
d_1136 = InvokeC(b_1135, "getChannelData", ref _mc1129[62], ((V)(0D)));
{
double i_1141 = 0;
i_1141 = 0D;
while (true) {
if (!((i_1141 < n_1134))) break;
SetIdx(d_1136, i_1141, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1128[137]), "random", ref _mc1129[63])) * 2D) - 1D))));
i_1141++;
}
}
src_1137 = InvokeC(c_1133, "createBufferSource", ref _mc1129[64]);
SetC(src_1137, "buffer", b_1135, ref _ic1128[138]);
SetC(src_1137, "loop", (true ? V.True : V.False), ref _ic1128[139]);
f_1138 = InvokeC(c_1133, "createBiquadFilter", ref _mc1129[65]);
SetC(f_1138, "type", ((V)("bandpass")), ref _ic1128[140]);
SetC(GetC(f_1138, "Q", ref _ic1128[141]), "value", ((V)(0.9)), ref _ic1128[142]);
g_1139 = InvokeC(c_1133, "createGain", ref _mc1129[66]);
SetC(GetC(g_1139, "gain", ref _ic1128[143]), "value", ((V)(0D)), ref _ic1128[144]);
InvokeC(src_1137, "connect", ref _mc1129[67], f_1138);
InvokeC(f_1138, "connect", ref _mc1129[68], g_1139);
InvokeC(g_1139, "connect", ref _mc1129[69], GetC(c_1133, "destination", ref _ic1128[145]));
InvokeC(src_1137, "start", ref _mc1129[70]);
AU_648 = Lit(ref _sh[31], _ln[31], c_1133, f_1138, g_1139, src_1137);
} catch (System.Exception _ex1143) {
V e_1144 = default;
e_1144 = Caught(_ex1143);
AU_648 = V.Null;
}
return default;
}, 0, "windOn", false);
windSet_650 = Fn((V _self1145, int _argc1146, V v_1152, V on_1153, V _a1150, V _a1151, V[] _rest1147) => {
MC[] _mc1156 = _mc;
IC[] _ic1155 = _ic;
V t_1154 = default;
if (_self1145.IsNullish) _self1145 = GlobalV;
if (!(Truthy(AU_648))) {
return default;
}
t_1154 = GetC(GetC(AU_648, "c", ref _ic1155[146]), "currentTime", ref _ic1155[147]);
InvokeC(GetC(GetC(AU_648, "f", ref _ic1155[148]), "frequency", ref _ic1155[149]), "setTargetAtTime", ref _mc1156[71], ((V)((260D + (ToNum(v_1152) * 13D)))), t_1154, ((V)(0.12)));
InvokeC(GetC(GetC(AU_648, "g", ref _ic1155[150]), "gain", ref _ic1155[151]), "setTargetAtTime", ref _mc1156[72], (Truthy(on_1153) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_1152) - 15D) / 110D))), ((V)(0.02)), ((V)(0.2))) : ((V)(0D))), t_1154, ((V)((Truthy(on_1153) ? 0.15 : 0.35))));
return default;
}, 2, "windSet", false);
windOff_651 = Fn((V _self1157, int _argc1158, V _a1160, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
MC[] _mc1166 = _mc;
IC[] _ic1165 = _ic;
V a_1164 = default;
if (_self1157.IsNullish) _self1157 = GlobalV;
if (!(Truthy(AU_648))) {
return default;
}
a_1164 = AU_648;
AU_648 = V.Null;
try {
InvokeC(GetC(GetC(a_1164, "g", ref _ic1165[154]), "gain", ref _ic1165[155]), "setTargetAtTime", ref _mc1166[73], ((V)(0D)), GetC(GetC(a_1164, "c", ref _ic1165[152]), "currentTime", ref _ic1165[153]), ((V)(0.1)));
Call(GV("setTimeout", ref _ic1165[160]), V.Undef, Fn((V _arrowThis1184, int _argc1178, V _a1180, V _a1181, V _a1182, V _a1183, V[] _rest1179) => {
MC[] _mc1186 = _mc;
IC[] _ic1185 = _ic;
try {
InvokeC(GetC(a_1164, "src", ref _ic1185[158]), "stop", ref _mc1186[76]);
InvokeC(GetC(a_1164, "c", ref _ic1185[159]), "close", ref _mc1186[77]);
} catch (System.Exception _ex1187) {
V e_1177 = default;
e_1177 = Caught(_ex1187);

}
return default;
}, 0, "", true), ((V)(500D)));
} catch (System.Exception _ex1188) {
V e_1189 = default;
e_1189 = Caught(_ex1188);

}
return default;
}, 0, "windOff", false);
padOn_665 = Fn((V _self1190, int _argc1191, V on_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
MC[] _mc1200 = _mc;
IC[] _ic1199 = _ic;
if (_self1190.IsNullish) _self1190 = GlobalV;
if (Truthy((on_1197 is var _t1198 && !Truthy(_t1198) ? _t1198 : (!(Truthy(pad_664)) ? V.True : V.False)))) {
pad_664 = InvokeC(ctx_582, "D", ref _mc1200[78], ((V)("div")), Lit(ref _sh[32], _ln[32], ((V)("ygs-pad")), ((V)("position:absolute;inset:0;pointer-events:none;z-index:7"))), GetC(GetC(ctx_582, "crl", ref _ic1199[161]), "parentNode", ref _ic1199[162]));
InvokeC(Arr(Arr(((V)((-1D))), ((V)("left:3.5%")), ((V)("M15 5L8 12L15 19"))), Arr(((V)(1D)), ((V)("right:3.5%")), ((V)("M9 5L16 12L9 19")))), "forEach", ref _mc1200[86], Fn((V _arrowThis1214, int _argc1201, V _a1203, V _a1204, V _a1205, V _a1206, V[] _rest1202) => {
MC[] _mc1216 = _mc;
IC[] _ic1217 = _ic;
V b_1215 = default;
V d_1209 = default;
V side_1211 = default;
V path_1213 = default;
{ V _t1207 = ListOf(_a1203);
{ V _t1208 = GetIdx(_t1207, 0D);
d_1209 = _t1208; }
{ V _t1210 = GetIdx(_t1207, 1D);
side_1211 = _t1210; }
{ V _t1212 = GetIdx(_t1207, 2D);
path_1213 = _t1212; }
}
b_1215 = InvokeC(ctx_582, "D", ref _mc1216[79], ((V)("div")), Lit(ref _sh[33], _ln[33], ((V)("ygs-btn")), ((V)(JsStrBuf.Begin().S("position:absolute;top:calc(50% - 9cqh);").V(side_1211).S(";width:18cqh;height:18cqh;border-radius:50%;pointer-events:auto;touch-action:none;cursor:pointer;-webkit-tap-highlight-color:transparent;background:rgba(255,255,255,0.82);border:0.9cqh solid #4a1a73;box-shadow:0 0.9cqh 0 #4a1a73;display:flex;align-items:center;justify-content:center;transition:transform 0.08s").End()))), pad_664);
SetC(b_1215, "innerHTML", ((V)(JsStrBuf.Begin().S("<svg viewBox=\"0 0 24 24\" style=\"width:62%;height:62%;pointer-events:none\"><path d=\"").V(path_1213).S("\" fill=\"none\" stroke=\"#4a1a73\" stroke-width=\"3.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>").End())), ref _ic1217[163]);
InvokeC(b_1215, "addEventListener", ref _mc1216[82], ((V)("pointerdown")), Fn((V _arrowThis1225, int _argc1218, V e_1224, V _a1221, V _a1222, V _a1223, V[] _rest1219) => {
MC[] _mc1226 = _mc;
IC[] _ic1227 = _ic;
InvokeC(e_1224, "preventDefault", ref _mc1226[80]);
InvokeC(e_1224, "stopPropagation", ref _mc1226[81]);
if (!SEqS(GetC(st_662, "phase", ref _ic1227[164]), "ride")) {
return default;
}
Call(lane_666, V.Undef, d_1209);
SetC(GetC(b_1215, "style", ref _ic1227[165]), "transform", ((V)("translateY(0.7cqh) scale(0.92)")), ref _ic1227[166]);
Call(GV("setTimeout", ref _ic1227[171]), V.Undef, Fn((V _arrowThis1242, int _argc1236, V _a1238, V _a1239, V _a1240, V _a1241, V[] _rest1237) => {
IC[] _ic1243 = _ic;
SetC(GetC(b_1215, "style", ref _ic1243[169]), "transform", ((V)("")), ref _ic1243[170]);
return default;
}, 0, "", true), ((V)(120D)));
return default;
}, 1, "", true));
InvokeC(Arr(((V)("pointerup")), ((V)("pointermove")), ((V)("click")), ((V)("touchstart"))), "forEach", ref _mc1216[85], Fn((V _arrowThis1251, int _argc1244, V ev_1250, V _a1247, V _a1248, V _a1249, V[] _rest1245) => {
MC[] _mc1261 = _mc;
return InvokeC(b_1215, "addEventListener", ref _mc1261[84], ev_1250, Fn((V _arrowThis1259, int _argc1252, V e_1258, V _a1255, V _a1256, V _a1257, V[] _rest1253) => {
MC[] _mc1260 = _mc;
return InvokeC(e_1258, "stopPropagation", ref _mc1260[83]);
}, 1, "", true));
}, 1, "", true));
return default;
}, 1, "", true));
}
if (Truthy(pad_664)) {
SetC(GetC(pad_664, "style", ref _ic1199[172]), "display", ((V)((Truthy(on_1197) ? "" : "none"))), ref _ic1199[173]);
}
return default;
}, 1, "padOn", false);
lane_666 = Fn((V _self1262, int _argc1263, V d_1269, V _a1266, V _a1267, V _a1268, V[] _rest1264) => {
IC[] _ic1271 = _ic;
V o_1270 = default;
if (_self1262.IsNullish) _self1262 = GlobalV;
o_1270 = GetC(st_662, "lane", ref _ic1271[174]);
SetC(st_662, "lane", Call(cl_18, V.Undef, Add(GetC(st_662, "lane", ref _ic1271[175]), d_1269), ((V)(0D)), ((V)(2D))), ref _ic1271[176]);
SetC(st_662, "tgt", GetK(LANES_39, GetC(st_662, "lane", ref _ic1271[177])), ref _ic1271[178]);
if ((!SEq(GetC(st_662, "lane", ref _ic1271[179]), o_1270) && SEqS(GetC(st_662, "phase", ref _ic1271[180]), "ride"))) {
Tup p_1272 = default;
p_1272 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic1271[181]), GetC(st_662, "l", ref _ic1271[182]), GetC(st_662, "h", ref _ic1271[183]));
Invoke(ctx_582, "burst", ((V)((ToNum(p_1272.Get(0)) - 14D))), Add(p_1272.Get(1), ((V)(6D))), ((V)("drop")), ((V)(5D)), Lit(ref _sh[34], _ln[34], ((V)("#ffffff")), ((V)(90D))));
}
return default;
}, 1, "lane", false);
reset_667 = Fn((V _self1273, int _argc1274, V _a1276, V _a1277, V _a1278, V _a1279, V[] _rest1275) => {
MC[] _mc1280 = _mc;
IC[] _ic1281 = _ic;
if (_self1273.IsNullish) _self1273 = GlobalV;
Object_assign(st_662, Lit(ref _sh[35], _ln[35], ((V)(1D)), ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
InvokeC(alive_640, "forEach", ref _mc1280[87], despawn_643);
alive_640 = Arr();
items_638 = Call(gen_641, V.Undef, ((V)((1234D + System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic1281[184]), "random", ref _mc1280[88])) * 9000D))))));
nextI_639 = 0D;
{
foreach (V _k1282 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc1280[89])).V)) {
V i_1283 = default;
i_1283 = _k1282;
Call(dropChunk_635, V.Undef, i_1283);
}
}
Call(buildStatic_637, V.Undef);
InvokeC(me_652, "hide", ref _mc1280[90], (false ? V.True : V.False));
InvokeC(me_652, "play", ref _mc1280[91], ((V)("idle")));
return default;
}, 0, "reset", false);
botSteer_670 = Fn((V _self1284, int _argc1285, V t_1291, V _a1288, V _a1289, V _a1290, V[] _rest1286) => {
MC[] _mc1306 = _mc;
IC[] _ic1296 = _ic;
V sk_1292 = default;
double ahead_1293 = 0;
V best_1294 = default;
double bs_1295 = 0;
if (_self1284.IsNullish) _self1284 = GlobalV;
if (((ToNum(t_1291) - ToNum(GetC(st_662, "botT", ref _ic1296[185]))) < (120D - (ToNum(GetC(st_662, "bot", ref _ic1296[186])) * 60D)))) {
return default;
}
SetC(st_662, "botT", t_1291, ref _ic1296[187]);
sk_1292 = GetC(st_662, "bot", ref _ic1296[188]);
ahead_1293 = (290D + (ToNum(sk_1292) * 370D));
best_1294 = GetC(st_662, "tgt", ref _ic1296[189]);
bs_1295 = (-1000000000D);
{
foreach (V _k1297 in new JsIter(LANES_39)) {
V c_1298 = default;
c_1298 = _k1297;
double sc_1299 = 0;
sc_1299 = ((-System.Math.Abs((ToNum(c_1298) - ToNum(GetC(st_662, "l", ref _ic1296[190]))))) * 0.6);
{
foreach (V _k1300 in new JsIter(alive_640)) {
V q_1301 = default;
q_1301 = _k1300;
double ds_1302 = 0;
V near_1303 = default;
double w_1304 = 0;
ds_1302 = (ToNum(GetC(q_1301, "s", ref _ic1296[191])) - ToNum(GetC(st_662, "s", ref _ic1296[192])));
if (Truthy(((((ds_1302 < (-10D)) || (ds_1302 > ahead_1293)) ? V.True : V.False) is var _t1305 && Truthy(_t1305) ? _t1305 : GetC(q_1301, "hit", ref _ic1296[193])))) {
continue;
}
near_1303 = (Lt(((V)(System.Math.Abs((ToNum(c_1298) - ToNum(GetC(q_1301, "l", ref _ic1296[194])))))), Add(Add(GetC(q_1301, "hw", ref _ic1296[195]), ((V)(RW_44))), ((V)(0.03)))) ? V.True : V.False);
w_1304 = (1D - ((ds_1302 / ahead_1293) * 0.5));
if (Truthy(near_1303)) {
sc_1299 = (sc_1299 + ((SEqS(GetC(q_1301, "k", ref _ic1296[200]), "hard") ? (-10D) : (SEqS(GetC(q_1301, "k", ref _ic1296[199]), "soft") ? (-6D) : (SEqS(GetC(q_1301, "k", ref _ic1296[198]), "mud") ? (-7D) : (SEqS(GetC(q_1301, "k", ref _ic1296[197]), "gold") ? 9D : (SEqS(GetC(q_1301, "k", ref _ic1296[196]), "boost") ? 7D : 0D))))) * w_1304));
}
}
}
if ((sc_1299 > bs_1295)) {
bs_1295 = sc_1299;
best_1294 = c_1298;
}
}
}
if (Lt(InvokeC(GV("Math", ref _ic1296[201]), "random", ref _mc1306[92]), sk_1292)) {
SetC(st_662, "tgt", best_1294, ref _ic1296[202]);
SetC(st_662, "lane", InvokeC(LANES_39, "indexOf", ref _mc1306[93], best_1294), ref _ic1296[203]);
}
return default;
}, 1, "botSteer", false);
hits_671 = Fn((V _self1307, int _argc1308, V _a1310, V _a1311, V _a1312, V _a1313, V[] _rest1309) => {
MC[] _mc1323 = _mc;
IC[] _ic1320 = _ic;
V L_1314 = default;
if (_self1307.IsNullish) _self1307 = GlobalV;
L_1314 = GetK(LOOK_65, look_587);
{
foreach (V _k1315 in new JsIter(alive_640)) {
V q_1316 = default;
q_1316 = _k1315;
Tup p_1317 = default;
V hard_1318 = default;
double dv_1319 = 0;
if (Truthy(((GetC(q_1316, "hit", ref _ic1320[204]) is var _t1321 && Truthy(_t1321) ? _t1321 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1316, "s", ref _ic1320[205])) - ToNum(GetC(st_662, "s", ref _ic1320[206])))))), Add(GetC(q_1316, "hs", ref _ic1320[207]), ((V)(10D)))) ? V.True : V.False)) is var _t1322 && Truthy(_t1322) ? _t1322 : (Gt(((V)(System.Math.Abs((ToNum(GetC(q_1316, "l", ref _ic1320[208])) - ToNum(GetC(st_662, "l", ref _ic1320[209])))))), Add(GetC(q_1316, "hw", ref _ic1320[210]), ((V)(RW_44)))) ? V.True : V.False)))) {
continue;
}
if ((GtN(GetC(st_662, "ha", ref _ic1320[211]), (ToNum(GetC(q_1316, "hh", ref _ic1320[212])) - 2D)) && !SEqS(GetC(q_1316, "k", ref _ic1320[213]), "ramp"))) {
continue;
}
p_1317 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic1320[214]), GetC(st_662, "l", ref _ic1320[215]), GetC(st_662, "h", ref _ic1320[216]));
if (SEqS(GetC(q_1316, "k", ref _ic1320[217]), "ramp")) {
if (LtN(GetC(st_662, "ha", ref _ic1320[218]), 8D)) {
SetC(q_1316, "hit", ((V)(1D)), ref _ic1320[219]);
SetC(st_662, "vh", ((V)(370D)), ref _ic1320[220]);
SetC(st_662, "ha", ((V)(Max(ToNum(GetC(st_662, "ha", ref _ic1320[221])), 1D))), ref _ic1320[222]);
InvokeC(SFX_21, "boing", ref _mc1323[94]);
InvokeC(ctx_582, "toast", ref _mc1323[95], ((V)("Hop!")), p_1317.Get(0), ((V)((ToNum(p_1317.Get(1)) - 70D))), ((V)("#ffffff")));
}
continue;
}
SetC(q_1316, "hit", ((V)(1D)), ref _ic1320[223]);
if ((SEqS(GetC(q_1316, "k", ref _ic1320[224]), "boost") || SEqS(GetC(q_1316, "k", ref _ic1320[225]), "gold"))) {
double dv_1324 = 0;
dv_1324 = (((SEqS(GetC(q_1316, "k", ref _ic1320[226]), "gold") ? 26D : 15D) * ToNum(GetC(L_1314, "boost", ref _ic1320[227]))) * (1D - (ToNum(GetC(st_662, "v", ref _ic1320[228])) / 240D)));
OpSetC(st_662, "v", 0, ((V)(dv_1324)), ref _ic1320[229]);
SetC(st_662, "boostT", ((V)(0.7)), ref _ic1320[230]);
SetC(st_662, "punch", ((V)(1D)), ref _ic1320[231]);
IncM(st_662, "boosts", 1D, false);
InvokeC(SFX_21, "whoosh", ref _mc1323[96]);
if (SEqS(GetC(q_1316, "k", ref _ic1320[232]), "gold")) {
InvokeC(SFX_21, "pop", ref _mc1323[97]);
}
InvokeC(ctx_582, "toast", ref _mc1323[98], ((V)(JsStrBuf.Begin().S((SEqS(GetC(q_1316, "k", ref _ic1320[233]), "gold") ? "Turbo! +" : "Splash! +")).N(Round(dv_1324)).End())), Add(p_1317.Get(0), ((V)(20D))), ((V)((ToNum(p_1317.Get(1)) - 80D))), ((V)((SEqS(GetC(q_1316, "k", ref _ic1320[234]), "gold") ? "#ffe36e" : "#bfe8ff"))));
Invoke(ctx_582, "burst", p_1317.Get(0), ((V)((ToNum(p_1317.Get(1)) - 10D))), ((V)((SEqS(GetC(q_1316, "k", ref _ic1320[235]), "gold") ? "star" : "drop"))), ((V)(14D)), Lit(ref _sh[36], _ln[36], ((V)(160D)), ((V)(2.4))));
if (Truthy(GetC(q_1316, "el", ref _ic1320[236]))) {
SetC(GetC(GetC(q_1316, "el", ref _ic1320[237]), "style", ref _ic1320[238]), "opacity", ((V)(0.45)), ref _ic1320[239]);
}
continue;
}
if (SEqS(GetC(q_1316, "k", ref _ic1320[240]), "mud")) {
SetC(st_662, "mud", ((V)(0.55)), ref _ic1320[241]);
IncM(st_662, "bonks", 1D, false);
InvokeC(SFX_21, "thud", ref _mc1323[99]);
InvokeC(ctx_582, "toast", ref _mc1323[100], ((V)("Mud!")), Add(p_1317.Get(0), ((V)(20D))), ((V)((ToNum(p_1317.Get(1)) - 80D))), ((V)("#e2b98a")));
Invoke(ctx_582, "burst", p_1317.Get(0), ((V)((ToNum(p_1317.Get(1)) - 6D))), ((V)("dust")), ((V)(10D)), Lit(ref _sh[37], _ln[37], ((V)("#8a5a34")), ((V)(90D))));
continue;
}
hard_1318 = (SEqS(GetC(q_1316, "k", ref _ic1320[242]), "hard") ? V.True : V.False);
dv_1319 = ((Truthy(hard_1318) ? (9D + (0.25 * (ToNum(GetC(st_662, "v", ref _ic1320[243])) - VB_38))) : (5D + (0.12 * (ToNum(GetC(st_662, "v", ref _ic1320[244])) - VB_38)))) * ToNum(GetC(L_1314, "hit", ref _ic1320[245])));
SetC(st_662, "v", ((V)(Max((VB_38 * (Truthy(hard_1318) ? 0.7 : 0.85)), (ToNum(GetC(st_662, "v", ref _ic1320[246])) - dv_1319)))), ref _ic1320[247]);
SetC(st_662, "stun", ((V)((Truthy(hard_1318) ? 0.6 : 0.35))), ref _ic1320[248]);
IncM(st_662, "bonks", 1D, false);
SetC(st_662, "shake", ((V)((Truthy(hard_1318) ? 7D : 3.5))), ref _ic1320[249]);
SetC(st_662, "lv", Add((GetC(st_662, "lv", ref _ic1320[250]) is var _t1325 && Truthy(_t1325) ? _t1325 : ((V)(0D))), ((V)((Gt(GetC(st_662, "l", ref _ic1320[251]), GetC(q_1316, "l", ref _ic1320[252])) ? 2.4 : (-2.4))))), ref _ic1320[253]);
if (Truthy(hard_1318)) {
InvokeC(SFX_21, "thud", ref _mc1323[101]);
InvokeC(me_652, "play", ref _mc1323[102], ((V)("surprised")));
Call(GV("setTimeout", ref _ic1320[256]), V.Undef, Fn((V _arrowThis1342, int _argc1336, V _a1338, V _a1339, V _a1340, V _a1341, V[] _rest1337) => {
MC[] _mc1344 = _mc;
IC[] _ic1343 = _ic;
return ((SEqS(GetC(st_662, "phase", ref _ic1343[255]), "ride") ? V.True : V.False) is var _t1345 && !Truthy(_t1345) ? _t1345 : InvokeC(me_652, "play", ref _mc1344[104], ((V)("idle"))));
}, 0, "", true), ((V)(650D)));
} else {
InvokeC(SFX_21, "pop", ref _mc1323[105]);
}
InvokeC(ctx_582, "toast", ref _mc1323[106], ((V)(JsStrBuf.Begin().S((Truthy(hard_1318) ? "Bonk! -" : "Oof! -")).N(Round(dv_1319)).End())), Add(p_1317.Get(0), ((V)(20D))), ((V)((ToNum(p_1317.Get(1)) - 80D))), ((V)("#ffb0a0")));
Invoke(ctx_582, "burst", p_1317.Get(0), ((V)((ToNum(p_1317.Get(1)) - 30D))), ((V)((Truthy(hard_1318) ? "star" : "dust"))), ((V)((Truthy(hard_1318) ? 8D : 9D))), Lit(ref _sh[38], _ln[38], ((V)(110D)), (SEqS(GetC(q_1316, "t", ref _ic1320[259]), "sand") ? ((V)("#f1d48a")) : (SEqS(GetC(q_1316, "t", ref _ic1320[258]), "leaves") ? ((V)("#ff9a3a")) : (SEqS(GetC(q_1316, "t", ref _ic1320[257]), "hay") ? ((V)("#f2cf6a")) : V.Undef)))));
if (Truthy(((GetC(q_1316, "el", ref _ic1320[260]) is var _t1346 && !Truthy(_t1346) ? _t1346 : (!SEqS(GetC(q_1316, "t", ref _ic1320[261]), "rock") ? V.True : V.False)) is var _t1347 && !Truthy(_t1347) ? _t1347 : (!SEqS(GetC(q_1316, "t", ref _ic1320[262]), "log") ? V.True : V.False)))) {
InvokeC(GetC(GetC(q_1316, "el", ref _ic1320[263]), "classList", ref _ic1320[264]), "add", ref _mc1323[107], ((V)("ygs-hit")));
}
}
}
return default;
}, 0, "hits", false);
launch_672 = Fn((V _self1348, int _argc1349, V _a1351, V _a1352, V _a1353, V _a1354, V[] _rest1350) => {
MC[] _mc1359 = _mc;
IC[] _ic1358 = _ic;
double vs_1355 = 0;
Tup p_1356 = default;
Tup tr_1357 = default;
if (_self1348.IsNullish) _self1348 = GlobalV;
SetC(st_662, "phase", ((V)("fly")), ref _ic1358[265]);
SetC(st_662, "lipV", GetC(st_662, "v", ref _ic1358[266]), ref _ic1358[267]);
SetC(st_662, "tf", tNow_656, ref _ic1358[268]);
vs_1355 = (ToNum(GetC(st_662, "v", ref _ic1358[269])) * KV_40);
SetC(st_662, "vs", ((V)((vs_1355 * 0.45))), ref _ic1358[270]);
SetC(st_662, "vh", ((V)((360D + (0.35 * vs_1355)))), ref _ic1358[271]);
SetC(st_662, "h", Call(HS_61, V.Undef, ((V)(LEN_46))), ref _ic1358[272]);
InvokeC(SFX_21, "boing", ref _mc1359[108]);
InvokeC(SFX_21, "whoosh", ref _mc1359[109]);
p_1356 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic1358[273]), GetC(st_662, "l", ref _ic1358[274]), GetC(st_662, "h", ref _ic1358[275]));
Invoke(ctx_582, "burst", p_1356.Get(0), p_1356.Get(1), ((V)("drop")), ((V)(16D)), Lit(ref _sh[39], _ln[39], ((V)(170D))));
tr_1357 = CallT(tierOf_63, V.Undef, GetC(st_662, "v", ref _ic1358[276]));
Invoke(ctx_582, "toast", ((V)(JsStrBuf.Begin().N(Round(ToNum(GetC(st_662, "v", ref _ic1358[277])))).S(" km/h!").End())), ((V)((ToNum(W_585) / 2D))), ((V)(96D)), tr_1357.Get(2), (true ? V.True : V.False));
if ((Round(ToNum(GetC(st_662, "v", ref _ic1358[278]))) >= 75D)) {
Call(GV("setTimeout", ref _ic1358[281]), V.Undef, Fn((V _arrowThis1376, int _argc1370, V _a1372, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
MC[] _mc1378 = _mc;
IC[] _ic1377 = _ic;
return ((SEqS(GetC(st_662, "phase", ref _ic1377[280]), "fly") ? V.True : V.False) is var _t1379 && !Truthy(_t1379) ? _t1379 : InvokeC(ctx_582, "toast", ref _mc1378[111], ((V)("Wheee!")), ((V)((ToNum(W_585) / 2D))), ((V)(150D)), ((V)("#ffffff"))));
}, 0, "", true), ((V)(250D)));
}
friends_657 = InvokeC(InvokeC(ctx_582, "opponent", ref _mc1359[114], ((V)(4D))), "map", ref _mc1359[115], Fn((V _arrowThis1388, int _argc1380, V key_1386, V i_1387, V _a1384, V _a1385, V[] _rest1381) => {
MC[] _mc1390 = _mc;
V c_1389 = default;
c_1389 = InvokeC(ctx_582, "creature", ref _mc1390[112], key_1386, Lit(ref _sh[40], _ln[40], ((V)((SEqN(i_1387, 1D) ? (-20D) : (SEqN(i_1387, 2D) ? 20D : 0D))))));
InvokeC(c_1389, "hide", ref _mc1390[113], (true ? V.True : V.False));
return Lit(ref _sh[41], _ln[41], c_1389, key_1386);
return default;
}, 2, "", true));
Call(windSet_650, V.Undef, GetC(st_662, "v", ref _ic1358[282]), (false ? V.True : V.False));
return default;
}, 0, "launch", false);
transition_673 = Fn((V _self1391, int _argc1392, V _a1394, V _a1395, V _a1396, V _a1397, V[] _rest1393) => {
MC[] _mc1401 = _mc;
IC[] _ic1400 = _ic;
V t0_1398 = default;
V fade_1399 = default;
if (_self1391.IsNullish) _self1391 = GlobalV;
SetC(st_662, "tr", ((V)(1D)), ref _ic1400[283]);
t0_1398 = InvokeC(GV("performance", ref _ic1400[284]), "now", ref _mc1401[116]);
InvokeC(SFX_21, "whoosh", ref _mc1401[117]);
fade_1399 = Fn((V _arrowThis1408, int _argc1402, V _a1404, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
MC[] _mc1413 = _mc;
IC[] _ic1412 = _ic;
double u_1409 = 0;
V t1_1410 = default;
V @out_1411 = default;
u_1409 = ((ToNum(InvokeC(GV("performance", ref _ic1412[285]), "now", ref _mc1413[118])) - ToNum(t0_1398)) / 160D);
InvokeC(flash_647, "setAttribute", ref _mc1413[119], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, u_1409)))));
if ((u_1409 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1412[286]), V.Undef, fade_1399);
}
InvokeC(Arr(slideBg_588, wL_589, skyR_593, wB_594, wF_603, speedL_611), "forEach", ref _mc1413[120], Fn((V _arrowThis1421, int _argc1414, V e_1420, V _a1417, V _a1418, V _a1419, V[] _rest1415) => {
IC[] _ic1422 = _ic;
return SetC(GetC(e_1420, "style", ref _ic1422[287]), "display", ((V)("none")), ref _ic1422[288]);
}, 1, "", true));
SetC(stands_614, "length", ((V)(0D)), ref _ic1412[289]);
SetC(GetC(scB_602, "style", ref _ic1412[290]), "display", ((V)("")), ref _ic1412[291]);
SetC(GetC(scF_610, "style", ref _ic1412[292]), "display", ((V)("")), ref _ic1412[293]);
Call(windOff_651, V.Undef);
if ((Round(ToNum(GetC(st_662, "lipV", ref _ic1412[294]))) >= 90D)) {
dive_659 = Call(diveScene_678, V.Undef);
SetC(st_662, "phase", ((V)("dive")), ref _ic1412[295]);
} else {
pool_658 = Call(poolScene_679, V.Undef);
SetC(st_662, "phase", ((V)("pool")), ref _ic1412[296]);
}
t1_1410 = InvokeC(GV("performance", ref _ic1412[297]), "now", ref _mc1413[121]);
@out_1411 = Fn((V _arrowThis1429, int _argc1423, V _a1425, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
MC[] _mc1432 = _mc;
IC[] _ic1431 = _ic;
double v_1430 = 0;
v_1430 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1431[298]), "now", ref _mc1432[122])) - ToNum(t1_1410)) / 320D));
InvokeC(flash_647, "setAttribute", ref _mc1432[123], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1430)))));
if ((v_1430 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1431[299]), V.Undef, @out_1411);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1412[300]), V.Undef, @out_1411);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1400[301]), V.Undef, fade_1399);
return default;
}, 0, "transition", false);
beep_677 = Fn((V _self1433, int _argc1434, V f0_1440, V f1_1441, V dur_1442, V vol_1443, V[] _rest1435) => {
MC[] _mc1454 = _mc;
IC[] _ic1452 = _ic;
V a_1447 = default;
V t_1448 = default;
V o_1449 = default;
V g_1450 = default;
V type_1444 = default;
V delay_1445 = default;
V nm_1446 = default;
if (_self1433.IsNullish) _self1433 = GlobalV;
type_1444 = (_argc1434 > 4 ? _rest1435[0] : V.Undef);
delay_1445 = (_argc1434 > 5 ? _rest1435[1] : V.Undef);
nm_1446 = (_argc1434 > 6 ? _rest1435[2] : V.Undef);
if (Truthy(NOAC_675)) {
if (Truthy((nm_1446 is var _t1451 && !Truthy(_t1451) ? _t1451 : GetK(SFX_21, nm_1446)))) {
InvokeK(SFX_21, nm_1446);
}
return default;
}
a_1447 = Call(snd_676, V.Undef);
if (!(Truthy(a_1447))) {
return default;
}
t_1448 = Add(GetC(a_1447, "currentTime", ref _ic1452[302]), (delay_1445 is var _t1453 && Truthy(_t1453) ? _t1453 : ((V)(0D))));
o_1449 = InvokeC(a_1447, "createOscillator", ref _mc1454[124]);
g_1450 = InvokeC(a_1447, "createGain", ref _mc1454[125]);
SetC(o_1449, "type", (type_1444 is var _t1455 && Truthy(_t1455) ? _t1455 : ((V)("sine"))), ref _ic1452[303]);
InvokeC(GetC(o_1449, "frequency", ref _ic1452[304]), "setValueAtTime", ref _mc1454[126], f0_1440, t_1448);
InvokeC(GetC(o_1449, "frequency", ref _ic1452[305]), "exponentialRampToValueAtTime", ref _mc1454[127], f1_1441, Add(t_1448, dur_1442));
InvokeC(GetC(g_1450, "gain", ref _ic1452[306]), "setValueAtTime", ref _mc1454[128], ((V)(0.0001)), t_1448);
InvokeC(GetC(g_1450, "gain", ref _ic1452[307]), "exponentialRampToValueAtTime", ref _mc1454[129], vol_1443, Add(t_1448, ((V)(Min(0.06, (ToNum(dur_1442) / 4D))))));
InvokeC(GetC(g_1450, "gain", ref _ic1452[308]), "setValueAtTime", ref _mc1454[130], vol_1443, Add(t_1448, ((V)((ToNum(dur_1442) * 0.8)))));
InvokeC(GetC(g_1450, "gain", ref _ic1452[309]), "exponentialRampToValueAtTime", ref _mc1454[131], ((V)(0.0001)), Add(t_1448, dur_1442));
InvokeC(o_1449, "connect", ref _mc1454[132], g_1450);
InvokeC(g_1450, "connect", ref _mc1454[133], GetC(a_1447, "destination", ref _ic1452[310]));
InvokeC(o_1449, "start", ref _mc1454[134], t_1448);
InvokeC(o_1449, "stop", ref _mc1454[135], Add(Add(t_1448, dur_1442), ((V)(0.02))));
return default;
}, 7, "beep", false);
diveScene_678 = Fn((V _self1456, int _argc1457, V _a1459, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
MC[] _mc1503 = _mc;
IC[] _ic1474 = _ic;
V T0_1463 = default;
double DUR_1464 = 0;
V R_1465 = default;
V gB_1466 = default;
V gF_1467 = default;
V done_1468 = default;
V cloud_1469 = default;
V layer_1470 = default;
V far_1471 = default;
V mid_1472 = default;
V near_1473 = default;
if (_self1456.IsNullish) _self1456 = GlobalV;
T0_1463 = tNow_656;
DUR_1464 = 1500D;
R_1465 = Call(rnd_37, V.Undef, ((V)(9D)));
gB_1466 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scB_602);
gF_1467 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
done_1468 = (false ? V.True : V.False);
SetC(GetC(scB_602, "style", ref _ic1474[311]), "display", ((V)("")), ref _ic1474[312]);
SetC(GetC(scF_610, "style", ref _ic1474[313]), "display", ((V)("")), ref _ic1474[314]);
SetC(gB_1466, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"ygdSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2f7fe0\"/><stop offset=\"0.6\" stop-color=\"#6cbcff\"/><stop offset=\"1\" stop-color=\"#c8ecff\"/></linearGradient></defs>").S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").V(Add(H_586, ((V)(40D)))).S("\" fill=\"url(#ygdSky)\"/>").End())), ref _ic1474[315]);
cloud_1469 = Fn((V _arrowThis1483, int _argc1475, V s_1481, V o_1482, V _a1479, V _a1480, V[] _rest1476) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, s_1481)).S(")\" fill=\"#ffffff\" opacity=\"").V(o_1482).S("\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>").End()));
}, 2, "", true);
layer_1470 = Fn((V _arrowThis1496, int _argc1484, V n_1490, V par_1491, V s0_1492, V s1_1493, V[] _rest1485) => {
MC[] _mc1502 = _mc;
IC[] _ic1501 = _ic;
V L_1497 = default;
V o_1494 = default;
V spd_1495 = default;
o_1494 = (_argc1484 > 4 ? _rest1485[0] : V.Undef);
spd_1495 = (_argc1484 > 5 ? _rest1485[1] : V.Undef);
L_1497 = Arr();
{
double j_1498 = 0;
j_1498 = 0D;
while (true) {
if (!(Lt(((V)(j_1498)), n_1490))) break;
V e_1500 = default;
e_1500 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, par_1491);
SetC(e_1500, "innerHTML", Call(cloud_1469, V.Undef, Add(s0_1492, ((V)((ToNum(Call(R_1465, V.Undef)) * (ToNum(s1_1493) - ToNum(s0_1492)))))), o_1494), ref _ic1501[316]);
PushC(L_1497, ref _mc1502[136], Lit(ref _sh[42], _ln[42], e_1500, ((V)(((ToNum(Add(((V)(j_1498)), Call(R_1465, V.Undef))) / ToNum(n_1490)) * ToNum(W_585)))), ((V)(((ToNum(Call(R_1465, V.Undef)) * ToNum(Add(H_586, ((V)(300D))))) - 150D))), ((V)((ToNum(spd_1495) * (0.8 + (ToNum(Call(R_1465, V.Undef)) * 0.4)))))));
j_1498++;
}
}
return L_1497;
return default;
}, 6, "", true);
far_1471 = Call(layer_1470, V.Undef, ((V)(9D)), gB_1466, ((V)(0.5)), ((V)(0.9)), ((V)(0.55)), ((V)(260D)));
mid_1472 = Call(layer_1470, V.Undef, ((V)(5D)), gB_1466, ((V)(1.2)), ((V)(1.8)), ((V)(0.85)), ((V)(760D)));
near_1473 = Call(layer_1470, V.Undef, ((V)(3D)), gF_1467, ((V)(2.6)), ((V)(3.6)), ((V)(0.5)), ((V)(1700D)));
InvokeC(me_652, "hide", ref _mc1503[137], (false ? V.True : V.False));
InvokeC(me_652, "yaw", ref _mc1503[138], ((V)(0D)));
InvokeC(me_652, "depth", ref _mc1503[139], ((V)(0D)));
InvokeC(me_652, "play", ref _mc1503[140], ((V)("idle")));
InvokeC(ctx_582, "timer", ref _mc1503[141], ((V)("")));
Call(beep_677, V.Undef, ((V)(1700D)), ((V)(520D)), ((V)(1.45)), ((V)(0.07)), ((V)("sine")), ((V)(0D)), ((V)("whoosh")));
return NewObj(1).Put("update", Fn((V _self1504, int _argc1505, V dt_1511, V t_1512, V _a1509, V _a1510, V[] _rest1506) => {
MC[] _mc1536 = _mc;
IC[] _ic1537 = _ic;
double u_1513 = 0;
double q_1514 = 0;
double acc_1515 = 0;
V y_1516 = default;
if (_self1504.IsNullish) _self1504 = GlobalV;
u_1513 = ((ToNum(t_1512) - ToNum(T0_1463)) / DUR_1464);
q_1514 = ((ToNum(t_1512) - ToNum(T0_1463)) / 1000D);
acc_1515 = (1D + (1.2 * ToNum(Call(cl_18, V.Undef, ((V)(((u_1513 - 0.75) / 0.25))), ((V)(0D)), ((V)(1D))))));
InvokeC(Arr(far_1471, mid_1472, near_1473), "forEach", ref _mc1536[144], Fn((V _arrowThis1524, int _argc1517, V L_1523, V _a1520, V _a1521, V _a1522, V[] _rest1518) => {
MC[] _mc1535 = _mc;
return InvokeC(L_1523, "forEach", ref _mc1535[143], Fn((V _arrowThis1532, int _argc1525, V c_1531, V _a1528, V _a1529, V _a1530, V[] _rest1526) => {
MC[] _mc1534 = _mc;
IC[] _ic1533 = _ic;
OpSetC(c_1531, "y", 1, ((V)(((ToNum(GetC(c_1531, "spd", ref _ic1533[317])) * acc_1515) * ToNum(dt_1511)))), ref _ic1533[318]);
if (LtN(GetC(c_1531, "y", ref _ic1533[319]), (-220D))) {
SetC(c_1531, "y", Add(Add(H_586, ((V)(160D))), ((V)((ToNum(Call(R_1465, V.Undef)) * 120D)))), ref _ic1533[320]);
SetC(c_1531, "x", ((V)((ToNum(Call(R_1465, V.Undef)) * ToNum(W_585)))), ref _ic1533[321]);
}
InvokeC(GetC(c_1531, "e", ref _ic1533[324]), "setAttribute", ref _mc1534[142], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(c_1531, "x", ref _ic1533[322]))).S(" ").V(Call(r2_20, V.Undef, GetC(c_1531, "y", ref _ic1533[323]))).S(")").End())));
return default;
}, 1, "", true));
}, 1, "", true));
y_1516 = ((u_1513 < 0.18) ? Call(lerp_19, V.Undef, ((V)((-130D))), ((V)((ToNum(H_586) * 0.56))), ((V)((1D - Pow((1D - (u_1513 / 0.18)), 2D))))) : ((V)(((u_1513 > 0.8) ? ((ToNum(H_586) * 0.56) + (Pow(ToNum(Call(cl_18, V.Undef, ((V)(((u_1513 - 0.8) / 0.2))), ((V)(0D)), ((V)(1D)))), 2D) * ((ToNum(H_586) * 0.6) + 170D))) : ((ToNum(H_586) * 0.56) + (6D * FdLibm.Sin((q_1514 * 9D))))))));
InvokeC(me_652, "set", ref _mc1536[147], ((V)((((ToNum(W_585) / 2D) + (10D * FdLibm.Sin((q_1514 * 3D)))) + ((ToNum(InvokeC(GV("Math", ref _ic1537[325]), "random", ref _mc1536[145])) - 0.5) * 3D)))), Add(y_1516, ((V)(((ToNum(InvokeC(GV("Math", ref _ic1537[326]), "random", ref _mc1536[146])) - 0.5) * 3D)))), ((V)(150D)));
InvokeC(me_652, "rot", ref _mc1536[148], ((V)((5D * FdLibm.Sin((q_1514 * 4D))))), ((V)(50D)), ((V)(60D)));
InvokeC(me_652, "pose", ref _mc1536[149], NewObj(9).Spread(Call(HUP_661, V.Undef, ((V)(q_1514)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_1514 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_1514 * 19D))))))).Put("wide", ((V)(1D))).Put("open", ((V)(0.9))).Put("bristle", ((V)(1D))).Put("earL", ((V)((18D * FdLibm.Sin((q_1514 * 40D)))))).Put("earR", ((V)(((-18D) * FdLibm.Sin((q_1514 * 40D)))))).Put("sq", ((V)((-0.06)))).V);
if (((u_1513 >= 1D) && !(Truthy(done_1468)))) {
V t0_1538 = default;
V fade_1539 = default;
done_1468 = (true ? V.True : V.False);
t0_1538 = InvokeC(GV("performance", ref _ic1537[327]), "now", ref _mc1536[150]);
fade_1539 = Fn((V _arrowThis1546, int _argc1540, V _a1542, V _a1543, V _a1544, V _a1545, V[] _rest1541) => {
MC[] _mc1551 = _mc;
IC[] _ic1550 = _ic;
double w_1547 = 0;
V t1_1548 = default;
V @out_1549 = default;
w_1547 = ((ToNum(InvokeC(GV("performance", ref _ic1550[328]), "now", ref _mc1551[151])) - ToNum(t0_1538)) / 110D);
InvokeC(flash_647, "setAttribute", ref _mc1551[152], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, w_1547)))));
if ((w_1547 < 1D)) {
return Call(GV("requestAnimationFrame", ref _ic1550[329]), V.Undef, fade_1539);
}
InvokeC(gB_1466, "remove", ref _mc1551[153]);
InvokeC(gF_1467, "remove", ref _mc1551[154]);
InvokeC(me_652, "rot", ref _mc1551[155], ((V)(0D)));
dive_659 = V.Null;
pool_658 = Call(poolScene_679, V.Undef);
SetC(st_662, "phase", ((V)("pool")), ref _ic1550[330]);
t1_1548 = InvokeC(GV("performance", ref _ic1550[331]), "now", ref _mc1551[156]);
@out_1549 = Fn((V _arrowThis1558, int _argc1552, V _a1554, V _a1555, V _a1556, V _a1557, V[] _rest1553) => {
MC[] _mc1561 = _mc;
IC[] _ic1560 = _ic;
double v_1559 = 0;
v_1559 = (1D - ((ToNum(InvokeC(GV("performance", ref _ic1560[332]), "now", ref _mc1561[157])) - ToNum(t1_1548)) / 280D));
InvokeC(flash_647, "setAttribute", ref _mc1561[158], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Max(0D, v_1559)))));
if ((v_1559 > 0D)) {
Call(GV("requestAnimationFrame", ref _ic1560[333]), V.Undef, @out_1549);
}
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1550[334]), V.Undef, @out_1549);
return default;
}, 0, "", true);
Call(GV("requestAnimationFrame", ref _ic1537[335]), V.Undef, fade_1539);
}
return default;
}, 2, "update", false)).V;
return default;
}, 0, "diveScene", false);
poolScene_679 = Fn((V _self1562, int _argc1563, V _a1565, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
MC[] _mc2544 = _mc;
IC[] _ic2517 = _ic;
V k_1569 = default;
V v_1570 = default;
Tup tr_1571 = default;
double pts_1572 = 0;
double PX_1573 = 0;
double PY_1574 = 0;
double RX_1575 = 0;
double RY_1576 = 0;
double TB_1577 = 0;
double IR_1578 = 0;
double WY_1579 = 0;
double LX_1580 = 0;
V ell_1581 = default;
JsStrBuf b_1582 = null;
V R_1583 = default;
V water_1584 = default;
V duck_1585 = default;
V ballS_1586 = default;
V duckG_1587 = default;
V ballG_1588 = default;
V flood_1589 = default;
double YW_1590 = 0;
V splG_1591 = default;
V wc_1592 = default;
V waterF_1593 = default;
V ringG_1594 = default;
V rings_1595 = default;
V front_1596 = default;
V spillG_1597 = default;
JsStrBuf f_1598 = null;
V spots_1599 = default;
double vr_1600 = 0;
double LV_1601 = 0;
V BIG_1602 = default;
double PLAY_1603 = 0;
V T0p_1604 = default;
V noticeAt_1605 = default;
V fallAt_1606 = default;
V hitAt_1607 = default;
V fx_1608 = default;
V pre_1609 = default;
V BIGs_1610 = default;
V hit_1611 = default;
V WO_1612 = default;
V WB_1613 = default;
V WL_1614 = default;
double km_1615 = 0;
double HSTOP_1616 = 0;
double H1_1617 = 0;
double R1_1618 = 0;
double H2_1619 = 0;
double WC_1620 = 0;
double CV_1621 = 0;
V LENS_1622 = default;
double T2_1623 = 0;
double HOLD_1624 = 0;
double T3_1625 = 0;
double POP_1626 = 0;
V Rq_1627 = default;
V ringL_1628 = default;
V backG_1629 = default;
V colG_1630 = default;
V frontG_1631 = default;
V dropG_1632 = default;
V foam_1633 = default;
V foamPatch_1634 = default;
V srings_1635 = default;
V minis_1636 = default;
V splats_1637 = default;
V drops_1638 = default;
V spawn_1639 = default;
V inPool_1640 = default;
V su_1641 = default;
V land_1642 = default;
V crowns_1643 = default;
V crownUpd_1644 = default;
V colE_1645 = default;
V colC_1646 = default;
V colH_1647 = default;
double headOut_1648 = 0;
V colD_1649 = default;
V colUpd_1650 = default;
V bow_1651 = default;
V splashUpd_1652 = default;
double U0_1653 = 0;
double F0_1654 = 0;
double F1_1655 = 0;
double CR0_1656 = 0;
double CR1_1657 = 0;
double CBR_1658 = 0;
double CH_1659 = 0;
double CD_1660 = 0;
double CTOP_1661 = 0;
V cvId_1662 = default;
V cvG_1663 = default;
V lensG_1664 = default;
V cvClip_1665 = default;
V cvBody_1666 = default;
V cvIn_1667 = default;
V cvLight_1668 = default;
V cvFoam_1669 = default;
V cvEdge_1670 = default;
V cvRim_1671 = default;
V caus_1672 = default;
V bubs_1673 = default;
V strk_1674 = default;
double nB_1675 = 0;
V blg_1676 = default;
V fng_1677 = default;
V hmp_1678 = default;
V fdr_1679 = default;
V cspr_1680 = default;
double nL_1681 = 0;
V eTop_1682 = default;
V lens_1683 = default;
double cvSfx_1684 = 0;
double cvHit_1685 = 0;
V cvB_1686 = default;
V cvUpd_1687 = default;
V plumeP_1688 = default;
V fallP_1689 = default;
V shakeOff_1690 = default;
V laugh_1691 = default;
V shakeG_1692 = default;
V preScene_1693 = default;
V bigScene_1694 = default;
V boom_1695 = default;
if (_self1562.IsNullish) _self1562 = GlobalV;
crownUpd_1644 = Fn((V _self1696, int _argc1697, V c_1703, V w_1704, V _a1701, V _a1702, V[] _rest1698) => {
MC[] _mc1715 = _mc;
IC[] _ic1714 = _ic;
double up_1705 = 0;
V fall_1706 = default;
double hk_1707 = 0;
double rr_1708 = 0;
double ry_1709 = 0;
double tr_1710 = 0;
V P_1711 = default;
V half_1712 = default;
Tup fr_1713 = default;
if (_self1696.IsNullish) _self1696 = GlobalV;
if ((!(Truthy(GetC(c_1703, "on", ref _ic1714[336]))) || LtN(w_1704, 0D))) {
InvokeC(GetC(c_1703, "b", ref _ic1714[337]), "setAttribute", ref _mc1715[159], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1703, "f", ref _ic1714[338]), "setAttribute", ref _mc1715[160], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1703, "hl", ref _ic1714[339]), "setAttribute", ref _mc1715[161], ((V)("d")), ((V)("")));
return default;
}
up_1705 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1704) / 0.2))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1706 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1704) - 0.42) / 0.3))), ((V)(0D)), ((V)(1D)));
hk_1707 = (up_1705 * (1D - (ToNum(fall_1706) * ToNum(fall_1706))));
rr_1708 = (ToNum(GetC(c_1703, "R", ref _ic1714[340])) * ((0.45 + (0.55 * up_1705)) + (0.3 * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1704) / 0.9))), ((V)(0D)), ((V)(1D)))))));
ry_1709 = (rr_1708 * 0.24);
tr_1710 = (2.5 + (3D * km_1615));
P_1711 = FnTup((V _arrowThis1724, int _argc1716, V a_1722, V h_1723, V _a1720, V _a1721, V[] _rest1717) => {
IC[] _ic1728 = _ic;
double x_1725 = 0;
double y_1726 = 0;
double f_1727 = 0;
x_1725 = (FdLibm.Cos(ToNum(a_1722)) * rr_1708);
y_1726 = (FdLibm.Sin(ToNum(a_1722)) * ry_1709);
f_1727 = (1D + ((0.2 * ToNum(h_1723)) / Max(1D, ToNum(GetC(c_1703, "H", ref _ic1728[341])))));
return new Tup(((V)((LX_1580 + (x_1725 * f_1727)))), ((V)(((WY_1579 + (y_1726 * f_1727)) - ToNum(h_1723)))));
return default;
}, 2, "", true);
if ((GeN(w_1704, 0.42) && !(Truthy(GetC(c_1703, "out", ref _ic1714[342]))))) {
SetC(c_1703, "out", ((V)(1D)), ref _ic1714[343]);
{
double i_1729 = 0;
i_1729 = 0D;
while (true) {
if (!((i_1729 < (2D * ToNum(GetC(c_1703, "n", ref _ic1714[344])))))) break;
double a_1731 = 0;
Tup p_1732 = default;
a_1731 = ((i_1729 / (2D * ToNum(GetC(c_1703, "n", ref _ic1714[345])))) * ToNum(TAU_22));
p_1732 = CallT(P_1711, V.Undef, ((V)(a_1731)), ((V)((ToNum(GetC(c_1703, "H", ref _ic1714[346])) * 0.9))));
Call(spawn_1639, V.Undef, p_1732.Get(0), p_1732.Get(1), ((V)(((FdLibm.Cos(a_1731) * (50D + (140D * km_1615))) * (0.6 + (ToNum(Call(Rq_1627, V.Undef)) * 0.6))))), ((V)(((-(80D + (200D * km_1615))) * (0.5 + (ToNum(Call(Rq_1627, V.Undef)) * 0.6))))), ((V)((tr_1710 * 1.1))), ((V)(((WY_1579 + ((FdLibm.Sin(a_1731) * ry_1709) * 1.4)) + 6D))));
i_1729 = (i_1729 + 2D);
}
}
}
if ((hk_1707 < 0.02)) {
InvokeC(GetC(c_1703, "b", ref _ic1714[347]), "setAttribute", ref _mc1715[162], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1703, "f", ref _ic1714[348]), "setAttribute", ref _mc1715[163], ((V)("d")), ((V)("")));
InvokeC(GetC(c_1703, "hl", ref _ic1714[349]), "setAttribute", ref _mc1715[164], ((V)("d")), ((V)("")));
return default;
}
half_1712 = FnTup((V _arrowThis1742, int _argc1733, V a0_1739, V a1_1740, V tips_1741, V _a1738, V[] _rest1734) => {
MC[] _mc1755 = _mc;
IC[] _ic1748 = _ic;
V N_1743 = default;
V @base_1744 = default;
V top_1745 = default;
JsStrBuf tipd_1746 = null;
JsStrBuf d_1747 = null;
N_1743 = GetC(c_1703, "n", ref _ic1748[350]);
@base_1744 = Arr();
top_1745 = Arr();
tipd_1746 = JsStrBuf.Local("");
{
double i_1749 = 0;
i_1749 = 0D;
while (true) {
if (!(Le(((V)(i_1749)), N_1743))) break;
V a_1751 = default;
V spike_1752 = default;
double h_1753 = 0;
V p_1754 = default;
a_1751 = Add(a0_1739, ((V)((((ToNum(a1_1740) - ToNum(a0_1739)) * i_1749) / ToNum(N_1743)))));
spike_1752 = (((i_1749 % 2D) == 0D) ? V.True : V.False);
h_1753 = ((ToNum(GetC(c_1703, "H", ref _ic1748[351])) * hk_1707) * (Truthy(spike_1752) ? (0.85 + (0.3 * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((i_1749 * 2.7))), GetC(c_1703, "R", ref _ic1748[352]))))))) : 0.5));
PushC(@base_1744, ref _mc1755[165], Call(P_1711, V.Undef, a_1751, ((V)(0D))));
p_1754 = Call(P_1711, V.Undef, a_1751, ((V)(h_1753)));
PushC(top_1745, ref _mc1755[166], p_1754);
if (Truthy((spike_1752 is var _t1756 && !Truthy(_t1756) ? _t1756 : tips_1741))) {
tipd_1746.S("M").V(Call(r2_20, V.Undef, Add(GetI(p_1754, 0), ((V)(tr_1710))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetI(p_1754, 1)) - (tr_1710 * 0.6)))))).S("a").V(Call(r2_20, V.Undef, ((V)(tr_1710)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1710)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)(((-2D) * tr_1710))))).S(" 0a").V(Call(r2_20, V.Undef, ((V)(tr_1710)))).S(" ").V(Call(r2_20, V.Undef, ((V)(tr_1710)))).S(" 0 1 0 ").V(Call(r2_20, V.Undef, ((V)((2D * tr_1710))))).S(" 0");
}
i_1749++;
}
}
d_1747 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(@base_1744, "map", ref _mc1755[167], Fn((V _arrowThis1764, int _argc1757, V p_1763, V _a1760, V _a1761, V _a1762, V[] _rest1758) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1763, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1763, 1))).End()));
}, 1, "", true)), "join", ref _mc1755[168], ((V)("L")))).End());
{
V i_1765 = default;
i_1765 = N_1743;
while (true) {
if (!(GeN(i_1765, 0D))) break;
V p_1767 = default;
p_1767 = GetK(top_1745, i_1765);
if (SEq(i_1765, N_1743)) {
d_1747.S("L").V(Call(r2_20, V.Undef, GetI(p_1767, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1767, 1)));
} else {
V q_1768 = default;
q_1768 = GetK(top_1745, Add(i_1765, ((V)(1D))));
d_1747.S("Q").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_1767, 0), GetI(q_1768, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((Min(ToNum(GetI(p_1767, 1)), ToNum(GetI(q_1768, 1))) - 2D))))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1767, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_1767, 1)));
}
PostInc(ref i_1765, -1D);
}
}
return new Tup(((V)(string.Concat(d_1747.Str, "Z", tipd_1746.Str))), top_1745);
return default;
}, 3, "", true);
InvokeC(GetC(c_1703, "b", ref _ic1714[353]), "setAttribute", ref _mc1715[169], ((V)("d")), CallT(half_1712, V.Undef, ((V)(System.Math.PI)), TAU_22, ((hk_1707 > 0.5) ? V.True : V.False)).Get(0));
fr_1713 = CallT(half_1712, V.Undef, ((V)(0D)), ((V)(System.Math.PI)), ((hk_1707 > 0.5) ? V.True : V.False));
InvokeC(GetC(c_1703, "f", ref _ic1714[354]), "setAttribute", ref _mc1715[170], ((V)("d")), fr_1713.Get(0));
InvokeC(GetC(c_1703, "hl", ref _ic1714[356]), "setAttribute", ref _mc1715[174], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(fr_1713.Get(1), "slice", ref _mc1715[171], ((V)(2D)), ((V)((-2D)))), "map", ref _mc1715[172], Fn((V _arrowThis1776, int _argc1769, V p_1775, V _a1772, V _a1773, V _a1774, V[] _rest1770) => {
IC[] _ic1777 = _ic;
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, GetI(p_1775, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_1775, 1), ((V)(((ToNum(GetC(c_1703, "H", ref _ic1777[355])) * hk_1707) * 0.22)))))).End()));
}, 1, "", true)), "join", ref _mc1715[173], ((V)("L")))).End())));
return default;
}, 2, "crownUpd", false);
colUpd_1650 = Fn((V _self1778, int _argc1779, V w_1785, V _a1782, V _a1783, V _a1784, V[] _rest1780) => {
MC[] _mc1796 = _mc;
double up_1786 = 0;
V fall_1787 = default;
double wob_1788 = 0;
double h_1789 = 0;
double wb_1790 = 0;
double wn_1791 = 0;
double rh_1792 = 0;
if (_self1778.IsNullish) _self1778 = GlobalV;
if (((H2_1619 <= 0D) || LtN(w_1785, 0D))) {
return default;
}
up_1786 = (1D - Pow((1D - ToNum(Call(cl_18, V.Undef, ((V)((ToNum(w_1785) / 0.42))), ((V)(0D)), ((V)(1D))))), 3D));
fall_1787 = Call(cl_18, V.Undef, ((V)((((ToNum(w_1785) - HOLD_1624) + T2_1623) / 0.45))), ((V)(0D)), ((V)(1D)));
wob_1788 = ((GtN(w_1785, 0.42) && LtN(w_1785, (HOLD_1624 - T2_1623))) ? (FdLibm.Sin((ToNum(w_1785) * 34D)) * 3D) : 0D);
h_1789 = (((H2_1619 * up_1786) * (1D - (ToNum(fall_1787) * ToNum(fall_1787)))) + wob_1788);
if ((GeN(w_1785, (HOLD_1624 - T2_1623)) && !(NumTruthy(headOut_1648)))) {
double rh_1793 = 0;
headOut_1648 = 1D;
rh_1793 = (WC_1620 * 0.7);
Call(spawn_1639, V.Undef, ((V)(LX_1580)), ((V)(((WY_1579 - H2_1619) + rh_1793))), ((V)(((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 30D))), ((V)(((-90D) - (60D * km_1615)))), ((V)(rh_1793)), ((V)((WY_1579 + 4D))));
{
double i_1794 = 0;
i_1794 = 0D;
while (true) {
if (!((i_1794 < (6D + (8D * km_1615))))) break;
Call(spawn_1639, V.Undef, ((V)((LX_1580 + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * WC_1620)))), ((V)(((WY_1579 - H2_1619) + rh_1793))), ((V)(((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * (160D + (200D * km_1615))))), ((V)((-(60D + (ToNum(Call(Rq_1627, V.Undef)) * 200D))))), ((V)((2.5 + (ToNum(Call(Rq_1627, V.Undef)) * 3.5)))), ((V)(((WY_1579 - 10D) + (ToNum(Call(Rq_1627, V.Undef)) * 40D)))));
i_1794++;
}
}
}
if ((h_1789 < 4D)) {
InvokeC(colE_1645, "setAttribute", ref _mc1796[175], ((V)("d")), ((V)("")));
InvokeC(colC_1646, "setAttribute", ref _mc1796[176], ((V)("d")), ((V)("")));
InvokeC(colH_1647, "setAttribute", ref _mc1796[177], ((V)("d")), ((V)("")));
return default;
}
wb_1790 = (WC_1620 * (1.1 + (0.7 * ToNum(fall_1787))));
wn_1791 = ((WC_1620 * 0.56) * (1D - (0.25 * ToNum(fall_1787))));
rh_1792 = (NumTruthy(headOut_1648) ? (wn_1791 * 0.95) : (WC_1620 * 0.7));
InvokeC(colE_1645, "setAttribute", ref _mc1796[178], ((V)("d")), Call(colD_1649, V.Undef, ((V)(h_1789)), ((V)(wb_1790)), ((V)(wn_1791)), ((V)(rh_1792)), ((V)(0D))));
InvokeC(colC_1646, "setAttribute", ref _mc1796[179], ((V)("d")), Call(colD_1649, V.Undef, ((V)((h_1789 * 0.92))), ((V)((wb_1790 * 0.4))), ((V)((wn_1791 * 0.38))), ((V)((rh_1792 * 0.42))), ((V)(((-wn_1791) * 0.2)))));
InvokeC(colH_1647, "setAttribute", ref _mc1796[180], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((LX_1580 - (wn_1791 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((WY_1579 - (h_1789 * 0.2)))))).S("L").V(Call(r2_20, V.Undef, ((V)((LX_1580 - (wn_1791 * 0.62)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1579 - h_1789) + (rh_1792 * 2.2)))))).End())));
return default;
}, 1, "colUpd", false);
splashUpd_1652 = Fn((V _self1797, int _argc1798, V u_1804, V dt_1805, V _a1802, V _a1803, V[] _rest1799) => {
MC[] _mc1809 = _mc;
IC[] _ic1810 = _ic;
double w_1806 = 0;
V fo_1807 = default;
double fs_1808 = 0;
if (_self1797.IsNullish) _self1797 = GlobalV;
w_1806 = (ToNum(u_1804) - HSTOP_1616);
su_1641 = u_1804;
fo_1807 = (LtN(u_1804, HSTOP_1616) ? Call(cl_18, V.Undef, ((V)((ToNum(u_1804) / 0.03))), ((V)(0D)), ((V)(1D))) : ((V)(1D)));
fs_1808 = (((0.35 + (0.65 * ToNum(fo_1807))) + (0.5 * ToNum(Call(cl_18, V.Undef, ((V)((w_1806 / 0.5))), ((V)(0D)), ((V)(1D)))))) * (0.45 + (0.75 * km_1615)));
InvokeC(foam_1633, "setAttribute", ref _mc1809[181], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(LX_1580).S(" ").N((WY_1579 + 2D)).S(") scale(").V(Call(r2_20, V.Undef, ((V)(fs_1808)))).S(")").End())));
InvokeC(foam_1633, "setAttribute", ref _mc1809[182], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((ToNum(fo_1807) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1806 - 0.15) / 0.35)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1634, "setAttribute", ref _mc1809[183], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((40D + (60D * km_1615)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1806 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1634, "setAttribute", ref _mc1809[184], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((9D + (12D * km_1615)) * ToNum(Call(cl_18, V.Undef, ((V)((w_1806 / 0.4))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(foamPatch_1634, "setAttribute", ref _mc1809[185], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.75 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((w_1806 - 0.6) / 1.8)))), ((V)(0D)), ((V)(1D))))) * ((w_1806 > 0D) ? 1D : 0D))))));
if ((w_1806 < 0D)) {
return default;
}
if (!(Truthy(GetC(st_662, "fan", ref _ic1810[357])))) {
double n_1811 = 0;
SetC(st_662, "fan", ((V)(1D)), ref _ic1810[358]);
n_1811 = Round((10D + (40D * km_1615)));
{
double i_1812 = 0;
i_1812 = 0D;
while (true) {
if (!((i_1812 < n_1811))) break;
double a_1814 = 0;
double sp_1815 = 0;
a_1814 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 2.3));
sp_1815 = ((150D + (380D * km_1615)) * (0.4 + (ToNum(Call(Rq_1627, V.Undef)) * 0.8)));
Call(spawn_1639, V.Undef, ((V)((LX_1580 + (FdLibm.Cos(a_1814) * 12D)))), ((V)((WY_1579 - 6D))), ((V)((FdLibm.Cos(a_1814) * sp_1815))), ((V)((FdLibm.Sin(a_1814) * sp_1815))), ((V)((2.5 + (ToNum(Call(Rq_1627, V.Undef)) * (3D + (4D * km_1615)))))), ((V)(((System.Math.Abs((FdLibm.Cos(a_1814) * sp_1815)) > 220D) ? ((WY_1579 + 50D) + (ToNum(Call(Rq_1627, V.Undef)) * 90D)) : ((WY_1579 - 12D) + (ToNum(Call(Rq_1627, V.Undef)) * 36D))))));
i_1812++;
}
}
}
InvokeC(crowns_1643, "forEach", ref _mc1809[186], Fn((V _arrowThis1823, int _argc1816, V c_1822, V _a1819, V _a1820, V _a1821, V[] _rest1817) => {
IC[] _ic1824 = _ic;
return Call(crownUpd_1644, V.Undef, c_1822, ((V)(((w_1806 - ToNum(GetC(c_1822, "t0", ref _ic1824[359]))) * ToNum((GetC(c_1822, "sp", ref _ic1824[360]) is var _t1825 && Truthy(_t1825) ? _t1825 : ((V)(1D))))))));
}, 1, "", true));
Call(colUpd_1650, V.Undef, ((V)((w_1806 - T2_1623))));
InvokeC(srings_1635, "forEach", ref _mc1809[191], Fn((V _arrowThis1833, int _argc1826, V r_1832, V _a1829, V _a1830, V _a1831, V[] _rest1827) => {
MC[] _mc1837 = _mc;
IC[] _ic1836 = _ic;
double q_1834 = 0;
double rr_1835 = 0;
q_1834 = (w_1806 - ToNum(GetC(r_1832, "d0", ref _ic1836[361])));
if (((q_1834 < 0D) || (GtN(GetC(r_1832, "d0", ref _ic1836[362]), 0.5) && (H2_1619 <= 0D)))) {
return default;
}
rr_1835 = (14D + ((((RX_1575 - IR_1578) - 24D) * (1D - FdLibm.Exp(((-q_1834) * 2.2)))) * (GtN(GetC(r_1832, "d0", ref _ic1836[363]), 0.5) ? 0.7 : 1D)));
InvokeC(GetC(r_1832, "e", ref _ic1836[364]), "setAttribute", ref _mc1837[187], ((V)("rx")), Call(r2_20, V.Undef, ((V)(rr_1835))));
InvokeC(GetC(r_1832, "e", ref _ic1836[365]), "setAttribute", ref _mc1837[188], ((V)("ry")), Call(r2_20, V.Undef, ((V)((rr_1835 * 0.2)))));
InvokeC(GetC(r_1832, "e", ref _ic1836[366]), "setAttribute", ref _mc1837[189], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (q_1834 / 1.5)))), ((V)(0D)), ((V)(1D)))))))));
InvokeC(GetC(r_1832, "e", ref _ic1836[367]), "setAttribute", ref _mc1837[190], ((V)("stroke-width")), Call(r2_20, V.Undef, ((V)((3.5 - (2D * ToNum(Call(cl_18, V.Undef, ((V)((q_1834 / 1.5))), ((V)(0D)), ((V)(1D))))))))));
return default;
}, 1, "", true));
{
foreach (V _k1838 in new JsIter(drops_1638)) {
V q_1839 = default;
q_1839 = _k1838;
double sp_1840 = 0;
double sx_1841 = 0;
if (!(Truthy(GetC(q_1839, "on", ref _ic1810[368])))) {
continue;
}
OpSetC(q_1839, "vy", 0, ((V)((900D * ToNum(dt_1805)))), ref _ic1810[369]);
OpSetC(q_1839, "x", 0, ((V)((ToNum(GetC(q_1839, "vx", ref _ic1810[370])) * ToNum(dt_1805)))), ref _ic1810[371]);
OpSetC(q_1839, "y", 0, ((V)((ToNum(GetC(q_1839, "vy", ref _ic1810[372])) * ToNum(dt_1805)))), ref _ic1810[373]);
if ((GtN(GetC(q_1839, "vy", ref _ic1810[374]), 0D) && Ge(GetC(q_1839, "y", ref _ic1810[375]), GetC(q_1839, "ly", ref _ic1810[376])))) {
SetC(q_1839, "on", ((V)(0D)), ref _ic1810[377]);
SetC(GetC(GetC(q_1839, "g", ref _ic1810[378]), "style", ref _ic1810[379]), "display", ((V)("none")), ref _ic1810[380]);
if (!(Truthy(GetC(q_1839, "ns", ref _ic1810[381])))) {
Call(land_1642, V.Undef, GetC(q_1839, "x", ref _ic1810[382]), GetC(q_1839, "ly", ref _ic1810[383]));
}
continue;
}
sp_1840 = Hypot(ToNum(GetC(q_1839, "vx", ref _ic1810[384])), ToNum(GetC(q_1839, "vy", ref _ic1810[385])));
sx_1841 = (1D + Min(0.7, (sp_1840 / 1000D)));
InvokeC(GetC(q_1839, "g", ref _ic1810[390]), "setAttribute", ref _mc1809[192], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1839, "x", ref _ic1810[386]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_1839, "y", ref _ic1810[387]))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((FdLibm.Atan2(ToNum(GetC(q_1839, "vy", ref _ic1810[388])), ToNum(GetC(q_1839, "vx", ref _ic1810[389]))) * 57.3))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sx_1841)))).S(" ").V(Call(r2_20, V.Undef, ((V)((1D / sx_1841))))).S(")").End())));
}
}
InvokeC(minis_1636, "forEach", ref _mc1809[199], Fn((V _arrowThis1849, int _argc1842, V o_1848, V _a1845, V _a1846, V _a1847, V[] _rest1843) => {
MC[] _mc1852 = _mc;
IC[] _ic1851 = _ic;
double q_1850 = 0;
q_1850 = (ToNum(su_1641) - ToNum(GetC(o_1848, "t0", ref _ic1851[391])));
if ((q_1850 > 0.6)) {
if ((q_1850 < 0.7)) {
InvokeC(GetC(o_1848, "e", ref _ic1851[392]), "setAttribute", ref _mc1852[193], ((V)("opacity")), ((V)(0D)));
}
return default;
}
InvokeC(GetC(o_1848, "e", ref _ic1851[394]), "setAttribute", ref _mc1852[194], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1848, "x", ref _ic1851[393])));
InvokeC(GetC(o_1848, "e", ref _ic1851[396]), "setAttribute", ref _mc1852[195], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1848, "y", ref _ic1851[395])));
InvokeC(GetC(o_1848, "e", ref _ic1851[397]), "setAttribute", ref _mc1852[196], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + ((20D * q_1850) / 0.6))))));
InvokeC(GetC(o_1848, "e", ref _ic1851[398]), "setAttribute", ref _mc1852[197], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((3D + ((20D * q_1850) / 0.6)) * 0.28)))));
InvokeC(GetC(o_1848, "e", ref _ic1851[399]), "setAttribute", ref _mc1852[198], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.9 * (1D - (q_1850 / 0.6)))))));
return default;
}, 1, "", true));
InvokeC(splats_1637, "forEach", ref _mc1809[206], Fn((V _arrowThis1860, int _argc1853, V o_1859, V _a1856, V _a1857, V _a1858, V[] _rest1854) => {
MC[] _mc1864 = _mc;
IC[] _ic1863 = _ic;
double q_1861 = 0;
V g_1862 = default;
q_1861 = (ToNum(su_1641) - ToNum(GetC(o_1859, "t0", ref _ic1863[400])));
if ((q_1861 > 1.2)) {
if ((q_1861 < 1.3)) {
InvokeC(GetC(o_1859, "e", ref _ic1863[401]), "setAttribute", ref _mc1864[200], ((V)("opacity")), ((V)(0D)));
}
return default;
}
g_1862 = Call(cl_18, V.Undef, ((V)((q_1861 / 0.08))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(o_1859, "e", ref _ic1863[403]), "setAttribute", ref _mc1864[201], ((V)("cx")), Call(r2_20, V.Undef, GetC(o_1859, "x", ref _ic1863[402])));
InvokeC(GetC(o_1859, "e", ref _ic1863[405]), "setAttribute", ref _mc1864[202], ((V)("cy")), Call(r2_20, V.Undef, GetC(o_1859, "y", ref _ic1863[404])));
InvokeC(GetC(o_1859, "e", ref _ic1863[406]), "setAttribute", ref _mc1864[203], ((V)("rx")), Call(r2_20, V.Undef, ((V)((9D * ToNum(g_1862))))));
InvokeC(GetC(o_1859, "e", ref _ic1863[407]), "setAttribute", ref _mc1864[204], ((V)("ry")), Call(r2_20, V.Undef, ((V)((3D * ToNum(g_1862))))));
InvokeC(GetC(o_1859, "e", ref _ic1863[408]), "setAttribute", ref _mc1864[205], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((q_1861 - 0.5) / 0.7)))), ((V)(0D)), ((V)(1D)))))))));
return default;
}, 1, "", true));
Call(cvUpd_1687, V.Undef, ((V)(w_1806)), dt_1805);
if (Truthy(bow_1651)) {
InvokeC(bow_1651, "setAttribute", ref _mc1809[207], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((w_1806 - ((CV_1621 >= 1D) ? CD_1660 : 1.3)) / 0.9))), ((V)(0D)), ((V)(1D)))));
}
return default;
}, 2, "splashUpd", false);
cvUpd_1687 = Fn((V _self1865, int _argc1866, V w_1872, V dt_1873, V _a1870, V _a1871, V[] _rest1867) => {
MC[] _mc1884 = _mc;
IC[] _ic1883 = _ic;
double tau_1874 = 0;
V body_1875 = default;
V edge_1876 = default;
V rim_1877 = default;
if (_self1865.IsNullish) _self1865 = GlobalV;
{
foreach (V _k1878 in new JsIter(lens_1683)) {
V q_1879 = default;
q_1879 = _k1878;
double tau_1880 = 0;
double s_1881 = 0;
double sc_1882 = 0;
tau_1880 = (ToNum(w_1872) - ToNum(GetC(q_1879, "ta", ref _ic1883[409])));
if ((tau_1880 < 0D)) {
continue;
}
if (Gt(((V)(tau_1880)), GetC(q_1879, "life", ref _ic1883[410]))) {
if (!(Truthy(GetC(q_1879, "gone", ref _ic1883[411])))) {
SetC(q_1879, "gone", ((V)(1D)), ref _ic1883[412]);
InvokeC(GetC(q_1879, "g", ref _ic1883[413]), "setAttribute", ref _mc1884[208], ((V)("opacity")), ((V)(0D)));
}
continue;
}
s_1881 = ((ToNum(GetC(q_1879, "v0", ref _ic1883[414])) * tau_1880) + (((0.5 * ToNum(GetC(q_1879, "a", ref _ic1883[415]))) * tau_1880) * tau_1880));
sc_1882 = ((tau_1880 < 0.08) ? (1.25 - ((0.25 * tau_1880) / 0.08)) : 1D);
InvokeC(GetC(q_1879, "g", ref _ic1883[419]), "setAttribute", ref _mc1884[209], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(q_1879, "x", ref _ic1883[416]), ((V)((2D * FdLibm.Sin(ToNum(Add(((V)((tau_1880 * 5D))), GetC(q_1879, "ph", ref _ic1883[417])))))))))).S(" ").V(Call(r2_20, V.Undef, Add(GetC(q_1879, "y0", ref _ic1883[418]), ((V)(s_1881))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_1882)))).S(")").End())));
InvokeC(GetC(q_1879, "g", ref _ic1883[421]), "setAttribute", ref _mc1884[210], ((V)("opacity")), Call(r2_20, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(GetC(q_1879, "life", ref _ic1883[420])) - tau_1880) / 0.35))), ((V)(0D)), ((V)(1D)))));
InvokeC(GetC(q_1879, "tr", ref _ic1883[422]), "setAttribute", ref _mc1884[211], ((V)("d")), ((V)(JsStrBuf.Begin().S("M0 ").V(Call(r2_20, V.Undef, ((V)((-Min(s_1881, 90D)))))).S("L0 0").End())));
}
}
if ((CV_1621 <= 0D)) {
return default;
}
if ((LtN(w_1872, CR0_1656) || GtN(w_1872, (CD_1660 + 0.05)))) {
if (!SEqS(GetC(GetC(cvG_1663, "style", ref _ic1883[423]), "display", ref _ic1883[424]), "none")) {
SetC(GetC(cvG_1663, "style", ref _ic1883[425]), "display", ((V)("none")), ref _ic1883[426]);
}
return default;
}
SetC(GetC(cvG_1663, "style", ref _ic1883[427]), "display", ((V)("")), ref _ic1883[428]);
if (!(NumTruthy(cvSfx_1684))) {
cvSfx_1684 = 1D;
InvokeC(SFX_21, "splash", ref _mc1884[212]);
}
if (((!(NumTruthy(cvHit_1685)) && GeN(w_1872, CR1_1657)) && (CV_1621 > 0D))) {
cvHit_1685 = 1D;
InvokeC(SFX_21, "splash", ref _mc1884[213]);
}
tau_1874 = (ToNum(w_1872) - U0_1653);
body_1875 = ((V)(""));
edge_1876 = ((V)(""));
rim_1877 = ((V)(""));
if (LtN(w_1872, F0_1654)) {
V xt_1885 = default;
V xb_1886 = default;
double yT_1887 = 0;
double yB_1888 = 0;
double wb0_1889 = 0;
double wb_1890 = 0;
double wt_1891 = 0;
xt_1885 = Call(cl_18, V.Undef, ((V)((tau_1874 / 0.55))), ((V)(0D)), ((V)(1D)));
xb_1886 = Call(cl_18, V.Undef, ((V)(((tau_1874 - 0.2) / 0.42))), ((V)(0D)), ((V)(1D)));
yT_1887 = (WY_1579 - (((WY_1579 + (0.6 * ToNum(H_586))) * ToNum(xt_1885)) * (1.6 - (0.6 * ToNum(xt_1885)))));
yB_1888 = (WY_1579 - (((WY_1579 + (0.25 * ToNum(H_586))) * ToNum(xb_1886)) * (1.4 - (0.4 * ToNum(xb_1886)))));
wb0_1889 = (((CV_1621 >= 1D) ? 150D : 105D) * (0.85 + (0.25 * ToNum(Call(cl_18, V.Undef, ((V)((tau_1874 / 0.15))), ((V)(0D)), ((V)(1D)))))));
wb_1890 = (wb0_1889 * (1D - (0.55 * ToNum(xb_1886))));
wt_1891 = (wb0_1889 * (1.15 + (((CV_1621 >= 1D) ? 1.9 : 0.8) * ToNum(xt_1885))));
if ((((yB_1888 + 50D) > 0D) && ((yB_1888 - yT_1887) > 2D))) {
V P_1892 = default;
P_1892 = Call(plumeP_1688, V.Undef, ((V)(yT_1887)), ((V)(yB_1888)), ((V)(wb_1890)), ((V)(wt_1891)), w_1872, (LeN(xb_1886, 0D) ? V.True : V.False));
body_1875 = (edge_1876 = GetI(P_1892, 0));
InvokeC(cvFoam_1669, "setAttribute", ref _mc1884[214], ((V)("d")), GetI(P_1892, 1));
InvokeC(cvLight_1668, "setAttribute", ref _mc1884[215], ((V)("d")), GetI(Call(plumeP_1688, V.Undef, ((V)((yT_1887 + (0.14 * (yB_1888 - yT_1887))))), ((V)(yB_1888)), ((V)((wb_1890 * 0.5))), ((V)((wt_1891 * 0.58))), Add(w_1872, ((V)(1.7))), (LeN(xb_1886, 0D) ? V.True : V.False)), 0));
Object_assign(cvB_1686, Lit(ref _sh[43], _ln[43], ((V)(wt_1891)), ((V)(yT_1887))));
} else {
InvokeC(cvFoam_1669, "setAttribute", ref _mc1884[216], ((V)("d")), ((V)("")));
InvokeC(cvLight_1668, "setAttribute", ref _mc1884[217], ((V)("d")), ((V)("")));
SetC(cvB_1686, "top", ((V)((-999D))), ref _ic1883[429]);
}
} else {
V full_1893 = default;
V q_1894 = default;
V qd_1895 = default;
V yT_1896 = default;
V yB_1897 = default;
V F_1898 = default;
InvokeC(cvFoam_1669, "setAttribute", ref _mc1884[218], ((V)("d")), ((V)("")));
InvokeC(cvLight_1668, "setAttribute", ref _mc1884[219], ((V)("d")), ((V)("")));
SetC(cvB_1686, "top", ((V)((-999D))), ref _ic1883[430]);
full_1893 = ((CV_1621 >= 1D) ? V.True : V.False);
q_1894 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1872) - F0_1654) / (F1_1655 - F0_1654)))), ((V)(0D)), ((V)(1D)));
qd_1895 = Call(cl_18, V.Undef, ((V)(((ToNum(w_1872) - CH_1659) / (CD_1660 - CH_1659)))), ((V)(0D)), ((V)(1D)));
yT_1896 = V.Undef;
yB_1897 = V.Undef;
if (Truthy(full_1893)) {
yB_1897 = (LtN(w_1872, F1_1655) ? ((V)(((-70D) + (ToNum(Add(H_586, ((V)(140D)))) * ((0.35 * ToNum(q_1894)) + ((0.65 * ToNum(q_1894)) * ToNum(q_1894))))))) : Add(H_586, ((V)(200D))));
yT_1896 = (LtN(w_1872, CH_1659) ? ((V)((-400D))) : Call(lerp_19, V.Undef, ((V)(CTOP_1661)), Add(H_586, ((V)(110D))), ((V)((ToNum(qd_1895) * ToNum(qd_1895))))));
} else {
double hb_1899 = 0;
double ys_1900 = 0;
hb_1899 = (0.75 * ToNum(H_586));
ys_1900 = (0.52 * ToNum(H_586));
yB_1897 = ((V)((LtN(w_1872, CH_1659) ? (((-70D) + ((ys_1900 + 70D) * ((0.35 * ToNum(q_1894)) + ((0.65 * ToNum(q_1894)) * ToNum(q_1894))))) + (GtN(w_1872, F1_1655) ? ((8D * FdLibm.Sin(((ToNum(w_1872) - F1_1655) * 30D))) * FdLibm.Exp(((-(ToNum(w_1872) - F1_1655)) * 12D))) : 0D)) : (ys_1900 + (((((ToNum(H_586) - ys_1900) + hb_1899) + 110D) * ToNum(qd_1895)) * ToNum(qd_1895))))));
yT_1896 = ((V)((ToNum(yB_1897) - hb_1899)));
}
F_1898 = Call(fallP_1689, V.Undef, ((V)((-40D))), Add(W_585, ((V)(40D))), yT_1896, yB_1897, w_1872);
body_1875 = GetC(F_1898, "body", ref _ic1883[431]);
edge_1876 = Add(GetC(F_1898, "bot", ref _ic1883[432]), GetC(F_1898, "top", ref _ic1883[433]));
rim_1877 = Add(GetC(F_1898, "botIn", ref _ic1883[434]), GetC(F_1898, "topIn", ref _ic1883[435]));
}
InvokeC(fdr_1679, "forEach", ref _mc1884[221], Fn((V _arrowThis1908, int _argc1901, V q_1907, V _a1904, V _a1905, V _a1906, V[] _rest1902) => {
MC[] _mc1912 = _mc;
IC[] _ic1911 = _ic;
double ta_1909 = 0;
double y_1910 = 0;
ta_1909 = (ToNum(w_1872) - ToNum(GetC(q_1907, "t0", ref _ic1911[436])));
if (((ta_1909 < 0D) || GtN(w_1872, (F1_1655 + 0.02)))) {
if (Truthy(GetC(q_1907, "on", ref _ic1911[437]))) {
SetC(q_1907, "on", ((V)(0D)), ref _ic1911[438]);
SetC(GetC(GetC(q_1907, "g", ref _ic1911[439]), "style", ref _ic1911[440]), "display", ((V)("none")), ref _ic1911[441]);
}
return default;
}
y_1910 = (((-20D) + (ToNum(GetC(q_1907, "v", ref _ic1911[442])) * ta_1909)) + ((700D * ta_1909) * ta_1909));
if (Gt(((V)(y_1910)), Add(H_586, ((V)(40D))))) {
return default;
}
if (!(Truthy(GetC(q_1907, "on", ref _ic1911[443])))) {
SetC(q_1907, "on", ((V)(1D)), ref _ic1911[444]);
SetC(GetC(GetC(q_1907, "g", ref _ic1911[445]), "style", ref _ic1911[446]), "display", ((V)("")), ref _ic1911[447]);
}
InvokeC(GetC(q_1907, "g", ref _ic1911[449]), "setAttribute", ref _mc1912[220], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(q_1907, "x", ref _ic1911[448]))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_1910)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((1D + (ta_1909 * 1.5)))))).S(")").End())));
return default;
}, 1, "", true));
InvokeC(cvBody_1666, "setAttribute", ref _mc1884[222], ((V)("d")), body_1875);
InvokeC(cvClip_1665, "setAttribute", ref _mc1884[223], ((V)("d")), body_1875);
InvokeC(cvEdge_1670, "setAttribute", ref _mc1884[224], ((V)("d")), edge_1876);
InvokeC(cvRim_1671, "setAttribute", ref _mc1884[225], ((V)("d")), rim_1877);
InvokeC(caus_1672, "forEach", ref _mc1884[228], Fn((V _arrowThis1920, int _argc1913, V c_1919, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
MC[] _mc1922 = _mc;
IC[] _ic1921 = _ic;
OpSetC(c_1919, "x", 0, ((V)((ToNum(GetC(c_1919, "vx", ref _ic1921[450])) * ToNum(dt_1873)))), ref _ic1921[451]);
if (LtN(GetC(c_1919, "x", ref _ic1921[452]), (-120D))) {
OpSetC(c_1919, "x", 0, Add(W_585, ((V)(240D))), ref _ic1921[453]);
}
if (Gt(GetC(c_1919, "x", ref _ic1921[454]), Add(W_585, ((V)(120D))))) {
OpSetC(c_1919, "x", 1, Add(W_585, ((V)(240D))), ref _ic1921[455]);
}
InvokeC(GetC(c_1919, "e", ref _ic1921[457]), "setAttribute", ref _mc1922[226], ((V)("cx")), Call(r2_20, V.Undef, GetC(c_1919, "x", ref _ic1921[456])));
InvokeC(GetC(c_1919, "e", ref _ic1921[460]), "setAttribute", ref _mc1922[227], ((V)("cy")), Call(r2_20, V.Undef, Add(GetC(c_1919, "y", ref _ic1921[458]), ((V)((6D * FdLibm.Sin(((ToNum(w_1872) * 3D) + (ToNum(GetC(c_1919, "x", ref _ic1921[459])) * 0.01)))))))));
return default;
}, 1, "", true));
InvokeC(bubs_1673, "forEach", ref _mc1884[231], Fn((V _arrowThis1930, int _argc1923, V b_1929, V _a1926, V _a1927, V _a1928, V[] _rest1924) => {
MC[] _mc1932 = _mc;
IC[] _ic1931 = _ic;
OpSetC(b_1929, "y", 0, ((V)((ToNum((LtN(w_1872, F1_1655) ? ((V)(700D)) : GetC(b_1929, "vy", ref _ic1931[461]))) * ToNum(dt_1873)))), ref _ic1931[462]);
if (LtN(GetC(b_1929, "y", ref _ic1931[463]), (-20D))) {
OpSetC(b_1929, "y", 0, Add(H_586, ((V)(60D))), ref _ic1931[464]);
}
if (Gt(GetC(b_1929, "y", ref _ic1931[465]), Add(H_586, ((V)(40D))))) {
OpSetC(b_1929, "y", 1, Add(H_586, ((V)(60D))), ref _ic1931[466]);
}
InvokeC(GetC(b_1929, "e", ref _ic1931[469]), "setAttribute", ref _mc1932[229], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(b_1929, "x", ref _ic1931[467]), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(w_1872) * 7D))), GetC(b_1929, "ph", ref _ic1931[468]))))))))));
InvokeC(GetC(b_1929, "e", ref _ic1931[471]), "setAttribute", ref _mc1932[230], ((V)("cy")), Call(r2_20, V.Undef, GetC(b_1929, "y", ref _ic1931[470])));
return default;
}, 1, "", true));
InvokeC(strk_1674, "forEach", ref _mc1884[233], Fn((V _arrowThis1940, int _argc1933, V s_1939, V _a1936, V _a1937, V _a1938, V[] _rest1934) => {
MC[] _mc1944 = _mc;
IC[] _ic1943 = _ic;
V fl_1941 = default;
V L_1942 = default;
fl_1941 = (LtN(w_1872, (F1_1655 + 0.08)) ? V.True : V.False);
L_1942 = (Truthy(fl_1941) ? ((V)((ToNum(GetC(s_1939, "l", ref _ic1943[472])) * 1.8))) : GetC(s_1939, "l", ref _ic1943[473]));
OpSetC(s_1939, "y", 0, ((V)(((Truthy(fl_1941) ? 1100D : (-90D)) * ToNum(dt_1873)))), ref _ic1943[474]);
if (LtN(GetC(s_1939, "y", ref _ic1943[475]), ((-ToNum(GetC(s_1939, "l", ref _ic1943[476]))) * 2D))) {
OpSetC(s_1939, "y", 0, Add(H_586, ((V)((ToNum(GetC(s_1939, "l", ref _ic1943[477])) * 4D)))), ref _ic1943[478]);
}
if (Gt(GetC(s_1939, "y", ref _ic1943[479]), Add(H_586, GetC(s_1939, "l", ref _ic1943[480])))) {
OpSetC(s_1939, "y", 1, Add(H_586, ((V)((ToNum(GetC(s_1939, "l", ref _ic1943[481])) * 4D)))), ref _ic1943[482]);
}
InvokeC(GetC(s_1939, "e", ref _ic1943[485]), "setAttribute", ref _mc1944[232], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(s_1939, "x", ref _ic1943[483]))).S(" ").V(Call(r2_20, V.Undef, GetC(s_1939, "y", ref _ic1943[484]))).S("q").N((Truthy(fl_1941) ? 3D : 12D)).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(L_1942) * 0.5))))).S(" 0 ").V(Call(r2_20, V.Undef, L_1942)).End())));
return default;
}, 1, "", true));
InvokeC(cspr_1680, "forEach", ref _mc1884[238], Fn((V _arrowThis1953, int _argc1945, V q_1951, V i_1952, V _a1949, V _a1950, V[] _rest1946) => {
MC[] _mc1958 = _mc;
IC[] _ic1955 = _ic;
double tl_1954 = 0;
tl_1954 = ((U0_1653 + 0.03) + ((0.2 * ToNum(i_1952)) / ToNum(GetLen(cspr_1680))));
if ((((!(Truthy(GetC(q_1951, "on", ref _ic1955[486]))) && LtN(w_1872, F0_1654)) && GtN(GetC(cvB_1686, "top", ref _ic1955[487]), (-10D))) && GeN(w_1872, tl_1954))) {
double x_1956 = 0;
x_1956 = (PX_1573 + ((((ToNum(Call(Rq_1627, V.Undef)) * 2D) - 1D) * ToNum(GetC(cvB_1686, "bw", ref _ic1955[488]))) * 0.9));
Object_assign(q_1951, Lit(ref _sh[44], _ln[44], ((V)(1D)), w_1872, ((V)(x_1956)), ((V)((ToNum(GetC(cvB_1686, "top", ref _ic1955[489])) - 6D))), ((V)((((x_1956 - PX_1573) * 1.4) + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 90D)))), ((V)((-(200D + (ToNum(Call(Rq_1627, V.Undef)) * 300D)))))));
}
if (SEqN(GetC(q_1951, "on", ref _ic1955[490]), 1D)) {
double g_1957 = 0;
OpSetC(q_1951, "vy", 0, ((V)((900D * ToNum(dt_1873)))), ref _ic1955[491]);
OpSetC(q_1951, "x", 0, ((V)((ToNum(GetC(q_1951, "vx", ref _ic1955[492])) * ToNum(dt_1873)))), ref _ic1955[493]);
OpSetC(q_1951, "y", 0, ((V)((ToNum(GetC(q_1951, "vy", ref _ic1955[494])) * ToNum(dt_1873)))), ref _ic1955[495]);
g_1957 = (1D + ((ToNum(w_1872) - ToNum(GetC(q_1951, "t0", ref _ic1955[496]))) * 2D));
if ((((ToNum(w_1872) - ToNum(GetC(q_1951, "t0", ref _ic1955[497]))) > 0.7) || Gt(GetC(q_1951, "y", ref _ic1955[498]), Add(H_586, ((V)(30D)))))) {
SetC(q_1951, "on", ((V)(2D)), ref _ic1955[499]);
InvokeC(GetC(q_1951, "e", ref _ic1955[500]), "setAttribute", ref _mc1958[234], ((V)("cy")), ((V)((-99D))));
} else {
InvokeC(GetC(q_1951, "e", ref _ic1955[502]), "setAttribute", ref _mc1958[235], ((V)("cx")), Call(r2_20, V.Undef, GetC(q_1951, "x", ref _ic1955[501])));
InvokeC(GetC(q_1951, "e", ref _ic1955[504]), "setAttribute", ref _mc1958[236], ((V)("cy")), Call(r2_20, V.Undef, GetC(q_1951, "y", ref _ic1955[503])));
InvokeC(GetC(q_1951, "e", ref _ic1955[507]), "setAttribute", ref _mc1958[237], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1951, "x", ref _ic1955[505])) * (1D - g_1957)))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_1951, "y", ref _ic1955[506])) * (1D - g_1957)))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(g_1957)))).S(")").End())));
}
}
return default;
}, 2, "", true));
return default;
}, 2, "cvUpd", false);
plumeP_1688 = FnTup((V _self1959, int _argc1960, V yT_1966, V yB_1967, V wb_1968, V wt_1969, V[] _rest1961) => {
MC[] _mc1991 = _mc;
V P_1972 = default;
V C_1973 = default;
double hg_1974 = 0;
V hw_1975 = default;
V mid_1976 = default;
V N_1977 = default;
JsStrBuf d_1978 = null;
JsStrBuf f_1979 = null;
V w_1970 = default;
V att_1971 = default;
if (_self1959.IsNullish) _self1959 = GlobalV;
w_1970 = (_argc1960 > 4 ? _rest1961[0] : V.Undef);
att_1971 = (_argc1960 > 5 ? _rest1961[1] : V.Undef);
P_1972 = Arr();
C_1973 = Arr();
hg_1974 = Max(1D, (ToNum(yB_1967) - ToNum(yT_1966)));
hw_1975 = Fn((V _arrowThis1987, int _argc1980, V s_1986, V _a1983, V _a1984, V _a1985, V[] _rest1981) => {
return Add(Add(wb_1968, ((V)(((ToNum(wt_1969) - ToNum(wb_1968)) * Pow(ToNum(s_1986), 1.4))))), ((V)((6D * FdLibm.Sin(((ToNum(s_1986) * 8D) + (ToNum(w_1970) * 13D)))))));
}, 1, "", true);
{
double i_1988 = 0;
i_1988 = 0D;
while (true) {
if (!((i_1988 <= 12D))) break;
double a_1990 = 0;
a_1990 = ((i_1988 / 12D) * System.Math.PI);
PushC(P_1972, ref _mc1991[239], Arr(((V)((PX_1573 + (FdLibm.Cos(a_1990) * ToNum(wb_1968))))), Add(yB_1967, ((V)((FdLibm.Sin(a_1990) * (Truthy(att_1971) ? 31D : (16D + (30D * System.Math.Abs(FdLibm.Sin(((i_1988 * 1.7) + (ToNum(w_1970) * 6D)))))))))))));
i_1988++;
}
}
{
double i_1992 = 0;
i_1992 = 1D;
while (true) {
if (!((i_1992 <= 8D))) break;
PushC(P_1972, ref _mc1991[240], Arr(((V)((PX_1573 - ToNum(Call(hw_1975, V.Undef, ((V)((i_1992 / 8D)))))))), ((V)((ToNum(yB_1967) - ((hg_1974 * i_1992) / 8D))))));
i_1992++;
}
}
{
double i_1994 = 0;
i_1994 = 0D;
while (true) {
if (!((i_1994 <= 30D))) break;
double u_1996 = 0;
double lump_1997 = 0;
double pt_1998 = 0;
V p_1999 = default;
u_1996 = (i_1994 / 30D);
lump_1997 = System.Math.Abs(FdLibm.Sin((((u_1996 * System.Math.PI) * 4.5) + (ToNum(w_1970) * 2.2))));
pt_1998 = Pow((1D - lump_1997), 10D);
p_1999 = Arr(((V)((PX_1573 + ((((u_1996 * 2D) - 1D) * ToNum(Call(hw_1975, V.Undef, ((V)(1D))))) * 0.98)))), ((V)((((ToNum(yT_1966) - (12D * FdLibm.Sin((u_1996 * System.Math.PI)))) - (20D * lump_1997)) - (26D * pt_1998)))));
PushC(P_1972, ref _mc1991[241], p_1999);
PushC(C_1973, ref _mc1991[242], p_1999);
i_1994++;
}
}
{
double i_2000 = 0;
i_2000 = 8D;
while (true) {
if (!((i_2000 >= 1D))) break;
PushC(P_1972, ref _mc1991[243], Arr(Add(((V)(PX_1573)), Call(hw_1975, V.Undef, ((V)((i_2000 / 8D))))), ((V)((ToNum(yB_1967) - ((hg_1974 * i_2000) / 8D))))));
i_2000--;
}
}
mid_1976 = Fn((V _arrowThis2010, int _argc2002, V p_2008, V q_2009, V _a2006, V _a2007, V[] _rest2003) => {
return ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2008, 0), GetI(q_2009, 0))) / 2D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetI(p_2008, 1), GetI(q_2009, 1))) / 2D))))).End()));
}, 2, "", true);
N_1977 = GetLen(P_1972);
d_1978 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(mid_1976, V.Undef, GetI(P_1972, 0), GetI(P_1972, 1))).End());
{
double i_2011 = 0;
i_2011 = 1D;
while (true) {
if (!(Le(((V)(i_2011)), N_1977))) break;
V p_2013 = default;
p_2013 = GetIdx(P_1972, (i_2011 % ToNum(N_1977)));
d_1978.S("Q").V(Call(r2_20, V.Undef, GetI(p_2013, 0))).S(" ").V(Call(r2_20, V.Undef, GetI(p_2013, 1))).S(" ").V(Call(mid_1976, V.Undef, p_2013, GetIdx(P_1972, ((i_2011 + 1D) % ToNum(N_1977)))));
i_2011++;
}
}
f_1979 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetI(GetI(C_1973, 0), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetI(C_1973, 0), 1))).End());
{
double i_2014 = 0;
i_2014 = 1D;
while (true) {
if (!((i_2014 < (ToNum(GetLen(C_1973)) - 1D)))) break;
f_1979.S("Q").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1973, i_2014), 0))).S(" ").V(Call(r2_20, V.Undef, GetI(GetIdx(C_1973, i_2014), 1))).S(" ").V(Call(mid_1976, V.Undef, GetIdx(C_1973, i_2014), GetIdx(C_1973, (i_2014 + 1D))));
i_2014++;
}
}
return new Tup(((V)(string.Concat(d_1978.Str, "Z"))), ((V)(f_1979.Str)));
return default;
}, 6, "plumeP", false);
fallP_1689 = Fn((V _self2016, int _argc2017, V xL_2023, V xR_2024, V yT_2025, V yB_2026, V[] _rest2018) => {
MC[] _mc2052 = _mc;
IC[] _ic2045 = _ic;
double wd_2028 = 0;
double N_2029 = 0;
V bt_2030 = default;
V tp_2031 = default;
V pl_2032 = default;
V on_2033 = default;
V bo_2034 = default;
V w_2027 = default;
if (_self2016.IsNullish) _self2016 = GlobalV;
w_2027 = (_argc2017 > 4 ? _rest2018[0] : V.Undef);
wd_2028 = (ToNum(xR_2024) - ToNum(xL_2023));
N_2029 = Round((wd_2028 / 3.5));
bt_2030 = Arr();
tp_2031 = Arr();
{
double i_2035 = 0;
i_2035 = 0D;
while (true) {
if (!((i_2035 <= N_2029))) break;
double u_2037 = 0;
V x_2038 = default;
double b_2039 = 0;
double f_2040 = 0;
double hu_2041 = 0;
u_2037 = (i_2035 / N_2029);
x_2038 = Add(xL_2023, ((V)((wd_2028 * u_2037))));
b_2039 = 0D;
f_2040 = 0D;
hu_2041 = 0D;
{
foreach (V _k2042 in new JsIter(blg_1676)) {
V q_2043 = default;
q_2043 = _k2042;
double d_2044 = 0;
d_2044 = ((u_2037 - ToNum(GetC(q_2043, "u", ref _ic2045[508]))) / ToNum(GetC(q_2043, "r", ref _ic2045[509])));
if (((d_2044 * d_2044) < 1D)) {
b_2039 = Max(b_2039, (ToNum(GetC(q_2043, "A", ref _ic2045[510])) * System.Math.Sqrt((1D - (d_2044 * d_2044)))));
}
}
}
{
foreach (V _k2046 in new JsIter(fng_1677)) {
V q_2047 = default;
q_2047 = _k2046;
double d_2048 = 0;
d_2048 = (((u_2037 - ToNum(GetC(q_2047, "u", ref _ic2045[511]))) * wd_2028) / ToNum(GetC(q_2047, "w", ref _ic2045[512])));
if (((d_2048 * d_2048) < 1D)) {
f_2040 = Max(f_2040, ((ToNum(GetC(q_2047, "L", ref _ic2045[513])) - ToNum(GetC(q_2047, "w", ref _ic2045[514]))) + (ToNum(GetC(q_2047, "w", ref _ic2045[515])) * System.Math.Sqrt((1D - (d_2048 * d_2048))))));
}
}
}
{
foreach (V _k2049 in new JsIter(hmp_1678)) {
V q_2050 = default;
q_2050 = _k2049;
double d_2051 = 0;
d_2051 = ((u_2037 - ToNum(GetC(q_2050, "u", ref _ic2045[516]))) / ToNum(GetC(q_2050, "r", ref _ic2045[517])));
if (((d_2051 * d_2051) < 1D)) {
hu_2041 = Max(hu_2041, (ToNum(GetC(q_2050, "A", ref _ic2045[518])) * System.Math.Sqrt((1D - (d_2051 * d_2051)))));
}
}
}
PushC(bt_2030, ref _mc2052[244], Arr(x_2038, Add(Add(yB_2026, ((V)(Max(b_2039, f_2040)))), ((V)((3D * FdLibm.Sin(((u_2037 * 23D) + (ToNum(w_2027) * 9D)))))))));
PushC(tp_2031, ref _mc2052[245], Arr(x_2038, ((V)(((ToNum(yT_2025) - hu_2041) + (3D * FdLibm.Sin(((u_2037 * 17D) - (ToNum(w_2027) * 6D)))))))));
i_2035++;
}
}
pl_2032 = Fn((V _arrowThis2061, int _argc2053, V a_2059, V dy_2060, V _a2057, V _a2058, V[] _rest2054) => {
MC[] _mc2071 = _mc;
return InvokeC(InvokeC(a_2059, "map", ref _mc2071[246], Fn((V _arrowThis2070, int _argc2062, V p_2068, V i_2069, V _a2066, V _a2067, V[] _rest2063) => {
return ((V)(JsStrBuf.Begin().S((Truthy(i_2069) ? "L" : "M")).V(Call(r2_20, V.Undef, GetI(p_2068, 0))).S(" ").V(Call(r2_20, V.Undef, Add(GetI(p_2068, 1), dy_2060))).End()));
}, 2, "", true)), "join", ref _mc2071[247], ((V)("")));
}, 2, "", true);
on_2033 = (GtN(yT_2025, (-60D)) ? V.True : V.False);
bo_2034 = (Lt(yB_2026, Add(H_586, ((V)(120D)))) ? V.True : V.False);
return Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().V(Add(Call(pl_2032, V.Undef, bt_2030, ((V)(0D))), InvokeC(Call(pl_2032, V.Undef, InvokeC(InvokeC(tp_2031, "slice", ref _mc2052[248]), "reverse", ref _mc2052[249]), ((V)(0D))), "replace", ref _mc2052[250], ((V)("M")), ((V)("L"))))).S("Z").End())), (Truthy(bo_2034) ? Call(pl_2032, V.Undef, bt_2030, ((V)(0D))) : ((V)(""))), (Truthy(on_2033) ? Call(pl_2032, V.Undef, tp_2031, ((V)(0D))) : ((V)(""))), (Truthy(bo_2034) ? Call(pl_2032, V.Undef, bt_2030, ((V)((-9D)))) : ((V)(""))), (Truthy(on_2033) ? Call(pl_2032, V.Undef, tp_2031, ((V)(9D))) : ((V)(""))));
return default;
}, 5, "fallP", false);
preScene_1693 = Fn((V _self2072, int _argc2073, V LV_2079, V _a2076, V _a2077, V _a2078, V[] _rest2074) => {
MC[] _mc2100 = _mc;
IC[] _ic2099 = _ic;
V G_2080 = default;
V BG_2081 = default;
V shad_2082 = default;
V fl_2083 = default;
V fr2_2084 = default;
V pins_2085 = default;
V bEl_2086 = default;
V bR_2087 = default;
V hand_2088 = default;
V ball_2089 = default;
double tossN_2090 = 0;
double s1_2091 = 0;
V committed_2092 = default;
V mk_2093 = default;
V notes_2094 = default;
double noteN_2095 = 0;
double noteT_2096 = 0;
double splT_2097 = 0;
V eo_2098 = default;
if (_self2072.IsNullish) _self2072 = GlobalV;
G_2080 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
BG_2081 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
InvokeC(scF_610, "insertBefore", ref _mc2100[251], BG_2081, GetC(scF_610, "firstChild", ref _ic2099[519]));
shad_2082 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], ((V)(LX_1580)), ((V)((WY_1579 - 7D))), ((V)(2D)), ((V)(1D)), ((V)("#0b3a78")), ((V)(0D))), scB_602);
fl_2083 = InvokeC(friends_657, "find", ref _mc2100[252], Fn((V _arrowThis2108, int _argc2101, V f_2107, V _a2104, V _a2105, V _a2106, V[] _rest2102) => {
IC[] _ic2109 = _ic;
return ((!(Truthy(GetC(f_2107, "in", ref _ic2109[520]))) && LtN(GetC(f_2107, "side", ref _ic2109[521]), 0D)) ? V.True : V.False);
}, 1, "", true));
fr2_2084 = InvokeC(friends_657, "find", ref _mc2100[253], Fn((V _arrowThis2117, int _argc2110, V f_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
IC[] _ic2118 = _ic;
return ((!(Truthy(GetC(f_2116, "in", ref _ic2118[522]))) && GtN(GetC(f_2116, "side", ref _ic2118[523]), 0D)) ? V.True : V.False);
}, 1, "", true));
pins_2085 = InvokeC(friends_657, "filter", ref _mc2100[254], Fn((V _arrowThis2126, int _argc2119, V f_2125, V _a2122, V _a2123, V _a2124, V[] _rest2120) => {
IC[] _ic2127 = _ic;
return GetC(f_2125, "in", ref _ic2127[524]);
}, 1, "", true));
bEl_2086 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, BG_2081);
SetC(bEl_2086, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"12\" rx=\"9\" ry=\"2.5\" fill=\"#000\" opacity=\"0\" class=\"ygsBs\"/><g class=\"ygsBr\"><circle r=\"12\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -12A12 12 0 0 1 12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M0 12A12 12 0 0 1 -12 0L0 0Z\" fill=\"#ff7a8a\"/><path d=\"M-12 0A12 12 0 0 1 0 -12L0 0Z\" fill=\"#ffd84a\"/><path d=\"M12 0A12 12 0 0 1 0 12L0 0Z\" fill=\"#5cb8ff\"/><circle r=\"2.6\" fill=\"#ffffff\"/></g>")), ref _ic2099[525]);
bR_2087 = InvokeC(bEl_2086, "querySelector", ref _mc2100[255], ((V)(".ygsBr")));
hand_2088 = FnTup((V _arrowThis2135, int _argc2128, V f_2134, V _a2131, V _a2132, V _a2133, V[] _rest2129) => {
IC[] _ic2136 = _ic;
return new Tup(((V)((ToNum(Add(GetC(f_2134, "x", ref _ic2136[526]), (GetC(f_2134, "rdx", ref _ic2136[527]) is var _t2137 && Truthy(_t2137) ? _t2137 : ((V)(0D))))) - (4D * ToNum(GetC(f_2134, "side", ref _ic2136[528])))))), ((V)((ToNum(GetC(f_2134, "y", ref _ic2136[529])) - 116D))));
}, 1, "", true);
ball_2089 = Lit(ref _sh[47], _ln[47], ((V)("held")), fl_2083, ((V)(0D)), fl_2083, fr2_2084, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
tossN_2090 = 0D;
s1_2091 = 0D;
committed_2092 = (false ? V.True : V.False);
mk_2093 = Fn((V _arrowThis2146, int _argc2138, V txt_2144, V col_2145, V _a2142, V _a2143, V[] _rest2139) => {
return ((V)(JsStrBuf.Begin().S("<text y=\"0\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"38\" fill=\"").V(col_2145).S("\" stroke=\"#ffffff\" stroke-width=\"6\" paint-order=\"stroke\" stroke-linejoin=\"round\">").V(txt_2144).S("</text>").End()));
}, 2, "", true);
InvokeC(friends_657, "forEach", ref _mc2100[256], Fn((V _arrowThis2154, int _argc2147, V fr_2153, V _a2150, V _a2151, V _a2152, V[] _rest2148) => {
IC[] _ic2155 = _ic;
SetC(fr_2153, "rdx", ((V)(0D)), ref _ic2155[530]);
SetC(fr_2153, "yw", ((V)((Truthy(GetC(fr_2153, "in", ref _ic2155[532])) ? 0D : (LtN(GetC(fr_2153, "side", ref _ic2155[531]), 0D) ? 22D : (-22D))))), ref _ic2155[533]);
SetC(fr_2153, "mk", Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], ((V)(0D))), G_2080), ref _ic2155[534]);
SetC(GetC(fr_2153, "mk", ref _ic2155[535]), "innerHTML", (SEqN(LV_2079, 2D) ? Call(mk_2093, V.Undef, ((V)("!!")), ((V)("#ff3d6a"))) : (SEqN(LV_2079, 1D) ? Call(mk_2093, V.Undef, ((V)("!")), ((V)("#ff9a1a"))) : ((V)("")))), ref _ic2155[536]);
SetC(fr_2153, "sw", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)("M0 -7C3 -2 5 1 5 3.5A5 5 0 0 1 -5 3.5C-5 1 -3 -2 0 -7Z")), ((V)("#bfe8ff")), ((V)("#2a86e6")), ((V)(1.4)), ((V)(0D))), G_2080), ref _ic2155[537]);
return default;
}, 1, "", true));
notes_2094 = Arr();
{
double j_2156 = 0;
j_2156 = 0D;
while (true) {
if (!((j_2156 < 4D))) break;
V e_2158 = default;
e_2158 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[50], _ln[50], ((V)(0D))), G_2080);
SetC(e_2158, "innerHTML", ((V)("<ellipse cx=\"0\" cy=\"0\" rx=\"5\" ry=\"3.8\" transform=\"rotate(-20)\" fill=\"#7a3fd0\"/><path d=\"M4.2 -1V-17Q10 -15 11 -9\" stroke=\"#7a3fd0\" stroke-width=\"2.4\" fill=\"none\" stroke-linecap=\"round\"/>")), ref _ic2099[538]);
PushC(notes_2094, ref _mc2100[257], Lit(ref _sh[51], _ln[51], e_2158, ((V)((-9D))), ((V)(0D)), ((V)(0D))));
j_2156++;
}
}
noteN_2095 = 0D;
noteT_2096 = 0D;
splT_2097 = 0D;
eo_2098 = Fn((V _arrowThis2166, int _argc2159, V x_2165, V _a2162, V _a2163, V _a2164, V[] _rest2160) => {
return ((V)((1D - ((1D - ToNum(x_2165)) * (1D - ToNum(x_2165))))));
}, 1, "", true);
return NewObj(3).Put("update", Fn((V _self2167, int _argc2168, V t_2174, V dt_2175, V hit_2176, V _a2173, V[] _rest2169) => {
MC[] _mc2182 = _mc;
IC[] _ic2180 = _ic;
double ts_2177 = 0;
double tn_2178 = 0;
double fs_2179 = 0;
if (_self2167.IsNullish) _self2167 = GlobalV;
ts_2177 = ((ToNum(t_2174) - ToNum(T0p_1604)) / 1000D);
tn_2178 = ((ToNum(t_2174) - ToNum(noticeAt_1605)) / 1000D);
if (SEqS(GetC(ball_2089, "st", ref _ic2180[539]), "held")) {
Tup h_2181 = default;
h_2181 = CallT(hand_2088, V.Undef, GetC(ball_2089, "by", ref _ic2180[540]));
SetC(ball_2089, "x", h_2181.Get(0), ref _ic2180[541]);
SetC(ball_2089, "y", Add(h_2181.Get(1), ((V)((2.5 * FdLibm.Sin((ts_2177 * 8D)))))), ref _ic2180[542]);
if ((((ts_2177 >= (0.2 + (tossN_2090 * 0.95))) && Lt(t_2174, noticeAt_1605)) && !(Truthy(hit_2176)))) {
SetC(ball_2089, "st", ((V)("fly")), ref _ic2180[543]);
SetC(ball_2089, "t0", t_2174, ref _ic2180[544]);
SetC(ball_2089, "from", GetC(ball_2089, "by", ref _ic2180[545]), ref _ic2180[546]);
SetC(ball_2089, "to", (SEq(GetC(ball_2089, "by", ref _ic2180[547]), fl_2083) ? fr2_2084 : fl_2083), ref _ic2180[548]);
tossN_2090++;
InvokeC(SFX_21, "tap", ref _mc2182[258]);
}
if (Truthy((hit_2176 is var _t2183 && Truthy(_t2183) ? _t2183 : ((GtN(LV_2079, 0D) && (tn_2178 > 0.05)) ? V.True : V.False)))) {
SetC(ball_2089, "st", ((V)("fall")), ref _ic2180[549]);
SetC(ball_2089, "vx", ((V)(((-ToNum(GetC(GetC(ball_2089, "by", ref _ic2180[550]), "side", ref _ic2180[551]))) * 70D))), ref _ic2180[552]);
SetC(ball_2089, "vy", ((V)((-120D))), ref _ic2180[553]);
SetC(ball_2089, "gy", Add(GetC(GetC(ball_2089, "by", ref _ic2180[554]), "y", ref _ic2180[555]), ((V)(6D))), ref _ic2180[556]);
}
} else {
if (SEqS(GetC(ball_2089, "st", ref _ic2180[557]), "fly")) {
double a_2184 = 0;
Tup A_2185 = default;
Tup B_2186 = default;
a_2184 = ((ToNum(t_2174) - ToNum(GetC(ball_2089, "t0", ref _ic2180[558]))) / 800D);
A_2185 = CallT(hand_2088, V.Undef, GetC(ball_2089, "from", ref _ic2180[559]));
B_2186 = CallT(hand_2088, V.Undef, GetC(ball_2089, "to", ref _ic2180[560]));
if ((a_2184 < 1D)) {
SetC(ball_2089, "x", Call(lerp_19, V.Undef, A_2185.Get(0), B_2186.Get(0), ((V)(a_2184))), ref _ic2180[561]);
SetC(ball_2089, "y", ((V)((ToNum(Call(lerp_19, V.Undef, A_2185.Get(1), B_2186.Get(1), ((V)(a_2184)))) - ((500D * a_2184) * (1D - a_2184))))), ref _ic2180[562]);
} else {
if ((Lt(t_2174, Add(noticeAt_1605, ((V)(150D)))) || SEqN(LV_2079, 0D))) {
SetC(ball_2089, "st", ((V)("held")), ref _ic2180[563]);
SetC(ball_2089, "by", GetC(ball_2089, "to", ref _ic2180[564]), ref _ic2180[565]);
InvokeC(SFX_21, "tap", ref _mc2182[259]);
} else {
SetC(ball_2089, "st", ((V)("fall")), ref _ic2180[566]);
SetC(ball_2089, "x", B_2186.Get(0), ref _ic2180[567]);
SetC(ball_2089, "y", B_2186.Get(1), ref _ic2180[568]);
SetC(ball_2089, "vx", ((V)((((ToNum(B_2186.Get(0)) - ToNum(A_2185.Get(0))) / 0.8) * 0.45))), ref _ic2180[569]);
SetC(ball_2089, "vy", ((V)(620D)), ref _ic2180[570]);
SetC(ball_2089, "gy", Add(GetC(GetC(ball_2089, "to", ref _ic2180[571]), "y", ref _ic2180[572]), ((V)(6D))), ref _ic2180[573]);
}
}
} else {
if (SEqS(GetC(ball_2089, "st", ref _ic2180[574]), "fall")) {
OpSetC(ball_2089, "vy", 0, ((V)((900D * ToNum(dt_2175)))), ref _ic2180[575]);
OpSetC(ball_2089, "x", 0, ((V)((ToNum(GetC(ball_2089, "vx", ref _ic2180[576])) * ToNum(dt_2175)))), ref _ic2180[577]);
OpSetC(ball_2089, "y", 0, ((V)((ToNum(GetC(ball_2089, "vy", ref _ic2180[578])) * ToNum(dt_2175)))), ref _ic2180[579]);
if (Gt(GetC(ball_2089, "y", ref _ic2180[580]), GetC(ball_2089, "gy", ref _ic2180[581]))) {
SetC(ball_2089, "y", GetC(ball_2089, "gy", ref _ic2180[582]), ref _ic2180[583]);
if (GtN(GetC(ball_2089, "vy", ref _ic2180[584]), 140D)) {
OpSetC(ball_2089, "vy", 2, ((V)((-0.42))), ref _ic2180[585]);
OpSetC(ball_2089, "vx", 2, ((V)(0.7)), ref _ic2180[586]);
InvokeC(SFX_21, "tap", ref _mc2182[260]);
} else {
SetC(ball_2089, "vy", ((V)(0D)), ref _ic2180[587]);
OpSetC(ball_2089, "vx", 2, ((V)(FdLibm.Exp(((-ToNum(dt_2175)) * 3D)))), ref _ic2180[588]);
}
}
}
}
}
InvokeC(bEl_2086, "setAttribute", ref _mc2182[261], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(ball_2089, "x", ref _ic2180[589]))).S(" ").V(Call(r2_20, V.Undef, GetC(ball_2089, "y", ref _ic2180[590]))).S(")").End())));
InvokeC(bR_2087, "setAttribute", ref _mc2182[262], ((V)("transform")), ((V)(JsStrBuf.Begin().S("rotate(").V(Call(r2_20, V.Undef, ((V)((SEqS(GetC(ball_2089, "st", ref _ic2180[592]), "held") ? 0D : ((ts_2177 * 400D) + (ToNum(GetC(ball_2089, "x", ref _ic2180[591])) * 0.8))))))).S(")").End())));
noteT_2096 = (noteT_2096 - ToNum(dt_2175));
if (((!(Truthy(hit_2176)) && ((tn_2178 < 0D) || SEqN(LV_2079, 0D))) && (noteT_2096 <= 0D))) {
V f_2187 = default;
V n_2188 = default;
noteT_2096 = 0.42;
f_2187 = GetIdx(friends_657, (noteN_2095 % ToNum(GetLen(friends_657))));
n_2188 = GetIdx(notes_2094, (noteN_2095 % 4D));
noteN_2095++;
Object_assign(n_2188, Lit(ref _sh[52], _ln[52], ((V)(ts_2177)), Add(Add(GetC(f_2187, "x", ref _ic2180[593]), (GetC(f_2187, "rdx", ref _ic2180[594]) is var _t2189 && Truthy(_t2189) ? _t2189 : ((V)(0D)))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic2180[595]), "random", ref _mc2182[263])) - 0.5) * 50D)))), ((V)((ToNum(GetC(f_2187, "y", ref _ic2180[596])) - (Truthy(GetC(f_2187, "in", ref _ic2180[597])) ? 100D : 140D))))));
}
InvokeC(notes_2094, "forEach", ref _mc2182[267], Fn((V _arrowThis2197, int _argc2190, V n_2196, V _a2193, V _a2194, V _a2195, V[] _rest2191) => {
MC[] _mc2201 = _mc;
IC[] _ic2199 = _ic;
double a_2198 = 0;
a_2198 = ((ts_2177 - ToNum(GetC(n_2196, "t0", ref _ic2199[598]))) / 1D);
if (Truthy(((((a_2198 < 0D) || (a_2198 > 1D)) ? V.True : V.False) is var _t2200 && Truthy(_t2200) ? _t2200 : hit_2176))) {
InvokeC(GetC(n_2196, "e", ref _ic2199[599]), "setAttribute", ref _mc2201[264], ((V)("opacity")), ((V)(0D)));
return default;
}
InvokeC(GetC(n_2196, "e", ref _ic2199[600]), "setAttribute", ref _mc2201[265], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((a_2198 * System.Math.PI)) * 0.9)))));
InvokeC(GetC(n_2196, "e", ref _ic2199[603]), "setAttribute", ref _mc2201[266], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(n_2196, "x", ref _ic2199[601]), ((V)((8D * FdLibm.Sin((a_2198 * 7D)))))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(n_2196, "y", ref _ic2199[602])) - (40D * a_2198)))))).S(")").End())));
return default;
}, 1, "", true));
splT_2097 = (splT_2097 - ToNum(dt_2175));
if ((!(Truthy(hit_2176)) && (splT_2097 <= 0D))) {
splT_2097 = (((tn_2178 > 0D) && SEqN(LV_2079, 2D)) ? 0.12 : 0.28);
Invoke(ctx_582, "burst", Add(GetC(GetIdx(pins_2085, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic2180[604]), "random", ref _mc2182[268])) * ToNum(GetLen(pins_2085))))), "x", ref _ic2180[605]), ((V)((LtN(InvokeC(GV("Math", ref _ic2180[606]), "random", ref _mc2182[269]), 0.5) ? (-24D) : 24D)))), ((V)((WY_1579 - 2D))), ((V)("drop")), ((V)((((tn_2178 > 0D) && SEqN(LV_2079, 2D)) ? 3D : 2D))), Lit(ref _sh[53], _ln[53], ((V)((((tn_2178 > 0D) && SEqN(LV_2079, 2D)) ? 200D : 120D))), ((V)(1.1)), ((V)(0.6)), ((V)(500D))));
}
if ((!(NumTruthy(s1_2091)) && Ge(t_2174, noticeAt_1605))) {
double d_2202 = 0;
s1_2091 = 1D;
d_2202 = ((ToNum(hitAt_1607) - ToNum(noticeAt_1605)) / 1000D);
if (SEqN(LV_2079, 0D)) {
Call(beep_677, V.Undef, ((V)(950D)), ((V)(620D)), ((V)(d_2202)), ((V)(0.03)), ((V)("sine")), ((V)(0D)), ((V)("pop")));
Call(beep_677, V.Undef, ((V)(620D)), ((V)(900D)), ((V)(0.14)), ((V)(0.05)), ((V)("triangle")), ((V)(0.12)));
} else {
if (SEqN(LV_2079, 1D)) {
Call(beep_677, V.Undef, ((V)(1400D)), ((V)(420D)), ((V)(d_2202)), ((V)(0.055)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
Call(beep_677, V.Undef, ((V)(420D)), ((V)(230D)), ((V)(0.16)), ((V)(0.06)), ((V)("triangle")), ((V)(0.2)));
Call(beep_677, V.Undef, ((V)(400D)), ((V)(220D)), ((V)(0.16)), ((V)(0.05)), ((V)("triangle")), ((V)(0.32)));
} else {
Call(beep_677, V.Undef, ((V)(1750D)), ((V)(360D)), ((V)(d_2202)), ((V)(0.075)), ((V)("sine")), ((V)(0D)), ((V)("boing")));
InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "forEach", ref _mc2182[270], Fn((V _arrowThis2210, int _argc2203, V j_2209, V _a2206, V _a2207, V _a2208, V[] _rest2204) => {
Call(beep_677, V.Undef, ((V)((520D + (ToNum(j_2209) * 60D)))), ((V)((1150D + (ToNum(j_2209) * 80D)))), ((V)(0.3)), ((V)(0.045)), ((V)("triangle")), ((V)((0.12 + (ToNum(j_2209) * 0.11)))));
Call(beep_677, V.Undef, ((V)((560D + (ToNum(j_2209) * 50D)))), ((V)(1250D)), ((V)(0.34)), ((V)(0.04)), ((V)("triangle")), ((V)((0.75 + (ToNum(j_2209) * 0.1)))));
return default;
}, 1, "", true));
}
}
}
fs_2179 = (Truthy(hit_2176) ? 0D : Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2174) - ToNum(noticeAt_1605)) / (ToNum(hitAt_1607) - ToNum(noticeAt_1605))))), ((V)(0D)), ((V)(1D)))), 1.6));
InvokeC(shad_2082, "setAttribute", ref _mc2182[271], ((V)("rx")), Call(r2_20, V.Undef, ((V)((3D + (46D * fs_2179))))));
InvokeC(shad_2082, "setAttribute", ref _mc2182[272], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + (9D * fs_2179))))));
InvokeC(shad_2082, "setAttribute", ref _mc2182[273], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.34 * fs_2179)))));
InvokeC(friends_657, "forEach", ref _mc2182[280], Fn((V _arrowThis2219, int _argc2211, V fr_2217, V i_2218, V _a2215, V _a2216, V[] _rest2212) => {
MC[] _mc2233 = _mc;
IC[] _ic2223 = _ic;
V show_2220 = default;
V x_2221 = default;
double top_2222 = 0;
show_2220 = (((!(Truthy(hit_2176)) && (tn_2178 > 0.08)) && GtN(LV_2079, 0D)) ? V.True : V.False);
x_2221 = Add(GetC(fr_2217, "x", ref _ic2223[607]), (GetC(fr_2217, "rdx", ref _ic2223[608]) is var _t2224 && Truthy(_t2224) ? _t2224 : ((V)(0D))));
top_2222 = (ToNum(GetC(fr_2217, "y", ref _ic2223[609])) - (Truthy(GetC(fr_2217, "in", ref _ic2223[610])) ? 112D : 150D));
if (Truthy(show_2220)) {
V a_2225 = default;
double sc_2226 = 0;
double jx_2227 = 0;
double P_2228 = 0;
double ph_2229 = 0;
double sx_2230 = 0;
double @out_2231 = 0;
a_2225 = Call(cl_18, V.Undef, ((V)(((tn_2178 - 0.08) / 0.14))), ((V)(0D)), ((V)(1D)));
sc_2226 = ((LtN(a_2225, 1D) ? (0.4 + (0.9 * H2232(ToNum(a_2225)))) : 1D) * (SEqN(LV_2079, 2D) ? (1D + (0.08 * FdLibm.Sin(ToNum(Add(((V)((ts_2177 * 30D))), i_2218))))) : 1D));
jx_2227 = (SEqN(LV_2079, 2D) ? (3D * FdLibm.Sin(((ts_2177 * 41D) + (ToNum(i_2218) * 2D)))) : 0D);
InvokeC(GetC(fr_2217, "mk", ref _ic2223[611]), "setAttribute", ref _mc2233[274], ((V)("opacity")), ((V)(1D)));
InvokeC(GetC(fr_2217, "mk", ref _ic2223[612]), "setAttribute", ref _mc2233[275], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(x_2221, ((V)(jx_2227))))).S(" ").V(Call(r2_20, V.Undef, ((V)((top_2222 - (6D * System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((ts_2177 * 6D))), i_2218)))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2226)))).S(")").End())));
P_2228 = (SEqN(LV_2079, 2D) ? 0.42 : 0.9);
ph_2229 = (((ts_2177 + (ToNum(i_2218) * 0.31)) % P_2228) / P_2228);
sx_2230 = ((Truthy(GetC(fr_2217, "in", ref _ic2223[613])) ? 26D : 34D) * (NumTruthy((ToNum(i_2218) % 2D)) ? 1D : (-1D)));
@out_2231 = (SEqN(LV_2079, 2D) ? (26D * ph_2229) : (4D * ph_2229));
InvokeC(GetC(fr_2217, "sw", ref _ic2223[614]), "setAttribute", ref _mc2233[276], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((FdLibm.Sin((ph_2229 * System.Math.PI)) * 0.95)))));
InvokeC(GetC(fr_2217, "sw", ref _ic2223[615]), "setAttribute", ref _mc2233[277], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(Add(x_2221, ((V)(sx_2230))), ((V)((Sign(sx_2230) * @out_2231)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((top_2222 + 48D) + (SEqN(LV_2079, 2D) ? (((-10D) * FdLibm.Sin((ph_2229 * System.Math.PI))) + (18D * ph_2229)) : (16D * ph_2229))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((SEqN(LV_2079, 2D) ? 1.2 : 1.05))))).S(")").End())));
} else {
InvokeC(GetC(fr_2217, "mk", ref _ic2223[616]), "setAttribute", ref _mc2233[278], ((V)("opacity")), ((V)(0D)));
InvokeC(GetC(fr_2217, "sw", ref _ic2223[617]), "setAttribute", ref _mc2233[279], ((V)("opacity")), ((V)(0D)));
}
return default;
}, 2, "", true));
return default;
}, 3, "update", false)).Put("commit", Fn((V _self2234, int _argc2235, V _a2237, V _a2238, V _a2239, V _a2240, V[] _rest2236) => {
MC[] _mc2252 = _mc;
if (_self2234.IsNullish) _self2234 = GlobalV;
committed_2092 = (true ? V.True : V.False);
InvokeC(friends_657, "forEach", ref _mc2252[282], Fn((V _arrowThis2248, int _argc2241, V fr_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
MC[] _mc2251 = _mc;
IC[] _ic2249 = _ic;
if (!(Truthy(GetC(fr_2247, "in", ref _ic2249[618])))) {
OpSetC(fr_2247, "x", 0, (GetC(fr_2247, "rdx", ref _ic2249[619]) is var _t2250 && Truthy(_t2250) ? _t2250 : ((V)(0D))), ref _ic2249[620]);
}
SetC(fr_2247, "rdx", ((V)(0D)), ref _ic2249[621]);
InvokeC(GetC(fr_2247, "c", ref _ic2249[624]), "yaw", ref _mc2251[281], ((V)((Truthy(GetC(fr_2247, "in", ref _ic2249[623])) ? 0D : (LtN(GetC(fr_2247, "side", ref _ic2249[622]), 0D) ? 22D : (-22D))))));
return default;
}, 1, "", true));
return default;
}, 0, "commit", false)).Put("friend", Fn((V _self2253, int _argc2254, V fr_2260, V i_2261, V t_2262, V dt_2263, V[] _rest2255) => {
MC[] _mc2292 = _mc;
IC[] _ic2283 = _ic;
V w_2264 = default;
double ts_2265 = 0;
double ph_2266 = 0;
V sd_2267 = default;
double tn_2268 = 0;
V nw_2269 = default;
V falling_2270 = default;
V meYn_2271 = default;
V lookX_2272 = default;
V lookY_2273 = default;
Tup bl_2274 = default;
V holds_2275 = default;
V catching_2276 = default;
V Ep_2277 = default;
V Er_2278 = default;
double dx_2279 = 0;
double dy_2280 = 0;
double rot_2281 = 0;
V E_2282 = default;
if (_self2253.IsNullish) _self2253 = GlobalV;
w_2264 = (LtN(k_1569, 0.4) ? Call(cl_18, V.Undef, ((V)(((ToNum(t_2262) - (ToNum(hitAt_1607) - 250D)) / 300D))), ((V)(0D)), ((V)(1D))) : Call(cl_18, V.Undef, ((V)(((ToNum(t_2262) - ToNum(hitAt_1607)) / 180D))), ((V)(0D)), ((V)(1D))));
if (GeN(w_2264, 1D)) {
return V.Null;
}
ts_2265 = ((ToNum(t_2262) - ToNum(T0p_1604)) / 1000D);
ph_2266 = (ToNum(i_2261) * 1.7);
sd_2267 = GetC(fr_2260, "side", ref _ic2283[625]);
tn_2268 = ((ToNum(t_2262) - ToNum(noticeAt_1605)) / 1000D);
nw_2269 = Call(cl_18, V.Undef, ((V)((tn_2268 / 0.25))), ((V)(0D)), ((V)(1D)));
falling_2270 = (Ge(t_2262, fallAt_1606) ? V.True : V.False);
meYn_2271 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1579 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2262) - ToNum(fallAt_1606)) / (ToNum(hitAt_1607) - ToNum(fallAt_1606))))), ((V)(0D)), ((V)(1D)))), 2D))));
lookX_2272 = Call(cl_18, V.Undef, ((V)(((LX_1580 - ToNum(GetC(fr_2260, "x", ref _ic2283[626]))) / 260D))), ((V)((-1D))), ((V)(1D)));
lookY_2273 = (Truthy(falling_2270) ? Call(cl_18, V.Undef, ((V)(((ToNum(meYn_2271) - (ToNum(GetC(fr_2260, "y", ref _ic2283[627])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))) : ((V)((-1D))));
bl_2274 = new Tup(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2089, "x", ref _ic2283[628])) - ToNum(GetC(fr_2260, "x", ref _ic2283[629]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((ToNum(GetC(ball_2089, "y", ref _ic2283[630])) - (ToNum(GetC(fr_2260, "y", ref _ic2283[631])) - 80D)) / 200D))), ((V)((-1D))), ((V)(1D))));
holds_2275 = ((SEqS(GetC(ball_2089, "st", ref _ic2283[632]), "held") && SEq(GetC(ball_2089, "by", ref _ic2283[633]), fr_2260)) ? V.True : V.False);
catching_2276 = (((SEqS(GetC(ball_2089, "st", ref _ic2283[634]), "fly") && SEq(GetC(ball_2089, "to", ref _ic2283[635]), fr_2260)) && ((ToNum(t_2262) - ToNum(GetC(ball_2089, "t0", ref _ic2283[636]))) > 480D)) ? V.True : V.False);
Ep_2277 = V.Undef;
Er_2278 = V.Undef;
dx_2279 = 0D;
dy_2280 = 0D;
rot_2281 = 0D;
if (Truthy(GetC(fr_2260, "in", ref _ic2283[637]))) {
Ep_2277 = Lit(ref _sh[54], _ln[54], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.6)), ((V)((95D + (55D * FdLibm.Sin(((ts_2265 * 9D) + ph_2266)))))), ((V)((95D - (55D * FdLibm.Sin(((ts_2265 * 9D) + ph_2266)))))), ((V)((5D * FdLibm.Sin(((ts_2265 * 5D) + ph_2266))))), ((V)((0.05 * FdLibm.Sin((ts_2265 * 9D))))), bl_2274.Get(0), bl_2274.Get(1));
} else {
V up_2284 = default;
double hp_2285 = 0;
up_2284 = (holds_2275 is var _t2286 && Truthy(_t2286) ? _t2286 : catching_2276);
hp_2285 = System.Math.Abs(FdLibm.Sin(((ts_2265 * 6D) + ph_2266)));
Ep_2277 = Lit(ref _sh[55], _ln[55], ((V)(1D)), ((V)(1D)), ((V)(0.45)), ((V)((5D * hp_2285))), ((V)(((-0.04) * hp_2285))), ((V)((Truthy(up_2284) ? 172D : (120D + (20D * FdLibm.Sin(((ts_2265 * 5D) + ph_2266))))))), ((V)((Truthy(up_2284) ? 172D : (120D - (20D * FdLibm.Sin(((ts_2265 * 5D) + ph_2266))))))), bl_2274.Get(0), bl_2274.Get(1));
}
if (SEqN(LV_2079, 0D)) {
Er_2278 = Lit(ref _sh[56], _ln[56], ((V)(0.8)), ((V)(1D)), ((V)(0.35)), ((V)(0.4)), lookX_2272, lookY_2273, ((V)((Truthy(GetC(fr_2260, "in", ref _ic2283[638])) ? 1D : 0D))), ((V)((Truthy(GetC(fr_2260, "in", ref _ic2283[639])) ? 0D : (6D * System.Math.Abs(FdLibm.Sin(((ts_2265 * 7D) + ph_2266))))))), ((V)((Truthy(holds_2275) ? 172D : (165D + (22D * FdLibm.Sin(((ts_2265 * 13D) + ph_2266))))))), ((V)((Truthy(holds_2275) ? 172D : (Truthy(GetC(fr_2260, "in", ref _ic2283[640])) ? (165D - (22D * FdLibm.Sin(((ts_2265 * 13D) + ph_2266)))) : 118D)))));
} else {
if (SEqN(LV_2079, 1D)) {
double tr_2287 = 0;
tr_2287 = FdLibm.Sin(((ts_2265 * 46D) + ph_2266));
Er_2278 = Lit(ref _sh[57], _ln[57], ((V)(0.75)), ((V)(0.55)), ((V)(0.7)), lookX_2272, lookY_2273, ((V)((Truthy(GetC(fr_2260, "in", ref _ic2283[641])) ? 1D : 0D))), ((V)(150D)), ((V)(150D)), ((V)(0.1)), ((V)((3.5 * tr_2287))), ((V)(((Truthy(GetC(fr_2260, "in", ref _ic2283[642])) ? 0D : (7D * ToNum(sd_2267))) + (1.5 * tr_2287)))));
if (!(Truthy(GetC(fr_2260, "in", ref _ic2283[643])))) {
dx_2279 = ((ToNum(sd_2267) * 20D) * H2232(ToNum(Call(cl_18, V.Undef, ((V)((tn_2268 / 0.45))), ((V)(0D)), ((V)(1D))))));
} else {
dy_2280 = (7D * ToNum(Call(cl_18, V.Undef, ((V)((tn_2268 / 0.4))), ((V)(0D)), ((V)(1D)))));
}
} else {
double fa_2288 = 0;
double jp_2289 = 0;
V go_2290 = default;
fa_2288 = FdLibm.Sin(((ts_2265 * 24D) + ph_2266));
jp_2289 = System.Math.Abs(FdLibm.Sin(((ts_2265 * 10.5) + ph_2266)));
go_2290 = Call(cl_18, V.Undef, ((V)((tn_2268 / 0.35))), ((V)(0D)), ((V)(1D)));
Er_2278 = Lit(ref _sh[58], _ln[58], ((V)(1D)), ((V)(1D)), ((V)(0.35)), ((V)(0.7)), ((V)(1D)), Add(lookX_2272, ((V)((0.3 * FdLibm.Sin(((ts_2265 * 7D) + ph_2266)))))), lookY_2273, ((V)((Truthy(GetC(fr_2260, "in", ref _ic2283[644])) ? 1D : 0D))), ((V)((165D + (50D * fa_2288)))), ((V)((165D - (50D * fa_2288)))), ((V)(((Truthy(GetC(fr_2260, "in", ref _ic2283[645])) ? 14D : 24D) * jp_2289))), ((V)(((jp_2289 > 0.6) ? (-0.14) : (0.12 * (0.6 - jp_2289))))), ((V)((9D * FdLibm.Sin(((ts_2265 * 17D) + ph_2266))))), ((V)((16D * fa_2288))), ((V)(((-16D) * fa_2288))));
rot_2281 = ((6D * FdLibm.Sin(((ts_2265 * 12D) + ph_2266))) * ToNum(go_2290));
if (!(Truthy(GetC(fr_2260, "in", ref _ic2283[646])))) {
double yt_2291 = 0;
dx_2279 = (ToNum(sd_2267) * ((26D * H2232(ToNum(go_2290))) + ((22D * FdLibm.Sin(((ts_2265 * 6.5) + ph_2266))) * ToNum(go_2290))));
yt_2291 = (((tn_2268 > 0.1) && !(Truthy(committed_2092))) ? (((FdLibm.Cos(((ts_2265 * 6.5) + ph_2266)) * ToNum(sd_2267)) > 0D) ? 55D : (-55D)) : (LtN(sd_2267, 0D) ? 22D : (-22D)));
OpSetC(fr_2260, "yw", 0, ((V)(((yt_2291 - ToNum(GetC(fr_2260, "yw", ref _ic2283[647]))) * (1D - FdLibm.Exp(((-ToNum(dt_2263)) * 10D)))))), ref _ic2283[648]);
InvokeC(GetC(fr_2260, "c", ref _ic2283[650]), "yaw", ref _mc2292[283], GetC(fr_2260, "yw", ref _ic2283[649]));
}
}
}
E_2282 = ((tn_2268 < 0D) ? Ep_2277 : Call(Fn((V _arrowThis2299, int _argc2293, V _a2295, V _a2296, V _a2297, V _a2298, V[] _rest2294) => {
V M_2300 = default;
M_2300 = NewObj(0).V;
{
foreach (V _k2301 in ForInKeys(Ep_2277)) {
V kk_2302 = default;
kk_2302 = _k2301;
SetK(M_2300, kk_2302, ((V)((ToNum(GetK(Ep_2277, kk_2302)) * (1D - ToNum(nw_2269))))));
}
}
{
foreach (V _k2303 in ForInKeys(Er_2278)) {
V kk_2304 = default;
kk_2304 = _k2303;
SetK(M_2300, kk_2304, Add((GetK(M_2300, kk_2304) is var _t2305 && Truthy(_t2305) ? _t2305 : ((V)(0D))), ((V)((ToNum(GetK(Er_2278, kk_2304)) * ToNum(nw_2269))))));
}
}
return M_2300;
return default;
}, 0, "", true), V.Undef));
dx_2279 = (dx_2279 * ToNum(nw_2269));
dy_2280 = (dy_2280 * ToNum(nw_2269));
rot_2281 = (rot_2281 * ToNum(nw_2269));
if (!(Truthy(committed_2092))) {
SetC(fr_2260, "rdx", ((V)(dx_2279)), ref _ic2283[651]);
} else {
dx_2279 = 0D;
}
return Lit(ref _sh[59], _ln[59], E_2282, ((V)(dx_2279)), ((V)(dy_2280)), ((V)(rot_2281)), w_2264);
return default;
}, 4, "friend", false)).V;
return default;
}, 1, "preScene", false);
bigScene_1694 = Fn((V _self2306, int _argc2307, V _a2309, V _a2310, V _a2311, V _a2312, V[] _rest2308) => {
MC[] _mc2372 = _mc;
IC[] _ic2371 = _ic;
V stg_2313 = default;
V hudEl_2314 = default;
V LS_2315 = default;
V FL_2316 = default;
V FS_2317 = default;
V LAUNCH_2318 = default;
V pinL_2319 = default;
V pinR_2320 = default;
Tup A_2321 = default;
V bubbles_2322 = default;
V bubble_2323 = default;
V fly_2324 = default;
if (_self2306.IsNullish) _self2306 = GlobalV;
bubble_2323 = Fn((V _self2325, int _argc2326, V x_2332, V y_2333, V txt_2334, V _a2331, V[] _rest2327) => {
MC[] _mc2339 = _mc;
IC[] _ic2338 = _ic;
V g_2335 = default;
double w_2336 = 0;
V b_2337 = default;
if (_self2325.IsNullish) _self2325 = GlobalV;
g_2335 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[60], _ln[60], ((V)(0D))), FS_2317);
w_2336 = (26D + (14D * ToNum(GetLen(txt_2334))));
SetC(g_2335, "innerHTML", ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-w_2336) / 2D)).S("\" y=\"-46\" width=\"").N(w_2336).S("\" height=\"40\" rx=\"17\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\"/><path d=\"M-8 -7.5L0 7L8 -7.5\" fill=\"#ffffff\" stroke=\"#4a1a73\" stroke-width=\"3\" stroke-linejoin=\"round\"/><path d=\"M-6.4 -6.2H6.4\" stroke=\"#ffffff\" stroke-width=\"4\"/>").S("<text y=\"-17\" text-anchor=\"middle\" font-family=\"Fredoka, Nunito, sans-serif\" font-weight=\"700\" font-size=\"24\" fill=\"#4a1a73\">").V(txt_2334).S("</text>").End())), ref _ic2338[652]);
b_2337 = Lit(ref _sh[61], _ln[61], g_2335, x_2332, y_2333, tNow_656);
PushC(bubbles_2322, ref _mc2339[284], b_2337);
Call(beep_677, V.Undef, ((V)((700D + (120D * ToNum(GetLen(bubbles_2322)))))), ((V)((1100D + (120D * ToNum(GetLen(bubbles_2322)))))), ((V)(0.16)), ((V)(0.045)), ((V)("triangle")), ((V)(0D)), ((V)("pop")));
return b_2337;
return default;
}, 3, "bubble", false);
fly_2324 = Fn((V _self2340, int _argc2341, V a_2347, V t_2348, V _a2345, V _a2346, V[] _rest2342) => {
MC[] _mc2359 = _mc;
IC[] _ic2358 = _ic;
double w_2349 = 0;
V c_2350 = default;
double EN_2351 = 0;
V kick_2352 = default;
V x_2353 = default;
V y_2354 = default;
V s_2355 = default;
double r_2356 = 0;
V E_2357 = default;
if (_self2340.IsNullish) _self2340 = GlobalV;
w_2349 = (((ToNum(t_2348) - ToNum(hitAt_1607)) / 1000D) - HSTOP_1616);
c_2350 = GetC(a_2347, "c", ref _ic2358[653]);
if ((w_2349 < U0_1653)) {
return (false ? V.True : V.False);
}
if (!(Truthy(GetC(a_2347, "on", ref _ic2358[654])))) {
SetC(a_2347, "on", ((V)(1D)), ref _ic2358[655]);
InvokeC(FL_2316, "appendChild", ref _mc2359[285], GetC(c_2350, "host", ref _ic2358[656]));
InvokeC(c_2350, "hide", ref _mc2359[286], (false ? V.True : V.False));
InvokeC(c_2350, "yaw", ref _mc2359[287], ((V)(0D)));
InvokeC(c_2350, "depth", ref _mc2359[288], ((V)((LtN(GetC(a_2347, "sd", ref _ic2358[657]), 0D) ? 2D : 1D))));
InvokeC(GetK(rings_1595, GetC(GetC(a_2347, "fr", ref _ic2358[658]), "ri", ref _ic2358[659])), "setAttribute", ref _mc2359[289], ((V)("opacity")), ((V)(0D)));
}
EN_2351 = (CD_1660 + 0.3);
kick_2352 = Lit(ref _sh[62], _ln[62], ((V)((3D + (5D * FdLibm.Sin(ToNum(Add(((V)((w_2349 * 19D))), GetC(a_2347, "sd", ref _ic2358[660])))))))), ((V)((3D - (5D * FdLibm.Sin(ToNum(Add(((V)((w_2349 * 19D))), GetC(a_2347, "sd", ref _ic2358[661])))))))));
x_2353 = V.Undef;
y_2354 = V.Undef;
s_2355 = V.Undef;
r_2356 = 0D;
E_2357 = V.Undef;
if ((w_2349 < F0_1654)) {
double p_2360 = 0;
double e_2361 = 0;
p_2360 = ((w_2349 - U0_1653) / (F0_1654 - U0_1653));
e_2361 = (1D - Pow((1D - p_2360), 1.6));
x_2353 = Add(GetC(a_2347, "x0", ref _ic2358[662]), ((V)(((ToNum(GetC(a_2347, "sd", ref _ic2358[663])) * 50D) * p_2360))));
y_2354 = Call(lerp_19, V.Undef, GetC(a_2347, "y0", ref _ic2358[664]), ((V)((-300D))), ((V)(e_2361)));
s_2355 = Call(lerp_19, V.Undef, ((V)(128D)), ((V)(180D)), ((V)(p_2360)));
r_2356 = ((ToNum(GetC(a_2347, "sd", ref _ic2358[665])) * 10D) * FdLibm.Sin((p_2360 * System.Math.PI)));
E_2357 = Object_assign(Lit(ref _sh[63], _ln[63], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)((166D + (22D * FdLibm.Sin((w_2349 * 16D)))))), ((V)((166D - (22D * FdLibm.Sin((w_2349 * 16D))))))), kick_2352);
} else {
if ((w_2349 < F1_1655)) {
double p_2362 = 0;
p_2362 = ((w_2349 - F0_1654) / (F1_1655 - F0_1654));
x_2353 = Call(lerp_19, V.Undef, Add(GetC(a_2347, "x0", ref _ic2358[666]), ((V)((ToNum(GetC(a_2347, "sd", ref _ic2358[667])) * 50D)))), Add(GetC(a_2347, "xE", ref _ic2358[668]), ((V)((ToNum(GetC(a_2347, "sd", ref _ic2358[669])) * 10D)))), ((V)(p_2362)));
y_2354 = Call(lerp_19, V.Undef, ((V)((-320D))), Add(H_586, ((V)(20D))), ((V)(Pow(p_2362, 1.25))));
s_2355 = Call(lerp_19, V.Undef, ((V)(180D)), ((V)(430D)), ((V)(Pow(p_2362, 1.4))));
r_2356 = (((-ToNum(GetC(a_2347, "sd", ref _ic2358[670]))) * 6D) * p_2362);
E_2357 = Object_assign(Lit(ref _sh[64], _ln[64], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(105D)), ((V)(105D))), kick_2352);
} else {
if ((w_2349 < CH_1659)) {
double d_2363 = 0;
double im_2364 = 0;
d_2363 = (w_2349 - F1_1655);
im_2364 = (FdLibm.Exp(((-d_2363) * 12D)) * FdLibm.Cos((d_2363 * 38D)));
x_2353 = Add(GetC(a_2347, "xE", ref _ic2358[671]), ((V)((ToNum(GetC(a_2347, "sd", ref _ic2358[672])) * 10D))));
y_2354 = Add(Add(H_586, ((V)(20D))), ((V)((10D * d_2363))));
s_2355 = ((V)((430D + (14D * im_2364))));
r_2356 = ((-ToNum(GetC(a_2347, "sd", ref _ic2358[673]))) * 6D);
E_2357 = Lit(ref _sh[65], _ln[65], ((V)(1D)), ((V)((0.26 + (0.12 * im_2364)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)(100D)), ((V)(100D)), ((V)(2D)), ((V)(2D)));
} else {
if ((w_2349 < (CD_1660 + 0.1))) {
double p_2365 = 0;
p_2365 = ((w_2349 - CH_1659) / (CD_1660 - CH_1659));
x_2353 = Add(GetC(a_2347, "xE", ref _ic2358[674]), ((V)((ToNum(GetC(a_2347, "sd", ref _ic2358[675])) * 10D))));
y_2354 = Add(Add(H_586, ((V)(24D))), ((V)((ToNum(Add(H_586, ((V)(480D)))) * Pow(p_2365, 1.8)))));
s_2355 = ((V)(430D));
r_2356 = (ToNum(GetC(a_2347, "sd", ref _ic2358[676])) * ((-6D) + (14D * p_2365)));
E_2357 = Lit(ref _sh[66], _ln[66], ((V)(1D)), ((V)((0.24 - (0.1 * p_2365)))), ((V)(1D)), ((V)(1D)), ((V)(0.25)), ((V)((100D + (40D * p_2365)))), ((V)((100D + (40D * p_2365)))));
} else {
if ((w_2349 < EN_2351)) {
InvokeC(c_2350, "hide", ref _mc2359[290], (true ? V.True : V.False));
return (true ? V.True : V.False);
} else {
double e_2366 = 0;
V b_2367 = default;
V yE_2368 = default;
e_2366 = (w_2349 - EN_2351);
b_2367 = Call(cl_18, V.Undef, ((V)((e_2366 / 0.42))), ((V)(0D)), ((V)(1D)));
yE_2368 = Add(H_586, ((V)(46D)));
InvokeC(c_2350, "hide", ref _mc2359[291], (false ? V.True : V.False));
x_2353 = GetC(a_2347, "xE", ref _ic2358[677]);
s_2355 = ((V)(236D));
if (LtN(b_2367, 1D)) {
y_2354 = ((V)((ToNum(Call(lerp_19, V.Undef, Add(H_586, ((V)(300D))), yE_2368, ((V)((1D - Pow((1D - ToNum(b_2367)), 3D)))))) - (50D * FdLibm.Sin((ToNum(b_2367) * System.Math.PI))))));
E_2357 = Lit(ref _sh[67], _ln[67], ((V)(1D)), ((V)(((-0.15) * (1D - ToNum(b_2367))))), ((V)(1D)), ((V)(1D)), ((V)(0.9)), ((V)(170D)), ((V)(170D)));
} else {
double h_2369 = 0;
double hp_2370 = 0;
h_2369 = (e_2366 - 0.42);
hp_2370 = System.Math.Abs(FdLibm.Sin(ToNum(Add(((V)((h_2369 * 7D))), GetC(a_2347, "sd", ref _ic2358[678])))));
y_2354 = ((V)((ToNum(yE_2368) - (16D * hp_2370))));
E_2357 = Lit(ref _sh[68], _ln[68], ((V)(Max(0D, (1D - (h_2369 * 0.4))))), ((V)(1D)), ((V)(1D)), ((V)(0.85)), ((V)(0.5)), ((V)(((hp_2370 < 0.2) ? 0.1 : ((-0.06) * hp_2370)))), ((V)((162D + (18D * FdLibm.Sin(ToNum(Add(((V)((h_2369 * 12D))), GetC(a_2347, "sd", ref _ic2358[679])))))))), ((V)((162D - (18D * FdLibm.Sin(ToNum(Add(((V)((h_2369 * 12D))), GetC(a_2347, "sd", ref _ic2358[680])))))))));
}
if ((!(Truthy(GetC(a_2347, "b", ref _ic2358[681]))) && Ge(((V)(e_2366)), GetC(a_2347, "sayAt", ref _ic2358[682])))) {
SetC(a_2347, "b", Call(bubble_2323, V.Undef, x_2353, ((V)(((ToNum(yE_2368) - (236D * 0.93)) - 8D))), GetC(a_2347, "say", ref _ic2358[683])), ref _ic2358[684]);
}
}
}
}
}
}
InvokeC(c_2350, "pose", ref _mc2359[292], E_2357);
InvokeC(c_2350, "rot", ref _mc2359[293], ((V)(r_2356)), ((V)(50D)), ((V)(60D)));
InvokeC(c_2350, "set", ref _mc2359[294], x_2353, y_2354, s_2355);
return (true ? V.True : V.False);
return default;
}, 2, "fly", false);
stg_2313 = GetC(GetC(ctx_582, "crl", ref _ic2371[685]), "parentNode", ref _ic2371[686]);
hudEl_2314 = InvokeC(stg_2313, "querySelector", ref _mc2372[295], ((V)(".yg-hud")));
LS_2315 = ((V)("position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none;overflow:hidden;"));
FL_2316 = InvokeC(GV("document", ref _ic2371[687]), "createElement", ref _mc2372[296], ((V)("div")));
SetC(FL_2316, "className", ((V)("yg-layer yg-crl")), ref _ic2371[688]);
SetC(GetC(FL_2316, "style", ref _ic2371[689]), "cssText", LS_2315, ref _ic2371[690]);
InvokeC(stg_2313, "insertBefore", ref _mc2372[297], FL_2316, hudEl_2314);
FS_2317 = Call(S_17, V.Undef, ((V)("svg")), Lit(ref _sh[69], _ln[69], ((V)(JsStrBuf.Begin().S("0 0 ").V(W_585).S(" ").V(H_586).End())), ((V)("none")), LS_2315));
InvokeC(stg_2313, "insertBefore", ref _mc2372[298], FS_2317, hudEl_2314);
LAUNCH_2318 = ((vr_1600 >= 100D) ? V.True : V.False);
pinL_2319 = InvokeC(friends_657, "find", ref _mc2372[299], Fn((V _arrowThis2380, int _argc2373, V f_2379, V _a2376, V _a2377, V _a2378, V[] _rest2374) => {
IC[] _ic2381 = _ic;
return (GetC(f_2379, "in", ref _ic2381[691]) is var _t2382 && !Truthy(_t2382) ? _t2382 : (LtN(GetC(f_2379, "side", ref _ic2381[692]), 0D) ? V.True : V.False));
}, 1, "", true));
pinR_2320 = InvokeC(friends_657, "find", ref _mc2372[300], Fn((V _arrowThis2390, int _argc2383, V f_2389, V _a2386, V _a2387, V _a2388, V[] _rest2384) => {
IC[] _ic2391 = _ic;
return (GetC(f_2389, "in", ref _ic2391[693]) is var _t2392 && !Truthy(_t2392) ? _t2392 : (GtN(GetC(f_2389, "side", ref _ic2391[694]), 0D) ? V.True : V.False));
}, 1, "", true));
A_2321 = new Tup(Lit(ref _sh[70], _ln[70], GetC(pinL_2319, "c", ref _ic2371[695]), pinL_2319, GetC(pinL_2319, "x", ref _ic2371[696]), GetC(pinL_2319, "y", ref _ic2371[697]), ((V)((ToNum(W_585) * 0.24))), ((V)((-1D))), ((V)("YAY!")), ((V)(0.3))), Lit(ref _sh[71], _ln[71], GetC(pinR_2320, "c", ref _ic2371[698]), pinR_2320, GetC(pinR_2320, "x", ref _ic2371[699]), GetC(pinR_2320, "y", ref _ic2371[700]), ((V)((ToNum(W_585) * 0.76))), ((V)(1D)), ((V)("Woohoo!")), ((V)(0.5))));
bubbles_2322 = Arr();
return NewObj(4).Put("own", Fn((V _arrowThis2401, int _argc2393, V fr_2399, V t_2400, V _a2397, V _a2398, V[] _rest2394) => {
return (LAUNCH_2318 is var _t2402 && !Truthy(_t2402) ? _t2402 : (SEq(fr_2399, pinL_2319) ? Call(fly_2324, V.Undef, A_2321.Get(0), t_2400) : (SEq(fr_2399, pinR_2320) ? Call(fly_2324, V.Undef, A_2321.Get(1), t_2400) : (false ? V.True : V.False))));
}, 2, "own", true)).Put("afterBoom", Fn((V _self2403, int _argc2404, V _a2406, V _a2407, V _a2408, V _a2409, V[] _rest2405) => {
IC[] _ic2410 = _ic;
if (_self2403.IsNullish) _self2403 = GlobalV;
if (Truthy(LAUNCH_2318)) {
SetC(pinL_2319, "knock", ((V)(0D)), ref _ic2410[701]);
SetC(pinR_2320, "knock", ((V)(0D)), ref _ic2410[702]);
}
return default;
}, 0, "afterBoom", false)).Put("say", Fn((V _arrowThis2420, int _argc2411, V x_2417, V y_2418, V txt_2419, V _a2416, V[] _rest2412) => {
return Call(bubble_2323, V.Undef, x_2417, y_2418, txt_2419);
}, 3, "say", true)).Put("frame", Fn((V _self2421, int _argc2422, V t_2428, V dt_2429, V _a2426, V _a2427, V[] _rest2423) => {
MC[] _mc2445 = _mc;
IC[] _ic2430 = _ic;
if (_self2421.IsNullish) _self2421 = GlobalV;
SetC(GetC(FL_2316, "style", ref _ic2430[708]), "transform", SetC(GetC(FS_2317, "style", ref _ic2430[706]), "transform", GetC(GetC(GetC(ctx_582, "crl", ref _ic2430[703]), "style", ref _ic2430[704]), "transform", ref _ic2430[705]), ref _ic2430[707]), ref _ic2430[709]);
InvokeC(bubbles_2322, "forEach", ref _mc2445[303], Fn((V _arrowThis2439, int _argc2431, V b_2437, V j_2438, V _a2435, V _a2436, V[] _rest2432) => {
MC[] _mc2444 = _mc;
IC[] _ic2443 = _ic;
double a_2440 = 0;
V p_2441 = default;
double sc_2442 = 0;
a_2440 = ((ToNum(t_2428) - ToNum(GetC(b_2437, "t0", ref _ic2443[710]))) / 1000D);
p_2441 = Call(cl_18, V.Undef, ((V)((a_2440 / 0.28))), ((V)(0D)), ((V)(1D)));
sc_2442 = (LtN(p_2441, 1D) ? ((0.3 + (0.7 * ToNum(p_2441))) + (0.25 * FdLibm.Sin((ToNum(p_2441) * System.Math.PI)))) : 1D);
InvokeC(GetC(b_2437, "g", ref _ic2443[711]), "setAttribute", ref _mc2444[301], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(Min(1D, (a_2440 / 0.08))))));
InvokeC(GetC(b_2437, "g", ref _ic2443[714]), "setAttribute", ref _mc2444[302], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, GetC(b_2437, "x", ref _ic2443[712]))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(b_2437, "y", ref _ic2443[713])) - (4D * FdLibm.Sin(ToNum(Add(((V)((a_2440 * 4D))), j_2438))))))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2442)))).S(")").End())));
return default;
}, 2, "", true));
return default;
}, 2, "frame", false)).V;
return default;
}, 0, "bigScene", false);
boom_1695 = Fn((V _self2446, int _argc2447, V t_2453, V _a2450, V _a2451, V _a2452, V[] _rest2448) => {
MC[] _mc2454 = _mc;
IC[] _ic2455 = _ic;
if (_self2446.IsNullish) _self2446 = GlobalV;
InvokeC(SFX_21, "splash", ref _mc2454[304]);
if (GtN(k_1569, 0.5)) {
Call(GV("setTimeout", ref _ic2455[717]), V.Undef, GetC(SFX_21, "splash", ref _ic2455[716]), ((V)(120D)));
}
if (GtN(k_1569, 0.85)) {
Call(GV("setTimeout", ref _ic2455[720]), V.Undef, GetC(SFX_21, "splash", ref _ic2455[719]), ((V)(260D)));
}
SetC(st_662, "shake", ((V)((3D + (26D * ToNum(k_1569))))), ref _ic2455[721]);
Invoke(ctx_582, "burst", ((V)(LX_1580)), ((V)((WY_1579 - 6D))), ((V)("drop")), ((V)(Round((8D + (30D * ToNum(k_1569)))))), Lit(ref _sh[72], _ln[72], ((V)((200D + (520D * ToNum(k_1569))))), ((V)(1.4)), ((V)((0.9 + (0.7 * ToNum(k_1569))))), ((V)(520D)), ((V)((1D + (0.6 * ToNum(k_1569)))))));
Invoke(ctx_582, "burst", ((V)(LX_1580)), ((V)(WY_1579)), ((V)("drop")), ((V)(Round((10D + (30D * ToNum(k_1569)))))), Lit(ref _sh[73], _ln[73], ((V)((100D + (150D * ToNum(k_1569))))), ((V)(3.2)), ((V)(0.9)), ((V)(420D)), ((V)("#ffffff")), ((V)(1.2))));
InvokeC(friends_657, "forEach", ref _mc2454[307], Fn((V _arrowThis2464, int _argc2456, V fr_2462, V i_2463, V _a2460, V _a2461, V[] _rest2457) => {
IC[] _ic2469 = _ic;
double tx_2465 = 0;
double ty_2466 = 0;
V reach_2467 = default;
double T_2468 = 0;
tx_2465 = (ToNum(GetC(fr_2462, "x", ref _ic2469[722])) - LX_1580);
ty_2466 = ((ToNum(GetC(fr_2462, "y", ref _ic2469[723])) - 60D) - WY_1579);
reach_2467 = (Truthy(GetC(fr_2462, "in", ref _ic2469[724])) ? ((V)(1D)) : Call(cl_18, V.Undef, ((V)(((ToNum(k_1569) - 0.2) / 0.6))), ((V)(0D)), ((V)(1D))));
T_2468 = (0.42 + (System.Math.Abs(tx_2465) / 1400D));
if ((GtN(reach_2467, 0D) && (CV_1621 < 1D))) {
{
double j_2470 = 0;
double n_2471 = 0;
j_2470 = 0D;
n_2471 = Round((5D + (16D * ToNum(reach_2467))));
while (true) {
if (!((j_2470 < n_2471))) break;
double Tj_2473 = 0;
double ex_2474 = 0;
double ey_2475 = 0;
double vx_2476 = 0;
double vy_2477 = 0;
Tj_2473 = (T_2468 * (0.92 + (ToNum(Call(Rq_1627, V.Undef)) * 0.16)));
ex_2474 = (tx_2465 + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 50D));
ey_2475 = (ty_2466 + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 50D));
vx_2476 = (ex_2474 / Tj_2473);
vy_2477 = ((ey_2475 - (((0.5 * 900D) * Tj_2473) * Tj_2473)) / Tj_2473);
Call(spawn_1639, V.Undef, ((V)((LX_1580 + (Sign(tx_2465) * 14D)))), ((V)((WY_1579 - 8D))), ((V)(vx_2476)), ((V)(vy_2477)), ((V)((3D + (ToNum(Call(Rq_1627, V.Undef)) * (2D + (4D * ToNum(k_1569))))))), ((V)(((WY_1579 + ey_2475) + 4D))), ((V)(1D)));
j_2470++;
}
}
}
SetC(fr_2462, "hitAt", Add(Add(t_2453, ((V)((HSTOP_1616 * 1000D)))), ((V)((Truthy(GetC(fr_2462, "in", ref _ic2469[725])) ? 120D : ((CV_1621 >= 1D) ? ((CR1_1657 - 0.06) * 1000D) : (T_2468 * 1000D)))))), ref _ic2469[726]);
SetC(fr_2462, "knock", ((Truthy(GetC(fr_2462, "in", ref _ic2469[727])) ? GeN(k_1569, 0.5) : GeN(k_1569, 0.7)) ? V.True : V.False), ref _ic2469[728]);
SetC(fr_2462, "wetOn", (GetC(fr_2462, "in", ref _ic2469[729]) is var _t2478 && Truthy(_t2478) ? _t2478 : (GeN(k_1569, 0.3) ? V.True : V.False)), ref _ic2469[730]);
Call(GV("setTimeout", ref _ic2469[739]), V.Undef, Fn((V _arrowThis2496, int _argc2490, V _a2492, V _a2493, V _a2494, V _a2495, V[] _rest2491) => {
MC[] _mc2500 = _mc;
IC[] _ic2497 = _ic;
if (Truthy(((GetC(fr_2462, "wetOn", ref _ic2497[735]) is var _t2498 && !Truthy(_t2498) ? _t2498 : GetC(fr_2462, "knock", ref _ic2497[736])) is var _t2499 && !Truthy(_t2499) ? _t2499 : (!(Truthy(GetC(fr_2462, "in", ref _ic2497[737]))) ? V.True : V.False)))) {
InvokeC(SFX_21, "thud", ref _mc2500[306]);
}
return default;
}, 0, "", true), ((V)(Max(0D, (ToNum(GetC(fr_2462, "hitAt", ref _ic2469[738])) - ToNum(t_2453))))));
return default;
}, 2, "", true));
Call(GV("setTimeout", ref _ic2455[740]), V.Undef, Fn((V _arrowThis2515, int _argc2509, V _a2511, V _a2512, V _a2513, V _a2514, V[] _rest2510) => {
MC[] _mc2516 = _mc;
Invoke(ctx_582, "toast", tr_1571.Get(1), ((V)((ToNum(W_585) / 2D))), ((V)(70D)), tr_1571.Get(2), (true ? V.True : V.False));
Invoke(ctx_582, "add", ((V)(pts_1572)), ((V)((ToNum(W_585) / 2D))), ((V)(124D)), ((V)(JsStrBuf.Begin().S("+").N(pts_1572).End())), tr_1571.Get(2));
if (GtN(k_1569, 0.55)) {
InvokeC(SFX_21, "score", ref _mc2516[309]);
}
return default;
}, 0, "", true), ((V)(520D)));
return default;
}, 1, "boom", false);
k_1569 = SetC(st_662, "k", Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_662, "lipV", ref _ic2517[741])) - 25D) / 85D))), ((V)(0D)), ((V)(1.15))), ref _ic2517[742]);
v_1570 = GetC(st_662, "lipV", ref _ic2517[743]);
tr_1571 = CallT(tierOf_63, V.Undef, v_1570);
pts_1572 = (Round(ToNum(v_1570)) * 10D);
PX_1573 = 390D;
PY_1574 = 244D;
RX_1575 = 186D;
RY_1576 = 44D;
TB_1577 = 19D;
IR_1578 = 24D;
WY_1579 = (PY_1574 + 9D);
LX_1580 = 370D;
ell_1581 = Fn((V _arrowThis2529, int _argc2518, V cx_2524, V cy_2525, V rx_2526, V ry_2527, V[] _rest2519) => {
V a_2528 = default;
a_2528 = (_argc2518 > 4 ? _rest2519[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(r2_20, V.Undef, cx_2524)).S("\" cy=\"").V(Call(r2_20, V.Undef, cy_2525)).S("\" rx=\"").V(Call(r2_20, V.Undef, rx_2526)).S("\" ry=\"").V(Call(r2_20, V.Undef, ry_2527)).S("\" ").V(a_2528).S("/>").End()));
}, 5, "", true);
b_1582 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"ygpSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fc0ff\"/><stop offset=\"0.7\" stop-color=\"#c4e8ff\"/><stop offset=\"1\" stop-color=\"#e6f6ff\"/></linearGradient>", "<linearGradient id=\"ygpGr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fdc6e\"/><stop offset=\"1\" stop-color=\"#5aaa48\"/></linearGradient><linearGradient id=\"ygpW\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a6ecff\"/><stop offset=\"1\" stop-color=\"#3ea8ea\"/></linearGradient>", "<linearGradient id=\"ygpBl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6cbcff\"/><stop offset=\"0.45\" stop-color=\"#2a86e6\"/><stop offset=\"1\" stop-color=\"#1a5fb0\"/></linearGradient><linearGradient id=\"ygpWt\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f2f6fb\"/><stop offset=\"1\" stop-color=\"#c9d6e6\"/></linearGradient>", "<linearGradient id=\"ygpSp\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.55\" stop-color=\"#dff4ff\"/><stop offset=\"1\" stop-color=\"#8fd6ff\"/></linearGradient><radialGradient id=\"ygpSun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.5\" stop-color=\"#ffe680\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe680\" stop-opacity=\"0\"/></radialGradient></defs>"));
b_1582.S("<rect x=\"-20\" y=\"-20\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"260\" fill=\"url(#ygpSky)\"/><circle cx=\"676\" cy=\"56\" r=\"70\" fill=\"url(#ygpSun)\"/><circle cx=\"676\" cy=\"56\" r=\"24\" fill=\"#fff3a0\"/>");
InvokeC(Arr(Arr(((V)(110D)), ((V)(58D)), ((V)(0.9))), Arr(((V)(300D)), ((V)(38D)), ((V)(0.65))), Arr(((V)(520D)), ((V)(74D)), ((V)(0.75))), Arr(((V)(760D)), ((V)(30D)), ((V)(0.55)))), "forEach", ref _mc2544[310], Fn((V _arrowThis2543, int _argc2530, V _a2532, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
V x_2538 = default;
V y_2540 = default;
V s_2542 = default;
{ V _t2536 = ListOf(_a2532);
{ V _t2537 = GetIdx(_t2536, 0D);
x_2538 = _t2537; }
{ V _t2539 = GetIdx(_t2536, 1D);
y_2540 = _t2539; }
{ V _t2541 = GetIdx(_t2536, 2D);
s_2542 = _t2541; }
}
b_1582.S("<g transform=\"translate(").V(x_2538).S(" ").V(y_2540).S(") scale(").V(s_2542).S(")\" fill=\"#ffffff\" opacity=\"0.95\"><circle cx=\"-26\" cy=\"4\" r=\"18\"/><circle cx=\"0\" cy=\"-8\" r=\"25\"/><circle cx=\"27\" cy=\"2\" r=\"19\"/><circle cx=\"10\" cy=\"10\" r=\"18\"/><circle cx=\"-12\" cy=\"11\" r=\"16\"/></g>");
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(30D)), ((V)(1.1))), Arr(((V)(130D)), ((V)(0.85))), Arr(((V)(250D)), ((V)(1D))), Arr(((V)(540D)), ((V)(0.9))), Arr(((V)(650D)), ((V)(1.15))), Arr(((V)(760D)), ((V)(0.9)))), "forEach", ref _mc2544[311], Fn((V _arrowThis2556, int _argc2545, V _a2547, V _a2548, V _a2549, V _a2550, V[] _rest2546) => {
V x_2553 = default;
V s_2555 = default;
{ V _t2551 = ListOf(_a2547);
{ V _t2552 = GetIdx(_t2551, 0D);
x_2553 = _t2552; }
{ V _t2554 = GetIdx(_t2551, 1D);
s_2555 = _t2554; }
}
b_1582.S("<g transform=\"translate(").V(x_2553).S(" 196) scale(").V(s_2555).S(")\"><rect x=\"-6\" y=\"-60\" width=\"12\" height=\"62\" rx=\"3\" fill=\"#8a5a34\"/><circle cx=\"-22\" cy=\"-70\" r=\"28\" fill=\"#57a854\"/><circle cx=\"20\" cy=\"-74\" r=\"30\" fill=\"#57a854\"/><circle cx=\"0\" cy=\"-98\" r=\"32\" fill=\"#6cbb5c\"/><circle cx=\"-10\" cy=\"-106\" r=\"13\" fill=\"#8fd47a\" opacity=\"0.85\"/></g>");
return default;
}, 1, "", true));
b_1582.S("<rect x=\"-20\" y=\"166\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/><rect x=\"-20\" y=\"188\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"6\" fill=\"#f3e8da\"/>");
{
double x_2557 = 0;
x_2557 = (-10D);
while (true) {
if (!(Lt(((V)(x_2557)), Add(W_585, ((V)(20D)))))) break;
b_1582.S("<path d=\"M").N(x_2557).S(" 210V164L").N((x_2557 + 7D)).S(" 156L").N((x_2557 + 14D)).S(" 164V210Z\" fill=\"#fffaf2\" stroke=\"#e2cfb8\" stroke-width=\"1\"/>");
x_2557 = (x_2557 + 20D);
}
}
b_1582.S("<rect x=\"-20\" y=\"206\" width=\"").V(Add(W_585, ((V)(40D)))).S("\" height=\"").N((ToNum(H_586) - 186D)).S("\" fill=\"url(#ygpGr)\"/>");
{
double i_2559 = 0;
i_2559 = 0D;
while (true) {
if (!((i_2559 < 9D))) break;
b_1582.S("<path d=\"M").N(((i_2559 * 100D) - 60D)).S(" ").V(Add(H_586, ((V)(10D)))).S("L").N(((i_2559 * 100D) + 10D)).S(" 206H").N(((i_2559 * 100D) + 50D)).S("L").N(((i_2559 * 100D) - 10D)).S(" ").V(Add(H_586, ((V)(10D)))).S("Z\" fill=\"#ffffff\" opacity=\"0.05\"/>");
i_2559++;
}
}
R_1583 = Call(rnd_37, V.Undef, ((V)(42D)));
{
double i_2561 = 0;
i_2561 = 0D;
while (true) {
if (!((i_2561 < 70D))) break;
double x_2563 = 0;
double y_2564 = 0;
double q_2565 = 0;
x_2563 = (ToNum(Call(R_1583, V.Undef)) * ToNum(W_585));
y_2564 = (212D + (ToNum(Call(R_1583, V.Undef)) * (ToNum(H_586) - 212D)));
q_2565 = (0.7 + ((y_2564 - 206D) / 150D));
b_1582.S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)((x_2563 - (3D * q_2565)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2564)))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2565))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-7D) * q_2565))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2565))))).S(" ").V(Call(r2_20, V.Undef, ((V)((5D * q_2565))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2565))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-8D) * q_2565))))).S("l").V(Call(r2_20, V.Undef, ((V)((2D * q_2565))))).S(" ").V(Call(r2_20, V.Undef, ((V)((8D * q_2565))))).S("Z\" fill=\"#4f9a3e\" opacity=\"0.55\"/>");
i_2561++;
}
}
InvokeC(Arr(Arr(((V)(60D)), ((V)(214D))), Arr(((V)(200D)), ((V)(212D))), Arr(((V)(470D)), ((V)(213D))), Arr(((V)(600D)), ((V)(214D))), Arr(((V)(720D)), ((V)(212D)))), "forEach", ref _mc2544[312], Fn((V _arrowThis2578, int _argc2566, V _a2568, V i_2572, V _a2570, V _a2571, V[] _rest2567) => {
V x_2575 = default;
V y_2577 = default;
{ V _t2573 = ListOf(_a2568);
{ V _t2574 = GetIdx(_t2573, 0D);
x_2575 = _t2574; }
{ V _t2576 = GetIdx(_t2573, 1D);
y_2577 = _t2576; }
}
{
double j_2579 = 0;
j_2579 = 0D;
while (true) {
if (!((j_2579 < 6D))) break;
double fx_2581 = 0;
double fy_2582 = 0;
fx_2581 = (ToNum(Add(x_2575, ((V)((j_2579 * 9D))))) - 22D);
fy_2582 = ((ToNum(y_2577) - 6D) - ((j_2579 % 2D) * 5D));
b_1582.S("<path d=\"M").N(fx_2581).S(" ").V(Add(y_2577, ((V)(2D)))).S("V").N(fy_2582).S("\" stroke=\"#4f9a3e\" stroke-width=\"1.6\"/><circle cx=\"").N(fx_2581).S("\" cy=\"").N(fy_2582).S("\" r=\"3.2\" fill=\"").V(GetIdx(Arr(((V)("#ff8fc8")), ((V)("#fff3a8")), ((V)("#ffffff")), ((V)("#d9c8ff")), ((V)("#ffb0a0"))), (ToNum(Add(i_2572, ((V)(j_2579)))) % 5D))).S("\"/>");
j_2579++;
}
}
return default;
}, 2, "", true));
b_1582.S("<g transform=\"translate(250 350) rotate(-4)\"><rect x=\"-46\" y=\"-12\" width=\"92\" height=\"26\" rx=\"4\" fill=\"#ffffff\"/><path d=\"M-46 -6H46M-46 4H46\" stroke=\"#ff7a8a\" stroke-width=\"5\"/></g><g fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"><ellipse cx=\"36\" cy=\"350\" rx=\"9\" ry=\"4.5\"/><ellipse cx=\"56\" cy=\"353\" rx=\"9\" ry=\"4.5\"/></g>");
b_1582.S("<path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#3a9a4a\" stroke-width=\"6\" stroke-linecap=\"round\"/><path d=\"M-10 300C40 312 70 290 110 296S196 262 212 240\" fill=\"none\" stroke=\"#6fcf6a\" stroke-width=\"2\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
b_1582.S("<g transform=\"translate(742 302)\"><path d=\"M-44 0V-10M44 0V-10M-44 -10H18L40 -38\" stroke=\"#e8e0d4\" stroke-width=\"3.4\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"M-42 -14H18L38 -40\" stroke=\"#5cb8ff\" stroke-width=\"9\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></g>");
b_1582.S("<g id=\"ygpFlood\"></g>");
b_1582.V(Call(ell_1581, V.Undef, ((V)((PX_1573 + 6D))), ((V)(((PY_1574 + (3D * TB_1577)) + 6D))), ((V)((RX_1575 + 18D))), ((V)((RY_1576 * 0.7))), ((V)("fill=\"#2a4a20\" opacity=\"0.22\""))));
b_1582.S("<path d=\"M").N((PX_1573 - RX_1575)).S(" ").N(PY_1574).S("A").N(RX_1575).S(" ").N(RY_1576).S(" 0 1 1 ").N((PX_1573 + RX_1575)).S(" ").N(PY_1574).S("A").N(RX_1575).S(" ").N(RY_1576).S(" 0 1 1 ").N((PX_1573 - RX_1575)).S(" ").N(PY_1574).S("Z\" fill=\"#3f9af0\"/>").V(Call(ell_1581, V.Undef, ((V)(PX_1573)), ((V)((PY_1574 - 3D))), ((V)((RX_1575 - 9D))), ((V)((RY_1576 - 4D))), ((V)("fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.6\""))));
b_1582.V(Call(ell_1581, V.Undef, ((V)(PX_1573)), ((V)((PY_1574 + 2D))), ((V)((RX_1575 - IR_1578))), ((V)((RY_1576 - 7D))), ((V)("fill=\"#1b5fae\""))));
water_1584 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V);
SetC(water_1584, "innerHTML", ((V)(JsStrBuf.Begin().V(Add(Call(ell_1581, V.Undef, ((V)(PX_1573)), ((V)(WY_1579)), ((V)(((RX_1575 - IR_1578) - 3D))), ((V)((RY_1576 - 13D))), ((V)("fill=\"url(#ygpW)\""))), InvokeC(InvokeC(Arr(Arr(((V)((-70D))), ((V)((-4D)))), Arr(((V)(40D)), ((V)(6D))), Arr(((V)((-10D))), ((V)((-8D)))), Arr(((V)(80D)), ((V)((-2D)))), Arr(((V)((-40D))), ((V)(8D)))), "map", ref _mc2544[313], Fn((V _arrowThis2595, int _argc2583, V _a2585, V i_2589, V _a2587, V _a2588, V[] _rest2584) => {
V x_2592 = default;
V y_2594 = default;
{ V _t2590 = ListOf(_a2585);
{ V _t2591 = GetIdx(_t2590, 0D);
x_2592 = _t2591; }
{ V _t2593 = GetIdx(_t2590, 1D);
y_2594 = _t2593; }
}
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(Add(((V)(PX_1573)), x_2592)) - 16D)).S(" ").V(Add(((V)(WY_1579)), y_2594)).S("q8 -4 16 0t16 0\" stroke=\"#ffffff\" stroke-width=\"2\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\" class=\"ygs-bob\" style=\"animation-delay:").N((ToNum(i_2589) * 0.3)).S("s\"/>").End()));
}, 2, "", true)), "join", ref _mc2544[314], ((V)(""))))).S("<g opacity=\"0.35\" transform=\"translate(").N((PX_1573 + 60D)).S(" ").N((WY_1579 + 4D)).S(")\"><path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\" transform=\"scale(1.6)\"/></g><g opacity=\"0.35\" transform=\"translate(").N((PX_1573 - 90D)).S(" ").N((WY_1579 + 2D)).S(") scale(1.5)\"><path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\"/></g>").End())), ref _ic2517[744]);
duck_1585 = ((V)("<g class=\"ygs-bob\"><ellipse cx=\"0\" cy=\"2\" rx=\"13\" ry=\"4\" fill=\"#1a5fb0\" opacity=\"0.25\"/><path d=\"M-12 -2Q-12 -12 0 -12Q8 -12 10 -6Q12 -2 6 0H-8Q-12 0 -12 -2Z\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><circle cx=\"4\" cy=\"-17\" r=\"7\" fill=\"#ffd84a\" stroke=\"#d09a20\" stroke-width=\"1.2\"/><path d=\"M10 -17l6 1l-6 3Z\" fill=\"#ff8a3a\"/><circle cx=\"6\" cy=\"-19\" r=\"1.3\" fill=\"#2a1a10\"/><path d=\"M-8 -6q5 -3 9 0\" stroke=\"#e8b82a\" stroke-width=\"1.5\" fill=\"none\"/></g>"));
ballS_1586 = ((V)("<g class=\"ygs-bob\" style=\"animation-delay:.6s\"><circle cy=\"-10\" r=\"11\" fill=\"#ffffff\" stroke=\"#c8c0b4\" stroke-width=\"1.2\"/><path d=\"M0 -21A11 11 0 0 1 11 -10L0 -10Z\" fill=\"#ff7a8a\"/><path d=\"M0 1A11 11 0 0 1 -11 -10L0 -10Z\" fill=\"#5cb8ff\"/><path d=\"M-11 -10A11 11 0 0 1 0 -21L0 -10Z\" fill=\"#ffd84a\"/></g>"));
duckG_1587 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1573 - 112D)).S(" ").N((WY_1579 + 2D)).S(")").End()))));
ballG_1588 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[75], _ln[75], ((V)(JsStrBuf.Begin().S("translate(").N((PX_1573 + 122D)).S(" ").N((WY_1579 + 2D)).S(")").End()))));
SetC(duckG_1587, "innerHTML", duck_1585, ref _ic2517[745]);
SetC(ballG_1588, "innerHTML", ballS_1586, ref _ic2517[746]);
SetC(scB_602, "innerHTML", ((V)(b_1582.Str)), ref _ic2517[747]);
InvokeC(scB_602, "appendChild", ref _mc2544[315], water_1584);
flood_1589 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)(PX_1573)), ((V)(((PY_1574 + (3D * TB_1577)) + 16D))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), InvokeC(scB_602, "querySelector", ref _mc2544[316], ((V)("#ygpFlood"))));
YW_1590 = (WY_1579 + 2D);
splG_1591 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
wc_1592 = Call(S_17, V.Undef, ((V)("clipPath")), Lit(ref _sh[77], _ln[77], ((V)("ygpWc"))), scF_610);
Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[78], _ln[78], ((V)((-20D))), ((V)(YW_1590)), Add(W_585, ((V)(40D))), H_586), wc_1592);
waterF_1593 = InvokeC(water_1584, "cloneNode", ref _mc2544[317], (true ? V.True : V.False));
InvokeC(waterF_1593, "setAttribute", ref _mc2544[318], ((V)("clip-path")), ((V)("url(#ygpWc)")));
InvokeC(scF_610, "appendChild", ref _mc2544[319], waterF_1593);
ringG_1594 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
rings_1595 = InvokeC(Arr(((V)(LX_1580)), ((V)(506D)), ((V)(274D))), "map", ref _mc2544[320], Fn((V _arrowThis2603, int _argc2596, V x_2602, V _a2599, V _a2600, V _a2601, V[] _rest2597) => {
return Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], x_2602, ((V)((YW_1590 + 1D))), ((V)(32D)), ((V)(6.5)), ((V)("none")), ((V)("#ffffff")), ((V)(2.4)), ((V)(0D)), ((V)("ygs-bob"))), ringG_1594);
}, 1, "", true));
InvokeC(scF_610, "appendChild", ref _mc2544[321], duckG_1587);
InvokeC(scF_610, "appendChild", ref _mc2544[322], ballG_1588);
front_1596 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
spillG_1597 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
f_1598 = new JsStrBuf("");
f_1598.S("<path d=\"M").N((PX_1573 - RX_1575)).S(" ").N(PY_1574).S("A").N(RX_1575).S(" ").N(RY_1576).S(" 0 0 0 ").N((PX_1573 + RX_1575)).S(" ").N(PY_1574).S("L").N(((PX_1573 + RX_1575) - IR_1578)).S(" ").N((PY_1574 + 2D)).S("A").N((RX_1575 - IR_1578)).S(" ").N((RY_1576 - 7D)).S(" 0 0 1 ").N(((PX_1573 - RX_1575) + IR_1578)).S(" ").N((PY_1574 + 2D)).S("Z\" fill=\"#3f9af0\"/>");
f_1598.S("<path d=\"M").N(((PX_1573 - RX_1575) + 8D)).S(" ").N((PY_1574 + 6D)).S("A").N((RX_1575 - 8D)).S(" ").N((RY_1576 - 2D)).S(" 0 0 0 ").N(((PX_1573 + RX_1575) - 8D)).S(" ").N((PY_1574 + 6D)).S("\" fill=\"none\" stroke=\"#9ad6ff\" stroke-width=\"3\" opacity=\"0.7\"/>");
InvokeC(Arr(Arr(((V)("url(#ygpBl)")), ((V)(0D))), Arr(((V)("url(#ygpWt)")), ((V)(1D))), Arr(((V)("url(#ygpBl)")), ((V)(2D)))), "forEach", ref _mc2544[323], Fn((V _arrowThis2615, int _argc2604, V _a2606, V _a2607, V _a2608, V _a2609, V[] _rest2605) => {
double yt_2616 = 0;
double yb_2617 = 0;
V c_2612 = default;
V j_2614 = default;
{ V _t2610 = ListOf(_a2606);
{ V _t2611 = GetIdx(_t2610, 0D);
c_2612 = _t2611; }
{ V _t2613 = GetIdx(_t2610, 1D);
j_2614 = _t2613; }
}
yt_2616 = ((PY_1574 + 4D) + (ToNum(j_2614) * TB_1577));
yb_2617 = (yt_2616 + TB_1577);
f_1598.S("<path d=\"M").N((PX_1573 - RX_1575)).S(" ").N(yt_2616).S("A").N(RX_1575).S(" ").N(RY_1576).S(" 0 0 0 ").N((PX_1573 + RX_1575)).S(" ").N(yt_2616).S("L").N((PX_1573 + RX_1575)).S(" ").N(yb_2617).S("A").N(RX_1575).S(" ").N(RY_1576).S(" 0 0 1 ").N((PX_1573 - RX_1575)).S(" ").N(yb_2617).S("Z\" fill=\"").V(c_2612).S("\" stroke=\"").S((SEqN(j_2614, 1D) ? "#c9d6e6" : "#1a5fb0")).S("\" stroke-width=\"1\"/>").S("<circle cx=\"").N((PX_1573 - RX_1575)).S("\" cy=\"").N((yt_2616 + (TB_1577 / 2D))).S("\" r=\"").N((TB_1577 / 2D)).S("\" fill=\"").V(c_2612).S("\"/><circle cx=\"").N((PX_1573 + RX_1575)).S("\" cy=\"").N((yt_2616 + (TB_1577 / 2D))).S("\" r=\"").N((TB_1577 / 2D)).S("\" fill=\"").V(c_2612).S("\"/>").S("<path d=\"M").N(((PX_1573 - RX_1575) + 12D)).S(" ").N((yt_2616 + 5D)).S("A").N((RX_1575 - 12D)).S(" ").N(RY_1576).S(" 0 0 0 ").N(((PX_1573 + RX_1575) - 12D)).S(" ").N((yt_2616 + 5D)).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"2.6\" opacity=\"").N((SEqN(j_2614, 1D) ? 0.9 : 0.45)).S("\"/>");
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-0.75))), ((V)((-0.42))), ((V)((-0.1))), ((V)(0.22)), ((V)(0.55)), ((V)(0.85))), "forEach", ref _mc2544[324], Fn((V _arrowThis2626, int _argc2618, V u_2624, V i_2625, V _a2622, V _a2623, V[] _rest2619) => {
double x_2627 = 0;
double y_2628 = 0;
double sc_2629 = 0;
x_2627 = (PX_1573 + ((ToNum(u_2624) * RX_1575) * 0.92));
y_2628 = (((PY_1574 + 4D) + (TB_1577 * 1.5)) + ((RY_1576 * System.Math.Sqrt((1D - ((ToNum(u_2624) * ToNum(u_2624)) * 0.85)))) * 0.98));
sc_2629 = (1.25 * System.Math.Sqrt((1D - ((ToNum(u_2624) * ToNum(u_2624)) * 0.7))));
f_1598.S("<g transform=\"translate(").V(Call(r2_20, V.Undef, ((V)(x_2627)))).S(" ").V(Call(r2_20, V.Undef, ((V)(y_2628)))).S(") scale(").V(Call(r2_20, V.Undef, ((V)(sc_2629)))).S(")\">").S((NumTruthy((ToNum(i_2625) % 2D)) ? "<path d=\"M0 -3.6L1 -1.2L3.5 -1.1L1.5 0.6L2.2 3.1L0 1.7L-2.2 3.1L-1.5 0.6L-3.5 -1.1L-1 -1.2Z\" fill=\"#ffd23a\" stroke=\"#e8a81a\" stroke-width=\"0.3\"/>" : "<path d=\"M-4.2 0Q-1 -3 3 0Q-1 3 -4.2 0Z\" fill=\"#ff8a3a\"/><path d=\"M2.6 0L5.6 -2.2V2.2Z\" fill=\"#ff8a3a\"/><circle cx=\"-2.2\" cy=\"-0.5\" r=\"0.45\" fill=\"#1d2a3a\"/>")).S("</g>");
return default;
}, 2, "", true));
f_1598.S("<circle cx=\"").N((PX_1573 + (RX_1575 * 0.7))).S("\" cy=\"").N((((PY_1574 + 4D) + (TB_1577 * 0.5)) + (RY_1576 * 0.7))).S("\" r=\"2.6\" fill=\"#f6f9fc\" stroke=\"#9aa1ad\" stroke-width=\"0.8\"/>");
SetC(front_1596, "innerHTML", ((V)(f_1598.Str)), ref _ic2517[748]);
spots_1599 = Arr(Lit(ref _sh[80], _ln[80], ((V)(136D)), ((V)(342D)), ((V)((-1D))), ((V)(0D))), Lit(ref _sh[81], _ln[81], ((V)(650D)), ((V)(342D)), ((V)(1D)), ((V)(0D))), Lit(ref _sh[82], _ln[82], ((V)(506D)), ((V)((WY_1579 + 36D))), ((V)(1D)), ((V)(1D)), ((V)(1D))), Lit(ref _sh[83], _ln[83], ((V)(274D)), ((V)((WY_1579 + 36D))), ((V)((-1D))), ((V)(1D)), ((V)(2D))));
InvokeC(friends_657, "forEach", ref _mc2544[325], Fn((V _arrowThis2638, int _argc2630, V fr_2636, V i_2637, V _a2634, V _a2635, V[] _rest2631) => {
return Object_assign(fr_2636, GetK(spots_1599, i_2637), Lit(ref _sh[84], _ln[84], ((V)(128D)), ((V)(0D)), ((V)(double.PositiveInfinity)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}, 2, "", true));
InvokeC(friends_657, "forEach", ref _mc2544[331], Fn((V _arrowThis2646, int _argc2639, V fr_2645, V _a2642, V _a2643, V _a2644, V[] _rest2640) => {
MC[] _mc2648 = _mc;
IC[] _ic2647 = _ic;
InvokeC(GetC(fr_2645, "c", ref _ic2647[749]), "hide", ref _mc2648[326], (false ? V.True : V.False));
InvokeC(GetC(fr_2645, "c", ref _ic2647[752]), "yaw", ref _mc2648[327], ((V)((Truthy(GetC(fr_2645, "in", ref _ic2647[751])) ? 0D : (LtN(GetC(fr_2645, "side", ref _ic2647[750]), 0D) ? 22D : (-22D))))));
InvokeC(GetC(fr_2645, "c", ref _ic2647[756]), "set", ref _mc2648[328], GetC(fr_2645, "x", ref _ic2647[753]), GetC(fr_2645, "y", ref _ic2647[754]), GetC(fr_2645, "size", ref _ic2647[755]));
InvokeC(GetC(fr_2645, "c", ref _ic2647[757]), "depth", ref _mc2648[329], ((V)(0D)));
InvokeC(GetC(fr_2645, "c", ref _ic2647[758]), "play", ref _mc2648[330], ((V)("idle")));
return default;
}, 1, "", true));
InvokeC(me_652, "yaw", ref _mc2544[332], ((V)(0D)));
InvokeC(me_652, "rot", ref _mc2544[333], ((V)(0D)));
InvokeC(me_652, "depth", ref _mc2544[334], ((V)(0D)));
InvokeC(me_652, "hide", ref _mc2544[335], (false ? V.True : V.False));
InvokeC(me_652, "play", ref _mc2544[336], ((V)("idle")));
InvokeC(GetI(rings_1595, 1), "setAttribute", ref _mc2544[337], ((V)("opacity")), ((V)(0.85)));
InvokeC(GetI(rings_1595, 2), "setAttribute", ref _mc2544[338], ((V)("opacity")), ((V)(0.85)));
vr_1600 = Round(ToNum(v_1570));
LV_1601 = ((vr_1600 >= 100D) ? 2D : ((vr_1600 >= 80D) ? 1D : 0D));
BIG_1602 = ((vr_1600 >= 90D) ? V.True : V.False);
PLAY_1603 = 1300D;
T0p_1604 = tNow_656;
noticeAt_1605 = Add(T0p_1604, ((V)(PLAY_1603)));
fallAt_1606 = Add(noticeAt_1605, GetIdx(Arr(((V)(800D)), ((V)(1100D)), ((V)(1400D))), LV_1601));
hitAt_1607 = Add(fallAt_1606, ((V)(560D)));
fx_1608 = Lit(ref _sh[85], _ln[85], Arr(), Arr(), Arr(), Arr());
pre_1609 = Call(preScene_1693, V.Undef, ((V)(LV_1601)));
BIGs_1610 = (Truthy(BIG_1602) ? Call(bigScene_1694, V.Undef) : V.Null);
hit_1611 = (false ? V.True : V.False);
WO_1612 = ((V)("#1a5fb0"));
WB_1613 = ((V)("#46aef0"));
WL_1614 = ((V)("#a6e3ff"));
km_1615 = Min(ToNum(k_1569), 1.1);
HSTOP_1616 = (0.06 + (0.06 * km_1615));
H1_1617 = (26D + (130D * km_1615));
R1_1618 = (30D + (92D * Min(ToNum(k_1569), 1.05)));
H2_1619 = (LtN(k_1569, 0.2) ? 0D : (40D + (215D * Min(ToNum(k_1569), 1.15))));
WC_1620 = (20D + (34D * km_1615));
CV_1621 = ((Round(ToNum(v_1570)) >= 90D) ? 1D : 0D);
LENS_1622 = (((CV_1621 <= 0D) && (Round(ToNum(v_1570)) >= 80D)) ? V.True : V.False);
T2_1623 = 0.16;
HOLD_1624 = (((T2_1623 + 0.42) + 0.16) + ((CV_1621 >= 1D) ? (0.78 + (0.08 * km_1615)) : ((CV_1621 > 0D) ? 0.25 : 0D)));
T3_1625 = (HOLD_1624 + ((CV_1621 >= 1D) ? 0.22 : 0.3));
POP_1626 = (((H2_1619 > 0D) ? (T3_1625 + 0.52) : 0.45) + HSTOP_1616);
Rq_1627 = Call(rnd_37, V.Undef, ((V)(7D)));
ringL_1628 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1591);
backG_1629 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1591);
colG_1630 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1591);
frontG_1631 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, splG_1591);
dropG_1632 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
foam_1633 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)("#ffffff")), WL_1614, ((V)(1.5)), ((V)(0D))), ringL_1628);
foamPatch_1634 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], ((V)(LX_1580)), ((V)((WY_1579 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("#ffffff")), ((V)(0D))), ringL_1628);
{
JsStrBuf d_2649 = null;
d_2649 = JsStrBuf.Local("");
{
double i_2650 = 0;
i_2650 = 0D;
while (true) {
if (!((i_2650 < 16D))) break;
double a_2652 = 0;
double r_2653 = 0;
a_2652 = ((i_2650 / 16D) * ToNum(TAU_22));
r_2653 = (NumTruthy((i_2650 % 2D)) ? 0.62 : 1D);
d_2649.S((NumTruthy(i_2650) ? "L" : "M")).V(Call(r2_20, V.Undef, ((V)(((FdLibm.Cos(a_2652) * r_2653) * 100D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((FdLibm.Sin(a_2652) * r_2653) * 26D)))));
i_2650++;
}
}
InvokeC(foam_1633, "setAttribute", ref _mc2544[339], ((V)("d")), ((V)(string.Concat(d_2649.Str, "Z"))));
}
srings_1635 = InvokeC(Arr(((V)(0D)), ((V)(0.32)), ((V)(1D))), "map", ref _mc2544[340], Fn((V _arrowThis2661, int _argc2654, V d0_2660, V _a2657, V _a2658, V _a2659, V[] _rest2655) => {
return Lit(ref _sh[89], _ln[89], d0_2660, Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[88], _ln[88], ((V)(LX_1580)), ((V)((WY_1579 + 2D))), ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)(0D))), ringL_1628));
}, 1, "", true));
minis_1636 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[759]), V.Undef, ((V)(12D)))).V, "map", ref _mc2544[341], Fn((V _arrowThis2668, int _argc2662, V _a2664, V _a2665, V _a2666, V _a2667, V[] _rest2663) => {
return Lit(ref _sh[91], _ln[91], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[90], _ln[90], ((V)(1D)), ((V)(1D)), ((V)("none")), ((V)("#ffffff")), ((V)(2D)), ((V)(0D))), ringL_1628), ((V)((-9D))));
}, 0, "", true));
splats_1637 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[760]), V.Undef, ((V)(12D)))).V, "map", ref _mc2544[342], Fn((V _arrowThis2675, int _argc2669, V _a2671, V _a2672, V _a2673, V _a2674, V[] _rest2670) => {
return Lit(ref _sh[93], _ln[93], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[92], _ln[92], ((V)(1D)), ((V)(1D)), WL_1614, WB_1613, ((V)(1.2)), ((V)(0D))), ringL_1628), ((V)((-9D))));
}, 0, "", true));
drops_1638 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[762]), V.Undef, ((V)(Round((30D + (110D * km_1615))))))).V, "map", ref _mc2544[343], Fn((V _arrowThis2682, int _argc2676, V _a2678, V _a2679, V _a2680, V _a2681, V[] _rest2677) => {
IC[] _ic2684 = _ic;
V g_2683 = default;
g_2683 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[94], _ln[94], ((V)("display:none"))), dropG_1632);
SetC(g_2683, "innerHTML", ((V)(JsStrBuf.Begin().S("<circle r=\"5\" fill=\"").V(WB_1613).S("\" stroke=\"").V(WO_1612).S("\" stroke-width=\"1.5\"/><circle r=\"1.6\" cx=\"-1.6\" cy=\"-1.6\" fill=\"#ffffff\"/>").End())), ref _ic2684[761]);
return Lit(ref _sh[95], _ln[95], g_2683, ((V)(0D)));
return default;
}, 0, "", true));
spawn_1639 = Fn((V _arrowThis2698, int _argc2685, V x_2691, V y_2692, V vx_2693, V vy_2694, V[] _rest2686) => {
MC[] _mc2710 = _mc;
IC[] _ic2711 = _ic;
V q_2699 = default;
V h_2700 = default;
V r_2695 = default;
V ly_2696 = default;
V ns_2697 = default;
r_2695 = (_argc2685 > 4 ? _rest2686[0] : V.Undef);
ly_2696 = (_argc2685 > 5 ? _rest2686[1] : V.Undef);
ns_2697 = (_argc2685 > 6 ? _rest2686[2] : V.Undef);
q_2699 = InvokeC(drops_1638, "find", ref _mc2710[344], Fn((V _arrowThis2708, int _argc2701, V d_2707, V _a2704, V _a2705, V _a2706, V[] _rest2702) => {
IC[] _ic2709 = _ic;
return (!(Truthy(GetC(d_2707, "on", ref _ic2709[763]))) ? V.True : V.False);
}, 1, "", true));
if (!(Truthy(q_2699))) {
return default;
}
Object_assign(q_2699, Lit(ref _sh[96], _ln[96], ((V)(1D)), x_2691, y_2692, vx_2693, vy_2694, ly_2696, ns_2697));
SetC(GetC(GetC(q_2699, "g", ref _ic2711[764]), "style", ref _ic2711[765]), "display", ((V)("")), ref _ic2711[766]);
InvokeC(GetC(GetC(q_2699, "g", ref _ic2711[767]), "firstChild", ref _ic2711[768]), "setAttribute", ref _mc2710[345], ((V)("r")), Call(r2_20, V.Undef, r_2695));
h_2700 = GetC(GetC(q_2699, "g", ref _ic2711[769]), "lastChild", ref _ic2711[770]);
InvokeC(h_2700, "setAttribute", ref _mc2710[346], ((V)("r")), Call(r2_20, V.Undef, ((V)((ToNum(r_2695) * 0.32)))));
InvokeC(h_2700, "setAttribute", ref _mc2710[347], ((V)("cx")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2695)) * 0.35)))));
InvokeC(h_2700, "setAttribute", ref _mc2710[348], ((V)("cy")), Call(r2_20, V.Undef, ((V)(((-ToNum(r_2695)) * 0.35)))));
return default;
}, 7, "", true);
inPool_1640 = Fn((V _arrowThis2720, int _argc2712, V x_2718, V y_2719, V _a2716, V _a2717, V[] _rest2713) => {
return (((System.Math.Abs((ToNum(x_2718) - PX_1573)) < ((RX_1575 - IR_1578) - 8D)) && LtN(y_2719, (WY_1579 + 28D))) ? V.True : V.False);
}, 2, "", true);
su_1641 = ((V)(0D));
land_1642 = Fn((V _arrowThis2729, int _argc2721, V x_2727, V y_2728, V _a2725, V _a2726, V[] _rest2722) => {
MC[] _mc2741 = _mc;
V L2_2730 = default;
V q_2731 = default;
L2_2730 = (Truthy(Call(inPool_1640, V.Undef, x_2727, y_2728)) ? minis_1636 : splats_1637);
q_2731 = (InvokeC(L2_2730, "find", ref _mc2741[349], Fn((V _arrowThis2739, int _argc2732, V o_2738, V _a2735, V _a2736, V _a2737, V[] _rest2733) => {
IC[] _ic2740 = _ic;
return (((ToNum(su_1641) - ToNum(GetC(o_2738, "t0", ref _ic2740[771]))) > 0.9) ? V.True : V.False);
}, 1, "", true)) is var _t2742 && Truthy(_t2742) ? _t2742 : GetI(L2_2730, 0));
Object_assign(q_2731, Lit(ref _sh[97], _ln[97], su_1641, x_2727, y_2728));
return default;
}, 2, "", true);
crowns_1643 = InvokeC(Arr(Lit(ref _sh[102], _ln[102], ((V)(0D)), ((V)((H1_1617 * ((CV_1621 >= 1D) ? 0.7 : 1D)))), ((V)(R1_1618)), ((V)(11D)), ((V)(0D)), ((V)(1D))), Lit(ref _sh[103], _ln[103], ((V)(T3_1625)), ((V)((H1_1617 * 0.45))), ((V)((R1_1618 * 0.72))), ((V)(8D)), ((V)(0D)), ((H2_1619 > 0D) ? V.True : V.False), ((V)(1.4)))), "map", ref _mc2544[350], Fn((V _arrowThis2750, int _argc2743, V c_2749, V _a2746, V _a2747, V _a2748, V[] _rest2744) => {
return Object_assign(c_2749, Lit(ref _sh[101], _ln[101], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], WL_1614, WO_1612, ((V)(2.2)), ((V)("round"))), backG_1629), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], WB_1613, WO_1612, ((V)(2.2)), ((V)("round"))), frontG_1631), Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], ((V)("none")), ((V)("#ffffff")), ((V)(2.6)), ((V)("round")), ((V)("round")), ((V)(0.9))), frontG_1631)));
}, 1, "", true));
colE_1645 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], WB_1613, WO_1612, ((V)(2.4)), ((V)("round"))), colG_1630);
colC_1646 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], WL_1614), colG_1630);
colH_1647 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.9))), colG_1630);
headOut_1648 = 0D;
colD_1649 = Fn((V _arrowThis2762, int _argc2751, V h_2757, V wb_2758, V wn_2759, V rh_2760, V[] _rest2752) => {
V yc_2763 = default;
V yn_2764 = default;
V X_2765 = default;
V Y_2766 = default;
V dx_2761 = default;
dx_2761 = (_argc2751 > 4 ? _rest2752[0] : V.Undef);
rh_2760 = ((V)(Min(ToNum(rh_2760), (ToNum(h_2757) / 2.6))));
yc_2763 = Add(((V)((-ToNum(h_2757)))), rh_2760);
yn_2764 = Add(yc_2763, ((V)((ToNum(rh_2760) * 0.7))));
X_2765 = Fn((V _arrowThis2774, int _argc2767, V x_2773, V _a2770, V _a2771, V _a2772, V[] _rest2768) => {
return Call(r2_20, V.Undef, Add(Add(((V)(LX_1580)), dx_2761), x_2773));
}, 1, "", true);
Y_2766 = Fn((V _arrowThis2782, int _argc2775, V y_2781, V _a2778, V _a2779, V _a2780, V[] _rest2776) => {
return Call(r2_20, V.Undef, Add(((V)(WY_1579)), y_2781));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(X_2765, V.Undef, ((V)((-ToNum(wb_2758)))))).S(" ").V(Call(Y_2766, V.Undef, ((V)(0D)))).S("C").V(Call(X_2765, V.Undef, ((V)(((-ToNum(wb_2758)) * 0.55))))).S(" ").V(Call(Y_2766, V.Undef, ((V)(((-ToNum(h_2757)) * 0.15))))).S(" ").V(Call(X_2765, V.Undef, ((V)((-ToNum(wn_2759)))))).S(" ").V(Call(Y_2766, V.Undef, ((V)(((-ToNum(h_2757)) * 0.42))))).S(" ").V(Call(X_2765, V.Undef, ((V)((-ToNum(wn_2759)))))).S(" ").V(Call(Y_2766, V.Undef, yn_2764)).S("C").V(Call(X_2765, V.Undef, ((V)((-ToNum(wn_2759)))))).S(" ").V(Call(Y_2766, V.Undef, ((V)((ToNum(yn_2764) - (ToNum(rh_2760) * 0.3)))))).S(" ").V(Call(X_2765, V.Undef, ((V)((-ToNum(rh_2760)))))).S(" ").V(Call(Y_2766, V.Undef, Add(yc_2763, ((V)((ToNum(rh_2760) * 0.3)))))).S(" ").V(Call(X_2765, V.Undef, ((V)((-ToNum(rh_2760)))))).S(" ").V(Call(Y_2766, V.Undef, yc_2763)).S("A").V(Call(r2_20, V.Undef, rh_2760)).S(" ").V(Call(r2_20, V.Undef, rh_2760)).S(" 0 0 1 ").V(Call(X_2765, V.Undef, rh_2760)).S(" ").V(Call(Y_2766, V.Undef, yc_2763)).S("C").V(Call(X_2765, V.Undef, rh_2760)).S(" ").V(Call(Y_2766, V.Undef, Add(yc_2763, ((V)((ToNum(rh_2760) * 0.3)))))).S(" ").V(Call(X_2765, V.Undef, wn_2759)).S(" ").V(Call(Y_2766, V.Undef, ((V)((ToNum(yn_2764) - (ToNum(rh_2760) * 0.3)))))).S(" ").V(Call(X_2765, V.Undef, wn_2759)).S(" ").V(Call(Y_2766, V.Undef, yn_2764)).S("C").V(Call(X_2765, V.Undef, wn_2759)).S(" ").V(Call(Y_2766, V.Undef, ((V)(((-ToNum(h_2757)) * 0.42))))).S(" ").V(Call(X_2765, V.Undef, ((V)((ToNum(wb_2758) * 0.55))))).S(" ").V(Call(Y_2766, V.Undef, ((V)(((-ToNum(h_2757)) * 0.15))))).S(" ").V(Call(X_2765, V.Undef, wb_2758)).S(" ").V(Call(Y_2766, V.Undef, ((V)(0D)))).S("Z").End()));
return default;
}, 5, "", true);
bow_1651 = (GeN(k_1569, 0.88) ? Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[107], _ln[107], ((V)(0D))), scB_602) : V.Null);
if (Truthy(bow_1651)) {
SetC(bow_1651, "innerHTML", InvokeC(InvokeC(Arr(((V)("#ff8a8a")), ((V)("#ffc46a")), ((V)("#fff07a")), ((V)("#8fe07a")), ((V)("#7ac8ff")), ((V)("#b49cff"))), "map", ref _mc2544[351], Fn((V _arrowThis2791, int _argc2783, V c_2789, V i_2790, V _a2787, V _a2788, V[] _rest2784) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((LX_1580 - 300D) + (ToNum(i_2790) * 9D))).S(" ").N((WY_1579 - 10D)).S("A").N((300D - (ToNum(i_2790) * 9D))).S(" ").N((210D - (ToNum(i_2790) * 7D))).S(" 0 0 1 ").N(((LX_1580 + 300D) - (ToNum(i_2790) * 9D))).S(" ").N((WY_1579 - 10D)).S("\" fill=\"none\" stroke=\"").V(c_2789).S("\" stroke-width=\"9\" stroke-opacity=\"0.55\"/>").End()));
}, 2, "", true)), "join", ref _mc2544[352], ((V)(""))), ref _ic2517[772]);
}
if (Truthy(bow_1651)) {
InvokeC(scB_602, "insertBefore", ref _mc2544[353], bow_1651, water_1584);
}
if (GeN(k_1569, 0.4)) {
InvokeC(InvokeC(Arr(((V)((-0.78))), ((V)((-0.45))), ((V)(0.08)), ((V)(0.36)), ((V)((-0.15))), ((V)(0.62)), ((V)(0.84))), "slice", ref _mc2544[355], ((V)(0D)), ((V)((GtN(k_1569, 0.7) ? 7D : 4D)))), "forEach", ref _mc2544[356], Fn((V _arrowThis2800, int _argc2792, V u_2798, V i_2799, V _a2796, V _a2797, V[] _rest2793) => {
MC[] _mc2814 = _mc;
IC[] _ic2813 = _ic;
double x_2801 = 0;
double y0_2802 = 0;
V e_2803 = default;
V pd_2804 = default;
x_2801 = (PX_1573 + (ToNum(u_2798) * RX_1575));
y0_2802 = ((PY_1574 + 4D) + ((RY_1576 * System.Math.Sqrt((1D - (ToNum(u_2798) * ToNum(u_2798))))) * 0.95));
e_2803 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(Fn((V _arrowThis2812, int _argc2805, V hw_2811, V _a2808, V _a2809, V _a2810, V[] _rest2806) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, ((V)((x_2801 - ToNum(hw_2811)))))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2802)))).S("Q").V(Call(r2_20, V.Undef, ((V)(((x_2801 - ToNum(hw_2811)) - 3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2802 + 22D))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((x_2801 - ToNum(hw_2811)) + 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2802 + 40D))), hw_2811))).S("Q").V(Call(r2_20, V.Undef, ((V)(x_2801)))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2802 + 50D))), hw_2811))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(((V)(x_2801)), hw_2811)) - 2D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)((y0_2802 + 40D))), hw_2811))).S("Q").V(Call(r2_20, V.Undef, Add(Add(((V)(x_2801)), hw_2811), ((V)(3D))))).S(" ").V(Call(r2_20, V.Undef, ((V)((y0_2802 + 22D))))).S(" ").V(Call(r2_20, V.Undef, Add(((V)(x_2801)), hw_2811))).S(" ").V(Call(r2_20, V.Undef, ((V)(y0_2802)))).S("Z").End()));
}, 1, "", true), V.Undef, ((V)((5D + ((ToNum(i_2799) * 5D) % 7D))))), ((V)("#a6e3ff")), ((V)("#46aef0")), ((V)(1.8)), ((V)(0D)), ((V)("scale(1 0.01)")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)(x_2801)))).S("px ").V(Call(r2_20, V.Undef, ((V)(y0_2802)))).S("px").End()))), spillG_1597);
pd_2804 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[109], _ln[109], Call(r2_20, V.Undef, ((V)(x_2801))), Call(r2_20, V.Undef, ((V)((y0_2802 + 50D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.7))), spillG_1597);
PushC(GetC(fx_1608, "spills", ref _ic2813[773]), ref _mc2814[354], Lit(ref _sh[110], _ln[110], e_2803, pd_2804, ((V)((0.12 + (ToNum(i_2799) * 0.07))))));
return default;
}, 2, "", true));
}
InvokeC(friends_657, "forEach", ref _mc2544[358], Fn((V _arrowThis2822, int _argc2815, V fr_2821, V _a2818, V _a2819, V _a2820, V[] _rest2816) => {
MC[] _mc2824 = _mc;
IC[] _ic2823 = _ic;
SetC(fr_2821, "pud", Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[111], _ln[111], GetC(fr_2821, "x", ref _ic2823[774]), (Truthy(GetC(fr_2821, "in", ref _ic2823[776])) ? ((V)((-99D))) : Add(GetC(fr_2821, "y", ref _ic2823[775]), ((V)(2D)))), ((V)(1D)), ((V)(1D)), ((V)("#8fd6ff")), ((V)(0.75)))), ref _ic2823[777]);
InvokeC(scB_602, "insertBefore", ref _mc2824[357], GetC(fr_2821, "pud", ref _ic2823[778]), water_1584);
SetC(fr_2821, "slap", Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("M-30 10C-40 -30 -20 -70 0 -76C20 -70 40 -30 30 10C14 -2 -14 -2 -30 10Z")), ((V)("#a6e3ff")), ((V)("#1a5fb0")), ((V)(2.2)), ((V)(0D)), ((V)(JsStrBuf.Begin().S("translate(").V(GetC(fr_2821, "x", ref _ic2823[779])).S(" ").N((ToNum(GetC(fr_2821, "y", ref _ic2823[780])) - 40D)).S(")").End()))), scF_610), ref _ic2823[781]);
return default;
}, 1, "", true));
U0_1653 = 0.04;
F0_1654 = ((CV_1621 >= 1D) ? 0.72 : 0.66);
F1_1655 = (F0_1654 + ((CV_1621 >= 1D) ? 0.26 : 0.24));
CR0_1656 = U0_1653;
CR1_1657 = F1_1655;
CBR_1658 = (F0_1654 - 0.12);
CH_1659 = (CR1_1657 + ((CV_1621 >= 1D) ? (0.12 + (0.08 * km_1615)) : 0.1));
CD_1660 = (CH_1659 + ((CV_1621 >= 1D) ? 0.55 : 0.5));
CTOP_1661 = (-30D);
cvId_1662 = ((V)(JsStrBuf.Begin().S("ygpCv").N(System.Math.Floor((ToNum(Call(Rq_1627, V.Undef)) * 1000000D))).End()));
cvG_1663 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[113], _ln[113], ((V)("display:none"))), scF_610);
lensG_1664 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, scF_610);
SetC(cvG_1663, "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"").V(cvId_1662).S("g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#62c6f8\"/><stop offset=\"0.55\" stop-color=\"#3a9cec\"/><stop offset=\"1\" stop-color=\"#2479d6\"/></linearGradient><clipPath id=\"").V(cvId_1662).S("c\"><path/></clipPath></defs>").End())), ref _ic2517[782]);
cvClip_1665 = InvokeC(cvG_1663, "querySelector", ref _mc2544[359], ((V)("clipPath path")));
cvBody_1666 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1662).S("g)").End()))), cvG_1663);
cvIn_1667 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[115], _ln[115], ((V)(JsStrBuf.Begin().S("url(#").V(cvId_1662).S("c)").End()))), cvG_1663);
cvLight_1668 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#a6e3ff")), ((V)(0.35))), cvIn_1667);
cvFoam_1669 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), ((V)("#ffffff")), ((V)(9D)), ((V)("round")), ((V)("round"))), cvG_1663);
cvEdge_1670 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), WO_1612, ((V)(3D)), ((V)("round"))), cvG_1663);
cvRim_1671 = Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), ((V)("#ffffff")), ((V)(5D)), ((V)("round")), ((V)("round")), ((V)(0.7))), cvIn_1667);
caus_1672 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[783]), V.Undef, ((V)(((CV_1621 > 0D) ? 7D : 0D))))).V, "map", ref _mc2544[360], Fn((V _arrowThis2831, int _argc2825, V _a2827, V _a2828, V _a2829, V _a2830, V[] _rest2826) => {
return Lit(ref _sh[121], _ln[121], Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[120], _ln[120], Call(r2_20, V.Undef, ((V)((40D + (ToNum(Call(Rq_1627, V.Undef)) * 70D))))), Call(r2_20, V.Undef, ((V)((12D + (ToNum(Call(Rq_1627, V.Undef)) * 18D))))), ((V)("#a6e3ff")), ((V)(0.3))), cvIn_1667), ((V)((ToNum(Call(Rq_1627, V.Undef)) * ToNum(W_585)))), ((V)((30D + (ToNum(Call(Rq_1627, V.Undef)) * (ToNum(H_586) - 60D))))), ((V)(((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 70D))));
}, 0, "", true));
bubs_1673 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[784]), V.Undef, ((V)(((CV_1621 > 0D) ? 16D : 0D))))).V, "map", ref _mc2544[361], Fn((V _arrowThis2838, int _argc2832, V _a2834, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
return Lit(ref _sh[123], _ln[123], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[122], _ln[122], Call(r2_20, V.Undef, ((V)((2.5 + (ToNum(Call(Rq_1627, V.Undef)) * 6D))))), ((V)("#ffffff")), ((V)(0.25)), ((V)("#ffffff")), ((V)(1.6))), cvIn_1667), ((V)((ToNum(Call(Rq_1627, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * (0.3 + (ToNum(Call(Rq_1627, V.Undef)) * 0.9))))), ((V)((-(70D + (ToNum(Call(Rq_1627, V.Undef)) * 150D))))), ((V)((ToNum(Call(Rq_1627, V.Undef)) * 6D))));
}, 0, "", true));
strk_1674 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[785]), V.Undef, ((V)(((CV_1621 > 0D) ? 6D : 0D))))).V, "map", ref _mc2544[362], Fn((V _arrowThis2845, int _argc2839, V _a2841, V _a2842, V _a2843, V _a2844, V[] _rest2840) => {
return Lit(ref _sh[125], _ln[125], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("none")), ((V)("#ffffff")), ((V)(3D)), ((V)("round")), ((V)(0.45))), cvIn_1667), ((V)((ToNum(Call(Rq_1627, V.Undef)) * ToNum(W_585)))), ((V)((ToNum(H_586) * ToNum(Call(Rq_1627, V.Undef))))), ((V)((40D + (ToNum(Call(Rq_1627, V.Undef)) * 70D)))));
}, 0, "", true));
nB_1675 = 7D;
blg_1676 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[786]), V.Undef, ((V)(nB_1675)))).V, "map", ref _mc2544[363], Fn((V _arrowThis2854, int _argc2846, V __2852, V i_2853, V _a2850, V _a2851, V[] _rest2847) => {
return Lit(ref _sh[126], _ln[126], ((V)((ToNum(Add(Add(i_2853, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 0.3))))) / nB_1675))), ((V)(((0.56 + (ToNum(Call(Rq_1627, V.Undef)) * 0.12)) / nB_1675))), ((V)((28D + (ToNum(Call(Rq_1627, V.Undef)) * 22D)))));
}, 2, "", true));
fng_1677 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[787]), V.Undef, ((V)(3D)))).V, "map", ref _mc2544[364], Fn((V _arrowThis2864, int _argc2855, V __2861, V i_2862, V a_2863, V _a2860, V[] _rest2856) => {
return Lit(ref _sh[127], _ln[127], ((V)((ToNum(Add(Add(i_2862, ((V)(0.3))), ((V)((ToNum(Call(Rq_1627, V.Undef)) * 0.4))))) / ToNum(GetLen(a_2863))))), ((V)((11D + (ToNum(Call(Rq_1627, V.Undef)) * 5D)))), ((V)((62D + (ToNum(Call(Rq_1627, V.Undef)) * 30D)))));
}, 3, "", true));
hmp_1678 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[788]), V.Undef, ((V)(9D)))).V, "map", ref _mc2544[365], Fn((V _arrowThis2873, int _argc2865, V __2871, V i_2872, V _a2869, V _a2870, V[] _rest2866) => {
return Lit(ref _sh[128], _ln[128], ((V)((ToNum(Add(Add(i_2872, ((V)(0.5))), ((V)(((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 0.3))))) / 9D))), ((V)(((0.56 + (ToNum(Call(Rq_1627, V.Undef)) * 0.1)) / 9D))), ((V)((9D + (ToNum(Call(Rq_1627, V.Undef)) * 9D)))));
}, 2, "", true));
fdr_1679 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[790]), V.Undef, ((V)(((CV_1621 >= 1D) ? 14D : ((CV_1621 > 0D) ? 7D : 0D)))))).V, "map", ref _mc2544[367], Fn((V _arrowThis2880, int _argc2874, V _a2876, V _a2877, V _a2878, V _a2879, V[] _rest2875) => {
MC[] _mc2883 = _mc;
IC[] _ic2884 = _ic;
V g_2881 = default;
double r_2882 = 0;
g_2881 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[129], _ln[129], ((V)("display:none"))), cvG_1663);
r_2882 = (5D + (ToNum(Call(Rq_1627, V.Undef)) * 9D));
InvokeC(cvG_1663, "insertBefore", ref _mc2883[366], g_2881, cvBody_1666);
SetC(g_2881, "innerHTML", ((V)(JsStrBuf.Begin().S("<ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2882)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2882 * 1.25))))).S("\" fill=\"").V(WB_1613).S("\" stroke=\"").V(WO_1612).S("\" stroke-width=\"2\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2882 * 0.3))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2882) * 0.35))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2882) * 0.4))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2884[789]);
return Lit(ref _sh[130], _ln[130], g_2881, ((V)(((CV_1621 >= 1D) ? (20D + (ToNum(Call(Rq_1627, V.Undef)) * (ToNum(W_585) - 40D))) : (PX_1573 + (((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 0.6) * ToNum(W_585)))))), ((V)(((F0_1654 - 0.14) + (ToNum(Call(Rq_1627, V.Undef)) * 0.14)))), ((V)((700D + (ToNum(Call(Rq_1627, V.Undef)) * 300D)))), ((V)(0D)));
return default;
}, 0, "", true));
cspr_1680 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[791]), V.Undef, ((V)(((CV_1621 >= 1D) ? 26D : ((CV_1621 > 0D) ? 12D : 0D)))))).V, "map", ref _mc2544[368], Fn((V _arrowThis2891, int _argc2885, V _a2887, V _a2888, V _a2889, V _a2890, V[] _rest2886) => {
return Lit(ref _sh[132], _ln[132], Call(S_17, V.Undef, ((V)("circle")), Lit(ref _sh[131], _ln[131], Call(r2_20, V.Undef, ((V)((3D + (ToNum(Call(Rq_1627, V.Undef)) * 6D))))), ((V)((-99D))), WB_1613, WO_1612, ((V)(2D))), cvG_1663), ((V)(0D)));
}, 0, "", true));
nL_1681 = ((CV_1621 >= 1D) ? Round((6D + (4D * km_1615))) : ((CV_1621 > 0D) ? 4D : (Truthy(LENS_1622) ? 11D : 0D)));
eTop_1682 = Fn((V _arrowThis2899, int _argc2892, V y0_2898, V _a2895, V _a2896, V _a2897, V[] _rest2893) => {
return ((V)((CH_1659 + (System.Math.Sqrt(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(y0_2898) - CTOP_1661) / (ToNum(Add(H_586, ((V)(110D)))) - CTOP_1661)))), ((V)(0D)), ((V)(1D))))) * (CD_1660 - CH_1659)))));
}, 1, "", true);
lens_1683 = InvokeC(new ArrBuilder().Spread(Call(GV("Array", ref _ic2517[794]), V.Undef, ((V)(nL_1681)))).V, "map", ref _mc2544[369], Fn((V _arrowThis2908, int _argc2900, V __2906, V i_2907, V _a2904, V _a2905, V[] _rest2901) => {
IC[] _ic2912 = _ic;
double r_2909 = 0;
V g_2910 = default;
double y0_2911 = 0;
r_2909 = (Truthy(LENS_1622) ? (15D + (ToNum(Call(Rq_1627, V.Undef)) * 17D)) : (11D + (ToNum(Call(Rq_1627, V.Undef)) * 12D)));
g_2910 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[133], _ln[133], ((V)(0D))), lensG_1664);
y0_2911 = ((CV_1621 >= 1D) ? (16D + (ToNum(Call(Rq_1627, V.Undef)) * (ToNum(H_586) - 66D))) : ((CV_1621 > 0D) ? ((ToNum(H_586) * 0.22) + ((ToNum(Call(Rq_1627, V.Undef)) * ToNum(H_586)) * 0.5)) : ((ToNum(H_586) * 0.1) + (ToNum(Call(Rq_1627, V.Undef)) * ((ToNum(H_586) * 0.8) - 50D)))));
SetC(g_2910, "innerHTML", ((V)(JsStrBuf.Begin().S("<path stroke=\"#e6f6ff\" stroke-opacity=\"0.5\" stroke-linecap=\"round\" fill=\"none\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.7))))).S("\"/><ellipse rx=\"").V(Call(r2_20, V.Undef, ((V)(r_2909)))).S("\" ry=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 1.08))))).S("\" fill=\"#bfe8ff\" fill-opacity=\"0.35\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.1))))).S("A").V(Call(r2_20, V.Undef, ((V)(r_2909)))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2909 * 1.08))))).S(" 0 0 0 ").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.86))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.1))))).S("\" fill=\"none\" stroke=\"#2a86e6\" stroke-opacity=\"0.55\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.26))))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.62))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.2))))).S("A").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.66))))).S(" ").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.7))))).S(" 0 0 1 ").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.05))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.72))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.22))))).S("\" stroke-linecap=\"round\"/><circle r=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.12))))).S("\" cx=\"").V(Call(r2_20, V.Undef, ((V)((r_2909 * 0.3))))).S("\" cy=\"").V(Call(r2_20, V.Undef, ((V)(((-r_2909) * 0.5))))).S("\" fill=\"#ffffff\"/>").End())), ref _ic2912[792]);
return Lit(ref _sh[134], _ln[134], g_2910, GetC(g_2910, "firstChild", ref _ic2912[793]), ((V)(r_2909)), ((V)((((CV_1621 > 0D) && (CV_1621 < 1D)) ? (PX_1573 + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 420D)) : (30D + (ToNum(Call(Rq_1627, V.Undef)) * (ToNum(W_585) - 60D)))))), ((V)(y0_2911)), ((CV_1621 >= 1D) ? Call(eTop_1682, V.Undef, ((V)(y0_2911))) : ((V)(((CV_1621 > 0D) ? ((CH_1659 + 0.06) + (ToNum(Call(Rq_1627, V.Undef)) * 0.2)) : (0.34 + (ToNum(Call(Rq_1627, V.Undef)) * 0.32)))))), ((V)((8D + (ToNum(Call(Rq_1627, V.Undef)) * 14D)))), ((V)((40D + (ToNum(Call(Rq_1627, V.Undef)) * 110D)))), ((V)((ToNum(Call(Rq_1627, V.Undef)) * 6D))), ((V)((1D + (ToNum(Call(Rq_1627, V.Undef)) * 0.8)))));
return default;
}, 2, "", true));
cvSfx_1684 = 0D;
cvHit_1685 = 0D;
cvB_1686 = Lit(ref _sh[135], _ln[135], ((V)(PX_1573)), ((V)(WY_1579)), ((V)(150D)), ((V)(WY_1579)));
shakeOff_1690 = Fn((V _arrowThis2922, int _argc2913, V fr_2919, V q_2920, V E_2921, V _a2918, V[] _rest2914) => {
IC[] _ic2925 = _ic;
double s_2923 = 0;
double dec_2924 = 0;
s_2923 = (ToNum(q_2920) / 0.55);
dec_2924 = (1D - s_2923);
SetC(E_2921, "spin", Add((GetC(E_2921, "spin", ref _ic2925[795]) is var _t2926 && Truthy(_t2926) ? _t2926 : ((V)(0D))), ((V)(((34D * FdLibm.Sin(((ToNum(q_2920) * ToNum(TAU_22)) * 6.5))) * dec_2924)))), ref _ic2925[796]);
SetC(E_2921, "sq", Add((GetC(E_2921, "sq", ref _ic2925[797]) is var _t2927 && Truthy(_t2927) ? _t2927 : ((V)(0D))), ((V)(((0.07 * FdLibm.Sin(((ToNum(q_2920) * ToNum(TAU_22)) * 13D))) * dec_2924)))), ref _ic2925[798]);
SetC(E_2921, "earL", ((V)((30D * FdLibm.Sin(((ToNum(q_2920) * ToNum(TAU_22)) * 6.5))))), ref _ic2925[799]);
SetC(E_2921, "earR", ((V)((-ToNum(GetC(E_2921, "earL", ref _ic2925[800]))))), ref _ic2925[801]);
SetC(E_2921, "close", ((V)(1D)), ref _ic2925[802]);
SetC(E_2921, "open", ((V)(0.3)), ref _ic2925[803]);
SetC(fr_2919, "flT", ((V)((ToNum((GetC(fr_2919, "flT", ref _ic2925[804]) is var _t2928 && Truthy(_t2928) ? _t2928 : ((V)(0D)))) - (1D / 60D)))), ref _ic2925[805]);
if ((LeN(GetC(fr_2919, "flT", ref _ic2925[806]), 0D) && (s_2923 < 0.85))) {
double dir_2929 = 0;
SetC(fr_2919, "flT", ((V)(0.03)), ref _ic2925[807]);
dir_2929 = (LtN(Call(Rq_1627, V.Undef), 0.5) ? (-1D) : 1D);
Call(spawn_1639, V.Undef, Add(Add(GetC(fr_2919, "x", ref _ic2925[808]), (GetC(fr_2919, "dx", ref _ic2925[809]) is var _t2930 && Truthy(_t2930) ? _t2930 : ((V)(0D)))), ((V)((dir_2929 * 16D)))), ((V)(((Truthy(GetC(fr_2919, "in", ref _ic2925[811])) ? (WY_1579 - 24D) : (ToNum(GetC(fr_2919, "y", ref _ic2925[810])) - 44D)) + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 30D)))), ((V)((dir_2929 * (120D + (ToNum(Call(Rq_1627, V.Undef)) * 160D))))), ((V)((-(60D + (ToNum(Call(Rq_1627, V.Undef)) * 180D))))), ((V)((2.5 + (ToNum(Call(Rq_1627, V.Undef)) * 3D)))), (Truthy(GetC(fr_2919, "in", ref _ic2925[813])) ? ((V)((WY_1579 + 4D))) : Add(GetC(fr_2919, "y", ref _ic2925[812]), ((V)(4D)))));
}
return default;
}, 3, "", true);
laugh_1691 = Fn((V _arrowThis2941, int _argc2931, V fr_2937, V q_2938, V E_2939, V i_2940, V[] _rest2932) => {
IC[] _ic2944 = _ic;
double hp_2942 = 0;
double dn_2943 = 0;
hp_2942 = (Truthy(GetC(fr_2937, "in", ref _ic2944[814])) ? 0D : Max(0D, FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2938) * ToNum(TAU_22)) / 0.5))), i_2940)))));
dn_2943 = (Truthy(GetC(fr_2937, "in", ref _ic2944[815])) ? 0D : Max(0D, (-FdLibm.Sin(ToNum(Add(((V)(((ToNum(q_2938) * ToNum(TAU_22)) / 0.5))), i_2940))))));
Object_assign(E_2939, Lit(ref _sh[136], _ln[136], ((V)(1D)), ((V)(1D)), ((V)(1D)), ((V)(0.8)), ((V)(0.6)), ((V)((12D * hp_2942))), ((V)((((-0.12) * hp_2942) + (0.13 * dn_2943)))), ((V)((5D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2938) * 9D))), i_2940)))))), ((V)((150D + (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2938) * 14D))), i_2940))))))), ((V)((150D - (30D * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_2938) * 14D))), i_2940))))))), ((V)((ToNum(Call(cl_18, V.Undef, ((V)(((LX_1580 - ToNum(GetC(fr_2937, "x", ref _ic2944[816]))) / 260D))), ((V)((-1D))), ((V)(1D)))) * 0.6)))));
return default;
}, 4, "", true);
shakeG_1692 = Arr(scB_602, scF_610);
return NewObj(1).Put("update", Fn((V _self2945, int _argc2946, V dt_2952, V t_2953, V _a2950, V _a2951, V[] _rest2947) => {
MC[] _mc2956 = _mc;
IC[] _ic2962 = _ic;
double ts_2954 = 0;
V meY_2955 = default;
if (_self2945.IsNullish) _self2945 = GlobalV;
ts_2954 = ((ToNum(t_2953) - ToNum(T0p_1604)) / 1000D);
InvokeC(pre_1609, "update", ref _mc2956[370], t_2953, dt_2952, hit_1611);
if (Truthy(BIGs_1610)) {
InvokeC(BIGs_1610, "frame", ref _mc2956[371], t_2953, dt_2952);
}
if (!(Truthy(hit_1611))) {
V u_2957 = default;
V y_2958 = default;
u_2957 = Call(cl_18, V.Undef, ((V)(((ToNum(t_2953) - ToNum(fallAt_1606)) / (ToNum(hitAt_1607) - ToNum(fallAt_1606))))), ((V)(0D)), ((V)(1D)));
y_2958 = Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1579 + 48D))), ((V)((ToNum(u_2957) * ToNum(u_2957)))));
InvokeC(me_652, "set", ref _mc2956[372], ((V)(LX_1580)), y_2958, ((V)(128D)));
InvokeC(me_652, "rot", ref _mc2956[373], ((V)((4D * FdLibm.Sin((ts_2954 * 9D))))), ((V)(50D)), ((V)(62D)));
InvokeC(me_652, "pose", ref _mc2956[374], NewObj(6).Spread(Call(HUP_661, V.Undef, ((V)(ts_2954)))).Put("open", ((V)(0.9))).Put("wide", ((V)(((vr_1600 >= 80D) ? 0.8 : 0D)))).Put("hap", ((V)(((vr_1600 >= 80D) ? 0D : 1D)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((ts_2954 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((ts_2954 * 19D))))))).V);
InvokeC(me_652, "hide", ref _mc2956[375], (Lt(t_2953, fallAt_1606) ? V.True : V.False));
if (Ge(t_2953, hitAt_1607)) {
hit_1611 = (true ? V.True : V.False);
InvokeC(pre_1609, "commit", ref _mc2956[376]);
Call(boom_1695, V.Undef, t_2953);
if (Truthy(BIGs_1610)) {
InvokeC(BIGs_1610, "afterBoom", ref _mc2956[377]);
}
}
} else {
double u_2959 = 0;
u_2959 = ((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D);
InvokeC(me_652, "rot", ref _mc2956[378], ((V)(0D)));
InvokeC(GetI(rings_1595, 0), "setAttribute", ref _mc2956[379], ((V)("opacity")), ((V)(((u_2959 < POP_1626) ? 0D : 0.85))));
if ((u_2959 < HSTOP_1616)) {
InvokeC(me_652, "hide", ref _mc2956[380], (false ? V.True : V.False));
InvokeC(me_652, "set", ref _mc2956[381], ((V)(LX_1580)), ((V)((WY_1579 + 30D))), ((V)(128D)));
InvokeC(me_652, "pose", ref _mc2956[382], Lit(ref _sh[137], _ln[137], ((V)(1D)), ((V)(0.22)), ((V)(12D)), ((V)(12D)), ((V)(0.8)), ((V)(1D))));
} else {
if ((u_2959 < POP_1626)) {
InvokeC(me_652, "hide", ref _mc2956[383], (true ? V.True : V.False));
} else {
double q_2960 = 0;
V E_2961 = default;
q_2960 = (u_2959 - POP_1626);
E_2961 = Lit(ref _sh[138], _ln[138], ((V)(1D)), ((V)(1D)));
InvokeC(me_652, "hide", ref _mc2956[384], (false ? V.True : V.False));
InvokeC(me_652, "set", ref _mc2956[385], ((V)(LX_1580)), ((V)((((WY_1579 + 36D) + (FdLibm.Sin((u_2959 * 3D)) * 2D)) + ((q_2960 < 0.22) ? ((0.22 - q_2960) * 60D) : 0D)))), ((V)(128D)));
if ((q_2960 < 0.22)) {
Object_assign(E_2961, Lit(ref _sh[139], _ln[139], ((V)((-0.22))), ((V)(1D)), ((V)(0.9)), ((V)(0.6)), ((V)(160D)), ((V)(160D))));
} else {
if ((q_2960 < 0.34)) {
Object_assign(E_2961, Lit(ref _sh[140], _ln[140], ((V)(((0.2 * (0.34 - q_2960)) / 0.12))), ((V)(0.8))));
} else {
if ((q_2960 < 0.89)) {
Call(shakeOff_1690, V.Undef, (GetC(me_652, "fr", ref _ic2962[817]) is var _t2963 && Truthy(_t2963) ? _t2963 : SetC(me_652, "fr", Lit(ref _sh[141], _ln[141], ((V)(LX_1580)), ((V)(1D))), ref _ic2962[818])), ((V)((q_2960 - 0.34))), E_2961);
} else {
Call(laugh_1691, V.Undef, Lit(ref _sh[142], _ln[142], ((V)((LX_1580 - 1D))), ((V)(1D))), ((V)((q_2960 - 0.89))), E_2961, ((V)(0D)));
}
}
}
InvokeC(me_652, "pose", ref _mc2956[386], E_2961);
}
}
}
if (Truthy(hit_1611)) {
double u_2964 = 0;
V wy_2965 = default;
V sh_2966 = default;
double sx_2967 = 0;
double sy_2968 = 0;
u_2964 = ((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D);
Call(splashUpd_1652, V.Undef, ((V)(u_2964)), dt_2952);
InvokeC(GetC(fx_1608, "sheets", ref _ic2962[822]), "forEach", ref _mc2956[389], Fn((V _arrowThis2976, int _argc2969, V q_2975, V _a2972, V _a2973, V _a2974, V[] _rest2970) => {
MC[] _mc2980 = _mc;
IC[] _ic2979 = _ic;
V w_2977 = default;
V fade_2978 = default;
w_2977 = Call(cl_18, V.Undef, ((V)(((u_2964 - 0.05) / 0.32))), ((V)(0D)), ((V)(1D)));
fade_2978 = Call(cl_18, V.Undef, ((V)((1D - ((u_2964 - 0.45) / 0.4)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2975, "e", ref _ic2979[820]), "setAttribute", ref _mc2980[387], ((V)("stroke-dasharray")), ((V)(JsStrBuf.Begin().V(Call(r2_20, V.Undef, ((V)((ToNum(GetC(q_2975, "len", ref _ic2979[819])) * ToNum(w_2977)))))).S(" 999").End())));
InvokeC(GetC(q_2975, "e", ref _ic2979[821]), "setAttribute", ref _mc2980[388], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2978))))));
return default;
}, 1, "", true));
InvokeC(GetC(fx_1608, "spills", ref _ic2962[828]), "forEach", ref _mc2956[394], Fn((V _arrowThis2988, int _argc2981, V q_2987, V _a2984, V _a2985, V _a2986, V[] _rest2982) => {
MC[] _mc2992 = _mc;
IC[] _ic2991 = _ic;
V w_2989 = default;
V fade_2990 = default;
w_2989 = Call(cl_18, V.Undef, ((V)(((u_2964 - ToNum(GetC(q_2987, "dl", ref _ic2991[823]))) / 0.35))), ((V)(0D)), ((V)(1D)));
fade_2990 = Call(cl_18, V.Undef, ((V)((1D - ((u_2964 - 1.6) / 0.8)))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(q_2987, "e", ref _ic2991[824]), "setAttribute", ref _mc2992[390], ((V)("transform")), ((V)(JsStrBuf.Begin().S("scale(1 ").V(Call(r2_20, V.Undef, ((V)(Max(0.01, ToNum(w_2989)))))).S(")").End())));
InvokeC(GetC(q_2987, "e", ref _ic2991[825]), "setAttribute", ref _mc2992[391], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.85 * ToNum(fade_2990))))));
InvokeC(GetC(q_2987, "pd", ref _ic2991[826]), "setAttribute", ref _mc2992[392], ((V)("rx")), Call(r2_20, V.Undef, ((V)((4D + ((26D * ToNum(w_2989)) * ToNum(Add(((V)(0.5)), k_1569))))))));
InvokeC(GetC(q_2987, "pd", ref _ic2991[827]), "setAttribute", ref _mc2992[393], ((V)("ry")), Call(r2_20, V.Undef, ((V)((1D + ((5D * ToNum(w_2989)) * ToNum(Add(((V)(0.5)), k_1569))))))));
return default;
}, 1, "", true));
if (GtN(k_1569, 0.45)) {
V fw_2993 = default;
double fe_2994 = 0;
fw_2993 = Call(cl_18, V.Undef, ((V)(((u_2964 - 0.15) / 0.9))), ((V)(0D)), ((V)(1D)));
fe_2994 = (1D - Pow((1D - ToNum(fw_2993)), 3D));
InvokeC(flood_1589, "setAttribute", ref _mc2956[395], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((RX_1575 + 10D) + ((120D + (320D * (ToNum(k_1569) - 0.45))) * fe_2994))))));
InvokeC(flood_1589, "setAttribute", ref _mc2956[396], ((V)("ry")), Call(r2_20, V.Undef, ((V)(((RY_1576 * 0.8) + ((14D + (40D * (ToNum(k_1569) - 0.45))) * fe_2994))))));
InvokeC(flood_1589, "setAttribute", ref _mc2956[397], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * Min(1D, (ToNum(fw_2993) * 4D))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - ((u_2964 - 2.4) / 1D)))), ((V)(0D)), ((V)(1D)))))))));
}
if (((GtN(k_1569, 0.5) && (u_2964 > 0.55)) && (u_2964 < 2.2))) {
SetC(st_662, "rainT", ((V)((ToNum((GetC(st_662, "rainT", ref _ic2962[829]) is var _t2995 && Truthy(_t2995) ? _t2995 : ((V)(0D)))) - ToNum(dt_2952)))), ref _ic2962[830]);
if (LeN(GetC(st_662, "rainT", ref _ic2962[831]), 0D)) {
SetC(st_662, "rainT", ((V)(0.03)), ref _ic2962[832]);
Invoke(ctx_582, "burst", ((V)((ToNum(InvokeC(GV("Math", ref _ic2962[833]), "random", ref _mc2956[398])) * ToNum(W_585)))), ((V)((-10D))), ((V)("drop")), ((V)(Round((1D + (3D * ToNum(k_1569)))))), Lit(ref _sh[143], _ln[143], ((V)(80D)), ((V)((System.Math.PI / 2D))), ((V)(0.3)), ((V)(1.4)), ((V)(600D)), Add(((V)(1.2)), k_1569)));
}
}
wy_2965 = ((V)(JsStrBuf.Begin().S("translate(0 ").V(Call(r2_20, V.Undef, ((V)(((((FdLibm.Sin((u_2964 * 12D)) * ToNum(k_1569)) * 5D) * FdLibm.Exp(((-u_2964) * 1.6))) + ((Max(0D, (ToNum(k_1569) - 0.5)) * 22D) * ToNum(Call(cl_18, V.Undef, ((V)((u_2964 / 0.5))), ((V)(0D)), ((V)(1D)))))))))).S(")").End()));
InvokeC(water_1584, "setAttribute", ref _mc2956[399], ((V)("transform")), wy_2965);
InvokeC(waterF_1593, "setAttribute", ref _mc2956[400], ((V)("transform")), wy_2965);
InvokeC(Arr(duckG_1587, ballG_1588), "forEach", ref _mc2956[402], Fn((V _arrowThis3004, int _argc2996, V g_3002, V i_3003, V _a3000, V _a3001, V[] _rest2997) => {
MC[] _mc3007 = _mc;
double bx_3005 = 0;
double by_3006 = 0;
bx_3005 = ((((Truthy(i_3003) ? 1D : (-1D)) * 18D) * ToNum(k_1569)) * Min(1D, (u_2964 * 3D)));
by_3006 = (((-Max(0D, FdLibm.Sin((Min(1D, (u_2964 * 2.2)) * System.Math.PI)))) * (20D + (70D * ToNum(k_1569)))) * (GtN(k_1569, 0.4) ? 1D : 0.3));
InvokeC(g_3002, "setAttribute", ref _mc3007[401], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((Truthy(i_3003) ? (PX_1573 + 122D) : (PX_1573 - 112D)) + bx_3005))))).S(" ").V(Call(r2_20, V.Undef, ((V)(((WY_1579 + 2D) + by_3006))))).S(") rotate(").V(Call(r2_20, V.Undef, ((V)((by_3006 * (Truthy(i_3003) ? 2D : (-2D))))))).S(")").End())));
return default;
}, 2, "", true));
sh_2966 = Add(((u_2964 < HSTOP_1616) ? GetC(st_662, "shake", ref _ic2962[834]) : ((V)((ToNum(GetC(st_662, "shake", ref _ic2962[835])) * FdLibm.Exp(((-(u_2964 - HSTOP_1616)) * 5D)))))), ((V)((((CV_1621 > 0D) && ((u_2964 - HSTOP_1616) > CR1_1657)) ? (((CV_1621 >= 1D) ? 9D : 5D) * FdLibm.Exp(((-((u_2964 - HSTOP_1616) - CR1_1657)) * 8D))) : 0D))));
sx_2967 = ((ToNum(InvokeC(GV("Math", ref _ic2962[836]), "random", ref _mc2956[403])) - 0.5) * ToNum(sh_2966));
sy_2968 = ((ToNum(InvokeC(GV("Math", ref _ic2962[837]), "random", ref _mc2956[404])) - 0.5) * ToNum(sh_2966));
InvokeC(shakeG_1692, "forEach", ref _mc2956[406], Fn((V _arrowThis3015, int _argc3008, V g_3014, V _a3011, V _a3012, V _a3013, V[] _rest3009) => {
MC[] _mc3016 = _mc;
return InvokeC(g_3014, "setAttribute", ref _mc3016[405], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(sx_2967)))).S(" ").V(Call(r2_20, V.Undef, ((V)(sy_2968)))).S(")").End())));
}, 1, "", true));
SetC(GetC(GetC(ctx_582, "crl", ref _ic2962[838]), "style", ref _ic2962[839]), "transform", ((V)((GtN(sh_2966, 0.05) ? JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, ((V)(((sx_2967 / ToNum(W_585)) * 100D))))).S("%,").V(Call(r2_20, V.Undef, ((V)(((sy_2968 / ToNum(H_586)) * 100D))))).S("%)").End() : ""))), ref _ic2962[840]);
}
meY_2955 = (!(Truthy(hit_1611)) ? Call(lerp_19, V.Undef, ((V)((-100D))), ((V)((WY_1579 + 48D))), ((V)(Pow(ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(t_2953) - ToNum(fallAt_1606)) / (ToNum(hitAt_1607) - ToNum(fallAt_1606))))), ((V)(0D)), ((V)(1D)))), 2D)))) : ((V)(WY_1579)));
InvokeC(friends_657, "forEach", ref _mc2956[419], Fn((V _arrowThis3025, int _argc3017, V fr_3023, V i_3024, V _a3021, V _a3022, V[] _rest3018) => {
MC[] _mc3054 = _mc;
IC[] _ic3036 = _ic;
V c_3026 = default;
V sd_3027 = default;
double ph_3028 = 0;
V wetK_3029 = default;
V E_3030 = default;
V dx_3031 = default;
V dy_3032 = default;
V rot_3033 = default;
double u_3034 = 0;
double qh_3035 = 0;
c_3026 = GetC(fr_3023, "c", ref _ic3036[841]);
sd_3027 = GetC(fr_3023, "side", ref _ic3036[842]);
ph_3028 = (ToNum(i_3024) * 1.7);
wetK_3029 = (GetC(fr_3023, "in", ref _ic3036[843]) is var _t3037 && Truthy(_t3037) ? _t3037 : (GeN(k_1569, 0.3) ? V.True : V.False));
E_3030 = V.Undef;
dx_3031 = ((V)(0D));
dy_3032 = ((V)(0D));
rot_3033 = ((V)(0D));
u_3034 = (Truthy((hit_1611 is var _t3038 && !Truthy(_t3038) ? _t3038 : (IsFiniteV(GetC(fr_3023, "hitAt", ref _ic3036[845])) ? V.True : V.False))) ? ((ToNum(t_2953) - ToNum(GetC(fr_3023, "hitAt", ref _ic3036[844]))) / 1000D) : (-1D));
qh_3035 = (Truthy(hit_1611) ? ((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D) : (-1D));
if (((!(Truthy(hit_1611)) || (u_3034 < 0D)) || !(Truthy(GetC(fr_3023, "wetOn", ref _ic3036[846]))))) {
if (Truthy((hit_1611 is var _t3039 && !Truthy(_t3039) ? _t3039 : (!(Truthy(wetK_3029)) ? V.True : V.False)))) {
Call(laugh_1691, V.Undef, fr_3023, ((V)(qh_3035)), (E_3030 = NewObj(0).V), i_3024);
if ((qh_3035 < POP_1626)) {
Object_assign(E_3030, Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0.9)), ((V)((-0.2))), Call(cl_18, V.Undef, ((V)(((LX_1580 - ToNum(GetC(fr_3023, "x", ref _ic3036[847]))) / 260D))), ((V)((-1D))), ((V)(1D)))));
}
} else {
V brace_3040 = default;
double hp_3041 = 0;
V lu_3042 = default;
brace_3040 = (Truthy(wetK_3029) ? Call(cl_18, V.Undef, ((V)(((Truthy(hit_1611) ? (((CV_1621 >= 1D) && !(Truthy(GetC(fr_3023, "in", ref _ic3036[849])))) ? ((((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D) - HSTOP_1616) - CBR_1658) : (0.3 + ((ToNum(t_2953) - ToNum(GetC(fr_3023, "hitAt", ref _ic3036[848]))) / 1000D))) : (((CV_1621 >= 1D) && !(Truthy(GetC(fr_3023, "in", ref _ic3036[850])))) ? (-1D) : (((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D) + 0.2))) / 0.15))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
hp_3041 = Max(0D, FdLibm.Sin(((ts_2954 * 10D) + ph_3028)));
lu_3042 = (Truthy(((hit_1611 is var _t3043 && !Truthy(_t3043) ? _t3043 : ((CV_1621 > 0D) ? V.True : V.False)) is var _t3044 && !Truthy(_t3044) ? _t3044 : (!(Truthy(GetC(fr_3023, "in", ref _ic3036[851]))) ? V.True : V.False))) ? Call(cl_18, V.Undef, ((V)((((((ToNum(t_2953) - ToNum(hitAt_1607)) / 1000D) - HSTOP_1616) - 0.04) / 0.12))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
E_3030 = Lit(ref _sh[145], _ln[145], Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((LX_1580 - ToNum(GetC(fr_3023, "x", ref _ic3036[852]))) / 260D))), ((V)((-1D))), ((V)(1D))), Call(cl_18, V.Undef, ((V)(((PX_1573 - ToNum(GetC(fr_3023, "x", ref _ic3036[853]))) / 300D))), ((V)((-0.6))), ((V)(0.6))), lu_3042), ((V)((ToNum(Call(lerp_19, V.Undef, Call(cl_18, V.Undef, ((V)(((ToNum(meY_2955) - (ToNum(GetC(fr_3023, "y", ref _ic3036[854])) - 70D)) / 220D))), ((V)((-1D))), ((V)(0.3))), ((V)((-1D))), lu_3042)) * (1D - ToNum(brace_3040))))), ((V)(((1D - ToNum(brace_3040)) * (1D - ToNum(lu_3042))))), ((V)(((1D - ToNum(brace_3040)) * (1D - ToNum(lu_3042))))), ((V)((((0.6 + (0.4 * ToNum(lu_3042))) * (1D - ToNum(brace_3040))) + (0.35 * ToNum(brace_3040))))), ((V)((0.95 * ToNum(brace_3040)))), ((V)((Truthy(GetC(fr_3023, "in", ref _ic3036[855])) ? 1D : 0D))), ((V)((150D + (25D * FdLibm.Sin(((ts_2954 * 10D) + ph_3028)))))), ((V)((150D - (25D * FdLibm.Sin(((ts_2954 * 10D) + ph_3028)))))), ((V)((Truthy(GetC(fr_3023, "in", ref _ic3036[856])) ? 0D : (((9D * hp_3041) * (1D - ToNum(brace_3040))) * (1D - (0.7 * ToNum(lu_3042))))))), ((V)((((Truthy(GetC(fr_3023, "in", ref _ic3036[857])) ? (0.04 * FdLibm.Sin(((ts_2954 * 9D) + ph_3028))) : ((hp_3041 > 0.15) ? ((-0.08) * hp_3041) : ((0.12 * (0.15 - hp_3041)) / 0.15))) * (1D - ToNum(brace_3040))) + (0.2 * ToNum(brace_3040))))), ((V)((((Truthy(GetC(fr_3023, "in", ref _ic3036[858])) ? (6D * FdLibm.Sin(((ts_2954 * 7D) + ph_3028))) : 0D) * (1D - ToNum(brace_3040))) + ((9D * ToNum(sd_3027)) * ToNum(brace_3040))))));
}
} else {
if (Truthy(GetC(fr_3023, "in", ref _ic3036[859]))) {
E_3030 = Lit(ref _sh[146], _ln[146], ((V)(1D)), ((V)(1D)));
if (Truthy(GetC(fr_3023, "knock", ref _ic3036[860]))) {
double F_3045 = 0;
double Hf_3046 = 0;
F_3045 = (0.55 + (0.45 * Min(1D, ToNum(k_1569))));
Hf_3046 = (80D + (220D * ToNum(k_1569)));
if ((u_3034 < F_3045)) {
double a_3047 = 0;
a_3047 = (u_3034 / F_3045);
dy_3032 = ((V)(((((-Hf_3046) * 4D) * a_3047) * (1D - a_3047))));
rot_3033 = ((V)(((16D * ToNum(sd_3027)) * FdLibm.Sin((a_3047 * System.Math.PI)))));
Object_assign(E_3030, Lit(ref _sh[147], _ln[147], ((V)(((a_3047 < 0.5) ? ((-0.24) * (1D - (2D * a_3047))) : ((-0.14) * ((2D * a_3047) - 1D))))), ((V)(((720D * a_3047) * ToNum(sd_3027)))), ((V)(1D)), ((V)(0D)), ((V)((((a_3047 > 0.25) && (a_3047 < 0.75)) ? 1D : 0D))), ((V)((160D + (40D * FdLibm.Sin((u_3034 * 30D)))))), ((V)((160D - (40D * FdLibm.Sin((u_3034 * 30D)))))), ((V)(((a_3047 < 0.5) ? (-0.6) : 0.4)))));
} else {
double q_3048 = 0;
q_3048 = (u_3034 - F_3045);
if (!(Truthy(GetC(fr_3023, "dunk", ref _ic3036[861])))) {
SetC(fr_3023, "dunk", ((V)(1D)), ref _ic3036[862]);
Call(land_1642, V.Undef, GetC(fr_3023, "x", ref _ic3036[863]), ((V)((WY_1579 + 2D))));
Call(land_1642, V.Undef, ((V)((ToNum(GetC(fr_3023, "x", ref _ic3036[864])) - 20D))), ((V)((WY_1579 + 4D))));
{
double j_3049 = 0;
j_3049 = 0D;
while (true) {
if (!((j_3049 < 10D))) break;
double a2_3051 = 0;
double sp_3052 = 0;
a2_3051 = (((-System.Math.PI) / 2D) + ((ToNum(Call(Rq_1627, V.Undef)) - 0.5) * 2.2));
sp_3052 = (140D + (ToNum(Call(Rq_1627, V.Undef)) * 160D));
Call(spawn_1639, V.Undef, Add(GetC(fr_3023, "x", ref _ic3036[865]), ((V)((FdLibm.Cos(a2_3051) * 10D)))), ((V)((WY_1579 - 4D))), ((V)((FdLibm.Cos(a2_3051) * sp_3052))), ((V)((FdLibm.Sin(a2_3051) * sp_3052))), ((V)((2.5 + (ToNum(Call(Rq_1627, V.Undef)) * 3D)))), ((V)(((WY_1579 - 6D) + (ToNum(Call(Rq_1627, V.Undef)) * 20D)))));
j_3049++;
}
}
}
dy_3032 = ((V)(((q_3048 < 0.14) ? ((34D * q_3048) / 0.14) : (34D * Max(0D, (1D - ((q_3048 - 0.14) / 0.22)))))));
if ((q_3048 < 0.36)) {
Object_assign(E_3030, Lit(ref _sh[148], _ln[148], ((V)(((q_3048 < 0.14) ? 0.25 : (-0.22)))), ((V)(1D)), ((V)(0.6))));
} else {
if ((q_3048 < 0.5)) {
Object_assign(E_3030, Lit(ref _sh[149], _ln[149], ((V)(((0.15 * (0.5 - q_3048)) / 0.14))), ((V)(0.9))));
} else {
if ((q_3048 < 1.05)) {
Call(shakeOff_1690, V.Undef, fr_3023, ((V)((q_3048 - 0.5))), E_3030);
} else {
Call(laugh_1691, V.Undef, fr_3023, ((V)((q_3048 - 1.05))), E_3030, i_3024);
}
}
}
}
} else {
if ((u_3034 < 0.12)) {
Object_assign(E_3030, Lit(ref _sh[150], _ln[150], ((V)(0.28)), ((V)(1D)), ((V)(0.8)), ((V)((8D * ToNum(sd_3027))))));
} else {
if ((u_3034 < 0.6)) {
Object_assign(E_3030, Lit(ref _sh[151], _ln[151], ((V)((0.28 * Max(0D, (1D - ((u_3034 - 0.12) / 0.2)))))), ((V)(1D)), ((V)(0.5)), ((V)(((8D * ToNum(sd_3027)) * (1D - ((u_3034 - 0.12) / 0.48))))), ((V)((8D * FdLibm.Sin((u_3034 * 20D)))))));
} else {
if ((u_3034 < 1.15)) {
Call(shakeOff_1690, V.Undef, fr_3023, ((V)((u_3034 - 0.6))), E_3030);
} else {
Call(laugh_1691, V.Undef, fr_3023, ((V)((u_3034 - 1.15))), E_3030, i_3024);
}
}
}
}
InvokeC(GetK(rings_1595, (GetC(fr_3023, "ri", ref _ic3036[866]) is var _t3053 && Truthy(_t3053) ? _t3053 : ((V)(1D)))), "setAttribute", ref _mc3054[407], ((V)("opacity")), ((V)((LtN(dy_3032, (-12D)) ? 0D : 0.85))));
} else {
double pw_3055 = 0;
E_3030 = Lit(ref _sh[152], _ln[152], ((V)(Max(0D, (1D - (Max(0D, (u_3034 - 2D)) * 0.3))))));
if (Truthy(BIG_1602)) {
double D2_3056 = 0;
double GU_3057 = 0;
D2_3056 = (ToNum(sd_3027) * 34D);
GU_3057 = Max(1.2, (((CD_1660 - CR1_1657) + 0.06) + 0.45));
if ((u_3034 < 0.35)) {
double a_3058 = 0;
double e_3059 = 0;
a_3058 = (u_3034 / 0.35);
e_3059 = (1D - ((1D - a_3058) * (1D - a_3058)));
dx_3031 = ((V)((D2_3056 * e_3059)));
dy_3032 = ((V)(((-26D) * FdLibm.Sin((a_3058 * System.Math.PI)))));
rot_3033 = ((V)(((ToNum(sd_3027) * 86D) * e_3059)));
Object_assign(E_3030, Lit(ref _sh[153], _ln[153], ((V)(1D)), ((V)(1D)), ((V)(0D)), ((V)((170D + (25D * FdLibm.Sin((u_3034 * 40D)))))), ((V)((170D - (25D * FdLibm.Sin((u_3034 * 40D)))))), ((V)(5D)), ((V)(5D)), ((V)((-0.12)))));
} else {
if ((u_3034 < GU_3057)) {
double q_3060 = 0;
q_3060 = (u_3034 - 0.35);
dx_3031 = ((V)(D2_3056));
rot_3033 = ((V)((ToNum(sd_3027) * (86D + ((7D * FdLibm.Exp(((-q_3060) * 9D))) * FdLibm.Cos((q_3060 * 30D)))))));
Object_assign(E_3030, Lit(ref _sh[154], _ln[154], ((V)(((q_3060 < 0.45) ? 0.95 : (0.55 + (0.2 * FdLibm.Sin((q_3060 * 5D))))))), ((V)(0.3)), ((V)(0.6)), ((V)((105D + (8D * FdLibm.Sin((q_3060 * 4D)))))), ((V)(105D)), ((V)((2D * FdLibm.Sin((q_3060 * 3D))))), ((V)(0.05))));
} else {
if ((u_3034 < (GU_3057 + 0.35))) {
double a_3061 = 0;
double e_3062 = 0;
a_3061 = ((u_3034 - GU_3057) / 0.35);
e_3062 = ((a_3061 * a_3061) * (3D - (2D * a_3061)));
dx_3031 = ((V)(D2_3056));
rot_3033 = ((V)(((ToNum(sd_3027) * 86D) * (1D - e_3062))));
dy_3032 = ((V)(((-20D) * FdLibm.Sin((a_3061 * System.Math.PI)))));
Object_assign(E_3030, Lit(ref _sh[155], _ln[155], ((V)(0.5)), ((V)((120D + (50D * a_3061)))), ((V)((120D + (50D * a_3061)))), ((V)(((a_3061 < 0.5) ? (-0.1) : (0.12 * (1D - a_3061)))))));
} else {
if ((u_3034 < (GU_3057 + 0.9))) {
dx_3031 = ((V)(D2_3056));
Call(shakeOff_1690, V.Undef, fr_3023, ((V)(((u_3034 - GU_3057) - 0.35))), E_3030);
} else {
dx_3031 = ((V)(D2_3056));
Call(laugh_1691, V.Undef, fr_3023, ((V)(((u_3034 - GU_3057) - 0.9))), E_3030, i_3024);
if (!(Truthy(GetC(fr_3023, "said", ref _ic3036[867])))) {
SetC(fr_3023, "said", ((V)(1D)), ref _ic3036[868]);
InvokeC(BIGs_1610, "say", ref _mc3054[408], Add(GetC(fr_3023, "x", ref _ic3036[869]), ((V)(D2_3056))), ((V)((ToNum(GetC(fr_3023, "y", ref _ic3036[870])) - 150D))), ((V)((Truthy(i_3024) ? "Yay!" : "Again!"))));
}
}
}
}
}
} else {
if (Truthy(GetC(fr_3023, "knock", ref _ic3036[871]))) {
double F_3063 = 0;
double D2_3064 = 0;
F_3063 = 0.5;
D2_3064 = (ToNum(sd_3027) * (20D + (40D * ToNum(k_1569))));
if ((u_3034 < F_3063)) {
double a_3065 = 0;
a_3065 = (u_3034 / F_3063);
dx_3031 = ((V)((D2_3064 * (1D - ((1D - a_3065) * (1D - a_3065))))));
dy_3032 = ((V)(((((-(30D + (30D * ToNum(k_1569)))) * 4D) * a_3065) * (1D - a_3065))));
rot_3033 = ((V)(((ToNum(sd_3027) * 22D) * FdLibm.Sin((a_3065 * System.Math.PI)))));
Object_assign(E_3030, Lit(ref _sh[156], _ln[156], ((V)((-0.18))), ((V)(1D)), ((V)(0.3)), ((V)((170D + (30D * FdLibm.Sin((u_3034 * 35D)))))), ((V)((170D - (30D * FdLibm.Sin((u_3034 * 35D)))))), ((V)(((ToNum(sd_3027) * 260D) * a_3065))), ((V)((-0.3)))));
} else {
double q_3066 = 0;
q_3066 = (u_3034 - F_3063);
dx_3031 = ((V)(D2_3064));
if ((q_3066 < 0.45)) {
Object_assign(E_3030, Lit(ref _sh[157], _ln[157], ((V)(1D)), ((V)((((0.35 * FdLibm.Exp(((-q_3066) * 9D))) * FdLibm.Cos((q_3066 * 30D))) + 0.04))), ((V)(((ToNum(sd_3027) * 260D) * Max(0D, (1D - (q_3066 / 0.3)))))), ((V)((14D * FdLibm.Sin((q_3066 * 9D))))), ((V)(0.5)), ((V)(0.35))));
} else {
if ((q_3066 < 1D)) {
double g_3067 = 0;
g_3067 = (q_3066 - 0.45);
Object_assign(E_3030, ((g_3067 < 0.15) ? Lit(ref _sh[158], _ln[158], ((V)((1D - (g_3067 / 0.15)))), ((V)(0.2)), ((V)(0.7))) : ((g_3067 < 0.42) ? Lit(ref _sh[159], _ln[159], ((V)((20D * FdLibm.Sin((((g_3067 - 0.15) / 0.27) * System.Math.PI))))), ((V)((-0.1))), ((V)(1D)), ((V)(0.5))) : Lit(ref _sh[160], _ln[160], ((V)((0.18 * (1D - ((g_3067 - 0.42) / 0.13))))), ((V)(1D)), ((V)(0.4))))));
} else {
if ((q_3066 < 1.55)) {
Call(shakeOff_1690, V.Undef, fr_3023, ((V)((q_3066 - 1D))), E_3030);
} else {
Call(laugh_1691, V.Undef, fr_3023, ((V)((q_3066 - 1.55))), E_3030, i_3024);
}
}
}
}
} else {
double D2_3068 = 0;
D2_3068 = (ToNum(sd_3027) * (10D + (14D * ToNum(k_1569))));
if ((u_3034 < 0.1)) {
dx_3031 = ((V)((((D2_3068 * 0.4) * u_3034) / 0.1)));
Object_assign(E_3030, Lit(ref _sh[161], _ln[161], ((V)(0.3)), ((V)(1D)), ((V)(0.9)), ((V)((12D * ToNum(sd_3027))))));
} else {
if ((u_3034 < 0.6)) {
double a_3069 = 0;
a_3069 = ((u_3034 - 0.1) / 0.5);
dx_3031 = ((V)((D2_3068 * (0.4 + (0.6 * (1D - ((1D - a_3069) * (1D - a_3069))))))));
Object_assign(E_3030, Lit(ref _sh[162], _ln[162], ((V)((8D * FdLibm.Sin((Min(1D, (a_3069 * 1.6)) * System.Math.PI))))), ((V)(((a_3069 < 0.3) ? (-0.12) : (0.1 * (1D - a_3069))))), ((V)(1D)), ((V)(0.6)), ((V)(((12D * ToNum(sd_3027)) * (1D - a_3069)))), ((V)(160D)), ((V)(160D))));
} else {
if ((u_3034 < 1.15)) {
dx_3031 = ((V)(D2_3068));
Call(shakeOff_1690, V.Undef, fr_3023, ((V)((u_3034 - 0.6))), E_3030);
} else {
dx_3031 = ((V)(D2_3068));
Call(laugh_1691, V.Undef, fr_3023, ((V)((u_3034 - 1.15))), E_3030, i_3024);
}
}
}
}
}
pw_3055 = (ToNum(Call(cl_18, V.Undef, ((V)((u_3034 / 0.8))), ((V)(0D)), ((V)(1D)))) * (0.5 + (0.7 * ToNum(k_1569))));
InvokeC(GetC(fr_3023, "pud", ref _ic3036[872]), "setAttribute", ref _mc3054[409], ((V)("rx")), Call(r2_20, V.Undef, ((V)((8D + (34D * pw_3055))))));
InvokeC(GetC(fr_3023, "pud", ref _ic3036[873]), "setAttribute", ref _mc3054[410], ((V)("ry")), Call(r2_20, V.Undef, ((V)((2D + (6D * pw_3055))))));
InvokeC(GetC(fr_3023, "pud", ref _ic3036[875]), "setAttribute", ref _mc3054[411], ((V)("cx")), Call(r2_20, V.Undef, Add(GetC(fr_3023, "x", ref _ic3036[874]), ((V)((ToNum(dx_3031) * 0.5))))));
}
}
if (Truthy(((GetC(fr_3023, "wetOn", ref _ic3036[876]) is var _t3070 && !Truthy(_t3070) ? _t3070 : ((u_3034 >= 0D) ? V.True : V.False)) is var _t3071 && !Truthy(_t3071) ? _t3071 : ((CV_1621 < 1D) ? V.True : V.False)))) {
V w2_3072 = default;
w2_3072 = Call(cl_18, V.Undef, ((V)((u_3034 / 0.35))), ((V)(0D)), ((V)(1D)));
InvokeC(GetC(fr_3023, "slap", ref _ic3036[877]), "setAttribute", ref _mc3054[412], ((V)("opacity")), Call(r2_20, V.Undef, ((V)(((0.8 * (1D - ToNum(w2_3072))) * ((u_3034 < 0.35) ? 1D : 0D))))));
InvokeC(GetC(fr_3023, "slap", ref _ic3036[880]), "setAttribute", ref _mc3054[413], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(r2_20, V.Undef, Add(GetC(fr_3023, "x", ref _ic3036[878]), dx_3031))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(Add(GetC(fr_3023, "y", ref _ic3036[879]), dy_3032)) - 30D))))).S(") scale(").V(Call(r2_20, V.Undef, ((V)((0.6 + (0.8 * ToNum(w2_3072))))))).S(")").End())));
}
{
V PR_3073 = default;
PR_3073 = InvokeC(pre_1609, "friend", ref _mc3054[414], fr_3023, i_3024, t_2953, dt_2952);
if (Truthy(PR_3073)) {
V w_3074 = default;
V M_3075 = default;
w_3074 = GetC(PR_3073, "w", ref _ic3036[881]);
M_3075 = NewObj(0).V;
{
foreach (V _k3076 in ForInKeys(GetC(PR_3073, "E", ref _ic3036[882]))) {
V kk_3077 = default;
kk_3077 = _k3076;
SetK(M_3075, kk_3077, ((V)((ToNum(GetK(GetC(PR_3073, "E", ref _ic3036[883]), kk_3077)) * (1D - ToNum(w_3074))))));
}
}
{
foreach (V _k3078 in ForInKeys(E_3030)) {
V kk_3079 = default;
kk_3079 = _k3078;
SetK(M_3075, kk_3079, Add((GetK(M_3075, kk_3079) is var _t3080 && Truthy(_t3080) ? _t3080 : ((V)(0D))), ((V)((ToNum(GetK(E_3030, kk_3079)) * ToNum(w_3074))))));
}
}
E_3030 = M_3075;
dx_3031 = Call(lerp_19, V.Undef, GetC(PR_3073, "dx", ref _ic3036[884]), dx_3031, w_3074);
dy_3032 = Call(lerp_19, V.Undef, GetC(PR_3073, "dy", ref _ic3036[885]), dy_3032, w_3074);
rot_3033 = Call(lerp_19, V.Undef, GetC(PR_3073, "rot", ref _ic3036[886]), rot_3033, w_3074);
}
}
if (Truthy((BIGs_1610 is var _t3081 && !Truthy(_t3081) ? _t3081 : InvokeC(BIGs_1610, "own", ref _mc3054[415], fr_3023, t_2953)))) {
return default;
}
SetC(fr_3023, "dx", dx_3031, ref _ic3036[887]);
InvokeC(c_3026, "pose", ref _mc3054[416], E_3030);
InvokeC(c_3026, "rot", ref _mc3054[417], rot_3033, ((V)(50D)), ((V)(92D)));
InvokeC(c_3026, "set", ref _mc3054[418], Add(GetC(fr_3023, "x", ref _ic3036[888]), dx_3031), Add(GetC(fr_3023, "y", ref _ic3036[889]), dy_3032), GetC(fr_3023, "size", ref _ic3036[890]));
return default;
}, 2, "", true));
if (Truthy(((hit_1611 is var _t3082 && !Truthy(_t3082) ? _t3082 : (((ToNum(t_2953) - ToNum(hitAt_1607)) > Max(3300D, ((POP_1626 + ((CV_1621 >= 1D) ? 1.9 : 1.5)) * 1000D))) ? V.True : V.False)) is var _t3083 && !Truthy(_t3083) ? _t3083 : (!(Truthy(GetC(st_662, "done", ref _ic2962[891]))) ? V.True : V.False)))) {
SetC(st_662, "done", ((V)(1D)), ref _ic2962[892]);
InvokeC(ctx_582, "finish", ref _mc2956[420], Lit(ref _sh[163], _ln[163], ((V)(JsStrBuf.Begin().S("Hit the pool at ").N(Round(ToNum(v_1570))).S(" km/h \u00b7 top ").N(Round(ToNum(GetC(st_662, "top", ref _ic2962[893])))).S(" \u00b7 ").V(GetC(st_662, "boosts", ref _ic2962[894])).S(" boosts").End())), ((V)(700D))));
}
Call(hud__682, V.Undef, dt_2952, t_2953);
return default;
}, 2, "update", false)).V;
return default;
}, 0, "poolScene", false);
camera_680 = Fn((V _self3084, int _argc3085, V dt_3091, V t_3092, V _a3089, V _a3090, V[] _rest3086) => {
MC[] _mc3103 = _mc;
IC[] _ic3102 = _ic;
V fly_3093 = default;
V fk_3094 = default;
Tup ct_3095 = default;
double sx_3096 = 0;
double sy_3097 = 0;
Tup cam_3098 = default;
V zz_3099 = default;
V tr_3100 = default;
V gv_3101 = default;
if (_self3084.IsNullish) _self3084 = GlobalV;
fly_3093 = (SEqS(GetC(st_662, "phase", ref _ic3102[895]), "fly") ? V.True : V.False);
fk_3094 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_662, "v", ref _ic3102[896])) - VB_38) / 70D))), ((V)(0D)), ((V)(1D)));
SetC(st_662, "z", Call(lerp_19, V.Undef, GetC(st_662, "z", ref _ic3102[897]), ((V)(((Z0_655 * (1D - (0.1 * ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_662, "v", ref _ic3102[898])) - 40D) / 70D))), ((V)(0D)), ((V)(1D))))))) * (1D + (0.07 * ToNum(GetC(st_662, "punch", ref _ic3102[899]))))))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3091)) * 6D)))))), ref _ic3102[900]);
SetC(st_662, "lc", (Truthy(fly_3093) ? GetC(st_662, "lc", ref _ic3102[901]) : ((V)((0.6 * ToNum(GetC(st_662, "l", ref _ic3102[902])))))), ref _ic3102[903]);
if (!(Truthy(fly_3093))) {
SetC(st_662, "sc", GetC(st_662, "s", ref _ic3102[904]), ref _ic3102[905]);
} else {
SetC(st_662, "sc", Call(lerp_19, V.Undef, GetC(st_662, "sc", ref _ic3102[906]), ((V)((LEN_46 + 30D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3091)) * 3D)))))), ref _ic3102[907]);
}
ct_3095 = new Tup(Call(lerp_19, V.Undef, C0_653.Get(0), C1_654.Get(0), fk_3094), Call(lerp_19, V.Undef, C0_653.Get(1), C1_654.Get(1), fk_3094));
SetC(st_662, "cx", Call(lerp_19, V.Undef, GetC(st_662, "cx", ref _ic3102[908]), ct_3095.Get(0), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3091)) * 2.5)))))), ref _ic3102[909]);
SetC(st_662, "cy", Call(lerp_19, V.Undef, GetC(st_662, "cy", ref _ic3102[910]), ct_3095.Get(1), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3091)) * 2.5)))))), ref _ic3102[911]);
sx_3096 = 0D;
sy_3097 = 0D;
if (GtN(GetC(st_662, "shake", ref _ic3102[912]), 0.2)) {
sx_3096 = (((ToNum(InvokeC(GV("Math", ref _ic3102[913]), "random", ref _mc3103[421])) - 0.5) * 2D) * ToNum(GetC(st_662, "shake", ref _ic3102[914])));
sy_3097 = (((ToNum(InvokeC(GV("Math", ref _ic3102[915]), "random", ref _mc3103[422])) - 0.5) * 2D) * ToNum(GetC(st_662, "shake", ref _ic3102[916])));
OpSetC(st_662, "shake", 2, ((V)(FdLibm.Exp(((-ToNum(dt_3091)) * 7D)))), ref _ic3102[917]);
}
if (((SEqS(GetC(st_662, "phase", ref _ic3102[918]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3102[919]), "ramp")) && GtN(GetC(st_662, "v", ref _ic3102[920]), 62D))) {
double a_3104 = 0;
a_3104 = (((ToNum(GetC(st_662, "v", ref _ic3102[921])) - 62D) / 45D) * 1.4);
sx_3096 = (sx_3096 + ((ToNum(InvokeC(GV("Math", ref _ic3102[922]), "random", ref _mc3103[423])) - 0.5) * a_3104));
sy_3097 = (sy_3097 + ((ToNum(InvokeC(GV("Math", ref _ic3102[923]), "random", ref _mc3103[424])) - 0.5) * a_3104));
}
SetC(st_662, "hc", Call(lerp_19, V.Undef, (GetC(st_662, "hc", ref _ic3102[924]) is var _t3105 && Truthy(_t3105) ? _t3105 : ((V)(0D))), ((V)((SEqS(GetC(st_662, "phase", ref _ic3102[926]), "ride") ? (0.7 * ToNum(GetC(st_662, "ha", ref _ic3102[925]))) : 0D))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3091)) * 12D)))))), ref _ic3102[927]);
cam_3098 = CallT(Wp_29, V.Undef, GetC(st_662, "sc", ref _ic3102[928]), GetC(st_662, "lc", ref _ic3102[929]), Add(((V)((ToNum(Call(HS_61, V.Undef, GetC(st_662, "sc", ref _ic3102[930]))) - (0.15 * SH_49)))), GetC(st_662, "hc", ref _ic3102[931])));
SetC(st_662, "tx", ((V)((ToNum(Add(GetC(st_662, "cx", ref _ic3102[932]), ((V)(sx_3096)))) - (ToNum(GetC(st_662, "z", ref _ic3102[933])) * ToNum(cam_3098.Get(0)))))), ref _ic3102[934]);
SetC(st_662, "ty", ((V)((ToNum(Add(GetC(st_662, "cy", ref _ic3102[935]), ((V)(sy_3097)))) - (ToNum(GetC(st_662, "z", ref _ic3102[936])) * ToNum(cam_3098.Get(1)))))), ref _ic3102[937]);
zz_3099 = InvokeC(GetC(st_662, "z", ref _ic3102[938]), "toFixed", ref _mc3103[425], ((V)(5D)));
tr_3100 = ((V)(JsStrBuf.Begin().S("matrix(").V(zz_3099).S(" 0 0 ").V(zz_3099).S(" ").V(Call(r2_20, V.Undef, GetC(st_662, "tx", ref _ic3102[939]))).S(" ").V(Call(r2_20, V.Undef, GetC(st_662, "ty", ref _ic3102[940]))).S(")").End()));
InvokeC(wB_594, "setAttribute", ref _mc3103[426], ((V)("transform")), tr_3100);
InvokeC(wF_603, "setAttribute", ref _mc3103[427], ((V)("transform")), tr_3100);
InvokeC(wL_589, "setAttribute", ref _mc3103[428], ((V)("transform")), tr_3100);
gv_3101 = Call(r2_20, V.Undef, ((V)((1D - ToNum(Call(cl_18, V.Undef, ((V)(((ToNum(Call(HS_61, V.Undef, GetC(st_662, "sc", ref _ic3102[941]))) - 150D) / 260D))), ((V)(0D)), ((V)(1D))))))));
if (!SEq(gv_3101, GetC(st_662, "gv", ref _ic3102[942]))) {
SetC(st_662, "gv", gv_3101, ref _ic3102[943]);
SetC(GetC(skyR_593, "style", ref _ic3102[944]), "display", ((V)((GeN(gv_3101, 1D) ? "none" : ""))), ref _ic3102[945]);
InvokeC(skyR_593, "setAttribute", ref _mc3103[429], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((1D - ToNum(gv_3101))))));
SetC(GetC(wL_589, "style", ref _ic3102[946]), "display", ((V)((LeN(gv_3101, 0D) ? "none" : ""))), ref _ic3102[947]);
SetC(GetC(gLawnNear_608, "style", ref _ic3102[948]), "display", ((V)((LeN(gv_3101, 0D) ? "none" : ""))), ref _ic3102[949]);
InvokeC(gLawnNear_608, "setAttribute", ref _mc3103[430], ((V)("opacity")), gv_3101);
}
Call(ensure_636, V.Undef, GetC(st_662, "sc", ref _ic3102[950]), GetC(st_662, "z", ref _ic3102[951]));
Call(feed_644, V.Undef, GetC(st_662, "sc", ref _ic3102[952]), GetC(st_662, "z", ref _ic3102[953]));
return default;
}, 2, "camera", false);
place_681 = Fn((V _self3106, int _argc3107, V t_3113, V dt_3114, V _a3111, V _a3112, V[] _rest3108) => {
MC[] _mc3122 = _mc;
IC[] _ic3121 = _ic;
V gh_3115 = default;
V gp_3116 = default;
double air_3117 = 0;
V ride_3118 = default;
double bob_3119 = 0;
Tup p_3120 = default;
if (_self3106.IsNullish) _self3106 = GlobalV;
gh_3115 = (SEqS(GetC(st_662, "phase", ref _ic3121[957]), "fly") ? (LtN(GetC(st_662, "s", ref _ic3121[955]), LEN_46) ? Call(HS_61, V.Undef, GetC(st_662, "s", ref _ic3121[954])) : ((V)(0D))) : Call(HS_61, V.Undef, GetC(st_662, "s", ref _ic3121[956])));
gp_3116 = Call(Wp_29, V.Undef, GetC(st_662, "s", ref _ic3121[958]), GetC(st_662, "l", ref _ic3121[959]), gh_3115);
air_3117 = (ToNum(GetC(st_662, "h", ref _ic3121[960])) - ToNum(gh_3115));
InvokeC(meSh_613, "setAttribute", ref _mc3122[431], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").V(Call(P2_30, V.Undef, gp_3116)).S(") rotate(").V(GetC(EL_34, "rot", ref _ic3121[961])).S(")").End())));
InvokeC(meSh_613, "setAttribute", ref _mc3122[432], ((V)("opacity")), Call(r2_20, V.Undef, ((V)((0.22 * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3117 / 220D)))), ((V)(0.2)), ((V)(1D)))))))));
InvokeC(meSh_613, "setAttribute", ref _mc3122[433], ((V)("rx")), Call(r2_20, V.Undef, ((V)(((20D * ToNum(GetC(EL_34, "kx", ref _ic3121[962]))) * ToNum(Call(cl_18, V.Undef, ((V)((1D - (air_3117 / 300D)))), ((V)(0.5)), ((V)(1D)))))))));
riderD_615 = Add(CallT(Wp_29, V.Undef, GetC(st_662, "s", ref _ic3121[963]), GetC(st_662, "l", ref _ic3121[964]), ((V)(0D))).Get(1), ((V)(1D)));
{
foreach (V _k3123 in new JsIter(stands_614)) {
V o_3124 = default;
o_3124 = _k3123;
V fr_3125 = default;
fr_3125 = (Gt(GetC(o_3124, "d", ref _ic3121[965]), riderD_615) ? V.True : V.False);
if (!SEq(fr_3125, GetC(o_3124, "fr", ref _ic3121[966]))) {
Call(sortIn_616, V.Undef, o_3124, fr_3125);
}
}
}
ride_3118 = ((SEqS(GetC(st_662, "phase", ref _ic3121[967]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3121[968]), "ramp")) ? V.True : V.False);
bob_3119 = (Truthy((ride_3118 is var _t3126 && !Truthy(_t3126) ? _t3126 : (LeN(GetC(st_662, "ha", ref _ic3121[970]), 0.5) ? V.True : V.False))) ? ((FdLibm.Sin((ToNum(t_3113) / 34D)) * 0.9) * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_662, "v", ref _ic3121[969])) / 70D))), ((V)(0D)), ((V)(1.6))))) : 0D);
p_3120 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic3121[971]), GetC(st_662, "l", ref _ic3121[972]), GetC(st_662, "h", ref _ic3121[973]));
InvokeC(me_652, "set", ref _mc3122[434], p_3120.Get(0), Add(p_3120.Get(1), ((V)(((5D + bob_3119) * ToNum(GetC(st_662, "z", ref _ic3121[974])))))), ((V)((K_53 * ToNum(GetC(st_662, "z", ref _ic3121[975]))))));
InvokeC(me_652, "rot", ref _mc3122[435], (SEqS(GetC(st_662, "phase", ref _ic3121[983]), "fly") ? Call(cl_18, V.Undef, ((V)(((-ToNum(GetC(st_662, "vh", ref _ic3121[976]))) / 18D))), ((V)((-20D))), ((V)(24D))) : ((V)((SEqS(GetC(st_662, "phase", ref _ic3121[982]), "ramp") ? (((-(ToNum(Call(HS_61, V.Undef, GetC(st_662, "s", ref _ic3121[977]))) - SH_49)) / RH_48) * 16D) : (((SEqS(GetC(st_662, "phase", ref _ic3121[979]), "ride") && GtN(GetC(st_662, "s", ref _ic3121[980]), SD0_55)) && LtN(GetC(st_662, "s", ref _ic3121[981]), DS1_60)) ? (7D * FdLibm.Sin(((System.Math.PI * (ToNum(GetC(st_662, "s", ref _ic3121[978])) - SD0_55)) / (DS1_60 - SD0_55)))) : 0D))))), ((V)(50D)), ((V)(((SEqS(GetC(st_662, "phase", ref _ic3121[984]), "fly") && GeN(GetC(st_662, "lipV", ref _ic3121[985]), 75D)) ? 62D : 80D))));
if (Truthy(((ride_3118 is var _t3127 && !Truthy(_t3127) ? _t3127 : (LeN(GetC(st_662, "ha", ref _ic3121[986]), 1D) ? V.True : V.False)) is var _t3128 && !Truthy(_t3128) ? _t3128 : (GtN(GetC(st_662, "v", ref _ic3121[987]), 42D) ? V.True : V.False)))) {
OpSetC(st_662, "trail", 1, dt_3114, ref _ic3121[988]);
if (LeN(GetC(st_662, "trail", ref _ic3121[989]), 0D)) {
Tup q_3129 = default;
SetC(st_662, "trail", ((V)(0.07)), ref _ic3121[990]);
q_3129 = CallT(scr_663, V.Undef, ((V)((ToNum(GetC(st_662, "s", ref _ic3121[991])) - 14D))), GetC(st_662, "l", ref _ic3121[992]), GetC(st_662, "h", ref _ic3121[993]));
Invoke(ctx_582, "burst", q_3129.Get(0), ((V)((ToNum(q_3129.Get(1)) - 4D))), ((V)("drop")), ((V)((2D + (GtN(GetC(st_662, "v", ref _ic3121[994]), 80D) ? 1D : 0D)))), Lit(ref _sh[164], _ln[164], ((V)((60D + (ToNum(GetC(st_662, "v", ref _ic3121[995])) * 1.4)))), ((V)((FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))) - 0.5))), ((V)(0.9)), ((V)(0.45)), ((V)(300D)), ((V)("#dff4ff"))));
}
}
if (Truthy((ride_3118 is var _t3130 && !Truthy(_t3130) ? _t3130 : (GtN(GetC(st_662, "boostT", ref _ic3121[996]), 0D) ? V.True : V.False)))) {
OpSetC(st_662, "sparkT", 1, dt_3114, ref _ic3121[997]);
if (LeN(GetC(st_662, "sparkT", ref _ic3121[998]), 0D)) {
Tup q_3131 = default;
SetC(st_662, "sparkT", ((V)(0.05)), ref _ic3121[999]);
q_3131 = CallT(scr_663, V.Undef, ((V)((ToNum(GetC(st_662, "s", ref _ic3121[1000])) - 10D))), GetC(st_662, "l", ref _ic3121[1001]), Add(GetC(st_662, "h", ref _ic3121[1002]), ((V)(20D))));
Invoke(ctx_582, "burst", q_3131.Get(0), q_3131.Get(1), ((V)("star")), ((V)(1D)), Lit(ref _sh[165], _ln[165], ((V)(90D)), ((V)(FdLibm.Atan2((-ToNum(F_26.Get(1))), (-ToNum(F_26.Get(0)))))), ((V)(0.8)), ((V)(0.5)), ((V)(0D))));
}
}
return default;
}, 2, "place", false);
hud__682 = Fn((V _self3132, int _argc3133, V dt_3139, V t_3140, V _a3137, V _a3138, V[] _rest3134) => {
MC[] _mc3148 = _mc;
IC[] _ic3147 = _ic;
V v_3141 = default;
V go_3142 = default;
V sk_3143 = default;
double spd_3144 = 0;
double n_3145 = 0;
Tup me0_3146 = default;
if (_self3132.IsNullish) _self3132 = GlobalV;
v_3141 = GetC(st_662, "v", ref _ic3147[1003]);
SetC(GetC(hud_612, "style", ref _ic3147[1005]), "opacity", ((V)((SEqS(GetC(st_662, "phase", ref _ic3147[1004]), "ready") ? 0D : 1D))), ref _ic3147[1006]);
if ((SEqS(GetC(st_662, "phase", ref _ic3147[1007]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3147[1008]), "ramp"))) {
InvokeC(ctx_582, "timer", ref _mc3148[436], ((V)(JsStrBuf.Begin().N(Max(0D, Round(((LEN_46 - ToNum(GetC(st_662, "s", ref _ic3147[1009]))) / 14.4)))).S(" m").End())));
} else {
if ((SEqS(GetC(st_662, "phase", ref _ic3147[1010]), "ready") || SEqS(GetC(st_662, "phase", ref _ic3147[1011]), "pool"))) {
InvokeC(ctx_582, "timer", ref _mc3148[437], ((V)("")));
}
}
if (SEqS(GetC(st_662, "phase", ref _ic3147[1012]), "pool")) {
return default;
}
go_3142 = (((SEqS(GetC(st_662, "phase", ref _ic3147[1013]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3147[1014]), "ramp")) || SEqS(GetC(st_662, "phase", ref _ic3147[1015]), "fly")) ? V.True : V.False);
sk_3143 = (Truthy(go_3142) ? Call(cl_18, V.Undef, ((V)(((ToNum(v_3141) - 30D) / 50D))), ((V)(0D)), ((V)(1D))) : ((V)(0D)));
spd_3144 = (((ToNum(v_3141) * KV_40) * ToNum(GetC(st_662, "z", ref _ic3147[1016]))) * 1.7);
n_3145 = Round((6D + (12D * ToNum(sk_3143))));
me0_3146 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic3147[1017]), GetC(st_662, "l", ref _ic3147[1018]), Add(GetC(st_662, "h", ref _ic3147[1019]), ((V)(30D))));
InvokeC(lines_646, "forEach", ref _mc3148[445], Fn((V _arrowThis3157, int _argc3149, V q_3155, V i_3156, V _a3153, V _a3154, V[] _rest3150) => {
MC[] _mc3161 = _mc;
IC[] _ic3160 = _ic;
V on_3158 = default;
double len_3159 = 0;
on_3158 = ((LtN(i_3156, n_3145) && GtN(sk_3143, 0D)) ? V.True : V.False);
OpSetC(q_3155, "x", 1, ((V)((((ToNum(F_26.Get(0)) * spd_3144) * ToNum(dt_3139)) * ToNum(GetC(q_3155, "n", ref _ic3160[1020]))))), ref _ic3160[1021]);
OpSetC(q_3155, "y", 1, ((V)((((ToNum(F_26.Get(1)) * spd_3144) * ToNum(dt_3139)) * ToNum(GetC(q_3155, "n", ref _ic3160[1022]))))), ref _ic3160[1023]);
if ((((LtN(GetC(q_3155, "x", ref _ic3160[1024]), (-120D)) || LtN(GetC(q_3155, "y", ref _ic3160[1025]), (-120D))) || Gt(GetC(q_3155, "x", ref _ic3160[1026]), Add(W_585, ((V)(200D))))) || Gt(GetC(q_3155, "y", ref _ic3160[1027]), Add(H_586, ((V)(200D)))))) {
if (Truthy(GetC(q_3155, "near", ref _ic3160[1028]))) {
SetC(q_3155, "x", Add(Add(me0_3146.Get(0), ((V)(40D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3160[1029]), "random", ref _mc3161[438])) * 160D)))), ref _ic3160[1030]);
SetC(q_3155, "y", ((V)(((ToNum(me0_3146.Get(1)) - 40D) + (ToNum(InvokeC(GV("Math", ref _ic3160[1031]), "random", ref _mc3161[439])) * 80D)))), ref _ic3160[1032]);
} else {
SetC(q_3155, "x", ((V)((ToNum(W_585) * (0.25 + (ToNum(InvokeC(GV("Math", ref _ic3160[1033]), "random", ref _mc3161[440])) * 0.9))))), ref _ic3160[1034]);
SetC(q_3155, "y", ((V)((ToNum(H_586) * (0.05 + (ToNum(InvokeC(GV("Math", ref _ic3160[1035]), "random", ref _mc3161[441])) * 1.05))))), ref _ic3160[1036]);
if (((Lt(GetC(q_3155, "x", ref _ic3160[1037]), W_585) && Lt(GetC(q_3155, "y", ref _ic3160[1038]), H_586)) && LtN(InvokeC(GV("Math", ref _ic3160[1039]), "random", ref _mc3161[442]), 0.6))) {
SetC(q_3155, "x", Add(W_585, ((V)(20D))), ref _ic3160[1040]);
}
}
}
len_3159 = ((24D + (120D * ToNum(sk_3143))) * ToNum(GetC(q_3155, "n", ref _ic3160[1041])));
InvokeC(GetC(q_3155, "e", ref _ic3160[1044]), "setAttribute", ref _mc3161[443], ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(r2_20, V.Undef, GetC(q_3155, "x", ref _ic3160[1042]))).S(" ").V(Call(r2_20, V.Undef, GetC(q_3155, "y", ref _ic3160[1043]))).S("l").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(0)) * len_3159))))).S(" ").V(Call(r2_20, V.Undef, ((V)((ToNum(F_26.Get(1)) * len_3159))))).End())));
InvokeC(GetC(q_3155, "e", ref _ic3160[1046]), "setAttribute", ref _mc3161[444], ((V)("opacity")), (Truthy(on_3158) ? Call(r2_20, V.Undef, ((V)(((Truthy(GetC(q_3155, "near", ref _ic3160[1045])) ? 0.85 : 0.6) * ToNum(sk_3143))))) : ((V)(0D))));
return default;
}, 2, "", true));
return default;
}, 2, "hud_", false);
{
V mk0_3162 = default;
V NOTUBE_3163 = default;
mk0_3162 = GetC(ctx_582, "creature", ref _ic3164[1047]);
NOTUBE_3163 = Fn((V _arrowThis3172, int _argc3165, V I_3171, V _a3168, V _a3169, V _a3170, V[] _rest3166) => {
IC[] _ic3179 = _ic;
V D_3173 = default;
V SMf_3174 = default;
double RT_3175 = 0;
V kx_3176 = default;
double pawY_3177 = 0;
V last_3178 = default;
D_3173 = (I_3171 is var _t3180 && !Truthy(_t3180) ? _t3180 : GetC(I_3171, "D", ref _ic3179[1048]));
if (Truthy((((!(Truthy(D_3173)) || !(Truthy(GetC(D_3173, "arms", ref _ic3179[1049])))) ? V.True : V.False) is var _t3181 && Truthy(_t3181) ? _t3181 : GetC(D_3173, "wing", ref _ic3179[1050])))) {
return V.Null;
}
SMf_3174 = Fn((V _arrowThis3189, int _argc3182, V x_3188, V _a3185, V _a3186, V _a3187, V[] _rest3183) => {
x_3188 = ((V)(Max(0D, Min(1D, ToNum(x_3188)))));
return ((V)(((ToNum(x_3188) * ToNum(x_3188)) * (3D - (2D * ToNum(x_3188))))));
return default;
}, 1, "", true);
RT_3175 = 7.2;
kx_3176 = (Truthy(GetC(I_3171, "mapHand", ref _ic3179[1054])) ? ((V)(Max(0.5, (System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_3173, "arms", ref _ic3179[1051]), 0), "e", ref _ic3179[1052]), 0)))) / 18D)))) : (GetC(I_3171, "hkx", ref _ic3179[1053]) is var _t3190 && Truthy(_t3190) ? _t3190 : ((V)(1D))));
pawY_3177 = (ToNum(Add(GetI(GetC(GetI(GetC(D_3173, "arms", ref _ic3179[1055]), 0), "e", ref _ic3179[1056]), 1), GetI(GetC(GetI(GetC(D_3173, "arms", ref _ic3179[1057]), 1), "e", ref _ic3179[1058]), 1))) / 2D);
last_3178 = NewObj(0).V;
return Fn((V _arrowThis3198, int _argc3191, V p_3197, V _a3194, V _a3195, V _a3196, V[] _rest3192) => {
MC[] _mc3211 = _mc;
IC[] _ic3200 = _ic;
V LP_3199 = default;
if (Truthy((GetC(I_3171, "E", ref _ic3200[1059]) is var _t3201 && !Truthy(_t3201) ? _t3201 : GetC(GetC(I_3171, "E", ref _ic3200[1060]), "armT", ref _ic3200[1061])))) {
InvokeC(GetC(GetC(I_3171, "E", ref _ic3200[1066]), "armT", ref _ic3200[1067]), "forEach", ref _mc3211[446], Fn((V _arrowThis3209, int _argc3202, V e_3208, V _a3205, V _a3206, V _a3207, V[] _rest3203) => {
IC[] _ic3210 = _ic;
if (!SEqS(GetC(GetC(e_3208, "style", ref _ic3210[1062]), "display", ref _ic3210[1063]), "none")) {
SetC(GetC(e_3208, "style", ref _ic3210[1064]), "display", ((V)("none")), ref _ic3210[1065]);
}
return default;
}, 1, "", true));
}
p_3197 = Object_assign(NewObj(0).V, (p_3197 is var _t3212 && Truthy(_t3212) ? _t3212 : NewObj(0).V));
LP_3199 = (GetC(I_3171, "lastP", ref _ic3200[1068]) is var _t3213 && Truthy(_t3213) ? _t3213 : NewObj(0).V);
InvokeC(GetC(D_3173, "arms", ref _ic3200[1081]), "forEach", ref _mc3211[448], Fn((V _arrowThis3221, int _argc3214, V a_3220, V _a3217, V _a3218, V _a3219, V[] _rest3215) => {
MC[] _mc3252 = _mc;
IC[] _ic3242 = _ic;
V Lf_3222 = default;
V kA_3223 = default;
V kX_3224 = default;
V kY_3225 = default;
double av_3226 = 0;
double wr_3227 = 0;
double ang_3228 = 0;
double cs_3229 = 0;
double sn_3230 = 0;
V px_3231 = default;
V py_3232 = default;
double vx_3233 = 0;
double vy_3234 = 0;
double cx_3235 = 0;
V cy_3236 = default;
double sx_3237 = 0;
V sy_3238 = default;
double dx_3239 = 0;
double dy_3240 = 0;
double L_3241 = 0;
Lf_3222 = (LtN(GetC(a_3220, "side", ref _ic3242[1069]), 0D) ? V.True : V.False);
kA_3223 = ((V)((Truthy(Lf_3222) ? "armL" : "armR")));
kX_3224 = ((V)((Truthy(Lf_3222) ? "hLx" : "hRx")));
kY_3225 = ((V)((Truthy(Lf_3222) ? "hLy" : "hRy")));
if (Truthy((GetK(p_3197, kX_3224) is var _t3243 && Truthy(_t3243) ? _t3243 : GetK(p_3197, kY_3225)))) {
return default;
}
av_3226 = (ToNum(Add((GetK(p_3197, kA_3223) is var _t3244 && Truthy(_t3244) ? _t3244 : ((V)(0D))), (GetK(LP_3199, kA_3223) is var _t3245 && Truthy(_t3245) ? _t3245 : ((V)(0D))))) - ToNum((GetK(last_3178, kA_3223) is var _t3246 && Truthy(_t3246) ? _t3246 : ((V)(0D)))));
wr_3227 = H3247((System.Math.Abs(av_3226) / 45D));
ang_3228 = ((((Truthy(Lf_3222) ? av_3226 : (-av_3226)) + (((Truthy(Lf_3222) ? 20D : (-20D)) - ToNum(GetI(GetC(a_3220, "e", ref _ic3242[1070]), 4))) * wr_3227)) * System.Math.PI) / 180D);
cs_3229 = FdLibm.Cos(ang_3228);
sn_3230 = FdLibm.Sin(ang_3228);
px_3231 = GetI(GetC(a_3220, "pivot", ref _ic3242[1071]), 0);
py_3232 = GetI(GetC(a_3220, "pivot", ref _ic3242[1072]), 1);
vx_3233 = (ToNum(GetI(GetC(a_3220, "e", ref _ic3242[1073]), 0)) - ToNum(px_3231));
vy_3234 = (ToNum(GetI(GetC(a_3220, "e", ref _ic3242[1074]), 1)) - ToNum(py_3232));
cx_3235 = (((ToNum(Add(px_3231, ((V)((vx_3233 * cs_3229))))) - (vy_3234 * sn_3230)) + (ToNum((GetC(I_3171, "ed", ref _ic3242[1075]) is var _t3248 && Truthy(_t3248) ? _t3248 : ((V)(0D)))) * 0.35)) + (Truthy(GetC(I_3171, "mapHand", ref _ic3242[1077])) ? ((ToNum(GetC(a_3220, "side", ref _ic3242[1076])) * 7D) * wr_3227) : 0D));
cy_3236 = Add(Add(py_3232, ((V)((vx_3233 * sn_3230)))), ((V)((vy_3234 * cs_3229))));
sx_3237 = (ToNum(px_3231) - (ToNum(GetC(a_3220, "side", ref _ic3242[1078])) * 1.2));
sy_3238 = Add(py_3232, ((V)(1.5)));
dx_3239 = (cx_3235 - sx_3237);
dy_3240 = (ToNum(cy_3236) - ToNum(sy_3238));
L_3241 = Hypot(dx_3239, dy_3240);
if ((L_3241 > RT_3175)) {
double f_3249 = 0;
double ox_3250 = 0;
double oy_3251 = 0;
f_3249 = (RT_3175 / L_3241);
ox_3250 = ((sx_3237 + (dx_3239 * f_3249)) - cx_3235);
oy_3251 = (ToNum(Add(sy_3238, ((V)((dy_3240 * f_3249))))) - ToNum(cy_3236));
SetK(p_3197, kX_3224, ((V)((ox_3250 / ToNum(kx_3176)))));
SetK(p_3197, kY_3225, ((V)((Truthy((GetC(I_3171, "mapHand", ref _ic3242[1079]) is var _t3253 && !Truthy(_t3253) ? _t3253 : GetC(I_3171, "toM", ref _ic3242[1080]))) ? (ToNum(GetI(InvokeC(I_3171, "toM", ref _mc3252[447], ((V)(0D)), ((V)((pawY_3177 + oy_3251)))), 1)) - 76D) : oy_3251))));
}
return default;
}, 1, "", true));
last_3178 = Lit(ref _sh[166], _ln[166], (GetC(p_3197, "armL", ref _ic3200[1082]) is var _t3254 && Truthy(_t3254) ? _t3254 : ((V)(0D))), (GetC(p_3197, "armR", ref _ic3200[1083]) is var _t3255 && Truthy(_t3255) ? _t3255 : ((V)(0D))));
return p_3197;
return default;
}, 1, "", true);
return default;
}, 1, "", true);
SetC(ctx_582, "creature", Fn((V _arrowThis3264, int _argc3256, V k_3262, V o_3263, V _a3260, V _a3261, V[] _rest3257) => {
MC[] _mc3266 = _mc;
IC[] _ic3267 = _ic;
V c_3265 = default;
c_3265 = InvokeC(mk0_3162, "call", ref _mc3266[449], ctx_582, k_3262, o_3263);
if (Truthy(((GetC(c_3265, "I", ref _ic3267[1084]) is var _t3268 && !Truthy(_t3268) ? _t3268 : GetC(GetC(c_3265, "I", ref _ic3267[1085]), "D", ref _ic3267[1086])) is var _t3269 && !Truthy(_t3269) ? _t3269 : GetC(GetC(GetC(c_3265, "I", ref _ic3267[1087]), "D", ref _ic3267[1088]), "wing", ref _ic3267[1089])))) {
V p0_3270 = default;
double ph_3271 = 0;
p0_3270 = InvokeC(GetC(c_3265, "pose", ref _ic3267[1090]), "bind", ref _mc3266[450], c_3265);
ph_3271 = (ToNum(InvokeC(GV("Math", ref _ic3267[1091]), "random", ref _mc3266[451])) * 6D);
SetC(c_3265, "pose", Fn((V _arrowThis3279, int _argc3272, V p_3278, V _a3275, V _a3276, V _a3277, V[] _rest3273) => {
MC[] _mc3283 = _mc;
IC[] _ic3280 = _ic;
if (Truthy((p_3278 is var _t3281 && !Truthy(_t3281) ? _t3281 : ((GtN(GetC(p_3278, "armL", ref _ic3280[1092]), 115D) || GtN(GetC(p_3278, "armR", ref _ic3280[1093]), 115D)) ? V.True : V.False)))) {
double f_3282 = 0;
f_3282 = (80D + (36D * FdLibm.Sin((((ToNum(InvokeC(GV("performance", ref _ic3280[1094]), "now", ref _mc3283[452])) / 1000D) * 26D) + ph_3271))));
p_3278 = Object_assign(NewObj(0).V, p_3278);
if (GtN(GetC(p_3278, "armL", ref _ic3280[1095]), 115D)) {
SetC(p_3278, "armL", ((V)(f_3282)), ref _ic3280[1096]);
}
if (GtN(GetC(p_3278, "armR", ref _ic3280[1097]), 115D)) {
SetC(p_3278, "armR", ((V)(f_3282)), ref _ic3280[1098]);
}
}
return Call(p0_3270, V.Undef, p_3278);
return default;
}, 1, "", true), ref _ic3267[1099]);
} else {
V NT_3284 = default;
NT_3284 = (Truthy(GetC(c_3265, "I", ref _ic3267[1101])) ? Call(NOTUBE_3163, V.Undef, GetC(c_3265, "I", ref _ic3267[1100])) : V.Null);
if (Truthy(NT_3284)) {
V p0_3285 = default;
p0_3285 = InvokeC(GetC(c_3265, "pose", ref _ic3267[1102]), "bind", ref _mc3266[453], c_3265);
SetC(c_3265, "pose", Fn((V _arrowThis3293, int _argc3286, V p_3292, V _a3289, V _a3290, V _a3291, V[] _rest3287) => {
return Call(p0_3285, V.Undef, Call(NT_3284, V.Undef, p_3292));
}, 1, "", true), ref _ic3267[1103]);
if (Truthy((GetC(GetC(c_3265, "I", ref _ic3267[1104]), "E", ref _ic3267[1105]) is var _t3294 && !Truthy(_t3294) ? _t3294 : GetC(GetC(GetC(c_3265, "I", ref _ic3267[1106]), "E", ref _ic3267[1107]), "armT", ref _ic3267[1108])))) {
InvokeC(GetC(GetC(GetC(c_3265, "I", ref _ic3267[1111]), "E", ref _ic3267[1112]), "armT", ref _ic3267[1113]), "forEach", ref _mc3266[454], Fn((V _arrowThis3302, int _argc3295, V e_3301, V _a3298, V _a3299, V _a3300, V[] _rest3296) => {
IC[] _ic3303 = _ic;
return SetC(GetC(e_3301, "style", ref _ic3303[1109]), "display", ((V)("none")), ref _ic3303[1110]);
}, 1, "", true));
}
}
}
return c_3265;
return default;
}, 2, "", true), ref _ic3164[1114]);
}
{ V _t3304 = ctx_582;
if (_t3304.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3304));
{ V _t3305 = Get(_t3304, "bg");
bg_583 = _t3305; }
{ V _t3306 = Get(_t3304, "fg");
fg_584 = _t3306; }
{ V _t3307 = Get(_t3304, "W");
W_585 = _t3307; }
{ V _t3308 = Get(_t3304, "H");
H_586 = _t3308; } }
Call(css_83, V.Undef);
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3164[1115]), "_opt", ref _ic3164[1116]) is var _t3309 && Truthy(_t3309) ? _t3309 : ((V)("orange")));
slideBg_588 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[167], _ln[167], ((V)((-20D))), ((V)((-20D))), Add(W_585, ((V)(40D))), Add(H_586, ((V)(40D))), ((V)("#84c35b"))), bg_583);
wL_589 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_583);
gMow_590 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawn_591 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
gLawnFar_592 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wL_589);
SetC(Call(S_17, V.Undef, ((V)("defs")), NewObj(0).V, bg_583), "innerHTML", ((V)("<linearGradient id=\"ygsSky\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a9dcf7\"/><stop offset=\"1\" stop-color=\"#e6f6fd\"/></linearGradient>")), ref _ic3164[1117]);
{
JsStrBuf m_3310 = null;
m_3310 = JsStrBuf.Local("");
{
double s_3311 = 0;
s_3311 = (-3000D);
while (true) {
if (!((s_3311 < (LEN_46 + 3000D)))) break;
m_3310.V(Call(quad_33, V.Undef, ((V)(s_3311)), ((V)((s_3311 + 110D))), ((V)((-40D))), ((V)(46D)), ((V)(0D))));
s_3311 = (s_3311 + 220D);
}
}
Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[168], _ln[168], ((V)(m_3310.Str)), ((V)("#8ec866"))), gMow_590);
}
skyR_593 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[169], _ln[169], ((V)((-20D))), ((V)((-20D))), Add(W_585, ((V)(40D))), Add(H_586, ((V)(40D))), ((V)("url(#ygsSky)"))), bg_583);
wB_594 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, bg_583);
gCloud_595 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gStart_596 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gGround_597 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gEnd_598 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gDecal_599 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gShadow_600 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
gBack_601 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wB_594);
scB_602 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[170], _ln[170], ((V)("display:none"))), bg_583);
wF_603 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_584);
gStartF_604 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gNear_605 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gEndF_606 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gFront_607 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gLawnNear_608 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
gCloudF_609 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, wF_603);
scF_610 = Call(S_17, V.Undef, ((V)("g")), Lit(ref _sh[171], _ln[171], ((V)("display:none"))), fg_584);
speedL_611 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_584);
hud_612 = Call(S_17, V.Undef, ((V)("g")), NewObj(0).V, fg_584);
meSh_613 = Call(S_17, V.Undef, ((V)("ellipse")), Lit(ref _sh[172], _ln[172], Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "kx", ref _ic3164[1118])))))), Call(r2_20, V.Undef, ((V)((20D * ToNum(GetC(EL_34, "ky", ref _ic3164[1119])))))), ((V)("#2a3a20")), ((V)(0.22))), gShadow_600);
stands_614 = Arr();
riderD_615 = ((V)(0D));
chunks_619 = New(GV("Map", ref _ic3164[1120]));
Lp_620 = Fn((V _arrowThis3319, int _argc3313, V px_829, V _a3316, V _a3317, V _a3318, V[] _rest3314) => {
return ((V)((ToNum(px_829) / 52D)));
}, 1, "", true);
post_621 = Fn((V _arrowThis3332, int _argc3320, V L_3326, V s_3327, V l_3328, V h0_3329, V[] _rest3321) => {
IC[] _ic3333 = _ic;
V h1_3330 = default;
V w_3331 = default;
h1_3330 = (_argc3320 > 4 ? _rest3321[0] : V.Undef);
w_3331 = (_argc3320 > 5 ? _rest3321[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3327, l_3328, h0_3329))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3327, l_3328, h1_3330))).S("\" stroke=\"").V(GetC(L_3326, "postD", ref _ic3333[1121])).S("\" stroke-width=\"").V(Add((w_3331 is var _t3334 && Truthy(_t3334) ? _t3334 : ((V)(6D))), ((V)(2.4)))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3327, l_3328, h0_3329))).S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, s_3327, l_3328, h1_3330))).S("\" stroke=\"").V(GetC(L_3326, "post", ref _ic3333[1122])).S("\" stroke-width=\"").V((w_3331 is var _t3335 && Truthy(_t3335) ? _t3335 : ((V)(6D)))).S("\" stroke-linecap=\"round\"/>").End()));
}, 6, "", true);
spans_622 = Fn((V _arrowThis3344, int _argc3336, V a_3342, V b_3343, V _a3340, V _a3341, V[] _rest3337) => {
MC[] _mc3348 = _mc;
V o_3345 = default;
V s_3346 = default;
o_3345 = Arr();
s_3346 = a_3342;
while (Lt(s_3346, b_3343)) {
double e_3347 = 0;
e_3347 = Min(ToNum(b_3343), ToNum(((LtN(s_3346, (DS1_60 + 20D)) || GtN(s_3346, (RS_47 - 20D))) ? Add(s_3346, ((V)(24D))) : b_3343)));
PushC(o_3345, ref _mc3348[455], Arr(s_3346, ((V)(e_3347))));
s_3346 = ((V)(e_3347));
}
return o_3345;
return default;
}, 2, "", true);
qh_623 = Fn((V _arrowThis3360, int _argc3349, V a_3355, V b_3356, V l0_3357, V l1_3358, V[] _rest3350) => {
MC[] _mc3373 = _mc;
V dh_3359 = default;
dh_3359 = (_argc3349 > 4 ? _rest3350[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3355, b_3356), "map", ref _mc3373[456], Fn((V _arrowThis3372, int _argc3361, V _a3363, V _a3364, V _a3365, V _a3366, V[] _rest3362) => {
V x_3369 = default;
V y_3371 = default;
{ V _t3367 = ListOf(_a3363);
{ V _t3368 = GetIdx(_t3367, 0D);
x_3369 = _t3368; }
{ V _t3370 = GetIdx(_t3367, 1D);
y_3371 = _t3370; }
}
return Call(quad_33, V.Undef, x_3369, y_3371, l0_3357, l1_3358, Add(Call(HS_61, V.Undef, x_3369), dh_3359), Add(Call(HS_61, V.Undef, y_3371), dh_3359));
}, 1, "", true)), "join", ref _mc3373[457], ((V)("")));
}, 5, "", true);
strip_624 = Fn((V _arrowThis3385, int _argc3374, V a_3380, V b_3381, V l_3382, V h0_3383, V[] _rest3375) => {
MC[] _mc3398 = _mc;
V h1_3384 = default;
h1_3384 = (_argc3374 > 4 ? _rest3375[0] : V.Undef);
return InvokeC(InvokeC(Call(spans_622, V.Undef, a_3380, b_3381), "map", ref _mc3398[458], Fn((V _arrowThis3397, int _argc3386, V _a3388, V _a3389, V _a3390, V _a3391, V[] _rest3387) => {
V x_3394 = default;
V y_3396 = default;
{ V _t3392 = ListOf(_a3388);
{ V _t3393 = GetIdx(_t3392, 0D);
x_3394 = _t3393; }
{ V _t3395 = GetIdx(_t3392, 1D);
y_3396 = _t3395; }
}
return Call(poly_32, V.Undef, Arr(Call(Wp_29, V.Undef, x_3394, l_3382, Add(Call(HS_61, V.Undef, x_3394), h0_3383)), Call(Wp_29, V.Undef, y_3396, l_3382, Add(Call(HS_61, V.Undef, y_3396), h0_3383)), Call(Wp_29, V.Undef, y_3396, l_3382, Add(Call(HS_61, V.Undef, y_3396), h1_3384)), Call(Wp_29, V.Undef, x_3394, l_3382, Add(Call(HS_61, V.Undef, x_3394), h1_3384))));
}, 1, "", true)), "join", ref _mc3398[459], ((V)("")));
}, 5, "", true);
SHL_626 = new Tup(((V)((-3.05))), ((V)((-1.05))));
edge2_627 = Fn((V _arrowThis3409, int _argc3399, V a_3405, V b_3406, V l_3407, V dh_3408, V[] _rest3400) => {
MC[] _mc3422 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, a_3405, l_3407, Add(Call(HS_61, V.Undef, a_3405), dh_3408)))).V(InvokeC(InvokeC(Call(spans_622, V.Undef, a_3405, b_3406), "map", ref _mc3422[460], Fn((V _arrowThis3421, int _argc3410, V _a3412, V _a3413, V _a3414, V _a3415, V[] _rest3411) => {
V x_3418 = default;
V y_3420 = default;
{ V _t3416 = ListOf(_a3412);
{ V _t3417 = GetIdx(_t3416, 0D);
x_3418 = _t3417; }
{ V _t3419 = GetIdx(_t3416, 1D);
y_3420 = _t3419; }
}
return ((V)(JsStrBuf.Begin().S("L").V(Call(P2_30, V.Undef, Call(Wp_29, V.Undef, y_3420, l_3407, Add(Call(HS_61, V.Undef, y_3420), dh_3408)))).End()));
}, 1, "", true)), "join", ref _mc3422[461], ((V)("")))).End()));
}, 4, "", true);
shadow_628 = Fn((V _arrowThis3431, int _argc3423, V a_3429, V b_3430, V _a3427, V _a3428, V[] _rest3424) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(quad_33, V.Undef, a_3429, b_3430, ((V)((ToNum(SHL_626.Get(0)) - 0.12))), Add(SHL_626.Get(1), ((V)(0.1))), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.08\"/><path d=\"").V(Call(quad_33, V.Undef, a_3429, b_3430, SHL_626.Get(0), SHL_626.Get(1), ((V)(0D)))).S("\" fill=\"#2a3a20\" opacity=\"0.15\"/>").End()));
}, 2, "", true);
farWall_629 = Fn((V _arrowThis3440, int _argc3432, V a_3438, V b_3439, V _a3436, V _a3437, V[] _rest3433) => {
IC[] _ic3442 = _ic;
V L_3441 = default;
L_3441 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3438, b_3439, ((V)(1D)), ((V)(0D)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3441, "face", ref _ic3442[1123])).S("\"/><path d=\"").V(Call(qh_623, V.Undef, a_3438, b_3439, ((V)(1D)), ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3441, "top", ref _ic3442[1124])).S("\" stroke=\"").V(GetC(L_3441, "side", ref _ic3442[1125])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3441, "ol", ref _ic3442[1128])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3438, b_3439, ((V)(1.12)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3441, "ol", ref _ic3442[1126])).S("\" stroke-opacity=\"0.5\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3438, b_3439, ((V)(1D)), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3441, "rim", ref _ic3442[1127])).S("\" stroke-width=\"1.6\" stroke-opacity=\"0.8\"/>").End() : "")).End()));
return default;
}, 2, "", true);
nearSide_630 = Fn((V _arrowThis3451, int _argc3443, V a_3449, V b_3450, V _a3447, V _a3448, V[] _rest3444) => {
IC[] _ic3453 = _ic;
V L_3452 = default;
L_3452 = GetK(LOOK_65, look_587);
return ((V)(JsStrBuf.Begin().S("<path d=\"").V(Call(strip_624, V.Undef, a_3449, b_3450, ((V)((-1.12))), ((V)((-9D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3452, "side", ref _ic3453[1129])).S("\"/><path d=\"").V(Call(strip_624, V.Undef, a_3449, b_3450, ((V)((-1.12))), ((V)((-9D))), ((V)((-2D))))).S("\" fill=\"").V((GetC(L_3452, "under", ref _ic3453[1130]) is var _t3454 && Truthy(_t3454) ? _t3454 : ((V)("#000")))).S("\" opacity=\"").N((Truthy(GetC(L_3452, "under", ref _ic3453[1131])) ? 1D : 0.12)).S("\"/>").S("<path d=\"").V(Call(qh_623, V.Undef, a_3449, b_3450, ((V)((-1.12))), ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"").V(GetC(L_3452, "top", ref _ic3453[1132])).S("\" stroke=\"").V(GetC(L_3452, "side", ref _ic3453[1133])).S("\" stroke-width=\"1\"/>").S((Truthy(GetC(L_3452, "ol", ref _ic3453[1136])) ? JsStrBuf.Begin().S("<path d=\"").V(Call(edge2_627, V.Undef, a_3449, b_3450, ((V)((-1.12))), ((V)((-9D))))).V(Call(edge2_627, V.Undef, a_3449, b_3450, ((V)((-1.12))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3452, "ol", ref _ic3453[1134])).S("\" stroke-opacity=\"0.55\" stroke-width=\"1.6\"/><path d=\"").V(Call(edge2_627, V.Undef, a_3449, b_3450, ((V)((-1D))), ((V)(WH_50)))).S("\" fill=\"none\" stroke=\"").V(GetC(L_3452, "rim", ref _ic3453[1135])).S("\" stroke-width=\"1.8\" stroke-opacity=\"0.85\"/>").End() : "")).End()));
return default;
}, 2, "", true);
ins_632 = Fn((V _arrowThis3464, int _argc3455, V par_3461, V el_3462, V i_3463, V _a3460, V[] _rest3456) => {
MC[] _mc3469 = _mc;
IC[] _ic3466 = _ic;
V @ref_3465 = default;
SetC(el_3462, "_i", i_3463, ref _ic3466[1137]);
@ref_3465 = V.Null;
{
V c_3467 = default;
c_3467 = GetC(par_3461, "firstChild", ref _ic3466[1138]);
while (true) {
if (!(Truthy(c_3467))) break;
if (Gt(GetC(c_3467, "_i", ref _ic3466[1139]), i_3463)) {
@ref_3465 = c_3467;
break;
}
c_3467 = GetC(c_3467, "nextSibling", ref _ic3466[1140]);
}
}
InvokeC(par_3461, "insertBefore", ref _mc3469[462], el_3462, @ref_3465);
return el_3462;
return default;
}, 3, "", true);
cloud_633 = Fn((V _arrowThis3478, int _argc3470, V k_3476, V @base_3477, V _a3474, V _a3475, V[] _rest3471) => {
MC[] _mc3493 = _mc;
return ((V)(JsStrBuf.Begin().S("<g transform=\"scale(").V(Call(r2_20, V.Undef, k_3476)).S(")\"><ellipse cx=\"0\" cy=\"7\" rx=\"62\" ry=\"15\" fill=\"").V(@base_3477).S("\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-36D))), ((V)((-2D))), ((V)(19D))), Arr(((V)((-14D))), ((V)((-15D))), ((V)(25D))), Arr(((V)(14D)), ((V)((-12D))), ((V)(23D))), Arr(((V)(38D)), ((V)((-1D))), ((V)(17D))), Arr(((V)(0D)), ((V)(3D)), ((V)(22D)))), "map", ref _mc3493[463], Fn((V _arrowThis3492, int _argc3479, V _a3481, V _a3482, V _a3483, V _a3484, V[] _rest3480) => {
V x_3487 = default;
V y_3489 = default;
V r_3491 = default;
{ V _t3485 = ListOf(_a3481);
{ V _t3486 = GetIdx(_t3485, 0D);
x_3487 = _t3486; }
{ V _t3488 = GetIdx(_t3485, 1D);
y_3489 = _t3488; }
{ V _t3490 = GetIdx(_t3485, 2D);
r_3491 = _t3490; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3487).S("\" cy=\"").V(y_3489).S("\" r=\"").V(r_3491).S("\" fill=\"#ffffff\"/>").End()));
}, 1, "", true)), "join", ref _mc3493[464], ((V)("")))).S("</g>").End()));
}, 2, "", true);
items_638 = Arr();
nextI_639 = 0D;
alive_640 = Arr();
NLINES_645 = 0D;
lines_646 = Arr();
{
double i_3494 = 0;
i_3494 = 0D;
while (true) {
if (!((i_3494 < NLINES_645))) break;
PushC(lines_646, ref _mc3496[468], Lit(ref _sh[174], _ln[174], Call(S_17, V.Undef, ((V)("path")), Lit(ref _sh[173], _ln[173], ((V)("#ffffff")), ((V)((NumTruthy((i_3494 % 3D)) ? 2.2 : 3.2))), ((V)("round")), ((V)(0D))), speedL_611), ((V)((ToNum(InvokeC(GV("Math", ref _ic3164[1141]), "random", ref _mc3496[465])) * ToNum(W_585)))), ((V)((ToNum(InvokeC(GV("Math", ref _ic3164[1142]), "random", ref _mc3496[466])) * ToNum(H_586)))), ((V)((0.6 + (ToNum(InvokeC(GV("Math", ref _ic3164[1143]), "random", ref _mc3496[467])) * 0.8)))), ((i_3494 < 6D) ? V.True : V.False)));
i_3494++;
}
}
flash_647 = Call(S_17, V.Undef, ((V)("rect")), Lit(ref _sh[175], _ln[175], ((V)((-10D))), ((V)((-10D))), Add(W_585, ((V)(20D))), Add(H_586, ((V)(20D))), ((V)("#ffffff")), ((V)(0D)), ((V)("none"))), fg_584);
AU_648 = V.Null;
me_652 = InvokeC(ctx_582, "creature", ref _mc3496[469], GetC(ctx_582, "playerKey", ref _ic3164[1144]), Lit(ref _sh[176], _ln[176], ((V)(58D))));
InvokeC(me_652, "depth", ref _mc3496[470], ((V)(0D)));
C0_653 = new Tup(((V)(165D)), ((V)(135D)));
C1_654 = new Tup(((V)(140D)), ((V)(132D)));
Z0_655 = 0.9;
tNow_656 = ((V)(0D));
friends_657 = V.Null;
pool_658 = V.Null;
dive_659 = V.Null;
WINGED_660 = (!(!(Truthy(((GetC(me_652, "I", ref _ic3164[1145]) is var _t3497 && !Truthy(_t3497) ? _t3497 : GetC(GetC(me_652, "I", ref _ic3164[1146]), "D", ref _ic3164[1147])) is var _t3498 && !Truthy(_t3498) ? _t3498 : GetC(GetC(GetC(me_652, "I", ref _ic3164[1148]), "D", ref _ic3164[1149]), "wing", ref _ic3164[1150]))))) ? V.True : V.False);
HUP_661 = Fn((V _arrowThis3506, int _argc3499, V q_3505, V _a3502, V _a3503, V _a3504, V[] _rest3500) => {
return (Truthy(WINGED_660) ? Lit(ref _sh[177], _ln[177], ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3505) * 26D)))))), ((V)((78D + (38D * FdLibm.Sin((ToNum(q_3505) * 26D))))))) : Lit(ref _sh[178], _ln[178], ((V)((150D + (12D * FdLibm.Sin((ToNum(q_3505) * 13D)))))), ((V)((150D - (12D * FdLibm.Sin(((ToNum(q_3505) * 13D) + 0.6))))))));
}, 1, "", true);
st_662 = Lit(ref _sh[179], _ln[179], ((V)(0D)), ((V)("ready")), ((V)(ST0_56)), ((V)(0D)), ((V)(0D)), Call(HS_61, V.Undef, ((V)(ST0_56))), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(Z0_655)), ((V)(0D)), ((V)(ST0_56)), C0_653.Get(0), C0_653.Get(1), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(58D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(0D)));
scr_663 = FnTup((V _arrowThis3516, int _argc3507, V s_3513, V l_3514, V h_3515, V _a3512, V[] _rest3508) => {
IC[] _ic3518 = _ic;
Tup p_3517 = default;
p_3517 = CallT(Wp_29, V.Undef, s_3513, l_3514, h_3515);
return new Tup(Add(GetC(st_662, "tx", ref _ic3518[1151]), ((V)((ToNum(GetC(st_662, "z", ref _ic3518[1152])) * ToNum(p_3517.Get(0)))))), Add(GetC(st_662, "ty", ref _ic3518[1153]), ((V)((ToNum(GetC(st_662, "z", ref _ic3518[1154])) * ToNum(p_3517.Get(1)))))));
return default;
}, 3, "", true);
pad_664 = V.Null;
drag_668 = V.Null;
api_669 = NewObj(15).Put("option", Fn((V _self3519, int _argc3520, V id_3526, V _a3523, V _a3524, V _a3525, V[] _rest3521) => {
MC[] _mc3528 = _mc;
if (_self3519.IsNullish) _self3519 = GlobalV;
look_587 = id_3526;
{
foreach (V _k3527 in new JsIter(new ArrBuilder().Spread(InvokeC(chunks_619, "keys", ref _mc3528[471])).V)) {
V i_3529 = default;
i_3529 = _k3527;
Call(dropChunk_635, V.Undef, i_3529);
}
}
Call(buildStatic_637, V.Undef);
return default;
}, 1, "option", false)).Put("start", Fn((V _self3530, int _argc3531, V _a3533, V _a3534, V _a3535, V _a3536, V[] _rest3532) => {
MC[] _mc3539 = _mc;
IC[] _ic3537 = _ic;
if (_self3530.IsNullish) _self3530 = GlobalV;
look_587 = (GetC(GetC(ctx_582, "G", ref _ic3537[1155]), "_opt", ref _ic3537[1156]) is var _t3538 && Truthy(_t3538) ? _t3538 : look_587);
Call(reset_667, V.Undef);
SetC(st_662, "phase", ((V)("ride")), ref _ic3537[1157]);
SetC(st_662, "t0", tNow_656, ref _ic3537[1158]);
InvokeC(ctx_582, "hint", ref _mc3539[472], ((V)("")));
Call(padOn_665, V.Undef, ((V)(1D)));
InvokeC(SFX_21, "whoosh", ref _mc3539[473]);
Call(windOn_649, V.Undef);
Call(GV("setTimeout", ref _ic3537[1161]), V.Undef, Fn((V _arrowThis3556, int _argc3550, V _a3552, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
MC[] _mc3558 = _mc;
IC[] _ic3557 = _ic;
return ((SEqS(GetC(st_662, "phase", ref _ic3557[1160]), "ride") ? V.True : V.False) is var _t3559 && !Truthy(_t3559) ? _t3559 : InvokeC(ctx_582, "toast", ref _mc3558[475], ((V)("Tap the arrows or swipe to change lanes")), ((V)((ToNum(W_585) / 2D))), ((V)((ToNum(H_586) - 70D))), ((V)("#ffffff"))));
}, 0, "", true), ((V)(900D)));
return default;
}, 0, "start", false)).Put("down", Fn((V _self3560, int _argc3561, V p_3567, V _a3564, V _a3565, V _a3566, V[] _rest3562) => {
IC[] _ic3568 = _ic;
if (_self3560.IsNullish) _self3560 = GlobalV;
drag_668 = Lit(ref _sh[180], _ln[180], GetC(p_3567, "x", ref _ic3568[1162]), GetC(p_3567, "y", ref _ic3568[1163]), GetC(st_662, "tgt", ref _ic3568[1164]));
return default;
}, 1, "down", false)).Put("move", Fn((V _self3569, int _argc3570, V p_3576, V _a3573, V _a3574, V _a3575, V[] _rest3571) => {
IC[] _ic3578 = _ic;
double d_3577 = 0;
if (_self3569.IsNullish) _self3569 = GlobalV;
if (!(Truthy(drag_668))) {
return default;
}
d_3577 = ((ToNum(GetC(p_3576, "x", ref _ic3578[1165])) - ToNum(GetC(drag_668, "x", ref _ic3578[1166]))) - (ToNum(GetC(p_3576, "y", ref _ic3578[1167])) - ToNum(GetC(drag_668, "y", ref _ic3578[1168]))));
if ((System.Math.Abs(d_3577) > 26D)) {
Call(lane_666, V.Undef, ((V)(((d_3577 > 0D) ? 1D : (-1D)))));
SetC(drag_668, "x", GetC(p_3576, "x", ref _ic3578[1169]), ref _ic3578[1170]);
SetC(drag_668, "y", GetC(p_3576, "y", ref _ic3578[1171]), ref _ic3578[1172]);
}
return default;
}, 1, "move", false)).Put("up", Fn((V _self3579, int _argc3580, V _a3582, V _a3583, V _a3584, V _a3585, V[] _rest3581) => {
if (_self3579.IsNullish) _self3579 = GlobalV;
drag_668 = V.Null;
return default;
}, 0, "up", false)).Put("key", Fn((V _self3586, int _argc3587, V k_3593, V dn_3594, V _a3591, V _a3592, V[] _rest3588) => {
double d_3595 = 0;
if (_self3586.IsNullish) _self3586 = GlobalV;
d_3595 = ((((SEqS(k_3593, "ArrowUp") || SEqS(k_3593, "ArrowRight")) || SEqS(k_3593, "w")) || SEqS(k_3593, "d")) ? 1D : ((((SEqS(k_3593, "ArrowDown") || SEqS(k_3593, "ArrowLeft")) || SEqS(k_3593, "s")) || SEqS(k_3593, "a")) ? (-1D) : 0D));
if (!(NumTruthy(d_3595))) {
return default;
}
if (Truthy(dn_3594)) {
Call(lane_666, V.Undef, ((V)(d_3595)));
}
return (true ? V.True : V.False);
return default;
}, 2, "key", false)).Put("_state", Fn((V _arrowThis3602, int _argc3596, V _a3598, V _a3599, V _a3600, V _a3601, V[] _rest3597) => {
MC[] _mc3604 = _mc;
IC[] _ic3603 = _ic;
return Lit(ref _sh[181], _ln[181], GetC(st_662, "phase", ref _ic3603[1173]), ((V)(Round(ToNum(GetC(st_662, "s", ref _ic3603[1174]))))), ((V)(ToNum(InvokeC(GetC(st_662, "l", ref _ic3603[1175]), "toFixed", ref _mc3604[476], ((V)(2D)))))), ((V)(ToNum(InvokeC(GetC(st_662, "v", ref _ic3603[1176]), "toFixed", ref _mc3604[477], ((V)(1D)))))), ((V)(Round(ToNum(GetC(st_662, "h", ref _ic3603[1177]))))), ((V)(Round(ToNum(GetC(st_662, "top", ref _ic3603[1178]))))), GetC(st_662, "boosts", ref _ic3603[1179]), GetC(st_662, "bonks", ref _ic3603[1180]), ((V)(ToNum(InvokeC(((V)(((ToNum(tNow_656) - ToNum(GetC(st_662, "t0", ref _ic3603[1181]))) / 1000D))), "toFixed", ref _mc3604[478], ((V)(1D)))))), ((V)(ToNum(InvokeC(GetC(st_662, "k", ref _ic3603[1182]), "toFixed", ref _mc3604[479], ((V)(2D)))))), ((V)(Round(ToNum(GetC(st_662, "lipV", ref _ic3603[1183]))))), ((V)(ToNum(InvokeC(GetC(st_662, "z", ref _ic3603[1184]), "toFixed", ref _mc3604[480], ((V)(2D)))))));
}, 0, "_state", true)).Put("_bot", Fn((V _self3605, int _argc3606, V k_3612, V _a3609, V _a3610, V _a3611, V[] _rest3607) => {
IC[] _ic3613 = _ic;
if (_self3605.IsNullish) _self3605 = GlobalV;
SetC(st_662, "bot", k_3612, ref _ic3613[1185]);
return default;
}, 1, "_bot", false)).Put("_setV", Fn((V _self3614, int _argc3615, V v_3621, V _a3618, V _a3619, V _a3620, V[] _rest3616) => {
IC[] _ic3622 = _ic;
if (_self3614.IsNullish) _self3614 = GlobalV;
SetC(st_662, "v", v_3621, ref _ic3622[1186]);
SetC(st_662, "top", ((V)(Max(ToNum(GetC(st_662, "top", ref _ic3622[1187])), ToNum(v_3621)))), ref _ic3622[1188]);
return default;
}, 1, "_setV", false)).Put("_items", Fn((V _arrowThis3629, int _argc3623, V _a3625, V _a3626, V _a3627, V _a3628, V[] _rest3624) => {
MC[] _mc3640 = _mc;
return InvokeC(items_638, "map", ref _mc3640[482], FnTup((V _arrowThis3637, int _argc3630, V q_3636, V _a3633, V _a3634, V _a3635, V[] _rest3631) => {
MC[] _mc3639 = _mc;
IC[] _ic3638 = _ic;
return new Tup(GetC(q_3636, "t", ref _ic3638[1189]), ((V)(Round(ToNum(GetC(q_3636, "s", ref _ic3638[1190]))))), ((V)(ToNum(InvokeC(GetC(q_3636, "l", ref _ic3638[1191]), "toFixed", ref _mc3639[481], ((V)(2D)))))));
}, 1, "", true));
}, 0, "_items", true)).Put("_look", Fn((V _arrowThis3647, int _argc3641, V _a3643, V _a3644, V _a3645, V _a3646, V[] _rest3642) => {
return look_587;
}, 0, "_look", true)).Put("_ff", Fn((V _self3648, int _argc3649, V sec_3655, V _a3652, V _a3653, V _a3654, V[] _rest3650) => {
MC[] _mc3661 = _mc;
IC[] _ic3658 = _ic;
double n_3656 = 0;
double tr_3657 = 0;
if (_self3648.IsNullish) _self3648 = GlobalV;
n_3656 = Round((ToNum(sec_3655) * 60D));
tr_3657 = (ToNum(tNow_656) - ToNum(GetC(st_662, "off", ref _ic3658[1192])));
{
double i_3659 = 0;
i_3659 = 0D;
while (true) {
if (!((i_3659 < n_3656))) break;
OpSetC(st_662, "off", 0, ((V)((1000D / 60D))), ref _ic3658[1193]);
InvokeC(api_669, "update", ref _mc3661[483], ((V)((1D / 60D))), ((V)(tr_3657)));
i_3659++;
}
}
return InvokeC(api_669, "_state", ref _mc3661[484]);
return default;
}, 1, "_ff", false)).Put("celebrate", Fn((V _self3662, int _argc3663, V s_3669, V _a3666, V _a3667, V _a3668, V[] _rest3664) => {
MC[] _mc3670 = _mc;
if (_self3662.IsNullish) _self3662 = GlobalV;
InvokeC(me_652, "play", ref _mc3670[485], ((V)((GeN(s_3669, 2D) ? "happy" : "idle"))));
if (Truthy(friends_657)) {
InvokeC(friends_657, "forEach", ref _mc3670[487], Fn((V _arrowThis3678, int _argc3671, V f_3677, V _a3674, V _a3675, V _a3676, V[] _rest3672) => {
MC[] _mc3680 = _mc;
IC[] _ic3679 = _ic;
return InvokeC(GetC(f_3677, "c", ref _ic3679[1194]), "play", ref _mc3680[486], ((V)((GeN(s_3669, 2D) ? "happy" : "idle"))));
}, 1, "", true));
}
return default;
}, 1, "celebrate", false)).Put("destroy", Fn((V _self3681, int _argc3682, V _a3684, V _a3685, V _a3686, V _a3687, V[] _rest3683) => {
if (_self3681.IsNullish) _self3681 = GlobalV;
Call(windOff_651, V.Undef);
return default;
}, 0, "destroy", false)).Put("update", Fn((V _self3688, int _argc3689, V dt_3695, V t_3696, V _a3693, V _a3694, V[] _rest3690) => {
MC[] _mc3708 = _mc;
IC[] _ic3700 = _ic;
V L_3697 = default;
V E_3698 = default;
V fast_3699 = default;
if (_self3688.IsNullish) _self3688 = GlobalV;
t_3696 = Add(t_3696, GetC(st_662, "off", ref _ic3700[1195]));
tNow_656 = t_3696;
L_3697 = GetK(LOOK_65, look_587);
E_3698 = Lit(ref _sh[182], _ln[182], ((V)(1D)), ((V)(64D)), ((V)(64D)), ((V)((-0.3))), ((V)(0.7)));
if ((SEqS(GetC(st_662, "phase", ref _ic3700[1196]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3700[1197]), "ramp"))) {
double w_3701 = 0;
double nn_3702 = 0;
double hh_3703 = 0;
VB_38 = (40D + (32D * ToNum(Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_662, "s", ref _ic3700[1198])) / LEN_46))), ((V)(0D)), ((V)(1D))))));
if (Truthy(GetC(st_662, "bot", ref _ic3700[1199]))) {
Call(botSteer_670, V.Undef, t_3696);
}
if (Truthy(GetC(st_662, "key", ref _ic3700[1200]))) {
SetC(st_662, "tgt", Call(cl_18, V.Undef, Add(GetC(st_662, "tgt", ref _ic3700[1201]), ((V)(((ToNum(GetC(st_662, "key", ref _ic3700[1202])) * 2.4) * ToNum(dt_3695))))), ((V)((-LMAX_43))), ((V)(LMAX_43))), ref _ic3700[1203]);
}
w_3701 = ((GtN(GetC(st_662, "stun", ref _ic3700[1204]), 0D) ? 9D : 17D) * ToNum(GetC(L_3697, "steer", ref _ic3700[1205])));
nn_3702 = Max(1D, System.Math.Ceiling((ToNum(dt_3695) / 0.008)));
hh_3703 = (ToNum(dt_3695) / nn_3702);
{
double i_3704 = 0;
i_3704 = 0D;
while (true) {
if (!((i_3704 < nn_3702))) break;
SetC(st_662, "lv", Add((GetC(st_662, "lv", ref _ic3700[1206]) is var _t3706 && Truthy(_t3706) ? _t3706 : ((V)(0D))), ((V)(((((w_3701 * w_3701) * (ToNum(GetC(st_662, "tgt", ref _ic3700[1207])) - ToNum(GetC(st_662, "l", ref _ic3700[1208])))) - ((2D * w_3701) * ToNum((GetC(st_662, "lv", ref _ic3700[1209]) is var _t3707 && Truthy(_t3707) ? _t3707 : ((V)(0D)))))) * hh_3703)))), ref _ic3700[1210]);
OpSetC(st_662, "l", 0, ((V)((ToNum(GetC(st_662, "lv", ref _ic3700[1211])) * hh_3703))), ref _ic3700[1212]);
i_3704++;
}
}
SetC(st_662, "steer", Call(cl_18, V.Undef, ((V)((ToNum(GetC(st_662, "lv", ref _ic3700[1213])) / 4.2))), ((V)((-1D))), ((V)(1D))), ref _ic3700[1214]);
if (LtN(GetC(st_662, "s", ref _ic3700[1215]), SD0_55)) {
SetC(st_662, "v", ((V)(Min(14D, ToNum(Add(GetC(st_662, "v", ref _ic3700[1216]), ((V)((30D * ToNum(dt_3695))))))))), ref _ic3700[1217]);
} else {
if ((LtN(GetC(st_662, "v", ref _ic3700[1218]), (VB_38 + 8D)) && LtN(GetC(st_662, "s", ref _ic3700[1219]), 1000D))) {
SetC(st_662, "v", ((V)(Min((VB_38 + 8D), ToNum(Add(GetC(st_662, "v", ref _ic3700[1220]), ((V)((34D * ToNum(dt_3695))))))))), ref _ic3700[1221]);
} else {
if (LtN(GetC(st_662, "v", ref _ic3700[1222]), VB_38)) {
SetC(st_662, "v", ((V)(Min(VB_38, ToNum(Add(GetC(st_662, "v", ref _ic3700[1223]), ((V)((14D * ToNum(dt_3695))))))))), ref _ic3700[1224]);
} else {
SetC(st_662, "v", ((V)(Max(VB_38, (ToNum(GetC(st_662, "v", ref _ic3700[1225])) - (DEC_42 * ToNum(dt_3695)))))), ref _ic3700[1226]);
}
}
}
if (GtN(GetC(st_662, "mud", ref _ic3700[1227]), 0D)) {
SetC(st_662, "v", ((V)(Max((VB_38 * 0.8), (ToNum(GetC(st_662, "v", ref _ic3700[1228])) - (24D * ToNum(dt_3695)))))), ref _ic3700[1229]);
OpSetC(st_662, "mud", 1, dt_3695, ref _ic3700[1230]);
}
SetC(st_662, "v", ((V)(Min(VMAX_41, ToNum(GetC(st_662, "v", ref _ic3700[1231]))))), ref _ic3700[1232]);
SetC(st_662, "top", ((V)(Max(ToNum(GetC(st_662, "top", ref _ic3700[1233])), ToNum(GetC(st_662, "v", ref _ic3700[1234]))))), ref _ic3700[1235]);
OpSetC(st_662, "s", 0, ((V)(((ToNum(GetC(st_662, "v", ref _ic3700[1236])) * KV_40) * ToNum(dt_3695)))), ref _ic3700[1237]);
SetC(st_662, "stun", ((V)(Max(0D, (ToNum(GetC(st_662, "stun", ref _ic3700[1238])) - ToNum(dt_3695))))), ref _ic3700[1239]);
SetC(st_662, "boostT", ((V)(Max(0D, (ToNum(GetC(st_662, "boostT", ref _ic3700[1240])) - ToNum(dt_3695))))), ref _ic3700[1241]);
SetC(st_662, "punch", ((V)(Max(0D, (ToNum(GetC(st_662, "punch", ref _ic3700[1242])) - (ToNum(dt_3695) * 2.5))))), ref _ic3700[1243]);
if ((SEqS(GetC(st_662, "phase", ref _ic3700[1244]), "ride") && (GtN(GetC(st_662, "ha", ref _ic3700[1245]), 0D) || GtN(GetC(st_662, "vh", ref _ic3700[1246]), 0D)))) {
OpSetC(st_662, "vh", 1, ((V)((GA_51 * ToNum(dt_3695)))), ref _ic3700[1247]);
OpSetC(st_662, "ha", 0, ((V)((ToNum(GetC(st_662, "vh", ref _ic3700[1248])) * ToNum(dt_3695)))), ref _ic3700[1249]);
if (LeN(GetC(st_662, "ha", ref _ic3700[1250]), 0D)) {
SetC(st_662, "ha", ((V)(0D)), ref _ic3700[1251]);
SetC(st_662, "vh", ((V)(0D)), ref _ic3700[1252]);
OpSetC(st_662, "v", 0, ((V)(2D)), ref _ic3700[1253]);
InvokeSpread(ctx_582, "burst", new ArrBuilder().Spread(Call(scr_663, V.Undef, GetC(st_662, "s", ref _ic3700[1254]), GetC(st_662, "l", ref _ic3700[1255]), Call(HS_61, V.Undef, GetC(st_662, "s", ref _ic3700[1256])))).Add(((V)("drop"))).Add(((V)(6D))).Add(Lit(ref _sh[183], _ln[183], ((V)("#ffffff")), ((V)(70D)))).V);
InvokeC(SFX_21, "tap", ref _mc3708[488]);
}
}
if ((GeN(GetC(st_662, "s", ref _ic3700[1257]), RS_47) && SEqS(GetC(st_662, "phase", ref _ic3700[1258]), "ride"))) {
Call(padOn_665, V.Undef, ((V)(0D)));
SetC(st_662, "phase", ((V)("ramp")), ref _ic3700[1259]);
SetC(st_662, "ha", ((V)(0D)), ref _ic3700[1260]);
SetC(st_662, "vh", ((V)(0D)), ref _ic3700[1261]);
}
SetC(st_662, "h", Add(Call(HS_61, V.Undef, GetC(st_662, "s", ref _ic3700[1262])), GetC(st_662, "ha", ref _ic3700[1263])), ref _ic3700[1264]);
if ((!(Truthy(GetC(st_662, "toldPool", ref _ic3700[1265]))) && GtN(GetC(st_662, "s", ref _ic3700[1266]), (RS_47 - 2140D)))) {
SetC(st_662, "toldPool", ((V)(1D)), ref _ic3700[1267]);
InvokeC(ctx_582, "toast", ref _mc3708[489], ((V)("Almost there! Go go go!")), ((V)((ToNum(W_585) / 2D))), ((V)(84D)), ((V)("#ffe36e")));
}
Call(hits_671, V.Undef);
if (GeN(GetC(st_662, "s", ref _ic3700[1268]), LEN_46)) {
Call(launch_672, V.Undef);
}
}
if (SEqS(GetC(st_662, "phase", ref _ic3700[1269]), "fly")) {
Tup p_3709 = default;
OpSetC(st_662, "s", 0, ((V)((ToNum(GetC(st_662, "vs", ref _ic3700[1270])) * ToNum(dt_3695)))), ref _ic3700[1271]);
OpSetC(st_662, "vh", 1, ((V)((GF_52 * ToNum(dt_3695)))), ref _ic3700[1272]);
OpSetC(st_662, "h", 0, ((V)((ToNum(GetC(st_662, "vh", ref _ic3700[1273])) * ToNum(dt_3695)))), ref _ic3700[1274]);
p_3709 = CallT(scr_663, V.Undef, GetC(st_662, "s", ref _ic3700[1275]), GetC(st_662, "l", ref _ic3700[1276]), GetC(st_662, "h", ref _ic3700[1277]));
if (((LtN(p_3709.Get(1), (-90D)) || ((ToNum(t_3696) - ToNum(GetC(st_662, "tf", ref _ic3700[1278]))) > 1300D)) && !(Truthy(GetC(st_662, "tr", ref _ic3700[1279]))))) {
Call(transition_673, V.Undef);
}
}
fast_3699 = Call(cl_18, V.Undef, ((V)(((ToNum(GetC(st_662, "v", ref _ic3700[1280])) - 55D) / 50D))), ((V)(0D)), ((V)(1D)));
if (SEqS(GetC(st_662, "phase", ref _ic3700[1281]), "ready")) {
E_3698 = Lit(ref _sh[184], _ln[184], ((V)(1D)), ((V)((50D + (20D * FdLibm.Sin((ToNum(t_3696) / 260D)))))), ((V)((50D + (20D * FdLibm.Sin(((ToNum(t_3696) / 260D) + 1.4)))))), ((V)((-0.2))), ((V)(0.8)), ((V)((0.03 * FdLibm.Sin((ToNum(t_3696) / 180D))))));
} else {
if ((SEqS(GetC(st_662, "phase", ref _ic3700[1282]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3700[1283]), "ramp"))) {
V sw_3710 = default;
sw_3710 = (GetC(st_662, "steer", ref _ic3700[1284]) is var _t3711 && Truthy(_t3711) ? _t3711 : ((V)(0D)));
E_3698 = Lit(ref _sh[185], _ln[185], ((V)(1D)), ((V)(((60D + (ToNum(sw_3710) * 25D)) + (ToNum(fast_3699) * 70D)))), ((V)(((60D - (ToNum(sw_3710) * 25D)) + (ToNum(fast_3699) * 70D)))), ((V)(((-0.35) - ((ToNum(GetC(st_662, "v", ref _ic3700[1285])) - VB_38) / 120D)))), ((V)(0.7)), ((V)((0.25 + (ToNum(fast_3699) * 0.5)))), ((V)((ToNum(fast_3699) * 0.35))), ((V)((((-ToNum(sw_3710)) * 13D) + ((FdLibm.Sin((ToNum(t_3696) / 37D)) * ToNum(fast_3699)) * 2.5)))), ((V)((-0.3))), ((V)(0.6)));
if (LtN(GetC(st_662, "s", ref _ic3700[1286]), SD0_55)) {
Object_assign(E_3698, Lit(ref _sh[186], _ln[186], ((V)((20D + (22D * FdLibm.Sin((ToNum(t_3696) / 90D)))))), ((V)((20D - (22D * FdLibm.Sin((ToNum(t_3696) / 90D)))))), ((V)(0.3)), ((V)(0.9)), ((V)((0.04 * FdLibm.Sin((ToNum(t_3696) / 90D)))))));
}
if ((GtN(GetC(st_662, "boostT", ref _ic3700[1287]), 0D) || GtN(GetC(st_662, "ha", ref _ic3700[1288]), 4D))) {
Object_assign(E_3698, Lit(ref _sh[187], _ln[187], ((V)(158D)), ((V)(152D)), ((V)(1D)), ((V)(0.85)), ((V)(1D)), ((V)(0D))));
}
if (GtN(GetC(st_662, "stun", ref _ic3700[1289]), 0D)) {
double u_3712 = 0;
u_3712 = (ToNum(GetC(st_662, "stun", ref _ic3700[1290])) / 0.6);
Object_assign(E_3698, Lit(ref _sh[188], _ln[188], ((V)(((FdLibm.Sin((ToNum(t_3696) / 40D)) * 12D) * u_3712))), ((V)((0.1 * u_3712))), ((V)(110D)), ((V)(40D)), ((V)(0.5)), ((V)(0D)), ((V)(0D)), ((V)(0D))));
}
if (GtN(GetC(st_662, "mud", ref _ic3700[1291]), 0D)) {
Object_assign(E_3698, Lit(ref _sh[189], _ln[189], ((V)(30D)), ((V)(30D)), ((V)(0D)), ((V)(0.2))));
}
} else {
if (SEqS(GetC(st_662, "phase", ref _ic3700[1292]), "fly")) {
double q_3713 = 0;
q_3713 = ((ToNum(t_3696) - ToNum(GetC(st_662, "tf", ref _ic3700[1293]))) / 1000D);
E_3698 = NewObj(8).Put("sit", ((V)(0.3))).Spread(Call(HUP_661, V.Undef, ((V)(q_3713)))).Put("open", ((V)(0.9))).Put("hap", ((V)(1D))).Put("smile", ((V)(1D))).Put("lean", ((V)((-0.5)))).Put("footL", ((V)((3D + (5D * FdLibm.Sin((q_3713 * 19D))))))).Put("footR", ((V)((3D - (5D * FdLibm.Sin((q_3713 * 19D))))))).V;
}
}
}
if (SEqS(GetC(st_662, "phase", ref _ic3700[1294]), "dive")) {
if (Truthy(dive_659)) {
InvokeC(dive_659, "update", ref _mc3708[490], dt_3695, t_3696);
}
return default;
}
if (SEqS(GetC(st_662, "phase", ref _ic3700[1295]), "pool")) {
InvokeC(pool_658, "update", ref _mc3708[491], dt_3695, t_3696);
return default;
}
InvokeC(me_652, "pose", ref _mc3708[492], E_3698);
SetC(st_662, "yaw", Call(lerp_19, V.Undef, GetC(st_662, "yaw", ref _ic3700[1296]), ((V)((58D + (SEqS(GetC(st_662, "phase", ref _ic3700[1298]), "ride") ? (ToNum(Call(cl_18, V.Undef, (GetC(st_662, "steer", ref _ic3700[1297]) is var _t3714 && Truthy(_t3714) ? _t3714 : ((V)(0D))), ((V)((-1D))), ((V)(1D)))) * 6D) : 0D)))), ((V)((1D - FdLibm.Exp(((-ToNum(dt_3695)) * 6D)))))), ref _ic3700[1299]);
InvokeC(me_652, "yaw", ref _mc3708[493], GetC(st_662, "yaw", ref _ic3700[1300]));
Call(camera_680, V.Undef, dt_3695, t_3696);
Call(place_681, V.Undef, t_3696, dt_3695);
Call(hud__682, V.Undef, dt_3695, t_3696);
Call(windSet_650, V.Undef, GetC(st_662, "v", ref _ic3700[1301]), ((SEqS(GetC(st_662, "phase", ref _ic3700[1302]), "ride") || SEqS(GetC(st_662, "phase", ref _ic3700[1303]), "ramp")) ? V.True : V.False));
return default;
}, 2, "update", false)).V;
AC2_674 = V.Null;
NOAC_675 = (!(Truthy((GetC(GV("window", ref _ic3164[1304]), "AudioContext", ref _ic3164[1305]) is var _t3715 && Truthy(_t3715) ? _t3715 : GetC(GV("window", ref _ic3164[1306]), "webkitAudioContext", ref _ic3164[1307])))) ? V.True : V.False);
snd_676 = Fn((V _arrowThis3722, int _argc3716, V _a3718, V _a3719, V _a3720, V _a3721, V[] _rest3717) => {
MC[] _mc3724 = _mc;
IC[] _ic3723 = _ic;
try {
if (SEqS(InvokeC(GV("localStorage", ref _ic3723[1308]), "getItem", ref _mc3724[494], ((V)("yardgames.v1.mute"))), "1")) {
return V.Null;
}
} catch (System.Exception _ex3725) {
V e_3726 = default;
e_3726 = Caught(_ex3725);

}
try {
if (!(Truthy(AC2_674))) {
AC2_674 = New((GetC(GV("window", ref _ic3723[1309]), "AudioContext", ref _ic3723[1310]) is var _t3727 && Truthy(_t3727) ? _t3727 : GetC(GV("window", ref _ic3723[1311]), "webkitAudioContext", ref _ic3723[1312])));
}
if (SEqS(GetC(AC2_674, "state", ref _ic3723[1313]), "suspended")) {
InvokeC(AC2_674, "resume", ref _mc3724[495]);
}
} catch (System.Exception _ex3728) {
V e_3729 = default;
e_3729 = Caught(_ex3728);
return V.Null;
}
return AC2_674;
return default;
}, 0, "", true);
Call(reset_667, V.Undef);
Call(camera_680, V.Undef, ((V)(1D)), ((V)(0D)));
Call(place_681, V.Undef, ((V)(0D)), ((V)(0D)));
Call(hud__682, V.Undef, ((V)(0D)), ((V)(0D)));
return api_669;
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
